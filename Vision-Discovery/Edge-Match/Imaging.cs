using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace EdgeMatchTool.Core;

/// <summary>
/// 位图 / 灰度数组互转。算法核心只吃单通道 uint8、行紧密排列的灰度数据。
/// </summary>
public static class Imaging
{
    /// <summary>任意像素格式 → 8 位灰度数组（BT.601）。</summary>
    public static byte[] ToGray8(Bitmap src, out int width, out int height)
    {
        width = src.Width;
        height = src.Height;

        Bitmap? tmp = null;
        Bitmap work = src;
        if (work.PixelFormat is not (PixelFormat.Format24bppRgb or PixelFormat.Format32bppRgb or PixelFormat.Format32bppArgb))
        {
            tmp = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            using (var g = Graphics.FromImage(tmp))
                g.DrawImage(src, 0, 0, width, height);
            work = tmp;
        }

        var gray = new byte[width * height];
        var rect = new Rectangle(0, 0, width, height);
        var data = work.LockBits(rect, ImageLockMode.ReadOnly, work.PixelFormat);
        try
        {
            int bpp = Image.GetPixelFormatSize(work.PixelFormat) / 8;
            unsafe
            {
                byte* basePtr = (byte*)data.Scan0;
                for (int y = 0; y < height; y++)
                {
                    byte* row = basePtr + (long)y * data.Stride;
                    int dst = y * width;
                    for (int x = 0; x < width; x++)
                    {
                        int i = x * bpp;
                        gray[dst + x] = (byte)((row[i + 2] * 77 + row[i + 1] * 150 + row[i] * 29) >> 8);
                    }
                }
            }
        }
        finally
        {
            work.UnlockBits(data);
            tmp?.Dispose();
        }
        return gray;
    }

    /// <summary>灰度数组 → 24 位位图。</summary>
    public static Bitmap FromGray8(byte[] gray, int width, int height)
    {
        var bmp = new Bitmap(width, height, PixelFormat.Format24bppRgb);
        var data = bmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
        try
        {
            unsafe
            {
                byte* p = (byte*)data.Scan0;
                for (int y = 0; y < height; y++)
                {
                    byte* row = p + (long)y * data.Stride;
                    int src = y * width;
                    for (int x = 0; x < width; x++)
                    {
                        byte v = gray[src + x];
                        row[x * 3] = v;
                        row[x * 3 + 1] = v;
                        row[x * 3 + 2] = v;
                    }
                }
            }
        }
        finally { bmp.UnlockBits(data); }
        return bmp;
    }

    /// <summary>从灰度数组裁出子区域。</summary>
    public static byte[] Crop(byte[] src, int srcW, Rectangle roi)
    {
        int x0 = Math.Max(0, roi.X);
        int y0 = Math.Max(0, roi.Y);
        int x1 = Math.Min(srcW, roi.Right);
        int y1 = Math.Min(src.Length / srcW, roi.Bottom);
        int w = Math.Max(0, x1 - x0);
        int h = Math.Max(0, y1 - y0);
        var dst = new byte[w * h];
        for (int y = 0; y < h; y++)
            Buffer.BlockCopy(src, ((y0 + y) * srcW) + x0, dst, y * w, w);
        return dst;
    }

    /// <summary>读图（不长期占用文件句柄）。</summary>
    public static Bitmap LoadBitmap(string path)
    {
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var tmp = new Bitmap(fs);
        return new Bitmap(tmp);
    }

    /// <summary>
    /// 把整张图绕中心顺时针旋转 deg 度（GDI 正角 = 屏幕顺时针），用于精度验证。
    /// 画布放大到外接矩形，背景填中性灰。
    /// </summary>
    public static Bitmap Rotate(Bitmap src, float deg, Color? background = null)
    {
        double rad = deg * Math.PI / 180.0;
        int w = src.Width, h = src.Height;
        int nw = (int)Math.Ceiling(Math.Abs(w * Math.Cos(rad)) + Math.Abs(h * Math.Sin(rad)));
        int nh = (int)Math.Ceiling(Math.Abs(w * Math.Sin(rad)) + Math.Abs(h * Math.Cos(rad)));

        var dst = new Bitmap(nw, nh, PixelFormat.Format24bppRgb);
        using var g = Graphics.FromImage(dst);
        g.Clear(background ?? Color.FromArgb(0, 0, 0));
        g.TranslateTransform(nw / 2f, nh / 2f);
        g.RotateTransform(deg);
        g.TranslateTransform(-w / 2f, -h / 2f);
        g.DrawImage(src, 0, 0);
        return dst;
    }
}
