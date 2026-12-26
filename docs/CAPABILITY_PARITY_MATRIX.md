# 能力面对照矩阵（Godot 功能面 ↔ Yama 静态证据）

> 由 `scripts/gen_parity_matrix.py` 生成；数据快照 `docs/capability_parity_matrix.json`。
> 单一数据源：注册表清单（typeof 登记）、两层执行清单（真实执行）、有效代码台账（A1a/A1b/A2 行数）。

## 基准的诚实说明

- **Godot 5.0 尚未发布且无官方时间表**：官方发布策略明确写下「4→5 无具体时间表，只在技术上需要破坏兼容性时才做」；
  社区的共识也是「5.x 还很远」。仓库里与 5.0 相关的只有 breaking-change 政策提案，不是功能清单。
- 当前可核对基准是 **Godot 4.x 官方功能面**：4.8-stable（2026-12-10）为最新稳定版，4.9-dev1（2026-12-23）为开发快照；
  功能分组取自官方 features / list_of_features / 官网首页（节点与场景、脚本与 GDExtension、专用 2D、3D 渲染与三渲染器、
  着色器、动画、物理、导航、音频、国际化、Profiler、多人网络、跨平台编辑器、XR、导出与资产工具）。
- 因此本矩阵**不宣称「与 Godot 5.0 打平」**；它只回答：在这些可核对的功能面上，Yama 有多少静态证据、哪些还是空白。

## 证据口径（不是能力等价）

| 字段 | 含义 |
| --- | --- |
| `registry` | `SubsystemRegistry.cs` 中 typeof 登记的条目数（登记面，A2 的来源） |
| `execution` | `SubsystemExecutionPlan.cs` + `SubsystemExecutionDeep.cs` 中真实执行/实例化/方法调用条目数 |
| `a1a` | 业务/框架原生调用链行数（审计强分级） |
| `a1b` | 执行驱动链行数（能力自检/运行时引导真实执行，单列披露） |
| `a2` | 仅登记表面引用的行数（登记不等于能力） |
| `state` | `executed`（有真实执行证据）/ `registered`（只有登记）/ `gap`（两者皆无） |

静态证据 ≠ 运行时画质、帧率、生产可用性；GPU 主管线端到端、性能与出图基线、生产编辑器与导出矩阵仍缺。

## 汇总：18 组中 **18 组**有真实执行证据，**0 组**为缺口

| 功能面组 | Yama 域 | 登记 | 真实执行 | A1a | A1b | A2 | 状态 |
| --- | --- | ---: | ---: | ---: | ---: | ---: | --- |
| `NodeSceneSystem` | `Gameplay`, `GameFramework`, `Runtime`, `Core` | 120 | 95 | 55204 | 233728 | 359 | `executed` |
| `ScriptingLanguages` | `Scripting`, `VisualScript`, `CodeEditing` | 12 | 18 | 23681 | 1978 | 0 | `executed` |
| `NativeExtension` | `PluginSystem`, `DCC`, `Projects` | 25 | 23 | 10008 | 1879 | 126 | `executed` |
| `Dedicated2D` | `Cel2D`, `UI` | 46 | 50 | 15022 | 3345 | 0 | `executed` |
| `3DRendering` | `Rendering`, `RHI`, `Vulkan`, `MicroCluster` | 292 | 121 | 107501 | 22558 | 2403 | `executed` |
| `RendererVariants` | `Rendering`, `Vulkan`, `Platform` | 282 | 120 | 98047 | 22845 | 2403 | `executed` |
| `ShaderAuthoring` | `Rendering`, `Scripting` | 217 | 115 | 84550 | 17331 | 2403 | `executed` |
| `AnimationEditor` | `Animation`, `Skinning`, `Character` | 43 | 20 | 26970 | 4306 | 43 | `executed` |
| `Physics3D2D` | `Physics`, `Reality` | 100 | 74 | 63036 | 10570 | 322 | `executed` |
| `NavigationPathfinding` | `AI`, `NPC` | 96 | 43 | 40923 | 4793 | 706 | `executed` |
| `AudioBusEffects` | `Audio` | 83 | 32 | 27491 | 4819 | 0 | `executed` |
| `Internationalization` | `Localization` | 19 | 12 | 4110 | 1858 | 0 | `executed` |
| `ProfilerDebugger` | `Diagnostics`, `Testing` | 32 | 8 | 6769 | 1574 | 3545 | `executed` |
| `MultiplayerNetworking` | `Network` | 13 | 18 | 24653 | 2216 | 0 | `executed` |
| `CrossPlatformEditor` | `Editor`, `Platform`, `Input` | 45 | 16 | 41357 | 4183 | 3392 | `executed` |
| `XRTools` | `Platform`, `RHI` | 37 | 4 | 13636 | 3113 | 0 | `executed` |
| `ExportAndPackaging` | `Build`, `Assets`, `Memory` | 83 | 23 | 37149 | 8843 | 0 | `executed` |
| `AssetAndContentTools` | `Assets`, `Modeling`, `Particles`, `DataSystem` | 94 | 33 | 50645 | 11313 | 0 | `executed` |

## 缺口（如实保留）

- 无：18 组均有真实执行证据（**仍不等于能力打平**，见上文口径）。

## 提供的可核对入口

| API | 作用 |
| --- | --- |
| `Items()` / `TryGet(string, out)` | 逐组证据 |
| `Gaps()` / `Coverage()` | 缺口与组级覆盖率 |
| `StrongLinesTotal()` | A1a + A1b 合计（按组求和，组间域可重叠，故与全仓审计值不同） |
| `Verify(out reason)` / `Diagnostics()` | 自校验与诊断串 |

## 再生

```bash
python3 scripts/gen_parity_matrix.py
python3 scripts/effective_code_audit.py
```
