using System.Net;
using System.Text;

namespace CommTool.Services;

/// <summary>HTTP 响应结果</summary>
public sealed record HttpResult(
    bool Success,
    int StatusCode,
    string ReasonPhrase,
    Dictionary<string, string> Headers,
    string Body,
    double ElapsedMs,
    string? ErrorMessage = null);

/// <summary>
/// HTTP 客户端服务：任意方法 / 自定义头 / 请求体 / 超时控制。
/// </summary>
public sealed class HttpClientService : IDisposable
{
    private readonly SocketsHttpHandler _handler;
    private readonly HttpClient _client;
    private bool _disposed;

    public HttpClientService()
    {
        // HttpClient.Dispose 不会释放外部传入的 handler，需自行持有并释放
        _handler = new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            ConnectTimeout = TimeSpan.FromSeconds(5),
            // 测试工具必须直连目标设备；若走系统代理，工控机上的代理设置
            // 会导致请求被转发或拦截，结果完全不可预期
            UseProxy = false
        };
        _client = new HttpClient(_handler);
    }

    public async Task<HttpResult> SendAsync(string method, string url, Dictionary<string, string> headers, string? body, int timeoutSeconds, CancellationToken ct = default)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(Math.Max(1, timeoutSeconds)));

            using var request = new HttpRequestMessage(new HttpMethod(method), url);
            foreach (var kv in headers)
            {
                if (kv.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
                {
                    // 内容类型头必须挂到 Content 上；无请求体时不创建
                    if (body != null)
                        request.Content = new StringContent(body, Encoding.UTF8, kv.Value);
                }
                else
                {
                    request.Headers.TryAddWithoutValidation(kv.Key, kv.Value);
                }
            }
            if (body != null && request.Content == null)
                request.Content = new StringContent(body, Encoding.UTF8);

            using var response = await _client.SendAsync(request, cts.Token);
            var text = await response.Content.ReadAsStringAsync(cts.Token);
            sw.Stop();

            var respHeaders = new Dictionary<string, string>();
            foreach (var h in response.Headers)
                respHeaders[h.Key] = string.Join(", ", h.Value);
            foreach (var h in response.Content.Headers)
                respHeaders[h.Key] = string.Join(", ", h.Value);

            return new HttpResult(true, (int)response.StatusCode, response.ReasonPhrase ?? string.Empty, respHeaders, text, sw.Elapsed.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            return new HttpResult(false, 0, string.Empty, new Dictionary<string, string>(), string.Empty, sw.Elapsed.TotalMilliseconds, ex.Message);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _client.Dispose();
        _handler.Dispose();
        GC.SuppressFinalize(this);
    }
}
