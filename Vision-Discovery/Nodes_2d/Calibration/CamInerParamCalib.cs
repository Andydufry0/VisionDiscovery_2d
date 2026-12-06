using OpenCvSharp.Internal.Vectors;
using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vision_Discovery.NodesEdit;
using System.Diagnostics;
using System.IO;

namespace Vision_Discovery.Nodes_2d.Calibration
{
    [STNode("视觉引导", "九点标定")]

    internal class CamInerParamCalib : STNode
    {
        private STNodeOption out_result;
        private CheckBox1 displayCheckBox;

        private static string _ImagesFileName = "E:\\calibration_images";
        [STNodeProperty("ChooseImage", "Click to select ImagesFile", DescriptorType = typeof(OpenFolderDescriptor))]
        public string ImagesFileName
        {
            get
            {
                return _ImagesFileName;
            }
            set
            {
                _ImagesFileName = value;
                this.Invalidate();
            }
        }


        private static string CalibFilePath;//默认的DescriptorType不支持文件路径的选择 所以需要扩展
        [STNodeProperty("CalibFilePath", "Click to select tessdata", DescriptorType = typeof(OpenFileDescriptor))]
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

        private int Iteration = 30;
        [STNodeProperty("maxCount", "最大迭代次数")]
        public int _Iteration
        {
            get { return Iteration; }
            set
            {
                Iteration = value;
            }
        }

        private double Eps = 0.1;
        [STNodeProperty("Epsilon", "精度")]
        public double _Eps
        {
            get { return Eps; }
            set
            {
                Eps = value;
            }
        }

        private int mSize = 3;
        [STNodeProperty("ksize", "卷积核")]
        public int _Size
        {
            get { return mSize; }
            set
            {
                mSize = value;
            }
        }


        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "1-相机内参标定";

            out_result = this.OutputOptions.Add("CamParam", typeof(string), false);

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
            if (_ImagesFileName == null) return;
            //相机标定（去除相机畸变）_ImagesFileName
            try
            {
                SystemDll.CameraCalibration(_ImagesFileName, CalibFilePath, 7, 7, 25.0f);
                Shared.loglist.AddLog($"{Title}:相机内参标定完成");
                if (out_result.ConnectionCount > 0)
                {
                    out_result.TransferData(CalibFilePath);
                }
            }
            catch (Exception ex)
            {
                Shared.loglist.AddLog($"{Title}:{ex.Message}");
                //throw;
            }
            if (displayCheckBox.Checked) {
                try
                {
                    // 获取当前应用程序的工作目录
                    string currentDirectory = Directory.GetCurrentDirectory();
                    // 相对路径
                    string relativePath = @"Data";
                    // 组合成完整的路径
                    string fullPath = Path.Combine(currentDirectory, relativePath);
                    // 打开文件夹
                    Process.Start("explorer.exe", fullPath);
                    Mat connersMat = new Mat(fullPath + "/corner.jpg");
                    DisplayScheduler.SubmitWindow(Title, connersMat, displayCheckBox.Checked);
                }
                catch (Exception ex)
                {
                    Shared.loglist.AddLog($"{Title}:{ex.Message}");
                    //throw;
                }
            }

        }


    }

    }
