using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vision_Discovery.BaseControl
{
    internal class PicBox_Node : GroupBox
    {
        public SmallPicBox picboxNode;
        public PicBox_Node(string title = "Title") 
        {
            this.Dock = DockStyle.Left;
            this.Text = title;
            this.ForeColor = Color.White;
            picboxNode = new SmallPicBox();
            this.Controls.Add(picboxNode);
        }


    }
}
