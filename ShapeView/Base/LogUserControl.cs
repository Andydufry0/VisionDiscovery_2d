using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ShapeView.Base
{
    public partial class LogUserControl : UserControl
    {
        public LogUserControl()
        {
            InitializeComponent();
        }

        public void AddLog(string mes)
        {
            // 获取当前时间并格式化为 HH:mm:ss.fff
            string time = DateTime.Now.ToString("HH:mm:ss.fff");
            // 构建新的日志信息
            string newLog = Environment.NewLine + $"[{time}]:" + mes;

            // 将新的日志信息追加到 textBox1 的末尾
            textBox1.AppendText(newLog);

            // 获取 textBox1 中的所有行
            string[] lines = textBox1.Lines;

            // 如果行数超过 1000
            if (lines.Length > 1000)
            {
                // 只保留最后 1000 行
                textBox1.Lines = lines.Skip(lines.Length - 1000).ToArray();
            }
        }


    }
}
