using MvCameraControl;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;

namespace Vision_Discovery.Camera
{
    /// <summary>
    /// 采集 / 触发方式。数值 0 / 1 就是初始化时传的模式号。
    /// </summary>
    public enum TriggerMode
    {
        /// <summary>0 = 软触发：由上位机（按钮 / PLC 通讯 / 视觉软件）发命令拍一张。</summary>
        SoftTrigger = 0,

        /// <summary>1 = 硬触发：由相机 IO 口上的外部电信号拍一张。</summary>
        HardTrigger = 1,

        /// <summary>2 = 连续采集：不做触发，用于实时预览。</summary>
        Continuous = 2,
    }

    /// <summary>硬触发边沿。</summary>
    public enum TriggerEdge
    {
        /// <summary>上升沿</summary>
        RisingEdge = 0,
        /// <summary>下降沿</summary>
        FallingEdge = 1,
    }

    /// <summary>
    /// 相机操作类（海康 MVS SDK 封装）。
    /// <para>
    /// 用法（0 = 软触发，1 = 硬触发）：
    /// <code>
    /// var cam = new CameraController();
    /// cam.Log          += (s, msg) =&gt; Console.WriteLine(msg);
    /// cam.FrameArrived += (s, f)   =&gt; { /* 每拍到一张就进来 */ };
    /// cam.Init(0, 0);              // ★ 0 = 软触发，打开第 0 台相机
    /// cam.Start();                 // 开始
    /// cam.SendSoftwareTrigger();   // 软触发一次 → 立刻拍一张
    /// ...
    /// cam.Stop();
    /// cam.Close();
    /// </code>
    /// 硬触发只要把第一个参数换成 1：<c>cam.Init(1, 0);</c>
    /// </para>
    /// </summary>
    public sealed class CameraController : IDisposable
    {
        /// <summary>默认枚举的传输层类型（网口 / USB / GenTL 采集卡）。</summary>
        public const DeviceTLayerType DefaultLayerType =
            DeviceTLayerType.MvGigEDevice | DeviceTLayerType.MvUsbDevice |
            DeviceTLayerType.MvGenTLGigEDevice | DeviceTLayerType.MvGenTLCXPDevice |
            DeviceTLayerType.MvGenTLCameraLinkDevice | DeviceTLayerType.MvGenTLXoFDevice;

        private static readonly object SdkLock = new object();
        private static int _sdkRefCount;

        private readonly object _sync = new object();
        private IDevice _device;
        private Thread _receiveThread;
        private volatile bool _grabbing;
        private IFrameOut _lastFrame;          // 最新一帧（独立副本，自己持有）
        private bool _disposed;

        #region 事件

        /// <summary>每收到一帧触发（回调）。参数中的帧由本类管理，请勿释放。</summary>
        public event EventHandler<CameraFrame> FrameArrived;

        /// <summary>运行日志（打开设备、模式切换、参数写入结果等）。</summary>
        public event EventHandler<string> Log;

        /// <summary>异常（取流失败、掉线等）。</summary>
        public event EventHandler<Exception> Error;

        #endregion

        #region 属性

        /// <summary>是否已打开设备。</summary>
        public bool IsOpen { get { return _device != null && _device.IsConnected; } }

        /// <summary>是否正在取流。</summary>
        public bool IsGrabbing { get { return _grabbing; } }

        /// <summary>当前触发 / 采集方式。</summary>
        public TriggerMode Mode { get; private set; }

        /// <summary>已收到的帧数。</summary>
        public long FrameCount { get; private set; }

        /// <summary>当前相机信息（未打开时为 null）。</summary>
        public CameraDevice CurrentDevice { get; private set; }

        /// <summary>SDK 版本号。</summary>
        public static string GetSdkVersion()
        {
            try { return SDKSystem.GetSDKVersion(); }
            catch { return "未知"; }
        }

        #endregion

        #region SDK 生命周期（引用计数，多实例安全）

        private static void SdkRetain()
        {
            lock (SdkLock)
            {
                if (_sdkRefCount == 0) SDKSystem.Initialize();
                _sdkRefCount++;
            }
        }

        private static void SdkRelease()
        {
            lock (SdkLock)
            {
                if (_sdkRefCount == 0) return;
                _sdkRefCount--;
                if (_sdkRefCount == 0) SDKSystem.Finalize();
            }
        }

        #endregion

        #region 设备枚举 / 打开

        /// <summary>枚举相机（GigE / USB / 采集卡）。</summary>
        public static List<CameraDevice> Enumerate(DeviceTLayerType layerType = DefaultLayerType)
        {
            SdkRetain();
            try
            {
                List<IDeviceInfo> raw;
                int ret = DeviceEnumerator.EnumDevices(layerType, out raw);
                if (ret != MvError.MV_OK)
                    throw new HikCameraException("DeviceEnumerator.EnumDevices", ret);

                var list = new List<CameraDevice>();
                if (raw != null)
                    for (int i = 0; i < raw.Count; i++)
                        list.Add(new CameraDevice(raw[i], i));
                return list;
            }
            finally { SdkRelease(); }
        }

        /// <summary>
        /// 初始化：枚举 → 打开第 <paramref name="deviceIndex"/> 台 → 设置触发方式。
        /// </summary>
        /// <param name="triggerMode">0 = 软触发；1 = 硬触发；2 = 连续采集（预览）。</param>
        /// <param name="deviceIndex">设备序号（<see cref="Enumerate"/> 返回列表的下标）。</param>
        public void Init(int triggerMode, int deviceIndex = 0)
        {
            Init((TriggerMode)triggerMode, deviceIndex);
        }

        /// <summary>初始化（枚举 → 打开 → 设置触发方式）。</summary>
        public void Init(TriggerMode mode, int deviceIndex = 0)
        {
            List<CameraDevice> devices = Enumerate();
            if (devices.Count == 0) throw new HikCameraException("没有找到相机，请检查电源 / 网线 / USB 连接");
            if (deviceIndex < 0 || deviceIndex >= devices.Count)
                throw new HikCameraException(string.Format("设备序号 {0} 超出范围（共 {1} 台）", deviceIndex, devices.Count));

            Open(devices[deviceIndex], mode);
        }

        /// <summary>打开指定的相机并设置触发方式。</summary>
        public void Open(CameraDevice device, TriggerMode mode = TriggerMode.Continuous)
        {
            if (device == null) throw new ArgumentNullException("device");
            if (_device != null) Close();

            SdkRetain();
            try
            {
                IDevice dev;
                try
                {
                    dev = DeviceFactory.CreateDevice(device.Info);
                }
                catch (Exception ex)
                {
                    throw new HikCameraException("创建设备失败：" + ex.Message);
                }

                int ret = dev.Open();
                if (ret != MvError.MV_OK)
                {
                    if (dev != null) dev.Dispose();
                    throw new HikCameraException("Device.Open", ret);
                }

                // GigE 相机：探测最佳包长，避免丢包
                IGigEDevice gigE = dev as IGigEDevice;
                if (gigE != null)
                {
                    int packetSize;
                    if (gigE.GetOptimalPacketSize(out packetSize) == MvError.MV_OK)
                        dev.Parameters.SetIntValue("GevSCPSPacketSize", packetSize);
                }

                _device = dev;
                CurrentDevice = device;

                // 缓冲节点数：多留几帧，避免触发时丢帧
                dev.StreamGrabber.SetImageNodeNum(3);

                // 触发模式下必须配合连续采集模式，否则只出一张图
                TrySetEnum("AcquisitionMode", "Continuous");

                RaiseLog(string.Format("已打开：{0}    SDK {1}", device, GetSdkVersion()));

                ApplyTriggerMode(mode);
            }
            catch
            {
                SdkRelease();
                throw;
            }
        }

        /// <summary>关闭相机并释放 SDK。</summary>
        public void Close()
        {
            Stop();

            IDevice dev = _device;
            _device = null;
            CurrentDevice = null;

            if (dev != null)
            {
                try { dev.Close(); } catch { }
                try { dev.Dispose(); } catch { }
                RaiseLog("相机已关闭");
            }

            ClearLastFrame();
            SdkRelease();
        }

        #endregion

        #region 触发方式（0 / 1 / 2）

        /// <summary>
        /// 切换触发方式。数值 0 = 软触发，1 = 硬触发（等价于 <see cref="SetSoftTrigger"/> / <see cref="SetHardTrigger"/>）。
        /// </summary>
        public void SetTriggerMode(int triggerMode)
        {
            ApplyTriggerMode((TriggerMode)triggerMode);
        }

        /// <summary>切换触发方式。</summary>
        public void ApplyTriggerMode(TriggerMode mode)
        {
            EnsureOpen();
            Mode = mode;

            switch (mode)
            {
                case TriggerMode.SoftTrigger:
                    SetSoftTrigger();
                    break;
                case TriggerMode.HardTrigger:
                    SetHardTrigger();
                    break;
                default:
                    SetContinuous();
                    break;
            }
        }

        /// <summary>软触发：由上位机发命令拍照。</summary>
        public void SetSoftTrigger()
        {
            EnsureOpen();
            Mode = TriggerMode.SoftTrigger;

            TrySetEnum("TriggerSelector", "FrameStart", true);
            TrySetBool("TriggerCacheEnable", false, true);
            SetEnum("TriggerMode", "On");
            SetEnum("TriggerSource", "Software");

            RaiseLog(string.Format("触发方式 = 0 软触发：TriggerMode={0}，TriggerSource={1}",
                GetEnumValue("TriggerMode"), GetEnumValue("TriggerSource")));
        }

        /// <summary>
        /// 硬触发：由相机 IO 口上的外部信号拍照。
        /// </summary>
        /// <param name="lineNumber">IO 口序号，0 表示 Line0。</param>
        /// <param name="edge">上升沿 / 下降沿。</param>
        /// <param name="debouncerMicroseconds">去抖时间（微秒），0 表示用相机默认值。</param>
        /// <param name="delayMicroseconds">触发延时（微秒）。</param>
        /// <param name="enableTriggerCache">是否缓存触发信号（信号来得比曝光快时需要）。</param>
        public void SetHardTrigger(int lineNumber = 0, TriggerEdge edge = TriggerEdge.RisingEdge,
                                   double debouncerMicroseconds = 0, double delayMicroseconds = 0,
                                   bool enableTriggerCache = false)
        {
            EnsureOpen();
            Mode = TriggerMode.HardTrigger;

            string line = "Line" + lineNumber;
            string activation = edge == TriggerEdge.RisingEdge ? "RisingEdge" : "FallingEdge";

            // 把该 IO 口设为输入（部分相机的 Line0 固定为输入，设置失败不影响）
            TrySetEnum("LineSelector", line, true);
            TrySetEnum("LineMode", "Input", true);

            TrySetEnum("TriggerSelector", "FrameStart", true);
            TrySetBool("TriggerCacheEnable", enableTriggerCache, true);

            SetEnum("TriggerMode", "On");
            SetEnum("TriggerSource", line);

            bool okEdge = TrySetEnum("TriggerActivation", activation, true);
            bool okDeb = debouncerMicroseconds > 0 && TrySetFloat("TriggerDebouncer", debouncerMicroseconds, true);
            bool okDelay = delayMicroseconds > 0 && TrySetFloat("TriggerDelay", delayMicroseconds, true);

            // 回读实际生效的配置，方便现场排查接线问题
            var effective = new System.Text.StringBuilder();
            effective.Append("触发方式 = 1 硬触发：TriggerMode=").Append(GetEnumValue("TriggerMode"));
            effective.Append("，TriggerSource=").Append(GetEnumValue("TriggerSource"));
            effective.Append("，TriggerActivation=").Append(okEdge ? activation : GetEnumValue("TriggerActivation"));
            if (debouncerMicroseconds > 0) effective.Append(okDeb ? "，去抖=" + debouncerMicroseconds + "us" : "，去抖(相机不支持)");
            if (delayMicroseconds > 0) effective.Append(okDelay ? "，延时=" + delayMicroseconds + "us" : "，延时(相机不支持)");
            if (enableTriggerCache) effective.Append("，触发缓存=开");
            RaiseLog(effective.ToString());
        }

        /// <summary>连续采集：不做触发，用于实时预览。</summary>
        public void SetContinuous()
        {
            EnsureOpen();
            Mode = TriggerMode.Continuous;

            SetEnum("TriggerMode", "Off");
            RaiseLog("触发方式 = 2 连续采集（TriggerMode = Off）");
        }

        /// <summary>
        /// 发一次软触发命令（当前必须是软触发模式且已开始取流）。
        /// </summary>
        public void SendSoftwareTrigger()
        {
            EnsureOpen();
            int ret = _device.Parameters.SetCommandValue("TriggerSoftware");
            if (ret != MvError.MV_OK)
                throw new HikCameraException("SetCommandValue(TriggerSoftware)", ret);
        }

        #endregion

        #region 开始 / 停止取流

        /// <summary>开始取流。每拍到一张会触发 <see cref="FrameArrived"/>。</summary>
        public void Start()
        {
            EnsureOpen();
            if (_grabbing) return;

            // 先让 SDK 真正开始取流，再启接收线程，避免启动瞬间出现“调用顺序错误”
            int ret = _device.StreamGrabber.StartGrabbing();
            if (ret != MvError.MV_OK)
                throw new HikCameraException("StreamGrabber.StartGrabbing", ret);

            _grabbing = true;
            FrameCount = 0;

            _receiveThread = new Thread(ReceiveLoop);
            _receiveThread.IsBackground = true;
            _receiveThread.Name = "HikCameraReceive";
            _receiveThread.Start();

            RaiseLog("已开始取流（" + Desc(Mode) + "）");
        }

        /// <summary>
        /// 停止取流。<b>最后一帧会保留</b>，界面上还看得见、也还能“另存当前图”；
        /// 真正释放它是在 <see cref="Close"/> 里。
        /// </summary>
        public void Stop()
        {
            if (!_grabbing) return;

            _grabbing = false;
            Thread t = _receiveThread;
            _receiveThread = null;

            if (_device != null)
            {
                int ret = _device.StreamGrabber.StopGrabbing();
                if (ret != MvError.MV_OK && ret != MvError.MV_E_HANDLE)
                    RaiseLog("停止取流返回 0x" + ret.ToString("X8") + "（" + HikCameraException.MvErrorText(ret) + "）");
            }

            if (t != null && t != Thread.CurrentThread) t.Join(2000);
            RaiseLog("已停止取流（保留最后一帧，仍然可以另存）");
        }

        private void ReceiveLoop()
        {
            while (_grabbing)
            {
                IFrameOut frameOut;
                int ret;

                try
                {
                    ret = _device.StreamGrabber.GetImageBuffer(1000, out frameOut);
                }
                catch (Exception ex)
                {
                    RaiseError(ex);
                    break;
                }

                if (ret != MvError.MV_OK)
                {
                    // 触发模式下没有信号时本来就没有数据，属正常情况，不刷日志
                    if (ret != MvError.MV_E_NODATA && ret != MvError.MV_E_TIME &&
                        ret != MvError.MV_E_CALLORDER && ret != MvError.MV_E_BUFOVER)
                        RaiseLog("取图返回 0x" + ret.ToString("X8") + "（" + HikCameraException.MvErrorText(ret) + "）");
                    Thread.Sleep(2);
                    continue;
                }

                try
                {
                    // 留一份独立副本，给事件订阅者和存图使用
                    // （显示统一由订阅者把帧转成位图后贴到控件上，这里不再用 SDK 直接渲染，
                    //  否则会出现"SDK 拉伸铺满一闪、再被位图按原比例覆盖"的两段显示）
                    CameraFrame frame;
                    lock (_sync)
                    {
                        if (_lastFrame != null) { try { _lastFrame.Dispose(); } catch { } }
                        _lastFrame = frameOut.Clone() as IFrameOut;
                        frame = new CameraFrame(_lastFrame, _device.PixelTypeConverter);
                        frame.HostTime = DateTime.Now;
                    }

                    FrameCount++;

                    EventHandler<CameraFrame> handler = FrameArrived;
                    if (handler != null)
                    {
                        try { handler(this, frame); }
                        catch (Exception ex) { RaiseError(ex); }
                    }
                }
                finally
                {
                    _device.StreamGrabber.FreeImageBuffer(frameOut);
                }
            }
        }

        #endregion

        #region 图像保存

        /// <summary>是否已经有一张可保存的图像。</summary>
        public bool HasImage
        {
            get { lock (_sync) return _lastFrame != null; }
        }

        /// <summary>最新一帧的尺寸描述，没有图像时返回 "-"。</summary>
        public string LastFrameInfo
        {
            get
            {
                lock (_sync)
                {
                    if (_lastFrame == null || _lastFrame.Image == null) return "-";
                    return string.Format("{0} x {1}  帧号 {2}", _lastFrame.Image.Width, _lastFrame.Image.Height, _lastFrame.FrameNum);
                }
            }
        }

        /// <summary>把最新一帧保存成文件，扩展名由 <paramref name="format"/> 决定。</summary>
        public void SaveLastImage(string filePath, ImageFormatType format)
        {
            EnsureOpen();
            lock (_sync)
            {
                if (_lastFrame == null) throw new HikCameraException("还没有图像可保存，请先拍照");
                var info = new ImageFormatInfo();
                info.FormatType = format;
                if (format == ImageFormatType.Jpeg) info.JpegQuality = 90;
                if (format == ImageFormatType.Tiff) info.ByteOrder = 0;

                int ret = _device.ImageSaver.SaveImageToFile(filePath, _lastFrame.Image, info, CFAMethod.Equilibrated);
                if (ret != MvError.MV_OK)
                    throw new HikCameraException("ImageSaver.SaveImageToFile", ret);
            }
        }

        /// <summary>保存成位图（给其它项目做算法处理用）。调用者负责释放。</summary>
        public Bitmap GetLastBitmap()
        {
            lock (_sync)
            {
                if (_lastFrame == null) throw new HikCameraException("还没有图像可保存，请先拍照");
                return new CameraFrame(_lastFrame, _device == null ? null : _device.PixelTypeConverter).ToBitmap();
            }
        }

        private void ClearLastFrame()
        {
            lock (_sync)
            {
                if (_lastFrame != null) { try { _lastFrame.Dispose(); } catch { } _lastFrame = null; }
            }
        }

        #endregion

        #region 相机参数

        /// <summary>读取浮点节点，失败返回 false。</summary>
        public bool TryGetFloat(string node, out double value)
        {
            value = 0;
            if (_device == null) return false;
            IFloatValue v;
            if (_device.Parameters.GetFloatValue(node, out v) != MvError.MV_OK) return false;
            value = v.CurValue;
            return true;
        }

        /// <summary>写浮点节点。</summary>
        public bool TrySetFloat(string node, double value)
        {
            return TrySetFloat(node, value, false);
        }

        private bool TrySetFloat(string node, double value, bool optional)
        {
            if (_device == null) return false;
            int ret = _device.Parameters.SetFloatValue(node, (float)value);
            if (ret != MvError.MV_OK)
            {
                if (!optional) LogSetFailed(node, value, ret);
                return false;
            }
            return true;
        }

        /// <summary>写枚举节点。</summary>
        public bool TrySetEnum(string node, string symbolic)
        {
            return TrySetEnum(node, symbolic, false);
        }

        private bool TrySetEnum(string node, string symbolic, bool optional)
        {
            if (_device == null) return false;
            int ret = _device.Parameters.SetEnumValueByString(node, symbolic);
            if (ret != MvError.MV_OK)
            {
                if (!optional) LogSetFailed(node, symbolic, ret);
                return false;
            }
            return true;
        }

        /// <summary>写布尔节点。</summary>
        public bool TrySetBool(string node, bool value)
        {
            return TrySetBool(node, value, false);
        }

        private bool TrySetBool(string node, bool value, bool optional)
        {
            if (_device == null) return false;
            int ret = _device.Parameters.SetBoolValue(node, value);
            if (ret != MvError.MV_OK)
            {
                if (!optional) LogSetFailed(node, value, ret);
                return false;
            }
            return true;
        }

        private void LogSetFailed(string node, object value, int ret)
        {
            RaiseLog(string.Format("设置 {0} = {1} 返回 0x{2:X8}（{3}）", node, value, ret, HikCameraException.MvErrorText(ret)));
        }

        private void SetEnum(string node, string symbolic)
        {
            if (!TrySetEnum(node, symbolic))
                throw new HikCameraException(string.Format("节点 {0} 不支持取值 {1}，请在 MVS 客户端里确认该相机是否支持此功能", node, symbolic));
        }

        /// <summary>曝光时间（微秒）。设置时会先关闭自动曝光。</summary>
        public double ExposureTime
        {
            get { double v; return TryGetFloat("ExposureTime", out v) ? v : double.NaN; }
            set
            {
                if (_device == null) return;
                TrySetEnum("ExposureAuto", "Off");
                TrySetFloat("ExposureTime", value);
            }
        }

        /// <summary>增益（dB）。设置时会先关闭自动增益。</summary>
        public double Gain
        {
            get { double v; return TryGetFloat("Gain", out v) ? v : double.NaN; }
            set
            {
                if (_device == null) return;
                TrySetEnum("GainAuto", "Off");
                TrySetFloat("Gain", value);
            }
        }

        /// <summary>相机实际帧率。</summary>
        public double ResultingFrameRate
        {
            get { double v; return TryGetFloat("ResultingFrameRate", out v) ? v : double.NaN; }
        }

        /// <summary>限制采集帧率。</summary>
        public void SetAcquisitionFrameRate(double fps)
        {
            if (_device == null) return;
            TrySetBool("AcquisitionFrameRateEnable", true);
            TrySetFloat("AcquisitionFrameRate", fps);
        }

        /// <summary>当前像素格式。</summary>
        public string PixelFormat
        {
            get
            {
                if (_device == null) return string.Empty;
                IEnumValue v;
                if (_device.Parameters.GetEnumValue("PixelFormat", out v) != MvError.MV_OK) return string.Empty;
                return v.CurEnumEntry.Symbolic;
            }
            set
            {
                if (_device == null) return;
                TrySetEnum("PixelFormat", value);
            }
        }

        /// <summary>该相机支持的所有像素格式。</summary>
        public List<string> GetSupportedPixelFormats()
        {
            var list = new List<string>();
            if (_device == null) return list;
            IEnumValue v;
            if (_device.Parameters.GetEnumValue("PixelFormat", out v) != MvError.MV_OK) return list;
            foreach (var entry in v.SupportEnumEntries) list.Add(entry.Symbolic);
            return list;
        }

        /// <summary>读取一个枚举节点当前值。</summary>
        public string GetEnumValue(string node)
        {
            if (_device == null) return string.Empty;
            IEnumValue v;
            if (_device.Parameters.GetEnumValue(node, out v) != MvError.MV_OK) return string.Empty;
            return v.CurEnumEntry.Symbolic;
        }

        #endregion

        #region 内部工具

        private void EnsureOpen()
        {
            if (_device == null) throw new HikCameraException("相机尚未打开，请先调用 Init / Open");
        }

        private void RaiseLog(string message)
        {
            EventHandler<string> h = Log;
            if (h != null) { try { h(this, message); } catch { } }
        }

        private void RaiseError(Exception ex)
        {
            EventHandler<Exception> h = Error;
            if (h != null) { try { h(this, ex); } catch { } }
        }

        internal static string Desc(TriggerMode mode)
        {
            switch (mode)
            {
                case TriggerMode.SoftTrigger: return "0 软触发";
                case TriggerMode.HardTrigger: return "1 硬触发";
                default: return "2 连续采集";
            }
        }

        #endregion

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            try { Close(); }
            catch { }
        }
    }

    #region 辅助类型

    /// <summary>一帧图像。内部持有 SDK 帧对象的独立副本，使用完必须 <see cref="Dispose"/>。</summary>
    public sealed class CameraFrame : IDisposable
    {
        private IFrameOut _frame;
        private readonly IPixelTypeConverter _converter;

        internal CameraFrame(IFrameOut frame, IPixelTypeConverter converter)
        {
            _frame = frame;
            _converter = converter;
            if (frame != null && frame.Image != null)
            {
                FrameNum = frame.FrameNum;
                Width = frame.Image.Width;
                Height = frame.Image.Height;
                PixelType = frame.Image.PixelType.ToString();
            }
        }

        public uint FrameNum { get; private set; }
        public uint Width { get; private set; }
        public uint Height { get; private set; }
        public string PixelType { get; private set; }

        /// <summary>收到该帧的本地时间。</summary>
        public DateTime HostTime { get; internal set; }

        internal IFrameOut RawFrame { get { return _frame; } }

        /// <summary>原始 SDK 图像对象（存图、二次处理用）。</summary>
        public IImage Image { get { return _frame == null ? null : _frame.Image; } }

        /// <summary>转成位图，方便显示或算法处理。调用者负责释放返回对象。</summary>
        public Bitmap ToBitmap()
        {
            if (_frame == null || _frame.Image == null) throw new ObjectDisposedException("CameraFrame");
            if (_converter == null) throw new InvalidOperationException("像素转换器不可用（相机可能已关闭）");

            IImage image = _frame.Image;
            string type = image.PixelType.ToString();

            if (type == "PixelType_Gvsp_Mono8")
                return PixelConverter.ToGray8(image.PixelData, image.Width, image.Height);
            if (type == "PixelType_Gvsp_RGB8_Packed")
                return PixelConverter.ToBgr24(image.PixelData, image.Width, image.Height, true);
            if (type == "PixelType_Gvsp_BGR8_Packed")
                return PixelConverter.ToBgr24(image.PixelData, image.Width, image.Height, false);

            // 其余格式（Bayer / Mono10 / Mono12 / YUV 等）统一交给 SDK 转成 BGR8
            IImage converted = null;
            try
            {
                int ret = _converter.ConvertPixelType(image, out converted, MvGvspPixelType.PixelType_Gvsp_BGR8_Packed);
                if (ret != MvError.MV_OK || converted == null)
                    throw new HikCameraException("ConvertPixelType(BGR8)", ret);
                return PixelConverter.ToBgr24(converted.PixelData, converted.Width, converted.Height, false);
            }
            finally
            {
                if (converted != null) converted.Dispose();
            }
        }

        public void Dispose()
        {
            IFrameOut f = _frame;
            _frame = null;
            if (f != null) f.Dispose();
        }
    }

    /// <summary>相机（枚举结果）。</summary>
    public sealed class CameraDevice
    {
        internal CameraDevice(IDeviceInfo info, int index) { Info = info; Index = index; }

        internal IDeviceInfo Info { get; private set; }

        /// <summary>枚举序号，传给 <see cref="CameraController.Init(int,int)"/>。</summary>
        public int Index { get; private set; }

        public string Manufacturer { get { return Info.ManufacturerName; } }
        public string Model { get { return Info.ModelName; } }
        public string SerialNumber { get { return Info.SerialNumber; } }
        public string UserDefinedName { get { return Info.UserDefinedName; } }
        public string Interface { get { return Info.TLayerType.ToString(); } }

        public override string ToString()
        {
            string name = string.IsNullOrEmpty(UserDefinedName) ? (Manufacturer + " " + Model) : UserDefinedName;
            return string.Format("[{0}] {1}  ({2})", Interface, name, SerialNumber);
        }
    }

    /// <summary>相机相关异常。</summary>
    public class HikCameraException : Exception
    {
        public HikCameraException(string operation, int errorCode)
            : base(string.Format("{0} 失败，错误码 0x{1:X8}（{2}）", operation, errorCode, MvErrorText(errorCode)))
        {
            Operation = operation;
            ErrorCode = errorCode;
        }

        public HikCameraException(string message) : base(message) { }

        public string Operation { get; private set; }
        public int ErrorCode { get; private set; }

        /// <summary>把 SDK 错误码翻译成中文说明。</summary>
        public static string MvErrorText(int code)
        {
            switch (code)
            {
                case MvError.MV_OK: return "成功";
                case MvError.MV_E_HANDLE: return "句柄无效";
                case MvError.MV_E_SUPPORT: return "该功能不被相机支持";
                case MvError.MV_E_BUFOVER: return "缓存已满";
                case MvError.MV_E_CALLORDER: return "函数调用顺序错误";
                case MvError.MV_E_PARAMETER: return "参数错误";
                case MvError.MV_E_RESOURCE: return "申请资源失败";
                case MvError.MV_E_NODATA: return "无数据";
                case MvError.MV_E_PRECONDITION: return "前置条件错误或运行环境已变化";
                case MvError.MV_E_VERSION: return "版本不匹配";
                case MvError.MV_E_NOENOUGH_BUF: return "内存不足";
                case MvError.MV_E_ABNORMAL_IMAGE: return "图像异常";
                case MvError.MV_E_LOAD_LIBRARY: return "加载库失败";
                case MvError.MV_E_GC_GENERIC: return "通用错误";
                case MvError.MV_E_GC_ACCESS: return "节点访问条件错误";
                case MvError.MV_E_GC_UNKNOW: return "节点不存在或不可用";
                case MvError.MV_E_ACCESS_DENIED: return "无访问权限";
                case MvError.MV_E_BUSY: return "设备忙或网络断开";
                case MvError.MV_E_NETER: return "网络错误";
                case MvError.MV_E_DEV_DISCONNECT: return "设备已断线";
                case MvError.MV_E_TIME: return "超时";
                case MvError.MV_E_UNKNOW: return "未知错误";
                default: return "未知错误";
            }
        }
    }

    /// <summary>像素格式 → 位图（内部使用）。</summary>
    internal static class PixelConverter
    {
        /// <summary>Mono8 → 8 位灰度图。</summary>
        public static Bitmap ToGray8(byte[] data, uint width, uint height)
        {
            int w = (int)width, h = (int)height;
            var bitmap = new Bitmap(w, h, PixelFormat.Format8bppIndexed);

            ColorPalette palette = bitmap.Palette;
            for (int i = 0; i < 256; i++) palette.Entries[i] = Color.FromArgb(255, i, i, i);
            bitmap.Palette = palette;

            BitmapData bd = bitmap.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format8bppIndexed);
            try
            {
                for (int y = 0; y < h; y++)
                    Marshal.Copy(data, y * w, IntPtr.Add(bd.Scan0, y * bd.Stride), w);
            }
            finally { bitmap.UnlockBits(bd); }
            return bitmap;
        }

        /// <summary>RGB8 / BGR8 → 24 位彩色图。</summary>
        public static Bitmap ToBgr24(byte[] data, uint width, uint height, bool swapRedBlue)
        {
            int w = (int)width, h = (int)height;
            var bitmap = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            BitmapData bd = bitmap.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            try
            {
                var row = new byte[w * 3];
                for (int y = 0; y < h; y++)
                {
                    int src = y * w * 3;
                    if (swapRedBlue)
                    {
                        for (int x = 0; x < w; x++)
                        {
                            row[x * 3] = data[src + x * 3 + 2];
                            row[x * 3 + 1] = data[src + x * 3 + 1];
                            row[x * 3 + 2] = data[src + x * 3];
                        }
                    }
                    else
                    {
                        Array.Copy(data, src, row, 0, w * 3);
                    }
                    Marshal.Copy(row, 0, IntPtr.Add(bd.Scan0, y * bd.Stride), w * 3);
                }
            }
            finally { bitmap.UnlockBits(bd); }
            return bitmap;
        }
    }

    #endregion
}
