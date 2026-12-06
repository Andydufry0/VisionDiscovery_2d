using CommTool.Services;
using CommTool.Controls;

namespace CommTool.Pages;

/// <summary>EtherNet/IP (Allen-Bradley Logix) 客户端测试页（纯 BCL 手写实现，零依赖）</summary>
public partial class EipPage : UserControl, ICommPage
{
    private EipClient? _client;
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

    // CIP 数据类型代码
    private const ushort T_BOOL = 0x00C1;
    private const ushort T_SINT = 0x00C2;
    private const ushort T_INT = 0x00C3;
    private const ushort T_DINT = 0x00C4;
    private const ushort T_LINT = 0x00C5;
    private const ushort T_REAL = 0x00CA;
    private const ushort T_LREAL = 0x00CB;

    public EipPage()
    {
        InitializeComponent();
        _log = PageLogger.For(rtbLog);

        //IP 框后面插一个 ↻：点一下扫这个网段，把能连上的设备 IP 直接填进来
        LanScan.Attach(tblConfig, txtIp, txtIp,
            () => int.TryParse(txtPort.Text.Trim(), out var p) ? p : 44818, _log);
        LocalIpBadge.Attach(tblConfig, _log);
    }

    private static ushort TypeCodeOf(string name) => name switch
    {
        "BOOL" => T_BOOL,
        "SINT" => T_SINT,
        "INT" => T_INT,
        "DINT" => T_DINT,
        "LINT" => T_LINT,
        "REAL" => T_REAL,
        "LREAL" => T_LREAL,
        _ => T_DINT
    };

    private async void btnConnect_Click(object sender, EventArgs e)
    {
        var ip = txtIp.Text.Trim();
        var port = UiHelper.ParseInt(txtPort, 44818);
        if (ip.Length == 0) { _log.Error("IP 地址不能为空"); return; }
        if (port is < 1 or > 65535)
        {
            _log.Error("端口必须是 1-65535 的整数");
            return;
        }

        StatusChanged?.Invoke(StatusNavList.CommStatus.Running);   //连接中：黄灯
        btnConnect.Enabled = false;
        UiHelper.SetStatus(lblState, "● 连接中...", CommPageKit.WaitColor);
        _client = new EipClient();
        _client.OnLog += msg => _log.Info(msg);
        try
        {
            await _client.ConnectAsync(ip, port, txtRoute.Text.Trim());
            CommPageKit.Connected(btnConnect, btnDisconnect, lblState, $"{ip}:{port}",
                                  _log, StatusChanged, $"EIP 路由 '{txtRoute.Text.Trim()}'");

            // 注册通讯发送器：文本和字节两条路只差一次编码，写同一个 tag
            // 异步写入用 Task.Run 包一层，避免在调用方线程上 .Result 阻塞
            bool WriteTag(byte[] bytes)
            {
                try
                {
                    var tag = txtTag.Text.Trim();
                    if (tag.Length == 0) tag = "VisionResult";
                    return _client != null && Task.Run(async () => await _client.WriteTagAsync(tag, T_SINT, bytes)).Result == 0;
                }
                catch { return false; }
            }

            CommRegistry.Register("EIP客户端",
                data => WriteTag(System.Text.Encoding.UTF8.GetBytes(data)),
                WriteTag);
        }
        catch (Exception ex)
        {
            _client?.Dispose();
            _client = null;
            CommPageKit.ConnectFailed(ip, port, ex.Message, btnConnect, lblState, _log, StatusChanged);
        }
    }

    private void btnDisconnect_Click(object sender, EventArgs e)
    {
        try { _client?.Disconnect(); } catch { }
        _client?.Dispose();
        _client = null;
        CommPageKit.Disconnected(btnConnect, btnDisconnect, lblState, _log, StatusChanged);

        // 注销通讯发送器
        CommRegistry.Unregister("EIP客户端");
    }

    private async void btnRead_Click(object sender, EventArgs e)
    {
        if (_client == null) { _log.Warn("请先连接"); return; }
        var tag = txtTag.Text.Trim();
        if (tag.Length == 0) { _log.Error("Tag 名称不能为空"); return; }
        var count = (ushort)numCount.Value;
        try
        {
            var (status, typeCode, data) = await _client.ReadTagAsync(tag, count);
            if (status != 0)
            {
                _log.Error($"读取失败: {EipClient.StatusText(status)}");
                return;
            }
            var typeName = EipClient.TypeName(typeCode);
            txtRaw.Text = $"{tag} [{typeName}] x{count} ({data?.Length ?? 0} 字节): {HexTool.ToHex(data ?? Array.Empty<byte>())}";
            FillResultTable(typeCode, data ?? Array.Empty<byte>());
            _log.Recv($"读取 {tag} 成功: 类型 {typeName}, {count} 个元素, {data?.Length ?? 0} 字节");
        }
        catch (Exception ex)
        {
            _log.Error($"读取异常: {ex.Message}");
        }
    }

    private async void btnWrite_Click(object sender, EventArgs e)
    {
        if (_client == null) { _log.Warn("请先连接"); return; }
        var tag = txtWTag.Text.Trim();
        if (tag.Length == 0) { _log.Error("Tag 名称不能为空"); return; }
        var typeName = cboWType.Text;
        var typeCode = TypeCodeOf(typeName);
        if (!TryEncodeValue(typeName, txtWValue.Text, out var data, out var error))
        {
            _log.Error(error);
            return;
        }
        try
        {
            var status = await _client.WriteTagAsync(tag, typeCode, data);
            if (status == 0)
                _log.Send($"写入 {tag} = [{typeName}] {txtWValue.Text} 成功");
            else
                _log.Error($"写入失败: {EipClient.StatusText(status)}");
        }
        catch (Exception ex)
        {
            _log.Error($"写入异常: {ex.Message}");
        }
    }

    /// <summary>
    /// 按类型把文本编码为小端字节数组（CIP 数据为小端）。
    /// 支持逗号分隔多值（数组写入）。
    /// </summary>
    private static bool TryEncodeValue(string typeName, string text, out byte[] data, out string error)
    {
        data = Array.Empty<byte>();
        error = string.Empty;
        var parts = text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0) { error = "写入值不能为空"; return false; }
        var list = new List<byte>();
        try
        {
            foreach (var part in parts)
            {
                byte[] item = typeName switch
                {
                    // BOOL 支持 1/0、true/false、on/off（早期版本用 byte.TryParse，true 会被静默写成 0）
                    "BOOL" => new[] { ParseBoolText(part) ? (byte)1 : (byte)0 },
                    "SINT" => new[] { (byte)sbyte.Parse(part) },
                    "INT" => BitConverter.GetBytes(short.Parse(part)),
                    "DINT" => BitConverter.GetBytes(int.Parse(part)),
                    "LINT" => BitConverter.GetBytes(long.Parse(part)),
                    "REAL" => BitConverter.GetBytes(float.Parse(part)),
                    "LREAL" => BitConverter.GetBytes(double.Parse(part)),
                    _ => throw new InvalidOperationException($"不支持的类型 {typeName}")
                };
                list.AddRange(item);
            }
        }
        catch (Exception ex)
        {
            error = $"值 [{text}] 不是合法的 {typeName}（多个值用逗号分隔）: {ex.Message}";
            return false;
        }
        data = list.ToArray();
        return true;
    }

    /// <summary>解析布尔文本：1/0、true/false、on/off（不区分大小写），无法识别时抛异常。</summary>
    private static bool ParseBoolText(string text) => text.Trim().ToLowerInvariant() switch
    {
        "1" or "true" or "on" => true,
        "0" or "false" or "off" => false,
        _ => throw new FormatException($"'{text}' 不是有效的布尔值（可用 1/0、true/false、on/off）")
    };

    /// <summary>按实际 CIP 类型逐元素解析并填充表格。</summary>
    private void FillResultTable(ushort typeCode, byte[] data)
    {
        dgvResult.Rows.Clear();
        switch (typeCode)
        {
            case T_BOOL:
                // ControlLogix 中 BOOL 数组按位打包，逐字节显示 8 个位状态
                for (var i = 0; i < data.Length; i++)
                {
                    var bits = string.Join(" ", Enumerable.Range(0, 8).Select(b => (data[i] >> b) & 1));
                    dgvResult.Rows.Add(i, "", "", "", "", bits);
                }
                break;
            case T_SINT:
                for (var i = 0; i < data.Length; i++)
                    dgvResult.Rows.Add(i, (sbyte)data[i], "", "", "", "");
                break;
            case T_INT:
                for (var i = 0; i + 1 < data.Length; i += 2)
                    dgvResult.Rows.Add(i / 2, BitConverter.ToInt16(data, i), "", "", "", "");
                break;
            case T_DINT:
                for (var i = 0; i + 3 < data.Length; i += 4)
                    dgvResult.Rows.Add(i / 4, "", BitConverter.ToInt32(data, i), "", "", "");
                break;
            case T_LINT:
                for (var i = 0; i + 7 < data.Length; i += 8)
                    dgvResult.Rows.Add(i / 8, "", "", "", BitConverter.ToInt64(data, i), "");
                break;
            case T_REAL:
                for (var i = 0; i + 3 < data.Length; i += 4)
                    dgvResult.Rows.Add(i / 4, "", "", BitConverter.ToSingle(data, i).ToString("0.###"), "", "");
                break;
            case T_LREAL:
                for (var i = 0; i + 7 < data.Length; i += 8)
                    dgvResult.Rows.Add(i / 8, "", "", "", BitConverter.ToDouble(data, i).ToString("0.###"), "");
                break;
            default:
                // 字符串等类型：按行显示可打印文本
                var text = System.Text.Encoding.ASCII.GetString(data).TrimEnd('\0');
                dgvResult.Rows.Add(0, "", "", "", "", text.Length > 0 ? text : "(非原子类型，请查看原始字节)");
                break;
        }
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        try { _client?.Dispose(); } catch { }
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
            ["Port"] = txtPort.Text,
            ["Route"] = txtRoute.Text,
            ["Tag"] = txtTag.Text,
            ["Count"] = (int)numCount.Value,
            ["WriteTag"] = txtWTag.Text,
            ["WriteType"] = cboWType.Text,
            ["WriteValue"] = txtWValue.Text,
            ["AutoStart"] = chkAutoStart.Checked,
        };
    }

    public void LoadSettings(Dictionary<string, object> settings)
    {
        if (settings == null) return;
        
        txtIp.Text = SettingsService.GetString(settings, "Ip", "127.0.0.1");
        txtPort.Text = SettingsService.GetString(settings, "Port", "44818");
        txtRoute.Text = SettingsService.GetString(settings, "Route", "");
        txtTag.Text = SettingsService.GetString(settings, "Tag", "VisionResult");
        numCount.Value = SettingsService.GetInt(settings, "Count", 10);
        txtWTag.Text = SettingsService.GetString(settings, "WriteTag", "VisionResult");
        cboWType.Text = SettingsService.GetString(settings, "WriteType", "SINT");
        txtWValue.Text = SettingsService.GetString(settings, "WriteValue", "0");
        chkAutoStart.Checked = SettingsService.GetBool(settings, "AutoStart", false);
    }
}
