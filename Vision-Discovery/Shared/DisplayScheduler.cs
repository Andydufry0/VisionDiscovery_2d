using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Vision_Discovery
{
    /// <summary>
    /// 显示调度器：把"算"和"显"拆成两条线。
    /// <para>
    /// · 计算线（UI 线程同步，Test 秒表只包这段）：各算子算完后只把"要显示的 Mat"
    ///   登记给本调度器，不做 Mat→Bitmap、不碰控件；<br/>
    /// · 绘制/显示线（后台线程 + UI 线程，不进秒表）：本类在后台线程统一完成
    ///   Clone 交接 → ToBitmap → 叠加绘制(GDI+)，完成后切回 UI 线程只做控件赋值。
    /// </para>
    /// <para>
    /// 三个机制：<br/>
    /// 1) 帧合并：同一显示目标（结果图 / 同名小窗）只保留最新一次提交。一帧内
    ///    多个算子往同一张结果图上叠加内容，最后只转一次 Bitmap（累积着绘制）；<br/>
    /// 2) Clone 交接：登记的 Mat 都是复用缓冲（mResultMat / 节点输出图），后台线程
    ///    读之前先 Clone 一份，防止处理期间被下一帧覆盖；叠加层画在快照上，
    ///    共享画布 mResultMat 保持纯净（无残影、下游零污染）；<br/>
    /// 3) 安静期 + 丢帧：最后一次提交后 QUIET_MS 内无新提交才处理（同步连跑时
    ///    天然批处理合并）；处理时若又积压了新批次，旧批次整体丢弃，显示永远追最新帧。
    /// </para>
    /// </summary>
    public static class DisplayScheduler
    {
        /// <summary>安静期：最后一次提交后等这么久没有新提交，才认为"一帧结束"。</summary>
        private const int QUIET_MS = 10;

        private class Request
        {
            public string Title;         // "result"（结果图）或节点 Title（小窗）
            public string Owner;         // 提交者标识：同一目标上【同 Owner 只保留最新】（替换），
                                          // 【不同 Owner 全部保留】（多算子累积绘制到同一张结果图）
            public Mat Mat;              // 要显示的图。小窗为入队时克隆的【快照】（Owns=true）；
                                          // 结果图为共享画布 mResultMat，处理时再 Clone 交接
            public bool Owns;            // true = 本请求持有 Mat 快照，处理完负责释放
            public bool Display;         // false = 移除同名小窗（无图可转）
            public bool IsResult;        // true = 结果图（右下面板 result 窗口 + 右上角图框）
            public Action<Graphics> Overlay;  // 叠加绘制：后台线程在快照 Bitmap 上用 GDI+ 执行
        }

        private static readonly object _lock = new object();
        private static readonly List<Request> _queue = new List<Request>();
        private static readonly AutoResetEvent _wake = new AutoResetEvent(false);
        private static long _lastSubmitTicks;
        private static bool _started;

        /// <summary>
        /// 结果图交接用的复用缓冲（只有 <see cref="Loop"/> 这个后台线程用，无并发）。
        /// <para>
        /// 原来每批都 <c>mat.Clone()</c>：5MP 三通道实测 8~9ms，其中一多半不是拷贝本身，
        /// 而是"新分配 15MB 触发的缺页"；而这块内存在整条计算链跑的同时被反复申请/丢弃，
        /// 会抢内存带宽、把 Test 耗时顶出长尾。<c>CopyTo</c> 进复用缓冲只要 3ms 左右，
        /// 且不产生大对象堆压力。
        /// </para>
        /// </summary>
        private static Mat _snapBuf;

        /// <summary>
        /// 是否关掉每批的"UI 耗时"日志。连续取图时一帧一条会把日志刷满，图像源开连续模式期间置 true。
        /// </summary>
        public static volatile bool QuietTimingLog;

        /// <summary>登记结果图（转一次即同时刷新 result 窗口与右上角图框）。overlay 可传要画在结果图上的框/线。
        /// <paramref name="owner"/> 为提交者标识（传节点 Title）：同一目标上同 owner 只保留最新、
        /// 不同 owner 全部保留——图像源交底图、各算子交各自的框，累积绘制到同一张结果图上。
        /// <para>mat 为共享画布 mResultMat（复用缓冲）：后台线程处理时再 Clone 交接，提交后同步链</para>
        /// <para>即可返回，不占 Test 秒表。</para>
        /// </summary>
        public static void SubmitResult(Mat mat, Action<Graphics> overlay = null, string owner = null)
        {
            Enqueue(new Request { Title = "result", Owner = owner ?? "?", Mat = mat, Owns = false, Display = true, IsResult = true, Overlay = overlay });
        }

        /// <summary>登记节点小窗。<paramref name="display"/> 为 false 时移除同名小窗（可传 null 图）。
        /// <para>小窗图多为节点本地画布（using / finally / owned 名单管理生命周期，方法返回即释放），
        /// 因此这里在【入队时】就 Clone 一份快照交接给后台线程——节点代码无需关心显示时序，
        /// 该释放释放。Clone 只在 display=true（勾了小窗显示）时发生，不勾选零开销。</para>
        /// </summary>
        public static void SubmitWindow(string title, Mat mat, bool display, Action<Graphics> overlay = null)
        {
            Mat snapshot = null;
            if (display)
            {
                if (mat == null || mat.IsDisposed || mat.Empty()) return;
                try { snapshot = mat.Clone(); } catch { }
                if (snapshot == null) return;
            }
            Enqueue(new Request { Title = title, Owner = title, Mat = snapshot, Owns = true, Display = display, IsResult = false, Overlay = overlay });
        }

        private static void Enqueue(Request r)
        {
            if (r.Display && (r.Mat == null || r.Mat.IsDisposed || r.Mat.Empty())) return;

            lock (_lock)
            {
                if (!r.Display)
                {
                    // 隐藏请求优先：清掉同目标的其余请求，只保留这条（移除同名小窗）
                    _queue.RemoveAll(q => q.IsResult == r.IsResult && q.Title == r.Title);
                }
                else
                {
                    // 帧合并：同一目标上【同一提交者】只保留最新（重复 Test / 同类覆盖）；
                    // 【不同提交者】全部保留——一次运行里图像源、各算子都往同一张结果图上
                    // 绘制，全部累积在一起，处理时只转一次 Bitmap。
                    for (int i = _queue.Count - 1; i >= 0; i--)
                    {
                        var q = _queue[i];
                        // 被替换掉的旧快照由这里负责释放，避免堆积
                        if (q.IsResult == r.IsResult && q.Title == r.Title && q.Owner == r.Owner)
                        {
                            if (q.Owns && q.Mat != null) { try { q.Mat.Dispose(); } catch { } }
                            _queue.RemoveAt(i);
                        }
                    }
                }
                _queue.Add(r);
                _lastSubmitTicks = System.Diagnostics.Stopwatch.GetTimestamp();
                if (!_started)
                {
                    _started = true;
                    var t = new Thread(Loop) { IsBackground = true, Name = "DisplayScheduler" };
                    t.Start();
                }
            }
            _wake.Set();
        }

        private static void Loop()
        {
            while (true)
            {
                _wake.WaitOne(50);   // 最长等 50ms 兜底唤醒（防止丢信号）

                List<Request> batch = null;
                // 安静期判断：队列非空且最后一次提交已过去 QUIET_MS，才取走整批处理
                while (true)
                {
                    lock (_lock)
                    {
                        if (_queue.Count == 0) break;
                        double sinceMs = (System.Diagnostics.Stopwatch.GetTimestamp() - _lastSubmitTicks)
                                         * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
                        if (sinceMs >= QUIET_MS)
                        {
                            batch = new List<Request>(_queue);
                            _queue.Clear();
                            break;
                        }
                    }
                    Thread.Sleep(2);
                }

                if (batch == null || batch.Count == 0) continue;
                ProcessBatch(batch);
            }
        }

        private static void ProcessBatch(List<Request> batch)
        {
            var swAll = System.Diagnostics.Stopwatch.StartNew();

            // 按显示目标（IsResult + Title）分组：同一目标的多次提交（图像源交底图、
            // 各算子交各自的 overlay）共享一次 Clone+ToBitmap，再按提交顺序依次执行
            // 所有 overlay——一次转图，多算子累积绘制到同一张结果图/小窗图上。
            var groups = new List<List<Request>>();
            foreach (var r in batch)
            {
                var g = groups.Find(x => x[0].IsResult == r.IsResult && x[0].Title == r.Title);
                if (g == null) { g = new List<Request>(); groups.Add(g); }
                g.Add(r);
            }

            foreach (var g in groups)
            {
                string title = g[0].Title;
                bool isResult = g[0].IsResult;

                // 隐藏小窗请求（Display=false，无图）：不转图，直接切 UI 线程移除同名窗口
                if (!g[g.Count - 1].Display)
                {
                    ReleaseGroupMats(g);
                    UIInvoke(() => Shared.ShowNodeWindow(title, null, false));
                    continue;
                }

                // 取该目标最新的有效 Mat（同目标后提交的优先）
                Request chosen = null;
                for (int i = g.Count - 1; i >= 0; i--)
                {
                    if (g[i].Mat != null && !g[i].Mat.IsDisposed && !g[i].Mat.Empty()) { chosen = g[i]; break; }
                }
                if (chosen == null) { ReleaseGroupMats(g); continue; }

                // 1) 后台 ToBitmap（全图大头，不占 Test 秒表）
                //    小窗：入队时已 Clone 好快照，直接用；
                //    结果图：共享画布 mResultMat 是复用缓冲，这里先快照一份防下一帧覆盖 ——
                //    用复用缓冲 CopyTo（不销毁、不申请新内存），别用 Clone。
                Mat snapshot = chosen.Mat;
                Bitmap bmp = null;
                if (!chosen.Owns)
                {
                    try
                    {
                        if (_snapBuf == null || _snapBuf.IsDisposed ||
                            _snapBuf.Size() != chosen.Mat.Size() || _snapBuf.Type() != chosen.Mat.Type())
                        {
                            if (_snapBuf != null) { try { _snapBuf.Dispose(); } catch { } }
                            _snapBuf = new Mat(chosen.Mat.Size(), chosen.Mat.Type());
                        }
                        chosen.Mat.CopyTo(_snapBuf);
                        snapshot = _snapBuf;      // 复用缓冲：有效但绝不在这里释放
                    }
                    catch { snapshot = null; }
                }
                if (snapshot != null && !snapshot.IsDisposed)
                {
                    try { bmp = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(snapshot); }
                    catch { }
                }
                if (bmp == null) { ReleaseGroupMats(g); continue; }

                // 2) 依次执行所有提交者的 overlay（GDI+ 累积画在快照 Bitmap 上，
                //    共享画布 mResultMat 保持纯净：无残影、下游零污染）
                foreach (var r in g)
                {
                    if (r.Overlay == null) continue;
                    try { using (var gr = Graphics.FromImage(bmp)) r.Overlay(gr); }
                    catch { }
                }

                // 3) 切 UI 线程只做控件赋值（Bitmap 所有权随之移交）
                Bitmap done = bmp;
                if (isResult)
                    UIInvoke(() => Shared.CommitSharedBitmap("result", done));
                else
                    UIInvoke(() => Shared.ShowNodeWindow(title, done, true));

                // 4) 释放本组持有的一次性快照（未选中的旧快照也一并释放，防止堆积）
                ReleaseGroupMats(g);
            }

            if (!QuietTimingLog) Log($"UI 耗时: {swAll.Elapsed.TotalMilliseconds:F2} ms");
        }

        /// <summary>释放请求组内持有的小窗快照（Display=false 隐藏 / 未选中 / 处理完）。</summary>
        private static void ReleaseGroupMats(List<Request> g)
        {
            foreach (var r in g)
            {
                if (r.Owns && r.Mat != null)
                {
                    try { r.Mat.Dispose(); } catch { }
                    r.Mat = null;
                }
            }
        }

        /// <summary>把动作切到 UI 线程执行；控件不可用时退化为当前线程直接执行。</summary>
        private static void UIInvoke(Action a)
        {
            Control inv = Shared.picbox;
            if (inv == null || !inv.IsHandleCreated)
            {
                var p2 = Shared.splitContainer != null ? Shared.splitContainer.Panel2 : null;
                if (p2 != null && p2.IsHandleCreated) inv = p2;
                else inv = null;
            }
            if (inv == null)
            {
                try { a(); } catch { }
                return;
            }
            try { inv.BeginInvoke(a); }
            catch { try { a(); } catch { } }
        }

        private static void Log(string message)
        {
            var log = Shared.loglist;
            if (log == null) return;
            try
            {
                if (log.IsHandleCreated && log.InvokeRequired)
                    log.BeginInvoke((Action)(() => { try { log.AddLog(message); } catch { } }));
                else if (log.IsHandleCreated)
                    log.AddLog(message);
            }
            catch { }
        }
    }
}
