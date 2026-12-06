using System.Drawing;
using System.Windows.Forms;

namespace CommTool.Services;

/// <summary>
/// 往已经排好的 TableLayoutPanel 里插一列的通用动作。
/// 只在运行时改，不动 Designer：目标是「在某个控件右边插一格，把已有的按钮挪进去」。
/// </summary>
public static class TableLayoutUtil
{
    /// <summary>把按钮统一成项目里的图标按钮样式（MDL2 刷新图标、30x30、居中）。</summary>
    public static void StyleIconButton(Button btn)
    {
        btn.AutoSize = false;
        btn.Size = new Size(30, 30);
        btn.Font = new Font("Segoe MDL2 Assets", 9F);
        btn.Text = "\uE72C";
        btn.Padding = new Padding(1, 0, 0, 0);
        btn.Margin = new Padding(4, 3, 2, 3);
        btn.TextAlign = ContentAlignment.MiddleCenter;
        btn.Anchor = AnchorStyles.Left;
        btn.TabStop = false;
    }

    /// <summary>
    /// 在 <paramref name="anchor"/> 的右边插一列，把 <paramref name="button"/> 挪到那一格
    /// （<paramref name="row"/> 指定放在哪一行）。
    /// <para>注意：插列会影响所有行——同一行右侧的控件整体右移一格；
    /// 跨列控件（如地址栏 TextBox）的 ColumnSpan 会自动 +1，保持原来的横向覆盖范围。</para>
    /// </summary>
    public static void InsertButtonRightOf(TableLayoutPanel table, Control anchor, Control button, int row)
    {
        int col = table.GetColumn(anchor) + 1;

        //先把按钮从表格里摘出来，免得它跟着一起被右移
        table.Controls.Remove(button);

        //跨列控件：起点在插入点左边、且覆盖到插入点或更远的，span 补 1
        var spanning = new List<(Control Ctl, int Span)>();
        foreach (Control c in table.Controls)
        {
            int span = table.GetColumnSpan(c);
            if (span <= 1) continue;
            int start = table.GetColumn(c);
            if (start < col && start + span > col) spanning.Add((c, span));
        }

        foreach (Control c in table.Controls)
        {
            int cc = table.GetColumn(c);
            if (cc >= col) table.SetColumn(c, cc + 1);
        }

        foreach (var (ctl, span) in spanning)
            table.SetColumnSpan(ctl, span + 1);

        //列数 +1，并把末尾那一列的样式挪到插入位置
        int last = table.ColumnStyles.Count;
        table.ColumnCount = last + 1;
        while (table.ColumnStyles.Count < table.ColumnCount)
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        int tail = table.ColumnStyles.Count - 1;
        var style = table.ColumnStyles[tail];
        table.ColumnStyles.RemoveAt(tail);
        table.ColumnStyles.Insert(col, style);
        table.ColumnCount = table.ColumnStyles.Count;

        table.Controls.Add(button, col, row);
    }
}
