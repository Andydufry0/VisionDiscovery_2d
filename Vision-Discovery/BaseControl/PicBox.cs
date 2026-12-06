using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

public class PicBox : PictureBox
{
    private float zoomFactor = 1.0f; // 默认缩放因子
    private PointF imagePosition = new PointF(0, 0); // 图像位置
    private bool isDragging = false; // 标记是否正在拖动
    private Point lastMousePosition; // 上次鼠标位置
    private bool initialLoad = true;
    private float canvasOffsetX = 0;  // X轴方向画布偏移量，确定网格起始X位置
    private float canvasOffsetY = 0;  // Y轴方向画布偏移量，确定网格起始Y位置
    public PicBox()
    {
        this.Dock = DockStyle.Fill;
        this.MouseWheel += OnMouseWheel;
        this.DoubleClick += OnDoubleClick;
        this.MouseDown += OnMouseDown;
        this.MouseMove += OnMouseMove;
        this.MouseUp += OnMouseUp;
        this.DoubleBuffered = true; // 减少闪烁
        this.SizeMode = PictureBoxSizeMode.Normal; // 禁用自动缩放
        this.BackColor = Color.FromArgb(32, 32, 32);// 设置背景色
        //Invalidate();
    }

    // 重写 Image 属性
    public new Image Image
    {
        get => base.Image;
        set
        {
            base.Image = value;
            // 换图后重新按控件实际大小适应一次（放到真正绘制时算，避免用上尚未布局完成的尺寸）
            initialLoad = true;
            SetInitialZoom();
            Invalidate(); // 触发重绘以显示新图像
        }
    }
    public void InvalidateAdd()
    {
        OnDoubleClick(null, null);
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
    protected override void OnPaint(PaintEventArgs pe)
    {
        // 不调用 base.OnPaint：它会按图片原始像素尺寸先画一遍（大图看着就像铺满全框），
        // 这里整幅画面（背景+网格+缩放后的图）完全由自己绘制
        // 清除背景
        pe.Graphics.Clear(BackColor);
        // 获取控件的宽度和高度
        int width = ClientSize.Width;
        int height = ClientSize.Height;
        // 2. 绘制网格背景（移到判断图片是否为空之前，确保初始启动也能绘制网格）
        DrawGrid(pe.Graphics, width, height);

        if (Image == null)
            return;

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
            initialLoad = false; // 只在尺寸有效时才清掉，避免用 0 尺寸算出错误的缩放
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
    private void DrawGrid(Graphics g, int width, int height)
    {
        Color gridColor = Color.Black;
        using (Pen pen1 = new Pen(Color.FromArgb(30, gridColor)))  // 透明度较低的网格线
        {
            using (Pen pen2 = new Pen(Color.FromArgb(65, gridColor)))  // 更明显的网格线
            {
                float increment = 50 * zoomFactor;  // 计算网格间隔，受缩放比例影响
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
    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        Invalidate(); // 调整控件大小时重新绘制
    }

    private void OnMouseWheel(object sender, MouseEventArgs e)
    {
        // 调整缩放因子
        if (e.Delta > 0)
        {
            zoomFactor *= 1.1f; // 放大
        }
        else if (e.Delta < 0)
        {
            zoomFactor /= 1.1f; // 缩小
        }

        // 限制缩放因子的范围
        zoomFactor = Math.Max(0.01f, Math.Min(zoomFactor, 10.0f));

        // 重新绘制控件
        Invalidate();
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
        if (isDragging)
        {
            // 计算鼠标移动的距离
            float dx = e.X - lastMousePosition.X;
            float dy = e.Y - lastMousePosition.Y;

            // 更新图像位置
            imagePosition.X += dx;
            imagePosition.Y += dy;

            // 记录新的鼠标位置
            lastMousePosition = e.Location;

            // 重新绘制控件
            Invalidate();
        }
    }

    private void OnMouseUp(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            isDragging = false; // 停止拖动
        }
    }



}




