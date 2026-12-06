namespace CommTool.Pages;

/// <summary>通讯页面统一接口：暴露停止方法供 MainForm 互斥调用</summary>
public interface ICommPage
{
    /// <summary>停止当前通讯（供互斥逻辑调用）</summary>
    void StopComm();

    /// <summary>保存当前页面的参数（IP、端口、站号等）到字典</summary>
    Dictionary<string, object> SaveSettings();

    /// <summary>从字典加载参数并应用到控件</summary>
    void LoadSettings(Dictionary<string, object> settings);

    /// <summary>启动本页通讯（页面按钮和开机自动启动共用这一个入口）</summary>
    void StartComm() { }
}