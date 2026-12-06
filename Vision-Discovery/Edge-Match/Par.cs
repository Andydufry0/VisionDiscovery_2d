using System;
using System.Threading.Tasks;

namespace EdgeMatchTool.Core;

/// <summary>
/// 全局并行度控制。
///
/// 实测依据（D:\Image\3.jpg，ROI 600×600，step=8，原图档，5 角度 × 50 次 × 3 轮，动态分区）：
///   16 线程 8.26 ms / 8 线程 8.86 ms / 4 线程 11.78 ms / 2 线程 15.64 ms / 1 线程 19.81 ms
/// 可见 8 → 16 线程只快 7%，再往上没有意义：本算法访存密集（打分时按模板边缘点随机 gather），
/// 瓶颈在内存带宽不在核数，多开线程只是多抢带宽、多付调度开销。
///
/// 取值规则（见 <see cref="DopFor"/>）：
///   - 核数充裕（&gt;= 上限 + 预留）：固定用 8，剩下的核自然留给采集/通信/UI；
///   - 核数本来就紧（&lt;= 8）：扣掉预留核再算，避免算法把采集线程和界面挤没。
/// </summary>
public static class Par
{
    /// <summary>并行度绝对上限。超过这个值实测无收益。</summary>
    public const int MaxDop = 8;

    /// <summary>给「抓帧回调 / PLC 通信 / UI」预留的核数。核数紧张时才真正扣减。</summary>
    public const int ReserveCores = 2;

    /// <summary>本机实际并行度。可用环境变量 <c>EDGE_DOP</c> 强制覆盖（仅用于性能排查）。</summary>
    public static readonly int Dop = DopOverride() ?? DopFor(System.Environment.ProcessorCount);

    private static int? DopOverride()
    {
        var v = Environment.GetEnvironmentVariable("EDGE_DOP");
        return int.TryParse(v, out int n) && n > 0 ? n : null;
    }

    /// <summary>复用的 ParallelOptions（只读使用，线程安全）。</summary>
    public static readonly ParallelOptions Opt = new ParallelOptions { MaxDegreeOfParallelism = Dop };

    /// <summary>
    /// 按机器核数推算并行度。
    ///   16 核 → 8      10 核 → 8      9 核 → 7      8 核 → 6
    ///    6 核 → 4       4 核 → 3      2 核 → 1      1 核 → 1
    /// 核数多于「上限 + 预留」时直接用上限（例如 10 核只开 8，那 2 核本来就是留给系统的）；
    /// 核数少于等于上限时才需要真正扣减，低核机器只留 1 核，避免算法被削得太狠。
    /// </summary>
    public static int DopFor(int cores)
    {
        if (cores <= 1) return 1;
        int reserve = cores <= 4 ? 1 : ReserveCores;
        int n = cores - reserve;
        return Math.Max(1, Math.Min(MaxDop, n));
    }
}
