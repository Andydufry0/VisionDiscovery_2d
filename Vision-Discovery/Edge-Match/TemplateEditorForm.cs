using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using ShapeView;
using EdgeMatchTool.Core;

namespace Vision_Discovery.Edge_Match
{
    /// <summary>
    /// 边缘模板编辑器：复用 ShapeView 现成的「旋转矩形」交互（四角 + 中心 + 旋转手柄尾巴，可拖拽/缩放/旋转），
    /// 顶部按钮 Create / Clear / Enter（与 ShapeView 原窗体一致）+ 当前图片 / 打开图片 / 创建模板。
    /// 中间为大图片区（PicBox 带滚轮缩放与拖拽移动），底部固定高度日志区 + 最底部状态提示条。
    /// </summary>
    public partial class TemplateEditorForm : Form
    {
        private Bitmap _srcBmp;
        private byte[] _srcGray;
        private int _srcW, _srcH;
        private EdgeTemplate _tpl;

        /// <summary>当前掩膜（ROI 坐标系）。用户点了「掩膜（可选）」并确定后才有值。</summary>
        private TemplateMask _mask;

        /// <summary>
        /// 是否已经尝试过「从当前激活模板恢复掩膜」。
        /// 只恢复一次：用户如果主动「全清」再确定，表示他就是要一块干净掩膜，
        /// 下次再打开不该又把旧掩膜抖出来。
        /// </summary>
        private bool _maskRestored;

        /// <summary>
        /// 当前旋转矩形裁出来的 ROI 图缓存。
        /// 掩膜是在「这张图上」画的，建模板也必须用「同一张图」，否则坐标系对不上。
        /// 旋转矩形每次拖动手柄都会变，所以缓存键是矩形的几何签名。
        /// </summary>
        private byte[] _roiGray;
        private int _roiW, _roiH;
        private string _roiSig;

        /// <summary>由梯度匹配节点注入：返回节点当前接收到的图像（Mat）。没有则为 null。</summary>
        public Func<Mat> GetCurrentImage { get; set; }

        /// <summary>建模参数，由梯度匹配节点打开本窗体时从属性面板传入（未设置则用默认值）。</summary>
        public int MaxPoints { get; set; } = 800;
        public float EdgeThreshold { get; set; } = 40f;

        public TemplateEditorForm()
        {
            InitializeComponent();
            ViewShared.log = this.logUserControl1;
            ViewShared.picBox = this.picBox;
            ViewShared.shape = Shapes.RotateRect;   // 用带旋转手柄的矩形
            StyleLogBox();
            SetupTips();
            SetStatus("就绪：点「当前图片」或「打开图片」载入图像 → 拖动矩形框选模板区域 → 有干扰就点「掩膜（可选）」用涂抹/矩形/多边形标掉 → 点「创建模板」。");
        }

        private ToolTip _tip;

        /// <summary>
        /// 按钮悬停说明。现场培训时不用再口头解释「掩膜」和「创建模板」分别干什么 ——
        /// 这两个按钮的共同点是都要动一下鼠标，区别是「掩膜只影响建模时用哪些点」。
        /// </summary>
        private void SetupTips()
        {
            // 挂到窗体的 components 容器上：跟着窗体一起 Dispose，
            // 不用再在 Designer 的 Dispose(bool) 里加一份（那个方法已经在分部类里重写过）。
            if (components == null) components = new System.ComponentModel.Container();
            _tip = new ToolTip(components)
            {
                AutoPopDelay = 12000,
                InitialDelay = 400,
                ReshowDelay = 100,
                ShowAlways = true,
            };
            _tip.SetToolTip(btnMask,
                "掩膜（可选，可跳过）\n" +
                "把压爪 / 标签 / 反光等干扰区域涂掉或框掉。\n" +
                "被遮住的像素不产生模板点，匹配速度不变、抗干扰变强。\n" +
                "点开后可选：涂抹 / 擦除 / 矩形 / 多边形。");
            _tip.SetToolTip(btnBuildTemplate,
                "按当前矩形区域（以及上面设置的掩膜）生成模板并保存。\n" +
                "这一步才会真正写入模板文件，匹配节点用的就是它。");
            _tip.SetToolTip(btnCreate, "在图上重新创建一个可拖拽 / 缩放 / 旋转的矩形区域");
            _tip.SetToolTip(btnClear, "清除当前矩形（不清掩膜）");
            _tip.SetToolTip(btnEnter, "确认当前矩形的几何参数（中心 / 尺寸 / 角度）");
            _tip.SetToolTip(btnCurrentImage, "取匹配节点当前收到的那一帧图像");
            _tip.SetToolTip(btnOpenImage, "从磁盘打开一张图片");
        }

        /// <summary>日志框配色（LogUserControl 内部 TextBox 默认是白底，深色界面下太刺眼）。</summary>
        private void StyleLogBox()
        {
            foreach (Control c in logUserControl1.Controls)
            {
                if (c is TextBox tb)
                {
                    tb.BackColor = Color.FromArgb(24, 24, 26);
                    tb.ForeColor = Color.FromArgb(200, 210, 220);
                    tb.BorderStyle = BorderStyle.None;
                    tb.Font = new Font("Consolas", 9F);
                }
            }
        }

        // ======================= Create / Clear / Enter =======================

        /// <summary>Create：在图上生成可拖拽、可缩放、可旋转的矩形（四角 + 中心 + 旋转手柄）。</summary>
        private void btnCreate_Click(object sender, EventArgs e)
        {
            CreateRotateRect();
        }

        private void CreateRotateRect()
        {
            if (ViewShared.picBox == null || ViewShared.picBox.Image == null)
            {
                SetStatus("请先载入图片（当前图片 / 打开图片）", false);
                return;
            }

            // 换了矩形（等于换了模板区域），旧掩膜按新区域裁出来就对不上位置了。
            // 这里直接作废而不是"留着看看"：带着错位掩膜建模板，现象是
            // 「加了掩膜后精度反而掉了」，现场根本想不到是掩膜坐标系的问题。
            ResetMask("模板区域已重新创建");

            // 先清掉旧矩形，避免手柄重叠残留
            if (ViewShared.rotateRect != null)
            {
                ViewShared.rotateRect.ClearShape();
                ViewShared.rotateRect = null;
            }

            // 默认矩形：图像中心、短边 1/4、角度 0（图像坐标）。
            // CreateRotateRect 在 type=true 时按 rotaterectdata × zoom + 图像偏移 初始化；
            // type=false 会写死在显示坐标 (300,300)，小图时会跑到图外，故这里用 type=true。
            int side = Math.Max(32, Math.Min(_srcW, _srcH) / 4);
            int cx = _srcW / 2, cy = _srcH / 2;
            ViewShared.rotaterectdata = new ShapeView.RotateRect(cx, cy, side, side, 0f);
            ViewShared.type = true;

            ViewShared.rotateRect = new ShapeView.CreateShape.CreateRotateRect();

            // 兜底：确保轮廓类型正确 + 整块重绘（否则只重画手柄那几小块，连线被裁掉看不见）
            picBox.shapes = Shapes.RotateRect;
            picBox.Invalidate();

            SetStatus($"旋转矩形已创建：中心({cx},{cy}) {side}×{side} 角度0° —— 拖四角缩放、拖中心移动、拖上方手柄旋转");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (ViewShared.rotateRect != null)
            {
                ViewShared.rotateRect.ClearShape();
                ViewShared.rotateRect = null;
            }
            // 保险：确保轮廓点与重绘都清干净（ShapeView 的 ClearShape 已处理，这里再兜一层）
            if (picBox != null)
            {
                picBox.pointFsData = null;
                picBox.Invalidate();
            }
            SetStatus("矩形已清除");
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            if (ViewShared.rotateRect == null)
            {
                SetStatus("还没有矩形，请先点「Create」", false);
                return;
            }
            var rr = ViewShared.rotateRect.GetShape();
            ViewShared.rotaterectdata = rr;
            SetStatus($"已确认旋转矩形：中心({rr.X},{rr.Y}) {rr.Width}×{rr.Height} 角度{rr.Angle:F1}°（图像坐标）");
        }

        // ======================= 掩膜 =======================

        /// <summary>
        /// 打开掩膜编辑器。
        ///
        /// 掩膜画在「当前旋转矩形转正后的 ROI 图」上，而不是原图上：模板点就是用这张 ROI
        /// 建出来的，掩膜必须与它同一套坐标。原图上画再反变换过去，中间隔着一次旋转插值，
        /// 边界会偏 1~2px（45° 方向能到 3px），现场既看不出来也没法解释。
        /// </summary>
        private void btnMask_Click(object sender, EventArgs e)
        {
            if (_srcGray == null)
            {
                SetStatus("请先载入图片（当前图片 / 打开图片）", false);
                return;
            }
            if (ViewShared.rotateRect == null)
            {
                SetStatus("请先点「Create」创建旋转矩形区域", false);
                return;
            }

            var rr = ViewShared.rotateRect.GetShape();
            ViewShared.rotaterectdata = rr;

            if (!GetRoi(rr, out var roiGray, out int roiW, out int roiH))
            {
                SetStatus("矩形区域超出图像范围，请把矩形拖回图像内", false);
                return;
            }

            // 矩形改过尺寸后，旧掩膜已经对不上这块 ROI 了，直接作废并说清楚
            if (_mask != null && !_mask.IsEmpty && (_mask.W != roiW || _mask.H != roiH))
            {
                SetStatus($"⚠ 模板区域已变成 {roiW}×{roiH}（原掩膜 {_mask.W}×{_mask.H}），旧掩膜已作废，请重新绘制", false);
                _mask = null;
                UpdateMaskLabel();
            }

            // 首次点「掩膜」时，把当前激活模板里存着的掩膜带出来。
            // 现场常见场景：昨天建好的模板带掩膜，今天想微调一点 —— 如果每次都从白纸开始，
            // 等于逼用户把整块干扰区重画一遍，而且画得跟昨天不一样还会导致模板悄悄变了。
            // 进了这个窗口就算「用户已表态」，之后建模板一律以 _mask 为准，不再自动沿用旧模板。
            _maskRestored = true;
            if ((_mask == null || _mask.IsEmpty) && SameRegionAsCurrent(roiW, roiH, rr))
            {
                _mask = TemplateStore.Current.Mask;
                UpdateMaskLabel();
                ViewShared.log?.AddLog($"掩膜：已从当前模板恢复（忽略 {_mask.IgnoredRatio():P1}）");
            }

            // 掩膜编辑器要显示「模板框外一圈」的上下文：
            // 干扰物常常压着模板边框（压爪夹在工件边缘、标签贴到轮廓外），只给 ROI 内部的话，
            // 用户想从外往里画多边形，起手第一点就顶在画布边上，看不见落点，手感极差。
            // pad 取短边的 1/3（24~120px 之间），够看到周边又不至于把窗口撑爆。
            int pad = Math.Clamp(Math.Min(roiW, roiH) / 3, 24, 120);
            byte[] ctxGray = RoiCrop.CropRotatedPadded(_srcGray, _srcW, _srcH,
                rr.X, rr.Y, rr.Width, rr.Height, rr.Angle, pad,
                out int ctxW, out int ctxH, out int rx, out int ry, out int cRoiW, out int cRoiH);
            if (ctxGray == null)
            {
                SetStatus("矩形区域超出图像范围，请把矩形拖回图像内", false);
                return;
            }
            if (cRoiW != roiW || cRoiH != roiH)
            {
                // 两套裁剪口径必须完全一致，不一致就退回「只有 ROI 内部」的版本（pad=0），
                // 宁可少一圈上下文，也不能让掩膜和建模板用的图错位。
                ctxGray = roiGray; ctxW = roiW; ctxH = roiH; rx = 0; ry = 0;
                ViewShared.log?.AddLog($"掩膜：上下文裁剪尺寸不一致（{cRoiW}×{cRoiH} ≠ {roiW}×{roiH}），已退回无外扩模式");
            }

            using (var dlg = new MaskEditorForm(ctxGray, ctxW, ctxH, rx, ry, roiW, roiH, _mask))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                {
                    SetStatus("掩膜编辑已取消（保持原样）");
                    return;
                }
                _mask = dlg.Result;
            }

            UpdateMaskLabel();

            if (_mask == null || _mask.IsEmpty || _mask.IgnoredCount() == 0)
                SetStatus("掩膜已清除：整块区域都参与建模");
            else
                SetStatus($"✓ 掩膜已设置：忽略 {_mask.IgnoredRatio():P1} 区域（{_mask.W}×{_mask.H}）—— 点「创建模板」后生效", true);
        }

        /// <summary>
        /// 当前矩形框住的区域，是不是「当前激活模板当初建的那块」。
        ///
        /// 用途只有一个：决定能不能把 <see cref="TemplateStore.Current"/> 里的掩膜拿过来复用。
        /// 只看尺寸是不够的 —— 同一台设备上换个位置框同样大小的框太常见了，那样会把
        /// **上一块区域的掩膜**套到新区域上，现象是「移了一下矩形，掩膜整个跑偏」。
        /// 所以连中心坐标一起比（允许 1.5px 的拖动抖动）。
        /// </summary>
        private static bool SameRegionAsCurrent(int roiW, int roiH, ShapeView.RotateRect rr)
        {
            var cur = TemplateStore.Current;
            if (cur == null || !cur.HasMask) return false;
            if (cur.Mask.W != roiW || cur.Mask.H != roiH) return false;
            return Math.Abs(cur.TplCenterX - rr.X) <= 1.5f && Math.Abs(cur.TplCenterY - rr.Y) <= 1.5f;
        }

        /// <summary>把当前掩膜状态写进顶部标签（一直可见，省得用户忘了自己画过掩膜）。</summary>
        private void UpdateMaskLabel()
        {
            if (lblMask == null) return;
            if (_mask == null || _mask.IsEmpty || _mask.IgnoredCount() == 0)
            {
                lblMask.Text = "掩膜：未设置（整块参与建模）";
                lblMask.ForeColor = Color.FromArgb(168, 176, 186);
            }
            else
            {
                lblMask.Text = $"掩膜：已忽略 {_mask.IgnoredRatio():P1}";
                lblMask.ForeColor = Color.FromArgb(255, 186, 92);
            }
        }

        /// <summary>作废掩膜与 ROI 缓存（换图 / 重建矩形时调用）。</summary>
        private void ResetMask(string reason)
        {
            bool had = _mask != null && !_mask.IsEmpty && _mask.IgnoredCount() > 0;
            _mask = null;
            _maskRestored = false;           // 换了图/换了矩形，下次点「掩膜」重新按新尺寸找回显
            _roiGray = null; _roiW = 0; _roiH = 0; _roiSig = null;
            UpdateMaskLabel();
            if (had) ViewShared.log?.AddLog($"{reason}，原掩膜已清除");
        }

        /// <summary>
        /// 取当前矩形转正后的 ROI 图（带缓存）。
        ///
        /// 缓存的意义不只是省一次 WarpAffine：掩膜在「这张图」上画的，建模板必须用
        /// 一模一样的那张图。两次分别裁剪虽然结果等价，但只要中间拖动过手柄，
        /// 尺寸就会变，掩膜立刻错位 —— 用同一个缓存对象从根上避免这种情况。
        /// </summary>
        private bool GetRoi(ShapeView.RotateRect rr, out byte[] roiGray, out int roiW, out int roiH)
        {
            roiGray = null; roiW = 0; roiH = 0;
            if (_srcGray == null) return false;

            string sig = $"{rr.X:F2}|{rr.Y:F2}|{rr.Width}|{rr.Height}|{rr.Angle:F3}";
            if (_roiGray != null && sig == _roiSig)
            {
                roiGray = _roiGray; roiW = _roiW; roiH = _roiH;
                return true;
            }

            var g = RoiCrop.CropRotated(_srcGray, _srcW, _srcH, rr.X, rr.Y, rr.Width, rr.Height, rr.Angle,
                                        out int w, out int h);
            if (g == null) return false;

            _roiGray = g; _roiW = w; _roiH = h; _roiSig = sig;
            roiGray = g; roiW = w; roiH = h;
            return true;
        }

        // ======================= 图片载入 =======================

        private void btnCurrentImage_Click(object sender, EventArgs e)
        {
            var mat = GetCurrentImage?.Invoke();
            if (mat == null || mat.Empty())
            {
                SetStatus("当前无图像 —— 请先连好图像源并运行一次，再点「当前图片」", false);
                return;
            }

            try
            {
                // BitmapConverter 只吃 8-bit，其它深度（如 16-bit 相机图）先转
                Mat disp = mat;
                bool needDispose = false;
                if (mat.Type() != MatType.CV_8UC1 && mat.Type() != MatType.CV_8UC3 && mat.Type() != MatType.CV_8UC4)
                {
                    disp = new Mat();
                    mat.ConvertTo(disp, MatType.CV_8UC3);
                    needDispose = true;
                }

                var bmp = BitmapConverter.ToBitmap(disp);
                if (needDispose) disp.Dispose();
                ShowImage(bmp, "已加载当前图像");
            }
            catch (Exception ex)
            {
                SetStatus($"图像转换失败：{ex.Message}", false);
            }
        }

        private void btnOpenImage_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "图片文件|*.bmp;*.png;*.jpg;*.jpeg;*.tif;*.tiff|所有文件|*.*";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var bmp = Imaging.LoadBitmap(dlg.FileName);
                        ShowImage(bmp, $"已打开图片：{dlg.FileName}");
                    }
                    catch (Exception ex)
                    {
                        SetStatus($"打开图片失败：{ex.Message}", false);
                    }
                }
            }
        }

        private void ShowImage(Bitmap bmp, string caption)
        {
            _srcBmp?.Dispose();
            _srcBmp = bmp;
            _srcGray = Imaging.ToGray8(_srcBmp, out _srcW, out _srcH);
            picBox.Image = _srcBmp;
            SetStatus($"{caption}（{_srcW}×{_srcH}）—— 拖动矩形四角/中心/旋转手柄框选模板区域；区域内有压爪/标签/反光等干扰时，先点「掩膜（可选）」把它们标掉（涂抹 / 矩形 / 多边形），再点「创建模板」");

            // 载入图片后自动出现旋转矩形，省去再点一次 Create
            CreateRotateRect();
        }

        // ======================= 创建模板 =======================

        private void btnBuildTemplate_Click(object sender, EventArgs e)
        {
            if (_srcGray == null)
            {
                SetStatus("请先载入图片（当前图片 / 打开图片）", false);
                return;
            }
            if (ViewShared.rotateRect == null)
            {
                SetStatus("请先点「Create」创建旋转矩形区域", false);
                return;
            }

            var rr = ViewShared.rotateRect.GetShape();
            ViewShared.rotaterectdata = rr;

            int longSide = Math.Max(rr.Width, rr.Height);
            if (longSide < 16)
            {
                SetStatus($"矩形区域太小（{rr.Width}×{rr.Height}），请调整到不小于 16×16", false);
                return;
            }

            // 按旋转矩形裁剪，并把倾斜区域「转正」后再建模。
            // 走 GetRoi（带缓存）而不是每次现裁：掩膜就是在这个缓存对象上画的，
            // 两者必须是同一张图、同一尺寸，否则掩膜会错位。
            if (!GetRoi(rr, out var roiGray, out int roiW, out int roiH))
            {
                SetStatus("矩形区域超出图像范围，请把矩形拖回图像内", false);
                return;
            }

            BuildTemplate(roiGray, roiW, roiH, rr);
        }

        private EdgeTemplate.Options TplOptions(TemplateMask mask) => new()
        {
            EdgeThreshold = EdgeThreshold,
            MaxPoints = MaxPoints,
            Levels = 0,   // 0 = 按模板尺寸自动推算金字塔层数
            Mask = mask,
        };

        private void BuildTemplate(byte[] roiGray, int roiW, int roiH, ShapeView.RotateRect rr)
        {
            try
            {
                // 掩膜尺寸必须与这块 ROI 完全一致。对不上就不带掩膜建 ——
                // 错位的掩膜比没有掩膜更糟：它会把正确的边缘点按错误的位置裁掉，
                // 表现出来是「加了掩膜精度反而掉了」，而现场完全想不到是坐标系问题。
                var mask = _mask;

                // 用户这次没进掩膜编辑器（只改了别的参数就点创建）时，沿用当前模板已有的掩膜。
                // 不这么做的话，「打开编辑器 → 手滑点了创建模板」就会把辛苦画的掩膜静默丢掉，
                // 而且现场往往要过几天才发现分数不对。
                if ((mask == null || mask.IsEmpty || mask.IgnoredCount() == 0) && !_maskRestored
                    && SameRegionAsCurrent(roiW, roiH, rr))
                {
                    mask = TemplateStore.Current.Mask;
                    _mask = mask;
                    UpdateMaskLabel();
                    ViewShared.log?.AddLog($"模板：沿用当前模板的掩膜（忽略 {mask.IgnoredRatio():P1}）");
                    _maskRestored = true;
                }

                if (mask != null && !mask.IsEmpty && (mask.W != roiW || mask.H != roiH))
                {
                    SetStatus($"⚠ 矩形改动后模板区域是 {roiW}×{roiH}，而掩膜是 {mask.W}×{mask.H}，本次按无掩膜建模；需要掩膜请重新点「掩膜（可选）」", false);
                    mask = null;
                    _mask = null;
                    UpdateMaskLabel();
                }

                _tpl = EdgeTemplate.Build(roiGray, roiW, roiH, TplOptions(mask));

                // 空模板要当场说清楚原因。原来的写法直接取 Levels[0].Count，空模板会抛索引越界，
                // 状态条只显示"模板创建失败：Index was out of range" —— 现场根本猜不到
                // 是框选到了纯色背景、还是掩膜把整块都遮住了、还是边缘阈值/模板点数不合适。
                if (_tpl.Levels.Count == 0 || _tpl.Levels[0].Count == 0)
                {
                    string why = _tpl.BuildWarning
                                 ?? (mask != null
                                        ? "这块区域里的边缘点全被掩膜遮住了，或者区域本身没有边缘"
                                        : "所选区域里没有可用边缘点");
                    _tpl = null;
                    SetStatus($"✗ 模板创建失败：{why}。请检查矩形区域、掩膜范围、边缘阈值与模板点数。", false);
                    return;
                }

                // 保存建模板时的中心坐标，用于匹配后纠偏
                _tpl.TplCenterX = rr.X;
                _tpl.TplCenterY = rr.Y;
                TemplateStore.Current = _tpl;   // 写入内存激活模板，关窗也不丢，供匹配节点直接取用

                int l0 = _tpl.Levels[0].Count;
                string saved = TemplateStore.Save(_tpl);

                string maskInfo = _tpl.HasMask
                    ? $"｜掩膜 忽略{_tpl.Mask.IgnoredRatio():P1}（挡掉 {_tpl.MaskedPoints} 个边缘点，内缩 {_tpl.Mask.Feather}px）"
                    : "";
                string warn = _tpl.BuildWarning != null ? $"｜⚠ {_tpl.BuildWarning}" : "";
                // 掩膜画太大时会剩很少的点：模板还能用，但鲁棒性已经掉下来了，必须提醒
                if (_tpl.HasMask && l0 < 40)
                    warn += $"｜⚠ 掩膜后只剩 {l0} 个点，鲁棒性会变差，建议缩小掩膜范围或调大「模板点数」";

                SetStatus($"✓ 模板创建成功：{roiW}×{roiH}（中心 {rr.X},{rr.Y} 角度 {rr.Angle:F1}° 已转正）" +
                          $"｜金字塔 {_tpl.Levels.Count} 层｜边缘点 {l0}{maskInfo}{warn}｜建模 {_tpl.BuildMs:F1} ms｜已保存：{saved}", true);
            }
            catch (Exception ex)
            {
                SetStatus($"✗ 模板创建失败：{ex.Message}", false);
            }
        }

        /// <summary>底部状态条提示（success: null=普通, true=成功绿字, false=失败红字）。</summary>
        private void SetStatus(string msg, bool? success = null)
        {
            if (lblStatus == null) return;
            lblStatus.Text = msg;
            lblStatus.ForeColor = success switch
            {
                true => Color.FromArgb(90, 225, 130),    // 绿：成功
                false => Color.FromArgb(255, 110, 110),  // 红：失败
                _ => Color.FromArgb(214, 219, 224),      // 灰白：普通步骤
            };
            ViewShared.log?.AddLog(msg);
        }
    }
}
