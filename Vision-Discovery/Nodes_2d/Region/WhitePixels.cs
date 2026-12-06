using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using ShapeView;
using System;
using System.Drawing;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.Region
{
    [STNode("", "根据白色像素的个数判断产品有无\r\n" +
        "当有产品的时候，会把原图片传到下一个节点")]
    internal class WhitePixels : STNode
    {
        private STNodeOption inMat;
        private STNodeOption outdata;
        private Mat inMatdata;
        private CheckBox1 displayCheckBox;
        
        // 旋转矩形检测区域参数
        private int roiCx = 0;  // 中心点 X
        private int roiCy = 0;  // 中心点 Y
        private int roiWidth = 0;
        private int roiHeight = 0;
        private float roiAngle = 0; // 旋转角度
        private bool useROI = false;

        [STNodeProperty("Type", "Threshold Style")]
        public ThresholdTypes threshType { get; set; }

        private int min_Value = 150;
        [STNodeProperty("Min", "Input Min Graylevel")]
        public int MinValue
        {
            get { return min_Value; }
            set
            {
                min_Value = value;
            }
        }

        private int max_Value = 255;
        [STNodeProperty("Max", "Input Max Graylevel")]
        public int MaxValue
        {
            get { return max_Value; }
            set
            {
                max_Value = value;
            }
        }

        private double AreaPercent = 10.0;
        [STNodeProperty("面积百分比%", "白色像素占总面积的百分比阈值（0-100）")]
        public double _AreaPercent
        {
            get { return AreaPercent; }
            set
            {
                AreaPercent = value < 0 ? 0 : (value > 100 ? 100 : value);
            }
        }

        private double scale = 1.0;
        /// <summary>缩放比例：宽高同时按此比例缩小（Resize INTER_AREA 一次到位）。
        /// 1=原图；0.5=长宽各半；0.25=四分之一；0.1=十分之一。
        /// "产品有无"是粗判断，缩得越小统计越快；阈值语义自动换算回当前图尺度。</summary>
        [STNodeProperty("缩放比例", "1=原图 0.5=二分之一 0.25=四分之一 0.1=十分之一")]
        public double Scale
        {
            get { return scale; }
            set { scale = value < 0.01 ? 0.01 : (value > 1.0 ? 1.0 : value); }
        }

        private bool drawResult = true;
        /// <summary>是否把 ROI 选择框（旋转矩形）绘制到结果图片上，与模板匹配节点的"绘制结果"一致。
        /// True：检测时把框画到共享结果画布（结果图片 + 右下角 result 窗口）；
        /// False：不在结果图片上绘制（小窗显示、输出给下游的图都不受影响）。</summary>
        [STNodeProperty("绘制结果", "为 True 时把 ROI 选择框画到结果图片上")]
        public bool _DrawResult
        {
            get { return drawResult; }
            set { drawResult = value; if (inMatdata != null) GetWhitePixelCount(); }
        }


        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "2-产品有无";

            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            outdata = this.OutputOptions.Add("OUT", typeof(string), false);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1();
            this.Controls.Add(displayCheckBox);
            
            // 添加铅笔图标按钮用于区域选择
            var ctrl = new STNodeControl();
            ctrl.Text = "✎";
            ctrl.Location = new System.Drawing.Point(0, 23);
            ctrl.Width = 15;
            ctrl.Height = 15;
            ctrl.Font = new System.Drawing.Font("Segoe UI Symbol", 6.0f);
            this.Controls.Add(ctrl);
            ctrl.MouseClick += new MouseEventHandler(ctrl_MouseClickRegion);
        }
        
        // 铅笔图标点击事件：打开 ShapeView 的旋转矩形区域选择
        void ctrl_MouseClickRegion(object sender, MouseEventArgs e)
        {
            if (inMatdata == null)
            {
                Shared.loglist.AddLog("请先输入图片");
                return;
            }

            // 把当前 ROI 参数同步给 ShapeView
            Image img = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(inMatdata);
            ShapeView.ViewShared.rotaterectdata.X = roiCx;
            ShapeView.ViewShared.rotaterectdata.Y = roiCy;
            ShapeView.ViewShared.rotaterectdata.Width = roiWidth;
            ShapeView.ViewShared.rotaterectdata.Height = roiHeight;
            ShapeView.ViewShared.rotaterectdata.Angle = roiAngle;

            ShapeView.ViewShared.CreateShape(ShapeView.Shapes.RotateRect, img);
            if (ShapeView.ViewShared.rotateRect == null) return;
            var rotaterect = ShapeView.ViewShared.rotateRect.GetShape();
            roiCx = (int)rotaterect.X;
            roiCy = (int)rotaterect.Y;
            roiWidth = (int)rotaterect.Width;
            roiHeight = (int)rotaterect.Height;
            roiAngle = rotaterect.Angle;
            useROI = true;

            // 重新执行检测
            if (inMatdata != null)
            {
                GetWhitePixelCount();
            }
            img.Dispose();
        }
        void op_DataTransfer(object sender, STNodeOptionEventArgs e)
        {
            //判断连线是否是连接状态(建立连线 断开连线 都会触发该事件)
            if (e.Status == ConnectionStatus.Connected)
            {
                if (sender == inMat)
                {
                    if (e.TargetOption.Data != null)
                    {
                        inMatdata = (Mat)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        try
                        {
                            GetWhitePixelCount();
                        }
                        catch (Exception ex)
                        {
                            Shared.loglist.AddLog(ex.Message);
                            throw;
                        }
                        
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

        void GetWhitePixelCount()
        {
            // 本方法创建的中间图统一登记，末尾释放；inMatdata（输入）绝不碰
            var owned = new List<Mat>();
            try
            {
                Mat processImage = inMatdata;
                Mat roiCrop = null;   // ① 抠出来的 ROI 小图（缩放前的原尺度），小窗直接显示它

                // ① ROI：无角度直接视图裁剪；有角度透视拉正
                if (useROI && roiWidth > 0 && roiHeight > 0)
                {
                    if (Math.Abs(roiAngle) < 1.0)
                    {
                        // 无角度：ROI 就是轴对齐矩形，直接视图裁剪（零变换开销）。
                        // WarpPerspective 处理轴对齐矩形等于白跑一次插值，几毫秒到几十毫秒。
                        int x = Math.Max(0, Math.Min(roiCx - roiWidth / 2, inMatdata.Width - 1));
                        int y = Math.Max(0, Math.Min(roiCy - roiHeight / 2, inMatdata.Height - 1));
                        int w = Math.Min(roiWidth, inMatdata.Width - x);
                        int h = Math.Min(roiHeight, inMatdata.Height - y);
                        if (w > 0 && h > 0)
                        {
                            var roi = new Mat(inMatdata, new OpenCvSharp.Rect(x, y, w, h));
                            owned.Add(roi);
                            processImage = roi;
                            roiCrop = roi;
                        }
                    }
                    else
                    {
                        // 有角度：透视变换把旋转框拉正（与二维码/OCR 节点统一方案）。
                        // 只处理目标区域 w×h，比"外接矩形+仿射"少算 1~2 倍像素。
                        double rad = roiAngle * Math.PI / 180.0;
                        double hw = roiWidth / 2.0, hh = roiHeight / 2.0;
                        double[] lx = { -hw, hw, hw, -hw };
                        double[] ly = { -hh, -hh, hh, hh };
                        OpenCvSharp.Point2f[] src = new OpenCvSharp.Point2f[4];
                        for (int i = 0; i < 4; i++)
                        {
                            double rx = lx[i] * Math.Cos(rad) - ly[i] * Math.Sin(rad);
                            double ry = lx[i] * Math.Sin(rad) + ly[i] * Math.Cos(rad);
                            src[i] = new OpenCvSharp.Point2f((float)(roiCx + rx), (float)(roiCy + ry));
                        }

                        OpenCvSharp.Point2f[] dstP = new OpenCvSharp.Point2f[] {
                            new OpenCvSharp.Point2f(0, 0),
                            new OpenCvSharp.Point2f(roiWidth, 0),
                            new OpenCvSharp.Point2f(roiWidth, roiHeight),
                            new OpenCvSharp.Point2f(0, roiHeight) };
                        Mat M = Cv2.GetPerspectiveTransform(src, dstP);
                        var roi = new Mat();
                        Cv2.WarpPerspective(inMatdata, roi, M, new OpenCvSharp.Size(roiWidth, roiHeight));
                        M.Dispose();
                        owned.Add(roi);
                        processImage = roi;
                        roiCrop = roi;
                    }
                }

                // ② 缩放（默认 1=原图，零成本跳过）：宽高按比例一次缩到位（INTER_AREA）。
                //    降采样本身也是 1 遍扫描，但后续掩码/统计处理量按面积比下降；
                //    "产品有无"是粗判断，缩得越小越快。统计按面积比换算回原尺度，阈值语义不变。
                double dsScale = 1.0;
                if (scale < 0.999)
                {
                    int dsW = Math.Max(1, (int)(processImage.Width * scale));
                    int dsH = Math.Max(1, (int)(processImage.Height * scale));
                    var ds = new Mat();
                    Cv2.Resize(processImage, ds, new OpenCvSharp.Size(dsW, dsH), 0, 0, InterpolationFlags.Area);
                    owned.Add(ds);
                    dsScale = (double)(processImage.Width * processImage.Height) / (ds.Width * ds.Height);
                    processImage = ds;
                }

                // ③ 生成二值掩码：
                //    BINARY/BINARY_INV 用 InRange 直接在彩图上按三通道阈值过滤——
                //    跳过 CvtColor 灰度化整遍扫描（读3写1），少一遍全图遍历；
                //    且"三通道都亮"才是真正的白色产品语义（纯黄/纯青不会被误判为白）。
                Mat mask = new Mat();
                owned.Add(mask);
                bool inv = threshType == ThresholdTypes.BinaryInv;
                if (threshType == ThresholdTypes.Binary || inv)
                {
                    double lo = inv ? 0 : min_Value;
                    double hi = inv ? min_Value - 1 : max_Value;
                    // InRange 的 Scalar 元素个数必须与通道数匹配
                    Scalar lower, upper;
                    switch (processImage.Channels())
                    {
                        case 1: lower = new Scalar(lo); upper = new Scalar(hi); break;
                        case 2: lower = new Scalar(lo, lo); upper = new Scalar(hi, hi); break;
                        case 3: lower = new Scalar(lo, lo, lo); upper = new Scalar(hi, hi, hi); break;
                        default: lower = new Scalar(lo, lo, lo, lo); upper = new Scalar(hi, hi, hi, hi); break;
                    }
                    Cv2.InRange(processImage, lower, upper, mask);
                }
                else
                {
                    // 其他阈值类型（TOZERO/TRUNC 等）保留灰度化老路径
                    Mat grayImage;
                    if (processImage.Channels() > 1)
                    {
                        grayImage = new Mat();
                        owned.Add(grayImage);
                        Cv2.CvtColor(processImage, grayImage, ColorConversionCodes.BGR2GRAY);
                    }
                    else
                    {
                        grayImage = processImage; // 非本方法创建，不登记
                    }
                    Cv2.Threshold(grayImage, mask, min_Value, max_Value, threshType);
                }

                // ④ 统计（换算回原图尺度）
                int rawCount = Cv2.CountNonZero(mask);
                int whitePixelCount = (int)Math.Round(rawCount * dsScale);
                
                // 计算白色像素占总面积的百分比
                int totalPixels = inMatdata.Width * inMatdata.Height;
                double actualPercent = (double)whitePixelCount / totalPixels * 100.0;

                if (actualPercent > AreaPercent)
                {
                    outdata.TransferData("1");
                    Shared.loglist.AddLog("有产品");
                }
                else
                {
                    outdata.TransferData("0");
                    Shared.loglist.AddLog("无产品");
                }

                string roiInfo = useROI ? $" [ROI: {roiCx},{roiCy} {roiWidth}x{roiHeight} Angle:{roiAngle:F1}°]" : "";
                string dsInfo = scale < 0.999 ? $" [缩放{scale:F2}]" : "";
                Shared.loglist.AddLog($"{Title}：白色像素占比：{actualPercent:F2}%  ({whitePixelCount}像素){roiInfo}{dsInfo}");

                // ⑤ 结果图片：勾选"绘制结果"时，把 ROI 选择框画到【结果图片】上，
                //    并显示到右下角 "result" 结果窗口——框只出现在结果图片里。
                //    · 不调 ShowMainResult：它会把带框的画布推到右上角主图框（原图显示区），
                //      这就是之前"框窜到原图上"的原因；
                //    · 不在共享画布 mResultMat 上直接画：本地图片反复点 Test 时画布复用不清重，
                //      框会滞留在画布上。改为把框作为叠加层登记给显示调度器，由绘制线在
                //      结果图快照上画——共享画布始终干净，结果图片永远是"当次的结果"。
                if (drawResult && TryGetRoiCorners(out OpenCvSharp.Point[] roiCorners))
                {
                    var resultCanvas = Shared.mResultMat;
                    if (resultCanvas != null && !resultCanvas.IsDisposed && !resultCanvas.Empty())
                    {
                        var pts = roiCorners.Select(p => new System.Drawing.Point(p.X, p.Y)).ToArray();
                        // owner=Title：与图像源底图提交（owner="__src__"）不同源，
                        // 两条提交在 result 目标上累积——转一次图，底图上画本节点的框
                        DisplayScheduler.SubmitResult(resultCanvas, g =>
                        {
                            using (var pen = new System.Drawing.Pen(System.Drawing.Color.Lime, 2))
                            {
                                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                                g.DrawPolygon(pen, pts);
                            }
                        }, Title);
                    }
                }

                // ⑥ 小窗显示：直接显示 ① 抠出来的 ROI 小图（没有 ROI 就显示输入图），
                //    不做任何绘制——不贴掩码、不画框、不拉伸。抠图在 ① 已经算好，零额外开销。
                //    只登记给显示调度器：roiCrop 归 owned 名单管理（finally 统一释放），
                //    提交时已在调度器内部 Clone 快照，不存在野指针；ToBitmap 在显示线完成。
                DisplayScheduler.SubmitWindow(Title, roiCrop ?? inMatdata, displayCheckBox.Checked);
            }
            catch (Exception)
            {
                MessageBox.Show("Error");
                throw;
            }
            finally
            {
                foreach (var m in owned) m.Dispose();
            }
        }

        /// <summary>
        /// 计算 ROI 旋转矩形在【原图坐标系】下的四个角点（屏幕顺时针角）。
        /// 小窗叠加、结果图片画框、纠偏都从这里取点，保证同一套坐标。
        /// </summary>
        private bool TryGetRoiCorners(out OpenCvSharp.Point[] corners)
        {
            corners = null;
            if (!useROI || roiWidth <= 0 || roiHeight <= 0) return false;

            float cx = roiCx;
            float cy = roiCy;
            float hw = roiWidth / 2f;
            float hh = roiHeight / 2f;

            Point2f[] pts = new Point2f[4];
            pts[0] = new Point2f(cx - hw, cy - hh);
            pts[1] = new Point2f(cx + hw, cy - hh);
            pts[2] = new Point2f(cx + hw, cy + hh);
            pts[3] = new Point2f(cx - hw, cy + hh);

            // 应用旋转变换（与建框时 ShapeView 的角度方向一致）
            if (Math.Abs(roiAngle) > 0.01)
            {
                double angleRad = roiAngle * Math.PI / 180.0;
                double cosA = Math.Cos(angleRad);
                double sinA = Math.Sin(angleRad);

                for (int i = 0; i < pts.Length; i++)
                {
                    float dx = pts[i].X - cx;
                    float dy = pts[i].Y - cy;
                    pts[i].X = (float)(cx + dx * cosA - dy * sinA);
                    pts[i].Y = (float)(cy + dx * sinA + dy * cosA);
                }
            }

            corners = pts.Select(p => new OpenCvSharp.Point((int)p.X, (int)p.Y)).ToArray();
            return true;
        }


    }
}
