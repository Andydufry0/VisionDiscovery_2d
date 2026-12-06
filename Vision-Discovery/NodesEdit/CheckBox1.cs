using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.NodesEdit
{
    internal class CheckBox1 : NodeCheckBox
    {
        public CheckBox1(int StartX = 50, int StartY = 18, int _Width = 120, int _Height = 20)
        {
            this.Text = "Disp";
            // 节点统一 100×70；子控件真实下边 = Top + TitleHeight(30) + Height，必须 ≤ 70
            // => Top + Height ≤ 40。同时限制宽不超出节点。
            int nH = _Height;
            if (nH > 40) nH = 40;
            int nTop = StartY;
            if (nTop + nH > 40) nTop = 40 - nH;
            if (nTop < 0) nTop = 0;
            int nW = _Width;
            if (nW > 100 - StartX) nW = 100 - StartX;
            if (nW < 1) nW = 1;
            this.DisplayRectangle = new Rectangle(StartX, nTop, nW, nH);
        }
    }

    internal class CheckBox2 : NodeCheckBox
    {
        public CheckBox2()
        {
            this.Text = "Disp";
            this.DisplayRectangle = new Rectangle(55, 18, 45, 20);
        }

    }

    public class NodeCheckBox : STNodeControl
    {
        private bool _Checked;

        public bool Checked
        {
            get { return _Checked; }
            set
            {
                _Checked = value;
                this.Invalidate();
            }
        }

        public event EventHandler ValueChanged;
        protected virtual void OnValueChanged(EventArgs e)
        {
            if (this.ValueChanged != null) this.ValueChanged(this, e);
        }

        protected override void OnMouseClick(System.Windows.Forms.MouseEventArgs e)
        {
            base.OnMouseClick(e);
            this.Checked = !this.Checked;
            this.OnValueChanged(new EventArgs());
            // 点击 checkbox 只是切换显示状态，不立即触发窗口显示
            // 需要再次运行（点击 test）后才会根据 checkbox 状态决定是否显示窗口
        }

        protected override void OnPaint(DrawingTools dt)
        {
            //base.OnPaint(dt);
            Graphics g = dt.Graphics;
            // 贴着 Node 右边：把复选框方块绘制到 Node 右边缘处
            int nBoxSize = 15;
            // Node 右边缘相对当前控件原点(Left/Top)的坐标
            int nNodeRight = (this.Owner != null ? this.Owner.Width : this.Width) - this.Left;
            int nBoxX = nNodeRight - nBoxSize;      // 方块左边缘紧贴 Node 右边
            if (nBoxX < 0) nBoxX = 0;
            int nPad = (nBoxSize - 11) / 2;         // 选中色块内缩
            g.FillRectangle(Brushes.Black, nBoxX, 5, nBoxSize, nBoxSize);
            m_sf.Alignment = StringAlignment.Far;
            // 不再绘制 "Disp" 文字，只保留复选框方块
            if (this.Checked)
            {
                g.FillRectangle(Brushes.SpringGreen, nBoxX + nPad, 5 + nPad, 11, 11);
            }
        }
    }


    partial class OpenFileDescriptor : STNodePropertyDescriptor
    {
        private Rectangle m_rect_open;  //需要绘制"打开"按钮的区域
        private StringFormat m_sf;
        public OpenFileDescriptor()
        {
            m_sf = new StringFormat();
            m_sf.Alignment = StringAlignment.Center;
            m_sf.LineAlignment = StringAlignment.Center;
        }

        protected override void OnSetItemLocation()
        {   //当在STNodePropertyGrid上确定此属性需要显示的区域时候
            base.OnSetItemLocation();                   //计算出"打开"按钮需要绘制的区域
            m_rect_open = new Rectangle(
                this.RectangleR.Right - 20,
                this.RectangleR.Top,
                20,
                this.RectangleR.Height);
        }

        protected override void OnMouseClick(System.Windows.Forms.MouseEventArgs e)
        {
            if (m_rect_open.Contains(e.Location))
            {     //点击在"打开"区域 则弹出文件选择框
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "*.*|*.*";
                if (ofd.ShowDialog() != DialogResult.OK) return;
                this.SetValue(ofd.FileName);
            }
            else base.OnMouseClick(e);                //否则默认处理方式 弹出文本输入框
        }

        protected override void OnDrawValueRectangle(DrawingTools dt)
        {
            base.OnDrawValueRectangle(dt);              //在STNodePropertyGrid绘制此属性区域时候将"打开"按钮绘制上去
            dt.Graphics.FillRectangle(Brushes.Gray, m_rect_open);
            dt.Graphics.DrawString("+", this.Control.Font, Brushes.White, m_rect_open, m_sf);
        }
    }

    partial class OpenFolderDescriptor : STNodePropertyDescriptor
    {
        private Rectangle m_rect_open;  //需要绘制"打开"按钮的区域
        private StringFormat m_sf;
        public OpenFolderDescriptor()
        {
            m_sf = new StringFormat();
            m_sf.Alignment = StringAlignment.Center;
            m_sf.LineAlignment = StringAlignment.Center;
        }

        protected override void OnSetItemLocation()
        {   //当在STNodePropertyGrid上确定此属性需要显示的区域时候
            base.OnSetItemLocation();                   //计算出"打开"按钮需要绘制的区域
            m_rect_open = new Rectangle(
                this.RectangleR.Right - 20,
                this.RectangleR.Top,
                20,
                this.RectangleR.Height);
        }

        protected override void OnMouseClick(System.Windows.Forms.MouseEventArgs e)
        {
            if (m_rect_open.Contains(e.Location))
            {
                //点击在"打开"区域 则弹出文件选择框
                // 点击在"打开"区域，则弹出文件夹选择框
                FolderBrowserDialog fbd = new FolderBrowserDialog();
                if (fbd.ShowDialog() != DialogResult.OK) return;
                this.SetValue(fbd.SelectedPath);
            }
            else base.OnMouseClick(e);                //否则默认处理方式 弹出文本输入框
        }

        protected override void OnDrawValueRectangle(DrawingTools dt)
        {
            base.OnDrawValueRectangle(dt);              //在STNodePropertyGrid绘制此属性区域时候将"打开"按钮绘制上去
            dt.Graphics.FillRectangle(Brushes.Gray, m_rect_open);
            dt.Graphics.DrawString("+", this.Control.Font, Brushes.White, m_rect_open, m_sf);
        }
    }

    partial class SaveFileDescriptor : STNodePropertyDescriptor
    {
        private Rectangle m_rect_open;  //需要绘制"打开"按钮的区域
        private StringFormat m_sf;
        public SaveFileDescriptor()
        {
            m_sf = new StringFormat();
            m_sf.Alignment = StringAlignment.Center;
            m_sf.LineAlignment = StringAlignment.Center;
        }

        protected override void OnSetItemLocation()
        {   //当在STNodePropertyGrid上确定此属性需要显示的区域时候
            base.OnSetItemLocation();                   //计算出"打开"按钮需要绘制的区域
            m_rect_open = new Rectangle(
                this.RectangleR.Right - 20,
                this.RectangleR.Top,
                20,
                this.RectangleR.Height);
        }

        protected override void OnMouseClick(System.Windows.Forms.MouseEventArgs e)
        {
            if (m_rect_open.Contains(e.Location))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Title = "Save PointCloud";
                //saveFileDialog.Filter = "PointCloud Files (*.pcd;*.ply;*.obj;*.stl;*.txt)|*.pcd;*.ply;*.obj;*.stl;*.txt|All Files (*.*)|*.*";
                saveFileDialog.InitialDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "PointCloud");
                saveFileDialog.FileName = $"PointCloud_{DateTime.Now:yyyyMMdd_HHmmss}";

                // 显示对话框并检查用户是否指定了文件
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;
                    this.SetValue(filePath);
                }
            }
            else base.OnMouseClick(e);                //否则默认处理方式 弹出文本输入框
        }

        protected override void OnDrawValueRectangle(DrawingTools dt)
        {
            base.OnDrawValueRectangle(dt);              //在STNodePropertyGrid绘制此属性区域时候将"打开"按钮绘制上去
            dt.Graphics.FillRectangle(Brushes.Gray, m_rect_open);
            dt.Graphics.DrawString("+", this.Control.Font, Brushes.White, m_rect_open, m_sf);
        }
    }


}
