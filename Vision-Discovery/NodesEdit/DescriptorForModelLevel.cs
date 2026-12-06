using ST.Library.UI.NodeEditor;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Vision_Discovery.NodesEdit
{
    /// <summary>
    /// 模型精度档位属性描述器：点击值区域弹出下拉列表，选择 低/中/高 精度。
    /// 属性类型为 int：0=低精度(最快,V6-Tiny) 1=中精度(V5-CN) 2=高精度(V6-Small)。
    /// </summary>
    public class DescriptorForModelLevel : STNodePropertyDescriptor
    {
        private static readonly string[] LEVELS = new string[] { "V6-Tiny (最快)", "V6-Small", "V5-CN (中英文)", "V5-EN (英文数字)" };

        protected override string GetStringFromValue()
        {
            int v = Clamp(GetIntValue());
            return LEVELS[v];
        }

        protected override object GetValueFromString(string strText)
        {
            if (int.TryParse(strText, out int n)) return Clamp(n);
            for (int i = 0; i < LEVELS.Length; i++)
            {
                string key = LEVELS[i].Split(' ')[0];
                if (strText != null && strText.Contains(key)) return i;
            }
            return 0;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            // 点击值区域：弹出下拉列表选择
            if (base.RectangleR.Contains(e.Location))
            {
                int cur = Clamp(GetIntValue());

                var menu = new ContextMenuStrip();
                menu.ShowImageMargin = false;
                for (int i = 0; i < LEVELS.Length; i++)
                {
                    int idx = i; // 闭包捕获
                    var item = new ToolStripMenuItem(LEVELS[i]);
                    item.Checked = (i == cur);
                    item.CheckOnClick = false;
                    item.Click += (s, ev) =>
                    {
                        this.SetValue(idx, null);
                        this.Invalidate();
                    };
                    menu.Items.Add(item);
                }
                // 在值区域正下方弹出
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
            if (v >= LEVELS.Length) return LEVELS.Length - 1;
            return v;
        }
    }
}
