using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShapeView;
using Vision_Discovery.NodesEdit;
using OpenCvSharp.Dnn;

namespace Vision_Discovery.Nodes_2d.FindFit
{
    [STNode("查找拟合/找点")]
    internal class FindFanshapedPoints : STNode
    {
        private STNodeOption inMat;
        private STNodeOption out_Points;
        private Mat inMatdata;
        private CheckBox2 displayCheckBox;


        [STNodeProperty("WhiteBlackPolar", "WhiteBlackPolar Style")]
        public WhiteBlackPolar FindCirclePolar { get; set; }

        [STNodeProperty("InSideOutSizePolar", "InSideOutSizePolar Style")]
        public InSideOutSizePolar FindCircleInSideOutSizePolar { get; set; }

        private int CaliperNum = 20;
        [STNodeProperty("CaliperNum", "Input Min Caliper Number")]
        public int _CaliperNum
        {
            get { return CaliperNum; }
            set
            {
                CaliperNum = value;
            }
        }

        private int GrayLevel = 150;
        [STNodeProperty("GrayLevel", "Input Min GrayLevel")]
        public int _GrayLevel
        {
            get { return GrayLevel; }
            set
            {
                GrayLevel = value;
            }
        }

        private float CenterX = 1000;
        [STNodeProperty("CenterX", "Input 圆心坐标 X")]
        public float _CenterX
        {
            get { return CenterX; }
            set
            {
                CenterX = value;
            }
        }

        private float CenterY =1000;
        [STNodeProperty("CenterY", "Input 圆心坐标 Y")]
        public float _CenterY
        {
            get { return CenterY; }
            set
            {
                CenterY = value;
            }
        }
        private float majorRadius = 800;
        [STNodeProperty("Radius", "大圆半径")]
        public float _majorRadius
        {
            get { return majorRadius; }
            set
            {
                majorRadius = value;
            }
        }

        private float minorRadius = 500;
        [STNodeProperty("radius", "小圆半径")]
        public float _minorRadius
        {
            get { return minorRadius; }
            set
            {
                minorRadius = value;
            }
        }

        private float StartAngle = 30;
        [STNodeProperty("Start Angle", "Input Start Angle")]
        public float _StartAngle
        {
            get { return StartAngle; }
            set
            {
                StartAngle = value;
            }
        }
        private float EndAngle = 150;
        [STNodeProperty("End Angle", "Input End Angle")]
        public float _EndAngle
        {
            get { return EndAngle; }
            set
            {
                EndAngle = value;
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
        [STNodeProperty("Draw Line", "Line Display")]
        public bool _DrawMark
        {
            get { return DrawMark; }
            set
            {
                DrawMark = value;
            }
        }
        private bool DrawMark1 = true;
        [STNodeProperty("Draw Point", "Point Display")]
        public bool _DrawMark1
        {
            get { return DrawMark1; }
            set
            {
                DrawMark1 = value;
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
            this.Title = "查找扇区点";

            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            out_Points = this.OutputOptions.Add("[2f]", typeof(List<OpenCvSharp.Point2f>), false);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox2();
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
            try
            {
                if (inMatdata == null)
                {
                    Shared.loglist.AddLog("请登录图片");
                    return;
                }


                ViewShared.ringdata.CenterX = CenterX;
                ViewShared.ringdata.CenterY = CenterY;
                ViewShared.ringdata.OuterRadius = majorRadius;
                ViewShared.ringdata.InnerRadius = minorRadius;
                ViewShared.ringdata.StartAngle = StartAngle;
                ViewShared.ringdata.EndAngle = EndAngle;
                Image img = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(inMatdata);
                ShapeView.ViewShared.CreateShape(ShapeView.Shapes.Ring, img);

                if (ShapeView.ViewShared.ring == null) return;
                var ring = ShapeView.ViewShared.ring.GetRing();

                CenterX = ring.CenterX; ;
                CenterY = ring.CenterY;
                majorRadius = ring.OuterRadius;
                minorRadius = ring.InnerRadius;
                StartAngle = ring.StartAngle;
                EndAngle = ring.EndAngle;

                Shared.nodeGrad.Refresh();
                this.Invalidate();

                Shared.loglist.AddLog($"{Title}:Center:({CenterX},{CenterY})");
            }
            catch (Exception ex)
            {
                Shared.loglist.AddLog($"{Title}:{ex.Message}");
                //throw;
            }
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
                        FindFitCircle();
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

        void FindFitCircle()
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

            var restPoints = new List<OpenCvSharp.Point2f>();
            float anglei = Math.Abs(EndAngle - StartAngle) / (float)CaliperNum;
            //int minRadiu = CircleRadius - CaliperLength / 2;
            //int maxRadiu = CircleRadius + CaliperLength / 2;
            for (int i = 0; i < CaliperNum; i++)
            {
                float currentAngle = i * anglei + StartAngle;
                var startPoint = GetCirclePoint(currentAngle, (int)minorRadius);
                var endPoint = GetCirclePoint(currentAngle, (int)majorRadius);
                if (FindCircleInSideOutSizePolar == InSideOutSizePolar.OutSideToInSide)
                {
                    (startPoint, endPoint) = (endPoint, startPoint);
                }
                if (DrawMark)
                {
                    Cv2.ArrowedLine(Shared.mResultMat, startPoint, endPoint, Shared.ColorToScalar(_Color1), 1, LineTypes.Link8, 0, 0.05);
                }
                if (displayCheckBox.Checked)
                {
                }
                LineIterator it = null;
                if (it != null)
                    it.Dispose();
                it = new LineIterator(grayImage, startPoint, endPoint, PixelConnectivity.Connectivity8);
                foreach (var pixel in it)
                {
                    OpenCvSharp.Point pt = pixel.Pos;

                    if (FindCirclePolar == WhiteBlackPolar.WhiteToBlack ?
                        grayImage.At<byte>(pt.Y, pt.X) < GrayLevel
                        : grayImage.At<byte>(pt.Y, pt.X) > GrayLevel)
                    {
                        restPoints.Add((OpenCvSharp.Point2f)pt);
                        if (DrawMark1)
                        {
                            Shared.mResultMat.DrawMarker(pt, Scalar.Blue, MarkerTypes.Cross, MarkerSize, Thickness);
                        }
                        if (displayCheckBox.Checked)
                        {
                        }
                        break;
                    }
                }

            }

            if (restPoints.Count > 0)
            {
                out_Points.TransferData(restPoints);
            }

           DisplayScheduler.SubmitWindow(Title, dst, displayCheckBox.Checked);
            DisplayScheduler.SubmitResult(Shared.mResultMat, null, Title);
            }
        }
        private OpenCvSharp.Point GetCirclePoint(float angle, int radius)
        {
            double angleInRadians = angle * Math.PI / 180;  // 将角度制转换为弧度制
            int x = (int)(CenterX + radius * Math.Cos(angleInRadians));
            int y = (int)(CenterY + radius * Math.Sin(angleInRadians));
            return new OpenCvSharp.Point(x, y);
        }



    }
}
