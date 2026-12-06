using System;
using System.Runtime.InteropServices;
using OpenCvSharp;

namespace EdgeMatchTool.Core;

/// <summary>
/// 按「旋转矩形」从原图裁出模板区域并转正，可选外扩一圈上下文。
///
/// 抽成独立类的理由：模板编辑器建模板用 <see cref="CropRotated"/>，掩膜编辑器画掩膜用
/// <see cref="CropRotatedPadded"/>（多一圈上下文），两者**必须逐像素同一套口径** ——
/// 掩膜的坐标系就是这张 ROI 图，差一个像素，模板点就会被按错位置裁掉，
/// 现场看到的现象是「加了掩膜精度反而下降」，根本想不到是裁剪口径不同。
/// 放在同一个私有实现后面，就不会有人各写一套。
/// </summary>
public static class RoiCrop
{
    /// <summary>
    /// 裁出旋转矩形区域并转正（无外扩）。返回行连续灰度字节数组；区域非法返回 null。
    /// </summary>
    public static byte[] CropRotated(byte[] gray, int w, int h,
                                     float cx, float cy, int rw, int rh, float angleDeg,
                                     out int outW, out int outH)
        => Crop(gray, w, h, cx, cy, rw, rh, angleDeg, 0,
                out outW, out outH, out _, out _, out _, out _);

    /// <summary>
    /// 同上，但输出图在 ROI 四周多留 <paramref name="pad"/> 像素的上下文。
    /// <paramref name="rx"/>/<paramref name="ry"/> 返回 ROI 在输出图中的左上角偏移。
    /// </summary>
    public static byte[] CropRotatedPadded(byte[] gray, int w, int h,
                                           float cx, float cy, int rw, int rh, float angleDeg, int pad,
                                           out int outW, out int outH,
                                           out int rx, out int ry, out int roiW, out int roiH)
        => Crop(gray, w, h, cx, cy, rw, rh, angleDeg, pad,
                out outW, out outH, out rx, out ry, out roiW, out roiH);

    private static byte[] Crop(byte[] gray, int w, int h,
                               float cx, float cy, int rw, int rh, float angleDeg, int pad,
                               out int outW, out int outH,
                               out int rx, out int ry, out int roiW, out int roiH)
    {
        outW = 0; outH = 0; rx = 0; ry = 0; roiW = 0; roiH = 0;
        if (gray == null || w <= 0 || h <= 0 || gray.Length < w * h) return null;

        using var src = new Mat(h, w, MatType.CV_8UC1);
        Marshal.Copy(gray, 0, src.Data, w * h);

        int w0 = Math.Max(4, rw), h0 = Math.Max(4, rh);
        if (pad < 0) pad = 0;

        // OpenCV 的 getRotationMatrix2D(center, +angle) 可把方向角为 angle 的边转成水平
        // （按矩阵定义推导验证）。BorderTypes.Replicate：旋转后原图外的那一角用边缘像素补，
        // 掩膜编辑器里看起来是连续画面，而不是一圈黑边。
        using var M = Cv2.GetRotationMatrix2D(new Point2f(cx, cy), angleDeg, 1.0);
        using var rotated = new Mat();
        Cv2.WarpAffine(src, rotated, M, new OpenCvSharp.Size(w, h),
            InterpolationFlags.Linear, BorderTypes.Replicate);

        var full = new OpenCvSharp.Rect(0, 0, rotated.Cols, rotated.Rows);
        var roi = new OpenCvSharp.Rect(
            (int)Math.Round(cx - w0 / 2.0),
            (int)Math.Round(cy - h0 / 2.0),
            w0, h0);
        // 注意：OpenCvSharp 的 Rect.Intersect 是**返回新矩形**，不是原地修改。
        // 原来写成 `roi.Intersect(full);` 等于什么都没做，矩形压到图像边界时
        // `new Mat(rotated, roi)` 直接抛 "0 <= roi.x && ..." 异常 —— 现场表现为点「掩膜」
        // 或「创建模板」时弹一个英文红叉异常框。
        roi = roi.Intersect(full);
        if (roi.Width < 4 || roi.Height < 4) return null;

        roiW = roi.Width; roiH = roi.Height;

        var rect = new OpenCvSharp.Rect(roi.X - pad, roi.Y - pad, roi.Width + 2 * pad, roi.Height + 2 * pad);
        rect = rect.Intersect(full);
        // 外扩后不可能比 ROI 本身还小（上面的 Intersect 只会裁掉画布外的部分），这里只是防御
        if (rect.Width < roi.Width || rect.Height < roi.Height) return null;

        // ROI 是原图视图、行不连续，必须 Clone 成独立连续 Mat 再拷字节
        using var cropped = new Mat(rotated, rect).Clone();
        var bytes = new byte[cropped.Rows * cropped.Cols];
        Marshal.Copy(cropped.Data, bytes, 0, bytes.Length);

        outW = cropped.Cols; outH = cropped.Rows;
        rx = roi.X - rect.X; ry = roi.Y - rect.Y;
        return bytes;
    }
}
