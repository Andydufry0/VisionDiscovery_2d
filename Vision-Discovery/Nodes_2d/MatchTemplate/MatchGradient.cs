using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Vision_Discovery.NodesEdit;
using Vision_Discovery.Edge_Match;
using EdgeMatchTool.Core;

namespace Vision_Discovery.MatchTemplate
{
    [STNode("")]
    internal class MatchGradient : STNode
    {
        private STNodeOption inMat;
        private STNodeOption outMat;
        private Mat inMatdata;
        private CheckBox2 displayCheckBox;
        // 「创建模板」窗体（左下角 ✎ 打开，里面建好的模板会被本节点取用）
        private TemplateEditorForm _tplForm;

        // ---- 匹配参数（对应 EdgeMatcher.Options / EdgeTemplate.Options）----
        // setter 一律做范围钳制：属性面板是手输的，NaN / 空 / 超范围都会一路传到算法里。
        // 例如「贪婪度」填 1.0 会让提前终止公式里 (1-greediness) 变成除以 0；
        // 「角度范围」填 0 会让角度列表为空、永远匹配不到。钳在这里比在算法里逐个判断省事。
        private float similarity = 0.7f;
        [STNodeProperty("相似度", "最低匹配分数(0~1)")]
        public float _Similarity
        {
            get => similarity;
            set
            {
                float v = float.IsNaN(value) ? 0.7f : Math.Clamp(value, 0f, 1f);
                if (v == similarity) return;
                similarity = v;
                if (inMatdata != null) RunMatch();
            }
        }

        private double angleStart = -180;
        [STNodeProperty("起始角度", "搜索起始角度(度)")]
        public double _AngleStart
        {
            get => angleStart;
            set
            {
                double v = double.IsNaN(value) || double.IsInfinity(value) ? 0 : value;
                if (v == angleStart) return;
                angleStart = v;
                if (inMatdata != null) RunMatch();
            }
        }

        private double angleExtent = 360;
        [STNodeProperty("角度范围", "搜索角度范围(度)")]
        public double _AngleExtent
        {
            get => angleExtent;
            set
            {
                // 下限 0.1：0 或负数等于"不搜索任何角度"，结果恒为未找到，现场会以为是算法坏了
                double v = double.IsNaN(value) || double.IsInfinity(value) ? 360 : Math.Abs(value);
                if (v < 0.1) v = 0.1;
                if (v == angleExtent) return;
                angleExtent = v;
                if (inMatdata != null) RunMatch();
            }
        }

        private float edgeThreshold = 40f;
        [STNodeProperty("边缘阈值", "梯度幅值阈值（建模与匹配共用）")]
        public float _EdgeThreshold
        {
            get => edgeThreshold;
            set
            {
                float v = float.IsNaN(value) ? 40f : Math.Clamp(value, 1f, 1000f);
                if (v == edgeThreshold) return;
                edgeThreshold = v;
                if (inMatdata != null) RunMatch();
            }
        }

        private float greediness = 0.9f;
        [STNodeProperty("贪婪度", "提前终止激进程度(0~1)")]
        public float _Greediness
        {
            get => greediness;
            set
            {
                // 上限 0.99：1.0 会让阈值公式里的分母 (1-g) 变 0
                float v = float.IsNaN(value) ? 0.9f : Math.Clamp(value, 0f, 0.99f);
                if (v == greediness) return;
                greediness = v;
                if (inMatdata != null) RunMatch();
            }
        }

        private int templatePoints = 800;
        [STNodeProperty("模板点数", "模板保留的最大边缘点数（建模时生效）")]
        public int _TemplatePoints
        {
            get => templatePoints;
            set
            {
                // 下限 8：太小等于没有模板；0/负数会让模板构建里 new float[负] 抛异常
                int v = Math.Clamp(value, 8, 8000);
                if (v == templatePoints) return;
                templatePoints = v;
            }
        }

        // ---- 结果绘制（颜色 + 线条粗细），供属性面板选择 ----
        private Color _Color1 = Color.Yellow; // 默认的 DescriptorType 不支持颜色显示，需要扩展
        [STNodeProperty("框线颜色", "匹配结果框/十字/分数文字的颜色", DescriptorType = typeof(DescriptorForColor))]
        public Color BoxColor
        {
            get { return _Color1; }
            set { _Color1 = value; if (inMatdata != null) RunMatch(); }
        }

        private int lineWidth = 2;
        [STNodeProperty("框线粗细", "匹配结果框/十字线条的粗细(像素)")]
        public int _LineWidth
        {
            get { return lineWidth; }
            set { lineWidth = Math.Clamp(value, 1, 32); if (inMatdata != null) RunMatch(); }
        }

        // ---- 匹配器实例缓存 ----
        // 不能每帧 new EdgeMatcher：它内部持有搜索图金字塔（5MP 图要两份 float[w*h]，约 40MB），
        // 复用同一个实例时靠 GrayPyramid.Reuse 原地重填内容，只重算降采样、不重新分配。
        // 每帧 new 的代价是每帧 40MB 大对象分配 → 频繁 LOH/gen2 回收 → 偶发几十毫秒卡顿，
        // 而且金字塔缓冲一次都用不上第二帧。（实测节点整链 20ms+ 里有一半是这个。）
        private EdgeMatcher _matcher;
        private EdgeTemplate _matcherTpl;
        private float _mMinScore, _mEdgeThreshold, _mGreediness;
        private double _mAngleStart, _mAngleExtent;

        /// <summary>取可复用的匹配器：模板或参数变了才重建。</summary>
        private EdgeMatcher GetMatcher(EdgeTemplate tpl)
        {
            if (_matcher != null
                && ReferenceEquals(_matcherTpl, tpl)
                && _mMinScore == similarity
                && _mAngleStart == angleStart
                && _mAngleExtent == angleExtent
                && _mEdgeThreshold == edgeThreshold
                && _mGreediness == greediness)
                return _matcher;

            var opt = new EdgeMatcher.Options
            {
                MinScore = similarity,
                AngleStart = angleStart,
                AngleExtent = angleExtent,
                EdgeThreshold = edgeThreshold,
                Greediness = greediness,
            };
            bool tplChanged = !ReferenceEquals(_matcherTpl, tpl);
            _matcher = new EdgeMatcher(tpl, opt);
            _matcherTpl = tpl;
            _mMinScore = similarity; _mAngleStart = angleStart; _mAngleExtent = angleExtent;
            _mEdgeThreshold = edgeThreshold; _mGreediness = greediness;

            // 模板带掩膜时在日志里说一句。只在**模板换了**的时候打，不是每次重建匹配器都打 ——
            // 属性面板拖一下「相似度」滑块就会重建一次，那种情况每帧刷一行没有意义。
            // 现场排查「为什么这块干扰没进模板」时，这一行能省掉半小时。
            if (tplChanged && tpl.HasMask)
            {
                // 层数/粗层点数一起报：现场「加了掩膜变慢」十有八九是掩膜把最粗那层吃空了，
                // 粗扫被迫在更细的层上做（位置数 ×4），看这两个数字就知道。
                string shape = tpl.Levels.Count > 0
                    ? $"，金字塔 {tpl.Levels.Count} 层，粗扫层 {tpl.Levels[^1].Count} 点"
                    : "，模板没有可用层（掩膜把整块区域都遮住了）";
                Shared.loglist.AddLog($"{Title}:模板带掩膜 —— 忽略 {tpl.Mask.IgnoredRatio():P1} 区域，" +
                    $"第0层挡掉 {tpl.MaskedPoints} 个边缘点{shape}");
            }
            return _matcher;
        }

        private bool drawResult = true;
        [STNodeProperty("绘制结果", "是否在结果图片上绘制匹配到的位置框")]
        public bool _DrawResult
        {
            get { return drawResult; }
            set { drawResult = value; if (inMatdata != null) RunMatch(); }
        }

        // ---- 是否输出纠偏图 ----
        // 纠偏要把整帧做一次仿射：5MP 灰度实测 4.4~4.7ms（预分配目标时 3.97ms），
        // 比整个匹配的三分之一还多。而现场有一半用法根本不需要那张图 ——
        // 下游只是读位姿（X/Y/角度）去驱动机械手或判定 OK/NG 时，这张图纯属白算。
        //
        // 关掉之后不是"不纠偏"，而是「把位姿交给下游、图原样透传」：
        // 日志里 X/Y/角度照样输出，下游要测量就自己用位姿做坐标变换（Halcon 的
        // affine_trans_region 就是这个路数，比整帧重采样还少一次插值损失）。
        // 默认开 = 行为与老版本完全一致，老工程升级上来不会变。
        private bool alignOutput = true;
        [STNodeProperty("输出纠偏图", "开：输出把产品搬回标准位姿的图；关：原图透传（省掉整帧仿射，位姿仍记录在日志）")]
        public bool _AlignOutput
        {
            get { return alignOutput; }
            set
            {
                if (value == alignOutput) return;
                alignOutput = value;
                if (inMatdata != null) RunMatch();
            }
        }

        // ---- 小窗显示节流 ----
        // 每次提交小窗都要在本线程对整幅 5MP 纠偏图做一次 Clone（实测 2.9ms），
        // 后台还要 ToBitmap（3 通道 5.45ms）。Clone 这一步压在计算链上，纯粹是为了"让人看见"。
        //
        // 产线 30~60fps 时人眼分辨不出 10fps 和 60fps 的差别，但每秒多出来的
        // 上百 MB Mat/Bitmap 分配会把 GC 推进 gen2 —— 表现为"平时很快、每隔几秒卡一下"，
        // 这种抖动在产线上比平均慢 2ms 危险得多。所以：同一状态内按最小间隔提交。
        //
        // 状态一变必须立刻刷新：否则匹配已经失败、窗口还停在上一帧"找到"的框上，
        // 这比不刷新严重得多（现场会照着那张框去调机）。
        private const int WindowMinIntervalMs = 100;
        private long _lastWinTick;
        private int _lastWinState;   // 0=未提交 1=找到 2=未找到

        /// <summary>本次是否该提交小窗（同状态内按 <see cref="WindowMinIntervalMs"/> 节流，状态变化立即放行）。</summary>
        private bool ShouldSubmitWindow(int state)
        {
            long now = Stopwatch.GetTimestamp();
            if (state != _lastWinState)
            {
                _lastWinState = state;
                _lastWinTick = now;
                return true;
            }
            if ((now - _lastWinTick) * 1000.0 / Stopwatch.Frequency < WindowMinIntervalMs) return false;
            _lastWinTick = now;
            return true;
        }

        /// <summary>未勾选小窗：移除同名窗口（状态归零，下次勾选立刻刷新）。</summary>
        private bool _winHidden;
        private void HideWindow()
        {
            _lastWinState = 0;
            // 每帧投一次"隐藏"请求纯属浪费：调度器要跨线程唤醒、排一遍队列、
            // 再到 UI 线程上把控件树找一遍。真正需要发的时候就一次 —— 从"显示"翻成"隐藏"的那一帧。
            if (_winHidden) return;
            _winHidden = true;
            DisplayScheduler.SubmitWindow(Title, null, false);
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "3-模板匹配";

            // 单输入 / 单输出，均为 Mat（与图像源、其它节点保持一致）
            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            outMat = this.OutputOptions.Add("OUT", typeof(Mat), false);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);

            displayCheckBox = new CheckBox2();
            this.Controls.Add(displayCheckBox);

            // 左下角“创建模板”按钮（与其它节点一致的 ✎ 小控件），点一下打开“创建模板”窗体
            var ctrl = new STNodeControl();
            ctrl.Text = "✎";
            ctrl.Location = new System.Drawing.Point(0, 23);
            ctrl.Width = 15;
            ctrl.Height = 15;
            ctrl.Font = new System.Drawing.Font("Segoe UI Symbol", 6.0f);
            this.Controls.Add(ctrl);
            ctrl.MouseClick += new MouseEventHandler(ctrl_MouseClickCreate);

            similarity = 0.7f; angleStart = -180; angleExtent = 360;
            edgeThreshold = 40f; greediness = 0.9f; templatePoints = 800;
            _Color1 = Color.Yellow; lineWidth = 2;
            alignOutput = true; drawResult = true;
            _lastWinState = 0; _lastWinTick = 0;
        }

        // 左下角 ✎：打开“创建模板”窗体（在窗体里打开模板图 → 框选区域 → ③ 创建模板）
        void ctrl_MouseClickCreate(object sender, MouseEventArgs e)
        {
            if (_tplForm == null || _tplForm.IsDisposed)
            {
                _tplForm = new TemplateEditorForm();
                // 让窗体里的「当前图片」按钮能拿到本节点最新接收到的图像
                _tplForm.GetCurrentImage = () => inMatdata;
            }
            // 建模参数跟随属性面板：每次打开都同步一次，改完属性再打开即生效
            _tplForm.MaxPoints = templatePoints;
            _tplForm.EdgeThreshold = edgeThreshold;

            if (_tplForm.Visible)
                _tplForm.BringToFront();
            else
                _tplForm.Show();
        }

        void op_DataTransfer(object sender, STNodeOptionEventArgs e)
        {
            // 连线建立/断开，以及上游每次推送新数据都会触发该事件
            if (e.Status == ConnectionStatus.Connected)
            {
                if (sender == inMat && e.TargetOption.Data != null)
                {
                    inMatdata = (Mat)e.TargetOption.Data;
                    RunMatch();
                }
            }
            else
            {
                if (sender == inMat) inMatdata = null;
            }
        }

        /// <summary>
        /// 匹配执行锁。
        ///
        /// RunMatch 有两条触发路径：相机/上游推数据（采集线程）和属性面板改参数（UI 线程）。
        /// 两边同时进来会共用同一个 <c>_matcher</c> 实例 —— 它内部持有搜索图金字塔缓冲，
        /// 并发使用不是"结果不准"而是直接抛
        /// "Operations that change non-concurrent collections must have exclusive access"。
        /// 加锁之后，第二条路径排队等前一条跑完，结果永远是完整的。
        /// </summary>
        private readonly object _runLock = new object();

        /// <summary>灰度转换缓冲（跨帧复用，避免每帧往 LOH 里塞 5MB）。</summary>
        private byte[] _grayBuf;

        /// <summary>上次已经打过日志的「跳过/降级」原因。同一条原因连续出现时不再重复写。</summary>
        private string _lastLoggedIssue;

        void RunMatch()
        {
            lock (_runLock)
            {
                RunMatchCore();
            }
        }

        /// <summary>上次是否已经为「上游空图」写过日志（同一原因只写一次，避免 30fps 刷屏）。</summary>
        private bool _emptyLogged;

        void RunMatchCore()
        {
            // 上游还没出图（刚连线/还没 Start）是常态，静默返回。
            if (inMatdata == null) return;

            // 上游推了一帧「空/已释放」的图：本帧没有可处理内容。
            //
            // 这里**故意不向下游投递**：下游大多数节点不判空，拿到空 Mat 要么抛要么算出一堆 0，
            // 比"这一帧没动作"危险得多。保持原状等价于「下游继续持有上一帧的有效图像」。
            // 但也不能像原来那样完全静默 —— 现场看到"节点不动作、日志什么都没有"，
            // 只能去怀疑算法，实际是相机丢帧或 ROI 全在画面外。
            if (inMatdata.IsDisposed || inMatdata.Empty())
            {
                if (!_emptyLogged)
                {
                    _emptyLogged = true;
                    Shared.loglist.AddLog($"{Title}:上游传下来的图为空或已释放，本帧跳过（下游保持上一帧数据；" +
                        $"检查相机是否丢帧 / ROI 是否越界）");
                }
                return;
            }
            _emptyLogged = false;

            Mat outImg = null;
            Mat tmpGray = null;

            try
            {
                // 取模板：优先用内存中"当前激活"的；若内存为空，回退加载磁盘
                var tpl = TemplateStore.Current ?? TemplateStore.Load();
                if (tpl == null)
                {
                    // 没有模板，直接传原图给下游（零拷贝引用透传，不克隆）
                    Shared.loglist.AddLog($"{Title}:无模板，直接输出原图");
                    outMat.TransferData(inMatdata);
                    if (displayCheckBox.Checked)
                    {
                        if (ShouldSubmitWindow(2)) { _winHidden = false; DisplayScheduler.SubmitWindow(Title, inMatdata, true); }
                    }
                    else HideWindow();
                    return;
                }

                GetGray(inMatdata, out byte[] gdata, out int w, out int h, out tmpGray);

                var matcher = GetMatcher(tpl);
                MatchResult res = matcher.Match(gdata, w, h);

                // 输入被挡下来（空图/尺寸对不上/模板没点）时，光说"未找到"现场查不出原因，
                // 把 matcher 记的具体原因一起打出来。
                // 同一个原因只在第一次出现时写日志：产线连续跑 30fps，每帧都写会把日志刷爆、盘写满，
                // 反而把真正有用的首条信息淹掉。
                string issue = matcher.LastError ?? matcher.LastWarning;
                if (issue != null && issue != _lastLoggedIssue)
                {
                    _lastLoggedIssue = issue;
                    Shared.loglist.AddLog($"{Title}:{issue}");
                }
                else if (issue == null) _lastLoggedIssue = null;

                if (res != null && res.Found)
                {
                    // 纠偏目标位置：建模板时模板中心在模板图上的坐标。
                    // 兼容旧模板（TplCenterX/Y 未记录时为 0）：退化为图片中心。
                    float targetX, targetY;
                    if (tpl.TplCenterX == 0f && tpl.TplCenterY == 0f)
                    {
                        targetX = inMatdata.Width * 0.5f;
                        targetY = inMatdata.Height * 0.5f;
                    }
                    else
                    {
                        targetX = tpl.TplCenterX;
                        targetY = tpl.TplCenterY;
                    }

                    // 1) 纠偏：直接在灰度输入图上做仿射。
                    //    · 1 通道比彩色画布少 2/3 像素量，WarpAffine 快约 3 倍；
                    //    · 与图像源输出口径一致（图像源本来就传灰度下来），下游拿到的就是灰度纠偏图；
                    //    · WarpAffine 只读 src，输入图绝不被绘制，下游零污染。
                    Mat M = null;
                    long tAlign = Stopwatch.GetTimestamp();
                    try
                    {
                        var cornersF = res.Corners();

                        // 关掉「输出纠偏图」时原图零拷贝透传：位姿照常记在日志里，整帧仿射
                        // （5MP 灰度实测 4.4~4.7ms）整块省掉。M 保持 null，画框/小窗走原坐标分支。
                        if (alignOutput)
                            outImg = AlignImage(inMatdata, res, targetX, targetY, out M);
                        else
                            outImg = inMatdata;

                        double alignMs = (Stopwatch.GetTimestamp() - tAlign) * 1000.0 / Stopwatch.Frequency;

                        // 2) 结果图片：直接用 OpenCV 在共享彩色画布上画框（与图像源底图累积）
                        //    mResultMat 归图像源维护；如果这一帧上游没交底图（比如直接连了别的节点），
                        //    这里是 null，画上去会抛 —— 跳过绘制但结果照常往下传，不能因为画不出来就断链。
                        if (drawResult && Shared.mResultMat != null && !Shared.mResultMat.Empty())
                        {
                            Cv2.Polylines(Shared.mResultMat,
                                new[] { cornersF.Select(p => new OpenCvSharp.Point((int)Math.Round(p.X), (int)Math.Round(p.Y))).ToArray() },
                                true, Shared.ColorToScalar(_Color1), lineWidth, LineTypes.Link8);
                        }
                        DisplayScheduler.SubmitResult(Shared.mResultMat, null, Title);

                        // 3) 小窗专用：只登记，ToBitmap + GDI+ 画框都由显示调度器后台完成
                        if (displayCheckBox.Checked)
                        {
                            // 节流：SubmitWindow 入队时要在本线程 Clone 整幅 5MP 图（实测 2.9ms），
                            // 这是纯显示开销却压在计算链上。同状态 100ms 一次，肉眼无差别。
                            if (ShouldSubmitWindow(1))
                            {
                                _winHidden = false;
                                var tPts = CornerPoints(cornersF, M);
                                DisplayScheduler.SubmitWindow(Title, outImg, true, g =>
                                {
                                    using (var pen = new System.Drawing.Pen(_Color1, lineWidth))
                                    {
                                        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                                        g.DrawPolygon(pen, tPts);
                                    }
                                });
                            }
                        }
                        else
                        {
                            // 隐藏同名小窗（不需要转图）
                            HideWindow();
                        }

                        Shared.loglist.AddLog($"{Title}:找到 分数={res.Score:F3} 角度={res.AngleDeg:F1}° 位置=({res.X:F0},{res.Y:F0})→({targetX:F0},{targetY:F0}) 耗时={res.ElapsedMs:F1}ms（粗扫 {matcher.CoarseMs:F1} / 细化 {matcher.RefineMs:F1} / 梯度 {matcher.GradMs:F1}）" +
                            (M != null ? $"纠偏 {alignMs:F1}ms" : "未纠偏（「输出纠偏图」已关）"));
                    }
                    finally
                    {
                        // 必须 finally：上面任何一步抛异常（画框失败、显示队列满）都会漏掉这个 Mat，
                        // 连续跑几分钟就是几十块 5MP 图像泄漏。
                        M?.Dispose();
                    }
                }
                else
                {
                    // 匹配失败，输出原图给下游（零拷贝引用透传，无绘制）。
                    // 把最高分也报出来：0.69 和 0.20 是两种完全不同的现场问题
                    // （前者是阈值设高了，后者是产品放偏/光照变了），只说"未找到"没法判断。
                    string why = res == null
                        ? (matcher.LastError ?? "无候选")
                        : $"最高分 {res.Score:F3} < 阈值 {similarity:F2}";
                    Shared.loglist.AddLog($"{Title}:未找到匹配（{why}），输出原图");
                    outImg = inMatdata;
                    if (displayCheckBox.Checked)
                    {
                        // 状态从「找到」翻成「未找到」时 ShouldSubmitWindow 会立刻放行，
                        // 窗口不会停在上一帧那个已经失效的框上。
                        if (ShouldSubmitWindow(2)) { _winHidden = false; DisplayScheduler.SubmitWindow(Title, inMatdata, true); }
                    }
                    else HideWindow();
                }
            }
            catch (Exception ex)
            {
                Shared.loglist.AddLog($"{Title}:异常 {ex.Message}");
                // 只有"本节点自己临时 new 出来的图"才释放。未找到匹配的分支里 outImg 就是上游那张图，
                // 无条件 Dispose 会把上游 ImageSource 的输出缓冲释放掉，
                // 下游拿到的就是一块野指针，表现为几步之后随机崩 —— 这类问题极难定位。
                // _alignBuf 是跨帧复用的纠偏缓冲，同理不能在这里释放（下一帧还要往里写）。
                if (!ReferenceEquals(outImg, inMatdata) && !ReferenceEquals(outImg, _alignBuf)) outImg?.Dispose();
                // 异常也保证下游拿到图：原图零拷贝透传
                outImg = inMatdata;
                if (displayCheckBox.Checked)
                {
                    if (ShouldSubmitWindow(2)) { _winHidden = false; DisplayScheduler.SubmitWindow(Title, inMatdata, true); }
                }
                else HideWindow();
            }
            finally
            {
                tmpGray?.Dispose();
            }

            // 注意：不 Dispose，让下游节点管理生命周期
            outMat.TransferData(outImg);
        }

        /// <summary>
        /// 根据匹配结果对图片进行纠偏：把产品"搬回"建模板时的标准位置和姿态。
        /// 先以匹配中心为轴旋转 AngleDeg，再平移，使匹配中心落在建模板时记录的模板中心上。
        /// <para>
        /// AngleDeg 是屏幕顺时针角：产品顺时针偏了 AngleDeg；
        /// OpenCV GetRotationMatrix2D 正角在图像坐标系是视觉逆时针，
        /// 故直接取正角即可把产品转回标准姿态（与建模板时 CropRotated 的 +rr.Angle 一致）。
        /// </para>
        /// </summary>
        /// <summary>
        /// 纠偏输出缓冲（跨帧复用）。
        ///
        /// <b>这里每帧 new 一个 Mat 是曾经最贵的一处开销。</b> 5MP 灰度 = 5MB，跑 30fps 就是 150MB/s。
        /// 节点把 new 出来的图交给 <c>outMat.TransferData</c> 之后就不再持有引用，而 STNode 换掉
        /// <c>Data</c> 时不会释放上一份，下游也只读不释放 —— 于是**每帧漏一张整幅图**。
        /// 实测（2.jpg 2592×1944，连跑 100 帧）：私有内存 115MB → 213MB，且后 10 帧的中位耗时
        /// 从 11.8ms 涨到 29.5ms。表现就是「刚启动很快，跑一会儿越来越慢」，而匹配失败的帧
        /// 走的是原图透传分支、不 new，所以看起来像是「加了掩膜才变慢」。
        ///
        /// 改成复用缓冲后：分配只在尺寸/类型变化时发生一次，内存持平，耗时也持平。
        /// 与图像源的 <c>Shared.mResultMat</c> 同一套约定：下游当帧同步消费，不跨帧持有。
        /// </summary>
        private Mat _alignBuf;

        private Mat AlignImage(Mat src, MatchResult res, float targetX, float targetY, out Mat transformMatrix)
        {
            // 匹配结果异常（NaN/Inf）时不做仿射：GetRotationMatrix2D 会产出 NaN 矩阵，
            // WarpAffine 之后整张图变全黑，下游全错但也不报错，比直接抛出来难查得多。
            if (float.IsNaN(res.X) || float.IsNaN(res.Y) || float.IsNaN(res.AngleDeg) ||
                float.IsInfinity(res.X) || float.IsInfinity(res.Y) || float.IsInfinity(res.AngleDeg))
                throw new InvalidOperationException($"匹配结果非法 X={res.X} Y={res.Y} A={res.AngleDeg}");

            // 平移量：目标位置 - 匹配中心
            float dx = targetX - res.X;
            float dy = targetY - res.Y;

            Mat M = null;
            try
            {
                // 以匹配中心为旋转中心构建仿射矩阵（GetRotationMatrix2D 返回 CV_32F）
                M = Cv2.GetRotationMatrix2D(new Point2f(res.X, res.Y), res.AngleDeg, 1.0);
                // 叠加平移量，使旋转后产品中心正好落在目标位置
                M.Set(0, 2, M.Get<float>(0, 2) + dx);
                M.Set(1, 2, M.Get<float>(1, 2) + dy);

                // 执行仿射变换，整张图一起转。
                // 目标 Mat 必须先按 src 的尺寸/类型建一次再复用，否则 OpenCV 会自己 create（=每帧分配）。
                // 写进复用缓冲而不是 new：见 _alignBuf 的注释（每帧 new 会漏整幅图）。
                if (_alignBuf == null || _alignBuf.IsDisposed
                    || _alignBuf.Width != src.Width || _alignBuf.Height != src.Height
                    || _alignBuf.Type() != src.Type())
                {
                    _alignBuf?.Dispose();
                    _alignBuf = new Mat(src.Rows, src.Cols, src.Type());
                }
                Cv2.WarpAffine(src, _alignBuf, M, new OpenCvSharp.Size(src.Width, src.Height));

                transformMatrix = M; // 调用方负责 Dispose
                return _alignBuf;
            }
            catch
            {
                // WarpAffine 抛异常时 M 还没交出去，不在这里释放就是永久泄漏
                M?.Dispose();
                throw;
            }
        }

        /// <summary>
        /// 对匹配框的四个角点施加与图片相同的仿射变换，得到纠偏后的角点坐标。
        /// 这样调试小窗只要 Clone 输出图再画框即可，无需对整张图做第二次 WarpAffine。
        /// <para>M 为 null 表示这一帧没做纠偏（「输出纠偏图」关掉），此时小窗显示的就是原图，
        /// 框也应当用原坐标 —— 拿着上一帧的 M 或者干脆不画都会让现场看错位置。</para>
        /// </summary>
        private static System.Drawing.Point[] CornerPoints(System.Drawing.PointF[] corners, Mat M)
        {
            var result = new System.Drawing.Point[corners.Length];
            if (M == null || M.IsDisposed)
            {
                for (int i = 0; i < corners.Length; i++)
                    result[i] = new System.Drawing.Point(
                        (int)Math.Round(corners[i].X), (int)Math.Round(corners[i].Y));
                return result;
            }

            float m00 = M.Get<float>(0, 0);
            float m01 = M.Get<float>(0, 1);
            float m02 = M.Get<float>(0, 2);
            float m10 = M.Get<float>(1, 0);
            float m11 = M.Get<float>(1, 1);
            float m12 = M.Get<float>(1, 2);

            for (int i = 0; i < corners.Length; i++)
            {
                float x = corners[i].X;
                float y = corners[i].Y;
                result[i] = new System.Drawing.Point(
                    (int)Math.Round(m00 * x + m01 * y + m02),
                    (int)Math.Round(m10 * x + m11 * y + m12));
            }
            return result;
        }

        // 把 Mat 转成 8-bit 灰度、行连续的字节数组（EdgeMatchTool 算法需要）
        //
        // 三件事必须做对，都是现场踩过的：
        //   1) **位深**：工业相机常出 Mono12/Mono16（CV_16U）。直接按 8 位读会把每像素两字节
        //      当成两个像素，图只剩上半部分、像素值也错位，表现为"匹配分数低得离谱"或
        //      "框画到了完全不相干的位置"，而日志里一切正常。这里统一压到 CV_8U。
        //   2) **通道**：彩色图转灰度。
        //   3) **连续性**：只有非连续 Mat（ROI 视图）才克隆；图像源给的连续缓冲零拷贝。
        //
        // 临时 Mat 通过 tmp 交回给调用方，由它 finally 释放（不能在这里 Dispose：
        // 后面 AlignImage 用的还是原始 inMatdata，但 tmp 仍被 data 缓冲之外的路径引用）。
        private void GetGray(Mat src, out byte[] data, out int w, out int h, out Mat tmp)
        {
            tmp = null;
            Mat work = src;

            if (src.Depth() != MatType.CV_8U)
            {
                work = new Mat();
                tmp = work;
                // 16U 右移 8 位（除以 256）保住动态范围；浮点/其他深度按 0~1 或 0~255 归一
                double scale = src.Depth() == MatType.CV_16U ? 1.0 / 256.0
                             : (src.Depth() == MatType.CV_16S ? 1.0 / 256.0 : 255.0);
                Cv2.ConvertScaleAbs(src, work, scale);
            }

            if (work.Channels() != 1)
            {
                var gray = new Mat();
                if (work.Channels() == 2)
                {
                    // 灰度 + Alpha（部分相机/PNG 是这种排列）：直接取灰度通道，
                    // CvtColor 的 BGR2GRAY 对 2 通道会抛。
                    Cv2.ExtractChannel(work, gray, 0);
                }
                else
                {
                    // 4 通道（BGRA）必须在转灰度前声明，用 BGR2GRAY 会抛
                    // "Invalid number of channels in input image"。带 alpha 的 PNG 读进来就是 4 通道，
                    // 现场从"打开图片"换图时很容易碰到。
                    var code = work.Channels() == 4 ? ColorConversionCodes.BGRA2GRAY
                                                      : ColorConversionCodes.BGR2GRAY;
                    Cv2.CvtColor(work, gray, code);
                }
                tmp?.Dispose();
                tmp = gray;
                work = gray;
            }

            if (!work.IsContinuous())
            {
                var c = work.Clone();
                tmp?.Dispose();
                tmp = c;
                work = c;
            }

            w = work.Cols; h = work.Rows;
            int need = w * h;

            // 跨帧复用：5MP 图每帧 new 5MB，LOH 一满就 gen2 回收，表现为每隔几秒掉一次帧
            if (_grayBuf == null || _grayBuf.Length < need) _grayBuf = new byte[need];
            data = _grayBuf;
            Marshal.Copy(work.Data, data, 0, need);
        }
    }
}
