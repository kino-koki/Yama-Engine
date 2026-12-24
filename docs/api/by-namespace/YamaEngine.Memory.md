# 类型索引 · `YamaEngine.Memory`

> 命名空间 YamaEngine.Memory 下的全部类型声明，按源文件顺序排列。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 类型声明 | 29 |
| 公开/受保护成员 | 222 |
| 涉及源文件 | 3 |

---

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
