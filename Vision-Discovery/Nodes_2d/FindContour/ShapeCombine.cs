using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.Nodes_2d.FindContour
{
    [STNode("查找拟合/轮廓")]
    internal class ShapeCombine : STNode
    {
        private STNodeOption in_Shapes1;
        private STNodeOption in_Shapes2;
        private STNodeOption out_Shape;
        private List<List<OpenCvSharp.Point>> shapes_InPut1, shapes_InPut2;
        private bool param_1, param_2;

        private CheckBox1 displayCheckBox;
        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "轮廓合并";
            in_Shapes1 = this.InputOptions.Add("IN", typeof(List<List<OpenCvSharp.Point>>), true);
            in_Shapes2 = this.InputOptions.Add("IN", typeof(List<List<OpenCvSharp.Point>>), true);
            out_Shape = this.OutputOptions.Add("[cnt]", typeof(List<List<OpenCvSharp.Point>>), false);
            in_Shapes1.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            in_Shapes2.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);


            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1();
            this.Controls.Add(displayCheckBox);

        }
        void op_DataTransfer(object sender, STNodeOptionEventArgs e)
        {
            //判断连线是否是连接状态(建立连线 断开连线 都会触发该事件)
            if (e.Status == ConnectionStatus.Connected)
            {
                if (sender == in_Shapes1)
                {
                    if (e.TargetOption.Data != null)
                    {
                        shapes_InPut1 = (List<List<OpenCvSharp.Point>>)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        param_1 = true;
                    }
                }
                else if (sender == in_Shapes2)
                {
                    if (e.TargetOption.Data != null)
                    {
                        shapes_InPut2 = (List<List<OpenCvSharp.Point>>)e.TargetOption.Data;//TargetOption为触发此事件的Option
                        param_2 = true;
                    }
                }
            }
            else
            {
                if (sender == in_Shapes1)
                {
                    shapes_InPut1 = null;
                }
                else if (sender == in_Shapes2)
                {
                    shapes_InPut2 = null;
                }
            }

            if (param_1 && param_2)
            {
                param_1 = false;
                param_2 &= false;
                ShapeCombin();
            }

        }
        void ShapeCombin()
            {
            if (shapes_InPut1 == null || shapes_InPut2 == null)
            {
                return;
            }

            for (int i = 0; i < shapes_InPut2.Count; i++)
            {
                shapes_InPut1.Add(shapes_InPut2[i]);
            }

            out_Shape.TransferData(shapes_InPut1);
            Shared.loglist.AddLog($"{Title}:{shapes_InPut1.Count}");
            // 本节点只做轮廓合并、没有任何图像绘制：小图显示干净的彩色结果图片（无任何节点绘制）
            Mat clean = Shared.NewNodeCanvas(null);
            DisplayScheduler.SubmitWindow(Title, clean, displayCheckBox.Checked);
            try { clean?.Dispose(); } catch { }
        }
    }


    }

