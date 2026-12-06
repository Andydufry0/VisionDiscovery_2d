using CreateShapeView.Base;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShapeView;
using ShapeView.Base;

namespace ShapeView.CreateShape
{
    public class CreateRect
    {
        public BasePanel TopLeft;
        public BasePanel TopRight;
        public BasePanel BottomLeft;
        public BasePanel BottomRight;
        public BasePanel RectCenter;

        public System.Drawing.PointF rectCenterPos;
        public System.Drawing.PointF topLeftPos;
        public System.Drawing.PointF topRightPos;
        public System.Drawing.PointF bottomLeftPos;
        public System.Drawing.PointF bottomRightPos;

        bool clearPoint;

        public CreateRect()
        {
            Init();
        }
        public void Init()
        {            
            var ImgPos = ViewShared.picBox.GetImagePos();
            var zoom = ViewShared.picBox.zoomFactor;
            var InPos = new System.Drawing.PointF(ViewShared.rectdata.StartX * zoom, ViewShared.rectdata.StartY * zoom);
            var InWidth = ViewShared.rectdata.Width * zoom;
            var InHeight = ViewShared.rectdata.Height * zoom;

            //ViewShared.log.AddLog($"{ViewShared.rectdata.StartX},{ViewShared.rectdata.StartY},{ViewShared.rectdata.Width},{ViewShared.rectdata.Height}");
            if (!ViewShared.type)
            {
                rectCenterPos = new System.Drawing.PointF(500, 500);
                topLeftPos = new System.Drawing.PointF(rectCenterPos.X - 100, rectCenterPos.Y - 100);
                topRightPos = new System.Drawing.PointF(rectCenterPos.X + 100, rectCenterPos.Y - 100);
                bottomLeftPos = new System.Drawing.PointF(rectCenterPos.X - 100, rectCenterPos.Y + 100);
                bottomRightPos = new System.Drawing.PointF(rectCenterPos.X + 100, rectCenterPos.Y + 100);
            }
            else
            {
                rectCenterPos = new System.Drawing.PointF(InPos.X + ImgPos.X + InWidth / 2, InPos.Y + ImgPos.Y + InHeight / 2);
                topLeftPos = new System.Drawing.PointF(InPos.X + ImgPos.X, InPos.Y + ImgPos.Y);
                topRightPos = new System.Drawing.PointF(InPos.X + ImgPos.X + InWidth, InPos.Y + ImgPos.Y);
                bottomLeftPos = new System.Drawing.PointF(InPos.X + ImgPos.X, InPos.Y + ImgPos.Y + InHeight);
                bottomRightPos = new System.Drawing.PointF(InPos.X + ImgPos.X + InWidth, InPos.Y + ImgPos.Y + InHeight);
                //ViewShared.log.AddLog($"----{rectCenterPos},{topLeftPos},{topRightPos},{bottomLeftPos},{bottomRightPos}");
            }

            TopLeft = new BasePanel(topLeftPos);
            TopRight = new BasePanel(topRightPos);
            BottomLeft = new BasePanel(bottomLeftPos);
            BottomRight = new BasePanel(bottomRightPos);
            RectCenter = new BasePanel(rectCenterPos);

            ViewShared.picBox.Controls.Add(TopLeft);
            TopLeft.BringToFront();
            ViewShared.picBox.Controls.Add(TopRight);
            TopRight.BringToFront();
            ViewShared.picBox.Controls.Add(BottomLeft);
            BottomLeft.BringToFront();
            ViewShared.picBox.Controls.Add(BottomRight);
            BottomRight.BringToFront();
            ViewShared.picBox.Controls.Add(RectCenter);
            RectCenter.BringToFront();

            RectCenter.MouseMove += onRectCenter;
            TopLeft.MouseMove += onTopLeft;
            TopRight.MouseMove += onTopRight;
            BottomLeft.MouseMove += onBottomLeft;
            BottomRight.MouseMove += onBottomRight;
            ViewShared.picBox.Paint += RectPaint;

            ViewShared.picBox.shapes = Shapes.Rect;
        }

        private void RectPaint(object sender, PaintEventArgs e)
        {
            if (clearPoint)
            {
                ViewShared.picBox.pointFsData = Enumerable.Repeat(new PointF(0, 0), 5).ToArray();
            }
            else
            {
                ViewShared.picBox.pointFsData = new PointF[] { topLeftPos, topRightPos, bottomRightPos, bottomLeftPos, topLeftPos };
            }
        }
        private void onRectCenter(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = new PointF(RectCenter.newLocation.X - rectCenterPos.X, RectCenter.newLocation.Y - rectCenterPos.Y);
                topLeftPos = new System.Drawing.PointF(topLeftPos.X + offset.X, topLeftPos.Y + offset.Y);
                topRightPos = new System.Drawing.PointF(topRightPos.X + offset.X, topRightPos.Y + offset.Y);
                bottomLeftPos = new System.Drawing.PointF(bottomLeftPos.X + offset.X, bottomLeftPos.Y + offset.Y);
                bottomRightPos = new System.Drawing.PointF(bottomRightPos.X + offset.X, bottomRightPos.Y + offset.Y);
                TopLeft.SetPos(topLeftPos);
                TopRight.SetPos(topRightPos);
                BottomLeft.SetPos(bottomLeftPos);
                BottomRight.SetPos(bottomRightPos);
                rectCenterPos = RectCenter.newLocation;

                var rect = GetRect();
            }
        }
        private void onTopLeft(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = new PointF(TopLeft.newLocation.X - topLeftPos.X, TopLeft.newLocation.Y - topLeftPos.Y);
                topRightPos = new System.Drawing.PointF(topRightPos.X, topRightPos.Y + offset.Y);
                bottomLeftPos = new System.Drawing.PointF(bottomLeftPos.X + offset.X, bottomLeftPos.Y);
                rectCenterPos = new System.Drawing.PointF((topLeftPos.X + topRightPos.X) / 2, (topLeftPos.Y + bottomLeftPos.Y) / 2);

                TopRight.SetPos(topRightPos);
                BottomLeft.SetPos(bottomLeftPos);
                RectCenter.SetPos(rectCenterPos);
                topLeftPos = TopLeft.newLocation;

                var rect = GetRect();
            }

        }
        private void onTopRight(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = new PointF(TopRight.newLocation.X - topRightPos.X, TopRight.newLocation.Y - topRightPos.Y);
                topLeftPos = new System.Drawing.PointF(topLeftPos.X, topLeftPos.Y + offset.Y);
                bottomRightPos = new System.Drawing.PointF(bottomRightPos.X + offset.X, bottomRightPos.Y);
                rectCenterPos = new System.Drawing.PointF((topLeftPos.X + topRightPos.X) / 2, (topLeftPos.Y + bottomLeftPos.Y) / 2);

                TopLeft.SetPos(topLeftPos);
                BottomRight.SetPos(bottomRightPos);
                RectCenter.SetPos(rectCenterPos);
                topRightPos = TopRight.newLocation;

                var rect = GetRect();
            }
        }
        private void onBottomLeft(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = new PointF(BottomLeft.newLocation.X - bottomLeftPos.X, BottomLeft.newLocation.Y - bottomLeftPos.Y);
                topLeftPos = new System.Drawing.PointF(topLeftPos.X + offset.X, topLeftPos.Y);
                bottomRightPos = new System.Drawing.PointF(bottomRightPos.X, bottomRightPos.Y + offset.Y);
                rectCenterPos = new System.Drawing.PointF((topLeftPos.X + topRightPos.X) / 2, (topLeftPos.Y + bottomLeftPos.Y) / 2);

                TopLeft.SetPos(topLeftPos);
                BottomRight.SetPos(bottomRightPos);
                RectCenter.SetPos(rectCenterPos);
                bottomLeftPos = BottomLeft.newLocation;

                var rect = GetRect();
            }
        }
        private void onBottomRight(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var offset = new PointF(BottomRight.newLocation.X - bottomRightPos.X, BottomRight.newLocation.Y - bottomRightPos.Y);
                topRightPos = new System.Drawing.PointF(topRightPos.X + offset.X, topRightPos.Y);
                bottomLeftPos = new System.Drawing.PointF(bottomLeftPos.X, bottomLeftPos.Y + offset.Y);
                rectCenterPos = new System.Drawing.PointF((topLeftPos.X + topRightPos.X) / 2, (topLeftPos.Y + bottomLeftPos.Y) / 2);

                TopRight.SetPos(topRightPos);
                BottomLeft.SetPos(bottomLeftPos);
                RectCenter.SetPos(rectCenterPos);
                bottomRightPos = BottomRight.newLocation;

                var rect = GetRect();
            }
        }

        public Rect GetRect()
        {
            var ImgPos = ViewShared.picBox.GetImagePos();
            var zoom = ViewShared.picBox.zoomFactor;
            Rect result = new Rect();
            result.StartX = (int)(((topLeftPos.X - ImgPos.X)) / zoom);
            result.StartY = (int)(((topLeftPos.Y - ImgPos.Y)) / zoom);
            result.Width = (int)(Math.Abs(topLeftPos.X - topRightPos.X) / zoom);
            result.Height = (int)(Math.Abs(topLeftPos.Y - bottomLeftPos.Y) / zoom);
            ViewShared.log.AddLog($"{result.StartX},{result.StartY},{result.Width},{result.Height}");
            return result;

            //var Width = Math.Abs(TopLeft.GetPanelPos().X - TopRight.GetPanelPos().X);
            //var Height = Math.Abs(TopLeft.GetPanelPos().Y - BottomLeft.GetPanelPos().Y);

            //PointF[] resultPoints = new PointF[4];
            //resultPoints[0] = TopLeft.GetPanelPos();
            //resultPoints[1] = TopRight.GetPanelPos();
            //resultPoints[2] = BottomLeft.GetPanelPos();
            //resultPoints[3] = BottomRight.GetPanelPos();

            //GraphicsPath path = new GraphicsPath();
            //path.AddLines(resultPoints);
            //RectangleF rectF = path.GetBounds();
            //Rectangle rect = Rectangle.Round(rectF);
            //return new Rect(rect.X, rect.Y, rect.Width, rect.Height);
        }
        public void ClearShape()
        {
            clearPoint = true;
            if (TopLeft != null && TopRight != null && BottomLeft != null && BottomRight != null && RectCenter != null)
            {
                ViewShared.picBox.Controls.Remove(TopLeft);
                ViewShared.picBox.Controls.Remove(TopRight);
                ViewShared.picBox.Controls.Remove(BottomLeft);
                ViewShared.picBox.Controls.Remove(BottomRight);
                ViewShared.picBox.Controls.Remove(RectCenter);
            }
            TopLeft = null;
            TopRight = null;
            BottomLeft = null;
            BottomRight = null;
            RectCenter = null;

            // 同 CreateRotateRect：解除 Paint 订阅并清空轮廓点，避免残留框线 / 左上角退化绿线 / 重复订阅泄漏
            if (ViewShared.picBox != null)
            {
                ViewShared.picBox.Paint -= RectPaint;
                ViewShared.picBox.pointFsData = null;
                ViewShared.picBox.Invalidate();
            }
        }
        public void RecoverRect()
        {
            Init();
        }
    }
}