using System;
using System.IO;

namespace EdgeMatchTool.Core;

/// <summary>
/// 模板持久化：把建好的 EdgeTemplate 存到磁盘的 data/模板/ 文件夹，固定文件名「模板.json」。
/// 每次创建模板直接覆盖同一个文件（全项目只维护一个模板）；路径不存在时自动创建（文件夹+文件一起建）。
/// 根目录默认在应用程序基目录下（即 exe 所在目录），想放到别处改 <see cref="Root"/> 一处即可。
/// </summary>
public static class TemplateStore
{
    /// <summary>模板保存根目录：&lt;程序目录&gt;/data/模板/。</summary>
    public static string Root => Path.Combine(AppContext.BaseDirectory, "data", "模板");

    /// <summary>唯一的模板文件：&lt;程序目录&gt;/data/模板/模板.json。</summary>
    public static string TemplatePath => Path.Combine(Root, "模板.json");

    /// <summary>确保目录存在（不存在则创建整条路径）。</summary>
    public static void EnsureDir() => Directory.CreateDirectory(Root);

    /// <summary>
    /// 当前激活的模板（内存中）。建模板 / 从磁盘加载时写入。
    /// 与窗体生命周期解耦：关窗、重开、甚至重建窗体都不会丢；重启后变为 null，由 Load 从磁盘兜底。
    /// </summary>
    public static EdgeTemplate? Current { get; set; }

    /// <summary>保存模板（覆盖写入同一个文件）；返回完整保存路径。路径/文件夹/文件均自动创建。</summary>
    public static string Save(EdgeTemplate tpl)
    {
        EnsureDir();
        File.WriteAllText(TemplatePath, tpl.ToJson());
        return TemplatePath;
    }

    /// <summary>加载磁盘上保存的模板，用于内存中没有时（重启后）兜底。无文件或解析失败返回 null。</summary>
    public static EdgeTemplate? Load()
    {
        if (!File.Exists(TemplatePath)) return null;
        try
        {
            var t = EdgeTemplate.FromJson(File.ReadAllText(TemplatePath));
            // 必须回填 Current：调用方写的是 `Current ?? Load()`，不回填的话每次匹配都会
            // 重新读一遍 230KB 的 JSON 再反序列化（实测 5ms/次）——
            // 30fps 产线上就是每帧白扔 5ms，而且模板越大（带掩膜）扔得越多。
            if (t != null) Current = t;
            return t;
        }
        catch { return null; }
    }
}
