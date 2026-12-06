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


namespace Vision_Discovery.FindFit
{
    [STNode("计算/计算点")]
    internal class GetFarPoint : STNode
    {
        private STNodeOption out_Point;
        private STNodeOption in_Points;
        private List<Point2f> points_InPut;
        private CheckBox1 displayCheckBox;

        [STNodeProperty("FarPoint", "Threshold Style")]
        public FarPoint mFarPoint { get; set; }

        [STNodeProperty("MarkerTypes", "Marker Style")]
        public MarkerTypes mMarkerTypes { get; set; }

        private int mMarkerSize;
        [STNodeProperty("MarkerSize", "Marker Size")]
        public int _MarkerSize
        {
            get { return mMarkerSize; }
            set
            {
                mMarkerSize = value;
            }
        }

        private int thickness;
        [STNodeProperty("thickness", "Marker thickness")]
        public int _thickness
        {
            get { return thickness; }
            set
            {
                thickness = value;
            }
        }
        private Color _Color1 = Color.Yellow;//默认的DescriptorType不支持颜色的显示 需要扩展
        [STNodeProperty("CircleColor", "This is color", DescriptorType = typeof(DescriptorForColor))]
        public Color Color1
        {
            get { return _Color1; }
            set { _Color1 = value; }
        }
        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "极值点";

            in_Points = this.InputOptions.Add("[P2F]", typeof(List<Point2f>), true);
            out_Point = this.OutputOptions.Add("P2F", typeof(Point2f), false);
            in_Points.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1();
            this.Controls.Add(displayCheckBox);

            mMarkerTypes = MarkerTypes.Cross;
            mMarkerSize = 10;
            thickness = 2;
        }
        protected void op_DataTransfer(object sender, STNodeOptionEventArgs e)
        {
            //判断连线是否是连接状态(建立连线 断开连线 都会触发该事件)
            if (e.Status == ConnectionStatus.Connected)
            {
                if (sender == in_Points)
                {
                    if (e.TargetOption.Data != null)
                    {
                        points_InPut = (List<Point2f>)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        GetFarPoint_();
                    }
                }
            }
            else
            {
                if (sender == in_Points)
                {
                    points_InPut = null;
                }
            }
        }
        void GetFarPoint_()
        {
            Point2f dstPoint=new Point2f();
            switch (mFarPoint)
            {
                case FarPoint.Left:
                    dstPoint = points_InPut.OrderBy(p => p.X).First();
                    break;
                case FarPoint.Right:
                    dstPoint = points_InPut.OrderByDescending(p => p.X).First();
                    break;
                case FarPoint.Top:
                    dstPoint = points_InPut.OrderBy(p => p.Y).First();
                    break;
                case FarPoint.Bottom:
                    dstPoint = points_InPut.OrderByDescending(p => p.Y).First();
                    break;
                default:
                    break;
            }
            out_Point.TransferData(dstPoint);
            Shared.loglist.AddLog($"{mFarPoint}:{dstPoint}");

            this.BeginInvoke((Action)(() =>
            {
                Cv2.DrawMarker(Shared.mResultMat, (OpenCvSharp.Point)dstPoint, Shared.ColorToScalar(_Color1), mMarkerTypes, mMarkerSize, thickness);
                if (displayCheckBox.Checked)
                {
                }
            }));
            DisplayScheduler.SubmitResult(Shared.mResultMat, null, Title);
        }

    }
}
