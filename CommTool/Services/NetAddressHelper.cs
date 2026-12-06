using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace CommTool.Services;

/// <summary>本机一个可用的 IPv4 地址；IsVirtual 仅用于排序（界面上只显示地址本身）。</summary>
public sealed record LocalIPv4(string Address, bool IsVirtual)
{
    public override string ToString() => Address;
}

/// <summary>
/// 本机网络地址枚举：用于在「服务器」类页面上把“别人该连哪个地址”显示出来。
/// 服务端绑定 0.0.0.0 时本身没有 IP 概念，客户端必须知道本机实际地址才能连。
/// </summary>
public static class NetAddressHelper
{
    /// <summary>虚拟网卡关键字（VMware/Hyper-V/WSL 等），排序时靠后，避免误抄。</summary>
    private static readonly string[] VirtualKeywords =
    {
        "vmware", "virtualbox", "vbox", "hyper-v", "vethernet", "tap-", "tap adapter",
        "wsl", "docker", "npcap", "loopback", "virtual", "zerotier", "tailscale"
    };

    /// <summary>
    /// 枚举结果的缓存有效期。端口输入框每按一个数字都会重算地址文本，
    /// 没有缓存时每次都要遍历全部网卡（装了虚拟网卡的工控机单次可达上百毫秒，输入会明显发顿）。
    /// 1 秒足够短：插拔网线后展开下拉立即能看到新地址。
    /// </summary>
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(1);

    private static readonly object CacheLock = new();
    private static List<LocalIPv4> _cache = new();
    private static DateTime _cacheStamp = DateTime.MinValue;

    /// <summary>
    /// 枚举本机所有处于 Up 状态的**有线** IPv4 地址；物理网卡在前，虚拟网卡在后。
    /// 无线网卡（WLAN、Wi-Fi Direct 虚拟适配器）整个跳过——这工具对接的是产线上插网线的 PLC，
    /// WiFi 的地址（常是另一个网段的 DHCP）混进「本机 IP」和扫码范围只会误导现场。
    /// 结果带 1 秒缓存；forceRefresh=true 强制重新扫描（窗口激活、展开下拉时用）。
    /// 返回的列表是共享只读快照，调用方不要修改。
    /// </summary>
    public static List<LocalIPv4> ListIPv4(bool forceRefresh = false)
    {
        lock (CacheLock)
        {
            if (!forceRefresh && DateTime.UtcNow - _cacheStamp < CacheTtl) return _cache;
            _cache = Enumerate();
            _cacheStamp = DateTime.UtcNow;
            return _cache;
        }
    }

    /// <summary>
    /// 丢弃缓存。插拔网线、DHCP 换 IP 后必须立刻作废，否则最长 1 秒内还会拿旧地址算文本。
    /// </summary>
    public static void Invalidate()
    {
        lock (CacheLock) _cacheStamp = DateTime.MinValue;
    }

    /// <summary>
    /// 判断某个地址当前是否仍属于本机。
    /// 运行中的服务如果绑的是具体 IP，而这张网卡掉了，服务实际上已经不可达——
    /// 界面必须能识别出来并告警，不能继续显示“运行中”。
    /// </summary>
    public static bool HasLocalAddress(IPAddress ip)
    {
        if (ip.Equals(IPAddress.Any) || ip.Equals(IPAddress.IPv6Any)) return true;
        if (IPAddress.IsLoopback(ip)) return true;
        var text = ip.ToString();
        return ListIPv4().Any(v => string.Equals(v.Address, text, StringComparison.Ordinal));
    }

    /// <summary>
    /// 真正扫描网卡。只读操作，任何异常都吞掉并返回已收集到的部分
    /// （网卡信息在工控机上偶发读取失败，不能因此让整个地址显示崩掉）。
    /// </summary>
    private static List<LocalIPv4> Enumerate()
    {
        var list = new List<LocalIPv4>();
        try
        {
            foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus != OperationalStatus.Up) continue;
                if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                if (IsWireless(nic)) continue;      //只要插网线的那张，WiFi 一律不算

                IPInterfaceProperties props;
                try { props = nic.GetIPProperties(); }
                catch { continue; }

                var isVirtual = IsVirtualNic(nic);
                foreach (var ua in props.UnicastAddresses)
                {
                    if (ua.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                    if (IPAddress.IsLoopback(ua.Address)) continue;
                    if (ua.Address.Equals(IPAddress.Any)) continue;
                    list.Add(new LocalIPv4(ua.Address.ToString(), isVirtual));
                }
            }
        }
        catch { /* 网卡枚举失败时降级为“只有 0.0.0.0 / 127.0.0.1” */ }

        return list
            .GroupBy(v => v.Address, StringComparer.Ordinal)
            .Select(g => g.First())
            .OrderBy(v => v.IsVirtual)
            .ThenBy(v => v.Address, StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>
    /// 链路断开（网线没通、或被禁用）的网卡上的 IPv4。
    /// 这些地址不能用来绑定，但必须能让人看到——否则现场"我明明配了 IP，刷新却看不见"永远是个谜。
    /// 跳过 169.254.*（系统自动分配的无效地址）和回环。
    /// </summary>
    public static List<(string Nic, string Address)> ListOfflineIPv4()
    {
        var list = new List<(string, string)>();
        try
        {
            foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus == OperationalStatus.Up) continue;
                if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                if (IsWireless(nic)) continue;      //无线网卡不参与：现场只认插网线的那个口

                IPInterfaceProperties props;
                try { props = nic.GetIPProperties(); }
                catch { continue; }

                foreach (var ua in props.UnicastAddresses)
                {
                    if (ua.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                    string text = ua.Address.ToString();
                    if (text.StartsWith("169.254.", StringComparison.Ordinal)) continue;
                    list.Add((nic.Name, text));
                }
            }
        }
        catch { /* 枚举失败就当没有，不能影响刷新本身 */ }

        return list
            .GroupBy(v => v.Item2, StringComparer.Ordinal)
            .Select(g => g.First())
            .ToList();
    }

    /// <summary>
    /// 是不是无线网卡：Wi-Fi、Wi-Fi Direct 虚拟适配器（"本地连接* 1/2"）都算。
    /// 类型判不到时再看名字和描述兜底——某些虚拟适配器的 Type 会报成 Ethernet。
    /// </summary>
    private static bool IsWireless(NetworkInterface nic)
    {
        if (nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211) return true;

        string text;
        try { text = (nic.Name + " " + nic.Description).ToLowerInvariant(); }
        catch { return false; }

        return text.Contains("wireless", StringComparison.Ordinal)
            || text.Contains("wi-fi", StringComparison.Ordinal)
            || text.Contains("wifi", StringComparison.Ordinal)
            || text.Contains("802.11", StringComparison.Ordinal);
    }

    private static bool IsVirtualNic(NetworkInterface nic)    {
        string text;
        try { text = (nic.Name + " " + nic.Description).ToLowerInvariant(); }
        catch { return false; }
        return VirtualKeywords.Any(k => text.Contains(k, StringComparison.Ordinal));
    }

    /// <summary>
    /// 计算“客户端该连的地址列表”。
    /// 绑定 Any 时返回本机全部 IPv4（不含 127.0.0.1——那是给别人连的地址，回环地址对方连不上）；
    /// 绑定具体地址时只返回该地址。本机没有网卡时降级返回 127.0.0.1，便于自测。
    /// </summary>
    public static List<string> ReachableEndpoints(IPAddress bind, int port)
    {
        var result = new List<string>();
        if (bind.Equals(IPAddress.Any) || bind.Equals(IPAddress.IPv6Any))
        {
            result.AddRange(ListIPv4().Select(v => v.Address));
            if (result.Count == 0) result.Add("127.0.0.1");
        }
        else
        {
            result.Add(bind.ToString());
        }
        return result.Select(a => $"{a}:{port}").ToList();
    }
}
