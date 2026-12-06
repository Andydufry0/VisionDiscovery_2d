namespace CommTool.Pages;

partial class ModbusTcpServerPage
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
        this.lblUnit = new System.Windows.Forms.Label();
        this.numUnit = new System.Windows.Forms.NumericUpDown();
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
        this.grpData = new System.Windows.Forms.GroupBox();
        this.tabData = new System.Windows.Forms.TabControl();
        this.tabHolding = new System.Windows.Forms.TabPage();
        this.dgvHolding = new System.Windows.Forms.DataGridView();
        this.colHAddr = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colHValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colHFloat = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.tabCoils = new System.Windows.Forms.TabPage();
        this.dgvCoils = new System.Windows.Forms.DataGridView();
        this.colCAddr = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colCValue = new System.Windows.Forms.DataGridViewCheckBoxColumn();
        this.grpLog = new System.Windows.Forms.GroupBox();
        this.rtbLog = new System.Windows.Forms.RichTextBox();
        this.chkAutoStart = new System.Windows.Forms.CheckBox();
        this.grpConfig.SuspendLayout();
        this.tblConfig.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numUnit)).BeginInit();
        this.grpData.SuspendLayout();
        this.tabData.SuspendLayout();
        this.tabHolding.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvHolding)).BeginInit();
        this.tabCoils.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvCoils)).BeginInit();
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
        this.grpConfig.Size = new System.Drawing.Size(900, 138);
        this.grpConfig.TabIndex = 0;
        this.grpConfig.TabStop = false;
        this.grpConfig.Text = "从站配置（FluentModbus ModbusTcpServer，Apache-2.0）";
        //
        // tblConfig
        //
        this.tblConfig.ColumnCount = 12;
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.Controls.Add(this.lblBindIp, 0, 0);
        this.tblConfig.Controls.Add(this.cboBindIp, 1, 0);
        this.tblConfig.Controls.Add(this.lblPort, 2, 0);
        this.tblConfig.Controls.Add(this.numPort, 3, 0);
        this.tblConfig.Controls.Add(this.lblUnit, 4, 0);
        this.tblConfig.Controls.Add(this.numUnit, 5, 0);
        this.tblConfig.Controls.Add(this.btnStart, 6, 0);
        this.tblConfig.Controls.Add(this.btnStop, 7, 0);
        this.tblConfig.Controls.Add(this.lblState, 8, 0);
        this.tblConfig.Controls.Add(this.lblClients, 9, 0);
        this.tblConfig.Controls.Add(this.chkAutoStart, 11, 0);
        this.tblConfig.Controls.Add(this.lblAddrTitle, 0, 1);
        this.tblConfig.Controls.Add(this.txtAddr, 1, 1);
        this.tblConfig.Controls.Add(this.btnRefreshAddr, 9, 1);
        this.tblConfig.Controls.Add(this.btnCopyAddr, 10, 1);
        this.tblConfig.SetColumnSpan(this.txtAddr, 8);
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
        this.numPort.Value = new decimal(new int[] { 502, 0, 0, 0 });
        //
        // lblUnit
        //
        this.lblUnit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblUnit.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblUnit.AutoSize = true;
        this.lblUnit.Name = "lblUnit";

        this.lblUnit.Text = "站号:";
        //
        // numUnit
        //
        this.numUnit.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numUnit.Maximum = new decimal(new int[] { 247, 0, 0, 0 });
        this.numUnit.Name = "numUnit";
        this.numUnit.Value = new decimal(new int[] { 1, 0, 0, 0 });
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
        // lblClients
        //
        this.lblClients.Anchor = System.Windows.Forms.AnchorStyles.Right;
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
        this.lblAddrTitle.Text = "主站连接地址:";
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
        // grpData
        //
        this.grpData.Controls.Add(this.tabData);
        this.grpData.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpData.Location = new System.Drawing.Point(0, 62);
        this.grpData.Name = "grpData";
        this.grpData.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpData.Size = new System.Drawing.Size(900, 374);
        this.grpData.TabIndex = 1;
        this.grpData.TabStop = false;
        this.grpData.Text = "数据区（灰色为远程只读，双击单元格可编辑保持寄存器/线圈）";
        //
        // tabData
        //
        this.tabData.Controls.Add(this.tabHolding);
        this.tabData.Controls.Add(this.tabCoils);
        this.tabData.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabData.Location = new System.Drawing.Point(8, 20);
        this.tabData.Name = "tabData";
        this.tabData.SelectedIndex = 0;
        this.tabData.Size = new System.Drawing.Size(884, 350);
        this.tabData.TabIndex = 0;
        //
        // tabHolding
        //
        this.tabHolding.Controls.Add(this.dgvHolding);
        this.tabHolding.Location = new System.Drawing.Point(4, 26);
        this.tabHolding.Name = "tabHolding";
        this.tabHolding.Padding = new System.Windows.Forms.Padding(4);
        this.tabHolding.Size = new System.Drawing.Size(876, 320);
        this.tabHolding.TabIndex = 0;
        this.tabHolding.Text = "保持寄存器 (FC03/06/16)";
        //
        // dgvHolding
        //
        this.dgvHolding.AllowUserToAddRows = false;
        this.dgvHolding.AllowUserToDeleteRows = false;
        this.dgvHolding.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvHolding.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colHAddr,
        this.colHValue,
        this.colHFloat});
        this.dgvHolding.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvHolding.Location = new System.Drawing.Point(4, 4);
        this.dgvHolding.Name = "dgvHolding";
        this.dgvHolding.RowHeadersVisible = false;
        this.dgvHolding.Size = new System.Drawing.Size(868, 312);
        this.dgvHolding.TabIndex = 0;
        this.dgvHolding.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHolding_CellValueChanged);
        //
        // colHAddr
        //
        this.colHAddr.HeaderText = "地址";
        this.colHAddr.Name = "colHAddr";
        this.colHAddr.ReadOnly = true;
        this.colHAddr.Width = 80;
        //
        // colHValue
        //
        this.colHValue.HeaderText = "值 (UInt16)";
        this.colHValue.Name = "colHValue";
        this.colHValue.Width = 160;
        //
        // colHFloat
        //
        this.colHFloat.HeaderText = "Float 解析 (地址+地址+1)";
        this.colHFloat.Name = "colHFloat";
        this.colHFloat.ReadOnly = true;
        this.colHFloat.Width = 220;
        //
        // tabCoils
        //
        this.tabCoils.Controls.Add(this.dgvCoils);
        this.tabCoils.Location = new System.Drawing.Point(4, 26);
        this.tabCoils.Name = "tabCoils";
        this.tabCoils.Padding = new System.Windows.Forms.Padding(4);
        this.tabCoils.Size = new System.Drawing.Size(876, 320);
        this.tabCoils.TabIndex = 1;
        this.tabCoils.Text = "线圈 (FC01/05/15)";
        //
        // dgvCoils
        //
        this.dgvCoils.AllowUserToAddRows = false;
        this.dgvCoils.AllowUserToDeleteRows = false;
        this.dgvCoils.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvCoils.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colCAddr,
        this.colCValue});
        this.dgvCoils.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvCoils.Location = new System.Drawing.Point(4, 4);
        this.dgvCoils.Name = "dgvCoils";
        this.dgvCoils.RowHeadersVisible = false;
        this.dgvCoils.Size = new System.Drawing.Size(868, 312);
        this.dgvCoils.TabIndex = 0;
        this.dgvCoils.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCoils_CellValueChanged);
        //
        // colCAddr
        //
        this.colCAddr.HeaderText = "地址";
        this.colCAddr.Name = "colCAddr";
        this.colCAddr.ReadOnly = true;
        this.colCAddr.Width = 80;
        //
        // colCValue
        //
        this.colCValue.HeaderText = "值 (ON/OFF)";
        this.colCValue.Name = "colCValue";
        this.colCValue.Width = 160;
        //
        // grpLog
        //
        this.grpLog.Controls.Add(this.rtbLog);
        this.grpLog.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.grpLog.Location = new System.Drawing.Point(0, 436);
        this.grpLog.Name = "grpLog";
        this.grpLog.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpLog.Size = new System.Drawing.Size(900, 180);
        this.grpLog.TabIndex = 2;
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
        this.rtbLog.Size = new System.Drawing.Size(884, 96);
        this.rtbLog.TabIndex = 0;
        this.rtbLog.Text = "";
        //
        // ModbusTcpServerPage
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.grpData);
        this.Controls.Add(this.grpLog);
        this.Controls.Add(this.grpConfig);
        this.Name = "ModbusTcpServerPage";
        this.Size = new System.Drawing.Size(900, 834);
        this.grpConfig.ResumeLayout(false);
        this.tblConfig.ResumeLayout(false);
        this.tblConfig.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numUnit)).EndInit();
        this.grpData.ResumeLayout(false);
        this.tabData.ResumeLayout(false);
        this.tabHolding.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvHolding)).EndInit();
        this.tabCoils.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvCoils)).EndInit();
        this.grpLog.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.GroupBox grpConfig;
    private System.Windows.Forms.TableLayoutPanel tblConfig;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.NumericUpDown numPort;
    private System.Windows.Forms.Label lblUnit;
    private System.Windows.Forms.NumericUpDown numUnit;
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
    private System.Windows.Forms.GroupBox grpData;
    private System.Windows.Forms.TabControl tabData;
    private System.Windows.Forms.TabPage tabHolding;
    private System.Windows.Forms.DataGridView dgvHolding;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHAddr;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHValue;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHFloat;
    private System.Windows.Forms.TabPage tabCoils;
    private System.Windows.Forms.DataGridView dgvCoils;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCAddr;
    private System.Windows.Forms.DataGridViewCheckBoxColumn colCValue;
    private System.Windows.Forms.GroupBox grpLog;
    private System.Windows.Forms.RichTextBox rtbLog;
    private System.Windows.Forms.CheckBox chkAutoStart;
}
