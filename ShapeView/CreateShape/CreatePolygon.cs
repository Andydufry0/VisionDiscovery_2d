using CreateShapeView.Base;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShapeView.Base;

namespace ShapeView.CreateShape
{
    public class CreatePolygon
    {
        public BasePanel Center;
        public System.Drawing.PointF centerPos;
        private List<PointF> polgonPoints = new List<PointF>();
        private List<BasePanel> NewPanels = new List<BasePanel>();
        bool enterClosed;
        bool clearPoint;
        private ContextMenuStrip contextMenuStrip;

        private void InitPoint()
        {
            ViewShared.picBox.Paint += RectPaint;
            ViewShared.picBox.shapes = Shapes.Polygon;
            var ImgPos = ViewShared.picBox.GetImagePos();
            var zoom = ViewShared.picBox.zoomFactor;

            if (ViewShared.polygondata.points == null) return;
            ViewShared.log.AddLog($"InPut Pointsize:{ViewShared.polygondata.points.Length}");
            int size = ViewShared.polygondata.points.Length;
            for (int i = 0; i < size; i++) {
                Point point = new Point();
                point.X = (int)(ViewShared.polygondata.points[i].X * zoom) + (int)ImgPos.X;
                point.Y = (int)(ViewShared.polygondata.points[i].Y * zoom) + (int)ImgPos.Y;
                var newPanel = new BasePanel(point);
                ViewShared.picBox.Controls.Add(newPanel);
                newPanel.BringToFront();
                NewPanels.Add(newPanel);
                polgonPoints.Add(newPanel.CenterPos);   // 存中心点（轮廓画线用的就是中心）
                newPanel.MouseMove += onNewPanel;
                newPanel.MouseClick += onNewPanelClick;
                InitializeContextMenu();
                ViewShared.log.AddLog($"InPut Point:{point}");
            }
            GetPolygon();
        }

        public CreatePolygon()
        {
            if (ViewShared.type&& ViewShared.polygondata.points != null)
            {
                try
                {
                    InitPoint();
                }
                catch (Exception)
                {

                    // throw;
                }
            }
            else
            {
                ViewShared.picBox.MouseClick += MouseClickCreate;
                ViewShared.picBox.Paint += RectPaint;
                ViewShared.picBox.shapes = Shapes.Polygon;
            }


        }
        private void MouseClickCreate(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var newPanel = new BasePanel(e.Location);
                ViewShared.picBox.Controls.Add(newPanel);
                newPanel.BringToFront();
                NewPanels.Add(newPanel);
                polgonPoints.Add(newPanel.CenterPos);
                newPanel.MouseMove += onNewPanel;
                newPanel.MouseClick += onNewPanelClick;
                InitializeContextMenu();

            }
        }
        private void RectPaint(object sender, PaintEventArgs e)
        {
            if (clearPoint)
            {
                ViewShared.picBox.pointFsData = Enumerable.Repeat(new PointF(0, 0), 5).ToArray();
            }
            else
            {
                if (enterClosed)
                {
                    if (polgonPoints == null || polgonPoints.Count == 0) return;
                    ViewShared.picBox.pointFsData = polgonPoints.Concat(new[] { polgonPoints[0] }).ToArray();
                }
                else
                {
                    ViewShared.picBox.pointFsData = polgonPoints.ToArray();
                }
            }
        }
        private void onCenter(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = new PointF(Center.newLocation.X - centerPos.X, Center.newLocation.Y - centerPos.Y);
                for (int i = 0; i < NewPanels.Count; i++) {

                    polgonPoints[i] = new PointF(polgonPoints[i].X + offset.X, polgonPoints[i].Y + offset.Y); // 更新点的位置
                    NewPanels[i].SetPos(polgonPoints[i]);
                }
                centerPos = Center.newLocation;
            }
        }
        private void onNewPanel(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)  // 判断是否是左键点击
            {
                var draggingPanel = sender as BasePanel;

                if (draggingPanel != null)
                {
                    // 面板位置由 BasePanel 自己的拖动逻辑更新好了，这里只取它的最新中心点
                    // （不能再用 e.X / e.Y 去改 Location：那是鼠标在 20x20 小方块内的相对坐标，
                    //   每次移动都往上加会让手柄越拖越飞）
                    int panelIndex = NewPanels.IndexOf(draggingPanel);

                    if (panelIndex != -1)
                    {
                        // 更新 `polgonPoints` 中的点的位置
                        polgonPoints[panelIndex] = draggingPanel.newLocation;
                    }
                }

                GetCenter();
            }
        }
        private void onNewPanelClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)  // 判断是否是左键点击
            {
                var draggingPanel = sender as BasePanel;

                if (draggingPanel != null)
                {
                    contextMenuStrip.Items[0].Tag = draggingPanel;  // 假设添加菜单项的索引是 0
                    // 将当前面板存储在 "删除" 菜单项的 Tag 属性中
                    contextMenuStrip.Items[1].Tag = draggingPanel;  // 假设删除菜单项的索引是 1
                    // 显示上下文菜单，位置是鼠标点击的位置
                    contextMenuStrip.Show(draggingPanel, e.Location);
                }
            }

        }
        // 构造函数或初始化方法中初始化菜单
        private void InitializeContextMenu()
        {
            // 创建菜单
            contextMenuStrip = new ContextMenuStrip();

            // 添加菜单项
            ToolStripMenuItem addMenuItem = new ToolStripMenuItem("添加");
            ToolStripMenuItem removeMenuItem = new ToolStripMenuItem("删除");

            addMenuItem.Click += AddMenuItem_Click;       // "添加"菜单项点击事件
            removeMenuItem.Click += RemoveMenuItem_Click; // "删除"菜单项点击事件

            // 将菜单项添加到上下文菜单
            contextMenuStrip.Items.Add(addMenuItem);
            contextMenuStrip.Items.Add(removeMenuItem);
        }
        // "添加"菜单项的点击事件处理
       private void AddMenuItem_Click(object sender, EventArgs e)
        {
            // 获取右键菜单项（sender 实际上是 ToolStripMenuItem）
            var menuItem = sender as ToolStripMenuItem;

            if (menuItem != null)
            {
                // 获取当前面板
                var currentPanel = menuItem.Tag as BasePanel;

                if (currentPanel != null)
                {
                    // 获取当前面板的索引
                    int currentIndex = NewPanels.IndexOf(currentPanel);

                    // 如果当前面板不是第一个面板，才插入新面板
                    if (currentIndex > 0)
                    {
                        // 获取前一个面板的坐标
                        var previousPanel = NewPanels[currentIndex - 1];

                        // 计算当前面板与前一个面板的中点（都用中心点算）
                        var prevCenter = previousPanel.CenterPos;
                        var currCenter = currentPanel.CenterPos;
                        var mid = new PointF((prevCenter.X + currCenter.X) / 2f,
                                             (prevCenter.Y + currCenter.Y) / 2f);

                        // 创建新的面板并放置在中点位置
                        var newPanel = new BasePanel(mid);

                        // 将新面板添加到控件集合
                        ViewShared.picBox.Controls.Add(newPanel);
                        newPanel.BringToFront();

                        // 将新面板添加到 NewPanels 和 polgonPoints 中
                        NewPanels.Insert(currentIndex, newPanel);
                        polgonPoints.Insert(currentIndex, newPanel.CenterPos);

                        // 绑定新的事件处理器
                        newPanel.MouseMove += onNewPanel;
                        newPanel.MouseClick += onNewPanelClick;
                    }
                }
            }
        }
        // "删除"菜单项的点击事件处理
        private void RemoveMenuItem_Click(object sender, EventArgs e)
        {
            // 获取右键菜单项（sender 实际上是 ToolStripMenuItem）
            var menuItem = sender as ToolStripMenuItem;

            if (menuItem != null)
            {
                // 从菜单项的 Tag 属性中获取面板对象
                var draggingPanel = menuItem.Tag as BasePanel;

                if (draggingPanel != null)
                {
                    // 从控件集合中移除面板
                    ViewShared.picBox.Controls.Remove(draggingPanel);

                    // 从 polgonPoints 中删除对应的点
                    int panelIndex = NewPanels.IndexOf(draggingPanel);
                    if (panelIndex != -1)
                    {
                        polgonPoints.RemoveAt(panelIndex);
                        NewPanels.RemoveAt(panelIndex);  // 从面板集合中移除
                    }
                    GetCenter();
                }
            }
        }
        private void GetCenter() {
            if (Center != null)
            {
                ViewShared.picBox.Controls.Remove(Center);
                Center = null;
            }

            float sumX = 0;
            float sumY = 0;
            foreach (var point in polgonPoints)
            {
                sumX += point.X;
                sumY += point.Y;
            }
            centerPos.X = (float)(sumX / polgonPoints.Count); // 计算X坐标的平均值
            centerPos.Y = (float)(sumY / polgonPoints.Count); // 计算Y坐标的平均值

            Center = new BasePanel(centerPos);
            ViewShared.picBox.Controls.Add(Center);
            Center.BringToFront();
            Center.MouseMove += onCenter;
            return;
        }
        public Point[] GetPolygon()
        {
            GetCenter();
            enterClosed = true;
            ViewShared.picBox.MouseClick -= MouseClickCreate;

            var ImgPos = ViewShared.picBox.GetImagePos();
            var zoom = ViewShared.picBox.zoomFactor;
            Point[] resultPoint = new Point[polgonPoints.Count];
            for (int i = 0; i < polgonPoints.Count; i++)
            {
                resultPoint[i].X = (int)((polgonPoints[i].X - ImgPos.X) / zoom);
                resultPoint[i].Y = (int)((polgonPoints[i].Y - ImgPos.Y) / zoom);
            }
            return resultPoint.ToArray();
        }
        public void ClearPolygon()
        {
            clearPoint = true;
            for (int i = 0; i < NewPanels.Count; i++) {
                
                ViewShared.picBox.Controls.Remove(NewPanels[i]);
                NewPanels[i] = null;
            }

            if (Center != null)
            {
                ViewShared.picBox.Controls.Remove(Center);
                Center = null;
            }

        }


    }
}
