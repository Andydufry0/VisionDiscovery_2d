namespace CommTool.Pages;

partial class TcpServerPage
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
        this.grpConfig = new System.Windows.Forms.GroupBox();
        this.tblConfig = new System.Windows.Forms.TableLayoutPanel();
        this.lblPort = new System.Windows.Forms.Label();
        this.numPort = new System.Windows.Forms.NumericUpDown();
        this.btnStart = new System.Windows.Forms.Button();
        this.btnStop = new System.Windows.Forms.Button();
        this.lblState = new System.Windows.Forms.Label();
        this.lblClients = new System.Windows.Forms.Label();
        this.lblBindIp = new System.Windows.Forms.Label();
        this.cboBindIp = new System.Windows.Forms.ComboBox();
        this.lblAddrTitle = new System.Windows.Forms.Label();
        this.txtAddr = new System.Windows.Forms.TextBox();
        this.btnCopyAddr = new System.Windows.Forms.Button();
        this.btnRefreshAddr = new System.Windows.Forms.Button();
        this.chkAutoStart = new System.Windows.Forms.CheckBox();
        this.grpClients = new System.Windows.Forms.GroupBox();
        this.lvwClients = new System.Windows.Forms.ListView();
        this.colId = new System.Windows.Forms.ColumnHeader();
        this.colEndpoint = new System.Windows.Forms.ColumnHeader();
        this.colRecv = new System.Windows.Forms.ColumnHeader();
        this.colSent = new System.Windows.Forms.ColumnHeader();
        this.tblClientBtns = new System.Windows.Forms.FlowLayoutPanel();
        this.btnDisconnectClient = new System.Windows.Forms.Button();
        this.btnSendToClient = new System.Windows.Forms.Button();
        this.grpLog = new System.Windows.Forms.GroupBox();
        this.rtbLog = new System.Windows.Forms.RichTextBox();
        this.grpSend = new System.Windows.Forms.GroupBox();
        this.tblSend = new System.Windows.Forms.TableLayoutPanel();
        this.cboInput = new System.Windows.Forms.ComboBox();
        this.chkHex = new System.Windows.Forms.CheckBox();
        this.cboEncoding = new System.Windows.Forms.ComboBox();
        this.btnSend = new System.Windows.Forms.Button();
        this.btnBroadcast = new System.Windows.Forms.Button();
        this.chkTimer = new System.Windows.Forms.CheckBox();
        this.numTimerMs = new System.Windows.Forms.NumericUpDown();
        this.grpConfig.SuspendLayout();
        this.tblConfig.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
        this.grpClients.SuspendLayout();
        this.tblClientBtns.SuspendLayout();
        this.grpLog.SuspendLayout();
        this.grpSend.SuspendLayout();
        this.tblSend.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numTimerMs)).BeginInit();
        this.SuspendLayout();
        //
        // grpConfig
        //
        this.grpConfig.Controls.Add(this.tblConfig);
        this.grpConfig.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpConfig.Location = new System.Drawing.Point(0, 0);
        this.grpConfig.Name = "grpConfig";
        this.grpConfig.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpConfig.Size = new System.Drawing.Size(900, 138);
        this.grpConfig.TabIndex = 0;
        this.grpConfig.TabStop = false;
        this.grpConfig.Text = "服务器配置";
        //
        // tblConfig
        //
        this.tblConfig.ColumnCount = 9;
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 230F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.Controls.Add(this.lblBindIp, 0, 0);
        this.tblConfig.Controls.Add(this.cboBindIp, 1, 0);
        this.tblConfig.Controls.Add(this.lblPort, 2, 0);
        this.tblConfig.Controls.Add(this.numPort, 3, 0);
        this.tblConfig.Controls.Add(this.btnStart, 4, 0);
        this.tblConfig.Controls.Add(this.btnStop, 5, 0);
        this.tblConfig.Controls.Add(this.lblState, 6, 0);
        this.tblConfig.Controls.Add(this.lblClients, 7, 0);
        this.tblConfig.Controls.Add(this.chkAutoStart, 8, 0);
        this.tblConfig.Controls.Add(this.lblAddrTitle, 0, 1);
        this.tblConfig.Controls.Add(this.txtAddr, 1, 1);
        this.tblConfig.Controls.Add(this.btnRefreshAddr, 7, 1);
        this.tblConfig.Controls.Add(this.btnCopyAddr, 8, 1);
        this.tblConfig.SetColumnSpan(this.txtAddr, 6);
        this.tblConfig.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblConfig.Location = new System.Drawing.Point(8, 20);
        this.tblConfig.Name = "tblConfig";
        this.tblConfig.RowCount = 2;
        this.tblConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tblConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tblConfig.Size = new System.Drawing.Size(884, 114);
        this.tblConfig.TabIndex = 0;
        //
        // lblPort
        //
        this.lblPort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblPort.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblPort.AutoSize = true;
        this.lblPort.Name = "lblPort";

        this.lblPort.Text = "端口:";
        //
        // numPort
        //
        this.numPort.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        this.numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numPort.Name = "numPort";
        this.numPort.Value = new decimal(new int[] { 8080, 0, 0, 0 });
        //
        // btnStart
        //
        this.btnStart.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnStart.AutoSize = true;
        this.btnStart.Name = "btnStart";

        this.btnStart.Text = "启动";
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
        this.lblState.AutoSize = true;
        this.lblState.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblState.ForeColor = System.Drawing.Color.Gray;
        this.lblState.Name = "lblState";
        this.lblState.Text = "● 已停止";
        //
        // lblClients
        //
        this.lblClients.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.lblClients.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblClients.AutoSize = true;
        this.lblClients.Name = "lblClients";

        this.lblClients.Text = "客户端: 0";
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
        this.lblAddrTitle.Text = "对方连接地址:";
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
        // grpClients
        //
        this.grpClients.Controls.Add(this.lvwClients);
        this.grpClients.Controls.Add(this.tblClientBtns);
        this.grpClients.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpClients.Location = new System.Drawing.Point(0, 62);
        this.grpClients.Name = "grpClients";
        this.grpClients.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpClients.Size = new System.Drawing.Size(900, 255);
        this.grpClients.TabIndex = 1;
        this.grpClients.TabStop = false;
        this.grpClients.Text = "已连接的客户端";
        //
        // lvwClients
        //
        this.lvwClients.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
        this.colId,
        this.colEndpoint,
        this.colRecv,
        this.colSent});
        this.lvwClients.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lvwClients.FullRowSelect = true;
        this.lvwClients.GridLines = true;
        this.lvwClients.HideSelection = false;
        this.lvwClients.Location = new System.Drawing.Point(8, 20);
        this.lvwClients.MultiSelect = false;
        this.lvwClients.Name = "lvwClients";
        this.lvwClients.Size = new System.Drawing.Size(884, 112);
        this.lvwClients.TabIndex = 0;
        this.lvwClients.UseCompatibleStateImageBehavior = false;
        this.lvwClients.View = System.Windows.Forms.View.Details;
        //
        // colId
        //
        this.colId.Text = "客户端 Id";
        this.colId.Width = 90;
        //
        // colEndpoint
        //
        this.colEndpoint.Text = "远程端点";
        this.colEndpoint.Width = 220;
        //
        // colRecv
        //
        this.colRecv.Text = "收到 (字节)";
        this.colRecv.Width = 110;
        this.colRecv.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        //
        // colSent
        //
        this.colSent.Text = "发送 (字节)";
        this.colSent.Width = 110;
        this.colSent.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        //
        // tblClientBtns
        //
        this.tblClientBtns.Controls.Add(this.btnDisconnectClient);
        this.tblClientBtns.Controls.Add(this.btnSendToClient);
        this.tblClientBtns.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.tblClientBtns.Location = new System.Drawing.Point(8, 132);
        this.tblClientBtns.Name = "tblClientBtns";
        this.tblClientBtns.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
        this.tblClientBtns.Size = new System.Drawing.Size(884, 51);
        this.tblClientBtns.TabIndex = 1;
        //
        // btnDisconnectClient
        //
        this.btnDisconnectClient.Name = "btnDisconnectClient";
        this.btnDisconnectClient.Size = new System.Drawing.Size(110, 28);
        this.btnDisconnectClient.Text = "断开选中";
        this.btnDisconnectClient.Click += new System.EventHandler(this.btnDisconnectClient_Click);
        //
        // btnSendToClient
        //
        this.btnSendToClient.Name = "btnSendToClient";
        this.btnSendToClient.Size = new System.Drawing.Size(176, 28);
        this.btnSendToClient.Text = "发送给选中客户端";
        this.btnSendToClient.Click += new System.EventHandler(this.btnSendToClient_Click);
        //
        // grpLog
        //
        this.grpLog.Controls.Add(this.rtbLog);
        this.grpLog.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpLog.Location = new System.Drawing.Point(0, 232);
        this.grpLog.Name = "grpLog";
        this.grpLog.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpLog.Size = new System.Drawing.Size(900, 268);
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
        this.rtbLog.Size = new System.Drawing.Size(884, 244);
        this.rtbLog.TabIndex = 0;
        this.rtbLog.Text = "";
        //
        // grpSend
        //
        this.grpSend.Controls.Add(this.tblSend);
        this.grpSend.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.grpSend.Location = new System.Drawing.Point(0, 500);
        this.grpSend.Name = "grpSend";
        this.grpSend.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpSend.Size = new System.Drawing.Size(900, 99);
        this.grpSend.TabIndex = 3;
        this.grpSend.TabStop = false;
        this.grpSend.Text = "数据发送";
        //
        // tblSend
        //
        this.tblSend.ColumnCount = 7;
        this.tblSend.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblSend.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblSend.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 126F));
        this.tblSend.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblSend.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblSend.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblSend.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        this.tblSend.Controls.Add(this.cboInput, 0, 0);
        this.tblSend.Controls.Add(this.chkHex, 1, 0);
        this.tblSend.Controls.Add(this.cboEncoding, 2, 0);
        this.tblSend.Controls.Add(this.btnSend, 3, 0);
        this.tblSend.Controls.Add(this.btnBroadcast, 4, 0);
        this.tblSend.Controls.Add(this.chkTimer, 5, 0);
        this.tblSend.Controls.Add(this.numTimerMs, 6, 0);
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
        this.cboInput.Text = "Hello";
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
        // btnBroadcast
        //
        this.btnBroadcast.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnBroadcast.AutoSize = true;
        this.btnBroadcast.Name = "btnBroadcast";

        this.btnBroadcast.Text = "广播";
        this.btnBroadcast.Click += new System.EventHandler(this.btnBroadcast_Click);
        //
        // chkTimer
        //
        this.chkTimer.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkTimer.AutoSize = true;
        this.chkTimer.Name = "chkTimer";

        this.chkTimer.Text = "定时ms:";
        this.chkTimer.CheckedChanged += new System.EventHandler(this.chkTimer_CheckedChanged);
        //
        // numTimerMs
        //
        this.numTimerMs.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numTimerMs.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        this.numTimerMs.Maximum = new decimal(new int[] { 600000, 0, 0, 0 });
        this.numTimerMs.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
        this.numTimerMs.Name = "numTimerMs";
        this.numTimerMs.Value = new decimal(new int[] { 1000, 0, 0, 0 });
        //
        // chkAutoStart
        //
        this.chkAutoStart.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkAutoStart.AutoSize = true;
        this.chkAutoStart.Name = "chkAutoStart";
        this.chkAutoStart.Text = "自动启动";
        //
        // TcpServerPage
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.grpLog);
        this.Controls.Add(this.grpClients);
        this.Controls.Add(this.grpSend);
        this.Controls.Add(this.grpConfig);
        this.Name = "TcpServerPage";
        this.Size = new System.Drawing.Size(900, 849);
        this.grpConfig.ResumeLayout(false);
        this.tblConfig.ResumeLayout(false);
        this.tblConfig.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
        this.grpClients.ResumeLayout(false);
        this.tblClientBtns.ResumeLayout(false);
        this.grpLog.ResumeLayout(false);
        this.grpSend.ResumeLayout(false);
        this.tblSend.ResumeLayout(false);
        this.tblSend.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numTimerMs)).EndInit();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.GroupBox grpConfig;
    private System.Windows.Forms.TableLayoutPanel tblConfig;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.NumericUpDown numPort;
    private System.Windows.Forms.Button btnStart;
    private System.Windows.Forms.Button btnStop;
    private System.Windows.Forms.Label lblState;
    private System.Windows.Forms.Label lblClients;
    private System.Windows.Forms.Label lblBindIp;
    private System.Windows.Forms.ComboBox cboBindIp;
    private System.Windows.Forms.Label lblAddrTitle;
    private System.Windows.Forms.TextBox txtAddr;
    private System.Windows.Forms.Button btnCopyAddr;
    private System.Windows.Forms.Button btnRefreshAddr;
    private System.Windows.Forms.GroupBox grpClients;
    private System.Windows.Forms.ListView lvwClients;
    private System.Windows.Forms.ColumnHeader colId;
    private System.Windows.Forms.ColumnHeader colEndpoint;
    private System.Windows.Forms.ColumnHeader colRecv;
    private System.Windows.Forms.ColumnHeader colSent;
    private System.Windows.Forms.FlowLayoutPanel tblClientBtns;
    private System.Windows.Forms.Button btnDisconnectClient;
    private System.Windows.Forms.Button btnSendToClient;
    private System.Windows.Forms.GroupBox grpLog;
    private System.Windows.Forms.RichTextBox rtbLog;
    private System.Windows.Forms.GroupBox grpSend;
    private System.Windows.Forms.TableLayoutPanel tblSend;
    private System.Windows.Forms.ComboBox cboInput;
    private System.Windows.Forms.CheckBox chkHex;
    private System.Windows.Forms.ComboBox cboEncoding;
    private System.Windows.Forms.Button btnSend;
    private System.Windows.Forms.Button btnBroadcast;
    private System.Windows.Forms.CheckBox chkTimer;
    private System.Windows.Forms.NumericUpDown numTimerMs;
    private System.Windows.Forms.CheckBox chkAutoStart;
}
