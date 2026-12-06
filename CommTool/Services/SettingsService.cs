using System.Text.Json;

namespace CommTool.Services;

/// <summary>
/// 通讯工具的参数持久化服务。
/// 每个页面（TCP 客户端、Modbus TCP 服务器等）各自管自己的参数，
/// 这里只负责 JSON 文件的读写和路径管理。
/// 存储位置：Application.UserAppDataPath\CommTool\settings.json（用户级，不污染程序目录）。
/// </summary>
public static class SettingsService
{
    private static readonly string SettingsDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "CommTool");

    private static readonly string SettingsFile = Path.Combine(SettingsDir, "settings.json");

    /// <summary>
    /// 从 JSON 文件加载所有页面的参数。文件不存在时返回空字典（首次运行）。
    /// </summary>
    public static Dictionary<string, Dictionary<string, object>> LoadAll()
    {
        if (!File.Exists(SettingsFile)) return new();

        try
        {
            var json = File.ReadAllText(SettingsFile);
            return JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, object>>>(json) ?? new();
        }
        catch
        {
            return new();
        }
    }

    /// <summary>
    /// 把所有页面的参数保存到 JSON 文件。目录不存在时自动创建。
    /// </summary>
    public static void SaveAll(Dictionary<string, Dictionary<string, object>> allSettings)
    {
        try
        {
            if (!Directory.Exists(SettingsDir)) Directory.CreateDirectory(SettingsDir);

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(allSettings, options);

            // 先写临时文件再整体替换：中途断电不会留下半个 JSON 把全部配置（含自动启动）弄丢
            string tmp = SettingsFile + ".tmp";
            File.WriteAllText(tmp, json);
            File.Move(tmp, SettingsFile, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SettingsService] 保存失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 从字典里读字符串，缺省返回 fallback。
    /// </summary>
    public static string GetString(Dictionary<string, object> dict, string key, string fallback)
    {
        if (dict.TryGetValue(key, out var v) && v is JsonElement el && el.ValueKind == JsonValueKind.String)
            return el.GetString() ?? fallback;
        return fallback;
    }

    /// <summary>
    /// 从字典里读整数，缺省返回 fallback。
    /// </summary>
    public static int GetInt(Dictionary<string, object> dict, string key, int fallback)
    {
        if (dict.TryGetValue(key, out var v) && v is JsonElement el && el.ValueKind == JsonValueKind.Number)
            return el.GetInt32();
        return fallback;
    }

    /// <summary>
    /// 从字典里读布尔，缺省返回 fallback。
    /// </summary>
    public static bool GetBool(Dictionary<string, object> dict, string key, bool fallback)
    {
        if (dict.TryGetValue(key, out var v) && v is JsonElement el)
        {
            if (el.ValueKind == JsonValueKind.True) return true;
            if (el.ValueKind == JsonValueKind.False) return false;
        }
        return fallback;
    }
}
