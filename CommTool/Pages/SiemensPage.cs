using CommTool.Services;
using CommTool.Controls;
using Sharp7;

namespace CommTool.Pages;

/// <summary>西门子 S7 PLC 测试页（基于 Sharp7，MIT）</summary>
public partial class SiemensPage : UserControl, ICommPage
{
    private S7Client? _client;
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

    public SiemensPage()
    {
        InitializeComponent();
        _log = PageLogger.For(rtbLog);

        //IP 框后面插一个 ↻：S7 固定 102 端口，扫到就填
        LanScan.Attach(tblConfig, txtIp, txtIp, () => 102, _log,
            "扫描这个网段，把 102 端口能连上的 PLC 直接填进左边（约 1-2 秒）");
        LocalIpBadge.Attach(tblConfig, _log);
    }

    private async void btnConnect_Click(object sender, EventArgs e)
    {
        StatusChanged?.Invoke(StatusNavList.CommStatus.Running);   //连接中：黄灯
        S7Client? client = null;
        var ip = txtIp.Text.Trim();
        try
        {
            client = new S7Client();
            // 连接操作在后台线程执行，避免阻塞 UI
            var result = await Task.Run(() => client.ConnectTo(ip, (int)numRack.Value, (int)numSlot.Value));
            if (result == 0)
            {
                _client = client;
                CommPageKit.Connected(btnConnect, btnDisconnect, lblState, ip,
                                      _log, StatusChanged, $"机架 {numRack.Value} / 槽位 {numSlot.Value}");
                _log.Info($"协商 PDU 大小: {client.NegotiatedPduLength()} 字节");

                // 注册通讯发送器
                CommRegistry.Register("西门子PLC",
                    data =>
                    {
                        try
                        {
                            var bytes = System.Text.Encoding.UTF8.GetBytes(data);
                            return _client.DBWrite((int)numDb.Value, (int)numStart.Value, bytes.Length, bytes) == 0;
                        }
                        catch { return false; }
                    },
                    data =>
                    {
                        try
                        {
                            return _client.DBWrite((int)numDb.Value, (int)numStart.Value, data.Length, data) == 0;
                        }
                        catch { return false; }
                    });
            }
            else
            {
                CommPageKit.ConnectFailed(ip, 102, $"{client.ErrorText(result)} (代码 {result})",
                                          btnConnect, lblState, _log, StatusChanged);
            }
        }
        catch (Exception ex)
        {
            CommPageKit.ConnectFailed(ip, 102, "连接异常: " + ex.Message, btnConnect, lblState, _log, StatusChanged);
        }
        finally
        {
            // 未采纳的实例要释放，避免 native 资源泄漏
            if (_client != client) client?.Disconnect();
        }
    }

    private void btnDisconnect_Click(object sender, EventArgs e)
    {
        try { _client?.Disconnect(); } catch { }
        _client = null;
        CommPageKit.Disconnected(btnConnect, btnDisconnect, lblState, _log, StatusChanged);

        // 注销通讯发送器
        CommRegistry.Unregister("西门子PLC");
    }

    private void btnRead_Click(object sender, EventArgs e)
    {
        if (_client == null) { _log.Warn("请先连接"); return; }
        var len = (int)numLen.Value;
        var buffer = new byte[len];
        var start = (int)numStart.Value;
        int result;
        switch (cboArea.Text)
        {
            case "M 标志区":
                result = _client.MBRead(start, len, buffer);
                break;
            case "E 输入区":
                result = _client.EBRead(start, len, buffer);
                break;
            case "A 输出区":
                result = _client.ABRead(start, len, buffer);
                break;
            default:
                result = _client.DBRead((int)numDb.Value, start, len, buffer);
                break;
        }
        if (result == 0)
        {
            txtRaw.Text = HexTool.ToHex(buffer);
            FillResultTable(buffer);
            _log.Recv($"读取 {cboArea.Text} 成功，{len} 字节");
        }
        else
        {
            _log.Error($"读取失败: {_client.ErrorText(result)} (代码 {result})");
        }
    }

    private void FillResultTable(byte[] buffer)
    {
        dgvResult.Rows.Clear();
        for (var i = 0; i + 1 < buffer.Length; i += 2)
        {
            var int16 = S7.GetWordAt(buffer, i);
            var floatVal = i + 3 < buffer.Length ? S7.GetRealAt(buffer, i) : 0f;
            var dint = i + 3 < buffer.Length ? S7.GetDIntAt(buffer, i) : 0;
            dgvResult.Rows.Add(i, int16, floatVal.ToString("0.###"), dint);
        }
    }

    private void btnWrite_Click(object sender, EventArgs e)
    {
        if (_client == null) { _log.Warn("请先连接"); return; }
        var start = (int)numStart.Value;
        var area = cboArea.Text;
        if (area == "E 输入区") { _log.Warn("输入区 (E) 通常不可写"); }

        // 按写入类型选择编码（Int16 / Float 各 2/4 字节）
        byte[] buffer;
        var label = txtValue.Text.Trim();
        if (cboWType.Text == "Float")
        {
            if (!float.TryParse(label, out var f)) { _log.Error("写入值必须是 Float 实数"); return; }
            buffer = new byte[4];
            S7.SetRealAt(buffer, 0, f);
            label = $"{f}";
        }
        else
        {
            if (!short.TryParse(txtValue.Text.Trim(), out var value)) { _log.Error("写入值必须是 Int16 整数"); return; }
            buffer = new byte[2];
            S7.SetWordAt(buffer, 0, (ushort)value);
            label = $"{value}";
        }

        int result;
        switch (area)
        {
            case "M 标志区":
                result = _client.MBWrite(start, buffer.Length, buffer);
                break;
            case "E 输入区":
                result = _client.EBWrite(start, buffer.Length, buffer);
                break;
            case "A 输出区":
                result = _client.ABWrite(start, buffer.Length, buffer);
                break;
            default:
                result = _client.DBWrite((int)numDb.Value, start, buffer.Length, buffer);
                break;
        }
        if (result == 0) _log.Send($"写入 {area} 起始 {start} = {label} ({cboWType.Text}) 成功");
        else _log.Error($"写入失败: {_client.ErrorText(result)} (代码 {result})");
    }

    private void btnCpuInfo_Click(object sender, EventArgs e)
    {
        if (_client == null) { _log.Warn("请先连接"); return; }
        try
        {
            var info = new S7Client.S7CpuInfo();
            var result = _client.GetCpuInfo(ref info);
            if (result == 0)
            {
                _log.Info($"PLC 类型: {info.ModuleTypeName}");
                _log.Info($"模块名称: {info.ModuleName}");
                _log.Info($"序列号: {info.SerialNumber}");
                _log.Info($"AS 名称: {info.ASName}");
                _log.Info($"版权信息: {info.Copyright}");
            }
            else
            {
                _log.Error($"获取 CPU 信息失败: {_client.ErrorText(result)} (代码 {result})");
            }
        }
        catch (Exception ex)
        {
            _log.Error($"获取 CPU 信息异常: {ex.Message}");
        }
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        try { _client?.Disconnect(); } catch { }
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
            ["Rack"] = (int)numRack.Value,
            ["Slot"] = (int)numSlot.Value,
            ["Db"] = (int)numDb.Value,
            ["Start"] = (int)numStart.Value,
            ["Len"] = (int)numLen.Value,
            ["Area"] = cboArea.Text,
            ["WriteType"] = cboWType.Text,
            ["WriteValue"] = txtValue.Text,
            ["AutoStart"] = chkAutoStart.Checked,
        };
    }

    public void LoadSettings(Dictionary<string, object> settings)
    {
        if (settings == null) return;
        
        txtIp.Text = SettingsService.GetString(settings, "Ip", "127.0.0.1");
        numRack.Value = SettingsService.GetInt(settings, "Rack", 0);
        numSlot.Value = SettingsService.GetInt(settings, "Slot", 0);
        numDb.Value = SettingsService.GetInt(settings, "Db", 1);
        numStart.Value = SettingsService.GetInt(settings, "Start", 0);
        numLen.Value = SettingsService.GetInt(settings, "Len", 10);
        cboArea.Text = SettingsService.GetString(settings, "Area", "DB块");
        cboWType.Text = SettingsService.GetString(settings, "WriteType", "Int16");
        txtValue.Text = SettingsService.GetString(settings, "WriteValue", "0");
        chkAutoStart.Checked = SettingsService.GetBool(settings, "AutoStart", false);
    }
}
