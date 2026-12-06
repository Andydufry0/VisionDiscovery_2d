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
    [STNode("图像处理/图像增强", "")]

    internal class ContrastBright : STNode
    {
        private STNodeOption inMat;
        private STNodeOption outMat;
        private Mat inMatdata;
        private CheckBox1 displayCheckBox;

        private float alpha = 1.5f;
        [STNodeProperty("alpha", "Input Min Graylevel")]
        public float _Alpha
        {
            get { return alpha; }
            set
            {
                alpha = value;
            }
        }
        private int beta = -100;
        [STNodeProperty("beta", "Input Min Graylevel")]
        public int _Beta
        {
            get { return beta; }
            set
            {
                beta = value;
            }
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "对比度调整";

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
                        try
                        {
                            mContrastBright();
                        }
                        catch (Exception ex)
                        {
                            Shared.loglist.AddLog($"{Title}:{ex.Message}");
                            //throw;
                        }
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
        void mContrastBright()
        {
            var dst = new Mat();

            if (inMatdata.Channels() > 1)
            {
                Cv2.CvtColor(inMatdata, dst, ColorConversionCodes.BGR2GRAY);
            }
            else
            {
                dst = inMatdata;
            }
            //亮度 对比度
            dst.ConvertTo(dst, -1, alpha, beta);
            outMat.TransferData(dst);
            
            // 创建小窗专用画布
            var displayMat = Shared.NewNodeCanvas(inMatdata);
            if (displayMat != null)
            {
                dst.CopyTo(displayMat);
                DisplayScheduler.SubmitWindow(Title, displayMat, displayCheckBox.Checked);
                displayMat.Dispose();
            }
        }

    }
}
