using CommTool.Services;
using CommTool.Controls;
using FluentModbus;

namespace CommTool.Pages;

/// <summary>Modbus RTU 从站仿真页（基于 FluentModbus 串口服务器）</summary>
public partial class ModbusRtuServerPage : UserControl, ICommPage
{
    private ModbusRtuServer? _server;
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

    public ModbusRtuServerPage()
    {
        InitializeComponent();
        _log = PageLogger.For(rtbLog);

        for (var i = 0; i < RowCount; i++)
        {
            dgvHolding.Rows.Add(i, 0);
            dgvCoils.Rows.Add(i, false);
        }

        _refreshTimer = new System.Windows.Forms.Timer { Interval = 800 };
        _refreshTimer.Tick += (_, _) => RefreshFromServer();
    }

    private void btnStart_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(serialPanel.PortName))
        {
            _log.Error("请先选择串口");
            return;
        }
        try
        {
            var unit = (byte)numUnit.Value;
            _server = new ModbusRtuServer(unit);
            _server.BaudRate = serialPanel.BaudRate;
            _server.Parity = serialPanel.Parity;
            _server.StopBits = serialPanel.StopBits;
            _server.Start(serialPanel.PortName);
            _activeUnit = unit;
            // 运行期间锁定站号：改站号后刷新逻辑会去读不存在的单元，表格会静默停更
            CommPageKit.SetRunning(btnStart, btnStop, true, numUnit);
            UiHelper.SetStatus(lblState, CommPageKit.RunningText, CommPageKit.OkColor);
            _log.Info($"Modbus RTU 从站已启动: {serialPanel.Summary}（数据位固定 8，站号 {unit}）");
            _log.Info("提示: 用「Modbus RTU 客户端」页或串口工具连接本站进行读写测试");
            _refreshTimer.Start();
            StatusChanged?.Invoke(StatusNavList.CommStatus.Running);
        }
        catch (Exception ex)
        {
            _server = null;
            _log.Error($"启动失败: {ex.Message}");
            UiHelper.SetStatus(lblState, CommPageKit.FailedText, CommPageKit.BadColor);
            if (ex.Message.Contains("拒绝访问", StringComparison.Ordinal) ||
                ex.Message.Contains("Access to the port", StringComparison.OrdinalIgnoreCase))
                _log.Info("串口被占用：关闭其他串口工具，或在设备管理器中确认该端口未被其他程序打开");
            StatusChanged?.Invoke(StatusNavList.CommStatus.Error);
        }
    }

    private void btnStop_Click(object sender, EventArgs e)
    {
        _refreshTimer.Stop();
        try { _server?.Stop(); } catch { }
        try { _server?.Dispose(); } catch { }
        _server = null;
        CommPageKit.SetRunning(btnStart, btnStop, false, numUnit);
        UiHelper.SetStatus(lblState, CommPageKit.StoppedText, CommPageKit.IdleColor);
        _log.Info("从站已停止");
        StatusChanged?.Invoke(StatusNavList.CommStatus.Stopped);
    }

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
                    }
                    var coils = _server.GetCoils(unit);
                    for (var i = 0; i < RowCount; i++)
                    {
                        var cell = (DataGridViewCheckBoxCell)dgvCoils.Rows[i].Cells[1];
                        var on = coils.Get(i);
                        if (!cell.IsInEditMode && (bool)cell.Value != on)
                            cell.Value = on;
                    }
                }
                finally { _refreshing = false; }
            });
        }
        catch { }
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
        try { _server?.Stop(); } catch { }
        try { _server?.Dispose(); } catch { }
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
            ["UnitId"] = (int)numUnit.Value,
            ["AutoStart"] = chkAutoStart.Checked,
        };
    }

    public void LoadSettings(Dictionary<string, object> settings)
    {
        if (settings == null) return;
        
        numUnit.Value = SettingsService.GetInt(settings, "UnitId", 1);
        chkAutoStart.Checked = SettingsService.GetBool(settings, "AutoStart", false);
    }
}
