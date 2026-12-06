using ST.Library.UI.NodeEditor;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Vision_Discovery.NodesEdit
{
    /// <summary>
    /// 颜色模式下拉描述器：白底黑码 / 黑底白码
    /// </summary>
    public class DescriptorForColorMode : STNodePropertyDescriptor
    {
        private static readonly string[] COLOR_MODES = new string[] {
            "白底黑码",
            "黑底白码"
        };

        protected override string GetStringFromValue()
        {
            int v = Clamp(GetIntValue());
            return COLOR_MODES[v];
        }

        protected override object GetValueFromString(string strText)
        {
            if (int.TryParse(strText, out int n)) return Clamp(n);
            for (int i = 0; i < COLOR_MODES.Length; i++)
            {
                if (strText != null && strText.Contains(COLOR_MODES[i])) return i;
            }
            return 0;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (base.RectangleR.Contains(e.Location))
            {
                int cur = Clamp(GetIntValue());

                var menu = new ContextMenuStrip();
                menu.ShowImageMargin = false;
                for (int i = 0; i < COLOR_MODES.Length; i++)
                {
                    int idx = i;
                    var item = new ToolStripMenuItem(COLOR_MODES[i]);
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
                return;
            }
            base.OnMouseClick(e);
        }

        private int GetIntValue()
        {
            try { return Convert.ToInt32(this.GetValue(null)); }
            catch { return 0; }
        }

        private static int Clamp(int v)
        {
            if (v < 0) return 0;
            if (v >= COLOR_MODES.Length) return COLOR_MODES.Length - 1;
            return v;
        }
    }
}
