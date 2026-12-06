// C# 对照 harness：与 C++ 版 bench 相同的口径（同一模板 JSON、同一图片、
// 相同的灰度化方式），用于拿 C# 版的真实基准数据。
using OpenCvSharp;
using EdgeMatchTool.Core;

string tplPath = null;
var images = new List<string>();
int repeat = 1, warmup = 1;
double minScore = 0.70, angleStart = -180, angleExtent = 360, edgeThreshold = 40, greediness = 0.9, coarseStep = 6;
bool buildMode = false, saveTpl = false;
string saveTplPath = null;
double bx = 0, by = 0, bAngle = 0;
int bw = 0, bh = 0;

for (int i = 0; i < args.Length; i++)
{
    string a = args[i];
    switch (a)
    {
        case "--repeat": repeat = Math.Max(1, int.Parse(args[++i])); break;
        case "--warmup": warmup = Math.Max(0, int.Parse(args[++i])); break;
        case "--minscore": minScore = double.Parse(args[++i]); break;
        case "--angle-start": angleStart = double.Parse(args[++i]); break;
        case "--angle-extent": angleExtent = double.Parse(args[++i]); break;
        case "--edge-threshold": edgeThreshold = double.Parse(args[++i]); break;
        case "--greediness": greediness = double.Parse(args[++i]); break;
        case "--coarse-step": coarseStep = double.Parse(args[++i]); break;
        case "--save-template": { saveTpl = true; saveTplPath = args[++i]; break; }
        case "--build":
            buildMode = true;
            var parts = args[++i].Split(',');
            bx = double.Parse(parts[0]); by = double.Parse(parts[1]);
            bw = int.Parse(parts[2]); bh = int.Parse(parts[3]);
            bAngle = double.Parse(parts[4]);
            break;
        default:
            if (tplPath == null && !buildMode) tplPath = a;
            else images.Add(a);
            break;
    }
}

if (images.Count == 0) { Console.WriteLine("用法: edge_match_ref <模板.json> <图片...> [选项]"); return 1; }

// ---- 读图（与 C++ bench / 节点 GetGray 相同的三件事：8U / 灰度 / 连续）----
byte[] GrayOf(string path, out int w, out int h)
{
    using var img = Cv2.ImRead(path, ImreadModes.Unchanged);
    if (img.Empty()) throw new Exception("无法读取图片：" + path);
    Mat work = img;
    bool owning = false;   // work 是否指向需要自己释放的临时 Mat（img 由 using 管）
    if (work.Depth() != MatType.CV_8U)
    {
        double scale = work.Depth() == MatType.CV_16U ? 1.0 / 256.0 : 255.0;
        var conv = new Mat();
        Cv2.ConvertScaleAbs(work, conv, scale);
        work = conv; owning = true;
    }
    if (work.Channels() != 1)
    {
        var gray = new Mat();
        if (work.Channels() == 2) Cv2.ExtractChannel(work, gray, 0);
        else Cv2.CvtColor(work, gray, work.Channels() >= 4 ? ColorConversionCodes.BGRA2GRAY : ColorConversionCodes.BGR2GRAY);
        if (owning) work.Dispose();
        work = gray; owning = true;
    }
    if (!work.IsContinuous())
    {
        var cont = work.Clone();
        if (owning) work.Dispose();
        work = cont; owning = true;
    }
    w = work.Cols; h = work.Rows;
    var data = new byte[w * h];
    System.Runtime.InteropServices.Marshal.Copy(work.Data, data, 0, data.Length);
    if (owning) work.Dispose();
    return data;
}

byte[] gray = GrayOf(images[0], out int w, out int h);
Console.WriteLine($"图片: {images[0]} ({w}x{h})");

// ---- 模板 ----
EdgeTemplate tpl;
if (buildMode)
{
    Console.WriteLine($"现场建模板: center=({bx:0},{by:0}) size={bw}x{bh} angle={bAngle:0.0}°");
    var roi = RoiCrop.CropRotated(gray, w, h, (float)bx, (float)by, bw, bh, (float)bAngle, out int rw, out int rh);
    tpl = EdgeTemplate.Build(roi, rw, rh, new EdgeTemplate.Options { EdgeThreshold = (float)edgeThreshold });
    tpl.TplCenterX = (float)bx; tpl.TplCenterY = (float)by;
    if (saveTpl)
    {
        System.IO.File.WriteAllText(saveTplPath, tpl.ToJson());
        Console.WriteLine($"模板已保存: {saveTplPath}");
    }
}
else
{
    tpl = EdgeTemplate.FromJson(File.ReadAllText(tplPath));
    Console.WriteLine($"模板: ROI={tpl.RoiW}x{tpl.RoiH} 中心=({tpl.TplCenterX:0},{tpl.TplCenterY:0}) 层={tpl.Levels.Count} 第0层点数={tpl.Levels[0].Count}{(tpl.HasMask ? "（带掩膜）" : "")}");
}

var opt = new EdgeMatcher.Options
{
    MinScore = (float)minScore,
    AngleStart = angleStart,
    AngleExtent = angleExtent,
    EdgeThreshold = (float)edgeThreshold,
    Greediness = (float)greediness,
    CoarseAngleStep = coarseStep,
};
var matcher = new EdgeMatcher(tpl, opt);

int found = 0;
var times = new List<double>();
double fScore = 0, fAngle = 0, fX = 0, fY = 0;

for (int im = 0; im < images.Count; im++)
{
    if (im > 0)
    {
        gray = GrayOf(images[im], out w, out h);
        Console.WriteLine($"图片: {images[im]} ({w}x{h})");
    }
    for (int r = 0; r < warmup + repeat; r++)
    {
        var res = matcher.Match(gray, w, h);
        bool isWarmup = r < warmup;
        if (!isWarmup)
        {
            if (res != null && res.Found)
                Console.WriteLine($"  [{r - warmup}] 找到  分数={res.Score:F3} 角度={res.AngleDeg:F2}° 位置=({res.X:F1},{res.Y:F1})  耗时={res.TotalMs:F1}ms（粗扫 {matcher.CoarseMs:F1} / 细化 {matcher.RefineMs:F1} / 梯度 {matcher.GradMs:F1} / 亚像素 {matcher.SubpixelMs:F1}）");
            else if (res != null)
                Console.WriteLine($"  [{r - warmup}] 未找到（最高分 {res.Score:F3} < 阈值 {opt.MinScore:F2}）  耗时={res.TotalMs:F1}ms  [diag 层={matcher.DiagLvTop} 粗层点={matcher.DiagTopPoints} 粗扫原始={matcher.DiagCoarseRaw} NMS后={matcher.DiagCoarseKept}]");
            else
                Console.WriteLine($"  [{r - warmup}] 无候选（{matcher.LastError ?? "-"}）  耗时={matcher.TotalMs:F1}ms  [diag 层={matcher.DiagLvTop} 粗层点={matcher.DiagTopPoints} 粗扫原始={matcher.DiagCoarseRaw} NMS后={matcher.DiagCoarseKept}]");
            if (!string.IsNullOrEmpty(matcher.LastWarning))
                Console.WriteLine($"      警告: {matcher.LastWarning}");
            times.Add(res?.TotalMs ?? matcher.TotalMs);
            if (res != null && res.Found)
            {
                found++;
                if (found == 1) { fScore = res.Score; fAngle = res.AngleDeg; fX = res.X; fY = res.Y; }
            }
        }
    }
}

Console.WriteLine();
Console.WriteLine($"---- C# 版汇总（{times.Count} 次有效运行，预热 {warmup} 次）----");
Console.WriteLine($"找到率   : {found}/{times.Count}");
Console.WriteLine($"总耗时   : 平均 {times.Average():F2}ms  最小 {times.Min():F2}ms  最大 {times.Max():F2}ms");
if (found > 0)
    Console.WriteLine($"首次结果 : 分数={fScore:F4} 角度={fAngle:F2}° 位置=({fX:F1},{fY:F1})");
return 0;
