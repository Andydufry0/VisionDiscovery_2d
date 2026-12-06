namespace Vision_Discovery.FindFit
{
    partial class TrajectoryEditorForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlCenter = new System.Windows.Forms.Panel();
            this.picBox = new ShapeView.Base.PicBox();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCurrentImage = new System.Windows.Forms.Button();
            this.btnOpenImage = new System.Windows.Forms.Button();
            this.btnCalcMiddleLine = new System.Windows.Forms.Button();
            this.pnlLog = new System.Windows.Forms.Panel();
            this.logUserControl1 = new ShapeView.Base.LogUserControl();
            this.lblStatus = new System.Windows.Forms.Label();

            this.pnlCenter.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.pnlLog.SuspendLayout();
            this.SuspendLayout();

            // ============ pnlCenter：中间大图片区 ============
            this.pnlCenter.Controls.Add(this.picBox);
            this.pnlCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCenter.Location = new System.Drawing.Point(0, 48);
            this.pnlCenter.Name = "pnlCenter";
            this.pnlCenter.Size = new System.Drawing.Size(1100, 466);
            this.pnlCenter.TabIndex = 0;

            // picBox（ShapeView 的 PicBox：带滚轮缩放 + 拖拽移动）
            this.picBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picBox.Location = new System.Drawing.Point(0, 0);
            this.picBox.Name = "picBox";
            this.picBox.Size = new System.Drawing.Size(1100, 466);
            this.picBox.TabIndex = 0;

            // ============ pnlTop：顶部按钮栏 ============
            this.pnlTop.Controls.Add(this.flowButtons);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1100, 48);
            this.pnlTop.TabIndex = 1;
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.pnlTop.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);

            // flowButtons
            this.flowButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowButtons.Location = new System.Drawing.Point(6, 0);
            this.flowButtons.Name = "flowButtons";
            this.flowButtons.Size = new System.Drawing.Size(1094, 48);
            this.flowButtons.TabIndex = 0;
            this.flowButtons.WrapContents = false;
            this.flowButtons.Padding = new System.Windows.Forms.Padding(0, 7, 0, 0);
            this.flowButtons.Controls.Add(this.btnCurrentImage);
            this.flowButtons.Controls.Add(this.btnOpenImage);
            this.flowButtons.Controls.Add(this.btnCalcMiddleLine);

            // ---- 当前图片 ----
            this.btnCurrentImage.BackColor = System.Drawing.Color.FromArgb(46, 125, 209);
            this.btnCurrentImage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(20, 80, 150);
            this.btnCurrentImage.FlatAppearance.BorderSize = 1;
            this.btnCurrentImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCurrentImage.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnCurrentImage.ForeColor = System.Drawing.Color.White;
            this.btnCurrentImage.Location = new System.Drawing.Point(3, 10);
            this.btnCurrentImage.Margin = new System.Windows.Forms.Padding(3, 3, 18, 3);
            this.btnCurrentImage.Name = "btnCurrentImage";
            this.btnCurrentImage.Size = new System.Drawing.Size(96, 30);
            this.btnCurrentImage.TabIndex = 0;
            this.btnCurrentImage.Text = "当前图片";
            this.btnCurrentImage.UseVisualStyleBackColor = false;
            this.btnCurrentImage.Click += new System.EventHandler(this.btnCurrentImage_Click);

            // ---- 打开图片 ----
            this.btnOpenImage.BackColor = System.Drawing.Color.FromArgb(46, 125, 209);
            this.btnOpenImage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(20, 80, 150);
            this.btnOpenImage.FlatAppearance.BorderSize = 1;
            this.btnOpenImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenImage.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnOpenImage.ForeColor = System.Drawing.Color.White;
            this.btnOpenImage.Location = new System.Drawing.Point(120, 10);
            this.btnOpenImage.Margin = new System.Windows.Forms.Padding(3, 3, 18, 3);
            this.btnOpenImage.Name = "btnOpenImage";
            this.btnOpenImage.Size = new System.Drawing.Size(96, 30);
            this.btnOpenImage.TabIndex = 1;
            this.btnOpenImage.Text = "打开图片";
            this.btnOpenImage.UseVisualStyleBackColor = false;
            this.btnOpenImage.Click += new System.EventHandler(this.btnOpenImage_Click);

            // ---- 计算中线（主操作，绿色突出）----
            this.btnCalcMiddleLine.BackColor = System.Drawing.Color.FromArgb(46, 158, 91);
            this.btnCalcMiddleLine.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(24, 110, 60);
            this.btnCalcMiddleLine.FlatAppearance.BorderSize = 1;
            this.btnCalcMiddleLine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalcMiddleLine.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnCalcMiddleLine.ForeColor = System.Drawing.Color.White;
            this.btnCalcMiddleLine.Location = new System.Drawing.Point(237, 10);
            this.btnCalcMiddleLine.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnCalcMiddleLine.Name = "btnCalcMiddleLine";
            this.btnCalcMiddleLine.Size = new System.Drawing.Size(110, 30);
            this.btnCalcMiddleLine.TabIndex = 2;
            this.btnCalcMiddleLine.Text = "计算中线";
            this.btnCalcMiddleLine.UseVisualStyleBackColor = false;
            this.btnCalcMiddleLine.Click += new System.EventHandler(this.btnCalcMiddleLine_Click);

            // ============ pnlLog：底部日志/提示区（固定高度 150） ============
            this.pnlLog.Controls.Add(this.logUserControl1);
            this.pnlLog.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLog.Location = new System.Drawing.Point(0, 514);
            this.pnlLog.Name = "pnlLog";
            this.pnlLog.Size = new System.Drawing.Size(1100, 150);
            this.pnlLog.TabIndex = 2;
            this.pnlLog.BackColor = System.Drawing.Color.FromArgb(37, 37, 40);
            this.pnlLog.Padding = new System.Windows.Forms.Padding(4);

            this.logUserControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logUserControl1.Location = new System.Drawing.Point(4, 4);
            this.logUserControl1.Name = "logUserControl1";
            this.logUserControl1.Size = new System.Drawing.Size(1092, 142);
            this.logUserControl1.TabIndex = 0;

            // ============ lblStatus：最底部状态提示条 ============
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(0, 664);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1100, 36);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(214, 219, 224);
            this.lblStatus.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblStatus.Text = "就绪";

            // ============ TrajectoryEditorForm ============
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.BackColor = System.Drawing.Color.FromArgb(31, 31, 33);
            this.Controls.Add(this.pnlCenter);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlLog);
            this.Controls.Add(this.lblStatus);
            this.Name = "TrajectoryEditorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "轨迹检测 - 中线编辑器";

            this.pnlCenter.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.flowButtons.ResumeLayout(false);
            this.pnlLog.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlCenter;
        private ShapeView.Base.PicBox picBox;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private System.Windows.Forms.Button btnCurrentImage;
        private System.Windows.Forms.Button btnOpenImage;
        private System.Windows.Forms.Button btnCalcMiddleLine;
        private System.Windows.Forms.Panel pnlLog;
        private ShapeView.Base.LogUserControl logUserControl1;
        private System.Windows.Forms.Label lblStatus;
    }
}
