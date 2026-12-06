using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.Nodes_2d.Distance
{
    [STNode("计算/角度")]
    internal class PointPointAngle : STNode
    {
        private STNodeOption in_Point1;
        private STNodeOption in_Point2;
        private STNodeOption outAngle;
        bool param_1, param_2;
        private Point2f point1_InPut;
        private Point2f point2_InPut;
        private CheckBox1 displayCheckBox;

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
        [STNodeProperty("CircleColor", "This is color", DescriptorType = typeof(DescriptorForColor))]
        public Color Color1
        {
            get { return _Color1; }
            set { _Color1 = value; }
        }
        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "点点角度";

            in_Point1 = this.InputOptions.Add("P2F-1", typeof(Point2f), true);
            in_Point2 = this.InputOptions.Add("P2F-2", typeof(Point2f), true);

            outAngle = this.OutputOptions.Add("A", typeof(float), false);
            in_Point1.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            in_Point2.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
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
                if (sender == in_Point1)
                {
                    if (e.TargetOption.Data != null)
                    {
                        point1_InPut = (Point2f)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        param_1 = true;
                    }
                }
                else if (sender == in_Point2)
                {
                    if (e.TargetOption.Data != null)
                    {
                        point2_InPut = (Point2f)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        param_2 = true;
                    }
                }
            }
            else
            {
                if (sender == in_Point1)
                {
                    point1_InPut = new Point2f(0, 0);
                }
                else if (sender == in_Point1)
                {
                    point2_InPut = new Point2f(0, 0);
                }
            }

            if (param_1 && param_2)
            {
                param_1 = false;
                param_2 = false;
                PointPointAnglerun();
            }

        }
        void PointPointAnglerun()
        {
            float angle = Shared.GetAngle(point1_InPut, point2_InPut);
            outAngle.TransferData(angle);

            this.BeginInvoke((Action)(() =>
            {
                Shared.loglist.AddLog($"两点角度：{angle}");
                if (DrawMark)
                {
                    Shared.DrawDistance(ref Shared.mResultMat, (OpenCvSharp.Point)point1_InPut, (OpenCvSharp.Point)point2_InPut, _Color1, 5, 3);
                }
                if (displayCheckBox.Checked)
                {
                    var dst = Shared.NewNodeCanvas(null);
                    Shared.DrawDistance(ref dst, (OpenCvSharp.Point)point1_InPut, (OpenCvSharp.Point)point2_InPut, _Color1, 5, 3);
                    DisplayScheduler.SubmitWindow(Title, dst, displayCheckBox.Checked);
                    dst?.Dispose();
                }
            }));
            DisplayScheduler.SubmitResult(Shared.mResultMat, null, Title);

        }
    }
}
