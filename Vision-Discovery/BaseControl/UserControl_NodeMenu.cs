using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vision_Discovery.ImageScr;

namespace Vision_Discovery.BaseControl
{
    public partial class UserControl_NodeMenu : UserControl
    {
        public UserControl_NodeMenu()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "*.stn|*.stn";
            if (ofd.ShowDialog() != DialogResult.OK) return;
            Shared.nodeEditor.Nodes.Clear();
            Shared.nodeEditor.LoadCanvas(ofd.FileName);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "*.stn|*.stn";
            if (sfd.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;
            Shared.nodeEditor.SaveCanvas(sfd.FileName);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            for (int i = Shared.nodeEditor.Nodes.Count - 1; i >= 0; i--)
            {
                STNode node = Shared.nodeEditor.Nodes[i];
                Shared.nodeEditor.Nodes.Remove(node);
            }
            Shared.nodeEditor.Refresh();

            // 清除全局图像/结果状态，及结果窗口，确保重新拖拽算子时是初始数据
            Shared.ImgScr = null;
            Shared.mResultMat = null;
            Shared.ImgTempScr = null;
            Shared.mResultTemp = null;
            if (Shared.picbox != null)
            {
                if (Shared.picbox.Image != null)
                {
                    Shared.picbox.Image.Dispose();
                    Shared.picbox.Image = null;
                }
            }
            if (Shared.splitContainer != null && Shared.splitContainer.Panel2 != null)
            {
                Shared.splitContainer.Panel2.Controls.Clear();
            }

            Shared.loglist.AddLog("Nodes Cleared");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            RunOnce();
        }

        /// <summary>
        /// 跑一遍：画布上每个图像源各触发一次。整条链是同步递归下发的，
        /// 这个方法返回时下游**全部**算子都已经算完（这也是自动运行判断"整链跑完了"的依据）。
        /// <para>工具栏「开始」（手动模式）和这里的 Test 共用这一条路，避免两套逻辑各走一遍走偏。</para>
        /// </summary>
        public void RunOnce()
        {
            // 只清理"画布上已删除节点"的残窗，绝不清空整个面板。
            // 原来这句是 Shared.splitContainer.Panel2.Controls.Clear()：点 Test 先抹掉所有小窗，
            // 之后只有本次真正产出结果的节点才会重建窗口，没出结果/没勾 Disp/异常中断后
            // 没跑到的节点，窗口就永久消失（用户看到"点一下 Test，小窗里的图全没了"）。
            Shared.PruneNodeWindows();

            // 记录本次 Test 耗时（整个算子链同步执行，包含在 onTransferData -> TransferData 内部）
            var sw = System.Diagnostics.Stopwatch.StartNew();
            bool ok = true;
            bool skipped = false;      // 自动运行中：单次触发被忽略，这次没有实际算东西
            double srcMs = 0, downMs = 0;
            try
            {
                foreach (STNode node in Shared.nodeEditor.Nodes)
                {
                    // 图像源节点（相机图片 / 本地图片合并后的节点）
                    if (node is ImageSource sourceNode)
                    {
                        Shared.VisionType = true;
                        if (sourceNode.IsContinuousRunning) { skipped = true; continue; }
                        sourceNode.onTransferData();
                        // 图像源自己记的两段：准备画布+转灰度 / 下游整链
                        srcMs += sourceNode.LastPrepMs;
                        downMs += sourceNode.LastDownMs;
                    }
                }

            }
            catch (Exception ex)
            {
                ok = false;
                Shared.loglist.AddLog($"{ex.Message}");
                //throw;
            }
            finally
            {
                sw.Stop();
                double ms = sw.Elapsed.TotalMilliseconds;
                // 根据量级自动选择单位，显示如：Test 耗时: 12.34 ms / 1.23 s / 2.05 min
                string cost;
                if (ms < 1000) cost = $"{ms:F2} ms";
                else if (ms < 60000) cost = $"{ms / 1000.0:F3} s";
                else cost = $"{ms / 60000.0:F3} min  ({ms:F0} ms)";
                // 计算线总耗时：秒表只包 onTransferData 同步链（图像源+各算子算法）。
                // 显示（Mat→Bitmap、画框、控件赋值）已拆到独立的"显示线"异步执行，
                // 由 DisplayScheduler 另行打"UI 耗时"，两行分开看。
                // 再往下拆一层：图像源准备画布/转灰度 vs 下游算子链，避免"一串 10ms 看不清瓶颈"。
                string split = (srcMs > 0 || downMs > 0)
                    ? string.Format("（图像源 {0:F2} ms / 下游链 {1:F2} ms）", srcMs, downMs)
                    : "";
                if (skipped)
                {
                    // 自动运行中：一帧的耗时由图像源每 30 帧统计一次，这里不重复打
                    Shared.loglist.AddLog("自动运行中：单次触发已忽略（帧率与整链耗时见「自动运行 N 帧」统计）");
                }
                else
                {
                    Shared.loglist.AddLog($"计算耗时: {cost}{split}{(ok ? "" : "  (异常)")}");
                }
            }
        }
    }
}
