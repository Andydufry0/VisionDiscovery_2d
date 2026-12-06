using System;
using System.Drawing;

namespace EdgeMatchTool.Core;

/// <summary>
/// 匹配结果。
/// 角度约定：图像坐标系 y 轴向下，<see cref="AngleDeg"/> 为「屏幕视觉上的顺时针角度」，
/// 与 GDI+ 的 RotateTransform 正角一致（画框时直接传正角，不要再取负）。
/// </summary>
public sealed class MatchResult
{
    public bool Found { get; init; }
    public float X { get; init; }
    public float Y { get; init; }
    public float AngleDeg { get; init; }
    public float Score { get; init; }
    public float Width { get; init; }
    public float Height { get; init; }
    public float Scale { get; init; } = 1f;

    /// <summary>搜索净耗时（不含金字塔/梯度预处理）。</summary>
    public double SearchMs { get; set; }

    /// <summary>金字塔构建 + 梯度计算耗时，每换一张目标图只做一次。</summary>
    public double PreprocessMs { get; set; }

    /// <summary>末级亚像素收敛耗时。</summary>
    public double SubpixelMs { get; set; }

    /// <summary>整次匹配总耗时（预处理 + 搜索 + 亚像素），这是节点日志应当报的数字。</summary>
    public double TotalMs { get; set; }

    public int Levels { get; set; }
    public int TemplatePoints { get; set; }

    public double ElapsedMs => TotalMs > 0 ? TotalMs : SearchMs + PreprocessMs;

    /// <summary>旋转后的四个角点（原图坐标系），顺序：左上、右上、右下、左下。</summary>
    public PointF[] Corners()
    {
        float hw = Width * Scale / 2f;
        float hh = Height * Scale / 2f;
        double rad = AngleDeg * Math.PI / 180.0;
        float cos = (float)Math.Cos(rad);
        float sin = (float)Math.Sin(rad);

        PointF Rot(float dx, float dy) => new(X + dx * cos - dy * sin, Y + dx * sin + dy * cos);
        return new[] { Rot(-hw, -hh), Rot(hw, -hh), Rot(hw, hh), Rot(-hw, hh) };
    }

    public override string ToString()
        => $"X={X:F2} Y={Y:F2} 角度={AngleDeg:F2}° 分数={Score:F3} 耗时={ElapsedMs:F1}ms";
}
