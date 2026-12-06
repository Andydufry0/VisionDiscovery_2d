using ST.Library.UI.NodeEditor;
using System;
using System.Drawing;
using System.Windows.Forms;
using Vision_Discovery.Nodes_2d.Filter;

namespace Vision_Discovery.NodesEdit
{
    /// <summary>
    /// "滤波类型"属性的下拉描述器：值区域画成一个下拉框的样子（右边一个 ▼），
    /// 点一下弹出下拉菜单，选中值滤波类型。
    /// </summary>
    public class DescriptorForFilterType : STNodePropertyDescriptor
    {
        private static readonly FilterType[] VALUES =
        {
            FilterType.Median,
            FilterType.Mean,
            FilterType.Gaussian,
            FilterType.Bilateral,
        };

        private static readonly string[] TEXTS = { "中值滤波", "均值滤波", "高斯滤波", "双边滤波" };

        private readonly StringFormat m_sf_left;
        private Rectangle m_rect_arrow;

        public DescriptorForFilterType()
        {
            m_sf_left = new StringFormat();
            m_sf_left.Alignment = StringAlignment.Near;
            m_sf_left.LineAlignment = StringAlignment.Center;
            m_sf_left.FormatFlags = StringFormatFlags.NoWrap;
            m_sf_left.Trimming = StringTrimming.EllipsisCharacter;
        }

        protected override void OnSetItemLocation()
        {
            base.OnSetItemLocation();
            //右边留出 ▼ 的区域
            m_rect_arrow = new Rectangle(
                this.RectangleR.Right - 12,
                this.RectangleR.Top + this.RectangleR.Height / 2 - 2,
                8, 5);
        }

        protected override string GetStringFromValue()
        {
            return TEXTS[IndexOf(GetFilterValue())];
        }

        protected override object GetValueFromString(string strText)
        {
            for (int i = 0; i < TEXTS.Length; i++)
            {
                if (string.Equals(TEXTS[i], strText, StringComparison.Ordinal)) return VALUES[i];
            }
            //存档里的值可能是枚举名
            try { return Enum.Parse(this.PropertyInfo.PropertyType, strText, true); }
            catch { return VALUES[0]; }
        }

        protected override void OnDrawValueRectangle(DrawingTools dt)
        {
            Graphics g = dt.Graphics;

            //值背景
            dt.SolidBrush.Color = this.Control.ItemValueBackColor;
            g.FillRectangle(dt.SolidBrush, this.RectangleR);

            //下拉框边框
            Rectangle box = this.RectangleR;
            box.Width--;
            box.Height--;
            g.DrawRectangle(Pens.Gray, box);

            //文字
            Rectangle text = new Rectangle(this.RectangleR.Left + 4, this.RectangleR.Top,
                Math.Max(0, this.RectangleR.Width - 20), this.RectangleR.Height);
            using (SolidBrush br = new SolidBrush(this.Control.ForeColor))
                g.DrawString(GetStringFromValue(), this.Control.Font, br, text, m_sf_left);

            //▼
            g.FillPolygon(Brushes.Gray, new[]
            {
                new Point(m_rect_arrow.Left, m_rect_arrow.Top),
                new Point(m_rect_arrow.Right, m_rect_arrow.Top),
                new Point(m_rect_arrow.Left + m_rect_arrow.Width / 2, m_rect_arrow.Bottom),
            });
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            //整个值区域都能点开下拉
            if (!this.RectangleR.Contains(e.Location))
            {
                base.OnMouseClick(e);
                return;
            }

            FilterType cur = GetFilterValue();

            var menu = new ContextMenuStrip();
            menu.ShowImageMargin = false;
            for (int i = 0; i < VALUES.Length; i++)
            {
                FilterType value = VALUES[i];
                var item = new ToolStripMenuItem(TEXTS[i]);
                item.Checked = value == cur;
                item.CheckOnClick = false;
                item.Click += (s, ev) =>
                {
                    this.SetValue(value, null);
                    this.Invalidate();

                    //类型变了，让属性面板按新的可见性重建下面的属性项
                    var grid = this.Control as STNodePropertyGrid;
                    if (grid != null) grid.RefreshProperties();
                };
                menu.Items.Add(item);
            }
            menu.Show(this.Control, new Point(this.RectangleR.Left, this.RectangleR.Bottom));
        }

        private FilterType GetFilterValue()
        {
            try
            {
                object v = this.GetValue(null);
                if (v is FilterType) return (FilterType)v;
            }
            catch { }
            return VALUES[0];
        }

        private static int IndexOf(FilterType value)
        {
            for (int i = 0; i < VALUES.Length; i++)
                if (VALUES[i] == value) return i;
            return 0;
        }
    }
}
