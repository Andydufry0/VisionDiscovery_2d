using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EdgeMatchTool.Core;

/// <summary>
/// 边缘模板（对应开源项目里 Canny + FindContours 得到的那批边缘点）。
/// 与开源版的三点不同，都是为了能在 2592×1944 上跑：
///   1. 用 Sobel + 非极大值抑制取边缘点，省掉 Canny 双阈值与轮廓追踪；
///   2. 每一层金字塔各自从降采样后的 ROI 重新提取边缘点（而不是把第 0 层的点直接缩放），
///      这样各层的梯度方向与该层搜索图一致，粗层才不会因走样掉分；
///   3. 边缘点按梯度幅值从强到弱排序 —— 参考实现里那条「贪婪度提前终止」判据按点序推进，
///      先算强边缘可以让真目标更早冲过阈值，同时避免被弱边缘误杀。
/// 打分数学与开源版完全一致：score = Σ (Tx·Sx + Ty·Sy) / (|T|·|S|) / N，即梯度方向余弦的均值。
/// </summary>
public sealed class EdgeTemplate
{
    /// <summary>模板区域尺寸（原图坐标系）。</summary>
    public int RoiW { get; private set; }
    public int RoiH { get; private set; }

    /// <summary>建模板时的中心坐标（原图坐标系），用于匹配后纠偏。</summary>
    public float TplCenterX { get; set; }
    public float TplCenterY { get; set; }

    /// <summary>第 0 层到第 N 层，索引即金字塔层数。</summary>
    public List<TplLevel> Levels { get; } = new();

    public double BuildMs { get; private set; }

    /// <summary>
    /// 建模时用的掩膜（ROI 坐标系，尺寸 = <see cref="RoiW"/>×<see cref="RoiH"/>）。
    /// null / 空 = 没加掩膜。
    ///
    /// 掩膜**只在建模时起作用**：被遮住的区域里的边缘点在建模板那一步就被丢掉了，
    /// 匹配阶段（粗扫打分、提前终止、金字塔细化）完全不知道掩膜的存在 —— 这是零成本的，
    /// 也是 Halcon / PatMax 的标准口径。这里留着它只是为了两件事：
    ///   1. 跟着模板一起存进 JSON，下次打开编辑器能把用户画的掩膜原样显示回去；
    ///   2. 日志/诊断能说清「这个模板是带掩膜建的」。
    /// </summary>
    public TemplateMask? Mask { get; set; }

    /// <summary>建模板时被掩膜挡在第 0 层之外、原本够格进模板的强边缘点数（诊断用）。</summary>
    [JsonIgnore] public int MaskedPoints { get; private set; }

    /// <summary>建模板时的降级说明（掩膜尺寸不符被忽略之类）。null = 一切正常。</summary>
    [JsonIgnore] public string? BuildWarning { get; private set; }

    /// <summary>这个模板是不是带掩膜建的。</summary>
    [JsonIgnore] public bool HasMask => Mask is not null && !Mask.IsEmpty;

    /// <summary>供 JSON 反序列化使用：System.Text.Json 通过 [JsonConstructor] 选中它。</summary>
    [JsonConstructor]
    public EdgeTemplate(int roiW, int roiH, List<TplLevel> levels, double buildMs, TemplateMask? mask)
    {
        RoiW = roiW; RoiH = roiH; Levels = levels ?? new(); BuildMs = buildMs; Mask = mask;
    }

    /// <summary>供 Build() 内部的对象初始化器使用。</summary>
    public EdgeTemplate() { }

    public sealed class TplLevel
    {
        public int Level;
        public int W, H;
        /// <summary>模板中心（该层像素坐标），匹配结果报的就是这个点在搜索图上的位置。</summary>
        public float Cx, Cy;
        public int Count;
        /// <summary>相对中心的偏移，已按该层尺度缩放。</summary>
        public float[] Dx = Array.Empty<float>();
        public float[] Dy = Array.Empty<float>();
        /// <summary>单位梯度方向。</summary>
        public float[] Ux = Array.Empty<float>();
        public float[] Uy = Array.Empty<float>();

        /// <summary>
        /// 本层有多少个「够格进模板」的边缘点被掩膜挡掉了。
        /// 每层都会记（掩膜逐层降采样，被挡的点数会逐层减少），属于诊断信息，
        /// 现场看到「第 0 层挡掉 40 个、模板只剩 12 个点」就知道是掩膜画太大了。
        /// </summary>
        public int MaskedOut;
    }

    public sealed class Options
    {
        /// <summary>梯度幅值阈值，低于它的点不参与打分（对应开源版的边缘筛选）。</summary>
        public float EdgeThreshold { get; set; } = 40f;

        /// <summary>第 0 层最多保留多少个边缘点（按强度取前 N 个），越多越准越慢。</summary>
        /// <summary>
        /// 模板保留的边缘点上限（按梯度幅值从大到小取前 N 个）。
        /// 默认 800：实测保留全部边缘点（小模板常见）会把幅值刚过 EdgeThreshold 的弱边缘也纳入，
        /// 这些点在 1px 级错位后方向剧变或被 gate 归零，把平均分拉低
        /// （000.bmp 200x200：3000 点 0.778 → 800 点 0.880 → 500 点 0.950）。
        /// 取 800 而非 500，是为了给「靠密集弱纹理区分」的模板留余量。
        /// </summary>
        public int MaxPoints { get; set; } = 800;

        /// <summary>金字塔层数，0 = 自动（按模板尺寸推到最粗层不小于 <see cref="MinLevelSize"/>）。</summary>
        public int Levels { get; set; } = 0;

        /// <summary>自动推算层数时，最粗层允许的最小边长（px）。</summary>
        public int MinLevelSize { get; set; } = 24;

        /// <summary>
        /// 建模掩膜（尺寸必须等于 ROI）。被遮住的像素不产生模板点。
        /// null = 整块 ROI 都参与建模。
        /// </summary>
        public TemplateMask? Mask { get; set; }
    }

    public static EdgeTemplate Build(byte[] roiGray, int rw, int rh, Options? opt = null)
    {
        opt ??= new Options();
        var sw = Stopwatch.StartNew();

        var t = new EdgeTemplate { RoiW = rw, RoiH = rh };

        // 参数防御：MaxPoints<=0 会让下面 new float[负] 抛 OverflowException，
        // 空 ROI / 尺寸对不上的缓冲会让 Sobel 越界。工业现场这两种都是"点错一个框"就会发生的事，
        // 所以直接返回一个"没有边缘点"的模板（Match 会立刻返回 LastError，不会崩）。
        int maxPoints = Math.Max(1, opt.MaxPoints);
        if (roiGray is null || rw <= 0 || rh <= 0 || (long)rw * rh > roiGray.Length)
        {
            t.BuildMs = 0;
            return t;   // Levels 为空 → EdgeMatcher 报"模板没有金字塔层"
        }

        int lvCount = opt.Levels > 0
            ? opt.Levels
            : Math.Max(1, (int)Math.Floor(Math.Log2(Math.Min(rw, rh) / (double)Math.Max(8, opt.MinLevelSize))) + 1);
        lvCount = Math.Clamp(lvCount, 1, 8);

        // ---- 掩膜准备：解码 → 内缩（隔离 Sobel 邻居污染）→ 逐层降采样 ----
        //
        // 尺寸不一致就整张作废而不是硬套：掩膜坐标与模板点坐标必须是同一套，
        // 硬套的结果是「点被按错位的位置裁掉」，表现出来是「加了掩膜后精度反而崩了」，
        // 现场根本查不出是尺寸对不上。
        byte[] maskBits = null;
        var mk = opt.Mask;
        if (mk is not null && !mk.IsEmpty)
        {
            if (mk.W != rw || mk.H != rh)
            {
                t.BuildWarning = $"掩膜尺寸 {mk.W}×{mk.H} 与模板区域 {rw}×{rh} 不一致，本次忽略掩膜（重新画一次即可）";
            }
            else
            {
                maskBits = mk.Decode();
                int fe = Math.Clamp(mk.Feather, 0, 8);
                if (fe > 0) TemplateMask.Erode(maskBits, rw, rh, fe);

                int keep = 0;
                for (int i = 0; i < maskBits.Length; i++) if (maskBits[i] != 0) keep++;
                if (keep == 0)
                {
                    t.Mask = mk;
                    t.BuildWarning = fe > 0
                        ? $"掩膜把整块区域都遮住了（含边界内缩 {fe}px），没有可建模的像素"
                        : "掩膜把整块区域都遮住了，没有可建模的像素";
                    t.BuildMs = sw.Elapsed.TotalMilliseconds;
                    return t;   // Levels 为空 → 编辑器报错，Match 报“模板没有金字塔层”
                }
                // 一个像素都没遮（用户打开掩膜画布又原样关掉）就当没掩膜：
                // 存下来只会让日志和诊断一直显示"带掩膜"，误导现场排查。
                t.Mask = mk.IgnoredCount() > 0 ? mk : null;
            }
        }

        byte[] cur = roiGray;
        int cw = rw, ch = rh;
        byte[] mcur = maskBits;
        int mw = rw, mh = rh;
        for (int l = 0; l < lvCount; l++)
        {
            var lv = BuildLevel(cur, cw, ch, l, opt, maxPoints, mcur, mw, mh);

            // 粗层被掩膜吃空了就到此为止。
            // 层数越粗像素越少，掩膜是按「全保留才保留」往下传的，所以一旦某一层空了，
            // 更粗的层必定也是空的 —— 继续建只会往 Levels 里塞空层，
            // 而 Match 会用 Levels[^1] 当粗扫层，拿到 0 个点就直接判"没找到"，
            // 现象是"这个模板加了掩膜以后什么都匹配不到"，但第 0 层明明好好的。
            if (l > 0 && lv.Count == 0) break;

            t.Levels.Add(lv);
            if (l == 0) t.MaskedPoints = lv.MaskedOut;
            if (l == lvCount - 1) break;

            int pw = cw, ph = ch;
            cur = ImgProc.Downsample2(cur, cw, ch, out cw, out ch);
            // 掩膜必须跟着同一套降采样走：粗层一个像素代表原图 2×2，
            // 只降图像不降掩膜，粗层就会拿第 0 层的掩膜去索引，越界或错位。
            if (mcur != null) mcur = TemplateMask.Downsample2(mcur, pw, ph, out mw, out mh);
            if (cw < 8 || ch < 8) break;
        }

        // 只剩一层意味着没有金字塔：粗扫要拿第 0 层（原尺寸）全图 × 全角度跑一遍，
        // 5MP 图上就是几百毫秒。不拦着，但必须让现场知道为什么会突然变慢。
        //
        // 更常见也更隐蔽的是「层数没到 1，但少了一层」：掩膜把最粗那层的点吃空 → 上面 break，
        // 粗扫就从 30×30 挪到 60×60，扫描位置变成 4 倍，匹配直接慢 3~4 倍，
        // 而界面上只会看到「加了个掩膜，怎么突然变卡了」。所以只要层数被掩膜砍掉了就提示。
        if (maskBits is not null && t.Levels.Count < lvCount)
        {
            string lost = t.Levels.Count == 1
                ? "只剩 1 层金字塔（没有粗扫层），匹配会慢到几倍以上"
                : $"金字塔从 {lvCount} 层降到 {t.Levels.Count} 层，粗扫要在更细的层上做，匹配会明显变慢";
            t.BuildWarning = (t.BuildWarning is null ? "" : t.BuildWarning + "；") +
                $"掩膜把最粗几层的边缘点吃空了：{lost}；建议缩小掩膜面积或调小内缩";
        }

        sw.Stop();
        t.BuildMs = sw.Elapsed.TotalMilliseconds;
        return t;
    }

    private static TplLevel BuildLevel(byte[] gray, int w, int h, int level, Options opt, int maxPoints,
                                       byte[] tplMask = null, int mw = 0, int mh = 0)
    {
        var lv = new TplLevel { Level = level, W = w, H = h, Cx = (w - 1) / 2f, Cy = (h - 1) / 2f };

        ImgProc.SobelFull(gray, w, h, out var gx, out var gy, out var mag);

        // 阈值下限 0.5：阈值填 0（或负数）时，(0,0) 附近的平坦像素也会被 NMS 判成"局部极大"，
        // 然后 gx/m 就是 0/0 = NaN，整张模板的梯度方向全变 NaN —— 匹配分数恒为 NaN、
        // 永远找不到目标，现场只会看到"建了模板但什么都不匹配"，根本查不出原因。
        float th = Math.Max(0.5f, opt.EdgeThreshold);
        bool[] nms = Array.Empty<bool>();
        int kept = 0;
        // 阈值过高取不到点时自动降档，避免用户调参调出空模板。
        // 注意这里统计的是**掩膜之前**的点数：降档的目的是"这块图根本没有边缘"，
        // 不是"用户遮得太多"。被遮住的区域不该触发降档，否则遮得越多阈值降得越低。
        for (int attempt = 0; attempt < 4; attempt++)
        {
            nms = ImgProc.NonMaxSuppress(gx, gy, mag, w, h, th);
            kept = 0;
            for (int i = 0; i < nms.Length; i++) if (nms[i]) kept++;
            if (kept >= 40 || th <= 3f) break;
            th *= 0.5f;
        }

        // 掩膜只在「点已经通过边缘筛选」之后才起作用：NMS 仍按原梯度场做，
        // 被遮住区域的像素照常参与自己的 NMS 判定（它是不是边缘由图像本身决定），
        // 只是它的结果不进入模板。这样遮住的区域不会反过来影响保留区的 NMS 结果。
        bool useMask = tplMask is not null && mw == w && mh == h && tplMask.Length >= w * h;
        int maskedOut = 0;

        var pts = new List<(float mag, float dx, float dy, float ux, float uy)>(kept);
        for (int y = 0; y < h; y++)
        {
            int r = y * w;
            for (int x = 0; x < w; x++)
            {
                int i = r + x;
                if (!nms[i]) continue;
                float m = mag[i];
                if (!(m > 0)) continue;        // 幅值 0 绝不能进模板（NaN 源）
                if (useMask && tplMask[i] == 0) { maskedOut++; continue; }
                pts.Add((m, x - lv.Cx, y - lv.Cy, gx[i] / m, gy[i] / m));
            }
        }
        lv.MaskedOut = maskedOut;

        // 强边缘优先：参考实现的提前终止按点序推进，先算强点既快又稳。
        // 同幅值必须再按位置排 —— List.Sort 不稳定，只按幅值排的话，MaxPoints 截断在
        // 同分边界上留哪几个点取决于初始顺序，同一块 ROI 两次建出来的模板可能不一样。
        // 工业设备要求"同一张图建出来的模板必须一模一样"，所以补位置做全序键。
        pts.Sort((a, b) =>
        {
            int c = b.mag.CompareTo(a.mag);
            if (c != 0) return c;
            c = a.dy.CompareTo(b.dy);
            return c != 0 ? c : a.dx.CompareTo(b.dx);
        });

        int n = Math.Min(pts.Count, maxPoints);
        lv.Count = n;
        lv.Dx = new float[n];
        lv.Dy = new float[n];
        lv.Ux = new float[n];
        lv.Uy = new float[n];
        for (int i = 0; i < n; i++)
        {
            lv.Dx[i] = pts[i].dx;
            lv.Dy[i] = pts[i].dy;
            lv.Ux[i] = pts[i].ux;
            lv.Uy[i] = pts[i].uy;
        }
        return lv;
    }

    /// <summary>
    /// 把模板点绕中心旋转 angleDeg（屏幕顺时针为正），得到整型的采样偏移和旋转后的单位梯度。
    /// 旋转是解析计算的，不需要真的去旋转图像 —— 这是能全角度搜索又不炸耗时的关键。
    /// </summary>
    public static (int[] ix, int[] iy, float[] ux, float[] uy) Rotate(TplLevel lv, double angleDeg)
    {
        double rad = angleDeg * Math.PI / 180.0;
        float cos = (float)Math.Cos(rad);
        float sin = (float)Math.Sin(rad);

        int n = lv.Count;
        var ix = new int[n];
        var iy = new int[n];
        var ux = new float[n];
        var uy = new float[n];

        for (int i = 0; i < n; i++)
        {
            float dx = lv.Dx[i], dy = lv.Dy[i];
            ix[i] = (int)Math.Round(dx * cos - dy * sin);
            iy[i] = (int)Math.Round(dx * sin + dy * cos);
            float tx = lv.Ux[i], ty = lv.Uy[i];
            ux[i] = tx * cos - ty * sin;
            uy[i] = tx * sin + ty * cos;
        }
        return (ix, iy, ux, uy);
    }

    /// <summary>
    /// 旋转后采样偏移的包围盒（相对模板中心）。惰性梯度用它算出「这次到底要读哪块图像」，
    /// 比按外接圆估保守范围省掉一大半无谓的 Sobel。
    /// </summary>
    public static (int minX, int minY, int maxX, int maxY) Bounds(int[] ix, int[] iy, int n)
    {
        if (n <= 0) return (0, 0, 0, 0);
        int minX = ix[0], maxX = ix[0], minY = iy[0], maxY = iy[0];
        for (int i = 1; i < n; i++)
        {
            if (ix[i] < minX) minX = ix[i];
            if (ix[i] > maxX) maxX = ix[i];
            if (iy[i] < minY) minY = iy[i];
            if (iy[i] > maxY) maxY = iy[i];
        }
        return (minX, minY, maxX, maxY);
    }

    // ======================= 持久化（JSON 文本） =======================
    /// <summary>序列化为可读的 JSON 文本，便于直接打开查看、也能从磁盘重新加载。</summary>
    public string ToJson()
        => JsonSerializer.Serialize(this,
            new JsonSerializerOptions { WriteIndented = true, IncludeFields = true });

    /// <summary>从 JSON 文本还原模板（与 ToJson 配对）。失败时抛异常。</summary>
    public static EdgeTemplate FromJson(string json)
    {
        var t = JsonSerializer.Deserialize<EdgeTemplate>(json, new JsonSerializerOptions { IncludeFields = true })
                ?? throw new InvalidOperationException("模板 JSON 反序列化失败");
        t.Sanitize();
        return t;
    }

    /// <summary>
    /// 校正反序列化进来的层数据：Count 与实际数组长度对齐。
    ///
    /// 模板是明文 JSON，现场有人会手改、也会从旧版本升级。如果 JSON 里 Count=800 而 Dx 只有 500 个，
    /// 匹配时 Prepare() 会按 Count 去读 Dx[799] → IndexOutOfRange，节点 catch 住之后每一步都匹配失败。
    /// 这里把 Count 收到真实可用的最小值，宁可少几个点也不让越界。
    /// </summary>
    private void Sanitize()
    {
        // 掩膜：先让它自检，再校验与 ROI 尺寸一致。
        // 尺寸对不上就直接丢掉 —— Match 用的是模板点坐标，掩膜只是「建模时裁点的依据」，
        // 运行时丢了掩膜等价于「这块模板当初没加掩膜」，性能与结果都还能用；
        // 留着错位的掩膜反而会让下次重建模板时按错位位置裁点。
        Mask?.Sanitize();
        if (Mask is not null && (Mask.W != RoiW || Mask.H != RoiH)) Mask = null;

        foreach (var lv in Levels)
        {
            if (lv is null) continue;
            int n = lv.Count;
            if (lv.Dx is null || lv.Dy is null || lv.Ux is null || lv.Uy is null) { lv.Count = 0; continue; }
            n = Math.Min(n, Math.Min(Math.Min(lv.Dx.Length, lv.Dy.Length), Math.Min(lv.Ux.Length, lv.Uy.Length)));
            if (n < 0) n = 0;
            lv.Count = n;
        }
        // 空层夹在中间会让 Match 提前 break，把后面的有效层全丢掉 —— 直接截到最后一段有效层
        while (Levels.Count > 0 && Levels[^1].Count == 0) Levels.RemoveAt(Levels.Count - 1);
    }
}
