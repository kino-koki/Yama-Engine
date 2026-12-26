# 深度说明 · Runtime

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 13 |
| 类型声明 | 100 |
| 公开/受保护成员 | 641 |
| 源码行数 | 11270 |
| 命名空间 | 4 |
| 外部 using 命名空间 | 25 |
| 平均成员/类型 | 6.41 |

---

## 结构画像

本组共 100 个类型声明，类型形态分布：`class` 70、`enum` 9、`struct` 7、`interface` 7、`record` 7。
公开/受保护成员 641 个，平均每个类型 6.41 个。
命名空间分布：`YamaEngine.Runtime` 85、`YamaEngine.Runtime.Scripting` 8、`YamaEngine.Runtime.Physics` 4、`YamaEngine.Runtime.GeneratedCatalog` 3。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 2554 | 3 | 36 |
| `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 1892 | 1 | 15 |
| `YamaEngine/Runtime/StreamingManager.cs` | 1077 | 13 | 102 |
| `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 980 | 8 | 53 |
| `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 963 | 37 | 143 |
| `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 759 | 1 | 16 |
| `YamaEngine/Runtime/AsyncComputeManager.cs` | 697 | 7 | 57 |
| `YamaEngine/Runtime/GpuCommandRecorder.cs` | 677 | 7 | 66 |
| `YamaEngine/Runtime/JobScheduler.cs` | 670 | 7 | 46 |
| `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 635 | 4 | 51 |
| `YamaEngine/Runtime/RuntimeGameLoop.cs` | 182 | 5 | 23 |
| `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 112 | 4 | 18 |
| `YamaEngine/Runtime/GeneratedCatalog/RuntimeGeneratedCatalogCore.cs` | 72 | 3 | 15 |

## 行数最高的十个文件

- `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` — 2554 行
- `YamaEngine/Runtime/SubsystemExecutionDeep.cs` — 1892 行
- `YamaEngine/Runtime/StreamingManager.cs` — 1077 行
- `YamaEngine/Runtime/Scripting/ScriptEngine.cs` — 980 行
- `YamaEngine/Runtime/RuntimeFeatureSuite.cs` — 963 行
- `YamaEngine/Runtime/SubsystemExecutionPlan.cs` — 759 行
- `YamaEngine/Runtime/AsyncComputeManager.cs` — 697 行
- `YamaEngine/Runtime/GpuCommandRecorder.cs` — 677 行
- `YamaEngine/Runtime/JobScheduler.cs` — 670 行
- `YamaEngine/Runtime/Physics/PhysicsBridge.cs` — 635 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 54 |
| `YamaEngine.ECS` | 49 |
| `YamaEngine.Assets` | 46 |
| `YamaEngine.Rendering` | 46 |
| `System.Numerics` | 41 |
| `System.Text.Json` | 41 |
| `System.IO.Compression` | 37 |
| `System.Text` | 37 |
| `System.Diagnostics` | 34 |
| `System.Runtime.CompilerServices` | 34 |
| `System.Threading` | 34 |
| `System.Threading.Tasks` | 34 |
| `System.Linq` | 31 |
| `System.Collections.Concurrent` | 14 |
| `System.IO` | 8 |
| `System.Reflection` | 8 |
| `System.Runtime.Loader` | 8 |
| `Microsoft.CodeAnalysis` | 8 |
| `Microsoft.CodeAnalysis.CSharp` | 8 |
| `Microsoft.CodeAnalysis.Emit` | 8 |
| `YamaEngine.Input` | 5 |
| `YamaEngine.Physics` | 4 |
| `YamaEngine.Build` | 4 |
| `YamaEngine.Scenes` | 4 |
| `YamaEngine.Bricks` | 1 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EngineApplication` | 12 |
| `EntityComponentSystem` | 10 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Runtime.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `ComputeResourceAccess` | `enum` | 0 | `YamaEngine/Runtime/AsyncComputeManager.cs` | 19 |
| `ComputeResourceDependency` | `struct` | 8 | `YamaEngine/Runtime/AsyncComputeManager.cs` | 29 |
| `ComputeTask` | `class` | 14 | `YamaEngine/Runtime/AsyncComputeManager.cs` | 56 |
| `ComputeTaskState` | `enum` | 0 | `YamaEngine/Runtime/AsyncComputeManager.cs` | 118 |
| `AsyncComputeQueue` | `class` | 11 | `YamaEngine/Runtime/AsyncComputeManager.cs` | 136 |
| `TaskGraphScheduler` | `class` | 8 | `YamaEngine/Runtime/AsyncComputeManager.cs` | 295 |
| `AsyncComputeManager` | `class` | 16 | `YamaEngine/Runtime/AsyncComputeManager.cs` | 505 |
| `RuntimeGeneratedComponentPreset` | `class` | 9 | `YamaEngine/Runtime/GeneratedCatalog/RuntimeGeneratedCatalogCore.cs` | 12 |
| `RuntimeGeneratedCatalog` | `class` | 5 | `YamaEngine/Runtime/GeneratedCatalog/RuntimeGeneratedCatalogCore.cs` | 37 |
| `RuntimeGeneratedCatalogBootstrap` | `class` | 1 | `YamaEngine/Runtime/GeneratedCatalog/RuntimeGeneratedCatalogCore.cs` | 62 |
| `CommandBuffer` | `class` | 18 | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 17 |
| `CommandType` | `enum` | 0 | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 157 |
| `CommandEntry` | `struct` | 10 | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 172 |
| `CommandBufferPool` | `class` | 6 | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 211 |
| `PassRange` | `struct` | 7 | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 288 |
| `RenderPassDescriptor` | `class` | 7 | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 324 |
| `MultiThreadedCommandRecord` | `class` | 18 | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 362 |
| `IJob` | `interface` | 0 | `YamaEngine/Runtime/JobScheduler.cs` | 18 |
| `IJob` | `interface` | 0 | `YamaEngine/Runtime/JobScheduler.cs` | 29 |
| `JobHandle` | `struct` | 11 | `YamaEngine/Runtime/JobScheduler.cs` | 41 |
| `ParallelForJob` | `class` | 3 | `YamaEngine/Runtime/JobScheduler.cs` | 128 |
| `WorkStealingDeque` | `class` | 5 | `YamaEngine/Runtime/JobScheduler.cs` | 189 |
| `JobFence` | `class` | 5 | `YamaEngine/Runtime/JobScheduler.cs` | 297 |
| `JobScheduler` | `class` | 22 | `YamaEngine/Runtime/JobScheduler.cs` | 349 |
| `PhysicsBridgeConfig` | `class` | 10 | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 34 |
| `RaycastHit` | `struct` | 7 | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 71 |
| `PhysicsBodyMapping` | `class` | 5 | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 103 |
| `PhysicsBridge` | `class` | 29 | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 129 |
| `IComponent` | `interface` | 0 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 14 |
| `RuntimePhase` | `enum` | 0 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 18 |
| `struct` | `record` | 0 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 30 |
| `RuntimeClockOptions` | `class` | 4 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 39 |
| `RuntimeClock` | `class` | 7 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 47 |
| `IRuntimeLifecycleSystem` | `interface` | 0 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 91 |
| `RuntimeLifecycleSystemBase` | `class` | 11 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 102 |
| `RuntimeLifecycleHost` | `class` | 13 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 123 |
| `struct` | `record` | 0 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 225 |
| `RuntimeGameObjectEntityBridge` | `class` | 9 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 227 |
| `RuntimeBridgeSystem` | `class` | 4 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 344 |
| `RuntimeComponentDescriptor` | `class` | 6 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 363 |
| `IRuntimeConfigurableComponent` | `interface` | 0 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 382 |
| `RuntimeComponentRegistry` | `class` | 4 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 387 |
| `RuntimeTagComponent` | `class` | 4 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 449 |
| `RuntimeRotatorComponent` | `class` | 5 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 460 |
| `RuntimeBobbingComponent` | `class` | 5 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 479 |
| `RuntimeLifetimeComponent` | `class` | 6 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 502 |
| `RuntimeWaitInstruction` | `class` | 1 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 521 |
| `RuntimeWait` | `class` | 9 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 526 |
| `RuntimeCoroutine` | `class` | 4 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 564 |
| `RuntimeCoroutineScheduler` | `class` | 4 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 580 |
| `RuntimeStateContext` | `class` | 3 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 648 |
| `RuntimeStateDefinition` | `class` | 8 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 660 |
| `struct` | `record` | 0 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 689 |
| `RuntimeStateMachine` | `class` | 9 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 692 |
| `RuntimeBehaviorGraph` | `class` | 3 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 754 |
| `RuntimeBehaviorContext` | `class` | 4 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 792 |
| `RuntimeBehaviorStatus` | `enum` | 0 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 805 |
| `struct` | `record` | 0 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 806 |
| `struct` | `record` | 0 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 807 |
| `struct` | `record` | 0 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 808 |
| `RuntimeSaveSlot` | `record` | 0 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 810 |
| `RuntimeSaveObject` | `class` | 9 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 812 |
| `RuntimeSaveSnapshot` | `class` | 8 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 825 |
| `RuntimeSaveGameStore` | `class` | 2 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 879 |
| `RuntimeCapabilityAudit` | `class` | 1 | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 930 |
| `RuntimeGameLoop` | `class` | 7 | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 7 |
| `RuntimeLoopOptions` | `class` | 5 | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 121 |
| `RuntimeTickResult` | `class` | 7 | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 130 |
| `IRuntimeInputComponent` | `interface` | 0 | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 141 |
| `RuntimeInputSnapshot` | `class` | 4 | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 146 |
| `RuntimeSceneLoader` | `class` | 1 | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 9 |
| `RuntimeLoadResult` | `class` | 5 | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 84 |
| `RuntimeWorld` | `class` | 5 | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 93 |
| `RuntimeDemoManifest` | `class` | 7 | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 102 |
| `ScriptType` | `enum` | 0 | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 46 |
| `ScriptDiagnosticSeverity` | `enum` | 0 | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 57 |
| `ScriptDiagnostic` | `class` | 9 | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 77 |
| `ScriptCompilationResult` | `class` | 9 | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 150 |
| `IScript` | `interface` | 0 | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 217 |
| `ScriptLoadContext` | `class` | 3 | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 231 |
| `ScriptEngine` | `class` | 29 | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 280 |
| `ScriptCompilationException` | `class` | 3 | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 964 |
| `StreamRequest` | `class` | 10 | `YamaEngine/Runtime/StreamingManager.cs` | 18 |
| `StreamResourceType` | `enum` | 0 | `YamaEngine/Runtime/StreamingManager.cs` | 58 |
| `StreamRequestState` | `enum` | 0 | `YamaEngine/Runtime/StreamingManager.cs` | 71 |
| `LruCache` | `class` | 15 | `YamaEngine/Runtime/StreamingManager.cs` | 87 |
| `VirtualTexturingStreamer` | `class` | 0 | `YamaEngine/Runtime/StreamingManager.cs` | 265 |
| `PageKey` | `struct` | 8 | `YamaEngine/Runtime/StreamingManager.cs` | 268 |
| `PageData` | `class` | 14 | `YamaEngine/Runtime/StreamingManager.cs` | 294 |
| `MeshStreamer` | `class` | 0 | `YamaEngine/Runtime/StreamingManager.cs` | 442 |
| `LodLevel` | `class` | 7 | `YamaEngine/Runtime/StreamingManager.cs` | 445 |
| `MeshStreamEntry` | `class` | 13 | `YamaEngine/Runtime/StreamingManager.cs` | 457 |
| `MemoryBudget` | `class` | 0 | `YamaEngine/Runtime/StreamingManager.cs` | 649 |
| `BudgetEntry` | `class` | 20 | `YamaEngine/Runtime/StreamingManager.cs` | 652 |
| `StreamingManager` | `class` | 15 | `YamaEngine/Runtime/StreamingManager.cs` | 843 |
| `SubsystemExecutionDeep` | `class` | 15 | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 10 |
| `SubsystemExecutionPlan` | `class` | 16 | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 11 |
| `ExecutionScheduleOptions` | `class` | 3 | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 10 |
| `ExecutionLedgerRow` | `struct` | 9 | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 18 |
| `SubsystemExecutionScheduler` | `class` | 24 | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 37 |
