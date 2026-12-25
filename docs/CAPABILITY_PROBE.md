# 子系统能力探针（A2 → A1 真实激活台账）

> 由 `scripts/gen_capability_probe.py` 生成；输入是 `docs/subsystem_registry_manifest.json`
> 涉及的源码。目的是把「只被 typeof 登记」的实现，变成**编译集内真实执行的方法调用**。

## 为什么需要

`effective_code_audit.py` 的 A1/A2 分层显示：注册表让大量实现获得编译引用，但引用
只来自登记表面，属于 A2，不是业务/框架调用链。本探针从这些源码中筛出可证明安全的
public static 无参非 void 方法，生成 `SubsystemCapabilityProbe.cs` 逐个调用；
门禁测试逐个核对返回值。目标文件因此获得**非登记表面**的编译集引用，由 A2 升 A1。

## 安全筛选

- 方法体 ≤ 39 行、含 `return`；
- 不含循环、goto、递归调用，以及 IO / 网络 / 设备 / 时间 / 随机 / 线程 / 进程 / unsafe / lock / 控制台关键字；
- 只取顶层 public 类型的直接方法，跳过泛型类、嵌套类型与 `[Obsolete]`；
- **异常原样抛出**，由 dotnet test 判红；不吞异常、不降阈值、不伪造结果。

筛得 **25** 个探针，来自 **12** 个文件；跳过统计：{'含副作用或循环': 7, '过长': 5, '无return': 3}。

## 探针清单

| # | 方法 | 返回类型 | 文件 |
| ---: | --- | --- | --- |
| 0 | `YamaEngine.Audio.MetaSounds.MetaSoundPresets.SubBass()` | `MetaSoundGraph` | `YamaEngine/Audio/MetaSounds/MetaSoundPresets.cs` |
| 1 | `YamaEngine.Audio.MetaSounds.MetaSoundPresets.Pluck()` | `MetaSoundGraph` | `YamaEngine/Audio/MetaSounds/MetaSoundPresets.cs` |
| 2 | `YamaEngine.Audio.MetaSounds.MetaSoundPresets.NoisePerc()` | `MetaSoundGraph` | `YamaEngine/Audio/MetaSounds/MetaSoundPresets.cs` |
| 3 | `YamaEngine.Audio.MetaSounds.MetaSoundPresets.FilterSweep()` | `MetaSoundGraph` | `YamaEngine/Audio/MetaSounds/MetaSoundPresets.cs` |
| 4 | `YamaEngine.DCC.DccConnectorCatalog.CreateDefault()` | `DccConnectorCatalog` | `YamaEngine/DCC/DccConnectorCatalog.cs` |
| 5 | `YamaEngine.Diagnostics.FrameDebugger.GetCapturedFrames()` | `FrameSnapshot[]` | `YamaEngine/Diagnostics/FrameDebugger.cs` |
| 6 | `YamaEngine.Diagnostics.FrameDebugger.GetLastFrame()` | `FrameSnapshot?` | `YamaEngine/Diagnostics/FrameDebugger.cs` |
| 7 | `YamaEngine.Diagnostics.PerformanceMonitor.GetFrameReport()` | `string` | `YamaEngine/Diagnostics/PerformanceMonitor.cs` |
| 8 | `YamaEngine.ECS.DefaultSystemGroupSetup.CreateDefault()` | `RootSystemGroup` | `YamaEngine/ECS/ComponentSystemGroup.cs` |
| 9 | `YamaEngine.Bricks.BrickCatalogWiring.RegisteredBudget()` | `BrickCost` | `YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs` |
| 10 | `YamaEngine.Bricks.BrickCatalogWiring.Diagnostics()` | `string` | `YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs` |
| 11 | `YamaEngine.Gameplay.Full.GameplayBridge.CreateBridgedWorld()` | `GGameWorld` | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` |
| 12 | `YamaEngine.Gameplay.TargetingPresetFactory.CreateSelf()` | `TargetingConfig` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` |
| 13 | `YamaEngine.Gameplay.TargetingPresetFactory.GetAllPresets()` | `List<TargetingConfig>` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` |
| 14 | `YamaEngine.Gameplay.TargetingSystemBootstrap.Initialize()` | `GameplayTargetingSystem` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` |
| 15 | `YamaEngine.MicroCluster.MicroClusterComputeShaders.GetClusterCullCSSource()` | `string` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` |
| 16 | `YamaEngine.MicroCluster.MicroClusterComputeShaders.GetClusterRenderVSSource()` | `string` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` |
| 17 | `YamaEngine.MicroCluster.MicroClusterComputeShaders.GetClusterRenderPSSource()` | `string` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` |
| 18 | `YamaEngine.MicroCluster.MicroClusterComputeShaders.GetEdgeCollapseCSSource()` | `string` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` |
| 19 | `YamaEngine.MicroCluster.MicroClusterComputeShaders.GetImpostorRenderVSSource()` | `string` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` |
| 20 | `YamaEngine.MicroCluster.MicroClusterComputeShaders.GetImpostorRenderPSSource()` | `string` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` |
| 21 | `YamaEngine.MicroCluster.MicroClusterComputeShaders.GetAllShaderSources()` | `string[]` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` |
| 22 | `YamaEngine.Particles.GPUCurveSampler.GenerateSamplerHLSL()` | `string` | `YamaEngine/Particles/GPUParticleCompute.cs` |
| 23 | `YamaEngine.Rendering.DemoSceneGenerator.GenerateDemoScene()` | `List<DemoMesh>` | `YamaEngine/Rendering/DemoSceneGenerator.cs` |
| 24 | `YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap.CreateDefault()` | `RuntimeGeneratedCatalog` | `YamaEngine/Runtime/GeneratedCatalog/RuntimeGeneratedCatalogCore.cs` |

## 提供的入口

| API | 作用 |
| --- | --- |
| `Names()` | 与下标一致的完整方法名 |
| `Invoke(int)` | 真实调用并返回结果摘要，越界返回 null |
| `InvokeAll()` | 顺序调用全部探针，任一异常原样抛出 |
| `Diagnostics()` | 探针数 / 覆盖文件数 / 结果数 |

## 边界

- 真实调用 ≠ 生产管线调用：探针是 CPU 可验证的能力入口，不代表这些子系统已接入主管线。
- 筛选是静态保守判定：方法体看到的只是直接调用，间接副作用仍需云端 CI 实测兜底。
- 未通过筛选的实现仍留在登记面（A2），如实计入广口径、不计入强有效代码主指标。
