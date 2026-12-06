using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.Nodes_2d.Calibration
{
    [STNode("视觉引导", "获取角点")]
    internal class GetCorners :STNode
    {
        private STNodeOption inMat;
        private STNodeOption outPoints;
        private Mat inMatdata;
        private CheckBox1 displayCheckBox;

        //chessboard
        private int ChessBoardWidth = 11;
        [STNodeProperty("ChessBoardWidth", "棋盘格尺寸")]
        public int _ChessBoardWidth
        {
            get { return ChessBoardWidth; }
            set
            {
                ChessBoardWidth = value;
            }
        }

        private int ChessBoardHeight = 8;
        [STNodeProperty("ChessBoardHeight", "棋盘格尺寸")]
        public int _ChessBoardHeight
        {
            get { return ChessBoardHeight; }
            set
            {
                ChessBoardHeight = value;
            }
        }

        private bool LogListConners;
        [STNodeProperty("LogListConners", "是否将坐标输出在Log")]
        public bool _LogListConners
        {
            get { return LogListConners; }
            set
            {
                LogListConners = value;
            }
        }
        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "获取角点";

            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            outPoints = this.OutputOptions.Add("OUT", typeof(List<OpenCvSharp.Point2f>), false);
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
                        GetCornersrun();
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

        public void GetCornersrun()
        {
            if (inMatdata == null || ChessBoardWidth <= 0 || ChessBoardHeight <= 0) 
                return;

            Size patternSize = new Size(ChessBoardWidth, ChessBoardHeight); // 例如，棋盘格内部有 9x6 个角点
            // 3. 检测角点
            Point2f[] corners;
            bool found = Cv2.FindChessboardCorners(inMatdata, patternSize, out corners);

            if (found)
            {
                // 使用 List<T> 构造函数将数组转换为列表
                List<Point2f> cornersList = new List<Point2f>(corners);
                outPoints.TransferData(cornersList);

                // 5. 绘制角点
                if (displayCheckBox.Checked) {
                    using (var dst = Shared.NewNodeCanvas(inMatdata))
                    {
                        Cv2.DrawChessboardCorners(dst, patternSize, corners, found);
                        DisplayScheduler.SubmitWindow(Title, dst, displayCheckBox.Checked);
                    }
                }
                if (LogListConners)
                {
                    for (int i = 0; i < cornersList.Count; i++)
                    {
                        Shared.loglist.AddLog($"{Title}:{i}: ({cornersList[i].X}, {cornersList[i].Y})");
                    }
                }

            }
            else
            {
                Shared.loglist.AddLog($"{Title}:未检测到棋盘格角点");
            }



        }
    }
}
