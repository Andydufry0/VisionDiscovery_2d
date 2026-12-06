using CommTool.Services;
using CommTool.Controls;

namespace CommTool.Pages;

/// <summary>HTTP 客户端测试页（HttpClient）</summary>
public partial class HttpClientPage : UserControl, ICommPage
{
    private readonly HttpClientService _client = new();
    private readonly PageLogger _log;

    // 这里刻意没有 StatusChanged：HTTP 客户端是"请求-响应"，没有长连接，
    // 导航栏不该为它亮"运行中/已连接"，否则现场会以为连接一直挂着。

    /// <summary>停止通讯（供互斥逻辑调用）</summary>
    public void StopComm()
    {
        // HTTP 客户端无需停止
    }

    public HttpClientPage()
    {
        InitializeComponent();
        // 让请求方法下拉框所在列按最长项（如 "DELETE"）撑开，避免被裁切
        UiHelper.FitDropDownColumn(cboMethod, tblRequest, 1);
        // 复用响应头区域显示日志
        _log = PageLogger.For(rtbHeaders);
    }

    private async void btnSend_Click(object sender, EventArgs e)
    {
        btnSend.Enabled = false;
        try
        {
            var headers = new Dictionary<string, string>();
            foreach (var line in txtHeaders.Lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var idx = line.IndexOf(':');
                if (idx <= 0) continue;
                headers[line[..idx].Trim()] = line[(idx + 1)..].Trim();
            }
            var method = cboMethod.Text;
            var body = method is "GET" or "HEAD" ? null : txtBody.Text;

            rtbHeaders.Clear();
            rtbBody.Clear();
            lblStatus.Text = "状态: 请求中...";
            lblStatus.ForeColor = Color.Gray;

            var result = await _client.SendAsync(method, txtUrl.Text.Trim(), headers, body, (int)numTimeout.Value);

            if (result.Success)
            {
                lblStatus.Text = $"状态: {result.StatusCode} {result.ReasonPhrase}   耗时: {result.ElapsedMs:F1} ms";
                lblStatus.ForeColor = Color.FromArgb(0, 122, 61);
                var sb = new System.Text.StringBuilder();
                foreach (var kv in result.Headers)
                    sb.AppendLine($"{kv.Key}: {kv.Value}");
                rtbHeaders.Text = sb.ToString();
                rtbBody.Text = result.Body;
                _log.Info($"请求完成 {method} {txtUrl.Text} -> {result.StatusCode}");
            }
            else
            {
                lblStatus.Text = $"状态: 失败   耗时: {result.ElapsedMs:F1} ms";
                lblStatus.ForeColor = CommPageKit.BadColor;
                rtbBody.Text = result.ErrorMessage ?? string.Empty;
                _log.Error($"请求失败: {result.ErrorMessage}");
            }
        }
        finally
        {
            btnSend.Enabled = true;
        }
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        _client.Dispose();
        base.OnHandleDestroyed(e);
    }

    public Dictionary<string, object> SaveSettings()
    {
        return new Dictionary<string, object>
        {
            ["Url"] = txtUrl.Text,
            ["Method"] = cboMethod.Text,
            ["Timeout"] = (int)numTimeout.Value,
            ["Headers"] = rtbHeaders.Text,
            ["Body"] = rtbBody.Text
        };
    }

    public void LoadSettings(Dictionary<string, object> settings)
    {
        if (settings == null) return;
        
        txtUrl.Text = SettingsService.GetString(settings, "Url", "");
        cboMethod.Text = SettingsService.GetString(settings, "Method", "GET");
        numTimeout.Value = SettingsService.GetInt(settings, "Timeout", 30);
        rtbHeaders.Text = SettingsService.GetString(settings, "Headers", "");
        rtbBody.Text = SettingsService.GetString(settings, "Body", "");
    }
}
