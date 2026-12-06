# CommTool 通讯工具

## 项目概述

集成通讯工具，支持 14 种通讯协议：TCP/UDP/HTTP 服务器与客户端、Modbus TCP/RTU 客户端与从站、三菱 MC、西门子 S7、欧姆龙 FINS、EtherNet/IP、MQTT。

## 项目结构

```
CommTool/
├── CommTool.csproj          # 项目文件（当前 OutputType=Library）
├── MainForm.cs              # 主窗体（Form 基类，供其他项目嵌入调用）
├── MainForm.Designer.cs
├── MainForm.resx
├── app.manifest
├── app-shell/               # 独立应用壳备份（切换为 WinExe 时复制出来用）
│   ├── Program.cs
│   ├── AppForm.cs
│   ├── AppForm.Designer.cs
│   └── README.txt
├── Controls/                # 自定义控件（StatusNavList）
├── Pages/                   # 14 个通讯页面（ICommPage 接口）
├── Services/                # 通讯服务层（CommRegistry、SettingsService 等）
├── .gitignore               # 排除 bin/obj/publish/.vs/*.zip
└── README.md
```

构建产物不入库。clone 后编译：

```bash
dotnet build CommTool.csproj -c Release -p:Platform=x64
# 输出 bin\x64\Release\net8.0-windows\CommTool.dll
```

## 两种运行模式

### 1. 类库模式（当前）

其他项目引用 CommTool.dll，嵌入 MainForm 窗体。

```csharp
// 宿主项目调用方式
var form = CommTool.MainForm.GetShared();
form.Show();
// 开机自动启动
CommTool.MainForm.EnsureAutoStarted();
// 宿主退出时
CommTool.MainForm.ShutdownShared();
```

csproj 配置：`<OutputType>Library</OutputType>`

### 2. 独立应用模式

双击 CommTool.exe 直接运行。

切换步骤：
1. 把 `app-shell/` 下的 `Program.cs`、`AppForm.cs`、`AppForm.Designer.cs` 复制到项目根目录
2. csproj 改 `<OutputType>WinExe</OutputType>`，加回 `<ApplicationManifest>app.manifest</ApplicationManifest>`
3. 发布：

```bash
dotnet publish -c Release -p:Platform=x64 -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

还原回类库：删掉根目录的 Program.cs、AppForm.cs、AppForm.Designer.cs，csproj 改回 Library。

## 依赖

| 包 | 版本 | 用途 | 协议 |
|---|---|---|---|
| FluentModbus | 5.3.2 | Modbus TCP/RTU | Apache-2.0 |
| HslCommunication | 7.0.1 | 三菱/欧姆龙/Modbus TCP | LGPL-3.0 免费版 |
| MQTTnet | 5.2.0.1603 | MQTT | MIT |
| Sharp7 | 1.1.84 | 西门子 S7 | MIT |

## 目标框架

.NET 8.0 (x64)

## 输出目录

- 类库：`bin\x64\Release\net8.0-windows\CommTool.dll`
- 独立应用：`publish\CommTool.exe`（~157MB，含运行时，新电脑直接运行）
