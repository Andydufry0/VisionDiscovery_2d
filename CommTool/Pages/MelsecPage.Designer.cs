namespace CommTool.Pages;

partial class MelsecPage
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
        this.btnConnect = new System.Windows.Forms.Button();
        this.btnDisconnect = new System.Windows.Forms.Button();
        this.lblState = new System.Windows.Forms.Label();
        this.grpOp = new System.Windows.Forms.GroupBox();
        this.tblOp = new System.Windows.Forms.TableLayoutPanel();
        this.lblAddr = new System.Windows.Forms.Label();
        this.txtAddr = new System.Windows.Forms.TextBox();
        this.lblType = new System.Windows.Forms.Label();
        this.cboType = new System.Windows.Forms.ComboBox();
        this.lblCount = new System.Windows.Forms.Label();
        this.numCount = new System.Windows.Forms.NumericUpDown();
        this.btnRead = new System.Windows.Forms.Button();
        this.lblValue = new System.Windows.Forms.Label();
        this.txtValue = new System.Windows.Forms.TextBox();
        this.btnWrite = new System.Windows.Forms.Button();
        this.grpResult = new System.Windows.Forms.GroupBox();
        this.dgvResult = new System.Windows.Forms.DataGridView();
        this.colAddr = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.grpLog = new System.Windows.Forms.GroupBox();
        this.rtbLog = new System.Windows.Forms.RichTextBox();
        this.chkAutoStart = new System.Windows.Forms.CheckBox();
        this.grpConfig.SuspendLayout();
        this.tblConfig.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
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
        this.grpConfig.Text = "连接配置（HslCommunication MelsecMcNet，端口 5007 或 6000，视设备型号而定）";
        //
        // tblConfig
        //
        this.tblConfig.ColumnCount = 8;
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblConfig.Controls.Add(this.lblIp, 0, 0);
        this.tblConfig.Controls.Add(this.txtIp, 1, 0);
        this.tblConfig.Controls.Add(this.lblPort, 2, 0);
        this.tblConfig.Controls.Add(this.numPort, 3, 0);
        this.tblConfig.Controls.Add(this.btnConnect, 4, 0);
        this.tblConfig.Controls.Add(this.btnDisconnect, 5, 0);
        this.tblConfig.Controls.Add(this.lblState, 6, 0);
        this.tblConfig.Controls.Add(this.chkAutoStart, 7, 0);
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
        // numPort
        //
        this.numPort.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        this.numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numPort.Name = "numPort";
        this.numPort.Value = new decimal(new int[] { 5007, 0, 0, 0 });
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
        this.lblState.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblState.AutoSize = false;
        this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblState.ForeColor = System.Drawing.Color.Gray;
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
        this.grpOp.Text = "数据读写（地址示例: D100 / W100 / M100 / X0 / Y0 / R0 / ZR100）";
        //
        // tblOp
        //
        this.tblOp.ColumnCount = 10;
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblOp.Controls.Add(this.lblAddr, 0, 0);
        this.tblOp.Controls.Add(this.txtAddr, 1, 0);
        this.tblOp.Controls.Add(this.lblType, 2, 0);
        this.tblOp.Controls.Add(this.cboType, 3, 0);
        this.tblOp.Controls.Add(this.lblCount, 4, 0);
        this.tblOp.Controls.Add(this.numCount, 5, 0);
        this.tblOp.Controls.Add(this.btnRead, 6, 0);
        this.tblOp.Controls.Add(this.lblValue, 7, 0);
        this.tblOp.Controls.Add(this.txtValue, 8, 0);
        this.tblOp.Controls.Add(this.btnWrite, 9, 0);
        this.tblOp.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblOp.Location = new System.Drawing.Point(8, 20);
        this.tblOp.Name = "tblOp";
        this.tblOp.RowCount = 1;
        this.tblOp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblOp.Size = new System.Drawing.Size(884, 38);
        this.tblOp.TabIndex = 0;
        //
        // lblAddr
        //
        this.lblAddr.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblAddr.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblAddr.AutoSize = true;
        this.lblAddr.Name = "lblAddr";

        this.lblAddr.Text = "地址:";
        //
        // txtAddr
        //
        this.txtAddr.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtAddr.Name = "txtAddr";
        this.txtAddr.Text = "D100";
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
        this.cboType.Items.AddRange(new object[] { "Int16", "UInt16", "Int32", "UInt32", "Float", "Bool" });
        this.cboType.Name = "cboType";
        this.cboType.Text = "Int16";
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
        this.numCount.Maximum = new decimal(new int[] { 960, 0, 0, 0 });
        this.numCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numCount.Name = "numCount";
        this.numCount.Value = new decimal(new int[] { 10, 0, 0, 0 });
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
        this.lblValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblValue.AutoSize = true;
        this.lblValue.Name = "lblValue";

        this.lblValue.Text = "值:";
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
        this.colValue});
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
        this.colAddr.HeaderText = "地址";
        this.colAddr.Name = "colAddr";
        this.colAddr.ReadOnly = true;
        this.colAddr.Width = 160;
        //
        // colValue
        //
        this.colValue.HeaderText = "值";
        this.colValue.Name = "colValue";
        this.colValue.ReadOnly = true;
        this.colValue.Width = 300;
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
        // MelsecPage
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.grpResult);
        this.Controls.Add(this.grpLog);
        this.Controls.Add(this.grpOp);
        this.Controls.Add(this.grpConfig);
        this.Name = "MelsecPage";
        this.Size = new System.Drawing.Size(900, 834);
        this.grpConfig.ResumeLayout(false);
        this.tblConfig.ResumeLayout(false);
        this.tblConfig.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
        this.grpOp.ResumeLayout(false);
        this.tblOp.ResumeLayout(false);
        this.tblOp.PerformLayout();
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
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Button btnDisconnect;
    private System.Windows.Forms.Label lblState;
    private System.Windows.Forms.GroupBox grpOp;
    private System.Windows.Forms.TableLayoutPanel tblOp;
    private System.Windows.Forms.Label lblAddr;
    private System.Windows.Forms.TextBox txtAddr;
    private System.Windows.Forms.Label lblType;
    private System.Windows.Forms.ComboBox cboType;
    private System.Windows.Forms.Label lblCount;
    private System.Windows.Forms.NumericUpDown numCount;
    private System.Windows.Forms.Button btnRead;
    private System.Windows.Forms.Label lblValue;
    private System.Windows.Forms.TextBox txtValue;
    private System.Windows.Forms.Button btnWrite;
    private System.Windows.Forms.GroupBox grpResult;
    private System.Windows.Forms.DataGridView dgvResult;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAddr;
    private System.Windows.Forms.DataGridViewTextBoxColumn colValue;
    private System.Windows.Forms.GroupBox grpLog;
    private System.Windows.Forms.RichTextBox rtbLog;
    private System.Windows.Forms.CheckBox chkAutoStart;
}
