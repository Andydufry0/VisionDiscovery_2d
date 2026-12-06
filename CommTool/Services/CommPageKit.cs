using System.Drawing;
using System.Windows.Forms;
using CommTool.Controls;

namespace CommTool.Services;

/// <summary>
/// 各通讯页「连接 / 断开 / 失败」三套动作的公共出口。
/// 原来 6 个客户端页各抄一份，按钮复位、状态灯颜色、导航灯、日志四件事必须同时改，
/// 抄漏一处就会出现「灯绿着但按钮没锁」这类怪状态。集中到这里，只改一处。
/// </summary>
public static class CommPageKit
{
    /// <summary>连上 / 运行正常的绿</summary>
    public static readonly Color OkColor = Color.FromArgb(0, 150, 60);

    /// <summary>失败的红</summary>
    public static readonly Color BadColor = Color.FromArgb(190, 0, 0);

    /// <summary>连接中 / 等待重连的黄</summary>
    public static readonly Color WaitColor = Color.FromArgb(178, 106, 0);

    /// <summary>未运行 / 未连接的灰</summary>
    public static readonly Color IdleColor = Color.Gray;

    /// <summary>未连接的文字（各页一致，便于状态栏扫读）</summary>
    public const string IdleText = "● 未连接";

    // 服务器页的状态文字：原来「已停止」和「未启动」两种说法混着用，统一到这几句
    public const string RunningText = "● 运行中";
    public const string StoppedText = "● 已停止";
    public const string FailedText = "● 启动失败";
    public const string BindLostText = "● IP 已失效";

    /// <summary>
    /// 启停按钮与绑定控件的联动（服务器页通用）。
    /// 运行中必须锁死绑定项：改了也不会重新监听，只会让界面显示的地址和实际监听不一致。
    /// 原来 4 个服务器页各写 4~6 行，漏一行就出现「按钮亮着但端口还能改」。
    /// </summary>
    public static void SetRunning(Button btnStart, Button btnStop, bool running, params Control[] bindControls)
    {
        btnStart.Enabled = !running;
        btnStop.Enabled = running;
        foreach (var c in bindControls) c.Enabled = !running;
    }

    /// <summary>
    /// 「⟳ 刷新地址」的结果处理：IP 掉了 → 红灯 + 明确告警；否则按运行状态复位状态灯并写日志。
    /// 4 个服务器页原来各抄一份，只有称呼（连接/从站/访问/接收）和「对方看到什么」不同。
    /// </summary>
    /// <param name="what">日志里的称呼，如「连接」「从站」「访问」「接收」</param>
    /// <param name="goneTail">IP 掉了以后对方的感受，如「对方现在连不上」</param>
    public static void Refreshed(AddressUi.NetRefreshResult r, Label state, PageLogger log,
                                 bool running, string what, string goneTail)
    {
        if (r.BindLost)
        {
            UiHelper.SetStatus(state, BindLostText, BadColor);
            log.Warn($"正在监听的 IP 已从本机移除（网线被拔或换了网段），{goneTail}。"
                     + "请点「停止」，重新选择 IP 后再启动");
            return;
        }

        if (running) UiHelper.SetStatus(state, RunningText, OkColor);
        if (r.Offline != null) log.Warn(r.Offline);
        log.Info($"已刷新{what}地址：{AddressUi.OneLine(r.Text)}");
    }

    /// <summary>
    /// 连接成功：连接按钮锁死、断开按钮放开、绿灯、写日志、亮导航灯。
    /// </summary>
    /// <param name="endpoint">如 192.168.1.88:502</param>
    /// <param name="detail">附加信息（站号、CPU 型号之类），没有就传 null</param>
    public static void Connected(Button btnConnect, Button btnDisconnect, Label state,
                                 string endpoint, PageLogger log,
                                 Action<StatusNavList.CommStatus>? notify, string? detail = null)
    {
        btnConnect.Enabled = false;
        btnDisconnect.Enabled = true;
        UiHelper.SetStatus(state, $"● 已连接 {endpoint}", OkColor);
        log.Info(detail == null ? $"已连接 {endpoint}" : $"已连接 {endpoint}（{detail}）");
        notify?.Invoke(StatusNavList.CommStatus.Connected);
    }

    /// <summary>断开：按钮复位、灰灯、写日志、导航灯变灰。这段各页原来一字不差。</summary>
    public static void Disconnected(Button btnConnect, Button btnDisconnect, Label state,
                                    PageLogger log, Action<StatusNavList.CommStatus>? notify)
    {
        btnConnect.Enabled = true;
        btnDisconnect.Enabled = false;
        UiHelper.SetStatus(state, IdleText, Color.Gray);
        log.Info("已断开连接");
        notify?.Invoke(StatusNavList.CommStatus.Stopped);
    }

    /// <summary>
    /// 连接失败 / 连接异常的统一出口。
    /// HSL 的 Message 自带「连接失败」前缀，不能再叠一层；异常路径的「连接异常: xxx」原样输出。
    /// 顺手把网络自检丢到后台（NetProbe 自己切线程、自己回调写日志），不阻塞界面。
    /// </summary>
    public static void ConnectFailed(string ip, int port, string? message,
                                     Button btnConnect, Label state, PageLogger log,
                                     Action<StatusNavList.CommStatus>? notify)
    {
        btnConnect.Enabled = true;
        UiHelper.SetStatus(state, IdleText, Color.Gray);

        var msg = message ?? "";
        if (msg.Length == 0) msg = "连接失败";
        else if (!msg.StartsWith("连接失败", StringComparison.Ordinal)
              && !msg.StartsWith("连接异常", StringComparison.Ordinal)) msg = "连接失败: " + msg;
        log.Error(msg);

        notify?.Invoke(StatusNavList.CommStatus.Error);
        NetProbe.Check(ip, port, why => log.Error("网络自检: " + why));
    }
}
