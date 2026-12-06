using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Vision_Discovery.Camera
{
    /// <summary>
    /// USB 相机（UVC / 电脑摄像头）取图服务：用 OpenCV <see cref="VideoCapture"/> 打开本地相机，
    /// 由<b>后台取流线程</b>持续抓帧，对外只提供"当前最新一帧"。
    /// <para>
    /// <b>为什么必须后台取流</b>：UVC 驱动是"一直往主机送帧"的。老做法是点一次取一次
    /// （<c>Grab()</c> 一次 + <c>Retrieve()</c>），拿到的是<b>队首</b>那一帧——也就是几百毫秒前
    /// 已经在驱动/后端缓冲里排队的旧画面。静态工件上看不出来，产线上工件一动就全错。
    /// 现在改成后台线程持续 Grab+Retrieve，只把最新一帧留在槽里，旧的全部丢弃，
    /// 于是<b>任何一次触发拿到的都是此刻的画面</b>，而且几乎零等待（不用等下一个帧周期）。
    /// </para>
    /// <para>
    /// <b>缓冲池</b>：后台线程写帧、调用方读帧不能共用同一块内存，所以池里固定
    /// <see cref="PoolSize"/> 块（1080p 三通道约 18MB，5MP 约 45MB）。借用方
    /// （<see cref="TakeLatest"/>）拿到后<b>必须</b> <see cref="Return"/>，否则池被占满后
    /// 取流线程会主动丢帧（丢帧不影响"最新"语义，只是白抓）。
    /// </para>
    /// <para>
    /// · 设备<b>懒打开 + 常驻</b>：第一次取图才打开，之后一直开着（每次重开要 ~0.3~1s）；<br/>
    /// · 切换来源 / 节点被移除 / 程序退出时自动 <see cref="Close"/>，把设备还给系统；<br/>
    /// · 换了相机序号或分辨率会关掉重开，不做"在线切换"（UVC 驱动对运行中改格式支持很差）。
    /// </para>
    /// </summary>
    public static class UsbCameraService
    {
        /// <summary>可选分辨率名称（第 0 项"默认"= 不指定，用相机自己的当前值）。</summary>
        public static readonly string[] ResolutionNames =
        {
            "默认", "640x480", "1280x720", "1920x1080", "2560x1440", "2592x1944", "3840x2160"
        };

        /// <summary>与 <see cref="ResolutionNames"/> 一一对应的宽高，0 表示不设置。</summary>
        private static readonly int[,] ResolutionSizes =
        {
            { 0, 0 }, { 640, 480 }, { 1280, 720 }, { 1920, 1080 },
            { 2560, 1440 }, { 2592, 1944 }, { 3840, 2160 }
        };

        /// <summary>可选相机序号（绝大多数电脑最多两个 UVC 设备：0 = 内置/第一个，1 = 第二个）。</summary>
        public static readonly int[] CameraIndexes = { 0, 1 };

        /// <summary>打开后先丢掉这么多帧：UVC 前几帧经常是黑的/曝光的，不能拿去算。</summary>
        private const int WarmupFrames = 6;

        /// <summary>预热最多占用这么久（暗光下自动曝光会把单帧拖到几百毫秒，不能死等）。</summary>
        private const int WarmupBudgetMs = 800;

        /// <summary>帧缓冲池深度：后台写一块、槽里留一块、调用方借走一块，三块互不打架。</summary>
        private const int PoolSize = 3;

        /// <summary>打开设备后最多等多久出第一帧（曝光没收敛时可能慢）。</summary>
        private const int FirstFrameTimeoutMs = 1500;

        /// <summary>关闭时等取流线程退出的上限（正常情况下它最多阻塞一个帧周期）。</summary>
        private const int HarvestJoinMs = 1500;

        /// <summary>打开 / 关闭 / 取帧 串行化。**绝不能**在持有它的时候等取流线程退出（会互等）。</summary>
        private static readonly object _stateLock = new object();

        /// <summary>帧池锁：只保护 <see cref="_latest"/> / <see cref="_free"/> / <see cref="_bufCount"/>。</summary>
        private static readonly object _frameLock = new object();

        private static VideoCapture _cap;
        private static int _index = -1;        // 当前打开的相机序号
        private static int _resIndex = -1;     // 当前打开用的分辨率档位
        private static int _actualW;
        private static int _actualH;

        private static Thread _harvest;        // 后台取流线程
        private static volatile bool _harvestRun;
        private static bool _closed = true;    // 帧池是否处于"已关闭"状态（借出的缓冲归还时直接释放）
        private static Mat _latest;            // 最新一帧（未被取走）；旧帧在这里被直接覆盖
        private static readonly Stack<Mat> _free = new Stack<Mat>();   // 空闲缓冲
        private static int _bufCount;          // 已分配缓冲总数（含借出 / 在槽 / 空闲）
        private static long _serial;           // 取流线程已产出的帧序号（诊断用）
        private static long _dropped;          // 因池被占满而主动丢掉的帧数（诊断用）

        /// <summary>取流线程退出时如果关闭方已经等了 1.5s 还没等到它（设备失联卡在 Grab 里），
        /// 这个字段会接住 VideoCapture，由线程自己在退出前释放——绝不能在别的线程上硬释放。</summary>
        private static VideoCapture _orphanCap;

        /// <summary>设备是否已打开。</summary>
        public static bool IsOpen
        {
            get { lock (_stateLock) return IsOpenInternal; }
        }

        /// <summary>当前打开的相机序号（未打开返回 -1）。</summary>
        public static int CameraIndex
        {
            get { lock (_stateLock) return IsOpenInternal ? _index : -1; }
        }

        private static bool IsOpenInternal { get { return _cap != null && _cap.IsOpened(); } }

        /// <summary>属性面板"状态"里显示的文字。</summary>
        public static string StatusText
        {
            get
            {
                lock (_stateLock)
                {
                    if (!IsOpenInternal) return "USB相机未打开（点 Test 取图时自动打开）";
                    return string.Format("USB相机{0} {1}x{2}", _index, _actualW, _actualH);
                }
            }
        }

        /// <summary>取流线程累计产出的帧数（诊断：判断相机到底有没有在出图）。</summary>
        public static long FrameSerial { get { lock (_frameLock) return _serial; } }

        /// <summary>
        /// 取流线程产出一帧、并且这一帧放进了"最新帧"槽时触发（<b>在取流线程上</b>）。
        /// <para>连续模式靠它驱动：来一帧跑一轮，两轮之间消息队列是空的，界面才能重绘。
        /// 处理期间来的帧会把槽里上一帧覆盖掉，事件照样触发——但消费方只用最新那帧，所以不会积压。</para>
        /// <para>事件在自己线程上跑，处理要极快（这里只做一个 BeginInvoke 投递）。</para>
        /// </summary>
        public static event EventHandler FrameArrived;

        /// <summary>因消费者迟迟不还缓冲而被丢掉的帧数（诊断用）。</summary>
        public static long DroppedFrames { get { return Interlocked.Read(ref _dropped); } }

        /// <summary>
        /// 取<b>当前最新一帧</b>（触发一次），最多等 <see cref="FirstFrameTimeoutMs"/> 出图。
        /// <para>返回的 Mat 是从帧池<b>借</b>来的，由调用方接管，用完<b>必须</b>
        /// <see cref="Return"/>（不要 Dispose，否则池会越来越少）。</para>
        /// </summary>
        public static Mat TakeLatest(int cameraIndex, int resolutionIndex, out string error)
        {
            return TakeLatest(cameraIndex, resolutionIndex, FirstFrameTimeoutMs, out error);
        }

        /// <summary>
        /// 取<b>当前最新一帧</b>，最多等 <paramref name="waitMs"/> 毫秒。
        /// <para><b>返回 null 有两种含义，靠 <paramref name="error"/> 区分</b>：<br/>
        /// · <c>error != null</c>：真出错（设备打不开 / 被占用），调用方该报错；<br/>
        /// · <c>error == null</c>：设备好的，只是这段时间内还没来新帧（连续模式用它做非阻塞轮询，
        ///   轮询间隙能让出 UI 线程，界面不会因为等下一帧而假死）。</para>
        /// <para>返回的 Mat 是从帧池借的，用完必须 <see cref="Return"/>。</para>
        /// </summary>
        public static Mat TakeLatest(int cameraIndex, int resolutionIndex, int waitMs, out string error)
        {
            error = null;
            if (cameraIndex < 0) cameraIndex = 0;
            if (resolutionIndex < 0 || resolutionIndex >= ResolutionNames.Length) resolutionIndex = 0;
            if (waitMs < 0) waitMs = 0;

            bool needOpen;
            lock (_stateLock)
            {
                needOpen = !(IsOpenInternal && cameraIndex == _index && resolutionIndex == _resIndex);
            }

            if (needOpen && !Open(cameraIndex, resolutionIndex, out error)) return null;

            var sw = System.Diagnostics.Stopwatch.StartNew();
            while (true)
            {
                lock (_frameLock)
                {
                    if (_latest != null)
                    {
                        Mat frame = _latest;
                        _latest = null;      // 取走：槽留空，等取流线程填下一帧
                        return frame;
                    }
                }

                // 到点了还没新帧：不是错误，交给调用方决定是重试还是报"没出图"
                if (sw.ElapsedMilliseconds >= waitMs) return null;

                Thread.Sleep(1);
            }
        }

        /// <summary>把 <see cref="TakeLatest"/> 借走的缓冲还回池里。重复调用 / 传 null 都安全。</summary>
        public static void Return(Mat frame)
        {
            if (frame == null) return;

            lock (_frameLock)
            {
                if (frame.IsDisposed) return;

                // 设备已关 / 池子满：直接释放，不要留在池里占内存
                if (_closed || _free.Count >= PoolSize)
                {
                    if (_bufCount > 0) _bufCount--;
                    try { frame.Dispose(); } catch { }
                    return;
                }

                _free.Push(frame);
            }
        }

        /// <summary>关闭并释放设备（切换来源 / 节点移除 / 程序退出时调用）。重复调用安全。</summary>
        public static void Close()
        {
            CloseDevice();
        }

        /// <summary>程序退出时调用，与 <see cref="HikCameraService.Shutdown"/> 并列。</summary>
        public static void Shutdown()
        {
            CloseDevice();
        }

        #region 打开 / 关闭

        /// <summary>打开（或复用）设备。内部先确保旧设备彻底停下，再真开。</summary>
        private static bool Open(int cameraIndex, int resolutionIndex, out string error)
        {
            error = null;

            // 关键：先停取流线程并**在锁外** join，再释放旧设备。
            // 反过来（持锁 join / 线程还在 Grab 时就 Dispose VideoCapture）会 native 崩溃。
            CloseDevice();

            lock (_stateLock)
            {
                // 两次 Close/Open 撞在一起时以先到的为准，这里再确认一次
                if (IsOpenInternal && cameraIndex == _index && resolutionIndex == _resIndex)
                {
                    StartHarvest();
                    return true;
                }
                return OpenInternal(cameraIndex, resolutionIndex, out error);
            }
        }

        private static bool OpenInternal(int cameraIndex, int resolutionIndex, out string error)
        {
            error = null;

            int w = ResolutionSizes[resolutionIndex, 0];
            int h = ResolutionSizes[resolutionIndex, 1];

            VideoCapture cap = null;
            var swOpen = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                cap = new VideoCapture();

                // 优先 DirectShow：UVC 在 Windows 上走它最稳、开得最快；失败再退回自动选择后端
                bool opened = cap.Open(cameraIndex, VideoCaptureAPIs.DSHOW);
                if (!opened)
                {
                    cap.Dispose();
                    cap = new VideoCapture();
                    opened = cap.Open(cameraIndex);
                }

                if (!opened)
                {
                    cap.Dispose();
                    error = string.Format("USB相机{0}打开失败（设备不存在或被其他程序占用）", cameraIndex);
                    return false;
                }

                // 1080p 及以上在 USB2 带宽下基本只有 MJPG 能跑起来，先设格式再设尺寸。
                // 720p 及以下不设：YUY2 这类未压缩格式画质更实、也没有解码开销。
                // 相机不支持 MJPG 时 Set 返回 false，不影响默认格式，所以不用判断。
                if (w >= 1920) TrySetMjpg(cap);

                if (w > 0 && h > 0)
                {
                    cap.Set(VideoCaptureProperties.FrameWidth, w);
                    cap.Set(VideoCaptureProperties.FrameHeight, h);
                }

                // 驱动缓冲只留 1 帧（后端不支持就忽略）。真正的"永不取到旧帧"靠下面的取流线程，
                // 这里只是把排队深度压到最小。
                try { cap.Set(VideoCaptureProperties.BufferSize, 1); } catch { }

                // 预热：丢掉开头几帧（黑帧 / 曝光未收敛），但总耗时压在上限内
                Mat tmp = new Mat();
                var swWarm = System.Diagnostics.Stopwatch.StartNew();
                try
                {
                    for (int i = 0; i < WarmupFrames; i++)
                    {
                        if (!cap.Read(tmp)) break;
                        if (i >= 1 && swWarm.ElapsedMilliseconds >= WarmupBudgetMs) break;
                    }
                }
                finally { tmp.Dispose(); }

                _cap = cap;
                _index = cameraIndex;
                _resIndex = resolutionIndex;

                // 以相机实际生效的尺寸为准（设不上时会退回相机默认值，这里如实记录）
                _actualW = (int)cap.Get(VideoCaptureProperties.FrameWidth);
                _actualH = (int)cap.Get(VideoCaptureProperties.FrameHeight);

                StartHarvest();

                string want = w > 0 ? string.Format("请求{0}x{1}，", w, h) : "";
                Log(string.Format("USB相机{0}已打开（{1}实际输出 {2}x{3}，耗时 {4}ms，后台取流已启动）",
                    cameraIndex, want, _actualW, _actualH, swOpen.ElapsedMilliseconds));
                return true;
            }
            catch (Exception ex)
            {
                try { if (cap != null) cap.Dispose(); } catch { }
                error = "USB相机打开异常：" + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// 停掉取流线程 → join（不持锁）→ 释放设备与帧池。重复调用安全。
        /// </summary>
        private static void CloseDevice()
        {
            // 1) 先让取流线程停：它可能正卡在 Grab 里，所以**不能**持锁等它
            Thread t;
            lock (_stateLock)
            {
                _harvestRun = false;
                t = _harvest;
                _harvest = null;
            }

            bool exited = true;
            if (t != null && t != Thread.CurrentThread)
            {
                try { exited = t.Join(HarvestJoinMs); }
                catch { exited = false; }

                if (!exited)
                    Log("USB相机取流线程未在 1.5s 内退出（设备可能已失联），改为由该线程自行释放设备");
            }

            // 2) 线程已退出（或从未启动）才能真正释放 native 句柄
            lock (_stateLock) CloseInternal(exited);
        }

        /// <summary>
        /// 释放设备与帧池。调用方必须已持有 <see cref="_stateLock"/>。
        /// <para><paramref name="disposeCap"/> 为 false 时说明取流线程还卡在 Grab 里没退出，
        /// 这时<b>绝不能</b>在别的线程上释放 VideoCapture（native 崩溃），改为挂到
        /// <see cref="_orphanCap"/> 由线程自己释放。</para>
        /// </summary>
        private static void CloseInternal(bool disposeCap)
        {
            var cap = _cap;
            _cap = null;
            _index = -1;
            _resIndex = -1;
            _actualW = 0;
            _actualH = 0;

            if (cap != null)
            {
                if (disposeCap)
                {
                    try { cap.Release(); } catch { }
                    try { cap.Dispose(); } catch { }
                }
                else
                {
                    var old = _orphanCap;
                    _orphanCap = cap;
                    if (old != null) { try { old.Dispose(); } catch { } }
                }
            }

            // 帧池：线程确实退出了才能安全清空；没退出的那块留给线程自己处理（_closed 会让归还即释放）
            lock (_frameLock)
            {
                _closed = true;
                if (disposeCap)
                {
                    if (_latest != null) { try { _latest.Dispose(); } catch { } _latest = null; }
                    while (_free.Count > 0)
                    {
                        var m = _free.Pop();
                        try { m.Dispose(); } catch { }
                    }
                    _bufCount = 0;
                }
            }

            if (cap != null) Log("USB相机已释放");
        }

        #endregion

        #region 后台取流

        /// <summary>
        /// 后台取流：不停 Grab + Retrieve，只把最新一帧放进 <see cref="_latest"/>。
        /// 旧帧没人取走就直接作废——这正是"触发时一定是最新帧"的保证。
        /// </summary>
        private static void HarvestLoop(object state)
        {
            var cap = (VideoCapture)state;

            while (_harvestRun)
            {
                bool grabbed;
                try { grabbed = cap.Grab(); }
                catch { grabbed = false; }

                if (!_harvestRun) break;

                if (!grabbed)
                {
                    // 偶发抓空（曝光拉长 / USB 抖动）：让出一下再来，不累积错误
                    Thread.Sleep(2);
                    continue;
                }

                Mat buf = RentBuffer();
                if (buf == null)
                {
                    // 池子被消费者占满：这一帧直接丢，但仍然继续抓——保证下次借到的是"最新"。
                    // **必须让出一下**：驱动里已经有帧在排队时 Grab 会立刻返回，不让出就是几百万次/秒的空转
                    // （实测过 6.6M 次/秒，一个核全吃满，日志和 UI 都会被拖死）。
                    Interlocked.Increment(ref _dropped);
                    Thread.Sleep(1);
                    continue;
                }

                bool ok;
                try { ok = cap.Retrieve(buf) && !buf.Empty(); }
                catch { ok = false; }

                if (!ok)
                {
                    ReleaseBuffer(buf);
                    Thread.Sleep(1);
                    continue;
                }

                bool stop = false;
                lock (_frameLock)
                {
                    if (!_harvestRun)
                    {
                        stop = true;             // 关闭途中：不再改池子
                    }
                    else
                    {
                        if (_latest != null) _free.Push(_latest);   // 上一帧没人要：作废
                        _latest = buf;
                        _serial++;
                        buf = null;              // 所有权已交给槽
                    }
                }

                if (stop)
                {
                    ReleaseBuffer(buf);
                    break;
                }

                // 通知消费方"有新帧"（锁外触发，别在锁里跑别人的代码）
                var arrived = FrameArrived;
                if (arrived != null)
                {
                    try { arrived(null, EventArgs.Empty); } catch { }
                }
            }

            // 退出清理：接手"关闭方没能释放"的设备对象（只有等待超时才走到这里）
            VideoCapture orphan;
            lock (_stateLock) { orphan = _orphanCap; _orphanCap = null; }
            if (orphan != null)
            {
                try { orphan.Release(); } catch { }
                try { orphan.Dispose(); } catch { }
            }
        }

        /// <summary>启动后台取流线程（调用方必须已持有 <see cref="_stateLock"/> 或处于关闭状态）。</summary>
        private static void StartHarvest()
        {
            if (_harvest != null || _cap == null) return;

            lock (_frameLock)
            {
                _closed = false;
                _serial = 0;
            }

            _harvestRun = true;
            var t = new Thread(HarvestLoop)
            {
                IsBackground = true,
                Name = "UsbCameraHarvest",
                Priority = ThreadPriority.AboveNormal   // 取流线程要跟得上相机，被抢 CPU 就会在驱动里积压
            };
            _harvest = t;
            t.Start(_cap);
        }

        /// <summary>从池里取一块空缓冲；池子已达上限返回 null（调用方负责丢这一帧）。</summary>
        private static Mat RentBuffer()
        {
            lock (_frameLock)
            {
                if (_free.Count > 0) return _free.Pop();
                if (_bufCount >= PoolSize) return null;
                _bufCount++;
                // 空 Mat：第一次 Retrieve 时按相机实际尺寸/类型分配，之后一直复用
                return new Mat();
            }
        }

        /// <summary>把一块不用的缓冲还回池里（取流线程内部用）。</summary>
        private static void ReleaseBuffer(Mat buf)
        {
            if (buf == null) return;

            lock (_frameLock)
            {
                if (_closed || _free.Count >= PoolSize)
                {
                    if (_bufCount > 0) _bufCount--;
                    try { buf.Dispose(); } catch { }
                    return;
                }
                _free.Push(buf);
            }
        }

        private static void TrySetMjpg(VideoCapture cap)
        {
            try
            {
                int fourcc = VideoWriter.FourCC('M', 'J', 'P', 'G');
                cap.Set(VideoCaptureProperties.FourCC, fourcc);
            }
            catch { }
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
