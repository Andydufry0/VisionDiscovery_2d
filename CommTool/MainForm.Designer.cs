namespace CommTool;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows 窗体设计器生成的代码

    private void InitializeComponent()
    {
        this.menuStrip1 = new System.Windows.Forms.MenuStrip();
        this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
        this.menuAbout = new System.Windows.Forms.ToolStripMenuItem();
        this.panelLeft = new System.Windows.Forms.Panel();
        this.lstNav = new CommTool.Controls.StatusNavList();
        this.panelContent = new System.Windows.Forms.Panel();
        this.statusStrip1 = new System.Windows.Forms.StatusStrip();
        this.tsslStatus = new System.Windows.Forms.ToolStripStatusLabel();
        this.tsslLocalIp = new System.Windows.Forms.ToolStripStatusLabel();
        this.tsslRefreshIp = new System.Windows.Forms.ToolStripStatusLabel();
        this.tsslSpring = new System.Windows.Forms.ToolStripStatusLabel();
        this.tsslClock = new System.Windows.Forms.ToolStripStatusLabel();
        this.menuStrip1.SuspendLayout();
        this.panelLeft.SuspendLayout();
        this.statusStrip1.SuspendLayout();
        this.SuspendLayout();
        //
        // menuStrip1
        //
        this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.menuHelp});
        this.menuStrip1.Location = new System.Drawing.Point(0, 0);
        this.menuStrip1.Name = "menuStrip1";
        this.menuStrip1.Size = new System.Drawing.Size(1284, 25);
        this.menuStrip1.TabIndex = 0;
        //
        // menuHelp
        //
        this.menuHelp.Text = "帮助(&H)";
        this.menuHelp.DropDownItems.Add(this.menuAbout);
        //
        // menuAbout
        //
        this.menuAbout.Text = "关于本工具";
        this.menuAbout.Click += new System.EventHandler(this.menuAbout_Click);
        //
        // panelLeft
        //
        this.panelLeft.Controls.Add(this.lstNav);
        this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
        this.panelLeft.Location = new System.Drawing.Point(0, 25);
        this.panelLeft.Name = "panelLeft";
        this.panelLeft.Padding = new System.Windows.Forms.Padding(8, 8, 8, 4);
        this.panelLeft.Size = new System.Drawing.Size(200, 751);
        this.panelLeft.TabIndex = 1;
        //
        // lstNav
        //
        this.lstNav.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lstNav.Name = "lstNav";
        this.lstNav.TabIndex = 0;
        this.lstNav.SelectedIndexChanged += this.lstNav_SelectedIndexChanged;
        this.lstNav.ItemDoubleClicked += this.lstNav_ItemDoubleClicked;
        //
        // panelContent
        //
        this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panelContent.Location = new System.Drawing.Point(200, 25);
        this.panelContent.Name = "panelContent";
        this.panelContent.Padding = new System.Windows.Forms.Padding(10);
        this.panelContent.Size = new System.Drawing.Size(1084, 751);
        this.panelContent.TabIndex = 2;
        //
        // statusStrip1
        //
        this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.tsslStatus,
        this.tsslLocalIp,
        this.tsslRefreshIp,
        this.tsslSpring,
        this.tsslClock});
        this.statusStrip1.Location = new System.Drawing.Point(0, 776);
        this.statusStrip1.Name = "statusStrip1";
        this.statusStrip1.Size = new System.Drawing.Size(1284, 22);
        this.statusStrip1.TabIndex = 3;
        //
        // tsslStatus
        //
        this.tsslStatus.Text = "就绪";
        this.tsslStatus.Spring = false;
        //
        // tsslLocalIp
        //
        this.tsslLocalIp.IsLink = true;
        this.tsslLocalIp.LinkColor = System.Drawing.Color.FromArgb(0, 84, 178);
        this.tsslLocalIp.Margin = new System.Windows.Forms.Padding(18, 3, 0, 2);
        this.tsslLocalIp.Text = "本机 IP: -";
        this.tsslLocalIp.ToolTipText = "点击复制本机全部 IP 地址";
        this.tsslLocalIp.Click += new System.EventHandler(this.tsslLocalIp_Click);
        //
        // tsslRefreshIp
        //
        this.tsslRefreshIp.Font = new System.Drawing.Font("Segoe MDL2 Assets", 9F);
        this.tsslRefreshIp.IsLink = true;
        this.tsslRefreshIp.LinkColor = System.Drawing.Color.FromArgb(0, 84, 178);
        this.tsslRefreshIp.Name = "tsslRefreshIp";
        this.tsslRefreshIp.Margin = new System.Windows.Forms.Padding(6, 3, 0, 2);
        this.tsslRefreshIp.Text = "\uE72C";
        this.tsslRefreshIp.ToolTipText = "刷新本机 IP（插拔网线后点一下）";
        this.tsslRefreshIp.Click += new System.EventHandler(this.tsslRefreshIp_Click);
        //
        // tsslSpring
        //
        this.tsslSpring.Spring = true;
        this.tsslSpring.Text = "";
        //
        // tsslClock
        //
        this.tsslClock.Text = "";
        //
        // MainForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1284, 798);
        this.Controls.Add(this.panelContent);
        this.Controls.Add(this.panelLeft);
        this.Controls.Add(this.statusStrip1);
        this.Controls.Add(this.menuStrip1);
        this.MainMenuStrip = this.menuStrip1;
        this.MinimumSize = new System.Drawing.Size(1000, 600);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "通讯设置 (TCP/UDP/HTTP/Modbus/EIP/MQTT)";
        this.Load += new System.EventHandler(this.MainForm_Load);
        this.menuStrip1.ResumeLayout(false);
        this.menuStrip1.PerformLayout();
        this.panelLeft.ResumeLayout(false);
        this.statusStrip1.ResumeLayout(false);
        this.statusStrip1.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem menuHelp;
    private System.Windows.Forms.ToolStripMenuItem menuAbout;
    private System.Windows.Forms.Panel panelLeft;
    private CommTool.Controls.StatusNavList lstNav;
    private System.Windows.Forms.Panel panelContent;
    private System.Windows.Forms.StatusStrip statusStrip1;
    private System.Windows.Forms.ToolStripStatusLabel tsslStatus;
    private System.Windows.Forms.ToolStripStatusLabel tsslLocalIp;
    private System.Windows.Forms.ToolStripStatusLabel tsslRefreshIp;
    private System.Windows.Forms.ToolStripStatusLabel tsslSpring;
    private System.Windows.Forms.ToolStripStatusLabel tsslClock;
}
