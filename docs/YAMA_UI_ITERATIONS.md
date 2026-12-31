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

## 轮 4 — 平台适配、本地化、无障碍与收尾

| 新增 | 作用 |
|---|---|
| `UILocalization` | culture -> key 两级稀疏字典，回落链（当前 -> 默认 -> fallback） |
| `UIAccessibility` / `UIAccessibilityRole` | 无障碍元数据附加与读屏顺序导出 |
| `UICommandRegistry` | 命令 + 快捷键精确匹配，委托直接执行 |
| `UIPlatformEventAdapter` | 平台键码/坐标 -> YamaUI 事件参数，纯数据无 P/Invoke |
| `UITransition` | 单值过渡，与 UIAnimator 互补 |
| `ci/yama-ui-matrix.yml` | 三平台矩阵 + 4 轮自检门禁的落地版本（待 workflow 权限应用） |

自检 `IterChecks.Round4()` 覆盖本地化回落、无障碍描述、命令快捷键、键码映射、过渡与事件总线。

## 4 轮累计

| 轮 | 主题 | 关键产出 | 自检组 |
|---|---|---|---|
| 1 | 渲染管线 | 顶点缓冲 / 合批编译 / GPU 录制接缝 / 脏矩形 / 字体图集 | Round1（12 项） |
| 2 | 数据控件 | 虚拟化列表 / 树 / 网格 / 属性面板 / 分隔容器 / 绑定 | Round2（6 项） |
| 3 | 即时模式前端 | UIImmediate / ID 栈 / 双前端共用后端 / 开源范式参照 | Round3（5 项） |
| 4 | 平台与生态 | 本地化 / 无障碍 / 命令 / 事件适配 / 过渡 / CI 矩阵 | Round4（8 项） |

框架从 44 个源文件增长到约 60 个源文件，仍是零 NuGet 依赖、纯 `net10.0`、单个托管 DLL。
每一步都保持「命令流是唯一渲染契约」这一条主线：控件、即时模式前端、GPU 合批器、
软件光栅和平台适配都围绕同一份 `UIRenderList` 展开，没有第二套渲染栈。

## 轮 5 — 内置轻量高精度 3D 建模内核（二次深度开发）

新增 `YamaModel`（纯 C# / net10.0 / 零依赖）：双精度网格与变换、水密性校验与严格模式、
8 类解析式原语、精确 BSP-CSG 布尔、STL/OBJ 往返。开源参照与许可证说明见 `YamaModel/README.md`：
Forma/Sculta (GPL-3.0, 为 AI 的约 1MB Rust 内核)、Manifold (Apache-2.0, 保证流形输出)、
Fidget (MPL-2.0, 隐式曲面)；**C# 重写算法范式，未 vendor 任何源码**，规避 copyleft 传染。
自检 `YamaModel.Demo` 18 项并导出齿轮 STL/OBJ。

## 轮 6 — 与 Yama 真正接入

`YamaUI` 通过 ProjectReference 内置 `YamaModel`；新增 `FillTriangle` 绘制命令与软件光栅三角形填充、
`YM3DCamera` / `YMViewportRenderer` / `UI3DViewport`、`YamaRhiBridge` + `IYamaMeshSink` 引擎接缝、
`UIModelDocument`（严格模式布尔回滚）、`UIModelCommands`。
`YamaEditor` 外壳全面接入：Outliner/Inspector/状态栏/菜单/工具栏/快捷键共用同一份 YMMesh，
无头可运行并导出 STL/OBJ/PPM。详见 `docs/YAMA_MODEL_INTEGRATION.md`。
自检 `IterChecks.Round6()` 14 项。

## 6 轮累计

| 轮 | 主题 | 关键产出 |
|---|---|---|
| 1 | 渲染管线 | 顶点缓冲 / 合批 / GPU 录制 / 脏矩形 / 字体图集 |
| 2 | 数据控件 | 虚拟化列表 / 树 / 网格 / 属性面板 / 绑定 |
| 3 | 即时模式前端 | UIImmediate / 双前端共用后端 |
| 4 | 平台与生态 | 本地化 / 无障碍 / 命令 / 事件适配 / CI 矩阵 |
| 5 | 建模内核 | YamaModel：双精度几何 / 精确布尔 / 校验 / STL-OBJ |
| 6 | 与 Yama 接入 | 3D 视口 / RHI 桥 / 模型文档 / 编辑器接线 / 可运行导出 |

## 轮 7 — AI 管道、隐式建模与端到端收尾

| 新增 | 作用 |
|---|---|
| `YMPipe` / `YMPipeParser` | 声明式管道：原语 / 嵌套布尔 / 变换 / 导出，步步水密性校验 |
| `YMPipeWorkspace` | copy-on-write 事务、严格回滚、`Inspect()` 紧凑观察串（AI/MCP 友好） |
| `YMSelectors` | 语义选择器：`top` / `side` / `vertical` / `top-rim` 选面边点 |
| `YMSdf` / `YMSurfaceNets` / `YMOrientation` | 隐式曲面委托组合、Surface Nets 对偶轮廓网格化、绕向统一 |
| `Model.RunPipe` 命令 | 编辑器工具栏 / 命令注册表把管道结果送进文档与 3D 视口 |
| sln / CI 矩阵 | 纳入 YamaModel 与 YamaModel.Demo；建模自检成为三平台门禁 |

## 7 轮累计

| 轮 | 主题 | 关键产出 |
|---|---|---|
| 1 | 渲染管线 | 顶点缓冲 / 合批 / GPU 录制 / 脏矩形 / 字体图集 |
| 2 | 数据控件 | 虚拟化列表 / 树 / 网格 / 属性面板 / 绑定 |
| 3 | 即时模式前端 | UIImmediate / 双前端共用后端 |
| 4 | 平台与生态 | 本地化 / 无障碍 / 命令 / 事件适配 / CI 矩阵 |
| 5 | 建模内核 | YamaModel：双精度几何 / 精确布尔 / 校验 / STL-OBJ |
| 6 | 与 Yama 接入 | 3D 视口 / RHI 桥 / 模型文档 / 编辑器接线 / 可运行导出 |
| 7 | AI 管道与收尾 | 声明式管道 / 事务 / 语义选择器 / SDF+Surface Nets / 端到端自检 |

框架仍是零 NuGet 依赖、纯 `net10.0`；所有渲染路径收敛到同一份 `UIRenderList`，
所有几何路径收敛到同一份 `YMMesh`。无头可运行程序：`YamaModel.Demo`、
`YamaUI.Demo`、`YamaEditor`（导出 STL/OBJ/PPM）。

## 轮 8 — 落到 YamaEngine 真实类型与 CLI（真正接入）

| 新增/修改 | 作用 |
|---|---|
| `YamaEngine/Modeling/YamaModelBridge.cs` | YMMesh ↔ EditableMesh ↔ RenderVertex[]/uint[] ↔ MeshGpuResource ↔ SimpleSceneRenderer |
| `YamaEngine.csproj` | 增加 YamaModel ProjectReference；新桥文件由 `Modeling\**\*.cs` 自动编入 |
| `YamaCLI/ModelCommand.cs` + `Program.cs` | `yama model inspect/eval/engine/convert`，管道 → STL / 引擎网格资产 |
| `YamaModel.Bridge` | `YamaEngineMeshSink`（真实 Vulkan 上传）、`YamaModelSceneBinding`（文档/管道 → 场景） |
| `YamaBridge.Smoke` | 无 GPU 三方装配自检 10 项 |
| sln / CI 矩阵 | 纳入两个新项目、桥冒烟与 4 条 CLI 门禁 |

依赖方向单向：`YamaModel` ← `YamaEngine` ← `YamaModel.Bridge`，`YamaUI` 不引用引擎。详见 `docs/YAMA_MODEL_ENGINE_BRIDGE.md`。

## 8 轮累计

| 轮 | 主题 |
|---|---|
| 1–4 | 渲染管线 / 数据控件 / 即时模式前端 / 平台与生态 |
| 5 | 建模内核 YamaModel（双精度、精确布尔、校验、STL-OBJ） |
| 6 | 与 Yama 接入（3D 视口 / RHI 接缝 / 编辑器可运行导出） |
| 7 | AI 管道 / 事务 / 语义选择器 / SDF + Surface Nets |
| 8 | 落到引擎真实类型与 CLI（EditableMesh / MeshGpuResource / yama model） |

至此：所有渲染路径收敛到同一份 `UIRenderList`，所有几何路径收敛到同一份 `YMMesh`，
引擎、CLI、编辑器、UI 视口共用一条几何管线，且仍是零第三方建模依赖。
