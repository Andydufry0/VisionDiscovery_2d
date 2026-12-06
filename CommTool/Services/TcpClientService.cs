using System.Net.Sockets;
using System.Text;

namespace CommTool.Services;

/// <summary>
/// TCP 客户端服务：连接 / 接收 / 发送 / 自动重连（持续重试 + 退避）。
/// </summary>
public sealed class TcpClientService : IDisposable
{
    private TcpClient? _client;
    private NetworkStream? _stream;
    private CancellationTokenSource? _cts;
    private bool _autoReconnect;
    private bool _disposed;
    private bool _stopReconnect;
    private CancellationTokenSource? _reconnectCts;
    private string? _host;
    private int _port;

    public event Action<string>? OnLog;
    public event Action<bool>? OnConnectionChanged;
    /// <summary>重连状态变化（true = 正在等待重连）</summary>
    public event Action<bool>? OnReconnecting;
    /// <summary>收到服务器数据</summary>
    public event Action<byte[]>? OnDataReceived;

    public bool IsConnected => _client?.Connected == true;
    public string? Host => _host;
    public int Port => _port;

    /// <summary>是否断线自动重连。</summary>
    public bool AutoReconnect
    {
        get => _autoReconnect;
        set => _autoReconnect = value;
    }

    public async Task ConnectAsync(string host, int port, int timeoutMs = 5000)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_client != null) throw new InvalidOperationException("已处于连接状态");
        _host = host;
        _port = port;
        _stopReconnect = false;
        var cts = new CancellationTokenSource();
        _cts = cts;
        var client = new TcpClient();
        _client = client;
        OnLog?.Invoke($"正在连接 {host}:{port} ...");
        try
        {
            await client.ConnectAsync(host, port).WaitAsync(TimeSpan.FromMilliseconds(timeoutMs), cts.Token);
            _stream = client.GetStream();
            // 同步 Write 的上限：发送缓冲被慢速对端占满时最多阻塞 5 秒，
            // 否则 UI 线程上的发送点击可能永久卡死
            client.SendTimeout = 5000;
            OnLog?.Invoke($"已连接 {host}:{port}");
            OnConnectionChanged?.Invoke(true);
            OnReconnecting?.Invoke(false);
            _ = ReceiveLoopAsync(cts.Token);
        }
        catch (Exception ex)
        {
            OnLog?.Invoke($"连接失败: {ex.Message}");
            Cleanup();
            throw;
        }
    }

    public void Disconnect()
    {
        _stopReconnect = true;
        try { _reconnectCts?.Cancel(); } catch { }
        OnLog?.Invoke("主动断开连接");
        Cleanup();
        OnReconnecting?.Invoke(false);
        OnConnectionChanged?.Invoke(false);
    }

    public bool Send(byte[] data)
    {
        var stream = _stream;
        if (_client?.Connected != true || stream == null) return false;
        try
        {
            stream.Write(data, 0, data.Length);
            OnLog?.Invoke($"→ 发送 {data.Length} 字节");
            return true;
        }
        catch (Exception ex)
        {
            OnLog?.Invoke($"发送失败: {ex.Message}");
            return false;
        }
    }

    private async Task ReceiveLoopAsync(CancellationToken ct)
    {
        var buffer = new byte[8192];
        var stream = _stream!;
        var needReconnect = false;
        try
        {
            while (!ct.IsCancellationRequested && _client != null)
            {
                var n = await stream.ReadAsync(buffer, ct);
                if (n == 0) { needReconnect = true; break; }   // 服务器关闭连接
                var data = new byte[n];
                Array.Copy(buffer, data, n);
                OnDataReceived?.Invoke(data);
            }
        }
        catch (OperationCanceledException) { return; }          // 主动取消：不重连
        catch (Exception ex)
        {
            OnLog?.Invoke($"连接异常: {ex.Message}");
            needReconnect = true;
        }

        // 注意：判断必须基于断线原因（needReconnect），不能检查 ct——
        // Cleanup 会取消 ct，被动断线时 ct 同样已取消
        Cleanup();
        OnConnectionChanged?.Invoke(false);

        if (!needReconnect || !_autoReconnect || _host == null || _disposed || _stopReconnect) return;

        // 持续重连：间隔 3s 起退避至 10s 封顶；主动断开（_stopReconnect）或释放时退出
        var cts = new CancellationTokenSource();
        _reconnectCts = cts;
        var delayMs = 3000;
        try
        {
            while (!_disposed && !_stopReconnect)
            {
                // 等待期间用户可能已手动连接成功：此时退出循环，
                // 否则会反复抛"已处于连接状态"，每 10 秒刷一条错误日志
                if (_client != null) return;
                OnReconnecting?.Invoke(true);
                OnLog?.Invoke($"{delayMs / 1000.0:0.#} 秒后自动重连 {_host}:{_port} ...");
                try { await Task.Delay(delayMs, cts.Token); }
                catch (OperationCanceledException) { return; }
                if (_disposed || _stopReconnect) return;
                // 延迟的几秒内状态可能已变化（用户手动连接 / 已释放），必须再查一次
                if (_client != null) return;
                try
                {
                    await ConnectAsync(_host, _port);
                    return; // 重连成功
                }
                catch (Exception ex)
                {
                    if (_stopReconnect) return;
                    OnLog?.Invoke($"自动重连失败: {ex.Message}");
                    delayMs = Math.Min(delayMs + 2000, 10_000);
                }
            }
        }
        finally
        {
            cts.Dispose();
            _reconnectCts = null;
            OnReconnecting?.Invoke(false);
        }
    }

    private void Cleanup()
    {
        var cts = _cts;
        _cts = null;
        try { cts?.Cancel(); } catch { }
        try { _stream?.Dispose(); } catch { }
        try { _client?.Dispose(); } catch { }
        _stream = null;
        _client = null;
        cts?.Dispose();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _stopReconnect = true;
        try { _reconnectCts?.Cancel(); } catch { }
        Cleanup();
        GC.SuppressFinalize(this);
    }
}
