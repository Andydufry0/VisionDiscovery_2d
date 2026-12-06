using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;
using Vision_Discovery.NodesEdit;
using System.Security.Cryptography;
using ZXing;
using System.Drawing;

namespace Vision_Discovery.Nodes_2d.FindFit
{
    [STNode("查找拟合/找点")]
    internal class DrawPoints : STNode
    {
        private STNodeOption inMat;
        private STNodeOption inPoints;
        private STNodeOption outMat;
        private Mat inMatdata;
        private List<OpenCvSharp.Point2f> inPointsdata;
        private CheckBox1 displayCheckBox;
        private bool param1, param2;


        private bool DrawMark1 = true;
        [STNodeProperty("Draw Points", "Image Display")]
        public bool _DrawMark1
        {
            get { return DrawMark1; }
            set
            {
                DrawMark1 = value;
                // 属性变更且已有输入时即时重算，使开关即时生效
                if (inMatdata != null && inPointsdata != null)
                    DrawPointsrun();
            }
        }

        private int MarkerSize = 10;
        [STNodeProperty("MarkerSize", "Input MarkSize")]
        public int _MarkerSize
        {
            get { return MarkerSize; }
            set
            {
                MarkerSize = value;
            }
        }

        private int Thickness = 3;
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
            this.Title = "画点";

            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            inPoints = this.InputOptions.Add("[P2F]", typeof(List<OpenCvSharp.Point2f>), true);
            outMat = this.OutputOptions.Add("OUT", typeof(Mat), false);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            inPoints.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1();
            this.Controls.Add(displayCheckBox);
        }
        void op_DataTransfer(object sender, STNodeOptionEventArgs e)
        {
            //判断连线是否是连接状态(建立连线 断开连线 都会触发该事件)
            if (e.Status == ConnectionStatus.Connected)
            {
                if (sender == inPoints)
                {
                    if (e.TargetOption.Data != null)
                    {
                        inPointsdata = (List<OpenCvSharp.Point2f>)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        param1 = true;
                    }
                }
                else if (sender == inMat)
                {
                    if (e.TargetOption.Data != null)
                    {
                        inMatdata = (Mat)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        param2 = true;
                    }
                }
            }
            else
            {
                if (sender == inPoints)
                {
                    inPointsdata = null;
                }else if (sender == inMat)
                {
                    inMatdata = null;
                }
            }

            if (param1 && param2) {
                param1 = false;
                param2 = false;
                DrawPointsrun();
            }
        }

        private void DrawPointsrun()
        {
            if (inMatdata == null || inPointsdata == null)
            {
                Shared.loglist.AddLog($"{Title}:参数异常");
                return;
            }

            Mat dstImage = new Mat(inMatdata.Size(), MatType.CV_8UC1, new Scalar(0));
            foreach (var point in inPointsdata)
            {
                int x = (int)Math.Round(point.X); // 四舍五入取整
                int y = (int)Math.Round(point.Y);
                if (x >= 0 && x < dstImage.Width && y >= 0 && y < dstImage.Height)
                {
                    dstImage.Set<byte>(y, x, 255); // 行(y)、列(x)顺序不可颠倒‌:ml-citation{ref="3" data="citationList"}
                }
            }

            outMat.TransferData(dstImage);

            // 创建小窗专用画布
            var displayMat = Shared.NewNodeCanvas(inMatdata);
            if (displayMat != null)
            {
                Cv2.CvtColor(dstImage, displayMat, ColorConversionCodes.GRAY2BGR);
                DisplayScheduler.SubmitWindow(Title, displayMat, displayCheckBox.Checked);
                displayMat.Dispose();
            }
        }


    }
}
