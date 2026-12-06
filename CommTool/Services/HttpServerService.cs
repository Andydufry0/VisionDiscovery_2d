using System.Net;
using System.Text;

namespace CommTool.Services;

/// <summary>HTTP 请求记录</summary>
public sealed record HttpRequestRecord(string Time, string Method, string Url, string Client, string? UserAgent, string? ContentType, long ContentLength, double ElapsedMs);

/// <summary>
/// HTTP 服务器服务（HttpListener）：固定响应内容 + 完整请求日志。
/// 注意：监听非 localhost 地址需要管理员权限（或先用 netsh http add urlacl 注册）。
/// </summary>
public sealed class HttpServerService : IDisposable
{
    /// <summary>请求体大小上限（超过则拒绝，防止异常客户端撑爆内存）</summary>
    private const long MaxRequestBody = 4 * 1024 * 1024;

    private HttpListener? _listener;
    private CancellationTokenSource? _cts;
    private bool _disposed;

    public event Action<string>? OnLog;
    public event Action<HttpRequestRecord>? OnRequest;

    /// <summary>响应体内容</summary>
    public string ResponseBody { get; set; } = "Hello from CommTool";
    /// <summary>响应内容类型</summary>
    public string ContentType { get; set; } = "text/plain; charset=utf-8";
    /// <summary>响应状态码</summary>
    public int StatusCode { get; set; } = 200;

    public bool IsRunning => _listener?.IsListening == true;
    public int Port { get; private set; }

    /// <summary>当前监听地址；"+" 表示所有网卡，null 表示未启动</summary>
    public string? BindHost { get; private set; }

    /// <summary>
    /// 启动监听。
    /// host 传 "+" 或 "0.0.0.0" 表示所有网卡（HttpListener 用 "+" 表示通配）；
    /// 传 "localhost" 时同时注册 localhost 与 127.0.0.1（避免用 localhost 启动却从 127.0.0.1 访问得到 400）；
    /// 传具体 IP 时只监听该地址。
    /// 除 localhost 外的绑定都需要管理员权限或预先执行 netsh urlacl。
    /// </summary>
    public void Start(string host, int port)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_listener != null) throw new InvalidOperationException("HTTP 服务器已在运行");

        var h = (host ?? string.Empty).Trim();
        var prefixes = new List<string>();
        if (h.Length == 0 || h == "*" || h == "0.0.0.0" || h == "+")
        {
            h = "+";
            prefixes.Add($"http://+:{port}/");
        }
        else if (h.Equals("localhost", StringComparison.OrdinalIgnoreCase) || h == "127.0.0.1")
        {
            // HttpListener 按 Host 头严格匹配前缀；两个都注册，
            // 避免用 localhost 启动、却从 127.0.0.1 访问时得到 400
            h = "localhost";
            prefixes.Add($"http://localhost:{port}/");
            prefixes.Add($"http://127.0.0.1:{port}/");
        }
        else
        {
            prefixes.Add($"http://{h}:{port}/");
        }
        // 失败提示要用到前缀，必须在 Start 之前抓成局部变量：
        // 一旦 Start 抛异常，_listener 内部已释放，再读 _listener.Prefixes 会抛 ObjectDisposedException
        var primaryPrefix = prefixes[0];

        var listener = new HttpListener();
        foreach (var p in prefixes) listener.Prefixes.Add(p);
        var cts = new CancellationTokenSource();
        try
        {
            listener.Start();
        }
        catch (HttpListenerException ex)
        {
            try { listener.Close(); } catch { }
            cts.Dispose();

            // 5 = 拒绝访问（未授权前缀）；32/183 = 端口已被其他进程占用
            throw ex.ErrorCode switch
            {
                5 => new InvalidOperationException(
                    $"监听 {primaryPrefix} 被拒绝：需要管理员权限\n" +
                    $"解决：以管理员运行本程序，或 netsh http add urlacl url={primaryPrefix} user=Everyone", ex),
                32 or 183 => new InvalidOperationException(
                    $"端口 {port} 已被其他程序占用\n" +
                    $"解决：换一个端口，或执行 netstat -ano | findstr :{port} 查看占用进程", ex),
                _ => new InvalidOperationException($"监听 {primaryPrefix} 失败：{ex.Message}", ex)
            };
        }
        catch
        {
            try { listener.Close(); } catch { }
            cts.Dispose();
            throw;
        }

        _listener = listener;
        _cts = cts;
        Port = port;
        BindHost = h;

        if (h == "+")
        {
            var urls = NetAddressHelper.ReachableEndpoints(IPAddress.Any, port).Select(e => $"http://{e}/");
            OnLog?.Invoke($"HTTP 服务器已启动，监听所有网卡：{string.Join("　", urls)}");
        }
        else if (h == "localhost")
        {
            OnLog?.Invoke($"HTTP 服务器已启动（仅本机）：http://127.0.0.1:{port}/");
        }
        else
        {
            OnLog?.Invoke($"HTTP 服务器已启动：http://{h}:{port}/");
        }
        _ = AcceptLoopAsync(_cts.Token);
    }

    public void Stop()
    {
        if (_listener == null) return;
        var cts = _cts;
        _cts = null;
        try { cts?.Cancel(); } catch { }
        try { _listener.Stop(); } catch { }
        try { _listener.Close(); } catch { }
        _listener = null;
        cts?.Dispose();
        OnLog?.Invoke("HTTP 服务器已停止");
    }

    private async Task AcceptLoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested && _listener != null)
        {
            try
            {
                var ctx = await _listener.GetContextAsync().WaitAsync(ct);
                _ = HandleRequestAsync(ctx);
            }
            catch (OperationCanceledException) { break; }
            catch (HttpListenerException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (Exception ex)
            {
                OnLog?.Invoke($"接受请求出错: {ex.Message}");
                break;
            }
        }
    }

    private async Task HandleRequestAsync(HttpListenerContext ctx)
    {
        // 每请求独立超时（30 秒）：既不随服务器 Stop 被取消（在途请求应处理完），
        // 也避免只连不收的异常客户端长期占用处理任务
        using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var ct = timeoutCts.Token;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            var req = ctx.Request;
            // 注意：ctx.Response.Close() 之后 Request 属性即被释放，
            // 所有请求信息必须在关闭响应之前读取并快照
            var method = req.HttpMethod;
            var url = req.Url?.PathAndQuery ?? "/";
            var client = req.RemoteEndPoint?.ToString() ?? "-";
            var userAgent = req.UserAgent;
            var reqContentType = req.ContentType;
            var reqContentLength = req.ContentLength64;

            string? body = null;
            if (method != "GET" && method != "HEAD" && reqContentLength > 0)
            {
                if (reqContentLength > MaxRequestBody)
                {
                    ctx.Response.StatusCode = 413; // Payload Too Large
                    ctx.Response.Close();
                    OnLog?.Invoke($"{method} {url} ← 请求体 {reqContentLength} 字节超过 {MaxRequestBody} 上限，已拒绝");
                    return;
                }
                using var reader = new StreamReader(req.InputStream, req.ContentEncoding);
                body = await reader.ReadToEndAsync(ct);
            }

            var buffer = Encoding.UTF8.GetBytes(ResponseBody ?? string.Empty);
            ctx.Response.StatusCode = StatusCode;
            ctx.Response.ContentType = ContentType;
            // HEAD 按规范不返回响应体
            var isHead = method == "HEAD";
            ctx.Response.ContentLength64 = isHead ? 0 : buffer.Length;
            ctx.Response.Headers.Add("Access-Control-Allow-Origin", "*");
            if (!isHead)
                await ctx.Response.OutputStream.WriteAsync(buffer, ct);
            ctx.Response.Close();
            sw.Stop();

            var record = new HttpRequestRecord(
                DateTime.Now.ToString("HH:mm:ss.fff"),
                method, url, client, userAgent, reqContentType, reqContentLength,
                sw.Elapsed.TotalMilliseconds);
            OnRequest?.Invoke(record);
            OnLog?.Invoke($"{record.Method} {record.Url} ← {record.Client} {record.ElapsedMs:F1}ms {(body != null ? $"body={body.Length}B" : "")}");
        }
        catch (Exception ex)
        {
            OnLog?.Invoke($"处理请求出错: {ex.Message}");
            try { ctx.Response.Abort(); } catch { }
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
