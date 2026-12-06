using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.Nodes_2d.Filter
{
    [STNode("图像处理/形态处理", "")]

    internal class WhiteHat : MatNodeBase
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
            InitMatNode("开运算");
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

            Mat dstImg = new Mat();

            if (mSize % 2 == 0)
            {
                mSize++;
            }

            var elementwhiteHat = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(mSize, mSize));
            var openedImage = new Mat();
            Cv2.MorphologyEx(inMatdata, openedImage, MorphTypes.Open, elementwhiteHat);
            Cv2.Subtract(inMatdata, openedImage, dstImg);
            outMat.TransferData(openedImage);

            Shared.loglist.AddLog("开运算完成");
            
            // 创建小窗专用画布
            var displayMat = Shared.NewNodeCanvas(inMatdata);
            if (displayMat != null)
            {
                openedImage.CopyTo(displayMat);
                DisplayScheduler.SubmitWindow(Title, displayMat, displayCheckBox.Checked);
                displayMat.Dispose();
            }
        }
    }
}
