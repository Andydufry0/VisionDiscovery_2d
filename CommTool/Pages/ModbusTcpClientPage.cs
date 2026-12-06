using CommTool.Services;
using CommTool.Controls;
using HslCommunication;
using HslCommunication.ModBus;
using System.Collections.Concurrent;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace CommTool.Pages;

/// <summary>Modbus TCP 客户端测试页（基于 HslCommunication 7.0.1 免费版）</summary>
public partial class ModbusTcpClientPage : UserControl, ICommPage
{
    private ModbusTcpNet? _modbus;
    private readonly PageLogger _log;
    private readonly ToolTip _tip = new();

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

    public ModbusTcpClientPage()
    {
        InitializeComponent();
        _log = PageLogger.For(rtbLog);

        //图标按钮没有文字，全靠提示说清楚是干什么的
        _tip.SetToolTip(btnScan, "扫描这个网段，把能连上的设备 IP 直接填进左边（约 2-3 秒）");

        //行尾显示本机 IP + ↻：扫码扫哪个网段由本机地址决定，插拔网线后要能立刻看到
        LocalIpBadge.Attach(tblConfig, _log);
    }

    /// <summary>
    /// IP 框后面那个 ↻：扫这个网段，把能连上的设备 IP 直接填进 IP 框 —— 找到就用，不用再挑。
    /// 本机 IP 不在这里显示：主窗口底部状态栏已经有「本机 IP + ↻」，页面上再来一份是重复。
    /// </summary>
    private async void btnScan_Click(object sender, EventArgs e)
    {
        if (btnScan.Enabled == false) return;

        int port = (int)numPort.Value;
        btnScan.Enabled = false;
        try
        {
            var targets = LanScan.Targets(txtIp.Text.Trim());
            _log.Info($"开始扫描 {targets.Scope}（先 ping 找在线主机，再试端口 {port}），大约 1-2 秒…");

            var found = await Task.Run(() => LanScan.RunAsync(targets.Hosts, port));

            if (found.Open.Count > 0)
            {
                //多台时按末段排序取第一个；日志里把全部列出来，方便你手改
                txtIp.Text = found.Open[0];
                _log.Info($"扫描完成：{port} 端口开放 {found.Open.Count} 台 —— {LanScan.Brief(found.Open)}"
                          + $"；已填入 {found.Open[0]}");
                if (found.AliveOnly.Count > 0)
                    _log.Warn($"另有在线但 {port} 未开放：{LanScan.Brief(found.AliveOnly)}");
            }
            else if (found.AliveOnly.Count > 0)
            {
                _log.Warn($"同网段在线 {found.AliveOnly.Count} 台，但 {port} 端口都不通：{LanScan.Brief(found.AliveOnly)}。"
                          + "PLC 可能没使能 Modbus TCP，或端口不是这个");
            }
            else
            {
                _log.Warn("扫描完成：同网段没有任何主机响应 ping。查网线、PLC 网口灯、"
                          + "以及 PC 的 IP 是否和 PLC 同一网段");
            }
        }
        catch (Exception ex)
        {
            _log.Error("扫描失败: " + ex.Message);
        }
        finally
        {
            btnScan.Enabled = true;
        }
    }

    private async void btnConnect_Click(object sender, EventArgs e)
    {
        var ip = txtIp.Text.Trim();
        var port = (int)numPort.Value;

        //先挡空 IP：HSL 对空地址的报错是"连接失败"，看不出到底缺什么
        if (ip.Length == 0)
        {
            _log.Error("先填 PLC 的 IP（在 PLC 的以太网参数里看）");
            UiHelper.SetStatus(lblState, CommPageKit.IdleText, Color.Gray);
            StatusChanged?.Invoke(StatusNavList.CommStatus.Stopped);
            return;
        }

        StatusChanged?.Invoke(StatusNavList.CommStatus.Running);   //连接中：黄灯
        try
        {
            _modbus = new ModbusTcpNet(ip, port, (byte)numStation.Value);
            // 连接操作在后台线程执行，避免阻塞 UI
            var result = await Task.Run(() => _modbus.ConnectServer());
            if (result.IsSuccess)
            {
                CommPageKit.Connected(btnConnect, btnDisconnect, lblState, $"{ip}:{port}",
                                      _log, StatusChanged, $"站号 {numStation.Value}");

                // 注册通讯发送器
                CommRegistry.Register("ModbusTcp客户端",
                    data => _modbus.Write("D100", System.Text.Encoding.UTF8.GetBytes(data)).IsSuccess,
                    data => _modbus.Write("D100", data).IsSuccess);
            }
            else
            {
                _modbus = null;
                CommPageKit.ConnectFailed(ip, port, result.Message, btnConnect, lblState, _log, StatusChanged);
            }
        }
        catch (Exception ex)
        {
            _modbus = null;
            CommPageKit.ConnectFailed(ip, port, "连接异常: " + ex.Message, btnConnect, lblState, _log, StatusChanged);
        }
    }

    private void btnDisconnect_Click(object sender, EventArgs e)
    {
        try
        {
            _modbus?.ConnectClose();
            _modbus = null;
            CommPageKit.Disconnected(btnConnect, btnDisconnect, lblState, _log, StatusChanged);

            // 注销通讯发送器
            CommRegistry.Unregister("ModbusTcp客户端");
        }
        catch (Exception ex)
        {
            _log.Error($"断开异常: {ex.Message}");
        }
    }

    // ── 读取 ──────────────────────────────────────────────────────────────
    // 点「读取」才读一次，日志里直接写出读到的内容（不含原始报文，HSL 免费版的 LogNet 不记帧）。

    private sealed record Cell(string Addr, string Dec, string Hex);

    /// <summary>读一次当前选择的地址/数量/类型；失败时 error 非空。</summary>
    private List<Cell>? ReadOnce(out string? error)
    {
        error = null;
        if (_modbus == null) { error = "请先连接"; return null; }

        var addr = (ushort)numAddr.Value;
        var count = (ushort)numCount.Value;
        var cells = new List<Cell>();

        try
        {
            switch (cboType.Text)
            {
                case "Int16":
                {
                    var r = _modbus.ReadInt16(addr.ToString(), count);
                    if (!r.IsSuccess) { error = r.Message; return null; }
                    for (int i = 0; i < r.Content.Length; i++)
                        cells.Add(new Cell((addr + i).ToString(), r.Content[i].ToString(), r.Content[i].ToString("X4")));
                    break;
                }
                case "UInt16":
                {
                    var r = _modbus.ReadUInt16(addr.ToString(), count);
                    if (!r.IsSuccess) { error = r.Message; return null; }
                    for (int i = 0; i < r.Content.Length; i++)
                        cells.Add(new Cell((addr + i).ToString(), r.Content[i].ToString(), r.Content[i].ToString("X4")));
                    break;
                }
                case "Int32":
                {
                    var r = _modbus.ReadInt32(addr.ToString(), count);
                    if (!r.IsSuccess) { error = r.Message; return null; }
                    for (int i = 0; i < r.Content.Length; i++)
                        cells.Add(new Cell((addr + i * 2).ToString(), r.Content[i].ToString(), r.Content[i].ToString("X8")));
                    break;
                }
                case "UInt32":
                {
                    var r = _modbus.ReadUInt32(addr.ToString(), count);
                    if (!r.IsSuccess) { error = r.Message; return null; }
                    for (int i = 0; i < r.Content.Length; i++)
                        cells.Add(new Cell((addr + i * 2).ToString(), r.Content[i].ToString(), r.Content[i].ToString("X8")));
                    break;
                }
                case "Float":
                {
                    var r = _modbus.ReadFloat(addr.ToString(), count);
                    if (!r.IsSuccess) { error = r.Message; return null; }
                    for (int i = 0; i < r.Content.Length; i++)
                        cells.Add(new Cell((addr + i * 2).ToString(),
                                           r.Content[i].ToString("0.###"),
                                           BitConverter.ToString(BitConverter.GetBytes(r.Content[i])).Replace("-", " ")));
                    break;
                }
                default:
                    error = $"不支持的读取类型: {cboType.Text}";
                    return null;
            }
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return null;
        }

        return cells;
    }

    /// <summary>把读到的值填进表格：行数变了就重建，没变就原地更新（不闪）。</summary>
    private void ApplyRows(List<Cell> cells)
    {
        if (dgvResult.Rows.Count != cells.Count)
        {
            dgvResult.Rows.Clear();
            foreach (var c in cells) dgvResult.Rows.Add(c.Addr, c.Dec, c.Hex);
            return;
        }

        for (int i = 0; i < cells.Count; i++)
        {
            dgvResult.Rows[i].Cells[0].Value = cells[i].Addr;
            dgvResult.Rows[i].Cells[1].Value = cells[i].Dec;
            dgvResult.Rows[i].Cells[2].Value = cells[i].Hex;
        }
    }

    private void btnRead_Click(object sender, EventArgs e)
    {
        var cells = ReadOnce(out var err);
        if (err != null) { _log.Error("读取失败: " + err); return; }

        ApplyRows(cells!);
        _log.Recv($"读取成功，共 {cells!.Count} 个（{numAddr.Value} 起，{cboType.Text}）：{Summarize(cells)}");
    }

    /// <summary>把读回的内容排成等宽块：每行 12 个，续行缩进对齐，全部显示不截断。</summary>
    private static string Summarize(List<Cell> cells)
    {
        const int perLine = 12;
        var lines = new List<string>();
        for (int i = 0; i < cells.Count; i += perLine)
            lines.Add(string.Join("  ", cells.Skip(i).Take(perLine).Select(c => $"{c.Addr}={c.Dec}")));

        return lines.Count == 1 ? lines[0] : "\n      " + string.Join("\n      ", lines);
    }

    private void btnWrite_Click(object sender, EventArgs e)
    {
        if (_modbus == null) { _log.Warn("请先连接"); return; }
        var addr = (ushort)numAddr.Value;
        var text = txtWriteValue.Text.Trim();
        try
        {
            OperateResult result;
            switch (cboType.Text)
            {
                case "Int16":
                    result = short.TryParse(text, out var s) ? _modbus.Write(addr.ToString(), s) : Fail("Int16");
                    break;
                case "UInt16":
                    result = ushort.TryParse(text, out var us) ? _modbus.Write(addr.ToString(), us) : Fail("UInt16");
                    break;
                case "Int32":
                    result = int.TryParse(text, out var i) ? _modbus.Write(addr.ToString(), i) : Fail("Int32");
                    break;
                case "UInt32":
                    result = uint.TryParse(text, out var u) ? _modbus.Write(addr.ToString(), u) : Fail("UInt32");
                    break;
                case "Float":
                    result = float.TryParse(text, out var f) ? _modbus.Write(addr.ToString(), f) : Fail("Float");
                    break;
                default:
                    // 下拉框固定为 5 种类型，此处仅为防御（例如被外部改动后误触）
                    _log.Error($"不支持的写入类型: {cboType.Text}");
                    return;
            }
            if (result.IsSuccess) _log.Send($"写入 {addr} = {text} ({cboType.Text}) 成功");
            else _log.Error($"写入失败: {result.Message}");
        }
        catch (Exception ex)
        {
            _log.Error($"写入异常: {ex.Message}");
        }
    }

    private static OperateResult Fail(string type)
        => new OperateResult($"写入值不是有效的 {type}");

    protected override void OnHandleDestroyed(EventArgs e)
    {
        try { _modbus?.ConnectClose(); } catch { }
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
            ["Station"] = (int)numStation.Value,
            ["Type"] = cboType.Text,
            ["Addr"] = (int)numAddr.Value,
            ["Count"] = (int)numCount.Value,
            ["WriteValue"] = txtWriteValue.Text,
            ["AutoStart"] = chkAutoStart.Checked,
        };
    }

    public void LoadSettings(Dictionary<string, object> settings)
    {
        if (settings == null) return;
        
        txtIp.Text = SettingsService.GetString(settings, "Ip", "127.0.0.1");
        numPort.Value = SettingsService.GetInt(settings, "Port", 502);
        numStation.Value = SettingsService.GetInt(settings, "Station", 1);
        cboType.Text = SettingsService.GetString(settings, "Type", "UInt16");
        numAddr.Value = SettingsService.GetInt(settings, "Addr", 0);
        numCount.Value = SettingsService.GetInt(settings, "Count", 10);
        txtWriteValue.Text = SettingsService.GetString(settings, "WriteValue", "");
        chkAutoStart.Checked = SettingsService.GetBool(settings, "AutoStart", false);
    }
}
