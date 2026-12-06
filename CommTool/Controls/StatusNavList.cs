using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CommTool.Controls;

/// <summary>
/// 带状态指示灯的导航列表控件。
/// 每项前面一个圆形指示灯，点击切换选中，双击切换启动/停止。
/// </summary>
public class StatusNavList : Control
{
    public enum CommStatus
    {
        Stopped,      // 灰色 - 未启动
        Running,      // 黄色 - 已启动正在运行
        Connected,    // 绿色 - 连接成功
        Error         // 红色 - 启动/连接失败
    }

    public class NavItem
    {
        public string Title { get; set; } = "";
        public CommStatus Status { get; set; } = CommStatus.Stopped;
        public object? Tag { get; set; }
    }

    private readonly List<NavItem> _items = new();
    private int _selectedIndex = -1;
    private int _hoverIndex = -1;
    private readonly Font _titleFont;
    private readonly Font _statusFont;

    // 颜色配置
    private static readonly Color ColorStopped   = Color.FromArgb(128, 128, 128); // 灰
    private static readonly Color ColorRunning   = Color.FromArgb(255, 200, 0);   // 黄
    private static readonly Color ColorConnected = Color.FromArgb(0, 200, 0);     // 绿
    private static readonly Color ColorError     = Color.FromArgb(220, 50, 50);   // 红

    /// <summary>四态灯的唯一颜色出口：导航灯和主界面状态标签共用，避免两边配色对不上。</summary>
    public static Color StatusColor(CommStatus status) => status switch
    {
        CommStatus.Running   => ColorRunning,
        CommStatus.Connected => ColorConnected,
        CommStatus.Error     => ColorError,
        _                    => ColorStopped
    };

    private static readonly Color BgNormal       = Color.FromArgb(45, 45, 45);
    private static readonly Color BgSelected     = Color.FromArgb(70, 70, 70);
    private static readonly Color BgHover        = Color.FromArgb(55, 55, 55);
    private static readonly Color TextColor       = Color.FromArgb(220, 220, 220);
    private static readonly Color TextSelected    = Color.White;

    public event EventHandler? SelectedIndexChanged;
    public event EventHandler<int>? ItemClicked;      // 单击 = 选中
    public event EventHandler<int>? ItemDoubleClicked; // 双击 = 启动/停止

    public int SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            if (_selectedIndex != value && value >= -1 && value < _items.Count)
            {
                _selectedIndex = value;
                Invalidate();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public IReadOnlyList<NavItem> Items => _items;

    public StatusNavList()
    {
        DoubleBuffered = true;
        BackColor = Color.FromArgb(35, 35, 35);
        _titleFont = new Font("微软雅黑", 10f, FontStyle.Regular);
        _statusFont = new Font("微软雅黑", 8f, FontStyle.Regular);
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
    }

    public void AddItem(NavItem item)
    {
        _items.Add(item);
        if (_items.Count == 1) _selectedIndex = 0;
        Invalidate();
    }

    public void SetStatus(int index, CommStatus status)
    {
        if (index >= 0 && index < _items.Count)
        {
            _items[index].Status = status;
            Invalidate();
        }
    }

    public void SetStatusByType(Type pageType, CommStatus status)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i].Tag is Type t && t == pageType)
            {
                SetStatus(i, status);
                return;
            }
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_items.Count == 0) return;

        int itemHeight = 36;
        int dotRadius = 7;
        int dotMarginLeft = 16;
        int textMarginLeft = dotMarginLeft + dotRadius * 2 + 12;

        for (int i = 0; i < _items.Count; i++)
        {
            var item = _items[i];
            int y = i * itemHeight;
            var rect = new Rectangle(0, y, Width, itemHeight);

            // 背景
            Color bg = i == _selectedIndex ? BgSelected : (i == _hoverIndex ? BgHover : BgNormal);
            using (var brush = new SolidBrush(bg))
                e.Graphics.FillRectangle(brush, rect);

            // 选中左边高亮条
            if (i == _selectedIndex)
            {
                using var accentBrush = new SolidBrush(Color.FromArgb(0, 120, 215));
                e.Graphics.FillRectangle(accentBrush, 0, y, 3, itemHeight);
            }

            // 状态指示灯（圆形）
            Color dotColor = StatusColor(item.Status);

            int dotCenterY = y + itemHeight / 2;
            int dotCenterX = dotMarginLeft + dotRadius;

            // 灯的外圈
            using (var pen = new Pen(Color.FromArgb(80, dotColor), 2))
                e.Graphics.DrawEllipse(pen, dotCenterX - dotRadius - 1, dotCenterY - dotRadius - 1, (dotRadius + 1) * 2, (dotRadius + 1) * 2);

            // 灯的填充（带渐变模拟发光效果）
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(dotCenterX - dotRadius, dotCenterY - dotRadius, dotRadius * 2, dotRadius * 2);
                using (var brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = Color.FromArgb(255, Math.Min(dotColor.R + 60, 255), Math.Min(dotColor.G + 60, 255), Math.Min(dotColor.B + 60, 255));
                    brush.SurroundColors = new[] { dotColor };
                    e.Graphics.FillPath(brush, path);
                }
            }

            // 标题文字
            Color textColor = i == _selectedIndex ? TextSelected : TextColor;
            using (var textBrush = new SolidBrush(textColor))
            {
                var textRect = new Rectangle(textMarginLeft, y + 2, Width - textMarginLeft - 8, itemHeight - 4);
                var sf = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
                e.Graphics.DrawString(item.Title, _titleFont, textBrush, textRect, sf);
            }
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int itemHeight = 36;
        int newHover = e.Y / itemHeight;
        if (newHover >= _items.Count) newHover = -1;
        if (newHover != _hoverIndex)
        {
            _hoverIndex = newHover;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hoverIndex = -1;
        Invalidate();
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        int itemHeight = 36;
        int index = e.Y / itemHeight;
        if (index >= 0 && index < _items.Count)
        {
            SelectedIndex = index;
            ItemClicked?.Invoke(this, index);
        }
    }

    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        base.OnMouseDoubleClick(e);
        int itemHeight = 36;
        int index = e.Y / itemHeight;
        if (index >= 0 && index < _items.Count)
        {
            ItemDoubleClicked?.Invoke(this, index);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _titleFont.Dispose();
            _statusFont.Dispose();
        }
        base.Dispose(disposing);
    }
}
