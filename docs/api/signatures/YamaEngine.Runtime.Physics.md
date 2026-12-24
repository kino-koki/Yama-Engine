# 签名倒排索引 · `YamaEngine.Runtime.Physics`

> 51 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 51 |
| 不同成员名 | 49 |
| 涉及类型 | 4 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `ApplyForce` | `PhysicsBridge` | `void ApplyForce(int entityId, Vector3 force)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 500 |
| `ApplyForceAtPoint` | `PhysicsBridge` | `void ApplyForceAtPoint(int entityId, Vector3 force, Vector3 worldPoint)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 514 |
| `ApplyImpulse` | `PhysicsBridge` | `void ApplyImpulse(int entityId, Vector3 impulse)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 507 |
| `AutoSyncFromPhysics` | `PhysicsBridgeConfig` | `bool AutoSyncFromPhysics` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 58 |
| `AutoSyncToPhysics` | `PhysicsBridgeConfig` | `bool AutoSyncToPhysics` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 55 |
| `Body` | `PhysicsBodyMapping` | `RigidBody? Body` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 112 |
| `BodyIndex` | `PhysicsBodyMapping` | `int BodyIndex` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 109 |
| `BodyIndex` | `RaycastHit` | `int BodyIndex` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 86 |
| `ClearMappings` | `PhysicsBridge` | `void ClearMappings()` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 310 |
| `Config` | `PhysicsBridge` | `PhysicsBridgeConfig Config` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 172 |
| `CreateBody` | `PhysicsBridge` | `int CreateBody(int entityId, Shape shape, BodyType bodyType = BodyType.Dynamic, float mass = 1f)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 222 |
| `Default` | `PhysicsBridgeConfig` | `static PhysicsBridgeConfig Default` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 63 |
| `DestroyBody` | `PhysicsBridge` | `bool DestroyBody(int entityId)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 294 |
| `Dispose` | `PhysicsBridge` | `void Dispose()` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 196 |
| `Distance` | `RaycastHit` | `float Distance` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 83 |
| `EnableCCD` | `PhysicsBridgeConfig` | `bool EnableCCD` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 52 |
| `EntityId` | `PhysicsBodyMapping` | `int EntityId` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 106 |
| `EntityId` | `RaycastHit` | `int EntityId` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 89 |
| `FixedTimestep` | `PhysicsBridgeConfig` | `float FixedTimestep` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 40 |
| `GetEntityIdForBody` | `PhysicsBridge` | `int GetEntityIdForBody(int bodyIndex)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 328 |
| `GetLinearVelocity` | `PhysicsBridge` | `Vector3 GetLinearVelocity(int entityId)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 529 |
| `GetMapping` | `PhysicsBridge` | `PhysicsBodyMapping? GetMapping(int entityId)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 321 |
| `Gravity` | `PhysicsBridgeConfig` | `Vector3 Gravity` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 37 |
| `HasHit` | `RaycastHit` | `bool HasHit` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 74 |
| `IsKinematicDriven` | `PhysicsBodyMapping` | `bool IsKinematicDriven` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 115 |
| `MappingCount` | `PhysicsBridge` | `int MappingCount` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 169 |
| `MaxSubSteps` | `PhysicsBridgeConfig` | `int MaxSubSteps` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 43 |
| `Miss` | `RaycastHit` | `static RaycastHit Miss` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 91 |
| `Normal` | `RaycastHit` | `Vector3 Normal` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 80 |
| `OnCollisionEnter` | `PhysicsBridge` | `event Action<int, int, ContactPoint>? OnCollisionEnter` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 149 |
| `OnCollisionExit` | `PhysicsBridge` | `event Action<int, int>? OnCollisionExit` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 155 |
| `OnCollisionStay` | `PhysicsBridge` | `event Action<int, int, ContactPoint>? OnCollisionStay` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 152 |
| `OnTriggerEnter` | `PhysicsBridge` | `event Action<int, int, Vector3>? OnTriggerEnter` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 158 |
| `OnTriggerExit` | `PhysicsBridge` | `event Action<int, int>? OnTriggerExit` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 161 |
| `OverlapTest` | `PhysicsBridge` | `List<int> OverlapTest(Vector3 center, Vector3 halfExtents)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 479 |
| `PhysicsBridge` | `PhysicsBridge` | `PhysicsBridge(EntityComponentSystem ecs, PhysicsWorldReal? physicsWorld = null, PhysicsBridgeConfig? config = null)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 178 |
| `PhysicsWorld` | `PhysicsBridge` | `PhysicsWorldReal PhysicsWorld` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 166 |
| `Point` | `RaycastHit` | `Vector3 Point` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 77 |
| `PositionIterations` | `PhysicsBridgeConfig` | `int PositionIterations` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 49 |
| `Raycast` | `PhysicsBridge` | `RaycastHit Raycast(Vector3 origin, Vector3 direction, float maxDistance = 1000f)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 440 |
| `RaycastAll` | `PhysicsBridge` | `List<RaycastHit> RaycastAll(Vector3 origin, Vector3 direction, float maxDistance = 1000f)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 466 |
| `RegisterExistingBody` | `PhysicsBridge` | `bool RegisterExistingBody(int entityId, int bodyIndex)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 266 |
| `SetLinearVelocity` | `PhysicsBridge` | `void SetLinearVelocity(int entityId, Vector3 velocity)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 521 |
| `Step` | `PhysicsBridge` | `void Step(float deltaTime)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 402 |
| `StepImmediate` | `PhysicsBridge` | `void StepImmediate(float dt)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 426 |
| `SyncFromPhysics` | `PhysicsBridge` | `void SyncFromPhysics()` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 370 |
| `SyncStaticBodies` | `PhysicsBridgeConfig` | `bool SyncStaticBodies` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 61 |
| `SyncToPhysics` | `PhysicsBridge` | `void SyncToPhysics()` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 343 |
| `VelocityIterations` | `PhysicsBridgeConfig` | `int VelocityIterations` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 46 |
| `WakeUp` | `PhysicsBridge` | `void WakeUp(int entityId)` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 536 |
| `WasSleeping` | `PhysicsBodyMapping` | `bool WasSleeping` | `YamaEngine/Runtime/Physics/PhysicsBridge.cs` | 118 |
