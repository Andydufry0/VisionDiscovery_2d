using ST.Library.UI.NodeEditor;
using System;
using System.Drawing;
using System.Windows.Forms;
using Vision_Discovery.ImageScr;

namespace Vision_Discovery.NodesEdit
{
    /// <summary>
    /// "来源"属性的下拉描述器：值区域画成一个下拉框的样子（右边一个 ▼），
    /// 点一下弹出下拉菜单，选"相机图片"或"本地图片"。
    /// <para>
    /// 选完之后会调用 <see cref="STNodePropertyGrid.RefreshProperties"/>，
    /// 让属性面板立刻按新的来源重建下面的属性项（相机属性组 / 本地图片属性组）。
    /// </para>
    /// </summary>
    public class DescriptorForSourceType : STNodePropertyDescriptor
    {
        private static readonly ImageSourceType[] VALUES =
        {
            ImageSourceType.Camera,
            ImageSourceType.UsbCamera,
            ImageSourceType.LocalFile,
        };

        private static readonly string[] TEXTS = { "相机", "USB", "本地" };

        private readonly StringFormat m_sf_left;
        private Rectangle m_rect_arrow;

        public DescriptorForSourceType()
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
            return TEXTS[IndexOf(GetSourceValue())];
        }

        protected override object GetValueFromString(string strText)
        {
            for (int i = 0; i < TEXTS.Length; i++)
            {
                if (string.Equals(TEXTS[i], strText, StringComparison.Ordinal)) return VALUES[i];
            }
            //存档里的值可能是枚举名（Camera / LocalFile）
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

            ImageSourceType cur = GetSourceValue();

            var menu = new ContextMenuStrip();
            menu.ShowImageMargin = false;
            for (int i = 0; i < VALUES.Length; i++)
            {
                ImageSourceType value = VALUES[i];
                var item = new ToolStripMenuItem(TEXTS[i]);
                item.Checked = value == cur;
                item.CheckOnClick = false;
                item.Click += (s, ev) =>
                {
                    //枚举属性必须传枚举值，不能传 int
                    this.SetValue(value, null);
                    this.Invalidate();

                    //来源变了，让属性面板按新的可见性重建下面的属性项
                    var grid = this.Control as STNodePropertyGrid;
                    if (grid != null) grid.RefreshProperties();
                };
                menu.Items.Add(item);
            }
            menu.Show(this.Control, new Point(this.RectangleR.Left, this.RectangleR.Bottom));
        }

        private ImageSourceType GetSourceValue()
        {
            try
            {
                object v = this.GetValue(null);
                if (v is ImageSourceType) return (ImageSourceType)v;
            }
            catch { }
            return VALUES[0];
        }

        private static int IndexOf(ImageSourceType value)
        {
            for (int i = 0; i < VALUES.Length; i++)
                if (VALUES[i] == value) return i;
            return 0;
        }
    }
}
