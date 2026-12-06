using System.Net;
using CommTool.Services;
using CommTool.Controls;

namespace CommTool.Pages;

/// <summary>TCP 服务器测试页</summary>
public partial class TcpServerPage : UserControl, ICommPage
{
    private readonly TcpServerService _server = new();
    private readonly PageLogger _log;
    private readonly Dictionary<string, (long Recv, long Sent)> _stats = new();
    private readonly System.Windows.Forms.Timer _timer;
    private readonly ToolTip _tip = new();

    /// <summary>状态变化事件：启动/停止/连接/断开时触发</summary>
    public event Action<StatusNavList.CommStatus>? StatusChanged;

    /// <summary>停止通讯（供互斥逻辑调用）</summary>
    public void StopComm()
    {
        if (btnStop.Enabled)
        {
            btnStop_Click(this, EventArgs.Empty);
        }
    }

    public TcpServerPage()
    {
        InitializeComponent();
        _log = PageLogger.For(rtbLog);

        //「本机 IP」下拉右边插 ↻：原来它挂在下面地址栏后面，看着不像是在刷 IP
        TableLayoutUtil.InsertButtonRightOf(tblConfig, cboBindIp, btnRefreshAddr, 0);
        TableLayoutUtil.StyleIconButton(btnRefreshAddr);

        AddressUi.FillCombo(cboBindIp, tblConfig);

        //进页面就提示一次：断链网卡上配着的地址不进下拉，
        //免得现场"我明明设了 192.168.1.101，怎么显示 .200"
        AddressUi.HintOffline(_log);
        RefreshAddrDisplay();
        cboBindIp.SelectedIndexChanged += (_, _) => RefreshAddrDisplay();
        cboBindIp.DropDown += (_, _) => AddressUi.FillCombo(cboBindIp, tblConfig, keepSelection: true);
        numPort.ValueChanged += (_, _) => RefreshAddrDisplay();
        _tip.SetToolTip(btnRefreshAddr, "刷新本机 IP 与连接地址（插拔网线、换网段后点一下）");

        _server.OnLog += msg => _log.Info(msg);
        _server.OnClientsChanged += clients => UiHelper.Ui(this, () =>
        {
            RefreshClients(clients);
            // 有人连进来就亮绿；全断开但还在监听就回到黄。服务已停就不动状态（停止流程自己会置灰）
            if (!_server.IsRunning) return;
            StatusChanged?.Invoke(clients.Count > 0
                ? StatusNavList.CommStatus.Connected
                : StatusNavList.CommStatus.Running);
        });
        _server.OnDataReceived += (id, data) =>
        {
            lock (_stats)
            {
                _stats.TryGetValue(id, out var s);
                _stats[id] = (s.Recv + data.Length, s.Sent);
            }
            CommRegistry.NotifyReceived(data);
            UiHelper.UiIfVisible(this, () =>
            {
                _log.Recv($"← [{id}] {data.Length} 字节: {UiHelper.Preview(data, chkHex.Checked, cboEncoding.Text)}");
                UpdateStatsLabel();
            });
        };

        _timer = new System.Windows.Forms.Timer();
        _timer.Tick += (_, _) =>
        {
            var payload = UiHelper.BuildPayload(cboInput, chkHex, cboEncoding, out var err);
            if (payload == null) { _log.Error(err); chkTimer.Checked = false; _timer.Stop(); return; }
            if (payload.Length == 0) return;
            var ok = _server.Broadcast(payload);
            if (ok > 0) AddSentBytes(payload.Length * ok);
            UiHelper.Ui(this, UpdateStatsLabel);
        };
    }

    /// <summary>
    /// 「⟳」手动刷新本机 IP 与连接地址（插拔网线、换网段、DHCP 换了 IP 之后点一下）。
    /// 不做定时自动刷新：网卡枚举要遍历全部网卡，装了虚拟机网卡的机器单次可上百毫秒，
    /// 无人值守时反复扫是白耗资源；手动点击代价只有一次，而且行为完全可预期。
    /// </summary>
    private void btnRefreshAddr_Click(object? sender, EventArgs e)
    {
        var r = AddressUi.RefreshAddress(cboBindIp, txtAddr, (int)numPort.Value, _server.IsRunning);
        CommPageKit.Refreshed(r, lblState, _log, _server.IsRunning, "连接", "对方现在连不上");
    }

    private void UpdateStatsLabel() => lblClients.Text = $"客户端: {_server.ClientCount}";

    private void RefreshClients(IReadOnlyList<TcpClientInfo> clients)
    {
        var selectedId = lvwClients.SelectedItems.Count > 0 ? lvwClients.SelectedItems[0].Text : null;
        // 同步清理已断开客户端的统计条目，避免长时间运行时字典只增不减
        lock (_stats)
        {
            var live = clients.Select(c => c.Id).ToHashSet(StringComparer.Ordinal);
            foreach (var stale in _stats.Keys.Where(k => !live.Contains(k)).ToList())
                _stats.Remove(stale);
        }
        lvwClients.BeginUpdate();
        lvwClients.Items.Clear();
        bool firstItem = true;
        foreach (var c in clients)
        {
            (long Recv, long Sent) s = (0, 0);
            lock (_stats) _stats.TryGetValue(c.Id, out s);
            var item = new ListViewItem(c.Id);
            item.SubItems.Add(c.EndPoint);
            item.SubItems.Add(s.Recv.ToString());
            item.SubItems.Add(s.Sent.ToString());
            lvwClients.Items.Add(item);
            if (c.Id == selectedId) item.Selected = true;
            // 之前没选中过，自动选中第一个客户端
            if (firstItem && selectedId == null)
            {
                item.Selected = true;
            }
            firstItem = false;
        }
        lvwClients.EndUpdate();
        UpdateStatsLabel();
    }

    private string? SelectedClientId => lvwClients.SelectedItems.Count > 0 ? lvwClients.SelectedItems[0].Text : null;

    /// <summary>当前下拉选中的绑定地址</summary>
    private IPAddress CurrentBindIp => AddressUi.SelectedIp(cboBindIp);

    /// <summary>
    /// 刷新「对方连接地址」。这是本页最关键的一行：服务端绑定 0.0.0.0 时本身没有 IP 概念，
    /// 客户端必须知道工控机的实际地址才能连，所以要把地址直接摊在界面上，而不是只写进日志。
    /// </summary>
    private void RefreshAddrDisplay()
        => AddressUi.ShowAddress(txtAddr, CurrentBindIp, (int)numPort.Value, _server.IsRunning);

    private void btnCopyAddr_Click(object sender, EventArgs e)
        => AddressUi.CopyTo(btnCopyAddr, txtAddr, _log, CurrentBindIp, (int)numPort.Value, "连接");

    private void btnStart_Click(object sender, EventArgs e)
    {
        try
        {
            var bindErr = AddressUi.ValidateBind(cboBindIp);
            if (bindErr != null) { _log.Error(bindErr); return; }

            _server.Start(CurrentBindIp, (int)numPort.Value);
            CommPageKit.SetRunning(btnStart, btnStop, true, cboBindIp, numPort);
            UiHelper.SetStatus(lblState, CommPageKit.RunningText, CommPageKit.OkColor);
            RefreshAddrDisplay();
            _log.Info($"对方请连接：{AddressUi.OneLine(txtAddr.Text)}");
            StatusChanged?.Invoke(StatusNavList.CommStatus.Running);

            // 注册通讯发送器
            CommRegistry.Register("TCP服务器",
                data => _server.Broadcast(System.Text.Encoding.UTF8.GetBytes(data)) > 0,
                data => _server.Broadcast(data) > 0);
        }
        catch (Exception ex)
        {
            _log.Error($"启动失败: {ex.Message}");
            StartFailure.Explain(ex, _log, numPort.Value, () => AddressUi.FillCombo(cboBindIp, tblConfig, keepSelection: true));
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
        lock (_stats) _stats.Clear();
        lvwClients.Items.Clear();
        RefreshAddrDisplay();
        StatusChanged?.Invoke(StatusNavList.CommStatus.Stopped);

        // 注销通讯发送器
        CommRegistry.Unregister("TCP服务器");
    }

    private void btnSend_Click(object sender, EventArgs e) => btnSendToClient_Click(sender, e);

    private void btnSendToClient_Click(object sender, EventArgs e)
    {
        var id = SelectedClientId;
        // 没选中就默认发给第一个已连接的客户端
        if (id == null)
        {
            if (lvwClients.Items.Count == 0)
            {
                _log.Warn("没有已连接的客户端");
                return;
            }
            id = lvwClients.Items[0].Text;
            lvwClients.Items[0].Selected = true;
        }
        var payload = UiHelper.BuildPayload(cboInput, chkHex, cboEncoding, out var err);
        if (payload == null) { _log.Error(err); return; }
        if (payload.Length == 0) return;
        if (_server.SendTo(id, payload))
        {
            AddSentBytes(payload.Length, id);
            RefreshStatsOnly();
        }
    }

    private void btnBroadcast_Click(object sender, EventArgs e)
    {
        var payload = UiHelper.BuildPayload(cboInput, chkHex, cboEncoding, out var err);
        if (payload == null) { _log.Error(err); return; }
        if (payload.Length == 0) return;
        var ok = _server.Broadcast(payload);
        if (ok > 0) AddSentBytes(payload.Length * ok);
        RefreshStatsOnly();
    }

    private void btnDisconnectClient_Click(object sender, EventArgs e)
    {
        var id = SelectedClientId;
        if (id == null) { _log.Warn("请先选择要断开的客户端"); return; }
        _server.DisconnectClient(id);
        lock (_stats) _stats.Remove(id);
    }

    /// <summary>累加发送字节数；指定 clientId 时只累加该客户端。</summary>
    private void AddSentBytes(long bytes, string? clientId = null)
    {
        lock (_stats)
        {
            if (clientId == null)
            {
                foreach (var k in _stats.Keys.ToList())
                    _stats[k] = (_stats[k].Recv, _stats[k].Sent + bytes);
            }
            else
            {
                _stats.TryGetValue(clientId, out var s);
                _stats[clientId] = (s.Recv, s.Sent + bytes);
            }
        }
    }

    private void RefreshStatsOnly()
    {
        lvwClients.BeginUpdate();
        foreach (ListViewItem item in lvwClients.Items)
        {
            lock (_stats)
            {
                _stats.TryGetValue(item.Text, out var s);
                item.SubItems[2].Text = s.Recv.ToString();
                item.SubItems[3].Text = s.Sent.ToString();
            }
        }
        lvwClients.EndUpdate();
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        _timer.Stop();
        _server.Dispose();
        base.OnHandleDestroyed(e);
    }

    // 定时发送开关
    private void chkTimer_CheckedChanged(object sender, EventArgs e)
    {
        if (chkTimer.Checked)
        {
            _timer.Interval = (int)numTimerMs.Value;
            _timer.Start();
            _log.Info($"定时发送已开启，间隔 {numTimerMs.Value} ms（广播）");
        }
        else
        {
            _timer.Stop();
            _log.Info("定时发送已关闭");
        }
    }

    public Dictionary<string, object> SaveSettings()
    {
        return new Dictionary<string, object>
        {
            ["BindIp"] = cboBindIp.Text,
            ["Port"] = (int)numPort.Value,
            ["Hex"] = chkHex.Checked,
            ["Encoding"] = cboEncoding.Text,
            ["Timer"] = chkTimer.Checked,
            ["TimerMs"] = (int)numTimerMs.Value,
            ["Input"] = cboInput.Text,
            ["AutoStart"] = chkAutoStart.Checked
        };
    }

    public void LoadSettings(Dictionary<string, object> settings)
    {
        if (settings == null) return;
        
        cboBindIp.Text = SettingsService.GetString(settings, "BindIp", "0.0.0.0");
        numPort.Value = SettingsService.GetInt(settings, "Port", 8080);
        chkHex.Checked = SettingsService.GetBool(settings, "Hex", false);
        cboEncoding.Text = SettingsService.GetString(settings, "Encoding", "UTF-8");
        chkTimer.Checked = SettingsService.GetBool(settings, "Timer", false);
        numTimerMs.Value = SettingsService.GetInt(settings, "TimerMs", 1000);
        cboInput.Text = SettingsService.GetString(settings, "Input", "");
        chkAutoStart.Checked = SettingsService.GetBool(settings, "AutoStart", false);
    }

    /// <summary>启动本页通讯（按钮和开机自动启动共用）</summary>
    public void StartComm()
    {
        btnStart_Click(this, EventArgs.Empty);
    }

}
