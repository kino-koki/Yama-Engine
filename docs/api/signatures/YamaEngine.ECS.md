# 签名倒排索引 · `YamaEngine.ECS`

> 968 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 968 |
| 不同成员名 | 549 |
| 涉及类型 | 107 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Active` | `WorldTimeSystem` | `bool Active` | `YamaEngine/ECS/WorldTimeSystem.cs` | 425 |
| `ActiveWorld` | `WorldSystemManager` | `WorldReal ActiveWorld` | `YamaEngine/ECS/WorldManagementReal.cs` | 337 |
| `Add` | `BatchQueryExecutor` | `BatchQueryExecutor Add(QueryDesc desc)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 707 |
| `Add` | `ComponentBuffer` | `void Add(in T value)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 482 |
| `Add` | `SystemGroupBuilder` | `SystemGroupBuilder Add(SystemBaseReal system)` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 373 |
| `AddComponent` | `EntityManagerReal` | `void AddComponent(EntityReal entity, ComponentTypeReal type, object data)` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 653 |
| `AddDependency` | `SystemScheduler` | `void AddDependency(Type before, Type after)` | `YamaEngine/ECS/SystemScheduler.cs` | 237 |
| `AddEdgeCount` | `ArchetypeGraph` | `int AddEdgeCount` | `YamaEngine/ECS/ArchetypeGraph.cs` | 56 |
| `AddRange` | `ComponentBuffer` | `void AddRange(ReadOnlySpan<T> values)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 490 |
| `AddSortCallback` | `ComponentSystemGroup` | `void AddSortCallback(Comparison<SystemBaseReal> comparison)` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 159 |
| `AddSubGroup` | `SystemGroupBuilder` | `SystemGroupBuilder AddSubGroup(ComponentSystemGroup subgroup)` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 380 |
| `AddSystem` | `EntityComponentSystem` | `void AddSystem(ISystem system)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1290 |
| `AddSystem` | `SystemGroup` | `void AddSystem(ISystem system)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 923 |
| `AddSystem` | `SystemGroupReal` | `void AddSystem(SystemBaseReal system)` | `YamaEngine/ECS/SystemBaseReal.cs` | 464 |
| `AddSystem` | `SystemScheduler` | `SystemBaseReal AddSystem(SystemBaseReal system)` | `YamaEngine/ECS/SystemScheduler.cs` | 131 |
| `AddSystem` | `World` | `void AddSystem(ISystem system, SystemGroupType group = SystemGroupType.Update)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 979 |
| `AddSystem` | `WorldReal` | `void AddSystem(SystemBaseReal system, string groupName = "Update")` | `YamaEngine/ECS/WorldManagementReal.cs` | 119 |
| `Alignment` | `UIElementComponent` | `Vector2 Alignment` | `YamaEngine/ECS/UIComponents.cs` | 111 |
| `AliveEntityCount` | `EntityManagerReal` | `int AliveEntityCount` | `YamaEngine/ECS/EntityManagerReal.cs` | 121 |
| `All` | `QueryDesc` | `ComponentTypeReal[] All` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 298 |
| `All` | `QueryDescBuilder` | `QueryDescBuilder All(ComponentTypeReal type)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 447 |
| `All` | `QueryDescription` | `List<Type> All` | `YamaEngine/ECS/EntityManagerReal.cs` | 610 |
| `AllEntities` | `EntityComponentSystem` | `IEnumerable<int> AllEntities` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1288 |
| `AllTypes` | `ComponentType` | `static IReadOnlyDictionary<Type, ComponentType> AllTypes` | `YamaEngine/ECS/EntityComponentSystem.cs` | 198 |
| `AllTypes` | `ComponentTypeRealCache` | `static IReadOnlyDictionary<Type, ComponentTypeReal> AllTypes` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 124 |
| `AllocatedIds` | `EntitySparseSet` | `int AllocatedIds` | `YamaEngine/ECS/EntitySparseSet.cs` | 72 |
| `AnchorMax` | `UIElementComponent` | `Vector2 AnchorMax` | `YamaEngine/ECS/UIComponents.cs` | 105 |
| `AnchorMin` | `UIElementComponent` | `Vector2 AnchorMin` | `YamaEngine/ECS/UIComponents.cs` | 102 |
| `AngularSpeed` | `NavAgentComponent` | `float AngularSpeed` | `YamaEngine/ECS/NavComponents.cs` | 29 |
| `AnimationClipId` | `AnimatorComponent` | `Guid AnimationClipId` | `YamaEngine/ECS/Components.cs` | 26 |
| `Any` | `QueryDesc` | `ComponentTypeReal[] Any` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 301 |
| `Any` | `QueryDescBuilder` | `QueryDescBuilder Any(ComponentTypeReal type)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 461 |
| `Any` | `QueryDescription` | `List<Type> Any` | `YamaEngine/ECS/EntityManagerReal.cs` | 613 |
| `Archetype` | `Archetype` | `Archetype(ComponentType[] types)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 282 |
| `Archetype` | `ArchetypeChunk` | `readonly ArchetypeReal Archetype` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 192 |
| `Archetype` | `Chunk` | `readonly Archetype Archetype` | `YamaEngine/ECS/EntityComponentSystem.cs` | 208 |
| `Archetype` | `EntityManager` | `Archetype Archetype` | `YamaEngine/ECS/EntityComponentSystem.cs` | 363 |
| `Archetype` | `EntityRecord` | `ArchetypeReal Archetype` | `YamaEngine/ECS/EntityManagerReal.cs` | 75 |
| `ArchetypeChunk` | `ArchetypeChunk` | `ArchetypeChunk(ArchetypeReal archetype)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 211 |
| `ArchetypeChunkArray` | `ArchetypeChunkArray` | `ArchetypeChunkArray(ArchetypeChunk[] chunks)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 534 |
| `ArchetypeCount` | `ArchetypeManager` | `int ArchetypeCount` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 652 |
| `ArchetypeGraph` | `ArchetypeGraph` | `ArchetypeGraph(ArchetypeManager archetypeManager)` | `YamaEngine/ECS/ArchetypeGraph.cs` | 68 |
| `ArchetypeHash` | `ArchetypeReal` | `readonly int ArchetypeHash` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 457 |
| `ArchetypeManager` | `EntityManagerReal` | `ArchetypeManager ArchetypeManager` | `YamaEngine/ECS/EntityManagerReal.cs` | 124 |
| `ArchetypeQuerySystem` | `ArchetypeQuerySystem` | `ArchetypeQuerySystem(ArchetypeManager archetypeManager)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 57 |
| `ArchetypeReal` | `ArchetypeReal` | `ArchetypeReal(IReadOnlyList<ComponentTypeReal> componentTypes)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 471 |
| `AreaType` | `DynamicNavObstacleComponent` | `int AreaType` | `YamaEngine/ECS/NavComponents.cs` | 95 |
| `AsByteSpan` | `DynamicComponentAccessor` | `Span<byte> AsByteSpan()` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 446 |
| `AsReadOnlySpan` | `ComponentBuffer` | `ReadOnlySpan<T> AsReadOnlySpan()` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 500 |
| `AsReadOnlySpan` | `ComponentDataAccessor` | `ReadOnlySpan<T> AsReadOnlySpan()` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 75 |
| `AsReadOnlySpan` | `ComponentStorage` | `ReadOnlySpan<T> AsReadOnlySpan(int start, int length)` | `YamaEngine/ECS/EntitySparseSet.cs` | 565 |
| `AsSpan` | `ComponentBuffer` | `Span<T> AsSpan()` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 497 |
| `AsSpan` | `ComponentDataAccessor` | `Span<T> AsSpan()` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 70 |
| `AsSpan` | `ComponentStorage` | `Span<T> AsSpan(int start, int length)` | `YamaEngine/ECS/EntitySparseSet.cs` | 560 |
| `AsSpan` | `EntityAccessor` | `Span<EntityReal> AsSpan()` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 301 |
| `AsSpan` | `NativeArray` | `Span<T> AsSpan()` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 626 |
| `AsSpan` | `NativeArray` | `Span<T> AsSpan(int start, int length)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 629 |
| `AsSpan` | `ReadOnlyComponentDataAccessor` | `ReadOnlySpan<T> AsSpan()` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 236 |
| `AspectRatio` | `CameraComponent` | `float AspectRatio` | `YamaEngine/ECS/EntityComponentSystem.cs` | 74 |
| `AssetReferenceId` | `MeshComponent` | `int AssetReferenceId` | `YamaEngine/ECS/EntityComponentSystem.cs` | 54 |
| `AutoPlay` | `TimelineComponent` | `bool AutoPlay` | `YamaEngine/ECS/Components.cs` | 106 |
| `AvgFPS` | `FrameTimeProfiler` | `float AvgFPS` | `YamaEngine/ECS/WorldTimeSystem.cs` | 624 |
| `AvgFrameTime` | `FrameTimeProfiler` | `float AvgFrameTime` | `YamaEngine/ECS/WorldTimeSystem.cs` | 621 |
| `AvgMatchTimeMs` | `QueryCacheStats` | `double AvgMatchTimeMs` | `YamaEngine/ECS/EntityQueryCache.cs` | 356 |
| `AvoidancePriority` | `NavAgentComponent` | `int AvoidancePriority` | `YamaEngine/ECS/NavComponents.cs` | 35 |
| `BackgroundColor` | `UIElementComponent` | `Vector4 BackgroundColor` | `YamaEngine/ECS/UIComponents.cs` | 129 |
| `BatchQueryExecutor` | `BatchQueryExecutor` | `BatchQueryExecutor(ArchetypeQuerySystem system)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 701 |
| `BlendDuration` | `AnimatorStateComponent` | `float BlendDuration` | `YamaEngine/ECS/Components.cs` | 78 |
| `BlendTime` | `AnimatorStateComponent` | `float BlendTime` | `YamaEngine/ECS/Components.cs` | 81 |
| `BlendWeight` | `AnimatorStateComponent` | `float BlendWeight` | `YamaEngine/ECS/Components.cs` | 75 |
| `BoneMatrices` | `AnimatorComponent` | `Matrix4x4[]? BoneMatrices` | `YamaEngine/ECS/Components.cs` | 47 |
| `BoolParameters` | `AnimatorStateComponent` | `Dictionary<string, bool> BoolParameters` | `YamaEngine/ECS/Components.cs` | 87 |
| `Buffer` | `CommandBufferScope` | `EntityCommandBuffer Buffer` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 618 |
| `Build` | `QueryDescBuilder` | `QueryDesc Build()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 489 |
| `Build` | `SystemBuilder` | `void Build()` | `YamaEngine/ECS/SystemScheduler.cs` | 637 |
| `Build` | `SystemGroupBuilder` | `ComponentSystemGroup Build()` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 396 |
| `CHUNK_SIZE` | `ArchetypeChunk` | `const int CHUNK_SIZE = 16 * 1024` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 186 |
| `CacheHits` | `ArchetypeQuerySystem` | `int CacheHits` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 48 |
| `CacheHits` | `GraphStats` | `long CacheHits` | `YamaEngine/ECS/ArchetypeGraph.cs` | 465 |
| `CacheMisses` | `ArchetypeQuerySystem` | `int CacheMisses` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 51 |
| `CacheMisses` | `GraphStats` | `long CacheMisses` | `YamaEngine/ECS/ArchetypeGraph.cs` | 466 |
| `CachedEntityCount` | `EntityQueryReal` | `int CachedEntityCount` | `YamaEngine/ECS/SystemBaseReal.cs` | 53 |
| `Callback` | `WorldTimeSystem` | `Action Callback` | `YamaEngine/ECS/WorldTimeSystem.cs` | 423 |
| `CameraEntityId` | `UICanvasComponent` | `int CameraEntityId` | `YamaEngine/ECS/UIComponents.cs` | 48 |
| `Cancel` | `WorldTimeSystem` | `bool Cancel(long eventId)` | `YamaEngine/ECS/WorldTimeSystem.cs` | 298 |
| `Capacity` | `Chunk` | `const int Capacity = 128; // 每个Chunk容纳的实体数` | `YamaEngine/ECS/EntityComponentSystem.cs` | 206 |
| `Capacity` | `ComponentBuffer` | `int Capacity` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 467 |
| `Capacity` | `EntitySparseSet` | `int Capacity` | `YamaEngine/ECS/EntitySparseSet.cs` | 69 |
| `Capture` | `TimeSnapshot` | `static TimeSnapshot Capture(WorldTimeSystem timeSystem)` | `YamaEngine/ECS/WorldTimeSystem.cs` | 447 |
| `CastsShadow` | `LightType` | `bool CastsShadow` | `YamaEngine/ECS/EntityComponentSystem.cs` | 67 |
| `CastsShadow` | `MeshComponent` | `bool CastsShadow` | `YamaEngine/ECS/EntityComponentSystem.cs` | 47 |
| `ChangeFilteredQuery` | `ChangeFilteredQuery` | `ChangeFilteredQuery(ArchetypeQuerySystem system, QueryDesc desc,` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 625 |
| `Children` | `RelationshipComponent` | `List<int> Children` | `YamaEngine/ECS/EntityComponentSystem.cs` | 107 |
| `Chunk` | `Chunk` | `Chunk(Archetype archetype)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 216 |
| `Chunk` | `EntityManager` | `Chunk Chunk` | `YamaEngine/ECS/EntityComponentSystem.cs` | 364 |
| `Chunk` | `EntityRecord` | `ArchetypeChunk Chunk` | `YamaEngine/ECS/EntityManagerReal.cs` | 78 |
| `ChunkCount` | `ArchetypeChunkArray` | `int ChunkCount` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 526 |
| `ChunkCount` | `CacheEntryInfo` | `int ChunkCount` | `YamaEngine/ECS/EntityQueryCache.cs` | 378 |
| `ChunkCount` | `ComponentChunkIterator` | `int ChunkCount` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 58 |
| `ChunkCount` | `QueryResult` | `int ChunkCount` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 402 |
| `ChunkFilter` | `ChunkFilter` | `ChunkFilter(ComponentChunkIterator iterator, Func<ArchetypeChunk, bool> filter)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 717 |
| `ChunkIterator` | `ChunkIterator` | `ChunkIterator(List<ArchetypeChunk> chunks)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 516 |
| `Chunks` | `Archetype` | `IReadOnlyList<Chunk> Chunks` | `YamaEngine/ECS/EntityComponentSystem.cs` | 275 |
| `Chunks` | `ArchetypeReal` | `IReadOnlyList<ArchetypeChunk> Chunks` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 463 |
| `Chunks` | `QueryResult` | `List<ArchetypeChunk> Chunks` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 396 |
| `Clear` | `BatchQueryExecutor` | `void Clear()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 738 |
| `Clear` | `ComponentBuffer` | `void Clear()` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 503 |
| `Clear` | `ComponentStorage` | `void Clear()` | `YamaEngine/ECS/EntitySparseSet.cs` | 554 |
| `Clear` | `EntityComponentSystem` | `void Clear()` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1295 |
| `Clear` | `EntityQueryCache` | `void Clear()` | `YamaEngine/ECS/EntityQueryCache.cs` | 208 |
| `Clear` | `EntitySparseSet` | `void Clear()` | `YamaEngine/ECS/EntitySparseSet.cs` | 437 |
| `Clear` | `LayeredQueryCache` | `void Clear()` | `YamaEngine/ECS/EntityQueryCache.cs` | 447 |
| `Clear` | `SystemGroup` | `void Clear()` | `YamaEngine/ECS/EntityComponentSystem.cs` | 926 |
| `ClearCache` | `ArchetypeQuerySystem` | `void ClearCache()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 272 |
| `ColliderSize` | `RigidbodyComponent` | `Vector3 ColliderSize` | `YamaEngine/ECS/EntityComponentSystem.cs` | 91 |
| `ColliderType` | `RigidbodyComponent` | `YamaEngine.Physics.ColliderType ColliderType` | `YamaEngine/ECS/EntityComponentSystem.cs` | 90 |
| `Color` | `LightType` | `Vector3 Color` | `YamaEngine/ECS/EntityComponentSystem.cs` | 62 |
| `CommandBufferScope` | `CommandBufferScope` | `CommandBufferScope(EntityCommandBuffer ecb, bool deferred = true)` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 612 |
| `CommandCount` | `ConcurrentEntityCommandBuffer` | `int CommandCount` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 415 |
| `CommandCount` | `EntityCommandBuffer` | `int CommandCount` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 198 |
| `Comparison` | `ComponentSystemGroup` | `Comparison<SystemBaseReal> Comparison` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 266 |
| `Component` | `EntityComponentAccessor` | `ComponentDataAccessor<T> Component` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 314 |
| `Component` | `MigrationStep` | `ComponentTypeReal Component` | `YamaEngine/ECS/ArchetypeGraph.cs` | 453 |
| `Component1` | `EntityComponentAccessor` | `ComponentDataAccessor<T1> Component1` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 337 |
| `Component2` | `EntityComponentAccessor` | `ComponentDataAccessor<T2> Component2` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 338 |
| `ComponentBuffer` | `ComponentBuffer` | `ComponentBuffer(int capacity)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 475 |
| `ComponentChunkIterator` | `ComponentChunkIterator` | `ComponentChunkIterator(List<ArchetypeChunk> chunks)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 72 |
| `ComponentCount` | `Chunk` | `readonly int ComponentCount` | `YamaEngine/ECS/EntityComponentSystem.cs` | 209 |
| `ComponentCount` | `EntityComponentSystem` | `int ComponentCount` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1176 |
| `ComponentDataAccessor` | `ComponentDataAccessor` | `ComponentDataAccessor(ArchetypeChunk chunk)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 47 |
| `ComponentDataAccessor` | `ComponentDataAccessor` | `ComponentDataAccessor(ArchetypeChunk chunk, int componentTypeIndex)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 59 |
| `ComponentDataAccessor` | `ComponentDataAccessor` | `ComponentDataAccessor(ArchetypeChunk chunk)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 151 |
| `ComponentDataAccessor` | `ComponentDataAccessor` | `ComponentDataAccessor(ArchetypeChunk chunk)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 175 |
| `ComponentDataAccessor` | `ComponentDataAccessor` | `ComponentDataAccessor(ArchetypeChunk chunk)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 202 |
| `ComponentSize` | `DynamicComponentAccessor` | `int ComponentSize` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 421 |
| `ComponentStorage` | `ComponentStorage` | `ComponentStorage(int capacity)` | `YamaEngine/ECS/EntitySparseSet.cs` | 502 |
| `ComponentSystemGroup` | `ComponentSystemGroup` | `ComponentSystemGroup(string name = null)` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 74 |
| `ComponentType` | `ArchetypeGraph` | `ComponentTypeReal ComponentType` | `YamaEngine/ECS/ArchetypeGraph.cs` | 430 |
| `ComponentType` | `DynamicComponentAccessor` | `ComponentTypeReal ComponentType` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 418 |
| `ComponentType` | `ECBCommand` | `ComponentTypeReal ComponentType` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 523 |
| `ComponentTypes` | `ArchetypeReal` | `readonly IReadOnlyList<ComponentTypeReal> ComponentTypes` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 454 |
| `ComputeDiff` | `ArchetypeGraph` | `void ComputeDiff(ArchetypeReal source, ArchetypeReal target,` | `YamaEngine/ECS/ArchetypeGraph.cs` | 345 |
| `Contains` | `EntitySparseSet` | `bool Contains(EntityReal entity)` | `YamaEngine/ECS/EntitySparseSet.cs` | 188 |
| `CopyFrom` | `ComponentDataAccessor` | `void CopyFrom(ReadOnlySpan<T> source)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 85 |
| `CopyTo` | `ComponentDataAccessor` | `void CopyTo(Span<T> destination)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 93 |
| `Count` | `ChunkFilter` | `int Count()` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 749 |
| `Count` | `ChunkIterator` | `int Count` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 541 |
| `Count` | `ComponentBuffer` | `int Count` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 470 |
| `Count` | `EntityQueryCache` | `int Count` | `YamaEngine/ECS/EntityQueryCache.cs` | 45 |
| `Count` | `EntitySparseSet` | `int Count` | `YamaEngine/ECS/EntitySparseSet.cs` | 66 |
| `Create` | `WorldReal` | `static WorldReal Create(string name = "DefaultWorld", int initialEntityCapacity = 4096)` | `YamaEngine/ECS/WorldManagementReal.cs` | 110 |
| `CreateCommandBuffer` | `EntityCommandBufferSystem` | `EntityCommandBuffer CreateCommandBuffer()` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 102 |
| `CreateConcurrentCommandBuffer` | `EntityCommandBufferSystem` | `ConcurrentEntityCommandBuffer CreateConcurrentCommandBuffer()` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 119 |
| `CreateDefault` | `DefaultSystemGroupSetup` | `static RootSystemGroup CreateDefault()` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 420 |
| `CreateEntity` | `ConcurrentEntityCommandBuffer` | `EntityReal CreateEntity()` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 423 |
| `CreateEntity` | `EntityCommandBuffer` | `EntityReal CreateEntity()` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 213 |
| `CreateEntity` | `EntityComponentSystem` | `int CreateEntity(string name = null, Vector3? position = null, Quaternion? rotation = null, Vector3? scale = null)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1198 |
| `CreateEntity` | `EntityManager` | `Entity CreateEntity(string name = null)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 387 |
| `CreateEntity` | `EntityManagerReal` | `EntityReal CreateEntity(string name = null)` | `YamaEngine/ECS/EntityManagerReal.cs` | 147 |
| `CreateEntity` | `EntityManagerReal` | `EntityReal CreateEntity()` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 650 |
| `CreateEntity` | `EntitySparseSet` | `EntityReal CreateEntity()` | `YamaEngine/ECS/EntitySparseSet.cs` | 107 |
| `CreateEntity` | `World` | `Entity CreateEntity(string name = null, Vector3? position = null, Quaternion? rotation = null, Vector3? scale = null)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 965 |
| `CreateQuery` | `ArchetypeQuerySystem` | `QueryDescBuilder CreateQuery()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 77 |
| `CreateQuery` | `EntityManagerReal` | `EntityQueryReal CreateQuery(params QueryDescription[] description)` | `YamaEngine/ECS/EntityManagerReal.cs` | 518 |
| `CreateQuery` | `EntityManagerReal` | `EntityQueryReal CreateQuery(` | `YamaEngine/ECS/EntityManagerReal.cs` | 526 |
| `CreateQueryAll` | `ArchetypeQuerySystem` | `QueryDesc CreateQueryAll(params ComponentTypeReal[] required)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 85 |
| `CreateScope` | `ECBSystemExtensions` | `static CommandBufferScope CreateScope(this EntityCommandBufferSystem system,` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 634 |
| `CreateWorld` | `WorldSystemManager` | `WorldReal CreateWorld(string name, int initialEntityCapacity = 4096)` | `YamaEngine/ECS/WorldManagementReal.cs` | 359 |
| `CreatedFrame` | `CacheEntryInfo` | `long CreatedFrame` | `YamaEngine/ECS/EntityQueryCache.cs` | 379 |
| `CreatedFrame` | `EntityQueryCache` | `long CreatedFrame` | `YamaEngine/ECS/EntityQueryCache.cs` | 307 |
| `Current` | `ChunkIterator` | `ArchetypeChunk Current` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 523 |
| `CurrentAlive` | `SparseSetStats` | `int CurrentAlive` | `YamaEngine/ECS/EntitySparseSet.cs` | 586 |
| `CurrentSamples` | `FrameTimeProfiler` | `int CurrentSamples` | `YamaEngine/ECS/WorldTimeSystem.cs` | 612 |
| `CurrentState` | `AnimatorComponent` | `string CurrentState` | `YamaEngine/ECS/Components.cs` | 29 |
| `CurrentState` | `AnimatorStateComponent` | `string CurrentState` | `YamaEngine/ECS/Components.cs` | 69 |
| `CurrentTime` | `AnimatorComponent` | `float CurrentTime` | `YamaEngine/ECS/Components.cs` | 41 |
| `CurrentTime` | `Timeline` | `float CurrentTime` | `YamaEngine/ECS/WorldTimeSystem.cs` | 485 |
| `CurrentTime` | `TimelineComponent` | `float CurrentTime` | `YamaEngine/ECS/Components.cs` | 112 |
| `CurrentValue` | `UIElementComponent` | `float CurrentValue` | `YamaEngine/ECS/UIComponents.cs` | 140 |
| `CurrentVersion` | `ArchetypeQuerySystem` | `ulong CurrentVersion` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 42 |
| `CurrentVersion` | `EntityQueryCache` | `ulong CurrentVersion` | `YamaEngine/ECS/EntityQueryCache.cs` | 57 |
| `DefaultWorld` | `WorldSystemManager` | `WorldReal DefaultWorld` | `YamaEngine/ECS/WorldManagementReal.cs` | 334 |
| `Delay` | `WorldTimeSystem` | `float Delay` | `YamaEngine/ECS/WorldTimeSystem.cs` | 422 |
| `DeltaTime` | `SystemScheduler` | `float DeltaTime` | `YamaEngine/ECS/SystemScheduler.cs` | 60 |
| `DeltaTime` | `TimeSnapshot` | `float DeltaTime` | `YamaEngine/ECS/WorldTimeSystem.cs` | 441 |
| `DeltaTime` | `WorldReal` | `float DeltaTime` | `YamaEngine/ECS/WorldManagementReal.cs` | 41 |
| `DeltaTime` | `WorldTimeSystem` | `float DeltaTime` | `YamaEngine/ECS/WorldTimeSystem.cs` | 79 |
| `Desc` | `ChangeFilteredQuery` | `QueryDesc Desc` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 620 |
| `DesignSize` | `UICanvasComponent` | `Vector2 DesignSize` | `YamaEngine/ECS/UIComponents.cs` | 42 |
| `DesiredSize` | `UIElementComponent` | `Vector2 DesiredSize` | `YamaEngine/ECS/UIComponents.cs` | 114 |
| `Destination` | `NavAgentComponent` | `Vector3 Destination` | `YamaEngine/ECS/NavComponents.cs` | 50 |
| `DestroyEntity` | `ConcurrentEntityCommandBuffer` | `void DestroyEntity(EntityReal entity)` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 437 |
| `DestroyEntity` | `EntityCommandBuffer` | `void DestroyEntity(EntityReal entity)` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 226 |
| `DestroyEntity` | `EntityComponentSystem` | `void DestroyEntity(int entityId)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1207 |
| `DestroyEntity` | `EntityManager` | `void DestroyEntity(Entity entity)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 422 |
| `DestroyEntity` | `EntityManagerReal` | `void DestroyEntity(EntityReal entity)` | `YamaEngine/ECS/EntityManagerReal.cs` | 196 |
| `DestroyEntity` | `EntitySparseSet` | `bool DestroyEntity(EntityReal entity)` | `YamaEngine/ECS/EntitySparseSet.cs` | 145 |
| `DestroyEntity` | `World` | `void DestroyEntity(Entity entity)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 977 |
| `DestroyWorld` | `WorldSystemManager` | `bool DestroyWorld(WorldReal world)` | `YamaEngine/ECS/WorldManagementReal.cs` | 383 |
| `Dispose` | `ArchetypeChunk` | `void Dispose()` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 431 |
| `Dispose` | `ArchetypeGraph` | `void Dispose()` | `YamaEngine/ECS/ArchetypeGraph.cs` | 73 |
| `Dispose` | `ArchetypeManager` | `void Dispose()` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 786 |
| `Dispose` | `ArchetypeQuerySystem` | `void Dispose()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 62 |
| `Dispose` | `CommandBufferScope` | `void Dispose()` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 620 |
| `Dispose` | `ComponentBuffer` | `void Dispose()` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 519 |
| `Dispose` | `EntityCommandBufferSystem` | `void Dispose()` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 86 |
| `Dispose` | `EntityComponentSystem` | `void Dispose()` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1303 |
| `Dispose` | `EntityManager` | `void Dispose()` | `YamaEngine/ECS/EntityComponentSystem.cs` | 664 |
| `Dispose` | `EntityManagerReal` | `void Dispose()` | `YamaEngine/ECS/EntityManagerReal.cs` | 582 |
| `Dispose` | `EntityQueryCache` | `void Dispose()` | `YamaEngine/ECS/EntityQueryCache.cs` | 70 |
| `Dispose` | `EntitySparseSet` | `void Dispose()` | `YamaEngine/ECS/EntitySparseSet.cs` | 91 |
| `Dispose` | `FrameTimeProfiler` | `void Dispose()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 688 |
| `Dispose` | `LayeredQueryCache` | `void Dispose()` | `YamaEngine/ECS/EntityQueryCache.cs` | 471 |
| `Dispose` | `NativeArray` | `void Dispose()` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 642 |
| `Dispose` | `QueryCacheManager` | `void Dispose()` | `YamaEngine/ECS/EntityQueryCache.cs` | 543 |
| `Dispose` | `SystemGroupReal` | `void Dispose()` | `YamaEngine/ECS/SystemBaseReal.cs` | 614 |
| `Dispose` | `SystemScheduler` | `void Dispose()` | `YamaEngine/ECS/SystemScheduler.cs` | 76 |
| `Dispose` | `Timeline` | `void Dispose()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 586 |
| `Dispose` | `World` | `void Dispose()` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1022 |
| `Dispose` | `WorldReal` | `void Dispose()` | `YamaEngine/ECS/WorldManagementReal.cs` | 261 |
| `Dispose` | `WorldSystemManager` | `void Dispose()` | `YamaEngine/ECS/WorldManagementReal.cs` | 498 |
| `Duration` | `AnimatorComponent` | `float Duration` | `YamaEngine/ECS/Components.cs` | 44 |
| `Duration` | `Timeline` | `float Duration` | `YamaEngine/ECS/WorldTimeSystem.cs` | 488 |
| `Duration` | `TimelineComponent` | `float Duration` | `YamaEngine/ECS/Components.cs` | 115 |
| `DynamicComponentAccessor` | `DynamicComponentAccessor` | `DynamicComponentAccessor(ArchetypeChunk chunk, ComponentTypeReal componentType)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 426 |
| `ECS` | `World` | `EntityComponentSystem ECS` | `YamaEngine/ECS/EntityComponentSystem.cs` | 963 |
| `ElapsedTime` | `WorldReal` | `float ElapsedTime` | `YamaEngine/ECS/WorldManagementReal.cs` | 44 |
| `ElementType` | `UIElementComponent` | `UIElementType ElementType` | `YamaEngine/ECS/UIComponents.cs` | 90 |
| `EmissionRate` | `ParticleEmitterComponent` | `float EmissionRate` | `YamaEngine/ECS/ParticleComponents.cs` | 32 |
| `EnableParallelExecution` | `SystemScheduler` | `bool EnableParallelExecution` | `YamaEngine/ECS/SystemScheduler.cs` | 54 |
| `Enabled` | `ComponentSystemGroup` | `override bool Enabled` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 55 |
| `Enabled` | `ParticleEmitterComponent` | `bool Enabled` | `YamaEngine/ECS/ParticleComponents.cs` | 23 |
| `Enabled` | `SystemBaseReal` | `virtual bool Enabled` | `YamaEngine/ECS/SystemBaseReal.cs` | 380 |
| `Enabled` | `SystemScheduler` | `bool Enabled` | `YamaEngine/ECS/SystemScheduler.cs` | 572 |
| `Enabled` | `UICanvasComponent` | `bool Enabled` | `YamaEngine/ECS/UIComponents.cs` | 39 |
| `End` | `PathRequestComponent` | `Vector3 End` | `YamaEngine/ECS/NavComponents.cs` | 76 |
| `Entities` | `EntityComponentAccessor` | `EntityAccessor Entities` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 313 |
| `Entities` | `EntityComponentAccessor` | `EntityAccessor Entities` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 336 |
| `EntitiesPerChunk` | `ArchetypeReal` | `int EntitiesPerChunk` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 627 |
| `Entity` | `ECBCommand` | `EntityReal Entity` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 522 |
| `Entity` | `Entity` | `Entity(int index, int generation)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 118 |
| `Entity` | `Entity` | `static readonly Entity Null = new Entity(0, 0)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 124 |
| `Entity` | `EntityReal` | `static explicit operator Entity(EntityReal e)` | `YamaEngine/ECS/EntityManagerReal.cs` | 56 |
| `EntityAccessor` | `EntityAccessor` | `EntityAccessor(ArchetypeChunk chunk)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 294 |
| `EntityCapacity` | `ArchetypeChunk` | `readonly int EntityCapacity` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 195 |
| `EntityCommandBufferSystem` | `EntityCommandBufferSystem` | `EntityCommandBufferSystem(EntityManagerReal entityManager)` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 81 |
| `EntityComponentAccessor` | `EntityComponentAccessor` | `EntityComponentAccessor(ArchetypeChunk chunk)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 318 |
| `EntityComponentAccessor` | `EntityComponentAccessor` | `EntityComponentAccessor(ArchetypeChunk chunk)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 342 |
| `EntityComponentChanged` | `EntityManagerReal` | `event Action<EntityReal, int>? EntityComponentChanged` | `YamaEngine/ECS/EntityManagerReal.cs` | 133 |
| `EntityComponentSystem` | `EntityComponentSystem` | `EntityComponentSystem()` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1192 |
| `EntityCount` | `Archetype` | `int EntityCount` | `YamaEngine/ECS/EntityComponentSystem.cs` | 280 |
| `EntityCount` | `ArchetypeChunk` | `int EntityCount` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 189 |
| `EntityCount` | `ArchetypeChunkArray` | `int EntityCount` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 529 |
| `EntityCount` | `ArchetypeReal` | `int EntityCount` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 466 |
| `EntityCount` | `CacheEntryInfo` | `int EntityCount` | `YamaEngine/ECS/EntityQueryCache.cs` | 377 |
| `EntityCount` | `ComponentChunkIterator` | `int EntityCount` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 61 |
| `EntityCount` | `EntityComponentSystem` | `int EntityCount` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1175 |
| `EntityCount` | `EntityManager` | `int EntityCount` | `YamaEngine/ECS/EntityComponentSystem.cs` | 376 |
| `EntityCount` | `QueryResult` | `int EntityCount` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 399 |
| `EntityCount` | `WorldReal` | `int EntityCount` | `YamaEngine/ECS/WorldManagementReal.cs` | 74 |
| `EntityCreated` | `EntityComponentSystem` | `event Action<int>? EntityCreated` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1189 |
| `EntityCreated` | `EntityManager` | `event Action<Entity>? EntityCreated` | `YamaEngine/ECS/EntityComponentSystem.cs` | 378 |
| `EntityCreated` | `EntityManagerReal` | `event Action<EntityReal>? EntityCreated` | `YamaEngine/ECS/EntityManagerReal.cs` | 127 |
| `EntityDestroyed` | `EntityComponentSystem` | `event Action<int>? EntityDestroyed` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1190 |
| `EntityDestroyed` | `EntityManager` | `event Action<Entity>? EntityDestroyed` | `YamaEngine/ECS/EntityComponentSystem.cs` | 379 |
| `EntityDestroyed` | `EntityManagerReal` | `event Action<EntityReal>? EntityDestroyed` | `YamaEngine/ECS/EntityManagerReal.cs` | 130 |
| `EntityManager` | `EntityManager` | `EntityManager(int initialCapacity = 1024)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 381 |
| `EntityManager` | `SystemBase` | `EntityManager EntityManager` | `YamaEngine/ECS/EntityComponentSystem.cs` | 905 |
| `EntityManager` | `SystemBaseReal` | `EntityManagerReal EntityManager` | `YamaEngine/ECS/SystemBaseReal.cs` | 386 |
| `EntityManager` | `World` | `EntityManager EntityManager` | `YamaEngine/ECS/EntityComponentSystem.cs` | 943 |
| `EntityManager` | `WorldReal` | `EntityManagerReal EntityManager` | `YamaEngine/ECS/WorldManagementReal.cs` | 38 |
| `EntityManagerReal` | `EntityManagerReal` | `EntityManagerReal(int initialCapacity = 4096)` | `YamaEngine/ECS/EntityManagerReal.cs` | 135 |
| `EntityQuery` | `EntityQuery` | `EntityQuery(EntityManager entityManager, ComponentType[] all = null, ComponentType[] any = null, ComponentType[] none = null)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 691 |
| `EntityQueryCache` | `EntityQueryCache` | `EntityQueryCache()` | `YamaEngine/ECS/EntityQueryCache.cs` | 66 |
| `EntityQueryReal` | `EntityQueryReal` | `EntityQueryReal(` | `YamaEngine/ECS/SystemBaseReal.cs` | 55 |
| `EntityQueryReal` | `EntityQueryReal` | `EntityQueryReal(` | `YamaEngine/ECS/SystemBaseReal.cs` | 77 |
| `EntityReal` | `EntityReal` | `EntityReal(int id, uint version, long generation = 0)` | `YamaEngine/ECS/EntityManagerReal.cs` | 36 |
| `EntityReal` | `EntityReal` | `static readonly EntityReal Null = new EntityReal(0, 0, 0)` | `YamaEngine/ECS/EntityManagerReal.cs` | 44 |
| `EntityReal` | `EntityReal` | `static implicit operator EntityReal(int id)` | `YamaEngine/ECS/EntityManagerReal.cs` | 50 |
| `EntityReal` | `EntityReal` | `static implicit operator EntityReal(Entity legacy)` | `YamaEngine/ECS/EntityManagerReal.cs` | 53 |
| `EntitySparseSet` | `EntitySparseSet` | `EntitySparseSet(int initialCapacity = 1024)` | `YamaEngine/ECS/EntitySparseSet.cs` | 81 |
| `Equals` | `ArchetypeGraph` | `bool Equals(GraphEdge other)` | `YamaEngine/ECS/ArchetypeGraph.cs` | 432 |
| `Equals` | `ArchetypeGraph` | `override bool Equals(object obj)` | `YamaEngine/ECS/ArchetypeGraph.cs` | 433 |
| `Equals` | `ComponentType` | `bool Equals(ComponentType other)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 152 |
| `Equals` | `ComponentType` | `override bool Equals(object obj)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 153 |
| `Equals` | `ComponentTypeReal` | `bool Equals(ComponentTypeReal other)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 39 |
| `Equals` | `ComponentTypeReal` | `override bool Equals(object obj)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 40 |
| `Equals` | `Entity` | `bool Equals(Entity other)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 128 |
| `Equals` | `Entity` | `override bool Equals(object obj)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 129 |
| `Equals` | `EntityReal` | `bool Equals(EntityReal other)` | `YamaEngine/ECS/EntityManagerReal.cs` | 58 |
| `Equals` | `EntityReal` | `override bool Equals(object obj)` | `YamaEngine/ECS/EntityManagerReal.cs` | 59 |
| `Equals` | `QueryDesc` | `bool Equals(QueryDesc other)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 324 |
| `Equals` | `QueryDesc` | `override bool Equals(object obj)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 330 |
| `Equals` | `TypeSet` | `bool Equals(TypeSet other)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 153 |
| `Equals` | `TypeSet` | `override bool Equals(object obj)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 165 |
| `ErrorCount` | `SystemScheduler` | `int ErrorCount` | `YamaEngine/ECS/SystemScheduler.cs` | 574 |
| `Execute` | `ArchetypeQuerySystem` | `QueryResult Execute(QueryDesc desc)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 110 |
| `Execute` | `BatchQueryExecutor` | `QueryResult[] Execute()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 714 |
| `Execute` | `ParallelSystemBase` | `abstract void Execute(Entity entity, ref T1 component1)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1081 |
| `Execute` | `ParallelSystemBase` | `abstract void Execute(Entity entity, ref T1 component1, ref T2 component2)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1120 |
| `Execute` | `ParallelSystemBase` | `abstract void Execute(Entity entity, ref T1 component1, ref T2 component2, ref T3 component3)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1163 |
| `ExecuteChanged` | `ChangeFilteredQuery` | `QueryResult ExecuteChanged()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 638 |
| `ExecuteQuery` | `QueryCacheManager` | `QueryResult ExecuteQuery(QueryDesc desc,` | `YamaEngine/ECS/EntityQueryCache.cs` | 527 |
| `ExecuteQuery` | `QueryCacheManager` | `QueryResult ExecuteQuery(string layer, QueryDesc desc,` | `YamaEngine/ECS/EntityQueryCache.cs` | 536 |
| `Expired` | `QueryCacheStats` | `long Expired` | `YamaEngine/ECS/EntityQueryCache.cs` | 327 |
| `FOV` | `CameraComponent` | `float FOV` | `YamaEngine/ECS/EntityComponentSystem.cs` | 82 |
| `FPS` | `WorldTimeSystem` | `float FPS` | `YamaEngine/ECS/WorldTimeSystem.cs` | 109 |
| `FarClip` | `CameraComponent` | `float FarClip` | `YamaEngine/ECS/EntityComponentSystem.cs` | 76 |
| `FarPlane` | `CameraComponent` | `float FarPlane` | `YamaEngine/ECS/EntityComponentSystem.cs` | 84 |
| `FieldOfView` | `CameraComponent` | `float FieldOfView` | `YamaEngine/ECS/EntityComponentSystem.cs` | 73 |
| `FillColor` | `UIElementComponent` | `Vector4 FillColor` | `YamaEngine/ECS/UIComponents.cs` | 141 |
| `FindMatchingArchetypes` | `ArchetypeManager` | `List<ArchetypeReal> FindMatchingArchetypes(int[] allTypes, int[] anyTypes, int[] noneTypes)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 750 |
| `FindPath` | `ArchetypeGraph` | `List<MigrationStep> FindPath(ArchetypeReal source, ArchetypeReal target)` | `YamaEngine/ECS/ArchetypeGraph.cs` | 277 |
| `First` | `ComponentDataAccessor` | `ComponentDataAccessor<T1> First` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 146 |
| `First` | `ComponentDataAccessor` | `ComponentDataAccessor<T1> First` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 169 |
| `First` | `ComponentDataAccessor` | `ComponentDataAccessor<T1> First` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 195 |
| `FixedDeltaTime` | `FixedStepSimulationSystemGroup` | `float FixedDeltaTime` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 316 |
| `FixedDeltaTime` | `WorldReal` | `float FixedDeltaTime` | `YamaEngine/ECS/WorldManagementReal.cs` | 56 |
| `FixedDeltaTime` | `WorldTimeSystem` | `float FixedDeltaTime` | `YamaEngine/ECS/WorldTimeSystem.cs` | 92 |
| `FixedStepSimulationSystemGroup` | `FixedStepSimulationSystemGroup` | `FixedStepSimulationSystemGroup() : base("FixedStepSimulation")` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 325 |
| `FixedUpdateCount` | `WorldTimeSystem` | `int FixedUpdateCount` | `YamaEngine/ECS/WorldTimeSystem.cs` | 118 |
| `FloatParameters` | `AnimatorStateComponent` | `Dictionary<string, float> FloatParameters` | `YamaEngine/ECS/Components.cs` | 84 |
| `FontSize` | `UIElementComponent` | `float FontSize` | `YamaEngine/ECS/UIComponents.cs` | 125 |
| `ForEach` | `ChunkFilter` | `void ForEach(Action<ArchetypeChunk> action)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 724 |
| `ForEach` | `EntitySparseSet` | `void ForEach(Action<EntityReal> action)` | `YamaEngine/ECS/EntitySparseSet.cs` | 405 |
| `ForEachChunk` | `ComponentChunkIterator` | `void ForEachChunk(Action<ArchetypeChunk> action)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 86 |
| `ForEachChunk` | `ComponentChunkIterator` | `void ForEachChunk(Action<ArchetypeChunk, int> action)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 98 |
| `ForEachEntity` | `ComponentChunkIterator` | `void ForEachEntity(Action<EntityReal> action)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 111 |
| `ForEachIndex` | `IndexedChunkIterator` | `void ForEachIndex(Action<ArchetypeChunk, int, int> action)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 671 |
| `ForEachParallel` | `ComponentChunkIterator` | `void ForEachParallel(Action<ArchetypeChunk> action)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 323 |
| `Forward` | `TransformComponent` | `Vector3 Forward` | `YamaEngine/ECS/EntityComponentSystem.cs` | 38 |
| `FoundPath` | `PathRequestComponent` | `bool FoundPath` | `YamaEngine/ECS/NavComponents.cs` | 88 |
| `Fourth` | `ComponentDataAccessor` | `ComponentDataAccessor<T4> Fourth` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 198 |
| `FrameCount` | `SystemScheduler` | `ulong FrameCount` | `YamaEngine/ECS/SystemScheduler.cs` | 66 |
| `FrameCount` | `TimeSnapshot` | `int FrameCount` | `YamaEngine/ECS/WorldTimeSystem.cs` | 442 |
| `FrameCount` | `WorldReal` | `ulong FrameCount` | `YamaEngine/ECS/WorldManagementReal.cs` | 50 |
| `FrameCount` | `WorldTimeSystem` | `int FrameCount` | `YamaEngine/ECS/WorldTimeSystem.cs` | 106 |
| `FrameTimeProfiler` | `FrameTimeProfiler` | `FrameTimeProfiler(int sampleCount = 120)` | `YamaEngine/ECS/WorldTimeSystem.cs` | 626 |
| `FreeIdCount` | `EntitySparseSet` | `int FreeIdCount` | `YamaEngine/ECS/EntitySparseSet.cs` | 75 |
| `GameTime` | `TimeSnapshot` | `float GameTime` | `YamaEngine/ECS/WorldTimeSystem.cs` | 439 |
| `GameTime` | `WorldTimeSystem` | `float GameTime` | `YamaEngine/ECS/WorldTimeSystem.cs` | 76 |
| `GenerateReport` | `EntitySparseSet` | `string GenerateReport()` | `YamaEngine/ECS/EntitySparseSet.cs` | 458 |
| `GenerateReport` | `FrameTimeProfiler` | `string GenerateReport()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 660 |
| `GenerateReport` | `WorldTimeSystem` | `string GenerateReport()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 396 |
| `GenerateScheduleGraph` | `SystemScheduler` | `string GenerateScheduleGraph()` | `YamaEngine/ECS/SystemScheduler.cs` | 512 |
| `Generation` | `Entity` | `readonly int Generation` | `YamaEngine/ECS/EntityComponentSystem.cs` | 116 |
| `Generation` | `EntityManager` | `int Generation` | `YamaEngine/ECS/EntityComponentSystem.cs` | 362 |
| `Generation` | `EntityReal` | `readonly long Generation` | `YamaEngine/ECS/EntityManagerReal.cs` | 34 |
| `Generation` | `EntityRecord` | `long Generation` | `YamaEngine/ECS/EntityManagerReal.cs` | 87 |
| `Get` | `ComponentStorage` | `ref T Get(int index)` | `YamaEngine/ECS/EntitySparseSet.cs` | 508 |
| `Get` | `ComponentType` | `static ComponentType Get(Type type)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 177 |
| `Get` | `ComponentTypeRealCache` | `static ComponentTypeReal Get(Type type)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 75 |
| `Get` | `DynamicComponentAccessor` | `object Get(int index)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 433 |
| `GetAddMigrationTarget` | `ArchetypeManager` | `ArchetypeReal GetAddMigrationTarget(ArchetypeReal source, ComponentTypeReal componentToAdd)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 687 |
| `GetAddMultipleTarget` | `ArchetypeGraph` | `ArchetypeReal GetAddMultipleTarget(ArchetypeReal source, params ComponentTypeReal[] componentsToAdd)` | `YamaEngine/ECS/ArchetypeGraph.cs` | 238 |
| `GetAddTarget` | `ArchetypeGraph` | `ArchetypeReal GetAddTarget(ArchetypeReal source, ComponentTypeReal componentToAdd)` | `YamaEngine/ECS/ArchetypeGraph.cs` | 114 |
| `GetAllArchetypes` | `ArchetypeManager` | `IReadOnlyList<ArchetypeReal> GetAllArchetypes()` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 765 |
| `GetAllArchetypes` | `EntityManagerReal` | `IReadOnlyList<ArchetypeReal> GetAllArchetypes()` | `YamaEngine/ECS/EntityManagerReal.cs` | 576 |
| `GetAllEntities` | `EntitySparseSet` | `ReadOnlySpan<EntityReal> GetAllEntities()` | `YamaEngine/ECS/EntitySparseSet.cs` | 201 |
| `GetCacheStats` | `ArchetypeQuerySystem` | `string GetCacheStats()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 278 |
| `GetChunkAndLocalIndex` | `ArchetypeReal` | `void GetChunkAndLocalIndex(int globalEntityIndex, out ArchetypeChunk chunk, out int localIndex)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 595 |
| `GetChunkIndex` | `ArchetypeReal` | `int GetChunkIndex(int globalEntityIndex)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 614 |
| `GetChunkIterator` | `QueryResult` | `ChunkIterator GetChunkIterator()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 411 |
| `GetComponentIndex` | `Archetype` | `int GetComponentIndex(ComponentType type)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 292 |
| `GetComponentOffset` | `ArchetypeChunk` | `int GetComponentOffset(int componentTypeIndex)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 268 |
| `GetComponentTypeIndex` | `ArchetypeReal` | `int GetComponentTypeIndex(int typeIndex)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 490 |
| `GetComponentTypes` | `EntityManagerReal` | `IReadOnlyList<ComponentTypeReal> GetComponentTypes(EntityReal entity)` | `YamaEngine/ECS/EntityManagerReal.cs` | 499 |
| `GetEntities` | `ArchetypeChunkArray` | `EntityReal[] GetEntities()` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 586 |
| `GetEntities` | `ArchetypeQuerySystem` | `List<EntityReal> GetEntities(QueryDesc desc)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 147 |
| `GetEntitiesInRange` | `ArchetypeChunk` | `void GetEntitiesInRange(int startIndex, List<EntityReal> result)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 409 |
| `GetEntity` | `ArchetypeChunk` | `EntityReal GetEntity(int localIndex)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 323 |
| `GetEntityAccessor` | `ComponentAccessorExtensions` | `static EntityAccessor GetEntityAccessor(this ArchetypeChunk chunk)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 378 |
| `GetEntityCount` | `ArchetypeQuerySystem` | `int GetEntityCount(QueryDesc desc)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 137 |
| `GetEntityCount` | `EntityQuery` | `int GetEntityCount()` | `YamaEngine/ECS/EntityComponentSystem.cs` | 813 |
| `GetEntityCount` | `EntityQueryReal` | `int GetEntityCount()` | `YamaEngine/ECS/SystemBaseReal.cs` | 241 |
| `GetEntityName` | `EntityComponentSystem` | `string GetEntityName(int id)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1219 |
| `GetEntityOffset` | `ArchetypeChunkArray` | `int GetEntityOffset(int chunkIndex)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 549 |
| `GetEntries` | `EntityQueryCache` | `List<CacheEntryInfo> GetEntries()` | `YamaEngine/ECS/EntityQueryCache.cs` | 274 |
| `GetEnumerator` | `ComponentChunkIterator` | `List<ArchetypeChunk>.Enumerator GetEnumerator()` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 500 |
| `GetExecutionTimes` | `SystemScheduler` | `List<(string name, double timeMs, int errorCount)> GetExecutionTimes()` | `YamaEngine/ECS/SystemScheduler.cs` | 553 |
| `GetFirst` | `ComponentDataAccessor` | `ref T GetFirst()` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 109 |
| `GetFixedDeltas` | `WorldTimeSystem` | `IEnumerable<float> GetFixedDeltas()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 211 |
| `GetFormattedTime` | `WorldTimeSystem` | `string GetFormattedTime(bool includeMs = false)` | `YamaEngine/ECS/WorldTimeSystem.cs` | 375 |
| `GetHashCode` | `ArchetypeGraph` | `override int GetHashCode()` | `YamaEngine/ECS/ArchetypeGraph.cs` | 434 |
| `GetHashCode` | `ComponentType` | `override int GetHashCode()` | `YamaEngine/ECS/EntityComponentSystem.cs` | 154 |
| `GetHashCode` | `ComponentTypeReal` | `override int GetHashCode()` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 41 |
| `GetHashCode` | `Entity` | `override int GetHashCode()` | `YamaEngine/ECS/EntityComponentSystem.cs` | 130 |
| `GetHashCode` | `EntityReal` | `override int GetHashCode()` | `YamaEngine/ECS/EntityManagerReal.cs` | 60 |
| `GetHashCode` | `QueryDesc` | `override int GetHashCode()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 332 |
| `GetHashCode` | `TypeSet` | `override int GetHashCode()` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 166 |
| `GetLast` | `ComponentDataAccessor` | `ref T GetLast()` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 114 |
| `GetLayer` | `LayeredQueryCache` | `EntityQueryCache GetLayer(string layerName)` | `YamaEngine/ECS/EntityQueryCache.cs` | 423 |
| `GetLocalIndex` | `ArchetypeChunk` | `int GetLocalIndex(EntityReal entity)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 276 |
| `GetMatchedArchetypes` | `EntityQueryReal` | `IReadOnlyList<ArchetypeReal> GetMatchedArchetypes()` | `YamaEngine/ECS/SystemBaseReal.cs` | 248 |
| `GetName` | `EntityManager` | `string GetName(Entity entity)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 464 |
| `GetName` | `EntityManagerReal` | `string GetName(EntityReal entity)` | `YamaEngine/ECS/EntityManagerReal.cs` | 252 |
| `GetOrAdd` | `EntityQueryCache` | `QueryResult GetOrAdd(QueryDesc desc, Func<QueryDesc, QueryResult> factory)` | `YamaEngine/ECS/EntityQueryCache.cs` | 170 |
| `GetOrCreateArchetype` | `ArchetypeManager` | `ArchetypeReal GetOrCreateArchetype(IReadOnlyList<ComponentTypeReal> componentTypes)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 660 |
| `GetOrCreateArchetype` | `ArchetypeManager` | `ArchetypeReal GetOrCreateArchetype(params ComponentTypeReal[] componentTypes)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 679 |
| `GetOrCreateQuery` | `WorldReal` | `EntityQueryReal GetOrCreateQuery(` | `YamaEngine/ECS/WorldManagementReal.cs` | 149 |
| `GetQuery` | `World` | `EntityQuery GetQuery(ComponentType[] all = null, ComponentType[] any = null, ComponentType[] none = null)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 995 |
| `GetRemoveMigrationTarget` | `ArchetypeManager` | `ArchetypeReal GetRemoveMigrationTarget(ArchetypeReal source, ComponentTypeReal componentToRemove)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 708 |
| `GetRemoveMultipleTarget` | `ArchetypeGraph` | `ArchetypeReal GetRemoveMultipleTarget(ArchetypeReal source, params ComponentTypeReal[] componentsToRemove)` | `YamaEngine/ECS/ArchetypeGraph.cs` | 255 |
| `GetRemoveTarget` | `ArchetypeGraph` | `ArchetypeReal GetRemoveTarget(ArchetypeReal source, ComponentTypeReal componentToRemove)` | `YamaEngine/ECS/ArchetypeGraph.cs` | 171 |
| `GetRequiredQueries` | `SystemBaseReal` | `virtual Type[] GetRequiredQueries()` | `YamaEngine/ECS/SystemBaseReal.cs` | 429 |
| `GetResult` | `BatchQueryExecutor` | `QueryResult GetResult(int index)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 730 |
| `GetSharedComponentIndices` | `ArchetypeManager` | `static List<int> GetSharedComponentIndices(ArchetypeReal a, ArchetypeReal b)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 774 |
| `GetSingletonEntity` | `ArchetypeQuerySystem` | `EntityReal GetSingletonEntity(QueryDesc desc)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 166 |
| `GetStats` | `EntityQueryCache` | `string GetStats()` | `YamaEngine/ECS/EntityQueryCache.cs` | 257 |
| `GetStats` | `LayeredQueryCache` | `string GetStats()` | `YamaEngine/ECS/EntityQueryCache.cs` | 457 |
| `GetSubGroups` | `ComponentSystemGroup` | `IReadOnlyList<ComponentSystemGroup> GetSubGroups()` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 136 |
| `GetSystems` | `ComponentSystemGroup` | `IReadOnlyList<SystemBaseReal> GetSystems()` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 131 |
| `GetUnsafePtr` | `ComponentDataAccessor` | `unsafe T* GetUnsafePtr()` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 101 |
| `GetWorld` | `WorldSystemManager` | `WorldReal GetWorld(string name)` | `YamaEngine/ECS/WorldManagementReal.cs` | 409 |
| `GetWorldAt` | `WorldSystemManager` | `WorldReal GetWorldAt(int index)` | `YamaEngine/ECS/WorldManagementReal.cs` | 420 |
| `GlobalCache` | `QueryCacheManager` | `EntityQueryCache GlobalCache` | `YamaEngine/ECS/EntityQueryCache.cs` | 498 |
| `Gravity` | `ParticleEmitterComponent` | `float Gravity` | `YamaEngine/ECS/ParticleComponents.cs` | 50 |
| `GroupName` | `ComponentSystemGroup` | `string GroupName` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 49 |
| `GroupType` | `UpdateInGroupAttribute` | `Type GroupType` | `YamaEngine/ECS/SystemBaseReal.cs` | 343 |
| `Has` | `ComponentStorage` | `bool Has(int index)` | `YamaEngine/ECS/EntitySparseSet.cs` | 520 |
| `HasAllComponents` | `ArchetypeReal` | `bool HasAllComponents(int[] typeIndices)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 502 |
| `HasAnyComponent` | `ArchetypeReal` | `bool HasAnyComponent(int[] typeIndices)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 513 |
| `HasComponent` | `Archetype` | `bool HasComponent(ComponentType type)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 291 |
| `HasComponent` | `ArchetypeReal` | `bool HasComponent(int typeIndex)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 496 |
| `HasEntity` | `EntityComponentSystem` | `bool HasEntity(int id)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1217 |
| `HasNoneComponents` | `ArchetypeReal` | `bool HasNoneComponents(int[] typeIndices)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 526 |
| `HasReachedDestination` | `NavAgentComponent` | `bool HasReachedDestination` | `YamaEngine/ECS/NavComponents.cs` | 44 |
| `HasValue` | `OptionalComponentDataAccessor` | `bool HasValue` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 253 |
| `Hash` | `Archetype` | `readonly int Hash` | `YamaEngine/ECS/EntityComponentSystem.cs` | 274 |
| `Hash` | `CacheEntryInfo` | `int Hash` | `YamaEngine/ECS/EntityQueryCache.cs` | 374 |
| `Height` | `NavAgentComponent` | `float Height` | `YamaEngine/ECS/NavComponents.cs` | 20 |
| `HitCount` | `CacheEntryInfo` | `int HitCount` | `YamaEngine/ECS/EntityQueryCache.cs` | 376 |
| `HitCount` | `EntityQueryCache` | `int HitCount` | `YamaEngine/ECS/EntityQueryCache.cs` | 305 |
| `HitRate` | `GraphStats` | `float HitRate` | `YamaEngine/ECS/ArchetypeGraph.cs` | 474 |
| `HitRate` | `QueryCacheStats` | `float HitRate` | `YamaEngine/ECS/EntityQueryCache.cs` | 351 |
| `Hits` | `QueryCacheStats` | `long Hits` | `YamaEngine/ECS/EntityQueryCache.cs` | 321 |
| `HoverColor` | `UIElementComponent` | `Vector4 HoverColor` | `YamaEngine/ECS/UIComponents.cs` | 133 |
| `IComponent` | `Chunk` | `ref T GetComponent<T>(int indexInChunk, int componentIndex) where T : struct, IComponent` | `YamaEngine/ECS/EntityComponentSystem.cs` | 235 |
| `IComponent` | `Chunk` | `void SetComponent<T>(int indexInChunk, int componentIndex, in T value) where T : struct, IComponent` | `YamaEngine/ECS/EntityComponentSystem.cs` | 241 |
| `IComponent` | `ComponentType` | `static ComponentType Get<T>() where T : struct, IComponent` | `YamaEngine/ECS/EntityComponentSystem.cs` | 162 |
| `IComponent` | `EntityComponentSystem` | `T AddComponent<T>(int entityId, T component) where T : struct, IComponent` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1226 |
| `IComponent` | `EntityComponentSystem` | `bool HasComponent<T>(int entityId) where T : struct, IComponent` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1233 |
| `IComponent` | `EntityComponentSystem` | `T GetComponent<T>(int entityId) where T : struct, IComponent` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1238 |
| `IComponent` | `EntityComponentSystem` | `void SetComponent<T>(int entityId, T component) where T : struct, IComponent` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1245 |
| `IComponent` | `EntityComponentSystem` | `bool RemoveComponent<T>(int entityId) where T : struct, IComponent` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1251 |
| `IComponent` | `EntityComponentSystem` | `List<int> QueryWithComponent<T>() where T : struct, IComponent` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1256 |
| `IComponent` | `EntityManager` | `T AddComponent<T>(Entity entity, T component) where T : struct, IComponent` | `YamaEngine/ECS/EntityComponentSystem.cs` | 467 |
| `IComponent` | `EntityManager` | `bool HasComponent<T>(Entity entity) where T : struct, IComponent` | `YamaEngine/ECS/EntityComponentSystem.cs` | 535 |
| `IComponent` | `EntityManager` | `T GetComponent<T>(Entity entity) where T : struct, IComponent` | `YamaEngine/ECS/EntityComponentSystem.cs` | 543 |
| `IComponent` | `EntityManager` | `void SetComponent<T>(Entity entity, T component) where T : struct, IComponent` | `YamaEngine/ECS/EntityComponentSystem.cs` | 554 |
| `IComponent` | `EntityManager` | `bool RemoveComponent<T>(Entity entity) where T : struct, IComponent` | `YamaEngine/ECS/EntityComponentSystem.cs` | 565 |
| `IComponent` | `EntityQueryBuilder` | `static EntityQuery WithAll<T1>(this EntityManager em) where T1 : struct, IComponent` | `YamaEngine/ECS/EntityComponentSystem.cs` | 825 |
| `Id` | `EntityReal` | `readonly int Id` | `YamaEngine/ECS/EntityManagerReal.cs` | 28 |
| `Id` | `WorldTimeSystem` | `long Id` | `YamaEngine/ECS/WorldTimeSystem.cs` | 420 |
| `Index` | `Entity` | `readonly int Index` | `YamaEngine/ECS/EntityComponentSystem.cs` | 115 |
| `IndexInChunk` | `EntityManager` | `int IndexInChunk` | `YamaEngine/ECS/EntityComponentSystem.cs` | 365 |
| `IndexInChunk` | `EntityRecord` | `int IndexInChunk` | `YamaEngine/ECS/EntityManagerReal.cs` | 81 |
| `IndexedChunkIterator` | `IndexedChunkIterator` | `IndexedChunkIterator(List<ArchetypeChunk> chunks)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 662 |
| `InitializationSystemGroup` | `InitializationSystemGroup` | `InitializationSystemGroup() : base("Initialization")` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 287 |
| `InnerConeAngle` | `LightType` | `float InnerConeAngle` | `YamaEngine/ECS/EntityComponentSystem.cs` | 65 |
| `InsertSystem` | `SystemGroup` | `void InsertSystem(int index, ISystem system)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 925 |
| `Instantiate` | `EntityCommandBuffer` | `void Instantiate(EntityReal prototype, int count)` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 288 |
| `IntParam` | `ECBCommand` | `int IntParam` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 525 |
| `Intensity` | `LightType` | `float Intensity` | `YamaEngine/ECS/EntityComponentSystem.cs` | 63 |
| `Invalidate` | `EntityQuery` | `void Invalidate()` | `YamaEngine/ECS/EntityComponentSystem.cs` | 699 |
| `Invalidate` | `EntityQueryReal` | `void Invalidate()` | `YamaEngine/ECS/SystemBaseReal.cs` | 88 |
| `InvalidateAll` | `EntityQueryCache` | `void InvalidateAll()` | `YamaEngine/ECS/EntityQueryCache.cs` | 195 |
| `InvalidateAll` | `LayeredQueryCache` | `void InvalidateAll()` | `YamaEngine/ECS/EntityQueryCache.cs` | 437 |
| `IsActive` | `NavAgentComponent` | `bool IsActive` | `YamaEngine/ECS/NavComponents.cs` | 47 |
| `IsActive` | `NavObstacleComponent` | `bool IsActive` | `YamaEngine/ECS/NavComponents.cs` | 66 |
| `IsChecked` | `UIElementComponent` | `bool IsChecked` | `YamaEngine/ECS/UIComponents.cs` | 144 |
| `IsCompleted` | `PathRequestComponent` | `bool IsCompleted` | `YamaEngine/ECS/NavComponents.cs` | 82 |
| `IsCreated` | `SystemBaseReal` | `bool IsCreated` | `YamaEngine/ECS/SystemBaseReal.cs` | 377 |
| `IsDirty` | `EntityQueryReal` | `bool IsDirty` | `YamaEngine/ECS/SystemBaseReal.cs` | 50 |
| `IsDisposed` | `NativeArray` | `bool IsDisposed` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 618 |
| `IsEmpty` | `ArchetypeChunk` | `bool IsEmpty` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 265 |
| `IsEmpty` | `Chunk` | `bool IsEmpty` | `YamaEngine/ECS/EntityComponentSystem.cs` | 232 |
| `IsEmpty` | `QueryDesc` | `bool IsEmpty` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 320 |
| `IsEmpty` | `QueryResult` | `bool IsEmpty` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 408 |
| `IsEnabled` | `UIElementComponent` | `bool IsEnabled` | `YamaEngine/ECS/UIComponents.cs` | 99 |
| `IsFinished` | `Timeline` | `bool IsFinished` | `YamaEngine/ECS/WorldTimeSystem.cs` | 511 |
| `IsFull` | `ArchetypeChunk` | `bool IsFull` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 262 |
| `IsFull` | `Chunk` | `bool IsFull` | `YamaEngine/ECS/EntityComponentSystem.cs` | 231 |
| `IsFull` | `ComponentBuffer` | `bool IsFull` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 473 |
| `IsKinematic` | `RigidbodyComponent` | `bool IsKinematic` | `YamaEngine/ECS/EntityComponentSystem.cs` | 92 |
| `IsMain` | `CameraComponent` | `bool IsMain` | `YamaEngine/ECS/EntityComponentSystem.cs` | 77 |
| `IsMainCamera` | `CameraComponent` | `bool IsMainCamera` | `YamaEngine/ECS/EntityComponentSystem.cs` | 85 |
| `IsNull` | `Entity` | `bool IsNull` | `YamaEngine/ECS/EntityComponentSystem.cs` | 126 |
| `IsNull` | `EntityReal` | `bool IsNull` | `YamaEngine/ECS/EntityManagerReal.cs` | 47 |
| `IsOrthographic` | `CameraComponent` | `bool IsOrthographic` | `YamaEngine/ECS/EntityComponentSystem.cs` | 78 |
| `IsPassword` | `UIElementComponent` | `bool IsPassword` | `YamaEngine/ECS/UIComponents.cs` | 148 |
| `IsPaused` | `TimeSnapshot` | `bool IsPaused` | `YamaEngine/ECS/WorldTimeSystem.cs` | 444 |
| `IsPaused` | `WorldReal` | `bool IsPaused` | `YamaEngine/ECS/WorldManagementReal.cs` | 65 |
| `IsPaused` | `WorldTimeSystem` | `bool IsPaused` | `YamaEngine/ECS/WorldTimeSystem.cs` | 115 |
| `IsPlayedBack` | `EntityCommandBuffer` | `bool IsPlayedBack` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 201 |
| `IsPlaying` | `AnimatorComponent` | `bool IsPlaying` | `YamaEngine/ECS/Components.cs` | 35 |
| `IsPlaying` | `Timeline` | `bool IsPlaying` | `YamaEngine/ECS/WorldTimeSystem.cs` | 498 |
| `IsPlaying` | `TimelineComponent` | `bool IsPlaying` | `YamaEngine/ECS/Components.cs` | 121 |
| `IsRunning` | `WorldReal` | `bool IsRunning` | `YamaEngine/ECS/WorldManagementReal.cs` | 35 |
| `IsStatic` | `TagComponent` | `bool IsStatic` | `YamaEngine/ECS/EntityComponentSystem.cs` | 101 |
| `IsTemporary` | `DynamicNavObstacleComponent` | `bool IsTemporary` | `YamaEngine/ECS/NavComponents.cs` | 101 |
| `IsValid` | `ComponentDataAccessor` | `bool IsValid` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 36 |
| `IsValid` | `EntityManager` | `bool IsValid` | `YamaEngine/ECS/EntityComponentSystem.cs` | 366 |
| `IsValid` | `EntityManager` | `bool IsValid(Entity entity)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 457 |
| `IsValid` | `EntityManagerReal` | `bool IsValid(EntityReal entity)` | `YamaEngine/ECS/EntityManagerReal.cs` | 232 |
| `IsValid` | `EntityRecord` | `bool IsValid` | `YamaEngine/ECS/EntityManagerReal.cs` | 84 |
| `IsVisible` | `MeshComponent` | `bool IsVisible` | `YamaEngine/ECS/EntityComponentSystem.cs` | 49 |
| `IsVisible` | `UIElementComponent` | `bool IsVisible` | `YamaEngine/ECS/UIComponents.cs` | 96 |
| `IsZeroSized` | `ComponentTypeReal` | `readonly bool IsZeroSized` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 27 |
| `LastExecutionTime` | `SystemScheduler` | `double LastExecutionTime` | `YamaEngine/ECS/SystemScheduler.cs` | 573 |
| `LastUpdateTimeMs` | `SystemGroupReal` | `double LastUpdateTimeMs` | `YamaEngine/ECS/SystemBaseReal.cs` | 456 |
| `Layer` | `TagComponent` | `int Layer` | `YamaEngine/ECS/EntityComponentSystem.cs` | 99 |
| `LayerCount` | `LayeredQueryCache` | `int LayerCount` | `YamaEngine/ECS/EntityQueryCache.cs` | 403 |
| `LayerMask` | `TagComponent` | `uint LayerMask` | `YamaEngine/ECS/EntityComponentSystem.cs` | 100 |
| `LayeredCache` | `QueryCacheManager` | `LayeredQueryCache LayeredCache` | `YamaEngine/ECS/EntityQueryCache.cs` | 501 |
| `LayeredQueryCache` | `LayeredQueryCache` | `LayeredQueryCache(int maxSizePerLayer = 128)` | `YamaEngine/ECS/EntityQueryCache.cs` | 417 |
| `Length` | `ComponentDataAccessor` | `int Length` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 39 |
| `Length` | `ComponentDataAccessor` | `int Length` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 149 |
| `Length` | `ComponentDataAccessor` | `int Length` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 173 |
| `Length` | `ComponentDataAccessor` | `int Length` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 200 |
| `Length` | `DynamicComponentAccessor` | `int Length` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 424 |
| `Length` | `EntityAccessor` | `int Length` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 290 |
| `Length` | `EntityComponentAccessor` | `int Length` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 316 |
| `Length` | `EntityComponentAccessor` | `int Length` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 340 |
| `Length` | `NativeArray` | `int Length` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 615 |
| `Length` | `OptionalComponentDataAccessor` | `int Length` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 256 |
| `Length` | `ReadOnlyComponentDataAccessor` | `int Length` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 226 |
| `Lifetime` | `ParticleEmitterComponent` | `float Lifetime` | `YamaEngine/ECS/ParticleComponents.cs` | 35 |
| `Loop` | `AnimatorComponent` | `bool Loop` | `YamaEngine/ECS/Components.cs` | 38 |
| `Loop` | `Timeline` | `bool Loop` | `YamaEngine/ECS/WorldTimeSystem.cs` | 501 |
| `Loop` | `TimelineComponent` | `bool Loop` | `YamaEngine/ECS/Components.cs` | 109 |
| `Looping` | `ParticleEmitterComponent` | `bool Looping` | `YamaEngine/ECS/ParticleComponents.cs` | 56 |
| `LruNode` | `EntityQueryCache` | `LinkedListNode<QueryDesc> LruNode` | `YamaEngine/ECS/EntityQueryCache.cs` | 306 |
| `Mass` | `RigidbodyComponent` | `float Mass` | `YamaEngine/ECS/EntityComponentSystem.cs` | 93 |
| `MatchesQuery` | `Archetype` | `bool MatchesQuery(ComponentType[] all, ComponentType[] any, ComponentType[] none)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 326 |
| `MatchesQuery` | `ArchetypeReal` | `bool MatchesQuery(int[] allTypes, int[] anyTypes, int[] noneTypes)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 541 |
| `MaterialId` | `MeshComponent` | `Guid MaterialId` | `YamaEngine/ECS/EntityComponentSystem.cs` | 46 |
| `MaterialIndex` | `MeshComponent` | `int MaterialIndex` | `YamaEngine/ECS/EntityComponentSystem.cs` | 55 |
| `Matrix` | `TransformComponent` | `Matrix4x4 Matrix` | `YamaEngine/ECS/EntityComponentSystem.cs` | 28 |
| `MaxAcceleration` | `NavAgentComponent` | `float MaxAcceleration` | `YamaEngine/ECS/NavComponents.cs` | 26 |
| `MaxCacheSize` | `EntityQueryCache` | `int MaxCacheSize` | `YamaEngine/ECS/EntityQueryCache.cs` | 42 |
| `MaxDegreeOfParallelism` | `SystemScheduler` | `int MaxDegreeOfParallelism` | `YamaEngine/ECS/SystemScheduler.cs` | 57 |
| `MaxDeltaTime` | `WorldReal` | `float MaxDeltaTime` | `YamaEngine/ECS/WorldManagementReal.cs` | 59 |
| `MaxDeltaTime` | `WorldTimeSystem` | `float MaxDeltaTime` | `YamaEngine/ECS/WorldTimeSystem.cs` | 99 |
| `MaxFrameTime` | `FrameTimeProfiler` | `float MaxFrameTime` | `YamaEngine/ECS/WorldTimeSystem.cs` | 618 |
| `MaxLength` | `UIElementComponent` | `int MaxLength` | `YamaEngine/ECS/UIComponents.cs` | 149 |
| `MaxParticles` | `ParticleEmitterComponent` | `int MaxParticles` | `YamaEngine/ECS/ParticleComponents.cs` | 29 |
| `MaxSizePerLayer` | `LayeredQueryCache` | `int MaxSizePerLayer` | `YamaEngine/ECS/EntityQueryCache.cs` | 415 |
| `MaxSpeed` | `NavAgentComponent` | `float MaxSpeed` | `YamaEngine/ECS/NavComponents.cs` | 23 |
| `MaxStepsPerFrame` | `FixedStepSimulationSystemGroup` | `int MaxStepsPerFrame` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 323 |
| `MaxValue` | `UIElementComponent` | `float MaxValue` | `YamaEngine/ECS/UIComponents.cs` | 139 |
| `MeshId` | `MeshComponent` | `Guid MeshId` | `YamaEngine/ECS/EntityComponentSystem.cs` | 45 |
| `MigrateEntity` | `ArchetypeManager` | `static int MigrateEntity(` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 737 |
| `MinFrameTime` | `FrameTimeProfiler` | `float MinFrameTime` | `YamaEngine/ECS/WorldTimeSystem.cs` | 615 |
| `MinValue` | `UIElementComponent` | `float MinValue` | `YamaEngine/ECS/UIComponents.cs` | 138 |
| `Misses` | `GraphStats` | `long Misses` | `YamaEngine/ECS/ArchetypeGraph.cs` | 468 |
| `Misses` | `QueryCacheStats` | `long Misses` | `YamaEngine/ECS/EntityQueryCache.cs` | 324 |
| `MoveNext` | `ChunkIterator` | `bool MoveNext()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 528 |
| `Name` | `CacheEntryInfo` | `string Name` | `YamaEngine/ECS/EntityQueryCache.cs` | 373 |
| `Name` | `QueryDesc` | `string Name` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 309 |
| `Name` | `SystemBase` | `abstract string Name` | `YamaEngine/ECS/EntityComponentSystem.cs` | 903 |
| `Name` | `SystemBaseReal` | `string Name` | `YamaEngine/ECS/SystemBaseReal.cs` | 374 |
| `Name` | `SystemGroupReal` | `string Name` | `YamaEngine/ECS/SystemBaseReal.cs` | 443 |
| `Name` | `SystemScheduler` | `string Name` | `YamaEngine/ECS/SystemScheduler.cs` | 571 |
| `Name` | `UIElementComponent` | `string Name` | `YamaEngine/ECS/UIComponents.cs` | 93 |
| `Name` | `World` | `string Name` | `YamaEngine/ECS/EntityComponentSystem.cs` | 960 |
| `Name` | `WorldReal` | `string Name` | `YamaEngine/ECS/WorldManagementReal.cs` | 32 |
| `NativeArray` | `NativeArray` | `NativeArray(int length)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 620 |
| `NearClip` | `CameraComponent` | `float NearClip` | `YamaEngine/ECS/EntityComponentSystem.cs` | 75 |
| `NearPlane` | `CameraComponent` | `float NearPlane` | `YamaEngine/ECS/EntityComponentSystem.cs` | 83 |
| `NeedsRebuild` | `SystemScheduler` | `bool NeedsRebuild` | `YamaEngine/ECS/SystemScheduler.cs` | 48 |
| `NeedsSort` | `ComponentSystemGroup` | `bool NeedsSort` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 68 |
| `NeedsSort` | `SystemGroupReal` | `bool NeedsSort` | `YamaEngine/ECS/SystemBaseReal.cs` | 449 |
| `NodeCount` | `ArchetypeGraph` | `int NodeCount` | `YamaEngine/ECS/ArchetypeGraph.cs` | 53 |
| `None` | `QueryDesc` | `ComponentTypeReal[] None` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 304 |
| `None` | `QueryDescBuilder` | `QueryDescBuilder None(ComponentTypeReal type)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 475 |
| `None` | `QueryDescription` | `List<Type> None` | `YamaEngine/ECS/EntityManagerReal.cs` | 616 |
| `NormalSpeed` | `WorldTimeSystem` | `void NormalSpeed()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 263 |
| `Offsets` | `UIElementComponent` | `Vector4 Offsets` | `YamaEngine/ECS/UIComponents.cs` | 108 |
| `OnArchetypeChanged` | `ArchetypeQuerySystem` | `void OnArchetypeChanged()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 265 |
| `OnClickEvent` | `UIElementComponent` | `string OnClickEvent` | `YamaEngine/ECS/UIComponents.cs` | 135 |
| `OnCreate` | `SystemBaseReal` | `virtual void OnCreate()` | `YamaEngine/ECS/SystemBaseReal.cs` | 394 |
| `OnDestroy` | `SystemBaseReal` | `virtual void OnDestroy()` | `YamaEngine/ECS/SystemBaseReal.cs` | 399 |
| `OnDestroy` | `WorldTimeSystem` | `override void OnDestroy()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 138 |
| `OnUpdate` | `ComponentSystemGroup` | `override void OnUpdate(float deltaTime)` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 222 |
| `OnUpdate` | `FixedStepSimulationSystemGroup` | `override void OnUpdate(float deltaTime)` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 327 |
| `OnUpdate` | `SystemBaseReal` | `virtual void OnUpdate(float dt)` | `YamaEngine/ECS/SystemBaseReal.cs` | 404 |
| `OnUpdate` | `WorldTimeSystem` | `override void OnUpdate(float deltaTime)` | `YamaEngine/ECS/WorldTimeSystem.cs` | 147 |
| `Opacity` | `UIElementComponent` | `float Opacity` | `YamaEngine/ECS/UIComponents.cs` | 117 |
| `Operation` | `MigrationStep` | `MigrationOp Operation` | `YamaEngine/ECS/ArchetypeGraph.cs` | 452 |
| `OptionalComponentDataAccessor` | `OptionalComponentDataAccessor` | `OptionalComponentDataAccessor(ArchetypeChunk chunk)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 258 |
| `OrthographicSize` | `CameraComponent` | `float OrthographicSize` | `YamaEngine/ECS/EntityComponentSystem.cs` | 79 |
| `OuterConeAngle` | `LightType` | `float OuterConeAngle` | `YamaEngine/ECS/EntityComponentSystem.cs` | 66 |
| `Parent` | `ComponentSystemGroup` | `ComponentSystemGroup Parent` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 52 |
| `ParentId` | `RelationshipComponent` | `int ParentId` | `YamaEngine/ECS/EntityComponentSystem.cs` | 106 |
| `ParticleEmitterComponent` | `ParticleEmitterComponent` | `ParticleEmitterComponent()` | `YamaEngine/ECS/ParticleComponents.cs` | 61 |
| `Path` | `NavAgentComponent` | `List<Vector3>? Path` | `YamaEngine/ECS/NavComponents.cs` | 53 |
| `Pause` | `Timeline` | `void Pause()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 535 |
| `Pause` | `WorldTimeSystem` | `void Pause()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 224 |
| `PendingBufferCount` | `EntityCommandBufferSystem` | `int PendingBufferCount` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 63 |
| `PendingCommandCount` | `EntityCommandBufferSystem` | `int PendingCommandCount` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 48 |
| `Placeholder` | `UIElementComponent` | `string Placeholder` | `YamaEngine/ECS/UIComponents.cs` | 147 |
| `Play` | `Timeline` | `void Play()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 527 |
| `Playback` | `EntityCommandBufferSystem` | `void Playback(EntityCommandBuffer ecb)` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 158 |
| `PlaybackAll` | `EntityCommandBufferSystem` | `void PlaybackAll()` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 131 |
| `PlaybackDeferred` | `ConcurrentEntityCommandBuffer` | `void PlaybackDeferred()` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 488 |
| `PlaybackDeferred` | `EntityCommandBuffer` | `void PlaybackDeferred()` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 309 |
| `PlaybackImmediate` | `EntityCommandBuffer` | `void PlaybackImmediate(EntityManagerReal entityManager)` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 319 |
| `PlaybackSpeed` | `AnimatorComponent` | `float PlaybackSpeed` | `YamaEngine/ECS/Components.cs` | 32 |
| `PlaybackSpeed` | `TimelineComponent` | `float PlaybackSpeed` | `YamaEngine/ECS/Components.cs` | 118 |
| `Position` | `TransformComponent` | `Vector3 Position` | `YamaEngine/ECS/EntityComponentSystem.cs` | 24 |
| `PresentationSystemGroup` | `PresentationSystemGroup` | `PresentationSystemGroup() : base("Presentation")` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 303 |
| `PressedColor` | `UIElementComponent` | `Vector4 PressedColor` | `YamaEngine/ECS/UIComponents.cs` | 134 |
| `PreviousState` | `AnimatorStateComponent` | `string PreviousState` | `YamaEngine/ECS/Components.cs` | 72 |
| `Priority` | `SystemBaseReal` | `int Priority` | `YamaEngine/ECS/SystemBaseReal.cs` | 389 |
| `Progress` | `Timeline` | `float Progress` | `YamaEngine/ECS/WorldTimeSystem.cs` | 508 |
| `PushTime` | `WorldReal` | `void PushTime(float newTime)` | `YamaEngine/ECS/WorldManagementReal.cs` | 166 |
| `Put` | `EntityQueryCache` | `void Put(QueryDesc desc, QueryResult result)` | `YamaEngine/ECS/EntityQueryCache.cs` | 125 |
| `QueryCacheManager` | `QueryCacheManager` | `QueryCacheManager(ArchetypeManager archetypeManager)` | `YamaEngine/ECS/EntityQueryCache.cs` | 503 |
| `QueryCount` | `ArchetypeQuerySystem` | `int QueryCount` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 45 |
| `QueryDesc` | `QueryDesc` | `QueryDesc()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 311 |
| `Radius` | `DynamicNavObstacleComponent` | `float Radius` | `YamaEngine/ECS/NavComponents.cs` | 98 |
| `Radius` | `NavAgentComponent` | `float Radius` | `YamaEngine/ECS/NavComponents.cs` | 17 |
| `Range` | `LightType` | `float Range` | `YamaEngine/ECS/EntityComponentSystem.cs` | 64 |
| `ReadOnlyComponentDataAccessor` | `ReadOnlyComponentDataAccessor` | `ReadOnlyComponentDataAccessor(ArchetypeChunk chunk)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 230 |
| `RealTime` | `TimeSnapshot` | `float RealTime` | `YamaEngine/ECS/WorldTimeSystem.cs` | 440 |
| `RealTime` | `WorldTimeSystem` | `float RealTime` | `YamaEngine/ECS/WorldTimeSystem.cs` | 73 |
| `ReceiveInput` | `UICanvasComponent` | `bool ReceiveInput` | `YamaEngine/ECS/UIComponents.cs` | 57 |
| `ReceivesShadow` | `MeshComponent` | `bool ReceivesShadow` | `YamaEngine/ECS/EntityComponentSystem.cs` | 48 |
| `Record` | `FrameTimeProfiler` | `void Record(float frameTime)` | `YamaEngine/ECS/WorldTimeSystem.cs` | 633 |
| `RecycledIds` | `SparseSetStats` | `long RecycledIds` | `YamaEngine/ECS/EntitySparseSet.cs` | 590 |
| `RegisterNode` | `ArchetypeGraph` | `void RegisterNode(ArchetypeReal archetype)` | `YamaEngine/ECS/ArchetypeGraph.cs` | 90 |
| `RemainingDistance` | `NavAgentComponent` | `float RemainingDistance` | `YamaEngine/ECS/NavComponents.cs` | 41 |
| `Remove` | `ComponentStorage` | `void Remove(int index)` | `YamaEngine/ECS/EntitySparseSet.cs` | 526 |
| `RemoveComponent` | `EntityManagerReal` | `void RemoveComponent(EntityReal entity, ComponentTypeReal type)` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 656 |
| `RemoveEdgeCount` | `ArchetypeGraph` | `int RemoveEdgeCount` | `YamaEngine/ECS/ArchetypeGraph.cs` | 59 |
| `RemoveSystem` | `EntityComponentSystem` | `void RemoveSystem(ISystem system)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1291 |
| `RemoveSystem` | `SystemGroup` | `void RemoveSystem(ISystem system)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 924 |
| `RemoveSystem` | `SystemGroupReal` | `void RemoveSystem(SystemBaseReal system)` | `YamaEngine/ECS/SystemBaseReal.cs` | 477 |
| `RemoveSystem` | `World` | `void RemoveSystem(ISystem system, SystemGroupType group)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 984 |
| `RemoveSystem` | `World` | `void RemoveSystem(ISystem system)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 989 |
| `RemoveSystem` | `WorldReal` | `void RemoveSystem(SystemBaseReal system)` | `YamaEngine/ECS/WorldManagementReal.cs` | 137 |
| `RenderMode` | `UICanvasComponent` | `UICanvasRenderMode RenderMode` | `YamaEngine/ECS/UIComponents.cs` | 45 |
| `Repeat` | `WorldTimeSystem` | `bool Repeat` | `YamaEngine/ECS/WorldTimeSystem.cs` | 424 |
| `RequestId` | `PathRequestComponent` | `int RequestId` | `YamaEngine/ECS/NavComponents.cs` | 79 |
| `Reset` | `ChangeFilteredQuery` | `void Reset()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 682 |
| `Reset` | `ChunkIterator` | `void Reset()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 535 |
| `Reset` | `ComponentTypeRealCache` | `static void Reset()` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 125 |
| `Reset` | `FrameTimeProfiler` | `void Reset()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 650 |
| `Reset` | `Timeline` | `void Reset()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 548 |
| `ResetTime` | `WorldReal` | `void ResetTime()` | `YamaEngine/ECS/WorldManagementReal.cs` | 249 |
| `Result` | `EntityQueryCache` | `QueryResult Result` | `YamaEngine/ECS/EntityQueryCache.cs` | 303 |
| `ResultPath` | `PathRequestComponent` | `List<Vector3>? ResultPath` | `YamaEngine/ECS/NavComponents.cs` | 85 |
| `Resume` | `WorldTimeSystem` | `void Resume()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 232 |
| `Right` | `TransformComponent` | `Vector3 Right` | `YamaEngine/ECS/EntityComponentSystem.cs` | 39 |
| `RootSystemGroup` | `RootSystemGroup` | `RootSystemGroup() : base("Root")` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 279 |
| `Rotation` | `TransformComponent` | `Quaternion Rotation` | `YamaEngine/ECS/EntityComponentSystem.cs` | 25 |
| `RuntimeCanvas` | `UICanvasComponent` | `CanvasPanelWidget? RuntimeCanvas` | `YamaEngine/ECS/UIComponents.cs` | 54 |
| `RuntimeClip` | `AnimatorComponent` | `AnimationClip? RuntimeClip` | `YamaEngine/ECS/Components.cs` | 53 |
| `RuntimeSkeleton` | `AnimatorComponent` | `Skeleton? RuntimeSkeleton` | `YamaEngine/ECS/Components.cs` | 50 |
| `RuntimeSystem` | `ParticleEmitterComponent` | `ParticleSystemCore? RuntimeSystem` | `YamaEngine/ECS/ParticleComponents.cs` | 26 |
| `RuntimeWidget` | `UIElementComponent` | `Widget? RuntimeWidget` | `YamaEngine/ECS/UIComponents.cs` | 152 |
| `SampleCount` | `FrameTimeProfiler` | `int SampleCount` | `YamaEngine/ECS/WorldTimeSystem.cs` | 609 |
| `Scale` | `TransformComponent` | `Vector3 Scale` | `YamaEngine/ECS/EntityComponentSystem.cs` | 26 |
| `Schedule` | `WorldTimeSystem` | `long Schedule(float delay, Action callback, bool repeat = false)` | `YamaEngine/ECS/WorldTimeSystem.cs` | 279 |
| `ScheduleStrategy` | `EntityQueryReal` | `QueryScheduleStrategy ScheduleStrategy` | `YamaEngine/ECS/SystemBaseReal.cs` | 47 |
| `Second` | `ComponentDataAccessor` | `ComponentDataAccessor<T2> Second` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 147 |
| `Second` | `ComponentDataAccessor` | `ComponentDataAccessor<T2> Second` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 170 |
| `Second` | `ComponentDataAccessor` | `ComponentDataAccessor<T2> Second` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 196 |
| `Seek` | `Timeline` | `void Seek(float time)` | `YamaEngine/ECS/WorldTimeSystem.cs` | 554 |
| `SeekProgress` | `Timeline` | `void SeekProgress(float progress)` | `YamaEngine/ECS/WorldTimeSystem.cs` | 560 |
| `Set` | `ComponentStorage` | `void Set(int index, in T value)` | `YamaEngine/ECS/EntitySparseSet.cs` | 513 |
| `Set` | `DynamicComponentAccessor` | `void Set(int index, object value)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 440 |
| `SetAllEnabled` | `ComponentSystemGroup` | `void SetAllEnabled(bool enabled)` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 141 |
| `SetComponent` | `EntityManagerReal` | `void SetComponent(EntityReal entity, ComponentTypeReal type, object data)` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 659 |
| `SetEntityName` | `EntityComponentSystem` | `void SetEntityName(int id, string name)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1220 |
| `SetName` | `EntityManager` | `void SetName(Entity entity, string name)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 465 |
| `SetName` | `EntityManagerReal` | `void SetName(EntityReal entity, string name)` | `YamaEngine/ECS/EntityManagerReal.cs` | 264 |
| `SetPaused` | `WorldTimeSystem` | `void SetPaused(bool paused)` | `YamaEngine/ECS/WorldTimeSystem.cs` | 240 |
| `SetTimeScale` | `WorldTimeSystem` | `void SetTimeScale(float scale)` | `YamaEngine/ECS/WorldTimeSystem.cs` | 251 |
| `ShadowBias` | `LightType` | `float ShadowBias` | `YamaEngine/ECS/EntityComponentSystem.cs` | 68 |
| `Shape` | `NavObstacleComponent` | `int Shape` | `YamaEngine/ECS/NavComponents.cs` | 60 |
| `ShapeRadius` | `ParticleEmitterComponent` | `float ShapeRadius` | `YamaEngine/ECS/ParticleComponents.cs` | 47 |
| `ShapeType` | `ParticleEmitterComponent` | `ParticleShapeType ShapeType` | `YamaEngine/ECS/ParticleComponents.cs` | 44 |
| `ShouldFixedUpdate` | `WorldTimeSystem` | `bool ShouldFixedUpdate` | `YamaEngine/ECS/WorldTimeSystem.cs` | 121 |
| `SimulationSpace` | `ParticleEmitterComponent` | `ParticleSimulationSpace SimulationSpace` | `YamaEngine/ECS/ParticleComponents.cs` | 59 |
| `SimulationSystemGroup` | `SimulationSystemGroup` | `SimulationSystemGroup() : base("Simulation")` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 295 |
| `Size` | `ComponentType` | `readonly int Size` | `YamaEngine/ECS/EntityComponentSystem.cs` | 142 |
| `Size` | `ComponentTypeReal` | `readonly int Size` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 25 |
| `Size` | `NavObstacleComponent` | `Vector3 Size` | `YamaEngine/ECS/NavComponents.cs` | 63 |
| `SkeletonId` | `AnimatorComponent` | `Guid SkeletonId` | `YamaEngine/ECS/Components.cs` | 23 |
| `SlowMotion` | `WorldTimeSystem` | `void SlowMotion(float factor = 0.5f)` | `YamaEngine/ECS/WorldTimeSystem.cs` | 257 |
| `SmoothDeltaTime` | `WorldTimeSystem` | `float SmoothDeltaTime` | `YamaEngine/ECS/WorldTimeSystem.cs` | 112 |
| `SortOrder` | `UICanvasComponent` | `int SortOrder` | `YamaEngine/ECS/UIComponents.cs` | 60 |
| `SortedTypeIndices` | `TypeSet` | `readonly int[] SortedTypeIndices` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 133 |
| `Speed` | `Timeline` | `float Speed` | `YamaEngine/ECS/WorldTimeSystem.cs` | 491 |
| `StableTypeHash` | `ComponentTypeReal` | `readonly long StableTypeHash` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 28 |
| `Start` | `PathRequestComponent` | `Vector3 Start` | `YamaEngine/ECS/NavComponents.cs` | 73 |
| `Start` | `WorldReal` | `void Start()` | `YamaEngine/ECS/WorldManagementReal.cs` | 221 |
| `StartColor` | `ParticleEmitterComponent` | `Vector4 StartColor` | `YamaEngine/ECS/ParticleComponents.cs` | 38 |
| `StartOffset` | `Timeline` | `float StartOffset` | `YamaEngine/ECS/WorldTimeSystem.cs` | 514 |
| `StartSize` | `ParticleEmitterComponent` | `float StartSize` | `YamaEngine/ECS/ParticleComponents.cs` | 41 |
| `StartSpeed` | `ParticleEmitterComponent` | `float StartSpeed` | `YamaEngine/ECS/ParticleComponents.cs` | 53 |
| `StateMachineId` | `AnimatorStateComponent` | `Guid StateMachineId` | `YamaEngine/ECS/Components.cs` | 66 |
| `Stats` | `ArchetypeGraph` | `GraphStats Stats` | `YamaEngine/ECS/ArchetypeGraph.cs` | 62 |
| `Stats` | `EntityCommandBufferSystem` | `ECBStats Stats` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 75 |
| `Stats` | `EntityQueryCache` | `QueryCacheStats Stats` | `YamaEngine/ECS/EntityQueryCache.cs` | 60 |
| `Stats` | `EntitySparseSet` | `SparseSetStats Stats` | `YamaEngine/ECS/EntitySparseSet.cs` | 63 |
| `Stats` | `SystemScheduler` | `SchedulerStats Stats` | `YamaEngine/ECS/SystemScheduler.cs` | 51 |
| `StepMode` | `WorldReal` | `FixedStepMode StepMode` | `YamaEngine/ECS/WorldManagementReal.cs` | 53 |
| `Stop` | `Timeline` | `void Stop()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 541 |
| `Stop` | `WorldReal` | `void Stop()` | `YamaEngine/ECS/WorldManagementReal.cs` | 239 |
| `StoppingDistance` | `NavAgentComponent` | `float StoppingDistance` | `YamaEngine/ECS/NavComponents.cs` | 32 |
| `SubGroupCount` | `ComponentSystemGroup` | `int SubGroupCount` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 65 |
| `SwapRemove` | `ComponentStorage` | `void SwapRemove(int index, int lastIndex)` | `YamaEngine/ECS/EntitySparseSet.cs` | 535 |
| `System` | `SystemScheduler` | `SystemBaseReal System` | `YamaEngine/ECS/SystemScheduler.cs` | 569 |
| `SystemBaseReal` | `ComponentSystemGroup` | `T AddSystem<T>(T system) where T : SystemBaseReal` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 87 |
| `SystemBaseReal` | `ComponentSystemGroup` | `bool RemoveSystem<T>(T system) where T : SystemBaseReal` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 103 |
| `SystemBaseReal` | `ComponentSystemGroup` | `T GetSystem<T>() where T : SystemBaseReal` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 119 |
| `SystemBaseReal` | `SystemScheduler` | `T AddSystem<T>(T system) where T : SystemBaseReal` | `YamaEngine/ECS/SystemScheduler.cs` | 100 |
| `SystemBaseReal` | `SystemScheduler` | `bool RemoveSystem<T>() where T : SystemBaseReal` | `YamaEngine/ECS/SystemScheduler.cs` | 159 |
| `SystemBaseReal` | `SystemScheduler` | `T GetSystem<T>() where T : SystemBaseReal` | `YamaEngine/ECS/SystemScheduler.cs` | 183 |
| `SystemBaseReal` | `SystemScheduler` | `void SetSystemEnabled<T>(bool enabled) where T : SystemBaseReal` | `YamaEngine/ECS/SystemScheduler.cs` | 197 |
| `SystemBuilder` | `SystemBuilder` | `SystemBuilder(SystemScheduler scheduler)` | `YamaEngine/ECS/SystemScheduler.cs` | 617 |
| `SystemCount` | `ComponentSystemGroup` | `int SystemCount` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 62 |
| `SystemCount` | `SystemScheduler` | `int SystemCount` | `YamaEngine/ECS/SystemScheduler.cs` | 45 |
| `SystemGroup` | `SystemGroup` | `SystemGroup(SystemGroupType type)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 918 |
| `SystemGroupBuilder` | `SystemGroupBuilder` | `SystemGroupBuilder(string name = null)` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 360 |
| `SystemGroupOrder` | `WorldReal` | `IReadOnlyList<string> SystemGroupOrder` | `YamaEngine/ECS/WorldManagementReal.cs` | 71 |
| `SystemGroupReal` | `SystemGroupReal` | `SystemGroupReal(string name = "DefaultGroup")` | `YamaEngine/ECS/SystemBaseReal.cs` | 458 |
| `SystemGroups` | `World` | `IReadOnlyDictionary<SystemGroupType, SystemGroup> SystemGroups` | `YamaEngine/ECS/EntityComponentSystem.cs` | 944 |
| `SystemGroups` | `WorldReal` | `IReadOnlyDictionary<string, SystemGroupReal> SystemGroups` | `YamaEngine/ECS/WorldManagementReal.cs` | 68 |
| `SystemScheduler` | `SystemScheduler` | `SystemScheduler()` | `YamaEngine/ECS/SystemScheduler.cs` | 72 |
| `SystemType` | `UpdateAfterAttribute` | `Type SystemType` | `YamaEngine/ECS/SystemBaseReal.cs` | 359 |
| `SystemType` | `UpdateBeforeAttribute` | `Type SystemType` | `YamaEngine/ECS/SystemBaseReal.cs` | 351 |
| `Systems` | `SystemGroup` | `IReadOnlyList<ISystem> Systems` | `YamaEngine/ECS/EntityComponentSystem.cs` | 916 |
| `Systems` | `SystemGroupReal` | `IReadOnlyList<SystemBaseReal> Systems` | `YamaEngine/ECS/SystemBaseReal.cs` | 446 |
| `T` | `SystemScheduler` | `void AddDependency<TDep, T>()` | `YamaEngine/ECS/SystemScheduler.cs` | 218 |
| `T` | `SystemScheduler` | `bool RemoveDependency<TDep, T>()` | `YamaEngine/ECS/SystemScheduler.cs` | 252 |
| `T1` | `ComponentChunkIterator` | `void ForEachWithEntity<T1>(` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 211 |
| `T2` | `ComponentChunkIterator` | `void ForEachWithEntity<T1, T2>(` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 229 |
| `T2` | `EntityComponentSystem` | `List<int> QueryWithComponents<T1, T2>()` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1271 |
| `T3` | `ComponentChunkIterator` | `void ForEachWithEntity<T1, T2, T3>(` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 249 |
| `T4` | `ComponentChunkIterator` | `void ForEach<T1, T2, T3, T4>(` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 184 |
| `TAfter` | `ComponentSystemGroup` | `void UpdateBefore<TBefore, TAfter>()` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 168 |
| `TAfter` | `SystemGroupBuilder` | `SystemGroupBuilder UpdateBefore<TBefore, TAfter>()` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 387 |
| `TBefore` | `ComponentSystemGroup` | `void UpdateAfter<TAfter, TBefore>()` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 183 |
| `Tag` | `TagComponent` | `string Tag` | `YamaEngine/ECS/EntityComponentSystem.cs` | 98 |
| `Text` | `UIElementComponent` | `string Text` | `YamaEngine/ECS/UIComponents.cs` | 123 |
| `TextBold` | `UIElementComponent` | `bool TextBold` | `YamaEngine/ECS/UIComponents.cs` | 126 |
| `TextColor` | `UIElementComponent` | `Vector4 TextColor` | `YamaEngine/ECS/UIComponents.cs` | 124 |
| `TextureName` | `UIElementComponent` | `string TextureName` | `YamaEngine/ECS/UIComponents.cs` | 130 |
| `Third` | `ComponentDataAccessor` | `ComponentDataAccessor<T3> Third` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 171 |
| `Third` | `ComponentDataAccessor` | `ComponentDataAccessor<T3> Third` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 197 |
| `Time` | `WorldReal` | `float Time` | `YamaEngine/ECS/WorldManagementReal.cs` | 47 |
| `TimeScale` | `TimeSnapshot` | `float TimeScale` | `YamaEngine/ECS/WorldTimeSystem.cs` | 443 |
| `TimeScale` | `WorldReal` | `float TimeScale` | `YamaEngine/ECS/WorldManagementReal.cs` | 62 |
| `TimeScale` | `WorldTimeSystem` | `float TimeScale` | `YamaEngine/ECS/WorldTimeSystem.cs` | 85 |
| `Timeline` | `Timeline` | `Timeline(float duration)` | `YamaEngine/ECS/WorldTimeSystem.cs` | 520 |
| `TimelineId` | `TimelineComponent` | `Guid TimelineId` | `YamaEngine/ECS/Components.cs` | 103 |
| `ToArray` | `ComponentBuffer` | `T[] ToArray()` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 512 |
| `ToArray` | `ComponentDataAccessor` | `T[] ToArray()` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 80 |
| `ToArray` | `NativeArray` | `T[] ToArray()` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 635 |
| `ToChunkArray` | `ChunkIteratorExtensions` | `static ArchetypeChunkArray ToChunkArray(this ComponentChunkIterator iterator)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 774 |
| `ToDebugString` | `ArchetypeGraph` | `string ToDebugString()` | `YamaEngine/ECS/ArchetypeGraph.cs` | 377 |
| `ToEntityArray` | `ComponentChunkIterator` | `EntityReal[] ToEntityArray()` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 298 |
| `ToEntityArray` | `EntityQueryReal` | `EntityReal[] ToEntityArray()` | `YamaEngine/ECS/SystemBaseReal.cs` | 201 |
| `ToEntityList` | `EntityQuery` | `List<Entity> ToEntityList()` | `YamaEngine/ECS/EntityComponentSystem.cs` | 798 |
| `ToEntityList` | `EntityQueryReal` | `List<EntityReal> ToEntityList()` | `YamaEngine/ECS/SystemBaseReal.cs` | 221 |
| `ToString` | `CacheEntryInfo` | `override string ToString()` | `YamaEngine/ECS/EntityQueryCache.cs` | 381 |
| `ToString` | `ComponentTypeReal` | `override string ToString()` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 44 |
| `ToString` | `ECBStats` | `override string ToString()` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 535 |
| `ToString` | `Entity` | `override string ToString()` | `YamaEngine/ECS/EntityComponentSystem.cs` | 133 |
| `ToString` | `EntityReal` | `override string ToString()` | `YamaEngine/ECS/EntityManagerReal.cs` | 63 |
| `ToString` | `GraphStats` | `override string ToString()` | `YamaEngine/ECS/ArchetypeGraph.cs` | 478 |
| `ToString` | `MigrationStep` | `override string ToString()` | `YamaEngine/ECS/ArchetypeGraph.cs` | 455 |
| `ToString` | `QueryCacheStats` | `override string ToString()` | `YamaEngine/ECS/EntityQueryCache.cs` | 360 |
| `ToString` | `QueryDesc` | `override string ToString()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 363 |
| `ToString` | `QueryResult` | `override string ToString()` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 413 |
| `ToString` | `SchedulerStats` | `override string ToString()` | `YamaEngine/ECS/SystemScheduler.cs` | 599 |
| `ToString` | `SparseSetStats` | `override string ToString()` | `YamaEngine/ECS/EntitySparseSet.cs` | 595 |
| `ToString` | `TimeSnapshot` | `override string ToString()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 460 |
| `ToTreeString` | `ComponentSystemGroup` | `string ToTreeString(int indent = 0)` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 242 |
| `TotalBuffersPlayed` | `ECBStats` | `long TotalBuffersPlayed` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 533 |
| `TotalCached` | `QueryCacheStats` | `long TotalCached` | `YamaEngine/ECS/EntityQueryCache.cs` | 333 |
| `TotalClears` | `QueryCacheStats` | `long TotalClears` | `YamaEngine/ECS/EntityQueryCache.cs` | 345 |
| `TotalCommandsPlayed` | `ECBStats` | `long TotalCommandsPlayed` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 532 |
| `TotalCommandsRecorded` | `ECBStats` | `long TotalCommandsRecorded` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 531 |
| `TotalComponentsAdded` | `SparseSetStats` | `long TotalComponentsAdded` | `YamaEngine/ECS/EntitySparseSet.cs` | 591 |
| `TotalComponentsRemoved` | `SparseSetStats` | `long TotalComponentsRemoved` | `YamaEngine/ECS/EntitySparseSet.cs` | 592 |
| `TotalComponentsSet` | `SparseSetStats` | `long TotalComponentsSet` | `YamaEngine/ECS/EntitySparseSet.cs` | 593 |
| `TotalCreated` | `SparseSetStats` | `long TotalCreated` | `YamaEngine/ECS/EntitySparseSet.cs` | 587 |
| `TotalCreatedIds` | `SparseSetStats` | `long TotalCreatedIds` | `YamaEngine/ECS/EntitySparseSet.cs` | 589 |
| `TotalDestroyed` | `SparseSetStats` | `long TotalDestroyed` | `YamaEngine/ECS/EntitySparseSet.cs` | 588 |
| `TotalErrors` | `SchedulerStats` | `int TotalErrors` | `YamaEngine/ECS/SystemScheduler.cs` | 597 |
| `TotalEvicted` | `QueryCacheStats` | `long TotalEvicted` | `YamaEngine/ECS/EntityQueryCache.cs` | 330 |
| `TotalFrames` | `SchedulerStats` | `long TotalFrames` | `YamaEngine/ECS/SystemScheduler.cs` | 591 |
| `TotalInvalidations` | `QueryCacheStats` | `long TotalInvalidations` | `YamaEngine/ECS/EntityQueryCache.cs` | 342 |
| `TotalMatchTimeMs` | `QueryCacheStats` | `double TotalMatchTimeMs` | `YamaEngine/ECS/EntityQueryCache.cs` | 339 |
| `TotalQueries` | `QueryCacheStats` | `long TotalQueries` | `YamaEngine/ECS/EntityQueryCache.cs` | 336 |
| `TotalSystemUpdates` | `SchedulerStats` | `int TotalSystemUpdates` | `YamaEngine/ECS/SystemScheduler.cs` | 594 |
| `TotalWarmups` | `QueryCacheStats` | `long TotalWarmups` | `YamaEngine/ECS/EntityQueryCache.cs` | 348 |
| `TrackedTypes` | `ChangeFilteredQuery` | `IReadOnlyCollection<int> TrackedTypes` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 623 |
| `TransferEntity` | `WorldSystemManager` | `EntityReal TransferEntity(WorldReal sourceWorld, EntityReal sourceEntity, WorldReal destWorld)` | `YamaEngine/ECS/WorldManagementReal.cs` | 448 |
| `TriangleCount` | `MeshComponent` | `int TriangleCount` | `YamaEngine/ECS/EntityComponentSystem.cs` | 50 |
| `TriggerTime` | `WorldTimeSystem` | `float TriggerTime` | `YamaEngine/ECS/WorldTimeSystem.cs` | 421 |
| `Triggers` | `AnimatorStateComponent` | `HashSet<string> Triggers` | `YamaEngine/ECS/Components.cs` | 90 |
| `TryGet` | `EntityQueryCache` | `bool TryGet(QueryDesc desc, out QueryResult result)` | `YamaEngine/ECS/EntityQueryCache.cs` | 89 |
| `TryGet` | `OptionalComponentDataAccessor` | `bool TryGet(out ComponentDataAccessor<T> accessor)` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 266 |
| `Type` | `ComponentType` | `readonly Type Type` | `YamaEngine/ECS/EntityComponentSystem.cs` | 143 |
| `Type` | `ComponentTypeReal` | `readonly Type Type` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 26 |
| `Type` | `ECBCommand` | `ECBCommandType Type` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 521 |
| `Type` | `LightType` | `LightType Type` | `YamaEngine/ECS/EntityComponentSystem.cs` | 61 |
| `Type` | `SystemGroup` | `SystemGroupType Type` | `YamaEngine/ECS/EntityComponentSystem.cs` | 914 |
| `Type` | `SystemScheduler` | `Type Type` | `YamaEngine/ECS/SystemScheduler.cs` | 570 |
| `TypeIndex` | `ComponentType` | `readonly int TypeIndex` | `YamaEngine/ECS/EntityComponentSystem.cs` | 141 |
| `TypeIndex` | `ComponentTypeReal` | `readonly int TypeIndex` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 24 |
| `TypeSet` | `ArchetypeReal` | `readonly TypeSet TypeSet` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 460 |
| `TypeSet` | `TypeSet` | `TypeSet(IReadOnlyList<ComponentTypeReal> types)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 136 |
| `UICanvasComponent` | `UICanvasComponent` | `UICanvasComponent()` | `YamaEngine/ECS/UIComponents.cs` | 62 |
| `UIElementComponent` | `UIElementComponent` | `UIElementComponent()` | `YamaEngine/ECS/UIComponents.cs` | 154 |
| `UnscaledDeltaTime` | `WorldTimeSystem` | `float UnscaledDeltaTime` | `YamaEngine/ECS/WorldTimeSystem.cs` | 82 |
| `Up` | `TransformComponent` | `Vector3 Up` | `YamaEngine/ECS/EntityComponentSystem.cs` | 40 |
| `Update` | `EntityComponentSystem` | `void Update(float dt)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1293 |
| `Update` | `ParallelSystemBase` | `sealed override void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1049 |
| `Update` | `ParallelSystemBase` | `sealed override void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1088 |
| `Update` | `ParallelSystemBase` | `sealed override void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1128 |
| `Update` | `QueryCacheManager` | `void Update()` | `YamaEngine/ECS/EntityQueryCache.cs` | 513 |
| `Update` | `SystemBase` | `abstract void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 907 |
| `Update` | `SystemGroup` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 928 |
| `Update` | `SystemGroupReal` | `void Update(float dt, WorldReal world)` | `YamaEngine/ECS/SystemBaseReal.cs` | 489 |
| `Update` | `SystemScheduler` | `void Update(float deltaTime)` | `YamaEngine/ECS/SystemScheduler.cs` | 277 |
| `Update` | `Timeline` | `void Update(float deltaTime)` | `YamaEngine/ECS/WorldTimeSystem.cs` | 566 |
| `Update` | `World` | `void Update(float dt)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1006 |
| `Update` | `WorldReal` | `void Update(float dt)` | `YamaEngine/ECS/WorldManagementReal.cs` | 175 |
| `UpdateAfterAttribute` | `UpdateAfterAttribute` | `UpdateAfterAttribute(Type systemType)` | `YamaEngine/ECS/SystemBaseReal.cs` | 360 |
| `UpdateAll` | `WorldSystemManager` | `void UpdateAll(float dt)` | `YamaEngine/ECS/WorldManagementReal.cs` | 433 |
| `UpdateBeforeAttribute` | `UpdateBeforeAttribute` | `UpdateBeforeAttribute(Type systemType)` | `YamaEngine/ECS/SystemBaseReal.cs` | 352 |
| `UpdateGroup` | `World` | `void UpdateGroup(float dt, SystemGroupType groupType)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1014 |
| `UpdateInGroupAttribute` | `UpdateInGroupAttribute` | `UpdateInGroupAttribute(Type groupType)` | `YamaEngine/ECS/SystemBaseReal.cs` | 344 |
| `Value` | `T1Like` | `T Value` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 508 |
| `Velocity` | `NavAgentComponent` | `Vector3 Velocity` | `YamaEngine/ECS/NavComponents.cs` | 38 |
| `Version` | `ArchetypeManager` | `ulong Version` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 655 |
| `Version` | `CacheEntryInfo` | `ulong Version` | `YamaEngine/ECS/EntityQueryCache.cs` | 375 |
| `Version` | `EntityQueryCache` | `ulong Version` | `YamaEngine/ECS/EntityQueryCache.cs` | 304 |
| `Version` | `EntityReal` | `readonly uint Version` | `YamaEngine/ECS/EntityManagerReal.cs` | 31 |
| `Version` | `EntityRecord` | `uint Version` | `YamaEngine/ECS/EntityManagerReal.cs` | 72 |
| `Version` | `QueryResult` | `ulong Version` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 405 |
| `VertexCount` | `MeshComponent` | `int VertexCount` | `YamaEngine/ECS/EntityComponentSystem.cs` | 51 |
| `Warmup` | `EntityQueryCache` | `void Warmup(IEnumerable<QueryDesc> queries, Func<QueryDesc, QueryResult> factory)` | `YamaEngine/ECS/EntityQueryCache.cs` | 238 |
| `Where` | `ChunkIteratorExtensions` | `static ChunkFilter Where(this ComponentChunkIterator iterator,` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 767 |
| `WithIndex` | `ChunkIteratorExtensions` | `static IndexedChunkIterator WithIndex(this ComponentChunkIterator iterator)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 783 |
| `WithName` | `QueryDescBuilder` | `QueryDescBuilder WithName(string name)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 482 |
| `World` | `EntityComponentSystem` | `World World` | `YamaEngine/ECS/EntityComponentSystem.cs` | 1310 |
| `World` | `SystemBase` | `World World` | `YamaEngine/ECS/EntityComponentSystem.cs` | 904 |
| `World` | `World` | `World(string name = "DefaultWorld", int initialCapacity = 1024)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 949 |
| `WorldCount` | `WorldSystemManager` | `int WorldCount` | `YamaEngine/ECS/WorldManagementReal.cs` | 344 |
| `WorldCreated` | `WorldSystemManager` | `event Action<WorldReal>? WorldCreated` | `YamaEngine/ECS/WorldManagementReal.cs` | 346 |
| `WorldDestroyed` | `WorldSystemManager` | `event Action<WorldReal>? WorldDestroyed` | `YamaEngine/ECS/WorldManagementReal.cs` | 347 |
| `WorldReal` | `WorldReal` | `WorldReal(string name = "DefaultWorld", int initialEntityCapacity = 4096)` | `YamaEngine/ECS/WorldManagementReal.cs` | 94 |
| `WorldSize` | `UICanvasComponent` | `Vector2 WorldSize` | `YamaEngine/ECS/UIComponents.cs` | 51 |
| `WorldStarted` | `WorldReal` | `event Action<WorldReal>? WorldStarted` | `YamaEngine/ECS/WorldManagementReal.cs` | 88 |
| `WorldStopped` | `WorldReal` | `event Action<WorldReal>? WorldStopped` | `YamaEngine/ECS/WorldManagementReal.cs` | 89 |
| `WorldSystemManager` | `WorldSystemManager` | `WorldSystemManager()` | `YamaEngine/ECS/WorldManagementReal.cs` | 349 |
| `WorldTime` | `SystemScheduler` | `float WorldTime` | `YamaEngine/ECS/SystemScheduler.cs` | 63 |
| `WorldTimeSystem` | `WorldTimeSystem` | `WorldTimeSystem()` | `YamaEngine/ECS/WorldTimeSystem.cs` | 127 |
| `WorldUpdated` | `WorldReal` | `event Action<WorldReal, float>? WorldUpdated` | `YamaEngine/ECS/WorldManagementReal.cs` | 87 |
| `Worlds` | `WorldSystemManager` | `IReadOnlyList<WorldReal> Worlds` | `YamaEngine/ECS/WorldManagementReal.cs` | 331 |
| `ZOrder` | `UIElementComponent` | `int ZOrder` | `YamaEngine/ECS/UIComponents.cs` | 120 |
| `action` | `ComponentChunkIterator` | `void ForEach<T1, T2>(ChunkAction<T1, T2> action)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 146 |
| `action` | `ComponentChunkIterator` | `void ForEach<T1, T2, T3>(ChunkAction<T1, T2, T3> action)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 164 |
| `action` | `ComponentChunkIterator` | `void ForEachParallel<T1, T2>(ChunkAction<T1, T2> action)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 368 |
| `action` | `EntityQuery` | `void ForEach<T1>(RefAction<T1> action)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 717 |
| `action` | `EntityQuery` | `void ForEach<T1, T2>(RefAction<T1, T2> action)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 740 |
| `action` | `EntityQuery` | `void ForEach<T1, T2, T3>(RefAction<T1, T2, T3> action)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 767 |
| `action` | `JobSystem` | `static void ParallelForEach<T1>(EntityQuery query, RefAction<T1> action)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 872 |
| `c1` | `EntityCommandBufferExtensions` | `static EntityReal CreateEntityWith<T1>(this EntityCommandBuffer ecb, in T1 c1)` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 561 |
| `callback` | `EntityQueryReal` | `void Execute<T1, T2>(RefQueryAction<EntityReal, T1, T2> callback)` | `YamaEngine/ECS/SystemBaseReal.cs` | 140 |
| `callback` | `EntityQueryReal` | `void Execute<T1, T2, T3>(RefQueryAction<EntityReal, T1, T2, T3> callback)` | `YamaEngine/ECS/SystemBaseReal.cs` | 169 |
| `componentTypeIndex` | `ArchetypeChunkExtensions` | `static ref T GetComponentDataRef<T>(this ArchetypeChunk chunk, int entityLocalIndex, int componentTypeIndex)` | `YamaEngine/ECS/SystemBaseReal.cs` | 289 |
| `componentTypeIndex` | `ArchetypeChunkExtensions` | `static ref T GetArrayRef<T>(this ArchetypeChunk chunk, int entityLocalIndex, int componentTypeIndex)` | `YamaEngine/ECS/SystemBaseReal.cs` | 635 |
| `componentTypeIndex` | `ChunkRefAccessor` | `static ref T GetComponentDataRef<T>(ArchetypeChunk chunk, int entityLocalIndex, int componentTypeIndex)` | `YamaEngine/ECS/SystemBaseReal.cs` | 325 |
| `ecb` | `EntityCommandBufferExtensions` | `static EntityReal CreateEntityWith<T1, T2>(this EntityCommandBuffer ecb,` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 572 |
| `ecb` | `EntityCommandBufferExtensions` | `static EntityReal CreateEntityWith<T1, T2, T3>(this EntityCommandBuffer ecb,` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 586 |
| `em` | `EntityQueryBuilder` | `static EntityQuery WithAll<T1, T2>(this EntityManager em)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 827 |
| `em` | `EntityQueryBuilder` | `static EntityQuery WithAll<T1, T2, T3>(this EntityManager em)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 830 |
| `index` | `ArchetypeChunkArray` | `ArchetypeChunk this[int index]` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 532 |
| `index` | `ChunkIterator` | `ArchetypeChunk this[int index]` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 544 |
| `index` | `ComponentBuffer` | `ref T this[int index]` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 509 |
| `index` | `ComponentChunkIterator` | `ArchetypeChunk this[int index]` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 497 |
| `index` | `ComponentDataAccessor` | `ref T this[int index]` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 42 |
| `index` | `ComponentDataAccessor` | `(T1, T2) this[int index]` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 158 |
| `index` | `ComponentDataAccessor` | `(T1, T2, T3) this[int index]` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 183 |
| `index` | `ComponentDataAccessor` | `(T1, T2, T3, T4) this[int index]` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 211 |
| `index` | `EntityAccessor` | `ref EntityReal this[int index]` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 292 |
| `index` | `EntityComponentAccessor` | `(EntityReal entity, T component) this[int index]` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 325 |
| `index` | `NativeArray` | `ref T this[int index]` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 632 |
| `index` | `ReadOnlyComponentDataAccessor` | `ref readonly T this[int index]` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 228 |
| `job` | `JobSystem` | `static void Run<TJob, T1>(EntityQuery query, TJob job)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 861 |
| `new` | `SystemBuilder` | `SystemBuilder Add<T>() where T : SystemBaseReal, new()` | `YamaEngine/ECS/SystemScheduler.cs` | 623 |
| `new` | `SystemBuilder` | `SystemBuilder Add<T>(params Type[] dependencies) where T : SystemBaseReal, new()` | `YamaEngine/ECS/SystemScheduler.cs` | 630 |
| `new` | `SystemGroupBuilder` | `SystemGroupBuilder Add<T>() where T : SystemBaseReal, new()` | `YamaEngine/ECS/ComponentSystemGroup.cs` | 366 |
| `operator` | `ComponentType` | `static bool operator ==(ComponentType a, ComponentType b)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 155 |
| `operator` | `ComponentType` | `static bool operator !=(ComponentType a, ComponentType b)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 156 |
| `operator` | `ComponentTypeReal` | `static bool operator ==(ComponentTypeReal a, ComponentTypeReal b)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 42 |
| `operator` | `ComponentTypeReal` | `static bool operator !=(ComponentTypeReal a, ComponentTypeReal b)` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 43 |
| `operator` | `Entity` | `static bool operator ==(Entity a, Entity b)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 131 |
| `operator` | `Entity` | `static bool operator !=(Entity a, Entity b)` | `YamaEngine/ECS/EntityComponentSystem.cs` | 132 |
| `operator` | `EntityReal` | `static bool operator ==(EntityReal a, EntityReal b)` | `YamaEngine/ECS/EntityManagerReal.cs` | 61 |
| `operator` | `EntityReal` | `static bool operator !=(EntityReal a, EntityReal b)` | `YamaEngine/ECS/EntityManagerReal.cs` | 62 |
| `selector` | `ComponentChunkIterator` | `TResult[] Select<TComponent, TResult>(Func<TComponent, TResult> selector)` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 398 |
| `struct` | `ArchetypeChunk` | `T GetComponentData<T>(int entityLocalIndex, int componentTypeIndex) where T : struct` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 289 |
| `struct` | `ArchetypeChunk` | `void SetComponentData<T>(int entityLocalIndex, int componentTypeIndex, in T value) where T : struct` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 301 |
| `struct` | `ArchetypeChunk` | `unsafe T* GetComponentDataPtr<T>(int entityLocalIndex, int componentTypeIndex) where T : struct` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 313 |
| `struct` | `ArchetypeChunk` | `ref T GetComponentDataDirect<T>(int entityLocalIndex, int componentTypeIndex) where T : struct` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 418 |
| `struct` | `ArchetypeChunkArray` | `NativeArray<T> CreateComponentDataArray<T>() where T : struct` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 554 |
| `struct` | `ArchetypeChunkArray` | `void WriteBackComponentData<T>(NativeArray<T> data) where T : struct` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 573 |
| `struct` | `ChunkFilter` | `void ForEach<T1>(ChunkAction<T1> action) where T1 : struct` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 735 |
| `struct` | `ComponentAccessorExtensions` | `static ComponentDataAccessor<T> GetAccessor<T>(this ArchetypeChunk chunk) where T : struct` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 360 |
| `struct` | `ComponentAccessorExtensions` | `static ReadOnlyComponentDataAccessor<T> GetReadOnlyAccessor<T>(this ArchetypeChunk chunk) where T : struct` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 366 |
| `struct` | `ComponentAccessorExtensions` | `static OptionalComponentDataAccessor<T> GetOptionalAccessor<T>(this ArchetypeChunk chunk) where T : struct` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 372 |
| `struct` | `ComponentAccessorExtensions` | `static EntityComponentAccessor<T> GetEntityComponentAccessor<T>(this ArchetypeChunk chunk) where T : struct` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 384 |
| `struct` | `ComponentAccessorExtensions` | `static T GetComponent<T>(this ArchetypeChunk chunk, int entityIndex) where T : struct` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 390 |
| `struct` | `ComponentAccessorExtensions` | `static void SetComponent<T>(this ArchetypeChunk chunk, int entityIndex, in T value) where T : struct` | `YamaEngine/ECS/ComponentDataAccessor.cs` | 397 |
| `struct` | `ComponentChunkIterator` | `void ForEach<T1>(ChunkAction<T1> action) where T1 : struct` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 131 |
| `struct` | `ComponentChunkIterator` | `T[] ToComponentDataArray<T>() where T : struct` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 276 |
| `struct` | `ComponentChunkIterator` | `void ForEachParallel<T1>(ChunkAction<T1> action) where T1 : struct` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 345 |
| `struct` | `ComponentChunkIterator` | `int Count<TComponent>(Func<TComponent, bool> predicate) where TComponent : struct` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 423 |
| `struct` | `ComponentChunkIterator` | `bool Any<TComponent>(Func<TComponent, bool> predicate) where TComponent : struct` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 443 |
| `struct` | `ComponentChunkIterator` | `bool All<TComponent>(Func<TComponent, bool> predicate) where TComponent : struct` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 462 |
| `struct` | `ComponentTypeRealCache` | `static ComponentTypeReal Get<T>() where T : struct` | `YamaEngine/ECS/ArchetypeECSReal.cs` | 57 |
| `struct` | `ConcurrentEntityCommandBuffer` | `void AddComponent<T>(EntityReal entity, in T component) where T : struct` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 448 |
| `struct` | `ConcurrentEntityCommandBuffer` | `void RemoveComponent<T>(EntityReal entity) where T : struct` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 461 |
| `struct` | `ConcurrentEntityCommandBuffer` | `void SetComponent<T>(EntityReal entity, in T component) where T : struct` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 473 |
| `struct` | `EntityCommandBuffer` | `void AddComponent<T>(EntityReal entity, in T component) where T : struct` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 237 |
| `struct` | `EntityCommandBuffer` | `void AddComponent<T>(EntityReal entity) where T : struct` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 250 |
| `struct` | `EntityCommandBuffer` | `void RemoveComponent<T>(EntityReal entity) where T : struct` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 263 |
| `struct` | `EntityCommandBuffer` | `void SetComponent<T>(EntityReal entity, in T component) where T : struct` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 275 |
| `struct` | `EntityManagerReal` | `void AddComponent<T>(EntityReal entity, T component) where T : struct` | `YamaEngine/ECS/EntityManagerReal.cs` | 281 |
| `struct` | `EntityManagerReal` | `void AddComponent<T>(EntityReal entity) where T : struct` | `YamaEngine/ECS/EntityManagerReal.cs` | 347 |
| `struct` | `EntityManagerReal` | `bool RemoveComponent<T>(EntityReal entity) where T : struct` | `YamaEngine/ECS/EntityManagerReal.cs` | 356 |
| `struct` | `EntityManagerReal` | `void SetComponentData<T>(EntityReal entity, T data) where T : struct` | `YamaEngine/ECS/EntityManagerReal.cs` | 409 |
| `struct` | `EntityManagerReal` | `T GetComponentData<T>(EntityReal entity) where T : struct` | `YamaEngine/ECS/EntityManagerReal.cs` | 430 |
| `struct` | `EntityManagerReal` | `bool TryGetComponentData<T>(EntityReal entity, out T data) where T : struct` | `YamaEngine/ECS/EntityManagerReal.cs` | 451 |
| `struct` | `EntityManagerReal` | `bool HasComponent<T>(EntityReal entity) where T : struct` | `YamaEngine/ECS/EntityManagerReal.cs` | 474 |
| `struct` | `EntityManagerReal` | `int GetComponentTypeIndex<T>() where T : struct` | `YamaEngine/ECS/EntityManagerReal.cs` | 491 |
| `struct` | `EntityQueryReal` | `void Execute<T>(RefQueryAction<EntityReal, T> callback) where T : struct` | `YamaEngine/ECS/SystemBaseReal.cs` | 115 |
| `struct` | `EntitySparseSet` | `void AddComponent<T>(EntityReal entity, in T component) where T : struct` | `YamaEngine/ECS/EntitySparseSet.cs` | 213 |
| `struct` | `EntitySparseSet` | `bool RemoveComponent<T>(EntityReal entity) where T : struct` | `YamaEngine/ECS/EntitySparseSet.cs` | 227 |
| `struct` | `EntitySparseSet` | `ref T GetComponent<T>(EntityReal entity) where T : struct` | `YamaEngine/ECS/EntitySparseSet.cs` | 245 |
| `struct` | `EntitySparseSet` | `void SetComponent<T>(EntityReal entity, in T component) where T : struct` | `YamaEngine/ECS/EntitySparseSet.cs` | 262 |
| `struct` | `EntitySparseSet` | `bool HasComponent<T>(EntityReal entity) where T : struct` | `YamaEngine/ECS/EntitySparseSet.cs` | 276 |
| `struct` | `EntitySparseSet` | `List<EntityReal> GetEntitiesWith<T>() where T : struct` | `YamaEngine/ECS/EntitySparseSet.cs` | 292 |
| `struct` | `EntitySparseSet` | `ReadOnlySpan<T> GetComponentData<T>() where T : struct` | `YamaEngine/ECS/EntitySparseSet.cs` | 310 |
| `struct` | `EntitySparseSet` | `void ForEachWith<T>(RefQueryAction<EntityReal, T> action) where T : struct` | `YamaEngine/ECS/EntitySparseSet.cs` | 417 |
| `struct` | `IndexedChunkIterator` | `void ForEachIndex<T1>(ChunkIndexAction<T1> action) where T1 : struct` | `YamaEngine/ECS/ComponentChunkIterator.cs` | 688 |
| `struct` | `QueryDescBuilder` | `QueryDescBuilder All<T>() where T : struct` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 440 |
| `struct` | `QueryDescBuilder` | `QueryDescBuilder Any<T>() where T : struct` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 454 |
| `struct` | `QueryDescBuilder` | `QueryDescBuilder None<T>() where T : struct` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 468 |
| `struct` | `QueryDescription` | `QueryDescription AllOf<T>() where T : struct` | `YamaEngine/ECS/EntityManagerReal.cs` | 618 |
| `struct` | `QueryDescription` | `QueryDescription AnyOf<T>() where T : struct` | `YamaEngine/ECS/EntityManagerReal.cs` | 619 |
| `struct` | `QueryDescription` | `QueryDescription NoneOf<T>() where T : struct` | `YamaEngine/ECS/EntityManagerReal.cs` | 620 |
| `struct` | `QueryHelper` | `static QueryDesc QueryAll<T1>(ArchetypeQuerySystem system) where T1 : struct` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 557 |
| `system` | `QueryHelper` | `static QueryDesc QueryAll<T1, T2>(ArchetypeQuerySystem system)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 566 |
| `system` | `QueryHelper` | `static QueryDesc QueryAll<T1, T2, T3>(ArchetypeQuerySystem system)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 578 |
| `system` | `QueryHelper` | `static QueryDesc QueryAllNone<T1, TExclude>(ArchetypeQuerySystem system)` | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 592 |
| `已排序` | `Archetype` | `readonly ComponentType[] ComponentTypes; // 已排序` | `YamaEngine/ECS/EntityComponentSystem.cs` | 273 |
| `装箱的组件数据` | `ECBCommand` | `object ComponentData; // 装箱的组件数据` | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 524 |
