using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vision_Discovery.NodesEdit;



namespace Vision_Discovery.Distance
{
    [STNode("计算/计算点")]
    internal class AveragePoint : STNode
    {
        private STNodeOption in_Points;
        private STNodeOption out_Point;
        private List<OpenCvSharp.Point2f> points_InPut;
        private CheckBox1 displayCheckBox;

        private bool DrawMark;
        [STNodeProperty("Draw Caliper", "Image Display")]
        public bool _DrawMark
        {
            get { return DrawMark; }
            set
            {
                DrawMark = value;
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
            this.Title = "中点";

            in_Points = this.InputOptions.Add("[P2F]", typeof(List<OpenCvSharp.Point2f>), true);
            out_Point = this.OutputOptions.Add("P2F", typeof(OpenCvSharp.Point2f), false);
            in_Points.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1();
            this.Controls.Add(displayCheckBox);

            DrawMark = true;
            MarkerSize = 10;
            Thickness = 1;
        }
        void op_DataTransfer(object sender, STNodeOptionEventArgs e)
        {
            //判断连线是否是连接状态(建立连线 断开连线 都会触发该事件)
            if (e.Status == ConnectionStatus.Connected)
            {
                if (sender == in_Points)
                {
                    if (e.TargetOption.Data != null)
                    {
                        points_InPut = (List<OpenCvSharp.Point2f>)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        AveragePoint_();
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

        public void AveragePoint_()
        {
            if (points_InPut == null)
                return;

            double sumX = 0;
            double sumY = 0;
            foreach (var point in points_InPut)
            {
                sumX += point.X;
                sumY += point.Y;
            }
            // 计算点的数量
            int count = points_InPut.Count;
            if (count == 0)
            {
                Shared.loglist.AddLog($"{Title}:输入点列表为空，无法求中点");
                return;
            }
            // 计算平均 X 和 Y 坐标得到中点
            Point2f midPoint = new Point2f((float)(sumX / count), (float)(sumY / count));
            if (DrawMark)
            {
               Shared.mResultMat.DrawMarker((OpenCvSharp.Point)midPoint, Scalar.Yellow, MarkerTypes.Cross, MarkerSize, Thickness);
            }

            out_Point.TransferData(midPoint);
            Shared.loglist.AddLog($"{Title}:{midPoint}");

            if (displayCheckBox.Checked)
            {
                using (var dst = Shared.NewNodeCanvas(null))
                {
                    dst.DrawMarker((OpenCvSharp.Point)midPoint, Scalar.Yellow, MarkerTypes.Cross, MarkerSize, Thickness);
                    DisplayScheduler.SubmitWindow(Title, dst, displayCheckBox.Checked);
                }
            }
            DisplayScheduler.SubmitResult(Shared.mResultMat, null, Title);
        }

    }
}
