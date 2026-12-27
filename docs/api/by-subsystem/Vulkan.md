# API 参考 · Vulkan

> 源码目录 `Vulkan` 下 17 个 C# 文件、250 个类型声明、2152 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 17 |
| 类型声明 | 250 |
| 公开/受保护成员 | 2152 |
| 带 XML/行注释的类型 | 138 |
| 源码行数（含注释与空行） | 20819 |
| 涉及命名空间 | 2 |

---

## 本组命名空间

- `YamaEngine.Vulkan` — 168 个类型
- `YamaEngine.RHI.Vulkan` — 82 个类型

## 类型与成员

### 源文件 `YamaEngine/Vulkan/VulkanBarrierOptimizer.cs`

该文件 817 行；下列 13 个类型声明。
文件级 using（9）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan = Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`

#### `YamaEngine.Vulkan.ResourceState`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanBarrierOptimizer.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>资源当前状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ImageLayout Layout` | 41 |  |
| `AccessFlags LastAccess` | 42 |  |
| `PipelineStageFlags LastStage` | 43 |  |
| `uint QueueFamilyIndex` | 44 |  |
| `bool IsInitialized` | 45 |  |

#### `YamaEngine.Vulkan.BufferBarrierRequest`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanBarrierOptimizer.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>屏障请求 (buffer)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Buffer Buffer` | 51 |  |
| `ulong Offset` | 52 |  |
| `ulong Size` | 53 |  |
| `AccessFlags SrcAccess` | 54 |  |
| `AccessFlags DstAccess` | 55 |  |
| `PipelineStageFlags SrcStage` | 56 |  |
| `PipelineStageFlags DstStage` | 57 |  |
| `uint SrcQueueFamily` | 58 |  |
| `uint DstQueueFamily` | 59 |  |

#### `YamaEngine.Vulkan.ImageBarrierRequest`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanBarrierOptimizer.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>屏障请求 (image)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Image Image` | 65 |  |
| `ImageSubresourceRange Range` | 66 |  |
| `ImageLayout OldLayout` | 67 |  |
| `ImageLayout NewLayout` | 68 |  |
| `AccessFlags SrcAccess` | 69 |  |
| `AccessFlags DstAccess` | 70 |  |
| `PipelineStageFlags SrcStage` | 71 |  |
| `PipelineStageFlags DstStage` | 72 |  |
| `uint SrcQueueFamily` | 73 |  |
| `uint DstQueueFamily` | 74 |  |

#### `YamaEngine.Vulkan.MemoryBarrierRequest`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanBarrierOptimizer.cs:78`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>内存屏障请求。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AccessFlags SrcAccess` | 80 |  |
| `AccessFlags DstAccess` | 81 |  |
| `PipelineStageFlags SrcStage` | 82 |  |
| `PipelineStageFlags DstStage` | 83 |  |

#### `YamaEngine.Vulkan.BarrierOptimizerStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanBarrierOptimizer.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>屏障优化器统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalRequests` | 89 |  |
| `int MergedBarriers` | 90 |  |
| `int SkippedRedundant` | 91 |  |
| `int SubmittedBarriers` | 92 |  |
| `long SavedBarriers` | 93 |  |
| `float MergeRate` | 95 |  |
| `override string ToString()` | 98 |  |

#### `YamaEngine.Vulkan.ResourceStateTracker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanBarrierOptimizer.cs:111`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 资源状态跟踪器。记录每个 image/buffer 当前的 layout/access/stage。 / 用于判断是否需要 barrier，避免冗余 barrier。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void SetImageState(Image img, ImageLayout layout, AccessFlags access,` | 118 | summary>记录/更新 image 状态。</summary> |
| `bool TryGetImageState(Image img, out ResourceState state)` | 135 | summary>查询 image 当前状态。</summary> |
| `void SetBufferState(Buffer buf, AccessFlags access, PipelineStageFlags stage,` | 141 | summary>记录/更新 buffer 状态。</summary> |
| `bool TryGetBufferState(Buffer buf, out ResourceState state)` | 157 | summary>查询 buffer 当前状态。</summary> |
| `bool NeedsImageBarrier(Image img, ImageLayout targetLayout,` | 163 | summary>判断是否需要 image barrier。</summary> |
| `bool NeedsBufferBarrier(Buffer buf, AccessFlags targetAccess,` | 202 | summary>判断是否需要 buffer barrier。</summary> |
| `void Clear()` | 225 | summary>清空所有状态。</summary> |
| `int ImageStateCount` | 234 |  |
| `int BufferStateCount` | 235 |  |

#### `YamaEngine.Vulkan.BarrierBatcher`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanBarrierOptimizer.cs:245`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 屏障批处理器。收集一帧内的所有 barrier，最后一次性 submit。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void AddImageBarrier(in ImageBarrierRequest req)` | 261 | summary>添加一个 image barrier 请求。</summary> |
| `void AddBufferBarrier(in BufferBarrierRequest req)` | 295 | summary>添加一个 buffer barrier 请求。</summary> |
| `void AddMemoryBarrier(in MemoryBarrierRequest req)` | 317 | summary>添加一个 memory barrier 请求。</summary> |
| `void Submit(CommandBuffer cmd)` | 332 | summary>提交所有 barrier 到 command buffer。</summary> |
| `void Clear()` | 369 | summary>清空。</summary> |
| `int PendingCount` | 377 |  |

#### `YamaEngine.Vulkan.VulkanBarrierOptimizer`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanBarrierOptimizer.cs:406`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 屏障优化器主类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ResourceStateTracker StateTracker` | 413 |  |
| `ref BarrierOptimizerStats Stats` | 414 |  |
| `VulkanBarrierOptimizer()` | 416 |  |
| `void RequestImageLayoutTransition(Image img, ImageSubresourceRange range,` | 424 | summary>请求 image layout 转换。</summary> |
| `void RequestBufferAccessTransition(Buffer buf, ulong offset, ulong size,` | 466 | summary>请求 buffer access 转换。</summary> |
| `void RequestMemoryBarrier(AccessFlags srcAccess, AccessFlags dstAccess,` | 505 | summary>请求 memory barrier。</summary> |
| `void RequestQueueOwnershipTransfer(Image img, ImageSubresourceRange range,` | 519 | summary>请求 queue family ownership 转移。</summary> |
| `void Flush(CommandBuffer cmd)` | 541 | summary>提交所有 pending 的 barrier。</summary> |
| `void OnFrameBegin()` | 547 | summary>每帧开始时调用，清空状态。</summary> |
| `BarrierOptimizerStats GetStats()` | 553 | summary>获取统计。</summary> |
| `void ResetAllStates()` | 556 | summary>清空所有资源状态 (慎用)。</summary> |
| `void Dispose()` | 561 |  |

#### `YamaEngine.Vulkan.BarrierPatterns`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanBarrierOptimizer.cs:572`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>常用的 stage/access 组合。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | 577 | summary>undefined -> color attachment optimal。</summary> |
| `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | 585 | summary>color attachment -> present source。</summary> |
| `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | 593 | summary>undefined -> depth attachment optimal。</summary> |
| `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | 601 | summary>transfer dst -> shader read only。</summary> |
| `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | 609 | summary>shader read -> transfer dst。</summary> |
| `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | 617 | summary>color attachment -> shader read。</summary> |
| `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | 625 | summary>shader read -> color attachment。</summary> |
| `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | 635 | summary>host write -> vertex shader read。</summary> |
| `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | 643 | summary>transfer write -> vertex shader read。</summary> |
| `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | 651 | summary>transfer write -> shader read (uniform)。</summary> |
| `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | 659 | summary>shader write -> shader read (storage buffer)。</summary> |
| `static (PipelineStageFlags src, PipelineStageFlags dst, AccessFlags srcAccess, AccessFlags dstAccess)` | 667 | summary>shader write -> host read。</summary> |

#### `YamaEngine.Vulkan.GlobalBarriers`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanBarrierOptimizer.cs:680`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>全局屏障 helper。最简单的内存屏障，清空所有 cache。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static MemoryBarrierRequest Full()` | 683 | summary>全屏障 (所有 cache flush+invalidate)。慢但保险。</summary> |
| `static MemoryBarrierRequest HostToDevice()` | 693 | summary>host->device。</summary> |
| `static MemoryBarrierRequest DeviceToHost()` | 703 | summary>device->host。</summary> |

#### `YamaEngine.Vulkan.BarrierOptimizerMonitor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanBarrierOptimizer.cs:717`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<BarrierOptimizerStats> OnStatsUpdated` | 726 |  |
| `BarrierOptimizerMonitor(VulkanBarrierOptimizer opt, TimeSpan? interval = null)` | 728 |  |
| `BarrierOptimizerStats[] GetHistory()` | 748 |  |
| `void Dispose()` | 753 |  |

#### `YamaEngine.Vulkan.BarrierOptimizerVersion`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanBarrierOptimizer.cs:764`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Version = "1.0.0"` | 766 |  |
| `const string Description = "YamaEngine Vulkan Barrier Optimizer (state tracking + batch merge)"` | 767 |  |

#### `YamaEngine.Vulkan.BarrierOptimizerTestStub`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanBarrierOptimizer.cs:800`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool TestNeedsTransition(ImageLayout current, ImageLayout target)` | 802 |  |
| `static PipelineStageFlags TestNarrowMask(PipelineStageFlags mask)` | 805 |  |
| `static int TestCountBarriers(int mem, int buf, int img)` | 812 |  |

### 源文件 `YamaEngine/Vulkan/VulkanCommandList.cs`

该文件 1709 行；下列 5 个类型声明。
文件级 using（12）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan = Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Extensions.EXT`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.RHI.Vulkan.Win32Interop`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandList.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static extern bool SetEvent(IntPtr hEvent)` | 23 |  |
| `static extern bool ResetEvent(IntPtr hEvent)` | 26 |  |

#### `YamaEngine.RHI.Vulkan.VulkanFence`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandList.cs:33`
- 继承/泛型尾缀：`: RHIFence`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VulkanFence(VulkanDevice device, ulong initialValue)` | 39 |  |
| `override ulong CompletedValue` | 45 |  |
| `override void Signal(ulong value)` | 47 |  |
| `override bool SetEventOnCompletion(ulong value, IntPtr waitEvent)` | 52 |  |
| `override void Wait(ulong value, uint timeoutMs = uint.MaxValue)` | 76 |  |
| `override void Dispose()` | 82 |  |

#### `YamaEngine.RHI.Vulkan.VkCommandPoolManager`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandList.cs:95`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VkCommandPoolManager(VulkanDevice device, uint queueFamilyIndex)` | 103 |  |
| `CommandBuffer GetOrCreateBuffer(int threadId)` | 109 |  |
| `CommandPool GetOrCreatePool(int threadId)` | 134 | summary> |
| `void ReturnBuffer(int threadId, CommandBuffer cmd)` | 139 |  |
| `void ResetPools()` | 145 |  |
| `void Dispose()` | 167 |  |

#### `YamaEngine.RHI.Vulkan.VulkanCommandQueue`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandList.cs:186`
- 继承/泛型尾缀：`: RHICommandQueue`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VulkanCommandQueue(VulkanDevice device, RHIQueueType type, uint queueFamilyIndex, Queue queue)` | 193 |  |
| `override void ExecuteCommandLists(RHICommandList[] commandLists)` | 201 |  |
| `override void Signal(RHIFence fence, ulong value)` | 285 |  |
| `override void Wait(RHIFence fence, ulong value)` | 340 |  |
| `override void Flush()` | 346 |  |
| `override void Dispose()` | 351 |  |

#### `YamaEngine.RHI.Vulkan.VulkanCommandList`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandList.cs:364`
- 继承/泛型尾缀：`: RHICommandList`
- 公开/受保护成员：78
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VulkanCommandList(VulkanDevice device, RHIQueueType type, string name)` | 398 |  |
| `override string Name` | 420 |  |
| `override RHIQueueType QueueType` | 421 |  |
| `override void Open()` | 425 |  |
| `override void Close()` | 448 |  |
| `override void Reset(RHIPipelineState? initialState = null)` | 463 |  |
| `override void ResourceBarrier(RHIResource resource, RHIResourceState stateBefore,` | 498 | summary>抽象方法实现：基于资源状态转换的 ResourceBarrier</summary> |
| `override void UAVBarrier(RHIResource? resource)` | 505 | summary>UAV 屏障（全局内存屏障）</summary> |
| `new void ResourceBarrier(RHIResourceBarrier barrier)` | 519 | summary>Vulkan 扩展：基于 RHIResourceBarrier 结构的屏障</summary> |
| `new void ResourceBarriers(RHIResourceBarrier[] barriers)` | 525 | summary>Vulkan 扩展：批量屏障</summary> |
| `override void CopyBufferRegion(RHIBuffer dst, ulong dstOffset, RHIBuffer src, ulong srcOffset, ulong numBytes)` | 641 |  |
| `override void CopyTextureRegion(RHITexture dst, uint dstSubresource, uint dstX, uint dstY, uint dstZ,` | 650 | summary>抽象方法实现：CopyTextureRegion (uint 版本)</summary> |
| `void CopyTextureRegion(RHITexture dst, int dstX, int dstY, int dstZ,` | 658 |  |
| `override void CopyResource(RHIResource dst, RHIResource src)` | 727 |  |
| `override void UpdateSubresources<T>(RHIResource dst, int subresource, T[] data) where T : struct` | 769 | summary>Vulkan 扩展：更新子资源数据</summary> |
| `override void ClearRenderTargetView(RHIDescriptorHandle rtvHandle, in Vector4 clearColor)` | 850 | summary>抽象方法实现：ClearRenderTargetView (in Vector4)</summary> |
| `override void ClearRenderTargetView(RHIDescriptorHandle rtv, Vector4 color)` | 857 |  |
| `override void ClearDepthStencilView(RHIDescriptorHandle dsvHandle, bool clearDepth, bool clearStencil, float depth, byte stencil)` | 921 | summary>抽象方法实现：ClearDepthStencilView (bool clearDepth/clearStencil)</summary> |
| `override void ClearDepthStencilView(RHIDescriptorHandle dsv, float depth, byte stencil, int flags = 3)` | 927 |  |
| `override void OMSetRenderTargets(RHIDescriptorHandle[] rtvs, RHIDescriptorHandle? dsv)` | 983 |  |
| `override void RSSetViewport(float x, float y, float width, float height, float minDepth, float maxDepth)` | 1073 |  |
| `override void RSSetViewports(RHIViewport[] viewports)` | 1080 |  |
| `override void RSSetScissorRect(int left, int top, int right, int bottom)` | 1090 |  |
| `override void RSSetScissorRects(RHIRect[] rects)` | 1097 |  |
| `new void SetViewport(RHIViewport viewport)` | 1109 |  |
| `new void SetViewports(RHIViewport[] viewports)` | 1116 |  |
| `new void SetScissorRect(RHIScissorRect rect)` | 1122 |  |
| `new void SetScissorRects(RHIScissorRect[] rects)` | 1129 |  |
| `override void SetPipelineState(RHIPipelineState pso)` | 1162 |  |
| `override void SetGraphicsRootSignature(RHIRootSignature rootSig)` | 1180 |  |
| `override void SetComputeRootSignature(RHIRootSignature rootSig)` | 1189 |  |
| `override void SetGraphicsRootDescriptorTable(uint rootParameterIndex, RHIDescriptorHandle handle)` | 1227 | summary>抽象方法实现：SetGraphicsRootDescriptorTable (uint)</summary> |
| `override void SetGraphicsRootDescriptorTable(int rootParamIndex, RHIDescriptorHandle handle)` | 1232 |  |
| `override void SetGraphicsRootConstantBufferView(uint rootParameterIndex, RHIBuffer buffer)` | 1240 | summary>抽象方法实现：SetGraphicsRootConstantBufferView (uint, RHIBuffer)</summary> |
| `override void SetGraphicsRootConstantBufferView(uint rootParameterIndex, ulong gpuAddress)` | 1246 | summary>虚拟方法 override：SetGraphicsRootConstantBufferView (uint, ulong gpuAddress)</summary> |
| `override void SetGraphicsRootShaderResourceView(uint rootParameterIndex, RHIBuffer buffer)` | 1252 | summary>虚拟方法 override：SetGraphicsRootShaderResourceView (uint, RHIBuffer)</summary> |
| `override void SetGraphicsRootShaderResourceView(uint rootParameterIndex, ulong gpuAddress)` | 1258 | summary>虚拟方法 override：SetGraphicsRootShaderResourceView (uint, ulong gpuAddress)</summary> |
| `override void SetGraphicsRootUnorderedAccessView(uint rootParameterIndex, RHIBuffer buffer)` | 1264 | summary>抽象方法实现：SetGraphicsRootUnorderedAccessView (uint, RHIBuffer)</summary> |
| `override void SetGraphicsRootUnorderedAccessView(uint rootParameterIndex, ulong gpuAddress)` | 1270 | summary>虚拟方法 override：SetGraphicsRootUnorderedAccessView (uint, ulong gpuAddress)</summary> |
| `new void SetGraphicsRootConstantBufferView(int rootParamIndex, ulong gpuVA)` | 1277 |  |
| `new void SetGraphicsRootShaderResourceView(int rootParamIndex, ulong gpuVA)` | 1282 |  |
| `new void SetGraphicsRootUnorderedAccessView(int rootParamIndex, ulong gpuVA)` | 1287 |  |
| `override void SetComputeRootDescriptorTable(uint rootParameterIndex, RHIDescriptorHandle handle)` | 1293 | summary>抽象方法实现：SetComputeRootDescriptorTable (uint)</summary> |
| `override void SetComputeRootDescriptorTable(int rootParamIndex, RHIDescriptorHandle handle)` | 1298 |  |
| `override void SetComputeRootConstantBufferView(uint rootParameterIndex, RHIBuffer buffer)` | 1305 | summary>抽象方法实现：SetComputeRootConstantBufferView (uint, RHIBuffer)</summary> |
| `override void SetComputeRootConstantBufferView(uint rootParameterIndex, ulong gpuAddress)` | 1311 | summary>虚拟方法 override：SetComputeRootConstantBufferView (uint, ulong)</summary> |
| `override void SetComputeRootShaderResourceView(uint rootParameterIndex, RHIBuffer buffer)` | 1317 | summary>虚拟方法 override：SetComputeRootShaderResourceView (uint, RHIBuffer)</summary> |
| `override void SetComputeRootShaderResourceView(uint rootParameterIndex, ulong gpuAddress)` | 1323 | summary>虚拟方法 override：SetComputeRootShaderResourceView (uint, ulong)</summary> |
| `override void SetComputeRootUnorderedAccessView(uint rootParameterIndex, RHIBuffer buffer)` | 1329 | summary>虚拟方法 override：SetComputeRootUnorderedAccessView (uint, RHIBuffer)</summary> |
| `override void SetComputeRootUnorderedAccessView(uint rootParameterIndex, ulong gpuAddress)` | 1335 | summary>虚拟方法 override：SetComputeRootUnorderedAccessView (uint, ulong)</summary> |
| `new void SetComputeRootConstantBufferView(int rootParamIndex, ulong gpuVA)` | 1342 |  |
| `new void SetComputeRootShaderResourceView(int rootParamIndex, ulong gpuVA)` | 1347 |  |
| `new void SetComputeRootUnorderedAccessView(int rootParamIndex, ulong gpuVA)` | 1352 |  |
| `override unsafe void SetGraphicsRoot32BitConstants<T>(uint rootParameterIndex, uint num32BitValues, in T data, uint destOffsetIn32BitValues)` | 1358 | summary>抽象方法实现：SetGraphicsRoot32BitConstants (泛型, in T)</summary> |
| `new void SetGraphicsRoot32BitConstants(int rootParamIndex, int num32BitValues, IntPtr data, int destOffset)` | 1368 | summary>Vulkan 扩展：SetGraphicsRoot32BitConstants (IntPtr 版本)</summary> |
| `override unsafe void SetComputeRoot32BitConstants<T>(uint rootParameterIndex, uint num32BitValues, in T data, uint destOffsetIn32BitValues)` | 1395 | summary>抽象方法实现：SetComputeRoot32BitConstants (泛型, in T)</summary> |
| `new void SetComputeRoot32BitConstants(int rootParamIndex, int num32BitValues, IntPtr data, int destOffset)` | 1405 | summary>Vulkan 扩展：SetComputeRoot32BitConstants (IntPtr 版本)</summary> |
| `override void IASetPrimitiveTopology(RHIPrimitiveTopology topology)` | 1477 |  |
| `override void IASetVertexBuffers(uint startSlot, RHIBuffer buffer, ulong offset, uint stride, uint sizeInBytes)` | 1483 | summary>抽象方法实现：IASetVertexBuffers (uint 版本)</summary> |
| `new void IASetVertexBuffers(int startSlot, RHIBuffer buffer, ulong stride, ulong offset)` | 1489 | summary>Vulkan 扩展：IASetVertexBuffers (ulong stride/offset)</summary> |
| `override void IASetIndexBuffer(RHIBuffer buffer, ulong offset, uint sizeInBytes, RHIFormat format)` | 1497 | summary>抽象方法实现：IASetIndexBuffer</summary> |
| `override void IASetIndexBuffer(RHIBuffer buffer, RHIFormat format, ulong offset)` | 1502 |  |
| `override void DrawInstanced(uint vertexCountPerInstance, uint instanceCount, uint startVertex, uint startInstance)` | 1517 | summary>抽象方法实现：DrawInstanced (uint)</summary> |
| `override void DrawIndexedInstanced(uint indexCountPerInstance, uint instanceCount, uint startIndex, int baseVertex, uint startInstance)` | 1523 | summary>抽象方法实现：DrawIndexedInstanced (uint)</summary> |
| `override void DispatchMesh(uint groupCountX, uint groupCountY, uint groupCountZ)` | 1530 | summary>抽象方法实现：DispatchMesh (uint)</summary> |
| `override void Dispatch(uint groupCountX, uint groupCountY, uint groupCountZ)` | 1537 | summary>抽象方法实现：Dispatch (uint)</summary> |
| `override void DrawInstanced(int vertexCount, int instanceCount, int startVertex, int startInstance)` | 1544 |  |
| `override void DrawIndexedInstanced(int indexCount, int instanceCount, int startIndex, int baseVertex, int startInstance)` | 1550 |  |
| `override void DrawIndexedInstancedIndirect(RHIBuffer argsBuffer, ulong argsOffset)` | 1556 |  |
| `override void DispatchMesh(int groupCountX, int groupCountY, int groupCountZ)` | 1562 |  |
| `override void Dispatch(int groupCountX, int groupCountY, int groupCountZ)` | 1568 |  |
| `override void DispatchIndirect(RHIBuffer argsBuffer, ulong argsOffset)` | 1573 |  |
| `override void OMSetStencilRef(uint refValue)` | 1582 | summary>抽象方法实现：OMSetStencilRef</summary> |
| `override void OMSetBlendFactor(in Vector4 blendFactor)` | 1588 | summary>抽象方法实现：OMSetBlendFactor (in Vector4)</summary> |
| `new void SetStencilRef(uint refValue)` | 1601 | summary>Vulkan 扩展：设置模板参考值</summary> |
| `new void SetBlendFactor(Vector4 blendFactor)` | 1607 | summary>Vulkan 扩展：设置混合因子</summary> |
| `new void SetPredication(RHIBuffer buffer, ulong alignedBufferOffset, bool opEqual)` | 1618 | summary>Vulkan 扩展：条件渲染（VK_EXT_conditional_rendering）</summary> |
| `override void Dispose()` | 1695 |  |

### 源文件 `YamaEngine/Vulkan/VulkanCommandPoolManager.cs`

该文件 792 行；下列 11 个类型声明。
文件级 using（10）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan = Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Threading`

#### `YamaEngine.Vulkan.CommandPoolType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandPoolManager.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>命令池类型。</summary>

#### `YamaEngine.Vulkan.CommandBufferLevelExt`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandPoolManager.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>命令缓冲级别。</summary>

#### `YamaEngine.Vulkan.CommandPoolStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandPoolManager.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>命令池统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalPoolsCreated` | 57 |  |
| `int ActivePools` | 58 |  |
| `int TotalCommandBuffersAllocated` | 59 |  |
| `int ActiveCommandBuffers` | 60 |  |
| `int PooledCommandBuffers` | 61 |  |
| `int ThreadCount` | 62 |  |
| `override string ToString()` | 64 |  |

#### `YamaEngine.Vulkan.CommandPoolWrapper`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandPoolManager.cs:78`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 单个 VkCommandPool 包装。负责分配/释放/重置 command buffer。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Silk.NET.Vulkan.CommandPool Handle` | 91 |  |
| `CommandPoolType Type` | 92 |  |
| `uint QueueFamilyIndex` | 93 |  |
| `int InUseCount` | 94 |  |
| `int FreeCount` | 95 |  |
| `CommandBuffer Allocate(CommandBufferLevelExt level = CommandBufferLevelExt.Primary)` | 108 | summary>分配一个 command buffer (优先从池拿)。</summary> |
| `CommandBuffer[] AllocateMany(int count, CommandBufferLevelExt level = CommandBufferLevelExt.Primary)` | 143 | summary>批量分配。</summary> |
| `void Free(CommandBuffer cb, CommandBufferLevelExt level = CommandBufferLevelExt.Primary)` | 151 | summary>释放 command buffer 回池 (不真正 free)。</summary> |
| `void BeginRecording(CommandBuffer cb, CommandBufferUsageFlags flags = 0,` | 165 | summary>开始录制。</summary> |
| `void EndRecording(CommandBuffer cb)` | 184 | summary>结束录制。</summary> |
| `void ResetBuffer(CommandBuffer cb, bool releaseResources = false)` | 192 | summary>重置单个 command buffer。</summary> |
| `void ResetPool(bool releaseResources = false)` | 199 | summary>重置整个 pool (释放所有 command buffer)。</summary> |
| `void Dispose()` | 215 |  |

#### `YamaEngine.Vulkan.ThreadCommandPools`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandPoolManager.cs:236`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 一个线程的所有命令池 (graphics/compute/transfer/transient)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ThreadId` | 246 |  |
| `CommandPoolWrapper GetPool(CommandPoolType type)` | 260 |  |
| `void ResetTransient()` | 312 | summary>重置瞬态池 (每帧调用)。</summary> |
| `CommandBuffer Allocate(CommandPoolType type, CommandBufferLevelExt level = CommandBufferLevelExt.Primary)` | 324 | summary>从指定类型池分配 command buffer。</summary> |
| `void Free(CommandBuffer cb, CommandPoolType type, CommandBufferLevelExt level = CommandBufferLevelExt.Primary)` | 330 | summary>释放。</summary> |
| `void Dispose()` | 335 |  |

#### `YamaEngine.Vulkan.VulkanCommandPoolManager`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandPoolManager.cs:352`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 命令池管理器主入口。每个线程一个 ThreadCommandPools。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vk Vk` | 371 |  |
| `Device Device` | 372 |  |
| `VulkanCommandPoolManager(Vk vk, Device device,` | 374 |  |
| `CommandBuffer Allocate(CommandPoolType type = CommandPoolType.Graphics,` | 396 | summary>从当前线程的池分配 command buffer。</summary> |
| `void Free(CommandBuffer cb, CommandPoolType type = CommandPoolType.Graphics,` | 405 | summary>释放 command buffer 回当前线程的池。</summary> |
| `void BeginRecording(CommandBuffer cb, CommandBufferUsageFlags flags = 0)` | 412 | summary>开始录制。</summary> |
| `void EndRecording(CommandBuffer cb)` | 419 | summary>结束录制。</summary> |
| `void ResetBuffer(CommandBuffer cb, bool releaseResources = false)` | 425 | summary>重置单个 command buffer。</summary> |
| `void OnFrameBegin(long frameIndex)` | 431 | summary>每帧开始：重置当前线程的 transient 池。</summary> |
| `void ResetAllTransient()` | 438 | summary>重置所有线程的 transient 池 (主线程调用，确保 GPU 完成)。</summary> |
| `OneTimeCommand BeginOneTime(CommandPoolType type = CommandPoolType.Transfer)` | 447 | summary>获取/创建一个"一次性命令缓冲"helper (submit 后自动 free)。</summary> |
| `CommandPoolStats GetStats()` | 461 | summary>获取统计。</summary> |
| `void Dispose()` | 483 |  |

#### `YamaEngine.Vulkan.OneTimeCommand`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandPoolManager.cs:498`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 一次性命令缓冲 helper。using 块结束自动 submit + free。 / 典型用法：上传数据、layout transition。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CommandBuffer CommandBuffer` | 505 |  |
| `unsafe void EndAndSubmit(Queue queue)` | 516 | summary>结束并提交到队列。</summary> |
| `void Dispose()` | 533 |  |

#### `YamaEngine.Vulkan.CommandRecordingHelper`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandPoolManager.cs:549`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>命令缓冲录制辅助。提供常用的命令组合。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void PipelineBarrier(CommandBuffer cmd, PipelineStageFlags srcStage,` | 552 | summary>pipeline barrier 包装。</summary> |
| `static void TransitionImageLayout(CommandBuffer cmd, Image image,` | 571 | summary>简单的 image layout 转换。</summary> |
| `static void CopyBuffer(CommandBuffer cmd, Buffer src, Buffer dst,` | 594 | summary>buffer 拷贝。</summary> |
| `static void CopyBufferToImage(CommandBuffer cmd, Buffer src, Image dst,` | 607 | summary>buffer 到 image 拷贝。</summary> |
| `static void CopyImageToBuffer(CommandBuffer cmd, Image src, ImageLayout srcLayout,` | 618 | summary>image 到 buffer 拷贝。</summary> |
| `static void ClearColorImage(CommandBuffer cmd, Image image, ImageLayout layout,` | 629 | summary>清空颜色附件。</summary> |
| `static void ClearDepthStencilImage(CommandBuffer cmd, Image image, ImageLayout layout,` | 636 | summary>清空深度模板附件。</summary> |

#### `YamaEngine.Vulkan.CommandBufferLeakDetector`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandPoolManager.cs:648`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>命令缓冲泄漏检测。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CommandBuffer Buffer` | 656 |  |
| `int ThreadId` | 657 |  |
| `long Frame` | 658 |  |
| `string Tag` | 659 |  |
| `DateTime AcquiredAt` | 660 |  |
| `bool Enabled` | 663 |  |
| `void TrackAllocate(CommandBuffer cb, string tag = null)` | 669 |  |
| `void TrackFree(CommandBuffer cb)` | 685 |  |
| `int ActiveCount` | 691 |  |
| `void DumpLeaks(System.IO.TextWriter writer)` | 696 |  |

#### `YamaEngine.Vulkan.CommandPoolMonitor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandPoolManager.cs:714`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<CommandPoolStats> OnStatsUpdated` | 723 |  |
| `CommandPoolMonitor(VulkanCommandPoolManager mgr, TimeSpan? interval = null)` | 725 |  |
| `CommandPoolStats[] GetHistory()` | 745 |  |
| `void Dispose()` | 750 |  |

#### `YamaEngine.Vulkan.CommandPoolVersion`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanCommandPoolManager.cs:761`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Version = "1.0.0"` | 763 |  |
| `const string Description = "YamaEngine Vulkan Command Pool Manager (thread-local, per-frame reset)"` | 764 |  |

### 源文件 `YamaEngine/Vulkan/VulkanDebugMarker.cs`

该文件 742 行；下列 15 个类型声明。
文件级 using（9）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Extensions.EXT`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Generic`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Text`

#### `YamaEngine.Vulkan.DebugColor`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanDebugMarker.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>调试标记颜色 (RGBA, 0~1)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float R, G, B, A` | 37 |  |
| `DebugColor(float r, float g, float b, float a = 1f)` | 39 |  |
| `static DebugColor Red` | 42 |  |
| `static DebugColor Green` | 43 |  |
| `static DebugColor Blue` | 44 |  |
| `static DebugColor Yellow` | 45 |  |
| `static DebugColor Cyan` | 46 |  |
| `static DebugColor Magenta` | 47 |  |
| `static DebugColor White` | 48 |  |
| `static DebugColor Gray` | 49 |  |
| `static DebugColor Orange` | 50 |  |
| `static DebugColor Purple` | 51 |  |
| `static DebugColor ForPassType(string passType)` | 54 | summary>按 pass 类型给个默认颜色。</summary> |

#### `YamaEngine.Vulkan.DebugMessageSeverity`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanDebugMarker.cs:70`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`

#### `YamaEngine.Vulkan.DebugMessageType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanDebugMarker.cs:81`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`

#### `YamaEngine.Vulkan.DebugObjectType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanDebugMarker.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>调试对象类型。</summary>

#### `YamaEngine.Vulkan.DebugMarkerStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanDebugMarker.cs:122`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>调试统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ObjectNamesSet` | 124 |  |
| `int BeginLabels` | 125 |  |
| `int EndLabels` | 126 |  |
| `int InsertLabels` | 127 |  |
| `int MessagesReceived` | 128 |  |
| `int ValidationErrors` | 129 |  |
| `int ValidationWarnings` | 130 |  |
| `int PerformanceWarnings` | 131 |  |
| `override string ToString()` | 133 |  |
| `delegate void DebugMessageCallback(DebugMessageSeverity severity, DebugMessageType type,` | 144 | summary>调试消息回调委托。</summary> |

#### `YamaEngine.Vulkan.DebugMessenger`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDebugMarker.cs:150`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / debug messenger 回调。validation layer 的消息都走这里。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DebugMessenger(Vk vk, Instance instance, ExtDebugUtils ext,` | 161 |  |
| `void Create()` | 174 |  |
| `void Dispose()` | 217 |  |

#### `YamaEngine.Vulkan.VulkanDebugMarker`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDebugMarker.cs:234`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：29
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 调试标记管理器主类。 / 用 VK_EXT_debug_utils 给 Vulkan 对象起名字、给 command buffer 加 scope label。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsEnabled` | 247 |  |
| `ref DebugMarkerStats Stats` | 248 |  |
| `VulkanDebugMarker(Vk vk, Instance instance, Device device)` | 250 |  |
| `void SetObjectName(ulong handle, DebugObjectType type, string name)` | 265 | summary>给对象起名字。</summary> |
| `void SetObjectTag(ulong handle, DebugObjectType type, ulong tagName,` | 293 | summary>给对象打 tag (二进制数据)。</summary> |
| `void BeginLabel(CommandBuffer cmd, string name, DebugColor? color = null)` | 314 | summary>开始一个 debug label (command buffer 内)。</summary> |
| `void EndLabel(CommandBuffer cmd)` | 330 | summary>结束一个 debug label。</summary> |
| `void InsertLabel(CommandBuffer cmd, string name, DebugColor? color = null)` | 338 | summary>插入一个 marker (不配对 begin/end)。</summary> |
| `void BeginQueueLabel(Queue queue, string name, DebugColor? color = null)` | 354 | summary>开始一个 queue label (跨多个 command buffer)。</summary> |
| `void EndQueueLabel(Queue queue)` | 369 | summary>结束 queue label。</summary> |
| `void SubmitMessage(DebugMessageSeverity severity, DebugMessageType type,` | 376 | summary>提交消息 (主动发，不靠 validation)。</summary> |
| `void NameBuffer(Buffer buf, string name)` | 396 |  |
| `void NameImage(Image img, string name)` | 398 |  |
| `void NameImageView(ImageView view, string name)` | 400 |  |
| `void NameSampler(Sampler s, string name)` | 402 |  |
| `void NamePipeline(Pipeline p, string name)` | 404 |  |
| `void NamePipelineLayout(PipelineLayout p, string name)` | 406 |  |
| `void NameDescriptorSet(DescriptorSet s, string name)` | 408 |  |
| `void NameDescriptorSetLayout(DescriptorSetLayout s, string name)` | 410 |  |
| `void NameRenderPass(RenderPass rp, string name)` | 412 |  |
| `void NameFramebuffer(Framebuffer fb, string name)` | 414 |  |
| `void NameCommandBuffer(CommandBuffer cb, string name)` | 416 |  |
| `void NameSemaphore(Semaphore s, string name)` | 418 |  |
| `void NameFence(Fence f, string name)` | 420 |  |
| `void NameDeviceMemory(ulong handle, string name)` | 422 |  |
| `void NameShaderModule(ShaderModule m, string name)` | 424 |  |
| `int NamedObjectCount` | 428 | summary>获取已命名对象数量。</summary> |
| `DebugMarkerStats GetStats()` | 434 | summary>获取统计。</summary> |
| `void Dispose()` | 468 |  |

#### `YamaEngine.Vulkan.DebugScope`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Vulkan/VulkanDebugMarker.cs:482`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / Debug scope，用 using 块自动 begin/end label。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DebugScope(VulkanDebugMarker marker, CommandBuffer cmd, string name, DebugColor? color = null)` | 488 |  |
| `void Dispose()` | 497 |  |

#### `YamaEngine.Vulkan.QueueDebugScope`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Vulkan/VulkanDebugMarker.cs:505`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>Queue scope。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `QueueDebugScope(VulkanDebugMarker marker, Queue queue, string name, DebugColor? color = null)` | 511 |  |
| `void Dispose()` | 520 |  |

#### `YamaEngine.Vulkan.DefaultDebugMessageHandler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanDebugMarker.cs:532`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>默认的 validation 消息处理器。打到 console。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DefaultDebugMessageHandler(DebugMarkerStats stats,` | 538 |  |
| `void Handle(DebugMessageSeverity severity, DebugMessageType type, string message)` | 547 |  |

#### `YamaEngine.Vulkan.DebugNamingHelper`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanDebugMarker.cs:591`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>批量命名辅助。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void NameSwapchainImages(VulkanDebugMarker marker, SwapchainImage[] images, string prefix = "Swapchain")` | 594 | summary>给 swapchain images 批量命名。</summary> |
| `static void NameBuffers(VulkanDebugMarker marker, Buffer[] buffers, string prefix)` | 605 | summary>给一组 buffer 命名。</summary> |
| `static void NameImages(VulkanDebugMarker marker, Image[] images, string prefix)` | 613 | summary>给一组 image 命名。</summary> |

#### `YamaEngine.Vulkan.DebugLogger`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanDebugMarker.cs:626`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>调试日志记录器。把 validation 消息存到文件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DebugLogger(string logPath, int maxEntries = 10000)` | 634 |  |
| `void Log(DebugMessageSeverity severity, DebugMessageType type, string message)` | 640 |  |
| `void Flush()` | 650 |  |
| `int EntryCount` | 667 |  |

#### `YamaEngine.Vulkan.DebugMarkerVersion`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanDebugMarker.cs:677`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Version = "1.0.0"` | 679 |  |
| `const string Description = "YamaEngine Vulkan Debug Marker (VK_EXT_debug_utils)"` | 680 |  |

#### `YamaEngine.Vulkan.DebugMarkerExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanDebugMarker.cs:709`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>VulkanDebugMarker 扩展方法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static DebugScope BeginScope(this VulkanDebugMarker marker, CommandBuffer cmd,` | 712 | summary>创建一个 using scope。</summary> |
| `static QueueDebugScope BeginQueueScope(this VulkanDebugMarker marker, Queue queue,` | 719 | summary>创建一个 queue using scope。</summary> |

#### `YamaEngine.Vulkan.DebugMarkerTestStub`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanDebugMarker.cs:730`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool TestColorEquals(DebugColor a, DebugColor b)` | 732 |  |
| `static DebugColor TestForPassType(string pass)` | 737 |  |

### 源文件 `YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs`

该文件 1991 行；下列 29 个类型声明。
文件级 using（10）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan = Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Threading`

#### `YamaEngine.Vulkan.DescriptorPoolCreateFlagsExt`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:38`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`

#### `YamaEngine.Vulkan.DescriptorCategory`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>描述符类型分类，用于配额管理。</summary>

#### `YamaEngine.Vulkan.DescriptorPoolQuota`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>描述符池配额。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<DescriptorType, uint> MaxPerType` | 70 | summary>每种类型的最大数量。</summary> |
| `uint MaxSets` | 72 | summary>set 总数。</summary> |
| `uint SetsPerPool` | 74 | summary>每个池子里 set 数量。</summary> |
| `static DescriptorPoolQuota Default` | 76 |  |
| `static DescriptorPoolQuota Bindless` | 96 |  |
| `static DescriptorPoolQuota Conservative` | 109 |  |

#### `YamaEngine.Vulkan.DescriptorPoolStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:131`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>描述符池统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PoolCount` | 133 |  |
| `int TotalSetsAllocated` | 134 |  |
| `int TotalSetsFreed` | 135 |  |
| `int CurrentSetsInUse` | 136 |  |
| `Dictionary<DescriptorType, uint> UsedPerType` | 137 |  |
| `Dictionary<DescriptorType, uint> CapacityPerType` | 138 |  |
| `override string ToString()` | 140 |  |

#### `YamaEngine.Vulkan.DescriptorPool`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:164`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 一个 VkDescriptorPool 的包装。负责分配/释放 VkDescriptorSet。 / 满了返回 false 让上层建新池。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DescriptorPoolHandle Handle` | 176 |  |
| `uint MaxSets` | 177 |  |
| `uint SetsInUse` | 178 |  |
| `bool IsFull` | 179 |  |
| `bool SupportsFree` | 180 |  |
| `bool TryAllocate(DescriptorSetLayout layout, out DescriptorSet set)` | 198 | summary>尝试分配一个 set。</summary> |
| `bool TryAllocateMany(DescriptorSetLayout layout, uint count, DescriptorSet[] outSets)` | 230 | summary>尝试分配多个 set。</summary> |
| `bool FreeSet(DescriptorSet set)` | 261 | summary>释放单个 set (只有 FreeDescriptorSet 模式才能用)。</summary> |
| `void Reset()` | 280 | summary>重置整个池 (释放所有 set)。</summary> |
| `void Dispose()` | 292 |  |

#### `YamaEngine.Vulkan.DescriptorPoolHandle`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:299`
- 继承/泛型尾缀：`: IEquatable<DescriptorPoolHandle>`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>描述符池句柄。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly ulong Native` | 301 |  |
| `DescriptorPoolHandle(ulong native)` | 302 |  |
| `bool IsValid` | 303 |  |
| `bool Equals(DescriptorPoolHandle other)` | 304 |  |
| `override bool Equals(object obj)` | 305 |  |
| `override int GetHashCode()` | 306 |  |
| `static bool operator ==(DescriptorPoolHandle a, DescriptorPoolHandle b)` | 307 |  |
| `static bool operator !=(DescriptorPoolHandle a, DescriptorPoolHandle b)` | 308 |  |

#### `YamaEngine.Vulkan.DescriptorSetRecycler`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:320`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 描述符 set 回收站。一帧用完的 set 不立刻 free，先收着， / 下一帧同一个 layout 要 set 的时候直接发出去。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Recycle(ulong layoutHash, DescriptorSet set)` | 328 | summary>回收一个 set。</summary> |
| `bool TryGet(ulong layoutHash, out DescriptorSet set)` | 343 | summary>尝试拿一个回收的 set。</summary> |
| `void Clear()` | 356 | summary>清空所有回收的 set (池子被 reset 了)。</summary> |
| `int Count` | 362 | summary>当前回收站大小。</summary> |

#### `YamaEngine.Vulkan.DescriptorPoolGroup`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:384`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 描述符池组。负责管理多个 VkDescriptorPool，自动扩容。 / 上层只管要 set，不用关心具体哪个池。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PoolCount` | 397 |  |
| `int CurrentSetsInUse` | 398 |  |
| `DescriptorPoolGroup(Vk vk, Device device, DescriptorPoolCreateFlagsExt flags,` | 400 |  |
| `bool TryAllocate(DescriptorSetLayout layout, ulong layoutHash, out DescriptorSet set)` | 412 | summary>分配一个 set。</summary> |
| `bool TryAllocateMany(DescriptorSetLayout layout, ulong layoutHash,` | 441 | summary>批量分配同 layout 的 set。</summary> |
| `void Recycle(ulong layoutHash, DescriptorSet set)` | 478 | summary>回收一个 set (给 FreeDescriptorSet 模式)。</summary> |
| `void ResetAll()` | 488 | summary>重置所有池。</summary> |
| `void ResetCurrent()` | 501 | summary>重置当前池。</summary> |
| `DescriptorPoolStats GetStats()` | 558 |  |
| `void Dispose()` | 574 |  |

#### `YamaEngine.Vulkan.DescriptorWriter`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:590`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>描述符写入构建器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DescriptorWriter(Vk vk, Device device)` | 601 |  |
| `DescriptorWriter WriteUniformBuffer(uint binding, Buffer buffer, ulong offset, ulong range)` | 608 | summary>写 uniform buffer。</summary> |
| `DescriptorWriter WriteStorageBuffer(uint binding, Buffer buffer, ulong offset, ulong range)` | 629 | summary>写 storage buffer。</summary> |
| `DescriptorWriter WriteCombinedImageSampler(uint binding, Sampler sampler,` | 649 | summary>写 combined image sampler。</summary> |
| `DescriptorWriter WriteStorageImage(uint binding, ImageView view, ImageLayout layout)` | 671 | summary>写 storage image。</summary> |
| `DescriptorWriter WriteSampledImage(uint binding, ImageView view, ImageLayout layout)` | 690 | summary>写 sampled image。</summary> |
| `DescriptorWriter WriteSampler(uint binding, Sampler sampler)` | 709 | summary>写 sampler。</summary> |
| `DescriptorWriter WriteInputAttachment(uint binding, ImageView view, ImageLayout layout)` | 727 | summary>写 input attachment。</summary> |
| `void UpdateSet(DescriptorSet set)` | 746 | summary>执行写入。</summary> |

#### `YamaEngine.Vulkan.BindlessDescriptorManager`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:800`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / bindless 描述符管理。一个大 set 里塞所有贴图/buffer， / shader 通过 NonUniform resource index 访问。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DescriptorSet Set` | 815 |  |
| `DescriptorSetLayout Layout` | 816 |  |
| `uint MaxCount` | 817 |  |
| `int AllocatedCount` | 818 |  |
| `int FreeCount` | 819 |  |
| `BindlessDescriptorManager(Vk vk, Device device, DescriptorType descType,` | 821 |  |
| `uint BindImage(ulong imageId, ImageView view, ImageLayout layout, Sampler sampler = default,` | 914 | summary>绑定一个 image，返回它的 index。</summary> |
| `uint BindBuffer(ulong bufferId, Buffer buffer, ulong offset, ulong range, uint binding = 0)` | 949 | summary>绑定一个 buffer，返回 index。</summary> |
| `void Unbind(ulong resourceId)` | 983 | summary>解绑。</summary> |
| `bool IsBound(ulong resourceId)` | 995 | summary>查询某个资源是否已绑定。</summary> |
| `uint? GetIndex(ulong resourceId)` | 1001 | summary>查询资源的 index。</summary> |
| `void Dispose()` | 1017 |  |

#### `YamaEngine.Vulkan.DescriptorSetLayoutCache`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1039`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 描述符 set layout 缓存。相同的 binding 描述只创建一次 layout， / 这是 Vulkan 性能优化的关键点之一。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DescriptorSetLayoutCache(Vk vk, Device device)` | 1047 |  |
| `DescriptorSetLayout GetOrCreate(DescriptorSetLayoutBinding[] bindings,` | 1054 | summary>获取或创建 layout。</summary> |
| `bool TryGet(DescriptorSetLayoutBinding[] bindings,` | 1087 | summary>查询是否已缓存。</summary> |
| `int Count` | 1095 | summary>当前缓存数量。</summary> |
| `void Dispose()` | 1124 |  |

#### `YamaEngine.Vulkan.VulkanDescriptorPoolManager`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1145`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 描述符池管理器主入口。 / 一个 frame 用一个 DescriptorPoolGroup，帧结束时 reset。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DescriptorSetLayoutCache LayoutCache` | 1171 |  |
| `VulkanDescriptorPoolManager(Vk vk, Device device,` | 1173 |  |
| `bool AllocateFrameSet(DescriptorSetLayout layout, ulong layoutHash, out DescriptorSet set)` | 1197 | summary>从当前帧池分配 set。</summary> |
| `bool AllocatePersistentSet(DescriptorSetLayout layout, ulong layoutHash, out DescriptorSet set)` | 1206 | summary>从持久池分配 set。</summary> |
| `bool AllocateFrameSets(DescriptorSetLayout layout, ulong layoutHash,` | 1214 | summary>批量分配。</summary> |
| `void FreePersistentSet(ulong layoutHash, DescriptorSet set)` | 1224 | summary>回收持久 set。</summary> |
| `void OnFrameEnd(int frameIndex)` | 1231 | summary>每帧结束调用，reset 当前帧池。</summary> |
| `BindlessDescriptorManager GetOrCreateBindless(DescriptorType type, uint maxCount, uint binding)` | 1240 | summary>获取/创建 bindless 管理器。</summary> |
| `DescriptorWriter CreateWriter()` | 1253 | summary>创建一个 DescriptorWriter。</summary> |
| `DescriptorPoolStats GetStats()` | 1259 | summary>获取统计。</summary> |
| `DescriptorPoolStats[] GetFrameStats()` | 1267 | summary>获取每帧池统计。</summary> |
| `DescriptorPoolStats GetPersistentStats()` | 1276 | summary>获取持久池统计。</summary> |
| `void Dispose()` | 1281 |  |

#### `YamaEngine.Vulkan.ThreadLocalDescriptorPool`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1298`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 线程本地的描述符池。多线程录制命令时每个线程独立池，避免锁竞争。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ThreadLocalDescriptorPool(Vk vk, Device device, in DescriptorPoolQuota quota)` | 1307 |  |
| `bool TryAllocate(DescriptorSetLayout layout, ulong layoutHash, out DescriptorSet set)` | 1321 | summary>从当前线程池分配 set。</summary> |
| `void ResetCurrentThread()` | 1327 | summary>重置当前线程池。</summary> |
| `void ResetAll()` | 1333 | summary>重置所有线程池 (主线程调用)。</summary> |
| `void Dispose()` | 1341 |  |

#### `YamaEngine.Vulkan.DescriptorPoolDebugger`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1357`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>描述符池调试器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DescriptorPoolDebugger(VulkanDescriptorPoolManager mgr)` | 1361 |  |
| `string DumpStats()` | 1366 |  |

#### `YamaEngine.Vulkan.PipelineLayoutCache`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1385`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>Pipeline layout 缓存。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PipelineLayoutCache(Vk vk, Device device, DescriptorSetLayoutCache layoutCache)` | 1393 |  |
| `PipelineLayout GetOrCreate(DescriptorSetLayout[] setLayouts,` | 1400 |  |
| `void Dispose()` | 1457 |  |

#### `YamaEngine.Vulkan.DescriptorPoolConfigBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1473`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>描述符池配置 builder。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DescriptorPoolConfigBuilder WithFrameQuota(in DescriptorPoolQuota q)` | 1479 |  |
| `DescriptorPoolConfigBuilder WithPersistentQuota(in DescriptorPoolQuota q)` | 1482 |  |
| `DescriptorPoolConfigBuilder WithFramesInFlight(int n)` | 1485 |  |
| `(DescriptorPoolQuota frame, DescriptorPoolQuota persistent, int fif) Build()` | 1488 |  |

#### `YamaEngine.Vulkan.DescriptorUpdateHelper`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1501`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>描述符更新辅助。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static unsafe void UpdateUniformBuffers(Vk vk, Device device, DescriptorSet set,` | 1504 | summary>批量更新 uniform buffer 描述符。</summary> |
| `static unsafe void UpdateCombinedImageSamplers(Vk vk, Device device, DescriptorSet set,` | 1540 | summary>批量更新 combined image sampler 描述符。</summary> |

#### `YamaEngine.Vulkan.IDescriptorAllocator`

- 类别：`public interface`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1581`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>描述符分配器接口。</summary>

#### `YamaEngine.Vulkan.RHIDescriptorAllocator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1590`
- 继承/泛型尾缀：`: IDescriptorAllocator`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>RHI 桥接的实现。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDescriptorAllocator(VulkanDescriptorPoolManager mgr)` | 1593 |  |
| `bool AllocateFrameSet(DescriptorSetLayout layout, ulong hash, out DescriptorSet set)` | 1594 |  |
| `bool AllocatePersistentSet(DescriptorSetLayout layout, ulong hash, out DescriptorSet set)` | 1596 |  |
| `void FreePersistentSet(ulong hash, DescriptorSet set)` | 1598 |  |
| `void OnFrameEnd(int frameIndex)` | 1599 |  |

#### `YamaEngine.Vulkan.DescriptorAllocationHistory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1607`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>分配历史记录，调试泄漏用。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DescriptorSet Set` | 1616 |  |
| `ulong LayoutHash` | 1617 |  |
| `long FrameIndex` | 1618 |  |
| `DateTime Timestamp` | 1619 |  |
| `string Tag` | 1620 |  |
| `void RecordAllocate(DescriptorSet set, ulong layoutHash, long frame, string tag = null)` | 1623 |  |
| `void RecordFree(DescriptorSet set)` | 1641 |  |
| `int ActiveCount` | 1646 |  |
| `void DumpActive(System.IO.TextWriter writer)` | 1651 |  |

#### `YamaEngine.Vulkan.DescriptorPoolMonitor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1670`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>后台监控。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<DescriptorPoolStats> OnStatsUpdated` | 1679 |  |
| `DescriptorPoolMonitor(VulkanDescriptorPoolManager mgr, TimeSpan? interval = null)` | 1681 |  |
| `DescriptorPoolStats[] GetHistory()` | 1701 |  |
| `void Dispose()` | 1706 |  |

#### `YamaEngine.Vulkan.DescriptorPoolVersion`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1717`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Version = "1.0.0"` | 1719 |  |
| `const string Description = "YamaEngine Vulkan Descriptor Pool Manager (bindless-ready)"` | 1720 |  |

#### `YamaEngine.Vulkan.InlineUniformBlockWriter`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1769`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>内联 uniform block 写入器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReadOnlySpan<byte> Data` | 1780 | summary>最近一次 Update 提交的托管副本（可复核 / 回放）。</summary> |
| `int Size` | 1782 | summary>最近一次 Update 提交的字节数。</summary> |
| `InlineUniformBlockWriter(Vk vk, Device device, DescriptorSet set,` | 1784 |  |
| `unsafe void Update(byte* data, int size)` | 1794 |  |

#### `YamaEngine.Vulkan.DescriptorAllocationStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1833`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>分配策略。</summary>

#### `YamaEngine.Vulkan.DescriptorAllocationConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1844`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>策略配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DescriptorAllocationStrategy Strategy` | 1846 |  |
| `bool UseBindless` | 1847 |  |
| `uint BindlessImageCount` | 1848 |  |
| `uint BindlessBufferCount` | 1849 |  |
| `int FramesInFlight` | 1850 |  |
| `int MaxRecycledPerLayout` | 1851 |  |

#### `YamaEngine.Vulkan.DescriptorPoolManagerFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1859`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>描述符池管理器工厂。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static VulkanDescriptorPoolManager Create(Vk vk, Device device,` | 1861 |  |
| `static VulkanDescriptorPoolManager CreateForBindless(Vk vk, Device device)` | 1869 |  |

#### `YamaEngine.Vulkan.DescriptorPoolTestStub`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1880`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ulong TestLayoutHash(DescriptorSetLayoutBinding[] bindings)` | 1882 |  |
| `static bool TestQuotaEnough(in DescriptorPoolQuota q, DescriptorType t, uint need)` | 1896 |  |

#### `YamaEngine.Vulkan.DescriptorPoolGC`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1910`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 描述符池垃圾回收。定期把过期的池子清掉。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DescriptorPoolGC(VulkanDescriptorPoolManager mgr, TimeSpan? interval = null)` | 1916 |  |
| `void Start()` | 1922 |  |
| `void Stop()` | 1927 |  |
| `void Collect()` | 1932 |  |
| `void Dispose()` | 1944 |  |

#### `YamaEngine.Vulkan.FrameDescriptorTracker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptorPoolManager.cs:1955`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>每帧分配跟踪。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void RecordAllocate(long frame)` | 1961 |  |
| `void RecordFree(long frame)` | 1970 |  |
| `(int alloc, int free) GetFrame(long frame)` | 1979 |  |

### 源文件 `YamaEngine/Vulkan/VulkanDescriptors.cs`

该文件 824 行；下列 6 个类型声明。
文件级 using（8）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan = Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.RHI.Vulkan.VkDescriptorHandleEncoder`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptors.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const ulong TypeShift = 60` | 23 |  |

#### `YamaEngine.RHI.Vulkan.HandleType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptors.cs:25`
- 继承/泛型尾缀：`: ulong`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHIDescriptorHandle EncodeIndex(HandleType type, int index)` | 34 |  |
| `static RHIDescriptorHandle EncodeImageView(HandleType type, ImageView view)` | 44 |  |
| `static HandleType GetHandleType(RHIDescriptorHandle handle)` | 54 |  |
| `static int GetDescriptorIndex(RHIDescriptorHandle handle)` | 59 |  |
| `static ImageView GetImageView(RHIDescriptorHandle handle)` | 64 |  |

#### `YamaEngine.RHI.Vulkan.VulkanDescriptorHeap`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptors.cs:75`
- 继承/泛型尾缀：`: RHIDescriptorHeap`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VulkanDescriptorHeap(VulkanDevice device, RHIDescriptorHeapType type, int capacity, bool shaderVisible)` | 87 |  |
| `override RHIDescriptorHandle Allocate()` | 181 |  |
| `override void Free(RHIDescriptorHandle handle)` | 196 |  |
| `override void Dispose()` | 203 |  |

#### `YamaEngine.RHI.Vulkan.SamplerCache`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptors.cs:226`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SamplerCache(VulkanDevice device, int maxSamplers = 2048)` | 236 |  |
| `VulkanDescriptorHeap SamplerHeap` | 242 |  |
| `Sampler GetSampler(int index)` | 244 |  |
| `RHIDescriptorHandle GetOrCreateSampler(RHISamplerDesc desc)` | 252 |  |
| `void Dispose()` | 376 |  |

#### `YamaEngine.RHI.Vulkan.VulkanDescriptorManager`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptors.cs:396`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VulkanDescriptorManager(VulkanDevice device, int maxResources = 1000000, int maxSamplers = 2048)` | 417 |  |
| `DescriptorSet BindlessSet` | 428 |  |
| `DescriptorSet SamplerSet` | 429 |  |
| `RHIDescriptorHandle CreateCBV(VulkanBuffer buffer, RHICBVDesc? desc)` | 432 |  |
| `RHIDescriptorHandle CreateSRV(RHIResource resource, RHISRVDesc? desc)` | 465 |  |
| `RHIDescriptorHandle CreateUAV(RHIResource resource, RHIUAVDesc? desc)` | 519 |  |
| `RHIDescriptorHandle CreateRTV(VulkanTexture texture, int mipSlice, int arraySlice)` | 573 |  |
| `RHIDescriptorHandle CreateDSV(VulkanTexture texture, int mipSlice, int arraySlice)` | 618 |  |
| `ImageView GetRTV(RHIDescriptorHandle handle)` | 659 |  |
| `ImageView GetDSV(RHIDescriptorHandle handle)` | 665 |  |
| `VulkanTexture GetRTVTexture(RHIDescriptorHandle handle)` | 671 |  |
| `VulkanTexture GetDSVTexture(RHIDescriptorHandle handle)` | 677 |  |
| `void FreeRTV(RHIDescriptorHandle handle)` | 683 |  |
| `void FreeDSV(RHIDescriptorHandle handle)` | 696 |  |
| `RHIDescriptorHandle CreateCombinedImageSampler(VulkanTexture texture, RHISamplerDesc samplerDesc)` | 710 |  |
| `DescriptorUpdateTemplate CreateUpdateTemplate(` | 741 |  |
| `void Dispose()` | 791 |  |

#### `YamaEngine.RHI.Vulkan.SamplerCacheExtensions`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Vulkan/VulkanDescriptors.cs:817`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Sampler GetSampler(this SamplerCache cache, int index)` | 819 |  |

### 源文件 `YamaEngine/Vulkan/VulkanDevice.cs`

该文件 1737 行；下列 3 个类型声明。
文件级 using（9）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan = Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Extensions.EXT`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Generic`, `System.Runtime.InteropServices`, `System.Text`

#### `YamaEngine.RHI.Vulkan.VulkanNative`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDevice.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static extern Result EnumerateInstanceExtensionProperties(` | 49 |  |
| `static extern Result EnumerateInstanceLayerProperties(` | 54 |  |
| `static extern IntPtr GetInstanceProcAddr(Instance instance, byte* pName)` | 59 |  |
| `static extern IntPtr GetDeviceProcAddr(Device device, byte* pName)` | 63 |  |

#### `YamaEngine.RHI.Vulkan.VulkanShaderCompiler`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDevice.cs:72`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsAvailable` | 163 | summary>编译器是否可用（shaderc_shared.dll 是否成功加载）</summary> |
| `VulkanShaderCompiler()` | 165 |  |
| `byte[] Compile(string source, string entryPoint, RHIShaderStage stage, string fileName = "shader.glsl")` | 205 | summary> |
| `byte[] CompileFromFile(string path, string entryPoint, RHIShaderStage stage)` | 263 | summary>从文件读取 GLSL 源码并编译</summary> |
| `void Dispose()` | 286 |  |

#### `YamaEngine.RHI.Vulkan.VulkanDevice`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanDevice.cs:326`
- 继承/泛型尾缀：`: RHIDevice`
- 公开/受保护成员：42
- 命名空间：`YamaEngine.RHI.Vulkan`
- 源码注释摘要：summary> / Vulkan 渲染后端核心设备类。 / 负责管理 VkInstance、VkPhysicalDevice、VkDevice 以及所有 RHI 资源。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VulkanDevice(bool enableDebug, bool enableGpuBasedValidation)` | 394 | summary>兼容重载：启用调试的设备构造（GPU 验证参数当前合并到调试层）。</summary> |
| `VulkanDevice(bool enableDebug)` | 403 | summary> |
| `byte[] GetPipelineCacheData()` | 1047 | summary> |
| `override unsafe string AdapterName` | 1120 | summary>GPU 适配器名称</summary> |
| `override ulong DedicatedVideoMemory` | 1130 | summary>专用显存大小（字节）</summary> |
| `override ulong DedicatedSystemMemory` | 1145 | summary>专用系统内存（Vulkan 中近似为 DEVICE_LOCAL 总量）</summary> |
| `override ulong SharedSystemMemory` | 1148 | summary>共享系统内存（HOST_VISIBLE 总量）</summary> |
| `override RHIShaderModel MaxShaderModel` | 1163 | summary>最大 Shader 模型版本</summary> |
| `override bool SupportsMeshShaders` | 1167 | summary>是否支持 Mesh Shader</summary> |
| `override bool SupportsRayTracing` | 1170 | summary>是否支持光线追踪</summary> |
| `override bool SupportsVariableRateShading` | 1173 | summary>是否支持可变速率着色 (VRS)</summary> |
| `override bool SupportsSamplerFeedback` | 1176 | summary>是否支持采样器反馈</summary> |
| `override string MaxFeatureLevel` | 1179 | summary>最大特性级别（Vulkan 中使用 API 版本字符串）</summary> |
| `override RHICommandQueue GetCommandQueue(RHIQueueType type)` | 1196 | summary> |
| `override RHIBuffer CreateBuffer(in RHIBufferDesc desc, string name = "")` | 1214 | summary> |
| `override RHITexture CreateTexture(in RHITextureDesc desc, string name = "")` | 1224 | summary> |
| `override RHIBuffer CreateCommittedBuffer(in RHIBufferDesc desc, byte[] initialData, string name = "")` | 1234 | summary> |
| `override RHIBuffer CreateUploadBuffer(ulong sizeInBytes, string name = "")` | 1254 | summary> |
| `override void UploadToBuffer<T>(RHIBuffer dest, ReadOnlySpan<T> data, ulong destOffset = 0)` | 1282 | summary> |
| `override void UploadToTexture(RHITexture dest, ReadOnlySpan<byte> data,` | 1326 | summary> |
| `override RHIDescriptorHeap CreateDescriptorHeap(RHIDescriptorHeapType type,` | 1387 | summary> |
| `override RHIDescriptorHandle CreateCBV(RHIBuffer buffer, ulong offset, uint sizeInBytes)` | 1398 | summary>创建常量缓冲区视图 (CBV)</summary> |
| `override RHIDescriptorHandle CreateSRV(RHIBuffer buffer, RHIFormat format,` | 1409 | summary>创建着色器资源视图 (SRV) — 缓冲区</summary> |
| `override RHIDescriptorHandle CreateUAV(RHIBuffer buffer, RHIFormat format,` | 1423 | summary>创建无序访问视图 (UAV) — 缓冲区</summary> |
| `override RHIDescriptorHandle CreateRTV(RHITexture texture, uint mipSlice = 0, uint arraySlice = 0)` | 1438 | summary>创建渲染目标视图 (RTV)</summary> |
| `override RHIDescriptorHandle CreateDSV(RHITexture texture, uint mipSlice = 0, uint arraySlice = 0)` | 1444 | summary>创建深度模板视图 (DSV)</summary> |
| `override RHIDescriptorHandle CreateSRV(RHITexture texture, uint mostDetailedMip = 0, uint mipLevels = 0)` | 1452 | summary>创建 SRV — 纹理（便捷重载：指定 mip 范围）</summary> |
| `override RHIDescriptorHandle CreateUAV(RHITexture texture, uint mipSlice = 0)` | 1465 | summary>创建 UAV — 纹理（便捷重载：指定 mip 切片）</summary> |
| `override RHIDescriptorHandle CreateSRV(RHITexture texture, RHISRVDesc desc)` | 1477 | summary>创建 SRV — 纹理（描述符结构重载）</summary> |
| `override RHIDescriptorHandle CreateUAV(RHITexture texture, RHIUAVDesc desc)` | 1483 | summary>创建 UAV — 纹理（描述符结构重载）</summary> |
| `override RHIDescriptorHandle CreateSampler(RHISamplerDesc desc)` | 1492 | summary> |
| `override RHIRootSignature CreateRootSignature(in RHIRootSignatureDesc desc, string name = "")` | 1504 | summary> |
| `override RHIPipelineState CreateGraphicsPipelineState(in RHIGraphicsPipelineDesc desc, string name = "")` | 1519 | summary> |
| `override RHIPipelineState CreateComputePipelineState(in RHIComputePipelineDesc desc, string name = "")` | 1545 | summary> |
| `override RHIPipelineState CreateMeshPipelineState(in RHIMeshPipelineDesc desc, string name = "")` | 1564 | summary> |
| `override RHICommandList CreateCommandList(RHIQueueType type, string name = "")` | 1590 | summary> |
| `override RHIFence CreateFence(ulong initialValue, string name = "")` | 1602 | summary> |
| `override RHISwapChain CreateSwapChain(IntPtr hwnd, int width, int height,` | 1616 | summary> |
| `override RHIShaderBytecode CompileShader(string hlslSource, string entryPoint,` | 1644 | summary> |
| `override RHIShaderBytecode CompileShaderFromFile(string filePath, string entryPoint,` | 1658 | summary> |
| `void WaitIdle()` | 1677 | summary> |
| `override void Dispose()` | 1690 | summary> |

### 源文件 `YamaEngine/Vulkan/VulkanInterop.cs`

该文件 1710 行；下列 55 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Runtime.InteropServices`

#### `YamaEngine.RHI.Vulkan.VkResult`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:77`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkStructureType`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:102`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkFormat`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:155`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkQueueFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:192`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkBufferUsageFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:193`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkImageUsageFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:194`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkImageCreateFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:195`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkMemoryPropertyFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:196`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkPipelineStageFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:197`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkAccessFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:203`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkImageAspectFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:208`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkDescriptorSetLayoutCreateFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:209`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkDescriptorPoolCreateFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:210`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkShaderStageFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:211`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkColorComponentFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:216`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkCommandBufferUsageFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:217`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkDependencyFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:218`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkSampleCountFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:219`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkPipelineCreateFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:220`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkCompositeAlphaFlagsKHR`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:221`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkDescriptorBindingFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:222`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkImageUsageFlagsKHR`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:223`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkBlendFactor`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:225`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkBlendOp`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:233`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkCompareOp`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:239`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkStencilOp`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:244`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkCullModeFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:249`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkPolygonMode`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:251`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkFrontFace`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:253`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkPrimitiveTopology`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:255`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkImageViewType`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:262`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkDescriptorType`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:264`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkFilter`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:271`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkSamplerMipmapMode`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:272`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkSamplerAddressMode`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:273`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkBorderColor`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:274`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkSharingMode`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:275`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkImageLayout`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:276`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkDynamicState`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:283`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkIndexType`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:288`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkPresentModeKHR`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:289`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkColorSpaceKHR`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:290`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkFormatFeatureFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:291`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkSamplerCreateFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:292`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkDeviceQueueCreateFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:293`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkInstanceCreateFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:294`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkFenceCreateFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:295`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkSemaphoreCreateFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:296`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkCommandPoolCreateFlags`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:297`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkImageTiling`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:298`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkImageType`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:299`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkSampleCountFlagBits`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:300`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI.Vulkan`

#### `YamaEngine.RHI.Vulkan.VkComponentSwizzle`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:301`
- 继承/泛型尾缀：`: int`
- 公开/受保护成员：587
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VkStructureType SType` | 314 |  |
| `IntPtr PNext` | 315 |  |
| `uint ApiVersion` | 316 |  |
| `uint ApplicationVersion` | 317 |  |
| `IntPtr PApplicationName` | 318 |  |
| `uint EngineVersion` | 319 |  |
| `IntPtr PEngineName` | 320 |  |
| `VkStructureType SType` | 326 |  |
| `IntPtr PNext` | 327 |  |
| `VkInstanceCreateFlags Flags` | 328 |  |
| `VkApplicationInfo* PApplicationInfo` | 329 |  |
| `uint EnabledLayerCount` | 330 |  |
| `IntPtr PpEnabledLayerNames` | 331 |  |
| `uint EnabledExtensionCount` | 332 |  |
| `IntPtr PpEnabledExtensionNames` | 333 |  |
| `VkStructureType SType` | 339 |  |
| `IntPtr PNext` | 340 |  |
| `VkDeviceQueueCreateFlags Flags` | 341 |  |
| `uint QueueFamilyIndex` | 342 |  |
| `uint QueueCount` | 343 |  |
| `float* PQueuePriorities` | 344 |  |
| `VkStructureType SType` | 350 |  |
| `IntPtr PNext` | 351 |  |
| `VkInstanceCreateFlags Flags` | 352 |  |
| `uint QueueCreateInfoCount` | 353 |  |
| `VkDeviceQueueCreateInfo* PQueueCreateInfos` | 354 |  |
| `uint EnabledLayerCount` | 355 |  |
| `IntPtr PpEnabledLayerNames` | 356 |  |
| `uint EnabledExtensionCount` | 357 |  |
| `IntPtr PpEnabledExtensionNames` | 358 |  |
| `VkPhysicalDeviceFeatures* PEnabledFeatures` | 359 |  |
| `uint ApiVersion` | 365 |  |
| `uint DriverVersion` | 366 |  |
| `uint VendorID` | 367 |  |
| `uint DeviceID` | 368 |  |
| `int DeviceType` | 369 |  |
| `fixed byte DeviceName[256]` | 370 |  |
| `fixed byte PipelineCacheUUID[16]` | 371 |  |
| `VkPhysicalDeviceLimits Limits` | 372 |  |
| `uint MaxImageDimension2D` | 378 |  |
| `uint MaxImageDimension3D` | 379 |  |
| `uint MaxImageDimensionCube` | 380 |  |
| `uint MaxImageArrayLayers` | 381 |  |
| `uint MaxTexelBufferElements` | 382 |  |
| `uint MaxUniformBufferRange` | 383 |  |
| `uint MaxStorageBufferRange` | 384 |  |
| `uint MaxPushConstantsSize` | 385 |  |
| `uint MaxMemoryAllocationCount` | 386 |  |
| `uint MaxSamplerAllocationCount` | 387 |  |
| `ulong BufferImageGranularity` | 388 |  |
| `ulong SparseAddressSpaceSize` | 389 |  |
| `uint MaxBoundDescriptorSets` | 390 |  |
| `uint MaxPerStageDescriptorSamplers` | 391 |  |
| `uint MaxPerStageDescriptorUniformBuffers` | 392 |  |
| `uint MaxPerStageDescriptorStorageBuffers` | 393 |  |
| `uint MaxPerStageDescriptorSampledImages` | 394 |  |
| `uint MaxPerStageDescriptorStorageImages` | 395 |  |
| `uint MaxPerStageDescriptorInputAttachments` | 396 |  |
| `uint MaxPerStageResources` | 397 |  |
| `uint MaxDescriptorSetSamplers` | 398 |  |
| `uint MaxDescriptorSetUniformBuffers` | 399 |  |
| `uint MaxDescriptorSetUniformBuffersDynamic` | 400 |  |
| `uint MaxDescriptorSetStorageBuffers` | 401 |  |
| `uint MaxDescriptorSetStorageBuffersDynamic` | 402 |  |
| `uint MaxDescriptorSetSampledImages` | 403 |  |
| `uint MaxDescriptorSetStorageImages` | 404 |  |
| `uint MaxDescriptorSetInputAttachments` | 405 |  |
| `uint MaxVertexInputAttributes` | 406 |  |
| `uint MaxVertexInputBindings` | 407 |  |
| `uint MaxVertexInputAttributeOffset` | 408 |  |
| `uint MaxVertexInputBindingStride` | 409 |  |
| `uint MaxVertexOutputComponents` | 410 |  |
| `uint MaxTessellationGenerationLevel` | 411 |  |
| `uint MaxTessellationPatchSize` | 412 |  |
| `uint MaxTessellationControlPerVertexInputComponents` | 413 |  |
| `uint MaxTessellationControlPerVertexOutputComponents` | 414 |  |
| `uint MaxTessellationControlPerPatchOutputComponents` | 415 |  |
| `uint MaxTessellationControlTotalOutputComponents` | 416 |  |
| `uint MaxTessellationEvaluationInputComponents` | 417 |  |
| `uint MaxTessellationEvaluationOutputComponents` | 418 |  |
| `uint MaxGeometryShaderInvocations` | 419 |  |
| `uint MaxGeometryInputComponents` | 420 |  |
| `uint MaxGeometryOutputComponents` | 421 |  |
| `uint MaxGeometryOutputVertices` | 422 |  |
| `uint MaxGeometryTotalOutputComponents` | 423 |  |
| `uint MaxFragmentInputComponents` | 424 |  |
| `uint MaxFragmentOutputAttachments` | 425 |  |
| `uint MaxFragmentDualSrcAttachments` | 426 |  |
| `uint MaxFragmentCombinedOutputResources` | 427 |  |
| `uint MaxComputeSharedMemorySize` | 428 |  |
| `fixed uint MaxComputeWorkGroupCount[3]` | 429 |  |
| `uint MaxComputeWorkGroupInvocations` | 430 |  |
| `fixed uint MaxComputeWorkGroupSize[3]` | 431 |  |
| `uint SubPixelPrecisionBits` | 432 |  |
| `uint SubTexelPrecisionBits` | 433 |  |
| `uint MipmapPrecisionBits` | 434 |  |
| `uint MaxDrawIndexedIndexValue` | 435 |  |
| `uint MaxDrawIndirectCount` | 436 |  |
| `float MaxSamplerLodBias` | 437 |  |
| `float MaxSamplerAnisotropy` | 438 |  |
| `uint MaxViewports` | 439 |  |
| `fixed uint MaxViewportDimensions[2]` | 440 |  |
| `fixed float ViewportBoundsRange[2]` | 441 |  |
| `uint ViewportSubPixelBits` | 442 |  |
| `ulong MinMemoryMapAlignment` | 443 |  |
| `ulong MinTexelBufferOffsetAlignment` | 444 |  |
| `ulong MinUniformBufferOffsetAlignment` | 445 |  |
| `ulong MinStorageBufferOffsetAlignment` | 446 |  |
| `int MinTexelOffset` | 447 |  |
| `uint MaxTexelOffset` | 448 |  |
| `int MinTexelGatherOffset` | 449 |  |
| `uint MaxTexelGatherOffset` | 450 |  |
| `float MinInterpolationOffset` | 451 |  |
| `float MaxInterpolationOffset` | 452 |  |
| `uint SubPixelInterpolationOffsetBits` | 453 |  |
| `uint MaxFramebufferWidth` | 454 |  |
| `uint MaxFramebufferHeight` | 455 |  |
| `uint MaxFramebufferLayers` | 456 |  |
| `uint FramebufferColorSampleCounts` | 457 |  |
| `uint FramebufferDepthSampleCounts` | 458 |  |
| `uint FramebufferStencilSampleCounts` | 459 |  |
| `uint FramebufferNoAttachmentsSampleCounts` | 460 |  |
| `uint MaxColorAttachments` | 461 |  |
| `uint SampledImageColorSampleCounts` | 462 |  |
| `uint SampledImageIntegerSampleCounts` | 463 |  |
| `uint SampledImageDepthSampleCounts` | 464 |  |
| `uint SampledImageStencilSampleCounts` | 465 |  |
| `uint StorageImageSampleCounts` | 466 |  |
| `uint MaxSampleMaskWords` | 467 |  |
| `Bool32 TimestampComputeAndGraphics` | 468 |  |
| `float TimestampPeriod` | 469 |  |
| `uint MaxClipDistances` | 470 |  |
| `uint MaxCullDistances` | 471 |  |
| `uint MaxCombinedClipAndCullDistances` | 472 |  |
| `uint DiscreteQueuePriorities` | 473 |  |
| `fixed float PointSizeRange[2]` | 474 |  |
| `fixed float LineWidthRange[2]` | 475 |  |
| `float PointSizeGranularity` | 476 |  |
| `float LineWidthGranularity` | 477 |  |
| `Bool32 StrictLines` | 478 |  |
| `Bool32 StandardSampleLocations` | 479 |  |
| `ulong OptimalBufferCopyOffsetAlignment` | 480 |  |
| `ulong OptimalBufferCopyRowPitchAlignment` | 481 |  |
| `uint NonCoherentAtomSize` | 482 |  |
| `uint MemoryTypeCount` | 488 |  |
| `fixed byte MemoryTypesPadding[8 * 16]; // VkMemoryType is 8 bytes, max 32` | 489 |  |
| `uint MemoryHeapCount` | 490 |  |
| `fixed byte MemoryHeapsPadding[16 * 16]; // VkMemoryHeap is 16 bytes, max 16` | 491 |  |
| `VkMemoryPropertyFlags PropertyFlags` | 497 |  |
| `uint HeapIndex` | 498 |  |
| `ulong Size` | 504 |  |
| `uint Flags` | 505 |  |
| `Bool32 RobustBufferAccess` | 511 |  |
| `Bool32 FullDrawIndexUint32` | 512 |  |
| `Bool32 ImageCubeArray` | 513 |  |
| `Bool32 IndependentBlend` | 514 |  |
| `Bool32 GeometryShader` | 515 |  |
| `Bool32 TessellationShader` | 516 |  |
| `Bool32 SampleRateShading` | 517 |  |
| `Bool32 DualSrcBlend` | 518 |  |
| `Bool32 LogicOp` | 519 |  |
| `Bool32 MultiDrawIndirect` | 520 |  |
| `Bool32 DrawIndirectFirstInstance` | 521 |  |
| `Bool32 DepthClamp` | 522 |  |
| `Bool32 DepthBiasClamp` | 523 |  |
| `Bool32 FillModeNonSolid` | 524 |  |
| `Bool32 DepthBounds` | 525 |  |
| `Bool32 WideLines` | 526 |  |
| `Bool32 LargePoints` | 527 |  |
| `Bool32 AlphaToOne` | 528 |  |
| `Bool32 MultiViewport` | 529 |  |
| `Bool32 SamplerAnisotropy` | 530 |  |
| `Bool32 TextureCompressionETC2` | 531 |  |
| `Bool32 TextureCompressionASTC_LDR` | 532 |  |
| `Bool32 TextureCompressionBC` | 533 |  |
| `Bool32 OcclusionQueryPrecise` | 534 |  |
| `Bool32 PipelineStatisticsQuery` | 535 |  |
| `Bool32 VertexPipelineStoresAndAtomics` | 536 |  |
| `Bool32 FragmentStoresAndAtomics` | 537 |  |
| `Bool32 ShaderTessellationAndGeometryPointSize` | 538 |  |
| `Bool32 ShaderImageGatherExtended` | 539 |  |
| `Bool32 ShaderStorageImageExtendedFormats` | 540 |  |
| `Bool32 ShaderStorageImageMultisample` | 541 |  |
| `Bool32 ShaderStorageImageReadWithoutFormat` | 542 |  |
| `Bool32 ShaderStorageImageWriteWithoutFormat` | 543 |  |
| `Bool32 ShaderUniformBufferArrayDynamicIndexing` | 544 |  |
| `Bool32 ShaderSampledImageArrayDynamicIndexing` | 545 |  |
| `Bool32 ShaderStorageBufferArrayDynamicIndexing` | 546 |  |
| `Bool32 ShaderStorageImageArrayDynamicIndexing` | 547 |  |
| `Bool32 ShaderClipDistance` | 548 |  |
| `Bool32 ShaderCullDistance` | 549 |  |
| `Bool32 ShaderFloat64` | 550 |  |
| `Bool32 ShaderInt64` | 551 |  |
| `Bool32 ShaderInt16` | 552 |  |
| `Bool32 ShaderResourceResidency` | 553 |  |
| `Bool32 ShaderResourceMinLod` | 554 |  |
| `Bool32 SparseBinding` | 555 |  |
| `Bool32 SparseResidencyBuffer` | 556 |  |
| `Bool32 SparseResidencyImage2D` | 557 |  |
| `Bool32 SparseResidencyImage3D` | 558 |  |
| `Bool32 SparseResidency2Samples` | 559 |  |
| `Bool32 SparseResidency4Samples` | 560 |  |
| `Bool32 SparseResidency8Samples` | 561 |  |
| `Bool32 SparseResidency16Samples` | 562 |  |
| `Bool32 SparseResidencyAliased` | 563 |  |
| `Bool32 VariableMultisampleRate` | 564 |  |
| `Bool32 InheritedQueries` | 565 |  |
| `ulong Size` | 571 |  |
| `ulong Alignment` | 572 |  |
| `uint MemoryTypeBits` | 573 |  |
| `VkStructureType SType` | 579 |  |
| `IntPtr PNext` | 580 |  |
| `ulong AllocationSize` | 581 |  |
| `uint MemoryTypeIndex` | 582 |  |
| `VkStructureType SType` | 588 |  |
| `IntPtr PNext` | 589 |  |
| `VkDeviceMemory Memory` | 590 |  |
| `ulong Offset` | 591 |  |
| `ulong Size` | 592 |  |
| `VkStructureType SType` | 598 |  |
| `IntPtr PNext` | 599 |  |
| `VkBufferUsageFlags Usage` | 600 |  |
| `VkSharingMode SharingMode` | 601 |  |
| `uint QueueFamilyIndexCount` | 602 |  |
| `uint* PQueueFamilyIndices` | 603 |  |
| `ulong Size` | 604 |  |
| `VkInstanceCreateFlags Flags` | 605 |  |
| `VkStructureType SType` | 611 |  |
| `IntPtr PNext` | 612 |  |
| `VkImageCreateFlags Flags` | 613 |  |
| `VkImageType ImageType` | 614 |  |
| `VkFormat Format` | 615 |  |
| `VkExtent3D Extent` | 616 |  |
| `uint MipLevels` | 617 |  |
| `uint ArrayLayers` | 618 |  |
| `VkSampleCountFlags Samples` | 619 |  |
| `VkImageTiling Tiling` | 620 |  |
| `VkImageUsageFlags Usage` | 621 |  |
| `VkSharingMode SharingMode` | 622 |  |
| `uint QueueFamilyIndexCount` | 623 |  |
| `uint* PQueueFamilyIndices` | 624 |  |
| `VkImageLayout InitialLayout` | 625 |  |
| `VkComponentSwizzle R` | 649 |  |
| `VkComponentSwizzle G` | 650 |  |
| `VkComponentSwizzle B` | 651 |  |
| `VkComponentSwizzle A` | 652 |  |
| `VkImageAspectFlags AspectMask` | 658 |  |
| `uint BaseMipLevel` | 659 |  |
| `uint LevelCount` | 660 |  |
| `uint BaseArrayLayer` | 661 |  |
| `uint LayerCount` | 662 |  |
| `VkImageAspectFlags AspectMask` | 668 |  |
| `uint MipLevel` | 669 |  |
| `uint ArrayLayer` | 670 |  |
| `ulong Offset` | 676 |  |
| `ulong Size` | 677 |  |
| `ulong RowPitch` | 678 |  |
| `ulong ArrayPitch` | 679 |  |
| `ulong DepthPitch` | 680 |  |
| `VkStructureType SType` | 686 |  |
| `IntPtr PNext` | 687 |  |
| `VkInstanceCreateFlags Flags` | 688 |  |
| `VkImage Image` | 689 |  |
| `VkImageViewType ViewType` | 690 |  |
| `VkFormat Format` | 691 |  |
| `VkComponentMapping Components` | 692 |  |
| `VkImageSubresourceRange SubresourceRange` | 693 |  |
| `VkStructureType SType` | 699 |  |
| `IntPtr PNext` | 700 |  |
| `VkSamplerCreateFlags Flags` | 701 |  |
| `VkFilter MagFilter` | 702 |  |
| `VkFilter MinFilter` | 703 |  |
| `VkSamplerMipmapMode MipmapMode` | 704 |  |
| `VkSamplerAddressMode AddressModeU` | 705 |  |
| `VkSamplerAddressMode AddressModeV` | 706 |  |
| `VkSamplerAddressMode AddressModeW` | 707 |  |
| `float MipLodBias` | 708 |  |
| `Bool32 AnisotropyEnable` | 709 |  |
| `float MaxAnisotropy` | 710 |  |
| `Bool32 CompareEnable` | 711 |  |
| `VkCompareOp CompareOp` | 712 |  |
| `float MinLod` | 713 |  |
| `float MaxLod` | 714 |  |
| `VkBorderColor BorderColor` | 715 |  |
| `Bool32 UnnormalizedCoordinates` | 716 |  |
| `VkStructureType SType` | 722 |  |
| `IntPtr PNext` | 723 |  |
| `VkInstanceCreateFlags Flags` | 724 |  |
| `ulong CodeSize` | 725 |  |
| `uint* PCode` | 726 |  |
| `VkStructureType SType` | 732 |  |
| `IntPtr PNext` | 733 |  |
| `VkPipelineCreateFlags Flags` | 734 |  |
| `VkShaderStageFlags Stage` | 735 |  |
| `VkShaderModule Module` | 736 |  |
| `IntPtr PName` | 737 |  |
| `IntPtr PSpecializationInfo` | 738 |  |
| `uint Binding` | 744 |  |
| `uint Stride` | 745 |  |
| `int InputRate` | 746 |  |
| `uint Location` | 752 |  |
| `uint Binding` | 753 |  |
| `VkFormat Format` | 754 |  |
| `uint Offset` | 755 |  |
| `VkStructureType SType` | 761 |  |
| `IntPtr PNext` | 762 |  |
| `VkInstanceCreateFlags Flags` | 763 |  |
| `uint VertexBindingDescriptionCount` | 764 |  |
| `VkVertexInputBindingDescription* PVertexBindingDescriptions` | 765 |  |
| `uint VertexAttributeDescriptionCount` | 766 |  |
| `VkVertexInputAttributeDescription* PVertexAttributeDescriptions` | 767 |  |
| `VkStructureType SType` | 773 |  |
| `IntPtr PNext` | 774 |  |
| `VkInstanceCreateFlags Flags` | 775 |  |
| `VkPrimitiveTopology Topology` | 776 |  |
| `Bool32 PrimitiveRestartEnable` | 777 |  |
| `VkStructureType SType` | 783 |  |
| `IntPtr PNext` | 784 |  |
| `VkInstanceCreateFlags Flags` | 785 |  |
| `uint ViewportCount` | 786 |  |
| `VkViewport* PViewports` | 787 |  |
| `uint ScissorCount` | 788 |  |
| `VkRect2D* PScissors` | 789 |  |
| `VkStructureType SType` | 795 |  |
| `IntPtr PNext` | 796 |  |
| `VkInstanceCreateFlags Flags` | 797 |  |
| `Bool32 DepthClampEnable` | 798 |  |
| `Bool32 RasterizerDiscardEnable` | 799 |  |
| `VkPolygonMode PolygonMode` | 800 |  |
| `VkCullModeFlags CullMode` | 801 |  |
| `VkFrontFace FrontFace` | 802 |  |
| `Bool32 DepthBiasEnable` | 803 |  |
| `float DepthBiasConstantFactor` | 804 |  |
| `float DepthBiasClamp` | 805 |  |
| `float DepthBiasSlopeFactor` | 806 |  |
| `float LineWidth` | 807 |  |
| `VkStructureType SType` | 813 |  |
| `IntPtr PNext` | 814 |  |
| `VkInstanceCreateFlags Flags` | 815 |  |
| `VkSampleCountFlags RasterizationSamples` | 816 |  |
| `Bool32 SampleShadingEnable` | 817 |  |
| `float MinSampleShading` | 818 |  |
| `IntPtr PSampleMask` | 819 |  |
| `Bool32 AlphaToCoverageEnable` | 820 |  |
| `Bool32 AlphaToOneEnable` | 821 |  |
| `VkStencilOp FailOp` | 827 |  |
| `VkStencilOp PassOp` | 828 |  |
| `VkStencilOp DepthFailOp` | 829 |  |
| `VkCompareOp CompareOp` | 830 |  |
| `uint CompareMask` | 831 |  |
| `uint WriteMask` | 832 |  |
| `uint Reference` | 833 |  |
| `VkStructureType SType` | 839 |  |
| `IntPtr PNext` | 840 |  |
| `VkInstanceCreateFlags Flags` | 841 |  |
| `Bool32 DepthTestEnable` | 842 |  |
| `Bool32 DepthWriteEnable` | 843 |  |
| `VkCompareOp DepthCompareOp` | 844 |  |
| `Bool32 DepthBoundsTestEnable` | 845 |  |
| `Bool32 StencilTestEnable` | 846 |  |
| `VkStencilOpState Front` | 847 |  |
| `VkStencilOpState Back` | 848 |  |
| `float MinDepthBounds` | 849 |  |
| `float MaxDepthBounds` | 850 |  |
| `Bool32 BlendEnable` | 856 |  |
| `VkBlendFactor SrcColorBlendFactor` | 857 |  |
| `VkBlendFactor DstColorBlendFactor` | 858 |  |
| `VkBlendOp ColorBlendOp` | 859 |  |
| `VkBlendFactor SrcAlphaBlendFactor` | 860 |  |
| `VkBlendFactor DstAlphaBlendFactor` | 861 |  |
| `VkBlendOp AlphaBlendOp` | 862 |  |
| `VkColorComponentFlags ColorWriteMask` | 863 |  |
| `VkStructureType SType` | 869 |  |
| `IntPtr PNext` | 870 |  |
| `VkInstanceCreateFlags Flags` | 871 |  |
| `Bool32 LogicOpEnable` | 872 |  |
| `int LogicOp` | 873 |  |
| `uint AttachmentCount` | 874 |  |
| `VkPipelineColorBlendAttachmentState* PAttachments` | 875 |  |
| `fixed float BlendConstants[4]` | 876 |  |
| `VkStructureType SType` | 882 |  |
| `IntPtr PNext` | 883 |  |
| `VkInstanceCreateFlags Flags` | 884 |  |
| `uint DynamicStateCount` | 885 |  |
| `VkDynamicState* PDynamicStates` | 886 |  |
| `VkStructureType SType` | 892 |  |
| `IntPtr PNext` | 893 |  |
| `VkInstanceCreateFlags Flags` | 894 |  |
| `uint SetLayoutCount` | 895 |  |
| `VkDescriptorSetLayout* PSetLayouts` | 896 |  |
| `uint PushConstantRangeCount` | 897 |  |
| `VkPushConstantRange* pPushConstantRanges` | 898 |  |
| `VkShaderStageFlags StageFlags` | 904 |  |
| `uint Offset` | 905 |  |
| `uint Size` | 906 |  |
| `VkStructureType SType` | 912 |  |
| `IntPtr PNext` | 913 |  |
| `VkPipelineCreateFlags Flags` | 914 |  |
| `uint StageCount` | 915 |  |
| `VkPipelineShaderStageCreateInfo* PStages` | 916 |  |
| `IntPtr PVertexInputState` | 917 |  |
| `IntPtr PInputAssemblyState` | 918 |  |
| `VkPipelineViewportStateCreateInfo* PViewportState` | 919 |  |
| `VkPipelineRasterizationStateCreateInfo* PRasterizationState` | 920 |  |
| `VkPipelineMultisampleStateCreateInfo* PMultisampleState` | 921 |  |
| `VkPipelineDepthStencilStateCreateInfo* PDepthStencilState` | 922 |  |
| `VkPipelineColorBlendStateCreateInfo* PColorBlendState` | 923 |  |
| `VkPipelineDynamicStateCreateInfo* PDynamicState` | 924 |  |
| `VkPipelineLayout Layout` | 925 |  |
| `VkRenderPass RenderPass` | 926 |  |
| `uint Subpass` | 927 |  |
| `VkPipeline BasePipelineHandle` | 928 |  |
| `int BasePipelineIndex` | 929 |  |
| `VkStructureType SType` | 935 |  |
| `IntPtr PNext` | 936 |  |
| `VkPipelineCreateFlags Flags` | 937 |  |
| `VkPipelineShaderStageCreateInfo Stage` | 938 |  |
| `VkPipelineLayout Layout` | 939 |  |
| `VkPipeline BasePipelineHandle` | 940 |  |
| `int BasePipelineIndex` | 941 |  |
| `VkStructureType SType` | 947 |  |
| `IntPtr PNext` | 948 |  |
| `uint ViewMask` | 949 |  |
| `uint ColorAttachmentCount` | 950 |  |
| `VkFormat* PColorAttachmentFormats` | 951 |  |
| `VkFormat DepthAttachmentFormat` | 952 |  |
| `VkFormat StencilAttachmentFormat` | 953 |  |
| `uint Binding` | 959 |  |
| `VkDescriptorType DescriptorType` | 960 |  |
| `uint DescriptorCount` | 961 |  |
| `VkShaderStageFlags StageFlags` | 962 |  |
| `IntPtr PImmutableSamplers` | 963 |  |
| `VkStructureType SType` | 969 |  |
| `IntPtr PNext` | 970 |  |
| `VkDescriptorSetLayoutCreateFlags Flags` | 971 |  |
| `uint BindingCount` | 972 |  |
| `VkDescriptorSetLayoutBinding* PBindings` | 973 |  |
| `VkDescriptorType Type` | 979 |  |
| `uint DescriptorCount` | 980 |  |
| `VkStructureType SType` | 986 |  |
| `IntPtr PNext` | 987 |  |
| `VkDescriptorPoolCreateFlags Flags` | 988 |  |
| `uint MaxSets` | 989 |  |
| `uint PoolSizeCount` | 990 |  |
| `VkDescriptorPoolSize* pPoolSizes` | 991 |  |
| `VkStructureType SType` | 997 |  |
| `IntPtr PNext` | 998 |  |
| `VkDescriptorPool DescriptorPool` | 999 |  |
| `uint DescriptorSetCount` | 1000 |  |
| `VkDescriptorSetLayout* PSetLayouts` | 1001 |  |
| `VkBuffer Buffer` | 1007 |  |
| `ulong Offset` | 1008 |  |
| `ulong Range` | 1009 |  |
| `VkSampler Sampler` | 1015 |  |
| `VkImageView ImageView` | 1016 |  |
| `VkImageLayout ImageLayout` | 1017 |  |
| `VkStructureType SType` | 1023 |  |
| `IntPtr PNext` | 1024 |  |
| `VkDescriptorSet DstSet` | 1025 |  |
| `uint DstBinding` | 1026 |  |
| `uint DstArrayElement` | 1027 |  |
| `uint DescriptorCount` | 1028 |  |
| `VkDescriptorType DescriptorType` | 1029 |  |
| `VkDescriptorImageInfo* PImageInfo` | 1030 |  |
| `VkDescriptorBufferInfo* pBufferInfo` | 1031 |  |
| `IntPtr PTexelBufferView` | 1032 |  |
| `VkStructureType SType` | 1038 |  |
| `IntPtr PNext` | 1039 |  |
| `VkCommandPoolCreateFlags Flags` | 1040 |  |
| `uint QueueFamilyIndex` | 1041 |  |
| `VkStructureType SType` | 1047 |  |
| `IntPtr PNext` | 1048 |  |
| `VkCommandPool CommandPool` | 1049 |  |
| `int Level` | 1050 |  |
| `uint CommandBufferCount` | 1051 |  |
| `VkStructureType SType` | 1057 |  |
| `IntPtr PNext` | 1058 |  |
| `VkCommandBufferUsageFlags Flags` | 1059 |  |
| `IntPtr PInheritanceInfo` | 1060 |  |
| `VkStructureType SType` | 1066 |  |
| `IntPtr PNext` | 1067 |  |
| `uint WaitSemaphoreCount` | 1068 |  |
| `ulong* PWaitSemaphores` | 1069 |  |
| `VkPipelineStageFlags* PWaitDstStageMask` | 1070 |  |
| `uint CommandBufferCount` | 1071 |  |
| `VkCommandBuffer* PCommandBuffers` | 1072 |  |
| `uint SignalSemaphoreCount` | 1073 |  |
| `ulong* PSignalSemaphores` | 1074 |  |
| `VkStructureType SType` | 1080 |  |
| `IntPtr PNext` | 1081 |  |
| `VkSemaphoreCreateFlags Flags` | 1082 |  |
| `VkStructureType SType` | 1088 |  |
| `IntPtr PNext` | 1089 |  |
| `VkFenceCreateFlags Flags` | 1090 |  |
| `VkStructureType SType` | 1096 |  |
| `IntPtr PNext` | 1097 |  |
| `VkAccessFlags SrcAccessMask` | 1098 |  |
| `VkAccessFlags DstAccessMask` | 1099 |  |
| `VkImageLayout OldLayout` | 1100 |  |
| `VkImageLayout NewLayout` | 1101 |  |
| `uint SrcQueueFamilyIndex` | 1102 |  |
| `uint DstQueueFamilyIndex` | 1103 |  |
| `VkImage Image` | 1104 |  |
| `VkImageSubresourceRange SubresourceRange` | 1105 |  |
| `VkStructureType SType` | 1111 |  |
| `IntPtr PNext` | 1112 |  |
| `VkAccessFlags SrcAccessMask` | 1113 |  |
| `VkAccessFlags DstAccessMask` | 1114 |  |
| `uint SrcQueueFamilyIndex` | 1115 |  |
| `uint DstQueueFamilyIndex` | 1116 |  |
| `VkBuffer Buffer` | 1117 |  |
| `ulong Offset` | 1118 |  |
| `ulong Size` | 1119 |  |
| `VkStructureType SType` | 1125 |  |
| `IntPtr PNext` | 1126 |  |
| `VkAccessFlags SrcAccessMask` | 1127 |  |
| `VkAccessFlags DstAccessMask` | 1128 |  |
| `ulong BufferOffset` | 1134 |  |
| `uint BufferRowLength` | 1135 |  |
| `uint BufferImageHeight` | 1136 |  |
| `VkImageSubresource ImageSubresource` | 1137 |  |
| `VkOffset3D ImageOffset` | 1138 |  |
| `VkExtent3D ImageExtent` | 1139 |  |
| `ulong SrcOffset` | 1145 |  |
| `ulong DstOffset` | 1146 |  |
| `ulong Size` | 1147 |  |
| `fixed float Float32[4]` | 1153 |  |
| `fixed int Int32[4]` | 1154 |  |
| `fixed uint Uint32[4]` | 1155 |  |
| `float Depth` | 1161 |  |
| `uint Stencil` | 1162 |  |
| `VkClearColorValue Color` | 1168 |  |
| `VkClearDepthStencilValue DepthStencil` | 1169 |  |
| `uint MinImageCount` | 1175 |  |
| `uint MaxImageCount` | 1176 |  |
| `VkExtent2D CurrentExtent` | 1177 |  |
| `VkExtent2D MinImageExtent` | 1178 |  |
| `VkExtent2D MaxImageExtent` | 1179 |  |
| `uint MaxImageArrayLayers` | 1180 |  |
| `uint SupportedTransforms` | 1181 |  |
| `uint CurrentTransform` | 1182 |  |
| `uint SupportedCompositeAlpha` | 1183 |  |
| `uint SupportedUsageFlags` | 1184 |  |
| `VkFormat Format` | 1190 |  |
| `VkColorSpaceKHR ColorSpace` | 1191 |  |
| `VkStructureType SType` | 1197 |  |
| `IntPtr PNext` | 1198 |  |
| `VkInstanceCreateFlags Flags` | 1199 |  |
| `VkSurfaceKHR Surface` | 1200 |  |
| `uint MinImageCount` | 1201 |  |
| `VkFormat ImageFormat` | 1202 |  |
| `VkColorSpaceKHR ImageColorSpace` | 1203 |  |
| `VkExtent2D ImageExtent` | 1204 |  |
| `uint ImageArrayLayers` | 1205 |  |
| `VkImageUsageFlags ImageUsage` | 1206 |  |
| `VkSharingMode ImageSharingMode` | 1207 |  |
| `uint QueueFamilyIndexCount` | 1208 |  |
| `uint* PQueueFamilyIndices` | 1209 |  |
| `uint PreTransform` | 1210 |  |
| `VkCompositeAlphaFlagsKHR CompositeAlpha` | 1211 |  |
| `VkPresentModeKHR PresentMode` | 1212 |  |
| `Bool32 Clipped` | 1213 |  |
| `VkSwapchainKHR OldSwapchain` | 1214 |  |
| `VkStructureType SType` | 1220 |  |
| `IntPtr PNext` | 1221 |  |
| `uint WaitSemaphoreCount` | 1222 |  |
| `ulong* PWaitSemaphores` | 1223 |  |
| `uint SwapchainCount` | 1224 |  |
| `VkSwapchainKHR* PSwapchains` | 1225 |  |
| `uint* PImageIndices` | 1226 |  |
| `VkResult* PResults` | 1227 |  |
| `VkQueueFlags QueueFlags` | 1233 |  |
| `uint QueueCount` | 1234 |  |
| `uint TimestampValidBits` | 1235 |  |
| `VkExtent3D MinImageTransferGranularity` | 1236 |  |
| `VkStructureType SType` | 1242 |  |
| `IntPtr PNext` | 1243 |  |
| `uint Flags` | 1244 |  |
| `IntPtr Hinstance` | 1245 |  |
| `IntPtr Hwnd` | 1246 |  |
| `uint ConstantID` | 1252 |  |
| `uint Offset` | 1253 |  |
| `uint Size` | 1254 |  |
| `uint MapEntryCount` | 1260 |  |
| `VkSpecializationMapEntry* pMapEntries` | 1261 |  |
| `ulong DataSize` | 1262 |  |
| `IntPtr pData` | 1263 |  |

#### `YamaEngine.RHI.Vulkan.VulkanLoader`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:1272`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static extern IntPtr GetInstanceProcAddr(ulong instance, sbyte* pName)` | 1277 |  |
| `static extern VkResult EnumerateInstanceVersion(out uint pApiVersion)` | 1280 |  |
| `static extern VkResult EnumerateInstanceExtensionProperties(IntPtr pLayerName, uint* pPropertyCount, void* pProperties)` | 1283 |  |
| `static extern VkResult EnumerateInstanceLayerProperties(uint* pPropertyCount, void* pProperties)` | 1286 |  |
| `static extern VkResult CreateInstance(VkInstanceCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pInstance)` | 1289 |  |
| `static extern IntPtr GetModuleHandle(string? lpModuleName)` | 1292 |  |
| `static IntPtr GetUtf8Ptr(string s)` | 1294 |  |

#### `YamaEngine.RHI.Vulkan.VkApi`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanInterop.cs:1308`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：91
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VkApi(ulong instance, ulong device)` | 1519 |  |
| `void DestroyInstance(IntPtr allocator)` | 1521 |  |
| `VkResult EnumeratePhysicalDevices(uint* pCount, ulong* pPhysicalDevices)` | 1523 |  |
| `void GetPhysicalDeviceProperties(ulong physicalDevice, VkPhysicalDeviceProperties* pProperties)` | 1525 |  |
| `void GetPhysicalDeviceMemoryProperties(ulong physicalDevice, VkPhysicalDeviceMemoryProperties* pMemoryProperties)` | 1527 |  |
| `void GetPhysicalDeviceFeatures(ulong physicalDevice, VkPhysicalDeviceFeatures* pFeatures)` | 1529 |  |
| `void GetPhysicalDeviceQueueFamilyProperties(ulong physicalDevice, uint* pCount, VkQueueFamilyProperties* pProps)` | 1531 |  |
| `VkResult CreateDevice(ulong physicalDevice, VkDeviceCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pDevice)` | 1533 |  |
| `void DestroyDevice(IntPtr pAllocator)` | 1535 |  |
| `void GetDeviceQueue(uint queueFamilyIndex, uint queueIndex, out ulong pQueue)` | 1537 |  |
| `void DeviceWaitIdle()` | 1539 |  |
| `VkResult CreateBuffer(VkBufferCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pBuffer)` | 1541 |  |
| `void DestroyBuffer(ulong buffer, IntPtr pAllocator)` | 1543 |  |
| `void GetBufferMemoryRequirements(ulong buffer, VkMemoryRequirements* pMemReq)` | 1545 |  |
| `VkResult CreateImage(VkImageCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pImage)` | 1547 |  |
| `void DestroyImage(ulong image, IntPtr pAllocator)` | 1549 |  |
| `void GetImageMemoryRequirements(ulong image, VkMemoryRequirements* pMemReq)` | 1551 |  |
| `void GetImageSubresourceLayout(ulong image, VkImageSubresource* pSub, VkSubresourceLayout* pLayout)` | 1553 |  |
| `VkResult AllocateMemory(VkMemoryAllocateInfo* pAllocInfo, IntPtr pAllocator, out ulong pMemory)` | 1555 |  |
| `void FreeMemory(ulong memory, IntPtr pAllocator)` | 1557 |  |
| `VkResult BindBufferMemory(ulong buffer, ulong memory, ulong memoryOffset)` | 1559 |  |
| `VkResult BindImageMemory(ulong image, ulong memory, ulong memoryOffset)` | 1561 |  |
| `VkResult MapMemory(ulong memory, ulong offset, ulong size, uint flags, out IntPtr ppData)` | 1563 |  |
| `void UnmapMemory(ulong memory)` | 1565 |  |
| `VkResult FlushMappedMemoryRanges(uint count, VkMappedMemoryRange* pRanges)` | 1567 |  |
| `VkResult CreateImageView(VkImageViewCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pView)` | 1569 |  |
| `void DestroyImageView(ulong imageView, IntPtr pAllocator)` | 1571 |  |
| `VkResult CreateSampler(VkSamplerCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pSampler)` | 1573 |  |
| `void DestroySampler(ulong sampler, IntPtr pAllocator)` | 1575 |  |
| `VkResult CreateShaderModule(VkShaderModuleCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pModule)` | 1577 |  |
| `void DestroyShaderModule(ulong module, IntPtr pAllocator)` | 1579 |  |
| `VkResult CreatePipelineLayout(VkPipelineLayoutCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pLayout)` | 1581 |  |
| `void DestroyPipelineLayout(ulong layout, IntPtr pAllocator)` | 1583 |  |
| `VkResult CreateGraphicsPipelines(ulong cache, uint count, VkGraphicsPipelineCreateInfo* pCreateInfos, IntPtr pAllocator, ulong* pPipelines)` | 1585 |  |
| `VkResult CreateComputePipelines(ulong cache, uint count, VkComputePipelineCreateInfo* pCreateInfos, IntPtr pAllocator, ulong* pPipelines)` | 1587 |  |
| `void DestroyPipeline(ulong pipeline, IntPtr pAllocator)` | 1589 |  |
| `VkResult CreateDescriptorSetLayout(VkDescriptorSetLayoutCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pSetLayout)` | 1591 |  |
| `void DestroyDescriptorSetLayout(ulong layout, IntPtr pAllocator)` | 1593 |  |
| `VkResult CreateDescriptorPool(VkDescriptorPoolCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pPool)` | 1595 |  |
| `void DestroyDescriptorPool(ulong pool, IntPtr pAllocator)` | 1597 |  |
| `VkResult AllocateDescriptorSets(VkDescriptorSetAllocateInfo* pAllocInfo, ulong* pSets)` | 1599 |  |
| `VkResult FreeDescriptorSets(ulong pool, uint count, ulong* pSets)` | 1601 |  |
| `void UpdateDescriptorSets(uint writeCount, VkWriteDescriptorSet* pWrites, uint copyCount, void* pCopies)` | 1603 |  |
| `VkResult CreateCommandPool(VkCommandPoolCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pPool)` | 1605 |  |
| `void DestroyCommandPool(ulong pool, IntPtr pAllocator)` | 1607 |  |
| `VkResult AllocateCommandBuffers(VkCommandBufferAllocateInfo* pAllocInfo, ulong* pCmdBuffers)` | 1609 |  |
| `void FreeCommandBuffers(ulong pool, uint count, ulong* pCmdBuffers)` | 1611 |  |
| `VkResult BeginCommandBuffer(ulong cmdBuffer, VkCommandBufferBeginInfo* pBeginInfo)` | 1613 |  |
| `VkResult EndCommandBuffer(ulong cmdBuffer)` | 1615 |  |
| `VkResult ResetCommandBuffer(ulong cmdBuffer, uint flags)` | 1617 |  |
| `VkResult QueueSubmit(ulong queue, uint count, VkSubmitInfo* pSubmits, ulong fence)` | 1619 |  |
| `void QueueWaitIdle(ulong queue)` | 1621 |  |
| `VkResult CreateSemaphore(VkSemaphoreCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pSemaphore)` | 1623 |  |
| `void DestroySemaphore(ulong semaphore, IntPtr pAllocator)` | 1625 |  |
| `VkResult CreateFence(VkFenceCreateInfo* pCreateInfo, IntPtr pAllocator, out ulong pFence)` | 1627 |  |
| `void DestroyFence(ulong fence, IntPtr pAllocator)` | 1629 |  |
| `VkResult WaitForFences(uint count, ulong* pFences, Bool32 waitAll, ulong timeout)` | 1631 |  |
| `VkResult ResetFences(uint count, ulong* pFences)` | 1633 |  |
| `VkResult GetFenceStatus(ulong fence)` | 1635 |  |
| `void CmdPipelineBarrier(ulong cmdBuffer, VkPipelineStageFlags src, VkPipelineStageFlags dst, VkDependencyFlags dep, uint mbCount, void* pMB, uint bmbCount, void* pBMB, uint imbCount, VkImageMemoryBarrier* pIMB)` | 1638 |  |
| `void CmdCopyBuffer(ulong cmdBuffer, ulong src, ulong dst, uint count, VkBufferCopy* pRegions)` | 1640 |  |
| `void CmdCopyBufferToImage(ulong cmdBuffer, ulong srcBuffer, ulong dstImage, VkImageLayout layout, uint count, VkBufferImageCopy* pRegions)` | 1642 |  |
| `void CmdClearColorImage(ulong cmdBuffer, ulong image, VkImageLayout layout, VkClearColorValue* pColor, uint count, VkImageSubresourceRange* pRanges)` | 1644 |  |
| `void CmdClearDepthStencilImage(ulong cmdBuffer, ulong image, VkImageLayout layout, VkClearDepthStencilValue* pDS, uint count, VkImageSubresourceRange* pRanges)` | 1646 |  |
| `void CmdSetViewport(ulong cmdBuffer, uint first, uint count, VkViewport* pViewports)` | 1648 |  |
| `void CmdSetScissor(ulong cmdBuffer, uint first, uint count, VkRect2D* pScissors)` | 1650 |  |
| `void CmdBindPipeline(ulong cmdBuffer, int bindPoint, ulong pipeline)` | 1652 |  |
| `void CmdBindDescriptorSets(ulong cmdBuffer, int bindPoint, ulong layout, uint firstSet, uint count, ulong* pSets, uint dynCount, uint* pDynOffsets)` | 1654 |  |
| `void CmdBindVertexBuffers(ulong cmdBuffer, uint first, uint count, ulong* pBuffers, ulong* pOffsets)` | 1656 |  |
| `void CmdBindIndexBuffer(ulong cmdBuffer, ulong buffer, ulong offset, VkIndexType type)` | 1658 |  |
| `void CmdDraw(ulong cmdBuffer, uint vertexCount, uint instanceCount, uint firstVertex, uint firstInstance)` | 1660 |  |
| `void CmdDrawIndexed(ulong cmdBuffer, uint indexCount, uint instanceCount, uint firstIndex, int vertexOffset, uint firstInstance)` | 1662 |  |
| `void CmdDrawIndirect(ulong cmdBuffer, ulong buffer, ulong offset, uint count, uint stride)` | 1664 |  |
| `void CmdDrawIndexedIndirect(ulong cmdBuffer, ulong buffer, ulong offset, uint count, uint stride)` | 1666 |  |
| `void CmdDispatch(ulong cmdBuffer, uint x, uint y, uint z)` | 1668 |  |
| `void CmdDispatchIndirect(ulong cmdBuffer, ulong buffer, ulong offset)` | 1670 |  |
| `void CmdSetStencilRef(ulong cmdBuffer, int faceMask, uint reference)` | 1672 |  |
| `void CmdSetBlendConstants(ulong cmdBuffer, float* pConstants)` | 1674 |  |
| `void CmdUpdateBuffer(ulong cmdBuffer, ulong dstBuffer, ulong dstOffset, uint dataSize, void* pData)` | 1676 |  |
| `void CmdFillBuffer(ulong cmdBuffer, ulong dstBuffer, ulong dstOffset, ulong size, uint data)` | 1678 |  |
| `void CmdPushConstants(ulong cmdBuffer, ulong layout, VkShaderStageFlags stage, uint offset, uint size, void* pValues)` | 1680 |  |
| `VkResult CreateSwapchainKHR(VkSwapchainCreateInfoKHR* pCreateInfo, IntPtr pAllocator, out ulong pSwapchain)` | 1683 |  |
| `void DestroySwapchainKHR(ulong swapchain, IntPtr pAllocator)` | 1685 |  |
| `VkResult GetSwapchainImagesKHR(ulong swapchain, uint* pCount, ulong* pImages)` | 1687 |  |
| `VkResult AcquireNextImageKHR(ulong swapchain, ulong timeout, ulong semaphore, ulong fence, uint* pImageIndex)` | 1689 |  |
| `VkResult QueuePresentKHR(ulong queue, VkPresentInfoKHR* pPresentInfo)` | 1691 |  |
| `VkResult GetPhysicalDeviceSurfaceCapabilitiesKHR(ulong physicalDevice, ulong surface, VkSurfaceCapabilitiesKHR* pCaps)` | 1693 |  |
| `VkResult GetPhysicalDeviceSurfaceFormatsKHR(ulong physicalDevice, ulong surface, uint* pCount, VkSurfaceFormatKHR* pFormats)` | 1695 |  |
| `VkResult GetPhysicalDeviceSurfacePresentModesKHR(ulong physicalDevice, ulong surface, uint* pCount, VkPresentModeKHR* pModes)` | 1697 |  |
| `void DestroySurfaceKHR(ulong surface, IntPtr pAllocator)` | 1699 |  |
| `Bool32 GetPhysicalDeviceWin32PresentationSupportKHR(ulong physicalDevice, uint queueFamilyIndex)` | 1701 |  |

### 源文件 `YamaEngine/Vulkan/VulkanMemoryAllocator.cs`

该文件 2412 行；下列 10 个类型声明。
文件级 using（9）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan = Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`

#### `YamaEngine.Vulkan.MemoryUsage`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanMemoryAllocator.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 内存使用策略。Vulkan 这 API 真是啰嗦，光是内存类型就得分一堆， / 这里给个简化版，让上层不用直接面对 MEMORY_PROPERTY_DEVICE_LOCAL_BIT 那一堆。

#### `YamaEngine.Vulkan.AllocationCreateFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanMemoryAllocator.cs:58`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：32
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalBlockCount` | 76 |  |
| `int TotalAllocationCount` | 77 |  |
| `ulong TotalAllocatedBytes;      // 实际分配给上层的` | 78 |  |
| `ulong TotalUsedBytes;           // vkAllocateMemory 总占用` | 79 |  |
| `ulong PeakAllocatedBytes` | 80 |  |
| `int AllocationCountByUsage;     // 按用途汇总` | 81 |  |
| `float FragmentationRatio;       // 碎片率，0~1` | 82 |  |
| `override string ToString()` | 84 |  |
| `int MemoryTypeIndex` | 94 |  |
| `int BlockCount` | 95 |  |
| `ulong BlockBytes` | 96 |  |
| `ulong AllocatedBytes` | 97 |  |
| `int AllocationCount` | 98 |  |
| `float Fragmentation` | 99 |  |
| `readonly ulong Handle` | 106 |  |
| `bool IsValid` | 108 |  |
| `bool IsInvalid` | 109 |  |
| `static VulkanAllocation Null` | 110 |  |
| `bool Equals(VulkanAllocation other)` | 114 |  |
| `override bool Equals(object obj)` | 115 |  |
| `override int GetHashCode()` | 116 |  |
| `static bool operator ==(VulkanAllocation a, VulkanAllocation b)` | 117 |  |
| `static bool operator !=(VulkanAllocation a, VulkanAllocation b)` | 118 |  |
| `override string ToString()` | 119 |  |
| `AllocationCreateFlags Flags` | 125 |  |
| `MemoryUsage Usage` | 126 |  |
| `MemoryPropertyFlags RequiredFlags` | 128 | summary>需要的内存属性位，0 表示按 Usage 自动选。</summary> |
| `MemoryPropertyFlags PreferredFlags` | 130 | summary>优先的内存属性位，能选就选。</summary> |
| `uint MemoryTypeIndex` | 132 | summary>指定 memory type index，~0u 表示不指定。</summary> |
| `IntPtr DedicatedImageHandle` | 134 | summary>专属内存对应的 image/buffer (可选)。</summary> |
| `IntPtr DedicatedBufferHandle` | 135 |  |
| `string Name` | 137 | summary>给分配打个标签，profiler 里能看到。</summary> |

#### `YamaEngine.Vulkan.MemoryBlock`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanMemoryAllocator.cs:149`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 一个 VkDeviceMemory 块，里面挂着 freelist 管理子分配。 / 这种"一个大块切小块"的做法是 GPU 内存分配器的标准套路，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MemoryTypeIndex` | 167 |  |
| `ulong Size` | 168 |  |
| `ulong AllocatedBytes` | 169 |  |
| `int AllocationCount` | 170 |  |
| `bool IsEmpty` | 171 |  |
| `DeviceMemory DeviceMemory` | 172 |  |
| `bool IsMapped` | 173 |  |
| `MemoryBlock(Vk vk, Device device, int memoryTypeIndex, DeviceMemory memory,` | 175 |  |
| `bool TryAllocate(ulong size, ulong alignment, out ulong offset)` | 188 | summary>尝试在当前块里分配。</summary> |
| `bool Free(ulong offset, ulong size)` | 248 | summary>释放某个 offset 的子分配。</summary> |
| `void* MapPersistent()` | 280 | summary>持久映射整块 (HOST_VISIBLE 才能调)。</summary> |
| `void Unmap()` | 296 |  |
| `float ComputeFragmentation()` | 307 | summary>计算当前碎片率。0 完美，1 全碎。</summary> |
| `void Dispose()` | 357 |  |
| `readonly ulong Offset` | 373 |  |
| `readonly ulong Size` | 374 |  |
| `FreeRange(ulong offset, ulong size)` | 375 |  |
| `readonly ulong Offset` | 380 |  |
| `readonly ulong Size` | 381 |  |
| `SubAllocation(ulong offset, ulong size)` | 382 |  |

#### `YamaEngine.Vulkan.MemoryTypePool`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanMemoryAllocator.cs:394`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：30
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 单个 memoryTypeIndex 下管理的所有 block。 / 小对象走 sub-alloc，大对象 (超过 block size 一半) 直接 dedicated alloc。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MemoryTypeIndex` | 410 |  |
| `int BlockCount` | 411 |  |
| `ulong TotalBlockBytes` | 412 |  |
| `ulong TotalAllocatedBytes` | 413 |  |
| `int TotalAllocationCount` | 414 |  |
| `MemoryTypePool(Vk vk, Device device, int memoryTypeIndex,` | 416 |  |
| `bool TryAllocate(ulong size, ulong alignment, AllocationCreateFlags flags,` | 427 | summary>尝试分配。返回的 offset 和 blockId 给外层封装成 VulkanAllocation。</summary> |
| `void Free(int blockId, ulong offset, ulong size)` | 539 |  |
| `void* MapDedicated(int idx, ulong offset, ulong size)` | 583 | summary>映射 dedicated 内存。</summary> |
| `void UnmapDedicated(int idx)` | 597 |  |
| `void* MapBlockPersistent(int blockIdx)` | 607 | summary>持久映射某个 block。</summary> |
| `void UnmapBlock(int blockIdx)` | 613 |  |
| `float ComputeFragmentation()` | 619 |  |
| `DeviceMemory GetDeviceMemoryByBlockId(int blockId)` | 638 | summary>按编码后的 blockId 取回真实 DeviceMemory (dedicated 或 sub-alloc block 均支持)。</summary> |
| `void Dispose()` | 654 |  |
| `readonly DeviceMemory Memory` | 672 |  |
| `readonly ulong Size` | 673 |  |
| `readonly ulong Offset` | 674 |  |
| `DedicatedAllocation(DeviceMemory m, ulong s, ulong o)` | 675 |  |
| `VulkanAllocation Handle` | 688 |  |
| `int MemoryTypeIndex` | 689 |  |
| `int BlockId;          // 编码过的，含 dedicated 位` | 690 |  |
| `ulong Offset` | 691 |  |
| `ulong Size` | 692 |  |
| `ulong Alignment` | 693 |  |
| `MemoryUsage Usage` | 694 |  |
| `string Name` | 695 |  |
| `IntPtr MappedPtr;     // 持久映射的指针，0 表示没映射` | 696 |  |
| `bool IsDedicated` | 697 |  |
| `long AllocFrame;      // 哪一帧分配的，调试用` | 698 |  |

#### `YamaEngine.Vulkan.VulkanMemoryAllocator`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanMemoryAllocator.cs:709`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / Vulkan 内存分配器主入口。对应 VMA 的 VmaAllocator。 / 一个物理设备一个实例。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vk Vk` | 733 |  |
| `Device Device` | 734 |  |
| `int MemoryTypeCount` | 735 |  |
| `int MemoryHeapCount` | 736 |  |
| `VulkanMemoryAllocator(Vk vk, Device device, PhysicalDevice physicalDevice,` | 738 |  |
| `VulkanAllocation AllocateForBuffer(Buffer buffer, in AllocationCreateInfo createInfo)` | 770 | summary> |
| `VulkanAllocation AllocateForImage(Image image, in AllocationCreateInfo createInfo)` | 781 | summary> |
| `VulkanAllocation AllocateMemory(ulong size, ulong alignment, uint memoryTypeBits,` | 792 | summary> |
| `void Free(VulkanAllocation allocation)` | 848 | summary>释放分配。</summary> |
| `void BindBufferMemory(VulkanAllocation allocation, Buffer buffer)` | 880 | summary>把内存绑定到 buffer。</summary> |
| `void BindImageMemory(VulkanAllocation allocation, Image image)` | 889 | summary>把内存绑定到 image。</summary> |
| `void* Map(VulkanAllocation allocation)` | 898 | summary>映射内存 (临时映射，每次 alloc/unmap)。频繁用的话用 MapPersistent。</summary> |
| `void Unmap(VulkanAllocation allocation)` | 924 | summary>解除映射。</summary> |
| `void GetAllocationInfo(VulkanAllocation allocation,` | 944 | summary>获取分配信息。</summary> |
| `void SetAllocationName(VulkanAllocation allocation, string name)` | 954 | summary>设置分配的名字 (debug 用)。</summary> |
| `ulong ComputeTotalAllocated()` | 964 | summary>计算总分配字节。</summary> |
| `ulong ComputeTotalUsed()` | 972 | summary>计算总占用字节 (含 block 内部碎片)。</summary> |
| `AllocatorStats GetStats()` | 980 | summary>获取统计信息。</summary> |
| `BlockStats[] GetPerTypeStats()` | 1008 | summary>按内存类型获取统计。</summary> |
| `void TickFrame(long frameIndex)` | 1028 | summary>每帧调用，更新当前帧号。</summary> |
| `bool CheckBudgetExceeded(int heapIndex, float threshold = 0.9f)` | 1034 | summary>检查内存预算，返回 true 表示接近上限。</summary> |
| `void Dispose()` | 1149 |  |

#### `YamaEngine.Vulkan.AllocatorCreateFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanMemoryAllocator.cs:1167`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Result VkResult` | 1223 |  |
| `VulkanException(Result r, string msg) : base($"` | 1224 |  |
| `VulkanException(Result r) : base($"Vulkan error:` | 1225 |  |
| `MemoryDefragmenter(VulkanMemoryAllocator allocator)` | 1246 |  |
| `DefragStats ComputeDefragStats()` | 1252 | summary>计算需要整理的块。</summary> |
| `int[] GetDefragCandidates(float threshold = 0.5f)` | 1264 | summary>建议整理的内存类型。</summary> |
| `float FragmentationRatio` | 1280 |  |
| `bool ShouldDefrag` | 1281 |  |
| `ulong EstimatedMoveBytes` | 1282 |  |
| `override string ToString()` | 1284 |  |

#### `YamaEngine.Vulkan.BudgetStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanMemoryAllocator.cs:1290`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：43
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>内存预算策略。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 1318 |  |
| `AllocationLeakDetector(VulkanMemoryAllocator allocator)` | 1324 |  |
| `void TrackAllocate(VulkanAllocation alloc, string name, string stackTrace = null)` | 1330 | summary>记录一次分配。</summary> |
| `void TrackFree(VulkanAllocation alloc)` | 1346 | summary>记录一次释放。</summary> |
| `void DumpLeaks()` | 1356 | summary>dump 所有未释放的分配。</summary> |
| `int LeakCount` | 1377 |  |
| `VulkanAllocation Handle` | 1384 |  |
| `string Name` | 1385 |  |
| `string StackTrace` | 1386 |  |
| `DateTime Timestamp` | 1387 |  |
| `static VulkanAllocation AllocateStaging(this VulkanMemoryAllocator allocator,` | 1401 | summary>创建一个 staging buffer (CPU 可写 GPU 可读)。</summary> |
| `static VulkanAllocation AllocateVertexBuffer(this VulkanMemoryAllocator allocator,` | 1432 | summary>创建一个 GPU-only 的顶点缓冲。</summary> |
| `static VulkanAllocation AllocateIndexBuffer(this VulkanMemoryAllocator allocator,` | 1462 | summary>创建一个 GPU-only 的 index buffer。</summary> |
| `static VulkanAllocation AllocateUniformBuffer(this VulkanMemoryAllocator allocator,` | 1492 | summary>创建一个 uniform buffer (CPU 可写)。</summary> |
| `static VulkanAllocation AllocateTexture2D(this VulkanMemoryAllocator allocator,` | 1523 | summary>创建一个 2D 贴图 (GPU only)。</summary> |
| `static VulkanAllocation AllocateDepthImage(this VulkanMemoryAllocator allocator,` | 1562 | summary>创建一个 depth buffer。</summary> |
| `static VulkanAllocation AllocateReadbackBuffer(this VulkanMemoryAllocator allocator,` | 1601 | summary>创建一个 readback buffer (GPU 写 CPU 读)。</summary> |
| `PhysicalDevice PhysicalDevice` | 1639 |  |
| `Device Device` | 1640 |  |
| `AllocatorCreateFlags Flags` | 1641 |  |
| `ulong PreferredBlockSize` | 1642 |  |
| `int MaxAllocationCount` | 1643 |  |
| `BudgetStrategy BudgetStrategy` | 1644 |  |
| `static VulkanMemoryAllocator Create(Vk vk, in AllocatorCreateInfo ci)` | 1650 |  |
| `static bool IsHostVisible(MemoryPropertyFlags flags)` | 1664 |  |
| `static bool IsHostCoherent(MemoryPropertyFlags flags)` | 1667 |  |
| `static bool IsHostCached(MemoryPropertyFlags flags)` | 1670 |  |
| `static bool IsDeviceLocal(MemoryPropertyFlags flags)` | 1673 |  |
| `static bool IsLazilyAllocated(MemoryPropertyFlags flags)` | 1676 |  |
| `static string ToString(MemoryPropertyFlags flags)` | 1679 |  |
| `const ulong UniformBuffer = 256;      // minUniformBufferOffsetAlignment` | 1698 |  |
| `const ulong StorageBuffer = 256;      // minStorageBufferOffsetAlignment` | 1699 |  |
| `const ulong TexelBuffer = 256;        // minTexelBufferOffsetAlignment` | 1700 |  |
| `const ulong ConstantBuffer = 256` | 1701 |  |
| `const ulong StructuredBuffer = 256` | 1702 |  |
| `const ulong VertexBuffer = 1;         // vertex buffer 通常不要求对齐` | 1703 |  |
| `const ulong IndexBuffer = 1` | 1704 |  |
| `const ulong StagingBuffer = 1` | 1705 |  |
| `const ulong Texture = 16;             // 一般 16 字节` | 1706 |  |
| `const ulong RenderTarget = 1` | 1707 |  |
| `const ulong DepthStencil = 1` | 1708 |  |
| `const ulong AccelerationStructure = 256` | 1709 |  |
| `static void QueryFromPhysicalDevice(Vk vk, PhysicalDevice pd,` | 1712 | summary>从物理设备属性查询实际对齐。</summary> |

#### `YamaEngine.Vulkan.AllocationStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanMemoryAllocator.cs:1729`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：56
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>分配策略。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AllocationStrategy Strategy` | 1742 |  |
| `ulong SmallAllocationThreshold` | 1743 |  |
| `ulong PreferredBlockSize` | 1744 |  |
| `int MaxBlockCountPerType` | 1745 |  |
| `bool MergeAdjacentFreeRanges` | 1746 |  |
| `bool UseDedicatedAllocationForLarge` | 1747 |  |
| `float DefragThreshold` | 1748 |  |
| `static AllocationStrategyConfig Default` | 1750 |  |
| `static AllocationStrategyConfig Fast` | 1751 |  |
| `static AllocationStrategyConfig Conservative` | 1757 |  |
| `MemoryPoolPreheater(VulkanMemoryAllocator allocator)` | 1779 |  |
| `void PreheatGpuOnly(ulong totalBytes)` | 1785 | summary>预热 device local 内存 (给贴图/顶点用)。</summary> |
| `void PreheatHostVisible(ulong totalBytes)` | 1793 | summary>预热 host visible 内存。</summary> |
| `static string ToJson(in AllocatorStats stats)` | 1806 |  |
| `static string ToCsv(BlockStats[] perType)` | 1818 |  |
| `static string ToHumanReadable(in AllocatorStats stats)` | 1829 |  |
| `AllocatorDebugView(VulkanMemoryAllocator allocator)` | 1854 |  |
| `AllocatorStats Stats` | 1859 |  |
| `BlockStats[] PerTypeStats` | 1860 |  |
| `string Summary` | 1862 |  |
| `ThreadSafeAllocator(VulkanMemoryAllocator inner)` | 1878 |  |
| `VulkanAllocation AllocateForBuffer(Buffer buffer, in AllocationCreateInfo ci)` | 1883 |  |
| `VulkanAllocation AllocateForImage(Image image, in AllocationCreateInfo ci)` | 1888 |  |
| `void Free(VulkanAllocation alloc)` | 1893 |  |
| `void* Map(VulkanAllocation alloc)` | 1898 |  |
| `void Unmap(VulkanAllocation alloc)` | 1903 |  |
| `AllocatorStats GetStats()` | 1908 |  |
| `void Dispose()` | 1913 |  |
| `FrameAllocationTracker(VulkanMemoryAllocator allocator)` | 1933 |  |
| `void RecordFrame(long frameIndex)` | 1938 |  |
| `FrameAllocStats[] GetRecentFrames(int count)` | 1965 |  |
| `FrameAllocStats? GetFrame(long frameIndex)` | 1976 |  |
| `void Clear()` | 1984 |  |
| `long FrameIndex` | 1993 |  |
| `ulong TotalAllocated` | 1994 |  |
| `ulong TotalUsed` | 1995 |  |
| `int AllocationCount` | 1996 |  |
| `float Fragmentation` | 1997 |  |
| `override string ToString()` | 1999 |  |
| `VulkanAllocation VulkanAlloc` | 2013 |  |
| `ulong Size` | 2014 |  |
| `ulong Alignment` | 2015 |  |
| `MemoryUsage Usage` | 2016 |  |
| `bool IsValid` | 2018 |  |
| `static RHIAllocationHandle Null` | 2019 |  |
| `RHIAllocatorBridge(VulkanMemoryAllocator allocator)` | 2027 |  |
| `RHIAllocationHandle AllocateBuffer(Buffer buffer, MemoryUsage usage, string name = null)` | 2032 |  |
| `void Free(ref RHIAllocationHandle handle)` | 2046 |  |
| `void* Map(RHIAllocationHandle handle)` | 2053 |  |
| `void Unmap(RHIAllocationHandle handle)` | 2058 |  |
| `event Action<AllocatorStats> OnStatsUpdated` | 2081 |  |
| `MemoryPoolMonitor(VulkanMemoryAllocator allocator, TimeSpan? interval = null)` | 2083 |  |
| `void Start()` | 2089 |  |
| `void Stop()` | 2095 |  |
| `AllocatorStats[] GetHistory()` | 2112 |  |
| `void Dispose()` | 2117 |  |

#### `YamaEngine.Vulkan.AllocLogLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanMemoryAllocator.cs:2129`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>分配日志级别。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AllocationLogger(AllocLogLevel level)` | 2145 |  |
| `void LogAllocate(VulkanAllocation alloc, ulong size, string name)` | 2150 |  |
| `void LogFree(VulkanAllocation alloc)` | 2159 |  |
| `void LogWarning(string msg)` | 2168 |  |
| `void LogError(string msg)` | 2177 |  |
| `string Dump()` | 2186 |  |
| `void Clear()` | 2191 |  |
| `AllocatorConfigBuilder WithPhysicalDevice(PhysicalDevice pd)` | 2210 |  |
| `AllocatorConfigBuilder WithDevice(Device device)` | 2213 |  |
| `AllocatorConfigBuilder WithFlags(AllocatorCreateFlags flags)` | 2216 |  |
| `AllocatorConfigBuilder WithBlockSize(ulong bytes)` | 2219 |  |
| `AllocatorConfigBuilder WithBudgetStrategy(BudgetStrategy bs)` | 2222 |  |
| `AllocatorCreateInfo Build()` | 2225 |  |

#### `YamaEngine.Vulkan.IAllocatorCallbacks`

- 类别：`public interface`
- 声明位置：`YamaEngine/Vulkan/VulkanMemoryAllocator.cs:2243`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：29
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>分配回调接口。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void OnAllocate(VulkanAllocation alloc, ulong size, int memTypeIndex)` | 2255 |  |
| `void OnFree(VulkanAllocation alloc)` | 2256 |  |
| `void OnBlockCreated(int memTypeIndex, ulong blockSize)` | 2257 |  |
| `void OnBlockDestroyed(int memTypeIndex, ulong blockSize)` | 2258 |  |
| `void OnBudgetExceeded(int heapIndex)` | 2259 |  |
| `int AllocateCount` | 2265 |  |
| `int FreeCount` | 2266 |  |
| `int BlockCreatedCount` | 2267 |  |
| `int BlockDestroyedCount` | 2268 |  |
| `int BudgetExceededCount` | 2269 |  |
| `ulong LastAllocatedSize` | 2270 |  |
| `void OnAllocate(VulkanAllocation alloc, ulong size, int memTypeIndex)` | 2272 |  |
| `void OnFree(VulkanAllocation alloc)` | 2275 |  |
| `void OnBlockCreated(int memTypeIndex, ulong blockSize)` | 2276 |  |
| `void OnBlockDestroyed(int memTypeIndex, ulong blockSize)` | 2277 |  |
| `void OnBudgetExceeded(int heapIndex)` | 2278 |  |
| `void Reset()` | 2280 |  |
| `const int Major = 1` | 2294 |  |
| `const int Minor = 0` | 2295 |  |
| `const int Patch = 0` | 2296 |  |
| `const string VersionString = "1.0.0"` | 2297 |  |
| `static string GetInfo()` | 2299 |  |
| `static bool TestAlignment(ulong value, ulong alignment, ulong expected)` | 2312 | summary>测试对齐。</summary> |
| `static float TestFragmentation(ulong[] freeSizes, ulong maxFree)` | 2319 | summary>测试碎片计算。</summary> |
| `static int TestMemoryTypeSelection(uint typeBits, MemoryPropertyFlags required,` | 2328 | summary>测试内存类型选择。</summary> |
| `LegacyAllocator(VulkanMemoryAllocator inner)` | 2389 |  |
| `ulong Allocate(ulong size, ulong alignment)` | 2391 |  |
| `void Free(ulong handle)` | 2398 |  |
| `void Dispose()` | 2403 |  |

### 源文件 `YamaEngine/Vulkan/VulkanPipeline.cs`

该文件 683 行；下列 2 个类型声明。
文件级 using（8）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan = Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.RHI.Vulkan.VulkanRootSignature`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanPipeline.cs:17`
- 继承/泛型尾缀：`: RHIRootSignature`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VulkanRootSignature(VulkanDevice device, RHIRootSignatureDesc desc)` | 28 |  |
| `override string Name` | 92 |  |
| `override unsafe void Dispose()` | 94 |  |

#### `YamaEngine.RHI.Vulkan.VulkanPipelineState`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanPipeline.cs:112`
- 继承/泛型尾缀：`: RHIPipelineState`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VulkanPipelineState(VulkanDevice device, RHIGraphicsPipelineDesc desc, VulkanRootSignature rootSig)` | 122 |  |
| `VulkanPipelineState(VulkanDevice device, RHIComputePipelineDesc desc, VulkanRootSignature rootSig)` | 133 |  |
| `VulkanPipelineState(VulkanDevice device, RHIMeshPipelineDesc desc, VulkanRootSignature rootSig)` | 144 |  |
| `override string Name` | 668 |  |
| `override RHIPipelineType PipelineType` | 669 |  |
| `override void Dispose()` | 671 |  |

### 源文件 `YamaEngine/Vulkan/VulkanPipelineCache.cs`

该文件 1427 行；下列 18 个类型声明。
文件级 using（14）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan = Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Security.Cryptography`, `System.Text`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Vulkan.PipelineCacheCreateFlagsExt`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:40`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`

#### `YamaEngine.Vulkan.PipelineStateKey`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:56`
- 继承/泛型尾缀：`: IEquatable<PipelineStateKey>`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>管线状态 hash key。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly ulong Hash` | 58 |  |
| `PipelineStateKey(ulong hash)` | 59 |  |
| `bool Equals(PipelineStateKey other)` | 60 |  |
| `override bool Equals(object obj)` | 61 |  |
| `override int GetHashCode()` | 62 |  |
| `static bool operator ==(PipelineStateKey a, PipelineStateKey b)` | 63 |  |
| `static bool operator !=(PipelineStateKey a, PipelineStateKey b)` | 64 |  |
| `override string ToString()` | 65 |  |

#### `YamaEngine.Vulkan.PipelineCacheStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>管线缓存统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CacheHits` | 71 |  |
| `int CacheMisses` | 72 |  |
| `int TotalCreated` | 73 |  |
| `int CurrentlyCached` | 74 |  |
| `int BackgroundQueueSize` | 75 |  |
| `long TotalCompileTimeMs` | 76 |  |
| `long SavedTimeMs` | 77 |  |
| `float HitRate` | 79 |  |
| `override string ToString()` | 81 |  |

#### `YamaEngine.Vulkan.PipelineCreateRequest`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>管线创建请求。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PipelineStateKey Key` | 91 |  |
| `GraphicsPipelineCreateInfo CreateInfo` | 92 |  |
| `PipelineLayout Layout` | 93 |  |
| `RenderPass RenderPass` | 94 |  |
| `string DebugName` | 95 |  |
| `int Priority;  // 数字越大优先级越高` | 96 |  |
| `long SubmittedFrame` | 97 |  |

#### `YamaEngine.Vulkan.PipelineCreateResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:101`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>管线创建结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Pipeline Pipeline` | 103 |  |
| `PipelineStateKey Key` | 104 |  |
| `bool FromCache` | 105 |  |
| `bool Success` | 106 |  |
| `Result VkResult` | 107 |  |
| `long CompileTimeMs` | 108 |  |
| `string Error` | 109 |  |

#### `YamaEngine.Vulkan.PipelineStateHasher`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:120`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 管线状态哈希器。把 graphics pipeline create info 的关键字段塞进一个 64 位 hash。 / 注意：Vulkan 的 CreateInfo 里有指针，不能直接 hash，得手动遍历每个字段。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PipelineStateKey ComputeHash(in GraphicsPipelineCreateInfo ci)` | 122 |  |

#### `YamaEngine.Vulkan.PipelineCacheEntry`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:245`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>管线缓存条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PipelineStateKey Key` | 247 |  |
| `Pipeline Pipeline` | 248 |  |
| `PipelineLayout Layout` | 249 |  |
| `RenderPass RenderPass` | 250 |  |
| `string DebugName` | 251 |  |
| `DateTime CreatedAt` | 252 |  |
| `long LastUsedFrame` | 253 |  |
| `int UseCount` | 254 |  |
| `bool IsCompiling` | 255 |  |
| `Task<PipelineCreateResult> CompilationTask` | 256 |  |
| `long CompileTimeMs` | 257 |  |

#### `YamaEngine.Vulkan.BackgroundCompileQueue`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:267`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 后台编译队列。优先级队列 + worker 线程。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int QueueSize` | 280 |  |
| `BackgroundCompileQueue(Vk vk, Device device, PipelineCache cache, int workerCount = 2)` | 285 |  |
| `void Enqueue(PipelineCreateRequest req)` | 303 |  |
| `bool TryDequeue(out PipelineCreateRequest req)` | 312 |  |
| `event Action<PipelineCreateRequest> OnCompileRequested` | 337 |  |
| `void Stop()` | 339 |  |
| `void Dispose()` | 347 |  |

#### `YamaEngine.Vulkan.DiskPipelineCache`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:363`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 磁盘缓存。VkPipelineCache 可以序列化到文件，下次启动加载。 / 这个能省 50% 以上的管线编译时间，必备。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PipelineCache VkCache` | 371 |  |
| `string CachePath` | 372 |  |
| `DiskPipelineCache(Vk vk, Device device, string cachePath)` | 374 |  |
| `bool LoadFromDisk()` | 382 | summary>加载磁盘缓存到内存。</summary> |
| `PipelineCache CreateVkCache()` | 399 | summary>创建 VkPipelineCache (带初始数据)。</summary> |
| `void SaveToDisk()` | 420 | summary>保存 VkPipelineCache 到磁盘。</summary> |
| `void MergeCacheData(PipelineCache[] others)` | 463 | summary>合并其他 VkPipelineCache 的数据。</summary> |
| `void Destroy()` | 473 | summary>销毁 VkPipelineCache。</summary> |

#### `YamaEngine.Vulkan.VulkanPipelineCache`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:490`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 管线缓存系统主类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PipelineCache VkCache` | 505 |  |
| `ref PipelineCacheStats Stats` | 506 |  |
| `VulkanPipelineCache(Vk vk, Device device, string cacheDir,` | 508 |  |
| `PipelineCreateResult GetOrCreate(ref GraphicsPipelineCreateInfo ci, string debugName = null)` | 536 | summary>同步创建/获取管线。命中缓存秒返回，没命中现场编译。</summary> |
| `PipelineStateKey CreateAsync(ref GraphicsPipelineCreateInfo ci, string debugName = null,` | 616 | summary>异步创建管线 (提交到后台队列)。立即返回，调用方需要轮询 IsReady。</summary> |
| `bool IsReady(PipelineStateKey key)` | 653 | summary>查询某个 key 的管线是否已就绪。</summary> |
| `Pipeline GetPipeline(PipelineStateKey key)` | 666 | summary>获取已就绪的管线。未就绪返回 default。</summary> |
| `Pipeline GetPipelineWithFallback(PipelineStateKey key, Pipeline fallback)` | 684 | summary>获取管线 (未就绪时返回 fallback)。</summary> |
| `PipelineCreateResult WaitAndGet(PipelineStateKey key, TimeSpan timeout)` | 697 | summary>等待管线编译完成。</summary> |
| `void TickFrame(long frameIndex)` | 783 | summary>每帧调用，更新帧号 + 清理长时间不用的管线。</summary> |
| `void EvictUnused(long maxIdleFrames)` | 790 | summary>清理长时间不用的管线。</summary> |
| `void Invalidate(PipelineStateKey key)` | 816 | summary>让某个 key 失效 (shader 改了之后调用)。</summary> |
| `void InvalidateByShaderModule(ShaderModule module)` | 832 | summary>按 shader module 失效所有用它的管线。</summary> |
| `void SaveDiskCache()` | 844 | summary>保存磁盘缓存。退出前调用。</summary> |
| `PipelineCacheStats GetStats()` | 853 | summary>获取统计。</summary> |
| `void Dispose()` | 855 |  |

#### `YamaEngine.Vulkan.VulkanComputePipelineCache`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:884`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>compute pipeline 缓存。和 graphics 类似但用 ComputePipelineCreateInfo。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VulkanComputePipelineCache(Vk vk, Device device, PipelineCache vkCache)` | 893 |  |
| `Pipeline GetOrCreate(ref ComputePipelineCreateInfo ci)` | 900 |  |
| `(int hits, int misses) GetStats()` | 939 |  |
| `void Dispose()` | 941 |  |

#### `YamaEngine.Vulkan.GraphicsPipelineStateBuilder`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:957`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>Graphics pipeline state builder。简化 CreateInfo 的构建。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GraphicsPipelineStateBuilder()` | 976 |  |
| `GraphicsPipelineStateBuilder AddShaderStage(ShaderModule module, ShaderStageFlags stage, string entry = "main")` | 1010 |  |
| `GraphicsPipelineStateBuilder SetTopology(PrimitiveTopology topo)` | 1022 |  |
| `GraphicsPipelineStateBuilder SetCullMode(CullModeFlags mode)` | 1028 |  |
| `GraphicsPipelineStateBuilder SetPolygonMode(PolygonMode mode)` | 1034 |  |
| `GraphicsPipelineStateBuilder SetDepthTest(bool enable, bool write, CompareOp op = CompareOp.Less)` | 1040 |  |
| `GraphicsPipelineStateBuilder AddBlendAttachment(bool enable = false,` | 1048 |  |
| `GraphicsPipelineStateBuilder AddVertexBinding(uint binding, uint stride,` | 1070 |  |
| `GraphicsPipelineStateBuilder AddVertexAttribute(uint location, uint binding, Format format, uint offset)` | 1082 |  |
| `GraphicsPipelineStateBuilder AddDynamicState(DynamicState state)` | 1094 |  |
| `GraphicsPipelineStateBuilder SetLayout(PipelineLayout layout)` | 1100 |  |
| `GraphicsPipelineStateBuilder SetRenderPass(RenderPass rp, uint subpass = 0)` | 1106 |  |
| `GraphicsPipelineCreateInfo Build()` | 1114 | summary>构建 GraphicsPipelineCreateInfo。注意返回的 struct 里指针指向 builder 内部，builder 不能提前释放。</summary> |

#### `YamaEngine.Vulkan.PipelinePreheater`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:1178`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 管线预热器。引擎启动时从配置文件加载所有 PSO，提前编译。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PipelinePreheater(VulkanPipelineCache cache)` | 1182 |  |
| `int PreheatFromFile(string path)` | 1188 | summary>从文件加载 PSO 描述并提交编译。</summary> |
| `bool WaitAll(TimeSpan timeout)` | 1197 | summary>等待所有后台编译完成。</summary> |

#### `YamaEngine.Vulkan.PipelineCacheMonitor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:1215`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>管线缓存监控。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<PipelineCacheStats> OnStatsUpdated` | 1224 |  |
| `PipelineCacheMonitor(VulkanPipelineCache cache, TimeSpan? interval = null)` | 1226 |  |
| `PipelineCacheStats[] GetHistory()` | 1246 |  |
| `void Dispose()` | 1251 |  |

#### `YamaEngine.Vulkan.PipelineCacheVersion`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:1262`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Version = "1.0.0"` | 1264 |  |
| `const string Description = "YamaEngine Vulkan Pipeline Cache (with disk serialization + async compilation)"` | 1265 |  |

#### `YamaEngine.Vulkan.ShaderModuleCache`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:1311`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>ShaderModule 缓存。相同的 SPIR-V 只创建一次 module。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderModuleCache(Vk vk, Device device)` | 1318 |  |
| `ShaderModule GetOrCreate(byte[] spirv)` | 1324 |  |
| `void Dispose()` | 1365 |  |

#### `YamaEngine.Vulkan.PipelineCacheStatsExporter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:1380`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string ToJson(in PipelineCacheStats s)` | 1382 |  |
| `static string ToHumanReadable(in PipelineCacheStats s)` | 1396 |  |

#### `YamaEngine.Vulkan.PipelineCacheTestStub`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanPipelineCache.cs:1403`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ulong TestHash(uint a, uint b, uint c)` | 1405 |  |
| `static bool TestHitRate(int hits, int misses, float expected, float eps = 0.01f)` | 1417 |  |

### 源文件 `YamaEngine/Vulkan/VulkanQueryPool.cs`

该文件 1095 行；下列 19 个类型声明。
文件级 using（10）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan = Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Threading`

#### `YamaEngine.Vulkan.QueryTypeExt`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>查询类型。</summary>

#### `YamaEngine.Vulkan.PipelineStatisticFlagsExt`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:50`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`

#### `YamaEngine.Vulkan.QueryResultFlagsExt`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:68`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`

#### `YamaEngine.Vulkan.GpuTimestamp`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:82`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>单个 GPU 时间戳记录。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint QueryIndex` | 85 | summary>查询索引。</summary> |
| `ulong Ticks` | 87 | summary>GPU 端时间戳 (单位 ns，需要 timestampPeriod 转换)。</summary> |
| `double Nanoseconds` | 89 | summary>实际时间 (ns)。</summary> |
| `string Label` | 91 | summary>标签。</summary> |
| `long FrameIndex` | 93 | summary>所在的帧。</summary> |

#### `YamaEngine.Vulkan.GpuTimeRange`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:97`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>两个时间戳之间的一段 GPU 时间。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GpuTimestamp Start` | 99 |  |
| `GpuTimestamp End` | 100 |  |
| `double DurationNs` | 101 |  |
| `double DurationUs` | 102 |  |
| `double DurationMs` | 103 |  |
| `string Label` | 104 |  |
| `override string ToString()` | 106 |  |

#### `YamaEngine.Vulkan.OcclusionResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:111`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>Occlusion 查询结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint QueryIndex` | 113 |  |
| `ulong SampleCount` | 114 |  |
| `bool Passed` | 115 |  |

#### `YamaEngine.Vulkan.PipelineStatsResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>管线统计结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint QueryIndex` | 121 |  |
| `ulong InputAssemblyVertices` | 122 |  |
| `ulong InputAssemblyPrimitives` | 123 |  |
| `ulong VertexShaderInvocations` | 124 |  |
| `ulong GeometryShaderInvocations` | 125 |  |
| `ulong GeometryShaderPrimitives` | 126 |  |
| `ulong ClippingInvocations` | 127 |  |
| `ulong ClippingPrimitives` | 128 |  |
| `ulong FragmentShaderInvocations` | 129 |  |
| `ulong TessellationControlShaderPatches` | 130 |  |
| `ulong TessellationEvaluationShaderInvocations` | 131 |  |
| `ulong ComputeShaderInvocations` | 132 |  |
| `override string ToString()` | 134 |  |

#### `YamaEngine.Vulkan.QueryPoolStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:141`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>查询池统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TimestampQueryCount` | 143 |  |
| `int OcclusionQueryCount` | 144 |  |
| `int PipelineStatsQueryCount` | 145 |  |
| `int TotalAllocated` | 146 |  |
| `int TotalFree` | 147 |  |
| `int PendingResults` | 148 |  |
| `override string ToString()` | 150 |  |

#### `YamaEngine.Vulkan.QueryPool`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:163`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 单个 VkQueryPool 包装。负责分配/释放 query index，回收复用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Silk.NET.Vulkan.QueryPool Handle` | 174 |  |
| `QueryTypeExt Type` | 175 |  |
| `uint QueryCount` | 176 |  |
| `int UsedCount` | 177 |  |
| `int FreeCount` | 178 |  |
| `bool TryAllocate(out uint index)` | 192 | summary>分配一个 query index。</summary> |
| `bool TryAllocateMany(int count, uint[] outIndices)` | 205 | summary>批量分配。</summary> |
| `void Release(uint index)` | 221 | summary>释放 query index。</summary> |
| `Result GetResults(uint index, uint count, ulong[] outData,` | 234 | summary>获取结果 (uint64)。</summary> |
| `void CmdReset(CommandBuffer cmd, uint firstQuery, uint queryCount)` | 246 | summary>重置查询 (Vulkan 里要 vkCmdResetQueryPool 才能用)。</summary> |
| `void Dispose()` | 251 |  |

#### `YamaEngine.Vulkan.TimestampQueryManager`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:266`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 时间戳查询管理。专门负责 vkCmdWriteTimestamp。 / 关键思路：每帧分配 N 个 timestamp 查询槽，记录开始/结束，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PendingCount` | 279 |  |
| `int CompletedCount` | 284 |  |
| `TimestampQueryManager(Vk vk, Device device, CommandBuffer cmd,` | 289 |  |
| `uint WriteTimestamp(PipelineStageFlags stage, string label)` | 314 | summary>写一个时间戳。返回 query index，等结果时用。</summary> |
| `GpuTimeRange BeginRange(string label, PipelineStageFlags stage = PipelineStageFlags.TopOfPipeBit)` | 335 | summary>开始一个时间范围。</summary> |
| `void EndRange(ref GpuTimeRange range, PipelineStageFlags stage = PipelineStageFlags.BottomOfPipeBit)` | 345 | summary>结束一个时间范围。</summary> |
| `GpuTimestamp[] FetchPendingResults()` | 357 | summary>获取上一帧的所有时间戳结果。</summary> |
| `GpuTimeRange[] ComputeRanges()` | 396 | summary>计算所有完成的 range 的耗时。</summary> |
| `void OnFrameBegin(long frameIndex)` | 424 | summary>每帧开始调用，重置本帧 query pool。</summary> |
| `void ReleaseCompleted()` | 430 | summary>释放所有完成的 query index。</summary> |
| `void Dispose()` | 439 |  |

#### `YamaEngine.Vulkan.OcclusionQueryManager`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:453`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / Occlusion 查询管理。begin/end 之间画了多少像素。 / 典型用法：bounding box 遮挡剔除。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int UsedCount` | 465 | summary>当前已分配的在用查询数。</summary> |
| `OcclusionQueryManager(Vk vk, Device device, CommandBuffer cmd,` | 467 |  |
| `uint BeginQuery(string label)` | 487 | summary>开始 occlusion 查询。</summary> |
| `void EndQuery(uint idx)` | 497 | summary>结束 occlusion 查询。</summary> |
| `OcclusionResult[] FetchResults()` | 503 | summary>获取所有结果。</summary> |
| `void CmdBeginConditionalRender(uint idx, bool invert = false)` | 538 | summary>条件渲染 (基于已完成的 occlusion 查询)。</summary> |
| `void Dispose()` | 553 |  |

#### `YamaEngine.Vulkan.PipelineStatsQueryManager`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:563`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 管线统计查询管理。统计 GPU 执行了多少 vertex shader / fragment shader 等。 / 用于发现 overdraw / geometry shader 滥用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int UsedCount` | 575 | summary>当前已分配的在用查询数。</summary> |
| `PipelineStatsQueryManager(Vk vk, Device device, CommandBuffer cmd,` | 577 |  |
| `uint BeginStats(string label)` | 602 | summary>开始统计查询。</summary> |
| `void EndStats(uint idx)` | 611 | summary>结束统计查询。</summary> |
| `PipelineStatsResult[] FetchResults()` | 617 | summary>获取结果。</summary> |
| `void Dispose()` | 682 |  |

#### `YamaEngine.Vulkan.VulkanQueryPoolManager`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:692`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 查询池管理器主入口。一个设备一个实例，统一管理所有 query。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TimestampPeriod` | 709 |  |
| `VulkanQueryPoolManager(Vk vk, Device device, PhysicalDevice physicalDevice,` | 711 |  |
| `void BeginFrame(CommandBuffer cmd, long frameIndex)` | 731 | summary>每帧开始调用，绑定到某个 command buffer。</summary> |
| `TimestampQueryManager Timestamp` | 740 |  |
| `OcclusionQueryManager Occlusion` | 741 |  |
| `PipelineStatsQueryManager PipelineStats` | 742 |  |
| `void EndFrame()` | 745 | summary>每帧结束调用，获取上一帧的结果。</summary> |
| `GpuTimestamp[] GetFrameTimestamps(long frameIndex)` | 765 | summary>获取某帧的所有 timestamp。</summary> |
| `GpuTimestamp[][] GetRecentTimestamps(int count)` | 774 | summary>获取最近 N 帧的 timestamp。</summary> |
| `QueryPoolStats GetStats()` | 788 | summary>获取统计。</summary> |
| `void Dispose()` | 800 |  |

#### `YamaEngine.Vulkan.GpuProfiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:815`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / GPU 性能分析器。给上层用，自动管理 begin/end，统计每段耗时。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GpuProfiler(VulkanQueryPoolManager poolMgr)` | 823 |  |
| `void BeginRange(string name, PipelineStageFlags stage = PipelineStageFlags.TopOfPipeBit)` | 829 | summary>开始一段 GPU 计时。</summary> |
| `void EndRange(string name, PipelineStageFlags stage = PipelineStageFlags.BottomOfPipeBit)` | 836 | summary>结束一段 GPU 计时。</summary> |
| `GpuTimeRange[] GetCompletedRanges()` | 848 | summary>获取所有已完成的 range。</summary> |
| `void RecordFrame()` | 854 | summary>记录一帧的数据到历史。</summary> |
| `(double avg, double max, double min, int count) GetRangeStats(string name)` | 873 | summary>获取某段历史的平均/最大/最小。</summary> |
| `string[] GetAllRangeNames()` | 891 | summary>获取所有 range 名字。</summary> |
| `string ExportReport()` | 902 | summary>导出报告。</summary> |

#### `YamaEngine.Vulkan.FrameTimeTracker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:920`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>帧时间统计器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FrameTimeTracker(VulkanQueryPoolManager poolMgr)` | 926 |  |
| `void BeginFrame(string label = "Frame")` | 931 |  |
| `void EndFrame(string label = "Frame")` | 936 |  |
| `void RecordFrame(double frameMs)` | 941 |  |
| `(double avg, double max, double min, double p99) GetStats()` | 950 |  |

#### `YamaEngine.Vulkan.QueryPoolMonitor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:974`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<QueryPoolStats> OnStatsUpdated` | 983 |  |
| `QueryPoolMonitor(VulkanQueryPoolManager mgr, TimeSpan? interval = null)` | 985 |  |
| `QueryPoolStats[] GetHistory()` | 1005 |  |
| `void Dispose()` | 1010 |  |

#### `YamaEngine.Vulkan.QueryPoolStatsExporter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:1021`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string ToJson(in QueryPoolStats s)` | 1023 |  |

#### `YamaEngine.Vulkan.QueryPoolVersion`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:1040`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Version = "1.0.0"` | 1042 |  |
| `const string Description = "YamaEngine Vulkan Query Pool Manager (timestamp/occlusion/pipeline stats)"` | 1043 |  |

#### `YamaEngine.Vulkan.QueryPoolTestStub`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanQueryPool.cs:1050`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static double TestTimestampToMs(ulong ticks, float period)` | 1052 |  |
| `static bool TestStatsFlags(PipelineStatisticFlagsExt flags, PipelineStatisticFlagsExt check)` | 1055 |  |
| `static int TestCountBits(uint v)` | 1058 |  |

### 源文件 `YamaEngine/Vulkan/VulkanResources.cs`

该文件 1092 行；下列 8 个类型声明。
文件级 using（9）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Runtime.InteropServices`, `System.Text`

#### `YamaEngine.RHI.Vulkan.VkFormatMapper`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Vulkan/VulkanResources.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Format ToVkFormat(RHIFormat fmt)` | 19 |  |
| `static RHIFormat FromVkFormat(Format fmt)` | 89 |  |
| `static BlendFactor ToVkBlendFactor(RHIBlend b)` | 145 |  |
| `static BlendOp ToVkBlendOp(RHIBlendOp op)` | 170 |  |
| `static CompareOp ToVkCompareOp(RHIComparison c)` | 183 |  |
| `static StencilOp ToVkStencilOp(RHIStencilOp op)` | 199 |  |
| `static CullModeFlags ToVkCullMode(RHICullMode c)` | 215 |  |
| `static PolygonMode ToVkPolygonMode(RHIFillMode f)` | 226 |  |
| `static PrimitiveTopology ToVkTopology(RHIPrimitiveTopology t)` | 236 |  |
| `static ShaderStageFlags ToVkShaderStage(RHIShaderStage s)` | 251 |  |
| `static ShaderStageFlags ToVkShaderVisibility(RHIShaderVisibility v)` | 269 |  |
| `static SamplerAddressMode ToVkAddressMode(RHITextureAddressMode m)` | 285 |  |
| `static DescriptorType ToVkDescriptorType(RHIRootParameterType t)` | 298 |  |
| `static ImageAspectFlags GetAspectMask(Format fmt)` | 310 |  |
| `static (ImageLayout, AccessFlags, PipelineStageFlags) ResourceStateToVk(RHIResourceState state)` | 319 |  |
| `static SampleCountFlags ToVkSampleCount(int sampleCount)` | 343 |  |

#### `YamaEngine.RHI.Vulkan.VkHelper`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Vulkan/VulkanResources.cs:363`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Check(Result result, string message = "Vulkan operation failed")` | 365 |  |
| `static byte[] StringToUtf8(string s)` | 371 |  |
| `static unsafe string PtrToString(byte* ptr)` | 378 |  |
| `static uint FindMemoryType(PhysicalDeviceMemoryProperties memProps, uint typeFilter, MemoryPropertyFlags props)` | 386 |  |
| `static bool HasFlag<T>(T value, T flag) where T : struct, Enum` | 397 |  |

#### `YamaEngine.RHI.Vulkan.VkAllocation`

- 类别：`internal unsafe struct`
- 声明位置：`YamaEngine/Vulkan/VulkanResources.cs:409`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DeviceMemory Memory` | 411 |  |
| `ulong Offset` | 412 |  |
| `ulong Size` | 413 |  |
| `uint MemoryTypeIndex` | 414 |  |
| `bool IsDedicated` | 415 |  |
| `void* MappedPtr` | 416 |  |

#### `YamaEngine.RHI.Vulkan.VkMemoryAllocator`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanResources.cs:419`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VkMemoryAllocator(Vk vk, Device device, PhysicalDevice physicalDevice)` | 431 |  |
| `VkAllocation Allocate(MemoryRequirements reqs, MemoryPropertyFlags preferredFlags)` | 442 |  |
| `VkAllocation AllocateForBuffer(Buffer buffer, MemoryPropertyFlags preferredFlags)` | 455 |  |
| `VkAllocation AllocateForImage(Image image, MemoryPropertyFlags preferredFlags)` | 464 |  |
| `void Free(VkAllocation alloc)` | 526 |  |
| `void* Map(VkAllocation alloc)` | 549 |  |
| `void Unmap(VkAllocation alloc)` | 560 |  |
| `void Dispose()` | 566 |  |

#### `YamaEngine.RHI.Vulkan.MemoryBlock`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanResources.cs:583`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DeviceMemory Memory` | 589 |  |
| `ulong Size` | 590 |  |
| `uint MemoryTypeIndex` | 591 |  |
| `void* MappedPtr` | 592 |  |
| `MemoryBlock(Vk vk, Device device, uint memoryTypeIndex, ulong size,` | 595 |  |
| `bool TryAllocate(MemoryRequirements reqs, out VkAllocation alloc)` | 626 |  |
| `void Free(VkAllocation alloc)` | 677 |  |
| `void Dispose()` | 724 |  |
| `ulong Offset` | 736 |  |
| `ulong Size` | 737 |  |

#### `YamaEngine.RHI.Vulkan.VulkanBuffer`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanResources.cs:745`
- 继承/泛型尾缀：`: RHIBuffer`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VulkanBuffer(VulkanDevice device, RHIBufferDesc desc)` | 756 |  |
| `override ulong GpuVirtualAddress` | 810 |  |
| `override RHIBufferDesc? BufferDesc` | 811 |  |
| `override RHITextureDesc? TextureDesc` | 812 |  |
| `override RHIResourceState CurrentState` | 813 |  |
| `override string Name` | 814 |  |
| `override ulong AllocatedBytes` | 815 |  |
| `void* GetMappedPointer()` | 817 |  |
| `override void Dispose()` | 824 |  |

#### `YamaEngine.RHI.Vulkan.VulkanTexture`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanResources.cs:840`
- 继承/泛型尾缀：`: RHITexture`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VulkanTexture(VulkanDevice device, RHITextureDesc desc)` | 853 |  |
| `ImageView CreateView(uint baseMip, uint levelCount, uint baseLayer, uint layerCount)` | 962 |  |
| `override ulong GpuVirtualAddress` | 987 |  |
| `override RHIBufferDesc? BufferDesc` | 988 |  |
| `override RHITextureDesc? TextureDesc` | 989 |  |
| `override RHIResourceState CurrentState` | 990 |  |
| `override string Name` | 991 |  |
| `override ulong AllocatedBytes` | 992 |  |
| `override void Dispose()` | 994 |  |

#### `YamaEngine.RHI.Vulkan.VkSemaphore`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanResources.cs:1024`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Semaphore Handle` | 1026 |  |
| `VkSemaphore(VulkanDevice device, ulong initialValue = 0)` | 1030 |  |
| `ulong GetValue()` | 1051 |  |
| `void Signal(ulong value)` | 1058 |  |
| `void Wait(ulong value, ulong timeoutNs = ulong.MaxValue)` | 1070 |  |
| `void Dispose()` | 1084 |  |

### 源文件 `YamaEngine/Vulkan/VulkanShaderManager.cs`

该文件 1193 行；下列 22 个类型声明。
文件级 using（13）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan = Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Security.Cryptography`, `System.Text`, `System.Threading`

#### `YamaEngine.Vulkan.ShaderStageExt`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>Shader 阶段。</summary>

#### `YamaEngine.Vulkan.ShaderSourceLanguage`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>Shader 源码语言。</summary>

#### `YamaEngine.Vulkan.ShaderOptimizationLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>shaderc 优化级别。</summary>

#### `YamaEngine.Vulkan.ShaderCompileResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>编译结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 79 |  |
| `byte[] Spirv` | 80 |  |
| `string ErrorMsg` | 81 |  |
| `string WarningMsg` | 82 |  |
| `long CompileTimeMs` | 83 |  |
| `ShaderStageExt Stage` | 84 |  |
| `string SourcePath` | 85 |  |
| `override string ToString()` | 87 |  |

#### `YamaEngine.Vulkan.ShaderReflectionInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:93`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>Shader 反射信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderStageExt Stage` | 95 |  |
| `List<DescriptorSetInfo> DescriptorSets = new()` | 96 |  |
| `List<PushConstantRange> PushConstants = new()` | 97 |  |
| `List<VertexInputAttribute> VertexInputs = new()` | 98 |  |
| `List<ShaderResource> Resources = new()` | 99 |  |
| `Dictionary<uint, uint> SpecConstants = new()` | 100 |  |
| `string EntryPoint` | 101 |  |
| `uint LocalSizeX, LocalSizeY, LocalSizeZ;  // compute` | 102 |  |

#### `YamaEngine.Vulkan.DescriptorSetInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:106`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>Descriptor set 反射信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Set` | 108 |  |
| `List<DescriptorBindingInfo> Bindings = new()` | 109 |  |

#### `YamaEngine.Vulkan.DescriptorBindingInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>Descriptor binding 反射信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Set` | 115 |  |
| `uint Binding` | 116 |  |
| `DescriptorType Type` | 117 |  |
| `uint Count` | 118 |  |
| `ShaderStageFlags StageFlags` | 119 |  |
| `string Name` | 120 |  |
| `bool IsBindless` | 121 |  |

#### `YamaEngine.Vulkan.VertexInputAttribute`

- 类别：`public class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:125`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>顶点输入属性。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Location` | 127 |  |
| `Format Format` | 128 |  |
| `string Name` | 129 |  |

#### `YamaEngine.Vulkan.ShaderResource`

- 类别：`public class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>Shader 资源 (uniform/block)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 135 |  |
| `uint Set` | 136 |  |
| `uint Binding` | 137 |  |
| `DescriptorType Type` | 138 |  |
| `ulong Size` | 139 |  |
| `ShaderStageFlags Stage` | 140 |  |

#### `YamaEngine.Vulkan.ShaderManagerStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:144`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>Shader 管理器统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalCompiled` | 146 |  |
| `int CacheHits` | 147 |  |
| `int CacheMisses` | 148 |  |
| `int ModulesCreated` | 149 |  |
| `int ModulesActive` | 150 |  |
| `long TotalCompileTimeMs` | 151 |  |
| `float HitRate` | 153 |  |
| `override string ToString()` | 155 |  |

#### `YamaEngine.Vulkan.ShadercNative`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:166`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>shaderc 的 P/Invoke 包装。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static extern IntPtr shaderc_compiler_initialize()` | 171 |  |
| `static extern void shaderc_compiler_release(IntPtr compiler)` | 174 |  |
| `static extern IntPtr shaderc_compile_options_initialize()` | 177 |  |
| `static extern void shaderc_compile_options_release(IntPtr options)` | 180 |  |
| `static extern void shaderc_compile_options_set_optimization_level(` | 183 |  |
| `static extern void shaderc_compile_options_set_target_env(` | 187 |  |
| `static extern void shaderc_compile_options_set_auto_bind_uniforms(` | 191 |  |
| `static extern void shaderc_compile_options_set_forced_version_profile(` | 195 |  |
| `static extern void shaderc_compile_options_set_source_language(` | 199 |  |
| `const int SourceLanguageGlsl = 0` | 203 |  |
| `const int SourceLanguageHlsl = 1` | 204 |  |
| `const int KindVertex = 0` | 207 |  |
| `const int KindFragment = 1` | 208 |  |
| `const int KindCompute = 2` | 209 |  |
| `const int KindGeometry = 3` | 210 |  |
| `const int KindTessControl = 4` | 211 |  |
| `const int KindTessEvaluation = 5` | 212 |  |
| `const int OptNone = 0` | 215 |  |
| `const int OptSize = 1` | 216 |  |
| `const int OptPerformance = 2` | 217 |  |
| `const int TargetVulkan = 1` | 220 |  |
| `const int TargetOpengl = 0` | 221 |  |
| `const int TargetVulkanVersion11 = 1` | 222 |  |
| `static extern IntPtr shaderc_compile_into_spv(` | 225 |  |
| `static extern void shaderc_result_release(IntPtr result)` | 231 |  |
| `static extern byte* shaderc_result_get_bytes(IntPtr result)` | 234 |  |
| `static extern UIntPtr shaderc_result_get_length(IntPtr result)` | 237 |  |
| `static extern int shaderc_result_get_compilation_status(IntPtr result)` | 240 |  |
| `static extern byte* shaderc_result_get_error_message(IntPtr result)` | 243 |  |
| `static extern int shaderc_get_spv_version()` | 246 |  |

#### `YamaEngine.Vulkan.ShadercCompiler`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:256`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / shaderc 编译器封装。一个进程一个实例，复用 compiler handle。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShadercCompiler(ShaderOptimizationLevel optLevel = ShaderOptimizationLevel.Performance)` | 263 |  |
| `ShaderCompileResult Compile(string source, ShaderStageExt stage,` | 283 | summary>编译 GLSL 到 SPIR-V。</summary> |
| `ShaderCompileResult CompileHlsl(string source, ShaderStageExt stage,` | 289 | summary>编译 HLSL 到 SPIR-V (glslang HLSL 前端; 不支持 wave intrinsics / mesh shader 等 SM6.6 专有特性)。</summary> |
| `void Dispose()` | 381 |  |

#### `YamaEngine.Vulkan.SpirvDiskCache`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:401`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / SPIR-V 磁盘缓存。源码 hash 相同就直接读缓存，避免重复编译。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SpirvDiskCache(string cacheDir)` | 406 |  |
| `bool TryLoad(string sourceHash, ShaderStageExt stage, out byte[] spv)` | 414 | summary>尝试从缓存读。</summary> |
| `void Save(string sourceHash, ShaderStageExt stage, byte[] spv)` | 428 | summary>写入缓存。</summary> |
| `void Clear()` | 442 | summary>清空缓存。</summary> |
| `long GetCacheSize()` | 456 | summary>缓存大小。</summary> |

#### `YamaEngine.Vulkan.ShaderModuleManager`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:477`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>ShaderModule 缓存。相同 SPIR-V 只创建一次 module。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderModuleManager(Vk vk, Device device)` | 485 |  |
| `ShaderModule GetOrCreate(byte[] spirv, string debugName = null)` | 491 |  |
| `void DestroyByHash(ulong hash)` | 520 |  |
| `int Count` | 533 |  |
| `void Dispose()` | 553 |  |

#### `YamaEngine.Vulkan.SpirvReflector`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:573`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 简化版 SPIR-V 反射。真实工程应该用 SPIRV-Reflect 库。 / 这里只解析 SPIR-V header + OpEntryPoint 找出 stage，descriptor 信息得用专门的反射库。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ShaderReflectionInfo Reflect(byte[] spirv, ShaderStageExt stage)` | 576 | summary>从 SPIR-V 字节码解析基本信息。</summary> |
| `static List<DescriptorBindingInfo> ParseBindingsFromGlsl(string source, ShaderStageExt stage)` | 608 | summary>从 GLSL 源码粗略提取 binding (调试用)。</summary> |

#### `YamaEngine.Vulkan.ShaderFileWatcher`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:683`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / Shader 文件监视。源码改了之后触发重新编译。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<string> OnShaderChanged` | 690 |  |
| `void Watch(string path)` | 692 |  |
| `void Dispose()` | 739 |  |

#### `YamaEngine.Vulkan.VulkanShaderManager`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:757`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / Shader 管理器主入口。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderModuleManager ModuleManager` | 770 |  |
| `ShaderFileWatcher FileWatcher` | 771 |  |
| `ref ShaderManagerStats Stats` | 772 |  |
| `VulkanShaderManager(Vk vk, Device device, string cacheDir,` | 774 |  |
| `ShaderModule CompileFromFile(string path, ShaderStageExt stage,` | 789 | summary>编译并创建 ShaderModule。</summary> |
| `ShaderModule CompileFromSource(string source, string virtualPath,` | 800 | summary>从源码编译并创建 ShaderModule。</summary> |
| `ShaderModule CreateFromSpirv(byte[] spirv, string debugName = null)` | 855 | summary>直接从 SPIR-V 创建 module。</summary> |
| `ShaderModule GetModule(string path)` | 862 | summary>获取某个 path 的 module (已编译过的)。</summary> |
| `ShaderReflectionInfo Reflect(string path)` | 871 | summary>反射 shader 信息。</summary> |
| `void Invalidate(string path)` | 881 | summary>失效某个 shader (强制重编译)。</summary> |
| `void InvalidateAll()` | 891 | summary>失效所有 shader。</summary> |
| `ShaderManagerStats GetStats()` | 901 | summary>获取统计。</summary> |
| `void Dispose()` | 935 |  |

#### `YamaEngine.Vulkan.ShaderProgram`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:948`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>Shader program。把多个 stage 的 module 组合起来。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 955 |  |
| `IReadOnlyList<PipelineShaderStageCreateInfo> Stages` | 956 |  |
| `IReadOnlyList<ShaderModule> Modules` | 957 |  |
| `ShaderProgram(VulkanShaderManager mgr, string name)` | 959 |  |
| `unsafe ShaderProgram AddStage(string path, ShaderStageExt stage, string entry = "main")` | 965 |  |
| `unsafe ShaderProgram AddStageFromSource(string source, string virtualPath,` | 979 |  |
| `void Dispose()` | 1005 |  |

#### `YamaEngine.Vulkan.GlslIncludeProcessor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:1021`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / GLSL include 解析。shaderc 默认不处理 #include，需要 callback。 / 这里做预处理：递归把 include 展开成内联。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GlslIncludeProcessor(string includeDir)` | 1026 |  |
| `string Process(string source, string basePath = null)` | 1032 | summary>预处理 GLSL 源码，展开 #include。</summary> |

#### `YamaEngine.Vulkan.ShaderMacros`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:1095`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>Shader 宏定义。编译时注入 #define。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderMacros Define(string name, string value = "1")` | 1099 |  |
| `ShaderMacros DefineInt(string name, int value)` | 1105 |  |
| `ShaderMacros DefineFloat(string name, float value)` | 1111 |  |
| `string GenerateDefines()` | 1118 | summary>生成 #define 注入到 shader 顶部。</summary> |
| `void Clear()` | 1128 |  |
| `int Count` | 1129 |  |

#### `YamaEngine.Vulkan.ShaderManagerVersion`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:1136`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Version = "1.0.0"` | 1138 |  |
| `const string Description = "YamaEngine Vulkan Shader Manager (shaderc + SPIR-V cache + reflection)"` | 1139 |  |

#### `YamaEngine.Vulkan.ShaderManagerTestStub`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanShaderManager.cs:1167`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool TestSpirvMagic(byte[] spirv)` | 1169 |  |
| `static string TestHash(string s)` | 1175 |  |
| `static ShaderStageExt TestGuessStage(string path)` | 1182 |  |

### 源文件 `YamaEngine/Vulkan/VulkanSwapchain.cs`

该文件 688 行；下列 3 个类型声明。
文件级 using（9）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan = Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Extensions.KHR`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.RHI.Vulkan.Win32SurfaceCreateInfoKHR`

- 类别：`internal unsafe struct`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchain.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StructureType SType` | 20 |  |
| `void* PNext` | 21 |  |
| `uint Flags` | 22 |  |
| `IntPtr Hinstance` | 23 |  |
| `IntPtr Hwnd` | 24 |  |

#### `YamaEngine.RHI.Vulkan.SwapchainApi`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchain.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.RHI.Vulkan`
- 源码注释摘要：summary> / swapchain/surface 扩展 API 适配层。 / 将 Silk.NET 的 KhrSurface / KhrSwapchain / KhrWin32Surface 封装为统一入口，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SwapchainApi(VulkanDevice device)` | 46 |  |
| `Result GetPhysicalDeviceSurfaceCapabilitiesKHR(PhysicalDevice physicalDevice, SurfaceKHR surface,` | 59 |  |
| `Result GetPhysicalDeviceSurfaceFormatsKHR(PhysicalDevice physicalDevice, SurfaceKHR surface,` | 68 |  |
| `Result GetPhysicalDeviceSurfacePresentModesKHR(PhysicalDevice physicalDevice, SurfaceKHR surface,` | 72 |  |
| `Result CreateSwapchain(Device device, SwapchainCreateInfoKHR* pCreateInfo, AllocationCallbacks* pAllocator,` | 76 |  |
| `Result GetSwapchainImages(Device device, SwapchainKHR swapchain, uint* pSwapchainImageCount, Image* pSwapchainImages)` | 85 |  |
| `Result AcquireNextImage(Device device, SwapchainKHR swapchain, ulong timeout,` | 88 |  |
| `Result QueuePresent(Queue queue, PresentInfoKHR* pPresentInfo)` | 97 |  |
| `void DestroySwapchain(Device device, SwapchainKHR swapchain, AllocationCallbacks* pAllocator)` | 100 |  |
| `Bool32 GetPhysicalDeviceWin32PresentationSupportKHR(PhysicalDevice physicalDevice, uint queueFamily)` | 103 |  |
| `void DestroySurfaceKHR(Instance instance, SurfaceKHR surface, AllocationCallbacks* pAllocator)` | 106 |  |

#### `YamaEngine.RHI.Vulkan.VulkanSwapChain`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchain.cs:110`
- 继承/泛型尾缀：`: RHISwapChain`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.RHI.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VulkanSwapChain(VulkanDevice device, IntPtr hwnd, RHISwapChainDesc desc)` | 160 |  |
| `uint AcquireNextImage(ulong timeout = ulong.MaxValue)` | 386 |  |
| `void Present(VulkanCommandQueue queue, VulkanCommandList? cmdList = null)` | 400 |  |
| `ImageView GetCurrentImageView()` | 449 |  |
| `Image GetCurrentImage()` | 454 |  |
| `void Resize(uint width, uint height)` | 460 |  |
| `void TransitionToPresentLayout(VulkanCommandList cmdList)` | 506 |  |
| `override int CurrentBackBufferIndex` | 540 | summary>当前后缓冲索引</summary> |
| `override RHITexture GetBackBuffer(int index)` | 546 | summary> |
| `override RHIDescriptorHandle GetBackBufferRTV(int index)` | 579 | summary> |
| `override RHITexture GetCurrentBackBuffer()` | 594 | summary> |
| `override RHIDescriptorHandle GetCurrentBackBufferRTV()` | 602 | summary> |
| `override void Present(bool vsync)` | 610 | summary> |
| `void Present(int vsync)` | 619 | summary> |
| `override void Resize(int width, int height)` | 646 | summary> |
| `override void Dispose()` | 652 |  |

### 源文件 `YamaEngine/Vulkan/VulkanSwapchainManager.cs`

该文件 776 行；下列 13 个类型声明。
文件级 using（10）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan = Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Extensions.KHR`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`

#### `YamaEngine.Vulkan.ColorSpaceExt`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchainManager.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>色彩空间 (HDR 扩展)。</summary>

#### `YamaEngine.Vulkan.PresentModeStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchainManager.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>present mode 选择策略。</summary>

#### `YamaEngine.Vulkan.SwapchainCreateInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchainManager.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>swapchain 创建描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IntPtr SurfaceHandle;  // VkSurfaceKHR` | 69 |  |
| `uint Width` | 70 |  |
| `uint Height` | 71 |  |
| `uint BufferCount;       // 期望的 image 数 (2/3)` | 72 |  |
| `Format ImageFormat` | 73 |  |
| `ColorSpaceExt ColorSpace` | 74 |  |
| `PresentModeStrategy PresentMode` | 75 |  |
| `bool EnableHdr` | 76 |  |
| `bool EnableVrr` | 77 |  |
| `bool EnableHdrMetadata` | 78 |  |
| `SurfaceTransformFlagsKHR PreTransform` | 79 |  |
| `CompositeAlphaFlagsKHR CompositeAlpha` | 80 |  |
| `ImageUsageFlags ImageUsage` | 81 |  |

#### `YamaEngine.Vulkan.SwapchainStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchainManager.cs:85`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>swapchain 统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AcquireCount` | 87 |  |
| `int PresentCount` | 88 |  |
| `int RecreateCount` | 89 |  |
| `int AcquireFailures` | 90 |  |
| `int PresentFailures` | 91 |  |
| `double AverageFrameTimeMs` | 92 |  |
| `ulong CurrentImageIndex` | 93 |  |
| `override string ToString()` | 95 |  |

#### `YamaEngine.Vulkan.SwapchainImage`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchainManager.cs:101`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>swapchain image 信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Image Image` | 103 |  |
| `ImageView View` | 104 |  |
| `uint Index` | 105 |  |
| `bool Acquired` | 106 |  |
| `bool Presented` | 107 |  |

#### `YamaEngine.Vulkan.SwapchainConfigBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchainManager.cs:115`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>swapchain 配置 helper。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SwapchainConfigBuilder WithSurface(IntPtr surface)` | 128 |  |
| `SwapchainConfigBuilder WithSize(uint w, uint h)` | 131 |  |
| `SwapchainConfigBuilder WithBufferCount(uint n)` | 134 |  |
| `SwapchainConfigBuilder WithFormat(Format fmt, ColorSpaceExt cs)` | 137 |  |
| `SwapchainConfigBuilder EnableHdr(bool enable = true)` | 140 |  |
| `SwapchainConfigBuilder EnableVrr(bool enable = true)` | 143 |  |
| `SwapchainConfigBuilder WithPresentMode(PresentModeStrategy mode)` | 146 |  |
| `SwapchainConfigBuilder WithImageUsage(ImageUsageFlags usage)` | 149 |  |
| `SwapchainCreateInfo Build()` | 152 |  |

#### `YamaEngine.Vulkan.HdrMetadata`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchainManager.cs:160`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>HDR 元数据 (BT.2020 / ST.2084)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float RedPrimaryX, RedPrimaryY` | 163 |  |
| `float GreenPrimaryX, GreenPrimaryY` | 164 |  |
| `float BluePrimaryX, BluePrimaryY` | 165 |  |
| `float WhitePointX, WhitePointY` | 166 |  |
| `float MinLuminance;     // nits` | 168 |  |
| `float MaxLuminance;     // nits` | 169 |  |
| `float MaxContentLightLevel;       // MaxCLL` | 170 |  |
| `float MaxFrameAverageLightLevel;  // MaxFALL` | 171 |  |
| `static HdrMetadata DisplayP3` | 173 |  |
| `static HdrMetadata Rec2020Hdr10` | 185 |  |
| `static HdrMetadata Srgb` | 197 |  |

#### `YamaEngine.Vulkan.SurfaceCapabilitiesQuery`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchainManager.cs:213`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>surface 能力查询。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SurfaceCapabilitiesKHR GetCapabilities(SurfaceKHR surface)` | 225 | summary>查询 surface 能力。</summary> |
| `SurfaceFormatKHR[] GetFormats(SurfaceKHR surface)` | 233 | summary>查询支持的格式。</summary> |
| `PresentModeKHR[] GetPresentModes(SurfaceKHR surface)` | 244 | summary>查询支持的 present mode。</summary> |
| `SurfaceFormatKHR SelectFormat(SurfaceFormatKHR[] formats, Format preferred, ColorSpaceExt preferredColorSpace)` | 255 | summary>选择最合适的格式。</summary> |
| `PresentModeKHR SelectPresentMode(PresentModeKHR[] modes, PresentModeStrategy strategy)` | 275 | summary>选择最合适的 present mode。</summary> |
| `uint SelectImageCount(SurfaceCapabilitiesKHR caps, uint desired)` | 298 | summary>选择 buffer count。</summary> |
| `Extent2D SelectExtent(SurfaceCapabilitiesKHR caps, uint width, uint height)` | 307 | summary>选择 extent。</summary> |

#### `YamaEngine.Vulkan.VulkanSwapchainManager`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchainManager.cs:326`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / swapchain 管理器主类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SwapchainKHR Swapchain` | 349 |  |
| `SurfaceKHR Surface` | 350 |  |
| `SwapchainImage[] Images` | 351 |  |
| `uint CurrentImageIndex` | 352 |  |
| `uint ImageCount` | 353 |  |
| `bool NeedsRecreate` | 354 |  |
| `bool IsValid` | 355 |  |
| `ref SwapchainStats Stats` | 356 |  |
| `Format ImageFormat` | 358 |  |
| `ColorSpaceExt ColorSpace` | 359 |  |
| `uint Width` | 360 |  |
| `uint Height` | 361 |  |
| `VulkanSwapchainManager(Vk vk, Instance instance, Device device, PhysicalDevice physicalDevice,` | 363 |  |
| `void Create(SurfaceKHR surface, in SwapchainCreateInfo ci)` | 382 | summary>创建 swapchain。</summary> |
| `Result AcquireNextImage(Semaphore imageAvailable, Fence fence = default,` | 483 | summary>acquire 下一帧 image。</summary> |
| `Result Present(Semaphore renderFinished)` | 511 | summary>present 当前帧。</summary> |
| `void RequestRecreate()` | 559 | summary>标记需要重建 (窗口大小变了)。</summary> |
| `void Recreate(uint newWidth, uint newHeight)` | 565 | summary>重建 swapchain (调用前确保 GPU 完成)。</summary> |
| `void SetHdrMetadata(HdrMetadata metadata)` | 575 | summary>设置 HDR 元数据 (VK_EXT_hdr_metadata)。</summary> |
| `SwapchainImage GetCurrentImage()` | 584 | summary>获取当前帧的 image。</summary> |
| `SwapchainStats GetStats()` | 592 | summary>获取统计。</summary> |
| `void Dispose()` | 594 |  |

#### `YamaEngine.Vulkan.VrrManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchainManager.cs:618`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>可变刷新率 (VRR) 管理。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsVrrEnabled` | 624 |  |
| `float TargetRefreshRate` | 625 |  |
| `VrrManager(VulkanSwapchainManager swapchain)` | 627 |  |
| `bool EnableVrr()` | 633 | summary>启用 VRR。</summary> |
| `void DisableVrr()` | 642 | summary>禁用 VRR。</summary> |
| `void SetTargetRefreshRate(float hz)` | 648 | summary>设置目标刷新率 (VRR 模式下)。</summary> |

#### `YamaEngine.Vulkan.FramePacingController`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchainManager.cs:659`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>帧节奏控制。让帧间隔稳定，避免抖动。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double TargetFrameTimeMs` | 666 |  |
| `float TargetFps` | 672 |  |
| `FramePacingController(VulkanSwapchainManager swapchain)` | 678 |  |
| `void WaitForNextFrame()` | 685 | summary>等待到下一帧时间。</summary> |
| `float GetCurrentFps()` | 703 | summary>获取当前 fps。</summary> |

#### `YamaEngine.Vulkan.SwapchainVersion`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchainManager.cs:715`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Version = "1.0.0"` | 717 |  |
| `const string Description = "YamaEngine Vulkan Swapchain Manager (HDR/VRR/frame pacing)"` | 718 |  |

#### `YamaEngine.Vulkan.SwapchainTestStub`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanSwapchainManager.cs:752`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static uint TestSelectImageCount(uint min, uint max, uint desired)` | 754 |  |
| `static PresentModeKHR TestSelectMode(bool mailbox, bool immediate, bool fifoRelaxed,` | 761 |  |

### 源文件 `YamaEngine/Vulkan/VulkanSyncManager.cs`

该文件 1131 行；下列 18 个类型声明。
文件级 using（9）：`Silk.NET.Vulkan`, `Silk.NET.Vulkan.Buffer = Buffer`, `Silk.NET.Vulkan.Semaphore = Semaphore`, `System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Threading`

#### `YamaEngine.Vulkan.FenceCreateFlagsExt`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:37`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`

#### `YamaEngine.Vulkan.SyncPrimitiveType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>同步原语类型。</summary>

#### `YamaEngine.Vulkan.SyncHandle`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:53`
- 继承/泛型尾缀：`: IEquatable<SyncHandle>`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>同步原语句柄。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly ulong Native` | 55 |  |
| `readonly SyncPrimitiveType Type` | 56 |  |
| `bool IsValid` | 57 |  |
| `bool IsInvalid` | 58 |  |
| `static SyncHandle Null` | 59 |  |
| `SyncHandle(ulong n, SyncPrimitiveType t)` | 61 |  |
| `bool Equals(SyncHandle other)` | 63 |  |
| `override bool Equals(object obj)` | 64 |  |
| `override int GetHashCode()` | 65 |  |
| `static bool operator ==(SyncHandle a, SyncHandle b)` | 66 |  |
| `static bool operator !=(SyncHandle a, SyncHandle b)` | 67 |  |
| `override string ToString()` | 68 |  |

#### `YamaEngine.Vulkan.SyncManagerStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>同步管理统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalFencesCreated` | 74 |  |
| `int TotalSemaphoresCreated` | 75 |  |
| `int ActiveFences` | 76 |  |
| `int ActiveSemaphores` | 77 |  |
| `int FramesInFlight` | 78 |  |
| `long TotalWaits` | 79 |  |
| `long TotalTimeouts` | 80 |  |
| `override string ToString()` | 82 |  |

#### `YamaEngine.Vulkan.FencePool`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:95`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / Fence 池。fence 是一次性使用 (vkQueueSubmit 后等)，但对象本身可以复用 (reset 后再 submit)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalCreated` | 104 |  |
| `int InUseCount` | 105 |  |
| `int FreeCount` | 106 |  |
| `Fence Acquire(bool signaled = false)` | 115 | summary>获取一个 fence (优先复用，没有再创建)。</summary> |
| `Fence[] AcquireMany(int count, bool signaled = false)` | 155 | summary>批量获取。</summary> |
| `void Release(Fence fence)` | 163 | summary>释放一个 fence 回池。</summary> |
| `bool Wait(Fence fence, ulong timeoutNs = 1_000_000_000)` | 176 | summary>等待一个 fence。</summary> |
| `bool WaitAll(Fence[] fences, ulong timeoutNs = 1_000_000_000)` | 186 | summary>等待多个 fence (全部)。</summary> |
| `int WaitAny(Fence[] fences, ulong timeoutNs = 1_000_000_000)` | 196 | summary>等待多个 fence (任一)。</summary> |
| `void Reset(Fence fence)` | 213 | summary>重置 fence。</summary> |
| `void ResetMany(Fence[] fences)` | 220 | summary>批量重置。</summary> |
| `bool IsSignaled(Fence fence)` | 227 | summary>查询 fence 状态。</summary> |
| `void Dispose()` | 232 |  |

#### `YamaEngine.Vulkan.SemaphorePool`

- 类别：`internal unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:252`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / Semaphore 池。binary semaphore 不能查询状态，用完要 release 才能再用。 / timeline semaphore 支持查询/等待指定 value，比 binary 灵活。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool UseTimeline` | 262 |  |
| `int TotalCreated` | 263 |  |
| `int InUseCount` | 264 |  |
| `int FreeCount` | 265 |  |
| `Semaphore Acquire()` | 274 |  |
| `Semaphore[] AcquireMany(int count)` | 314 |  |
| `void Release(Semaphore sem)` | 321 |  |
| `ulong QueryTimelineValue(Semaphore sem)` | 334 | summary>查询 timeline semaphore 的当前 value。</summary> |
| `bool WaitTimeline(Semaphore sem, ulong value, ulong timeoutNs = 1_000_000_000)` | 343 | summary>等待 timeline semaphore 到指定 value。</summary> |
| `void SignalTimeline(Semaphore sem, ulong value)` | 358 | summary>给 timeline semaphore 发信号 (CPU 端)。</summary> |
| `void Dispose()` | 370 |  |

#### `YamaEngine.Vulkan.FrameFenceManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:390`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 帧内 fence 管理。每帧一个 fence，提交后等待"上一帧"的 fence (而不是本帧)。 / 这是 frames-in-flight 的标准做法。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FramesInFlight` | 398 |  |
| `int CurrentFrame` | 399 |  |
| `Fence GetCurrentFence()` | 412 | summary>获取当前帧的 fence。</summary> |
| `bool WaitForCurrentFrame(ulong timeoutNs = 1_000_000_000)` | 415 | summary>等待当前帧的 fence (上一帧的提交完成)。</summary> |
| `bool WaitForAll(ulong timeoutNs = 1_000_000_000)` | 424 | summary>等待所有帧的 fence。</summary> |
| `void OnFrameSubmitted()` | 430 | summary>提交后重置当前帧 fence，准备下一帧。</summary> |
| `bool WaitAndReset(int frameIndex, ulong timeoutNs = 1_000_000_000)` | 436 | summary>等待并重置指定帧。</summary> |

#### `YamaEngine.Vulkan.SwapchainSemaphoreManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:454`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / Swapchain acquire/present 用的信号量配对管理。 / 每次 acquire 一个 image，需要一个 semaphore 标记"image 可用"。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Semaphore GetImageAvailable(int frameIndex)` | 475 |  |
| `Semaphore GetRenderFinished(int frameIndex)` | 476 |  |
| `Semaphore GetCurrentImageAvailable()` | 478 |  |
| `Semaphore GetCurrentRenderFinished()` | 479 |  |
| `void Advance()` | 481 |  |
| `void Dispose()` | 483 |  |

#### `YamaEngine.Vulkan.SubmitInfoBuilder`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:495`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>Submit 信息构建器。简化 vkQueueSubmit 的参数构造。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SubmitInfoBuilder AddWaitSemaphore(Semaphore sem, PipelineStageFlags stage)` | 505 |  |
| `SubmitInfoBuilder AddWaitTimeline(Semaphore sem, PipelineStageFlags stage, ulong value)` | 512 |  |
| `SubmitInfoBuilder AddSignalSemaphore(Semaphore sem)` | 521 |  |
| `SubmitInfoBuilder AddSignalTimeline(Semaphore sem, ulong value)` | 527 |  |
| `SubmitInfoBuilder AddCommandBuffer(CommandBuffer cmd)` | 535 |  |
| `SubmitInfoBuilder AddCommandBuffers(CommandBuffer[] cmds)` | 541 |  |
| `SubmitInfo Build()` | 547 |  |
| `void Clear()` | 564 |  |

#### `YamaEngine.Vulkan.VulkanSyncManager`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:583`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / 同步管理器主入口。一个设备一个实例。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool HasTimelineSemaphore` | 594 |  |
| `ref SyncManagerStats Stats` | 595 |  |
| `VulkanSyncManager(Vk vk, Device device, bool useTimeline = false)` | 597 |  |
| `void InitFramesInFlight(int framesInFlight)` | 607 | summary>初始化帧内同步 (frames in flight)。</summary> |
| `Fence GetCurrentFrameFence()` | 615 | summary>获取当前帧 fence。</summary> |
| `bool WaitForCurrentFrame(ulong timeoutNs = 1_000_000_000)` | 618 | summary>等待当前帧 fence (上一帧完成)。</summary> |
| `bool WaitForAllFrames(ulong timeoutNs = 1_000_000_000)` | 628 | summary>等待所有帧。</summary> |
| `void OnFrameSubmitted()` | 634 | summary>帧提交后调用。</summary> |
| `Semaphore GetImageAvailableSemaphore()` | 641 | summary>获取 swapchain image available semaphore。</summary> |
| `Semaphore GetRenderFinishedSemaphore()` | 645 | summary>获取 swapchain render finished semaphore。</summary> |
| `Semaphore GetImageAvailableSemaphore(int frame)` | 649 | summary>获取 swapchain image available semaphore (指定帧)。</summary> |
| `Semaphore GetRenderFinishedSemaphore(int frame)` | 653 | summary>获取 swapchain render finished semaphore (指定帧)。</summary> |
| `Fence AcquireFence(bool signaled = false)` | 657 | summary>单独获取一个 fence (临时用)。</summary> |
| `void ReleaseFence(Fence fence)` | 665 | summary>释放临时 fence。</summary> |
| `bool WaitFence(Fence fence, ulong timeoutNs = 1_000_000_000)` | 672 | summary>等待单个 fence。</summary> |
| `bool WaitFences(Fence[] fences, ulong timeoutNs = 1_000_000_000)` | 681 | summary>等待多个 fence。</summary> |
| `int WaitAnyFence(Fence[] fences, ulong timeoutNs = 1_000_000_000)` | 690 | summary>等待任一 fence。</summary> |
| `bool IsFenceSignaled(Fence fence)` | 699 | summary>查询 fence 是否 signaled。</summary> |
| `void ResetFence(Fence fence)` | 702 | summary>重置 fence。</summary> |
| `void ResetFences(Fence[] fences)` | 705 | summary>重置多个 fence。</summary> |
| `Semaphore AcquireSemaphore()` | 708 | summary>单独获取一个 semaphore。</summary> |
| `void ReleaseSemaphore(Semaphore sem)` | 716 | summary>释放 semaphore。</summary> |
| `ulong QueryTimelineSemaphore(Semaphore sem)` | 723 | summary>查询 timeline semaphore 当前值。</summary> |
| `bool WaitTimelineSemaphore(Semaphore sem, ulong value, ulong timeoutNs = 1_000_000_000)` | 727 | summary>等待 timeline semaphore 到指定值。</summary> |
| `void SignalTimelineSemaphore(Semaphore sem, ulong value)` | 736 | summary>CPU 端 signal timeline semaphore。</summary> |
| `SubmitInfoBuilder CreateSubmitBuilder()` | 740 | summary>创建 submit info builder。</summary> |
| `SyncManagerStats GetStats()` | 743 | summary>获取统计。</summary> |
| `void Dispose()` | 752 |  |

#### `YamaEngine.Vulkan.BarrierHelper`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:766`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>Barrier 辅助。提供常用的 memory barrier 构造。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static MemoryBarrier HostToDevice()` | 769 | summary>通用 host->device barrier。</summary> |
| `static MemoryBarrier DeviceToHost()` | 778 | summary>通用 device->host barrier。</summary> |
| `static BufferMemoryBarrier VertexBufferRead(Buffer buf, ulong offset, ulong size)` | 787 | summary>顶点缓冲写入->顶点着色器读。</summary> |
| `static ImageMemoryBarrier TextureRead(Image img, ImageSubresourceRange range)` | 801 | summary>贴图写入->shader 读。</summary> |
| `static ImageMemoryBarrier RenderTargetToInput(Image img, ImageSubresourceRange range)` | 816 | summary>渲染目标->shader 读 (input attachment)。</summary> |
| `static ImageMemoryBarrier DepthWriteToRead(Image img, ImageSubresourceRange range)` | 831 | summary>深度写入->深度读。</summary> |
| `static ImageMemoryBarrier UndefinedToColorAttachment(Image img, ImageSubresourceRange range)` | 846 | summary>未定义布局->渲染目标。</summary> |
| `static ImageMemoryBarrier ColorAttachmentToPresent(Image img, ImageSubresourceRange range)` | 861 | summary>渲染目标->present。</summary> |

#### `YamaEngine.Vulkan.VulkanEventManager`

- 类别：`public unsafe class`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:884`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary> / VkEvent 管理。event 介于 fence 和 semaphore 之间，可以 CPU/GPU 双向 set/reset。 / 主要用于 device 端的条件同步。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VulkanEventManager(Vk vk, Device device)` | 892 |  |
| `Event Acquire()` | 898 |  |
| `void Release(Event ev)` | 922 |  |
| `bool IsSet(Event ev)` | 930 |  |
| `void Set(Event ev)` | 932 |  |
| `void Reset(Event ev)` | 933 |  |
| `void Dispose()` | 935 |  |

#### `YamaEngine.Vulkan.SyncStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:952`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>同步策略。</summary>

#### `YamaEngine.Vulkan.SyncConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:965`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>同步配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SyncStrategy Strategy` | 967 |  |
| `int FramesInFlight` | 968 |  |
| `bool UseTimelineSemaphore` | 969 |  |
| `ulong DefaultTimeoutNs` | 970 |  |
| `bool EnableEventSync` | 971 |  |

#### `YamaEngine.Vulkan.SyncMonitor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:978`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<SyncManagerStats> OnStatsUpdated` | 987 |  |
| `SyncMonitor(VulkanSyncManager mgr, TimeSpan? interval = null)` | 989 |  |
| `SyncManagerStats[] GetHistory()` | 1009 |  |
| `void Dispose()` | 1014 |  |

#### `YamaEngine.Vulkan.SyncDebugger`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:1026`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Vulkan`
- 源码注释摘要：summary>同步调试器。检测 fence 泄漏、死锁等。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SyncDebugger(VulkanSyncManager mgr)` | 1033 |  |
| `void TickFrame(long frame)` | 1038 |  |
| `void TrackFenceAcquire(Fence f)` | 1040 |  |
| `void TrackFenceRelease(Fence f)` | 1045 |  |
| `void CheckForLeaks(long maxFrames = 5)` | 1051 | summary>检查是否有 fence 泄漏 (持有时间过长)。</summary> |
| `string Dump()` | 1066 | summary>dump 当前状态。</summary> |

#### `YamaEngine.Vulkan.SyncManagerVersion`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:1079`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Version = "1.0.0"` | 1081 |  |
| `const string Description = "YamaEngine Vulkan Sync Manager (fence/semaphore/event/timeline)"` | 1082 |  |

#### `YamaEngine.Vulkan.SyncManagerTestStub`

- 类别：`public static class`
- 声明位置：`YamaEngine/Vulkan/VulkanSyncManager.cs:1118`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Vulkan`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ulong TestTimeoutMsToNs(ulong ms)` | 1120 |  |
| `static ulong TestTimeoutSecToNs(ulong sec)` | 1121 |  |
| `static bool TestFenceFrameIndex(int current, int fif, int expected)` | 1123 |  |

