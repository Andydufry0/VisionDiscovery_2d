using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.Nodes_2d.Filter
{
    [STNode("图像处理/形态处理", "")]

    internal class Dilated : MatNodeBase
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
            InitMatNode("膨胀");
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

            Mat dst = new Mat();

            if (mSize % 2 == 0)
            {
                mSize++;
            }

            using (var elementdilated = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(mSize, mSize)))
                Cv2.Dilate(inMatdata, dst, elementdilated);
            EmitAndShow(dst);
        }
    }
}
