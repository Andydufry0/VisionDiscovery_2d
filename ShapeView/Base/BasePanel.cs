using ShapeView;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShapeView.Base
{
    public class BasePanel: Panel
    {
            private bool isDragging = false;
            private Point dragStartMouse;      // 按下时鼠标在画布坐标系中的位置
            private PointF dragStartCenter;    // 按下时本手柄的中心

            /// <summary>拖动过程中的最新"中心"坐标（画布坐标系）。</summary>
            public PointF newLocation;

            public BasePanel(PointF location)
            {
                // 在PictureBox上创建一个Panel
                Size = new Size(10, 10);  // 设置Panel大小
                BackColor = Color.Red;

                CenterPos = location;      // 传入坐标当作"中心"，内部换算成左上角
                newLocation = location;

                // 绑定鼠标事件
                this.MouseDown += DraggablePanel_MouseDown;
                this.MouseMove += DraggablePanel_MouseMove;
                this.MouseUp += DraggablePanel_MouseUp;
            }

            /// <summary>
            /// 手柄的中心点。定位、拖动、取值统一都用它，
            /// 不再把"中心"和"左上角"混着算（混算会产生半个手柄的固定偏差，拖动时表现为抖动 / 越拖越偏）。
            /// </summary>
            public PointF CenterPos
            {
                get { return new PointF(Location.X + Width / 2f, Location.Y + Height / 2f); }
                set
                {
                    Location = new Point((int)Math.Round(value.X - Width / 2f),
                                         (int)Math.Round(value.Y - Height / 2f));
                }
            }

            public void SetPos(PointF pos)
            {
                CenterPos = pos;
                Parent?.Invalidate();   // 让画布重画形状轮廓
            }

            /// <summary>鼠标当前位置（换算到画布坐标系）。用绝对位置算位移，不会像"相对控件坐标"那样随控件移动而失真。</summary>
            private Point MousePosOnCanvas()
            {
                Control canvas = Parent ?? this;
                return canvas.PointToClient(Control.MousePosition);
            }

            private void DraggablePanel_MouseDown(object sender, MouseEventArgs e)
            {
                if (e.Button != MouseButtons.Left) return;

                isDragging = true;
                dragStartMouse = MousePosOnCanvas();
                dragStartCenter = CenterPos;
                newLocation = dragStartCenter;

                // 关键：手柄只有 20x20，不捕获鼠标的话，稍微拖快一点鼠标就出界，
                // 之后就再也收不到 MouseMove，表现为"拖一下就断"。
                this.Capture = true;
                this.BringToFront();
            }

            private void DraggablePanel_MouseMove(object sender, MouseEventArgs e)
            {
                if (!isDragging) return;

                Point cur = MousePosOnCanvas();
                newLocation = new PointF(dragStartCenter.X + (cur.X - dragStartMouse.X),
                                         dragStartCenter.Y + (cur.Y - dragStartMouse.Y));
                CenterPos = newLocation;

                // 画布重绘，形状轮廓跟着手柄走
                Parent?.Invalidate();
            }

            private void DraggablePanel_MouseUp(object sender, MouseEventArgs e)
            {
                if (!isDragging) return;
                isDragging = false;
                this.Capture = false;   // 释放鼠标捕获
            }

            public PointF GetPanelPos()
            {
                if (ViewShared.picBox.Image == null) return new Point();

                float ZoomSize = ViewShared.picBox.zoomFactor;

                var picSize = new Size((int)(ViewShared.picBox.Image.Size.Width * ZoomSize),
                                       (int)(ViewShared.picBox.Image.Size.Height * ZoomSize));

                var picPosOff = new PointF(ViewShared.picBox.imagePosition.X,
                                          ViewShared.picBox.imagePosition.Y);

                var picBoxCenter = new PointF(ViewShared.picBox.Width / 2,
                                             ViewShared.picBox.Height / 2);

                var picTopLeftPos = new PointF((picBoxCenter.X + picPosOff.X - picSize.Width / 2),
                                              (picBoxCenter.Y + picPosOff.Y - picSize.Height / 2));

                var center = CenterPos;
                var panelPicPos = new PointF(((center.X - picTopLeftPos.X) / ZoomSize),
                                            ((center.Y - picTopLeftPos.Y) / ZoomSize));

                return panelPicPos;
            }

            private void InitializeComponent()
            {
                this.SuspendLayout();
                this.ResumeLayout(false);

            }




    }
}
