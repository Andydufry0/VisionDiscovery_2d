using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vision_Discovery.NodesEdit;
using System.Net;
using System.Reflection;
using ShapeView;

namespace Vision_Discovery.Nodes_2d.FindFit
{
    [STNode("查找拟合/找圆")]
    internal class FindCircle : STNode
    {
        private Mat inMatdata;
        private STNodeOption inMat;
        private STNodeOption outCircle;
        private CheckBox2 displayCheckBox;

        [STNodeProperty("FindPoint Type", "FindPoint Style")]
        public FindPointType findCirclePointType { get; set; }

        [STNodeProperty("FitCircleType", "FitCircleType Style")]
        public FitCircleType fitCircleType { get; set; }
        [STNodeProperty("WhiteBlackPolar", "WhiteBlackPolar Style")]
        public WhiteBlackPolar FindCirclePolar { get; set; }

        [STNodeProperty("InSideOutSizePolar", "InSideOutSizePolar Style")]
        public InSideOutSizePolar FindCircleInSideOutSizePolar { get; set; }

        private int CaliperNum;
        [STNodeProperty("CaliperNum", "Input Min Caliper Number")]
        public int _CaliperNum
        {
            get { return CaliperNum; }
            set
            {
                CaliperNum = value;
            }
        }

        private int CaliperLength;
        [STNodeProperty("Caliper Length", "Input Min Caliper Length")]
        public int _CaliperLength
        {
            get { return CaliperLength; }
            set
            {
                CaliperLength = value;
            }
        }

        private int GrayLevel;
        [STNodeProperty("GrayLevel", "Input Min GrayLevel")]
        public int _GrayLevel
        {
            get { return GrayLevel; }
            set
            {
                GrayLevel = value;
            }
        }

        private float CenterX = 1230;
        [STNodeProperty("CenterX", "Input 圆心坐标 X")]
        public float _CenterX
        {
            get { return CenterX; }
            set
            {
                CenterX = value;
            }
        }

        private float CenterY = 664;
        [STNodeProperty("CenterY", "Input 圆心坐标 Y")]
        public float _CenterY
        {
            get { return CenterY; }
            set
            {
                CenterY = value;
            }
        }

        private int CircleRadius = 714;
        [STNodeProperty("Radius", "Input Min Graylevel")]
        public int _CircleRadius
        {
            get { return CircleRadius; }
            set
            {
                CircleRadius = value;
            }
        }

        private Color _Color1 = Color.SpringGreen;//默认的DescriptorType不支持颜色的显示 需要扩展
        [STNodeProperty("CircleColor", "This is color", DescriptorType = typeof(NodesEdit.DescriptorForColor))]
        public Color Color1
        {
            get { return _Color1; }
            set { _Color1 = value; }
        }

        private bool DrawMark;
        [STNodeProperty("Draw Line", "Line Display")]
        public bool _DrawMark
        {
            get { return DrawMark; }
            set
            {
                DrawMark = value;
            }
        }
        private bool DrawMark1;
        [STNodeProperty("Draw Point", "Point Display")]
        public bool _DrawMark1
        {
            get { return DrawMark1; }
            set
            {
                DrawMark1 = value;
            }
        }
        private bool DrawMark2 = true;
        [STNodeProperty("Draw Circle", "Circle Display")]
        public bool _DrawMark2
        {
            get { return DrawMark2; }
            set
            {
                DrawMark2 = value;
            }
        }

        private int MarkerSize;
        [STNodeProperty("MarkerSize", "Input MarkSize")]
        public int _MarkerSize
        {
            get { return MarkerSize; }
            set
            {
                MarkerSize = value;
            }
        }

        private int Thickness;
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
            this.Title = "拟合圆";

            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            outCircle = this.OutputOptions.Add("Circle", typeof(OpenCvSharp.CircleSegment), false);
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

            CaliperNum = 50;
            CaliperLength = 100;
            GrayLevel = 150;

            DrawMark = true;
            DrawMark1 = true;
            MarkerSize = 5;
            Thickness = 1;
        }
        void ctrl_MouseClickCircle(object sender, MouseEventArgs e)
        {
            if (inMatdata == null)
            {
                Shared.loglist.AddLog("请登录图片");
                return;
            }
            ShapeView.ViewShared.circledata.CenterX = CenterX;
            ShapeView.ViewShared.circledata.CenterY = CenterY;
            ShapeView.ViewShared.circledata.Radius = CircleRadius;
            ShapeView.ViewShared.CreateShape(ShapeView.Shapes.Circle, OpenCvSharp.Extensions.BitmapConverter.ToBitmap(inMatdata));

            if (ShapeView.ViewShared.circle == null) return;
            var circl = ShapeView.ViewShared.circle.GetCircle();

            CenterX = circl.CenterX; ;
            CenterY = circl.CenterY;
            CircleRadius = (int)circl.Radius;

            Shared.nodeGrad.Refresh();
            this.Invalidate();
            Shared.loglist.AddLog($"{Title}:Center:({CenterX},{CenterY}) Radius:{CircleRadius}");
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
                            FindFitCircle();
                        }
                        catch (Exception ex)
                        {
                            Shared.loglist.AddLog($"{Title}" + ex.Message);
                            //throw;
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
            float anglei = 360 / (float)CaliperNum;
            int minRadiu = CircleRadius - CaliperLength / 2;
            int maxRadiu = CircleRadius + CaliperLength / 2;
            for (int i = 0; i < CaliperNum; i++)
            {
                float currentAngle = i * anglei;
                var startPoint = GetCirclePoint(currentAngle, minRadiu);
                var endPoint = GetCirclePoint(currentAngle, maxRadiu);
                if (FindCircleInSideOutSizePolar == InSideOutSizePolar.OutSideToInSide)
                {
                    (startPoint, endPoint) = (endPoint, startPoint);
                }
                if (DrawMark)
                {
                    Cv2.ArrowedLine(Shared.mResultMat, startPoint, endPoint, Shared.ColorToScalar(_Color1), 1, LineTypes.Link8, 0, 0.05);
                    if (dst != null)
                        Cv2.ArrowedLine(dst, startPoint, endPoint, Shared.ColorToScalar(_Color1), 1, LineTypes.Link8, 0, 0.05);
                }
                if (displayCheckBox.Checked)
                {
                }

                var resultPoint = new Point2f();
                if (findCirclePointType == FindPointType.GrayType)
                {
                    resultPoint = Shared.FindPointGrayType(grayImage, startPoint, endPoint, FindCirclePolar, GrayLevel);
                }
                else
                {
                    resultPoint = Shared.FindPointSobelType(grayImage, startPoint, endPoint, GrayLevel);
                }
                if (resultPoint.X >= 0 && resultPoint.Y >= 0)
                {
                    restPoints.Add(resultPoint);
                }
            }

            if (restPoints.Count > 0)
            {
                var restCircle = new OpenCvSharp.CircleSegment();
                //var retCenter = new OpenCvSharp.Point2f();
                //float retRadius;
                //找到能够包围给定二维点集的最小圆,所有点都在圆内或者在圆上
                if (fitCircleType == FitCircleType.MinEnclosingType)
                {
                    Cv2.MinEnclosingCircle(restPoints, out restCircle.Center, out restCircle.Radius);
                }
                else
                {
                    FindEllipseCircle(restPoints, out restCircle.Center, out restCircle.Radius);
                }

                if (DrawMark2)
                {
                    this.BeginInvoke((Action)(() =>
                    {
                        Cv2.Circle(Shared.mResultMat, (int)restCircle.Center.X, (int)restCircle.Center.Y, (int)restCircle.Radius, Shared.ColorToScalar(_Color1), 1);
                        if (dst != null)
                            Cv2.Circle(dst, (int)restCircle.Center.X, (int)restCircle.Center.Y, (int)restCircle.Radius, Shared.ColorToScalar(_Color1), 1);
                    }));
                }
                if (displayCheckBox.Checked)
                {
                    this.BeginInvoke((Action)(() =>
                    {
                    }));
                }
                outCircle.TransferData(restCircle);
                Shared.loglist.AddLog($"{Title}:Find Circle Complated:{restCircle}");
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

        private void FindEllipseCircle(List<OpenCvSharp.Point2f> retPoints, out OpenCvSharp.Point2f retCircleCenter, out float retCircleRadius)
        {
            retCircleRadius = 0f;  // 赋默认值
            retCircleCenter = new OpenCvSharp.Point2f();
            RotatedRect ellipse = Cv2.FitEllipse(retPoints);
            retCircleCenter = ellipse.Center;
            retCircleRadius = (ellipse.Size.Width + ellipse.Size.Height) / 4;

        }
    }
}
