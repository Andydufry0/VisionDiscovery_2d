using System.Collections.Concurrent;
using System.Drawing;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Windows.Forms;

namespace CommTool.Services;

/// <summary>
/// 局域网扫描 + 「IP 框后面的 ↻ 按钮」。
/// 点一下：先 ping 找在线主机（ICMP 便宜、对 PLC 无副作用），
/// 再只对在线那几台低并发试端口，把结果直接填进 IP 框 —— 找到就用，不用再挑。
/// </summary>
public static class LanScan
{
    /// <summary>扫描结果：能连的、只在线但端口没开的。</summary>
    public sealed record Result(List<string> Open, List<string> AliveOnly);

    /// <summary>
    /// 决定扫哪些地址：IP 框里已经有合法地址时只扫它那一个 C 段；
    /// 没填就扫本机所有网段的 C 段。
    /// </summary>
    public static (List<IPAddress> Hosts, string Scope) Targets(string hint)
    {
        var hosts = new List<IPAddress>();

        if (IPAddress.TryParse(hint, out var hintIp) && hintIp.AddressFamily == AddressFamily.InterNetwork)
        {
            byte[] h = hintIp.GetAddressBytes();

            //127.0.0.0/8 全是本机：只有 127.0.0.1 一个地址有意义，
            //而且 Windows 对 127.x 的 ping 会按真实超时等，扫 254 个要几十秒
            if (h[0] == 127)
            {
                hosts.Add(IPAddress.Loopback);
                return (hosts, "127.0.0.1（本机回环）");
            }

            for (int i = 1; i <= 254; i++)
                hosts.Add(new IPAddress(new[] { h[0], h[1], h[2], (byte)i }));
            return (hosts, $"{h[0]}.{h[1]}.{h[2]}.0/24");
        }

        var scopes = new List<string>();
        foreach (var v in NetAddressHelper.ListIPv4(forceRefresh: true))
        {
            if (!IPAddress.TryParse(v.Address, out var ip)) continue;
            byte[] b = ip.GetAddressBytes();
            scopes.Add($"{b[0]}.{b[1]}.{b[2]}.0/24");

            for (int i = 1; i <= 254; i++)
                hosts.Add(new IPAddress(new[] { b[0], b[1], b[2], (byte)i }));
        }

        return (hosts, scopes.Count == 0 ? "（本机没有可用网卡）" : string.Join("、", scopes.Distinct()));
    }

    /// <summary>
    /// 两段式扫描。port &lt;= 0 时只 ping 不试端口（UDP 这类没法用 TCP 探），
    /// 在线的直接算可用。不能拿 254 条 TCP 同时怼 PLC，弱栈会被打懵。
    /// </summary>
    public static async Task<Result> RunAsync(List<IPAddress> targets, int port)
    {
        //本机地址（含链路断开那张网卡上的）全部跳过：ping 自己是永远通的，会假报"在线"
        var self = new HashSet<string>(StringComparer.Ordinal);
        foreach (var v in NetAddressHelper.ListIPv4(forceRefresh: true)) self.Add(v.Address);
        foreach (var v in NetAddressHelper.ListOfflineIPv4()) self.Add(v.Address);

        var alive = new ConcurrentBag<IPAddress>();
        using (var pingGate = new SemaphoreSlim(64))
        {
            var jobs = targets.Where(t => !self.Contains(t.ToString())).Select(async t =>
            {
                await pingGate.WaitAsync().ConfigureAwait(false);
                try
                {
                    using var ping = new Ping();
                    var reply = await ping.SendPingAsync(t, 200).ConfigureAwait(false);
                    if (reply.Status == IPStatus.Success) alive.Add(t);
                }
                catch { /* 不可达就是不在线 */ }
                finally { pingGate.Release(); }
            });
            await Task.WhenAll(jobs).ConfigureAwait(false);
        }

        if (port <= 0)
            return new Result(ByLastOctet(alive.Select(a => a.ToString())), new List<string>());

        var open = new ConcurrentBag<string>();
        var aliveOnly = new ConcurrentBag<string>();

        using (var tcpGate = new SemaphoreSlim(4))
        {
            var jobs = alive.Select(async t =>
            {
                await tcpGate.WaitAsync().ConfigureAwait(false);
                try
                {
                    using var s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    using var cts = new CancellationTokenSource(500);
                    try
                    {
                        await s.ConnectAsync(t, port, cts.Token).ConfigureAwait(false);
                        open.Add(t.ToString());
                    }
                    catch { aliveOnly.Add(t.ToString()); }
                }
                finally { tcpGate.Release(); }
            });
            await Task.WhenAll(jobs).ConfigureAwait(false);
        }

        return new Result(ByLastOctet(open), ByLastOctet(aliveOnly));
    }

    /// <summary>按末段数字排序：192.168.1.88 排在 .101 前面，肉眼好找。</summary>
    private static List<string> ByLastOctet(IEnumerable<string> ips)
        => ips.OrderBy(a => int.Parse(a.Split('.')[3])).ToList();

    /// <summary>地址列表压成一句：超过 10 个就截断，免得一个网段几百台刷满日志。</summary>
    public static string Brief(List<string> ips, int max = 10)
        => ips.Count <= max
           ? string.Join("、", ips)
           : string.Join("、", ips.Take(max)) + $"…（共 {ips.Count} 台）";

    /// <summary>
    /// 在表格里 <paramref name="after"/> 那个控件的右边插一个 ↻ 按钮（占一格新的 AutoSize 列），
    /// 点一下扫网段、把能连上的 IP 填进 <paramref name="target"/>。
    /// 列是运行时插的：不动 Designer 里已排好的列模板，插完右边控件整体右移一格。
    /// </summary>
    /// <param name="port">端口来源；返回 &lt;=0 表示只 ping 不试端口（如 UDP）</param>
    public static Button Attach(TableLayoutPanel table, Control after, TextBox target,
                                Func<int> port, PageLogger log, string? tip = null)
    {
        int col = table.GetColumn(after) + 1;
        int row = table.GetRow(after);

        //这一列及右边的控件整体右移一格，给按钮腾位置
        foreach (Control c in table.Controls)
        {
            int cc = table.GetColumn(c);
            if (cc >= col) table.SetColumn(c, cc + 1);
        }

        //列数 +1，把末尾那一列的样式挪到插入位置（ColumnCount 与 ColumnStyles 数量必须一致）
        int last = table.ColumnStyles.Count;
        table.ColumnCount = last + 1;
        while (table.ColumnStyles.Count < table.ColumnCount)
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        int tail = table.ColumnStyles.Count - 1;
        var style = table.ColumnStyles[tail];
        table.ColumnStyles.RemoveAt(tail);
        table.ColumnStyles.Insert(col, style);
        table.ColumnCount = table.ColumnStyles.Count;

        var btn = new Button
        {
            Name = "btnScanIp",
            Text = "\uE72C",                       //MDL2 刷新图标，和通讯页那个一致
            Font = new Font("Segoe MDL2 Assets", 9F),
            Size = new Size(30, 30),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Padding = new Padding(1, 0, 0, 0),
            Margin = new Padding(4, 3, 6, 3),
            Anchor = AnchorStyles.Left,
            UseVisualStyleBackColor = true,
            TabStop = false
        };
        table.Controls.Add(btn, col, row);

        var tipHolder = new ToolTip();
        tipHolder.SetToolTip(btn, tip ?? "扫描这个网段，把能连上的设备 IP 直接填进左边（约 1-2 秒）");
        btn.Tag = tipHolder;   //挂住引用，防止 ToolTip 被回收后提示失效

        btn.Click += async (_, _) =>
        {
            if (!btn.Enabled) return;
            btn.Enabled = false;
            int p = port();
            try
            {
                var t = Targets(target.Text.Trim());
                log.Info($"开始扫描 {t.Scope}（先 ping 找在线主机{(p > 0 ? $"，再试端口 {p}" : "")}），大约 1-2 秒…");

                var found = await Task.Run(() => RunAsync(t.Hosts, p));

                if (found.Open.Count > 0)
                {
                    target.Text = found.Open[0];
                    log.Info($"扫描完成：{(p > 0 ? $"{p} 端口开放" : "在线")} {found.Open.Count} 台 —— "
                             + $"{Brief(found.Open)}；已填入 {found.Open[0]}");
                    if (found.AliveOnly.Count > 0)
                        log.Warn($"另有在线但 {p} 端口未开放：{Brief(found.AliveOnly)}");
                }
                else if (found.AliveOnly.Count > 0)
                {
                    log.Warn($"同网段在线 {found.AliveOnly.Count} 台，但 {p} 端口都不通：{Brief(found.AliveOnly)}。"
                             + "设备可能没使能这个协议，或端口不是这个");
                }
                else
                {
                    log.Warn("扫描完成：同网段没有任何主机响应 ping。查网线、设备网口灯、"
                             + "以及本机 IP 是否和它同一网段");
                }
            }
            catch (Exception ex)
            {
                log.Error("扫描失败: " + ex.Message);
            }
            finally
            {
                btn.Enabled = true;
            }
        };

        return btn;
    }
}
