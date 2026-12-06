using ST.Library.UI.NodeEditor;
using System;
using System.Drawing;
using System.Windows.Forms;
using Vision_Discovery.Camera;

namespace Vision_Discovery.NodesEdit
{
    /// <summary>
    /// "固定选项列表"属性的下拉描述器基类：值存成 int（选项下标），
    /// 点击值区域弹出下拉菜单，选中即写入。
    /// <para>派生类只需要提供 <see cref="Options"/>。</para>
    /// </summary>
    public abstract class DescriptorForOptionList : STNodePropertyDescriptor
    {
        /// <summary>下拉里显示的选项文字，下标就是存进属性的值。</summary>
        protected abstract string[] Options { get; }

        protected override string GetStringFromValue()
        {
            string[] opts = Options;
            if (opts == null || opts.Length == 0) return string.Empty;
            return opts[Clamp(GetIntValue(), opts.Length)];
        }

        protected override object GetValueFromString(string strText)
        {
            string[] opts = Options;
            if (opts == null || opts.Length == 0) return 0;

            // 存档里是 int 字符串
            int n;
            if (int.TryParse(strText, out n)) return Clamp(n, opts.Length);
            // 也兼容存成文字的情况
            for (int i = 0; i < opts.Length; i++)
                if (string.Equals(opts[i], strText, StringComparison.Ordinal)) return i;
            return 0;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (!base.RectangleR.Contains(e.Location))
            {
                base.OnMouseClick(e);
                return;
            }

            string[] opts = Options;
            if (opts == null || opts.Length == 0) return;

            int cur = Clamp(GetIntValue(), opts.Length);
            var menu = new ContextMenuStrip();
            menu.ShowImageMargin = false;
            for (int i = 0; i < opts.Length; i++)
            {
                int idx = i;
                var item = new ToolStripMenuItem(opts[i]);
                item.Checked = (i == cur);
                item.CheckOnClick = false;
                item.Click += (s, ev) =>
                {
                    this.SetValue(idx, null);
                    this.Invalidate();
                };
                menu.Items.Add(item);
            }
            menu.Show(this.Control, new Point(base.RectangleR.Left, base.RectangleR.Bottom));
        }

        private int GetIntValue()
        {
            try { return Convert.ToInt32(this.GetValue(null)); }
            catch { return 0; }
        }

        private static int Clamp(int v, int len)
        {
            if (v < 0) return 0;
            if (v >= len) return len - 1;
            return v;
        }
    }

    /// <summary>USB 相机序号下拉：相机0 / 相机1。</summary>
    public class DescriptorForUsbIndex : DescriptorForOptionList
    {
        private static readonly string[] TEXTS = { "相机0（第一个）", "相机1（第二个）" };
        protected override string[] Options { get { return TEXTS; } }
    }

    /// <summary>USB 相机分辨率下拉（选项与 <see cref="UsbCameraService.ResolutionNames"/> 一一对应）。</summary>
    public class DescriptorForUsbResolution : DescriptorForOptionList
    {
        protected override string[] Options { get { return UsbCameraService.ResolutionNames; } }
    }
}
