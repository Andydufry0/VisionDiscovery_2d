using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vision_Discovery.NodesEdit;


namespace Vision_Discovery.Distance
{
    [STNode("计算/距离")]
    internal class PointsLineDistance : STNode
    {
        private STNodeOption out_Distance;
        private STNodeOption in_Points;
        private STNodeOption in_Line;
        bool param_1, param_2;
        private List<Point2f> points_InPut;
        private Line2D line_InPut;
        private CheckBox1 displayCheckBox;

        private int MinDistance ;
        [STNodeProperty("Min Distance", "最小距离")]
        public int _MinDistance
        {
            get { return MinDistance; }
            set
            {
                MinDistance = value;
            }
        }
        private int MaxDistance;
        [STNodeProperty("Max Distance", "最大距离")]
        public int _MaxDistance
        {
            get { return MaxDistance; }
            set
            {
                MaxDistance = value;
            }
        }

        private bool DrawMark = true;
        [STNodeProperty("Draw Distance", "Distance Display")]
        public bool _DrawMark
        {
            get { return DrawMark; }
            set
            {
                DrawMark = value;
            }
        }

        private Color _Color1 = Color.Blue;//默认的DescriptorType不支持颜色的显示 需要扩展
        [STNodeProperty("LineColor", "This is color", DescriptorType = typeof(DescriptorForColor))]
        public Color Color1
        {
            get { return _Color1; }
            set { _Color1 = value; }
        }
        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "多点-线距离";

            in_Points = this.InputOptions.Add("[P2F]", typeof(List<Point2f>), true);
            in_Line = this.InputOptions.Add("Line", typeof(Line2D), true);

            out_Distance = this.OutputOptions.Add("Dist", typeof(float), false);
            in_Points.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            in_Line.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1();
            this.Controls.Add(displayCheckBox);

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
                        param_1 = true;
                    }
                }
                if (sender == in_Line)
                {
                    if (e.TargetOption.Data != null)
                    {
                        line_InPut = (Line2D)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        param_2 = true;
                    }
                }
            }
            else
            {
                if (sender == in_Points)
                {
                    points_InPut = null;
                }
                else if (sender == in_Line)
                {
                    line_InPut = null;
                }
            }

            if (param_1 && param_2)
            {
                param_1 = false;
                param_2 = false;
                GetDistance();
            }

        }
        void GetDistance()
        {
            var dst = Shared.NewNodeCanvas(null);
            for (int i = 0; i < points_InPut.Count; i++)
            {
                OpenCvSharp.Point2f foot = Shared.GetFoot(line_InPut, points_InPut[i]);
                var dist = Shared.GetDistance(foot, points_InPut[i]);
                //out_Distance.TransferData(dist);

                Shared.loglist.AddLog($"点到直线的距离：{dist}");
                if (DrawMark)
                {
                    Cv2.DrawMarker(Shared.mResultMat, (OpenCvSharp.Point)foot, Scalar.Yellow, MarkerTypes.Cross, 20, 2);
                    Shared.DrawDistance(ref Shared.mResultMat, (OpenCvSharp.Point)foot, (OpenCvSharp.Point)points_InPut[i], _Color1, 5, 3);
                }
                if (displayCheckBox.Checked)
                {
                    Cv2.DrawMarker(dst, (OpenCvSharp.Point)foot, Scalar.Yellow, MarkerTypes.Cross, 20, 2);
                    Shared.DrawDistance(ref dst, (OpenCvSharp.Point)foot, (OpenCvSharp.Point)points_InPut[i], _Color1, 5, 3);
                    DisplayScheduler.SubmitWindow(Title, dst, displayCheckBox.Checked);
                }

            }
            try { dst?.Dispose(); } catch { }
            // 把累积画布（含上游点）刷到"result"结果图片，使 Draw=true 时距离标记也出现在结果图片上。
            // 显示改走调度器（owner=Title 与图像源底图累积，一次转图带全部累积内容）；
            // dst 小窗提交时已在入队时 Clone 快照，这里 Dispose 原图无影响。
            if (DrawMark)
            {
                var mr = Shared.mResultMat;
                if (mr != null && !mr.IsDisposed && !mr.Empty())
                {
                    DisplayScheduler.SubmitResult(mr, null, Title);
                }
            }
        }
 
    }
}
