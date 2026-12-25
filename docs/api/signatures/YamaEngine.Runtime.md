# 签名倒排索引 · `YamaEngine.Runtime`

> 522 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 522 |
| 不同成员名 | 378 |
| 涉及类型 | 62 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Access` | `ComputeResourceDependency` | `readonly ComputeResourceAccess Access` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 32 |
| `AccumulatorSeconds` | `RuntimeGameLoop` | `float AccumulatorSeconds` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 17 |
| `AccumulatorSeconds` | `RuntimeTickResult` | `float AccumulatorSeconds` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 136 |
| `ActiveActionCount` | `RuntimeInputSnapshot` | `int ActiveActionCount` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 149 |
| `ActiveActions` | `RuntimeInputSnapshot` | `IReadOnlyList<string> ActiveActions` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 150 |
| `AddNode` | `RuntimeBehaviorGraph` | `RuntimeBehaviorGraph AddNode(RuntimeBehaviorNode node)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 759 |
| `AddOrUpdate` | `LruCache` | `void AddOrUpdate(TKey key, TValue value, long sizeBytes = 0)` | `YamaEngine/Runtime/StreamingManager.cs` | 152 |
| `AddSystem` | `RuntimeLifecycleHost` | `RuntimeLifecycleHost AddSystem(IRuntimeLifecycleSystem system)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 155 |
| `AddTask` | `TaskGraphScheduler` | `void AddTask(ComputeTask task)` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 326 |
| `AdvanceFrame` | `PageData` | `void AdvanceFrame()` | `YamaEngine/Runtime/StreamingManager.cs` | 419 |
| `Age` | `RuntimeLifetimeComponent` | `float Age` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 506 |
| `AllowParallel` | `RenderPassDescriptor` | `bool AllowParallel` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 339 |
| `Amplitude` | `RuntimeBobbingComponent` | `float Amplitude` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 485 |
| `AnalyzeFeedbackAndGenerateRequests` | `PageData` | `List<StreamRequest> AnalyzeFeedbackAndGenerateRequests()` | `YamaEngine/Runtime/StreamingManager.cs` | 359 |
| `AssetCount` | `RuntimeDemoManifest` | `int AssetCount` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 109 |
| `AsyncComputeManager` | `AsyncComputeManager` | `AsyncComputeManager()` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 532 |
| `AsyncComputeQueue` | `AsyncComputeQueue` | `AsyncComputeQueue(string name = "AsyncCompute")` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 164 |
| `Axis` | `RuntimeRotatorComponent` | `Vector3 Axis` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 463 |
| `BeginRenderPass` | `CommandBuffer` | `void BeginRenderPass(string passName)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 90 |
| `BindObject` | `RuntimeGameObjectEntityBridge` | `RuntimeEntityBinding BindObject(SceneObject obj)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 240 |
| `BindPipeline` | `CommandBuffer` | `void BindPipeline(Guid pipelineId)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 76 |
| `BindWorld` | `RuntimeGameObjectEntityBridge` | `void BindWorld(RuntimeWorld world)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 273 |
| `Bindings` | `RuntimeGameObjectEntityBridge` | `IReadOnlyDictionary<Guid, RuntimeEntityBinding> Bindings` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 238 |
| `Blackboard` | `RuntimeBehaviorContext` | `Dictionary<string, object> Blackboard` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 802 |
| `Blackboard` | `RuntimeStateContext` | `Dictionary<string, object> Blackboard` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 657 |
| `Blackboard` | `RuntimeStateMachine` | `Dictionary<string, object> Blackboard` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 702 |
| `Budget` | `SubsystemExecutionScheduler` | `static IReadOnlyList<int> Budget()` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 2544 |
| `BudgetBytes` | `BudgetEntry` | `long BudgetBytes` | `YamaEngine/Runtime/StreamingManager.cs` | 655 |
| `BudgetPerFrame` | `ExecutionScheduleOptions` | `int BudgetPerFrame` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 12 |
| `BudgetTicks` | `ExecutionLedgerRow` | `readonly int BudgetTicks` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 24 |
| `BufferPool` | `MultiThreadedCommandRecord` | `CommandBufferPool BufferPool` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 379 |
| `BuildDependencyGraph` | `TaskGraphScheduler` | `void BuildDependencyGraph()` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 337 |
| `CachedPages` | `PageData` | `int CachedPages` | `YamaEngine/Runtime/StreamingManager.cs` | 316 |
| `Category` | `BudgetEntry` | `string Category` | `YamaEngine/Runtime/StreamingManager.cs` | 654 |
| `Category` | `BudgetEntry` | `string Category = ""` | `YamaEngine/Runtime/StreamingManager.cs` | 828 |
| `Category` | `RuntimeComponentDescriptor` | `string Category` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 367 |
| `ChunkSize` | `RenderPassDescriptor` | `int ChunkSize` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 342 |
| `Clear` | `CommandBuffer` | `void Clear()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 128 |
| `Clear` | `LruCache` | `void Clear()` | `YamaEngine/Runtime/StreamingManager.cs` | 247 |
| `Clear` | `TaskGraphScheduler` | `void Clear()` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 487 |
| `Clock` | `RuntimeLifecycleHost` | `RuntimeClock Clock` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 139 |
| `Close` | `CommandBuffer` | `void Close()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 47 |
| `CollectAll` | `CommandBufferPool` | `CommandBuffer[] CollectAll()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 256 |
| `Combine` | `JobHandle` | `static JobHandle Combine(params JobHandle[] handles)` | `YamaEngine/Runtime/JobScheduler.cs` | 79 |
| `CommandBuffer` | `CommandBuffer` | `CommandBuffer(int ownerThreadId = -1)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 32 |
| `CommandBufferPool` | `CommandBufferPool` | `CommandBufferPool(int preallocatedSize = 4096)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 220 |
| `CommandCount` | `CommandBuffer` | `int CommandCount` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 24 |
| `CommandCount` | `RenderPassDescriptor` | `int CommandCount` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 336 |
| `CommandEntry` | `CommandEntry` | `CommandEntry(CommandType type, int p0, int p1, int p2, int p3)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 179 |
| `CommandEntry` | `CommandEntry` | `CommandEntry(CommandType type, Guid resourceGuid, string? stringParam = null)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 185 |
| `Complete` | `JobHandle` | `void Complete()` | `YamaEngine/Runtime/JobScheduler.cs` | 63 |
| `CompletedBuffers` | `MultiThreadedCommandRecord` | `ReadOnlySpan<CommandBuffer> CompletedBuffers` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 382 |
| `ComponentNames` | `RuntimeSaveObject` | `List<string> ComponentNames` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 822 |
| `ComputeParallelBatches` | `TaskGraphScheduler` | `List<List<ComputeTask>> ComputeParallelBatches()` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 409 |
| `ComputeQueue` | `AsyncComputeManager` | `AsyncComputeQueue ComputeQueue` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 515 |
| `ComputeResourceDependency` | `ComputeResourceDependency` | `ComputeResourceDependency(Guid resourceId, ComputeResourceAccess access)` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 34 |
| `ComputeTask` | `ComputeTask` | `ComputeTask(` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 87 |
| `Configure` | `RuntimeBobbingComponent` | `void Configure(IReadOnlyDictionary<string, object> values)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 495 |
| `Configure` | `RuntimeLifetimeComponent` | `void Configure(IReadOnlyDictionary<string, object> values)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 515 |
| `Configure` | `RuntimeRotatorComponent` | `void Configure(IReadOnlyDictionary<string, object> values)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 473 |
| `Configure` | `RuntimeStateMachine` | `RuntimeStateDefinition<TState> Configure(TState state)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 706 |
| `Configure` | `RuntimeTagComponent` | `void Configure(IReadOnlyDictionary<string, object> values)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 454 |
| `Connect` | `RuntimeBehaviorGraph` | `RuntimeBehaviorGraph Connect(string from, string to, Func<RuntimeBehaviorContext, bool>? condition = null)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 765 |
| `Coroutines` | `RuntimeCoroutineScheduler` | `IReadOnlyList<RuntimeCoroutine> Coroutines` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 590 |
| `Count` | `CommandBufferPool` | `int Count` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 218 |
| `Count` | `LruCache` | `int Count` | `YamaEngine/Runtime/StreamingManager.cs` | 95 |
| `Count` | `PassRange` | `readonly int Count` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 294 |
| `Count` | `SubsystemExecutionDeep` | `const int Count = 466` | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 12 |
| `Count` | `SubsystemExecutionPlan` | `const int Count = 150` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 13 |
| `Count` | `WorkStealingDeque` | `int Count` | `YamaEngine/Runtime/JobScheduler.cs` | 196 |
| `Create` | `RuntimeComponentDescriptor` | `IComponent Create()` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 371 |
| `CreateBarrier` | `CommandEntry` | `static CommandEntry CreateBarrier(Guid resource, string barrierType)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 194 |
| `CreateBeginPass` | `CommandEntry` | `static CommandEntry CreateBeginPass(string passName)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 197 |
| `CreateBindPipeline` | `CommandEntry` | `static CommandEntry CreateBindPipeline(Guid pipelineId)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 191 |
| `CreateDefault` | `RuntimeComponentRegistry` | `static RuntimeComponentRegistry CreateDefault()` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 412 |
| `CreateEndPass` | `CommandEntry` | `static CommandEntry CreateEndPass()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 200 |
| `CreateLodComputeTask` | `AsyncComputeManager` | `static ComputeTask CreateLodComputeTask(` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 627 |
| `CreateParticleSimulationTask` | `AsyncComputeManager` | `static ComputeTask CreateParticleSimulationTask(` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 611 |
| `CreatePhysicsSolveTask` | `AsyncComputeManager` | `static ComputeTask CreatePhysicsSolveTask(` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 643 |
| `CreateTextureStreamingTask` | `AsyncComputeManager` | `static ComputeTask CreateTextureStreamingTask(` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 659 |
| `Current` | `JobFence` | `int Current` | `YamaEngine/Runtime/JobScheduler.cs` | 302 |
| `CurrentLod` | `MeshStreamEntry` | `int CurrentLod` | `YamaEngine/Runtime/StreamingManager.cs` | 461 |
| `CurrentState` | `RuntimeStateMachine` | `TState CurrentState` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 701 |
| `Cursor` | `SubsystemExecutionScheduler` | `int Cursor` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 56 |
| `DeepEntries` | `SubsystemExecutionScheduler` | `const int DeepEntries = 466` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 41 |
| `Defaults` | `RuntimeComponentDescriptor` | `Dictionary<string, object> Defaults` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 369 |
| `DegreesPerSecond` | `RuntimeRotatorComponent` | `float DegreesPerSecond` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 464 |
| `DeltaTime` | `RuntimeBehaviorContext` | `float DeltaTime` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 801 |
| `DeltaTime` | `RuntimeStateContext` | `float DeltaTime` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 656 |
| `DeltaTimeSeconds` | `RuntimeTickResult` | `float DeltaTimeSeconds` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 133 |
| `Dependencies` | `JobScheduler` | `JobHandle[] Dependencies` | `YamaEngine/Runtime/JobScheduler.cs` | 355 |
| `Descriptors` | `RuntimeComponentRegistry` | `IEnumerable<RuntimeComponentDescriptor> Descriptors` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 391 |
| `Diagnostics` | `SubsystemExecutionDeep` | `static string Diagnostics()` | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 1973 |
| `Diagnostics` | `SubsystemExecutionPlan` | `static string Diagnostics()` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 747 |
| `Diagnostics` | `SubsystemExecutionScheduler` | `string Diagnostics()` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 2635 |
| `Dispatch` | `CommandBuffer` | `void Dispatch(int threadGroupsX, int threadGroupsY, int threadGroupsZ)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 69 |
| `DisplayName` | `RuntimeComponentDescriptor` | `string DisplayName` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 366 |
| `Dispose` | `AsyncComputeManager` | `void Dispose()` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 685 |
| `Dispose` | `AsyncComputeQueue` | `void Dispose()` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 274 |
| `Dispose` | `CommandBuffer` | `void Dispose()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 139 |
| `Dispose` | `CommandBufferPool` | `void Dispose()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 268 |
| `Dispose` | `JobScheduler` | `void Dispose()` | `YamaEngine/Runtime/JobScheduler.cs` | 661 |
| `Dispose` | `MultiThreadedCommandRecord` | `void Dispose()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 666 |
| `Dispose` | `RuntimeLifecycleHost` | `void Dispose()` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 216 |
| `Dispose` | `RuntimeLifecycleSystemBase` | `virtual void Dispose()` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 120 |
| `Dispose` | `StreamingManager` | `void Dispose()` | `YamaEngine/Runtime/StreamingManager.cs` | 1068 |
| `Domain` | `ExecutionLedgerRow` | `readonly string Domain` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 22 |
| `DomainCount` | `SubsystemExecutionPlan` | `const int DomainCount = 30` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 14 |
| `DomainCount` | `SubsystemExecutionScheduler` | `const int DomainCount = 37` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 43 |
| `DomainCounts` | `SubsystemExecutionDeep` | `static Dictionary<string, int> DomainCounts()` | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 1947 |
| `DomainCounts` | `SubsystemExecutionPlan` | `static Dictionary<string, int> DomainCounts()` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 716 |
| `DomainTicks` | `SubsystemExecutionScheduler` | `IReadOnlyDictionary<string, int> DomainTicks` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 62 |
| `Domains` | `SubsystemExecutionDeep` | `static IReadOnlyList<string> Domains()` | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 1430 |
| `Domains` | `SubsystemExecutionPlan` | `static IReadOnlyList<string> Domains()` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 492 |
| `Domains` | `SubsystemExecutionScheduler` | `static IReadOnlyList<string> Domains()` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 2542 |
| `Draw` | `CommandBuffer` | `void Draw(int vertexCount, int instanceCount = 1, int firstVertex = 0, int firstInstance = 0)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 53 |
| `DrawIndexed` | `CommandBuffer` | `void DrawIndexed(` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 60 |
| `DropExcessAccumulatedTime` | `RuntimeLoopOptions` | `bool DropExcessAccumulatedTime` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 126 |
| `EndIndex` | `PassRange` | `int EndIndex` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 311 |
| `EndRenderPass` | `CommandBuffer` | `void EndRenderPass()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 97 |
| `EnforceBudget` | `BudgetEntry` | `List<Guid> EnforceBudget(long currentFrame)` | `YamaEngine/Runtime/StreamingManager.cs` | 770 |
| `Engine` | `RuntimeDemoManifest` | `string Engine` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 105 |
| `EnqueueTasks` | `AsyncComputeManager` | `void EnqueueTasks(params ComputeTask[] tasks)` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 572 |
| `Equals` | `ComputeResourceDependency` | `bool Equals(ComputeResourceDependency other)` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 43 |
| `Equals` | `ComputeResourceDependency` | `override bool Equals(object? obj)` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 45 |
| `Equals` | `JobHandle` | `bool Equals(JobHandle other)` | `YamaEngine/Runtime/JobScheduler.cs` | 113 |
| `Equals` | `JobHandle` | `override bool Equals(object? obj)` | `YamaEngine/Runtime/JobScheduler.cs` | 114 |
| `Equals` | `PageKey` | `bool Equals(PageKey other)` | `YamaEngine/Runtime/StreamingManager.cs` | 283 |
| `Equals` | `PageKey` | `override bool Equals(object? obj)` | `YamaEngine/Runtime/StreamingManager.cs` | 289 |
| `Error` | `RuntimeCoroutine` | `Exception? Error` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 577 |
| `Errors` | `RuntimeLoadResult` | `List<string> Errors` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 89 |
| `Evict` | `LruCache` | `List<(TKey Key, TValue Value)> Evict(int count)` | `YamaEngine/Runtime/StreamingManager.cs` | 204 |
| `Execute` | `JobScheduler` | `void Execute()` | `YamaEngine/Runtime/JobScheduler.cs` | 643 |
| `Execute` | `JobScheduler` | `void Execute()` | `YamaEngine/Runtime/JobScheduler.cs` | 658 |
| `Execute` | `ParallelForJob` | `void Execute()` | `YamaEngine/Runtime/JobScheduler.cs` | 174 |
| `Execute` | `SubsystemExecutionDeep` | `static string? Execute(int index)` | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 1440 |
| `Execute` | `SubsystemExecutionPlan` | `static string? Execute(int index)` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 519 |
| `ExecuteAll` | `SubsystemExecutionDeep` | `static string[] ExecuteAll()` | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 1919 |
| `ExecuteAll` | `SubsystemExecutionPlan` | `static string[] ExecuteAll()` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 684 |
| `ExecuteAt` | `SubsystemExecutionScheduler` | `static string ExecuteAt(int index)` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 2547 |
| `ExecuteBatches` | `TaskGraphScheduler` | `void ExecuteBatches(AsyncComputeQueue queue)` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 461 |
| `ExecuteBundle` | `CommandBuffer` | `void ExecuteBundle(CommandBuffer bundle)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 104 |
| `ExecuteDomain` | `SubsystemExecutionDeep` | `static string[] ExecuteDomain(string domain)` | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 1926 |
| `ExecuteDomain` | `SubsystemExecutionPlan` | `static string[] ExecuteDomain(string domain)` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 693 |
| `ExecuteJobWrapper` | `JobScheduler` | `ExecuteJobWrapper(IJob inner, JobHandle handle)` | `YamaEngine/Runtime/JobScheduler.cs` | 653 |
| `ExecutionLedgerRow` | `ExecutionLedgerRow` | `ExecutionLedgerRow(int index, string name, string domain, string kind,` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 27 |
| `ExecutionTimeMs` | `ComputeTask` | `double ExecutionTimeMs` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 85 |
| `Executions` | `SubsystemExecutionDeep` | `static int Executions` | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 18 |
| `Executions` | `SubsystemExecutionPlan` | `static int Executions` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 23 |
| `Expired` | `RuntimeLifetimeComponent` | `bool Expired` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 507 |
| `ExportedAtUtc` | `RuntimeDemoManifest` | `DateTime ExportedAtUtc` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 110 |
| `Factory` | `RuntimeComponentDescriptor` | `Func<IComponent> Factory` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 368 |
| `Fence` | `JobScheduler` | `JobFence Fence` | `YamaEngine/Runtime/JobScheduler.cs` | 373 |
| `Fire` | `RuntimeStateMachine` | `bool Fire(string trigger)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 729 |
| `FixedAccumulator` | `RuntimeClock` | `float FixedAccumulator` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 60 |
| `FixedDeltaTime` | `RuntimeClockOptions` | `float FixedDeltaTime` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 42 |
| `FixedDeltaTime` | `RuntimeLoopOptions` | `float FixedDeltaTime` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 124 |
| `FixedStepCount` | `RuntimeTickResult` | `int FixedStepCount` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 134 |
| `Flush` | `AsyncComputeManager` | `void Flush()` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 585 |
| `Flush` | `AsyncComputeQueue` | `void Flush()` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 209 |
| `Flush` | `JobScheduler` | `void Flush()` | `YamaEngine/Runtime/JobScheduler.cs` | 527 |
| `ForFrames` | `RuntimeWait` | `static RuntimeWaitInstruction ForFrames(int frames)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 529 |
| `ForSeconds` | `RuntimeWait` | `static RuntimeWaitInstruction ForSeconds(float seconds)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 528 |
| `FormatVersion` | `RuntimeDemoManifest` | `int FormatVersion` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 106 |
| `Frame` | `ExecutionLedgerRow` | `readonly int Frame` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 25 |
| `Frame` | `SubsystemExecutionScheduler` | `int Frame` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 57 |
| `FrameIndex` | `RuntimeClock` | `int FrameIndex` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 57 |
| `FrameIndex` | `RuntimeGameLoop` | `int FrameIndex` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 15 |
| `FrameIndex` | `RuntimeTickResult` | `int FrameIndex` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 132 |
| `FrameStats` | `RuntimeTickResult` | `FrameStats FrameStats` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 137 |
| `FrameTicks` | `SubsystemExecutionScheduler` | `int FrameTicks` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 58 |
| `FramesWait` | `RuntimeWait` | `FramesWait(int frames)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 548 |
| `Frequency` | `RuntimeBobbingComponent` | `float Frequency` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 486 |
| `FromInputSystem` | `RuntimeInputSnapshot` | `static RuntimeInputSnapshot FromInputSystem(InputSystem? input)` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 152 |
| `FromWorld` | `RuntimeSaveSnapshot` | `static RuntimeSaveSnapshot FromWorld(RuntimeWorld world, RuntimeSaveSlot slot)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 834 |
| `GameVariables` | `RuntimeSaveSnapshot` | `Dictionary<string, string> GameVariables` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 831 |
| `GetAll` | `LruCache` | `List<(TKey Key, TValue Value, long SizeBytes)> GetAll()` | `YamaEngine/Runtime/StreamingManager.cs` | 223 |
| `GetBudgetStatus` | `BudgetEntry` | `List<(string Category, long Budget, long Used, float Ratio)> GetBudgetStatus()` | `YamaEngine/Runtime/StreamingManager.cs` | 810 |
| `GetEntries` | `CommandBuffer` | `ReadOnlySpan<CommandEntry> GetEntries()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 112 |
| `GetHashCode` | `ComputeResourceDependency` | `override int GetHashCode()` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 46 |
| `GetHashCode` | `JobHandle` | `override int GetHashCode()` | `YamaEngine/Runtime/JobScheduler.cs` | 115 |
| `GetHashCode` | `PageKey` | `override int GetHashCode()` | `YamaEngine/Runtime/StreamingManager.cs` | 290 |
| `GetLodStatus` | `MeshStreamEntry` | `List<(Guid MeshId, int CurrentLod, float Distance, bool IsStreaming)> GetLodStatus()` | `YamaEngine/Runtime/StreamingManager.cs` | 623 |
| `GetRange` | `CommandBuffer` | `ReadOnlySpan<CommandEntry> GetRange(int start, int count)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 118 |
| `GetStats` | `AsyncComputeManager` | `string GetStats()` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 677 |
| `GetStats` | `MultiThreadedCommandRecord` | `string GetStats()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 659 |
| `GetStats` | `PageData` | `string GetStats()` | `YamaEngine/Runtime/StreamingManager.cs` | 427 |
| `GetStats` | `StreamingManager` | `string GetStats()` | `YamaEngine/Runtime/StreamingManager.cs` | 1053 |
| `GetThreadCommandBuffer` | `CommandBufferPool` | `CommandBuffer GetThreadCommandBuffer()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 229 |
| `GetWorkerLoads` | `JobScheduler` | `int[] GetWorkerLoads()` | `YamaEngine/Runtime/JobScheduler.cs` | 542 |
| `GraphScheduler` | `AsyncComputeManager` | `TaskGraphScheduler GraphScheduler` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 518 |
| `Handle` | `JobScheduler` | `JobHandle Handle` | `YamaEngine/Runtime/JobScheduler.cs` | 354 |
| `Handle` | `JobScheduler` | `JobHandle Handle` | `YamaEngine/Runtime/JobScheduler.cs` | 652 |
| `Height` | `PageData` | `int Height` | `YamaEngine/Runtime/StreamingManager.cs` | 298 |
| `HitCount` | `LruCache` | `long HitCount` | `YamaEngine/Runtime/StreamingManager.cs` | 104 |
| `HitRate` | `LruCache` | `float HitRate` | `YamaEngine/Runtime/StreamingManager.cs` | 237 |
| `Id` | `ComputeTask` | `Guid Id` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 59 |
| `Id` | `RuntimeSaveObject` | `Guid Id` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 814 |
| `Id` | `StreamRequest` | `Guid Id` | `YamaEngine/Runtime/StreamingManager.cs` | 21 |
| `Index` | `ExecutionLedgerRow` | `readonly int Index` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 20 |
| `Initialize` | `RuntimeBridgeSystem` | `override void Initialize(RuntimeLifecycleHost host)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 353 |
| `Initialize` | `RuntimeLifecycleHost` | `void Initialize()` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 165 |
| `Initialize` | `RuntimeLifecycleSystemBase` | `virtual void Initialize(RuntimeLifecycleHost host)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 115 |
| `Inner` | `JobScheduler` | `IJob Inner` | `YamaEngine/Runtime/JobScheduler.cs` | 651 |
| `Input` | `RuntimeLoopOptions` | `InputSystem? Input` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 127 |
| `Input` | `RuntimeTickResult` | `RuntimeInputSnapshot Input` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 138 |
| `IsComplete` | `SubsystemExecutionScheduler` | `bool IsComplete` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 60 |
| `IsCompleted` | `JobHandle` | `bool IsCompleted` | `YamaEngine/Runtime/JobScheduler.cs` | 58 |
| `IsCompleted` | `RuntimeCoroutine` | `bool IsCompleted` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 576 |
| `IsInitialized` | `RuntimeLifecycleSystemBase` | `bool IsInitialized` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 112 |
| `IsLoaded` | `LodLevel` | `bool IsLoaded` | `YamaEngine/Runtime/StreamingManager.cs` | 452 |
| `IsOpen` | `CommandBuffer` | `bool IsOpen` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 30 |
| `IsRead` | `ComputeResourceDependency` | `bool IsRead` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 40 |
| `IsResident` | `PageData` | `bool IsResident` | `YamaEngine/Runtime/StreamingManager.cs` | 299 |
| `IsRunning` | `AsyncComputeManager` | `bool IsRunning` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 521 |
| `IsRunning` | `AsyncComputeQueue` | `bool IsRunning` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 149 |
| `IsRunning` | `JobScheduler` | `bool IsRunning` | `YamaEngine/Runtime/JobScheduler.cs` | 376 |
| `IsRunning` | `RuntimeCoroutine` | `bool IsRunning` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 575 |
| `IsRunning` | `StreamingManager` | `bool IsRunning` | `YamaEngine/Runtime/StreamingManager.cs` | 867 |
| `IsStarted` | `RuntimeLifecycleSystemBase` | `bool IsStarted` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 113 |
| `IsStarted` | `RuntimeStateMachine` | `bool IsStarted` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 703 |
| `IsStreaming` | `MeshStreamEntry` | `bool IsStreaming` | `YamaEngine/Runtime/StreamingManager.cs` | 464 |
| `IsValid` | `JobHandle` | `bool IsValid` | `YamaEngine/Runtime/JobScheduler.cs` | 55 |
| `IsValid` | `PassRange` | `bool IsValid` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 314 |
| `IsVisible` | `RuntimeSaveObject` | `bool IsVisible` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 821 |
| `IsWithinBudget` | `SubsystemExecutionScheduler` | `bool IsWithinBudget(out string reason)` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 2607 |
| `IsWrite` | `ComputeResourceDependency` | `bool IsWrite` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 41 |
| `Job` | `JobScheduler` | `IJob Job` | `YamaEngine/Runtime/JobScheduler.cs` | 353 |
| `JobHandle` | `JobHandle` | `static readonly JobHandle Invalid = new JobHandle(-1, null, null)` | `YamaEngine/Runtime/JobScheduler.cs` | 111 |
| `JobScheduler` | `JobScheduler` | `JobScheduler(int? workerCount = null)` | `YamaEngine/Runtime/JobScheduler.cs` | 381 |
| `Key` | `LruCache` | `TKey Key` | `YamaEngine/Runtime/StreamingManager.cs` | 111 |
| `Kind` | `ExecutionLedgerRow` | `readonly string Kind` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 23 |
| `KindCounts` | `SubsystemExecutionDeep` | `static Dictionary<string, int> KindCounts()` | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 1936 |
| `KindCounts` | `SubsystemExecutionPlan` | `static Dictionary<string, int> KindCounts()` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 704 |
| `KindTicks` | `SubsystemExecutionScheduler` | `Dictionary<string, int> KindTicks()` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 2594 |
| `Kinds` | `SubsystemExecutionDeep` | `static IReadOnlyList<string> Kinds()` | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 1429 |
| `Kinds` | `SubsystemExecutionPlan` | `static IReadOnlyList<string> Kinds()` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 490 |
| `Kinds` | `SubsystemExecutionScheduler` | `static IReadOnlyList<string> Kinds()` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 2543 |
| `LambdaJob` | `JobScheduler` | `LambdaJob(Action action)` | `YamaEngine/Runtime/JobScheduler.cs` | 642 |
| `LastAccessFrame` | `BudgetEntry` | `long LastAccessFrame` | `YamaEngine/Runtime/StreamingManager.cs` | 831 |
| `LastAccessFrame` | `PageData` | `long LastAccessFrame` | `YamaEngine/Runtime/StreamingManager.cs` | 300 |
| `LastKnownDistance` | `MeshStreamEntry` | `float LastKnownDistance` | `YamaEngine/Runtime/StreamingManager.cs` | 460 |
| `LateTick` | `RuntimeBridgeSystem` | `override void LateTick(RuntimeFrameContext frame, RuntimeLifecycleHost host)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 360 |
| `LateTick` | `RuntimeLifecycleSystemBase` | `virtual void LateTick(RuntimeFrameContext frame, RuntimeLifecycleHost host)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 118 |
| `Ledger` | `SubsystemExecutionScheduler` | `IReadOnlyList<ExecutionLedgerRow> Ledger` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 61 |
| `Level` | `LodLevel` | `int Level` | `YamaEngine/Runtime/StreamingManager.cs` | 447 |
| `LoadPackage` | `RuntimeSceneLoader` | `static RuntimeLoadResult LoadPackage(string packageRoot)` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 16 |
| `LoadPriority` | `PageData` | `int LoadPriority` | `YamaEngine/Runtime/StreamingManager.cs` | 301 |
| `LoadTimeMs` | `StreamRequest` | `double LoadTimeMs` | `YamaEngine/Runtime/StreamingManager.cs` | 42 |
| `LodBias` | `MeshStreamEntry` | `float LodBias` | `YamaEngine/Runtime/StreamingManager.cs` | 473 |
| `LodLevels` | `MeshStreamEntry` | `LodLevel[] LodLevels` | `YamaEngine/Runtime/StreamingManager.cs` | 462 |
| `LodMeshId` | `LodLevel` | `Guid LodMeshId` | `YamaEngine/Runtime/StreamingManager.cs` | 453 |
| `LruCache` | `LruCache` | `LruCache(int maxCapacity)` | `YamaEngine/Runtime/StreamingManager.cs` | 120 |
| `Manifest` | `RuntimeLoadResult` | `RuntimeDemoManifest Manifest` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 87 |
| `MaterialAssetPath` | `RuntimeSaveObject` | `string MaterialAssetPath` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 820 |
| `MaxCapacity` | `LruCache` | `int MaxCapacity` | `YamaEngine/Runtime/StreamingManager.cs` | 101 |
| `MaxDeltaTime` | `RuntimeClockOptions` | `float MaxDeltaTime` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 43 |
| `MaxFixedStepsPerFrame` | `RuntimeClockOptions` | `int MaxFixedStepsPerFrame` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 44 |
| `MaxFixedStepsPerTick` | `RuntimeLoopOptions` | `int MaxFixedStepsPerTick` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 125 |
| `MaxFrames` | `ExecutionScheduleOptions` | `int MaxFrames` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 14 |
| `MaxLod` | `MeshStreamEntry` | `int MaxLod` | `YamaEngine/Runtime/StreamingManager.cs` | 463 |
| `MaxStepsPerTick` | `ExecutionScheduleOptions` | `int MaxStepsPerTick` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 13 |
| `MemoryBudget` | `BudgetEntry` | `MemoryBudget(long totalBudgetBytes = 512 * 1024 * 1024)` | `YamaEngine/Runtime/StreamingManager.cs` | 675 |
| `MemoryBudget` | `StreamingManager` | `MemoryBudget MemoryBudget` | `YamaEngine/Runtime/StreamingManager.cs` | 864 |
| `MeshAssetPath` | `RuntimeSaveObject` | `string MeshAssetPath` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 819 |
| `MeshId` | `MeshStreamEntry` | `Guid MeshId` | `YamaEngine/Runtime/StreamingManager.cs` | 459 |
| `MeshStreamer` | `MeshStreamEntry` | `MeshStreamer()` | `YamaEngine/Runtime/StreamingManager.cs` | 487 |
| `MeshStreamer` | `StreamingManager` | `MeshStreamer MeshStreamer` | `YamaEngine/Runtime/StreamingManager.cs` | 861 |
| `MipLevel` | `PageKey` | `readonly int MipLevel` | `YamaEngine/Runtime/StreamingManager.cs` | 271 |
| `MissCount` | `LruCache` | `long MissCount` | `YamaEngine/Runtime/StreamingManager.cs` | 107 |
| `MultiThreadedCommandRecord` | `MultiThreadedCommandRecord` | `MultiThreadedCommandRecord(int? workerCount = null)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 404 |
| `Name` | `AsyncComputeQueue` | `string Name` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 146 |
| `Name` | `ExecutionLedgerRow` | `readonly string Name` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 21 |
| `Name` | `RenderPassDescriptor` | `string Name` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 327 |
| `Name` | `RuntimeBobbingComponent` | `string Name` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 484 |
| `Name` | `RuntimeCoroutine` | `string Name` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 574 |
| `Name` | `RuntimeDemoManifest` | `string Name` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 104 |
| `Name` | `RuntimeLifecycleSystemBase` | `string Name` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 110 |
| `Name` | `RuntimeLifetimeComponent` | `string Name` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 504 |
| `Name` | `RuntimeRotatorComponent` | `string Name` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 462 |
| `Name` | `RuntimeSaveObject` | `string Name` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 815 |
| `Name` | `RuntimeTagComponent` | `string Name` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 451 |
| `Names` | `SubsystemExecutionDeep` | `static IReadOnlyList<string> Names()` | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 1428 |
| `Names` | `SubsystemExecutionPlan` | `static IReadOnlyList<string> Names()` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 488 |
| `Names` | `SubsystemExecutionScheduler` | `static IReadOnlyList<string> Names()` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 2541 |
| `ObjectCount` | `RuntimeDemoManifest` | `int ObjectCount` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 108 |
| `Objects` | `RuntimeSaveSnapshot` | `List<RuntimeSaveObject> Objects` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 832 |
| `Objects` | `RuntimeWorld` | `IReadOnlyList<SceneObject> Objects` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 98 |
| `OnComplete` | `ComputeTask` | `Action<ComputeTask>? OnComplete` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 76 |
| `OnEnter` | `RuntimeStateDefinition` | `RuntimeStateDefinition<TState> OnEnter(Action<RuntimeStateContext> action)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 674 |
| `OnExit` | `RuntimeStateDefinition` | `RuntimeStateDefinition<TState> OnExit(Action<RuntimeStateContext> action)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 675 |
| `OnLoaded` | `StreamRequest` | `Action<Guid, object?>? OnLoaded` | `YamaEngine/Runtime/StreamingManager.cs` | 36 |
| `OnTick` | `RuntimeStateDefinition` | `RuntimeStateDefinition<TState> OnTick(Action<RuntimeStateContext> action)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 676 |
| `Open` | `CommandBuffer` | `void Open()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 40 |
| `Options` | `RuntimeClock` | `RuntimeClockOptions Options` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 61 |
| `Order` | `RuntimeLifecycleSystemBase` | `int Order` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 111 |
| `OutputBuffer` | `MultiThreadedCommandRecord` | `CommandBuffer OutputBuffer` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 397 |
| `Owner` | `RuntimeBehaviorContext` | `SceneObject Owner` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 800 |
| `OwnerThreadId` | `CommandBuffer` | `int OwnerThreadId` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 27 |
| `PackageRoot` | `RuntimeLoadResult` | `string PackageRoot` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 86 |
| `PackageRoot` | `RuntimeWorld` | `string PackageRoot` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 95 |
| `PageKey` | `PageKey` | `PageKey(Guid textureId, int mipLevel, int pageX, int pageY)` | `YamaEngine/Runtime/StreamingManager.cs` | 275 |
| `PageMissCount` | `PageData` | `int PageMissCount` | `YamaEngine/Runtime/StreamingManager.cs` | 319 |
| `PageSize` | `PageData` | `int PageSize` | `YamaEngine/Runtime/StreamingManager.cs` | 313 |
| `PageX` | `PageKey` | `readonly int PageX` | `YamaEngine/Runtime/StreamingManager.cs` | 272 |
| `PageY` | `PageKey` | `readonly int PageY` | `YamaEngine/Runtime/StreamingManager.cs` | 273 |
| `ParallelForJob` | `ParallelForJob` | `ParallelForJob(` | `YamaEngine/Runtime/JobScheduler.cs` | 147 |
| `Param3` | `CommandEntry` | `readonly int Param0, Param1, Param2, Param3` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 175 |
| `PassName` | `MultiThreadedCommandRecord` | `string PassName` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 396 |
| `PassName` | `PassRange` | `readonly string PassName` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 300 |
| `PassRange` | `PassRange` | `PassRange(int startIndex, int count, int workerThreadId, string passName)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 302 |
| `PendingCount` | `AsyncComputeQueue` | `int PendingCount` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 152 |
| `PendingRequestCount` | `StreamingManager` | `int PendingRequestCount` | `YamaEngine/Runtime/StreamingManager.cs` | 870 |
| `PendingTaskCount` | `AsyncComputeManager` | `int PendingTaskCount` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 524 |
| `Permit` | `RuntimeStateDefinition` | `RuntimeStateDefinition<TState> Permit(string trigger, TState target)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 677 |
| `PermitIf` | `RuntimeStateDefinition` | `RuntimeStateDefinition<TState> PermitIf(string trigger, TState target, Func<RuntimeStateContext, bool> guard)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 678 |
| `PhaseCompleted` | `RuntimeLifecycleHost` | `event Action<RuntimePhase, string>? PhaseCompleted` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 141 |
| `PixelData` | `PageData` | `byte[]? PixelData` | `YamaEngine/Runtime/StreamingManager.cs` | 296 |
| `PlanEntries` | `SubsystemExecutionScheduler` | `const int PlanEntries = 150` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 40 |
| `Pop` | `WorkStealingDeque` | `IJob? Pop()` | `YamaEngine/Runtime/JobScheduler.cs` | 225 |
| `Position` | `RuntimeSaveObject` | `Vector3 Position` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 816 |
| `PredicateWait` | `RuntimeWait` | `PredicateWait(Func<bool> predicate)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 559 |
| `PressedKeyCount` | `RuntimeInputSnapshot` | `int PressedKeyCount` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 148 |
| `Priority` | `BudgetEntry` | `int Priority` | `YamaEngine/Runtime/StreamingManager.cs` | 830 |
| `Priority` | `ComputeTask` | `int Priority` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 73 |
| `Priority` | `StreamRequest` | `int Priority` | `YamaEngine/Runtime/StreamingManager.cs` | 30 |
| `ProbeFrom` | `SubsystemExecutionDeep` | `const int ProbeFrom = 0` | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 13 |
| `ProbeFrom` | `SubsystemExecutionPlan` | `const int ProbeFrom = 0` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 16 |
| `ProbeKind` | `SubsystemExecutionDeep` | `const string ProbeKind = ""` | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 15 |
| `ProbeKind` | `SubsystemExecutionPlan` | `const string ProbeKind = ""` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 19 |
| `ProbeTo` | `SubsystemExecutionDeep` | `const int ProbeTo = Count` | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 14 |
| `ProbeTo` | `SubsystemExecutionPlan` | `const int ProbeTo = Count` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 17 |
| `Push` | `WorkStealingDeque` | `void Push(IJob job)` | `YamaEngine/Runtime/JobScheduler.cs` | 210 |
| `Read` | `RuntimeSaveGameStore` | `RuntimeSaveSnapshot Read(byte[] bytes)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 906 |
| `RecordFrame` | `MultiThreadedCommandRecord` | `void RecordFrame(IReadOnlyList<RenderPassDescriptor> passes, CommandBuffer sourceBuffer)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 453 |
| `Register` | `RuntimeComponentRegistry` | `RuntimeComponentRegistry Register(RuntimeComponentDescriptor descriptor)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 393 |
| `RegisterMesh` | `MeshStreamEntry` | `void RegisterMesh(Guid meshId, float[] lodSwitchDistances, int[] vertexCounts, int[] triangleCounts)` | `YamaEngine/Runtime/StreamingManager.cs` | 496 |
| `RegisterResource` | `BudgetEntry` | `void RegisterResource(Guid resourceId, string category, long sizeBytes, int priority = 0)` | `YamaEngine/Runtime/StreamingManager.cs` | 717 |
| `RegisteredMeshCount` | `MeshStreamEntry` | `int RegisteredMeshCount` | `YamaEngine/Runtime/StreamingManager.cs` | 476 |
| `RemainingDeps` | `JobScheduler` | `int RemainingDeps` | `YamaEngine/Runtime/JobScheduler.cs` | 356 |
| `Remove` | `LruCache` | `bool Remove(TKey key)` | `YamaEngine/Runtime/StreamingManager.cs` | 187 |
| `RenderDevice` | `RuntimeGameLoop` | `IRenderDevice RenderDevice` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 20 |
| `RenderPassDescriptor` | `RenderPassDescriptor` | `RenderPassDescriptor(string name, CommandBuffer source, int startIndex, int commandCount)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 344 |
| `RenderScene` | `RuntimeWorld` | `RenderSceneSnapshot RenderScene` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 99 |
| `Reset` | `JobFence` | `void Reset()` | `YamaEngine/Runtime/JobScheduler.cs` | 332 |
| `ResetAll` | `CommandBufferPool` | `void ResetAll()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 243 |
| `ResourceBarrier` | `CommandBuffer` | `void ResourceBarrier(Guid resource, string barrierType)` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 83 |
| `ResourceDependencies` | `ComputeTask` | `List<ComputeResourceDependency> ResourceDependencies` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 70 |
| `ResourceGuid` | `CommandEntry` | `readonly Guid ResourceGuid` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 176 |
| `ResourceId` | `BudgetEntry` | `Guid ResourceId` | `YamaEngine/Runtime/StreamingManager.cs` | 827 |
| `ResourceId` | `ComputeResourceDependency` | `readonly Guid ResourceId` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 31 |
| `ResourceId` | `StreamRequest` | `Guid ResourceId` | `YamaEngine/Runtime/StreamingManager.cs` | 24 |
| `ResourceType` | `StreamRequest` | `StreamResourceType ResourceType` | `YamaEngine/Runtime/StreamingManager.cs` | 27 |
| `RestoreWorld` | `RuntimeSaveSnapshot` | `RuntimeWorld RestoreWorld()` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 856 |
| `Result` | `ExecutionLedgerRow` | `readonly string Result` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 26 |
| `Rotation` | `RuntimeSaveObject` | `Quaternion Rotation` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 817 |
| `RunOnce` | `RuntimeCapabilityAudit` | `static string RunOnce()` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 932 |
| `RunToCompletion` | `SubsystemExecutionScheduler` | `int RunToCompletion()` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 2580 |
| `RuntimeBehaviorContext` | `RuntimeBehaviorContext` | `RuntimeBehaviorContext(SceneObject owner, float deltaTime)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 794 |
| `RuntimeBridgeSystem` | `RuntimeBridgeSystem` | `RuntimeBridgeSystem(RuntimeGameObjectEntityBridge bridge, int order = -100) : base("GameObject/Entity Bridge", order)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 348 |
| `RuntimeClock` | `RuntimeClock` | `RuntimeClock(RuntimeClockOptions? options = null)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 52 |
| `RuntimeCoroutineScheduler` | `RuntimeCoroutineScheduler` | `RuntimeCoroutineScheduler(RuntimeClock clock)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 585 |
| `RuntimeGameLoop` | `RuntimeGameLoop` | `RuntimeGameLoop(` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 25 |
| `RuntimeGameObjectEntityBridge` | `RuntimeGameObjectEntityBridge` | `RuntimeGameObjectEntityBridge(EntityComponentSystem ecs)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 233 |
| `RuntimeLifecycleHost` | `RuntimeLifecycleHost` | `RuntimeLifecycleHost(RuntimeWorld world, RuntimeClock? clock = null)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 130 |
| `RuntimeLifecycleSystemBase` | `RuntimeLifecycleSystemBase` | `RuntimeLifecycleSystemBase(string name, int order = 0)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 104 |
| `RuntimeStateContext` | `RuntimeStateContext` | `RuntimeStateContext(float deltaTime, Dictionary<string, object> blackboard)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 650 |
| `RuntimeStateDefinition` | `RuntimeStateDefinition` | `RuntimeStateDefinition(TState state)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 667 |
| `RuntimeStateMachine` | `RuntimeStateMachine` | `RuntimeStateMachine(TState initialState)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 696 |
| `SavedAtUtc` | `RuntimeSaveSnapshot` | `DateTime SavedAtUtc` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 830 |
| `Scale` | `RuntimeSaveObject` | `Vector3 Scale` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 818 |
| `Scene` | `RuntimeDemoManifest` | `string Scene` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 107 |
| `SceneName` | `RuntimeSaveSnapshot` | `string SceneName` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 829 |
| `SceneName` | `RuntimeWorld` | `string SceneName` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 97 |
| `ScenePath` | `RuntimeWorld` | `string ScenePath` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 96 |
| `Schedule` | `JobScheduler` | `JobHandle Schedule(IJob job, JobHandle? dependsOn = null)` | `YamaEngine/Runtime/JobScheduler.cs` | 436 |
| `Schedule` | `ParallelForJob` | `JobHandle Schedule(JobHandle? dependsOn = null)` | `YamaEngine/Runtime/JobScheduler.cs` | 167 |
| `ScheduleParallelFor` | `JobScheduler` | `JobHandle ScheduleParallelFor(` | `YamaEngine/Runtime/JobScheduler.cs` | 499 |
| `Seconds` | `RuntimeLifetimeComponent` | `float Seconds` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 505 |
| `SecondsWait` | `RuntimeWait` | `SecondsWait(float seconds)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 536 |
| `SetCategoryBudget` | `BudgetEntry` | `void SetCategoryBudget(string category, long budgetBytes)` | `YamaEngine/Runtime/StreamingManager.cs` | 685 |
| `SetDefaultBudgets` | `BudgetEntry` | `void SetDefaultBudgets(` | `YamaEngine/Runtime/StreamingManager.cs` | 702 |
| `ShaderName` | `ComputeTask` | `string ShaderName` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 62 |
| `Signal` | `JobFence` | `void Signal()` | `YamaEngine/Runtime/JobScheduler.cs` | 305 |
| `Signal` | `JobFence` | `void Signal(int count)` | `YamaEngine/Runtime/JobScheduler.cs` | 311 |
| `SizeBytes` | `BudgetEntry` | `long SizeBytes` | `YamaEngine/Runtime/StreamingManager.cs` | 829 |
| `SizeBytes` | `LruCache` | `long SizeBytes` | `YamaEngine/Runtime/StreamingManager.cs` | 113 |
| `SizeBytes` | `StreamRequest` | `long SizeBytes` | `YamaEngine/Runtime/StreamingManager.cs` | 33 |
| `Skipped` | `SubsystemExecutionScheduler` | `int Skipped` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 59 |
| `Slot` | `RuntimeSaveSnapshot` | `RuntimeSaveSlot Slot` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 828 |
| `SourceBuffer` | `MultiThreadedCommandRecord` | `CommandBuffer SourceBuffer` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 392 |
| `SourceBuffer` | `RenderPassDescriptor` | `CommandBuffer SourceBuffer` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 330 |
| `SourceCount` | `MultiThreadedCommandRecord` | `int SourceCount` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 394 |
| `SourceStartIndex` | `MultiThreadedCommandRecord` | `int SourceStartIndex` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 393 |
| `Start` | `AsyncComputeManager` | `void Start()` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 542 |
| `Start` | `AsyncComputeQueue` | `void Start()` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 179 |
| `Start` | `JobScheduler` | `void Start()` | `YamaEngine/Runtime/JobScheduler.cs` | 401 |
| `Start` | `MultiThreadedCommandRecord` | `void Start()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 429 |
| `Start` | `RuntimeCoroutineScheduler` | `RuntimeCoroutine Start(IEnumerable<object?> routine, string name = "Coroutine")` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 592 |
| `Start` | `RuntimeLifecycleHost` | `void Start()` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 176 |
| `Start` | `RuntimeLifecycleSystemBase` | `virtual void Start(RuntimeLifecycleHost host)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 116 |
| `Start` | `RuntimeStateMachine` | `void Start()` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 716 |
| `Start` | `StreamingManager` | `void Start()` | `YamaEngine/Runtime/StreamingManager.cs` | 901 |
| `StartIndex` | `PassRange` | `readonly int StartIndex` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 291 |
| `StartIndex` | `RenderPassDescriptor` | `int StartIndex` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 333 |
| `State` | `ComputeTask` | `ComputeTaskState State` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 82 |
| `State` | `RuntimeStateDefinition` | `TState State` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 672 |
| `State` | `StreamRequest` | `StreamRequestState State` | `YamaEngine/Runtime/StreamingManager.cs` | 39 |
| `Steal` | `WorkStealingDeque` | `IJob? Steal()` | `YamaEngine/Runtime/JobScheduler.cs` | 260 |
| `Step` | `RuntimeClock` | `RuntimeFrameContext Step(float realDeltaTime)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 63 |
| `Stop` | `AsyncComputeManager` | `void Stop()` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 552 |
| `Stop` | `JobScheduler` | `void Stop()` | `YamaEngine/Runtime/JobScheduler.cs` | 422 |
| `Stop` | `MultiThreadedCommandRecord` | `void Stop()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 440 |
| `Stop` | `RuntimeLifecycleHost` | `void Stop()` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 205 |
| `Stop` | `RuntimeLifecycleSystemBase` | `virtual void Stop(RuntimeLifecycleHost host)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 119 |
| `Stop` | `StreamingManager` | `void Stop()` | `YamaEngine/Runtime/StreamingManager.cs` | 911 |
| `StreamRequest` | `StreamRequest` | `StreamRequest(Guid resourceId, StreamResourceType type, int priority = 0)` | `YamaEngine/Runtime/StreamingManager.cs` | 47 |
| `StreamingCount` | `MeshStreamEntry` | `int StreamingCount` | `YamaEngine/Runtime/StreamingManager.cs` | 482 |
| `StreamingManager` | `StreamingManager` | `StreamingManager(long memoryBudget = 512 * 1024 * 1024)` | `YamaEngine/Runtime/StreamingManager.cs` | 881 |
| `StringParam` | `CommandEntry` | `readonly string? StringParam` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 177 |
| `Submit` | `AsyncComputeQueue` | `void Submit(ComputeTask task)` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 189 |
| `Submit` | `MultiThreadedCommandRecord` | `ReadOnlySpan<CommandBuffer> Submit()` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 648 |
| `SubmitRange` | `AsyncComputeQueue` | `void SubmitRange(IEnumerable<ComputeTask> tasks)` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 200 |
| `SubmitRequest` | `StreamingManager` | `void SubmitRequest(StreamRequest request)` | `YamaEngine/Runtime/StreamingManager.cs` | 921 |
| `SubmitRequests` | `StreamingManager` | `void SubmitRequests(IEnumerable<StreamRequest> requests)` | `YamaEngine/Runtime/StreamingManager.cs` | 934 |
| `SubmitTask` | `AsyncComputeManager` | `void SubmitTask(ComputeTask task)` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 561 |
| `SubsystemExecutionScheduler` | `SubsystemExecutionScheduler` | `SubsystemExecutionScheduler(ExecutionScheduleOptions? options = null)` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 53 |
| `Success` | `RuntimeLoadResult` | `bool Success` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 90 |
| `SupportsResize` | `RuntimeGameLoop` | `bool SupportsResize` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 23 |
| `SyncEntitiesToObjects` | `RuntimeGameObjectEntityBridge` | `void SyncEntitiesToObjects()` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 311 |
| `SyncObjectsToEntities` | `RuntimeGameObjectEntityBridge` | `void SyncObjectsToEntities()` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 294 |
| `Systems` | `RuntimeLifecycleHost` | `IReadOnlyList<IRuntimeLifecycleSystem> Systems` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 140 |
| `Tag` | `RuntimeTagComponent` | `string Tag` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 452 |
| `TaskGraphScheduler` | `TaskGraphScheduler` | `TaskGraphScheduler()` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 315 |
| `TasksParallelized` | `TaskGraphScheduler` | `long TasksParallelized` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 313 |
| `TasksScheduled` | `TaskGraphScheduler` | `long TasksScheduled` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 310 |
| `TextureId` | `PageKey` | `readonly Guid TextureId` | `YamaEngine/Runtime/StreamingManager.cs` | 270 |
| `ThreadGroupsX` | `ComputeTask` | `int ThreadGroupsX` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 65 |
| `ThreadGroupsY` | `ComputeTask` | `int ThreadGroupsY` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 66 |
| `ThreadGroupsZ` | `ComputeTask` | `int ThreadGroupsZ` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 67 |
| `Tick` | `RuntimeBehaviorGraph` | `RuntimeBehaviorResult Tick(string startNode, RuntimeBehaviorContext context)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 771 |
| `Tick` | `RuntimeBridgeSystem` | `override void Tick(RuntimeFrameContext frame, RuntimeLifecycleHost host)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 359 |
| `Tick` | `RuntimeCoroutineScheduler` | `void Tick(RuntimeFrameContext? frame = null)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 599 |
| `Tick` | `RuntimeGameLoop` | `RuntimeTickResult Tick(float deltaTime)` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 39 |
| `Tick` | `RuntimeLifecycleHost` | `RuntimeFrameContext Tick(float realDeltaTime)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 188 |
| `Tick` | `RuntimeLifecycleSystemBase` | `virtual void Tick(RuntimeFrameContext frame, RuntimeLifecycleHost host)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 117 |
| `Tick` | `RuntimeStateMachine` | `void Tick(float deltaTime)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 723 |
| `Tick` | `RuntimeWait` | `override bool Tick(RuntimeFrameContext frame)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 537 |
| `Tick` | `RuntimeWait` | `override bool Tick(RuntimeFrameContext frame)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 549 |
| `Tick` | `RuntimeWait` | `override bool Tick(RuntimeFrameContext frame)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 560 |
| `Tick` | `RuntimeWaitInstruction` | `abstract bool Tick(RuntimeFrameContext frame)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 523 |
| `Tick` | `SubsystemExecutionScheduler` | `int Tick()` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 2556 |
| `TimeScale` | `RuntimeClockOptions` | `float TimeScale` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 41 |
| `ToString` | `ExecutionLedgerRow` | `override string ToString()` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 31 |
| `TotalBudget` | `BudgetEntry` | `long TotalBudget` | `YamaEngine/Runtime/StreamingManager.cs` | 667 |
| `TotalBudgetTicks` | `SubsystemExecutionScheduler` | `const int TotalBudgetTicks = 1825` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 42 |
| `TotalBytesStreamed` | `StreamingManager` | `long TotalBytesStreamed` | `YamaEngine/Runtime/StreamingManager.cs` | 876 |
| `TotalCommandsSubmitted` | `MultiThreadedCommandRecord` | `long TotalCommandsSubmitted` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 385 |
| `TotalCompleted` | `AsyncComputeQueue` | `long TotalCompleted` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 158 |
| `TotalDispatched` | `AsyncComputeQueue` | `long TotalDispatched` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 155 |
| `TotalEntries` | `SubsystemExecutionScheduler` | `const int TotalEntries = 616` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 39 |
| `TotalRecordTimeMs` | `MultiThreadedCommandRecord` | `double TotalRecordTimeMs` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 388 |
| `TotalRequestsProcessed` | `StreamingManager` | `long TotalRequestsProcessed` | `YamaEngine/Runtime/StreamingManager.cs` | 879 |
| `TotalThreadGroups` | `ComputeTask` | `int TotalThreadGroups` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 112 |
| `TotalTime` | `RuntimeClock` | `float TotalTime` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 58 |
| `TotalTimeSeconds` | `RuntimeGameLoop` | `float TotalTimeSeconds` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 16 |
| `TotalTimeSeconds` | `RuntimeTickResult` | `float TotalTimeSeconds` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 135 |
| `TotalUsageRatio` | `BudgetEntry` | `float TotalUsageRatio` | `YamaEngine/Runtime/StreamingManager.cs` | 673 |
| `TotalUsed` | `BudgetEntry` | `long TotalUsed` | `YamaEngine/Runtime/StreamingManager.cs` | 670 |
| `TouchResource` | `BudgetEntry` | `void TouchResource(Guid resourceId, long frame)` | `YamaEngine/Runtime/StreamingManager.cs` | 740 |
| `Transitioned` | `RuntimeStateMachine` | `event Action<TState, TState, string>? Transitioned` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 704 |
| `Transitions` | `RuntimeStateDefinition` | `IReadOnlyList<RuntimeTransition<TState>> Transitions` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 673 |
| `TriangleCount` | `LodLevel` | `int TriangleCount` | `YamaEngine/Runtime/StreamingManager.cs` | 451 |
| `TryCreate` | `RuntimeComponentRegistry` | `bool TryCreate(string typeName, out IComponent? component)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 401 |
| `TryGet` | `LruCache` | `bool TryGet(TKey key, out TValue? value)` | `YamaEngine/Runtime/StreamingManager.cs` | 131 |
| `TryGetEntity` | `RuntimeGameObjectEntityBridge` | `bool TryGetEntity(Guid objectId, out int entityId)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 281 |
| `TryGetObject` | `RuntimeGameObjectEntityBridge` | `bool TryGetObject(int entityId, out SceneObject? obj)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 292 |
| `TryReservePage` | `PageData` | `bool TryReservePage(Guid textureId, int mipLevel, int pageX, int pageY)` | `YamaEngine/Runtime/StreamingManager.cs` | 335 |
| `Type` | `CommandEntry` | `readonly CommandType Type` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 174 |
| `TypeName` | `RuntimeComponentDescriptor` | `string TypeName` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 365 |
| `Unbind` | `RuntimeGameObjectEntityBridge` | `bool Unbind(Guid objectId, bool destroyEntity = false)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 324 |
| `UnregisterResource` | `BudgetEntry` | `void UnregisterResource(Guid resourceId)` | `YamaEngine/Runtime/StreamingManager.cs` | 752 |
| `UnscaledTotalTime` | `RuntimeClock` | `float UnscaledTotalTime` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 59 |
| `Until` | `RuntimeWait` | `static RuntimeWaitInstruction Until(Func<bool> predicate)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 530 |
| `Update` | `RuntimeBobbingComponent` | `void Update(float deltaTime, SceneObject owner)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 488 |
| `Update` | `RuntimeLifetimeComponent` | `void Update(float deltaTime, SceneObject owner)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 509 |
| `Update` | `RuntimeRotatorComponent` | `void Update(float deltaTime, SceneObject owner)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 466 |
| `Update` | `RuntimeTagComponent` | `void Update(float deltaTime, SceneObject owner)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 453 |
| `UpdateDistancesAndGenerateRequests` | `MeshStreamEntry` | `List<StreamRequest> UpdateDistancesAndGenerateRequests(` | `YamaEngine/Runtime/StreamingManager.cs` | 536 |
| `UpdateFrame` | `StreamingManager` | `void UpdateFrame(Dictionary<Guid, float>? meshDistances = null)` | `YamaEngine/Runtime/StreamingManager.cs` | 948 |
| `UsageRatio` | `BudgetEntry` | `float UsageRatio` | `YamaEngine/Runtime/StreamingManager.cs` | 657 |
| `UseFixedStep` | `RuntimeLoopOptions` | `bool UseFixedStep` | `YamaEngine/Runtime/RuntimeGameLoop.cs` | 123 |
| `UsedBytes` | `BudgetEntry` | `long UsedBytes` | `YamaEngine/Runtime/StreamingManager.cs` | 656 |
| `UserData` | `ComputeTask` | `object? UserData` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 79 |
| `UserData` | `StreamRequest` | `object? UserData` | `YamaEngine/Runtime/StreamingManager.cs` | 45 |
| `Value` | `LruCache` | `TValue Value` | `YamaEngine/Runtime/StreamingManager.cs` | 112 |
| `Verify` | `SubsystemExecutionDeep` | `static bool Verify(out string reason)` | `YamaEngine/Runtime/SubsystemExecutionDeep.cs` | 1958 |
| `Verify` | `SubsystemExecutionPlan` | `static bool Verify(out string reason)` | `YamaEngine/Runtime/SubsystemExecutionPlan.cs` | 728 |
| `Verify` | `SubsystemExecutionScheduler` | `static bool Verify(out string reason)` | `YamaEngine/Runtime/SubsystemExecutionScheduler.cs` | 2616 |
| `Version` | `RuntimeSaveSnapshot` | `int Version` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 827 |
| `VertexCount` | `LodLevel` | `int VertexCount` | `YamaEngine/Runtime/StreamingManager.cs` | 450 |
| `VirtualTexturingStreamer` | `PageData` | `VirtualTexturingStreamer(int pageSize = 128)` | `YamaEngine/Runtime/StreamingManager.cs` | 324 |
| `VtStreamer` | `StreamingManager` | `VirtualTexturingStreamer VtStreamer` | `YamaEngine/Runtime/StreamingManager.cs` | 858 |
| `Wait` | `JobFence` | `void Wait(int target)` | `YamaEngine/Runtime/JobScheduler.cs` | 319 |
| `WaitAsync` | `JobHandle` | `Task WaitAsync()` | `YamaEngine/Runtime/JobScheduler.cs` | 71 |
| `Width` | `PageData` | `int Width` | `YamaEngine/Runtime/StreamingManager.cs` | 297 |
| `WithResource` | `ComputeTask` | `ComputeTask WithResource(Guid resourceId, ComputeResourceAccess access)` | `YamaEngine/Runtime/AsyncComputeManager.cs` | 103 |
| `WorkStealingDeque` | `WorkStealingDeque` | `WorkStealingDeque(int capacity = 256)` | `YamaEngine/Runtime/JobScheduler.cs` | 198 |
| `WorkerCount` | `JobScheduler` | `int WorkerCount` | `YamaEngine/Runtime/JobScheduler.cs` | 370 |
| `WorkerCount` | `MultiThreadedCommandRecord` | `int WorkerCount` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 376 |
| `WorkerThreadId` | `MultiThreadedCommandRecord` | `int WorkerThreadId` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 395 |
| `WorkerThreadId` | `PassRange` | `readonly int WorkerThreadId` | `YamaEngine/Runtime/GpuCommandRecorder.cs` | 297 |
| `World` | `RuntimeLifecycleHost` | `RuntimeWorld World` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 138 |
| `World` | `RuntimeLoadResult` | `RuntimeWorld? World` | `YamaEngine/Runtime/RuntimeSceneLoader.cs` | 88 |
| `Write` | `RuntimeSaveGameStore` | `byte[] Write(RuntimeSaveSnapshot snapshot)` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 887 |
| `class` | `RuntimeLifecycleHost` | `RuntimeLifecycleHost AddService<T>(T service) where T : class` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 143 |
| `class` | `RuntimeLifecycleHost` | `T GetService<T>() where T : class` | `YamaEngine/Runtime/RuntimeFeatureSuite.cs` | 149 |
| `dependsOn` | `JobScheduler` | `JobHandle Schedule<T>(IJob<T> job, out Task<T> resultTask, JobHandle? dependsOn = null)` | `YamaEngine/Runtime/JobScheduler.cs` | 484 |
| `operator` | `JobHandle` | `static bool operator ==(JobHandle a, JobHandle b)` | `YamaEngine/Runtime/JobScheduler.cs` | 116 |
| `operator` | `JobHandle` | `static bool operator !=(JobHandle a, JobHandle b)` | `YamaEngine/Runtime/JobScheduler.cs` | 117 |
| `切换距离` | `LodLevel` | `float SwitchDistance;    // 切换距离` | `YamaEngine/Runtime/StreamingManager.cs` | 449 |
| `屏占比阈值` | `LodLevel` | `float ScreenSize;       // 屏占比阈值` | `YamaEngine/Runtime/StreamingManager.cs` | 448 |
