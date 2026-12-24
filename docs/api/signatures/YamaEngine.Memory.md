# 签名倒排索引 · `YamaEngine.Memory`

> 222 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 222 |
| 不同成员名 | 151 |
| 涉及类型 | 25 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AdvanceFrame` | `ConstantBufferHeap` | `void AdvanceFrame()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 144 |
| `AdvanceFrame` | `GpuHeapManager` | `void AdvanceFrame()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 659 |
| `AdvanceFrame` | `ShaderResourceDescriptorHeap` | `void AdvanceFrame()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 446 |
| `AlignUp` | `AlignmentHelper` | `static int AlignUp(int size, int alignment)` | `YamaEngine/Memory/MemoryAllocator.cs` | 54 |
| `AlignUp` | `AlignmentHelper` | `static long AlignUp(long size, long alignment)` | `YamaEngine/Memory/MemoryAllocator.cs` | 60 |
| `AlignUp` | `AlignmentHelper` | `static IntPtr AlignUp(IntPtr address, int alignment)` | `YamaEngine/Memory/MemoryAllocator.cs` | 66 |
| `Allocate` | `ArenaAllocator` | `IntPtr Allocate(int size)` | `YamaEngine/Memory/MemoryAllocator.cs` | 192 |
| `Allocate` | `ConstantBufferHeap` | `IntPtr Allocate(int size)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 81 |
| `Allocate` | `FrameAllocator` | `IntPtr Allocate(int sizeInBytes, int alignment = 16)` | `YamaEngine/Memory/ObjectPool.cs` | 206 |
| `Allocate` | `PoolAllocator` | `IntPtr Allocate(int size)` | `YamaEngine/Memory/MemoryAllocator.cs` | 456 |
| `Allocate` | `ScopeAllocator` | `Span<byte> Allocate(int size)` | `YamaEngine/Memory/ObjectPool.cs` | 342 |
| `Allocate` | `ScratchAllocator` | `IntPtr Allocate(int size)` | `YamaEngine/Memory/MemoryAllocator.cs` | 628 |
| `Allocate` | `ShaderResourceDescriptorHeap` | `DescriptorHandle Allocate()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 345 |
| `Allocate` | `ShaderResourceDescriptorHeap` | `DescriptorHandle[] Allocate(int count)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 362 |
| `Allocate` | `ThreadSafePoolAllocator` | `IntPtr Allocate()` | `YamaEngine/Memory/MemoryAllocator.cs` | 1137 |
| `AllocateZeroed` | `ArenaAllocator` | `IntPtr AllocateZeroed(int size)` | `YamaEngine/Memory/MemoryAllocator.cs` | 229 |
| `AllocatedCount` | `ShaderResourceDescriptorHeap` | `int AllocatedCount` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 300 |
| `AllocationCount` | `MemoryStats` | `long AllocationCount` | `YamaEngine/Memory/MemoryAllocator.cs` | 824 |
| `ArenaAllocator` | `ArenaAllocator` | `ArenaAllocator(int capacity, int alignment = 16)` | `YamaEngine/Memory/MemoryAllocator.cs` | 177 |
| `AsMemory` | `SafeMemoryHandle` | `unsafe Memory<byte> AsMemory()` | `YamaEngine/Memory/MemoryAllocator.cs` | 129 |
| `AsSpan` | `ArenaAllocator` | `unsafe Span<byte> AsSpan()` | `YamaEngine/Memory/MemoryAllocator.cs` | 284 |
| `AsSpan` | `SafeMemoryHandle` | `unsafe Span<byte> AsSpan()` | `YamaEngine/Memory/MemoryAllocator.cs` | 123 |
| `AvailableBlocks` | `MemoryPool` | `int AvailableBlocks` | `YamaEngine/Memory/ObjectPool.cs` | 284 |
| `AvailableBlocks` | `ThreadSafePoolAllocator` | `int AvailableBlocks` | `YamaEngine/Memory/MemoryAllocator.cs` | 1104 |
| `AvailableBytes` | `ArenaAllocator` | `int AvailableBytes` | `YamaEngine/Memory/MemoryAllocator.cs` | 167 |
| `AvailableBytes` | `ScratchAllocator` | `int AvailableBytes` | `YamaEngine/Memory/MemoryAllocator.cs` | 611 |
| `AvailableBytes` | `StackAllocator` | `int AvailableBytes` | `YamaEngine/Memory/MemoryAllocator.cs` | 702 |
| `AvailableCount` | `ObjectPool` | `int AvailableCount` | `YamaEngine/Memory/ObjectPool.cs` | 46 |
| `AvailableCount` | `ShaderResourceDescriptorHeap` | `int AvailableCount` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 303 |
| `AvailableThisFrame` | `ConstantBufferHeap` | `int AvailableThisFrame` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 36 |
| `BasePtr` | `PoolAllocator` | `readonly IntPtr BasePtr` | `YamaEngine/Memory/MemoryAllocator.cs` | 368 |
| `BindForFrame` | `ShaderResourceDescriptorHeap` | `void BindForFrame(DescriptorHandle handle)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 430 |
| `BlockCount` | `PoolAllocator` | `readonly int BlockCount` | `YamaEngine/Memory/MemoryAllocator.cs` | 367 |
| `BlockSize` | `MemoryPool` | `int BlockSize` | `YamaEngine/Memory/ObjectPool.cs` | 283 |
| `BlockSize` | `PoolAllocator` | `readonly int BlockSize` | `YamaEngine/Memory/MemoryAllocator.cs` | 366 |
| `BlockSize` | `ThreadSafePoolAllocator` | `int BlockSize` | `YamaEngine/Memory/MemoryAllocator.cs` | 1103 |
| `Bucket` | `PoolAllocator` | `Bucket(int blockSize, int blockCount, IntPtr basePtr)` | `YamaEngine/Memory/MemoryAllocator.cs` | 370 |
| `BucketCount` | `PoolAllocator` | `int BucketCount` | `YamaEngine/Memory/MemoryAllocator.cs` | 391 |
| `CacheHitCount` | `ShaderResourceDescriptorHeap` | `long CacheHitCount` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 306 |
| `CacheMissCount` | `ShaderResourceDescriptorHeap` | `long CacheMissCount` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 309 |
| `Capacity` | `ArenaAllocator` | `int Capacity` | `YamaEngine/Memory/MemoryAllocator.cs` | 164 |
| `Capacity` | `FrameAllocator` | `int Capacity` | `YamaEngine/Memory/ObjectPool.cs` | 176 |
| `Capacity` | `ObjectPool` | `int Capacity` | `YamaEngine/Memory/ObjectPool.cs` | 47 |
| `Capacity` | `ScratchAllocator` | `int Capacity` | `YamaEngine/Memory/MemoryAllocator.cs` | 610 |
| `Capacity` | `StackAllocator` | `int Capacity` | `YamaEngine/Memory/MemoryAllocator.cs` | 701 |
| `Clear` | `MemoryBlock` | `void Clear()` | `YamaEngine/Memory/MemoryAllocator.cs` | 29 |
| `Clear` | `MemoryPool` | `void Clear()` | `YamaEngine/Memory/ObjectPool.cs` | 321 |
| `Clear` | `ObjectPool` | `void Clear()` | `YamaEngine/Memory/ObjectPool.cs` | 108 |
| `Clear` | `RootSignatureBinding` | `void Clear()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 585 |
| `Clear` | `StructPool` | `void Clear()` | `YamaEngine/Memory/ObjectPool.cs` | 159 |
| `Clear` | `ThreadLocalPool` | `void Clear()` | `YamaEngine/Memory/ObjectPool.cs` | 388 |
| `Commit` | `RootSignatureBinding` | `void Commit()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 595 |
| `ConstantBufferHeap` | `ConstantBufferHeap` | `ConstantBufferHeap(int heapSizePerFrame = 2 * 1024 * 1024, int bufferCount = 3)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 55 |
| `ConstantBufferHeap` | `GpuHeapManager` | `ConstantBufferHeap ConstantBufferHeap` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 627 |
| `Count` | `LockFreeStack` | `int Count` | `YamaEngine/Memory/MemoryAllocator.cs` | 1068 |
| `CreateFrameArena` | `MemoryManager` | `static ArenaAllocator CreateFrameArena(int capacity = 16 * 1024 * 1024)` | `YamaEngine/Memory/MemoryAllocator.cs` | 1213 |
| `CreateScratch` | `MemoryManager` | `static ScratchAllocator CreateScratch(int capacity = 4 * 1024 * 1024)` | `YamaEngine/Memory/MemoryAllocator.cs` | 1221 |
| `CreateStack` | `MemoryManager` | `static StackAllocator CreateStack(int capacity = 2 * 1024 * 1024)` | `YamaEngine/Memory/MemoryAllocator.cs` | 1229 |
| `CreateThreadSafePool` | `MemoryManager` | `static ThreadSafePoolAllocator CreateThreadSafePool(int blockSize, int count = 4096)` | `YamaEngine/Memory/MemoryAllocator.cs` | 1237 |
| `CurrentFrameIndex` | `ConstantBufferHeap` | `int CurrentFrameIndex` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 45 |
| `CurrentUsage` | `MemoryStats` | `long CurrentUsage` | `YamaEngine/Memory/MemoryAllocator.cs` | 818 |
| `DefaultBucketSizes` | `PoolAllocator` | `static readonly int[] DefaultBucketSizes =` | `YamaEngine/Memory/MemoryAllocator.cs` | 359 |
| `DefaultPool` | `MemoryManager` | `static PoolAllocator DefaultPool` | `YamaEngine/Memory/MemoryAllocator.cs` | 1192 |
| `DescriptorHandle` | `DescriptorHandle` | `DescriptorHandle(int heapIndex, int indexInHeap, long gpuAddress = 0)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 236 |
| `Dispose` | `ArenaAllocator` | `void Dispose()` | `YamaEngine/Memory/MemoryAllocator.cs` | 289 |
| `Dispose` | `ConstantBufferHeap` | `void Dispose()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 177 |
| `Dispose` | `FrameAllocator` | `void Dispose()` | `YamaEngine/Memory/ObjectPool.cs` | 265 |
| `Dispose` | `GpuHeapManager` | `void Dispose()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 680 |
| `Dispose` | `ObjectPool` | `void Dispose()` | `YamaEngine/Memory/ObjectPool.cs` | 113 |
| `Dispose` | `PoolAllocator` | `void Dispose()` | `YamaEngine/Memory/MemoryAllocator.cs` | 576 |
| `Dispose` | `RootSignatureBinding` | `void Dispose()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 597 |
| `Dispose` | `ScopeAllocator` | `void Dispose()` | `YamaEngine/Memory/ObjectPool.cs` | 352 |
| `Dispose` | `ScratchAllocator` | `void Dispose()` | `YamaEngine/Memory/MemoryAllocator.cs` | 670 |
| `Dispose` | `ShaderResourceDescriptorHeap` | `void Dispose()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 502 |
| `Dispose` | `StackAllocator` | `void Dispose()` | `YamaEngine/Memory/MemoryAllocator.cs` | 774 |
| `Dispose` | `ThreadSafePoolAllocator` | `void Dispose()` | `YamaEngine/Memory/MemoryAllocator.cs` | 1166 |
| `DisposeCurrent` | `ThreadLocalArena` | `static void DisposeCurrent()` | `YamaEngine/Memory/MemoryAllocator.cs` | 340 |
| `EngineArrayPool` | `EngineArrayPool` | `EngineArrayPool(MemoryCategory category = MemoryCategory.General)` | `YamaEngine/Memory/MemoryAllocator.cs` | 957 |
| `Equals` | `DescriptorHandle` | `bool Equals(DescriptorHandle other)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 245 |
| `Equals` | `DescriptorHandle` | `override bool Equals(object? obj)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 248 |
| `EvictLRU` | `ShaderResourceDescriptorHeap` | `bool EvictLRU(int count)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 457 |
| `FrameAllocator` | `FrameAllocator` | `FrameAllocator(int initialSize = 1024 * 1024, int maxPerFrame = 256 * 1024)` | `YamaEngine/Memory/ObjectPool.cs` | 179 |
| `FrameCount` | `ConstantBufferHeap` | `int FrameCount` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 48 |
| `FrameEnd` | `FrameAllocator` | `void FrameEnd()` | `YamaEngine/Memory/ObjectPool.cs` | 197 |
| `FrameStart` | `FrameAllocator` | `void FrameStart()` | `YamaEngine/Memory/ObjectPool.cs` | 188 |
| `Free` | `PoolAllocator` | `void Free(IntPtr ptr)` | `YamaEngine/Memory/MemoryAllocator.cs` | 490 |
| `Free` | `ThreadSafePoolAllocator` | `void Free(IntPtr userPtr)` | `YamaEngine/Memory/MemoryAllocator.cs` | 1151 |
| `FreeCount` | `MemoryStats` | `long FreeCount` | `YamaEngine/Memory/MemoryAllocator.cs` | 827 |
| `FreeSpace` | `FrameAllocator` | `int FreeSpace` | `YamaEngine/Memory/ObjectPool.cs` | 177 |
| `FreeToMarker` | `ArenaAllocator` | `void FreeToMarker(int marker)` | `YamaEngine/Memory/MemoryAllocator.cs` | 274 |
| `FreeToMarker` | `ScratchAllocator` | `void FreeToMarker(int marker)` | `YamaEngine/Memory/MemoryAllocator.cs` | 648 |
| `Get` | `ObjectPool` | `T Get()` | `YamaEngine/Memory/ObjectPool.cs` | 66 |
| `Get` | `StructPool` | `T Get()` | `YamaEngine/Memory/ObjectPool.cs` | 139 |
| `Get` | `ThreadLocalPool` | `T Get()` | `YamaEngine/Memory/ObjectPool.cs` | 372 |
| `GetAllFrameStats` | `ConstantBufferHeap` | `(int FrameIndex, int Used, int Available)[] GetAllFrameStats()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 163 |
| `GetBucketStats` | `PoolAllocator` | `(int BucketSize, int BlockCount, int FreeCount)[] GetBucketStats()` | `YamaEngine/Memory/MemoryAllocator.cs` | 525 |
| `GetCacheStats` | `ShaderResourceDescriptorHeap` | `(int CacheSize, long Hits, long Misses, float HitRate) GetCacheStats()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 478 |
| `GetCategoryStats` | `MemoryStats` | `(MemoryCategory Category, long Allocated, long Freed, long Current, long Peak)[] GetCategoryStats()` | `YamaEngine/Memory/MemoryAllocator.cs` | 885 |
| `GetCurrentHeapBase` | `ConstantBufferHeap` | `IntPtr GetCurrentHeapBase()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 130 |
| `GetFrameArena` | `ThreadLocalArena` | `static ArenaAllocator GetFrameArena(int capacity = 16 * 1024 * 1024, int alignment = 16)` | `YamaEngine/Memory/MemoryAllocator.cs` | 322 |
| `GetFrameBindings` | `ShaderResourceDescriptorHeap` | `ReadOnlySpan<DescriptorHandle> GetFrameBindings()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 438 |
| `GetFrameStats` | `ConstantBufferHeap` | `(int FrameIndex, int Used, int Available) GetFrameStats(int frameIndex)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 153 |
| `GetGpuVirtualAddress` | `ConstantBufferHeap` | `long GetGpuVirtualAddress(int offset)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 135 |
| `GetHashCode` | `DescriptorHandle` | `override int GetHashCode()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 249 |
| `GetMarker` | `ArenaAllocator` | `int GetMarker()` | `YamaEngine/Memory/MemoryAllocator.cs` | 266 |
| `GetMarker` | `ScratchAllocator` | `int GetMarker()` | `YamaEngine/Memory/MemoryAllocator.cs` | 643 |
| `GetOrCreateDescriptor` | `ShaderResourceDescriptorHeap` | `DescriptorHandle GetOrCreateDescriptor(Guid resourceId, DescriptorType type)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 381 |
| `GetRootDescriptor` | `RootSignatureBinding` | `DescriptorHandle GetRootDescriptor(int slot)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 575 |
| `GetSpanFromMarker` | `ScratchAllocator` | `unsafe Span<byte> GetSpanFromMarker(int marker)` | `YamaEngine/Memory/MemoryAllocator.cs` | 658 |
| `GetStats` | `GpuHeapManager` | `string GetStats()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 670 |
| `GetTopMarker` | `StackAllocator` | `int GetTopMarker()` | `YamaEngine/Memory/MemoryAllocator.cs` | 744 |
| `GpuHeapManager` | `GpuHeapManager` | `GpuHeapManager(` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 644 |
| `Handle` | `ShaderResourceDescriptorHeap` | `DescriptorHandle Handle` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 274 |
| `HeapAlignment` | `ConstantBufferHeap` | `const int HeapAlignment = 64 * 1024` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 24 |
| `HeapIndex` | `DescriptorHandle` | `int HeapIndex` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 230 |
| `HeapSize` | `ConstantBufferHeap` | `int HeapSize` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 39 |
| `HeapType` | `ShaderResourceDescriptorHeap` | `DescriptorType HeapType` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 312 |
| `IndexInHeap` | `DescriptorHandle` | `int IndexInHeap` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 231 |
| `Instance` | `MemoryStats` | `static MemoryStats Instance` | `YamaEngine/Memory/MemoryAllocator.cs` | 798 |
| `Invalid` | `DescriptorHandle` | `static DescriptorHandle Invalid` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 243 |
| `IsAligned` | `AlignmentHelper` | `static bool IsAligned(IntPtr address, int alignment)` | `YamaEngine/Memory/MemoryAllocator.cs` | 73 |
| `IsAllocated` | `MemoryBlock` | `bool IsAllocated` | `YamaEngine/Memory/MemoryAllocator.cs` | 20 |
| `IsDirty` | `RootSignatureBinding` | `bool IsDirty` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 531 |
| `IsPowerOfTwo` | `AlignmentHelper` | `static bool IsPowerOfTwo(int value)` | `YamaEngine/Memory/MemoryAllocator.cs` | 79 |
| `IsValid` | `DescriptorHandle` | `bool IsValid` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 234 |
| `LastAccessFrame` | `ShaderResourceDescriptorHeap` | `long LastAccessFrame` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 275 |
| `MaxDescriptors` | `ShaderResourceDescriptorHeap` | `int MaxDescriptors` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 297 |
| `MaxRootParameters` | `RootSignatureBinding` | `int MaxRootParameters` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 530 |
| `MemoryBlock` | `MemoryBlock` | `MemoryBlock(IntPtr pointer, int size)` | `YamaEngine/Memory/MemoryAllocator.cs` | 22 |
| `MemoryPool` | `MemoryPool` | `MemoryPool(int blockSize, int maxBlocks = 1024)` | `YamaEngine/Memory/ObjectPool.cs` | 287 |
| `MemoryStats` | `MemoryStats` | `MemoryStats()` | `YamaEngine/Memory/MemoryAllocator.cs` | 829 |
| `MinAllocationGranularity` | `ConstantBufferHeap` | `const int MinAllocationGranularity = 256` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 21 |
| `Next` | `LockFreeStack` | `Node? Next` | `YamaEngine/Memory/MemoryAllocator.cs` | 1031 |
| `NextPowerOfTwo` | `AlignmentHelper` | `static int NextPowerOfTwo(int value)` | `YamaEngine/Memory/MemoryAllocator.cs` | 85 |
| `Node` | `LockFreeStack` | `Node(IntPtr value)` | `YamaEngine/Memory/MemoryAllocator.cs` | 1032 |
| `Null` | `SafeMemoryHandle` | `static SafeMemoryHandle Null` | `YamaEngine/Memory/MemoryAllocator.cs` | 141 |
| `ObjectPool` | `ObjectPool` | `ObjectPool(Func<T> factory, Action<T>? onReset = null, Action<T>? onGet = null, int capacity = 0)` | `YamaEngine/Memory/ObjectPool.cs` | 57 |
| `PeakUsage` | `MemoryStats` | `long PeakUsage` | `YamaEngine/Memory/MemoryAllocator.cs` | 821 |
| `Pointer` | `MemoryBlock` | `IntPtr Pointer` | `YamaEngine/Memory/MemoryAllocator.cs` | 18 |
| `PoolAllocator` | `PoolAllocator` | `PoolAllocator(int[]? bucketSizes = null, int blocksPerBucket = 1024)` | `YamaEngine/Memory/MemoryAllocator.cs` | 404 |
| `Pop` | `LockFreeStack` | `IntPtr Pop()` | `YamaEngine/Memory/MemoryAllocator.cs` | 1053 |
| `Pop` | `StackAllocator` | `void Pop(int size)` | `YamaEngine/Memory/MemoryAllocator.cs` | 749 |
| `PopLast` | `StackAllocator` | `void PopLast(int size)` | `YamaEngine/Memory/MemoryAllocator.cs` | 769 |
| `PopToMarker` | `StackAllocator` | `void PopToMarker(int marker)` | `YamaEngine/Memory/MemoryAllocator.cs` | 759 |
| `Prewarm` | `MemoryPool` | `void Prewarm(int count)` | `YamaEngine/Memory/ObjectPool.cs` | 310 |
| `Prewarm` | `ObjectPool` | `void Prewarm(int count)` | `YamaEngine/Memory/ObjectPool.cs` | 96 |
| `Push` | `LockFreeStack` | `void Push(IntPtr value)` | `YamaEngine/Memory/MemoryAllocator.cs` | 1040 |
| `Push` | `StackAllocator` | `IntPtr Push(int size)` | `YamaEngine/Memory/MemoryAllocator.cs` | 719 |
| `RecordAlloc` | `MemoryStats` | `void RecordAlloc(long size, MemoryCategory category = MemoryCategory.General)` | `YamaEngine/Memory/MemoryAllocator.cs` | 837 |
| `RecordFree` | `MemoryStats` | `void RecordFree(long size, MemoryCategory category = MemoryCategory.General)` | `YamaEngine/Memory/MemoryAllocator.cs` | 867 |
| `ReleaseDescriptor` | `ShaderResourceDescriptorHeap` | `void ReleaseDescriptor(Guid resourceId)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 415 |
| `ReleaseHandle` | `SafeMemoryHandle` | `override bool ReleaseHandle()` | `YamaEngine/Memory/MemoryAllocator.cs` | 135 |
| `Rent` | `EngineArrayPool` | `T[] Rent(int minimumLength)` | `YamaEngine/Memory/MemoryAllocator.cs` | 966 |
| `Rent` | `MemoryPool` | `byte[] Rent()` | `YamaEngine/Memory/ObjectPool.cs` | 293 |
| `RentCount` | `EngineArrayPool` | `long RentCount` | `YamaEngine/Memory/MemoryAllocator.cs` | 949 |
| `Reset` | `ArenaAllocator` | `void Reset()` | `YamaEngine/Memory/MemoryAllocator.cs` | 258 |
| `Reset` | `FrameAllocator` | `void Reset()` | `YamaEngine/Memory/ObjectPool.cs` | 256 |
| `Reset` | `MemoryStats` | `void Reset()` | `YamaEngine/Memory/MemoryAllocator.cs` | 908 |
| `Reset` | `ScratchAllocator` | `void Reset()` | `YamaEngine/Memory/MemoryAllocator.cs` | 668 |
| `Reset` | `ShaderResourceDescriptorHeap` | `void Reset()` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 491 |
| `ResetCurrent` | `ThreadLocalArena` | `static void ResetCurrent()` | `YamaEngine/Memory/MemoryAllocator.cs` | 332 |
| `ResourceId` | `ShaderResourceDescriptorHeap` | `Guid ResourceId` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 273 |
| `Return` | `EngineArrayPool` | `void Return(T[] array, bool clearArray = false)` | `YamaEngine/Memory/MemoryAllocator.cs` | 978 |
| `Return` | `MemoryPool` | `void Return(byte[] block)` | `YamaEngine/Memory/ObjectPool.cs` | 302 |
| `Return` | `ObjectPool` | `void Return(T obj)` | `YamaEngine/Memory/ObjectPool.cs` | 83 |
| `Return` | `StructPool` | `void Return(T item)` | `YamaEngine/Memory/ObjectPool.cs` | 150 |
| `Return` | `ThreadLocalPool` | `void Return(T obj)` | `YamaEngine/Memory/ObjectPool.cs` | 381 |
| `ReturnCount` | `EngineArrayPool` | `long ReturnCount` | `YamaEngine/Memory/MemoryAllocator.cs` | 952 |
| `RootBinding` | `GpuHeapManager` | `RootSignatureBinding RootBinding` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 639 |
| `RootSignatureBinding` | `RootSignatureBinding` | `RootSignatureBinding(int maxRootParameters = 64)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 533 |
| `SafeMemoryHandle` | `SafeMemoryHandle` | `SafeMemoryHandle(int size)` | `YamaEngine/Memory/MemoryAllocator.cs` | 109 |
| `SafeMemoryHandle` | `SafeMemoryHandle` | `SafeMemoryHandle(IntPtr existingHandle, int size, bool ownsHandle)` | `YamaEngine/Memory/MemoryAllocator.cs` | 116 |
| `SamplerHeap` | `GpuHeapManager` | `ShaderResourceDescriptorHeap SamplerHeap` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 636 |
| `ScopeAllocator` | `ScopeAllocator` | `ScopeAllocator(Span<byte> buffer)` | `YamaEngine/Memory/ObjectPool.cs` | 336 |
| `ScratchAllocator` | `ScratchAllocator` | `ScratchAllocator(int capacity = 4 * 1024 * 1024, int alignment = 16)` | `YamaEngine/Memory/MemoryAllocator.cs` | 613 |
| `SetDescriptorHeaps` | `RootSignatureBinding` | `void SetDescriptorHeaps(params ShaderResourceDescriptorHeap[] heaps)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 546 |
| `SetRootDescriptor` | `RootSignatureBinding` | `void SetRootDescriptor(int slot, DescriptorHandle handle)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 555 |
| `SetRootDescriptorTable` | `RootSignatureBinding` | `void SetRootDescriptorTable(int slot, DescriptorHandle baseHandle, int count)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 567 |
| `ShaderResourceDescriptorHeap` | `ShaderResourceDescriptorHeap` | `ShaderResourceDescriptorHeap(` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 320 |
| `Size` | `MemoryBlock` | `int Size` | `YamaEngine/Memory/MemoryAllocator.cs` | 19 |
| `Size` | `SafeMemoryHandle` | `int Size` | `YamaEngine/Memory/MemoryAllocator.cs` | 107 |
| `SrvHeap` | `GpuHeapManager` | `ShaderResourceDescriptorHeap SrvHeap` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 630 |
| `StackAllocator` | `StackAllocator` | `StackAllocator(int capacity = 2 * 1024 * 1024, int alignment = 16)` | `YamaEngine/Memory/MemoryAllocator.cs` | 704 |
| `Stats` | `MemoryManager` | `static MemoryStats Stats` | `YamaEngine/Memory/MemoryAllocator.cs` | 1208 |
| `StructPool` | `StructPool` | `StructPool(int capacity, Func<T> factory)` | `YamaEngine/Memory/ObjectPool.cs` | 131 |
| `T` | `SharedListPool` | `static List<T> Get<T>()` | `YamaEngine/Memory/ObjectPool.cs` | 405 |
| `ThreadLocalPool` | `ThreadLocalPool` | `ThreadLocalPool(Func<T>? factory = null)` | `YamaEngine/Memory/ObjectPool.cs` | 367 |
| `ThreadSafePoolAllocator` | `ThreadSafePoolAllocator` | `ThreadSafePoolAllocator(int blockSize, int blockCount = 4096)` | `YamaEngine/Memory/MemoryAllocator.cs` | 1108 |
| `Tier1MaxDescriptors` | `ShaderResourceDescriptorHeap` | `const int Tier1MaxDescriptors = 64` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 265 |
| `Tier2MaxDescriptors` | `ShaderResourceDescriptorHeap` | `const int Tier2MaxDescriptors = 1_000_000` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 268 |
| `ToString` | `MemoryStats` | `override string ToString()` | `YamaEngine/Memory/MemoryAllocator.cs` | 923 |
| `TotalAllocated` | `FrameAllocator` | `int TotalAllocated` | `YamaEngine/Memory/ObjectPool.cs` | 175 |
| `TotalAllocated` | `MemoryStats` | `long TotalAllocated` | `YamaEngine/Memory/MemoryAllocator.cs` | 812 |
| `TotalAllocatedBlocks` | `MemoryPool` | `int TotalAllocatedBlocks` | `YamaEngine/Memory/ObjectPool.cs` | 285 |
| `TotalAllocations` | `PoolAllocator` | `long TotalAllocations` | `YamaEngine/Memory/MemoryAllocator.cs` | 394 |
| `TotalAllocations` | `ThreadSafePoolAllocator` | `long TotalAllocations` | `YamaEngine/Memory/MemoryAllocator.cs` | 1105 |
| `TotalBytesRented` | `EngineArrayPool` | `long TotalBytesRented` | `YamaEngine/Memory/MemoryAllocator.cs` | 955 |
| `TotalCreated` | `ObjectPool` | `int TotalCreated` | `YamaEngine/Memory/ObjectPool.cs` | 48 |
| `TotalFreed` | `MemoryStats` | `long TotalFreed` | `YamaEngine/Memory/MemoryAllocator.cs` | 815 |
| `TotalFrees` | `PoolAllocator` | `long TotalFrees` | `YamaEngine/Memory/MemoryAllocator.cs` | 397 |
| `TotalFrees` | `ThreadSafePoolAllocator` | `long TotalFrees` | `YamaEngine/Memory/MemoryAllocator.cs` | 1106 |
| `Type` | `ShaderResourceDescriptorHeap` | `DescriptorType Type` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 276 |
| `UavHeap` | `GpuHeapManager` | `ShaderResourceDescriptorHeap UavHeap` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 633 |
| `UsedBytes` | `ArenaAllocator` | `int UsedBytes` | `YamaEngine/Memory/MemoryAllocator.cs` | 161 |
| `UsedBytes` | `ScratchAllocator` | `int UsedBytes` | `YamaEngine/Memory/MemoryAllocator.cs` | 609 |
| `UsedBytes` | `StackAllocator` | `int UsedBytes` | `YamaEngine/Memory/MemoryAllocator.cs` | 700 |
| `UsedThisFrame` | `ConstantBufferHeap` | `int UsedThisFrame` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 42 |
| `Using` | `EngineArrayPool` | `void Using(int minimumLength, Action<T[]> action)` | `YamaEngine/Memory/MemoryAllocator.cs` | 989 |
| `Utilization` | `ArenaAllocator` | `float Utilization` | `YamaEngine/Memory/MemoryAllocator.cs` | 170 |
| `Value` | `LockFreeStack` | `IntPtr Value` | `YamaEngine/Memory/MemoryAllocator.cs` | 1030 |
| `category` | `MemoryManager` | `static EngineArrayPool<T> CreateArrayPool<T>(MemoryCategory category = MemoryCategory.General)` | `YamaEngine/Memory/MemoryAllocator.cs` | 1245 |
| `func` | `EngineArrayPool` | `TResult Using<TResult>(int minimumLength, Func<T[], TResult> func)` | `YamaEngine/Memory/MemoryAllocator.cs` | 1005 |
| `list` | `SharedListPool` | `static void Return<T>(List<T> list)` | `YamaEngine/Memory/ObjectPool.cs` | 411 |
| `operator` | `DescriptorHandle` | `static bool operator ==(DescriptorHandle a, DescriptorHandle b)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 250 |
| `operator` | `DescriptorHandle` | `static bool operator !=(DescriptorHandle a, DescriptorHandle b)` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 251 |
| `unmanaged` | `ArenaAllocator` | `unsafe ref T Allocate<T>() where T : unmanaged` | `YamaEngine/Memory/MemoryAllocator.cs` | 240 |
| `unmanaged` | `ArenaAllocator` | `unsafe IntPtr AllocateArray<T>(int count) where T : unmanaged` | `YamaEngine/Memory/MemoryAllocator.cs` | 250 |
| `unmanaged` | `ConstantBufferHeap` | `unsafe IntPtr AllocateAndCopy<T>(ref T data) where T : unmanaged` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 99 |
| `unmanaged` | `ConstantBufferHeap` | `IntPtr AllocateAndCopyArray<T>(T[] data) where T : unmanaged` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 110 |
| `unmanaged` | `FrameAllocator` | `IntPtr AllocateStruct<T>(in T data) where T : unmanaged` | `YamaEngine/Memory/ObjectPool.cs` | 247 |
| `unmanaged` | `StackAllocator` | `unsafe ref T Push<T>() where T : unmanaged` | `YamaEngine/Memory/MemoryAllocator.cs` | 734 |
| `描述符地址` | `DescriptorHandle` | `long GpuAddress;  // 模拟 GPU 描述符地址` | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 232 |
