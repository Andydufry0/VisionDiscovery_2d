using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vision_Discovery.Nodes_2d.FindContour
{
    [STNode("查找拟合/轮廓", "")]
    internal class GetContourArea : STNode
    {
        private List<List<OpenCvSharp.Point>> contours_InPut;
        private STNodeOption in_Controus;
        private STNodeOption out_Num;

        [STNodeProperty("Type", "Choose Max/Min Area")]
        public MaxMin mMaxMinType { get; set; }

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "轮廓面积";

            in_Controus = this.InputOptions.Add("[cnt]", typeof(List<List<OpenCvSharp.Point>>), true);
            out_Num = this.OutputOptions.Add("OUT", typeof(int), false);
            in_Controus.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
        }
        void op_DataTransfer(object sender, STNodeOptionEventArgs e)
        {
            //判断连线是否是连接状态(建立连线 断开连线 都会触发该事件)
            if (e.Status == ConnectionStatus.Connected)
            {
                if (sender == in_Controus)
                {
                    if (e.TargetOption.Data != null)
                    {
                        contours_InPut = (List < List < OpenCvSharp.Point >>)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        if (contours_InPut == null) return;
                        GetContourArea_(contours_InPut, mMaxMinType);
                    }
                }
            }
            else
            {
                if (sender == in_Controus)
                {
                    contours_InPut = null;
                }
            }
        }
        public void GetContourArea_(List<List<OpenCvSharp.Point>> contours_InPut, MaxMin mMaxMinType)
        {
            try
            {
                int area = 0;
                List<OpenCvSharp.Point> orderedContours;
                if (mMaxMinType == MaxMin.Max)
                {
                    orderedContours = contours_InPut.OrderByDescending(r => r.Count).First();
                }
                else
                {
                    orderedContours = contours_InPut.OrderBy(r => r.Count).First();
                }
                OpenCvSharp.Point[] pointsArray = orderedContours.ToArray();
                area = (int)Cv2.ContourArea(pointsArray);

                out_Num.TransferData(area);
                Shared.loglist.AddLog($"{mMaxMinType}:{area}");
            }
            catch (Exception ex)
            {
                Shared.loglist.AddLog($"{Title}:{ex.Message}");
                //throw ex;
            }
        }
    }
}
