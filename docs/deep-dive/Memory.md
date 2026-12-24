# 深度说明 · Memory

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 29 |
| 公开/受保护成员 | 222 |
| 源码行数 | 2380 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 5 |
| 平均成员/类型 | 7.66 |

---

## 结构画像

本组共 29 个类型声明，类型形态分布：`class` 21、`struct` 4、`enum` 3、`interface` 1。
公开/受保护成员 222 个，平均每个类型 7.66 个。
命名空间分布：`YamaEngine.Memory` 29。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Memory/MemoryAllocator.cs` | 1251 | 14 | 111 |
| `YamaEngine/Memory/ShaderVisibleHeap.cs` | 696 | 7 | 71 |
| `YamaEngine/Memory/ObjectPool.cs` | 433 | 8 | 40 |

## 行数最高的十个文件

- `YamaEngine/Memory/MemoryAllocator.cs` — 1251 行
- `YamaEngine/Memory/ShaderVisibleHeap.cs` — 696 行
- `YamaEngine/Memory/ObjectPool.cs` — 433 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Runtime.CompilerServices` | 29 |
| `System.Threading` | 29 |
| `System.Collections.Concurrent` | 22 |
| `System.Runtime.InteropServices` | 21 |
| `System.Collections.Generic` | 15 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Memory.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `MemoryBlock` | `struct` | 5 | `YamaEngine/Memory/MemoryAllocator.cs` | 16 |
| `MemoryCategory` | `enum` | 0 | `YamaEngine/Memory/MemoryAllocator.cs` | 35 |
| `AlignmentHelper` | `class` | 6 | `YamaEngine/Memory/MemoryAllocator.cs` | 51 |
| `SafeMemoryHandle` | `class` | 7 | `YamaEngine/Memory/MemoryAllocator.cs` | 105 |
| `ArenaAllocator` | `class` | 14 | `YamaEngine/Memory/MemoryAllocator.cs` | 152 |
| `ThreadLocalArena` | `class` | 3 | `YamaEngine/Memory/MemoryAllocator.cs` | 314 |
| `PoolAllocator` | `class` | 13 | `YamaEngine/Memory/MemoryAllocator.cs` | 356 |
| `ScratchAllocator` | `class` | 10 | `YamaEngine/Memory/MemoryAllocator.cs` | 601 |
| `StackAllocator` | `class` | 11 | `YamaEngine/Memory/MemoryAllocator.cs` | 692 |
| `MemoryStats` | `class` | 13 | `YamaEngine/Memory/MemoryAllocator.cs` | 795 |
| `EngineArrayPool` | `class` | 8 | `YamaEngine/Memory/MemoryAllocator.cs` | 940 |
| `LockFreeStack` | `class` | 6 | `YamaEngine/Memory/MemoryAllocator.cs` | 1026 |
| `ThreadSafePoolAllocator` | `class` | 8 | `YamaEngine/Memory/MemoryAllocator.cs` | 1092 |
| `MemoryManager` | `class` | 7 | `YamaEngine/Memory/MemoryAllocator.cs` | 1186 |
| `IObjectPool` | `interface` | 0 | `YamaEngine/Memory/ObjectPool.cs` | 21 |
| `ObjectPool` | `class` | 9 | `YamaEngine/Memory/ObjectPool.cs` | 38 |
| `StructPool` | `struct` | 4 | `YamaEngine/Memory/ObjectPool.cs` | 125 |
| `FrameAllocator` | `class` | 10 | `YamaEngine/Memory/ObjectPool.cs` | 167 |
| `MemoryPool` | `class` | 8 | `YamaEngine/Memory/ObjectPool.cs` | 276 |
| `ScopeAllocator` | `struct` | 3 | `YamaEngine/Memory/ObjectPool.cs` | 331 |
| `ThreadLocalPool` | `class` | 4 | `YamaEngine/Memory/ObjectPool.cs` | 362 |
| `SharedListPool` | `class` | 2 | `YamaEngine/Memory/ObjectPool.cs` | 398 |
| `ConstantBufferHeap` | `class` | 17 | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 18 |
| `DescriptorType` | `enum` | 0 | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 202 |
| `DescriptorHeapFlags` | `enum` | 0 | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 214 |
| `DescriptorHandle` | `struct` | 11 | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 228 |
| `ShaderResourceDescriptorHeap` | `class` | 24 | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 262 |
| `RootSignatureBinding` | `class` | 10 | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 522 |
| `GpuHeapManager` | `class` | 9 | `YamaEngine/Memory/ShaderVisibleHeap.cs` | 617 |
