using OpenCvSharp;
using OpenCvSharp.Internal.Vectors;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vision_Discovery;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.Nodes_2d.Calibration
{
    [STNode("视觉引导", "九点标定")]

    internal class HandEyeCalibration : STNode
    {
        private STNodeOption out_result;
        private STNodeOption out_Num;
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
            this.Title = "手眼标定";

            out_result = this.OutputOptions.Add("OUT", typeof(Mat), false);
            out_Num = this.OutputOptions.Add("Area", typeof(int), false);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1(50, 35, 120, 20);
            this.Controls.Add(displayCheckBox);

            var btnRun = new STNodeControl();
            btnRun.Text = "开始";
            btnRun.Location = new System.Drawing.Point(1, 1);
            btnRun.Width = 60;
            btnRun.Height = 30;
            btnRun.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.Controls.Add(btnRun);
            btnRun.MouseClick += onHandEye;

        }

        void onHandEye(object sender, MouseEventArgs e)
        {
            //相机标定（去除相机畸变）_ImagesFileName
           //System.System33.CameraCalibration("E:\\calibration_images", 7, 7, 25.0f);
        }

        void StartHandEyeCalibration()
        {

            // 创建一个 List<Point2f> 数据
            List<Point2f> pointsCSharp = new List<Point2f>
        {
            new Point2f(1, 2),
            new Point2f(3, 4),
            new Point2f(5, 6)
            // 可以继续添加更多的点
        };
            VectorOfPoint2f pointsCpp = new VectorOfPoint2f(pointsCSharp);
            //将相机图片的点集和机器人的点集，进行标定
            SystemDll.StartHandEyeCalibration(pointsCpp.CvPtr, pointsCpp.CvPtr);
            //标定完成后，将图片坐标转成机器人坐标
            SystemDll.CameraToRobot_Point(pointsCpp.CvPtr);
            SystemDll.CameraToRobot_Angle(15);

        }

    }
}
