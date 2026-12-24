# 签名倒排索引 · `YamaEngine.Jobs`

> 39 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 39 |
| 不同成员名 | 34 |
| 涉及类型 | 7 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `ActiveJobCount` | `JobSystem` | `int ActiveJobCount` | `YamaEngine/Jobs/JobSystem.cs` | 189 |
| `Combine` | `JobHandle` | `static JobHandle Combine(params JobHandle[] handles)` | `YamaEngine/Jobs/JobSystem.cs` | 64 |
| `Complete` | `JobHandle` | `void Complete()` | `YamaEngine/Jobs/JobSystem.cs` | 55 |
| `Continuation` | `CombinedJobState` | `JobHandle Continuation` | `YamaEngine/Jobs/JobSystem.cs` | 149 |
| `Count` | `WorkStealingDeque` | `int Count` | `YamaEngine/Jobs/JobSystem.cs` | 128 |
| `CreateBarrier` | `JobSystem` | `JobHandle CreateBarrier()` | `YamaEngine/Jobs/JobSystem.cs` | 327 |
| `DependencyCount` | `JobEntry` | `int DependencyCount` | `YamaEngine/Jobs/JobSystem.cs` | 142 |
| `Dispose` | `JobSystem` | `void Dispose()` | `YamaEngine/Jobs/JobSystem.cs` | 519 |
| `Equals` | `JobHandle` | `bool Equals(JobHandle other)` | `YamaEngine/Jobs/JobSystem.cs` | 75 |
| `Equals` | `JobHandle` | `override bool Equals(object? obj)` | `YamaEngine/Jobs/JobSystem.cs` | 76 |
| `Execute` | `JobEntry` | `Action Execute` | `YamaEngine/Jobs/JobSystem.cs` | 140 |
| `GetHashCode` | `JobHandle` | `override int GetHashCode()` | `YamaEngine/Jobs/JobSystem.cs` | 77 |
| `Instance` | `JobSystem` | `static JobSystem Instance` | `YamaEngine/Jobs/JobSystem.cs` | 167 |
| `IsCompleted` | `JobCompletionState` | `bool IsCompleted` | `YamaEngine/Jobs/JobSystem.cs` | 536 |
| `IsCompleted` | `JobHandle` | `bool IsCompleted` | `YamaEngine/Jobs/JobSystem.cs` | 52 |
| `IsValid` | `JobHandle` | `bool IsValid` | `YamaEngine/Jobs/JobSystem.cs` | 51 |
| `JobSystem` | `JobSystem` | `JobSystem(int? workerCount = null)` | `YamaEngine/Jobs/JobSystem.cs` | 201 |
| `MarkCompleted` | `JobCompletionState` | `void MarkCompleted()` | `YamaEngine/Jobs/JobSystem.cs` | 537 |
| `ParallelBatchSize` | `JobSystem` | `int ParallelBatchSize` | `YamaEngine/Jobs/JobSystem.cs` | 174 |
| `Priority` | `JobEntry` | `JobPriority Priority` | `YamaEngine/Jobs/JobSystem.cs` | 141 |
| `PushLocal` | `WorkStealingDeque` | `void PushLocal(JobEntry job)` | `YamaEngine/Jobs/JobSystem.cs` | 99 |
| `PushStealable` | `WorkStealingDeque` | `void PushStealable(JobEntry job)` | `YamaEngine/Jobs/JobSystem.cs` | 123 |
| `QueuedJobCount` | `JobSystem` | `int QueuedJobCount` | `YamaEngine/Jobs/JobSystem.cs` | 190 |
| `RemainingCount` | `CombinedJobState` | `int RemainingCount` | `YamaEngine/Jobs/JobSystem.cs` | 148 |
| `Schedule` | `JobSystem` | `JobHandle Schedule(Action action, JobPriority priority = JobPriority.Normal)` | `YamaEngine/Jobs/JobSystem.cs` | 238 |
| `Schedule` | `JobSystem` | `JobHandle Schedule(Action action, JobHandle dependency, JobPriority priority = JobPriority.Normal)` | `YamaEngine/Jobs/JobSystem.cs` | 273 |
| `Schedule` | `NativeJob` | `static JobHandle Schedule(void* functionPtr, void* userData, JobPriority priority = JobPriority.Normal)` | `YamaEngine/Jobs/JobSystem.cs` | 544 |
| `ScheduleParallelFor` | `JobSystem` | `JobHandle ScheduleParallelFor(int start, int end, Action<int> body, JobPriority priority = JobPriority.Normal)` | `YamaEngine/Jobs/JobSystem.cs` | 288 |
| `TotalJobsScheduled` | `JobSystem` | `int TotalJobsScheduled` | `YamaEngine/Jobs/JobSystem.cs` | 187 |
| `TotalJobsStolen` | `JobSystem` | `int TotalJobsStolen` | `YamaEngine/Jobs/JobSystem.cs` | 188 |
| `TryExecuteMainThreadJob` | `JobSystem` | `void TryExecuteMainThreadJob()` | `YamaEngine/Jobs/JobSystem.cs` | 346 |
| `TryPopLocal` | `WorkStealingDeque` | `bool TryPopLocal(out JobEntry job)` | `YamaEngine/Jobs/JobSystem.cs` | 104 |
| `TrySteal` | `WorkStealingDeque` | `bool TrySteal(out JobEntry job)` | `YamaEngine/Jobs/JobSystem.cs` | 118 |
| `Version` | `JobEntry` | `int Version` | `YamaEngine/Jobs/JobSystem.cs` | 139 |
| `WaitAll` | `JobSystem` | `void WaitAll()` | `YamaEngine/Jobs/JobSystem.cs` | 336 |
| `WorkerCount` | `JobSystem` | `int WorkerCount` | `YamaEngine/Jobs/JobSystem.cs` | 171 |
| `batchSize` | `JobSystem` | `JobHandle ScheduleParallelFor<T>(T job, int length, int batchSize = 64)` | `YamaEngine/Jobs/JobSystem.cs` | 315 |
| `operator` | `JobHandle` | `static bool operator ==(JobHandle a, JobHandle b)` | `YamaEngine/Jobs/JobSystem.cs` | 78 |
| `operator` | `JobHandle` | `static bool operator !=(JobHandle a, JobHandle b)` | `YamaEngine/Jobs/JobSystem.cs` | 79 |
