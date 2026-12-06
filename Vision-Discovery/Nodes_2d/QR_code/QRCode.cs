using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZXing;
using ZXing.Common;
using Vision_Discovery.NodesEdit;
using Vision_Discovery;
using ShapeView;

namespace VisionMaster.QR_code
{
    [STNode("")]
    internal class QRCode : STNode
    {
        private STNodeOption inMat;
        private STNodeOption outData;
        private Mat inMatdata;
        private CheckBox1 displayCheckBox;
        private ZXing.Windows.Compatibility.BarcodeReader reader;

        // ================= 识别参数 =================
        
        private int _QRType = 4; // 默认"全部类型"
        [STNodeProperty("码制类型", "选择二维码类型，点击下拉选择", DescriptorType = typeof(DescriptorForQRCodeType))]
        public int QRType
        {
            get { return _QRType; }
            set
            {
                _QRType = value;
                InitReader();
            }
        }

        private int _DetectMode = 1; // 0=快速模式, 1=严格模式
        [STNodeProperty("检测模式", "选择检测模式：快速模式(速度快) / 严格模式(更准确)", DescriptorType = typeof(DescriptorForDetectMode))]
        public int DetectMode
        {
            get { return _DetectMode; }
            set
            {
                _DetectMode = value;
                InitReader();
            }
        }

        private int _ColorMode = 0; // 0=白底黑码, 1=黑底白码
        [STNodeProperty("颜色模式", "选择码的颜色：白底黑码 / 黑底白码", DescriptorType = typeof(DescriptorForColorMode))]
        public int ColorMode
        {
            get { return _ColorMode; }
            set
            {
                _ColorMode = value;
                InitReader();
            }
        }

        private bool _TryRotate = true;
        [STNodeProperty("旋转识别", "尝试识别旋转后的二维码（0/90/180/270度）")]
        public bool TryRotate
        {
            get { return _TryRotate; }
            set
            {
                _TryRotate = value;
                InitReader();
            }
        }

        private int _MinSize = 0;
        [STNodeProperty("最小尺寸", "最小二维码尺寸（像素），0表示不限制，用于过滤小噪点")]
        public int MinSize
        {
            get { return _MinSize; }
            set
            {
                _MinSize = Math.Max(0, value);
                InitReader();
            }
        }

        private int _MaxSize = 0;
        [STNodeProperty("最大尺寸", "最大二维码尺寸（像素），0表示不限制，用于过滤大区域误检")]
        public int MaxSize
        {
            get { return _MaxSize; }
            set
            {
                _MaxSize = Math.Max(0, value);
                InitReader();
            }
        }

        // 内部常量：二值化器默认使用 HybridBinarizer，网格检测固定 3x3
        private const int BINARIZER = 0; // 0=HybridBinarizer
        private const int GRID_ROWS = 3;
        private const int GRID_COLS = 3;

        // ================= 绘制参数 =================

        private bool _DrawMark = true;
        [STNodeProperty("绘制搜索框", "是否绘制搜索区域框（区域模式画铅笔头的旋转矩形，整图模式画图像边界）")]
        public bool DrawMark
        {
            get { return _DrawMark; }
            set { _DrawMark = value; }
        }

        private bool _DrawResult = true;
        [STNodeProperty("绘制结果", "是否绘制二维码检测框")]
        public bool DrawResult
        {
            get { return _DrawResult; }
            set { _DrawResult = value; }
        }

        private Color _BoxColor = Color.Yellow;
        [STNodeProperty("框颜色", "检测框颜色", DescriptorType = typeof(DescriptorForColor))]
        public Color BoxColor
        {
            get { return _BoxColor; }
            set { _BoxColor = value; }
        }

        private int _Thickness = 2;
        [STNodeProperty("线宽", "检测框线宽")]
        public int Thickness
        {
            get { return _Thickness; }
            set { _Thickness = value; }
        }

        // ================= 旋转区域（用于限定搜索范围） =================
        
        private int _RotX = 0;
        [STNodeProperty("区域X", "旋转框中心X（点击节点上的✎绘制）")]
        public int RotX { get { return _RotX; } set { _RotX = value; } }
        
        private int _RotY = 0;
        [STNodeProperty("区域Y", "旋转框中心Y")]
        public int RotY { get { return _RotY; } set { _RotY = value; } }
        
        private int _RotW = 0;
        [STNodeProperty("区域宽", "旋转框宽度")]
        public int RotW { get { return _RotW; } set { _RotW = value; } }
        
        private int _RotH = 0;
        [STNodeProperty("区域高", "旋转框高度")]
        public int RotH { get { return _RotH; } set { _RotH = value; } }
        
        private float _RotAngle = 0;
        [STNodeProperty("区域角度", "旋转框角度(度)")]
        public float RotAngle { get { return _RotAngle; } set { _RotAngle = value; } }

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "6-二维码";

            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            outData = this.OutputOptions.Add("OUT", typeof(string), false);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);

            displayCheckBox = new CheckBox1();
            this.Controls.Add(displayCheckBox);

            // ✎ 按钮：在输入图上绘制带旋转的矩形作为搜索区域
            var rotCtrl = new STNodeControl();
            rotCtrl.Text = "✎";
            rotCtrl.Location = new System.Drawing.Point(0, 23);
            rotCtrl.Width = 15;
            rotCtrl.Height = 15;
            rotCtrl.Font = new System.Drawing.Font("Segoe UI Symbol", 6.0f);
            this.Controls.Add(rotCtrl);
            rotCtrl.MouseClick += new MouseEventHandler(ctrl_MouseClickRotateRect);

            InitReader();
        }

        /// <summary>
        /// ✎ 按钮点击事件：打开 ShapeView 绘制旋转矩形作为搜索区域
        /// </summary>
        void ctrl_MouseClickRotateRect(object sender, MouseEventArgs e)
        {
            if (inMatdata == null || inMatdata.Empty())
            {
                Shared.loglist.AddLog("请先连接并输入图片，再绘制区域");
                return;
            }
            
            // 如果还没设置过区域，给个默认值（图像中心 1/3 大小）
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
                // 使用已保存的区域参数
                ShapeView.ViewShared.rotaterectdata.X = _RotX;
                ShapeView.ViewShared.rotaterectdata.Y = _RotY;
                ShapeView.ViewShared.rotaterectdata.Width = _RotW;
                ShapeView.ViewShared.rotaterectdata.Height = _RotH;
                ShapeView.ViewShared.rotaterectdata.Angle = _RotAngle;
            }

            // 打开 ShapeView 窗口让用户绘制旋转矩形
            Image img = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(inMatdata);
            ShapeView.ViewShared.CreateShape(ShapeView.Shapes.RotateRect, img);

            // 如果用户在 ShapeView 中点了 Clear，rotateRect 会被设为 null
            // 此时应该清除检测区域，回到整图检测模式
            if (ShapeView.ViewShared.rotateRect == null)
            {
                _RotW = 0;
                _RotH = 0;
                Shared.nodeGrad?.Refresh();
                this.Invalidate();
                Shared.loglist.AddLog($"{Title}:搜索区域已清除，使用整图检测");
                return;
            }

            // 获取用户绘制的旋转矩形参数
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
                Shared.loglist.AddLog($"{Title}:搜索区域已设置 中心=({_RotX},{_RotY}) {_RotW}x{_RotH} 角度={_RotAngle:F1}");
            }
        }

        /// <summary>
        /// 初始化/重新初始化 ZXing 读取器
        /// </summary>
        private void InitReader()
        {
            var formats = new List<BarcodeFormat>();

            switch (_QRType)
            {
                case 0: // QR Code
                    formats.Add(BarcodeFormat.QR_CODE);
                    break;

                case 1: // DataMatrix
                    formats.Add(BarcodeFormat.DATA_MATRIX);
                    break;

                case 2: // Aztec
                    formats.Add(BarcodeFormat.AZTEC);
                    break;

                case 3: // PDF417
                    formats.Add(BarcodeFormat.PDF_417);
                    break;

                case 4: // 全部
                    formats.Add(BarcodeFormat.QR_CODE);
                    formats.Add(BarcodeFormat.DATA_MATRIX);
                    formats.Add(BarcodeFormat.AZTEC);
                    formats.Add(BarcodeFormat.PDF_417);
                    break;
            }

            // 根据检测模式设置 TryHarder
            bool tryHarder = (_DetectMode == 1); // 严格模式
            // 根据颜色模式设置 TryInverted
            bool tryInverted = (_ColorMode == 1); // 黑底白码

            // 使用 HybridBinarizer（默认）
            reader = new ZXing.Windows.Compatibility.BarcodeReader
            {
                AutoRotate = _TryRotate,
                TryInverted = tryInverted,
                Options = new DecodingOptions
                {
                    PossibleFormats = formats,
                    TryHarder = tryHarder,
                    TryInverted = tryInverted
                }
            };
        }

        /// <summary>
        /// 网格裁剪法：将大图分成多个重叠子区域逐一尝试解码
        /// 这是针对 DataMatrix 等小码在大图中检测不到的已知问题
        /// ZXing 的 DataMatrix 检测器从图像中心向外搜索，要求条码中心与图像中心大致重合
        /// </summary>
        private Result TryGridDecode(Bitmap bitmap, out int offsetX, out int offsetY)
        {
            offsetX = 0;
            offsetY = 0;

            int imgW = bitmap.Width;
            int imgH = bitmap.Height;

            int gridRows = GRID_ROWS;
            int gridCols = GRID_COLS;
            int cropWidth = imgW * 2 / 3;
            int cropHeight = imgH * 2 / 3;

            // 确保最小尺寸
            if (cropWidth < 100 || cropHeight < 100)
                return null;

            for (int row = 0; row < gridRows; row++)
            {
                for (int col = 0; col < gridCols; col++)
                {
                    // 计算裁剪区域，使用 1/4 步长实现重叠
                    int x = col * imgW / (gridCols + 1);
                    int y = row * imgH / (gridRows + 1);

                    // 确保不超出边界
                    x = Math.Min(x, imgW - cropWidth);
                    y = Math.Min(y, imgH - cropHeight);
                    x = Math.Max(0, x);
                    y = Math.Max(0, y);

                    var rect = new System.Drawing.Rectangle(x, y, cropWidth, cropHeight);
                    using (var cropped = bitmap.Clone(rect, bitmap.PixelFormat))
                    {
                    var result = reader.Decode(cropped);
                    if (result != null)
                    {
                        // 记录偏移量，用于把裁剪块坐标映射回整图
                        offsetX = x;
                        offsetY = y;
                        Shared.loglist.AddLog($"{Title}:网格裁剪法在第({row + 1},{col + 1})区域识别成功");
                        return result;
                    }
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// 按通道数把图转成灰度图。单通道时直接返回原图引用（调用方不能释放它）。
        /// </summary>
        private static Mat ToGrayMat(Mat img)
        {
            if (img == null || img.Empty()) return img;
            if (img.Channels() == 1) return img;
            var code = img.Channels() == 4 ? ColorConversionCodes.BGRA2GRAY : ColorConversionCodes.BGR2GRAY;
            Mat gray = new Mat();
            Cv2.CvtColor(img, gray, code);
            return gray;
        }

        /// <summary>
        /// 旋转区域的外接矩形是否与图片有交集。
        /// 重新加载/更换图片后旧区域常会偏到图外，此时应退回整图识别，
        /// 否则 WarpPerspective 取出来的几乎全是黑边，什么都识别不到。
        /// </summary>
        private bool IsRegionInsideImage(Mat img)
        {
            if (img == null) return false;

            double rad = _RotAngle * Math.PI / 180.0;
            double c = Math.Cos(rad), s = Math.Sin(rad);
            double hw = _RotW / 2.0, hh = _RotH / 2.0;
            double minX = double.MaxValue, minY = double.MaxValue;
            double maxX = double.MinValue, maxY = double.MinValue;
            double[] lx = { -hw, hw, hw, -hw };
            double[] ly = { -hh, -hh, hh, hh };
            for (int i = 0; i < 4; i++)
            {
                double x = _RotX + lx[i] * c - ly[i] * s;
                double y = _RotY + lx[i] * s + ly[i] * c;
                if (x < minX) minX = x;
                if (y < minY) minY = y;
                if (x > maxX) maxX = x;
                if (y > maxY) maxY = y;
            }
            // 外接矩形与图片矩形有交集才算有效
            return maxX > 0 && minX < img.Width && maxY > 0 && minY < img.Height;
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
                        DecodeCode();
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

        private void DecodeCode()
        {
            if (inMatdata == null || inMatdata.Empty())
                return;

            var dst = Shared.NewNodeCanvas(inMatdata);
            Mat roi = null;
            bool regionMode = _RotW > 0 && _RotH > 0;
            // 重新加载/更换图片后，旧区域可能偏到图外（图片尺寸变了或码不在原位）：
            // 外接矩形与图无交集时 WarpPerspective 出来的都是黑边，直接退回整图识别
            if (regionMode && !IsRegionInsideImage(inMatdata))
            {
                regionMode = false;
                Shared.loglist.AddLog($"{Title}:区域已超出当前图片，已切换为整图识别（可重新绘制区域）");
            }

            try
            {
                Mat workImg;
                
                // 区域模式：截取旋转框并放平
                if (regionMode)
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
                    
                    OpenCvSharp.Point2f[] dstP = new OpenCvSharp.Point2f[] {
                        new OpenCvSharp.Point2f(0, 0),
                        new OpenCvSharp.Point2f(_RotW, 0),
                        new OpenCvSharp.Point2f(_RotW, _RotH),
                        new OpenCvSharp.Point2f(0, _RotH) };
                    Mat M = Cv2.GetPerspectiveTransform(src, dstP);
                    roi = new Mat();
                    Cv2.WarpPerspective(inMatdata, roi, M, new OpenCvSharp.Size(_RotW, _RotH));
                    workImg = roi;
                }
                else
                {
                    workImg = inMatdata;
                }

                // 转灰度图用于 ZXing 解码。
                // 必须按通道数选转换码：3通道BGR → BGR2GRAY；4通道BGRA → BGRA2GRAY。
                // 否则重新加载一张带透明通道的PNG时 CvtColor 通道不匹配直接抛异常，表现为“识别不出来”。
                Mat matGray = new Mat();
                if (workImg.Channels() == 4)
                {
                    Cv2.CvtColor(workImg, matGray, ColorConversionCodes.BGRA2GRAY);
                }
                else if (workImg.Channels() == 3)
                {
                    Cv2.CvtColor(workImg, matGray, ColorConversionCodes.BGR2GRAY);
                }
                else
                {
                    matGray = workImg;
                }

                using (Bitmap bitmap = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(matGray))
                {
                    // 多级兜底解码，提高成功率
                    Result result = null;
                    double decodeScale = 1.0; // 记录解码时的缩放比例（用于坐标变换）
                    bool useOriginalImage = !regionMode; // 记录是否使用原图解码（用于坐标变换）

                    double maxDim = Math.Max(bitmap.Width, bitmap.Height);

                    // ① 大图（长边>1600）先缩到 1600 探测
                    if (result == null && maxDim > 1600)
                    {
                        double s = 1600.0 / maxDim;
                        using (var smallMat = new Mat())
                        {
                            Cv2.Resize(matGray, smallMat, new OpenCvSharp.Size(), s, s, InterpolationFlags.Cubic);
                            using (Bitmap smallBmp = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(smallMat))
                            {
                                result = reader.Decode(smallBmp);
                                if (result != null) decodeScale = 1.0 / s; // 缩放到1600，坐标要放大回来
                            }
                        }
                    }

                    // ② 原尺寸解码（图不大、或缩小探测失败）
                    if (result == null)
                    {
                        result = reader.Decode(bitmap);
                        if (result != null) decodeScale = 1.0; // 原尺寸，坐标不变
                    }

                    // ③ 小图（≤1600）原尺寸失败：整图放大 2x 再解一次
                    if (result == null && maxDim <= 1600)
                    {
                        using (var bigMat = new Mat())
                        {
                            Cv2.Resize(matGray, bigMat, new OpenCvSharp.Size(), 2.0, 2.0, InterpolationFlags.Cubic);
                            using (Bitmap bigBmp = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(bigMat))
                            {
                                result = reader.Decode(bigBmp);
                                if (result != null) decodeScale = 0.5; // 放大2x，坐标要缩小回来
                            }
                        }
                    }

                    // ④ 全图/放大都失败，且不是区域模式：网格裁剪法兜底
                    if (result == null && !regionMode)
                    {
                        result = TryGridDecode(bitmap, out _, out _);
                        if (result != null) decodeScale = 1.0; // 网格裁剪，坐标不变（裁剪块内坐标）
                    }

                    // ⑤ 区域内没识别到：换图后区域可能错位/失效，改用整图再兜底一次
                    if (result == null && regionMode)
                    {
                        Shared.loglist.AddLog($"{Title}:区域内未识别到码，尝试整图识别");
                        useOriginalImage = true; // 标记使用原图解码
                        using (Bitmap fullBitmap = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(ToGrayMat(inMatdata)))
                        {
                            result = reader.Decode(fullBitmap);
                            if (result != null) decodeScale = 1.0; // 整图兜底，坐标不变
                            if (result == null) result = TryGridDecode(fullBitmap, out _, out _);
                        }
                    }

                    // 绘制搜索框到结果图（受 DrawMark 控制，无论是否找到二维码都显示）
                    // 只在区域模式（有数值）时画铅笔头绘制的旋转矩形；没有数值时不绘制
                    if (_DrawMark && regionMode)
                    {
                        double rad = _RotAngle * Math.PI / 180.0;
                        double hw = _RotW / 2.0, hh = _RotH / 2.0;
                        double[] lx2 = { -hw, hw, hw, -hw };
                        double[] ly2 = { -hh, -hh, hh, hh };
                        OpenCvSharp.Point[] poly = new OpenCvSharp.Point[4];
                        for (int i = 0; i < 4; i++)
                        {
                            double rx = lx2[i] * Math.Cos(rad) - ly2[i] * Math.Sin(rad);
                            double ry = lx2[i] * Math.Sin(rad) + ly2[i] * Math.Cos(rad);
                            poly[i] = new OpenCvSharp.Point((int)(_RotX + rx), (int)(_RotY + ry));
                        }
                        for (int i = 0; i < 4; i++)
                            Cv2.Line(Shared.mResultMat, poly[i], poly[(i + 1) % 4], Shared.ColorToScalar(_BoxColor), _Thickness);
                    }

                    // 绘制搜索框到节点小窗（只要 displayCheckBox 勾选就画，不受 DrawMark 控制）
                    // 只在区域模式（有数值）时画；没有数值时不绘制
                    if (displayCheckBox.Checked && regionMode)
                    {
                        double rad = _RotAngle * Math.PI / 180.0;
                        double hw = _RotW / 2.0, hh = _RotH / 2.0;
                        double[] lx2 = { -hw, hw, hw, -hw };
                        double[] ly2 = { -hh, -hh, hh, hh };
                        OpenCvSharp.Point[] polyLocal = new OpenCvSharp.Point[4];
                        for (int i = 0; i < 4; i++)
                        {
                            double rx = lx2[i] * Math.Cos(rad) - ly2[i] * Math.Sin(rad);
                            double ry = lx2[i] * Math.Sin(rad) + ly2[i] * Math.Cos(rad);
                            polyLocal[i] = new OpenCvSharp.Point((int)(_RotX + rx), (int)(_RotY + ry));
                        }
                        for (int i = 0; i < 4; i++)
                            Cv2.Line(dst, polyLocal[i], polyLocal[(i + 1) % 4], Shared.ColorToScalar(_BoxColor), _Thickness);
                    }

                    if (result != null)
                    {
                        outData.TransferData(result.Text);
                        Shared.loglist.AddLog($"{Title}:识别成功 - {result.Text}");

                        // 绘制定位点
                        if (_DrawResult && result.ResultPoints != null && result.ResultPoints.Length > 0)
                        {
                            var green = new Scalar(0, 255, 0, 255);
                            var pointsInOriginal = new List<OpenCvSharp.Point>();
                            
                            // 区域模式下，预先计算逆透视变换矩阵
                            double[] inv = null;
                            if (regionMode && !useOriginalImage)
                            {
                                double rad = _RotAngle * Math.PI / 180.0;
                                double hw = _RotW / 2.0, hh = _RotH / 2.0;
                                double[] lx = { -hw, hw, hw, -hw };
                                double[] ly = { -hh, -hh, hh, hh };
                                var src = new OpenCvSharp.Point2f[4];
                                for (int i = 0; i < 4; i++)
                                {
                                    double rx = lx[i] * Math.Cos(rad) - ly[i] * Math.Sin(rad);
                                    double ry = lx[i] * Math.Sin(rad) + ly[i] * Math.Cos(rad);
                                    src[i] = new OpenCvSharp.Point2f((float)(_RotX + rx), (float)(_RotY + ry));
                                }
                                var dstP = new OpenCvSharp.Point2f[] {
                                    new OpenCvSharp.Point2f(0, 0),
                                    new OpenCvSharp.Point2f(_RotW, 0),
                                    new OpenCvSharp.Point2f(_RotW, _RotH),
                                    new OpenCvSharp.Point2f(0, _RotH) };
                                using var M = Cv2.GetPerspectiveTransform(src, dstP);
                                using var MInv = new Mat();
                                Cv2.Invert(M, MInv);
                                MInv.GetArray(out inv);
                            }
                            
                            // 变换坐标
                            foreach (var p in result.ResultPoints)
                            {
                                double x = p.X * decodeScale;
                                double y = p.Y * decodeScale;
                                
                                if (inv != null)
                                {
                                    // 区域模式：逆透视变换回原图坐标
                                    double w = inv[6] * x + inv[7] * y + inv[8];
                                    if (Math.Abs(w) < 1e-9) w = 1e-9;
                                    x = (inv[0] * x + inv[1] * y + inv[2]) / w;
                                    y = (inv[3] * x + inv[4] * y + inv[5]) / w;
                                }
                                pointsInOriginal.Add(new OpenCvSharp.Point((int)Math.Round(x), (int)Math.Round(y)));
                            }
                            
                            // 画到结果图和小窗
                            foreach (var pt in pointsInOriginal)
                            {
                                Cv2.Circle(Shared.mResultMat, pt, 5, green, -1);
                                if (displayCheckBox.Checked)
                                    Cv2.Circle(dst, pt, 5, green, -1);
                            }
                        }
                    }
                    else
                    {
                        Shared.loglist.AddLog($"{Title}:未识别到码");
                    }
                }
            }
            catch (Exception ex)
            {
                Shared.loglist.AddLog($"{Title}:识别失败 - {ex.Message}");
            }
            finally
            {
                if (roi != null) roi.Dispose();
            }

            // 结果图片：与查找/拟合类算子保持一致（owner=Title 与图像源底图累积）。
            // 二维码绿点已在本方法内直接画到 mResultMat（计算线程，μs 级）；
            // 搜索框已在本方法内直接画到 mResultMat（计算线程，μs 级，与是否识别到无关）。
            DisplayScheduler.SubmitResult(Shared.mResultMat, null, Title);

            // 小窗：不画点，只提交 dst
            DisplayScheduler.SubmitWindow(Title, dst, displayCheckBox.Checked);
            dst?.Dispose();
        }
    }
}
