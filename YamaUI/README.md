# YamaUI — 自研跨平台轻量定制 UI 框架

> 为 Yama-Engine 替代 WinUI 3 / XAML 而设计：**零 NuGet 依赖、零原生窗口库、零 XAML、零反射式依赖属性**，
> 纯 C# / `net10.0`，一帧只产生一份 `List<UIRenderCommand>` 绘制命令。

## 为什么是自研

WinUI 3 把编辑器锁在 `net10.0-windows10.0.19041.0`、Windows App SDK、MSIX 工具链与 XAML 编译链上，
这是仓库 Linux/macOS CI 与多平台导出的前置阻断。YamaUI 把「窗口、输入、渲染」三件事全部抽象成接口，
框架核心不与任何操作系统绑定。

| 维度 | WinUI 3 | YamaUI |
|---|---|---|
| TFM | `net10.0-windows10.0.19041.0` | `net10.0` |
| 外部依赖 | Windows App SDK / SDK BuildTools / XAML 编译器 | 仅 BCL |
| UI 描述 | XAML + 资源字典 + 模板 | 纯 C# 对象树 |
| 渲染 | Composition / D3D | 可插拔后端（内置纯 C# 软件光栅） |
| 线程 | Dispatcher 线程亲和 | 显式 `Tick`，无隐藏线程 |
| 布局 | 内建面板 | Stack / Wrap / Grid / Flex / Dock / Absolute |
| 控件 | 系统控件库 | 全套自绘控件（见下） |
| 分发 | MSIX / Windows 专属 | 单个托管 DLL |

## 架构（三层）

```
Controls/   控件与状态机（UIControl 五态、命令、主题）
   |
Core/       UIElement 树 / 稀疏属性 / 路由事件 / 主题 / 调度器
   |
Layout/     两阶段 Measure-Arrange 布局器（无状态、可共享）
   |
Rendering/  命令录制 UIRenderList -> IUIRenderBackend（可插拔）
   |
Platform/   IUIWindowHost（窗口/剪贴板/DPI/光标）+ UIApp 显式帧循环
```

一帧：`Dispatcher.Tick -> Animator.Tick -> Measure -> Arrange -> Render(record) -> Backend.Execute`。
没有可视化树与逻辑树的双份结构，没有模板展开，没有每个控件的 draw call 对象。

## 已实现能力

- **核心**：`UIElement` 树、稀疏属性槽（`UIPropertyStore`）、冒泡/隧道/直接路由事件、脏标记、命中测试、
  焦点顺序、主题与样式表（`UIStyleSheet`）、延迟任务调度器。
- **布局**：`UIStackLayout`、`UIWrapLayout`、`UIGridLayout`（固定/星号/Auto 轨道 + 行列跨度）、
  `UIFlexLayout`（grow/shrink/justify/align/wrap）、`UIDockLayout`、`UIAbsoluteLayout`。
- **输入**：指针捕获、悬停进出、点击/双击/长按/拖拽手势、Tab 与方向键焦点导航、快捷键、滚轮、文本输入。
- **渲染**：`IUIRenderBackend` 接口；内置 `UISoftwareBackend`（裁剪栈、ARGB 混合、圆角、描边、直线、
  位图字体、PPM 导出），可直接替换为 Vulkan 后端。
- **文本**：内置 5x7 ASCII 位图字体、文本测量/断行/对齐，无平台字体 API 依赖。
- **数据控件（迭代 2）**：`UIListView`（虚拟化）、`UITreeView`、`UIDataGrid`、`UIPropertyGrid`、`UISplitContainer`；`UIObservable` / `UIBinding` 最小绑定。
- **控件**：`UIWindow`、`UIPanel`、`UILabel`、`UIButton`、`UITextBox`、`UICheckBox`、`UIRadioButton`、
  `UISlider`、`UIProgressBar`、`UIScrollViewer`、`UIListBox`、`UITabControl`、`UIMenuBar`、`UIImage`、
  `UISplitter`、`UICanvas`、`UIToolTip`。
- **动画**：11 种缓动函数 + 属性动画 + 循环/完成回调。

## 双前端（迭代 3）

| 前端 | 适用 | 帧路径 |
|---|---|---|
| 保留模式 `UIApp` | 编辑器外壳、长期存在的界面 | `Measure -> Arrange -> Render -> Execute` |
| 即时模式 `UIImmediateApp` | 调试面板、性能 HUD、运行时调参 | `BeginFrame -> 控件调用 -> EndFrame -> Execute` |

两者共享同一 `UIRenderList` 与 `IUIRenderBackend`，可在一帧内混用。见 `docs/YAMA_UI_IMMEDIATE.md`。

## 快速开始

```csharp
var host = new UIHeadlessHost { ClientSize = new UISize(1024, 640) };
var app  = new UIApp(root, host);
app.Tick(1.0 / 60.0);                  // 显式驱动一帧
```

接入真实平台只需实现 `IUIWindowHost`（返回 `ClientSize`、`DpiScale`、剪贴板、光标与后端），
把平台事件转成 `UIPointerEventArgs` / `UIKeyEventArgs` 喂给 `UIApp.Input`。
Vulkan 后端实现 `IUIRenderBackend.Execute(UIRenderList)`，把这批命令录进 command buffer 即可。

## 深度渲染管线（迭代 1）

```
UI 树 -> UIRenderList(命令流) -> UIRenderBatcher -> UICommandBuffer(批次 + 顶点)
      -> IUIGpuRecorder -> Vulkan / Metal / WebGPU / 软件光栅
```

连续同裁剪域/透明度/纹理/图元类型的命令会合并成一个 `UIBatch`；文本按字形图集展开为 quad。
`UIGpuBackend` 实现同一个 `IUIRenderBackend` 接口，因此接入 `YamaEngine.RHI.Vulkan`
只需让 `IUIGpuRecorder.Record` 把 quad 追加进 command buffer，控件层零改动。

## 自检与出图

`YamaUI.Demo` 是一个无窗口自检程序：断言布局、命中测试、事件路由、文本断行、动画、软件光栅像素，
并导出一帧 PPM。它不引用任何 GPU / 窗口 / 原生库，因此可在任意 `net10.0` runner 上跑。

```
dotnet run --project YamaUI.Demo -- yama_ui_demo.ppm
```

## 内置 3D 建模（迭代 5–6）

`YamaUI` 通过 ProjectReference 内置 `YamaModel`（双精度网格、精确 BSP-CSG 布尔、水密性校验、STL/OBJ）。
`UI3DViewport` 把 `YMMesh` 投影成同一份 `UIRenderList`（`FillTriangle` + 线框），软件光栅即可出图；
`YamaRhiBridge` / `IYamaMeshSink` 是接入 `YamaEngine.RHI` 的唯一接缝；`UIModelDocument`/`UIModelCommands`
提供严格模式文档与建模命令。详见 `docs/YAMA_MODEL_INTEGRATION.md` 与 `YamaModel/README.md`。

## 引擎真实接入（迭代 8）

`IYamaMeshSink` 已有落地实现 `YamaModel.Bridge/YamaEngineMeshSink`（`MeshGpuResource` Vulkan 上传），
`YamaModelSceneBinding` 把 `UIModelDocument` / AI 管道挂进 `SimpleSceneRenderer`。
`YamaEngine/Modeling/YamaModelBridge.cs` 提供 `YMMesh ↔ EditableMesh ↔ RenderVertex[]` 双向桥，
CLI 的 `yama model` 可直接产出引擎网格资产。见 `docs/YAMA_MODEL_ENGINE_BRIDGE.md`。

## AI 管道与隐式建模（迭代 7）

`YMPipe` / `YMPipeWorkspace` / `YMSelectors` / `YMSurfaceNets` 与 `Model.RunPipe` 命令，
把「文本描述 -> 精确实体 -> 文档 -> 3D 视口 -> 导出」串成一条线，见 `docs/YAMA_MODEL_INTEGRATION.md`。

## 平台与生态（迭代 4）

`UILocalization`（两级稀疏字典 + 回落链）、`UIAccessibility`（角色/名称/读屏顺序）、
`UICommandRegistry`（快捷键 -> 委托）、`UIPlatformEventAdapter`（平台键码/坐标 -> 事件参数，
纯数据无 P/Invoke）、`UITransition`（单值过渡）。窗口宿主仍只需实现 `IUIWindowHost`。

## 体量

框架核心约 60 个源文件、纯托管，产物是单个 `YamaUI.dll`，四轮迭代记录见 `docs/YAMA_UI_ITERATIONS.md`。
命令是 struct、属性是稀疏字典、布局器无状态，控件不持有平台句柄 —— 这是「底层极轻」的来源；
而布局/输入/文本/主题/动画/后端抽象/控件库齐备，是「功能全不缺」的保证。
