using ShapeView.Base;
using ShapeView.CreateShape;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace ShapeView
{
    public partial class Form1 : Form
    {
        public Form1(Image img = null)
        {
            InitializeComponent();
            ViewShared.log = this.logUserControl1;
            ViewShared.picBox = new PicBox();
            this.splitContainer1.Panel2.Controls.Add(ViewShared.picBox);
            ViewShared.picBox.Image = img;
            button1_Click(null, null);
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (sender == null)
            {
                ViewShared.type = true;
            }else 
            {
                ViewShared.type = false; 
            }


            if (ViewShared.shape == Shapes.Rect)
            {
                if (ViewShared.rect == null)
                {
                    ViewShared.rect = new CreateRect();
                }
                else
                {
                    ViewShared.rect.ClearShape();
                    ViewShared.rect = null;
                    ViewShared.rect = new CreateRect();
                }
            }
            else if (ViewShared.shape == Shapes.RotateRect)
            {
                if (ViewShared.rotateRect == null)
                {
                    ViewShared.rotateRect = new CreateRotateRect();
                }
                else
                {
                    ViewShared.rotateRect.ClearShape();
                    ViewShared.rotateRect = null;
                    ViewShared.rotateRect = new CreateRotateRect();
                }
            }
            else if (ViewShared.shape == Shapes.Circle)
            {
                if (ViewShared.circle == null)
                {
                    ViewShared.circle = new CreateCircle();
                }
                else
                {
                    ViewShared.circle.ClearShape();
                    ViewShared.circle = null;
                    ViewShared.circle = new CreateCircle();
                }
            }
            else if (ViewShared.shape == Shapes.Polygon)
            {
                if (ViewShared.polygon == null)
                {
                    ViewShared.polygon = new CreatePolygon();
                }
                else
                {
                    ViewShared.polygon.ClearPolygon();
                    ViewShared.polygon = null;
                    ViewShared.polygon = new CreatePolygon();
                }
            }
            else if (ViewShared.shape == Shapes.Ring)
            {
                if (ViewShared.ring == null)
                {
                    ViewShared.ring = new CreateRing();
                }
                else
                {
                    ViewShared.ring.ClearShape();
                    ViewShared.ring = null;
                    ViewShared.ring = new CreateRing();
                }
            }

            ViewShared.log.AddLog($"{ViewShared.shape}:创建成功");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.logUserControl1.AddLog($"{ViewShared.shape}:已清除;");
            if (ViewShared.shape == Shapes.Rect)
            {
                if (ViewShared.rect != null)
                {
                    ViewShared.rect.ClearShape();
                    ViewShared.rect = null;
                }
            }
            else if (ViewShared.shape == Shapes.RotateRect)
            {
                if (ViewShared.rotateRect != null)
                {
                    ViewShared.rotateRect.ClearShape();
                    ViewShared.rotateRect = null;
                }
            }
            else if (ViewShared.shape == Shapes.Circle)
            {
                if (ViewShared.circle != null)
                {
                    ViewShared.circle.ClearShape();
                    ViewShared.circle = null;
                }
            }
            else if (ViewShared.shape == Shapes.Polygon)
            {
                if (ViewShared.polygon != null)
                {
                    ViewShared.polygon.ClearPolygon();
                    ViewShared.polygon = null;
                }
            }
            else if (ViewShared.shape == Shapes.Ring)
            {
                if (ViewShared.ring != null)
                {
                    ViewShared.ring.ClearShape();
                    ViewShared.ring = null;
                    var img = ViewShared.picBox.Image;
                    this.splitContainer1.Panel2.Controls.Clear();
                    ViewShared.picBox = new PicBox();
                    this.splitContainer1.Panel2.Controls.Add(ViewShared.picBox);
                    ViewShared.picBox.Image = img;
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.logUserControl1.AddLog($"{ViewShared.shape}:已保存");
            if (ViewShared.shape == Shapes.Rect)
            {
                if (ViewShared.rect != null)
                {
                    ViewShared.rectdata = ViewShared.rect.GetRect();
                    ViewShared.log.AddLog($"{ViewShared.rectdata.StartX},{ViewShared.rectdata.StartY},{ViewShared.rectdata.Width},{ViewShared.rectdata.Height}");
                }
            }
            else if (ViewShared.shape == Shapes.RotateRect)
            {
                if (ViewShared.rotateRect != null)
                {
                    ViewShared.rotaterectdata = ViewShared.rotateRect.GetShape();
                    ViewShared.log.AddLog($"Cneter:[{ViewShared.rotaterectdata.X},{ViewShared.rotaterectdata.Y}],Width:{ViewShared.rotaterectdata.Width},Height:{ViewShared.rotaterectdata.Height},Angle:{ViewShared.rotaterectdata.Angle}");
                }
            }
            else if (ViewShared.shape == Shapes.Polygon)
            {
                if (ViewShared.polygon != null)
                {
                    try
                    {
                        ViewShared.polygondata.points = ViewShared.polygon.GetPolygon();
                        ViewShared.log.AddLog($"{ViewShared.polygondata.points}");
                    }
                    catch (Exception ex)
                    {
                        ViewShared.log.AddLog($"{ex.Message}");
                        throw;
                    }
                }

                //var getPolygon = ViewShared.polygon.GetPolygon();
            }
            else if (ViewShared.shape == Shapes.Circle)
            { 
                if (ViewShared.circle != null) 
                {
                    ViewShared.circledata = ViewShared.circle.GetCircle();
                    ViewShared.log.AddLog($"Center:{ViewShared.circledata.CenterX},{ViewShared.circledata.CenterY},Radius:{ViewShared.circledata.Radius}");
                }
            }
            else if(ViewShared.shape == Shapes.Ring)
            {
                if (ViewShared.ring != null)
                {
                    ViewShared.ringdata = ViewShared.ring.GetRing();
                    ViewShared.log.AddLog($"Center:[{ViewShared.ringdata.CenterX},{ViewShared.ringdata.CenterY}],StartAngle:{ViewShared.ringdata.StartAngle},EndAngle:{ViewShared.ringdata.EndAngle},R:{ViewShared.ringdata.OuterRadius},r:{ViewShared.ringdata.InnerRadius}");
                }
            }

        }
    }
}
