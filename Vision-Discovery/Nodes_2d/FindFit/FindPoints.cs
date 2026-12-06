using OpenCvSharp;
using OpenCvSharp.Flann;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vision_Discovery.NodesEdit;
using static System.Windows.Forms.AxHost;
using ShapeView;
using System.Security.Cryptography;
using System.Net;
using System.Reflection;


namespace Vision_Discovery.Nodes_2d.FindFit
{
    [STNode("查找拟合/找点", "FindPointType：\r\n" +
        "1.GrayType:根据灰度值找点\r\n" +
        "2.SobelType:根据梯度变化找点")]
    internal class FindPoints : STNode
    {
        private STNodeOption inMat;
        private STNodeOption out_Points;
        private STNodeOption out_Line;
        private Mat inMatdata;
        private List<OpenCvSharp.Point2f> points_Out;
        private CheckBox2 displayCheckBox;

        [STNodeProperty("FindPoint Type", "FindPoint Style")]
        public FindPointType findPointType { get; set; }

        [STNodeProperty("Polar", "Threshold Style")]
        public WhiteBlackPolar FindPointsPolar { get; set; }

        private int CaliperNum = 10;
        [STNodeProperty("CaliperNum", "Input Min Caliper Number")]
        public int _CaliperNum
        {
            get { return CaliperNum; }
            set
            {
                CaliperNum = value;
            }
        }

        // ★ 区域参数（圆心 X/Y、宽、高、角度）不再暴露到属性面板。
        //   这几个值只由左下角的 ✎ 旋转框编辑器写入（ctrl_MouseClickRotateRect），
        //   属性和编辑器同时可改会造成"面板里的值覆盖你刚框好的区域"，所以干脆只留一条入口。
        private int CenterX = 200;
        private int CenterY = 200;
        private int CapliperWidth = 200;
        private int CapliperHeight = 100;
        private float Angle = 0.0f;
        private int GrayLevel = 150;
        [STNodeProperty("GrayLevel", "Input GrayLevel")]
        public int _GrayLevel
        {
            get { return GrayLevel; }
            set
            {
                GrayLevel = value;
            }
        }

        private Color _Color1 = Color.SpringGreen;//默认的DescriptorType不支持颜色的显示 需要扩展
        [STNodeProperty("Capliper Color", "This is color", DescriptorType = typeof(NodesEdit.DescriptorForColor))]
        public Color Color1
        {
            get { return _Color1; }
            set { _Color1 = value; }
        }

        private bool DrawMark;
        [STNodeProperty("Draw Caliper", "Image Display")]
        public bool _DrawMark
        {
            get { return DrawMark; }
            set
            {
                DrawMark = value;
            }
        }
        private bool DrawMark1;
        [STNodeProperty("Draw Points", "Image Display")]
        public bool _DrawMark1
        {
            get { return DrawMark1; }
            set
            {
                DrawMark1 = value;
            }
        }

        private int MarkerSize;
        [STNodeProperty("MarkerSize", "Input MarkSize")]
        public int _MarkerSize
        {
            get { return MarkerSize; }
            set
            {
                MarkerSize = value;
            }
        }

        private int Thickness;
        [STNodeProperty("MarkSize", "Input MarkSize")]
        public int _Thickness
        {
            get { return Thickness; }
            set
            {
                Thickness = value;
            }
        }

        // ==================== 拟合直线（合并自"拟合直线"算子）====================
        // 找点拿到一排点之后，多数场景下一步就是"把这些点连成一条线"。
        // 原来要在画布上再拖一个"拟合直线"节点、连一根线，现在勾一下开关就出线。
        // 开关关闭时行为与改造前完全一致：只输出点，Line 端口不送任何数据。

        private bool FitLineOn;
        [STNodeProperty("Fit Line", "勾选=对找到的点做直线拟合，并从 Line 端口输出；不勾=只出点")]
        public bool _FitLineOn
        {
            get { return FitLineOn; }
            set
            {
                FitLineOn = value;
            }
        }

        private DistanceTypes _distanceTypes = DistanceTypes.L12;
        [STNodeProperty("DistanceTypes", "拟合距离类型：L12 兼顾离群点鲁棒性与精度，一般不用改")]
        public DistanceTypes mDistanceTypes
        {
            get { return _distanceTypes; }
            set { _distanceTypes = value; }
        }

        private float Reps = 0.01f;
        [STNodeProperty("reps", "半径精度：坐标原点到拟合直线的距离精度")]
        public float _reps
        {
            get { return Reps; }
            set { Reps = value; }
        }

        private int DropNum;
        [STNodeProperty("DropNum", "剔除离群点个数：按到直线的距离从大到小丢掉这么多个点后再拟合")]
        public int _DropNum
        {
            get { return DropNum; }
            set { DropNum = value; }
        }

        private Color _LineColor = Color.Red;
        [STNodeProperty("Line Color", "拟合直线的颜色", DescriptorType = typeof(NodesEdit.DescriptorForColor))]
        public Color LineColor
        {
            get { return _LineColor; }
            set { _LineColor = value; }
        }

        private int LineThickness = 2;
        [STNodeProperty("Line Thickness", "拟合直线的线宽")]
        public int _LineThickness
        {
            get { return LineThickness; }
            set { LineThickness = value; }
        }

        /// <summary>
        /// 兼容老画布：区域参数（圆心/宽/高/角度）以前是 STNodeProperty，画布文件里
        /// 存着 "_CenterX"、"_CenterY"、"_Width"、"_Height"、"_Angle" 这几个键。
        /// 取消这些属性后基类不再读它们，这里手工接一下，
        /// 保证以前用 ✎ 框好的区域打开后还在，不用重新画。
        /// </summary>
        protected override void OnLoadNode(Dictionary<string, byte[]> dic)
        {
            base.OnLoadNode(dic);
            CenterX = ReadInt(dic, "_CenterX", CenterX);
            CenterY = ReadInt(dic, "_CenterY", CenterY);
            CapliperWidth = ReadInt(dic, "_Width", CapliperWidth);
            CapliperHeight = ReadInt(dic, "_Height", CapliperHeight);
            Angle = ReadFloat(dic, "_Angle", Angle);
        }

        private static int ReadInt(Dictionary<string, byte[]> dic, string key, int def)
        {
            if (dic == null || !dic.ContainsKey(key) || dic[key] == null) return def;
            int v;
            return int.TryParse(Encoding.UTF8.GetString(dic[key]), out v) ? v : def;
        }

        private static float ReadFloat(Dictionary<string, byte[]> dic, string key, float def)
        {
            if (dic == null || !dic.ContainsKey(key) || dic[key] == null) return def;
            float v;
            return float.TryParse(Encoding.UTF8.GetString(dic[key]), out v) ? v : def;
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "找点";

            inMat = this.InputOptions.Add("IN", typeof(Mat), true);
            out_Points = this.OutputOptions.Add("[P2F]", typeof(List<OpenCvSharp.Point2f>), false);
            // 拟合直线端口：只有勾了 Fit Line 才会有数据，不勾就是空的，不影响任何老画布。
            out_Line = this.OutputOptions.Add("Line", typeof(Line2D), false);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox2();
            this.Controls.Add(displayCheckBox);

            var ctrl = new STNodeControl();
            ctrl.Text = "✎";
            ctrl.Location = new System.Drawing.Point(0, 23);
            ctrl.Width = 15;
            ctrl.Height = 15;
            ctrl.Font = new System.Drawing.Font("Segoe UI Symbol", 6.0f);
            this.Controls.Add(ctrl);
            ctrl.MouseClick += new MouseEventHandler(ctrl_MouseClickRotateRect);


            points_Out = new List<OpenCvSharp.Point2f>();
            DrawMark = true;
            DrawMark1 = true;
            MarkerSize = 10;
            Thickness = 1;

            // 拟合默认关闭：保证拖出来的节点行为和以前完全一样，要用再自己勾。
            FitLineOn = false;
            DropNum = 0;
        }
        void ctrl_MouseClickRotateRect(object sender, MouseEventArgs e)        {
            if (inMatdata == null)
            {
                Shared.loglist.AddLog("请登录图片");
                return;
            }
            if (Angle > 180)
            {
                Angle -= 180;
            }
            else
            {
                Angle += 180;
            }
            Image img = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(inMatdata);
            ShapeView.ViewShared.rotaterectdata.X = CenterX;
            ShapeView.ViewShared.rotaterectdata.Y = CenterY;
            ShapeView.ViewShared.rotaterectdata.Width = CapliperWidth;
            ShapeView.ViewShared.rotaterectdata.Height = CapliperHeight;
            ShapeView.ViewShared.rotaterectdata.Angle = Angle;

            ShapeView.ViewShared.CreateShape(ShapeView.Shapes.RotateRect, img);
            if (ShapeView.ViewShared.rotateRect == null) return;
            var rotaterect = ShapeView.ViewShared.rotateRect.GetShape();
            CenterX = (int)rotaterect.X;
            CenterY = (int)rotaterect.Y;
            CapliperWidth = (int)rotaterect.Width;
            CapliperHeight = (int)rotaterect.Height;
            Angle=rotaterect.Angle;

            if (Angle > 180)
            {
                Angle -= 180;
            }
            else
            {
                Angle += 180;
            }

            Shared.nodeGrad.Refresh();
            this.Invalidate();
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
                        FindPoints_();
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
        void FindPoints_()
        {
            if (inMatdata.Empty()) return;

            // 创建小窗专用画布（干净底图）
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



            RotatedRect _rect= new RotatedRect();
            _rect.Center.X = CenterX;
            _rect.Center.Y = CenterY;
            _rect.Size.Width = CapliperWidth;
            _rect.Size.Height = CapliperHeight;
            _rect.Angle = Angle;

            Point2f[] vertices = _rect.Points();

            LineIterator it = null;
            points_Out.Clear();
            for (int i = 0; i < CaliperNum; i++)
            {          
                float t = (float)i / (CaliperNum - 1);
                if (float.IsNaN(t))
                {
                    t = 0.5f;
                }
                OpenCvSharp.Point startPoint =(OpenCvSharp.Point)( vertices[1] * (1 - t) + vertices[2] * t);
                OpenCvSharp.Point endPoint = (OpenCvSharp.Point)(vertices[0] * (1 - t) + vertices[3] * t);
                if (DrawMark)
                {
                    Cv2.ArrowedLine(Shared.mResultMat, startPoint, endPoint, Shared.ColorToScalar(_Color1), 1, LineTypes.Link8, 0, 0.05);
                    // 同时绘制到小窗画布
                    if (dst != null)
                        Cv2.ArrowedLine(dst, startPoint, endPoint, Shared.ColorToScalar(_Color1), 1, LineTypes.Link8, 0, 0.05);
                }
                var resultPoint = new Point2f();
                if (findPointType == FindPointType.GrayType) 
                {
                    //灰度值查找点
                     resultPoint = Shared.FindPointGrayType(grayImage, startPoint, endPoint, FindPointsPolar, GrayLevel);
                }
                else
                {
                    //根据梯度变化查找
                    resultPoint = Shared.FindPointSobelType(grayImage, startPoint, endPoint, GrayLevel);
                }
                if (resultPoint.X >= 0 && resultPoint.Y >= 0)
                {
                    points_Out.Add(resultPoint);
                }

                Shared.DrawRetPoint(Shared.mResultMat, resultPoint, DrawMark1, displayCheckBox.Checked, MarkerSize, Thickness, Scalar.Blue);
                // 同时绘制到小窗画布
                if (dst != null)
                    Shared.DrawRetPoint(dst, resultPoint, DrawMark1, displayCheckBox.Checked, MarkerSize, Thickness, Scalar.Blue);

            }

            // 获取时间差
            DateTime endTime = DateTime.Now;
            TimeSpan duration = endTime - startTime;

            if (points_Out.Count > 0)
            {
                out_Points.TransferData(points_Out);
            }

            // 勾了 Fit Line 才拟合；不勾这里一行都不跑，Line 端口保持空，行为和改造前一模一样
            if (FitLineOn)
            {
                FitLineFromPoints(dst);
            }

            Shared.loglist.AddLog($"{Title}: CaliperNum:{points_Out.Count}[{(int)duration.TotalMilliseconds}ms]");
            
            // 小窗显示单独的画布
            if (dst != null)
            {
                DisplayScheduler.SubmitWindow(Title, dst, displayCheckBox.Checked);
            DisplayScheduler.SubmitResult(Shared.mResultMat, null, Title);
                dst.Dispose();
            }
            }
        }

        /// <summary>
        /// 把本次找到的点拟合成一条直线，画到结果画布与小窗画布上，并从 Line 端口输出。
        /// 算法与独立的"拟合直线"算子完全一致：同一套 Cv2.FitLine / DistanceTypes / reps / DropNum / 绘制参数。
        /// </summary>
        private void FitLineFromPoints(Mat dst)
        {
            if (points_Out == null || points_Out.Count < 2)
            {
                Shared.loglist.AddLog($"{Title}:Fit Line 已勾选，但有效点只有 {points_Out?.Count ?? 0} 个（至少 2 个），本次不拟合");
                return;
            }

            // points_Out 是共享给下游的同一个 List 实例。DropNum 要 RemoveAt，
            // 必须先在副本上操作，否则会把本节点刚找到的点删掉（下游会看到点数莫名变少）。
            var pts = new List<OpenCvSharp.Point2f>(points_Out);

            Line2D line = Cv2.FitLine(pts, mDistanceTypes, 0, Reps, 0.01);

            // 离群点剔除：按到直线的距离从大到小丢掉 DropNum 个，再重新拟合
            if (DropNum > 0 && pts.Count - DropNum >= 2)
            {
                var dis = pts.Select(p => Shared.GetDistance(p, line)).ToList();
                var dropIndices = Enumerable.Range(0, dis.Count)
                                            .OrderByDescending(i => dis[i])
                                            .Take(DropNum)
                                            .OrderByDescending(i => i)   // 从大索引往回删，避免索引错位
                                            .ToList();
                foreach (int idx in dropIndices)
                {
                    var dropPoint = new OpenCvSharp.Point(pts[idx].X, pts[idx].Y);
                    if (Shared.mResultMat != null && !Shared.mResultMat.IsDisposed)
                        Cv2.DrawMarker(Shared.mResultMat, dropPoint, Scalar.Red, MarkerTypes.Cross, 20, 2);
                    if (dst != null)
                        Cv2.DrawMarker(dst, dropPoint, Scalar.Red, MarkerTypes.Cross, 20, 2);
                    pts.RemoveAt(idx);
                }
                line = Cv2.FitLine(pts, mDistanceTypes, 0, Reps, 0.01);
            }

            // 沿方向向量向两端延伸很长，OpenCV 画线时自动裁到图像边界，保证线贯穿整个画面
            var color = Shared.ColorToScalar(_LineColor);
            const int ext = 10000;
            var p1 = new OpenCvSharp.Point((int)(line.X1 - ext * line.Vx), (int)(line.Y1 - ext * line.Vy));
            var p2 = new OpenCvSharp.Point((int)(line.X1 + ext * line.Vx), (int)(line.Y1 + ext * line.Vy));
            if (Shared.mResultMat != null && !Shared.mResultMat.IsDisposed)
                Cv2.Line(Shared.mResultMat, p1, p2, color, LineThickness);
            if (dst != null)
                Cv2.Line(dst, p1, p2, color, LineThickness);

            out_Line.TransferData(line);
            Shared.loglist.AddLog($"{Title}:拟合直线完成，参与点数 {pts.Count}，方向({line.Vx:F4},{line.Vy:F4})");
        }

         void DrawRetPoint(OpenCvSharp.Point2f restultPoint)
        {
            if (DrawMark1)
            {
                Shared.mResultMat.DrawMarker((OpenCvSharp.Point)restultPoint, Scalar.Blue, MarkerTypes.Cross, MarkerSize, Thickness);
            }
        }

    }
}
