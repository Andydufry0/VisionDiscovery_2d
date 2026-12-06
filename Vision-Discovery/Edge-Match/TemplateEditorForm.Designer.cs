namespace Vision_Discovery.Edge_Match
{
    partial class TemplateEditorForm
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
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnEnter = new System.Windows.Forms.Button();
            this.btnCurrentImage = new System.Windows.Forms.Button();
            this.btnOpenImage = new System.Windows.Forms.Button();
            this.pnlSep = new System.Windows.Forms.Panel();
            this.btnMask = new System.Windows.Forms.Button();
            this.lblMask = new System.Windows.Forms.Label();
            this.btnBuildTemplate = new System.Windows.Forms.Button();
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
            // 按钮必须挂进 flowButtons，否则窗体上根本看不到它们
            this.flowButtons.Controls.Add(this.btnCreate);
            this.flowButtons.Controls.Add(this.btnClear);
            this.flowButtons.Controls.Add(this.btnEnter);
            this.flowButtons.Controls.Add(this.btnCurrentImage);
            this.flowButtons.Controls.Add(this.btnOpenImage);
            this.flowButtons.Controls.Add(this.pnlSep);
            this.flowButtons.Controls.Add(this.btnMask);
            this.flowButtons.Controls.Add(this.btnBuildTemplate);
            this.flowButtons.Controls.Add(this.lblMask);

            // ---- Create（创建旋转矩形）----
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
            this.btnCreate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.btnCreate.FlatAppearance.BorderSize = 1;
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnCreate.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26);
            this.btnCreate.Location = new System.Drawing.Point(3, 10);
            this.btnCreate.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(92, 30);
            this.btnCreate.TabIndex = 0;
            this.btnCreate.Text = "Create";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);

            // ---- Clear ----
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.btnClear.FlatAppearance.BorderSize = 1;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26);
            this.btnClear.Location = new System.Drawing.Point(101, 10);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(92, 30);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // ---- Enter ----
            this.btnEnter.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
            this.btnEnter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.btnEnter.FlatAppearance.BorderSize = 1;
            this.btnEnter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnter.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnEnter.ForeColor = System.Drawing.Color.FromArgb(26, 26, 26);
            this.btnEnter.Location = new System.Drawing.Point(199, 10);
            this.btnEnter.Margin = new System.Windows.Forms.Padding(3, 3, 18, 3);
            this.btnEnter.Name = "btnEnter";
            this.btnEnter.Size = new System.Drawing.Size(92, 30);
            this.btnEnter.TabIndex = 2;
            this.btnEnter.Text = "Enter";
            this.btnEnter.UseVisualStyleBackColor = false;
            this.btnEnter.Click += new System.EventHandler(this.btnEnter_Click);

            // ---- 当前图片 ----
            this.btnCurrentImage.BackColor = System.Drawing.Color.FromArgb(46, 125, 209);
            this.btnCurrentImage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(20, 80, 150);
            this.btnCurrentImage.FlatAppearance.BorderSize = 1;
            this.btnCurrentImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCurrentImage.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnCurrentImage.ForeColor = System.Drawing.Color.White;
            this.btnCurrentImage.Location = new System.Drawing.Point(316, 10);
            this.btnCurrentImage.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnCurrentImage.Name = "btnCurrentImage";
            this.btnCurrentImage.Size = new System.Drawing.Size(96, 30);
            this.btnCurrentImage.TabIndex = 3;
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
            this.btnOpenImage.Location = new System.Drawing.Point(418, 10);
            this.btnOpenImage.Margin = new System.Windows.Forms.Padding(3, 3, 18, 3);
            this.btnOpenImage.Name = "btnOpenImage";
            this.btnOpenImage.Size = new System.Drawing.Size(96, 30);
            this.btnOpenImage.TabIndex = 4;
            this.btnOpenImage.Text = "打开图片";
            this.btnOpenImage.UseVisualStyleBackColor = false;
            this.btnOpenImage.Click += new System.EventHandler(this.btnOpenImage_Click);

            // ---- 分隔条：左边是「选区 / 图像来源」，右边是「建模」（掩膜 + 创建模板）----
            // 只加一个 1px 竖线，成本极低，但能从视觉上把「创建模板」和掩膜按钮分成两组，
            // 避免两个按钮挤在一起看着像两个「创建…」。
            this.pnlSep.BackColor = System.Drawing.Color.FromArgb(96, 96, 104);
            this.pnlSep.Margin = new System.Windows.Forms.Padding(12, 9, 12, 0);
            this.pnlSep.Name = "pnlSep";
            this.pnlSep.Size = new System.Drawing.Size(2, 26);
            this.pnlSep.TabIndex = 5;

            // ---- 掩膜（可选步骤：先把不参与建模的干扰区涂掉，再创建模板）----
            //
            // 按钮文字不再用「创建掩膜」：和右边的「创建模板」只差一个字，两个并排放在一起
            // 现场几乎必然点错（而且点错的后果是「以为在建模，其实在画掩膜」）。
            // 改成「掩膜（可选）」——没有「创建」前缀、带括号、字数也不一样，
            // 一眼就能和「创建模板」区分开；括号还顺带说明了这一步可以跳过。
            this.btnMask.BackColor = System.Drawing.Color.FromArgb(176, 112, 38);
            this.btnMask.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(128, 78, 22);
            this.btnMask.FlatAppearance.BorderSize = 1;
            this.btnMask.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMask.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnMask.ForeColor = System.Drawing.Color.White;
            this.btnMask.Location = new System.Drawing.Point(517, 10);
            this.btnMask.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnMask.Name = "btnMask";
            this.btnMask.Size = new System.Drawing.Size(104, 30);
            this.btnMask.TabIndex = 6;
            this.btnMask.Text = "掩膜（可选）";
            this.btnMask.UseVisualStyleBackColor = false;
            this.btnMask.Click += new System.EventHandler(this.btnMask_Click);

            // ---- 掩膜状态文字（一直显示当前是否带掩膜、遮了多少）----
            this.lblMask.AutoSize = true;
            this.lblMask.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMask.ForeColor = System.Drawing.Color.FromArgb(168, 176, 186);
            this.lblMask.Location = new System.Drawing.Point(746, 15);
            this.lblMask.Margin = new System.Windows.Forms.Padding(8, 11, 0, 0);
            this.lblMask.Name = "lblMask";
            this.lblMask.TabIndex = 7;
            this.lblMask.Text = "掩膜：未设置";

            // ---- 创建模板（主操作，绿色突出）----
            this.btnBuildTemplate.BackColor = System.Drawing.Color.FromArgb(46, 158, 91);
            this.btnBuildTemplate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(24, 110, 60);
            this.btnBuildTemplate.FlatAppearance.BorderSize = 1;
            this.btnBuildTemplate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuildTemplate.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnBuildTemplate.ForeColor = System.Drawing.Color.White;
            this.btnBuildTemplate.Location = new System.Drawing.Point(535, 10);
            this.btnBuildTemplate.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnBuildTemplate.Name = "btnBuildTemplate";
            this.btnBuildTemplate.Size = new System.Drawing.Size(110, 30);
            this.btnBuildTemplate.TabIndex = 6;
            this.btnBuildTemplate.Text = "创建模板";
            this.btnBuildTemplate.UseVisualStyleBackColor = false;
            this.btnBuildTemplate.Click += new System.EventHandler(this.btnBuildTemplate_Click);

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

            // ============ TemplateEditorForm ============
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.BackColor = System.Drawing.Color.FromArgb(31, 31, 33);
            // Dock 布局顺序（z-order 高者先布局）：lblStatus(Bottom) → pnlLog(Bottom) → pnlTop(Top) → pnlCenter(Fill 剩余=大图片区)
            this.Controls.Add(this.pnlCenter);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlLog);
            this.Controls.Add(this.lblStatus);
            this.Name = "TemplateEditorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "模板编辑器（旋转矩形 + 掩膜）";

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
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnEnter;
        private System.Windows.Forms.Button btnCurrentImage;
        private System.Windows.Forms.Button btnOpenImage;
        private System.Windows.Forms.Panel pnlSep;
        private System.Windows.Forms.Button btnMask;
        private System.Windows.Forms.Label lblMask;
        private System.Windows.Forms.Button btnBuildTemplate;
        private System.Windows.Forms.Panel pnlLog;
        private ShapeView.Base.LogUserControl logUserControl1;
        private System.Windows.Forms.Label lblStatus;
    }
}
