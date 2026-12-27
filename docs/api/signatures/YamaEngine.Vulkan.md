# 签名倒排索引 · `YamaEngine.Vulkan`

> 1175 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 1175 |
| 不同成员名 | 787 |
| 涉及类型 | 146 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `1` | `AllocationCreateFlags` | `float FragmentationRatio;       // 碎片率，0~1` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 82 |
| `A` | `DebugColor` | `float R, G, B, A` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 37 |
| `AccelerationStructure` | `BudgetStrategy` | `const ulong AccelerationStructure = 256` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1709 |
| `Acquire` | `FencePool` | `Fence Acquire(bool signaled = false)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 115 |
| `Acquire` | `SemaphorePool` | `Semaphore Acquire()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 274 |
| `Acquire` | `VulkanEventManager` | `Event Acquire()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 897 |
| `AcquireCount` | `SwapchainStats` | `int AcquireCount` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 87 |
| `AcquireFailures` | `SwapchainStats` | `int AcquireFailures` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 90 |
| `AcquireFence` | `VulkanSyncManager` | `Fence AcquireFence(bool signaled = false)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 656 |
| `AcquireMany` | `FencePool` | `Fence[] AcquireMany(int count, bool signaled = false)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 155 |
| `AcquireMany` | `SemaphorePool` | `Semaphore[] AcquireMany(int count)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 314 |
| `AcquireNextImage` | `VulkanSwapchainManager` | `Result AcquireNextImage(Semaphore imageAvailable, Fence fence = default,` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 483 |
| `AcquireSemaphore` | `VulkanSyncManager` | `Semaphore AcquireSemaphore()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 707 |
| `Acquired` | `SwapchainImage` | `bool Acquired` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 106 |
| `AcquiredAt` | `CommandBufferLeakDetector` | `DateTime AcquiredAt` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 660 |
| `ActiveCommandBuffers` | `CommandPoolStats` | `int ActiveCommandBuffers` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 60 |
| `ActiveCount` | `CommandBufferLeakDetector` | `int ActiveCount` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 691 |
| `ActiveCount` | `DescriptorAllocationHistory` | `int ActiveCount` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1646 |
| `ActiveFences` | `SyncManagerStats` | `int ActiveFences` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 76 |
| `ActivePools` | `CommandPoolStats` | `int ActivePools` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 58 |
| `ActiveSemaphores` | `SyncManagerStats` | `int ActiveSemaphores` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 77 |
| `AddBlendAttachment` | `GraphicsPipelineStateBuilder` | `GraphicsPipelineStateBuilder AddBlendAttachment(bool enable = false,` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1048 |
| `AddBufferBarrier` | `BarrierBatcher` | `void AddBufferBarrier(in BufferBarrierRequest req)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 295 |
| `AddCommandBuffer` | `SubmitInfoBuilder` | `SubmitInfoBuilder AddCommandBuffer(CommandBuffer cmd)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 534 |
| `AddCommandBuffers` | `SubmitInfoBuilder` | `SubmitInfoBuilder AddCommandBuffers(CommandBuffer[] cmds)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 540 |
| `AddDynamicState` | `GraphicsPipelineStateBuilder` | `GraphicsPipelineStateBuilder AddDynamicState(DynamicState state)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1094 |
| `AddImageBarrier` | `BarrierBatcher` | `void AddImageBarrier(in ImageBarrierRequest req)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 261 |
| `AddMemoryBarrier` | `BarrierBatcher` | `void AddMemoryBarrier(in MemoryBarrierRequest req)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 317 |
| `AddShaderStage` | `GraphicsPipelineStateBuilder` | `GraphicsPipelineStateBuilder AddShaderStage(ShaderModule module, ShaderStageFlags stage, string entry = "main")` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1010 |
| `AddSignalSemaphore` | `SubmitInfoBuilder` | `SubmitInfoBuilder AddSignalSemaphore(Semaphore sem)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 520 |
| `AddSignalTimeline` | `SubmitInfoBuilder` | `SubmitInfoBuilder AddSignalTimeline(Semaphore sem, ulong value)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 526 |
| `AddStage` | `ShaderProgram` | `unsafe ShaderProgram AddStage(string path, ShaderStageExt stage, string entry = "main")` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 965 |
| `AddStageFromSource` | `ShaderProgram` | `unsafe ShaderProgram AddStageFromSource(string source, string virtualPath,` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 979 |
| `AddVertexAttribute` | `GraphicsPipelineStateBuilder` | `GraphicsPipelineStateBuilder AddVertexAttribute(uint location, uint binding, Format format, uint offset)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1082 |
| `AddVertexBinding` | `GraphicsPipelineStateBuilder` | `GraphicsPipelineStateBuilder AddVertexBinding(uint binding, uint stride,` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1070 |
| `AddWaitSemaphore` | `SubmitInfoBuilder` | `SubmitInfoBuilder AddWaitSemaphore(Semaphore sem, PipelineStageFlags stage)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 504 |
| `AddWaitTimeline` | `SubmitInfoBuilder` | `SubmitInfoBuilder AddWaitTimeline(Semaphore sem, PipelineStageFlags stage, ulong value)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 511 |
| `Advance` | `SwapchainSemaphoreManager` | `void Advance()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 481 |
| `Alignment` | `AllocationStrategy` | `ulong Alignment` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2015 |
| `Alignment` | `MemoryTypePool` | `ulong Alignment` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 693 |
| `Allocate` | `CommandPoolWrapper` | `CommandBuffer Allocate(CommandBufferLevelExt level = CommandBufferLevelExt.Primary)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 108 |
| `Allocate` | `IAllocatorCallbacks` | `ulong Allocate(ulong size, ulong alignment)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2391 |
| `Allocate` | `ThreadCommandPools` | `CommandBuffer Allocate(CommandPoolType type, CommandBufferLevelExt level = CommandBufferLevelExt.Primary)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 324 |
| `Allocate` | `VulkanCommandPoolManager` | `CommandBuffer Allocate(CommandPoolType type = CommandPoolType.Graphics,` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 396 |
| `AllocateBuffer` | `AllocationStrategy` | `RHIAllocationHandle AllocateBuffer(Buffer buffer, MemoryUsage usage, string name = null)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2032 |
| `AllocateCount` | `IAllocatorCallbacks` | `int AllocateCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2265 |
| `AllocateDepthImage` | `BudgetStrategy` | `static VulkanAllocation AllocateDepthImage(this VulkanMemoryAllocator allocator,` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1562 |
| `AllocateForBuffer` | `AllocationStrategy` | `VulkanAllocation AllocateForBuffer(Buffer buffer, in AllocationCreateInfo ci)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1883 |
| `AllocateForBuffer` | `VulkanMemoryAllocator` | `VulkanAllocation AllocateForBuffer(Buffer buffer, in AllocationCreateInfo createInfo)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 770 |
| `AllocateForImage` | `AllocationStrategy` | `VulkanAllocation AllocateForImage(Image image, in AllocationCreateInfo ci)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1888 |
| `AllocateForImage` | `VulkanMemoryAllocator` | `VulkanAllocation AllocateForImage(Image image, in AllocationCreateInfo createInfo)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 781 |
| `AllocateFrameSet` | `RHIDescriptorAllocator` | `bool AllocateFrameSet(DescriptorSetLayout layout, ulong hash, out DescriptorSet set)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1594 |
| `AllocateFrameSet` | `VulkanDescriptorPoolManager` | `bool AllocateFrameSet(DescriptorSetLayout layout, ulong layoutHash, out DescriptorSet set)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1197 |
| `AllocateFrameSets` | `VulkanDescriptorPoolManager` | `bool AllocateFrameSets(DescriptorSetLayout layout, ulong layoutHash,` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1214 |
| `AllocateIndexBuffer` | `BudgetStrategy` | `static VulkanAllocation AllocateIndexBuffer(this VulkanMemoryAllocator allocator,` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1462 |
| `AllocateMany` | `CommandPoolWrapper` | `CommandBuffer[] AllocateMany(int count, CommandBufferLevelExt level = CommandBufferLevelExt.Primary)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 143 |
| `AllocateMemory` | `VulkanMemoryAllocator` | `VulkanAllocation AllocateMemory(ulong size, ulong alignment, uint memoryTypeBits,` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 792 |
| `AllocatePersistentSet` | `RHIDescriptorAllocator` | `bool AllocatePersistentSet(DescriptorSetLayout layout, ulong hash, out DescriptorSet set)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1596 |
| `AllocatePersistentSet` | `VulkanDescriptorPoolManager` | `bool AllocatePersistentSet(DescriptorSetLayout layout, ulong layoutHash, out DescriptorSet set)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1206 |
| `AllocateReadbackBuffer` | `BudgetStrategy` | `static VulkanAllocation AllocateReadbackBuffer(this VulkanMemoryAllocator allocator,` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1601 |
| `AllocateStaging` | `BudgetStrategy` | `static VulkanAllocation AllocateStaging(this VulkanMemoryAllocator allocator,` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1401 |
| `AllocateTexture2D` | `BudgetStrategy` | `static VulkanAllocation AllocateTexture2D(this VulkanMemoryAllocator allocator,` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1523 |
| `AllocateUniformBuffer` | `BudgetStrategy` | `static VulkanAllocation AllocateUniformBuffer(this VulkanMemoryAllocator allocator,` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1492 |
| `AllocateVertexBuffer` | `BudgetStrategy` | `static VulkanAllocation AllocateVertexBuffer(this VulkanMemoryAllocator allocator,` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1432 |
| `AllocatedBytes` | `AllocationCreateFlags` | `ulong AllocatedBytes` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 97 |
| `AllocatedBytes` | `MemoryBlock` | `ulong AllocatedBytes` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 169 |
| `AllocatedCount` | `BindlessDescriptorManager` | `int AllocatedCount` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 818 |
| `AllocationCount` | `AllocationCreateFlags` | `int AllocationCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 98 |
| `AllocationCount` | `AllocationStrategy` | `int AllocationCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1996 |
| `AllocationCount` | `MemoryBlock` | `int AllocationCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 170 |
| `AllocationLeakDetector` | `BudgetStrategy` | `AllocationLeakDetector(VulkanMemoryAllocator allocator)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1324 |
| `AllocationLogger` | `AllocLogLevel` | `AllocationLogger(AllocLogLevel level)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2145 |
| `AllocatorDebugView` | `AllocationStrategy` | `AllocatorDebugView(VulkanMemoryAllocator allocator)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1854 |
| `AverageFrameTimeMs` | `SwapchainStats` | `double AverageFrameTimeMs` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 92 |
| `BackgroundCompileQueue` | `BackgroundCompileQueue` | `BackgroundCompileQueue(Vk vk, Device device, PipelineCache cache, int workerCount = 2)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 285 |
| `BackgroundQueueSize` | `PipelineCacheStats` | `int BackgroundQueueSize` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 75 |
| `BarrierOptimizerMonitor` | `BarrierOptimizerMonitor` | `BarrierOptimizerMonitor(VulkanBarrierOptimizer opt, TimeSpan? interval = null)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 728 |
| `BeginFrame` | `FrameTimeTracker` | `void BeginFrame(string label = "Frame")` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 931 |
| `BeginFrame` | `VulkanQueryPoolManager` | `void BeginFrame(CommandBuffer cmd, long frameIndex)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 731 |
| `BeginLabel` | `VulkanDebugMarker` | `void BeginLabel(CommandBuffer cmd, string name, DebugColor? color = null)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 314 |
| `BeginLabels` | `DebugMarkerStats` | `int BeginLabels` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 125 |
| `BeginOneTime` | `VulkanCommandPoolManager` | `OneTimeCommand BeginOneTime(CommandPoolType type = CommandPoolType.Transfer)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 447 |
| `BeginQuery` | `OcclusionQueryManager` | `uint BeginQuery(string label)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 487 |
| `BeginQueueLabel` | `VulkanDebugMarker` | `void BeginQueueLabel(Queue queue, string name, DebugColor? color = null)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 354 |
| `BeginQueueScope` | `DebugMarkerExtensions` | `static QueueDebugScope BeginQueueScope(this VulkanDebugMarker marker, Queue queue,` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 719 |
| `BeginRange` | `GpuProfiler` | `void BeginRange(string name, PipelineStageFlags stage = PipelineStageFlags.TopOfPipeBit)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 829 |
| `BeginRange` | `TimestampQueryManager` | `GpuTimeRange BeginRange(string label, PipelineStageFlags stage = PipelineStageFlags.TopOfPipeBit)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 335 |
| `BeginRecording` | `CommandPoolWrapper` | `void BeginRecording(CommandBuffer cb, CommandBufferUsageFlags flags = 0,` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 165 |
| `BeginRecording` | `VulkanCommandPoolManager` | `void BeginRecording(CommandBuffer cb, CommandBufferUsageFlags flags = 0)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 412 |
| `BeginScope` | `DebugMarkerExtensions` | `static DebugScope BeginScope(this VulkanDebugMarker marker, CommandBuffer cmd,` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 712 |
| `BeginStats` | `PipelineStatsQueryManager` | `uint BeginStats(string label)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 602 |
| `BindBuffer` | `BindlessDescriptorManager` | `uint BindBuffer(ulong bufferId, Buffer buffer, ulong offset, ulong range, uint binding = 0)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 949 |
| `BindBufferMemory` | `VulkanMemoryAllocator` | `void BindBufferMemory(VulkanAllocation allocation, Buffer buffer)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 880 |
| `BindImage` | `BindlessDescriptorManager` | `uint BindImage(ulong imageId, ImageView view, ImageLayout layout, Sampler sampler = default,` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 914 |
| `BindImageMemory` | `VulkanMemoryAllocator` | `void BindImageMemory(VulkanAllocation allocation, Image image)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 889 |
| `Binding` | `DescriptorBindingInfo` | `uint Binding` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 116 |
| `Binding` | `ShaderResource` | `uint Binding` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 137 |
| `Bindless` | `DescriptorPoolQuota` | `static DescriptorPoolQuota Bindless` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 96 |
| `BindlessBufferCount` | `DescriptorAllocationConfig` | `uint BindlessBufferCount` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1851 |
| `BindlessDescriptorManager` | `BindlessDescriptorManager` | `BindlessDescriptorManager(Vk vk, Device device, DescriptorType descType,` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 821 |
| `BindlessImageCount` | `DescriptorAllocationConfig` | `uint BindlessImageCount` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1850 |
| `BlockBytes` | `AllocationCreateFlags` | `ulong BlockBytes` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 96 |
| `BlockCount` | `AllocationCreateFlags` | `int BlockCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 95 |
| `BlockCount` | `MemoryTypePool` | `int BlockCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 411 |
| `BlockCreatedCount` | `IAllocatorCallbacks` | `int BlockCreatedCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2267 |
| `BlockDestroyedCount` | `IAllocatorCallbacks` | `int BlockDestroyedCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2268 |
| `Blue` | `DebugColor` | `static DebugColor Blue` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 44 |
| `BluePrimaryY` | `HdrMetadata` | `float BluePrimaryX, BluePrimaryY` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 165 |
| `BudgetExceededCount` | `IAllocatorCallbacks` | `int BudgetExceededCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2269 |
| `BudgetStrategy` | `BudgetStrategy` | `BudgetStrategy BudgetStrategy` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1644 |
| `Buffer` | `BufferBarrierRequest` | `Buffer Buffer` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 51 |
| `Buffer` | `CommandBufferLeakDetector` | `CommandBuffer Buffer` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 656 |
| `BufferStateCount` | `ResourceStateTracker` | `int BufferStateCount` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 235 |
| `Build` | `AllocLogLevel` | `AllocatorCreateInfo Build()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2225 |
| `Build` | `DescriptorPoolConfigBuilder` | `(DescriptorPoolQuota frame, DescriptorPoolQuota persistent, int fif) Build()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1488 |
| `Build` | `GraphicsPipelineStateBuilder` | `GraphicsPipelineCreateInfo Build()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1114 |
| `Build` | `SubmitInfoBuilder` | `SubmitInfo Build()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 546 |
| `Build` | `SwapchainConfigBuilder` | `SwapchainCreateInfo Build()` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 152 |
| `Cache` | `PipelineCacheVersion` | `const string Description = "YamaEngine Vulkan Pipeline Cache (with disk serialization + async compilation)"` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1265 |
| `CacheHits` | `PipelineCacheStats` | `int CacheHits` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 71 |
| `CacheHits` | `ShaderManagerStats` | `int CacheHits` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 147 |
| `CacheMisses` | `PipelineCacheStats` | `int CacheMisses` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 72 |
| `CacheMisses` | `ShaderManagerStats` | `int CacheMisses` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 148 |
| `CachePath` | `DiskPipelineCache` | `string CachePath` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 372 |
| `CapacityPerType` | `DescriptorPoolStats` | `Dictionary<DescriptorType, uint> CapacityPerType` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 138 |
| `CheckBudgetExceeded` | `VulkanMemoryAllocator` | `bool CheckBudgetExceeded(int heapIndex, float threshold = 0.9f)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1034 |
| `CheckForLeaks` | `SyncDebugger` | `void CheckForLeaks(long maxFrames = 5)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1050 |
| `Clear` | `AllocLogLevel` | `void Clear()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2191 |
| `Clear` | `AllocationStrategy` | `void Clear()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1984 |
| `Clear` | `BarrierBatcher` | `void Clear()` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 369 |
| `Clear` | `DescriptorSetRecycler` | `void Clear()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 356 |
| `Clear` | `ResourceStateTracker` | `void Clear()` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 225 |
| `Clear` | `ShaderMacros` | `void Clear()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1128 |
| `Clear` | `SpirvDiskCache` | `void Clear()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 442 |
| `Clear` | `SubmitInfoBuilder` | `void Clear()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 563 |
| `ClearColorImage` | `CommandRecordingHelper` | `static void ClearColorImage(CommandBuffer cmd, Image image, ImageLayout layout,` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 629 |
| `ClearDepthStencilImage` | `CommandRecordingHelper` | `static void ClearDepthStencilImage(CommandBuffer cmd, Image image, ImageLayout layout,` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 636 |
| `ClippingInvocations` | `PipelineStatsResult` | `ulong ClippingInvocations` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 127 |
| `ClippingPrimitives` | `PipelineStatsResult` | `ulong ClippingPrimitives` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 128 |
| `CmdBeginConditionalRender` | `OcclusionQueryManager` | `void CmdBeginConditionalRender(uint idx, bool invert = false)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 538 |
| `CmdReset` | `QueryPool` | `void CmdReset(CommandBuffer cmd, uint firstQuery, uint queryCount)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 246 |
| `Collect` | `DescriptorPoolGC` | `void Collect()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1934 |
| `ColorAttachmentToPresent` | `BarrierHelper` | `static ImageMemoryBarrier ColorAttachmentToPresent(Image img, ImageSubresourceRange range)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 860 |
| `ColorSpace` | `SwapchainCreateInfo` | `ColorSpaceExt ColorSpace` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 74 |
| `ColorSpace` | `VulkanSwapchainManager` | `ColorSpaceExt ColorSpace` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 359 |
| `CommandBuffer` | `OneTimeCommand` | `CommandBuffer CommandBuffer` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 505 |
| `CommandPoolMonitor` | `CommandPoolMonitor` | `CommandPoolMonitor(VulkanCommandPoolManager mgr, TimeSpan? interval = null)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 725 |
| `CompilationTask` | `PipelineCacheEntry` | `Task<PipelineCreateResult> CompilationTask` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 256 |
| `Compile` | `ShadercCompiler` | `ShaderCompileResult Compile(string source, ShaderStageExt stage,` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 283 |
| `CompileFromFile` | `VulkanShaderManager` | `ShaderModule CompileFromFile(string path, ShaderStageExt stage,` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 789 |
| `CompileFromSource` | `VulkanShaderManager` | `ShaderModule CompileFromSource(string source, string virtualPath,` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 800 |
| `CompileHlsl` | `ShadercCompiler` | `ShaderCompileResult CompileHlsl(string source, ShaderStageExt stage,` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 289 |
| `CompileTimeMs` | `PipelineCacheEntry` | `long CompileTimeMs` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 257 |
| `CompileTimeMs` | `PipelineCreateResult` | `long CompileTimeMs` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 108 |
| `CompileTimeMs` | `ShaderCompileResult` | `long CompileTimeMs` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 83 |
| `CompletedCount` | `TimestampQueryManager` | `int CompletedCount` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 284 |
| `CompositeAlpha` | `SwapchainCreateInfo` | `CompositeAlphaFlagsKHR CompositeAlpha` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 80 |
| `ComputeDefragStats` | `AllocatorCreateFlags` | `DefragStats ComputeDefragStats()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1252 |
| `ComputeFragmentation` | `MemoryBlock` | `float ComputeFragmentation()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 307 |
| `ComputeFragmentation` | `MemoryTypePool` | `float ComputeFragmentation()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 619 |
| `ComputeHash` | `PipelineStateHasher` | `static PipelineStateKey ComputeHash(in GraphicsPipelineCreateInfo ci)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 122 |
| `ComputeRanges` | `TimestampQueryManager` | `GpuTimeRange[] ComputeRanges()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 396 |
| `ComputeShaderInvocations` | `PipelineStatsResult` | `ulong ComputeShaderInvocations` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 132 |
| `ComputeTotalAllocated` | `VulkanMemoryAllocator` | `ulong ComputeTotalAllocated()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 964 |
| `ComputeTotalUsed` | `VulkanMemoryAllocator` | `ulong ComputeTotalUsed()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 972 |
| `Conservative` | `AllocationStrategy` | `static AllocationStrategyConfig Conservative` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1757 |
| `Conservative` | `DescriptorPoolQuota` | `static DescriptorPoolQuota Conservative` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 109 |
| `ConstantBuffer` | `BudgetStrategy` | `const ulong ConstantBuffer = 256` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1701 |
| `CopyBuffer` | `CommandRecordingHelper` | `static void CopyBuffer(CommandBuffer cmd, Buffer src, Buffer dst,` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 594 |
| `CopyBufferToImage` | `CommandRecordingHelper` | `static void CopyBufferToImage(CommandBuffer cmd, Buffer src, Image dst,` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 607 |
| `CopyImageToBuffer` | `CommandRecordingHelper` | `static void CopyImageToBuffer(CommandBuffer cmd, Image src, ImageLayout srcLayout,` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 618 |
| `Count` | `DescriptorBindingInfo` | `uint Count` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 118 |
| `Count` | `DescriptorSetLayoutCache` | `int Count` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1095 |
| `Count` | `DescriptorSetRecycler` | `int Count` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 362 |
| `Count` | `ShaderMacros` | `int Count` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1129 |
| `Count` | `ShaderModuleManager` | `int Count` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 533 |
| `Create` | `BudgetStrategy` | `static VulkanMemoryAllocator Create(Vk vk, in AllocatorCreateInfo ci)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1650 |
| `Create` | `DebugMessenger` | `void Create()` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 174 |
| `Create` | `DescriptorPoolManagerFactory` | `static VulkanDescriptorPoolManager Create(Vk vk, Device device,` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1863 |
| `Create` | `VulkanSwapchainManager` | `void Create(SurfaceKHR surface, in SwapchainCreateInfo ci)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 382 |
| `CreateAsync` | `VulkanPipelineCache` | `PipelineStateKey CreateAsync(ref GraphicsPipelineCreateInfo ci, string debugName = null,` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 616 |
| `CreateForBindless` | `DescriptorPoolManagerFactory` | `static VulkanDescriptorPoolManager CreateForBindless(Vk vk, Device device)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1871 |
| `CreateFromSpirv` | `VulkanShaderManager` | `ShaderModule CreateFromSpirv(byte[] spirv, string debugName = null)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 855 |
| `CreateInfo` | `PipelineCreateRequest` | `GraphicsPipelineCreateInfo CreateInfo` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 92 |
| `CreateSubmitBuilder` | `VulkanSyncManager` | `SubmitInfoBuilder CreateSubmitBuilder()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 739 |
| `CreateVkCache` | `DiskPipelineCache` | `PipelineCache CreateVkCache()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 399 |
| `CreateWriter` | `VulkanDescriptorPoolManager` | `DescriptorWriter CreateWriter()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1253 |
| `CreatedAt` | `PipelineCacheEntry` | `DateTime CreatedAt` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 252 |
| `CurrentFrame` | `FrameFenceManager` | `int CurrentFrame` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 399 |
| `CurrentImageIndex` | `SwapchainStats` | `ulong CurrentImageIndex` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 93 |
| `CurrentImageIndex` | `VulkanSwapchainManager` | `uint CurrentImageIndex` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 352 |
| `CurrentSetsInUse` | `DescriptorPoolGroup` | `int CurrentSetsInUse` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 398 |
| `CurrentSetsInUse` | `DescriptorPoolStats` | `int CurrentSetsInUse` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 136 |
| `CurrentlyCached` | `PipelineCacheStats` | `int CurrentlyCached` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 74 |
| `Cyan` | `DebugColor` | `static DebugColor Cyan` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 46 |
| `Data` | `InlineUniformBlockWriter` | `ReadOnlySpan<byte> Data` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1780 |
| `DebugColor` | `DebugColor` | `DebugColor(float r, float g, float b, float a = 1f)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 39 |
| `DebugLogger` | `DebugLogger` | `DebugLogger(string logPath, int maxEntries = 10000)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 634 |
| `DebugMessageCallback` | `DebugMarkerStats` | `delegate void DebugMessageCallback(DebugMessageSeverity severity, DebugMessageType type,` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 144 |
| `DebugMessenger` | `DebugMessenger` | `DebugMessenger(Vk vk, Instance instance, ExtDebugUtils ext,` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 161 |
| `DebugName` | `PipelineCacheEntry` | `string DebugName` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 251 |
| `DebugName` | `PipelineCreateRequest` | `string DebugName` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 95 |
| `DebugScope` | `DebugScope` | `DebugScope(VulkanDebugMarker marker, CommandBuffer cmd, string name, DebugColor? color = null)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 488 |
| `DedicatedAllocation` | `MemoryTypePool` | `DedicatedAllocation(DeviceMemory m, ulong s, ulong o)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 675 |
| `DedicatedBufferHandle` | `AllocationCreateFlags` | `IntPtr DedicatedBufferHandle` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 135 |
| `DedicatedImageHandle` | `AllocationCreateFlags` | `IntPtr DedicatedImageHandle` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 134 |
| `Default` | `AllocationStrategy` | `static AllocationStrategyConfig Default` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1750 |
| `Default` | `DescriptorPoolQuota` | `static DescriptorPoolQuota Default` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 76 |
| `DefaultDebugMessageHandler` | `DefaultDebugMessageHandler` | `DefaultDebugMessageHandler(DebugMarkerStats stats,` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 538 |
| `DefaultTimeoutNs` | `SyncConfig` | `ulong DefaultTimeoutNs` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 969 |
| `Define` | `ShaderMacros` | `ShaderMacros Define(string name, string value = "1")` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1099 |
| `DefineFloat` | `ShaderMacros` | `ShaderMacros DefineFloat(string name, float value)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1111 |
| `DefineInt` | `ShaderMacros` | `ShaderMacros DefineInt(string name, int value)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1105 |
| `DefragThreshold` | `AllocationStrategy` | `float DefragThreshold` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1748 |
| `DepthStencil` | `BudgetStrategy` | `const ulong DepthStencil = 1` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1708 |
| `DepthWriteToRead` | `BarrierHelper` | `static ImageMemoryBarrier DepthWriteToRead(Image img, ImageSubresourceRange range)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 830 |
| `DescriptorPoolDebugger` | `DescriptorPoolDebugger` | `DescriptorPoolDebugger(VulkanDescriptorPoolManager mgr)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1361 |
| `DescriptorPoolGC` | `DescriptorPoolGC` | `DescriptorPoolGC(VulkanDescriptorPoolManager mgr, TimeSpan? interval = null)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1918 |
| `DescriptorPoolGroup` | `DescriptorPoolGroup` | `DescriptorPoolGroup(Vk vk, Device device, DescriptorPoolCreateFlagsExt flags,` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 400 |
| `DescriptorPoolHandle` | `DescriptorPoolHandle` | `DescriptorPoolHandle(ulong native)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 302 |
| `DescriptorPoolMonitor` | `DescriptorPoolMonitor` | `DescriptorPoolMonitor(VulkanDescriptorPoolManager mgr, TimeSpan? interval = null)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1681 |
| `DescriptorSetLayoutCache` | `DescriptorSetLayoutCache` | `DescriptorSetLayoutCache(Vk vk, Device device)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1047 |
| `DescriptorWriter` | `DescriptorWriter` | `DescriptorWriter(Vk vk, Device device)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 601 |
| `Destroy` | `DiskPipelineCache` | `void Destroy()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 473 |
| `DestroyByHash` | `ShaderModuleManager` | `void DestroyByHash(ulong hash)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 520 |
| `Device` | `BudgetStrategy` | `Device Device` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1640 |
| `Device` | `VulkanCommandPoolManager` | `Device Device` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 372 |
| `Device` | `VulkanMemoryAllocator` | `Device Device` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 734 |
| `DeviceMemory` | `MemoryBlock` | `DeviceMemory DeviceMemory` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 172 |
| `DeviceToHost` | `BarrierHelper` | `static MemoryBarrier DeviceToHost()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 777 |
| `DeviceToHost` | `GlobalBarriers` | `static MemoryBarrierRequest DeviceToHost()` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 703 |
| `DisableVrr` | `VrrManager` | `void DisableVrr()` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 642 |
| `DiskPipelineCache` | `DiskPipelineCache` | `DiskPipelineCache(Vk vk, Device device, string cachePath)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 374 |
| `DisplayP3` | `HdrMetadata` | `static HdrMetadata DisplayP3` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 173 |
| `Dispose` | `AllocationStrategy` | `void Dispose()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1913 |
| `Dispose` | `AllocationStrategy` | `void Dispose()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2117 |
| `Dispose` | `BackgroundCompileQueue` | `void Dispose()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 347 |
| `Dispose` | `BarrierOptimizerMonitor` | `void Dispose()` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 753 |
| `Dispose` | `BindlessDescriptorManager` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1017 |
| `Dispose` | `CommandPoolMonitor` | `void Dispose()` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 750 |
| `Dispose` | `CommandPoolWrapper` | `void Dispose()` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 215 |
| `Dispose` | `DebugMessenger` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 217 |
| `Dispose` | `DebugScope` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 497 |
| `Dispose` | `DescriptorPool` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 292 |
| `Dispose` | `DescriptorPoolGC` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1946 |
| `Dispose` | `DescriptorPoolGroup` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 574 |
| `Dispose` | `DescriptorPoolMonitor` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1706 |
| `Dispose` | `DescriptorSetLayoutCache` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1124 |
| `Dispose` | `FencePool` | `void Dispose()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 232 |
| `Dispose` | `IAllocatorCallbacks` | `void Dispose()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2403 |
| `Dispose` | `MemoryBlock` | `void Dispose()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 357 |
| `Dispose` | `MemoryTypePool` | `void Dispose()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 654 |
| `Dispose` | `OcclusionQueryManager` | `void Dispose()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 553 |
| `Dispose` | `OneTimeCommand` | `void Dispose()` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 533 |
| `Dispose` | `PipelineCacheMonitor` | `void Dispose()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1251 |
| `Dispose` | `PipelineLayoutCache` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1457 |
| `Dispose` | `PipelineStatsQueryManager` | `void Dispose()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 682 |
| `Dispose` | `QueryPool` | `void Dispose()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 251 |
| `Dispose` | `QueryPoolMonitor` | `void Dispose()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 1010 |
| `Dispose` | `QueueDebugScope` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 520 |
| `Dispose` | `SemaphorePool` | `void Dispose()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 370 |
| `Dispose` | `ShaderFileWatcher` | `void Dispose()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 739 |
| `Dispose` | `ShaderModuleCache` | `void Dispose()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1365 |
| `Dispose` | `ShaderModuleManager` | `void Dispose()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 553 |
| `Dispose` | `ShaderProgram` | `void Dispose()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1005 |
| `Dispose` | `ShadercCompiler` | `void Dispose()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 381 |
| `Dispose` | `SwapchainSemaphoreManager` | `void Dispose()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 483 |
| `Dispose` | `SyncMonitor` | `void Dispose()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1013 |
| `Dispose` | `ThreadCommandPools` | `void Dispose()` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 335 |
| `Dispose` | `ThreadLocalDescriptorPool` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1341 |
| `Dispose` | `TimestampQueryManager` | `void Dispose()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 439 |
| `Dispose` | `VulkanBarrierOptimizer` | `void Dispose()` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 561 |
| `Dispose` | `VulkanCommandPoolManager` | `void Dispose()` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 483 |
| `Dispose` | `VulkanComputePipelineCache` | `void Dispose()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 941 |
| `Dispose` | `VulkanDebugMarker` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 468 |
| `Dispose` | `VulkanDescriptorPoolManager` | `void Dispose()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1281 |
| `Dispose` | `VulkanEventManager` | `void Dispose()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 934 |
| `Dispose` | `VulkanMemoryAllocator` | `void Dispose()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1149 |
| `Dispose` | `VulkanPipelineCache` | `void Dispose()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 855 |
| `Dispose` | `VulkanQueryPoolManager` | `void Dispose()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 800 |
| `Dispose` | `VulkanShaderManager` | `void Dispose()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 935 |
| `Dispose` | `VulkanSwapchainManager` | `void Dispose()` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 594 |
| `Dispose` | `VulkanSyncManager` | `void Dispose()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 751 |
| `DstAccess` | `BufferBarrierRequest` | `AccessFlags DstAccess` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 55 |
| `DstAccess` | `ImageBarrierRequest` | `AccessFlags DstAccess` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 70 |
| `DstAccess` | `MemoryBarrierRequest` | `AccessFlags DstAccess` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 81 |
| `DstQueueFamily` | `BufferBarrierRequest` | `uint DstQueueFamily` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 59 |
| `DstQueueFamily` | `ImageBarrierRequest` | `uint DstQueueFamily` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 74 |
| `DstStage` | `BufferBarrierRequest` | `PipelineStageFlags DstStage` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 57 |
| `DstStage` | `ImageBarrierRequest` | `PipelineStageFlags DstStage` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 72 |
| `DstStage` | `MemoryBarrierRequest` | `PipelineStageFlags DstStage` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 83 |
| `Dump` | `AllocLogLevel` | `string Dump()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2186 |
| `Dump` | `SyncDebugger` | `string Dump()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1065 |
| `DumpActive` | `DescriptorAllocationHistory` | `void DumpActive(System.IO.TextWriter writer)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1651 |
| `DumpLeaks` | `BudgetStrategy` | `void DumpLeaks()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1356 |
| `DumpLeaks` | `CommandBufferLeakDetector` | `void DumpLeaks(System.IO.TextWriter writer)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 696 |
| `DumpStats` | `DescriptorPoolDebugger` | `string DumpStats()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1366 |
| `DurationMs` | `GpuTimeRange` | `double DurationMs` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 103 |
| `DurationNs` | `GpuTimeRange` | `double DurationNs` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 101 |
| `DurationUs` | `GpuTimeRange` | `double DurationUs` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 102 |
| `EnableEventSync` | `SyncConfig` | `bool EnableEventSync` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 970 |
| `EnableHdr` | `SwapchainConfigBuilder` | `SwapchainConfigBuilder EnableHdr(bool enable = true)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 140 |
| `EnableHdr` | `SwapchainCreateInfo` | `bool EnableHdr` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 76 |
| `EnableHdrMetadata` | `SwapchainCreateInfo` | `bool EnableHdrMetadata` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 78 |
| `EnableVrr` | `SwapchainConfigBuilder` | `SwapchainConfigBuilder EnableVrr(bool enable = true)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 143 |
| `EnableVrr` | `SwapchainCreateInfo` | `bool EnableVrr` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 77 |
| `EnableVrr` | `VrrManager` | `bool EnableVrr()` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 633 |
| `Enabled` | `BudgetStrategy` | `bool Enabled` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1318 |
| `Enabled` | `CommandBufferLeakDetector` | `bool Enabled` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 663 |
| `End` | `GpuTimeRange` | `GpuTimestamp End` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 100 |
| `EndAndSubmit` | `OneTimeCommand` | `unsafe void EndAndSubmit(Queue queue)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 516 |
| `EndFrame` | `FrameTimeTracker` | `void EndFrame(string label = "Frame")` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 936 |
| `EndFrame` | `VulkanQueryPoolManager` | `void EndFrame()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 745 |
| `EndLabel` | `VulkanDebugMarker` | `void EndLabel(CommandBuffer cmd)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 330 |
| `EndLabels` | `DebugMarkerStats` | `int EndLabels` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 126 |
| `EndQuery` | `OcclusionQueryManager` | `void EndQuery(uint idx)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 497 |
| `EndQueueLabel` | `VulkanDebugMarker` | `void EndQueueLabel(Queue queue)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 369 |
| `EndRange` | `GpuProfiler` | `void EndRange(string name, PipelineStageFlags stage = PipelineStageFlags.BottomOfPipeBit)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 836 |
| `EndRange` | `TimestampQueryManager` | `void EndRange(ref GpuTimeRange range, PipelineStageFlags stage = PipelineStageFlags.BottomOfPipeBit)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 345 |
| `EndRecording` | `CommandPoolWrapper` | `void EndRecording(CommandBuffer cb)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 184 |
| `EndRecording` | `VulkanCommandPoolManager` | `void EndRecording(CommandBuffer cb)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 419 |
| `EndStats` | `PipelineStatsQueryManager` | `void EndStats(uint idx)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 611 |
| `Enqueue` | `BackgroundCompileQueue` | `void Enqueue(PipelineCreateRequest req)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 303 |
| `EntryCount` | `DebugLogger` | `int EntryCount` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 667 |
| `EntryPoint` | `ShaderReflectionInfo` | `string EntryPoint` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 101 |
| `Equals` | `AllocationCreateFlags` | `bool Equals(VulkanAllocation other)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 114 |
| `Equals` | `AllocationCreateFlags` | `override bool Equals(object obj)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 115 |
| `Equals` | `DescriptorPoolHandle` | `bool Equals(DescriptorPoolHandle other)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 304 |
| `Equals` | `DescriptorPoolHandle` | `override bool Equals(object obj)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 305 |
| `Equals` | `PipelineStateKey` | `bool Equals(PipelineStateKey other)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 60 |
| `Equals` | `PipelineStateKey` | `override bool Equals(object obj)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 61 |
| `Equals` | `SyncHandle` | `bool Equals(SyncHandle other)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 63 |
| `Equals` | `SyncHandle` | `override bool Equals(object obj)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 64 |
| `Error` | `PipelineCreateResult` | `string Error` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 109 |
| `ErrorMsg` | `ShaderCompileResult` | `string ErrorMsg` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 81 |
| `EstimatedMoveBytes` | `AllocatorCreateFlags` | `ulong EstimatedMoveBytes` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1282 |
| `EvictUnused` | `VulkanPipelineCache` | `void EvictUnused(long maxIdleFrames)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 790 |
| `ExportReport` | `GpuProfiler` | `string ExportReport()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 902 |
| `Fast` | `AllocationStrategy` | `static AllocationStrategyConfig Fast` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1751 |
| `FetchPendingResults` | `TimestampQueryManager` | `GpuTimestamp[] FetchPendingResults()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 357 |
| `FetchResults` | `OcclusionQueryManager` | `OcclusionResult[] FetchResults()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 503 |
| `FetchResults` | `PipelineStatsQueryManager` | `PipelineStatsResult[] FetchResults()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 617 |
| `FileWatcher` | `VulkanShaderManager` | `ShaderFileWatcher FileWatcher` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 771 |
| `Flags` | `AllocationCreateFlags` | `AllocationCreateFlags Flags` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 125 |
| `Flags` | `BudgetStrategy` | `AllocatorCreateFlags Flags` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1641 |
| `Flush` | `DebugLogger` | `void Flush()` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 650 |
| `Flush` | `VulkanBarrierOptimizer` | `void Flush(CommandBuffer cmd)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 541 |
| `ForPassType` | `DebugColor` | `static DebugColor ForPassType(string passType)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 54 |
| `Format` | `VertexInputAttribute` | `Format Format` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 128 |
| `FragmentShaderInvocations` | `PipelineStatsResult` | `ulong FragmentShaderInvocations` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 129 |
| `Fragmentation` | `AllocationCreateFlags` | `float Fragmentation` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 99 |
| `Fragmentation` | `AllocationStrategy` | `float Fragmentation` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1997 |
| `FragmentationRatio` | `AllocatorCreateFlags` | `float FragmentationRatio` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1280 |
| `Frame` | `CommandBufferLeakDetector` | `long Frame` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 658 |
| `FrameAllocationTracker` | `AllocationStrategy` | `FrameAllocationTracker(VulkanMemoryAllocator allocator)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1933 |
| `FrameIndex` | `AllocationStrategy` | `long FrameIndex` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1993 |
| `FrameIndex` | `DescriptorAllocationHistory` | `long FrameIndex` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1618 |
| `FrameIndex` | `GpuTimestamp` | `long FrameIndex` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 93 |
| `FramePacingController` | `FramePacingController` | `FramePacingController(VulkanSwapchainManager swapchain)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 678 |
| `FrameTimeTracker` | `FrameTimeTracker` | `FrameTimeTracker(VulkanQueryPoolManager poolMgr)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 926 |
| `FramesInFlight` | `DescriptorAllocationConfig` | `int FramesInFlight` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1852 |
| `FramesInFlight` | `FrameFenceManager` | `int FramesInFlight` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 398 |
| `FramesInFlight` | `SyncConfig` | `int FramesInFlight` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 967 |
| `FramesInFlight` | `SyncManagerStats` | `int FramesInFlight` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 78 |
| `Free` | `AllocationStrategy` | `void Free(VulkanAllocation alloc)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1893 |
| `Free` | `AllocationStrategy` | `void Free(ref RHIAllocationHandle handle)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2046 |
| `Free` | `CommandPoolWrapper` | `void Free(CommandBuffer cb, CommandBufferLevelExt level = CommandBufferLevelExt.Primary)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 151 |
| `Free` | `IAllocatorCallbacks` | `void Free(ulong handle)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2398 |
| `Free` | `MemoryBlock` | `bool Free(ulong offset, ulong size)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 248 |
| `Free` | `MemoryTypePool` | `void Free(int blockId, ulong offset, ulong size)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 539 |
| `Free` | `ThreadCommandPools` | `void Free(CommandBuffer cb, CommandPoolType type, CommandBufferLevelExt level = CommandBufferLevelExt.Primary)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 330 |
| `Free` | `VulkanCommandPoolManager` | `void Free(CommandBuffer cb, CommandPoolType type = CommandPoolType.Graphics,` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 405 |
| `Free` | `VulkanMemoryAllocator` | `void Free(VulkanAllocation allocation)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 848 |
| `FreeCount` | `BindlessDescriptorManager` | `int FreeCount` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 819 |
| `FreeCount` | `CommandPoolWrapper` | `int FreeCount` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 95 |
| `FreeCount` | `FencePool` | `int FreeCount` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 106 |
| `FreeCount` | `IAllocatorCallbacks` | `int FreeCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2266 |
| `FreeCount` | `QueryPool` | `int FreeCount` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 178 |
| `FreeCount` | `SemaphorePool` | `int FreeCount` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 265 |
| `FreePersistentSet` | `RHIDescriptorAllocator` | `void FreePersistentSet(ulong hash, DescriptorSet set)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1598 |
| `FreePersistentSet` | `VulkanDescriptorPoolManager` | `void FreePersistentSet(ulong layoutHash, DescriptorSet set)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1224 |
| `FreeRange` | `MemoryBlock` | `FreeRange(ulong offset, ulong size)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 375 |
| `FreeSet` | `DescriptorPool` | `bool FreeSet(DescriptorSet set)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 261 |
| `FromCache` | `PipelineCreateResult` | `bool FromCache` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 105 |
| `Full` | `GlobalBarriers` | `static MemoryBarrierRequest Full()` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 683 |
| `GenerateDefines` | `ShaderMacros` | `string GenerateDefines()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1118 |
| `GeometryShaderInvocations` | `PipelineStatsResult` | `ulong GeometryShaderInvocations` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 125 |
| `GeometryShaderPrimitives` | `PipelineStatsResult` | `ulong GeometryShaderPrimitives` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 126 |
| `GetAllRangeNames` | `GpuProfiler` | `string[] GetAllRangeNames()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 891 |
| `GetAllocationInfo` | `VulkanMemoryAllocator` | `void GetAllocationInfo(VulkanAllocation allocation,` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 944 |
| `GetCacheSize` | `SpirvDiskCache` | `long GetCacheSize()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 456 |
| `GetCapabilities` | `SurfaceCapabilitiesQuery` | `SurfaceCapabilitiesKHR GetCapabilities(SurfaceKHR surface)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 225 |
| `GetCompletedRanges` | `GpuProfiler` | `GpuTimeRange[] GetCompletedRanges()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 848 |
| `GetCurrentFence` | `FrameFenceManager` | `Fence GetCurrentFence()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 412 |
| `GetCurrentFps` | `FramePacingController` | `float GetCurrentFps()` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 703 |
| `GetCurrentFrameFence` | `VulkanSyncManager` | `Fence GetCurrentFrameFence()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 614 |
| `GetCurrentImage` | `VulkanSwapchainManager` | `SwapchainImage GetCurrentImage()` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 584 |
| `GetCurrentImageAvailable` | `SwapchainSemaphoreManager` | `Semaphore GetCurrentImageAvailable()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 478 |
| `GetCurrentRenderFinished` | `SwapchainSemaphoreManager` | `Semaphore GetCurrentRenderFinished()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 479 |
| `GetDefragCandidates` | `AllocatorCreateFlags` | `int[] GetDefragCandidates(float threshold = 0.5f)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1264 |
| `GetDeviceMemoryByBlockId` | `MemoryTypePool` | `DeviceMemory GetDeviceMemoryByBlockId(int blockId)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 638 |
| `GetFormats` | `SurfaceCapabilitiesQuery` | `SurfaceFormatKHR[] GetFormats(SurfaceKHR surface)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 233 |
| `GetFrame` | `AllocationStrategy` | `FrameAllocStats? GetFrame(long frameIndex)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1976 |
| `GetFrame` | `FrameDescriptorTracker` | `(int alloc, int free) GetFrame(long frame)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1981 |
| `GetFrameStats` | `VulkanDescriptorPoolManager` | `DescriptorPoolStats[] GetFrameStats()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1267 |
| `GetFrameTimestamps` | `VulkanQueryPoolManager` | `GpuTimestamp[] GetFrameTimestamps(long frameIndex)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 765 |
| `GetHashCode` | `AllocationCreateFlags` | `override int GetHashCode()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 116 |
| `GetHashCode` | `DescriptorPoolHandle` | `override int GetHashCode()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 306 |
| `GetHashCode` | `PipelineStateKey` | `override int GetHashCode()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 62 |
| `GetHashCode` | `SyncHandle` | `override int GetHashCode()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 65 |
| `GetHistory` | `AllocationStrategy` | `AllocatorStats[] GetHistory()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2112 |
| `GetHistory` | `BarrierOptimizerMonitor` | `BarrierOptimizerStats[] GetHistory()` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 748 |
| `GetHistory` | `CommandPoolMonitor` | `CommandPoolStats[] GetHistory()` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 745 |
| `GetHistory` | `DescriptorPoolMonitor` | `DescriptorPoolStats[] GetHistory()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1701 |
| `GetHistory` | `PipelineCacheMonitor` | `PipelineCacheStats[] GetHistory()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1246 |
| `GetHistory` | `QueryPoolMonitor` | `QueryPoolStats[] GetHistory()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 1005 |
| `GetHistory` | `SyncMonitor` | `SyncManagerStats[] GetHistory()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1008 |
| `GetImageAvailable` | `SwapchainSemaphoreManager` | `Semaphore GetImageAvailable(int frameIndex)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 475 |
| `GetImageAvailableSemaphore` | `VulkanSyncManager` | `Semaphore GetImageAvailableSemaphore()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 640 |
| `GetImageAvailableSemaphore` | `VulkanSyncManager` | `Semaphore GetImageAvailableSemaphore(int frame)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 648 |
| `GetIndex` | `BindlessDescriptorManager` | `uint? GetIndex(ulong resourceId)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1001 |
| `GetInfo` | `IAllocatorCallbacks` | `static string GetInfo()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2299 |
| `GetModule` | `VulkanShaderManager` | `ShaderModule GetModule(string path)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 862 |
| `GetOrCreate` | `DescriptorSetLayoutCache` | `DescriptorSetLayout GetOrCreate(DescriptorSetLayoutBinding[] bindings,` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1054 |
| `GetOrCreate` | `PipelineLayoutCache` | `PipelineLayout GetOrCreate(DescriptorSetLayout[] setLayouts,` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1400 |
| `GetOrCreate` | `ShaderModuleCache` | `ShaderModule GetOrCreate(byte[] spirv)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1324 |
| `GetOrCreate` | `ShaderModuleManager` | `ShaderModule GetOrCreate(byte[] spirv, string debugName = null)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 491 |
| `GetOrCreate` | `VulkanComputePipelineCache` | `Pipeline GetOrCreate(ref ComputePipelineCreateInfo ci)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 900 |
| `GetOrCreate` | `VulkanPipelineCache` | `PipelineCreateResult GetOrCreate(ref GraphicsPipelineCreateInfo ci, string debugName = null)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 536 |
| `GetOrCreateBindless` | `VulkanDescriptorPoolManager` | `BindlessDescriptorManager GetOrCreateBindless(DescriptorType type, uint maxCount, uint binding)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1240 |
| `GetPerTypeStats` | `VulkanMemoryAllocator` | `BlockStats[] GetPerTypeStats()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1008 |
| `GetPersistentStats` | `VulkanDescriptorPoolManager` | `DescriptorPoolStats GetPersistentStats()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1276 |
| `GetPipeline` | `VulkanPipelineCache` | `Pipeline GetPipeline(PipelineStateKey key)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 666 |
| `GetPipelineWithFallback` | `VulkanPipelineCache` | `Pipeline GetPipelineWithFallback(PipelineStateKey key, Pipeline fallback)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 684 |
| `GetPool` | `ThreadCommandPools` | `CommandPoolWrapper GetPool(CommandPoolType type)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 260 |
| `GetPresentModes` | `SurfaceCapabilitiesQuery` | `PresentModeKHR[] GetPresentModes(SurfaceKHR surface)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 244 |
| `GetRangeStats` | `GpuProfiler` | `(double avg, double max, double min, int count) GetRangeStats(string name)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 873 |
| `GetRecentFrames` | `AllocationStrategy` | `FrameAllocStats[] GetRecentFrames(int count)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1965 |
| `GetRecentTimestamps` | `VulkanQueryPoolManager` | `GpuTimestamp[][] GetRecentTimestamps(int count)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 774 |
| `GetRenderFinished` | `SwapchainSemaphoreManager` | `Semaphore GetRenderFinished(int frameIndex)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 476 |
| `GetRenderFinishedSemaphore` | `VulkanSyncManager` | `Semaphore GetRenderFinishedSemaphore()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 644 |
| `GetRenderFinishedSemaphore` | `VulkanSyncManager` | `Semaphore GetRenderFinishedSemaphore(int frame)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 652 |
| `GetResults` | `QueryPool` | `Result GetResults(uint index, uint count, ulong[] outData,` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 234 |
| `GetStats` | `AllocationStrategy` | `AllocatorStats GetStats()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1908 |
| `GetStats` | `DescriptorPoolGroup` | `DescriptorPoolStats GetStats()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 558 |
| `GetStats` | `FrameTimeTracker` | `(double avg, double max, double min, double p99) GetStats()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 950 |
| `GetStats` | `VulkanBarrierOptimizer` | `BarrierOptimizerStats GetStats()` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 553 |
| `GetStats` | `VulkanCommandPoolManager` | `CommandPoolStats GetStats()` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 461 |
| `GetStats` | `VulkanComputePipelineCache` | `(int hits, int misses) GetStats()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 939 |
| `GetStats` | `VulkanDebugMarker` | `DebugMarkerStats GetStats()` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 434 |
| `GetStats` | `VulkanDescriptorPoolManager` | `DescriptorPoolStats GetStats()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1259 |
| `GetStats` | `VulkanMemoryAllocator` | `AllocatorStats GetStats()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 980 |
| `GetStats` | `VulkanPipelineCache` | `PipelineCacheStats GetStats()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 853 |
| `GetStats` | `VulkanQueryPoolManager` | `QueryPoolStats GetStats()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 788 |
| `GetStats` | `VulkanShaderManager` | `ShaderManagerStats GetStats()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 901 |
| `GetStats` | `VulkanSwapchainManager` | `SwapchainStats GetStats()` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 592 |
| `GetStats` | `VulkanSyncManager` | `SyncManagerStats GetStats()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 742 |
| `GlslIncludeProcessor` | `GlslIncludeProcessor` | `GlslIncludeProcessor(string includeDir)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1026 |
| `GpuProfiler` | `GpuProfiler` | `GpuProfiler(VulkanQueryPoolManager poolMgr)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 823 |
| `GraphicsPipelineStateBuilder` | `GraphicsPipelineStateBuilder` | `GraphicsPipelineStateBuilder()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 976 |
| `Gray` | `DebugColor` | `static DebugColor Gray` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 49 |
| `Green` | `DebugColor` | `static DebugColor Green` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 43 |
| `GreenPrimaryY` | `HdrMetadata` | `float GreenPrimaryX, GreenPrimaryY` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 164 |
| `Handle` | `AllocationCreateFlags` | `readonly ulong Handle` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 106 |
| `Handle` | `BudgetStrategy` | `VulkanAllocation Handle` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1384 |
| `Handle` | `CommandPoolWrapper` | `Silk.NET.Vulkan.CommandPool Handle` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 91 |
| `Handle` | `DefaultDebugMessageHandler` | `void Handle(DebugMessageSeverity severity, DebugMessageType type, string message)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 547 |
| `Handle` | `DescriptorPool` | `DescriptorPoolHandle Handle` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 176 |
| `Handle` | `MemoryTypePool` | `VulkanAllocation Handle` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 688 |
| `Handle` | `QueryPool` | `Silk.NET.Vulkan.QueryPool Handle` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 174 |
| `HasTimelineSemaphore` | `VulkanSyncManager` | `bool HasTimelineSemaphore` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 593 |
| `Hash` | `PipelineStateKey` | `readonly ulong Hash` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 58 |
| `Height` | `SwapchainCreateInfo` | `uint Height` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 71 |
| `Height` | `VulkanSwapchainManager` | `uint Height` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 361 |
| `HitRate` | `PipelineCacheStats` | `float HitRate` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 79 |
| `HitRate` | `ShaderManagerStats` | `float HitRate` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 153 |
| `HostToDevice` | `BarrierHelper` | `static MemoryBarrier HostToDevice()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 768 |
| `HostToDevice` | `GlobalBarriers` | `static MemoryBarrierRequest HostToDevice()` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 693 |
| `Image` | `ImageBarrierRequest` | `Image Image` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 65 |
| `Image` | `SwapchainImage` | `Image Image` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 103 |
| `ImageCount` | `VulkanSwapchainManager` | `uint ImageCount` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 353 |
| `ImageFormat` | `SwapchainCreateInfo` | `Format ImageFormat` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 73 |
| `ImageFormat` | `VulkanSwapchainManager` | `Format ImageFormat` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 358 |
| `ImageStateCount` | `ResourceStateTracker` | `int ImageStateCount` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 234 |
| `ImageUsage` | `SwapchainCreateInfo` | `ImageUsageFlags ImageUsage` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 81 |
| `Images` | `VulkanSwapchainManager` | `SwapchainImage[] Images` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 351 |
| `InUseCount` | `CommandPoolWrapper` | `int InUseCount` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 94 |
| `InUseCount` | `FencePool` | `int InUseCount` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 105 |
| `InUseCount` | `SemaphorePool` | `int InUseCount` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 264 |
| `Index` | `SwapchainImage` | `uint Index` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 105 |
| `IndexBuffer` | `BudgetStrategy` | `const ulong IndexBuffer = 1` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1704 |
| `InitFramesInFlight` | `VulkanSyncManager` | `void InitFramesInFlight(int framesInFlight)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 606 |
| `InlineUniformBlockWriter` | `InlineUniformBlockWriter` | `InlineUniformBlockWriter(Vk vk, Device device, DescriptorSet set,` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1784 |
| `InputAssemblyPrimitives` | `PipelineStatsResult` | `ulong InputAssemblyPrimitives` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 123 |
| `InputAssemblyVertices` | `PipelineStatsResult` | `ulong InputAssemblyVertices` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 122 |
| `InsertLabel` | `VulkanDebugMarker` | `void InsertLabel(CommandBuffer cmd, string name, DebugColor? color = null)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 338 |
| `InsertLabels` | `DebugMarkerStats` | `int InsertLabels` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 127 |
| `Invalidate` | `VulkanPipelineCache` | `void Invalidate(PipelineStateKey key)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 816 |
| `Invalidate` | `VulkanShaderManager` | `void Invalidate(string path)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 881 |
| `InvalidateAll` | `VulkanShaderManager` | `void InvalidateAll()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 891 |
| `InvalidateByShaderModule` | `VulkanPipelineCache` | `void InvalidateByShaderModule(ShaderModule module)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 832 |
| `IsBindless` | `DescriptorBindingInfo` | `bool IsBindless` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 121 |
| `IsBound` | `BindlessDescriptorManager` | `bool IsBound(ulong resourceId)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 995 |
| `IsCompiling` | `PipelineCacheEntry` | `bool IsCompiling` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 255 |
| `IsDedicated` | `MemoryTypePool` | `bool IsDedicated` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 697 |
| `IsDeviceLocal` | `BudgetStrategy` | `static bool IsDeviceLocal(MemoryPropertyFlags flags)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1673 |
| `IsEmpty` | `MemoryBlock` | `bool IsEmpty` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 171 |
| `IsEnabled` | `VulkanDebugMarker` | `bool IsEnabled` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 247 |
| `IsFenceSignaled` | `VulkanSyncManager` | `bool IsFenceSignaled(Fence fence)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 698 |
| `IsFull` | `DescriptorPool` | `bool IsFull` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 179 |
| `IsHostCached` | `BudgetStrategy` | `static bool IsHostCached(MemoryPropertyFlags flags)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1670 |
| `IsHostCoherent` | `BudgetStrategy` | `static bool IsHostCoherent(MemoryPropertyFlags flags)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1667 |
| `IsHostVisible` | `BudgetStrategy` | `static bool IsHostVisible(MemoryPropertyFlags flags)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1664 |
| `IsInitialized` | `ResourceState` | `bool IsInitialized` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 45 |
| `IsInvalid` | `AllocationCreateFlags` | `bool IsInvalid` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 109 |
| `IsInvalid` | `SyncHandle` | `bool IsInvalid` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 58 |
| `IsLazilyAllocated` | `BudgetStrategy` | `static bool IsLazilyAllocated(MemoryPropertyFlags flags)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1676 |
| `IsMapped` | `MemoryBlock` | `bool IsMapped` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 173 |
| `IsReady` | `VulkanPipelineCache` | `bool IsReady(PipelineStateKey key)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 653 |
| `IsSet` | `VulkanEventManager` | `bool IsSet(Event ev)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 929 |
| `IsSignaled` | `FencePool` | `bool IsSignaled(Fence fence)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 227 |
| `IsValid` | `AllocationCreateFlags` | `bool IsValid` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 108 |
| `IsValid` | `AllocationStrategy` | `bool IsValid` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2018 |
| `IsValid` | `DescriptorPoolHandle` | `bool IsValid` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 303 |
| `IsValid` | `SyncHandle` | `bool IsValid` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 57 |
| `IsValid` | `VulkanSwapchainManager` | `bool IsValid` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 355 |
| `IsVrrEnabled` | `VrrManager` | `bool IsVrrEnabled` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 624 |
| `Key` | `PipelineCacheEntry` | `PipelineStateKey Key` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 247 |
| `Key` | `PipelineCreateRequest` | `PipelineStateKey Key` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 91 |
| `Key` | `PipelineCreateResult` | `PipelineStateKey Key` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 104 |
| `KindCompute` | `ShadercNative` | `const int KindCompute = 2` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 209 |
| `KindFragment` | `ShadercNative` | `const int KindFragment = 1` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 208 |
| `KindGeometry` | `ShadercNative` | `const int KindGeometry = 3` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 210 |
| `KindTessControl` | `ShadercNative` | `const int KindTessControl = 4` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 211 |
| `KindTessEvaluation` | `ShadercNative` | `const int KindTessEvaluation = 5` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 212 |
| `KindVertex` | `ShadercNative` | `const int KindVertex = 0` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 207 |
| `Label` | `GpuTimeRange` | `string Label` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 104 |
| `Label` | `GpuTimestamp` | `string Label` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 91 |
| `LastAccess` | `ResourceState` | `AccessFlags LastAccess` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 42 |
| `LastAllocatedSize` | `IAllocatorCallbacks` | `ulong LastAllocatedSize` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2270 |
| `LastStage` | `ResourceState` | `PipelineStageFlags LastStage` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 43 |
| `LastUsedFrame` | `PipelineCacheEntry` | `long LastUsedFrame` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 253 |
| `Layout` | `BindlessDescriptorManager` | `DescriptorSetLayout Layout` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 816 |
| `Layout` | `PipelineCacheEntry` | `PipelineLayout Layout` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 249 |
| `Layout` | `PipelineCreateRequest` | `PipelineLayout Layout` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 93 |
| `Layout` | `ResourceState` | `ImageLayout Layout` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 41 |
| `LayoutCache` | `VulkanDescriptorPoolManager` | `DescriptorSetLayoutCache LayoutCache` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1171 |
| `LayoutHash` | `DescriptorAllocationHistory` | `ulong LayoutHash` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1617 |
| `LeakCount` | `BudgetStrategy` | `int LeakCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1377 |
| `LegacyAllocator` | `IAllocatorCallbacks` | `LegacyAllocator(VulkanMemoryAllocator inner)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2389 |
| `LoadFromDisk` | `DiskPipelineCache` | `bool LoadFromDisk()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 382 |
| `Location` | `VertexInputAttribute` | `uint Location` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 127 |
| `Log` | `DebugLogger` | `void Log(DebugMessageSeverity severity, DebugMessageType type, string message)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 640 |
| `LogAllocate` | `AllocLogLevel` | `void LogAllocate(VulkanAllocation alloc, ulong size, string name)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2150 |
| `LogError` | `AllocLogLevel` | `void LogError(string msg)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2177 |
| `LogFree` | `AllocLogLevel` | `void LogFree(VulkanAllocation alloc)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2159 |
| `LogWarning` | `AllocLogLevel` | `void LogWarning(string msg)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2168 |
| `Magenta` | `DebugColor` | `static DebugColor Magenta` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 47 |
| `Major` | `IAllocatorCallbacks` | `const int Major = 1` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2294 |
| `Manager` | `CommandPoolVersion` | `const string Description = "YamaEngine Vulkan Command Pool Manager (thread-local, per-frame reset)"` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 764 |
| `Manager` | `DescriptorPoolVersion` | `const string Description = "YamaEngine Vulkan Descriptor Pool Manager (bindless-ready)"` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1720 |
| `Manager` | `QueryPoolVersion` | `const string Description = "YamaEngine Vulkan Query Pool Manager (timestamp/occlusion/pipeline stats)"` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 1043 |
| `Manager` | `ShaderManagerVersion` | `const string Description = "YamaEngine Vulkan Shader Manager (shaderc + SPIR-V cache + reflection)"` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1139 |
| `Manager` | `SwapchainVersion` | `const string Description = "YamaEngine Vulkan Swapchain Manager (HDR/VRR/frame pacing)"` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 718 |
| `Manager` | `SyncManagerVersion` | `const string Description = "YamaEngine Vulkan Sync Manager (fence/semaphore/event/timeline)"` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1081 |
| `Map` | `AllocationStrategy` | `void* Map(VulkanAllocation alloc)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1898 |
| `Map` | `AllocationStrategy` | `void* Map(RHIAllocationHandle handle)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2053 |
| `Map` | `VulkanMemoryAllocator` | `void* Map(VulkanAllocation allocation)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 898 |
| `MapBlockPersistent` | `MemoryTypePool` | `void* MapBlockPersistent(int blockIdx)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 607 |
| `MapDedicated` | `MemoryTypePool` | `void* MapDedicated(int idx, ulong offset, ulong size)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 583 |
| `MapPersistent` | `MemoryBlock` | `void* MapPersistent()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 280 |
| `Marker` | `DebugMarkerVersion` | `const string Description = "YamaEngine Vulkan Debug Marker (VK_EXT_debug_utils)"` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 680 |
| `MaxAllocationCount` | `BudgetStrategy` | `int MaxAllocationCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1643 |
| `MaxBlockCountPerType` | `AllocationStrategy` | `int MaxBlockCountPerType` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1745 |
| `MaxCLL` | `HdrMetadata` | `float MaxContentLightLevel;       // MaxCLL` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 170 |
| `MaxCount` | `BindlessDescriptorManager` | `uint MaxCount` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 817 |
| `MaxFALL` | `HdrMetadata` | `float MaxFrameAverageLightLevel;  // MaxFALL` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 171 |
| `MaxPerType` | `DescriptorPoolQuota` | `Dictionary<DescriptorType, uint> MaxPerType` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 70 |
| `MaxRecycledPerLayout` | `DescriptorAllocationConfig` | `int MaxRecycledPerLayout` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1853 |
| `MaxSets` | `DescriptorPool` | `uint MaxSets` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 177 |
| `MaxSets` | `DescriptorPoolQuota` | `uint MaxSets` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 72 |
| `Memory` | `MemoryTypePool` | `readonly DeviceMemory Memory` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 672 |
| `MemoryBlock` | `MemoryBlock` | `MemoryBlock(Vk vk, Device device, int memoryTypeIndex, DeviceMemory memory,` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 175 |
| `MemoryDefragmenter` | `AllocatorCreateFlags` | `MemoryDefragmenter(VulkanMemoryAllocator allocator)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1246 |
| `MemoryHeapCount` | `VulkanMemoryAllocator` | `int MemoryHeapCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 736 |
| `MemoryPoolMonitor` | `AllocationStrategy` | `MemoryPoolMonitor(VulkanMemoryAllocator allocator, TimeSpan? interval = null)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2083 |
| `MemoryPoolPreheater` | `AllocationStrategy` | `MemoryPoolPreheater(VulkanMemoryAllocator allocator)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1779 |
| `MemoryTypeCount` | `VulkanMemoryAllocator` | `int MemoryTypeCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 735 |
| `MemoryTypeIndex` | `AllocationCreateFlags` | `int MemoryTypeIndex` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 94 |
| `MemoryTypeIndex` | `AllocationCreateFlags` | `uint MemoryTypeIndex` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 132 |
| `MemoryTypeIndex` | `MemoryBlock` | `int MemoryTypeIndex` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 167 |
| `MemoryTypeIndex` | `MemoryTypePool` | `int MemoryTypeIndex` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 410 |
| `MemoryTypeIndex` | `MemoryTypePool` | `int MemoryTypeIndex` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 689 |
| `MemoryTypePool` | `MemoryTypePool` | `MemoryTypePool(Vk vk, Device device, int memoryTypeIndex,` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 416 |
| `MergeAdjacentFreeRanges` | `AllocationStrategy` | `bool MergeAdjacentFreeRanges` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1746 |
| `MergeCacheData` | `DiskPipelineCache` | `void MergeCacheData(PipelineCache[] others)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 463 |
| `MergeRate` | `BarrierOptimizerStats` | `float MergeRate` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 95 |
| `MergedBarriers` | `BarrierOptimizerStats` | `int MergedBarriers` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 90 |
| `MessagesReceived` | `DebugMarkerStats` | `int MessagesReceived` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 128 |
| `Minor` | `IAllocatorCallbacks` | `const int Minor = 0` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2295 |
| `ModuleManager` | `VulkanShaderManager` | `ShaderModuleManager ModuleManager` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 770 |
| `Modules` | `ShaderProgram` | `IReadOnlyList<ShaderModule> Modules` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 957 |
| `ModulesActive` | `ShaderManagerStats` | `int ModulesActive` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 150 |
| `ModulesCreated` | `ShaderManagerStats` | `int ModulesCreated` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 149 |
| `Name` | `AllocationCreateFlags` | `string Name` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 137 |
| `Name` | `BudgetStrategy` | `string Name` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1385 |
| `Name` | `DescriptorBindingInfo` | `string Name` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 120 |
| `Name` | `MemoryTypePool` | `string Name` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 695 |
| `Name` | `ShaderProgram` | `string Name` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 955 |
| `Name` | `ShaderResource` | `string Name` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 135 |
| `Name` | `VertexInputAttribute` | `string Name` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 129 |
| `NameBuffer` | `VulkanDebugMarker` | `void NameBuffer(Buffer buf, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 396 |
| `NameBuffers` | `DebugNamingHelper` | `static void NameBuffers(VulkanDebugMarker marker, Buffer[] buffers, string prefix)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 605 |
| `NameCommandBuffer` | `VulkanDebugMarker` | `void NameCommandBuffer(CommandBuffer cb, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 416 |
| `NameDescriptorSet` | `VulkanDebugMarker` | `void NameDescriptorSet(DescriptorSet s, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 408 |
| `NameDescriptorSetLayout` | `VulkanDebugMarker` | `void NameDescriptorSetLayout(DescriptorSetLayout s, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 410 |
| `NameDeviceMemory` | `VulkanDebugMarker` | `void NameDeviceMemory(ulong handle, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 422 |
| `NameFence` | `VulkanDebugMarker` | `void NameFence(Fence f, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 420 |
| `NameFramebuffer` | `VulkanDebugMarker` | `void NameFramebuffer(Framebuffer fb, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 414 |
| `NameImage` | `VulkanDebugMarker` | `void NameImage(Image img, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 398 |
| `NameImageView` | `VulkanDebugMarker` | `void NameImageView(ImageView view, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 400 |
| `NameImages` | `DebugNamingHelper` | `static void NameImages(VulkanDebugMarker marker, Image[] images, string prefix)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 613 |
| `NamePipeline` | `VulkanDebugMarker` | `void NamePipeline(Pipeline p, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 404 |
| `NamePipelineLayout` | `VulkanDebugMarker` | `void NamePipelineLayout(PipelineLayout p, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 406 |
| `NameRenderPass` | `VulkanDebugMarker` | `void NameRenderPass(RenderPass rp, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 412 |
| `NameSampler` | `VulkanDebugMarker` | `void NameSampler(Sampler s, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 402 |
| `NameSemaphore` | `VulkanDebugMarker` | `void NameSemaphore(Semaphore s, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 418 |
| `NameShaderModule` | `VulkanDebugMarker` | `void NameShaderModule(ShaderModule m, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 424 |
| `NameSwapchainImages` | `DebugNamingHelper` | `static void NameSwapchainImages(VulkanDebugMarker marker, SwapchainImage[] images, string prefix = "Swapchain")` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 594 |
| `NamedObjectCount` | `VulkanDebugMarker` | `int NamedObjectCount` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 428 |
| `Nanoseconds` | `GpuTimestamp` | `double Nanoseconds` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 89 |
| `Native` | `DescriptorPoolHandle` | `readonly ulong Native` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 301 |
| `Native` | `SyncHandle` | `readonly ulong Native` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 55 |
| `NeedsBufferBarrier` | `ResourceStateTracker` | `bool NeedsBufferBarrier(Buffer buf, AccessFlags targetAccess,` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 202 |
| `NeedsImageBarrier` | `ResourceStateTracker` | `bool NeedsImageBarrier(Image img, ImageLayout targetLayout,` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 163 |
| `NeedsRecreate` | `VulkanSwapchainManager` | `bool NeedsRecreate` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 354 |
| `NewLayout` | `ImageBarrierRequest` | `ImageLayout NewLayout` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 68 |
| `Null` | `AllocationCreateFlags` | `static VulkanAllocation Null` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 110 |
| `Null` | `AllocationStrategy` | `static RHIAllocationHandle Null` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2019 |
| `Null` | `SyncHandle` | `static SyncHandle Null` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 59 |
| `ObjectNamesSet` | `DebugMarkerStats` | `int ObjectNamesSet` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 124 |
| `Occlusion` | `VulkanQueryPoolManager` | `OcclusionQueryManager Occlusion` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 741 |
| `OcclusionQueryCount` | `QueryPoolStats` | `int OcclusionQueryCount` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 144 |
| `OcclusionQueryManager` | `OcclusionQueryManager` | `OcclusionQueryManager(Vk vk, Device device, CommandBuffer cmd,` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 467 |
| `Offset` | `BufferBarrierRequest` | `ulong Offset` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 52 |
| `Offset` | `MemoryBlock` | `readonly ulong Offset` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 373 |
| `Offset` | `MemoryBlock` | `readonly ulong Offset` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 380 |
| `Offset` | `MemoryTypePool` | `readonly ulong Offset` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 674 |
| `Offset` | `MemoryTypePool` | `ulong Offset` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 691 |
| `OldLayout` | `ImageBarrierRequest` | `ImageLayout OldLayout` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 67 |
| `OnAllocate` | `IAllocatorCallbacks` | `void OnAllocate(VulkanAllocation alloc, ulong size, int memTypeIndex)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2255 |
| `OnAllocate` | `IAllocatorCallbacks` | `void OnAllocate(VulkanAllocation alloc, ulong size, int memTypeIndex)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2272 |
| `OnBlockCreated` | `IAllocatorCallbacks` | `void OnBlockCreated(int memTypeIndex, ulong blockSize)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2257 |
| `OnBlockCreated` | `IAllocatorCallbacks` | `void OnBlockCreated(int memTypeIndex, ulong blockSize)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2276 |
| `OnBlockDestroyed` | `IAllocatorCallbacks` | `void OnBlockDestroyed(int memTypeIndex, ulong blockSize)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2258 |
| `OnBlockDestroyed` | `IAllocatorCallbacks` | `void OnBlockDestroyed(int memTypeIndex, ulong blockSize)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2277 |
| `OnBudgetExceeded` | `IAllocatorCallbacks` | `void OnBudgetExceeded(int heapIndex)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2259 |
| `OnBudgetExceeded` | `IAllocatorCallbacks` | `void OnBudgetExceeded(int heapIndex)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2278 |
| `OnCompileRequested` | `BackgroundCompileQueue` | `event Action<PipelineCreateRequest> OnCompileRequested` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 337 |
| `OnFrameBegin` | `TimestampQueryManager` | `void OnFrameBegin(long frameIndex)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 424 |
| `OnFrameBegin` | `VulkanBarrierOptimizer` | `void OnFrameBegin()` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 547 |
| `OnFrameBegin` | `VulkanCommandPoolManager` | `void OnFrameBegin(long frameIndex)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 431 |
| `OnFrameEnd` | `RHIDescriptorAllocator` | `void OnFrameEnd(int frameIndex)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1599 |
| `OnFrameEnd` | `VulkanDescriptorPoolManager` | `void OnFrameEnd(int frameIndex)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1231 |
| `OnFrameSubmitted` | `FrameFenceManager` | `void OnFrameSubmitted()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 430 |
| `OnFrameSubmitted` | `VulkanSyncManager` | `void OnFrameSubmitted()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 633 |
| `OnFree` | `IAllocatorCallbacks` | `void OnFree(VulkanAllocation alloc)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2256 |
| `OnFree` | `IAllocatorCallbacks` | `void OnFree(VulkanAllocation alloc)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2275 |
| `OnShaderChanged` | `ShaderFileWatcher` | `event Action<string> OnShaderChanged` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 690 |
| `OnStatsUpdated` | `AllocationStrategy` | `event Action<AllocatorStats> OnStatsUpdated` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2081 |
| `OnStatsUpdated` | `BarrierOptimizerMonitor` | `event Action<BarrierOptimizerStats> OnStatsUpdated` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 726 |
| `OnStatsUpdated` | `CommandPoolMonitor` | `event Action<CommandPoolStats> OnStatsUpdated` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 723 |
| `OnStatsUpdated` | `DescriptorPoolMonitor` | `event Action<DescriptorPoolStats> OnStatsUpdated` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1679 |
| `OnStatsUpdated` | `PipelineCacheMonitor` | `event Action<PipelineCacheStats> OnStatsUpdated` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1224 |
| `OnStatsUpdated` | `QueryPoolMonitor` | `event Action<QueryPoolStats> OnStatsUpdated` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 983 |
| `OnStatsUpdated` | `SyncMonitor` | `event Action<SyncManagerStats> OnStatsUpdated` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 986 |
| `OptNone` | `ShadercNative` | `const int OptNone = 0` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 215 |
| `OptPerformance` | `ShadercNative` | `const int OptPerformance = 2` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 217 |
| `OptSize` | `ShadercNative` | `const int OptSize = 1` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 216 |
| `Optimizer` | `BarrierOptimizerVersion` | `const string Description = "YamaEngine Vulkan Barrier Optimizer (state tracking + batch merge)"` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 767 |
| `Orange` | `DebugColor` | `static DebugColor Orange` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 50 |
| `ParseBindingsFromGlsl` | `SpirvReflector` | `static List<DescriptorBindingInfo> ParseBindingsFromGlsl(string source, ShaderStageExt stage)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 608 |
| `Passed` | `OcclusionResult` | `bool Passed` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 115 |
| `Patch` | `IAllocatorCallbacks` | `const int Patch = 0` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2296 |
| `PeakAllocatedBytes` | `AllocationCreateFlags` | `ulong PeakAllocatedBytes` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 80 |
| `PendingCount` | `BarrierBatcher` | `int PendingCount` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 377 |
| `PendingCount` | `TimestampQueryManager` | `int PendingCount` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 279 |
| `PendingResults` | `QueryPoolStats` | `int PendingResults` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 148 |
| `PerTypeStats` | `AllocationStrategy` | `BlockStats[] PerTypeStats` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1860 |
| `PerformanceWarnings` | `DebugMarkerStats` | `int PerformanceWarnings` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 131 |
| `PhysicalDevice` | `BudgetStrategy` | `PhysicalDevice PhysicalDevice` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1639 |
| `Pipeline` | `PipelineCacheEntry` | `Pipeline Pipeline` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 248 |
| `Pipeline` | `PipelineCreateResult` | `Pipeline Pipeline` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 103 |
| `PipelineBarrier` | `CommandRecordingHelper` | `static void PipelineBarrier(CommandBuffer cmd, PipelineStageFlags srcStage,` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 552 |
| `PipelineCacheMonitor` | `PipelineCacheMonitor` | `PipelineCacheMonitor(VulkanPipelineCache cache, TimeSpan? interval = null)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1226 |
| `PipelineLayoutCache` | `PipelineLayoutCache` | `PipelineLayoutCache(Vk vk, Device device, DescriptorSetLayoutCache layoutCache)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1393 |
| `PipelinePreheater` | `PipelinePreheater` | `PipelinePreheater(VulkanPipelineCache cache)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1182 |
| `PipelineStateKey` | `PipelineStateKey` | `PipelineStateKey(ulong hash)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 59 |
| `PipelineStats` | `VulkanQueryPoolManager` | `PipelineStatsQueryManager PipelineStats` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 742 |
| `PipelineStatsQueryCount` | `QueryPoolStats` | `int PipelineStatsQueryCount` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 145 |
| `PipelineStatsQueryManager` | `PipelineStatsQueryManager` | `PipelineStatsQueryManager(Vk vk, Device device, CommandBuffer cmd,` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 577 |
| `PoolCount` | `DescriptorPoolGroup` | `int PoolCount` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 397 |
| `PoolCount` | `DescriptorPoolStats` | `int PoolCount` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 133 |
| `PooledCommandBuffers` | `CommandPoolStats` | `int PooledCommandBuffers` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 61 |
| `PreTransform` | `SwapchainCreateInfo` | `SurfaceTransformFlagsKHR PreTransform` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 79 |
| `PreferredBlockSize` | `AllocationStrategy` | `ulong PreferredBlockSize` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1744 |
| `PreferredBlockSize` | `BudgetStrategy` | `ulong PreferredBlockSize` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1642 |
| `PreferredFlags` | `AllocationCreateFlags` | `MemoryPropertyFlags PreferredFlags` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 130 |
| `PreheatFromFile` | `PipelinePreheater` | `int PreheatFromFile(string path)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1188 |
| `PreheatGpuOnly` | `AllocationStrategy` | `void PreheatGpuOnly(ulong totalBytes)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1785 |
| `PreheatHostVisible` | `AllocationStrategy` | `void PreheatHostVisible(ulong totalBytes)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1793 |
| `Present` | `VulkanSwapchainManager` | `Result Present(Semaphore renderFinished)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 511 |
| `PresentCount` | `SwapchainStats` | `int PresentCount` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 88 |
| `PresentFailures` | `SwapchainStats` | `int PresentFailures` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 91 |
| `PresentMode` | `SwapchainCreateInfo` | `PresentModeStrategy PresentMode` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 75 |
| `Presented` | `SwapchainImage` | `bool Presented` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 107 |
| `Process` | `GlslIncludeProcessor` | `string Process(string source, string basePath = null)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1032 |
| `Purple` | `DebugColor` | `static DebugColor Purple` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 51 |
| `QueryCount` | `QueryPool` | `uint QueryCount` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 176 |
| `QueryFromPhysicalDevice` | `BudgetStrategy` | `static void QueryFromPhysicalDevice(Vk vk, PhysicalDevice pd,` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1712 |
| `QueryIndex` | `GpuTimestamp` | `uint QueryIndex` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 85 |
| `QueryIndex` | `OcclusionResult` | `uint QueryIndex` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 113 |
| `QueryIndex` | `PipelineStatsResult` | `uint QueryIndex` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 121 |
| `QueryPoolMonitor` | `QueryPoolMonitor` | `QueryPoolMonitor(VulkanQueryPoolManager mgr, TimeSpan? interval = null)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 985 |
| `QueryTimelineSemaphore` | `VulkanSyncManager` | `ulong QueryTimelineSemaphore(Semaphore sem)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 722 |
| `QueryTimelineValue` | `SemaphorePool` | `ulong QueryTimelineValue(Semaphore sem)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 334 |
| `QueueDebugScope` | `QueueDebugScope` | `QueueDebugScope(VulkanDebugMarker marker, Queue queue, string name, DebugColor? color = null)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 511 |
| `QueueFamilyIndex` | `CommandPoolWrapper` | `uint QueueFamilyIndex` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 93 |
| `QueueFamilyIndex` | `ResourceState` | `uint QueueFamilyIndex` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 44 |
| `QueueSize` | `BackgroundCompileQueue` | `int QueueSize` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 280 |
| `RHIAllocatorBridge` | `AllocationStrategy` | `RHIAllocatorBridge(VulkanMemoryAllocator allocator)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2027 |
| `RHIDescriptorAllocator` | `RHIDescriptorAllocator` | `RHIDescriptorAllocator(VulkanDescriptorPoolManager mgr)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1593 |
| `Range` | `ImageBarrierRequest` | `ImageSubresourceRange Range` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 66 |
| `Rec2020Hdr10` | `HdrMetadata` | `static HdrMetadata Rec2020Hdr10` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 185 |
| `RecordAllocate` | `DescriptorAllocationHistory` | `void RecordAllocate(DescriptorSet set, ulong layoutHash, long frame, string tag = null)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1623 |
| `RecordAllocate` | `FrameDescriptorTracker` | `void RecordAllocate(long frame)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1963 |
| `RecordFrame` | `AllocationStrategy` | `void RecordFrame(long frameIndex)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1938 |
| `RecordFrame` | `FrameTimeTracker` | `void RecordFrame(double frameMs)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 941 |
| `RecordFrame` | `GpuProfiler` | `void RecordFrame()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 854 |
| `RecordFree` | `DescriptorAllocationHistory` | `void RecordFree(DescriptorSet set)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1641 |
| `RecordFree` | `FrameDescriptorTracker` | `void RecordFree(long frame)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1972 |
| `Recreate` | `VulkanSwapchainManager` | `void Recreate(uint newWidth, uint newHeight)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 565 |
| `RecreateCount` | `SwapchainStats` | `int RecreateCount` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 89 |
| `Recycle` | `DescriptorPoolGroup` | `void Recycle(ulong layoutHash, DescriptorSet set)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 478 |
| `Recycle` | `DescriptorSetRecycler` | `void Recycle(ulong layoutHash, DescriptorSet set)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 328 |
| `Red` | `DebugColor` | `static DebugColor Red` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 42 |
| `RedPrimaryY` | `HdrMetadata` | `float RedPrimaryX, RedPrimaryY` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 163 |
| `Reflect` | `SpirvReflector` | `static ShaderReflectionInfo Reflect(byte[] spirv, ShaderStageExt stage)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 576 |
| `Reflect` | `VulkanShaderManager` | `ShaderReflectionInfo Reflect(string path)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 871 |
| `Release` | `FencePool` | `void Release(Fence fence)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 163 |
| `Release` | `QueryPool` | `void Release(uint index)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 221 |
| `Release` | `SemaphorePool` | `void Release(Semaphore sem)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 321 |
| `Release` | `VulkanEventManager` | `void Release(Event ev)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 921 |
| `ReleaseCompleted` | `TimestampQueryManager` | `void ReleaseCompleted()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 430 |
| `ReleaseFence` | `VulkanSyncManager` | `void ReleaseFence(Fence fence)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 664 |
| `ReleaseSemaphore` | `VulkanSyncManager` | `void ReleaseSemaphore(Semaphore sem)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 715 |
| `RenderPass` | `PipelineCacheEntry` | `RenderPass RenderPass` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 250 |
| `RenderPass` | `PipelineCreateRequest` | `RenderPass RenderPass` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 94 |
| `RenderTarget` | `BudgetStrategy` | `const ulong RenderTarget = 1` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1707 |
| `RenderTargetToInput` | `BarrierHelper` | `static ImageMemoryBarrier RenderTargetToInput(Image img, ImageSubresourceRange range)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 815 |
| `RequestBufferAccessTransition` | `VulkanBarrierOptimizer` | `void RequestBufferAccessTransition(Buffer buf, ulong offset, ulong size,` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 466 |
| `RequestImageLayoutTransition` | `VulkanBarrierOptimizer` | `void RequestImageLayoutTransition(Image img, ImageSubresourceRange range,` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 424 |
| `RequestMemoryBarrier` | `VulkanBarrierOptimizer` | `void RequestMemoryBarrier(AccessFlags srcAccess, AccessFlags dstAccess,` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 505 |
| `RequestQueueOwnershipTransfer` | `VulkanBarrierOptimizer` | `void RequestQueueOwnershipTransfer(Image img, ImageSubresourceRange range,` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 519 |
| `RequestRecreate` | `VulkanSwapchainManager` | `void RequestRecreate()` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 559 |
| `RequiredFlags` | `AllocationCreateFlags` | `MemoryPropertyFlags RequiredFlags` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 128 |
| `Reset` | `DescriptorPool` | `void Reset()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 280 |
| `Reset` | `FencePool` | `void Reset(Fence fence)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 213 |
| `Reset` | `IAllocatorCallbacks` | `void Reset()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2280 |
| `Reset` | `VulkanEventManager` | `void Reset(Event ev)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 932 |
| `ResetAll` | `DescriptorPoolGroup` | `void ResetAll()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 488 |
| `ResetAll` | `ThreadLocalDescriptorPool` | `void ResetAll()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1333 |
| `ResetAllStates` | `VulkanBarrierOptimizer` | `void ResetAllStates()` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 556 |
| `ResetAllTransient` | `VulkanCommandPoolManager` | `void ResetAllTransient()` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 438 |
| `ResetBuffer` | `CommandPoolWrapper` | `void ResetBuffer(CommandBuffer cb, bool releaseResources = false)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 192 |
| `ResetBuffer` | `VulkanCommandPoolManager` | `void ResetBuffer(CommandBuffer cb, bool releaseResources = false)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 425 |
| `ResetCurrent` | `DescriptorPoolGroup` | `void ResetCurrent()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 501 |
| `ResetCurrentThread` | `ThreadLocalDescriptorPool` | `void ResetCurrentThread()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1327 |
| `ResetFence` | `VulkanSyncManager` | `void ResetFence(Fence fence)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 701 |
| `ResetFences` | `VulkanSyncManager` | `void ResetFences(Fence[] fences)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 704 |
| `ResetMany` | `FencePool` | `void ResetMany(Fence[] fences)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 220 |
| `ResetPool` | `CommandPoolWrapper` | `void ResetPool(bool releaseResources = false)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 199 |
| `ResetTransient` | `ThreadCommandPools` | `void ResetTransient()` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 312 |
| `SampleCount` | `OcclusionResult` | `ulong SampleCount` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 114 |
| `Save` | `SpirvDiskCache` | `void Save(string sourceHash, ShaderStageExt stage, byte[] spv)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 428 |
| `SaveDiskCache` | `VulkanPipelineCache` | `void SaveDiskCache()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 844 |
| `SaveToDisk` | `DiskPipelineCache` | `void SaveToDisk()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 420 |
| `SavedBarriers` | `BarrierOptimizerStats` | `long SavedBarriers` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 93 |
| `SavedTimeMs` | `PipelineCacheStats` | `long SavedTimeMs` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 77 |
| `SelectExtent` | `SurfaceCapabilitiesQuery` | `Extent2D SelectExtent(SurfaceCapabilitiesKHR caps, uint width, uint height)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 307 |
| `SelectFormat` | `SurfaceCapabilitiesQuery` | `SurfaceFormatKHR SelectFormat(SurfaceFormatKHR[] formats, Format preferred, ColorSpaceExt preferredColorSpace)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 255 |
| `SelectImageCount` | `SurfaceCapabilitiesQuery` | `uint SelectImageCount(SurfaceCapabilitiesKHR caps, uint desired)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 298 |
| `SelectPresentMode` | `SurfaceCapabilitiesQuery` | `PresentModeKHR SelectPresentMode(PresentModeKHR[] modes, PresentModeStrategy strategy)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 275 |
| `Set` | `BindlessDescriptorManager` | `DescriptorSet Set` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 815 |
| `Set` | `DescriptorAllocationHistory` | `DescriptorSet Set` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1616 |
| `Set` | `DescriptorBindingInfo` | `uint Set` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 115 |
| `Set` | `DescriptorSetInfo` | `uint Set` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 108 |
| `Set` | `ShaderResource` | `uint Set` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 136 |
| `Set` | `VulkanEventManager` | `void Set(Event ev)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 931 |
| `SetAllocationName` | `VulkanMemoryAllocator` | `void SetAllocationName(VulkanAllocation allocation, string name)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 954 |
| `SetBufferState` | `ResourceStateTracker` | `void SetBufferState(Buffer buf, AccessFlags access, PipelineStageFlags stage,` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 141 |
| `SetCullMode` | `GraphicsPipelineStateBuilder` | `GraphicsPipelineStateBuilder SetCullMode(CullModeFlags mode)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1028 |
| `SetDepthTest` | `GraphicsPipelineStateBuilder` | `GraphicsPipelineStateBuilder SetDepthTest(bool enable, bool write, CompareOp op = CompareOp.Less)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1040 |
| `SetHdrMetadata` | `VulkanSwapchainManager` | `void SetHdrMetadata(HdrMetadata metadata)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 575 |
| `SetImageState` | `ResourceStateTracker` | `void SetImageState(Image img, ImageLayout layout, AccessFlags access,` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 118 |
| `SetLayout` | `GraphicsPipelineStateBuilder` | `GraphicsPipelineStateBuilder SetLayout(PipelineLayout layout)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1100 |
| `SetObjectName` | `VulkanDebugMarker` | `void SetObjectName(ulong handle, DebugObjectType type, string name)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 265 |
| `SetObjectTag` | `VulkanDebugMarker` | `void SetObjectTag(ulong handle, DebugObjectType type, ulong tagName,` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 293 |
| `SetPolygonMode` | `GraphicsPipelineStateBuilder` | `GraphicsPipelineStateBuilder SetPolygonMode(PolygonMode mode)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1034 |
| `SetRenderPass` | `GraphicsPipelineStateBuilder` | `GraphicsPipelineStateBuilder SetRenderPass(RenderPass rp, uint subpass = 0)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1106 |
| `SetTargetRefreshRate` | `VrrManager` | `void SetTargetRefreshRate(float hz)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 648 |
| `SetTopology` | `GraphicsPipelineStateBuilder` | `GraphicsPipelineStateBuilder SetTopology(PrimitiveTopology topo)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1022 |
| `SetsInUse` | `DescriptorPool` | `uint SetsInUse` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 178 |
| `SetsPerPool` | `DescriptorPoolQuota` | `uint SetsPerPool` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 74 |
| `ShaderModuleCache` | `ShaderModuleCache` | `ShaderModuleCache(Vk vk, Device device)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1318 |
| `ShaderModuleManager` | `ShaderModuleManager` | `ShaderModuleManager(Vk vk, Device device)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 485 |
| `ShaderProgram` | `ShaderProgram` | `ShaderProgram(VulkanShaderManager mgr, string name)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 959 |
| `ShadercCompiler` | `ShadercCompiler` | `ShadercCompiler(ShaderOptimizationLevel optLevel = ShaderOptimizationLevel.Performance)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 263 |
| `ShouldDefrag` | `AllocatorCreateFlags` | `bool ShouldDefrag` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1281 |
| `SignalTimeline` | `SemaphorePool` | `void SignalTimeline(Semaphore sem, ulong value)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 358 |
| `SignalTimelineSemaphore` | `VulkanSyncManager` | `void SignalTimelineSemaphore(Semaphore sem, ulong value)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 735 |
| `Size` | `AllocationStrategy` | `ulong Size` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2014 |
| `Size` | `BufferBarrierRequest` | `ulong Size` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 53 |
| `Size` | `InlineUniformBlockWriter` | `int Size` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1782 |
| `Size` | `MemoryBlock` | `ulong Size` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 168 |
| `Size` | `MemoryBlock` | `readonly ulong Size` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 374 |
| `Size` | `MemoryBlock` | `readonly ulong Size` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 381 |
| `Size` | `MemoryTypePool` | `readonly ulong Size` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 673 |
| `Size` | `MemoryTypePool` | `ulong Size` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 692 |
| `Size` | `ShaderResource` | `ulong Size` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 139 |
| `SkippedRedundant` | `BarrierOptimizerStats` | `int SkippedRedundant` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 91 |
| `SmallAllocationThreshold` | `AllocationStrategy` | `ulong SmallAllocationThreshold` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1743 |
| `SourceLanguageGlsl` | `ShadercNative` | `const int SourceLanguageGlsl = 0` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 203 |
| `SourceLanguageHlsl` | `ShadercNative` | `const int SourceLanguageHlsl = 1` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 204 |
| `SourcePath` | `ShaderCompileResult` | `string SourcePath` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 85 |
| `Spirv` | `ShaderCompileResult` | `byte[] Spirv` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 80 |
| `SpirvDiskCache` | `SpirvDiskCache` | `SpirvDiskCache(string cacheDir)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 406 |
| `SrcAccess` | `BufferBarrierRequest` | `AccessFlags SrcAccess` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 54 |
| `SrcAccess` | `ImageBarrierRequest` | `AccessFlags SrcAccess` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 69 |
| `SrcAccess` | `MemoryBarrierRequest` | `AccessFlags SrcAccess` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 80 |
| `SrcQueueFamily` | `BufferBarrierRequest` | `uint SrcQueueFamily` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 58 |
| `SrcQueueFamily` | `ImageBarrierRequest` | `uint SrcQueueFamily` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 73 |
| `SrcStage` | `BufferBarrierRequest` | `PipelineStageFlags SrcStage` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 56 |
| `SrcStage` | `ImageBarrierRequest` | `PipelineStageFlags SrcStage` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 71 |
| `SrcStage` | `MemoryBarrierRequest` | `PipelineStageFlags SrcStage` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 82 |
| `Srgb` | `HdrMetadata` | `static HdrMetadata Srgb` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 197 |
| `StackTrace` | `BudgetStrategy` | `string StackTrace` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1386 |
| `Stage` | `ShaderCompileResult` | `ShaderStageExt Stage` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 84 |
| `Stage` | `ShaderReflectionInfo` | `ShaderStageExt Stage` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 95 |
| `Stage` | `ShaderResource` | `ShaderStageFlags Stage` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 140 |
| `StageFlags` | `DescriptorBindingInfo` | `ShaderStageFlags StageFlags` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 119 |
| `Stages` | `ShaderProgram` | `IReadOnlyList<PipelineShaderStageCreateInfo> Stages` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 956 |
| `StagingBuffer` | `BudgetStrategy` | `const ulong StagingBuffer = 1` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1705 |
| `Start` | `AllocationStrategy` | `void Start()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2089 |
| `Start` | `DescriptorPoolGC` | `void Start()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1924 |
| `Start` | `GpuTimeRange` | `GpuTimestamp Start` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 99 |
| `StateTracker` | `VulkanBarrierOptimizer` | `ResourceStateTracker StateTracker` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 413 |
| `Stats` | `AllocationStrategy` | `AllocatorStats Stats` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1859 |
| `Stats` | `VulkanBarrierOptimizer` | `ref BarrierOptimizerStats Stats` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 414 |
| `Stats` | `VulkanDebugMarker` | `ref DebugMarkerStats Stats` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 248 |
| `Stats` | `VulkanPipelineCache` | `ref PipelineCacheStats Stats` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 506 |
| `Stats` | `VulkanShaderManager` | `ref ShaderManagerStats Stats` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 772 |
| `Stats` | `VulkanSwapchainManager` | `ref SwapchainStats Stats` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 356 |
| `Stats` | `VulkanSyncManager` | `ref SyncManagerStats Stats` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 594 |
| `Stop` | `AllocationStrategy` | `void Stop()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2095 |
| `Stop` | `BackgroundCompileQueue` | `void Stop()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 339 |
| `Stop` | `DescriptorPoolGC` | `void Stop()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1929 |
| `StorageBuffer` | `BudgetStrategy` | `const ulong StorageBuffer = 256;      // minStorageBufferOffsetAlignment` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1699 |
| `Strategy` | `AllocationStrategy` | `AllocationStrategy Strategy` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1742 |
| `Strategy` | `DescriptorAllocationConfig` | `DescriptorAllocationStrategy Strategy` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1848 |
| `Strategy` | `SyncConfig` | `SyncStrategy Strategy` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 966 |
| `StructuredBuffer` | `BudgetStrategy` | `const ulong StructuredBuffer = 256` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1702 |
| `SubAllocation` | `MemoryBlock` | `SubAllocation(ulong offset, ulong size)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 382 |
| `Submit` | `BarrierBatcher` | `void Submit(CommandBuffer cmd)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 332 |
| `SubmitMessage` | `VulkanDebugMarker` | `void SubmitMessage(DebugMessageSeverity severity, DebugMessageType type,` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 376 |
| `SubmittedBarriers` | `BarrierOptimizerStats` | `int SubmittedBarriers` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 92 |
| `SubmittedFrame` | `PipelineCreateRequest` | `long SubmittedFrame` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 97 |
| `Success` | `PipelineCreateResult` | `bool Success` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 106 |
| `Success` | `ShaderCompileResult` | `bool Success` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 79 |
| `Summary` | `AllocationStrategy` | `string Summary` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1862 |
| `SupportsFree` | `DescriptorPool` | `bool SupportsFree` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 180 |
| `Surface` | `VulkanSwapchainManager` | `SurfaceKHR Surface` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 350 |
| `Swapchain` | `VulkanSwapchainManager` | `SwapchainKHR Swapchain` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 349 |
| `SyncDebugger` | `SyncDebugger` | `SyncDebugger(VulkanSyncManager mgr)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1032 |
| `SyncHandle` | `SyncHandle` | `SyncHandle(ulong n, SyncPrimitiveType t)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 61 |
| `SyncMonitor` | `SyncMonitor` | `SyncMonitor(VulkanSyncManager mgr, TimeSpan? interval = null)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 988 |
| `Tag` | `CommandBufferLeakDetector` | `string Tag` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 659 |
| `Tag` | `DescriptorAllocationHistory` | `string Tag` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1620 |
| `TargetFps` | `FramePacingController` | `float TargetFps` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 672 |
| `TargetFrameTimeMs` | `FramePacingController` | `double TargetFrameTimeMs` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 666 |
| `TargetOpengl` | `ShadercNative` | `const int TargetOpengl = 0` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 221 |
| `TargetRefreshRate` | `VrrManager` | `float TargetRefreshRate` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 625 |
| `TargetVulkan` | `ShadercNative` | `const int TargetVulkan = 1` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 220 |
| `TargetVulkanVersion11` | `ShadercNative` | `const int TargetVulkanVersion11 = 1` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 222 |
| `TessellationControlShaderPatches` | `PipelineStatsResult` | `ulong TessellationControlShaderPatches` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 130 |
| `TessellationEvaluationShaderInvocations` | `PipelineStatsResult` | `ulong TessellationEvaluationShaderInvocations` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 131 |
| `TestAlignment` | `IAllocatorCallbacks` | `static bool TestAlignment(ulong value, ulong alignment, ulong expected)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2312 |
| `TestColorEquals` | `DebugMarkerTestStub` | `static bool TestColorEquals(DebugColor a, DebugColor b)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 732 |
| `TestCountBarriers` | `BarrierOptimizerTestStub` | `static int TestCountBarriers(int mem, int buf, int img)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 812 |
| `TestCountBits` | `QueryPoolTestStub` | `static int TestCountBits(uint v)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 1058 |
| `TestFenceFrameIndex` | `SyncManagerTestStub` | `static bool TestFenceFrameIndex(int current, int fif, int expected)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1122 |
| `TestForPassType` | `DebugMarkerTestStub` | `static DebugColor TestForPassType(string pass)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 737 |
| `TestFragmentation` | `IAllocatorCallbacks` | `static float TestFragmentation(ulong[] freeSizes, ulong maxFree)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2319 |
| `TestGuessStage` | `ShaderManagerTestStub` | `static ShaderStageExt TestGuessStage(string path)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1182 |
| `TestHash` | `PipelineCacheTestStub` | `static ulong TestHash(uint a, uint b, uint c)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1405 |
| `TestHash` | `ShaderManagerTestStub` | `static string TestHash(string s)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1175 |
| `TestHitRate` | `PipelineCacheTestStub` | `static bool TestHitRate(int hits, int misses, float expected, float eps = 0.01f)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1417 |
| `TestLayoutHash` | `DescriptorPoolTestStub` | `static ulong TestLayoutHash(DescriptorSetLayoutBinding[] bindings)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1884 |
| `TestMemoryTypeSelection` | `IAllocatorCallbacks` | `static int TestMemoryTypeSelection(uint typeBits, MemoryPropertyFlags required,` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2328 |
| `TestNarrowMask` | `BarrierOptimizerTestStub` | `static PipelineStageFlags TestNarrowMask(PipelineStageFlags mask)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 805 |
| `TestNeedsTransition` | `BarrierOptimizerTestStub` | `static bool TestNeedsTransition(ImageLayout current, ImageLayout target)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 802 |
| `TestQuotaEnough` | `DescriptorPoolTestStub` | `static bool TestQuotaEnough(in DescriptorPoolQuota q, DescriptorType t, uint need)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1898 |
| `TestSelectImageCount` | `SwapchainTestStub` | `static uint TestSelectImageCount(uint min, uint max, uint desired)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 754 |
| `TestSelectMode` | `SwapchainTestStub` | `static PresentModeKHR TestSelectMode(bool mailbox, bool immediate, bool fifoRelaxed,` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 761 |
| `TestSpirvMagic` | `ShaderManagerTestStub` | `static bool TestSpirvMagic(byte[] spirv)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1169 |
| `TestStatsFlags` | `QueryPoolTestStub` | `static bool TestStatsFlags(PipelineStatisticFlagsExt flags, PipelineStatisticFlagsExt check)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 1055 |
| `TestTimeoutMsToNs` | `SyncManagerTestStub` | `static ulong TestTimeoutMsToNs(ulong ms)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1119 |
| `TestTimeoutSecToNs` | `SyncManagerTestStub` | `static ulong TestTimeoutSecToNs(ulong sec)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1120 |
| `TestTimestampToMs` | `QueryPoolTestStub` | `static double TestTimestampToMs(ulong ticks, float period)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 1052 |
| `TexelBuffer` | `BudgetStrategy` | `const ulong TexelBuffer = 256;        // minTexelBufferOffsetAlignment` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1700 |
| `Texture` | `BudgetStrategy` | `const ulong Texture = 16;             // 一般 16 字节` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1706 |
| `TextureRead` | `BarrierHelper` | `static ImageMemoryBarrier TextureRead(Image img, ImageSubresourceRange range)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 800 |
| `ThreadCount` | `CommandPoolStats` | `int ThreadCount` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 62 |
| `ThreadId` | `CommandBufferLeakDetector` | `int ThreadId` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 657 |
| `ThreadId` | `ThreadCommandPools` | `int ThreadId` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 246 |
| `ThreadLocalDescriptorPool` | `ThreadLocalDescriptorPool` | `ThreadLocalDescriptorPool(Vk vk, Device device, in DescriptorPoolQuota quota)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1307 |
| `ThreadSafeAllocator` | `AllocationStrategy` | `ThreadSafeAllocator(VulkanMemoryAllocator inner)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1878 |
| `TickFrame` | `SyncDebugger` | `void TickFrame(long frame)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1037 |
| `TickFrame` | `VulkanMemoryAllocator` | `void TickFrame(long frameIndex)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1028 |
| `TickFrame` | `VulkanPipelineCache` | `void TickFrame(long frameIndex)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 783 |
| `Ticks` | `GpuTimestamp` | `ulong Ticks` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 87 |
| `Timestamp` | `BudgetStrategy` | `DateTime Timestamp` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1387 |
| `Timestamp` | `DescriptorAllocationHistory` | `DateTime Timestamp` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1619 |
| `Timestamp` | `VulkanQueryPoolManager` | `TimestampQueryManager Timestamp` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 740 |
| `TimestampPeriod` | `VulkanQueryPoolManager` | `float TimestampPeriod` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 709 |
| `TimestampQueryCount` | `QueryPoolStats` | `int TimestampQueryCount` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 143 |
| `TimestampQueryManager` | `TimestampQueryManager` | `TimestampQueryManager(Vk vk, Device device, CommandBuffer cmd,` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 289 |
| `ToCsv` | `AllocationStrategy` | `static string ToCsv(BlockStats[] perType)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1818 |
| `ToHumanReadable` | `AllocationStrategy` | `static string ToHumanReadable(in AllocatorStats stats)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1829 |
| `ToHumanReadable` | `PipelineCacheStatsExporter` | `static string ToHumanReadable(in PipelineCacheStats s)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1396 |
| `ToJson` | `AllocationStrategy` | `static string ToJson(in AllocatorStats stats)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1806 |
| `ToJson` | `PipelineCacheStatsExporter` | `static string ToJson(in PipelineCacheStats s)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1382 |
| `ToJson` | `QueryPoolStatsExporter` | `static string ToJson(in QueryPoolStats s)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 1023 |
| `ToString` | `AllocationCreateFlags` | `override string ToString()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 84 |
| `ToString` | `AllocationCreateFlags` | `override string ToString()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 119 |
| `ToString` | `AllocationStrategy` | `override string ToString()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1999 |
| `ToString` | `AllocatorCreateFlags` | `override string ToString()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1284 |
| `ToString` | `BarrierOptimizerStats` | `override string ToString()` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 98 |
| `ToString` | `BudgetStrategy` | `static string ToString(MemoryPropertyFlags flags)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1679 |
| `ToString` | `CommandPoolStats` | `override string ToString()` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 64 |
| `ToString` | `DebugMarkerStats` | `override string ToString()` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 133 |
| `ToString` | `DescriptorPoolStats` | `override string ToString()` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 140 |
| `ToString` | `GpuTimeRange` | `override string ToString()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 106 |
| `ToString` | `PipelineCacheStats` | `override string ToString()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 81 |
| `ToString` | `PipelineStateKey` | `override string ToString()` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 65 |
| `ToString` | `PipelineStatsResult` | `override string ToString()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 134 |
| `ToString` | `QueryPoolStats` | `override string ToString()` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 150 |
| `ToString` | `ShaderCompileResult` | `override string ToString()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 87 |
| `ToString` | `ShaderManagerStats` | `override string ToString()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 155 |
| `ToString` | `SwapchainStats` | `override string ToString()` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 95 |
| `ToString` | `SyncHandle` | `override string ToString()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 68 |
| `ToString` | `SyncManagerStats` | `override string ToString()` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 82 |
| `TotalAllocated` | `AllocationStrategy` | `ulong TotalAllocated` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1994 |
| `TotalAllocated` | `QueryPoolStats` | `int TotalAllocated` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 146 |
| `TotalAllocatedBytes` | `MemoryTypePool` | `ulong TotalAllocatedBytes` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 413 |
| `TotalAllocationCount` | `AllocationCreateFlags` | `int TotalAllocationCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 77 |
| `TotalAllocationCount` | `MemoryTypePool` | `int TotalAllocationCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 414 |
| `TotalBlockBytes` | `MemoryTypePool` | `ulong TotalBlockBytes` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 412 |
| `TotalBlockCount` | `AllocationCreateFlags` | `int TotalBlockCount` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 76 |
| `TotalCommandBuffersAllocated` | `CommandPoolStats` | `int TotalCommandBuffersAllocated` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 59 |
| `TotalCompileTimeMs` | `PipelineCacheStats` | `long TotalCompileTimeMs` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 76 |
| `TotalCompileTimeMs` | `ShaderManagerStats` | `long TotalCompileTimeMs` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 151 |
| `TotalCompiled` | `ShaderManagerStats` | `int TotalCompiled` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 146 |
| `TotalCreated` | `FencePool` | `int TotalCreated` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 104 |
| `TotalCreated` | `PipelineCacheStats` | `int TotalCreated` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 73 |
| `TotalCreated` | `SemaphorePool` | `int TotalCreated` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 263 |
| `TotalFencesCreated` | `SyncManagerStats` | `int TotalFencesCreated` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 74 |
| `TotalFree` | `QueryPoolStats` | `int TotalFree` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 147 |
| `TotalPoolsCreated` | `CommandPoolStats` | `int TotalPoolsCreated` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 57 |
| `TotalRequests` | `BarrierOptimizerStats` | `int TotalRequests` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 89 |
| `TotalSemaphoresCreated` | `SyncManagerStats` | `int TotalSemaphoresCreated` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 75 |
| `TotalSetsAllocated` | `DescriptorPoolStats` | `int TotalSetsAllocated` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 134 |
| `TotalSetsFreed` | `DescriptorPoolStats` | `int TotalSetsFreed` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 135 |
| `TotalTimeouts` | `SyncManagerStats` | `long TotalTimeouts` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 80 |
| `TotalUsed` | `AllocationStrategy` | `ulong TotalUsed` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1995 |
| `TotalWaits` | `SyncManagerStats` | `long TotalWaits` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 79 |
| `TrackAllocate` | `BudgetStrategy` | `void TrackAllocate(VulkanAllocation alloc, string name, string stackTrace = null)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1330 |
| `TrackAllocate` | `CommandBufferLeakDetector` | `void TrackAllocate(CommandBuffer cb, string tag = null)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 669 |
| `TrackFenceAcquire` | `SyncDebugger` | `void TrackFenceAcquire(Fence f)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1039 |
| `TrackFenceRelease` | `SyncDebugger` | `void TrackFenceRelease(Fence f)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1044 |
| `TrackFree` | `BudgetStrategy` | `void TrackFree(VulkanAllocation alloc)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1346 |
| `TrackFree` | `CommandBufferLeakDetector` | `void TrackFree(CommandBuffer cb)` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 685 |
| `TransitionImageLayout` | `CommandRecordingHelper` | `static void TransitionImageLayout(CommandBuffer cmd, Image image,` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 571 |
| `TryAllocate` | `DescriptorPool` | `bool TryAllocate(DescriptorSetLayout layout, out DescriptorSet set)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 198 |
| `TryAllocate` | `DescriptorPoolGroup` | `bool TryAllocate(DescriptorSetLayout layout, ulong layoutHash, out DescriptorSet set)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 412 |
| `TryAllocate` | `MemoryBlock` | `bool TryAllocate(ulong size, ulong alignment, out ulong offset)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 188 |
| `TryAllocate` | `MemoryTypePool` | `bool TryAllocate(ulong size, ulong alignment, AllocationCreateFlags flags,` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 427 |
| `TryAllocate` | `QueryPool` | `bool TryAllocate(out uint index)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 192 |
| `TryAllocate` | `ThreadLocalDescriptorPool` | `bool TryAllocate(DescriptorSetLayout layout, ulong layoutHash, out DescriptorSet set)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1321 |
| `TryAllocateMany` | `DescriptorPool` | `bool TryAllocateMany(DescriptorSetLayout layout, uint count, DescriptorSet[] outSets)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 230 |
| `TryAllocateMany` | `DescriptorPoolGroup` | `bool TryAllocateMany(DescriptorSetLayout layout, ulong layoutHash,` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 441 |
| `TryAllocateMany` | `QueryPool` | `bool TryAllocateMany(int count, uint[] outIndices)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 205 |
| `TryDequeue` | `BackgroundCompileQueue` | `bool TryDequeue(out PipelineCreateRequest req)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 312 |
| `TryGet` | `DescriptorSetLayoutCache` | `bool TryGet(DescriptorSetLayoutBinding[] bindings,` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1087 |
| `TryGet` | `DescriptorSetRecycler` | `bool TryGet(ulong layoutHash, out DescriptorSet set)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 343 |
| `TryGetBufferState` | `ResourceStateTracker` | `bool TryGetBufferState(Buffer buf, out ResourceState state)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 157 |
| `TryGetImageState` | `ResourceStateTracker` | `bool TryGetImageState(Image img, out ResourceState state)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 135 |
| `TryLoad` | `SpirvDiskCache` | `bool TryLoad(string sourceHash, ShaderStageExt stage, out byte[] spv)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 414 |
| `Type` | `CommandPoolWrapper` | `CommandPoolType Type` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 92 |
| `Type` | `DescriptorBindingInfo` | `DescriptorType Type` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 117 |
| `Type` | `QueryPool` | `QueryTypeExt Type` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 175 |
| `Type` | `ShaderResource` | `DescriptorType Type` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 138 |
| `Type` | `SyncHandle` | `readonly SyncPrimitiveType Type` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 56 |
| `Unbind` | `BindlessDescriptorManager` | `void Unbind(ulong resourceId)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 983 |
| `UndefinedToColorAttachment` | `BarrierHelper` | `static ImageMemoryBarrier UndefinedToColorAttachment(Image img, ImageSubresourceRange range)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 845 |
| `UniformBuffer` | `BudgetStrategy` | `const ulong UniformBuffer = 256;      // minUniformBufferOffsetAlignment` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1698 |
| `Unmap` | `AllocationStrategy` | `void Unmap(VulkanAllocation alloc)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1903 |
| `Unmap` | `AllocationStrategy` | `void Unmap(RHIAllocationHandle handle)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2058 |
| `Unmap` | `MemoryBlock` | `void Unmap()` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 296 |
| `Unmap` | `VulkanMemoryAllocator` | `void Unmap(VulkanAllocation allocation)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 924 |
| `UnmapBlock` | `MemoryTypePool` | `void UnmapBlock(int blockIdx)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 613 |
| `UnmapDedicated` | `MemoryTypePool` | `void UnmapDedicated(int idx)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 597 |
| `Update` | `InlineUniformBlockWriter` | `unsafe void Update(byte* data, int size)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1794 |
| `UpdateCombinedImageSamplers` | `DescriptorUpdateHelper` | `static unsafe void UpdateCombinedImageSamplers(Vk vk, Device device, DescriptorSet set,` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1540 |
| `UpdateSet` | `DescriptorWriter` | `void UpdateSet(DescriptorSet set)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 746 |
| `UpdateUniformBuffers` | `DescriptorUpdateHelper` | `static unsafe void UpdateUniformBuffers(Vk vk, Device device, DescriptorSet set,` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1504 |
| `Usage` | `AllocationCreateFlags` | `MemoryUsage Usage` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 126 |
| `Usage` | `AllocationStrategy` | `MemoryUsage Usage` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2016 |
| `Usage` | `MemoryTypePool` | `MemoryUsage Usage` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 694 |
| `UseBindless` | `DescriptorAllocationConfig` | `bool UseBindless` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1849 |
| `UseCount` | `PipelineCacheEntry` | `int UseCount` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 254 |
| `UseDedicatedAllocationForLarge` | `AllocationStrategy` | `bool UseDedicatedAllocationForLarge` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1747 |
| `UseTimeline` | `SemaphorePool` | `bool UseTimeline` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 262 |
| `UseTimelineSemaphore` | `SyncConfig` | `bool UseTimelineSemaphore` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 968 |
| `UsedCount` | `OcclusionQueryManager` | `int UsedCount` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 465 |
| `UsedCount` | `PipelineStatsQueryManager` | `int UsedCount` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 575 |
| `UsedCount` | `QueryPool` | `int UsedCount` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 177 |
| `UsedPerType` | `DescriptorPoolStats` | `Dictionary<DescriptorType, uint> UsedPerType` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 137 |
| `ValidationErrors` | `DebugMarkerStats` | `int ValidationErrors` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 129 |
| `ValidationWarnings` | `DebugMarkerStats` | `int ValidationWarnings` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 130 |
| `Version` | `BarrierOptimizerVersion` | `const string Version = "1.0.0"` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 766 |
| `Version` | `CommandPoolVersion` | `const string Version = "1.0.0"` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 763 |
| `Version` | `DebugMarkerVersion` | `const string Version = "1.0.0"` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 679 |
| `Version` | `DescriptorPoolVersion` | `const string Version = "1.0.0"` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1719 |
| `Version` | `PipelineCacheVersion` | `const string Version = "1.0.0"` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1264 |
| `Version` | `QueryPoolVersion` | `const string Version = "1.0.0"` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 1042 |
| `Version` | `ShaderManagerVersion` | `const string Version = "1.0.0"` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 1138 |
| `Version` | `SwapchainVersion` | `const string Version = "1.0.0"` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 717 |
| `Version` | `SyncManagerVersion` | `const string Version = "1.0.0"` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 1080 |
| `VersionString` | `IAllocatorCallbacks` | `const string VersionString = "1.0.0"` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2297 |
| `VertexBuffer` | `BudgetStrategy` | `const ulong VertexBuffer = 1;         // vertex buffer 通常不要求对齐` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1703 |
| `VertexBufferRead` | `BarrierHelper` | `static BufferMemoryBarrier VertexBufferRead(Buffer buf, ulong offset, ulong size)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 786 |
| `VertexShaderInvocations` | `PipelineStatsResult` | `ulong VertexShaderInvocations` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 124 |
| `View` | `SwapchainImage` | `ImageView View` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 104 |
| `Vk` | `VulkanCommandPoolManager` | `Vk Vk` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 371 |
| `Vk` | `VulkanMemoryAllocator` | `Vk Vk` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 733 |
| `VkCache` | `DiskPipelineCache` | `PipelineCache VkCache` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 371 |
| `VkCache` | `VulkanPipelineCache` | `PipelineCache VkCache` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 505 |
| `VkResult` | `AllocatorCreateFlags` | `Result VkResult` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1223 |
| `VkResult` | `PipelineCreateResult` | `Result VkResult` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 107 |
| `VkSurfaceKHR` | `SwapchainCreateInfo` | `IntPtr SurfaceHandle;  // VkSurfaceKHR` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 69 |
| `VrrManager` | `VrrManager` | `VrrManager(VulkanSwapchainManager swapchain)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 627 |
| `VulkanAlloc` | `AllocationStrategy` | `VulkanAllocation VulkanAlloc` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2013 |
| `VulkanBarrierOptimizer` | `VulkanBarrierOptimizer` | `VulkanBarrierOptimizer()` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 416 |
| `VulkanCommandPoolManager` | `VulkanCommandPoolManager` | `VulkanCommandPoolManager(Vk vk, Device device,` | `YamaEngine/Vulkan/VulkanCommandPoolManager.cs` | 374 |
| `VulkanComputePipelineCache` | `VulkanComputePipelineCache` | `VulkanComputePipelineCache(Vk vk, Device device, PipelineCache vkCache)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 893 |
| `VulkanDebugMarker` | `VulkanDebugMarker` | `VulkanDebugMarker(Vk vk, Instance instance, Device device)` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 250 |
| `VulkanDescriptorPoolManager` | `VulkanDescriptorPoolManager` | `VulkanDescriptorPoolManager(Vk vk, Device device,` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1173 |
| `VulkanEventManager` | `VulkanEventManager` | `VulkanEventManager(Vk vk, Device device)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 891 |
| `VulkanException` | `AllocatorCreateFlags` | `VulkanException(Result r, string msg) : base($"` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1224 |
| `VulkanException` | `AllocatorCreateFlags` | `VulkanException(Result r) : base($"Vulkan error:` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 1225 |
| `VulkanMemoryAllocator` | `VulkanMemoryAllocator` | `VulkanMemoryAllocator(Vk vk, Device device, PhysicalDevice physicalDevice,` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 738 |
| `VulkanPipelineCache` | `VulkanPipelineCache` | `VulkanPipelineCache(Vk vk, Device device, string cacheDir,` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 508 |
| `VulkanQueryPoolManager` | `VulkanQueryPoolManager` | `VulkanQueryPoolManager(Vk vk, Device device, PhysicalDevice physicalDevice,` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 711 |
| `VulkanShaderManager` | `VulkanShaderManager` | `VulkanShaderManager(Vk vk, Device device, string cacheDir,` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 774 |
| `VulkanSwapchainManager` | `VulkanSwapchainManager` | `VulkanSwapchainManager(Vk vk, Instance instance, Device device, PhysicalDevice physicalDevice,` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 363 |
| `VulkanSyncManager` | `VulkanSyncManager` | `VulkanSyncManager(Vk vk, Device device, bool useTimeline = false)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 596 |
| `Wait` | `FencePool` | `bool Wait(Fence fence, ulong timeoutNs = 1_000_000_000)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 176 |
| `WaitAll` | `FencePool` | `bool WaitAll(Fence[] fences, ulong timeoutNs = 1_000_000_000)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 186 |
| `WaitAll` | `PipelinePreheater` | `bool WaitAll(TimeSpan timeout)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 1197 |
| `WaitAndGet` | `VulkanPipelineCache` | `PipelineCreateResult WaitAndGet(PipelineStateKey key, TimeSpan timeout)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 697 |
| `WaitAndReset` | `FrameFenceManager` | `bool WaitAndReset(int frameIndex, ulong timeoutNs = 1_000_000_000)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 436 |
| `WaitAny` | `FencePool` | `int WaitAny(Fence[] fences, ulong timeoutNs = 1_000_000_000)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 196 |
| `WaitAnyFence` | `VulkanSyncManager` | `int WaitAnyFence(Fence[] fences, ulong timeoutNs = 1_000_000_000)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 689 |
| `WaitFence` | `VulkanSyncManager` | `bool WaitFence(Fence fence, ulong timeoutNs = 1_000_000_000)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 671 |
| `WaitFences` | `VulkanSyncManager` | `bool WaitFences(Fence[] fences, ulong timeoutNs = 1_000_000_000)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 680 |
| `WaitForAll` | `FrameFenceManager` | `bool WaitForAll(ulong timeoutNs = 1_000_000_000)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 424 |
| `WaitForAllFrames` | `VulkanSyncManager` | `bool WaitForAllFrames(ulong timeoutNs = 1_000_000_000)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 627 |
| `WaitForCurrentFrame` | `FrameFenceManager` | `bool WaitForCurrentFrame(ulong timeoutNs = 1_000_000_000)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 415 |
| `WaitForCurrentFrame` | `VulkanSyncManager` | `bool WaitForCurrentFrame(ulong timeoutNs = 1_000_000_000)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 617 |
| `WaitForNextFrame` | `FramePacingController` | `void WaitForNextFrame()` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 685 |
| `WaitTimeline` | `SemaphorePool` | `bool WaitTimeline(Semaphore sem, ulong value, ulong timeoutNs = 1_000_000_000)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 343 |
| `WaitTimelineSemaphore` | `VulkanSyncManager` | `bool WaitTimelineSemaphore(Semaphore sem, ulong value, ulong timeoutNs = 1_000_000_000)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 726 |
| `WarningMsg` | `ShaderCompileResult` | `string WarningMsg` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 82 |
| `Watch` | `ShaderFileWatcher` | `void Watch(string path)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 692 |
| `White` | `DebugColor` | `static DebugColor White` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 48 |
| `WhitePointY` | `HdrMetadata` | `float WhitePointX, WhitePointY` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 166 |
| `Width` | `SwapchainCreateInfo` | `uint Width` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 70 |
| `Width` | `VulkanSwapchainManager` | `uint Width` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 360 |
| `WithBlockSize` | `AllocLogLevel` | `AllocatorConfigBuilder WithBlockSize(ulong bytes)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2219 |
| `WithBudgetStrategy` | `AllocLogLevel` | `AllocatorConfigBuilder WithBudgetStrategy(BudgetStrategy bs)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2222 |
| `WithBufferCount` | `SwapchainConfigBuilder` | `SwapchainConfigBuilder WithBufferCount(uint n)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 134 |
| `WithDevice` | `AllocLogLevel` | `AllocatorConfigBuilder WithDevice(Device device)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2213 |
| `WithFlags` | `AllocLogLevel` | `AllocatorConfigBuilder WithFlags(AllocatorCreateFlags flags)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2216 |
| `WithFormat` | `SwapchainConfigBuilder` | `SwapchainConfigBuilder WithFormat(Format fmt, ColorSpaceExt cs)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 137 |
| `WithFrameQuota` | `DescriptorPoolConfigBuilder` | `DescriptorPoolConfigBuilder WithFrameQuota(in DescriptorPoolQuota q)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1479 |
| `WithFramesInFlight` | `DescriptorPoolConfigBuilder` | `DescriptorPoolConfigBuilder WithFramesInFlight(int n)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1485 |
| `WithImageUsage` | `SwapchainConfigBuilder` | `SwapchainConfigBuilder WithImageUsage(ImageUsageFlags usage)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 149 |
| `WithPersistentQuota` | `DescriptorPoolConfigBuilder` | `DescriptorPoolConfigBuilder WithPersistentQuota(in DescriptorPoolQuota q)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 1482 |
| `WithPhysicalDevice` | `AllocLogLevel` | `AllocatorConfigBuilder WithPhysicalDevice(PhysicalDevice pd)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 2210 |
| `WithPresentMode` | `SwapchainConfigBuilder` | `SwapchainConfigBuilder WithPresentMode(PresentModeStrategy mode)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 146 |
| `WithSize` | `SwapchainConfigBuilder` | `SwapchainConfigBuilder WithSize(uint w, uint h)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 131 |
| `WithSurface` | `SwapchainConfigBuilder` | `SwapchainConfigBuilder WithSurface(IntPtr surface)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 128 |
| `WriteCombinedImageSampler` | `DescriptorWriter` | `DescriptorWriter WriteCombinedImageSampler(uint binding, Sampler sampler,` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 649 |
| `WriteInputAttachment` | `DescriptorWriter` | `DescriptorWriter WriteInputAttachment(uint binding, ImageView view, ImageLayout layout)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 727 |
| `WriteSampledImage` | `DescriptorWriter` | `DescriptorWriter WriteSampledImage(uint binding, ImageView view, ImageLayout layout)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 690 |
| `WriteSampler` | `DescriptorWriter` | `DescriptorWriter WriteSampler(uint binding, Sampler sampler)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 709 |
| `WriteStorageBuffer` | `DescriptorWriter` | `DescriptorWriter WriteStorageBuffer(uint binding, Buffer buffer, ulong offset, ulong range)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 629 |
| `WriteStorageImage` | `DescriptorWriter` | `DescriptorWriter WriteStorageImage(uint binding, ImageView view, ImageLayout layout)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 671 |
| `WriteTimestamp` | `TimestampQueryManager` | `uint WriteTimestamp(PipelineStageFlags stage, string label)` | `YamaEngine/Vulkan/VulkanQueryPool.cs` | 314 |
| `WriteUniformBuffer` | `DescriptorWriter` | `DescriptorWriter WriteUniformBuffer(uint binding, Buffer buffer, ulong offset, ulong range)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 608 |
| `Yellow` | `DebugColor` | `static DebugColor Yellow` | `YamaEngine/Vulkan/VulkanDebugMarker.cs` | 45 |
| `compute` | `ShaderReflectionInfo` | `uint LocalSizeX, LocalSizeY, LocalSizeZ;  // compute` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 102 |
| `new` | `DescriptorSetInfo` | `List<DescriptorBindingInfo> Bindings = new()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 109 |
| `new` | `ShaderReflectionInfo` | `List<DescriptorSetInfo> DescriptorSets = new()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 96 |
| `new` | `ShaderReflectionInfo` | `List<PushConstantRange> PushConstants = new()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 97 |
| `new` | `ShaderReflectionInfo` | `List<VertexInputAttribute> VertexInputs = new()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 98 |
| `new` | `ShaderReflectionInfo` | `List<ShaderResource> Resources = new()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 99 |
| `new` | `ShaderReflectionInfo` | `Dictionary<uint, uint> SpecConstants = new()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 100 |
| `nits` | `HdrMetadata` | `float MinLuminance;     // nits` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 168 |
| `nits` | `HdrMetadata` | `float MaxLuminance;     // nits` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 169 |
| `operator` | `AllocationCreateFlags` | `static bool operator ==(VulkanAllocation a, VulkanAllocation b)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 117 |
| `operator` | `AllocationCreateFlags` | `static bool operator !=(VulkanAllocation a, VulkanAllocation b)` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 118 |
| `operator` | `DescriptorPoolHandle` | `static bool operator ==(DescriptorPoolHandle a, DescriptorPoolHandle b)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 307 |
| `operator` | `DescriptorPoolHandle` | `static bool operator !=(DescriptorPoolHandle a, DescriptorPoolHandle b)` | `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs` | 308 |
| `operator` | `PipelineStateKey` | `static bool operator ==(PipelineStateKey a, PipelineStateKey b)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 63 |
| `operator` | `PipelineStateKey` | `static bool operator !=(PipelineStateKey a, PipelineStateKey b)` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 64 |
| `operator` | `SyncHandle` | `static bool operator ==(SyncHandle a, SyncHandle b)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 66 |
| `operator` | `SyncHandle` | `static bool operator !=(SyncHandle a, SyncHandle b)` | `YamaEngine/Vulkan/VulkanSyncManager.cs` | 67 |
| `shaderc_compile_into_spv` | `ShadercNative` | `static extern IntPtr shaderc_compile_into_spv(` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 225 |
| `shaderc_compile_options_initialize` | `ShadercNative` | `static extern IntPtr shaderc_compile_options_initialize()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 177 |
| `shaderc_compile_options_release` | `ShadercNative` | `static extern void shaderc_compile_options_release(IntPtr options)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 180 |
| `shaderc_compile_options_set_auto_bind_uniforms` | `ShadercNative` | `static extern void shaderc_compile_options_set_auto_bind_uniforms(` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 191 |
| `shaderc_compile_options_set_forced_version_profile` | `ShadercNative` | `static extern void shaderc_compile_options_set_forced_version_profile(` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 195 |
| `shaderc_compile_options_set_optimization_level` | `ShadercNative` | `static extern void shaderc_compile_options_set_optimization_level(` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 183 |
| `shaderc_compile_options_set_source_language` | `ShadercNative` | `static extern void shaderc_compile_options_set_source_language(` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 199 |
| `shaderc_compile_options_set_target_env` | `ShadercNative` | `static extern void shaderc_compile_options_set_target_env(` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 187 |
| `shaderc_compiler_initialize` | `ShadercNative` | `static extern IntPtr shaderc_compiler_initialize()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 171 |
| `shaderc_compiler_release` | `ShadercNative` | `static extern void shaderc_compiler_release(IntPtr compiler)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 174 |
| `shaderc_get_spv_version` | `ShadercNative` | `static extern int shaderc_get_spv_version()` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 246 |
| `shaderc_result_get_bytes` | `ShadercNative` | `static extern byte* shaderc_result_get_bytes(IntPtr result)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 234 |
| `shaderc_result_get_compilation_status` | `ShadercNative` | `static extern int shaderc_result_get_compilation_status(IntPtr result)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 240 |
| `shaderc_result_get_error_message` | `ShadercNative` | `static extern byte* shaderc_result_get_error_message(IntPtr result)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 243 |
| `shaderc_result_get_length` | `ShadercNative` | `static extern UIntPtr shaderc_result_get_length(IntPtr result)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 237 |
| `shaderc_result_release` | `ShadercNative` | `static extern void shaderc_result_release(IntPtr result)` | `YamaEngine/Vulkan/VulkanShaderManager.cs` | 231 |
| `static` | `BarrierPatterns` | `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 577 |
| `static` | `BarrierPatterns` | `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 585 |
| `static` | `BarrierPatterns` | `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 593 |
| `static` | `BarrierPatterns` | `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 601 |
| `static` | `BarrierPatterns` | `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 609 |
| `static` | `BarrierPatterns` | `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 617 |
| `static` | `BarrierPatterns` | `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 625 |
| `static` | `BarrierPatterns` | `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 635 |
| `static` | `BarrierPatterns` | `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 643 |
| `static` | `BarrierPatterns` | `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 651 |
| `static` | `BarrierPatterns` | `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 659 |
| `static` | `BarrierPatterns` | `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs` | 667 |
| `位` | `MemoryTypePool` | `int BlockId;          // 编码过的，含 dedicated 位` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 690 |
| `实际分配给上层的` | `AllocationCreateFlags` | `ulong TotalAllocatedBytes;      // 实际分配给上层的` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 78 |
| `总占用` | `AllocationCreateFlags` | `ulong TotalUsedBytes;           // vkAllocateMemory 总占用` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 79 |
| `按用途汇总` | `AllocationCreateFlags` | `int AllocationCountByUsage;     // 按用途汇总` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 81 |
| `数` | `SwapchainCreateInfo` | `uint BufferCount;       // 期望的 image 数 (2/3)` | `YamaEngine/Vulkan/VulkanSwapchainManager.cs` | 72 |
| `数字越大优先级越高` | `PipelineCreateRequest` | `int Priority;  // 数字越大优先级越高` | `YamaEngine/Vulkan/VulkanPipelineCache.cs` | 96 |
| `表示没映射` | `MemoryTypePool` | `IntPtr MappedPtr;     // 持久映射的指针，0 表示没映射` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 696 |
| `调试用` | `MemoryTypePool` | `long AllocFrame;      // 哪一帧分配的，调试用` | `YamaEngine/Vulkan/VulkanMemoryAllocator.cs` | 698 |
