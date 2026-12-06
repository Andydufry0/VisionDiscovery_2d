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
    public class CreateRing
    {
        public BasePanel TopLeft;
        public BasePanel TopRight;
        public BasePanel BottomLeft;
        public BasePanel BottomRight;
        public BasePanel Center;

        public System.Drawing.PointF centerPos;
        public System.Drawing.PointF topLeftPos;
        public System.Drawing.PointF topRightPos;
        public System.Drawing.PointF bottomLeftPos;
        public System.Drawing.PointF bottomRightPos;
        private System.Drawing.PointF ringCenter = new System.Drawing.PointF(300, 300);
        private float StartAngle = 0;
        private float EndAngle = 360;
        private float R = 200;
        private float r = 100;
        bool clearPoint;

        public CreateRing()
        {
            Init();
        }
        public void Init()
        {
            if (ViewShared.type)
            {
                var ImgPos = ViewShared.picBox.GetImagePos();
                var zoom = ViewShared.picBox.zoomFactor;
                var InCenterPos = new System.Drawing.PointF((ViewShared.ringdata.CenterX * zoom), (ViewShared.ringdata.CenterY * zoom));
                ringCenter = new System.Drawing.PointF(InCenterPos.X + ImgPos.X, InCenterPos.Y + ImgPos.Y);
                R = ViewShared.ringdata.OuterRadius * zoom;
                r = ViewShared.ringdata.InnerRadius * zoom;
                StartAngle = ViewShared.ringdata.StartAngle;
                EndAngle = ViewShared.ringdata.EndAngle;
            }
            else {
                ringCenter = new System.Drawing.PointF(400, 400);
                StartAngle = 200;
                EndAngle = 300;
                R = 300;
                r = 150;
            }

            topLeftPos = ViewShared.GetPointOnCircle(ringCenter, StartAngle, R);
            topRightPos = ViewShared.GetPointOnCircle(ringCenter, EndAngle, R);
            bottomLeftPos = ViewShared.GetPointOnCircle(ringCenter, StartAngle, r);
            bottomRightPos = ViewShared.GetPointOnCircle(ringCenter, EndAngle, r);
            centerPos = new System.Drawing.PointF(ringCenter.X, ringCenter.Y);


            TopLeft = new BasePanel(topLeftPos);
            TopRight = new BasePanel(topRightPos);
            BottomLeft = new BasePanel(bottomLeftPos);
            BottomRight = new BasePanel(bottomRightPos);
            Center = new BasePanel(centerPos);


            ViewShared.picBox.Controls.Add(TopLeft);
            TopLeft.BringToFront();
            ViewShared.picBox.Controls.Add(TopRight);
            TopRight.BringToFront();
            ViewShared.picBox.Controls.Add(BottomLeft);
            BottomLeft.BringToFront();
            ViewShared.picBox.Controls.Add(BottomRight);
            BottomRight.BringToFront();
            ViewShared.picBox.Controls.Add(Center);
            Center.BringToFront();

            Center.MouseMove += onRectCenter;
            TopLeft.MouseMove += onTopLeft;
            TopRight.MouseMove += onTopRight;
            BottomLeft.MouseMove += onBottomLeft;
            BottomRight.MouseMove += onBottomRight;
            ViewShared.picBox.Paint += RingPaint;

            ViewShared.picBox.shapes = Shapes.Ring;
        }

        private void RingPaint(object sender, PaintEventArgs e)
        {
            if (clearPoint)
            {
                ViewShared.picBox.pointFsData = Enumerable.Repeat(new PointF(0, 0), 5).ToArray();
            }
            else
            {
                ViewShared.picBox.ringData = new Ring(ringCenter.X, ringCenter.Y, R, r, StartAngle, EndAngle);
            }
        }
        private void onRectCenter(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = new PointF(Center.newLocation.X - centerPos.X, Center.newLocation.Y - centerPos.Y);
                topLeftPos = new System.Drawing.PointF(topLeftPos.X + offset.X, topLeftPos.Y + offset.Y);
                topRightPos = new System.Drawing.PointF(topRightPos.X + offset.X, topRightPos.Y + offset.Y);
                bottomLeftPos = new System.Drawing.PointF(bottomLeftPos.X + offset.X, bottomLeftPos.Y + offset.Y);
                bottomRightPos = new System.Drawing.PointF(bottomRightPos.X + offset.X, bottomRightPos.Y + offset.Y);
                
                centerPos = Center.newLocation;
                TopLeft.SetPos(topLeftPos);
                TopRight.SetPos(topRightPos);
                BottomLeft.SetPos(bottomLeftPos);
                BottomRight.SetPos(bottomRightPos);
                ringCenter = new System.Drawing.PointF(centerPos.X, centerPos.Y);
            }
        }
        private void onTopLeft(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = new PointF(TopLeft.newLocation.X - topLeftPos.X, TopLeft.newLocation.Y - topLeftPos.Y);
                R = ViewShared.GetTwoPointsDistance(TopLeft.newLocation, ringCenter);
                var newAngle = ViewShared.GetTwoPointAngle(ringCenter, TopLeft.newLocation);
                if (Math.Abs(newAngle - StartAngle) < 300)
                {
                    StartAngle = newAngle;
                }
                else
                {
                    StartAngle = newAngle + 360;
                }
                topLeftPos = new PointF(TopLeft.newLocation.X, TopLeft.newLocation.Y);
                topRightPos = ViewShared.GetPointOnCircle(ringCenter, EndAngle, R);
                bottomLeftPos = ViewShared.GetPointOnCircle(ringCenter, StartAngle, r);

                TopLeft.SetPos(topLeftPos);
                TopRight.SetPos(topRightPos);
                BottomLeft.SetPos(bottomLeftPos);

                ViewShared.log.AddLog($"Start{StartAngle},End{EndAngle}");
            }
        }
        private void onTopRight(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = new PointF(TopRight.newLocation.X - topRightPos.X, TopRight.newLocation.Y - topRightPos.Y);
                R = ViewShared.GetTwoPointsDistance(TopRight.newLocation, ringCenter);
                EndAngle = ViewShared.GetTwoPointAngle(ringCenter, TopRight.newLocation);
                topRightPos = new PointF(TopRight.newLocation.X, TopRight.newLocation.Y);

                topLeftPos = ViewShared.GetPointOnCircle(ringCenter, StartAngle, R);
                bottomRightPos = ViewShared.GetPointOnCircle(ringCenter, EndAngle, r);

                TopLeft.SetPos(topLeftPos);
                TopRight.SetPos(topRightPos);
                BottomRight.SetPos(bottomRightPos);
                ViewShared.log.AddLog($"Start{StartAngle},End{EndAngle}");

            }
        }
        private void onBottomLeft(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = new PointF(BottomLeft.newLocation.X - bottomLeftPos.X, BottomLeft.newLocation.Y - bottomLeftPos.Y);
                r = ViewShared.GetTwoPointsDistance(BottomLeft.newLocation, ringCenter);
                StartAngle = ViewShared.GetTwoPointAngle(ringCenter, BottomLeft.newLocation);
                bottomLeftPos = new PointF(BottomLeft.newLocation.X, BottomLeft.newLocation.Y);
                topLeftPos = ViewShared.GetPointOnCircle(ringCenter, StartAngle, R);
                bottomRightPos = ViewShared.GetPointOnCircle(ringCenter, EndAngle, r);

                TopLeft.SetPos(topLeftPos);
                BottomLeft.SetPos(bottomLeftPos);
                BottomRight.SetPos(bottomRightPos);
            }
        }
        private void onBottomRight(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = new PointF(BottomRight.newLocation.X - bottomRightPos.X, BottomRight.newLocation.Y - bottomRightPos.Y);
                r = ViewShared.GetTwoPointsDistance(BottomRight.newLocation, ringCenter);
                
                EndAngle = ViewShared.GetTwoPointAngle(ringCenter, BottomRight.newLocation);
                bottomRightPos = new PointF(BottomRight.newLocation.X, BottomRight.newLocation.Y);
                topRightPos = ViewShared.GetPointOnCircle(ringCenter, EndAngle, R);
                bottomLeftPos = ViewShared.GetPointOnCircle(ringCenter, StartAngle, r);

                TopRight.SetPos(topRightPos);
                BottomLeft.SetPos(bottomLeftPos);
                BottomRight.SetPos(bottomRightPos);
            }
        }
        public Ring GetRing()
        {
            var ImgPos = ViewShared.picBox.GetImagePos();
            var zoom = ViewShared.picBox.zoomFactor;

            var ring = new Ring();
            ring.CenterX = (centerPos.X - ImgPos.X) / zoom;
            ring.CenterY = (centerPos.Y - ImgPos.Y) / zoom;
            ring.StartAngle = StartAngle;
            ring.EndAngle = EndAngle;
            ring.InnerRadius = r / zoom;
            ring.OuterRadius = R / zoom;

            return ring;
        }
        public void ClearShape()
        {
            clearPoint = true;
            if (TopLeft != null && TopRight != null && BottomLeft != null && BottomRight != null && Center != null)
            {
                ViewShared.picBox.Controls.Remove(TopLeft);
                ViewShared.picBox.Controls.Remove(TopRight);
                ViewShared.picBox.Controls.Remove(BottomLeft);
                ViewShared.picBox.Controls.Remove(BottomRight);
                ViewShared.picBox.Controls.Remove(Center);
            }
            TopLeft = null;
            TopRight = null;
            BottomLeft = null;
            BottomRight = null;
            Center = null;
            ClearPictureBoxControls();
        }

        private void ClearPictureBoxControls()
        {
            // 假设 pictureBox1 是你要操作的 PictureBox 控件
            // 由于在移除控件时会改变 Controls 集合，所以先将子控件复制到一个数组中
            Control[] controlsToRemove = new Control[ViewShared.picBox.Controls.Count];
            ViewShared.picBox.Controls.CopyTo(controlsToRemove, 0);

            foreach (Control control in controlsToRemove)
            {
                // 移除当前子控件
                ViewShared.picBox.Controls.Remove(control);
            }
        }
    }
}
