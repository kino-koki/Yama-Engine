# API 参考 · Memory

> 源码目录 `Memory` 下 3 个 C# 文件、29 个类型声明、222 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 29 |
| 公开/受保护成员 | 222 |
| 带 XML/行注释的类型 | 26 |
| 源码行数（含注释与空行） | 2380 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Memory` — 29 个类型

## 类型与成员

### 源文件 `YamaEngine/Memory/MemoryAllocator.cs`

该文件 1251 行；下列 14 个类型声明。
文件级 using（5）：`System`, `System.Collections.Concurrent`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Threading`

#### `YamaEngine.Memory.MemoryBlock`

- 类别：`public struct`
- 声明位置：`YamaEngine/Memory/MemoryAllocator.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 连续内存块描述 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IntPtr Pointer` | 18 |  |
| `int Size` | 19 |  |
| `bool IsAllocated` | 20 |  |
| `MemoryBlock(IntPtr pointer, int size)` | 22 |  |
| `void Clear()` | 29 |  |

#### `YamaEngine.Memory.MemoryCategory`

- 类别：`public enum`
- 声明位置：`YamaEngine/Memory/MemoryAllocator.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 内存分配类别，用于统计追踪 / /summary>

#### `YamaEngine.Memory.AlignmentHelper`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Memory/MemoryAllocator.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Memory`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int AlignUp(int size, int alignment)` | 54 |  |
| `static long AlignUp(long size, long alignment)` | 60 |  |
| `static IntPtr AlignUp(IntPtr address, int alignment)` | 66 |  |
| `static bool IsAligned(IntPtr address, int alignment)` | 73 |  |
| `static bool IsPowerOfTwo(int value)` | 79 |  |
| `static int NextPowerOfTwo(int value)` | 85 |  |

#### `YamaEngine.Memory.SafeMemoryHandle`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Memory/MemoryAllocator.cs:105`
- 继承/泛型尾缀：`: SafeHandleZeroOrMinusOneIsInvalid`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / SafeHandle 包装的内存块，确保 Dispose 时释放非托管内存 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Size` | 107 |  |
| `SafeMemoryHandle(int size)` | 109 |  |
| `SafeMemoryHandle(IntPtr existingHandle, int size, bool ownsHandle)` | 116 |  |
| `unsafe Span<byte> AsSpan()` | 123 |  |
| `unsafe Memory<byte> AsMemory()` | 129 |  |
| `override bool ReleaseHandle()` | 135 |  |
| `static SafeMemoryHandle Null` | 141 |  |

#### `YamaEngine.Memory.ArenaAllocator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Memory/MemoryAllocator.cs:152`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 线性（Bump Pointer）分配器。 / 分配 O(1)，释放只能批量 Reset，适用于每帧临时分配（渲染命令、物理碰撞检测等）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int UsedBytes` | 161 | summary>当前已使用字节数</summary> |
| `int Capacity` | 164 | summary>总容量</summary> |
| `int AvailableBytes` | 167 | summary>剩余可用字节数</summary> |
| `float Utilization` | 170 | summary>使用率 0~1</summary> |
| `ArenaAllocator(int capacity, int alignment = 16)` | 177 | summary> |
| `IntPtr Allocate(int size)` | 192 | summary> |
| `IntPtr AllocateZeroed(int size)` | 229 | summary> |
| `unsafe ref T Allocate<T>() where T : unmanaged` | 240 | summary> |
| `unsafe IntPtr AllocateArray<T>(int count) where T : unmanaged` | 250 | summary> |
| `void Reset()` | 258 | summary> |
| `int GetMarker()` | 266 | summary> |
| `void FreeToMarker(int marker)` | 274 | summary> |
| `unsafe Span<byte> AsSpan()` | 284 | summary> |
| `void Dispose()` | 289 |  |

#### `YamaEngine.Memory.ThreadLocalArena`

- 类别：`public static class`
- 声明位置：`YamaEngine/Memory/MemoryAllocator.cs:314`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 线程局部 Arena 工厂。每个线程自动获得独立的 Arena 实例，无需加锁。 / 典型用法：每帧开始时调用 ResetAll()，帧结束由各系统自行 Reset。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ArenaAllocator GetFrameArena(int capacity = 16 * 1024 * 1024, int alignment = 16)` | 322 | summary> |
| `static void ResetCurrent()` | 332 | summary> |
| `static void DisposeCurrent()` | 340 | summary> |

#### `YamaEngine.Memory.PoolAllocator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Memory/MemoryAllocator.cs:356`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 固定大小对象池。Allocate/Free 均 O(1)。 / 内部使用侵入式空闲链表，每个块头 8 字节（next指针）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly int[] DefaultBucketSizes =` | 359 |  |
| `readonly int BlockSize` | 366 |  |
| `readonly int BlockCount` | 367 |  |
| `readonly IntPtr BasePtr` | 368 |  |
| `Bucket(int blockSize, int blockCount, IntPtr basePtr)` | 370 |  |
| `int BucketCount` | 391 |  |
| `long TotalAllocations` | 394 | summary>总分配次数</summary> |
| `long TotalFrees` | 397 | summary>总释放次数</summary> |
| `PoolAllocator(int[]? bucketSizes = null, int blocksPerBucket = 1024)` | 404 | summary> |
| `IntPtr Allocate(int size)` | 456 | summary> |
| `void Free(IntPtr ptr)` | 490 | summary> |
| `(int BucketSize, int BlockCount, int FreeCount)[] GetBucketStats()` | 525 | summary> |
| `void Dispose()` | 576 |  |

#### `YamaEngine.Memory.ScratchAllocator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Memory/MemoryAllocator.cs:601`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 临时分配器，基于标记/释放（GetMarker/FreeToMarker）模式。 / 适用于中间计算：序列化临时缓冲区、字符串拼接等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int UsedBytes` | 609 |  |
| `int Capacity` | 610 |  |
| `int AvailableBytes` | 611 |  |
| `ScratchAllocator(int capacity = 4 * 1024 * 1024, int alignment = 16)` | 613 |  |
| `IntPtr Allocate(int size)` | 628 | summary> |
| `int GetMarker()` | 643 | summary> |
| `void FreeToMarker(int marker)` | 648 | summary> |
| `unsafe Span<byte> GetSpanFromMarker(int marker)` | 658 | summary> |
| `void Reset()` | 668 | summary> |
| `void Dispose()` | 670 |  |

#### `YamaEngine.Memory.StackAllocator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Memory/MemoryAllocator.cs:692`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 栈式分配器，支持 Push/Pop 模式。 / 分配时保存旧指针，释放时回退。不支持随机释放。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int UsedBytes` | 700 |  |
| `int Capacity` | 701 |  |
| `int AvailableBytes` | 702 |  |
| `StackAllocator(int capacity = 2 * 1024 * 1024, int alignment = 16)` | 704 |  |
| `IntPtr Push(int size)` | 719 | summary> |
| `unsafe ref T Push<T>() where T : unmanaged` | 734 | summary> |
| `int GetTopMarker()` | 744 | summary> |
| `void Pop(int size)` | 749 | summary> |
| `void PopToMarker(int marker)` | 759 | summary> |
| `void PopLast(int size)` | 769 | summary> |
| `void Dispose()` | 774 |  |

#### `YamaEngine.Memory.MemoryStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Memory/MemoryAllocator.cs:795`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 引擎全局内存统计追踪器，按类别统计。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static MemoryStats Instance` | 798 |  |
| `long TotalAllocated` | 812 | summary>当前总已分配字节数</summary> |
| `long TotalFreed` | 815 | summary>总已释放字节数</summary> |
| `long CurrentUsage` | 818 | summary>当前活跃使用字节数</summary> |
| `long PeakUsage` | 821 | summary>历史峰值使用</summary> |
| `long AllocationCount` | 824 | summary>总分配次数</summary> |
| `long FreeCount` | 827 | summary>总释放次数</summary> |
| `MemoryStats()` | 829 |  |
| `void RecordAlloc(long size, MemoryCategory category = MemoryCategory.General)` | 837 | summary> |
| `void RecordFree(long size, MemoryCategory category = MemoryCategory.General)` | 867 | summary> |
| `(MemoryCategory Category, long Allocated, long Freed, long Current, long Peak)[] GetCategoryStats()` | 885 | summary> |
| `void Reset()` | 908 | summary> |
| `override string ToString()` | 923 |  |

#### `YamaEngine.Memory.EngineArrayPool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Memory/MemoryAllocator.cs:940`
- 继承/泛型尾缀：`<T> where T : struct`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 引擎专用 ArrayPool 封装，提供分类追踪和统计集成。 / 可配置每桶最大数组长度和最大数组数量。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long RentCount` | 949 | summary>租用次数</summary> |
| `long ReturnCount` | 952 | summary>归还次数</summary> |
| `long TotalBytesRented` | 955 | summary>累计租用字节</summary> |
| `EngineArrayPool(MemoryCategory category = MemoryCategory.General)` | 957 |  |
| `T[] Rent(int minimumLength)` | 966 | summary> |
| `void Return(T[] array, bool clearArray = false)` | 978 | summary> |
| `void Using(int minimumLength, Action<T[]> action)` | 989 | summary> |
| `TResult Using<TResult>(int minimumLength, Func<T[], TResult> func)` | 1005 | summary> |

#### `YamaEngine.Memory.LockFreeStack`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Memory/MemoryAllocator.cs:1026`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / CAS 无锁栈，用于线程安全版本的 PoolAllocator 入队操作。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IntPtr Value` | 1030 |  |
| `Node? Next` | 1031 |  |
| `Node(IntPtr value)` | 1032 |  |
| `void Push(IntPtr value)` | 1040 | summary> |
| `IntPtr Pop()` | 1053 | summary> |
| `int Count` | 1068 | summary>栈中元素数（近似值）</summary> |

#### `YamaEngine.Memory.ThreadSafePoolAllocator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Memory/MemoryAllocator.cs:1092`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 线程安全版 PoolAllocator，使用 CAS 无锁入队。 / 适用于粒子系统、ECS 组件等频繁跨线程创建销毁的场景。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BlockSize` | 1103 |  |
| `int AvailableBlocks` | 1104 |  |
| `long TotalAllocations` | 1105 |  |
| `long TotalFrees` | 1106 |  |
| `ThreadSafePoolAllocator(int blockSize, int blockCount = 4096)` | 1108 |  |
| `IntPtr Allocate()` | 1137 | summary> |
| `void Free(IntPtr userPtr)` | 1151 | summary> |
| `void Dispose()` | 1166 |  |

#### `YamaEngine.Memory.MemoryManager`

- 类别：`public static class`
- 声明位置：`YamaEngine/Memory/MemoryAllocator.cs:1186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 引擎内存管理统一入口，提供各分配器的工厂方法和全局配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PoolAllocator DefaultPool` | 1192 | summary>默认对象池（线程安全）</summary> |
| `static MemoryStats Stats` | 1208 | summary>全局统计</summary> |
| `static ArenaAllocator CreateFrameArena(int capacity = 16 * 1024 * 1024)` | 1213 | summary> |
| `static ScratchAllocator CreateScratch(int capacity = 4 * 1024 * 1024)` | 1221 | summary> |
| `static StackAllocator CreateStack(int capacity = 2 * 1024 * 1024)` | 1229 | summary> |
| `static ThreadSafePoolAllocator CreateThreadSafePool(int blockSize, int count = 4096)` | 1237 | summary> |
| `static EngineArrayPool<T> CreateArrayPool<T>(MemoryCategory category = MemoryCategory.General)` | 1245 | summary> |

### 源文件 `YamaEngine/Memory/ObjectPool.cs`

该文件 433 行；下列 8 个类型声明。
文件级 using（5）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Runtime.CompilerServices`, `System.Threading`

#### `YamaEngine.Memory.IObjectPool`

- 类别：`public interface`
- 声明位置：`YamaEngine/Memory/ObjectPool.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Memory`

#### `YamaEngine.Memory.ObjectPool`

- 类别：`public class`
- 声明位置：`YamaEngine/Memory/ObjectPool.cs:38`
- 继承/泛型尾缀：`<T> : IObjectPool, IDisposable where T : class`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 泛型对象池。用于重用临时对象，降低 GC 压力。 / 线程安全。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AvailableCount` | 46 |  |
| `int Capacity` | 47 |  |
| `int TotalCreated` | 48 |  |
| `ObjectPool(Func<T> factory, Action<T>? onReset = null, Action<T>? onGet = null, int capacity = 0)` | 57 | summary> |
| `T Get()` | 66 | summary>从池中获取一个对象。如果池为空则创建新实例。</summary> |
| `void Return(T obj)` | 83 | summary>将对象归还到池中。</summary> |
| `void Prewarm(int count)` | 96 | summary>预填充池。</summary> |
| `void Clear()` | 108 |  |
| `void Dispose()` | 113 |  |

#### `YamaEngine.Memory.StructPool`

- 类别：`public struct`
- 声明位置：`YamaEngine/Memory/ObjectPool.cs:125`
- 继承/泛型尾缀：`<T> where T : struct`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 值类型对象池。不涉及 GC 分配，适合高性能场景。 / 用栈数组实现线程本地存储。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StructPool(int capacity, Func<T> factory)` | 131 |  |
| `T Get()` | 139 |  |
| `void Return(T item)` | 150 |  |
| `void Clear()` | 159 |  |

#### `YamaEngine.Memory.FrameAllocator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Memory/ObjectPool.cs:167`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 每帧线性分配器。在 FrameStart 时标记位置，FrameEnd 时整体回退。 / 非常适合每帧临时数据分配。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalAllocated` | 175 |  |
| `int Capacity` | 176 |  |
| `int FreeSpace` | 177 |  |
| `FrameAllocator(int initialSize = 1024 * 1024, int maxPerFrame = 256 * 1024)` | 179 |  |
| `void FrameStart()` | 188 | summary>标记当前帧起始位置。</summary> |
| `void FrameEnd()` | 197 | summary>回滚到帧起始位置。</summary> |
| `IntPtr Allocate(int sizeInBytes, int alignment = 16)` | 206 | summary>分配指定字节数的内存。</summary> |
| `IntPtr AllocateStruct<T>(in T data) where T : unmanaged` | 247 | summary>分配并写入结构体。</summary> |
| `void Reset()` | 256 | summary>重置所有数据。</summary> |
| `void Dispose()` | 265 |  |

#### `YamaEngine.Memory.MemoryPool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Memory/ObjectPool.cs:276`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 固定大小块的池化管理器。适用于频繁分配/释放同大小内存块的场景。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BlockSize` | 283 |  |
| `int AvailableBlocks` | 284 |  |
| `int TotalAllocatedBlocks` | 285 |  |
| `MemoryPool(int blockSize, int maxBlocks = 1024)` | 287 |  |
| `byte[] Rent()` | 293 |  |
| `void Return(byte[] block)` | 302 |  |
| `void Prewarm(int count)` | 310 |  |
| `void Clear()` | 321 |  |

#### `YamaEngine.Memory.ScopeAllocator`

- 类别：`public ref struct`
- 声明位置：`YamaEngine/Memory/ObjectPool.cs:331`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 使用 using 语句的作用域分配器。在作用域结束后自动释放分配的内存。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScopeAllocator(Span<byte> buffer)` | 336 |  |
| `Span<byte> Allocate(int size)` | 342 |  |
| `void Dispose()` | 352 |  |

#### `YamaEngine.Memory.ThreadLocalPool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Memory/ObjectPool.cs:362`
- 继承/泛型尾缀：`<T> where T : class, new()`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 每个线程独立的对象池，避免锁竞争。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ThreadLocalPool(Func<T>? factory = null)` | 367 |  |
| `T Get()` | 372 |  |
| `void Return(T obj)` | 381 |  |
| `void Clear()` | 388 |  |

#### `YamaEngine.Memory.SharedListPool`

- 类别：`public static class`
- 声明位置：`YamaEngine/Memory/ObjectPool.cs:398`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 池化 List<T> —— 引擎中最常用的集合类型。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<T> Get<T>()` | 405 |  |
| `static void Return<T>(List<T> list)` | 411 |  |

### 源文件 `YamaEngine/Memory/ShaderVisibleHeap.cs`

该文件 696 行；下列 7 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Threading`

#### `YamaEngine.Memory.ConstantBufferHeap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Memory/ShaderVisibleHeap.cs:18`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / GPU 可见的常量缓冲堆，用于高效管理每帧 Constant Buffer 分配。 / 支持 D3D12 的 64KB 对齐和 256 字节最小分配粒度。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int MinAllocationGranularity = 256` | 21 | summary>D3D12 要求的最小 CB 大小对齐：256 字节</summary> |
| `const int HeapAlignment = 64 * 1024` | 24 | summary>D3D12 要求的堆对齐：64KB</summary> |
| `int AvailableThisFrame` | 36 | summary>当前帧可分配大小</summary> |
| `int HeapSize` | 39 | summary>每帧堆大小（字节）。</summary> |
| `int UsedThisFrame` | 42 | summary>当前帧已使用大小</summary> |
| `int CurrentFrameIndex` | 45 | summary>当前帧索引</summary> |
| `int FrameCount` | 48 | summary>帧轮转数（2=双缓冲，3=三缓冲）</summary> |
| `ConstantBufferHeap(int heapSizePerFrame = 2 * 1024 * 1024, int bufferCount = 3)` | 55 | summary> |
| `IntPtr Allocate(int size)` | 81 | summary> |
| `unsafe IntPtr AllocateAndCopy<T>(ref T data) where T : unmanaged` | 99 | summary> |
| `IntPtr AllocateAndCopyArray<T>(T[] data) where T : unmanaged` | 110 | summary> |
| `IntPtr GetCurrentHeapBase()` | 130 | summary> |
| `long GetGpuVirtualAddress(int offset)` | 135 | summary> |
| `void AdvanceFrame()` | 144 | summary> |
| `(int FrameIndex, int Used, int Available) GetFrameStats(int frameIndex)` | 153 | summary> |
| `(int FrameIndex, int Used, int Available)[] GetAllFrameStats()` | 163 | summary> |
| `void Dispose()` | 177 |  |

#### `YamaEngine.Memory.DescriptorType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Memory/ShaderVisibleHeap.cs:202`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 着色器资源描述符类型（对应 D3D12_DESCRIPTOR_HEAP_TYPE / Vulkan DescriptorType） / /summary>

#### `YamaEngine.Memory.DescriptorHeapFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/Memory/ShaderVisibleHeap.cs:214`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Memory`

#### `YamaEngine.Memory.DescriptorHandle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Memory/ShaderVisibleHeap.cs:228`
- 继承/泛型尾缀：`: IEquatable<DescriptorHandle>`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 描述符句柄，类似 D3D12 的 CPU/GPU 描述符句柄对 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int HeapIndex` | 230 |  |
| `int IndexInHeap` | 231 |  |
| `long GpuAddress;  // 模拟 GPU 描述符地址` | 232 |  |
| `bool IsValid` | 234 |  |
| `DescriptorHandle(int heapIndex, int indexInHeap, long gpuAddress = 0)` | 236 |  |
| `static DescriptorHandle Invalid` | 243 |  |
| `bool Equals(DescriptorHandle other)` | 245 |  |
| `override bool Equals(object? obj)` | 248 |  |
| `override int GetHashCode()` | 249 |  |
| `static bool operator ==(DescriptorHandle a, DescriptorHandle b)` | 250 |  |
| `static bool operator !=(DescriptorHandle a, DescriptorHandle b)` | 251 |  |

#### `YamaEngine.Memory.ShaderResourceDescriptorHeap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Memory/ShaderVisibleHeap.cs:262`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / 着色器资源描述符堆管理器。 / 支持 Tier 1/2 的描述符数量、线性分配器、LRU 淘汰策略和自动帧绑定。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int Tier1MaxDescriptors = 64` | 265 | summary>Tier 1 最小描述符数量</summary> |
| `const int Tier2MaxDescriptors = 1_000_000` | 268 | summary>Tier 2 最小描述符数量</summary> |
| `Guid ResourceId` | 273 |  |
| `DescriptorHandle Handle` | 274 |  |
| `long LastAccessFrame` | 275 |  |
| `DescriptorType Type` | 276 |  |
| `int MaxDescriptors` | 297 | summary>最大描述符数量</summary> |
| `int AllocatedCount` | 300 | summary>已分配描述符数量</summary> |
| `int AvailableCount` | 303 | summary>剩余可分配数量</summary> |
| `long CacheHitCount` | 306 | summary>缓存命中数</summary> |
| `long CacheMissCount` | 309 | summary>缓存未命中数</summary> |
| `DescriptorType HeapType` | 312 | summary>描述符类型</summary> |
| `ShaderResourceDescriptorHeap(` | 320 | summary> |
| `DescriptorHandle Allocate()` | 345 | summary> |
| `DescriptorHandle[] Allocate(int count)` | 362 | summary> |
| `DescriptorHandle GetOrCreateDescriptor(Guid resourceId, DescriptorType type)` | 381 | summary> |
| `void ReleaseDescriptor(Guid resourceId)` | 415 | summary> |
| `void BindForFrame(DescriptorHandle handle)` | 430 | summary> |
| `ReadOnlySpan<DescriptorHandle> GetFrameBindings()` | 438 | summary> |
| `void AdvanceFrame()` | 446 | summary> |
| `bool EvictLRU(int count)` | 457 | summary> |
| `(int CacheSize, long Hits, long Misses, float HitRate) GetCacheStats()` | 478 | summary> |
| `void Reset()` | 491 | summary> |
| `void Dispose()` | 502 |  |

#### `YamaEngine.Memory.RootSignatureBinding`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Memory/ShaderVisibleHeap.cs:522`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / Root Signature 绑定管理器，自动为每帧收集和设置描述符绑定。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxRootParameters` | 530 |  |
| `bool IsDirty` | 531 |  |
| `RootSignatureBinding(int maxRootParameters = 64)` | 533 |  |
| `void SetDescriptorHeaps(params ShaderResourceDescriptorHeap[] heaps)` | 546 | summary> |
| `void SetRootDescriptor(int slot, DescriptorHandle handle)` | 555 | summary> |
| `void SetRootDescriptorTable(int slot, DescriptorHandle baseHandle, int count)` | 567 | summary> |
| `DescriptorHandle GetRootDescriptor(int slot)` | 575 | summary> |
| `void Clear()` | 585 | summary> |
| `void Commit()` | 595 | summary> |
| `void Dispose()` | 597 |  |

#### `YamaEngine.Memory.GpuHeapManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Memory/ShaderVisibleHeap.cs:617`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Memory`
- 源码注释摘要：summary> / GPU 堆统一管理入口，协调 CB 堆和描述符堆的帧轮转。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ConstantBufferHeap ConstantBufferHeap` | 627 | summary>常量缓冲堆</summary> |
| `ShaderResourceDescriptorHeap SrvHeap` | 630 | summary>SRV 描述符堆</summary> |
| `ShaderResourceDescriptorHeap UavHeap` | 633 | summary>UAV 描述符堆</summary> |
| `ShaderResourceDescriptorHeap SamplerHeap` | 636 | summary>Sampler 描述符堆</summary> |
| `RootSignatureBinding RootBinding` | 639 | summary>Root Signature 绑定</summary> |
| `GpuHeapManager(` | 644 | summary> |
| `void AdvanceFrame()` | 659 | summary> |
| `string GetStats()` | 670 | summary> |
| `void Dispose()` | 680 |  |

