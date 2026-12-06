using System.Net;
using CommTool.Services;
using CommTool.Controls;

namespace CommTool.Pages;

/// <summary>UDP 通讯测试页（单端口收发）</summary>
public partial class UdpPage : UserControl, ICommPage
{
    private readonly UdpService _udp = new();
    private readonly ToolTip _tip = new();
    private readonly PageLogger _log;
    private long _recvBytes, _sentBytes;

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

    public UdpPage()
    {
        InitializeComponent();
        _log = PageLogger.For(rtbLog);

        //「本机 IP」下拉右边插 ↻：原来它挂在下面地址栏后面，看着不像是在刷 IP
        TableLayoutUtil.InsertButtonRightOf(tblLocal, cboBindIp, btnRefreshAddr, 0);
        TableLayoutUtil.StyleIconButton(btnRefreshAddr);

        //远端 IP 后面插一个 ↻：UDP 没法用 TCP 探端口，只 ping 找在线的主机（传 0）
        LanScan.Attach(tblRemote, txtRemoteHost, txtRemoteHost, () => 0, _log,
            "扫描这个网段，把在线的主机 IP 直接填进左边（只 ping，不探端口）");

        AddressUi.FillCombo(cboBindIp, tblLocal);

        //进页面就提示一次：断链网卡上配着的地址不进下拉，
        //免得现场"我明明设了 192.168.1.101，怎么显示 .200"
        AddressUi.HintOffline(_log);
        RefreshAddrDisplay();
        cboBindIp.SelectedIndexChanged += (_, _) => RefreshAddrDisplay();
        cboBindIp.DropDown += (_, _) => AddressUi.FillCombo(cboBindIp, tblLocal, keepSelection: true);
        numLocalPort.ValueChanged += (_, _) => RefreshAddrDisplay();
        _tip.SetToolTip(btnRefreshAddr, "刷新本机 IP 与连接地址（插拔网线、换网段后点一下）");

        _udp.OnLog += msg => _log.Info(msg);
        _udp.OnDataReceived += (endpoint, data) =>
        {
            Interlocked.Add(ref _recvBytes, data.Length);
            CommRegistry.NotifyReceived(data);
            UiHelper.Ui(this, () =>
            {
                _log.Recv($"← [{endpoint}] {data.Length} 字节: {UiHelper.Preview(data, chkHex.Checked, cboEncoding.Text)}");
                UpdateStats();
            });
        };
    }

    /// <summary>
    /// 「⟳」手动刷新本机 IP 与接收地址。手动而非自动：网卡枚举代价不低，让用户按需点。
    /// </summary>
    private void btnRefreshAddr_Click(object? sender, EventArgs e)
    {
        var r = AddressUi.RefreshAddress(cboBindIp, txtAddr, (int)numLocalPort.Value, _udp.IsRunning);
        CommPageKit.Refreshed(r, lblState, _log, _udp.IsRunning, "接收", "对方现在发不过来");
    }

    private void UpdateStats() => lblStats.Text = $"收: {Interlocked.Read(ref _recvBytes)} B   发: {Interlocked.Read(ref _sentBytes)} B";

    /// <summary>刷新「对方发数据到」：UDP 没有连接概念，对方必须知道本机地址才能把包发过来。</summary>
    private void RefreshAddrDisplay()
        => AddressUi.ShowAddress(txtAddr, AddressUi.SelectedIp(cboBindIp), (int)numLocalPort.Value, _udp.IsRunning);

    private void btnCopyAddr_Click(object sender, EventArgs e)
        => AddressUi.CopyTo(btnCopyAddr, txtAddr, _log, AddressUi.SelectedIp(cboBindIp), (int)numLocalPort.Value, "接收");

    private void btnStart_Click(object sender, EventArgs e)
    {
        try
        {
            var bindErr = AddressUi.ValidateBind(cboBindIp);
            if (bindErr != null) { _log.Error(bindErr); return; }

            _udp.Start(AddressUi.SelectedIp(cboBindIp), (int)numLocalPort.Value);
            CommPageKit.SetRunning(btnStart, btnStop, true, cboBindIp, numLocalPort);
            UiHelper.SetStatus(lblState, CommPageKit.RunningText, CommPageKit.OkColor);
            RefreshAddrDisplay();
            _log.Info($"对方请发到：{AddressUi.OneLine(txtAddr.Text)}");
            StatusChanged?.Invoke(StatusNavList.CommStatus.Running);

            // 注册通讯发送器：异步发送用 Task.Run 包一层，避免在调用方线程上 .Result 阻塞
            CommRegistry.Register("UDP",
                data => Task.Run(async () => await _udp.SendAsync(txtRemoteHost.Text.Trim(), (int)numRemotePort.Value, System.Text.Encoding.UTF8.GetBytes(data))).Result,
                data => Task.Run(async () => await _udp.SendAsync(txtRemoteHost.Text.Trim(), (int)numRemotePort.Value, data)).Result);
        }
        catch (Exception ex)
        {
            _log.Error($"启动失败: {ex.Message}");
            StartFailure.Explain(ex, _log, numLocalPort.Value, () => AddressUi.FillCombo(cboBindIp, tblLocal, keepSelection: true));
            UiHelper.SetStatus(lblState, CommPageKit.FailedText, CommPageKit.BadColor);
            RefreshAddrDisplay();
            StatusChanged?.Invoke(StatusNavList.CommStatus.Error);
        }
    }

    private void btnStop_Click(object sender, EventArgs e)
    {
        _udp.Stop();
        CommPageKit.SetRunning(btnStart, btnStop, false, cboBindIp, numLocalPort);
        UiHelper.SetStatus(lblState, CommPageKit.StoppedText, CommPageKit.IdleColor);
        RefreshAddrDisplay();
        StatusChanged?.Invoke(StatusNavList.CommStatus.Stopped);

        // 注销通讯发送器
        CommRegistry.Unregister("UDP");
    }

    private async void btnSend_Click(object sender, EventArgs e)
    {
        var payload = UiHelper.BuildPayload(cboInput, chkHex, cboEncoding, out var err);
        if (payload == null) { _log.Error(err); return; }
        if (payload.Length == 0) return;
        if (await _udp.SendAsync(txtRemoteHost.Text.Trim(), (int)numRemotePort.Value, payload))
        {
            Interlocked.Add(ref _sentBytes, payload.Length);
            UpdateStats();
        }
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        _udp.Dispose();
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
            ["LocalPort"] = (int)numLocalPort.Value,
            ["RemoteHost"] = txtRemoteHost.Text,
            ["RemotePort"] = (int)numRemotePort.Value,
            ["Hex"] = chkHex.Checked,
            ["Encoding"] = cboEncoding.Text,
            ["Input"] = cboInput.Text,
            ["AutoStart"] = chkAutoStart.Checked,
        };
    }

    public void LoadSettings(Dictionary<string, object> settings)
    {
        if (settings == null) return;
        
        cboBindIp.Text = SettingsService.GetString(settings, "BindIp", "0.0.0.0");
        numLocalPort.Value = SettingsService.GetInt(settings, "LocalPort", 8081);
        txtRemoteHost.Text = SettingsService.GetString(settings, "RemoteHost", "");
        numRemotePort.Value = SettingsService.GetInt(settings, "RemotePort", 8082);
        chkHex.Checked = SettingsService.GetBool(settings, "Hex", false);
        cboEncoding.Text = SettingsService.GetString(settings, "Encoding", "UTF-8");
        cboInput.Text = SettingsService.GetString(settings, "Input", "");
        chkAutoStart.Checked = SettingsService.GetBool(settings, "AutoStart", false);
    }
}
