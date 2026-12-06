namespace Vision_Discovery.Camera
{
    partial class CameraSettingForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        private void InitializeComponent()
        {
            splitContainer1 = new System.Windows.Forms.SplitContainer();
            tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            bnClose = new System.Windows.Forms.Button();
            bnOpen = new System.Windows.Forms.Button();
            cbDeviceList = new System.Windows.Forms.ComboBox();
            bnEnum = new System.Windows.Forms.Button();
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            groupBox7 = new System.Windows.Forms.GroupBox();
            tlpStatus = new System.Windows.Forms.TableLayoutPanel();
            lblCameraInfo = new System.Windows.Forms.Label();
            lblFrameInfo = new System.Windows.Forms.Label();
            lblFps = new System.Windows.Forms.Label();
            groupBoxSave = new System.Windows.Forms.GroupBox();
            tlpSave = new System.Windows.Forms.TableLayoutPanel();
            chkAutoSave = new System.Windows.Forms.CheckBox();
            labelDir = new System.Windows.Forms.Label();
            tlpSaveDir = new System.Windows.Forms.TableLayoutPanel();
            txtSaveDir = new System.Windows.Forms.TextBox();
            bnBrowseSaveDir = new System.Windows.Forms.Button();
            labelFmt = new System.Windows.Forms.Label();
            cboImageFormat = new System.Windows.Forms.ComboBox();
            bnSaveImage = new System.Windows.Forms.Button();
            groupBox4 = new System.Windows.Forms.GroupBox();
            tlpCameraParam = new System.Windows.Forms.TableLayoutPanel();
            label1 = new System.Windows.Forms.Label();
            tbExposure = new System.Windows.Forms.TextBox();
            label2 = new System.Windows.Forms.Label();
            tbGain = new System.Windows.Forms.TextBox();
            label3 = new System.Windows.Forms.Label();
            tbFrameRate = new System.Windows.Forms.TextBox();
            label4 = new System.Windows.Forms.Label();
            cbPixelFormat = new System.Windows.Forms.ComboBox();
            bnGetParam = new System.Windows.Forms.Button();
            bnSetParam = new System.Windows.Forms.Button();
            groupBox5 = new System.Windows.Forms.GroupBox();
            tlpHardTrigger = new System.Windows.Forms.TableLayoutPanel();
            labelLine = new System.Windows.Forms.Label();
            cboTriggerLine = new System.Windows.Forms.ComboBox();
            labelEdge = new System.Windows.Forms.Label();
            cboTriggerEdge = new System.Windows.Forms.ComboBox();
            labelDeb = new System.Windows.Forms.Label();
            txtDebouncer = new System.Windows.Forms.TextBox();
            labelDelay = new System.Windows.Forms.Label();
            txtTriggerDelay = new System.Windows.Forms.TextBox();
            chkTriggerCache = new System.Windows.Forms.CheckBox();
            groupBox2 = new System.Windows.Forms.GroupBox();
            tlpTriggerMode = new System.Windows.Forms.TableLayoutPanel();
            rbSoft = new System.Windows.Forms.RadioButton();
            rbHard = new System.Windows.Forms.RadioButton();
            rbContinuous = new System.Windows.Forms.RadioButton();
            bnStartGrab = new System.Windows.Forms.Button();
            bnStopGrab = new System.Windows.Forms.Button();
            bnTriggerExec = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            groupBox7.SuspendLayout();
            tlpStatus.SuspendLayout();
            groupBoxSave.SuspendLayout();
            tlpSave.SuspendLayout();
            tlpSaveDir.SuspendLayout();
            groupBox4.SuspendLayout();
            tlpCameraParam.SuspendLayout();
            groupBox5.SuspendLayout();
            tlpHardTrigger.SuspendLayout();
            groupBox2.SuspendLayout();
            tlpTriggerMode.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            splitContainer1.Location = new System.Drawing.Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(tableLayoutPanel2);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(tableLayoutPanel1);
            splitContainer1.Size = new System.Drawing.Size(1260, 923);
            splitContainer1.SplitterDistance = 969;
            splitContainer1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(pictureBox1, 0, 1);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 0, 0);
            tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new System.Drawing.Size(969, 923);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            pictureBox1.Location = new System.Drawing.Point(3, 53);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(963, 867);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 20;
            pictureBox1.TabStop = false;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 4;
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            tableLayoutPanel3.Controls.Add(bnClose, 3, 0);
            tableLayoutPanel3.Controls.Add(bnOpen, 2, 0);
            tableLayoutPanel3.Controls.Add(cbDeviceList, 0, 0);
            tableLayoutPanel3.Controls.Add(bnEnum, 1, 0);
            tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new System.Drawing.Size(963, 44);
            tableLayoutPanel3.TabIndex = 19;
            // 
            // bnClose
            // 
            bnClose.Dock = System.Windows.Forms.DockStyle.Fill;
            bnClose.Location = new System.Drawing.Point(846, 3);
            bnClose.Name = "bnClose";
            bnClose.Size = new System.Drawing.Size(114, 38);
            bnClose.TabIndex = 19;
            bnClose.Text = "关闭设备";
            bnClose.UseVisualStyleBackColor = true;
            bnClose.Click += bnClose_Click;
            // 
            // bnOpen
            // 
            bnOpen.Dock = System.Windows.Forms.DockStyle.Fill;
            bnOpen.Location = new System.Drawing.Point(726, 3);
            bnOpen.Name = "bnOpen";
            bnOpen.Size = new System.Drawing.Size(114, 38);
            bnOpen.TabIndex = 18;
            bnOpen.Text = "打开设备";
            bnOpen.UseVisualStyleBackColor = true;
            bnOpen.Click += bnOpen_Click;
            // 
            // cbDeviceList
            // 
            cbDeviceList.Dock = System.Windows.Forms.DockStyle.Fill;
            cbDeviceList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbDeviceList.FormattingEnabled = true;
            cbDeviceList.Location = new System.Drawing.Point(3, 3);
            cbDeviceList.Name = "cbDeviceList";
            cbDeviceList.Size = new System.Drawing.Size(597, 32);
            cbDeviceList.TabIndex = 15;
            cbDeviceList.SelectedIndexChanged += cbDeviceList_SelectedIndexChanged;
            // 
            // bnEnum
            // 
            bnEnum.Dock = System.Windows.Forms.DockStyle.Fill;
            bnEnum.Location = new System.Drawing.Point(606, 3);
            bnEnum.Name = "bnEnum";
            bnEnum.Size = new System.Drawing.Size(114, 38);
            bnEnum.TabIndex = 17;
            bnEnum.Text = "查找设备";
            bnEnum.UseVisualStyleBackColor = true;
            bnEnum.Click += bnEnum_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(groupBox7, 0, 4);
            tableLayoutPanel1.Controls.Add(groupBoxSave, 0, 3);
            tableLayoutPanel1.Controls.Add(groupBox4, 0, 2);
            tableLayoutPanel1.Controls.Add(groupBox5, 0, 1);
            tableLayoutPanel1.Controls.Add(groupBox2, 0, 0);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 22.727272F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 22.727272F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 22.727272F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 18.181818F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.636364F));
            tableLayoutPanel1.Size = new System.Drawing.Size(287, 923);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(tlpStatus);
            groupBox7.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox7.Location = new System.Drawing.Point(3, 797);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new System.Drawing.Size(281, 123);
            groupBox7.TabIndex = 23;
            groupBox7.TabStop = false;
            groupBox7.Text = "状态";
            // 
            // tlpStatus
            // 
            tlpStatus.ColumnCount = 2;
            tlpStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpStatus.Controls.Add(lblCameraInfo, 0, 0);
            tlpStatus.Controls.Add(lblFrameInfo, 0, 1);
            tlpStatus.Controls.Add(lblFps, 0, 2);
            tlpStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpStatus.Location = new System.Drawing.Point(3, 27);
            tlpStatus.Name = "tlpStatus";
            tlpStatus.RowCount = 3;
            tlpStatus.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpStatus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            tlpStatus.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpStatus.Size = new System.Drawing.Size(275, 93);
            tlpStatus.TabIndex = 0;
            // 
            // lblCameraInfo
            // 
            lblCameraInfo.AutoSize = true;
            tlpStatus.SetColumnSpan(lblCameraInfo, 2);
            lblCameraInfo.Location = new System.Drawing.Point(3, 0);
            lblCameraInfo.Name = "lblCameraInfo";
            lblCameraInfo.Size = new System.Drawing.Size(118, 24);
            lblCameraInfo.TabIndex = 0;
            lblCameraInfo.Text = "相机：未打开";
            // 
            // lblFrameInfo
            // 
            tlpStatus.SetColumnSpan(lblFrameInfo, 2);
            lblFrameInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            lblFrameInfo.Location = new System.Drawing.Point(3, 24);
            lblFrameInfo.Name = "lblFrameInfo";
            lblFrameInfo.Size = new System.Drawing.Size(269, 42);
            lblFrameInfo.TabIndex = 1;
            lblFrameInfo.Text = "最新图像：-";
            // 
            // lblFps
            // 
            lblFps.AutoSize = true;
            tlpStatus.SetColumnSpan(lblFps, 2);
            lblFps.Location = new System.Drawing.Point(3, 66);
            lblFps.Name = "lblFps";
            lblFps.Size = new System.Drawing.Size(72, 24);
            lblFps.TabIndex = 2;
            lblFps.Text = "帧率：-";
            // 
            // groupBoxSave
            // 
            groupBoxSave.Controls.Add(tlpSave);
            groupBoxSave.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBoxSave.Location = new System.Drawing.Point(3, 630);
            groupBoxSave.Name = "groupBoxSave";
            groupBoxSave.Size = new System.Drawing.Size(281, 161);
            groupBoxSave.TabIndex = 22;
            groupBoxSave.TabStop = false;
            groupBoxSave.Text = "自动存盘 / 另存";
            // 
            // tlpSave
            // 
            tlpSave.ColumnCount = 2;
            tlpSave.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            tlpSave.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            tlpSave.Controls.Add(chkAutoSave, 0, 0);
            tlpSave.Controls.Add(labelDir, 0, 1);
            tlpSave.Controls.Add(tlpSaveDir, 1, 1);
            tlpSave.Controls.Add(labelFmt, 0, 2);
            tlpSave.Controls.Add(cboImageFormat, 1, 2);
            tlpSave.Controls.Add(bnSaveImage, 0, 3);
            tlpSave.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpSave.Location = new System.Drawing.Point(3, 27);
            tlpSave.Name = "tlpSave";
            tlpSave.RowCount = 4;
            tlpSave.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpSave.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpSave.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpSave.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpSave.Size = new System.Drawing.Size(275, 131);
            tlpSave.TabIndex = 0;
            // 
            // chkAutoSave
            // 
            chkAutoSave.AutoSize = true;
            tlpSave.SetColumnSpan(chkAutoSave, 2);
            chkAutoSave.Location = new System.Drawing.Point(3, 3);
            chkAutoSave.Name = "chkAutoSave";
            chkAutoSave.Size = new System.Drawing.Size(162, 28);
            chkAutoSave.TabIndex = 0;
            chkAutoSave.Text = "拍照后自动存盘";
            chkAutoSave.UseVisualStyleBackColor = true;
            chkAutoSave.CheckedChanged += chkAutoSave_CheckedChanged;
            // 
            // labelDir
            // 
            labelDir.AutoSize = true;
            labelDir.Location = new System.Drawing.Point(3, 34);
            labelDir.Name = "labelDir";
            labelDir.Size = new System.Drawing.Size(82, 24);
            labelDir.TabIndex = 1;
            labelDir.Text = "存图目录";
            // 
            // tlpSaveDir
            // 
            tlpSaveDir.ColumnCount = 2;
            tlpSaveDir.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpSaveDir.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            tlpSaveDir.Controls.Add(txtSaveDir, 0, 0);
            tlpSaveDir.Controls.Add(bnBrowseSaveDir, 1, 0);
            tlpSaveDir.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpSaveDir.Location = new System.Drawing.Point(107, 37);
            tlpSaveDir.Name = "tlpSaveDir";
            tlpSaveDir.RowCount = 1;
            tlpSaveDir.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpSaveDir.Size = new System.Drawing.Size(165, 31);
            tlpSaveDir.TabIndex = 2;
            // 
            // txtSaveDir
            // 
            txtSaveDir.Dock = System.Windows.Forms.DockStyle.Fill;
            txtSaveDir.Location = new System.Drawing.Point(3, 3);
            txtSaveDir.Name = "txtSaveDir";
            txtSaveDir.Size = new System.Drawing.Size(99, 31);
            txtSaveDir.TabIndex = 2;
            // 
            // bnBrowseSaveDir
            // 
            bnBrowseSaveDir.Dock = System.Windows.Forms.DockStyle.Fill;
            bnBrowseSaveDir.Location = new System.Drawing.Point(108, 3);
            bnBrowseSaveDir.Name = "bnBrowseSaveDir";
            bnBrowseSaveDir.Size = new System.Drawing.Size(54, 25);
            bnBrowseSaveDir.TabIndex = 3;
            bnBrowseSaveDir.Text = "浏览...";
            bnBrowseSaveDir.UseVisualStyleBackColor = true;
            bnBrowseSaveDir.Click += bnBrowseSaveDir_Click;
            // 
            // labelFmt
            // 
            labelFmt.AutoSize = true;
            labelFmt.Location = new System.Drawing.Point(3, 71);
            labelFmt.Name = "labelFmt";
            labelFmt.Size = new System.Drawing.Size(82, 24);
            labelFmt.TabIndex = 4;
            labelFmt.Text = "存图格式";
            // 
            // cboImageFormat
            // 
            cboImageFormat.Dock = System.Windows.Forms.DockStyle.Fill;
            cboImageFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboImageFormat.FormattingEnabled = true;
            cboImageFormat.Location = new System.Drawing.Point(107, 74);
            cboImageFormat.Name = "cboImageFormat";
            cboImageFormat.Size = new System.Drawing.Size(165, 32);
            cboImageFormat.TabIndex = 5;
            // 
            // bnSaveImage
            // 
            tlpSave.SetColumnSpan(bnSaveImage, 2);
            bnSaveImage.Dock = System.Windows.Forms.DockStyle.Fill;
            bnSaveImage.Location = new System.Drawing.Point(3, 112);
            bnSaveImage.Name = "bnSaveImage";
            bnSaveImage.Size = new System.Drawing.Size(269, 30);
            bnSaveImage.TabIndex = 6;
            bnSaveImage.Text = "另存当前图...";
            bnSaveImage.UseVisualStyleBackColor = true;
            bnSaveImage.Click += bnSaveImage_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(tlpCameraParam);
            groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox4.Location = new System.Drawing.Point(3, 421);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new System.Drawing.Size(281, 203);
            groupBox4.TabIndex = 21;
            groupBox4.TabStop = false;
            groupBox4.Text = "相机参数";
            // 
            // tlpCameraParam
            // 
            tlpCameraParam.ColumnCount = 2;
            tlpCameraParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            tlpCameraParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            tlpCameraParam.Controls.Add(label1, 0, 0);
            tlpCameraParam.Controls.Add(tbExposure, 1, 0);
            tlpCameraParam.Controls.Add(label2, 0, 1);
            tlpCameraParam.Controls.Add(tbGain, 1, 1);
            tlpCameraParam.Controls.Add(label3, 0, 2);
            tlpCameraParam.Controls.Add(tbFrameRate, 1, 2);
            tlpCameraParam.Controls.Add(label4, 0, 3);
            tlpCameraParam.Controls.Add(cbPixelFormat, 1, 3);
            tlpCameraParam.Controls.Add(bnGetParam, 0, 4);
            tlpCameraParam.Controls.Add(bnSetParam, 1, 4);
            tlpCameraParam.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpCameraParam.Location = new System.Drawing.Point(3, 27);
            tlpCameraParam.Name = "tlpCameraParam";
            tlpCameraParam.RowCount = 5;
            tlpCameraParam.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpCameraParam.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpCameraParam.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpCameraParam.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpCameraParam.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpCameraParam.Size = new System.Drawing.Size(275, 173);
            tlpCameraParam.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(3, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(82, 24);
            label1.TabIndex = 0;
            label1.Text = "曝光 (μs)";
            // 
            // tbExposure
            // 
            tbExposure.Dock = System.Windows.Forms.DockStyle.Fill;
            tbExposure.Location = new System.Drawing.Point(107, 3);
            tbExposure.Name = "tbExposure";
            tbExposure.Size = new System.Drawing.Size(165, 31);
            tbExposure.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(3, 37);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(86, 24);
            label2.TabIndex = 2;
            label2.Text = "增益 (dB)";
            // 
            // tbGain
            // 
            tbGain.Dock = System.Windows.Forms.DockStyle.Fill;
            tbGain.Location = new System.Drawing.Point(107, 40);
            tbGain.Name = "tbGain";
            tbGain.Size = new System.Drawing.Size(165, 31);
            tbGain.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(3, 74);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(89, 24);
            label3.TabIndex = 4;
            label3.Text = "帧率 (fps)";
            // 
            // tbFrameRate
            // 
            tbFrameRate.Dock = System.Windows.Forms.DockStyle.Fill;
            tbFrameRate.Location = new System.Drawing.Point(107, 77);
            tbFrameRate.Name = "tbFrameRate";
            tbFrameRate.Size = new System.Drawing.Size(165, 31);
            tbFrameRate.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(3, 111);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(82, 24);
            label4.TabIndex = 6;
            label4.Text = "像素格式";
            // 
            // cbPixelFormat
            // 
            cbPixelFormat.Dock = System.Windows.Forms.DockStyle.Fill;
            cbPixelFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbPixelFormat.FormattingEnabled = true;
            cbPixelFormat.Location = new System.Drawing.Point(107, 114);
            cbPixelFormat.Name = "cbPixelFormat";
            cbPixelFormat.Size = new System.Drawing.Size(165, 32);
            cbPixelFormat.TabIndex = 7;
            cbPixelFormat.SelectionChangeCommitted += cbPixelFormat_SelectionChangeCommitted;
            // 
            // bnGetParam
            // 
            bnGetParam.Dock = System.Windows.Forms.DockStyle.Fill;
            bnGetParam.Location = new System.Drawing.Point(3, 152);
            bnGetParam.Name = "bnGetParam";
            bnGetParam.Size = new System.Drawing.Size(98, 30);
            bnGetParam.TabIndex = 8;
            bnGetParam.Text = "获取参数";
            bnGetParam.UseVisualStyleBackColor = true;
            bnGetParam.Click += bnGetParam_Click;
            // 
            // bnSetParam
            // 
            bnSetParam.Dock = System.Windows.Forms.DockStyle.Fill;
            bnSetParam.Location = new System.Drawing.Point(107, 152);
            bnSetParam.Name = "bnSetParam";
            bnSetParam.Size = new System.Drawing.Size(165, 30);
            bnSetParam.TabIndex = 9;
            bnSetParam.Text = "设置参数";
            bnSetParam.UseVisualStyleBackColor = true;
            bnSetParam.Click += bnSetParam_Click;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(tlpHardTrigger);
            groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox5.Location = new System.Drawing.Point(3, 212);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new System.Drawing.Size(281, 203);
            groupBox5.TabIndex = 16;
            groupBox5.TabStop = false;
            groupBox5.Text = "硬触发参数";
            // 
            // tlpHardTrigger
            // 
            tlpHardTrigger.ColumnCount = 2;
            tlpHardTrigger.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            tlpHardTrigger.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            tlpHardTrigger.Controls.Add(labelLine, 0, 0);
            tlpHardTrigger.Controls.Add(cboTriggerLine, 1, 0);
            tlpHardTrigger.Controls.Add(labelEdge, 0, 1);
            tlpHardTrigger.Controls.Add(cboTriggerEdge, 1, 1);
            tlpHardTrigger.Controls.Add(labelDeb, 0, 2);
            tlpHardTrigger.Controls.Add(txtDebouncer, 1, 2);
            tlpHardTrigger.Controls.Add(labelDelay, 0, 3);
            tlpHardTrigger.Controls.Add(txtTriggerDelay, 1, 3);
            tlpHardTrigger.Controls.Add(chkTriggerCache, 0, 4);
            tlpHardTrigger.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpHardTrigger.Location = new System.Drawing.Point(3, 27);
            tlpHardTrigger.Name = "tlpHardTrigger";
            tlpHardTrigger.RowCount = 5;
            tlpHardTrigger.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpHardTrigger.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpHardTrigger.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpHardTrigger.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpHardTrigger.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpHardTrigger.Size = new System.Drawing.Size(275, 173);
            tlpHardTrigger.TabIndex = 0;
            // 
            // labelLine
            // 
            labelLine.AutoSize = true;
            labelLine.Location = new System.Drawing.Point(3, 0);
            labelLine.Name = "labelLine";
            labelLine.Size = new System.Drawing.Size(64, 24);
            labelLine.TabIndex = 0;
            labelLine.Text = "触发源";
            // 
            // cboTriggerLine
            // 
            cboTriggerLine.Dock = System.Windows.Forms.DockStyle.Fill;
            cboTriggerLine.FormattingEnabled = true;
            cboTriggerLine.Location = new System.Drawing.Point(107, 3);
            cboTriggerLine.Name = "cboTriggerLine";
            cboTriggerLine.Size = new System.Drawing.Size(165, 32);
            cboTriggerLine.TabIndex = 1;
            // 
            // labelEdge
            // 
            labelEdge.AutoSize = true;
            labelEdge.Location = new System.Drawing.Point(3, 38);
            labelEdge.Name = "labelEdge";
            labelEdge.Size = new System.Drawing.Size(82, 24);
            labelEdge.TabIndex = 2;
            labelEdge.Text = "触发边沿";
            // 
            // cboTriggerEdge
            // 
            cboTriggerEdge.Dock = System.Windows.Forms.DockStyle.Fill;
            cboTriggerEdge.FormattingEnabled = true;
            cboTriggerEdge.Location = new System.Drawing.Point(107, 41);
            cboTriggerEdge.Name = "cboTriggerEdge";
            cboTriggerEdge.Size = new System.Drawing.Size(165, 32);
            cboTriggerEdge.TabIndex = 3;
            // 
            // labelDeb
            // 
            labelDeb.AutoSize = true;
            labelDeb.Location = new System.Drawing.Point(3, 76);
            labelDeb.Name = "labelDeb";
            labelDeb.Size = new System.Drawing.Size(82, 24);
            labelDeb.TabIndex = 4;
            labelDeb.Text = "去抖 (μs)";
            // 
            // txtDebouncer
            // 
            txtDebouncer.Dock = System.Windows.Forms.DockStyle.Fill;
            txtDebouncer.Location = new System.Drawing.Point(107, 79);
            txtDebouncer.Name = "txtDebouncer";
            txtDebouncer.Size = new System.Drawing.Size(165, 31);
            txtDebouncer.TabIndex = 5;
            txtDebouncer.Text = "0";
            // 
            // labelDelay
            // 
            labelDelay.AutoSize = true;
            labelDelay.Location = new System.Drawing.Point(3, 113);
            labelDelay.Name = "labelDelay";
            labelDelay.Size = new System.Drawing.Size(82, 24);
            labelDelay.TabIndex = 6;
            labelDelay.Text = "延时 (μs)";
            // 
            // txtTriggerDelay
            // 
            txtTriggerDelay.Dock = System.Windows.Forms.DockStyle.Fill;
            txtTriggerDelay.Location = new System.Drawing.Point(107, 116);
            txtTriggerDelay.Name = "txtTriggerDelay";
            txtTriggerDelay.Size = new System.Drawing.Size(165, 31);
            txtTriggerDelay.TabIndex = 7;
            txtTriggerDelay.Text = "0";
            // 
            // chkTriggerCache
            // 
            chkTriggerCache.AutoSize = true;
            tlpHardTrigger.SetColumnSpan(chkTriggerCache, 2);
            chkTriggerCache.Location = new System.Drawing.Point(3, 153);
            chkTriggerCache.Name = "chkTriggerCache";
            chkTriggerCache.Size = new System.Drawing.Size(144, 28);
            chkTriggerCache.TabIndex = 8;
            chkTriggerCache.Text = "启用触发缓存";
            chkTriggerCache.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tlpTriggerMode);
            groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox2.Location = new System.Drawing.Point(3, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new System.Drawing.Size(281, 203);
            groupBox2.TabIndex = 20;
            groupBox2.TabStop = false;
            groupBox2.Text = "触发方式";
            // 
            // tlpTriggerMode
            // 
            tlpTriggerMode.ColumnCount = 2;
            tlpTriggerMode.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpTriggerMode.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpTriggerMode.Controls.Add(rbSoft, 0, 0);
            tlpTriggerMode.Controls.Add(rbHard, 0, 1);
            tlpTriggerMode.Controls.Add(rbContinuous, 0, 2);
            tlpTriggerMode.Controls.Add(bnStartGrab, 0, 3);
            tlpTriggerMode.Controls.Add(bnStopGrab, 1, 3);
            tlpTriggerMode.Controls.Add(bnTriggerExec, 0, 4);
            tlpTriggerMode.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpTriggerMode.Location = new System.Drawing.Point(3, 27);
            tlpTriggerMode.Name = "tlpTriggerMode";
            tlpTriggerMode.RowCount = 5;
            tlpTriggerMode.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpTriggerMode.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpTriggerMode.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpTriggerMode.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpTriggerMode.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tlpTriggerMode.Size = new System.Drawing.Size(275, 173);
            tlpTriggerMode.TabIndex = 0;
            // 
            // rbSoft
            // 
            rbSoft.AutoSize = true;
            rbSoft.Checked = true;
            tlpTriggerMode.SetColumnSpan(rbSoft, 2);
            rbSoft.Location = new System.Drawing.Point(3, 3);
            rbSoft.Name = "rbSoft";
            rbSoft.Size = new System.Drawing.Size(262, 28);
            rbSoft.TabIndex = 0;
            rbSoft.TabStop = true;
            rbSoft.Text = "0 - 软触发（上位机发命令）";
            rbSoft.UseVisualStyleBackColor = true;
            rbSoft.CheckedChanged += TriggerModeChanged;
            // 
            // rbHard
            // 
            rbHard.AutoSize = true;
            tlpTriggerMode.SetColumnSpan(rbHard, 2);
            rbHard.Location = new System.Drawing.Point(3, 37);
            rbHard.Name = "rbHard";
            rbHard.Size = new System.Drawing.Size(256, 28);
            rbHard.TabIndex = 1;
            rbHard.Text = "1 - 硬触发（外部 IO 信号）";
            rbHard.UseVisualStyleBackColor = true;
            rbHard.CheckedChanged += TriggerModeChanged;
            // 
            // rbContinuous
            // 
            rbContinuous.AutoSize = true;
            tlpTriggerMode.SetColumnSpan(rbContinuous, 2);
            rbContinuous.Location = new System.Drawing.Point(3, 71);
            rbContinuous.Name = "rbContinuous";
            rbContinuous.Size = new System.Drawing.Size(244, 28);
            rbContinuous.TabIndex = 2;
            rbContinuous.Text = "2 - 连续采集（实时预览）";
            rbContinuous.UseVisualStyleBackColor = true;
            rbContinuous.CheckedChanged += TriggerModeChanged;
            // 
            // bnStartGrab
            // 
            bnStartGrab.Dock = System.Windows.Forms.DockStyle.Fill;
            bnStartGrab.Location = new System.Drawing.Point(3, 105);
            bnStartGrab.Name = "bnStartGrab";
            bnStartGrab.Size = new System.Drawing.Size(131, 30);
            bnStartGrab.TabIndex = 3;
            bnStartGrab.Text = "开始";
            bnStartGrab.UseVisualStyleBackColor = true;
            bnStartGrab.Click += bnStartGrab_Click;
            // 
            // bnStopGrab
            // 
            bnStopGrab.Dock = System.Windows.Forms.DockStyle.Fill;
            bnStopGrab.Location = new System.Drawing.Point(140, 105);
            bnStopGrab.Name = "bnStopGrab";
            bnStopGrab.Size = new System.Drawing.Size(132, 30);
            bnStopGrab.TabIndex = 4;
            bnStopGrab.Text = "停止";
            bnStopGrab.UseVisualStyleBackColor = true;
            bnStopGrab.Click += bnStopGrab_Click;
            // 
            // bnTriggerExec
            // 
            tlpTriggerMode.SetColumnSpan(bnTriggerExec, 2);
            bnTriggerExec.Dock = System.Windows.Forms.DockStyle.Fill;
            bnTriggerExec.Location = new System.Drawing.Point(3, 141);
            bnTriggerExec.Name = "bnTriggerExec";
            bnTriggerExec.Size = new System.Drawing.Size(269, 30);
            bnTriggerExec.TabIndex = 5;
            bnTriggerExec.Text = "软触发一次拍照";
            bnTriggerExec.UseVisualStyleBackColor = true;
            bnTriggerExec.Click += bnTriggerExec_Click;
            // 
            // CameraSettingForm
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            ClientSize = new System.Drawing.Size(1260, 923);
            Controls.Add(splitContainer1);
            Font = new System.Drawing.Font("微软雅黑", 9F);
            Name = "CameraSettingForm";
            ShowIcon = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "海康工业相机 - 相机设置";
            FormClosing += CameraSettingForm_FormClosing;
            Load += CameraSettingForm_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            groupBox7.ResumeLayout(false);
            tlpStatus.ResumeLayout(false);
            tlpStatus.PerformLayout();
            groupBoxSave.ResumeLayout(false);
            tlpSave.ResumeLayout(false);
            tlpSave.PerformLayout();
            tlpSaveDir.ResumeLayout(false);
            tlpSaveDir.PerformLayout();
            groupBox4.ResumeLayout(false);
            tlpCameraParam.ResumeLayout(false);
            tlpCameraParam.PerformLayout();
            groupBox5.ResumeLayout(false);
            tlpHardTrigger.ResumeLayout(false);
            tlpHardTrigger.PerformLayout();
            groupBox2.ResumeLayout(false);
            tlpTriggerMode.ResumeLayout(false);
            tlpTriggerMode.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbSoft;
        private System.Windows.Forms.RadioButton rbHard;
        private System.Windows.Forms.RadioButton rbContinuous;
        private System.Windows.Forms.Button bnStartGrab;
        private System.Windows.Forms.Button bnStopGrab;
        private System.Windows.Forms.Button bnTriggerExec;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label labelLine;
        private System.Windows.Forms.ComboBox cboTriggerLine;
        private System.Windows.Forms.Label labelEdge;
        private System.Windows.Forms.ComboBox cboTriggerEdge;
        private System.Windows.Forms.Label labelDeb;
        private System.Windows.Forms.TextBox txtDebouncer;
        private System.Windows.Forms.Label labelDelay;
        private System.Windows.Forms.TextBox txtTriggerDelay;
        private System.Windows.Forms.CheckBox chkTriggerCache;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tlpStatus;
        private System.Windows.Forms.TableLayoutPanel tlpSave;
        private System.Windows.Forms.TableLayoutPanel tlpSaveDir;
        private System.Windows.Forms.TableLayoutPanel tlpCameraParam;
        private System.Windows.Forms.TableLayoutPanel tlpHardTrigger;
        private System.Windows.Forms.TableLayoutPanel tlpTriggerMode;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.Label lblCameraInfo;
        private System.Windows.Forms.Label lblFrameInfo;
        private System.Windows.Forms.Label lblFps;
        private System.Windows.Forms.GroupBox groupBoxSave;
        private System.Windows.Forms.CheckBox chkAutoSave;
        private System.Windows.Forms.Label labelDir;
        private System.Windows.Forms.TextBox txtSaveDir;
        private System.Windows.Forms.Button bnBrowseSaveDir;
        private System.Windows.Forms.Label labelFmt;
        private System.Windows.Forms.ComboBox cboImageFormat;
        private System.Windows.Forms.Button bnSaveImage;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbExposure;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbGain;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbFrameRate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbPixelFormat;
        private System.Windows.Forms.Button bnGetParam;
        private System.Windows.Forms.Button bnSetParam;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button bnClose;
        private System.Windows.Forms.Button bnOpen;
        private System.Windows.Forms.ComboBox cbDeviceList;
        private System.Windows.Forms.Button bnEnum;
    }
}
