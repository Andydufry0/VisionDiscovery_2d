using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Web;
using System.Windows.Forms;
using System.Reflection;
using ShapeView;

namespace ShapeView.Base
{
public class PicBox : PictureBox
{
    public float zoomFactor = 1.0f; // 默认缩放因子
    public PointF imagePosition; // 图像位置
    private bool isDragging = false; // 标记是否正在拖动
    private Point lastMousePosition; // 上次鼠标位置
    private bool initialLoad = true;
    public event Action<Image> sendPicBoxImage; // 事件声明
    public event Action<string> sendPicBoxTitle; // 事件声明

    private float canvasOffsetX = 0;  // X轴方向画布偏移量，确定网格起始X位置
    private float canvasOffsetY = 0;  // Y轴方向画布偏移量，确定网格起始Y位置
    public PointF[] pointFsData { get; set; } = null;
    public Circle circleData { get; set; }
    public Ring ringData{ get; set; }
    public Shapes shapes { get; set; }

    public PicBox()
    {
        this.Dock = DockStyle.Fill;
        this.MouseWheel += OnMouseWheel;
        this.MouseClick += OnMouseClick;
        this.DoubleClick += OnDoubleClick;
        this.MouseDown += OnMouseDown;
        this.MouseMove += OnMouseMove;
        this.MouseUp += OnMouseUp;
        this.DoubleBuffered = true; // 减少闪烁
        this.SizeMode = PictureBoxSizeMode.Normal; // 禁用自动缩放
        this.BackColor = Color.FromArgb(32, 32, 32);

    }
    // 重写 Image 属性
    public new Image Image
    {
        get => base.Image;
        set
        {
            base.Image = value;
            initialLoad = true;   // 换图后按当前控件尺寸重新适应一次
            SetInitialZoom();
            Invalidate(); // 触发重绘以显示新图像
        }
    }


    public void InvalidateAdd()
    {
        OnDoubleClick(null,null);
    }
    private void SetInitialZoom()
    {
        // 控件还没布局完（尺寸为 0）时不算，等真正绘制时再按最终尺寸算
        if (Image != null && ClientSize.Width > 0 && ClientSize.Height > 0)
        {
            // 计算图像缩放因子以适应控件大小（取宽高比例的较小值 = 保持原比例完整显示，不拉伸）
            float fitWidthScale = (float)ClientSize.Width / Image.Width;
            float fitHeightScale = (float)ClientSize.Height / Image.Height;
            zoomFactor = Math.Min(fitWidthScale, fitHeightScale);
            imagePosition = new PointF(0, 0); // 重置图像位置
        }
    }
    // Control 里 Paint 事件对应的键（不同 .NET 版本字段名不同，这里按名字找一次并缓存）
    private static readonly object PaintEventKey = FindPaintEventKey();

    private static object FindPaintEventKey()
    {
        foreach (FieldInfo f in typeof(Control).GetFields(BindingFlags.Static | BindingFlags.NonPublic))
        {
            if (f.FieldType == typeof(object) &&
                f.Name.IndexOf("paint", StringComparison.OrdinalIgnoreCase) >= 0)
                return f.GetValue(null);
        }
        return null;
    }

    /// <summary>
    /// 触发 Paint 事件（形状模块订阅它来刷新轮廓点）。
    /// 不用 base.OnPaint 来触发：那样会把图片按原始像素尺寸先画一遍，既多余又会让大图"撑满一闪"。
    /// </summary>
    private void RaisePaintEvent(PaintEventArgs e)
    {
        if (PaintEventKey == null) return;
        PaintEventHandler handler = (PaintEventHandler)Events[PaintEventKey];
        if (handler != null) handler(this, e);
    }

    protected override void OnPaint(PaintEventArgs pe)
    {
        // 先让订阅者（形状模块）刷新轮廓点，再用最新的点绘制
        RaisePaintEvent(pe);

        // 画面（背景 + 网格 + 缩放后的图 + 形状）完全由这里自己绘制
        // 清除背景
        pe.Graphics.Clear(BackColor);

        // 图像左上角（网格原点跟着图像走，拖动时网格和图像一起动）
        PointF imgTopLeft = Image != null ? GetImagePos() : new PointF(0, 0);
        canvasOffsetX = imgTopLeft.X;
        canvasOffsetY = imgTopLeft.Y;

        // 绘制网格背景（移到判断图片是否为空之前，确保初始启动也能绘制网格）
        DrawGrid(pe.Graphics, ClientSize.Width, ClientSize.Height);

        if (Image != null)
        {
            // 计算图像大小和位置
            float imageWidth = Image.Width;
            float imageHeight = Image.Height;
            // 换图后的第一次绘制：按控件当前实际大小适应（保持原比例，不拉伸）
            if (initialLoad && ClientSize.Width > 0 && ClientSize.Height > 0)
            {
                float fitWidthScale = (float)ClientSize.Width / imageWidth;
                float fitHeightScale = (float)ClientSize.Height / imageHeight;
                float fitScale = Math.Min(fitWidthScale, fitHeightScale);

                zoomFactor = fitScale;
                initialLoad = false; // 重置初始加载标志
            }
            // 应用缩放因子
            float zoomedWidth = imageWidth * zoomFactor;
            float zoomedHeight = imageHeight * zoomFactor;

            // 计算图像在控件中的位置
            float x = (ClientSize.Width - zoomedWidth) / 2 + imagePosition.X;
            float y = (ClientSize.Height - zoomedHeight) / 2 + imagePosition.Y;
            // 绘制图像
            pe.Graphics.DrawImage(Image, new RectangleF(x, y, zoomedWidth, zoomedHeight));
        }

        switch (shapes)
        {
            case Shapes.Rect:
            case Shapes.RotateRect:
            case Shapes.Polygon:
                DrawLine(pe.Graphics, pointFsData);
                break;
            case Shapes.Circle:
                DrawCircle(pe.Graphics, circleData);
                break;
                case Shapes.Ring:
                DrawRing(pe.Graphics, ringData);
                break;
            default:
                break;
        }
        // 注意：这里绝对不能再调 Invalidate()，否则每画一帧又排一帧，形成死循环、CPU 打满、拖动卡顿
    }
    private void DrawGrid(Graphics g, int width, int height)
    {
        Color gridColor = Color.Black;
        float increment = 50 * zoomFactor;  // 计算网格间隔，受缩放比例影响
        if (increment < 1f) increment = 1f; // 防止间隔为 0 时 for 循环变成死循环
        using (Pen pen1 = new Pen(Color.FromArgb(30, gridColor)))  // 透明度较低的网格线
        {
            using (Pen pen2 = new Pen(Color.FromArgb(65, gridColor)))  // 更明显的网格线
            {
                int n = 5 - (int)(canvasOffsetX / increment);
                // 绘制水平网格线
                for (float f = canvasOffsetX % increment; f < width; f += increment)
                {
                    g.DrawLine((n++ % 5 == 0 ? pen2 : pen1), f, 0, f, height);
                }
                n = 5 - (int)(canvasOffsetY / increment);
                // 绘制垂直网格线
                for (float f = canvasOffsetY % increment; f < height; f += increment)
                {
                    g.DrawLine((n++ % 5 == 0 ? pen2 : pen1), 0, f, width, f);
                }
                // 绘制原点相关线（这里简单示例，可根据实际需求调整逻辑）
                pen1.Color = Color.FromArgb(120, gridColor);
                g.DrawLine(pen1, canvasOffsetX, 0, canvasOffsetX, height);
                g.DrawLine(pen1, 0, canvasOffsetY, width, canvasOffsetY);
            }
        }
    }
    private void DrawLine(Graphics g, PointF[] points)
    {
        if (points != null)
        {
            if (points.Length > 0)
            {
                if (points.Length < 2) { return; }
                Pen pen = new Pen(Color.SpringGreen, 2);
                // 方案②：pointFsData 已是屏幕坐标，直接绘制，不再 +10
g.DrawLines(pen, points);
                pen.Dispose();
            }
        }
    }
    private void DrawCircle(Graphics g, Circle circle)
    {
        if (circle.Radius > 0) 
        {
            // 创建一个红色的画笔，宽度为 5 像素
            Pen pen = new Pen(Color.SpringGreen, 5);
            // 绘制圆，使用 Circle 结构体的属性
            g.DrawEllipse(pen, circle.CenterX - circle.Radius, circle.CenterY - circle.Radius, 2 * circle.Radius, 2 * circle.Radius);
            // 释放画笔资源
            pen.Dispose();
        }

    }
    private void DrawRing(Graphics g, Ring ring)
    {
        if (ring.OuterRadius <= 0) return;

        // 创建画笔对象
        Pen pen = new Pen(Color.SpringGreen, 5);  // 画笔颜色为 SpringGreen，宽度为 5

        // 已知圆心坐标、外半径、内半径、起始角度和结束角度
        int cx = (int)ring.CenterX;         // 圆心 X 坐标
        int cy = (int)ring.CenterY;         // 圆心 Y 坐标
        int outerRadius = (int)ring.OuterRadius;  // 外半径
        int innerRadius = (int)ring.InnerRadius;  // 内半径
        float startAngle = ring.StartAngle;   // 起始角度
        float sweepAngle = ring.EndAngle - ring.StartAngle;  // 弧度范围

        // 计算外圆弧的外接矩形
        Rectangle outerRect = new Rectangle(cx - outerRadius, cy - outerRadius, 2 * outerRadius, 2 * outerRadius);
        // 计算内圆弧的外接矩形
        Rectangle innerRect = new Rectangle(cx - innerRadius, cy - innerRadius, 2 * innerRadius, 2 * innerRadius);

        // 绘制外圆弧
        g.DrawArc(pen, outerRect, startAngle, sweepAngle);
        // 绘制内圆弧
        g.DrawArc(pen, innerRect, startAngle, sweepAngle);

        // 计算外圆弧起始和结束点的坐标
        Point outerStart = new Point(
            (int)(cx + outerRadius * Math.Cos(Math.PI * startAngle / 180)),
            (int)(cy + outerRadius * Math.Sin(Math.PI * startAngle / 180))
        );
        Point outerEnd = new Point(
            (int)(cx + outerRadius * Math.Cos(Math.PI * (startAngle + sweepAngle) / 180)),
            (int)(cy + outerRadius * Math.Sin(Math.PI * (startAngle + sweepAngle) / 180))
        );

        // 计算内圆弧起始和结束点的坐标
        Point innerStart = new Point(
            (int)(cx + innerRadius * Math.Cos(Math.PI * startAngle / 180)),
            (int)(cy + innerRadius * Math.Sin(Math.PI * startAngle / 180))
        );
        Point innerEnd = new Point(
            (int)(cx + innerRadius * Math.Cos(Math.PI * (startAngle + sweepAngle) / 180)),
            (int)(cy + innerRadius * Math.Sin(Math.PI * (startAngle + sweepAngle) / 180))
        );

        // 连接内外圆弧的边缘
        g.DrawLine(pen, outerStart, innerStart);  // 从外圆起点到内圆起点的直线
        g.DrawLine(pen, outerEnd, innerEnd);      // 从外圆终点到内圆终点的直线

        // 释放画笔资源
        pen.Dispose();
    }
    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        Invalidate(); // 调整控件大小时重新绘制
    }
    private void OnMouseWheel(object sender, MouseEventArgs e)
    {
        if (Image == null) return;

        float oldZoom = zoomFactor;
        float newZoom = e.Delta > 0 ? oldZoom * 1.1f : oldZoom / 1.1f;
        // 限制缩放因子的范围
        newZoom = Math.Max(0.1f, Math.Min(newZoom, 10.0f));
        if (Math.Abs(newZoom - oldZoom) < 1e-6f) return;

        // 以鼠标位置为锚点缩放：保证光标下面那个点缩放前后不动（否则图像会往边上跑）
        PointF topLeft = GetImagePos();
        float imgX = (e.X - topLeft.X) / oldZoom;
        float imgY = (e.Y - topLeft.Y) / oldZoom;

        zoomFactor = newZoom;
        imagePosition.X = (e.X - imgX * newZoom) - (ClientSize.Width - Image.Width * newZoom) / 2f;
        imagePosition.Y = (e.Y - imgY * newZoom) - (ClientSize.Height - Image.Height * newZoom) / 2f;

        Invalidate();
    }
    private void OnMouseClick(object sender, EventArgs e)
    {
        if (this.Image != null)
        {
            sendPicBoxImage?.Invoke(this.Image);
            sendPicBoxTitle?.Invoke(this.Name);
        };
    }

    private void OnDoubleClick(object sender, EventArgs e)
    {
        // 双击时适应控件大小
        SetInitialZoom();
        Invalidate(); // 重新绘制控件
    }

    private void OnMouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            isDragging = true;
            lastMousePosition = e.Location; // 记录开始拖动时的鼠标位置
        }
    }

    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        // 只在真的拖动时重绘：否则鼠标随便划一下就整幅重画，白白占 CPU
        if (!isDragging) return;

        // 计算鼠标移动的距离
        float dx = e.X - lastMousePosition.X;
        float dy = e.Y - lastMousePosition.Y;

        // 更新图像位置
        imagePosition.X += dx;
        imagePosition.Y += dy;

        // 记录新的鼠标位置
        lastMousePosition = e.Location;

        Invalidate();
    }

    private void OnMouseUp(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            isDragging = false; // 停止拖动
        }
    }

    // 新增方法，用于获取图片左上角的坐标
    public PointF GetImagePos()
    {
        if (Image == null)
        {
            return PointF.Empty;
        }

        // 计算图像大小和位置
        float imageWidth = Image.Width;
        float imageHeight = Image.Height;

        // 应用缩放因子
        float zoomedWidth = imageWidth * zoomFactor;
        float zoomedHeight = imageHeight * zoomFactor;

        // 计算图像在控件中的位置
        float x = (ClientSize.Width - zoomedWidth) / 2 + imagePosition.X;
        float y = (ClientSize.Height - zoomedHeight) / 2 + imagePosition.Y;

        return new PointF(x, y);
    }

}
}
