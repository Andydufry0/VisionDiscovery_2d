using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vision_Discovery.BaseControl;
using Vision_Discovery.ImageScr;

namespace Vision_Discovery
{
    public partial class Form1 : Form
    {
        // 通讯窗口单例，避免重复创建和关闭时断开连接
        private static CommTool.MainForm? _commForm;

        public Form1()
        {
            InitializeComponent();

            // 显示宿主一次性建好，之后只在页签切换时"搬家"，绝不重建：
            //   picbox1   —— 大图显示控件，InitializeComponent 里已创建并挂在 Display 页图像区
            //   loglist   —— 日志列表，这里创建（Display 左下 / Editor 左下 共用）
            Shared.picbox = this.picbox1;
            Shared.loglist = new UserControl_LogList();

            // 构造完就直接安置到 Display 页（图像区 + 日志区），不用等 OnLoad
            LayoutImageHost();
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Shared.nodeGrad = this.stNodePropertyGrid1;
            Shared.nodeEditor = new STNodeEditor();
            this.splitContainer8.Panel2.Controls.Add(Shared.nodeEditor);
            Shared.nodeEditor.KeyDown += stNodeEditor1_KeyDown;

            // 节点被删掉（Delete / 清空 / 重新载入画布）时，把它挂在右下角的小窗一并收走，
            // 否则图还在面板里、节点已经没有了对不上号。
            Shared.nodeEditor.NodeRemoved += (s, ea) => Shared.RemoveNodeWindows(ea.Node);
            stNodePropertyGrid1.Text = "Node_Property";
            // net8: Application.ExecutablePath 指向原生 apphost(.exe)，不可用作托管程序集；改用入口程序集(.dll)位置。
            string nodeAssemblyPath = System.Reflection.Assembly.GetEntryAssembly()?.Location ?? Application.ExecutablePath;
            stNodeTreeView1.LoadAssembly(nodeAssemblyPath);
            Shared.nodeEditor.LoadAssembly(nodeAssemblyPath);

            Shared.nodeEditor.ActiveChanged += (s, ea) => stNodePropertyGrid1.SetNode(Shared.nodeEditor.ActiveNode);
            Shared.nodeEditor.OptionConnected += (s, ea) => Shared.nodeEditor.ShowAlert(ea.Status.ToString(), Color.White, ea.Status == ConnectionStatus.Connected ? Color.FromArgb(125, Color.Green) : Color.FromArgb(125, Color.Red));
            Shared.nodeEditor.CanvasScaled += (s, ea) => Shared.nodeEditor.ShowAlert(Shared.nodeEditor.CanvasScale.ToString("F2"), Color.White, Color.FromArgb(125, Color.Yellow));
            stNodePropertyGrid1.SetInfoKey();
            stNodeTreeView1.PropertyGrid.SetInfoKey();



            Shared.splitContainer = this.splitContainer10;
            this.tabControl1.SelectedIndexChanged += OnTabIndexChanged;

            Shared.OnFlagChanged += (VisionType) => OnTabIndexChanged(null, null);

            // 初始状态（Display 页）也走一遍安置逻辑，保证图像区/日志区位置正确
            LayoutImageHost();

            // 程序退出时真正关闭相机和通讯窗口（平时关掉窗口只是隐藏，连接继续保持）
            this.FormClosing += (s, e) =>
            {
                // 先停"连续取图"循环：不停的话下面刚关掉设备，队列里排着的那一轮又会把它打开
                Vision_Discovery.ImageScr.ImageSource.StopAllContinuous();
                _runTimer?.Stop();
                Vision_Discovery.Camera.UsbCameraService.Shutdown();
                Vision_Discovery.Camera.HikCameraService.Shutdown();
                _commForm?.ForceClose();
            };

            InitRunControl();
        }

        /// <summary>
        /// 页签切换：把"大图显示控件 + 日志列表"搬到当前页对应的位置。
        /// 控件全程只创建一次，切换时只是换父容器（不会重建、不会丢图）。
        /// </summary>
        public void OnTabIndexChanged(object sender, EventArgs e)
        {
            LayoutImageHost();
        }

        /// <summary>
        /// 按当前选中的页安置两个共享控件：
        ///   Display 页 -> 大图在左上（splitContainer3.Panel1）、日志在左下（splitContainer3.Panel2）
        ///   Editor  页 -> 大图在右上（splitContainer10.Panel1）、日志在左下（splitContainer9.Panel2）
        /// </summary>
        private void LayoutImageHost()
        {
            if (Shared.picbox == null) return;

            if (this.tabControl1.SelectedTab == tabPage1)
            {
                this.splitContainer3.Panel1.Controls.Add(Shared.picbox);
                this.splitContainer3.Panel2.Controls.Add(Shared.loglist);
            }
            else if (this.tabControl1.SelectedTab == tabPage2)
            {
                this.splitContainer10.Panel1.Controls.Add(Shared.picbox);
                this.splitContainer9.Panel2.Controls.Add(Shared.loglist);
            }
            Shared.picbox.Visible = true;
        }

        private void stNodeEditor1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (Shared.nodeEditor.ActiveNode == null) return;
                Shared.nodeEditor.Nodes.Remove(Shared.nodeEditor.ActiveNode);
            }
        }

        // 文件 -> 打开
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                try
                {
                    Image img = Image.FromFile(filePath);
                    if (Shared.picbox.Image != null)
                    {
                        Shared.picbox.Image.Dispose();
                    }
                    Shared.picbox.Image = img;
                    Shared.loglist.AddLog("Image Loaded Successful");
                }
                catch (Exception ex)
                {
                    Shared.loglist.AddLog(ex.Message);
                }
            }
        }

        // 文件 -> 保存
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("保存文件: " + saveFileDialog.FileName);
            }
        }

        // 通讯 - 使用单例模式，关闭窗口只是隐藏，连接保持
        private void commToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_commForm == null || _commForm.IsDisposed)
            {
                _commForm = new CommTool.MainForm();
            }
            
            if (_commForm.Visible)
            {
                _commForm.Hide();
            }
            else
            {
                _commForm.Show(this);
            }
        }

        #region 运行控制（自动 / 手动 + 开始 / 结束）

        // 「自动/手动」= 点「开始」之后干什么：
        //   手动 —— 只取一张（和 Test 完全一样）；
        //   自动 —— 持续取图，每取到一帧就把整条算子链跑完，跑完才去取下一帧。
        //
        // 为什么"整链跑完"不需要额外机制：图像源是 outMat.TransferData(...) 同步递归下发的，
        // 下游每个算子算完又同步 TransferData 给下一级，**调用返回 = 整条链都算完了**，
        // 不管下游挂了几个算子、连了几层。所以循环里"取一帧 → 返回 → 再取下一帧"天然就是
        // "整链跑完再取下一帧"（见 ImageSource.RunPass）。
        private bool _autoMode;        // false = 手动（默认，和以前点 Test 的习惯一致）
        private bool? _uiRunning;      // 上一次画到按钮上的运行状态（null = 还没画过）
        private Font _fontStrong;      // 只建一次：刷新里 new Font 会一直涨 GDI 句柄
        private Font _fontNormal;
        private Font _fontModeStrong;  // 「自动 / 手动」用的小一号字体
        private Font _fontModeNormal;
        private System.Windows.Forms.Timer _runTimer;

        /// <summary>把「● 自动 / ○ 手动」画成当前状态：选中的实心点 + 黑色加粗，另一个空心点 + 灰色。</summary>
        private void SyncModeUi()
        {
            menuAuto.Text = _autoMode ? "● 自动" : "○ 自动";
            menuManual.Text = _autoMode ? "○ 手动" : "● 手动";
            menuAuto.Font = _autoMode ? _fontModeStrong : _fontModeNormal;
            menuManual.Font = _autoMode ? _fontModeNormal : _fontModeStrong;
            menuAuto.ForeColor = _autoMode ? Color.Black : Color.Gray;
            menuManual.ForeColor = _autoMode ? Color.Gray : Color.Black;
        }

        /// <summary>
        /// 按"现在到底跑没跑"刷「开始/结束」的字重，然后让工具栏重绘（底色是自绘的，见 RunButtonRenderer）。
        /// <para>状态没变就不动控件：300ms 刷一次，每次都重设字体会一直触发重排、界面发闪。</para>
        /// </summary>
        private void SyncRunUi(bool force = false)
        {
            bool running = Vision_Discovery.ImageScr.ImageSource.AnyRunning();
            if (!force && _uiRunning == running) return;
            _uiRunning = running;

            // 注意：Designer 里这两个名字起反了——btnStop 的 Text 才是「开始」，
            // btnStart 的 Text 是「结束」（Click 绑定是对的）。这里用别名，别再被名字骗。
            var startItem = btnStop;
            var stopItem = btnStart;

            startItem.Font = running ? _fontNormal : _fontStrong;   // 开始：没跑时才是"可点"的那个
            stopItem.Font = running ? _fontStrong : _fontNormal;    // 结束：跑起来才亮起来

            // 底色和字色都在 RunButtonRenderer 里画；它读 _uiRunning，所以必须显式重绘一次。
            menuStrip1?.Invalidate();
        }

        private void InitRunControl()
        {
            _fontStrong = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            _fontNormal = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular);
            // 自动 / 手动：整体比开始结束小得多，只当"小开关"用（12F → 8F）
            _fontModeStrong = new Font("Microsoft YaHei UI", 8F, FontStyle.Bold);
            _fontModeNormal = new Font("Microsoft YaHei UI", 8F, FontStyle.Regular);

            // 「开始 / 结束」要整块蓝底，只能换自绘渲染器（默认渲染器完全不看 BackColor）
            menuStrip1.Renderer = new RunButtonRenderer(this);

            _autoMode = false;
            SyncModeUi();
            SyncRunUi(true);

            // 运行可能在别处被停掉（改分辨率、切来源、移除节点、连续取图失败、超时看门狗…），
            // 按钮颜色得跟着回来，否则现场会看到"其实已经停了，结束还是红的"。
            _runTimer = new System.Windows.Forms.Timer { Interval = 300 };
            _runTimer.Tick += (s, e) => SyncRunUi();
            _runTimer.Start();
        }

        /// <summary>
        /// 工具栏渲染器：只为把「开始 / 结束」画成**整块蓝底按钮**。
        /// <para>为什么必须自绘：MenuStrip / ToolStrip 的渲染器（含 Professional）根本不看
        /// ToolStripItem.BackColor，设了也不生效——"整个按钮变蓝"只能画在这一层。</para>
        /// <para>其余项（文件 / 通讯 / 自动 / 手动）原样交给系统渲染，外观不变。</para>
        /// </summary>
        private sealed class RunButtonRenderer : ToolStripProfessionalRenderer
        {
            private readonly Form1 _owner;

            // 当前可点的那个：实蓝 + 白字；另一个：淡蓝 + 深蓝字（还是蓝色按钮，但一眼能看出不是当前状态）
            private static readonly Color ActiveBlue = Color.FromArgb(0, 92, 190);
            private static readonly Color ActiveHot = Color.FromArgb(0, 116, 228);
            private static readonly Color IdleBlue = Color.FromArgb(168, 199, 236);
            private static readonly Color IdleHot = Color.FromArgb(150, 185, 228);
            private static readonly Color IdleText = Color.FromArgb(0, 52, 118);

            public RunButtonRenderer(Form1 owner) { _owner = owner; }

            private bool IsRunItem(ToolStripItem item)
                => ReferenceEquals(item, _owner.btnStart) || ReferenceEquals(item, _owner.btnStop);

            /// <summary>「结束」是跑起来才点得着的那个；「开始」反过来。</summary>
            private bool IsActiveItem(ToolStripItem item)
            {
                bool running = _owner._uiRunning == true;
                return ReferenceEquals(item, running ? _owner.btnStart : _owner.btnStop);
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                if (!IsRunItem(e.Item)) { base.OnRenderMenuItemBackground(e); return; }

                bool active = IsActiveItem(e.Item);
                bool hot = e.Item.Selected || e.Item.Pressed;
                Color fill = active ? (hot ? ActiveHot : ActiveBlue)
                                    : (hot ? IdleHot : IdleBlue);

                var g = e.Graphics;
                var oldSmooth = g.SmoothingMode;
                var oldOffset = g.PixelOffsetMode;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                // 上下各让 3px：MenuStrip 行高比文字高，块贴着整行会显得很挤
                var r = new Rectangle(1, 3, e.Item.Width - 2, e.Item.Height - 6);
                using (var path = RoundedRect(r, 5))
                {
                    using (var brush = new SolidBrush(fill))
                        g.FillPath(brush, path);

                    // 黑色 1px 细边框。PixelOffsetMode.Half 让笔心压在像素中心，
                    // 否则抗锯齿会把 1px 线糊成 2px 的灰边，看着发虚。
                    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                    using (var pen = new Pen(Color.Black, 1f))
                        g.DrawPath(pen, path);
                }
                g.PixelOffsetMode = oldOffset;
                g.SmoothingMode = oldSmooth;
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                if (IsRunItem(e.Item))
                    e.TextColor = IsActiveItem(e.Item) ? Color.White : IdleText;
                base.OnRenderItemText(e);
            }

            private static System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle r, int radius)
            {
                var p = new System.Drawing.Drawing2D.GraphicsPath();
                int d = radius * 2;
                if (r.Width <= d || r.Height <= d) { p.AddRectangle(r); return p; }
                p.AddArc(r.X, r.Y, d, d, 180, 90);
                p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                p.CloseFigure();
                return p;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _fontStrong?.Dispose(); _fontStrong = null;
            _fontNormal?.Dispose(); _fontNormal = null;
            _fontModeStrong?.Dispose(); _fontModeStrong = null;
            _fontModeNormal?.Dispose(); _fontModeNormal = null;
        }

        /// <summary>「自动 / 手动」互斥：点一个，另一个自动释放；从自动切到手动时正在跑的循环立刻停。</summary>
        private void menuMode_Click(object sender, EventArgs e)
        {
            bool auto = ReferenceEquals(sender, menuAuto);
            bool changed = _autoMode != auto;
            _autoMode = auto;

            if (changed && !auto)
            {
                // 不留"看着是手动、其实相机还在跑"的状态
                Vision_Discovery.ImageScr.ImageSource.StopAllContinuous("切换到手动模式");
            }

            SyncModeUi();
            SyncRunUi(true);

            if (changed)
                Shared.loglist?.AddLog(auto
                    ? "运行模式：自动（点「开始」持续取图，整条链跑完才取下一帧）"
                    : "运行模式：手动（点「开始」或 Test 取一张）");
        }

        /// <summary>工具栏「开始」。</summary>
        private void btnRunStart_Click(object sender, EventArgs e)
        {
            if (!_autoMode)
            {
                // 手动：跑一张。走的是 Test 那条路（同一套耗时日志），不是另写一份。
                userControl_NodeMenu1.RunOnce();
                SyncRunUi(true);
                return;
            }

            var editor = Shared.nodeEditor;
            if (editor == null) { Shared.loglist?.AddLog("画布还没准备好，稍后再点「开始」"); return; }

            int total = 0, started = 0;
            foreach (STNode node in editor.Nodes)
            {
                var src = node as ImageSource;
                if (src == null) continue;
                total++;
                if (src.StartAutoRun("工具栏「开始」")) started++;
            }

            if (total == 0) { Shared.loglist?.AddLog("画布上没有图像源节点，无法开始"); return; }
            if (started == 0)
                Shared.loglist?.AddLog("没有图像源能进入自动运行：自动模式需要「USB相机」来源"
                    + "（本地图片没有新帧、海康相机走外部触发，请切回「手动」）");

            SyncRunUi(true);
        }

        /// <summary>工具栏「结束」：停掉画布上所有图像源的自动运行（没在跑时什么也不做）。</summary>
        private void btnRunStop_Click(object sender, EventArgs e)
        {
            Vision_Discovery.ImageScr.ImageSource.StopAllContinuous("工具栏「结束」");
            SyncRunUi(true);
        }

        #endregion
    }
}
