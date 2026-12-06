using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vision_Discovery.NodesEdit;
using System.Drawing;
using Vision_Discovery;

namespace VisionGuard.Note.FindContour
{
    [STNode("查找拟合/轮廓",
        "ContourApproximationModes:\r\n" +
        "ApproxNone：不进行近似，保留所有链码点。\r\n" +
        "ApproxSimple：压缩水平、垂直和对角线段，只留端点。\r\n" +
        "ApproxTC89L1：Teh-Chin 算法变体，减少轮廓点数量，降低数据量和处理复杂度，保留主要特征。\r\n" +
        "ApproxTC89KCOS：Teh-Chin 另一种算法变体，减少轮廓点，提高处理效率和节省资源，保留重要特征。\r\n" +
        "RetrievalModes:\r\n" +
        "External：只提取最外层轮廓，不建立层次关系，将轮廓的相关层次信息设为特定值表示无其他关联轮廓。\r\n" +
        "List：提取所有轮廓，不建立任何层次关系，所有轮廓平等对待。\r\n" +
        "CComp：提取所有轮廓并建立两层层次结构，顶层为组件外部边界，第二层为洞的边界，若洞内有其他轮廓仍放在顶层。\r\n" +
        "Tree：提取所有轮廓并重建完整的嵌套轮廓层次结构。\r\n" +
        "FloodFill：用途可能与特定的泛洪填充相关操作有关。")]
    internal class FindContours : STNode
    {
        private STNodeOption inMat;
        private STNodeOption outContours;
        private STNodeOption outRotRect;
        private Mat inMatdata;
        private CheckBox1 displayCheckBox;
       
        private int mSize;
        [STNodeProperty("Size", "Input Region Size")]
        public int ContourSize
        {
            get { return mSize; }
            set
            {
                mSize = value;
            }
        }
        private int offSize = 200;
        [STNodeProperty("Size offset", "Input offset Size")]
        public int OffSize
        {
            get { return offSize; }
            set
            {
                offSize = value;
            }
        }

        private float ratio = 1.5f;
        [STNodeProperty("Ratio", "Input Ratio")]
        public float Ratio
        {
            get { return ratio; }
            set
            {
                ratio = value;
            }
        }

        private float offRatio = 0.2f;
        [STNodeProperty("Ratio offset", "Input Max Size")]
        public float OffRatio
        {
            get { return offRatio; }
            set
            {
                offRatio = value;
            }
        }
        [STNodeProperty("RetrievalModes", "Threshold Style")]
        public RetrievalModes mRetrievalModes { get; set; }

        [STNodeProperty("ApproxModes", "Approx Style")]
        public ContourApproximationModes mApproxModes { get; set; }

        private bool DrawMark = true;
        [STNodeProperty("Draw Contours", "Image Display")]
        public bool _DrawMark
        {
            get { return DrawMark; }
            set
            {
                DrawMark = value;
            }
        }

        private Color _Color1 = Color.SpringGreen;//默认的DescriptorType不支持颜色的显示 需要扩展
        [STNodeProperty("Contour Color", "This is color", DescriptorType = typeof(DescriptorForColor))]
        public Color Color1
        {
            get { return _Color1; }
            set { _Color1 = value; }
        }


        private int thinkness = 3;
        [STNodeProperty("Thinkness", "划线宽度")]
        public int _thinkness
        {
            get { return thinkness; }
            set
            {
                thinkness = value;
            }
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "查找轮廓";
            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            outContours = this.OutputOptions.Add("[cnt]", typeof(List<List<OpenCvSharp.Point>>), false);
            outRotRect = this.OutputOptions.Add("[RotR]", typeof(List<OpenCvSharp.RotatedRect>), false);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            mApproxModes = ContourApproximationModes.ApproxNone;
            mRetrievalModes = RetrievalModes.CComp;

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1(50, 38, 120, 20);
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
                        mResionSize();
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

        void mResionSize()
        {
            using (var dst = Shared.NewNodeCanvas(inMatdata))
            {
            Mat grayImage = new Mat();
            if (inMatdata.Channels() > 1)
            {
                Cv2.CvtColor(inMatdata, grayImage, ColorConversionCodes.BGR2GRAY);
            }
            else
            {
                grayImage = inMatdata;
            }

            var retContours = new List<List<OpenCvSharp.Point>>();
            var retRotrect = new List<OpenCvSharp.RotatedRect>();
            OpenCvSharp.Point[][] contours = null;
            HierarchyIndex[] hierarchy = null;
            Cv2.FindContours(grayImage, out contours, out hierarchy, mRetrievalModes, mApproxModes);

            int minSize = mSize - offSize;
            int maxSize = mSize + offSize;
            float minRatio = ratio - offRatio;
            float maxRatio = ratio + offRatio;
            // 处理轮廓
            for (int i = 0; i < contours.Length; i++) 
            {
                if (contours[i].Length > minSize && contours[i].Length < maxSize)
                {
                    RotatedRect _rect = Cv2.MinAreaRect(contours[i]);
                    float contourRatio = _rect.Size.Width / _rect.Size.Height;
                    if (contourRatio < 1)
                    {
                        contourRatio = 1 / contourRatio;
                    }
                    if (contourRatio > minRatio && contourRatio < maxRatio)
                    {
                        if (DrawMark)
                        {
                            Scalar myColor = Shared.ColorToScalar(_Color1);
                            Cv2.DrawContours(Shared.mResultMat, contours, i, myColor, thinkness, LineTypes.Link8, null, int.MaxValue);
                        }
                        if (displayCheckBox.Checked)
                        {
                            Scalar myColor = Shared.ColorToScalar(_Color1);
                            Cv2.DrawContours(dst, contours, i, myColor, thinkness, LineTypes.Link8, null, int.MaxValue);
                            string text = contours[i].Length.ToString() + "/" + contourRatio.ToString("F2");
                            Cv2.PutText(dst, text, (OpenCvSharp.Point)_rect.Center - new OpenCvSharp.Point(_rect.Size.Width / 3, 0), HersheyFonts.HersheySimplex, 1, myColor, 3);
                            Point2f[] points = _rect.Points();
                            for (int j = 0; j < 4; j++)
                            {
                                Cv2.Line(dst, (OpenCvSharp.Point)points[j], (OpenCvSharp.Point)points[(j + 1) % 4], myColor, thinkness);
                            }
                        }

                        retContours.Add(contours[i].ToList());
                        retRotrect.Add(_rect);
                    }
                }
            }

            if (contours.Length > 0)
            {
                outContours.TransferData(retContours);
                outRotRect.TransferData(retRotrect);
                Shared.loglist.AddLog($"{Title}[result]:{retContours.Count}");
                DisplayScheduler.SubmitWindow(Title, dst, displayCheckBox.Checked);
                DisplayScheduler.SubmitResult(Shared.mResultMat, null, Title);
            }
            }
        }
    }
}
