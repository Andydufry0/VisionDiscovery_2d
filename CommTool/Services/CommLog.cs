using System.Text;

namespace CommTool.Services;

/// <summary>日志类别（用于着色）</summary>
public enum LogCategory
{
    /// <summary>普通信息（黑）</summary>
    Info,
    /// <summary>发送数据（蓝）</summary>
    Send,
    /// <summary>接收数据（绿）</summary>
    Recv,
    /// <summary>错误（红）</summary>
    Error,
    /// <summary>警告（橙）</summary>
    Warn
}

/// <summary>
/// 页面级日志器：把日志安全地吐到 UI（自动处理跨线程调用）。
/// </summary>
public sealed class PageLogger
{
    private readonly Action<string, LogCategory> _sink;

    public PageLogger(Action<string, LogCategory> sink)
    {
        _sink = sink;
    }

    /// <summary>
    /// 页面里最常用的那种：日志直接吐到自己的日志框（UiHelper 处理跨线程与着色）。
    /// 各页原来都各自 new 一遍带闭包的 PageLogger，重复 14 次。
    /// </summary>
    public static PageLogger For(System.Windows.Forms.RichTextBox box)
        => new((msg, cat) => UiHelper.AppendLog(box, msg, cat));

    public void Info(string message) => Write(message, LogCategory.Info);
    public void Send(string message) => Write(message, LogCategory.Send);
    public void Recv(string message) => Write(message, LogCategory.Recv);
    public void Error(string message) => Write(message, LogCategory.Error);
    public void Warn(string message) => Write(message, LogCategory.Warn);

    public void Write(string message, LogCategory category)
    {
        try { _sink($"[{DateTime.Now:HH:mm:ss.fff}] {message}", category); }
        catch
        {
            // 界面已销毁时忽略
        }
    }
}

/// <summary>HEX / 文本 / 编码转换工具</summary>
public static class HexTool
{
    /// <summary>字节数组转 HEX 字符串，如 "0A 0B 1C"。</summary>
    public static string ToHex(byte[] data) => BitConverter.ToString(data);

    /// <summary>
    /// 按当前编码把文本编码为字节数组。
    /// </summary>
    public static byte[] EncodeText(string text, Encoding encoding) => encoding.GetBytes(text);

    /// <summary>
    /// 按当前编码把字节数组解码为可见文本（不可见字符用 . 代替）。
    /// </summary>
    public static string DecodeText(byte[] data, Encoding encoding)
    {
        var sb = new StringBuilder(data.Length);
        foreach (var b in data)
        {
            if (b >= 32 && b < 127) sb.Append((char)b);
            else if (b == '\r' || b == '\n' || b == '\t') sb.Append((char)b);
            else sb.Append('.');
        }
        return sb.ToString();
    }

    /// <summary>
    /// 解析 HEX 字符串，容忍空格、"-"、"0x" 前缀与大小写；无法解析时返回 null。
    /// </summary>
    public static byte[]? ParseHex(string hex)
    {
        if (string.IsNullOrWhiteSpace(hex)) return Array.Empty<byte>();
        // 单次遍历过滤分隔符，避免多次 Replace 产生中间字符串
        Span<char> cleaned = stackalloc char[hex.Length];
        var n = 0;
        for (var i = 0; i < hex.Length; i++)
        {
            var c = hex[i];
            if (c is ' ' or '-' or '\r' or '\n' or '\t') continue;
            if (n >= 2 && cleaned[n - 2] == '0' && (cleaned[n - 1] is 'x' or 'X'))
            {
                // 去掉已追加的 "0x" 前缀；当前字符是前缀后的第一个 hex 数字，必须照常保留
                n -= 2;
            }
            cleaned[n++] = c;
        }
        if (n == 0) return Array.Empty<byte>();
        if (n % 2 != 0) return null;
        var bytes = new byte[n / 2];
        for (var i = 0; i < bytes.Length; i++)
        {
            if (!byte.TryParse(cleaned.Slice(i * 2, 2), System.Globalization.NumberStyles.HexNumber, null, out bytes[i]))
                return null;
        }
        return bytes;
    }
}
