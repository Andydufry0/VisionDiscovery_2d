namespace CommTool.Pages;

partial class ModbusRtuClientPage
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
        this.serialPanel = new CommTool.Services.SerialPortPanel();
        this.lblStation = new System.Windows.Forms.Label();
        this.numStation = new System.Windows.Forms.NumericUpDown();
        this.btnConnect = new System.Windows.Forms.Button();
        this.btnDisconnect = new System.Windows.Forms.Button();
        this.lblState = new System.Windows.Forms.Label();
        this.grpOp = new System.Windows.Forms.GroupBox();
        this.tblOp = new System.Windows.Forms.TableLayoutPanel();
        this.lblFc = new System.Windows.Forms.Label();
        this.cboFc = new System.Windows.Forms.ComboBox();
        this.lblAddr = new System.Windows.Forms.Label();
        this.numAddr = new System.Windows.Forms.NumericUpDown();
        this.lblCount = new System.Windows.Forms.Label();
        this.numCount = new System.Windows.Forms.NumericUpDown();
        this.lblValue = new System.Windows.Forms.Label();
        this.txtValue = new System.Windows.Forms.TextBox();
        this.btnExecute = new System.Windows.Forms.Button();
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
        ((System.ComponentModel.ISupportInitialize)(this.numStation)).BeginInit();
        this.grpOp.SuspendLayout();
        this.tblOp.SuspendLayout();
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
        this.grpConfig.Size = new System.Drawing.Size(900, 144);
        this.grpConfig.TabIndex = 0;
        this.grpConfig.TabStop = false;
        this.grpConfig.Text = "串口与从站配置（FluentModbus，Apache-2.0）";
        //
        // tblConfig
        //
        this.tblConfig.ColumnCount = 7;
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblConfig.Controls.Add(this.serialPanel, 0, 0);
        this.tblConfig.Controls.Add(this.lblStation, 1, 0);
        this.tblConfig.Controls.Add(this.numStation, 2, 0);
        this.tblConfig.Controls.Add(this.btnConnect, 3, 0);
        this.tblConfig.Controls.Add(this.btnDisconnect, 4, 0);
        this.tblConfig.Controls.Add(this.lblState, 5, 0);
        this.tblConfig.Controls.Add(this.chkAutoStart, 6, 0);
        this.tblConfig.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblConfig.Location = new System.Drawing.Point(8, 20);
        this.tblConfig.Name = "tblConfig";
        this.tblConfig.RowCount = 1;
        this.tblConfig.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblConfig.Size = new System.Drawing.Size(884, 72);
        this.tblConfig.TabIndex = 0;
        //
        // serialPanel
        //
        this.serialPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.serialPanel.Margin = new System.Windows.Forms.Padding(0);
        this.serialPanel.Name = "serialPanel";
        //
        // lblStation
        //
        this.lblStation.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblStation.AutoSize = true;
        this.lblStation.Name = "lblStation";

        this.lblStation.Text = "站号:";
        //
        // numStation
        //
        this.numStation.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numStation.Maximum = new decimal(new int[] { 247, 0, 0, 0 });
        this.numStation.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numStation.Name = "numStation";
        this.numStation.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // btnConnect
        //
        this.btnConnect.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnConnect.AutoSize = true;
        this.btnConnect.Name = "btnConnect";

        this.btnConnect.Text = "打开串口";
        this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
        //
        // btnDisconnect
        //
        this.btnDisconnect.Enabled = false;
        this.btnDisconnect.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnDisconnect.AutoSize = true;
        this.btnDisconnect.Name = "btnDisconnect";

        this.btnDisconnect.Text = "关闭";
        this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
        //
        // lblState
        //
        this.lblState.ForeColor = System.Drawing.Color.Gray;
        this.lblState.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblState.AutoSize = true;
        this.lblState.Name = "lblState";

        this.lblState.Text = "● 未打开";
        //
        // grpOp
        //
        this.grpOp.Controls.Add(this.tblOp);
        this.grpOp.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpOp.Location = new System.Drawing.Point(0, 96);
        this.grpOp.Name = "grpOp";
        this.grpOp.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpOp.Size = new System.Drawing.Size(900, 93);
        this.grpOp.TabIndex = 1;
        this.grpOp.TabStop = false;
        this.grpOp.Text = "功能码操作";
        //
        // tblOp
        //
        this.tblOp.ColumnCount = 10;
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblOp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblOp.Controls.Add(this.lblFc, 0, 0);
        this.tblOp.Controls.Add(this.cboFc, 1, 0);
        this.tblOp.Controls.Add(this.lblAddr, 2, 0);
        this.tblOp.Controls.Add(this.numAddr, 3, 0);
        this.tblOp.Controls.Add(this.lblCount, 4, 0);
        this.tblOp.Controls.Add(this.numCount, 5, 0);
        this.tblOp.Controls.Add(this.lblValue, 6, 0);
        this.tblOp.Controls.Add(this.txtValue, 7, 0);
        this.tblOp.Controls.Add(this.btnExecute, 8, 0);
        this.tblOp.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblOp.Location = new System.Drawing.Point(8, 20);
        this.tblOp.Name = "tblOp";
        this.tblOp.RowCount = 1;
        this.tblOp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblOp.Size = new System.Drawing.Size(884, 38);
        this.tblOp.TabIndex = 0;
        //
        // lblFc
        //
        this.lblFc.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblFc.AutoSize = true;
        this.lblFc.Name = "lblFc";

        this.lblFc.Text = "功能码:";
        //
        // cboFc
        //
        this.cboFc.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboFc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboFc.Items.AddRange(new object[] {
        "01 读线圈",
        "02 读离散输入",
        "03 读保持寄存器",
        "04 读输入寄存器",
        "05 写单个线圈",
        "06 写单个寄存器",
        "15 写多个线圈",
        "16 写多个寄存器"});
        this.cboFc.Name = "cboFc";
        this.cboFc.Text = "03 读保持寄存器";
        //
        // lblAddr
        //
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
        this.numCount.Maximum = new decimal(new int[] { 125, 0, 0, 0 });
        this.numCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numCount.Name = "numCount";
        this.numCount.Value = new decimal(new int[] { 10, 0, 0, 0 });
        //
        // lblValue
        //
        this.lblValue.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblValue.AutoSize = true;
        this.lblValue.Name = "lblValue";

        this.lblValue.Text = "写入值:";
        //
        // txtValue
        //
        this.txtValue.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtValue.Name = "txtValue";
        this.txtValue.Text = "1234";
        //
        // btnExecute
        //
        this.btnExecute.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnExecute.AutoSize = true;
        this.btnExecute.Name = "btnExecute";

        this.btnExecute.Text = "执行";
        this.btnExecute.Click += new System.EventHandler(this.btnExecute_Click);
        //
        // grpResult
        //
        this.grpResult.Controls.Add(this.dgvResult);
        this.grpResult.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpResult.Location = new System.Drawing.Point(0, 158);
        this.grpResult.Name = "grpResult";
        this.grpResult.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpResult.Size = new System.Drawing.Size(900, 272);
        this.grpResult.TabIndex = 2;
        this.grpResult.TabStop = false;
        this.grpResult.Text = "结果";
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
        this.dgvResult.Size = new System.Drawing.Size(884, 248);
        this.dgvResult.TabIndex = 0;
        //
        // colAddr
        //
        this.colAddr.HeaderText = "地址";
        this.colAddr.Name = "colAddr";
        this.colAddr.ReadOnly = true;
        this.colAddr.Width = 100;
        //
        // colValue
        //
        this.colValue.HeaderText = "值";
        this.colValue.Name = "colValue";
        this.colValue.ReadOnly = true;
        this.colValue.Width = 220;
        //
        // colHex
        //
        this.colHex.HeaderText = "HEX";
        this.colHex.Name = "colHex";
        this.colHex.ReadOnly = true;
        this.colHex.Width = 260;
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
        // ModbusRtuClientPage
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.grpResult);
        this.Controls.Add(this.grpLog);
        this.Controls.Add(this.grpOp);
        this.Controls.Add(this.grpConfig);
        this.Name = "ModbusRtuClientPage";
        this.Size = new System.Drawing.Size(900, 834);
        this.grpConfig.ResumeLayout(false);
        this.tblConfig.ResumeLayout(false);
        this.tblConfig.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numStation)).EndInit();
        this.grpOp.ResumeLayout(false);
        this.tblOp.ResumeLayout(false);
        this.tblOp.PerformLayout();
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
    private CommTool.Services.SerialPortPanel serialPanel;
    private System.Windows.Forms.Label lblStation;
    private System.Windows.Forms.NumericUpDown numStation;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Button btnDisconnect;
    private System.Windows.Forms.Label lblState;
    private System.Windows.Forms.GroupBox grpOp;
    private System.Windows.Forms.TableLayoutPanel tblOp;
    private System.Windows.Forms.Label lblFc;
    private System.Windows.Forms.ComboBox cboFc;
    private System.Windows.Forms.Label lblAddr;
    private System.Windows.Forms.NumericUpDown numAddr;
    private System.Windows.Forms.Label lblCount;
    private System.Windows.Forms.NumericUpDown numCount;
    private System.Windows.Forms.Label lblValue;
    private System.Windows.Forms.TextBox txtValue;
    private System.Windows.Forms.Button btnExecute;
    private System.Windows.Forms.GroupBox grpResult;
    private System.Windows.Forms.DataGridView dgvResult;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAddr;
    private System.Windows.Forms.DataGridViewTextBoxColumn colValue;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHex;
    private System.Windows.Forms.GroupBox grpLog;
    private System.Windows.Forms.RichTextBox rtbLog;
    private System.Windows.Forms.CheckBox chkAutoStart;
}
