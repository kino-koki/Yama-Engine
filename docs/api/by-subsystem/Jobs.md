# API 参考 · Jobs

> 源码目录 `Jobs` 下 1 个 C# 文件、11 个类型声明、39 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 1 |
| 类型声明 | 11 |
| 公开/受保护成员 | 39 |
| 带 XML/行注释的类型 | 7 |
| 源码行数（含注释与空行） | 551 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Jobs` — 11 个类型

## 类型与成员

### 源文件 `YamaEngine/Jobs/JobSystem.cs`

该文件 551 行；下列 11 个类型声明。
文件级 using（6）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Threading`

#### `YamaEngine.Jobs.IJob`

- 类别：`public interface`
- 声明位置：`YamaEngine/Jobs/JobSystem.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Jobs`
- 源码注释摘要：summary>所有 Job 必须实现的接口。</summary>

#### `YamaEngine.Jobs.IJob`

- 类别：`public interface`
- 声明位置：`YamaEngine/Jobs/JobSystem.cs:26`
- 继承/泛型尾缀：`<in T>`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Jobs`
- 源码注释摘要：summary>带依赖数据入参的 Job。</summary>

#### `YamaEngine.Jobs.JobPriority`

- 类别：`public enum`
- 声明位置：`YamaEngine/Jobs/JobSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Jobs`

#### `YamaEngine.Jobs.JobHandle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Jobs/JobSystem.cs:46`
- 继承/泛型尾缀：`: IEquatable<JobHandle>`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Jobs`
- 源码注释摘要：summary> / JobHandle 表示一个异步任务的完成状态。 / 可用于：等待单个任务、组合多个任务、建立依赖链。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsValid` | 51 |  |
| `bool IsCompleted` | 52 |  |
| `void Complete()` | 55 | summary>阻塞等待此任务完成。</summary> |
| `static JobHandle Combine(params JobHandle[] handles)` | 64 | summary> |
| `bool Equals(JobHandle other)` | 75 |  |
| `override bool Equals(object? obj)` | 76 |  |
| `override int GetHashCode()` | 77 |  |
| `static bool operator ==(JobHandle a, JobHandle b)` | 78 |  |
| `static bool operator !=(JobHandle a, JobHandle b)` | 79 |  |

#### `YamaEngine.Jobs.IJobParallelFor`

- 类别：`public interface`
- 声明位置：`YamaEngine/Jobs/JobSystem.cs:84`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Jobs`
- 源码注释摘要：summary>数据并行 Job：将 [0, length) 切分为多个批次并行执行。</summary>

#### `YamaEngine.Jobs.WorkStealingDeque`

- 类别：`internal class`
- 声明位置：`YamaEngine/Jobs/JobSystem.cs:93`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Jobs`
- 源码注释摘要：summary> / 每个工作线程一个本地队列。支持 LIFO（自己执行）和 FIFO（被窃取）混合策略。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void PushLocal(JobEntry job)` | 99 |  |
| `bool TryPopLocal(out JobEntry job)` | 104 |  |
| `bool TrySteal(out JobEntry job)` | 118 |  |
| `void PushStealable(JobEntry job)` | 123 |  |
| `int Count` | 128 |  |

#### `YamaEngine.Jobs.JobEntry`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Jobs/JobSystem.cs:137`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Jobs`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 139 |  |
| `Action Execute` | 140 |  |
| `JobPriority Priority` | 141 |  |
| `int DependencyCount` | 142 |  |

#### `YamaEngine.Jobs.CombinedJobState`

- 类别：`internal class`
- 声明位置：`YamaEngine/Jobs/JobSystem.cs:146`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Jobs`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int RemainingCount` | 148 |  |
| `JobHandle Continuation` | 149 |  |

#### `YamaEngine.Jobs.JobSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Jobs/JobSystem.cs:164`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Jobs`
- 源码注释摘要：summary> / yama引擎并行任务系统。通过工作窃取算法在多线程上调度 IJob。 / 用法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static JobSystem Instance` | 167 |  |
| `int WorkerCount` | 171 | summary>工作线程数。自动设为 CPU 核数 - 1（保留主线程）。</summary> |
| `int ParallelBatchSize` | 174 | summary>并行批次大小。</summary> |
| `int TotalJobsScheduled` | 187 |  |
| `int TotalJobsStolen` | 188 |  |
| `int ActiveJobCount` | 189 |  |
| `int QueuedJobCount` | 190 |  |
| `JobSystem(int? workerCount = null)` | 201 |  |
| `JobHandle Schedule(Action action, JobPriority priority = JobPriority.Normal)` | 238 | summary>调度一个无参 Action 为 Job，返回 JobHandle。</summary> |
| `JobHandle Schedule(Action action, JobHandle dependency, JobPriority priority = JobPriority.Normal)` | 273 | summary>调度带依赖的 Job。所有依赖完成后才会执行。</summary> |
| `JobHandle ScheduleParallelFor(int start, int end, Action<int> body, JobPriority priority = JobPriority.Normal)` | 288 | summary>调度 ParallelFor 数据并行任务。</summary> |
| `JobHandle ScheduleParallelFor<T>(T job, int length, int batchSize = 64)` | 315 | summary>调度 ParallelFor 带 IJobParallelFor 接口。</summary> |
| `JobHandle CreateBarrier()` | 327 | summary>创建一个 Barrier JobHandle —— 在此之后调度的所有 Job 完成后，Barrier 才算完成。</summary> |
| `void WaitAll()` | 336 | summary>阻塞等待所有已调度的 Job 完成。</summary> |
| `void TryExecuteMainThreadJob()` | 346 | summary>尝试执行主线程队列中的任务（编辑器主循环中调用）。</summary> |
| `void Dispose()` | 519 |  |

#### `YamaEngine.Jobs.JobCompletionState`

- 类别：`internal class`
- 声明位置：`YamaEngine/Jobs/JobSystem.cs:533`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Jobs`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsCompleted` | 536 |  |
| `void MarkCompleted()` | 537 |  |

#### `YamaEngine.Jobs.NativeJob`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Jobs/JobSystem.cs:542`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Jobs`
- 源码注释摘要：summary>提供低开销的 Native 级 Job 调度（跳过 Action 闭包分配）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static JobHandle Schedule(void* functionPtr, void* userData, JobPriority priority = JobPriority.Normal)` | 544 |  |

