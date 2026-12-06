using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vision_Discovery.NodesEdit
{
    /// <summary>
    /// 二值化器类型下拉描述器
    /// </summary>
    public class DescriptorForBinarizer : STNodePropertyDescriptor
    {
        private static readonly string[] BINARIZERS = new string[] {
            "HybridBinarizer (自适应局部阈值，适合光照不均)",
            "GlobalHistogramBinarizer (全局阈值，对某些DataMatrix更有效)"
        };

        protected override string GetStringFromValue()
        {
            int v = Clamp(GetIntValue());
            return BINARIZERS[v];
        }

        protected override object GetValueFromString(string strText)
        {
            if (int.TryParse(strText, out int n)) return Clamp(n);
            for (int i = 0; i < BINARIZERS.Length; i++)
            {
                string key = BINARIZERS[i].Split(' ')[0];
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
                for (int i = 0; i < BINARIZERS.Length; i++)
                {
                    int idx = i; // 闭包捕获
                    var item = new ToolStripMenuItem(BINARIZERS[i]);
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
            if (v >= BINARIZERS.Length) return BINARIZERS.Length - 1;
            return v;
        }
    }
}
