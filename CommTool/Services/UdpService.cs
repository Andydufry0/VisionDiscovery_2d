using System.Net;
using System.Net.Sockets;
using System.Text;

namespace CommTool.Services;

/// <summary>
/// UDP 通讯服务：绑定本地端口收发，可发送到任意远程端点。
/// </summary>
public sealed class UdpService : IDisposable
{
    private UdpClient? _udp;
    private CancellationTokenSource? _cts;
    private bool _disposed;

    public event Action<string>? OnLog;
    /// <summary>收到数据（远程端点, 数据）</summary>
    public event Action<string, byte[]>? OnDataReceived;

    public bool IsRunning => _udp != null;
    public int LocalPort { get; private set; }

    /// <summary>当前绑定的地址：IPAddress.Any 表示所有网卡</summary>
    public IPAddress BindAddress { get; private set; } = IPAddress.Any;

    /// <summary>
    /// 启动 UDP 接收。bindIp 传 IPAddress.Any 时监听所有网卡（推荐，换网段不必改配置）。
    /// </summary>
    public void Start(IPAddress bindIp, int localPort)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_udp != null) throw new InvalidOperationException("UDP 已在运行");

        // 端口被占用时构造会抛异常，此时不能留下半成品状态（否则 _cts 泄漏）
        var cts = new CancellationTokenSource();
        UdpClient udp;
        try
        {
            udp = new UdpClient(new IPEndPoint(bindIp, localPort));
        }
        catch
        {
            cts.Dispose();
            throw;
        }

        _cts = cts;
        _udp = udp;
        LocalPort = localPort;
        BindAddress = bindIp;

        var endpoints = NetAddressHelper.ReachableEndpoints(bindIp, localPort);
        var bindText = bindIp.Equals(IPAddress.Any) ? "0.0.0.0（所有网卡）" : bindIp.ToString();
        OnLog?.Invoke($"UDP 已启动，监听 {bindText}:{localPort}");
        OnLog?.Invoke($"对方发数据到：{string.Join("　", endpoints)}");
        _ = ReceiveLoopAsync(_cts.Token);
    }

    public void Stop()
    {
        if (_udp == null) return;
        var cts = _cts;
        _cts = null;
        try { cts?.Cancel(); } catch { }
        try { _udp.Close(); } catch { }   // Close 内部已 Dispose，UdpClient 可重复释放
        _udp = null;
        cts?.Dispose();
        OnLog?.Invoke("UDP 已停止");
    }

    /// <summary>发送数据到远程端点。</summary>
    public async Task<bool> SendAsync(string remoteHost, int remotePort, byte[] data)
    {
        if (_udp == null) return false;
        try
        {
            var sent = await _udp.SendAsync(data, data.Length, remoteHost, remotePort);
            OnLog?.Invoke($"→ 发送 {sent} 字节到 {remoteHost}:{remotePort}");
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
        try
        {
            while (!ct.IsCancellationRequested && _udp != null)
            {
                var result = await _udp.ReceiveAsync(ct);
                OnDataReceived?.Invoke(result.RemoteEndPoint.ToString(), result.Buffer);
            }
        }
        catch (OperationCanceledException) { }
        catch (ObjectDisposedException) { }
        catch (Exception ex)
        {
            OnLog?.Invoke($"接收出错: {ex.Message}");
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Stop();
        GC.SuppressFinalize(this);
    }
}
