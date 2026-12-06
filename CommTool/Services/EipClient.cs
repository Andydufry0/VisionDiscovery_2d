using System.Net.Sockets;
using System.Text;

namespace CommTool.Services;

/// <summary>
/// EtherNet/IP (CIP) 客户端 —— 纯 BCL 手写实现，零第三方依赖。
/// 支持 Allen-Bradley ControlLogix / CompactLogix 的 Tag 读写（Unconnected Send + CIP Read/Write Tag）。
/// 协议依据：EtherNet/IP Volume 2（封装）+ CIP Volume 1/2（显式消息）。
/// </summary>
public sealed class EipClient : IDisposable
{
    private TcpClient? _tcp;
    private NetworkStream? _stream;
    private uint _sessionHandle;
    private readonly SemaphoreSlim _io = new(1, 1);
    private ulong _context;
    private bool _disposed;

    public event Action<string>? OnLog;

    public bool IsConnected => _tcp?.Connected == true;
    public string? Host { get; private set; }
    public int Port { get; private set; }

    /// <summary>
    /// 连接并注册会话。routePath 形如 "1,0"（背板1/槽0），留空表示不发送路由段
    /// （CompactLogix 等内置网口的 PLC 通常不需要）。
    /// </summary>
    public async Task ConnectAsync(string host, int port, string routePath, int timeoutMs = 5000, CancellationToken ct = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_tcp != null) throw new InvalidOperationException("已连接");
        // 路由路径必须在此设置：BuildReadTag/BuildWriteTag 读的是 _routePath 字段，
        // 早期版本收了参数却从未赋值，界面上填的 "1,0" 被静默丢弃
        SetRoutePath(routePath);
        _tcp = new TcpClient();
        OnLog?.Invoke($"正在连接 EIP 服务器 {host}:{port} ...");
        try
        {
            await _tcp.ConnectAsync(host, port).WaitAsync(TimeSpan.FromMilliseconds(timeoutMs), ct);
            _stream = _tcp.GetStream();
            Host = host;
            Port = port;

            var req = BuildRegisterSession(NextContext());
            OnLog?.Invoke($"→ RegisterSession: {HexTool.ToHex(req)}");
            var resp = await RoundTripAsync(req, timeoutMs, ct);
            OnLog?.Invoke($"← RegisterSession 响应: {HexTool.ToHex(resp)}");

            if (resp.Length < 28 || ReadU16(resp, 0) != 0x0065)
                throw new InvalidOperationException("RegisterSession 响应格式错误");
            var status = ReadU32(resp, 8);
            if (status != 0)
                throw new InvalidOperationException($"RegisterSession 失败, 状态 0x{status:X8}");
            _sessionHandle = ReadU32(resp, 4);
            OnLog?.Invoke($"会话注册成功, 句柄 = 0x{_sessionHandle:X8}");
        }
        catch
        {
            // 失败必须清理，否则 _tcp 残留导致下次连接报"已连接"且 socket 泄漏
            Disconnect();
            throw;
        }
    }

    public void Disconnect()
    {
        var wasConnected = _tcp != null;
        try
        {
            if (_stream != null && _tcp?.Connected == true)
            {
                // 注销会话后短暂等待写出，再关闭连接
                var req = BuildUnRegisterSession(NextContext());
                _stream.Write(req, 0, req.Length);
                _stream.Flush();
            }
        }
        catch { }
        try { _stream?.Dispose(); } catch { }
        try { _tcp?.Dispose(); } catch { }
        _stream = null;
        _tcp = null;
        _sessionHandle = 0;
        if (wasConnected) OnLog?.Invoke("连接已关闭");
    }

    /// <summary>
    /// 读取 Tag。返回 (CIP 状态, 数据类型代码, 数据字节)。状态 0 表示成功。
    /// </summary>
    public async Task<(byte Status, ushort TypeCode, byte[]? Data)> ReadTagAsync(string tagName, ushort elementCount = 1, int timeoutMs = 5000, CancellationToken ct = default)
    {
        var req = BuildReadTag(NextContext(), tagName, elementCount);
        OnLog?.Invoke($"→ ReadTag '{tagName}' x{elementCount}: {HexTool.ToHex(req)}");
        var resp = await RoundTripAsync(req, timeoutMs, ct);
        OnLog?.Invoke($"← 响应 ({resp.Length}B): {HexTool.ToHex(resp)}");
        return ParseReadTagResponse(resp);
    }

    /// <summary>
    /// 写入 Tag（原子类型）。typeCode 为 CIP 数据类型代码（如 0x00C4=DINT）。
    /// data 长度必须是该类型元素大小的整数倍（多元素即数组写入）。
    /// </summary>
    public async Task<byte> WriteTagAsync(string tagName, ushort typeCode, byte[] data, int timeoutMs = 5000, CancellationToken ct = default)
    {
        var elemSize = ElementSize(typeCode);
        if (data.Length == 0 || data.Length % elemSize != 0)
            throw new ArgumentException($"写入数据长度 {data.Length} 不是 {TypeName(typeCode)} 元素大小 {elemSize} 的整数倍", nameof(data));
        var req = BuildWriteTag(NextContext(), tagName, typeCode, (ushort)(data.Length / elemSize), data);
        OnLog?.Invoke($"→ WriteTag '{tagName}': {HexTool.ToHex(req)}");
        var resp = await RoundTripAsync(req, timeoutMs, ct);
        OnLog?.Invoke($"← 响应 ({resp.Length}B): {HexTool.ToHex(resp)}");
        return ParseWriteTagResponse(resp);
    }

    // ---------------- 报文构造 ----------------

    private ulong NextContext() => ++_context;

    private static byte[] BuildRegisterSession(ulong context)
    {
        var p = new List<byte>();
        PutU16BE(p, 0x0065);
        PutU16BE(p, 4);
        PutU32BE(p, 0);
        PutU32BE(p, 0);
        PutContext(p, context);
        PutU32BE(p, 0);
        PutU16BE(p, 1);   // 协议版本
        PutU16BE(p, 0);   // 选项标志
        return p.ToArray();
    }

    private byte[] BuildUnRegisterSession(ulong context)
    {
        var p = new List<byte>();
        PutU16BE(p, 0x0066);
        PutU16BE(p, 0);
        PutU32BE(p, _sessionHandle);
        PutU32BE(p, 0);
        PutContext(p, context);
        PutU32BE(p, 0);
        return p.ToArray();
    }

    private byte[] BuildReadTag(ulong context, string tagName, ushort count)
    {
        // 内嵌 CIP Read Tag (0x4C)
        var inner = new List<byte>();
        inner.Add(0x4C);
        var seg = BuildSymbolicSegment(tagName);
        inner.Add((byte)((seg.Count + 1) / 2)); // path size (words)
        inner.AddRange(seg);
        PutU16(inner, count);

        // Unconnected Send (0x52) 包装
        var cip = new List<byte>();
        cip.Add(0x52);
        cip.Add(2);                       // path size (words)
        cip.Add(0x20); cip.Add(0x06);     // class 6 (Connection Manager)
        cip.Add(0x24); cip.Add(0x01);     // instance 1
        cip.Add(0x0A);                    // priority
        cip.Add(0x0E);                    // time tick
        cip.Add(0x9E);                    // timeout ticks
        var route = EncodeRoutePath(_routePath);
        if (route != null) cip.AddRange(route);
        cip.AddRange(inner);

        return BuildSendRRData(context, cip);
    }

    private byte[] BuildWriteTag(ulong context, string tagName, ushort typeCode, ushort count, byte[] data)
    {
        var inner = new List<byte>();
        inner.Add(0x4D);
        var seg = BuildSymbolicSegment(tagName);
        inner.Add((byte)((seg.Count + 1) / 2));
        inner.AddRange(seg);
        PutU16(inner, typeCode);
        PutU16(inner, count);
        inner.AddRange(data);

        var cip = new List<byte>();
        cip.Add(0x52);
        cip.Add(2);
        cip.Add(0x20); cip.Add(0x06);
        cip.Add(0x24); cip.Add(0x01);
        cip.Add(0x0A);
        cip.Add(0x0E);
        cip.Add(0x9E);
        var route = EncodeRoutePath(_routePath);
        if (route != null) cip.AddRange(route);
        cip.AddRange(inner);

        return BuildSendRRData(context, cip);
    }

    /// <summary>ANSI 扩展符号段: 0x91 + 长度 + 名称(+补齐)</summary>
    private static List<byte> BuildSymbolicSegment(string tagName)
    {
        var seg = new List<byte> { 0x91, (byte)tagName.Length };
        seg.AddRange(Encoding.ASCII.GetBytes(tagName));
        if (tagName.Length % 2 != 0) seg.Add(0x00);
        return seg;
    }

    /// <summary>
    /// 路由路径编码："1,0" → 01 00（Port1 背板 + 槽0）；"1,1" → 01 01。
    /// 支持多段 "1,0,2,0"。空/留空返回 null。
    /// </summary>
    public static byte[]? EncodeRoutePath(string? routePath)
    {
        if (string.IsNullOrWhiteSpace(routePath)) return null;
        var parts = routePath.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0 || parts.Length % 2 != 0) return null;
        var bytes = new List<byte>();
        for (var i = 0; i < parts.Length; i += 2)
        {
            if (!byte.TryParse(parts[i], out var port) || !byte.TryParse(parts[i + 1], out var link))
                return null;
            bytes.Add(port);
            bytes.Add(link);
        }
        return bytes.ToArray();
    }

    private byte[] BuildSendRRData(ulong context, List<byte> cipMessage)
    {
        var data = new List<byte>();
        PutU32BE(data, 0);                          // interface handle
        PutU16BE(data, 0);                          // timeout
        PutU16BE(data, 2);                          // item count
        PutU16BE(data, 0x0000); PutU16BE(data, 0);  // null address item
        PutU16BE(data, 0x00B2); PutU16BE(data, (ushort)cipMessage.Count); // unconnected data item
        data.AddRange(cipMessage);

        var pkt = new List<byte>();
        PutU16BE(pkt, 0x006F);
        PutU16BE(pkt, (ushort)data.Count);
        PutU32BE(pkt, _sessionHandle);
        PutU32BE(pkt, 0);
        PutContext(pkt, context);
        PutU32BE(pkt, 0);
        pkt.AddRange(data);
        return pkt.ToArray();
    }

    // ---------------- 响应解析 ----------------

    // SendRRData 响应的固定结构偏移：封装头 24 + CPF(句柄4+超时2+项目数2) + 空项4 + 数据项头4 = 40
    private const int InnerResponseOffset = 40;

    private static (byte Status, ushort TypeCode, byte[]? Data) ParseReadTagResponse(byte[] resp)
    {
        // 响应格式(CIP 规范): [服务 0xCC][保留 1][状态 1][扩展状态长度 1][数据类型 2][数据...]
        var idx = InnerResponseOffset;
        if (idx >= resp.Length || resp[idx] != 0xCC)
        {
            // 结构偏移不符时回退扫描（容错非标准实现），避免数据区巧合字节导致误判
            idx = IndexOf(resp, 0xCC);
            if (idx < 0) return (0xFF, 0, null);
        }
        if (idx + 6 > resp.Length) return (0xFE, 0, null);
        var status = resp[idx + 2];
        var extSize = resp[idx + 3];
        if (status != 0)
            return (status, 0, null);
        var typeCode = (ushort)((resp[idx + 4] << 8) | resp[idx + 5]);
        var dataStart = idx + 6 + extSize;
        if (dataStart > resp.Length) return (status, typeCode, Array.Empty<byte>());
        var data = new byte[resp.Length - dataStart];
        Array.Copy(resp, dataStart, data, 0, data.Length);
        return (0, typeCode, data);
    }

    private static byte ParseWriteTagResponse(byte[] resp)
    {
        var idx = IndexOf(resp, 0xCD);
        if (idx < 0 || idx + 2 >= resp.Length) return 0xFF;
        return resp[idx + 2];
    }

    private static int IndexOf(byte[] data, byte value)
    {
        for (var i = 24; i < data.Length; i++) // 跳过封装头
            if (data[i] == value) return i;
        return -1;
    }

    // ---------------- 收发 ----------------

    private async Task<byte[]> RoundTripAsync(byte[] request, int timeoutMs, CancellationToken ct)
    {
        await _io.WaitAsync(ct);
        // 注意：连接状态检查必须在获取信号量之后——等待期间连接可能已被断开
        var stream = _stream ?? throw new InvalidOperationException("未连接（请先调用 ConnectAsync）");
        // TcpClient.ReceiveTimeout 只对同步 Receive 生效，异步读必须用 CTS 控制超时
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeoutCts.CancelAfter(timeoutMs);
        var token = timeoutCts.Token;
        try
        {
            await stream.WriteAsync(request, token);
            var header = new byte[24];
            await ReadExactAsync(stream, header, 24, token);
            var length = (ushort)((header[2] << 8) | header[3]);
            var body = new byte[length];
            await ReadExactAsync(stream, body, length, token);
            var full = new byte[24 + length];
            Array.Copy(header, full, 24);
            Array.Copy(body, 0, full, 24, length);
            return full;
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new TimeoutException($"EIP 响应超时（{timeoutMs} ms）");
        }
        finally
        {
            _io.Release();
        }
    }

    private static async Task ReadExactAsync(NetworkStream stream, byte[] buffer, int count, CancellationToken ct)
    {
        var read = 0;
        while (read < count)
        {
            var n = await stream.ReadAsync(buffer.AsMemory(read, count - read), ct);
            if (n == 0) throw new IOException("连接已关闭");
            read += n;
        }
    }

    // ---------------- 工具 ----------------

    private string? _routePath;

    /// <summary>设置路由路径（如 "1,0"），下次请求生效。</summary>
    public void SetRoutePath(string? routePath) => _routePath = routePath;

    /// <summary>CIP 数据类型的元素字节数（用于计算写入元素数）。</summary>
    public static int ElementSize(ushort typeCode) => typeCode switch
    {
        0x00C1 or 0x00C2 or 0x00C6 or 0x00D1 => 1, // BOOL SINT USINT BYTE
        0x00C3 or 0x00C7 or 0x00D2 => 2,          // INT UINT WORD
        0x00C4 or 0x00C8 or 0x00D3 => 4,          // DINT UDINT DWORD
        0x00C5 or 0x00C9 or 0x00D4 => 8,          // LINT ULINT LWORD
        0x00CA => 4,                               // REAL
        0x00CB => 8,                               // LREAL
        _ => 1
    };

    /// <summary>CIP 数据类型代码 → 友好名称。</summary>
    public static string TypeName(ushort typeCode) => typeCode switch
    {
        0x00C1 => "BOOL",
        0x00C2 => "SINT",
        0x00C3 => "INT",
        0x00C4 => "DINT",
        0x00C5 => "LINT",
        0x00C6 => "USINT",
        0x00C7 => "UINT",
        0x00C8 => "UDINT",
        0x00C9 => "ULINT",
        0x00CA => "REAL",
        0x00CB => "LREAL",
        0x00D0 => "STRING",
        0x00D1 => "BYTE",
        0x00D2 => "WORD",
        0x00D3 => "DWORD",
        0x00D4 => "LWORD",
        _ => $"0x{typeCode:X4}"
    };

    /// <summary>CIP 一般状态码 → 友好描述。</summary>
    public static string StatusText(byte status) => status switch
    {
        0x00 => "成功",
        0x01 => "连接失败",
        0x02 => "资源不可用",
        0x03 => "参数值无效",
        0x04 => "路径段错误",
        0x05 => "路径目标未知",
        0x06 => "部分传输",
        0x07 => "连接丢失",
        0x08 => "服务不支持",
        0x09 => "属性值无效",
        0x0C => "对象状态冲突",
        0x0E => "属性不可设置",
        0x0F => "权限不足",
        0x10 => "设备状态冲突",
        0x11 => "响应数据过大",
        0x13 => "数据不足",
        0x14 => "属性不支持",
        0x15 => "数据过多",
        0x16 => "对象不存在",
        0x1E => "内嵌服务错误",
        0xFF => "响应格式错误",
        _ => $"错误 0x{status:X2}"
    };

    private static void PutU16BE(List<byte> p, ushort v) { p.Add((byte)(v >> 8)); p.Add((byte)v); }
    private static void PutU32BE(List<byte> p, uint v) { p.Add((byte)(v >> 24)); p.Add((byte)(v >> 16)); p.Add((byte)(v >> 8)); p.Add((byte)v); }
    private static void PutU16(List<byte> p, ushort v) { p.Add((byte)v); p.Add((byte)(v >> 8)); }
    private static void PutContext(List<byte> p, ulong v)
    {
        for (var i = 7; i >= 0; i--) p.Add((byte)(v >> (8 * i)));
    }
    private static ushort ReadU16(byte[] d, int o) => (ushort)((d[o] << 8) | d[o + 1]);
    private static uint ReadU32(byte[] d, int o) => (uint)((d[o] << 24) | (d[o + 1] << 16) | (d[o + 2] << 8) | d[o + 3]);

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Disconnect();
        _io.Dispose();
        GC.SuppressFinalize(this);
    }
}
