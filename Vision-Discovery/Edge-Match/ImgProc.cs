using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Threading.Tasks;

namespace EdgeMatchTool.Core;

/// <summary>
/// 底层图像算子：2 倍降采样、Sobel 梯度、非极大值抑制。
/// 按「行块」切分并行（而不是一行一个任务），实测比 Parallel.For(每行) 快一倍以上。
/// </summary>
public static class ImgProc
{
    /// <summary>2×2 盒式平均降采样（金字塔下一层）。</summary>
    public static byte[] Downsample2(byte[] src, int w, int h, out int dw, out int dh)
    {
        int ow = Math.Max(1, w >> 1);
        int oh = Math.Max(1, h >> 1);
        dw = ow;
        dh = oh;
        var dst = new byte[ow * oh];

        Parallel.ForEach(Partitioner.Create(0, oh, Math.Max(1, 64 / Math.Max(1, ow / 256))), Par.Opt, range =>
        {
            for (int y = range.Item1; y < range.Item2; y++)
            {
                int y0 = y * 2;
                int r0 = y0 * w;
                int r1 = r0 + w;
                bool hasR1 = y0 + 1 < h;
                int di = y * ow;
                for (int x = 0; x < ow; x++)
                {
                    int x0 = x * 2;
                    bool hasX1 = x0 + 1 < w;
                    int sum = src[r0 + x0];
                    int cnt = 1;
                    if (hasX1) { sum += src[r0 + x0 + 1]; cnt++; }
                    if (hasR1)
                    {
                        sum += src[r1 + x0]; cnt++;
                        if (hasX1) { sum += src[r1 + x0 + 1]; cnt++; }
                    }
                    dst[di + x] = (byte)(sum / cnt);
                }
            }
        });
        return dst;
    }

    /// <summary>同上，但写入调用方给的缓冲区（跨帧复用，省掉大数组分配）。</summary>
    public static void Downsample2Into(byte[] src, int w, int h, byte[] dst, int ow, int oh)
    {
        Parallel.ForEach(Partitioner.Create(0, oh, 16), Par.Opt, range =>
        {
            for (int y = range.Item1; y < range.Item2; y++)
            {
                int y0 = y * 2;
                int r0 = y0 * w;
                int r1 = r0 + w;
                bool hasR1 = y0 + 1 < h;
                int di = y * ow;
                for (int x = 0; x < ow; x++)
                {
                    int x0 = x * 2;
                    bool hasX1 = x0 + 1 < w;
                    int sum = src[r0 + x0];
                    int cnt = 1;
                    if (hasX1) { sum += src[r0 + x0 + 1]; cnt++; }
                    if (hasR1)
                    {
                        sum += src[r1 + x0]; cnt++;
                        if (hasX1) { sum += src[r1 + x0 + 1]; cnt++; }
                    }
                    dst[di + x] = (byte)(sum / cnt);
                }
            }
        });
    }

    /// <summary>Sobel 3×3，输出 gx / gy / 幅值。边界一圈置 0。</summary>
    public static void SobelFull(byte[] g, int w, int h, out float[] gx, out float[] gy, out float[] mag)
    {
        var ox = new float[w * h];
        var oy = new float[w * h];
        var om = new float[w * h];
        gx = ox; gy = oy; mag = om;

        // 边长 < 3 时没有内点可卷（Partitioner.Create(1, h-1) 在 h<=2 时 toExclusive 会小于 fromInclusive，
        // 直接抛 ArgumentOutOfRange）。1x1 / 2x2 的模板 ROI 就是这种情况，返回全 0 即可。
        if (w < 3 || h < 3) return;

        Parallel.ForEach(Partitioner.Create(1, h - 1, 32), Par.Opt, range =>
        {
            for (int y = range.Item1; y < range.Item2; y++)
            {
                int r0 = (y - 1) * w, r1 = y * w, r2 = (y + 1) * w;
                for (int x = 1; x < w - 1; x++)
                {
                    float a = g[r0 + x - 1], b = g[r0 + x], c = g[r0 + x + 1];
                    float d = g[r1 + x - 1], e = g[r1 + x + 1];
                    float f = g[r2 + x - 1], m = g[r2 + x], n = g[r2 + x + 1];

                    float dx = (c + 2f * e + n) - (a + 2f * d + f);
                    float dy = (f + 2f * m + n) - (a + 2f * b + c);
                    int i = r1 + x;
                    ox[i] = dx;
                    oy[i] = dy;
                    om[i] = MathF.Sqrt(dx * dx + dy * dy);
                }
            }
        });
    }

    /// <summary>整幅图算单位梯度（等价于 SobelUnitRect 取全图）。</summary>
    public static void SobelUnit(byte[] g, int w, int h, float[] ux, float[] uy, float minMag)
        => SobelUnitRect(g, w, h, ux, uy, minMag, 0, 0, w, h);

    /// <summary>
    /// Sobel 后直接输出「单位梯度方向」ux/uy，但只算 [x0,x1)×[y0,y1) 这一块。
    /// 用于惰性梯度：细化阶段只需要在候选周围算，没必要把整幅图都卷一遍。
    /// 幅值低于 minMag 的位置保持 0 —— 这类点打分时自然贡献 0，等价于参考实现里
    /// 「iSx/iSy 同时为 0 就跳过」的处理，但省掉了运行时判断。
    /// 缓冲区是跨帧复用的，所以先把目标区域清零，再只填卷积覆盖到的内部像素。
    /// </summary>
    public static unsafe void SobelUnitRect(byte[] g, int w, int h, float[] ux, float[] uy,
                                            float minMag, int x0, int y0, int x1, int y1)
    {
        x0 = Math.Max(0, x0); y0 = Math.Max(0, y0);
        x1 = Math.Min(w, x1); y1 = Math.Min(h, y1);
        if (x1 <= x0 || y1 <= y0 || w < 3 || h < 3) return;

        // 1) 清零：缓冲区跨帧复用，卷积覆盖不到的像素必须显式写 0，否则会读到上一帧的值。
        //    但「覆盖不到」的只有整幅图最外一圈（行 0 / 行 h-1 / 列 0 / 列 w-1）——
        //    卷积对 [max(1,y0), min(h-1,y1)) × [max(1,x0), min(w-1,x1)) 是逐像素全写的，
        //    内部块边界也都落在覆盖区里。所以只清这一圈，不清整块矩形：
        //    64×64 的块从 4096 次清零降到 256 次，惰性梯度少掉几 MB 的无谓写入。
        if (y0 == 0) { Array.Clear(ux, x0, x1 - x0); Array.Clear(uy, x0, x1 - x0); }
        if (y1 == h)
        {
            int rl = (h - 1) * w;
            Array.Clear(ux, rl + x0, x1 - x0);
            Array.Clear(uy, rl + x0, x1 - x0);
        }
        if (x0 == 0)
        {
            for (int y = y0; y < y1; y++) { ux[y * w] = 0; uy[y * w] = 0; }
        }
        if (x1 == w)
        {
            for (int y = y0; y < y1; y++) { ux[y * w + w - 1] = 0; uy[y * w + w - 1] = 0; }
        }

        float gate2 = minMag * minMag;
        int iy0 = Math.Max(1, y0), iy1 = Math.Min(h - 1, y1);
        int ix0 = Math.Max(1, x0), ix1 = Math.Min(w - 1, x1);

        ref byte gb = ref MemoryMarshal.GetArrayDataReference(g);
        ref float uxr = ref MemoryMarshal.GetArrayDataReference(ux);
        ref float uyr = ref MemoryMarshal.GetArrayDataReference(uy);

        bool simd = Vector256.IsHardwareAccelerated;

        for (int y = iy0; y < iy1; y++)
        {
            int r0 = (y - 1) * w, r1 = y * w, r2 = (y + 1) * w;
            int x = ix0;

            if (simd)
            {
                // 每次 16 个像素；Load16 实读 32 字节且最右一次从 x+1 起，所以要求 x+33 <= w
                int simdEnd = Math.Min(ix1 - 16, w - 33);
                for (; x <= simdEnd; x += 16)
                {
                    var At = Load16(ref gb, r0 + x - 1);
                    var Bt = Load16(ref gb, r0 + x);
                    var Ct = Load16(ref gb, r0 + x + 1);
                    var Am = Load16(ref gb, r1 + x - 1);
                    var Cm = Load16(ref gb, r1 + x + 1);
                    var Ab = Load16(ref gb, r2 + x - 1);
                    var Bb = Load16(ref gb, r2 + x);
                    var Cb = Load16(ref gb, r2 + x + 1);

                    // |dx|<=1020，short 足够，不会溢出
                    Vector256<short> dxv = (Ct + Cm + Cm + Cb) - (At + Am + Am + Ab);
                    Vector256<short> dyv = (Ab + Bb + Bb + Cb) - (At + Bt + Bt + Ct);

                    var (dxLo, dxHi) = Vector256.Widen(dxv);
                    var (dyLo, dyHi) = Vector256.Widen(dyv);

                    Emit8(ref uxr, ref uyr, r1 + x, dxLo, dyLo, gate2);
                    Emit8(ref uxr, ref uyr, r1 + x + 8, dxHi, dyHi, gate2);
                }
            }

            for (; x < ix1; x++)
            {
                float a = g[r0 + x - 1], b = g[r0 + x], c = g[r0 + x + 1];
                float d = g[r1 + x - 1], e = g[r1 + x + 1];
                float f = g[r2 + x - 1], m = g[r2 + x], n = g[r2 + x + 1];

                float dx = (c + 2f * e + n) - (a + 2f * d + f);
                float dy = (f + 2f * m + n) - (a + 2f * b + c);

                int i = r1 + x;
                float sq = dx * dx + dy * dy;
                // 低于门限必须**写 0**，不能 continue 跳过。
                // Ux/Uy 是跨帧复用的缓冲：跳过就等于把上一帧这个像素的梯度留在原地。
                // 上一帧那里是强边缘、这一帧变成平坦区时，残留的单位向量会被当成真边缘参与打分，
                // 轻则分数虚高、重则匹配到根本没边缘的位置。而且只发生在标量尾段（SIMD 段是写 0 的），
                // 表现为"偶发、且只在特定宽度/核数下出现"，极难复现 —— 实际踩过一次。
                if (sq < gate2) { ux[i] = 0; uy[i] = 0; continue; }
                float mg = MathF.Sqrt(sq);
                ux[i] = dx / mg;
                uy[i] = dy / mg;
            }
        }
    }

    /// <summary>
    /// 从字节数组里取 16 个连续像素，扩成 short 向量（值 0~255，当 short 用）。
    /// 实际读 32 字节再取低半 —— 调用方必须保证 idx+32 可读。
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static unsafe Vector256<short> Load16(ref byte src, int idx)
    {
        var v = Vector256.LoadUnsafe(ref src, (nuint)idx);
        return Vector256.Widen(v).Lower.AsInt16();
    }

    /// <summary>把 8 个 int 型的 dx/dy 归一化成单位梯度写回（低于门限的写 0）。</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static unsafe void Emit8(ref float uxr, ref float uyr, int idx,
                                     Vector256<int> dxv, Vector256<int> dyv, float gate2)
    {
        var fx = Vector256.ConvertToSingle(dxv);
        var fy = Vector256.ConvertToSingle(dyv);
        var sq = fx * fx + fy * fy;
        var mask = Vector256.GreaterThanOrEqual(sq, Vector256.Create(gate2));

        // 用 sqrt + 倒数近似代替 sqrt + 两次除法：vdivps 每 8 像素要 ~10 周期，
        // Avx.Reciprocal 只要 ~5 周期且误差 ~1.5e-3，对 800 点求均值的方向余弦完全无影响。
        Vector256<float> inv;
        var mag = Vector256.Sqrt(sq);
        if (Avx.IsSupported) inv = Avx.Reciprocal(mag);
        else inv = Vector256<float>.One / mag;

        var z = Vector256<float>.Zero;
        // mag 为 0 的通道会得到 inf/NaN，但紧接着被 mask 选成 0，不影响结果
        var uxv = Vector256.ConditionalSelect(mask, fx * inv, z);
        var uyv = Vector256.ConditionalSelect(mask, fy * inv, z);

        uxv.StoreUnsafe(ref uxr, (nuint)idx);
        uyv.StoreUnsafe(ref uyr, (nuint)idx);
    }

    private const float Tan225 = 0.41421356f;   // tan(22.5°)
    private const float Tan675 = 2.41421356f;   // tan(67.5°)

    /// <summary>
    /// 非极大值抑制：沿梯度方向比较前后两点，只保留局部极大，把边缘细化到 1 像素。
    /// 返回掩码，并同时施加幅值阈值。
    /// </summary>
    public static bool[] NonMaxSuppress(float[] gx, float[] gy, float[] mag, int w, int h, float thresh)
    {
        var mask = new bool[w * h];
        for (int y = 1; y < h - 1; y++)
        {
            int r = y * w;
            for (int x = 1; x < w - 1; x++)
            {
                int i = r + x;
                float mg = mag[i];
                if (mg < thresh) continue;

                float dx = gx[i], dy = gy[i];
                float ax = Math.Abs(dx), ay = Math.Abs(dy);
                int sx = dx >= 0 ? 1 : -1;
                int sy = dy >= 0 ? 1 : -1;

                int bx, by;
                if (ay > ax * Tan675) { bx = 0; by = sy; }
                else { bx = sx; by = ay > ax * Tan225 ? sy : 0; }

                float m1 = mag[i - by * w + bx];
                float m2 = mag[i + by * w - bx];
                if (mg >= m1 && mg >= m2) mask[i] = true;
            }
        }
        return mask;
    }
}
