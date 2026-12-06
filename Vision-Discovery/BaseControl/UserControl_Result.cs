using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vision_Discovery.BaseControl
{
    public partial class UserControl_Result : UserControl
    {
        RichTextBox retText;
        public UserControl_Result()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            CreateGroupBox();
        }
        private void CreateGroupBox()
        {
            GroupBox resultGroupBox = new GroupBox()
            {
                Dock = DockStyle.Fill,
                Text = "Result",

            };

            // 初始化 RichTextBox 控件
            RichTextBox retText = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None
            };
            resultGroupBox.Controls.Add(retText);
            this.Controls.Add(resultGroupBox);
        }

        public void SetText(string text)
        {
            if (retText != null)
            {
                retText.Text = text;
            }
        }
    }
}
