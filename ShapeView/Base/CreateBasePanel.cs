using ShapeView;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShapeView;

namespace CreateShapeView.Base
{
    public class CreateBasePanel:Panel
    {
        private bool isDragging = false;
        private Point dragStartMouse;      // 按下时鼠标在画布坐标系中的位置
        private Point dragStartLocation;   // 按下时本手柄的位置
        public Point newLocation;
        public CreateBasePanel(Point location) {
            // 在PictureBox上创建一个Panel
            Size = new Size(10, 10);  // 设置Panel大小
            Location = location; // 设置初始位置
            BackColor = Color.Red;
            // 将Panel置于最上层

            // 绑定鼠标事件
            this.MouseDown += DraggablePanel_MouseDown;
            this.MouseMove += DraggablePanel_MouseMove;
            this.MouseUp += DraggablePanel_MouseUp;
        }

        public void SetPos(Point pos) {

            // 更新Panel的位置
            this.Location = pos;
            // 强制刷新界面，保持清晰度
            this.Invalidate();
        }
        private Point MousePosOnCanvas()
        {
            Control canvas = Parent ?? this;
            return canvas.PointToClient(Control.MousePosition);
        }

        private void DraggablePanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            // 记录按下时的鼠标位置（画布坐标系）与手柄位置，之后按"总位移"移动，不会累积误差
            isDragging = true;
            dragStartMouse = MousePosOnCanvas();
            dragStartLocation = this.Location;
            newLocation = dragStartLocation;
            this.Capture = true;   // 手柄只有 20x20，不捕获鼠标拖快了会断
            this.BringToFront();
        }

        private void DraggablePanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDragging) return;

            Point cur = MousePosOnCanvas();
            newLocation = new Point(dragStartLocation.X + (cur.X - dragStartMouse.X),
                                    dragStartLocation.Y + (cur.Y - dragStartMouse.Y));
            this.Location = newLocation;
            // 画布重绘，形状轮廓跟着手柄走
            Parent?.Invalidate();
        }

        private void DraggablePanel_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDragging) return;
            isDragging = false;
            this.Capture = false;
        }

        public Point GetPanelPos()
        {
            if (ViewShared.picBox.Image == null) return new Point();

            float ZoomSize = ViewShared.picBox.zoomFactor;

            var picSize = new Size((int)(ViewShared.picBox.Image.Size.Width * ZoomSize),
                                   (int)(ViewShared.picBox.Image.Size.Height * ZoomSize));

            var picPosOff = new Point((int)ViewShared.picBox.imagePosition.X,
                                      (int)ViewShared.picBox.imagePosition.Y);

            var picBoxCenter = new Point(ViewShared.picBox.Width / 2,
                                         ViewShared.picBox.Height / 2);

            var picTopLeftPos = new Point((int)(picBoxCenter.X + picPosOff.X - picSize.Width / 2),
                                          (int)(picBoxCenter.Y + picPosOff.Y - picSize.Height / 2));

            var panelPicPos = new Point((int)((this.Location.X - picTopLeftPos.X) / ZoomSize + 10),
                                        (int)((this.Location.Y - picTopLeftPos.Y) / ZoomSize + 10));

            return panelPicPos;      
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);

        }
    }
}
