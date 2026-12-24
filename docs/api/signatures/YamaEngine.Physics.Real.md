# 签名倒排索引 · `YamaEngine.Physics.Real`

> 310 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 310 |
| 不同成员名 | 218 |
| 涉及类型 | 30 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AABB` | `AABB` | `AABB(Vector3 min, Vector3 max)` | `YamaEngine/Physics/Real/Colliders.cs` | 61 |
| `AABB` | `BroadPhase` | `AABB AABB` | `YamaEngine/Physics/Real/CollisionDetection.cs` | 222 |
| `AabbTree` | `BroadPhase` | `AabbTree(List<Collider> colliders)` | `YamaEngine/Physics/Real/CollisionDetection.cs` | 118 |
| `AddCollider` | `PhysicsComponent` | `Collider AddCollider(ColliderType type, Vector3 center, Vector3 size, float radius = 0.5f, float height = 1.0f)` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 200 |
| `AddCollider` | `Rigidbody` | `void AddCollider(Collider collider)` | `YamaEngine/Physics/Real/Rigidbody.cs` | 216 |
| `AddContact` | `ContactManager` | `void AddContact(Contact contact)` | `YamaEngine/Physics/Real/ContactManager.cs` | 56 |
| `AddContact` | `EnhancedContactSolver` | `void AddContact(` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 142 |
| `AngularDamping` | `Rigidbody` | `float AngularDamping` | `YamaEngine/Physics/Real/Rigidbody.cs` | 56 |
| `AngularDamping` | `RigidbodyDescription` | `float AngularDamping` | `YamaEngine/Physics/Real/Rigidbody.cs` | 294 |
| `AngularVelocity` | `PhysicsComponent` | `Vector3 AngularVelocity` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 43 |
| `AngularVelocity` | `Rigidbody` | `Vector3 AngularVelocity` | `YamaEngine/Physics/Real/Rigidbody.cs` | 20 |
| `ApplyExplosion` | `RealPhysicsEngine` | `int ApplyExplosion(Vector3 center, float radius, float force)` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 42 |
| `ApplyForce` | `PhysicsComponent` | `void ApplyForce(Vector3 force)` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 127 |
| `ApplyForce` | `Rigidbody` | `void ApplyForce(Vector3 force)` | `YamaEngine/Physics/Real/Rigidbody.cs` | 111 |
| `ApplyForceAtPoint` | `PhysicsComponent` | `void ApplyForceAtPoint(Vector3 force, Vector3 worldPoint)` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 135 |
| `ApplyForceAtPoint` | `Rigidbody` | `void ApplyForceAtPoint(Vector3 force, Vector3 worldPoint)` | `YamaEngine/Physics/Real/Rigidbody.cs` | 128 |
| `ApplyImpulse` | `PhysicsComponent` | `void ApplyImpulse(Vector3 impulse)` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 143 |
| `ApplyImpulse` | `Rigidbody` | `void ApplyImpulse(Vector3 impulse)` | `YamaEngine/Physics/Real/Rigidbody.cs` | 141 |
| `ApplyImpulseAtPoint` | `PhysicsComponent` | `void ApplyImpulseAtPoint(Vector3 impulse, Vector3 worldPoint)` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 151 |
| `ApplyImpulseAtPoint` | `Rigidbody` | `void ApplyImpulseAtPoint(Vector3 impulse, Vector3 worldPoint)` | `YamaEngine/Physics/Real/Rigidbody.cs` | 157 |
| `ApplyRollingFriction` | `EnhancedContactSolver` | `void ApplyRollingFriction(float deltaTime)` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 269 |
| `ApplyTorque` | `Rigidbody` | `void ApplyTorque(Vector3 torque)` | `YamaEngine/Physics/Real/Rigidbody.cs` | 172 |
| `AttachToBody` | `Collider` | `void AttachToBody(Rigidbody body)` | `YamaEngine/Physics/Real/Colliders.cs` | 29 |
| `AveragePenetration` | `SolverStats` | `float AveragePenetration` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 731 |
| `Baumgarte` | `EnhancedSolverSettings` | `float Baumgarte = 0.2f` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 87 |
| `Bias` | `Contact` | `float Bias` | `YamaEngine/Physics/Real/ContactManager.cs` | 32 |
| `BiasImpulse` | `Contact` | `float BiasImpulse` | `YamaEngine/Physics/Real/ContactManager.cs` | 28 |
| `Bodies` | `RealPhysicsEngine` | `System.Collections.Generic.IReadOnlyList<Rigidbody> Bodies` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 34 |
| `Body` | `Collider` | `Rigidbody? Body` | `YamaEngine/Physics/Real/Colliders.cs` | 13 |
| `BodyA` | `Constraint` | `Rigidbody? BodyA` | `YamaEngine/Physics/Real/Constraints.cs` | 14 |
| `BodyA` | `EnhancedContact` | `Rigidbody? BodyA` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 38 |
| `BodyB` | `Constraint` | `Rigidbody? BodyB` | `YamaEngine/Physics/Real/Constraints.cs` | 16 |
| `BodyB` | `EnhancedContact` | `Rigidbody? BodyB` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 39 |
| `BodyCount` | `RealPhysicsEngine` | `int BodyCount` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 29 |
| `BoxCollider` | `BoxCollider` | `BoxCollider(ColliderDescription desc) : base(ColliderType.Box)` | `YamaEngine/Physics/Real/Colliders.cs` | 163 |
| `CalculateMassProperties` | `BoxCollider` | `override MassProperties CalculateMassProperties(float density)` | `YamaEngine/Physics/Real/Colliders.cs` | 280 |
| `CalculateMassProperties` | `CapsuleCollider` | `override MassProperties CalculateMassProperties(float density)` | `YamaEngine/Physics/Real/Colliders.cs` | 471 |
| `CalculateMassProperties` | `Collider` | `abstract MassProperties CalculateMassProperties(float density)` | `YamaEngine/Physics/Real/Colliders.cs` | 27 |
| `CalculateMassProperties` | `MeshCollider` | `override MassProperties CalculateMassProperties(float density)` | `YamaEngine/Physics/Real/Colliders.cs` | 583 |
| `CalculateMassProperties` | `SphereCollider` | `override MassProperties CalculateMassProperties(float density)` | `YamaEngine/Physics/Real/Colliders.cs` | 364 |
| `CapsuleCollider` | `CapsuleCollider` | `CapsuleCollider(ColliderDescription desc) : base(ColliderType.Capsule)` | `YamaEngine/Physics/Real/Colliders.cs` | 394 |
| `Center` | `AABB` | `Vector3 Center` | `YamaEngine/Physics/Real/Colliders.cs` | 67 |
| `Center` | `Collider` | `Vector3 Center` | `YamaEngine/Physics/Real/Colliders.cs` | 14 |
| `Center` | `ColliderDescription` | `Vector3 Center` | `YamaEngine/Physics/Real/Colliders.cs` | 121 |
| `CenterOfMass` | `MassProperties` | `Vector3 CenterOfMass` | `YamaEngine/Physics/Real/Colliders.cs` | 153 |
| `Clear` | `ContactManager` | `void Clear()` | `YamaEngine/Physics/Real/ContactManager.cs` | 406 |
| `ClearContacts` | `EnhancedContactSolver` | `void ClearContacts()` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 303 |
| `Collider` | `BroadPhase` | `Collider? Collider` | `YamaEngine/Physics/Real/CollisionDetection.cs` | 223 |
| `Collider` | `Collider` | `Collider(ColliderType type)` | `YamaEngine/Physics/Real/Colliders.cs` | 20 |
| `Collider` | `RaycastHit` | `Collider Collider` | `YamaEngine/Physics/Real/Colliders.cs` | 99 |
| `ColliderA` | `EnhancedContact` | `Collider? ColliderA` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 40 |
| `ColliderB` | `EnhancedContact` | `Collider? ColliderB` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 41 |
| `ColliderCount` | `RealPhysicsEngine` | `int ColliderCount` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 30 |
| `ColliderHeight` | `PhysicsComponent` | `float ColliderHeight` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 33 |
| `ColliderRadius` | `PhysicsComponent` | `float ColliderRadius` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 32 |
| `ColliderSize` | `PhysicsComponent` | `Vector3 ColliderSize` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 31 |
| `Colliders` | `PhysicsComponent` | `IReadOnlyList<Collider> Colliders` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 41 |
| `Colliders` | `Rigidbody` | `List<Collider> Colliders` | `YamaEngine/Physics/Real/Rigidbody.cs` | 68 |
| `CollisionLayer` | `PhysicsComponent` | `int CollisionLayer` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 26 |
| `CollisionLayer` | `Rigidbody` | `int CollisionLayer` | `YamaEngine/Physics/Real/Rigidbody.cs` | 64 |
| `CollisionLayer` | `RigidbodyDescription` | `int CollisionLayer` | `YamaEngine/Physics/Real/Rigidbody.cs` | 297 |
| `CollisionMask` | `PhysicsComponent` | `int CollisionMask` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 27 |
| `CollisionMask` | `Rigidbody` | `int CollisionMask` | `YamaEngine/Physics/Real/Rigidbody.cs` | 65 |
| `CollisionMask` | `RigidbodyDescription` | `int CollisionMask` | `YamaEngine/Physics/Real/Rigidbody.cs` | 298 |
| `Concrete` | `PhysicsMaterial` | `static PhysicsMaterial Concrete` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 474 |
| `Constraint` | `Constraint` | `Constraint(Rigidbody? bodyA, Rigidbody? bodyB)` | `YamaEngine/Physics/Real/Constraints.cs` | 18 |
| `ConstraintCount` | `RealPhysicsEngine` | `int ConstraintCount` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 31 |
| `ContactCount` | `ContactManager` | `int ContactCount` | `YamaEngine/Physics/Real/ContactManager.cs` | 51 |
| `ContactCount` | `SolverStats` | `int ContactCount` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 726 |
| `ContactErp` | `PhysicsSettings` | `float ContactErp` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 422 |
| `ContactSlop` | `PhysicsSettings` | `float ContactSlop` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 423 |
| `Contacts` | `ContactManager` | `IReadOnlyList<Contact> Contacts` | `YamaEngine/Physics/Real/ContactManager.cs` | 50 |
| `Contacts` | `EnhancedContactSolver` | `IReadOnlyList<EnhancedContact> Contacts` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 132 |
| `Contacts` | `RealPhysicsEngine` | `System.Collections.Generic.IReadOnlyList<Contact> Contacts` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 80 |
| `Contains` | `AABB` | `bool Contains(Vector3 point)` | `YamaEngine/Physics/Real/Colliders.cs` | 71 |
| `CreateCollider` | `RealPhysicsEngine` | `Collider CreateCollider(ColliderDescription desc, Rigidbody? body = null)` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 112 |
| `CreateHingeConstraint` | `RealPhysicsEngine` | `HingeConstraint CreateHingeConstraint(Rigidbody bodyA, Rigidbody bodyB, Vector3 anchorA, Vector3 anchorB, Vector3 axis)` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 143 |
| `CreateRigidbody` | `RealPhysicsEngine` | `Rigidbody CreateRigidbody(RigidbodyDescription desc)` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 99 |
| `CreateSpringConstraint` | `RealPhysicsEngine` | `SpringConstraint CreateSpringConstraint(Rigidbody bodyA, Rigidbody bodyB, Vector3 anchorA, Vector3 anchorB, float stiffness, float damping)` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 153 |
| `DefaultDensity` | `PhysicsSettings` | `float DefaultDensity` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 426 |
| `DefaultFriction` | `PhysicsSettings` | `float DefaultFriction` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 427 |
| `DefaultRestitution` | `PhysicsSettings` | `float DefaultRestitution` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 428 |
| `DetachFromBody` | `Collider` | `void DetachFromBody()` | `YamaEngine/Physics/Real/Colliders.cs` | 34 |
| `Dispose` | `PhysicsComponent` | `void Dispose()` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 237 |
| `Dispose` | `RealPhysicsEngine` | `void Dispose()` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 406 |
| `Distance` | `RaycastHit` | `float Distance` | `YamaEngine/Physics/Real/Colliders.cs` | 102 |
| `DynamicFriction` | `EnhancedContact` | `float DynamicFriction` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 47 |
| `DynamicFriction` | `PhysicsMaterial` | `float DynamicFriction` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 438 |
| `EffectiveMassNormal` | `Contact` | `float EffectiveMassNormal` | `YamaEngine/Physics/Real/ContactManager.cs` | 30 |
| `EffectiveMassNormal` | `EnhancedContact` | `float EffectiveMassNormal` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 54 |
| `EffectiveMassTangent` | `Contact` | `float EffectiveMassTangent` | `YamaEngine/Physics/Real/ContactManager.cs` | 31 |
| `EffectiveMassTangent` | `EnhancedContact` | `Vector2 EffectiveMassTangent` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 55 |
| `EnableAdaptiveSubsteps` | `RealPhysicsEngine` | `bool EnableAdaptiveSubsteps` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 69 |
| `EnableCollision` | `Rigidbody` | `bool EnableCollision` | `YamaEngine/Physics/Real/Rigidbody.cs` | 63 |
| `EnableCollision` | `RigidbodyDescription` | `bool EnableCollision` | `YamaEngine/Physics/Real/Rigidbody.cs` | 296 |
| `EnableContactPersistence` | `EnhancedSolverSettings` | `bool EnableContactPersistence = true` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 108 |
| `EnableGravity` | `PhysicsComponent` | `bool EnableGravity` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 24 |
| `EnableRollingFriction` | `EnhancedSolverSettings` | `bool EnableRollingFriction = true` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 105 |
| `EnableSleep` | `PhysicsSettings` | `bool EnableSleep` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 424 |
| `Enabled` | `Constraint` | `bool Enabled` | `YamaEngine/Physics/Real/Constraints.cs` | 12 |
| `EnhancedContactSolver` | `EnhancedContactSolver` | `EnhancedContactSolver(EnhancedSolverSettings? settings = null)` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 134 |
| `Extents` | `AABB` | `Vector3 Extents` | `YamaEngine/Physics/Real/Colliders.cs` | 68 |
| `ExternalForce` | `Rigidbody` | `Vector3 ExternalForce` | `YamaEngine/Physics/Real/Rigidbody.cs` | 50 |
| `ExternalTorque` | `Rigidbody` | `Vector3 ExternalTorque` | `YamaEngine/Physics/Real/Rigidbody.cs` | 51 |
| `FindPotentialCollisions` | `BroadPhase` | `List<(Collider, Collider)> FindPotentialCollisions(List<Collider> colliders)` | `YamaEngine/Physics/Real/CollisionDetection.cs` | 62 |
| `Force` | `Rigidbody` | `Vector3 Force` | `YamaEngine/Physics/Real/Rigidbody.cs` | 48 |
| `FrictionCombine` | `PhysicsMaterial` | `float FrictionCombine` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 440 |
| `GenerateContacts` | `NarrowPhase` | `List<Contact> GenerateContacts(Collider colliderA, Collider colliderB)` | `YamaEngine/Physics/Real/CollisionDetection.cs` | 237 |
| `GetBoundingBox` | `BoxCollider` | `override AABB GetBoundingBox()` | `YamaEngine/Physics/Real/Colliders.cs` | 173 |
| `GetBoundingBox` | `CapsuleCollider` | `override AABB GetBoundingBox()` | `YamaEngine/Physics/Real/Colliders.cs` | 403 |
| `GetBoundingBox` | `Collider` | `abstract AABB GetBoundingBox()` | `YamaEngine/Physics/Real/Colliders.cs` | 25 |
| `GetBoundingBox` | `MeshCollider` | `override AABB GetBoundingBox()` | `YamaEngine/Physics/Real/Colliders.cs` | 516 |
| `GetBoundingBox` | `SphereCollider` | `override AABB GetBoundingBox()` | `YamaEngine/Physics/Real/Colliders.cs` | 320 |
| `GetDefaultDensity` | `RealPhysicsEngineExtensions` | `static float GetDefaultDensity(this RealPhysicsEngine engine)` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 270 |
| `GetStats` | `EnhancedContactSolver` | `SolverStats GetStats()` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 705 |
| `GetVelocityAtPoint` | `Rigidbody` | `Vector3 GetVelocityAtPoint(Vector3 worldPoint)` | `YamaEngine/Physics/Real/Rigidbody.cs` | 204 |
| `GetWorldTransform` | `Collider` | `Matrix4x4 GetWorldTransform()` | `YamaEngine/Physics/Real/Colliders.cs` | 42 |
| `Gravity` | `PhysicsSettings` | `Vector3 Gravity` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 420 |
| `Gravity` | `RealPhysicsEngine` | `Vector3 Gravity` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 28 |
| `HasRollingFriction` | `EnhancedContact` | `bool HasRollingFriction` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 72 |
| `Height` | `BroadPhase` | `int Height` | `YamaEngine/Physics/Real/CollisionDetection.cs` | 226 |
| `Height` | `CapsuleCollider` | `float Height` | `YamaEngine/Physics/Real/Colliders.cs` | 392 |
| `Height` | `ColliderDescription` | `float Height` | `YamaEngine/Physics/Real/Colliders.cs` | 130 |
| `HingeConstraint` | `HingeConstraint` | `HingeConstraint(Rigidbody? bodyA, Rigidbody? bodyB, Vector3 anchorA, Vector3 anchorB, Vector3 axis)` | `YamaEngine/Physics/Real/Constraints.cs` | 37 |
| `Ice` | `PhysicsMaterial` | `static PhysicsMaterial Ice` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 458 |
| `ImpulseDistributionPasses` | `EnhancedSolverSettings` | `int ImpulseDistributionPasses = 1` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 114 |
| `Indices` | `ColliderDescription` | `int[]? Indices` | `YamaEngine/Physics/Real/Colliders.cs` | 132 |
| `Indices` | `MeshCollider` | `int[] Indices` | `YamaEngine/Physics/Real/Colliders.cs` | 503 |
| `InertiaTensor` | `MassProperties` | `Matrix4x4 InertiaTensor` | `YamaEngine/Physics/Real/Colliders.cs` | 152 |
| `InertiaTensor` | `RigidbodyDescription` | `Matrix4x4? InertiaTensor` | `YamaEngine/Physics/Real/Rigidbody.cs` | 292 |
| `Initialize` | `PhysicsComponent` | `void Initialize(RealPhysicsEngine engine)` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 49 |
| `Integrate` | `QuaternionHelper` | `static Quaternion Integrate(Quaternion q, Vector3 angularVelocity, float deltaTime)` | `YamaEngine/Physics/Real/Rigidbody.cs` | 309 |
| `Intersects` | `AABB` | `bool Intersects(AABB other)` | `YamaEngine/Physics/Real/Colliders.cs` | 78 |
| `InverseInertiaTensor` | `Rigidbody` | `Matrix4x4 InverseInertiaTensor` | `YamaEngine/Physics/Real/Rigidbody.cs` | 45 |
| `InverseMass` | `Rigidbody` | `float InverseMass` | `YamaEngine/Physics/Real/Rigidbody.cs` | 41 |
| `IsInitialized` | `PhysicsComponent` | `bool IsInitialized` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 37 |
| `IsKinematic` | `Rigidbody` | `bool IsKinematic` | `YamaEngine/Physics/Real/Rigidbody.cs` | 81 |
| `IsLeaf` | `BroadPhase` | `bool IsLeaf` | `YamaEngine/Physics/Real/CollisionDetection.cs` | 227 |
| `IsSleeping` | `PhysicsComponent` | `bool IsSleeping` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 44 |
| `IsSleeping` | `Rigidbody` | `bool IsSleeping` | `YamaEngine/Physics/Real/Rigidbody.cs` | 59 |
| `IsStatic` | `Rigidbody` | `bool IsStatic` | `YamaEngine/Physics/Real/Rigidbody.cs` | 80 |
| `IsTrigger` | `Collider` | `bool IsTrigger` | `YamaEngine/Physics/Real/Colliders.cs` | 17 |
| `IsTrigger` | `ColliderDescription` | `bool IsTrigger` | `YamaEngine/Physics/Real/Colliders.cs` | 124 |
| `IsTrigger` | `PhysicsComponent` | `bool IsTrigger` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 34 |
| `Iterate` | `Solver` | `void Iterate(List<Constraint> constraints, float deltaTime, int iterations)` | `YamaEngine/Physics/Real/Constraints.cs` | 205 |
| `Iterations` | `EnhancedSolverSettings` | `int Iterations = 10` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 81 |
| `LastStepFrictionImpulse` | `ContactManager` | `float LastStepFrictionImpulse = 0f` | `YamaEngine/Physics/Real/ContactManager.cs` | 46 |
| `LastStepNormalImpulse` | `ContactManager` | `float LastStepNormalImpulse = 0f` | `YamaEngine/Physics/Real/ContactManager.cs` | 48 |
| `LastSubsteps` | `RealPhysicsEngine` | `int LastSubsteps` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 63 |
| `Left` | `BroadPhase` | `Node? Left` | `YamaEngine/Physics/Real/CollisionDetection.cs` | 224 |
| `LinearDamping` | `Rigidbody` | `float LinearDamping` | `YamaEngine/Physics/Real/Rigidbody.cs` | 55 |
| `LinearDamping` | `RigidbodyDescription` | `float LinearDamping` | `YamaEngine/Physics/Real/Rigidbody.cs` | 293 |
| `MainColliderType` | `PhysicsComponent` | `ColliderType MainColliderType` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 30 |
| `Mass` | `MassProperties` | `float Mass` | `YamaEngine/Physics/Real/Colliders.cs` | 151 |
| `Mass` | `PhysicsComponent` | `float Mass` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 22 |
| `Mass` | `Rigidbody` | `float Mass` | `YamaEngine/Physics/Real/Rigidbody.cs` | 31 |
| `Mass` | `RigidbodyDescription` | `float Mass` | `YamaEngine/Physics/Real/Rigidbody.cs` | 291 |
| `Material` | `Collider` | `PhysicsMaterial? Material` | `YamaEngine/Physics/Real/Colliders.cs` | 18 |
| `Material` | `ColliderDescription` | `PhysicsMaterial? Material` | `YamaEngine/Physics/Real/Colliders.cs` | 125 |
| `Material` | `PhysicsComponent` | `PhysicsMaterial? Material` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 25 |
| `Material` | `Rigidbody` | `PhysicsMaterial? Material` | `YamaEngine/Physics/Real/Rigidbody.cs` | 54 |
| `Material` | `RigidbodyDescription` | `PhysicsMaterial? Material` | `YamaEngine/Physics/Real/Rigidbody.cs` | 295 |
| `Max` | `AABB` | `Vector3 Max` | `YamaEngine/Physics/Real/Colliders.cs` | 59 |
| `MaxImpactSpeed` | `EnhancedContactSolver` | `float MaxImpactSpeed` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 129 |
| `MaxImpactSpeed` | `SolverStats` | `float MaxImpactSpeed` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 729 |
| `MaxPersistedFrames` | `EnhancedSolverSettings` | `int MaxPersistedFrames = 60` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 111 |
| `MaxSubsteps` | `RealPhysicsEngine` | `int MaxSubsteps` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 71 |
| `MeshCollider` | `MeshCollider` | `MeshCollider(ColliderDescription desc) : base(ColliderType.Mesh)` | `YamaEngine/Physics/Real/Colliders.cs` | 505 |
| `Metal` | `PhysicsMaterial` | `static PhysicsMaterial Metal` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 466 |
| `Min` | `AABB` | `Vector3 Min` | `YamaEngine/Physics/Real/Colliders.cs` | 58 |
| `MinBodyExtent` | `RealPhysicsEngine` | `float MinBodyExtent` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 73 |
| `Name` | `PhysicsComponent` | `string Name` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 10 |
| `Name` | `PhysicsMaterial` | `string Name` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 436 |
| `Name` | `Rigidbody` | `string Name` | `YamaEngine/Physics/Real/Rigidbody.cs` | 13 |
| `Name` | `RigidbodyDescription` | `string? Name` | `YamaEngine/Physics/Real/Rigidbody.cs` | 286 |
| `NewContactCount` | `SolverStats` | `int NewContactCount` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 728 |
| `Normal` | `EnhancedContact` | `Vector3 Normal` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 36 |
| `Normal` | `RaycastHit` | `Vector3 Normal` | `YamaEngine/Physics/Real/Colliders.cs` | 101 |
| `NormalImpulse` | `Contact` | `Vector3 NormalImpulse` | `YamaEngine/Physics/Real/ContactManager.cs` | 25 |
| `NormalImpulse` | `EnhancedContact` | `float NormalImpulse` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 52 |
| `Normalize` | `QuaternionHelper` | `static Quaternion Normalize(Quaternion q)` | `YamaEngine/Physics/Real/Rigidbody.cs` | 331 |
| `Orientation` | `Rigidbody` | `Quaternion Orientation` | `YamaEngine/Physics/Real/Rigidbody.cs` | 18 |
| `Orientation` | `RigidbodyDescription` | `Quaternion Orientation` | `YamaEngine/Physics/Real/Rigidbody.cs` | 289 |
| `PenetrationDepth` | `EnhancedContact` | `float PenetrationDepth` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 37 |
| `PersistentContactCount` | `SolverStats` | `int PersistentContactCount` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 727 |
| `PersistentContacts` | `EnhancedContactSolver` | `int PersistentContacts` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 128 |
| `Point` | `EnhancedContact` | `Vector3 Point` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 35 |
| `Point` | `RaycastHit` | `Vector3 Point` | `YamaEngine/Physics/Real/Colliders.cs` | 100 |
| `PointA` | `EnhancedContact` | `Vector3 PointA` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 42 |
| `PointB` | `EnhancedContact` | `Vector3 PointB` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 43 |
| `Position` | `Rigidbody` | `Vector3 Position` | `YamaEngine/Physics/Real/Rigidbody.cs` | 17 |
| `Position` | `RigidbodyDescription` | `Vector3 Position` | `YamaEngine/Physics/Real/Rigidbody.cs` | 288 |
| `PositionBias` | `EnhancedContact` | `float PositionBias` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 56 |
| `PositionCorrectionPercent` | `EnhancedSolverSettings` | `float PositionCorrectionPercent = 0.4f` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 93 |
| `PositionIterations` | `EnhancedSolverSettings` | `int PositionIterations = 10` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 84 |
| `PreSolve` | `Solver` | `void PreSolve(List<Constraint> constraints, float deltaTime)` | `YamaEngine/Physics/Real/Constraints.cs` | 191 |
| `PredictedPosition` | `Rigidbody` | `Vector3 PredictedPosition` | `YamaEngine/Physics/Real/Rigidbody.cs` | 26 |
| `PredictedRotation` | `Rigidbody` | `Quaternion PredictedRotation` | `YamaEngine/Physics/Real/Rigidbody.cs` | 27 |
| `Query` | `BroadPhase` | `List<Collider> Query(AABB query)` | `YamaEngine/Physics/Real/CollisionDetection.cs` | 197 |
| `Radius` | `CapsuleCollider` | `float Radius` | `YamaEngine/Physics/Real/Colliders.cs` | 391 |
| `Radius` | `ColliderDescription` | `float Radius` | `YamaEngine/Physics/Real/Colliders.cs` | 129 |
| `Radius` | `SphereCollider` | `float Radius` | `YamaEngine/Physics/Real/Colliders.cs` | 310 |
| `Raycast` | `BoxCollider` | `override RaycastHit? Raycast(Vector3 origin, Vector3 direction, float maxDistance)` | `YamaEngine/Physics/Real/Colliders.cs` | 202 |
| `Raycast` | `CapsuleCollider` | `override RaycastHit? Raycast(Vector3 origin, Vector3 direction, float maxDistance)` | `YamaEngine/Physics/Real/Colliders.cs` | 420 |
| `Raycast` | `Collider` | `abstract RaycastHit? Raycast(Vector3 origin, Vector3 direction, float maxDistance)` | `YamaEngine/Physics/Real/Colliders.cs` | 26 |
| `Raycast` | `MeshCollider` | `override RaycastHit? Raycast(Vector3 origin, Vector3 direction, float maxDistance)` | `YamaEngine/Physics/Real/Colliders.cs` | 539 |
| `Raycast` | `RealPhysicsEngine` | `RaycastHit? Raycast(Vector3 origin, Vector3 direction, float maxDistance = float.MaxValue)` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 385 |
| `Raycast` | `SphereCollider` | `override RaycastHit? Raycast(Vector3 origin, Vector3 direction, float maxDistance)` | `YamaEngine/Physics/Real/Colliders.cs` | 333 |
| `RaycastHit` | `RaycastHit` | `RaycastHit(Collider collider, Vector3 point, Vector3 normal, float distance, Rigidbody? rigidbody = null)` | `YamaEngine/Physics/Real/Colliders.cs` | 105 |
| `RealPhysicsEngine` | `RealPhysicsEngine` | `RealPhysicsEngine(PhysicsSettings settings)` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 82 |
| `RegisterBodyExtent` | `RealPhysicsEngine` | `void RegisterBodyExtent(Rigidbody body, float minExtent)` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 161 |
| `RemoveCollider` | `PhysicsComponent` | `void RemoveCollider(Collider collider)` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 225 |
| `RemoveCollider` | `Rigidbody` | `void RemoveCollider(Collider collider)` | `YamaEngine/Physics/Real/Rigidbody.cs` | 228 |
| `Restitution` | `EnhancedContact` | `float Restitution` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 48 |
| `Restitution` | `PhysicsMaterial` | `float Restitution` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 439 |
| `RestitutionCombine` | `PhysicsMaterial` | `float RestitutionCombine` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 441 |
| `RestitutionThreshold` | `EnhancedSolverSettings` | `float RestitutionThreshold = 1.0f` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 96 |
| `Right` | `BroadPhase` | `Node? Right` | `YamaEngine/Physics/Real/CollisionDetection.cs` | 225 |
| `Rigidbody` | `PhysicsComponent` | `Rigidbody? Rigidbody` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 40 |
| `Rigidbody` | `RaycastHit` | `Rigidbody? Rigidbody` | `YamaEngine/Physics/Real/Colliders.cs` | 103 |
| `Rigidbody` | `Rigidbody` | `Rigidbody(RigidbodyDescription desc)` | `YamaEngine/Physics/Real/Rigidbody.cs` | 83 |
| `RollingFriction` | `EnhancedContact` | `float RollingFriction` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 49 |
| `Rotation` | `Collider` | `Quaternion Rotation` | `YamaEngine/Physics/Real/Colliders.cs` | 15 |
| `Rotation` | `ColliderDescription` | `Quaternion Rotation` | `YamaEngine/Physics/Real/Colliders.cs` | 122 |
| `Rubber` | `PhysicsMaterial` | `static PhysicsMaterial Rubber` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 470 |
| `Scale` | `Collider` | `Vector3 Scale` | `YamaEngine/Physics/Real/Colliders.cs` | 16 |
| `Scale` | `ColliderDescription` | `Vector3 Scale` | `YamaEngine/Physics/Real/Colliders.cs` | 123 |
| `Scale` | `Rigidbody` | `Vector3 Scale` | `YamaEngine/Physics/Real/Rigidbody.cs` | 23 |
| `SetAngularVelocity` | `PhysicsComponent` | `void SetAngularVelocity(Vector3 angularVelocity)` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 171 |
| `SetColliders` | `BroadPhase` | `void SetColliders(List<Collider> colliders)` | `YamaEngine/Physics/Real/CollisionDetection.cs` | 43 |
| `SetDamping` | `SpringConstraint` | `void SetDamping(float damping)` | `YamaEngine/Physics/Real/Constraints.cs` | 110 |
| `SetRestLength` | `SpringConstraint` | `void SetRestLength(float length)` | `YamaEngine/Physics/Real/Constraints.cs` | 115 |
| `SetStatic` | `PhysicsComponent` | `void SetStatic()` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 191 |
| `SetStatic` | `Rigidbody` | `void SetStatic()` | `YamaEngine/Physics/Real/Rigidbody.cs` | 192 |
| `SetStiffness` | `SpringConstraint` | `void SetStiffness(float stiffness)` | `YamaEngine/Physics/Real/Constraints.cs` | 105 |
| `SetVelocity` | `PhysicsComponent` | `void SetVelocity(Vector3 velocity)` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 159 |
| `Size` | `AABB` | `Vector3 Size` | `YamaEngine/Physics/Real/Colliders.cs` | 69 |
| `Size` | `BoxCollider` | `Vector3 Size` | `YamaEngine/Physics/Real/Colliders.cs` | 161 |
| `Size` | `ColliderDescription` | `Vector3 Size` | `YamaEngine/Physics/Real/Colliders.cs` | 128 |
| `SleepThreshold` | `PhysicsSettings` | `float SleepThreshold` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 425 |
| `SleepTime` | `Rigidbody` | `float SleepTime` | `YamaEngine/Physics/Real/Rigidbody.cs` | 60 |
| `Slop` | `EnhancedSolverSettings` | `float Slop = 0.005f` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 90 |
| `Solve` | `Constraint` | `abstract void Solve(float deltaTime)` | `YamaEngine/Physics/Real/Constraints.cs` | 25 |
| `Solve` | `HingeConstraint` | `override void Solve(float deltaTime)` | `YamaEngine/Physics/Real/Constraints.cs` | 45 |
| `Solve` | `SpringConstraint` | `override void Solve(float deltaTime)` | `YamaEngine/Physics/Real/Constraints.cs` | 120 |
| `SolveContacts` | `ContactManager` | `void SolveContacts(float deltaTime)` | `YamaEngine/Physics/Real/ContactManager.cs` | 131 |
| `SolvePositionConstraints` | `EnhancedContactSolver` | `void SolvePositionConstraints()` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 254 |
| `SolveVelocityConstraints` | `EnhancedContactSolver` | `void SolveVelocityConstraints(float deltaTime)` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 233 |
| `Solver` | `Solver` | `Solver(PhysicsSettings settings)` | `YamaEngine/Physics/Real/Constraints.cs` | 181 |
| `SolverIterations` | `PhysicsSettings` | `int SolverIterations` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 421 |
| `SphereCollider` | `SphereCollider` | `SphereCollider(ColliderDescription desc) : base(ColliderType.Sphere)` | `YamaEngine/Physics/Real/Colliders.cs` | 312 |
| `SpringConstraint` | `SpringConstraint` | `SpringConstraint(Rigidbody? bodyA, Rigidbody? bodyB, Vector3 anchorA, Vector3 anchorB, float stiffness, float damping)` | `YamaEngine/Physics/Real/Constraints.cs` | 95 |
| `StackStabilizationFactor` | `EnhancedSolverSettings` | `float StackStabilizationFactor = 0.15f` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 102 |
| `StaticFriction` | `EnhancedContact` | `float StaticFriction` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 46 |
| `StaticFriction` | `PhysicsMaterial` | `float StaticFriction` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 437 |
| `StaticFrictionThreshold` | `EnhancedSolverSettings` | `float StaticFrictionThreshold = 0.5f` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 99 |
| `Step` | `RealPhysicsEngine` | `void Step(float deltaTime)` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 200 |
| `StorePersistentContacts` | `EnhancedContactSolver` | `void StorePersistentContacts()` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 288 |
| `SubstepHysteresisBand` | `RealPhysicsEngine` | `int SubstepHysteresisBand` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 77 |
| `SubstepSafetyFactor` | `RealPhysicsEngine` | `float SubstepSafetyFactor` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 75 |
| `SyncFromSceneObject` | `PhysicsComponent` | `void SyncFromSceneObject(SceneObject obj)` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 110 |
| `SyncToSceneObject` | `PhysicsComponent` | `void SyncToSceneObject(SceneObject obj)` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 98 |
| `Tangent1` | `EnhancedContact` | `Vector3 Tangent1` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 59 |
| `Tangent2` | `EnhancedContact` | `Vector3 Tangent2` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 60 |
| `TangentImpulse` | `Contact` | `Vector3 TangentImpulse` | `YamaEngine/Physics/Real/ContactManager.cs` | 29 |
| `ToMatrix` | `QuaternionHelper` | `static Matrix4x4 ToMatrix(Quaternion q)` | `YamaEngine/Physics/Real/Rigidbody.cs` | 350 |
| `ToString` | `SolverStats` | `override string ToString()` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 733 |
| `Torque` | `Rigidbody` | `Vector3 Torque` | `YamaEngine/Physics/Real/Rigidbody.cs` | 49 |
| `TotalContacts` | `EnhancedContactSolver` | `int TotalContacts` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 127 |
| `TotalImpactEnergy` | `EnhancedContactSolver` | `float TotalImpactEnergy` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 130 |
| `TotalImpactEnergy` | `SolverStats` | `float TotalImpactEnergy` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 730 |
| `Type` | `Collider` | `ColliderType Type` | `YamaEngine/Physics/Real/Colliders.cs` | 12 |
| `Type` | `ColliderDescription` | `ColliderType Type` | `YamaEngine/Physics/Real/Colliders.cs` | 120 |
| `Type` | `PhysicsComponent` | `RigidbodyType Type` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 23 |
| `Type` | `Rigidbody` | `RigidbodyType Type` | `YamaEngine/Physics/Real/Rigidbody.cs` | 14 |
| `Type` | `RigidbodyDescription` | `RigidbodyType Type` | `YamaEngine/Physics/Real/Rigidbody.cs` | 287 |
| `Union` | `AABB` | `static AABB Union(AABB a, AABB b)` | `YamaEngine/Physics/Real/Colliders.cs` | 85 |
| `Update` | `PhysicsComponent` | `void Update(float deltaTime, SceneObject owner)` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 258 |
| `UpdateColliderBounds` | `BroadPhase` | `void UpdateColliderBounds()` | `YamaEngine/Physics/Real/CollisionDetection.cs` | 34 |
| `Velocity` | `PhysicsComponent` | `Vector3 Velocity` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 42 |
| `Velocity` | `Rigidbody` | `Vector3 Velocity` | `YamaEngine/Physics/Real/Rigidbody.cs` | 19 |
| `Velocity` | `RigidbodyDescription` | `Vector3 Velocity` | `YamaEngine/Physics/Real/Rigidbody.cs` | 290 |
| `Vertices` | `ColliderDescription` | `Vector3[]? Vertices` | `YamaEngine/Physics/Real/Colliders.cs` | 131 |
| `Vertices` | `MeshCollider` | `Vector3[] Vertices` | `YamaEngine/Physics/Real/Colliders.cs` | 502 |
| `WakeUp` | `PhysicsComponent` | `void WakeUp()` | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 183 |
| `WakeUp` | `Rigidbody` | `void WakeUp()` | `YamaEngine/Physics/Real/Rigidbody.cs` | 183 |
| `WarmStart` | `ContactManager` | `void WarmStart(int iterations)` | `YamaEngine/Physics/Real/ContactManager.cs` | 89 |
| `WarmStart` | `EnhancedContactSolver` | `void WarmStart()` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 212 |
| `WarmStartIteration` | `Contact` | `int WarmStartIteration` | `YamaEngine/Physics/Real/ContactManager.cs` | 33 |
| `WithComponent` | `Vector3MathExtensions` | `static Vector3 WithComponent(this Vector3 v, int index, float value)` | `YamaEngine/Physics/Real/CollisionDetection.cs` | 14 |
| `Wood` | `PhysicsMaterial` | `static PhysicsMaterial Wood` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 462 |
| `WorldTransform` | `Rigidbody` | `Matrix4x4 WorldTransform` | `YamaEngine/Physics/Real/Rigidbody.cs` | 71 |
| `static` | `PhysicsMaterial` | `static (float friction, float restitution) Combine(PhysicsMaterial materialA, PhysicsMaterial materialB)` | `YamaEngine/Physics/Real/RealPhysicsEngine.cs` | 446 |
| `世界空间` | `Contact` | `Vector3 Point;           // 接触点（世界空间）` | `YamaEngine/Physics/Real/ContactManager.cs` | 12 |
| `从A指向B` | `Contact` | `Vector3 Normal;          // 接触法线（从A指向B）` | `YamaEngine/Physics/Real/ContactManager.cs` | 13 |
| `刚体A` | `Contact` | `Rigidbody? BodyA;        // 刚体A` | `YamaEngine/Physics/Real/ContactManager.cs` | 15 |
| `刚体B` | `Contact` | `Rigidbody? BodyB;        // 刚体B` | `YamaEngine/Physics/Real/ContactManager.cs` | 16 |
| `双切线冲量` | `EnhancedContact` | `Vector2 TangentImpulse;   // 双切线冲量 (t1, t2)` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 53 |
| `局部空间` | `Contact` | `Vector3 PointA;          // 刚体A上的接触点（局部空间）` | `YamaEngine/Physics/Real/ContactManager.cs` | 19 |
| `局部空间` | `Contact` | `Vector3 PointB;          // 刚体B上的接触点（局部空间）` | `YamaEngine/Physics/Real/ContactManager.cs` | 20 |
| `已持续的帧数` | `EnhancedContact` | `int PersistedFrames;      // 已持续的帧数` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 69 |
| `弹性` | `Contact` | `float Restitution;       // 恢复系数（弹性）` | `YamaEngine/Physics/Real/ContactManager.cs` | 22 |
| `接触特征码` | `EnhancedContact` | `ulong FeatureId;          // 接触特征码 (用于跨帧匹配)` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 68 |
| `摩擦系数` | `Contact` | `float Friction;          // 摩擦系数` | `YamaEngine/Physics/Real/ContactManager.cs` | 21 |
| `新生成的接触` | `EnhancedContact` | `bool IsNewContact;        // 是否为本次 Step 新生成的接触` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 65 |
| `碰撞体A` | `Contact` | `Collider? ColliderA;     // 碰撞体A` | `YamaEngine/Physics/Real/ContactManager.cs` | 17 |
| `碰撞体B` | `Contact` | `Collider? ColliderB;     // 碰撞体B` | `YamaEngine/Physics/Real/ContactManager.cs` | 18 |
| `碰撞动能` | `EnhancedContact` | `float ImpactEnergy;       // 碰撞动能 (用于变形/声效)` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 64 |
| `碰撞瞬间法向相对速度` | `EnhancedContact` | `float ImpactSpeed;        // 碰撞瞬间法向相对速度` | `YamaEngine/Physics/Real/EnhancedContactSolver.cs` | 63 |
| `穿透深度` | `Contact` | `float PenetrationDepth;   // 穿透深度` | `YamaEngine/Physics/Real/ContactManager.cs` | 14 |
