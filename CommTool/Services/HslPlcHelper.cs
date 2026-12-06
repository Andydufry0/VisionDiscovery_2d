using HslCommunication;
using HslCommunication.Core;
using System.Windows.Forms;

namespace CommTool.Services;

/// <summary>
/// HslCommunication PLC 页面公共操作：类型化读写、结果表格填充。
/// 三菱 MelsecMcNet / 欧姆龙 OmronFinsNet 均实现 IReadWriteNet，读写逻辑完全一致，
/// 抽取到此避免两个页面维护同一份 switch 代码。连接/断开由页面直接用具体类完成。
/// </summary>
public static class HslPlcHelper
{
    /// <summary>页面支持的数据类型（与下拉框条目一致）。</summary>
    public static readonly string[] Types = { "Int16", "UInt16", "Int32", "UInt32", "Float", "Bool" };

    /// <summary>按类型读取并填充结果表格。</summary>
    public static void ReadIntoGrid(IReadWriteNet plc, string type, string addr, ushort count, DataGridView dgv, PageLogger log)
    {
        dgv.Rows.Clear();
        switch (type)
        {
            case "Int16":
            {
                var r = plc.ReadInt16(addr, count);
                if (r.IsSuccess) Fill(dgv, addr, r.Content!); else log.Error($"读取失败: {r.Message}");
                break;
            }
            case "UInt16":
            {
                var r = plc.ReadUInt16(addr, count);
                if (r.IsSuccess) Fill(dgv, addr, r.Content!); else log.Error($"读取失败: {r.Message}");
                break;
            }
            case "Int32":
            {
                var r = plc.ReadInt32(addr, count);
                if (r.IsSuccess) Fill(dgv, addr, r.Content!); else log.Error($"读取失败: {r.Message}");
                break;
            }
            case "UInt32":
            {
                var r = plc.ReadUInt32(addr, count);
                if (r.IsSuccess) Fill(dgv, addr, r.Content!); else log.Error($"读取失败: {r.Message}");
                break;
            }
            case "Float":
            {
                var r = plc.ReadFloat(addr, count);
                if (r.IsSuccess) Fill(dgv, addr, r.Content!); else log.Error($"读取失败: {r.Message}");
                break;
            }
            case "Bool":
            {
                var r = plc.ReadBool(addr, count);
                if (r.IsSuccess) Fill(dgv, addr, r.Content!, v => v ? "ON" : "OFF"); else log.Error($"读取失败: {r.Message}");
                break;
            }
            default:
                log.Error($"不支持的数据类型: {type}");
                return;
        }
        log.Recv($"读取 {addr} x{count} ({type}) 成功");
    }

    /// <summary>按类型把文本写入 PLC。</summary>
    public static OperateResult WriteValue(IReadWriteNet plc, string type, string addr, string text)
    {
        switch (type)
        {
            case "Int16":
                return short.TryParse(text, out var s) ? plc.Write(addr, s) : Fail(nameof(Int16));
            case "UInt16":
                return ushort.TryParse(text, out var us) ? plc.Write(addr, us) : Fail(nameof(UInt16));
            case "Int32":
                return int.TryParse(text, out var i) ? plc.Write(addr, i) : Fail(nameof(Int32));
            case "UInt32":
                return uint.TryParse(text, out var u) ? plc.Write(addr, u) : Fail(nameof(UInt32));
            case "Float":
                return float.TryParse(text, out var f) ? plc.Write(addr, f) : Fail("Float");
            case "Bool":
            {
                // 支持 1/0、true/false、on/off（不区分大小写）
                var t = text.Trim();
                if (t is "1" || t.Equals("true", StringComparison.OrdinalIgnoreCase) || t.Equals("on", StringComparison.OrdinalIgnoreCase))
                    return plc.Write(addr, true);
                if (t is "0" || t.Equals("false", StringComparison.OrdinalIgnoreCase) || t.Equals("off", StringComparison.OrdinalIgnoreCase))
                    return plc.Write(addr, false);
                return Fail("Bool（可用 true/false、1/0、on/off）");
            }
            default:
                return new OperateResult($"不支持的数据类型: {type}");
        }
    }

    private static OperateResult Fail(string type) => new OperateResult($"值不是有效的 {type}");

    private static void Fill<T>(DataGridView dgv, string addr, T[] values, Func<T, string>? fmt = null)
    {
        for (var i = 0; i < values.Length; i++)
            dgv.Rows.Add($"{addr}+{i}", fmt == null ? values[i]! : fmt(values[i]));
    }
}
