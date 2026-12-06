using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vision_Discovery.NodesEdit;
using OpenCvSharp;

namespace Vision_Discovery.Nodes_2d.Calibration
{
    [STNode("视觉引导", "去除图片畸变")]
    internal class ImageRemoveDeform : STNode
    {
        private STNodeOption inMat;
        private STNodeOption outMat;
        private Mat inMatdata;
        private CheckBox1 displayCheckBox;

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "图片去畸变";

            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            outMat = this.OutputOptions.Add("OUT", typeof(Mat), false);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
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
                if (sender == inMat)
                {
                    if (e.TargetOption.Data != null)
                    {
                        inMatdata = (Mat)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        ImageRemove();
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

        public void ImageRemove()
        {
            if (inMatdata == null)
                return;
            var outMatdata = new Mat();
            //去除图片畸变
            SystemDll.RemovalDistortionImage(inMatdata.CvPtr, outMatdata.CvPtr);

            outMat.TransferData(outMatdata);
            DisplayScheduler.SubmitWindow(Title, outMatdata, displayCheckBox.Checked);
        }

    }
}
