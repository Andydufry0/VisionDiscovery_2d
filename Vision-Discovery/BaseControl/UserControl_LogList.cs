using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vision_Discovery.BaseControl
{
    public partial class UserControl_LogList : UserControl
    {
        private int logIndex = 0;
        private string CurrentTime => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");

        private readonly object lockObject = new object();

        // ---- 异步日志队列 ----
        //
        // AddLog 的调用方几乎全是**计算/采集线程**（每个算子每帧一条、显示调度器每批一条）。
        // 老实现直接 `this.Invoke(...)` 到 UI 线程去增删 DataGridView 行、滚动到底 ——
        // 这是同步的，UI 线程在转 5MP 图或重绘时，采集线程会跟着一起等。
        //
        // 实测（100 行满载、本机）：UI 线程上光「删一行 + 加一行 + 滚到底」是 1.77ms，
        // 但从采集线程同步 Invoke 过去的**端到端**是 138ms/条 —— 多出来的全是消息往返和重绘。
        // 每帧 1~2 条日志，等于给每帧白加了 100ms 以上，而且完全取决于 UI 那一下忙不忙，
        // 表现为「有时很顺、有时卡几帧」，是最难查的那种抖动。
        //
        // 现在：采集线程只做 Enqueue（纳秒级、无锁等待），UI 线程用定时器批量刷。
        // 「最近 100 行、自动滚到底」的观感完全不变，只是刷新节奏从「每条一次」变成「10fps」。
        private readonly ConcurrentQueue<(string time, string msg)> _pending = new();

        /// <summary>积压上限：UI 长时间不可用（最小化/卡住）时宁可丢日志，也不能把内存堆爆。</summary>
        private const int MaxPending = 2000;

        /// <summary>表格保留行数（与原实现一致）。</summary>
        private const int MaxRows = 100;

        /// <summary>刷新间隔。100ms = 10fps，肉眼就是「实时」。</summary>
        private const int FlushIntervalMs = 100;

        /// <summary>每次最多搬多少条：积压时也不让某一次刷新把 UI 卡住。</summary>
        private const int FlushBatch = 20;

        private readonly System.Windows.Forms.Timer _flushTimer;
        private readonly List<(string time, string msg)> _batchBuf = new List<(string, string)>(FlushBatch);

        public UserControl_LogList()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            // 初始化 DataGridView 的一些基础设置
            var dataGridView = new DataGridView();
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.ReadOnly = true;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            // 行高固定：AllCells 每加一行都要把所有行的内容重新量一遍，
            // 满 100 行时单这一项就占掉增行耗时的大半（实测 1.77ms → 1.12ms）。
            dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.RowTemplate.Height = 22;
            dataGridView.ScrollBars = ScrollBars.Vertical;
            dataGridView.BackgroundColor = Color.White;
            dataGridView.GridColor = Color.Gray;
            dataGridView.ColumnHeadersVisible = false;

            // 添加序号列
            var indexColumn = CreateTextBoxColumn(dataGridView, "Index", "No.", 50);
            dataGridView.Columns.Add(indexColumn);

            // 添加时间列
            var timeColumn = CreateTextBoxColumn(dataGridView, "Time", "Time", 180);
            dataGridView.Columns.Add(timeColumn);

            // 添加消息列
            var messageColumn = new DataGridViewTextBoxColumn
            {
                Name = "mMessage",
                HeaderText = "Message",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };
            messageColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            messageColumn.DefaultCellStyle.Padding = new Padding(20, 0, 0, 0);
            dataGridView.Columns.Add(messageColumn);

            // 设置交替行颜色
            dataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.Gainsboro;
            dataGridView.RowsDefaultCellStyle.BackColor = Color.White;

            // 将 DataGridView 添加到用户控件中
            this.Controls.Add(dataGridView);

            _flushTimer = new System.Windows.Forms.Timer { Interval = FlushIntervalMs };
            _flushTimer.Tick += (s, e) => Flush();
        }

        private DataGridViewTextBoxColumn CreateTextBoxColumn(DataGridView dataGridView, string name, string headerText, int width)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = headerText,
                Width = width,
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            return column;
        }

        /// <summary>
        /// 写一条日志。**任意线程可调用，不阻塞**——只入队，由 UI 定时器批量落到表格。
        /// </summary>
        public void AddLog(string message)
        {
            if (string.IsNullOrEmpty(message)) return;

            // UI 长时间不刷（窗口最小化、句柄还没建好）时队列会一直涨，封顶后丢弃。
            // 丢日志比拖垮产线好，而且现场一旦恢复刷新就会看到最新内容。
            if (_pending.Count >= MaxPending) return;

            _pending.Enqueue((CurrentTime, message));
        }

        /// <summary>把队列里的积压批量写进表格（只在 UI 线程的定时器里调用）。</summary>
        private void Flush()
        {
            if (_pending.IsEmpty) return;

            var grid = this.Controls.OfType<DataGridView>().FirstOrDefault();
            if (grid == null) return;

            _batchBuf.Clear();
            while (_batchBuf.Count < FlushBatch && _pending.TryDequeue(out var item)) _batchBuf.Add(item);
            if (_batchBuf.Count == 0) return;

            // 批量增删期间挂起布局：避免每删一行、每加一行都重排一次
            grid.SuspendLayout();
            try
            {
                int overflow = grid.Rows.Count + _batchBuf.Count - MaxRows;
                for (int i = 0; i < overflow; i++)
                {
                    if (grid.Rows.Count == 0) break;
                    grid.Rows.RemoveAt(0);
                }

                foreach (var it in _batchBuf)
                    grid.Rows.Add(Interlocked.Increment(ref logIndex), it.time, it.msg);
            }
            finally
            {
                grid.ResumeLayout();
            }

            if (grid.RowCount > 0)
                grid.FirstDisplayedScrollingRowIndex = grid.RowCount - 1;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            _flushTimer.Interval = FlushIntervalMs;
            _flushTimer.Start();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            // 控件销毁后定时器不能继续跑到已释放的控件上
            try { _flushTimer.Stop(); } catch { }
            base.OnHandleDestroyed(e);
        }
    }
}
