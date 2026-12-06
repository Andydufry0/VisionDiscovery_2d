using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using Vision_Discovery.NodesEdit;

namespace Vision_Discovery.Nodes_2d
{
    /// <summary>
    /// 2D 图像类节点通用基类。
    /// 收敛各节点中重复的：输入/输出 Option 声明、inMatdata/displayCheckBox 字段、
    /// 标准 op_DataTransfer 事件处理、结果下发与显示（outMat + DisplayScheduler.SubmitWindow）。
    /// 仅承载"图像输入 -> 图像输出"这一最常见形态；特殊节点仍可自行读写受保护字段。
    /// </summary>
    internal abstract class MatNodeBase : STNode
    {
        // ---- 通用字段（子类可直接使用）----
        protected STNodeOption inMat;
        protected STNodeOption outMat;
        protected Mat inMatdata;
        protected CheckBox1 displayCheckBox;

        /// <summary>标准的图像输入 Option 名，默认 "IN"。</summary>
        protected virtual string InputOptionName => "IN";

        /// <summary>标准 OnCreate 公共部分：建 IN/OUT、接线、尺寸、显示勾选框。</summary>
        /// <param name="title">节点标题</param>
        protected void InitMatNode(string title)
        {
            this.Title = title;
            inMat = this.InputOptions.Add(InputOptionName, typeof(Mat), true);
            outMat = this.OutputOptions.Add("OUT", typeof(Mat), false);
            inMat.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);
            this.AutoSize = false;
            this.Size = new System.Drawing.Size(100, 70);
            displayCheckBox = new CheckBox1();
            this.Controls.Add(displayCheckBox);
        }

        /// <summary>标准的图像输入事件处理：连接时取数据并触发计算，断开时清空。</summary>
        protected virtual void op_DataTransfer(object sender, STNodeOptionEventArgs e)
        {
            if (e.Status == ConnectionStatus.Connected)
            {
                if (sender == inMat)
                {
                    if (e.TargetOption.Data != null)
                    {
                        inMatdata = (Mat)e.TargetOption.Data;
                        OnData(inMatdata);
                    }
                }
            }
            else
            {
                if (sender == inMat)
                {
                    inMatdata = null;
                }
            }
        }

        /// <summary>子类实现具体计算逻辑。默认空实现。</summary>
        protected virtual void OnData(Mat data) { }

        /// <summary>
        /// 下发结果并显示：把 dst 传给 OUT，同时在结果窗口绘制。
        /// 统一替换掉各节点尾部重复的 outMat.TransferData(...) + 同步小窗显示(...)。
        /// </summary>
        protected void EmitAndShow(Mat dst)
        {
            outMat.TransferData(dst);
            DisplayScheduler.SubmitWindow(Title, dst, displayCheckBox.Checked);
        }
    }
}
