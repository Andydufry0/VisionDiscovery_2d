using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using OpenCvSharp.XImgProc;
using ShapeView;
using Vision_Discovery.Edge_Match;
using EdgeMatchTool.Core;

namespace Vision_Discovery.FindFit
{
    /// <summary>
    /// 轨迹检测中线编辑器：载入图片 → 计算中线 → 缓存中线点集供节点运行时使用。
    /// </summary>
    public partial class TrajectoryEditorForm : Form
    {
        private Bitmap _srcBmp;
        private Mat _srcMat;           // 编辑器中载入的源图（当前图片 / 打开图片）
        private List<OpenCvSharp.Point> _middleLinePoints;  // 计算出的中线点集

        /// <summary>由轨迹检测节点注入：返回节点当前接收到的图像（Mat）。没有则为 null。</summary>
        public Func<Mat> GetCurrentImage { get; set; }

        /// <summary>由轨迹检测节点注入：中线计算完成后的回调（用于同步到节点进行保存）。</summary>
        public Action<List<OpenCvSharp.Point>> OnMiddleLineCalculated { get; set; }

        /// <summary>中线参数（由节点打开本窗体时从属性面板同步）。</summary>
        public bool ShapeClosed { get; set; } = true;
        public OpenCvSharp.XImgProc.ThinningTypes ThinningType { get; set; } = OpenCvSharp.XImgProc.ThinningTypes.ZHANGSUEN;
        public OpenCvSharp.ThresholdTypes ThresholdType { get; set; } = OpenCvSharp.ThresholdTypes.Binary;
        public int GrayLevel { get; set; } = 150;
        public int FrontCutSize { get; set; } = 0;
        public int BackCutSize { get; set; } = 0;

        /// <summary>获取缓存的中线点集（节点运行时取用）。</summary>
        public List<OpenCvSharp.Point> MiddleLinePoints => _middleLinePoints;

        public TrajectoryEditorForm()
        {
            InitializeComponent();
            ViewShared.log = this.logUserControl1;
            ViewShared.picBox = this.picBox;
            StyleLogBox();
            SetStatus("就绪：点「当前图片」或「打开图片」载入图像，再点「计算中线」生成中线。");
        }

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

                // 保存 Mat 副本供计算中线使用
                _srcMat?.Dispose();
                _srcMat = mat.Clone();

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
                        _srcMat?.Dispose();
                        _srcMat = Cv2.ImRead(dlg.FileName, ImreadModes.Color);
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
            picBox.Image = _srcBmp;
            SetStatus($"{caption}（{_srcBmp.Width}×{_srcBmp.Height}）—— 点「计算中线」生成中线");
        }

        // ======================= 计算中线 =======================

        private void btnCalcMiddleLine_Click(object sender, EventArgs e)
        {
            if (_srcMat == null || _srcMat.Empty())
            {
                SetStatus("请先载入图片（当前图片 / 打开图片）", false);
                return;
            }

            try
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                _middleLinePoints = CalcMiddleLine(_srcMat);
                sw.Stop();

                if (_middleLinePoints == null || _middleLinePoints.Count == 0)
                {
                    SetStatus("未提取到中线，请检查灰度阈值和图形封闭设置", false);
                    return;
                }

                // 在图片上绘制中线预览
                DrawMiddleLinePreview();

                // 通知节点中线已计算（用于同步到节点进行保存）
                OnMiddleLineCalculated?.Invoke(_middleLinePoints);

                SetStatus($"✓ 中线计算完成：{_middleLinePoints.Count} 个点，耗时 {sw.ElapsedMilliseconds} ms —— 中线已缓存，运行时直接使用");
            }
            catch (Exception ex)
            {
                SetStatus($"✗ 中线计算失败：{ex.Message}", false);
            }
        }

        /// <summary>
        /// 核心中线计算逻辑（从 GetMiddleLine 提取）。
        /// </summary>
        private List<OpenCvSharp.Point> CalcMiddleLine(Mat srcMat)
        {
            using (var grayImage = new Mat())
            {
                if (srcMat.Channels() > 1)
                {
                    Cv2.CvtColor(srcMat, grayImage, ColorConversionCodes.BGR2GRAY);
                }
                else
                {
                    srcMat.CopyTo(grayImage);
                }

                using (var binaryImg = new Mat())
                {
                    Cv2.Threshold(grayImage, binaryImg, GrayLevel, 255, (ThresholdTypes)ThresholdType);

                    using (var skeleton = new Mat())
                    {
                        CvXImgProc.Thinning(binaryImg, skeleton, (OpenCvSharp.XImgProc.ThinningTypes)ThinningType);

                        if (ShapeClosed)
                        {
                            return GetContourMiddleLine(skeleton);
                        }
                        else
                        {
                            return GetLineMiddleLine(skeleton);
                        }
                    }
                }
            }
        }

        private List<OpenCvSharp.Point> GetLineMiddleLine(Mat skeletonLine)
        {
            Mat result = new Mat();
            Cv2.FindNonZero(skeletonLine, result);

            var pts = Enumerable.Range(0, result.Rows)
                .Select(row => result.At<OpenCvSharp.Point>(row))
                .ToList();
            result.Dispose();

            if (pts.Count == 0) return null;

            var rotrect = Cv2.MinAreaRect(pts);
            double width = rotrect.Size.Width;
            double height = rotrect.Size.Height;
            var sortedList = pts.OrderBy(point => width > height ? point.X : point.Y).ToList();

            if (sortedList.Count >= FrontCutSize)
            {
                sortedList = sortedList.GetRange(FrontCutSize, sortedList.Count - FrontCutSize);
            }
            if (sortedList.Count >= BackCutSize)
            {
                sortedList = sortedList.GetRange(0, sortedList.Count - BackCutSize);
            }

            return sortedList;
        }

        private List<OpenCvSharp.Point> GetContourMiddleLine(Mat skeletonContour)
        {
            OpenCvSharp.Point[][] contours = null;
            HierarchyIndex[] hierarchy = null;
            Cv2.FindContours(skeletonContour, out contours, out hierarchy, RetrievalModes.CComp, ContourApproximationModes.ApproxNone);

            if (contours.Length > 0)
            {
                return new List<OpenCvSharp.Point>(contours[0]);
            }
            return null;
        }

        private void DrawMiddleLinePreview()
        {
            if (_middleLinePoints == null || _middleLinePoints.Count == 0) return;

            // 把图像坐标转换为屏幕坐标（考虑缩放和偏移）
            float zoomFactor = picBox.zoomFactor;
            float zoomedWidth = _srcBmp.Width * zoomFactor;
            float zoomedHeight = _srcBmp.Height * zoomFactor;
            float offsetX = (picBox.ClientSize.Width - zoomedWidth) / 2 + picBox.imagePosition.X;
            float offsetY = (picBox.ClientSize.Height - zoomedHeight) / 2 + picBox.imagePosition.Y;

            var pts = _middleLinePoints.Select(p => new System.Drawing.PointF(
                p.X * zoomFactor + offsetX,
                p.Y * zoomFactor + offsetY
            )).ToArray();
            picBox.pointFsData = pts;
            picBox.Invalidate();
        }

        private void SetStatus(string msg, bool? success = null)
        {
            if (lblStatus == null) return;
            lblStatus.Text = msg;
            lblStatus.ForeColor = success switch
            {
                true => Color.FromArgb(90, 225, 130),
                false => Color.FromArgb(255, 110, 110),
                _ => Color.FromArgb(214, 219, 224),
            };
            ViewShared.log?.AddLog(msg);
        }
    }
}
