# API 参考 · RHI

> 源码目录 `RHI` 下 13 个 C# 文件、214 个类型声明、1596 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 13 |
| 类型声明 | 214 |
| 公开/受保护成员 | 1596 |
| 带 XML/行注释的类型 | 130 |
| 源码行数（含注释与空行） | 11049 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.RHI` — 214 个类型

## 类型与成员

### 源文件 `YamaEngine/RHI/RHIBarrierTracker.cs`

该文件 1617 行；下列 13 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`

#### `YamaEngine.RHI.RHIBarrierTracker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIBarrierTracker.cs:29`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：43
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 屏障跟踪器：记录每个资源的当前 RHIResourceState，自动计算需要的转换屏障。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIResource Resource` | 41 |  |
| `RHIResourceState[] SubresourceStates` | 42 |  |
| `bool IsTexture` | 43 |  |
| `int NumSubresources` | 44 |  |
| `ulong LastUsedFrame` | 45 |  |
| `bool UniformState` | 48 |  |
| `RHIResourceState CommonState` | 49 |  |
| `ResourceStateEntry(RHIResource resource, bool isTexture, int numSubresources)` | 51 |  |
| `void ResetTo(RHIResourceState state)` | 66 |  |
| `bool EnableImplicitPromotion` | 95 | summary>是否启用隐式提升优化</summary> |
| `bool EnableAutoDecay` | 98 | summary>是否启用自动衰减优化</summary> |
| `bool EnableBarrierMerging` | 101 | summary>是否启用屏障合并</summary> |
| `ref readonly BarrierStats Stats` | 110 | summary>屏障统计信息</summary> |
| `ref readonly BarrierStats LastFrameStats` | 113 | summary>上一帧的统计快照</summary> |
| `int TrackedResourceCount` | 116 | summary>当前跟踪的资源数量</summary> |
| `int PendingBarrierCount` | 119 | summary>当前待处理的屏障数量</summary> |
| `RHIBarrierTracker()` | 125 |  |
| `void Dispose()` | 135 |  |
| `void BeginFrame(ulong frameIndex)` | 157 | summary>帧开始，更新帧索引。</summary> |
| `void EndFrame(IRHICommandList cmdList)` | 191 | summary>帧结束，刷新所有待处理屏障。</summary> |
| `void Register(RHIResource resource, RHIResourceState initialState, int numSubresources = 1)` | 213 | summary> |
| `void Unregister(RHIResource resource)` | 235 | summary> |
| `void SetState(RHIResource resource, RHIResourceState state, int numSubresources = 1)` | 245 | summary> |
| `RHIResourceState GetState(RHIResource resource)` | 259 | summary> |
| `RHIResourceState GetSubresourceState(RHIResource resource, int subresource)` | 269 | summary> |
| `void TransitionTo(RHIResource resource, RHIResourceState targetState)` | 287 | summary> |
| `void TransitionTo(RHIResource resource, RHIResourceState targetState,` | 299 | summary> |
| `const int AllSubresources = -1` | 346 | summary>表示全部 subresource 的特殊值</summary> |
| `void UAVBarrier(RHIResource resource)` | 498 | summary> |
| `void AliasingBarrier(RHIResource before, RHIResource after)` | 515 | summary> |
| `void BeginBatch()` | 597 | summary> |
| `void EndBatch(IRHICommandList cmdList)` | 607 | summary> |
| `void Flush(IRHICommandList cmdList)` | 629 | summary> |
| `void PrepareForCopy(IRHICommandList cmdList, RHIResource src, RHIResource dst)` | 736 | summary> |
| `void PrepareForRender(IRHICommandList cmdList, params RHIResource[] renderTargets)` | 747 | summary> |
| `void PrepareForCompute(IRHICommandList cmdList, params RHIResource[] uavs)` | 760 | summary> |
| `void PostRender(IRHICommandList cmdList, RHIResource renderTarget, bool toPresent = false)` | 773 | summary> |
| `void PrepareForRead(IRHICommandList cmdList, params RHIResource[] resources)` | 782 | summary> |
| `void PrepareUAVWrite(IRHICommandList cmdList, params RHIResource[] uavs)` | 796 | summary> |
| `List<ResourceStateInfo> GetAllResourceStates()` | 813 | summary> |
| `bool ValidateState(RHIResource resource, RHIResourceState expected, out string errorMsg)` | 836 | summary> |
| `string GenerateReport()` | 860 | summary> |
| `void ClearAll()` | 898 | summary> |

#### `YamaEngine.RHI.RHIBarrierType`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIBarrierTracker.cs:910`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>屏障类型</summary>

#### `YamaEngine.RHI.RHIBarrier`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIBarrierTracker.cs:918`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>屏障描述</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBarrierType Type` | 920 |  |
| `RHIResource Resource` | 921 |  |
| `RHIResource ResourceBefore; // 仅 Aliasing 用` | 922 |  |
| `RHIResourceState SourceState` | 923 |  |
| `RHIResourceState TargetState` | 924 |  |
| `int Subresource; // -1 = all` | 925 |  |
| `override string ToString()` | 927 |  |

#### `YamaEngine.RHI.BarrierStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIBarrierTracker.cs:940`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>统计信息</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalBarriers` | 942 |  |
| `int TransitionBarriers` | 943 |  |
| `int UAVBarriers` | 944 |  |
| `int AliasingBarriers` | 945 |  |
| `int SkippedByPromotion` | 946 |  |
| `int SkippedByDecay` | 947 |  |
| `int MergedBarriers` | 948 |  |
| `int BatchCount` | 949 |  |
| `int PeakPendingBarriers` | 950 |  |
| `int TrackedResources` | 951 |  |

#### `YamaEngine.RHI.ResourceStateInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIBarrierTracker.cs:955`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>资源状态信息（调试用）</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIResource Resource` | 957 |  |
| `bool IsTexture` | 958 |  |
| `int NumSubresources` | 959 |  |
| `bool UniformState` | 960 |  |
| `RHIResourceState CurrentState` | 961 |  |
| `RHIResourceState[] SubresourceStates` | 962 |  |
| `ulong LastUsedFrame` | 963 |  |
| `void BeginSplitBarrier(RHIResource resource, RHIResourceState targetState)` | 975 | summary> |
| `void EndSplitBarrier(RHIResource resource, RHIResourceState targetState)` | 1004 | summary> |
| `void OnDeviceReset()` | 1030 | summary> |
| `int CleanupIdle(ulong maxIdleFrames = 300)` | 1044 | summary> |

#### `YamaEngine.RHI.BarrierBatchScope`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/RHI/RHIBarrierTracker.cs:1077`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 屏障批处理器：自动管理 BeginBatch/EndBatch 的 scope。 / 用 using 语句确保 EndBatch 一定会被调用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BarrierBatchScope(RHIBarrierTracker tracker, IRHICommandList cmdList)` | 1082 |  |
| `void Dispose()` | 1089 |  |

#### `YamaEngine.RHI.BarrierTrackerExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIBarrierTracker.cs:1098`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / RHIBarrierTracker 的扩展方法。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static BarrierBatchScope CreateBatch(this RHIBarrierTracker tracker, IRHICommandList cmdList)` | 1101 | summary>创建一个 batch scope，用 using 确保自动 EndBatch。</summary> |
| `static void TransitionMultiple(this RHIBarrierTracker tracker,` | 1107 | summary>批量转换多个资源到各自的目标状态。</summary> |
| `static void SetupRenderTarget(this RHIBarrierTracker tracker,` | 1119 | summary>设置渲染目标前的完整屏障序列。</summary> |
| `static void FinishRenderTarget(this RHIBarrierTracker tracker,` | 1138 | summary>完成渲染后把渲染目标转回可读状态。</summary> |

#### `YamaEngine.RHI.BarrierValidator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIBarrierTracker.cs:1168`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 屏障验证器：在 Debug 构建中验证资源状态转换的合法性。 / 检测常见的错误如：从 RenderTarget 直接转到 DepthWrite 等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 1176 | summary>是否启用验证</summary> |
| `IReadOnlyList<string> Warnings` | 1183 | summary>警告列表</summary> |
| `IReadOnlyList<string> Errors` | 1186 | summary>错误列表</summary> |
| `BarrierValidator(RHIBarrierTracker tracker)` | 1188 |  |
| `bool Validate(in RHIBarrierTracker.RHIBarrier barrier)` | 1194 | summary>验证一个屏障是否合法。</summary> |
| `void Clear()` | 1260 | summary>清空所有验证记录。</summary> |
| `string GetReport()` | 1267 | summary>获取验证报告。</summary> |

#### `YamaEngine.RHI.BarrierHistoryLogger`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIBarrierTracker.cs:1298`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 屏障历史记录器：环形缓冲区记录最近的屏障操作。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Capacity` | 1308 | summary>记录容量</summary> |
| `int Count` | 1311 | summary>当前记录数</summary> |
| `BarrierHistoryLogger(int capacity = 1024)` | 1313 |  |
| `void Log(in RHIBarrierTracker.RHIBarrier barrier, ulong frame)` | 1323 | summary>记录一个屏障。</summary> |
| `List<(RHIBarrierTracker.RHIBarrier barrier, ulong frame)> GetRecent(int n)` | 1335 | summary>获取最近的 N 条记录。</summary> |
| `List<(RHIBarrierTracker.RHIBarrier barrier, ulong frame)> GetByResource(RHIResource resource, int maxResults = 100)` | 1352 | summary>按资源过滤历史记录。</summary> |
| `void Clear()` | 1372 | summary>清空历史。</summary> |
| `string GenerateReport(int maxEntries = 50)` | 1382 | summary>生成历史报告。</summary> |

#### `YamaEngine.RHI.BarrierOptimizationAnalyzer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIBarrierTracker.cs:1406`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 屏障优化分析器：分析屏障使用模式，提供优化建议。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<OptimizationSuggestion> Suggestions` | 1413 | summary>优化建议列表</summary> |
| `BarrierOptimizationAnalyzer(RHIBarrierTracker tracker, BarrierHistoryLogger history)` | 1415 |  |
| `void Analyze()` | 1422 | summary>执行分析。</summary> |
| `string GenerateReport()` | 1540 | summary>生成分析报告。</summary> |

#### `YamaEngine.RHI.OptimizationSuggestion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIBarrierTracker.cs:1568`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>优化建议</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SuggestionSeverity Severity` | 1570 |  |
| `string Category` | 1571 |  |
| `string Message` | 1572 |  |
| `override string ToString()` | 1574 |  |

#### `YamaEngine.RHI.SuggestionSeverity`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIBarrierTracker.cs:1578`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>建议严重程度</summary>

#### `YamaEngine.RHI.IRHICommandList`

- 类别：`public partial interface`
- 声明位置：`YamaEngine/RHI/RHIBarrierTracker.cs:1592`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>命令列表接口</summary>

### 源文件 `YamaEngine/RHI/RHICopyEngine.cs`

该文件 1266 行；下列 11 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Text`

#### `YamaEngine.RHI.RHICopyEngine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHICopyEngine.cs:31`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：44
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 高效拷贝引擎：管理资源上传、拷贝和批量传输。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const ulong DefaultUploadBufferSize = 256 * 1024 * 1024` | 38 | summary>默认上传堆大小 (256MB)</summary> |
| `const ulong MaxSingleAllocation = 16 * 1024 * 1024` | 41 | summary>最大单次分配大小 (16MB)</summary> |
| `const ulong BufferAlignment = 256` | 44 | summary>对齐要求</summary> |
| `const ulong TextureAlignment = 512` | 45 |  |
| `bool UseCopyQueue` | 62 | summary>是否使用专用的 copy queue</summary> |
| `bool AutoBarriers` | 65 | summary>是否自动插入屏障</summary> |
| `bool BatchMode` | 68 | summary>是否批处理操作</summary> |
| `ref readonly CopyStats Stats` | 71 | summary>统计信息</summary> |
| `ref readonly CopyStats LastFrameStats` | 74 | summary>上一帧统计</summary> |
| `RHICopyEngine(RHIDevice device, RHIBarrierTracker barrierTracker = null,` | 80 |  |
| `void Dispose()` | 96 |  |
| `void BeginFrame(ulong frameIndex)` | 119 | summary>帧开始。</summary> |
| `void EndFrame()` | 132 | summary>帧结束，执行所有 pending 的拷贝操作。</summary> |
| `void UploadToBuffer(RHIResource dstBuffer, ulong dstOffset,` | 154 | summary> |
| `void UploadToBuffer<T>(RHIResource dstBuffer, ulong dstOffset,` | 207 | summary> |
| `void UploadToBuffer<T>(RHIResource dstBuffer, ulong dstOffset, in T data) where T : struct` | 218 | summary> |
| `void CopyBufferToBuffer(RHIResource srcBuffer, ulong srcOffset,` | 230 | summary> |
| `void CopyBuffer(RHIResource srcBuffer, RHIResource dstBuffer)` | 274 | summary> |
| `void UploadToTexture(RHIResource dstTexture, int dstMip, int dstArraySlice,` | 289 | summary> |
| `void UploadTextureFull(RHIResource dstTexture,` | 365 | summary> |
| `void CopyTextureToTexture(RHIResource srcTexture, int srcMip, int srcArray,` | 400 | summary> |
| `void CopyTextureToBuffer(RHIResource srcTexture, int srcMip, int srcArray,` | 447 | summary> |
| `void BatchUploadBuffers(params (RHIResource buffer, ulong offset, byte[] data)[] uploads)` | 493 | summary> |
| `void BatchCopyBuffers(params (RHIResource src, RHIResource dst, ulong size)[] copies)` | 504 | summary> |
| `void Flush()` | 515 | summary> |
| `static ulong AlignUp(ulong value, ulong alignment)` | 651 |  |
| `static int AlignUp(int value, int alignment)` | 658 |  |
| `static ulong CalculateTextureUploadSize(int width, int height, RHIFormat format,` | 666 | summary> |
| `string GenerateReport()` | 677 | summary> |
| `CopyOpType Type` | 730 |  |
| `RHIResource SrcResource` | 731 |  |
| `RHIResource DstResource` | 732 |  |
| `RHIResource UploadBuffer` | 733 |  |
| `ulong SrcOffset` | 734 |  |
| `ulong DstOffset` | 735 |  |
| `ulong UploadOffset` | 736 |  |
| `ulong Size` | 737 |  |
| `int SrcMip, SrcArraySlice` | 738 |  |
| `int DstMip, DstArraySlice` | 739 |  |
| `int Width, Height` | 740 |  |
| `RHIFormat Format` | 741 |  |
| `int RowPitch` | 742 |  |
| `int SlicePitch` | 743 |  |
| `int SrcArray` | 746 | summary>源数组切片（与 <see cref="SrcArraySlice"/> 等价，供回读路径使用）。</summary> |

#### `YamaEngine.RHI.TextureCopyFootprint`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICopyEngine.cs:750`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>纹理拷贝 footprint</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong Offset` | 752 |  |
| `ulong RowPitch` | 753 |  |
| `int Width` | 754 |  |
| `int Height` | 755 |  |
| `int Depth` | 756 |  |
| `RHIFormat Format` | 757 |  |
| `static implicit operator RHICopyEngineUtil.TextureCopyFootprint(TextureCopyFootprint f)` | 760 | summary>映射到 <see cref="RHICopyEngineUtil.TextureCopyFootprint"/>（两者字段一致）。</summary> |

#### `YamaEngine.RHI.UploadRingBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHICopyEngine.cs:774`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 上传环形缓冲区：管理上传堆的内存分配。 / 使用环形缓冲区避免频繁分配释放上传 buffer。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong BufferSize` | 796 | summary>缓冲区大小</summary> |
| `ulong CurrentUsage` | 799 | summary>当前使用量</summary> |
| `ulong PeakUsage` | 802 | summary>峰值使用量</summary> |
| `int AllocationCount` | 805 | summary>分配次数</summary> |
| `RHIResource Buffer` | 808 | summary>上传 buffer</summary> |
| `UploadRingBuffer(RHIDevice device, ulong size)` | 810 |  |
| `UploadAllocation Allocate(ulong size, ulong alignment = 256)` | 830 | summary> |
| `void BeginFrame(ulong frame)` | 893 | summary>帧开始。</summary> |
| `void EndFrame()` | 899 | summary>帧结束，回收旧帧的内存。</summary> |
| `string GetStatus()` | 941 | summary>获取状态字符串。</summary> |
| `void Dispose()` | 950 |  |

#### `YamaEngine.RHI.UploadAllocation`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICopyEngine.cs:958`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>上传内存分配</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIResource Buffer` | 960 |  |
| `ulong Offset` | 961 |  |
| `ulong Size` | 962 |  |
| `ulong Frame` | 963 |  |
| `IntPtr CpuAddress` | 964 |  |
| `unsafe Span<byte> Span` | 967 | summary>获取可写的 Span</summary> |
| `void Dispose()` | 977 |  |

#### `YamaEngine.RHI.CopyCommandListPool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHICopyEngine.cs:991`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / Copy 命令列表池：复用命令列表减少创建开销。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalCreated` | 1000 | summary>总创建数</summary> |
| `int PoolSize` | 1003 | summary>当前池大小</summary> |
| `int PeakPoolSize` | 1006 | summary>峰值池大小</summary> |
| `CopyCommandListPool(RHIDevice device)` | 1008 |  |
| `CopyCommandList Acquire()` | 1014 | summary>从池中获取一个命令列表。</summary> |
| `void Return(CopyCommandList cmdList)` | 1028 | summary>归还命令列表到池中。</summary> |
| `void Dispose()` | 1039 |  |

#### `YamaEngine.RHI.CopyCommandList`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHICopyEngine.cs:1053`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>Copy 命令列表封装</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IRHICommandList Inner` | 1060 |  |
| `bool IsOpen` | 1061 |  |
| `CopyCommandList(RHIDevice device)` | 1063 |  |
| `void Open()` | 1069 |  |
| `void Close()` | 1076 |  |
| `void Execute()` | 1083 |  |
| `void CopyBufferRegion(RHIResource src, ulong srcOffset,` | 1088 |  |
| `void CopyBufferToTexture(RHIResource srcBuffer, RHICopyEngineUtil.TextureCopyFootprint footprint,` | 1094 |  |
| `void CopyTextureToTexture(RHIResource src, int srcMip, int srcArray,` | 1102 |  |
| `void CopyTextureToBuffer(RHIResource src, int srcMip, int srcArray,` | 1109 |  |
| `void Dispose()` | 1117 |  |

#### `YamaEngine.RHI.CopyStats`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHICopyEngine.cs:1130`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>拷贝统计</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BufferUploadCount` | 1132 |  |
| `int TextureUploadCount` | 1133 |  |
| `int BufferToBufferCount` | 1134 |  |
| `int TextureToTextureCount` | 1135 |  |
| `int TextureToBufferCount` | 1136 |  |
| `int TotalCopyCommands` | 1137 |  |
| `int BatchCount` | 1138 |  |
| `int PeakPendingOps` | 1139 |  |
| `ulong TotalBytesUploaded` | 1140 |  |
| `ulong TotalBytesCopied` | 1141 |  |
| `void Reset()` | 1143 |  |
| `void Copy(CopyStats other)` | 1157 |  |
| `override string ToString()` | 1171 |  |

#### `YamaEngine.RHI.CopyEngineExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHICopyEngine.cs:1186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / RHICopyEngine 的扩展方法。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void UploadVertexBuffer<T>(this RHICopyEngine engine, RHIResource buffer,` | 1189 | summary>上传顶点缓冲。</summary> |
| `static void UploadIndexBuffer(this RHICopyEngine engine, RHIResource buffer,` | 1196 | summary>上传索引缓冲。</summary> |
| `static void UploadConstantBuffer<T>(this RHICopyEngine engine, RHIResource buffer,` | 1203 | summary>上传常量缓冲数据。</summary> |

#### `YamaEngine.RHI.RHICopyEngineInternal`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHICopyEngine.cs:1213`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / RHICopyEngine 内部的格式化辅助（被 UploadRingBuffer 使用）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string FormatBytesInternal(ulong bytes)` | 1215 |  |

#### `YamaEngine.RHI.RHICopyEngineUtil`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHICopyEngine.cs:1221`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / RHICopyEngine 的静态辅助方法。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string FormatBytesStatic(ulong bytes)` | 1223 |  |
| `static string FormatBytes(ulong bytes)` | 1231 |  |
| `static string FormatBytesInternal(ulong bytes)` | 1234 | summary>内部使用的字节格式化（与 <see cref="FormatBytes"/> 等价）。</summary> |
| `static ulong AlignUp(ulong value, ulong alignment)` | 1237 |  |
| `static int AlignUp(int value, int alignment)` | 1243 |  |
| `static ulong CalculateTextureUploadSize(int width, int height, RHIFormat format,` | 1248 |  |

#### `YamaEngine.RHI.TextureCopyFootprint`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICopyEngine.cs:1256`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong Offset` | 1258 |  |
| `ulong RowPitch` | 1259 |  |
| `int Width` | 1260 |  |
| `int Height` | 1261 |  |
| `int Depth` | 1262 |  |
| `RHIFormat Format` | 1263 |  |

### 源文件 `YamaEngine/RHI/RHICore.cs`

该文件 1123 行；下列 71 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.RHI.RHIFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIFormatUtils`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHICore.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int BytesPerPixel(RHIFormat fmt)` | 48 |  |
| `static bool IsDepthFormat(RHIFormat fmt)` | 73 |  |
| `static bool IsCompressed(RHIFormat fmt)` | 77 |  |
| `static bool IsSRGB(RHIFormat fmt)` | 80 |  |

#### `YamaEngine.RHI.RHIBlend`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:86`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIBlendOp`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:95`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIColorWriteMask`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:99`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIComparison`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:109`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIStencilOp`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:111`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHICullMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIFillMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:115`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIPrimitiveTopology`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:117`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIShaderStage`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:126`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIShaderModel`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:134`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIResourceHeapType`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:153`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIComparisonFunc`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:158`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>Alias for RHIComparison (D3D12 compatibility)</summary>

#### `YamaEngine.RHI.RHIPrimitiveTopologyType`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:161`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>Primitive topology type for pipeline state</summary>

#### `YamaEngine.RHI.RHIBorderColor`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:164`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>Border color for samplers</summary>

#### `YamaEngine.RHI.RHIResourceState`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:166`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIDescriptorHeapType`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:196`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIQueueType`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:198`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIFilter`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:200`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHITextureAddressMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:212`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIResourceDimension`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:214`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHITextureType`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:217`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>纹理类型（高层创建纹理时使用，语义对应 <see cref="RHIResourceDimension"/>）。</summary>

#### `YamaEngine.RHI.RHIPipelineType`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:231`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIRootSignatureFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:235`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIInputClassification`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:251`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>Input classification for vertex layout (D3D12 compatibility)</summary>

#### `YamaEngine.RHI.RHIDepthWriteMask`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:254`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>Depth write mask (D3D12 compatibility)</summary>

#### `YamaEngine.RHI.RHIBlendDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:261`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool AlphaToCoverageEnable` | 263 |  |
| `bool IndependentBlendEnable` | 264 |  |
| `RHIRenderTargetBlend[] RenderTargets` | 265 |  |
| `static RHIBlendDesc Default` | 267 |  |
| `static RHIBlendDesc AdditiveBlend` | 274 |  |
| `static RHIBlendDesc AlphaBlend` | 291 |  |

#### `YamaEngine.RHI.RHIRenderTargetBlend`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:310`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool BlendEnable` | 312 |  |
| `bool LogicOpEnable` | 313 |  |
| `RHIBlend SrcBlend` | 314 |  |
| `RHIBlend DestBlend` | 315 |  |
| `RHIBlendOp BlendOp` | 316 |  |
| `RHIBlend SrcBlendAlpha` | 317 |  |
| `RHIBlend DestBlendAlpha` | 318 |  |
| `RHIBlendOp BlendOpAlpha` | 319 |  |
| `byte RenderTargetWriteMask` | 320 |  |
| `static RHIRenderTargetBlend Disabled` | 322 |  |
| `static RHIRenderTargetBlend Opaque` | 334 |  |

#### `YamaEngine.RHI.RHIDepthStencilDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:338`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool DepthEnable` | 340 |  |
| `bool DepthWriteEnable` | 341 |  |
| `RHIComparison DepthFunc` | 342 |  |
| `bool StencilEnable` | 343 |  |
| `byte StencilReadMask` | 344 |  |
| `byte StencilWriteMask` | 345 |  |
| `RHIDepthStencilOp FrontFace` | 346 |  |
| `RHIDepthStencilOp BackFace` | 347 |  |
| `static RHIDepthDesc Default` | 349 |  |
| `static RHIDepthDesc None` | 361 |  |
| `static RHIDepthDesc DepthRead` | 369 |  |
| `static RHIDepthDesc DepthWrite` | 377 |  |

#### `YamaEngine.RHI.RHIDepthStencilOp`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:387`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIStencilOp StencilFailOp` | 389 |  |
| `RHIStencilOp StencilDepthFailOp` | 390 |  |
| `RHIStencilOp StencilPassOp` | 391 |  |
| `RHIComparison StencilFunc` | 392 |  |
| `static RHIDepthStencilOp Default` | 394 |  |

#### `YamaEngine.RHI.RHIDepthDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:404`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool DepthEnable` | 406 |  |
| `bool DepthWriteEnable` | 407 |  |
| `RHIComparison DepthFunc` | 408 |  |
| `bool StencilEnable` | 409 |  |
| `byte StencilReadMask` | 410 |  |
| `byte StencilWriteMask` | 411 |  |
| `RHIDepthStencilOp FrontFace` | 412 |  |
| `RHIDepthStencilOp BackFace` | 413 |  |
| `static RHIDepthDesc Default` | 415 |  |
| `static RHIDepthDesc None` | 422 |  |
| `static RHIDepthDesc DepthRead` | 423 |  |
| `static RHIDepthDesc DepthWrite` | 424 |  |

#### `YamaEngine.RHI.RHIRasterizerDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:428`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIFillMode FillMode` | 430 |  |
| `RHICullMode CullMode` | 431 |  |
| `bool FrontCounterClockwise` | 432 |  |
| `int DepthBias` | 433 |  |
| `float DepthBiasClamp` | 434 |  |
| `float SlopeScaledDepthBias` | 435 |  |
| `bool DepthClipEnable` | 436 |  |
| `bool MultisampleEnable` | 437 |  |
| `bool AntialiasedLineEnable` | 438 |  |
| `bool ConservativeRaster` | 439 |  |
| `static RHIRasterizerDesc Default` | 441 |  |
| `static RHIRasterizerDesc NoCull` | 450 |  |
| `static RHIRasterizerDesc Wireframe` | 456 |  |
| `static RHIRasterizerDesc Shadow` | 462 |  |

#### `YamaEngine.RHI.RHISamplerDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:472`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIFilter Filter` | 474 |  |
| `RHITextureAddressMode AddressU` | 475 |  |
| `RHITextureAddressMode AddressV` | 476 |  |
| `RHITextureAddressMode AddressW` | 477 |  |
| `float MipLODBias` | 478 |  |
| `int MaxAnisotropy` | 479 |  |
| `RHIComparison ComparisonFunc` | 480 |  |
| `Vector4 BorderColor` | 481 |  |
| `float MinLOD` | 482 |  |
| `float MaxLOD` | 483 |  |
| `bool ShadowComparison` | 486 | summary>是否为阴影比较采样器（高层便捷标志。配合 ComparisonFunc 使用）。</summary> |
| `uint ShaderRegister` | 489 |  |
| `uint RegisterSpace` | 490 |  |
| `RHIShaderVisibility ShaderVisibility` | 491 |  |
| `float MinLod` | 494 |  |
| `float MaxLod` | 495 |  |
| `RHICompareFunction CompareFunction` | 496 |  |
| `string? Name` | 501 |  |
| `static readonly RHISamplerDesc LinearClamp = new()` | 503 |  |
| `static RHISamplerDesc LinearWrap` | 511 |  |
| `static RHISamplerDesc AnisotropicWrap` | 519 |  |
| `static RHISamplerDesc PointClamp` | 527 |  |
| `static RHISamplerDesc ShadowSampler` | 535 |  |

#### `YamaEngine.RHI.RHIBufferDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:552`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong SizeInBytes` | 554 |  |
| `RHIFormat Format` | 555 |  |
| `RHIResourceHeapType HeapType` | 556 |  |
| `RHIBufferFlags Flags` | 557 |  |
| `ulong Stride` | 558 |  |
| `ulong Size` | 561 |  |
| `RHIBufferUsage Usage` | 566 |  |
| `RHICpuAccess CpuAccess` | 571 |  |
| `string? Name` | 572 |  |
| `string? DebugName` | 575 |  |
| `RHIBindFlags BindFlags` | 576 |  |
| `ulong StructureByteStride` | 577 |  |
| `bool IsConstantBuffer` | 579 |  |
| `bool IsStructured` | 580 |  |
| `bool IsIndexBuffer` | 581 |  |
| `bool IsVertexBuffer` | 582 |  |
| `bool IsUnorderedAccess` | 583 |  |
| `bool IsIndirectArgs` | 584 |  |

#### `YamaEngine.RHI.RHIBufferFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:588`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHITextureDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:607`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIResourceDimension Dimension` | 609 |  |
| `RHIFormat Format` | 610 |  |
| `int Width` | 611 |  |
| `int Height` | 612 |  |
| `int DepthOrArraySize` | 613 |  |
| `int MipLevels` | 614 |  |
| `int SampleCount` | 615 |  |
| `int SampleQuality` | 616 |  |
| `RHITextureFlags Flags` | 617 |  |
| `RHIClearValue? OptimizedClearValue` | 618 |  |
| `RHITextureType Type` | 621 |  |
| `int Depth` | 626 |  |
| `int ArraySize` | 631 |  |
| `RHITextureUsage Usage` | 636 |  |
| `string? Name` | 641 |  |
| `string? DebugName` | 644 |  |
| `RHIBindFlags BindFlags` | 645 |  |
| `uint MiscFlags` | 646 |  |

#### `YamaEngine.RHI.RHITextureFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:650`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIClearValue`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:670`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIFormat Format` | 672 |  |
| `Vector4 Color` | 673 |  |
| `float Depth` | 674 |  |
| `byte Stencil` | 675 |  |

#### `YamaEngine.RHI.RHIClearValueHelper`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHICore.cs:678`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHIClearValue Color(RHIFormat fmt, Vector4 color)` | 680 |  |
| `static RHIClearValue Depth(float depth = 1.0f, byte stencil = 0, RHIFormat fmt = RHIFormat.D32_Float)` | 681 |  |

#### `YamaEngine.RHI.RHIViewport`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:690`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TopLeftX` | 692 |  |
| `float TopLeftY` | 693 |  |
| `float Width` | 694 |  |
| `float Height` | 695 |  |
| `float MinDepth` | 696 |  |
| `float MaxDepth` | 697 |  |
| `float X` | 699 |  |
| `float Y` | 700 |  |
| `RHIViewport(float w, float h) : this(0, 0, w, h, 0, 1)` | 702 |  |
| `RHIViewport(float x, float y, float w, float h) : this(x, y, w, h, 0, 1)` | 703 |  |
| `RHIViewport(float x, float y, float w, float h, float minZ, float maxZ)` | 704 |  |

#### `YamaEngine.RHI.RHIScissorRect`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:709`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Left` | 711 |  |
| `int Top` | 712 |  |
| `int Right` | 713 |  |
| `int Bottom` | 714 |  |
| `RHIScissorRect(int l, int t, int r, int b)` | 716 |  |
| `int Width` | 717 |  |
| `int Height` | 718 |  |

#### `YamaEngine.RHI.RHIRect`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:723`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Left` | 725 |  |
| `int Top` | 726 |  |
| `int Right` | 727 |  |
| `int Bottom` | 728 |  |
| `RHIRect(int l, int t, int r, int b)` | 730 |  |
| `int X` | 733 |  |
| `int Y` | 734 |  |
| `int Width` | 735 |  |
| `int Height` | 736 |  |

#### `YamaEngine.RHI.RHIShaderBytecode`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:743`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `byte[] Bytecode` | 745 |  |
| `string EntryPoint` | 746 |  |
| `RHIShaderStage Stage` | 747 |  |
| `string Name` | 748 |  |
| `RHIShaderBytecode(byte[] bytecode, string entryPoint, RHIShaderStage stage, string name = "")` | 750 |  |
| `bool IsValid` | 753 |  |

#### `YamaEngine.RHI.RHIInputElement`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:761`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SemanticName` | 763 |  |
| `int SemanticIndex` | 764 |  |
| `RHIFormat Format` | 765 |  |
| `int InputSlot` | 766 |  |
| `int AlignedByteOffset` | 767 |  |
| `bool IsPerVertex` | 768 |  |
| `int InstanceDataStepRate` | 769 |  |
| `RHIInputElement(string semantic, RHIFormat format, int slot = 0, int offset = -1)` | 771 |  |
| `RHIInputElement(string semantic, int semanticIndex, RHIFormat format,` | 778 |  |

#### `YamaEngine.RHI.RHIGraphicsPipelineDesc`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHICore.cs:791`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：47
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 793 |  |
| `RHIShaderBytecode? VS, PS, GS, HS, DS, MS, AS, CS` | 794 |  |
| `RHIShader? VertexShader` | 796 |  |
| `RHIShader? PixelShader` | 797 |  |
| `RHIInputElement[] InputLayout = Array.Empty<RHIInputElement>()` | 798 |  |
| `RHIPrimitiveTopology PrimitiveTopology = RHIPrimitiveTopology.TriangleList` | 799 |  |
| `RHIBlendDesc BlendState = RHIBlendDesc.Default` | 800 |  |
| `RHIDepthDesc DepthStencilState = RHIDepthDesc.Default` | 801 |  |
| `RHIRasterizerDesc RasterizerState = RHIRasterizerDesc.Default` | 802 |  |
| `RHIFormat[] RTVFormats =` | 803 |  |
| `RHIFormat DSVFormat = RHIFormat.Unknown` | 804 |  |
| `int SampleCount = 1` | 805 |  |
| `int SampleMask = unchecked((int)0xFFFFFFFF)` | 806 |  |
| `int PatchControlPointCount` | 807 |  |
| `RHISamplerDesc[] StaticSamplers = Array.Empty<RHISamplerDesc>()` | 808 |  |
| `RHIRenderPass? RenderPass` | 810 | summary>关联的渲染通道（可选；为 null 时由管线内部推导）。</summary> |
| `RHIRootSignature? RootSignature` | 812 | summary>关联的根签名（可选；为 null 时通过命令列表单独设置）</summary> |
| `RHIPipelineType Type` | 813 |  |
| `RHIFormat[] RenderTargetFormats` | 816 |  |
| `RHIFormat DepthStencilFormat` | 821 |  |
| `RHIShader? AmplificationShader` | 827 | summary>着色器级放大阶段（Mesh pipeline）。</summary> |
| `RHIShader? GeometryShader` | 833 |  |
| `RHIShader? HullShader` | 834 |  |
| `RHIShader? DomainShader` | 835 |  |
| `RHIShader? MeshShader` | 836 |  |
| `RHIInputElement[] InputElements` | 838 | summary>输入布局（与 InputLayout 等价）。</summary> |
| `RHIPrimitiveTopology Topology` | 844 | summary>图元拓扑（与 PrimitiveTopology 等价）。</summary> |
| `RHIFillMode FillMode` | 850 | summary>填充模式（便捷访问 RasterizerState）。</summary> |
| `RHICullMode CullMode` | 856 | summary>剔除模式（便捷访问 RasterizerState）。</summary> |
| `int DepthBias` | 862 | summary>光栅化深度偏移（便捷访问 RasterizerState）。</summary> |
| `float DepthBiasClamp` | 868 | summary>光栅化深度偏移钳制（便捷访问 RasterizerState）。</summary> |
| `bool AlphaToCoverageEnable` | 875 |  |
| `bool IndependentBlendEnable` | 876 |  |
| `RHIRenderTargetBlend[] RenderTargetBlends = Array.Empty<RHIRenderTargetBlend>()` | 877 |  |
| `bool DepthEnable = true` | 878 |  |
| `bool DepthWriteEnable = true` | 879 |  |
| `RHICompareFunction DepthFunc = RHICompareFunction.Less` | 880 |  |
| `bool StencilEnable` | 881 |  |
| `RHIStencilOpDesc FrontFace` | 882 |  |
| `RHIStencilOpDesc BackFace = new()` | 883 |  |
| `bool FrontCounterClockwise = true` | 884 |  |
| `bool ConservativeRaster` | 885 |  |
| `float SlopeScaledDepthBias` | 886 |  |
| `bool DepthClipEnable = true` | 887 |  |
| `bool MultisampleEnable` | 888 |  |
| `bool AntialiasedLineEnable` | 889 |  |
| `int NumRenderTargets` | 890 |  |

#### `YamaEngine.RHI.RHIComputePipelineDesc`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHICore.cs:893`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 895 |  |
| `RHIShaderBytecode? CS` | 896 |  |
| `RHIShader? ComputeShader` | 898 |  |
| `RHIRootSignature? RootSignature` | 900 | summary>关联的根签名（可选；为 null 时通过命令列表单独设置）</summary> |

#### `YamaEngine.RHI.RHIMeshPipelineDesc`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHICore.cs:903`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 905 |  |
| `RHIShaderBytecode? MS, PS, AS` | 906 |  |
| `RHIBlendDesc BlendState = RHIBlendDesc.Default` | 907 |  |
| `RHIDepthDesc DepthStencilState = RHIDepthDesc.Default` | 908 |  |
| `RHIRasterizerDesc RasterizerState = RHIRasterizerDesc.Default` | 909 |  |
| `RHIFormat[] RTVFormats =` | 910 |  |
| `RHIFormat DSVFormat = RHIFormat.Unknown` | 911 |  |
| `int SampleCount = 1` | 912 |  |
| `RHIRootSignature? RootSignature` | 914 | summary>关联的根签名（可选；为 null 时通过命令列表单独设置）</summary> |

#### `YamaEngine.RHI.RHIResourceBarrier`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:921`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIResource Resource` | 923 |  |
| `RHIResourceState StateBefore` | 924 |  |
| `RHIResourceState StateAfter` | 925 |  |
| `uint Subresource; // 0xFFFFFFFF = all` | 926 |  |
| `RHIResourceBarrier(RHIResource res, RHIResourceState before, RHIResourceState after, uint sub = 0xFFFFFFFF)` | 928 |  |

#### `YamaEngine.RHI.RHICBVDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:936`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong BufferLocation` | 938 |  |
| `uint SizeInBytes` | 939 |  |
| `ulong BufferOffset` | 942 | summary>兼容别名（高层代码以 <c>BufferOffset</c> 访问）。</summary> |

#### `YamaEngine.RHI.RHISRVDimension`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:949`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHISRVDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:953`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIFormat Format` | 955 |  |
| `RHIResourceDimension Dimension` | 956 |  |
| `RHISRVDimension ViewDimension` | 957 |  |
| `uint FirstElement` | 958 |  |
| `uint NumElements` | 959 |  |
| `uint First2DArraySlice` | 960 |  |
| `uint ArraySize` | 961 |  |
| `uint MostDetailedMip` | 962 |  |
| `uint MipLevels` | 963 |  |
| `uint PlaneSlice` | 964 |  |
| `float ResourceMinLODClamp` | 965 |  |

#### `YamaEngine.RHI.RHIUAVDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:968`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIFormat Format` | 970 |  |
| `RHIResourceDimension Dimension` | 971 |  |
| `uint FirstElement` | 972 |  |
| `uint NumElements` | 973 |  |
| `uint MipSlice` | 974 |  |
| `uint FirstArraySlice` | 975 |  |
| `uint ArraySize` | 976 |  |
| `uint PlaneSlice` | 977 |  |

#### `YamaEngine.RHI.RHIRootParameterType`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:984`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIShaderVisibility`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:986`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIRootParameter`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:988`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIRootParameterType ParameterType` | 990 |  |
| `RHIShaderVisibility ShaderVisibility` | 991 |  |
| `RHIRootDescriptorTable? DescriptorTable` | 992 |  |
| `RHIRootConstants? Constants` | 993 |  |
| `RHIRootDescriptor? Descriptor` | 994 |  |

#### `YamaEngine.RHI.RHIRootDescriptorTable`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:997`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIRootDescriptorRange[] Ranges` | 999 |  |

#### `YamaEngine.RHI.RHIRootDescriptorRange`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:1002`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDescriptorRangeType RangeType` | 1004 |  |
| `int NumDescriptors` | 1005 |  |
| `uint BaseShaderRegister` | 1006 |  |
| `uint RegisterSpace` | 1007 |  |
| `int OffsetInDescriptorsFromTableStart` | 1008 |  |

#### `YamaEngine.RHI.RHIDescriptorRangeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:1011`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIRootConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:1013`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Num32BitValues` | 1015 |  |
| `uint ShaderRegister` | 1016 |  |
| `uint RegisterSpace` | 1017 |  |

#### `YamaEngine.RHI.RHIRootDescriptor`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:1020`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint ShaderRegister` | 1022 |  |
| `uint RegisterSpace` | 1023 |  |

#### `YamaEngine.RHI.RHIRootSignatureDesc`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHICore.cs:1026`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIRootParameter[] Parameters = Array.Empty<RHIRootParameter>()` | 1028 |  |
| `RHISamplerDesc[] StaticSamplers = Array.Empty<RHISamplerDesc>()` | 1029 |  |
| `bool AllowInputAssembler` | 1030 |  |
| `bool AllowResourceOverride` | 1031 |  |
| `RHIRootSignatureFlags Flags = RHIRootSignatureFlags.None` | 1033 | summary>根签名标志（D3D12 兼容；AllowInputAssembler 为 true 时自动包含 IA 标志）</summary> |
| `RHIRootDescriptorRange[]? ConstantBuffers` | 1036 | summary>常量缓冲绑定参数（兼容旧命名）。</summary> |
| `RHIRootDescriptorRange[]? ShaderResources` | 1038 |  |
| `int SRVCount` | 1039 |  |
| `int SamplerCount` | 1040 |  |
| `RHIRootDescriptorRange[]? UnorderedAccessViews` | 1041 |  |

#### `YamaEngine.RHI.RHIFenceFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:1048`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHISwapEffect`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:1054`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHISwapChainDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:1056`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 1058 |  |
| `int Height` | 1059 |  |
| `RHIFormat Format` | 1060 |  |
| `int BufferCount` | 1061 |  |
| `bool Windowed` | 1062 |  |
| `RHISwapEffect SwapEffect` | 1063 |  |
| `int SampleCount` | 1064 |  |
| `IntPtr OutputWindow; // HWND` | 1065 |  |
| `bool VSync; // 垂直同步开关` | 1066 |  |

#### `YamaEngine.RHI.RHIShader`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHICore.cs:1074`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>着色器对象（由 RHIShaderBytecode 或源码编译得到）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1076 |  |
| `RHIShaderBytecode Bytecode` | 1077 |  |
| `RHIShaderStage Stage` | 1078 |  |
| `ulong Id` | 1081 | summary>着色器唯一标识（用于管线缓存哈希）。</summary> |

#### `YamaEngine.RHI.RHIPipeline`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHICore.cs:1085`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>管线对象（图形/计算/网格管线）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1087 |  |
| `RHIPipelineType Type` | 1088 |  |
| `void Dispose()` | 1089 |  |

#### `YamaEngine.RHI.RHISampler`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHICore.cs:1093`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>采样器对象。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1095 |  |
| `RHISamplerDesc Desc` | 1096 |  |
| `void Dispose()` | 1097 |  |

#### `YamaEngine.RHI.RHIStencilOpDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHICore.cs:1101`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>模板操作描述（兼容 RHIDepthStencilOp）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIStencilOp StencilFailOp` | 1103 |  |
| `RHIStencilOp StencilDepthFailOp` | 1104 |  |
| `RHIStencilOp StencilPassOp` | 1105 |  |
| `RHIComparisonFunc StencilFunc` | 1106 |  |

#### `YamaEngine.RHI.RHICpuAccess`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:1111`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHICompareFunction`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHICore.cs:1119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>比较函数（兼容 RHIComparisonFunc）。</summary>

### 源文件 `YamaEngine/RHI/RHIDescriptorAllocator.cs`

该文件 457 行；下列 10 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`

#### `YamaEngine.RHI.RHIDescriptorType`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIDescriptorAllocator.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>描述符类型。</summary>

#### `YamaEngine.RHI.RHIDescriptorHandle`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIDescriptorAllocator.cs:42`
- 继承/泛型尾缀：`: IEquatable<RHIDescriptorHandle>`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>描述符表句柄。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly ulong Native` | 44 |  |
| `readonly RHIDescriptorType Type` | 45 |  |
| `ulong CpuHandle` | 49 | summary>CPU 句柄（HOST_VISIBLE 描述符地址/编码值）。</summary> |
| `ulong GpuHandle` | 51 | summary>GPU 句柄（DEVICE 描述符地址/编码值）。</summary> |
| `int Index` | 53 | summary>描述符索引（-1 表示无效）。</summary> |
| `bool IsValid` | 55 |  |
| `bool IsInvalid` | 56 |  |
| `static RHIDescriptorHandle Null` | 57 |  |
| `RHIDescriptorHandle(ulong n, RHIDescriptorType t)` | 59 |  |
| `bool Equals(RHIDescriptorHandle other)` | 66 |  |
| `override bool Equals(object obj)` | 67 |  |
| `override int GetHashCode()` | 68 |  |
| `static bool operator ==(RHIDescriptorHandle a, RHIDescriptorHandle b)` | 69 |  |
| `static bool operator !=(RHIDescriptorHandle a, RHIDescriptorHandle b)` | 70 |  |

#### `YamaEngine.RHI.RHIDescriptorTable`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/RHI/RHIDescriptorAllocator.cs:74`
- 继承/泛型尾缀：`: IEquatable<RHIDescriptorTable>`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>描述符表 (一组连续的描述符)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly ulong StartHandle` | 76 |  |
| `readonly uint Count` | 77 |  |
| `readonly RHIDescriptorType Type` | 78 |  |
| `bool IsValid` | 79 |  |
| `static RHIDescriptorTable Null` | 80 |  |
| `RHIDescriptorTable(ulong start, uint count, RHIDescriptorType type)` | 82 |  |
| `bool Equals(RHIDescriptorTable other)` | 85 |  |
| `override bool Equals(object obj)` | 86 |  |
| `override int GetHashCode()` | 87 |  |

#### `YamaEngine.RHI.DescriptorAllocatorStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIDescriptorAllocator.cs:91`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>描述符分配统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalAllocated` | 93 |  |
| `int TotalFreed` | 94 |  |
| `int CurrentInUse` | 95 |  |
| `int PoolCount` | 96 |  |
| `Dictionary<RHIDescriptorType, int> CountByType` | 97 |  |
| `override string ToString()` | 99 |  |

#### `YamaEngine.RHI.DescriptorHeap`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/RHI/RHIDescriptorAllocator.cs:117`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 描述符堆。一块连续的描述符内存，按类型分区。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDescriptorType Type` | 127 |  |
| `uint Capacity` | 128 |  |
| `int UsedCount` | 129 |  |
| `int FreeCount` | 130 |  |
| `RHIDescriptorHandle Allocate()` | 139 |  |
| `RHIDescriptorTable AllocateRange(uint count)` | 156 |  |
| `void Free(RHIDescriptorHandle handle)` | 170 |  |

#### `YamaEngine.RHI.RHIDescriptorAllocator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIDescriptorAllocator.cs:191`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 描述符分配器主类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ref DescriptorAllocatorStats Stats` | 199 |  |
| `RHIDescriptorAllocator()` | 201 |  |
| `RHIDescriptorHandle Allocate(RHIDescriptorType type)` | 219 | summary>分配单个描述符。</summary> |
| `RHIDescriptorTable AllocateRange(RHIDescriptorType type, uint count)` | 237 | summary>分配描述符表 (连续多个)。</summary> |
| `void Free(RHIDescriptorHandle handle)` | 253 | summary>释放描述符。</summary> |
| `DescriptorAllocatorStats GetStats()` | 304 | summary>获取统计。</summary> |
| `void Dispose()` | 306 |  |

#### `YamaEngine.RHI.RHIDescriptorWriter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIDescriptorAllocator.cs:321`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>描述符写入器。构建描述符绑定信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDescriptorWriter BindConstantBuffer(uint slot, RHIBuffer buffer,` | 325 |  |
| `RHIDescriptorWriter BindShaderResource(uint slot, RHITexture texture,` | 339 |  |
| `RHIDescriptorWriter BindUnorderedAccess(uint slot, RHITexture texture)` | 352 |  |
| `RHIDescriptorWriter BindUnorderedAccess(uint slot, RHIBuffer buffer,` | 363 |  |
| `RHIDescriptorWriter BindSampler(uint slot, RHISampler sampler)` | 377 |  |
| `IReadOnlyList<RHIDescriptorBinding> Build()` | 388 |  |
| `void Clear()` | 390 |  |

#### `YamaEngine.RHI.RHIDescriptorBinding`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIDescriptorAllocator.cs:394`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>单个描述符绑定。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Slot` | 396 |  |
| `RHIDescriptorType Type` | 397 |  |
| `RHIBuffer Buffer` | 398 |  |
| `RHITexture Texture` | 399 |  |
| `RHISampler Sampler` | 400 |  |
| `ulong Offset` | 401 |  |
| `ulong Size` | 402 |  |

#### `YamaEngine.RHI.RHIFrameDescriptorAllocator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIDescriptorAllocator.cs:413`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 每帧描述符分配器。一帧用完自动 reset。 / 适合那种只在一帧内有效的临时描述符。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIFrameDescriptorAllocator(int framesInFlight = 2)` | 419 |  |
| `RHIDescriptorHandle Allocate(RHIDescriptorType type)` | 427 |  |
| `RHIDescriptorTable AllocateRange(RHIDescriptorType type, uint count)` | 430 |  |
| `void OnFrameEnd()` | 433 |  |
| `void Dispose()` | 440 |  |

#### `YamaEngine.RHI.RHIDescriptorAllocatorVersion`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIDescriptorAllocator.cs:450`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Version = "1.0.0"` | 452 |  |
| `const string Description = "YamaEngine RHI Descriptor Allocator (backend-agnostic)"` | 453 |  |

### 源文件 `YamaEngine/RHI/RHIDevice.cs`

该文件 795 行；下列 14 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.RHI.RHIResource`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/RHI/RHIDevice.cs:11`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `virtual ulong GpuVirtualAddress` | 13 |  |
| `virtual RHIBufferDesc? BufferDesc` | 14 |  |
| `virtual RHITextureDesc? TextureDesc` | 15 |  |
| `abstract RHIResourceState CurrentState` | 16 |  |
| `abstract string Name` | 17 |  |
| `abstract ulong AllocatedBytes` | 18 |  |
| `virtual ulong Size` | 19 |  |
| `abstract void Dispose()` | 20 |  |

#### `YamaEngine.RHI.RHIBuffer`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/RHI/RHIDevice.cs:23`
- 继承/泛型尾缀：`: RHIResource`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override ulong Size` | 25 |  |
| `virtual uint Stride` | 26 |  |
| `virtual RHIBufferDesc? Desc` | 28 | summary>描述符别名（兼容 <c>RHIDeviceExtensions</c> 中的 <c>Desc</c> 访问）。</summary> |

#### `YamaEngine.RHI.RHITexture`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/RHI/RHIDevice.cs:31`
- 继承/泛型尾缀：`: RHIResource`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `virtual int Width` | 33 |  |
| `virtual int Height` | 34 |  |
| `virtual int Depth` | 35 |  |
| `virtual int ArraySize` | 36 |  |
| `virtual RHIFormat Format` | 37 |  |
| `virtual int MipLevels` | 38 |  |
| `virtual int SampleCount` | 39 |  |
| `virtual string DebugName` | 42 | summary>调试名称。</summary> |

#### `YamaEngine.RHI.RHIDescriptorHeap`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/RHI/RHIDevice.cs:50`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `virtual RHIDescriptorHeapType Type` | 52 |  |
| `virtual int Capacity` | 53 |  |
| `virtual uint DescriptorSize` | 54 |  |
| `virtual int AllocatedCount` | 55 |  |
| `virtual bool ShaderVisible` | 56 |  |
| `virtual string Name` | 57 |  |
| `RHIDescriptorHandle StartHandle` | 58 |  |
| `abstract RHIDescriptorHandle Allocate()` | 60 |  |
| `abstract void Free(RHIDescriptorHandle handle)` | 61 |  |
| `abstract void Dispose()` | 62 |  |

#### `YamaEngine.RHI.RHIRootSignature`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/RHI/RHIDevice.cs:69`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `virtual int NumParameters` | 71 |  |
| `abstract string Name` | 72 |  |
| `abstract void Dispose()` | 73 |  |

#### `YamaEngine.RHI.RHIPipelineState`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/RHI/RHIDevice.cs:80`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract string Name` | 82 |  |
| `abstract RHIPipelineType PipelineType` | 83 |  |
| `abstract void Dispose()` | 84 |  |

#### `YamaEngine.RHI.RHIFence`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/RHI/RHIDevice.cs:91`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `virtual string Name` | 93 |  |
| `abstract ulong CompletedValue` | 94 |  |
| `abstract void Signal(ulong value)` | 95 |  |
| `virtual bool SetEventOnCompletion(ulong value, IntPtr waitEvent)` | 96 |  |
| `abstract void Wait(ulong value, uint timeoutMs = uint.MaxValue)` | 97 |  |
| `abstract void Dispose()` | 98 |  |

#### `YamaEngine.RHI.RHISwapChain`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/RHI/RHIDevice.cs:105`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `virtual int Width` | 107 |  |
| `virtual int Height` | 108 |  |
| `virtual RHIFormat Format` | 109 |  |
| `virtual int BufferCount` | 110 |  |
| `abstract int CurrentBackBufferIndex` | 111 |  |
| `virtual string Name` | 112 |  |
| `abstract RHITexture GetBackBuffer(int index)` | 114 |  |
| `abstract RHIDescriptorHandle GetBackBufferRTV(int index)` | 115 |  |
| `abstract RHITexture GetCurrentBackBuffer()` | 116 |  |
| `abstract RHIDescriptorHandle GetCurrentBackBufferRTV()` | 117 |  |
| `abstract void Present(bool vsync)` | 118 |  |
| `abstract void Resize(int newWidth, int newHeight)` | 119 |  |
| `abstract void Dispose()` | 120 |  |

#### `YamaEngine.RHI.RHICommandQueue`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/RHI/RHIDevice.cs:127`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `virtual RHIQueueType QueueType` | 129 |  |
| `virtual string Name` | 130 |  |
| `abstract void ExecuteCommandLists(params RHICommandList[] commandLists)` | 131 |  |
| `abstract void Signal(RHIFence fence, ulong value)` | 132 |  |
| `abstract void Wait(RHIFence fence, ulong value)` | 133 |  |
| `abstract void Flush()` | 134 |  |
| `abstract void Dispose()` | 135 |  |

#### `YamaEngine.RHI.RHICommandList`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/RHI/RHIDevice.cs:142`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：131
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract string Name` | 144 |  |
| `virtual RHIQueueType QueueType` | 145 |  |
| `virtual void Open()` | 148 |  |
| `abstract void Reset(RHIPipelineState? initialState = null)` | 149 |  |
| `abstract void Close()` | 150 |  |
| `abstract void ResourceBarrier(RHIResource resource, RHIResourceState stateBefore, RHIResourceState stateAfter, uint subresource = 0xFFFFFFFF)` | 153 |  |
| `abstract void UAVBarrier(RHIResource? resource)` | 154 |  |
| `abstract void CopyBufferRegion(RHIBuffer dst, ulong dstOffset, RHIBuffer src, ulong srcOffset, ulong numBytes)` | 157 |  |
| `abstract void CopyResource(RHIResource dst, RHIResource src)` | 158 |  |
| `abstract void CopyTextureRegion(RHITexture dst, uint dstSubresource, uint dstX, uint dstY, uint dstZ,` | 159 |  |
| `virtual void UpdateSubresources<T>(RHIResource dst, int subresource, T[] data) where T : struct` | 163 |  |
| `abstract void ClearRenderTargetView(RHIDescriptorHandle rtvHandle, in Vector4 clearColor)` | 170 |  |
| `abstract void ClearDepthStencilView(RHIDescriptorHandle dsvHandle, bool clearDepth, bool clearStencil, float depth, byte stencil)` | 171 |  |
| `abstract void OMSetRenderTargets(RHIDescriptorHandle[] rtvHandles, RHIDescriptorHandle? dsvHandle)` | 174 |  |
| `abstract void RSSetViewport(float x, float y, float width, float height, float minDepth, float maxDepth)` | 175 |  |
| `abstract void RSSetViewports(RHIViewport[] viewports)` | 176 |  |
| `abstract void RSSetScissorRect(int left, int top, int right, int bottom)` | 177 |  |
| `abstract void RSSetScissorRects(RHIRect[] rects)` | 178 |  |
| `abstract void SetPipelineState(RHIPipelineState pso)` | 181 |  |
| `abstract void SetGraphicsRootSignature(RHIRootSignature rootSig)` | 182 |  |
| `abstract void SetComputeRootSignature(RHIRootSignature rootSig)` | 183 |  |
| `abstract void SetGraphicsRootDescriptorTable(uint rootParameterIndex, RHIDescriptorHandle handle)` | 184 |  |
| `abstract void SetComputeRootDescriptorTable(uint rootParameterIndex, RHIDescriptorHandle handle)` | 185 |  |
| `abstract void SetGraphicsRootConstantBufferView(uint rootParameterIndex, RHIBuffer buffer)` | 186 |  |
| `abstract void SetComputeRootConstantBufferView(uint rootParameterIndex, RHIBuffer buffer)` | 187 |  |
| `abstract void SetGraphicsRootShaderResourceView(uint rootParameterIndex, RHIBuffer buffer)` | 188 |  |
| `abstract void SetGraphicsRootUnorderedAccessView(uint rootParameterIndex, RHIBuffer buffer)` | 189 |  |
| `virtual void SetComputeRootShaderResourceView(uint rootParameterIndex, RHIBuffer buffer)` | 190 |  |
| `virtual void SetRenderTargets(RHITexture[] renderTargets, RHITexture? depthStencil = null)` | 193 |  |
| `virtual void SetRenderTarget(RHITexture? target, RHITexture? depthStencil = null)` | 194 |  |
| `virtual void ClearRenderTarget(RHITexture target, Vector4 color)` | 196 |  |
| `virtual void ClearDepthStencil(RHITexture target, float depth = 1.0f, byte stencil = 0)` | 197 |  |
| `virtual void SetVertexBuffer(uint slot, RHIBuffer buffer, uint stride, ulong offset = 0)` | 198 |  |
| `virtual void SetIndexBuffer(RHIBuffer buffer, RHIFormat format, ulong offset = 0)` | 199 |  |
| `virtual void SetConstantBuffer(RHIBuffer buffer, uint slot, ulong offset = 0, uint size = 0)` | 200 |  |
| `virtual void SetShaderResource(RHIBuffer buffer, uint slot)` | 201 |  |
| `virtual void SetShaderResource(RHITexture texture, uint slot)` | 202 |  |
| `virtual void SetShaderResourceView(RHIBuffer buffer, uint slot)` | 203 |  |
| `virtual void SetShaderResourceView(RHITexture texture, uint slot)` | 204 |  |
| `virtual void SetUnorderedAccessView(RHIBuffer buffer, uint slot)` | 205 |  |
| `virtual void SetUnorderedAccessView(RHITexture texture, uint slot)` | 206 |  |
| `virtual void SetShaderResourceView(ShaderStage stage, int slot, RHITexture texture)` | 208 |  |
| `virtual void SetShaderResourceView(ShaderStage stage, int slot, RHIBuffer buffer)` | 210 |  |
| `virtual void SetUnorderedAccessView(ShaderStage stage, int slot, RHITexture texture)` | 212 |  |
| `virtual void SetUnorderedAccessView(ShaderStage stage, int slot, RHIBuffer buffer)` | 214 |  |
| `virtual void BeginDebugEvent(string name, uint p0 = 0, uint p1 = 0, uint p2 = 0, uint p3 = 0)` | 216 |  |
| `virtual void EndDebugEvent()` | 217 |  |
| `virtual void SetSampler(uint slot, RHISamplerDesc desc)` | 218 |  |
| `virtual void Draw(uint vertexCount, uint instanceCount = 1)` | 219 |  |
| `virtual void DrawIndexed(uint indexCount, uint instanceCount = 1, uint indexOffset = 0, int baseVertex = 0)` | 220 |  |
| `virtual void DrawIndexed(int indexCount, int instanceCount, int startIndex, int baseVertex, int startInstance)` | 222 |  |
| `virtual void SetComputeRootUnorderedAccessView(uint rootParameterIndex, RHIBuffer buffer)` | 224 |  |
| `virtual void SetDepthStencilView(RHIDescriptorHandle dsv)` | 228 | summary>绑定深度模板视图。</summary> |
| `virtual void Execute()` | 230 | summary>提交并执行当前命令列表的一组命令。</summary> |
| `virtual void ReadTexture(RHITexture texture, RHIBuffer readBackBuffer, int offset)` | 232 | summary>读取纹理到回读缓冲（调试用，可能造成 GPU stall）。</summary> |
| `virtual void GenerateMips(RHITexture texture)` | 234 | summary>为纹理生成 mip 链。</summary> |
| `virtual void SetGraphicsPipeline(RHIPipelineState pso)` | 238 | summary>绑定图形管线。</summary> |
| `virtual void SetTexture(uint slot, RHITexture texture)` | 240 | summary>绑定纹理到指定槽位。</summary> |
| `virtual void ClearUAVUint(RHIBuffer buffer, uint value)` | 242 | summary>用 uint 值清除 UAV 缓冲。</summary> |
| `virtual void SetGraphicsRootConstantBuffer(uint rootParameterIndex, RHIBuffer buffer)` | 244 | summary>绑定图形根常量缓冲。</summary> |
| `virtual void SetComputeRootConstantBuffer(uint rootParameterIndex, RHIBuffer buffer)` | 247 | summary>绑定计算根常量缓冲。</summary> |
| `virtual void SetAccelerationStructure(uint rootParameterIndex, object accel)` | 250 | summary>绑定加速结构（光追，object 以兼容多种 AS 描述类型）。</summary> |
| `virtual void ExecuteIndirect(RHIBuffer argsBuffer, ulong argsOffset)` | 252 | summary>间接执行（参数缓冲 + 偏移）。</summary> |
| `abstract unsafe void SetGraphicsRoot32BitConstants<T>(uint rootParameterIndex, uint num32BitValues, in T data, uint destOffsetIn32BitValues) where T : struct` | 253 |  |
| `abstract unsafe void SetComputeRoot32BitConstants<T>(uint rootParameterIndex, uint num32BitValues, in T data, uint destOffsetIn32BitValues) where T : struct` | 254 |  |
| `virtual void SetGraphicsRoot32BitConstants<T>(uint rootParameterIndex, ref T data, uint destOffsetIn32BitValues = 0) where T : struct` | 256 |  |
| `virtual void SetComputeRoot32BitConstants<T>(uint rootParameterIndex, ref T data, uint destOffsetIn32BitValues = 0) where T : struct` | 258 |  |
| `abstract void IASetPrimitiveTopology(RHIPrimitiveTopology topology)` | 262 |  |
| `abstract void IASetVertexBuffers(uint startSlot, RHIBuffer buffer, ulong offset, uint stride, uint sizeInBytes)` | 263 |  |
| `abstract void IASetIndexBuffer(RHIBuffer buffer, ulong offset, uint sizeInBytes, RHIFormat format)` | 264 |  |
| `abstract void DrawInstanced(uint vertexCountPerInstance, uint instanceCount, uint startVertex, uint startInstance)` | 267 |  |
| `abstract void DrawIndexedInstanced(uint indexCountPerInstance, uint instanceCount, uint startIndex, int baseVertex, uint startInstance)` | 268 |  |
| `abstract void DrawIndexedInstancedIndirect(RHIBuffer argsBuffer, ulong argsOffset)` | 269 |  |
| `abstract void DispatchMesh(uint groupCountX, uint groupCountY, uint groupCountZ)` | 270 |  |
| `virtual void Dispatch(uint groupCountX, uint groupCountY, uint groupCountZ)` | 271 |  |
| `abstract void DispatchIndirect(RHIBuffer argsBuffer, ulong argsOffset)` | 272 |  |
| `abstract void OMSetStencilRef(uint refValue)` | 275 |  |
| `abstract void OMSetBlendFactor(in Vector4 blendFactor)` | 276 |  |
| `void TransitionBarrier(RHIResource res, RHIResourceState before, RHIResourceState after)` | 279 |  |
| `void TransitionTo(RHIResource res, RHIResourceState targetState)` | 282 |  |
| `void SetViewport(float x, float y, float w, float h, float minZ = 0f, float maxZ = 1f)` | 292 |  |
| `void SetViewport(RHIViewport vp)` | 294 |  |
| `void SetViewports(RHIViewport[] vps)` | 295 |  |
| `void SetScissorRect(int left, int top, int right, int bottom)` | 296 |  |
| `void SetScissorRects(RHIRect[] rects)` | 297 |  |
| `virtual void CopyTextureRegion(RHITexture dst, int dstSubresource, int dstX, int dstY, int dstZ,` | 300 |  |
| `virtual void CopyTextureRegion(RHITexture dst, int x, int y, int z,` | 306 | summary>无 dstSubresource 的便捷重载（默认复制到子资源 0；承接 RHIDeviceImmediateExtensions 等 10 参调用）。</summary> |
| `virtual void CopyTextureRegion(RHITexture dst, RHITexture src, int dstX, int dstY, int srcX, int srcY, int w, int h)` | 315 | summary> |
| `virtual void ClearDepthStencilView(RHIDescriptorHandle dsvHandle, float depth, byte stencil)` | 319 |  |
| `virtual void ClearRenderTargetView(RHIDescriptorHandle rtvHandle, Vector4 clearColor)` | 322 |  |
| `virtual void SetGraphicsRootDescriptorTable(int rootParameterIndex, RHIDescriptorHandle handle)` | 325 |  |
| `virtual void SetComputeRootDescriptorTable(int rootParameterIndex, RHIDescriptorHandle handle)` | 327 |  |
| `virtual void SetGraphicsRootConstantBufferView(int rootParameterIndex, RHIBuffer buffer)` | 329 |  |
| `virtual void SetComputeRootConstantBufferView(int rootParameterIndex, RHIBuffer buffer)` | 331 |  |
| `virtual void SetGraphicsRootShaderResourceView(int rootParameterIndex, RHIBuffer buffer)` | 333 |  |
| `virtual void SetGraphicsRootUnorderedAccessView(int rootParameterIndex, RHIBuffer buffer)` | 335 |  |
| `virtual void SetGraphicsRootConstantBufferView(uint rootParameterIndex, ulong gpuAddress)` | 339 |  |
| `virtual void SetComputeRootConstantBufferView(uint rootParameterIndex, ulong gpuAddress)` | 340 |  |
| `virtual void SetGraphicsRootShaderResourceView(uint rootParameterIndex, ulong gpuAddress)` | 341 |  |
| `virtual void SetComputeRootShaderResourceView(uint rootParameterIndex, ulong gpuAddress)` | 342 |  |
| `virtual void SetGraphicsRootUnorderedAccessView(uint rootParameterIndex, ulong gpuAddress)` | 343 |  |
| `virtual void SetComputeRootUnorderedAccessView(uint rootParameterIndex, ulong gpuAddress)` | 344 |  |
| `virtual void IASetVertexBuffers(int startSlot, RHIBuffer buffer, ulong offset, int stride, int sizeInBytes)` | 346 |  |
| `virtual void IASetVertexBuffers(int startSlot, RHIBuffer buffer, int stride)` | 348 |  |
| `virtual void IASetIndexBuffer(RHIBuffer buffer, int sizeInBytes, RHIFormat format)` | 350 |  |
| `virtual void IASetIndexBuffer(RHIBuffer buffer, RHIFormat format)` | 352 |  |
| `virtual void DrawInstanced(int vertexCountPerInstance, int instanceCount, int startVertex, int startInstance)` | 355 |  |
| `virtual void DrawIndexedInstanced(int indexCountPerInstance, int instanceCount, int startIndex, int baseVertex, int startInstance)` | 357 |  |
| `virtual void DrawIndexedInstanced(uint indexCountPerInstance, uint instanceCount, uint startIndex, uint baseVertex, uint startInstance)` | 359 |  |
| `virtual void DispatchMesh(int x, int y, int z)` | 361 |  |
| `virtual void Dispatch(int x, int y, int z)` | 362 |  |
| `virtual void OMSetStencilRef(int refValue)` | 364 |  |
| `void SetScissorRect(RHIScissorRect rect)` | 369 |  |
| `void RSSetScissorRect(RHIScissorRect rect)` | 370 |  |
| `void SetScissorRects(RHIScissorRect[] rects)` | 373 |  |
| `void RSSetScissorRects(RHIScissorRect[] rects)` | 380 |  |
| `virtual void IASetVertexBuffers(int startSlot, RHIBuffer buffer, int stride, ulong offset)` | 389 |  |
| `virtual void IASetIndexBuffer(RHIBuffer buffer, RHIFormat format, ulong offset)` | 393 |  |
| `virtual void ClearDepthStencilView(RHIDescriptorHandle dsvHandle, float depth, byte stencil, int clearFlags)` | 397 |  |
| `virtual void ClearRenderTargetView(RHITexture texture, RHIResourceState state, Vector4 clearColor)` | 401 |  |
| `virtual void ClearDepthStencilView(RHITexture texture, RHIResourceState state, bool clearDepth, float depth)` | 402 |  |
| `virtual void SetGraphicsPipeline(RHIPipeline pipeline)` | 405 |  |
| `virtual void ReadTexture(RHITexture texture, byte[] readBackBuffer, int offset)` | 407 |  |
| `virtual void SetVertexBuffer(uint slot, RHIBuffer buffer, int stride, ulong offset = 0)` | 409 |  |
| `virtual void SetComputeRootShaderResourceView(int rootParameterIndex, RHIBuffer buffer)` | 412 |  |
| `virtual void SetComputeRootShaderResourceView(int rootParameterIndex, ulong gpuAddress)` | 414 |  |
| `virtual void SetComputeRootUnorderedAccessView(int rootParameterIndex, RHIBuffer buffer)` | 416 |  |
| `virtual void SetComputeRootUnorderedAccessView(int rootParameterIndex, ulong gpuAddress)` | 418 |  |
| `virtual void UpdateSubresources(RHIResource dst, RHIResource src, ulong dstOffset, ulong srcOffset, ulong numBytes)` | 422 |  |
| `virtual void UpdateSubresources(RHIResource dst, RHIResource src, ulong dstOffset)` | 426 |  |
| `abstract void Dispose()` | 429 |  |

#### `YamaEngine.RHI.RHIDevice`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/RHI/RHIDevice.cs:436`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：94
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract string AdapterName` | 438 |  |
| `abstract ulong DedicatedVideoMemory` | 439 |  |
| `abstract ulong DedicatedSystemMemory` | 440 |  |
| `abstract ulong SharedSystemMemory` | 441 |  |
| `abstract RHIShaderModel MaxShaderModel` | 442 |  |
| `abstract bool SupportsMeshShaders` | 443 |  |
| `virtual bool SupportsMeshShader` | 445 | summary>是否为支持 Mesh Shader（单数命名别名，等价 <see cref="SupportsMeshShaders"/>）。</summary> |
| `abstract bool SupportsRayTracing` | 446 |  |
| `abstract bool SupportsVariableRateShading` | 447 |  |
| `abstract bool SupportsSamplerFeedback` | 448 |  |
| `abstract string MaxFeatureLevel` | 449 |  |
| `virtual string Name` | 450 |  |
| `virtual ulong TotalVRAM` | 453 | summary>总显存大小（等价 DedicatedVideoMemory 的便捷别名）。</summary> |
| `virtual ulong AvailableVRAM` | 456 | summary>当前可用显存 (字节)。默认实现返回总显存, 具体后端可重写。</summary> |
| `virtual RHIDeviceCapabilities Capabilities` | 459 | summary>设备能力集合。</summary> |
| `abstract RHICommandQueue GetCommandQueue(RHIQueueType type)` | 469 |  |
| `abstract RHIBuffer CreateBuffer(in RHIBufferDesc desc, string name = "")` | 472 |  |
| `abstract RHIBuffer CreateCommittedBuffer(in RHIBufferDesc desc, byte[] initialData, string name = "")` | 473 |  |
| `abstract RHITexture CreateTexture(in RHITextureDesc desc, string name = "")` | 474 |  |
| `virtual RHIBuffer CreateBuffer(byte[] data, RHIBufferUsage usage, string name = "")` | 477 |  |
| `virtual RHIBuffer CreateBuffer(uint[] data, RHIBufferUsage usage, string name = "")` | 490 |  |
| `virtual RHIBuffer CreateBuffer(ulong sizeInBytes, RHIBufferUsage usage, string name = "")` | 504 |  |
| `virtual RHIBuffer CreateBuffer(ulong sizeInBytes, ulong stride, RHIBufferUsage usage, string name = "")` | 508 |  |
| `virtual IntPtr MapBufferRange(RHIBuffer buffer, ulong offset, ulong size, RHIMapMode mode = RHIMapMode.Write)` | 518 |  |
| `virtual void UnmapBufferRange(RHIBuffer buffer)` | 520 |  |
| `virtual void UpdateBufferRange(RHIBuffer buffer, ulong dstOffset, byte[] srcData, int srcOffset, int srcLength)` | 521 |  |
| `virtual RHIBuffer CreateUploadBuffer(ulong sizeInBytes, string name = "")` | 529 |  |
| `abstract void UploadToBuffer<T>(RHIBuffer dest, ReadOnlySpan<T> data, ulong destOffset = 0) where T : struct` | 533 |  |
| `virtual void UploadToBuffer(RHIBuffer dest, byte[] data, ulong destOffset = 0)` | 534 |  |
| `virtual void UploadToTexture(RHITexture dest, ReadOnlySpan<byte> data, int width, int height, int mipIndex = 0, int sliceIndex = 0)` | 536 |  |
| `abstract RHIDescriptorHeap CreateDescriptorHeap(RHIDescriptorHeapType type, int capacity, bool shaderVisible = true)` | 539 |  |
| `abstract RHIDescriptorHandle CreateCBV(RHIBuffer buffer, ulong offset, uint sizeInBytes)` | 542 |  |
| `abstract RHIDescriptorHandle CreateSRV(RHIBuffer buffer, RHIFormat format, bool isStructured, uint firstElement, uint numElements, uint structureStride)` | 543 |  |
| `abstract RHIDescriptorHandle CreateUAV(RHIBuffer buffer, RHIFormat format, bool isStructured,` | 544 |  |
| `abstract RHIDescriptorHandle CreateRTV(RHITexture texture, uint mipSlice = 0, uint arraySlice = 0)` | 546 |  |
| `abstract RHIDescriptorHandle CreateDSV(RHITexture texture, uint mipSlice = 0, uint arraySlice = 0)` | 547 |  |
| `abstract RHIDescriptorHandle CreateSampler(RHISamplerDesc desc)` | 548 |  |
| `virtual RHIDescriptorHandle GetOrCreateSampler(RHISamplerDesc desc)` | 549 |  |
| `virtual RHIDescriptorHandle CreateSRV(RHITexture texture, uint mostDetailedMip = 0, uint mipLevels = 0)` | 552 |  |
| `virtual RHIDescriptorHandle CreateUAV(RHITexture texture, uint mipSlice = 0)` | 554 |  |
| `virtual RHIDescriptorHandle CreateSRV(RHITexture texture, RHISRVDesc desc)` | 558 |  |
| `virtual RHIDescriptorHandle CreateUAV(RHITexture texture, RHIUAVDesc desc)` | 560 |  |
| `virtual RHIDescriptorHandle CreateSRV(RHIBuffer buffer, RHISRVDesc desc)` | 562 |  |
| `virtual RHIDescriptorHandle CreateUAV(RHIBuffer buffer, RHIUAVDesc desc)` | 567 |  |
| `virtual void UploadToBuffer<T>(RHIBuffer dest, Span<T> data, ulong destOffset = 0) where T : struct` | 574 |  |
| `virtual void UploadToBuffer<T>(RHIBuffer dest, T[] data, ulong destOffset = 0) where T : struct` | 576 |  |
| `abstract RHIRootSignature CreateRootSignature(in RHIRootSignatureDesc desc, string name = "")` | 580 |  |
| `abstract RHIPipelineState CreateGraphicsPipelineState(in RHIGraphicsPipelineDesc desc, string name = "")` | 583 |  |
| `abstract RHIPipelineState CreateComputePipelineState(in RHIComputePipelineDesc desc, string name = "")` | 584 |  |
| `abstract RHIPipelineState CreateMeshPipelineState(in RHIMeshPipelineDesc desc, string name = "")` | 585 |  |
| `abstract RHICommandList CreateCommandList(RHIQueueType type, string name = "")` | 588 |  |
| `virtual RHICommandList? ImmediateCommandList` | 593 |  |
| `virtual void SetCurrentCommandList(RHICommandList cmd)` | 594 |  |
| `abstract RHIFence CreateFence(ulong initialValue, string name = "")` | 597 |  |
| `abstract RHISwapChain CreateSwapChain(IntPtr hwnd, int width, int height,` | 600 |  |
| `virtual RHISwapChain CreateSwapChain(IntPtr hwnd, int width, int height,` | 602 |  |
| `abstract RHIShaderBytecode CompileShader(string hlslSource, string entryPoint,` | 607 |  |
| `abstract RHIShaderBytecode CompileShaderFromFile(string filePath, string entryPoint,` | 609 |  |
| `abstract void Dispose()` | 613 |  |
| `void ReleaseAfterFrame(RHIResource resource, RHIFence fence)` | 619 |  |
| `void ProcessDeferredReleases(ulong completedFenceValue)` | 626 |  |
| `virtual RHIFence CreateFence(RHIFenceDesc desc)` | 643 | summary>按描述符创建 Fence（高层便利重载）。</summary> |
| `virtual bool WaitForFence(RHIFence fence, ulong timeoutMs = 1000)` | 647 | summary>等待 Fence 完成。</summary> |
| `virtual void ResetFence(RHIFence fence)` | 655 | summary>重置 Fence 信号值。</summary> |
| `virtual void DestroyResource(RHIResource resource)` | 658 | summary>销毁资源。</summary> |
| `virtual void SetResourceName(RHIResource resource, string name)` | 661 | summary>设置资源调试名。</summary> |
| `virtual RHIDeviceInfo GetDeviceInfo()` | 667 | summary>获取设备信息。</summary> |
| `virtual RHIBackendType GetBackend()` | 680 | summary>获取渲染后端类型。</summary> |
| `virtual int GetMaxTextureSize2D()` | 683 |  |
| `virtual int GetMaxTextureSize3D()` | 684 |  |
| `virtual int GetMaxTextureSizeCube()` | 685 |  |
| `virtual int GetMaxTextureArrayLayers()` | 686 |  |
| `virtual int GetMaxBufferBindings()` | 687 |  |
| `virtual int GetMaxSamplerBindings()` | 688 |  |
| `virtual int GetMaxUAVBindings()` | 689 |  |
| `virtual long GetMaxUniformBufferSize()` | 690 |  |
| `virtual long GetMaxStorageBufferSize()` | 691 |  |
| `virtual int GetUniformBufferAlignment()` | 692 |  |
| `virtual int GetStorageBufferAlignment()` | 693 |  |
| `virtual int GetTexelBufferAlignment()` | 694 |  |
| `virtual int GetMaxComputeWorkgroupX()` | 695 |  |
| `virtual int GetMaxComputeWorkgroupY()` | 696 |  |
| `virtual int GetMaxComputeWorkgroupZ()` | 697 |  |
| `virtual int GetMaxComputeWorkgroupSize()` | 698 |  |
| `virtual RHIFormatProperties QueryFormatProperties(RHIFormat format)` | 701 | summary>查询格式特性（默认全部支持，后端可覆盖）。</summary> |
| `virtual bool SupportsTessellation()` | 712 |  |
| `virtual bool SupportsGeometryShader()` | 713 |  |
| `virtual bool SupportsBindless()` | 714 |  |
| `virtual RHIShader CreateShader(RHIShaderDesc desc)` | 717 |  |
| `virtual RHIPipeline CreateGraphicsPipeline(RHIGraphicsPipelineDesc desc)` | 718 |  |
| `virtual RHIPipeline CreateComputePipeline(RHIComputePipelineDesc desc)` | 719 |  |
| `virtual void UpdateTexture(RHITexture texture, int dstX, int dstY, int dstZ,` | 722 | summary>上传数据到纹理指定区域（高层面包）。</summary> |
| `virtual void UpdateBuffer(RHIBuffer buffer, ulong dstOffset, byte[] srcData, int srcOffset, int srcLength)` | 726 | summary>更新数据到缓冲指定偏移。</summary> |
| `static RHIDevice Create(RHIDeviceDescriptor desc)` | 731 | summary>根据设备描述创建 RHI 设备。</summary> |

#### `YamaEngine.RHI.RHIDeviceDescriptor`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHIDevice.cs:748`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>RHI 设备创建描述（用于 <see cref="RHIDevice.Create"/>）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `YamaEngine.Core.GraphicsAPI API` | 751 | summary>图形 API 后端选择。</summary> |
| `bool EnableDebugLayer` | 753 | summary>是否启用调试层。</summary> |
| `int GPUValidationLevel` | 755 | summary>GPU 验证级别（&gt;0 表示启用 GPU 校验）。</summary> |
| `string ApplicationName = string.Empty` | 757 | summary>应用名称。</summary> |
| `ulong MaxTextureMemory` | 759 | summary>最大纹理内存预算（字节）。</summary> |
| `ulong MaxBufferMemory` | 761 | summary>最大缓冲内存预算（字节）。</summary> |
| `RHIDeviceDescriptor()` | 764 | summary>构造。</summary> |

#### `YamaEngine.RHI.RHIBackendType`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIDevice.cs:771`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIDeviceFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIDevice.cs:773`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHIBackendType PreferredBackend` | 775 |  |
| `static RHIDevice Create(RHIBackendType? backend = null, bool enableDebug = false, bool enableGpuBasedValidation = false)` | 777 |  |

### 源文件 `YamaEngine/RHI/RHIDeviceExtensions.cs`

该文件 856 行；下列 13 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.Rendering`

#### `YamaEngine.RHI.RHIBufferExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIDeviceExtensions.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>Buffer 扩展方法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHIBuffer CreateVertexBuffer(this RHIDevice device, ulong size,` | 36 | summary>创建顶点缓冲。</summary> |
| `static RHIBuffer CreateIndexBuffer(this RHIDevice device, ulong size,` | 51 | summary>创建索引缓冲。</summary> |
| `static RHIBuffer CreateUniformBuffer(this RHIDevice device, ulong size,` | 66 | summary>创建 uniform/constant buffer。</summary> |
| `static RHIBuffer CreateStorageBuffer(this RHIDevice device, ulong size,` | 81 | summary>创建 storage buffer (SSBO/UAV)。</summary> |
| `static RHIBuffer CreateStagingBuffer(this RHIDevice device, ulong size,` | 96 | summary>创建 staging buffer (CPU 写 GPU 读)。</summary> |
| `static RHIBuffer CreateReadbackBuffer(this RHIDevice device, ulong size,` | 110 | summary>创建 readback buffer (GPU 写 CPU 读)。</summary> |
| `static RHIBuffer CreateStructuredBuffer(this RHIDevice device, uint elementCount,` | 124 | summary>创建 structured buffer (带 stride)。</summary> |
| `static RHIBuffer CreateTexelBuffer(this RHIDevice device, ulong size,` | 141 | summary>创建 texel buffer。</summary> |
| `static RHIBuffer CreateIndirectBuffer(this RHIDevice device, ulong size,` | 156 | summary>创建 indirect argument buffer。</summary> |
| `static RHIBuffer CreateBufferWithData(this RHIDevice device, byte[] data,` | 169 | summary>创建带初始数据的 buffer。</summary> |
| `static void UpdateBuffer(this RHIDevice device, RHIBuffer buffer,` | 187 | summary>更新 buffer 数据 (CPU 端)。</summary> |
| `static void UpdateBuffer<T>(this RHIDevice device, RHIBuffer buffer,` | 198 | summary> |
| `static void UpdateBufferData(this RHIDevice device, RHIBuffer buffer,` | 207 | summary>更新 buffer 数据 (带 source offset)。</summary> |
| `static IntPtr MapBuffer(this RHIDevice device, RHIBuffer buffer,` | 216 | summary>映射 buffer 内存到 CPU。</summary> |
| `static void UnmapBuffer(this RHIDevice device, RHIBuffer buffer)` | 223 | summary>解映射。</summary> |

#### `YamaEngine.RHI.RHITextureExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIDeviceExtensions.cs:234`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>Texture 扩展方法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHITexture CreateTexture2D(this RHIDevice device, uint width, uint height,` | 237 | summary>创建 2D 贴图。</summary> |
| `static RHITexture CreateTexture2D(this RHIDevice device, int width, int height,` | 259 | summary>创建 2D 贴图（RHIPixelFormat 重载）。</summary> |
| `static RHITexture CreateTexture3D(this RHIDevice device, uint width, uint height, uint depth,` | 279 |  |
| `static RHITexture CreateTextureCube(this RHIDevice device, uint size,` | 301 | summary>创建 cube map。</summary> |
| `static RHITexture CreateTexture2DArray(this RHIDevice device, uint width, uint height,` | 323 | summary>创建 2D array。</summary> |
| `static RHITexture CreateRenderTarget(this RHIDevice device, uint width, uint height,` | 346 | summary>创建 render target。</summary> |
| `static RHITexture CreateDepthStencil(this RHIDevice device, uint width, uint height,` | 367 | summary>创建 depth stencil。</summary> |
| `static RHITexture CreateStorageImage(this RHIDevice device, uint width, uint height,` | 388 | summary>创建 UAV/storage image。</summary> |
| `static RHITexture CreateTextureWithData(this RHIDevice device,` | 409 | summary>创建带初始数据的贴图。</summary> |

#### `YamaEngine.RHI.RHISamplerExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIDeviceExtensions.cs:423`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>Sampler 扩展方法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHISampler CreateLinearSampler(this RHIDevice device, string? name = null)` | 426 | summary>创建默认 linear sampler。</summary> |
| `static RHISampler CreatePointSampler(this RHIDevice device, string? name = null)` | 442 | summary>创建 point sampler。</summary> |
| `static RHISampler CreateWrapSampler(this RHIDevice device, string? name = null)` | 456 | summary>创建 wrap sampler (重复)。</summary> |
| `static RHISampler CreateMirrorSampler(this RHIDevice device, string? name = null)` | 470 | summary>创建 mirror sampler。</summary> |
| `static RHISampler CreateShadowSampler(this RHIDevice device, string? name = null)` | 484 | summary>创建 shadow map sampler (depth compare)。</summary> |
| `static RHISampler CreateAnisotropicSampler(this RHIDevice device, uint maxAniso = 16,` | 501 | summary>创建 anisotropic sampler。</summary> |

#### `YamaEngine.RHI.RHIShaderExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIDeviceExtensions.cs:529`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>Shader 扩展方法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHIShader CreateShaderFromBytecode(this RHIDevice device,` | 532 | summary>从字节码创建 shader。</summary> |
| `static RHIShader CreateShaderFromSource(this RHIDevice device,` | 549 | summary>从源码创建 shader (运行时编译)。</summary> |

#### `YamaEngine.RHI.RHIPipelineExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIDeviceExtensions.cs:571`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>Pipeline 扩展方法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHIPipeline CreateSimpleGraphicsPipeline(this RHIDevice device,` | 574 | summary>创建简单的 graphics pipeline。</summary> |
| `static RHIPipeline CreateComputePipeline(this RHIDevice device,` | 595 | summary>创建 compute pipeline。</summary> |

#### `YamaEngine.RHI.RHIResourceLifetimeExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIDeviceExtensions.cs:613`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>资源生命周期扩展。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static IDisposable HoldResource(this RHIDevice device, RHIResource resource)` | 616 | summary>带引用计数的资源持有。</summary> |
| `ResourceHolder(RHIDevice device, RHIResource res)` | 627 |  |
| `void Dispose()` | 633 |  |

#### `YamaEngine.RHI.RHIDeviceQueryExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIDeviceExtensions.cs:647`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>查询扩展方法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHIDeviceCapabilities GetCapabilities(this RHIDevice device)` | 650 | summary>查询设备能力。</summary> |
| `static RHIFormatProperties GetFormatProperties(this RHIDevice device, RHIFormat format)` | 680 | summary>查询支持的格式特性。</summary> |
| `static bool SupportsFormatUsage(this RHIDevice device, RHIFormat format,` | 686 | summary>判断格式是否支持某种用途。</summary> |

#### `YamaEngine.RHI.RHISyncExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIDeviceExtensions.cs:708`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>同步扩展。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHIFence CreateSignaledFence(this RHIDevice device, ulong initialValue = 1)` | 711 | summary>创建 signaled fence。</summary> |
| `static bool WaitAndReset(this RHIDevice device, RHIFence fence,` | 722 | summary>等待并重置 fence。</summary> |

#### `YamaEngine.RHI.RHIDeviceInfoExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIDeviceExtensions.cs:736`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>设备信息扩展。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string GetDeviceInfoString(this RHIDevice device)` | 739 | summary>获取设备描述字符串。</summary> |
| `static string GetBackendName(this RHIDevice device)` | 749 | summary>获取 backend 类型字符串。</summary> |

#### `YamaEngine.RHI.RHIResourceSet`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIDeviceExtensions.cs:760`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>资源容器。一组相关资源，统一销毁。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIResourceSet(RHIDevice device)` | 767 |  |
| `T Add<T>(T resource) where T : RHIResource` | 769 |  |
| `void Remove(RHIResource resource)` | 778 |  |
| `int Count` | 783 |  |
| `void Dispose()` | 788 |  |

#### `YamaEngine.RHI.RHIDebugExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIDeviceExtensions.cs:806`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>调试扩展。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void SetName(this RHIDevice device, RHIResource resource, string name)` | 809 | summary>设置对象名字。</summary> |
| `static void BeginEvent(this RHICommandList cmd, string name)` | 815 | summary>开始 debug group。</summary> |
| `static void EndEvent(this RHICommandList cmd)` | 821 | summary>结束 debug group。</summary> |
| `static RHIEventScope EventScope(this RHICommandList cmd, string name)` | 827 | summary>using 块包装的 debug event。</summary> |

#### `YamaEngine.RHI.RHIEventScope`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/RHI/RHIDeviceExtensions.cs:834`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>using 块包装的 event。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIEventScope(RHICommandList cmd, string name)` | 837 |  |
| `void Dispose()` | 842 |  |

#### `YamaEngine.RHI.RHIDeviceExtensionsVersion`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIDeviceExtensions.cs:849`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Version = "1.0.0"` | 851 |  |
| `const string Description = "YamaEngine RHI Device Extensions"` | 852 |  |

### 源文件 `YamaEngine/RHI/RHIDeviceImmediateExtensions.cs`

该文件 265 行；下列 2 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Rendering`

#### `YamaEngine.RHI.RHIDeviceImmediateExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIDeviceImmediateExtensions.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：61
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>取决于度量单位的显示值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void SetShaderResource(this RHIDevice d, int slot, RHITexture tex)` | 27 |  |
| `static void SetShaderResource(this RHIDevice d, int slot, RHIBuffer buf)` | 29 |  |
| `static void SetShaderResource(this RHIDevice d, int slot, object res)` | 31 |  |
| `static void SetUnorderedAccessView(this RHIDevice d, int slot, RHITexture tex)` | 41 |  |
| `static void SetUnorderedAccessView(this RHIDevice d, int slot, RHIBuffer buf)` | 43 |  |
| `static void SetUnorderedAccessView(this RHIDevice d, int slot, object res)` | 45 |  |
| `static void SetShaderResource(this RHIDevice d, int slot, RHITexture tex, int mipLevel)` | 56 | summary>绑定纹理 SRV 到指定槽位（带 mip 级别）。</summary> |
| `static void SetUnorderedAccessView(this RHIDevice d, int slot, RHITexture tex, int mipLevel)` | 59 | summary>绑定纹理 UAV 到指定槽位（带 mip 级别）。</summary> |
| `static void SetShaderResourceView(this RHIDevice d, int slot, RHITexture tex)` | 62 |  |
| `static void SetShaderResourceView(this RHIDevice d, int slot, RHIBuffer buf)` | 64 |  |
| `static void SetConstantBuffer(this RHIDevice d, RHIBuffer buffer, uint slot, ulong offset = 0, uint size = 0)` | 67 |  |
| `static void SetConstantBuffer(this RHIDevice d, int slot, RHIBuffer buffer)` | 69 |  |
| `static void SetConstantBuffer<T>(this RHIDevice d, int slot, RHIConstantBuffer<T> buffer) where T : struct` | 71 |  |
| `static void SetRootConstantBuffer<T>(this RHIDevice d, int slot, RHIConstantBuffer<T> buffer) where T : struct` | 73 |  |
| `static void SetSampler(this RHIDevice d, int slot, RHISamplerDesc desc)` | 75 |  |
| `static void SetPipelineState(this RHIDevice d, RHIPipelineState pso)` | 81 |  |
| `static void SetRootSignature(this RHIDevice d, RHIRootSignature rs, bool isCompute = false)` | 83 |  |
| `static void SetViewport(this RHIDevice d, float x, float y, float w, float h)` | 88 |  |
| `static void SetRenderTargets(this RHIDevice d, RHITexture[] rts, RHITexture? dsv = null)` | 90 |  |
| `static void SetRenderTarget(this RHIDevice d, RHITexture rt, RHITexture? dsv = null)` | 92 |  |
| `static void ClearRenderTarget(this RHIDevice d, RHITexture rt, Vector4 color)` | 94 |  |
| `static void ClearDepthStencil(this RHIDevice d, RHITexture rt, float depth = 1f, byte stencil = 0)` | 96 |  |
| `static void Dispatch(this RHIDevice d, int x, int y, int z)` | 102 |  |
| `static void Dispatch(this RHIDevice d, uint x, uint y, uint z)` | 104 |  |
| `static void DispatchMesh(this RHIDevice d, int x, int y, int z)` | 106 |  |
| `static void DispatchMeshIndirect(this RHIDevice d, RHIBuffer args, ulong offset = 0)` | 108 |  |
| `static void DrawIndexed(this RHIDevice d, uint count, uint instanceCount = 1)` | 110 |  |
| `static void DrawIndexed(this RHIDevice d, int count, int instanceCount = 1)` | 112 |  |
| `static void DrawIndexed(this RHIDevice d, int count, int instanceCount, int startIndex, int baseVertex, int startInstance)` | 115 |  |
| `static void ClearUAV(this RHIDevice d, RHITexture tex, Vector4 value)` | 121 |  |
| `static void ClearUAV(this RHIDevice d, RHIBuffer buf, Vector4 value)` | 127 |  |
| `static void ClearUAV(this RHICommandList cl, RHITexture tex, Vector4 value)` | 129 |  |
| `static void ClearUAV(this RHICommandList cl, RHIBuffer buf, Vector4 value)` | 131 |  |
| `static void CopyTextureRegion(this RHIDevice d, RHITexture dst, int x, int y, int z,` | 136 |  |
| `static void CopyTexture(this RHIDevice d, RHITexture dst, RHITexture src)` | 139 |  |
| `static void CopyTextureRegion(this RHIDevice d, RHITexture dst, RHITexture src, int mipLevel)` | 142 | summary>纹理到纹理 mip 级拷贝（高层便捷重载）。</summary> |
| `static void SetShadingRate(this RHIDevice d, int x, int y = 0, int combiner = 0)` | 148 |  |
| `static void SetShadingRateImage(this RHIDevice d, RHITexture? image = null, int combiner = 0)` | 149 |  |
| `static RHIDeviceCapabilities GetCapabilities2(this RHIDevice d)` | 154 |  |
| `static bool SupportsSuperResolution(this RHIDevice d)` | 156 |  |
| `static bool CheckRayTracingSupport(this RHIDevice d)` | 157 |  |
| `static RHIBuffer CreateConstantBuffer(this RHIDevice d, uint size, string name = "")` | 162 |  |
| `static RHIBuffer CreateConstantBuffer(this RHIDevice d, ulong size, string name = "")` | 167 |  |
| `static RHITexture CreateDepthStencilView(this RHIDevice d, uint w, uint h, RHIFormat fmt, string name = "")` | 170 |  |
| `static RHITexture CreateRenderTargetTexture(this RHIDevice d, uint w, uint h, RHIFormat fmt, string name = "")` | 172 |  |
| `static RHIPipelineState CreatePipelineState(this RHIDevice d, in RHIGraphicsPipelineDesc desc, string name = "")` | 175 |  |
| `static RHITimerQuery CreateTimerQuery(this RHIDevice d, string name = "")` | 178 |  |
| `static RHIMesh CreateMesh(this RHIDevice d, object? desc = null)` | 180 |  |
| `static RHIMesh CreateMesh(this RHIDevice d, byte[] vertexData, int[] indices,` | 184 | summary> |
| `static void MapReadbackBuffer(this RHIDevice d, RHIBuffer buf, out byte[] data)` | 195 |  |
| `static IntPtr MapReadbackBuffer(this RHIDevice d, RHIBuffer buf, RHIMapMode mode = RHIMapMode.Read)` | 201 |  |
| `static void ReadbackTexture(this RHIDevice d, RHITexture tex, out byte[] data)` | 203 |  |
| `static void ReadbackTextureRegion(this RHIDevice d, RHITexture tex, int x, int y, int w, int h, out byte[] data)` | 204 |  |
| `static void ReadbackTexture<T>(this RHIDevice d, RHITexture tex, out T[] data) where T : struct` | 206 | summary>读取纹理回 CPU（泛型版本，自动按元素类型分配输出数组）。</summary> |
| `static void ReadbackTextureRegion<T>(this RHIDevice d, RHITexture tex, int x, int y, int w, int h, out T[] data) where T : struct` | 209 | summary>读取纹理区域回 CPU（泛型版本）。</summary> |
| `static void UpdateTextureData(this RHIDevice d, RHITexture tex, byte[] data)` | 215 |  |
| `static void ExecuteCommandList(this RHIDevice d, RHICommandList cmd)` | 218 |  |
| `static IntPtr MapBuffer(this RHIDevice d, RHIResource buffer, ulong offset, ulong size)` | 224 |  |
| `static IntPtr MapReadbackBuffer(this RHIDevice d, RHIResource buffer, ulong offset, ulong size)` | 226 |  |
| `static IRHICommandList CreateCopyCommandList(this RHIDevice d, RHIQueueType type, string name = "")` | 228 |  |
| `static void ExecuteCommandList(this RHIDevice d, IRHICommandList cmdList, RHIQueueType type)` | 230 |  |

#### `YamaEngine.RHI.RHICommandListAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIDeviceImmediateExtensions.cs:242`
- 继承/泛型尾缀：`: IRHICommandList`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 将 RHI 抽象命令列表（RHICommandList）适配为 <see cref="IRHICommandList"/>， / 使 RHICopyEngine / RHIReadbackManager 等依赖 IRHICommandList 的子模块可以编译并运行

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHICommandList Inner` | 245 |  |
| `RHICommandListAdapter(RHICommandList inner)` | 246 |  |
| `void ResourceBarrier(IReadOnlyList<RHIBarrierTracker.RHIBarrier> barriers)` | 248 |  |
| `void CopyResource(RHIResource src, RHIResource dst)` | 249 |  |
| `void CopyBufferRegion(RHIResource src, ulong srcOffset, RHIResource dst, ulong dstOffset, ulong size)` | 250 |  |
| `void CopyTextureRegion(RHIResource src, int srcSub, RHIResource dst, int dstSub)` | 252 |  |
| `void Draw(uint vertexCount, uint instanceCount = 1)` | 254 |  |
| `void DrawIndexed(uint indexCount, uint instanceCount = 1)` | 255 |  |
| `void Dispatch(uint x, uint y, uint z)` | 256 |  |
| `void SetRenderTargets(RHIRenderTargetView[] rtvs, RHIDepthStencilView? dsv)` | 258 |  |
| `void ClearRenderTargetView(int index, float r, float g, float b, float a)` | 259 |  |
| `void ClearDepthStencilView(bool clearDepth, bool clearStencil, float depth, uint stencil)` | 260 |  |
| `void SetViewport(RHIViewport viewport)` | 261 |  |
| `void SetScissor(RHIRect scissor)` | 262 |  |
| `void EndRenderPass()` | 263 |  |

### 源文件 `YamaEngine/RHI/RHIMissingTypes.cs`

该文件 543 行；下列 31 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.RHI.RHITextureUsage`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:29`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIBufferUsage`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:45`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIBindFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:74`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIUsage`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:93`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>资源使用方式（CPU/GPU 访问频率分类）。</summary>

#### `YamaEngine.RHI.RHIComparisonFunction`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>深度/模板比较函数。</summary>

#### `YamaEngine.RHI.RHIMapMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:118`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>CPU 映射模式。</summary>

#### `YamaEngine.RHI.RHIPixelFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:126`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>像素格式枚举（与 <see cref="RHIFormat"/> 对应的顶层格式，用于创建纹理时指定）。</summary>

#### `YamaEngine.RHI.RHIFormatUsage`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:154`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIFormatProperties`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:170`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>格式特性查询结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool SupportsShaderResource` | 172 |  |
| `bool SupportsRenderTarget` | 173 |  |
| `bool SupportsDepthStencil` | 174 |  |
| `bool SupportsUnorderedAccess` | 175 |  |
| `bool SupportsBlendable` | 176 |  |
| `bool SupportsMultisampling` | 177 |  |

#### `YamaEngine.RHI.RHIDeviceInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:181`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>设备信息描述（由 <c>RHIDevice.GetDeviceInfo</c> 返回）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string DeviceName` | 183 |  |
| `string VendorName` | 184 |  |
| `RHIBackendType Backend` | 185 |  |
| `ulong DedicatedVideoMemory` | 186 |  |
| `ulong DedicatedSystemMemory` | 187 |  |
| `ulong SharedSystemMemory` | 188 |  |
| `string DriverVersion` | 189 |  |
| `string ShaderModel` | 190 |  |

#### `YamaEngine.RHI.RHIFenceDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:194`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>Fence 创建描述符（RHI 高层便利创建）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong InitialValue` | 196 |  |
| `string Name` | 197 |  |

#### `YamaEngine.RHI.RHIDeviceCapabilities`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:201`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>设备能力集合（由 <c>RHIDevice.GetCapabilities</c> 填充）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxTextureSize2D` | 203 |  |
| `int MaxTextureSize3D` | 204 |  |
| `int MaxTextureSizeCube` | 205 |  |
| `int MaxTextureArrayLayers` | 206 |  |
| `int MaxBufferBindings` | 207 |  |
| `int MaxSamplerBindings` | 208 |  |
| `int MaxUAVBindings` | 209 |  |
| `long MaxUniformBufferSize` | 210 |  |
| `long MaxStorageBufferSize` | 211 |  |
| `int UniformBufferAlignment` | 212 |  |
| `int StorageBufferAlignment` | 213 |  |
| `int TexelBufferAlignment` | 214 |  |
| `int MaxComputeWorkgroupX` | 215 |  |
| `int MaxComputeWorkgroupY` | 216 |  |
| `int MaxComputeWorkgroupZ` | 217 |  |
| `int MaxComputeWorkgroupSize` | 218 |  |
| `bool SupportsTessellation` | 219 |  |
| `bool SupportsGeometryShader` | 220 |  |
| `bool SupportsMeshShader` | 221 |  |
| `bool SupportsRayTracing` | 222 |  |
| `bool SupportsVariableRateShading` | 223 |  |
| `bool SupportsBindless` | 224 |  |
| `bool SupportsMeshShaders` | 227 |  |
| `bool SupportsVRS` | 228 |  |
| `bool SupportsRaytracing` | 229 |  |

#### `YamaEngine.RHI.RHIRenderPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:237`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>渲染通道只读引用（由 <see cref="RHIRenderPassBuilder"/> 构建的 <see cref="RHIRenderPassDesc"/> 的轻量句柄）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIRenderPassDesc Desc` | 239 |  |
| `RHIRenderPass(RHIRenderPassDesc desc)` | 240 |  |

#### `YamaEngine.RHI.RHIShaderDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:244`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>Shader 创建描述符。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIShaderStage Stage` | 246 |  |
| `byte[] Bytecode` | 247 |  |
| `string Source` | 248 |  |
| `string EntryPoint` | 249 |  |
| `string Name` | 250 |  |

#### `YamaEngine.RHI.RHITimerQuery`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:258`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>GPU 计时查询（用于动态分辨率缩放等性能采样）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double ElapsedMilliseconds` | 261 |  |
| `void Dispose()` | 262 |  |

#### `YamaEngine.RHI.RHITimestampQueryHeap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:266`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>时间戳查询堆（用于多阶段 GPU 耗时剖析）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Capacity` | 268 |  |
| `RHITimestampQueryHeap(int capacity)` | 269 |  |
| `void Dispose()` | 270 |  |

#### `YamaEngine.RHI.RHIMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:274`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>渲染用材质句柄（指向 MaterialSystem 中的材质实例）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 276 |  |
| `RHIMaterial(string name)` | 277 |  |
| `bool IsValid` | 278 |  |

#### `YamaEngine.RHI.RHIRasterizerState`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:286`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>光栅化状态（高层）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHICullMode CullMode = RHICullMode.Back` | 288 |  |
| `RHIFillMode FillMode = RHIFillMode.Solid` | 289 |  |
| `int DepthBias` | 290 |  |
| `float DepthBiasClamp` | 291 |  |
| `float SlopeScaledDepthBias` | 292 |  |
| `bool DepthClipEnable = true` | 293 |  |
| `bool ConservativeRaster` | 294 |  |
| `bool FrontCounterClockwise = true` | 295 |  |
| `bool MultisampleEnable` | 296 |  |
| `bool AntialiasedLineEnable` | 297 |  |
| `static RHIRasterizerState Default` | 299 |  |
| `static RHIRasterizerState CullNone` | 300 |  |
| `static RHIRasterizerState CullBack` | 301 |  |
| `static implicit operator RHIRasterizerDesc(RHIRasterizerState s)` | 304 | summary>隐式转换为底层 <see cref="RHIRasterizerDesc"/>（供 RHIGraphicsPipelineDesc 赋值用）。</summary> |

#### `YamaEngine.RHI.RHIDepthStencilState`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:320`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>深度模板状态（高层）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool DepthEnable = true` | 322 |  |
| `bool DepthWriteEnable = true` | 323 |  |
| `RHIComparisonFunction DepthFunc = RHIComparisonFunction.Less` | 324 |  |
| `bool StencilEnable` | 325 |  |
| `RHIStencilOpDesc FrontFace` | 326 |  |
| `RHIStencilOpDesc BackFace = new()` | 327 |  |
| `static RHIDepthStencilState Default` | 329 |  |
| `static RHIDepthStencilState ReadOnly` | 330 |  |
| `static RHIDepthStencilState Disabled` | 333 | summary>禁用深度读写（等价于混合前不进行深度测试）。</summary> |
| `static implicit operator RHIDepthDesc(RHIDepthStencilState s)` | 336 | summary>隐式转换为底层 <see cref="RHIDepthDesc"/>（供 RHIGraphicsPipelineDesc 赋值用）。</summary> |

#### `YamaEngine.RHI.RHIInputLayoutDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:350`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>输入布局元素（高层，语义名 + 像素格式）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SemanticName` | 352 |  |
| `int SemanticIndex` | 353 |  |
| `RHIPixelFormat Format` | 354 |  |
| `int InputSlot` | 355 |  |
| `int AlignedByteOffset` | 356 |  |
| `RHIInputLayoutDesc(string semantic, int index, RHIPixelFormat format, int slot = 0, int offset = -1)` | 358 |  |

#### `YamaEngine.RHI.RHIRenderTargetBlendDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:366`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>渲染目标混合描述（高层）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool BlendEnable` | 368 |  |
| `RHIBlendOp SrcBlend` | 369 |  |
| `RHIBlendOp DestBlend` | 370 |  |
| `RHIBlendOp BlendOp` | 371 |  |
| `RHIBlendOp SrcBlendAlpha` | 372 |  |
| `RHIBlendOp DestBlendAlpha` | 373 |  |
| `RHIBlendOp BlendOpAlpha` | 374 |  |
| `RHIColorWriteMask WriteMask` | 375 |  |

#### `YamaEngine.RHI.RHIBlendStateDesc`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:379`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>混合状态（高层）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool AlphaToCoverageEnable` | 381 |  |
| `bool IndependentBlendEnable` | 382 |  |
| `RHIRenderTargetBlendDesc[] RenderTargets = Array.Empty<RHIRenderTargetBlendDesc>()` | 383 |  |

#### `YamaEngine.RHI.RHIRasterizerStateDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:387`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>光栅化状态描述（高层，Vulkan 兼容）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHICullMode CullMode` | 389 |  |
| `RHIFillMode FillMode` | 390 |  |
| `int DepthBias` | 391 |  |
| `float DepthBiasClamp` | 392 |  |
| `float SlopeScaledDepthBias` | 393 |  |
| `bool DepthClipEnable` | 394 |  |

#### `YamaEngine.RHI.RHIDepthStencilStateDesc`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:398`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>深度模板状态描述（高层）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool DepthEnable = true` | 400 |  |
| `bool DepthWriteEnable = true` | 401 |  |
| `RHIComparisonFunction DepthFunc = RHIComparisonFunction.Less` | 402 |  |
| `bool StencilEnable` | 403 |  |

#### `YamaEngine.RHI.RHIGraphicPipeDescriptor`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:407`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>图形管线描述（高层 entry point）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 409 |  |
| `RHIShader? VertexShader` | 410 |  |
| `RHIShader? PixelShader` | 411 |  |
| `RHIShader? GeometryShader` | 412 |  |
| `RHIShader? HullShader` | 413 |  |
| `RHIShader? DomainShader` | 414 |  |
| `RHIShader? MeshShader` | 415 |  |
| `RHIFormat[] RenderTargetFormats = Array.Empty<RHIFormat>()` | 417 |  |
| `RHIFormat[] ColorFormats = Array.Empty<RHIFormat>()` | 418 |  |
| `RHIFormat DepthStencilFormat = RHIFormat.Unknown` | 419 |  |
| `RHIRasterizerState RasterizerState = RHIRasterizerState.Default` | 420 |  |
| `RHIDepthStencilState DepthStencilState = RHIDepthStencilState.Default` | 421 |  |
| `RHIPrimitiveTopology PrimitiveTopology = RHIPrimitiveTopology.TriangleList` | 422 |  |
| `bool DepthEnable = true` | 424 |  |
| `bool DepthWrite = true` | 425 |  |
| `RHICompareFunction DepthCompare = RHICompareFunction.Less` | 426 |  |
| `RHICullMode CullMode = RHICullMode.Back` | 427 |  |
| `RHIColorWriteMask ColorWriteMask = RHIColorWriteMask.All` | 428 |  |
| `bool AlphaTestEnable` | 429 |  |
| `int DepthBias` | 430 |  |
| `float DepthBiasSlopeScale` | 431 |  |
| `float DepthBiasClamp` | 432 |  |
| `static implicit operator RHIGraphicsPipelineDesc(RHIGraphicPipeDescriptor d)` | 435 | summary>隐式转换为 <see cref="RHIGraphicsPipelineDesc"/>（映射到底层 RHI 管线描述）。</summary> |

#### `YamaEngine.RHI.RHIComputePipeDescriptor`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:492`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>计算管线描述（高层 entry point）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIShader? ComputeShader` | 494 |  |
| `RHIRootSignatureDesc? RootSignature` | 495 |  |
| `string? Name` | 496 |  |

#### `YamaEngine.RHI.RHIConstantBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:504`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>常量缓冲对象（高层）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong GpuVirtualAddress` | 506 |  |
| `void UpdateData<T>(ref T data) where T : struct` | 508 | summary>更新常量数据（高层便捷入口；默认空实现，后端可接收数据）。</summary> |
| `void UpdateData<T>(T data) where T : struct` | 510 | summary>更新常量数据（值语义重载）。</summary> |
| `void Dispose()` | 511 |  |

#### `YamaEngine.RHI.RHIShaderResourceView`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:515`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>着色器资源视图（高层句柄）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIFormat Format` | 517 |  |
| `void Dispose()` | 518 |  |

#### `YamaEngine.RHI.RHIDSVDimension`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:522`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>深度模板视图维度。</summary>

#### `YamaEngine.RHI.RHIDSVDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:525`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>深度模板视图描述（高层）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIFormat Format` | 527 |  |
| `RHIDSVDimension ViewDimension` | 528 |  |
| `int FirstArraySlice` | 529 |  |
| `int ArraySize` | 530 |  |

#### `YamaEngine.RHI.RHIMesh`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIMissingTypes.cs:534`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>渲染网格（高层 GPU 资源包装）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer? VertexBuffer` | 536 |  |
| `RHIBuffer? IndexBuffer` | 537 |  |
| `int VertexStride` | 538 |  |
| `int VertexCount` | 539 |  |
| `int IndexCount` | 540 |  |
| `void Dispose()` | 541 |  |

### 源文件 `YamaEngine/RHI/RHIPipelineStateManager.cs`

该文件 593 行；下列 7 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`

#### `YamaEngine.RHI.RHIPipelineStateKey`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/RHI/RHIPipelineStateManager.cs:30`
- 继承/泛型尾缀：`: IEquatable<RHIPipelineStateKey>`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>管线状态 key。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly ulong Hash` | 32 |  |
| `RHIPipelineStateKey(ulong hash)` | 33 |  |
| `bool Equals(RHIPipelineStateKey other)` | 34 |  |
| `override bool Equals(object? obj)` | 35 |  |
| `override int GetHashCode()` | 36 |  |
| `static bool operator ==(RHIPipelineStateKey a, RHIPipelineStateKey b)` | 37 |  |
| `static bool operator !=(RHIPipelineStateKey a, RHIPipelineStateKey b)` | 38 |  |
| `override string ToString()` | 39 |  |

#### `YamaEngine.RHI.PipelineStateManagerStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIPipelineStateManager.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>管线状态统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalCreated` | 45 |  |
| `int CacheHits` | 46 |  |
| `int CacheMisses` | 47 |  |
| `int CurrentlyCached` | 48 |  |
| `int EvictedCount` | 49 |  |
| `float HitRate` | 51 |  |
| `override string ToString()` | 54 |  |

#### `YamaEngine.RHI.RHIPipelineStateDesc`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHIPipelineStateManager.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：42
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>完整的 graphics pipeline 状态描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIShader? VertexShader` | 67 |  |
| `RHIShader? PixelShader` | 68 |  |
| `RHIShader? GeometryShader` | 69 |  |
| `RHIShader? HullShader` | 70 |  |
| `RHIShader? DomainShader` | 71 |  |
| `RHIShader? MeshShader` | 72 |  |
| `RHIShader? AmplificationShader` | 73 |  |
| `RHIInputElement[]? InputElements` | 76 |  |
| `RHIPrimitiveTopology Topology = RHIPrimitiveTopology.TriangleList` | 79 |  |
| `RHIFillMode FillMode = RHIFillMode.Solid` | 82 |  |
| `RHICullMode CullMode = RHICullMode.Back` | 83 |  |
| `bool FrontCounterClockwise = true` | 84 |  |
| `int DepthBias = 0` | 85 |  |
| `float DepthBiasClamp = 0` | 86 |  |
| `float SlopeScaledDepthBias = 0` | 87 |  |
| `bool DepthClipEnable = true` | 88 |  |
| `bool MultisampleEnable = false` | 89 |  |
| `bool AntialiasedLineEnable = false` | 90 |  |
| `bool ConservativeRaster = false` | 91 |  |
| `bool AlphaToCoverageEnable = false` | 94 |  |
| `bool IndependentBlendEnable = false` | 95 |  |
| `RHIRenderTargetBlend[]? RenderTargetBlends` | 96 |  |
| `bool DepthEnable = true` | 99 |  |
| `bool DepthWriteEnable = true` | 100 |  |
| `RHICompareFunction DepthFunc = RHICompareFunction.Less` | 101 |  |
| `bool StencilEnable = false` | 102 |  |
| `RHIStencilOpDesc FrontFace` | 103 |  |
| `RHIStencilOpDesc BackFace` | 104 |  |
| `RHIFormat[]? RTVFormats` | 107 |  |
| `RHIFormat DSVFormat = RHIFormat.Unknown` | 108 |  |
| `uint SampleCount = 1` | 109 |  |
| `uint SampleMask = 0xFFFFFFFF` | 110 |  |
| `RHIRootSignature? RootSignature` | 113 |  |
| `string? Name` | 114 |  |
| `RHIRasterizerState? RasterizerState` | 118 | summary>光栅化状态（高层 RHIRasterizerState 兼容）。</summary> |
| `RHIDepthStencilState? DepthStencilState` | 120 | summary>深度模板状态（高层 RHIDepthStencilState 兼容）。</summary> |
| `RHIInputLayoutDesc[]? InputLayout` | 122 | summary>输入布局（高层 RHIInputLayoutDesc 兼容）。</summary> |
| `RHIPixelFormat[]? RenderTargetFormats` | 124 | summary>渲染目标格式（高层 RHIPixelFormat 兼容）。</summary> |
| `RHIPixelFormat? DepthStencilFormat` | 126 | summary>深度模板格式（高层 RHIPixelFormat 兼容）。</summary> |
| `RHIPrimitiveTopology PrimitiveTopology` | 128 | summary>图元拓扑（底层命名兼容别名）。</summary> |
| `RHIPipelineStateKey ComputeKey()` | 135 | summary>计算 hash key。</summary> |
| `static implicit operator RHIGraphicsPipelineDesc(RHIPipelineStateDesc d)` | 191 | summary>隐式转换为底层 <see cref="RHIGraphicsPipelineDesc"/>（供 RHIDevice.CreatePipelineState 使用）。</summary> |

#### `YamaEngine.RHI.PipelineStateEntry`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/RHI/RHIPipelineStateManager.cs:229`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIPipelineStateKey Key` | 231 |  |
| `RHIPipeline Pipeline = null!` | 232 |  |
| `RHIPipelineStateDesc Desc = null!` | 233 |  |
| `DateTime CreatedAt` | 234 |  |
| `long LastUsedFrame` | 235 |  |
| `int UseCount` | 236 |  |

#### `YamaEngine.RHI.RHIPipelineStateManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIPipelineStateManager.cs:246`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 管线状态管理器主类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ref PipelineStateManagerStats Stats` | 255 |  |
| `RHIPipelineStateManager(RHIDevice device)` | 257 |  |
| `RHIPipeline GetOrCreate(RHIPipelineStateDesc desc)` | 264 | summary>获取或创建 PSO。</summary> |
| `bool TryGet(RHIPipelineStateKey key, out RHIPipeline pipeline)` | 300 | summary>尝试获取已缓存的 PSO。</summary> |
| `void Invalidate(RHIPipelineStateKey key)` | 318 | summary>使某个 PSO 失效 (shader 改了之后调用)。</summary> |
| `void InvalidateByShader(RHIShader shader)` | 332 | summary>按 shader 失效所有相关 PSO。</summary> |
| `void TickFrame(long frameIndex)` | 363 | summary>每帧调用，淘汰长时间不用的。</summary> |
| `void EvictUnused(long maxIdleFrames)` | 370 | summary>淘汰长时间不用的。</summary> |
| `void ClearAll()` | 392 | summary>清空所有缓存。</summary> |
| `void Dispose()` | 443 |  |

#### `YamaEngine.RHI.RHIPipelineStateBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIPipelineStateManager.cs:454`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>PSO 构建器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIPipelineStateBuilder SetVertexShader(RHIShader shader)` | 458 |  |
| `RHIPipelineStateBuilder SetPixelShader(RHIShader shader)` | 461 |  |
| `RHIPipelineStateBuilder SetGeometryShader(RHIShader shader)` | 464 |  |
| `RHIPipelineStateBuilder SetHullShader(RHIShader shader)` | 467 |  |
| `RHIPipelineStateBuilder SetDomainShader(RHIShader shader)` | 470 |  |
| `RHIPipelineStateBuilder SetMeshShader(RHIShader shader)` | 473 |  |
| `RHIPipelineStateBuilder SetAmplificationShader(RHIShader shader)` | 476 |  |
| `RHIPipelineStateBuilder SetInputLayout(RHIInputElement[] elements)` | 479 |  |
| `RHIPipelineStateBuilder SetTopology(RHIPrimitiveTopology topo)` | 482 |  |
| `RHIPipelineStateBuilder SetFillMode(RHIFillMode mode)` | 485 |  |
| `RHIPipelineStateBuilder SetCullMode(RHICullMode mode)` | 488 |  |
| `RHIPipelineStateBuilder SetDepthTest(bool enable, bool write, RHICompareFunction func = RHICompareFunction.Less)` | 491 |  |
| `RHIPipelineStateBuilder SetStencilTest(bool enable, RHIStencilOpDesc front, RHIStencilOpDesc back)` | 499 |  |
| `RHIPipelineStateBuilder SetRenderTargetFormats(RHIFormat[] formats, RHIFormat dsvFormat = RHIFormat.Unknown)` | 507 |  |
| `RHIPipelineStateBuilder SetSampleCount(uint count)` | 514 |  |
| `RHIPipelineStateBuilder AddBlendState(uint index, RHIRenderTargetBlend blend)` | 517 |  |
| `RHIPipelineStateBuilder SetNoBlend()` | 525 |  |
| `RHIPipelineStateBuilder SetDefaultBlend()` | 531 |  |
| `RHIPipelineStateBuilder SetAlphaBlend()` | 542 |  |
| `RHIPipelineStateBuilder SetAdditiveBlend()` | 559 |  |
| `RHIPipelineStateBuilder SetName(string name)` | 576 |  |
| `RHIPipelineStateDesc Build()` | 579 |  |

#### `YamaEngine.RHI.RHIPipelineStateManagerVersion`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIPipelineStateManager.cs:586`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Version = "1.0.0"` | 588 |  |
| `const string Description = "YamaEngine RHI Pipeline State Manager (PSO cache + builder)"` | 589 |  |

### 源文件 `YamaEngine/RHI/RHIReadbackManager.cs`

该文件 917 行；下列 7 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Text`

#### `YamaEngine.RHI.RHIReadbackManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIReadbackManager.cs:32`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：31
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 回读管理器：管理 GPU 到 CPU 的数据回读。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int NumFrames = 3` | 39 | summary>回读缓冲区帧数（三缓冲）</summary> |
| `const ulong DefaultReadbackBufferSize = 64 * 1024 * 1024` | 42 | summary>默认回读缓冲区大小 (64MB)</summary> |
| `const ulong MaxReadbackSize = 16 * 1024 * 1024` | 45 | summary>最大单次回读大小</summary> |
| `const int ReadbackFrameDelay = 2` | 48 | summary>回读帧延迟（GPU 需要几帧才能完成）</summary> |
| `int MaxResultCacheSize` | 76 | summary>最大结果缓存数</summary> |
| `ref readonly ReadbackStats Stats` | 79 | summary>统计信息</summary> |
| `ref readonly ReadbackStats LastFrameStats` | 82 | summary>上一帧统计</summary> |
| `int PendingCount` | 85 | summary>待处理请求数</summary> |
| `int CompletedCount` | 88 | summary>已完成结果数</summary> |
| `delegate void ReadbackCompletedHandler(ReadbackResult result)` | 95 | summary>回读结果完成时的回调委托。</summary> |
| `event ReadbackCompletedHandler? OnReadbackCompleted` | 111 | summary> |
| `bool OnCompleted(long requestId, ReadbackCompletedHandler handler)` | 120 | summary> |
| `bool RemoveCompletedCallback(long requestId)` | 138 | summary>移除指定请求的回调。</summary> |
| `RHIReadbackManager(RHIDevice device, RHICopyEngine copyEngine,` | 164 |  |
| `void Dispose()` | 186 |  |
| `void BeginFrame(ulong frameIndex)` | 213 | summary>帧开始。</summary> |
| `void EndFrame()` | 223 | summary> |
| `long RequestBufferReadback(RHIResource srcBuffer, ulong offset, ulong size)` | 247 | summary> |
| `long RequestTextureReadback(RHIResource srcTexture, int mip, int arraySlice,` | 275 | summary> |
| `bool IsReady(long requestId)` | 320 | summary> |
| `ReadbackResult GetResult(long requestId)` | 328 | summary> |
| `ReadbackResult GetAndRemoveResult(long requestId)` | 341 | summary> |
| `byte[] GetResultData(long requestId)` | 357 | summary> |
| `T[] GetResultData<T>(long requestId) where T : struct` | 370 | summary> |
| `void ReleaseResult(long requestId)` | 392 | summary> |
| `long RequestScreenshot(RHIResource srcTexture, int width, int height, RHIFormat format)` | 516 | summary> |
| `bool SaveScreenshot(long requestId, string filePath)` | 524 | summary> |
| `long RequestTimestampReadback(RHIResource queryResultBuffer, ulong offset, int queryCount)` | 544 | summary> |
| `ulong[] GetTimestampResults(long requestId)` | 552 | summary> |
| `float GetTimestampDeltaMs(long requestId, int index0, int index1)` | 560 | summary> |
| `string GenerateReport()` | 576 | summary>生成诊断报告。</summary> |

#### `YamaEngine.RHI.ReadbackType`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIReadbackManager.cs:618`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>回读类型</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long Id` | 627 |  |
| `ReadbackType Type` | 628 |  |
| `RHIResource SrcResource` | 629 |  |
| `ulong SrcOffset` | 630 |  |
| `int SrcMip, SrcArraySlice` | 631 |  |
| `int Width, Height` | 632 |  |
| `RHIFormat Format` | 633 |  |
| `int RowPitch, SlicePitch` | 634 |  |
| `ulong Size` | 635 |  |
| `ulong RequestFrame` | 636 |  |
| `int TargetFrameIndex` | 637 |  |
| `ulong CompletionFrame` | 638 |  |
| `RHIResource AllocBuffer` | 639 |  |
| `ulong AllocOffset` | 640 |  |

#### `YamaEngine.RHI.ReadbackFrameBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIReadbackManager.cs:651`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 单帧的回读缓冲区。管理一个 readback heap buffer 的内存分配。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong BufferSize` | 660 | summary>缓冲区大小</summary> |
| `ulong UsedSize` | 663 | summary>已用大小</summary> |
| `int AllocationCount` | 666 | summary>分配数</summary> |
| `ReadbackFrameBuffer(RHIDevice device, ulong size)` | 668 |  |
| `ReadbackAllocation Allocate(ulong size, ulong alignment = 256)` | 686 | summary> |
| `List<ReadbackAllocation> GetCompletedAllocations(ulong currentFrame)` | 717 | summary> |
| `void ClearCompleted()` | 725 | summary>清除已完成的分配记录。</summary> |
| `string GetStatus()` | 732 | summary>获取状态字符串。</summary> |
| `void Dispose()` | 745 |  |

#### `YamaEngine.RHI.ReadbackAllocation`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIReadbackManager.cs:753`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>回读分配</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsValid` | 755 |  |
| `RHIResource Buffer` | 756 |  |
| `ulong Offset` | 757 |  |
| `ulong Size` | 758 |  |
| `long RequestId` | 759 |  |
| `int Width, Height` | 760 |  |
| `RHIFormat Format` | 761 |  |
| `int RowPitch` | 762 |  |
| `RHIReadbackManager.ReadbackType Type` | 763 |  |

#### `YamaEngine.RHI.ReadbackResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIReadbackManager.cs:767`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>回读结果</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long RequestId` | 769 |  |
| `RHIReadbackManager.ReadbackType Type` | 770 |  |
| `RHIResource Buffer` | 771 |  |
| `ulong Offset` | 772 |  |
| `ulong Size` | 773 |  |
| `IntPtr CpuAddress` | 774 |  |
| `int Width, Height` | 775 |  |
| `RHIFormat Format` | 776 |  |
| `int RowPitch` | 777 |  |
| `ulong CompleteFrame` | 778 |  |
| `unsafe Span<byte> AsSpan()` | 781 | summary>获取数据的 Span</summary> |
| `byte[] ToArray()` | 789 | summary>获取数据为 byte 数组</summary> |
| `T[] ToArray<T>() where T : struct` | 797 | summary>获取数据为泛型数组</summary> |
| `override string ToString()` | 813 |  |

#### `YamaEngine.RHI.ReadbackStats`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHIReadbackManager.cs:825`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>回读统计</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BufferReadbackCount` | 827 |  |
| `int TextureReadbackCount` | 828 |  |
| `int SubmittedCount` | 829 |  |
| `int CompletedCount` | 830 |  |
| `int ResultRetrievedCount` | 831 |  |
| `int FailedCount` | 832 |  |
| `int EvictedCount` | 833 |  |
| `ulong TotalBytesRequested` | 834 |  |
| `ulong TotalBytesReadback` | 835 |  |
| `void Reset()` | 837 |  |
| `void Copy(ReadbackStats other)` | 850 |  |
| `override string ToString()` | 863 |  |

#### `YamaEngine.RHI.ReadbackManagerExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIReadbackManager.cs:878`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / RHIReadbackManager 的扩展方法。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static byte[] ReadbackBufferSync(this RHIReadbackManager manager,` | 881 | summary>同步回读 buffer 数据。阻塞直到完成。</summary> |
| `static byte[] ReadbackTextureSync(this RHIReadbackManager manager,` | 900 | summary>同步回读纹理数据。阻塞直到完成。</summary> |

### 源文件 `YamaEngine/RHI/RHIRenderPassBuilder.cs`

该文件 1118 行；下列 17 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Runtime.CompilerServices`, `System.Text`

#### `YamaEngine.RHI.RHIRenderPassBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / RenderPass 构建器：用流式 API 构建 render pass 描述。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int MaxColorAttachments = 8` | 66 | summary>最大颜色附件数</summary> |
| `RHIRenderPassBuilder()` | 73 | summary>创建新的 builder。</summary> |
| `RHIRenderPassBuilder(uint width, uint height) : this()` | 79 | summary>创建指定尺寸的 builder。</summary> |
| `RHIRenderPassBuilder Reset()` | 86 | summary>重置 builder 到初始状态。</summary> |
| `RHIRenderPassBuilder SetSize(uint width, uint height)` | 104 | summary>设置 pass 尺寸。</summary> |
| `RHIRenderPassBuilder SetSamples(uint samples)` | 112 | summary>设置 MSAA 采样数。</summary> |
| `RHIRenderPassBuilder SetLayers(uint layers)` | 121 | summary>设置渲染的 layer 数（用于 cubemap 或 texture array）。</summary> |
| `RHIRenderPassBuilder SetName(string name)` | 128 | summary>设置 pass 名称（调试用）。</summary> |
| `RHIRenderPassBuilder AddColorAttachment(` | 141 | summary> |
| `RHIRenderPassBuilder AddColorAttachmentWithResolve(` | 169 | summary> |
| `RHIRenderPassBuilder SetClearColor(int index, float r, float g, float b, float a)` | 198 | summary>设置颜色附件的 clear 值。</summary> |
| `RHIRenderPassBuilder SetColorAttachmentStates(int index,` | 209 | summary>设置颜色附件的 clear 前后状态。</summary> |
| `RHIRenderPassBuilder SetDepthAttachment(` | 225 | summary> |
| `RHIRenderPassBuilder SetClearDepth(float depth)` | 255 | summary>设置深度 clear 值。</summary> |
| `RHIRenderPassBuilder SetClearStencil(uint stencil)` | 264 | summary>设置模板 clear 值。</summary> |
| `RHIRenderPassBuilder SetDepthReadOnly(bool readOnly)` | 273 | summary>设置深度附件为只读模式（不写深度）。</summary> |
| `RHIRenderPassDesc Build()` | 290 | summary> |
| `static RHIRenderPassDesc Simple(RHIResource color, RHIResource depth,` | 340 | summary>创建一个简单的单 RT + Depth 的 pass。</summary> |
| `static RHIRenderPassDesc ColorOnly(RHIResource color, RHIFormat format,` | 351 | summary>创建一个只有颜色的 pass。</summary> |
| `static RHIRenderPassDesc DepthOnly(RHIResource depth, RHIFormat format,` | 361 | summary>创建一个 depth-only pass（如 shadow map）。</summary> |
| `static RHIRenderPassDesc MSAA(RHIResource msaaColor, RHIResource resolveColor,` | 371 | summary>创建 MSAA pass。</summary> |
| `static RHIRenderPassDesc PostProcess(RHIResource color, RHIFormat format,` | 385 | summary>创建 post-process pass（单 RT，无 depth，load=Load）。</summary> |
| `static int CacheHits` | 398 | summary>缓存命中次数</summary> |
| `static int CacheMisses` | 401 | summary>缓存未命中次数</summary> |
| `static int CacheSize` | 404 | summary>缓存大小</summary> |
| `static void ClearCache()` | 407 | summary>清空缓存。</summary> |
| `static string GetCacheStats()` | 419 | summary>获取缓存统计信息。</summary> |

#### `YamaEngine.RHI.RHIRenderPassDesc`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:469`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>RenderPass 描述</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RenderPassColorAttachment[] ColorAttachments` | 471 |  |
| `bool HasDepth` | 472 |  |
| `RenderPassDepthAttachment DepthAttachment` | 473 |  |
| `uint Samples` | 474 |  |
| `uint Width` | 475 |  |
| `uint Height` | 476 |  |
| `uint Layers` | 477 |  |
| `string Name` | 478 |  |
| `long Hash` | 479 |  |
| `int ColorAttachmentCount` | 482 | summary>颜色附件数</summary> |
| `bool HasResolve` | 485 | summary>是否有 resolve</summary> |
| `bool IsMSAA` | 497 | summary>是否使用 MSAA</summary> |
| `override string ToString()` | 499 |  |
| `string ToDetailedString()` | 506 | summary>生成调试用的详细描述。</summary> |

#### `YamaEngine.RHI.RenderPassColorAttachment`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:535`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>颜色附件描述</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIResource Texture` | 537 |  |
| `RHIFormat Format` | 538 |  |
| `RHILoadOp LoadOp` | 539 |  |
| `RHIStoreOp StoreOp` | 540 |  |
| `RHIResource ResolveTexture` | 541 |  |
| `RHIStoreOp ResolveStoreOp` | 542 |  |
| `ClearColorValue ClearColor` | 543 |  |
| `RHIResourceState InitialState` | 544 |  |
| `RHIResourceState FinalState` | 545 |  |
| `bool HasResolve` | 547 |  |

#### `YamaEngine.RHI.RenderPassDepthAttachment`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:551`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>深度附件描述</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIResource Texture` | 553 |  |
| `RHIFormat Format` | 554 |  |
| `RHILoadOp DepthLoadOp` | 555 |  |
| `RHIStoreOp DepthStoreOp` | 556 |  |
| `RHILoadOp StencilLoadOp` | 557 |  |
| `RHIStoreOp StencilStoreOp` | 558 |  |
| `float ClearDepth` | 559 |  |
| `uint ClearStencil` | 560 |  |
| `RHIResourceState InitialState` | 561 |  |
| `RHIResourceState FinalState` | 562 |  |
| `bool ReadOnlyDepth` | 563 |  |

#### `YamaEngine.RHI.ClearColorValue`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:567`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>clear 颜色值</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float R, G, B, A` | 569 |  |
| `ClearColorValue(float r, float g, float b, float a)` | 571 |  |
| `static ClearColorValue Black` | 576 |  |
| `static ClearColorValue White` | 577 |  |
| `static ClearColorValue Transparent` | 578 |  |
| `static ClearColorValue Red` | 579 |  |
| `static ClearColorValue Green` | 580 |  |
| `static ClearColorValue Blue` | 581 |  |
| `override string ToString()` | 583 |  |

#### `YamaEngine.RHI.RHILoadOp`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:587`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>加载操作</summary>

#### `YamaEngine.RHI.RHIStoreOp`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:598`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>存储操作</summary>

#### `YamaEngine.RHI.RHIRenderPassExecutor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:616`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / RenderPass 执行器：管理 RenderPass 的开始/结束，自动处理屏障和 clear。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool InPass` | 625 | summary>是否正在 pass 中</summary> |
| `RHIRenderPassDesc CurrentPass` | 628 | summary>当前 pass</summary> |
| `RenderPassStats Stats` | 631 | summary>统计信息</summary> |
| `bool AutoBarriers` | 634 | summary>是否自动插入屏障</summary> |
| `bool AutoClear` | 637 | summary>是否自动 clear</summary> |
| `RHIRenderPassExecutor(RHIDevice device, IRHICommandList cmdList,` | 639 |  |
| `void Begin(RHIRenderPassDesc desc)` | 650 | summary> |
| `void End()` | 696 | summary> |
| `void ClearColor(int index, float r, float g, float b, float a)` | 813 | summary> |
| `void ClearDepthStencil(bool clearDepth, bool clearStencil, float depth, uint stencil)` | 823 | summary> |
| `void Dispose()` | 830 |  |

#### `YamaEngine.RHI.RenderPassStats`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:841`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>RenderPass 统计</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalPasses` | 843 |  |
| `int TotalClears` | 844 |  |
| `override string ToString()` | 846 |  |

#### `YamaEngine.RHI.RenderPassScope`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:856`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / RenderPass scope：用 using 语法确保 render pass 正确结束。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RenderPassScope(RHIRenderPassExecutor executor, RHIRenderPassDesc desc)` | 860 |  |
| `void Dispose()` | 866 |  |

#### `YamaEngine.RHI.RenderPassExecutorExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:875`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / RHIRenderPassExecutor 的扩展方法。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RenderPassScope Scope(this RHIRenderPassExecutor executor, RHIRenderPassDesc desc)` | 878 | summary>创建一个 scope，用 using 确保 End 被调用。</summary> |

#### `YamaEngine.RHI.RenderPassSequence`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:893`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / RenderPass 序列管理器：管理一帧中的 render pass 序列。 / 支持 pass 之间的依赖分析和屏障优化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 901 | summary>pass 数量</summary> |
| `int CurrentIndex` | 904 | summary>当前 pass 索引</summary> |
| `RenderPassSequence(RHIRenderPassExecutor executor, RHIBarrierTracker barrierTracker = null)` | 906 |  |
| `RenderPassSequence Add(RHIRenderPassDesc desc, string name = null,` | 913 | summary>添加一个 pass。</summary> |
| `RenderPassSequence Reads(RHIResource resource)` | 928 | summary>标记 pass 读取的资源。</summary> |
| `RenderPassSequence Writes(RHIResource resource)` | 936 | summary>标记 pass 写入的资源。</summary> |
| `void Execute(IRHICommandList cmdList)` | 944 | summary>执行所有 pass。</summary> |
| `PassDependencyGraph AnalyzeDependencies()` | 956 | summary>分析 pass 之间的依赖关系。</summary> |
| `void Clear()` | 981 | summary>清空序列。</summary> |
| `void Dispose()` | 987 |  |
| `RHIRenderPassDesc Desc` | 994 |  |
| `string Name` | 995 |  |
| `Action<IRHICommandList> Callback` | 996 |  |
| `List<RHIResource> ReadResources` | 997 |  |
| `List<RHIResource> WrittenResources` | 998 |  |

#### `YamaEngine.RHI.PassDependencyGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:1003`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>Pass 依赖图</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NodeCount` | 1009 |  |
| `int EdgeCount` | 1010 |  |
| `PassDependencyGraph(int nodeCount)` | 1012 |  |
| `void AddEdge(int from, int to)` | 1017 |  |
| `List<int> TopologicalSort()` | 1026 | summary>拓扑排序。</summary> |
| `string ToDebugString()` | 1055 | summary>生成图的描述（用于调试）。</summary> |

#### `YamaEngine.RHI.IRHICommandList`

- 类别：`public partial interface`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:1072`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>命令列表扩展接口</summary>

#### `YamaEngine.RHI.RHIRenderTargetView`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:1083`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>RenderTarget view</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIResource Resource` | 1085 |  |
| `RHIFormat Format` | 1086 |  |

#### `YamaEngine.RHI.RHIDepthStencilView`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:1090`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>DepthStencil view</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIResource Resource` | 1092 |  |
| `RHIFormat Format` | 1093 |  |
| `bool ReadOnlyDepth` | 1094 |  |

#### `YamaEngine.RHI.RHIResourceUsage`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIRenderPassBuilder.cs:1107`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

### 源文件 `YamaEngine/RHI/RHIResourceTracker.cs`

该文件 557 行；下列 9 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Threading`

#### `YamaEngine.RHI.RHIResourceCategory`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIResourceTracker.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>资源类型分类。</summary>

#### `YamaEngine.RHI.RHIResourceEntry`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHIResourceTracker.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>资源跟踪条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong Id` | 57 |  |
| `RHIResource Resource` | 58 |  |
| `RHIResourceCategory Category` | 59 |  |
| `RHIResourceState State` | 60 |  |
| `string Name` | 61 |  |
| `ulong EstimatedSize` | 62 |  |
| `DateTime CreatedAt` | 63 |  |
| `long CreatedFrame` | 64 |  |
| `long LastUsedFrame` | 65 |  |
| `int RefCount` | 66 |  |
| `string StackTrace;  // 创建时的调用栈 (调试用)` | 67 |  |
| `ulong DeferredDestroyFrame;  // 多少帧后销毁` | 68 |  |

#### `YamaEngine.RHI.ResourceTrackerStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIResourceTracker.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>资源跟踪统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalResourcesCreated` | 74 |  |
| `int TotalResourcesDestroyed` | 75 |  |
| `int ActiveResources` | 76 |  |
| `int PendingDestroy` | 77 |  |
| `Dictionary<RHIResourceCategory, int> CountByCategory` | 78 |  |
| `ulong EstimatedTotalMemory` | 79 |  |
| `int LeakCount` | 80 |  |
| `override string ToString()` | 82 |  |

#### `YamaEngine.RHI.RHIResourceTracker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIResourceTracker.cs:108`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 资源跟踪器主类。全局唯一，跟踪所有 RHI 资源。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ref ResourceTrackerStats Stats` | 122 |  |
| `RHIResourceTracker(bool captureStackTraces = false)` | 124 |  |
| `ulong Register(RHIResource resource, RHIResourceCategory category,` | 134 | summary>注册资源。</summary> |
| `void Unregister(ulong id)` | 174 | summary>注销资源。</summary> |
| `void DestroyDeferred(RHIResource resource, ulong framesToWait = DefaultDeferredFrames)` | 192 | summary>延迟销毁资源 (等 GPU 完成)。</summary> |
| `void AddRef(ulong id)` | 207 | summary>增加引用计数。</summary> |
| `bool Release(ulong id)` | 217 | summary>减少引用计数。返回 true 表示应该销毁。</summary> |
| `void Touch(ulong id)` | 228 | summary>更新资源最后使用帧。</summary> |
| `void SetName(ulong id, string name)` | 238 | summary>设置资源名字。</summary> |
| `void TickFrame(long frameIndex, Action<RHIResource> destroyCallback)` | 248 | summary>每帧调用，处理 deferred destruction。</summary> |
| `RHIResourceEntry FindEntry(RHIResource resource)` | 280 | summary>查找资源条目。</summary> |
| `RHIResourceEntry GetEntry(ulong id)` | 294 | summary>查找资源条目 (按 id)。</summary> |
| `void DumpLeaks(System.IO.TextWriter writer)` | 303 | summary>dump 所有未释放的资源。</summary> |
| `ResourceTrackerStats GetStats()` | 322 | summary>获取统计。</summary> |
| `List<RHIResourceEntry> GetAllEntries()` | 325 | summary>获取所有条目 (snapshot)。</summary> |
| `void Clear()` | 331 | summary>清空所有跟踪 (慎用)。</summary> |
| `void Dispose()` | 340 |  |

#### `YamaEngine.RHI.RHIResourceSizeEstimator`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIResourceTracker.cs:357`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>资源大小估算器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ulong EstimateBufferSize(RHIBufferDesc desc)` | 360 | summary>估算 buffer 大小。</summary> |
| `static ulong EstimateTextureSize(RHITextureDesc desc)` | 363 | summary>估算 texture 大小。</summary> |
| `static ulong EstimateSamplerSize()` | 379 | summary>估算 sampler 大小 (粗略)。</summary> |
| `static ulong EstimateShaderSize(RHIShaderDesc desc)` | 382 | summary>估算 shader 大小。</summary> |
| `static ulong EstimatePipelineSize()` | 386 | summary>估算 pipeline 大小 (粗略)。</summary> |

#### `YamaEngine.RHI.RHIResourceNaming`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIResourceTracker.cs:394`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>资源命名 helper。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string GenerateDefaultName(RHIResourceCategory category, string suffix = null)` | 397 | summary>给资源生成默认名字。</summary> |
| `static void NameBatch(RHIResourceTracker tracker, RHIResource[] resources,` | 403 | summary>给一组资源批量命名。</summary> |

#### `YamaEngine.RHI.RHIResourceMonitor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIResourceTracker.cs:420`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>资源监控器。后台定时 dump 资源状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<ResourceTrackerStats> OnStatsUpdated` | 429 |  |
| `RHIResourceMonitor(RHIResourceTracker tracker, TimeSpan? interval = null)` | 431 |  |
| `ResourceTrackerStats[] GetHistory()` | 451 |  |
| `void Dispose()` | 456 |  |

#### `YamaEngine.RHI.RHIResourcePool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIResourceTracker.cs:470`
- 继承/泛型尾缀：`<TKey, TResource> : IDisposable where TResource : class`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 资源池。相同描述的资源复用，避免频繁创建销毁。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIResourcePool(Func<TKey, TResource> factory, Action<TResource> destroy,` | 479 |  |
| `TResource Acquire(TKey key)` | 487 |  |
| `void Release(TKey key, TResource resource)` | 503 |  |
| `int FreeCount(TKey key)` | 519 |  |
| `int CreatedCount(TKey key)` | 527 |  |
| `void Clear()` | 532 |  |
| `void Dispose()` | 543 |  |

#### `YamaEngine.RHI.RHIResourceTrackerVersion`

- 类别：`public static class`
- 声明位置：`YamaEngine/RHI/RHIResourceTracker.cs:550`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Version = "1.0.0"` | 552 |  |
| `const string Description = "YamaEngine RHI Resource Tracker (leak detection + deferred destruction)"` | 553 |  |

### 源文件 `YamaEngine/RHI/RHIResourceUploader.cs`

该文件 942 行；下列 9 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Text`, `System.Threading`

#### `YamaEngine.RHI.RHIResourceUploader`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIResourceUploader.cs:34`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 资源上传器：高层 API，负责把各种资源上传到 GPU。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong FrameUploadBudget` | 58 | summary>每帧上传预算（字节）</summary> |
| `ulong CurrentFrameUploadBytes` | 65 | summary>当前帧已上传字节数</summary> |
| `ref readonly UploadStats Stats` | 68 | summary>统计信息</summary> |
| `ref readonly UploadStats LastFrameStats` | 71 | summary>上一帧统计</summary> |
| `int PendingTaskCount` | 74 | summary>待处理任务数</summary> |
| `int InFlightTaskCount` | 86 | summary>在途任务数</summary> |
| `RHIResourceUploader(RHIDevice device, RHICopyEngine copyEngine,` | 92 |  |
| `void Dispose()` | 107 |  |
| `void BeginFrame(ulong frameIndex)` | 132 | summary>帧开始。</summary> |
| `void EndFrame()` | 142 | summary>帧结束，处理上传队列。</summary> |
| `void UploadBufferImmediate(RHIResource buffer, ulong offset,` | 158 | summary> |
| `void UploadTextureImmediate(RHIResource texture, int mip, int arraySlice,` | 170 | summary> |
| `void UploadTextureFullImmediate(RHIResource texture, ReadOnlySpan<byte> data,` | 183 | summary> |
| `long UploadBufferAsync(RHIResource buffer, ulong offset,` | 205 | summary> |
| `long UploadTextureAsync(RHIResource texture, int mip, int arraySlice,` | 232 | summary> |
| `long UploadTextureFullAsync(RHIResource texture, byte[] data,` | 265 | summary> |
| `bool CancelUpload(long taskId)` | 299 | summary> |
| `void GenerateMipmaps(RHIResource texture, int baseWidth, int baseHeight,` | 393 | summary> |

#### `YamaEngine.RHI.StreamingTextureState`

- 类别：`public struct`
- 声明位置：`YamaEngine/RHI/RHIResourceUploader.cs:414`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 流式纹理加载状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIResource Texture` | 416 |  |
| `int CurrentMipLevel` | 417 |  |
| `int TargetMipLevel` | 418 |  |
| `bool IsComplete` | 419 |  |
| `void StartStreamingTexture(RHIResource texture, byte[] fullData,` | 427 | summary> |
| `void UpdateStreamingTextures(byte[] fullData, int baseWidth, int baseHeight,` | 470 | summary> |
| `StreamingTextureState? GetStreamingState(RHIResource texture)` | 520 | summary> |
| `void WaitForCompletion()` | 534 | summary> |
| `bool WaitForTask(long taskId, int timeoutMs = -1)` | 557 | summary> |
| `string GenerateReport()` | 588 | summary>生成诊断报告。</summary> |
| `long Id` | 639 |  |
| `UploadTaskType Type` | 640 |  |
| `RHIResource DstResource` | 641 |  |
| `ulong DstOffset` | 642 |  |
| `int DstMip` | 643 |  |
| `int DstArraySlice` | 644 |  |
| `byte[] Data` | 645 |  |
| `int Width, Height` | 646 |  |
| `int MipLevels` | 647 |  |
| `RHIFormat Format` | 648 |  |
| `UploadPriority Priority` | 649 |  |
| `ulong EnqueueFrame` | 650 |  |
| `bool Completed` | 651 |  |

#### `YamaEngine.RHI.UploadPriority`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIResourceUploader.cs:656`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>上传优先级</summary>

#### `YamaEngine.RHI.UploadStats`

- 类别：`public class`
- 声明位置：`YamaEngine/RHI/RHIResourceUploader.cs:669`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>上传统计</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SyncUploadCount` | 671 |  |
| `int AsyncUploadCount` | 672 |  |
| `int CompletedTaskCount` | 673 |  |
| `int BudgetExceededCount` | 674 |  |
| `int CancelledUploadCount` | 675 |  |
| `int MipmapGenCount` | 676 |  |
| `int StreamingTextureCount` | 677 |  |
| `ulong TotalBytesUploaded` | 678 |  |
| `ulong TotalBytesQueued` | 679 |  |
| `void Reset()` | 681 |  |
| `void Copy(UploadStats other)` | 694 |  |
| `override string ToString()` | 707 |  |

#### `YamaEngine.RHI.UploadPriorityComparer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIResourceUploader.cs:721`
- 继承/泛型尾缀：`: IComparer<UploadPriority>`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 上传优先级比较器（高优先级先出队）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Compare(UploadPriority x, UploadPriority y)` | 723 |  |

#### `YamaEngine.RHI.PriorityQueue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIResourceUploader.cs:733`
- 继承/泛型尾缀：`<TElement, TPriority>`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 简单的优先级队列实现。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PriorityQueue()` | 738 |  |
| `PriorityQueue(IComparer<TPriority> comparer)` | 743 |  |
| `int Count` | 748 |  |
| `void Enqueue(TElement element, TPriority priority)` | 750 |  |
| `TElement Dequeue()` | 764 |  |
| `TElement Peek()` | 795 |  |
| `bool TryDequeue(out TElement element, out TPriority priority)` | 803 | summary>尝试取出最高优先级元素（不抛异常）。</summary> |
| `void Clear()` | 817 |  |

#### `YamaEngine.RHI.RHIResourceLoader`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/RHI/RHIResourceUploader.cs:830`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 资源加载器：负责从磁盘加载资源数据并上传到 GPU。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LoadedCount` | 838 | summary>已加载资源数</summary> |
| `RHIResourceLoader(RHIDevice device, RHIResourceUploader uploader)` | 840 |  |
| `long LoadTextureAsync(string path, RHIResource dstTexture,` | 849 | summary> |
| `long LoadMeshAsync(string path, RHIResource vertexBuffer, RHIResource indexBuffer,` | 872 | summary> |
| `LoadState GetLoadState(string path)` | 892 | summary>获取加载状态。</summary> |
| `void Update()` | 903 | summary>更新加载状态。在每帧调用。</summary> |
| `void Dispose()` | 908 |  |
| `string Path` | 918 |  |
| `ResourceType Type` | 919 |  |
| `RHIResource Resource` | 920 |  |
| `LoadState State` | 921 |  |

#### `YamaEngine.RHI.ResourceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIResourceUploader.cs:926`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>资源类型</summary>

#### `YamaEngine.RHI.LoadState`

- 类别：`public enum`
- 声明位置：`YamaEngine/RHI/RHIResourceUploader.cs:934`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>加载状态</summary>

