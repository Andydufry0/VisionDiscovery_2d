using OpenCvSharp;
using ST.Library.UI.NodeEditor;
using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vision_Discovery.Camera;
using Vision_Discovery.NodesEdit;
using ShapeView;

namespace Vision_Discovery.ImageScr
{
    /// <summary>图像来源类型。</summary>
    public enum ImageSourceType
    {
        /// <summary>海康工业相机取图（原"相机图片"节点）。</summary>
        Camera = 0,
        /// <summary>本地图片文件（原"登录图片 LoadImage"节点）。</summary>
        LocalFile = 1,
        /// <summary>USB 相机（OpenCV VideoCapture 单帧触发）。</summary>
        UsbCamera = 2,
    }

    /// <summary>
    /// 图像源节点：把原来的「相机图片」和「登录图片(LoadImage)」合并成一个节点。
    /// <para>
    /// · 外观：蓝色标题居中显示名字"图像源"，下边缘只有 1 个 OUT 输出（Mat），没有输入。<br/>
    /// · 来源：属性面板第一项"来源"是下拉框，可选<b>相机图片</b>或<b>本地图片</b>。<br/>
    ///   - 选"相机图片"：下面显示相机相关属性（相机设置 / 状态）；<br/>
    ///   - 选"本地图片"：下面显示本地图片相关属性（图片文件 / 状态）。<br/>
    /// · 显示：只要取到图，就按同一套方式显示到主界面（右上角图像框 + 右下角结果窗口），
    ///   两种来源的显示行为完全一致。<br/>
    /// · 输出区域：左下角 ✎ 可画一个正矩形（只能选矩形，不能旋转），result 图和下游图都只取该区域。<br/>
    /// · 通道规则：往下游传的图（OUT / Shared.ImgScr）<b>先截 ROI、再统一转灰度</b>（通道 &gt; 1 就转）；
    ///   结果图（Shared.mResultMat）<b>统一是 3 通道彩色</b>（灰度图会先转成彩色画布，方便画彩色结果框）。
    /// </para>
    /// </summary>
    [STNode("", "图像源：相机 / 图片（属性面板里切换来源）")]
    internal class ImageSource : STNode, ISTNodePropertyFilter
    {
        private STNodeOption outMat;

        private ImageSourceType _source = ImageSourceType.Camera;
        private string _fileName;

        // USB 相机：序号（0/1）与分辨率档位（UsbCameraService.ResolutionNames 的下标）
        private int _usbIndex = 0;
        private int _usbRes = 0;

        private readonly object _sync = new object();
        private Bitmap _pending;          // 待投递的一帧（只保留最新）
        private bool _pendingShow;        // 这一帧是否要贴到主界面
        private bool _posted;             // 已经往 UI 线程投过一次，避免消息堆积
        private bool _busy;               // 下游还没算完，先丢帧
        private bool _cameraHooked;       // 是否已订阅相机帧
        private long _lastShownToken;     // 已经显示过的"显示请求"令牌，避免同一次请求重复贴图

        // 帧缓冲：复用同一块内存，避免高帧率下每帧都 new 一个 Mat（否则内存疯长）
        private Mat _frameMat;            // 当前图，同时就是 Shared.ImgScr
        private Mat _resultMat;           // 结果画布，同时就是 Shared.mResultMat（累积，节点往上画结果）

        // 干净底图（Shared.mResultClean）：**直接指向 _frameMat（或其 ROI 视图），零拷贝**。
        // 原来的做法是为它单独维护一块缓冲，每帧从 _resultMat 整幅拷一份（5MP 三通道约 2.9ms/帧），
        // 而 _frameMat 本身从不被任何节点绘制，天然就是"干净"的，这次拷贝纯属重复劳动。
        private Mat _resultClean;         // = _frameMat 或 ROI 视图（别名，不拥有，不能释放）
        private Mat _resultCleanView;     // 别名是 ROI 视图时，这个视图头的所有权在这里（需要释放）

        // 输出区域：左下角✎绘制的正矩形（StartX/StartY/Width/Height，图像坐标）。
        // 宽高为 0 表示没画过区域。是否真的裁剪由 _openRoi 这个开关决定。
        private int _RoiX = 0;
        private int _RoiY = 0;
        private int _RoiW = 0;
        private int _RoiH = 0;

        // 局部区域开关：默认开（保持改造前的行为——画了框就裁、没画就整图），
        // 想临时忽略已经画好的框时把它关掉即可，框本身不会被清除。
        private bool _openRoi = true;

        // 正在从画布文件还原属性：此时 setter 只赋值，不刷日志、不触发重新出图。
        private bool _loading;
        private Mat _tmpMat;              // 铅笔头打开 ShapeView 时转图用的临时 Mat，用完即还

        // 输出缓冲：往下游传的图统一转成灰度（彩色图先转），结果画布统一是 3 通道彩色
        private Mat _outMat;              // 彩色图转灰度后的输出缓冲（复用，避免高帧率下每帧 new）
        private Mat _outRoi;              // 灰度图 + ROI 时的输出视图（_frameMat 的裁剪，随帧替换释放）

        // 上一次出图的耗时分解（毫秒）。工具栏 Test 打"计算耗时"时读这几个值，
        // 把"图像源自己花了多少"和"下游算子链花了多少"分开打印——
        // 不然一串 10ms+ 看不出瓶颈在谁身上（实测 5MP 图像源自身只占 0.8~3.5ms）。
        internal double LastPrepMs { get; private set; }    // 准备画布 + 转灰度（本节点）
        internal double LastDownMs { get; private set; }    // 下游整条算子链（同步递归）
        internal double LastTotalMs { get; private set; }   // 上面两段之和

        // ---- 自动运行（连续取图，USB 相机专用）----
        // 语义：一轮 = 取最新帧 + 跑完整条算子链。**下一轮由"相机来新帧"驱动**，
        // 而不是"上一轮跑完立刻排下一轮"——后者会让 UI 消息队列一直是满的，画面完全不重绘（实测过）。
        // 由新帧驱动时，两轮之间天然有空档：界面能重绘、能响应点击，而处理期间到的帧只留最后一帧。
        //
        // 「整条链跑完了」不需要任何计数/令牌：图像源是 outMat.TransferData(output) 一路同步递归下发的，
        // 下游每个算子在 OnDataTransfer 里算完又同步 TransferData 给下一级，**这个调用返回 ≠ 有的算子还在算**，
        // 而是整条链都算完了（STNodeOption.TransferData 里是 foreach + 直接调，同一个调用栈）。
        // 所以 RunPass 里 TriggerUsbCamera 一返回就代表整链完成，这里才往下走、才去取下一帧。
        private bool _loopRunning;        // 循环是否真的在跑（属性/工具栏只反映这个真实状态）
        private bool _passScheduled;      // 已经往 UI 线程排了一轮，避免重复排
        private volatile bool _passRunning; // 这一轮正在算（取流线程会读）
        private bool _frameDuringPass;    // 算的时候相机又来了新帧（链比相机慢）
        private int _behindCount;         // 上面这种情况累计次数：现场看这个数就知道链路有没有跟上相机
        private bool _framesHooked;       // 是否已订阅取流线程的"新帧"事件
        private int _loopFrames;          // 本次连续模式已处理的帧数
        private int _loopFails;           // 连续取图失败次数（连续失败就停，别空转刷日志）
        private long _loopStartTicks;     // 连续模式开始时刻
        private long _loopMarkTicks;      // 上一次统计时刻
        private int _loopMarkFrames;      // 上一次统计时的帧数
        private double _loopLastMs;       // 上一轮整链耗时（图像源 + 下游）

        /// <summary>自动运行是否正在进行（工具栏用它刷新「开始/结束」的颜色）。</summary>
        internal bool IsContinuousRunning { get { return _loopRunning; } }

        // ================= 运行控制（由主界面工具栏「自动/手动 + 开始/结束」驱动） =================
        // 属性面板里**故意不再放**一个「连续模式」开关：两个入口同时存在时状态会打架
        // （点属性开、点工具栏关，现场分不清到底跑没跑）。工具栏是唯一入口。

        /// <summary>自动模式「开始」：进入连续运行。返回是否真的跑起来了（来源不支持/未挂画布时为 false）。</summary>
        internal bool StartAutoRun(string reason)
        {
            if (_loading) return false;
            return StartContinuous(reason);
        }

        /// <summary>「结束」：停掉连续运行（可重复调用，没在跑时什么也不做）。</summary>
        internal void StopRun(string reason)
        {
            StopContinuous(reason);
        }

        /// <summary>画布上是否还有任何一个图像源在自动运行（工具栏刷新按钮用）。</summary>
        internal static bool AnyRunning()
        {
            var editor = Shared.nodeEditor;
            if (editor == null) return false;
            foreach (STNode node in editor.Nodes)
            {
                var src = node as ImageSource;
                if (src != null && src._loopRunning) return true;
            }
            return false;
        }

        // ================= 属性（显示在左侧属性面板） =================

        /// <summary>来源下拉框：相机 / 本地。切它会让下面的属性组跟着换。</summary>
        [STNodeProperty("图片来源", "选择图像来源：相机（海康相机）或本地（从磁盘选图片文件）",
            DescriptorType = typeof(DescriptorForSourceType))]
        public ImageSourceType SourceType
        {
            get { return _source; }
            set
            {
                if (_source == value) return;
                _source = value;
                OnSourceChanged();
            }
        }

        /// <summary>占位属性：只是个"设置"按钮，点它打开相机设置窗口（只在"相机图片"来源下显示）。</summary>
        [STNodeProperty("相机设置", "点“设置”打开相机设置窗口（连接相机 / 选触发方式 / 取流 / 预览）",
            DescriptorType = typeof(DescriptorForCameraSetting))]
        public bool CameraSetting { get { return false; } set { } }

        /// <summary>USB 相机序号（只在"USB"来源下显示）：0 = 第一个，1 = 第二个。</summary>
        [STNodeProperty("USB相机", "选择本地 USB 相机序号：相机0 / 相机1（点 Test 取图时自动打开）",
            DescriptorType = typeof(DescriptorForUsbIndex))]
        public int UsbIndex
        {
            get { return _usbIndex; }
            set
            {
                if (value < 0) value = 0;
                if (value > 1) value = 1;
                if (_usbIndex == value) return;
                _usbIndex = value;
                OnUsbSettingChanged();
            }
        }

        /// <summary>USB 相机采集分辨率（只在"USB"来源下显示）。</summary>
        [STNodeProperty("USB分辨率", "选择 USB 相机采集分辨率；“默认”表示不指定，用相机自身当前格式",
            DescriptorType = typeof(DescriptorForUsbResolution))]
        public int UsbResolution
        {
            get { return _usbRes; }
            set
            {
                int max = UsbCameraService.ResolutionNames.Length - 1;
                if (value < 0) value = 0;
                if (value > max) value = max;
                if (_usbRes == value) return;
                _usbRes = value;
                OnUsbSettingChanged();
            }
        }

        /// <summary>当前来源的中文名（日志用）。</summary>
        private string SourceName()
        {
            if (_source == ImageSourceType.Camera) return "相机图片";
            if (_source == ImageSourceType.UsbCamera) return "USB相机";
            return "本地图片";
        }

        /// <summary>本地图片文件（只在"本地图片"来源下显示）。选好后自动加载、输出并显示。</summary>
        [STNodeProperty("图片文件", "点右侧“+”选择本地图片文件；选好后自动加载、输出到下游并显示到主界面",
            DescriptorType = typeof(OpenFileDescriptor))]
        public string FileName
        {
            get { return _fileName; }
            set
            {
                _fileName = value;
                LoadLocalFile();
            }
        }

        /// <summary>只读状态：按当前来源显示相机状态或本地图片信息。</summary>
        [STNodeProperty("状态", "当前状态（只读）", DescriptorType = typeof(DescriptorForReadOnlyText))]
        public string Status
        {
            get
            {
                if (_source == ImageSourceType.Camera) return HikCameraService.StatusText;

                if (_source == ImageSourceType.UsbCamera)
                {
                    if (!UsbCameraService.IsOpen)
                        return string.Format("USB相机{0}待打开（工具栏「开始」取图）", _usbIndex);

                    if (_loopRunning)
                    {
                        double sec = ElapsedSec(_loopStartTicks);
                        double fps = sec > 0.2 ? _loopFrames / sec : 0;
                        return string.Format("{0}（连续 {1} 帧 / {2:F1} fps）", UsbCameraService.StatusText, _loopFrames, fps);
                    }
                    return UsbCameraService.StatusText;
                }

                if (string.IsNullOrEmpty(_fileName)) return "未选择图片";
                if (_frameMat == null || _frameMat.IsDisposed || _frameMat.Empty()) return "未加载";
                return Path.GetFileName(_fileName) + string.Format("（{0} x {1}）", _frameMat.Width, _frameMat.Height);
            }
            set { }
        }

        // ================= 输出区域（左下角✎绘制，只选正矩形） =================

        /// <summary>
        /// 是否启用局部区域裁剪。这是区域裁剪的唯一开关：
        /// 开启 → 看 ✎ 有没有画过矩形，画了就按它裁、没画就照旧输出整图；
        /// 关闭 → 完全不看区域，永远输出整图。
        /// <para>区域的位置和大小只能由左下角 ✎ 设置，不再用属性面板填数字——
        /// 两处都能改时，面板里的旧值会把刚框好的区域覆盖掉。</para>
        /// </summary>
        [STNodeProperty("开启局部区域", "是=只输出 ✎ 框选的那块（没画框时仍输出整图）；否=忽略区域，始终输出整图")]
        public bool OpenRoi
        {
            get { return _openRoi; }
            set
            {
                if (_openRoi == value) return;
                _openRoi = value;
                if (_loading) return;   // 从画布还原时不刷日志、不重新出图
                Log($"{Title}:局部区域裁剪 {(_openRoi ? "已开启" : "已关闭")}" +
                    (_openRoi && !(_RoiW > 0 && _RoiH > 0) ? "（但还没用 ✎ 画区域，当前仍输出整图）" : ""));
                // 改完立刻按新状态重新输出一次，不用再点 Test
                RefreshOutput();
            }
        }

        /// <summary>
        /// 兼容老画布：区域参数以前是 4 个 int 属性（画布文件里的键是 RoiX / RoiY / RoiW / RoiH），
        /// 取消这些属性后基类不会再读它们，这里手工接回来。
        /// 不接这一步的话，打开以前存的画布时 ✎ 框好的区域会丢，直接退回整图。
        /// </summary>
        protected override void OnLoadNode(System.Collections.Generic.Dictionary<string, byte[]> dic)
        {
            _loading = true;
            try { base.OnLoadNode(dic); }
            finally { _loading = false; }

            _RoiX = RoiIntFrom(dic, "RoiX", _RoiX);
            _RoiY = RoiIntFrom(dic, "RoiY", _RoiY);
            _RoiW = RoiIntFrom(dic, "RoiW", _RoiW);
            _RoiH = RoiIntFrom(dic, "RoiH", _RoiH);

            // 老画布里可能有 "ContinuousMode" 这个键（属性已删除）。基类是按属性遍历取值、
            // 多余的键直接忽略，所以不用管；也不会因为"存过自动模式"就一打开画布自动开相机。
        }

        private static int RoiIntFrom(System.Collections.Generic.Dictionary<string, byte[]> dic, string key, int def)
        {
            if (dic == null || !dic.ContainsKey(key) || dic[key] == null) return def;
            int v;
            return int.TryParse(System.Text.Encoding.UTF8.GetString(dic[key]), out v) ? v : def;
        }

        /// <summary>
        /// 属性面板按当前"来源"决定显示哪些属性：
        /// 相机图片 → 相机设置 + 状态；USB → 相机序号 + 分辨率 + 状态；本地图片 → 图片文件 + 状态。
        /// </summary>
        public bool IsPropertyVisible(PropertyInfo property)
        {
            if (property == null) return true;
            if (property.Name == "CameraSetting") return _source == ImageSourceType.Camera;
            if (property.Name == "FileName") return _source == ImageSourceType.LocalFile;
            if (property.Name == "UsbIndex") return _source == ImageSourceType.UsbCamera;
            if (property.Name == "UsbResolution") return _source == ImageSourceType.UsbCamera;
            return true;
        }

        #region 生命周期

        protected override void OnCreate()
        {
            base.OnCreate();

            this.Title = "1-图像源";
            // 标题条保持海康蓝，名字居中显示（节点就是标准外观）
            this.TitleColor = Color.FromArgb(200, Color.DodgerBlue);
            this.AutoSize = false;
            this.Size = new System.Drawing.Size(110, 70);

            // 下边缘唯一一个输出
            outMat = this.OutputOptions.Add("OUT", typeof(Mat), false);

            // ✎ 按钮：在图片上绘制一个正矩形作为输出区域（只能选矩形，不能旋转）
            // 选中后：result 图只显示矩形区域内容，往下游传递的图也是矩形区域的
            var roiCtrl = new STNodeControl();
            roiCtrl.Text = "✎";
            roiCtrl.Location = new System.Drawing.Point(0, 23);
            roiCtrl.Width = 15;
            roiCtrl.Height = 15;
            roiCtrl.Font = new System.Drawing.Font("Segoe UI Symbol", 6.0f);
            this.Controls.Add(roiCtrl);
            roiCtrl.MouseClick += new MouseEventHandler(ctrl_MouseClickSelectRect);
        }

        /// <summary>
        /// 节点被拖到画布上 / 从画布上移除时都会进来。
        /// 只有挂在画布上、并且来源是"相机图片"时才订阅相机帧，
        /// 避免"工具箱里那个模板实例"或本地图片模式下也一直在收帧。
        /// </summary>
        protected override void OnOwnerChanged()
        {
            base.OnOwnerChanged();

            if (this.Owner == null)
            {
                StopContinuous("节点已从画布移除");
                UnhookCamera();
                UsbCameraService.Close();   // 节点被移除：把 USB 设备还给系统
                ClearPending();
                return;
            }

            // 图像连线统一用橙色（和图像源保持一致）
            this.Owner.SetTypeColor(typeof(Mat), Color.Orange, true);

            UpdateCameraHook();
        }

        /// <summary>来源切换：再接/断相机订阅、释放不属于当前来源的设备，并记一条日志。</summary>
        private void OnSourceChanged()
        {
            // 切走来源就先停循环（USB 设备马上要被释放，再跑只会连刷失败）
            if (_source != ImageSourceType.UsbCamera) StopContinuous("来源已切换");

            UpdateCameraHook();
            ClearPending();

            if (_source == ImageSourceType.Camera)
            {
                Log($"{Title}:来源已切换为【相机图片】（{HikCameraService.StatusText}）");
            }
            else if (_source == ImageSourceType.UsbCamera)
            {
                Log($"{Title}:来源已切换为【USB相机{_usbIndex}】，分辨率「{UsbCameraService.ResolutionNames[_usbRes]}」，" +
                    "工具栏选「自动」再点「开始」即连续取图");
            }
            else
            {
                Log(string.IsNullOrEmpty(_fileName)
                    ? $"{Title}:来源已切换为【本地图片】，请在「图片文件」里选一张图"
                    : $"{Title}:来源已切换为【本地图片】({Path.GetFileName(_fileName)})");
            }
        }

        private void UpdateCameraHook()
        {
            bool need = _source == ImageSourceType.Camera && this.Owner != null;

            if (need && !_cameraHooked)
            {
                HikCameraService.FrameArrived += OnCameraFrame;
                _cameraHooked = true;
                Log($"{Title}:已接入相机（{HikCameraService.StatusText}）");
            }
            else if (!need && _cameraHooked)
            {
                UnhookCamera();
            }

            // USB 设备只在"USB"来源下占用；切到别的来源就还给系统，避免占着摄像头不放
            if (_source != ImageSourceType.UsbCamera) UsbCameraService.Close();
        }

        private void UnhookCamera()
        {
            if (!_cameraHooked) return;
            try { HikCameraService.FrameArrived -= OnCameraFrame; } catch { }
            _cameraHooked = false;
        }

        /// <summary>
        /// 供外部调用（工具栏上的 Test 按钮 / 工具栏「开始」+手动模式）：
        /// 让节点走一次取图 —— 图像会往下游输出，并显示到主界面（右上角图像框 + 右下角结果窗口）。
        /// <para>必须在 UI 线程调用（入口是界面按钮，天然满足）。</para>
        /// <para><b>自动运行中</b>：忽略单次触发。两个入口同时下发会让相机缓冲被单次取图抢走，
        /// 循环里就会出现"这一轮没新帧"的空转，日志也更难看。</para>
        /// </summary>
        public void onTransferData()
        {
            if (_loopRunning)
            {
                Log($"{Title}:自动运行中，已忽略这次单次触发（先点工具栏「结束」）");
                return;
            }

            if (_source == ImageSourceType.UsbCamera)
            {
                if (TriggerUsbCamera() == UsbTake.NoFrame)
                    Log(string.Format("{0}:USB相机{1} 这一下没有出图，请再点一次 Test", Title, _usbIndex));
                return;
            }

            if (_source == ImageSourceType.Camera) { TriggerCamera(); return; }
            TriggerLocalFile();
        }

        #endregion

        #region 自动运行（循环取图：整链跑完再取最新帧）

        /// <summary>一轮耗时超过这个值就判定"链卡住了"，自动停下来，免得现场看到画面冻住又不知道原因。</summary>
        private const double PassTimeoutMs = 3000;   // 正常整链 5~30ms，3 秒已经是数量级异常

        private static double ElapsedSec(long startTicks)
        {
            if (startTicks <= 0) return 0;
            return (System.Diagnostics.Stopwatch.GetTimestamp() - startTicks)
                   / (double)System.Diagnostics.Stopwatch.Frequency;
        }

        /// <summary>开始连续取图。返回是否真的进入了循环（来源不对 / 没挂画布时为 false）。</summary>
        private bool StartContinuous(string reason)
        {
            if (_source != ImageSourceType.UsbCamera)
            {
                Log($"{Title}:自动模式只对「USB相机」来源有效（当前来源：{SourceName()}），未开始连续取图");
                Shared.nodeGrad?.Refresh();
                return false;
            }

            if (this.Owner == null) return false;   // 还没挂到画布上（工具箱里的模板实例）
            if (_loopRunning) return true;

            _loopRunning = true;
            _loopFrames = 0;
            _loopFails = 0;
            _passScheduled = false;
            _passRunning = false;
            _frameDuringPass = false;
            _behindCount = 0;
            _loopStartTicks = System.Diagnostics.Stopwatch.GetTimestamp();
            _loopMarkTicks = _loopStartTicks;
            _loopMarkFrames = 0;
            _loopLastMs = 0;

            HookUsbFrames();

            // 连续跑的时候不刷"UI 耗时"（一帧一条会淹没日志），单次 Test 照旧打
            DisplayScheduler.QuietTimingLog = true;

            Log(string.Format("{0}:自动运行开始（{1}）：取最新帧 → 整链算完（同步下发返回即整链完成）→ 再取下一帧；点「结束」停止",
                Title, reason));
            Shared.nodeGrad?.Refresh();

            // 第一轮由这里发起（要负责把设备打开、等第一帧），之后全都由"新帧"事件驱动
            SchedulePass();
            return true;
        }

        /// <summary>停止连续取图（可重复调用）。</summary>
        private void StopContinuous(string reason)
        {
            if (!_loopRunning) return;

            _loopRunning = false;
            _passScheduled = false;
            UnhookUsbFrames();
            DisplayScheduler.QuietTimingLog = false;

            double sec = ElapsedSec(_loopStartTicks);
            double fps = sec > 0.05 ? _loopFrames / sec : 0;
            Log(string.Format("{0}:自动运行已停止（{1}）：共 {2} 帧，平均 {3:F1} fps，上一轮整链 {4:F1} ms",
                Title, reason, _loopFrames, fps, _loopLastMs));

            Shared.nodeGrad?.Refresh();
        }

        /// <summary>
        /// 把画布上所有图像源的自动运行停掉。
        /// <para>程序退出前必须调：不停的话，FormClosing 里刚 <c>UsbCameraService.Shutdown()</c> 关掉设备，
        /// 消息队列里还排着的那一轮又会把它打开——退出过程会变慢，甚至关不干净。</para>
        /// </summary>
        internal static void StopAllContinuous(string reason = "程序退出")
        {
            var editor = Shared.nodeEditor;
            if (editor == null) return;

            foreach (STNode node in editor.Nodes)
            {
                var src = node as ImageSource;
                if (src != null && src._loopRunning) src.StopContinuous(reason);
            }
        }

        private void HookUsbFrames()
        {
            if (_framesHooked) return;
            UsbCameraService.FrameArrived += OnUsbFrameArrived;
            _framesHooked = true;
        }

        private void UnhookUsbFrames()
        {
            if (!_framesHooked) return;
            try { UsbCameraService.FrameArrived -= OnUsbFrameArrived; } catch { }
            _framesHooked = false;
        }

        /// <summary>
        /// 取流线程出了新帧（在取流线程上回调）。把"跑一轮"排到 UI 线程。
        /// <para>正在算的时候不排——只记一个标记。算完也**不在这里补排**：那一轮返回后让消息队列空一下，
        /// 界面才有机会重绘（原因见 <see cref="RunPass"/> 末尾的注释），下一帧到来时自然开下一轮。</para>
        /// </summary>
        private void OnUsbFrameArrived(object sender, EventArgs e)
        {
            if (!_loopRunning) return;

            if (_passRunning) { _frameDuringPass = true; return; }
            if (_passScheduled) return;

            SchedulePass();
        }

        /// <summary>把"跑一轮"排到 UI 消息队列尾部（UI 线程或取流线程都可以调）。</summary>
        private void SchedulePass()
        {
            if (!_loopRunning || _source != ImageSourceType.UsbCamera) return;
            if (_passScheduled) return;

            Control host = Shared.loglist;
            if (host == null || !host.IsHandleCreated) host = Shared.picbox;
            if (host == null || !host.IsHandleCreated)
            {
                StopContinuous("界面控件不可用");
                return;
            }

            _passScheduled = true;
            try { host.BeginInvoke((Action)RunPass); }
            catch
            {
                _passScheduled = false;
                StopContinuous("界面线程不可用");
            }
        }

        /// <summary>
        /// 跑一轮：取最新帧 → 整条链。必须在 UI 线程执行。
        /// <para><b>为什么"整链跑完了"不用额外机制</b>：<c>TriggerUsbCamera</c> 内部走到
        /// <c>outMat.TransferData(output)</c>，那是**同步递归**下发（STNodeOption 里 foreach 直接调下游
        /// OnDataTransfer，同一条调用栈）。下游每个算子算完又在自己的输出上同步 TransferData，
        /// 所以这一句返回时，不管下游挂了几个算子、连了几层分支，**全部**都算完了。
        /// 这里不需要引用计数、不需要令牌、也不需要知道算子数量——工业上这类"推流式"算子图就是这么做的
        /// （Halcon/VisionPro 的 Execute 同样是同步阻塞返回）。</para>
        /// </summary>
        private void RunPass()
        {
            _passScheduled = false;
            if (!_loopRunning || _source != ImageSourceType.UsbCamera) return;

            // 节点已经从画布上摘掉 / 画布已经销毁：立刻停，别在这里把相机又打开
            if (this.Owner == null || this.Owner.IsDisposed) { StopContinuous("画布已关闭"); return; }

            _passRunning = true;
            _frameDuringPass = false;
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            try
            {
                // 第一轮要负责打开设备、等第一帧（最多 1.5s）；之后帧已经在槽里，直接取
                UsbTake take;
                try { take = TriggerUsbCamera(true, _loopFrames == 0 ? 1500 : 0); }
                catch (Exception ex)
                {
                    Log($"{Title}:自动运行取图异常 {ex.Message}");
                    take = UsbTake.Failed;
                }

                if (take == UsbTake.Failed)
                {
                    // 设备打不开：重试两次（错误路径，等一下不影响什么），还不行就停下来别空转
                    if (++_loopFails >= 3) { StopContinuous("连续取图失败 3 次"); return; }
                    System.Threading.Thread.Sleep(200);
                    SchedulePass();
                    return;
                }

                if (take == UsbTake.NoFrame)
                {
                    // 还没出图（设备刚打开在预热）：继续等；已经在跑就等下一个新帧事件
                    if (_loopFrames == 0) SchedulePass();
                    return;
                }

                _loopFails = 0;
                _loopFrames++;
                _loopLastMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0
                              / System.Diagnostics.Stopwatch.Frequency;

                // 看门狗：整链同步跑在 UI 线程上，万一某个算子卡住/耗时暴涨，
                // 界面已经僵住了，这里再不停就变成"画面冻住、按钮点不动、也不知道为什么"。
                // 首轮跳过：里面含"打开设备 + 等第一帧（最多 1.5s）"，那一截不算链路的锅。
                if (_loopFrames > 1 && _loopLastMs > PassTimeoutMs)
                {
                    StopContinuous(string.Format("单轮耗时 {0:F0} ms 超过 {1:F0} ms，判定为异常并停止",
                        _loopLastMs, PassTimeoutMs));
                    return;
                }

                // 每 30 帧报一次实测帧率：现场看这个数就知道"链跑不跑得动"
                if (_loopFrames - _loopMarkFrames >= 30)
                {
                    double sec = ElapsedSec(_loopMarkTicks);
                    double fps = sec > 0.01 ? (_loopFrames - _loopMarkFrames) / sec : 0;
                    // 掉帧数 > 0 说明算的时候相机还在出新帧：链路跟不上相机，实际帧率已经掉下来了，
                    // 这时要么降分辨率，要么去掉/精简算子，看这个数最直接。
                    Log(string.Format("{0}:自动运行 {1} 帧，实测 {2:F1} fps，本轮整链 {3:F1} ms，算时掉帧 {4}",
                        Title, _loopFrames, fps, _loopLastMs, _behindCount));
                    _loopMarkTicks = System.Diagnostics.Stopwatch.GetTimestamp();
                    _loopMarkFrames = _loopFrames;
                }
            }
            finally
            {
                _passRunning = false;
            }

            // 算的时候相机又来了新帧（链比相机慢）：这一轮到此结束，**不在这里立刻排下一轮**。
            //
            // 为什么不能"立刻补一轮"：BeginInvoke 排进去以后，消息队列上就永远挂着一个待执行回调，
            // 而 WM_PAINT / WM_TIMER 是 GetMessage 在"队列空"时才合成的——队列一直不空，界面就完全不重绘、
            // 定时器一次都不触发。实测过：整链 100ms（比 30fps 的帧间隔长）时，界面 15 秒内零重绘、
            // 300ms 的定时器零触发，现场表现就是"画面冻住、按钮点了没反应"。
            // 原来写的 Sleep(6) 也没用：睡眠期间 UI 线程被占着不处理消息，醒来又马上排下一轮，队列照样不空。
            //
            // 现在的做法：这一轮直接返回，队列空下来 → 界面正常重绘 → 相机下一帧（≤1 个帧周期）到来时
            // OnUsbFrameArrived 再排一轮，而且拿到的是**最新**帧。正好就是
            // "没跑完帧就来了就覆盖"的语义；链越快空档越小，链慢时自动降帧率、不拖死界面。
            if (_frameDuringPass) _behindCount++;
        }

        #endregion

        #region 输出区域（左下角✎绘制正矩形）

        /// <summary>
        /// ✎ 按钮点击事件：打开 ShapeView 绘制一个正矩形作为输出区域（只能选矩形，不能旋转）。
        /// <para>
        /// · 画好点 Enter：result 图、往下游传的图都只保留矩形区域的内容；<br/>
        /// · 点 Clear 再 Enter：清除区域，恢复整张图输出。
        /// </para>
        /// </summary>
        void ctrl_MouseClickSelectRect(object sender, MouseEventArgs e)
        {
            // 取一张图给 ShapeView 画：优先当前帧；还没有图就看看主界面图像框里有没有
            Mat src = (_frameMat != null && !_frameMat.IsDisposed && !_frameMat.Empty()) ? _frameMat : null;
            if (src == null && Shared.picbox != null && Shared.picbox.Image != null)
            {
                try
                {
                    src = _tmpMat = OpenCvSharp.Extensions.BitmapConverter.ToMat(Shared.picbox.Image as Bitmap);
                }
                catch { src = null; }
            }
            if (src == null || src.Empty())
            {
                Log($"{Title}:请先获取图片（选图片文件或先取一帧），再绘制区域");
                return;
            }

            // 预填区域：没设置过就给图像中心 1/2 大小的框，否则回显已保存的区域
            if (_RoiW <= 0 || _RoiH <= 0)
            {
                ViewShared.rectdata = new ShapeView.Rect(
                    src.Width / 4, src.Height / 4,
                    Math.Max(1, src.Width / 2), Math.Max(1, src.Height / 2));
            }
            else
            {
                ViewShared.rectdata = new ShapeView.Rect(_RoiX, _RoiY, _RoiW, _RoiH);
            }

            // 打开 ShapeView 窗口让用户绘制正矩形（模态，关闭即返回）
            Image img = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(src);
            try
            {
                ViewShared.CreateShape(ShapeView.Shapes.Rect, img);
            }
            finally
            {
                img.Dispose();
                if (_tmpMat != null) { try { _tmpMat.Dispose(); } catch { } _tmpMat = null; }
            }

            // 用户在 ShapeView 里点了 Clear：rect 被置 null，清除区域回到整图
            if (ViewShared.rect == null)
            {
                _RoiX = _RoiY = _RoiW = _RoiH = 0;
                Shared.nodeGrad?.Refresh();
                this.Invalidate();
                Log($"{Title}:输出区域已清除，使用整张图片");
            }
            else
            {
                // Enter 保存后的矩形参数（图像坐标，左上角 + 宽高）
                var r = ViewShared.rectdata;
                _RoiX = r.StartX;
                _RoiY = r.StartY;
                _RoiW = r.Width;
                _RoiH = r.Height;
                Shared.nodeGrad?.Refresh();
                this.Invalidate();
                Log($"{Title}:输出区域已设置 ({_RoiX},{_RoiY}) {_RoiW}x{_RoiH}" +
                    (_openRoi ? "" : "；但「开启局部区域」当前为否，输出仍是整图"));
            }

            // 已经有图：立即按新区域重新输出一次，不用再点 Test
            RefreshOutput();
        }

        /// <summary>是否真的按区域裁剪：开关打开、并且 ✎ 确实画过矩形，两个条件都满足才裁。</summary>
        private bool HasRoi { get { return _openRoi && _RoiW > 0 && _RoiH > 0; } }

        /// <summary>已经有图时按当前区域/开关重新输出一次（改了属性不用再点 Test）。</summary>
        private void RefreshOutput()
        {
            if (_frameMat == null || _frameMat.IsDisposed || _frameMat.Empty()) return;
            if (_source == ImageSourceType.LocalFile) TriggerLocalFile();
            else onTransferData();
        }

        /// <summary>
        /// 取当前帧在输出区域内的 ROI 视图（共享内存，不拷贝）。
        /// 没有区域 / 区域越界时返回 null，调用方按整图处理。
        /// </summary>
        private Mat GetRoiMat()
        {
            if (!HasRoi) return null;
            if (_frameMat == null || _frameMat.IsDisposed || _frameMat.Empty()) return null;

            // 区域可能超出当前图（比如换了分辨率）：钳制到图内
            int w = Math.Min(_RoiW, _frameMat.Width);
            int h = Math.Min(_RoiH, _frameMat.Height);
            if (w <= 0 || h <= 0) return null;
            int x = Math.Max(0, Math.Min(_RoiX, _frameMat.Width - w));
            int y = Math.Max(0, Math.Min(_RoiY, _frameMat.Height - h));
            return new Mat(_frameMat, new OpenCvSharp.Rect(x, y, w, h));
        }

        /// <summary>
        /// 把当前帧输出到下游并刷新主界面显示（右上角图像框 + 右下角 result 窗口）。
        /// <para>
        /// · 输出图（往下游传 / Shared.ImgScr）：有 ROI 先截取矩形区域，然后通道数 &gt; 1 一律转灰度再传；<br/>
        /// · 结果图（Shared.mResultMat）：跟随 ROI 裁剪；灰度图会先转成 3 通道彩色画布，方便下游画彩色结果框。
        /// </para>
        /// </summary>
        private void OutputCurrent(bool show = true)
        {
            // 先清零：这一帧没出图时（下面提前 return），日志里不该显示上一次的旧耗时
            LastPrepMs = LastDownMs = LastTotalMs = 0;

            if (_frameMat == null || _frameMat.IsDisposed || _frameMat.Empty()) return;

            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();

            PrepareResult();

            // 输出图：ROI 裁剪 + 彩色转灰度
            Mat output = BuildOutputMat();

            long t1 = System.Diagnostics.Stopwatch.GetTimestamp();

            Shared.ImgScr = output;
            Shared.mResultMat = _resultMat;

            if (outMat != null)
                outMat.TransferData(output);   // 同步触发下游整条算子链（模板匹配等）

            long t2 = System.Diagnostics.Stopwatch.GetTimestamp();

            double f = 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            LastPrepMs = (t1 - t0) * f;
            LastDownMs = (t2 - t1) * f;
            LastTotalMs = (t2 - t0) * f;

            if (show)
                // owner 固定标识：与下游算子（owner=节点 Title）不同源，
                // 两者的提交在结果图目标上累积保留——图像源交底图，算子交各自的框
                DisplayScheduler.SubmitResult(_resultMat, null, "__src__");   // 只登记，转图在后台线程（不进 Test 秒表）
        }

        /// <summary>
        /// 生成往下游传递的输出图：有 ROI 先截取，然后通道数大于 1 就转灰度。
        /// 返回值由本节点持有（缓冲复用），调用方不要释放，下一帧自动替换。
        /// </summary>
        private Mat BuildOutputMat()
        {
            // 上一帧的 ROI 视图换新的，先释放旧的（_outMat 是复用缓冲，不能释放）
            if (_outRoi != null) { try { _outRoi.Dispose(); } catch { } _outRoi = null; }

            Mat roi = GetRoiMat();          // 无区域时返回 null
            Mat src = roi ?? _frameMat;

            try
            {
                // 已经是灰度：无区域时直接用 _frameMat；有区域时返回 ROI 视图（所有权转给 _outRoi）
                if (src.Channels() == 1)
                {
                    if (roi == null) return _frameMat;
                    _outRoi = roi;
                    roi = null;             // 已转移所有权，finally 里不能再释放
                    return _outRoi;
                }

                // 彩色图（3/4 通道）：转灰度，写进复用缓冲
                bool reusable = _outMat != null && !_outMat.IsDisposed &&
                                _outMat.Width == src.Width && _outMat.Height == src.Height;

                if (!reusable)
                {
                    if (_outMat != null) { try { _outMat.Dispose(); } catch { } }
                    _outMat = new Mat(src.Height, src.Width, MatType.CV_8UC1);
                }

                CvtToGray(src, _outMat);
                return _outMat;
            }
            finally
            {
                if (roi != null) { try { roi.Dispose(); } catch { } }
            }
        }

        /// <summary>转灰度：按通道数选转换码（4 通道带透明通道的也能转）。</summary>
        private static void CvtToGray(Mat src, Mat dst)
        {
            int ch = src.Channels();
            if (ch >= 4) Cv2.CvtColor(src, dst, ColorConversionCodes.BGRA2GRAY);
            else if (ch == 3) Cv2.CvtColor(src, dst, ColorConversionCodes.BGR2GRAY);
            else if (ch == 2) Cv2.ExtractChannel(src, dst, 0);   // 灰度+Alpha：取灰度，别用 BGR565（那是 16 位格式）
            else Cv2.CvtColor(src, dst, ColorConversionCodes.BGR2GRAY);
        }

        #endregion

        #region 相机图片来源

        private void TriggerCamera()
        {
            if (!HikCameraService.IsOpen)
            {
                Log($"{Title}:相机未连接，请先在“相机设置”里打开设备");
                return;
            }

            // 软触发：发一条软触发命令，等这一帧拍回来再投递 + 显示
            if (HikCameraService.Mode == TriggerMode.SoftTrigger)
            {
                HikCameraService.RequestDisplayNextFrame();

                string error;
                if (!HikCameraService.SendSoftTrigger(out error) && !string.IsNullOrEmpty(error))
                    Log($"{Title}:{error}");
                return;
            }

            // 硬触发 / 连续采集：直接用"最新那一帧"
            if (HikCameraService.HasImage)
            {
                Bitmap bitmap = HikCameraService.GetLastBitmap();
                if (bitmap != null)
                {
                    ProcessBitmap(bitmap, true);
                    return;
                }
            }

            // 还没有图（例如硬触发模式下在等外部信号）：等下一帧来了再显示
            HikCameraService.RequestDisplayNextFrame();
            Log($"{Title}:等待相机出图…（硬触发模式下请给外部触发信号）");
        }

        /// <summary>
        /// 相机回调（在取流线程上）。这里必须马上把图像拷出来：
        /// 控制器在下一次取到帧时会释放上一帧，晚一步数据就没了。
        /// </summary>
        private void OnCameraFrame(object sender, CameraFrame frame)
        {
            if (frame == null) return;
            if (this.Owner == null) return;
            if (_source != ImageSourceType.Camera) return;
            if (_busy) return;                        // 上一帧还没算完，整帧丢掉（显示请求会留到下一帧）

            // 有没有"要把这一帧贴到主界面"的请求（工具栏 Test 挂上的）
            long token = HikCameraService.DisplayRequestToken;
            bool wantShow = token != 0 && token != _lastShownToken;

            Bitmap bitmap;
            try { bitmap = frame.ToBitmap(); }
            catch { return; }                         // 个别像素格式转换失败时不影响取流，显示请求留给下一帧

            if (wantShow) _lastShownToken = token;    // 记下这条请求已认领

            lock (_sync)
            {
                if (_pending != null) { try { _pending.Dispose(); } catch { } }
                _pending = bitmap;
                _pendingShow |= wantShow;

                if (_posted) return;                  // 已有一次投递在路上，它会取走最新帧
                _posted = true;
            }

            try
            {
                this.BeginInvoke((Action)Deliver);
            }
            catch (Exception ex)
            {
                lock (_sync) { _posted = false; }
                Log($"{Title}:投递调度失败 {ex.Message}");
            }
        }

        /// <summary>在 UI 线程把最新一帧往下游投递。</summary>
        private void Deliver()
        {
            Bitmap bitmap;
            bool show;
            lock (_sync)
            {
                bitmap = _pending;
                _pending = null;
                show = _pendingShow;
                _pendingShow = false;
                _posted = false;
            }
            if (bitmap == null) return;

            ProcessBitmap(bitmap, show);
        }

        #endregion

        #region USB 图片来源

        /// <summary>USB 单次取图的结果：区分"没来新帧"（连续模式继续轮询）和"真出错"。</summary>
        private enum UsbTake { Ok, NoFrame, Failed }

        /// <summary>
        /// 触发一次：向取流服务要"当前最新帧" → 交给公共处理（输出 + 显示）。
        /// <para>取流线程一直在抓，所以这里拿到的永远是此刻的画面，不用等下一个帧周期；
        /// 设备第一次取图时才打开，之后常驻，所以第二次以后基本没有打开开销。</para>
        /// <para><paramref name="quiet"/> = true 时不打"拍照 W x H"（连续模式每帧都打会把日志刷爆）。</para>
        /// <para><paramref name="waitMs"/> = 没有就绪帧时最多等多久。连续模式给个小值，让等待切成小片，
        /// 中间能把 UI 线程让出去（不然 5MP/10fps 相机一次要按住界面 100ms）。</para>
        /// </summary>
        private UsbTake TriggerUsbCamera(bool quiet = false, int waitMs = 1500)
        {
            if (this.Owner == null) return UsbTake.Failed;

            string error;
            Mat frame = UsbCameraService.TakeLatest(_usbIndex, _usbRes, waitMs, out error);

            if (frame == null)
            {
                if (!string.IsNullOrEmpty(error))
                {
                    Log($"{Title}:{error}");
                    return UsbTake.Failed;
                }
                return UsbTake.NoFrame;      // 设备好的，只是这段时间没来新帧
            }

            if (frame.IsDisposed || frame.Empty())
            {
                UsbCameraService.Return(frame);   // 借来的缓冲必须还池，不能 Dispose
                return UsbTake.NoFrame;
            }

            int w = frame.Width;
            int h = frame.Height;

            // ProcessMat 内部会把像素拷进本节点的常驻缓冲，然后把这块借来的缓冲还回池里
            ProcessMat(frame, true, true);
            if (!quiet)
                Log(string.Format("{0}:USB相机{1} 拍照 {2} x {3}", Title, _usbIndex, w, h));
            return UsbTake.Ok;
        }

        /// <summary>USB 相机序号 / 分辨率被改动：先停循环、关掉设备，下次「开始」按新设置重开。</summary>
        private void OnUsbSettingChanged()
        {
            if (_loading) return;   // 从画布还原时不刷日志、不重复关设备

            // 设备马上要重开，循环再跑只会连刷失败
            bool wasRunning = _loopRunning;
            StopContinuous("相机设置已改变");
            UsbCameraService.Close();
            Log(string.Format("{0}:USB相机设置已改为 相机{1} / {2}{3}",
                Title, _usbIndex, UsbCameraService.ResolutionNames[_usbRes],
                wasRunning ? "（自动运行已停止，请点工具栏「开始」重新开始）" : ""));
            Shared.nodeGrad?.Refresh();
        }

        #endregion

        #region 本地图片来源

        /// <summary>读取 FileName 指向的图片文件，转成 Mat 后投递 + 显示。</summary>
        private void LoadLocalFile()
        {
            if (string.IsNullOrEmpty(_fileName)) return;
            if (!File.Exists(_fileName))
            {
                Log($"{Title}:找不到图片文件 {_fileName}");
                return;
            }

            try
            {
                Mat mat = LoadImageFile(_fileName);
                if (mat == null || mat.Empty())
                {
                    if (mat != null) { try { mat.Dispose(); } catch { } }
                    Log($"{Title}:图片读取失败 {Path.GetFileName(_fileName)}");
                    return;
                }

                DisposeBuffers();
                _frameMat = mat;

                // 有输出区域时：result 图 / 下游图都只取矩形区域
                OutputCurrent();
                Log($"{Title}:已加载 {Path.GetFileName(_fileName)} ({_frameMat.Width} x {_frameMat.Height}, {_frameMat.Channels()} 通道)");
            }
            catch (Exception ex)
            {
                Log($"{Title}:加载图片失败 {ex.Message}");
            }
        }

        /// <summary>
        /// 读图片文件，按**原始通道数**返回（单通道的工业图保持单通道）。
        /// <para>
        /// 原来用 <c>new Mat(path)</c>，它默认按 IMREAD_COLOR 解码：黑白相机存出来的 BMP/JPG
        /// 会被强行扩成 3 通道，代价是
        /// ① 内存 ×3（5MP 从 5MB 变 15MB）；
        /// ② 下游要的是灰度图，于是每帧还得 BGR2GRAY 转回来（5MP 约 1.3ms，纯浪费）。
        /// </para>
        /// <para>
        /// 非 8 位深度（16U / 32F 等）仍走原来的 IMREAD_COLOR 路径，保证与改造前逐像素一致——
        /// 这类图的位深语义各不相同，不该由图像源擅自改。
        /// </para>
        /// </summary>
        private static Mat LoadImageFile(string path)
        {
            Mat m = Cv2.ImRead(path, ImreadModes.Unchanged);
            if (m == null || m.Empty()) return m;

            try
            {
                if (m.Depth() != MatType.CV_8U)
                {
                    // 非 8 位：退回原来的解码方式（IMREAD_COLOR），行为不变
                    m.Dispose();
                    return Cv2.ImRead(path, ImreadModes.Color);
                }

                if (m.Channels() == 4)
                {
                    // 带透明通道的 PNG：丢掉 alpha，变成 3 通道（下游/画布都不需要 alpha）
                    var bgr = new Mat();
                    Cv2.CvtColor(m, bgr, ColorConversionCodes.BGRA2BGR);
                    m.Dispose();
                    return bgr;
                }

                if (m.Channels() == 2)
                {
                    // 灰度 + alpha：只取灰度
                    var g = new Mat();
                    Cv2.ExtractChannel(m, g, 0);
                    m.Dispose();
                    return g;
                }

                return m;   // 1 通道或 3 通道，原样用
            }
            catch
            {
                try { m.Dispose(); } catch { }
                return Cv2.ImRead(path, ImreadModes.Color);   // 兜底：出错就走老路
            }
        }

        /// <summary>本地图片模式下走一次：重新输出 + 显示当前这张图。</summary>
        private void TriggerLocalFile()
        {
            // 还没有图：先看看主界面图像框里有没有现成的图，有就拿来用（和原来的 LoadImage 行为一致）
            if (_frameMat == null || _frameMat.IsDisposed || _frameMat.Empty())
            {
                Bitmap cur = Shared.picbox == null ? null : Shared.picbox.Image as Bitmap;
                if (cur != null)
                {
                    DisposeBuffers();
                    _frameMat = OpenCvSharp.Extensions.BitmapConverter.ToMat(cur);
                }
            }

            if (_frameMat == null || _frameMat.IsDisposed || _frameMat.Empty())
            {
                Log($"{Title}:还没有图片，请先在属性面板“图片文件”里选一张");
                return;
            }

            // 有输出区域时：result 图 / 下游图都只取矩形区域
            OutputCurrent();
            Log($"{Title}:{_frameMat.Width} x {_frameMat.Height}");
        }

        #endregion

        #region 公共处理

        /// <summary>
        /// 把一帧位图转成 Mat、往下游投递；<paramref name="show"/> 为真时再显示到主界面。
        /// </summary>
        private void ProcessBitmap(Bitmap bitmap, bool show)
        {
            _busy = true;
            try
            {
                ConvertToMat(bitmap);

                // 把当前图放进全局，供下游绘制结果使用。
                // 注意：这里的 Mat 由本节点持有并复用，绝不能在这里释放，否则下游就是野指针。
                // 设置了输出区域时，全局图/下游图/result 图都只取矩形区域。
                OutputCurrent(show);
            }
            catch (Exception ex)
            {
                Log($"{Title}:取图失败 {ex.Message}");
            }
            finally
            {
                _busy = false;
                try { bitmap.Dispose(); } catch { }
            }
        }

        /// <summary>
        /// 直接把一个 Mat 当作当前帧投递（USB 相机的单帧走这条路，省掉一次 Bitmap 往返）。
        /// <para><paramref name="frame"/> 的生命周期由本方法收尾：<paramref name="pooled"/> 为 false 时
        /// 直接 Dispose；为 true 时说明它是 <see cref="UsbCameraService"/> 帧池借出来的，要还回池里
        /// （<b>不能</b> Dispose，否则池会越来越少）。像素已经拷进本节点的常驻缓冲，所以拷完就能还。</para>
        /// </summary>
        private void ProcessMat(Mat frame, bool show, bool pooled = false)
        {
            _busy = true;
            try
            {
                bool reusable = _frameMat != null && !_frameMat.IsDisposed &&
                                _frameMat.Width == frame.Width &&
                                _frameMat.Height == frame.Height &&
                                _frameMat.Type() == frame.Type();

                if (reusable)
                {
                    frame.CopyTo(_frameMat);
                }
                else
                {
                    DisposeBuffers();
                    _frameMat = frame.Clone();
                    _resultMat = new Mat();
                    // 干净底图不需要预建缓冲：PrepareResult 里它只是 _frameMat 的别名
                }

                OutputCurrent(show);
            }
            catch (Exception ex)
            {
                Log($"{Title}:取图失败 {ex.Message}");
            }
            finally
            {
                _busy = false;
                if (pooled) UsbCameraService.Return(frame);
                else { try { frame.Dispose(); } catch { } }
            }
        }

        /// <summary>Bitmap → Mat，能复用就复用，尺寸变了才重建缓冲。</summary>
        private void ConvertToMat(Bitmap bitmap)
        {
            bool reusable = _frameMat != null && !_frameMat.IsDisposed &&
                            _frameMat.Width == bitmap.Width && _frameMat.Height == bitmap.Height;

            if (reusable)
            {
                try
                {
                    OpenCvSharp.Extensions.BitmapConverter.ToMat(bitmap, _frameMat);
                    return;
                }
                catch
                {
                    // 像素格式变了之类，退回重建
                }
            }

            DisposeBuffers();
            _frameMat = OpenCvSharp.Extensions.BitmapConverter.ToMat(bitmap);
            _resultMat = new Mat();
        }

        /// <summary>
        /// 准备两张图，每帧只做**必要**的整幅运算（5MP 上每一遍都是 1~3ms，省一遍就快一遍）：
        /// <list type="number">
        /// <item><b>结果画布</b> <see cref="_resultMat"/>：跟随 ROI；灰度源转 3 通道（节点要往上画彩色框）。
        ///   节点会在上面画东西，所以<b>每帧必须无条件重写</b>（跳过就会留下上一帧的框）。</item>
        /// <item><b>干净底图</b> <see cref="Shared.mResultClean"/>：供节点小窗克隆。
        ///   <b>直接别名到源图</b>，零拷贝——源图（_frameMat / 它的 ROI 视图）本身从不被绘制，天然干净。
        ///   原来这里每帧整幅拷一份（5MP 三通道 2.9ms），纯属把同一份像素搬两遍。</item>
        /// </list>
        /// <para>注意：干净底图不再强制转 3 通道。灰度源就暴露灰度图，由
        /// <see cref="Shared.NewNodeCanvas"/> 在克隆时转彩色——一次转换（1.5ms）比"源头多拷一份整幅
        /// + 小窗再克隆整幅（8ms 级分配）"便宜得多。</para>
        /// </summary>
        private void PrepareResult()
        {
            if (_frameMat == null || _frameMat.IsDisposed) return;

            Mat roi = GetRoiMat();          // 无区域时返回 null
            bool keepRoi = false;           // 别名占用了这个视图头，就不能在 finally 里释放
            try
            {
                Mat src = roi ?? _frameMat;
                bool srcGray = src.Channels() == 1;            // 灰度图 → 画布要转 3 通道彩色
                int needCh = srcGray ? 3 : src.Channels();

                bool reusable = _resultMat != null && !_resultMat.IsDisposed &&
                                _resultMat.Width == src.Width &&
                                _resultMat.Height == src.Height &&
                                _resultMat.Channels() == needCh &&
                                _resultMat.Depth() == src.Depth();

                if (!reusable)
                {
                    if (_resultMat != null) { try { _resultMat.Dispose(); } catch { } }
                    _resultMat = null;
                }

                if (srcGray)
                {
                    // 灰度源：画布必须是 3 通道（下游要往上画彩色框）。
                    // 这里是**一次 GRAY2BGR 直接落到画布**（5MP 约 0.8ms），
                    // 不是"先转成彩色、再 CopyTo 一份到画布"——后者白搭一次 15MB 拷贝（约 2ms）。
                    if (_resultMat == null) _resultMat = new Mat();
                    Cv2.CvtColor(src, _resultMat, ColorConversionCodes.GRAY2BGR);
                }
                else if (_resultMat == null)
                {
                    _resultMat = new Mat(src.Size(), src.Type());
                    CopyToFast(src, _resultMat);
                }
                else
                {
                    try { CopyToFast(src, _resultMat); }
                    catch
                    {
                        // 拷贝失败（极端情况：类型/尺寸在途中变了）：重建画布重试一次
                        if (_resultMat != null) { try { _resultMat.Dispose(); } catch { } }
                        _resultMat = new Mat(src.Size(), src.Type());
                        src.CopyTo(_resultMat);
                    }
                }

                // ---- 干净底图：别名，零拷贝 ----
                // 有 ROI 时 src 是新申请的视图头，别名要把它留下；整图时别名就是 _frameMat，不用额外持有。
                if (_resultCleanView != null) { try { _resultCleanView.Dispose(); } catch { } _resultCleanView = null; }
                _resultClean = src;
                if (!ReferenceEquals(src, _frameMat))
                {
                    _resultCleanView = roi;   // 视图头的所有权交给本节点（下一帧替换时释放）
                    keepRoi = true;
                }
                Shared.mResultClean = _resultClean;
            }
            finally
            {
                if (roi != null && !keepRoi) { try { roi.Dispose(); } catch { } }
            }
        }

        /// <summary>
        /// 结果画布拷贝（把源图那一片搬进结果画布）。分两条快路径：
        /// <para><b>路径 1 · 整幅连续大图 → 整块拆 2 段并行</b><br/>
        /// <c>Mat.CopyTo</c> 对同类型同尺寸的连续 Mat 走的是**单线程 memcpy**，一个核打不满内存带宽——
        /// 5MP 三通道 28.6MB（读 14.3 + 写 14.3）实测 1.46ms ≈ 19.6GB/s，而双通道 DDR 上限在 40GB/s 左右。
        /// 拆成 2 段并行就能摸到上限：同一张图 **0.70ms（2.1 倍）**。再往上加 4/8 段没有额外收益（0.76/0.84ms），
        /// 所以固定 2 段。</para>
        /// <para><b>路径 2 · ROI 视图（不连续）→ 按行切段并行</b><br/>
        /// 拉了 ROI 之后源是 <c>_frameMat</c> 的视图，行跨距（Step）大于行字节数，按字节偏移整块搬会串行到隔壁行上去，
        /// 所以只能按行搬。OpenCV 单线程按行搬 13MB 的 ROI 要 1.77ms；按行切 16 段并行 **1.39ms**，
        /// 3.6MB 的半幅 ROI 更明显：0.104 → 0.034ms。段数取核数（上限 16），低核工控机仍按核数摊。</para>
        /// <para><b>回退</b>：小于 1MB 的图、单核、形状/类型对不上、指针异常，一律原样 <c>CopyTo</c>——
        /// 这个尺寸下并行的调度开销会把收益全吃掉（实测 1.2MP 连续图 2 段并行 0.125ms，反而比单线程 0.084ms 慢）。
        /// 灰度源的 GRAY2BGR 不在这里：<c>Cv2.CvtColor</c> 内部已按核数并行，5MP 只要 0.52ms，
        /// 自己再切块反而变慢（实测 0.77ms，过度订阅）。</para>
        /// </summary>
        private static unsafe void CopyToFast(Mat src, Mat dst)
        {
            if (src == null || dst == null || src.IsDisposed || dst.IsDisposed) return;

            long bytes = (long)src.Total() * src.ElemSize();

            if (bytes < 1L * 1024 * 1024
                || Environment.ProcessorCount < 2
                || src.Rows != dst.Rows || src.Cols != dst.Cols || src.Type() != dst.Type())
            {
                src.CopyTo(dst);
                return;
            }

            long spAddr = (long)(IntPtr)src.DataPointer;
            long dpAddr = (long)(IntPtr)dst.DataPointer;
            if (spAddr == 0 || dpAddr == 0) { src.CopyTo(dst); return; }

            // 路径 1：两边都连续 + 大图 -> 整块拆 2 段
            if (src.IsContinuous() && dst.IsContinuous())
            {
                if (bytes >= 8L * 1024 * 1024)
                {
                    long half = (bytes + 1) / 2;
                    Parallel.For(0, 2, k =>
                    {
                        long off = k * half;
                        if (off >= bytes) return;
                        CopyBlock(spAddr, dpAddr, off, Math.Min(half, bytes - off));
                    });
                    return;
                }
                src.CopyTo(dst);
                return;
            }

            // 路径 2：ROI 视图之类不连续的源 -> 按行切段
            int rows = src.Rows;
            int n = Environment.ProcessorCount;
            if (n > 16) n = 16;
            if (n > rows) n = rows;
            if (n < 2) { src.CopyTo(dst); return; }

            long ss = src.Step();
            long ds = dst.Step();
            long rowBytes = (long)src.Cols * src.ElemSize();
            int band = (rows + n - 1) / n;

            Parallel.For(0, n, k =>
            {
                int y0 = k * band;
                int y1 = Math.Min(rows, y0 + band);
                CopyRows(spAddr, dpAddr, ss, ds, rowBytes, y0, y1);
            });
        }

        /// <summary>整块搬一段（连续内存）。</summary>
        private static unsafe void CopyBlock(long spAddr, long dpAddr, long off, long len)
        {
            Buffer.MemoryCopy((byte*)(spAddr + off), (byte*)(dpAddr + off), len, len);
        }

        /// <summary>按行搬 [y0, y1) 这几行（源/目标各自的行跨距可以不同）。</summary>
        private static unsafe void CopyRows(long spAddr, long dpAddr, long ss, long ds, long rowBytes, int y0, int y1)
        {
            for (int y = y0; y < y1; y++)
                Buffer.MemoryCopy((byte*)(spAddr + y * ss), (byte*)(dpAddr + y * ds), rowBytes, rowBytes);
        }

        private void ClearPending()
        {
            lock (_sync)
            {
                if (_pending != null) { try { _pending.Dispose(); } catch { } _pending = null; }
                _pendingShow = false;
                _posted = false;
            }
            _busy = false;
        }

        private void DisposeBuffers()
        {
            // ImgScr 只由本节点赋值：可能是 _frameMat、_frameMat 的 ROI 视图或转灰度后的 _outMat，
            // 引用相等判断不到就统一清掉，避免留下指向已释放内存的全局引用
            Shared.ImgScr = null;
            if (ReferenceEquals(Shared.mResultMat, _resultMat)) Shared.mResultMat = null;
            // 干净底图是 _frameMat / ROI 视图的别名，随下面一起失效
            Shared.mResultClean = null;

            if (_frameMat != null) { try { _frameMat.Dispose(); } catch { } _frameMat = null; }
            if (_resultMat != null) { try { _resultMat.Dispose(); } catch { } _resultMat = null; }
            // 别名本身（_resultClean）不拥有内存，只有 ROI 视图头需要释放
            if (_resultCleanView != null) { try { _resultCleanView.Dispose(); } catch { } _resultCleanView = null; }
            _resultClean = null;
            if (_outMat != null) { try { _outMat.Dispose(); } catch { } _outMat = null; }
            if (_outRoi != null) { try { _outRoi.Dispose(); } catch { } _outRoi = null; }
        }

        #endregion

        private static void Log(string message)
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
    }
}
