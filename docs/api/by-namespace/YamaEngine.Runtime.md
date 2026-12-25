# 类型索引 · `YamaEngine.Runtime`

> 命名空间 YamaEngine.Runtime 下的全部类型声明，按源文件顺序排列。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 类型声明 | 85 |
| 公开/受保护成员 | 522 |
| 涉及源文件 | 10 |

---

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `ComputeResourceAccess` | `enum` | 0 | `YamaEngine/Runtime/AsyncComputeManager.cs` | 19 |
| `ComputeResourceDependency` | `struct` | 8 | `YamaEngine/Runtime/AsyncComputeManager.cs` | 29 |
| `ComputeTask` | `class` | 14 | `YamaEngine/Runtime/AsyncComputeManager.cs` | 56 |
| `ComputeTaskState` | `enum` | 0 | `YamaEngine/Runtime/AsyncComputeManager.cs` | 118 |
| `AsyncComputeQueue` | `class` | 11 | `YamaEngine/Runtime/AsyncComputeManager.cs` | 136 |
| `TaskGraphScheduler` | `class` | 8 | `YamaEngine/Runtime/AsyncComputeManager.cs` | 295 |
| `AsyncComputeManager` | `class` | 16 | `YamaEngine/Runtime/AsyncComputeManager.cs` | 505 |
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
