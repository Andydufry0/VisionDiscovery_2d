独立应用壳文件（WinExe 模式）

使用方法：
1. 复制 Program.cs、AppForm.cs、AppForm.Designer.cs 到项目根目录
2. 修改 CommTool.csproj：
   - OutputType 改为 WinExe
   - 添加 <ApplicationManifest>app.manifest</ApplicationManifest>
3. dotnet publish -c Release -p:Platform=x64 -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish

还原为类库：
1. 删除 Program.cs、AppForm.cs、AppForm.Designer.cs
2. 修改 CommTool.csproj：OutputType 改为 Library
3. dotnet build -c Release -p:Platform=x64
