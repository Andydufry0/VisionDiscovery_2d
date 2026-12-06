using ST.Library.UI.NodeEditor;
using System;
using System.Drawing;
using System.Windows.Forms;
using Vision_Discovery.Nodes_2d.Region;

namespace Vision_Discovery.NodesEdit
{
    /// <summary>
    /// "掩膜类型"属性的下拉描述器。
    /// </summary>
    public class DescriptorForMaskType : STNodePropertyDescriptor
    {
        private static readonly MaskType[] VALUES =
        {
            MaskType.Circle,
            MaskType.Rect,
            MaskType.Polygon,
        };

        private static readonly string[] TEXTS = { "圆形", "矩形", "多边形" };

        private readonly StringFormat m_sf_left;
        private Rectangle m_rect_arrow;

        public DescriptorForMaskType()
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
            m_rect_arrow = new Rectangle(
                this.RectangleR.Right - 12,
                this.RectangleR.Top + this.RectangleR.Height / 2 - 2,
                8, 5);
        }

        protected override string GetStringFromValue()
        {
            return TEXTS[IndexOf(GetMaskValue())];
        }

        protected override object GetValueFromString(string strText)
        {
            for (int i = 0; i < TEXTS.Length; i++)
            {
                if (string.Equals(TEXTS[i], strText, StringComparison.Ordinal)) return VALUES[i];
            }
            try { return Enum.Parse(this.PropertyInfo.PropertyType, strText, true); }
            catch { return VALUES[0]; }
        }

        protected override void OnDrawValueRectangle(DrawingTools dt)
        {
            Graphics g = dt.Graphics;
            dt.SolidBrush.Color = this.Control.ItemValueBackColor;
            g.FillRectangle(dt.SolidBrush, this.RectangleR);

            Rectangle box = this.RectangleR;
            box.Width--;
            box.Height--;
            g.DrawRectangle(Pens.Gray, box);

            Rectangle text = new Rectangle(this.RectangleR.Left + 4, this.RectangleR.Top,
                Math.Max(0, this.RectangleR.Width - 20), this.RectangleR.Height);
            using (SolidBrush br = new SolidBrush(this.Control.ForeColor))
                g.DrawString(GetStringFromValue(), this.Control.Font, br, text, m_sf_left);

            g.FillPolygon(Brushes.Gray, new[]
            {
                new Point(m_rect_arrow.Left, m_rect_arrow.Top),
                new Point(m_rect_arrow.Right, m_rect_arrow.Top),
                new Point(m_rect_arrow.Left + m_rect_arrow.Width / 2, m_rect_arrow.Bottom),
            });
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (!this.RectangleR.Contains(e.Location))
            {
                base.OnMouseClick(e);
                return;
            }

            MaskType cur = GetMaskValue();

            var menu = new ContextMenuStrip();
            menu.ShowImageMargin = false;
            for (int i = 0; i < VALUES.Length; i++)
            {
                MaskType value = VALUES[i];
                var item = new ToolStripMenuItem(TEXTS[i]);
                item.Checked = value == cur;
                item.CheckOnClick = false;
                item.Click += (s, ev) =>
                {
                    this.SetValue(value, null);
                    this.Invalidate();
                    var grid = this.Control as STNodePropertyGrid;
                    if (grid != null) grid.RefreshProperties();
                };
                menu.Items.Add(item);
            }
            menu.Show(this.Control, new Point(this.RectangleR.Left, this.RectangleR.Bottom));
        }

        private MaskType GetMaskValue()
        {
            try
            {
                object v = this.GetValue(null);
                if (v is MaskType) return (MaskType)v;
            }
            catch { }
            return VALUES[0];
        }

        private static int IndexOf(MaskType value)
        {
            for (int i = 0; i < VALUES.Length; i++)
                if (VALUES[i] == value) return i;
            return 0;
        }
    }
}
