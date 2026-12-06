using CommTool.Services;
using CommTool.Controls;
using FluentModbus;

namespace CommTool.Pages;

/// <summary>Modbus RTU 客户端测试页（基于 FluentModbus 串口客户端）</summary>
public partial class ModbusRtuClientPage : UserControl, ICommPage
{
    private ModbusRtuClient? _client;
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

    public ModbusRtuClientPage()
    {
        InitializeComponent();
        _log = PageLogger.For(rtbLog);
    }

    private async void btnConnect_Click(object sender, EventArgs e)
    {
        StatusChanged?.Invoke(StatusNavList.CommStatus.Running);   //连接中：黄灯
        if (string.IsNullOrEmpty(serialPanel.PortName))
        {
            _log.Error("请先选择串口");
            return;
        }
        try
        {
            // FluentModbus 5.x：无参构造 + 属性配置 + Connect(端口名)；数据位固定 8
            // Modbus RTU 按规范为大端，显式指定 BigEndian 以兼容标准设备
            _client = new ModbusRtuClient
            {
                BaudRate = serialPanel.BaudRate,
                Parity = serialPanel.Parity,
                StopBits = serialPanel.StopBits,
                ReadTimeout = 1000,
                WriteTimeout = 1000
            };
            await Task.Run(() => _client.Connect(serialPanel.PortName, ModbusEndianness.BigEndian));
            btnConnect.Enabled = false;
            btnDisconnect.Enabled = true;
            UiHelper.SetStatus(lblState, "● 已打开", CommPageKit.OkColor);
            _log.Info($"串口已打开: {serialPanel.Summary}（数据位固定 8）");
            StatusChanged?.Invoke(StatusNavList.CommStatus.Connected);
            
            // 注册通讯发送器
            CommRegistry.Register("ModbusRtu客户端",
                data =>
                {
                    try
                    {
                        var bytes = System.Text.Encoding.UTF8.GetBytes(data);
                        _client.WriteMultipleRegisters(1, 100, bytes);
                        return true;
                    }
                    catch { return false; }
                },
                data =>
                {
                    try
                    {
                        _client.WriteMultipleRegisters(1, 100, data);
                        return true;
                    }
                    catch { return false; }
                });
        }
        catch (Exception ex)
        {
            _client = null;
            _log.Error($"打开串口失败: {ex.Message}");
            StatusChanged?.Invoke(StatusNavList.CommStatus.Error);
        }
    }

    private void btnDisconnect_Click(object sender, EventArgs e)
    {
        try { _client?.Close(); } catch { }
        try { _client?.Dispose(); } catch { }
        _client = null;
        btnConnect.Enabled = true;
        btnDisconnect.Enabled = false;
        UiHelper.SetStatus(lblState, "● 未打开", Color.Gray);
        _log.Info("串口已关闭");
        StatusChanged?.Invoke(StatusNavList.CommStatus.Stopped);
        
        // 注销通讯发送器
        CommRegistry.Unregister("ModbusRtu客户端");
    }

    private void btnExecute_Click(object sender, EventArgs e)
    {
        if (_client == null) { _log.Warn("请先打开串口"); return; }
        // 防御性截取：下拉框被清空时 Text[..2] 会直接抛异常崩掉 UI
        var fc = cboFc.Text.Length >= 2 ? cboFc.Text[..2] : string.Empty;
        var unit = (byte)numStation.Value;
        var addr = (ushort)numAddr.Value;
        var count = (ushort)numCount.Value;
        dgvResult.Rows.Clear();

        try
        {
            switch (fc)
            {
                case "01": // 读线圈（FluentModbus 返回位打包的 Span<byte>：8 个线圈/字节）
                {
                    var data = _client.ReadCoils(unit, addr, count);
                    var bits = new int[count];
                    for (var i = 0; i < count; i++)
                    {
                        var on = ((data[i / 8] >> (i % 8)) & 1) > 0;
                        bits[i] = on ? 1 : 0;
                        dgvResult.Rows.Add(addr + i, on ? "ON" : "OFF", on ? "01" : "00");
                    }
                    _log.Recv($"FC01 读线圈 {count} 个: {string.Join(",", bits)}");
                    break;
                }
                case "02": // 读离散输入
                {
                    var data = _client.ReadDiscreteInputs(unit, addr, count);
                    var bits = new int[count];
                    for (var i = 0; i < count; i++)
                    {
                        var on = ((data[i / 8] >> (i % 8)) & 1) > 0;
                        bits[i] = on ? 1 : 0;
                        dgvResult.Rows.Add(addr + i, on ? "ON" : "OFF", on ? "01" : "00");
                    }
                    _log.Recv($"FC02 读离散输入 {count} 个: {string.Join(",", bits)}");
                    break;
                }
                case "03": // 读保持寄存器（泛型重载按大端返回 ushort 值）
                {
                    var data = _client.ReadHoldingRegisters<ushort>(unit, addr, count);
                    for (var i = 0; i < data.Length; i++)
                        dgvResult.Rows.Add(addr + i, data[i], data[i].ToString("X4"));
                    _log.Recv($"FC03 读保持寄存器 {count} 个: {string.Join(",", data.ToArray())}");
                    break;
                }
                case "04": // 读输入寄存器
                {
                    var data = _client.ReadInputRegisters<ushort>(unit, addr, count);
                    for (var i = 0; i < data.Length; i++)
                        dgvResult.Rows.Add(addr + i, data[i], data[i].ToString("X4"));
                    _log.Recv($"FC04 读输入寄存器 {count} 个: {string.Join(",", data.ToArray())}");
                    break;
                }
                case "05": // 写单个线圈
                {
                    var on = IsOn(txtValue.Text.Trim());
                    _client.WriteSingleCoil(unit, addr, on);
                    _log.Send($"FC05 写线圈 [{addr}] = {(on ? "ON" : "OFF")} 成功");
                    break;
                }
                case "06": // 写单个寄存器
                {
                    if (!ushort.TryParse(txtValue.Text.Trim(), out var v))
                    {
                        _log.Error("写入值必须是 0-65535 的整数");
                        return;
                    }
                    _client.WriteSingleRegister(unit, addr, v);
                    _log.Send($"FC06 写寄存器 [{addr}] = {v} 成功");
                    break;
                }
                case "15": // 写多个线圈
                {
                    var values = txtValue.Text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(IsOn).ToArray();
                    if (values.Length == 0) { _log.Error("请输入多个值，用逗号分隔，如 1,0,1"); return; }
                    _client.WriteMultipleCoils(unit, addr, values);
                    _log.Send($"FC15 写多个线圈 [{addr}] 共 {values.Length} 个 成功");
                    break;
                }
                case "16": // 写多个寄存器
                {
                    var values = new List<ushort>();
                    foreach (var s in txtValue.Text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    {
                        if (ushort.TryParse(s, out var v)) values.Add(v);
                        else { _log.Error($"'{s}' 不是 0-65535 的整数，已忽略"); }
                    }
                    if (values.Count == 0) { _log.Error("请输入多个值，用逗号分隔，如 100,200,300"); return; }
                    _client.WriteMultipleRegisters(unit, addr, values.ToArray());
                    _log.Send($"FC16 写多个寄存器 [{addr}] 共 {values.Count} 个 成功");
                    break;
                }
                default:
                    _log.Warn($"不支持的功能码: {cboFc.Text}（支持 01/02/03/04/05/06/15/16）");
                    break;
            }
        }
        catch (Exception ex)
        {
            _log.Error($"执行失败: {ex.Message}");
        }
    }

    /// <summary>线圈写入值的布尔解析：1/true/on（不区分大小写）为 ON，其余为 OFF。</summary>
    private static bool IsOn(string s) => s.Equals("1", StringComparison.OrdinalIgnoreCase)
        || s.Equals("true", StringComparison.OrdinalIgnoreCase)
        || s.Equals("on", StringComparison.OrdinalIgnoreCase);

    protected override void OnHandleDestroyed(EventArgs e)
    {
        try { _client?.Close(); } catch { }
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
            ["Station"] = (int)numStation.Value,
            ["FunctionCode"] = cboFc.Text,
            ["Addr"] = (int)numAddr.Value,
            ["Count"] = (int)numCount.Value,
            ["WriteValue"] = txtValue.Text,
            ["AutoStart"] = chkAutoStart.Checked,
        };
    }

    public void LoadSettings(Dictionary<string, object> settings)
    {
        if (settings == null) return;
        
        numStation.Value = SettingsService.GetInt(settings, "Station", 1);
        cboFc.Text = SettingsService.GetString(settings, "FunctionCode", "03");
        numAddr.Value = SettingsService.GetInt(settings, "Addr", 0);
        numCount.Value = SettingsService.GetInt(settings, "Count", 10);
        txtValue.Text = SettingsService.GetString(settings, "WriteValue", "");
        chkAutoStart.Checked = SettingsService.GetBool(settings, "AutoStart", false);
    }
}
