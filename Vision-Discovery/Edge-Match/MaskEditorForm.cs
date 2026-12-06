using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using EdgeMatchTool.Core;

namespace Vision_Discovery.Edge_Match
{
    /// <summary>
    /// 掩膜绘制窗：在**转正后的模板区域图**上标出不参与建模的地方（压爪、标签、反光、背景）。
    ///
    /// <b>为什么在「转正后的 ROI 图」上画，而不是在原图上画</b>
    /// 掩膜的坐标系必须和模板点一致，而模板点是按「旋转矩形裁出来并转正」的那张图建的。
    /// 在原图上画完再反变换过去，中间隔着一次旋转插值，边界会对不上（差 1~2px，
    /// 在 45° 方向能偏 3px），而且很难解释给现场。直接看 ROI 图所见即所得，也不会错位。
    ///
    /// <b>为什么还要显示 ROI 外面的一圈</b>
    /// 干扰物经常是**压着模板边框**的（压爪夹在工件边缘、标签贴到轮廓外）。只显示 ROI 内部时，
    /// 用户想从外往里画一个多边形，起手第一点就顶在画布边上看不见落点，手感极差。
    /// 所以这里显示一张外扩了 pad 像素的「上下文图」，ROI 以外的部分画上暗色遮罩，
    /// 用户可以照常在那里落点 —— 落在 ROI 外的部分会被自动裁掉（本来也不参与建模）。
    ///
    /// <b>交互口径对齐工业软件（Halcon draw_polygon / VisionMaster / Keyence）</b>
    ///   · 左键 = 当前工具；右键 = 反向（涂抹时当橡皮、多边形时闭合）；
    ///   · 多边形：单击落顶点，双击 / 右键 / Enter / 点回起点 闭合，Esc 取消，Backspace 退一点；
    ///     闭合后仍可拖动顶点微调（拖的是「闭合前那张底图」，不会越描越脏）；
    ///   · 中键拖 / 空格+左键拖 = 平移，滚轮 = 以鼠标为中心缩放，F / 双击空白 = 适应窗口；
    ///   · 每次落笔前存快照，Ctrl+Z 逐步撤销（最多 12 步）；
    ///   · 边界内缩（腐蚀）实时预览：用户看到的就是真正生效的掩膜。
    ///
    /// <b>显示的是「腐蚀后」的掩膜，保存的是「用户原始画的」</b>
    /// 内缩只在建模时用一次，原始掩膜必须原样留住 —— 否则用户调一次内缩参数，
    /// 边界就被永久吃掉一圈，来回调几次掩膜就烂了。同理，「边缘留白」也是独立参数，
    /// 确定时才烘焙进位图。
    /// </summary>
    public sealed class MaskEditorForm : Form
    {
        private enum Tool { Paint, Erase, Rect, Polygon }

        private readonly int _w, _h;          // ROI 尺寸（掩膜位图尺寸）
        private readonly int _rx0, _ry0;      // ROI 在上下文图里的左上角偏移
        private readonly int _cw, _ch;        // 上下文图（含 ROI 外一圈）尺寸

        private readonly byte[] _raw;         // 用户画的原始掩膜：1=保留，0=忽略（不含留白/内缩）
        private readonly byte[] _eff;         // 留白 + 腐蚀后（真正生效的，用于显示与统计）
        private readonly Bitmap _image;       // 上下文灰度图（已转 32bpp）

        private readonly Canvas _canvas;
        private readonly Label _lblStatus;
        private readonly List<Button> _toolButtons = new List<Button>();
        private readonly NumericUpDown _numBrush, _numFeather, _numMargin;

        private Tool _tool = Tool.Paint;
        private int _feather;
        private int _margin;
        private float _zoom = 1f;
        private float _panX, _panY;

        // 画布变换（每次使用时重算，避免和控件尺寸变化不同步）
        private float _scale = 1f;
        private float _ox, _oy;

        private bool _dragging;
        private Point _lastImg;               // ROI 坐标（已钳制）
        private Rectangle _rubberScreen;
        private bool _rubberLive;
        private bool _eraseNow;

        private bool _panning;
        private Point _panStart;
        private float _panX0, _panY0;
        private bool _spaceDown;

        // ---- 多边形状态 ----
        // 顶点用 (float,float) 而不是 PointF：几何算子放在 TemplateMask 里（Core 层，
        // 不依赖 GDI+），那边用的是元组。
        private readonly List<(float X, float Y)> _poly = new List<(float X, float Y)>();   // ROI 坐标（可以越界，光栅化时裁）
        private bool _polyClosed;
        private byte _polyVal;                // 0 = 忽略（默认），1 = 恢复
        private byte[] _polyBase;             // 闭合前的位图快照：拖顶点时从这里重算，避免叠加
        private int _dragIdx = -1;
        private (float X, float Y) _mouseImg; // 当前鼠标 ROI 坐标
        private bool _mouseValid;

        private readonly List<byte[]> _undo = new List<byte[]>();
        private const int UndoMax = 12;

        /// <summary>
        /// 掩膜叠加层（红色 = 忽略），与 ROI 同尺寸、按需重建。
        ///
        /// 为什么不每帧逐行扫 _eff 再 FillRectangle：一块 2000×2000 的模板有 2000 行，
        /// 每行至少一次 GDI+ 调用，拖动顶点时每帧上千次调用直接把界面拖成幻灯片。
        /// 缓存成位图后每帧只有一次 DrawImage，重建只在掩膜真的变了的时候发生。
        /// </summary>
        /// <summary>窗体级共享字体（Control 不接管 Font 所有权，必须自己 Dispose）。</summary>
        private Font _fontNormal;
        private Font _fontBold;

        private Bitmap _overlay;
        private bool _overlayDirty = true;

        /// <summary>
        /// 底图按当前缩放预缩放后的缓存。每帧把 4.8M 像素重采样一次要 100ms 以上，
        /// 拖动时就是十几帧/秒的幻灯片；预缩放一次后每帧只是 1:1 贴图。
        /// 缩放比例或画布尺寸变了就重建，别的情况一直复用。
        /// </summary>
        private Bitmap _baseCache;
        private float _baseScale = -1f;
        private int _baseW, _baseH;
        private const long BaseCacheMaxPixels = 6_000_000;   // 超过就不缓存（放大到极限时内存会炸）

        /// <summary>按钮提示气泡。必须由窗体持有引用 —— 局部 new 出来的 ToolTip 会被 GC 掉，提示随即失效。</summary>
        private readonly ToolTip _tip = new ToolTip();

        /// <summary>确定后得到的掩膜；取消时为 null。</summary>
        public TemplateMask Result { get; private set; }

        /// <param name="ctxGray">上下文灰度图（含 ROI 外一圈），尺寸 ctxW×ctxH。</param>
        /// <param name="rx">ROI 在上下文图中的左上角（x）。</param>
        /// <param name="ry">ROI 在上下文图中的左上角（y）。</param>
        /// <param name="roiW">ROI 宽（= 模板区域宽）。</param>
        /// <param name="roiH">ROI 高。</param>
        public MaskEditorForm(byte[] ctxGray, int ctxW, int ctxH, int rx, int ry,
                              int roiW, int roiH, TemplateMask existing)
        {
            _cw = Math.Max(1, ctxW); _ch = Math.Max(1, ctxH);
            _w = Math.Max(1, roiW); _h = Math.Max(1, roiH);
            _rx0 = Math.Clamp(rx, 0, Math.Max(0, _cw - _w));
            _ry0 = Math.Clamp(ry, 0, Math.Max(0, _ch - _h));

            _raw = new byte[_w * _h];
            _eff = new byte[_w * _h];

            // 初始掩膜：有旧的就还原，没有就全保留
            if (existing != null && !existing.IsEmpty && existing.W == _w && existing.H == _h)
            {
                var b = existing.Decode();
                Array.Copy(b, _raw, Math.Min(b.Length, _raw.Length));
            }
            else
            {
                for (int i = 0; i < _raw.Length; i++) _raw[i] = 1;
            }
            _feather = existing != null ? Math.Clamp(existing.Feather, 0, 8) : 1;

            _image = GrayToBitmap(ctxGray, _cw, _ch);

            SuspendLayout();

            // 工控机常见 1024×768，写死 1120 宽会顶出屏幕（底部「确定」点不到）。
            // 按实际工作区收一档，同时保证工具栏那一排按钮不被挤掉。
            int wantW = 1120, wantH = 780;
            try
            {
                var wa = (Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1280, 800));
                wantW = Math.Min(wantW, Math.Max(820, wa.Width - 32));
                wantH = Math.Min(wantH, Math.Max(520, wa.Height - 56));
            }
            catch { /* 无桌面环境（服务/测试宿主）取默认值即可 */ }

            Text = $"掩膜编辑 —— 标出不参与建模的区域（模板 {roiW}×{roiH}）";
            ClientSize = new Size(wantW, wantH);
            MinimumSize = new Size(760, 520);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(31, 31, 33);
            ForeColor = Color.FromArgb(214, 219, 224);
            // 字体做成窗体级共享对象：WinForms 的 Control.Dispose **不会**释放 Font
            // （控件不拥有 Font 的所有权，多个控件常共享同一个 Font）。
            // 原来每个按钮各 new 一个、切换工具时又 new 4 个，等于每次开关/每次点工具
            // 都往 GDI 句柄表里塞垃圾。实测开/关 60 次 GDI 句柄 21→88 线性上涨，
            // 按这个速率开关一万次就会耗尽进程的 GDI 配额（上限 10000），
            // 表现是"用久了以后窗口打不开、界面变黑"，而且不报任何异常。
            _fontNormal = new Font("微软雅黑", 9F);
            _fontBold = new Font("微软雅黑", 9F, FontStyle.Bold);
            Font = _fontNormal;
            KeyPreview = true;

            // 可换行 + 高度自适应：工控机 1024×768 时这一排按钮放不下，
            // 写死单行会把右边的「确定」挤出窗口（现场表现是「点了没反应」，其实是按钮在屏幕外）。
            var top = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(0, 48),
                BackColor = Color.FromArgb(45, 45, 48),
                Padding = new Padding(8, 9, 8, 6),
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
            };

            top.Controls.Add(MakeToolButton("涂抹", "用左键把干扰区涂掉（红色 = 不参与建模）", Tool.Paint));
            top.Controls.Add(MakeToolButton("擦除", "把涂掉的地方恢复成参与建模", Tool.Erase));
            top.Controls.Add(MakeToolButton("矩形", "拖出一个矩形，整块涂掉；Shift+拖 = 恢复", Tool.Rect));
            top.Controls.Add(MakeToolButton("多边形",
                "单击落顶点 → 双击 / 右键 / Enter 闭合。闭合后还能拖顶点微调；Shift+闭合 = 恢复",
                Tool.Polygon));

            top.Controls.Add(MakeLabel("笔刷"));
            _numBrush = MakeNumeric(1, 400, 14, 56);
            top.Controls.Add(_numBrush);

            top.Controls.Add(MakeLabel("内缩"));
            _numFeather = MakeNumeric(0, 8, _feather, 46);
            _numFeather.ValueChanged += (s, e) =>
            {
                _feather = (int)_numFeather.Value;
                RebuildEffective();
                _canvas.Invalidate();
                UpdateStatus();
            };
            top.Controls.Add(_numFeather);

            top.Controls.Add(MakeLabel("留白"));
            _numMargin = MakeNumeric(0, 128, 0, 50);
            _tip.SetToolTip(_numMargin,
                "模板四周一律不参与建模的像素数。\n" +
                "工件边缘被矩形截断时，边界那一圈只有半截轮廓，梯度方向不可靠，\n" +
                "工业做法是把边框留空（Halcon 也建议模板边界不要切在物体边缘上）。");
            _numMargin.ValueChanged += (s, e) =>
            {
                _margin = (int)_numMargin.Value;
                RebuildEffective();
                _canvas.Invalidate();
                UpdateStatus();
            };
            top.Controls.Add(_numMargin);

            top.Controls.Add(MakeActionButton("全清", 58, () =>
            {
                PushUndo();
                ClearPoly();
                for (int i = 0; i < _raw.Length; i++) _raw[i] = 1;
                RebuildEffective(); _canvas.Invalidate(); UpdateStatus();
            }));
            top.Controls.Add(MakeActionButton("全遮", 58, () =>
            {
                PushUndo();
                ClearPoly();
                for (int i = 0; i < _raw.Length; i++) _raw[i] = 0;
                RebuildEffective(); _canvas.Invalidate(); UpdateStatus();
            }));
            top.Controls.Add(MakeActionButton("反选", 58, () =>
            {
                PushUndo();
                ClearPoly();
                for (int i = 0; i < _raw.Length; i++) _raw[i] = _raw[i] == 0 ? (byte)1 : (byte)0;
                RebuildEffective(); _canvas.Invalidate(); UpdateStatus();
            }));
            top.Controls.Add(MakeActionButton("撤销", 58, () => PopUndo()));

            var btnOk = MakeActionButton("确定", 74, () =>
            {
                // 保存「用户画的 + 留白」但**未腐蚀**的位图：内缩以 Feather 参数单独存，
                // 建模时才用一次。存腐蚀后的图会导致下次打开再腐蚀一次，边界越吃越多。
                var bits = new byte[_raw.Length];
                Array.Copy(_raw, bits, _raw.Length);
                TemplateMask.ApplyMargin(bits, _w, _h, _margin);
                Result = TemplateMask.FromBits(_w, _h, bits, _feather);
                DialogResult = DialogResult.OK;
                Close();
            });
            btnOk.Margin = new Padding(14, 0, 0, 0);
            btnOk.BackColor = Color.FromArgb(46, 158, 91);
            btnOk.ForeColor = Color.White;
            btnOk.Font = _fontBold;
            top.Controls.Add(btnOk);

            var btnCancel = MakeActionButton("取消", 74, () =>
            {
                Result = null;
                DialogResult = DialogResult.Cancel;
                Close();
            });
            top.Controls.Add(btnCancel);

            _canvas = new Canvas { Dock = DockStyle.Fill, BackColor = Color.FromArgb(24, 24, 26) };
            _canvas.Paint += Canvas_Paint;
            _canvas.MouseDown += Canvas_MouseDown;
            _canvas.MouseMove += Canvas_MouseMove;
            _canvas.MouseUp += Canvas_MouseUp;
            _canvas.MouseWheel += Canvas_MouseWheel;
            _canvas.MouseLeave += (s, e) => { _mouseValid = false; if (_poly.Count > 0) _canvas.Invalidate(); };
            _canvas.Resize += (s, e) => UpdateTransform();
            _canvas.MouseDoubleClick += (s, e) => { if (e.Button == MouseButtons.Left && _tool != Tool.Polygon) FitToWindow(); };

            var bottom = new Panel { Dock = DockStyle.Bottom, Height = 34, BackColor = Color.FromArgb(30, 30, 33), Padding = new Padding(12, 0, 0, 0) };
            _lblStatus = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(214, 219, 224) };
            bottom.Controls.Add(_lblStatus);

            Controls.Add(_canvas);
            Controls.Add(bottom);
            Controls.Add(top);

            ResumeLayout(false);

            RebuildEffective();
            SelectTool(Tool.Paint);
            Shown += (s, e) => { FitToWindow(); UpdateStatus(); _canvas.Focus(); };
        }

        // ======================= 顶部控件工厂 =======================

        private Button MakeToolButton(string text, string tip, Tool tool)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(74, 30),
                Margin = new Padding(0, 0, 6, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 52, 56),
                ForeColor = Color.FromArgb(214, 219, 224),
                Font = _fontBold,
                UseVisualStyleBackColor = false,
                Tag = tool,
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(85, 85, 90);
            b.Click += (s, e) => SelectTool(tool);
            _tip.SetToolTip(b, tip + "（快捷键 " + ToolKey(tool) + "）");
            _toolButtons.Add(b);
            return b;
        }

        private static string ToolKey(Tool t) => t switch
        {
            Tool.Paint => "1",
            Tool.Erase => "2",
            Tool.Rect => "3",
            _ => "4",
        };

        private static string ToolName(Tool t) => t switch
        {
            Tool.Paint => "涂抹",
            Tool.Erase => "擦除",
            Tool.Rect => "矩形",
            _ => "多边形",
        };

        private static Label MakeLabel(string text) => new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = Color.FromArgb(180, 186, 194),
            Margin = new Padding(9, 8, 2, 0),
        };

        private NumericUpDown MakeNumeric(int min, int max, int val, int width) => new NumericUpDown
        {
            Minimum = min,
            Maximum = max,
            Value = val,
            Width = width,
            Margin = new Padding(0, 5, 0, 0),
            BackColor = Color.FromArgb(52, 52, 56),
            ForeColor = Color.FromArgb(230, 234, 240),
            BorderStyle = BorderStyle.FixedSingle,
        };

        private Button MakeActionButton(string text, int width, Action onClick)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(width, 30),
                Margin = new Padding(8, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 52, 56),
                ForeColor = Color.FromArgb(214, 219, 224),
                Font = _fontNormal,
                UseVisualStyleBackColor = false,
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(85, 85, 90);
            b.Click += (s, e) => onClick();
            return b;
        }

        private void SelectTool(Tool t)
        {
            // 切走工具时，未闭合的多边形直接丢掉（它本来就没落到掩膜上，用户看不见结果反而更困惑）
            if (_tool == Tool.Polygon && t != Tool.Polygon && !_polyClosed) ClearPoly();

            _tool = t;
            foreach (var b in _toolButtons)
            {
                bool on = (Tool)b.Tag == t;
                string name = ToolName((Tool)b.Tag);
                // 选中态用「文字前缀 + 前景色 + 字重」，不用 BackColor —— 与项目里
                // 其他开关的约定一致：深色主题下靠底色区分容易看不清。
                b.Text = on ? "● " + name : name;
                b.ForeColor = on ? Color.FromArgb(120, 235, 160) : Color.FromArgb(214, 219, 224);
                b.Font = on ? _fontBold : _fontNormal;
            }
            _canvas.Cursor = (t == Tool.Rect || t == Tool.Polygon) ? Cursors.Cross : Cursors.Default;
            _canvas.Invalidate();
            UpdateStatus();
        }

        // ======================= 掩膜计算 =======================

        private void RebuildEffective()
        {
            Array.Copy(_raw, _eff, _raw.Length);
            TemplateMask.ApplyMargin(_eff, _w, _h, _margin);
            TemplateMask.Erode(_eff, _w, _h, _feather);
            _overlayDirty = true;
        }

        /// <summary>把 _eff 转成一张 ARGB 叠加位图（只填忽略区，其余全透明）。</summary>
        private unsafe void RebuildOverlay()
        {
            if (_overlay == null || _overlay.Width != _w || _overlay.Height != _h)
            {
                _overlay?.Dispose();
                _overlay = new Bitmap(_w, _h, PixelFormat.Format32bppArgb);
            }
            var bd = _overlay.LockBits(new Rectangle(0, 0, _w, _h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                // ARGB 非预乘：0x96E83E3E = alpha 150 的红
                const uint red = 0x96E83E3E;
                for (int y = 0; y < _h; y++)
                {
                    uint* row = (uint*)((byte*)bd.Scan0 + y * bd.Stride);
                    int src = y * _w;
                    for (int x = 0; x < _w; x++)
                        row[x] = _eff[src + x] == 0 ? red : 0u;
                }
            }
            finally { _overlay.UnlockBits(bd); }
            _overlayDirty = false;
        }

        private void PushUndo()
        {
            if (_undo.Count >= UndoMax) _undo.RemoveAt(0);
            var snap = new byte[_raw.Length];
            Array.Copy(_raw, snap, _raw.Length);
            _undo.Add(snap);
        }

        private void PopUndo()
        {
            ClearPoly();
            if (_undo.Count == 0) return;
            var snap = _undo[_undo.Count - 1];
            _undo.RemoveAt(_undo.Count - 1);
            Array.Copy(snap, _raw, _raw.Length);
            RebuildEffective();
            _canvas.Invalidate();
            UpdateStatus();
        }

        /// <summary>清掉多边形编辑状态（不动位图）。</summary>
        private void ClearPoly()
        {
            _poly.Clear();
            _polyClosed = false;
            _polyBase = null;
            _dragIdx = -1;
            _canvas?.Invalidate();
        }

        /// <summary>在 (cx,cy) 画一个半径 r 的圆斑（ROI 坐标）。</summary>
        private void Stamp(int cx, int cy, int r, byte val)
        {
            int rr = Math.Max(1, r);
            int x0 = Math.Max(0, cx - rr), x1 = Math.Min(_w - 1, cx + rr);
            int y0 = Math.Max(0, cy - rr), y1 = Math.Min(_h - 1, cy + rr);
            int r2 = rr * rr;
            for (int y = y0; y <= y1; y++)
            {
                int dy = y - cy;
                int row = y * _w;
                for (int x = x0; x <= x1; x++)
                {
                    int dx = x - cx;
                    if (dx * dx + dy * dy > r2) continue;
                    if (_raw[row + x] != val) { _raw[row + x] = val; _eff[row + x] = val; }
                }
            }
            _overlayDirty = true;
        }

        /// <summary>两点之间连续打点（快速拖动时不会断成一串孤岛）。</summary>
        private void StampLine(Point a, Point b, int r, byte val)
        {
            float dx = b.X - a.X, dy = b.Y - a.Y;
            int steps = (int)Math.Ceiling(Math.Sqrt(dx * dx + dy * dy));
            if (steps < 1) { Stamp(b.X, b.Y, r, val); return; }
            if (steps > 4000) steps = 4000;   // 极端拖动距离的保护，防止一次画几十万个点
            for (int i = 0; i <= steps; i++)
            {
                float t = (float)i / steps;
                Stamp((int)Math.Round(a.X + dx * t), (int)Math.Round(a.Y + dy * t), r, val);
            }
        }

        // ======================= 视图变换 =======================

        /// <summary>ROI 坐标 → 屏幕坐标。</summary>
        private PointF RoiToScreen((float X, float Y) p)
            => new PointF(_ox + (_rx0 + p.X) * _scale, _oy + (_ry0 + p.Y) * _scale);

        private void UpdateTransform()
        {
            if (_cw <= 0 || _ch <= 0 || _canvas == null) return;
            int cw = Math.Max(1, _canvas.ClientSize.Width);
            int ch = Math.Max(1, _canvas.ClientSize.Height);
            float fit = Math.Min((float)cw / _cw, (float)ch / _ch);
            _scale = fit * _zoom;
            if (_scale <= 0) _scale = 1;
            _ox = (cw - _cw * _scale) / 2f + _panX;
            _oy = (ch - _ch * _scale) / 2f + _panY;
        }

        private void FitToWindow()
        {
            _zoom = 1f; _panX = 0; _panY = 0;
            UpdateTransform();
            _canvas.Invalidate();
        }

        /// <summary>屏幕点 → 上下文图坐标。</summary>
        private PointF ToImage(Point p)
        {
            if (_scale <= 0) return PointF.Empty;
            return new PointF((p.X - _ox) / _scale, (p.Y - _oy) / _scale);
        }

        /// <summary>屏幕点 → ROI 坐标（不钳制，多边形顶点允许落在 ROI 外）。</summary>
        private (float X, float Y) ToRoi(Point p)
        {
            var c = ToImage(p);
            return (c.X - _rx0, c.Y - _ry0);
        }

        /// <summary>屏幕点 → ROI 像素索引（钳制到 ROI 内，用于画笔/矩形）。</summary>
        private Point ToRoiPixel(Point p)
        {
            var r = ToRoi(p);
            int ix = (int)Math.Round(r.X), iy = (int)Math.Round(r.Y);
            return new Point(Math.Clamp(ix, 0, _w - 1), Math.Clamp(iy, 0, _h - 1));
        }

        // ======================= 绘制 =======================

        /// <summary>按当前缩放预先缩好的底图；不需要/不允许缓存时返回 null（调用方直接画原图）。</summary>
        private Bitmap BaseImage(int dw, int dh)
        {
            if ((long)dw * dh > BaseCacheMaxPixels) return null;
            if (_baseCache != null && _baseScale == _scale && _baseW == dw && _baseH == dh) return _baseCache;

            _baseCache?.Dispose();
            _baseCache = new Bitmap(dw, dh, PixelFormat.Format32bppArgb);
            using (var bg = Graphics.FromImage(_baseCache))
            {
                bg.InterpolationMode = _scale >= 1f ? InterpolationMode.NearestNeighbor : InterpolationMode.HighQualityBicubic;
                bg.PixelOffsetMode = PixelOffsetMode.Half;
                bg.DrawImage(_image, new Rectangle(0, 0, dw, dh));
            }
            _baseScale = _scale; _baseW = dw; _baseH = dh;
            return _baseCache;
        }

        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            UpdateTransform();
            var g = e.Graphics;
            int cw = _canvas.ClientSize.Width, ch = _canvas.ClientSize.Height;

            var dst = new RectangleF(_ox, _oy, _cw * _scale, _ch * _scale);
            var roiRect = new RectangleF(_ox + _rx0 * _scale, _oy + _ry0 * _scale, _w * _scale, _h * _scale);

            // 放大时用最近邻（看得清像素级边界），缩小时用高质量插值（不发锯齿）
            int dw = Math.Max(1, (int)Math.Round(_cw * _scale));
            int dh = Math.Max(1, (int)Math.Round(_ch * _scale));
            var cachedBase = BaseImage(dw, dh);
            if (cachedBase != null)
            {
                // 与缓存 1:1 贴图：GDI+ 走最快路径，拖动时每帧只有一次位图拷贝
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(cachedBase, new RectangleF(_ox, _oy, dw, dh));
            }
            else
            {
                g.InterpolationMode = _scale >= 1f ? InterpolationMode.NearestNeighbor : InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(_image, dst);
            }

            // ---- ROI 之外压暗：告诉用户「这一圈只是参考，不参与建模」 ----
            using (var dim = new SolidBrush(Color.FromArgb(168, 12, 12, 14)))
            {
                g.SmoothingMode = SmoothingMode.None;
                float topH = Math.Max(0, roiRect.Y - dst.Y);
                float botY = roiRect.Bottom;
                if (topH > 0) g.FillRectangle(dim, dst.X, dst.Y, dst.Width, topH);
                if (dst.Bottom - botY > 0) g.FillRectangle(dim, dst.X, botY, dst.Width, dst.Bottom - botY);
                float leftW = Math.Max(0, roiRect.X - dst.X);
                float rightX = roiRect.Right;
                if (leftW > 0) g.FillRectangle(dim, dst.X, roiRect.Y, leftW, roiRect.Height);
                if (dst.Right - rightX > 0) g.FillRectangle(dim, rightX, roiRect.Y, dst.Right - rightX, roiRect.Height);
            }

            // ---- 掩膜叠加（缓存位图，每帧一次 DrawImage） ----
            if (_overlayDirty) RebuildOverlay();
            if (_overlay != null)
            {
                g.SetClip(roiRect);
                g.DrawImage(_overlay, roiRect);
                g.ResetClip();
            }

            // ---- ROI 边框：实线 + 四角加粗，一眼看出模板范围 ----
            using (var pen = new Pen(Color.FromArgb(255, 196, 64), 1f))
                g.DrawRectangle(pen, roiRect.X, roiRect.Y, roiRect.Width, roiRect.Height);
            using (var pen = new Pen(Color.FromArgb(255, 214, 92), 3f))
            {
                float l = Math.Min(18f, Math.Min(roiRect.Width, roiRect.Height) / 3f);
                if (l > 3)
                {
                    var r = roiRect;
                    g.DrawLine(pen, r.Left, r.Top, r.Left + l, r.Top);
                    g.DrawLine(pen, r.Left, r.Top, r.Left, r.Top + l);
                    g.DrawLine(pen, r.Right, r.Top, r.Right - l, r.Top);
                    g.DrawLine(pen, r.Right, r.Top, r.Right, r.Top + l);
                    g.DrawLine(pen, r.Left, r.Bottom, r.Left + l, r.Bottom);
                    g.DrawLine(pen, r.Left, r.Bottom, r.Left, r.Bottom - l);
                    g.DrawLine(pen, r.Right, r.Bottom, r.Right - l, r.Bottom);
                    g.DrawLine(pen, r.Right, r.Bottom, r.Right, r.Bottom - l);
                }
            }

            // 外围画布边框
            using (var pen = new Pen(Color.FromArgb(76, 76, 82)))
                g.DrawRectangle(pen, dst.X, dst.Y, dst.Width, dst.Height);

            // ---- 矩形工具拖拽中的橡皮筋 ----
            if (_rubberLive && _rubberScreen.Width > 0 && _rubberScreen.Height > 0)
            {
                using (var pen = new Pen(Color.FromArgb(255, 214, 92), 1.5f) { DashStyle = DashStyle.Dash })
                    g.DrawRectangle(pen, _rubberScreen);
            }

            // ---- 多边形（编辑中 / 已闭合可拖顶点） ----
            if (_tool == Tool.Polygon) DrawPolygon(g);
        }

        private void DrawPolygon(Graphics g)
        {
            if (_poly.Count == 0) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool keepMode = _polyVal == 1;   // 恢复模式用青色，和「忽略」的红/黄区分开
            var lineColor = keepMode ? Color.FromArgb(120, 235, 160) : Color.FromArgb(255, 214, 92);

            var scr = new PointF[_poly.Count];
            for (int i = 0; i < _poly.Count; i++) scr[i] = RoiToScreen(_poly[i]);

            using (var pen = new Pen(lineColor, 1.6f) { DashStyle = DashStyle.Dash })
            {
                if (_poly.Count >= 2) g.DrawLines(pen, scr);
                // 未闭合：最后一点到鼠标的橡皮筋 + 首尾暗示
                if (!_polyClosed && _mouseValid && _poly.Count >= 1)
                {
                    using (var thin = new Pen(Color.FromArgb(190, lineColor), 1.2f) { DashStyle = DashStyle.Dot })
                        g.DrawLine(thin, scr[_poly.Count - 1], RoiToScreen(_mouseImg));
                }
                if (_poly.Count >= 3)
                {
                    if (_polyClosed) g.DrawPolygon(pen, scr);
                    else
                    {
                        using (var faint = new Pen(Color.FromArgb(110, lineColor), 1.2f) { DashStyle = DashStyle.Dot })
                            g.DrawLine(faint, scr[_poly.Count - 1], scr[0]);
                    }
                }
            }

            // 顶点：白心圆点 + 序号（超过 20 点就不标序号了，太挤）
            using (var fill = new SolidBrush(Color.FromArgb(250, 250, 252)))
            using (var edge = new Pen(lineColor, 1.4f))
            using (var txt = new SolidBrush(Color.FromArgb(30, 30, 32)))
            {
                for (int i = 0; i < scr.Length; i++)
                {
                    var p = scr[i];
                    g.FillEllipse(fill, p.X - 3.5f, p.Y - 3.5f, 7f, 7f);
                    g.DrawEllipse(edge, p.X - 3.5f, p.Y - 3.5f, 7f, 7f);
                    if (scr.Length <= 20)
                    {
                        var s = (i + 1).ToString();
                        var sz = g.MeasureString(s, SystemFonts.DefaultFont);
                        g.DrawString(s, SystemFonts.DefaultFont, txt, p.X - sz.Width / 2f, p.Y + 4f);
                    }
                }
            }

            // 未闭合时给一句就地提示，省得用户找不到怎么结束
            if (!_polyClosed && _poly.Count >= 1)
            {
                string tip = _poly.Count < 3
                    ? $"已落 {_poly.Count} 点 —— 至少 3 点才能成面，Esc 取消"
                    : $"已落 {_poly.Count} 点 —— 双击 / 右键 / Enter 闭合，Esc 取消";
                using (var f = new Font("微软雅黑", 9F))
                using (var bg = new SolidBrush(Color.FromArgb(190, 20, 20, 22)))
                using (var fg = new SolidBrush(Color.FromArgb(255, 226, 168)))
                {
                    var sz = g.MeasureString(tip, f);
                    float tx = roiRectLeft() + 8, ty = roiRectTop() + 8;
                    g.FillRectangle(bg, tx, ty, sz.Width + 12, sz.Height + 6);
                    g.DrawString(tip, f, fg, tx + 6, ty + 3);
                }
            }
        }

        private float roiRectLeft() => _ox + _rx0 * _scale;
        private float roiRectTop() => _oy + _ry0 * _scale;

        // ======================= 鼠标 =======================

        private void Canvas_MouseDown(object sender, MouseEventArgs e)
        {
            _canvas.Focus();

            // 中键 / 空格+左键 = 平移（工业软件通用手感）
            if (e.Button == MouseButtons.Middle || (e.Button == MouseButtons.Left && _spaceDown))
            {
                _panning = true;
                _panStart = e.Location;
                _panX0 = _panX; _panY0 = _panY;
                _canvas.Cursor = Cursors.SizeAll;
                return;
            }

            if (_tool == Tool.Polygon)
            {
                PolygonMouseDown(e);
                return;
            }

            var ip = ToRoiPixel(e.Location);

            if (_tool == Tool.Rect)
            {
                if (e.Button == MouseButtons.Left)
                {
                    PushUndo();
                    _rubberLive = true;
                    _rubberScreen = new Rectangle(e.Location, Size.Empty);
                    _lastImg = ip;
                    _dragging = true;
                    _canvas.Invalidate();
                }
                return;
            }

            // 涂抹 / 擦除：左键 = 当前工具，右键 = 反向
            bool erase;
            if (e.Button == MouseButtons.Left) erase = _tool == Tool.Erase;
            else if (e.Button == MouseButtons.Right) erase = _tool == Tool.Paint;
            else return;

            PushUndo();
            _dragging = true;
            _eraseNow = erase;
            byte val = erase ? (byte)1 : (byte)0;
            Stamp(ip.X, ip.Y, (int)_numBrush.Value / 2, val);
            _lastImg = ip;
            _canvas.Invalidate();
        }

        /// <summary>
        /// 多边形工具的鼠标按下：落顶点 / 闭合 / 拖顶点 / 起新多边形。
        ///
        /// 双击的处理：WinForms 双击会先来一次 Clicks=1 的 MouseDown，再来一次 Clicks=2 的。
        /// 第一次已经把「最后一点」落下了，第二次直接闭合 —— 正好是用户双击想表达的意思。
        /// </summary>
        private void PolygonMouseDown(MouseEventArgs e)
        {
            var rp = ToRoi(e.Location);
            _mouseImg = rp; _mouseValid = true;

            if (e.Button == MouseButtons.Right)
            {
                // 右键 = 闭合（够 3 点）/ 取消（不够）
                if (_poly.Count >= 3 && !_polyClosed) ClosePolygon(ModifierKeys.HasFlag(Keys.Shift));
                else ClearPoly();
                UpdateStatus();
                return;
            }
            if (e.Button != MouseButtons.Left) return;

            // 已闭合的多边形：按下顶点 = 拖动微调；按在别处 = 提交并开始新多边形
            if (_polyClosed)
            {
                int hit = HitVertex(e.Location);
                if (hit >= 0)
                {
                    _dragIdx = hit;
                    _dragging = true;
                    return;
                }
                ClearPoly();
                // 落到下面，作为新多边形的第一个点
            }
            else
            {
                // 未闭合：命中已有顶点 → 拖动；命中起点 → 闭合
                int hit = HitVertex(e.Location);
                if (hit > 0)
                {
                    _dragIdx = hit;
                    _dragging = true;
                    return;
                }
                if (_poly.Count >= 3 && hit == 0)
                {
                    ClosePolygon(ModifierKeys.HasFlag(Keys.Shift));
                    UpdateStatus();
                    return;
                }
            }

            // 双击闭合
            if (e.Clicks >= 2 && _poly.Count >= 3)
            {
                ClosePolygon(ModifierKeys.HasFlag(Keys.Shift));
                UpdateStatus();
                return;
            }

            if (_poly.Count == 0)
                _polyVal = ModifierKeys.HasFlag(Keys.Shift) ? (byte)1 : (byte)0;
            _poly.Add(rp);
            _mouseValid = true;
            _canvas.Invalidate();
            UpdateStatus();
        }

        /// <summary>返回鼠标命中的顶点下标；没命中返回 -1。命中判定按屏幕像素（10px），缩放后手感一致。</summary>
        private int HitVertex(Point screen)
        {
            const float tol = 10f;
            for (int i = 0; i < _poly.Count; i++)
            {
                var s = RoiToScreen(_poly[i]);
                float dx = s.X - screen.X, dy = s.Y - screen.Y;
                if (dx * dx + dy * dy <= tol * tol) return i;
            }
            return -1;
        }

        /// <summary>闭合当前多边形并把它烧进位图（基于「开始画之前」的快照，绝不叠加）。</summary>
        private void ClosePolygon(bool keep)
        {
            if (_poly.Count < 3) return;

            // 撤销快照必须压在**闭合这一刻**，不能压在第 1 个顶点落下时：
            // 闭合后还能拖顶点，如果快照是「落第一点之前」，那拖动后按 Ctrl+Z 会连
            // 前一个多边形一起撤掉；反过来，压在落点时又会把「拖顶点后的中间态」当基准。
            // 一次闭合 = 一个撤销步，这是唯一说得清的口径。
            PushUndo();

            _polyVal = keep ? (byte)1 : (byte)0;
            _polyBase = new byte[_raw.Length];
            Array.Copy(_raw, _polyBase, _raw.Length);
            RasterizePolygon();
            _polyClosed = true;
            RebuildEffective();
            _canvas.Invalidate();
            UpdateStatus();
        }

        /// <summary>把当前多边形画到 _raw 上（始终从 _polyBase 重算）。</summary>
        private void RasterizePolygon()
        {
            if (_polyBase == null) return;
            Array.Copy(_polyBase, _raw, _raw.Length);
            TemplateMask.FillPolygon(_poly, _polyVal, _raw, _w, _h);
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (_panning)
            {
                _panX = _panX0 + (e.X - _panStart.X);
                _panY = _panY0 + (e.Y - _panStart.Y);
                _canvas.Invalidate();
                return;
            }

            if (_tool == Tool.Polygon)
            {
                _mouseImg = ToRoi(e.Location);
                _mouseValid = true;

                if (_dragIdx >= 0 && _dragIdx < _poly.Count)
                {
                    _poly[_dragIdx] = _mouseImg;
                    RasterizePolygon();
                    // 拖动中只把 raw 直接当显示层（不腐蚀），松手后再精确重算 ——
                    // 每帧都跑腐蚀的话，2000×2000 的模板拖起来是顿的。
                    Array.Copy(_raw, _eff, _raw.Length);
                    _overlayDirty = true;
                    _canvas.Invalidate();
                    return;
                }
                // 未闭合时橡皮筋跟着鼠标走
                if (!_polyClosed && _poly.Count > 0) _canvas.Invalidate();
                else if (_mouseValid) UpdateStatusLive(_mouseImg);
                return;
            }

            if (!_dragging) return;

            var ip = ToRoiPixel(e.Location);

            if (_tool == Tool.Rect)
            {
                int x0 = Math.Min(_lastImg.X, ip.X), x1 = Math.Max(_lastImg.X, ip.X);
                int y0 = Math.Min(_lastImg.Y, ip.Y), y1 = Math.Max(_lastImg.Y, ip.Y);
                _rubberScreen = new Rectangle(
                    (int)Math.Round(_ox + (_rx0 + x0) * _scale), (int)Math.Round(_oy + (_ry0 + y0) * _scale),
                    (int)Math.Round((x1 - x0 + 1) * _scale), (int)Math.Round((y1 - y0 + 1) * _scale));
            }
            else
            {
                byte val = _eraseNow ? (byte)1 : (byte)0;
                StampLine(_lastImg, ip, (int)_numBrush.Value / 2, val);
                _lastImg = ip;
            }
            _canvas.Invalidate();
        }

        private void Canvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (_panning)
            {
                _panning = false;
                _canvas.Cursor = (_tool == Tool.Rect || _tool == Tool.Polygon) ? Cursors.Cross : Cursors.Default;
                return;
            }

            if (_dragIdx >= 0)
            {
                _dragIdx = -1;
                _dragging = false;
                RebuildEffective();
                _canvas.Invalidate();
                UpdateStatus();
                return;
            }

            if (!_dragging) return;
            _dragging = false;

            if (_tool == Tool.Rect && _rubberLive)
            {
                _rubberLive = false;
                var ip = ToRoiPixel(e.Location);
                int x0 = Math.Min(_lastImg.X, ip.X), x1 = Math.Max(_lastImg.X, ip.X);
                int y0 = Math.Min(_lastImg.Y, ip.Y), y1 = Math.Max(_lastImg.Y, ip.Y);

                // 右键在矩形模式下 = 取消这次框选（不落笔）
                if (e.Button == MouseButtons.Left)
                {
                    bool erase = ModifierKeys.HasFlag(Keys.Shift);   // Shift+矩形 = 恢复
                    byte val = erase ? (byte)1 : (byte)0;
                    for (int y = y0; y <= y1; y++)
                    {
                        int row = y * _w;
                        for (int x = x0; x <= x1; x++) { _raw[row + x] = val; _eff[row + x] = val; }
                    }
                }
                else
                {
                    // 取消了框选，把刚才压的快照也撤掉，避免 Ctrl+Z 出现一步空操作
                    if (_undo.Count > 0) _undo.RemoveAt(_undo.Count - 1);
                }
            }

            // 松手后用真实腐蚀逻辑重算一遍：拖动过程中为了跟手是「边涂边改显示」，
            // 那只是近似（笔刷落点直接同步 _eff），边界内缩的精确形状要在停下来后补正。
            RebuildEffective();
            _canvas.Invalidate();
            UpdateStatus();
        }

        private void Canvas_MouseWheel(object sender, MouseEventArgs e)
        {
            if (_cw <= 0 || _ch <= 0) return;
            var before = ToImage(e.Location);
            float factor = e.Delta > 0 ? 1.25f : 1 / 1.25f;
            float nz = Math.Clamp(_zoom * factor, 0.1f, 40f);
            if (Math.Abs(nz - _zoom) < 1e-6) return;
            _zoom = nz;

            // 以鼠标位置为中心缩放：缩放前后鼠标下的图像坐标必须落在同一个屏幕点
            int cw = _canvas.ClientSize.Width, ch = _canvas.ClientSize.Height;
            float fit = Math.Min((float)cw / _cw, (float)ch / _ch);
            _scale = fit * _zoom;
            _panX = e.X - (cw - _cw * _scale) / 2f - before.X * _scale;
            _panY = e.Y - (ch - _ch * _scale) / 2f - before.Y * _scale;
            _canvas.Invalidate();
        }

        // ======================= 状态 / 快捷键 =======================

        private void UpdateStatusLive((float X, float Y) roi)
        {
            // 鼠标移动时只更新坐标部分，不重算统计（统计要扫整张图，鼠标一动就 O(n) 太浪费）
            string baseText = _lblStatus.Tag as string ?? "";
            if (baseText.Length > 0)
                _lblStatus.Text = baseText + $"    ｜    坐标 ({roi.X:F0},{roi.Y:F0})";
        }

        private void UpdateStatus()
        {
            int ignored = 0;
            for (int i = 0; i < _eff.Length; i++) if (_eff[i] == 0) ignored++;
            int total = _eff.Length;
            double ratio = total == 0 ? 0 : (double)ignored / total;

            string hint = _tool switch
            {
                Tool.Paint => "左键涂抹 = 不参与建模，右键 = 擦除",
                Tool.Erase => "左键擦除 = 恢复参与建模，右键 = 涂抹",
                Tool.Rect => "左键拖出矩形整块涂抹，Shift+拖 = 恢复",
                _ => _poly.Count == 0
                        ? "单击依次落顶点（可落在模板框外），双击 / 右键 / Enter 闭合"
                        : $"多边形 {_poly.Count} 点{(_polyClosed ? "（已闭合，可拖顶点微调，点击别处开始下一个）" : "（双击 / 右键 / Enter 闭合）")}",
            };

            string warn = "";
            if (ratio >= 0.9) warn = "  ⚠ 遮得太多了，模板点会不够用";

            string s = $"{hint}    ｜    已忽略 {ignored}/{total}（{ratio:P1}）";
            if (_feather > 0) s += $"，内缩 {_feather}px";
            if (_margin > 0) s += $"，留白 {_margin}px";
            s += warn;
            _lblStatus.Text = s;
            _lblStatus.Tag = s;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Z)) { PopUndo(); return true; }
            switch (keyData)
            {
                case Keys.D1: SelectTool(Tool.Paint); return true;
                case Keys.D2: SelectTool(Tool.Erase); return true;
                case Keys.D3: SelectTool(Tool.Rect); return true;
                case Keys.D4: SelectTool(Tool.Polygon); return true;
                case Keys.F: FitToWindow(); return true;
                case Keys.OemOpenBrackets:
                    _numBrush.Value = Math.Max(_numBrush.Minimum, _numBrush.Value - 2); return true;
                case Keys.OemCloseBrackets:
                    _numBrush.Value = Math.Min(_numBrush.Maximum, _numBrush.Value + 2); return true;

                case Keys.Escape:
                    if (_poly.Count > 0) { ClearPoly(); UpdateStatus(); return true; }
                    break;

                case Keys.Enter:
                    if (_tool == Tool.Polygon && _poly.Count >= 3 && !_polyClosed)
                    {
                        ClosePolygon(ModifierKeys.HasFlag(Keys.Shift));
                        UpdateStatus();
                        return true;
                    }
                    break;

                case Keys.Back:
                    if (_tool == Tool.Polygon && !_polyClosed && _poly.Count > 0)
                    {
                        _poly.RemoveAt(_poly.Count - 1);
                        _canvas.Invalidate();
                        UpdateStatus();
                        return true;
                    }
                    break;

                case Keys.Space:
                    // 只在画布有焦点时当「平移修饰键」用，否则会把按钮的空格激活吃掉
                    if (_canvas != null && _canvas.Focused) { _spaceDown = true; return true; }
                    break;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space) _spaceDown = false;
            base.OnKeyUp(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _tip?.Dispose();
                _image?.Dispose();
                _overlay?.Dispose();
                _baseCache?.Dispose();
            }
            // 顺序要紧：先让 base 把控件树销毁掉，再释放共享字体。
            // 反过来（先释放 Font 再销毁控件）会让控件在销毁过程中用已释放的字体去重绘，
            // 表现为偶发 "Parameter is not valid"。
            base.Dispose(disposing);
            if (disposing)
            {
                _fontNormal?.Dispose();
                _fontBold?.Dispose();
                _fontNormal = _fontBold = null;
            }
        }

        // ======================= 工具方法 =======================

        /// <summary>灰度字节 → 32bpp 位图（灰度复制到 RGB，不做调色板，缩放显示最稳）。</summary>
        private static Bitmap GrayToBitmap(byte[] gray, int w, int h)
        {
            var bmp = new Bitmap(Math.Max(1, w), Math.Max(1, h), PixelFormat.Format32bppArgb);
            if (gray == null || w <= 0 || h <= 0) return bmp;
            var bd = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                var row = new byte[w * 4];
                for (int y = 0; y < h; y++)
                {
                    int src = y * w;
                    for (int x = 0; x < w; x++)
                    {
                        byte v = src + x < gray.Length ? gray[src + x] : (byte)0;
                        int o = x * 4;
                        row[o] = v; row[o + 1] = v; row[o + 2] = v; row[o + 3] = 255;
                    }
                    Marshal.Copy(row, 0, IntPtr.Add(bd.Scan0, y * bd.Stride), row.Length);
                }
            }
            finally { bmp.UnlockBits(bd); }
            return bmp;
        }

        /// <summary>双缓冲画布（面板自绘，避免滚动/缩放时闪烁）。</summary>
        private sealed class Canvas : Panel
        {
            public Canvas()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.UserPaint |
                         ControlStyles.ResizeRedraw |
                         // 必须可获焦：否则点完画布焦点还留在笔刷数值框里，
                         // 按 1/2/3、Ctrl+Z 都会被数值框吃掉，快捷键形同虚设。
                         ControlStyles.Selectable, true);
                TabStop = true;
                UpdateStyles();
            }
        }
    }
}
