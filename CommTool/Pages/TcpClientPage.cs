using CommTool.Services;
using CommTool.Controls;

namespace CommTool.Pages;

/// <summary>TCP 客户端测试页</summary>
public partial class TcpClientPage : UserControl, ICommPage
{
    private readonly TcpClientService _client = new();
    private readonly PageLogger _log;
    private long _recvBytes, _sentBytes;
    private int _connectSeq;   //连接序号：防止上一次失败后延迟置灰，把新一次连接的状态盖掉
    private readonly System.Windows.Forms.Timer _timer;

    /// <summary>状态变化事件：连接/断开时触发</summary>
    public event Action<StatusNavList.CommStatus>? StatusChanged;

    /// <summary>停止通讯（供互斥逻辑调用）</summary>
    public void StopComm()
    {
        if (btnDisconnect.Enabled)
        {
            btnDisconnect_Click(this, EventArgs.Empty);
        }
    }

    public TcpClientPage()
    {
        InitializeComponent();
        _log = PageLogger.For(rtbLog);

        //IP 框后面插一个 ↻：点一下扫这个网段，把能连上的设备 IP 直接填进来
        LanScan.Attach(tblConfig, txtHost, txtHost, () => (int)numPort.Value, _log);

        //行尾显示本机 IP + ↻：扫码扫哪个网段由本机地址决定，插拔网线后要能立刻看到
        LocalIpBadge.Attach(tblConfig, _log);

        _client.OnLog += msg => _log.Info(msg);
        _client.OnDataReceived += data =>
        {
            Interlocked.Add(ref _recvBytes, data.Length);
            CommRegistry.NotifyReceived(data);
            UiHelper.UiIfVisible(this, () =>
            {
                _log.Recv($"← {data.Length} 字节: {UiHelper.Preview(data, chkHex.Checked, cboEncoding.Text)}");
                UpdateStats();
            });
        };
        _client.OnConnectionChanged += connected => UiHelper.Ui(this, () =>
        {
            btnConnect.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            UiHelper.SetStatus(lblState, connected ? "● 已连接" : CommPageKit.IdleText,
                connected ? CommPageKit.OkColor : CommPageKit.IdleColor);
            UpdateStats();
            StatusChanged?.Invoke(connected ? StatusNavList.CommStatus.Connected : StatusNavList.CommStatus.Stopped);
        });
        _client.OnReconnecting += waiting => UiHelper.Ui(this, () =>
        {
            if (waiting)
            {
                UiHelper.SetStatus(lblState, "● 等待重连...", CommPageKit.WaitColor);
                StatusChanged?.Invoke(StatusNavList.CommStatus.Running);   //重连中：黄灯
            }
            else
            {
                // 重连结束：如果未连接且未勾选自动重连，变灰
                if (!_client.IsConnected && !chkAutoReconnect.Checked)
                {
                    UiHelper.SetStatus(lblState, CommPageKit.IdleText, CommPageKit.IdleColor);
                    StatusChanged?.Invoke(StatusNavList.CommStatus.Stopped);
                }
            }
        });

        // 监听自动重连复选框变化：取消勾选时，如果正在重连中，停止重连
        chkAutoReconnect.CheckedChanged += (_, _) =>
        {
            if (!chkAutoReconnect.Checked && !_client.IsConnected)
            {
                // 取消勾选且未连接：停止重连，状态变灰
                _client.AutoReconnect = false;
                UiHelper.SetStatus(lblState, CommPageKit.IdleText, CommPageKit.IdleColor);
                StatusChanged?.Invoke(StatusNavList.CommStatus.Stopped);
            }
            else
            {
                _client.AutoReconnect = chkAutoReconnect.Checked;
            }
        };

        _timer = new System.Windows.Forms.Timer();
        _timer.Tick += (_, _) =>
        {
            var payload = UiHelper.BuildPayload(cboInput, chkHex, cboEncoding, out var err);
            if (payload == null) { _log.Error(err); chkTimer.Checked = false; _timer.Stop(); return; }
            if (payload.Length == 0) return;
            if (_client.Send(payload))
            {
                Interlocked.Add(ref _sentBytes, payload.Length);
                var encoding = System.Text.Encoding.GetEncoding(cboEncoding.Text);
                _log.Send($"→ {encoding.GetString(payload)}");
            }
            UiHelper.Ui(this, UpdateStats);
        };
    }

    private void UpdateStats() => lblStats.Text = $"收: {Interlocked.Read(ref _recvBytes)} B   发: {Interlocked.Read(ref _sentBytes)} B";

    private async void btnConnect_Click(object sender, EventArgs e)
    {
        StatusChanged?.Invoke(StatusNavList.CommStatus.Running);   //连接中：黄灯
        int seq = ++_connectSeq;
        var ip = txtHost.Text.Trim();
        var port = (int)numPort.Value;
        try
        {
            _client.AutoReconnect = chkAutoReconnect.Checked;
            await _client.ConnectAsync(ip, port);
            StatusChanged?.Invoke(StatusNavList.CommStatus.Connected);
            
            // 注册通讯发送器
            CommRegistry.Register("TCP客户端",
                data => _client.Send(System.Text.Encoding.UTF8.GetBytes(data)),
                data => _client.Send(data));
        }
        catch (Exception ex)
        {
            _log.Error($"连接失败: {ex.Message}");
            NetProbe.Check(ip, port, why => _log.Error("网络自检: " + why));
            // 如果勾选了自动重连，保持红色（会持续重试）；否则先变红再变灰
            if (chkAutoReconnect.Checked)
            {
                StatusChanged?.Invoke(StatusNavList.CommStatus.Error);
            }
            else
            {
                StatusChanged?.Invoke(StatusNavList.CommStatus.Error);
                // 延迟后变灰，表示不再重试。这 1.5 秒里用户可能已经改好地址又连上了，
                // 只有「没人接管这次连接序号、且确实没连上」才置灰，否则会把绿的盖成灰的
                await Task.Delay(1500);
                if (seq == _connectSeq && !_client.IsConnected)
                    StatusChanged?.Invoke(StatusNavList.CommStatus.Stopped);
            }
        }
    }

    private void btnDisconnect_Click(object sender, EventArgs e)
    {
        _connectSeq++;   //作废还在等待的延迟置灰
        _client.Disconnect();
        StatusChanged?.Invoke(StatusNavList.CommStatus.Stopped);
        
        // 注销通讯发送器
        CommRegistry.Unregister("TCP客户端");
    }

    private void btnSend_Click(object sender, EventArgs e)
    {
        var payload = UiHelper.BuildPayload(cboInput, chkHex, cboEncoding, out var err);
        if (payload == null) { _log.Error(err); return; }
        if (payload.Length == 0) return;
        if (_client.Send(payload))
        {
            Interlocked.Add(ref _sentBytes, payload.Length);
            var encoding = System.Text.Encoding.GetEncoding(cboEncoding.Text);
            _log.Send($"→ {encoding.GetString(payload)}");
        }
        UpdateStats();
    }

    private void chkTimer_CheckedChanged(object sender, EventArgs e)
    {
        if (chkTimer.Checked)
        {
            _timer.Interval = (int)numTimerMs.Value;
            _timer.Start();
            _log.Info($"定时发送已开启，间隔 {numTimerMs.Value} ms");
        }
        else
        {
            _timer.Stop();
            _log.Info("定时发送已关闭");
        }
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        _timer.Stop();
        _client.Dispose();
        base.OnHandleDestroyed(e);
    }

    /// <summary>启动本页通讯（按钮和开机自动启动共用）</summary>
    public void StartComm()
    {
        btnConnect_Click(this, EventArgs.Empty);
    }


    public Dictionary<string, object> SaveSettings()
    {
        return new Dictionary<string, object>
        {
            ["Host"] = txtHost.Text,
            ["Port"] = (int)numPort.Value,
            ["AutoReconnect"] = chkAutoReconnect.Checked,
            ["Hex"] = chkHex.Checked,
            ["Encoding"] = cboEncoding.Text,
            ["Timer"] = chkTimer.Checked,
            ["TimerMs"] = (int)numTimerMs.Value,
            ["Input"] = cboInput.Text,
            ["AutoStart"] = chkAutoStart.Checked,
        };
    }

    public void LoadSettings(Dictionary<string, object> settings)
    {
        if (settings == null) return;
        
        txtHost.Text = SettingsService.GetString(settings, "Host", "");
        numPort.Value = SettingsService.GetInt(settings, "Port", 8080);
        chkAutoReconnect.Checked = SettingsService.GetBool(settings, "AutoReconnect", false);
        chkHex.Checked = SettingsService.GetBool(settings, "Hex", false);
        cboEncoding.Text = SettingsService.GetString(settings, "Encoding", "UTF-8");
        chkTimer.Checked = SettingsService.GetBool(settings, "Timer", false);
        numTimerMs.Value = SettingsService.GetInt(settings, "TimerMs", 1000);
        cboInput.Text = SettingsService.GetString(settings, "Input", "");
        chkAutoStart.Checked = SettingsService.GetBool(settings, "AutoStart", false);
    }
}
