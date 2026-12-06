using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Vision_Discovery;
using Vision_Discovery.NodesEdit;

namespace VisionGuard.Notes.FindFit
{
    [STNode("查找拟合/找线", "DistanceTypes \r\n" +
        "1. L1 距离（L1 = 1）特点：曼哈顿距离，对离群点较鲁棒，更关注坐标轴方向距离之和，受离群点影响小于 L2 距离，在有噪声数据中可使拟合更稳定。\r\n" +
        "2. L2 距离（L2 = 2）特点：常见且直观，使数据点到直线垂直距离平方和最小，但对离群点敏感，离群点会显著增大误差。\r\n" +
        "3. C 距离（C = 3）特点：关注坐标轴方向最大偏差，对某方向变化敏感，在特定方向限制或意义的数据中有优势。\r\n" +
        "4. L12 距离（L12 = 4）特点：介于 L1 和 L2 之间，平衡离群点鲁棒性和整体拟合准确性。\r\n" +
        "5. Fair 距离（Fair = 5）特点：对小误差有一定放大，对大误差（离群点）增长慢，可减少离群点对拟合影响。\r\n" +
        "6. Welsch 距离（Welsch = 6）特点：类似 Fair 距离，抑制离群点影响，对小误差点拟合好，大误差增长缓。\r\n" +
        "7. Huber 距离（Huber = 7）特点：混合度量，小误差似 L2，大误差似 L1，兼顾数据主体拟合和离群点处理。\r\n")]

    internal class FitLine : STNode
    {
        private STNodeOption outLine;
        private STNodeOption inPoints;
        private List<OpenCvSharp.Point2f> inPointsdata;
        private CheckBox1 displayCheckBox;

        private DistanceTypes _distanceTypes = DistanceTypes.L12;
        [STNodeProperty("DistanceTypes", "DistanceTypes Style")]
        public DistanceTypes mDistanceTypes
        {
            get { return _distanceTypes; }
            set { _distanceTypes = value; RecomputeIfReady(); }
        }

        public float reps;
        [STNodeProperty("reps", "半径精度：坐标原点到直线的距离")]
        public float _reps
        {
            get { return reps; }
            set
            {
                reps = value;
                RecomputeIfReady();
            }
        }

        private Color _Color1 = Color.SpringGreen;//默认的DescriptorType不支持颜色的显示 需要扩展
        [STNodeProperty("CircleColor", "This is color", DescriptorType = typeof(DescriptorForColor))]
        public Color Color1
        {
            get { return _Color1; }
            set { _Color1 = value; RecomputeIfReady(); }
        }
        private bool DrawMark;
        [STNodeProperty("Draw Line", "Image Display")]
        public bool _DrawMark
        {
            get { return DrawMark; }
            set
            {
                DrawMark = value;
                RecomputeIfReady();
            }
        }

        private int LineThickness;
        [STNodeProperty("Thickness", "Draw Line")]
        public int _thickness
        {
            get { return LineThickness; }
            set
            {
                LineThickness = value;
                RecomputeIfReady();
            }
        }

        private int DropNum;
        [STNodeProperty("DropNum", "DropNum")]
        public int _DropNum
        {
            get { return DropNum; }
            set
            {
                DropNum = value;
                RecomputeIfReady();
            }
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "拟合直线";

            inPoints = this.InputOptions.Add("[P2F]", typeof(List<OpenCvSharp.Point2f>), true);
            outLine= this.OutputOptions.Add("Line", typeof(Line2D), false);
            inPoints.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1();
            this.Controls.Add(displayCheckBox);

            DrawMark = true;
            mDistanceTypes = DistanceTypes.L12;
            reps = 0.01f;
            LineThickness = 2;
            DropNum = 0;
        }
        void op_DataTransfer(object sender, STNodeOptionEventArgs e)
        {
            //判断连线是否是连接状态(建立连线 断开连线 都会触发该事件)
            if (e.Status == ConnectionStatus.Connected)
            {
                if (sender == inPoints)
                {
                    if (e.TargetOption.Data != null)
                    {
                        inPointsdata = (List<OpenCvSharp.Point2f>)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        FitLine_();
                    }
                }
            }
            else
            {
             if (sender == inPoints)
                {
                    inPointsdata = null;
                }
            }

        }

        /// <summary>由拟合结果算出直线的两个可视端点（沿方向向量向两端延伸）。</summary>
        private static void LineEnds(Line2D line, out OpenCvSharp.Point start, out OpenCvSharp.Point end, int length = 10000)
        {
            start = new OpenCvSharp.Point((int)(line.X1 - length * line.Vx), (int)(line.Y1 - length * line.Vy));
            end = new OpenCvSharp.Point((int)(line.X1 + length * line.Vx), (int)(line.Y1 + length * line.Vy));
        }

        private static bool Usable(Mat m) => m != null && !m.IsDisposed && !m.Empty();

        /// <summary>属性（颜色/粗细/Draw Line/DropNum/拟合类型）在运行时被修改后，若已有输入点就立即重算并刷新结果。</summary>
        private void RecomputeIfReady()
        {
            if (inPointsdata != null) FitLine_();
        }

        void FitLine_()
        {
            if (inPointsdata == null || inPointsdata.Count < 2)
            {
                Shared.loglist.AddLog($"{Title}:输入点不足（当前 {inPointsdata?.Count ?? 0} 个，至少需要 2 个）");
                return;
            }

            // inPointsdata 是上游「找点」节点持有的同一个 List 实例，
            // 直接 RemoveAt 会把上游结果一起删掉（表现为每次运行点数越来越少）。这里必须先复制。
            var pts = new List<OpenCvSharp.Point2f>(inPointsdata);

            // 创建小窗专用画布（干净底图）
            var dst = Shared.NewNodeCanvas(null);

            Line2D line = Cv2.FitLine(pts, mDistanceTypes, 0, reps, 0.01);

            if (DropNum > 0 && pts.Count > DropNum)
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
                    if (DrawMark && Usable(Shared.mResultMat))
                        Cv2.DrawMarker(Shared.mResultMat, dropPoint, Scalar.Red, MarkerTypes.Cross, 20, 2);
                    // 同时绘制到小窗画布
                    if (dst != null)
                        Cv2.DrawMarker(dst, dropPoint, Scalar.Red, MarkerTypes.Cross, 20, 2);
                    pts.RemoveAt(idx);
                }
                line = Cv2.FitLine(pts, mDistanceTypes, 0, reps, 0.01);
            }

            outLine.TransferData(line);
            Shared.loglist.AddLog($"{Title}:拟合完成，参与点数 {pts.Count}");

            this.BeginInvoke((Action)(() =>
            {
                try
                {
                    LineEnds(line, out var start, out var end);
                    var color = Shared.ColorToScalar(_Color1);

                    // 把拟合直线画到中央结果画布 mResultMat（供"结果图片"累加展示）
                    if (Usable(Shared.mResultMat))
                        Cv2.Line(Shared.mResultMat, start, end, color, LineThickness);

                    // 同时绘制到小窗画布
                    if (dst != null)
                        Cv2.Line(dst, start, end, color, LineThickness);

                    // 小窗显示单独的画布
                    if (displayCheckBox.Checked && dst != null)
                        DisplayScheduler.SubmitWindow(Title, dst, displayCheckBox.Checked);

                    // 主结果图框（Shared.picbox，即左边"result"结果图片）显示的是累积画布 mResultMat：
                    // 图像源打底、FindPoints 等上游往上加点/标记、本节点在 Draw Line=true 时往上加线。
                    // 因此把"带点又带线"的 mResultMat 刷到结果图片——既保留上游的点，又能在 Draw Line=true 时显示拟合直线。
                    // 显示改走调度器（owner=Title 与图像源底图累积，一次转图带全部累积内容）。
                    if (DrawMark && Usable(Shared.mResultMat))
                    {
                        DisplayScheduler.SubmitResult(Shared.mResultMat, null, Title);
                    }
                }
                catch (Exception ex)
                {
                    Shared.loglist.AddLog($"{Title}:显示异常 {ex.Message}");
                }
                finally
                {
                    // 释放小窗画布
                    if (dst != null && !dst.IsDisposed)
                        dst.Dispose();
                }
            }));
        }


    }
}
