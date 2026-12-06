using System;
using System.Drawing;
using System.Windows.Forms;

namespace Vision_Discovery.Camera
{
    /// <summary>
    /// 整个程序共用的海康相机服务（单例）。
    /// <para>
    /// 关键点：全程序只有一台 <see cref="CameraController"/>，相机的打开 / 关闭、
    /// 触发方式选择都由它持有。相机设置窗口只是这台相机的一个"操作面板"，
    /// 窗口关掉之后相机依然保持连接、保持原来的触发方式继续工作。
    /// </para>
    /// </summary>
    public static class HikCameraService
    {
        private static readonly CameraController _controller;
        private static CameraSettingForm _window;

        static HikCameraService()
        {
            HikCameraEnvironment.EnsureInitialized();

            _controller = new CameraController();
            _controller.FrameArrived += (s, frame) =>
            {
                EventHandler<CameraFrame> h = FrameArrived;
                if (h != null) { try { h(null, frame); } catch { } }
            };
            _controller.Log += (s, message) =>
            {
                SafeLog("[相机] " + message);
                EventHandler<string> h = Message;
                if (h != null) { try { h(null, message); } catch { } }
            };
            _controller.Error += (s, ex) =>
            {
                SafeLog("[相机] 错误：" + (ex == null ? "未知" : ex.Message));
            };
        }

        #region 事件

        /// <summary>相机每采集到一帧（回调在取流线程上）。</summary>
        public static event EventHandler<CameraFrame> FrameArrived;

        /// <summary>相机运行消息（打开设备、切换触发方式等）。</summary>
        public static event EventHandler<string> Message;

        #endregion

        #region 状态

        /// <summary>底层相机控制器（一般不需要直接使用）。</summary>
        public static CameraController Controller { get { return _controller; } }

        /// <summary>是否已打开设备。</summary>
        public static bool IsOpen { get { return _controller.IsOpen; } }

        /// <summary>是否正在取流。</summary>
        public static bool IsGrabbing { get { return _controller.IsGrabbing; } }

        /// <summary>当前触发方式。相机一直不关，所以这个方式会一直保留。</summary>
        public static TriggerMode Mode { get { return _controller.Mode; } }

        /// <summary>已收到帧数。</summary>
        public static long FrameCount { get { return _controller.FrameCount; } }

        /// <summary>最新一帧描述。</summary>
        public static string LastFrameInfo { get { return _controller.LastFrameInfo; } }

        /// <summary>当前相机名称（未打开时返回"-"）。</summary>
        public static string DeviceName
        {
            get
            {
                CameraDevice d = _controller.CurrentDevice;
                return d == null ? "-" : d.Model;
            }
        }

        /// <summary>SDK 版本。</summary>
        public static string SdkVersion
        {
            get { return CameraController.GetSdkVersion(); }
        }

        /// <summary>触发方式的中文描述。</summary>
        public static string ModeText
        {
            get
            {
                switch (_controller.Mode)
                {
                    case TriggerMode.SoftTrigger: return "软触发";
                    case TriggerMode.HardTrigger: return "硬触发";
                    default: return "连续采集";
                }
            }
        }

        /// <summary>给界面 / 日志用的一行状态摘要。</summary>
        public static string StatusText
        {
            get
            {
                if (!_controller.IsOpen) return "未连接";
                string s = string.Format("{0}（{1}）", DeviceName, ModeText);
                if (_controller.IsGrabbing) s += " 取流中";
                return s;
            }
        }

        #endregion

        #region 操作

        /// <summary>
        /// 打开（或前置显示）相机设置窗口。
        /// 窗口是单例：关掉只是隐藏，相机不会关闭，重新点开还是原来那台相机、原来的触发方式。
        /// </summary>
        public static void ShowSettingWindow(Control owner = null)
        {
            try
            {
                if (_window == null || _window.IsDisposed)
                {
                    _window = new CameraSettingForm(_controller);
                }

                if (_window.Visible)
                {
                    _window.Activate();
                    if (_window.WindowState == FormWindowState.Minimized)
                        _window.WindowState = FormWindowState.Normal;
                    return;
                }

                if (owner != null && owner.IsHandleCreated)
                    _window.Show(owner.FindForm());
                else
                    _window.Show();

                _window.Activate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("打开相机设置窗口失败：" + ex.Message, "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>发一次软触发命令（仅软触发模式下有效）。</summary>
        public static bool SendSoftTrigger(out string error)
        {
            error = null;
            try
            {
                if (!_controller.IsOpen) { error = "相机尚未打开，请先在“设置”里打开设备"; return false; }
                if (!_controller.IsGrabbing) { error = "相机还没有开始取流，请先在“设置”里点“开始”"; return false; }
                _controller.SendSoftwareTrigger();
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        /// <summary>把最新一帧转成位图（没有图像时返回 null）。</summary>
        public static Bitmap GetLastBitmap()
        {
            try
            {
                if (!_controller.IsOpen || !_controller.HasImage) return null;
                return _controller.GetLastBitmap();
            }
            catch
            {
                return null;
            }
        }

        /// <summary>是否已经有一张可用的图像（未打开设备时恒为 false）。</summary>
        public static bool HasImage
        {
            get { return _controller.IsOpen && _controller.HasImage; }
        }

        /// <summary>程序退出时调用：真正关闭相机并释放 SDK。</summary>
        public static void Shutdown()
        {
            try
            {
                if (_window != null && !_window.IsDisposed)
                {
                    _window.PrepareForShutdown();
                }
            }
            catch { }

            try { _controller.Dispose(); } catch { }
        }

        #endregion

        #region 显示请求（"触发一次" / "Test" 让相机节点把这一帧贴到主界面）

        private static long _displayRequestTicks;

        /// <summary>
        /// 请求把"下一帧"显示到主界面（点"触发一次"或工具栏 Test 时挂上）。
        /// 只对下一次真正取到的帧生效；5 秒内没人用就自动作废，避免留下过期请求。
        /// </summary>
        public static void RequestDisplayNextFrame()
        {
            System.Threading.Interlocked.Exchange(ref _displayRequestTicks, DateTime.Now.Ticks);
        }

        /// <summary>
        /// 当前显示请求的"令牌"。0 = 没有请求（或已过期）。
        /// <para>
        /// 用令牌而不是"消费即清空"，是为了让每个相机节点各自判断
        /// "这个请求我显示过没有"：画布上有多个相机节点时都能正确响应，
        /// 也不会被某个已经不显示（比如已从画布移除）的节点把请求白白吃掉。
        /// </para>
        /// </summary>
        public static long DisplayRequestToken
        {
            get
            {
                long ticks = System.Threading.Interlocked.Read(ref _displayRequestTicks);
                if (ticks == 0) return 0;
                return (DateTime.Now - new DateTime(ticks)).TotalSeconds < 5 ? ticks : 0;
            }
        }

        #endregion

        #region 日志

        /// <summary>把消息写进主界面的日志面板（线程安全，控件没准备好就忽略）。</summary>
        public static void SafeLog(string message)
        {
            var log = Shared.loglist;
            if (log == null) return;
            try
            {
                if (log.IsHandleCreated && log.InvokeRequired)
                    log.BeginInvoke((Action)(() => { try { log.AddLog(message); } catch { } }));
                else if (log.IsHandleCreated)
                    log.AddLog(message);
            }
            catch { }
        }

        #endregion
    }
}
