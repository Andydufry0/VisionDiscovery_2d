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
    [STNode("图像处理/特征提取")]

    internal class Canny : STNode
    {
        private STNodeOption inMat;
        private STNodeOption outMat;
        private Mat inMatdata;
        private CheckBox1 displayCheckBox;

        private int min_Value, max_Value;
        [STNodeProperty("Min", "Input Min Graylevel")]
        public int MinValue
        {
            get { return min_Value; }
            set
            {
                min_Value = value;
            }
        }
        [STNodeProperty("Max", "Input Max Graylevel")]
        public int MaxValue
        {
            get { return max_Value; }
            set
            {
                max_Value = value;
            }
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "边缘查找";

            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            outMat = this.OutputOptions.Add("OUT", typeof(Mat), false);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1();
            this.Controls.Add(displayCheckBox);
            min_Value = 100;
            max_Value = 255;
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
                        mCanny();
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
        void mCanny()
        {
            var dst = new Mat();
            Cv2.Canny(inMatdata, dst, min_Value, max_Value);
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
