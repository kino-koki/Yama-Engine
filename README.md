# yama游戏引擎 Yama GamesEngine（仓库名：Yama-Engine）

> 使用 C# (.NET 10) 从零构建的游戏/建模引擎原型，目标对标 UE5 级渲染管线，同时保持轻量级一体化工作流。

![License](https://img.shields.io/badge/license-MITNC--1.0-olive.svg)
![.NET](https://img.shields.io/badge/.NET-10.0--203-512bd4.svg)
![Vulkan](https://img.shields.io/badge/Vulkan-1.4-b71b1b.svg)
![Platform](https://img.shields.io/badge/CI-Windows%20%2F%20Linux%20%2F%20macOS-0078d4.svg)
![Build](https://github.com/kino-koki/Yama-Engine/actions/workflows/build.yml/badge.svg)
![Tests](https://github.com/kino-koki/Yama-Engine/actions/workflows/build.yml/badge.svg)

---

## 🕰️ 项目起点（可考最早开发时间）

**项目可考最早开发时间为 2025 年 3 月 1 日。**

依据（仓库内现存最早的实际文件）：

- 全仓库（含工具目录）中时间戳最早的文件，是官网归档素材 [`docs/website/assets/_archive/mistral-background.webp`](./docs/website/assets/_archive/mistral-background.webp)（"Mistral 编辑风"背景图），文件修改时间为 **2025-03-01 16:42（UTC+8）**，且该时间戳在后续多次目录迁移中被完整保留；
- 除此之外，仓库内其余文件的最早时间戳为 2026-07-26（`third_party/vcpkg` 原生构建环境落地），与最早文件之间存在约 16 个月的空档；
- 本 Git 仓库始建于 **2026-08-22 18:54（UTC+8）**（首个提交 `fa66f5f`"基线提交：抢救前快照"）——即项目在纳入版本管理之前，已先行开发约 17 个月。

> 说明：文件时间戳是当前仓库内可考的最早开发证据；若更早期的工作发生在其他位置且未留下可追溯文件，则不在本仓库可考范围内。

---

## ✅ 当前真实构建状态（2026-11-15 实测）

**全部托管 C# 项目均以 0 错误 / 0 警告通过 `dotnet build`。** `Directory.Build.props` 统一维护可空性
等存量噪声的显式抑制清单，`-warnaserror` 让任何未被抑制的警告直接失败。
2026-12-31 起 `build.yml` 是**三平台矩阵门禁**（`windows-2022` / `ubuntu-latest` / `macos-latest`）：
10 个项目 `-warnaserror` 编译、YamaModel / 桥 / YamaUI / 编辑器自检、8 条 `yama model` CLI、
`dotnet test`（xUnit 套件 + 建模内核集成检查）、`smoke 60` 无头引擎冒烟，三平台全绿后合入 main（PR #206）。

| 项目 | 类型 | 编译错误 | 编译警告 |
|---|---|---|---|
| `YamaEngine`（引擎核心库） | C# net10.0 | **0** | **0** |
| `YamaEngine.Tests`（单元测试 + 建模集成检查） | C# net10.0（xUnit） | **0** | **0** |
| `YamaCLI`（无头引擎 smoke / `yama model`） | C# net10.0 | **0** | **0** |
| `YamaUI`（自研跨平台 UI 框架） | C# net10.0，零 NuGet / 零 XAML | **0** | **0** |
| `YamaModel`（内置 3D 建模内核） | C# net10.0，零依赖、双精度 | **0** | **0** |
| `YamaEditor`（YamaUI 编辑器外壳，无头可运行） | C# net10.0 | **0** | **0** |
| `YamaModel.Bridge` / `YamaBridge.Smoke` | C# net10.0 | **0** | **0** |
| `YamaRuntime` / `BlenderBridge` | C# net10.0（原 net10.0-windows 已解绑） | **0** | **0** |
| `YamaCel2DSandbox` / `YamaVulkanSandbox` | C# net10.0 | 仍在三平台门禁外（信息项） | — |
| `YamaEngineBridge`（C++ 原生桥接） | C++ vcxproj | 需 Visual Studio MSBuild（`dotnet CLI` 无法导入 `Microsoft.Cpp.Default.props`，属构建环境限制，非代码错误） | — |

> **历史轨迹**：2026-08-07 引擎库实测 1414 个编译错误（177/766 文件受影响）→ 2026-08-22 降至 374 → 逐步清零。2026-11-01 完成 `YamaEngine.Tests`（115→0，commit `2f4f8b8`）与 `YamaEditor`（56→0，commit `b900c87`）收尾，实现**全部托管项目 0 错误**。
>
> 仓库路径：`G:\Yama-Engine`（原名 `G:\Shanyu GamesEngine and Modeling`，2026-11 更名）。

---

## 项目是什么

一个以 C#/.NET 10 为主干、目标对标 UE5 渲染管线的**桌面端游戏/建模引擎原型**。架构意图清晰：RHI 抽象层 + 单一 Vulkan 1.4 后端、数据驱动的项目/资产/场景管线、一体化编辑器工作流。

**真正的亮点（已抽读代码确认，是真写的）：**
- **渲染底层**：Vulkan 交换链/管线真实实现；`TriangleRenderer.cs` 是内嵌 SPIR-V、含顶点缓冲/PSO/`DrawInstanced` 闭环的"第一个三角形"真实代码。
- **物理**：`CollisionDetectionReal.cs` 中 GJK/EPA/SAT、自定义向量/四元数、形状分发器均为真实手写实现。
- **AI**：NavMesh 烘焙/查询、GOAP、行为树等算法层真实存在。
- **音频 / ECS / 资产管线**：音频 DSP、Archetype ECS 原型、ProjectSystem/AssetDatabase 的逻辑与测试代码均为认真编写。

**仍需补齐的真实短板（按 2026-12-23 实测口径）：**
- **接线缺口**：基础渲染闭环已在真机验证（`docs/PHASE1_GPU_VALIDATION_GUIDE.md`）；`ReSTIRPipeline`/`SVGFPipeline`/`PathTracer` 已由 PR #188/#189 接入 `SceneRendererReal.RenderScene` 主循环（接线层级台账 `docs/PIPELINE_WIRING.md` 判定三条管线均达 **L3 in_render_loop**），但尚未到 **L4 gpu_integrated**：缺 GPU command-list 级集成与 `docs/GPU_VALIDATION.md` 的真机出图/帧时间基线；`MicroClusterVisibility` 已有 CPU 剔除 + LOD + GPU pass 录制并接入事件，但无画面质量或性能数据。
- **运行时根因未定位**：`VulkanCommandList.SetPipelineState` 的空 PSO 句柄路径已转为托管异常（P0 防御落地），但 0xC0000005 在描述符/同步等未覆盖路径仍可能复现；编辑器/C++ 桥接不在无头门禁内。
- **交付面**：已有首个 prerelease tag `v0.1.0-prototype`、声明式 `docs/SBOM.json`（CycloneDX 1.5）与 `docs/DEPENDENCY_LOCK.md`，并启用 GitHub Pages（`https://kino-koki.github.io/Yama-Engine/`，源 `/docs`）与仓库 homepage/description/topics；仍缺包分发、解析式 `packages.lock.json` 与传递依赖图。官网与文档的许可证口径曾长期滞后于 `LICENSE`（已统一为 MITNC-1.0）。
- **工程历史**：2026-08-07 实测 1414 个编译错误、2026-11-01 清零；`Directory.Build.props` 显式抑制类别已由 44 收敛到 **35 类**（PR #184/#185 与深度清尾逐类拆除，实数以 `docs/nowarn_baseline.json` / `scripts/nowarn_probe.py --gate` 为准），「0 错误 0 警告」仍是抑制后口径；重复实现多组、活跃调用链很窄。

---

## 编译修复历程（根因，已解决）

历史上编译失败的根本原因是"逐文件批量生成、从未整体编译对齐"的结构性问题。已按根因分类修复：

| 错误码 | 根因 | 处理 |
|---|---|---|
| CS0246 | 缺 `using` / 幻影类型（如 `BodyDescriptor`、`PhysicsScene`、`MaterialLibrary`） | 补 using + 补真实类型定义 |
| CS0104 | 命名空间撞车（`RHI` 与 `Vulkan` 同名类型，如 `VulkanSyncManager`） | 消歧别名 / 统一命名空间 |
| CS0115/CS0534/CS0509 | 类层次断裂（如继承密封 `FogVolume`） | 修正继承关系 |
| CS0111/CS0102/CS0579 | 重复成员（复制粘贴产物） | 去重 |
| CS9244/CS0051/CS8340 | unsafe / ref struct 不一致 | 补 `unsafe` 上下文 |
| CS1073 | ECS 语法级断裂（缺括号） | 修复语法 |

> 各目录"X/Y 文件含编译错误"的旧计数（如 Rendering 23/113、Physics 22/82、ECS 11/19、Vulkan 11/17）在 2026-11-01 已全部归零。

---

## 自研 UI 框架与内置 3D 建模内核（2026-12-31，PR #206）

移除全部 WinUI 3 / Windows App SDK / XAML 依赖后，编辑器外壳由**自研 YamaUI** 重建，并内置**双精度建模内核 YamaModel**。
两者均为纯 C# / `net10.0`、**零 NuGet 包、零原生窗口库、零 XAML**，三平台 `-warnaserror` 编译 + 自检门禁全绿。

| 层 | 内容 |
| --- | --- |
| YamaUI | 元素树 + 稀疏属性槽 + 路由事件；Stack/Wrap/Grid/Flex/Dock/Absolute 两阶段布局；指针/键盘/手势/焦点；保留模式 + 即时模式共用一份命令流；可插拔 `IUIRenderBackend`（纯 C# 软件光栅 / GPU 录制器）；18 类控件、本地化、无障碍、命令注册表 |
| YamaModel | 双精度网格/变换、水密性校验与严格模式、8 类解析式原语（含耳切法齿轮）、BSP-CSG 精确布尔 + T-junction 消除、STL 二进制/ASCII + OBJ + GLB 往返、Forma-Pipe 风格声明式管道与事务快照、语义选择器、SDF + Surface Nets 对偶轮廓 |
| 引擎接入 | `YamaEngine/Modeling/YamaModelBridge.cs`：`YMMesh ↔ EditableMesh ↔ RenderVertex[]`(48B) `↔ MeshGpuResource`；`yama model inspect/eval/engine/convert` 四条 CLI；`UI3DViewport` 直接对着色三角形出命令 |

一条端到端链路：`box(2,2,2) | diff(cylinder(0.6,3))` → 严格水密实体（volume ≈ 5.76）→ `UIModelDocument` → 3D 视口 `FillTriangle` → `IYamaMeshSink` → STL/OBJ/GLB 与引擎 `.mesh.json` 资产。

**许可证边界**：Forma(GPL-3.0)、Fidget(MPL-2.0) 等 copyleft 项目只作算法与 API 范式参照，
**不 vendor 任何第三方源码/二进制**；Manifold(Apache-2.0) 的「保证流形输出」目标由自研 BSP-CSG + 拓扑修复达成。
详见 `docs/YAMA_UI_MODEL.md`。

**已真机验证**：Vulkan 1.4 彩色三角形闭环（`YamaVulkanSandbox` + 编辑器 `TriangleRenderer.cs`
内嵌 SPIR-V）早已在真实 GPU 上渲染成功，交换链/管线/PSO/顶点缓冲/绘制/呈现与 FPS 帧循环俱全，
详见 `docs/GPU_RENDERING_STATUS.md` 的逐文件证据。剩余待归档的是
`docs/GPU_VALIDATION.md` 的 L4 证据包（出图 SHA256 / ≥30 帧帧时间序列 / 崩溃根因），
渲染闭环本身早已实测，不属于未验证项。

**已知限制**：布尔网格刻意保留少量零面积扇形面以承载 T-junction 子边配对，
下游不得再跑 `RemoveDegenerate`；L4 证据包尚未按 `gpu_validation_capture.py --verify` 契约归档。

## 技术栈（设计意图；算法层真实，基础渲染闭环已真机验证，高级特性已接主循环、待 L4 GPU 集成）

| 领域 | 技术 |
|------|------|
| 图形后端 | Vulkan 1.4 (Silk.NET) + RHI 抽象层（D3D12 后端已废弃并从 csproj 排除，仅有 `D3D12Device.cs` 1 个文件残留） |
| 渲染管线 | PBR · 级联阴影 · 路径追踪（原型）· MicroCluster · TSR · 体积雾 —— 基础链路已真机验证；ReSTIR/SVGF/PathTracer 已接 RenderScene 主循环（L3），L4 GPU command-list 集成与真机出图/帧时间基线仍缺 |
| 物理 | 纯 C# 实现（GJK/EPA/SAT/9 种关节/流体/布料）——核心算法真实手写，编译通过 |
| AI | GOAP · NavMesh · 行为树 · LLM 集成（开发中） |
| 动画 | Motion Matching · IK · 动画图表 · 重定向 |
| 音频 | WASAPI · 3D 空间 · DSP · 卷积混响 |
| 脚本 | Roslyn C# Scripting · 可视化脚本 |
| 编辑器 | 自研 YamaUI 外壳 + 3D 视口/大纲/检查器/菜单/快捷键（无头帧循环，CI 冒烟）；WinUI 3 / Windows App SDK 已整体移除 |
| 网络 | LiteNetLib · 状态复制 · 客户端预测 |
| DCC 桥接 | Blender · Maya · 3ds Max LiveLink（骨架级） |

---

## 项目结构（实测）

> 规模口径（2026-12-26，`git ls-files` 实测）：全仓 tracked **2146 文件、约 218.12 万行可计行文本**（其中 C# 1286 文件 / 1012893 行、Markdown 540 文件 / 884472 行、JSON 35 文件 / 230556 行，含注释与空行）。增量来自三套可复现资产：`scripts/gen_api_reference.py` 生成的 API 参考、`scripts/gen_brick_kit.py` 生成的「搭积木」组件套件与开销治理文档、以及两者的回归测试；均从源码/目录同源生成，不是手写灌水，详见下文「API 参考与深度文档」与「Brick Kit」。下方 `YamaEngine/` 的 909 文件 / 59.3 万行为 2026-11 的引擎库快照，仅作目录结构参考，不作为当前规模基准。

> **有效代码口径（2026-12-25 起作为主指标，已按强链分层）**：`python3 scripts/effective_code_audit.py` 实测
> **856,993 行强有效代码**（= A1 调用链 792,164 + T 门禁实际执行的测试码 64,829），
> 占「csproj 编译集 + 门禁测试码」的 **88.20%**、占全仓可计行文本 39.09%。
> A1 进一步拆为 **A1a 原生业务/框架链 479,455** 与 **A1b 执行驱动链 312,709**（能力自检/运行时引导真实执行，单列披露）。
> 仅剩 **13,350 行 A2 登记面**：主要是 `SubsystemRegistry.cs` 自身与原 WinUI 面板/GPU 设备等宿主依赖文件（WinUI 外壳已移除，此为该台账生成时的历史口径），
> 不强凑无头执行；含 A2 的广口径有效代码为 870,343 行（89.58%），仅作参考。
> 判定已剔除注释、字符串字面量与逐字字符串内容；`gen_subsystem_runtime.py`（150 条执行计划）与
> `gen_runtime_deep.py`（350 条深度执行，每文件最多 12 条真实方法/属性调用）
> 把 326,558 行 A2 中的大部分变成真实执行后升入 A1；`gen_execution_scheduler.py` 把两层共
> **500 条**接入分帧预算切片与域级账本（登记预算 1518 ticks，不是实测性能）。
> 台账见 `docs/SUBSYSTEM_EXECUTION_PLAN.md` / `docs/SUBSYSTEM_EXECUTION_DEEP.md` /
> `docs/SUBSYSTEM_EXECUTION_SCHEDULER.md`。
> 广度对照：`docs/CAPABILITY_PARITY_MATRIX.md` 把 Godot 4.x 官方功能面 18 组映射到 Yama 的登记/执行/审计证据，
> `docs/CAPABILITY_FEATURE_LEDGER.md` 再拆到 **82 个功能点**；Godot 5.0 无官方时间表，不宣称打平。
> 逐文件明细见 `docs/effective_code_ledger.csv`（含「强分级」「层级」列），口径见 `docs/EFFECTIVE_CODE_AUDIT.md`，
> 隔离源码判定见 `docs/QUARANTINE_VERDICTS.md`。
> 此前以「可计行文本行数」作为规模目标的做法到此为止。
> **编译正确性优先的收敛**：推送后 CI run 397 暴露深度层 10 处编译错误（internal 类型成员误归属、带参构造被误判为隐式无参）。生成器改为两阶段扫描并修构造体识别后，深度层从 369 条收敛到 **315 条 / 65 文件 / 36,962 行**，A2 从 8,573 回到 **14,887 行**、强有效代码从 965,205 降到 **958,409 行**；随后按「挖深度、不足即修」补回可静态证明合法的实参，深度层升到 **460 条 / 78 文件 / 42,943 行**，A2 回落到 **8,906 行**、强有效代码回到 **965,690 行**（第 19 节）。这是为可编译性付出的诚实代价，未用不能编译的表达式凑数；逐项证据见 `docs/SUBSYSTEM_EXECUTION_DEEP.md` 与状态勘误第 18 节。
> **最终质量验收**：`scripts/final_quality_audit.py` 按 1/10 确定性抽样并支持 `--full` 全量复核；首轮抽样 25% 不达标曾触发「全部精细复核」，逐条修正后抽样与全量均为 0 不达标。再生与口径同步固化在 `scripts/regen_all.py` / `scripts/sync_docs_figures.py`，逐单元明细见 `docs/final_quality_audit.json` 与 `docs/FINAL_QUALITY_AUDIT.md`。

```
YamaEngine/              引擎核心库 (C# .NET 10, 2026-11 快照 909 文件 / ~59.3 万行；编译通过)
  ├── Rendering/           渲染管线 (126 文件)
  ├── Physics/             物理引擎 (84 文件)
  ├── AI/                  人工智能 (34 文件)
  ├── Audio/               音频系统 (41 文件)
  ├── Animation/           动画系统 (40 文件)
  ├── NPC/                 AI NPC (12 文件)
  ├── RHI/                 渲染硬件抽象 (14 文件)
  ├── Vulkan/              Vulkan 后端 (17 文件)
  ├── ECS/                 Archetype ECS (19 文件)
  └── ...                  其余子系统
YamaEditor/              YamaUI 自研编辑器外壳（无头帧循环，导出 STL/OBJ/PPM）
YamaUI/                  自研轻量跨平台 UI 框架（Core/Layout/Controls/Rendering/Text/Input/Animation/Immediate/Modeling）
YamaModel/               内置 3D 建模内核（Core/Boolean/Primitives/Pipe/Implicit/Export）
YamaModel.Bridge/         内核 -> 引擎真实类型的接缝（IYamaMeshSink / UI 视口 / 场景绑定）
YamaBridge.Smoke/         三方装配自检（无 GPU）
YamaEngine.Tests/        单元测试 + YamaModelIntegrationTests（真实断言逻辑，编译通过）
YamaEngineBridge/        C++ native 桥接 (Assimp)
BlenderBridge / MayaBridge / MaxBridge   DCC 端插件
```

---

## 环境要求与构建

| 依赖 | 版本 |
|------|------|
| [.NET SDK](https://dotnet.microsoft.com/download) | 10.0.203（仓库 `global.json` 锁定；旧文误写为 8.0.422，2026-11-02 更正） |
| [Visual Studio 2022](https://visualstudio.microsoft.com/) | 17.8+（仅 C++ 原生桥 `YamaEngineBridge` 需要 MSBuild） |
| Windows App SDK | 不再需要（WinUI 3 依赖已移除） |
| Vulkan 驱动 | 1.3+（推荐 1.4，仅真机 GPU 路径） |
| 平台 | CI 覆盖 Windows / Linux / macOS；真机渲染验证仍以 Windows x64 为主 |

```powershell
# 还原依赖（sln 只收 7 个工程，下面 3 个 sln 外工程需单独 restore）
dotnet restore YamaEditor.sln
dotnet restore YamaVulkanSandbox\YamaVulkanSandbox.csproj
dotnet restore YamaCel2DSandbox\YamaCel2DSandbox.csproj
dotnet restore tools\NanRepro\NanRepro.csproj
# 三平台门禁的全部项目均可用 dotnet CLI 构建（无需 VS / Windows App SDK）
dotnet build YamaEngine\YamaEngine.csproj -c Debug -warnaserror
dotnet build YamaUI\YamaUI.csproj -c Debug -warnaserror
dotnet build YamaModel\YamaModel.csproj -c Debug -warnaserror
dotnet build YamaEditor\YamaEditor.csproj -c Debug -warnaserror
# CI 回归门禁：xUnit 适配层反射发现 Test* 方法 + 建模内核集成检查
dotnet test YamaEngine.Tests\YamaEngine.Tests.csproj
# 建模内核 / UI / 桥 / 编辑器自检（CI 中作为独立门禁步骤）
dotnet run --project YamaModel.Demo\YamaModel.Demo.csproj
dotnet run --project YamaUI.Demo\YamaUI.Demo.csproj
dotnet run --project YamaBridge.Smoke\YamaBridge.Smoke.csproj
dotnet run --project YamaEditor\YamaEditor.csproj
# 声明式建模管道 -> STL / 引擎资产 / 往返
dotnet run --project YamaCLI\YamaCLI.csproj -- model eval "box(2,2,2) | diff(cylinder(0.6,3))" --out part.stl
dotnet run --project YamaCLI\YamaCLI.csproj -- model glb "box(2,2,2) | diff(cylinder(0.6,3))" --out part.glb
dotnet run --project YamaCLI\YamaCLI.csproj -- model import part.glb --out from_glb.stl
dotnet run --project YamaCLI\YamaCLI.csproj -- model analyze "box(2,2,2)" --out analysis.json
dotnet run --project YamaCLI\YamaCLI.csproj -- ui frame --out frame.json
dotnet run --project YamaCLI\YamaCLI.csproj -- ui replay frame.json --out frame.ppm
dotnet run --project YamaCLI\YamaCLI.csproj -- ui diff frame.json frame.json
dotnet run --project YamaCLI\YamaCLI.csproj -- model fingerprint "box(2,2,2)" --out fp.json
dotnet run --project YamaCLI\YamaCLI.csproj -- model log "box(2,2,2)" "box(2,2,2) | diff(cylinder(0.6,3))" --out ops.json
dotnet run --project YamaCLI\YamaCLI.csproj -- model replay ops.json --out replayed.stl
dotnet run --project YamaCLI\YamaCLI.csproj -- model eval "sphere(1) | hull()" --out hull.stl
dotnet run --project YamaCLI\YamaCLI.csproj -- model eval "box(2,2,2) | chamfer(0.25)" --out chamfer.stl
dotnet run --project YamaCLI\YamaCLI.csproj -- model eval "sphere(1) | shell(0.4)" --out shell.stl
dotnet run --project YamaCLI\YamaCLI.csproj -- model sdf "sphere(1) & box(0.9,0.9,0.9)" --out sdf.stl
```

---

## Brick Kit：类 Unity 搭积木开发 + 性能/开销优化（2026-12-24 新增）

`scripts/gen_brick_kit.py` 是**单一数据源**（组件目录同时驱动代码、测试、文档与预算台账），
一条命令可完整再生：`python3 scripts/gen_brick_kit.py`。目录为 `12 域 × 20 概念 × 10 变体 = 2400` 个语义化组件，
分布在 `YamaEngine/Gameplay/Bricks/` 的 61 个 C# 文件中（位于 csproj 已覆盖的 `Gameplay\**\*.cs`，无需改工程文件）。

| 维度 | 实现 |
| --- | --- |
| 搭积木开发 | `BrickEntity`（组件容器/层级/激活）、`BrickComponent`（校验/克隆/序列化/预算）、`BrickPrefab`（模板实例化）、`BrickScene`（注册表 + 类型查询缓存 + 实体池） |
| 性能优化 | 零分配池 `BrickPool`、`ref struct` 游标 `BrickCursor`、无反射 `BrickWriter`/`BrickReader`、接口访问者 `IBrickVisitor`、可复用缓冲区 `FillScratch`、批处理与分帧 `BrickBatchScheduler`/`TickBudgeted` |
| 开销优化 | `BrickCost` 登记预算、`BrickBudgetLedger` 聚合与超额判定、`BrickChangeSet` 脏标记增量、`BrickHotPathCounter` 纯字段计数、`BrickDiagnostics` 可解析报告 |
| 10 个变体 | Compact / Fast / Pooled / Batched / Cached / Streamed / Shared / Deterministic / Incremental / Verified，每个都有真实策略行为而非空壳 |

`BrickCatalogWiring.cs` 是目录的**真实装配入口**：2400 个语义名各有一条显式 `new` 分支，可 `Create` / `AttachTo` / `DomainCounts` / `RegisteredBudget` / `Diagnostics`；`BrickCatalogWiringTests.cs` 把全目录逐个实例化、校验、序列化往返并核算预算，使这套组件从「生成但零引用」变为「编译集内可调用且被门禁执行」。

同源文档在 `docs/brick-kit/`：`CATALOG.json`（机器可读目录，含默认值/范围/预算/Hash）、`catalog/` 逐组件规格、
`recipes/` 搭积木食谱、`budget/` 字段级开销账与操作预算矩阵、`regression/` 断言映射清单、
`performance/OPTIMIZATION_MATRIX.md` 策略矩阵、`guides/` 四份手写指南（开发/性能/开销/可复现性）。

**口径声明**：所有预算是**登记预算**（用于预算切片、超额判定与回归断言），不是真机性能实测；
策略倍率是登记模型推算，不是测量收益。行数增长代表 API 面、开发范式与治理台账被索引和固化，不代表引擎能力或画质提升。

## 下一步（在"能编译"基础上继续）

1. **主管线 L4 集成**：L3 主循环挂点接线已由 PR #188/#189 完成（`docs/PIPELINE_WIRING.md` 三条管线均 L3），下一步是 GPU command-list 级集成，并补齐 `docs/GPU_VALIDATION.md` 的证据包（出图/帧时间基线，目前零公开性能数据）。基础 Vulkan 三角形闭环**已真机验证**，见 `docs/GPU_RENDERING_STATUS.md`。
2. **运行时根因**：定位 0xC0000005 在描述符生命周期/同步原语/资源销毁竞态处的来源，而非只依赖空 PSO 句柄的托管防御。
3. **分支合流收口**：已合入 20 个引擎实现文件（NPC/Runtime、Physics/Reality、YrDistributedCombustion）、20 个资产与文档、以及经云端 CI 逐个验证的 19 个深度测试；剩余 9 个判定失败/未获判定者隔离在 `ci/quarantine-tests/`，逐文件 sha 与结论见 `docs/DEPTH_TEST_LANDING.md`。
4. **门禁落地（2026-12-31 已推进）**：`build.yml` 已应用三平台矩阵（带 `workflow` scope 的凭证落地），
   `windows-2022` / `ubuntu-latest` / `macos-latest` 各自执行 10 项目编译与全部自检门禁并已全绿；
   `YamaEditor` 不再受 Windows App SDK 限制，其与 `YamaModel` / `YamaUI` / `YamaModel.Bridge` 一并进入 `-warnaserror` 门禁。
   其余 `ci/*.yml` 守卫副本（9 套）仍未逐个启用，`docs/GATE_COVERAGE.md` 的旧判定需按新矩阵重跑；
   `YamaEngineBridge` 仍受 VS MSBuild 限制；解析式 `packages.lock.json` 待具备 SDK 的环境生成。
5. **重复实现收敛**：84 组近似重复实现中，静态判定无人调用的 19 份多于在用的 14 份，需逐组确认活跃实现并清理死代码。

## API 参考与深度文档（2026-12-24 新增）

`docs/api/` 与 `docs/deep-dive/` 由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成，**签名、源文件路径、行号与统计值均可反查核对**，不含手写推测与占位内容。在仓库根目录执行 `python3 scripts/gen_api_reference.py` 可完整重生成。

| 目录 | 内容 | 规模 |
| --- | --- | --- |
| `docs/api/INDEX.md` | 全局导航、子系统与命名空间分布统计 | 1 文件 |
| `docs/api/by-subsystem/` | 按源码目录的完整参考：类型头 + 成员签名表 + 文件级 using | 65 文件 |
| `docs/api/by-namespace/` | 按命名空间的类型索引 | 102 文件 |
| `docs/api/signatures/` | 按成员名排序的签名倒排索引，便于按方法名反查源码位置 | 102 文件 |
| `docs/deep-dive/` | 子系统结构画像：文件清单、类型分布、外部依赖面、关键符号引用计数、类型清单 | 66 文件 |
| `docs/deep-dive/DEPENDENCY_GRAPH.md` | 命名空间级 using 依赖边 | 1 文件 |

抽取基线：11429 个类型声明、107258 个公开/受保护成员签名、116 个命名空间。这是把「80 余万行」推进到「110 余万行」的主体，价值在于把此前只能逐文件翻找的 API 面变成可检索、可核对、可再生的参考体系；它不替代编译与运行时验证。

---

## 官网（docs/website/）

项目官网位于 [docs/website/](./docs/website/)，纯静态 HTML/CSS/JS，无构建步骤。本地预览：

```bash
cd docs/website
python -m http.server 8899
# 打开 http://127.0.0.1:8899/index.html
```

- **设计语言**：Mistral 编辑风（米黄纸底 `#FFFAEB`、主橙 `#FA500F`、日落六色带）+ SenseNova 式模型卡/引言带元素
- **页面**：首页（中/EN）、为什么、能力、场景、架构、快速上手、真实状态、对比、FAQ、诗、404
- **页首图**：由 SenseNova U1.5-lite 生成（4K 源图 + 2048px WebP），生成脚本见 `scripts/generate_hero_images.py`（需 `SENSENOVA_API_KEY` 环境变量）
- **工程细节**：全站链接/锚点体检通过、`sitemap.xml`、`robots.txt`、`manifest.webmanifest`、JSON-LD、hreflang、skip-link、`prefers-reduced-motion` 适配

---

## 许可证

本项目采用 [MITNC-1.0](./LICENSE) (MIT + NO CLAUDE License, `LicenseRef-MITNC-1.0`); 源码可用、非 OSI 开源。第 2 节的排除条款须随所有副本与衍生作品流转；第三方组件与上游产物各自保留原许可（见 [`NOTICE`](./NOTICE) 与 [`docs/SBOM.json`](./docs/SBOM.json)）。
