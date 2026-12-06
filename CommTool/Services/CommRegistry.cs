using System;
using System.Collections.Generic;

namespace CommTool.Services
{
    /// <summary>
    /// 通讯页状态：纯通讯语义，不依赖任何 UI 控件、枚举或颜色。
    /// UI 层负责把它翻译成自己的灯色/文字，这个类库不参与显示计算。
    /// </summary>
    public enum CommState
    {
        Stopped,      // 未启动
        Running,      // 已启动/监听中，尚未建立连接
        Connected,    // 已连接
        Error         // 启动或连接失败
    }

    /// <summary>
    /// 通讯注册中心
    /// 用于协调 CommTool 中活跃的通讯方式与 Vision 节点的通讯输出
    /// </summary>
    public static class CommRegistry
    {
        private static readonly Dictionary<string, CommSenderInfo> _senders = new();
        // 各通讯页上报的状态快照，键 = 页面类型名；只存原始数据，不做显示转换
        private static readonly Dictionary<string, CommState> _states = new();
        private static readonly object _lock = new();

        /// <summary>
        /// 当前活跃的通讯发送器（第一个注册的）
        /// </summary>
        public static CommSenderInfo? ActiveSender
        {
            get
            {
                lock (_lock)
                {
                    return _senders.Count > 0 ? _senders.Values.First() : null;
                }
            }
        }

        /// <summary>当前所有已注册通讯名称的快照（状态灯按名字判断，不再只看第一个）。</summary>
        public static string[] RegisteredNames
        {
            get { lock (_lock) { return _senders.Keys.ToArray(); } }
        }

        /// <summary>各通讯页当前状态快照（键 = 页面类型名）。宿主自行决定怎么显示。</summary>
        public static KeyValuePair<string, CommState>[] Statuses
        {
            get { lock (_lock) { return _states.ToArray(); } }
        }

        /// <summary>状态变化。宿主订阅后自己刷新界面。</summary>
        public static event Action? OnStatusChanged;

        /// <summary>写入页面状态（由 UI 层上报，已做过显示枚举 → 通讯状态的转换）。Stopped 直接移除。</summary>
        public static void SetStatus(string name, CommState state)
        {
            bool changed;
            lock (_lock)
            {
                if (state == CommState.Stopped)
                    changed = _states.Remove(name);
                else
                {
                    changed = !_states.TryGetValue(name, out var old) || old != state;
                    _states[name] = state;
                }
            }
            if (changed) OnStatusChanged?.Invoke();
        }

        /// <summary>
        /// 收到数据时触发（字节数组）。各通讯页面收到数据时调用 NotifyReceived。
        /// </summary>
        public static event Action<byte[]>? OnReceived;

        /// <summary>
        /// 注册列表变化时触发（参数：注册名称，是否注册）
        /// </summary>
        public static event Action<string, bool>? OnSenderChanged;

        /// <summary>
        /// 注册通讯发送器（CommTool 页面启动通讯时调用）
        /// </summary>
        /// <param name="name">通讯类型名称</param>
        /// <param name="sendString">发送字符串的委托</param>
        /// <param name="sendBytes">发送字节数组的委托（可选）</param>
        public static void Register(string name, Func<string, bool> sendString, Func<byte[], bool>? sendBytes = null)
        {
            lock (_lock)
            {
                _senders[name] = new CommSenderInfo(name, sendString, sendBytes);
            }
            Console.WriteLine($"[CommRegistry] 注册通讯: {name}");
            OnSenderChanged?.Invoke(name, true);
        }

        /// <summary>
        /// 注销通讯发送器（CommTool 页面停止通讯时调用）
        /// </summary>
        public static void Unregister(string name)
        {
            bool removed = false;
            lock (_lock)
            {
                removed = _senders.Remove(name);
            }
            if (removed)
            {
                Console.WriteLine($"[CommRegistry] 注销通讯: {name}");
                OnSenderChanged?.Invoke(name, false);
            }
        }

        /// <summary>
        /// 获取当前活跃的通讯发送器
        /// </summary>
        public static CommSenderInfo? GetActiveSender()
        {
            return ActiveSender;
        }

        /// <summary>按名字精确取发送器（不依赖注册顺序；宿主下发要用指定通道时用它）。</summary>
        public static CommSenderInfo? GetSender(string name)
        {
            lock (_lock)
            {
                return _senders.TryGetValue(name, out var s) ? s : null;
            }
        }

        /// <summary>
        /// 检查指定名称的通讯是否已注册
        /// </summary>
        public static bool IsRegistered(string name)
        {
            lock (_lock)
            {
                return _senders.ContainsKey(name);
            }
        }

        /// <summary>
        /// 通知收到数据（各通讯页面在 OnDataReceived 里调用）
        /// </summary>
        public static void NotifyReceived(byte[] data)
        {
            OnReceived?.Invoke(data);
        }
    }

    /// <summary>
    /// 通讯发送器信息封装类
    /// </summary>
    public class CommSenderInfo
    {
        public string Name { get; }
        private readonly Func<string, bool> _sendString;
        private readonly Func<byte[], bool>? _sendBytes;

        public CommSenderInfo(string name, Func<string, bool> sendString, Func<byte[], bool>? sendBytes)
        {
            Name = name;
            _sendString = sendString;
            _sendBytes = sendBytes;
        }

        public bool SendString(string data)
        {
            try
            {
                return _sendString(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CommRegistry] 发送失败: {ex.Message}");
                return false;
            }
        }

        public bool SendBytes(byte[] data)
        {
            try
            {
                if (_sendBytes == null)
                    throw new NotSupportedException($"{Name} 不支持字节发送");
                return _sendBytes(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CommRegistry] 发送失败: {ex.Message}");
                return false;
            }
        }
    }
}
