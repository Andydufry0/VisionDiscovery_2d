using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vision_Discovery.NodesEdit;


namespace Vision_Discovery.Distance
{
    [STNode("计算/亚像素")]
    internal class SubPixelPoints : STNode
    {
        private STNodeOption out_SubPoint;
        private STNodeOption in_Points;
        private STNodeOption inMat;
        private Mat inMatdata;
        private List<Point2f> points_InPut;
        bool param_1, param_2;

        private int Iteration;
        [STNodeProperty("maxCount", "最大迭代次数")]
        public int _Iteration
        {
            get { return Iteration; }
            set
            {
                Iteration = value;
            }
        }

        private double Eps;
        [STNodeProperty("Epsilon", "精度")]
        public double _Eps
        {
            get { return Eps; }
            set
            {
                Eps = value;
            }
        }

        private int mSize;
        [STNodeProperty("ksize", "卷积核")]
        public int _Size
        {
            get { return mSize; }
            set
            {
                mSize = value;
            }
        }

        private bool LogListPoints;
        [STNodeProperty("LogListPoints","是否将坐标输出在Log")]
        public bool _LogListPoints
        {
            get { return LogListPoints; }
            set
            {
                LogListPoints = value;
            }
        }
        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "亚像素点集";

            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            in_Points = this.InputOptions.Add("[P2F]", typeof(List<Point2f>), true);
            out_SubPoint = this.OutputOptions.Add("[P2F]", typeof(List<Point2f>), false);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            in_Points.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);

            Iteration = 40;
            Eps = 0.01;
            mSize = 3;
        }
        protected void op_DataTransfer(object sender, STNodeOptionEventArgs e)
        {
            //判断连线是否是连接状态(建立连线 断开连线 都会触发该事件)
            if (e.Status == ConnectionStatus.Connected)
            {
                if (sender == inMat)
                {
                    if (e.TargetOption.Data != null)
                    {
                        inMatdata = (Mat)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        if (inMatdata == null) return;
                        param_1 = true;
                    }
                }
                else if(sender == in_Points) {
                    if(e.TargetOption.Data != null)
                    {
                        points_InPut = (List<Point2f>)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        if (points_InPut == null) return;
                        param_2 = true;
                    }
                }
            }
            else
            {
                if (sender == inMat)
                {
                    inMatdata = null;
                }
                else if (sender == in_Points)
                {
                    points_InPut = null;
                }
            }

            if (param_1 && param_2) {
                param_1 = false;
                param_2 = false;
                GetSubPixel_();
            }
        }
        void GetSubPixel_()
        {
            Mat grayImage = new Mat();
            if (inMatdata.Channels() > 1)
            {
                Cv2.CvtColor(inMatdata, grayImage, ColorConversionCodes.BGR2GRAY);
            }
            else
            {
                grayImage = inMatdata;
            }

            // 亚像素级别精确化参数设置
            OpenCvSharp.Size WinSize = new OpenCvSharp.Size(mSize, mSize);  // 窗口大小，用于计算亚像素级别优化的区域大小
            OpenCvSharp.Size zeroZone = new OpenCvSharp.Size(-1, -1);  // 未使用的区域大小，通常设为(-1, -1)
            TermCriteria criteria = TermCriteria.Both(Iteration, Eps);

            Point2f[] points_ = points_InPut.ToArray();
            // 亚像素级别精确化
            var retpoints = Cv2.CornerSubPix(grayImage,       // 输入图像，灰度图像
                   points_,     // 输入的初始角点位置向量，将被优化为亚像素级别
                   WinSize,     // 窗口大小，用于计算角点位置的区域大小
                   zeroZone,    // 未使用的区域大小，通常设置为(-1, -1)
                   criteria);  // 停止迭代的条件，包括最大迭代次数和最小精度要求

            out_SubPoint.TransferData(new List<Point2f>(retpoints));

            if (LogListPoints)
            {
                for (int i = 0; i < retpoints.Length; i++)
                { 
                    if (i > 100) break;
                    Shared.loglist.AddLog($"{Title}[{i}]：{retpoints[i]}");
                }
            }

        }


    }
}
