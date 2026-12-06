using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vision_Discovery.NodesEdit;
using static System.Windows.Forms.AxHost;
using ShapeView;

namespace Vision_Discovery.Nodes_2d.FindFit
{
    [STNode("查找拟合/找圆")]

    internal class FindHFCircle : STNode
    {
        private STNodeOption inMat;
        private STNodeOption outMat;
        private STNodeOption outCircle;
        private STNodeOption outrest;
        private Mat inMatdata;
        private CheckBox1 displayCheckBox;


        [STNodeProperty("HFModes", "HoughModes Style")]
        public HoughModes houghModes { get; set; } = HoughModes.Gradient;

        private double dp = 1.2;
        [STNodeProperty("dp", "Input Min Graylevel")]
        public double _dp
        {
            get { return dp; }
            set
            {
                dp = value;
            }
        }

        private double minDist = 100;
        [STNodeProperty("minDist", "Input Min Graylevel")]
        public double _minDist
        {
            get { return minDist; }
            set
            {
                minDist = value;
            }
        }

        private double param1 = 100;
        [STNodeProperty("Canny", "Input Min Graylevel")]
        public double _param1
        {
            get { return param1; }
            set
            {
                param1 = value;
            }
        }

        private double param2 = 20;
        [STNodeProperty("FitNum", "Input Min Graylevel")]
        public double _param2
        {
            get { return param2; }
            set
            {
                param2 = value;
            }
        }

        private int mRadius = 25;
        [STNodeProperty("Radius", "Input Min Graylevel")]
        public int _mRadius
        {
            get { return mRadius; }
            set
            {
                mRadius = value;
            }
        }

        private int offset = 10;
        [STNodeProperty("offset", "Input Min Graylevel")]
        public int _offset
        {
            get { return offset; }
            set
            {
                offset = value;
            }
        }

        private Color _Color1 = Color.SpringGreen;//默认的DescriptorType不支持颜色的显示 需要扩展
        [STNodeProperty("CircleColor", "This is color", DescriptorType = typeof(NodesEdit.DescriptorForColor))]
        public Color Color1
        {
            get { return _Color1; }
            set { _Color1 = value; }
        }

        private bool DrawMark = true;
        [STNodeProperty("Draw Circle", "Circle Display")]
        public bool _DrawMark
        {
            get { return DrawMark; }
            set
            {
                DrawMark = value;
            }
        }

        private int MarkerSize = 5;
        [STNodeProperty("MarkerSize", "Input MarkSize")]
        public int _MarkerSize
        {
            get { return MarkerSize; }
            set
            {
                MarkerSize = value;
            }
        }

        private int Thickness = 2;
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
            this.Title = "霍夫找圆";
            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            outMat = this.OutputOptions.Add("OUT", typeof(Mat), false);
            outCircle = this.OutputOptions.Add("Circle", typeof(OpenCvSharp.CircleSegment), false);
            outrest = this.OutputOptions.Add("End", typeof(bool), false);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1(50, 55, 120, 20);
            this.Controls.Add(displayCheckBox);

            var ctrl = new STNodeControl();
            ctrl.Text = "✎";
            ctrl.Location = new System.Drawing.Point(0, 23);
            ctrl.Width = 15;
            ctrl.Height = 15;
            ctrl.Font = new System.Drawing.Font("Segoe UI Symbol", 6.0f);
            this.Controls.Add(ctrl);
            ctrl.MouseClick += new MouseEventHandler(ctrl_MouseClickCircle);
        }
        void ctrl_MouseClickCircle(object sender, MouseEventArgs e)
        {
            if (inMatdata == null)
            {
                Shared.loglist.AddLog("请登录图片");
                return;
            }
            Image img = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(inMatdata);
            ShapeView.ViewShared.CreateShape(ShapeView.Shapes.Circle, img);

            if (ShapeView.ViewShared.circle == null) return;
            var circle = ShapeView.ViewShared.circle.GetCircle();
            mRadius = (int)circle.Radius;
            Shared.loglist.AddLog($"{Title}:Radius:{mRadius}");
            Shared.nodeGrad.Refresh();
            this.Invalidate();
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
                        HFCircle();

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
        void HFCircle()
        {
            using (var dst = Shared.NewNodeCanvas(inMatdata))
            {
            Mat GrayImg = new Mat();
            
            if (inMatdata.Channels() > 1)
            {
                Cv2.CvtColor(inMatdata, GrayImg, ColorConversionCodes.BGR2GRAY);
            }
            else
            {
                GrayImg = inMatdata;
            }
            int minRadius = mRadius - offset;
            int maxRadius = mRadius + offset;
            CircleSegment[] circles = Cv2.HoughCircles(GrayImg, houghModes, dp, minDist, param1, param2, minRadius, maxRadius);

            if (circles.Length > 0)
            {
                outMat.TransferData(inMatdata);
                outCircle.TransferData(circles[0]);
            }
            else {
                outrest.TransferData(false);
            }
            //this.BeginInvoke((Action)(() =>
            //{
                Shared.loglist.AddLog($"HFCircle Count: {circles.Length}");
            if (circles.Length > 0)
            {
                if (DrawMark)
                {
                    Shared.DrawCircles(Shared.mResultMat, circles, _Color1, 0, 0);
                    Cv2.DrawMarker(Shared.mResultMat, (OpenCvSharp.Point)circles[0].Center, Shared.ColorToScalar(_Color1), MarkerTypes.Cross, MarkerSize, Thickness);
                    // 把累积画布（含上游点）刷到"result"结果图片，使 Draw=true 时圆也出现在结果图片上。
                    // 显示改走调度器（owner=Title 与图像源底图累积，一次转图带全部累积内容）。
                    var mr = Shared.mResultMat;
                    if (mr != null && !mr.IsDisposed && !mr.Empty())
                    {
                        DisplayScheduler.SubmitResult(mr, null, Title);
                    }
                }
                if (displayCheckBox.Checked)
                {
                }
            }
            DisplayScheduler.SubmitWindow(Title, dst, displayCheckBox.Checked);
            }
           // }));

        }
    }
}
