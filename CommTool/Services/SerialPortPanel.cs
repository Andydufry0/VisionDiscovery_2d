using System.IO.Ports;

namespace CommTool.Services;

/// <summary>
/// 可复用的串口参数选择面板：串口号 / 波特率 / 数据位 / 校验位 / 停止位。
/// </summary>
public partial class SerialPortPanel : UserControl
{
    public SerialPortPanel()
    {
        InitializeComponent();
        // Modbus RTU 规范固定 8 位数据位（11 位帧），FluentModbus 也不支持其他取值，
        // 禁用该下拉框，避免用户以为可以选择 7/9 位
        cboDataBits.Enabled = false;
        RefreshPorts();
    }

    /// <summary>刷新可用串口列表。</summary>
    public void RefreshPorts()
    {
        var current = cboPort.SelectedItem?.ToString();
        cboPort.Items.Clear();
        var ports = SerialPort.GetPortNames();
        cboPort.Items.AddRange(ports);
        if (current != null && ports.Contains(current))
            cboPort.SelectedItem = current;
        else if (ports.Length > 0)
            cboPort.SelectedIndex = 0;
        else
            cboPort.Text = string.Empty;
    }

    /// <summary>选中的串口名，如 "COM3"。</summary>
    public string PortName => cboPort.SelectedItem?.ToString() ?? cboPort.Text.Trim();

    public int BaudRate => int.TryParse(cboBaudRate.Text, out var v) ? v : 9600;

    public int DataBits => int.TryParse(cboDataBits.Text, out var v) ? v : 8;

    public Parity Parity => cboParity.Text switch
    {
        "Odd" => Parity.Odd,
        "Even" => Parity.Even,
        "Mark" => Parity.Mark,
        "Space" => Parity.Space,
        _ => Parity.None
    };

    public StopBits StopBits => cboStopBits.Text switch
    {
        "1.5" => StopBits.OnePointFive,
        "2" => StopBits.Two,
        _ => StopBits.One
    };

    /// <summary>参数摘要，用于日志。</summary>
    public string Summary => $"{PortName} {BaudRate},{DataBits},{Parity},{StopBits}";

    private void btnRefresh_Click(object sender, EventArgs e) => RefreshPorts();

    /// <summary>保存串口参数到字典（供页面调用）。</summary>
    public Dictionary<string, object> SaveSettings()
    {
        return new Dictionary<string, object>
        {
            ["Port"] = PortName,
            ["BaudRate"] = BaudRate,
            ["Parity"] = cboParity.Text,
            ["StopBits"] = cboStopBits.Text
        };
    }

    /// <summary>从字典加载串口参数并应用到控件。</summary>
    public void LoadSettings(Dictionary<string, object> settings)
    {
        if (settings == null) return;
        
        var port = SettingsService.GetString(settings, "Port", "");
        if (!string.IsNullOrEmpty(port) && cboPort.Items.Contains(port))
            cboPort.SelectedItem = port;
        
        var baud = SettingsService.GetInt(settings, "BaudRate", 9600);
        if (cboBaudRate.Items.Contains(baud.ToString()))
            cboBaudRate.SelectedItem = baud.ToString();
        
        var parity = SettingsService.GetString(settings, "Parity", "None");
        if (cboParity.Items.Contains(parity))
            cboParity.SelectedItem = parity;
        
        var stop = SettingsService.GetString(settings, "StopBits", "1");
        if (cboStopBits.Items.Contains(stop))
            cboStopBits.SelectedItem = stop;
    }
}
