using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.Nodes_2d.Filter
{
    [STNode("图像处理/形态处理", "")]

    internal class BlackHat : MatNodeBase
    {
        private int mSize;
        [STNodeProperty("kSize", "Input Min Graylevel")]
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
            InitMatNode("闭运算");
            mSize = 5;
        }

        protected override void OnData(Mat data)
        {
            mBlur();
        }

        public void mBlur()
        {
            if (inMatdata == null)
                return;

            if (mSize % 2 == 0)
            {
                mSize++;
            }
            Mat dstImg = new Mat();
            var elementblackHat = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(mSize, mSize));
            var closedImage = new Mat();
            Cv2.MorphologyEx(inMatdata, closedImage, MorphTypes.Close, elementblackHat);
            Cv2.Subtract(closedImage, inMatdata, dstImg);
            outMat.TransferData(closedImage);
            Shared.loglist.AddLog($"{Title}:闭运算完成");
            
            // 创建小窗专用画布
            var displayMat = Shared.NewNodeCanvas(inMatdata);
            if (displayMat != null)
            {
                closedImage.CopyTo(displayMat);
                DisplayScheduler.SubmitWindow(Title, displayMat, displayCheckBox.Checked);
                displayMat.Dispose();
            }
        }
    }
}
