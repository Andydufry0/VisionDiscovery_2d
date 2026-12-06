using CreateShapeView.Base;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShapeView;
using System.Security.Cryptography;
using ShapeView.Base;

namespace ShapeView.CreateShape
{
    public class CreateRotateRect
    {
        public BasePanel TopLeft;
        public BasePanel TopRight;
        public BasePanel BottomLeft;
        public BasePanel BottomRight;
        public BasePanel Center;
        public BasePanel RotateAngle;

        public System.Drawing.PointF centerPos;
        public System.Drawing.PointF topLeftPos;
        public System.Drawing.PointF topRightPos;
        public System.Drawing.PointF bottomLeftPos;
        public System.Drawing.PointF bottomRightPos; 
        public System.Drawing.PointF rotateAnglePos;

        private float topLeftAngle;
        private float topRightAngle;
        private float bottomLeftAngle;
        private float bottomRightAngle;
        private float rotateAngle;
        private float topLeftRadius;
        private float topRightRadius;
        private float bottomLeftRadius;
        private float bottomRightRadius;
        private float rotateAngleRadius;

        bool clearPoint;
        public CreateRotateRect()
        {
            Init();
        }
        public void Init()
        {

            if (ViewShared.type)
            {
                var ImgPos = ViewShared.picBox.GetImagePos();
                var zoom = ViewShared.picBox.zoomFactor;
                centerPos = new System.Drawing.PointF(ViewShared.rotaterectdata.X * zoom + ImgPos.X, ViewShared.rotaterectdata.Y * zoom + ImgPos.Y);
                var width = ViewShared.rotaterectdata.Width * zoom;
                var height = ViewShared.rotaterectdata.Height * zoom;
                var angle = ViewShared.rotaterectdata.Angle;
                
                var ScrTopLeftPos = new System.Drawing.PointF(centerPos.X - width / 2, centerPos.Y - height / 2);
                var r1 = ViewShared.GetTwoPointsDistance(centerPos, ScrTopLeftPos);
                var angle1 = ViewShared.GetTwoPointAngle(centerPos, ScrTopLeftPos);
                topLeftPos = ViewShared.GetPointOnCircle(new PointF(centerPos.X, centerPos.Y), angle1 + angle, r1);

                var ScrTopRightPos = new System.Drawing.PointF(centerPos.X + width / 2, centerPos.Y - height / 2);
                var r2 = ViewShared.GetTwoPointsDistance(centerPos, ScrTopRightPos);
                var angle2 = ViewShared.GetTwoPointAngle(centerPos, ScrTopRightPos);
                topRightPos = ViewShared.GetPointOnCircle(new PointF(centerPos.X, centerPos.Y), angle2 + angle, r2);

                var ScrBottomLeftPos = new System.Drawing.PointF(centerPos.X - width / 2, centerPos.Y + height / 2);
                var r3 = ViewShared.GetTwoPointsDistance(centerPos, ScrBottomLeftPos);
                var angle3 = ViewShared.GetTwoPointAngle(centerPos, ScrBottomLeftPos);
                bottomLeftPos = ViewShared.GetPointOnCircle(new PointF(centerPos.X, centerPos.Y), angle3 + angle, r3);

                var ScrBottomRightPos = new System.Drawing.PointF(centerPos.X + width / 2, centerPos.Y + height / 2);
                var r4 = ViewShared.GetTwoPointsDistance(centerPos, ScrBottomRightPos);
                var angle4 = ViewShared.GetTwoPointAngle(centerPos, ScrBottomRightPos);
                bottomRightPos = ViewShared.GetPointOnCircle(new PointF(centerPos.X, centerPos.Y), angle4 + angle, r4);

                var ScrRotatePos = new System.Drawing.PointF(centerPos.X, centerPos.Y - height);
                var r5 = ViewShared.GetTwoPointsDistance(centerPos, ScrRotatePos);
                var angle5 = ViewShared.GetTwoPointAngle(centerPos, ScrRotatePos);
                rotateAnglePos = ViewShared.GetPointOnCircle(new PointF(centerPos.X, centerPos.Y), angle5 + angle, r5);

            }
            else
            {
                centerPos = new System.Drawing.PointF(300,300);
                topLeftPos = new System.Drawing.PointF(centerPos.X - 100, centerPos.Y - 100);
                topRightPos = new System.Drawing.PointF(centerPos.X + 100, centerPos.Y - 100);
                bottomLeftPos = new System.Drawing.PointF(centerPos.X - 100, centerPos.Y + 100);
                bottomRightPos = new System.Drawing.PointF(centerPos.X + 100, centerPos.Y + 100);
                rotateAnglePos = new System.Drawing.PointF(centerPos.X, centerPos.Y - 200);
            }




            TopLeft = new BasePanel(topLeftPos);
            TopRight = new BasePanel(topRightPos);
            BottomLeft = new BasePanel(bottomLeftPos);
            BottomRight = new BasePanel(bottomRightPos);
            Center = new BasePanel(centerPos);
            RotateAngle=new BasePanel(rotateAnglePos);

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
            ViewShared.picBox.Controls.Add(RotateAngle);
            RotateAngle.BringToFront();

            GetRadiusAngle();

            Center.MouseMove += onRectCenter;
            TopLeft.MouseMove += onTopLeft;
            TopRight.MouseMove += onTopRight;
            BottomLeft.MouseMove += onBottomLeft;
            BottomRight.MouseMove += onBottomRight;
            RotateAngle.MouseMove += onRotateAngle;
            ViewShared.picBox.Paint += RectPaint;

            // ① 告诉 PicBox 用折线绘制本形状轮廓（与 CreateRect 一致；缺这句轮廓类型对不上）。
            ViewShared.picBox.shapes = Shapes.RotateRect;

            // ② 先把轮廓点算好（不等首次 Paint），避免首帧拿不到点而画不出框
            ViewShared.picBox.pointFsData = new PointF[] { topLeftPos, topRightPos, bottomRightPos, bottomLeftPos, topLeftPos };

            // ③ 必须整体重绘一次：轮廓点 pointFsData 是在 Paint 事件里才算出来的，
            //    而新增手柄只会把那几块 20×20 的区域标脏，重绘被裁剪到手柄那一小块，
            //    手柄之间的连线就画不出来（表现为「只有几个红点、没有连线」）。
            ViewShared.picBox.Invalidate();
        }
        private void GetRadiusAngle()
        {
            rotateAngle=ViewShared.GetTwoPointAngle(centerPos, rotateAnglePos);
            rotateAngleRadius = ViewShared.GetTwoPointsDistance(centerPos, rotateAnglePos);
            topLeftAngle = ViewShared.GetTwoPointAngle(centerPos, topLeftPos);
            topLeftRadius = ViewShared.GetTwoPointsDistance(centerPos, topLeftPos);
            topRightAngle = ViewShared.GetTwoPointAngle(centerPos, topRightPos);
            topRightRadius = ViewShared.GetTwoPointsDistance(centerPos, topRightPos);
            bottomLeftAngle = ViewShared.GetTwoPointAngle(centerPos, bottomLeftPos);
            bottomLeftRadius = ViewShared.GetTwoPointsDistance(centerPos, bottomLeftPos);
            bottomRightAngle = ViewShared.GetTwoPointAngle(centerPos, bottomRightPos);
            bottomRightRadius = ViewShared.GetTwoPointsDistance(centerPos, bottomRightPos);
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
                centerPos = new PointF((float)(topLeftPos.X + topRightPos.X + bottomLeftPos.X + bottomRightPos.X) / 4,
                                       (float)(topLeftPos.Y + topRightPos.Y + bottomLeftPos.Y + bottomRightPos.Y) / 4);

                var offset = new PointF(Center.newLocation.X - centerPos.X, Center.newLocation.Y - centerPos.Y);
                topLeftPos = new System.Drawing.PointF(topLeftPos.X + offset.X, topLeftPos.Y + offset.Y);
                topRightPos = new System.Drawing.PointF(topRightPos.X + offset.X, topRightPos.Y + offset.Y);
                bottomLeftPos = new System.Drawing.PointF(bottomLeftPos.X + offset.X, bottomLeftPos.Y + offset.Y);
                bottomRightPos = new System.Drawing.PointF(bottomRightPos.X + offset.X, bottomRightPos.Y + offset.Y);
                rotateAnglePos = new System.Drawing.PointF(rotateAnglePos.X + offset.X, rotateAnglePos.Y + offset.Y);
                TopLeft.SetPos(topLeftPos);
                TopRight.SetPos(topRightPos);
                BottomLeft.SetPos(bottomLeftPos);
                BottomRight.SetPos(bottomRightPos);
                RotateAngle.SetPos(rotateAnglePos);
                centerPos = Center.newLocation;

                GetRadiusAngle();
            }
        }
        private void onTopLeft(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                topRightPos = GetFoot(TopLeft.newLocation, topRightPos, bottomRightPos);
                bottomLeftPos = GetFoot(TopLeft.newLocation, bottomLeftPos, bottomRightPos);


                TopRight.SetPos(topRightPos);
                BottomLeft.SetPos(bottomLeftPos);
                topLeftPos =TopLeft.newLocation;
                GetSetCenter();
                GetRadiusAngle();
            }
        }
        private void onTopRight(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                topLeftPos = GetFoot(TopRight.newLocation, topLeftPos, bottomLeftPos);
                bottomRightPos = GetFoot(TopRight.newLocation, bottomLeftPos, bottomRightPos);

                TopLeft.SetPos(topLeftPos);
                BottomRight.SetPos(bottomRightPos);
                topRightPos = TopRight.newLocation;
                GetSetCenter();
                GetRadiusAngle();
            }
        }
        private void onBottomLeft(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                topLeftPos = GetFoot(BottomLeft.newLocation, topLeftPos, topRightPos);
                bottomRightPos = GetFoot(BottomLeft.newLocation, topRightPos, bottomRightPos);

                TopLeft.SetPos(topLeftPos);
                BottomRight.SetPos(bottomRightPos);
                bottomLeftPos = BottomLeft.newLocation;
                GetSetCenter();
                GetRadiusAngle();
            }
        }
        private void onBottomRight(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                bottomLeftPos = GetFoot(BottomRight.newLocation, topLeftPos, bottomLeftPos);
                topRightPos = GetFoot(BottomRight.newLocation, topRightPos, topLeftPos);

                BottomLeft.SetPos(bottomLeftPos);
                TopRight.SetPos(topRightPos);
                bottomRightPos = BottomRight.newLocation;
                GetSetCenter();
                GetRadiusAngle();
            }
        }
        private void onRotateAngle(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                float diffAngle = ViewShared.GetTwoPointAngle(centerPos, RotateAngle.newLocation) - rotateAngle;
                topLeftPos = ViewShared.GetPointOnCircle(centerPos, topLeftAngle + diffAngle, topLeftRadius);
                topRightPos=ViewShared.GetPointOnCircle(centerPos, topRightAngle + diffAngle, topRightRadius);
                bottomLeftPos = ViewShared.GetPointOnCircle(centerPos, bottomLeftAngle + diffAngle, bottomLeftRadius);
                bottomRightPos=ViewShared.GetPointOnCircle(centerPos, bottomRightAngle + diffAngle, bottomRightRadius);
                rotateAnglePos = ViewShared.GetPointOnCircle(centerPos, rotateAngle + diffAngle, rotateAngleRadius);

                TopLeft.SetPos(topLeftPos);
                TopRight.SetPos(topRightPos);
                BottomLeft.SetPos(bottomLeftPos);
                BottomRight.SetPos(bottomRightPos);
                RotateAngle.SetPos(rotateAnglePos);
                Center.SetPos(new PointF(centerPos.X, centerPos.Y));
            }
        }
        /// <summary>
        /// 用向量投影法求点 A 在直线 BC 上的垂足。
        /// 比斜率法更稳定，不会出现旋转角度导致的浮点跳变。
        /// </summary>
        public static PointF GetFoot(PointF A, PointF B, PointF C)
        {
            // 向量 BC
            float bcx = C.X - B.X;
            float bcy = C.Y - B.Y;
            // 向量 BA
            float bax = A.X - B.X;
            float bay = A.Y - B.Y;

            float lenSq = bcx * bcx + bcy * bcy;
            if (lenSq < 1e-6f) // B 和 C 几乎重合，无法投影
            {
                return new PointF(B.X, B.Y);
            }

            // t = dot(BA, BC) / dot(BC, BC)
            float t = (bax * bcx + bay * bcy) / lenSq;

            // 垂足 = B + t * BC
            return new PointF(B.X + t * bcx, B.Y + t * bcy);
        }
        private void GetSetCenter()
        {
            centerPos = new PointF((float)(topLeftPos.X + topRightPos.X + bottomLeftPos.X + bottomRightPos.X) / 4,
                                   (float)(topLeftPos.Y + topRightPos.Y + bottomLeftPos.Y + bottomRightPos.Y) / 4);
            Center.SetPos(centerPos);

            rotateAnglePos = CalculateNewPoint(topLeftPos, bottomLeftPos, centerPos, ViewShared.GetTwoPointsDistance(topLeftPos, bottomLeftPos));
            RotateAngle.SetPos(rotateAnglePos);
        }
        // 计算C点沿直线方向，距离d的一个新点的坐标
        private PointF CalculateNewPoint(PointF A, PointF B, PointF C, double distance)
        {
            // 计算向量 AB
            double dx = B.X - A.X;
            double dy = B.Y - A.Y;
            double magnitude = Math.Sqrt(dx * dx + dy * dy);
            
            // 防止除零：如果 A 和 B 几乎重合，返回 C 点本身
            if (magnitude < 1e-6)
            {
                return new PointF(C.X, C.Y);
            }

            // 单位方向向量
            double unitVectorX = dx / magnitude;
            double unitVectorY = dy / magnitude;

            // C点沿直线反方向的点
            PointF newPoint = new PointF(
                (float)(C.X - distance * unitVectorX),
                (float)(C.Y - distance * unitVectorY)
            );
            return newPoint;
        }

        public RotateRect GetShape()
        {
            var ImgPos = ViewShared.picBox.GetImagePos();
            var zoom = ViewShared.picBox.zoomFactor;

            RotateRect rotaterect = new RotateRect();
            rotaterect.X = (int)((centerPos.X - ImgPos.X) / zoom);
            rotaterect.Y = (int)((centerPos.Y - ImgPos.Y) / zoom);
            rotaterect.Width = (int)(ViewShared.GetTwoPointsDistance(topLeftPos, topRightPos) / zoom);
            rotaterect.Height=(int)(ViewShared.GetTwoPointsDistance (bottomLeftPos, topLeftPos)/zoom);
            rotaterect.Angle = (float)(Math.Atan2(topRightPos.Y - topLeftPos.Y, topRightPos.X - topLeftPos.X) * (180 / Math.PI));
            return rotaterect;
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
                ViewShared.picBox.Controls.Remove(RotateAngle);
            }
            TopLeft = null;
            TopRight = null;
            BottomLeft = null;
            BottomRight = null;
            Center = null;
            RotateAngle = null;

            // 关键：必须解除 Paint 订阅并清空轮廓点。
            // 否则 PicBox 每次重绘仍会跑本实例的 RectPaint（clearPoint=true → pointFsData 全设成 (0,0)），
            // 于是画面左上角被画出一团退化绿线，且每次 Create 都会重复挂一个 Paint 造成泄漏。
            if (ViewShared.picBox != null)
            {
                ViewShared.picBox.Paint -= RectPaint;
                ViewShared.picBox.pointFsData = null;
                ViewShared.picBox.Invalidate();
            }
        }

    }
}
