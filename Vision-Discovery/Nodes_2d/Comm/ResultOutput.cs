using ST.Library.UI.NodeEditor;
using System;
using System.Windows.Forms;
using CommTool.Services;

namespace Vision_Discovery.Nodes_2d.Comm
{
    /// <summary>
    /// 通讯输出节点（终端节点）
    /// 输入：string —— 接"产品有无"等判定节点的输出（有产品="1"，无产品="0"）
    /// 输出：无（本节点为数据流末端，结果通过全局通讯直接发走）
    /// </summary>
    [STNode("")]
    internal class ResultOutput : STNode
    {
        private STNodeOption inStr;

        // 最近一次收到的字符串结果（断开/重连时可复位）
        private string _lastStr = "";

        protected override void OnCreate()
        {
            base.OnCreate();
            this.Title = "5-通讯输出";

            inStr = this.InputOptions.Add("IN", typeof(string), true);
            inStr.DataTransfer += new STNodeOptionEventHandler(op_DataTransfer);

            this.AutoSize = false;
            this.Size = new System.Drawing.Size(110, 60);
        }

        void op_DataTransfer(object sender, STNodeOptionEventArgs e)
        {
            // 建立/断开连线都会触发；只有收到数据才处理
            if (e.Status == ConnectionStatus.Connected)
            {
                if (sender == inStr && e.TargetOption.Data != null)
                {
                    string v = e.TargetOption.Data as string ?? "";
                    _lastStr = v;
                    try
                    {
                        Process(v);
                    }
                    catch (Exception ex)
                    {
                        Shared.loglist.AddLog($"{Title}:{ex.Message}");
                    }
                }
            }
            else
            {
                if (sender == inStr)
                {
                    _lastStr = "";
                }
            }
        }

        void Process(string v)
        {
            // ① 本地记录 + log
            string state = v == "1" ? "有产品" : (v == "0" ? "无产品" : "");
            Shared.loglist.AddLog($"[通讯输出] 收到数据: \"{v}\" (类型: string){(state.Length > 0 ? " → " + state : "")}");

            // ② 通过全局通讯发送数据
            var sender = CommRegistry.GetActiveSender();
            if (sender != null)
            {
                Shared.loglist.AddLog($"[通讯输出] 当前活跃通讯: {sender.Name}");
                Shared.loglist.AddLog($"[通讯输出] 准备发送数据: \"{v}\"");
                
                bool success = sender.SendString(v);
                if (success)
                {
                    Shared.loglist.AddLog($"[通讯输出] ✓ 发送成功 → {sender.Name}");
                }
                else
                {
                    Shared.loglist.AddLog($"[通讯输出] ✗ 发送失败 → {sender.Name}");
                }
            }
            else
            {
                Shared.loglist.AddLog($"[通讯输出] ✗ 警告 - 没有活跃的通讯连接，请先在 CommTool 中启动通讯");
            }
        }
    }
}
