using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using MvCameraControl;

namespace Vision_Discovery.Camera
{
    /// <summary>
    /// 相机设置窗口：界面与 "海康工业相机 - 软触发 / 硬触发拍照程序" 的主窗口一致。
    /// <para>
    /// 与参考工程的区别：这里不自己 new 相机，而是操作 <see cref="HikCameraService"/> 里那台全局相机。
    /// 所以<b>关掉这个窗口不会关闭相机</b>——窗口只是隐藏，相机保持连接、保持已选的触发方式继续工作，
    /// 下次点"设置"再打开还是原来的状态。确实要断开相机，请点窗口里的"关闭设备"。
    /// </para>
    /// </summary>
    public sealed partial class CameraSettingForm : Form
    {
        private readonly CameraController _camera;

        private List<CameraDevice> _devices = new List<CameraDevice>();
        private bool _closing;
        private bool _reallyClosing;
        private bool _syncingUi;          // 正在按相机实际状态回填界面，抑制触发方式联动事件
        private volatile bool _uiActive;  // 窗口可见且未最小化：只有这时才需要转位图 / 刷界面

        private string _saveDir;
        private bool _autoSave;
        private ImageFormatType _autoSaveFormat = ImageFormatType.Bmp;

        private long _frameCount;
        private DateTime _fpsWindowStart = DateTime.Now;
        private DateTime _lastUiUpdate = DateTime.MinValue;
        private long _shotIndex;

        private readonly object _previewLock = new object();
        private Bitmap _pendingBitmap;
        private bool _previewPosted;
        private DateTime _lastPreviewPaint = DateTime.MinValue;

        #region 构造

        /// <summary>无参构造：Visual Studio 窗体设计器需要它才能打开（不要删）。</summary>
        public CameraSettingForm()
        {
            InitializeComponent();
        }

        public CameraSettingForm(CameraController camera)
            : this()
        {
            if (camera == null) throw new ArgumentNullException("camera");
            _camera = camera;

            _saveDir = Path.Combine(Application.StartupPath, "output");
            txtSaveDir.Text = _saveDir;

            FillComboBoxes();

            _camera.FrameArrived += OnFrameArrived;
            _camera.Log += (s, msg) => Post(() => AppendLog(msg));
            _camera.Error += (s, ex) => Post(() => AppendLog("错误：" + ex.Message));

            cboTriggerLine.SelectedIndexChanged += (s, e) => ApplyHardTriggerParamsIfActive();
            cboTriggerEdge.SelectedIndexChanged += (s, e) => ApplyHardTriggerParamsIfActive();
            chkTriggerCache.CheckedChanged += (s, e) => ApplyHardTriggerParamsIfActive();
            txtDebouncer.Leave += (s, e) => ApplyHardTriggerParamsIfActive();
            txtTriggerDelay.Leave += (s, e) => ApplyHardTriggerParamsIfActive();

            cboImageFormat.SelectedIndexChanged += (s, e) => UpdateAutoSaveFormat();
            UpdateAutoSaveFormat();

            txtSaveDir.Leave += txtSaveDir_Leave;

            // 高速刷新图像时开双缓冲，避免画面闪烁
            try
            {
                typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                               .SetValue(pictureBox1, true);
            }
            catch { }

            UpdateUiState();
        }

        #endregion

        #region 下拉框初始化

        private void FillComboBoxes()
        {
            for (int i = 0; i < 4; i++) cboTriggerLine.Items.Add("Line" + i);
            cboTriggerLine.SelectedIndex = 0;

            cboTriggerEdge.Items.Add("上升沿");
            cboTriggerEdge.Items.Add("下降沿");
            cboTriggerEdge.SelectedIndex = 0;

            cboImageFormat.Items.Add("BMP");
            cboImageFormat.Items.Add("JPG");
            cboImageFormat.Items.Add("PNG");
            cboImageFormat.Items.Add("TIFF");
            cboImageFormat.SelectedIndex = 0;
        }

        #endregion

        #region 生命周期

        private void CameraSettingForm_Load(object sender, EventArgs e)
        {
            if (_camera == null) return;

            AppendLog("海康 MVS SDK 版本：" + CameraController.GetSdkVersion());

            UpdateUiActive();

            if (_devices.Count == 0 && !_camera.IsOpen) RefreshDeviceList();
            SyncFromCamera();
        }

        /// <summary>每次窗口重新显示时，按相机实际状态回填界面（相机可能在上次关闭后仍在跑）。</summary>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            UpdateUiActive();
            SyncFromCamera();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            UpdateUiActive();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateUiActive();
        }

        /// <summary>
        /// 按"这个窗口现在能不能被看见"开关预览通道。
        /// <para>
        /// 关掉（隐藏）或最小化时：丢掉排队中的位图，后续帧连"转成位图"这一步都不做。
        /// 相机本身照常连接、照常按原触发方式工作，只是不再往一个看不见的窗口上白送图片。
        /// </para>
        /// </summary>
        private void UpdateUiActive()
        {
            if (_camera == null) return;   // 构造过程中 ClientSize 赋值会触发 Resize，此时相机还没传进来

            bool active = Visible && WindowState != FormWindowState.Minimized;
            _uiActive = active;

            if (!active) DiscardPendingPreview();
        }

        /// <summary>丢掉还没贴上去的那一帧（避免它被转成位图却没人用）。</summary>
        private void DiscardPendingPreview()
        {
            Bitmap stale;
            lock (_previewLock)
            {
                stale = _pendingBitmap;
                _pendingBitmap = null;
                _previewPosted = false;
            }
            if (stale != null) stale.Dispose();
        }

        private void CameraSettingForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_reallyClosing)
            {
                // 关窗口只隐藏：相机继续连接、继续按原触发方式工作
                e.Cancel = true;
                _uiActive = false;
                DiscardPendingPreview();
                Hide();
                HikCameraService.SafeLog("相机设置窗口已关闭（相机保持连接，如需断开请点窗口里的“关闭设备”）");
                return;
            }

            _closing = true;

            lock (_previewLock)
            {
                if (_pendingBitmap != null) { _pendingBitmap.Dispose(); _pendingBitmap = null; }
            }

            Image shown = pictureBox1.Image;
            pictureBox1.Image = null;
            if (shown != null) shown.Dispose();
        }

        /// <summary>程序真正退出时调用，允许窗口真正关闭。</summary>
        public void PrepareForShutdown()
        {
            _reallyClosing = true;
            try { Close(); } catch { }
        }

        #endregion

        #region 界面状态同步

        /// <summary>按相机实际状态回填界面（打开设备 / 触发方式 / 取流状态）。</summary>
        private void SyncFromCamera()
        {
            _syncingUi = true;
            try
            {
                if (_camera.IsOpen)
                {
                    lblCameraInfo.Text = "相机：" + HikCameraService.DeviceName;

                    switch (_camera.Mode)
                    {
                        case TriggerMode.SoftTrigger: rbSoft.Checked = true; break;
                        case TriggerMode.HardTrigger: rbHard.Checked = true; break;
                        default: rbContinuous.Checked = true; break;
                    }
                }
                else
                {
                    lblCameraInfo.Text = "相机：未打开";
                }
            }
            finally
            {
                _syncingUi = false;
            }

            if (_camera.IsOpen) ReadParameters();
            UpdateUiState();
        }

        private void UpdateUiState()
        {
            bool open = _camera.IsOpen;
            bool grabbing = _camera.IsGrabbing;

            bnOpen.Enabled = !open;
            bnClose.Enabled = open;

            rbSoft.Enabled = open;
            rbHard.Enabled = open;
            rbContinuous.Enabled = open;

            bnStartGrab.Enabled = open && !grabbing;
            bnStopGrab.Enabled = open && grabbing;

            bnTriggerExec.Enabled = open && grabbing && CurrentMode() == TriggerMode.SoftTrigger;

            tbExposure.Enabled = open;
            tbGain.Enabled = open;
            tbFrameRate.Enabled = open;
            cbPixelFormat.Enabled = open && !grabbing;
            bnGetParam.Enabled = open;
            bnSetParam.Enabled = open;

            bnSaveImage.Enabled = open;
        }

        #endregion

        #region 设备开关

        private void RefreshDeviceList()
        {
            cbDeviceList.Items.Clear();
            _devices.Clear();

            try
            {
                _devices = CameraController.Enumerate();
            }
            catch (Exception ex)
            {
                AppendLog("枚举设备失败：" + ex.Message);
                return;
            }

            foreach (CameraDevice d in _devices) cbDeviceList.Items.Add(d.ToString());
            if (_devices.Count > 0)
            {
                cbDeviceList.SelectedIndex = 0;
                AppendLog(string.Format("找到 {0} 台相机", _devices.Count));
            }
            else
            {
                AppendLog("没有找到相机，请检查电源 / 网线 / USB 连接后点“查找设备”");
            }
        }

        private void bnEnum_Click(object sender, EventArgs e)
        {
            if (_camera.IsOpen)
            {
                MessageBox.Show("请先点“关闭设备”，再重新查找设备", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            RefreshDeviceList();
        }

        private void cbDeviceList_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblCameraInfo.Text = "相机：未打开";
        }

        private void bnOpen_Click(object sender, EventArgs e)
        {
            if (cbDeviceList.SelectedIndex < 0 || cbDeviceList.SelectedIndex >= _devices.Count)
            {
                MessageBox.Show("请先选择一台相机", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TriggerMode mode = CurrentMode();
            try
            {
                _camera.Open(_devices[cbDeviceList.SelectedIndex], mode);
                if (mode == TriggerMode.HardTrigger) ApplyHardTriggerParams();

                lblCameraInfo.Text = "相机：" + _camera.CurrentDevice.Model;
                ReadParameters();
            }
            catch (Exception ex)
            {
                AppendLog("打开设备失败：" + ex.Message);
                MessageBox.Show(ex.Message, "打开设备失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateUiState();
        }

        private void bnClose_Click(object sender, EventArgs e)
        {
            try
            {
                _camera.Close();
            }
            catch (Exception ex)
            {
                AppendLog("关闭设备出错：" + ex.Message);
            }

            ClearPreview();
            lblCameraInfo.Text = "相机：未打开";
            lblFrameInfo.Text = "最新图像：-";
            lblFps.Text = "帧率：-";
            UpdateUiState();
        }

        #endregion

        #region 触发方式

        private TriggerMode CurrentMode()
        {
            if (rbHard.Checked) return TriggerMode.HardTrigger;
            if (rbContinuous.Checked) return TriggerMode.Continuous;
            return TriggerMode.SoftTrigger;
        }

        private void TriggerModeChanged(object sender, EventArgs e)
        {
            UpdateUiState();
            if (_syncingUi) return;
            if (!_camera.IsOpen) return;

            if (_camera.IsGrabbing)
            {
                try { _camera.Stop(); } catch (Exception ex) { AppendLog("停止取流出错：" + ex.Message); }
                AppendLog("已停止取流，请重新点击“开始”");
            }

            try
            {
                TriggerMode mode = CurrentMode();
                _camera.ApplyTriggerMode(mode);
                if (mode == TriggerMode.HardTrigger) ApplyHardTriggerParams();
            }
            catch (Exception ex)
            {
                AppendLog("切换触发方式失败：" + ex.Message);
            }

            UpdateUiState();
        }

        private void ApplyHardTriggerParamsIfActive()
        {
            if (!_camera.IsOpen) return;
            if (CurrentMode() != TriggerMode.HardTrigger) return;
            ApplyHardTriggerParams();
        }

        private void ApplyHardTriggerParams()
        {
            if (!_camera.IsOpen) return;

            int line = Math.Max(0, cboTriggerLine.SelectedIndex);
            TriggerEdge edge = cboTriggerEdge.SelectedIndex == 1 ? TriggerEdge.FallingEdge : TriggerEdge.RisingEdge;
            double debouncer = ParseDouble(txtDebouncer.Text, 0);
            double delay = ParseDouble(txtTriggerDelay.Text, 0);

            try
            {
                _camera.SetHardTrigger(line, edge, debouncer, delay, chkTriggerCache.Checked);
            }
            catch (Exception ex)
            {
                AppendLog("设置硬触发参数失败：" + ex.Message);
            }
        }

        #endregion

        #region 开始 / 停止 / 软触发

        private void bnStartGrab_Click(object sender, EventArgs e)
        {
            if (!_camera.IsOpen)
            {
                MessageBox.Show("请先打开设备", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _frameCount = 0;
                _shotIndex = 0;
                _fpsWindowStart = DateTime.Now;

                if (CurrentMode() == TriggerMode.HardTrigger) ApplyHardTriggerParams();

                _camera.Start();
            }
            catch (Exception ex)
            {
                AppendLog("开始取流失败：" + ex.Message);
                MessageBox.Show(ex.Message, "开始失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateUiState();
        }

        private void bnStopGrab_Click(object sender, EventArgs e)
        {
            try
            {
                _camera.Stop();
            }
            catch (Exception ex)
            {
                AppendLog("停止取流出错：" + ex.Message);
            }
            UpdateUiState();
        }

        private void bnTriggerExec_Click(object sender, EventArgs e)
        {
            try
            {
                _camera.SendSoftwareTrigger();
                AppendLog("已发送软触发命令（TriggerSoftware）");
            }
            catch (Exception ex)
            {
                AppendLog("软触发失败：" + ex.Message);
                MessageBox.Show(ex.Message, "软触发失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 收到图像

        private void OnFrameArrived(object sender, CameraFrame frame)
        {
            if (_closing || frame == null) return;

            if (_autoSave && _camera.Mode != TriggerMode.Continuous)
            {
                try
                {
                    string prefix = _camera.Mode == TriggerMode.HardTrigger ? "hard" : "soft";
                    string file = NextShotPath(prefix);
                    _camera.SaveLastImage(file, _autoSaveFormat);
                    Post(() => AppendLog("已自动存盘：" + Path.GetFileName(file)));
                }
                catch (Exception ex)
                {
                    Post(() => AppendLog("自动存盘失败：" + ex.Message));
                }
            }

            // 窗口关掉 / 最小化之后到此为止：不转位图、不刷界面、不往看不见的窗口上贴图。
            // （上面的自动存盘属于"拍一张存一张"的功能，只要勾了就照旧生效。）
            if (!_uiActive) return;

            PostPreview(frame);

            DateTime now = DateTime.Now;
            if ((now - _lastUiUpdate).TotalMilliseconds < 150) return;
            _lastUiUpdate = now;

            uint w = frame.Width, h = frame.Height;
            uint num = frame.FrameNum;
            long count = _camera.FrameCount;
            double seconds = (now - _fpsWindowStart).TotalSeconds;

            string fpsText;
            if (seconds >= 1.0)
            {
                fpsText = string.Format("帧率：{0:F1} fps   累计 {1} 帧", (count - _frameCount) / seconds, count);
                _frameCount = count;
                _fpsWindowStart = now;
            }
            else
            {
                fpsText = string.Format("帧率：计算中…   累计 {0} 帧", count);
            }

            Post(() =>
            {
                lblFrameInfo.Text = string.Format("最新图像：{0} x {1}\r\n帧号 {2}   {3:HH:mm:ss.fff}", w, h, num, now);
                lblFps.Text = fpsText;
            });
        }

        private void PostPreview(CameraFrame frame)
        {
            if (_closing || !_uiActive) return;

            DateTime now = DateTime.Now;
            if ((now - _lastPreviewPaint).TotalMilliseconds < 33) return;
            _lastPreviewPaint = now;

            Bitmap bitmap;
            try { bitmap = frame.ToBitmap(); }
            catch { return; }

            Bitmap stale;
            lock (_previewLock)
            {
                stale = _pendingBitmap;
                _pendingBitmap = bitmap;

                if (_previewPosted)
                {
                    if (stale != null) stale.Dispose();
                    return;
                }
                _previewPosted = true;
            }

            if (stale != null) stale.Dispose();
            Post(DrainPreview);
        }

        private void DrainPreview()
        {
            Bitmap bitmap;
            lock (_previewLock)
            {
                bitmap = _pendingBitmap;
                _pendingBitmap = null;
                _previewPosted = false;
            }

            if (bitmap == null) return;

            // 窗口在这期间被关掉 / 最小化：这一帧直接扔掉，也要释放掉
            if (_closing || !_uiActive || pictureBox1.IsDisposed)
            {
                bitmap.Dispose();
                return;
            }

            Image old = pictureBox1.Image;
            pictureBox1.Image = bitmap;
            if (old != null) old.Dispose();
        }

        private void ClearPreview()
        {
            Image old = pictureBox1.Image;
            pictureBox1.Image = null;
            if (old != null) old.Dispose();
        }

        #endregion

        #region 保存图片

        private void bnSaveImage_Click(object sender, EventArgs e)
        {
            if (!_camera.IsOpen)
            {
                MessageBox.Show("请先打开设备", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_camera.HasImage)
            {
                MessageBox.Show("当前还没有拍到图像。\r\n\r\n请先点“开始”取流，再拍照：\r\n" +
                                "· 软触发：点“软触发一次拍照”按钮\r\n" +
                                "· 硬触发：给相机 IO 口一个信号",
                                "还没有图像", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "另存当前图（最新拍到的一帧）";
                dialog.Filter = "BMP 图片 (*.bmp)|*.bmp|JPG 图片 (*.jpg)|*.jpg|PNG 图片 (*.png)|*.png|TIFF 图片 (*.tif)|*.tif";
                dialog.FilterIndex = ToFilterIndex(_autoSaveFormat);
                dialog.DefaultExt = ToExtension(_autoSaveFormat);
                dialog.AddExtension = true;
                dialog.RestoreDirectory = true;
                dialog.OverwritePrompt = true;
                dialog.InitialDirectory = SafeDir(_saveDir);
                dialog.FileName = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + "." + ToExtension(_autoSaveFormat);

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                ImageFormatType format = FromPath(dialog.FileName, dialog.FilterIndex);
                string path = NormalizeExtension(dialog.FileName, format);

                try
                {
                    _camera.SaveLastImage(path, format);
                    AppendLog(string.Format("已另存：{0}（{1}）", path, format));
                }
                catch (Exception ex)
                {
                    AppendLog("另存失败：" + ex.Message);
                    MessageBox.Show(ex.Message, "另存失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string NormalizeExtension(string path, ImageFormatType format)
        {
            switch (Path.GetExtension(path).ToLowerInvariant())
            {
                case ".bmp":
                case ".jpg":
                case ".jpeg":
                case ".png":
                case ".tif":
                case ".tiff":
                    return path;
            }

            string name = Path.GetFileNameWithoutExtension(path);
            if (string.IsNullOrEmpty(name)) return path;

            string dir = Path.GetDirectoryName(path);
            string file = name + "." + ToExtension(format);
            return string.IsNullOrEmpty(dir) ? file : Path.Combine(dir, file);
        }

        private static string ToExtension(ImageFormatType format)
        {
            if (format == ImageFormatType.Jpeg) return "jpg";
            if (format == ImageFormatType.Png) return "png";
            if (format == ImageFormatType.Tiff) return "tif";
            return "bmp";
        }

        private static int ToFilterIndex(ImageFormatType format)
        {
            if (format == ImageFormatType.Jpeg) return 2;
            if (format == ImageFormatType.Png) return 3;
            if (format == ImageFormatType.Tiff) return 4;
            return 1;
        }

        private static ImageFormatType FromPath(string path, int filterIndex)
        {
            switch (Path.GetExtension(path).ToLowerInvariant())
            {
                case ".jpg":
                case ".jpeg": return ImageFormatType.Jpeg;
                case ".png": return ImageFormatType.Png;
                case ".tif":
                case ".tiff": return ImageFormatType.Tiff;
                case ".bmp": return ImageFormatType.Bmp;
            }

            switch (filterIndex)
            {
                case 2: return ImageFormatType.Jpeg;
                case 3: return ImageFormatType.Png;
                case 4: return ImageFormatType.Tiff;
                default: return ImageFormatType.Bmp;
            }
        }

        private void bnBrowseSaveDir_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择自动存盘目录";
                dialog.SelectedPath = SafeDir(_saveDir);
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _saveDir = dialog.SelectedPath;
                    txtSaveDir.Text = _saveDir;
                }
            }
        }

        private void chkAutoSave_CheckedChanged(object sender, EventArgs e)
        {
            _autoSave = chkAutoSave.Checked;
            UpdateAutoSaveFormat();

            if (!_autoSave)
            {
                AppendLog("已关闭自动存盘");
                return;
            }

            if (CurrentMode() == TriggerMode.Continuous)
            {
                AppendLog("已开启自动存盘，但当前是“连续采集”模式：每秒几十张不落盘，切到软 / 硬触发后才会真正存图");
                MessageBox.Show("连续采集模式下不会自动存盘（帧率太高会刷满硬盘）。\r\n" +
                                "需要自动存盘请把触发方式改成“0 软触发”或“1 硬触发”。",
                                "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            AppendLog(string.Format("已开启自动存盘：{0} 模式下每拍一张自动存成 {1}，目录 {2}",
                                    _camera.Mode == TriggerMode.HardTrigger ? "硬触发" : "软触发",
                                    cboImageFormat.Text, _saveDir));
        }

        private void txtSaveDir_Leave(object sender, EventArgs e)
        {
            string text = txtSaveDir.Text.Trim();
            if (text.Length == 0 || string.Equals(text, _saveDir, StringComparison.OrdinalIgnoreCase)) return;

            try
            {
                Directory.CreateDirectory(text);
                _saveDir = text;
                AppendLog("存图目录已改为：" + _saveDir);
            }
            catch (Exception ex)
            {
                AppendLog("存图目录无效，已还原：" + ex.Message);
                txtSaveDir.Text = _saveDir;
            }
        }

        private void UpdateAutoSaveFormat()
        {
            switch (cboImageFormat.SelectedIndex)
            {
                case 1: _autoSaveFormat = ImageFormatType.Jpeg; break;
                case 2: _autoSaveFormat = ImageFormatType.Png; break;
                case 3: _autoSaveFormat = ImageFormatType.Tiff; break;
                default: _autoSaveFormat = ImageFormatType.Bmp; break;
            }
        }

        private string NextShotPath(string prefix)
        {
            string dir = SafeDir(_saveDir);
            Directory.CreateDirectory(dir);
            _shotIndex++;
            return Path.Combine(dir, string.Format("{0}_{1:yyyyMMdd_HHmmss_fff}_{2:0000}.{3}",
                                                   prefix, DateTime.Now, _shotIndex, ToExtension(_autoSaveFormat)));
        }

        private static string SafeDir(string dir)
        {
            try
            {
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                return dir;
            }
            catch
            {
                return Application.StartupPath;
            }
        }

        #endregion

        #region 相机参数

        private void bnGetParam_Click(object sender, EventArgs e)
        {
            ReadParameters();
        }

        private void ReadParameters()
        {
            if (!_camera.IsOpen) return;

            try
            {
                double v;
                if (_camera.TryGetFloat("ExposureTime", out v)) tbExposure.Text = v.ToString("F1");
                if (_camera.TryGetFloat("Gain", out v)) tbGain.Text = v.ToString("F1");
                if (_camera.TryGetFloat("ResultingFrameRate", out v)) tbFrameRate.Text = v.ToString("F1");

                cbPixelFormat.Items.Clear();
                List<string> formats = _camera.GetSupportedPixelFormats();
                string current = _camera.PixelFormat;
                foreach (string f in formats) cbPixelFormat.Items.Add(f);
                int index = cbPixelFormat.Items.IndexOf(current);
                if (index >= 0) cbPixelFormat.SelectedIndex = index;
            }
            catch (Exception ex)
            {
                AppendLog("读取参数失败：" + ex.Message);
            }
        }

        private void bnSetParam_Click(object sender, EventArgs e)
        {
            double exposure, gain, fps;
            if (!double.TryParse(tbExposure.Text, out exposure) ||
                !double.TryParse(tbGain.Text, out gain) ||
                !double.TryParse(tbFrameRate.Text, out fps))
            {
                MessageBox.Show("曝光 / 增益 / 帧率必须是数字", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_camera.IsOpen) return;

            _camera.ExposureTime = exposure;
            _camera.Gain = gain;
            _camera.SetAcquisitionFrameRate(fps);
            AppendLog(string.Format("参数已下发：曝光 {0}us，增益 {1}dB，帧率 {2}fps", exposure, gain, fps));

            ReadParameters();
        }

        private void cbPixelFormat_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (!_camera.IsOpen || cbPixelFormat.SelectedItem == null) return;
            _camera.PixelFormat = cbPixelFormat.SelectedItem.ToString();
            AppendLog("像素格式已切换为 " + cbPixelFormat.SelectedItem);
        }

        #endregion

        #region 工具

        private void AppendLog(string message)
        {
            string line = DateTime.Now.ToString("HH:mm:ss.fff") + "  " + message;

            try
            {
                File.AppendAllText(Path.Combine(Application.StartupPath, "run.log"), line + Environment.NewLine, Encoding.UTF8);
            }
            catch { }

            HikCameraService.SafeLog("[相机] " + message);
        }

        private void Post(Action action)
        {
            if (_closing || IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke(action); }
            catch { }
        }

        private static double ParseDouble(string text, double fallback)
        {
            double v;
            return double.TryParse(text, out v) ? v : fallback;
        }

        #endregion
    }
}
