namespace CommTool.Pages;

partial class ModbusTcpClientPage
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
        this.numPort = new System.Windows.Forms.NumericUpDown();
        this.lblStation = new System.Windows.Forms.Label();
        this.numStation = new System.Windows.Forms.NumericUpDown();
        this.btnConnect = new System.Windows.Forms.Button();
        this.btnDisconnect = new System.Windows.Forms.Button();
        this.lblState = new System.Windows.Forms.Label();
        this.btnScan = new System.Windows.Forms.Button();
        this.grpRead = new System.Windows.Forms.GroupBox();
        this.tblRead = new System.Windows.Forms.TableLayoutPanel();
        this.lblAddr = new System.Windows.Forms.Label();
        this.numAddr = new System.Windows.Forms.NumericUpDown();
        this.lblCount = new System.Windows.Forms.Label();
        this.numCount = new System.Windows.Forms.NumericUpDown();
        this.lblType = new System.Windows.Forms.Label();
        this.cboType = new System.Windows.Forms.ComboBox();
        this.btnRead = new System.Windows.Forms.Button();
        this.lblWrite = new System.Windows.Forms.Label();
        this.txtWriteValue = new System.Windows.Forms.TextBox();
        this.btnWrite = new System.Windows.Forms.Button();
        this.grpResult = new System.Windows.Forms.GroupBox();
        this.dgvResult = new System.Windows.Forms.DataGridView();
        this.colAddr = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colHex = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.grpLog = new System.Windows.Forms.GroupBox();
        this.rtbLog = new System.Windows.Forms.RichTextBox();
        this.chkAutoStart = new System.Windows.Forms.CheckBox();
        this.grpConfig.SuspendLayout();
        this.tblConfig.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numStation)).BeginInit();
        this.grpRead.SuspendLayout();
        this.tblRead.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numAddr)).BeginInit();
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
        this.grpConfig.Size = new System.Drawing.Size(900, 66);
        this.grpConfig.TabIndex = 0;
        this.grpConfig.TabStop = false;
        this.grpConfig.Text = "连接配置（HslCommunication ModbusTcpNet）";
        //
        // tblConfig
        //
        this.tblConfig.ColumnCount = 12;
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.Controls.Add(this.lblIp, 0, 0);
        this.tblConfig.Controls.Add(this.txtIp, 1, 0);
        this.tblConfig.Controls.Add(this.btnScan, 2, 0);
        this.tblConfig.Controls.Add(this.lblPort, 3, 0);
        this.tblConfig.Controls.Add(this.numPort, 4, 0);
        this.tblConfig.Controls.Add(this.lblStation, 5, 0);
        this.tblConfig.Controls.Add(this.numStation, 6, 0);
        this.tblConfig.Controls.Add(this.btnConnect, 7, 0);
        this.tblConfig.Controls.Add(this.btnDisconnect, 8, 0);
        this.tblConfig.Controls.Add(this.lblState, 10, 0);
        this.tblConfig.Controls.Add(this.chkAutoStart, 11, 0);
        this.tblConfig.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblConfig.Location = new System.Drawing.Point(8, 20);
        this.tblConfig.Name = "tblConfig";
        this.tblConfig.RowCount = 1;
        this.tblConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblConfig.Size = new System.Drawing.Size(884, 42);
        this.tblConfig.TabIndex = 0;
        //
        // btnScan
        //
        this.btnScan.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnScan.AutoSize = false;
        this.btnScan.Font = new System.Drawing.Font("Segoe MDL2 Assets", 9F);
        this.btnScan.Margin = new System.Windows.Forms.Padding(4, 3, 6, 3);
        this.btnScan.Name = "btnScan";
        this.btnScan.Padding = new System.Windows.Forms.Padding(1, 0, 0, 0);
        this.btnScan.Size = new System.Drawing.Size(30, 30);
        this.btnScan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.btnScan.Text = "\uE72C";
        this.btnScan.Click += new System.EventHandler(this.btnScan_Click);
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
        this.txtIp.PlaceholderText = "PLC 的 IP，如 192.168.1.88";
        this.txtIp.Text = "";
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
        // lblStation
        //
        this.lblStation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblStation.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblStation.AutoSize = true;
        this.lblStation.Name = "lblStation";

        this.lblStation.Text = "站号:";
        //
        // numStation
        //
        this.numStation.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numStation.Maximum = new decimal(new int[] { 247, 0, 0, 0 });
        this.numStation.Name = "numStation";
        this.numStation.Value = new decimal(new int[] { 1, 0, 0, 0 });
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
        this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.lblState.ForeColor = System.Drawing.Color.Gray;
        this.lblState.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblState.AutoSize = true;
        this.lblState.Name = "lblState";

        this.lblState.Text = "● 未连接";
        //
        // grpRead
        //
        this.grpRead.Controls.Add(this.tblRead);
        this.grpRead.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpRead.Location = new System.Drawing.Point(0, 62);
        this.grpRead.Name = "grpRead";
        this.grpRead.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpRead.Size = new System.Drawing.Size(900, 93);
        this.grpRead.TabIndex = 1;
        this.grpRead.TabStop = false;
        this.grpRead.Text = "数据读写（FC03 读 / FC06·FC16 写）";
        //
        // tblRead
        //
        this.tblRead.ColumnCount = 10;
        this.tblRead.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblRead.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        this.tblRead.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblRead.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        this.tblRead.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblRead.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
        this.tblRead.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblRead.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblRead.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblRead.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tblRead.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblRead.Controls.Add(this.lblAddr, 0, 0);
        this.tblRead.Controls.Add(this.numAddr, 1, 0);
        this.tblRead.Controls.Add(this.lblCount, 2, 0);
        this.tblRead.Controls.Add(this.numCount, 3, 0);
        this.tblRead.Controls.Add(this.lblType, 4, 0);
        this.tblRead.Controls.Add(this.cboType, 5, 0);
        this.tblRead.Controls.Add(this.btnRead, 6, 0);
        this.tblRead.Controls.Add(this.lblWrite, 7, 0);
        this.tblRead.Controls.Add(this.txtWriteValue, 8, 0);
        this.tblRead.Controls.Add(this.btnWrite, 9, 0);
        this.tblRead.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblRead.Location = new System.Drawing.Point(8, 20);
        this.tblRead.Name = "tblRead";
        this.tblRead.RowCount = 1;
        this.tblRead.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblRead.Size = new System.Drawing.Size(884, 38);
        this.tblRead.TabIndex = 0;
        //
        // lblAddr
        //
        this.lblAddr.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblAddr.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblAddr.AutoSize = true;
        this.lblAddr.Name = "lblAddr";

        this.lblAddr.Text = "地址:";
        //
        // numAddr
        //
        this.numAddr.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numAddr.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        this.numAddr.Name = "numAddr";
        this.numAddr.Value = new decimal(new int[] { 100, 0, 0, 0 });
        //
        // lblCount
        //
        this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblCount.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblCount.AutoSize = true;
        this.lblCount.Name = "lblCount";

        this.lblCount.Text = "数量:";
        //
        // numCount
        //
        this.numCount.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numCount.Maximum = new decimal(new int[] { 125, 0, 0, 0 });
        this.numCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numCount.Name = "numCount";
        this.numCount.Value = new decimal(new int[] { 10, 0, 0, 0 });
        //
        // lblType
        //
        this.lblType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblType.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblType.AutoSize = true;
        this.lblType.Name = "lblType";

        this.lblType.Text = "类型:";
        //
        // cboType
        //
        this.cboType.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboType.Items.AddRange(new object[] { "Int16", "UInt16", "Int32", "UInt32", "Float" });
        this.cboType.Name = "cboType";
        this.cboType.Text = "Int16";
        //
        // btnRead
        //
        this.btnRead.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnRead.AutoSize = true;
        this.btnRead.Name = "btnRead";

        this.btnRead.Text = "读取";
        this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
        //
        // lblWrite
        //
        this.lblWrite.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblWrite.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblWrite.AutoSize = true;
        this.lblWrite.Name = "lblWrite";

        this.lblWrite.Text = "写入值:";
        //
        // txtWriteValue
        //
        this.txtWriteValue.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtWriteValue.Name = "txtWriteValue";
        this.txtWriteValue.Text = "1234";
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
        this.grpResult.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpResult.Location = new System.Drawing.Point(0, 124);
        this.grpResult.Name = "grpResult";
        this.grpResult.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpResult.Size = new System.Drawing.Size(900, 306);
        this.grpResult.TabIndex = 2;
        this.grpResult.TabStop = false;
        this.grpResult.Text = "读取结果";
        //
        // dgvResult
        //
        this.dgvResult.AllowUserToAddRows = false;
        this.dgvResult.AllowUserToDeleteRows = false;
        this.dgvResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvResult.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colAddr,
        this.colValue,
        this.colHex});
        this.dgvResult.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvResult.Location = new System.Drawing.Point(8, 20);
        this.dgvResult.Name = "dgvResult";
        this.dgvResult.ReadOnly = true;
        this.dgvResult.RowHeadersVisible = false;
        this.dgvResult.Size = new System.Drawing.Size(884, 282);
        this.dgvResult.TabIndex = 0;
        //
        // colAddr
        //
        this.colAddr.HeaderText = "寄存器地址";
        this.colAddr.Name = "colAddr";
        this.colAddr.ReadOnly = true;
        this.colAddr.Width = 120;
        //
        // colValue
        //
        this.colValue.HeaderText = "值（十进制）";
        this.colValue.Name = "colValue";
        this.colValue.ReadOnly = true;
        this.colValue.Width = 200;
        //
        // colHex
        //
        this.colHex.HeaderText = "HEX";
        this.colHex.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        this.colHex.Name = "colHex";
        this.colHex.ReadOnly = true;
        this.colHex.Width = 300;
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
        // ModbusTcpClientPage
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.grpResult);
        this.Controls.Add(this.grpLog);
        this.Controls.Add(this.grpRead);
        this.Controls.Add(this.grpConfig);
        this.Name = "ModbusTcpClientPage";
        this.Size = new System.Drawing.Size(900, 834);
        this.grpConfig.ResumeLayout(false);
        this.tblConfig.ResumeLayout(false);
        this.tblConfig.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numStation)).EndInit();
        this.grpRead.ResumeLayout(false);
        this.tblRead.ResumeLayout(false);
        this.tblRead.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numAddr)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numCount)).EndInit();
        this.grpResult.ResumeLayout(false);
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
    private System.Windows.Forms.NumericUpDown numPort;
    private System.Windows.Forms.Label lblStation;
    private System.Windows.Forms.NumericUpDown numStation;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Button btnDisconnect;
    private System.Windows.Forms.Label lblState;
    private System.Windows.Forms.Button btnScan;
    private System.Windows.Forms.GroupBox grpRead;
    private System.Windows.Forms.TableLayoutPanel tblRead;
    private System.Windows.Forms.Label lblAddr;
    private System.Windows.Forms.NumericUpDown numAddr;
    private System.Windows.Forms.Label lblCount;
    private System.Windows.Forms.NumericUpDown numCount;
    private System.Windows.Forms.Label lblType;
    private System.Windows.Forms.ComboBox cboType;
    private System.Windows.Forms.Button btnRead;
    private System.Windows.Forms.Label lblWrite;
    private System.Windows.Forms.TextBox txtWriteValue;
    private System.Windows.Forms.Button btnWrite;
    private System.Windows.Forms.GroupBox grpResult;
    private System.Windows.Forms.DataGridView dgvResult;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAddr;
    private System.Windows.Forms.DataGridViewTextBoxColumn colValue;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHex;
    private System.Windows.Forms.GroupBox grpLog;
    private System.Windows.Forms.RichTextBox rtbLog;
    private System.Windows.Forms.CheckBox chkAutoStart;
}
