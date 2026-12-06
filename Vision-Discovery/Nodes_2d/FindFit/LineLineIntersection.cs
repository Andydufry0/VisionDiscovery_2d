using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vision_Discovery.NodesEdit;
using static System.Windows.Forms.LinkLabel;

namespace Vision_Discovery.Intersection
{
    [STNode("计算/计算点")]
    internal class LineLineIntersection : STNode
    {
        private STNodeOption out_Point;
        private STNodeOption in_Line1;
        private STNodeOption in_Line2;
        bool param_1, param_2;
        private Line2D line1_InPut;
        private Line2D line2_InPut;
        private CheckBox1 displayCheckBox;

        private bool DrawMark;
        [STNodeProperty("Draw", "Draw Intersection")]
        public bool _DrawMark
        {
            get { return DrawMark; }
            set
            {
                DrawMark = value;
            }
        }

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
            this.Title = "线线交点";

            in_Line1 = this.InputOptions.Add("Line-1", typeof(Line2D), true);
            in_Line2 = this.InputOptions.Add("Line-2", typeof(Line2D), true);

            out_Point = this.OutputOptions.Add("P2F", typeof(Point2f), false);
            in_Line1.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            in_Line2.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1();
            this.Controls.Add(displayCheckBox);
            DrawMark = true;
            mMarkerTypes = MarkerTypes.Cross;
            mMarkerSize = 10;
            thickness = 2;
        }
        protected void op_DataTransfer(object sender, STNodeOptionEventArgs e)
        {
            //判断连线是否是连接状态(建立连线 断开连线 都会触发该事件)
            if (e.Status == ConnectionStatus.Connected)
            {
                if (sender == in_Line1)
                {
                    if (e.TargetOption.Data != null)
                    {
                        line1_InPut = (Line2D)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        param_1 = true;
                    }
                }
                else if (sender == in_Line2)
                {
                    if (e.TargetOption.Data != null)
                    {
                        line2_InPut = (Line2D)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        param_2 = true;
                    }
                }
            }
            else
            {
                if (sender == in_Line1)
                {
                    line1_InPut = null;
                }
                else if (sender == in_Line2)
                {
                    line2_InPut = null;
                }
            }

            if (param_1 && param_2)
            {
                param_1 = false;
                param_2 = false;
                GetIntersection_();
            }

        }
        void GetIntersection_()
        {
            var dst = Shared.NewNodeCanvas(null);
            double a1 = line1_InPut.Vy / line1_InPut.Vx;
            double b1 = line1_InPut.Y1 - a1 * line1_InPut.X1;

            double a2 = line2_InPut.Vy / line2_InPut.Vx;
            double b2 = line2_InPut.Y1 - a2 * line2_InPut.X1;

            if (Math.Abs(a1 - a2) < double.Epsilon)
            {
                Shared.loglist.AddLog("两条直线平行");
                dst?.Dispose();
                return;
            }

            double determinant = a1 - a2;
            double x = (b2 - b1) / determinant;
            double y = a1 * x + b1;
            var intersectionPoint = new OpenCvSharp.Point2f((float)x, (float)y);
            out_Point.TransferData(intersectionPoint);

            this.BeginInvoke((Action)(() =>
            {
                try
                {
                    Shared.loglist.AddLog($"交点:{intersectionPoint}");
                    if (DrawMark)
                    {
                        Cv2.DrawMarker(Shared.mResultMat, (OpenCvSharp.Point)intersectionPoint, Shared.ColorToScalar(_Color1), mMarkerTypes, mMarkerSize, thickness);
                        // 把累积画布（含上游点）刷到"result"结果图片，使 Draw=true 时交点也出现在结果图片上。
                        // 绘制本来就直接落在共享画布 mResultMat 上（多算子累积绘制的设计），
                        // 这里只把显示从"同步双转换"改为登记给显示调度器（owner=Title，
                        // 与图像源底图提交不同源 → 累积保留，一次转图带全部累积内容）。
                        var mr = Shared.mResultMat;
                        if (mr != null && !mr.IsDisposed && !mr.Empty())
                        {
                            DisplayScheduler.SubmitResult(mr, null, Title);
                        }
                    }
                    if (displayCheckBox.Checked)
                    {
                        Cv2.DrawMarker(dst, (OpenCvSharp.Point)intersectionPoint, Shared.ColorToScalar(_Color1), mMarkerTypes, mMarkerSize, thickness);
                        DisplayScheduler.SubmitWindow(Title, dst, displayCheckBox.Checked);
                    }
                }
                finally
                {
                    dst?.Dispose();
                }
            }));

        }
    }
}
