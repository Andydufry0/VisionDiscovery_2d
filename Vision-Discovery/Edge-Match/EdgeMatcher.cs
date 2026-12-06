using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace EdgeMatchTool.Core;

/// <summary>
/// 边缘模板匹配器（灰度、旋转不变、亚像素）。
///
/// 打分公式与开源参考实现一致（方向余弦均值 + 贪婪度提前终止）：
///     partialScore = Σ (Tx·Sx + Ty·Sy) / (|T|·|S|) / m
///     提前终止判据：partialScore &lt; min( (minScore-1) + g·m , (minScore/N)·m )
/// 在此之上做了四件事，否则 2592×1944 全图全角度跑不动：
///   1. 金字塔由粗到精：最粗层全图全角度扫，之后每层只在候选的 ±2 邻域里细化；
///   2. 角度分层收敛：粗层用大步长，每往下一层步长减半（6°→3°→1.5°→1°）；
///   3. 角度并行 + 动态分区：不同角度独立，8 线程按需领活；
///   4. 末级亚像素：在双线性插值的连续分数面上做抛物线拟合，位置与角度同时收敛。
///
/// 旋转是解析计算的（旋转偏移量 + 旋转单位梯度），不做图像重采样，所以全角度搜索很便宜。
/// </summary>
public sealed class EdgeMatcher
{
    public EdgeTemplate Template { get; }
    public Options Opt { get; } = new();

    public EdgeMatcher(EdgeTemplate template, Options? opt = null)
    {
        Template = template ?? throw new ArgumentNullException(nameof(template));
        if (opt is not null) CopyOptions(opt);
    }

    private void CopyOptions(Options o)
    {
        Opt.MinScore = o.MinScore;
        Opt.Greediness = o.Greediness;
        Opt.AngleStart = o.AngleStart;
        Opt.AngleExtent = o.AngleExtent;
        Opt.CoarseAngleStep = o.CoarseAngleStep;
        Opt.MinAngleStep = o.MinAngleStep;
        Opt.MaxLevels = o.MaxLevels;
        Opt.TopKPerAngle = o.TopKPerAngle;
        Opt.MaxCandidates = o.MaxCandidates;
        Opt.EdgeThreshold = o.EdgeThreshold;
        Opt.Subpixel = o.Subpixel;
        Opt.InputDownscale = o.InputDownscale;
        Opt.CoarseStride = o.CoarseStride;
        Opt.RefineSamples = o.RefineSamples;
        Opt.CoarseMinRatio = o.CoarseMinRatio;
        Opt.CoarseSmooth = o.CoarseSmooth;
        Opt.CoarseSmoothRadius = o.CoarseSmoothRadius;
        Opt.CoarseKeep = o.CoarseKeep;
        Opt.CoarseGreediness = o.CoarseGreediness;
        Opt.CoarsePointDiv = o.CoarsePointDiv;
        Opt.CoarseChunk = o.CoarseChunk;
        Opt.CoarseSortByOffset = o.CoarseSortByOffset;
        Opt.RefineGreediness = o.RefineGreediness;
        Opt.RefineWindow = o.RefineWindow;
    }

    public sealed class Options
    {
        /// <summary>接受匹配的最低分数（方向余弦均值，理论上限 1.0）。</summary>
        public float MinScore { get; set; } = 0.70f;

        /// <summary>
        /// 粗层收候选的分数线相对 <see cref="MinScore"/> 的比例。
        /// 粗层的分数天生比末层低（降采样 + 隔点采样 + 角度取样误差），
        /// 用末层的分数线收候选会把真目标直接掐掉 —— 2026-11-01 实测：
        /// 比例 0.65 时 000.bmp 在 1° / 45° / -60° 直接漏检，0.45 时全部找回。
        /// </summary>
        public float CoarseMinRatio { get; set; } = 0.45f;

        /// <summary>贪婪度，越大越激进地提前终止，0.9 是常用值。</summary>
        public float Greediness { get; set; } = 0.90f;

        public double AngleStart { get; set; } = -180;
        public double AngleExtent { get; set; } = 360;

        /// <summary>最粗层的角度步长，每往下一层减半。</summary>
        public double CoarseAngleStep { get; set; } = 6;

        /// <summary>
        /// 角度不再继续细分的下限。到 0.5° 就停（本层步长 0.5，上一层的估计误差 ≤0.25）。
        ///
        /// 不能停在 1°：最后一层细化（第 0 层）一旦不再细分，就只会试 <c>{0}</c> 一个角度，
        /// 角度误差被冻结在上一层的水平。细线类模板（009.bmp 那种单像素轮廓）对角度极敏感 ——
        /// 1° 误差在 100px 半径上就是 1.7px 位移，末层分数从 0.98 掉到 0.80，
        /// 会被 90° 旋转的干扰物反超。2026-11-01 实测：1° 时 009 有 5~7 例跑偏，0.5° 时 72/72。
        /// </summary>
        public double MinAngleStep { get; set; } = 0.5;

        /// <summary>金字塔层数上限，0 = 用模板建好的全部层。</summary>
        public int MaxLevels { get; set; } = 0;

        public int TopKPerAngle { get; set; } = 6;

        /// <summary>
        /// 每层细化保留几个候选（下限，实际取它与 <see cref="CoarseKeep"/> 逐层减半后的较大者）。
        ///
        /// 取 6 而不是 3：末层靠分数选第一名，而粗层的排序对弱纹理/细线模板并不可靠
        /// （009.bmp 有 30 多个位置分数相近），留 6 个才有机会把正确位置带进末层。
        /// 单目标场景不需要再大；一个候选在末层只多几十次打分，成本很低。
        /// </summary>
        public int MaxCandidates { get; set; } = 6;

        /// <summary>搜索图的梯度噪声门限（幅值低于此值视为无边缘）。</summary>
        public float EdgeThreshold { get; set; } = 40f;

        public bool Subpixel { get; set; } = true;

        /// <summary>
        /// 输入降采样：2 = 先把搜索图缩一半再搜（结果坐标自动 ×2 还原）。
        /// 像素数变 1/4，耗时近似同比例下降，代价是精度从 ~0.05px 掉到 ~1px。
        /// </summary>
        public int InputDownscale { get; set; } = 1;

        /// <summary>
        /// 最粗层的采样间隔。2 = 隔一个像素采一次，粗扫量降到 1/4；
        /// 下一层细化窗口是 ±2（相当于粗层 ±4），远大于步长带来的 ±1 偏差，所以不会漏。
        /// </summary>
        public int CoarseStride { get; set; } = 2;

        /// <summary>
        /// 粗层梯度场是否做一次 3×3 平滑（把「刀刃峰」变宽，隔点采样不漏峰）。
        /// 关掉它需要把 <see cref="CoarseStride"/> 设成 1 才不漏，那会慢 4 倍。
        /// </summary>
        public bool CoarseSmooth { get; set; } = true;

        /// <summary>
        /// 粗层 NMS 之后最多留几个「不同位置」的候选送进细化。
        /// 之后的每层再逐级减半（16 → 8 → 4 → 3），因为位置细化本身很便宜，
        /// 而粗层的排序对纹理弱的模板并不可靠（实测 009.bmp 有 30 多个位置分数相近）。
        /// </summary>
        public int CoarseKeep { get; set; } = 16;

        /// <summary>粗层梯度平滑半径（1 = 3×3，2 = 5×5）。</summary>
        public int CoarseSmoothRadius { get; set; } = 1;

        /// <summary>
        /// 粗扫单独用的贪婪度。粗层只负责「找候选」，不负责给最终分数，
        /// 所以可以比细化层更激进地提前终止（跳过大部分无望位置，省时间）。
        /// 0 = 跟随 <see cref="Greediness"/>。
        /// </summary>
        public float CoarseGreediness { get; set; } = 0.98f;

        /// <summary>
        /// 粗扫的模板点抽样步长（1 = 全部点）。
        /// 默认 1（不抽样）：理论上粗层只圈候选、不必算满，但实测 2 就已经让 009.bmp
        /// 掉 5/72（细线模板靠点密度区分，抽一半就分不出真假目标）。要提速优先调角度步长。
        /// </summary>
        public int CoarsePointDiv { get; set; } = 1;

        /// <summary>
        /// 细化层专用的贪婪度（0 = 跟随 <see cref="Greediness"/>）。
        ///
        /// 细化只在一个候选周围的 ±2 邻域里走 5×5 个位置，绝大多数邻域位置的分数远低于真值，
        /// 但提前终止阈值表在 g=0.9 时要算满约 76 个点才转正（阈值从负数爬起来），
        /// 等于「明知不行还要先算 76 个点」。g=0.98 时 16 个点就转正，
        /// 而真值候选的累加和一路上扬，根本碰不到这个下限。
        /// </summary>
        public float RefineGreediness { get; set; } = 0.98f;

        /// <summary>细化阶段每个候选周围的位置搜索半径（像素，本级坐标系）。</summary>
        public int RefineWindow { get; set; } = 2;

        /// <summary>粗扫并行分块：一个线程一次领几个角度。1 = 逐角度动态领取，最均衡。</summary>
        public int CoarseChunk { get; set; } = 1;

        /// <summary>
        /// 粗扫模板点是否按采样偏移排序（点集不变，只改求和顺序与缓存局部性）。
        ///
        /// 默认关闭。按偏移排序确实快 15~20%（连续点落在同一条扫描线上，预取能接上），
        /// 但它把「强边缘优先」的顺序打乱了 —— 提前终止靠先算强点让真目标迅速冲过阈值，
        /// 顺序一乱，部分真实位置会被误判提前终止。实测 000.bmp 掉 2/72、009.bmp 掉 1/72。
        /// </summary>
        public bool CoarseSortByOffset { get; set; }

        /// <summary>
        /// 每层细化取几个角度样本：5 = {0, ±新步长, ±步长}，3 = {0, ±步长}。
        ///
        /// 必须用 5。理论上「上层已定到 ±步长/2，按新步长采 3 个点就够」，
        /// 但实测按理论取 3 点时 2.jpg/3.jpg/First.jpg 各掉 1~3 例、009.bmp 掉 6 例：
        /// 粗层分数面在角度方向是窄峰，估计值会漂到理论范围之外，必须留宽覆盖兜住。
        /// </summary>
        public int RefineSamples { get; set; } = 5;
    }

    private readonly Dictionary<(int n, double ms), float[]> _thrCache = new();
    private GrayPyramid? _pyrCache;

    /// <summary>
    /// 提前终止阈值表：thr[m] = 前 m+1 个点的累加和必须达到的下限。
    /// 注意阈值是随分数线走的 —— 粗层用的是放宽后的分数线，
    /// 若这里误用最终分数线，真目标会在粗层就被提前掐掉（隔点采样时尤其明显）。
    /// </summary>
    private float[] GetThresholds(int n, double minScore, double greediness)
    {
        var key = (n, Math.Round(minScore, 3) * 1000 + Math.Round(greediness, 3));
        if (_thrCache.TryGetValue(key, out var t)) return t;

        // 无上限增长保护：每换一次相似度/贪婪度就会多一个 key（属性面板拖滑块时尤其多）。
        // 一条 n*4 字节，涨到几万条也就几 MB，但没必要一直留着 —— 256 条足够覆盖所有实际组合。
        if (_thrCache.Count > 256) _thrCache.Clear();

        double ms = minScore;
        double normMinScore = ms / n;
        double normGreediness = (1 - greediness * ms) / (1 - greediness) / n;
        var arr = new float[n];
        for (int m = 0; m < n; m++)
        {
            int k = m + 1;
            arr[m] = (float)Math.Min(((ms - 1) + normGreediness * k) * k, normMinScore * k * k);
        }
        _thrCache[key] = arr;
        return arr;
    }

    public void InvalidateThresholds() => _thrCache.Clear();

    // ---- 分阶段计时（节点日志/性能排查用）----
    public double CoarseMs { get; private set; }
    public double RefineMs { get; private set; }
    public double BuildMs { get; private set; }

    /// <summary>惰性梯度累计耗时。细化阶段按候选并行，所以用 Interlocked 累加（否则统计会丢更新）。</summary>
    public double GradMs => Interlocked.Read(ref _gradTicks) * 1000.0 / Stopwatch.Frequency;
    private long _gradTicks;

    public double SubpixelMs { get; private set; }

    /// <summary>整次匹配的总耗时（含金字塔、梯度、粗扫、细化、亚像素）。</summary>
    public double TotalMs { get; private set; }

    /// <summary>
    /// 上一次 <see cref="Match"/> 的失败原因（成功时为 null）。
    /// 返回 null 有两种情况：正常"没有候选"、以及输入非法被提前挡下 —— 现场要靠这个字段区分，
    /// 否则只看到"未找到匹配"，查不出到底是图没来还是图坏了。
    /// </summary>
    public string? LastError { get; private set; }

    /// <summary>
    /// 上一次 <see cref="Match"/> 的参数降级提示（例如降采样倍数超出模板层数被退回）。
    /// 正常为 null。只用于现场日志，不影响计算。
    /// </summary>
    public string? LastWarning { get; private set; }

    // ---- 诊断（只读，不影响计算路径；调参/现场排查用）----
    /// <summary>本次用的最粗层序号。</summary>
    public int DiagLvTop { get; private set; }
    /// <summary>最粗层的模板点数。</summary>
    public int DiagTopPoints { get; private set; }
    /// <summary>粗扫产生的候选总数（NMS 前）。</summary>
    public int DiagCoarseRaw { get; private set; }
    /// <summary>粗层 NMS 后保留的候选数。</summary>
    public int DiagCoarseKept { get; private set; }

    private void Ensure(GrayPyramid.Level img, int x0, int y0, int x1, int y1, float gate)
    {
        long t0 = Stopwatch.GetTimestamp();
        img.EnsureGradient(x0, y0, x1, y1, gate);
        Interlocked.Add(ref _gradTicks, Stopwatch.GetTimestamp() - t0);
    }

    /// <summary>批量版本，同样计入梯度耗时统计。</summary>
    private void EnsureMulti(GrayPyramid.Level img, List<(int x0, int y0, int x1, int y1)> rects, float gate)
    {
        long t0 = Stopwatch.GetTimestamp();
        img.EnsureGradientMulti(rects, gate);
        Interlocked.Add(ref _gradTicks, Stopwatch.GetTimestamp() - t0);
    }

    private readonly struct Cand
    {
        public readonly double Score;
        public readonly int X, Y;
        public readonly double Angle;
        public readonly int Level;
        public Cand(double s, int x, int y, double a, int lv)
        { Score = s; X = x; Y = y; Angle = a; Level = lv; }
    }

    /// <summary>
    /// 一个角度的模板采样包络（可复用缓冲区）。
    /// Ix/Iy/Off 是「相对模板中心的整数采样偏移」，Off = Iy*W + Ix 把内层的
    /// 「一次乘法 + 一次加法」省成「一次加法」；Fx/Fy 是未取整的浮点偏移，供末级连续分数面使用。
    /// </summary>
    private sealed class Rot
    {
        public int N;
        public int[] Ix = Array.Empty<int>();
        public int[] Iy = Array.Empty<int>();
        public int[] Off = Array.Empty<int>();
        public float[] Ux = Array.Empty<float>();
        public float[] Uy = Array.Empty<float>();
        public float[] Fx = Array.Empty<float>();
        public float[] Fy = Array.Empty<float>();
        public int MinX, MinY, MaxX, MaxY;

        public void Ensure(int n)
        {
            if (Ix.Length >= n) return;
            Ix = new int[n]; Iy = new int[n]; Off = new int[n];
            Ux = new float[n]; Uy = new float[n];
            Fx = new float[n]; Fy = new float[n];
        }
    }

    /// <summary>
    /// 线程本地包络缓冲。粗扫和细化都是并行的，每个线程必须有自己的 <see cref="Rot"/>；
    /// 但每帧、每层都 new 一个会持续制造垃圾 —— 实测这就是并行化之后 p90 反而变差的原因
    /// （16 线程 × 3 层 × 每帧一个 Rot，每个含 7 个数组）。用 [ThreadStatic] 让每个线程
    /// 只分配一次、跨帧复用，数组长度不够时 <see cref="Rot.Ensure"/> 才重新扩。
    /// </summary>
    [ThreadStatic] private static Rot? _tlsRot;

    private static Rot TlsRot() => _tlsRot ??= new Rot();

    /// <summary>细化阶段收集「本层每个候选要用的梯度矩形」的复用缓冲（Match 已加锁，单线程使用）。</summary>
    private readonly List<(int x0, int y0, int x1, int y1)> _rectBuf = new();

    /// <summary>把一个模板层按角度旋转，填进可复用的包络缓冲。</summary>
    /// <param name="pstride">
    /// 点抽样步长（1 = 全用）。粗层只负责「圈出候选位置」，不需要算满全部点：
    /// 模板点已按梯度幅值从强到弱排好序，隔点取样等于保住了强弱分布，
    /// 而内层循环的点数直接砍半。最终判定在第 0 层用全部点重算，精度不受影响。
    /// </param>
    private static void Prepare(Rot r, EdgeTemplate.TplLevel lv, double angleDeg, int imgW,
                                int pstride = 1, bool sortByOffset = false)
    {
        int total = lv.Count;
        if (pstride < 1) pstride = 1;
        int n = pstride == 1 ? total : (total + pstride - 1) / pstride;
        r.Ensure(total);
        r.N = n;
        if (total == 0) { r.MinX = r.MinY = r.MaxX = r.MaxY = 0; return; }

        double rad = angleDeg * Math.PI / 180.0;
        float cos = (float)Math.Cos(rad);
        float sin = (float)Math.Sin(rad);

        int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue;
        int k = 0;
        for (int i = 0; i < total; i += pstride, k++)
        {
            float dx = lv.Dx[i], dy = lv.Dy[i];
            float fx = dx * cos - dy * sin;
            float fy = dx * sin + dy * cos;
            r.Fx[k] = fx; r.Fy[k] = fy;

            int ix = (int)MathF.Round(fx);
            int iy = (int)MathF.Round(fy);
            r.Ix[k] = ix; r.Iy[k] = iy;
            r.Off[k] = iy * imgW + ix;
            if (ix < minX) minX = ix;
            if (ix > maxX) maxX = ix;
            if (iy < minY) minY = iy;
            if (iy > maxY) maxY = iy;

            float tx = lv.Ux[i], ty = lv.Uy[i];
            r.Ux[k] = tx * cos - ty * sin;
            r.Uy[k] = tx * sin + ty * cos;
        }
        r.MinX = minX; r.MaxX = maxX; r.MinY = minY; r.MaxY = maxY;
        if (sortByOffset && n > 1) SortByOffset(r);
    }

    /// <summary>
    /// 把包络按采样偏移（行优先）重排。
    ///
    /// 模板点原本按梯度幅值从强到弱排序（对提前终止有利），但打分时是按 <c>Off[i]</c>
    /// 去图里 gather，幅值序在图上等于随机跳 —— 每个点基本都是一次新的 cache miss。
    /// 改成按偏移排序后，连续几十个点落在同一条扫描线的相邻位置，硬件预取能接上，
    /// 一次读进来的那条 cache line 供十几个点复用。
    /// 点集完全不变，分数是同一个表达式，只是求和顺序变了（浮点求和顺序差异 &lt;1e-6）。
    /// </summary>
    private static void SortByOffset(Rot r)
    {
        int n = r.N;
        var keys = new int[n];
        var idx = new int[n];
        for (int i = 0; i < n; i++) { keys[i] = r.Off[i]; idx[i] = i; }
        Array.Sort(keys, idx);

        var tIx = new int[n]; var tIy = new int[n]; var tOff = new int[n];
        var tUx = new float[n]; var tUy = new float[n];
        var tFx = new float[n]; var tFy = new float[n];
        for (int i = 0; i < n; i++)
        {
            int s = idx[i];
            tIx[i] = r.Ix[s]; tIy[i] = r.Iy[s]; tOff[i] = keys[i];
            tUx[i] = r.Ux[s]; tUy[i] = r.Uy[s];
            tFx[i] = r.Fx[s]; tFy[i] = r.Fy[s];
        }
        Array.Copy(tIx, r.Ix, n); Array.Copy(tIy, r.Iy, n); Array.Copy(tOff, r.Off, n);
        Array.Copy(tUx, r.Ux, n); Array.Copy(tUy, r.Uy, n);
        Array.Copy(tFx, r.Fx, n); Array.Copy(tFy, r.Fy, n);
    }

    /// <summary>
    /// 在搜索图上做一次匹配（返回 null 表示一个候选都没有）。
    ///
    /// <b>一个实例同一时刻只能被一个线程调用。</b>内部持有搜索图金字塔缓冲（5MP 图约 40MB）
    /// 与阈值表缓存，都是实例级可变状态，并发进来不是"结果不准"而是直接崩：
    /// 实测 4 线程同调同一实例会抛
    /// "Operations that change non-concurrent collections must have exclusive access"
    /// （阈值表是普通 Dictionary）。所以这里加锁 —— 不是为了并发提速，是为了让
    /// **误用变成排队而不是崩溃**。要真并发就给每个线程一个自己的实例
    /// （每个实例 40MB，5MP 场景别开太多）。
    /// </summary>
    public MatchResult? Match(byte[] gray, int w, int h)
    {
        lock (_matchLock) return MatchCore(gray, w, h);
    }

    private readonly object _matchLock = new();

    /// <summary>单次搜索允许的最大角度样本数。超过就放大步长，避免"参数填错 = 卡死产线"。</summary>
    private const int MaxAngleSamples = 4096;

    /// <summary>
    /// 角度步长归一：0 / 负数 / NaN / Infinity 一律退回默认 6°。
    ///
    /// 这不是"参数洁癖"：`for (a = start; a &lt; end; a += step)` 在 step 为 0 或负数时
    /// <b>永远不会退出</b>。现场在属性面板把"角度步长"填个 0（或手滑输成负数），
    /// 整个软件就卡死在那，只能杀进程 —— 实测确认（CoarseAngleStep=0 / -6 都会挂）。
    /// </summary>
    private double AngleStepSafe()
    {
        double s = Opt.CoarseAngleStep;
        if (double.IsNaN(s) || double.IsInfinity(s) || s <= 1e-6) return 6;
        return Math.Min(s, 180);
    }

    private MatchResult? Abort(Stopwatch sw, string why)
    {
        sw.Stop();
        TotalMs = sw.Elapsed.TotalMilliseconds;
        LastError = why;
        return null;
    }

    /// <summary>
    /// 把外部能改到的参数收敛到合法区间。
    ///
    /// <para>
    /// 属性面板、模板 JSON、脚本都能随手填 0 或负数，而这些值会直接进
    /// <c>new List&lt;Cand&gt;(capacity)</c>、数组长度和循环次数：
    /// <c>MaxCandidates=-3</c> 会抛 <c>ArgumentOutOfRangeException</c>（实测复现），
    /// <c>CoarseKeep=0</c> 会被 NMS 清空候选，<c>RefineSamples=0</c> 会除零。
    /// 这类异常从 <c>Match</c> 抛到节点外层后，节点走 catch 分支输出原图，
    /// 现场只看到"偶尔找不到目标 + 日志里一条异常"，根本查不出是参数被填坏了。
    /// </para>
    /// <para>
    /// 原则：只把**非法值**修成最接近的默认值，合法配置一律原样保留 ——
    /// 精度红线上的那几个默认值（RefineWindow=2、CoarsePointDiv=1、MinAngleStep=0.5 等）不受影响。
    /// 每帧调用一次，全是比较，开销可忽略。
    /// </para>
    /// </summary>
    private void ClampOptions()
    {
        var o = Opt;

        // 分数类：NaN 会让所有比较恒为 false（等于永不通过），必须回默认值
        o.MinScore = ClampScore(o.MinScore, 0.70f);
        o.CoarseMinRatio = ClampScore(o.CoarseMinRatio, 0.45f);
        o.Greediness = ClampScore(o.Greediness, 0.90f);
        o.CoarseGreediness = ClampScore(o.CoarseGreediness, 0.98f);
        o.RefineGreediness = ClampScore(o.RefineGreediness, 0.98f);

        // 角度
        if (double.IsNaN(o.AngleStart) || double.IsInfinity(o.AngleStart)) o.AngleStart = -180;
        if (double.IsNaN(o.AngleExtent) || double.IsInfinity(o.AngleExtent)) o.AngleExtent = 360;
        if (o.MinAngleStep <= 1e-6 || o.MinAngleStep > 180) o.MinAngleStep = 0.5;
        // CoarseAngleStep 由 AngleStepSafe() 兜底，这里不动它的合法值

        // 计数类：<=0 会抛异常或让候选为空
        if (o.MaxCandidates <= 0) o.MaxCandidates = 6; else if (o.MaxCandidates > 256) o.MaxCandidates = 256;
        if (o.CoarseKeep <= 0) o.CoarseKeep = 16; else if (o.CoarseKeep > 4096) o.CoarseKeep = 4096;
        if (o.TopKPerAngle <= 0) o.TopKPerAngle = 6; else if (o.TopKPerAngle > 256) o.TopKPerAngle = 256;
        if (o.CoarseStride <= 0) o.CoarseStride = 2; else if (o.CoarseStride > 32) o.CoarseStride = 32;
        if (o.CoarsePointDiv <= 0) o.CoarsePointDiv = 1; else if (o.CoarsePointDiv > 64) o.CoarsePointDiv = 64;
        if (o.RefineSamples <= 0) o.RefineSamples = 5; else if (o.RefineSamples > 16) o.RefineSamples = 16;
        if (o.RefineWindow < 0) o.RefineWindow = 0; else if (o.RefineWindow > 8) o.RefineWindow = 8;
        if (o.CoarseSmoothRadius < 0) o.CoarseSmoothRadius = 0; else if (o.CoarseSmoothRadius > 8) o.CoarseSmoothRadius = 8;
        if (o.CoarseChunk <= 0) o.CoarseChunk = 1; else if (o.CoarseChunk > 64) o.CoarseChunk = 64;
        if (o.MaxLevels < 0) o.MaxLevels = 0;
        if (o.InputDownscale < 1) o.InputDownscale = 1; else if (o.InputDownscale > 16) o.InputDownscale = 16;

        // 边缘阈值：NaN/Inf 会让 gate 变 NaN，之后每个点的幅值比较都为 false → 整图当成没边缘，
        // 表现为"什么都没改，突然全图找不到"。
        if (float.IsNaN(o.EdgeThreshold) || float.IsInfinity(o.EdgeThreshold) || o.EdgeThreshold < 0)
            o.EdgeThreshold = 40f;
        else if (o.EdgeThreshold > 1e6f) o.EdgeThreshold = 1e6f;
    }

    private static float ClampScore(float v, float def)
        => float.IsNaN(v) ? def : (v < 0f ? 0f : (v > 1f ? 1f : v));

    private MatchResult? MatchCore(byte[] gray, int w, int h)
    {
        var swTotal = Stopwatch.StartNew();        Interlocked.Exchange(ref _gradTicks, 0);
        CoarseMs = 0; RefineMs = 0; SubpixelMs = 0; BuildMs = 0;
        DiagLvTop = 0; DiagTopPoints = 0; DiagCoarseRaw = 0; DiagCoarseKept = 0;
        LastError = null;
        ClampOptions();

        // ---- 输入防御：工业现场上游可能给空图、给尺寸对不上的缓冲（ROI 视图、16 位图、
        //      上一次的残留 Mat）。这些以前会以 NRE / IndexOutOfRange 抛到节点外层，
        //      节点 catch 住之后整条检测链就断在这一步。统一在这里挡成"没找到"。
        if (gray is null || gray.Length == 0) return Abort(swTotal, "输入图为空");
        if (w <= 0 || h <= 0) return Abort(swTotal, $"输入尺寸非法 {w}x{h}");
        if ((long)w * h > gray.Length) return Abort(swTotal, $"缓冲长度不足（{gray.Length} < {w}x{h}）");
        if (Template is null || Template.Levels.Count == 0) return Abort(swTotal, "模板没有金字塔层");
        if (Template.Levels[0].Count <= 0) return Abort(swTotal, "模板没有边缘点（检查边缘阈值/模板区域）");

        // ---- 输入降采样：搜索图缩 ds 倍，对应的模板层数也要整体下移 shift 层 ----
        //
        // shift 不能超过「模板已建层数 - 1」：模板只有 3 层时再降 8 倍，就不存在可用的
        // 模板层了（原来会 Template.Levels[3] 越界，直接把节点打崩）。
        // 现场把 InputDownscale 调到 8 就崩，就是这条。超了就退到能支持的最大倍数。
        int maxShift = Math.Max(0, Template.Levels.Count - 1);
        int ds = Math.Max(1, Opt.InputDownscale);
        int shift = (int)Math.Round(Math.Log2(ds));
        if (shift > maxShift) shift = maxShift;
        if (shift < 0) shift = 0;
        ds = 1 << shift;
        if (shift < (int)Math.Round(Math.Log2(Math.Max(1, Opt.InputDownscale))))
            LastWarning = $"降采样 {Opt.InputDownscale} 倍超出模板层数，已退回 {ds} 倍";
        byte[] workGray = gray;
        int ww = w, hh = h;
        for (int i = 0; i < shift; i++)
            workGray = ImgProc.Downsample2(workGray, ww, hh, out ww, out hh);

        // ---- 金字塔层数：受模板层数、搜索图尺寸、用户上限共同约束 ----
        int maxByTpl = Template.Levels.Count - 1 - shift;
        if (maxByTpl < 0) maxByTpl = 0;
        int lvTop = maxByTpl;
        if (Opt.MaxLevels > 0) lvTop = Math.Min(lvTop, Opt.MaxLevels - 1);
        while (lvTop > 0 &&
               ((ww >> lvTop) < 16 || (hh >> lvTop) < 16 ||
                (Template.RoiW >> (lvTop + shift)) < 8 || (Template.RoiH >> (lvTop + shift)) < 8))
            lvTop--;

        var swPre = Stopwatch.StartNew();
        // 同一相机连续给同尺寸帧时复用金字塔缓冲区，省掉每帧几十 MB 的分配
        if (_pyrCache is null || _pyrCache.Levels.Count != lvTop + 1 || !_pyrCache.Reuse(workGray, ww, hh))
            _pyrCache = GrayPyramid.Build(workGray, ww, hh, lvTop + 1);
        var pyr = _pyrCache;
        BuildMs = swPre.Elapsed.TotalMilliseconds;
        float gate = Math.Max(3f, Opt.EdgeThreshold * 0.5f);

        var swSearch = Stopwatch.StartNew();

        // ---- 最粗层：全图 × 全角度（角度并行） ----
        // 粗层是隔点采样的，采到的未必正好是峰顶，分数会比真值低一截。
        // 这里放宽一档收候选，真判定留给第 0 层的最终分数（见下方 Found 判定）。
        float coarseMin = Math.Max(0.2f, Opt.MinScore * Opt.CoarseMinRatio);
        int strideTop = Math.Max(1, Opt.CoarseStride);

        var topTpl = Template.Levels[lvTop + shift];
        var topImg = pyr.Levels[lvTop];
        DiagLvTop = lvTop; DiagTopPoints = topTpl.Count;
        double gCoarse = Opt.CoarseGreediness > 0 ? Opt.CoarseGreediness : Opt.Greediness;
        int pdiv = Math.Max(1, Opt.CoarsePointDiv);
        int topN = pdiv == 1 ? topTpl.Count : (topTpl.Count + pdiv - 1) / pdiv;
        var thrTop = GetThresholds(topN, coarseMin, gCoarse);

        var angles = new List<double>();
        double step = AngleStepSafe();

        double aStart = Opt.AngleStart;
        if (double.IsNaN(aStart) || double.IsInfinity(aStart)) aStart = 0;
        double aExtent = Opt.AngleExtent;
        if (double.IsNaN(aExtent) || double.IsInfinity(aExtent)) aExtent = 0;

        // 角度总数封顶：1e6 度的搜索范围 = 16 万个角度，跑完要几分钟，等于把产线卡死。
        // 超限时按上限放大步长 —— 保住覆盖范围，牺牲角度分辨率（并记进 LastWarning）。
        if (aExtent > 0 && step > 0)
        {
            double est = aExtent / step;
            if (est > MaxAngleSamples)
            {
                step = aExtent / MaxAngleSamples;
                LastWarning = $"角度样本 {est:F0} 超过上限 {MaxAngleSamples}，步长放宽到 {step:F3}°";
            }
        }
        for (double a = aStart; a < aStart + aExtent - 1e-9; a += step)
        {
            angles.Add(a);
            if (angles.Count > MaxAngleSamples) break;   // 双保险：浮点累加异常时也不会无限加
        }

        var merged = new List<Cand>();
        var swCoarse = Stopwatch.StartNew();
        if (topTpl.Count > 0 && angles.Count > 0)
        {
            // 最粗层只有原图的 1/64，整层算也不贵，而且粗扫要全图走一遍。
            // 走 Multi 版本（不是 Ensure）：整层 tile 数够多，这里值得并行；
            // 而 Ensure 的单矩形走串行，是因为细化阶段每个候选只有十几个 tile，并行反而更慢。
            _rectBuf.Clear();
            _rectBuf.Add((0, 0, topImg.W, topImg.H));
            EnsureMulti(topImg, _rectBuf, gate);
            // 平滑半径封顶：BoxR 是 O(N·r)，r=100 时等于把整层抄 100 遍（实测 1.0s）。
            if (Opt.CoarseSmooth) topImg.SmoothGradient(Math.Min(8, Math.Max(0, Opt.CoarseSmoothRadius)));

            // 动态分区（Partitioner.Create 双参版）：各角度耗时差异很大（提前终止命中率不同），
            // 静态按线程数切块会让某个线程领到几个慢角度后变成尾部瓶颈。
            // 分块大小必须显式给：三参版默认的「由小到大加倍」切法在 60 个角度时
            // 会切出 1,1,2,2,4,8,16,32 这种尾巴极长的块，最后一个线程要独自跑 32 个角度。
            int chunk = Opt.CoarseChunk <= 0 ? 1 : Opt.CoarseChunk;
            Parallel.ForEach(Partitioner.Create(0, angles.Count, chunk), Par.Opt,
                () => new List<Cand>(32),
                (range, _, list) =>
                {
                    var rot = TlsRot();
                    for (int ai = range.Item1; ai < range.Item2; ai++)
                    {
                        // 榜单必须「每个角度一份」，而且当场就交出去。
                        // Parallel.ForEach 的 localInit/localFinally 是按**线程**调用的，一个线程
                        // 会连续领到好几个角度；若让它们共用同一个 top-K 列表，后面的角度会把
                        // 前面角度的候选挤掉（每个角度都按 TopKPerAngle 截断，越攒越偏）。
                        // 结果是粗层候选随线程调度变化 —— 同一帧跑两次留下的候选都不一样。
                        list.Clear();
                        Prepare(rot, topTpl, angles[ai], topImg.W, pdiv, Opt.CoarseSortByOffset);
                        ScanWindow(topImg, rot, thrTop, 0, 0, topImg.W, topImg.H,
                                   angles[ai], lvTop, list, Math.Clamp(Opt.TopKPerAngle, 0, 64), coarseMin, strideTop);
                        if (list.Count > 0) lock (merged) merged.AddRange(list);
                    }
                    return list;
                },
                _ => { });
        }

        swCoarse.Stop();
        CoarseMs = swCoarse.Elapsed.TotalMilliseconds;

        int radiusTop = Math.Max(2, (int)(Math.Min(topTpl.W, topTpl.H) * 0.25 / strideTop));
        // 候选数封顶：MaxCandidates 是可配置项，填 10000 会让细化阶段真的去细化 1 万个候选
        // （粗层候选够多时就是几秒）。上限 128 对单目标/少目标场景已经完全够用。
        int keepTop = Math.Clamp(Math.Max(Opt.MaxCandidates, Opt.CoarseKeep), 1, 128);
        DiagCoarseRaw = merged.Count;
        var kept = Nms(merged, radiusTop, keepTop);
        DiagCoarseKept = kept.Count;

        // ---- 由粗到精：位置 ±2、角度步长减半 ----
        var swRefine = Stopwatch.StartNew();
        double angStep = step;
        var next = new List<Cand>(Opt.MaxCandidates * 8);
        for (int lv = lvTop - 1; lv >= 0; lv--)
        {
            var img = pyr.Levels[lv];
            var tlv = Template.Levels[lv + shift];
            if (tlv.Count == 0) break;
            double gRefine = Opt.RefineGreediness > 0 ? Opt.RefineGreediness : Opt.Greediness;
            var thr = GetThresholds(tlv.Count, coarseMin, gRefine);

            // 角度步长逐层减半，但不再细于 MinAngleStep：减到 1° 时误差已 ≤0.5°，
            // 满足 ±1° 指标，再往下每层要多试角度，纯属浪费。
            bool splitAngle = angStep / 2.0 >= Opt.MinAngleStep - 1e-9;
            double nextStep = splitAngle ? angStep / 2.0 : angStep;
            // 角度采样必须比「理论上够用」的范围更宽 —— 这是实测结论，不是保守。
            // 理论上上一层已经把角度定到 ±angStep/2，本层按新步长采 3 个点就够；
            // 但粗层的分数面在角度方向是窄峰，实测按「理论够用」的 3 点采样时，
            // 000/2/3/First 四张图各掉 1~3 例、009 掉 6 例（细线模板的角度误差会累积）。
            // 所以用 {0, ±新步长, ±步长} 五个样本：既有细间距，也保留宽覆盖兜住漂移。
            double[] das;
            if (!splitAngle) das = new[] { 0.0 };
            else if (Opt.RefineSamples >= 5) das = new[] { -angStep, -nextStep, 0.0, nextStep, angStep };
            else das = new[] { -angStep, 0.0, angStep };

            next.Clear();
            // 门限切换必须在并行区外面做：否则各线程一边清「已算」标记一边算，
            // 会把别人刚算好的块又标成未完成（结果不会错，但会重复卷积好几遍）。
            img.PrepareGate(gate);

            // ① 先把这批候选要用的梯度算完（必须在并行区外），然后 ② 并行打分。
            //
            // 为什么不能"每个候选各 Ensure 一次、各打分一次"（最早的写法）：
            // 一次 Match 里就是 16×层数 ≈ 64 次独立的 Parallel fork/join，调度开销远大于计算本身，
            // 实测 L0 层 16 个 208×208 邻域要 40ms，而**整层 5M 像素只要 5ms**；
            // 同一张图会在 2.2ms 和 10.7ms 之间整个进程级跳变（取决于线程池当时有没有空闲 worker）。
            //
            // 为什么要分批而不是一次算完 16 个：梯度数组是 float[w*h]×2，5MP 图 40MB。
            // 候选聚在一起时 16 个邻域的工作集只有几 MB，放得进 L3；候选散开时（000.bmp 的
            // 16 个候选分布在画面各处）工作集能到 25MB 以上，先全算完再打分就是全部 cache miss，
            // 细化从 2ms 涨到 6.6ms。分 8 个一批既能保住局部性，fork/join 也只有 2 次。
            const int batch = 8;
            var rotPre = TlsRot();
            int radius = Math.Max(2, (int)(Math.Min(tlv.W, tlv.H) * 0.25));
            int keepThis = Math.Clamp(Math.Max(Opt.MaxCandidates, keepTop >> Math.Max(0, lvTop - lv)), 1, 128);
            int pr = Math.Clamp(Opt.RefineWindow, 0, 32);

            for (int b0 = 0; b0 < kept.Count; b0 += batch)
            {
                int b1 = Math.Min(kept.Count, b0 + batch);

                _rectBuf.Clear();
                for (int i = b0; i < b1; i++)
                {
                    var cand = kept[i];
                    int cbx = cand.X * 2, cby = cand.Y * 2;
                    int ex0 = int.MaxValue, ey0 = int.MaxValue, ex1 = int.MinValue, ey1 = int.MinValue;
                    foreach (double da in das)
                    {
                        Prepare(rotPre, tlv, cand.Angle + da, img.W);
                        if (rotPre.MinX < ex0) ex0 = rotPre.MinX;
                        if (rotPre.MinY < ey0) ey0 = rotPre.MinY;
                        if (rotPre.MaxX > ex1) ex1 = rotPre.MaxX;
                        if (rotPre.MaxY > ey1) ey1 = rotPre.MaxY;
                    }
                    // 扫描窗口 ±RefineWindow，卷积还要 1 圈邻居 → 各边留 4 的余量
                    _rectBuf.Add((cbx - 4 + ex0, cby - 4 + ey0, cbx + 5 + ex1, cby + 5 + ey1));
                }
                EnsureMulti(img, _rectBuf, gate);

                // 各候选互不影响（位置都是候选自己的，输出列表是线程本地的），所以按候选并行。
                // 单个候选的 5 角度 × 25 位置必须串行，但 8 个候选摊到 8 个核上就是白拿的 5~8 倍。
                var nextLock = new object();
                Parallel.For(b0, b1, Par.Opt,
                    () => new List<Cand>(8),
                    (idx, _, local) =>
                    {
                        var c = kept[idx];
                        var rot = TlsRot();
                        // 每个候选单独留名次：共用一个 top-K 列表时，分数高的干扰位置
                        // 会把分数低但正确的候选挤出榜外（实测 009.bmp -60° 因此整个目标丢失）。
                        local.Clear();
                        int bx = c.X * 2, by = c.Y * 2;

                        // 位置细化：扫 ±RefineWindow 的方窗（默认 5×5 = 25 个位置）。
                        // 必须一次扫满，而且每一层都要 ±2：
                        //   · 不能"先 3×3、最优点贴边再外扩"—— 那是贪心局部搜索，分数面有噪声时
                        //     最优点会停在中心格，永远看不到 ±2 那一圈的真峰（实测漏检翻倍）；
                        //   · 也不能"第一层 ±2、往下 ±1"（理论上够，因为上一层的整数位置换算到
                        //     这一层是偶数格点）—— 实测 000.bmp 丢 5/72、First.jpg 错 5/72。
                        //     原因是 NMS 保留下来的候选未必是该层的最优，位置误差会超过 1 格。
                        foreach (double da in das)
                        {
                            double a = c.Angle + da;
                            Prepare(rot, tlv, a, img.W);
                            ScanWindow(img, rot, thr, bx - pr, by - pr, bx + pr + 1, by + pr + 1,
                                       a, lv, local, 2, 0.0);
                        }
                        // 结果必须在**每次迭代结束时**就交给 next，不能留在 local 里等 localFinally：
                        // Parallel 的 localFinally 是「每个分区」调用一次，一个分区会连续处理
                        // 好几个候选，下一次迭代开头的 local.Clear() 会把上一个候选的结果直接清掉。
                        // （踩过：改成并行后细化结果丢了一大半，模板自匹配从 1.000 掉到 0.68、位置偏 400px。）
                        if (local.Count > 0) lock (nextLock) next.AddRange(local);
                        return local;
                    },
                    _ => { });
            }

            kept = Nms(next, radius, keepThis);
            if (kept.Count == 0) break;
            angStep = splitAngle ? nextStep : angStep;
        }

        swRefine.Stop();
        RefineMs = swRefine.Elapsed.TotalMilliseconds;
        swSearch.Stop();

        if (kept.Count == 0)
        {
            swTotal.Stop();
            TotalMs = swTotal.Elapsed.TotalMilliseconds;
            return null;
        }

        var best = kept[0];
        double finalAngle = best.Angle;
        float fx = best.X, fy = best.Y;
        float score = (float)best.Score;

        // ---- 亚像素：在连续（双线性插值）分数面上做抛物线拟合 ----
        if (Opt.Subpixel && lvTop >= 1)
        {
            var swSub = Stopwatch.StartNew();
            var img0 = pyr.Levels[0];
            var t0 = Template.Levels[shift];
            var rot = TlsRot();

            // 角度插值要用 finalAngle±fin 两个「没在细化里试过」的角度，它们的采样包络可能
            // 比细化时保证过的区域更外扩（层数少时 fin 能到几度，边缘点外移几十像素），
            // 必须先按这几个角度的包络补算梯度，否则会读到上一帧的陈旧值。
            double fin = Math.Max(angStep * 0.5, 0.05);
            int ex0 = int.MaxValue, ey0 = int.MaxValue, ex1 = int.MinValue, ey1 = int.MinValue;
            foreach (double a in new[] { finalAngle - fin, finalAngle, finalAngle + fin })
            {
                Prepare(rot, t0, a, img0.W);
                if (rot.MinX < ex0) ex0 = rot.MinX;
                if (rot.MinY < ey0) ey0 = rot.MinY;
                if (rot.MaxX > ex1) ex1 = rot.MaxX;
                if (rot.MaxY > ey1) ey1 = rot.MaxY;
            }
            Ensure(img0, best.X - 4 + ex0, best.Y - 4 + ey0, best.X + 5 + ex1, best.Y + 5 + ey1, gate);

            Polish(img0, t0, rot, ref fx, ref fy, ref finalAngle, ref score, fin);
            SubpixelMs = swSub.Elapsed.TotalMilliseconds;
        }

        swTotal.Stop();
        TotalMs = swTotal.Elapsed.TotalMilliseconds;

        return new MatchResult
        {
            Found = score >= Opt.MinScore,
            X = fx * ds,
            Y = fy * ds,
            AngleDeg = (float)finalAngle,
            Score = score,
            Width = Template.RoiW,
            Height = Template.RoiH,
            SearchMs = swSearch.Elapsed.TotalMilliseconds,
            PreprocessMs = BuildMs,
            Levels = lvTop + 1,
            TemplatePoints = Template.Levels[0].Count,
            SubpixelMs = SubpixelMs,
            TotalMs = TotalMs,
        };
    }

    /// <summary>
    /// 末级亚像素：位置 (fx,fy) 与角度三个维度交替做三点抛物线拟合。
    /// 分数在连续坐标上取（梯度按双线性插值采样），因此能得到 0.05px 级的位置/角度；
    /// 而在整数分数面上拟合时，峰被 1px 量化噪声主导，偏 0.5px 很常见。
    /// </summary>
    private void Polish(GrayPyramid.Level img, EdgeTemplate.TplLevel t0, Rot rot,
                        ref float fx, ref float fy, ref double angle, ref float score, double fin)
    {
        // 三点抛物线在「真实峰比抛物线更窄」时会算反（实测 0.8px 越修越偏），
        // 所以这里用几何收缩的爬山：步长 h 逐轮减半，某个方向确实更高才走，
        // 位置与角度交替推进以处理「角度偏一点 → 位置峰也跟着偏」的耦合。
        double h = 1.0;
        double ha = Math.Max(fin, 0.2);
        float best = score;
        Prepare(rot, t0, angle, img.W);
        float c0 = ScoreFrac(img, rot, fx, fy);
        if (c0 > best) best = c0;

        for (int scale = 0; scale < 5; scale++)
        {
            // --- x ---
            float sm = ScoreFrac(img, rot, fx - (float)h, fy);
            float sp = ScoreFrac(img, rot, fx + (float)h, fy);
            if (sm > c0 || sp > c0)
            {
                if (sp >= sm) { fx += (float)h; c0 = sp; } else { fx -= (float)h; c0 = sm; }
                if (c0 > best) best = c0;
            }

            // --- y ---
            sm = ScoreFrac(img, rot, fx, fy - (float)h);
            sp = ScoreFrac(img, rot, fx, fy + (float)h);
            if (sm > c0 || sp > c0)
            {
                if (sp >= sm) { fy += (float)h; c0 = sp; } else { fy -= (float)h; c0 = sm; }
                if (c0 > best) best = c0;
            }

            // --- 角度（重算包络，浮点偏移随之更新）---
            Prepare(rot, t0, angle - ha, img.W);
            float am = ScoreFrac(img, rot, fx, fy);
            Prepare(rot, t0, angle + ha, img.W);
            float ap = ScoreFrac(img, rot, fx, fy);
            if (am > c0 || ap > c0)
            {
                if (ap >= am) { angle += ha; c0 = ap; } else { angle -= ha; c0 = am; }
                if (c0 > best) best = c0;
            }
            // 无论角度是否改变，包络都必须回到「当前角度」，
            // 否则下一轮的位置打分用的是 ±ha 那个角度的模板（实测会跑飞几百像素）
            Prepare(rot, t0, angle, img.W);

            h *= 0.5;
            ha *= 0.5;
            if (h < 0.02 && ha < 0.02) break;
        }

        score = best;
    }

    private static double PeakOffset(float sm, float s0, float sp)
    {
        double den = sm - 2.0 * s0 + sp;
        if (Math.Abs(den) < 1e-9) return 0;
        double off = 0.5 * (sm - sp) / den;
        return Math.Clamp(off, -1.0, 1.0);
    }

    /// <summary>连续坐标打分：梯度按双线性插值取样，模板偏移用浮点（不再取整）。</summary>
    private static unsafe float ScoreFrac(GrayPyramid.Level img, Rot r, float cx, float cy)
    {
        int n = r.N;
        if (n <= 0) return 0;
        int W = img.W, H = img.H;
        float maxX = W - 1.001f, maxY = H - 1.001f;
        double sum = 0;

        fixed (float* pUx = img.PX) fixed (float* pUy = img.PY)
        fixed (float* pFx = r.Fx) fixed (float* pFy = r.Fy)
        fixed (float* pTUx = r.Ux) fixed (float* pTUy = r.Uy)
        {
            for (int m = 0; m < n; m++)
            {
                float sx = cx + pFx[m];
                float sy = cy + pFy[m];
                if (sx < 0 || sy < 0 || sx > maxX || sy > maxY) continue;
                int ix = (int)sx, iy = (int)sy;
                float ax = sx - ix, ay = sy - iy;
                int i00 = iy * W + ix;
                float w10 = ax * (1 - ay);
                float w01 = (1 - ax) * ay;
                float w00 = (1 - ax) - w01;
                float w11 = ax - w10;
                float ux = w00 * pUx[i00] + w10 * pUx[i00 + 1] + w01 * pUx[i00 + W] + w11 * pUx[i00 + W + 1];
                float uy = w00 * pUy[i00] + w10 * pUy[i00 + 1] + w01 * pUy[i00 + W] + w11 * pUy[i00 + W + 1];
                sum += pTUx[m] * ux + pTUy[m] * uy;
            }
        }
        return (float)(sum / n);
    }

    /// <summary>
    /// 在指定矩形区域内逐位置打分，保留分数最高的 topK 个候选。
    ///
    /// 两条路径共用同一套「双累加器 + 每两点查一次终止阈值」的内核：
    ///   · 快路径：位置完全落在模板包围盒内 → 内层没有越界判断，每点只剩一次加法；
    ///   · 慢路径：贴着图像边缘的窄带 → 保留逐点越界判断（越界点贡献 0，与参考实现一致）。
    /// 双累加器是为了打断 `sum +=` 的串行依赖链（浮点加法延迟 4 周期，单累加器时每点至少 4 周期）。
    /// </summary>
    private static unsafe void ScanWindow(GrayPyramid.Level img, Rot r, float[] thr,
                                          int x0, int y0, int x1, int y1,
                                          double angle, int level,
                                          List<Cand> outList, int topK, double minScore, int stride = 1)
    {
        int n = r.N;
        if (n <= 0) return;
        x0 = Math.Max(0, x0); y0 = Math.Max(0, y0);
        x1 = Math.Min(img.W, x1); y1 = Math.Min(img.H, y1);
        if (x0 >= x1 || y0 >= y1) return;

        int W = img.W, H = img.H;

        // 位置 + 整数偏移必然落在图内的范围
        int fx0 = Math.Max(x0, -r.MinX), fx1 = Math.Min(x1, W - r.MaxX);
        int fy0 = Math.Max(y0, -r.MinY), fy1 = Math.Min(y1, H - r.MaxY);

        fixed (float* pUx = img.PX) fixed (float* pUy = img.PY)
        fixed (int* pOff = r.Off) fixed (int* pIx = r.Ix) fixed (int* pIy = r.Iy)
        fixed (float* pTUx = r.Ux) fixed (float* pTUy = r.Uy)
        fixed (float* pThr = thr)
        {
            for (int y = y0; y < y1; y += stride)
            {
                int rowBase = y * W;
                bool fastRow = y >= fy0 && y < fy1;

                // 三段：左慢带 / 中间快区 / 右慢带；非快行只跑一段慢带
                int a0 = x0, a1 = fastRow ? Math.Min(x1, fx0) : x1;
                int b0 = fastRow ? Math.Max(x0, fx0) : 0, b1 = fastRow ? Math.Min(x1, fx1) : 0;
                int c0 = fastRow ? Math.Max(x0, fx1) : 0, c1 = fastRow ? x1 : 0;

                for (int x = a0; x < a1; x += stride)
                {
                    float s = EvalSlow(pUx, pUy, pIx, pIy, pTUx, pTUy, pThr, n, W, H, y, x);
                    if (s >= minScore * n) InsertTop(outList, new Cand((double)s / n, x, y, angle, level), topK);
                }
                for (int x = b0; x < b1; x += stride)
                {
                    int b = rowBase + x;
                    float s = EvalFast(pUx, pUy, pOff, pTUx, pTUy, pThr, n, b);
                    if (s >= minScore * n) InsertTop(outList, new Cand((double)s / n, x, y, angle, level), topK);
                }
                for (int x = c0; x < c1; x += stride)
                {
                    float s = EvalSlow(pUx, pUy, pIx, pIy, pTUx, pTUy, pThr, n, W, H, y, x);
                    if (s >= minScore * n) InsertTop(outList, new Cand((double)s / n, x, y, angle, level), topK);
                }
            }
        }
    }

    /// <summary>快路径：整块模板必定在图内，逐点无越界判断。返回负无穷表示被提前终止。</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static unsafe float EvalFast(float* pUx, float* pUy, int* pOff,
                                         float* pTUx, float* pTUy, float* pThr, int n, int b)
    {
        float a0 = 0, a1 = 0;
        int m = 0;
        int even = n & ~1;
        for (; m < even; m += 2)
        {
            int o0 = pOff[m];
            int o1 = pOff[m + 1];
            a0 += pTUx[m] * pUx[b + o0] + pTUy[m] * pUy[b + o0];
            a1 += pTUx[m + 1] * pUx[b + o1] + pTUy[m + 1] * pUy[b + o1];
            if (a0 + a1 < pThr[m + 1]) return float.NegativeInfinity;
        }
        if (m < n)
        {
            int o0 = pOff[m];
            a0 += pTUx[m] * pUx[b + o0] + pTUy[m] * pUy[b + o0];
            if (a0 + a1 < pThr[m]) return float.NegativeInfinity;
        }
        return a0 + a1;
    }

    /// <summary>慢路径：逐点做越界判断（越界点贡献 0，仍计入分母）。</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static unsafe float EvalSlow(float* pUx, float* pUy, int* pIx, int* pIy,
                                         float* pTUx, float* pTUy, float* pThr, int n,
                                         int W, int H, int y, int x)
    {
        float a0 = 0, a1 = 0;
        int m = 0;
        int even = n & ~1;
        for (; m < even; m += 2)
        {
            int px0 = x + pIx[m], py0 = y + pIy[m];
            if ((uint)px0 < (uint)W && (uint)py0 < (uint)H)
            {
                int i0 = py0 * W + px0;
                a0 += pTUx[m] * pUx[i0] + pTUy[m] * pUy[i0];
            }
            int px1 = x + pIx[m + 1], py1 = y + pIy[m + 1];
            if ((uint)px1 < (uint)W && (uint)py1 < (uint)H)
            {
                int i1 = py1 * W + px1;
                a1 += pTUx[m + 1] * pUx[i1] + pTUy[m + 1] * pUy[i1];
            }
            if (a0 + a1 < pThr[m + 1]) return float.NegativeInfinity;
        }
        if (m < n)
        {
            int px0 = x + pIx[m], py0 = y + pIy[m];
            if ((uint)px0 < (uint)W && (uint)py0 < (uint)H)
            {
                int i0 = py0 * W + px0;
                a0 += pTUx[m] * pUx[i0] + pTUy[m] * pUy[i0];
            }
            if (a0 + a1 < pThr[m]) return float.NegativeInfinity;
        }
        return a0 + a1;
    }

    /// <summary>插入有序前 topK（小列表线性插入，比每次 Sort 便宜）。</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void InsertTop(List<Cand> list, Cand c, int topK)
    {
        if (topK <= 0) return;
        int i;
        if (list.Count < topK)
        {
            list.Add(c);
            i = list.Count - 1;
        }
        else
        {
            if (c.Score <= list[^1].Score) return;
            i = topK - 1;
        }
        for (; i > 0 && list[i - 1].Score < c.Score; i--) list[i] = list[i - 1];
        list[i] = c;
    }

    /// <summary>
    /// 非极大值抑制：同一位置上只留分数最高的那个（角度不再参与判定）。
    /// 角度不参与是因为「同一位置的不同角度」本身就是同一个目标，占掉候选名额会把
    /// 真正的第 2、第 3 个候选位置挤掉；角度由后续逐层细化来找，不需要粗层重复保留。
    /// </summary>
    private static List<Cand> Nms(List<Cand> src, int radius, int maxKeep)
    {
        if (src.Count == 0) return new List<Cand>();
        // 排序必须「全序」，不能只按分数：List.Sort 是不稳定排序，分数相同的一批候选
        // 谁先谁后取决于它们进入列表的顺序，而列表是多个线程并发填充的 —— 于是同一帧
        // 同样的图，两次运行可能留下不同的候选、给出不同的结果（实测 3.jpg 每跑一次
        // 失败的角度都不一样）。工业设备要求「同一输入必须同一输出」，所以补上
        // 位置/角度作为次序键，把排序变成与输入顺序无关的全序。
        src.Sort(CompareCand);
        var res = new List<Cand>(Math.Min(maxKeep, src.Count));
        foreach (var c in src)
        {
            bool dup = false;
            for (int k = 0; k < res.Count; k++)
            {
                if (res[k].Level == c.Level &&
                    Math.Abs(res[k].X - c.X) <= radius && Math.Abs(res[k].Y - c.Y) <= radius)
                { dup = true; break; }
            }
            if (dup) continue;
            res.Add(c);
            if (res.Count >= maxKeep) break;
        }
        return res;
    }

    /// <summary>候选的全序比较：分数降序，同分再按层 / 位置 / 角度排，保证结果可复现。</summary>
    private static int CompareCand(Cand a, Cand b)
    {
        int c = b.Score.CompareTo(a.Score);
        if (c != 0) return c;
        c = a.Level.CompareTo(b.Level);
        if (c != 0) return c;
        c = a.X.CompareTo(b.X);
        if (c != 0) return c;
        c = a.Y.CompareTo(b.Y);
        if (c != 0) return c;
        return a.Angle.CompareTo(b.Angle);
    }
}
