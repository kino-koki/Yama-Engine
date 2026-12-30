# WinUI 3 -> YamaUI 迁移说明

## 本次变更

1. `YamaEditor.csproj` 从 `net10.0-windows10.0.19041.0` 改为 `net10.0`，移除 `UseWinUI`、
   `Microsoft.WindowsAppSDK`、`Microsoft.Windows.SDK.BuildTools`、`RuntimeIdentifiers`、
   `EnableMsixTooling` 及全部 XAML 编译项；改引用 `YamaUI` 与 `YamaEngine`。
2. `BlenderBridge.csproj` 去掉 `UseWinUI` 与 windows TFM。
3. `YamaEngine.Tests.csproj` / `YamaRuntime.csproj` 去掉 `-windows…` 后缀与 `RuntimeIdentifier win-x64`，
   使 Linux/macOS runner 可编译与测试。
4. 删除全部 XAML、`.xaml.cs` code-behind、WinUI 入口与 app.manifest；`YamaEditor` 由 `EditorShell.cs`
   用 YamaUI 重建外壳，原视口/渲染/网格等纯逻辑 .cs 保留为待迁移资产（默认不编入，见 csproj 注释）。
5. `Directory.Build.props` 的 DXC 原生二进制拷贝改为 Windows 条件执行，避免非 Windows 构建失败。
6. CI 由单一 `windows-2022` 改为 Windows / Ubuntu / macOS 三平台矩阵，并加入 YamaUI 自检门禁。

## 对照表

| WinUI 3 概念 | YamaUI 对应 |
|---|---|
| `Microsoft.UI.Xaml.Controls.*` | `YamaUI.Controls.*` |
| XAML 页面 / `ApplicationDefinition` | 纯 C# 对象树（`EditorShell`） |
| `ResourceDictionary` / `{ThemeResource}` | `UITheme` + `UIStyleSheet` |
| `DependencyProperty` | `UIProperty` + `UIPropertyStore`（稀疏字典） |
| `RoutedEvent` | `UIEventArgs` + `RaiseEvent`（Bubble/Tunnel/Direct） |
| `VisualStateManager` | `UIControl.SetState`（五态机） |
| `CoreDispatcher` | `UIDispatcher`（显式 Tick，无线程亲和） |
| XAML 布局面板 | `YamaUI.Layout.*` |
| `SwapChainPanel` / Composition | `UICanvas` + 自定义 `IUIRenderBackend` |
| `ICommand` | `UIControl.Command`（`Action`） |

## 渲染后端接入点

`IUIRenderBackend.Execute(UIRenderList)` 收到的是一帧完整命令流：
`FillRect / FillRoundedRect / DrawRect / DrawRoundedRect / DrawLine / DrawText / DrawImage / PushClip / PopClip / PushOpacity / PopOpacity`。
Vulkan 后端只需把矩形/圆角/文本图集采样录进 command buffer，裁剪与透明度用 scissor/push constant 实现，
`YamaEngine.RHI` 的现有 Vulkan 管线可直接复用。`UISoftwareBackend` 作为无 GPU 环境的兜底与回归基准。

## 后续工作

- 把 `YamaEditor/Controls` 下保留的视口渲染逻辑迁到 `UICanvas` 自定义绘制。
- 用 `IUIWindowHost` 的 SDL/GLFW 实现替换无头宿主，接入 `Silk.NET.Windowing`。
- 实现 Vulkan 后端并把 `UIBitmapFont` 换成字形图集（保持同一 `IUIRenderBackend` 契约）。
- 依据 `docs/PLATFORM_MATRIX.md` 的三平台 CI 结果逐步打开导出模板。

## CI 矩阵配置的落地方式

三平台 CI 矩阵配置已随本次提交保存在 `ci/yama-ui-matrix.yml`。
当前推送凭证是 classic `repo` scope，没有 `workflow` scope，因此无法直接改写
`.github/workflows/build.yml`（GitHub 会拒绝涉及 workflow 文件的提交与引用创建）。
把 `ci/yama-ui-matrix.yml` 的内容应用到 `.github/workflows/build.yml`（网页端编辑，
或换用带 `workflow` scope 的凭证）后，三平台矩阵与 YamaUI 自检门禁即会生效。

在 CI 生效前，可本地验证：

```
dotnet build YamaUI/YamaUI.csproj
dotnet run  --project YamaUI.Demo/YamaUI.Demo.csproj -- yama_ui_demo.ppm
dotnet build YamaEditor/YamaEditor.csproj
```

## 迭代后的补充（轮 1–4）

后续四轮在 `feat/yama-ui-framework` 分支上连续提交，详见 `docs/YAMA_UI_ITERATIONS.md`：
渲染管线升级为「命令流 -> 合批 -> 顶点缓冲 -> GPU 录制」；补齐虚拟化列表、树、网格等数据控件；
新增借鉴 Dear ImGui (MIT) / Nuklear (MIT-PD) / Clay (zlib) 范式的即时模式前端（零第三方源码）；
补齐本地化、无障碍、命令注册表与平台事件适配。三平台 CI 矩阵配置更新于 `ci/yama-ui-matrix.yml`。
