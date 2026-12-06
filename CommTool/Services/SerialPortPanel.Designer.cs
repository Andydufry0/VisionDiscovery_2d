namespace CommTool.Services;

partial class SerialPortPanel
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
        this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
        this.cboPort = new System.Windows.Forms.ComboBox();
        this.btnRefresh = new System.Windows.Forms.Button();
        this.cboBaudRate = new System.Windows.Forms.ComboBox();
        this.cboDataBits = new System.Windows.Forms.ComboBox();
        this.cboParity = new System.Windows.Forms.ComboBox();
        this.cboStopBits = new System.Windows.Forms.ComboBox();
        this.tableLayoutPanel1.SuspendLayout();
        this.SuspendLayout();
        //
        // tableLayoutPanel1
        //
        this.tableLayoutPanel1.ColumnCount = 6;
        this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
        this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 56F));
        this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
        this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
        this.tableLayoutPanel1.Controls.Add(this.cboPort, 0, 0);
        this.tableLayoutPanel1.Controls.Add(this.btnRefresh, 1, 0);
        this.tableLayoutPanel1.Controls.Add(this.cboBaudRate, 2, 0);
        this.tableLayoutPanel1.Controls.Add(this.cboDataBits, 3, 0);
        this.tableLayoutPanel1.Controls.Add(this.cboParity, 4, 0);
        this.tableLayoutPanel1.Controls.Add(this.cboStopBits, 5, 0);
        this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
        this.tableLayoutPanel1.Name = "tableLayoutPanel1";
        this.tableLayoutPanel1.RowCount = 1;
        this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tableLayoutPanel1.Size = new System.Drawing.Size(520, 26);
        this.tableLayoutPanel1.TabIndex = 0;
        //
        // cboPort
        //
        this.cboPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboPort.Name = "cboPort";
        this.cboPort.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboPort.TabIndex = 0;
        //
        // btnRefresh
        //
        this.btnRefresh.Name = "btnRefresh";
        this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnRefresh.AutoSize = true;
        this.btnRefresh.Font = new System.Drawing.Font("Segoe MDL2 Assets", 9F);
        this.btnRefresh.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
        this.btnRefresh.TabIndex = 1;
        this.btnRefresh.Text = "\uE72C";
        this.btnRefresh.UseVisualStyleBackColor = true;
        this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
        //
        // cboBaudRate
        //
        this.cboBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboBaudRate.Items.AddRange(new object[] { "1200", "2400", "4800", "9600", "19200", "38400", "57600", "115200" });
        this.cboBaudRate.Name = "cboBaudRate";
        this.cboBaudRate.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboBaudRate.TabIndex = 2;
        this.cboBaudRate.Text = "9600";
        //
        // cboDataBits
        //
        this.cboDataBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboDataBits.Items.AddRange(new object[] { "7", "8", "9" });
        this.cboDataBits.Name = "cboDataBits";
        this.cboDataBits.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboDataBits.TabIndex = 3;
        this.cboDataBits.Text = "8";
        //
        // cboParity
        //
        this.cboParity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboParity.Items.AddRange(new object[] { "None", "Odd", "Even", "Mark", "Space" });
        this.cboParity.Name = "cboParity";
        this.cboParity.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboParity.TabIndex = 4;
        this.cboParity.Text = "None";
        //
        // cboStopBits
        //
        this.cboStopBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboStopBits.Items.AddRange(new object[] { "1", "1.5", "2" });
        this.cboStopBits.Name = "cboStopBits";
        this.cboStopBits.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboStopBits.TabIndex = 5;
        this.cboStopBits.Text = "1";
        //
        // SerialPortPanel
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.tableLayoutPanel1);
        this.Name = "SerialPortPanel";
        this.Size = new System.Drawing.Size(520, 26);
        this.tableLayoutPanel1.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    private System.Windows.Forms.ComboBox cboPort;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.ComboBox cboBaudRate;
    private System.Windows.Forms.ComboBox cboDataBits;
    private System.Windows.Forms.ComboBox cboParity;
    private System.Windows.Forms.ComboBox cboStopBits;
}
