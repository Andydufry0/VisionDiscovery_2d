using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace CommTool.Services;

/// <summary>WinForm UI 线程安全与日志着色的公共帮助类。</summary>
public static class UiHelper
{
    /// <summary>日志等宽字体</summary>
    public static readonly Font MonoFont = new("Consolas", 9.5f);

    /// <summary>单个日志框最大行数，超出后从头清理（防止长时间无人值守时内存无限增长）</summary>
    public const int MaxLogLines = 5000;

    /// <summary>裁剪缓冲：超过上限这么多行才真正执行一次清理，避免每行都判断</summary>
    private const int TrimMargin = 500;

    /// <summary>每个日志框的已追加行数（避免每次 AppendLog 都全量拆分 Text）</summary>
    private static readonly ConditionalWeakTable<RichTextBox, StrongBox<int>> LineCounts = new();

    private static readonly Color InfoColor = Color.FromArgb(32, 32, 32);
    private static readonly Color SendColor = Color.FromArgb(0, 84, 178);
    private static readonly Color RecvColor = Color.FromArgb(0, 122, 61);
    private static readonly Color ErrorColor = Color.FromArgb(190, 0, 0);
    private static readonly Color WarnColor = Color.FromArgb(178, 106, 0);

    /// <summary>线程安全地在控件上执行操作。</summary>
    public static void Ui(Control control, Action action)
    {
        if (control.IsDisposed) return;
        if (control.InvokeRequired)
        {
            try { control.BeginInvoke(action); }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }
        else
        {
            action();
        }
    }

    /// <summary>
    /// 「面板可见才刷 UI」的统一机制：面板（含其宿主窗体）隐藏时不执行 action。
    /// 用途：收包日志这类高频 UI 操作——面板开着（正在调试）就正常刷；面板隐藏（关窗=Hide）
    /// 时整条链路跳过，不再白耗 UI 线程。数据分发（CommRegistry.NotifyReceived 等）不走这里，
    /// 无论面板可见与否照常进行，外部宿主（VisionClosed）收数不受影响。
    /// 先在调用线程快速过滤（隐藏时连 BeginInvoke 都省掉），再在 UI 线程内二次确认防竞态。
    /// </summary>
    public static void UiIfVisible(Control control, Action action)
    {
        if (control == null || control.IsDisposed || !control.Visible) return;
        Ui(control, () =>
        {
            if (!control.Visible) return;
            action();
        });
    }

    /// <summary>
    /// 向 RichTextBox 追加一行日志（按类别着色，线程安全，自动滚动到底部，行数有上限）。
    /// </summary>
    public static void AppendLog(RichTextBox box, string text, LogCategory category)
    {
        Ui(box, () =>
        {
            if (box.IsDisposed) return;
            var counter = LineCounts.GetValue(box, static _ => new StrongBox<int>(0));
            counter.Value++;
            box.SelectionStart = box.TextLength;
            box.SelectionColor = category switch
            {
                LogCategory.Send => SendColor,
                LogCategory.Recv => RecvColor,
                LogCategory.Error => ErrorColor,
                LogCategory.Warn => WarnColor,
                _ => InfoColor
            };
            box.SelectionLength = 0;
            box.AppendText(text + Environment.NewLine);
            box.SelectionStart = box.TextLength;
            box.ScrollToCaret();
            // 超量才清理：box.Lines / GetFirstCharIndexFromLine 都不是 O(1)，逐行调用会拖慢高频率日志
            if (counter.Value > MaxLogLines + TrimMargin)
            {
                TrimLogLines(box);
                counter.Value = MaxLogLines;
            }
        });
    }

    /// <summary>
    /// 日志超量时删除头部行（保留末尾 MaxLogLines 行）。
    /// 用选择区删除而非 Clear + 重填：后者会把保留行的着色全部丢掉。
    /// 行数由 AppendLog 的计数器维护，仅在确认超量后调用。
    /// </summary>
    public static void TrimLogLines(RichTextBox box)
    {
        var cut = box.GetFirstCharIndexFromLine(MaxLogLines);
        if (cut <= 0) return; // 行数不足或行索引无效
        box.Select(0, cut);
        box.SelectedText = string.Empty;
        box.SelectionStart = box.TextLength;
        box.ScrollToCaret();
    }

    /// <summary>更新状态标签（文字 + 颜色）。</summary>
    public static void SetStatus(Label label, string text, Color color)
    {
        Ui(label, () =>
        {
            if (label.IsDisposed) return;
            label.Text = text;
            label.ForeColor = color;
        });
    }

    /// <summary>读取下拉框中的整数，失败时返回 fallback。</summary>
    public static int ParseInt(ComboBox box, int fallback)
        => int.TryParse(box.Text, out var v) ? v : fallback;

    /// <summary>读取文本框中的整数，失败时返回 fallback。</summary>
    public static int ParseInt(TextBox box, int fallback)
        => int.TryParse(box.Text.Trim(), out var v) ? v : fallback;

    /// <summary>读取文本框中的字节，失败时返回 fallback。</summary>
    public static byte ParseByte(TextBox box, byte fallback)
        => byte.TryParse(box.Text.Trim(), out var v) ? v : fallback;

    /// <summary>常见编码列表（用于下拉框）。</summary>
    public static readonly string[] EncodingNames = { "UTF-8", "GB2312", "ASCII", "UTF-16", "UTF-16BE" };

    private static readonly Dictionary<string, Encoding> EncodingCache = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>按名称获取编码（带缓存，避免每次请求都查代码页注册表）。</summary>
    public static Encoding GetEncoding(string name)
    {
        if (!EncodingCache.TryGetValue(name, out var enc))
        {
            enc = name switch
            {
                "GB2312" => Encoding.GetEncoding("GB2312"),
                "ASCII" => Encoding.ASCII,
                "UTF-16" => Encoding.Unicode,
                "UTF-16BE" => Encoding.BigEndianUnicode,
                _ => Encoding.UTF8
            };
            EncodingCache[name] = enc;
        }
        return enc;
    }

    /// <summary>
    /// 根据界面选项构造要发送的字节：HEX 模式解析 HEX 字符串，否则按编码取文本字节。
    /// 失败时 error 非空、返回 null。
    /// </summary>
    public static byte[]? BuildPayload(ComboBox input, CheckBox hexMode, ComboBox encoding, out string error)
    {
        var text = input.Text;
        if (hexMode.Checked)
        {
            var bytes = HexTool.ParseHex(text);
            if (bytes == null)
            {
                error = "HEX 格式错误（只能包含 0-9、A-F、空格、'-'，且长度为偶数）";
                return null;
            }
            error = string.Empty;
            return bytes;
        }
        error = string.Empty;
        return GetEncoding(encoding.Text).GetBytes(text);
    }

    /// <summary>日志里单行预览的最大字符数，超出截断（整帧 1440 宽的数据全打出来没意义）</summary>
    private const int PreviewMax = 200;

    /// <summary>
    /// 把收到的字节转成日志里的一行预览：HEX 模式转十六进制，否则按所选编码解码并截断。
    /// TCP 客户端 / TCP 服务器 / UDP 三页原来各写一份同样的四行。
    /// </summary>
    public static string Preview(byte[] data, bool hex, string encodingName)
    {
        if (hex) return HexTool.ToHex(data);
        var text = HexTool.DecodeText(data, GetEncoding(encodingName));
        return text.Length > PreviewMax ? text[..PreviewMax] + "..." : text;
    }

    /// <summary>
    /// 让 DropDownList 下拉框所在的 TableLayoutPanel 列自动撑开到能完整显示最长项，
    /// 避免 "DELETE" 这类较长项被裁切。按当前字体与 DPI 实测文本宽度，高分屏缩放后依然有效。
    /// </summary>
    public static void FitDropDownColumn(ComboBox combo, TableLayoutPanel panel, int column)
    {
        if (combo == null || panel == null) return;
        if (combo.DropDownStyle != ComboBoxStyle.DropDownList) return;
        if (column < 0 || column >= panel.ColumnStyles.Count) return;
        var maxText = 0;
        foreach (var item in combo.Items)
            maxText = Math.Max(maxText, TextRenderer.MeasureText(item?.ToString() ?? string.Empty, combo.Font).Width);
        // 给下拉箭头 + 内边距预留空间
        var need = maxText + SystemInformation.VerticalScrollBarWidth + 12;
        var style = panel.ColumnStyles[column];
        style.SizeType = SizeType.Absolute;
        style.Width = Math.Max(style.Width, need);
    }
}
