using ST.Library.UI.NodeEditor;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Vision_Discovery.NodesEdit
{
    /// <summary>
    /// 二维码类型属性描述器：点击值区域弹出下拉列表，显示中文名称。
    /// 属性类型为 int：0=QR Code 1=DataMatrix 2=Aztec 3=PDF417 4=全部
    /// </summary>
    public class DescriptorForQRCodeType : STNodePropertyDescriptor
    {
        private static readonly string[] TYPES = new string[] 
        { 
            "QR Code (标准二维码)", 
            "DataMatrix (点阵码)", 
            "Aztec (阿兹特克码)", 
            "PDF417", 
            "全部类型" 
        };

        protected override string GetStringFromValue()
        {
            int v = Clamp(GetIntValue());
            return TYPES[v];
        }

        protected override object GetValueFromString(string strText)
        {
            if (int.TryParse(strText, out int n)) return Clamp(n);
            for (int i = 0; i < TYPES.Length; i++)
            {
                string key = TYPES[i].Split(' ')[0];
                if (strText != null && strText.Contains(key)) return i;
            }
            return 4; // 默认"全部类型"
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            // 点击值区域：弹出下拉列表选择
            if (base.RectangleR.Contains(e.Location))
            {
                int cur = Clamp(GetIntValue());

                var menu = new ContextMenuStrip();
                menu.ShowImageMargin = false;
                for (int i = 0; i < TYPES.Length; i++)
                {
                    int idx = i; // 闭包捕获
                    var item = new ToolStripMenuItem(TYPES[i]);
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
            catch { return 4; } // 默认"全部类型"
        }

        private static int Clamp(int v)
        {
            if (v < 0) return 0;
            if (v >= TYPES.Length) return TYPES.Length - 1;
            return v;
        }
    }
}
