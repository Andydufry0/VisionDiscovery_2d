namespace CommTool.Pages;

partial class TcpClientPage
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
        this.lblHost = new System.Windows.Forms.Label();
        this.txtHost = new System.Windows.Forms.TextBox();
        this.lblPort = new System.Windows.Forms.Label();
        this.numPort = new System.Windows.Forms.NumericUpDown();
        this.btnConnect = new System.Windows.Forms.Button();
        this.btnDisconnect = new System.Windows.Forms.Button();
        this.chkAutoReconnect = new System.Windows.Forms.CheckBox();
        this.lblState = new System.Windows.Forms.Label();
        this.grpLog = new System.Windows.Forms.GroupBox();
        this.rtbLog = new System.Windows.Forms.RichTextBox();
        this.grpSend = new System.Windows.Forms.GroupBox();
        this.tblSend = new System.Windows.Forms.TableLayoutPanel();
        this.cboInput = new System.Windows.Forms.ComboBox();
        this.chkHex = new System.Windows.Forms.CheckBox();
        this.cboEncoding = new System.Windows.Forms.ComboBox();
        this.btnSend = new System.Windows.Forms.Button();
        this.chkTimer = new System.Windows.Forms.CheckBox();
        this.numTimerMs = new System.Windows.Forms.NumericUpDown();
        this.lblStats = new System.Windows.Forms.Label();
        this.chkAutoStart = new System.Windows.Forms.CheckBox();
        this.grpConfig.SuspendLayout();
        this.tblConfig.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
        this.grpLog.SuspendLayout();
        this.grpSend.SuspendLayout();
        this.tblSend.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numTimerMs)).BeginInit();
        //
        // chkAutoStart
        //
        this.chkAutoStart.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkAutoStart.AutoSize = true;
        this.chkAutoStart.Name = "chkAutoStart";
        this.chkAutoStart.Text = "自动启动";
        this.SuspendLayout();
        //
        // grpConfig
        //
        this.grpConfig.Controls.Add(this.tblConfig);
        this.grpConfig.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpConfig.Location = new System.Drawing.Point(0, 0);
        this.grpConfig.Name = "grpConfig";
        this.grpConfig.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpConfig.Size = new System.Drawing.Size(900, 93);
        this.grpConfig.TabIndex = 0;
        this.grpConfig.TabStop = false;
        this.grpConfig.Text = "服务器地址";
        //
        // tblConfig
        //
        this.tblConfig.ColumnCount = 9;
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.Controls.Add(this.lblHost, 0, 0);
        this.tblConfig.Controls.Add(this.txtHost, 1, 0);
        this.tblConfig.Controls.Add(this.lblPort, 2, 0);
        this.tblConfig.Controls.Add(this.numPort, 3, 0);
        this.tblConfig.Controls.Add(this.btnConnect, 4, 0);
        this.tblConfig.Controls.Add(this.btnDisconnect, 5, 0);
        this.tblConfig.Controls.Add(this.chkAutoReconnect, 6, 0);
        this.tblConfig.Controls.Add(this.lblState, 7, 0);
        this.tblConfig.Controls.Add(this.chkAutoStart, 8, 0);
        this.tblConfig.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblConfig.Location = new System.Drawing.Point(8, 20);
        this.tblConfig.Name = "tblConfig";
        this.tblConfig.RowCount = 1;
        this.tblConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblConfig.Size = new System.Drawing.Size(884, 38);
        this.tblConfig.TabIndex = 0;
        //
        // lblHost
        //
        this.lblHost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblHost.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblHost.AutoSize = true;
        this.lblHost.Name = "lblHost";

        this.lblHost.Text = "服务器 IP:";
        //
        // txtHost
        //
        this.txtHost.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtHost.Name = "txtHost";
        this.txtHost.Text = "127.0.0.1";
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
        // btnConnect
        //
        this.btnConnect.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnConnect.AutoSize = true;
        this.btnConnect.Name = "btnConnect";

        this.btnConnect.Text = "连接";
        this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
        //
        // btnDisconnect
        //
        this.btnDisconnect.Enabled = false;
        this.btnDisconnect.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnDisconnect.AutoSize = true;
        this.btnDisconnect.Name = "btnDisconnect";

        this.btnDisconnect.Text = "断开";
        this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
        //
        // chkAutoReconnect
        //
        this.chkAutoReconnect.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkAutoReconnect.AutoSize = true;
        this.chkAutoReconnect.Name = "chkAutoReconnect";
        this.chkAutoReconnect.Text = "自动重连";
        //
        // lblState
        //
        this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.lblState.ForeColor = System.Drawing.Color.Gray;
        this.lblState.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblState.AutoSize = true;
        this.lblState.Name = "lblState";

        this.lblState.Text = "● 未连接";
        //
        // grpLog
        //
        this.grpLog.Controls.Add(this.rtbLog);
        this.grpLog.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpLog.Location = new System.Drawing.Point(0, 62);
        this.grpLog.Name = "grpLog";
        this.grpLog.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpLog.Size = new System.Drawing.Size(900, 428);
        this.grpLog.TabIndex = 1;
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
        this.rtbLog.Size = new System.Drawing.Size(884, 404);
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
        this.grpSend.TabIndex = 2;
        this.grpSend.TabStop = false;
        this.grpSend.Text = "数据发送";
        //
        // tblSend
        //
        this.tblSend.ColumnCount = 6;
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
        this.tblSend.Controls.Add(this.chkTimer, 4, 0);
        this.tblSend.Controls.Add(this.numTimerMs, 5, 0);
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
        // lblStats
        //
        this.lblStats.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.lblStats.AutoSize = true;
        this.lblStats.Name = "lblStats";
        this.lblStats.Text = "收: 0 B   发: 0 B";
        //
        // TcpClientPage
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.grpLog);
        this.Controls.Add(this.grpSend);
        this.Controls.Add(this.grpConfig);
        this.Name = "TcpClientPage";
        this.Size = new System.Drawing.Size(900, 834);
        this.grpConfig.ResumeLayout(false);
        this.tblConfig.ResumeLayout(false);
        this.tblConfig.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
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
    private System.Windows.Forms.Label lblHost;
    private System.Windows.Forms.TextBox txtHost;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.NumericUpDown numPort;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Button btnDisconnect;
    private System.Windows.Forms.CheckBox chkAutoReconnect;
    private System.Windows.Forms.Label lblState;
    private System.Windows.Forms.GroupBox grpLog;
    private System.Windows.Forms.RichTextBox rtbLog;
    private System.Windows.Forms.GroupBox grpSend;
    private System.Windows.Forms.TableLayoutPanel tblSend;
    private System.Windows.Forms.ComboBox cboInput;
    private System.Windows.Forms.CheckBox chkHex;
    private System.Windows.Forms.ComboBox cboEncoding;
    private System.Windows.Forms.Button btnSend;
    private System.Windows.Forms.CheckBox chkTimer;
    private System.Windows.Forms.NumericUpDown numTimerMs;
    private System.Windows.Forms.Label lblStats;
    private System.Windows.Forms.CheckBox chkAutoStart;
}
