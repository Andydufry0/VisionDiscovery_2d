using System.Net.Sockets;

namespace CommTool.Services;

/// <summary>
/// 启动监听失败时给现场的中文处置建议。
/// 端口被占用（10048）是最常见原因，笼统说「网卡不可用」现场根本无从下手。
/// TCP / UDP / Modbus TCP 三个服务器页原来各抄一份，只有端口控件和一句补充不同。
/// </summary>
public static class StartFailure
{
    /// <param name="port">出错的端口号（直接来自界面控件）</param>
    /// <param name="onAddressUnavailable">地址不可用时重扫本机网卡的动作，一般为 null 以外时刷新下拉</param>
    /// <param name="note">追加说明，如 Modbus 的「标准端口 502 即属此类」</param>
    public static void Explain(Exception ex, PageLogger log, decimal port,
                               Action? onAddressUnavailable = null, string? note = null)
    {
        var se = ex as SocketException ?? ex.InnerException as SocketException;
        switch (se?.SocketErrorCode)
        {
            case SocketError.AddressAlreadyInUse:
                log.Info($"端口 {port} 已被其他程序占用：换一个端口，或执行 netstat -ano | findstr :{port} 查看占用进程");
                break;
            case SocketError.AddressNotAvailable:
                log.Info("所选网卡地址已不可用（网线被拔或网卡被停用），请展开「本机 IP」重新选择");
                onAddressUnavailable?.Invoke();
                break;
            case SocketError.AccessDenied:
                log.Info($"端口 {port} 被系统保留或需要管理员权限{note}，请换用 5020 这类 1024 以上的端口，或以管理员身份运行");
                break;
        }
    }
}
