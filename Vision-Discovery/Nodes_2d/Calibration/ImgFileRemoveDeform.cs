using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.Nodes_2d.Calibration
{
    [STNode("视觉引导", "去除图片畸变")]
    internal class ImgFileRemoveDeform : STNode
    {
        private STNodeOption outMat;
        private CheckBox1 displayCheckBox;

        private static string ImgFilePath = "E:\\calibration_images";//默认的DescriptorType不支持文件路径的选择 所以需要扩展
        [STNodeProperty("ImgFilePath", "Click to select ImagesFile", DescriptorType = typeof(OpenFolderDescriptor))]
        public string _ImgFilePath
        {
            get
            {
                return ImgFilePath;
            }
            set
            {
                ImgFilePath = value;
                this.Invalidate();
            }
        }

        private static string ResultImgPath = "E:\\calibration_images";//默认的DescriptorType不支持文件路径的选择 所以需要扩展
        [STNodeProperty("ResultImgPath", "Click to select ImagesFile", DescriptorType = typeof(OpenFolderDescriptor))]
        public string _ResultImgPath
        {
            get
            {
                return ResultImgPath;
            }
            set
            {
                ResultImgPath = value;
                this.Invalidate();
            }
        }

        private static string CalibFilePath;//默认的DescriptorType不支持文件路径的选择 所以需要扩展
        [STNodeProperty("CalibFilePath", "Click to select ImagesFile", DescriptorType = typeof(OpenFileDescriptor))]
        public string _CalibFilePath
        {
            get
            {
                return CalibFilePath;
            }
            set
            {
                CalibFilePath = value;
                this.Invalidate();
            }
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "2-图片去畸变";

            outMat = this.OutputOptions.Add("OUT", typeof(string), false);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1(50, 35, 120, 20);
            this.Controls.Add(displayCheckBox);

            var btnRun = new STNodeControl();
            btnRun.Text = "开始";
            btnRun.Location = new System.Drawing.Point(0, 1);
            btnRun.Width = 60;
            btnRun.Height = 30;
            btnRun.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.Controls.Add(btnRun);
            btnRun.MouseClick += onHandEye;
        }

        void onHandEye(object sender, MouseEventArgs e)
        {
            if (ImgFilePath == null || CalibFilePath == null) 
            {
                Shared.loglist.AddLog($"{Title}:请输入文件路径");
                return;
            }
            try
            {
                SystemDll.RemoveImgFlie(ImgFilePath, ResultImgPath, CalibFilePath);
                outMat.TransferData(ResultImgPath);
                Shared.loglist.AddLog($"{Title}:图像去畸变完成");
            }
            catch (Exception ex)
            {
                Shared.loglist.AddLog($"{Title}:{ex.Message}");
                //throw;
            }

        }


    }
}
