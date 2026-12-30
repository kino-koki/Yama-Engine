# YamaUI 多轮迭代记录

> 在 `feat/yama-ui-framework` 分支上连续迭代，每轮一个独立 commit，父提交串成一条可回溯的历史。
> 设计参照（均为宽松许可的轻量开源项目，仅借鉴架构思想，**未引入任何第三方源码/二进制**）：
> - Dear ImGui（MIT）：即时模式、ImGuiContext / ImGuiIO、`ImDrawList -> ImDrawData -> 渲染后端` 的绘制管线、字体图集 [citation:3][citation:1][citation:11]
> - Nuklear（MIT / 公有领域）：无全局隐藏状态、「输入状态进 / 绘制命令出」、可选顶点缓冲输出 [citation:2][citation:13]
> - Clay（zlib）：渲染器无关、只输出排序后的渲染指令数组、arena 式低分配内存、FIT/GROW/FIXED/PERCENT 尺寸模型 [citation:4][citation:10]

## 轮 1 — 渲染管线深度开发

从「控件直接追加命令」升级为「命令流 -> 编译 -> 批次 + 顶点缓冲 -> 可插拔 GPU 录制」：

| 新增 | 作用 |
|---|---|
| `UIVertex` / `UIVertexBuffer` | 6 顶点 quad、数组复用、无每帧分配 |
| `UIBatch` / `UICommandBuffer` | 批次表 + 顶点缓冲（对标 ImDrawData） |
| `UIRenderBatcher` | 连续同裁剪/透明度/纹理/类型的命令合批；文本按字形图集 quad 展开 |
| `IUIGpuRecorder` / `UIGpuBackend` | 一行接缝接入 YamaEngine.RHI.Vulkan |
| `UIDirtyRects` | 脏矩形合并与裁剪，供局部重绘 |
| `IUIFontProvider` / `UIBitmapFontProvider` / `UIFontAtlas` | 位图字体图集化，TTF 图集可无缝替换 |

自检：`YamaUI.Demo/IterChecks.cs` 的 `Round1()` 覆盖 quad 布局、合批、裁剪切换、字形 quad、录制器、脏矩形、图集度量。

## 轮 2 — 数据密集控件与最小 MVVM

保留模式树补齐「功能全不缺」的大数据量一侧，全部控件仍只产生绘制命令，不创建千级子对象：

| 新增 | 作用 |
|---|---|
| `UIListView` | 虚拟化列表、ItemTemplate、多选、滚动/键盘，千行数据只绘制可见行 |
| `UITreeView` / `UITreeNode` | 展开/折叠、缩进、可见行扁平化 |
| `UIDataGrid` / `UIGridColumn` / `UIGridRow` | 表头排序（数值/字符串自动分流）、列宽、斑马纹、选行 |
| `UIPropertyGrid` | UIObservable 键 -> 标签 + 文本框双向回写 |
| `UISplitContainer` | 左右/上下比例分隔、拖动改比例 |
| `UIObservable` / `UIBinding` / `UIEventBus` | 稀疏字典 + 委托的最小绑定/事件总线，零反射 |

自检 `IterChecks.Round2()` 覆盖虚拟化行数、滚动、绑定通知、树展开、网格排序。

## 轮 3 — 即时模式前端（开源轻量框架二次开发）

新增 `YamaUI.Immediate`：`UIImmediate`（帧、ID 栈、光标布局、命中与绘制）、`UIWidgetState`、
`UIImmediateApp`（与保留模式共用后端）、`UIImmediateDemo`。
设计参照 Dear ImGui (MIT)、Nuklear (MIT/PD)、Clay (zlib)，但 C# 重写且零第三方依赖，详见 `docs/YAMA_UI_IMMEDIATE.md`。

自检 `IterChecks.Round3()` 覆盖命令产出、ID 稳定、点击上升沿、跨帧状态保持。
