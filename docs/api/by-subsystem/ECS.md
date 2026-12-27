# API 参考 · ECS

> 源码目录 `ECS` 下 19 个 C# 文件、130 个类型声明、968 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 19 |
| 类型声明 | 130 |
| 公开/受保护成员 | 968 |
| 带 XML/行注释的类型 | 94 |
| 源码行数（含注释与空行） | 10535 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.ECS` — 130 个类型

## 类型与成员

### 源文件 `YamaEngine/ECS/ArchetypeECSReal.cs`

该文件 803 行；下列 6 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`

#### `YamaEngine.ECS.ComponentTypeReal`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/ECS/ArchetypeECSReal.cs:22`
- 继承/泛型尾缀：`: IEquatable<ComponentTypeReal>`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 组件类型描述。包含类型索引、大小和稳定哈希。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int TypeIndex` | 24 |  |
| `readonly int Size` | 25 |  |
| `readonly Type Type` | 26 |  |
| `readonly bool IsZeroSized` | 27 |  |
| `readonly long StableTypeHash` | 28 |  |
| `bool Equals(ComponentTypeReal other)` | 39 |  |
| `override bool Equals(object obj)` | 40 |  |
| `override int GetHashCode()` | 41 |  |
| `static bool operator ==(ComponentTypeReal a, ComponentTypeReal b)` | 42 |  |
| `static bool operator !=(ComponentTypeReal a, ComponentTypeReal b)` | 43 |  |
| `override string ToString()` | 44 |  |

#### `YamaEngine.ECS.ComponentTypeRealCache`

- 类别：`public static class`
- 声明位置：`YamaEngine/ECS/ArchetypeECSReal.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 组件类型泛型辅助，缓存hash和大小。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ComponentTypeReal Get<T>() where T : struct` | 57 | summary>获取或注册组件类型的元信息。</summary> |
| `static ComponentTypeReal Get(Type type)` | 75 | summary>通过 Type 获取组件类型元信息。</summary> |
| `static IReadOnlyDictionary<Type, ComponentTypeReal> AllTypes` | 124 |  |
| `static void Reset()` | 125 |  |

#### `YamaEngine.ECS.TypeSet`

- 类别：`public class`
- 声明位置：`YamaEngine/ECS/ArchetypeECSReal.cs:131`
- 继承/泛型尾缀：`: IEquatable<TypeSet>`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 类型签名，用于Archetype查找的键。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int[] SortedTypeIndices` | 133 |  |
| `TypeSet(IReadOnlyList<ComponentTypeReal> types)` | 136 |  |
| `bool Equals(TypeSet other)` | 153 |  |
| `override bool Equals(object obj)` | 165 |  |
| `override int GetHashCode()` | 166 |  |

#### `YamaEngine.ECS.ArchetypeChunk`

- 类别：`public partial class`
- 声明位置：`YamaEngine/ECS/ArchetypeECSReal.cs:183`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 原型块：固定16KB的内存块，存储同一Archetype的实体数据。 / 采用 SoA（Structure of Arrays）布局以优化缓存命中率。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int CHUNK_SIZE = 16 * 1024` | 186 | summary>块大小：16KB。</summary> |
| `int EntityCount` | 189 | summary>当前块中存储的实体数量。</summary> |
| `readonly ArchetypeReal Archetype` | 192 | summary>块所属的原型。</summary> |
| `readonly int EntityCapacity` | 195 | summary>块能容纳的最大实体数量。</summary> |
| `ArchetypeChunk(ArchetypeReal archetype)` | 211 |  |
| `bool IsFull` | 262 | summary>块是否已满。</summary> |
| `bool IsEmpty` | 265 | summary>块是否为空。</summary> |
| `int GetComponentOffset(int componentTypeIndex)` | 268 | summary>获取指定组件类型在chunk中的字节偏移。</summary> |
| `int GetLocalIndex(EntityReal entity)` | 276 | summary>获取实体在chunk中的全局索引。</summary> |
| `T GetComponentData<T>(int entityLocalIndex, int componentTypeIndex) where T : struct` | 289 | summary> |
| `void SetComponentData<T>(int entityLocalIndex, int componentTypeIndex, in T value) where T : struct` | 301 | summary> |
| `unsafe T* GetComponentDataPtr<T>(int entityLocalIndex, int componentTypeIndex) where T : struct` | 313 | summary> |
| `EntityReal GetEntity(int localIndex)` | 323 | summary>获取指定索引处的Entity。</summary> |
| `void GetEntitiesInRange(int startIndex, List<EntityReal> result)` | 409 | summary> |
| `ref T GetComponentDataDirect<T>(int entityLocalIndex, int componentTypeIndex) where T : struct` | 418 | summary> |
| `void Dispose()` | 431 |  |

#### `YamaEngine.ECS.ArchetypeReal`

- 类别：`public partial class`
- 声明位置：`YamaEngine/ECS/ArchetypeECSReal.cs:451`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 原型：拥有相同组件类型集合的实体共享同一个Archetype。 / 组件类型按TypeIndex排序，确保查找一致性。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly IReadOnlyList<ComponentTypeReal> ComponentTypes` | 454 | summary>排序后的组件类型数组。</summary> |
| `readonly int ArchetypeHash` | 457 | summary>原型签名哈希。</summary> |
| `readonly TypeSet TypeSet` | 460 | summary>类型集合（用于字典键）。</summary> |
| `IReadOnlyList<ArchetypeChunk> Chunks` | 463 | summary>原型中的Chunk列表。</summary> |
| `int EntityCount` | 466 | summary>原型中的总实体数量。</summary> |
| `ArchetypeReal(IReadOnlyList<ComponentTypeReal> componentTypes)` | 471 |  |
| `int GetComponentTypeIndex(int typeIndex)` | 490 | summary>根据TypeIndex获取组件在Archetype中的slot索引。</summary> |
| `bool HasComponent(int typeIndex)` | 496 | summary>是否包含指定组件类型。</summary> |
| `bool HasAllComponents(int[] typeIndices)` | 502 | summary>是否包含所有指定组件类型。</summary> |
| `bool HasAnyComponent(int[] typeIndices)` | 513 | summary>是否包含任一指定组件类型。</summary> |
| `bool HasNoneComponents(int[] typeIndices)` | 526 | summary>是否不包含任何指定组件类型。</summary> |
| `bool MatchesQuery(int[] allTypes, int[] anyTypes, int[] noneTypes)` | 541 | summary> |
| `void GetChunkAndLocalIndex(int globalEntityIndex, out ArchetypeChunk chunk, out int localIndex)` | 595 | summary>根据实体在Archetype中的全局索引计算chunk索引和chunk内本地索引。</summary> |
| `int GetChunkIndex(int globalEntityIndex)` | 614 | summary>获取实体在Archetype中的chunk索引。</summary> |
| `int EntitiesPerChunk` | 627 | summary>获取每个chunk能容纳的实体数量。</summary> |

#### `YamaEngine.ECS.ArchetypeManager`

- 类别：`public partial class`
- 声明位置：`YamaEngine/ECS/ArchetypeECSReal.cs:637`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 原型管理器：管理所有Archetype的创建、查找、缓存和迁移路径。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ArchetypeCount` | 652 | summary>当前已创建的原型数量。</summary> |
| `ulong Version` | 655 | summary>原型集合版本号：每新建一个 archetype 递增，供查询缓存失效判定。</summary> |
| `ArchetypeReal GetOrCreateArchetype(IReadOnlyList<ComponentTypeReal> componentTypes)` | 660 | summary> |
| `ArchetypeReal GetOrCreateArchetype(params ComponentTypeReal[] componentTypes)` | 679 | summary> |
| `ArchetypeReal GetAddMigrationTarget(ArchetypeReal source, ComponentTypeReal componentToAdd)` | 687 | summary> |
| `ArchetypeReal GetRemoveMigrationTarget(ArchetypeReal source, ComponentTypeReal componentToRemove)` | 708 | summary> |
| `static int MigrateEntity(` | 737 | summary> |
| `List<ArchetypeReal> FindMatchingArchetypes(int[] allTypes, int[] anyTypes, int[] noneTypes)` | 750 | summary> |
| `IReadOnlyList<ArchetypeReal> GetAllArchetypes()` | 765 | summary>获取所有已注册的Archetype。</summary> |
| `static List<int> GetSharedComponentIndices(ArchetypeReal a, ArchetypeReal b)` | 774 | summary>获取两个原型之间的共有组件类型索引列表。</summary> |
| `void Dispose()` | 786 | summary>清理所有原型和迁移缓存。</summary> |

### 源文件 `YamaEngine/ECS/ArchetypeGraph.cs`

该文件 480 行；下列 4 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Text`

#### `YamaEngine.ECS.ArchetypeGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ArchetypeGraph.cs:33`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 原型迁移图：记录 archetype 之间的迁移关系。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NodeCount` | 53 | summary>节点数</summary> |
| `int AddEdgeCount` | 56 | summary>Add 边数</summary> |
| `int RemoveEdgeCount` | 59 | summary>Remove 边数</summary> |
| `GraphStats Stats` | 62 |  |
| `ArchetypeGraph(ArchetypeManager archetypeManager)` | 68 |  |
| `void Dispose()` | 73 |  |
| `void RegisterNode(ArchetypeReal archetype)` | 90 | summary> |
| `ArchetypeReal GetAddTarget(ArchetypeReal source, ComponentTypeReal componentToAdd)` | 114 | summary> |
| `ArchetypeReal GetRemoveTarget(ArchetypeReal source, ComponentTypeReal componentToRemove)` | 171 | summary> |
| `ArchetypeReal GetAddMultipleTarget(ArchetypeReal source, params ComponentTypeReal[] componentsToAdd)` | 238 | summary> |
| `ArchetypeReal GetRemoveMultipleTarget(ArchetypeReal source, params ComponentTypeReal[] componentsToRemove)` | 255 | summary> |
| `List<MigrationStep> FindPath(ArchetypeReal source, ArchetypeReal target)` | 277 | summary> |
| `void ComputeDiff(ArchetypeReal source, ArchetypeReal target,` | 345 | summary> |
| `string ToDebugString()` | 377 | summary> |
| `ComponentTypeReal ComponentType` | 430 |  |
| `bool Equals(GraphEdge other)` | 432 |  |
| `override bool Equals(object obj)` | 433 |  |
| `override int GetHashCode()` | 434 |  |

#### `YamaEngine.ECS.MigrationOp`

- 类别：`public enum`
- 声明位置：`YamaEngine/ECS/ArchetypeGraph.cs:443`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary>迁移操作类型</summary>

#### `YamaEngine.ECS.MigrationStep`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/ArchetypeGraph.cs:450`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary>迁移步骤</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MigrationOp Operation` | 452 |  |
| `ComponentTypeReal Component` | 453 |  |
| `override string ToString()` | 455 |  |

#### `YamaEngine.ECS.GraphStats`

- 类别：`public class`
- 声明位置：`YamaEngine/ECS/ArchetypeGraph.cs:463`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary>迁移图统计</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long CacheHits` | 465 |  |
| `long CacheMisses` | 466 |  |
| `long Misses` | 468 | summary>未命中次数（等价于 <see cref="CacheMisses"/>）。</summary> |
| `float HitRate` | 474 |  |
| `override string ToString()` | 478 |  |

### 源文件 `YamaEngine/ECS/ArchetypeQuerySystem.cs`

该文件 747 行；下列 8 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Text`

#### `YamaEngine.ECS.ArchetypeQuerySystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ArchetypeQuerySystem.cs:29`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 原型查询系统：管理实体查询，匹配 archetype，提供高效的 chunk 迭代。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong CurrentVersion` | 42 | summary>当前版本号（每次 archetype 变化时递增）</summary> |
| `int QueryCount` | 45 | summary>已注册的查询数</summary> |
| `int CacheHits` | 48 | summary>缓存命中次数</summary> |
| `int CacheMisses` | 51 | summary>缓存未命中次数</summary> |
| `ArchetypeQuerySystem(ArchetypeManager archetypeManager)` | 57 |  |
| `void Dispose()` | 62 |  |
| `QueryDescBuilder CreateQuery()` | 77 | summary> |
| `QueryDesc CreateQueryAll(params ComponentTypeReal[] required)` | 85 | summary> |
| `QueryResult Execute(QueryDesc desc)` | 110 | summary> |
| `int GetEntityCount(QueryDesc desc)` | 137 | summary> |
| `List<EntityReal> GetEntities(QueryDesc desc)` | 147 | summary> |
| `EntityReal GetSingletonEntity(QueryDesc desc)` | 166 | summary> |
| `void OnArchetypeChanged()` | 265 | summary> |
| `void ClearCache()` | 272 | summary>清除所有缓存。</summary> |
| `string GetCacheStats()` | 278 | summary>获取缓存统计信息。</summary> |

#### `YamaEngine.ECS.QueryDesc`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ArchetypeQuerySystem.cs:295`
- 继承/泛型尾缀：`: IEquatable<QueryDesc>`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 查询描述：定义一个实体查询的条件。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ComponentTypeReal[] All` | 298 | summary>必须全部包含的组件</summary> |
| `ComponentTypeReal[] Any` | 301 | summary>至少包含一个的组件</summary> |
| `ComponentTypeReal[] None` | 304 | summary>不能包含的组件</summary> |
| `string Name` | 309 | summary>查询名称（调试用）</summary> |
| `QueryDesc()` | 311 |  |
| `bool IsEmpty` | 320 | summary>是否匹配空查询（没有条件）</summary> |
| `bool Equals(QueryDesc other)` | 324 |  |
| `override bool Equals(object obj)` | 330 |  |
| `override int GetHashCode()` | 332 |  |
| `override string ToString()` | 363 |  |

#### `YamaEngine.ECS.QueryResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ArchetypeQuerySystem.cs:393`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 查询结果：包含匹配的 chunk 列表和统计信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<ArchetypeChunk> Chunks` | 396 | summary>匹配的 chunk 列表</summary> |
| `int EntityCount` | 399 | summary>匹配的实体总数</summary> |
| `int ChunkCount` | 402 | summary>匹配的 chunk 数</summary> |
| `ulong Version` | 405 | summary>结果版本（用于缓存判断）</summary> |
| `bool IsEmpty` | 408 | summary>是否为空</summary> |
| `ChunkIterator GetChunkIterator()` | 411 | summary>获取 chunk 迭代器</summary> |
| `override string ToString()` | 413 |  |

#### `YamaEngine.ECS.QueryDescBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ArchetypeQuerySystem.cs:426`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 查询描述构建器：用流式 API 创建 QueryDesc。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `QueryDescBuilder All<T>() where T : struct` | 440 | summary>必须包含的组件</summary> |
| `QueryDescBuilder All(ComponentTypeReal type)` | 447 | summary>必须包含的组件</summary> |
| `QueryDescBuilder Any<T>() where T : struct` | 454 | summary>至少包含一个的组件</summary> |
| `QueryDescBuilder Any(ComponentTypeReal type)` | 461 | summary>至少包含一个的组件</summary> |
| `QueryDescBuilder None<T>() where T : struct` | 468 | summary>不能包含的组件</summary> |
| `QueryDescBuilder None(ComponentTypeReal type)` | 475 | summary>不能包含的组件</summary> |
| `QueryDescBuilder WithName(string name)` | 482 | summary>设置查询名称</summary> |
| `QueryDesc Build()` | 489 | summary>构建查询描述</summary> |

#### `YamaEngine.ECS.ChunkIterator`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/ArchetypeQuerySystem.cs:511`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / Chunk 迭代器：高效遍历查询结果中的所有 chunk。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ChunkIterator(List<ArchetypeChunk> chunks)` | 516 |  |
| `ArchetypeChunk Current` | 523 | summary>当前 chunk</summary> |
| `bool MoveNext()` | 528 | summary>是否有下一个</summary> |
| `void Reset()` | 535 | summary>重置</summary> |
| `int Count` | 541 | summary>总数</summary> |
| `ArchetypeChunk this[int index]` | 544 | summary>按索引获取</summary> |

#### `YamaEngine.ECS.QueryHelper`

- 类别：`public static class`
- 声明位置：`YamaEngine/ECS/ArchetypeQuerySystem.cs:554`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 泛型查询辅助：简化常见查询的写法。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static QueryDesc QueryAll<T1>(ArchetypeQuerySystem system) where T1 : struct` | 557 | summary>创建一个 All 查询</summary> |
| `static QueryDesc QueryAll<T1, T2>(ArchetypeQuerySystem system)` | 566 | summary>创建一个 All 查询</summary> |
| `static QueryDesc QueryAll<T1, T2, T3>(ArchetypeQuerySystem system)` | 578 | summary>创建一个 All 查询</summary> |
| `static QueryDesc QueryAllNone<T1, TExclude>(ArchetypeQuerySystem system)` | 592 | summary>创建一个排除特定组件的查询</summary> |

#### `YamaEngine.ECS.ChangeFilteredQuery`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ArchetypeQuerySystem.cs:612`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 带变更过滤的查询：只返回有组件变更的 chunk。 / 参考 Unity ECS 的 EntityQueryDesc 的 ChangedFilter。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `QueryDesc Desc` | 620 | summary>查询描述</summary> |
| `IReadOnlyCollection<int> TrackedTypes` | 623 | summary>跟踪变更的组件类型</summary> |
| `ChangeFilteredQuery(ArchetypeQuerySystem system, QueryDesc desc,` | 625 |  |
| `QueryResult ExecuteChanged()` | 638 | summary> |
| `void Reset()` | 682 | summary>重置变更跟踪。</summary> |

#### `YamaEngine.ECS.BatchQueryExecutor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ArchetypeQuerySystem.cs:695`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 批量查询执行器：一次性执行多个查询，减少重复匹配开销。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BatchQueryExecutor(ArchetypeQuerySystem system)` | 701 |  |
| `BatchQueryExecutor Add(QueryDesc desc)` | 707 | summary>添加查询到批量。</summary> |
| `QueryResult[] Execute()` | 714 | summary>执行所有查询。</summary> |
| `QueryResult GetResult(int index)` | 730 | summary>获取指定查询的结果。</summary> |
| `void Clear()` | 738 | summary>清空批量。</summary> |

### 源文件 `YamaEngine/ECS/ComponentChunkIterator.cs`

该文件 792 行；下列 7 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Threading.Tasks`

#### `YamaEngine.ECS.ComponentChunkIterator`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/ECS/ComponentChunkIterator.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 组件块迭代器：高效遍历查询结果的 chunk，提供类型安全的组件访问。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ChunkCount` | 58 | summary>chunk 数量</summary> |
| `int EntityCount` | 61 | summary>总实体数（需要遍历计算）</summary> |
| `ComponentChunkIterator(List<ArchetypeChunk> chunks)` | 72 |  |
| `void ForEachChunk(Action<ArchetypeChunk> action)` | 86 | summary> |
| `void ForEachChunk(Action<ArchetypeChunk, int> action)` | 98 | summary> |
| `void ForEachEntity(Action<EntityReal> action)` | 111 | summary> |
| `void ForEach<T1>(ChunkAction<T1> action) where T1 : struct` | 131 | summary> |
| `void ForEach<T1, T2>(ChunkAction<T1, T2> action)` | 146 | summary> |
| `void ForEach<T1, T2, T3>(ChunkAction<T1, T2, T3> action)` | 164 | summary> |
| `void ForEach<T1, T2, T3, T4>(` | 184 | summary> |
| `void ForEachWithEntity<T1>(` | 211 | summary> |
| `void ForEachWithEntity<T1, T2>(` | 229 | summary> |
| `void ForEachWithEntity<T1, T2, T3>(` | 249 | summary> |
| `T[] ToComponentDataArray<T>() where T : struct` | 276 | summary> |
| `EntityReal[] ToEntityArray()` | 298 | summary> |
| `void ForEachParallel(Action<ArchetypeChunk> action)` | 323 | summary> |
| `void ForEachParallel<T1>(ChunkAction<T1> action) where T1 : struct` | 345 | summary> |
| `void ForEachParallel<T1, T2>(ChunkAction<T1, T2> action)` | 368 | summary> |
| `TResult[] Select<TComponent, TResult>(Func<TComponent, TResult> selector)` | 398 | summary> |
| `int Count<TComponent>(Func<TComponent, bool> predicate) where TComponent : struct` | 423 | summary> |
| `bool Any<TComponent>(Func<TComponent, bool> predicate) where TComponent : struct` | 443 | summary> |
| `bool All<TComponent>(Func<TComponent, bool> predicate) where TComponent : struct` | 462 | summary> |
| `ArchetypeChunk this[int index]` | 497 | summary>按索引获取 chunk</summary> |
| `List<ArchetypeChunk>.Enumerator GetEnumerator()` | 500 | summary>获取 chunk 列表的枚举器</summary> |

#### `YamaEngine.ECS.T1Like`

- 类别：`internal struct`
- 声明位置：`YamaEngine/ECS/ComponentChunkIterator.cs:506`
- 继承/泛型尾缀：`<T> where T : struct`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 辅助类型，用于在泛型方法中统一处理组件访问。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `T Value` | 508 |  |

#### `YamaEngine.ECS.ArchetypeChunkArray`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ComponentChunkIterator.cs:519`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / ArchetypeChunk 批量数组：一次性获取多个 chunk 的数据。 / 减少 chunk 级别的重复查询开销。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ChunkCount` | 526 | summary>chunk 数量</summary> |
| `int EntityCount` | 529 | summary>总实体数</summary> |
| `ArchetypeChunk this[int index]` | 532 | summary>按索引获取 chunk</summary> |
| `ArchetypeChunkArray(ArchetypeChunk[] chunks)` | 534 |  |
| `int GetEntityOffset(int chunkIndex)` | 549 | summary>获取指定 chunk 的实体起始偏移</summary> |
| `NativeArray<T> CreateComponentDataArray<T>() where T : struct` | 554 | summary> |
| `void WriteBackComponentData<T>(NativeArray<T> data) where T : struct` | 573 | summary> |
| `EntityReal[] GetEntities()` | 586 | summary>获取所有实体</summary> |

#### `YamaEngine.ECS.NativeArray`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ComponentChunkIterator.cs:609`
- 继承/泛型尾缀：`<T> : IDisposable where T : struct`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 简化版 NativeArray：托管堆上的数组，但提供 Span 访问。 / 实际的 NativeArray 应该用非托管内存，这里简化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Length` | 615 | summary>长度</summary> |
| `bool IsDisposed` | 618 | summary>是否已释放</summary> |
| `NativeArray(int length)` | 620 |  |
| `Span<T> AsSpan()` | 626 | summary>获取 Span</summary> |
| `Span<T> AsSpan(int start, int length)` | 629 | summary>获取指定范围的 Span</summary> |
| `ref T this[int index]` | 632 | summary>按索引访问</summary> |
| `T[] ToArray()` | 635 | summary>转换为普通数组</summary> |
| `void Dispose()` | 642 |  |

#### `YamaEngine.ECS.IndexedChunkIterator`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/ECS/ComponentChunkIterator.cs:658`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 分块迭代器：不仅遍历 chunk，还提供 chunk 内实体的局部索引。 / 适合需要知道 "这是 chunk 内第几个实体" 的场景。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IndexedChunkIterator(List<ArchetypeChunk> chunks)` | 662 |  |
| `void ForEachIndex(Action<ArchetypeChunk, int, int> action)` | 671 | summary> |
| `void ForEachIndex<T1>(ChunkIndexAction<T1> action) where T1 : struct` | 688 | summary> |

#### `YamaEngine.ECS.ChunkFilter`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/ECS/ComponentChunkIterator.cs:712`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / Chunk 过滤器：在遍历时跳过不满足条件的 chunk。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ChunkFilter(ComponentChunkIterator iterator, Func<ArchetypeChunk, bool> filter)` | 717 |  |
| `void ForEach(Action<ArchetypeChunk> action)` | 724 | summary>遍历满足条件的 chunk</summary> |
| `void ForEach<T1>(ChunkAction<T1> action) where T1 : struct` | 735 | summary>遍历满足条件的 chunk，带组件访问</summary> |
| `int Count()` | 749 | summary>统计满足条件的 chunk 数</summary> |

#### `YamaEngine.ECS.ChunkIteratorExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/ECS/ComponentChunkIterator.cs:764`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / ComponentChunkIterator 的扩展方法。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ChunkFilter Where(this ComponentChunkIterator iterator,` | 767 | summary>创建一个过滤器</summary> |
| `static ArchetypeChunkArray ToChunkArray(this ComponentChunkIterator iterator)` | 774 | summary>创建批量数组</summary> |
| `static IndexedChunkIterator WithIndex(this ComponentChunkIterator iterator)` | 783 | summary>创建带索引的迭代器</summary> |

### 源文件 `YamaEngine/ECS/ComponentDataAccessor.cs`

该文件 526 行；下列 12 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`

#### `YamaEngine.ECS.ComponentDataAccessor`

- 类别：`public ref struct`
- 声明位置：`YamaEngine/ECS/ComponentDataAccessor.cs:29`
- 继承/泛型尾缀：`<T> where T : struct`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 组件数据访问器：提供类型安全的组件数据访问。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsValid` | 36 | summary>是否有效</summary> |
| `int Length` | 39 | summary>组件数量</summary> |
| `ref T this[int index]` | 42 | summary>按索引访问组件数据</summary> |
| `ComponentDataAccessor(ArchetypeChunk chunk)` | 47 | summary> |
| `ComponentDataAccessor(ArchetypeChunk chunk, int componentTypeIndex)` | 59 | summary> |
| `Span<T> AsSpan()` | 70 | summary> |
| `ReadOnlySpan<T> AsReadOnlySpan()` | 75 | summary> |
| `T[] ToArray()` | 80 | summary> |
| `void CopyFrom(ReadOnlySpan<T> source)` | 85 | summary> |
| `void CopyTo(Span<T> destination)` | 93 | summary> |
| `unsafe T* GetUnsafePtr()` | 101 | summary> |
| `ref T GetFirst()` | 109 | summary> |
| `ref T GetLast()` | 114 | summary> |

#### `YamaEngine.ECS.ComponentDataAccessor`

- 类别：`public ref struct`
- 声明位置：`YamaEngine/ECS/ComponentDataAccessor.cs:142`
- 继承/泛型尾缀：`<T1, T2>`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 双组件访问器：同时访问两个组件类型。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ComponentDataAccessor<T1> First` | 146 |  |
| `ComponentDataAccessor<T2> Second` | 147 |  |
| `int Length` | 149 |  |
| `ComponentDataAccessor(ArchetypeChunk chunk)` | 151 |  |
| `(T1, T2) this[int index]` | 158 | summary>同时获取两个组件的值</summary> |

#### `YamaEngine.ECS.ComponentDataAccessor`

- 类别：`public ref struct`
- 声明位置：`YamaEngine/ECS/ComponentDataAccessor.cs:164`
- 继承/泛型尾缀：`<T1, T2, T3>`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 三组件访问器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ComponentDataAccessor<T1> First` | 169 |  |
| `ComponentDataAccessor<T2> Second` | 170 |  |
| `ComponentDataAccessor<T3> Third` | 171 |  |
| `int Length` | 173 |  |
| `ComponentDataAccessor(ArchetypeChunk chunk)` | 175 |  |
| `(T1, T2, T3) this[int index]` | 183 | summary>同时获取三个组件的值</summary> |

#### `YamaEngine.ECS.ComponentDataAccessor`

- 类别：`public ref struct`
- 声明位置：`YamaEngine/ECS/ComponentDataAccessor.cs:189`
- 继承/泛型尾缀：`<T1, T2, T3, T4>`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 四组件访问器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ComponentDataAccessor<T1> First` | 195 |  |
| `ComponentDataAccessor<T2> Second` | 196 |  |
| `ComponentDataAccessor<T3> Third` | 197 |  |
| `ComponentDataAccessor<T4> Fourth` | 198 |  |
| `int Length` | 200 |  |
| `ComponentDataAccessor(ArchetypeChunk chunk)` | 202 |  |
| `(T1, T2, T3, T4) this[int index]` | 211 | summary>同时获取四个组件的值</summary> |

#### `YamaEngine.ECS.ReadOnlyComponentDataAccessor`

- 类别：`public ref struct`
- 声明位置：`YamaEngine/ECS/ComponentDataAccessor.cs:222`
- 继承/泛型尾缀：`<T> where T : struct`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 只读组件数据访问器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Length` | 226 |  |
| `ref readonly T this[int index]` | 228 |  |
| `ReadOnlyComponentDataAccessor(ArchetypeChunk chunk)` | 230 |  |
| `ReadOnlySpan<T> AsSpan()` | 236 |  |

#### `YamaEngine.ECS.OptionalComponentDataAccessor`

- 类别：`public ref struct`
- 声明位置：`YamaEngine/ECS/ComponentDataAccessor.cs:247`
- 继承/泛型尾缀：`<T> where T : struct`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 可选组件访问器：组件可能不存在于 chunk 中。 / 如果存在，HasValue 为 true。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool HasValue` | 253 | summary>组件是否存在</summary> |
| `int Length` | 256 | summary>长度（如果不存在则为 0）</summary> |
| `OptionalComponentDataAccessor(ArchetypeChunk chunk)` | 258 |  |
| `bool TryGet(out ComponentDataAccessor<T> accessor)` | 266 | summary>获取访问器（如果存在）</summary> |

#### `YamaEngine.ECS.EntityAccessor`

- 类别：`public ref struct`
- 声明位置：`YamaEngine/ECS/ComponentDataAccessor.cs:285`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / Entity 访问器：提供 chunk 中实体 ID 的访问。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Length` | 290 |  |
| `ref EntityReal this[int index]` | 292 |  |
| `EntityAccessor(ArchetypeChunk chunk)` | 294 |  |
| `Span<EntityReal> AsSpan()` | 301 |  |

#### `YamaEngine.ECS.EntityComponentAccessor`

- 类别：`public ref struct`
- 声明位置：`YamaEngine/ECS/ComponentDataAccessor.cs:311`
- 继承/泛型尾缀：`<T> where T : struct`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 带实体引用的组件访问器：同时访问实体 ID 和组件数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EntityAccessor Entities` | 313 |  |
| `ComponentDataAccessor<T> Component` | 314 |  |
| `int Length` | 316 |  |
| `EntityComponentAccessor(ArchetypeChunk chunk)` | 318 |  |
| `(EntityReal entity, T component) this[int index]` | 325 | summary>同时获取实体和组件</summary> |

#### `YamaEngine.ECS.EntityComponentAccessor`

- 类别：`public ref struct`
- 声明位置：`YamaEngine/ECS/ComponentDataAccessor.cs:332`
- 继承/泛型尾缀：`<T1, T2>`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 带实体引用的双组件访问器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EntityAccessor Entities` | 336 |  |
| `ComponentDataAccessor<T1> Component1` | 337 |  |
| `ComponentDataAccessor<T2> Component2` | 338 |  |
| `int Length` | 340 |  |
| `EntityComponentAccessor(ArchetypeChunk chunk)` | 342 |  |

#### `YamaEngine.ECS.ComponentAccessorExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/ECS/ComponentDataAccessor.cs:357`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 组件访问器辅助方法。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ComponentDataAccessor<T> GetAccessor<T>(this ArchetypeChunk chunk) where T : struct` | 360 | summary>从 chunk 创建组件访问器</summary> |
| `static ReadOnlyComponentDataAccessor<T> GetReadOnlyAccessor<T>(this ArchetypeChunk chunk) where T : struct` | 366 | summary>从 chunk 创建只读访问器</summary> |
| `static OptionalComponentDataAccessor<T> GetOptionalAccessor<T>(this ArchetypeChunk chunk) where T : struct` | 372 | summary>从 chunk 创建可选访问器</summary> |
| `static EntityAccessor GetEntityAccessor(this ArchetypeChunk chunk)` | 378 | summary>从 chunk 创建实体访问器</summary> |
| `static EntityComponentAccessor<T> GetEntityComponentAccessor<T>(this ArchetypeChunk chunk) where T : struct` | 384 | summary>从 chunk 创建带实体的组件访问器</summary> |
| `static T GetComponent<T>(this ArchetypeChunk chunk, int entityIndex) where T : struct` | 390 | summary>获取单个实体的组件数据</summary> |
| `static void SetComponent<T>(this ArchetypeChunk chunk, int entityIndex, in T value) where T : struct` | 397 | summary>设置单个实体的组件数据</summary> |

#### `YamaEngine.ECS.DynamicComponentAccessor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ComponentDataAccessor.cs:412`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 动态组件访问器：运行时通过类型索引访问组件。 / 比泛型版本慢，但更灵活。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ComponentTypeReal ComponentType` | 418 | summary>组件类型</summary> |
| `int ComponentSize` | 421 | summary>组件大小</summary> |
| `int Length` | 424 | summary>实体数</summary> |
| `DynamicComponentAccessor(ArchetypeChunk chunk, ComponentTypeReal componentType)` | 426 |  |
| `object Get(int index)` | 433 | summary>获取组件数据（装箱）</summary> |
| `void Set(int index, object value)` | 440 | summary>设置组件数据（拆箱）</summary> |
| `Span<byte> AsByteSpan()` | 446 | summary>获取组件数据的 byte span</summary> |

#### `YamaEngine.ECS.ComponentBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ComponentDataAccessor.cs:460`
- 继承/泛型尾缀：`<T> : IDisposable where T : struct`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 组件缓冲区：临时存储组件数据用于批量操作。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Capacity` | 467 | summary>容量</summary> |
| `int Count` | 470 | summary>当前数量</summary> |
| `bool IsFull` | 473 | summary>是否已满</summary> |
| `ComponentBuffer(int capacity)` | 475 |  |
| `void Add(in T value)` | 482 | summary>添加数据</summary> |
| `void AddRange(ReadOnlySpan<T> values)` | 490 | summary>批量添加</summary> |
| `Span<T> AsSpan()` | 497 | summary>获取 Span</summary> |
| `ReadOnlySpan<T> AsReadOnlySpan()` | 500 | summary>获取只读 Span</summary> |
| `void Clear()` | 503 | summary>清空</summary> |
| `ref T this[int index]` | 509 | summary>按索引访问</summary> |
| `T[] ToArray()` | 512 | summary>转换为数组</summary> |
| `void Dispose()` | 519 |  |

### 源文件 `YamaEngine/ECS/ComponentSystemGroup.cs`

该文件 433 行；下列 8 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Text`

#### `YamaEngine.ECS.ComponentSystemGroup`

- 类别：`public class`
- 声明位置：`YamaEngine/ECS/ComponentSystemGroup.cs:35`
- 继承/泛型尾缀：`: SystemBaseReal`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 组件系统组：管理一组相关系统的更新。 / 可以嵌套形成树形结构。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string GroupName` | 49 | summary>组名称</summary> |
| `ComponentSystemGroup Parent` | 52 | summary>父组</summary> |
| `override bool Enabled` | 55 | summary>是否启用</summary> |
| `int SystemCount` | 62 | summary>子系统数</summary> |
| `int SubGroupCount` | 65 | summary>子组数</summary> |
| `bool NeedsSort` | 68 | summary>是否需要排序</summary> |
| `ComponentSystemGroup(string name = null)` | 74 |  |
| `T AddSystem<T>(T system) where T : SystemBaseReal` | 87 | summary> |
| `bool RemoveSystem<T>(T system) where T : SystemBaseReal` | 103 | summary> |
| `T GetSystem<T>() where T : SystemBaseReal` | 119 | summary> |
| `IReadOnlyList<SystemBaseReal> GetSystems()` | 131 | summary> |
| `IReadOnlyList<ComponentSystemGroup> GetSubGroups()` | 136 | summary> |
| `void SetAllEnabled(bool enabled)` | 141 | summary> |
| `void AddSortCallback(Comparison<SystemBaseReal> comparison)` | 159 | summary> |
| `void UpdateBefore<TBefore, TAfter>()` | 168 | summary> |
| `void UpdateAfter<TAfter, TBefore>()` | 183 | summary> |
| `override void OnUpdate(float deltaTime)` | 222 | summary> |
| `string ToTreeString(int indent = 0)` | 242 | summary> |
| `Comparison<SystemBaseReal> Comparison` | 266 |  |

#### `YamaEngine.ECS.RootSystemGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ComponentSystemGroup.cs:277`
- 继承/泛型尾缀：`: ComponentSystemGroup`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 根系统组：所有系统的根。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RootSystemGroup() : base("Root")` | 279 |  |

#### `YamaEngine.ECS.InitializationSystemGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ComponentSystemGroup.cs:285`
- 继承/泛型尾缀：`: ComponentSystemGroup`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 初始化系统组：在帧开始时执行。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InitializationSystemGroup() : base("Initialization")` | 287 |  |

#### `YamaEngine.ECS.SimulationSystemGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ComponentSystemGroup.cs:293`
- 继承/泛型尾缀：`: ComponentSystemGroup`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 模拟系统组：主逻辑更新。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SimulationSystemGroup() : base("Simulation")` | 295 |  |

#### `YamaEngine.ECS.PresentationSystemGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ComponentSystemGroup.cs:301`
- 继承/泛型尾缀：`: ComponentSystemGroup`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 表现系统组：渲染相关的系统。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PresentationSystemGroup() : base("Presentation")` | 303 |  |

#### `YamaEngine.ECS.FixedStepSimulationSystemGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ComponentSystemGroup.cs:310`
- 继承/泛型尾缀：`: ComponentSystemGroup`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 固定步长模拟系统组：以固定频率更新。 / 用于物理等需要固定步长的系统。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FixedDeltaTime` | 316 | summary>固定步长（秒）</summary> |
| `int MaxStepsPerFrame` | 323 | summary>最大每帧步数（防止死循环）</summary> |
| `FixedStepSimulationSystemGroup() : base("FixedStepSimulation")` | 325 |  |
| `override void OnUpdate(float deltaTime)` | 327 |  |

#### `YamaEngine.ECS.SystemGroupBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/ComponentSystemGroup.cs:356`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 系统组构建器：简化系统组的创建和配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SystemGroupBuilder(string name = null)` | 360 |  |
| `SystemGroupBuilder Add<T>() where T : SystemBaseReal, new()` | 366 | summary>添加系统</summary> |
| `SystemGroupBuilder Add(SystemBaseReal system)` | 373 | summary>添加系统实例</summary> |
| `SystemGroupBuilder AddSubGroup(ComponentSystemGroup subgroup)` | 380 | summary>添加子组</summary> |
| `SystemGroupBuilder UpdateBefore<TBefore, TAfter>()` | 387 | summary>设置排序约束</summary> |
| `ComponentSystemGroup Build()` | 396 | summary>构建</summary> |

#### `YamaEngine.ECS.DefaultSystemGroupSetup`

- 类别：`public static class`
- 声明位置：`YamaEngine/ECS/ComponentSystemGroup.cs:409`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 默认系统组配置：创建标准的三层系统组结构。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RootSystemGroup CreateDefault()` | 420 | summary> |

### 源文件 `YamaEngine/ECS/Components.cs`

该文件 123 行；下列 3 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Animation`, `YamaEngine.Skinning`, `YamaEngine.Skinning.Skeleton = Skeleton`

#### `YamaEngine.ECS.AnimatorComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/Components.cs:20`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / ECS 蒙皮动画组件。附加到 ECS 实体后，由 <see cref="EcsAnimationBridge"/> 驱动， / 结果写入 <see cref="BoneMatrices"/> 供渲染器使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid SkeletonId` | 23 | summary>骨骼骨架资产 GUID。</summary> |
| `Guid AnimationClipId` | 26 | summary>当前动画片段资产 GUID。</summary> |
| `string CurrentState` | 29 | summary>当前状态名称。</summary> |
| `float PlaybackSpeed` | 32 | summary>播放速度倍率（1.0 = 正常速度）。</summary> |
| `bool IsPlaying` | 35 | summary>是否自动播放。</summary> |
| `bool Loop` | 38 | summary>循环播放。</summary> |
| `float CurrentTime` | 41 | summary>当前时间（秒）。运行时由桥接器更新。</summary> |
| `float Duration` | 44 | summary>动画总时长（秒）。加载后由桥接器设置。</summary> |
| `Matrix4x4[]? BoneMatrices` | 47 | summary>当前骨骼变换矩阵（World Space）。由桥接器每帧写入。</summary> |
| `Skeleton? RuntimeSkeleton` | 50 | summary>运行时缓存的 Skeleton 引用（非序列化，运行时解析）。</summary> |
| `AnimationClip? RuntimeClip` | 53 | summary>运行时缓存的 AnimationClip 引用（非序列化）。</summary> |

#### `YamaEngine.ECS.AnimatorStateComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/Components.cs:63`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / ECS 动画状态机组件。定义一组状态和过渡规则，由 <see cref="EcsAnimationBridge"/> 驱动。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid StateMachineId` | 66 | summary>状态机资源 GUID。</summary> |
| `string CurrentState` | 69 | summary>当前活跃状态名。</summary> |
| `string PreviousState` | 72 | summary>上一状态名（用于混合）。</summary> |
| `float BlendWeight` | 75 | summary>混合权重（0=当前状态, 1=上一状态）。</summary> |
| `float BlendDuration` | 78 | summary>混合持续时间（秒）。</summary> |
| `float BlendTime` | 81 | summary>混合当前时间（秒）。</summary> |
| `Dictionary<string, float> FloatParameters` | 84 | summary>触发参数 [参数名 → 值]。</summary> |
| `Dictionary<string, bool> BoolParameters` | 87 | summary>布尔参数。</summary> |
| `HashSet<string> Triggers` | 90 | summary>触发器参数（单次触发后自动重置）。</summary> |

#### `YamaEngine.ECS.TimelineComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/Components.cs:100`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / ECS 时间轴组件。定义一组动画轨道和关键帧，用于过场动画或程序化动画。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid TimelineId` | 103 | summary>时间轴资源 GUID。</summary> |
| `bool AutoPlay` | 106 | summary>是否自动播放。</summary> |
| `bool Loop` | 109 | summary>是否循环。</summary> |
| `float CurrentTime` | 112 | summary>当前播放时间（秒）。</summary> |
| `float Duration` | 115 | summary>总时长（秒）。</summary> |
| `float PlaybackSpeed` | 118 | summary>播放速度。</summary> |
| `bool IsPlaying` | 121 | summary>是否正在播放。</summary> |

### 源文件 `YamaEngine/ECS/EntityCommandBufferSystem.cs`

该文件 661 行；下列 10 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Threading`

#### `YamaEngine.ECS.EntityCommandBufferSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/EntityCommandBufferSystem.cs:34`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 实体命令缓冲系统：管理 ECB 的创建和回放。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PendingCommandCount` | 48 | summary>待回放的命令总数</summary> |
| `int PendingBufferCount` | 63 | summary>待回放的 ECB 数</summary> |
| `ECBStats Stats` | 75 |  |
| `EntityCommandBufferSystem(EntityManagerReal entityManager)` | 81 |  |
| `void Dispose()` | 86 |  |
| `EntityCommandBuffer CreateCommandBuffer()` | 102 | summary> |
| `ConcurrentEntityCommandBuffer CreateConcurrentCommandBuffer()` | 119 | summary> |
| `void PlaybackAll()` | 131 | summary> |
| `void Playback(EntityCommandBuffer ecb)` | 158 | summary> |

#### `YamaEngine.ECS.EntityCommandBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/EntityCommandBufferSystem.cs:191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 实体命令缓冲：记录结构修改命令，稍后回放。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CommandCount` | 198 | summary>命令数</summary> |
| `bool IsPlayedBack` | 201 | summary>是否已回放</summary> |
| `EntityReal CreateEntity()` | 213 | summary>创建实体命令。返回一个临时实体 ID，回放时会被替换为真实 ID。</summary> |
| `void DestroyEntity(EntityReal entity)` | 226 | summary>销毁实体命令。</summary> |
| `void AddComponent<T>(EntityReal entity, in T component) where T : struct` | 237 | summary>添加组件命令。</summary> |
| `void AddComponent<T>(EntityReal entity) where T : struct` | 250 | summary>添加组件（无数据，tag component）。</summary> |
| `void RemoveComponent<T>(EntityReal entity) where T : struct` | 263 | summary>移除组件命令。</summary> |
| `void SetComponent<T>(EntityReal entity, in T component) where T : struct` | 275 | summary>设置组件数据命令。</summary> |
| `void Instantiate(EntityReal prototype, int count)` | 288 | summary>批量创建实体。</summary> |
| `void PlaybackDeferred()` | 309 | summary> |
| `void PlaybackImmediate(EntityManagerReal entityManager)` | 319 | summary> |

#### `YamaEngine.ECS.ConcurrentEntityCommandBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/EntityCommandBufferSystem.cs:407`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 并发安全的 EntityCommandBuffer：可以在多线程中录制命令。 / 使用 ConcurrentQueue 保证线程安全。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CommandCount` | 415 | summary>命令数（近似值）</summary> |
| `EntityReal CreateEntity()` | 423 | summary>创建实体（线程安全）</summary> |
| `void DestroyEntity(EntityReal entity)` | 437 | summary>销毁实体（线程安全）</summary> |
| `void AddComponent<T>(EntityReal entity, in T component) where T : struct` | 448 | summary>添加组件（线程安全）</summary> |
| `void RemoveComponent<T>(EntityReal entity) where T : struct` | 461 | summary>移除组件（线程安全）</summary> |
| `void SetComponent<T>(EntityReal entity, in T component) where T : struct` | 473 | summary>设置组件数据（线程安全）</summary> |
| `void PlaybackDeferred()` | 488 | summary> |

#### `YamaEngine.ECS.ECBCommandType`

- 类别：`internal enum`
- 声明位置：`YamaEngine/ECS/EntityCommandBufferSystem.cs:508`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary>ECB 命令类型</summary>

#### `YamaEngine.ECS.ECBCommand`

- 类别：`internal struct`
- 声明位置：`YamaEngine/ECS/EntityCommandBufferSystem.cs:519`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary>ECB 命令</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ECBCommandType Type` | 521 |  |
| `EntityReal Entity` | 522 |  |
| `ComponentTypeReal ComponentType` | 523 |  |
| `object ComponentData; // 装箱的组件数据` | 524 |  |
| `int IntParam` | 525 |  |

#### `YamaEngine.ECS.ECBStats`

- 类别：`public class`
- 声明位置：`YamaEngine/ECS/EntityCommandBufferSystem.cs:529`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary>ECB 统计</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long TotalCommandsRecorded` | 531 |  |
| `long TotalCommandsPlayed` | 532 |  |
| `long TotalBuffersPlayed` | 533 |  |
| `override string ToString()` | 535 |  |

#### `YamaEngine.ECS.EntityCommandBufferExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/ECS/EntityCommandBufferSystem.cs:549`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / EntityCommandBuffer 的扩展方法。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static EntityReal CreateEntityWith<T1>(this EntityCommandBuffer ecb, in T1 c1)` | 561 | summary> |
| `static EntityReal CreateEntityWith<T1, T2>(this EntityCommandBuffer ecb,` | 572 | summary> |
| `static EntityReal CreateEntityWith<T1, T2, T3>(this EntityCommandBuffer ecb,` | 586 | summary> |

#### `YamaEngine.ECS.CommandBufferScope`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/ECS/EntityCommandBufferSystem.cs:607`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 录制作用域：用 using 语法确保 ECB 被正确提交。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CommandBufferScope(EntityCommandBuffer ecb, bool deferred = true)` | 612 |  |
| `EntityCommandBuffer Buffer` | 618 |  |
| `void Dispose()` | 620 |  |

#### `YamaEngine.ECS.ECBSystemExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/ECS/EntityCommandBufferSystem.cs:631`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / EntityCommandBufferSystem 的扩展方法。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static CommandBufferScope CreateScope(this EntityCommandBufferSystem system,` | 634 | summary>创建一个作用域，用 using 确保自动提交。</summary> |

#### `YamaEngine.ECS.EntityManagerReal`

- 类别：`public partial class`
- 声明位置：`YamaEngine/ECS/EntityCommandBufferSystem.cs:647`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary>实体管理器（占位，实际在 EntityManagerReal.cs）</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EntityReal CreateEntity()` | 650 | summary>创建实体</summary> |
| `void AddComponent(EntityReal entity, ComponentTypeReal type, object data)` | 653 | summary>添加组件</summary> |
| `void RemoveComponent(EntityReal entity, ComponentTypeReal type)` | 656 | summary>移除组件</summary> |
| `void SetComponent(EntityReal entity, ComponentTypeReal type, object data)` | 659 | summary>设置组件数据</summary> |

### 源文件 `YamaEngine/ECS/EntityComponentSystem.cs`

该文件 1312 行；下列 29 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Threading.Tasks`

#### `YamaEngine.ECS.IComponent`

- 类别：`public interface`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ECS`

#### `YamaEngine.ECS.TransformComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:22`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 24 |  |
| `Quaternion Rotation` | 25 |  |
| `Vector3 Scale` | 26 |  |
| `Matrix4x4 Matrix` | 28 |  |
| `Vector3 Forward` | 38 |  |
| `Vector3 Right` | 39 |  |
| `Vector3 Up` | 40 |  |

#### `YamaEngine.ECS.MeshComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:43`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid MeshId` | 45 |  |
| `Guid MaterialId` | 46 |  |
| `bool CastsShadow` | 47 |  |
| `bool ReceivesShadow` | 48 |  |
| `bool IsVisible` | 49 |  |
| `int TriangleCount` | 50 |  |
| `int VertexCount` | 51 |  |
| `int AssetReferenceId` | 54 |  |
| `int MaterialIndex` | 55 |  |

#### `YamaEngine.ECS.LightComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:58`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ECS`

#### `YamaEngine.ECS.LightType`

- 类别：`public enum`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LightType Type` | 61 |  |
| `Vector3 Color` | 62 |  |
| `float Intensity` | 63 |  |
| `float Range` | 64 |  |
| `float InnerConeAngle` | 65 |  |
| `float OuterConeAngle` | 66 |  |
| `bool CastsShadow` | 67 |  |
| `float ShadowBias` | 68 |  |

#### `YamaEngine.ECS.CameraComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:71`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FieldOfView` | 73 |  |
| `float AspectRatio` | 74 |  |
| `float NearClip` | 75 |  |
| `float FarClip` | 76 |  |
| `bool IsMain` | 77 |  |
| `bool IsOrthographic` | 78 |  |
| `float OrthographicSize` | 79 |  |
| `float FOV` | 82 |  |
| `float NearPlane` | 83 |  |
| `float FarPlane` | 84 |  |
| `bool IsMainCamera` | 85 |  |

#### `YamaEngine.ECS.RigidbodyComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:88`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `YamaEngine.Physics.ColliderType ColliderType` | 90 |  |
| `Vector3 ColliderSize` | 91 |  |
| `bool IsKinematic` | 92 |  |
| `float Mass` | 93 |  |

#### `YamaEngine.ECS.TagComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:96`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Tag` | 98 |  |
| `int Layer` | 99 |  |
| `uint LayerMask` | 100 |  |
| `bool IsStatic` | 101 |  |

#### `YamaEngine.ECS.RelationshipComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:104`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ParentId` | 106 |  |
| `List<int> Children` | 107 |  |

#### `YamaEngine.ECS.Entity`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:113`
- 继承/泛型尾缀：`: IEquatable<Entity>`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Index` | 115 |  |
| `readonly int Generation` | 116 |  |
| `Entity(int index, int generation)` | 118 |  |
| `static readonly Entity Null = new Entity(0, 0)` | 124 |  |
| `bool IsNull` | 126 |  |
| `bool Equals(Entity other)` | 128 |  |
| `override bool Equals(object obj)` | 129 |  |
| `override int GetHashCode()` | 130 |  |
| `static bool operator ==(Entity a, Entity b)` | 131 |  |
| `static bool operator !=(Entity a, Entity b)` | 132 |  |
| `override string ToString()` | 133 |  |

#### `YamaEngine.ECS.ComponentType`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:139`
- 继承/泛型尾缀：`: IEquatable<ComponentType>`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int TypeIndex` | 141 |  |
| `readonly int Size` | 142 |  |
| `readonly Type Type` | 143 |  |
| `bool Equals(ComponentType other)` | 152 |  |
| `override bool Equals(object obj)` | 153 |  |
| `override int GetHashCode()` | 154 |  |
| `static bool operator ==(ComponentType a, ComponentType b)` | 155 |  |
| `static bool operator !=(ComponentType a, ComponentType b)` | 156 |  |
| `static ComponentType Get<T>() where T : struct, IComponent` | 162 |  |
| `static ComponentType Get(Type type)` | 177 |  |
| `static IReadOnlyDictionary<Type, ComponentType> AllTypes` | 198 |  |

#### `YamaEngine.ECS.Chunk`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:204`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int Capacity = 128; // 每个Chunk容纳的实体数` | 206 |  |
| `readonly Archetype Archetype` | 208 |  |
| `readonly int ComponentCount` | 209 |  |
| `Chunk(Archetype archetype)` | 216 |  |
| `bool IsFull` | 231 |  |
| `bool IsEmpty` | 232 |  |
| `ref T GetComponent<T>(int indexInChunk, int componentIndex) where T : struct, IComponent` | 235 |  |
| `void SetComponent<T>(int indexInChunk, int componentIndex, in T value) where T : struct, IComponent` | 241 |  |

#### `YamaEngine.ECS.Archetype`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:271`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly ComponentType[] ComponentTypes; // 已排序` | 273 |  |
| `readonly int Hash` | 274 |  |
| `IReadOnlyList<Chunk> Chunks` | 275 |  |
| `int EntityCount` | 280 |  |
| `Archetype(ComponentType[] types)` | 282 |  |
| `bool HasComponent(ComponentType type)` | 291 |  |
| `int GetComponentIndex(ComponentType type)` | 292 |  |
| `bool MatchesQuery(ComponentType[] all, ComponentType[] any, ComponentType[] none)` | 326 |  |

#### `YamaEngine.ECS.EntityManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:358`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Generation` | 362 |  |
| `Archetype Archetype` | 363 |  |
| `Chunk Chunk` | 364 |  |
| `int IndexInChunk` | 365 |  |
| `bool IsValid` | 366 |  |
| `int EntityCount` | 376 |  |
| `event Action<Entity>? EntityCreated` | 378 |  |
| `event Action<Entity>? EntityDestroyed` | 379 |  |
| `EntityManager(int initialCapacity = 1024)` | 381 |  |
| `Entity CreateEntity(string name = null)` | 387 |  |
| `void DestroyEntity(Entity entity)` | 422 |  |
| `bool IsValid(Entity entity)` | 457 |  |
| `string GetName(Entity entity)` | 464 |  |
| `void SetName(Entity entity, string name)` | 465 |  |
| `T AddComponent<T>(Entity entity, T component) where T : struct, IComponent` | 467 |  |
| `bool HasComponent<T>(Entity entity) where T : struct, IComponent` | 535 |  |
| `T GetComponent<T>(Entity entity) where T : struct, IComponent` | 543 |  |
| `void SetComponent<T>(Entity entity, T component) where T : struct, IComponent` | 554 |  |
| `bool RemoveComponent<T>(Entity entity) where T : struct, IComponent` | 565 |  |
| `void Dispose()` | 664 |  |

#### `YamaEngine.ECS.EntityQuery`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:682`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EntityQuery(EntityManager entityManager, ComponentType[] all = null, ComponentType[] any = null, ComponentType[] none = null)` | 691 |  |
| `void Invalidate()` | 699 |  |
| `void ForEach<T1>(RefAction<T1> action)` | 717 |  |
| `void ForEach<T1, T2>(RefAction<T1, T2> action)` | 740 |  |
| `void ForEach<T1, T2, T3>(RefAction<T1, T2, T3> action)` | 767 |  |
| `List<Entity> ToEntityList()` | 798 |  |
| `int GetEntityCount()` | 813 |  |

#### `YamaEngine.ECS.EntityQueryBuilder`

- 类别：`public static class`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:823`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static EntityQuery WithAll<T1>(this EntityManager em) where T1 : struct, IComponent` | 825 |  |
| `static EntityQuery WithAll<T1, T2>(this EntityManager em)` | 827 |  |
| `static EntityQuery WithAll<T1, T2, T3>(this EntityManager em)` | 830 |  |

#### `YamaEngine.ECS.IJobForEach`

- 类别：`public interface`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:838`
- 继承/泛型尾缀：`<T1>`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ECS`

#### `YamaEngine.ECS.IJobForEach`

- 类别：`public interface`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:844`
- 继承/泛型尾缀：`<T1, T2>`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ECS`

#### `YamaEngine.ECS.IJobForEach`

- 类别：`public interface`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:851`
- 继承/泛型尾缀：`<T1, T2, T3>`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ECS`

#### `YamaEngine.ECS.JobSystem`

- 类别：`public static class`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:859`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Run<TJob, T1>(EntityQuery query, TJob job)` | 861 |  |
| `static void ParallelForEach<T1>(EntityQuery query, RefAction<T1> action)` | 872 |  |

#### `YamaEngine.ECS.SystemGroupType`

- 类别：`public enum`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:886`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ECS`

#### `YamaEngine.ECS.ISystem`

- 类别：`public interface`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:895`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ECS`

#### `YamaEngine.ECS.SystemBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:901`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract string Name` | 903 |  |
| `World World` | 904 |  |
| `EntityManager EntityManager` | 905 |  |
| `abstract void Update(float dt, EntityComponentSystem ecs)` | 907 |  |

#### `YamaEngine.ECS.SystemGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:912`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SystemGroupType Type` | 914 |  |
| `IReadOnlyList<ISystem> Systems` | 916 |  |
| `SystemGroup(SystemGroupType type)` | 918 |  |
| `void AddSystem(ISystem system)` | 923 |  |
| `void RemoveSystem(ISystem system)` | 924 |  |
| `void InsertSystem(int index, ISystem system)` | 925 |  |
| `void Clear()` | 926 |  |
| `void Update(float dt, EntityComponentSystem ecs)` | 928 |  |

#### `YamaEngine.ECS.World`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:941`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EntityManager EntityManager` | 943 |  |
| `IReadOnlyDictionary<SystemGroupType, SystemGroup> SystemGroups` | 944 |  |
| `World(string name = "DefaultWorld", int initialCapacity = 1024)` | 949 |  |
| `string Name` | 960 |  |
| `EntityComponentSystem ECS` | 963 | summary>Back-reference to the owning EntityComponentSystem (set by EntityComponentSystem ctor).</summary> |
| `Entity CreateEntity(string name = null, Vector3? position = null, Quaternion? rotation = null, Vector3? scale = null)` | 965 |  |
| `void DestroyEntity(Entity entity)` | 977 |  |
| `void AddSystem(ISystem system, SystemGroupType group = SystemGroupType.Update)` | 979 |  |
| `void RemoveSystem(ISystem system, SystemGroupType group)` | 984 |  |
| `void RemoveSystem(ISystem system)` | 989 |  |
| `EntityQuery GetQuery(ComponentType[] all = null, ComponentType[] any = null, ComponentType[] none = null)` | 995 |  |
| `void Update(float dt)` | 1006 |  |
| `void UpdateGroup(float dt, SystemGroupType groupType)` | 1014 |  |
| `void Dispose()` | 1022 |  |

#### `YamaEngine.ECS.ParallelSystemBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:1044`
- 继承/泛型尾缀：`<T1> : SystemBase`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `sealed override void Update(float dt, EntityComponentSystem ecs)` | 1049 |  |
| `abstract void Execute(Entity entity, ref T1 component1)` | 1081 |  |

#### `YamaEngine.ECS.ParallelSystemBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:1084`
- 继承/泛型尾缀：`<T1, T2> : SystemBase`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `sealed override void Update(float dt, EntityComponentSystem ecs)` | 1088 |  |
| `abstract void Execute(Entity entity, ref T1 component1, ref T2 component2)` | 1120 |  |

#### `YamaEngine.ECS.ParallelSystemBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:1123`
- 继承/泛型尾缀：`<T1, T2, T3> : SystemBase`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `sealed override void Update(float dt, EntityComponentSystem ecs)` | 1128 |  |
| `abstract void Execute(Entity entity, ref T1 component1, ref T2 component2, ref T3 component3)` | 1163 |  |

#### `YamaEngine.ECS.EntityComponentSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/EntityComponentSystem.cs:1169`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：24
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityCount` | 1175 |  |
| `int ComponentCount` | 1176 |  |
| `event Action<int>? EntityCreated` | 1189 |  |
| `event Action<int>? EntityDestroyed` | 1190 |  |
| `EntityComponentSystem()` | 1192 |  |
| `int CreateEntity(string name = null, Vector3? position = null, Quaternion? rotation = null, Vector3? scale = null)` | 1198 |  |
| `void DestroyEntity(int entityId)` | 1207 |  |
| `bool HasEntity(int id)` | 1217 |  |
| `string GetEntityName(int id)` | 1219 |  |
| `void SetEntityName(int id, string name)` | 1220 |  |
| `T AddComponent<T>(int entityId, T component) where T : struct, IComponent` | 1226 |  |
| `bool HasComponent<T>(int entityId) where T : struct, IComponent` | 1233 |  |
| `T GetComponent<T>(int entityId) where T : struct, IComponent` | 1238 |  |
| `void SetComponent<T>(int entityId, T component) where T : struct, IComponent` | 1245 |  |
| `bool RemoveComponent<T>(int entityId) where T : struct, IComponent` | 1251 |  |
| `List<int> QueryWithComponent<T>() where T : struct, IComponent` | 1256 |  |
| `List<int> QueryWithComponents<T1, T2>()` | 1271 |  |
| `IEnumerable<int> AllEntities` | 1288 |  |
| `void AddSystem(ISystem system)` | 1290 |  |
| `void RemoveSystem(ISystem system)` | 1291 |  |
| `void Update(float dt)` | 1293 |  |
| `void Clear()` | 1295 |  |
| `void Dispose()` | 1303 |  |
| `World World` | 1310 |  |

### 源文件 `YamaEngine/ECS/EntityManagerReal.cs`

该文件 622 行；下列 4 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Runtime.CompilerServices`

#### `YamaEngine.ECS.EntityReal`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/ECS/EntityManagerReal.cs:25`
- 继承/泛型尾缀：`: IEquatable<EntityReal>`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 实体标识：唯一ID + 版本号（用于检测过期引用）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Id` | 28 | summary>实体ID（在实体池中的索引）。</summary> |
| `readonly uint Version` | 31 | summary>版本号（每次销毁后递增，用于检测悬空引用）。</summary> |
| `readonly long Generation` | 34 | summary>创建计数器（全局递增，用于调试和排序）。</summary> |
| `EntityReal(int id, uint version, long generation = 0)` | 36 |  |
| `static readonly EntityReal Null = new EntityReal(0, 0, 0)` | 44 | summary>空实体。</summary> |
| `bool IsNull` | 47 | summary>是否为空实体。</summary> |
| `static implicit operator EntityReal(int id)` | 50 | summary>从int隐式转换为Entity（用于向后兼容）。</summary> |
| `static implicit operator EntityReal(Entity legacy)` | 53 | summary>从Entity（旧版）转换为EntityReal。</summary> |
| `static explicit operator Entity(EntityReal e)` | 56 | summary>转换为旧版Entity。</summary> |
| `bool Equals(EntityReal other)` | 58 |  |
| `override bool Equals(object obj)` | 59 |  |
| `override int GetHashCode()` | 60 |  |
| `static bool operator ==(EntityReal a, EntityReal b)` | 61 |  |
| `static bool operator !=(EntityReal a, EntityReal b)` | 62 |  |
| `override string ToString()` | 63 |  |

#### `YamaEngine.ECS.EntityRecord`

- 类别：`internal struct`
- 声明位置：`YamaEngine/ECS/EntityManagerReal.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 实体内部信息：存储每个实体的元数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Version` | 72 | summary>版本号。</summary> |
| `ArchetypeReal Archetype` | 75 | summary>实体所在的原型。</summary> |
| `ArchetypeChunk Chunk` | 78 | summary>实体所在的Chunk。</summary> |
| `int IndexInChunk` | 81 | summary>实体在Chunk中的本地索引。</summary> |
| `bool IsValid` | 84 | summary>实体是否有效。</summary> |
| `long Generation` | 87 | summary>创建计数。</summary> |

#### `YamaEngine.ECS.EntityManagerReal`

- 类别：`public partial class`
- 声明位置：`YamaEngine/ECS/EntityManagerReal.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 真实实体管理器：管理实体的创建、销毁、组件增删和数据读写。 / 基于Archetype存储模型，支持原型迁移。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AliveEntityCount` | 121 | summary>当前活跃实体总数。</summary> |
| `ArchetypeManager ArchetypeManager` | 124 | summary>原型管理器引用。</summary> |
| `event Action<EntityReal>? EntityCreated` | 127 | summary>实体创建事件。</summary> |
| `event Action<EntityReal>? EntityDestroyed` | 130 | summary>实体销毁事件。</summary> |
| `event Action<EntityReal, int>? EntityComponentChanged` | 133 | summary>实体组件变更事件。</summary> |
| `EntityManagerReal(int initialCapacity = 4096)` | 135 |  |
| `EntityReal CreateEntity(string name = null)` | 147 | summary> |
| `void DestroyEntity(EntityReal entity)` | 196 | summary> |
| `bool IsValid(EntityReal entity)` | 232 | summary> |
| `string GetName(EntityReal entity)` | 252 | summary> |
| `void SetName(EntityReal entity, string name)` | 264 | summary> |
| `void AddComponent<T>(EntityReal entity, T component) where T : struct` | 281 | summary> |
| `void AddComponent<T>(EntityReal entity) where T : struct` | 347 | summary> |
| `bool RemoveComponent<T>(EntityReal entity) where T : struct` | 356 | summary> |
| `void SetComponentData<T>(EntityReal entity, T data) where T : struct` | 409 | summary> |
| `T GetComponentData<T>(EntityReal entity) where T : struct` | 430 | summary> |
| `bool TryGetComponentData<T>(EntityReal entity, out T data) where T : struct` | 451 | summary> |
| `bool HasComponent<T>(EntityReal entity) where T : struct` | 474 | summary> |
| `int GetComponentTypeIndex<T>() where T : struct` | 491 | summary> |
| `IReadOnlyList<ComponentTypeReal> GetComponentTypes(EntityReal entity)` | 499 | summary> |
| `EntityQueryReal CreateQuery(params QueryDescription[] description)` | 518 | summary> |
| `EntityQueryReal CreateQuery(` | 526 | summary> |
| `IReadOnlyList<ArchetypeReal> GetAllArchetypes()` | 576 | summary>获取所有已注册的Archetype。</summary> |
| `void Dispose()` | 582 | summary>释放所有资源。</summary> |

#### `YamaEngine.ECS.QueryDescription`

- 类别：`public class`
- 声明位置：`YamaEngine/ECS/EntityManagerReal.cs:607`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 实体查询描述：定义All/Any/None组件过滤条件。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Type> All` | 610 | summary>必须包含的组件类型。</summary> |
| `List<Type> Any` | 613 | summary>任一包含的组件类型。</summary> |
| `List<Type> None` | 616 | summary>排除的组件类型。</summary> |
| `QueryDescription AllOf<T>() where T : struct` | 618 |  |
| `QueryDescription AnyOf<T>() where T : struct` | 619 |  |
| `QueryDescription NoneOf<T>() where T : struct` | 620 |  |

### 源文件 `YamaEngine/ECS/EntityQueryCache.cs`

该文件 553 行；下列 5 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Text`, `System.Threading`

#### `YamaEngine.ECS.EntityQueryCache`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/EntityQueryCache.cs:30`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 实体查询缓存：缓存查询结果，自动失效。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxCacheSize` | 43 | summary>最大缓存条目数</summary> |
| `int Count` | 46 | summary>当前缓存大小</summary> |
| `ulong CurrentVersion` | 58 | summary>当前版本号</summary> |
| `QueryCacheStats Stats` | 61 |  |
| `EntityQueryCache()` | 67 |  |
| `void Dispose()` | 71 |  |
| `bool TryGet(QueryDesc desc, out QueryResult result)` | 91 | summary> |
| `void Put(QueryDesc desc, QueryResult result)` | 127 | summary> |
| `QueryResult GetOrAdd(QueryDesc desc, Func<QueryDesc, QueryResult> factory)` | 172 | summary> |
| `void InvalidateAll()` | 197 | summary> |
| `void Clear()` | 210 | summary> |
| `void Warmup(IEnumerable<QueryDesc> queries, Func<QueryDesc, QueryResult> factory)` | 240 | summary> |
| `string GetStats()` | 259 | summary> |
| `List<CacheEntryInfo> GetEntries()` | 276 | summary> |
| `QueryResult Result` | 305 |  |
| `ulong Version` | 306 |  |
| `int HitCount` | 307 |  |
| `LinkedListNode<QueryDesc> LruNode` | 308 |  |
| `long CreatedFrame` | 309 |  |

#### `YamaEngine.ECS.QueryCacheStats`

- 类别：`public class`
- 声明位置：`YamaEngine/ECS/EntityQueryCache.cs:320`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 查询缓存统计信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long Hits` | 323 | summary>命中次数</summary> |
| `long Misses` | 326 | summary>未命中次数</summary> |
| `long Expired` | 329 | summary>过期次数</summary> |
| `long TotalEvicted` | 332 | summary>驱逐次数</summary> |
| `long TotalCached` | 335 | summary>总缓存次数</summary> |
| `long TotalQueries` | 338 | summary>总查询次数</summary> |
| `double TotalMatchTimeMs` | 341 | summary>总匹配时间（毫秒）</summary> |
| `long TotalInvalidations` | 344 | summary>总失效次数</summary> |
| `long TotalClears` | 347 | summary>总清除次数</summary> |
| `long TotalWarmups` | 350 | summary>总预热次数</summary> |
| `float HitRate` | 353 | summary>命中率</summary> |
| `double AvgMatchTimeMs` | 358 | summary>平均匹配时间</summary> |
| `override string ToString()` | 362 |  |

#### `YamaEngine.ECS.CacheEntryInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/EntityQueryCache.cs:373`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 缓存条目信息（调试用）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 375 |  |
| `int Hash` | 376 |  |
| `ulong Version` | 377 |  |
| `int HitCount` | 378 |  |
| `int EntityCount` | 379 |  |
| `int ChunkCount` | 380 |  |
| `long CreatedFrame` | 381 |  |
| `override string ToString()` | 383 |  |

#### `YamaEngine.ECS.LayeredQueryCache`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/EntityQueryCache.cs:398`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 分层查询缓存：支持按系统分组的缓存管理。 / 每个系统有自己的缓存空间，避免相互干扰。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LayerCount` | 405 | summary>层数</summary> |
| `int MaxSizePerLayer` | 417 | summary>每层最大缓存数</summary> |
| `LayeredQueryCache(int maxSizePerLayer = 128)` | 419 |  |
| `EntityQueryCache GetLayer(string layerName)` | 425 | summary>获取或创建指定层的缓存。</summary> |
| `void InvalidateAll()` | 439 | summary>使所有层的缓存失效。</summary> |
| `void Clear()` | 449 | summary>清除所有层的缓存。</summary> |
| `string GetStats()` | 459 | summary>获取所有层的统计信息。</summary> |
| `void Dispose()` | 473 |  |

#### `YamaEngine.ECS.QueryCacheManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/EntityQueryCache.cs:491`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 查询缓存管理器：统一管理全局查询缓存，与 ArchetypeManager 集成。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EntityQueryCache GlobalCache` | 500 | summary>全局缓存</summary> |
| `LayeredQueryCache LayeredCache` | 503 | summary>分层缓存</summary> |
| `QueryCacheManager(ArchetypeManager archetypeManager)` | 505 |  |
| `void Update()` | 515 | summary> |
| `QueryResult ExecuteQuery(QueryDesc desc,` | 529 | summary> |
| `QueryResult ExecuteQuery(string layer, QueryDesc desc,` | 538 | summary> |
| `void Dispose()` | 545 |  |

### 源文件 `YamaEngine/ECS/EntitySparseSet.cs`

该文件 602 行；下列 4 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Text`

#### `YamaEngine.ECS.EntitySparseSet`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/EntitySparseSet.cs:36`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 稀疏集实体存储：用稀疏集存储实体和组件。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SparseSetStats Stats` | 63 |  |
| `int Count` | 66 | summary>当前实体数</summary> |
| `int Capacity` | 69 | summary>容量</summary> |
| `int AllocatedIds` | 72 | summary>已分配的实体 ID 数（包括已回收的）</summary> |
| `int FreeIdCount` | 75 | summary>空闲 ID 数</summary> |
| `EntitySparseSet(int initialCapacity = 1024)` | 81 |  |
| `void Dispose()` | 91 |  |
| `EntityReal CreateEntity()` | 107 | summary> |
| `bool DestroyEntity(EntityReal entity)` | 145 | summary> |
| `bool Contains(EntityReal entity)` | 188 |  |
| `ReadOnlySpan<EntityReal> GetAllEntities()` | 201 | summary> |
| `void AddComponent<T>(EntityReal entity, in T component) where T : struct` | 213 | summary> |
| `bool RemoveComponent<T>(EntityReal entity) where T : struct` | 227 | summary> |
| `ref T GetComponent<T>(EntityReal entity) where T : struct` | 245 | summary> |
| `void SetComponent<T>(EntityReal entity, in T component) where T : struct` | 262 | summary> |
| `bool HasComponent<T>(EntityReal entity) where T : struct` | 276 | summary> |
| `List<EntityReal> GetEntitiesWith<T>() where T : struct` | 292 | summary> |
| `ReadOnlySpan<T> GetComponentData<T>() where T : struct` | 310 | summary> |
| `void ForEach(Action<EntityReal> action)` | 405 | summary> |
| `void ForEachWith<T>(RefQueryAction<EntityReal, T> action) where T : struct` | 417 | summary> |
| `void Clear()` | 437 | summary> |
| `string GenerateReport()` | 458 | summary> |

#### `YamaEngine.ECS.IComponentStorage`

- 类别：`internal interface`
- 声明位置：`YamaEngine/ECS/EntitySparseSet.cs:486`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 组件存储接口。 / /summary>

#### `YamaEngine.ECS.ComponentStorage`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/ECS/EntitySparseSet.cs:497`
- 继承/泛型尾缀：`<T> : IComponentStorage where T : struct`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 泛型组件存储。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ComponentStorage(int capacity)` | 502 |  |
| `ref T Get(int index)` | 508 |  |
| `void Set(int index, in T value)` | 513 |  |
| `bool Has(int index)` | 520 |  |
| `void Remove(int index)` | 526 |  |
| `void SwapRemove(int index, int lastIndex)` | 535 |  |
| `void Clear()` | 554 |  |
| `Span<T> AsSpan(int start, int length)` | 560 |  |
| `ReadOnlySpan<T> AsReadOnlySpan(int start, int length)` | 565 |  |

#### `YamaEngine.ECS.SparseSetStats`

- 类别：`public class`
- 声明位置：`YamaEngine/ECS/EntitySparseSet.cs:584`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary>稀疏集统计</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CurrentAlive` | 586 |  |
| `long TotalCreated` | 587 |  |
| `long TotalDestroyed` | 588 |  |
| `long TotalCreatedIds` | 589 |  |
| `long RecycledIds` | 590 |  |
| `long TotalComponentsAdded` | 591 |  |
| `long TotalComponentsRemoved` | 592 |  |
| `long TotalComponentsSet` | 593 |  |
| `override string ToString()` | 595 |  |

### 源文件 `YamaEngine/ECS/NavComponents.cs`

该文件 103 行；下列 4 个类型声明。
文件级 using（2）：`System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.ECS.NavAgentComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/NavComponents.cs:14`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary>导航代理配置。标记实体为可寻路的 Agent。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 17 | summary>代理半径。</summary> |
| `float Height` | 20 | summary>代理高度。</summary> |
| `float MaxSpeed` | 23 | summary>最大速度。</summary> |
| `float MaxAcceleration` | 26 | summary>最大加速度。</summary> |
| `float AngularSpeed` | 29 | summary>旋转速度 (度/秒)。</summary> |
| `float StoppingDistance` | 32 | summary>停止距离。</summary> |
| `int AvoidancePriority` | 35 | summary>避障优先级 (0=最优先)。</summary> |
| `Vector3 Velocity` | 38 | summary>当前速度。</summary> |
| `float RemainingDistance` | 41 | summary>当前路径的剩余距离。</summary> |
| `bool HasReachedDestination` | 44 | summary>是否已到达目的地。</summary> |
| `bool IsActive` | 47 | summary>是否已启用导航。</summary> |
| `Vector3 Destination` | 50 | summary>目标位置。</summary> |
| `List<Vector3>? Path` | 53 | summary>路径点列表。</summary> |

#### `YamaEngine.ECS.NavObstacleComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/NavComponents.cs:57`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary>导航障碍物。阻挡 NavAgent 的通过。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Shape` | 60 | summary>障碍物形状 (0=Box, 1=Capsule, 2=Mesh)。</summary> |
| `Vector3 Size` | 63 | summary>障碍物尺寸。</summary> |
| `bool IsActive` | 66 | summary>是否启用。</summary> |

#### `YamaEngine.ECS.PathRequestComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/NavComponents.cs:70`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary>寻路请求（短期组件，完成后移除）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Start` | 73 | summary>起点。</summary> |
| `Vector3 End` | 76 | summary>终点。</summary> |
| `int RequestId` | 79 | summary>请求 ID。</summary> |
| `bool IsCompleted` | 82 | summary>是否已完成。</summary> |
| `List<Vector3>? ResultPath` | 85 | summary>结果路径。</summary> |
| `bool FoundPath` | 88 | summary>是否成功。</summary> |

#### `YamaEngine.ECS.DynamicNavObstacleComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/NavComponents.cs:92`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary>动态障碍物区域（标记区域使 NavMesh 重新生成）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AreaType` | 95 | summary>影响的 NavMesh 区域类型。</summary> |
| `float Radius` | 98 | summary>影响范围。</summary> |
| `bool IsTemporary` | 101 | summary>是否临时阻挡。</summary> |

### 源文件 `YamaEngine/ECS/ParticleComponents.cs`

该文件 86 行；下列 2 个类型声明。
文件级 using（3）：`System`, `System.Numerics`, `YamaEngine.Particles`

#### `YamaEngine.ECS.ParticleEmitterComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/ParticleComponents.cs:20`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / ECS 粒子发射器组件。附加到实体后，由 <see cref="EcsParticleBridge"/> 驱动模拟。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 23 | summary>发射器是否激活。</summary> |
| `ParticleSystemCore? RuntimeSystem` | 26 | summary>粒子系统核心（运行时创建，不序列化）。</summary> |
| `int MaxParticles` | 29 | summary>最大粒子数。</summary> |
| `float EmissionRate` | 32 | summary>发射速率（个/秒）。</summary> |
| `float Lifetime` | 35 | summary>生命周期（秒）。</summary> |
| `Vector4 StartColor` | 38 | summary>起始颜色。</summary> |
| `float StartSize` | 41 | summary>起始大小。</summary> |
| `ParticleShapeType ShapeType` | 44 | summary>发射形状类型。</summary> |
| `float ShapeRadius` | 47 | summary>发射形状半径。</summary> |
| `float Gravity` | 50 | summary>重力/力场 (Y 轴)。</summary> |
| `float StartSpeed` | 53 | summary>起始速度。</summary> |
| `bool Looping` | 56 | summary>循环播放。</summary> |
| `ParticleSimulationSpace SimulationSpace` | 59 | summary>模拟空间。</summary> |
| `ParticleEmitterComponent()` | 61 |  |

#### `YamaEngine.ECS.ParticleShapeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/ECS/ParticleComponents.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary>粒子发射形状类型。</summary>

### 源文件 `YamaEngine/ECS/SystemBaseReal.cs`

该文件 643 行；下列 10 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Runtime.CompilerServices`, `System.Threading`

#### `YamaEngine.ECS.EntityQueryReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/SystemBaseReal.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 实体查询：根据组件类型过滤实体集合。 / 支持All（必须全部包含）、Any（包含任一）、None（全部不包含）三种过滤模式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `QueryScheduleStrategy ScheduleStrategy` | 47 | summary>调度策略。</summary> |
| `bool IsDirty` | 50 | summary>是否需要每帧重新计算匹配的原型。</summary> |
| `int CachedEntityCount` | 53 | summary>上一次查询返回的实体总数。</summary> |
| `EntityQueryReal(` | 55 |  |
| `EntityQueryReal(` | 77 |  |
| `void Invalidate()` | 88 | summary>标记查询为脏（需要重新计算匹配）。</summary> |
| `void Execute<T>(RefQueryAction<EntityReal, T> callback) where T : struct` | 115 | summary> |
| `void Execute<T1, T2>(RefQueryAction<EntityReal, T1, T2> callback)` | 140 | summary> |
| `void Execute<T1, T2, T3>(RefQueryAction<EntityReal, T1, T2, T3> callback)` | 169 | summary> |
| `EntityReal[] ToEntityArray()` | 201 | summary> |
| `List<EntityReal> ToEntityList()` | 221 | summary>返回所有匹配的实体列表。</summary> |
| `int GetEntityCount()` | 241 | summary>获取匹配的实体数量。</summary> |
| `IReadOnlyList<ArchetypeReal> GetMatchedArchetypes()` | 248 | summary>获取匹配的原型列表（只读）。</summary> |

#### `YamaEngine.ECS.ArchetypeChunkExtensions`

- 类别：`public partial class`
- 声明位置：`YamaEngine/ECS/SystemBaseReal.cs:283`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ref T GetComponentDataRef<T>(this ArchetypeChunk chunk, int entityLocalIndex, int componentTypeIndex)` | 289 |  |

#### `YamaEngine.ECS.QueryScheduleStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/ECS/SystemBaseReal.cs:306`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ECS`

#### `YamaEngine.ECS.ChunkRefAccessor`

- 类别：`public partial class`
- 声明位置：`YamaEngine/ECS/SystemBaseReal.cs:318`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ref T GetComponentDataRef<T>(ArchetypeChunk chunk, int entityLocalIndex, int componentTypeIndex)` | 325 |  |

#### `YamaEngine.ECS.UpdateInGroupAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/SystemBaseReal.cs:341`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Type GroupType` | 343 |  |
| `UpdateInGroupAttribute(Type groupType)` | 344 |  |

#### `YamaEngine.ECS.UpdateBeforeAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/SystemBaseReal.cs:349`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Type SystemType` | 351 |  |
| `UpdateBeforeAttribute(Type systemType)` | 352 |  |

#### `YamaEngine.ECS.UpdateAfterAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/SystemBaseReal.cs:357`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Type SystemType` | 359 |  |
| `UpdateAfterAttribute(Type systemType)` | 360 |  |

#### `YamaEngine.ECS.SystemBaseReal`

- 类别：`public partial class`
- 声明位置：`YamaEngine/ECS/SystemBaseReal.cs:371`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / ECS系统基类。所有自定义系统应继承此类。 / 生命周期：OnCreate → OnUpdate(dt) 每帧 → OnDestroy。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 374 | summary>系统名称。</summary> |
| `bool IsCreated` | 377 | summary>系统是否已初始化。</summary> |
| `virtual bool Enabled` | 380 | summary>系统是否已启用。</summary> |
| `EntityManagerReal EntityManager` | 386 | summary>所属EntityManager引用。</summary> |
| `int Priority` | 389 | summary>系统优先级（数值越小越先执行，同优先级保持注册顺序）。</summary> |
| `virtual void OnCreate()` | 394 | summary> |
| `virtual void OnDestroy()` | 399 | summary> |
| `virtual void OnUpdate(float dt)` | 404 | summary> |
| `virtual Type[] GetRequiredQueries()` | 429 | summary>获取此系统要求的所有查询类型。</summary> |

#### `YamaEngine.ECS.SystemGroupReal`

- 类别：`public class`
- 声明位置：`YamaEngine/ECS/SystemBaseReal.cs:440`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 系统组：管理一组系统的更新顺序。 / 使用拓扑排序（Kahn算法）处理系统间的依赖关系（UpdateBefore/UpdateAfter）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 443 | summary>系统组名称。</summary> |
| `IReadOnlyList<SystemBaseReal> Systems` | 446 | summary>组内所有系统（排序后）。</summary> |
| `bool NeedsSort` | 449 | summary>是否需要在下次更新时重新排序。</summary> |
| `double LastUpdateTimeMs` | 456 | summary>系统更新统计（上次更新的总耗时ms）。</summary> |
| `SystemGroupReal(string name = "DefaultGroup")` | 458 |  |
| `void AddSystem(SystemBaseReal system)` | 464 | summary>添加系统到组。</summary> |
| `void RemoveSystem(SystemBaseReal system)` | 477 | summary>从组中移除系统。</summary> |
| `void Update(float dt, WorldReal world)` | 489 | summary> |
| `void Dispose()` | 614 | summary>清理所有系统。</summary> |

#### `YamaEngine.ECS.ArchetypeChunkExtensions`

- 类别：`public partial class`
- 声明位置：`YamaEngine/ECS/SystemBaseReal.cs:632`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.ECS`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ref T GetArrayRef<T>(this ArchetypeChunk chunk, int entityLocalIndex, int componentTypeIndex)` | 635 |  |

### 源文件 `YamaEngine/ECS/SystemScheduler.cs`

该文件 660 行；下列 3 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Text`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.ECS.SystemScheduler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/SystemScheduler.cs:32`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：27
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 系统调度器：管理系统的注册、依赖和调度执行。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SystemCount` | 45 | summary>已注册系统数</summary> |
| `bool NeedsRebuild` | 48 | summary>是否需要重建排序</summary> |
| `SchedulerStats Stats` | 51 |  |
| `bool EnableParallelExecution` | 54 | summary>是否启用并行执行</summary> |
| `int MaxDegreeOfParallelism` | 57 | summary>最大并行度</summary> |
| `float DeltaTime` | 60 | summary>当前帧时间</summary> |
| `float WorldTime` | 63 | summary>当前世界时间</summary> |
| `ulong FrameCount` | 66 | summary>当前帧号</summary> |
| `SystemScheduler()` | 72 |  |
| `void Dispose()` | 76 |  |
| `T AddSystem<T>(T system) where T : SystemBaseReal` | 100 | summary> |
| `SystemBaseReal AddSystem(SystemBaseReal system)` | 131 | summary> |
| `bool RemoveSystem<T>() where T : SystemBaseReal` | 159 | summary> |
| `T GetSystem<T>() where T : SystemBaseReal` | 183 | summary> |
| `void SetSystemEnabled<T>(bool enabled) where T : SystemBaseReal` | 197 | summary> |
| `void AddDependency<TDep, T>()` | 218 | summary> |
| `void AddDependency(Type before, Type after)` | 237 | summary> |
| `bool RemoveDependency<TDep, T>()` | 252 | summary> |
| `void Update(float deltaTime)` | 277 | summary> |
| `string GenerateScheduleGraph()` | 512 | summary> |
| `List<(string name, double timeMs, int errorCount)> GetExecutionTimes()` | 553 | summary> |
| `SystemBaseReal System` | 569 |  |
| `Type Type` | 570 |  |
| `string Name` | 571 |  |
| `bool Enabled` | 572 |  |
| `double LastExecutionTime` | 573 |  |
| `int ErrorCount` | 574 |  |

#### `YamaEngine.ECS.SchedulerStats`

- 类别：`public class`
- 声明位置：`YamaEngine/ECS/SystemScheduler.cs:585`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 调度器统计信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long TotalFrames` | 591 | summary>总帧数</summary> |
| `int TotalSystemUpdates` | 594 | summary>系统更新总次数</summary> |
| `int TotalErrors` | 597 | summary>错误总次数</summary> |
| `override string ToString()` | 599 |  |

#### `YamaEngine.ECS.SystemBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/SystemScheduler.cs:612`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 系统构建器：简化系统的注册和依赖声明。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SystemBuilder(SystemScheduler scheduler)` | 617 |  |
| `SystemBuilder Add<T>() where T : SystemBaseReal, new()` | 623 | summary>添加系统</summary> |
| `SystemBuilder Add<T>(params Type[] dependencies) where T : SystemBaseReal, new()` | 630 | summary>添加系统并指定依赖</summary> |
| `void Build()` | 637 | summary>构建并注册所有系统</summary> |

### 源文件 `YamaEngine/ECS/UIComponents.cs`

该文件 185 行；下列 4 个类型声明。
文件级 using（3）：`System`, `System.Numerics`, `YamaEngine.UI`

#### `YamaEngine.ECS.UIElementType`

- 类别：`public enum`
- 声明位置：`YamaEngine/ECS/UIComponents.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / UI 元素类型。 / /summary>

#### `YamaEngine.ECS.UICanvasComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/UIComponents.cs:36`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / ECS UI Canvas 组件。附加到实体后，由 <see cref="EcsUIBridge"/> 创建 CanvasPanelWidget。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 39 | summary>Canvas 是否启用。</summary> |
| `Vector2 DesignSize` | 42 | summary>Canvas 设计尺寸（像素）。</summary> |
| `UICanvasRenderMode RenderMode` | 45 | summary>渲染模式：ScreenSpaceOverlay / ScreenSpaceCamera / WorldSpace。</summary> |
| `int CameraEntityId` | 48 | summary>ScreenSpaceCamera 模式下的相机实体 ID（-1 表示主相机）。</summary> |
| `Vector2 WorldSize` | 51 | summary>WorldSpace 模式下的世界尺寸。</summary> |
| `CanvasPanelWidget? RuntimeCanvas` | 54 | summary>运行时 CanvasPanelWidget 引用（不序列化）。</summary> |
| `bool ReceiveInput` | 57 | summary>是否接收输入事件。</summary> |
| `int SortOrder` | 60 | summary>排序顺序（越高越靠前）。</summary> |
| `UICanvasComponent()` | 62 |  |

#### `YamaEngine.ECS.UICanvasRenderMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/ECS/UIComponents.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / Canvas 渲染模式。 / /summary>

#### `YamaEngine.ECS.UIElementComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/UIComponents.cs:87`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：30
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / ECS UI 元素组件。附加到 Canvas 子实体，由 <see cref="EcsUIBridge"/> 创建对应的 Widget。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UIElementType ElementType` | 90 | summary>元素类型。</summary> |
| `string Name` | 93 | summary>元素名称（用于查找和绑定）。</summary> |
| `bool IsVisible` | 96 | summary>是否可见。</summary> |
| `bool IsEnabled` | 99 | summary>是否启用交互。</summary> |
| `Vector2 AnchorMin` | 102 | summary>锚点最小值 (0~1)。</summary> |
| `Vector2 AnchorMax` | 105 | summary>锚点最大值 (0~1)。</summary> |
| `Vector4 Offsets` | 108 | summary>偏移边距（像素）。</summary> |
| `Vector2 Alignment` | 111 | summary>对齐 (0~1)。</summary> |
| `Vector2 DesiredSize` | 114 | summary>期望尺寸（像素）。</summary> |
| `float Opacity` | 117 | summary>渲染透明度 (0~1)。</summary> |
| `int ZOrder` | 120 | summary>Z 顺序。</summary> |
| `string Text` | 123 |  |
| `Vector4 TextColor` | 124 |  |
| `float FontSize` | 125 |  |
| `bool TextBold` | 126 |  |
| `Vector4 BackgroundColor` | 129 |  |
| `string TextureName` | 130 |  |
| `Vector4 HoverColor` | 133 |  |
| `Vector4 PressedColor` | 134 |  |
| `string OnClickEvent` | 135 |  |
| `float MinValue` | 138 |  |
| `float MaxValue` | 139 |  |
| `float CurrentValue` | 140 |  |
| `Vector4 FillColor` | 141 |  |
| `bool IsChecked` | 144 |  |
| `string Placeholder` | 147 |  |
| `bool IsPassword` | 148 |  |
| `int MaxLength` | 149 |  |
| `Widget? RuntimeWidget` | 152 | summary>运行时 Widget 引用（不序列化）。</summary> |
| `UIElementComponent()` | 154 |  |

### 源文件 `YamaEngine/ECS/WorldManagementReal.cs`

该文件 511 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Linq`

#### `YamaEngine.ECS.FixedStepMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/ECS/WorldManagementReal.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 固定步长更新模式。 / /summary>

#### `YamaEngine.ECS.WorldReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/WorldManagementReal.cs:29`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：29
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / World：ECS的最高级容器。包含EntityManager、系统组和时间管理。 / 类似Unity的World或UE的UWorld。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 32 | summary>World名称。</summary> |
| `bool IsRunning` | 35 | summary>World是否正在运行。</summary> |
| `EntityManagerReal EntityManager` | 38 | summary>实体管理器。</summary> |
| `float DeltaTime` | 41 | summary>当前帧的DeltaTime。</summary> |
| `float ElapsedTime` | 44 | summary>从World创建以来的总时间。</summary> |
| `float Time` | 47 | summary>当前帧的时间（秒）。</summary> |
| `ulong FrameCount` | 50 | summary>帧计数。</summary> |
| `FixedStepMode StepMode` | 53 | summary>固定步长模式。</summary> |
| `float FixedDeltaTime` | 56 | summary>固定步长大小（秒）。</summary> |
| `float MaxDeltaTime` | 59 | summary>最大允许的DeltaTime（防止大跳帧）。</summary> |
| `float TimeScale` | 62 | summary>时间缩放。</summary> |
| `bool IsPaused` | 65 | summary>是否暂停。</summary> |
| `IReadOnlyDictionary<string, SystemGroupReal> SystemGroups` | 68 | summary>系统组列表（按名称索引）。</summary> |
| `IReadOnlyList<string> SystemGroupOrder` | 71 | summary>所有系统组的更新顺序。</summary> |
| `int EntityCount` | 74 | summary>实体数量快捷访问。</summary> |
| `event Action<WorldReal, float>? WorldUpdated` | 87 |  |
| `event Action<WorldReal>? WorldStarted` | 88 |  |
| `event Action<WorldReal>? WorldStopped` | 89 |  |
| `WorldReal(string name = "DefaultWorld", int initialEntityCapacity = 4096)` | 94 | summary> |
| `static WorldReal Create(string name = "DefaultWorld", int initialEntityCapacity = 4096)` | 110 | summary> |
| `void AddSystem(SystemBaseReal system, string groupName = "Update")` | 119 | summary> |
| `void RemoveSystem(SystemBaseReal system)` | 137 | summary> |
| `EntityQueryReal GetOrCreateQuery(` | 149 | summary> |
| `void PushTime(float newTime)` | 166 | summary> |
| `void Update(float dt)` | 175 | summary> |
| `void Start()` | 221 | summary> |
| `void Stop()` | 239 | summary> |
| `void ResetTime()` | 249 | summary> |
| `void Dispose()` | 261 | summary> |

#### `YamaEngine.ECS.WorldSystemManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/WorldManagementReal.cs:328`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 多World管理器：管理多个World实例的创建、销毁和数据传输。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<WorldReal> Worlds` | 331 | summary>所有活跃的World。</summary> |
| `WorldReal DefaultWorld` | 334 | summary>默认World。</summary> |
| `WorldReal ActiveWorld` | 337 | summary>当前活跃World（用于编辑器切换）。</summary> |
| `int WorldCount` | 344 | summary>World数量。</summary> |
| `event Action<WorldReal>? WorldCreated` | 346 |  |
| `event Action<WorldReal>? WorldDestroyed` | 347 |  |
| `WorldSystemManager()` | 349 |  |
| `WorldReal CreateWorld(string name, int initialEntityCapacity = 4096)` | 359 | summary> |
| `bool DestroyWorld(WorldReal world)` | 383 | summary> |
| `WorldReal GetWorld(string name)` | 409 | summary> |
| `WorldReal GetWorldAt(int index)` | 420 | summary> |
| `void UpdateAll(float dt)` | 433 | summary> |
| `EntityReal TransferEntity(WorldReal sourceWorld, EntityReal sourceEntity, WorldReal destWorld)` | 448 | summary> |
| `void Dispose()` | 498 | summary> |

### 源文件 `YamaEngine/ECS/WorldTimeSystem.cs`

该文件 693 行；下列 4 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Runtime.CompilerServices`, `System.Text`

#### `YamaEngine.ECS.WorldTimeSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/WorldTimeSystem.cs:25`
- 继承/泛型尾缀：`: SystemBaseReal`
- 公开/受保护成员：33
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 世界时间系统：管理游戏世界的各种时间。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float RealTime` | 73 | summary>真实经过的时间（秒）</summary> |
| `float GameTime` | 76 | summary>游戏时间（秒，受时间缩放影响）</summary> |
| `float DeltaTime` | 79 | summary>本帧增量时间（受时间缩放影响）</summary> |
| `float UnscaledDeltaTime` | 82 | summary>未缩放的增量时间</summary> |
| `float TimeScale` | 85 | summary>时间缩放</summary> |
| `float FixedDeltaTime` | 92 | summary>固定步长（秒）</summary> |
| `float MaxDeltaTime` | 99 | summary>最大增量时间</summary> |
| `int FrameCount` | 106 | summary>帧数</summary> |
| `float FPS` | 109 | summary>当前 FPS</summary> |
| `float SmoothDeltaTime` | 112 | summary>平滑后的 delta time</summary> |
| `bool IsPaused` | 115 | summary>是否暂停</summary> |
| `int FixedUpdateCount` | 118 | summary>本帧固定更新次数</summary> |
| `bool ShouldFixedUpdate` | 121 | summary>是否需要执行 FixedUpdate</summary> |
| `WorldTimeSystem()` | 127 |  |
| `override void OnDestroy()` | 138 |  |
| `override void OnUpdate(float deltaTime)` | 147 |  |
| `IEnumerable<float> GetFixedDeltas()` | 211 | summary> |
| `void Pause()` | 224 | summary>暂停游戏时间。</summary> |
| `void Resume()` | 232 | summary>恢复游戏时间。</summary> |
| `void SetPaused(bool paused)` | 240 | summary>强制设置暂停状态。</summary> |
| `void SetTimeScale(float scale)` | 251 | summary>设置时间缩放（1 = 正常速度）。</summary> |
| `void SlowMotion(float factor = 0.5f)` | 257 | summary>慢动作（0.5x）。</summary> |
| `void NormalSpeed()` | 263 | summary>恢复正常速度。</summary> |
| `long Schedule(float delay, Action callback, bool repeat = false)` | 279 | summary> |
| `bool Cancel(long eventId)` | 298 | summary> |
| `string GetFormattedTime(bool includeMs = false)` | 375 | summary> |
| `string GenerateReport()` | 396 | summary> |
| `long Id` | 420 |  |
| `float TriggerTime` | 421 |  |
| `float Delay` | 422 |  |
| `Action Callback` | 423 |  |
| `bool Repeat` | 424 |  |
| `bool Active` | 425 |  |

#### `YamaEngine.ECS.TimeSnapshot`

- 类别：`public struct`
- 声明位置：`YamaEngine/ECS/WorldTimeSystem.cs:437`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 时间快照：记录某个时刻的时间状态。 / 用于回放、网络同步等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float GameTime` | 439 |  |
| `float RealTime` | 440 |  |
| `float DeltaTime` | 441 |  |
| `int FrameCount` | 442 |  |
| `float TimeScale` | 443 |  |
| `bool IsPaused` | 444 |  |
| `static TimeSnapshot Capture(WorldTimeSystem timeSystem)` | 447 | summary>从 WorldTimeSystem 创建快照</summary> |
| `override string ToString()` | 460 |  |

#### `YamaEngine.ECS.Timeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/WorldTimeSystem.cs:475`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 时间轴：独立的时间线，可以暂停、倒退、加速。 / 用于过场动画、特效回放等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CurrentTime` | 485 | summary>当前时间</summary> |
| `float Duration` | 488 | summary>总时长</summary> |
| `float Speed` | 491 | summary>播放速度</summary> |
| `bool IsPlaying` | 498 | summary>是否正在播放</summary> |
| `bool Loop` | 501 | summary>是否循环</summary> |
| `float Progress` | 508 | summary>进度 (0-1)</summary> |
| `bool IsFinished` | 511 | summary>是否结束</summary> |
| `float StartOffset` | 514 | summary>开始偏移</summary> |
| `Timeline(float duration)` | 520 |  |
| `void Play()` | 527 | summary>播放</summary> |
| `void Pause()` | 535 | summary>暂停</summary> |
| `void Stop()` | 541 | summary>停止</summary> |
| `void Reset()` | 548 | summary>重置</summary> |
| `void Seek(float time)` | 554 | summary>跳转到指定时间</summary> |
| `void SeekProgress(float progress)` | 560 | summary>跳转到指定进度</summary> |
| `void Update(float deltaTime)` | 566 | summary>更新</summary> |
| `void Dispose()` | 586 |  |

#### `YamaEngine.ECS.FrameTimeProfiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ECS/WorldTimeSystem.cs:599`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.ECS`
- 源码注释摘要：summary> / 帧时间分析器：记录和分析帧时间。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SampleCount` | 609 | summary>采样数</summary> |
| `int CurrentSamples` | 612 | summary>当前样本数</summary> |
| `float MinFrameTime` | 615 | summary>最小帧时间</summary> |
| `float MaxFrameTime` | 618 | summary>最大帧时间</summary> |
| `float AvgFrameTime` | 621 | summary>平均帧时间</summary> |
| `float AvgFPS` | 624 | summary>平均 FPS</summary> |
| `FrameTimeProfiler(int sampleCount = 120)` | 626 |  |
| `void Record(float frameTime)` | 633 | summary>记录一帧的时间</summary> |
| `void Reset()` | 650 | summary>重置统计</summary> |
| `string GenerateReport()` | 660 | summary>生成报告</summary> |
| `void Dispose()` | 688 |  |

