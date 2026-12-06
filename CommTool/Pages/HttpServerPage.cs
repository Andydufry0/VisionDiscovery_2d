using System.Net;
using CommTool.Services;
using CommTool.Controls;

namespace CommTool.Pages;

/// <summary>HTTP 服务器测试页（HttpListener）</summary>
public partial class HttpServerPage : UserControl, ICommPage
{
    private const int MaxRequestRows = 500;
    private readonly ToolTip _tip = new();

    private readonly HttpServerService _server = new();
    private readonly PageLogger _log;

    /// <summary>状态变化事件：启动/停止时触发</summary>
    public event Action<StatusNavList.CommStatus>? StatusChanged;

    /// <summary>停止通讯（供互斥逻辑调用）</summary>
    public void StopComm()
    {
        if (btnStop.Enabled)
        {
            btnStop_Click(this, EventArgs.Empty);
        }
    }

    public HttpServerPage()
    {
        InitializeComponent();
        _log = PageLogger.For(rtbEvents);

        //「本机 IP」下拉右边插 ↻：原来它挂在下面地址栏后面，看着不像是在刷 IP
        TableLayoutUtil.InsertButtonRightOf(tblConfig, cboBindIp, btnRefreshAddr, 0);
        TableLayoutUtil.StyleIconButton(btnRefreshAddr);

        _server.OnLog += msg => _log.Info(msg);
        _server.OnRequest += record => UiHelper.Ui(this, () =>
        {
            var item = new ListViewItem(record.Time);
            item.SubItems.Add(record.Method);
            item.SubItems.Add(record.Url);
            item.SubItems.Add(record.Client);
            item.SubItems.Add(record.ContentLength > 0 ? $"{record.ContentLength} B" : "-");
            item.SubItems.Add($"{record.ElapsedMs:F1} ms");
            lvwRequests.Items.Add(item);
            while (lvwRequests.Items.Count > MaxRequestRows)
                lvwRequests.Items.RemoveAt(0);
            item.EnsureVisible();
        });

        // 运行中修改响应配置即时生效（服务每请求都会读取这些属性）
        txtResponse.TextChanged += (_, _) => _server.ResponseBody = txtResponse.Text;
        txtContentType.TextChanged += (_, _) => _server.ContentType = txtContentType.Text;
        numStatusCode.ValueChanged += (_, _) => _server.StatusCode = (int)numStatusCode.Value;

        AddressUi.FillCombo(cboBindIp, tblConfig);

        //进页面就提示一次：断链网卡上配着的地址不进下拉，
        //免得现场"我明明设了 192.168.1.101，怎么显示 .200"
        AddressUi.HintOffline(_log);
        RefreshAddrDisplay();
        cboBindIp.SelectedIndexChanged += (_, _) => RefreshAddrDisplay();
        cboBindIp.DropDown += (_, _) => AddressUi.FillCombo(cboBindIp, tblConfig, keepSelection: true);
        _tip.SetToolTip(btnRefreshAddr, "刷新本机 IP 与连接地址（插拔网线、换网段后点一下）");
        numPort.ValueChanged += (_, _) => RefreshAddrDisplay();
    }

    /// <summary>
    /// 「⟳」手动刷新本机 IP 与访问地址。HTTP 绑 0.0.0.0 时对应 HttpListener 的 “+”（所有网卡），
    /// 新插网线的 IP 立刻就能访问，刷新一下把地址显示出来即可。
    /// </summary>
    private void btnRefreshAddr_Click(object? sender, EventArgs e)
    {
        var r = AddressUi.RefreshAddress(cboBindIp, txtAddr, (int)numPort.Value, _server.IsRunning, "http");
        CommPageKit.Refreshed(r, lblState, _log, _server.IsRunning, "访问", "对方现在打不开页面");
    }

    /// <summary>刷新「客户端访问」：HTTP 的地址是 URL，必须带 http:// 与结尾斜杠才直观。</summary>
    private void RefreshAddrDisplay()
        => AddressUi.ShowAddress(txtAddr, AddressUi.SelectedIp(cboBindIp), (int)numPort.Value,
            _server.IsRunning, "http");

    private void btnCopyAddr_Click(object sender, EventArgs e)
        => AddressUi.CopyTo(btnCopyAddr, txtAddr, _log, AddressUi.SelectedIp(cboBindIp), (int)numPort.Value, "访问", "http");

    private void btnStart_Click(object sender, EventArgs e)
    {
        try
        {
            _server.ResponseBody = txtResponse.Text;
            _server.ContentType = txtContentType.Text;
            _server.StatusCode = (int)numStatusCode.Value;

            // HttpListener 用 "+" 表示所有网卡；选具体地址时只监听该网卡
            var bindErr = AddressUi.ValidateBind(cboBindIp);
            if (bindErr != null) { _log.Error(bindErr); return; }

            var ip = AddressUi.SelectedIp(cboBindIp);
            var host = ip.Equals(IPAddress.Any) ? "+" : ip.ToString();
            _server.Start(host, (int)numPort.Value);

            CommPageKit.SetRunning(btnStart, btnStop, true, cboBindIp, numPort);
            UiHelper.SetStatus(lblState, CommPageKit.RunningText, CommPageKit.OkColor);
            RefreshAddrDisplay();
            _log.Info($"客户端请访问：{AddressUi.OneLine(txtAddr.Text)}");
            StatusChanged?.Invoke(StatusNavList.CommStatus.Running);
        }
        catch (Exception ex)
        {
            // 多行提示（管理员权限 / netsh 命令）逐行输出，每行带时间戳，方便照着敲
            foreach (var line in ex.Message.Split('\n'))
            {
                var t = line.TrimEnd('\r').Trim();
                if (t.Length > 0) _log.Error(t);
            }
            if (ex.InnerException != null && !ex.Message.Contains("netsh", StringComparison.Ordinal))
                _log.Error($"原因: {ex.InnerException.Message}");
            _log.Info("仅做本机测试时，可把「本机 IP」选为 127.0.0.1，不需管理员权限");
            UiHelper.SetStatus(lblState, CommPageKit.FailedText, CommPageKit.BadColor);
            RefreshAddrDisplay();
            StatusChanged?.Invoke(StatusNavList.CommStatus.Error);
        }
    }

    private void btnStop_Click(object sender, EventArgs e)
    {
        _server.Stop();
        CommPageKit.SetRunning(btnStart, btnStop, false, cboBindIp, numPort);
        UiHelper.SetStatus(lblState, CommPageKit.StoppedText, CommPageKit.IdleColor);
        RefreshAddrDisplay();
        StatusChanged?.Invoke(StatusNavList.CommStatus.Stopped);
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        _server.Dispose();
        base.OnHandleDestroyed(e);
    }

    /// <summary>启动本页通讯（按钮和开机自动启动共用）</summary>
    public void StartComm()
    {
        btnStart_Click(this, EventArgs.Empty);
    }


    public Dictionary<string, object> SaveSettings()
    {
        return new Dictionary<string, object>
        {
            ["BindIp"] = cboBindIp.Text,
            ["Port"] = (int)numPort.Value,
            ["StatusCode"] = (int)numStatusCode.Value,
            ["ContentType"] = txtContentType.Text,
            ["Response"] = txtResponse.Text,
            ["AutoStart"] = chkAutoStart.Checked,
        };
    }

    public void LoadSettings(Dictionary<string, object> settings)
    {
        if (settings == null) return;
        
        cboBindIp.Text = SettingsService.GetString(settings, "BindIp", "0.0.0.0");
        numPort.Value = SettingsService.GetInt(settings, "Port", 8080);
        numStatusCode.Value = SettingsService.GetInt(settings, "StatusCode", 200);
        txtContentType.Text = SettingsService.GetString(settings, "ContentType", "text/plain");
        txtResponse.Text = SettingsService.GetString(settings, "Response", "Hello from CommTool!");
        chkAutoStart.Checked = SettingsService.GetBool(settings, "AutoStart", false);
    }
}
