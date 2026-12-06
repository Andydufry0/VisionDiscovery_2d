using System.Drawing;
using System.Linq;
using CommTool.Pages;
using CommTool.Controls;
using CommTool.Services;

namespace CommTool;

public partial class MainForm : Form
{
    private readonly (string Title, Func<UserControl> Factory, Type PageType)[] _pages;
    private readonly List<UserControl> _created = new();
    private System.Windows.Forms.Timer? _clockTimer;

    private static MainForm? _shared;   //通讯设置窗口与开机自动启动共用同一个实例
    private bool _startupDone;
    private bool _forceClose;

    public MainForm()
    {
        InitializeComponent();
        _pages = new (string, Func<UserControl>, Type)[]
        {
            ("TCP 服务器",      () => new TcpServerPage(), typeof(TcpServerPage)),
            ("TCP 客户端",      () => new TcpClientPage(), typeof(TcpClientPage)),
            ("UDP 通讯",        () => new UdpPage(), typeof(UdpPage)),
            ("HTTP 服务器",     () => new HttpServerPage(), typeof(HttpServerPage)),
            ("HTTP 客户端",     () => new HttpClientPage(), typeof(HttpClientPage)),
            ("Modbus TCP 客户端", () => new ModbusTcpClientPage(), typeof(ModbusTcpClientPage)),
            ("Modbus TCP 从站",  () => new ModbusTcpServerPage(), typeof(ModbusTcpServerPage)),
            ("Modbus RTU 客户端", () => new ModbusRtuClientPage(), typeof(ModbusRtuClientPage)),
            ("Modbus RTU 从站",  () => new ModbusRtuServerPage(), typeof(ModbusRtuServerPage)),
            ("三菱 PLC (MC 协议)", () => new MelsecPage(), typeof(MelsecPage)),
            ("西门子 S7",        () => new SiemensPage(), typeof(SiemensPage)),
            ("欧姆龙 FINS",      () => new OmronPage(), typeof(OmronPage)),
            ("EtherNet/IP",     () => new EipPage(), typeof(EipPage)),
            ("MQTT 客户端",      () => new MqttPage(), typeof(MqttPage)),
        };

        InitNav();   //导航项在构造期就建好，自动启动时的状态回推有地方落
    }

    /// <summary>宿主开机调用：不打开通讯设置 UI 也把勾了「自动启动」的连接起起来。</summary>
    public static void EnsureAutoStarted()
    {
        GetShared().RunStartup();
    }

    /// <summary>取共享实例。通讯窗口和自动启动必须是同一个，否则会重复建页面抢端口。</summary>
    public static MainForm GetShared()
    {
        if (_shared == null || _shared.IsDisposed) _shared = new MainForm();
        return _shared;
    }

    /// <summary>宿主退出时调用：停掉自动启动的连接、保存设置、释放页面。</summary>
    public static void ShutdownShared()
    {
        var f = _shared;
        _shared = null;
        if (f == null || f.IsDisposed) return;
        f.ForceClose();
    }

    private void RunStartup()
    {
        if (_startupDone) return;
        _startupDone = true;
        AutoStartPages();
    }

    private void InitNav()
    {
        foreach (var (title, _, pageType) in _pages)
        {
            lstNav.AddItem(new StatusNavList.NavItem
            {
                Title = title,
                Status = StatusNavList.CommStatus.Stopped,
                Tag = pageType
            });
        }
        // ★ 必须显式显示一次，不能只靠 SelectedIndexChanged：
        //   AddItem 添加第一项时已经把内部 _selectedIndex 直接置为 0，
        //   这里再赋 0 时 setter 判断"值没变"直接返回，事件不会触发，右侧会一片空白。
        lstNav.SelectedIndex = 0;
        ShowPage(0);
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        _clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        _clockTimer.Tick += (_, _) => tsslClock.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        _clockTimer.Start();
        tsslClock.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        RefreshLocalIp();

        RunStartup();
    }

    /// <summary>
    /// 只实例化勾了「自动启动」的页面：没勾的页面连对象都不建，
    /// 免得开机把 14 套 Socket / Timer / 定时发送全拉起来。
    /// </summary>
    private void AutoStartPages()
    {
        var allSettings = CommTool.Services.SettingsService.LoadAll();
        for (int i = 0; i < _pages.Length; i++)
        {
            var pageType = _pages[i].PageType;
            if (!allSettings.TryGetValue(pageType.Name, out var settings)) continue;
            if (!CommTool.Services.SettingsService.GetBool(settings, "AutoStart", false)) continue;

            var page = _created.FirstOrDefault(p => p.GetType() == pageType);
            if (page == null)
            {
                page = _pages[i].Factory();
                page.Dock = DockStyle.Fill;
                SubscribePageStatus(page);
                _created.Add(page);
            }
            if (page is ICommPage commPage)
            {
                commPage.LoadSettings(settings);
                commPage.StartComm();
            }
        }
    }

    /// <summary>状态栏「⟳」：插拔网线后手动刷新本机 IP（不做定时自动扫描，省资源）。</summary>
    private void tsslRefreshIp_Click(object? sender, EventArgs e)
    {
        RefreshLocalIp();
        tsslStatus.Text = "已刷新本机 IP";
    }

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        RefreshLocalIp();
    }

    /// <summary>
    /// 状态栏常驻显示本机 IP：不管当前在哪一页，别人问"你机器 IP 多少"都能直接看到。
    /// 插拔网线后会变，所以每次窗口激活也刷一次。
    /// </summary>
    private void RefreshLocalIp()
    {
        // 强制重扫：窗口每次被激活都可能是刚插/拔过网线，不能吃 1 秒缓存
        var list = CommTool.Services.NetAddressHelper.ListIPv4(forceRefresh: true);
        var parts = list.Select(v => v.Address).ToList();

        //断网卡上配着的 IP 也显示出来，标上「未连接」：
        //现场改完 IP 网线还没插时，状态栏只剩 WLAN 的地址，会让人以为地址没设上
        foreach (var off in CommTool.Services.NetAddressHelper.ListOfflineIPv4())
            parts.Add($"{off.Address}（{off.Nic} 未连接）");

        tsslLocalIp.Text = parts.Count == 0
            ? "本机 IP: 无网络连接"
            : "本机 IP: " + string.Join("　", parts);
    }

    private void tsslLocalIp_Click(object? sender, EventArgs e)
    {
        var list = CommTool.Services.NetAddressHelper.ListIPv4(forceRefresh: true).Select(v => v.Address).ToList();
        if (list.Count == 0)
        {
            tsslStatus.Text = "本机没有可用的 IPv4 地址";
            return;
        }
        try
        {
            Clipboard.SetText(string.Join(Environment.NewLine, list));
            tsslStatus.Text = $"已复制本机 IP（{list.Count} 个）";
        }
        catch
        {
            tsslStatus.Text = "复制到剪贴板失败";
        }
    }

    /// <summary>
    /// 每次窗体显示时兜底检查：内容区一个页面都没有就补一个。
    /// <para>主程序是"隐藏而不是关闭"这个窗体（Form1 里 _commForm.Hide()），
    /// 再次点开时不会重新走 Load；加上这一层可以保证任何时候点开都有内容，
    /// 不会再出现空白面板。</para>
    /// </summary>
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (panelContent.Controls.Count == 0)
            ShowPage(lstNav.SelectedIndex >= 0 ? lstNav.SelectedIndex : 0);
    }

    // 显示指定索引对应的通讯页面
    private void ShowPage(int index)
    {
        if (index < 0 || index >= _pages.Length) return;
        var page = _created.FirstOrDefault(p => p.GetType() == _pages[index].PageType);
        if (page == null)
        {
            page = _pages[index].Factory();
            page.Dock = DockStyle.Fill;
            
            // 订阅页面状态变化事件
            SubscribePageStatus(page);
            
            _created.Add(page);
            
            // 页面首次创建时加载设置
            LoadPageSettings(page);
        }
        panelContent.SuspendLayout();
        foreach (var c in panelContent.Controls) ((Control)c).Visible = false;
        if (!panelContent.Controls.Contains(page))
            panelContent.Controls.Add(page);
        page.Visible = true;
        page.BringToFront();
        panelContent.ResumeLayout();
        tsslStatus.Text = $"当前功能: {_pages[index].Title}";
    }

    // 加载单个页面的设置
    private void LoadPageSettings(UserControl page)
    {
        if (page is not ICommPage commPage) return;
        
        var pageName = page.GetType().Name;
        var allSettings = CommTool.Services.SettingsService.LoadAll();
        
        if (allSettings.TryGetValue(pageName, out var settings))
        {
            commPage.LoadSettings(settings);
        }
    }

    // 保存所有页面的设置：先读回旧配置再合并，别把这次没打开过的页面参数抹掉
    private void SaveAllSettings()
    {
        var allSettings = CommTool.Services.SettingsService.LoadAll();
        foreach (var page in _created)
        {
            if (page is ICommPage commPage)
                allSettings[page.GetType().Name] = commPage.SaveSettings();
        }
        CommTool.Services.SettingsService.SaveAll(allSettings);
    }

    // UI 枚举 → 通讯类库的通用状态。转换只在 UI 层做，CommRegistry 不认识 StatusNavList。
    private static CommState ToCommState(StatusNavList.CommStatus s) => s switch
    {
        StatusNavList.CommStatus.Running   => CommState.Running,
        StatusNavList.CommStatus.Connected => CommState.Connected,
        StatusNavList.CommStatus.Error     => CommState.Error,
        _                                  => CommState.Stopped
    };

    // 统一订阅所有页面的状态变化事件：一处回推导航灯 + 一处上报通讯状态
    private void SubscribePageStatus(UserControl page)
    {
        var type = page.GetType();
        Action<StatusNavList.CommStatus> apply = status =>
        {
            lstNav.SetStatusByType(type, status);
            CommRegistry.SetStatus(type.Name, ToCommState(status));
        };

        if (page is TcpServerPage p1) p1.StatusChanged += apply;
        else if (page is TcpClientPage p2) p2.StatusChanged += apply;
        else if (page is UdpPage p3) p3.StatusChanged += apply;
        else if (page is HttpServerPage p4) p4.StatusChanged += apply;
        else if (page is ModbusTcpClientPage p5) p5.StatusChanged += apply;
        else if (page is ModbusTcpServerPage p6) p6.StatusChanged += apply;
        else if (page is ModbusRtuClientPage p7) p7.StatusChanged += apply;
        else if (page is ModbusRtuServerPage p8) p8.StatusChanged += apply;
        else if (page is MelsecPage p9) p9.StatusChanged += apply;
        else if (page is SiemensPage p10) p10.StatusChanged += apply;
        else if (page is OmronPage p11) p11.StatusChanged += apply;
        else if (page is EipPage p12) p12.StatusChanged += apply;
        else if (page is MqttPage p13) p13.StatusChanged += apply;
    }

    private void lstNav_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowPage(lstNav.SelectedIndex);
    }

    // 双击 = 切到该项；已在运行时双击则停止它。多个通讯可以同时运行，互不影响。
    private void lstNav_ItemDoubleClicked(object sender, int index)
    {
        if (index < 0 || index >= _pages.Length) return;
        
        var currentItem = lstNav.Items[index];
        var currentStatus = currentItem.Status;
        
        // 如果当前是已启动状态，则停止它
        if (currentStatus == StatusNavList.CommStatus.Running || 
            currentStatus == StatusNavList.CommStatus.Connected ||
            currentStatus == StatusNavList.CommStatus.Error)
        {
            // 调用页面的 StopComm 方法真正停止通讯
            var page = _created.FirstOrDefault(p => p.GetType() == _pages[index].PageType);
            if (page is ICommPage commPage)
            {
                commPage.StopComm();
            }
            lstNav.SetStatus(index, StatusNavList.CommStatus.Stopped);
            CommRegistry.SetStatus(_pages[index].PageType.Name, CommState.Stopped);
            tsslStatus.Text = $"已停止 {_pages[index].Title}";
        }
        else
        {
            // 只切到这一页，不动其他页：各通讯互相独立，可以同时跑多个
            if (lstNav.SelectedIndex != index) lstNav.SelectedIndex = index;

            // 刻意不在这里把本项置为"运行中"：导航栏拿不到该页的端口/网卡/串口/站号等参数，
            // 也没有启动校验。伪造的运行态会让现场误以为通讯已经在跑，实际一个端口都没监听。
            // 真正的启动一律由页面上的「启动」按钮完成，成功后页面会回推 Running/Connected。
            tsslStatus.Text = $"{_pages[index].Title}：请点击页面上的启动按钮开始通讯";
        }
    }

    // 关闭窗口时只是隐藏，不断开连接；配置立刻落盘，勾了自动启动下次开机就生效
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!_forceClose && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            SaveAllSettings();
            Hide();
            return;
        }
        SaveAllSettings();
        base.OnFormClosing(e);
    }

    // 真正关闭并释放资源（主程序退出时调用）
    public void ForceClose()
    {
        if (_forceClose) return;
        _forceClose = true;   //绕过上面的 UserClosing 拦截，否则 Close() 只会再 Hide 一次
        SaveAllSettings();
        _clockTimer?.Stop();
        _clockTimer?.Dispose();
        ReleasePages();
        Close();
    }

    private void ReleasePages()
    {
        foreach (var page in _created)
        {
            if (page.IsDisposed) continue;
            if (page is ICommPage commPage) commPage.StopComm();   //先断连接，再释放控件
            page.Dispose();
        }
        _created.Clear();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _clockTimer?.Stop();
        _clockTimer?.Dispose();
        ReleasePages();   //幂等，ForceClose 已经清过也不会重复释放
        base.OnFormClosed(e);
    }

    private void menuAbout_Click(object sender, EventArgs e)
    {
        MessageBox.Show(
            "通讯设置 CommTool v1.0\n\n" +
            "集成通讯方式:\n" +
            "· TCP / UDP 服务器与客户端\n" +
            "· HTTP 服务器与客户端\n" +
            "· Modbus TCP / RTU 客户端与从站仿真\n" +
            "· 三菱 MC / 西门子 S7 / 欧姆龙 FINS 协议\n" +
            "· EtherNet/IP (AB PLC Tag 读写)\n" +
            "· MQTT 客户端\n\n" +
            "操作说明:\n" +
            "· 单击左侧列表选中通讯方式\n" +
            "· 双击 = 切到该项（在运行的再双击一次即停止）\n" +
            "· 多个通讯可以同时运行，互不影响\n" +
            "· 启动/停止请点页面上的「启动」「停止」按钮（成功后才亮灯）\n" +
            "· 状态灯：灰=未启动 黄=运行中 绿=已连接 红=错误\n" +
            "· 服务端页面的地址可直接点「复制地址」发给对方\n" +
            "· 底部状态栏常驻本机 IP，点一下可复制\n\n" +
            "开源库: FluentModbus(Apache-2.0), HslCommunication 7.0.1(LGPL免费版),\n" +
            "Sharp7(MIT), MQTTnet(MIT); TCP/UDP/HTTP/EIP 为 .NET 官方类库实现。\n\n" +
            "目标框架: .NET 8.0 (x64)",
            "关于", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
