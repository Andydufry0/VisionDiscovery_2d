using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Vision_Discovery.NodesEdit;


namespace Vision_Discovery.Distance
{
    [STNode("计算/距离")]
    internal class PointCircleDistance : STNode
    {
        private STNodeOption out_Distance;
        private STNodeOption in_Point;
        private STNodeOption in_Circle;
        bool param_1, param_2;
        private Point2f point_InPut;
        private CircleSegment circle_InPut;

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
        [STNodeProperty("Color", "This is color", DescriptorType = typeof(DescriptorForColor))]
        public Color Color1
        {
            get { return _Color1; }
            set { _Color1 = value; }
        }


        private int Thickness = 2;
        [STNodeProperty("Thickness", "Input MarkSize")]
        public int _Thickness
        {
            get { return Thickness; }
            set
            {
                Thickness = value;
            }
        }

        private int LineLength = 5;
        [STNodeProperty("LineLength", "设置虚线线段长度")]
        public int _GLineLength
        {
            get { return LineLength; }
            set
            {
                LineLength = value;
            }
        }

        private int Gap = 5;
        [STNodeProperty("GapLength", "设置虚线间隔")]
        public int _Gap
        {
            get { return Gap; }
            set
            {
                Gap = value;
            }
        }
        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "点圆距离";

            in_Point = this.InputOptions.Add("P2F", typeof(Point2f), true);
            in_Circle = this.InputOptions.Add("Circle", typeof(CircleSegment), true);

            out_Distance = this.OutputOptions.Add("Dist", typeof(float), false);
            in_Point.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            in_Circle.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
        }
        protected void op_DataTransfer(object sender, STNodeOptionEventArgs e)
        {
            //判断连线是否是连接状态(建立连线 断开连线 都会触发该事件)
            if (e.Status == ConnectionStatus.Connected)
            {
                if (sender == in_Point)
                {
                    if (e.TargetOption.Data != null)
                    {
                        point_InPut = (Point2f)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        param_1 = true;

                        Shared.loglist.AddLog($"输入的点坐标:{point_InPut}");
                    }
                }
                if (sender == in_Circle)
                {
                    if (e.TargetOption.Data != null)
                    {
                        circle_InPut = (CircleSegment)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        param_2 = true;

                        Shared.loglist.AddLog($"输入的圆:{circle_InPut}");
                    }
                }
            }
            else
            {
                if (sender == in_Point)
                {
                    point_InPut = new Point2f(0, 0);
                }
                else if (sender == in_Circle)
                {
                    //circle_InPut 
                }
            }

            if (param_1 && param_2)
            {
                param_1 = false;
                param_2 = false;
                GetDistance_();
            }

        }
        void GetDistance_()
        {
            // 计算点到直线的距离
            float dist = Shared.GetDistance(point_InPut, circle_InPut.Center);
            out_Distance.TransferData(dist);

            Shared.loglist.AddLog($"{Title}:{dist}");
            if (DrawMark)
            {
                Shared.DrawDistance(ref Shared.mResultMat, (OpenCvSharp.Point)circle_InPut.Center, (OpenCvSharp.Point)point_InPut, _Color1, Thickness, Gap, LineLength);
            }
            DisplayScheduler.SubmitResult(Shared.mResultMat, null, Title);

        }
    }
}
