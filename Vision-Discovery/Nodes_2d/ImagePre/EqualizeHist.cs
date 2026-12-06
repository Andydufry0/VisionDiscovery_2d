using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.ImagePre
{
    [STNode("图像处理/图像增强", "直方图均衡化")]
    internal class EqualizeHist : STNode
    {
        private Mat inMatdata;
        private STNodeOption inMat;
        private STNodeOption outMat;
        private CheckBox1 displayCheckBox;

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "直方图";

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
                        CalcHist_();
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

        void CalcHist_()
        {
            
            Mat grayImage = new Mat();
            if (inMatdata == null) return;
            if (inMatdata.Channels() > 1)
            {
                Cv2.CvtColor(inMatdata, grayImage, ColorConversionCodes.BGR2GRAY);
            }
            else
            {
                grayImage = inMatdata;
            }
            var dst = new Mat();
            Cv2.EqualizeHist(grayImage, dst);
            outMat.TransferData(dst);
            
            // 创建小窗专用画布
            var displayMat = Shared.NewNodeCanvas(inMatdata);
            if (displayMat != null)
            {
                Cv2.CvtColor(dst, displayMat, ColorConversionCodes.GRAY2BGR);
                DisplayScheduler.SubmitWindow(Title, displayMat, displayCheckBox.Checked);
                displayMat.Dispose();
            }
        }
    }
}
