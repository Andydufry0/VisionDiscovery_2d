using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace EdgeMatchTool.Core;

/// <summary>
/// 模板掩膜：标记模板 ROI 里「哪些像素参与建模、哪些忽略」。
///
/// <b>为什么是建模期掩膜，而不是匹配期加权</b>
/// Halcon 的 <c>reduce_domain</c> + <c>create_shape_model</c>、Cognex PatMax 的 Train-time Mask
/// 都是这个口径：被遮住的区域里的边缘点**根本不进入模板点集**。
/// 于是匹配阶段的打分公式、提前终止、金字塔细化一行都不用改 ——
/// 掩膜是**零运行开销**的（甚至更快，因为模板点变少了）。反过来，如果把掩膜做成
/// 匹配期的逐点权重，粗扫内层循环要多一次查表与乘法，5MP 全角度下这一下就是几毫秒。
///
/// <b>为什么不用「把干扰区涂黑再建模」</b>
/// 涂黑会在涂黑边界制造一整圈人为的强边缘（黑↔白阶跃），这些假边缘照样进模板，
/// 匹配时变成新的干扰源。本实现是「先按原图算梯度、再按掩膜过滤点」，不产生任何假边缘。
///
/// <b>但有一个反向污染必须处理</b>
/// Sobel 3×3 的中心在保留区、邻居却在忽略区时，这个点的梯度方向是由忽略区里的像素决定的
/// （例如标签边缘的朝向），拿去打分就是噪声。所以保留区要向内收 <see cref="Feather"/> 像素
/// （默认 1，正好等于 Sobel 半径）。这一步等价于工业软件里的「掩膜边界腐蚀」。
///
/// <b>存储</b>
/// 掩膜是模板的一部分，跟着 <see cref="EdgeTemplate"/> 一起进 JSON。200×200 的 ROI 直接存
/// byte[] 要 40000 个数字，JSON 里就是几百 KB；现场画的掩膜基本是「几块矩形」，行内游程极短，
/// 所以这里存 RLE 字符串（逗号分隔的游程长度，第一段的值恒为 0=忽略，之后 1/0 交替），
/// 典型掩膜压到几十个字符。
/// </summary>
public sealed class TemplateMask
{
    /// <summary>掩膜宽度（= 模板 ROI 宽度，原图像素口径）。</summary>
    public int W { get; set; }

    /// <summary>掩膜高度（= 模板 ROI 高度）。</summary>
    public int H { get; set; }

    /// <summary>
    /// 游程编码：逗号分隔的连续长度，值从 0（忽略）开始交替 1（保留）/0（忽略）。
    /// 例：400×400 全保留 → <c>"0,160000"</c>；左上角 100×100 全忽略 → <c>"10000,150000"</c>
    /// 再按行展开（实际编码是逐行展开的线性序列，不是二维块，见 <see cref="Encode"/>）。
    /// </summary>
    public string Rle { get; set; } = "";

    /// <summary>
    /// 保存区向内收缩的像素数（腐蚀半径），用于隔离 Sobel 邻居污染。0 = 不收缩。
    /// 默认 1：Sobel 3×3 要读中心 ±1 的邻居，收 1px 之后剩下的点的梯度完全由保留区内部决定。
    /// </summary>
    public int Feather { get; set; } = 1;

    [JsonIgnore] public bool IsEmpty => W <= 0 || H <= 0 || string.IsNullOrEmpty(Rle);

    /// <summary>掩膜像素总数。</summary>
    [JsonIgnore] public int Total => Math.Max(0, W) * Math.Max(0, H);

    // ======================= 构造 =======================

    /// <summary>全保留掩膜（等于「没有掩膜」）。</summary>
    public static TemplateMask Full(int w, int h, int feather = 1)
        => new() { W = w, H = h, Rle = "0," + Math.Max(0, w) * Math.Max(0, h), Feather = feather };

    /// <summary>从位图构造（bits 里非 0 = 保留）。长度不足按「保留」补齐。</summary>
    public static TemplateMask FromBits(int w, int h, byte[] bits, int feather = 1)
        => new() { W = w, H = h, Rle = Encode(w, h, bits), Feather = feather };

    // ======================= 位图 ⇄ RLE =======================

    /// <summary>把位图编码成 RLE 字符串。bits 长度不足时缺的部分按「保留」处理。</summary>
    public static string Encode(int w, int h, byte[] bits)
    {
        int n = Math.Max(0, w) * Math.Max(0, h);
        if (n == 0) return "";
        var sb = new StringBuilder(64);

        int cur = 0, cnt = 0;
        for (int i = 0; i < n; i++)
        {
            int v = (bits != null && i < bits.Length && bits[i] != 0) ? 1 : 0;
            if (v == cur) { cnt++; continue; }
            sb.Append(cnt).Append(',');
            cur = v;
            cnt = 1;
        }
        sb.Append(cnt);
        return sb.ToString();
    }

    /// <summary>
    /// 解码成位图（1 = 保留，0 = 忽略）。
    ///
    /// 容错策略：默认整张填「保留」，只把 RLE 里明确标为忽略的段写 0。
    /// 这样 JSON 被手改坏、或旧版本写了个不完整的 Rle，结果是「掩膜失效」而不是
    /// 「整块模板被忽略 → 建出来一个空模板 → 现场以为匹配算法坏了」。
    /// </summary>
    public byte[] Decode()
    {
        int n = Total;
        var bits = new byte[n];
        if (n == 0) return bits;
        for (int i = 0; i < n; i++) bits[i] = 1;
        if (string.IsNullOrWhiteSpace(Rle)) return bits;

        int pos = 0, cur = 0;
        int start = 0;
        while (start <= Rle.Length && pos < n)
        {
            int comma = Rle.IndexOf(',', start);
            int end = comma < 0 ? Rle.Length : comma;
            if (!int.TryParse(Rle.AsSpan(start, end - start), out int len) || len < 0)
                return FullBits(n);          // 脏数据：整张按保留处理，掩膜等于不存在
            if (len > n - pos) len = n - pos;

            if (cur == 0)
                for (int i = pos; i < pos + len; i++) bits[i] = 0;

            pos += len;
            cur ^= 1;
            if (comma < 0) break;
            start = comma + 1;
        }
        return bits;
    }

    private static byte[] FullBits(int n)
    {
        var b = new byte[n];
        for (int i = 0; i < n; i++) b[i] = 1;
        return b;
    }

    /// <summary>被忽略的像素数（从 RLE 直接算，不需要解出整张位图）。</summary>
    public int IgnoredCount()
    {
        int n = Total;
        if (n == 0 || string.IsNullOrWhiteSpace(Rle)) return 0;

        int pos = 0, cur = 0, ignored = 0;
        int start = 0;
        while (start <= Rle.Length && pos < n)
        {
            int comma = Rle.IndexOf(',', start);
            int end = comma < 0 ? Rle.Length : comma;
            if (!int.TryParse(Rle.AsSpan(start, end - start), out int len) || len < 0) return 0;
            if (len > n - pos) len = n - pos;
            if (cur == 0) ignored += len;
            pos += len;
            cur ^= 1;
            if (comma < 0) break;
            start = comma + 1;
        }
        return ignored;
    }

    /// <summary>被忽略区域占整张掩膜的比例（0~1）。</summary>
    public double IgnoredRatio()
    {
        int n = Total;
        return n <= 0 ? 0 : (double)IgnoredCount() / n;
    }

    // ======================= 位图算子（建模期一次性调用，不在匹配热路径上） =======================

    /// <summary>
    /// 原地腐蚀「保留区」（等价于把忽略区外扩）rad 圈。
    ///
    /// 用临时缓冲而不是原地来回扫：腐蚀取邻域最小值，原地按任一方向扫都会让
    /// 收缩量沿扫描方向累积（一张图左右两边收得不一样多）。
    /// </summary>
    public static void Erode(byte[] bits, int w, int h, int rad)
    {
        if (bits is null || rad <= 0 || w <= 0 || h <= 0) return;
        int n = w * h;
        if (bits.Length < n) return;

        var src = new byte[n];
        var dst = new byte[n];
        Array.Copy(bits, src, n);

        for (int r = 0; r < rad; r++)
        {
            Array.Copy(src, dst, n);
            for (int y = 0; y < h; y++)
            {
                int row = y * w;
                int up = y > 0 ? row - w : row;
                int dn = y < h - 1 ? row + w : row;
                for (int x = 0; x < w; x++)
                {
                    if (src[row + x] == 0) continue;
                    int l = x > 0 ? x - 1 : x;
                    int rr = x < w - 1 ? x + 1 : x;
                    // 3×3 邻域里有任何一个被忽略 → 本点也判为忽略
                    if (src[up + l] == 0 || src[up + x] == 0 || src[up + rr] == 0 ||
                        src[row + l] == 0 || src[row + rr] == 0 ||
                        src[dn + l] == 0 || src[dn + x] == 0 || src[dn + rr] == 0)
                        dst[row + x] = 0;
                }
            }
            Array.Copy(dst, src, n);
        }
        Array.Copy(src, bits, n);
    }

    /// <summary>
    /// 掩膜跟着图像金字塔降采样一层。
    ///
    /// 规则必须用「2×2 四个全保留才算保留」（逻辑与，不是平均）：
    /// 粗层一个像素代表原图 2×2 的区域，只要这 4 个里有一个被用户遮住，粗层这个点就不该带分。
    /// 用平均后四舍五入会让「遮了 1/4」的区域在粗层变成合法点 —— 粗层分数被虚高的干扰区撑起来，
    /// 真目标反而排不进去，表现为「第 0 层分数是对的，但粗层根本没把它选出来」。
    /// </summary>
    public static byte[] Downsample2(byte[] bits, int w, int h, out int ow, out int oh)
    {
        ow = Math.Max(1, w >> 1);
        oh = Math.Max(1, h >> 1);
        var dst = new byte[ow * oh];
        if (bits is null || w <= 0 || h <= 0) { for (int i = 0; i < dst.Length; i++) dst[i] = 1; return dst; }

        for (int y = 0; y < oh; y++)
        {
            int y0 = y * 2;
            int r0 = y0 * w;
            int r1 = (y0 + 1 < h) ? r0 + w : r0;
            int di = y * ow;
            for (int x = 0; x < ow; x++)
            {
                int x0 = x * 2;
                int x1 = (x0 + 1 < w) ? x0 + 1 : x0;
                byte v = 1;
                if (r0 + x0 >= bits.Length || bits[r0 + x0] == 0) v = 0;
                else if (r0 + x1 >= bits.Length || bits[r0 + x1] == 0) v = 0;
                else if (r1 + x0 >= bits.Length || bits[r1 + x0] == 0) v = 0;
                else if (r1 + x1 >= bits.Length || bits[r1 + x1] == 0) v = 0;
                dst[di + x] = v;
            }
        }
        return dst;
    }

    /// <summary>
    /// 把多边形区域烧进位图（<paramref name="value"/>：0 = 忽略，1 = 保留）。顶点可以是浮点、
    /// 也可以落在图外 —— 落在图外的部分按行列裁剪（用户经常要「从画面外往里框」）。
    ///
    /// 扫描线 + even-odd 规则：自相交的多边形按「交替内外」处理，和 Halcon / VisionMaster
    /// 的 draw_polygon 一致，不会像 nonzero 那样把自交的环整块吃掉。
    ///
    /// 按**像素中心**判定（y+0.5）：顶点落在半像素位置时左右取舍是对称的，
    /// 不会出现「同一个多边形平移 0.5px 后面积差一整行」。
    /// </summary>
    public static void FillPolygon(IReadOnlyList<(float X, float Y)> pts, byte value, byte[] bits, int w, int h)
    {
        if (bits is null || pts is null || pts.Count < 3 || w <= 0 || h <= 0) return;
        if (bits.Length < w * h) return;

        float minY = float.MaxValue, maxY = float.MinValue;
        for (int i = 0; i < pts.Count; i++)
        {
            var p = pts[i];
            if (float.IsNaN(p.X) || float.IsNaN(p.Y) || float.IsInfinity(p.X) || float.IsInfinity(p.Y)) return;
            if (p.Y < minY) minY = p.Y;
            if (p.Y > maxY) maxY = p.Y;
        }
        int y0 = Math.Max(0, (int)Math.Floor(minY));
        int y1 = Math.Min(h - 1, (int)Math.Ceiling(maxY));
        if (y1 < y0) return;

        var xs = new List<float>(16);
        for (int y = y0; y <= y1; y++)
        {
            float cy = y + 0.5f;
            xs.Clear();
            for (int i = 0, j = pts.Count - 1; i < pts.Count; j = i++)
            {
                var a = pts[j];
                var b = pts[i];
                // 半开区间判定：顶点正好压在扫描线上时只算一次，否则会漏填或双填
                if ((a.Y <= cy) == (b.Y <= cy)) continue;
                float dy = b.Y - a.Y;
                if (Math.Abs(dy) < 1e-9f) continue;
                float t = (cy - a.Y) / dy;
                xs.Add(a.X + t * (b.X - a.X));
            }
            if (xs.Count < 2) continue;
            xs.Sort();

            int row = y * w;
            for (int k = 0; k + 1 < xs.Count; k += 2)
            {
                int xa = (int)Math.Ceiling(xs[k] - 0.5f);
                int xb = (int)Math.Floor(xs[k + 1] - 0.5f);
                if (xa < 0) xa = 0;
                if (xb > w - 1) xb = w - 1;
                for (int x = xa; x <= xb; x++) bits[row + x] = value;
            }
        }
    }

    /// <summary>
    /// 把四周 <paramref name="margin"/> 像素强制标为忽略（原地改 <paramref name="bits"/>）。
    ///
    /// 为什么需要它：矩形框选很难正好切在工件的自然边界上，只要边界横穿物体，
    /// 边框那一圈就只剩「半截轮廓」—— 边缘点在图像外侧没有对手，NMS 仍判它是极大值，
    /// 但它的梯度方向完全由框的位置决定。工件稍一平移这条边就换方向，分数掉得莫名其妙。
    /// 工业做法是让模板边界留空（Halcon 文档也建议模板边界不要切在物体边缘上）。
    /// </summary>
    public static void ApplyMargin(byte[] bits, int w, int h, int margin)
    {
        if (bits is null || margin <= 0 || w <= 0 || h <= 0) return;
        if (bits.Length < w * h) return;
        int m = Math.Min(margin, Math.Min(w, h) / 2);   // 防止把整块吃光
        for (int y = 0; y < h; y++)
        {
            int row = y * w;
            if (y < m || y >= h - m)
            {
                for (int x = 0; x < w; x++) bits[row + x] = 0;
                continue;
            }
            for (int x = 0; x < m; x++) { bits[row + x] = 0; bits[row + w - 1 - x] = 0; }
        }
    }

    /// <summary>
    /// 反序列化后的自检：尺寸非法 / RLE 与尺寸显然对不上时把掩膜整个作废。
    ///
    /// 掩膜尺寸必须等于模板 ROI —— 对不上时 Match 用的模板点和掩膜坐标就不是一套了，
    /// 宁可当成「没有掩膜」（结果退化成未加掩膜的样子），也不能拿错位的掩膜去裁点。
    /// </summary>
    public void Sanitize()
    {
        if (W <= 0 || H <= 0 || string.IsNullOrWhiteSpace(Rle) || Total > 64_000_000)
        {
            W = 0; H = 0; Rle = "";
            return;
        }
        if (Feather < 0) Feather = 0;
        if (Feather > 8) Feather = 8;
        // 编码长度上限：正常掩膜几万像素也就几百段，超过 4 倍像素数说明数据是坏的
        if (Rle.Length > Total * 4 + 64) { W = 0; H = 0; Rle = ""; }
    }

    public override string ToString()
        => IsEmpty ? "掩膜(空)" : $"掩膜 {W}×{H} 忽略 {IgnoredRatio():P1} 内缩{Feather}px";
}
