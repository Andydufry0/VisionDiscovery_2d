using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.ImagePre
{
    [STNode("图像处理/图像分割", "")]
    internal class Threshold : STNode
    {
        private STNodeOption inMat;
        private STNodeOption outMat;
        private Mat inMatdata;
        private CheckBox1 displayCheckBox;

        private int min_Value;
        private int max_Value;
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

        [STNodeProperty("Type", "Threshold Style")]
        public ThresholdTypes mType { get; set; }

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "二值化";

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
                        try
                        {
                            mThreshold();
                        }
                        catch (Exception ex)
                        {
                            Shared.loglist.AddLog(ex.Message);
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
        void mThreshold()
        {
            var dst = new Mat();
            Cv2.Threshold(inMatdata, dst, min_Value, max_Value, mType);
            outMat.TransferData(dst);
            
            // 创建小窗专用画布（干净底图）
            var displayMat = Shared.NewNodeCanvas(inMatdata);
            if (displayMat != null)
            {
                // 将二值化结果绘制到小窗画布
                Cv2.Threshold(inMatdata, displayMat, min_Value, max_Value, mType);
                DisplayScheduler.SubmitWindow(Title, displayMat, displayCheckBox.Checked);
                displayMat.Dispose();
            }
        }

    }
}
