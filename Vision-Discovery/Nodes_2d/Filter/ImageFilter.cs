using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Reflection;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.Nodes_2d.Filter
{
    /// <summary>
    /// 统一滤波节点：通过"滤波类型"下拉菜单选择中值、均值、高斯或双边滤波。
    /// 根据选择的类型，属性面板动态显示对应的参数。
    /// </summary>
    [STNode("图像处理/滤波", "")]
    internal class ImageFilter : MatNodeBase, ISTNodePropertyFilter
    {
        // ---- 滤波类型 ----
        private FilterType _filterType = FilterType.Median;
        [STNodeProperty("滤波类型", "选择滤波算法：中值/均值/高斯/双边",
            DescriptorType = typeof(DescriptorForFilterType))]
        public FilterType Type
        {
            get { return _filterType; }
            set
            {
                _filterType = value;
            }
        }

        // ---- 通用参数（中值/均值/高斯共用）----
        private int _kSize = 5;
        [STNodeProperty("kSize", "核大小（奇数），中值/均值/高斯滤波使用")]
        public int KSize
        {
            get { return _kSize; }
            set { _kSize = value; }
        }

        // ---- 双边滤波专用参数 ----
        private int _diameter = 15;
        [STNodeProperty("Diameter", "邻域直径，双边滤波使用")]
        public int Diameter
        {
            get { return _diameter; }
            set { _diameter = value; }
        }

        private double _sigmaColor = 100.0;
        [STNodeProperty("sigmaColor", "颜色空间标准差，双边滤波使用")]
        public double SigmaColor
        {
            get { return _sigmaColor; }
            set { _sigmaColor = value; }
        }

        private double _sigmaSpace = 100.0;
        [STNodeProperty("sigmaSpace", "坐标空间标准差，双边滤波使用")]
        public double SigmaSpace
        {
            get { return _sigmaSpace; }
            set { _sigmaSpace = value; }
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            InitMatNode("滤波");
        }

        protected override void OnData(Mat data)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (inMatdata == null) return;

            Mat dst = new Mat();

            switch (_filterType)
            {
                case FilterType.Median:
                    int medianK = _kSize % 2 == 0 ? _kSize + 1 : _kSize;
                    Cv2.MedianBlur(inMatdata, dst, medianK);
                    break;

                case FilterType.Mean:
                    int meanK = _kSize % 2 == 0 ? _kSize + 1 : _kSize;
                    Cv2.Blur(inMatdata, dst, new Size(meanK, meanK));
                    break;

                case FilterType.Gaussian:
                    int gaussK = _kSize % 2 == 0 ? _kSize + 1 : _kSize;
                    Cv2.GaussianBlur(inMatdata, dst, new Size(gaussK, gaussK), 0);
                    break;

                case FilterType.Bilateral:
                    Cv2.BilateralFilter(inMatdata, dst, _diameter, _sigmaColor, _sigmaSpace);
                    break;
            }

            EmitAndShow(dst);
        }

        // ---- ISTNodePropertyFilter 接口实现：动态控制属性可见性 ----
        public bool IsPropertyVisible(PropertyInfo property)
        {
            if (property == null) return true;

            // kSize 在双边滤波时隐藏
            if (property.Name == "KSize")
                return _filterType != FilterType.Bilateral;

            // 双边专用参数在其他类型时隐藏
            if (property.Name == "Diameter" || property.Name == "SigmaColor" || property.Name == "SigmaSpace")
                return _filterType == FilterType.Bilateral;

            return true;
        }
    }
}
