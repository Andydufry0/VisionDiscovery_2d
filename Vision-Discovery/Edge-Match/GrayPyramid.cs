using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EdgeMatchTool.Core;

/// <summary>
/// 搜索图的金字塔。每一层存灰度 + 单位梯度方向（ux/uy）。
///
/// 梯度是「惰性 + 分块」计算的：只有真正会被读到的块才卷 Sobel。
/// 原因：全尺寸层（L0）占全部梯度像素的 75%，而它只在最后一层细化的候选邻域里
/// 被读十几次，全图卷一遍等于 99.9% 白算。分块后：
///   · 最粗层：整层全算（它只有原图的 1/256，很便宜）
///   · 细化层：只算候选周围那几个 64×64 的块
/// 数值上与全图计算完全一致 —— 只是少算了从没被读过的像素。
/// </summary>
public sealed class GrayPyramid
{
    public sealed class Level
    {
        public int W, H;
        public byte[] Gray = Array.Empty<byte>();
        public float[] Ux = Array.Empty<float>();
        public float[] Uy = Array.Empty<float>();

        private const int Tile = 64;
        private bool[] _done = Array.Empty<bool>();
        private int _tw, _th;
        private float _gate = -1;

        private void InitTiles()
        {
            int tw = Math.Max(1, (W + Tile - 1) / Tile);
            int th = Math.Max(1, (H + Tile - 1) / Tile);
            // 不能只比 tw*th：2×6 和 3×4 的积都是 12，但 _tw 不同，用旧 _tw 算索引会错位。
            if (_done.Length != tw * th || _tw != tw || _th != th)
            {
                _done = new bool[tw * th];
                _tw = tw; _th = th;
            }
        }

        /// <summary>换帧 / 换门限后调用：整层梯度作废，重新按需计算。</summary>
        public void ResetGradient()
        {
            InitTiles();
            Array.Clear(_done);
            _gate = -1;
            Smoothed = false;
        }

        /// <summary>整层算梯度。</summary>
        public void EnsureGradientAll(float gate) => EnsureGradient(0, 0, W, H, gate);

        /// <summary>
        /// 串行预置门限：清掉「已算」标记并记下当前门限。
        /// 细化阶段是按候选并行调 <see cref="EnsureGradient"/> 的，若让各线程自己去发现
        /// 「门限变了」，它们会一边清标记一边算，把别人刚算好的块又标成未完成。
        /// 所以必须在进入并行区之前先做掉这一步。
        /// </summary>
        public void PrepareGate(float gate)
        {
            InitTiles();
            if (_gate != gate) { Array.Clear(_done); _gate = gate; }
        }

        /// <summary>
        /// 保证 [x0,x1)×[y0,y1) 范围内的单位梯度已算好。
        /// 已算过的块直接跳过；块是 64×64 的，多个候选的邻域重叠时只算一次。
        /// </summary>
        /// <remarks>
        /// <b>可并发调用，但内部串行执行。</b>
        ///
        /// 曾经以为「不同 tile 写不同区间，所以不加锁也安全」—— 错的。写方把一个 tile
        /// 标成「已算」之前，读方可能已经在读这个 tile 的 Ux/Uy，读到的是写了一半的梯度。
        /// 表现极隐蔽：同一张图连跑 40 次，只有几次漏检，换台机器/换个核数漏的位置就变。
        /// 加锁的代价很小：一个候选只需 4~16 个 tile（约 20µs），16 个候选串行也就 0.3ms，
        /// 而打分阶段仍然是全并行 —— 拿 0.3ms 换确定性，完全值得。
        /// </remarks>
        public void EnsureGradient(int x0, int y0, int x1, int y1, float gate)
        {
            x0 = Math.Max(0, x0); y0 = Math.Max(0, y0);
            x1 = Math.Min(W, x1); y1 = Math.Min(H, y1);
            if (x1 <= x0 || y1 <= y0) return;

            // 单个矩形一般不并行：一个候选的邻域只有 ~16 个 tile（6 万像素），
            // 串行只要几十微秒，而一次 Parallel.ForEach 的 fork/join 要 0.1~2.5ms
            // （线程池没有空闲 worker 时要等唤醒）。只有整层/大半层这种量才值得并行。
            int tiles = ((x1 - x0 + Tile - 1) / Tile) * ((y1 - y0 + Tile - 1) / Tile);
            lock (_glock)
            {
                _jobs.Clear();
                CollectCore(x0, y0, x1, y1, gate);
                RunJobs(gate, tiles >= 256);
            }
        }

        /// <summary>
        /// 一次性保证多个矩形区域的梯度（细化阶段用）。
        ///
        /// 为什么必须批量：每个候选各调一次 <see cref="EnsureGradient"/> 时，
        /// 一次 Match 里就是 16×层数 ≈ 64 次独立的 fork/join。实测（L0、5MP、8 线程）：
        /// 16 个 208×208 小矩形要 40ms，而**整层 5M 像素只要 5ms** —— 时间全花在调度上，
        /// 不是算出来的。合并成一次之后，16 个小矩形降到 1.4ms。
        /// </summary>
        public void EnsureGradientMulti(List<(int x0, int y0, int x1, int y1)> rects, float gate)
        {
            if (rects is null || rects.Count == 0) return;
            lock (_glock)
            {
                _jobs.Clear();
                for (int i = 0; i < rects.Count; i++)
                {
                    var r = rects[i];
                    int x0 = Math.Max(0, r.x0), y0 = Math.Max(0, r.y0);
                    int x1 = Math.Min(W, r.x1), y1 = Math.Min(H, r.y1);
                    if (x1 <= x0 || y1 <= y0) continue;
                    CollectCore(x0, y0, x1, y1, gate);
                }
                RunJobs(gate, _jobs.Count >= 8);
            }
        }

        private readonly object _glock = new();

        /// <summary>
        /// 待算 tile 列表（复用缓冲）。<see cref="EnsureGradient"/> 受 <see cref="_glock"/> 串行保护，
        /// 所以这个字段天然只被一个线程用，不需要再上锁。
        /// </summary>
        private readonly List<(int rx0, int ry0, int rx1, int ry1)> _jobs = new();

        /// <summary>把 [x0,x1)×[y0,y1) 里还没算过的连续 tile 段收集进 <see cref="_jobs"/> 并预占标记。</summary>
        private void CollectCore(int x0, int y0, int x1, int y1, float gate)
        {
            InitTiles();
            if (_gate != gate) PrepareGate(gate);

            int ty0 = y0 / Tile, ty1 = (y1 + Tile - 1) / Tile;
            int tx0 = x0 / Tile, tx1 = (x1 + Tile - 1) / Tile;

            for (int ty = ty0; ty < ty1; ty++)
            {
                // 按整块算：块要么全算要么不算，避免「只算了块的一部分却标成已完成」
                int ry0 = ty * Tile, ry1 = Math.Min(H, (ty + 1) * Tile);

                int tx = tx0;
                while (tx < tx1)
                {
                    if (_done[ty * _tw + tx]) { tx++; continue; }

                    int txEnd = tx;
                    while (txEnd < tx1 && !_done[ty * _tw + txEnd]) txEnd++;

                    int rx0 = tx * Tile, rx1 = Math.Min(W, txEnd * Tile);
                    _jobs.Add((rx0, ry0, rx1, ry1));
                    for (int t = tx; t < txEnd; t++) _done[ty * _tw + t] = true;

                    tx = txEnd;
                }
            }
        }

        /// <summary>执行 <see cref="_jobs"/> 里收集到的 tile。各 tile 写的是互不重叠的矩形，可安全并行。</summary>
        private void RunJobs(float gate, bool parallel)
        {
            if (_jobs.Count == 0) return;

            if (!parallel)
            {
                for (int i = 0; i < _jobs.Count; i++)
                {
                    var j = _jobs[i];
                    ImgProc.SobelUnitRect(Gray, W, H, Ux, Uy, gate, j.rx0, j.ry0, j.rx1, j.ry1);
                }
                return;
            }
            var jobs = _jobs;
            Parallel.ForEach(jobs, Par.Opt, j =>
                ImgProc.SobelUnitRect(Gray, W, H, Ux, Uy, gate, j.rx0, j.ry0, j.rx1, j.ry1));
        }

        private float[] _sx = Array.Empty<float>();
        private float[] _sy = Array.Empty<float>();
        private float[] _tmp = Array.Empty<float>();

        /// <summary>当前是否用平滑后的梯度打分（见 <see cref="SmoothGradient"/>）。</summary>
        public bool Smoothed { get; private set; }

        /// <summary>打分实际读取的梯度数组：平滑开启时读平滑缓冲，否则读原始单位梯度。</summary>
        public float[] PX => Smoothed ? _sx : Ux;
        public float[] PY => Smoothed ? _sy : Uy;

        /// <summary>
        /// 把整层的单位梯度场做一次 3×3 盒式平滑，结果写进独立缓冲，<b>不覆盖原始梯度</b>。
        ///
        /// 目的：粗层的分数面是「刀刃峰」—— 位置偏 1 像素，模板点就落到另一条边上，
        /// 方向余弦从 0.8 掉到 0.2，于是隔点采样（stride 2）有一半概率直接跨过峰顶漏检。
        /// 2026-11-01 实测：000.bmp 全角度扫描 stride=2 漏 4/72，stride=1 全过 —— 就是采样跨峰。
        /// 平滑后分数面在位置/角度上都变宽，隔点采样不再漏，代价只是峰值得分略降。
        ///
        /// 为什么必须写独立缓冲：早先的实现是 `Ux = _sx` 原地替换，结果「换帧复用金字塔」时
        /// 第二帧读到的 Ux 已经是上一帧的平滑产物，于是每帧多平滑一次、梯度越来越糊。
        /// 表现是同一张图连续匹配时分数逐帧下降，最后连模板自身都找不到（2.jpg 实测 self=-1）。
        /// </summary>
        public void SmoothGradient(int radius = 1)
        {
            if (W < 3 || H < 3) return;
            int n = W * H;
            if (_sx.Length != n) { _sx = new float[n]; _sy = new float[n]; }
            // 源永远是原始梯度 Ux/Uy，所以多次调用结果完全一致（幂等）
            if (radius < 1)
            {
                if (_sx.Length != Ux.Length) { _sx = new float[Ux.Length]; _sy = new float[Uy.Length]; }
                Array.Copy(Ux, _sx, Ux.Length);
                Array.Copy(Uy, _sy, Uy.Length);
                Smoothed = true;
                return;
            }
            BoxR(Ux, _sx, radius);
            BoxR(Uy, _sy, radius);
            // 平滑会让「单位向量之和」的长度降到 1/3 左右，必须重新归一化：
            // 打分是方向余弦均值，长度掉了分数就整体掉，会直接跌到粗层分数线以下。
            for (int i = 0; i < n; i++)
            {
                float x = _sx[i], y = _sy[i];
                float m2 = x * x + y * y;
                if (m2 < 1e-6f) { _sx[i] = 0; _sy[i] = 0; continue; }
                float inv = 1f / MathF.Sqrt(m2);
                _sx[i] = x * inv;
                _sy[i] = y * inv;
            }
            Smoothed = true;
        }

        /// <summary>(2r+1)² 盒式平均，拆成水平+垂直两趟（O(N·r) 而不是 O(N·r²)）并并行。</summary>
        private void BoxR(float[] src, float[] dst, int r)
        {
            int W = this.W, H = this.H;
            if (r < 1) { Array.Copy(src, dst, src.Length); return; }
            int win = 2 * r + 1;
            float inv = 1f / win;
            if (_tmp.Length != src.Length) _tmp = new float[src.Length];

            // 水平
            Parallel.For(0, H, Par.Opt, y =>
            {
                int row = y * W;
                for (int x = 0; x < W; x++)
                {
                    int x0 = x - r < 0 ? 0 : x - r;
                    int x1 = x + r >= W ? W - 1 : x + r;
                    float a = 0;
                    for (int xx = x0; xx <= x1; xx++) a += src[row + xx];
                    _tmp[row + x] = a * inv;
                }
            });
            // 垂直
            Parallel.For(0, H, Par.Opt, y =>
            {
                int row = y * W;
                int y0 = y - r < 0 ? 0 : y - r;
                int y1 = y + r >= H ? H - 1 : y + r;
                for (int x = 0; x < W; x++)
                {
                    float a = 0;
                    for (int yy = y0; yy <= y1; yy++) a += _tmp[yy * W + x];
                    dst[row + x] = a * inv;
                }
            });
        }
    }

    public List<Level> Levels { get; } = new();

    public static GrayPyramid Build(byte[] gray, int w, int h, int levelCount)
    {
        var p = new GrayPyramid();
        byte[] cur = gray;
        int cw = w, ch = h;
        for (int l = 0; l < levelCount; l++)
        {
            p.Levels.Add(new Level { W = cw, H = ch, Gray = cur, Ux = new float[cw * ch], Uy = new float[cw * ch] });
            if (l == levelCount - 1) break;
            if (cw < 8 || ch < 8) break;
            cur = ImgProc.Downsample2(cur, cw, ch, out cw, out ch);
        }
        return p;
    }

    /// <summary>尺寸没变时复用已有缓冲区重填内容，避免每帧几十 MB 的分配与 GC。</summary>
    public bool Reuse(byte[] gray, int w, int h)
    {
        if (Levels.Count == 0 || Levels[0].W != w || Levels[0].H != h) return false;
        Levels[0].Gray = gray;
        for (int l = 1; l < Levels.Count; l++)
            ImgProc.Downsample2Into(Levels[l - 1].Gray, Levels[l - 1].W, Levels[l - 1].H,
                                    Levels[l].Gray, Levels[l].W, Levels[l].H);
        // 内容换了，之前算好的梯度全部作废
        foreach (var lv in Levels) lv.ResetGradient();
        return true;
    }
}
