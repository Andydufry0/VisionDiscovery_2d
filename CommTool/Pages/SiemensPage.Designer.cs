namespace CommTool.Pages;

partial class SiemensPage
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
        this.lblRack = new System.Windows.Forms.Label();
        this.numRack = new System.Windows.Forms.NumericUpDown();
        this.lblSlot = new System.Windows.Forms.Label();
        this.numSlot = new System.Windows.Forms.NumericUpDown();
        this.btnConnect = new System.Windows.Forms.Button();
        this.btnDisconnect = new System.Windows.Forms.Button();
        this.lblState = new System.Windows.Forms.Label();
        this.grpOp = new System.Windows.Forms.GroupBox();
        this.tblOp = new System.Windows.Forms.TableLayoutPanel();
        this.lblArea = new System.Windows.Forms.Label();
        this.cboArea = new System.Windows.Forms.ComboBox();
        this.lblDb = new System.Windows.Forms.Label();
        this.numDb = new System.Windows.Forms.NumericUpDown();
        this.lblStart = new System.Windows.Forms.Label();
        this.numStart = new System.Windows.Forms.NumericUpDown();
        this.lblLen = new System.Windows.Forms.Label();
        this.numLen = new System.Windows.Forms.NumericUpDown();
        this.btnRead = new System.Windows.Forms.Button();
        this.lblValue = new System.Windows.Forms.Label();
        this.cboWType = new System.Windows.Forms.ComboBox();
        this.txtValue = new System.Windows.Forms.TextBox();
        this.btnWrite = new System.Windows.Forms.Button();
        this.grpResult = new System.Windows.Forms.GroupBox();
        this.txtRaw = new System.Windows.Forms.TextBox();
        this.dgvResult = new System.Windows.Forms.DataGridView();
        this.colOffset = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colInt16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colFloat = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colDint = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.btnCpuInfo = new System.Windows.Forms.Button();
        this.grpLog = new System.Windows.Forms.GroupBox();
        this.rtbLog = new System.Windows.Forms.RichTextBox();
        this.chkAutoStart = new System.Windows.Forms.CheckBox();
        this.grpConfig.SuspendLayout();
        this.tblConfig.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numRack)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numSlot)).BeginInit();
        this.grpOp.SuspendLayout();
        this.tblOp.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numDb)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numStart)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numLen)).BeginInit();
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
        this.grpConfig.Text = "连接配置（Sharp7，S7-300/400/1200/1500；1200/1500 需 PLC 端允许 PUT/GET 且关闭优化访问）";
        //
        // tblConfig
        //
        this.tblConfig.ColumnCount = 12;
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.Controls.Add(this.lblIp, 0, 0);
        this.tblConfig.Controls.Add(this.txtIp, 1, 0);
        this.tblConfig.Controls.Add(this.lblRack, 2, 0);
        this.tblConfig.Controls.Add(this.numRack, 3, 0);
        this.tblConfig.Controls.Add(this.lblSlot, 4, 0);
        this.tblConfig.Controls.Add(this.numSlot, 5, 0);
        this.tblConfig.Controls.Add(this.btnConnect, 6, 0);
        this.tblConfig.Controls.Add(this.btnDisconnect, 7, 0);
        this.tblConfig.Controls.Add(this.btnCpuInfo, 8, 0);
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
        // lblRack
        //
        this.lblRack.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblRack.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblRack.AutoSize = true;
        this.lblRack.Name = "lblRack";

        this.lblRack.Text = "机架:";
        //
        // numRack
        //
        this.numRack.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numRack.Maximum = new decimal(new int[] { 7, 0, 0, 0 });
        this.numRack.Name = "numRack";
        //
        // lblSlot
        //
        this.lblSlot.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblSlot.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblSlot.AutoSize = true;
        this.lblSlot.Name = "lblSlot";

        this.lblSlot.Text = "槽位:";
        //
        // numSlot
        //
        this.numSlot.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numSlot.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
        this.numSlot.Name = "numSlot";
        this.numSlot.Value = new decimal(new int[] { 2, 0, 0, 0 });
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
        // btnCpuInfo
        //
        this.btnCpuInfo.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnCpuInfo.AutoSize = true;
        this.btnCpuInfo.Name = "btnCpuInfo";

        this.btnCpuInfo.Text = "CPU 信息";
        this.btnCpuInfo.Click += new System.EventHandler(this.btnCpuInfo_Click);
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
        this.grpOp.Text = "数据读写（写入按所选类型编码，从起始字节偏移 0 开始）";
        //
        // tblOp
        //
        this.tblOp.ColumnCount = 13;
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 56F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 66F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 66F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblOp.Controls.Add(this.lblArea, 0, 0);
        this.tblOp.Controls.Add(this.cboArea, 1, 0);
        this.tblOp.Controls.Add(this.lblDb, 2, 0);
        this.tblOp.Controls.Add(this.numDb, 3, 0);
        this.tblOp.Controls.Add(this.lblStart, 4, 0);
        this.tblOp.Controls.Add(this.numStart, 5, 0);
        this.tblOp.Controls.Add(this.lblLen, 6, 0);
        this.tblOp.Controls.Add(this.numLen, 7, 0);
        this.tblOp.Controls.Add(this.btnRead, 8, 0);
        this.tblOp.Controls.Add(this.lblValue, 9, 0);
        this.tblOp.Controls.Add(this.cboWType, 10, 0);
        this.tblOp.Controls.Add(this.txtValue, 11, 0);
        this.tblOp.Controls.Add(this.btnWrite, 12, 0);
        this.tblOp.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblOp.Location = new System.Drawing.Point(8, 20);
        this.tblOp.Name = "tblOp";
        this.tblOp.RowCount = 1;
        this.tblOp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblOp.Size = new System.Drawing.Size(884, 38);
        this.tblOp.TabIndex = 0;
        //
        // lblArea
        //
        this.lblArea.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblArea.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblArea.AutoSize = true;
        this.lblArea.Name = "lblArea";

        this.lblArea.Text = "区域:";
        //
        // cboArea
        //
        this.cboArea.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboArea.Items.AddRange(new object[] { "DB", "M区", "E区", "A区" });
        this.cboArea.Name = "cboArea";
        this.cboArea.Text = "DB 数据块";
        //
        // lblDb
        //
        this.lblDb.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblDb.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblDb.AutoSize = true;
        this.lblDb.Name = "lblDb";

        this.lblDb.Text = "DB号:";
        //
        // numDb
        //
        this.numDb.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numDb.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        this.numDb.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numDb.Name = "numDb";
        this.numDb.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // lblStart
        //
        this.lblStart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblStart.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblStart.AutoSize = true;
        this.lblStart.Name = "lblStart";

        this.lblStart.Text = "起始:";
        //
        // numStart
        //
        this.numStart.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numStart.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        this.numStart.Name = "numStart";
        //
        // lblLen
        //
        this.lblLen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblLen.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblLen.AutoSize = true;
        this.lblLen.Name = "lblLen";

        this.lblLen.Text = "长度:";
        //
        // numLen
        //
        this.numLen.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numLen.Maximum = new decimal(new int[] { 512, 0, 0, 0 });
        this.numLen.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
        this.numLen.Name = "numLen";
        this.numLen.Value = new decimal(new int[] { 20, 0, 0, 0 });
        //
        // btnRead
        //
        this.btnRead.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnRead.AutoSize = true;
        this.btnRead.Name = "btnRead";

        this.btnRead.Text = "读取";
        this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
        //
        // lblValue
        //
        this.lblValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblValue.AutoSize = true;
        this.lblValue.Name = "lblValue";

        this.lblValue.Text = "值:";
        //
        // cboWType
        //
        this.cboWType.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboWType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboWType.Items.AddRange(new object[] { "Int16", "Float" });
        this.cboWType.Name = "cboWType";
        this.cboWType.Text = "Int16";
        //
        // txtValue
        //
        this.txtValue.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtValue.Name = "txtValue";
        this.txtValue.Text = "1234";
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
        this.grpResult.Text = "读取结果（原始 HEX 与按偏移解析）";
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
        this.colInt16,
        this.colFloat,
        this.colDint});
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
        this.colOffset.HeaderText = "字节偏移";
        this.colOffset.Name = "colOffset";
        this.colOffset.ReadOnly = true;
        this.colOffset.Width = 90;
        //
        // colInt16
        //
        this.colInt16.HeaderText = "Int16 (WORD)";
        this.colInt16.Name = "colInt16";
        this.colInt16.ReadOnly = true;
        this.colInt16.Width = 150;
        //
        // colFloat
        //
        this.colFloat.HeaderText = "Float (REAL)";
        this.colFloat.Name = "colFloat";
        this.colFloat.ReadOnly = true;
        this.colFloat.Width = 150;
        //
        // colDint
        //
        this.colDint.HeaderText = "DInt (DWORD)";
        this.colDint.Name = "colDint";
        this.colDint.ReadOnly = true;
        this.colDint.Width = 150;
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
        // SiemensPage
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.grpResult);
        this.Controls.Add(this.grpLog);
        this.Controls.Add(this.grpOp);
        this.Controls.Add(this.grpConfig);
        this.Name = "SiemensPage";
        this.Size = new System.Drawing.Size(900, 834);
        this.grpConfig.ResumeLayout(false);
        this.tblConfig.ResumeLayout(false);
        this.tblConfig.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numRack)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numSlot)).EndInit();
        this.grpOp.ResumeLayout(false);
        this.tblOp.ResumeLayout(false);
        this.tblOp.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numDb)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numStart)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numLen)).EndInit();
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
    private System.Windows.Forms.Label lblRack;
    private System.Windows.Forms.NumericUpDown numRack;
    private System.Windows.Forms.Label lblSlot;
    private System.Windows.Forms.NumericUpDown numSlot;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Button btnDisconnect;
    private System.Windows.Forms.Button btnCpuInfo;
    private System.Windows.Forms.Label lblState;
    private System.Windows.Forms.GroupBox grpOp;
    private System.Windows.Forms.TableLayoutPanel tblOp;
    private System.Windows.Forms.Label lblArea;
    private System.Windows.Forms.ComboBox cboArea;
    private System.Windows.Forms.Label lblDb;
    private System.Windows.Forms.NumericUpDown numDb;
    private System.Windows.Forms.Label lblStart;
    private System.Windows.Forms.NumericUpDown numStart;
    private System.Windows.Forms.Label lblLen;
    private System.Windows.Forms.NumericUpDown numLen;
    private System.Windows.Forms.Button btnRead;
    private System.Windows.Forms.Label lblValue;
    private System.Windows.Forms.ComboBox cboWType;
    private System.Windows.Forms.TextBox txtValue;
    private System.Windows.Forms.Button btnWrite;
    private System.Windows.Forms.GroupBox grpResult;
    private System.Windows.Forms.TextBox txtRaw;
    private System.Windows.Forms.DataGridView dgvResult;
    private System.Windows.Forms.DataGridViewTextBoxColumn colOffset;
    private System.Windows.Forms.DataGridViewTextBoxColumn colInt16;
    private System.Windows.Forms.DataGridViewTextBoxColumn colFloat;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDint;
    private System.Windows.Forms.GroupBox grpLog;
    private System.Windows.Forms.RichTextBox rtbLog;
    private System.Windows.Forms.CheckBox chkAutoStart;
}
