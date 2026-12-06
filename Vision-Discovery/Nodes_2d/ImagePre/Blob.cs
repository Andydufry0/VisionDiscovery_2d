using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.ImagePre
{
    [STNode("图像处理/特征提取")]
    internal class Blob : STNode
    {
        private STNodeOption inMat;
        private STNodeOption outMat;
        private STNodeOption out_Centers;
        private List<Point2f> retpoints;
        private CheckBox2 displayCheckBox;
        private Mat inMatdata;

        [STNodeProperty("ThresholdTypes", "Threshold Style")]
        public ThresholdTypes blotThreshType { get; set; }

        private int _MinThreshold = 150;
        [STNodeProperty("MinThreshold", "最小阈值")]
        public int MinThreshold
        {
            get { return _MinThreshold; }
            set
            {
                _MinThreshold = value;
            }
        }
        private int _MaxThreshold = 255;
        [STNodeProperty("MaxThreshold", "最大阈值")]
        public int MaxThreshold
        {
            get { return _MaxThreshold; }
            set
            {
                _MaxThreshold = value;
            }
        }

        private int _MinArea = 100;
        [STNodeProperty("MinArea", "最小面积")]
        public int MinArea
        {
            get { return _MinArea; }
            set
            {
                _MinArea = value;
            }
        }
        private int _MaxArea = 10000;
        [STNodeProperty("MaxArea", "最大面积")]
        public int MaxArea
        {
            get { return _MaxArea; }
            set
            {
                _MaxArea = value;
            }
        }
        private bool DrawMark = true;
        [STNodeProperty("Draw Mark", "Image Display")]
        public bool _DrawMark
        {
            get { return DrawMark; }
            set
            {
                DrawMark = value;
            }
        }
        private Color _BlobColor = Color.SpringGreen;//默认的DescriptorType不支持颜色的显示 需要扩展
        [STNodeProperty("BlobColor", "This is color", DescriptorType = typeof(DescriptorForColor))]
        public Color BlobColor
        {
            get { return _BlobColor; }
            set { _BlobColor = value; }

        }
        private int MarkerSize = 10;
        [STNodeProperty("MarkerSize", "Input MarkSize")]
        public int _MarkerSize
        {
            get { return MarkerSize; }
            set
            {
                MarkerSize = value;
            }
        }

        private int Thickness = 1;
        [STNodeProperty("MarkSize", "Input MarkSize")]
        public int _Thickness
        {
            get { return Thickness; }
            set
            {
                Thickness = value;
            }
        }
        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "Blob";
            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            outMat = this.OutputOptions.Add("Out", typeof(Mat), false);
            out_Centers = this.OutputOptions.Add("[C]", typeof(List<Point2f>), false);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox2();
            this.Controls.Add(displayCheckBox);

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
                            BlobDetect();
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

        void BlobDetect()
        {
            // 转换为灰度图像
            Mat gray = new Mat();
            if (inMatdata.Channels() > 1)
            {
                Cv2.CvtColor(inMatdata, gray, ColorConversionCodes.BGR2GRAY);
            }
            else {
                gray = inMatdata;
            }
            Mat binaryImage = new Mat();
            Cv2.Threshold(gray, binaryImage, _MinThreshold, _MaxThreshold, blotThreshType);

            Mat labels = new Mat();
            Mat statsMat = new Mat();
            Mat centroids= new Mat();
            //labels 是一个 Mat 类型的变量，它存储了图像中每个像素所属的连通组件的标签信息，其尺寸与输入的二值化图像 binaryImage ,是相同的背景像素通常被标记为 0。具体表现为：
            //statsMat每一行对应一个连通组件的统计数据:Area（组件面积）Rect（外接矩形）Centroid（质心坐标）
            //centroids（连通组件质心坐标矩阵）
            int numComponents = Cv2.ConnectedComponentsWithStats(binaryImage, labels, statsMat, centroids);
            Mat resultImage = Mat.Zeros(binaryImage.Size(), MatType.CV_8UC1);
            Mat componentMask = new Mat();
            if (out_Centers.ConnectionCount > 0 || displayCheckBox.Checked)
            {
                retpoints = new List<Point2f>();
            }
            for (int label = 1; label < numComponents; label++)
            {
                // 获取连通组件的面积
                int area = statsMat.At<int>(label, 4);
                if (area>_MinArea&& area < _MaxArea)
                {
                    Cv2.Compare(labels, label, componentMask, CmpType.EQ);
                    resultImage |= componentMask;
                    if (displayCheckBox.Checked) {
                        Shared.loglist.AddLog($"{Title}[area]:{area}");
                    }
                    if (out_Centers.ConnectionCount > 0 || displayCheckBox.Checked) 
                    {                    // 获取当前连通组件的质心坐标
                        float centroidX = (float)centroids.At<double>(label, 0);
                        float centroidY = (float)centroids.At<double>(label, 1);
                        retpoints.Add(new Point2f(centroidX, centroidY));
                        if (displayCheckBox.Checked)
                        {
                            Shared.loglist.AddLog($"{Title}[center]:{retpoints.Last()}");
                        }
                        if (DrawMark)
                        {
                            Shared.mResultMat.DrawMarker((OpenCvSharp.Point)retpoints.Last(), Shared.ColorToScalar(_BlobColor), MarkerTypes.Cross, MarkerSize, Thickness);
                        }
                    }

                    //// 此时 (x, y) 就是外接矩形左上角坐标，width和height表示其宽和高
                    //int x = statsMat.At<int>(label, 0);
                    //int y = statsMat.At<int>(label, 1);
                    //int width = statsMat.At<int>(label, 2);
                    //int height = statsMat.At<int>(label, 3);
                }
            }

            outMat.TransferData(resultImage);
            if (out_Centers.ConnectionCount > 0 && retpoints.Count > 0)
            {
                out_Centers.TransferData(retpoints);
            }
            Shared.loglist.AddLog($"{Title}:[result:{retpoints.Count}]Completed.");
            DisplayScheduler.SubmitWindow("二值化图片", binaryImage, displayCheckBox.Checked);

            // 主小图：先拿干净的彩色结果图片，再单独画本节点自己的质心点（不含上游节点绘制）
            Mat dst = null;
            if (displayCheckBox.Checked)
            {
                dst = Shared.NewNodeCanvas(inMatdata);
                if (dst != null && DrawMark)
                    foreach (var p in retpoints)
                        dst.DrawMarker((OpenCvSharp.Point)p, Shared.ColorToScalar(_BlobColor), MarkerTypes.Cross, MarkerSize, Thickness);
            }
            DisplayScheduler.SubmitWindow("Blob", dst, displayCheckBox.Checked);
            DisplayScheduler.SubmitResult(Shared.mResultMat, null, Title);
            try { dst?.Dispose(); } catch { }
        }

    }
}
