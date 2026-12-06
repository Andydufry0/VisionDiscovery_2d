namespace CommTool.Pages;

partial class EipPage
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
        this.lblIp = new System.Windows.Forms.Label();
        this.txtIp = new System.Windows.Forms.TextBox();
        this.lblPort = new System.Windows.Forms.Label();
        this.txtPort = new System.Windows.Forms.TextBox();
        this.lblRoute = new System.Windows.Forms.Label();
        this.txtRoute = new System.Windows.Forms.TextBox();
        this.btnConnect = new System.Windows.Forms.Button();
        this.btnDisconnect = new System.Windows.Forms.Button();
        this.lblState = new System.Windows.Forms.Label();
        this.grpOp = new System.Windows.Forms.GroupBox();
        this.tblOp = new System.Windows.Forms.TableLayoutPanel();
        this.lblTag = new System.Windows.Forms.Label();
        this.txtTag = new System.Windows.Forms.TextBox();
        this.lblCount = new System.Windows.Forms.Label();
        this.numCount = new System.Windows.Forms.NumericUpDown();
        this.btnRead = new System.Windows.Forms.Button();
        this.lblWTag = new System.Windows.Forms.Label();
        this.txtWTag = new System.Windows.Forms.TextBox();
        this.lblWType = new System.Windows.Forms.Label();
        this.cboWType = new System.Windows.Forms.ComboBox();
        this.lblWValue = new System.Windows.Forms.Label();
        this.txtWValue = new System.Windows.Forms.TextBox();
        this.btnWrite = new System.Windows.Forms.Button();
        this.grpResult = new System.Windows.Forms.GroupBox();
        this.txtRaw = new System.Windows.Forms.TextBox();
        this.dgvResult = new System.Windows.Forms.DataGridView();
        this.colOffset = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colInt = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colDint = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colReal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colLint = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colBool = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.grpLog = new System.Windows.Forms.GroupBox();
        this.rtbLog = new System.Windows.Forms.RichTextBox();
        this.chkAutoStart = new System.Windows.Forms.CheckBox();
        this.grpConfig.SuspendLayout();
        this.tblConfig.SuspendLayout();
        this.grpOp.SuspendLayout();
        this.tblOp.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numCount)).BeginInit();
        this.grpResult.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).BeginInit();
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
        this.grpConfig.Text = "连接配置（Allen-Bradley ControlLogix / CompactLogix；路由路径留空表示 PLC 内置网口直连）";
        //
        // tblConfig
        //
        this.tblConfig.ColumnCount = 12;
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.Controls.Add(this.lblIp, 0, 0);
        this.tblConfig.Controls.Add(this.txtIp, 1, 0);
        this.tblConfig.Controls.Add(this.lblPort, 2, 0);
        this.tblConfig.Controls.Add(this.txtPort, 3, 0);
        this.tblConfig.Controls.Add(this.lblRoute, 4, 0);
        this.tblConfig.Controls.Add(this.txtRoute, 5, 0);
        this.tblConfig.Controls.Add(this.btnConnect, 6, 0);
        this.tblConfig.Controls.Add(this.btnDisconnect, 7, 0);
        this.tblConfig.Controls.Add(this.lblState, 10, 0);
        this.tblConfig.Controls.Add(this.chkAutoStart, 11, 0);
        this.tblConfig.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblConfig.Location = new System.Drawing.Point(8, 20);
        this.tblConfig.Name = "tblConfig";
        this.tblConfig.RowCount = 1;
        this.tblConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblConfig.Size = new System.Drawing.Size(884, 38);
        this.tblConfig.TabIndex = 0;
        //
        // lblIp
        //
        this.lblIp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblIp.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblIp.AutoSize = true;
        this.lblIp.Name = "lblIp";

        this.lblIp.Text = "IP:";
        //
        // txtIp
        //
        this.txtIp.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtIp.Name = "txtIp";
        this.txtIp.Text = "127.0.0.1";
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
        this.txtPort.Text = "44818";
        //
        // lblRoute
        //
        this.lblRoute.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblRoute.AutoSize = true;
        this.lblRoute.Name = "lblRoute";

        this.lblRoute.Text = "路由:";
        //
        // txtRoute
        //
        this.txtRoute.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtRoute.Name = "txtRoute";
        this.txtRoute.Text = "1,0";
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
        // lblState
        //
        this.lblState.ForeColor = System.Drawing.Color.Gray;
        this.lblState.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblState.AutoSize = true;
        this.lblState.Name = "lblState";

        this.lblState.Text = "● 未连接";
        //
        // grpOp
        //
        this.grpOp.Controls.Add(this.tblOp);
        this.grpOp.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpOp.Location = new System.Drawing.Point(0, 62);
        this.grpOp.Name = "grpOp";
        this.grpOp.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpOp.Size = new System.Drawing.Size(900, 93);
        this.grpOp.TabIndex = 1;
        this.grpOp.TabStop = false;
        this.grpOp.Text = "Tag 读写（上排为读取，下排为写入；数组元素按选定类型连续解析）";
        //
        // tblOp
        //
        this.tblOp.ColumnCount = 15;
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblOp.ColumnCount = 15;
        this.tblOp.Controls.Add(this.lblTag, 0, 0);
        this.tblOp.Controls.Add(this.txtTag, 1, 0);
        this.tblOp.Controls.Add(this.lblCount, 2, 0);
        this.tblOp.Controls.Add(this.numCount, 3, 0);
        this.tblOp.Controls.Add(this.btnRead, 4, 0);
        this.tblOp.Controls.Add(this.lblWTag, 6, 0);
        this.tblOp.Controls.Add(this.txtWTag, 7, 0);
        this.tblOp.Controls.Add(this.lblWType, 8, 0);
        this.tblOp.Controls.Add(this.cboWType, 9, 0);
        this.tblOp.Controls.Add(this.lblWValue, 10, 0);
        this.tblOp.Controls.Add(this.txtWValue, 11, 0);
        this.tblOp.Controls.Add(this.btnWrite, 12, 0);
        this.tblOp.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblOp.Location = new System.Drawing.Point(8, 20);
        this.tblOp.Name = "tblOp";
        this.tblOp.RowCount = 1;
        this.tblOp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblOp.Size = new System.Drawing.Size(884, 38);
        this.tblOp.TabIndex = 0;
        //
        // lblTag
        //
        this.lblTag.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblTag.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblTag.AutoSize = true;
        this.lblTag.Name = "lblTag";

        this.lblTag.Text = "读 Tag:";
        //
        // txtTag
        //
        this.txtTag.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtTag.Name = "txtTag";
        this.txtTag.Text = "TestTag";
        //
        // lblCount
        //
        this.lblCount.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblCount.AutoSize = true;
        this.lblCount.Name = "lblCount";

        this.lblCount.Text = "数量:";
        //
        // numCount
        //
        this.numCount.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numCount.Maximum = new decimal(new int[] { 960, 0, 0, 0 });
        this.numCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numCount.Name = "numCount";
        this.numCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // btnRead
        //
        this.btnRead.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnRead.AutoSize = true;
        this.btnRead.Name = "btnRead";

        this.btnRead.Text = "读取";
        this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
        //
        // lblWTag
        //
        this.lblWTag.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblWTag.AutoSize = true;
        this.lblWTag.Name = "lblWTag";

        this.lblWTag.Text = "写 Tag:";
        //
        // txtWTag
        //
        this.txtWTag.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtWTag.Name = "txtWTag";
        this.txtWTag.Text = "TestTag";
        //
        // lblWType
        //
        this.lblWType.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblWType.AutoSize = true;
        this.lblWType.Name = "lblWType";

        this.lblWType.Text = "类型:";
        //
        // cboWType
        //
        this.cboWType.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboWType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboWType.Items.AddRange(new object[] { "BOOL", "SINT", "INT", "DINT", "REAL", "LINT", "LREAL" });
        this.cboWType.Name = "cboWType";
        this.cboWType.Text = "DINT";
        //
        // lblWValue
        //
        this.lblWValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblWValue.AutoSize = true;
        this.lblWValue.Name = "lblWValue";

        this.lblWValue.Text = "值:";
        //
        // txtWValue
        //
        this.txtWValue.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtWValue.Name = "txtWValue";
        this.txtWValue.Text = "1234";
        //
        // btnWrite
        //
        this.btnWrite.Name = "btnWrite";
        this.btnWrite.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnWrite.AutoSize = true;
        this.btnWrite.Text = "写入";
        this.btnWrite.Click += new System.EventHandler(this.btnWrite_Click);
        //
        // grpResult
        //
        this.grpResult.Controls.Add(this.dgvResult);
        this.grpResult.Controls.Add(this.txtRaw);
        this.grpResult.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpResult.Location = new System.Drawing.Point(0, 124);
        this.grpResult.Name = "grpResult";
        this.grpResult.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpResult.Size = new System.Drawing.Size(900, 306);
        this.grpResult.TabIndex = 2;
        this.grpResult.TabStop = false;
        this.grpResult.Text = "读取结果（按 CIP 类型解析与原始字节）";
        //
        // txtRaw
        //
        this.txtRaw.Dock = System.Windows.Forms.DockStyle.Top;
        this.txtRaw.Font = new System.Drawing.Font("Consolas", 9.5F);
        this.txtRaw.Location = new System.Drawing.Point(8, 20);
        this.txtRaw.Multiline = true;
        this.txtRaw.Name = "txtRaw";
        this.txtRaw.ReadOnly = true;
        this.txtRaw.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtRaw.Size = new System.Drawing.Size(884, 90);
        this.txtRaw.TabIndex = 1;
        //
        // dgvResult
        //
        this.dgvResult.AllowUserToAddRows = false;
        this.dgvResult.AllowUserToDeleteRows = false;
        this.dgvResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvResult.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colOffset,
        this.colInt,
        this.colDint,
        this.colReal,
        this.colLint,
        this.colBool});
        this.dgvResult.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvResult.Location = new System.Drawing.Point(8, 80);
        this.dgvResult.Name = "dgvResult";
        this.dgvResult.ReadOnly = true;
        this.dgvResult.RowHeadersVisible = false;
        this.dgvResult.Size = new System.Drawing.Size(884, 222);
        this.dgvResult.TabIndex = 0;
        //
        // colOffset
        //
        this.colOffset.HeaderText = "元素索引";
        this.colOffset.Name = "colOffset";
        this.colOffset.ReadOnly = true;
        this.colOffset.Width = 80;
        //
        // colInt
        //
        this.colInt.HeaderText = "INT (16位)";
        this.colInt.Name = "colInt";
        this.colInt.ReadOnly = true;
        this.colInt.Width = 110;
        //
        // colDint
        //
        this.colDint.HeaderText = "DINT (32位)";
        this.colDint.Name = "colDint";
        this.colDint.ReadOnly = true;
        this.colDint.Width = 110;
        //
        // colReal
        //
        this.colReal.HeaderText = "REAL (浮点)";
        this.colReal.Name = "colReal";
        this.colReal.ReadOnly = true;
        this.colReal.Width = 130;
        //
        // colLint
        //
        this.colLint.HeaderText = "LINT (64位)";
        this.colLint.Name = "colLint";
        this.colLint.ReadOnly = true;
        this.colLint.Width = 150;
        //
        // colBool
        //
        this.colBool.HeaderText = "BOOL 位状态";
        this.colBool.Name = "colBool";
        this.colBool.ReadOnly = true;
        this.colBool.Width = 130;
        //
        // grpLog
        //
        this.grpLog.Controls.Add(this.rtbLog);
        this.grpLog.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.grpLog.Location = new System.Drawing.Point(0, 430);
        this.grpLog.Name = "grpLog";
        this.grpLog.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpLog.Size = new System.Drawing.Size(900, 189);
        this.grpLog.TabIndex = 3;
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
        // EipPage
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.grpResult);
        this.Controls.Add(this.grpLog);
        this.Controls.Add(this.grpOp);
        this.Controls.Add(this.grpConfig);
        this.Name = "EipPage";
        this.Size = new System.Drawing.Size(900, 834);
        this.grpConfig.ResumeLayout(false);
        this.tblConfig.ResumeLayout(false);
        this.tblConfig.PerformLayout();
        this.grpOp.ResumeLayout(false);
        this.tblOp.ResumeLayout(false);
        this.tblOp.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numCount)).EndInit();
        this.grpResult.ResumeLayout(false);
        this.grpResult.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).EndInit();
        this.grpLog.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.GroupBox grpConfig;
    private System.Windows.Forms.TableLayoutPanel tblConfig;
    private System.Windows.Forms.Label lblIp;
    private System.Windows.Forms.TextBox txtIp;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.TextBox txtPort;
    private System.Windows.Forms.Label lblRoute;
    private System.Windows.Forms.TextBox txtRoute;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Button btnDisconnect;
    private System.Windows.Forms.Label lblState;
    private System.Windows.Forms.GroupBox grpOp;
    private System.Windows.Forms.TableLayoutPanel tblOp;
    private System.Windows.Forms.Label lblTag;
    private System.Windows.Forms.TextBox txtTag;
    private System.Windows.Forms.Label lblCount;
    private System.Windows.Forms.NumericUpDown numCount;
    private System.Windows.Forms.Button btnRead;
    private System.Windows.Forms.Label lblWTag;
    private System.Windows.Forms.TextBox txtWTag;
    private System.Windows.Forms.Label lblWType;
    private System.Windows.Forms.ComboBox cboWType;
    private System.Windows.Forms.Label lblWValue;
    private System.Windows.Forms.TextBox txtWValue;
    private System.Windows.Forms.Button btnWrite;
    private System.Windows.Forms.GroupBox grpResult;
    private System.Windows.Forms.TextBox txtRaw;
    private System.Windows.Forms.DataGridView dgvResult;
    private System.Windows.Forms.DataGridViewTextBoxColumn colOffset;
    private System.Windows.Forms.DataGridViewTextBoxColumn colInt;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDint;
    private System.Windows.Forms.DataGridViewTextBoxColumn colReal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLint;
    private System.Windows.Forms.DataGridViewTextBoxColumn colBool;
    private System.Windows.Forms.GroupBox grpLog;
    private System.Windows.Forms.RichTextBox rtbLog;
    private System.Windows.Forms.CheckBox chkAutoStart;
}
