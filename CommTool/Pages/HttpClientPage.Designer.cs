namespace CommTool.Pages;

partial class HttpClientPage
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
        this.grpRequest = new System.Windows.Forms.GroupBox();
        this.tblRequest = new System.Windows.Forms.TableLayoutPanel();
        this.lblMethod = new System.Windows.Forms.Label();
        this.cboMethod = new System.Windows.Forms.ComboBox();
        this.lblUrl = new System.Windows.Forms.Label();
        this.txtUrl = new System.Windows.Forms.TextBox();
        this.lblTimeout = new System.Windows.Forms.Label();
        this.numTimeout = new System.Windows.Forms.NumericUpDown();
        this.btnSend = new System.Windows.Forms.Button();
        this.grpHeaders = new System.Windows.Forms.GroupBox();
        this.txtHeaders = new System.Windows.Forms.TextBox();
        this.grpBody = new System.Windows.Forms.GroupBox();
        this.txtBody = new System.Windows.Forms.TextBox();
        this.grpResponse = new System.Windows.Forms.GroupBox();
        this.tblResponse = new System.Windows.Forms.TableLayoutPanel();
        this.lblStatus = new System.Windows.Forms.Label();
        this.rtbHeaders = new System.Windows.Forms.RichTextBox();
        this.rtbBody = new System.Windows.Forms.RichTextBox();
        this.grpRequest.SuspendLayout();
        this.tblRequest.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).BeginInit();
        this.grpHeaders.SuspendLayout();
        this.grpBody.SuspendLayout();
        this.grpResponse.SuspendLayout();
        this.tblResponse.SuspendLayout();
        this.SuspendLayout();
        //
        // grpRequest
        //
        this.grpRequest.Controls.Add(this.tblRequest);
        this.grpRequest.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpRequest.Location = new System.Drawing.Point(0, 0);
        this.grpRequest.Name = "grpRequest";
        this.grpRequest.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpRequest.Size = new System.Drawing.Size(900, 93);
        this.grpRequest.TabIndex = 0;
        this.grpRequest.TabStop = false;
        this.grpRequest.Text = "请求配置";
        //
        // tblRequest
        //
        this.tblRequest.ColumnCount = 7;
        this.tblRequest.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblRequest.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
        this.tblRequest.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblRequest.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblRequest.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblRequest.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
        this.tblRequest.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.tblRequest.Controls.Add(this.lblMethod, 0, 0);
        this.tblRequest.Controls.Add(this.cboMethod, 1, 0);
        this.tblRequest.Controls.Add(this.lblUrl, 2, 0);
        this.tblRequest.Controls.Add(this.txtUrl, 3, 0);
        this.tblRequest.Controls.Add(this.lblTimeout, 4, 0);
        this.tblRequest.Controls.Add(this.numTimeout, 5, 0);
        this.tblRequest.Controls.Add(this.btnSend, 6, 0);
        this.tblRequest.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblRequest.Location = new System.Drawing.Point(8, 20);
        this.tblRequest.Name = "tblRequest";
        this.tblRequest.RowCount = 1;
        this.tblRequest.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblRequest.Size = new System.Drawing.Size(884, 38);
        this.tblRequest.TabIndex = 0;
        //
        // lblMethod
        //
        this.lblMethod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblMethod.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblMethod.AutoSize = true;
        this.lblMethod.Name = "lblMethod";

        this.lblMethod.Text = "方法:";
        //
        // cboMethod
        //
        this.cboMethod.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cboMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboMethod.Items.AddRange(new object[] { "GET", "POST", "PUT", "DELETE", "PATCH", "HEAD" });
        this.cboMethod.Name = "cboMethod";
        this.cboMethod.Text = "GET";
        //
        // lblUrl
        //
        this.lblUrl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblUrl.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblUrl.AutoSize = true;
        this.lblUrl.Name = "lblUrl";

        this.lblUrl.Text = "URL:";
        //
        // txtUrl
        //
        this.txtUrl.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtUrl.Name = "txtUrl";
        this.txtUrl.Text = "http://127.0.0.1:8080/";
        //
        // lblTimeout
        //
        this.lblTimeout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblTimeout.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblTimeout.AutoSize = true;
        this.lblTimeout.Name = "lblTimeout";

        this.lblTimeout.Text = "超时s:";
        //
        // numTimeout
        //
        this.numTimeout.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.numTimeout.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
        this.numTimeout.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numTimeout.Name = "numTimeout";
        this.numTimeout.Value = new decimal(new int[] { 10, 0, 0, 0 });
        //
        // btnSend
        //
        this.btnSend.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.btnSend.AutoSize = true;
        this.btnSend.Name = "btnSend";

        this.btnSend.Text = "发送请求";
        this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
        //
        // grpHeaders
        //
        this.grpHeaders.Controls.Add(this.txtHeaders);
        this.grpHeaders.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpHeaders.Location = new System.Drawing.Point(0, 62);
        this.grpHeaders.Name = "grpHeaders";
        this.grpHeaders.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpHeaders.Size = new System.Drawing.Size(900, 144);
        this.grpHeaders.TabIndex = 1;
        this.grpHeaders.TabStop = false;
        this.grpHeaders.Text = "请求头（每行一条: Key: Value，Content-Type 会同时作为请求体类型）";
        //
        // txtHeaders
        //
        this.txtHeaders.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtHeaders.Multiline = true;
        this.txtHeaders.Name = "txtHeaders";
        this.txtHeaders.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtHeaders.Size = new System.Drawing.Size(884, 72);
        this.txtHeaders.TabIndex = 0;
        this.txtHeaders.Text = "User-Agent: CommTool/1.0";
        //
        // grpBody
        //
        this.grpBody.Controls.Add(this.txtBody);
        this.grpBody.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpBody.Location = new System.Drawing.Point(0, 158);
        this.grpBody.Name = "grpBody";
        this.grpBody.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpBody.Size = new System.Drawing.Size(900, 144);
        this.grpBody.TabIndex = 2;
        this.grpBody.TabStop = false;
        this.grpBody.Text = "请求体（POST/PUT 时发送）";
        //
        // txtBody
        //
        this.txtBody.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtBody.Multiline = true;
        this.txtBody.Name = "txtBody";
        this.txtBody.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtBody.Size = new System.Drawing.Size(884, 72);
        this.txtBody.TabIndex = 0;
        //
        // grpResponse
        //
        this.grpResponse.Controls.Add(this.tblResponse);
        this.grpResponse.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpResponse.Location = new System.Drawing.Point(0, 254);
        this.grpResponse.Name = "grpResponse";
        this.grpResponse.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        this.grpResponse.Size = new System.Drawing.Size(900, 302);
        this.grpResponse.TabIndex = 3;
        this.grpResponse.TabStop = false;
        this.grpResponse.Text = "响应";
        //
        // tblResponse
        //
        this.tblResponse.ColumnCount = 1;
        this.tblResponse.RowCount = 3;
        this.tblResponse.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 39F));
        this.tblResponse.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 144F));
        this.tblResponse.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblResponse.Controls.Add(this.lblStatus, 0, 0);
        this.tblResponse.Controls.Add(this.rtbHeaders, 0, 1);
        this.tblResponse.Controls.Add(this.rtbBody, 0, 2);
        this.tblResponse.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblResponse.Location = new System.Drawing.Point(8, 20);
        this.tblResponse.Name = "tblResponse";
        this.tblResponse.Size = new System.Drawing.Size(884, 278);
        this.tblResponse.TabIndex = 0;
        //
        // lblStatus
        //
        this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblStatus.AutoSize = false;
        this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Text = "状态: -";
        //
        // rtbHeaders
        //
        this.rtbHeaders.BackColor = System.Drawing.Color.White;
        this.rtbHeaders.Dock = System.Windows.Forms.DockStyle.Fill;
        this.rtbHeaders.Font = new System.Drawing.Font("Consolas", 9F);
        this.rtbHeaders.Location = new System.Drawing.Point(3, 29);
        this.rtbHeaders.Name = "rtbHeaders";
        this.rtbHeaders.ReadOnly = true;
        this.rtbHeaders.Size = new System.Drawing.Size(878, 90);
        this.rtbHeaders.TabIndex = 1;
        this.rtbHeaders.Text = "";
        //
        // rtbBody
        //
        this.rtbBody.BackColor = System.Drawing.Color.White;
        this.rtbBody.Dock = System.Windows.Forms.DockStyle.Fill;
        this.rtbBody.Font = new System.Drawing.Font("Consolas", 9.5F);
        this.rtbBody.Location = new System.Drawing.Point(3, 125);
        this.rtbBody.Name = "rtbBody";
        this.rtbBody.ReadOnly = true;
        this.rtbBody.Size = new System.Drawing.Size(878, 150);
        this.rtbBody.TabIndex = 2;
        this.rtbBody.Text = "";
        //
        // HttpClientPage
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.grpResponse);
        this.Controls.Add(this.grpBody);
        this.Controls.Add(this.grpHeaders);
        this.Controls.Add(this.grpRequest);
        this.Name = "HttpClientPage";
        this.Size = new System.Drawing.Size(900, 834);
        this.grpRequest.ResumeLayout(false);
        this.tblRequest.ResumeLayout(false);
        this.tblRequest.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).EndInit();
        this.grpHeaders.ResumeLayout(false);
        this.grpHeaders.PerformLayout();
        this.grpBody.ResumeLayout(false);
        this.grpBody.PerformLayout();
        this.grpResponse.ResumeLayout(false);
        this.tblResponse.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.GroupBox grpRequest;
    private System.Windows.Forms.TableLayoutPanel tblRequest;
    private System.Windows.Forms.Label lblMethod;
    private System.Windows.Forms.ComboBox cboMethod;
    private System.Windows.Forms.Label lblUrl;
    private System.Windows.Forms.TextBox txtUrl;
    private System.Windows.Forms.Label lblTimeout;
    private System.Windows.Forms.NumericUpDown numTimeout;
    private System.Windows.Forms.Button btnSend;
    private System.Windows.Forms.GroupBox grpHeaders;
    private System.Windows.Forms.TextBox txtHeaders;
    private System.Windows.Forms.GroupBox grpBody;
    private System.Windows.Forms.TextBox txtBody;
    private System.Windows.Forms.GroupBox grpResponse;
    private System.Windows.Forms.TableLayoutPanel tblResponse;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.RichTextBox rtbHeaders;
    private System.Windows.Forms.RichTextBox rtbBody;
}
