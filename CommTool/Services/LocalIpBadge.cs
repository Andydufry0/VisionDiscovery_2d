using System.Drawing;
using System.Windows.Forms;

namespace CommTool.Services;

/// <summary>
/// 客户端页配置行尾巴上的「本机 192.168.1.200」标签 + ↻ 刷新。
/// 客户端页要填的是对方 IP，但扫码扫哪个网段取决于本机地址，
/// 现场插拔网线后得能立刻看到本机 IP 变了（点一下 ↻ 重扫网卡）。
/// </summary>
public static class LocalIpBadge
{
    /// <summary>标签最多显示几个地址，多的收成「+N」</summary>
    private const int MaxShow = 2;

    /// <summary>断链网卡压成一句：以太网 192.168.1.101、蓝牙 169.254.x（跳过 169.254 会更短，但这里要如实显示）</summary>
    private static string Describe(List<(string Nic, string Address)> offline)
        => string.Join("、", offline.Select(v => $"{v.Nic} {v.Address}"));

    /// <summary>
    /// 在表格末尾追一列放标签、再追一列放 ↻ 按钮。
    /// 不动已有列，只往后追加，挤的是最后一列的空隙。
    /// </summary>
    public static void Attach(TableLayoutPanel table, PageLogger log)
    {
        int row = 0;
        int col = table.ColumnCount;

        table.ColumnCount = col + 2;
        while (table.ColumnStyles.Count < table.ColumnCount)
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var label = new Label
        {
            Name = "lblLocalIp",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(12, 3, 2, 3),
            ForeColor = Color.FromArgb(110, 110, 110),
            Text = "本机 -"
        };

        var btn = new Button
        {
            Name = "btnRefreshLocalIp",
            Text = "\uE72C",
            Font = new Font("Segoe MDL2 Assets", 9F),
            Size = new Size(30, 30),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Padding = new Padding(1, 0, 0, 0),
            Margin = new Padding(2, 3, 2, 3),
            Anchor = AnchorStyles.Left,
            UseVisualStyleBackColor = true,
            TabStop = false
        };

        var tip = new ToolTip();
        btn.Tag = tip;                                  //挂住引用，避免被回收
        tip.SetToolTip(btn, "重扫本机网卡，刷新左边的本机 IP（插拔网线后点一下）");

        table.Controls.Add(label, col, row);
        table.Controls.Add(btn, col + 1, row);

        void Refresh(bool writeLog)
        {
            //必须先作废缓存再枚举，否则 1 秒内还会拿旧地址
            NetAddressHelper.Invalidate();
            var list = NetAddressHelper.ListIPv4(forceRefresh: true);
            var offline = NetAddressHelper.ListOfflineIPv4();

            if (list.Count == 0)
            {
                label.Text = offline.Count > 0
                    ? "本机 无可用网卡（" + Describe(offline) + " 未连接）"
                    : "本机 无网络";
                label.ForeColor = Color.FromArgb(190, 0, 0);
            }
            else
            {
                var shown = list.Take(MaxShow).Select(v => v.Address).ToList();
                string text = string.Join("  ", shown);
                if (list.Count > MaxShow) text += $" +{list.Count - MaxShow}";
                label.Text = "本机 " + text;

                //断链网卡上配着的地址也写出来：现场最容易犯的错就是"我设了 192.168.1.101，
                //程序怎么显示 .200"——那个 .101 在没插网线的那张网卡上，绑不上
                if (offline.Count > 0) label.Text += "（" + Describe(offline) + " 未连接）";
                label.ForeColor = offline.Count > 0 ? Color.FromArgb(180, 95, 0) : Color.FromArgb(110, 110, 110);
            }

            //断链网卡上的地址不进标签（不能用来通讯），但要能查到
            tip.SetToolTip(label, offline.Count == 0
                ? label.Text
                : label.Text + "\n断链网卡：" + string.Join("、", offline.Select(v => $"{v.Nic} {v.Address}")));

            if (writeLog)
            {
                var text = list.Count == 0
                    ? "本机没有任何可用 IPv4"
                    : "本机 IP：" + string.Join("、", list.Select(v => v.Address));
                if (offline.Count > 0)
                    text += "；断链网卡：" + string.Join("、", offline.Select(v => $"{v.Nic} {v.Address}"));
                log.Info(text);
            }
        }

        btn.Click += (_, _) => Refresh(writeLog: true);
        Refresh(writeLog: false);
    }
}
