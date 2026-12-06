using OpenCvSharp;
using OpenCvSharp.XImgProc;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.FindFit
{
    [STNode("")]
    internal class TrajectoryDetection : STNode
    {
        private STNodeOption inMat;
        private Mat inMatdata;
        private CheckBox1 displayCheckBox;
        private TrajectoryEditorForm _editorForm;

        // 缓存的中线点集（由编辑器计算并保存）
        private List<OpenCvSharp.Point> _cachedMiddleLine;

        // 持久化的中线数据（用于保存/加载）
        private string _savedMiddleLineData = "";

        // ==================== 中线参数（传给编辑器） ====================
        private bool shapeClosed = true;
        [STNodeProperty("图形封闭", "图形是否封闭")]
        public bool _ShapeClosed
        {
            get { return shapeClosed; }
            set { shapeClosed = value; }
        }

        [STNodeProperty("骨架算法", "骨架提取算法类型")]
        public ThinningTypes thinningTypes { get; set; }

        [STNodeProperty("二值化方式", "二值化阈值类型")]
        public ThresholdTypes threshType { get; set; }

        private int grayLevel = 150;
        [STNodeProperty("灰度阈值", "二值化灰度阈值")]
        public int _GrayLevel
        {
            get { return grayLevel; }
            set { grayLevel = value; }
        }

        private int frontCutSize;
        [STNodeProperty("前端裁剪", "前端裁剪点数")]
        public int _FrontCutSize
        {
            get { return frontCutSize; }
            set { frontCutSize = value; }
        }

        private int backCutSize;
        [STNodeProperty("后端裁剪", "后端裁剪点数")]
        public int _BackCutSize
        {
            get { return backCutSize; }
            set { backCutSize = value; }
        }

        // ==================== 轨迹检测参数 ====================
        [STNodeProperty("检测方式", "边缘点检测方式（灰度/梯度）")]
        public FindPointType findTraPointType { get; set; }

        [STNodeProperty("搜索方向", "卡尺搜索方向（外到内/内到外）")]
        public InSideOutSizePolar FindGlueInSideOutSizePolar { get; set; }

        [STNodeProperty("极性", "黑白极性（白到黑/黑到白）")]
        public WhiteBlackPolar FindTralPolar { get; set; }

        private int stepSize = 5;
        [STNodeProperty("滑动步长", "沿中线滑动的步长（像素）")]
        public int _StepSize
        {
            get { return stepSize; }
            set { stepSize = value; }
        }

        private int dirSize = 20;
        [STNodeProperty("法向距离", "法线方向采样距离")]
        public int _DirSize
        {
            get { return dirSize; }
            set { dirSize = value; }
        }

        private int caliperLength = 50;
        [STNodeProperty("卡尺长度", "卡尺半长（像素）")]
        public int _CaliperLength
        {
            get { return caliperLength; }
            set { caliperLength = value; }
        }

        private int minDist;
        [STNodeProperty("最小宽度", "最小宽度过滤")]
        public int _MinDist
        {
            get { return minDist; }
            set { minDist = value; }
        }

        private int maxDist;
        [STNodeProperty("最大宽度", "最大宽度过滤")]
        public int _MaxDist
        {
            get { return maxDist; }
            set { maxDist = value; }
        }

        // ==================== 绘制参数 ====================
        private Color _Color1 = Color.SpringGreen;
        [STNodeProperty("卡尺颜色", "卡尺/方向线颜色", DescriptorType = typeof(DescriptorForColor))]
        public Color Color1
        {
            get { return _Color1; }
            set { _Color1 = value; }
        }

        private bool drawPoint = true;
        [STNodeProperty("显示边缘点", "是否绘制检测到的边缘点")]
        public bool _DrawPoint
        {
            get { return drawPoint; }
            set { drawPoint = value; }
        }

        private bool drawCaliper;
        [STNodeProperty("显示卡尺", "是否绘制卡尺线")]
        public bool _DrawCaliper
        {
            get { return drawCaliper; }
            set { drawCaliper = value; }
        }

        private bool drawDirLine;
        [STNodeProperty("显示方向线", "是否绘制法线方向线")]
        public bool _DrawDirLine
        {
            get { return drawDirLine; }
            set { drawDirLine = value; }
        }

        private bool drawMiddleLine;
        [STNodeProperty("显示中线", "是否将中线绘制到结果图片上")]
        public bool _DrawMiddleLine
        {
            get { return drawMiddleLine; }
            set { drawMiddleLine = value; }
        }

        private int markerSize = 5;
        [STNodeProperty("标记大小", "边缘点标记大小")]
        public int _MarkerSize
        {
            get { return markerSize; }
            set { markerSize = value; }
        }

        private int thickness = 1;
        [STNodeProperty("标记粗细", "边缘点标记线条粗细")]
        public int _Thickness
        {
            get { return thickness; }
            set { thickness = value; }
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "轨迹检测";

            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1();
            this.Controls.Add(displayCheckBox);

            FindTralPolar = WhiteBlackPolar.BlackToWhite;

            // 左下角铅笔按钮：打开中线编辑器
            var ctrl = new STNodeControl();
            ctrl.Text = "✎";
            ctrl.Location = new System.Drawing.Point(0, 23);
            ctrl.Width = 15;
            ctrl.Height = 15;
            ctrl.Font = new System.Drawing.Font("Segoe UI Symbol", 6.0f);
            this.Controls.Add(ctrl);
            ctrl.MouseClick += new MouseEventHandler(ctrl_MouseClickEdit);
        }

        // ==================== 持久化：保存/加载中线数据 ====================

        protected override void OnSaveNode(Dictionary<string, byte[]> dic)
        {
            base.OnSaveNode(dic);
            // 把中线点集序列化为字符串保存
            if (_cachedMiddleLine != null && _cachedMiddleLine.Count > 0)
            {
                var sb = new StringBuilder();
                foreach (var pt in _cachedMiddleLine)
                {
                    sb.Append(pt.X).Append(",").Append(pt.Y).Append(";");
                }
                _savedMiddleLineData = sb.ToString();
            }
            dic.Add("MiddleLineData", Encoding.UTF8.GetBytes(_savedMiddleLineData ?? ""));
        }

        protected override void OnLoadNode(Dictionary<string, byte[]> dic)
        {
            base.OnLoadNode(dic);
            if (dic.TryGetValue("MiddleLineData", out byte[] data))
            {
                _savedMiddleLineData = Encoding.UTF8.GetString(data);
                _cachedMiddleLine = DeserializePoints(_savedMiddleLineData);
            }
        }

        /// <summary>
        /// 从 "x1,y1;x2,y2;..." 格式的字符串反序列化点集。
        /// </summary>
        private static List<OpenCvSharp.Point> DeserializePoints(string s)
        {
            if (string.IsNullOrEmpty(s)) return null;
            var list = new List<OpenCvSharp.Point>();
            var pairs = s.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var pair in pairs)
            {
                var xy = pair.Split(',');
                if (xy.Length == 2 && int.TryParse(xy[0].Trim(), out int x) && int.TryParse(xy[1].Trim(), out int y))
                {
                    list.Add(new OpenCvSharp.Point(x, y));
                }
            }
            return list.Count > 0 ? list : null;
        }

        // 左下角 ✎：打开中线编辑器
        void ctrl_MouseClickEdit(object sender, MouseEventArgs e)
        {
            if (_editorForm == null || _editorForm.IsDisposed)
            {
                _editorForm = new TrajectoryEditorForm();
                _editorForm.GetCurrentImage = () => inMatdata;
            }

            // 同步中线参数到编辑器
            _editorForm.ShapeClosed = shapeClosed;
            _editorForm.ThinningType = thinningTypes;
            _editorForm.ThresholdType = threshType;
            _editorForm.GrayLevel = grayLevel;
            _editorForm.FrontCutSize = frontCutSize;
            _editorForm.BackCutSize = backCutSize;

            if (_editorForm.Visible)
                _editorForm.BringToFront();
            else
                _editorForm.Show();
        }

        void op_DataTransfer(object sender, STNodeOptionEventArgs e)
        {
            if (e.Status == ConnectionStatus.Connected)
            {
                if (sender == inMat && e.TargetOption.Data != null)
                {
                    inMatdata = (Mat)e.TargetOption.Data;
                    RunTrajectoryDetection();
                }
            }
            else
            {
                if (sender == inMat) inMatdata = null;
            }
        }

        void RunTrajectoryDetection()
        {
            if (inMatdata == null || inMatdata.Empty()) return;

            // 从编辑器获取缓存的中线
            if (_editorForm != null && _editorForm.MiddleLinePoints != null && _editorForm.MiddleLinePoints.Count > 0)
            {
                _cachedMiddleLine = _editorForm.MiddleLinePoints;
            }

            if (_cachedMiddleLine == null || _cachedMiddleLine.Count < 1)
            {
                Shared.loglist.AddLog($"{Title}:未找到缓存中线，请先点 ✎ 打开编辑器计算中线");
                return;
            }

            FindTral(_cachedMiddleLine);
        }

        void FindTral(List<OpenCvSharp.Point> contourPoints)
        {
            using (var dst = Shared.NewNodeCanvas(inMatdata))
            {
                DateTime startTime = DateTime.Now;

                Mat grayImage = new Mat();
                if (inMatdata.Channels() > 1)
                {
                    Cv2.CvtColor(inMatdata, grayImage, ColorConversionCodes.BGR2GRAY);
                }
                else
                {
                    grayImage = inMatdata;
                }

                bool contourClosed = false;
                var distclosed = Shared.GetDistance(contourPoints[0], contourPoints[contourPoints.Count - 1]);
                if (distclosed < 5)
                {
                    contourClosed = true;
                    Shared.loglist.AddLog("封闭轮廓");
                }

                var sortedist = new SortedSet<double>();
                if (stepSize < 1) return;

                for (int i = 0; i < contourPoints.Count; i += stepSize)
                {
                    OpenCvSharp.Point currentPoint = contourPoints[i];
                    var point_L = new OpenCvSharp.Point();
                    var point_R = new OpenCvSharp.Point();

                    if (contourClosed)
                    {
                        point_L = (i - dirSize >= 0) ? contourPoints[i - dirSize] : contourPoints[contourPoints.Count - dirSize - 1];
                        point_R = (i + dirSize > contourPoints.Count - 1) ? contourPoints[i + dirSize - contourPoints.Count] : contourPoints[i + dirSize];
                    }
                    else
                    {
                        point_L = (i - dirSize > 0) ? contourPoints[i - dirSize] : contourPoints[0];
                        point_R = (i + dirSize > contourPoints.Count - 1) ? contourPoints[i + dirSize - contourPoints.Count] : contourPoints[contourPoints.Count - 1];
                    }

                    // 计算角度
                    double angleDeg = Math.Atan2(point_R.Y - point_L.Y, point_R.X - point_L.X) + Math.PI / 2;
                    double deltaX = caliperLength / 2 * Math.Cos(angleDeg);
                    double deltaY = caliperLength / 2 * Math.Sin(angleDeg);

                    var startPoint = new OpenCvSharp.Point((float)(currentPoint.X - deltaX), (float)(currentPoint.Y - deltaY));
                    var endPoint = new OpenCvSharp.Point((float)(currentPoint.X + deltaX), (float)(currentPoint.Y + deltaY));

                    var resultPoint_1 = new Point2f();
                    var resultPoint_2 = new Point2f();

                    if (FindGlueInSideOutSizePolar == InSideOutSizePolar.OutSideToInSide)
                    {
                        if (findTraPointType == FindPointType.GrayType)
                        {
                            resultPoint_1 = Shared.FindPointGrayType(grayImage, startPoint, endPoint, FindTralPolar, grayLevel);
                            resultPoint_2 = Shared.FindPointGrayType(grayImage, endPoint, startPoint, FindTralPolar, grayLevel);
                        }
                        else
                        {
                            resultPoint_1 = Shared.FindPointSobelType(grayImage, startPoint, endPoint, grayLevel);
                            resultPoint_2 = Shared.FindPointSobelType(grayImage, endPoint, startPoint, grayLevel);
                        }
                    }
                    else
                    {
                        if (findTraPointType == FindPointType.GrayType)
                        {
                            resultPoint_2 = Shared.FindPointGrayType(grayImage, currentPoint, startPoint, FindTralPolar, grayLevel);
                            resultPoint_1 = Shared.FindPointGrayType(grayImage, currentPoint, endPoint, FindTralPolar, grayLevel);
                        }
                        else
                        {
                            resultPoint_2 = Shared.FindPointSobelType(grayImage, currentPoint, startPoint, grayLevel);
                            resultPoint_1 = Shared.FindPointSobelType(grayImage, currentPoint, endPoint, grayLevel);
                        }
                    }

                    if (resultPoint_1.X >= 0 && resultPoint_1.Y >= 0 && resultPoint_2.X >= 0 && resultPoint_2.Y >= 0)
                    {
                        var dist = Shared.GetDistance(resultPoint_1, resultPoint_2);
                        sortedist.Add(dist);
                        if (dist > minDist && dist < maxDist)
                        {
                            DrawRetPoint(resultPoint_1, Scalar.Blue);
                            DrawRetPoint(resultPoint_2, Scalar.Blue);
                        }
                        else
                        {
                            DrawRetPoint(resultPoint_1, Scalar.Red);
                            DrawRetPoint(resultPoint_2, Scalar.Red);
                        }
                    }

                    if (drawCaliper)
                    {
                        Cv2.Line(Shared.mResultMat, startPoint, endPoint, Shared.ColorToScalar(_Color1), 1, LineTypes.Link8);
                    }

                    if (drawDirLine)
                    {
                        Cv2.Line(Shared.mResultMat, point_L, point_R, Shared.ColorToScalar(_Color1), 1, LineTypes.Link8);
                    }
                }

                DateTime endTime = DateTime.Now;
                TimeSpan duration = endTime - startTime;
                Shared.loglist.AddLog($"{Title}:Num:{(int)(contourPoints.Count / stepSize)}[{(int)duration.TotalMilliseconds}ms]");

                if (sortedist.Count > 0)
                {
                    Shared.loglist.AddLog($"{Title}:Max:{sortedist.Max.ToString("F3")} Min:{sortedist.Min.ToString("F3")}");
                }

                // 绘制中线到结果图片
                if (drawMiddleLine && contourPoints.Count > 1)
                {
                    Cv2.Polylines(Shared.mResultMat, new[] { contourPoints }, false, Shared.ColorToScalar(Color.Yellow), 2, LineTypes.Link8);
                }

                DisplayScheduler.SubmitWindow(Title, dst, displayCheckBox.Checked);
                DisplayScheduler.SubmitResult(Shared.mResultMat, null, Title);
            }
        }

        private void DrawRetPoint(OpenCvSharp.Point2f restultPoint, Scalar mcolcor)
        {
            if (drawPoint)
            {
                Shared.mResultMat.DrawMarker((OpenCvSharp.Point)restultPoint, mcolcor, MarkerTypes.Cross, markerSize, thickness);
            }
        }
    }
}
