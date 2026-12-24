# 类型索引 · `YamaEngine.ECS`

> 命名空间 YamaEngine.ECS 下的全部类型声明，按源文件顺序排列。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 类型声明 | 130 |
| 公开/受保护成员 | 967 |
| 涉及源文件 | 19 |

---

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `ComponentTypeReal` | `struct` | 11 | `YamaEngine/ECS/ArchetypeECSReal.cs` | 22 |
| `ComponentTypeRealCache` | `class` | 4 | `YamaEngine/ECS/ArchetypeECSReal.cs` | 50 |
| `TypeSet` | `class` | 5 | `YamaEngine/ECS/ArchetypeECSReal.cs` | 131 |
| `ArchetypeChunk` | `class` | 16 | `YamaEngine/ECS/ArchetypeECSReal.cs` | 183 |
| `ArchetypeReal` | `class` | 15 | `YamaEngine/ECS/ArchetypeECSReal.cs` | 451 |
| `ArchetypeManager` | `class` | 10 | `YamaEngine/ECS/ArchetypeECSReal.cs` | 637 |
| `ArchetypeGraph` | `class` | 18 | `YamaEngine/ECS/ArchetypeGraph.cs` | 33 |
| `MigrationOp` | `enum` | 0 | `YamaEngine/ECS/ArchetypeGraph.cs` | 443 |
| `MigrationStep` | `struct` | 3 | `YamaEngine/ECS/ArchetypeGraph.cs` | 450 |
| `GraphStats` | `class` | 5 | `YamaEngine/ECS/ArchetypeGraph.cs` | 463 |
| `ArchetypeQuerySystem` | `class` | 15 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 29 |
| `QueryDesc` | `class` | 10 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 295 |
| `QueryResult` | `class` | 7 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 393 |
| `QueryDescBuilder` | `class` | 8 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 426 |
| `ChunkIterator` | `struct` | 6 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 511 |
| `QueryHelper` | `class` | 4 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 554 |
| `ChangeFilteredQuery` | `class` | 5 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 612 |
| `BatchQueryExecutor` | `class` | 5 | `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 695 |
| `ComponentChunkIterator` | `struct` | 24 | `YamaEngine/ECS/ComponentChunkIterator.cs` | 52 |
| `T1Like` | `struct` | 1 | `YamaEngine/ECS/ComponentChunkIterator.cs` | 506 |
| `ArchetypeChunkArray` | `class` | 8 | `YamaEngine/ECS/ComponentChunkIterator.cs` | 519 |
| `NativeArray` | `class` | 8 | `YamaEngine/ECS/ComponentChunkIterator.cs` | 609 |
| `IndexedChunkIterator` | `struct` | 3 | `YamaEngine/ECS/ComponentChunkIterator.cs` | 658 |
| `ChunkFilter` | `struct` | 4 | `YamaEngine/ECS/ComponentChunkIterator.cs` | 712 |
| `ChunkIteratorExtensions` | `class` | 3 | `YamaEngine/ECS/ComponentChunkIterator.cs` | 764 |
| `ComponentDataAccessor` | `struct` | 13 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 29 |
| `ComponentDataAccessor` | `struct` | 5 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 142 |
| `ComponentDataAccessor` | `struct` | 6 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 164 |
| `ComponentDataAccessor` | `struct` | 7 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 189 |
| `ReadOnlyComponentDataAccessor` | `struct` | 4 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 222 |
| `OptionalComponentDataAccessor` | `struct` | 4 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 247 |
| `EntityAccessor` | `struct` | 4 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 285 |
| `EntityComponentAccessor` | `struct` | 5 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 311 |
| `EntityComponentAccessor` | `struct` | 5 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 332 |
| `ComponentAccessorExtensions` | `class` | 7 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 357 |
| `DynamicComponentAccessor` | `class` | 7 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 412 |
| `ComponentBuffer` | `class` | 12 | `YamaEngine/ECS/ComponentDataAccessor.cs` | 460 |
| `ComponentSystemGroup` | `class` | 19 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 35 |
| `RootSystemGroup` | `class` | 1 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 277 |
| `InitializationSystemGroup` | `class` | 1 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 285 |
| `SimulationSystemGroup` | `class` | 1 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 293 |
| `PresentationSystemGroup` | `class` | 1 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 301 |
| `FixedStepSimulationSystemGroup` | `class` | 4 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 310 |
| `SystemGroupBuilder` | `class` | 6 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 356 |
| `DefaultSystemGroupSetup` | `class` | 1 | `YamaEngine/ECS/ComponentSystemGroup.cs` | 409 |
| `AnimatorComponent` | `struct` | 11 | `YamaEngine/ECS/Components.cs` | 20 |
| `AnimatorStateComponent` | `struct` | 9 | `YamaEngine/ECS/Components.cs` | 63 |
| `TimelineComponent` | `struct` | 7 | `YamaEngine/ECS/Components.cs` | 100 |
| `EntityCommandBufferSystem` | `class` | 9 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 34 |
| `EntityCommandBuffer` | `class` | 11 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 191 |
| `ConcurrentEntityCommandBuffer` | `class` | 7 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 407 |
| `ECBCommandType` | `enum` | 0 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 508 |
| `ECBCommand` | `struct` | 5 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 519 |
| `ECBStats` | `class` | 4 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 529 |
| `EntityCommandBufferExtensions` | `class` | 3 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 549 |
| `CommandBufferScope` | `struct` | 3 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 607 |
| `ECBSystemExtensions` | `class` | 1 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 631 |
| `EntityManagerReal` | `class` | 4 | `YamaEngine/ECS/EntityCommandBufferSystem.cs` | 647 |
| `IComponent` | `interface` | 0 | `YamaEngine/ECS/EntityComponentSystem.cs` | 20 |
| `TransformComponent` | `struct` | 7 | `YamaEngine/ECS/EntityComponentSystem.cs` | 22 |
| `MeshComponent` | `struct` | 9 | `YamaEngine/ECS/EntityComponentSystem.cs` | 43 |
| `LightComponent` | `struct` | 0 | `YamaEngine/ECS/EntityComponentSystem.cs` | 58 |
| `LightType` | `enum` | 8 | `YamaEngine/ECS/EntityComponentSystem.cs` | 60 |
| `CameraComponent` | `struct` | 11 | `YamaEngine/ECS/EntityComponentSystem.cs` | 71 |
| `RigidbodyComponent` | `struct` | 4 | `YamaEngine/ECS/EntityComponentSystem.cs` | 88 |
| `TagComponent` | `struct` | 4 | `YamaEngine/ECS/EntityComponentSystem.cs` | 96 |
| `RelationshipComponent` | `struct` | 2 | `YamaEngine/ECS/EntityComponentSystem.cs` | 104 |
| `Entity` | `struct` | 11 | `YamaEngine/ECS/EntityComponentSystem.cs` | 113 |
| `ComponentType` | `struct` | 11 | `YamaEngine/ECS/EntityComponentSystem.cs` | 139 |
| `Chunk` | `class` | 8 | `YamaEngine/ECS/EntityComponentSystem.cs` | 204 |
| `Archetype` | `class` | 8 | `YamaEngine/ECS/EntityComponentSystem.cs` | 271 |
| `EntityManager` | `class` | 20 | `YamaEngine/ECS/EntityComponentSystem.cs` | 358 |
| `EntityQuery` | `class` | 7 | `YamaEngine/ECS/EntityComponentSystem.cs` | 682 |
| `EntityQueryBuilder` | `class` | 3 | `YamaEngine/ECS/EntityComponentSystem.cs` | 823 |
| `IJobForEach` | `interface` | 0 | `YamaEngine/ECS/EntityComponentSystem.cs` | 838 |
| `IJobForEach` | `interface` | 0 | `YamaEngine/ECS/EntityComponentSystem.cs` | 844 |
| `IJobForEach` | `interface` | 0 | `YamaEngine/ECS/EntityComponentSystem.cs` | 851 |
| `JobSystem` | `class` | 2 | `YamaEngine/ECS/EntityComponentSystem.cs` | 859 |
| `SystemGroupType` | `enum` | 0 | `YamaEngine/ECS/EntityComponentSystem.cs` | 886 |
| `ISystem` | `interface` | 0 | `YamaEngine/ECS/EntityComponentSystem.cs` | 895 |
| `SystemBase` | `class` | 4 | `YamaEngine/ECS/EntityComponentSystem.cs` | 901 |
| `SystemGroup` | `class` | 8 | `YamaEngine/ECS/EntityComponentSystem.cs` | 912 |
| `World` | `class` | 14 | `YamaEngine/ECS/EntityComponentSystem.cs` | 941 |
| `ParallelSystemBase` | `class` | 2 | `YamaEngine/ECS/EntityComponentSystem.cs` | 1044 |
| `ParallelSystemBase` | `class` | 2 | `YamaEngine/ECS/EntityComponentSystem.cs` | 1084 |
| `ParallelSystemBase` | `class` | 2 | `YamaEngine/ECS/EntityComponentSystem.cs` | 1123 |
| `EntityComponentSystem` | `class` | 24 | `YamaEngine/ECS/EntityComponentSystem.cs` | 1169 |
| `EntityReal` | `struct` | 15 | `YamaEngine/ECS/EntityManagerReal.cs` | 25 |
| `EntityRecord` | `struct` | 6 | `YamaEngine/ECS/EntityManagerReal.cs` | 69 |
| `EntityManagerReal` | `class` | 24 | `YamaEngine/ECS/EntityManagerReal.cs` | 94 |
| `QueryDescription` | `class` | 6 | `YamaEngine/ECS/EntityManagerReal.cs` | 607 |
| `EntityQueryCache` | `class` | 19 | `YamaEngine/ECS/EntityQueryCache.cs` | 30 |
| `QueryCacheStats` | `class` | 13 | `YamaEngine/ECS/EntityQueryCache.cs` | 320 |
| `CacheEntryInfo` | `struct` | 8 | `YamaEngine/ECS/EntityQueryCache.cs` | 373 |
| `LayeredQueryCache` | `class` | 8 | `YamaEngine/ECS/EntityQueryCache.cs` | 398 |
| `QueryCacheManager` | `class` | 7 | `YamaEngine/ECS/EntityQueryCache.cs` | 491 |
| `EntitySparseSet` | `class` | 22 | `YamaEngine/ECS/EntitySparseSet.cs` | 36 |
| `IComponentStorage` | `interface` | 0 | `YamaEngine/ECS/EntitySparseSet.cs` | 486 |
| `ComponentStorage` | `class` | 9 | `YamaEngine/ECS/EntitySparseSet.cs` | 497 |
| `SparseSetStats` | `class` | 9 | `YamaEngine/ECS/EntitySparseSet.cs` | 584 |
| `NavAgentComponent` | `struct` | 13 | `YamaEngine/ECS/NavComponents.cs` | 14 |
| `NavObstacleComponent` | `struct` | 3 | `YamaEngine/ECS/NavComponents.cs` | 57 |
| `PathRequestComponent` | `struct` | 6 | `YamaEngine/ECS/NavComponents.cs` | 70 |
| `DynamicNavObstacleComponent` | `struct` | 3 | `YamaEngine/ECS/NavComponents.cs` | 92 |
| `ParticleEmitterComponent` | `struct` | 14 | `YamaEngine/ECS/ParticleComponents.cs` | 20 |
| `ParticleShapeType` | `enum` | 0 | `YamaEngine/ECS/ParticleComponents.cs` | 79 |
| `EntityQueryReal` | `class` | 13 | `YamaEngine/ECS/SystemBaseReal.cs` | 30 |
| `ArchetypeChunkExtensions` | `class` | 1 | `YamaEngine/ECS/SystemBaseReal.cs` | 283 |
| `QueryScheduleStrategy` | `enum` | 0 | `YamaEngine/ECS/SystemBaseReal.cs` | 306 |
| `ChunkRefAccessor` | `class` | 1 | `YamaEngine/ECS/SystemBaseReal.cs` | 318 |
| `UpdateInGroupAttribute` | `class` | 2 | `YamaEngine/ECS/SystemBaseReal.cs` | 341 |
| `UpdateBeforeAttribute` | `class` | 2 | `YamaEngine/ECS/SystemBaseReal.cs` | 349 |
| `UpdateAfterAttribute` | `class` | 2 | `YamaEngine/ECS/SystemBaseReal.cs` | 357 |
| `SystemBaseReal` | `class` | 9 | `YamaEngine/ECS/SystemBaseReal.cs` | 371 |
| `SystemGroupReal` | `class` | 9 | `YamaEngine/ECS/SystemBaseReal.cs` | 440 |
| `ArchetypeChunkExtensions` | `class` | 1 | `YamaEngine/ECS/SystemBaseReal.cs` | 632 |
| `SystemScheduler` | `class` | 27 | `YamaEngine/ECS/SystemScheduler.cs` | 32 |
| `SchedulerStats` | `class` | 4 | `YamaEngine/ECS/SystemScheduler.cs` | 585 |
| `SystemBuilder` | `class` | 4 | `YamaEngine/ECS/SystemScheduler.cs` | 612 |
| `UIElementType` | `enum` | 0 | `YamaEngine/ECS/UIComponents.cs` | 20 |
| `UICanvasComponent` | `struct` | 9 | `YamaEngine/ECS/UIComponents.cs` | 36 |
| `UICanvasRenderMode` | `enum` | 0 | `YamaEngine/ECS/UIComponents.cs` | 77 |
| `UIElementComponent` | `struct` | 30 | `YamaEngine/ECS/UIComponents.cs` | 87 |
| `FixedStepMode` | `enum` | 0 | `YamaEngine/ECS/WorldManagementReal.cs` | 17 |
| `WorldReal` | `class` | 29 | `YamaEngine/ECS/WorldManagementReal.cs` | 29 |
| `WorldSystemManager` | `class` | 14 | `YamaEngine/ECS/WorldManagementReal.cs` | 328 |
| `WorldTimeSystem` | `class` | 33 | `YamaEngine/ECS/WorldTimeSystem.cs` | 25 |
| `TimeSnapshot` | `struct` | 8 | `YamaEngine/ECS/WorldTimeSystem.cs` | 437 |
| `Timeline` | `class` | 17 | `YamaEngine/ECS/WorldTimeSystem.cs` | 475 |
| `FrameTimeProfiler` | `class` | 11 | `YamaEngine/ECS/WorldTimeSystem.cs` | 599 |
