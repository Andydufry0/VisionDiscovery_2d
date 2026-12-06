using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace CommTool.Services;

/// <summary>
/// 连接失败时的网络自检：把"连不上"翻译成一句能照着排查的话。
/// 依次看三件事 —— 本机有没有同网段的网卡、那张网卡的链路通不通、目标端口能不能连上。
/// </summary>
public static class NetProbe
{
    /// <summary>后台跑一遍诊断，结论交给回调（回调里可以直接写日志，UiHelper 会自己切线程）。</summary>
    public static void Check(string host, int port, Action<string> report)
    {
        Task.Run(() =>
        {
            string why;
            try { why = Diagnose(host, port) ?? "网络和端口都通：问题在协议参数上 —— 核对站号/单元号、PLC 侧协议使能、寄存器地址"; }
            catch (Exception ex) { why = "自检本身出错：" + ex.Message; }
            report(why);
        });
    }

    /// <summary>返回诊断结论；一切正常返回 null（说明网络和端口都通，问题在协议参数上）。</summary>
    public static string? Diagnose(string host, int port)
    {
        if (string.IsNullOrWhiteSpace(host)) return "IP 地址是空的";

        if (!TryParseIPv4(host.Trim(), out IPAddress? ip))
        {
            return $"「{host}」不是合法的 IPv4 地址";
        }

        byte[] hb = ip!.GetAddressBytes();
        if (hb[0] == 127)
        {
            return "填的是本机回环地址 127.0.0.1 —— 这里要填 PLC 的 IP（在 PLC 的以太网参数里看）";
        }

        // ① 找本机在同一网段的网卡（不管启用与否，先看有没有）
        NetworkInterface? same = null;
        List<string> sameDesc = new();

        foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
            if (ni.NetworkInterfaceType == NetworkInterfaceType.Tunnel) continue;

            IPInterfaceProperties props;
            try { props = ni.GetIPProperties(); }
            catch { continue; }

            foreach (UnicastIPAddressInformation ua in props.UnicastAddresses)
            {
                if (ua.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                if (!InSameSubnet(ua.Address, ua.PrefixLength, ip)) continue;

                sameDesc.Add($"{ni.Name} {ua.Address}/{ua.PrefixLength}");
                if (ni.OperationalStatus == OperationalStatus.Up) same = ni;
                break;
            }
        }

        if (sameDesc.Count == 0)
        {
            var ips = LocalIPv4();
            return $"本机没有和 {ip} 同网段的网卡（本机现在是：{(ips.Count == 0 ? "无 IPv4" : string.Join("、", ips))}），"
                 + "先把 PC 的 IP 改到和 PLC 同一网段";
        }

        if (same == null)
        {
            return $"同网段网卡（{string.Join("、", sameDesc)}）的网线没连上：网卡链路是断的，"
                 + "检查网线两头、交换机供电、PLC 网口指示灯";
        }

        // ② 端口探测
        return ProbePort(ip, port);
    }

    private static string? ProbePort(IPAddress ip, int port)
    {
        using Socket s = new(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        try
        {
            IAsyncResult ar = s.BeginConnect(ip, port, null, null);
            if (!ar.AsyncWaitHandle.WaitOne(1500, false))
            {
                return $"{ip} 在 1.5 秒内没回应（IP 可能不对，或者 PLC 没开 Modbus TCP 服务）";
            }

            s.EndConnect(ar);
            return null;   // 端口通了
        }
        catch (SocketException ex)
        {
            return ex.SocketErrorCode switch
            {
                SocketError.ConnectionRefused =>
                    $"{ip} 能到，但 {port} 端口被拒绝：PLC 没开这个服务，或端口号填错了",
                SocketError.TimedOut =>
                    $"{ip}:{port} 连接超时：线通了但对方不响应，确认 IP 和单元号",
                SocketError.HostUnreachable or SocketError.NetworkUnreachable =>
                    $"到 {ip} 不可达：网段/网关不对，或者网线没通",
                _ => $"连不上 {ip}:{port}（{ex.SocketErrorCode}）"
            };
        }
        catch (Exception ex)
        {
            return $"连不上 {ip}:{port}：{ex.Message}";
        }
    }

    /// <summary>严格四段解析：IPAddress.TryParse 会把 "192.168.1" 吃成 192.168.0.1，必须自己挡。</summary>
    private static bool TryParseIPv4(string s, out IPAddress? ip)
    {
        ip = null;
        string[] parts = s.Split('.');
        if (parts.Length != 4) return false;

        foreach (string p in parts)
        {
            if (p.Length is 0 or > 3) return false;
            foreach (char c in p)
                if (c < '0' || c > '9') return false;
            if (!byte.TryParse(p, out _)) return false;
        }

        return IPAddress.TryParse(s, out ip) && ip.AddressFamily == AddressFamily.InterNetwork;
    }

    private static bool InSameSubnet(IPAddress a, int prefix, IPAddress b)    {
        byte[] x = a.GetAddressBytes();
        byte[] y = b.GetAddressBytes();
        if (x.Length != 4 || y.Length != 4) return false;

        int bits = prefix;
        for (int i = 0; i < 4 && bits > 0; i++)
        {
            int take = Math.Min(8, bits);
            int mask = 0xFF << (8 - take) & 0xFF;
            if ((x[i] & mask) != (y[i] & mask)) return false;
            bits -= take;
        }
        return true;
    }

    private static List<string> LocalIPv4()
    {
        List<string> list = new();
        foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;

            IPInterfaceProperties props;
            try { props = ni.GetIPProperties(); }
            catch { continue; }

            //链路断的网卡也列出来：现场最常见就是「网卡配了 IP 但网线没插」，得让他看到
            string tag = ni.OperationalStatus == OperationalStatus.Up ? "" : "（链路断开）";

            foreach (UnicastIPAddressInformation ua in props.UnicastAddresses)
            {
                if (ua.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                if (ua.Address.ToString().StartsWith("169.254.")) continue;   //自动分配的无效地址
                list.Add($"{ni.Name} {ua.Address}/{ua.PrefixLength}{tag}");
            }
        }
        return list;
    }
}
