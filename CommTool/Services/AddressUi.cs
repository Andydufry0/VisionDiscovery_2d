using System.Drawing;
using System.Net;
using System.Windows.Forms;

namespace CommTool.Services;

/// <summary>
/// 「本机 IP / 对方连接地址」这一套控件的公共逻辑：服务端类页面（TCP 服务器、UDP、Modbus TCP 从站、
/// HTTP 服务器）统一走这里，保证各处显示方式一致。
/// 设计原则（工业惯例）：服务端只“显示”本机 IP，不让人“填”IP；默认绑定 0.0.0.0（所有网卡）。
/// </summary>
public static class AddressUi
{
    /// <summary>下拉项：一个可绑定的地址。列表里只显示地址本身，不加任何附注。</summary>
    /// <param name="Offline">true = 这张网卡现在链路是断的（地址配着，但绑不上）</param>
    public sealed record BindItem(IPAddress Ip, string Text, bool Offline = false)
    {
        public override string ToString() => Text;
    }

    /// <summary>地址之间的分隔符（全角空格 + 竖线，视觉上比分号清爽）</summary>
    public const string Separator = "　|　";

    /// <summary>地址栏最多列出的地址数，超出部分用省略号收尾（复制时不受此限制，仍是全部地址）</summary>
    private const int MaxEndpoints = 4;

    /// <summary>
    /// 填充「本机 IP」下拉框：首项 0.0.0.0（所有网卡，推荐默认），随后是本机各 IPv4，末项 127.0.0.1。
    /// keepSelection=true 时保留原选择（用于展开下拉时刷新，插上网线能看到新地址）。
    /// 每次调用都强制重扫网卡，保证刚插上的网线立刻出现在列表里。
    /// </summary>
    public static void FillBindCombo(ComboBox combo, bool keepSelection)
    {
        var oldIp = keepSelection ? SelectedIp(combo).ToString() : null;

        combo.Items.Clear();
        combo.Items.Add(new BindItem(IPAddress.Any, "0.0.0.0"));
        foreach (var v in NetAddressHelper.ListIPv4(forceRefresh: true))
        {
            if (!IPAddress.TryParse(v.Address, out var ip)) continue;
            combo.Items.Add(new BindItem(ip, v.Address));
        }

        //断链网卡上配着的地址也列出来，带「未连接」后缀。
        //不列出来现场就会问"我明明设了 192.168.1.101，怎么只显示 .200"——
        //其实那个地址在没插网线的口上。列出来能看见，选中启动时会明确报错拦住。
        foreach (var (nic, address) in NetAddressHelper.ListOfflineIPv4())
        {
            if (!IPAddress.TryParse(address, out var ip)) continue;
            if (combo.Items.Cast<BindItem>().Any(b => b.Ip.Equals(ip))) continue;
            combo.Items.Add(new BindItem(ip, $"{address}（{nic} 未连接）", true));
        }

        combo.Items.Add(new BindItem(IPAddress.Loopback, "127.0.0.1"));

        // 原来选的地址若已消失（网卡被拔），回落到首项 0.0.0.0：
        // 继续监听所有网卡比绑到一个不存在的地址安全，不会让用户以为"启动了"却谁也连不上。
        var idx = 0;
        if (oldIp != null)
        {
            for (var i = 0; i < combo.Items.Count; i++)
            {
                if (combo.Items[i] is BindItem b && b.Ip.ToString() == oldIp) { idx = i; break; }
            }
        }
        combo.SelectedIndex = idx;
    }

    /// <summary>读取下拉框当前选中的地址，未选时按 0.0.0.0 处理。</summary>
    public static IPAddress SelectedIp(ComboBox combo)
        => (combo.SelectedItem as BindItem)?.Ip ?? IPAddress.Any;

    /// <summary>
    /// 服务器页填「本机 IP」下拉：填完顺手把所在列撑到能完整显示最长项。
    /// 4 个服务器页原来各写一份同样的两行。
    /// </summary>
    public static void FillCombo(ComboBox combo, TableLayoutPanel table, bool keepSelection = false)
    {
        FillBindCombo(combo, keepSelection);
        UiHelper.FitDropDownColumn(combo, table, 1);
    }

    /// <summary>
    /// 进页面时把「断链网卡上配着 IP」的情况写一条日志；网线都通时什么也不写。
    /// 不做成自动刷新：只在进入页面时提示一次，后续由用户点 ↻。
    /// </summary>
    public static void HintOffline(PageLogger log)
    {
        var hint = OfflineHint();
        if (hint != null) log.Warn(hint);
    }

    /// <summary>
    /// 复制地址按钮的统一实现（4 个服务器页原来各抄一份 12 行）：
    /// 成功写日志并让按钮闪「已复制」，失败按原因提示。
    /// </summary>
    /// <param name="what">日志里的称呼，如「连接」「从站」「访问」「接收」</param>
    public static void CopyTo(Button btn, TextBox addr, PageLogger log,
                              IPAddress bind, int port, string what, string? scheme = null)
    {
        var n = CopyAddress(bind, port, scheme);
        if (n <= 0)
        {
            log.Error(n == 0 ? "没有可复制的地址" : "复制到剪贴板失败（可能有其他程序正占用剪贴板）");
            FlashCopied(btn, false);
            return;
        }
        log.Info($"已复制{what}地址 {n} 条：{OneLine(addr.Text)}");
        FlashCopied(btn, true);
    }

    /// <summary>
    /// 启动前校验绑定的地址：选中了断链网卡上的地址就返回一句中文原因，正常返回 null。
    /// 早拦住比让 SocketException 冒上来好懂——现场只会看到"以一种访问权限不允许的方式…"。
    /// </summary>
    public static string? ValidateBind(ComboBox combo)
    {
        if (combo.SelectedItem is not BindItem b) return null;
        if (b.Ip.Equals(IPAddress.Any) || IPAddress.IsLoopback(b.Ip)) return null;
        if (!b.Offline && NetAddressHelper.HasLocalAddress(b.Ip)) return null;

        return $"选的是 {b.Text}：这张网卡现在没连上（网线没插或网卡被禁用），绑不上。"
             + "插好网线后点「本机 IP」右边的 ↻ 再选一次";
    }

    /// <summary>
    /// 生成「对方连接地址」文本：绑定 0.0.0.0 时展开成本机全部 IPv4。
    /// scheme 非空时输出 URL 形式（如 http://192.168.1.10:8080/），用于 HTTP 服务器页。
    /// </summary>
    public static string BuildText(IPAddress bind, int port, string? scheme = null)
    {
        var list = EndpointList(bind, port, scheme);
        if (list.Count > MaxEndpoints)
        {
            list = list.Take(MaxEndpoints).ToList();
            list.Add("…");
        }
        return string.Join(Separator, list);
    }

    /// <summary>完整地址列表（不截断），复制到剪贴板用。</summary>
    public static List<string> EndpointList(IPAddress bind, int port, string? scheme = null)
    {
        var list = NetAddressHelper.ReachableEndpoints(bind, port);
        if (!string.IsNullOrEmpty(scheme))
            list = list.Select(e => $"{scheme}://{e}/").ToList();
        return list;
    }

    /// <summary>
    /// 刷新只读地址栏：运行中用蓝色（表示这是当前真正在监听的地址），未运行用灰色（预览）。
    /// </summary>
    public static void ShowAddress(TextBox box, IPAddress bind, int port, bool running, string? scheme = null)
    {
        if (box.IsDisposed) return;
        box.Text = BuildText(bind, port, scheme);
        box.ForeColor = running ? Color.FromArgb(0, 84, 178) : Color.FromArgb(110, 110, 110);
    }

    /// <summary>
    /// 把地址复制到剪贴板，一条一行（方便直接发给对方或贴进文档）。
    /// 用完整地址列表而不是界面上被省略号截断的文本，否则网卡多于 4 张时会漏掉。
    /// 返回复制的条数；0 表示没有地址，-1 表示剪贴板被占用等原因失败。
    /// </summary>
    public static int CopyAddress(IPAddress bind, int port, string? scheme = null)
    {
        var list = EndpointList(bind, port, scheme);
        if (list.Count == 0) return 0;
        try
        {
            Clipboard.SetText(string.Join(Environment.NewLine, list));
            return list.Count;
        }
        catch
        {
            return -1;
        }
    }

    /// <summary>复制按钮的即时反馈：文字临时变成“已复制/复制失败”，1 秒后恢复。</summary>
    public static void FlashCopied(Button btn, bool ok)
    {
        btn.Text = ok ? "已复制" : "复制失败";
        _ = Task.Delay(1000).ContinueWith(_ =>
            UiHelper.Ui(btn, () =>
            {
                if (!btn.IsDisposed) btn.Text = "复制地址";
            }));
    }

    /// <summary>把地址栏文本转成一行可读形式（用于写日志）。</summary>
    public static string OneLine(string text) => text.Replace(Separator, " 或 ");

    /// <summary>刷新地址后的结果。</summary>
    /// <param name="BindLost">运行中且所绑定的具体 IP 已从本机消失（对方此刻连不上）</param>
    /// <param name="TextChanged">地址栏文字发生了变化</param>
    /// <param name="Text">刷新后的地址文本</param>
    /// <param name="Offline">链路断开的网卡上的地址提示（没有则为 null）</param>
    public readonly record struct NetRefreshResult(bool BindLost, bool TextChanged, string Text, string? Offline);

    /// <summary>
    /// 手动刷新（页面上的 ⟳ 按钮）：
    /// <para>未运行：重扫网卡并保留原选择（新插的网线立刻出现；被拔掉的地址回落 0.0.0.0）。
    /// 运行中：锁定的下拉不能动（改了也不会重新绑定，只会让界面和实际监听不一致），只刷新地址文本，
    /// 并检查绑定的具体 IP 是否还在——不在就报 BindLost，由页面转成红色告警。</para>
    /// <para>刻意不做定时/事件自动刷新：网卡枚举要遍历全部网卡，装了虚拟机网卡的工控机单次可上百毫秒，
    /// 无人值守时反复扫是白耗资源。让用户在插拔网线后自己点一下，代价一次，行为可预期。</para>
    /// </summary>
    public static NetRefreshResult RefreshAddress(
        ComboBox combo, TextBox addr, int port, bool running, string? scheme = null)
    {
        if (!running) FillBindCombo(combo, keepSelection: true);

        var bind = SelectedIp(combo);
        var text = BuildText(bind, port, scheme);
        var changed = !string.Equals(addr.Text, text, StringComparison.Ordinal);
        var lost = running && !NetAddressHelper.HasLocalAddress(bind);

        ShowAddress(addr, bind, port, running, scheme);
        if (lost && !addr.IsDisposed)
            addr.ForeColor = Color.FromArgb(190, 0, 0); // 红：这个地址本机已经没有了

        // 下拉框只列「链路已连接」的网卡（断的地址绑了也监听不起来），
        // 但断网卡上配着的 IP 必须说出来，否则现场看到列表里没有自己的地址会以为程序坏了
        string? offline = OfflineHint();

        return new NetRefreshResult(lost, changed, text, offline);
    }

    /// <summary>
    /// 链路断开的网卡地址说明；网线都通时返回 null。
    /// public 是为了让页面在进入时就提示一次，而不是等用户点刷新才发现"我的 IP 怎么不见了"。
    /// </summary>
    public static string? OfflineHint()
    {
        var list = NetAddressHelper.ListOfflineIPv4();
        if (list.Count == 0) return null;

        var parts = list.Select(v => $"{v.Nic} {v.Address}");
        return "这些网卡配了 IP 但网线没通：" + string.Join("、", parts)
             + "（下拉里带「未连接」后缀的就是它们，插好网线后点 ↻ 就能正常选、正常绑）";
    }
}
