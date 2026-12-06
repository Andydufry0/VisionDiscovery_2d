using CreateShapeView.Base;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShapeView.Base;

namespace ShapeView.CreateShape
{
    public class CreateCircle
    {
        public BasePanel Left;
        public BasePanel Right;
        public BasePanel Top;
        public BasePanel Bottom;
        public BasePanel Center;

        public System.Drawing.PointF centerPos;
        public System.Drawing.PointF leftPos;
        public System.Drawing.PointF rightPos;
        public System.Drawing.PointF topPos;
        public System.Drawing.PointF bottomPos;

        bool clearPoint;

        public CreateCircle()
        {
            Init();
        }
        public void Init()
        {
            if (ViewShared.type)
            {
                var ImgPos = ViewShared.picBox.GetImagePos();
                var zoom = ViewShared.picBox.zoomFactor;
                var InCenterPos = new System.Drawing.PointF((ViewShared.circledata.CenterX * zoom), (ViewShared.circledata.CenterY * zoom));
                var InRadius = ViewShared.circledata.Radius * zoom;

                centerPos = new System.Drawing.PointF(InCenterPos.X + ImgPos.X, InCenterPos.Y + ImgPos.Y);
                leftPos = new System.Drawing.PointF(InCenterPos.X - InRadius + ImgPos.X, InCenterPos.Y + ImgPos.Y);
                rightPos = new System.Drawing.PointF(InCenterPos.X + InRadius + ImgPos.X, InCenterPos.Y + ImgPos.Y);
                topPos = new System.Drawing.PointF(InCenterPos.X + ImgPos.X, InCenterPos.Y - InRadius + ImgPos.Y);
                bottomPos = new System.Drawing.PointF(InCenterPos.X + ImgPos.X, InCenterPos.Y + InRadius + ImgPos.Y);

            }
            else {

                centerPos = new System.Drawing.PointF(200, 200);
                leftPos = new System.Drawing.PointF(centerPos.X - 100, centerPos.Y);
                rightPos = new System.Drawing.PointF(centerPos.X + 100, centerPos.Y);
                topPos = new System.Drawing.PointF(centerPos.X, centerPos.Y - 100);
                bottomPos = new System.Drawing.PointF(centerPos.X, centerPos.Y + 100);
            }

            Left = new BasePanel(leftPos);
            Right = new BasePanel(rightPos);
            Top = new BasePanel(topPos);
            Bottom = new BasePanel(bottomPos);
            Center = new BasePanel(centerPos);

            ViewShared.picBox.Controls.Add(Left);
            Left.BringToFront();
            ViewShared.picBox.Controls.Add(Right);
            Right.BringToFront();
            ViewShared.picBox.Controls.Add(Top);
            Top.BringToFront();
            ViewShared.picBox.Controls.Add(Bottom);
            Bottom.BringToFront();
            ViewShared.picBox.Controls.Add(Center);
            Center.BringToFront();

            Center.MouseMove += onCenter;
            Left.MouseMove += onLeft;
            Right.MouseMove += onRight;
            Top.MouseMove += onTop;
            Bottom.MouseMove += onBottom;
            ViewShared.picBox.Paint += RectPaint;

            ViewShared.picBox.shapes = Shapes.Circle;
        }

        private void RectPaint(object sender, PaintEventArgs e)
        {
            if (clearPoint)
            {
                ViewShared.picBox.pointFsData = Enumerable.Repeat(new PointF(0, 0), 5).ToArray();
                ViewShared.picBox.circleData = new Circle(0, 0, 0);
            }
            else
            {
                ViewShared.picBox.circleData = new Circle(centerPos.X, centerPos.Y, Math.Abs(centerPos.X - leftPos.X));
            }
        }
        private void onCenter(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = new PointF(Center.newLocation.X - centerPos.X, Center.newLocation.Y - centerPos.Y);
                leftPos = new System.Drawing.PointF(leftPos.X + offset.X, leftPos.Y + offset.Y);
                rightPos=new System.Drawing.PointF(rightPos.X + offset.X, rightPos.Y + offset.Y);
                topPos = new System.Drawing.PointF(topPos.X+offset.X, topPos.Y + offset.Y);
                bottomPos = new System.Drawing.PointF(bottomPos.X+offset.X, bottomPos.Y + offset.Y);

                centerPos = Center.newLocation;
                Left.SetPos(leftPos);
                Right.SetPos(rightPos);
                Top.SetPos(topPos);
                Bottom.SetPos(bottomPos);
            }
        }
        private void onLeft(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = -(Left.newLocation.X - leftPos.X);
                leftPos = new System.Drawing.PointF(leftPos.X - offset, leftPos.Y);
                rightPos = new System.Drawing.PointF(rightPos.X + offset, rightPos.Y);
                topPos = new System.Drawing.PointF(topPos.X, topPos.Y - offset);
                bottomPos = new System.Drawing.PointF(bottomPos.X, bottomPos.Y + offset);

                Right.SetPos(rightPos);
                Top.SetPos(topPos);
                Bottom.SetPos(bottomPos);
                Left.SetPos(leftPos);
            }
        }
        private void onRight(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = Right.newLocation.X - rightPos.X;
                leftPos = new System.Drawing.PointF(leftPos.X - offset, leftPos.Y);
                rightPos = new System.Drawing.PointF(rightPos.X + offset, rightPos.Y);
                topPos = new System.Drawing.PointF(topPos.X, topPos.Y - offset);
                bottomPos = new System.Drawing.PointF(bottomPos.X, bottomPos.Y + offset);

                Right.SetPos(rightPos);
                Top.SetPos(topPos);
                Bottom.SetPos(bottomPos);
                Left.SetPos(leftPos);
            }
        }
        private void onTop(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = -(Top.newLocation.Y - topPos.Y);
                leftPos = new System.Drawing.PointF(leftPos.X - offset, leftPos.Y);
                rightPos = new System.Drawing.PointF(rightPos.X + offset, rightPos.Y);
                topPos = new System.Drawing.PointF(topPos.X, topPos.Y - offset);
                bottomPos = new System.Drawing.PointF(bottomPos.X, bottomPos.Y + offset);

                Right.SetPos(rightPos);
                Top.SetPos(topPos);
                Bottom.SetPos(bottomPos);
                Left.SetPos(leftPos);
            }
        }
        private void onBottom(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = Bottom.newLocation.Y - bottomPos.Y;
                leftPos = new System.Drawing.PointF(leftPos.X - offset, leftPos.Y);
                rightPos = new System.Drawing.PointF(rightPos.X + offset, rightPos.Y);
                topPos = new System.Drawing.PointF(topPos.X, topPos.Y - offset);
                bottomPos = new System.Drawing.PointF(bottomPos.X, bottomPos.Y + offset);

                Right.SetPos(rightPos);
                Top.SetPos(topPos);
                Bottom.SetPos(bottomPos);
                Left.SetPos(leftPos);
            }
        }
        public Circle GetCircle()
        {
            Circle circle = new Circle();
            var ImgPos = ViewShared.picBox.GetImagePos();
            var zoom = ViewShared.picBox.zoomFactor;

            circle.CenterX = (centerPos.X - ImgPos.X) / zoom;
            circle.CenterY = (centerPos.Y - ImgPos.Y) / zoom;
            circle.Radius = Math.Abs(centerPos.X - leftPos.X) / zoom;

            return circle;
        }
        public void ClearShape()
        {
            clearPoint = true;
            if (Left != null && Right != null && Top != null && Bottom != null && Center != null)
            {
                ViewShared.picBox.Controls.Remove(Left);
                ViewShared.picBox.Controls.Remove(Right);
                ViewShared.picBox.Controls.Remove(Top);
                ViewShared.picBox.Controls.Remove(Bottom);
                ViewShared.picBox.Controls.Remove(Center);
            }
            Left = null;
            Right = null;
            Top = null;
            Bottom = null;
            Center = null;
        }

    }
}
