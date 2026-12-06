using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ShapeView.Base;
using ShapeView.CreateShape;

namespace ShapeView
{
    public class ViewShared
    {
        public static PicBox picBox;
        public static CreateRect rect { get; set; } = null;
        public static CreateRotateRect rotateRect { get; set; } = null;
        public static CreateCircle circle { get; set; } = null;
        public static CreatePolygon polygon { get; set; } = null;
        public static CreateRing ring { get; set; } = null;

        public static Circle circledata;
        public static RotateRect rotaterectdata;
        public static Rect rectdata;
        public static Ring ringdata;
        public static Polygon polygondata;
        public static bool type = true;


        public static Rect getRect;
        public static Rect getPolygon;
        public static Shapes shape;
        public static LogUserControl log;

        public static PointF GetPointOnCircle(PointF center, float angle, float r)
        {
            PointF circlePoint = new PointF(
                (float)(center.X + r * Math.Cos((float)Math.PI * angle / 180)),
                (float)(center.Y + r * Math.Sin((float)Math.PI * angle / 180))
            );
            return circlePoint;
        }
        public static float GetTwoPointsDistance(PointF point1, PointF point2)
        {
            // 计算两点之间的水平和垂直距离
            float deltaX = point2.X - point1.X;
            float deltaY = point2.Y - point1.Y;
            // 使用欧几里得距离公式计算距离
            float distance = (float)Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
            return distance;
        }
        public static float GetTwoPointAngle(PointF center, PointF point)
        {
            // 使用 Math.Atan2 计算两点与水平线的夹角，返回的是弧度
            float angleInRadians = (float)Math.Atan2(point.Y - center.Y, point.X - center.X);

            // 将弧度转换为角度
            float angleInDegrees = angleInRadians * 180f / (float)Math.PI;

            // 由于角度范围是从 -180 到 180，若需要返回0到360度之间，可以调整
            if (angleInDegrees < 0)
            {
                angleInDegrees += 360f;
            }
            return angleInDegrees;
        }
        public static void CreateShape(Shapes shape, Image img)
        {
            ViewShared.shape = shape;
            new Form1(img).ShowDialog();
        }

    }

    public struct Rect
    {
        public int StartX;
        public int StartY;
        public int Width;
        public int Height;
        public Rect(int startX, int startY, int width, int height)
        {
            StartX = startX;
            StartY = startY;
            Width = width;
            Height = height;
        }
    }
    public struct RotateRect
    {
        public int X;
        public int Y;
        public int Width;
        public int Height;
        public float Angle;
        public RotateRect(int X, int Y, int Width, int Height, float Angle)
        {
            this.X = X;
            this.Y = Y;
            this.Width = Width;
            this.Height = Height;
            this.Angle = Angle;
        }
    }
    public struct Circle
    {
        public float CenterX;
        public float CenterY;
        public float Radius;
        public Circle(float CenterX, float CenterY, float Radius)
        {
            this.CenterX = CenterX;
            this.CenterY = CenterY;
            this.Radius = Radius;
        }

    }
    public struct Polygon
    {
        public Point[] points;
        public Polygon(Point[] points)
        {
            this.points = points;
        }
    }
    public struct Ring
    {
        public float CenterX;
        public float CenterY;
        public float OuterRadius;
        public float InnerRadius;
        public float StartAngle;
        public float EndAngle;
        public Ring(float centerX, float centerY, float outerRadius, float innerRadius, float startAngle, float endAngle)
        {
            CenterX = centerX;
            CenterY = centerY;
            OuterRadius = outerRadius;
            InnerRadius = innerRadius;
            StartAngle = startAngle;
            EndAngle = endAngle;
        }
    }
    public enum Shapes
    {
        Rect,        // 普通矩形
        RotateRect,   // 旋转矩形
        Circle,
        Polygon,
        Ring,
    }

}
