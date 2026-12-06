using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using PaddleOCRSharp;
using Vision_Discovery.NodesEdit;
using ShapeView;

namespace Vision_Discovery.Nodes_2d
{
    [STNode("")]
    internal class PaddleOCR : STNode, ISTNodePropertyFilter
    {
        private STNodeOption inMat;
        private STNodeOption out_Data;
        private Mat inMatdata;
        private static PaddleOCREngine engine;          // 完整流水线（det 找框 → rec 认字），整图模式用
        private static PaddleOCREngine engineNoDet;     // 跳过 det（整块当一行），单行区域模式用
        private static readonly object engineLock = new object();
        private CheckBox1 displayCheckBox;

        // ================= 引擎参数：照抄参考实现 OcrTool/OcrEngine.cs =================
        // 参考实现只有一句话值得记：引擎默认值就是对的，只把 max_side_len 顶到 32768。
        //   引擎默认 max_side_len=960，最长边超过 960 的图会被等比缩小后再检测，小字/细节就丢了；
        //   32768 覆盖所有实际图像尺寸（GDI+ 上限约 65535），等于"永不缩放"，按原图分辨率检测。
        //   不能填 int.MaxValue —— 实测 native 侧溢出，结果退化成 1 个 score=0 的空块。
        // 除了这一项，det / rec / cls / rec_img_h / rec_img_w / box_thresh / unclip_ratio 全部不碰，
        // 一律走引擎默认值。之前那些"关掉 det 走单行直送"、"自己收紧包围盒"、"调 rec_img_w"的花活
        // 都是在偏离参考实现，越调越不像，已全部删除。
        internal const int NO_DOWNSCALE = 32768;

        // ================= 识别引擎参数（面板上只留模型选择） =================

        private int _ModelLevel = 0;
        [STNodeProperty("模型", "选择 OCR 模型：V6-Tiny(最快) / V6-Small / V5-CN(中英文) / V5-EN(英文数字)，点击下拉选择", DescriptorType = typeof(DescriptorForModelLevel))]
        public int ModelLevel { get { return _ModelLevel; } set { _ModelLevel = value; ResetEngine(); Invalidate(); } }

        // ================= 结果过滤 =================

        private float _MinScore = 0f;
        [STNodeProperty("最低置信度", "最低置信度，低于此分数的文本块将被丢弃（0 = 不过滤，与参考实现一致）")]
        public float MinScore { get { return _MinScore; } set { _MinScore = value; Invalidate(); } }

        private bool _SetSize = false;
        [STNodeProperty("尺寸过滤", "是否按文本框尺寸过滤")]
        public bool SetSize
        {
            get { return _SetSize; }
            set
            {
                if (_SetSize == value) return;
                _SetSize = value;
                Shared.nodeGrad?.Refresh();   // 四个尺寸阈值随开关显隐
                Invalidate();
            }
        }

        private int _Width = 0;
        [STNodeProperty("宽度", "文本框宽度基准值")]
        public int WidthTess { get { return _Width; } set { _Width = value; } }

        private int _WidthOffset = 0;
        [STNodeProperty("宽度偏差", "文本框宽度允许的偏差 ±")]
        public int WidthOffset { get { return _WidthOffset; } set { _WidthOffset = value; } }

        private int _Height = 0;
        [STNodeProperty("高度", "文本框高度基准值")]
        public int HeightTess { get { return _Height; } set { _Height = value; } }

        private int _HeightOffset = 0;
        [STNodeProperty("高度偏差", "文本框高度允许的偏差 ±")]
        public int HeightOffset { get { return _HeightOffset; } set { _HeightOffset = value; } }

        // ================= 绘制 =================

        private bool _DrawMark = false;
        [STNodeProperty("绘制标记", "是否绘制文本框")]
        public bool _DrawMarkProp
        {
            get { return _DrawMark; }
            set
            {
                if (_DrawMark == value) return;
                _DrawMark = value;
                Shared.nodeGrad?.Refresh();   // 线宽/框颜色随开关显隐
                Invalidate();
            }
        }

        private bool _DrawText = true;
        [STNodeProperty("绘制文字", "是否把识别到的文字绘制在框的上方")]
        public bool DrawText
        {
            get { return _DrawText; }
            set
            {
                if (_DrawText == value) return;
                _DrawText = value;
                Shared.nodeGrad?.Refresh();   // 文字大小/文字颜色随开关显隐
                Invalidate();
            }
        }

        private float _TextScale = 1.0f;
        [STNodeProperty("文字大小", "绘制文字的大小缩放比例")]
        public float TextScale { get { return _TextScale; } set { _TextScale = value; Invalidate(); } }

        private int _Thickness = 1;
        [STNodeProperty("线宽", "文本框线宽")]
        public int Thickness { get { return _Thickness; } set { _Thickness = value; Invalidate(); } }

        private Color _Color1 = Color.SpringGreen;
        [STNodeProperty("框颜色", "文本框颜色", DescriptorType = typeof(DescriptorForColor))]
        public Color Color1 { get { return _Color1; } set { _Color1 = value; } }

        private Color _TextColor = Color.Red;
        [STNodeProperty("文字颜色", "识别文字颜色", DescriptorType = typeof(DescriptorForColor))]
        public Color TextColor { get { return _TextColor; } set { _TextColor = value; } }

        // ================= 旋转区域（只由节点上的 ✎ 在图上绘制，属性面板不显示） =================
        private int _RotX = 0;
        [STNodeProperty("区域X", "旋转框中心X（由 ✎ 在图上绘制，不要手填）")]
        public int RotX { get { return _RotX; } set { _RotX = value; Invalidate(); } }

        private int _RotY = 0;
        [STNodeProperty("区域Y", "旋转框中心Y（由 ✎ 绘制）")]
        public int RotY { get { return _RotY; } set { _RotY = value; Invalidate(); } }

        private int _RotW = 0;
        [STNodeProperty("区域宽", "旋转框宽度（由 ✎ 绘制）")]
        public int RotW { get { return _RotW; } set { _RotW = value; Invalidate(); } }

        private int _RotH = 0;
        [STNodeProperty("区域高", "旋转框高度（由 ✎ 绘制）")]
        public int RotH { get { return _RotH; } set { _RotH = value; Invalidate(); } }

        private float _RotAngle = 0;
        [STNodeProperty("区域角度", "旋转框角度(度)（由 ✎ 绘制）")]
        public float RotAngle { get { return _RotAngle; } set { _RotAngle = value; Invalidate(); } }

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "4-字符识别";

            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            out_Data = this.OutputOptions.Add("OCR", typeof(string), false);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1(55, 18, 120, 20);
            this.Controls.Add(displayCheckBox);

            // ✎ 按钮：在输入图上绘制带旋转的矩形作为标记区域
            var rotCtrl = new STNodeControl();
            rotCtrl.Text = "✎";
            rotCtrl.Location = new System.Drawing.Point(0, 23);
            rotCtrl.Width = 15;
            rotCtrl.Height = 15;
            rotCtrl.Font = new System.Drawing.Font("Segoe UI Symbol", 6.0f);
            this.Controls.Add(rotCtrl);
            rotCtrl.MouseClick += new MouseEventHandler(ctrl_MouseClickRotateRect);
        }

        void ctrl_MouseClickRotateRect(object sender, MouseEventArgs e)
        {
            if (inMatdata == null || inMatdata.Empty())
            {
                Shared.loglist.AddLog("请先连接并输入图片，再绘制区域");
                return;
            }
            if (_RotW <= 0 || _RotH <= 0)
            {
                int cx = inMatdata.Width / 2;
                int cy = inMatdata.Height / 2;
                int w = Math.Max(50, inMatdata.Width / 3);
                int h = Math.Max(50, inMatdata.Height / 3);
                ShapeView.ViewShared.rotaterectdata.X = cx;
                ShapeView.ViewShared.rotaterectdata.Y = cy;
                ShapeView.ViewShared.rotaterectdata.Width = w;
                ShapeView.ViewShared.rotaterectdata.Height = h;
                ShapeView.ViewShared.rotaterectdata.Angle = 0;
            }
            else
            {
                ShapeView.ViewShared.rotaterectdata.X = _RotX;
                ShapeView.ViewShared.rotaterectdata.Y = _RotY;
                ShapeView.ViewShared.rotaterectdata.Width = _RotW;
                ShapeView.ViewShared.rotaterectdata.Height = _RotH;
                ShapeView.ViewShared.rotaterectdata.Angle = _RotAngle;
            }

            Image img = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(inMatdata);
            ShapeView.ViewShared.CreateShape(ShapeView.Shapes.RotateRect, img);
            if (ShapeView.ViewShared.rotateRect == null) return;

            var rotaterect = ShapeView.ViewShared.rotateRect.GetShape();
            _RotX = (int)rotaterect.X;
            _RotY = (int)rotaterect.Y;
            _RotW = (int)rotaterect.Width;
            _RotH = (int)rotaterect.Height;
            _RotAngle = rotaterect.Angle;

            if (_RotW > 0 && _RotH > 0)
            {
                Shared.nodeGrad?.Refresh();
                this.Invalidate();
                Shared.loglist.AddLog($"{Title}:区域已设置 center=({_RotX},{_RotY}) {_RotW}x{_RotH} angle={_RotAngle:F1}");
            }
        }

        void op_DataTransfer(object sender, STNodeOptionEventArgs e)
        {
            if (e.Status == ConnectionStatus.Connected)
            {
                if (sender == inMat)
                {
                    if (e.TargetOption.Data != null)
                    {
                        inMatdata = (Mat)e.TargetOption.Data;
                        TesseractDetect();
                    }
                }
            }
            else
            {
                if (sender == inMat)
                {
                    inMatdata = null;
                }
            }
        }

        public void TesseractDetect()
        {
            if (inMatdata == null || inMatdata.Empty()) return;

            // 是否单行区域模式：画了 ✎ 区域就按"单行"处理，跳过 det 检测（理由见 InitEngine）。
            // 必须在 InitEngine 之前算出来，因为两种模式用的是不同的引擎实例。
            bool regionMode = _RotW > 0 && _RotH > 0;
            if (!InitEngine(regionMode)) return;

            var swAll = System.Diagnostics.Stopwatch.StartNew();
            var sb = new System.Text.StringBuilder();
            Mat dst = null;
            Mat roi = null;
            Mat feedTmp = null;     // 本方法新分配的"三通道送入图"（灰度补通道等的产物），最终由 finally 释放
            int offX = 0;
            int offY = 0;
            long tRoi = 0, tCrop = 0, tOcr = 0, tDraw = 0;
            OCRResult ocrResult = null;

            // 把"送进引擎那张图"里的坐标换回整图坐标。
            // 区域模式下 roi 是从原图剪出来的（可能带旋转），要么加回裁剪原点，要么反向旋转；
            // 整图模式下只是加偏移（现在偏移恒为 0，留着是为了将来支持上游 ROI）。
            Func<OpenCvSharp.Point, OpenCvSharp.Point> toFull = p => new OpenCvSharp.Point(p.X + offX, p.Y + offY);

            try
            {
                Mat workImg;
                int regionW = 0, regionH = 0;   // 区域原始尺寸（画框/画字必须用它）
                if (regionMode)
                {
                    // 区域模式：从原图像素里 1:1 剪出来交给模型，全程不缩放。
                    //
                    // ★ 角度为 0 时绕开 WarpPerspective：即使变换矩阵就是单位阵，它也会走一遍
                    //   双线性重采样（输出坐标落在半像素上时整幅图都被插值一次）。相机已经拍清楚了、
                    //   定位也定准了，再重采样一遍纯属自损清晰度。整数矩形直剪是零插值、零损失。
                    //   只有真的歪了（角度≠0）才必须重采样，那时才走透视拉正。
                    bool axisAligned = Math.Abs(_RotAngle) < 0.05;
                    if (axisAligned)
                    {
                        var want = new OpenCvSharp.Rect(_RotX - _RotW / 2, _RotY - _RotH / 2,
                                                        Math.Max(1, _RotW), Math.Max(1, _RotH));
                        var safe = want.Intersect(new OpenCvSharp.Rect(0, 0, inMatdata.Cols, inMatdata.Rows));
                        if (safe.Width <= 1 || safe.Height <= 1)
                        {
                            Shared.loglist.AddLog($"{Title}:区域({want.X},{want.Y},{want.Width}x{want.Height})不在图像范围内");
                            return;
                        }
                        roi = new Mat(inMatdata, safe).Clone();   // 原像素直剪，宽高与区域完全一致

                        // 贴边时 safe 会被裁短，坐标必须按实际裁剪原点换算，不能按区域中心算
                        int ox = safe.X, oy = safe.Y;
                        toFull = p => new OpenCvSharp.Point(p.X + ox, p.Y + oy);
                    }
                    else
                    {
                        double rad = _RotAngle * Math.PI / 180.0;
                        double hw = _RotW / 2.0, hh = _RotH / 2.0;
                        double[] lx = { -hw, hw, hw, -hw };
                        double[] ly = { -hh, -hh, hh, hh };
                        OpenCvSharp.Point2f[] src = new OpenCvSharp.Point2f[4];
                        for (int i = 0; i < 4; i++)
                        {
                            double rx = lx[i] * Math.Cos(rad) - ly[i] * Math.Sin(rad);
                            double ry = lx[i] * Math.Sin(rad) + ly[i] * Math.Cos(rad);
                            src[i] = new OpenCvSharp.Point2f((float)(_RotX + rx), (float)(_RotY + ry));
                        }

                        // 透视变换把旋转框拉正。输出尺寸 = 区域的原始尺寸，1:1 不缩放。
                        OpenCvSharp.Point2f[] dstP = new OpenCvSharp.Point2f[] {
                            new OpenCvSharp.Point2f(0, 0),
                            new OpenCvSharp.Point2f(_RotW, 0),
                            new OpenCvSharp.Point2f(_RotW, _RotH),
                            new OpenCvSharp.Point2f(0, _RotH) };
                        Mat M = Cv2.GetPerspectiveTransform(src, dstP);
                        roi = new Mat();
                        // 边界用复制填充而不是默认的黑色：框贴近图像边缘时会补出一圈黑边，
                        // 黑边会被模型当成内容。
                        Cv2.WarpPerspective(inMatdata, roi, M, new OpenCvSharp.Size(_RotW, _RotH),
                            InterpolationFlags.Linear, BorderTypes.Replicate);
                        M.Dispose();

                        // 旋转区域：局部坐标 → 减区域半宽半高 → 反向旋转 → 加回区域中心
                        double cx = _RotX, cy = _RotY, ang = rad;
                        toFull = p =>
                        {
                            double px = p.X - _RotW / 2.0;
                            double py = p.Y - _RotH / 2.0;
                            double fx = px * Math.Cos(ang) - py * Math.Sin(ang);
                            double fy = px * Math.Sin(ang) + py * Math.Cos(ang);
                            return new OpenCvSharp.Point((int)Math.Round(cx + fx), (int)Math.Round(cy + fy));
                        };
                    }
                    workImg = roi;
                    regionW = roi.Cols;
                    regionH = roi.Rows;
                }
                else
                {
                    // 整图模式：上游给什么就是什么。上游（图像源）在 BuildOutputMat 里已经统一转成
                    // 单通道灰度，这里原样拿走，不再为了"显示好看"提前转一次彩色。
                    workImg = inMatdata;
                }
                // 截取 + 旋转放平到此结束（实测这一整段在 900x220 上不到 1ms）
                tRoi = swAll.ElapsedMilliseconds;

                // 直接把 Mat 的内存指针交给引擎，省掉 ToBitmap(全图) + Clone(全图) 两次拷贝。
                // 前提：8 位、**三通道 BGR**、内存连续。
                //
                // ★ 通道数必须是 3：引擎内部按 3 通道处理（它自己要做一次彩色→灰度），
                //   实测把 1 通道灰度图直传进去会抛
                //   "PaddleOCR Err：Invalid number of channels in input image ('scn' is 1)"，
                //   一个块都出不来。参考实现传的是 Bitmap（恒 24bpp 三通道）所以撞不到这个坑。
                //   工业相机出灰度图很常见，这里统一补成 3 通道（通道复制，不是缩放）。
                //
                // ★ 整条链的分工：上游给的是单通道灰度（ROI 已裁好、需要时已旋转放正），
                //   到这里才补第三通道，补完立刻交给引擎。补通道是"调用层适配器"，
                //   不改下游、不改上游，也不做任何缩放/重采样。
                Mat feed = workImg;
                if (feed.Depth() != MatType.CV_8U)
                {
                    feedTmp = new Mat();
                    feed.ConvertTo(feedTmp, MatType.CV_8U);
                    feed = feedTmp;
                }
                if (feed.Channels() == 4)
                {
                    var t = new Mat();
                    Cv2.CvtColor(feed, t, ColorConversionCodes.BGRA2BGR);
                    feedTmp?.Dispose();
                    feedTmp = t;
                    feed = feedTmp;
                }
                else if (feed.Channels() != 3)
                {
                    // 1 通道（灰度）或其它异常通道数：统一补成 BGR 三通道
                    var t = new Mat();
                    Cv2.CvtColor(feed, t, ColorConversionCodes.GRAY2BGR);
                    feedTmp?.Dispose();
                    feedTmp = t;
                    feed = feedTmp;
                }
                if (!feed.IsContinuous())
                {
                    var t = feed.Clone();
                    feedTmp?.Dispose();
                    feedTmp = t;
                    feed = feedTmp;
                }

                // ★ 小窗画布 = 真正送进引擎的那一张（所见即所喂，画布和输入不会再对不上）
                //
                //   两种情况：
                //   ① feed 是本方法新造的（灰度补通道 / BGRA→BGR / 深度转换 / 非连续克隆）：
                //      它已经和上游彻底脱钩，直接拿来当画布用，**省掉一次全 ROI 的三通道拷贝**。
                //   ② feed 仍然是上游的 workImg（上游本来就是 3 通道连续图）：必须克隆一份，
                //      绝不能把识别框画到上游节点的 Mat 上——那会污染整条链。
                //
                //   DetectText 只按指针读、同步返回，返回后 feed 的内容随便改，共用是安全的。
                dst = ReferenceEquals(feed, workImg) ? feed.Clone() : feed;
                tCrop = swAll.ElapsedMilliseconds;

                // 送检尺寸：OCR 耗时几乎只跟这张图的面积成正比，打出来便于对照日志里的耗时
                int feedW = feed.Width, feedH = feed.Height;

                OCRResult r;
                lock (engineLock)
                {
                    // 单行区域模式 → engineNoDet（跳过 det，整块当作一行直接认字）
                    // 整图模式       → engine  （完整流水线：det 找框 → 按框裁 → rec 认字）
                    var eng = regionMode ? engineNoDet : engine;
                    r = eng.DetectText(feed.Data, feed.Width, feed.Height, feed.Channels());
                }
                ocrResult = r;
                tOcr = swAll.ElapsedMilliseconds;

                // ===== 1) 先收集所有通过过滤的文本块（不绘制）=====
                // 每个块除了文字，还要带一份"全图坐标下的四个角点"：det 输出本来就是任意四边形，
                // 用外接矩形画会把斜着的行画歪，所以直接按四点连多边形。
                var blocks = new List<(string text, OpenCvSharp.Rect rectLocal, OpenCvSharp.Point[] quadFull)>();
                if (ocrResult != null && ocrResult.TextBlocks != null)
                {
                    foreach (var block in ocrResult.TextBlocks)
                    {
                        if (block == null) continue;

                        int minX, minY, maxX, maxY;
                        OpenCvSharp.Point[] quadLocal;
                        if (block.BoxPoints != null && block.BoxPoints.Count > 0)
                        {
                            minX = int.MaxValue; minY = int.MaxValue;
                            maxX = int.MinValue; maxY = int.MinValue;
                            quadLocal = new OpenCvSharp.Point[block.BoxPoints.Count];
                            for (int i = 0; i < block.BoxPoints.Count; i++)
                            {
                                var p = block.BoxPoints[i];
                                quadLocal[i] = new OpenCvSharp.Point(p.X, p.Y);
                                minX = Math.Min(minX, p.X);
                                minY = Math.Min(minY, p.Y);
                                maxX = Math.Max(maxX, p.X);
                                maxY = Math.Max(maxY, p.Y);
                            }
                        }
                        else
                        {
                            // 拿不到框就退回"送进去的整块图"，不能让识别结果凭空丢掉
                            minX = 0; minY = 0;
                            maxX = Math.Max(1, (regionW > 0 ? regionW : workImg.Cols) - 1);
                            maxY = Math.Max(1, (regionH > 0 ? regionH : workImg.Rows) - 1);
                            quadLocal = new[]
                            {
                                new OpenCvSharp.Point(minX, minY),
                                new OpenCvSharp.Point(maxX, minY),
                                new OpenCvSharp.Point(maxX, maxY),
                                new OpenCvSharp.Point(minX, maxY)
                            };
                        }

                        if (_MinScore > 0 && block.Score < _MinScore)
                            continue;

                        int w = Math.Max(1, maxX - minX);
                        int h = Math.Max(1, maxY - minY);

                        if (_SetSize)
                        {
                            if (w < (_Width - _WidthOffset) || w > (_Width + _WidthOffset) ||
                                h < (_Height - _HeightOffset) || h > (_Height + _HeightOffset))
                                continue;
                        }

                        sb.Append(block.Text);

                        // 区域模式下坐标是相对于 roi 的；整图模式下需要加偏移
                        var rectLocal = new OpenCvSharp.Rect(minX, minY, w, h);
                        var quadFull = new OpenCvSharp.Point[quadLocal.Length];
                        for (int i = 0; i < quadLocal.Length; i++)
                            quadFull[i] = toFull(quadLocal[i]);
                        blocks.Add((block.Text, rectLocal, quadFull));
                    }
                }

                // ===== 2) 结果图：框用 Cv2（便宜），文字攒成一批，一次 Mat→Bitmap→Mat 往返 =====
                bool hasResult = Shared.mResultMat != null && !Shared.mResultMat.IsDisposed && !Shared.mResultMat.Empty();

                if (hasResult && _DrawMark)
                {
                    foreach (var b in blocks)
                        Cv2.Polylines(Shared.mResultMat, new[] { b.quadFull }, true,
                                      Shared.ColorToScalar(_Color1), _Thickness, LineTypes.Link8);

                    // 一个块都没检出时，至少把 ✎ 框的区域轮廓画出来，让人知道跑过、框在哪
                    if (regionMode && blocks.Count == 0)
                    {
                        double rad = _RotAngle * Math.PI / 180.0;
                        double hw = _RotW / 2.0, hh = _RotH / 2.0;
                        double[] lx = { -hw, hw, hw, -hw };
                        double[] ly = { -hh, -hh, hh, hh };
                        OpenCvSharp.Point[] poly = new OpenCvSharp.Point[4];
                        for (int i = 0; i < 4; i++)
                        {
                            double rx = lx[i] * Math.Cos(rad) - ly[i] * Math.Sin(rad);
                            double ry = lx[i] * Math.Sin(rad) + ly[i] * Math.Cos(rad);
                            poly[i] = new OpenCvSharp.Point((int)(_RotX + rx), (int)(_RotY + ry));
                        }
                        Cv2.Polylines(Shared.mResultMat, new[] { poly }, true,
                                      Shared.ColorToScalar(_Color1), _Thickness, LineTypes.Link8);
                    }
                }

                // 文字画在各自检测框的左上方（det 已经告诉我们每行在哪，不需要再猜位置）
                if (hasResult && _DrawText && blocks.Count > 0)
                {
                    var texts = new List<(string text, OpenCvSharp.Rect rect)>();
                    foreach (var b in blocks)
                        if (!string.IsNullOrEmpty(b.text))
                            texts.Add((b.text, b.rectLocal));
                    DrawTextsOnMat(Shared.mResultMat, texts, _TextColor, _TextScale, toFull);
                }

                // ===== 3) 节点小窗：调试视图，勾选就显示全部内容（框+文字），同样一次性批量绘制 =====
                if (displayCheckBox.Checked && dst != null)
                {
                    foreach (var b in blocks)
                        Cv2.Rectangle(dst, b.rectLocal, Shared.ColorToScalar(_Color1), _Thickness);

                    if (blocks.Count > 0)
                    {
                        var texts = new List<(string text, OpenCvSharp.Rect rect)>();
                        foreach (var b in blocks)
                            if (!string.IsNullOrEmpty(b.text)) texts.Add((b.text, b.rectLocal));
                        DrawTextsOnMat(dst, texts, _TextColor, _TextScale);
                    }
                }
                tDraw = swAll.ElapsedMilliseconds;

                string ocrModeText = regionMode ? "单行直识/跳det" : "检测+识别";
                Shared.loglist.AddLog($"{Title}:耗时[{ocrModeText}] 截取放平{tRoi}ms 补通道{tCrop - tRoi}ms OCR{tOcr - tCrop}ms 绘制{tDraw - tOcr}ms 合计{tDraw}ms（{blocks.Count}块，送检{feedW}x{feedH}）");
            }
            catch (Exception ex)
            {
                Shared.loglist.AddLog($"{Title}:{ex.Message}");
            }
            finally
            {
                // 结果图片：补全"画结果"入口，与查找/拟合类算子保持一致
                // （已在本方法内把文本框/文字/区域轮廓画到 Shared.mResultMat；owner=Title 与图像源底图累积）
                DisplayScheduler.SubmitResult(Shared.mResultMat, null, Title);

                // 小窗：dst 就是本次真正送进引擎的那张图（已补成三通道），框和文字已画在上面。
                // 必须放在释放之前——CreatNodeWindow 内部已同步把 Mat 转成 Bitmap，
                // 之后 dst / feedTmp / roi 才能安全释放。
                DisplayScheduler.SubmitWindow(Title, dst, displayCheckBox.Checked);

                // dst 可能直接借用 feedTmp（省拷贝那条路），别重复释放
                if (dst != null && !ReferenceEquals(dst, roi) && !ReferenceEquals(dst, feedTmp)) dst.Dispose();
                feedTmp?.Dispose();
                if (roi != null) roi.Dispose();
            }
            string resultText = sb.ToString();
            out_Data.TransferData(resultText);
            Shared.loglist.AddLog($"{Title}:result:{resultText}");
        }

        /// <summary>
        /// 在 Mat 上批量绘制多段文字（框上方）。
        ///
        /// <para>关键优化：不再"整张图 ToBitmap → 画完再 ToMat 写回"。结果图动辄 400 万像素，
        /// 一次全图往返约 10ms，而文字只占几万个像素。这里先算出每段文字的目标位置，
        /// 再<b>只对文字所在的那一小块</b>做往返——<c>new Mat(img, rect)</c> 是共享内存的 ROI 视图，
        /// <c>CopyTo</c> 直接写回原图，不需要把整幅图搬来搬去。</para>
        /// </summary>
        private void DrawTextsOnMat(Mat img, List<(string text, OpenCvSharp.Rect rect)> items, Color color, float scale,
                                    Func<OpenCvSharp.Point, OpenCvSharp.Point> toFull = null)
        {
            if (img == null || img.Empty() || items == null || items.Count == 0) return;

            float fontSize = (scale <= 0 ? 1.0f : scale) * 16f;

            // 区域模式下传入的 rect 是 ROI 局部坐标，画到整图结果上要先换算
            Func<OpenCvSharp.Rect, OpenCvSharp.Rect> mapRect = r =>
            {
                if (toFull == null) return r;
                var p = toFull(new OpenCvSharp.Point(r.X, r.Y));
                return new OpenCvSharp.Rect(p.X, p.Y, r.Width, r.Height);
            };

            try
            {
                using (var font = new Font("Microsoft YaHei", fontSize, FontStyle.Regular, GraphicsUnit.Pixel))
                using (var brush = new SolidBrush(color))
                using (var ruler = new Bitmap(1, 1))
                using (var mg = Graphics.FromImage(ruler))
                {
                    foreach (var item in items)
                    {
                        string text = item.text;
                        if (string.IsNullOrEmpty(text)) continue;

                        var textSize = mg.MeasureString(text, font);
                        int tw = (int)Math.Ceiling(textSize.Width);
                        int th = (int)Math.Ceiling(textSize.Height);
                        if (tw <= 0 || th <= 0) continue;

                        var rc = mapRect(item.rect);

                        // 文字显示在框的左上方；越界时回收到画布内
                        int tx = rc.X;
                        int ty = rc.Y - th - 2;
                        if (ty < 0) ty = rc.Y;
                        if (tx + tw > img.Cols) tx = Math.Max(0, img.Cols - tw);
                        if (tx < 0) tx = 0;
                        if (ty + th > img.Rows) ty = Math.Max(0, img.Rows - th);
                        if (ty < 0) ty = 0;

                        // 只转换文字所在的这一小块（四周留 2px 给抗锯齿边缘）
                        int rx = Math.Max(0, tx - 2);
                        int ry = Math.Max(0, ty - 2);
                        int rw = Math.Min(img.Cols - rx, tw + 4);
                        int rh = Math.Min(img.Rows - ry, th + 4);
                        if (rw <= 0 || rh <= 0) continue;

                        using (var view = new Mat(img, new OpenCvSharp.Rect(rx, ry, rw, rh)))
                        using (var bmp = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(view))
                        {
                            using (var g = Graphics.FromImage(bmp))
                            {
                                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                                g.DrawString(text, font, brush, tx - rx, ty - ry);
                            }
                            using (var back = OpenCvSharp.Extensions.BitmapConverter.ToMat(bmp))
                            {
                                back.CopyTo(view);
                            }
                        }
                    }
                }
            }
            catch
            {
                // GDI+ 失败则回退到 OpenCV（仅英文/数字可用）
                foreach (var item in items)
                {
                    if (string.IsNullOrEmpty(item.text)) continue;
                    var rc = mapRect(item.rect);
                    Cv2.PutText(img, item.text, new OpenCvSharp.Point(rc.X, Math.Max(10, rc.Y - 2)),
                        HersheyFonts.HersheySimplex, scale <= 0 ? 1.0 : scale, Shared.ColorToScalar(color), 1);
                }
            }
        }

        private OCRModelConfig BuildModelConfig(int level)
        {
            try
            {
                switch (level)
                {
                    case 0: return OCRModelConfig.V6_Tiny;
                    case 1: return OCRModelConfig.V6_Small;
                    case 2: return OCRModelConfig.V5_CN;
                    case 3: return OCRModelConfig.V5_EN;
                    default: return OCRModelConfig.V6_Tiny;
                }
            }
            catch
            {
                return null;
            }
        }

        private bool InitEngine(bool skipDet)
        {
            if (skipDet ? engineNoDet != null : engine != null) return true;
            lock (engineLock)
            {
                if (skipDet ? engineNoDet != null : engine != null) return true;
                try
                {
                    // ★ 这一段就是参考实现 OcrTool/OcrEngine.cs 的 CreateParameter，逐行照抄：
                    //   除 max_side_len 之外，det / rec / cls / rec_img_h / rec_img_w /
                    //   box_thresh / unclip_ratio / batch 全部保持引擎默认，一个都不改。
                    //   引擎默认就是 det=rec=cls=true，和参考实现的识别行为完全一致。
                    OCRParameter parameter = new OCRParameter();
                    parameter.use_gpu = false;
                    parameter.cpu_math_library_num_threads = Math.Max(2, Environment.ProcessorCount / 2);
                    parameter.enable_mkldnn = true;
                    parameter.use_angle_cls = true;
                    parameter.visualize = false;
                    parameter.max_side_len = NO_DOWNSCALE;

                    // ★ 唯一一处主动偏离参考实现：单行区域模式下关掉 det（用户 2026-10-27 明确要求）。
                    //
                    //   原因：det（文本检测）干的事是"在整张图里找文字在哪一行"，输出每行的四角坐标。
                    //   而 ✎ 区域已经把"字在哪"指定死了，里面就一行 —— det 再找一遍是纯重复劳动。
                    //
                    //   实测（V6-Tiny，本机，用引擎自带的 det 开关把两段拆开单跑）：
                    //     · 紧贴单行 ROI 1000x160：det=on 42.35ms / det=off 7.76ms，快 5.5 倍；
                    //     · det 占整条 OCR 的 78%~87%，而且大头是 det 的固定成本，跟 ROI 大小关系不大；
                    //     · 更要命的是 det 会把短边放大到约 160~192 再推理，所以框得越扁越慢：
                    //       宽度固定 960 时，高 140 要 51ms，高 160 只要 24ms —— ROI 收小反而不省时间。
                    //
                    //   安全性（实测确认）：
                    //     · det=off 仍返回 1 个 TextBlock，BoxPoints 是整块 ROI 的四角、Score≈1.0，
                    //       能正常参与"最低置信度 / 尺寸过滤"和绘制，不需要改下游任何代码；
                    //     · ROI 两侧留 2600px 空白照样认对，rec 内部自己会处理缩放；
                    //     · 但 ROI 里若真有两行，det=off 会把两行当一行认（实测只认出 "KK99877"）。
                    //       所以只对"画了 ✎ 区域"关闭，整图模式必须保留 det。
                    if (skipDet) parameter.det = false;

                    OCRModelConfig config = BuildModelConfig(_ModelLevel);
                    var built = new PaddleOCREngine(config, parameter);
                    if (skipDet) engineNoDet = built; else engine = built;
                }
                catch (Exception ex)
                {
                    Shared.loglist.AddLog($"PaddleOCR 初始化失败:{ex.Message}");
                    if (skipDet) engineNoDet = null; else engine = null;
                    return false;
                }
            }
            return true;
        }

        private void ResetEngine()
        {
            lock (engineLock)
            {
                try { engine?.Dispose(); } catch { }        // 旧引擎不释放会一直占着模型内存
                try { engineNoDet?.Dispose(); } catch { }
                engine = null;
                engineNoDet = null;
            }
        }

        // ---- ISTNodePropertyFilter：只显示"当前配置下真正生效"的参数 ----
        // 原则：一个参数如果改了没用、或者由别的地方（✎ 图形绘制 / 上级开关）决定，就不该摆在面板里。
        // 注意：隐藏只影响面板显示，序列化仍按 [STNodeProperty] 反射读写，流程保存/加载不受影响。
        public bool IsPropertyVisible(PropertyInfo property)
        {
            if (property == null) return true;

            switch (property.Name)
            {
                // ---- 旋转区域几何：全部由节点上的 ✎ 图形绘制产生，手填数字只会和实际框对不上 ----
                case "RotX":
                case "RotY":
                case "RotW":
                case "RotH":
                case "RotAngle":
                    return false;

                // ---- 尺寸过滤的四个阈值：开了尺寸过滤才有意义 ----
                case "WidthTess":
                case "WidthOffset":
                case "HeightTess":
                case "HeightOffset":
                    return _SetSize;

                // ---- 绘制子参数：跟着各自的绘制开关走 ----
                case "Thickness":
                case "Color1":
                    return _DrawMark;
                case "TextScale":
                case "TextColor":
                    return _DrawText;
            }
            return true;
        }
    }
}
