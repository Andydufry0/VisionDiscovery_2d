namespace CommTool;

/// <summary>
/// 独立应用窗口：包装 MainForm，提供窗口边框、标题栏、关闭逻辑。
/// 其他项目调用时不需要这个，直接 new MainForm() 嵌入即可。
/// </summary>
public partial class AppForm : Form
{
    private readonly MainForm _mainForm;

    public AppForm()
    {
        InitializeComponent();
        _mainForm = new MainForm
        {
            Dock = DockStyle.Fill
        };
        Controls.Add(_mainForm);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            return;
        }
        base.OnFormClosing(e);
    }

    /// <summary>强制关闭（宿主退出时调用）。</summary>
    public void ForceClose()
    {
        Close();
    }
}
