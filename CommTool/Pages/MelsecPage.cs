using CommTool.Services;
using CommTool.Controls;
using HslCommunication.Profinet.Melsec;

namespace CommTool.Pages;

/// <summary>三菱 PLC (MC 协议) 测试页（基于 HslCommunication 7.0.1 免费版）</summary>
public partial class MelsecPage : UserControl, ICommPage
{
    private MelsecMcNet? _melsec;
    private readonly PageLogger _log;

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

    public MelsecPage()
    {
        InitializeComponent();
        _log = PageLogger.For(rtbLog);

        //IP 框后面插一个 ↻：点一下扫这个网段，把能连上的设备 IP 直接填进来
        LanScan.Attach(tblConfig, txtIp, txtIp, () => (int)numPort.Value, _log);
        LocalIpBadge.Attach(tblConfig, _log);
    }

    private async void btnConnect_Click(object sender, EventArgs e)
    {
        StatusChanged?.Invoke(StatusNavList.CommStatus.Running);   //连接中：黄灯
        var ip = txtIp.Text.Trim();
        var port = (int)numPort.Value;

        //文本和字节两条发送路径写的是同一件事，原来抄了两遍一模一样的 lambda
        bool WriteBytes(byte[] data)
        {
            try
            {
                var addr = txtAddr.Text.Trim();
                if (addr.Length == 0) addr = "D100";
                return _melsec != null && _melsec.Write(addr, data).IsSuccess;
            }
            catch { return false; }
        }

        try
        {
            _melsec = new MelsecMcNet(ip, port);
            // 连接操作在后台线程执行，避免阻塞 UI
            var result = await Task.Run(() => _melsec.ConnectServer());
            if (result.IsSuccess)
            {
                CommPageKit.Connected(btnConnect, btnDisconnect, lblState, $"{ip}:{port}",
                                      _log, StatusChanged, "三菱 MC");

                // 注册通讯发送器
                CommRegistry.Register("三菱PLC",
                    text => WriteBytes(System.Text.Encoding.UTF8.GetBytes(text)), WriteBytes);
            }
            else
            {
                _melsec = null;
                CommPageKit.ConnectFailed(ip, port, result.Message, btnConnect, lblState, _log, StatusChanged);
            }
        }
        catch (Exception ex)
        {
            _melsec = null;
            CommPageKit.ConnectFailed(ip, port, "连接异常: " + ex.Message, btnConnect, lblState, _log, StatusChanged);
        }
    }

    private void btnDisconnect_Click(object sender, EventArgs e)
    {
        try { _melsec?.ConnectClose(); } catch { }
        _melsec = null;
        CommPageKit.Disconnected(btnConnect, btnDisconnect, lblState, _log, StatusChanged);

        // 注销通讯发送器
        CommRegistry.Unregister("三菱PLC");
    }

    private void btnRead_Click(object sender, EventArgs e)
    {
        if (_melsec == null) { _log.Warn("请先连接"); return; }
        var addr = txtAddr.Text.Trim();
        if (addr.Length == 0) { _log.Error("请输入地址"); return; }
        try
        {
            HslPlcHelper.ReadIntoGrid(_melsec, cboType.Text, addr, (ushort)numCount.Value, dgvResult, _log);
        }
        catch (Exception ex)
        {
            _log.Error($"读取异常: {ex.Message}");
        }
    }

    private void btnWrite_Click(object sender, EventArgs e)
    {
        if (_melsec == null) { _log.Warn("请先连接"); return; }
        var addr = txtAddr.Text.Trim();
        var text = txtValue.Text.Trim();
        try
        {
            var result = HslPlcHelper.WriteValue(_melsec, cboType.Text, addr, text);
            if (result.IsSuccess) _log.Send($"写入 {addr} = {text} ({cboType.Text}) 成功");
            else _log.Error($"写入失败: {result.Message}");
        }
        catch (Exception ex)
        {
            _log.Error($"写入异常: {ex.Message}");
        }
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        try { _melsec?.ConnectClose(); } catch { }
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
            ["Ip"] = txtIp.Text,
            ["Port"] = (int)numPort.Value,
            ["Type"] = cboType.Text,
            ["Addr"] = txtAddr.Text,
            ["Count"] = (int)numCount.Value,
            ["WriteValue"] = txtValue.Text,
            ["AutoStart"] = chkAutoStart.Checked,
        };
    }

    public void LoadSettings(Dictionary<string, object> settings)
    {
        if (settings == null) return;
        
        txtIp.Text = SettingsService.GetString(settings, "Ip", "127.0.0.1");
        numPort.Value = SettingsService.GetInt(settings, "Port", 5000);
        cboType.Text = SettingsService.GetString(settings, "Type", "UInt16");
        txtAddr.Text = SettingsService.GetString(settings, "Addr", "D0");
        numCount.Value = SettingsService.GetInt(settings, "Count", 10);
        txtValue.Text = SettingsService.GetString(settings, "WriteValue", "");
        chkAutoStart.Checked = SettingsService.GetBool(settings, "AutoStart", false);
    }
}
