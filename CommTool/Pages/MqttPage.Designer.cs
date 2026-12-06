namespace CommTool.Pages;

partial class MqttPage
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
        this.lblServer = new System.Windows.Forms.Label();
        this.txtServer = new System.Windows.Forms.TextBox();
        this.lblPort = new System.Windows.Forms.Label();
        this.txtPort = new System.Windows.Forms.TextBox();
        this.lblClientId = new System.Windows.Forms.Label();
        this.txtClientId = new System.Windows.Forms.TextBox();
        this.lblUser = new System.Windows.Forms.Label();
        this.txtUser = new System.Windows.Forms.TextBox();
        this.lblPass = new System.Windows.Forms.Label();
        this.txtPass = new System.Windows.Forms.TextBox();
        this.btnConnect = new System.Windows.Forms.Button();
        this.btnDisconnect = new System.Windows.Forms.Button();
        this.chkAutoReconnect = new System.Windows.Forms.CheckBox();
        this.lblState = new System.Windows.Forms.Label();
        this.grpSub = new System.Windows.Forms.GroupBox();
        this.tblSub = new System.Windows.Forms.TableLayoutPanel();
        this.lblSubTopic = new System.Windows.Forms.Label();
        this.txtSubTopic = new System.Windows.Forms.TextBox();
        this.lblSubQos = new System.Windows.Forms.Label();
        this.cboSubQos = new System.Windows.Forms.ComboBox();
        this.btnSubscribe = new System.Windows.Forms.Button();
        this.btnUnsubscribe = new System.Windows.Forms.Button();
        this.grpPub = new System.Windows.Forms.GroupBox();
        this.tblPub = new System.Windows.Forms.TableLayoutPanel();
        this.lblPubTopic = new System.Windows.Forms.Label();
        this.txtPubTopic = new System.Windows.Forms.TextBox();
        this.lblPubQos = new System.Windows.Forms.Label();
        this.cboPubQos = new System.Windows.Forms.ComboBox();
        this.chkRetain = new System.Windows.Forms.CheckBox();
        this.lblPayload = new System.Windows.Forms.Label();
        this.txtPayload = new System.Windows.Forms.TextBox();
        this.btnPublish = new System.Windows.Forms.Button();
        this.grpMessages = new System.Windows.Forms.GroupBox();
        this.lvwMessages = new System.Windows.Forms.ListView();
        this.colTime = new System.Windows.Forms.ColumnHeader();
        this.colTopic = new System.Windows.Forms.ColumnHeader();
        this.colQos = new System.Windows.Forms.ColumnHeader();
        this.colRetain = new System.Windows.Forms.ColumnHeader();
        this.colPayload = new System.Windows.Forms.ColumnHeader();
        this.grpLog = new System.Windows.Forms.GroupBox();
        this.rtbLog = new System.Windows.Forms.RichTextBox();
        this.chkAutoStart = new System.Windows.Forms.CheckBox();
        this.grpConfig.SuspendLayout();
        this.tblConfig.SuspendLayout();
        this.grpSub.SuspendLayout();
        this.tblSub.SuspendLayout();
        this.grpPub.SuspendLayout();
        this.tblPub.SuspendLayout();
        this.grpMessages.SuspendLayout();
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
        this.grpConfig.Size = new System.Drawing.Size(900, 93);
        this.grpConfig.TabIndex = 0;
        this.grpConfig.TabStop = false;
        this.grpConfig.Text = "连接配置（MQTTnet 5.2，MIT；支持 MQTT 3.1.1 / 5.0，用户名密码可留空）";
        //
        // tblConfig
        //
        this.tblConfig.ColumnCount = 15;
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 54F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 54F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblConfig.Controls.Add(this.lblServer, 0, 0);
        this.tblConfig.Controls.Add(this.txtServer, 1, 0);
        this.tblConfig.Controls.Add(this.lblPort, 2, 0);
        this.tblConfig.Controls.Add(this.txtPort, 3, 0);
        this.tblConfig.Controls.Add(this.lblClientId, 4, 0);
        this.tblConfig.Controls.Add(this.txtClientId, 5, 0);
        this.tblConfig.Controls.Add(this.lblUser, 6, 0);
        this.tblConfig.Controls.Add(this.txtUser, 7, 0);
        this.tblConfig.Controls.Add(this.lblPass, 8, 0);
        this.tblConfig.Controls.Add(this.txtPass, 9, 0);
        this.tblConfig.Controls.Add(this.btnConnect, 10, 0);
        this.tblConfig.Controls.Add(this.btnDisconnect, 11, 0);
        this.tblConfig.Controls.Add(this.chkAutoReconnect, 12, 0);
        this.tblConfig.Controls.Add(this.lblState, 13, 0);
        this.tblConfig.Controls.Add(this.chkAutoStart, 14, 0);
        this.tblConfig.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblConfig.Location = new System.Drawing.Point(8, 20);
        this.tblConfig.Name = "tblConfig";
        this.tblConfig.RowCount = 1;
        this.tblConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblConfig.Size = new System.Drawing.Size(884, 38);
        this.tblConfig.TabIndex = 0;
        //
        // lblServer
        //
        this.lblServer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblServer.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblServer.AutoSize = true;
        this.lblServer.Name = "lblServer";

        this.lblServer.Text = "服务器:";
        //
        // txtServer
        //
        this.txtServer.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtServer.Name = "txtServer";
        this.txtServer.Text = "127.0.0.1";
        //
        // lblPort
        //
        this.lblPort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblPort.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblPort.AutoSize = true;
        this.lblPort.Name = "lblPort";

        this.lblPort.Text = "端口:";
        //
        // txtPort
        //
        this.txtPort.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtPort.Name = "txtPort";
        this.txtPort.Text = "1883";
        //
        // lblClientId
        //
        this.lblClientId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblClientId.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblClientId.AutoSize = true;
        this.lblClientId.Name = "lblClientId";

        this.lblClientId.Text = "ClientId:";
        //
        // txtClientId
        //
        this.txtClientId.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtClientId.Name = "txtClientId";
        this.txtClientId.Text = "CommTool-001";
        //
        // lblUser
        //
        this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblUser.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblUser.AutoSize = true;
        this.lblUser.Name = "lblUser";

        this.lblUser.Text = "用户:";
        //
        // txtUser
        //
        this.txtUser.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtUser.Name = "txtUser";
        //
        // lblPass
        //
        this.lblPass.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblPass.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblPass.AutoSize = true;
        this.lblPass.Name = "lblPass";

        this.lblPass.Text = "密码:";
        //
        // txtPass
        //
        this.txtPass.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtPass.Name = "txtPass";
        this.txtPass.PasswordChar = '*';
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
        this.chkAutoReconnect.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.chkAutoReconnect.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkAutoReconnect.AutoSize = true;
        this.chkAutoReconnect.Name = "chkAutoReconnect";

        this.chkAutoReconnect.Text = "自动重连";
        //
        // lblState
        //
        this.lblState.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.lblState.AutoSize = true;
        this.lblState.ForeColor = System.Drawing.Color.Gray;
        this.lblState.Name = "lblState";
        this.lblState.Text = "● 未连接";
        //
        // grpSub
        //
        this.grpSub.Controls.Add(this.tblSub);
        this.grpSub.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpSub.Location = new System.Drawing.Point(0, 62);
        this.grpSub.Name = "grpSub";
        this.grpSub.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpSub.Size = new System.Drawing.Size(900, 93);
        this.grpSub.TabIndex = 1;
        this.grpSub.TabStop = false;
        this.grpSub.Text = "订阅（支持通配符 # 与 +，如 sensor/# 、sensor/+/temp）";
        //
        // tblSub
        //
        this.tblSub.ColumnCount = 9;
        this.tblSub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblSub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 240F));
        this.tblSub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblSub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
        this.tblSub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblSub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblSub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblSub.Controls.Add(this.lblSubTopic, 0, 0);
        this.tblSub.Controls.Add(this.txtSubTopic, 1, 0);
        this.tblSub.Controls.Add(this.lblSubQos, 2, 0);
        this.tblSub.Controls.Add(this.cboSubQos, 3, 0);
        this.tblSub.Controls.Add(this.btnSubscribe, 4, 0);
        this.tblSub.Controls.Add(this.btnUnsubscribe, 5, 0);
        this.tblSub.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblSub.Location = new System.Drawing.Point(8, 20);
        this.tblSub.Name = "tblSub";
        this.tblSub.RowCount = 1;
        this.tblSub.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblSub.Size = new System.Drawing.Size(884, 38);
        this.tblSub.TabIndex = 0;
        //
        // lblSubTopic
        //
        this.lblSubTopic.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblSubTopic.AutoSize = true;
        this.lblSubTopic.Name = "lblSubTopic";

        this.lblSubTopic.Text = "主题:";
        //
        // txtSubTopic
        //
        this.txtSubTopic.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtSubTopic.Name = "txtSubTopic";
        this.txtSubTopic.Text = "#";
        //
        // lblSubQos
        //
        this.lblSubQos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblSubQos.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblSubQos.AutoSize = true;
        this.lblSubQos.Name = "lblSubQos";

        this.lblSubQos.Text = "QoS:";
        //
        // cboSubQos
        //
        this.cboSubQos.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboSubQos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboSubQos.Items.AddRange(new object[] { "0 - 最多一次", "1 - 至少一次", "2 - 恰好一次" });
        this.cboSubQos.Name = "cboSubQos";
        this.cboSubQos.Text = "0 - 最多一次";
        //
        // btnSubscribe
        //
        this.btnSubscribe.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnSubscribe.AutoSize = true;
        this.btnSubscribe.Name = "btnSubscribe";

        this.btnSubscribe.Text = "订阅";
        this.btnSubscribe.Click += new System.EventHandler(this.btnSubscribe_Click);
        //
        // btnUnsubscribe
        //
        this.btnUnsubscribe.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnUnsubscribe.AutoSize = true;
        this.btnUnsubscribe.Name = "btnUnsubscribe";

        this.btnUnsubscribe.Text = "取消订阅";
        this.btnUnsubscribe.Click += new System.EventHandler(this.btnUnsubscribe_Click);
        //
        // grpPub
        //
        this.grpPub.Controls.Add(this.tblPub);
        this.grpPub.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpPub.Location = new System.Drawing.Point(0, 124);
        this.grpPub.Name = "grpPub";
        this.grpPub.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpPub.Size = new System.Drawing.Size(900, 93);
        this.grpPub.TabIndex = 2;
        this.grpPub.TabStop = false;
        this.grpPub.Text = "发布";
        //
        // tblPub
        //
        this.tblPub.ColumnCount = 11;
        this.tblPub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblPub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
        this.tblPub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblPub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
        this.tblPub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblPub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblPub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 220F));
        this.tblPub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblPub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblPub.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblPub.Controls.Add(this.lblPubTopic, 0, 0);
        this.tblPub.Controls.Add(this.txtPubTopic, 1, 0);
        this.tblPub.Controls.Add(this.lblPubQos, 2, 0);
        this.tblPub.Controls.Add(this.cboPubQos, 3, 0);
        this.tblPub.Controls.Add(this.chkRetain, 4, 0);
        this.tblPub.Controls.Add(this.lblPayload, 5, 0);
        this.tblPub.Controls.Add(this.txtPayload, 6, 0);
        this.tblPub.Controls.Add(this.btnPublish, 7, 0);
        this.tblPub.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblPub.Location = new System.Drawing.Point(8, 20);
        this.tblPub.Name = "tblPub";
        this.tblPub.RowCount = 1;
        this.tblPub.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblPub.Size = new System.Drawing.Size(884, 38);
        this.tblPub.TabIndex = 0;
        //
        // lblPubTopic
        //
        this.lblPubTopic.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblPubTopic.AutoSize = true;
        this.lblPubTopic.Name = "lblPubTopic";

        this.lblPubTopic.Text = "主题:";
        //
        // txtPubTopic
        //
        this.txtPubTopic.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtPubTopic.Name = "txtPubTopic";
        this.txtPubTopic.Text = "test/topic";
        //
        // lblPubQos
        //
        this.lblPubQos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblPubQos.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblPubQos.AutoSize = true;
        this.lblPubQos.Name = "lblPubQos";

        this.lblPubQos.Text = "QoS:";
        //
        // cboPubQos
        //
        this.cboPubQos.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboPubQos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboPubQos.Items.AddRange(new object[] { "0 - 最多一次", "1 - 至少一次", "2 - 恰好一次" });
        this.cboPubQos.Name = "cboPubQos";
        this.cboPubQos.Text = "0 - 最多一次";
        //
        // chkRetain
        //
        this.chkRetain.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.chkRetain.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.chkRetain.AutoSize = true;
        this.chkRetain.Name = "chkRetain";

        this.chkRetain.Text = "保留";
        //
        // lblPayload
        //
        this.lblPayload.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblPayload.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblPayload.AutoSize = true;
        this.lblPayload.Name = "lblPayload";

        this.lblPayload.Text = "内容:";
        //
        // txtPayload
        //
        this.txtPayload.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtPayload.Name = "txtPayload";
        this.txtPayload.Text = "Hello MQTT";
        //
        // btnPublish
        //
        this.btnPublish.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnPublish.AutoSize = true;
        this.btnPublish.Name = "btnPublish";

        this.btnPublish.Text = "发布";
        this.btnPublish.Click += new System.EventHandler(this.btnPublish_Click);
        //
        // grpMessages
        //
        this.grpMessages.Controls.Add(this.lvwMessages);
        this.grpMessages.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpMessages.Location = new System.Drawing.Point(0, 186);
        this.grpMessages.Name = "grpMessages";
        this.grpMessages.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpMessages.Size = new System.Drawing.Size(900, 244);
        this.grpMessages.TabIndex = 3;
        this.grpMessages.TabStop = false;
        this.grpMessages.Text = "接收到的消息（最多保留 500 条）";
        //
        // lvwMessages
        //
        this.lvwMessages.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
        this.colTime,
        this.colTopic,
        this.colQos,
        this.colRetain,
        this.colPayload});
        this.lvwMessages.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lvwMessages.FullRowSelect = true;
        this.lvwMessages.GridLines = true;
        this.lvwMessages.HideSelection = false;
        this.lvwMessages.Location = new System.Drawing.Point(8, 20);
        this.lvwMessages.Name = "lvwMessages";
        this.lvwMessages.Size = new System.Drawing.Size(884, 220);
        this.lvwMessages.TabIndex = 0;
        this.lvwMessages.UseCompatibleStateImageBehavior = false;
        this.lvwMessages.View = System.Windows.Forms.View.Details;
        //
        // colTime
        //
        this.colTime.Text = "时间";
        this.colTime.Width = 90;
        //
        // colTopic
        //
        this.colTopic.Text = "主题";
        this.colTopic.Width = 200;
        //
        // colQos
        //
        this.colQos.Text = "QoS";
        this.colQos.Width = 50;
        //
        // colRetain
        //
        this.colRetain.Text = "保留";
        this.colRetain.Width = 50;
        //
        // colPayload
        //
        this.colPayload.Text = "内容";
        this.colPayload.Width = 480;
        //
        // grpLog
        //
        this.grpLog.Controls.Add(this.rtbLog);
        this.grpLog.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.grpLog.Location = new System.Drawing.Point(0, 430);
        this.grpLog.Name = "grpLog";
        this.grpLog.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpLog.Size = new System.Drawing.Size(900, 189);
        this.grpLog.TabIndex = 4;
        this.grpLog.TabStop = false;
        this.grpLog.Text = "日志";
        //
        // rtbLog
        //
        this.rtbLog.BackColor = System.Drawing.Color.White;
        this.rtbLog.Dock = System.Windows.Forms.DockStyle.Fill;
        this.rtbLog.Font = new System.Drawing.Font("Consolas", 9.5F);
        this.rtbLog.Location = new System.Drawing.Point(8, 20);
        this.rtbLog.Name = "rtbLog";
        this.rtbLog.ReadOnly = true;
        this.rtbLog.Size = new System.Drawing.Size(884, 102);
        this.rtbLog.TabIndex = 0;
        this.rtbLog.Text = "";
        //
        // MqttPage
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.grpMessages);
        this.Controls.Add(this.grpLog);
        this.Controls.Add(this.grpPub);
        this.Controls.Add(this.grpSub);
        this.Controls.Add(this.grpConfig);
        this.Name = "MqttPage";
        this.Size = new System.Drawing.Size(900, 834);
        this.grpConfig.ResumeLayout(false);
        this.tblConfig.ResumeLayout(false);
        this.tblConfig.PerformLayout();
        this.grpSub.ResumeLayout(false);
        this.tblSub.ResumeLayout(false);
        this.tblSub.PerformLayout();
        this.grpPub.ResumeLayout(false);
        this.tblPub.ResumeLayout(false);
        this.tblPub.PerformLayout();
        this.grpMessages.ResumeLayout(false);
        this.grpLog.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.GroupBox grpConfig;
    private System.Windows.Forms.TableLayoutPanel tblConfig;
    private System.Windows.Forms.Label lblServer;
    private System.Windows.Forms.TextBox txtServer;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.TextBox txtPort;
    private System.Windows.Forms.Label lblClientId;
    private System.Windows.Forms.TextBox txtClientId;
    private System.Windows.Forms.Label lblUser;
    private System.Windows.Forms.TextBox txtUser;
    private System.Windows.Forms.Label lblPass;
    private System.Windows.Forms.TextBox txtPass;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Button btnDisconnect;
    private System.Windows.Forms.CheckBox chkAutoReconnect;
    private System.Windows.Forms.Label lblState;
    private System.Windows.Forms.GroupBox grpSub;
    private System.Windows.Forms.TableLayoutPanel tblSub;
    private System.Windows.Forms.Label lblSubTopic;
    private System.Windows.Forms.TextBox txtSubTopic;
    private System.Windows.Forms.Label lblSubQos;
    private System.Windows.Forms.ComboBox cboSubQos;
    private System.Windows.Forms.Button btnSubscribe;
    private System.Windows.Forms.Button btnUnsubscribe;
    private System.Windows.Forms.GroupBox grpPub;
    private System.Windows.Forms.TableLayoutPanel tblPub;
    private System.Windows.Forms.Label lblPubTopic;
    private System.Windows.Forms.TextBox txtPubTopic;
    private System.Windows.Forms.Label lblPubQos;
    private System.Windows.Forms.ComboBox cboPubQos;
    private System.Windows.Forms.CheckBox chkRetain;
    private System.Windows.Forms.Label lblPayload;
    private System.Windows.Forms.TextBox txtPayload;
    private System.Windows.Forms.Button btnPublish;
    private System.Windows.Forms.GroupBox grpMessages;
    private System.Windows.Forms.ListView lvwMessages;
    private System.Windows.Forms.ColumnHeader colTime;
    private System.Windows.Forms.ColumnHeader colTopic;
    private System.Windows.Forms.ColumnHeader colQos;
    private System.Windows.Forms.ColumnHeader colRetain;
    private System.Windows.Forms.ColumnHeader colPayload;
    private System.Windows.Forms.GroupBox grpLog;
    private System.Windows.Forms.RichTextBox rtbLog;
    private System.Windows.Forms.CheckBox chkAutoStart;
}
