using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.Nodes_2d.FindContour
{
    [STNode("查找拟合/轮廓", "")]
    internal class CutContourOutputImg : STNode
    {
        private STNodeOption inMat;
        private STNodeOption inNode;
        private STNodeOption outMat;
        private STNodeOption outMats;
        private Mat inMatdata;
        private List<List<OpenCvSharp.Point>> indata;
        private CheckBox1 displayCheckBox;
        private bool param1, param2;


        [STNodeProperty("PolygonMark", "Mark Style")]
        public MarkTypes mMarkType { get; set; }

        [STNodeProperty("BackGroundColor", "Mark Style")]
        public BackGroundColor mColorType { get; set; }


        public static bool CycleSwitch;
        [STNodeProperty("Switch", "循环标记")]
        public bool _Switch
        {
            get { return CycleSwitch; }
            set
            {
                CycleSwitch = value;
            }
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "截取轮廓";

            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            inNode = this.InputOptions.Add("[cnt]", typeof(List<List<OpenCvSharp.Point>>), true);
            outMat = this.OutputOptions.Add("OUT", typeof(Mat), false);
            outMats = this.OutputOptions.Add("[OUT]", typeof(List<Mat>), false);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            inNode.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1(50, 35, 120, 20);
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
                        param1 = true;
                    }
                }
                else if (sender == inNode)
                {
                    if (e.TargetOption.Data != null)
                    {
                        indata = (List<List<OpenCvSharp.Point>>)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        param2 = true;
                    }
                }

            }
            else
            {
                if (sender == inMat)
                {
                    inMatdata = null;
                }
                else if (sender == inNode)
                {
                    indata = null;
                }
            }

            if (param1 && param2)
            {
                param1 = false;
                param2 = false;
                GetfromContoursrun();
            }

        }
        public void GetfromContoursrun()
        {

            if (indata == null || inMatdata == null) return;
            using (Mat dstImg = Shared.NewNodeCanvas(inMatdata))
            {

            var colorScalar = dstImg.Channels() > 1 ? new Scalar((int)mColorType, (int)mColorType, (int)mColorType) : new Scalar((int)mColorType);

            switch (mMarkType)
            {
                case MarkTypes.Mark:
                    Cv2.FillPoly(dstImg, indata, colorScalar);

                    break;
                case MarkTypes._Mark:
                    try
                    {
                        Mat mask = new Mat(dstImg.Size(), dstImg.Type(), new Scalar(0));
                        Scalar inverseScalar = dstImg.Channels() > 1 ? new Scalar(255, 255, 255) : new Scalar(255);
                        Cv2.FillPoly(mask, indata, inverseScalar);
                        if (mColorType == BackGroundColor.White)
                        {
                            Cv2.BitwiseOr(dstImg, ~mask, dstImg);
                        }
                        else
                        {
                            Cv2.BitwiseAnd(dstImg, mask, dstImg);
                        }
                    }
                    catch (Exception)
                    {

                        throw;
                    }


                    break;
                default:
                    break;
                    Shared.loglist.AddLog($"{Title}:掩膜异常");
            }

            List<Mat> rects = new List<Mat>();
            for (int i = 0; i < indata.Count; i++)
            {
                CycleSwitch = true;

                // 计算外接正矩形
                Rect boundingRect = Cv2.BoundingRect(indata[i].ToArray());
                Mat roiImage = dstImg.SubMat(boundingRect);

                DisplayScheduler.SubmitWindow(Title + $"[{i}]", roiImage, displayCheckBox.Checked);

                if (outMat.ConnectionCount > 0)
                {
                    outMat.TransferData(roiImage);
                    break;
                }
                rects.Add(roiImage);
            }
            if (outMats.ConnectionCount > 0)
            {
                outMats.TransferData(rects);
            }

            //StartProcessing(dstImg);
            DisplayScheduler.SubmitWindow(Title, dstImg, displayCheckBox.Checked);
            }
        }

        private async Task ProcessDataAsync(Mat dstImg)
        {
            for (int i = 0; i < indata.Count; i++)
            {
                CycleSwitch = true;

                // 计算外接正矩形
                Rect boundingRect = Cv2.BoundingRect(indata[i].ToArray());
                Mat roiImage = dstImg.SubMat(boundingRect);

                outMat.TransferData(roiImage);
                DisplayScheduler.SubmitWindow(Title + $"[{i}]", roiImage, displayCheckBox.Checked);

                // 等待 Switch 变为 false（不会阻塞 UI）
                await WaitForSwitchAsync();
            }
        }

        // 异步等待 Switch 变为 false
        private async Task WaitForSwitchAsync()
        {
            while (CycleSwitch)
            {
                Shared.loglist.AddLog("等待循环..");
                await Task.Delay(10);  // 让出 CPU，避免 UI 假死
            }
        }

        // 在合适的地方调用异步方法（例如按钮点击事件）
        private async void StartProcessing(Mat dstImg)
        {
            await ProcessDataAsync(dstImg);
        }

    }
}

