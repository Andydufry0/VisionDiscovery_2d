using System.Net;
using System.Net.Sockets;
using System.Text;

namespace CommTool.Services;

/// <summary>TCP 客户端信息</summary>
public sealed record TcpClientInfo(string Id, string EndPoint);

/// <summary>
/// TCP 服务器服务：多客户端接入、广播/单发、断线通知。
/// 所有事件均在后台线程触发，UI 层需自行处理跨线程。
/// </summary>
public sealed class TcpServerService : IDisposable
{
    /// <summary>最大并发客户端数：超出后拒绝新连接，保护已有会话与工控机资源</summary>
    private const int MaxClients = 64;

    private TcpListener? _listener;
    private readonly List<ClientChannel> _clients = new();
    private CancellationTokenSource? _cts;
    private bool _disposed;

    public event Action<string>? OnLog;
    public event Action<IReadOnlyList<TcpClientInfo>>? OnClientsChanged;
    /// <summary>某个客户端收到数据（客户端 Id, 数据）</summary>
    public event Action<string, byte[]>? OnDataReceived;

    public bool IsRunning => _listener is not null;
    public int Port { get; private set; }

    /// <summary>当前绑定的地址：IPAddress.Any 表示所有网卡</summary>
    public IPAddress BindAddress { get; private set; } = IPAddress.Any;

    /// <summary>
    /// 启动监听。
    /// bindIp 传 IPAddress.Any 时监听所有网卡（推荐：换网段/插拔网线都不必改配置）；
    /// 传具体地址时只监听该网卡。
    /// </summary>
    public void Start(IPAddress bindIp, int port)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_listener is not null) throw new InvalidOperationException("服务器已在运行");

        // 先建局部变量，成功后才落到字段：端口被占用等情况会抛异常，
        // 若此时 _listener 已被赋值，IsRunning 会误报为"运行中"，
        // 用户再点启动只会得到"服务器已在运行"，且界面停留在灰按钮状态无法恢复。
        var cts = new CancellationTokenSource();
        var listener = new TcpListener(bindIp, port);
        try
        {
            listener.Start();
        }
        catch
        {
            try { listener.Stop(); } catch { }
            cts.Dispose();
            throw;
        }

        _cts = cts;
        _listener = listener;
        Port = port;
        BindAddress = bindIp;

        var endpoints = NetAddressHelper.ReachableEndpoints(bindIp, port);
        var bindText = bindIp.Equals(IPAddress.Any) ? "0.0.0.0（所有网卡）" : bindIp.ToString();
        OnLog?.Invoke($"TCP 服务器已启动，监听 {bindText}:{port}");
        OnLog?.Invoke($"客户端可连接地址：{string.Join("　", endpoints)}");
        OnLog?.Invoke($"提示：若客户端连不上，请确认 Windows 防火墙已放行 TCP {port} 端口");
        _ = AcceptLoopAsync(_cts.Token);
    }

    public void Stop()
    {
        if (_listener is null) return;
        var cts = _cts;
        _cts = null;
        try { cts?.Cancel(); } catch { }
        List<ClientChannel> snapshot;
        lock (_clients)
        {
            snapshot = _clients.ToList();
            _clients.Clear();
        }
        // 锁外关闭，避免慢连接阻塞 Stop
        foreach (var c in snapshot) c.Dispose();
        try { _listener.Stop(); } catch { }
        _listener = null;
        cts?.Dispose();
        OnLog?.Invoke("TCP 服务器已停止");
        PublishClients();
    }

    /// <summary>向指定客户端发送数据。</summary>
    public bool SendTo(string clientId, byte[] data)
    {
        ClientChannel? ch;
        lock (_clients) ch = _clients.FirstOrDefault(c => c.Id == clientId);
        if (ch == null) return false;
        if (TryWrite(ch, data))
        {
            OnLog?.Invoke($"→ 发送给 [{ch.EndPoint}] {data.Length} 字节");
            return true;
        }
        OnLog?.Invoke($"发送给 [{ch.EndPoint}] 失败，连接可能已断开");
        RemoveClient(ch, notify: true);
        return false;
    }

    /// <summary>广播给所有客户端。</summary>
    public int Broadcast(byte[] data)
    {
        List<ClientChannel> snapshot;
        lock (_clients) snapshot = _clients.ToList();
        var ok = 0;
        foreach (var ch in snapshot)
        {
            if (TryWrite(ch, data)) ok++;
            else RemoveClient(ch, notify: false);
        }
        OnLog?.Invoke($"→ 广播 {data.Length} 字节，成功 {ok}/{snapshot.Count} 个客户端");
        return ok;
    }

    private static bool TryWrite(ClientChannel ch, byte[] data)
    {
        try
        {
            ch.Stream.Write(data, 0, data.Length);
            return true;
        }
        catch { return false; }
    }

    /// <summary>断开指定客户端。</summary>
    public void DisconnectClient(string clientId)
    {
        ClientChannel? ch;
        lock (_clients) ch = _clients.FirstOrDefault(c => c.Id == clientId);
        if (ch == null) return;
        RemoveClient(ch, notify: true);
        OnLog?.Invoke($"已手动断开客户端 [{ch.EndPoint}]");
    }

    private void RemoveClient(ClientChannel ch, bool notify)
    {
        lock (_clients) _clients.Remove(ch);
        ch.Dispose();
        if (notify)
        {
            OnLog?.Invoke($"客户端断开: [{ch.EndPoint}]");
            PublishClients();
        }
    }

    public int ClientCount { get { lock (_clients) return _clients.Count; } }

    private async Task AcceptLoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var tcp = await _listener!.AcceptTcpClientAsync(ct);
                EnableKeepAlive(tcp.Client);
                ClientChannel ch;
                lock (_clients)
                {
                    if (_clients.Count >= MaxClients)
                    {
                        // 达到容量上限：记录并关闭新连接，不波及已有会话
                        OnLog?.Invoke($"客户端 [{tcp.Client.RemoteEndPoint}] 接入被拒绝：已达最大客户端数 {MaxClients}");
                        tcp.Close();
                        continue;
                    }
                    ch = new ClientChannel(tcp);
                    _clients.Add(ch);
                }
                OnLog?.Invoke($"客户端接入: [{ch.EndPoint}]（共 {ClientCount} 个）");
                PublishClients();
                _ = ReceiveLoopAsync(ch, ct);
            }
            catch (OperationCanceledException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (SocketException ex)
            {
                // 暂时性错误（如连接被重置）不终止服务，退避后继续监听
                OnLog?.Invoke($"接受连接异常: {ex.Message}（服务继续监听）");
                try { await Task.Delay(500, ct); } catch { break; }
            }
            catch (Exception ex)
            {
                OnLog?.Invoke($"接受连接出错: {ex.Message}");
                break;
            }
        }
    }

    /// <summary>
    /// 启用 TCP KeepAlive：空闲 15 秒后每 2 秒探测，及时识别网线拔出/设备断电等
    /// “半开连接”（不启用时 ReadAsync 可能永远挂起，客户端列表显示为在线）。
    /// </summary>
    private static void EnableKeepAlive(Socket socket)
    {
        try
        {
            socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
            // SIO_KEEPALIVE_VALS: [onOff(4)][keepAliveTime ms(4)][keepAliveInterval ms(4)]
            var vals = new byte[12];
            BitConverter.GetBytes(1u).CopyTo(vals, 0);
            BitConverter.GetBytes(15_000u).CopyTo(vals, 4);
            BitConverter.GetBytes(2_000u).CopyTo(vals, 8);
            socket.IOControl(IOControlCode.KeepAliveValues, vals, vals);
        }
        catch { /* 某些平台不支持精细参数，保持系统默认 KeepAlive 即可 */ }
    }

    private async Task ReceiveLoopAsync(ClientChannel ch, CancellationToken ct)
    {
        var buffer = new byte[8192];
        try
        {
            while (!ct.IsCancellationRequested)
            {
                var n = await ch.Stream.ReadAsync(buffer, ct);
                if (n == 0) break;
                var data = new byte[n];
                Array.Copy(buffer, data, n);
                OnDataReceived?.Invoke(ch.Id, data);
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            OnLog?.Invoke($"客户端 [{ch.EndPoint}] 读取出错: {ex.Message}");
        }
        RemoveClient(ch, notify: true);
    }

    private void PublishClients()
    {
        List<TcpClientInfo> snapshot;
        lock (_clients)
        {
            snapshot = _clients.Select(c => new TcpClientInfo(c.Id, c.EndPoint)).ToList();
        }
        OnClientsChanged?.Invoke(snapshot);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Stop();
        GC.SuppressFinalize(this);
    }

    private sealed class ClientChannel : IDisposable
    {
        public string Id { get; } = Guid.NewGuid().ToString("N")[..8];
        public TcpClient Client { get; }
        public NetworkStream Stream { get; }
        public string EndPoint { get; }

        public ClientChannel(TcpClient client)
        {
            Client = client;
            Stream = client.GetStream();
            EndPoint = client.Client.RemoteEndPoint?.ToString() ?? "未知";
        }

        public void Dispose()
        {
            try { Stream.Dispose(); } catch { }
            try { Client.Dispose(); } catch { }
        }
    }
}
