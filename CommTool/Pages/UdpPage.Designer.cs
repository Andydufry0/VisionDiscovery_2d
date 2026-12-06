namespace CommTool.Pages;

partial class UdpPage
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

    #region 组件设计器生成的代码

    private void InitializeComponent()
    {
        this.grpLocal = new System.Windows.Forms.GroupBox();
        this.tblLocal = new System.Windows.Forms.TableLayoutPanel();
        this.lblLocalPort = new System.Windows.Forms.Label();
        this.numLocalPort = new System.Windows.Forms.NumericUpDown();
        this.btnStart = new System.Windows.Forms.Button();
        this.btnStop = new System.Windows.Forms.Button();
        this.lblState = new System.Windows.Forms.Label();
        this.lblBindIp = new System.Windows.Forms.Label();
        this.cboBindIp = new System.Windows.Forms.ComboBox();
        this.lblAddrTitle = new System.Windows.Forms.Label();
        this.txtAddr = new System.Windows.Forms.TextBox();
        this.btnCopyAddr = new System.Windows.Forms.Button();
        this.btnRefreshAddr = new System.Windows.Forms.Button();
        this.grpRemote = new System.Windows.Forms.GroupBox();
        this.tblRemote = new System.Windows.Forms.TableLayoutPanel();
        this.lblRemoteHost = new System.Windows.Forms.Label();
        this.txtRemoteHost = new System.Windows.Forms.TextBox();
        this.lblRemotePort = new System.Windows.Forms.Label();
        this.numRemotePort = new System.Windows.Forms.NumericUpDown();
        this.lblHint = new System.Windows.Forms.Label();
        this.grpLog = new System.Windows.Forms.GroupBox();
        this.rtbLog = new System.Windows.Forms.RichTextBox();
        this.grpSend = new System.Windows.Forms.GroupBox();
        this.tblSend = new System.Windows.Forms.TableLayoutPanel();
        this.cboInput = new System.Windows.Forms.ComboBox();
        this.chkHex = new System.Windows.Forms.CheckBox();
        this.cboEncoding = new System.Windows.Forms.ComboBox();
        this.btnSend = new System.Windows.Forms.Button();
        this.lblStats = new System.Windows.Forms.Label();
        this.chkAutoStart = new System.Windows.Forms.CheckBox();
        this.grpLocal.SuspendLayout();
        this.tblLocal.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numLocalPort)).BeginInit();
        this.grpRemote.SuspendLayout();
        this.tblRemote.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numRemotePort)).BeginInit();
        this.grpLog.SuspendLayout();
        this.grpSend.SuspendLayout();
        this.tblSend.SuspendLayout();
        //
        // chkAutoStart
        //
        this.chkAutoStart.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkAutoStart.AutoSize = true;
        this.chkAutoStart.Name = "chkAutoStart";
        this.chkAutoStart.Text = "自动启动";
        this.SuspendLayout();
        //
        // grpLocal
        //
        this.grpLocal.Controls.Add(this.tblLocal);
        this.grpLocal.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpLocal.Location = new System.Drawing.Point(0, 0);
        this.grpLocal.Name = "grpLocal";
        this.grpLocal.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpLocal.Size = new System.Drawing.Size(900, 138);
        this.grpLocal.TabIndex = 0;
        this.grpLocal.TabStop = false;
        this.grpLocal.Text = "本地配置（绑定端口后既可收也可发）";
        //
        // tblLocal
        //
        this.tblLocal.ColumnCount = 10;
        this.tblLocal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblLocal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
        this.tblLocal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblLocal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
        this.tblLocal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblLocal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblLocal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblLocal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblLocal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblLocal.Controls.Add(this.lblBindIp, 0, 0);
        this.tblLocal.Controls.Add(this.cboBindIp, 1, 0);
        this.tblLocal.Controls.Add(this.lblLocalPort, 2, 0);
        this.tblLocal.Controls.Add(this.numLocalPort, 3, 0);
        this.tblLocal.Controls.Add(this.btnStart, 4, 0);
        this.tblLocal.Controls.Add(this.btnStop, 5, 0);
        this.tblLocal.Controls.Add(this.lblState, 6, 0);
        this.tblLocal.Controls.Add(this.chkAutoStart, 9, 0);
        this.tblLocal.Controls.Add(this.lblAddrTitle, 0, 1);
        this.tblLocal.Controls.Add(this.txtAddr, 1, 1);
        // 地址框横跨到 Percent 列，按钮独占最后一列 AutoSize：
        // 否则按钮落在 Percent 列里贴左，地址框只占前半截，右侧留一大片空白
        this.tblLocal.Controls.Add(this.btnRefreshAddr, 7, 1);
        this.tblLocal.Controls.Add(this.btnCopyAddr, 8, 1);
        this.tblLocal.SetColumnSpan(this.txtAddr, 6);
        this.tblLocal.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblLocal.Location = new System.Drawing.Point(8, 20);
        this.tblLocal.Name = "tblLocal";
        this.tblLocal.RowCount = 2;
        this.tblLocal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tblLocal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tblLocal.Size = new System.Drawing.Size(884, 114);
        this.tblLocal.TabIndex = 0;
        //
        // lblLocalPort
        //
        this.lblLocalPort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblLocalPort.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblLocalPort.AutoSize = true;
        this.lblLocalPort.Name = "lblLocalPort";

        this.lblLocalPort.Text = "本地端口:";
        //
        // numLocalPort
        //
        this.numLocalPort.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numLocalPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        this.numLocalPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numLocalPort.Name = "numLocalPort";
        this.numLocalPort.Value = new decimal(new int[] { 8081, 0, 0, 0 });
        //
        // btnStart
        //
        this.btnStart.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnStart.AutoSize = true;
        this.btnStart.Name = "btnStart";

        this.btnStart.Text = "启动 UDP";
        this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
        //
        // btnStop
        //
        this.btnStop.Enabled = false;
        this.btnStop.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnStop.AutoSize = true;
        this.btnStop.Name = "btnStop";

        this.btnStop.Text = "停止";
        this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
        //
        // lblState
        //
        this.lblState.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblState.AutoSize = false;
        this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblState.ForeColor = System.Drawing.Color.Gray;
        this.lblState.Name = "lblState";
        this.lblState.Text = "● 已停止";
        //
        // lblBindIp
        //
        this.lblBindIp.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblBindIp.AutoSize = true;
        this.lblBindIp.Name = "lblBindIp";
        this.lblBindIp.Text = "本机 IP:";
        this.lblBindIp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // cboBindIp
        //
        this.cboBindIp.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboBindIp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboBindIp.Name = "cboBindIp";
        //
        // lblAddrTitle
        //
        this.lblAddrTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblAddrTitle.AutoSize = true;
        this.lblAddrTitle.Name = "lblAddrTitle";
        this.lblAddrTitle.Text = "对方发数据到:";
        this.lblAddrTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // txtAddr
        //
        this.txtAddr.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtAddr.BackColor = System.Drawing.Color.FromArgb(246, 248, 250);
        this.txtAddr.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
        this.txtAddr.ForeColor = System.Drawing.Color.FromArgb(0, 84, 178);
        this.txtAddr.Name = "txtAddr";
        this.txtAddr.ReadOnly = true;
        this.txtAddr.Text = "";
        //
        //
        // btnRefreshAddr
        //
        this.btnRefreshAddr.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnRefreshAddr.AutoSize = true;
        this.btnRefreshAddr.Font = new System.Drawing.Font("Segoe MDL2 Assets", 9F);
        this.btnRefreshAddr.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this.btnRefreshAddr.Name = "btnRefreshAddr";
        this.btnRefreshAddr.Text = "\uE72C";
        this.btnRefreshAddr.Click += new System.EventHandler(this.btnRefreshAddr_Click);
        //
        // btnCopyAddr
        //
        this.btnCopyAddr.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnCopyAddr.AutoSize = true;
        this.btnCopyAddr.Name = "btnCopyAddr";
        this.btnCopyAddr.Text = "复制地址";
        this.btnCopyAddr.Click += new System.EventHandler(this.btnCopyAddr_Click);
        //
        // grpRemote
        //
        this.grpRemote.Controls.Add(this.tblRemote);
        this.grpRemote.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpRemote.Location = new System.Drawing.Point(0, 62);
        this.grpRemote.Name = "grpRemote";
        this.grpRemote.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpRemote.Size = new System.Drawing.Size(900, 93);
        this.grpRemote.TabIndex = 1;
        this.grpRemote.TabStop = false;
        this.grpRemote.Text = "发送目标";
        //
        // tblRemote
        //
        this.tblRemote.ColumnCount = 6;
        this.tblRemote.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblRemote.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
        this.tblRemote.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblRemote.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
        this.tblRemote.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblRemote.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblRemote.Controls.Add(this.lblRemoteHost, 0, 0);
        this.tblRemote.Controls.Add(this.txtRemoteHost, 1, 0);
        this.tblRemote.Controls.Add(this.lblRemotePort, 2, 0);
        this.tblRemote.Controls.Add(this.numRemotePort, 3, 0);
        this.tblRemote.Controls.Add(this.lblHint, 4, 0);
        this.tblRemote.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblRemote.Location = new System.Drawing.Point(8, 20);
        this.tblRemote.Name = "tblRemote";
        this.tblRemote.RowCount = 1;
        this.tblRemote.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblRemote.Size = new System.Drawing.Size(884, 38);
        this.tblRemote.TabIndex = 0;
        //
        // lblRemoteHost
        //
        this.lblRemoteHost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblRemoteHost.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblRemoteHost.AutoSize = true;
        this.lblRemoteHost.Name = "lblRemoteHost";

        this.lblRemoteHost.Text = "远程 IP:";
        //
        // txtRemoteHost
        //
        this.txtRemoteHost.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtRemoteHost.Name = "txtRemoteHost";
        this.txtRemoteHost.Text = "127.0.0.1";
        //
        // lblRemotePort
        //
        this.lblRemotePort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblRemotePort.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblRemotePort.AutoSize = true;
        this.lblRemotePort.Name = "lblRemotePort";

        this.lblRemotePort.Text = "端口:";
        //
        // numRemotePort
        //
        this.numRemotePort.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numRemotePort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        this.numRemotePort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numRemotePort.Name = "numRemotePort";
        this.numRemotePort.Value = new decimal(new int[] { 8082, 0, 0, 0 });
        //
        // lblHint
        //
        this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblHint.ForeColor = System.Drawing.Color.Gray;
        this.lblHint.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblHint.AutoSize = true;
        this.lblHint.Name = "lblHint";

        this.lblHint.Text = "回环测试: 127.0.0.1 + 本地端口";
        //
        // grpLog
        //
        this.grpLog.Controls.Add(this.rtbLog);
        this.grpLog.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpLog.Location = new System.Drawing.Point(0, 124);
        this.grpLog.Name = "grpLog";
        this.grpLog.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpLog.Size = new System.Drawing.Size(900, 366);
        this.grpLog.TabIndex = 2;
        this.grpLog.TabStop = false;
        this.grpLog.Text = "通讯日志";
        //
        // rtbLog
        //
        this.rtbLog.BackColor = System.Drawing.Color.White;
        this.rtbLog.Dock = System.Windows.Forms.DockStyle.Fill;
        this.rtbLog.Font = new System.Drawing.Font("Consolas", 9.5F);
        this.rtbLog.Location = new System.Drawing.Point(8, 20);
        this.rtbLog.Name = "rtbLog";
        this.rtbLog.ReadOnly = true;
        this.rtbLog.Size = new System.Drawing.Size(884, 342);
        this.rtbLog.TabIndex = 0;
        this.rtbLog.Text = "";
        //
        // grpSend
        //
        this.grpSend.Controls.Add(this.tblSend);
        this.grpSend.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.grpSend.Location = new System.Drawing.Point(0, 490);
        this.grpSend.Name = "grpSend";
        this.grpSend.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpSend.Size = new System.Drawing.Size(900, 99);
        this.grpSend.TabIndex = 3;
        this.grpSend.TabStop = false;
        this.grpSend.Text = "数据发送";
        //
        // tblSend
        //
        this.tblSend.ColumnCount = 5;
        this.tblSend.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblSend.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblSend.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 126F));
        this.tblSend.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblSend.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblSend.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblSend.Controls.Add(this.cboInput, 0, 0);
        this.tblSend.Controls.Add(this.chkHex, 1, 0);
        this.tblSend.Controls.Add(this.cboEncoding, 2, 0);
        this.tblSend.Controls.Add(this.btnSend, 3, 0);
        this.tblSend.Controls.Add(this.lblStats, 4, 0);
        this.tblSend.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblSend.Location = new System.Drawing.Point(8, 20);
        this.tblSend.Name = "tblSend";
        this.tblSend.RowCount = 1;
        this.tblSend.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblSend.Size = new System.Drawing.Size(884, 42);
        this.tblSend.TabIndex = 0;
        //
        // cboInput
        //
        this.cboInput.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboInput.Name = "cboInput";
        this.cboInput.Text = "Hello UDP";
        //
        // chkHex
        //
        this.chkHex.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkHex.AutoSize = true;
        this.chkHex.Name = "chkHex";

        this.chkHex.Text = "HEX";
        //
        // cboEncoding
        //
        this.cboEncoding.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboEncoding.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboEncoding.Items.AddRange(CommTool.Services.UiHelper.EncodingNames);
        this.cboEncoding.Name = "cboEncoding";
        this.cboEncoding.Text = "UTF-8";
        //
        // btnSend
        //
        this.btnSend.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnSend.AutoSize = true;
        this.btnSend.Name = "btnSend";

        this.btnSend.Text = "发送";
        this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
        //
        // lblStats
        //
        this.lblStats.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblStats.AutoSize = true;
        this.lblStats.Name = "lblStats";

        this.lblStats.Text = "收: 0 B   发: 0 B";
        //
        // UdpPage
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.grpLog);
        this.Controls.Add(this.grpSend);
        this.Controls.Add(this.grpRemote);
        this.Controls.Add(this.grpLocal);
        this.Name = "UdpPage";
        this.Size = new System.Drawing.Size(900, 834);
        this.grpLocal.ResumeLayout(false);
        this.tblLocal.ResumeLayout(false);
        this.tblLocal.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numLocalPort)).EndInit();
        this.grpRemote.ResumeLayout(false);
        this.tblRemote.ResumeLayout(false);
        this.tblRemote.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numRemotePort)).EndInit();
        this.grpLog.ResumeLayout(false);
        this.grpSend.ResumeLayout(false);
        this.tblSend.ResumeLayout(false);
        this.tblSend.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.GroupBox grpLocal;
    private System.Windows.Forms.TableLayoutPanel tblLocal;
    private System.Windows.Forms.Label lblLocalPort;
    private System.Windows.Forms.NumericUpDown numLocalPort;
    private System.Windows.Forms.Button btnStart;
    private System.Windows.Forms.Button btnStop;
    private System.Windows.Forms.Label lblState;
    private System.Windows.Forms.Label lblBindIp;
    private System.Windows.Forms.ComboBox cboBindIp;
    private System.Windows.Forms.Label lblAddrTitle;
    private System.Windows.Forms.TextBox txtAddr;
    private System.Windows.Forms.Button btnCopyAddr;
    private System.Windows.Forms.Button btnRefreshAddr;
    private System.Windows.Forms.GroupBox grpRemote;
    private System.Windows.Forms.TableLayoutPanel tblRemote;
    private System.Windows.Forms.Label lblRemoteHost;
    private System.Windows.Forms.TextBox txtRemoteHost;
    private System.Windows.Forms.Label lblRemotePort;
    private System.Windows.Forms.NumericUpDown numRemotePort;
    private System.Windows.Forms.Label lblHint;
    private System.Windows.Forms.GroupBox grpLog;
    private System.Windows.Forms.RichTextBox rtbLog;
    private System.Windows.Forms.GroupBox grpSend;
    private System.Windows.Forms.TableLayoutPanel tblSend;
    private System.Windows.Forms.ComboBox cboInput;
    private System.Windows.Forms.CheckBox chkHex;
    private System.Windows.Forms.ComboBox cboEncoding;
    private System.Windows.Forms.Button btnSend;
    private System.Windows.Forms.Label lblStats;
    private System.Windows.Forms.CheckBox chkAutoStart;
}
