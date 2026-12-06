using System.Buffers;
using CommTool.Services;
using CommTool.Controls;
using MQTTnet;
using MQTTnet.Protocol;

namespace CommTool.Pages;

/// <summary>MQTT 客户端测试页（基于 MQTTnet 5.2，MIT）</summary>
public partial class MqttPage : UserControl, ICommPage
{
    private IMqttClient? _client;
    private readonly MqttClientFactory _factory = new();
    private readonly PageLogger _log;
    /// <summary>已订阅主题（含 QoS），断线重连后自动恢复</summary>
    private readonly List<(string Topic, MqttQualityOfServiceLevel Qos)> _subscribed = new();
    private CancellationTokenSource? _reconnectCts;
    private bool _manualDisconnect;
    private int _connectSeq;   //连接序号：防止上一次失败后延迟置灰，把新一次连接的状态盖掉
    private string _server = "127.0.0.1";
    private int _port = 1883;
    private string _user = string.Empty;
    private string _pass = string.Empty;
    private const int MaxMessages = 500;

    /// <summary>状态变化事件：连接/断开时触发</summary>
    public event Action<StatusNavList.CommStatus>? StatusChanged;

    /// <summary>停止通讯（供互斥逻辑调用）</summary>
    public void StopComm()
    {
        if (btnDisconnect.Enabled)
        {
            btnDisconnect_Click(this, EventArgs.Empty);
        }
    }

    public MqttPage()
    {
        InitializeComponent();
        _log = PageLogger.For(rtbLog);

        //Broker 框后面插一个 ↻：点一下扫这个网段，把能连上的 Broker IP 直接填进来
        LanScan.Attach(tblConfig, txtServer, txtServer,
            () => int.TryParse(txtPort.Text.Trim(), out var p) ? p : 1883, _log,
            "扫描这个网段，把端口能连上的 MQTT Broker 直接填进左边（约 1-2 秒）");
        LocalIpBadge.Attach(tblConfig, _log);

        // 监听自动重连复选框变化：取消勾选时，如果正在重连中，停止重连
        chkAutoReconnect.CheckedChanged += (_, _) =>
        {
            if (!chkAutoReconnect.Checked && (_client?.IsConnected != true))
            {
                // 取消勾选且未连接：停止重连，状态变灰
                CancelReconnect();
                UiHelper.SetStatus(lblState, CommPageKit.IdleText, CommPageKit.IdleColor);
                StatusChanged?.Invoke(StatusNavList.CommStatus.Stopped);
            }
        };
    }

    private static MqttQualityOfServiceLevel QosOf(ComboBox box) => box.SelectedIndex switch
    {
        1 => MqttQualityOfServiceLevel.AtLeastOnce,
        2 => MqttQualityOfServiceLevel.ExactlyOnce,
        _ => MqttQualityOfServiceLevel.AtMostOnce
    };

    private async void btnConnect_Click(object sender, EventArgs e)
    {
        var server = txtServer.Text.Trim();
        var port = UiHelper.ParseInt(txtPort, 1883);
        if (server.Length == 0) { _log.Error("服务器地址不能为空"); return; }
        if (port is < 1 or > 65535) { _log.Error("端口必须是 1-65535 的整数"); return; }
        var clientId = txtClientId.Text.Trim();
        if (clientId.Length == 0) clientId = "CommTool-" + Guid.NewGuid().ToString("N")[..8];

        StatusChanged?.Invoke(StatusNavList.CommStatus.Running);   //连接中：黄灯
        int seq = ++_connectSeq;
        _server = server;
        _port = port;
        _user = txtUser.Text.Trim();
        _pass = txtPass.Text;
        _manualDisconnect = false;

        _client = _factory.CreateMqttClient();
        _client.ConnectedAsync += OnConnectedAsync;
        _client.DisconnectedAsync += OnDisconnectedAsync;
        _client.ApplicationMessageReceivedAsync += OnMessageReceivedAsync;

        var builder = _factory.CreateClientOptionsBuilder()
            .WithTcpServer(server, port)
            .WithClientId(clientId)
            .WithCleanSession();
        if (_user.Length > 0) builder = builder.WithCredentials(_user, _pass);

        _log.Info($"正在连接 {server}:{port} (ClientId={clientId}) ...");
        try
        {
            var result = await _client.ConnectAsync(builder.Build());
            _subscribed.Clear();
            UiHelper.SetStatus(lblState, "● 已连接", CommPageKit.OkColor);
            btnConnect.Enabled = false;
            btnDisconnect.Enabled = true;
            _log.Recv($"连接成功, 结果码 {result.ResultCode}");
            StatusChanged?.Invoke(StatusNavList.CommStatus.Connected);
            
            // 注册通讯发送器：异步发布用 Task.Run 包一层，避免在调用方线程上 .Result 阻塞
            CommRegistry.Register("MQTT客户端",
                data =>
                {
                    var message = _factory.CreateApplicationMessageBuilder()
                        .WithTopic("vision/output")
                        .WithPayload(data)
                        .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                        .Build();
                    return Task.Run(async () => await _client.PublishAsync(message)).ContinueWith(t => !t.IsFaulted).Result;
                },
                data =>
                {
                    var message = _factory.CreateApplicationMessageBuilder()
                        .WithTopic("vision/output")
                        .WithPayload(data)
                        .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                        .Build();
                    return Task.Run(async () => await _client.PublishAsync(message)).ContinueWith(t => !t.IsFaulted).Result;
                });
        }
        catch (Exception ex)
        {
            UiHelper.SetStatus(lblState, CommPageKit.IdleText, CommPageKit.IdleColor);
            btnConnect.Enabled = true;
            _log.Error($"连接失败: {ex.Message}");
            
            // 如果勾选了自动重连，保持红色（会持续重试）；否则先变红再变灰
            if (chkAutoReconnect.Checked)
            {
                StatusChanged?.Invoke(StatusNavList.CommStatus.Error);
            }
            else
            {
                StatusChanged?.Invoke(StatusNavList.CommStatus.Error);
                // 延迟后变灰。这 1.5 秒里可能又连上一次，序号变了就不再置灰
                await Task.Delay(1500);
                if (seq == _connectSeq)
                    StatusChanged?.Invoke(StatusNavList.CommStatus.Stopped);
            }
        }
    }

    private void btnDisconnect_Click(object sender, EventArgs e)
    {
        _manualDisconnect = true;
        CancelReconnect();
        if (_client == null) return;
        try
        {
            var options = _factory.CreateClientDisconnectOptionsBuilder()
                .WithReason(MqttClientDisconnectOptionsReason.NormalDisconnection)
                .Build();
            _ = _client.DisconnectAsync(options);
            _log.Info("已主动断开连接");
        }
        catch (Exception ex)
        {
            _log.Error($"断开异常: {ex.Message}");
        }
        finally
        {
            DetachEvents();
            _client = null;
            btnConnect.Enabled = true;
            btnDisconnect.Enabled = false;
            UiHelper.SetStatus(lblState, CommPageKit.IdleText, CommPageKit.IdleColor);
            StatusChanged?.Invoke(StatusNavList.CommStatus.Stopped);
            
            // 注销通讯发送器
            CommRegistry.Unregister("MQTT客户端");
        }
    }

    private Task OnConnectedAsync(MqttClientConnectedEventArgs e)
    {
        _log.Info("MQTT 会话已建立");
        return Task.CompletedTask;
    }

    private Task OnDisconnectedAsync(MqttClientDisconnectedEventArgs e)
    {
        _log.Warn($"连接已断开: {e.Reason}{(e.Exception != null ? " - " + e.Exception.Message : string.Empty)}");
        UiHelper.Ui(this, () =>
        {
            btnConnect.Enabled = true;
            btnDisconnect.Enabled = false;
            UiHelper.SetStatus(lblState, CommPageKit.IdleText, CommPageKit.IdleColor);
            StatusChanged?.Invoke(StatusNavList.CommStatus.Stopped);
        });

        // 非主动断开且勾选自动重连时，启动后台重连（连上后自动恢复订阅）
        if (!_manualDisconnect && chkAutoReconnect.Checked)
            StartReconnect();
        return Task.CompletedTask;
    }

    private void StartReconnect()
    {
        CancelReconnect();
        var cts = new CancellationTokenSource();
        _reconnectCts = cts;
        _ = ReconnectLoopAsync(cts.Token);
    }

    private void CancelReconnect()
    {
        try { _reconnectCts?.Cancel(); } catch { }
        _reconnectCts?.Dispose();
        _reconnectCts = null;
    }

    private async Task ReconnectLoopAsync(CancellationToken ct)
    {
        var delayMs = 3000;
        while (!ct.IsCancellationRequested)
        {
            UiHelper.Ui(this, () => UiHelper.SetStatus(lblState, "● 等待重连...", CommPageKit.WaitColor));
            _log.Info($"{delayMs / 1000.0:0.#} 秒后自动重连 {_server}:{_port} ...");
            try { await Task.Delay(delayMs, ct); } catch (OperationCanceledException) { return; }
            if (ct.IsCancellationRequested) return;
            try
            {
                var clientId = txtClientId.Text.Trim();
                if (clientId.Length == 0) clientId = "CommTool-" + Guid.NewGuid().ToString("N")[..8];
                var builder = _factory.CreateClientOptionsBuilder()
                    .WithTcpServer(_server, _port)
                    .WithClientId(clientId)
                    .WithCleanSession();
                if (_user.Length > 0) builder = builder.WithCredentials(_user, _pass);

                var client = _factory.CreateMqttClient();
                client.ConnectedAsync += OnConnectedAsync;
                client.DisconnectedAsync += OnDisconnectedAsync;
                client.ApplicationMessageReceivedAsync += OnMessageReceivedAsync;
                await client.ConnectAsync(builder.Build(), ct);
                if (ct.IsCancellationRequested)
                {
                    // 连接刚建立但用户已手动断开：立刻释放这个在线客户端，
                    // 否则它会脱离页面管理继续收发消息
                    try { await client.DisconnectAsync(); } catch { }
                    return;
                }
                _client = client;

                // 恢复此前的订阅
                foreach (var (topic, qos) in _subscribed.ToArray())
                {
                    var opts = _factory.CreateSubscribeOptionsBuilder()
                        .WithTopicFilter(topic, qos).Build();
                    await client.SubscribeAsync(opts, ct);
                    _log.Info($"已恢复订阅 [{topic}]");
                }
                UiHelper.Ui(this, () =>
                {
                    btnConnect.Enabled = false;
                    btnDisconnect.Enabled = true;
                    UiHelper.SetStatus(lblState, "● 已连接", CommPageKit.OkColor);
                });
                _log.Recv("自动重连成功");
                return;
            }
            catch (OperationCanceledException) { return; }
            catch (Exception ex)
            {
                _log.Warn($"自动重连失败: {ex.Message}");
                delayMs = Math.Min(delayMs + 2000, 10_000);
            }
        }
    }

    private Task OnMessageReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
    {
        var topic = e.ApplicationMessage.Topic;
        var qos = (int)e.ApplicationMessage.QualityOfServiceLevel;
        var retain = e.ApplicationMessage.Retain;
        var payload = e.ApplicationMessage.Payload.ToArray();
        var text = payload.Length == 0 ? "(空)" : System.Text.Encoding.UTF8.GetString(payload);
        if (text.Length > 400) text = text[..400] + "…";
        _log.Recv($"← [{topic}] QoS{qos}{(retain ? " 保留" : string.Empty)}: {text}");
        UiHelper.Ui(this, () =>
        {
            var item = new ListViewItem(DateTime.Now.ToString("HH:mm:ss.fff"));
            item.SubItems.Add(topic);
            item.SubItems.Add(qos.ToString());
            item.SubItems.Add(retain ? "是" : "否");
            item.SubItems.Add(text);
            lvwMessages.Items.Insert(0, item);
            while (lvwMessages.Items.Count > MaxMessages)
                lvwMessages.Items.RemoveAt(lvwMessages.Items.Count - 1);
        });
        return Task.CompletedTask;
    }

    private async void btnSubscribe_Click(object sender, EventArgs e)
    {
        if (_client == null) { _log.Warn("请先连接"); return; }
        var topic = txtSubTopic.Text.Trim();
        if (topic.Length == 0) { _log.Error("订阅主题不能为空"); return; }
        var qos = QosOf(cboSubQos);
        try
        {
            var options = _factory.CreateSubscribeOptionsBuilder()
                .WithTopicFilter(topic, qos)
                .Build();
            var result = await _client.SubscribeAsync(options);
            _log.Send($"已订阅 [{topic}] QoS{(int)qos}");
            foreach (var item in result.Items)
                _log.Info($"  服务器确认: {item.TopicFilter.Topic} → {item.ResultCode}");
            if (!_subscribed.Any(s => s.Topic == topic))
                _subscribed.Add((topic, qos));
        }
        catch (Exception ex)
        {
            _log.Error($"订阅失败: {ex.Message}");
        }
    }

    private async void btnUnsubscribe_Click(object sender, EventArgs e)
    {
        if (_client == null) { _log.Warn("请先连接"); return; }
        var topic = txtSubTopic.Text.Trim();
        if (topic.Length == 0) { _log.Error("订阅主题不能为空"); return; }
        try
        {
            var options = _factory.CreateUnsubscribeOptionsBuilder()
                .WithTopicFilter(topic)
                .Build();
            await _client.UnsubscribeAsync(options);
            _subscribed.RemoveAll(s => s.Topic == topic);
            _log.Send($"已取消订阅 [{topic}]");
        }
        catch (Exception ex)
        {
            _log.Error($"取消订阅失败: {ex.Message}");
        }
    }

    private async void btnPublish_Click(object sender, EventArgs e)
    {
        if (_client == null) { _log.Warn("请先连接"); return; }
        var topic = txtPubTopic.Text.Trim();
        if (topic.Length == 0) { _log.Error("发布主题不能为空"); return; }
        try
        {
            var message = _factory.CreateApplicationMessageBuilder()
                .WithTopic(topic)
                .WithPayload(txtPayload.Text)
                .WithQualityOfServiceLevel(QosOf(cboPubQos))
                .WithRetainFlag(chkRetain.Checked)
                .Build();
            var result = await _client.PublishAsync(message);
            _log.Send($"→ [{topic}] QoS{(int)QosOf(cboPubQos)}{(chkRetain.Checked ? " 保留" : string.Empty)}: {txtPayload.Text} (结果码 {result.ReasonCode})");
        }
        catch (Exception ex)
        {
            _log.Error($"发布失败: {ex.Message}");
        }
    }

    private void DetachEvents()
    {
        if (_client == null) return;
        _client.ConnectedAsync -= OnConnectedAsync;
        _client.DisconnectedAsync -= OnDisconnectedAsync;
        _client.ApplicationMessageReceivedAsync -= OnMessageReceivedAsync;
    }

    /// <summary>启动本页通讯（按钮和开机自动启动共用）</summary>
    public void StartComm()
    {
        btnConnect_Click(this, EventArgs.Empty);
    }


    public Dictionary<string, object> SaveSettings()
    {
        return new Dictionary<string, object>
        {
            ["Server"] = txtServer.Text,
            ["Port"] = txtPort.Text,
            ["ClientId"] = txtClientId.Text,
            ["User"] = txtUser.Text,
            ["Pass"] = txtPass.Text,
            ["AutoReconnect"] = chkAutoReconnect.Checked,
            ["PubTopic"] = txtPubTopic.Text,
            ["SubTopic"] = txtSubTopic.Text,
            ["PubQos"] = cboPubQos.SelectedIndex,
            ["SubQos"] = cboSubQos.SelectedIndex,
            ["Retain"] = chkRetain.Checked,
            ["Payload"] = txtPayload.Text,
            ["AutoStart"] = chkAutoStart.Checked,
        };
    }

    public void LoadSettings(Dictionary<string, object> settings)
    {
        if (settings == null) return;
        
        txtServer.Text = SettingsService.GetString(settings, "Server", "127.0.0.1");
        txtPort.Text = SettingsService.GetString(settings, "Port", "1883");
        txtClientId.Text = SettingsService.GetString(settings, "ClientId", "");
        txtUser.Text = SettingsService.GetString(settings, "User", "");
        txtPass.Text = SettingsService.GetString(settings, "Pass", "");
        chkAutoReconnect.Checked = SettingsService.GetBool(settings, "AutoReconnect", false);
        txtPubTopic.Text = SettingsService.GetString(settings, "PubTopic", "vision/output");
        txtSubTopic.Text = SettingsService.GetString(settings, "SubTopic", "vision/input");
        var pubQos = SettingsService.GetInt(settings, "PubQos", 0);
        if (pubQos >= 0 && pubQos < cboPubQos.Items.Count) cboPubQos.SelectedIndex = pubQos;
        var subQos = SettingsService.GetInt(settings, "SubQos", 0);
        if (subQos >= 0 && subQos < cboSubQos.Items.Count) cboSubQos.SelectedIndex = subQos;
        chkRetain.Checked = SettingsService.GetBool(settings, "Retain", false);
        txtPayload.Text = SettingsService.GetString(settings, "Payload", "");
        chkAutoStart.Checked = SettingsService.GetBool(settings, "AutoStart", false);
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        _manualDisconnect = true;
        CancelReconnect();
        try
        {
            if (_client != null)
            {
                var options = _factory.CreateClientDisconnectOptionsBuilder().Build();
                _ = _client.DisconnectAsync(options);
            }
        }
        catch { }
        DetachEvents();
        _client = null;
        base.OnHandleDestroyed(e);
    }
}
