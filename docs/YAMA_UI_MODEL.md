# YamaUI / YamaModel 能力台账（2026-12-31，PR #206）

> 本文是「移除 WinUI 3 → 自研轻量跨平台 UI → 内置高精度 3D 建模内核 → 三平台 CI 全绿」的事实台账。
> 口径以 `.github/workflows/build.yml` 的真实门禁为准；不宣称任何未在 CI 或真机验证过的能力。

## 1. 变更边界

| 项 | 之前 | 现在 |
|---|---|---|
| 编辑器外壳 | WinUI 3 + Windows App SDK 1.8 + XAML | 自研 YamaUI（保留模式 + 即时模式），无窗口库 |
| 编辑器/测试/运行时 TFM | `net10.0-windows10.0.19041.0` | `net10.0`（纯跨平台 TFM） |
| 建模能力 | 无 | 内置 YamaModel 双精度内核 + 声明式管道 + 引擎桥 |
| CI | 单 Windows job，3 项目 `-warnaserror` + xUnit | 三平台矩阵，10 项目编译 + 7 类真实门禁 |

删除 25 个 XAML / code-behind / manifest 文件；`Directory.Build.props` 的 DXC 拷贝加 Windows 条件；
`YamaEngine.sln` / `YamaEditor.sln` 重建。框架与内核均为纯 C# / `net10.0`、**零 NuGet 包**。

## 2. YamaUI 架构

一帧只产生一份 `List<UIRenderCommand>`；命令流可进软件光栅、合批器或 GPU 录制器。

- **Core**：`UIElement` 树、稀疏属性槽、冒泡/隧道/直接路由事件、脏标记、命中测试、主题与样式表、显式 Tick 调度器
- **Layout**：Stack / Wrap / Grid（固定·星号·Auto + 跨度）/ Flex / Dock / Absolute，两阶段 Measure-Arrange
- **Input**：指针捕获、悬停、点击/双击/长按/拖拽、Tab 焦点、快捷键、滚轮、文本输入
- **Rendering**：`IUIRenderBackend` 可插拔；`UIRenderBatcher` 按「同类型 + 同裁剪/透明度/纹理」合批；
  `UIVertexBuffer` / `UICommandBuffer`；`IUIGpuRecorder` 一行接缝；`UIDirtyRects`；`IUIFontProvider` 图集化；
  内置纯 C# 软件光栅（裁剪栈、ARGB 混合、圆角、描边、PPM 出图）
- **Text**：内置 5×7 ASCII 位图字体，测量/断行/对齐，不碰平台字体 API
- **Controls**：Window、Panel、Label、Button、TextBox、CheckBox、RadioButton、Slider、ProgressBar、
  ScrollViewer、ListBox、ListView（虚拟化）、TreeView、DataGrid、PropertyGrid、TabControl、MenuBar、
  Image、Splitter、Canvas、ToolTip、UI3DViewport
- **即时模式**：`UIImmediate` + ID 栈路径，与保留模式共用同一命令流/后端，可一帧混用
- **SDF 可观察性**：`YMSdfReport` 把表达式规范化指纹、网格内容指纹、采样参数与校验结论绑成结构化 JSON（`yama model sdf --report`），回读校验防篡改；`YMSurfaceNets` 对非有限场采样做边界净化（HR-N）
- **SDF 表达式前端**：`YMSdfExpr` 手写递归下降（原语 / 中缀 `& + | - ~` / 括号 / 变换组合 / 一元取反），文本 → 可组合隐式场 → 对偶轮廓网格；`Analyze/Describe` 给 AI 结构化统计，畸形输入抛带位置的专用异常；管道 `sdf("…", res=.., min=.., max=..)` 与 `yama model sdf` 接入
- **进阶建模算子**：`YMMeshOps2` 凸体边倒角（半空间交）与任意闭合网格 SDF 抽壳（对偶轮廓等值面），管道 `chamfer/shell` 接入；退化/非凸/非有限输入由红队断言守护
- **建模算子**：`YMMeshOps` 镜像 / 线性阵列 / 居中 / 增量式 3D 凸包，管道 `mirror/array/hull/center` 端到端接入；畸形与退化输入经红队断言守护
- **内容指纹 / 操作日志**：`YMFingerprint`（规范化几何 SHA256，几何等价判定）与 `YMPipeLog`（可复现脚本序列 + 逐步重放指纹校验），供 AI 迭代与结果复现
- **帧录制/回放**：`UIFrameReplay`（JSON 录制 / 字节保真回放 / Describe 统计串），`yama ui frame / replay / diff` 为 CLI 出口（JSON 录制、离线 PPM 出图、命令流差分），可离线诊断
- **生态**：零反射绑定、命令注册表、本地化、无障碍元数据、平台事件适配、11 种缓动

开源范式参照（**仅二次深度开发、不 vendor 源码**）：Dear ImGui(MIT) 的即时模式与 `ImDrawList→ImDrawData`、
Nuklear 的「输入状态进、绘制命令出」、Clay(zlib) 的渲染器无关指令数组；状态放实例稀疏字典、
ID 用栈路径、命令流与保留模式同源。

## 3. YamaModel 架构

双精度多面体内核，目标「保证流形输出」（呼应 Manifold Apache-2.0 的目标，C# 重写算法谱系）。

- **Core**：`YMMesh` / `YMVector3` / `YMMatrix4`，体积、法线、包围盒、邻格焊点、定向、校验报告
- **Boolean**：BSP-CSG 的 `ClipTo` / `Invert` / `Build` 组合，union / subtract / intersect / xor，
  经 `Weld → YMTJunctions.Remove → EnsureOutward` 收敛为水密网格
- **T-junction 消除**：只切分 faceCount==1 的边界边，已配对边不动；完整保留共线零面积扇形面，
  使相邻面沿同一组子边反向共享（boundary=0 / nonmanifold=0）。下游 `Weld` 支持 `removeDegenerate=false`，
  STL 导入与引擎往返均不得删这些面
- **Primitives**：Box / Sphere / Cylinder / Cone / Torus / Gear（耳切法凹多边形）/ Extrude / 旋转体
- **Pipe**：`YMPipe` 声明式文本、`YMPipeWorkspace` 事务快照与 `Inspect()`、`YMSelectors` 语义选择器、严格回滚
- **Implicit**：`YMSdf` + `YMSurfaceNets` 对偶轮廓 + `YMOrientation`
- **Export**：STL 二进制/ASCII、OBJ、GLB 2.0；二进制 STL 与引擎资产可往返

范式参照：Forma/Sculta(GPL-3.0) 的 Forma-Pipe / 事务式 MCP / 严格水密性、Fidget(MPL-2.0) 的表达式 tape、
Manifold(Apache-2.0) 的鲁棒布尔目标。**所有 copyleft 项目只作算法与 API 范式参照，不内置任何第三方源码、
二进制或 NuGet 包**，许可证保持 MITNC-1.0 干净。

## 4. 引擎接入（真实类型，非抽象桩）

```
YMPipe.Eval("box(2,2,2) | diff(cylinder(0.6,3))")
  -> YMMesh（严格水密校验，volume ≈ 5.76）
  -> UIModelDocument / UI3DViewport（FillTriangle 软件着色）
  -> YamaModelBridge.ToEditableMesh -> EditableMesh（引擎建模/资产系统）
  -> ToRenderVertices -> RenderVertex[] (48B) + uint[]
  -> MeshGpuResource（RHIDevice 上的 Vulkan 顶点/索引缓冲；同一套 RHI/Vulkan 设备路径已真机渲染出三角形）
  -> YMExporters（STL / OBJ / GLB / .mesh.json + .shmeta）
```

`YamaENGINE/Modeling/YamaModelBridge.cs` 由已有 `Modeling\**\*.cs` 规则自动编入，依赖单向无循环。
CLI：`yama model inspect|eval|engine|convert|glb|3mf|import|analyze`（glb 子命令导出 GLB 2.0 并回读校验 chunk 结构与体积）。

## 5. CI 证据（三平台全绿）

`.github/workflows/build.yml` 矩阵：windows-2022(x64) / ubuntu-latest(x64) / macos-latest(AnyCPU，arm64 runner)。
每平台执行：

1. 10 个项目 `Debug -warnaserror` 编译
2. `YamaBridge.Smoke`：YMMesh ↔ EditableMesh ↔ RenderVertex 三方装配
3. 8 条 `yama model` CLI（inspect / eval / engine / convert 往返 / glb 导出回读）
4. `YamaModel.Demo`：原语体积、布尔水密、齿轮、STL 往返、管道事务、选择器、SDF 闭合、导出
5. `YamaUI.Demo`：布局/命中/事件/文本/动画/软件光栅像素，以及 7 轮迭代自检（60 项）
6. `YamaEditor` 无头 3 帧 + 导出 STL/OBJ/PPM
7. `dotnet test`（xUnit 反射套件 + `YamaModelIntegrationTests` 21 组内核/桥/UI 检查）、`smoke 60`

失败时 pwsh 捕获完整输出为 `::error::` 注解并解析 TRX 报告失败用例名。
PR #206 共 42 次迭代提交、145 文件变更；合入 main 后三平台再次全绿。

## 6. 复现

```
dotnet build YamaUI/YamaUI.csproj -c Debug -warnaserror
dotnet build YamaModel/YamaModel.csproj -c Debug -warnaserror
dotnet run --project YamaModel.Demo
dotnet run --project YamaUI.Demo -- yama_ui_demo.ppm
dotnet run --project YamaBridge.Smoke
dotnet run --project YamaEditor -- 3
dotnet run --project YamaCLI -- model eval "box(2,2,2) | diff(cylinder(0.6,3))" --out part.stl
dotnet run --project YamaCLI -- model glb "box(2,2,2) | diff(cylinder(0.6,3))" --out part.glb
dotnet run --project YamaCLI -- model import part.glb --out from_glb.stl
dotnet run --project YamaCLI -- model analyze "box(2,2,2)" --out analysis.json
dotnet run --project YamaCLI -- ui frame --out frame.json
dotnet run --project YamaCLI -- ui replay frame.json --out frame.ppm
dotnet run --project YamaCLI -- ui diff frame.json frame.json
dotnet run --project YamaCLI -- model log "box(2,2,2)" "box(2,2,2) | diff(cylinder(0.6,3))" --out ops.json
dotnet run --project YamaCLI -- model replay ops.json --out replayed.stl
dotnet test YamaEngine.Tests/YamaEngine.Tests.csproj
```

## 7. 已知限制（不粉饰）

- **GPU 真机渲染已成功**：Vulkan 1.4 彩色三角形闭环与编辑器内嵌 SPIR-V 三角形早已在真实 GPU 上出图（逐文件证据见 `docs/GPU_RENDERING_STATUS.md`）。
  本框架/内核的几何数据经同一 `RHIDevice` 路径上传；三平台 CI 覆盖 `RenderVertex`(48B) 三方装配与无 GPU 命令流自检，
  尚未按 `gpu_validation_capture.py --verify` 契约归档 L4 证据包（出图 SHA256 / ≥30 帧帧时间序列 / 崩溃根因）。
- **零面积扇形面是设计契约**：承载 T-junction 子边配对；任何下游 `RemoveDegenerate` / 重复拓扑修复都会破坏水密性。
- **软件光栅是 5×7 位图 ASCII 字体**：非平台字体排版，复杂脚本/字距不在覆盖内。
- **SDF/GLB/3MF 面**：GLB 是最小单 mesh 导出（无材质/动画/多节点）；3MF 尚未实现。
- **台账口径**：`docs/effective_code_ledger.csv` / `CAPABILITY_*` 等旧台账仍按删除前的编译集生成，
  需在具备 SDK 的环境重跑 `scripts/regen_all.py` 同步，本文不擅自改写其实测数值。
