namespace CommTool.Pages;

partial class HttpServerPage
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
        this.cboBindIp = new System.Windows.Forms.ComboBox();
        this.lblAddrTitle = new System.Windows.Forms.Label();
        this.txtAddr = new System.Windows.Forms.TextBox();
        this.btnCopyAddr = new System.Windows.Forms.Button();
        this.btnRefreshAddr = new System.Windows.Forms.Button();
        this.lblPort = new System.Windows.Forms.Label();
        this.numPort = new System.Windows.Forms.NumericUpDown();
        this.btnStart = new System.Windows.Forms.Button();
        this.btnStop = new System.Windows.Forms.Button();
        this.lblState = new System.Windows.Forms.Label();
        this.lblStatusCode = new System.Windows.Forms.Label();
        this.numStatusCode = new System.Windows.Forms.NumericUpDown();
        this.lblContentType = new System.Windows.Forms.Label();
        this.txtContentType = new System.Windows.Forms.TextBox();
        this.grpResponse = new System.Windows.Forms.GroupBox();
        this.txtResponse = new System.Windows.Forms.TextBox();
        this.grpEvents = new System.Windows.Forms.GroupBox();
        this.rtbEvents = new System.Windows.Forms.RichTextBox();
        this.grpLog = new System.Windows.Forms.GroupBox();
        this.lvwRequests = new System.Windows.Forms.ListView();
        this.colTime = new System.Windows.Forms.ColumnHeader();
        this.colMethod = new System.Windows.Forms.ColumnHeader();
        this.colUrl = new System.Windows.Forms.ColumnHeader();
        this.colClient = new System.Windows.Forms.ColumnHeader();
        this.colLength = new System.Windows.Forms.ColumnHeader();
        this.colElapsed = new System.Windows.Forms.ColumnHeader();
        this.chkAutoStart = new System.Windows.Forms.CheckBox();
        this.grpConfig.SuspendLayout();
        this.tblConfig.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numStatusCode)).BeginInit();
        this.grpResponse.SuspendLayout();
        this.grpLog.SuspendLayout();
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
        this.grpConfig.Size = new System.Drawing.Size(900, 180);
        this.grpConfig.TabIndex = 0;
        this.grpConfig.TabStop = false;
        this.grpConfig.Text = "服务器配置（监听非 127.0.0.1 地址需要管理员权限）";
        //
        // tblConfig
        //
        this.tblConfig.ColumnCount = 10;
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.Controls.Add(this.lblHost, 0, 0);
        this.tblConfig.Controls.Add(this.cboBindIp, 1, 0);
        this.tblConfig.Controls.Add(this.lblPort, 2, 0);
        this.tblConfig.Controls.Add(this.numPort, 3, 0);
        this.tblConfig.Controls.Add(this.btnStart, 4, 0);
        this.tblConfig.Controls.Add(this.btnStop, 5, 0);
        this.tblConfig.Controls.Add(this.lblState, 6, 0);
        this.tblConfig.Controls.Add(this.chkAutoStart, 9, 0);
        this.tblConfig.Controls.Add(this.lblAddrTitle, 0, 1);
        this.tblConfig.Controls.Add(this.txtAddr, 1, 1);
        this.tblConfig.Controls.Add(this.btnRefreshAddr, 7, 1);
        this.tblConfig.Controls.Add(this.btnCopyAddr, 8, 1);
        this.tblConfig.SetColumnSpan(this.txtAddr, 6);
        this.tblConfig.Controls.Add(this.lblStatusCode, 0, 2);
        this.tblConfig.Controls.Add(this.numStatusCode, 1, 2);
        this.tblConfig.Controls.Add(this.lblContentType, 2, 2);
        this.tblConfig.Controls.Add(this.txtContentType, 3, 2);
        this.tblConfig.SetColumnSpan(this.txtContentType, 4);
        this.tblConfig.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblConfig.Location = new System.Drawing.Point(8, 20);
        this.tblConfig.Name = "tblConfig";
        this.tblConfig.RowCount = 3;
        this.tblConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
        this.tblConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
        this.tblConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
        this.tblConfig.Size = new System.Drawing.Size(884, 156);
        this.tblConfig.TabIndex = 0;
        //
        // lblHost
        //
        this.lblHost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblHost.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblHost.AutoSize = true;
        this.lblHost.Name = "lblHost";

        this.lblHost.Text = "本机 IP:";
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
        this.lblAddrTitle.Text = "客户端访问:";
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
        this.lblState.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblState.AutoSize = false;
        this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblState.ForeColor = System.Drawing.Color.Gray;
        this.lblState.Name = "lblState";
        this.lblState.Text = "● 已停止";
        //
        // lblStatusCode
        //
        this.lblStatusCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblStatusCode.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblStatusCode.AutoSize = true;
        this.lblStatusCode.Name = "lblStatusCode";

        this.lblStatusCode.Text = "状态码:";
        //
        // numStatusCode
        //
        this.numStatusCode.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numStatusCode.Maximum = new decimal(new int[] { 599, 0, 0, 0 });
        this.numStatusCode.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
        this.numStatusCode.Name = "numStatusCode";
        this.numStatusCode.Value = new decimal(new int[] { 200, 0, 0, 0 });
        //
        // lblContentType
        //
        this.lblContentType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblContentType.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblContentType.AutoSize = true;
        this.lblContentType.Name = "lblContentType";

        this.lblContentType.Text = "类型:";
        //
        // txtContentType
        //
        this.txtContentType.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtContentType.Name = "txtContentType";
        this.txtContentType.Text = "text/plain; charset=utf-8";
        //
        // grpResponse
        //
        this.grpResponse.Controls.Add(this.txtResponse);
        this.grpResponse.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpResponse.Location = new System.Drawing.Point(0, 92);
        this.grpResponse.Name = "grpResponse";
        this.grpResponse.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpResponse.Size = new System.Drawing.Size(900, 180);
        this.grpResponse.TabIndex = 1;
        this.grpResponse.TabStop = false;
        this.grpResponse.Text = "响应内容";
        //
        // txtResponse
        //
        this.txtResponse.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtResponse.Multiline = true;
        this.txtResponse.Name = "txtResponse";
        this.txtResponse.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtResponse.Size = new System.Drawing.Size(884, 96);
        this.txtResponse.TabIndex = 0;
        this.txtResponse.Text = "Hello from CommTool";
        //
        // grpEvents
        //
        this.grpEvents.Controls.Add(this.rtbEvents);
        this.grpEvents.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.grpEvents.Location = new System.Drawing.Point(0, 446);
        this.grpEvents.Name = "grpEvents";
        this.grpEvents.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpEvents.Size = new System.Drawing.Size(900, 165);
        this.grpEvents.TabIndex = 3;
        this.grpEvents.TabStop = false;
        this.grpEvents.Text = "服务器事件";
        //
        // rtbEvents
        //
        this.rtbEvents.BackColor = System.Drawing.Color.White;
        this.rtbEvents.Dock = System.Windows.Forms.DockStyle.Fill;
        this.rtbEvents.Font = new System.Drawing.Font("Consolas", 9.5F);
        this.rtbEvents.Location = new System.Drawing.Point(8, 20);
        this.rtbEvents.Name = "rtbEvents";
        this.rtbEvents.ReadOnly = true;
        this.rtbEvents.Size = new System.Drawing.Size(884, 86);
        this.rtbEvents.TabIndex = 0;
        this.rtbEvents.Text = "";
        //
        // grpLog
        //
        this.grpLog.Controls.Add(this.lvwRequests);
        this.grpLog.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpLog.Location = new System.Drawing.Point(0, 212);
        this.grpLog.Name = "grpLog";
        this.grpLog.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpLog.Size = new System.Drawing.Size(900, 234);
        this.grpLog.TabIndex = 2;
        this.grpLog.TabStop = false;
        this.grpLog.Text = "请求日志";
        //
        // lvwRequests
        //
        this.lvwRequests.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
        this.colTime,
        this.colMethod,
        this.colUrl,
        this.colClient,
        this.colLength,
        this.colElapsed});
        this.lvwRequests.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lvwRequests.FullRowSelect = true;
        this.lvwRequests.GridLines = true;
        this.lvwRequests.HideSelection = false;
        this.lvwRequests.Location = new System.Drawing.Point(8, 20);
        this.lvwRequests.Name = "lvwRequests";
        this.lvwRequests.Size = new System.Drawing.Size(884, 320);
        this.lvwRequests.TabIndex = 0;
        this.lvwRequests.UseCompatibleStateImageBehavior = false;
        this.lvwRequests.View = System.Windows.Forms.View.Details;
        //
        // colTime
        //
        this.colTime.Text = "时间";
        this.colTime.Width = 100;
        //
        // colMethod
        //
        this.colMethod.Text = "方法";
        this.colMethod.Width = 70;
        //
        // colUrl
        //
        this.colUrl.Text = "URL";
        this.colUrl.Width = 260;
        //
        // colClient
        //
        this.colClient.Text = "客户端";
        this.colClient.Width = 140;
        //
        // colLength
        //
        this.colLength.Text = "请求体";
        this.colLength.Width = 80;
        this.colLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        //
        // colElapsed
        //
        this.colElapsed.Text = "耗时";
        this.colElapsed.Width = 80;
        this.colElapsed.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        //
        // HttpServerPage
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.grpLog);
        this.Controls.Add(this.grpEvents);
        this.Controls.Add(this.grpResponse);
        this.Controls.Add(this.grpConfig);
        this.Name = "HttpServerPage";
        this.Size = new System.Drawing.Size(900, 834);
        this.grpConfig.ResumeLayout(false);
        this.tblConfig.ResumeLayout(false);
        this.tblConfig.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numStatusCode)).EndInit();
        this.grpResponse.ResumeLayout(false);
        this.grpResponse.PerformLayout();
        this.grpEvents.ResumeLayout(false);
        this.grpLog.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.GroupBox grpConfig;
    private System.Windows.Forms.TableLayoutPanel tblConfig;
    private System.Windows.Forms.Label lblHost;
    private System.Windows.Forms.ComboBox cboBindIp;
    private System.Windows.Forms.Label lblAddrTitle;
    private System.Windows.Forms.TextBox txtAddr;
    private System.Windows.Forms.Button btnCopyAddr;
    private System.Windows.Forms.Button btnRefreshAddr;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.NumericUpDown numPort;
    private System.Windows.Forms.Button btnStart;
    private System.Windows.Forms.Button btnStop;
    private System.Windows.Forms.Label lblState;
    private System.Windows.Forms.Label lblStatusCode;
    private System.Windows.Forms.NumericUpDown numStatusCode;
    private System.Windows.Forms.Label lblContentType;
    private System.Windows.Forms.TextBox txtContentType;
    private System.Windows.Forms.GroupBox grpResponse;
    private System.Windows.Forms.TextBox txtResponse;
    private System.Windows.Forms.GroupBox grpEvents;
    private System.Windows.Forms.RichTextBox rtbEvents;
    private System.Windows.Forms.GroupBox grpLog;
    private System.Windows.Forms.ListView lvwRequests;
    private System.Windows.Forms.ColumnHeader colTime;
    private System.Windows.Forms.ColumnHeader colMethod;
    private System.Windows.Forms.ColumnHeader colUrl;
    private System.Windows.Forms.ColumnHeader colClient;
    private System.Windows.Forms.ColumnHeader colLength;
    private System.Windows.Forms.ColumnHeader colElapsed;
    private System.Windows.Forms.CheckBox chkAutoStart;
}
