using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.Nodes_2d.Region
{
    /// <summary>
    /// 统一掩膜节点：通过"掩膜类型"下拉菜单选择圆形、矩形或多边形掩膜。
    /// 根据选择的类型，属性面板动态显示对应的参数。
    /// </summary>
    [STNode("图像处理/掩膜", "")]
    internal class ImageMask : STNode, ISTNodePropertyFilter
    {
        private Mat inMatdata;
        private STNodeOption inMat;
        private STNodeOption outMat;
        private CheckBox2 displayCheckBox;

        // ---- 掩膜类型 ----
        private MaskType _maskType = MaskType.Circle;
        [STNodeProperty("掩膜类型", "选择掩膜形状：圆形/矩形/多边形",
            DescriptorType = typeof(DescriptorForMaskType))]
        public MaskType Type
        {
            get { return _maskType; }
            set { _maskType = value; }
        }

        // ---- 通用属性（所有掩膜类型共用）----
        [STNodeProperty("MarkType", "掩膜模式：Mark=保留掩膜内，_Mark=保留掩膜外")]
        public MarkTypes mMarkType { get; set; }

        [STNodeProperty("BackGroundColor", "掩膜外背景颜色")]
        public BackGroundColor mColorType { get; set; }

        // ---- 圆形掩膜参数 ----
        private int CenterX = 1000;
        [STNodeProperty("CenterX", "圆心X坐标")]
        public int _CenterX
        {
            get { return CenterX; }
            set { CenterX = value; }
        }

        private int CenterY = 1000;
        [STNodeProperty("CenterY", "圆心Y坐标")]
        public int _CenterY
        {
            get { return CenterY; }
            set { CenterY = value; }
        }

        private int Radius = 500;
        [STNodeProperty("Radius", "圆半径")]
        public int _Radius
        {
            get { return Radius; }
            set { Radius = value; }
        }

        // ---- 矩形掩膜参数 ----
        private int StartX = 0;
        [STNodeProperty("StartX", "矩形左上角X")]
        public int _StartX
        {
            get { return StartX; }
            set { StartX = value; }
        }

        private int StartY = 0;
        [STNodeProperty("StartY", "矩形左上角Y")]
        public int _StartY
        {
            get { return StartY; }
            set { StartY = value; }
        }

        private int mWidth = 100;
        [STNodeProperty("Width", "矩形宽度")]
        public int _Width
        {
            get { return mWidth; }
            set { mWidth = value; }
        }

        private int mHeight = 100;
        [STNodeProperty("Height", "矩形高度")]
        public int _Height
        {
            get { return mHeight; }
            set { mHeight = value; }
        }

        // ---- 多边形掩膜参数 ----
        private string List_X, List_Y;
        [STNodeProperty("List_X", "多边形顶点X坐标列表（逗号分隔）")]
        public string _List_X
        {
            get { return List_X; }
            set { List_X = value; }
        }

        [STNodeProperty("List_Y", "多边形顶点Y坐标列表（逗号分隔）")]
        public string _List_Y
        {
            get { return List_Y; }
            set { List_Y = value; }
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "掩膜";

            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            outMat = this.OutputOptions.Add("OUT", typeof(Mat), false);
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
            ctrl.MouseClick += new MouseEventHandler(ctrl_MouseClickShape);
        }

        void ctrl_MouseClickShape(object sender, MouseEventArgs e)
        {
            if (inMatdata == null)
            {
                Shared.loglist.AddLog("请先输入图片");
                return;
            }

            switch (_maskType)
            {
                case MaskType.Circle:
                    ShapeView.ViewShared.circledata.CenterX = CenterX;
                    ShapeView.ViewShared.circledata.CenterY = CenterY;
                    ShapeView.ViewShared.circledata.Radius = Radius;
                    ShapeView.ViewShared.CreateShape(ShapeView.Shapes.Circle, OpenCvSharp.Extensions.BitmapConverter.ToBitmap(inMatdata));
                    if (ShapeView.ViewShared.circle == null) return;
                    var circledata = ShapeView.ViewShared.circle.GetCircle();
                    CenterX = (int)circledata.CenterX;
                    CenterY = (int)circledata.CenterY;
                    Radius = (int)circledata.Radius;
                    break;

                case MaskType.Rect:
                    ShapeView.ViewShared.rectdata.StartX = StartX;
                    ShapeView.ViewShared.rectdata.StartY = StartY;
                    ShapeView.ViewShared.rectdata.Width = mWidth;
                    ShapeView.ViewShared.rectdata.Height = mHeight;
                    ShapeView.ViewShared.CreateShape(ShapeView.Shapes.Rect, OpenCvSharp.Extensions.BitmapConverter.ToBitmap(inMatdata));
                    if (ShapeView.ViewShared.rect == null) return;
                    var rectdata = ShapeView.ViewShared.rect.GetRect();
                    StartX = rectdata.StartX;
                    StartY = rectdata.StartY;
                    mWidth = rectdata.Width;
                    mHeight = rectdata.Height;
                    break;

                case MaskType.Polygon:
                    if (List_X != null && List_Y != null)
                    {
                        var xValues = List_X.Split(',');
                        var yValues = List_Y.Split(',');
                        if (xValues.Length == yValues.Length)
                        {
                            System.Drawing.Point[] vertices = new System.Drawing.Point[xValues.Length];
                            for (int i = 0; i < xValues.Length; i++)
                            {
                                if (float.TryParse(xValues[i].Trim(), out float x) && float.TryParse(yValues[i].Trim(), out float y))
                                {
                                    vertices[i] = new System.Drawing.Point((int)x, (int)y);
                                }
                            }
                            ShapeView.ViewShared.polygondata.points = vertices;
                        }
                    }
                    ShapeView.ViewShared.CreateShape(ShapeView.Shapes.Polygon, OpenCvSharp.Extensions.BitmapConverter.ToBitmap(inMatdata));
                    if (ShapeView.ViewShared.polygon == null) return;
                    var polygondata = ShapeView.ViewShared.polygon.GetPolygon();
                    List_X = string.Join(",", polygondata.Select(p => p.X.ToString()).ToArray());
                    List_Y = string.Join(",", polygondata.Select(p => p.Y.ToString()).ToArray());
                    break;
            }

            Shared.nodeGrad.Refresh();
            this.Invalidate();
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
                        ApplyMask();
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

        void ApplyMask()
        {
            using (var dst = Shared.NewNodeCanvas(inMatdata))
            {
                var colorScalar = dst.Channels() > 1 ? new Scalar((int)mColorType, (int)mColorType, (int)mColorType) : new Scalar((int)mColorType);

                switch (_maskType)
                {
                    case MaskType.Circle:
                        ApplyCircleMask(dst, colorScalar);
                        break;
                    case MaskType.Rect:
                        ApplyRectMask(dst, colorScalar);
                        break;
                    case MaskType.Polygon:
                        ApplyPolygonMask(dst, colorScalar);
                        break;
                }

                outMat.TransferData(dst);
                DisplayScheduler.SubmitWindow(Title, dst, displayCheckBox.Checked);
            }
        }

        void ApplyCircleMask(Mat dst, Scalar colorScalar)
        {
            switch (mMarkType)
            {
                case MarkTypes.Mark:
                    Cv2.Circle(dst, new Point(CenterX, CenterY), Radius, colorScalar, -1);
                    break;

                case MarkTypes._Mark:
                    Mat mask = new Mat(dst.Size(), MatType.CV_8UC1, Scalar.Black);
                    Cv2.Circle(mask, new Point(CenterX, CenterY), Radius, Scalar.White, -1);
                    Cv2.BitwiseNot(mask, mask);
                    Shared.mResultMat.SetTo(colorScalar, mask);
                    mask.Dispose();
                    break;
            }
        }

        void ApplyRectMask(Mat dst, Scalar colorScalar)
        {
            OpenCvSharp.Rect rect = new OpenCvSharp.Rect(StartX, StartY, mWidth, mHeight);
            if (!Shared.AdjustRect(ref inMatdata, ref rect))
            {
                Shared.loglist.AddLog($"{Title}:{rect}");
            }

            switch (mMarkType)
            {
                case MarkTypes.Mark:
                    Cv2.Rectangle(Shared.mResultMat, rect, colorScalar, -1);
                    break;

                case MarkTypes._Mark:
                    Mat roi = Shared.mResultMat[rect].Clone();
                    Shared.mResultMat.SetTo(colorScalar);
                    roi.CopyTo(Shared.mResultMat[rect]);
                    break;
            }
        }

        void ApplyPolygonMask(Mat dst, Scalar colorScalar)
        {
            if (List_X == null || List_Y == null) return;

            var xValues = List_X.Split(',');
            var yValues = List_Y.Split(',');

            if (xValues.Length != yValues.Length)
            {
                MessageBox.Show("多边形顶点数量不匹配");
                return;
            }

            OpenCvSharp.Point[] vertices = new OpenCvSharp.Point[xValues.Length];
            for (int i = 0; i < xValues.Length; i++)
            {
                if (float.TryParse(xValues[i].Trim(), out float x) && float.TryParse(yValues[i].Trim(), out float y))
                {
                    vertices[i] = new OpenCvSharp.Point((int)x, (int)y);
                }
                else
                {
                    MessageBox.Show("多边形顶点坐标解析失败");
                    return;
                }
            }

            OpenCvSharp.Point[][] pts = new OpenCvSharp.Point[][] { vertices };

            switch (mMarkType)
            {
                case MarkTypes.Mark:
                    Cv2.FillPoly(dst, pts, colorScalar);
                    break;

                case MarkTypes._Mark:
                    Mat mask = new Mat(dst.Size(), dst.Type(), new Scalar(0));
                    Scalar inverseScalar = dst.Channels() > 1 ? new Scalar(255, 255, 255) : new Scalar(255);
                    Cv2.FillPoly(mask, pts, inverseScalar);
                    if (mColorType == BackGroundColor.White)
                    {
                        Cv2.BitwiseOr(dst, ~mask, dst);
                    }
                    else
                    {
                        Cv2.BitwiseAnd(dst, mask, dst);
                    }
                    break;
            }
        }

        // ---- ISTNodePropertyFilter 接口实现：动态控制属性可见性 ----
        public bool IsPropertyVisible(PropertyInfo property)
        {
            if (property == null) return true;

            // 圆形参数只在圆形掩膜时显示
            if (property.Name == "_CenterX" || property.Name == "_CenterY" || property.Name == "_Radius")
                return _maskType == MaskType.Circle;

            // 矩形参数只在矩形掩膜时显示
            if (property.Name == "_StartX" || property.Name == "_StartY" || property.Name == "_Width" || property.Name == "_Height")
                return _maskType == MaskType.Rect;

            // 多边形参数只在多边形掩膜时显示
            if (property.Name == "_List_X" || property.Name == "_List_Y")
                return _maskType == MaskType.Polygon;

            return true;
        }
    }
}
