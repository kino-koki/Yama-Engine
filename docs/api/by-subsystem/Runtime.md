# API 参考 · Runtime

> 源码目录 `Runtime` 下 13 个 C# 文件、100 个类型声明、641 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 13 |
| 类型声明 | 100 |
| 公开/受保护成员 | 641 |
| 带 XML/行注释的类型 | 53 |
| 源码行数（含注释与空行） | 10537 |
| 涉及命名空间 | 4 |

---

## 本组命名空间

- `YamaEngine.Runtime` — 85 个类型
- `YamaEngine.Runtime.Scripting` — 8 个类型
- `YamaEngine.Runtime.Physics` — 4 个类型
- `YamaEngine.Runtime.GeneratedCatalog` — 3 个类型

## 类型与成员

### 源文件 `YamaEngine/Runtime/AsyncComputeManager.cs`

该文件 697 行；下列 7 个类型声明。
文件级 using（8）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Runtime.CompilerServices`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Runtime.ComputeResourceAccess`

- 类别：`public enum`
- 声明位置：`YamaEngine/Runtime/AsyncComputeManager.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 计算任务对资源的访问类型 / /summary>

#### `YamaEngine.Runtime.ComputeResourceDependency`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Runtime/AsyncComputeManager.cs:29`
- 继承/泛型尾缀：`: IEquatable<ComputeResourceDependency>`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 资源依赖描述 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Guid ResourceId` | 31 |  |
| `readonly ComputeResourceAccess Access` | 32 |  |
| `ComputeResourceDependency(Guid resourceId, ComputeResourceAccess access)` | 34 |  |
| `bool IsRead` | 40 |  |
| `bool IsWrite` | 41 |  |
| `bool Equals(ComputeResourceDependency other)` | 43 |  |
| `override bool Equals(object? obj)` | 45 |  |
| `override int GetHashCode()` | 46 |  |

#### `YamaEngine.Runtime.ComputeTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/AsyncComputeManager.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 异步计算任务描述，包含 Shader、Dispatch 参数和资源依赖。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 59 | summary>任务唯一标识</summary> |
| `string ShaderName` | 62 | summary>Compute Shader 标识</summary> |
| `int ThreadGroupsX` | 65 | summary>Dispatch X/Y/Z 线程组维度</summary> |
| `int ThreadGroupsY` | 66 |  |
| `int ThreadGroupsZ` | 67 |  |
| `List<ComputeResourceDependency> ResourceDependencies` | 70 | summary>资源依赖列表</summary> |
| `int Priority` | 73 | summary>任务优先级（数值越大越优先）</summary> |
| `Action<ComputeTask>? OnComplete` | 76 | summary>任务完成回调</summary> |
| `object? UserData` | 79 | summary>用户数据</summary> |
| `ComputeTaskState State` | 82 | summary>任务状态</summary> |
| `double ExecutionTimeMs` | 85 | summary>执行耗时（毫秒）</summary> |
| `ComputeTask(` | 87 |  |
| `ComputeTask WithResource(Guid resourceId, ComputeResourceAccess access)` | 103 | summary> |
| `int TotalThreadGroups` | 112 | summary> |

#### `YamaEngine.Runtime.ComputeTaskState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Runtime/AsyncComputeManager.cs:118`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 计算任务状态 / /summary>

#### `YamaEngine.Runtime.AsyncComputeQueue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/AsyncComputeManager.cs:136`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 与 Graphics 队列并行执行的 Compute 队列。 / 管理提交到 GPU Compute Engine 的任务执行。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 146 | summary>队列名称</summary> |
| `bool IsRunning` | 149 | summary>是否运行中</summary> |
| `int PendingCount` | 152 | summary>队列中待执行任务数</summary> |
| `long TotalDispatched` | 155 | summary>总已派发任务数</summary> |
| `long TotalCompleted` | 158 | summary>总已完成任务数</summary> |
| `AsyncComputeQueue(string name = "AsyncCompute")` | 164 | summary> |
| `void Start()` | 179 | summary> |
| `void Submit(ComputeTask task)` | 189 | summary> |
| `void SubmitRange(IEnumerable<ComputeTask> tasks)` | 200 | summary> |
| `void Flush()` | 209 | summary> |
| `void Dispose()` | 274 |  |

#### `YamaEngine.Runtime.TaskGraphScheduler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/AsyncComputeManager.cs:295`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 任务图调度器。 / 基于资源依赖分析构建任务有向无环图（DAG），

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long TasksScheduled` | 310 | summary>已调度任务总数</summary> |
| `long TasksParallelized` | 313 | summary>并行执行的任务组数</summary> |
| `TaskGraphScheduler()` | 315 |  |
| `void AddTask(ComputeTask task)` | 326 | summary> |
| `void BuildDependencyGraph()` | 337 | summary> |
| `List<List<ComputeTask>> ComputeParallelBatches()` | 409 | summary> |
| `void ExecuteBatches(AsyncComputeQueue queue)` | 461 | summary> |
| `void Clear()` | 487 | summary> |

#### `YamaEngine.Runtime.AsyncComputeManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/AsyncComputeManager.cs:505`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 异步计算管线管理器。 / 协调 AsyncComputeQueue 和 TaskGraphScheduler，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AsyncComputeQueue ComputeQueue` | 515 | summary>计算队列</summary> |
| `TaskGraphScheduler GraphScheduler` | 518 | summary>任务图调度器</summary> |
| `bool IsRunning` | 521 | summary>是否运行中</summary> |
| `int PendingTaskCount` | 524 | summary>待处理任务数</summary> |
| `AsyncComputeManager()` | 532 |  |
| `void Start()` | 542 | summary> |
| `void Stop()` | 552 | summary> |
| `void SubmitTask(ComputeTask task)` | 561 | summary> |
| `void EnqueueTasks(params ComputeTask[] tasks)` | 572 | summary> |
| `void Flush()` | 585 | summary> |
| `static ComputeTask CreateParticleSimulationTask(` | 611 | summary> |
| `static ComputeTask CreateLodComputeTask(` | 627 | summary> |
| `static ComputeTask CreatePhysicsSolveTask(` | 643 | summary> |
| `static ComputeTask CreateTextureStreamingTask(` | 659 | summary> |
| `string GetStats()` | 677 | summary> |
| `void Dispose()` | 685 |  |

### 源文件 `YamaEngine/Runtime/GeneratedCatalog/RuntimeGeneratedCatalogCore.cs`

该文件 72 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Linq`

#### `YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedComponentPreset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/GeneratedCatalog/RuntimeGeneratedCatalogCore.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Runtime.GeneratedCatalog`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Key` | 14 |  |
| `string Category` | 15 |  |
| `string DisplayName` | 16 |  |
| `string Description` | 17 |  |
| `int Priority` | 18 |  |
| `string[] Tags` | 19 |  |
| `Dictionary<string, string> Defaults` | 20 |  |
| `bool HasTag(string tag)` | 22 |  |
| `Dictionary<string, object> BuildRuntimeValues(Dictionary<string, object>? overrides = null)` | 24 |  |

#### `YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalog`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/GeneratedCatalog/RuntimeGeneratedCatalogCore.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Runtime.GeneratedCatalog`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 40 |  |
| `IEnumerable<RuntimeGeneratedComponentPreset> Items` | 41 |  |
| `RuntimeGeneratedCatalog Add(RuntimeGeneratedComponentPreset preset)` | 43 |  |
| `bool TryGet(string key, out RuntimeGeneratedComponentPreset? preset)` | 50 |  |
| `IEnumerable<RuntimeGeneratedComponentPreset> Query(string category, params string[] tags)` | 52 |  |

#### `YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap`

- 类别：`public static class`
- 声明位置：`YamaEngine/Runtime/GeneratedCatalog/RuntimeGeneratedCatalogCore.cs:62`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Runtime.GeneratedCatalog`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RuntimeGeneratedCatalog CreateDefault()` | 64 |  |

### 源文件 `YamaEngine/Runtime/GpuCommandRecorder.cs`

该文件 677 行；下列 7 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Runtime.CommandBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/GpuCommandRecorder.cs:17`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / GPU 命令缓冲抽象（对应 Vulkan CommandBuffer / D3D12 CommandList） / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CommandCount` | 24 | summary>缓冲包含的命令数</summary> |
| `int OwnerThreadId` | 27 | summary>所属 Worker 线程 ID（-1 表示主线程）</summary> |
| `bool IsOpen` | 30 | summary>是否已打开</summary> |
| `CommandBuffer(int ownerThreadId = -1)` | 32 |  |
| `void Open()` | 40 | summary>打开缓冲区准备录制</summary> |
| `void Close()` | 47 | summary>关闭缓冲区（结束录制）</summary> |
| `void Draw(int vertexCount, int instanceCount = 1, int firstVertex = 0, int firstInstance = 0)` | 53 | summary>添加绘制命令</summary> |
| `void DrawIndexed(` | 60 | summary>添加索引绘制命令</summary> |
| `void Dispatch(int threadGroupsX, int threadGroupsY, int threadGroupsZ)` | 69 | summary>添加 Compute Dispatch 命令</summary> |
| `void BindPipeline(Guid pipelineId)` | 76 | summary>添加管线绑定命令</summary> |
| `void ResourceBarrier(Guid resource, string barrierType)` | 83 | summary>添加资源屏障命令</summary> |
| `void BeginRenderPass(string passName)` | 90 | summary>添加 RenderPass 开始命令</summary> |
| `void EndRenderPass()` | 97 | summary>添加 RenderPass 结束命令</summary> |
| `void ExecuteBundle(CommandBuffer bundle)` | 104 | summary>追加另一个命令缓冲的所有命令（Secondary Command Buffer / Bundle 概念）</summary> |
| `ReadOnlySpan<CommandEntry> GetEntries()` | 112 | summary>获取所有命令条目（只读）</summary> |
| `ReadOnlySpan<CommandEntry> GetRange(int start, int count)` | 118 | summary>获取指定范围的命令</summary> |
| `void Clear()` | 128 | summary>清空所有命令</summary> |
| `void Dispose()` | 139 |  |

#### `YamaEngine.Runtime.CommandType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Runtime/GpuCommandRecorder.cs:157`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 命令条目类型 / /summary>

#### `YamaEngine.Runtime.CommandEntry`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Runtime/GpuCommandRecorder.cs:172`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 命令条目（轻量值类型） / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly CommandType Type` | 174 |  |
| `readonly int Param0, Param1, Param2, Param3` | 175 |  |
| `readonly Guid ResourceGuid` | 176 |  |
| `readonly string? StringParam` | 177 |  |
| `CommandEntry(CommandType type, int p0, int p1, int p2, int p3)` | 179 |  |
| `CommandEntry(CommandType type, Guid resourceGuid, string? stringParam = null)` | 185 |  |
| `static CommandEntry CreateBindPipeline(Guid pipelineId)` | 191 |  |
| `static CommandEntry CreateBarrier(Guid resource, string barrierType)` | 194 |  |
| `static CommandEntry CreateBeginPass(string passName)` | 197 |  |
| `static CommandEntry CreateEndPass()` | 200 |  |

#### `YamaEngine.Runtime.CommandBufferPool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/GpuCommandRecorder.cs:211`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 命令缓冲池，确保每个线程拥有独立的 CommandBuffer（避免锁竞争）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 218 | summary>池中缓冲数</summary> |
| `CommandBufferPool(int preallocatedSize = 4096)` | 220 |  |
| `CommandBuffer GetThreadCommandBuffer()` | 229 | summary> |
| `void ResetAll()` | 243 | summary> |
| `CommandBuffer[] CollectAll()` | 256 | summary> |
| `void Dispose()` | 268 |  |

#### `YamaEngine.Runtime.PassRange`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Runtime/GpuCommandRecorder.cs:288`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / RenderPass 中 DrawCall 的子范围，分配给单个 Worker 线程录制。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int StartIndex` | 291 | summary>起始命令索引</summary> |
| `readonly int Count` | 294 | summary>命令数量</summary> |
| `readonly int WorkerThreadId` | 297 | summary>分配的 Worker 线程 ID</summary> |
| `readonly string PassName` | 300 | summary>所属 RenderPass 名称</summary> |
| `PassRange(int startIndex, int count, int workerThreadId, string passName)` | 302 |  |
| `int EndIndex` | 311 | summary>结束索引（不含）</summary> |
| `bool IsValid` | 314 | summary>是否有效</summary> |

#### `YamaEngine.Runtime.RenderPassDescriptor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/GpuCommandRecorder.cs:324`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / RenderPass 描述，包含所有要在该 Pass 中执行的命令 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 327 | summary>Pass 名称</summary> |
| `CommandBuffer SourceBuffer` | 330 | summary>所属 CommandBuffer</summary> |
| `int StartIndex` | 333 | summary>命令在 SourceBuffer 中的起始索引</summary> |
| `int CommandCount` | 336 | summary>命令数量</summary> |
| `bool AllowParallel` | 339 | summary>是否允许并行录制</summary> |
| `int ChunkSize` | 342 | summary>期望的分块大小（每 Worker 分配多少命令）</summary> |
| `RenderPassDescriptor(string name, CommandBuffer source, int startIndex, int commandCount)` | 344 |  |

#### `YamaEngine.Runtime.MultiThreadedCommandRecord`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/GpuCommandRecorder.cs:362`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 多线程命令录制器。 / 主线程生成 RenderPass 列表 -> Worker 线程并行录制 CommandList -> 主线程 Submit 所有 CommandList。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int WorkerCount` | 376 | summary>Worker 线程数</summary> |
| `CommandBufferPool BufferPool` | 379 | summary>命令缓冲池</summary> |
| `ReadOnlySpan<CommandBuffer> CompletedBuffers` | 382 | summary>已完成的命令缓冲列表</summary> |
| `long TotalCommandsSubmitted` | 385 | summary>总提交命令数</summary> |
| `double TotalRecordTimeMs` | 388 | summary>总录制时间（毫秒）</summary> |
| `CommandBuffer SourceBuffer` | 392 |  |
| `int SourceStartIndex` | 393 |  |
| `int SourceCount` | 394 |  |
| `int WorkerThreadId` | 395 |  |
| `string PassName` | 396 |  |
| `CommandBuffer OutputBuffer` | 397 |  |
| `MultiThreadedCommandRecord(int? workerCount = null)` | 404 | summary> |
| `void Start()` | 429 | summary> |
| `void Stop()` | 440 | summary> |
| `void RecordFrame(IReadOnlyList<RenderPassDescriptor> passes, CommandBuffer sourceBuffer)` | 453 | summary> |
| `ReadOnlySpan<CommandBuffer> Submit()` | 648 | summary> |
| `string GetStats()` | 659 | summary> |
| `void Dispose()` | 666 |  |

### 源文件 `YamaEngine/Runtime/JobScheduler.cs`

该文件 670 行；下列 7 个类型声明。
文件级 using（7）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Runtime.IJob`

- 类别：`public interface`
- 声明位置：`YamaEngine/Runtime/JobScheduler.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 作业接口，所有可调度的任务必须实现此接口 / /summary>

#### `YamaEngine.Runtime.IJob`

- 类别：`public interface`
- 声明位置：`YamaEngine/Runtime/JobScheduler.cs:29`
- 继承/泛型尾缀：`<TResult>`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 带返回值的作业接口 / /summary>

#### `YamaEngine.Runtime.JobHandle`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Runtime/JobScheduler.cs:41`
- 继承/泛型尾缀：`: IEquatable<JobHandle>`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 作业依赖句柄，用于构建作业间的依赖关系和等待完成。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsValid` | 55 | summary>是否有效</summary> |
| `bool IsCompleted` | 58 | summary>是否已完成</summary> |
| `void Complete()` | 63 | summary> |
| `Task WaitAsync()` | 71 | summary> |
| `static JobHandle Combine(params JobHandle[] handles)` | 79 | summary> |
| `static readonly JobHandle Invalid = new JobHandle(-1, null, null)` | 111 |  |
| `bool Equals(JobHandle other)` | 113 |  |
| `override bool Equals(object? obj)` | 114 |  |
| `override int GetHashCode()` | 115 |  |
| `static bool operator ==(JobHandle a, JobHandle b)` | 116 |  |
| `static bool operator !=(JobHandle a, JobHandle b)` | 117 |  |

#### `YamaEngine.Runtime.ParallelForJob`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/JobScheduler.cs:128`
- 继承/泛型尾缀：`: IJob`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 并行 For 循环作业。将迭代范围分块后自动分配到工作线程。 / 典型用例：ECS System 并行处理、物理 Broadphase、LOD 计算。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ParallelForJob(` | 147 | summary> |
| `JobHandle Schedule(JobHandle? dependsOn = null)` | 167 | summary> |
| `void Execute()` | 174 |  |

#### `YamaEngine.Runtime.WorkStealingDeque`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Runtime/JobScheduler.cs:189`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / Chase-Lev 工作窃取双端队列。 / 所有者线程从尾部 Push/Pop（无竞争），窃取线程从头部 Steal（CAS）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 196 |  |
| `WorkStealingDeque(int capacity = 256)` | 198 |  |
| `void Push(IJob job)` | 210 |  |
| `IJob? Pop()` | 225 | summary> |
| `IJob? Steal()` | 260 | summary> |

#### `YamaEngine.Runtime.JobFence`

- 类别：`public class`
- 声明位置：`YamaEngine/Runtime/JobScheduler.cs:297`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 轻量级 Fence 同步原语（非 OS 事件，基于自旋 + 退让） / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Current` | 302 | summary>当前值</summary> |
| `void Signal()` | 305 | summary>Signal：递增计数器</summary> |
| `void Signal(int count)` | 311 | summary>Signal 多次</summary> |
| `void Wait(int target)` | 319 | summary> |
| `void Reset()` | 332 | summary>重置</summary> |

#### `YamaEngine.Runtime.JobScheduler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/JobScheduler.cs:349`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 作业系统调度器。 / - 线程池：环境线程数-1 个 Worker

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IJob Job` | 353 |  |
| `JobHandle Handle` | 354 |  |
| `JobHandle[] Dependencies` | 355 |  |
| `int RemainingDeps` | 356 |  |
| `int WorkerCount` | 370 | summary>Worker 线程数</summary> |
| `JobFence Fence` | 373 | summary>Fence 同步</summary> |
| `bool IsRunning` | 376 | summary>是否运行中</summary> |
| `JobScheduler(int? workerCount = null)` | 381 | summary> |
| `void Start()` | 401 | summary> |
| `void Stop()` | 422 | summary> |
| `JobHandle Schedule(IJob job, JobHandle? dependsOn = null)` | 436 | summary> |
| `JobHandle Schedule<T>(IJob<T> job, out Task<T> resultTask, JobHandle? dependsOn = null)` | 484 | summary> |
| `JobHandle ScheduleParallelFor(` | 499 | summary> |
| `void Flush()` | 527 | summary> |
| `int[] GetWorkerLoads()` | 542 | summary> |
| `LambdaJob(Action action)` | 642 |  |
| `void Execute()` | 643 |  |
| `IJob Inner` | 651 |  |
| `JobHandle Handle` | 652 |  |
| `ExecuteJobWrapper(IJob inner, JobHandle handle)` | 653 |  |
| `void Execute()` | 658 |  |
| `void Dispose()` | 661 |  |

### 源文件 `YamaEngine/Runtime/Physics/PhysicsBridge.cs`

该文件 635 行；下列 4 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.Physics`

#### `YamaEngine.Runtime.Physics.PhysicsBridgeConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/Physics/PhysicsBridge.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Runtime.Physics`
- 源码注释摘要：summary> / 物理桥接配置参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Gravity` | 37 | summary>重力向量（默认 (0, -9.81, 0)）。</summary> |
| `float FixedTimestep` | 40 | summary>固定步长（默认 1/60 秒）。</summary> |
| `int MaxSubSteps` | 43 | summary>每帧最大子步数。</summary> |
| `int VelocityIterations` | 46 | summary>速度迭代次数。</summary> |
| `int PositionIterations` | 49 | summary>位置迭代次数。</summary> |
| `bool EnableCCD` | 52 | summary>是否启用连续碰撞检测 (CCD)。</summary> |
| `bool AutoSyncToPhysics` | 55 | summary>是否自动同步 ECS → Physics（运动学和静态体）。</summary> |
| `bool AutoSyncFromPhysics` | 58 | summary>是否自动同步 Physics → ECS（动态体）。</summary> |
| `bool SyncStaticBodies` | 61 | summary>静态体是否参与同步（通常不需要）。</summary> |
| `static PhysicsBridgeConfig Default` | 63 |  |

#### `YamaEngine.Runtime.Physics.RaycastHit`

- 类别：`public struct`
- 声明位置：`YamaEngine/Runtime/Physics/PhysicsBridge.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Runtime.Physics`
- 源码注释摘要：summary>射线检测结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool HasHit` | 74 | summary>是否命中。</summary> |
| `Vector3 Point` | 77 | summary>命中点。</summary> |
| `Vector3 Normal` | 80 | summary>命中法线。</summary> |
| `float Distance` | 83 | summary>命中距离。</summary> |
| `int BodyIndex` | 86 | summary>命中的刚体索引。</summary> |
| `int EntityId` | 89 | summary>命中的 ECS 实体 ID（如果已注册映射）。</summary> |
| `static RaycastHit Miss` | 91 |  |

#### `YamaEngine.Runtime.Physics.PhysicsBodyMapping`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/Physics/PhysicsBridge.cs:103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Runtime.Physics`
- 源码注释摘要：summary> / ECS Entity 与 PhysicsWorld RigidBody 之间的映射记录。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 106 | summary>ECS 实体 ID。</summary> |
| `int BodyIndex` | 109 | summary>PhysicsWorld 中的刚体索引。</summary> |
| `RigidBody? Body` | 112 | summary>刚体引用（缓存，避免每次查询）。</summary> |
| `bool IsKinematicDriven` | 115 | summary>是否在运动学模式下由 ECS 驱动位置。</summary> |
| `bool WasSleeping` | 118 | summary>是否在上次同步时处于休眠状态。</summary> |

#### `YamaEngine.Runtime.Physics.PhysicsBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/Physics/PhysicsBridge.cs:129`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：29
- 命名空间：`YamaEngine.Runtime.Physics`
- 源码注释摘要：summary> / 物理引擎桥接器。管理 ECS Entity 与 PhysicsWorld RigidBody 之间的双向同步， / 并提供射线检测、碰撞事件转发等高级功能。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<int, int, ContactPoint>? OnCollisionEnter` | 149 | summary>碰撞进入事件。参数为 (EntityA, EntityB, ContactPoint)。</summary> |
| `event Action<int, int, ContactPoint>? OnCollisionStay` | 152 | summary>碰撞持续事件。</summary> |
| `event Action<int, int>? OnCollisionExit` | 155 | summary>碰撞退出事件。</summary> |
| `event Action<int, int, Vector3>? OnTriggerEnter` | 158 | summary>触发器进入事件。</summary> |
| `event Action<int, int>? OnTriggerExit` | 161 | summary>触发器退出事件。</summary> |
| `PhysicsWorldReal PhysicsWorld` | 166 | summary>物理世界实例。</summary> |
| `int MappingCount` | 169 | summary>已注册的映射数量。</summary> |
| `PhysicsBridgeConfig Config` | 172 | summary>当前配置。</summary> |
| `PhysicsBridge(EntityComponentSystem ecs, PhysicsWorldReal? physicsWorld = null, PhysicsBridgeConfig? config = null)` | 178 |  |
| `void Dispose()` | 196 |  |
| `int CreateBody(int entityId, Shape shape, BodyType bodyType = BodyType.Dynamic, float mass = 1f)` | 222 | summary> |
| `bool RegisterExistingBody(int entityId, int bodyIndex)` | 266 | summary> |
| `bool DestroyBody(int entityId)` | 294 | summary>注销并销毁指定实体的刚体映射。</summary> |
| `void ClearMappings()` | 310 | summary>清除所有映射。</summary> |
| `PhysicsBodyMapping? GetMapping(int entityId)` | 321 | summary>获取实体的刚体映射。</summary> |
| `int GetEntityIdForBody(int bodyIndex)` | 328 | summary>获取刚体索引对应的实体 ID。</summary> |
| `void SyncToPhysics()` | 343 | summary> |
| `void SyncFromPhysics()` | 370 | summary> |
| `void Step(float deltaTime)` | 402 | summary> |
| `void StepImmediate(float dt)` | 426 | summary>强制执行一次物理步进（不检查累积器）。用于编辑器单步调试。</summary> |
| `RaycastHit Raycast(Vector3 origin, Vector3 direction, float maxDistance = 1000f)` | 440 | summary> |
| `List<RaycastHit> RaycastAll(Vector3 origin, Vector3 direction, float maxDistance = 1000f)` | 466 | summary> |
| `List<int> OverlapTest(Vector3 center, Vector3 halfExtents)` | 479 | summary> |
| `void ApplyForce(int entityId, Vector3 force)` | 500 | summary>对指定实体施加中心力。</summary> |
| `void ApplyImpulse(int entityId, Vector3 impulse)` | 507 | summary>对指定实体施加中心冲量。</summary> |
| `void ApplyForceAtPoint(int entityId, Vector3 force, Vector3 worldPoint)` | 514 | summary>对指定实体在世界点施加力。</summary> |
| `void SetLinearVelocity(int entityId, Vector3 velocity)` | 521 | summary>设置实体线速度。</summary> |
| `Vector3 GetLinearVelocity(int entityId)` | 529 | summary>获取实体线速度。</summary> |
| `void WakeUp(int entityId)` | 536 | summary>唤醒实体。</summary> |

### 源文件 `YamaEngine/Runtime/RuntimeFeatureSuite.cs`

该文件 963 行；下列 37 个类型声明。
文件级 using（7）：`System.IO.Compression`, `System.Numerics`, `System.Text`, `System.Text.Json`, `YamaEngine.Assets`, `YamaEngine.ECS`, `YamaEngine.Rendering`

#### `YamaEngine.Runtime.IComponent`

- 类别：`public interface`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:14`
- 继承/泛型尾缀：`: IAssetComponent`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 运行时组件兼容层。它继承资产组件接口，因此现有 SceneObject.Components 可以直接承载运行时脚本组件。 / /summary>

#### `YamaEngine.Runtime.RuntimePhase`

- 类别：`public enum`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`

#### `YamaEngine.Runtime.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:30`
- 继承/泛型尾缀：`RuntimeFrameContext(`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`

#### `YamaEngine.Runtime.RuntimeClockOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TimeScale` | 41 |  |
| `float FixedDeltaTime` | 42 |  |
| `float MaxDeltaTime` | 43 |  |
| `int MaxFixedStepsPerFrame` | 44 |  |

#### `YamaEngine.Runtime.RuntimeClock`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RuntimeClock(RuntimeClockOptions? options = null)` | 52 |  |
| `int FrameIndex` | 57 |  |
| `float TotalTime` | 58 |  |
| `float UnscaledTotalTime` | 59 |  |
| `float FixedAccumulator` | 60 |  |
| `RuntimeClockOptions Options` | 61 |  |
| `RuntimeFrameContext Step(float realDeltaTime)` | 63 |  |

#### `YamaEngine.Runtime.IRuntimeLifecycleSystem`

- 类别：`public interface`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:91`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`

#### `YamaEngine.Runtime.RuntimeLifecycleSystemBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:102`
- 继承/泛型尾缀：`: IRuntimeLifecycleSystem`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RuntimeLifecycleSystemBase(string name, int order = 0)` | 104 |  |
| `string Name` | 110 |  |
| `int Order` | 111 |  |
| `bool IsInitialized` | 112 |  |
| `bool IsStarted` | 113 |  |
| `virtual void Initialize(RuntimeLifecycleHost host)` | 115 |  |
| `virtual void Start(RuntimeLifecycleHost host)` | 116 |  |
| `virtual void Tick(RuntimeFrameContext frame, RuntimeLifecycleHost host)` | 117 |  |
| `virtual void LateTick(RuntimeFrameContext frame, RuntimeLifecycleHost host)` | 118 |  |
| `virtual void Stop(RuntimeLifecycleHost host)` | 119 |  |
| `virtual void Dispose()` | 120 |  |

#### `YamaEngine.Runtime.RuntimeLifecycleHost`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:123`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RuntimeLifecycleHost(RuntimeWorld world, RuntimeClock? clock = null)` | 130 |  |
| `RuntimeWorld World` | 138 |  |
| `RuntimeClock Clock` | 139 |  |
| `IReadOnlyList<IRuntimeLifecycleSystem> Systems` | 140 |  |
| `event Action<RuntimePhase, string>? PhaseCompleted` | 141 |  |
| `RuntimeLifecycleHost AddService<T>(T service) where T : class` | 143 |  |
| `T GetService<T>() where T : class` | 149 |  |
| `RuntimeLifecycleHost AddSystem(IRuntimeLifecycleSystem system)` | 155 |  |
| `void Initialize()` | 165 |  |
| `void Start()` | 176 |  |
| `RuntimeFrameContext Tick(float realDeltaTime)` | 188 |  |
| `void Stop()` | 205 |  |
| `void Dispose()` | 216 |  |

#### `YamaEngine.Runtime.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:225`
- 继承/泛型尾缀：`RuntimeEntityBinding(Guid ObjectId, int EntityId, string Name)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`

#### `YamaEngine.Runtime.RuntimeGameObjectEntityBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:227`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RuntimeGameObjectEntityBridge(EntityComponentSystem ecs)` | 233 |  |
| `IReadOnlyDictionary<Guid, RuntimeEntityBinding> Bindings` | 238 |  |
| `RuntimeEntityBinding BindObject(SceneObject obj)` | 240 |  |
| `void BindWorld(RuntimeWorld world)` | 273 |  |
| `bool TryGetEntity(Guid objectId, out int entityId)` | 281 |  |
| `bool TryGetObject(int entityId, out SceneObject? obj)` | 292 |  |
| `void SyncObjectsToEntities()` | 294 |  |
| `void SyncEntitiesToObjects()` | 311 |  |
| `bool Unbind(Guid objectId, bool destroyEntity = false)` | 324 |  |

#### `YamaEngine.Runtime.RuntimeBridgeSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:344`
- 继承/泛型尾缀：`: RuntimeLifecycleSystemBase`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RuntimeBridgeSystem(RuntimeGameObjectEntityBridge bridge, int order = -100) : base("GameObject/Entity Bridge", order)` | 348 |  |
| `override void Initialize(RuntimeLifecycleHost host)` | 353 |  |
| `override void Tick(RuntimeFrameContext frame, RuntimeLifecycleHost host)` | 359 |  |
| `override void LateTick(RuntimeFrameContext frame, RuntimeLifecycleHost host)` | 360 |  |

#### `YamaEngine.Runtime.RuntimeComponentDescriptor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:363`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TypeName` | 365 |  |
| `string DisplayName` | 366 |  |
| `string Category` | 367 |  |
| `Func<IComponent> Factory` | 368 |  |
| `Dictionary<string, object> Defaults` | 369 |  |
| `IComponent Create()` | 371 |  |

#### `YamaEngine.Runtime.IRuntimeConfigurableComponent`

- 类别：`public interface`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:382`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`

#### `YamaEngine.Runtime.RuntimeComponentRegistry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:387`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IEnumerable<RuntimeComponentDescriptor> Descriptors` | 391 |  |
| `RuntimeComponentRegistry Register(RuntimeComponentDescriptor descriptor)` | 393 |  |
| `bool TryCreate(string typeName, out IComponent? component)` | 401 |  |
| `static RuntimeComponentRegistry CreateDefault()` | 412 |  |

#### `YamaEngine.Runtime.RuntimeTagComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:449`
- 继承/泛型尾缀：`: IComponent, IRuntimeConfigurableComponent`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 451 |  |
| `string Tag` | 452 |  |
| `void Update(float deltaTime, SceneObject owner)` | 453 |  |
| `void Configure(IReadOnlyDictionary<string, object> values)` | 454 |  |

#### `YamaEngine.Runtime.RuntimeRotatorComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:460`
- 继承/泛型尾缀：`: IComponent, IRuntimeConfigurableComponent`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 462 |  |
| `Vector3 Axis` | 463 |  |
| `float DegreesPerSecond` | 464 |  |
| `void Update(float deltaTime, SceneObject owner)` | 466 |  |
| `void Configure(IReadOnlyDictionary<string, object> values)` | 473 |  |

#### `YamaEngine.Runtime.RuntimeBobbingComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:479`
- 继承/泛型尾缀：`: IComponent, IRuntimeConfigurableComponent`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 484 |  |
| `float Amplitude` | 485 |  |
| `float Frequency` | 486 |  |
| `void Update(float deltaTime, SceneObject owner)` | 488 |  |
| `void Configure(IReadOnlyDictionary<string, object> values)` | 495 |  |

#### `YamaEngine.Runtime.RuntimeLifetimeComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:502`
- 继承/泛型尾缀：`: IComponent, IRuntimeConfigurableComponent`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 504 |  |
| `float Seconds` | 505 |  |
| `float Age` | 506 |  |
| `bool Expired` | 507 |  |
| `void Update(float deltaTime, SceneObject owner)` | 509 |  |
| `void Configure(IReadOnlyDictionary<string, object> values)` | 515 |  |

#### `YamaEngine.Runtime.RuntimeWaitInstruction`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:521`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract bool Tick(RuntimeFrameContext frame)` | 523 |  |

#### `YamaEngine.Runtime.RuntimeWait`

- 类别：`public static class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:526`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RuntimeWaitInstruction ForSeconds(float seconds)` | 528 |  |
| `static RuntimeWaitInstruction ForFrames(int frames)` | 529 |  |
| `static RuntimeWaitInstruction Until(Func<bool> predicate)` | 530 |  |
| `SecondsWait(float seconds)` | 536 |  |
| `override bool Tick(RuntimeFrameContext frame)` | 537 |  |
| `FramesWait(int frames)` | 548 |  |
| `override bool Tick(RuntimeFrameContext frame)` | 549 |  |
| `PredicateWait(Func<bool> predicate)` | 559 |  |
| `override bool Tick(RuntimeFrameContext frame)` | 560 |  |

#### `YamaEngine.Runtime.RuntimeCoroutine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:564`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 574 |  |
| `bool IsRunning` | 575 |  |
| `bool IsCompleted` | 576 |  |
| `Exception? Error` | 577 |  |

#### `YamaEngine.Runtime.RuntimeCoroutineScheduler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:580`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RuntimeCoroutineScheduler(RuntimeClock clock)` | 585 |  |
| `IReadOnlyList<RuntimeCoroutine> Coroutines` | 590 |  |
| `RuntimeCoroutine Start(IEnumerable<object?> routine, string name = "Coroutine")` | 592 |  |
| `void Tick(RuntimeFrameContext? frame = null)` | 599 |  |

#### `YamaEngine.Runtime.RuntimeStateContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:648`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RuntimeStateContext(float deltaTime, Dictionary<string, object> blackboard)` | 650 |  |
| `float DeltaTime` | 656 |  |
| `Dictionary<string, object> Blackboard` | 657 |  |

#### `YamaEngine.Runtime.RuntimeStateDefinition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:660`
- 继承/泛型尾缀：`<TState> where TState : notnull`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RuntimeStateDefinition(TState state)` | 667 |  |
| `TState State` | 672 |  |
| `IReadOnlyList<RuntimeTransition<TState>> Transitions` | 673 |  |
| `RuntimeStateDefinition<TState> OnEnter(Action<RuntimeStateContext> action)` | 674 |  |
| `RuntimeStateDefinition<TState> OnExit(Action<RuntimeStateContext> action)` | 675 |  |
| `RuntimeStateDefinition<TState> OnTick(Action<RuntimeStateContext> action)` | 676 |  |
| `RuntimeStateDefinition<TState> Permit(string trigger, TState target)` | 677 |  |
| `RuntimeStateDefinition<TState> PermitIf(string trigger, TState target, Func<RuntimeStateContext, bool> guard)` | 678 |  |

#### `YamaEngine.Runtime.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:689`
- 继承/泛型尾缀：`RuntimeTransition<TState>(string Trigger, TState Target, Func<RuntimeStateContext, bool> Guard)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`

#### `YamaEngine.Runtime.RuntimeStateMachine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:692`
- 继承/泛型尾缀：`<TState> where TState : notnull`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RuntimeStateMachine(TState initialState)` | 696 |  |
| `TState CurrentState` | 701 |  |
| `Dictionary<string, object> Blackboard` | 702 |  |
| `bool IsStarted` | 703 |  |
| `event Action<TState, TState, string>? Transitioned` | 704 |  |
| `RuntimeStateDefinition<TState> Configure(TState state)` | 706 |  |
| `void Start()` | 716 |  |
| `void Tick(float deltaTime)` | 723 |  |
| `bool Fire(string trigger)` | 729 |  |

#### `YamaEngine.Runtime.RuntimeBehaviorGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:754`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RuntimeBehaviorGraph AddNode(RuntimeBehaviorNode node)` | 759 |  |
| `RuntimeBehaviorGraph Connect(string from, string to, Func<RuntimeBehaviorContext, bool>? condition = null)` | 765 |  |
| `RuntimeBehaviorResult Tick(string startNode, RuntimeBehaviorContext context)` | 771 |  |

#### `YamaEngine.Runtime.RuntimeBehaviorContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:792`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RuntimeBehaviorContext(SceneObject owner, float deltaTime)` | 794 |  |
| `SceneObject Owner` | 800 |  |
| `float DeltaTime` | 801 |  |
| `Dictionary<string, object> Blackboard` | 802 |  |

#### `YamaEngine.Runtime.RuntimeBehaviorStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:805`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`

#### `YamaEngine.Runtime.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:806`
- 继承/泛型尾缀：`RuntimeBehaviorNode(string Id, Func<RuntimeBehaviorContext, RuntimeBehaviorStatus> Execute)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`

#### `YamaEngine.Runtime.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:807`
- 继承/泛型尾缀：`RuntimeBehaviorEdge(string From, string To, Func<RuntimeBehaviorContext, bool> Condition)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`

#### `YamaEngine.Runtime.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:808`
- 继承/泛型尾缀：`RuntimeBehaviorResult(bool Success, string LastNode, IReadOnlyList<string> VisitedNodes, string Message)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`

#### `YamaEngine.Runtime.RuntimeSaveSlot`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:810`
- 继承/泛型尾缀：`(string Id, string DisplayName)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`

#### `YamaEngine.Runtime.RuntimeSaveObject`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:812`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 814 |  |
| `string Name` | 815 |  |
| `Vector3 Position` | 816 |  |
| `Quaternion Rotation` | 817 |  |
| `Vector3 Scale` | 818 |  |
| `string MeshAssetPath` | 819 |  |
| `string MaterialAssetPath` | 820 |  |
| `bool IsVisible` | 821 |  |
| `List<string> ComponentNames` | 822 |  |

#### `YamaEngine.Runtime.RuntimeSaveSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:825`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 827 |  |
| `RuntimeSaveSlot Slot` | 828 |  |
| `string SceneName` | 829 |  |
| `DateTime SavedAtUtc` | 830 |  |
| `Dictionary<string, string> GameVariables` | 831 |  |
| `List<RuntimeSaveObject> Objects` | 832 |  |
| `static RuntimeSaveSnapshot FromWorld(RuntimeWorld world, RuntimeSaveSlot slot)` | 834 |  |
| `RuntimeWorld RestoreWorld()` | 856 |  |

#### `YamaEngine.Runtime.RuntimeSaveGameStore`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:879`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `byte[] Write(RuntimeSaveSnapshot snapshot)` | 887 |  |
| `RuntimeSaveSnapshot Read(byte[] bytes)` | 906 |  |

#### `YamaEngine.Runtime.RuntimeCapabilityAudit`

- 类别：`public static class`
- 声明位置：`YamaEngine/Runtime/RuntimeFeatureSuite.cs:930`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 运行时能力自检：一次性执行子系统执行计划的全部条目，返回可核对的诊断。 / 由 YamaCLI 的 headless smoke 调用，使能力入口进入真实的无头引导链而非仅测试链。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string RunOnce()` | 932 |  |

### 源文件 `YamaEngine/Runtime/RuntimeGameLoop.cs`

该文件 182 行；下列 5 个类型声明。
文件级 using（3）：`YamaEngine.Assets`, `YamaEngine.Input`, `YamaEngine.Rendering`

#### `YamaEngine.Runtime.RuntimeGameLoop`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeGameLoop.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FrameIndex` | 15 |  |
| `float TotalTimeSeconds` | 16 |  |
| `float AccumulatorSeconds` | 17 |  |
| `IRenderDevice RenderDevice` | 20 | summary>获取当前绑定的渲染设备。</summary> |
| `bool SupportsResize` | 23 | summary>获取渲染设备是否支持窗口尺寸调整。</summary> |
| `RuntimeGameLoop(` | 25 |  |
| `RuntimeTickResult Tick(float deltaTime)` | 39 |  |

#### `YamaEngine.Runtime.RuntimeLoopOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeGameLoop.cs:121`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool UseFixedStep` | 123 |  |
| `float FixedDeltaTime` | 124 |  |
| `int MaxFixedStepsPerTick` | 125 |  |
| `bool DropExcessAccumulatedTime` | 126 |  |
| `InputSystem? Input` | 127 |  |

#### `YamaEngine.Runtime.RuntimeTickResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeGameLoop.cs:130`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FrameIndex` | 132 |  |
| `float DeltaTimeSeconds` | 133 |  |
| `int FixedStepCount` | 134 |  |
| `float TotalTimeSeconds` | 135 |  |
| `float AccumulatorSeconds` | 136 |  |
| `FrameStats FrameStats` | 137 |  |
| `RuntimeInputSnapshot Input` | 138 |  |

#### `YamaEngine.Runtime.IRuntimeInputComponent`

- 类别：`public interface`
- 声明位置：`YamaEngine/Runtime/RuntimeGameLoop.cs:141`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`

#### `YamaEngine.Runtime.RuntimeInputSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeGameLoop.cs:146`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PressedKeyCount` | 148 |  |
| `int ActiveActionCount` | 149 |  |
| `IReadOnlyList<string> ActiveActions` | 150 |  |
| `static RuntimeInputSnapshot FromInputSystem(InputSystem? input)` | 152 |  |

### 源文件 `YamaEngine/Runtime/RuntimeSceneLoader.cs`

该文件 112 行；下列 4 个类型声明。
文件级 using（5）：`System.Text.Json`, `YamaEngine.Assets`, `YamaEngine.Build`, `YamaEngine.Rendering`, `YamaEngine.Scenes`

#### `YamaEngine.Runtime.RuntimeSceneLoader`

- 类别：`public static class`
- 声明位置：`YamaEngine/Runtime/RuntimeSceneLoader.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RuntimeLoadResult LoadPackage(string packageRoot)` | 16 |  |

#### `YamaEngine.Runtime.RuntimeLoadResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeSceneLoader.cs:84`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PackageRoot` | 86 |  |
| `RuntimeDemoManifest Manifest` | 87 |  |
| `RuntimeWorld? World` | 88 |  |
| `List<string> Errors` | 89 |  |
| `bool Success` | 90 |  |

#### `YamaEngine.Runtime.RuntimeWorld`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeSceneLoader.cs:93`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PackageRoot` | 95 |  |
| `string ScenePath` | 96 |  |
| `string SceneName` | 97 |  |
| `IReadOnlyList<SceneObject> Objects` | 98 |  |
| `RenderSceneSnapshot RenderScene` | 99 |  |

#### `YamaEngine.Runtime.RuntimeDemoManifest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/RuntimeSceneLoader.cs:102`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Runtime`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 104 |  |
| `string Engine` | 105 |  |
| `int FormatVersion` | 106 |  |
| `string Scene` | 107 |  |
| `int ObjectCount` | 108 |  |
| `int AssetCount` | 109 |  |
| `DateTime ExportedAtUtc` | 110 |  |

### 源文件 `YamaEngine/Runtime/Scripting/ScriptEngine.cs`

该文件 980 行；下列 8 个类型声明。
文件级 using（10）：`Microsoft.CodeAnalysis`, `Microsoft.CodeAnalysis.CSharp`, `Microsoft.CodeAnalysis.Emit`, `System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Reflection`, `System.Runtime.Loader`, `YamaEngine.ECS`

#### `YamaEngine.Runtime.Scripting.ScriptType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Runtime/Scripting/ScriptEngine.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime.Scripting`
- 源码注释摘要：summary> / 脚本类型。当前运行时脚本引擎完整支持 CSharp (Roslyn 即时编译)， / Lua 与 VisualScript 为预留类型，便于上层统一调度。

#### `YamaEngine.Runtime.Scripting.ScriptDiagnosticSeverity`

- 类别：`public enum`
- 声明位置：`YamaEngine/Runtime/Scripting/ScriptEngine.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime.Scripting`
- 源码注释摘要：summary>编译诊断严重级别，与 Roslyn DiagnosticSeverity 对齐。</summary>

#### `YamaEngine.Runtime.Scripting.ScriptDiagnostic`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/Scripting/ScriptEngine.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Runtime.Scripting`
- 源码注释摘要：summary> / 编译诊断信息。将 Roslyn 的 Diagnostic 转换为引擎自有的、可序列化的轻量结构， / 避免在引擎 API 表面直接暴露 Roslyn 内部类型。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 80 | summary>诊断标识符，例如 "CS0103"。</summary> |
| `ScriptDiagnosticSeverity Severity` | 83 | summary>严重级别。</summary> |
| `string Message` | 86 | summary>诊断消息文本。</summary> |
| `string FilePath` | 89 | summary>来源文件路径 (可能为空)。</summary> |
| `int Line` | 92 | summary>行号 (从 1 开始，0 表示未知)。</summary> |
| `int Column` | 95 | summary>列号 (从 1 开始，0 表示未知)。</summary> |
| `ScriptDiagnostic(string id, ScriptDiagnosticSeverity severity, string message,` | 98 | summary>构造诊断信息。</summary> |
| `bool IsError` | 110 | summary>是否为错误级别。</summary> |
| `override string ToString()` | 113 | inheritdoc/> |

#### `YamaEngine.Runtime.Scripting.ScriptCompilationResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/Scripting/ScriptEngine.cs:150`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Runtime.Scripting`
- 源码注释摘要：summary> / 脚本编译结果。无论成功与否，都会返回诊断信息；成功时还会附带 / 加载好的程序集与从中导出的公开类型列表。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 153 | summary>编译是否成功 (无错误且程序集已加载)。</summary> |
| `Assembly? Assembly` | 156 | summary>加载得到的程序集，失败时为 null。</summary> |
| `IReadOnlyList<Type> Types` | 159 | summary>从程序集中导出的公开类型 (成功时填充)。</summary> |
| `IReadOnlyList<ScriptDiagnostic> Diagnostics` | 162 | summary>全部诊断信息 (含警告与错误)。</summary> |
| `string AssemblyName` | 165 | summary>编译所用的程序集名称。</summary> |
| `IEnumerable<ScriptDiagnostic> Errors` | 168 | summary>错误级别诊断。</summary> |
| `IEnumerable<ScriptDiagnostic> Warnings` | 171 | summary>警告级别诊断。</summary> |
| `bool HasErrors` | 174 | summary>是否存在错误。</summary> |
| `override string ToString()` | 201 | inheritdoc/> |

#### `YamaEngine.Runtime.Scripting.IScript`

- 类别：`public interface`
- 声明位置：`YamaEngine/Runtime/Scripting/ScriptEngine.cs:217`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime.Scripting`
- 源码注释摘要：summary> / 脚本可选实现的接口。若编译出的类型实现该接口，<see cref="ScriptEngine.CreateScriptInstance"/> / 会在构造实例后自动调用 <see cref="Initialize"/>，便于脚本执行初始化逻辑。

#### `YamaEngine.Runtime.Scripting.ScriptLoadContext`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Runtime/Scripting/ScriptEngine.cs:231`
- 继承/泛型尾缀：`: AssemblyLoadContext`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Runtime.Scripting`
- 源码注释摘要：summary> / 可回收 (collectible) 的程序集加载上下文。每个编译产物都加载在独立的上下文中， / 通过 <see cref="Unload"/> 即可卸载其全部程序集并回收内存，从而实现热重载与隔离。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScriptLoadContext(string name, AssemblyLoadContext resolver)` | 236 |  |
| `override Assembly? Load(AssemblyName assemblyName)` | 248 | summary> |
| `override IntPtr LoadUnmanagedDll(string unmanagedDllName)` | 264 | summary>解析非托管 (native) 依赖。</summary> |

#### `YamaEngine.Runtime.Scripting.ScriptEngine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/Scripting/ScriptEngine.cs:280`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：29
- 命名空间：`YamaEngine.Runtime.Scripting`
- 源码注释摘要：summary> / yama引擎运行时脚本引擎。基于 Roslyn (Microsoft.CodeAnalysis.CSharp) 即时编译 C# 源码， / 通过可回收的 <see cref="AssemblyLoadContext"/> 实现程序集隔离与卸载，从而支持热重载：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Key` | 289 |  |
| `string AssemblyName` | 290 |  |
| `ScriptLoadContext Context` | 291 |  |
| `Assembly Assembly` | 292 |  |
| `List<Type> Types` | 293 |  |
| `ScriptAssemblyEntry(string key, string assemblyName,` | 295 |  |
| `int CachedAssemblyCount` | 323 | summary>当前缓存的编译条目数量。</summary> |
| `IReadOnlyList<Type> AllCachedTypes` | 332 | summary>缓存中所有已加载程序集导出的公开类型。</summary> |
| `IReadOnlyDictionary<string, string> PreprocessorSymbols` | 347 | summary>引擎使用的预处理器符号 (如 "SHANYU", "TRACE")。</summary> |
| `ScriptEngine(OptimizationLevel? optimizationLevel = null, bool allowUnsafe = true)` | 359 | summary> |
| `void AddReference(string assemblyPath)` | 444 | summary>追加一个额外的元数据引用 (例如插件程序集)。</summary> |
| `void AddReference(Type typeFromAssembly)` | 457 | summary>追加一个由类型所在的程序集推导出的元数据引用。</summary> |
| `void AddPreprocessorSymbol(string symbol, string value = "1")` | 477 | summary>添加预处理器符号。</summary> |
| `ScriptCompilationResult CompileScripts(List<string> filePaths)` | 493 | summary> |
| `ScriptCompilationResult CompileSingleFile(string filePath)` | 526 | summary> |
| `ScriptCompilationResult CompileFromSource(string source, string assemblyName)` | 567 | summary> |
| `object CreateScriptInstance(Type scriptType)` | 744 | summary> |
| `bool TryCreateScriptInstance(string fullTypeName, out object? instance)` | 767 | summary> |
| `T CreateScriptInstance<T>(Type scriptType) where T : class` | 796 | summary>创建泛型实例 (返回指定接口/基类型的实例)。</summary> |
| `Assembly? GetCachedAssembly(string cacheKey)` | 808 | summary>获取指定缓存键对应的程序集。</summary> |
| `IReadOnlyList<Type> GetCachedTypes(string cacheKey)` | 817 | summary>获取指定缓存键对应的导出类型。</summary> |
| `Assembly? GetAssemblyForFile(string filePath)` | 828 | summary>按文件路径获取其单文件编译的程序集 (若存在)。</summary> |
| `Type? FindType(string fullTypeName)` | 839 | summary>在全部缓存类型中按全名查找类型。</summary> |
| `bool Unload(string cacheKey)` | 862 | summary> |
| `bool UnloadFile(string filePath)` | 868 | summary>卸载指定文件路径的单文件编译产物。</summary> |
| `bool UnloadAssembly(Assembly assembly)` | 876 | summary>卸载与指定程序集关联的编译产物。</summary> |
| `void UnloadAll()` | 888 | summary>卸载全部缓存程序集并重置缓存。</summary> |
| `IReadOnlyList<string> GetCacheKeys()` | 936 | summary>获取当前缓存键的快照。</summary> |
| `void Dispose()` | 946 | summary>释放脚本引擎，卸载全部程序集。</summary> |

#### `YamaEngine.Runtime.Scripting.ScriptCompilationException`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/Scripting/ScriptEngine.cs:964`
- 继承/泛型尾缀：`: Exception`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Runtime.Scripting`
- 源码注释摘要：summary>脚本编译过程中发生的异常，附带诊断信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssemblyName` | 967 | summary>相关程序集名称。</summary> |
| `IReadOnlyList<ScriptDiagnostic> Diagnostics` | 970 | summary>编译诊断信息。</summary> |
| `ScriptCompilationException(string message, string assemblyName,` | 972 |  |

### 源文件 `YamaEngine/Runtime/StreamingManager.cs`

该文件 1077 行；下列 13 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Runtime.CompilerServices`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Runtime.StreamRequest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/StreamingManager.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 资源流送请求 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 21 | summary>请求唯一标识</summary> |
| `Guid ResourceId` | 24 | summary>资源标识</summary> |
| `StreamResourceType ResourceType` | 27 | summary>资源类型</summary> |
| `int Priority` | 30 | summary>优先级（数值越大越优先，0=最低）</summary> |
| `long SizeBytes` | 33 | summary>请求大小（字节）</summary> |
| `Action<Guid, object?>? OnLoaded` | 36 | summary>加载完成回调</summary> |
| `StreamRequestState State` | 39 | summary>请求状态</summary> |
| `double LoadTimeMs` | 42 | summary>加载耗时（毫秒）</summary> |
| `object? UserData` | 45 | summary>用户数据</summary> |
| `StreamRequest(Guid resourceId, StreamResourceType type, int priority = 0)` | 47 |  |

#### `YamaEngine.Runtime.StreamResourceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Runtime/StreamingManager.cs:58`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 流送资源类型 / /summary>

#### `YamaEngine.Runtime.StreamRequestState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Runtime/StreamingManager.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 流送请求状态 / /summary>

#### `YamaEngine.Runtime.LruCache`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/StreamingManager.cs:87`
- 继承/泛型尾缀：`<TKey, TValue> where TKey : notnull`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 通用 LRU（最近最少使用）缓存 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 95 | summary>当前缓存数</summary> |
| `int MaxCapacity` | 101 | summary>最大容量</summary> |
| `long HitCount` | 104 | summary>缓存命中数</summary> |
| `long MissCount` | 107 | summary>缓存未命中数</summary> |
| `TKey Key` | 111 |  |
| `TValue Value` | 112 |  |
| `long SizeBytes` | 113 |  |
| `LruCache(int maxCapacity)` | 120 | summary> |
| `bool TryGet(TKey key, out TValue? value)` | 131 | summary> |
| `void AddOrUpdate(TKey key, TValue value, long sizeBytes = 0)` | 152 | summary> |
| `bool Remove(TKey key)` | 187 | summary> |
| `List<(TKey Key, TValue Value)> Evict(int count)` | 204 | summary> |
| `List<(TKey Key, TValue Value, long SizeBytes)> GetAll()` | 223 | summary> |
| `float HitRate` | 237 | summary>命中率</summary> |
| `void Clear()` | 247 | summary>清空缓存</summary> |

#### `YamaEngine.Runtime.VirtualTexturingStreamer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/StreamingManager.cs:265`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 虚拟纹理流送器。 / 基于反馈分析的页面缓存系统，支持 Mip 链加载优先级。

#### `YamaEngine.Runtime.PageKey`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Runtime/StreamingManager.cs:268`
- 继承/泛型尾缀：`: IEquatable<PageKey>`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary>纹理页面的唯一标识</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Guid TextureId` | 270 |  |
| `readonly int MipLevel` | 271 |  |
| `readonly int PageX` | 272 |  |
| `readonly int PageY` | 273 |  |
| `PageKey(Guid textureId, int mipLevel, int pageX, int pageY)` | 275 |  |
| `bool Equals(PageKey other)` | 283 |  |
| `override bool Equals(object? obj)` | 289 |  |
| `override int GetHashCode()` | 290 |  |

#### `YamaEngine.Runtime.PageData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/StreamingManager.cs:294`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary>页面数据</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `byte[]? PixelData` | 296 |  |
| `int Width` | 297 |  |
| `int Height` | 298 |  |
| `bool IsResident` | 299 |  |
| `long LastAccessFrame` | 300 |  |
| `int LoadPriority` | 301 |  |
| `int PageSize` | 313 | summary>页面尺寸（像素）</summary> |
| `int CachedPages` | 316 | summary>缓存页面数</summary> |
| `int PageMissCount` | 319 | summary>当前帧 Page Miss 数</summary> |
| `VirtualTexturingStreamer(int pageSize = 128)` | 324 |  |
| `bool TryReservePage(Guid textureId, int mipLevel, int pageX, int pageY)` | 335 | summary> |
| `List<StreamRequest> AnalyzeFeedbackAndGenerateRequests()` | 359 | summary> |
| `void AdvanceFrame()` | 419 | summary> |
| `string GetStats()` | 427 | summary> |

#### `YamaEngine.Runtime.MeshStreamer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/StreamingManager.cs:442`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 网格 LOD 流送器。基于相机距离的 LOD 切换和异步加载。 / /summary>

#### `YamaEngine.Runtime.LodLevel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/StreamingManager.cs:445`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary>LOD 级别描述</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Level` | 447 |  |
| `float ScreenSize;       // 屏占比阈值` | 448 |  |
| `float SwitchDistance;    // 切换距离` | 449 |  |
| `int VertexCount` | 450 |  |
| `int TriangleCount` | 451 |  |
| `bool IsLoaded` | 452 |  |
| `Guid LodMeshId` | 453 |  |

#### `YamaEngine.Runtime.MeshStreamEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/StreamingManager.cs:457`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary>网格流送条目</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid MeshId` | 459 |  |
| `float LastKnownDistance` | 460 |  |
| `int CurrentLod` | 461 |  |
| `LodLevel[] LodLevels` | 462 |  |
| `int MaxLod` | 463 |  |
| `bool IsStreaming` | 464 |  |
| `float LodBias` | 473 | summary>LOD Bias：>1 推向更低细节，<1 推向更高细节</summary> |
| `int RegisteredMeshCount` | 476 | summary>注册网格数</summary> |
| `int StreamingCount` | 482 | summary>正在流送的网格数</summary> |
| `MeshStreamer()` | 487 |  |
| `void RegisterMesh(Guid meshId, float[] lodSwitchDistances, int[] vertexCounts, int[] triangleCounts)` | 496 | summary> |
| `List<StreamRequest> UpdateDistancesAndGenerateRequests(` | 536 | summary> |
| `List<(Guid MeshId, int CurrentLod, float Distance, bool IsStreaming)> GetLodStatus()` | 623 | summary> |

#### `YamaEngine.Runtime.MemoryBudget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/StreamingManager.cs:649`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 内存预算管理器。 / 按类别分配预算，超预算时自动驱逐低优先级资源。

#### `YamaEngine.Runtime.BudgetEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/StreamingManager.cs:652`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary>内存类别预算条目</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Category` | 654 |  |
| `long BudgetBytes` | 655 |  |
| `long UsedBytes` | 656 |  |
| `float UsageRatio` | 657 |  |
| `long TotalBudget` | 667 | summary>总预算（字节）</summary> |
| `long TotalUsed` | 670 | summary>总已使用（字节）</summary> |
| `float TotalUsageRatio` | 673 | summary>总使用率</summary> |
| `MemoryBudget(long totalBudgetBytes = 512 * 1024 * 1024)` | 675 |  |
| `void SetCategoryBudget(string category, long budgetBytes)` | 685 | summary> |
| `void SetDefaultBudgets(` | 702 | summary> |
| `void RegisterResource(Guid resourceId, string category, long sizeBytes, int priority = 0)` | 717 | summary> |
| `void TouchResource(Guid resourceId, long frame)` | 740 | summary> |
| `void UnregisterResource(Guid resourceId)` | 752 | summary> |
| `List<Guid> EnforceBudget(long currentFrame)` | 770 | summary> |
| `List<(string Category, long Budget, long Used, float Ratio)> GetBudgetStatus()` | 810 | summary> |
| `Guid ResourceId` | 827 |  |
| `string Category = ""` | 828 |  |
| `long SizeBytes` | 829 |  |
| `int Priority` | 830 |  |
| `long LastAccessFrame` | 831 |  |

#### `YamaEngine.Runtime.StreamingManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/StreamingManager.cs:843`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary> / 资源流送统一管理器。 / 协调虚拟纹理流送、网格 LOD 流送和内存预算管理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VirtualTexturingStreamer VtStreamer` | 858 | summary>虚拟纹理流送器</summary> |
| `MeshStreamer MeshStreamer` | 861 | summary>网格 LOD 流送器</summary> |
| `MemoryBudget MemoryBudget` | 864 | summary>内存预算管理器</summary> |
| `bool IsRunning` | 867 | summary>是否运行中</summary> |
| `int PendingRequestCount` | 870 | summary>队列中待处理请求数</summary> |
| `long TotalBytesStreamed` | 876 | summary>已流送总字节</summary> |
| `long TotalRequestsProcessed` | 879 | summary>已处理请求总数</summary> |
| `StreamingManager(long memoryBudget = 512 * 1024 * 1024)` | 881 |  |
| `void Start()` | 901 | summary> |
| `void Stop()` | 911 | summary> |
| `void SubmitRequest(StreamRequest request)` | 921 | summary> |
| `void SubmitRequests(IEnumerable<StreamRequest> requests)` | 934 | summary> |
| `void UpdateFrame(Dictionary<Guid, float>? meshDistances = null)` | 948 | summary> |
| `string GetStats()` | 1053 | summary> |
| `void Dispose()` | 1068 |  |

### 源文件 `YamaEngine/Runtime/SubsystemExecutionDeep.cs`

该文件 1531 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Runtime.SubsystemExecutionDeep`

- 类别：`public static class`
- 声明位置：`YamaEngine/Runtime/SubsystemExecutionDeep.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary>深度执行层：把执行计划 1 未覆盖的登记面文件接入真实方法执行。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int Count = 350` | 13 |  |
| `const int ProbeFrom = 0` | 14 |  |
| `const int ProbeTo = Count` | 15 |  |
| `const string ProbeKind = ""` | 16 |  |
| `static int Executions` | 19 |  |
| `static IReadOnlyList<string> Names()` | 1081 |  |
| `static IReadOnlyList<string> Kinds()` | 1082 |  |
| `static IReadOnlyList<string> Domains()` | 1083 |  |
| `static string? Execute(int index)` | 1093 | summary>按下标真实执行一个条目；越界返回 null，异常转为 ERR: 诊断。</summary> |
| `static string[] ExecuteAll()` | 1466 |  |
| `static string[] ExecuteDomain(string domain)` | 1473 |  |
| `static Dictionary<string, int> KindCounts()` | 1483 |  |
| `static Dictionary<string, int> DomainCounts()` | 1494 |  |
| `static bool Verify(out string reason)` | 1505 |  |
| `static string Diagnostics()` | 1520 |  |

### 源文件 `YamaEngine/Runtime/SubsystemExecutionPlan.cs`

该文件 759 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `YamaEngine.Bricks`

#### `YamaEngine.Runtime.SubsystemExecutionPlan`

- 类别：`public static class`
- 声明位置：`YamaEngine/Runtime/SubsystemExecutionPlan.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary>子系统执行计划：按域组织的可验证能力执行入口。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int Count = 150` | 13 |  |
| `const int DomainCount = 30` | 14 |  |
| `const int ProbeFrom = 0` | 16 |  |
| `const int ProbeTo = Count` | 17 |  |
| `const string ProbeKind = ""` | 19 |  |
| `static int Executions` | 23 | summary>累计真实执行条目次数（确定性，不含墙钟）。</summary> |
| `static IReadOnlyList<string> Names()` | 488 | summary>与 Execute 下标一致的完整成员名。</summary> |
| `static IReadOnlyList<string> Kinds()` | 490 | summary>执行方式：method / component / ctor / field。</summary> |
| `static IReadOnlyList<string> Domains()` | 492 | summary>子系统域。</summary> |
| `static string? Execute(int index)` | 519 | summary>按下标真实执行一个条目；越界返回 null，异常原样抛出。</summary> |
| `static string[] ExecuteAll()` | 684 | summary>顺序执行全部条目；任一异常原样抛出。</summary> |
| `static string[] ExecuteDomain(string domain)` | 693 | summary>只执行指定子系统域的条目。</summary> |
| `static Dictionary<string, int> KindCounts()` | 704 | summary>按执行方式聚合条目数。</summary> |
| `static Dictionary<string, int> DomainCounts()` | 716 | summary>按子系统域聚合条目数。</summary> |
| `static bool Verify(out string reason)` | 728 | summary>自校验：数组长度、名称唯一、方式/域合法、条目数。</summary> |
| `static string Diagnostics()` | 747 | summary>可核对诊断：条目数、域数、各方式计数、累计执行次数。</summary> |

### 源文件 `YamaEngine/Runtime/SubsystemExecutionScheduler.cs`

该文件 2182 行；下列 3 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Runtime.ExecutionScheduleOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/SubsystemExecutionScheduler.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary>帧预算选项：每帧最多消耗多少登记预算 ticks。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BudgetPerFrame` | 12 |  |
| `int MaxStepsPerTick` | 13 |  |
| `int MaxFrames` | 14 |  |

#### `YamaEngine.Runtime.ExecutionLedgerRow`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Runtime/SubsystemExecutionScheduler.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary>单个执行条目的登记预算账本行。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Index` | 20 |  |
| `readonly string Name` | 21 |  |
| `readonly string Domain` | 22 |  |
| `readonly string Kind` | 23 |  |
| `readonly int BudgetTicks` | 24 |  |
| `readonly int Frame` | 25 |  |
| `readonly string Result` | 26 |  |
| `ExecutionLedgerRow(int index, string name, string domain, string kind,` | 27 |  |
| `override string ToString()` | 31 |  |

#### `YamaEngine.Runtime.SubsystemExecutionScheduler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Runtime/SubsystemExecutionScheduler.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Runtime`
- 源码注释摘要：summary>把两层执行计划（Plan + Deep）按分帧预算推进的调度器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int TotalEntries = 500` | 39 |  |
| `const int PlanEntries = 150` | 40 |  |
| `const int DeepEntries = 350` | 41 |  |
| `const int TotalBudgetTicks = 1518` | 42 |  |
| `const int DomainCount = 37` | 43 |  |
| `SubsystemExecutionScheduler(ExecutionScheduleOptions? options = null)` | 53 |  |
| `int Cursor` | 56 |  |
| `int Frame` | 57 |  |
| `int FrameTicks` | 58 |  |
| `int Skipped` | 59 |  |
| `bool IsComplete` | 60 |  |
| `IReadOnlyList<ExecutionLedgerRow> Ledger` | 61 |  |
| `IReadOnlyDictionary<string, int> DomainTicks` | 62 |  |
| `static IReadOnlyList<string> Names()` | 2077 |  |
| `static IReadOnlyList<string> Domains()` | 2078 |  |
| `static IReadOnlyList<string> Kinds()` | 2079 |  |
| `static IReadOnlyList<int> Budget()` | 2080 |  |
| `static string ExecuteAt(int index)` | 2083 | summary>按下标取一个执行条目的真实结果（Plan 优先，其后 Deep）。</summary> |
| `int Tick()` | 2092 | summary>消耗一帧预算；返回本帧真实执行条目数。</summary> |
| `int RunToCompletion()` | 2116 | summary>推进到全部完成；返回帧数。异常原样抛出。</summary> |
| `Dictionary<string, int> KindTicks()` | 2130 | summary>按方式聚合登记预算。</summary> |
| `bool IsWithinBudget(out string reason)` | 2143 | summary>超额判定：账本累计不得超过登记总预算。</summary> |
| `static bool Verify(out string reason)` | 2152 | summary>自校验：数组长度、常量一致、名称唯一、预算为正。</summary> |
| `string Diagnostics()` | 2171 | summary>可核对诊断：条目、游标、帧、账本行、跳过数、预算内。</summary> |

