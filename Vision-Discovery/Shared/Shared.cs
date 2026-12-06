using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using Vision_Discovery.BaseControl;

namespace Vision_Discovery
{
    public static class Shared
    {
        public static PicBox picbox;
        public static UserControl_LogList loglist;
        public static Mat ImgScr;
        public static Mat mResultMat;
        /// <summary>
        /// 图像源维护的"干净的底图"：ROI 裁剪后、<b>不含任何节点的绘制内容</b>
        /// （直接别名到源图本身，所以零拷贝；可能是 1 通道灰度，也可能是 3 通道彩色）。
        /// 各节点小窗以它为底图再画自己的内容，这样小窗不会混入上游绘制。
        /// <para>需要彩色画布时用 <see cref="NewNodeCanvas"/>，它会按通道数决定是否转彩色。</para>
        /// </summary>
        public static Mat mResultClean;
        /// <summary>
        /// 结果窗口（右下角 "result"）与右上角图框（<see cref="picbox"/>）当前共享的那一张 Bitmap：
        /// 同一张图只做一次 Mat→Bitmap，两个显示目标复用同一实例（第二个目标不再单独转一次）。
        /// <para>单一所有者模型：只有 <see cref="ShowImageOnMainViewCore"/> 换图时才统一释放旧的，
        /// 其余任何路径都不允许释放它（用 <see cref="IsSharedResult"/> 判断）——
        /// 否则另一个还在显示它的目标就会拿到已释放的图（绘制时崩溃）。</para>
        /// </summary>
        private static Bitmap _sharedResultBmp;

        /// <summary>判断一张图是不是当前两个显示目标共享的结果图（共享图一律不许在别处释放）。</summary>
        private static bool IsSharedResult(Image img)
        {
            return img != null && ReferenceEquals(img, _sharedResultBmp);
        }
        public static Mat ImgTempScr;
        public static Mat mResultTemp;
        public static STNodeEditor nodeEditor;
        public static SplitContainer splitContainer;
        public static STNodePropertyGrid nodeGrad;
        public static System.Windows.Forms.TextBox textBoxInput;

        //--------------2d/3d模式切换------------------------------------------------------
        private static bool _visionType = true; // 用私有字段存储值，防止外部直接修改

        // 定义事件，当值变化时触发
        public static event Action<bool> OnFlagChanged;

        // 公开属性，确保通过它来修改值
        public static bool VisionType
        {
            get { return _visionType; }
            set
            {
                if (_visionType != value) // 只有值变化时才触发
                {
                    _visionType = value;
                    OnFlagChanged?.Invoke(_visionType); // 触发事件
                }
            }
        }






        //------------------------------------------------------------------------------------------




        /// <summary>
        /// 创建节点小窗的绘制画布：<b>彩色（3 通道）</b>。
        /// <para>
        /// 优先用图像源维护的干净底图 <see cref="mResultClean"/>
        /// （源图 → ROI 裁剪，不含任何节点绘制）；尺寸与 <paramref name="sizeRef"/> 不一致时
        /// （如下游输入被下采样过），退化为把 <paramref name="sizeRef"/>（或 <see cref="ImgScr"/>）转成 3 通道彩色。
        /// </para>
        /// <para>
        /// 为什么需要它：直接 Clone 输入图会得到 1 通道灰度画布，节点画上去的彩色
        /// 线/点会被压成灰度，小窗显示成"黑白图"。用彩色结果图做底图即可正常显示彩色标记。
        /// 返回的 Mat 由调用方负责释放。
        /// </para>
        /// <para>
        /// 性能：底图是灰度时走 GRAY2BGR 一次转换（5MP 约 1.5ms），比"Clone 整幅 + 再转一次"
        /// 省一次整幅内存分配（5MP 三通道 Clone 实测 8ms 级，主要是分配+缺页）。
        /// </para>
        /// </summary>
        public static Mat NewNodeCanvas(Mat sizeRef = null)
        {
            // 1) 干净的底图（图像源每次出图时维护，是源图的别名）
            if (mResultClean != null && !mResultClean.IsDisposed && !mResultClean.Empty())
            {
                if (sizeRef == null || sizeRef.IsDisposed || sizeRef.Empty() ||
                    sizeRef.Size() == mResultClean.Size())
                {
                    if (mResultClean.Channels() == 1)
                    {
                        var m3 = new Mat();
                        try { Cv2.CvtColor(mResultClean, m3, ColorConversionCodes.GRAY2BGR); return m3; }
                        catch { try { m3.Dispose(); } catch { } return null; }
                    }
                    return mResultClean.Clone();
                }
            }

            // 2) 退化：把参考图（节点输入）或下游输出图转成 3 通道彩色
            Mat src = (sizeRef != null && !sizeRef.IsDisposed && !sizeRef.Empty()) ? sizeRef : ImgScr;
            if (src == null || src.IsDisposed || src.Empty()) return null;

            var m = new Mat();
            try
            {
                if (src.Channels() == 1) Cv2.CvtColor(src, m, ColorConversionCodes.GRAY2BGR);
                else src.CopyTo(m);
            }
            catch
            {
                try { m.Dispose(); } catch { }
                return null;
            }
            return m;
        }

        public static void CreatNodeWindow(string Title, Mat img, bool display = true)
        {
            if (splitContainer == null || splitContainer.Panel2 == null) return;

            // 先把 Mat 转成 Bitmap（必须在调用线程同步完成）：
            // 节点传进来的往往是自己的临时画布（方法结束就释放、下一帧还会复用），
            // 若等 BeginInvoke 到 UI 线程再读 Mat，可能读到已释放/已被覆盖的数据。
            Bitmap bmp = null;
            if (display && img != null && !img.IsDisposed && !img.Empty())
            {
                try { bmp = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(img); }
                catch { return; }
            }

            // 跨线程安全（相机回调等非 UI 线程会走到这里）——此时只传 Bitmap，不碰 Mat
            if (splitContainer.Panel2.InvokeRequired)
            {
                try { splitContainer.Panel2.BeginInvoke((Action)(() => ShowNodeWindow(Title, bmp, display))); }
                catch { try { bmp?.Dispose(); } catch { } }
                return;
            }

            ShowNodeWindow(Title, bmp, display);
        }

        /// <summary>
        /// 用【已经转好的 Bitmap】显示节点结果窗口：不再做 Mat→Bitmap 转换。
        /// 供"先转一次 Bitmap、再用 GDI+ 直接在 Bitmap 上画框"的路径使用，
        /// 比"先 Clone 一整张 Mat → Polylines → 再转 Bitmap"少一遍全图拷贝。
        /// </summary>
        public static void CreatNodeWindow(string Title, Bitmap bmp, bool display = true)
        {
            if (splitContainer == null || splitContainer.Panel2 == null) return;

            if (splitContainer.Panel2.InvokeRequired)
            {
                try { splitContainer.Panel2.BeginInvoke((Action)(() => ShowNodeWindow(Title, bmp, display))); }
                catch { try { bmp?.Dispose(); } catch { } }
                return;
            }

            ShowNodeWindow(Title, bmp, display);
        }

        /// <summary>
        /// 在 UI 线程上完成节点小窗的查找/创建/换图/销毁。
        /// <para>bmp 已由调用方转成 Bitmap（Mat→Bitmap 可能在后台线程完成），这里只操作控件，不读 Mat。</para>
        /// </summary>
        internal static void ShowNodeWindow(string Title, Bitmap bmp, bool display)
        {
            if (splitContainer == null || splitContainer.Panel2 == null)
            {
                try { bmp?.Dispose(); } catch { }
                return;
            }

            // 先找同名窗口（连续运行时必须复用/销毁，绝不允许累积）
            PicBox_Node exist = null;
            foreach (Control c in splitContainer.Panel2.Controls)
            {
                if (c is PicBox_Node gb && gb.Text == Title) { exist = gb; break; }
            }

            // 取消勾选显示框：立刻移除同名窗口并彻底释放其中的 Bitmap
            if (!display)
            {
                if (exist != null)
                {
                    splitContainer.Panel2.Controls.Remove(exist);
                    DisposeControlTree(exist);
                }
                try { bmp?.Dispose(); } catch { }
                return;
            }

            // 图无效时保留旧窗口不动（只有成功运行才刷新）
            if (bmp == null) return;

            if (exist != null)
            {
                // 同名窗口已存在：原地换图——释放旧 Bitmap 再换新，
                // 窗口不重建（排序稳定、不闪烁）、内存零累积
                var old = exist.picboxNode.Image;
                exist.picboxNode.Image = bmp;
                // 共享图（result 窗口与右上角图框共用的那张）不在此处释放：
                // 它由 ShowImageOnMainViewCore 单点换图时统一释放，这里释放会让另一个目标拿到死图
                if (old != null && !ReferenceEquals(old, bmp) && !IsSharedResult(old))
                {
                    try { old.Dispose(); } catch { }
                }
                return;
            }

            PicBox_Node picNode = new PicBox_Node(Title);
            picNode.picboxNode.Image = bmp;

            // "result" 窗口始终排在最左边，其他窗口添加到末尾
            splitContainer.Panel2.Controls.Add(picNode);
            if (Title == "result") picNode.BringToFront(); // 让 result 窗口显示在最前面（最左边）
            picNode.picboxNode.sendPicBoxImage += HandleImageReady;
        }

        /// <summary>
        /// Test 之前调用：按"节点自己的 Disp 勾选框"重新对齐小窗面板。
        /// <para>
        /// 【为什么不能直接 Panel2.Controls.Clear()】<br/>
        /// 那个面板是所有节点小窗的容器。整块清空会把窗口连同图片一起抹掉，
        /// 而本次运行只有"真正产出了结果"的节点才会重新 SubmitWindow 建窗——
        /// 于是 ①Disp 没勾的节点、②这次没算出结果的节点、③异常中断后没跑到的下游节点，
        /// 窗口就永久消失了（现象就是点一下 Test，小窗里的图全没了）。
        /// </para>
        /// <para>
        /// 【为什么这里要主动查 Disp 状态】<br/>
        /// 取消 Disp 后"窗口应该消失"原先是靠节点自己调
        /// <c>SubmitWindow(Title, dst, displayCheckBox.Checked)</c> 传 false 来实现的，
        /// 但很多节点把这次调用写在了 <c>if (displayCheckBox.Checked)</c> 里面
        /// （如 GetCorners / AveragePoint / PointPointAngle / PointsLineDistance…），
        /// 取消勾选后**一个请求都不发**，窗口自然没人删。所以这里统一按节点状态判定，
        /// 不依赖各节点有没有记得发"隐藏"请求。
        /// </para>
        /// <para>
        /// 规则：<br/>
        /// · 窗口名 == 某节点 Title（或 "Title[0]" 这种从属小窗）且该节点 Disp 未勾 → 移除；<br/>
        /// · 其余窗口（result、节点已算出结果的、找不到归属的）→ 原样保留，不误删。
        /// </para>
        /// </summary>
        public static void PruneNodeWindows()
        {
            if (splitContainer == null || splitContainer.Panel2 == null) return;
            Control panel = splitContainer.Panel2;

            // 节点标题 -> 是否要显示小窗
            var disp = new Dictionary<string, bool>(StringComparer.Ordinal);
            if (nodeEditor != null)
            {
                foreach (STNode n in nodeEditor.Nodes)
                {
                    if (n == null || string.IsNullOrEmpty(n.Title)) continue;
                    disp[n.Title] = NodeDispChecked(n);
                }
            }
            if (disp.Count == 0) return;

            // 倒序遍历：移除控件时索引会前移
            for (int i = panel.Controls.Count - 1; i >= 0; i--)
            {
                Control c = panel.Controls[i];
                if (!(c is PicBox_Node gb)) continue;

                string title = gb.Text ?? string.Empty;
                if (title == "result") continue;          // 结果窗永远保留

                // 找归属节点：标题完全相同，或 "Title[0]"/"Title[1]" 这类从属小窗
                string owner = null;
                if (disp.ContainsKey(title)) owner = title;
                else
                {
                    int b = title.LastIndexOf('[');
                    if (b > 0 && title.EndsWith("]"))
                    {
                        string head = title.Substring(0, b);
                        if (disp.ContainsKey(head)) owner = head;
                    }
                }

                if (owner != null && !disp[owner])
                {
                    panel.Controls.Remove(c);
                    DisposeControlTree(gb);
                }
            }
        }

        /// <summary>读节点上那个 Disp 勾选框的当前状态；节点没有勾选框（如图像源）视为"要显示"。</summary>
        /// <remarks>
        /// STNode.Controls 是 protected，外部拿不到；这里反射读它的私有字段 _Controls
        /// （ST.Library.UI 是随工程一起编译的源码，字段名固定）。读不到时按"要显示"处理，
        /// 宁可多留一个窗口，也不能误删。
        /// </remarks>
        public static bool NodeDispChecked(STNode node)
        {
            if (node == null) return true;
            try
            {
                if (_stNodeControls == null) return true;
                var col = _stNodeControls.GetValue(node) as System.Collections.IEnumerable;
                if (col == null) return true;

                foreach (object o in col)
                {
                    if (o is NodesEdit.NodeCheckBox cb) return cb.Checked;
                }
            }
            catch { }
            return true;
        }

        private static readonly System.Reflection.FieldInfo _stNodeControls =
            typeof(STNode).GetField("_Controls",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

        /// <summary>节点被删除时调用：移除它留下的小窗（含 "Title[0]" 这类从属窗口）。</summary>
        public static void RemoveNodeWindows(STNode node)
        {
            if (node == null || string.IsNullOrEmpty(node.Title)) return;
            if (splitContainer == null || splitContainer.Panel2 == null) return;
            Control panel = splitContainer.Panel2;

            string t = node.Title;
            for (int i = panel.Controls.Count - 1; i >= 0; i--)
            {
                Control c = panel.Controls[i];
                if (!(c is PicBox_Node gb)) continue;

                string title = gb.Text ?? string.Empty;
                if (title == t ||
                    (title.Length > t.Length && title.StartsWith(t, StringComparison.Ordinal) && title[t.Length] == '['))
                {
                    panel.Controls.Remove(c);
                    DisposeControlTree(gb);
                }
            }
        }

        /// <summary>递归释放控件树中的图片资源，避免 Bitmap 泄漏。</summary>
        public static void DisposeControlTree(Control control)
        {
            if (control == null) return;
            foreach (Control child in control.Controls)
            {
                DisposeControlTree(child);
            }
            if (control is PictureBox pb && pb.Image != null && !IsSharedResult(pb.Image))
            {
                var old = pb.Image;
                pb.Image = null;
                old.Dispose();
            }
            control.Dispose();
        }

        private static void HandleImageReady(Image bitmap)
        {
            if (bitmap == null || picbox == null)
            {
                try { bitmap?.Dispose(); } catch { }
                return;
            }
            // 替换前释放旧图，避免每帧泄漏一张 Bitmap
            var old = picbox.Image;
            try { picbox.Image = bitmap; }
            catch
            {
                // 传入的图若已失效（被其它路径 Dispose），赋值失败：不要让它崩掉程序，也不要泄漏这张新图
                try { bitmap.Dispose(); } catch { }
                return;
            }
            if (old != null && !ReferenceEquals(old, bitmap) && !IsSharedResult(old))
            {
                try { old.Dispose(); } catch { }
            }
        }

        /// <summary>
        /// 把一张图直接刷到主结果图框（Shared.picbox），自动释放旧图，避免泄漏。
        /// 跨线程安全（自动切 UI 线程）。供节点在自身绘制完成后，把带叠加的结果同步到主"结果图片"。
        /// <para>已兼容保留：内部转调显示调度器 <see cref="DisplayScheduler.SubmitResult"/>（异步显示线）——
        /// 节点请优先直接用 <see cref="DisplayScheduler.SubmitResult"/>（带 owner/overlay 可累积绘制）。</para>
        /// </summary>
        public static void ShowMainResult(Mat img)
        {
            if (img == null || img.IsDisposed || img.Empty()) return;
            DisplayScheduler.SubmitResult(img, null, "__legacy__");
        }

        /// <summary>
        /// 用最新画布刷新右下角结果区里的 "result" 结果窗口：原地换图（不重建窗口，排序稳定），
        /// 没有该窗口时就地创建一个（自动排到最左）。
        /// <para>已兼容保留：内部转调显示调度器 <see cref="DisplayScheduler.SubmitResult"/>（异步显示线），
        /// 结果窗口与右上角图框一起刷新。</para>
        /// </summary>
        public static void RefreshResultWindow(Mat img)
        {
            if (img == null || img.IsDisposed || img.Empty()) return;
            DisplayScheduler.SubmitResult(img, null, "__legacy__");
        }

        /// <summary>
        /// 按"登录图片"节点的显示方式，把一张图显示到主界面：
        /// 右下角的结果窗口 + 右上角的图像框。
        /// <para>已兼容保留：内部转调显示调度器 <see cref="DisplayScheduler.SubmitResult"/>（异步显示线），
        /// 两个显示目标共用一次转图；owner 传 title 以便与算子提交区分。</para>
        /// </summary>
        public static void ShowImageOnMainView(string title, Mat img)
        {
            if (img == null || img.IsDisposed || img.Empty()) return;
            DisplayScheduler.SubmitResult(img, null, string.IsNullOrEmpty(title) ? "__legacy__" : title);
        }

        /// <summary>
        /// 把一张【已转好的】 Bitmap 绑定到两个显示目标（右下角 result 窗口 + 右上角图框），
        /// 并维护共享 Bitmap 的单一释放点。后台显示调度器（DisplayScheduler，ToBitmap 在后台线程
        /// 做完后 BeginInvoke 进来）调用；本地图片场景外的同步路径也可能经由本方法提交。
        /// <para>必须在 UI 线程调用；bmp 的所有权移交给本方法（失败时会释放）。</para>
        /// </summary>
        internal static void CommitSharedBitmap(string title, Bitmap bmp)
        {
            if (bmp == null) return;

            // 线程保障：本方法必须最终跑在 UI 线程（控件赋值安全）。
            // 同步路径多数情况已在 UI 线程；显示调度器由后台线程 BeginInvoke 切进来。
            System.Windows.Forms.Control inv = picbox;
            if (inv == null || !inv.IsHandleCreated)
                inv = splitContainer != null ? splitContainer.Panel2 : null;
            if (inv != null && inv.IsHandleCreated && inv.InvokeRequired)
            {
                try { inv.BeginInvoke((Action)(() => CommitSharedBitmap(title, bmp))); return; }
                catch { /* 切线程失败则继续在当前线程执行，好过图没人显示 */ }
            }

            try
            {
                bool toWindow = splitContainer != null && splitContainer.Panel2 != null;
                bool toMainBox = picbox != null;

                if (!toWindow && !toMainBox)
                {
                    try { bmp.Dispose(); } catch { }
                    return;
                }

                // 1) 右下角结果窗口（和"登录图片"一致：同名窗口复用，只留最新一张）
                if (toWindow)
                    ShowNodeWindow(title, bmp, true);

                // 2) 右上角图像框（复用同一张 Bitmap，不再单独转一次）
                if (toMainBox)
                    HandleImageReady(bmp);

                // 3) 单一释放点：两个显示目标都换上新的之后，才释放上一张共享图
                var old = _sharedResultBmp;
                _sharedResultBmp = bmp;
                if (old != null && !ReferenceEquals(old, bmp))
                {
                    try { old.Dispose(); } catch { }
                }
            }
            catch { }
        }
        public static float GetDistance(Point2f p1, Point2f p2)
        {
            double diffX = p1.X - p2.X;
            double diffY = p1.Y - p2.Y;
            return (float)Math.Sqrt(diffX * diffX + diffY * diffY);
        }
        public static float GetAngle(Point2f p1, Point2f p2)
        {
            double deltaY = p2.Y - p1.Y;
            double deltaX = p2.X - p1.X;

            // 计算角度（弧度制）
            double angleRad = Math.Atan2(deltaY, deltaX);

            // 转换为角度制
            double angleDeg = angleRad * (180.0 / Math.PI);

            return (float)angleDeg;
        }
        public static void DrawDistance(ref Mat image, OpenCvSharp.Point point1, OpenCvSharp.Point point2, Color myColor, int thinkness=2, int interval = 5, int drawLength = 5)
        {
            LineIterator iterator = new LineIterator(image, point1, point2);
            int count = 0;
            Scalar color = new Scalar(myColor.B, myColor.G, myColor.R);

            foreach (var pixel in iterator)
            {
                if (count < interval)
                {
                    count++;
                }
                else if (count >= interval && count < interval + drawLength)
                {
                    OpenCvSharp.Point pt = pixel.Pos;

                    // 画出更宽的线条 (使用小矩形填充)
                    Cv2.Rectangle(image,
                        new Rect(pt.X - thinkness / 2, pt.Y - thinkness / 2, thinkness, thinkness),
                        color,
                        -1); // -1 表示填充
                    count++;
                }
                else
                {
                    count = 0;
                }
            }
        }
        public static void DrawCircles(Mat Img, CircleSegment[] circles, Color myColor, int offsetX, int offsetY)
        {
            Scalar cvColor = ColorToScalar(myColor);
            for (int i = 0; i < circles.Length; i++)
            {
                Cv2.Circle(Img,
                    new OpenCvSharp.Point((int)circles[i].Center.X + offsetX, (int)circles[i].Center.Y + offsetY),
                    (int)circles[i].Radius, cvColor, 2);
            }
        }
        public static Point2f GetFoot(Line2D line, Point2f point)
        {
            double pqX = point.X - line.X1;
            double pqY = point.Y - line.Y1;
            double vSquared = line.Vx * line.Vx + line.Vy * line.Vy;
            try
            {
                double pqDotV = pqX * line.Vx + pqY * line.Vy;
                double t = pqDotV / vSquared;
                double x = line.X1 + t * line.Vx;
                double y = line.Y1 + t * line.Vy;
                return new Point2f((float)x, (float)y);
            }
            catch (DivideByZeroException)
            {
                // 这里可以根据实际需求进行处理，比如返回一个默认值或者抛出更友好的自定义异常等
                Console.WriteLine("直线方向向量为零向量，无法计算垂足，返回默认坐标点 (0, 0)");
                return new Point2f(0, 0);
            }
        }
        public static double GetDistance(Point2f point, Line2D line)
        {
            double v1 = line.Vx;
            double v2 = line.Vy;
            double x1 = line.X1;
            double y1 = line.Y1;

            // 根据公式计算A、B、C
            double A = v2;
            double B = -v1;
            double C = -v2 * x1 + v1 * y1;
            // 计算距离
            double distance = Math.Abs(A * point.X + B * point.Y + C) / Math.Sqrt(A * A + B * B);
            return distance;
        }

        //---------------------------------------轮廓合并----------------------------------------------
        public static List<List<OpenCvSharp.Point>> AddOffset(this List<List<OpenCvSharp.Point>> points, OpenCvSharp.Point offset)
        {
            List<List<OpenCvSharp.Point>> result = new List<List<OpenCvSharp.Point>>();
            foreach (var subList in points)
            {
                List<OpenCvSharp.Point> newSubList = new List<OpenCvSharp.Point>();
                foreach (var point in subList)
                {
                    newSubList.Add(new OpenCvSharp.Point(point.X + offset.X, point.Y + offset.Y));
                }
                result.Add(newSubList);
            }
            return result;
        }
        public static List<OpenCvSharp.Point> ShapeConbin(List<List<OpenCvSharp.Point>> shapes)
        {
            if (shapes == null || shapes.Count == 0)
            {
                return new List<OpenCvSharp.Point>();
            }

            List<OpenCvSharp.Point> combinedPoints = new List<OpenCvSharp.Point>();
            foreach (var regionSize in shapes)
            {
                if (regionSize != null)
                {
                    combinedPoints.AddRange(regionSize);
                }
            }
            return combinedPoints;
        }
        public static List<List<OpenCvSharp.Point>> CombineShapes(List<List<OpenCvSharp.Point>> contours2, int size)
        {
            if (size == 1) return new List<List<OpenCvSharp.Point>>();
            if (contours2.Count < size) return new List<List<OpenCvSharp.Point>>();

            List<List<OpenCvSharp.Point>> retContours = new List<List<OpenCvSharp.Point>>();

            void CombineHelper(List<int> combination, int start)
            {
                if (combination.Count == size)
                {
                    List<OpenCvSharp.Point> combinedPoints = new List<OpenCvSharp.Point>();
                    foreach (int idx in combination)
                    {
                        combinedPoints.AddRange(contours2[idx]);
                    }
                    retContours.Add(combinedPoints);
                    return;
                }

                for (int i = start; i <= contours2.Count - (size - combination.Count); i++)
                {
                    combination.Add(i);
                    CombineHelper(combination, i + 1);
                    combination.RemoveAt(combination.Count - 1);
                }
            }

            CombineHelper(new List<int>(), 0);

            return retContours;
        }
        //----------------------------------------------------------------------------------------------

        public static void GetLocation(ref Mat ImgScr, Point2f BasePoint, Point2f TargetPoint, double BaseAngle, double TargetAngle)
        {
            if (ImgScr == null) return;
            Point2f offset = BasePoint - TargetPoint;
            double offsetAngle = BaseAngle - TargetAngle;

            Mat translationMatrix = Mat.Eye(2, 3, MatType.CV_64F);
            translationMatrix.At<double>(0, 2) = offset.X;
            translationMatrix.At<double>(1, 2) = offset.Y;
            //Mat dstImage = new Mat();
            Cv2.WarpAffine(ImgScr, ImgScr, translationMatrix, ImgScr.Size());
            Mat rotationMatrix = Cv2.GetRotationMatrix2D(BasePoint, offsetAngle, 1.0);
            //Mat rotatedImage = new Mat();
            Cv2.WarpAffine(ImgScr, ImgScr, rotationMatrix, ImgScr.Size());
        }
        public static bool AdjustRect(ref Mat ImgSrc, ref Rect rect)
        {
            if (ImgSrc == null) return false;

            // 调整宽度和高度，确保不超出图像范围
            if (rect.X + rect.Width > ImgSrc.Width)
                rect.Width = ImgSrc.Width - rect.X;

            if (rect.Y + rect.Height > ImgSrc.Height)
                rect.Height = ImgSrc.Height - rect.Y;
            // 限制 X 和 Y，确保其不小于 0
            if (rect.X < 0) {
                rect.Width = rect.Width - Math.Abs(rect.X);
                rect.X = 0;               
            }
            if (rect.Y < 0) {
                rect.Height = rect.Height - Math.Abs(rect.Y);    
                rect.Y = 0; 
            }

            // 限制宽度和高度不小于 0
            if (rect.Width < 0) rect.Width = 0;
            if (rect.Height < 0) rect.Height = 0;


            return true;
        }
        public static Scalar ColorToScalar(Color color)
        {
            return new Scalar(color.B, color.G, color.R);
            // 注意：OpenCV使用BGR顺序，而System.Drawing.Color是RGB顺序，所以这里进行了调整
        }


        //灰度变化 - 优化版：使用 unsafe 指针直接访问像素
        public static unsafe OpenCvSharp.Point FindPointGrayType(Mat grayImage, OpenCvSharp.Point startPoint, OpenCvSharp.Point endPoint, WhiteBlackPolar FindPointsPolar, int GrayLevel)
        {
            int width = grayImage.Width;
            int height = grayImage.Height;
            int step = (int)grayImage.Step();
            byte* ptr = (byte*)grayImage.Data;
            
            // 用 Bresenham 算法遍历线段上的所有点
            int x0 = startPoint.X, y0 = startPoint.Y;
            int x1 = endPoint.X, y1 = endPoint.Y;
            
            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;
            
            while (true)
            {
                // 越界检查
                if (x0 >= 0 && x0 < width && y0 >= 0 && y0 < height)
                {
                    // 直接通过指针访问像素值，避免 .At<byte>() 的开销
                    byte grayValue = ptr[y0 * step + x0];
                    
                    // 根据极性判断是否满足条件
                    if ((FindPointsPolar > 0 && grayValue > GrayLevel) ||
                        (FindPointsPolar <= 0 && grayValue < GrayLevel))
                    {
                        return new OpenCvSharp.Point(x0, y0);
                    }
                }
                
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 > -dy) { err -= dy; x0 += sx; }
                if (e2 < dx) { err += dx; y0 += sy; }
            }
            
            return new OpenCvSharp.Point(-1, -1);
        }
        private static OpenCvSharp.Point GetCirclePoint(OpenCvSharp.Point center, double angle, int radius)
        {
            double angleInRadians = angle * Math.PI / 180;  // 将角度制转换为弧度制
            int x = (int)(center.X + radius * Math.Cos(angleInRadians));
            int y = (int)(center.Y + radius * Math.Sin(angleInRadians));
            return new OpenCvSharp.Point(x, y);
        }
        static double CalculateAngle(OpenCvSharp.Point point1, OpenCvSharp.Point point2)
        {
            double angleInDegrees;
            if (point2.X - point1.X == 0)
            {
                if (point2.Y > point1.Y)
                {
                    angleInDegrees = 90;
                }
                else
                {
                    angleInDegrees = 270;
                }
            }
            else
            {
                // 计算斜率
                double slope = (double)(point2.Y - point1.Y) / (point2.X - point1.X);
                // 计算夹角（弧度）
                double angleInRadians = Math.Atan(slope);
                // 转换为角度
                angleInDegrees = angleInRadians * 180 / Math.PI;
            }
            // 调整角度范围，确保结果在 -180 到 180 度之间
            if (point2.X < point1.X)
            {
                angleInDegrees = 180 + angleInDegrees;
            }
            if (angleInDegrees > 180)
            {
                angleInDegrees -= 360;
            }
            else if (angleInDegrees < -180)
            {
                angleInDegrees += 360;
            }
            return angleInDegrees;
        }

        //梯度变化 - 优化版：使用 unsafe 指针直接访问像素
        public static unsafe OpenCvSharp.Point FindPointSobelType(Mat grayImage, OpenCvSharp.Point startPoint, OpenCvSharp.Point endPoint, int grayDiffThreshold)
        {
            int width = grayImage.Width;
            int height = grayImage.Height;
            int step = (int)grayImage.Step();
            byte* ptr = (byte*)grayImage.Data;
            
            // 用 Bresenham 算法遍历线段上的所有点
            int x0 = startPoint.X, y0 = startPoint.Y;
            int x1 = endPoint.X, y1 = endPoint.Y;
            
            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;
            
            int prevGray = -1;
            
            while (true)
            {
                if (x0 >= 0 && x0 < width && y0 >= 0 && y0 < height)
                {
                    byte gray = ptr[y0 * step + x0];
                    
                    if (prevGray >= 0)
                    {
                        if (Math.Abs(gray - prevGray) > grayDiffThreshold)
                        {
                            return new OpenCvSharp.Point(x0, y0);
                        }
                    }
                    prevGray = gray;
                }
                
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 > -dy) { err -= dy; x0 += sx; }
                if (e2 < dx) { err += dx; y0 += sy; }
            }
            
            return new OpenCvSharp.Point(-1, -1);
        }
        public static void DrawRetPoint(Mat dst, OpenCvSharp.Point2f restultPoint, bool DrawPoint, bool boxchecked, int MarkerSize, int Thickness, Scalar mcolcor)
        {
            // 结果图：受 DrawPoint 属性控制
            if (DrawPoint)
            {
                Shared.mResultMat.DrawMarker((OpenCvSharp.Point)restultPoint, mcolcor, MarkerTypes.Cross, MarkerSize, Thickness);
            }
            // 节点小窗：displayCheckBox 勾选时无条件绘制
            if (boxchecked && dst != null)
            {
                dst.DrawMarker((OpenCvSharp.Point)restultPoint, mcolcor, MarkerTypes.Cross, MarkerSize, Thickness);
            }
        }

    }


    public enum MarkTypes
    {
        Mark,
        _Mark,
    }
    public enum BackGroundColor
    {
        Black = 0,
        White = 255,
    }
    public enum DownTypes
    {
        pyDown = 0,
        reSize = 1
    }
    public enum MaxMin
    {
        Max,
        Min
    }
    public enum FarPoint
    {
        Left,
        Right,
        Top,
        Bottom,
    }
    public enum Pageseg_Mode
    {
        Single,//单个字符检测
        Multiple//多个字符检测
    }

    public enum WhiteBlackPolar
    {
        WhiteToBlack,
        BlackToWhite,
    }
    public enum InSideOutSizePolar
    {
        OutSideToInSide,
        InSideToOutSide
    }

    public enum FitCircleType
    {
        MinEnclosingType,
        EllipseType
    }

    public enum FindPointType
    {
        GrayType,
        SobelType
    }

    public class InOutType
    {
        public Mat img;
        public Rect rect;
    }



    public class ImgContours
    {
        public Mat img;
        public List<List<OpenCvSharp.Point>> contours;
        public ImgContours(Mat img, List<List<OpenCvSharp.Point>> contours) {
            this.img = img;
            this.contours = contours;       
        }
    }




}
