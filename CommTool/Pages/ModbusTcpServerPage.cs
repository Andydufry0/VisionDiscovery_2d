using System.Net;
using CommTool.Services;
using CommTool.Controls;
using FluentModbus;

namespace CommTool.Pages;

/// <summary>Modbus TCP 从站仿真页（基于 FluentModbus，Apache-2.0）</summary>
public partial class ModbusTcpServerPage : UserControl, ICommPage
{
    private ModbusTcpServer? _server;
    private readonly ToolTip _tip = new();
    private readonly PageLogger _log;
    private readonly System.Windows.Forms.Timer _refreshTimer;
    private bool _refreshing; // 刷新表格时抑制 CellValueChanged 回写
    private const int RowCount = 100;
    /// <summary>启动时锁定的站号：运行期间一律用它访问从站数据区，不受界面控件影响</summary>
    private byte _activeUnit;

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

    public ModbusTcpServerPage()
    {
        InitializeComponent();
        _log = PageLogger.For(rtbLog);

        //「本机 IP」下拉右边插 ↻：原来它挂在下面地址栏后面，看着不像是在刷 IP
        TableLayoutUtil.InsertButtonRightOf(tblConfig, cboBindIp, btnRefreshAddr, 0);
        TableLayoutUtil.StyleIconButton(btnRefreshAddr);

        // 初始化表格
        for (var i = 0; i < RowCount; i++)
        {
            dgvHolding.Rows.Add(i, 0, "0");
            dgvCoils.Rows.Add(i, false);
        }

        _refreshTimer = new System.Windows.Forms.Timer { Interval = 800 };
        _refreshTimer.Tick += (_, _) => RefreshFromServer();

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
    /// 「⟳」手动刷新本机 IP 与从站地址。从站绑 0.0.0.0 时新网卡的 IP 立刻可被主站访问，
    /// 刷新一下把新地址显示出来即可；绑具体 IP 且该 IP 消失时变红告警。
    /// </summary>
    private void btnRefreshAddr_Click(object? sender, EventArgs e)
    {
        var running = _server != null;
        var r = AddressUi.RefreshAddress(cboBindIp, txtAddr, (int)numPort.Value, running);
        CommPageKit.Refreshed(r, lblState, _log, running, "从站", "主站现在连不上");
    }

    /// <summary>刷新「主站连接地址」：从站绑定 0.0.0.0 时，主站必须知道本机实际 IP 才能连。</summary>
    private void RefreshAddrDisplay()
        => AddressUi.ShowAddress(txtAddr, AddressUi.SelectedIp(cboBindIp), (int)numPort.Value, _server != null);

    private void btnCopyAddr_Click(object sender, EventArgs e)
        => AddressUi.CopyTo(btnCopyAddr, txtAddr, _log, AddressUi.SelectedIp(cboBindIp), (int)numPort.Value, "从站");

    private void btnStart_Click(object sender, EventArgs e)
    {
        try
        {
            var bindErr = AddressUi.ValidateBind(cboBindIp);
            if (bindErr != null) { _log.Error(bindErr); return; }

            var bindIp = AddressUi.SelectedIp(cboBindIp);
            var unit = (byte)numUnit.Value;
            _server = new ModbusTcpServer();
            _server.EnableRaisingEvents = true;
            _server.Start(new IPEndPoint(bindIp, (int)numPort.Value));
            _server.AddUnit(unit);
            _activeUnit = unit;
            // 站号必须锁定：运行后改站号，定时刷新会去读一个不存在的从站单元，
            // 表格会静默停止更新（异常被 RefreshFromServer 吞掉），现场很难查
            CommPageKit.SetRunning(btnStart, btnStop, true, cboBindIp, numPort, numUnit);
            UiHelper.SetStatus(lblState, CommPageKit.RunningText, CommPageKit.OkColor);            RefreshAddrDisplay();
            var bindText = bindIp.Equals(IPAddress.Any) ? "0.0.0.0（所有网卡）" : bindIp.ToString();
            _log.Info($"Modbus TCP 从站已启动: {bindText}:{numPort.Value} 站号 {unit}");
            _log.Info($"主站请连接：{AddressUi.OneLine(txtAddr.Text)}");
            _log.Info("提示: 用「Modbus TCP 客户端」页或其他工具连接本站进行读写测试");
            _refreshTimer.Start();
            StatusChanged?.Invoke(StatusNavList.CommStatus.Running);
        }
        catch (Exception ex)
        {
            _log.Error($"启动失败: {ex.Message}");
            StartFailure.Explain(ex, _log, numPort.Value, () => AddressUi.FillCombo(cboBindIp, tblConfig, keepSelection: true),
                "（Modbus 标准端口 502 即属此类）");
            CleanupServer();
            UiHelper.SetStatus(lblState, CommPageKit.FailedText, CommPageKit.BadColor);
            RefreshAddrDisplay();
            StatusChanged?.Invoke(StatusNavList.CommStatus.Error);
        }
    }

    /// <summary>
    /// 启动失败时释放半成品 server：否则 _server 非 null，地址栏会显示成蓝色"运行中"，
    /// 定时刷新还会去访问一个没起来的从站。
    /// </summary>
    private void CleanupServer()
    {
        try { _server?.Stop(); } catch { }
        try { _server?.Dispose(); } catch { }
        _server = null;
    }

    private void btnStop_Click(object sender, EventArgs e)
    {
        _refreshTimer.Stop();
        CleanupServer();
        CommPageKit.SetRunning(btnStart, btnStop, false, cboBindIp, numPort, numUnit);
        UiHelper.SetStatus(lblState, CommPageKit.StoppedText, CommPageKit.IdleColor);
        RefreshAddrDisplay();
        _log.Info("从站已停止");
        StatusChanged?.Invoke(StatusNavList.CommStatus.Stopped);
    }

    /// <summary>从服务器数据区刷新表格（远程写入的变更会显示出来）。</summary>
    private void RefreshFromServer()
    {
        if (_server == null) return;
        try
        {
            var unit = _activeUnit;
            UiHelper.Ui(this, () =>
            {
                _refreshing = true;
                try
                {
                    var regs = _server.GetHoldingRegisters(unit);
                    for (var i = 0; i < RowCount; i++)
                    {
                        var v = regs.GetBigEndian<ushort>(i);
                        var cell = dgvHolding.Rows[i].Cells[1];
                        if (!cell.IsInEditMode && Convert.ToUInt16(cell.Value) != v)
                            cell.Value = v;
                        // Float 解析（每两个寄存器，大端字序）；仅在实际变化时更新，避免无谓重绘
                        if (i + 1 < RowCount)
                        {
                            var f = regs.GetBigEndian<float>(i);
                            var fs = f.ToString("0.###");
                            var fcell = dgvHolding.Rows[i].Cells[2];
                            if ((string?)fcell.Value != fs) fcell.Value = fs;
                        }
                    }
                    var coils = _server.GetCoils(unit);
                    for (var i = 0; i < RowCount; i++)
                    {
                        var cell = (DataGridViewCheckBoxCell)dgvCoils.Rows[i].Cells[1];
                        var on = coils.Get(i);
                        if (!cell.IsInEditMode && (bool)cell.Value != on)
                            cell.Value = on;
                    }
                    lblClients.Text = $"客户端: {_server.ConnectionCount}";
                }
                finally { _refreshing = false; }
            });
        }
        catch { /* 数据区可能正在被访问 */ }
    }

    private void dgvHolding_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (_refreshing || _server == null || e.RowIndex < 0 || e.ColumnIndex != 1) return;
        if (dgvHolding.Rows[e.RowIndex].Cells[1].Value is not ushort value)
        {
            if (!ushort.TryParse(dgvHolding.Rows[e.RowIndex].Cells[1].Value?.ToString(), out value)) return;
        }
        try
        {
            _server.GetHoldingRegisters(_activeUnit).SetBigEndian(e.RowIndex, value);
            _log.Info($"本地写入 保持寄存器[{e.RowIndex}] = {value}");
        }
        catch (Exception ex)
        {
            _log.Error($"写入数据区失败: {ex.Message}");
        }
    }

    private void dgvCoils_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (_refreshing || _server == null || e.RowIndex < 0 || e.ColumnIndex != 1) return;
        var value = dgvCoils.Rows[e.RowIndex].Cells[1].Value as bool? ?? false;
        try
        {
            _server.GetCoils(_activeUnit).Set(e.RowIndex, value);
            _log.Info($"本地写入 线圈[{e.RowIndex}] = {(value ? "ON" : "OFF")}");
        }
        catch (Exception ex)
        {
            _log.Error($"写入数据区失败: {ex.Message}");
        }
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        _refreshTimer.Stop();
        CleanupServer();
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
            ["UnitId"] = (int)numUnit.Value,
            ["AutoStart"] = chkAutoStart.Checked,
        };
    }

    public void LoadSettings(Dictionary<string, object> settings)
    {
        if (settings == null) return;
        
        cboBindIp.Text = SettingsService.GetString(settings, "BindIp", "0.0.0.0");
        numPort.Value = SettingsService.GetInt(settings, "Port", 502);
        numUnit.Value = SettingsService.GetInt(settings, "UnitId", 1);
        chkAutoStart.Checked = SettingsService.GetBool(settings, "AutoStart", false);
    }
}
