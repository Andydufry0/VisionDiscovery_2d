using ST.Library.UI.NodeEditor;
using System;
using System.Drawing;
using System.Windows.Forms;
using Vision_Discovery.Camera;

namespace Vision_Discovery.NodesEdit
{
    /// <summary>
    /// 属性面板里的"设置"按钮：点击打开相机设置窗口（整窗，和 HIK Camera 的主窗口一致）。
    /// 窗口关掉只是隐藏，相机保持连接、保持已选触发方式。
    /// </summary>
    public class DescriptorForCameraSetting : STNodePropertyDescriptor
    {
        private Rectangle m_rect;
        private readonly StringFormat m_sf;

        public DescriptorForCameraSetting()
        {
            m_sf = new StringFormat();
            m_sf.Alignment = StringAlignment.Center;
            m_sf.LineAlignment = StringAlignment.Center;
            //说明文字不换行：放不下就用省略号，避免"口"字折到下一行悬空
            m_sf.FormatFlags = StringFormatFlags.NoWrap;
            m_sf.Trimming = StringTrimming.EllipsisCharacter;
        }

        protected override void OnSetItemLocation()
        {
            base.OnSetItemLocation();
            m_rect = ButtonRect(this.RectangleR, 62);
        }

        protected override string GetStringFromValue() { return "打开相机设置窗口"; }
        protected override object GetValueFromString(string strText) { return false; }
        protected override byte[] GetBytesFromValue() { return null; }

        protected override void OnDrawValueRectangle(DrawingTools dt)
        {
            Graphics g = dt.Graphics;
            dt.SolidBrush.Color = this.Control.ItemValueBackColor;
            g.FillRectangle(dt.SolidBrush, this.RectangleR);

            dt.SolidBrush.Color = Color.FromArgb(210, Color.DodgerBlue);
            g.FillRectangle(dt.SolidBrush, m_rect);
            g.DrawRectangle(Pens.White, m_rect);
            g.DrawString("设置", this.Control.Font, Brushes.White, m_rect, m_sf);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (m_rect.Contains(e.Location))
            {
                HikCameraService.ShowSettingWindow(this.Control);
                return;
            }
            base.OnMouseClick(e);
        }

        internal static Rectangle ButtonRect(Rectangle valueRect, int preferredWidth)
        {
            int w = preferredWidth;
            if (w > valueRect.Width - 4) w = Math.Max(16, valueRect.Width - 4);
            int h = Math.Max(12, valueRect.Height - 3);
            return new Rectangle(valueRect.Left + 2, valueRect.Top + 1, w, h);
        }
    }

    /// <summary>只读文本属性：点它不会弹输入框，纯粹用来显示状态。</summary>
    public class DescriptorForReadOnlyText : STNodePropertyDescriptor
    {
        private readonly StringFormat m_sf;

        public DescriptorForReadOnlyText()
        {
            m_sf = new StringFormat();
            m_sf.Alignment = StringAlignment.Near;
            m_sf.LineAlignment = StringAlignment.Center;
            m_sf.FormatFlags = StringFormatFlags.NoWrap;
            m_sf.Trimming = StringTrimming.EllipsisCharacter;
        }

        protected override void OnDrawValueRectangle(DrawingTools dt)
        {
            Graphics g = dt.Graphics;
            dt.SolidBrush.Color = this.Control.ItemValueBackColor;
            g.FillRectangle(dt.SolidBrush, this.RectangleR);
            using (SolidBrush br = new SolidBrush(Color.FromArgb(200, Color.Gold)))
                g.DrawString(GetStringFromValue(), this.Control.Font, br, this.RectangleR, m_sf);
        }

        /// <summary>纯显示用，不往画布文件里存。</summary>
        protected override byte[] GetBytesFromValue() { return null; }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            // 只读，不弹输入框
        }
    }
}
