# 签名倒排索引 · `YamaEngine.Physics`

> 5761 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 5761 |
| 不同成员名 | 3243 |
| 涉及类型 | 505 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `0` | `NativeBodyCreationSettings` | `float GravityFactor;          // 1.0 = full gravity, 0.0 = no gravity` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 122 |
| `0` | `PhysicsMatrix3x3` | `float M00, M01, M02; // Column 0` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 490 |
| `0` | `RigidColliderProxy` | `float InverseMass;       // 0=静态` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 79 |
| `0表示完全打滑` | `Wheel` | `float WheelSkidInfo;         // 0~1，1表示完全抓地，0表示完全打滑` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 52 |
| `1` | `BroadphaseSystem` | `int BodyId;           // 叶子节点存的body索引，内部节点为-1` | `YamaEngine/Physics/BroadphaseSystem.cs` | 443 |
| `1` | `Engine` | `float Throttle;              // 油门 0~1` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 74 |
| `1` | `Engine` | `float BrakeInput;            // 刹车 0~1` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 75 |
| `1` | `NativeBodyCreationSettings` | `byte IsSensor;                // 1 = trigger/sensor body` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 126 |
| `1` | `NativePhysicsSettings` | `byte DeterministicSimulation; // 1 = deterministic, 0 = not` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 101 |
| `1` | `PhysicsMatrix3x3` | `float M10, M11, M12; // Column 1` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 491 |
| `1` | `RopeSegment` | `float Stiffness;     // 0~1` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 43 |
| `1` | `SweepResult` | `float HitFraction;    // 0-1` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 802 |
| `1` | `VehiclePhysicsSystem` | `float SteeringInput;     // -1(左) ~ 1(右)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 146 |
| `1` | `VehiclePhysicsSystem` | `float ThrottleInput;     // 0 ~ 1` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 147 |
| `1` | `VehiclePhysicsSystem` | `float BrakeInput;        // 0 ~ 1` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 148 |
| `1` | `VehiclePhysicsSystem` | `float HandbrakeInput;    // 0 ~ 1` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 149 |
| `1` | `VortexConfig` | `float RotationDirection; // 旋转方向: 1=逆时针, -1=顺时针` | `YamaEngine/Physics/WindFieldSystem.cs` | 279 |
| `1为正常` | `BodySlot` | `float GravityScale;       // 重力缩放，1为正常` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 153 |
| `1表示未分配` | `BodySlot` | `int IslandId;             // 所属岛屿编号，-1表示未分配` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 142 |
| `2` | `PhysicsMatrix3x3` | `float M20, M21, M22; // Column 2` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 492 |
| `A` | `ClothConstraint` | `int A` | `YamaEngine/Physics/UnityClothSystem.cs` | 64 |
| `A` | `ClothSpring` | `int A` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 84 |
| `A` | `NativeContactManifold` | `NativeVec3 AverageNormal;      // Points from B to A` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 152 |
| `AABB` | `AABB` | `AABB(Vector3 min, Vector3 max)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 54 |
| `AABB` | `DynamicTreeNode` | `AABBShape AABB` | `YamaEngine/Physics/BroadphaseReal.cs` | 29 |
| `AABBCenter` | `ShapeQuery` | `static Vector3 AABBCenter(Vector3 min, Vector3 max)` | `YamaEngine/Physics/ShapeDatabase.cs` | 780 |
| `AABBColor` | `DebugDrawConfig` | `Vector4 AABBColor = DebugColors.Lime` | `YamaEngine/Physics/PhysicsDebugger.cs` | 220 |
| `AABBDirty` | `BodySlot` | `bool AABBDirty` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 152 |
| `AABBHalfExtents` | `MeshShape` | `Vector3 AABBHalfExtents` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1483 |
| `AABBHalfExtents` | `WindAffectedBody` | `Vector3 AABBHalfExtents` | `YamaEngine/Physics/WindFieldSystem.cs` | 295 |
| `AABBIntersect` | `ShapeQuery` | `static bool AABBIntersect(Vector3 minA, Vector3 maxA, Vector3 minB, Vector3 maxB,` | `YamaEngine/Physics/ShapeDatabase.cs` | 749 |
| `AABBMax` | `BodyDebugData` | `Vector3 AABBMax` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2212 |
| `AABBMax` | `BodySlot` | `Vector3 AABBMax` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 151 |
| `AABBMax` | `IslandDebugData` | `Vector3 AABBMax` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2264 |
| `AABBMaxA` | `BroadphasePairDebugData` | `Vector3 AABBMaxA` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2289 |
| `AABBMaxB` | `BroadphasePairDebugData` | `Vector3 AABBMaxB` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2291 |
| `AABBMin` | `BodyDebugData` | `Vector3 AABBMin` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2211 |
| `AABBMin` | `IslandDebugData` | `Vector3 AABBMin` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2263 |
| `AABBMinA` | `BroadphasePairDebugData` | `Vector3 AABBMinA` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2288 |
| `AABBMinB` | `BroadphasePairDebugData` | `Vector3 AABBMinB` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2290 |
| `AABBOverlap` | `ShapeQuery` | `static bool AABBOverlap(Vector3 minA, Vector3 maxA, Vector3 minB, Vector3 maxB)` | `YamaEngine/Physics/ShapeDatabase.cs` | 741 |
| `AABBShape` | `AABBShape` | `AABBShape(PhysicsVector3 min, PhysicsVector3 max)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1489 |
| `AABBSurfaceArea` | `ShapeQuery` | `static float AABBSurfaceArea(Vector3 min, Vector3 max)` | `YamaEngine/Physics/ShapeDatabase.cs` | 766 |
| `AABBUnion` | `ShapeQuery` | `static void AABBUnion(Vector3 minA, Vector3 maxA, Vector3 minB, Vector3 maxB,` | `YamaEngine/Physics/ShapeDatabase.cs` | 758 |
| `AABBVolume` | `ShapeQuery` | `static float AABBVolume(Vector3 min, Vector3 max)` | `YamaEngine/Physics/ShapeDatabase.cs` | 773 |
| `AABB_AABB_Test` | `CollisionUtils` | `static bool AABB_AABB_Test(AABB a, AABB b, out ContactPoint cp)` | `YamaEngine/Physics/PhysicsSystem.cs` | 114 |
| `AICharacterController` | `AICharacterController` | `AICharacterController(CharacterControllerSystem controller)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2230 |
| `AabbMargin` | `PhysicsPipeline` | `float AabbMargin = 0.05f` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1349 |
| `AabbMax` | `PipelineStats` | `ReadOnlySpan<Vector3> AabbMax` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1542 |
| `AabbMax` | `UpdateAabbJob` | `Vector3[] AabbMax = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 426 |
| `AabbMin` | `PipelineStats` | `ReadOnlySpan<Vector3> AabbMin` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1541 |
| `AabbMin` | `UpdateAabbJob` | `Vector3[] AabbMin = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 425 |
| `AabbSweep` | `SweepTester` | `static SweepResult AabbSweep(` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 847 |
| `Abs` | `PhysicsVector3` | `static PhysicsVector3 Abs(PhysicsVector3 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 165 |
| `Abs` | `PhysicsVector3` | `PhysicsVector3 Abs()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 169 |
| `AbsorbBoundary` | `FluidSimulationSystem` | `bool AbsorbBoundary` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 108 |
| `Acceleration` | `CharacterSettings` | `float Acceleration = 40.0f` | `YamaEngine/Physics/CharacterController.cs` | 65 |
| `Acceleration` | `SPHFluidParticle` | `Vector3 Acceleration` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 53 |
| `Acceleration` | `UnityCharacterSettings` | `float Acceleration = 40f` | `YamaEngine/Physics/UnityCharacterController.cs` | 57 |
| `AccumulateStress` | `DestructionSystem` | `void AccumulateStress(int bodyId, float impulse)` | `YamaEngine/Physics/DestructionSystem.cs` | 310 |
| `AccumulatedForce` | `ClothPBDParticle` | `Vector3 AccumulatedForce` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 37 |
| `Acid` | `FluidProperties` | `static FluidProperties Acid` | `YamaEngine/Physics/BuoyancySystem.cs` | 156 |
| `ActionCharacter` | `CharacterPresets` | `static CharacterConfig ActionCharacter` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1729 |
| `Activate` | `UnityJoint` | `void Activate()` | `YamaEngine/Physics/UnityJointSystem.cs` | 141 |
| `ActivateBody` | `PhysicsWorld` | `void ActivateBody(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 401 |
| `ActivateGroup` | `RagdollController` | `void ActivateGroup(string group, PhysicsVector3 initialVelocity)` | `YamaEngine/Physics/RagdollSystem.cs` | 657 |
| `ActiveBodyCount` | `BuoyancySystem` | `int ActiveBodyCount` | `YamaEngine/Physics/BuoyancySystem.cs` | 421 |
| `ActiveBodyCount` | `DebugStatsSnapshot` | `int ActiveBodyCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 308 |
| `ActiveBodyCount` | `FrameStats` | `int ActiveBodyCount` | `YamaEngine/Physics/PhysicsProfiler.cs` | 119 |
| `ActiveBodyCount` | `PhysicsSceneInstance` | `int ActiveBodyCount` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 133 |
| `ActiveBodyCount` | `PhysicsWorld` | `int ActiveBodyCount` | `YamaEngine/Physics/PhysicsWorld.cs` | 85 |
| `ActiveBodyCount` | `PhysicsWorldReal` | `int ActiveBodyCount` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 150 |
| `ActiveBodyCount` | `SerializedStats` | `int ActiveBodyCount` | `YamaEngine/Physics/PhysicsSerialization.cs` | 334 |
| `ActiveChunkCount` | `ChunkState` | `int ActiveChunkCount` | `YamaEngine/Physics/DestructibleSystem.cs` | 587 |
| `ActiveConstraintCount` | `ClothSimulationSystem` | `int ActiveConstraintCount` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 110 |
| `ActiveContactCount` | `CollisionEventSystem` | `int ActiveContactCount` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 262 |
| `ActiveContactCount` | `PersistentContactManager` | `int ActiveContactCount` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 121 |
| `ActiveCount` | `ParticleData` | `int ActiveCount` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 280 |
| `ActiveCount` | `ParticlePhysicsSystem` | `int ActiveCount` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 537 |
| `ActiveCount` | `RagdollManager` | `int ActiveCount` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1816 |
| `ActiveIslandCount` | `PhysicsWorldStats` | `int ActiveIslandCount` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 315 |
| `ActiveSourceCount` | `MagnetismSystem` | `int ActiveSourceCount` | `YamaEngine/Physics/MagnetismSystem.cs` | 245 |
| `ActiveWorkers` | `JobStats` | `int ActiveWorkers` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 74 |
| `ActiveZoneCount` | `WindFieldSystem` | `int ActiveZoneCount` | `YamaEngine/Physics/WindFieldSystem.cs` | 375 |
| `Actor` | `RaycastHit` | `IntPtr Actor` | `YamaEngine/Physics/PhysXIntegration.cs` | 143 |
| `ActualMotion` | `CharacterMoveResult` | `PhysicsVector3 ActualMotion` | `YamaEngine/Physics/CharacterControllerReal.cs` | 93 |
| `AdaptiveSubstep` | `ContinuousCollisionDetector` | `void AdaptiveSubstep(float dt, float maxSpeed, float minBodyRadius,` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 726 |
| `Add` | `ForceRegistry` | `void Add(BodyHandle body, IForceGenerator generator)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 669 |
| `Add` | `ShapeContainer` | `void Add(ShapeInstance instance)` | `YamaEngine/Physics/ShapeDatabase.cs` | 918 |
| `Add` | `ShapeContainer` | `void Add(ShapeId shapeId, Vector3? offset = null, Quaternion? rotation = null,` | `YamaEngine/Physics/ShapeDatabase.cs` | 924 |
| `AddBody` | `PhysicsWorld` | `uint AddBody(ShapeHandle shape, Vector3 position, Quaternion rotation,` | `YamaEngine/Physics/PhysicsWorld.cs` | 247 |
| `AddBody` | `PhysicsWorldReal` | `int AddBody(RigidBody body)` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 195 |
| `AddBox` | `CompoundBuilder` | `CompoundBuilder AddBox(Vector3 halfExtents, Vector3 offset, Quaternion? rotation = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 704 |
| `AddBoxCollider` | `PhysicsScene` | `object AddBoxCollider(params object[] __args)` | `YamaEngine/EngineSubsystemScaffold.cs` | 207 |
| `AddBoxWind` | `WindFieldSystem` | `WindZone AddBoxWind(Vector3 center, Vector3 size, Vector3 direction, float strength,` | `YamaEngine/Physics/WindFieldSystem.cs` | 432 |
| `AddCapsule` | `CompoundBuilder` | `CompoundBuilder AddCapsule(float radius, float height, Vector3 offset, Quaternion? rotation = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 709 |
| `AddChild` | `ChildShape` | `void AddChild(ICollisionShape shape, Vector3 offset, Quaternion? rotation = null)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1644 |
| `AddChild` | `CompositeShape` | `void AddChild(Shape shape, PhysicsTransform localTransform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2490 |
| `AddChild` | `CompoundBuilder` | `CompoundBuilder AddChild(ICollisionShape shape, Vector3 offset, Quaternion? rotation = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 688 |
| `AddCollider` | `UnityClothSimulator` | `void AddCollider(ClothCollider collider)` | `YamaEngine/Physics/UnityClothSystem.cs` | 352 |
| `AddCollisionConstraint` | `PBDSolver` | `void AddCollisionConstraint(int a, int b, float sumRadius, float stiffness = 1f)` | `YamaEngine/Physics/PBDSolver.cs` | 547 |
| `AddConstraint` | `ClothSimulationSystem` | `void AddConstraint(int a, int b, float stiffness, ClothPBDConstraintType type, float tearThreshold = float.MaxValue)` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 133 |
| `AddConstraint` | `PBDSolver` | `void AddConstraint(IPBDConstraint constraint)` | `YamaEngine/Physics/PBDSolver.cs` | 435 |
| `AddConstraint` | `ParticleConstraintSystem` | `void AddConstraint(int a, int b, float restLength, float stiffness = 1f, float damping = 0.1f)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1423 |
| `AddConstraint` | `PhysicsWorldReal` | `void AddConstraint(Constraint constraint)` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 249 |
| `AddContact` | `PersistentContactManager` | `void AddContact(uint bodyA, uint bodyB, bool isSensor)` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 126 |
| `AddDependency` | `JobGraph` | `void AddDependency(string dependent, string dependsOn)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1235 |
| `AddDipole` | `MagnetismSystem` | `MagneticSource AddDipole(Vector3 position, Vector3 moment, float strength, float range = 20f)` | `YamaEngine/Physics/MagnetismSystem.cs` | 293 |
| `AddDirectionalWind` | `WindFieldSystem` | `WindZone AddDirectionalWind(Vector3 direction, float strength, float turbulence = 0.2f)` | `YamaEngine/Physics/WindFieldSystem.cs` | 395 |
| `AddDistanceConstraint` | `PBDSolver` | `DistancePBDConstraint AddDistanceConstraint(int a, int b, float restLength, float stiffness = 1f)` | `YamaEngine/Physics/PBDSolver.cs` | 539 |
| `AddDistanceConstraint` | `PhysicsWorldStats` | `int AddDistanceConstraint(BodyHandle a, BodyHandle b, float distance)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 982 |
| `AddDynamicBody` | `PhysicsWorld` | `uint AddDynamicBody(ShapeHandle shape, Vector3 position, float mass,` | `YamaEngine/Physics/PhysicsWorld.cs` | 223 |
| `AddElectromagnet` | `MagnetismSystem` | `MagneticSource AddElectromagnet(Vector3 position, float current, int coils, float range = 15f)` | `YamaEngine/Physics/MagnetismSystem.cs` | 330 |
| `AddEmitter` | `ParticlePhysicsSystem` | `ParticleEmitter AddEmitter(ParticleEmitterConfig config)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 567 |
| `AddExplosionForce` | `RigidbodyComponent` | `void AddExplosionForce(float explosionForce, Vector3 explosionPosition,` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 331 |
| `AddFan` | `WindFieldSystem` | `WindZone AddFan(Vector3 position, Vector3 direction, float range, float angle,` | `YamaEngine/Physics/WindFieldSystem.cs` | 475 |
| `AddField` | `VelocityApplicationMode` | `void AddField(IPhysicsField field)` | `YamaEngine/Physics/PhysicsField.cs` | 962 |
| `AddForce` | `PhysXWorld` | `void AddForce(IntPtr actor, Vector3 force, PhysXForceMode mode = PhysXForceMode.Force)` | `YamaEngine/Physics/PhysXIntegration.cs` | 414 |
| `AddForce` | `PhysicsWorld` | `void AddForce(uint bodyId, Vector3 force, bool activate = true)` | `YamaEngine/Physics/PhysicsWorld.cs` | 380 |
| `AddForce` | `RigidbodyComponent` | `void AddForce(Vector3 force)` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 281 |
| `AddForceAtPosition` | `RigidbodyComponent` | `void AddForceAtPosition(Vector3 force, Vector3 position)` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 295 |
| `AddForceField` | `PhysicsWorldReal` | `void AddForceField(IForceField field)` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 267 |
| `AddHingeConstraint` | `PhysicsWorldStats` | `int AddHingeConstraint(BodyHandle a, BodyHandle b, Vector3 worldAnchor, Vector3 axis)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1002 |
| `AddImpulse` | `PhysicsWorld` | `void AddImpulse(uint bodyId, Vector3 impulse, bool activate = true)` | `YamaEngine/Physics/PhysicsWorld.cs` | 382 |
| `AddImpulse` | `RigidbodyComponent` | `void AddImpulse(Vector3 impulse)` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 310 |
| `AddImpulseAtPosition` | `PhysicsWorld` | `void AddImpulseAtPosition(uint bodyId, Vector3 impulse, Vector3 worldPos, bool activate = true)` | `YamaEngine/Physics/PhysicsWorld.cs` | 384 |
| `AddImpulseAtPosition` | `RigidbodyComponent` | `void AddImpulseAtPosition(Vector3 impulse, Vector3 position)` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 317 |
| `AddJoint` | `JacobianSolver` | `void AddJoint(PhysicsJoint joint)` | `YamaEngine/Physics/ConstraintSystem.cs` | 1199 |
| `AddKinematicBody` | `PhysicsWorld` | `uint AddKinematicBody(ShapeHandle shape, Vector3 position, Quaternion? rotation = null,` | `YamaEngine/Physics/PhysicsWorld.cs` | 240 |
| `AddNode` | `JobGraph` | `JobNode AddNode(string key, IPhysicsJob job)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1225 |
| `AddNode` | `RopeSimulationSystem` | `int AddNode(Vector3 position, float mass = 0.1f, float radius = 0.02f)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 97 |
| `AddOcean` | `BuoyancySystem` | `WaterBody AddOcean(FluidType fluidType, float baseLevel)` | `YamaEngine/Physics/BuoyancySystem.cs` | 449 |
| `AddOrUpdate` | `BroadphaseSystem` | `void AddOrUpdate(int bodyId, AABB box)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 889 |
| `AddParticle` | `FluidSimulationSystem` | `int AddParticle(Vector3 position, Vector3 velocity, SPHFluidType SPHFluidType = SPHFluidType.Water)` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 193 |
| `AddParticle` | `ParticlePhysicsSystem` | `int AddParticle(Vector3 position, Vector3 velocity, float mass, float lifetime,` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 602 |
| `AddParticle` | `SoftBodySystem` | `int AddParticle(Vector3 position, float mass, float radius = 0.05f, bool pinned = false)` | `YamaEngine/Physics/SoftBodySystem.cs` | 107 |
| `AddParticleCloud` | `FluidSimulationSystem` | `void AddParticleCloud(Vector3 center, Vector3 size, int count, SPHFluidType type = SPHFluidType.Water)` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 214 |
| `AddPersistentLine` | `PhysicsDebugger` | `void AddPersistentLine(Vector3 a, Vector3 b, Vector4 color, float lifetime,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 955 |
| `AddPersistentPoint` | `PhysicsDebugger` | `void AddPersistentPoint(Vector3 pos, Vector4 color, float lifetime, float size = 0f,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 975 |
| `AddPersistentText` | `PhysicsDebugger` | `void AddPersistentText(Vector3 pos, string text, Vector4 color, float lifetime,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 993 |
| `AddPoint` | `NarrowphaseContactManifold` | `void AddPoint(Vector3 p, Vector3 n, float pen)` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 51 |
| `AddPointCharge` | `MagnetismSystem` | `MagneticSource AddPointCharge(Vector3 position, float strength, MagneticPole pole, float range = 20f)` | `YamaEngine/Physics/MagnetismSystem.cs` | 275 |
| `AddPointConstraint` | `PhysicsWorldStats` | `int AddPointConstraint(BodyHandle a, BodyHandle b, Vector3 worldAnchor)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 962 |
| `AddPulseWind` | `WindFieldSystem` | `WindZone AddPulseWind(Vector3 center, float radius, Vector3 direction,` | `YamaEngine/Physics/WindFieldSystem.cs` | 495 |
| `AddRigidBody` | `PhysicsScene` | `object AddRigidBody(params object[] __args)` | `YamaEngine/EngineSubsystemScaffold.cs` | 206 |
| `AddRigidCollider` | `SoftBodyPhysicsSystem` | `void AddRigidCollider(RigidColliderProxy collider)` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 150 |
| `AddSegment` | `RopeSimulationSystem` | `void AddSegment(int a, int b, float stiffness = 1f, float maxLengthFactor = 1.1f)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 112 |
| `AddSphere` | `CompoundBuilder` | `CompoundBuilder AddSphere(float radius, Vector3 offset, Quaternion? rotation = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 699 |
| `AddSphericalWind` | `WindFieldSystem` | `WindZone AddSphericalWind(Vector3 center, float radius, Vector3 direction, float strength,` | `YamaEngine/Physics/WindFieldSystem.cs` | 412 |
| `AddSpring` | `SoftBodyPhysicsSystem` | `void AddSpring(int a, int b, float stiffness, float damping, SoftBodySpringType type)` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 136 |
| `AddSpring` | `SoftBodySystem` | `void AddSpring(int a, int b, float stiffness, float damping, SpringType type = SpringType.Structural)` | `YamaEngine/Physics/SoftBodySystem.cs` | 125 |
| `AddSpringWithRestLength` | `SoftBodySystem` | `void AddSpringWithRestLength(int a, int b, float restLength,` | `YamaEngine/Physics/SoftBodySystem.cs` | 132 |
| `AddStaticBody` | `PhysicsWorld` | `uint AddStaticBody(ShapeHandle shape, Vector3 position, Quaternion? rotation = null,` | `YamaEngine/Physics/PhysicsWorld.cs` | 232 |
| `AddToGroup` | `ParticleGroupManager` | `bool AddToGroup(int groupId, int particleIndex)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1357 |
| `AddTorque` | `PhysXWorld` | `void AddTorque(IntPtr actor, Vector3 torque, PhysXForceMode mode = PhysXForceMode.Force)` | `YamaEngine/Physics/PhysXIntegration.cs` | 415 |
| `AddTorque` | `PhysicsWorld` | `void AddTorque(uint bodyId, Vector3 torque, bool activate = true)` | `YamaEngine/Physics/PhysicsWorld.cs` | 386 |
| `AddTorque` | `RigidbodyComponent` | `void AddTorque(Vector3 torque)` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 288 |
| `AddTriangle` | `ClothSimulationSystem` | `void AddTriangle(int a, int b, int c)` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 141 |
| `AddTriangle` | `EPAMesh` | `int AddTriangle(int a, int b, int c)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1237 |
| `AddTriangle` | `SoftBodyPhysicsSystem` | `void AddTriangle(int v0, int v1, int v2)` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 144 |
| `AddUniformField` | `MagnetismSystem` | `MagneticSource AddUniformField(Vector3 direction, float strength, Vector3 regionCenter, Vector3 regionSize)` | `YamaEngine/Physics/MagnetismSystem.cs` | 312 |
| `AddVegetation` | `VegetationWindSystem` | `void AddVegetation(Vector3 position, float stiffness, float phaseOffset, float maxBend)` | `YamaEngine/Physics/WindFieldSystem.cs` | 960 |
| `AddVertex` | `EPAMesh` | `void AddVertex(PhysicsVector3 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1235 |
| `AddVertex` | `GJKSimplex` | `void AddVertex(PhysicsVector3 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 812 |
| `AddVertex` | `NarrowphaseSystem` | `void AddVertex(Vector3 v)` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 638 |
| `AddVolumeConstraint` | `PBDSolver` | `void AddVolumeConstraint(int i0, int i1, int i2, int i3, float restVolume, float stiffness = 1f)` | `YamaEngine/Physics/PBDSolver.cs` | 553 |
| `AddVolumeConstraint` | `SoftBodySystem` | `void AddVolumeConstraint(int p0, int p1, int p2, int p3, float stiffness = 1f)` | `YamaEngine/Physics/SoftBodySystem.cs` | 140 |
| `AddVortex` | `WindFieldSystem` | `WindZone AddVortex(Vector3 center, float radius, float strength, float height,` | `YamaEngine/Physics/WindFieldSystem.cs` | 451 |
| `AddWaterBody` | `BuoyancySystem` | `WaterBody AddWaterBody(FluidType fluidType, Vector3 center, Vector3 halfExtents, float baseLevel)` | `YamaEngine/Physics/BuoyancySystem.cs` | 433 |
| `AddWave` | `WaveGenerator` | `void AddWave(Wave wave)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1167 |
| `AddWheel` | `VehiclePhysicsSystem` | `void AddWheel(Vector3 localPos, float radius, bool isFront, bool isDriven, bool isBrake)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 174 |
| `AddWheel` | `WheeledVehicleComponent` | `WheelComponent AddWheel(Vector3 localAnchor, bool steerable, bool braked)` | `YamaEngine/Physics/VehiclePhysics.cs` | 1116 |
| `AddZone` | `CharacterZoneManager` | `void AddZone(ZoneEffect zone)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2120 |
| `AdjacentEdgeAB` | `EPATriangle` | `int AdjacentEdgeAB` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1222 |
| `AdjacentEdgeBC` | `EPATriangle` | `int AdjacentEdgeBC` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1223 |
| `AdjacentEdgeCA` | `EPATriangle` | `int AdjacentEdgeCA` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1224 |
| `Aero` | `WheeledVehicleComponent` | `VehicleAerodynamics Aero` | `YamaEngine/Physics/VehiclePhysics.cs` | 914 |
| `AfterStep` | `StackStabilizer` | `void AfterStep(PhysicsWorld world, float dt)` | `YamaEngine/Physics/Innovations/StackStabilizer.cs` | 33 |
| `Age` | `ChunkState` | `float Age` | `YamaEngine/Physics/DestructibleSystem.cs` | 572 |
| `AirAcceleration` | `CharacterConfig` | `float AirAcceleration` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 116 |
| `AirControl` | `UnityCharacterSettings` | `float AirControl = 0.3f` | `YamaEngine/Physics/UnityCharacterController.cs` | 66 |
| `AirControlFactor` | `CharacterConfig` | `float AirControlFactor` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 134 |
| `AirDensity` | `ParticleSystemConfig` | `float AirDensity` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 85 |
| `AirDensity` | `VehicleAerodynamics` | `float AirDensity = 1.225f` | `YamaEngine/Physics/VehiclePhysics.cs` | 758 |
| `Algorithm` | `CollisionQueryOutput` | `CollisionAlgorithmType Algorithm` | `YamaEngine/Physics/CollisionDispatcher.cs` | 101 |
| `All` | `PhysicsLayers` | `const ushort All = 0xFFFF` | `YamaEngine/Physics/PhysicsLayers.cs` | 25 |
| `All` | `PhysicsMaterialPresets` | `static IReadOnlyList<PhysicsMaterial> All` | `YamaEngine/Physics/PhysicsMaterial.cs` | 499 |
| `AllSleepingCandidate` | `ConstraintData` | `bool AllSleepingCandidate = true;  // 全员低速则整岛睡眠` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 166 |
| `AllSleepingCandidate` | `PhysicsIsland` | `bool AllSleepingCandidate = true` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 234 |
| `Allocate` | `ParticleData` | `int Allocate()` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 247 |
| `AllowCollision` | `SceneCollisionFilter` | `void AllowCollision(PhysicsSceneHandle a, PhysicsSceneHandle b)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 216 |
| `AllowSleeping` | `NativeBodyCreationSettings` | `byte AllowSleeping` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 127 |
| `AllowedPenetration` | `CollisionQueryInput` | `float AllowedPenetration` | `YamaEngine/Physics/CollisionDispatcher.cs` | 85 |
| `Aluminum` | `MagneticMaterials` | `static MagneticBody Aluminum` | `YamaEngine/Physics/MagnetismSystem.cs` | 911 |
| `Analyze` | `HotspotAnalyzer` | `List<HotspotInfo> Analyze(int topN = 10)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 843 |
| `Anchor` | `UnityConfigurableJoint` | `Vector3 Anchor` | `YamaEngine/Physics/UnityJointSystem.cs` | 350 |
| `Anchor` | `UnityHingeJoint` | `Vector3 Anchor` | `YamaEngine/Physics/UnityJointSystem.cs` | 193 |
| `AnchorA` | `ConstraintDebugData` | `Vector3 AnchorA` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2249 |
| `AnchorA` | `PhysicsConstraintInfo` | `Vector3 AnchorA` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2337 |
| `AnchorA` | `SerializedConstraint` | `Vector3 AnchorA` | `YamaEngine/Physics/PhysicsSerialization.cs` | 319 |
| `AnchorA` | `UnitySpringJoint` | `Vector3 AnchorA` | `YamaEngine/Physics/UnityJointSystem.cs` | 277 |
| `AnchorAWorld` | `ConstraintSolver` | `Vector3 AnchorAWorld` | `YamaEngine/Physics/ConstraintSolver.cs` | 49 |
| `AnchorB` | `ConstraintData` | `Vector3 AnchorB` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 175 |
| `AnchorB` | `ConstraintDebugData` | `Vector3 AnchorB` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2250 |
| `AnchorB` | `PhysicsConstraintInfo` | `Vector3 AnchorB` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2338 |
| `AnchorB` | `PhysicsIsland` | `Vector3 AnchorB` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 213 |
| `AnchorB` | `SerializedConstraint` | `Vector3 AnchorB` | `YamaEngine/Physics/PhysicsSerialization.cs` | 320 |
| `AnchorB` | `UnitySpringJoint` | `Vector3 AnchorB` | `YamaEngine/Physics/UnityJointSystem.cs` | 280 |
| `AnchorBWorld` | `ConstraintSolver` | `Vector3 AnchorBWorld` | `YamaEngine/Physics/ConstraintSolver.cs` | 50 |
| `AnchorOffsetParent` | `RagdollBoneConfig` | `PhysicsVector3 AnchorOffsetParent` | `YamaEngine/Physics/RagdollSystem.cs` | 72 |
| `AnchorOffsetSelf` | `RagdollBoneConfig` | `PhysicsVector3 AnchorOffsetSelf` | `YamaEngine/Physics/RagdollSystem.cs` | 69 |
| `AngVelA` | `ContactConstraint` | `Vector3 AngVelA` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 345 |
| `AngVelB` | `ContactConstraint` | `Vector3 AngVelB` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 346 |
| `Angle` | `HingeConstraint` | `float Angle` | `YamaEngine/Physics/Constraints.cs` | 218 |
| `Angle` | `PhysicsVector3` | `static float Angle(PhysicsVector3 from, PhysicsVector3 to)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 212 |
| `AngularDamping` | `BodyDesc` | `float AngularDamping` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1201 |
| `AngularDamping` | `BodySlot` | `float AngularDamping` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 139 |
| `AngularDamping` | `Dof6SpringConstraint` | `float AngularDamping = 0` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1122 |
| `AngularDamping` | `EnhancedPhysicsBody` | `float AngularDamping = 0.01f` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 54 |
| `AngularDamping` | `IntegrateIslandJob` | `float AngularDamping` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 163 |
| `AngularDamping` | `IntegrateVelocityJob` | `float AngularDamping` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 473 |
| `AngularDamping` | `NativeBodyCreationSettings` | `float AngularDamping` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 119 |
| `AngularDamping` | `PhysicsBodyInfo` | `float AngularDamping = 0.25f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2259 |
| `AngularDamping` | `PhysicsPipeline` | `float AngularDamping = 0.05f` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1345 |
| `AngularDamping` | `RagdollBone` | `float AngularDamping = 0.15f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 175 |
| `AngularDamping` | `RagdollConfig` | `float AngularDamping = 0.15f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 520 |
| `AngularDamping` | `RigidBody` | `float AngularDamping` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 104 |
| `AngularDamping` | `RigidBodyConfig` | `BodyType Type; public float Mass, LinearDamping, AngularDamping` | `YamaEngine/Physics/PhysicsSystem.cs` | 19 |
| `AngularDamping` | `SelectedBodyInfo` | `float AngularDamping` | `YamaEngine/Physics/PhysicsDebugger.cs` | 356 |
| `AngularDamping` | `SerializedBody` | `float AngularDamping = 0.25f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 295 |
| `AngularDrag` | `RigidbodyComponent` | `float AngularDrag` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 151 |
| `AngularDrag` | `ShipConfig` | `float AngularDrag = 0.5f` | `YamaEngine/Physics/BuoyancySystem.cs` | 1034 |
| `AngularDrive` | `UnityConfigurableJoint` | `JointDrive AngularDrive` | `YamaEngine/Physics/UnityJointSystem.cs` | 398 |
| `AngularLimitMax` | `UnityConfigurableJoint` | `Vector3 AngularLimitMax` | `YamaEngine/Physics/UnityJointSystem.cs` | 380 |
| `AngularLimitMin` | `UnityConfigurableJoint` | `Vector3 AngularLimitMin` | `YamaEngine/Physics/UnityJointSystem.cs` | 377 |
| `AngularLowerLimitX` | `Dof6SpringConstraint` | `float AngularLowerLimitX = -MathF.PI, AngularLowerLimitY = -MathF.PI, AngularLowerLimitZ = -MathF.PI` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1126 |
| `AngularSleepThreshold` | `PhysicsPipeline` | `float AngularSleepThreshold = 0.1f` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1347 |
| `AngularSleepThreshold` | `RagdollConfig` | `float AngularSleepThreshold = 0.2f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 494 |
| `AngularSleepThreshold` | `SleepManager` | `float AngularSleepThreshold = 0.1f;      // rad/s` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1686 |
| `AngularSleepThreshold` | `SleepSettings` | `float AngularSleepThreshold` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 765 |
| `AngularStiffnessX` | `Dof6SpringConstraint` | `float AngularStiffnessX = 1, AngularStiffnessY = 1, AngularStiffnessZ = 1` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1120 |
| `AngularThreshold` | `SleepCheckJob` | `float AngularThreshold = 0.1f` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 555 |
| `AngularUpperLimitX` | `Dof6SpringConstraint` | `float AngularUpperLimitX = MathF.PI, AngularUpperLimitY = MathF.PI, AngularUpperLimitZ = MathF.PI` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1127 |
| `AngularVelocities` | `IntegrateIslandJob` | `Vector3[] AngularVelocities` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 157 |
| `AngularVelocities` | `IntegratePositionJob` | `Vector3[] AngularVelocities = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 507 |
| `AngularVelocities` | `IntegrateVelocityJob` | `Vector3[] AngularVelocities = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 465 |
| `AngularVelocities` | `PipelineStats` | `ReadOnlySpan<Vector3> AngularVelocities` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1540 |
| `AngularVelocities` | `RagdollSnapshot` | `Vector3[] AngularVelocities` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 2045 |
| `AngularVelocities` | `SleepCheckJob` | `Vector3[] AngularVelocities = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 550 |
| `AngularVelocity` | `BodyDebugData` | `Vector3 AngularVelocity` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2199 |
| `AngularVelocity` | `BodyDesc` | `Vector3 AngularVelocity` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1197 |
| `AngularVelocity` | `BodySlot` | `Vector3 AngularVelocity` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 131 |
| `AngularVelocity` | `EnhancedPhysicsBody` | `Vector3 AngularVelocity` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 43 |
| `AngularVelocity` | `NativeBodyCreationSettings` | `NativeVec3 AngularVelocity` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 115 |
| `AngularVelocity` | `PhysicsBodyInfo` | `Vector3 AngularVelocity` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2251 |
| `AngularVelocity` | `RagdollBone` | `Vector3 AngularVelocity` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 152 |
| `AngularVelocity` | `RigidBody` | `PhysicsVector3 AngularVelocity` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 42 |
| `AngularVelocity` | `RigidColliderProxy` | `Vector3 AngularVelocity` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 81 |
| `AngularVelocity` | `RigidbodyComponent` | `Vector3 AngularVelocity` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 141 |
| `AngularVelocity` | `SelectedBodyInfo` | `Vector3 AngularVelocity` | `YamaEngine/Physics/PhysicsDebugger.cs` | 340 |
| `AngularVelocity` | `SerializedBody` | `Vector3 AngularVelocity` | `YamaEngine/Physics/PhysicsSerialization.cs` | 279 |
| `AngularVelocity` | `ShipPhysics` | `Vector3 AngularVelocity` | `YamaEngine/Physics/BuoyancySystem.cs` | 1074 |
| `AngularVelocity` | `WheelComponent` | `float AngularVelocity` | `YamaEngine/Physics/VehiclePhysics.cs` | 276 |
| `AngularVelocity` | `WheeledVehicleComponent` | `Vector3 AngularVelocity` | `YamaEngine/Physics/VehiclePhysics.cs` | 939 |
| `AngularVelocityColor` | `DebugDrawConfig` | `Vector4 AngularVelocityColor = DebugColors.Cyan` | `YamaEngine/Physics/PhysicsDebugger.cs` | 231 |
| `AngularVelocityDeltaA` | `ContactConstraint` | `Vector3[] AngularVelocityDeltaA = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 358 |
| `AngularVelocityDeltaB` | `ContactConstraint` | `Vector3[] AngularVelocityDeltaB = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 359 |
| `AngularVelocityScale` | `DebugDrawConfig` | `float AngularVelocityScale = 0.1f` | `YamaEngine/Physics/PhysicsDebugger.cs` | 260 |
| `AngularXMotion` | `UnityConfigurableJoint` | `ConfigurableJointMotion AngularXMotion` | `YamaEngine/Physics/UnityJointSystem.cs` | 362 |
| `AngularYMotion` | `UnityConfigurableJoint` | `ConfigurableJointMotion AngularYMotion` | `YamaEngine/Physics/UnityJointSystem.cs` | 365 |
| `AngularZMotion` | `UnityConfigurableJoint` | `ConfigurableJointMotion AngularZMotion` | `YamaEngine/Physics/UnityJointSystem.cs` | 368 |
| `AnimBlendWeight` | `RagdollBone` | `float AnimBlendWeight` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 192 |
| `AnimTargetRotation` | `RagdollBone` | `Quaternion AnimTargetRotation = Quaternion.Identity` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 191 |
| `AnimationSpeed` | `CausticsApproximator` | `float AnimationSpeed` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 229 |
| `Apply` | `BrakeSystem` | `void Apply(WheelComponent wheel, float slipRatio, float dt, bool isRear)` | `YamaEngine/Physics/VehiclePhysics.cs` | 714 |
| `ApplyAngularImpulse` | `PhysicsWorldStats` | `void ApplyAngularImpulse(BodyHandle handle, Vector3 angularImpulse)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1095 |
| `ApplyAngularImpulse` | `RigidBody` | `void ApplyAngularImpulse(PhysicsVector3 impulse)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 223 |
| `ApplyAngularImpulse` | `RigidBodyDynamics` | `static void ApplyAngularImpulse(ref Vector3 angularVel, Vector3 angularImpulse,` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 289 |
| `ApplyCentralForce` | `RigidBody` | `void ApplyCentralForce(PhysicsVector3 force)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 207 |
| `ApplyCentralImpulse` | `RigidBody` | `void ApplyCentralImpulse(PhysicsVector3 impulse)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 231 |
| `ApplyCollisionResponse` | `RigidBody` | `void ApplyCollisionResponse(ContactManifold manifold)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 242 |
| `ApplyConfig` | `PhysicsSceneInstance` | `void ApplyConfig(in PhysicsSceneConfig config)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 180 |
| `ApplyDamage` | `ChunkState` | `void ApplyDamage(EntityComponentSystem ecs, int entityId, Vector3 worldPoint, float impulse)` | `YamaEngine/Physics/DestructibleSystem.cs` | 652 |
| `ApplyDamage` | `RagdollWoundExtensions` | `static void ApplyDamage(this RagdollPhysicsSystem ragdoll, RagdollWound wound)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1998 |
| `ApplyDamping` | `RigidBodyDynamics` | `static void ApplyDamping(ref Vector3 linearVel, ref Vector3 angularVel,` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 248 |
| `ApplyDiff` | `PhysicsSerializer` | `void ApplyDiff(PhysicsSceneData target, SceneDiff diff)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2166 |
| `ApplyESP` | `BrakeSystem` | `void ApplyESP(float yawRate, float targetYawRate, SteeringSystem steering)` | `YamaEngine/Physics/VehiclePhysics.cs` | 745 |
| `ApplyExplosion` | `ParticlePhysicsSystem` | `void ApplyExplosion(Vector3 center, float radius, float force, float damageRadius = 0f)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1042 |
| `ApplyExplosion` | `RagdollController` | `void ApplyExplosion(PhysicsVector3 center, float force, float radius)` | `YamaEngine/Physics/RagdollSystem.cs` | 695 |
| `ApplyExplosion` | `RagdollInstance` | `void ApplyExplosion(PhysicsVector3 center, float force, float radius)` | `YamaEngine/Physics/RagdollSystem.cs` | 165 |
| `ApplyExplosion` | `RagdollWoundExtensions` | `static void ApplyExplosion(this RagdollPhysicsSystem ragdoll, Vector3 center, float radius, float force)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 2013 |
| `ApplyExternalForce` | `SPHSimulator` | `void ApplyExternalForce(PhysicsVector3 center, float radius, PhysicsVector3 force)` | `YamaEngine/Physics/FluidParticleSystem.cs` | 617 |
| `ApplyFields` | `VelocityApplicationMode` | `void ApplyFields(float deltaTime, IEnumerable<uint> bodyIds)` | `YamaEngine/Physics/PhysicsField.cs` | 1011 |
| `ApplyForce` | `BodySpringForce` | `void ApplyForce(ref BodySlot body, float dt)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 582 |
| `ApplyForce` | `ClothSimulationSystem` | `void ApplyForce(int index, Vector3 force)` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 482 |
| `ApplyForce` | `ConstantForce` | `void ApplyForce(ref BodySlot body, float dt)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 629 |
| `ApplyForce` | `DragForce` | `void ApplyForce(ref BodySlot body, float dt)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 653 |
| `ApplyForce` | `EnhancedPhysicsBody` | `void ApplyForce(Vector3 force)` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 63 |
| `ApplyForce` | `GravityForce` | `void ApplyForce(ref BodySlot body, float dt)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 505 |
| `ApplyForce` | `PBDSolver` | `void ApplyForce(int index, Vector3 force)` | `YamaEngine/Physics/PBDSolver.cs` | 465 |
| `ApplyForce` | `PhysicsWorldStats` | `void ApplyForce(BodyHandle handle, Vector3 force)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1119 |
| `ApplyForce` | `PipelineStats` | `void ApplyForce(int index, Vector3 force)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1559 |
| `ApplyForce` | `RagdollBone` | `void ApplyForce(Vector3 force)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 284 |
| `ApplyForce` | `RopeSimulationSystem` | `void ApplyForce(int idx, Vector3 force, float dt)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 409 |
| `ApplyForce` | `SoftBodyPhysicsSystem` | `void ApplyForce(int index, Vector3 force)` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 580 |
| `ApplyForce` | `SpringForce` | `void ApplyForce(ref BodySlot body, float dt)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 531 |
| `ApplyForceAtCenter` | `RigidBodyDynamics` | `static void ApplyForceAtCenter(ref Vector3 forceAccum, Vector3 force)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 271 |
| `ApplyForceAtPoint` | `RagdollBone` | `void ApplyForceAtPoint(Vector3 force, Vector3 worldPoint)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 291 |
| `ApplyForceAtPoint` | `RigidBody` | `void ApplyForceAtPoint(PhysicsVector3 force, PhysicsVector3 worldPoint)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 199 |
| `ApplyForceAtPoint` | `RigidBodyDynamics` | `static void ApplyForceAtPoint(ref Vector3 forceAccum, ref Vector3 torqueAccum,` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 262 |
| `ApplyForceToAll` | `ParticlePhysicsSystem` | `void ApplyForceToAll(Vector3 force)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1064 |
| `ApplyForceToGroup` | `ParticleGroupManager` | `void ApplyForceToGroup(int groupId, Vector3 force)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1370 |
| `ApplyForceToParticle` | `SoftBodySystem` | `void ApplyForceToParticle(int idx, Vector3 force)` | `YamaEngine/Physics/SoftBodySystem.cs` | 509 |
| `ApplyForces` | `ForceRegistry` | `void ApplyForces(List<BodySlot> bodies, float dt)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 682 |
| `ApplyForces` | `WheelComponent` | `void ApplyForces(PhysicsWorld world, uint bodyId)` | `YamaEngine/Physics/VehiclePhysics.cs` | 383 |
| `ApplyImpulse` | `EnhancedPhysicsBody` | `void ApplyImpulse(Vector3 impulse, Vector3 contactPoint)` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 65 |
| `ApplyImpulse` | `ParticlePhysicsSystem` | `void ApplyImpulse(int particleIndex, Vector3 impulse)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1074 |
| `ApplyImpulse` | `PhysicsScene` | `object ApplyImpulse(params object[] __args)` | `YamaEngine/EngineSubsystemScaffold.cs` | 208 |
| `ApplyImpulse` | `RagdollBone` | `void ApplyImpulse(Vector3 impulse)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 300 |
| `ApplyImpulse` | `RagdollController` | `void ApplyImpulse(string boneName, PhysicsVector3 impulse)` | `YamaEngine/Physics/RagdollSystem.cs` | 684 |
| `ApplyImpulse` | `RigidBody` | `void ApplyImpulse(PhysicsVector3 impulse, PhysicsVector3 contactPoint)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 213 |
| `ApplyImpulse` | `RopeSimulationSystem` | `void ApplyImpulse(int idx, Vector3 impulse)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 399 |
| `ApplyImpulseAtBone` | `RagdollPhysicsSystem` | `void ApplyImpulseAtBone(RagdollBoneType boneType, Vector3 impulse, Vector3 worldPoint)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 935 |
| `ApplyImpulseAtPoint` | `PhysicsWorldStats` | `void ApplyImpulseAtPoint(BodyHandle handle, Vector3 impulse, Vector3 worldPoint)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1105 |
| `ApplyImpulseAtPoint` | `RagdollBone` | `void ApplyImpulseAtPoint(Vector3 impulse, Vector3 worldPoint)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 308 |
| `ApplyImpulseAtPoint` | `RigidBodyDynamics` | `static void ApplyImpulseAtPoint(ref Vector3 linearVel, ref Vector3 angularVel,` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 296 |
| `ApplyImpulseToAll` | `RagdollInstance` | `void ApplyImpulseToAll(PhysicsVector3 impulse)` | `YamaEngine/Physics/RagdollSystem.cs` | 153 |
| `ApplyImpulseToExternal` | `RagdollPhysicsSystem` | `void ApplyImpulseToExternal(int bodyId, Vector3 impulse, Vector3 worldPoint)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1781 |
| `ApplyImpulseToParticle` | `SoftBodySystem` | `void ApplyImpulseToParticle(int idx, Vector3 impulse)` | `YamaEngine/Physics/SoftBodySystem.cs` | 518 |
| `ApplyInitialVelocity` | `RagdollPhysicsSystem` | `void ApplyInitialVelocity(Vector3 linear, Vector3 angular)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 922 |
| `ApplyKnockback` | `CharacterControllerSystem` | `void ApplyKnockback(Vector3 direction, float strength)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1491 |
| `ApplyLinearImpulse` | `PhysicsWorldStats` | `void ApplyLinearImpulse(BodyHandle handle, Vector3 impulse)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1085 |
| `ApplyLinearImpulse` | `RigidBodyDynamics` | `static void ApplyLinearImpulse(ref Vector3 linearVel, Vector3 impulse, float invMass)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 283 |
| `ApplyMassToDescriptor` | `PhysicsMaterial` | `void ApplyMassToDescriptor(BodyDescriptor descriptor)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 304 |
| `ApplyPreset` | `SmartEdgeFilterSettings` | `static void ApplyPreset(PhysicsWorld world, EdgeFilterPreset preset)` | `YamaEngine/Physics/Innovations/SmartEdgeFilterSettings.cs` | 54 |
| `ApplyPresetCalmBreeze` | `WindFieldSystem` | `void ApplyPresetCalmBreeze()` | `YamaEngine/Physics/WindFieldSystem.cs` | 812 |
| `ApplyPresetStorm` | `WindFieldSystem` | `void ApplyPresetStorm()` | `YamaEngine/Physics/WindFieldSystem.cs` | 844 |
| `ApplyPresetStrongWind` | `WindFieldSystem` | `void ApplyPresetStrongWind()` | `YamaEngine/Physics/WindFieldSystem.cs` | 828 |
| `ApplyPresetTornado` | `WindFieldSystem` | `void ApplyPresetTornado(Vector3 center, float radius = 15f)` | `YamaEngine/Physics/WindFieldSystem.cs` | 860 |
| `ApplyPreset_All` | `PhysicsDebugger` | `void ApplyPreset_All()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2071 |
| `ApplyPreset_CollisionDebug` | `PhysicsDebugger` | `void ApplyPreset_CollisionDebug()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2014 |
| `ApplyPreset_IslandDebug` | `PhysicsDebugger` | `void ApplyPreset_IslandDebug()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2045 |
| `ApplyPreset_KinematicsDebug` | `PhysicsDebugger` | `void ApplyPreset_KinematicsDebug()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2029 |
| `ApplyPreset_Minimal` | `PhysicsDebugger` | `void ApplyPreset_Minimal()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2056 |
| `ApplyPreset_Profiling` | `PhysicsDebugger` | `void ApplyPreset_Profiling()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2000 |
| `ApplySceneToWorld` | `PhysicsSerializer` | `void ApplySceneToWorld(PhysicsSceneData scene, IPhysicsSerializableWorld world)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 1876 |
| `ApplyTo` | `WindField` | `void ApplyTo(PhysicsWorld world, IEnumerable<uint> bodyIds, float deltaTime)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 669 |
| `ApplyToBody` | `PhysicsMaterial` | `void ApplyToBody(PhysicsWorld world, uint bodyId)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 280 |
| `ApplyToBody` | `VelocityApplicationMode` | `(Vector3 force, Vector3 velocity) ApplyToBody(Vector3 position, float deltaTime)` | `YamaEngine/Physics/PhysicsField.cs` | 1051 |
| `ApplyToDescriptor` | `PhysicsMaterial` | `void ApplyToDescriptor(BodyDescriptor descriptor)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 291 |
| `ApplyToWorld` | `SmartEdgeFilterSettings` | `static void ApplyToWorld(PhysicsWorld world, float angleThresholdRadians, bool enableFilter = true)` | `YamaEngine/Physics/Innovations/SmartEdgeFilterSettings.cs` | 41 |
| `ApplyTorque` | `PhysicsWorldStats` | `void ApplyTorque(BodyHandle handle, Vector3 torque)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1129 |
| `ApplyTorque` | `PipelineStats` | `void ApplyTorque(int index, Vector3 torque)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1566 |
| `ApplyTorque` | `RagdollBone` | `void ApplyTorque(Vector3 torque)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 318 |
| `ApplyTorque` | `RigidBodyDynamics` | `static void ApplyTorque(ref Vector3 torqueAccum, Vector3 torque)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 277 |
| `ApplyTorqueImpulse` | `RigidBody` | `void ApplyTorqueImpulse(Vector3 impulse)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 125 |
| `ApplyZones` | `CharacterZoneManager` | `void ApplyZones(ref CharacterInput input, Vector3 position, ref Vector3 externalForce)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2151 |
| `ArrowHeadSize` | `DebugDrawConfig` | `float ArrowHeadSize = 0.1f` | `YamaEngine/Physics/PhysicsDebugger.cs` | 262 |
| `ArrowLengthScale` | `GizmoArrow` | `float ArrowLengthScale` | `YamaEngine/Physics/ForceFieldSystem.cs` | 925 |
| `AspectRatioTolerance` | `CollisionCookingOptions` | `float AspectRatioTolerance = 0.3f` | `YamaEngine/Physics/CollisionBaker.cs` | 74 |
| `Asset` | `ClothComponent` | `ClothAsset? Asset` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 148 |
| `Asset` | `DestructibleComponent` | `DestructibleAsset? Asset` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 657 |
| `AssignCloth` | `ClothSystem` | `void AssignCloth(EntityComponentSystem ecs, int entityId, ClothAsset asset, bool useGPU = false)` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 863 |
| `Audio` | `DestructibleSystem` | `AudioSystem? Audio` | `YamaEngine/Physics/DestructibleSystem.cs` | 505 |
| `AutoDownshiftRpm` | `Drivetrain` | `float AutoDownshiftRpm = 1500f` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 100 |
| `AutoFaceMoveDirection` | `CharacterConfig` | `bool AutoFaceMoveDirection` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 218 |
| `AutoRotate` | `CharacterSettings` | `bool AutoRotate = true` | `YamaEngine/Physics/CharacterController.cs` | 89 |
| `AutoRotate` | `UnityCharacterSettings` | `bool AutoRotate = true` | `YamaEngine/Physics/UnityCharacterController.cs` | 85 |
| `AutoSleep` | `BodyDesc` | `bool AutoSleep` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1205 |
| `AutoUpshiftRpm` | `Drivetrain` | `float AutoUpshiftRpm = 5500f` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 99 |
| `AvailableCommands` | `PhysicsDebugConsole` | `IEnumerable<string> AvailableCommands` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2570 |
| `AverageContactPoint` | `NativeContactManifold` | `NativeVec3 AverageContactPoint` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 151 |
| `AverageDensity` | `SPHFluidStats` | `float AverageDensity` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 68 |
| `AverageVelocity` | `SPHFluidStats` | `float AverageVelocity` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 71 |
| `AvgJobTimeMs` | `JobStats` | `double AvgJobTimeMs` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 70 |
| `AvgMs` | `HotspotInfo` | `double AvgMs` | `YamaEngine/Physics/PhysicsProfiler.cs` | 892 |
| `AvgSpeed` | `DebugStatsSnapshot` | `float AvgSpeed` | `YamaEngine/Physics/PhysicsDebugger.cs` | 319 |
| `AvgSpeed` | `SerializedStats` | `float AvgSpeed` | `YamaEngine/Physics/PhysicsSerialization.cs` | 341 |
| `AvgTimeMs` | `ContinuousCollisionDetector` | `double AvgTimeMs` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 185 |
| `AvgTimeMs` | `ProfileEntry` | `double AvgTimeMs` | `YamaEngine/Physics/PhysicsProfiler.cs` | 71 |
| `AvgUtilization` | `JobSystemMonitor` | `double AvgUtilization` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1759 |
| `AvgValue` | `CounterEntry` | `double AvgValue` | `YamaEngine/Physics/PhysicsProfiler.cs` | 137 |
| `Axis` | `ForceFieldShape` | `Vector3 Axis` | `YamaEngine/Physics/ForceFieldSystem.cs` | 114 |
| `Axis` | `PhysicsVector3` | `static PhysicsVector3 Axis(PhysicsVector3 from, PhysicsVector3 to)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 222 |
| `Axis` | `UnityHingeJoint` | `Vector3 Axis` | `YamaEngine/Physics/UnityJointSystem.cs` | 190 |
| `Axis` | `VortexField` | `Vector3 Axis` | `YamaEngine/Physics/PhysicsField.cs` | 626 |
| `Axis5` | `ConstraintSolver` | `Vector3 Axis5` | `YamaEngine/Physics/ConstraintSolver.cs` | 62 |
| `AxisA` | `ConstraintDebugData` | `Vector3 AxisA` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2251 |
| `AxisA` | `PhysicsConstraintInfo` | `Vector3 AxisA = Vector3.UnitX` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2339 |
| `AxisA` | `SerializedConstraint` | `Vector3 AxisA = Vector3.UnitX` | `YamaEngine/Physics/PhysicsSerialization.cs` | 321 |
| `AxisB` | `ConstraintConfig` | `Vector3 PivotA, PivotB, AxisA, AxisB` | `YamaEngine/Physics/PhysicsSystem.cs` | 35 |
| `AxisB` | `ConstraintDebugData` | `Vector3 AxisB` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2252 |
| `AxisB` | `PhysicsConstraintInfo` | `Vector3 AxisB = Vector3.UnitX` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2340 |
| `AxisB` | `SerializedConstraint` | `Vector3 AxisB = Vector3.UnitX` | `YamaEngine/Physics/PhysicsSerialization.cs` | 322 |
| `AxisDirection` | `SweepAndPrune` | `PhysicsVector3 AxisDirection` | `YamaEngine/Physics/BroadphaseReal.cs` | 560 |
| `AxisLength` | `DebugDrawConfig` | `float AxisLength = 1f` | `YamaEngine/Physics/PhysicsDebugger.cs` | 265 |
| `AxisXColor` | `DebugDrawConfig` | `Vector4 AxisXColor = DebugColors.Red` | `YamaEngine/Physics/PhysicsDebugger.cs` | 243 |
| `AxisYColor` | `DebugDrawConfig` | `Vector4 AxisYColor = DebugColors.Green` | `YamaEngine/Physics/PhysicsDebugger.cs` | 244 |
| `AxisZColor` | `DebugDrawConfig` | `Vector4 AxisZColor = DebugColors.Blue` | `YamaEngine/Physics/PhysicsDebugger.cs` | 245 |
| `A上的最近点` | `CollisionQueryOutput` | `Vector3 ClosestPointA;   // A上的最近点` | `YamaEngine/Physics/CollisionDispatcher.cs` | 95 |
| `A局部系锚点` | `ConstraintData` | `Vector3 AnchorA;      // A局部系锚点` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 174 |
| `A局部系锚点` | `ConstraintDesc` | `Vector3 AnchorA;     // A局部系锚点` | `YamaEngine/Physics/ConstraintSolver.cs` | 635 |
| `A局部系锚点` | `PhysicsIsland` | `Vector3 AnchorA;          // A局部系锚点` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 212 |
| `B` | `ClothConstraint` | `int B` | `YamaEngine/Physics/UnityClothSystem.cs` | 67 |
| `B` | `ClothSpring` | `int B` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 86 |
| `B` | `PacejkaTireModel` | `float B` | `YamaEngine/Physics/VehiclePhysics.cs` | 79 |
| `Bake` | `HeightFieldBaker` | `CollisionShape Bake(CollisionMeshData meshData, CollisionCookingOptions options)` | `YamaEngine/Physics/CollisionBaker.cs` | 1503 |
| `Bake` | `TriangleMeshCollisionBaker` | `CollisionShape Bake(CollisionMeshData meshData, int maxTrianglesPerSubMesh = 256)` | `YamaEngine/Physics/CollisionBaker.cs` | 1013 |
| `BallSocketJoint` | `BallSocketJoint` | `BallSocketJoint(RigidBody bodyA, RigidBody bodyB,` | `YamaEngine/Physics/ConstraintSystem.cs` | 1088 |
| `BaseSteerAngle` | `SteeringSystem` | `float BaseSteerAngle` | `YamaEngine/Physics/VehiclePhysics.cs` | 650 |
| `BaselineMemoryBytes` | `PhysicsProfiler` | `long BaselineMemoryBytes` | `YamaEngine/Physics/PhysicsProfiler.cs` | 232 |
| `Baumgarte` | `PhysicsEngineEnhanced` | `float Baumgarte` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 120 |
| `Baumgarte` | `PhysicsSceneConfig` | `float Baumgarte` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 34 |
| `Baumgarte` | `PhysicsWorldSettings` | `float Baumgarte = 0.2f` | `YamaEngine/Physics/PhysicsWorld.cs` | 37 |
| `Baumgarte` | `PhysicsWorldV2Settings` | `float Baumgarte = 0.2f` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 68 |
| `BaumgarteFactor` | `JacobianSolver` | `float BaumgarteFactor` | `YamaEngine/Physics/ConstraintSystem.cs` | 1184 |
| `BaumgarteFactor` | `SolverSettings` | `float BaumgarteFactor` | `YamaEngine/Physics/CollisionSolverReal.cs` | 206 |
| `BaumgarteStabilization` | `PositionConstraintSolver` | `static float BaumgarteStabilization(` | `YamaEngine/Physics/CollisionSolverReal.cs` | 543 |
| `BeginFrame` | `GlobalProfiler` | `static void BeginFrame()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 820 |
| `BeginFrame` | `PersistentContactManager` | `void BeginFrame()` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 163 |
| `BeginFrame` | `PhysicsDebugger` | `void BeginFrame()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 440 |
| `BeginFrame` | `PhysicsProfiler` | `void BeginFrame()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 245 |
| `BeginManualScope` | `PhysicsProfiler` | `void BeginManualScope(string name, ProfileSectionType type = ProfileSectionType.Custom)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 339 |
| `BeginScope` | `PhysicsProfiler` | `ProfileScope BeginScope(string name, ProfileSectionType type = ProfileSectionType.Custom)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 332 |
| `BeginUpdate` | `BroadphaseSystem` | `void BeginUpdate()` | `YamaEngine/Physics/BroadphaseSystem.cs` | 887 |
| `Behavior` | `ParticleEmitterConfig` | `ParticleBehavior Behavior = ParticleBehavior.Standard` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 149 |
| `Behaviors` | `ParticleData` | `ParticleBehavior[] Behaviors` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 206 |
| `BendStiffness` | `ClothConfig` | `float BendStiffness = 0.4f` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 113 |
| `BendStiffness` | `UnityClothSettings` | `float BendStiffness = 0.3f` | `YamaEngine/Physics/UnityClothSystem.cs` | 165 |
| `Bias` | `ConstraintData` | `float Bias` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 180 |
| `Bias` | `PhysicsIsland` | `float Bias` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 214 |
| `Bias2` | `ConstraintSolver` | `float Bias2` | `YamaEngine/Physics/ConstraintSolver.cs` | 71 |
| `Bias3` | `ConstraintSolver` | `float Bias3` | `YamaEngine/Physics/ConstraintSolver.cs` | 72 |
| `Bias4` | `ConstraintSolver` | `float Bias4` | `YamaEngine/Physics/ConstraintSolver.cs` | 73 |
| `Bias5` | `ConstraintSolver` | `float Bias5` | `YamaEngine/Physics/ConstraintSolver.cs` | 74 |
| `BiasFactor` | `ConeTwistConstraint` | `float BiasFactor = 0.3f` | `YamaEngine/Physics/CollisionSolverReal.cs` | 932 |
| `BiasFactor` | `ConeTwistJoint` | `float BiasFactor` | `YamaEngine/Physics/ConstraintSystem.cs` | 942 |
| `BiasFactor` | `PointConstraint` | `float BiasFactor = 0.2f` | `YamaEngine/Physics/CollisionSolverReal.cs` | 610 |
| `BiasFactor` | `RagdollJoint` | `float BiasFactor = 0.2f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 440 |
| `BindDevice` | `ClothSystem` | `void BindDevice(RHIDevice device)` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 877 |
| `BindEntity` | `PhysXWorld` | `void BindEntity(int entityId, IntPtr actor)` | `YamaEngine/Physics/PhysXIntegration.cs` | 316 |
| `BindPhysics` | `ClothSystem` | `void BindPhysics(PhysicsWorld world)` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 875 |
| `BindWorld` | `CharacterControllerManager` | `void BindWorld(ICharacterWorldQuery world)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1602 |
| `BindWorld` | `CharacterControllerSystem` | `void BindWorld(ICharacterWorldQuery world)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 553 |
| `BindWorld` | `ParticlePhysicsSystem` | `void BindWorld(IParticleWorldQuery world)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 558 |
| `BindWorld` | `RagdollManager` | `void BindWorld(IRagdollWorldQuery world)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1823 |
| `BindWorld` | `RagdollPhysicsSystem` | `void BindWorld(IRagdollWorldQuery world)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 877 |
| `BlendFactor` | `RagdollController` | `float BlendFactor` | `YamaEngine/Physics/RagdollSystem.cs` | 600 |
| `BlendSpeed` | `RagdollController` | `float BlendSpeed` | `YamaEngine/Physics/RagdollSystem.cs` | 603 |
| `BlendWeight` | `RagdollPhysicsSystem` | `float BlendWeight` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 785 |
| `Bodies` | `BodySpringForce` | `List<BodySlot> Bodies` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 567 |
| `Bodies` | `PhysicsWorld` | `IReadOnlyList<RigidBody> Bodies` | `YamaEngine/Physics/PhysicsWorld.cs` | 91 |
| `Bodies` | `PhysicsWorldReal` | `IReadOnlyList<RigidBody> Bodies` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 186 |
| `BodiesLoaded` | `DeserializationResult` | `int BodiesLoaded` | `YamaEngine/Physics/PhysicsSerialization.cs` | 154 |
| `BodiesOptimized` | `PhysicsOptimizationSystem` | `int BodiesOptimized` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1034 |
| `BodiesSimplified` | `PhysicsOptimizationSystem` | `int BodiesSimplified` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1035 |
| `Body` | `ParallelForJob` | `Action<int> Body` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 124 |
| `Body` | `RayHitEnhanced` | `EnhancedPhysicsBody? Body` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 95 |
| `Body` | `RaycastResult` | `BodyHandle Body` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1248 |
| `BodyA` | `CandidatePair` | `int BodyA` | `YamaEngine/Physics/BroadphaseSystem.cs` | 37 |
| `BodyA` | `CollisionPair` | `int BodyA` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 270 |
| `BodyA` | `CollisionPair` | `int BodyA` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1496 |
| `BodyA` | `Constraint` | `uint BodyA` | `YamaEngine/Physics/Constraints.cs` | 63 |
| `BodyA` | `ConstraintDesc` | `BodyHandle BodyA` | `YamaEngine/Physics/ConstraintSolver.cs` | 632 |
| `BodyA` | `ConstraintSolver` | `int BodyA` | `YamaEngine/Physics/ConstraintSolver.cs` | 44 |
| `BodyA` | `ContactConstraint` | `int BodyA` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 332 |
| `BodyA` | `ContactSolver` | `int BodyA` | `YamaEngine/Physics/ContactSolver.cs` | 40 |
| `BodyA` | `EnhancedContactSolverData` | `int BodyA` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 60 |
| `BodyA` | `NarrowphaseContactManifold` | `int BodyA` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 40 |
| `BodyA` | `NarrowphaseResult` | `int BodyA` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 319 |
| `BodyA` | `PhysicsJoint` | `RigidBody BodyA` | `YamaEngine/Physics/ConstraintSystem.cs` | 68 |
| `BodyA` | `UnityJoint` | `uint BodyA` | `YamaEngine/Physics/UnityJointSystem.cs` | 89 |
| `BodyAId` | `PhysicsConstraintInfo` | `int BodyAId = -1` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2335 |
| `BodyAId` | `SerializedConstraint` | `int BodyAId = -1` | `YamaEngine/Physics/PhysicsSerialization.cs` | 317 |
| `BodyAIndex` | `ConstraintData` | `int BodyAIndex` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 169 |
| `BodyAIndex` | `ContactPoint` | `int BodyAIndex` | `YamaEngine/Physics/CollisionSolverReal.cs` | 57 |
| `BodyAIndex` | `PhysicsIsland` | `int BodyAIndex` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 209 |
| `BodyB` | `CandidatePair` | `int BodyB` | `YamaEngine/Physics/BroadphaseSystem.cs` | 38 |
| `BodyB` | `CollisionPair` | `int BodyB` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 271 |
| `BodyB` | `CollisionPair` | `int BodyB` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1497 |
| `BodyB` | `Constraint` | `uint BodyB` | `YamaEngine/Physics/Constraints.cs` | 66 |
| `BodyB` | `ConstraintConfig` | `ConstraintTypeKind Type; public int BodyA, BodyB` | `YamaEngine/Physics/PhysicsSystem.cs` | 34 |
| `BodyB` | `ConstraintDesc` | `BodyHandle BodyB` | `YamaEngine/Physics/ConstraintSolver.cs` | 633 |
| `BodyB` | `ConstraintSolver` | `int BodyB` | `YamaEngine/Physics/ConstraintSolver.cs` | 45 |
| `BodyB` | `ContactConstraint` | `int BodyB` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 333 |
| `BodyB` | `ContactConstraintEnhanced` | `int BodyA, BodyB` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 81 |
| `BodyB` | `ContactSolver` | `int BodyB` | `YamaEngine/Physics/ContactSolver.cs` | 41 |
| `BodyB` | `EnhancedCollisionEvent` | `EnhancedPhysicsBody BodyA, BodyB` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 88 |
| `BodyB` | `EnhancedContactSolverData` | `int BodyB` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 61 |
| `BodyB` | `NarrowphaseContactManifold` | `int BodyB` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 41 |
| `BodyB` | `NarrowphaseResult` | `int BodyB` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 320 |
| `BodyB` | `PhysicsJoint` | `RigidBody BodyB` | `YamaEngine/Physics/ConstraintSystem.cs` | 71 |
| `BodyB` | `UnityJoint` | `uint BodyB` | `YamaEngine/Physics/UnityJointSystem.cs` | 92 |
| `BodyBId` | `PhysicsConstraintInfo` | `int BodyBId = -1` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2336 |
| `BodyBId` | `SerializedConstraint` | `int BodyBId = -1` | `YamaEngine/Physics/PhysicsSerialization.cs` | 318 |
| `BodyBIndex` | `ConstraintData` | `int BodyBIndex` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 170 |
| `BodyBIndex` | `ContactPoint` | `int BodyBIndex` | `YamaEngine/Physics/CollisionSolverReal.cs` | 59 |
| `BodyBIndex` | `PhysicsIsland` | `int BodyBIndex` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 210 |
| `BodyCount` | `BuoyancySystem` | `int BodyCount` | `YamaEngine/Physics/BuoyancySystem.cs` | 420 |
| `BodyCount` | `DebugStatsSnapshot` | `int BodyCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 307 |
| `BodyCount` | `FrameStats` | `int BodyCount` | `YamaEngine/Physics/PhysicsProfiler.cs` | 118 |
| `BodyCount` | `IslandDebugData` | `int BodyCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2262 |
| `BodyCount` | `MagnetismSystem` | `int BodyCount` | `YamaEngine/Physics/MagnetismSystem.cs` | 244 |
| `BodyCount` | `PhysXWorld` | `int BodyCount` | `YamaEngine/Physics/PhysXIntegration.cs` | 193 |
| `BodyCount` | `PhysicsEngineEnhanced` | `int BodyCount` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 122 |
| `BodyCount` | `PhysicsSceneInstance` | `int BodyCount` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 130 |
| `BodyCount` | `PhysicsWorld` | `int BodyCount` | `YamaEngine/Physics/PhysicsWorld.cs` | 82 |
| `BodyCount` | `PhysicsWorldReal` | `int BodyCount` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 147 |
| `BodyCount` | `PhysicsWorldStats` | `int BodyCount` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 309 |
| `BodyCount` | `PhysicsWorldSystem` | `int BodyCount` | `YamaEngine/Physics/PhysicsSystem.cs` | 175 |
| `BodyCount` | `PipelineStats` | `int BodyCount` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1361 |
| `BodyCount` | `SerializationResult` | `int BodyCount` | `YamaEngine/Physics/PhysicsSerialization.cs` | 121 |
| `BodyCount` | `SerializedStats` | `int BodyCount` | `YamaEngine/Physics/PhysicsSerialization.cs` | 333 |
| `BodyCount` | `WindFieldSystem` | `int BodyCount` | `YamaEngine/Physics/WindFieldSystem.cs` | 374 |
| `BodyHandle` | `BodyHandle` | `BodyHandle(int index, int generation)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 94 |
| `BodyId` | `BodyDebugData` | `int BodyId` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2195 |
| `BodyId` | `BodyLODInfo` | `int BodyId` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1007 |
| `BodyId` | `BroadphaseSystem` | `int BodyId` | `YamaEngine/Physics/BroadphaseSystem.cs` | 870 |
| `BodyId` | `BuoyancyDebugDraw` | `int BodyId` | `YamaEngine/Physics/BuoyancySystem.cs` | 1263 |
| `BodyId` | `BuoyantBody` | `int BodyId` | `YamaEngine/Physics/BuoyancySystem.cs` | 360 |
| `BodyId` | `ElectromagneticInduction` | `int BodyId` | `YamaEngine/Physics/MagnetismSystem.cs` | 831 |
| `BodyId` | `MagneticBody` | `int BodyId` | `YamaEngine/Physics/MagnetismSystem.cs` | 194 |
| `BodyId` | `RaycastHitEx` | `uint BodyId` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 44 |
| `BodyId` | `RigidbodyComponent` | `uint BodyId` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 114 |
| `BodyId` | `SelectedBodyInfo` | `int BodyId` | `YamaEngine/Physics/PhysicsDebugger.cs` | 336 |
| `BodyId` | `WaterSoundEvent` | `int BodyId` | `YamaEngine/Physics/BuoyancySystem.cs` | 1296 |
| `BodyId` | `WheeledVehicleComponent` | `uint BodyId` | `YamaEngine/Physics/VehiclePhysics.cs` | 887 |
| `BodyId` | `WindAffectedBody` | `int BodyId` | `YamaEngine/Physics/WindFieldSystem.cs` | 289 |
| `BodyIdA` | `BroadphasePairDebugData` | `int BodyIdA` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2286 |
| `BodyIdA` | `CcdEvent` | `int BodyIdA` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 148 |
| `BodyIdA` | `CcdResult` | `int BodyIdA` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 135 |
| `BodyIdA` | `CollisionEvent` | `uint BodyIdA` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 43 |
| `BodyIdA` | `ConstraintDebugData` | `int BodyIdA` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2246 |
| `BodyIdA` | `ContactDebugData` | `int BodyIdA` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2230 |
| `BodyIdA` | `NativeContactManifold` | `uint BodyIdA` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 147 |
| `BodyIdB` | `BroadphasePairDebugData` | `int BodyIdB` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2287 |
| `BodyIdB` | `CcdEvent` | `int BodyIdB` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 149 |
| `BodyIdB` | `CcdResult` | `int BodyIdB` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 136 |
| `BodyIdB` | `CollisionEvent` | `uint BodyIdB` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 46 |
| `BodyIdB` | `ConstraintDebugData` | `int BodyIdB` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2247 |
| `BodyIdB` | `ContactDebugData` | `int BodyIdB` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2231 |
| `BodyIdB` | `NativeContactManifold` | `uint BodyIdB` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 148 |
| `BodyIds` | `BroadphaseJob` | `int[] BodyIds = Array.Empty<int>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 228 |
| `BodyIds` | `IntegrateIslandJob` | `int[] BodyIds` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 153 |
| `BodyIds` | `UpdateAabbJob` | `int[] BodyIds = Array.Empty<int>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 421 |
| `BodyIndex` | `CCDHit` | `int BodyIndex` | `YamaEngine/Physics/CCDSystem.cs` | 58 |
| `BodyIndex` | `FieldBVHNode` | `int BodyIndex = -1` | `YamaEngine/Physics/ForceFieldSystem.cs` | 395 |
| `BodyIndex` | `RigidBody` | `int BodyIndex` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 122 |
| `BodyIndex` | `SAPInterval` | `int BodyIndex` | `YamaEngine/Physics/BroadphaseReal.cs` | 546 |
| `BodyIndexA` | `CollisionEvent` | `int BodyIndexA` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 88 |
| `BodyIndexA` | `Constraint` | `int BodyIndexA` | `YamaEngine/Physics/Constraints.cs` | 81 |
| `BodyIndexA` | `ContactManifold` | `int BodyIndexA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 131 |
| `BodyIndexA` | `ContactPoint` | `int BodyIndexA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 85 |
| `BodyIndexA` | `SolverConstraint` | `int BodyIndexA = -1` | `YamaEngine/Physics/CollisionSolverReal.cs` | 586 |
| `BodyIndexA` | `TriggerEvent` | `int BodyIndexA` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 37 |
| `BodyIndexB` | `CollisionEvent` | `int BodyIndexB` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 91 |
| `BodyIndexB` | `Constraint` | `int BodyIndexB` | `YamaEngine/Physics/Constraints.cs` | 84 |
| `BodyIndexB` | `ContactManifold` | `int BodyIndexB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 134 |
| `BodyIndexB` | `ContactPoint` | `int BodyIndexB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 87 |
| `BodyIndexB` | `NativeContactManifold` | `int BodyIndexB` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 157 |
| `BodyIndexB` | `SolverConstraint` | `int BodyIndexB = -1` | `YamaEngine/Physics/CollisionSolverReal.cs` | 588 |
| `BodyIndexB` | `TriggerEvent` | `int BodyIndexB` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 38 |
| `BodyOrientation` | `BuoyancyDebugDraw` | `Quaternion BodyOrientation` | `YamaEngine/Physics/BuoyancySystem.cs` | 1257 |
| `BodyPosition` | `BuoyancyDebugDraw` | `Vector3 BodyPosition` | `YamaEngine/Physics/BuoyancySystem.cs` | 1256 |
| `BodyPosition` | `WheeledVehicleComponent` | `Vector3 BodyPosition` | `YamaEngine/Physics/VehiclePhysics.cs` | 930 |
| `BodyRotation` | `WheeledVehicleComponent` | `Quaternion BodyRotation` | `YamaEngine/Physics/VehiclePhysics.cs` | 933 |
| `BodySpringForce` | `BodySpringForce` | `BodySpringForce(List<BodySlot> bodies, int otherIdx,` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 569 |
| `BodyType` | `EnhancedPhysicsBody` | `EnhancedBodyType BodyType = EnhancedBodyType.Dynamic` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 38 |
| `BodyType` | `PhysicsBodyInfo` | `RigidbodyType BodyType = RigidbodyType.Dynamic` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2247 |
| `BodyType` | `RigidBody` | `BodyType BodyType` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 85 |
| `BodyType` | `SerializedBody` | `RigidbodyType BodyType = RigidbodyType.Dynamic` | `YamaEngine/Physics/PhysicsSerialization.cs` | 271 |
| `BoneBlendWeights` | `RagdollController` | `Dictionary<string, float> BoneBlendWeights` | `YamaEngine/Physics/RagdollSystem.cs` | 606 |
| `BoneBodies` | `RagdollInstance` | `Dictionary<string, RigidBody> BoneBodies` | `YamaEngine/Physics/RagdollSystem.cs` | 104 |
| `BoneContactDistances` | `GroundContactDetection` | `Dictionary<string, float> BoneContactDistances` | `YamaEngine/Physics/RagdollSystem.cs` | 804 |
| `BoneGroupMapping` | `RagdollConfig` | `Dictionary<string, string> BoneGroupMapping = new Dictionary<string, string>()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 526 |
| `BoneId` | `RagdollContact` | `int BoneId` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 726 |
| `BoneId` | `RagdollDebugDraw` | `int BoneId` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1936 |
| `BoneName` | `RagdollBone` | `string BoneName = ""` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 112 |
| `BoneName` | `RagdollBoneConfig` | `string BoneName` | `YamaEngine/Physics/RagdollSystem.cs` | 48 |
| `BoneTransforms` | `RagdollInstance` | `Dictionary<string, PhysicsTransform> BoneTransforms` | `YamaEngine/Physics/RagdollSystem.cs` | 110 |
| `BoneType` | `RagdollBone` | `RagdollBoneType BoneType` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 107 |
| `BoneType` | `RagdollWound` | `RagdollBoneType BoneType` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1986 |
| `Bones` | `RagdollPhysicsSystem` | `IReadOnlyList<RagdollBone> Bones` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 775 |
| `BounceCombine` | `ColliderMaterial` | `PhysicsMaterialCombineMode BounceCombine` | `YamaEngine/Physics/UnityColliderSystem.cs` | 157 |
| `Bounciness` | `ColliderMaterial` | `float Bounciness` | `YamaEngine/Physics/UnityColliderSystem.cs` | 148 |
| `Boundary` | `SPHFluidParticle` | `bool Boundary` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 60 |
| `BoundaryDamping` | `FluidConfig` | `float BoundaryDamping` | `YamaEngine/Physics/FluidParticleSystem.cs` | 186 |
| `BoundaryMax` | `ClothSimulationSystem` | `Vector3? BoundaryMax` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 105 |
| `BoundaryMax` | `FluidSimulationSystem` | `Vector3 BoundaryMax` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 106 |
| `BoundaryMin` | `ClothSimulationSystem` | `Vector3? BoundaryMin` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 104 |
| `BoundaryMin` | `FluidSimulationSystem` | `Vector3 BoundaryMin` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 105 |
| `BoundaryRestitution` | `ClothSimulationSystem` | `float BoundaryRestitution` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 106 |
| `BoundaryRestitution` | `FluidSimulationSystem` | `float BoundaryRestitution` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 107 |
| `BoundaryStiffness` | `FluidConfig` | `float BoundaryStiffness` | `YamaEngine/Physics/FluidParticleSystem.cs` | 183 |
| `BoundsMax` | `TriangleMeshSubMesh` | `Vector3 BoundsMax` | `YamaEngine/Physics/CollisionBaker.cs` | 327 |
| `BoundsMin` | `TriangleMeshSubMesh` | `Vector3 BoundsMin` | `YamaEngine/Physics/CollisionBaker.cs` | 324 |
| `Box` | `BroadphaseSystem` | `AABB Box` | `YamaEngine/Physics/BroadphaseSystem.cs` | 873 |
| `Box` | `BroadphaseSystem` | `AABB Box` | `YamaEngine/Physics/BroadphaseSystem.cs` | 1064 |
| `Box` | `ForceFieldShape` | `static ForceFieldShape Box(Vector3 center, Vector3 halfExtents)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 134 |
| `Box` | `PhysicsFieldVolume` | `static PhysicsFieldVolume Box(Vector3 center, Vector3 halfExtents,` | `YamaEngine/Physics/PhysicsField.cs` | 159 |
| `Box` | `RigidColliderProxy` | `static RigidColliderProxy Box(Vector3 center, Quaternion rotation, Vector3 halfExtents, float inverseMass = 0f)` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 87 |
| `BoxBox` | `CollisionDispatcher` | `static void BoxBox(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 576 |
| `BoxCapsule` | `CollisionDispatcher` | `static void BoxCapsule(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 710 |
| `BoxCast` | `RaycastSystem` | `RaycastHitEx BoxCast(` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 294 |
| `BoxHalfExtents` | `BodyDebugData` | `Vector3 BoxHalfExtents` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2216 |
| `BoxHalfExtents` | `BuoyantBody` | `Vector3 BoxHalfExtents` | `YamaEngine/Physics/BuoyancySystem.cs` | 372 |
| `BoxHalfExtents` | `CharacterConfig` | `Vector3 BoxHalfExtents` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 98 |
| `BoxHalfExtents` | `ForceFieldShape` | `Vector3 BoxHalfExtents` | `YamaEngine/Physics/ForceFieldSystem.cs` | 108 |
| `BoxHalfExtents` | `PhysicsFieldVolume` | `Vector3 BoxHalfExtents` | `YamaEngine/Physics/PhysicsField.cs` | 135 |
| `BoxHalfExtents` | `SerializedShape` | `Vector3 BoxHalfExtents` | `YamaEngine/Physics/PhysicsSerialization.cs` | 213 |
| `BoxHalfExtents` | `WindAffectedBody` | `Vector3 BoxHalfExtents` | `YamaEngine/Physics/WindFieldSystem.cs` | 298 |
| `BoxInertia` | `RigidBodyDynamics` | `static Matrix4x4 BoxInertia(float mass, Vector3 halfExtents)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 47 |
| `BoxShape` | `BoxShape` | `BoxShape(Vector3 halfExtents)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1134 |
| `BoxShape` | `BoxShape` | `BoxShape(float x, float y, float z)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1135 |
| `BrakeInput` | `BrakeSystem` | `float BrakeInput` | `YamaEngine/Physics/VehiclePhysics.cs` | 704 |
| `BrakeTorque` | `WheelComponent` | `float BrakeTorque` | `YamaEngine/Physics/VehiclePhysics.cs` | 309 |
| `Brakes` | `WheeledVehicleComponent` | `BrakeSystem Brakes` | `YamaEngine/Physics/VehiclePhysics.cs` | 911 |
| `BreakForce` | `PhysicsJoint` | `float BreakForce` | `YamaEngine/Physics/ConstraintSystem.cs` | 80 |
| `BreakForce` | `RagdollJoint` | `float BreakForce = float.MaxValue` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 460 |
| `BreakForce` | `UnityJoint` | `float BreakForce` | `YamaEngine/Physics/UnityJointSystem.cs` | 98 |
| `BreakGlass` | `DestructionSystem` | `List<Fragment> BreakGlass(Vector3[] vertices, int[] indices,` | `YamaEngine/Physics/DestructionSystem.cs` | 477 |
| `BreakJoint` | `RagdollPhysicsSystem` | `bool BreakJoint(int jointId)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1765 |
| `BreakThreshold` | `DestructibleChunk` | `float BreakThreshold` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 625 |
| `BreakThreshold` | `PhysicsConstraintInfo` | `float BreakThreshold = float.MaxValue` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2344 |
| `BreakThreshold` | `SerializedConstraint` | `float BreakThreshold = float.MaxValue` | `YamaEngine/Physics/PhysicsSerialization.cs` | 326 |
| `BreakTorque` | `PhysicsJoint` | `float BreakTorque` | `YamaEngine/Physics/ConstraintSystem.cs` | 83 |
| `BreakTorque` | `RagdollJoint` | `float BreakTorque = float.MaxValue` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 461 |
| `BreakTorque` | `UnityJoint` | `float BreakTorque` | `YamaEngine/Physics/UnityJointSystem.cs` | 101 |
| `BreakWood` | `DestructionSystem` | `List<Fragment> BreakWood(Vector3[] vertices, int[] indices,` | `YamaEngine/Physics/DestructionSystem.cs` | 485 |
| `Bridge` | `PhysicsDemoSetup` | `PhysicsRenderBridge Bridge` | `YamaEngine/Physics/PhysicsDemoScene.cs` | 291 |
| `Brittleness` | `DestructibleMaterial` | `float Brittleness = 1f` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 585 |
| `BroadPhaseLayerCount` | `NativePhysicsSettings` | `int BroadPhaseLayerCount` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 92 |
| `BroadphaseJob` | `BroadphaseJob` | `BroadphaseJob()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 234 |
| `BroadphaseMs` | `FrameStats` | `double BroadphaseMs` | `YamaEngine/Physics/PhysicsProfiler.cs` | 113 |
| `BroadphasePairCount` | `DebugStatsSnapshot` | `int BroadphasePairCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 315 |
| `BroadphaseScope` | `PhysicsProfilerExtensions` | `static ProfileScope BroadphaseScope(this PhysicsProfiler p)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 766 |
| `BroadphaseThreshold` | `PerformanceWarningConfig` | `double BroadphaseThreshold = 5.0` | `YamaEngine/Physics/PhysicsProfiler.cs` | 614 |
| `BroadphaseTimeMs` | `DebugStatsSnapshot` | `float BroadphaseTimeMs` | `YamaEngine/Physics/PhysicsDebugger.cs` | 322 |
| `BroadphaseTimeMs` | `PipelineStats` | `double BroadphaseTimeMs` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1356 |
| `BubbleCount` | `EnhancedFluidStats` | `int BubbleCount` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 802 |
| `BufferedEventCount` | `CollisionEventSystem` | `int BufferedEventCount` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 265 |
| `Build` | `BroadphaseSystem` | `void Build(List<(int id, AABB box)> prims)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 1083 |
| `Build` | `CompoundBuilder` | `CompoundShape Build()` | `YamaEngine/Physics/ShapeDatabase.cs` | 714 |
| `Build` | `ConvexHullBuilder` | `int[] Build(Vector3[] inputVertices, int maxVertices = 0)` | `YamaEngine/Physics/CollisionBaker.cs` | 452 |
| `Build` | `ConvexHullBuilder` | `void Build(Vector3[] inputVertices, out Vector3[] hullVertices, out int[] hullIndices, int maxVertices = 0)` | `YamaEngine/Physics/CollisionBaker.cs` | 491 |
| `BuildGizmo` | `GizmoArrow` | `void BuildGizmo(ForceFieldComponent fc, List<GizmoLine> lines, List<GizmoArrow> arrows)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 930 |
| `BuildJacobianRow` | `JacobianSolver` | `static void BuildJacobianRow(` | `YamaEngine/Physics/ConstraintSystem.cs` | 1225 |
| `Buoyancy` | `CharacterConfig` | `float Buoyancy` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 206 |
| `BuoyancyForce` | `BuoyantBody` | `float BuoyancyForce` | `YamaEngine/Physics/BuoyancySystem.cs` | 367 |
| `BusyWorkerCount` | `PhysicsJobSystem` | `int BusyWorkerCount` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 831 |
| `BvhNodes` | `CollisionShape` | `BVHNode[] BvhNodes = Array.Empty<BVHNode>()` | `YamaEngine/Physics/CollisionBaker.cs` | 108 |
| `B上的最近点` | `CollisionQueryOutput` | `Vector3 ClosestPointB;   // B上的最近点` | `YamaEngine/Physics/CollisionDispatcher.cs` | 96 |
| `B局部系锚点` | `ConstraintDesc` | `Vector3 AnchorB;     // B局部系锚点` | `YamaEngine/Physics/ConstraintSolver.cs` | 636 |
| `C` | `NarrowphaseSystem` | `Vector3 A, B, C` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 822 |
| `C` | `PacejkaTireModel` | `float C` | `YamaEngine/Physics/VehiclePhysics.cs` | 81 |
| `CCD` | `CollisionQueryInput` | `bool UseContinuous;  // CCD` | `YamaEngine/Physics/CollisionDispatcher.cs` | 86 |
| `CCD` | `RigidBodyConfig` | `float Friction, Restitution; public bool GravityEnabled, CCD` | `YamaEngine/Physics/PhysicsSystem.cs` | 20 |
| `CCD` | `RigidbodyComponent` | `CCDMode CCD` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 184 |
| `CCDCheckCount` | `DebugStatsSnapshot` | `int CCDCheckCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 317 |
| `CCDHits` | `CCDSystem` | `readonly List<CCDHit> CCDHits = new List<CCDHit>()` | `YamaEngine/Physics/CCDSystem.cs` | 83 |
| `CCDScope` | `PhysicsProfilerExtensions` | `static ProfileScope CCDScope(this PhysicsProfiler p)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 784 |
| `CCDSkinWidth` | `PhysicsEngineEnhanced` | `float CCDSkinWidth` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 119 |
| `CCDSystem` | `CCDSystem` | `CCDSystem(CCDConfig config, DynamicAABBTree broadphase,` | `YamaEngine/Physics/CCDSystem.cs` | 87 |
| `COMColor` | `DebugDrawConfig` | `Vector4 COMColor = DebugColors.Pink` | `YamaEngine/Physics/PhysicsDebugger.cs` | 240 |
| `COMPointSize` | `DebugDrawConfig` | `float COMPointSize = 8f` | `YamaEngine/Physics/PhysicsDebugger.cs` | 257 |
| `CacheCellSize` | `MagnetismSystem` | `float CacheCellSize` | `YamaEngine/Physics/MagnetismSystem.cs` | 260 |
| `CacheCount` | `ShapeDatabase` | `int CacheCount` | `YamaEngine/Physics/ShapeDatabase.cs` | 53 |
| `CacheEnabled` | `MagnetismSystem` | `bool CacheEnabled` | `YamaEngine/Physics/MagnetismSystem.cs` | 250 |
| `CacheHits` | `CollisionDispatcher` | `int CacheHits` | `YamaEngine/Physics/CollisionDispatcher.cs` | 142 |
| `CacheMisses` | `CollisionDispatcher` | `int CacheMisses` | `YamaEngine/Physics/CollisionDispatcher.cs` | 143 |
| `CachedShapeCount` | `ColliderSystem` | `int CachedShapeCount` | `YamaEngine/Physics/UnityColliderSystem.cs` | 183 |
| `CalculateMass` | `PhysicsMaterial` | `float CalculateMass(float volumeCubicMeters)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 242 |
| `CalculateMassBox` | `PhysicsMaterial` | `float CalculateMassBox(Vector3 halfExtents)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 255 |
| `CalculateMassCapsule` | `PhysicsMaterial` | `float CalculateMassCapsule(float radius, float height)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 262 |
| `CalculateMassSphere` | `PhysicsMaterial` | `float CalculateMassSphere(float radius)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 248 |
| `CallCount` | `HotspotInfo` | `long CallCount` | `YamaEngine/Physics/PhysicsProfiler.cs` | 894 |
| `CallCount` | `ProfileEntry` | `long CallCount` | `YamaEngine/Physics/PhysicsProfiler.cs` | 68 |
| `Callback` | `PhysicsJobSystem` | `Action<IPhysicsJob>? Callback` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 852 |
| `CameraFov` | `PhysicsOptimizationSystem` | `float CameraFov` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1031 |
| `CameraPosition` | `PhysicsOptimizationSystem` | `Vector3 CameraPosition` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1030 |
| `CameraRotation` | `CharacterInput` | `Quaternion CameraRotation` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 363 |
| `CanAirControl` | `CharacterConfig` | `bool CanAirControl` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 131 |
| `CanBreak` | `RagdollJoint` | `bool CanBreak` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 459 |
| `CanClimbLadder` | `CharacterConfig` | `bool CanClimbLadder` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 194 |
| `CanCollide` | `SceneCollisionFilter` | `bool CanCollide(PhysicsSceneHandle a, PhysicsSceneHandle b)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 234 |
| `CanFloat` | `BuoyantBody` | `bool CanFloat` | `YamaEngine/Physics/BuoyancySystem.cs` | 377 |
| `CanMove` | `ClothParticleEx` | `bool CanMove` | `YamaEngine/Physics/UnityClothSystem.cs` | 44 |
| `CanPushBodies` | `CharacterConfig` | `bool CanPushBodies` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 164 |
| `CanSwim` | `CharacterConfig` | `bool CanSwim` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 200 |
| `CanWallJump` | `CharacterConfig` | `bool CanWallJump` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 143 |
| `CanWallSlide` | `CharacterConfig` | `bool CanWallSlide` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 137 |
| `CandidatePair` | `CandidatePair` | `CandidatePair(int a, int b)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 40 |
| `Capacity` | `ParticleData` | `int Capacity` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 193 |
| `Capsule` | `ClothCollider` | `static ClothCollider Capsule(Vector3 pointA, Vector3 pointB, float radius)` | `YamaEngine/Physics/UnityClothSystem.cs` | 104 |
| `Capsule` | `ForceFieldShape` | `static ForceFieldShape Capsule(Vector3 p1, Vector3 p2, float radius)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 145 |
| `CapsuleCapsule` | `CollisionDispatcher` | `static void CapsuleCapsule(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 659 |
| `CapsuleCast` | `RaycastSystem` | `RaycastHitEx CapsuleCast(` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 324 |
| `CapsuleHalfHeight` | `BodyDebugData` | `float CapsuleHalfHeight` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2219 |
| `CapsuleHalfHeight` | `CollisionShape` | `float CapsuleHalfHeight` | `YamaEngine/Physics/CollisionBaker.cs` | 98 |
| `CapsuleHalfHeight` | `PhysicsShapeInfo` | `float CapsuleHalfHeight = 0.5f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2280 |
| `CapsuleHalfHeight` | `SerializedShape` | `float CapsuleHalfHeight` | `YamaEngine/Physics/PhysicsSerialization.cs` | 216 |
| `CapsuleHeight` | `BuoyantBody` | `float CapsuleHeight` | `YamaEngine/Physics/BuoyancySystem.cs` | 374 |
| `CapsuleHeight` | `CharacterConfig` | `float CapsuleHeight` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 95 |
| `CapsuleHeight` | `WindAffectedBody` | `float CapsuleHeight` | `YamaEngine/Physics/WindFieldSystem.cs` | 300 |
| `CapsuleInertia` | `RigidBodyDynamics` | `static Matrix4x4 CapsuleInertia(float mass, float radius, float height)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 77 |
| `CapsuleLength` | `RagdollBone` | `float CapsuleLength = 0.5f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 166 |
| `CapsuleLength` | `RagdollBoneConfig` | `float CapsuleLength` | `YamaEngine/Physics/RagdollSystem.cs` | 60 |
| `CapsuleP0` | `RagdollDebugDraw` | `Vector3 CapsuleP0` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1931 |
| `CapsuleP1` | `ForceFieldShape` | `Vector3 CapsuleP1` | `YamaEngine/Physics/ForceFieldSystem.cs` | 117 |
| `CapsuleP1` | `RagdollDebugDraw` | `Vector3 CapsuleP1` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1932 |
| `CapsuleP2` | `ForceFieldShape` | `Vector3 CapsuleP2` | `YamaEngine/Physics/ForceFieldSystem.cs` | 120 |
| `CapsuleRadius` | `BodyDebugData` | `float CapsuleRadius` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2218 |
| `CapsuleRadius` | `BuoyantBody` | `float CapsuleRadius` | `YamaEngine/Physics/BuoyancySystem.cs` | 373 |
| `CapsuleRadius` | `CharacterConfig` | `float CapsuleRadius` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 92 |
| `CapsuleRadius` | `CollisionShape` | `float CapsuleRadius` | `YamaEngine/Physics/CollisionBaker.cs` | 97 |
| `CapsuleRadius` | `PhysicsShapeInfo` | `float CapsuleRadius = 0.3f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2279 |
| `CapsuleRadius` | `RagdollBone` | `float CapsuleRadius = 0.1f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 165 |
| `CapsuleRadius` | `SerializedShape` | `float CapsuleRadius` | `YamaEngine/Physics/PhysicsSerialization.cs` | 215 |
| `CapsuleRadius` | `WindAffectedBody` | `float CapsuleRadius` | `YamaEngine/Physics/WindFieldSystem.cs` | 299 |
| `CapsuleShape` | `CapsuleShape` | `CapsuleShape(float radius, float height)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1226 |
| `CapsuleShapeData` | `CapsuleShapeData` | `CapsuleShapeData(PhysicsVector3 pointA, PhysicsVector3 pointB, float radius)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1594 |
| `Caustics` | `EnhancedFluidSystem` | `CausticsApproximator Caustics` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 338 |
| `CausticsApproximator` | `CausticsApproximator` | `CausticsApproximator(int gridSize = 64)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 231 |
| `CellCount` | `ParticleSpatialGrid` | `int CellCount` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 421 |
| `CellCount` | `SpatialHash` | `int CellCount` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1190 |
| `CellCount` | `SpatialHashGrid` | `int CellCount` | `YamaEngine/Physics/BroadphaseReal.cs` | 876 |
| `CellSize` | `HeightfieldShape` | `float CellSize` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1727 |
| `CellSize` | `ParticleSpatialGrid` | `float CellSize` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 422 |
| `CellSize` | `RippleField` | `float CellSize` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 87 |
| `CellSize` | `SpatialHash` | `float CellSize` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1189 |
| `Center` | `AABB` | `Vector3 Center` | `YamaEngine/Physics/BroadphaseSystem.cs` | 56 |
| `Center` | `AABBShape` | `PhysicsVector3 Center` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1485 |
| `Center` | `ClothCollider` | `Vector3 Center` | `YamaEngine/Physics/UnityClothSystem.cs` | 88 |
| `Center` | `ColliderComponent` | `Vector3 Center` | `YamaEngine/Physics/UnityColliderSystem.cs` | 53 |
| `Center` | `DestructibleChunk` | `Vector3 Center` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 611 |
| `Center` | `ForceFieldShape` | `Vector3 Center` | `YamaEngine/Physics/ForceFieldSystem.cs` | 102 |
| `Center` | `OBBShape` | `PhysicsVector3 Center` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1524 |
| `Center` | `PhysicsFieldVolume` | `Vector3 Center` | `YamaEngine/Physics/PhysicsField.cs` | 129 |
| `Center` | `SphereShapeData` | `PhysicsVector3 Center` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1578 |
| `Center` | `ZoneEffect` | `Vector3 Center` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2109 |
| `CenterOfMass` | `BodyDebugData` | `Vector3 CenterOfMass` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2202 |
| `CenterOfMass` | `Fragment` | `Vector3 CenterOfMass` | `YamaEngine/Physics/DestructionSystem.cs` | 38 |
| `CenterOfMass` | `MassProperties` | `Vector3 CenterOfMass` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 430 |
| `CenterOfMass` | `RigidbodyComponent` | `Vector3 CenterOfMass` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 208 |
| `CenterOfMass` | `SelectedBodyInfo` | `Vector3 CenterOfMass` | `YamaEngine/Physics/PhysicsDebugger.cs` | 354 |
| `Channel` | `HitResult` | `int BodyId, ShapeIndex; public CollisionChannel Channel` | `YamaEngine/Physics/PhysicsSystem.cs` | 29 |
| `Character` | `PhysicsLayers` | `const ushort Character = 1 << 1` | `YamaEngine/Physics/PhysicsLayers.cs` | 19 |
| `CharacterControllerReal` | `CharacterControllerReal` | `CharacterControllerReal(PhysicsWorld world, CharacterControllerConfig config = default)` | `YamaEngine/Physics/CharacterControllerReal.cs` | 151 |
| `CharacterControllerSystem` | `CharacterControllerSystem` | `CharacterControllerSystem() : this(CharacterConfig.Default)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 541 |
| `CharacterControllerSystem` | `CharacterControllerSystem` | `CharacterControllerSystem(CharacterConfig config)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 544 |
| `CharacterEventQueue` | `CharacterEventQueue` | `CharacterEventQueue(int maxEvents = 64)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2007 |
| `CharacterHandle` | `CharacterHandle` | `CharacterHandle(IntPtr v)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 303 |
| `CharacterMoveResult` | `CharacterMoveResult` | `CharacterMoveResult()` | `YamaEngine/Physics/CharacterControllerReal.cs` | 107 |
| `CharacterStateHistory` | `CharacterStateHistory` | `CharacterStateHistory(int maxSize = 120)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2327 |
| `CharacterStateSnapshot` | `CharacterStateSnapshot` | `CharacterStateSnapshot(Vector3 pos, Quaternion rot, Vector3 vel,` | `YamaEngine/Physics/CharacterController.cs` | 124 |
| `Charges` | `ParticleData` | `float[] Charges` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 213 |
| `ChassisBody` | `VehiclePhysicsSystem` | `BodyHandle ChassisBody` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 139 |
| `CheckBreak` | `Constraint` | `virtual void CheckBreak()` | `YamaEngine/Physics/Constraints.cs` | 153 |
| `CheckBreak` | `PhysicsJoint` | `bool CheckBreak()` | `YamaEngine/Physics/ConstraintSystem.cs` | 114 |
| `CheckBreak` | `RagdollJoint` | `bool CheckBreak(Vector3 force, Vector3 torque)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 465 |
| `CheckSleep` | `UnityClothSimulator` | `bool CheckSleep(float dt)` | `YamaEngine/Physics/UnityClothSystem.cs` | 394 |
| `CheckStressFracture` | `DestructionSystem` | `bool CheckStressFracture(int bodyId)` | `YamaEngine/Physics/DestructionSystem.cs` | 319 |
| `Children` | `ColliderComponent` | `List<ColliderComponent>? Children` | `YamaEngine/Physics/UnityColliderSystem.cs` | 86 |
| `Children` | `CompositeShape` | `List<(Shape Shape, PhysicsTransform LocalTransform)> Children = new List<(Shape, PhysicsTransform)>()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2486 |
| `Choppiness` | `WaveGenerator` | `float Choppiness` | `YamaEngine/Physics/BuoyancySystem.cs` | 1158 |
| `ChunkCount` | `FractureRequest` | `int ChunkCount = 8` | `YamaEngine/Physics/DestructibleSystem.cs` | 79 |
| `ChunkCount` | `FractureResult` | `int ChunkCount` | `YamaEngine/Physics/DestructibleSystem.cs` | 106 |
| `ChunkFriction` | `DestructibleMaterial` | `float ChunkFriction = 0.6f` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 593 |
| `ChunkRestitution` | `DestructibleMaterial` | `float ChunkRestitution = 0.2f` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 595 |
| `Clear` | `BroadphaseSystem` | `void Clear()` | `YamaEngine/Physics/BroadphaseSystem.cs` | 484 |
| `Clear` | `BroadphaseSystem` | `void Clear()` | `YamaEngine/Physics/BroadphaseSystem.cs` | 881 |
| `Clear` | `BroadphaseSystem` | `void Clear()` | `YamaEngine/Physics/BroadphaseSystem.cs` | 967 |
| `Clear` | `BroadphaseSystem` | `void Clear()` | `YamaEngine/Physics/BroadphaseSystem.cs` | 1076 |
| `Clear` | `CharacterControllerManager` | `void Clear()` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1666 |
| `Clear` | `CharacterEventQueue` | `void Clear()` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2024 |
| `Clear` | `CharacterStateHistory` | `void Clear()` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2372 |
| `Clear` | `CharacterZoneManager` | `void Clear()` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2130 |
| `Clear` | `ChunkState` | `void Clear()` | `YamaEngine/Physics/DestructibleSystem.cs` | 632 |
| `Clear` | `CollisionEventSystem` | `void Clear()` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 378 |
| `Clear` | `ConstraintData` | `void Clear()` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 191 |
| `Clear` | `DynamicAABBTree` | `void Clear()` | `YamaEngine/Physics/BroadphaseReal.cs` | 68 |
| `Clear` | `EPAMesh` | `void Clear()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1233 |
| `Clear` | `FluidSimulationSystem` | `void Clear()` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 228 |
| `Clear` | `ForceRegistry` | `void Clear()` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 679 |
| `Clear` | `GJKSimplex` | `void Clear()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 809 |
| `Clear` | `JacobianSolver` | `void Clear()` | `YamaEngine/Physics/ConstraintSystem.cs` | 1215 |
| `Clear` | `ParticleConstraintSystem` | `void Clear()` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1436 |
| `Clear` | `ParticleSpatialGrid` | `void Clear()` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 437 |
| `Clear` | `PersistentContactManager` | `void Clear()` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 201 |
| `Clear` | `PhysXWorld` | `void Clear()` | `YamaEngine/Physics/PhysXIntegration.cs` | 442 |
| `Clear` | `PhysicsDebugger` | `void Clear()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2119 |
| `Clear` | `PhysicsIsland` | `void Clear()` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 237 |
| `Clear` | `PhysicsMaterialTable` | `void Clear()` | `YamaEngine/Physics/PhysicsMaterial.cs` | 588 |
| `Clear` | `PhysicsProfiler` | `void Clear()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 534 |
| `Clear` | `PhysicsRenderBridge` | `void Clear()` | `YamaEngine/Physics/PhysicsRenderBridge.cs` | 78 |
| `Clear` | `PhysicsSceneInstance` | `void Clear()` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 189 |
| `Clear` | `PhysicsWorldReal` | `void Clear()` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 165 |
| `Clear` | `RagdollManager` | `void Clear()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1910 |
| `Clear` | `RippleField` | `void Clear()` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 198 |
| `Clear` | `RopeSimulationSystem` | `void Clear()` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 486 |
| `Clear` | `SceneCollisionFilter` | `void Clear()` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 242 |
| `Clear` | `ShapeContainer` | `void Clear()` | `YamaEngine/Physics/ShapeDatabase.cs` | 938 |
| `Clear` | `ShapeDatabase` | `void Clear()` | `YamaEngine/Physics/ShapeDatabase.cs` | 137 |
| `Clear` | `SleepManager` | `void Clear()` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1893 |
| `Clear` | `SoftBodySystem` | `void Clear()` | `YamaEngine/Physics/SoftBodySystem.cs` | 546 |
| `Clear` | `SpatialHash` | `void Clear()` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1306 |
| `Clear` | `SpatialHashGrid` | `void Clear()` | `YamaEngine/Physics/BroadphaseReal.cs` | 869 |
| `Clear` | `UnityClothSystemManager` | `void Clear()` | `YamaEngine/Physics/UnityClothSystem.cs` | 626 |
| `Clear` | `VegetationWindSystem` | `void Clear()` | `YamaEngine/Physics/WindFieldSystem.cs` | 972 |
| `ClearAll` | `PhysicsFieldSystem` | `void ClearAll()` | `YamaEngine/Physics/PhysicsField.cs` | 1258 |
| `ClearAll` | `PhysicsSceneManager` | `void ClearAll()` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 364 |
| `ClearCache` | `ColliderSystem` | `void ClearCache()` | `YamaEngine/Physics/UnityColliderSystem.cs` | 267 |
| `ClearCache` | `CollisionDispatcher` | `void ClearCache()` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1055 |
| `ClearCcdEnabled` | `ContinuousCollisionDetector` | `void ClearCcdEnabled()` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 211 |
| `ClearColliders` | `UnityClothSimulator` | `void ClearColliders()` | `YamaEngine/Physics/UnityClothSystem.cs` | 360 |
| `ClearConstraints` | `PBDSolver` | `void ClearConstraints()` | `YamaEngine/Physics/PBDSolver.cs` | 442 |
| `ClearContactManifolds` | `PhysicsWorld` | `void ClearContactManifolds()` | `YamaEngine/Physics/PhysicsWorld.cs` | 526 |
| `ClearEmitters` | `ParticlePhysicsSystem` | `void ClearEmitters()` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 592 |
| `ClearEvents` | `ContinuousCollisionDetector` | `void ClearEvents()` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 756 |
| `ClearFields` | `VelocityApplicationMode` | `void ClearFields()` | `YamaEngine/Physics/PhysicsField.cs` | 972 |
| `ClearForces` | `PipelineStats` | `void ClearForces()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1573 |
| `ClearForces` | `RigidBody` | `void ClearForces()` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 258 |
| `ClearFragments` | `DestructionSystem` | `void ClearFragments()` | `YamaEngine/Physics/DestructionSystem.cs` | 456 |
| `ClearParticles` | `ParticlePhysicsSystem` | `void ClearParticles()` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 647 |
| `ClearPersistent` | `PhysicsDebugger` | `void ClearPersistent()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1012 |
| `ClearRigidColliders` | `SoftBodyPhysicsSystem` | `void ClearRigidColliders()` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 153 |
| `ClearSelection` | `PhysicsDebugger` | `void ClearSelection()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1099 |
| `ClearSources` | `MagnetismSystem` | `void ClearSources()` | `YamaEngine/Physics/MagnetismSystem.cs` | 364 |
| `ClearStress` | `DestructionSystem` | `void ClearStress(int bodyId)` | `YamaEngine/Physics/DestructionSystem.cs` | 326 |
| `ClearTarget` | `AICharacterController` | `void ClearTarget()` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2244 |
| `ClearWarnings` | `PerformanceWarningSystem` | `void ClearWarnings()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 733 |
| `ClearWaves` | `WaveGenerator` | `void ClearWaves()` | `YamaEngine/Physics/BuoyancySystem.cs` | 1172 |
| `ClearWindZones` | `WindFieldSystem` | `void ClearWindZones()` | `YamaEngine/Physics/WindFieldSystem.cs` | 531 |
| `ClimbSpeed` | `CharacterConfig` | `float ClimbSpeed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 197 |
| `ClipConvexHullWithAABB` | `DestructionSystem` | `Vector3[] ClipConvexHullWithAABB(Vector3[] vertices, Vector3 min, Vector3 max)` | `YamaEngine/Physics/DestructionSystem.cs` | 372 |
| `ClipConvexHullWithPlane` | `DestructionSystem` | `Vector3[] ClipConvexHullWithPlane(Vector3[] vertices, Vector3 planePoint, Vector3 planeNormal)` | `YamaEngine/Physics/DestructionSystem.cs` | 341 |
| `Clone` | `DebugDrawConfig` | `DebugDrawConfig Clone()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 298 |
| `Clone` | `PhysicsMaterial` | `PhysicsMaterial Clone()` | `YamaEngine/Physics/PhysicsMaterial.cs` | 341 |
| `ClosestPoint` | `AABBShape` | `PhysicsVector3 ClosestPoint(PhysicsVector3 p)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1496 |
| `ClosestPoint` | `OBBShape` | `PhysicsVector3 ClosestPoint(PhysicsVector3 p)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1567 |
| `ClosestPointOnAABB` | `ShapeQuery` | `static Vector3 ClosestPointOnAABB(Vector3 point, Vector3 min, Vector3 max)` | `YamaEngine/Physics/ShapeDatabase.cs` | 794 |
| `ClosestPointOnSegment` | `CollisionDispatcher` | `static Vector3 ClosestPointOnSegment(Vector3 point, Vector3 a, Vector3 b)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 995 |
| `ClosestPointOnTriangle` | `CollisionUtils` | `static Vector3 ClosestPointOnTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c)` | `YamaEngine/Physics/PhysicsSystem.cs` | 140 |
| `ClosestPointToOrigin` | `NarrowphaseSystem` | `Vector3 ClosestPointToOrigin()` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 678 |
| `ClosestPointsSegmentSegment` | `CollisionDispatcher` | `static void ClosestPointsSegmentSegment(` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1007 |
| `ClosestToOrigin` | `GJKSimplex` | `bool ClosestToOrigin(out PhysicsVector3 closest, out PhysicsVector3 direction)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 841 |
| `ClothGPUSimulator` | `ClothGPUSimulator` | `ClothGPUSimulator(RHIDevice device, int particleCount, int springCount)` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 451 |
| `ClothPBDConstraint` | `ClothPBDConstraint` | `ClothPBDConstraint(int a, int b, float restLength, float stiffness, ClothPBDConstraintType type, float tearThreshold = float.MaxValue)` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 65 |
| `ClothSimulator` | `ClothSimulator` | `ClothSimulator(ClothConfig config)` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 180 |
| `Cobalt` | `MagneticMaterials` | `static MagneticBody Cobalt` | `YamaEngine/Physics/MagnetismSystem.cs` | 897 |
| `CollectDebugDraw` | `BuoyancyDebugExtensions` | `static void CollectDebugDraw(this BuoyancySystem system, List<BuoyancyDebugDraw> output)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1269 |
| `CollectDebugDraw` | `RagdollDebugExtensions` | `static void CollectDebugDraw(this RagdollPhysicsSystem ragdoll, List<RagdollDebugDraw> output)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1945 |
| `CollectJointDebugDraw` | `RagdollDebugExtensions` | `static void CollectJointDebugDraw(this RagdollPhysicsSystem ragdoll, List<(Vector3 a, Vector3 b)> output)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1964 |
| `CollectVisualizationData` | `WindFieldSystem` | `void CollectVisualizationData(List<WindVisualizationData> output, Vector3 sampleCenter,` | `YamaEngine/Physics/WindFieldSystem.cs` | 885 |
| `CollideWithBox` | `SoftBodyRigidbodyCollider` | `void CollideWithBox(Vector3 boxCenter, Vector3 boxHalfExtents, Quaternion boxRotation)` | `YamaEngine/Physics/SoftBodySystem.cs` | 614 |
| `CollideWithCapsule` | `RopeSimulationSystem` | `void CollideWithCapsule(Vector3 p0, Vector3 p1, float radius, float friction = 0.2f)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 518 |
| `CollideWithPlane` | `RopeSimulationSystem` | `void CollideWithPlane(Vector3 point, Vector3 normal, float friction = 0.2f)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 539 |
| `CollideWithPlane` | `SoftBodyRigidbodyCollider` | `void CollideWithPlane(Vector3 planePoint, Vector3 planeNormal, float friction = 0.3f)` | `YamaEngine/Physics/SoftBodySystem.cs` | 598 |
| `CollideWithSphere` | `RopeSimulationSystem` | `void CollideWithSphere(Vector3 center, float radius, float friction = 0.2f)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 497 |
| `CollideWithSphere` | `SoftBodyRigidbodyCollider` | `void CollideWithSphere(Vector3 sphereCenter, float sphereRadius, float friction = 0.3f)` | `YamaEngine/Physics/SoftBodySystem.cs` | 580 |
| `ColliderHalfExtents` | `RagdollBoneConfig` | `PhysicsVector3 ColliderHalfExtents` | `YamaEngine/Physics/RagdollSystem.cs` | 57 |
| `ColliderOffset` | `RagdollBone` | `PhysicsVector3 ColliderOffset = PhysicsVector3.Zero` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 124 |
| `ColliderOffset` | `RagdollBoneConfig` | `PhysicsVector3 ColliderOffset` | `YamaEngine/Physics/RagdollSystem.cs` | 63 |
| `ColliderScale` | `RagdollConfig` | `float ColliderScale = 1f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 523 |
| `ColliderShape` | `RagdollBone` | `BoneColliderShape ColliderShape = BoneColliderShape.Capsule` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 118 |
| `ColliderShape` | `RagdollBoneConfig` | `BoneColliderShape ColliderShape` | `YamaEngine/Physics/RagdollSystem.cs` | 54 |
| `Colliders` | `UnityClothComponent` | `List<ClothCollider>? Colliders` | `YamaEngine/Physics/UnityClothSystem.cs` | 213 |
| `CollisionCenter` | `ClothComponent` | `Vector3 CollisionCenter` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 154 |
| `CollisionCenter` | `ClothGPUSimulator` | `Vector3 CollisionCenter` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 443 |
| `CollisionChecks` | `ParticlePhysicsSystem` | `int CollisionChecks` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 546 |
| `CollisionDetector` | `CollisionDispatcher` | `delegate void CollisionDetector(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 260 |
| `CollisionDispatcher` | `CollisionDispatcher` | `CollisionDispatcher()` | `YamaEngine/Physics/CollisionDispatcher.cs` | 146 |
| `CollisionEnabled` | `PhysicsJoint` | `bool CollisionEnabled` | `YamaEngine/Physics/ConstraintSystem.cs` | 89 |
| `CollisionEventFilterCallback` | `CollisionEvent` | `delegate bool CollisionEventFilterCallback(in CollisionEvent evt)` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 107 |
| `CollisionFilter` | `CollisionFilter` | `CollisionFilter(int layer, int mask, int group = 0)` | `YamaEngine/Physics/BroadphaseReal.cs` | 950 |
| `CollisionFilter` | `CollisionFilter` | `CollisionFilter(CollisionChannel channel)` | `YamaEngine/Physics/BroadphaseReal.cs` | 956 |
| `CollisionFilter` | `CollisionFilter` | `static readonly CollisionFilter Default = new CollisionFilter(1, unchecked((int)0xFFFFFFFF), 0)` | `YamaEngine/Physics/BroadphaseReal.cs` | 964 |
| `CollisionFilterMatrix` | `CollisionFilterMatrix` | `CollisionFilterMatrix(int numLayers)` | `YamaEngine/Physics/BroadphaseReal.cs` | 998 |
| `CollisionGroup` | `RagdollBone` | `int CollisionGroup` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 183 |
| `CollisionGroup` | `RigidBody` | `int CollisionGroup` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 108 |
| `CollisionGroup` | `ShapeInstance` | `int CollisionGroup = 1` | `YamaEngine/Physics/ShapeDatabase.cs` | 870 |
| `CollisionGroups` | `ParticleData` | `int[] CollisionGroups` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 207 |
| `CollisionLayer` | `BodyDebugData` | `int CollisionLayer` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2205 |
| `CollisionLayer` | `BodyDesc` | `int CollisionLayer` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1206 |
| `CollisionLayer` | `CharacterConfig` | `ushort CollisionLayer` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 173 |
| `CollisionLayer` | `PhysicsBodyInfo` | `ushort CollisionLayer = 1` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2264 |
| `CollisionLayer` | `RagdollBone` | `int CollisionLayer = 1` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 136 |
| `CollisionLayer` | `RagdollBoneConfig` | `int CollisionLayer` | `YamaEngine/Physics/RagdollSystem.cs` | 78 |
| `CollisionLayer` | `RigidBody` | `int CollisionLayer` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 106 |
| `CollisionLayer` | `SelectedBodyInfo` | `int CollisionLayer` | `YamaEngine/Physics/PhysicsDebugger.cs` | 345 |
| `CollisionLayer` | `SerializedBody` | `ushort CollisionLayer = 1` | `YamaEngine/Physics/PhysicsSerialization.cs` | 302 |
| `CollisionMask` | `BodyDebugData` | `int CollisionMask` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2206 |
| `CollisionMask` | `BodyDesc` | `int CollisionMask` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1207 |
| `CollisionMask` | `CharacterConfig` | `ushort CollisionMask` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 176 |
| `CollisionMask` | `CharacterSettings` | `ushort CollisionMask = 0xFFFF` | `YamaEngine/Physics/CharacterController.cs` | 86 |
| `CollisionMask` | `PhysicsBodyInfo` | `ushort CollisionMask = 0xFFFF` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2265 |
| `CollisionMask` | `RagdollBone` | `int CollisionMask = ~0` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 184 |
| `CollisionMask` | `RagdollBoneConfig` | `int CollisionMask` | `YamaEngine/Physics/RagdollSystem.cs` | 81 |
| `CollisionMask` | `RigidBody` | `int CollisionMask` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 107 |
| `CollisionMask` | `SelectedBodyInfo` | `int CollisionMask` | `YamaEngine/Physics/PhysicsDebugger.cs` | 346 |
| `CollisionMask` | `SerializedBody` | `ushort CollisionMask = 0xFFFF` | `YamaEngine/Physics/PhysicsSerialization.cs` | 303 |
| `CollisionMask` | `ShapeInstance` | `int CollisionMask = ~0` | `YamaEngine/Physics/ShapeDatabase.cs` | 871 |
| `CollisionPBDConstraint` | `CollisionPBDConstraint` | `CollisionPBDConstraint(int a, int b, float sumRadius, float stiffness = 1.0f)` | `YamaEngine/Physics/PBDSolver.cs` | 137 |
| `CollisionRadius` | `ClothConfig` | `float CollisionRadius = 0.3f` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 127 |
| `CollisionRadius` | `ClothGPUSimulator` | `float CollisionRadius` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 444 |
| `CollisionRadius` | `ParticleSystemConfig` | `float CollisionRadius` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 88 |
| `CollisionShape` | `RigidBody` | `Shape CollisionShape` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 98 |
| `CollisionSubSteps` | `PhysicsSceneConfig` | `int CollisionSubSteps` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 31 |
| `CollisionTest` | `ShapeCollisionDispatcher` | `delegate bool CollisionTest(Shape a, PhysicsTransform tA, Shape b, PhysicsTransform tB,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2545 |
| `Collisions` | `CharacterControllerSystem` | `IReadOnlyList<CharacterCollisionInfo> Collisions` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 534 |
| `Collisions` | `CharacterOutput` | `List<CharacterCollisionInfo> Collisions` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 432 |
| `CollisionsFound` | `ParticlePhysicsSystem` | `int CollisionsFound` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 547 |
| `Color` | `DebugText` | `Vector4 Color` | `YamaEngine/Physics/PhysicsDebugger.cs` | 176 |
| `Color` | `DebugVertex` | `Vector4 Color` | `YamaEngine/Physics/PhysicsDebugger.cs` | 151 |
| `Color` | `GizmoArrow` | `Vector4 Color` | `YamaEngine/Physics/ForceFieldSystem.cs` | 908 |
| `Color` | `GizmoLine` | `Vector4 Color` | `YamaEngine/Physics/ForceFieldSystem.cs` | 895 |
| `Color` | `RagdollDebugDraw` | `Vector4 Color` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1934 |
| `ColorByIsland` | `DebugDrawConfig` | `bool ColorByIsland = false;         // 按岛屿着色` | `YamaEngine/Physics/PhysicsDebugger.cs` | 291 |
| `ColorByMass` | `DebugDrawConfig` | `bool ColorByMass = false;           // 按质量着色` | `YamaEngine/Physics/PhysicsDebugger.cs` | 293 |
| `ColorBySpeed` | `DebugDrawConfig` | `bool ColorBySpeed = false;          // 按速度着色` | `YamaEngine/Physics/PhysicsDebugger.cs` | 292 |
| `Colors` | `ParticleData` | `Vector3[] Colors` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 204 |
| `Cols` | `ClothConfig` | `int Cols = 20` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 101 |
| `Columns` | `UnityClothSettings` | `int Columns = 10` | `YamaEngine/Physics/UnityClothSystem.cs` | 150 |
| `Combine` | `MassProperties` | `static MassProperties Combine(ReadOnlySpan<MassProperties> parts, ReadOnlySpan<Vector3> positions)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 447 |
| `CombineFriction` | `PhysicsMaterial` | `static float CombineFriction(PhysicsMaterial a, PhysicsMaterial b)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 128 |
| `CombineRestitution` | `PhysicsMaterial` | `static float CombineRestitution(PhysicsMaterial a, PhysicsMaterial b)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 144 |
| `CombineRollingFriction` | `PhysicsMaterial` | `static float CombineRollingFriction(PhysicsMaterial a, PhysicsMaterial b)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 152 |
| `CombineStaticFriction` | `PhysicsMaterial` | `static float CombineStaticFriction(PhysicsMaterial a, PhysicsMaterial b)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 136 |
| `CombinedFrictionCombine` | `ContactMaterialParams` | `PhysicsMaterialCombineMode CombinedFrictionCombine` | `YamaEngine/Physics/PhysicsMaterial.cs` | 387 |
| `CombinedRestitutionCombine` | `ContactMaterialParams` | `PhysicsMaterialCombineMode CombinedRestitutionCombine` | `YamaEngine/Physics/PhysicsMaterial.cs` | 389 |
| `Commit` | `PhysicsJobBatch` | `void Commit()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 723 |
| `Compact` | `SerializationOptions` | `static SerializationOptions Compact` | `YamaEngine/Physics/PhysicsSerialization.cs` | 106 |
| `CompareSnapshots` | `PhysicsDebugger` | `static string CompareSnapshots(DebugSnapshot a, DebugSnapshot b)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1975 |
| `CompareTo` | `BroadphaseSystem` | `int CompareTo(SAPEntry other)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 875 |
| `ComplianceRate` | `PerformanceTargetChecker` | `double ComplianceRate` | `YamaEngine/Physics/PhysicsProfiler.cs` | 953 |
| `CompoundChildren` | `PhysicsShapeInfo` | `List<PhysicsSubShapeInfo>? CompoundChildren` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2290 |
| `CompoundChildren` | `SerializedShape` | `List<SerializedSubShape>? CompoundChildren` | `YamaEngine/Physics/PhysicsSerialization.cs` | 226 |
| `CompoundDispatch` | `CollisionDispatcher` | `static void CompoundDispatch(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 921 |
| `Compress` | `SerializationOptions` | `bool Compress = false` | `YamaEngine/Physics/PhysicsSerialization.cs` | 60 |
| `Compression` | `RaycastSuspension` | `float Compression` | `YamaEngine/Physics/VehiclePhysics.cs` | 171 |
| `CompressionVelocity` | `RaycastSuspension` | `float CompressionVelocity` | `YamaEngine/Physics/VehiclePhysics.cs` | 174 |
| `Compute` | `VehicleAerodynamics` | `(Vector3 drag, float downforce) Compute(Vector3 velocity, Vector3 up)` | `YamaEngine/Physics/VehiclePhysics.cs` | 770 |
| `ComputeAABB` | `CollisionMeshData` | `Assets.AABB ComputeAABB()` | `YamaEngine/Physics/CollisionBaker.cs` | 397 |
| `ComputeAABB` | `CompositeShape` | `override AABBShape ComputeAABB(PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2493 |
| `ComputeAABB` | `ConvexMeshShape` | `override AABBShape ComputeAABB(PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2277 |
| `ComputeAABB` | `HeightFieldShape` | `override AABBShape ComputeAABB(PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2338 |
| `ComputeAABB` | `RealBoxShape` | `override AABBShape ComputeAABB(PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2208 |
| `ComputeAABB` | `RealCapsuleShape` | `override AABBShape ComputeAABB(PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2417 |
| `ComputeAABB` | `RealPlaneShape` | `override AABBShape ComputeAABB(PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2464 |
| `ComputeAABB` | `RealSphereShape` | `override AABBShape ComputeAABB(PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2181 |
| `ComputeAABB` | `Shape` | `virtual AABBShape ComputeAABB(PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2144 |
| `ComputeAABB` | `TriangleShape` | `override AABBShape ComputeAABB(PhysicsTransform transform)` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 1200 |
| `ComputeAabbAabbToi` | `ContinuousCollisionDetector` | `CcdResult ComputeAabbAabbToi(` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 520 |
| `ComputeBounds` | `CollisionShape` | `AABB ComputeBounds(Vector3 position, Quaternion rotation)` | `YamaEngine/Physics/CollisionBaker.cs` | 137 |
| `ComputeBoxInertia` | `ShapeDatabase` | `static Matrix4x4 ComputeBoxInertia(Vector3 halfExtents, float mass)` | `YamaEngine/Physics/ShapeDatabase.cs` | 395 |
| `ComputeCapsuleInertia` | `ShapeDatabase` | `static Matrix4x4 ComputeCapsuleInertia(float radius, float halfHeight, float mass)` | `YamaEngine/Physics/ShapeDatabase.cs` | 405 |
| `ComputeCenterOfMass` | `RigidBodyDynamics` | `static Vector3 ComputeCenterOfMass(ReadOnlySpan<Vector3> positions, ReadOnlySpan<float> masses)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 383 |
| `ComputeCentripetalForce` | `RigidBodyDynamics` | `static Vector3 ComputeCentripetalForce(float mass, Vector3 velocity, Vector3 centerToBody)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 347 |
| `ComputeCmd` | `ClothSystem` | `RHICommandList? ComputeCmd` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 813 |
| `ComputeCompoundInertia` | `ShapeDatabase` | `static Matrix4x4 ComputeCompoundInertia(CompoundShape compound, float mass)` | `YamaEngine/Physics/ShapeDatabase.cs` | 465 |
| `ComputeConstraintError` | `JacobianSolver` | `static float ComputeConstraintError(` | `YamaEngine/Physics/ConstraintSystem.cs` | 1254 |
| `ComputeContact` | `PhysicsMaterial` | `static ContactMaterialParams ComputeContact(PhysicsMaterial a, PhysicsMaterial b)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 161 |
| `ComputeConvexHullInertia` | `ShapeDatabase` | `static Matrix4x4 ComputeConvexHullInertia(ConvexHullShape hull, float mass)` | `YamaEngine/Physics/ShapeDatabase.cs` | 430 |
| `ComputeConvexMesh` | `InertiaTensorComputer` | `static PhysicsMatrix3x3 ComputeConvexMesh(` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 662 |
| `ComputeDiff` | `PhysicsSerializer` | `SceneDiff ComputeDiff(PhysicsSceneData a, PhysicsSceneData b)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2133 |
| `ComputeFieldAt` | `MagnetismSystem` | `Vector3 ComputeFieldAt(Vector3 point)` | `YamaEngine/Physics/MagnetismSystem.cs` | 518 |
| `ComputeFluidForces` | `EnhancedFluidSystem` | `(Vector3 buoyancyForce, Vector3 dragForce) ComputeFluidForces(` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 733 |
| `ComputeForces` | `ForceComputer` | `static void ComputeForces(` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 321 |
| `ComputeGenericToi` | `ContinuousCollisionDetector` | `CcdResult ComputeGenericToi(` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 627 |
| `ComputeGravityForce` | `RigidBodyDynamics` | `static Vector3 ComputeGravityForce(float mass, Vector3 gravity, float gravityScale = 1f)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 311 |
| `ComputeHollowSphere` | `InertiaTensorComputer` | `static PhysicsMatrix3x3 ComputeHollowSphere(float innerRadius, float outerRadius, float mass)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 646 |
| `ComputeInertia` | `RagdollBone` | `void ComputeInertia()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 228 |
| `ComputeInertia` | `Shape` | `object ComputeInertia(params object[] __args)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2159 |
| `ComputeInertia` | `Shape` | `virtual Matrix4x4 ComputeInertia(float mass)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2162 |
| `ComputeInertia` | `ShapeDatabase` | `static Matrix4x4 ComputeInertia(ICollisionShape shape, float mass)` | `YamaEngine/Physics/ShapeDatabase.cs` | 359 |
| `ComputeInertiaTensor` | `ShapeDatabase` | `Matrix4x4 ComputeInertiaTensor(ShapeId id, float mass)` | `YamaEngine/Physics/ShapeDatabase.cs` | 351 |
| `ComputeInverseInertia` | `InertiaTransform` | `static PhysicsMatrix3x3 ComputeInverseInertia(PhysicsMatrix3x3 inertia)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 748 |
| `ComputeKineticEnergy` | `RigidBody` | `float ComputeKineticEnergy()` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 269 |
| `ComputeLateralForce` | `PacejkaTireModel` | `readonly float ComputeLateralForce(float slipAngleRad)` | `YamaEngine/Physics/VehiclePhysics.cs` | 135 |
| `ComputeLinearDragForce` | `RigidBodyDynamics` | `static Vector3 ComputeLinearDragForce(Vector3 velocity, float dragCoefficient)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 330 |
| `ComputeLongitudinalForce` | `PacejkaTireModel` | `readonly float ComputeLongitudinalForce(float slipRatio)` | `YamaEngine/Physics/VehiclePhysics.cs` | 128 |
| `ComputeMeshInertia` | `ShapeDatabase` | `static Matrix4x4 ComputeMeshInertia(MeshShape mesh, float mass)` | `YamaEngine/Physics/ShapeDatabase.cs` | 458 |
| `ComputeNormal` | `HeightFieldShape` | `PhysicsVector3 ComputeNormal(float x, float z)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2392 |
| `ComputeOptimalSubsteps` | `PhysicsOptimizationSystem` | `int ComputeOptimalSubsteps(float dt, float maxVelocity, float minBodySize)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1169 |
| `ComputeOptimalTimestep` | `PhysicsOptimizationSystem` | `float ComputeOptimalTimestep(float targetFps, float maxVelocity,` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1151 |
| `ComputePositionCorrection` | `StabilityParams` | `Vector3 ComputePositionCorrection(` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1416 |
| `ComputeQuadraticDragForce` | `RigidBodyDynamics` | `static Vector3 ComputeQuadraticDragForce(Vector3 velocity, float dragCoefficient)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 339 |
| `ComputeRelativeVelocityAtPoint` | `RigidBodyDynamics` | `static Vector3 ComputeRelativeVelocityAtPoint(` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 370 |
| `ComputeSolidBox` | `InertiaTensorComputer` | `static PhysicsMatrix3x3 ComputeSolidBox(PhysicsVector3 halfExtents, float mass)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 578 |
| `ComputeSolidCapsule` | `InertiaTensorComputer` | `static PhysicsMatrix3x3 ComputeSolidCapsule(float radius, float halfHeight, float mass)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 616 |
| `ComputeSolidCylinder` | `InertiaTensorComputer` | `static PhysicsMatrix3x3 ComputeSolidCylinder(float radius, float height, float mass)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 602 |
| `ComputeSolidSphere` | `InertiaTensorComputer` | `static PhysicsMatrix3x3 ComputeSolidSphere(float radius, float mass)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 589 |
| `ComputeSphereAabbToi` | `ContinuousCollisionDetector` | `CcdResult ComputeSphereAabbToi(` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 417 |
| `ComputeSphereInertia` | `ShapeDatabase` | `static Matrix4x4 ComputeSphereInertia(float radius, float mass)` | `YamaEngine/Physics/ShapeDatabase.cs` | 388 |
| `ComputeSpherePlaneToi` | `ContinuousCollisionDetector` | `CcdResult ComputeSpherePlaneToi(` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 331 |
| `ComputeSphereSphereToi` | `ContinuousCollisionDetector` | `CcdResult ComputeSphereSphereToi(` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 221 |
| `ComputeSpringForce` | `RigidBodyDynamics` | `static Vector3 ComputeSpringForce(Vector3 displacement, Vector3 relativeVelocity,` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 320 |
| `ComputeSubstepCount` | `ContinuousCollisionDetector` | `int ComputeSubstepCount(float dt, float maxVelocity, float minBodySize)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 698 |
| `ComputeSubsteps` | `AdaptiveSubstepper` | `int ComputeSubsteps(PhysicsWorld world, float dt)` | `YamaEngine/Physics/Innovations/AdaptiveSubstepper.cs` | 49 |
| `ComputeVelocityMagnitudeSq` | `RigidBody` | `float ComputeVelocityMagnitudeSq()` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 279 |
| `ComputeVolume` | `CompositeShape` | `override float ComputeVolume()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2521 |
| `ComputeVolume` | `ConvexMeshShape` | `override float ComputeVolume()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2305 |
| `ComputeVolume` | `HeightFieldShape` | `override float ComputeVolume()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2364 |
| `ComputeVolume` | `RealBoxShape` | `override float ComputeVolume()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2231 |
| `ComputeVolume` | `RealCapsuleShape` | `override float ComputeVolume()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2443 |
| `ComputeVolume` | `RealPlaneShape` | `override float ComputeVolume()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2480 |
| `ComputeVolume` | `RealSphereShape` | `override float ComputeVolume()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2196 |
| `ComputeVolume` | `Shape` | `virtual float ComputeVolume()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2148 |
| `ComputeVolume` | `ShapeDatabase` | `static float ComputeVolume(ICollisionShape shape)` | `YamaEngine/Physics/ShapeDatabase.cs` | 378 |
| `ComputeVolume` | `TriangleShape` | `override float ComputeVolume()` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 1213 |
| `ComputeWindAt` | `WindFieldSystem` | `Vector3 ComputeWindAt(Vector3 point, float time)` | `YamaEngine/Physics/WindFieldSystem.cs` | 666 |
| `ComputeWorldAABB` | `RigidBody` | `AABBShape ComputeWorldAABB()` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 189 |
| `ConeHeight` | `PhysicsShapeInfo` | `float ConeHeight = 1f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2284 |
| `ConeHeight` | `SerializedShape` | `float ConeHeight` | `YamaEngine/Physics/PhysicsSerialization.cs` | 220 |
| `ConeRadius` | `PhysicsShapeInfo` | `float ConeRadius = 0.3f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2283 |
| `ConeRadius` | `SerializedShape` | `float ConeRadius` | `YamaEngine/Physics/PhysicsSerialization.cs` | 219 |
| `ConeTwistConstraint` | `ConeTwistConstraint` | `ConeTwistConstraint(int bodyA, int bodyB,` | `YamaEngine/Physics/CollisionSolverReal.cs` | 935 |
| `ConeTwistJoint` | `ConeTwistJoint` | `ConeTwistJoint(RigidBody bodyA, RigidBody bodyB,` | `YamaEngine/Physics/ConstraintSystem.cs` | 953 |
| `Config` | `CCDSystem` | `CCDConfig Config` | `YamaEngine/Physics/CCDSystem.cs` | 85 |
| `Config` | `CharacterControllerReal` | `CharacterControllerConfig Config` | `YamaEngine/Physics/CharacterControllerReal.cs` | 178 |
| `Config` | `CharacterControllerSystem` | `ref CharacterConfig Config` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 504 |
| `Config` | `ClothSimulator` | `ClothConfig Config` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 169 |
| `Config` | `ContinuousCollisionDetector` | `CcdConfig Config` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 176 |
| `Config` | `ParticleEmitter` | `ParticleEmitterConfig Config` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 290 |
| `Config` | `ParticlePhysicsSystem` | `ParticleSystemConfig Config` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 531 |
| `Config` | `PerformanceWarningSystem` | `PerformanceWarningConfig Config` | `YamaEngine/Physics/PhysicsProfiler.cs` | 636 |
| `Config` | `PhysicsDebugger` | `DebugDrawConfig Config` | `YamaEngine/Physics/PhysicsDebugger.cs` | 378 |
| `Config` | `PhysicsSceneInstance` | `PhysicsSceneConfig Config` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 97 |
| `Config` | `RagdollInstance` | `RagdollConfig Config` | `YamaEngine/Physics/RagdollSystem.cs` | 116 |
| `Config` | `RagdollPhysicsSystem` | `RagdollConfig Config` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 778 |
| `Config` | `SPHSimulator` | `FluidConfig Config` | `YamaEngine/Physics/FluidParticleSystem.cs` | 237 |
| `Config` | `ShipPhysics` | `ShipConfig Config` | `YamaEngine/Physics/BuoyancySystem.cs` | 1060 |
| `ConfigureLayer` | `PhysicsLayerCollisionMatrix` | `void ConfigureLayer(PhysicsLayer layer, uint collisionMask)` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 379 |
| `ConfigureWind` | `ForceFieldSystemManager` | `void ConfigureWind(Vector3 direction, float strength, float turbulence = 0.3f)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 1323 |
| `Conjugate` | `PhysicsQuaternion` | `PhysicsQuaternion Conjugate()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 358 |
| `ConservativeFactor` | `CcdConfig` | `float ConservativeFactor = 1.1f` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 76 |
| `ConstantForce` | `ConstantForce` | `ConstantForce(Vector3 force, Vector3? localPoint = null)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 623 |
| `Constraint` | `Constraint` | `Constraint(PhysicsSystemHandle system, ConstraintKind kind, uint bodyA, uint bodyB, uint nativeId)` | `YamaEngine/Physics/Constraints.cs` | 88 |
| `ConstraintColor` | `DebugDrawConfig` | `Vector4 ConstraintColor = DebugColors.Yellow` | `YamaEngine/Physics/PhysicsDebugger.cs` | 229 |
| `ConstraintCount` | `ClothSimulationSystem` | `int ConstraintCount` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 109 |
| `ConstraintCount` | `DebugStatsSnapshot` | `int ConstraintCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 313 |
| `ConstraintCount` | `FrameStats` | `int ConstraintCount` | `YamaEngine/Physics/PhysicsProfiler.cs` | 121 |
| `ConstraintCount` | `PBDSolver` | `int ConstraintCount` | `YamaEngine/Physics/PBDSolver.cs` | 423 |
| `ConstraintCount` | `PhysicsWorldStats` | `int ConstraintCount` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 313 |
| `ConstraintCount` | `SelectedBodyInfo` | `int ConstraintCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 351 |
| `ConstraintCount` | `SerializationResult` | `int ConstraintCount` | `YamaEngine/Physics/PhysicsSerialization.cs` | 123 |
| `ConstraintCount` | `SerializedStats` | `int ConstraintCount` | `YamaEngine/Physics/PhysicsSerialization.cs` | 337 |
| `ConstraintCount` | `UnityClothSimulator` | `int ConstraintCount` | `YamaEngine/Physics/UnityClothSystem.cs` | 253 |
| `ConstraintData` | `ConstraintData` | `ConstraintData(int capacity)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 182 |
| `ConstraintId` | `ConstraintDebugData` | `int ConstraintId` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2245 |
| `ConstraintIterations` | `ClothConfig` | `int ConstraintIterations = 8` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 125 |
| `ConstraintIterations` | `ClothGPUSimulator` | `int ConstraintIterations` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 447 |
| `ConstraintSolver` | `ConstraintSolver` | `ConstraintSolver() : this(DefaultIterations)` | `YamaEngine/Physics/ConstraintSolver.cs` | 89 |
| `ConstraintSolver` | `ConstraintSolver` | `ConstraintSolver(int iterations)` | `YamaEngine/Physics/ConstraintSolver.cs` | 91 |
| `Constraints` | `ContactConstraint` | `ContactConstraint[] Constraints = Array.Empty<ContactConstraint>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 352 |
| `Constraints` | `PhysicsWorldReal` | `IReadOnlyList<Constraint> Constraints` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 187 |
| `Constraints` | `PhysicsWorldSystem` | `ConstraintSolver Constraints` | `YamaEngine/Physics/PhysicsSystem.cs` | 177 |
| `Constraints` | `RigidbodyComponent` | `RigidbodyConstraints Constraints` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 201 |
| `Constraints` | `UnityClothComponent` | `ClothConstraint[]? Constraints` | `YamaEngine/Physics/UnityClothSystem.cs` | 210 |
| `Constraints` | `UnityClothSimulator` | `ClothConstraint[] Constraints` | `YamaEngine/Physics/UnityClothSystem.cs` | 244 |
| `ConstraintsLoaded` | `DeserializationResult` | `int ConstraintsLoaded` | `YamaEngine/Physics/PhysicsSerialization.cs` | 156 |
| `ContactBones` | `GroundContactDetection` | `List<string> ContactBones` | `YamaEngine/Physics/RagdollSystem.cs` | 801 |
| `ContactColor` | `DebugDrawConfig` | `Vector4 ContactColor = DebugColors.Red` | `YamaEngine/Physics/PhysicsDebugger.cs` | 227 |
| `ContactConstraint` | `ContactConstraint` | `ContactConstraint(ContactManifold manifold, SolverSettings settings)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1378 |
| `ContactCount` | `CollisionQueryOutput` | `int ContactCount` | `YamaEngine/Physics/CollisionDispatcher.cs` | 99 |
| `ContactCount` | `DebugStatsSnapshot` | `int ContactCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 312 |
| `ContactCount` | `FrameStats` | `int ContactCount` | `YamaEngine/Physics/PhysicsProfiler.cs` | 120 |
| `ContactCount` | `GroundContactDetection` | `int ContactCount` | `YamaEngine/Physics/RagdollSystem.cs` | 890 |
| `ContactCount` | `PhysicsWorldStats` | `int ContactCount` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 312 |
| `ContactCount` | `PipelineStats` | `int ContactCount` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1362 |
| `ContactCount` | `RagdollPhysicsSystem` | `int ContactCount` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 782 |
| `ContactCount` | `SelectedBodyInfo` | `int ContactCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 350 |
| `ContactCount` | `SerializedStats` | `int ContactCount` | `YamaEngine/Physics/PhysicsSerialization.cs` | 338 |
| `ContactID` | `ContactPoint` | `int ContactID` | `YamaEngine/Physics/CollisionSolverReal.cs` | 41 |
| `ContactLifetime` | `DebugDrawConfig` | `float ContactLifetime = 0.1f;       // 接触点显示时长` | `YamaEngine/Physics/PhysicsDebugger.cs` | 288 |
| `ContactManifolds` | `PhysicsWorld` | `IReadOnlyList<NativeContactManifold> ContactManifolds` | `YamaEngine/Physics/PhysicsWorld.cs` | 88 |
| `ContactManifolds` | `PhysicsWorldReal` | `IReadOnlyList<ContactManifold> ContactManifolds` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 188 |
| `ContactNormal` | `CcdEvent` | `Vector3 ContactNormal` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 152 |
| `ContactNormal` | `CcdResult` | `Vector3 ContactNormal` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 120 |
| `ContactNormal` | `CollisionEvent` | `Vector3 ContactNormal` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 94 |
| `ContactNormal` | `ContactConstraint` | `Vector3 ContactNormal` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 335 |
| `ContactNormal` | `NarrowphaseResult` | `Vector3 ContactNormal` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 323 |
| `ContactNormal` | `RaycastSuspension` | `Vector3 ContactNormal` | `YamaEngine/Physics/VehiclePhysics.cs` | 183 |
| `ContactNormal` | `WheelComponent` | `Vector3 ContactNormal` | `YamaEngine/Physics/VehiclePhysics.cs` | 303 |
| `ContactNormalColor` | `DebugDrawConfig` | `Vector4 ContactNormalColor = DebugColors.Cyan` | `YamaEngine/Physics/PhysicsDebugger.cs` | 228 |
| `ContactPoint` | `CcdEvent` | `Vector3 ContactPoint` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 151 |
| `ContactPoint` | `CcdResult` | `Vector3 ContactPoint` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 117 |
| `ContactPoint` | `CollisionEvent` | `Vector3 ContactPoint` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 55 |
| `ContactPoint` | `ContactConstraint` | `Vector3 ContactPoint` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 334 |
| `ContactPoint` | `ContactPoint` | `ContactPoint()` | `YamaEngine/Physics/CollisionSolverReal.cs` | 94 |
| `ContactPoint` | `ContactSolver` | `Vector3 ContactPoint` | `YamaEngine/Physics/ContactSolver.cs` | 45 |
| `ContactPoint` | `EPAContactInfo` | `PhysicsVector3 ContactPoint` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1312 |
| `ContactPoint` | `NarrowphaseResult` | `Vector3 ContactPoint` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 322 |
| `ContactPoint` | `RaycastSuspension` | `Vector3 ContactPoint` | `YamaEngine/Physics/VehiclePhysics.cs` | 180 |
| `ContactPoint` | `TriggerEvent` | `PhysicsVector3 ContactPoint` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 39 |
| `ContactPoint` | `WheelComponent` | `Vector3 ContactPoint` | `YamaEngine/Physics/VehiclePhysics.cs` | 300 |
| `ContactPointCount` | `CollisionEvent` | `int ContactPointCount` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 64 |
| `ContactPointCount` | `NativeContactManifold` | `int ContactPointCount` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 154 |
| `ContactPointSize` | `DebugDrawConfig` | `float ContactPointSize = 6f` | `YamaEngine/Physics/PhysicsDebugger.cs` | 256 |
| `ContactSolver` | `ContactSolver` | `ContactSolver(int velocityIterations = 8, int positionIterations = 3)` | `YamaEngine/Physics/ContactSolver.cs` | 67 |
| `ContactSolverEnhanced` | `ContactSolverEnhanced` | `ContactSolverEnhanced(SolverSettings settings)` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 127 |
| `ContactThreshold` | `GroundContactDetection` | `float ContactThreshold` | `YamaEngine/Physics/RagdollSystem.cs` | 792 |
| `Contacts` | `PhysicsWorldSystem` | `IReadOnlyList<ContactPoint> Contacts` | `YamaEngine/Physics/PhysicsSystem.cs` | 176 |
| `Contacts` | `RagdollPhysicsSystem` | `IReadOnlyList<RagdollContact> Contacts` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 777 |
| `Contains` | `AABB` | `bool Contains(in AABB other)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 88 |
| `Contains` | `AABBShape` | `bool Contains(PhysicsVector3 p)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1492 |
| `Contains` | `ForceFieldShape` | `readonly bool Contains(Vector3 position)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 172 |
| `Contains` | `PhysicsFieldVolume` | `readonly bool Contains(Vector3 position)` | `YamaEngine/Physics/PhysicsField.cs` | 190 |
| `Contains` | `WaterBody` | `bool Contains(Vector3 point)` | `YamaEngine/Physics/BuoyancySystem.cs` | 240 |
| `Contains` | `WindZone` | `bool Contains(Vector3 point)` | `YamaEngine/Physics/WindFieldSystem.cs` | 93 |
| `ContainsLayer` | `PhysicsLayerMask` | `static bool ContainsLayer(uint mask, PhysicsLayer layer)` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 132 |
| `ContainsLayerIndex` | `PhysicsLayerMask` | `static bool ContainsLayerIndex(uint mask, int layerIndex)` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 137 |
| `ContainsOrigin` | `NarrowphaseSystem` | `bool ContainsOrigin()` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 652 |
| `Controller` | `AICharacterController` | `CharacterControllerSystem Controller` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2215 |
| `ConvexConvexGjk` | `CollisionDispatcher` | `static void ConvexConvexGjk(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 788 |
| `ConvexHullBuilder` | `ConvexHullBuilder` | `ConvexHullBuilder(bool mergeCoplanar = true, float coplanarThreshold = 0.999f)` | `YamaEngine/Physics/CollisionBaker.cs` | 440 |
| `ConvexHullInertia` | `RigidBodyDynamics` | `static Matrix4x4 ConvexHullInertia(float mass, ReadOnlySpan<Vector3> vertices)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 116 |
| `ConvexHullShape` | `ConvexHullShape` | `ConvexHullShape(Vector3[] vertices)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1413 |
| `ConvexIndices` | `CollisionShape` | `int[] ConvexIndices = Array.Empty<int>()` | `YamaEngine/Physics/CollisionBaker.cs` | 102 |
| `ConvexIndices` | `PhysicsShapeInfo` | `int[]? ConvexIndices` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2286 |
| `ConvexIndices` | `SerializedShape` | `int[]? ConvexIndices` | `YamaEngine/Physics/PhysicsSerialization.cs` | 222 |
| `ConvexMeshShape` | `ConvexMeshShape` | `ConvexMeshShape(PhysicsVector3[] vertices, int[][] faces)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2243 |
| `ConvexVertices` | `BodyDebugData` | `Vector3[]? ConvexVertices` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2223 |
| `ConvexVertices` | `CollisionShape` | `Vector3[] ConvexVertices = Array.Empty<Vector3>()` | `YamaEngine/Physics/CollisionBaker.cs` | 101 |
| `ConvexVertices` | `PhysicsShapeInfo` | `Vector3[]? ConvexVertices` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2285 |
| `ConvexVertices` | `SerializedShape` | `Vector3[]? ConvexVertices` | `YamaEngine/Physics/PhysicsSerialization.cs` | 221 |
| `Cook` | `CollisionCooker` | `CollisionShape Cook(CollisionMeshData meshData, CollisionCookingOptions? options = null)` | `YamaEngine/Physics/CollisionBaker.cs` | 1674 |
| `CookAsync` | `CollisionCooker` | `Task<CollisionShape> CookAsync(` | `YamaEngine/Physics/CollisionBaker.cs` | 1733 |
| `CookBatch` | `CollisionCooker` | `CollisionShape[] CookBatch(` | `YamaEngine/Physics/CollisionBaker.cs` | 1759 |
| `CookFromDCCMesh` | `CollisionCooker` | `CollisionShape CookFromDCCMesh(DCC.DCCMeshData dccMesh, CollisionCookingOptions? options = null)` | `YamaEngine/Physics/CollisionBaker.cs` | 1750 |
| `CoplanarThreshold` | `CollisionCookingOptions` | `float CoplanarThreshold = 0.999f` | `YamaEngine/Physics/CollisionBaker.cs` | 68 |
| `Copper` | `MagneticMaterials` | `static MagneticBody Copper` | `YamaEngine/Physics/MagnetismSystem.cs` | 918 |
| `CorrectStep` | `PredictCorrectState` | `void CorrectStep(` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1479 |
| `CorrectedAngularVelocity` | `PredictCorrectState` | `Vector3 CorrectedAngularVelocity` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1444 |
| `CorrectedOrientation` | `PredictCorrectState` | `Quaternion CorrectedOrientation` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1442 |
| `CorrectedPosition` | `PredictCorrectState` | `Vector3 CorrectedPosition` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1441 |
| `CorrectedVelocity` | `PredictCorrectState` | `Vector3 CorrectedVelocity` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1443 |
| `Count` | `CharacterControllerManager` | `int Count` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1599 |
| `Count` | `CharacterEventQueue` | `int Count` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2026 |
| `Count` | `CharacterStateHistory` | `int Count` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2370 |
| `Count` | `DynamicAABBTree` | `int Count` | `YamaEngine/Physics/BroadphaseReal.cs` | 245 |
| `Count` | `FieldQuery` | `int Count` | `YamaEngine/Physics/ForceFieldSystem.cs` | 416 |
| `Count` | `GJKSimplex` | `int Count` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 805 |
| `Count` | `NarrowphaseSystem` | `int Count` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 635 |
| `Count` | `ParticleConstraintSystem` | `int Count` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1416 |
| `Count` | `ParticleData` | `int Count` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 192 |
| `Count` | `PhysicsMaterialTable` | `int Count` | `YamaEngine/Physics/PhysicsMaterial.cs` | 541 |
| `Count` | `PhysicsRenderBridge` | `int Count` | `YamaEngine/Physics/PhysicsRenderBridge.cs` | 86 |
| `Count` | `RagdollManager` | `int Count` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1815 |
| `Count` | `ShapeContainer` | `int Count` | `YamaEngine/Physics/ShapeDatabase.cs` | 910 |
| `Count` | `ShapeDatabase` | `int Count` | `YamaEngine/Physics/ShapeDatabase.cs` | 51 |
| `CounterChanged` | `PhysicsProfiler` | `event Action<string, long>? CounterChanged` | `YamaEngine/Physics/PhysicsProfiler.cs` | 221 |
| `CounterEntry` | `CounterEntry` | `CounterEntry(string name)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 139 |
| `Create` | `CharacterControllerManager` | `int Create(CharacterConfig config)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1610 |
| `Create` | `CharacterControllerManager` | `int Create()` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1622 |
| `Create` | `CollisionMeshData` | `static CollisionMeshData Create(Vector3[] vertices, int[] indices)` | `YamaEngine/Physics/CollisionBaker.cs` | 387 |
| `Create` | `RagdollCreator` | `static RagdollInstance Create(RagdollConfig config,` | `YamaEngine/Physics/RagdollSystem.cs` | 206 |
| `Create` | `RagdollManager` | `int Create(RagdollConfig config)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1831 |
| `Create` | `UnityConfigurableJoint` | `static UnityConfigurableJoint Create(PhysicsSystemHandle system, uint bodyA, uint bodyB,` | `YamaEngine/Physics/UnityJointSystem.cs` | 406 |
| `Create` | `UnityFixedJoint` | `static UnityFixedJoint Create(PhysicsSystemHandle system, uint bodyA, uint bodyB)` | `YamaEngine/Physics/UnityJointSystem.cs` | 171 |
| `Create` | `UnityHingeJoint` | `static UnityHingeJoint Create(PhysicsSystemHandle system, uint bodyA, uint bodyB,` | `YamaEngine/Physics/UnityJointSystem.cs` | 219 |
| `Create` | `UnitySpringJoint` | `static UnitySpringJoint Create(PhysicsSystemHandle system, uint bodyA, uint bodyB,` | `YamaEngine/Physics/UnityJointSystem.cs` | 309 |
| `CreateBall` | `ConstraintFactory` | `BallConstraint CreateBall(uint bodyA, uint bodyB, Vector3 worldPivot)` | `YamaEngine/Physics/Constraints.cs` | 343 |
| `CreateBallLocal` | `ConstraintFactory` | `BallConstraint CreateBallLocal(uint bodyA, uint bodyB, Vector3 localPivotA, Vector3 localPivotB)` | `YamaEngine/Physics/Constraints.cs` | 362 |
| `CreateBallSocket` | `JointFactory` | `static BallSocketJoint CreateBallSocket(` | `YamaEngine/Physics/ConstraintSystem.cs` | 1459 |
| `CreateBarMagnet` | `MagnetismSystem` | `(MagneticSource north, MagneticSource south) CreateBarMagnet(Vector3 center, Vector3 axis,` | `YamaEngine/Physics/MagnetismSystem.cs` | 681 |
| `CreateBatch` | `PhysicsJobSystem` | `PhysicsJobBatch CreateBatch()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1015 |
| `CreateBody` | `ColliderSystem` | `uint CreateBody(int entityId, Vector3 position, Quaternion rotation,` | `YamaEngine/Physics/UnityColliderSystem.cs` | 239 |
| `CreateBody` | `PhysicsEngineEnhanced` | `EnhancedPhysicsBody CreateBody(EnhancedColliderShape shape, Vector3 position,` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 127 |
| `CreateBody` | `PhysicsWorld` | `uint CreateBody(global::YamaEngine.BodyDescriptor desc)` | `YamaEngine/Physics/PhysicsWorld.cs` | 288 |
| `CreateBody` | `PhysicsWorldStats` | `BodyHandle CreateBody(BodyDesc desc)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 344 |
| `CreateBody` | `PhysicsWorldSystem` | `int CreateBody(RigidBodyConfig cfg, CollisionShape shape, CollisionFilter? filter = null)` | `YamaEngine/Physics/PhysicsSystem.cs` | 179 |
| `CreateBox` | `ColliderComponent` | `static ColliderComponent CreateBox(Vector3 halfExtents, Vector3? center = null)` | `YamaEngine/Physics/UnityColliderSystem.cs` | 95 |
| `CreateBox` | `CollisionShape` | `static CollisionShape CreateBox(Vector3 halfExtents)` | `YamaEngine/Physics/CollisionBaker.cs` | 185 |
| `CreateBox` | `ShapeDatabase` | `ShapeId CreateBox(Vector3 halfExtents, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 157 |
| `CreateBox` | `ShapeDatabase` | `ShapeId CreateBox(float halfX, float halfY, float halfZ, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 163 |
| `CreateBoxBody` | `PhysicsWorld` | `uint CreateBoxBody(int entityId, Vector3 position, Quaternion rotation,` | `YamaEngine/Physics/PhysicsWorld.cs` | 343 |
| `CreateBoxShape` | `PhysXWorld` | `IntPtr CreateBoxShape(Vector3 halfExtents, IntPtr? material = null)` | `YamaEngine/Physics/PhysXIntegration.cs` | 289 |
| `CreateBoxShape` | `PhysicsWorld` | `ShapeHandle CreateBoxShape(Vector3 halfExtent)` | `YamaEngine/Physics/PhysicsWorld.cs` | 192 |
| `CreateBoxSoftBody` | `SoftBodySystem` | `void CreateBoxSoftBody(Vector3 center, Vector3 size, int resolution,` | `YamaEngine/Physics/SoftBodySystem.cs` | 158 |
| `CreateBuoyancyField` | `ForceFieldSystemManager` | `int CreateBuoyancyField(EntityComponentSystem ecs, Vector3 center, Vector3 halfExtents,` | `YamaEngine/Physics/ForceFieldSystem.cs` | 1305 |
| `CreateCapsule` | `ColliderComponent` | `static ColliderComponent CreateCapsule(float radius, float height, Vector3? center = null)` | `YamaEngine/Physics/UnityColliderSystem.cs` | 125 |
| `CreateCapsule` | `CollisionShape` | `static CollisionShape CreateCapsule(float radius, float halfHeight)` | `YamaEngine/Physics/CollisionBaker.cs` | 205 |
| `CreateCapsule` | `ShapeDatabase` | `ShapeId CreateCapsule(float radius, float height, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 169 |
| `CreateCapsuleShape` | `PhysXWorld` | `IntPtr CreateCapsuleShape(float radius, float halfHeight, IntPtr? material = null)` | `YamaEngine/Physics/PhysXIntegration.cs` | 298 |
| `CreateCapsuleShape` | `PhysicsWorld` | `ShapeHandle CreateCapsuleShape(float halfHeight, float radius)` | `YamaEngine/Physics/PhysicsWorld.cs` | 196 |
| `CreateCharacterController` | `JoltBridge` | `static UnityCharacterController CreateCharacterController(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 1063 |
| `CreateCharacterController` | `JoltBridge` | `static UnityCharacterController CreateCharacterController(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 1072 |
| `CreateClothSystemManager` | `JoltBridge` | `static UnityClothSystemManager CreateClothSystemManager()` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 1091 |
| `CreateColliderSystem` | `JoltBridge` | `static ColliderSystem CreateColliderSystem(PhysicsWorld world)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 1055 |
| `CreateCollisionEventSystem` | `JoltBridge` | `static CollisionEventSystem CreateCollisionEventSystem(PhysicsWorld world)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 1033 |
| `CreateCompound` | `CollisionShape` | `static CollisionShape CreateCompound(` | `YamaEngine/Physics/CollisionBaker.cs` | 259 |
| `CreateCompound` | `ShapeDatabase` | `ShapeId CreateCompound(Action<CompoundBuilder> configure, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 199 |
| `CreateCompoundShape` | `PhysicsWorld` | `ShapeHandle CreateCompoundShape(ShapeHandle[] shapes, Vector3[] positions, Quaternion[] rotations)` | `YamaEngine/Physics/PhysicsWorld.cs` | 317 |
| `CreateCone` | `ShapeDatabase` | `ShapeId CreateCone(float radius, float height, int segments = 16, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 273 |
| `CreateConeTwist` | `JointFactory` | `static ConeTwistJoint CreateConeTwist(` | `YamaEngine/Physics/ConstraintSystem.cs` | 1445 |
| `CreateConvexHull` | `CollisionShape` | `static CollisionShape CreateConvexHull(Vector3[] vertices, int[] indices)` | `YamaEngine/Physics/CollisionBaker.cs` | 216 |
| `CreateConvexHull` | `ShapeDatabase` | `ShapeId CreateConvexHull(Vector3[] vertices, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 181 |
| `CreateConvexHullFromPoints` | `ShapeDatabase` | `ShapeId CreateConvexHullFromPoints(Vector3[] points, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 532 |
| `CreateCylinder` | `ShapeDatabase` | `ShapeId CreateCylinder(float radius, float height, int segments = 16, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 257 |
| `CreateCylinderShape` | `PhysicsWorld` | `ShapeHandle CreateCylinderShape(float halfHeight, float radius)` | `YamaEngine/Physics/PhysicsWorld.cs` | 198 |
| `CreateDefault` | `ForceFieldComponent` | `static ForceFieldComponent CreateDefault()` | `YamaEngine/Physics/ForceFieldSystem.cs` | 357 |
| `CreateDefaultSceneManager` | `JoltBridge` | `static PhysicsSceneManager CreateDefaultSceneManager(out PhysicsSceneHandle defaultScene)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 1099 |
| `CreateDirectionalField` | `ForceFieldSystemManager` | `int CreateDirectionalField(EntityComponentSystem ecs, Vector3 center, Vector3 halfExtents,` | `YamaEngine/Physics/ForceFieldSystem.cs` | 1229 |
| `CreateDirectionalForceField` | `PhysicsFieldSystem` | `ForceField CreateDirectionalForceField(Vector3 direction, float strength,` | `YamaEngine/Physics/PhysicsField.cs` | 1156 |
| `CreateDistance` | `ConstraintFactory` | `DistanceConstraint CreateDistance(` | `YamaEngine/Physics/Constraints.cs` | 470 |
| `CreateDistance` | `JointFactory` | `static DistanceJoint CreateDistance(` | `YamaEngine/Physics/ConstraintSystem.cs` | 1381 |
| `CreateDistanceConstraint` | `PhysicsWorld` | `uint CreateDistanceConstraint(uint bodyA, uint bodyB, Vector3 pivotA, Vector3 pivotB, float minDist, float maxDist)` | `YamaEngine/Physics/PhysicsWorld.cs` | 457 |
| `CreateDragField` | `ForceFieldSystemManager` | `int CreateDragField(EntityComponentSystem ecs, Vector3 center, float radius,` | `YamaEngine/Physics/ForceFieldSystem.cs` | 1286 |
| `CreateDynamicBody` | `PhysXWorld` | `IntPtr CreateDynamicBody(Vector3 position, Quaternion rotation, float mass, IntPtr shape, bool isKinematic = false)` | `YamaEngine/Physics/PhysXIntegration.cs` | 250 |
| `CreateFixed` | `ConstraintFactory` | `FixedConstraint CreateFixed(uint bodyA, uint bodyB)` | `YamaEngine/Physics/Constraints.cs` | 486 |
| `CreateFixed` | `JointFactory` | `static FixedJoint CreateFixed(` | `YamaEngine/Physics/ConstraintSystem.cs` | 1437 |
| `CreateFixedConstraint` | `PhysicsWorld` | `uint CreateFixedConstraint(uint bodyA, uint bodyB)` | `YamaEngine/Physics/PhysicsWorld.cs` | 450 |
| `CreateFromGrid` | `ClothSimulationSystem` | `static ClothSimulationSystem CreateFromGrid(` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 162 |
| `CreateFromGrid` | `SoftBodyPhysicsSystem` | `static SoftBodyPhysicsSystem CreateFromGrid(` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 169 |
| `CreateGroundPlane` | `ShapeDatabase` | `ShapeId CreateGroundPlane(string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 236 |
| `CreateGroup` | `ParticleGroupManager` | `int CreateGroup(string name)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1350 |
| `CreateHangingRope` | `RopeSimulationSystem` | `void CreateHangingRope(Vector3 anchorA, Vector3 anchorB, int segments,` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 153 |
| `CreateHeightfield` | `CollisionShape` | `static CollisionShape CreateHeightfield(` | `YamaEngine/Physics/CollisionBaker.cs` | 242 |
| `CreateHeightfield` | `ShapeDatabase` | `ShapeId CreateHeightfield(float[,] heights, float cellSize, Vector3 origin, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 193 |
| `CreateHinge` | `ConstraintFactory` | `HingeConstraint CreateHinge(uint bodyA, uint bodyB, Vector3 worldPivot, Vector3 hingeAxis)` | `YamaEngine/Physics/Constraints.cs` | 380 |
| `CreateHinge` | `JointFactory` | `static HingeJoint CreateHinge(` | `YamaEngine/Physics/ConstraintSystem.cs` | 1395 |
| `CreateHingeConstraint` | `PhysicsWorld` | `uint CreateHingeConstraint(uint bodyA, uint bodyB, Vector3 pivotA, Vector3 pivotB, Vector3 axisA, Vector3 axisB)` | `YamaEngine/Physics/PhysicsWorld.cs` | 453 |
| `CreateHingeLocal` | `ConstraintFactory` | `HingeConstraint CreateHingeLocal(` | `YamaEngine/Physics/Constraints.cs` | 397 |
| `CreateHorseshoeMagnet` | `MagnetismSystem` | `List<MagneticSource> CreateHorseshoeMagnet(Vector3 center, float size, float strength)` | `YamaEngine/Physics/MagnetismSystem.cs` | 693 |
| `CreateHumanoid` | `RagdollConfig` | `static RagdollConfig CreateHumanoid(float height = 1.8f, float totalMass = 75f)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 529 |
| `CreateHumanoidCapsule` | `ShapeDatabase` | `ShapeId CreateHumanoidCapsule(float height = 1.8f, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 211 |
| `CreateJointFactory` | `JoltBridge` | `static JointFactory CreateJointFactory(PhysicsSystemHandle system)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 1083 |
| `CreateLayerCollisionMatrix` | `JoltBridge` | `static ushort[] CreateLayerCollisionMatrix(PhysicsLayerCollisionMatrix? matrix = null)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 1008 |
| `CreateMaterial` | `PhysXWorld` | `IntPtr CreateMaterial(float staticFriction, float dynamicFriction, float restitution)` | `YamaEngine/Physics/PhysXIntegration.cs` | 240 |
| `CreateMesh` | `ShapeDatabase` | `ShapeId CreateMesh(Vector3[] vertices, int[] indices, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 187 |
| `CreateMeshShape` | `PhysicsWorld` | `ShapeHandle CreateMeshShape(ReadOnlySpan<Vector3> vertices, ReadOnlySpan<uint> indices)` | `YamaEngine/Physics/PhysicsWorld.cs` | 204 |
| `CreateNoiseField` | `PhysicsFieldSystem` | `NoiseField CreateNoiseField(float frequency, float strength,` | `YamaEngine/Physics/PhysicsField.cs` | 1201 |
| `CreatePhysicsDemo` | `PhysicsDemoScene` | `static PhysicsDemoSetup CreatePhysicsDemo()` | `YamaEngine/Physics/PhysicsDemoScene.cs` | 39 |
| `CreatePlane` | `ShapeDatabase` | `ShapeId CreatePlane(Vector3 normal, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 175 |
| `CreatePlaneShape` | `PhysicsWorld` | `ShapeHandle CreatePlaneShape(Vector3 normal, float constant)` | `YamaEngine/Physics/PhysicsWorld.cs` | 200 |
| `CreatePointConstraint` | `PhysicsWorld` | `uint CreatePointConstraint(uint bodyA, uint bodyB, Vector3 pivotA, Vector3 pivotB)` | `YamaEngine/Physics/PhysicsWorld.cs` | 451 |
| `CreateProjectile` | `ShapeDatabase` | `ShapeId CreateProjectile(float radius = 0.05f, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 217 |
| `CreateQuadruped` | `RagdollConfig` | `static RagdollConfig CreateQuadruped(float length = 1.2f, float totalMass = 30f)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 635 |
| `CreateRadialField` | `ForceFieldSystemManager` | `int CreateRadialField(EntityComponentSystem ecs, Vector3 center, float radius,` | `YamaEngine/Physics/ForceFieldSystem.cs` | 1210 |
| `CreateRadialForceField` | `PhysicsFieldSystem` | `ForceField CreateRadialForceField(Vector3 center, float radius, float strength,` | `YamaEngine/Physics/PhysicsField.cs` | 1171 |
| `CreateRaycastSystem` | `JoltBridge` | `static RaycastSystem CreateRaycastSystem(PhysicsWorld world)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 1024 |
| `CreateRigidbodyComponent` | `JoltBridge` | `static RigidbodyComponent CreateRigidbodyComponent(PhysicsWorld world, uint bodyId, int entityId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 1047 |
| `CreateRipple` | `RippleField` | `void CreateRipple(float x, float z, float strength, float radius = 1f)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 105 |
| `CreateRope` | `RopeSimulationSystem` | `void CreateRope(Vector3 start, Vector3 end, int segments,` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 130 |
| `CreateScene` | `PhysicsSceneManager` | `PhysicsSceneHandle CreateScene(PhysicsSceneConfig? config = null)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 273 |
| `CreateSceneManager` | `JoltBridge` | `static PhysicsSceneManager CreateSceneManager()` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 1016 |
| `CreateSimpleDemo` | `PhysicsDemoScene` | `static PhysicsDemoSetup CreateSimpleDemo()` | `YamaEngine/Physics/PhysicsDemoScene.cs` | 177 |
| `CreateSimulator` | `UnityClothSystemManager` | `UnityClothSimulator CreateSimulator(int entityId, UnityClothSettings settings, Vector3 worldPosition)` | `YamaEngine/Physics/UnityClothSystem.cs` | 575 |
| `CreateSlider` | `ConstraintFactory` | `SliderConstraint CreateSlider(` | `YamaEngine/Physics/Constraints.cs` | 422 |
| `CreateSlider` | `JointFactory` | `static SliderJoint CreateSlider(` | `YamaEngine/Physics/ConstraintSystem.cs` | 1413 |
| `CreateSliderConstraint` | `PhysicsWorld` | `uint CreateSliderConstraint(uint bodyA, uint bodyB, Vector3 pivotA, Vector3 pivotB, Vector3 axisA, Vector3 axisB, float minLimit, float maxLimit)` | `YamaEngine/Physics/PhysicsWorld.cs` | 455 |
| `CreateSliderLocal` | `ConstraintFactory` | `SliderConstraint CreateSliderLocal(` | `YamaEngine/Physics/Constraints.cs` | 444 |
| `CreateSolenoid` | `MagnetismSystem` | `List<MagneticSource> CreateSolenoid(Vector3 center, Vector3 axis, float length,` | `YamaEngine/Physics/MagnetismSystem.cs` | 712 |
| `CreateSphere` | `ColliderComponent` | `static ColliderComponent CreateSphere(float radius, Vector3? center = null)` | `YamaEngine/Physics/UnityColliderSystem.cs` | 110 |
| `CreateSphere` | `CollisionShape` | `static CollisionShape CreateSphere(float radius)` | `YamaEngine/Physics/CollisionBaker.cs` | 195 |
| `CreateSphere` | `ShapeDatabase` | `ShapeId CreateSphere(float radius, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 151 |
| `CreateSphereShape` | `PhysXWorld` | `IntPtr CreateSphereShape(float radius, IntPtr? material = null)` | `YamaEngine/Physics/PhysXIntegration.cs` | 280 |
| `CreateSphereShape` | `PhysicsWorld` | `ShapeHandle CreateSphereShape(float radius)` | `YamaEngine/Physics/PhysicsWorld.cs` | 194 |
| `CreateSphereSoftBody` | `SoftBodySystem` | `void CreateSphereSoftBody(Vector3 center, float radius, int resolution,` | `YamaEngine/Physics/SoftBodySystem.cs` | 223 |
| `CreateSpring` | `JointFactory` | `static SpringJoint CreateSpring(` | `YamaEngine/Physics/ConstraintSystem.cs` | 1428 |
| `CreateStairs` | `ShapeDatabase` | `ShapeId CreateStairs(int stepCount, float stepHeight, float stepWidth, float stepDepth,` | `YamaEngine/Physics/ShapeDatabase.cs` | 242 |
| `CreateStaticBody` | `PhysXWorld` | `IntPtr CreateStaticBody(Vector3 position, Quaternion rotation, IntPtr shape)` | `YamaEngine/Physics/PhysXIntegration.cs` | 265 |
| `CreateStaticBody` | `PhysicsEngineEnhanced` | `EnhancedPhysicsBody CreateStaticBody(EnhancedColliderShape shape, Vector3 position,` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 142 |
| `CreateTextureVectorField` | `PhysicsFieldSystem` | `VectorField CreateTextureVectorField(int resolution, PhysicsFieldVolume volume)` | `YamaEngine/Physics/PhysicsField.cs` | 1243 |
| `CreateTriangleMesh` | `CollisionShape` | `static CollisionShape CreateTriangleMesh(` | `YamaEngine/Physics/CollisionBaker.cs` | 227 |
| `CreateTriggerShape` | `PhysXWorld` | `IntPtr CreateTriggerShape(IntPtr geometry, IntPtr? material = null)` | `YamaEngine/Physics/PhysXIntegration.cs` | 307 |
| `CreateTurbulenceField` | `ForceFieldSystemManager` | `int CreateTurbulenceField(EntityComponentSystem ecs, Vector3 center, float radius,` | `YamaEngine/Physics/ForceFieldSystem.cs` | 1267 |
| `CreateUniformVectorField` | `PhysicsFieldSystem` | `UniformVectorField CreateUniformVectorField(Vector3 velocity, float strength,` | `YamaEngine/Physics/PhysicsField.cs` | 1215 |
| `CreateUnitCube` | `ShapeDatabase` | `ShapeId CreateUnitCube(string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 230 |
| `CreateVehicleChassis` | `ShapeDatabase` | `ShapeId CreateVehicleChassis(float length = 4f, float width = 2f, float height = 1.5f,` | `YamaEngine/Physics/ShapeDatabase.cs` | 223 |
| `CreateVortexField` | `ForceFieldSystemManager` | `int CreateVortexField(EntityComponentSystem ecs, Vector3 center, float radius,` | `YamaEngine/Physics/ForceFieldSystem.cs` | 1248 |
| `CreateVortexForceField` | `PhysicsFieldSystem` | `ForceField CreateVortexForceField(Vector3 center, float radius, Vector3 axis,` | `YamaEngine/Physics/PhysicsField.cs` | 1186 |
| `CreateVortexVectorField` | `PhysicsFieldSystem` | `VortexField CreateVortexVectorField(Vector3 center, float radius, Vector3 axis,` | `YamaEngine/Physics/PhysicsField.cs` | 1229 |
| `CreateWhip` | `RopeSimulationSystem` | `void CreateWhip(Vector3 handle, Vector3 tipDir, int segments,` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 175 |
| `CreatedTime` | `PhysicsSceneData` | `DateTime CreatedTime = DateTime.Now` | `YamaEngine/Physics/PhysicsSerialization.cs` | 193 |
| `Cross` | `PhysicsVector3` | `PhysicsVector3 Cross(PhysicsVector3 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 115 |
| `CrouchHeightReduction` | `CharacterConfig` | `float CrouchHeightReduction` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 179 |
| `CubicSplineKernel` | `FluidSimulationSystem` | `float CubicSplineKernel(float r)` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 463 |
| `Current` | `Enumerator` | `ref T Current` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 502 |
| `Current` | `PhysicsSerializationVersion` | `const int Current = 1` | `YamaEngine/Physics/PhysicsSerialization.cs` | 43 |
| `CurrentBend` | `VegetationWindData` | `Vector3 CurrentBend` | `YamaEngine/Physics/WindFieldSystem.cs` | 945 |
| `CurrentGear` | `Drivetrain` | `int CurrentGear = 1;              // 0=倒挡 1~6=前进` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 97 |
| `CurrentGear` | `Transmission` | `int CurrentGear = 2` | `YamaEngine/Physics/VehiclePhysics.cs` | 499 |
| `CurrentGlobalWind` | `WindFieldSystem` | `Vector3 CurrentGlobalWind` | `YamaEngine/Physics/WindFieldSystem.cs` | 378 |
| `CurrentHeight` | `CharacterDebugInfo` | `float CurrentHeight` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2044 |
| `CurrentHeight` | `CharacterOutput` | `float CurrentHeight` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 435 |
| `CurrentHeight` | `CharacterStateSnapshotNetwork` | `float CurrentHeight` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2314 |
| `CurrentLOD` | `BodyLODInfo` | `PhysicsLOD CurrentLOD` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1008 |
| `CurrentMemoryBytes` | `PhysicsProfiler` | `long CurrentMemoryBytes` | `YamaEngine/Physics/PhysicsProfiler.cs` | 230 |
| `CurrentPosition` | `ParticleEmitter` | `Vector3 CurrentPosition` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 295 |
| `CurrentQueueLength` | `JobStats` | `int CurrentQueueLength` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 73 |
| `CurrentRPM` | `EngineModel` | `float CurrentRPM` | `YamaEngine/Physics/VehiclePhysics.cs` | 413 |
| `CurrentRadius` | `CharacterDebugInfo` | `float CurrentRadius` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2045 |
| `CurrentRatio` | `Transmission` | `float CurrentRatio` | `YamaEngine/Physics/VehiclePhysics.cs` | 514 |
| `CurrentRotation` | `ParticleEmitter` | `Quaternion CurrentRotation = Quaternion.Identity` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 297 |
| `CurrentRpm` | `Engine` | `float CurrentRpm = 800f` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 73 |
| `CurrentTorque` | `Engine` | `float CurrentTorque` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 76 |
| `CurrentUtilization` | `JobSystemMonitor` | `double CurrentUtilization` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1758 |
| `CurrentValue` | `ConstraintDebugData` | `float CurrentValue` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2255 |
| `CurrentVelocity` | `ParticleEmitter` | `Vector3 CurrentVelocity` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 296 |
| `Cut` | `RopeSimulationSystem` | `void Cut(int segmentIdx)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 462 |
| `CutAt` | `RopeSimulationSystem` | `void CutAt(Vector3 worldPos, float threshold = 0.1f)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 470 |
| `Cylinder` | `ForceFieldShape` | `static ForceFieldShape Cylinder(Vector3 center, Vector3 axis, float radius, float height)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 158 |
| `CylinderHalfHeight` | `BodyDebugData` | `float CylinderHalfHeight` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2221 |
| `CylinderHalfHeight` | `PhysicsShapeInfo` | `float CylinderHalfHeight = 0.5f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2282 |
| `CylinderHalfHeight` | `SerializedShape` | `float CylinderHalfHeight` | `YamaEngine/Physics/PhysicsSerialization.cs` | 218 |
| `CylinderInertia` | `RigidBodyDynamics` | `static Matrix4x4 CylinderInertia(float mass, float radius, float height)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 61 |
| `CylinderRadius` | `BodyDebugData` | `float CylinderRadius` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2220 |
| `CylinderRadius` | `PhysicsShapeInfo` | `float CylinderRadius = 0.3f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2281 |
| `CylinderRadius` | `SerializedShape` | `float CylinderRadius` | `YamaEngine/Physics/PhysicsSerialization.cs` | 217 |
| `D` | `GJKSimplex` | `PhysicsVector3 A, B, C, D` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 806 |
| `D` | `PacejkaTireModel` | `float D` | `YamaEngine/Physics/VehiclePhysics.cs` | 83 |
| `Damage` | `RagdollWound` | `float Damage` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1990 |
| `DampAngular` | `StackStabilizer` | `bool DampAngular` | `YamaEngine/Physics/Innovations/StackStabilizer.cs` | 28 |
| `DampFactor` | `StackStabilizer` | `float DampFactor` | `YamaEngine/Physics/Innovations/StackStabilizer.cs` | 26 |
| `Damper` | `JointDrive` | `float Damper` | `YamaEngine/Physics/UnityJointSystem.cs` | 45 |
| `Damping` | `BodySpringForce` | `float Damping` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 566 |
| `Damping` | `ClothConfig` | `float Damping = 0.02f` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 115 |
| `Damping` | `ClothGPUSimulator` | `float Damping` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 442 |
| `Damping` | `ConstraintDesc` | `float Damping` | `YamaEngine/Physics/ConstraintSolver.cs` | 641 |
| `Damping` | `DistanceJoint` | `float Damping` | `YamaEngine/Physics/ConstraintSystem.cs` | 190 |
| `Damping` | `ParticleConstraint` | `float Damping` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1406 |
| `Damping` | `SoftBodySpring` | `float Damping` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 52 |
| `Damping` | `SolverDistanceConstraint` | `float Damping = 0.0f` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1036 |
| `Damping` | `SpringForce` | `float Damping` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 519 |
| `Damping` | `SpringJoint` | `float Damping` | `YamaEngine/Physics/ConstraintSystem.cs` | 734 |
| `Damping` | `UnityClothSettings` | `float Damping = 0.02f` | `YamaEngine/Physics/UnityClothSystem.cs` | 168 |
| `Damping` | `UnityJoint` | `float Damping` | `YamaEngine/Physics/UnityJointSystem.cs` | 117 |
| `DampingCoefficient` | `RaycastSuspension` | `float DampingCoefficient = 4500f` | `YamaEngine/Physics/VehiclePhysics.cs` | 158 |
| `Data` | `ParticlePhysicsSystem` | `ParticleData Data` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 530 |
| `Data` | `VectorField` | `Vector3[] Data` | `YamaEngine/Physics/PhysicsField.cs` | 740 |
| `DataSizeBytes` | `SerializationResult` | `long DataSizeBytes` | `YamaEngine/Physics/PhysicsSerialization.cs` | 125 |
| `Database` | `ShapeContainer` | `ShapeDatabase Database` | `YamaEngine/Physics/ShapeDatabase.cs` | 911 |
| `DeactivateBody` | `PhysicsWorld` | `void DeactivateBody(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 402 |
| `DebrisParticleCount` | `DestructibleMaterial` | `int DebrisParticleCount = 20` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 591 |
| `DebrisSpawned` | `DestructibleComponent` | `int DebrisSpawned` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 663 |
| `DebugDrawRay` | `RaycastSystem` | `void DebugDrawRay(Vector3 origin, Vector3 direction, float maxDistance,` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 479 |
| `DebugDrawSphereCast` | `RaycastSystem` | `void DebugDrawSphereCast(Vector3 origin, float radius, Vector3 direction, float maxDistance,` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 491 |
| `DebugSolveSingle` | `ContactSolver` | `float DebugSolveSingle(ref BodySlot a, ref BodySlot b,` | `YamaEngine/Physics/ContactSolver.cs` | 382 |
| `DecelerateBeforeImpact` | `CcdConfig` | `bool DecelerateBeforeImpact = false` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 79 |
| `Deceleration` | `CharacterSettings` | `float Deceleration = 60.0f` | `YamaEngine/Physics/CharacterController.cs` | 68 |
| `Deceleration` | `UnityCharacterSettings` | `float Deceleration = 60f` | `YamaEngine/Physics/UnityCharacterController.cs` | 60 |
| `DecelerationFactor` | `CcdConfig` | `float DecelerationFactor = 0.5f` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 82 |
| `Default` | `CCDConfig` | `static readonly CCDConfig Default = new CCDConfig` | `YamaEngine/Physics/CCDSystem.cs` | 41 |
| `Default` | `CcdConfig` | `static CcdConfig Default` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 90 |
| `Default` | `CharacterConfig` | `static CharacterConfig Default` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 221 |
| `Default` | `CharacterControllerConfig` | `static readonly CharacterControllerConfig Default = new CharacterControllerConfig` | `YamaEngine/Physics/CharacterControllerReal.cs` | 74 |
| `Default` | `ColliderMaterial` | `static ColliderMaterial Default` | `YamaEngine/Physics/UnityColliderSystem.cs` | 163 |
| `Default` | `FrictionConfig` | `static readonly FrictionConfig Default = new FrictionConfig` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 44 |
| `Default` | `GlobalWindConfig` | `static GlobalWindConfig Default` | `YamaEngine/Physics/WindFieldSystem.cs` | 333 |
| `Default` | `JointDrive` | `static JointDrive Default` | `YamaEngine/Physics/UnityJointSystem.cs` | 54 |
| `Default` | `ParticleSystemConfig` | `static ParticleSystemConfig Default` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 103 |
| `Default` | `PhysicsLayers` | `const ushort Default = 1 << 0` | `YamaEngine/Physics/PhysicsLayers.cs` | 16 |
| `Default` | `PhysicsSceneConfig` | `static PhysicsSceneConfig Default` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 49 |
| `Default` | `PhysicsWorldConfig` | `static readonly PhysicsWorldConfig Default = new PhysicsWorldConfig` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 63 |
| `Default` | `PhysicsWorldSettings` | `static PhysicsWorldSettings Default` | `YamaEngine/Physics/PhysicsWorld.cs` | 43 |
| `Default` | `PhysicsWorldV2Settings` | `static PhysicsWorldV2Settings Default` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 82 |
| `Default` | `QueryFilter` | `static QueryFilter Default` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 90 |
| `Default` | `SerializationOptions` | `static SerializationOptions Default` | `YamaEngine/Physics/PhysicsSerialization.cs` | 104 |
| `Default` | `SleepSettings` | `static readonly SleepSettings Default = new SleepSettings` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 776 |
| `Default` | `SolverSettings` | `static readonly SolverSettings Default = new SolverSettings` | `YamaEngine/Physics/CollisionSolverReal.cs` | 220 |
| `Default` | `StabilityParams` | `static StabilityParams Default` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1367 |
| `DefaultDynamic` | `BodyDesc` | `static BodyDesc DefaultDynamic` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1212 |
| `DefaultFriction` | `ParticleSystemConfig` | `float DefaultFriction` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 101 |
| `DefaultHeight` | `RagdollConfig` | `float DefaultHeight = 1.8f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 505 |
| `DefaultLOD` | `LODConfig` | `PhysicsLOD DefaultLOD = PhysicsLOD.High` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 933 |
| `DefaultMaxResults` | `RaycastSystem` | `int DefaultMaxResults` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 122 |
| `DefaultRestitution` | `ParticleSystemConfig` | `float DefaultRestitution` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 100 |
| `DefaultStatic` | `BodyDesc` | `static BodyDesc DefaultStatic` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1227 |
| `DefaultThresholdRadians` | `SmartEdgeFilterSettings` | `const float DefaultThresholdRadians = 5f * MathF.PI / 180f` | `YamaEngine/Physics/Innovations/SmartEdgeFilterSettings.cs` | 27 |
| `DegreesToRadians` | `SmartEdgeFilterSettings` | `static float DegreesToRadians(float degrees)` | `YamaEngine/Physics/Innovations/SmartEdgeFilterSettings.cs` | 37 |
| `DeltaTime` | `ClothGPUSimulator` | `float DeltaTime` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 440 |
| `Density` | `DestructibleMaterial` | `float Density = 2500f` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 587 |
| `Density` | `FluidParticle` | `float Density` | `YamaEngine/Physics/FluidParticleSystem.cs` | 44 |
| `Density` | `PhysicsMaterial` | `float Density` | `YamaEngine/Physics/PhysicsMaterial.cs` | 73 |
| `Density` | `PhysicsMaterialEnhanced` | `float Density` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 23 |
| `Density` | `PhysicsMaterialInfo` | `float Density = 1f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2324 |
| `Density` | `PhysicsShapeInfo` | `float Density = 1f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2293 |
| `Density` | `SPHFluidParticle` | `float Density` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 55 |
| `Density` | `SerializedMaterial` | `float Density = 1f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 260 |
| `Density` | `SerializedShape` | `float Density = 1f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 229 |
| `Density` | `ShapeInstance` | `float Density = 1f` | `YamaEngine/Physics/ShapeDatabase.cs` | 869 |
| `Depth` | `DestructibleChunk` | `int Depth` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 609 |
| `DepthBias` | `DebugDrawConfig` | `float DepthBias = 0.001f` | `YamaEngine/Physics/PhysicsDebugger.cs` | 266 |
| `DepthTest` | `DebugDrawConfig` | `bool DepthTest = true` | `YamaEngine/Physics/PhysicsDebugger.cs` | 286 |
| `Description` | `TuningAdvice` | `string Description` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1584 |
| `DeselectBody` | `PhysicsDebugger` | `void DeselectBody(int bodyId)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1093 |
| `DeserializeFromBytes` | `PhysicsSerializer` | `(PhysicsSceneData? scene, DeserializationResult result) DeserializeFromBytes(` | `YamaEngine/Physics/PhysicsSerialization.cs` | 775 |
| `Destroy` | `WheeledVehicleComponent` | `void Destroy()` | `YamaEngine/Physics/VehiclePhysics.cs` | 957 |
| `DestroyActor` | `PhysXWorld` | `void DestroyActor(IntPtr actor)` | `YamaEngine/Physics/PhysXIntegration.cs` | 425 |
| `DestroyBody` | `PhysicsWorldStats` | `bool DestroyBody(BodyHandle handle)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 402 |
| `DestroyConstraint` | `PhysicsWorld` | `void DestroyConstraint(uint constraintId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 460 |
| `DestroyScene` | `PhysicsSceneManager` | `void DestroyScene(PhysicsSceneHandle handle)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 300 |
| `DestroyShape` | `PhysXWorld` | `void DestroyShape(IntPtr shape)` | `YamaEngine/Physics/PhysXIntegration.cs` | 434 |
| `Determinant` | `PhysicsMatrix3x3` | `float Determinant()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 548 |
| `Deterministic` | `PhysicsSceneConfig` | `bool Deterministic` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 43 |
| `Deterministic` | `PhysicsWorldSettings` | `bool Deterministic = false` | `YamaEngine/Physics/PhysicsWorld.cs` | 41 |
| `Deterministic` | `PhysicsWorldV2Settings` | `bool Deterministic = true` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 80 |
| `Device` | `ClothSystem` | `RHIDevice? Device` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 811 |
| `DidJump` | `CharacterOutput` | `bool DidJump` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 426 |
| `DidLand` | `CharacterOutput` | `bool DidLand` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 429 |
| `Differential` | `WheeledVehicleComponent` | `Differential Differential` | `YamaEngine/Physics/VehiclePhysics.cs` | 905 |
| `Direction` | `BuoyancyForceField` | `Vector3 Direction` | `YamaEngine/Physics/BuoyancySystem.cs` | 341 |
| `Direction` | `ColliderComponent` | `Vector3 Direction` | `YamaEngine/Physics/UnityColliderSystem.cs` | 65 |
| `Direction` | `ForceField` | `Vector3 Direction` | `YamaEngine/Physics/PhysicsField.cs` | 317 |
| `Direction` | `ForceFieldComponent` | `Vector3 Direction` | `YamaEngine/Physics/ForceFieldSystem.cs` | 330 |
| `Direction` | `GizmoArrow` | `Vector3 Direction` | `YamaEngine/Physics/ForceFieldSystem.cs` | 904 |
| `Direction` | `ParticleEmitterConfig` | `Vector3 Direction = Vector3.UnitY` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 134 |
| `Direction` | `RaycastDebugData` | `Vector3 Direction` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2274 |
| `Direction` | `WindZone` | `Vector3 Direction = Vector3.UnitX` | `YamaEngine/Physics/WindFieldSystem.cs` | 76 |
| `Direction` | `ZoneEffect` | `Vector3 Direction` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2107 |
| `Dirt` | `PacejkaTireModel` | `static PacejkaTireModel Dirt` | `YamaEngine/Physics/VehiclePhysics.cs` | 109 |
| `DisableCcd` | `ContinuousCollisionDetector` | `void DisableCcd(int bodyId)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 199 |
| `DisableCcdForSlowBodies` | `TuningAdvice` | `bool DisableCcdForSlowBodies` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1580 |
| `DisableCollision` | `PhysicsLayerCollisionMatrix` | `void DisableCollision(PhysicsLayer layerA, PhysicsLayer layerB)` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 299 |
| `DisallowCollision` | `SceneCollisionFilter` | `void DisallowCollision(PhysicsSceneHandle a, PhysicsSceneHandle b)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 225 |
| `Dispatch` | `ClothGPUSimulator` | `void Dispatch(float dt, Vector3 gravity, Vector3 collisionCenter,` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 518 |
| `Dispatch` | `CollisionDispatcher` | `void Dispatch(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 305 |
| `DispatchEvents` | `CollisionEventSystem` | `void DispatchEvents()` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 368 |
| `Dispose` | `BuoyancySystem` | `void Dispose()` | `YamaEngine/Physics/BuoyancySystem.cs` | 1006 |
| `Dispose` | `CharacterController` | `void Dispose()` | `YamaEngine/Physics/CharacterController.cs` | 436 |
| `Dispose` | `CharacterControllerSystem` | `void Dispose()` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1518 |
| `Dispose` | `Constraint` | `void Dispose()` | `YamaEngine/Physics/Constraints.cs` | 122 |
| `Dispose` | `JobGraph` | `void Dispose()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1307 |
| `Dispose` | `MagnetismSystem` | `void Dispose()` | `YamaEngine/Physics/MagnetismSystem.cs` | 745 |
| `Dispose` | `ParticlePhysicsSystem` | `void Dispose()` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1119 |
| `Dispose` | `PhysXWorld` | `void Dispose()` | `YamaEngine/Physics/PhysXIntegration.cs` | 452 |
| `Dispose` | `PhysicsAutoSaver` | `void Dispose()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2539 |
| `Dispose` | `PhysicsBinaryReader` | `void Dispose()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 543 |
| `Dispose` | `PhysicsBinaryWriter` | `void Dispose()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 386 |
| `Dispose` | `PhysicsDebugger` | `void Dispose()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 423 |
| `Dispose` | `PhysicsJobBatch` | `void Dispose()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 776 |
| `Dispose` | `PhysicsJobSystem` | `void Dispose()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 900 |
| `Dispose` | `PhysicsSceneInstance` | `void Dispose()` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 195 |
| `Dispose` | `PhysicsSceneManager` | `void Dispose()` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 373 |
| `Dispose` | `PhysicsWorker` | `void Dispose()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 680 |
| `Dispose` | `PhysicsWorld` | `void Dispose()` | `YamaEngine/Physics/PhysicsWorld.cs` | 141 |
| `Dispose` | `PhysicsWorldReal` | `void Dispose()` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 792 |
| `Dispose` | `PhysicsWorldStats` | `void Dispose()` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1175 |
| `Dispose` | `PhysicsWorldSystem` | `void Dispose()` | `YamaEngine/Physics/PhysicsSystem.cs` | 242 |
| `Dispose` | `PipelineStats` | `void Dispose()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1592 |
| `Dispose` | `ProfileScope` | `void Dispose()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 185 |
| `Dispose` | `RagdollManager` | `void Dispose()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1918 |
| `Dispose` | `RagdollPhysicsSystem` | `void Dispose()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1786 |
| `Dispose` | `RigidbodyComponent` | `void Dispose()` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 449 |
| `Dispose` | `UnityCharacterController` | `void Dispose()` | `YamaEngine/Physics/UnityCharacterController.cs` | 393 |
| `Dispose` | `UnityJoint` | `virtual void Dispose()` | `YamaEngine/Physics/UnityJointSystem.cs` | 147 |
| `Dispose` | `VectorField` | `void Dispose()` | `YamaEngine/Physics/PhysicsField.cs` | 907 |
| `Dispose` | `WindFieldSystem` | `void Dispose()` | `YamaEngine/Physics/WindFieldSystem.cs` | 916 |
| `Dist` | `NarrowphaseSystem` | `float Dist` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 824 |
| `Distance` | `CharacterCollisionInfo` | `float Distance` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 288 |
| `Distance` | `EPAContactInfo` | `float Distance` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1311 |
| `Distance` | `EPATriangle` | `float Distance` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1220 |
| `Distance` | `GJK` | `static float Distance(GJKSupportFunction supportA, GJKSupportFunction supportB, out PhysicsVector3 closestA, out PhysicsVector3 closestB)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1114 |
| `Distance` | `RaycastHit` | `float Distance` | `YamaEngine/Physics/PhysXIntegration.cs` | 140 |
| `Distance` | `RaycastHitData` | `float Distance` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1862 |
| `Distance` | `RaycastHitEx` | `float Distance` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 35 |
| `Distance` | `RaycastResult` | `float Distance` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1251 |
| `Distance` | `RealPlaneShape` | `float Distance` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2455 |
| `Distance` | `ThirdPersonFollowCamera` | `float Distance` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2470 |
| `DistanceBasedLOD` | `LODConfig` | `bool DistanceBasedLOD = true` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 936 |
| `DistanceJoint` | `DistanceJoint` | `DistanceJoint(RigidBody bodyA, RigidBody bodyB,` | `YamaEngine/Physics/ConstraintSystem.cs` | 198 |
| `DistancePBDConstraint` | `DistancePBDConstraint` | `DistancePBDConstraint(int a, int b, float restLength, float stiffness = 1.0f)` | `YamaEngine/Physics/PBDSolver.cs` | 94 |
| `DistanceSquaredToAABB` | `ShapeQuery` | `static float DistanceSquaredToAABB(Vector3 point, Vector3 min, Vector3 max)` | `YamaEngine/Physics/ShapeDatabase.cs` | 803 |
| `DistanceToCamera` | `BodyLODInfo` | `float DistanceToCamera` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1009 |
| `Distribute` | `Differential` | `void Distribute(float inputTorque, WheelComponent left, WheelComponent right)` | `YamaEngine/Physics/VehiclePhysics.cs` | 584 |
| `Dof6SpringConstraint` | `Dof6SpringConstraint` | `Dof6SpringConstraint(int bodyA, int bodyB,` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1129 |
| `DomainSize` | `FluidConfig` | `PhysicsVector3 DomainSize` | `YamaEngine/Physics/FluidParticleSystem.cs` | 171 |
| `Dot` | `PhysicsVector2` | `float Dot(PhysicsVector2 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 286 |
| `Dot` | `PhysicsVector3` | `float Dot(PhysicsVector3 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 112 |
| `DownForce` | `VehiclePhysicsSystem` | `float DownForce = 0f;             // 空气下压力系数` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 155 |
| `DownshiftRPM` | `Transmission` | `float DownshiftRPM = 2000f` | `YamaEngine/Physics/VehiclePhysics.cs` | 508 |
| `Drag` | `ParticleEmitterConfig` | `float Drag = 0.5f` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 147 |
| `Drag` | `RigidbodyComponent` | `float Drag` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 148 |
| `DragCoefficient` | `ForceFieldComponent` | `float DragCoefficient` | `YamaEngine/Physics/ForceFieldSystem.cs` | 336 |
| `DragCoefficient` | `VehicleAerodynamics` | `float DragCoefficient = 0.32f` | `YamaEngine/Physics/VehiclePhysics.cs` | 764 |
| `DragCoefficient` | `VelocityApplicationMode` | `float DragCoefficient` | `YamaEngine/Physics/PhysicsField.cs` | 954 |
| `DragForce` | `DragForce` | `DragForce(float linear, float quadratic)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 647 |
| `Draw` | `PhysicsDebugOverlay` | `void Draw()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2346 |
| `DrawAABB` | `PhysicsDebugger` | `void DrawAABB(Vector3 min, Vector3 max, Vector4 color,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 711 |
| `DrawArrow` | `PhysicsDebugger` | `void DrawArrow(Vector3 start, Vector3 end, Vector4 color,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 606 |
| `DrawAxes` | `PhysicsDebugger` | `void DrawAxes(Vector3 origin, float length = 1f, bool depthTest = true)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 868 |
| `DrawBody` | `PhysicsDebugger` | `void DrawBody(BodyDebugData body)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1312 |
| `DrawBroadphasePair` | `PhysicsDebugger` | `void DrawBroadphasePair(BroadphasePairDebugData pair)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1701 |
| `DrawCapsule` | `PhysicsDebugger` | `void DrawCapsule(Vector3 center, Quaternion rotation,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 792 |
| `DrawCircle` | `PhysicsDebugger` | `void DrawCircle(Vector3 center, Vector3 normal, float radius, Vector4 color,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 636 |
| `DrawConstraint` | `PhysicsDebugger` | `void DrawConstraint(ConstraintDebugData constraint)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1557 |
| `DrawContact` | `PhysicsDebugger` | `void DrawContact(ContactDebugData contact)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1513 |
| `DrawConvexHull` | `PhysicsDebugger` | `void DrawConvexHull(Vector3[] vertices, Vector4 color,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 900 |
| `DrawCross` | `PhysicsDebugger` | `void DrawCross(Vector3 pos, float size, Vector4 color,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 596 |
| `DrawCylinder` | `PhysicsDebugger` | `void DrawCylinder(Vector3 center, Quaternion rotation,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 823 |
| `DrawExplosion` | `PhysicsDebugger` | `void DrawExplosion(Vector3 center, float currentRadius, float maxRadius,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1873 |
| `DrawForceField` | `PhysicsDebugger` | `void DrawForceField(Vector3 center, float radius, Vector3 fieldDirection,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1843 |
| `DrawGrid` | `PhysicsDebugger` | `void DrawGrid(Vector3 center, float cellSize, int extent,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 879 |
| `DrawInertiaAxes` | `PhysicsDebugger` | `void DrawInertiaAxes(BodyDebugData body, Vector4 color)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1498 |
| `DrawIsland` | `PhysicsDebugger` | `void DrawIsland(IslandDebugData island)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1654 |
| `DrawLine` | `PhysicsDebugger` | `void DrawLine(Vector3 a, Vector3 b, Vector4 color,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 503 |
| `DrawLineGradient` | `PhysicsDebugger` | `void DrawLineGradient(Vector3 a, Vector3 b, Vector4 colorA, Vector4 colorB,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 525 |
| `DrawLineStrip` | `PhysicsDebugger` | `void DrawLineStrip(Vector3[] points, Vector4 color, bool closed = false,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 935 |
| `DrawOBB` | `PhysicsDebugger` | `void DrawOBB(Vector3 center, Quaternion rotation, Vector3 halfExtents, Vector4 color,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 742 |
| `DrawPlane` | `PhysicsDebugger` | `void DrawPlane(Vector3 point, Vector3 normal, float size, Vector4 color,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 845 |
| `DrawPoint` | `PhysicsDebugger` | `void DrawPoint(Vector3 pos, Vector4 color, float size = 0f,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 546 |
| `DrawRaycast` | `PhysicsDebugger` | `void DrawRaycast(RaycastDebugData raycast)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1676 |
| `DrawSelectedBodyInfo` | `PhysicsDebugger` | `void DrawSelectedBodyInfo(Vector2 screenStart)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1105 |
| `DrawShapeWireframe` | `PhysicsDebugger` | `void DrawShapeWireframe(BodyDebugData body, Vector4 color)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1430 |
| `DrawSphere` | `PhysicsDebugger` | `void DrawSphere(Vector3 center, float radius, Vector4 color,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 777 |
| `DrawStats` | `PhysicsDebugger` | `void DrawStats(Vector2 screenStart)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1187 |
| `DrawText3D` | `PhysicsDebugger` | `void DrawText3D(Vector3 pos, string text, Vector4 color,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 663 |
| `DrawTextScreen` | `PhysicsDebugger` | `void DrawTextScreen(Vector2 screenPos, string text, Vector4 color,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 685 |
| `DrawTrajectory` | `PhysicsDebugger` | `void DrawTrajectory(Vector3[] points, Vector4 color, bool showVelocities = false)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1897 |
| `DrawTriangle` | `PhysicsDebugger` | `void DrawTriangle(Vector3 a, Vector3 b, Vector3 c, Vector4 color,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 565 |
| `DrawTriangleFilled` | `PhysicsDebugger` | `void DrawTriangleFilled(Vector3 a, Vector3 b, Vector3 c, Vector4 color,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 575 |
| `DrawWarnings` | `PhysicsDebugger` | `void DrawWarnings(Vector2 screenStart)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1066 |
| `DrawWorld` | `PhysicsDebugger` | `void DrawWorld(IPhysicsDebugDataProvider world)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1231 |
| `DrawnPrimitives` | `DebugStatsSnapshot` | `int DrawnPrimitives` | `YamaEngine/Physics/PhysicsDebugger.cs` | 327 |
| `DrawnTexts` | `DebugStatsSnapshot` | `int DrawnTexts` | `YamaEngine/Physics/PhysicsDebugger.cs` | 328 |
| `DriveDamping` | `RagdollJoint` | `float DriveDamping = 5f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 446 |
| `DriveStiffness` | `RagdollJoint` | `float DriveStiffness = 50f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 445 |
| `DriveTargetRotation` | `RagdollJoint` | `Quaternion DriveTargetRotation = Quaternion.Identity` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 447 |
| `DriveTorque` | `WheelComponent` | `float DriveTorque` | `YamaEngine/Physics/VehiclePhysics.cs` | 306 |
| `DriverCharacter` | `CharacterPresets` | `static CharacterConfig DriverCharacter` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1825 |
| `DryAsphalt` | `PacejkaTireModel` | `static PacejkaTireModel DryAsphalt` | `YamaEngine/Physics/VehiclePhysics.cs` | 93 |
| `Dt` | `IntegrateIslandJob` | `float Dt` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 161 |
| `Dt` | `IntegratePositionJob` | `float Dt` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 509 |
| `Dt` | `IntegrateVelocityJob` | `float Dt` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 471 |
| `Dt` | `SleepCheckJob` | `float Dt` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 557 |
| `Dust` | `ParticleEffectPresets` | `static ParticleEmitterConfig Dust` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1298 |
| `DynamicAABBTree` | `BroadphaseSystem` | `DynamicAABBTree()` | `YamaEngine/Physics/BroadphaseSystem.cs` | 473 |
| `DynamicAABBTree` | `DynamicAABBTree` | `DynamicAABBTree()` | `YamaEngine/Physics/BroadphaseReal.cs` | 52 |
| `DynamicBodyCount` | `PhysicsWorldStats` | `int DynamicBodyCount` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 310 |
| `DynamicFriction` | `EnhancedContactSolverData` | `float DynamicFriction` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 83 |
| `DynamicFriction` | `FrictionConfig` | `float DynamicFriction` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 36 |
| `DynamicFriction` | `PhysicsMaterialEnhanced` | `float DynamicFriction` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 21 |
| `E` | `PacejkaTireModel` | `float E` | `YamaEngine/Physics/VehiclePhysics.cs` | 85 |
| `EPA` | `NarrowphaseSystem` | `bool EPA(ISupportShape a, ISupportShape b, Vector3 initial,` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 827 |
| `EffectiveDensity` | `BuoyantBody` | `float EffectiveDensity` | `YamaEngine/Physics/BuoyancySystem.cs` | 380 |
| `ElapsedTime` | `ParticleEmitter` | `float ElapsedTime` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 294 |
| `ElapsedTime` | `RagdollPhysicsSystem` | `float ElapsedTime` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 780 |
| `ElapsedTime` | `RagdollSnapshot` | `float ElapsedTime` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 2047 |
| `ElectromagneticInductionCalculator` | `ElectromagneticInductionCalculator` | `ElectromagneticInductionCalculator(MagnetismSystem system)` | `YamaEngine/Physics/MagnetismSystem.cs` | 843 |
| `Emit` | `ParticleEmitter` | `void Emit(float dt, ParticleData data, List<int> emittedIndices)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 309 |
| `EmitAccumulator` | `ParticleEmitter` | `float EmitAccumulator` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 291 |
| `EmitBurst` | `ParticlePhysicsSystem` | `void EmitBurst(Vector3 center, int count, float speed, float lifetime,` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 629 |
| `EmitOnStart` | `ParticleEmitterConfig` | `bool EmitOnStart = true` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 156 |
| `EmitRate` | `ParticleEmitterConfig` | `float EmitRate = 10f;            // 每秒发射数` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 135 |
| `EmitSpeed` | `ParticleEmitterConfig` | `float EmitSpeed = 5f` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 136 |
| `EmittedCount` | `ParticleEmitter` | `int EmittedCount` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 292 |
| `Emitters` | `ParticlePhysicsSystem` | `IReadOnlyList<ParticleEmitter> Emitters` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 536 |
| `Enable` | `DebugDrawConfig` | `bool Enable = true` | `YamaEngine/Physics/PhysicsDebugger.cs` | 189 |
| `Enable` | `PhysicsAutoSaver` | `bool Enable` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2462 |
| `EnableABS` | `BrakeSystem` | `bool EnableABS = true` | `YamaEngine/Physics/VehiclePhysics.cs` | 695 |
| `EnableBendConstraint` | `RopeSimulationSystem` | `void EnableBendConstraint(bool enable, float stiffness = 0.1f)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 86 |
| `EnableBouncing` | `ParticleSystemConfig` | `bool EnableBouncing` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 99 |
| `EnableCCD` | `PhysXWorld` | `bool EnableCCD` | `YamaEngine/Physics/PhysXIntegration.cs` | 189 |
| `EnableCCD` | `PhysicsEngineEnhanced` | `bool EnableCCD` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 118 |
| `EnableCCD` | `PhysicsWorldV2Settings` | `bool EnableCCD = false` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 77 |
| `EnableCaching` | `CollisionDispatcher` | `bool EnableCaching` | `YamaEngine/Physics/CollisionDispatcher.cs` | 132 |
| `EnableCcd` | `ContinuousCollisionDetector` | `void EnableCcd(int bodyId)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 193 |
| `EnableCollision` | `ParticleSystemConfig` | `bool EnableCollision` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 86 |
| `EnableCollision` | `PhysicsBodyInfo` | `bool EnableCollision = true` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2267 |
| `EnableCollision` | `PhysicsConstraintInfo` | `bool EnableCollision` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2343 |
| `EnableCollision` | `PhysicsLayerCollisionMatrix` | `void EnableCollision(PhysicsLayer layerA, PhysicsLayer layerB)` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 288 |
| `EnableCollision` | `SerializedBody` | `bool EnableCollision = true` | `YamaEngine/Physics/PhysicsSerialization.cs` | 305 |
| `EnableCollision` | `SerializedConstraint` | `bool EnableCollision` | `YamaEngine/Physics/PhysicsSerialization.cs` | 325 |
| `EnableDrive` | `RagdollJoint` | `bool EnableDrive` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 444 |
| `EnableESP` | `BrakeSystem` | `bool EnableESP = true` | `YamaEngine/Physics/VehiclePhysics.cs` | 701 |
| `EnableEdgeFilter` | `PhysicsWorld` | `void EnableEdgeFilter(bool enabled)` | `YamaEngine/Physics/PhysicsWorld.cs` | 475 |
| `EnableIslandDecomposition` | `PhysicsWorldV2Settings` | `bool EnableIslandDecomposition = true` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 53 |
| `EnableLOD` | `ParticleSystemConfig` | `bool EnableLOD` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 93 |
| `EnableMultithreading` | `PhysicsWorldV2Settings` | `bool EnableMultithreading = true` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 50 |
| `EnablePressure` | `SoftBodyPhysicsSystem` | `bool EnablePressure` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 113 |
| `EnablePseudoVelocity` | `StabilityParams` | `bool EnablePseudoVelocity` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1361 |
| `EnableSelfCollision` | `ParticleSystemConfig` | `bool EnableSelfCollision` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 87 |
| `EnableSelfCollision` | `RagdollBone` | `bool EnableSelfCollision` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 182 |
| `EnableSelfCollision` | `RagdollConfig` | `bool EnableSelfCollision = false` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 497 |
| `EnableSleep` | `PhysicsEngineEnhanced` | `bool EnableSleep` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 114 |
| `EnableSleeping` | `ParticleSystemConfig` | `bool EnableSleeping` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 90 |
| `EnableSleeping` | `PhysicsWorldV2Settings` | `bool EnableSleeping = true` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 56 |
| `EnableSleeping` | `TuningAdvice` | `bool EnableSleeping` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1579 |
| `EnableStressAccumulation` | `DestructionSystem` | `void EnableStressAccumulation(bool enable)` | `YamaEngine/Physics/DestructionSystem.cs` | 68 |
| `EnableSwingSpring` | `RagdollJoint` | `bool EnableSwingSpring` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 428 |
| `EnableTCS` | `BrakeSystem` | `bool EnableTCS = true` | `YamaEngine/Physics/VehiclePhysics.cs` | 698 |
| `EnableTwistSpring` | `RagdollJoint` | `bool EnableTwistSpring` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 433 |
| `EnableWarmStarting` | `StabilityParams` | `bool EnableWarmStarting` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1363 |
| `EnableWarnings` | `PerformanceWarningConfig` | `bool EnableWarnings = true` | `YamaEngine/Physics/PhysicsProfiler.cs` | 623 |
| `EnableWind` | `ForceFieldSystem` | `bool EnableWind` | `YamaEngine/Physics/ForceFieldSystem.cs` | 710 |
| `EnableWind` | `ParticleSystemConfig` | `bool EnableWind` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 97 |
| `Enabled` | `CCDConfig` | `bool Enabled` | `YamaEngine/Physics/CCDSystem.cs` | 34 |
| `Enabled` | `ClothComponent` | `bool Enabled` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 158 |
| `Enabled` | `ColliderComponent` | `bool Enabled` | `YamaEngine/Physics/UnityColliderSystem.cs` | 74 |
| `Enabled` | `ConstraintData` | `bool Enabled = true` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 172 |
| `Enabled` | `DestructibleComponent` | `bool Enabled` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 661 |
| `Enabled` | `ForceFieldComponent` | `bool Enabled` | `YamaEngine/Physics/ForceFieldSystem.cs` | 345 |
| `Enabled` | `PhysicsFieldComponent` | `bool Enabled` | `YamaEngine/Physics/PhysicsField.cs` | 1081 |
| `Enabled` | `PhysicsIsland` | `bool Enabled` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 216 |
| `Enabled` | `PhysicsJoint` | `bool Enabled` | `YamaEngine/Physics/ConstraintSystem.cs` | 86 |
| `Enabled` | `PhysicsProfiler` | `bool Enabled` | `YamaEngine/Physics/PhysicsProfiler.cs` | 223 |
| `Enabled` | `UnityClothComponent` | `bool Enabled` | `YamaEngine/Physics/UnityClothSystem.cs` | 219 |
| `Enabled` | `WindField` | `bool Enabled = true` | `YamaEngine/Physics/ForceFieldSystem.cs` | 622 |
| `End` | `GizmoLine` | `Vector3 End` | `YamaEngine/Physics/ForceFieldSystem.cs` | 893 |
| `End` | `RaycastDebugData` | `Vector3 End` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2273 |
| `EndFrame` | `GlobalProfiler` | `static void EndFrame()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 821 |
| `EndFrame` | `PhysicsDebugger` | `void EndFrame()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 462 |
| `EndFrame` | `PhysicsProfiler` | `void EndFrame()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 259 |
| `EndIndex` | `BroadphaseJob` | `int EndIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 224 |
| `EndIndex` | `CollisionPair` | `int EndIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 280 |
| `EndIndex` | `ContactConstraint` | `int EndIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 354 |
| `EndIndex` | `IntegratePositionJob` | `int EndIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 503 |
| `EndIndex` | `IntegrateVelocityJob` | `int EndIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 463 |
| `EndIndex` | `ParallelForJob` | `int EndIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 126 |
| `EndIndex` | `SleepCheckJob` | `int EndIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 548 |
| `EndIndex` | `UpdateAabbJob` | `int EndIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 428 |
| `EndManualScope` | `PhysicsProfiler` | `void EndManualScope()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 346 |
| `EndSize` | `ParticleEmitterConfig` | `float EndSize = 0.01f` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 144 |
| `EndUpdate` | `BroadphaseSystem` | `void EndUpdate()` | `YamaEngine/Physics/BroadphaseSystem.cs` | 906 |
| `Enemy` | `PhysicsLayers` | `const ushort Enemy = 1 << 2` | `YamaEngine/Physics/PhysicsLayers.cs` | 22 |
| `EnergySleepThreshold` | `SleepManager` | `float EnergySleepThreshold = 0.005f` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1691 |
| `EnergySleepThreshold` | `SleepSettings` | `float EnergySleepThreshold` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 768 |
| `Engine` | `WheeledVehicleComponent` | `EngineModel Engine` | `YamaEngine/Physics/VehiclePhysics.cs` | 899 |
| `EngineBrakingTorque` | `EngineModel` | `float EngineBrakingTorque = 40f` | `YamaEngine/Physics/VehiclePhysics.cs` | 425 |
| `EngineModel` | `EngineModel` | `EngineModel()` | `YamaEngine/Physics/VehiclePhysics.cs` | 427 |
| `EngineName` | `PhysicsSceneData` | `string EngineName = "YamaEngine.Physics"` | `YamaEngine/Physics/PhysicsSerialization.cs` | 192 |
| `EnhancedFluidSystem` | `EnhancedFluidSystem` | `EnhancedFluidSystem(` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 358 |
| `EnhancedInternalEdgeRemoval` | `NativeBodyCreationSettings` | `byte EnhancedInternalEdgeRemoval` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 128 |
| `EnhancedPhysicsBody` | `EnhancedPhysicsBody` | `EnhancedPhysicsBody(int id)` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 61 |
| `Enqueue` | `CharacterEventQueue` | `void Enqueue(CharacterEvent evt)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2012 |
| `EnqueueJob` | `PhysicsJobSystem` | `void EnqueueJob(IPhysicsJob job, Action<IPhysicsJob>? callback = null)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 912 |
| `EntityA` | `CollisionEvent` | `int EntityA` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 49 |
| `EntityB` | `CollisionEvent` | `int EntityB` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 52 |
| `EntityId` | `CharacterEvent` | `int EntityId` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1996 |
| `EntityId` | `ChunkState` | `int EntityId` | `YamaEngine/Physics/DestructibleSystem.cs` | 565 |
| `EntityId` | `PhysicsBodyInfo` | `int EntityId` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2246 |
| `EntityId` | `RagdollInstance` | `int EntityId` | `YamaEngine/Physics/RagdollSystem.cs` | 119 |
| `EntityId` | `RaycastHitEx` | `int EntityId` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 41 |
| `EntityId` | `RigidbodyComponent` | `int EntityId` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 111 |
| `EntityId` | `SerializedBody` | `int EntityId` | `YamaEngine/Physics/PhysicsSerialization.cs` | 270 |
| `EntityId` | `WheeledVehicleComponent` | `int EntityId` | `YamaEngine/Physics/VehiclePhysics.cs` | 890 |
| `EntityIdA` | `ContactPoint` | `int EntityIdA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 89 |
| `EntityIdB` | `ContactPoint` | `int EntityIdB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 91 |
| `EnumerateShapes` | `ShapeDatabase` | `IEnumerable<(ShapeId id, ICollisionShape shape, string? name)> EnumerateShapes()` | `YamaEngine/Physics/ShapeDatabase.cs` | 604 |
| `Enumerator` | `Enumerator` | `Enumerator(SpanRef<T> span)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 501 |
| `Equals` | `AABB` | `bool Equals(AABB other)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 105 |
| `Equals` | `AABB` | `override bool Equals(object? obj)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 106 |
| `Equals` | `BodyHandle` | `bool Equals(BodyHandle other)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 101 |
| `Equals` | `BodyHandle` | `override bool Equals(object? obj)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 102 |
| `Equals` | `CharacterHandle` | `bool Equals(CharacterHandle o)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 305 |
| `Equals` | `CharacterHandle` | `override bool Equals(object? obj)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 306 |
| `Equals` | `PhysicsMaterial` | `bool Equals(PhysicsMaterial? other)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 321 |
| `Equals` | `PhysicsMaterial` | `override bool Equals(object? obj)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 333 |
| `Equals` | `PhysicsSceneHandle` | `bool Equals(PhysicsSceneHandle o)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 71 |
| `Equals` | `PhysicsSceneHandle` | `override bool Equals(object? obj)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 72 |
| `Equals` | `PhysicsSystemHandle` | `bool Equals(PhysicsSystemHandle o)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 271 |
| `Equals` | `PhysicsSystemHandle` | `override bool Equals(object? obj)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 272 |
| `Equals` | `ShapeHandle` | `bool Equals(ShapeHandle o)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 294 |
| `Equals` | `ShapeHandle` | `override bool Equals(object? obj)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 295 |
| `Equals` | `ShapeId` | `bool Equals(ShapeId other)` | `YamaEngine/Physics/ShapeDatabase.cs` | 32 |
| `Equals` | `ShapeId` | `override bool Equals(object? obj)` | `YamaEngine/Physics/ShapeDatabase.cs` | 33 |
| `Equals` | `ShapeSettingsHandle` | `bool Equals(ShapeSettingsHandle o)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 283 |
| `Equals` | `ShapeSettingsHandle` | `override bool Equals(object? obj)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 284 |
| `ErrorMessage` | `DeserializationResult` | `string? ErrorMessage` | `YamaEngine/Physics/PhysicsSerialization.cs` | 153 |
| `ErrorMessage` | `SerializationResult` | `string? ErrorMessage` | `YamaEngine/Physics/PhysicsSerialization.cs` | 120 |
| `Evaluate` | `Falloff` | `static float Evaluate(float normalizedDistance, FalloffType type, float lambda = 0.3f)` | `YamaEngine/Physics/PhysicsField.cs` | 78 |
| `Evaluate` | `PacejkaTireModel` | `readonly float Evaluate(float x)` | `YamaEngine/Physics/VehiclePhysics.cs` | 120 |
| `EvaluateFalloff` | `ForceFieldShape` | `readonly float EvaluateFalloff(Vector3 position, ForceFieldFalloffType falloffType, float lambda = 0.3f)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 198 |
| `EvaluateFalloff` | `PhysicsFieldVolume` | `readonly float EvaluateFalloff(Vector3 position)` | `YamaEngine/Physics/PhysicsField.cs` | 241 |
| `EventFilter` | `CollisionEventSystem` | `CollisionEventFilterCallback? EventFilter` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 229 |
| `Events` | `ContinuousCollisionDetector` | `IReadOnlyList<CcdEvent> Events` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 182 |
| `Everything` | `PhysicsLayerMask` | `const uint Everything = 0xFFFFFFFF` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 102 |
| `EvolutionSpeed` | `NoiseField` | `float EvolutionSpeed` | `YamaEngine/Physics/PhysicsField.cs` | 687 |
| `EvolutionSpeed` | `WindField` | `float EvolutionSpeed = 0.15f` | `YamaEngine/Physics/ForceFieldSystem.cs` | 619 |
| `Execute` | `BroadphaseJob` | `void Execute()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 239 |
| `Execute` | `CollisionPair` | `void Execute()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 291 |
| `Execute` | `ContactConstraint` | `void Execute()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 364 |
| `Execute` | `IntegrateIslandJob` | `void Execute()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 179 |
| `Execute` | `IntegratePositionJob` | `void Execute()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 514 |
| `Execute` | `IntegrateVelocityJob` | `void Execute()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 478 |
| `Execute` | `JobGraph` | `void Execute()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1247 |
| `Execute` | `ParallelForJob` | `void Execute()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 140 |
| `Execute` | `PhysicsDebugConsole` | `string Execute(string input)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2402 |
| `Execute` | `SimpleActionJob` | `void Execute()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1742 |
| `Execute` | `SleepCheckJob` | `void Execute()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 562 |
| `Execute` | `UpdateAabbJob` | `void Execute()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 434 |
| `Expand` | `AABBShape` | `void Expand(PhysicsVector3 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1514 |
| `Expand` | `EPA` | `static EPAContactInfo Expand(` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1322 |
| `Explosion` | `ParticleEffectPresets` | `static ParticleEmitterConfig Explosion` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1139 |
| `ExportAll` | `ShapeDatabase` | `List<ShapeExportData> ExportAll()` | `YamaEngine/Physics/ShapeDatabase.cs` | 622 |
| `ExportCSV` | `PhysicsProfiler` | `string ExportCSV()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 550 |
| `ExportSectionsCSV` | `PhysicsProfiler` | `string ExportSectionsCSV()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 567 |
| `ExportToBullet` | `PhysicsSceneExporter` | `string ExportToBullet(PhysicsSceneData scene)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2356 |
| `ExportToCsv` | `PhysicsSceneExporter` | `string ExportToCsv(PhysicsSceneData scene)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2428 |
| `ExportToObj` | `PhysicsSceneExporter` | `string ExportToObj(PhysicsSceneData scene)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2385 |
| `Extensions` | `WheeledVehicleComponent` | `List<IVehicleExtension> Extensions` | `YamaEngine/Physics/VehiclePhysics.cs` | 917 |
| `Extents` | `AABBShape` | `PhysicsVector3 Extents` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1486 |
| `ExternalForce` | `CharacterInput` | `Vector3 ExternalForce` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 387 |
| `ExternalVelocity` | `CharacterInput` | `Vector3 ExternalVelocity` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 390 |
| `ExtraAngularDamping` | `PhysicsMaterial` | `float ExtraAngularDamping` | `YamaEngine/Physics/PhysicsMaterial.cs` | 81 |
| `ExtraAxis` | `PhysicsIsland` | `Vector3 ExtraAxis` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 219 |
| `ExtraLinearDamping` | `PhysicsMaterial` | `float ExtraLinearDamping` | `YamaEngine/Physics/PhysicsMaterial.cs` | 78 |
| `ExtraMax` | `ConstraintData` | `float ExtraMax` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 178 |
| `ExtraMax` | `PhysicsIsland` | `float ExtraMax` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 221 |
| `ExtraMin` | `ConstraintData` | `float ExtraMin` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 177 |
| `ExtraMin` | `PhysicsIsland` | `float ExtraMin` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 220 |
| `ExtractBasis` | `PhysicsMatrix3x3` | `void ExtractBasis(out PhysicsVector3 col0, out PhysicsVector3 col1, out PhysicsVector3 col2)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 580 |
| `ExtractHorizon` | `EPAMesh` | `List<(int a, int b)> ExtractHorizon(PhysicsVector3 direction)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1266 |
| `ExtractLines` | `PhysicsDebugger` | `int ExtractLines(Span<DebugVertex> outVertices)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1746 |
| `ExtractPoints` | `PhysicsDebugger` | `int ExtractPoints(Span<DebugVertex> outVertices, Span<float> outSizes)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1775 |
| `ExtractTRS` | `PhysicsMatrix4x4` | `void ExtractTRS(out PhysicsVector3 translation, out PhysicsQuaternion rotation, out PhysicsVector3 scale)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 676 |
| `ExtractTriangles` | `PhysicsDebugger` | `int ExtractTriangles(Span<DebugVertex> outVertices)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1760 |
| `FPSCharacter` | `CharacterPresets` | `static CharacterConfig FPSCharacter` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1684 |
| `FaceIndex` | `RaycastHit` | `uint FaceIndex` | `YamaEngine/Physics/PhysXIntegration.cs` | 142 |
| `Faces` | `ConvexMeshShape` | `int[][] Faces` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2239 |
| `FadeOldPrimitives` | `DebugDrawConfig` | `bool FadeOldPrimitives = false;     // 老图元淡出` | `YamaEngine/Physics/PhysicsDebugger.cs` | 289 |
| `Fail` | `DeserializationResult` | `static DeserializationResult Fail(string error)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 178 |
| `Fail` | `SerializationResult` | `static SerializationResult Fail(string error)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 143 |
| `FallMultiplier` | `UnityCharacterSettings` | `float FallMultiplier = 2.5f` | `YamaEngine/Physics/UnityCharacterController.cs` | 48 |
| `Falloff` | `ForceFieldComponent` | `ForceFieldFalloffType Falloff` | `YamaEngine/Physics/ForceFieldSystem.cs` | 321 |
| `Falloff` | `PhysicsFieldVolume` | `FalloffType Falloff` | `YamaEngine/Physics/PhysicsField.cs` | 138 |
| `Falloff` | `WindZone` | `WindFalloffMode Falloff = WindFalloffMode.Linear` | `YamaEngine/Physics/WindFieldSystem.cs` | 82 |
| `FalloffLambda` | `ForceFieldComponent` | `float FalloffLambda` | `YamaEngine/Physics/ForceFieldSystem.cs` | 324 |
| `FalloffLambda` | `PhysicsFieldVolume` | `float FalloffLambda` | `YamaEngine/Physics/PhysicsField.cs` | 141 |
| `FalloffWithDistance` | `RadialVectorField` | `bool FalloffWithDistance` | `YamaEngine/Physics/PhysicsField.cs` | 582 |
| `FanRange` | `WindZone` | `float FanRange = 10f;    // 锥距离` | `YamaEngine/Physics/WindFieldSystem.cs` | 81 |
| `Fast` | `CcdConfig` | `static CcdConfig Fast` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 98 |
| `FatAABB` | `DynamicTreeNode` | `AABBShape FatAABB` | `YamaEngine/Physics/BroadphaseReal.cs` | 35 |
| `Field` | `PhysicsFieldComponent` | `IPhysicsField? Field` | `YamaEngine/Physics/PhysicsField.cs` | 1078 |
| `FieldCount` | `VelocityApplicationMode` | `int FieldCount` | `YamaEngine/Physics/PhysicsField.cs` | 978 |
| `FieldDirection` | `MagneticSource` | `Vector3 FieldDirection = Vector3.UnitY; // 对UniformField` | `YamaEngine/Physics/MagnetismSystem.cs` | 68 |
| `FieldType` | `ForceField` | `PhysicsFieldType FieldType` | `YamaEngine/Physics/PhysicsField.cs` | 308 |
| `FieldType` | `ForceFieldComponent` | `ForceFieldType FieldType` | `YamaEngine/Physics/ForceFieldSystem.cs` | 315 |
| `FieldType` | `NoiseField` | `PhysicsFieldType FieldType` | `YamaEngine/Physics/PhysicsField.cs` | 675 |
| `FieldType` | `RadialVectorField` | `PhysicsFieldType FieldType` | `YamaEngine/Physics/PhysicsField.cs` | 570 |
| `FieldType` | `UniformVectorField` | `PhysicsFieldType FieldType` | `YamaEngine/Physics/PhysicsField.cs` | 539 |
| `FieldType` | `VectorField` | `PhysicsFieldType FieldType` | `YamaEngine/Physics/PhysicsField.cs` | 726 |
| `FieldType` | `VortexField` | `PhysicsFieldType FieldType` | `YamaEngine/Physics/PhysicsField.cs` | 617 |
| `Fields` | `VelocityApplicationMode` | `IReadOnlyList<IPhysicsField> Fields` | `YamaEngine/Physics/PhysicsField.cs` | 975 |
| `FilterBodyId` | `DebugDrawConfig` | `int FilterBodyId = 0` | `YamaEngine/Physics/PhysicsDebugger.cs` | 271 |
| `FilterLayer` | `DebugDrawConfig` | `int FilterLayer = -1` | `YamaEngine/Physics/PhysicsDebugger.cs` | 273 |
| `FinalDrive` | `Transmission` | `float FinalDrive = 3.7f` | `YamaEngine/Physics/VehiclePhysics.cs` | 496 |
| `FinalDriveRatio` | `Drivetrain` | `float FinalDriveRatio = 3.7f;     // 主减速比` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 96 |
| `Find` | `PhysicsMaterialTable` | `PhysicsMaterial? Find(string name)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 529 |
| `FindByName` | `PhysicsMaterialPresets` | `static PhysicsMaterial? FindByName(string name)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 474 |
| `FindPairs` | `BroadphaseSystem` | `List<CandidatePair> FindPairs(List<BodySlot> bodies)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 265 |
| `Fire` | `ParticleEffectPresets` | `static ParticleEmitterConfig Fire` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1206 |
| `FireEvents` | `PhysicsWorldReal` | `void FireEvents()` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 747 |
| `FirstRecord` | `ProfileEntry` | `DateTime FirstRecord` | `YamaEngine/Physics/PhysicsProfiler.cs` | 72 |
| `FixDegenerateTriangles` | `CollisionCookingOptions` | `bool FixDegenerateTriangles = true` | `YamaEngine/Physics/CollisionBaker.cs` | 71 |
| `FixedJoint` | `FixedJoint` | `FixedJoint(RigidBody bodyA, RigidBody bodyB,` | `YamaEngine/Physics/ConstraintSystem.cs` | 826 |
| `FixedTimeStep` | `PhysicsWorldV2Settings` | `float FixedTimeStep = 1f / 60f` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 35 |
| `FixedTimestep` | `NativePhysicsSettings` | `float FixedTimestep` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 95 |
| `FixedTimestep` | `PhysXWorld` | `float FixedTimestep` | `YamaEngine/Physics/PhysXIntegration.cs` | 185 |
| `FixedTimestep` | `PhysicsSceneConfig` | `float FixedTimestep` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 25 |
| `FixedTimestep` | `PhysicsSceneData` | `float FixedTimestep = 1f / 60f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 195 |
| `FixedTimestep` | `PhysicsWorld` | `float FixedTimestep` | `YamaEngine/Physics/PhysicsWorld.cs` | 72 |
| `FixedTimestep` | `PhysicsWorldConfig` | `float FixedTimestep` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 49 |
| `FixedTimestep` | `PhysicsWorldReal` | `float FixedTimestep` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 145 |
| `FixedTimestep` | `PhysicsWorldSettings` | `float FixedTimestep = 1f / 60f` | `YamaEngine/Physics/PhysicsWorld.cs` | 36 |
| `FlagPhysics` | `FlagPhysics` | `FlagPhysics(int width, int height, Vector3 startPos, Vector3 flagDir, Vector3 upDir,` | `YamaEngine/Physics/WindFieldSystem.cs` | 1026 |
| `Flags` | `RaycastHit` | `uint Flags` | `YamaEngine/Physics/PhysXIntegration.cs` | 145 |
| `FloatPrecision` | `SerializationOptions` | `int FloatPrecision = 6` | `YamaEngine/Physics/PhysicsSerialization.cs` | 87 |
| `Fluid` | `WaterBody` | `FluidProperties Fluid` | `YamaEngine/Physics/BuoyancySystem.cs` | 214 |
| `FluidParticleCount` | `EnhancedFluidStats` | `int FluidParticleCount` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 800 |
| `FluidSimulationSystem` | `FluidSimulationSystem` | `FluidSimulationSystem(` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 123 |
| `Flush` | `PhysicsBinaryWriter` | `void Flush()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 382 |
| `FoamColor` | `EnhancedFluidSystem` | `Vector3 FoamColor` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 345 |
| `FoamParticleCount` | `EnhancedFluidStats` | `int FoamParticleCount` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 801 |
| `FoamParticleCount` | `EnhancedFluidSystem` | `int FoamParticleCount` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 335 |
| `FoamParticles` | `EnhancedFluidSystem` | `IReadOnlyList<FoamParticle> FoamParticles` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 336 |
| `FoamThreshold` | `EnhancedFluidSystem` | `float FoamThreshold` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 349 |
| `FollowEntity` | `ForceFieldComponent` | `bool FollowEntity` | `YamaEngine/Physics/ForceFieldSystem.cs` | 348 |
| `FollowEntity` | `PhysicsFieldComponent` | `bool FollowEntity` | `YamaEngine/Physics/PhysicsField.cs` | 1084 |
| `ForBodyState` | `DebugColors` | `static Vector4 ForBodyState(BodyDebugState state)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 96 |
| `ForCollisionSeverity` | `DebugColors` | `static Vector4 ForCollisionSeverity(CollisionSeverity severity)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 111 |
| `Force` | `BodyDebugData` | `Vector3 Force` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2200 |
| `Force` | `ConstantForce` | `Vector3 Force` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 620 |
| `Force` | `FluidParticle` | `PhysicsVector3 Force` | `YamaEngine/Physics/FluidParticleSystem.cs` | 38 |
| `Force` | `FractureRequest` | `float Force` | `YamaEngine/Physics/DestructibleSystem.cs` | 76 |
| `Force` | `PhysicsBodyInfo` | `Vector3 Force` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2252 |
| `Force` | `RagdollBone` | `Vector3 Force` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 153 |
| `Force` | `RigidBody` | `PhysicsVector3 Force` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 43 |
| `Force` | `SelectedBodyInfo` | `Vector3 Force` | `YamaEngine/Physics/PhysicsDebugger.cs` | 352 |
| `Force` | `SerializedBody` | `Vector3 Force` | `YamaEngine/Physics/PhysicsSerialization.cs` | 280 |
| `ForceAccumulator` | `BodySlot` | `Vector3 ForceAccumulator` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 132 |
| `ForceAccumulator` | `EnhancedPhysicsBody` | `Vector3 ForceAccumulator` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 44 |
| `ForceAccumulator` | `PBDParticle` | `Vector3 ForceAccumulator` | `YamaEngine/Physics/PBDSolver.cs` | 39 |
| `ForceAccumulator` | `SPHFluidParticle` | `Vector3 ForceAccumulator` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 54 |
| `ForceAccumulator` | `SoftBodyParticle` | `Vector3 ForceAccumulator` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 19 |
| `ForceAccumulator` | `SoftParticle` | `Vector3 ForceAccumulator` | `YamaEngine/Physics/SoftBodySystem.cs` | 33 |
| `ForceColor` | `DebugDrawConfig` | `Vector4 ForceColor = DebugColors.Orange` | `YamaEngine/Physics/PhysicsDebugger.cs` | 232 |
| `ForceField` | `ForceField` | `ForceField()` | `YamaEngine/Physics/PhysicsField.cs` | 334 |
| `ForceFieldSystem` | `ForceFieldSystem` | `ForceFieldSystem(PhysicsWorld world)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 715 |
| `ForceFieldSystemManager` | `ForceFieldSystemManager` | `ForceFieldSystemManager(PhysicsWorld world)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 1204 |
| `ForceMultiplier` | `MagneticBody` | `float ForceMultiplier = 1f` | `YamaEngine/Physics/MagnetismSystem.cs` | 204 |
| `ForceScale` | `DebugDrawConfig` | `float ForceScale = 0.001f;       // 1N画多长` | `YamaEngine/Physics/PhysicsDebugger.cs` | 259 |
| `ForceVector` | `BuoyancyDebugDraw` | `Vector3 ForceVector` | `YamaEngine/Physics/BuoyancySystem.cs` | 1258 |
| `Forces` | `IntegrateVelocityJob` | `Vector3[] Forces = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 466 |
| `Forces` | `ParticleData` | `Vector3[] Forces` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 198 |
| `Format` | `SerializationOptions` | `PhysicsSerializationFormat Format = PhysicsSerializationFormat.Binary` | `YamaEngine/Physics/PhysicsSerialization.cs` | 51 |
| `Fps` | `DebugStatsSnapshot` | `float Fps` | `YamaEngine/Physics/PhysicsDebugger.cs` | 330 |
| `Fraction` | `RaycastHitEx` | `float Fraction` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 38 |
| `Fracture` | `FractureProcessor` | `static FractureResult Fracture(FractureRequest? request)` | `YamaEngine/Physics/DestructibleSystem.cs` | 118 |
| `Fracture` | `VoronoiFracture` | `static List<DestructibleChunk> Fracture(Vector3 halfExtents, int seedCount,` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 698 |
| `FractureEntity` | `ChunkState` | `void FractureEntity(EntityComponentSystem ecs, int entityId, Vector3 worldPoint, float impulse)` | `YamaEngine/Physics/DestructibleSystem.cs` | 672 |
| `FractureSoundName` | `DestructibleSystem` | `string FractureSoundName = "Fracture"` | `YamaEngine/Physics/DestructibleSystem.cs` | 537 |
| `FragmentCount` | `DestructionSystem` | `int FragmentCount` | `YamaEngine/Physics/DestructionSystem.cs` | 62 |
| `FrameCompleted` | `PhysicsProfiler` | `event Action<FrameStats>? FrameCompleted` | `YamaEngine/Physics/PhysicsProfiler.cs` | 219 |
| `FrameCount` | `CharacterInputRecorder` | `int FrameCount` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2398 |
| `FrameCount` | `PhysicsProfiler` | `int FrameCount` | `YamaEngine/Physics/PhysicsProfiler.cs` | 228 |
| `FrameCount` | `ProfileEntry` | `long FrameCount` | `YamaEngine/Physics/PhysicsProfiler.cs` | 69 |
| `FrameIndex` | `FrameStats` | `int FrameIndex` | `YamaEngine/Physics/PhysicsProfiler.cs` | 111 |
| `FrameIndex` | `PerformanceWarning` | `int FrameIndex` | `YamaEngine/Physics/PhysicsProfiler.cs` | 606 |
| `FrameNumber` | `DebugSnapshot` | `int FrameNumber` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2301 |
| `FrameNumber` | `DebugStatsSnapshot` | `int FrameNumber` | `YamaEngine/Physics/PhysicsDebugger.cs` | 329 |
| `FrameNumber` | `PhysicsOptimizationSystem` | `int FrameNumber` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1032 |
| `FrameTime` | `CcdEvent` | `float FrameTime` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 154 |
| `FrameTimeThreshold` | `PerformanceWarningConfig` | `double FrameTimeThreshold = 20.0;       // ms` | `YamaEngine/Physics/PhysicsProfiler.cs` | 613 |
| `Frames` | `CharacterInputRecorder` | `IReadOnlyList<CharacterInputFrame> Frames` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2425 |
| `FramesSinceLastContact` | `CollisionPair` | `int FramesSinceLastContact` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1502 |
| `Free` | `ParticleData` | `void Free(int idx)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 259 |
| `Frequency` | `NoiseField` | `float Frequency` | `YamaEngine/Physics/PhysicsField.cs` | 684 |
| `Frequency` | `UnityJoint` | `float Frequency` | `YamaEngine/Physics/UnityJointSystem.cs` | 104 |
| `Friction` | `BodyDesc` | `float Friction` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1203 |
| `Friction` | `CharacterConfig` | `float Friction` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 191 |
| `Friction` | `ColliderMaterial` | `float Friction` | `YamaEngine/Physics/UnityColliderSystem.cs` | 151 |
| `Friction` | `ContactConstraint` | `float Friction` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 348 |
| `Friction` | `ContactConstraintEnhanced` | `float Penetration, AccumulatedNormalImpulse, AccumulatedTangentImpulse, Restitution, Friction` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 83 |
| `Friction` | `ContactDebugData` | `float Friction` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2237 |
| `Friction` | `ContactMaterialParams` | `float Friction` | `YamaEngine/Physics/PhysicsMaterial.cs` | 379 |
| `Friction` | `ContactPoint` | `float Friction` | `YamaEngine/Physics/CollisionSolverReal.cs` | 67 |
| `Friction` | `ContactSolver` | `float Friction` | `YamaEngine/Physics/ContactSolver.cs` | 62 |
| `Friction` | `NativeBodyCreationSettings` | `float Friction` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 117 |
| `Friction` | `ParticleContact` | `float Friction` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 175 |
| `Friction` | `ParticleEmitterConfig` | `float Friction = 0.5f` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 151 |
| `Friction` | `PhysicsMaterial` | `float Friction` | `YamaEngine/Physics/PhysicsMaterial.cs` | 47 |
| `Friction` | `PhysicsMaterialInfo` | `float Friction = 0.6f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2322 |
| `Friction` | `RagdollConfig` | `float Friction = 0.6f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 511 |
| `Friction` | `RagdollContact` | `float Friction` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 732 |
| `Friction` | `RagdollJoint` | `float Friction = 0.1f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 456 |
| `Friction` | `RigidBody` | `float Friction` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 100 |
| `Friction` | `RigidbodyComponent` | `float Friction` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 237 |
| `Friction` | `SerializedMaterial` | `float Friction = 0.6f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 258 |
| `FrictionCombine` | `ColliderMaterial` | `PhysicsMaterialCombineMode FrictionCombine` | `YamaEngine/Physics/UnityColliderSystem.cs` | 160 |
| `FrictionCombine` | `PhysicsMaterial` | `PhysicsMaterialCombineMode FrictionCombine` | `YamaEngine/Physics/PhysicsMaterial.cs` | 56 |
| `Frictions` | `ParticleData` | `float[] Frictions` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 209 |
| `FromAxisAngle` | `PhysicsQuaternion` | `static PhysicsQuaternion FromAxisAngle(PhysicsVector3 axis, float angleRadians)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 396 |
| `FromDCCMeshData` | `CollisionMeshData` | `static CollisionMeshData FromDCCMeshData(DCC.DCCMeshData dccMesh)` | `YamaEngine/Physics/CollisionBaker.cs` | 371 |
| `FromShape` | `MassProperties` | `static MassProperties FromShape(Shape shape, float density)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 437 |
| `FromTRS` | `PhysicsMatrix4x4` | `static PhysicsMatrix4x4 FromTRS(PhysicsVector3 translation, PhysicsQuaternion rotation, PhysicsVector3 scale)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 660 |
| `FrontAxleDistance` | `SteeringSystem` | `float FrontAxleDistance = 1.3f` | `YamaEngine/Physics/VehiclePhysics.cs` | 635 |
| `FrontalArea` | `VehicleAerodynamics` | `float FrontalArea = 2.2f` | `YamaEngine/Physics/VehiclePhysics.cs` | 761 |
| `GJKEPA` | `NarrowphaseSystem` | `bool GJKEPA(ISupportShape shapeA, ISupportShape shapeB, ref NarrowphaseContactManifold m)` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 538 |
| `GJKIntersect` | `NarrowphaseSystem` | `bool GJKIntersect(ISupportShape a, ISupportShape b, out Vector3 closest)` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 574 |
| `GJKSupportFunction` | `PhysicsTransform` | `delegate PhysicsVector3 GJKSupportFunction(PhysicsVector3 direction)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 799 |
| `GasConstant` | `FluidConfig` | `float GasConstant` | `YamaEngine/Physics/FluidParticleSystem.cs` | 159 |
| `GearConstraint` | `GearConstraint` | `GearConstraint(int bodyA, int bodyB,` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1245 |
| `GearRatios` | `Drivetrain` | `float[] GearRatios =` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 94 |
| `GearRatios` | `Transmission` | `float[] GearRatios =` | `YamaEngine/Physics/VehiclePhysics.cs` | 493 |
| `Gearbox` | `WheeledVehicleComponent` | `Transmission Gearbox` | `YamaEngine/Physics/VehiclePhysics.cs` | 902 |
| `Generate` | `SimplifiedCollisionGenerator` | `CollisionShape Generate(CollisionMeshData meshData, CollisionCookingOptions options)` | `YamaEngine/Physics/CollisionBaker.cs` | 1294 |
| `GenerateCausticsTexture` | `CausticsApproximator` | `float[] GenerateCausticsTexture()` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 278 |
| `GenerateCollisionConstraints` | `PBDSolver` | `int GenerateCollisionConstraints()` | `YamaEngine/Physics/PBDSolver.cs` | 562 |
| `GenerateCompound` | `SimplifiedCollisionGenerator` | `CollisionShape GenerateCompound(CollisionMeshData meshData, CollisionCookingOptions options)` | `YamaEngine/Physics/CollisionBaker.cs` | 1318 |
| `GenerateContacts` | `NarrowphaseSystem` | `void GenerateContacts(List<BodySlot> bodies, List<CandidatePair> pairs,` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 98 |
| `GenerateDebugLines` | `PhysicsEngineEnhanced` | `List<DebugLine> GenerateDebugLines()` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 561 |
| `GenerateDefaultOcean` | `WaveGenerator` | `void GenerateDefaultOcean()` | `YamaEngine/Physics/BuoyancySystem.cs` | 1178 |
| `GenerateFieldLines` | `MagneticFieldLineGenerator` | `List<MagneticFieldLine> GenerateFieldLines(Vector3 center, float radius, int lineCount,` | `YamaEngine/Physics/MagnetismSystem.cs` | 803 |
| `GenerateReport` | `ContinuousCollisionDetector` | `string GenerateReport()` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 781 |
| `GenerateReport` | `HotspotAnalyzer` | `string GenerateReport()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 872 |
| `GenerateReport` | `PerformanceTargetChecker` | `string GenerateReport()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 974 |
| `GenerateReport` | `PhysicsJobSystem` | `string GenerateReport()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1165 |
| `GenerateReport` | `PhysicsProfiler` | `string GenerateReport(int lastNFrames = 60)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 413 |
| `GenerateReport` | `TuningAdvice` | `string GenerateReport()` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1662 |
| `GenerateSamplePoints` | `BuoyancySystem` | `void GenerateSamplePoints(int bodyId, int sampleCount)` | `YamaEngine/Physics/BuoyancySystem.cs` | 573 |
| `Generation` | `BodyHandle` | `readonly int Generation` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 91 |
| `Get` | `CharacterControllerManager` | `CharacterControllerSystem? Get(int id)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1628 |
| `Get` | `FluidProperties` | `static FluidProperties Get(FluidType type)` | `YamaEngine/Physics/BuoyancySystem.cs` | 194 |
| `Get` | `RagdollManager` | `RagdollPhysicsSystem? Get(int id)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1860 |
| `Get` | `ShapeDatabase` | `ICollisionShape? Get(ShapeId id)` | `YamaEngine/Physics/ShapeDatabase.cs` | 86 |
| `GetAABB` | `BoxShape` | `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1137 |
| `GetAABB` | `CapsuleShape` | `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1232 |
| `GetAABB` | `ChildShape` | `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1671 |
| `GetAABB` | `ConvexHullShape` | `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1439 |
| `GetAABB` | `HeightfieldShape` | `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1765 |
| `GetAABB` | `MeshTriangle` | `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1526 |
| `GetAABB` | `PlaneShape` | `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1379 |
| `GetAABB` | `RagdollBone` | `void GetAABB(out Vector3 min, out Vector3 max)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 211 |
| `GetAABB` | `RagdollPhysicsSystem` | `void GetAABB(out Vector3 min, out Vector3 max)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1715 |
| `GetAABB` | `ShapeContainer` | `void GetAABB(Vector3 bodyPos, Quaternion bodyRot, out Vector3 min, out Vector3 max)` | `YamaEngine/Physics/ShapeDatabase.cs` | 1013 |
| `GetAABB` | `ShapeDatabase` | `bool GetAABB(ShapeId id, Vector3 position, Quaternion rotation,` | `YamaEngine/Physics/ShapeDatabase.cs` | 292 |
| `GetAABB` | `SphereShape` | `void GetAABB(Vector3 position, Quaternion rotation, out Vector3 min, out Vector3 max)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1090 |
| `GetActiveIndices` | `ParticleData` | `List<int> GetActiveIndices()` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 269 |
| `GetActiveZones` | `CharacterZoneManager` | `List<ZoneEffect> GetActiveZones(int characterId, Vector3 position)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2137 |
| `GetActorForEntity` | `PhysXWorld` | `IntPtr GetActorForEntity(int entityId)` | `YamaEngine/Physics/PhysXIntegration.cs` | 322 |
| `GetActorPosition` | `PhysXWorld` | `Vector3 GetActorPosition(IntPtr actor)` | `YamaEngine/Physics/PhysXIntegration.cs` | 404 |
| `GetAlgorithm` | `CollisionDispatcher` | `CollisionAlgorithmType GetAlgorithm(CollisionShapeType a, CollisionShapeType b)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 250 |
| `GetAllBodyIds` | `PhysicsWorld` | `IEnumerable<uint> GetAllBodyIds()` | `YamaEngine/Physics/PhysicsWorld.cs` | 357 |
| `GetAllMasks` | `PhysicsLayerCollisionMatrix` | `uint[] GetAllMasks()` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 397 |
| `GetAngularVelocity` | `PhysicsWorld` | `Vector3 GetAngularVelocity(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 377 |
| `GetAverageVelocity` | `RagdollPhysicsSystem` | `Vector3 GetAverageVelocity()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1701 |
| `GetAxes` | `OBBShape` | `void GetAxes(out PhysicsVector3 axisX, out PhysicsVector3 axisY, out PhysicsVector3 axisZ)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1534 |
| `GetBody` | `BuoyancySystem` | `BuoyantBody? GetBody(int bodyId)` | `YamaEngine/Physics/BuoyancySystem.cs` | 657 |
| `GetBody` | `MagnetismSystem` | `MagneticBody? GetBody(int bodyId)` | `YamaEngine/Physics/MagnetismSystem.cs` | 431 |
| `GetBody` | `PhysicsWorld` | `RigidBody? GetBody(int bodyIndex)` | `YamaEngine/Physics/PhysicsWorld.cs` | 328 |
| `GetBody` | `PhysicsWorldReal` | `RigidBody GetBody(int index)` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 238 |
| `GetBody` | `WindFieldSystem` | `WindAffectedBody? GetBody(int bodyId)` | `YamaEngine/Physics/WindFieldSystem.cs` | 569 |
| `GetBodyCcdEnabled` | `PhysicsOptimizationSystem` | `bool GetBodyCcdEnabled(int bodyId)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1124 |
| `GetBodyCount` | `PhysXPhysicsSystem` | `int GetBodyCount()` | `YamaEngine/Physics/PhysXIntegration.cs` | 494 |
| `GetBodyCount` | `PhysicsWorldStats` | `int GetBodyCount()` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1142 |
| `GetBodyIterations` | `PhysicsOptimizationSystem` | `int GetBodyIterations(int bodyId)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1112 |
| `GetBodyLOD` | `PhysicsOptimizationSystem` | `PhysicsLOD GetBodyLOD(int bodyId)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1104 |
| `GetBodyRef` | `PhysicsWorldStats` | `ref readonly BodySlot GetBodyRef(BodyHandle h)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 423 |
| `GetBodySnapshot` | `PhysicsWorldStats` | `IEnumerable<(BodyHandle handle, Vector3 pos, Quaternion rot)> GetBodySnapshot()` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1148 |
| `GetBodySubsteps` | `PhysicsOptimizationSystem` | `int GetBodySubsteps(int bodyId)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1118 |
| `GetBone` | `RagdollPhysicsSystem` | `RagdollBone? GetBone(RagdollBoneType type)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1669 |
| `GetBone` | `RagdollPhysicsSystem` | `RagdollBone? GetBone(int id)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1675 |
| `GetBoneTransform` | `RagdollController` | `bool GetBoneTransform(string boneName, out PhysicsTransform transform)` | `YamaEngine/Physics/RagdollSystem.cs` | 706 |
| `GetBrokenJoints` | `JacobianSolver` | `List<PhysicsJoint> GetBrokenJoints()` | `YamaEngine/Physics/ConstraintSystem.cs` | 1342 |
| `GetByName` | `ShapeDatabase` | `ShapeId GetByName(string name)` | `YamaEngine/Physics/ShapeDatabase.cs` | 80 |
| `GetCCDCandidates` | `CCDSystem` | `IReadOnlyList<int> GetCCDCandidates()` | `YamaEngine/Physics/CCDSystem.cs` | 310 |
| `GetCameraRotation` | `ThirdPersonFollowCamera` | `Quaternion GetCameraRotation()` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2500 |
| `GetCapsuleAABB` | `CharacterControllerReal` | `AABBShape GetCapsuleAABB()` | `YamaEngine/Physics/CharacterControllerReal.cs` | 758 |
| `GetCapsuleEndpoints` | `RagdollBone` | `void GetCapsuleEndpoints(out Vector3 p0, out Vector3 p1)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 201 |
| `GetCcdEnabled` | `LODConfig` | `bool GetCcdEnabled(PhysicsLOD lod)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 985 |
| `GetCellInfo` | `SpatialHash` | `List<(Vector3 center, int bodyCount)> GetCellInfo()` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1313 |
| `GetCenter` | `RagdollPhysicsSystem` | `Vector3 GetCenter()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1695 |
| `GetCenter` | `ShapeSupport` | `Vector3 GetCenter()` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1881 |
| `GetCenter` | `TriangleShape` | `Vector3 GetCenter()` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 1240 |
| `GetCenterOfMass` | `ShapeContainer` | `Vector3 GetCenterOfMass()` | `YamaEngine/Physics/ShapeDatabase.cs` | 952 |
| `GetChassisOrientation` | `VehiclePhysicsSystem` | `Quaternion GetChassisOrientation()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 446 |
| `GetChassisPosition` | `VehiclePhysicsSystem` | `Vector3 GetChassisPosition()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 440 |
| `GetChassisVelocity` | `VehiclePhysicsSystem` | `Vector3 GetChassisVelocity()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 452 |
| `GetCollisionMask` | `PhysicsLayerCollisionMatrix` | `uint GetCollisionMask(PhysicsLayer layer)` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 348 |
| `GetCollisionMask` | `PhysicsLayerCollisionMatrix` | `uint GetCollisionMask(int layerIndex)` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 354 |
| `GetConstraintCount` | `PhysicsWorldStats` | `int GetConstraintCount()` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1144 |
| `GetContactCount` | `PhysicsWorldStats` | `int GetContactCount()` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1143 |
| `GetContactManager` | `CollisionEventSystem` | `PersistentContactManager GetContactManager()` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 387 |
| `GetContactParams` | `PhysicsMaterialTable` | `ContactMaterialParams GetContactParams(string nameA, string nameB)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 550 |
| `GetContactParams` | `PhysicsMaterialTable` | `ContactMaterialParams GetContactParams(PhysicsMaterial a, PhysicsMaterial b)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 560 |
| `GetContactSnapshot` | `PhysicsWorldStats` | `IEnumerable<(Vector3 point, Vector3 normal, float penetration)> GetContactSnapshot()` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1159 |
| `GetCounter` | `PhysicsProfiler` | `CounterEntry? GetCounter(string name)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 391 |
| `GetCounters` | `PhysicsProfiler` | `IReadOnlyDictionary<string, CounterEntry> GetCounters()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 511 |
| `GetCurrentLength` | `RopeSimulationSystem` | `float GetCurrentLength()` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 433 |
| `GetCurrentRatio` | `Drivetrain` | `float GetCurrentRatio()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 102 |
| `GetDebugInfo` | `CharacterDebugExtensions` | `static CharacterDebugInfo GetDebugInfo(this CharacterControllerSystem controller)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2059 |
| `GetDefaultMaterial` | `PhysXWorld` | `IntPtr GetDefaultMaterial()` | `YamaEngine/Physics/PhysXIntegration.cs` | 247 |
| `GetDensities` | `FluidSimulationSystem` | `float[] GetDensities()` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 543 |
| `GetDepthAt` | `WaterBody` | `float GetDepthAt(Vector3 point)` | `YamaEngine/Physics/BuoyancySystem.cs` | 307 |
| `GetEdgeFilterThreshold` | `PhysicsWorld` | `float GetEdgeFilterThreshold(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 473 |
| `GetEmitter` | `ParticlePhysicsSystem` | `ParticleEmitter? GetEmitter(int emitterId)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 587 |
| `GetEndedContacts` | `PersistentContactManager` | `List<(uint a, uint b)> GetEndedContacts()` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 187 |
| `GetEntityForActor` | `PhysXWorld` | `int GetEntityForActor(IntPtr actor)` | `YamaEngine/Physics/PhysXIntegration.cs` | 323 |
| `GetEntityId` | `PhysicsWorld` | `int GetEntityId(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 418 |
| `GetEnumerator` | `SpanRef` | `Enumerator GetEnumerator()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 495 |
| `GetFalloff` | `WindZone` | `float GetFalloff(Vector3 point)` | `YamaEngine/Physics/WindFieldSystem.cs` | 124 |
| `GetFieldAt` | `MagneticSource` | `Vector3 GetFieldAt(Vector3 point)` | `YamaEngine/Physics/MagnetismSystem.cs` | 75 |
| `GetFieldDirectionAt` | `MagnetismSystem` | `Vector3 GetFieldDirectionAt(Vector3 point)` | `YamaEngine/Physics/MagnetismSystem.cs` | 642 |
| `GetFieldGradientAt` | `MagneticSource` | `Vector3 GetFieldGradientAt(Vector3 point)` | `YamaEngine/Physics/MagnetismSystem.cs` | 156 |
| `GetFieldStrengthAt` | `MagnetismSystem` | `float GetFieldStrengthAt(Vector3 point)` | `YamaEngine/Physics/MagnetismSystem.cs` | 636 |
| `GetFlowAt` | `BuoyancySystem` | `Vector3 GetFlowAt(Vector3 point)` | `YamaEngine/Physics/BuoyancySystem.cs` | 936 |
| `GetFlowVelocity` | `WaterBody` | `Vector3 GetFlowVelocity(Vector3 point)` | `YamaEngine/Physics/BuoyancySystem.cs` | 285 |
| `GetFluidAt` | `BuoyancySystem` | `FluidProperties? GetFluidAt(Vector3 point)` | `YamaEngine/Physics/BuoyancySystem.cs` | 929 |
| `GetFoamCoverageAt` | `EnhancedFluidSystem` | `float GetFoamCoverageAt(Vector3 position)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 687 |
| `GetForceBetweenSources` | `MagnetismSystem` | `Vector3 GetForceBetweenSources(int sourceA, int sourceB)` | `YamaEngine/Physics/MagnetismSystem.cs` | 649 |
| `GetFragments` | `DestructionSystem` | `IEnumerable<Fragment> GetFragments()` | `YamaEngine/Physics/DestructionSystem.cs` | 453 |
| `GetFriction` | `PhysicsWorld` | `float GetFriction(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 393 |
| `GetGear` | `VehiclePhysicsSystem` | `int GetGear()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 458 |
| `GetGerstnerDisplacement` | `WaveGenerator` | `Vector3 GetGerstnerDisplacement(Vector2 position)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1219 |
| `GetGravity` | `PhysXPhysicsSystem` | `Vector3 GetGravity()` | `YamaEngine/Physics/PhysXIntegration.cs` | 491 |
| `GetGroundBodyId` | `CharacterController` | `uint GetGroundBodyId()` | `YamaEngine/Physics/CharacterController.cs` | 418 |
| `GetGroundBodyId` | `UnityCharacterController` | `uint GetGroundBodyId()` | `YamaEngine/Physics/UnityCharacterController.cs` | 359 |
| `GetGroundNormal` | `CharacterController` | `Vector3 GetGroundNormal()` | `YamaEngine/Physics/CharacterController.cs` | 411 |
| `GetGroundState` | `CharacterController` | `CharacterGroundState GetGroundState()` | `YamaEngine/Physics/CharacterController.cs` | 397 |
| `GetHashCode` | `AABB` | `override int GetHashCode()` | `YamaEngine/Physics/BroadphaseSystem.cs` | 107 |
| `GetHashCode` | `BodyHandle` | `override int GetHashCode()` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 103 |
| `GetHashCode` | `CharacterHandle` | `override int GetHashCode()` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 307 |
| `GetHashCode` | `PhysicsMaterial` | `override int GetHashCode()` | `YamaEngine/Physics/PhysicsMaterial.cs` | 335 |
| `GetHashCode` | `PhysicsSceneHandle` | `override int GetHashCode()` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 73 |
| `GetHashCode` | `PhysicsSystemHandle` | `override int GetHashCode()` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 273 |
| `GetHashCode` | `ShapeHandle` | `override int GetHashCode()` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 296 |
| `GetHashCode` | `ShapeId` | `override int GetHashCode()` | `YamaEngine/Physics/ShapeDatabase.cs` | 34 |
| `GetHashCode` | `ShapeSettingsHandle` | `override int GetHashCode()` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 285 |
| `GetHeight` | `HeightfieldShape` | `float GetHeight(int x, int z)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1743 |
| `GetHeight` | `WaveGenerator` | `float GetHeight(Vector2 position)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1194 |
| `GetHeightAt` | `RippleField` | `float GetHeightAt(float x, float z)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 171 |
| `GetHeightField` | `RippleField` | `float[] GetHeightField()` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 205 |
| `GetHistory` | `JobSystemMonitor` | `double[] GetHistory()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1807 |
| `GetInduction` | `ElectromagneticInductionCalculator` | `ElectromagneticInduction? GetInduction(int bodyId)` | `YamaEngine/Physics/MagnetismSystem.cs` | 877 |
| `GetInertiaTensor` | `ShapeContainer` | `Matrix4x4 GetInertiaTensor()` | `YamaEngine/Physics/ShapeDatabase.cs` | 959 |
| `GetInterpolatedPosition` | `RigidbodyComponent` | `Vector3 GetInterpolatedPosition(float t)` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 404 |
| `GetInterpolatedRotation` | `RigidbodyComponent` | `Quaternion GetInterpolatedRotation(float t)` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 417 |
| `GetIterations` | `LODConfig` | `int GetIterations(PhysicsLOD lod)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 965 |
| `GetJoint` | `RagdollPhysicsSystem` | `RagdollJoint? GetJoint(int id)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1681 |
| `GetJoint` | `RagdollPhysicsSystem` | `RagdollJoint? GetJoint(int boneAId, int boneBId)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1687 |
| `GetLODByDistance` | `LODConfig` | `PhysicsLOD GetLODByDistance(float distance)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 995 |
| `GetLODCounts` | `PhysicsOptimizationSystem` | `(int high, int medium, int low, int veryLow) GetLODCounts()` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1130 |
| `GetLambdas` | `ConstraintSolver` | `IEnumerable<(int bodyA, int bodyB, float totalLambda)> GetLambdas()` | `YamaEngine/Physics/ConstraintSolver.cs` | 611 |
| `GetLastConstraintCount` | `ContactSolver` | `int GetLastConstraintCount()` | `YamaEngine/Physics/ContactSolver.cs` | 379 |
| `GetLastSolverCount` | `ConstraintSolver` | `int GetLastSolverCount()` | `YamaEngine/Physics/ConstraintSolver.cs` | 608 |
| `GetLinearVelocity` | `PhysXWorld` | `void GetLinearVelocity(IntPtr actor, out Vector3 velocity)` | `YamaEngine/Physics/PhysXIntegration.cs` | 412 |
| `GetLinearVelocity` | `PhysicsScene` | `object GetLinearVelocity(params object[] __args)` | `YamaEngine/EngineSubsystemScaffold.cs` | 209 |
| `GetLinearVelocity` | `PhysicsWorld` | `Vector3 GetLinearVelocity(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 374 |
| `GetLocalAABB` | `ShapeDatabase` | `AABB GetLocalAABB(ShapeId id)` | `YamaEngine/Physics/ShapeDatabase.cs` | 303 |
| `GetLocalAABB` | `ShapeDatabase` | `AABB GetLocalAABB(int id)` | `YamaEngine/Physics/ShapeDatabase.cs` | 312 |
| `GetMask` | `PhysicsLayerMask` | `static uint GetMask(PhysicsLayer layer)` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 109 |
| `GetMask` | `PhysicsLayerMask` | `static uint GetMask(params PhysicsLayer[] layers)` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 113 |
| `GetMask` | `UnityCharacterSettings` | `uint LayerMask = PhysicsLayerMask.GetMask(` | `YamaEngine/Physics/UnityCharacterController.cs` | 78 |
| `GetMass` | `PhysXWorld` | `float GetMass(IntPtr actor)` | `YamaEngine/Physics/PhysXIntegration.cs` | 417 |
| `GetMotionType` | `PhysicsWorld` | `BodyMotionType GetMotionType(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 397 |
| `GetNativePosition` | `CharacterController` | `Vector3 GetNativePosition()` | `YamaEngine/Physics/CharacterController.cs` | 229 |
| `GetNewContacts` | `PersistentContactManager` | `List<(uint a, uint b, bool isSensor)> GetNewContacts()` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 173 |
| `GetNodePosition` | `RopeSimulationSystem` | `Vector3 GetNodePosition(int idx)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 364 |
| `GetNormal` | `WaveGenerator` | `Vector3 GetNormal(Vector2 position)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1208 |
| `GetNormalAt` | `RippleField` | `Vector3 GetNormalAt(float x, float z)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 183 |
| `GetNumSolverIterations` | `ContactConstraint` | `override int GetNumSolverIterations()` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1397 |
| `GetNumSolverIterations` | `Dof6SpringConstraint` | `override int GetNumSolverIterations()` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1234 |
| `GetNumSolverIterations` | `SolverConstraint` | `virtual int GetNumSolverIterations()` | `YamaEngine/Physics/CollisionSolverReal.cs` | 600 |
| `GetNumSolverIterations` | `SolverHingeConstraint` | `override int GetNumSolverIterations()` | `YamaEngine/Physics/CollisionSolverReal.cs` | 805 |
| `GetOutputTorque` | `Transmission` | `float GetOutputTorque(float engineTorque)` | `YamaEngine/Physics/VehiclePhysics.cs` | 563 |
| `GetParticlePosition` | `SoftBodySystem` | `Vector3 GetParticlePosition(int idx)` | `YamaEngine/Physics/SoftBodySystem.cs` | 475 |
| `GetParticlesInRadius` | `ParticlePhysicsSystem` | `List<int> GetParticlesInRadius(Vector3 center, float radius)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1028 |
| `GetParticlesInRange` | `SPHSimulator` | `List<int> GetParticlesInRange(PhysicsVector3 center, float radius)` | `YamaEngine/Physics/FluidParticleSystem.cs` | 647 |
| `GetPersistentPair` | `CollisionPair` | `CollisionPair? GetPersistentPair(int bodyA, int bodyB)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1562 |
| `GetPose` | `RagdollPhysicsSystem` | `Dictionary<RagdollBoneType, (Vector3 pos, Quaternion rot)> GetPose()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1728 |
| `GetPosition` | `PhysicsScene` | `object GetPosition(params object[] __args)` | `YamaEngine/EngineSubsystemScaffold.cs` | 210 |
| `GetPosition` | `PhysicsWorld` | `Vector3 GetPosition(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 362 |
| `GetPositionAt` | `RopeSimulationSystem` | `Vector3 GetPositionAt(float t)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 597 |
| `GetPositionByEntity` | `PhysicsWorld` | `Vector3 GetPositionByEntity(int entityId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 335 |
| `GetPositions` | `ClothSimulationSystem` | `Vector3[] GetPositions()` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 464 |
| `GetPositions` | `ClothSimulator` | `Vector3[] GetPositions()` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 409 |
| `GetPositions` | `FluidSimulationSystem` | `Vector3[] GetPositions()` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 525 |
| `GetPositions` | `PBDSolver` | `Vector3[] GetPositions()` | `YamaEngine/Physics/PBDSolver.cs` | 583 |
| `GetPositions` | `RopeSimulationSystem` | `IEnumerable<Vector3> GetPositions()` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 419 |
| `GetPositions` | `SoftBodyPhysicsSystem` | `Vector3[] GetPositions()` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 571 |
| `GetPositions` | `SoftBodySystem` | `IEnumerable<Vector3> GetPositions()` | `YamaEngine/Physics/SoftBodySystem.cs` | 530 |
| `GetPositions` | `UnityClothSimulator` | `Vector3[] GetPositions()` | `YamaEngine/Physics/UnityClothSystem.cs` | 417 |
| `GetPrimitiveCount` | `PhysicsDebugger` | `int GetPrimitiveCount(DebugPrimitiveType type)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2126 |
| `GetPrimitiveCount` | `PhysicsDebugger` | `int GetPrimitiveCount(DebugRenderLayer layer)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2137 |
| `GetPrimitivesByLayer` | `PhysicsDebugger` | `Dictionary<DebugRenderLayer, List<DebugPrimitive>> GetPrimitivesByLayer()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1730 |
| `GetQuery` | `ForceFieldSystem` | `FieldQuery GetQuery()` | `YamaEngine/Physics/ForceFieldSystem.cs` | 866 |
| `GetRecentFrames` | `PhysicsProfiler` | `FrameStats[] GetRecentFrames(int count)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 498 |
| `GetRecentSaves` | `PhysicsAutoSaver` | `string[] GetRecentSaves()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2525 |
| `GetRefractionOffset` | `EnhancedFluidSystem` | `Vector2 GetRefractionOffset(Vector3 position, Vector3 viewDir)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 671 |
| `GetRelativePosition` | `PhysicsJoint` | `PhysicsVector3 GetRelativePosition()` | `YamaEngine/Physics/ConstraintSystem.cs` | 164 |
| `GetRenderData` | `ParticlePhysicsSystem` | `void GetRenderData(List<(Vector3 pos, Vector3 color, float size, ParticleType type)> output)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1083 |
| `GetRestLength` | `RopeSimulationSystem` | `float GetRestLength()` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 445 |
| `GetRestitution` | `PhysicsWorld` | `float GetRestitution(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 392 |
| `GetRotation` | `PhysicsWorld` | `Quaternion GetRotation(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 363 |
| `GetRpm` | `VehiclePhysicsSystem` | `float GetRpm()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 459 |
| `GetSRV` | `VectorField` | `RHIDescriptorHandle GetSRV()` | `YamaEngine/Physics/PhysicsField.cs` | 817 |
| `GetScene` | `PhysicsSceneManager` | `PhysicsSceneInstance? GetScene(PhysicsSceneHandle handle)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 287 |
| `GetScreenTexts` | `PhysicsDebugger` | `List<DebugText> GetScreenTexts()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1797 |
| `GetSections` | `PhysicsProfiler` | `IReadOnlyDictionary<string, ProfileEntry> GetSections()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 508 |
| `GetSegments` | `RopeSimulationSystem` | `IEnumerable<(Vector3 a, Vector3 b, bool broken)> GetSegments()` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 426 |
| `GetShape` | `ShapeDatabase` | `Shape? GetShape(int id)` | `YamaEngine/Physics/ShapeDatabase.cs` | 104 |
| `GetShape` | `ShapeDatabase` | `Shape? GetShape(ShapeId id)` | `YamaEngine/Physics/ShapeDatabase.cs` | 110 |
| `GetSimulator` | `UnityClothSystemManager` | `UnityClothSimulator? GetSimulator(int entityId)` | `YamaEngine/Physics/UnityClothSystem.cs` | 589 |
| `GetSleepingBodies` | `SleepManager` | `IEnumerable<int> GetSleepingBodies()` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1887 |
| `GetSleepingCount` | `PhysicsWorldStats` | `int GetSleepingCount()` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1145 |
| `GetSource` | `MagnetismSystem` | `MagneticSource? GetSource(int sourceId)` | `YamaEngine/Physics/MagnetismSystem.cs` | 358 |
| `GetSpeedKmh` | `VehiclePhysicsSystem` | `float GetSpeedKmh()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 460 |
| `GetSprings` | `SoftBodySystem` | `IEnumerable<(Vector3 a, Vector3 b, SpringType type)> GetSprings()` | `YamaEngine/Physics/SoftBodySystem.cs` | 537 |
| `GetStaticBodyCount` | `PhysXPhysicsSystem` | `int GetStaticBodyCount()` | `YamaEngine/Physics/PhysXIntegration.cs` | 495 |
| `GetStats` | `BroadphaseSystem` | `string GetStats()` | `YamaEngine/Physics/BroadphaseSystem.cs` | 1199 |
| `GetStats` | `BuoyancySystem` | `void GetStats(out int waterBodyCount, out int bodyCount, out int activeBodies,` | `YamaEngine/Physics/BuoyancySystem.cs` | 996 |
| `GetStats` | `CharacterControllerSystem` | `void GetStats(out int sweeps, out int overlaps, out float updateTimeMs)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1483 |
| `GetStats` | `CollisionDispatcher` | `void GetStats(out int dispatches, out int cacheHits, out int cacheMisses,` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1063 |
| `GetStats` | `DestructionSystem` | `DestructionStats GetStats()` | `YamaEngine/Physics/DestructionSystem.cs` | 544 |
| `GetStats` | `EnhancedFluidSystem` | `EnhancedFluidStats GetStats()` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 769 |
| `GetStats` | `FluidSimulationSystem` | `SPHFluidStats GetStats()` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 493 |
| `GetStats` | `MagnetismSystem` | `void GetStats(out int sourceCount, out int bodyCount, out int activeSources,` | `YamaEngine/Physics/MagnetismSystem.cs` | 735 |
| `GetStats` | `ParticlePhysicsSystem` | `void GetStats(out int activeCount, out int maxActive, out float stepTime,` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1097 |
| `GetStats` | `PhysicsJobSystem` | `JobStats GetStats()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1115 |
| `GetStats` | `ShapeDatabase` | `void GetStats(out int totalCount, out int namedCount, out int cacheCount,` | `YamaEngine/Physics/ShapeDatabase.cs` | 587 |
| `GetStats` | `WindFieldSystem` | `void GetStats(out int zoneCount, out int bodyCount, out float totalForce,` | `YamaEngine/Physics/WindFieldSystem.cs` | 874 |
| `GetStress` | `DestructionSystem` | `float GetStress(int bodyId)` | `YamaEngine/Physics/DestructionSystem.cs` | 331 |
| `GetSubmersion` | `WaterBody` | `float GetSubmersion(Vector3 point)` | `YamaEngine/Physics/BuoyancySystem.cs` | 319 |
| `GetSubmersionAt` | `BuoyancySystem` | `float GetSubmersionAt(Vector3 point)` | `YamaEngine/Physics/BuoyancySystem.cs` | 525 |
| `GetSubsteps` | `LODConfig` | `int GetSubsteps(PhysicsLOD lod)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 975 |
| `GetSupport` | `ShapeSupport` | `Vector3 GetSupport(Vector3 dir)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1879 |
| `GetSupport` | `TriangleShape` | `Vector3 GetSupport(Vector3 dir)` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 1229 |
| `GetSupportPoint` | `BoxShape` | `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1157 |
| `GetSupportPoint` | `CapsuleShape` | `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1244 |
| `GetSupportPoint` | `ChildShape` | `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1685 |
| `GetSupportPoint` | `CompositeShape` | `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2507 |
| `GetSupportPoint` | `ConvexHullShape` | `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1451 |
| `GetSupportPoint` | `ConvexMeshShape` | `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2291 |
| `GetSupportPoint` | `HeightFieldShape` | `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2352 |
| `GetSupportPoint` | `HeightfieldShape` | `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1781 |
| `GetSupportPoint` | `MeshTriangle` | `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1547 |
| `GetSupportPoint` | `PlaneShape` | `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1385 |
| `GetSupportPoint` | `RealBoxShape` | `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2221 |
| `GetSupportPoint` | `RealCapsuleShape` | `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2426 |
| `GetSupportPoint` | `RealPlaneShape` | `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2472 |
| `GetSupportPoint` | `RealSphereShape` | `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2189 |
| `GetSupportPoint` | `Shape` | `virtual PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2145 |
| `GetSupportPoint` | `ShapeDatabase` | `Vector3 GetSupportPoint(ShapeId id, Vector3 direction, Vector3 position, Quaternion rotation)` | `YamaEngine/Physics/ShapeDatabase.cs` | 322 |
| `GetSupportPoint` | `SphereShape` | `Vector3 GetSupportPoint(Vector3 direction, Vector3 position, Quaternion rotation)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1097 |
| `GetSupportPoint` | `TriangleShape` | `override PhysicsVector3 GetSupportPoint(PhysicsVector3 direction, PhysicsTransform transform)` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 1207 |
| `GetSupportShape` | `Shape` | `virtual ISupportShape GetSupportShape(Vector3 position, Quaternion rotation)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2154 |
| `GetSupportShape` | `TriangleShape` | `override ISupportShape GetSupportShape(Vector3 pos, Quaternion rot)` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 1215 |
| `GetSurfaceHeight` | `WaterBody` | `float GetSurfaceHeight(Vector3 point)` | `YamaEngine/Physics/BuoyancySystem.cs` | 251 |
| `GetSurfaceHeightAt` | `BuoyancySystem` | `float GetSurfaceHeightAt(Vector3 point)` | `YamaEngine/Physics/BuoyancySystem.cs` | 496 |
| `GetSurfaceNormal` | `WaterBody` | `Vector3 GetSurfaceNormal(Vector3 point)` | `YamaEngine/Physics/BuoyancySystem.cs` | 272 |
| `GetSurfaceNormalAt` | `BuoyancySystem` | `Vector3 GetSurfaceNormalAt(Vector3 point)` | `YamaEngine/Physics/BuoyancySystem.cs` | 943 |
| `GetSurfaceParticleIndices` | `SPHSimulator` | `List<int> GetSurfaceParticleIndices()` | `YamaEngine/Physics/FluidParticleSystem.cs` | 635 |
| `GetTangentAt` | `RopeSimulationSystem` | `Vector3 GetTangentAt(float t)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 571 |
| `GetTexts` | `PhysicsDebugger` | `IReadOnlyList<DebugText> GetTexts()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1791 |
| `GetTexture` | `VectorField` | `RHITexture? GetTexture()` | `YamaEngine/Physics/PhysicsField.cs` | 824 |
| `GetTornConstraintCount` | `ClothSimulationSystem` | `int GetTornConstraintCount()` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 473 |
| `GetTorqueAtRPM` | `EngineModel` | `float GetTorqueAtRPM(float rpm)` | `YamaEngine/Physics/VehiclePhysics.cs` | 439 |
| `GetTotalMass` | `ShapeContainer` | `float GetTotalMass()` | `YamaEngine/Physics/ShapeDatabase.cs` | 945 |
| `GetTotalRatio` | `Drivetrain` | `float GetTotalRatio()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 110 |
| `GetTransform` | `RigidBody` | `PhysicsTransform GetTransform()` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 175 |
| `GetTuningAdvice` | `TuningAdvice` | `TuningAdvice GetTuningAdvice(` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1590 |
| `GetUserData` | `PhysicsWorld` | `int GetUserData(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 414 |
| `GetVelocities` | `FluidSimulationSystem` | `Vector3[] GetVelocities()` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 534 |
| `GetVelocityAtPoint` | `EnhancedPhysicsBody` | `Vector3 GetVelocityAtPoint(Vector3 point)` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 75 |
| `GetVelocityAtPoint` | `RagdollBone` | `Vector3 GetVelocityAtPoint(Vector3 worldPoint)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 332 |
| `GetVertex` | `GJKSimplex` | `PhysicsVector3 GetVertex(int idx)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 827 |
| `GetVertices` | `OBBShape` | `PhysicsVector3[] GetVertices()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1552 |
| `GetVolume` | `Shape` | `object GetVolume(params object[] __args)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2158 |
| `GetVolume` | `ShapeDatabase` | `float GetVolume(ShapeId id)` | `YamaEngine/Physics/ShapeDatabase.cs` | 315 |
| `GetVoxel` | `VectorField` | `Vector3 GetVoxel(int x, int y, int z)` | `YamaEngine/Physics/PhysicsField.cs` | 772 |
| `GetWarnings` | `PerformanceWarningSystem` | `PerformanceWarning[] GetWarnings()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 731 |
| `GetWaterBodyAt` | `BuoyancySystem` | `WaterBody? GetWaterBodyAt(Vector3 point)` | `YamaEngine/Physics/BuoyancySystem.cs` | 484 |
| `GetWaterColorAt` | `EnhancedFluidSystem` | `Vector3 GetWaterColorAt(Vector3 position)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 653 |
| `GetWaterSurfaceHeight` | `EnhancedFluidSystem` | `float GetWaterSurfaceHeight(float x, float z)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 725 |
| `GetWaterSurfaceNormal` | `EnhancedFluidSystem` | `Vector3 GetWaterSurfaceNormal(float x, float z)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 713 |
| `GetWheelRenderData` | `VehiclePhysicsSystem` | `IEnumerable<(Vector3 pos, float rotationAngle, float steerAngle, bool inContact, float skid)> GetWheelRenderData()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 463 |
| `GetWindAt` | `WindFieldSystem` | `Vector3 GetWindAt(Vector3 point)` | `YamaEngine/Physics/WindFieldSystem.cs` | 772 |
| `GetWindDirectionAt` | `WindFieldSystem` | `Vector3 GetWindDirectionAt(Vector3 point)` | `YamaEngine/Physics/WindFieldSystem.cs` | 784 |
| `GetWindSpeedAt` | `WindFieldSystem` | `float GetWindSpeedAt(Vector3 point)` | `YamaEngine/Physics/WindFieldSystem.cs` | 778 |
| `GetWindVector` | `WindZone` | `Vector3 GetWindVector(Vector3 point, float time)` | `YamaEngine/Physics/WindFieldSystem.cs` | 167 |
| `GetWindZone` | `WindFieldSystem` | `WindZone? GetWindZone(int zoneId)` | `YamaEngine/Physics/WindFieldSystem.cs` | 525 |
| `GetWorkerStats` | `PhysicsJobSystem` | `(int id, long jobs, double activeMs, double idleMs, double utilization)[] GetWorkerStats()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1142 |
| `GetWorldAABB` | `ShapeInstance` | `void GetWorldAABB(ShapeDatabase db, Vector3 bodyPos, Quaternion bodyRot,` | `YamaEngine/Physics/ShapeDatabase.cs` | 882 |
| `GetWorldAnchorA` | `PhysicsJoint` | `PhysicsVector3 GetWorldAnchorA()` | `YamaEngine/Physics/ConstraintSystem.cs` | 142 |
| `GetWorldAnchorB` | `PhysicsJoint` | `PhysicsVector3 GetWorldAnchorB()` | `YamaEngine/Physics/ConstraintSystem.cs` | 153 |
| `GetWorldBounds` | `PhysicsWorld` | `(Vector3 min, Vector3 max) GetWorldBounds(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 408 |
| `GetWorldTexts` | `PhysicsDebugger` | `List<DebugText> GetWorldTexts()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1809 |
| `GlobalConfig` | `WindFieldSystem` | `GlobalWindConfig GlobalConfig` | `YamaEngine/Physics/WindFieldSystem.cs` | 369 |
| `GlobalDamping` | `ParticleSystemConfig` | `float GlobalDamping` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 84 |
| `GlobalDamping` | `SoftBodyPhysicsSystem` | `float GlobalDamping` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 107 |
| `GlobalStiffness` | `ClothSimulationSystem` | `float GlobalStiffness` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 97 |
| `Gold` | `MagneticMaterials` | `static MagneticBody Gold` | `YamaEngine/Physics/MagnetismSystem.cs` | 925 |
| `Gravity` | `BuoyancySystem` | `Vector3 Gravity` | `YamaEngine/Physics/BuoyancySystem.cs` | 422 |
| `Gravity` | `CharacterControllerConfig` | `PhysicsVector3 Gravity` | `YamaEngine/Physics/CharacterControllerReal.cs` | 63 |
| `Gravity` | `ClothGPUSimulator` | `Vector3 Gravity` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 439 |
| `Gravity` | `ClothSimulationSystem` | `Vector3 Gravity` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 91 |
| `Gravity` | `FluidConfig` | `PhysicsVector3 Gravity` | `YamaEngine/Physics/FluidParticleSystem.cs` | 165 |
| `Gravity` | `FluidSimulationSystem` | `Vector3 Gravity` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 101 |
| `Gravity` | `GravityForce` | `Vector3 Gravity` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 503 |
| `Gravity` | `IntegrateIslandJob` | `Vector3 Gravity` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 160 |
| `Gravity` | `IntegrateVelocityJob` | `Vector3 Gravity` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 470 |
| `Gravity` | `NativePhysicsSettings` | `NativeVec3 Gravity` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 94 |
| `Gravity` | `PBDSolver` | `Vector3 Gravity` | `YamaEngine/Physics/PBDSolver.cs` | 417 |
| `Gravity` | `ParticleSystemConfig` | `Vector3 Gravity` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 83 |
| `Gravity` | `PhysXWorld` | `Vector3 Gravity` | `YamaEngine/Physics/PhysXIntegration.cs` | 184 |
| `Gravity` | `PhysicsEngineEnhanced` | `Vector3 Gravity` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 112 |
| `Gravity` | `PhysicsSceneConfig` | `Vector3 Gravity` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 22 |
| `Gravity` | `PhysicsSceneInstance` | `Vector3 Gravity` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 119 |
| `Gravity` | `PhysicsWorld` | `Vector3 Gravity` | `YamaEngine/Physics/PhysicsWorld.cs` | 75 |
| `Gravity` | `PhysicsWorldConfig` | `PhysicsVector3 Gravity` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 46 |
| `Gravity` | `PhysicsWorldReal` | `PhysicsVector3 Gravity` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 144 |
| `Gravity` | `PhysicsWorldSystem` | `Vector3 Gravity` | `YamaEngine/Physics/PhysicsSystem.cs` | 174 |
| `Gravity` | `SoftBodyPhysicsSystem` | `Vector3 Gravity` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 106 |
| `GravityForce` | `GravityForce` | `GravityForce(Vector3 gravity)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 504 |
| `GravityMultiplier` | `UnityCharacterSettings` | `float GravityMultiplier = 2f` | `YamaEngine/Physics/UnityCharacterController.cs` | 45 |
| `GravityScale` | `BodyDesc` | `float GravityScale` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1208 |
| `GravityScale` | `CharacterConfig` | `float GravityScale` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 128 |
| `GravityScale` | `PhysicsBodyInfo` | `float GravityScale = 1f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2260 |
| `GravityScale` | `SerializedBody` | `float GravityScale = 1f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 296 |
| `GridExtent` | `DebugDrawConfig` | `int GridExtent = 50;              // 网格延伸多少格` | `YamaEngine/Physics/PhysicsDebugger.cs` | 264 |
| `GridHeight` | `RippleField` | `int GridHeight` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 85 |
| `GridSize` | `DebugDrawConfig` | `float GridSize = 1f` | `YamaEngine/Physics/PhysicsDebugger.cs` | 263 |
| `GridSizeX` | `HeightfieldShape` | `int GridSizeX` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1738 |
| `GridSizeX` | `PhysicsHeightfieldInfo` | `int GridSizeX` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2307 |
| `GridSizeX` | `SerializedHeightfield` | `int GridSizeX` | `YamaEngine/Physics/PhysicsSerialization.cs` | 243 |
| `GridSizeZ` | `HeightfieldShape` | `int GridSizeZ` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1740 |
| `GridSizeZ` | `PhysicsHeightfieldInfo` | `int GridSizeZ` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2308 |
| `GridSizeZ` | `SerializedHeightfield` | `int GridSizeZ` | `YamaEngine/Physics/PhysicsSerialization.cs` | 244 |
| `GridWidth` | `RippleField` | `int GridWidth` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 83 |
| `GroundAcceleration` | `CharacterConfig` | `float GroundAcceleration` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 113 |
| `GroundBodyId` | `NativeGroundState` | `uint GroundBodyId` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 180 |
| `GroundCheckDistance` | `CharacterConfig` | `float GroundCheckDistance` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 158 |
| `GroundContact` | `RagdollController` | `GroundContactDetection GroundContact` | `YamaEngine/Physics/RagdollSystem.cs` | 612 |
| `GroundContactDetection` | `GroundContactDetection` | `GroundContactDetection(RagdollInstance instance)` | `YamaEngine/Physics/RagdollSystem.cs` | 806 |
| `GroundDamping` | `GroundContactDetection` | `float GroundDamping` | `YamaEngine/Physics/RagdollSystem.cs` | 798 |
| `GroundDampingFactor` | `RagdollController` | `float GroundDampingFactor` | `YamaEngine/Physics/RagdollSystem.cs` | 609 |
| `GroundDeceleration` | `CharacterConfig` | `float GroundDeceleration` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 119 |
| `GroundEntityId` | `CharacterOutput` | `int GroundEntityId` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 420 |
| `GroundFriction` | `GroundContactDetection` | `float GroundFriction` | `YamaEngine/Physics/RagdollSystem.cs` | 795 |
| `GroundFriction` | `RagdollConfig` | `float GroundFriction = 0.6f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 491 |
| `GroundHeight` | `GroundContactDetection` | `float GroundHeight` | `YamaEngine/Physics/RagdollSystem.cs` | 789 |
| `GroundNormal` | `CharacterControllerReal` | `PhysicsVector3 GroundNormal` | `YamaEngine/Physics/CharacterControllerReal.cs` | 175 |
| `GroundNormal` | `CharacterControllerSystem` | `Vector3 GroundNormal` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 531 |
| `GroundNormal` | `CharacterDebugInfo` | `Vector3 GroundNormal` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2041 |
| `GroundNormal` | `CharacterMoveResult` | `PhysicsVector3 GroundNormal` | `YamaEngine/Physics/CharacterControllerReal.cs` | 99 |
| `GroundNormal` | `CharacterOutput` | `Vector3 GroundNormal` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 417 |
| `GroundNormal` | `CharacterStateSnapshot` | `readonly Vector3 GroundNormal` | `YamaEngine/Physics/CharacterController.cs` | 113 |
| `GroundNormal` | `NativeGroundState` | `NativeVec3 GroundNormal` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 178 |
| `GroundNormal` | `UnityCharacterState` | `Vector3 GroundNormal` | `YamaEngine/Physics/UnityCharacterController.cs` | 109 |
| `GroundPoint` | `UnityCharacterState` | `Vector3 GroundPoint` | `YamaEngine/Physics/UnityCharacterController.cs` | 112 |
| `GroundPosition` | `CharacterStateSnapshot` | `readonly Vector3 GroundPosition` | `YamaEngine/Physics/CharacterController.cs` | 116 |
| `GroundPosition` | `NativeGroundState` | `NativeVec3 GroundPosition` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 177 |
| `GroundProbeRadius` | `CharacterConfig` | `float GroundProbeRadius` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 161 |
| `GroundRestitution` | `RagdollConfig` | `float GroundRestitution = 0.1f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 492 |
| `GroundState` | `CharacterStateSnapshot` | `readonly CharacterGroundState GroundState` | `YamaEngine/Physics/CharacterController.cs` | 110 |
| `Group` | `CollisionFilter` | `int Group` | `YamaEngine/Physics/BroadphaseReal.cs` | 948 |
| `Group` | `RagdollBone` | `string Group = "fullbody"` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 139 |
| `Group` | `RagdollBoneConfig` | `string Group` | `YamaEngine/Physics/RagdollSystem.cs` | 84 |
| `GroupVelocity` | `ParticleGroup` | `Vector3 GroupVelocity` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1332 |
| `HalfExtents` | `AABB` | `Vector3 HalfExtents` | `YamaEngine/Physics/BroadphaseSystem.cs` | 57 |
| `HalfExtents` | `BoxShape` | `Vector3 HalfExtents` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1126 |
| `HalfExtents` | `BroadphaseJob` | `Vector3[] HalfExtents = Array.Empty<Vector3>(); // 简化: 用AABB` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 227 |
| `HalfExtents` | `ChunkState` | `Vector3 HalfExtents` | `YamaEngine/Physics/DestructibleSystem.cs` | 567 |
| `HalfExtents` | `ColliderComponent` | `Vector3 HalfExtents` | `YamaEngine/Physics/UnityColliderSystem.cs` | 56 |
| `HalfExtents` | `CollisionShape` | `Vector3 HalfExtents` | `YamaEngine/Physics/CollisionBaker.cs` | 91 |
| `HalfExtents` | `DestructibleChunk` | `Vector3 HalfExtents` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 613 |
| `HalfExtents` | `EnhancedPhysicsBody` | `Vector3 HalfExtents` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 49 |
| `HalfExtents` | `OBBShape` | `PhysicsVector3 HalfExtents` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1525 |
| `HalfExtents` | `RealBoxShape` | `PhysicsVector3 HalfExtents` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2202 |
| `HalfExtents` | `UpdateAabbJob` | `Vector3[] HalfExtents = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 424 |
| `HalfHeight` | `CapsuleShape` | `float HalfHeight` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1213 |
| `HalfHeight` | `CharacterControllerConfig` | `float HalfHeight` | `YamaEngine/Physics/CharacterControllerReal.cs` | 48 |
| `HalfHeight` | `CharacterSettings` | `float HalfHeight = 0.6f` | `YamaEngine/Physics/CharacterController.cs` | 50 |
| `HalfHeight` | `RealCapsuleShape` | `float HalfHeight` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2407 |
| `HalfHeight` | `UnityCharacterSettings` | `float HalfHeight = 0.6f` | `YamaEngine/Physics/UnityCharacterController.cs` | 33 |
| `HandbrakeInput` | `BrakeSystem` | `float HandbrakeInput` | `YamaEngine/Physics/VehiclePhysics.cs` | 707 |
| `HandbrakeTorque` | `BrakeSystem` | `float HandbrakeTorque = 3000f` | `YamaEngine/Physics/VehiclePhysics.cs` | 692 |
| `Handle` | `CharacterController` | `CharacterHandle Handle` | `YamaEngine/Physics/CharacterController.cs` | 160 |
| `Handle` | `PhysicsSceneInstance` | `PhysicsSceneHandle Handle` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 91 |
| `Hardness` | `ColliderMaterial` | `float Hardness` | `YamaEngine/Physics/UnityColliderSystem.cs` | 154 |
| `Hardness` | `DestructibleMaterial` | `float Hardness = 5f` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 583 |
| `HasAngleLimits` | `SolverHingeConstraint` | `bool HasAngleLimits` | `YamaEngine/Physics/CollisionSolverReal.cs` | 688 |
| `HasCCDThisFrame` | `CCDSystem` | `bool HasCCDThisFrame` | `YamaEngine/Physics/CCDSystem.cs` | 84 |
| `HasChanges` | `SceneDiff` | `bool HasChanges` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2197 |
| `HasCollision` | `CcdResult` | `bool HasCollision` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 111 |
| `HasCollision` | `CollisionQueryOutput` | `bool HasCollision` | `YamaEngine/Physics/CollisionDispatcher.cs` | 94 |
| `HasCollision` | `NarrowphaseResult` | `bool HasCollision` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 321 |
| `HasContact` | `PersistentContactManager` | `bool HasContact(uint bodyA, uint bodyB)` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 145 |
| `HasHit` | `RaycastDebugData` | `bool HasHit` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2276 |
| `HasHit` | `RaycastHitEx` | `bool HasHit` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 50 |
| `HasHit` | `SweepResult` | `bool HasHit` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 801 |
| `HasLimits` | `SolverSliderConstraint` | `bool HasLimits` | `YamaEngine/Physics/CollisionSolverReal.cs` | 816 |
| `HasMore` | `PhysicsBinaryReader` | `bool HasMore` | `YamaEngine/Physics/PhysicsSerialization.cs` | 541 |
| `HasSelection` | `PhysicsDebugger` | `bool HasSelection` | `YamaEngine/Physics/PhysicsDebugger.cs` | 400 |
| `HasTarget` | `AICharacterController` | `bool HasTarget` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2217 |
| `HasWaves` | `FluidProperties` | `bool HasWaves` | `YamaEngine/Physics/BuoyancySystem.cs` | 57 |
| `Hash` | `SpatialHash` | `SpatialHash Hash` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1333 |
| `Height` | `CapsuleShape` | `float Height` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1217 |
| `Height` | `ColliderComponent` | `float Height` | `YamaEngine/Physics/UnityColliderSystem.cs` | 62 |
| `Height` | `DynamicTreeNode` | `int Height` | `YamaEngine/Physics/BroadphaseReal.cs` | 33 |
| `Height` | `EnhancedPhysicsBody` | `float Height` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 50 |
| `Height` | `FlagPhysics` | `int Height` | `YamaEngine/Physics/WindFieldSystem.cs` | 1023 |
| `Height` | `ForceFieldShape` | `float Height` | `YamaEngine/Physics/ForceFieldSystem.cs` | 111 |
| `Height` | `ShipConfig` | `float Height` | `YamaEngine/Physics/BuoyancySystem.cs` | 1027 |
| `HeightCount` | `HeightFieldShape` | `int HeightCount` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2324 |
| `HeightFieldShape` | `HeightFieldShape` | `HeightFieldShape(float[] heights, int width, int heightCount,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2328 |
| `HeightScale` | `HeightfieldShape` | `float HeightScale = 1.0f` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1729 |
| `Heightfield` | `PhysicsShapeInfo` | `PhysicsHeightfieldInfo? Heightfield` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2289 |
| `Heightfield` | `SerializedShape` | `SerializedHeightfield? Heightfield` | `YamaEngine/Physics/PhysicsSerialization.cs` | 225 |
| `HeightfieldCellSize` | `CollisionShape` | `float HeightfieldCellSize` | `YamaEngine/Physics/CollisionBaker.cs` | 115 |
| `HeightfieldHeight` | `CollisionShape` | `int HeightfieldHeight` | `YamaEngine/Physics/CollisionBaker.cs` | 113 |
| `HeightfieldHeightScale` | `CollisionShape` | `float HeightfieldHeightScale` | `YamaEngine/Physics/CollisionBaker.cs` | 116 |
| `HeightfieldHeights` | `CollisionShape` | `float[] HeightfieldHeights = Array.Empty<float>()` | `YamaEngine/Physics/CollisionBaker.cs` | 111 |
| `HeightfieldOrigin` | `CollisionShape` | `Vector3 HeightfieldOrigin` | `YamaEngine/Physics/CollisionBaker.cs` | 114 |
| `HeightfieldResolution` | `CollisionCookingOptions` | `int HeightfieldResolution = 64` | `YamaEngine/Physics/CollisionBaker.cs` | 59 |
| `HeightfieldScale` | `CollisionCookingOptions` | `float HeightfieldScale = 1.0f` | `YamaEngine/Physics/CollisionBaker.cs` | 62 |
| `HeightfieldShape` | `HeightfieldShape` | `HeightfieldShape(float[,] heights, float cellSize, Vector3 origin)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1750 |
| `HeightfieldWidth` | `CollisionShape` | `int HeightfieldWidth` | `YamaEngine/Physics/CollisionBaker.cs` | 112 |
| `Heights` | `HeightFieldShape` | `float[] Heights` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2322 |
| `Heights` | `HeightfieldShape` | `float[,]? Heights` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1726 |
| `Heights` | `PhysicsHeightfieldInfo` | `float[] Heights = Array.Empty<float>()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2311 |
| `Heights` | `SerializedHeightfield` | `float[] Heights` | `YamaEngine/Physics/PhysicsSerialization.cs` | 247 |
| `HighCcd` | `LODConfig` | `bool HighCcd = true` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 959 |
| `HighIterations` | `LODConfig` | `int HighIterations = 10` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 947 |
| `HighPrecision` | `CcdConfig` | `static CcdConfig HighPrecision` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 91 |
| `HighSubsteps` | `LODConfig` | `int HighSubsteps = 4` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 953 |
| `HingeJoint` | `HingeJoint` | `HingeJoint(RigidBody bodyA, RigidBody bodyB,` | `YamaEngine/Physics/ConstraintSystem.cs` | 328 |
| `History` | `PhysicsDebugConsole` | `IReadOnlyList<string> History` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2567 |
| `HistoryCount` | `PhysicsProfiler` | `int HistoryCount` | `YamaEngine/Physics/PhysicsProfiler.cs` | 229 |
| `Hit` | `RaycastResult` | `bool Hit` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1252 |
| `HitBodies` | `CharacterMoveResult` | `List<int> HitBodies` | `YamaEngine/Physics/CharacterControllerReal.cs` | 105 |
| `HitBodyId` | `RaycastDebugData` | `int HitBodyId` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2280 |
| `HitBodyId` | `SweepResult` | `int HitBodyId` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 806 |
| `HitDistance` | `RaycastDebugData` | `float HitDistance` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2279 |
| `HitDistance` | `SweepResult` | `float HitDistance` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 805 |
| `HitEntityId` | `CharacterCollisionInfo` | `int HitEntityId` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 276 |
| `HitNormal` | `RaycastDebugData` | `Vector3 HitNormal` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2278 |
| `HitNormal` | `SweepResult` | `Vector3 HitNormal` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 804 |
| `HitObject` | `RaycastHitData` | `object HitObject` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1864 |
| `HitPoint` | `RaycastDebugData` | `Vector3 HitPoint` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2277 |
| `HitPoint` | `SweepResult` | `Vector3 HitPoint` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 803 |
| `Honey` | `FluidConfig` | `static FluidConfig Honey` | `YamaEngine/Physics/FluidParticleSystem.cs` | 208 |
| `HorizontalSpeed` | `CharacterStateSnapshot` | `readonly float HorizontalSpeed` | `YamaEngine/Physics/CharacterController.cs` | 122 |
| `HorizontalSpeed` | `UnityCharacterState` | `float HorizontalSpeed` | `YamaEngine/Physics/UnityCharacterController.cs` | 121 |
| `HorizontalVelocity` | `CharacterControllerSystem` | `Vector3 HorizontalVelocity` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 513 |
| `HorizontalVelocity` | `CharacterOutput` | `Vector3 HorizontalVelocity` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 405 |
| `HorizontalVelocity` | `CharacterStateSnapshotNetwork` | `Vector3 HorizontalVelocity` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2309 |
| `HotspotAnalyzer` | `HotspotAnalyzer` | `HotspotAnalyzer(PhysicsProfiler profiler)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 837 |
| `HullDragX` | `ShipConfig` | `float HullDragX = 0.3f;  // 船体X方向阻力` | `YamaEngine/Physics/BuoyancySystem.cs` | 1031 |
| `HullDragZ` | `ShipConfig` | `float HullDragZ = 0.3f;  // 船体Z方向阻力` | `YamaEngine/Physics/BuoyancySystem.cs` | 1032 |
| `HysteresisBand` | `AdaptiveSubstepper` | `int HysteresisBand` | `YamaEngine/Physics/Innovations/AdaptiveSubstepper.cs` | 29 |
| `I3` | `VolumePBDConstraint` | `int I0, I1, I2, I3` | `YamaEngine/Physics/PBDSolver.cs` | 184 |
| `ICollisionShape` | `ShapeDatabase` | `T? Get<T>(ShapeId id) where T : class, ICollisionShape` | `YamaEngine/Physics/ShapeDatabase.cs` | 92 |
| `ICollisionShape` | `ShapeDatabase` | `T? Get<T>(int id) where T : class, ICollisionShape` | `YamaEngine/Physics/ShapeDatabase.cs` | 98 |
| `Ice` | `PhysicsMaterialEnhanced` | `static PhysicsMaterialEnhanced Ice` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 29 |
| `Id` | `ConstraintData` | `int Id` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 162 |
| `Id` | `DestructibleChunk` | `int Id` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 605 |
| `Id` | `EnhancedPhysicsBody` | `int Id` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 36 |
| `Id` | `MagneticSource` | `int Id` | `YamaEngine/Physics/MagnetismSystem.cs` | 57 |
| `Id` | `ParticleEmitter` | `int Id` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 288 |
| `Id` | `ParticleGroup` | `int Id` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1329 |
| `Id` | `PhysicsBodyInfo` | `int Id` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2244 |
| `Id` | `PhysicsConstraintInfo` | `int Id` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2332 |
| `Id` | `PhysicsIsland` | `int Id` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 225 |
| `Id` | `PhysicsMaterialInfo` | `int Id` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2320 |
| `Id` | `PhysicsShapeInfo` | `int Id` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2274 |
| `Id` | `RagdollBone` | `int Id` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 106 |
| `Id` | `RagdollJoint` | `int Id` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 407 |
| `Id` | `SerializedBody` | `int Id` | `YamaEngine/Physics/PhysicsSerialization.cs` | 268 |
| `Id` | `SerializedConstraint` | `int Id` | `YamaEngine/Physics/PhysicsSerialization.cs` | 314 |
| `Id` | `SerializedMaterial` | `int Id` | `YamaEngine/Physics/PhysicsSerialization.cs` | 256 |
| `Id` | `SerializedShape` | `int Id` | `YamaEngine/Physics/PhysicsSerialization.cs` | 210 |
| `Id` | `ShapeExportData` | `int Id` | `YamaEngine/Physics/ShapeDatabase.cs` | 727 |
| `Id` | `WaterBody` | `int Id` | `YamaEngine/Physics/BuoyancySystem.cs` | 212 |
| `Id` | `WindZone` | `int Id` | `YamaEngine/Physics/WindFieldSystem.cs` | 72 |
| `IdleRPM` | `EngineModel` | `float IdleRPM = 800f` | `YamaEngine/Physics/VehiclePhysics.cs` | 407 |
| `IdleRpm` | `Engine` | `float IdleRpm = 800f;        // 怠速` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 72 |
| `IdleWorkerCount` | `PhysicsJobSystem` | `int IdleWorkerCount` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 843 |
| `IdleWorkers` | `JobStats` | `int IdleWorkers` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 75 |
| `IgnoreDynamic` | `QueryFilter` | `bool IgnoreDynamic` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 78 |
| `IgnoreStatic` | `QueryFilter` | `bool IgnoreStatic` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 81 |
| `IgnoreTriggers` | `QueryFilter` | `bool IgnoreTriggers` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 75 |
| `IgnoredBodyIds` | `QueryFilter` | `HashSet<uint>? IgnoredBodyIds` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 84 |
| `IgnoredEntityIds` | `QueryFilter` | `HashSet<int>? IgnoredEntityIds` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 87 |
| `Impulse` | `CollisionEvent` | `float Impulse` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 70 |
| `ImpulseDirection` | `RagdollWound` | `Vector3 ImpulseDirection` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1988 |
| `ImpulseMagnitude` | `RagdollWound` | `float ImpulseMagnitude` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1989 |
| `ImpulseScale` | `DestructibleSystem` | `float ImpulseScale = 1.0f` | `YamaEngine/Physics/DestructibleSystem.cs` | 531 |
| `IncludeDebugInfo` | `SerializationOptions` | `bool IncludeDebugInfo = false` | `YamaEngine/Physics/PhysicsSerialization.cs` | 54 |
| `IncludeProfilingData` | `SerializationOptions` | `bool IncludeProfilingData = false` | `YamaEngine/Physics/PhysicsSerialization.cs` | 57 |
| `IncreaseBroadphaseEfficiency` | `TuningAdvice` | `bool IncreaseBroadphaseEfficiency` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1583 |
| `IncreaseIterations` | `TuningAdvice` | `bool IncreaseIterations` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1578 |
| `Increment` | `CounterEntry` | `void Increment(long delta = 1)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 150 |
| `IncrementCounter` | `GlobalProfiler` | `static void IncrementCounter(string name, long delta = 1)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 823 |
| `IncrementCounter` | `PhysicsProfiler` | `void IncrementCounter(string name, long delta = 1)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 376 |
| `IncrementalUpdate` | `SweepAndPrune` | `void IncrementalUpdate(` | `YamaEngine/Physics/BroadphaseReal.cs` | 670 |
| `Index` | `BodyHandle` | `readonly int Index` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 90 |
| `Index` | `FluidParticle` | `int Index` | `YamaEngine/Physics/FluidParticleSystem.cs` | 53 |
| `IndexA` | `CollisionPBDConstraint` | `int IndexA` | `YamaEngine/Physics/PBDSolver.cs` | 131 |
| `IndexA` | `DistancePBDConstraint` | `int IndexA` | `YamaEngine/Physics/PBDSolver.cs` | 88 |
| `IndexB` | `CollisionPBDConstraint` | `int IndexB` | `YamaEngine/Physics/PBDSolver.cs` | 132 |
| `IndexB` | `DistancePBDConstraint` | `int IndexB` | `YamaEngine/Physics/PBDSolver.cs` | 89 |
| `Indices` | `CollisionMeshData` | `int[] Indices = Array.Empty<int>()` | `YamaEngine/Physics/CollisionBaker.cs` | 368 |
| `Indices` | `MeshShape` | `int[] Indices` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1481 |
| `Indices` | `ShapeMatchingPBDConstraint` | `int[] Indices` | `YamaEngine/Physics/PBDSolver.cs` | 251 |
| `Inertia` | `EngineModel` | `float Inertia = 0.25f` | `YamaEngine/Physics/VehiclePhysics.cs` | 416 |
| `InertiaAxisColor` | `DebugDrawConfig` | `Vector4 InertiaAxisColor = DebugColors.Orange` | `YamaEngine/Physics/PhysicsDebugger.cs` | 241 |
| `InertiaTensor` | `Fragment` | `Matrix4x4 InertiaTensor` | `YamaEngine/Physics/DestructionSystem.cs` | 40 |
| `InertiaTensor` | `PhysicsBodyInfo` | `Matrix4x4 InertiaTensor = Matrix4x4.Identity` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2255 |
| `InertiaTensor` | `RagdollBone` | `Matrix4x4 InertiaTensor = Matrix4x4.Identity` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 159 |
| `InertiaTensor` | `SelectedBodyInfo` | `Matrix4x4 InertiaTensor` | `YamaEngine/Physics/PhysicsDebugger.cs` | 343 |
| `InertiaTensor` | `SerializedBody` | `Matrix4x4 InertiaTensor = Matrix4x4.Identity` | `YamaEngine/Physics/PhysicsSerialization.cs` | 285 |
| `Infinite` | `PhysicsFieldVolume` | `static PhysicsFieldVolume Infinite()` | `YamaEngine/Physics/PhysicsField.cs` | 174 |
| `InitPositionSolve` | `Constraint` | `virtual void InitPositionSolve(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/Constraints.cs` | 147 |
| `InitVelocitySolve` | `Constraint` | `virtual void InitVelocitySolve(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/Constraints.cs` | 141 |
| `InitVelocitySolve` | `PointConstraint` | `override void InitVelocitySolve(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 622 |
| `InitVelocitySolve` | `SolverConstraint` | `virtual void InitVelocitySolve(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 591 |
| `InitVelocitySolve` | `SolverHingeConstraint` | `override void InitVelocitySolve(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 707 |
| `InitVelocitySolve` | `SolverSliderConstraint` | `override void InitVelocitySolve(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 833 |
| `InitialAngularVelocity` | `Fragment` | `Vector3 InitialAngularVelocity` | `YamaEngine/Physics/DestructionSystem.cs` | 42 |
| `InitialVelocity` | `Fragment` | `Vector3 InitialVelocity` | `YamaEngine/Physics/DestructionSystem.cs` | 41 |
| `Initialize` | `ClothSimulator` | `void Initialize(Vector3 origin)` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 185 |
| `Initialize` | `JoltBridge` | `static bool Initialize(int maxJobs = 0, uint tempAllocatorSize = 16 * 1024 * 1024)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 885 |
| `Initialize` | `PhysXPhysicsSystem` | `void Initialize()` | `YamaEngine/Physics/PhysXIntegration.cs` | 472 |
| `Initialize` | `PhysXWorld` | `void Initialize()` | `YamaEngine/Physics/PhysXIntegration.cs` | 204 |
| `Initialize` | `PhysicsJobSystem` | `void Initialize()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 868 |
| `Initialize` | `SPHSimulator` | `void Initialize(PhysicsVector3 startPosition, PhysicsVector3 size)` | `YamaEngine/Physics/FluidParticleSystem.cs` | 270 |
| `Initialize` | `ShipPhysics` | `void Initialize(Vector3 position, Quaternion orientation)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1094 |
| `Initialize` | `UnityClothSimulator` | `void Initialize(Vector3 origin)` | `YamaEngine/Physics/UnityClothSystem.cs` | 263 |
| `InitializeData` | `VectorField` | `void InitializeData()` | `YamaEngine/Physics/PhysicsField.cs` | 757 |
| `InitializeFromPose` | `RagdollPhysicsSystem` | `void InitializeFromPose(Dictionary<RagdollBoneType, (Vector3 pos, Quaternion rot)> pose)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 890 |
| `InitializeGPU` | `ClothSimulator` | `void InitializeGPU(RHIDevice device)` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 393 |
| `Input` | `CharacterInputFrame` | `CharacterInput Input` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2385 |
| `Input` | `SteeringSystem` | `float Input` | `YamaEngine/Physics/VehiclePhysics.cs` | 632 |
| `Insert` | `BroadphaseSystem` | `void Insert(int bodyId, AABB box)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 971 |
| `Insert` | `DynamicAABBTree` | `int Insert(AABBShape aabb, object userData)` | `YamaEngine/Physics/BroadphaseReal.cs` | 76 |
| `Insert` | `DynamicBVH` | `int Insert(int bodyId, AABB bounds)` | `YamaEngine/Physics/PhysicsSystem.cs` | 46 |
| `Insert` | `ParticleSpatialGrid` | `void Insert(int particleIndex, Vector3 position)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 442 |
| `Insert` | `SpatialHash` | `void Insert(int bodyId, Vector3 position)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1208 |
| `Insert` | `SpatialHashGrid` | `void Insert(int objectId, AABBShape aabb)` | `YamaEngine/Physics/BroadphaseReal.cs` | 773 |
| `Instance` | `GlobalProfiler` | `static PhysicsProfiler Instance` | `YamaEngine/Physics/PhysicsProfiler.cs` | 800 |
| `Instance` | `PhysXPhysicsSystem` | `static PhysXPhysicsSystem Instance` | `YamaEngine/Physics/PhysXIntegration.cs` | 468 |
| `Instance` | `PhysicsWorldReal` | `static PhysicsWorldReal? Instance` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 78 |
| `Instance` | `RagdollController` | `RagdollInstance Instance` | `YamaEngine/Physics/RagdollSystem.cs` | 594 |
| `Instances` | `ShapeContainer` | `IReadOnlyList<ShapeInstance> Instances` | `YamaEngine/Physics/ShapeDatabase.cs` | 909 |
| `Integrate` | `RK4Integrator` | `void Integrate(RigidBody body, float dt)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 502 |
| `Integrate` | `RagdollBone` | `void Integrate(float dt, Vector3 gravity)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 339 |
| `Integrate` | `SymplecticEulerIntegrator` | `void Integrate(RigidBody body, float dt)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 381 |
| `Integrate` | `VelocityVerletIntegrator` | `void Integrate(RigidBody body, float dt)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 445 |
| `IntegrateExplicitEuler` | `RigidBodyDynamics` | `static void IntegrateExplicitEuler(ref Vector3 position, ref Quaternion orientation,` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 178 |
| `IntegrateIslandJob` | `IntegrateIslandJob` | `IntegrateIslandJob()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 168 |
| `IntegrateOrientation` | `RigidBodyDynamics` | `static void IntegrateOrientation(ref Quaternion orientation, Vector3 angularVelocity, float dt)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 235 |
| `IntegrateRK4` | `RigidBodyDynamics` | `static void IntegrateRK4(ref Vector3 position, ref Vector3 velocity,` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 211 |
| `IntegrateSemiImplicitEuler` | `RigidBodyDynamics` | `static void IntegrateSemiImplicitEuler(ref Vector3 position, ref Quaternion orientation,` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 158 |
| `IntegrateTimeMs` | `DebugStatsSnapshot` | `float IntegrateTimeMs` | `YamaEngine/Physics/PhysicsDebugger.cs` | 325 |
| `IntegrateTimeMs` | `PipelineStats` | `double IntegrateTimeMs` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1359 |
| `IntegrateVerlet` | `RigidBodyDynamics` | `static void IntegrateVerlet(ref Vector3 position, ref Vector3 velocity,` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 196 |
| `IntegrationMs` | `FrameStats` | `double IntegrationMs` | `YamaEngine/Physics/PhysicsProfiler.cs` | 116 |
| `IntegrationScope` | `PhysicsProfilerExtensions` | `static ProfileScope IntegrationScope(this PhysicsProfiler p)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 775 |
| `IntegrationThreshold` | `PerformanceWarningConfig` | `double IntegrationThreshold = 3.0` | `YamaEngine/Physics/PhysicsProfiler.cs` | 617 |
| `Intensity` | `CausticsApproximator` | `float Intensity` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 227 |
| `Intensity` | `WaterSoundEvent` | `float Intensity` | `YamaEngine/Physics/BuoyancySystem.cs` | 1295 |
| `InteractPressed` | `CharacterInput` | `bool InteractPressed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 378 |
| `Interpolation` | `RigidbodyComponent` | `RigidbodyInterpolationMode Interpolation` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 177 |
| `Intersect` | `GJK` | `static GJKResult Intersect(GJKSupportFunction supportA, GJKSupportFunction supportB)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1048 |
| `IntersectAABBvsAABB` | `SAT` | `static bool IntersectAABBvsAABB(AABBShape a, AABBShape b,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1663 |
| `IntersectCapsulevsCapsule` | `SAT` | `static bool IntersectCapsulevsCapsule(CapsuleShapeData a, CapsuleShapeData b,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1789 |
| `IntersectOBBvsAABB` | `SAT` | `static bool IntersectOBBvsAABB(OBBShape obb, AABBShape aabb,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1685 |
| `IntersectOBBvsOBB` | `SAT` | `static bool IntersectOBBvsOBB(OBBShape a, OBBShape b,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1604 |
| `IntersectSpherevsAABB` | `SAT` | `static bool IntersectSpherevsAABB(SphereShapeData sphere, AABBShape aabb,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1756 |
| `IntersectSpherevsOBB` | `SAT` | `static bool IntersectSpherevsOBB(SphereShapeData sphere, OBBShape obb,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1694 |
| `IntersectSpherevsSphere` | `SAT` | `static bool IntersectSpherevsSphere(SphereShapeData a, SphereShapeData b,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1729 |
| `Intersecting` | `GJKResult` | `bool Intersecting` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1025 |
| `Intersects` | `AABB` | `bool Intersects(in AABB other)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 95 |
| `Intervals` | `SweepAndPrune` | `List<SAPInterval> Intervals` | `YamaEngine/Physics/BroadphaseReal.cs` | 559 |
| `InvInertiaA` | `ContactConstraint` | `Matrix4x4 InvInertiaA` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 339 |
| `InvInertiaB` | `ContactConstraint` | `Matrix4x4 InvInertiaB` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 340 |
| `InvInertiaTensor` | `BodyDesc` | `Matrix4x4 InvInertiaTensor` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1199 |
| `InvInertiaWorld` | `RigidBody` | `PhysicsMatrix3x3 InvInertiaWorld` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 73 |
| `InvMass` | `BodySlot` | `float InvMass` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 135 |
| `InvMass` | `ClothPBDParticle` | `float InvMass` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 39 |
| `InvMass` | `ClothParticle` | `float InvMass` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 69 |
| `InvMass` | `RigidBody` | `float InvMass` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 65 |
| `InvMass` | `RopeNode` | `float InvMass` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 31 |
| `InvMass` | `SPHFluidParticle` | `float InvMass` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 58 |
| `InvMass` | `SoftParticle` | `float InvMass` | `YamaEngine/Physics/SoftBodySystem.cs` | 35 |
| `InvMass2` | `ConstraintSolver` | `float InvMass2` | `YamaEngine/Physics/ConstraintSolver.cs` | 65 |
| `InvMass3` | `ConstraintSolver` | `float InvMass3` | `YamaEngine/Physics/ConstraintSolver.cs` | 66 |
| `InvMass4` | `ConstraintSolver` | `float InvMass4` | `YamaEngine/Physics/ConstraintSolver.cs` | 67 |
| `InvMass5` | `ConstraintSolver` | `float InvMass5` | `YamaEngine/Physics/ConstraintSolver.cs` | 68 |
| `InvMassA` | `ContactConstraint` | `float InvMassA` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 337 |
| `InvMassB` | `ContactConstraint` | `float InvMassB` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 338 |
| `InvSmoothstep` | `Falloff` | `static float InvSmoothstep(float t)` | `YamaEngine/Physics/PhysicsField.cs` | 99 |
| `Invalid` | `ShapeId` | `static ShapeId Invalid` | `YamaEngine/Physics/ShapeDatabase.cs` | 28 |
| `Inverse` | `PhysicsMatrix3x3` | `PhysicsMatrix3x3 Inverse()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 556 |
| `Inverse` | `PhysicsMatrix4x4` | `PhysicsMatrix4x4 Inverse()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 691 |
| `Inverse` | `PhysicsQuaternion` | `PhysicsQuaternion Inverse()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 376 |
| `Inverse` | `PhysicsTransform` | `PhysicsTransform Inverse()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 768 |
| `InverseInertia` | `MassProperties` | `Matrix4x4 InverseInertia` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 434 |
| `InverseInertiaTensor` | `RagdollBone` | `Matrix4x4 InverseInertiaTensor = Matrix4x4.Identity` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 160 |
| `InverseInertiaTensorLocal` | `RigidBody` | `PhysicsMatrix3x3 InverseInertiaTensorLocal` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 67 |
| `InverseInertias` | `IntegrateIslandJob` | `Matrix4x4[] InverseInertias` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 159 |
| `InverseInertias` | `IntegrateVelocityJob` | `Matrix4x4[] InverseInertias = Array.Empty<Matrix4x4>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 469 |
| `InverseMass` | `ClothParticleEx` | `float InverseMass` | `YamaEngine/Physics/UnityClothSystem.cs` | 38 |
| `InverseMass` | `EnhancedPhysicsBody` | `float InverseMass = 1f` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 47 |
| `InverseMass` | `MassProperties` | `float InverseMass` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 433 |
| `InverseMass` | `PBDParticle` | `float InverseMass` | `YamaEngine/Physics/PBDSolver.cs` | 40 |
| `InverseMass` | `RagdollBone` | `float InverseMass = 1f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 158 |
| `InverseMass` | `SelectedBodyInfo` | `float InverseMass` | `YamaEngine/Physics/PhysicsDebugger.cs` | 342 |
| `InverseMass` | `SoftBodyParticle` | `float InverseMass` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 21 |
| `InverseMasses` | `IntegrateIslandJob` | `float[] InverseMasses` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 158 |
| `InverseMasses` | `IntegratePositionJob` | `float[] InverseMasses = Array.Empty<float>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 508 |
| `InverseMasses` | `IntegrateVelocityJob` | `float[] InverseMasses = Array.Empty<float>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 468 |
| `InverseMasses` | `ParticleData` | `float[] InverseMasses` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 200 |
| `InverseMasses` | `SleepCheckJob` | `float[] InverseMasses = Array.Empty<float>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 551 |
| `InvertOrIdentity` | `RigidBodyDynamics` | `static Matrix4x4 InvertOrIdentity(Matrix4x4 m)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 135 |
| `Iron` | `MagneticMaterials` | `static MagneticBody Iron` | `YamaEngine/Physics/MagnetismSystem.cs` | 890 |
| `IsActive` | `CollisionPair` | `bool IsActive` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1503 |
| `IsActive` | `ParticleData` | `bool[] IsActive` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 210 |
| `IsActive` | `RagdollInstance` | `bool IsActive` | `YamaEngine/Physics/RagdollSystem.cs` | 113 |
| `IsActive` | `RagdollPhysicsSystem` | `bool IsActive` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 779 |
| `IsAiming` | `CharacterInput` | `bool IsAiming` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 384 |
| `IsAlive` | `VehiclePhysicsSystem` | `bool IsAlive = true` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 159 |
| `IsAutomatic` | `Drivetrain` | `bool IsAutomatic = true` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 98 |
| `IsBodyActive` | `PhysicsWorld` | `bool IsBodyActive(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 403 |
| `IsBoneInContact` | `GroundContactDetection` | `bool IsBoneInContact(string boneName)` | `YamaEngine/Physics/RagdollSystem.cs` | 882 |
| `IsBraked` | `WheelComponent` | `bool IsBraked` | `YamaEngine/Physics/VehiclePhysics.cs` | 270 |
| `IsBroken` | `Constraint` | `bool IsBroken` | `YamaEngine/Physics/Constraints.cs` | 78 |
| `IsBroken` | `PhysicsJoint` | `bool IsBroken` | `YamaEngine/Physics/ConstraintSystem.cs` | 96 |
| `IsBroken` | `RagdollJoint` | `bool IsBroken` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 462 |
| `IsBroken` | `RopeSimulationSystem` | `bool IsBroken()` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 454 |
| `IsBusy` | `PhysicsWorker` | `bool IsBusy` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 609 |
| `IsCcdEnabled` | `ContinuousCollisionDetector` | `bool IsCcdEnabled(int bodyId)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 205 |
| `IsComplete` | `CookingProgressEventArgs` | `bool IsComplete` | `YamaEngine/Physics/CollisionBaker.cs` | 1652 |
| `IsCompleted` | `PhysicsJobBatch` | `bool IsCompleted` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 704 |
| `IsCrouching` | `CharacterInput` | `bool IsCrouching` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 369 |
| `IsDegenerate` | `GJKSimplex` | `bool IsDegenerate(float epsilon = 1e-6f)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1012 |
| `IsDisposed` | `CharacterController` | `bool IsDisposed` | `YamaEngine/Physics/CharacterController.cs` | 166 |
| `IsDisposed` | `Constraint` | `bool IsDisposed` | `YamaEngine/Physics/Constraints.cs` | 72 |
| `IsDisposed` | `UnityJoint` | `bool IsDisposed` | `YamaEngine/Physics/UnityJointSystem.cs` | 95 |
| `IsDynamicBody` | `CharacterCollisionInfo` | `bool IsDynamicBody` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 294 |
| `IsEmpty` | `ContactManifold` | `bool IsEmpty` | `YamaEngine/Physics/CollisionSolverReal.cs` | 189 |
| `IsEnabled` | `ForceField` | `bool IsEnabled` | `YamaEngine/Physics/PhysicsField.cs` | 314 |
| `IsEnabled` | `MagneticBody` | `bool IsEnabled = true` | `YamaEngine/Physics/MagnetismSystem.cs` | 203 |
| `IsEnabled` | `MagneticSource` | `bool IsEnabled = true` | `YamaEngine/Physics/MagnetismSystem.cs` | 67 |
| `IsEnabled` | `NoiseField` | `bool IsEnabled` | `YamaEngine/Physics/PhysicsField.cs` | 681 |
| `IsEnabled` | `ParticleConstraint` | `bool IsEnabled` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1407 |
| `IsEnabled` | `ParticleEmitter` | `bool IsEnabled = true` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 293 |
| `IsEnabled` | `ParticleGroup` | `bool IsEnabled = true` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1333 |
| `IsEnabled` | `RadialVectorField` | `bool IsEnabled` | `YamaEngine/Physics/PhysicsField.cs` | 576 |
| `IsEnabled` | `UniformVectorField` | `bool IsEnabled` | `YamaEngine/Physics/PhysicsField.cs` | 545 |
| `IsEnabled` | `VectorField` | `bool IsEnabled` | `YamaEngine/Physics/PhysicsField.cs` | 732 |
| `IsEnabled` | `VortexField` | `bool IsEnabled` | `YamaEngine/Physics/PhysicsField.cs` | 623 |
| `IsEnabled` | `WaterBody` | `bool IsEnabled = true` | `YamaEngine/Physics/BuoyancySystem.cs` | 222 |
| `IsEnabled` | `WindZone` | `bool IsEnabled = true` | `YamaEngine/Physics/WindFieldSystem.cs` | 88 |
| `IsFeasible` | `EPATriangle` | `bool IsFeasible` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1221 |
| `IsFinished` | `ParticleEmitter` | `bool IsFinished` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 299 |
| `IsFloating` | `BuoyantBody` | `bool IsFloating` | `YamaEngine/Physics/BuoyancySystem.cs` | 366 |
| `IsFractured` | `DestructibleChunk` | `bool IsFractured` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 621 |
| `IsGrounded` | `CharacterController` | `bool IsGrounded` | `YamaEngine/Physics/CharacterController.cs` | 172 |
| `IsGrounded` | `CharacterControllerReal` | `bool IsGrounded` | `YamaEngine/Physics/CharacterControllerReal.cs` | 177 |
| `IsGrounded` | `CharacterMoveResult` | `bool IsGrounded` | `YamaEngine/Physics/CharacterControllerReal.cs` | 102 |
| `IsGrounded` | `RaycastSuspension` | `bool IsGrounded` | `YamaEngine/Physics/VehiclePhysics.cs` | 177 |
| `IsGrounded` | `UnityCharacterController` | `bool IsGrounded` | `YamaEngine/Physics/UnityCharacterController.cs` | 166 |
| `IsGrounded` | `UnityCharacterState` | `bool IsGrounded` | `YamaEngine/Physics/UnityCharacterController.cs` | 106 |
| `IsGrounded` | `WheelComponent` | `bool IsGrounded` | `YamaEngine/Physics/VehiclePhysics.cs` | 297 |
| `IsHighlighted` | `RagdollBone` | `bool IsHighlighted` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 195 |
| `IsInHorizontalRange` | `WaterBody` | `bool IsInHorizontalRange(Vector3 point)` | `YamaEngine/Physics/BuoyancySystem.cs` | 232 |
| `IsInWater` | `CharacterDebugInfo` | `bool IsInWater` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2048 |
| `IsInWater` | `CharacterOutput` | `bool IsInWater` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 438 |
| `IsInitialized` | `ClothSimulator` | `bool IsInitialized` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 178 |
| `IsInitialized` | `JoltBridge` | `static bool IsInitialized` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 873 |
| `IsInitialized` | `PhysXWorld` | `bool IsInitialized` | `YamaEngine/Physics/PhysXIntegration.cs` | 195 |
| `IsInitialized` | `SPHSimulator` | `bool IsInitialized` | `YamaEngine/Physics/FluidParticleSystem.cs` | 255 |
| `IsInitialized` | `UnityClothSimulator` | `bool IsInitialized` | `YamaEngine/Physics/UnityClothSystem.cs` | 247 |
| `IsKinematic` | `EnhancedPhysicsBody` | `bool IsKinematic` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 60 |
| `IsKinematic` | `RigidBody` | `bool IsKinematic` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 87 |
| `IsKinematic` | `RigidbodyComponent` | `bool IsKinematic` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 161 |
| `IsLayerEnabled` | `PhysicsDebugger` | `bool IsLayerEnabled(DebugRenderLayer layer)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2101 |
| `IsLeaf` | `BVHNode` | `bool IsLeaf` | `YamaEngine/Physics/CollisionBaker.cs` | 352 |
| `IsLeaf` | `BroadphaseSystem` | `bool IsLeaf` | `YamaEngine/Physics/BroadphaseSystem.cs` | 445 |
| `IsLeaf` | `BroadphaseSystem` | `bool IsLeaf` | `YamaEngine/Physics/BroadphaseSystem.cs` | 1068 |
| `IsLeaf` | `DynamicTreeNode` | `bool IsLeaf` | `YamaEngine/Physics/BroadphaseReal.cs` | 37 |
| `IsLeaf` | `FieldBVHNode` | `bool IsLeaf` | `YamaEngine/Physics/ForceFieldSystem.cs` | 401 |
| `IsLedgeHanging` | `CharacterOutput` | `bool IsLedgeHanging` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 450 |
| `IsLooping` | `ParticleEmitterConfig` | `bool IsLooping = true` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 153 |
| `IsLyingOnGround` | `GroundContactDetection` | `bool IsLyingOnGround` | `YamaEngine/Physics/RagdollSystem.cs` | 895 |
| `IsMin` | `SAPInterval` | `bool IsMin` | `YamaEngine/Physics/BroadphaseReal.cs` | 549 |
| `IsNull` | `CharacterHandle` | `bool IsNull` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 304 |
| `IsNull` | `PhysicsSystemHandle` | `bool IsNull` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 269 |
| `IsNull` | `ShapeHandle` | `bool IsNull` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 293 |
| `IsNull` | `ShapeSettingsHandle` | `bool IsNull` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 282 |
| `IsOnGround` | `CharacterControllerSystem` | `bool IsOnGround` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 525 |
| `IsOnGround` | `CharacterDebugInfo` | `bool IsOnGround` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2046 |
| `IsOnLadder` | `CharacterOutput` | `bool IsOnLadder` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 444 |
| `IsPaused` | `PhysXWorld` | `bool IsPaused` | `YamaEngine/Physics/PhysXIntegration.cs` | 190 |
| `IsPaused` | `PhysicsSceneInstance` | `bool IsPaused` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 100 |
| `IsPaused` | `PhysicsWorldReal` | `bool IsPaused` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 184 |
| `IsPersistent` | `ContactDebugData` | `bool IsPersistent` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2239 |
| `IsPinned` | `ClothParticleEx` | `bool IsPinned` | `YamaEngine/Physics/UnityClothSystem.cs` | 41 |
| `IsPlatform` | `CharacterCollisionInfo` | `bool IsPlatform` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 297 |
| `IsPowered` | `WheelComponent` | `bool IsPowered` | `YamaEngine/Physics/VehiclePhysics.cs` | 267 |
| `IsRecording` | `CharacterInputRecorder` | `bool IsRecording` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2397 |
| `IsRoot` | `RagdollBone` | `bool IsRoot` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 198 |
| `IsRunning` | `AICharacterController` | `bool IsRunning` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2224 |
| `IsRunning` | `CharacterInput` | `bool IsRunning` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 366 |
| `IsRunning` | `PhysXPhysicsSystem` | `bool IsRunning` | `YamaEngine/Physics/PhysXIntegration.cs` | 470 |
| `IsRunning` | `PhysicsJobSystem` | `bool IsRunning` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 846 |
| `IsRunning` | `PhysicsWorker` | `bool IsRunning` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 608 |
| `IsSensor` | `PhysicsBodyInfo` | `bool IsSensor` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2266 |
| `IsSensor` | `SerializedBody` | `bool IsSensor` | `YamaEngine/Physics/PhysicsSerialization.cs` | 304 |
| `IsSensorContact` | `PersistentContactManager` | `bool IsSensorContact(uint bodyA, uint bodyB)` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 154 |
| `IsShifting` | `Transmission` | `bool IsShifting` | `YamaEngine/Physics/VehiclePhysics.cs` | 517 |
| `IsSleeping` | `BodySlot` | `bool IsSleeping` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 141 |
| `IsSleeping` | `EnhancedPhysicsBody` | `bool IsSleeping` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 55 |
| `IsSleeping` | `IslandDebugData` | `bool IsSleeping` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2265 |
| `IsSleeping` | `ParticleData` | `bool[] IsSleeping` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 211 |
| `IsSleeping` | `PhysXWorld` | `bool IsSleeping(IntPtr actor)` | `YamaEngine/Physics/PhysXIntegration.cs` | 420 |
| `IsSleeping` | `PhysicsBodyInfo` | `bool IsSleeping` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2262 |
| `IsSleeping` | `RagdollBone` | `bool IsSleeping` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 178 |
| `IsSleeping` | `RagdollDebugDraw` | `bool IsSleeping` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1935 |
| `IsSleeping` | `RigidBody` | `bool IsSleeping` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 90 |
| `IsSleeping` | `RigidbodyComponent` | `bool IsSleeping` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 221 |
| `IsSleeping` | `SelectedBodyInfo` | `bool IsSleeping` | `YamaEngine/Physics/PhysicsDebugger.cs` | 359 |
| `IsSleeping` | `SerializedBody` | `bool IsSleeping` | `YamaEngine/Physics/PhysicsSerialization.cs` | 298 |
| `IsSleeping` | `SleepManager` | `bool IsSleeping(int bodyId)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1769 |
| `IsSleeping` | `UnityClothComponent` | `bool IsSleeping` | `YamaEngine/Physics/UnityClothSystem.cs` | 222 |
| `IsSphere` | `RigidColliderProxy` | `bool IsSphere` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 78 |
| `IsStatic` | `EnhancedPhysicsBody` | `bool IsStatic` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 59 |
| `IsStatic` | `RigidBody` | `bool IsStatic` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 86 |
| `IsSteerable` | `WheelComponent` | `bool IsSteerable` | `YamaEngine/Physics/VehiclePhysics.cs` | 264 |
| `IsSurface` | `FluidParticle` | `bool IsSurface` | `YamaEngine/Physics/FluidParticleSystem.cs` | 47 |
| `IsTouchingWall` | `UnityCharacterState` | `bool IsTouchingWall` | `YamaEngine/Physics/UnityCharacterController.cs` | 115 |
| `IsTrigger` | `BodyDebugData` | `bool IsTrigger` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2210 |
| `IsTrigger` | `BodyDesc` | `bool IsTrigger` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1204 |
| `IsTrigger` | `ColliderComponent` | `bool IsTrigger` | `YamaEngine/Physics/UnityColliderSystem.cs` | 68 |
| `IsTrigger` | `CollisionEvent` | `bool IsTrigger` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 73 |
| `IsTrigger` | `EnhancedPhysicsBody` | `bool IsTrigger` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 52 |
| `IsTrigger` | `SelectedBodyInfo` | `bool IsTrigger` | `YamaEngine/Physics/PhysicsDebugger.cs` | 358 |
| `IsTrigger` | `ShapeInstance` | `bool IsTrigger` | `YamaEngine/Physics/ShapeDatabase.cs` | 872 |
| `IsUnderwater` | `BuoyancySystem` | `bool IsUnderwater(Vector3 point)` | `YamaEngine/Physics/BuoyancySystem.cs` | 514 |
| `IsValid` | `BodyHandle` | `bool IsValid` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 100 |
| `IsValid` | `PhysicsSceneHandle` | `bool IsValid` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 76 |
| `IsValid` | `PhysicsSystemHandle` | `bool IsValid` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 270 |
| `IsValid` | `PhysicsWorld` | `bool IsValid(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 354 |
| `IsValid` | `RigidbodyComponent` | `bool IsValid` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 120 |
| `IsValid` | `ShapeId` | `bool IsValid` | `YamaEngine/Physics/ShapeDatabase.cs` | 27 |
| `IsVisible` | `DestructibleChunk` | `bool IsVisible = true` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 629 |
| `IsWallSliding` | `CharacterDebugInfo` | `bool IsWallSliding` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2047 |
| `IsWallSliding` | `CharacterOutput` | `bool IsWallSliding` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 447 |
| `IslandColors0` | `DebugDrawConfig` | `Vector4 IslandColors0 = DebugColors.Red` | `YamaEngine/Physics/PhysicsDebugger.cs` | 234 |
| `IslandColors1` | `DebugDrawConfig` | `Vector4 IslandColors1 = DebugColors.Green` | `YamaEngine/Physics/PhysicsDebugger.cs` | 235 |
| `IslandColors2` | `DebugDrawConfig` | `Vector4 IslandColors2 = DebugColors.Blue` | `YamaEngine/Physics/PhysicsDebugger.cs` | 236 |
| `IslandColors3` | `DebugDrawConfig` | `Vector4 IslandColors3 = DebugColors.Yellow` | `YamaEngine/Physics/PhysicsDebugger.cs` | 237 |
| `IslandColors4` | `DebugDrawConfig` | `Vector4 IslandColors4 = DebugColors.Magenta` | `YamaEngine/Physics/PhysicsDebugger.cs` | 238 |
| `IslandColors5` | `DebugDrawConfig` | `Vector4 IslandColors5 = DebugColors.Cyan` | `YamaEngine/Physics/PhysicsDebugger.cs` | 239 |
| `IslandCount` | `DebugStatsSnapshot` | `int IslandCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 314 |
| `IslandCount` | `FrameStats` | `int IslandCount` | `YamaEngine/Physics/PhysicsProfiler.cs` | 122 |
| `IslandCount` | `PhysicsWorldStats` | `int IslandCount` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 314 |
| `IslandCount` | `SerializedStats` | `int IslandCount` | `YamaEngine/Physics/PhysicsSerialization.cs` | 339 |
| `IslandId` | `BodyDebugData` | `int IslandId` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2207 |
| `IslandId` | `ConstraintData` | `int IslandId = -1` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 173 |
| `IslandId` | `ContactPoint` | `int IslandId = -1` | `YamaEngine/Physics/CollisionSolverReal.cs` | 81 |
| `IslandId` | `IntegrateIslandJob` | `int IslandId` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 152 |
| `IslandId` | `IslandDebugData` | `int IslandId` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2261 |
| `IslandId` | `PhysicsIsland` | `int IslandId` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 217 |
| `IslandId` | `SelectedBodyInfo` | `int IslandId` | `YamaEngine/Physics/PhysicsDebugger.cs` | 347 |
| `IslandIndex` | `RigidBody` | `int IslandIndex` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 92 |
| `IslandScope` | `PhysicsProfilerExtensions` | `static ProfileScope IslandScope(this PhysicsProfiler p)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 781 |
| `Iterations` | `CcdResult` | `int Iterations` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 129 |
| `Iterations` | `ContactConstraint` | `int Iterations` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 355 |
| `Iterations` | `PBDSolver` | `int Iterations` | `YamaEngine/Physics/PBDSolver.cs` | 408 |
| `Job` | `JobNode` | `IPhysicsJob Job` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1197 |
| `Job` | `PhysicsJobSystem` | `IPhysicsJob Job` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 851 |
| `JobCompleted` | `PhysicsJobSystem` | `event Action<IPhysicsJob>? JobCompleted` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 823 |
| `JobCount` | `PhysicsJobBatch` | `int JobCount` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 703 |
| `JobFailed` | `PhysicsJobSystem` | `event Action<IPhysicsJob, Exception>? JobFailed` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 824 |
| `JobGraph` | `JobGraph` | `JobGraph(PhysicsJobSystem system)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1219 |
| `JobName` | `ParallelForJob` | `string JobName` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 127 |
| `JobNode` | `JobNode` | `JobNode(IPhysicsJob job)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1203 |
| `JobScheduler` | `JobScheduler` | `JobScheduler(PhysicsJobSystem system)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1634 |
| `JobSystemMonitor` | `JobSystemMonitor` | `JobSystemMonitor(PhysicsJobSystem system)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1763 |
| `JobsExecuted` | `PhysicsWorker` | `long JobsExecuted` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 610 |
| `JointBroken` | `RagdollSnapshot` | `bool[] JointBroken` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 2046 |
| `JointParams` | `RagdollBone` | `Dictionary<string, float> JointParams = new Dictionary<string, float>()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 142 |
| `JointParams` | `RagdollBoneConfig` | `Dictionary<string, float> JointParams` | `YamaEngine/Physics/RagdollSystem.cs` | 87 |
| `JointType` | `RagdollBone` | `RagdollJointType JointType = RagdollJointType.BallSocket` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 127 |
| `JointType` | `RagdollBoneConfig` | `RagdollJointType JointType` | `YamaEngine/Physics/RagdollSystem.cs` | 66 |
| `Joints` | `JacobianSolver` | `IReadOnlyList<PhysicsJoint> Joints` | `YamaEngine/Physics/ConstraintSystem.cs` | 1212 |
| `Joints` | `RagdollInstance` | `Dictionary<string, PhysicsJoint> Joints` | `YamaEngine/Physics/RagdollSystem.cs` | 107 |
| `Joints` | `RagdollPhysicsSystem` | `IReadOnlyList<RagdollJoint> Joints` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 776 |
| `Json` | `SerializationOptions` | `static SerializationOptions Json` | `YamaEngine/Physics/PhysicsSerialization.cs` | 105 |
| `Jump` | `CharacterController` | `void Jump()` | `YamaEngine/Physics/CharacterController.cs` | 242 |
| `Jump` | `CharacterControllerReal` | `void Jump(PhysicsVector3 jumpVelocity)` | `YamaEngine/Physics/CharacterControllerReal.cs` | 551 |
| `Jump` | `UnityCharacterController` | `void Jump()` | `YamaEngine/Physics/UnityCharacterController.cs` | 325 |
| `JumpHeight` | `CharacterConfig` | `float JumpHeight` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 122 |
| `JumpHeld` | `CharacterInput` | `bool JumpHeld` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 375 |
| `JumpPressed` | `CharacterInput` | `bool JumpPressed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 372 |
| `JumpSpeed` | `CharacterSettings` | `float JumpSpeed = 6.0f` | `YamaEngine/Physics/CharacterController.cs` | 71 |
| `JumpSpeed` | `UnityCharacterSettings` | `float JumpSpeed = 6f` | `YamaEngine/Physics/UnityCharacterController.cs` | 42 |
| `JumpWithForce` | `CharacterControllerReal` | `void JumpWithForce(float force)` | `YamaEngine/Physics/CharacterControllerReal.cs` | 564 |
| `Jumped` | `CharacterStateSnapshot` | `readonly bool Jumped` | `YamaEngine/Physics/CharacterController.cs` | 119 |
| `JumpsRemaining` | `CharacterControllerSystem` | `int JumpsRemaining` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 528 |
| `JumpsRemaining` | `CharacterDebugInfo` | `int JumpsRemaining` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2049 |
| `JumpsRemaining` | `CharacterOutput` | `int JumpsRemaining` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 423 |
| `JumpsRemaining` | `CharacterStateSnapshotNetwork` | `int JumpsRemaining` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2313 |
| `Kind` | `CollisionShape` | `CollisionShapeKind Kind` | `YamaEngine/Physics/CollisionBaker.cs` | 88 |
| `Kind` | `Constraint` | `ConstraintKind Kind` | `YamaEngine/Physics/Constraints.cs` | 69 |
| `KinematicBodyCount` | `DebugStatsSnapshot` | `int KinematicBodyCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 311 |
| `KineticEnergy` | `SPHFluidStats` | `float KineticEnergy` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 72 |
| `LODConfig` | `PhysicsOptimizationSystem` | `LODConfig LODConfig` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1029 |
| `LODDistance1` | `ParticleSystemConfig` | `float LODDistance1` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 94 |
| `LODDistance2` | `ParticleSystemConfig` | `float LODDistance2` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 95 |
| `LODLevels` | `ParticleData` | `int[] LODLevels` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 214 |
| `Lambda2` | `ConstraintSolver` | `float Lambda2` | `YamaEngine/Physics/ConstraintSolver.cs` | 77 |
| `Lambda3` | `ConstraintSolver` | `float Lambda3` | `YamaEngine/Physics/ConstraintSolver.cs` | 78 |
| `Lambda4` | `ConstraintSolver` | `float Lambda4` | `YamaEngine/Physics/ConstraintSolver.cs` | 79 |
| `Lambda5` | `ConstraintSolver` | `float Lambda5` | `YamaEngine/Physics/ConstraintSolver.cs` | 80 |
| `LargeBoss` | `CharacterPresets` | `static CharacterConfig LargeBoss` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1915 |
| `LastAcceleration` | `EnhancedPhysicsBody` | `Vector3 LastAcceleration` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 57 |
| `LastContactCount` | `RagdollBone` | `int LastContactCount` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 196 |
| `LastContactNormal` | `CollisionPair` | `Vector3 LastContactNormal` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1499 |
| `LastContactPoint` | `CollisionPair` | `Vector3 LastContactPoint` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1498 |
| `LastFieldStrength` | `MagneticBody` | `float LastFieldStrength` | `YamaEngine/Physics/MagnetismSystem.cs` | 207 |
| `LastForce` | `MagneticBody` | `Vector3 LastForce` | `YamaEngine/Physics/MagnetismSystem.cs` | 205 |
| `LastForceApplied` | `BuoyantBody` | `Vector3 LastForceApplied` | `YamaEngine/Physics/BuoyancySystem.cs` | 368 |
| `LastIterationCount` | `JacobianSolver` | `int LastIterationCount` | `YamaEngine/Physics/ConstraintSystem.cs` | 1196 |
| `LastNormalImpulse` | `CollisionPair` | `float LastNormalImpulse` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1500 |
| `LastRecord` | `ProfileEntry` | `DateTime LastRecord` | `YamaEngine/Physics/PhysicsProfiler.cs` | 73 |
| `LastSolveConverged` | `JacobianSolver` | `bool LastSolveConverged` | `YamaEngine/Physics/ConstraintSystem.cs` | 1193 |
| `LastStepMicroseconds` | `PhysicsWorldStats` | `long LastStepMicroseconds` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 316 |
| `LastStepTimeMs` | `ParticlePhysicsSystem` | `float LastStepTimeMs` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 545 |
| `LastStepTimeMs` | `RagdollPhysicsSystem` | `float LastStepTimeMs` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 783 |
| `LastSubsteps` | `AdaptiveSubstepper` | `int LastSubsteps` | `YamaEngine/Physics/Innovations/AdaptiveSubstepper.cs` | 32 |
| `LastTangentImpulse` | `CollisionPair` | `float LastTangentImpulse` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1501 |
| `LastTimeMs` | `ProfileEntry` | `double LastTimeMs` | `YamaEngine/Physics/PhysicsProfiler.cs` | 70 |
| `LastTorque` | `MagneticBody` | `Vector3 LastTorque` | `YamaEngine/Physics/MagnetismSystem.cs` | 206 |
| `LastTorqueApplied` | `BuoyantBody` | `Vector3 LastTorqueApplied` | `YamaEngine/Physics/BuoyancySystem.cs` | 369 |
| `LastUpdateFrame` | `BodyLODInfo` | `int LastUpdateFrame` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1012 |
| `LastWindForce` | `WindAffectedBody` | `Vector3 LastWindForce` | `YamaEngine/Physics/WindFieldSystem.cs` | 301 |
| `LastWindSpeed` | `WindAffectedBody` | `float LastWindSpeed` | `YamaEngine/Physics/WindFieldSystem.cs` | 302 |
| `LateralForce` | `WheelComponent` | `Vector3 LateralForce` | `YamaEngine/Physics/VehiclePhysics.cs` | 294 |
| `LateralFrictionMultiplier` | `PacejkaTireModel` | `float LateralFrictionMultiplier` | `YamaEngine/Physics/VehiclePhysics.cs` | 90 |
| `Latest` | `CharacterStateHistory` | `CharacterStateSnapshotNetwork Latest` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2367 |
| `Lava` | `FluidProperties` | `static FluidProperties Lava` | `YamaEngine/Physics/BuoyancySystem.cs` | 118 |
| `Layer` | `ColliderComponent` | `PhysicsLayer Layer` | `YamaEngine/Physics/UnityColliderSystem.cs` | 77 |
| `Layer` | `CollisionFilter` | `int Layer` | `YamaEngine/Physics/BroadphaseReal.cs` | 942 |
| `Layer` | `DebugPrimitive` | `DebugRenderLayer Layer` | `YamaEngine/Physics/PhysicsDebugger.cs` | 159 |
| `Layer` | `DebugText` | `DebugRenderLayer Layer` | `YamaEngine/Physics/PhysicsDebugger.cs` | 178 |
| `Layer` | `RaycastHitEx` | `PhysicsLayer Layer` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 47 |
| `Layer` | `UnityCharacterSettings` | `PhysicsLayer Layer = PhysicsLayer.Player` | `YamaEngine/Physics/UnityCharacterController.cs` | 75 |
| `LayerA` | `CollisionEvent` | `PhysicsLayer LayerA` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 76 |
| `LayerB` | `CollisionEvent` | `PhysicsLayer LayerB` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 79 |
| `LayerCollides` | `PhysicsLayerCollisionMatrix` | `bool LayerCollides(PhysicsLayer layerA, PhysicsLayer layerB)` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 321 |
| `LayerCollides` | `PhysicsLayerCollisionMatrix` | `bool LayerCollides(int layerA, int layerB)` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 334 |
| `LayerMask` | `ColliderComponent` | `uint LayerMask` | `YamaEngine/Physics/UnityColliderSystem.cs` | 80 |
| `LayerMask` | `QueryFilter` | `uint LayerMask` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 72 |
| `LayerToMask` | `PhysicsLayerMask` | `static uint LayerToMask(int layerIndex)` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 123 |
| `Layout` | `WheeledVehicleComponent` | `DriveLayout Layout = DriveLayout.AllWheelDrive` | `YamaEngine/Physics/VehiclePhysics.cs` | 893 |
| `LeanSensitivity` | `MotorcycleExtension` | `float LeanSensitivity = 0.5f` | `YamaEngine/Physics/VehiclePhysics.cs` | 807 |
| `Left` | `DynamicTreeNode` | `int Left` | `YamaEngine/Physics/BroadphaseReal.cs` | 30 |
| `Left` | `FieldBVHNode` | `FieldBVHNode Left` | `YamaEngine/Physics/ForceFieldSystem.cs` | 397 |
| `LeftChild` | `BVHNode` | `int LeftChild` | `YamaEngine/Physics/CollisionBaker.cs` | 340 |
| `LeftWheelAngle` | `SteeringSystem` | `float LeftWheelAngle` | `YamaEngine/Physics/VehiclePhysics.cs` | 644 |
| `Length` | `EPAEdge` | `float Length` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1212 |
| `Length` | `GizmoArrow` | `float Length` | `YamaEngine/Physics/ForceFieldSystem.cs` | 906 |
| `Length` | `PhysicsBinaryReader` | `long Length` | `YamaEngine/Physics/PhysicsSerialization.cs` | 540 |
| `Length` | `PhysicsBinaryWriter` | `long Length` | `YamaEngine/Physics/PhysicsSerialization.cs` | 384 |
| `Length` | `PhysicsQuaternion` | `float Length()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 364 |
| `Length` | `PhysicsVector2` | `float Length()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 292 |
| `Length` | `PhysicsVector3` | `float Length()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 125 |
| `Length` | `ShipConfig` | `float Length` | `YamaEngine/Physics/BuoyancySystem.cs` | 1025 |
| `Length` | `SpanRef` | `int Length` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 493 |
| `LengthSquared` | `NativeVec3` | `float LengthSquared()` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 63 |
| `LengthSquared` | `PhysicsQuaternion` | `float LengthSquared()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 361 |
| `LengthSquared` | `PhysicsVector2` | `float LengthSquared()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 289 |
| `LengthSquared` | `PhysicsVector3` | `float LengthSquared()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 122 |
| `Lerp` | `MathHelper` | `static float Lerp(float a, float b, float t)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1535 |
| `Lerp` | `MathHelper` | `static Vector3 Lerp(Vector3 a, Vector3 b, float t)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1538 |
| `Lerp` | `PhysicsQuaternion` | `static PhysicsQuaternion Lerp(PhysicsQuaternion a, PhysicsQuaternion b, float t)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 418 |
| `Lerp` | `PhysicsVector3` | `static PhysicsVector3 Lerp(PhysicsVector3 a, PhysicsVector3 b, float t)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 180 |
| `Lifetime` | `DebrisParticle` | `float Lifetime` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 678 |
| `Lifetime` | `ParticleEmitterConfig` | `float Lifetime = 3f` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 139 |
| `LifetimeVariance` | `ParticleEmitterConfig` | `float LifetimeVariance = 0.5f` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 140 |
| `Lifetimes` | `ParticleData` | `float[] Lifetimes` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 201 |
| `LiftCoefficient` | `FlyingVehicleExtension` | `float LiftCoefficient = 0.4f` | `YamaEngine/Physics/VehiclePhysics.cs` | 859 |
| `LiftCoefficient` | `VehicleAerodynamics` | `float LiftCoefficient = -0.1f` | `YamaEngine/Physics/VehiclePhysics.cs` | 767 |
| `LimitBiasFactor` | `HingeJoint` | `float LimitBiasFactor` | `YamaEngine/Physics/ConstraintSystem.cs` | 320 |
| `LimitRelaxation` | `HingeJoint` | `float LimitRelaxation` | `YamaEngine/Physics/ConstraintSystem.cs` | 323 |
| `LimitSoftness` | `HingeJoint` | `float LimitSoftness` | `YamaEngine/Physics/ConstraintSystem.cs` | 317 |
| `LimitedSlipFactor` | `Differential` | `float LimitedSlipFactor = 0.5f` | `YamaEngine/Physics/VehiclePhysics.cs` | 579 |
| `LimitedSlipPreload` | `Differential` | `float LimitedSlipPreload = 50f` | `YamaEngine/Physics/VehiclePhysics.cs` | 576 |
| `LineWidth` | `DebugDrawConfig` | `float LineWidth = 1.5f` | `YamaEngine/Physics/PhysicsDebugger.cs` | 255 |
| `LinearCastThreshold` | `PhysicsWorldSettings` | `float LinearCastThreshold = 0.5f` | `YamaEngine/Physics/PhysicsWorld.cs` | 40 |
| `LinearDamping` | `BodyDesc` | `float LinearDamping` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1200 |
| `LinearDamping` | `BodySlot` | `float LinearDamping` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 138 |
| `LinearDamping` | `Dof6SpringConstraint` | `float LinearDamping = 0` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1121 |
| `LinearDamping` | `EnhancedPhysicsBody` | `float LinearDamping = 0.01f` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 53 |
| `LinearDamping` | `IntegrateIslandJob` | `float LinearDamping` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 162 |
| `LinearDamping` | `IntegrateVelocityJob` | `float LinearDamping` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 472 |
| `LinearDamping` | `NativeBodyCreationSettings` | `float LinearDamping` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 118 |
| `LinearDamping` | `PhysicsBodyInfo` | `float LinearDamping = 0.05f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2258 |
| `LinearDamping` | `PhysicsPipeline` | `float LinearDamping = 0.01f` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1344 |
| `LinearDamping` | `RagdollBone` | `float LinearDamping = 0.05f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 174 |
| `LinearDamping` | `RagdollConfig` | `float LinearDamping = 0.05f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 517 |
| `LinearDamping` | `RigidBody` | `float LinearDamping` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 103 |
| `LinearDamping` | `SelectedBodyInfo` | `Vector3 LinearDamping` | `YamaEngine/Physics/PhysicsDebugger.cs` | 355 |
| `LinearDamping` | `SerializedBody` | `float LinearDamping = 0.05f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 294 |
| `LinearDrag` | `DragForce` | `float LinearDrag` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 644 |
| `LinearLimitMax` | `UnityConfigurableJoint` | `Vector3 LinearLimitMax` | `YamaEngine/Physics/UnityJointSystem.cs` | 374 |
| `LinearLimitMin` | `UnityConfigurableJoint` | `Vector3 LinearLimitMin` | `YamaEngine/Physics/UnityJointSystem.cs` | 371 |
| `LinearLowerLimitX` | `Dof6SpringConstraint` | `float LinearLowerLimitX = float.MinValue, LinearLowerLimitY = float.MinValue, LinearLowerLimitZ = float.MinValue` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1124 |
| `LinearSleepThreshold` | `PhysicsPipeline` | `float LinearSleepThreshold = 0.05f` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1346 |
| `LinearSleepThreshold` | `RagdollConfig` | `float LinearSleepThreshold = 0.1f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 493 |
| `LinearSleepThreshold` | `SleepManager` | `float LinearSleepThreshold = 0.05f;     // m/s` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1685 |
| `LinearSleepThreshold` | `SleepSettings` | `float LinearSleepThreshold` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 762 |
| `LinearStiffnessX` | `Dof6SpringConstraint` | `float LinearStiffnessX = 1, LinearStiffnessY = 1, LinearStiffnessZ = 1` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1119 |
| `LinearThreshold` | `SleepCheckJob` | `float LinearThreshold = 0.05f` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 554 |
| `LinearUpperLimitX` | `Dof6SpringConstraint` | `float LinearUpperLimitX = float.MaxValue, LinearUpperLimitY = float.MaxValue, LinearUpperLimitZ = float.MaxValue` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1125 |
| `LinearVelocities` | `RagdollSnapshot` | `Vector3[] LinearVelocities` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 2044 |
| `LinearVelocity` | `BodyDesc` | `Vector3 LinearVelocity` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1196 |
| `LinearVelocity` | `BodySlot` | `Vector3 LinearVelocity` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 130 |
| `LinearVelocity` | `NativeBodyCreationSettings` | `NativeVec3 LinearVelocity` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 114 |
| `LinearVelocity` | `PhysicsBodyInfo` | `Vector3 LinearVelocity` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2250 |
| `LinearVelocity` | `RagdollBone` | `Vector3 LinearVelocity` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 151 |
| `LinearVelocity` | `RigidBody` | `PhysicsVector3 LinearVelocity` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 41 |
| `LinearVelocity` | `RigidbodyComponent` | `Vector3 LinearVelocity` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 134 |
| `LinearVelocity` | `SerializedBody` | `Vector3 LinearVelocity` | `YamaEngine/Physics/PhysicsSerialization.cs` | 278 |
| `LinearVelocity` | `ShipPhysics` | `Vector3 LinearVelocity` | `YamaEngine/Physics/BuoyancySystem.cs` | 1073 |
| `LinearVelocity` | `WheeledVehicleComponent` | `Vector3 LinearVelocity` | `YamaEngine/Physics/VehiclePhysics.cs` | 936 |
| `LinearVelocityDeltaA` | `ContactConstraint` | `Vector3[] LinearVelocityDeltaA = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 356 |
| `LinearVelocityDeltaB` | `ContactConstraint` | `Vector3[] LinearVelocityDeltaB = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 357 |
| `LoadAndApply` | `PhysicsSerializer` | `DeserializationResult LoadAndApply(string path, IPhysicsSerializableWorld world)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 894 |
| `LoadFromFile` | `CharacterInputRecorder` | `void LoadFromFile(string path)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2433 |
| `LoadFromFile` | `PhysicsSerializer` | `(PhysicsSceneData? scene, DeserializationResult result) LoadFromFile(string path)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 875 |
| `LoadState` | `RagdollSerializationExtensions` | `static void LoadState(this RagdollPhysicsSystem ragdoll, in RagdollSnapshot snap)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 2082 |
| `Local` | `OriginShiftCoordinator` | `Vector3 Local(Vector3 worldPos)` | `YamaEngine/Physics/Innovations/OriginShiftCoordinator.cs` | 36 |
| `LocalAABB` | `ConvexMeshShape` | `AABBShape LocalAABB` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2241 |
| `LocalAnchor` | `RaycastSuspension` | `Vector3 LocalAnchor = Vector3.Zero` | `YamaEngine/Physics/VehiclePhysics.cs` | 164 |
| `LocalAnchorA` | `ConeTwistConstraint` | `PhysicsVector3 LocalAnchorA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 925 |
| `LocalAnchorA` | `Dof6SpringConstraint` | `PhysicsVector3 LocalAnchorA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1114 |
| `LocalAnchorA` | `PhysicsJoint` | `PhysicsVector3 LocalAnchorA` | `YamaEngine/Physics/ConstraintSystem.cs` | 74 |
| `LocalAnchorA` | `PointConstraint` | `PhysicsVector3 LocalAnchorA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 608 |
| `LocalAnchorA` | `PulleyConstraint` | `PhysicsVector3 LocalAnchorA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1286 |
| `LocalAnchorA` | `RagdollJoint` | `Vector3 LocalAnchorA` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 413 |
| `LocalAnchorA` | `SolverDistanceConstraint` | `PhysicsVector3 LocalAnchorA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1030 |
| `LocalAnchorA` | `SolverHingeConstraint` | `PhysicsVector3 LocalAnchorA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 682 |
| `LocalAnchorA` | `SolverSliderConstraint` | `PhysicsVector3 LocalAnchorA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 811 |
| `LocalAnchorB` | `ConeTwistConstraint` | `PhysicsVector3 LocalAnchorB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 926 |
| `LocalAnchorB` | `Dof6SpringConstraint` | `PhysicsVector3 LocalAnchorB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1115 |
| `LocalAnchorB` | `PhysicsJoint` | `PhysicsVector3 LocalAnchorB` | `YamaEngine/Physics/ConstraintSystem.cs` | 77 |
| `LocalAnchorB` | `PointConstraint` | `PhysicsVector3 LocalAnchorB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 609 |
| `LocalAnchorB` | `PulleyConstraint` | `PhysicsVector3 LocalAnchorB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1287 |
| `LocalAnchorB` | `RagdollJoint` | `Vector3 LocalAnchorB` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 414 |
| `LocalAnchorB` | `SolverDistanceConstraint` | `PhysicsVector3 LocalAnchorB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1031 |
| `LocalAnchorB` | `SolverHingeConstraint` | `PhysicsVector3 LocalAnchorB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 683 |
| `LocalAnchorB` | `SolverSliderConstraint` | `PhysicsVector3 LocalAnchorB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 812 |
| `LocalAttachA` | `BodySpringForce` | `Vector3 LocalAttachA` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 562 |
| `LocalAttachB` | `BodySpringForce` | `Vector3 LocalAttachB` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 563 |
| `LocalAxis` | `SolverSliderConstraint` | `PhysicsVector3 LocalAxis` | `YamaEngine/Physics/CollisionSolverReal.cs` | 813 |
| `LocalAxisA` | `ConeTwistConstraint` | `PhysicsVector3 LocalAxisA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 927 |
| `LocalAxisA` | `GearConstraint` | `PhysicsVector3 LocalAxisA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1240 |
| `LocalAxisA` | `HingeConstraint` | `Vector3 LocalAxisA` | `YamaEngine/Physics/Constraints.cs` | 209 |
| `LocalAxisA` | `HingeJoint` | `PhysicsVector3 LocalAxisA` | `YamaEngine/Physics/ConstraintSystem.cs` | 299 |
| `LocalAxisA` | `SliderConstraint` | `Vector3 LocalAxisA` | `YamaEngine/Physics/Constraints.cs` | 241 |
| `LocalAxisA` | `SliderJoint` | `PhysicsVector3 LocalAxisA` | `YamaEngine/Physics/ConstraintSystem.cs` | 545 |
| `LocalAxisA` | `SolverHingeConstraint` | `PhysicsVector3 LocalAxisA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 684 |
| `LocalAxisB` | `ConeTwistConstraint` | `PhysicsVector3 LocalAxisB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 928 |
| `LocalAxisB` | `GearConstraint` | `PhysicsVector3 LocalAxisB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1241 |
| `LocalAxisB` | `HingeConstraint` | `Vector3 LocalAxisB` | `YamaEngine/Physics/Constraints.cs` | 215 |
| `LocalAxisB` | `HingeJoint` | `PhysicsVector3 LocalAxisB` | `YamaEngine/Physics/ConstraintSystem.cs` | 302 |
| `LocalAxisB` | `SliderConstraint` | `Vector3 LocalAxisB` | `YamaEngine/Physics/Constraints.cs` | 247 |
| `LocalAxisB` | `SliderJoint` | `PhysicsVector3 LocalAxisB` | `YamaEngine/Physics/ConstraintSystem.cs` | 548 |
| `LocalAxisB` | `SolverHingeConstraint` | `PhysicsVector3 LocalAxisB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 685 |
| `LocalCenter` | `BoxShape` | `Vector3 LocalCenter = Vector3.Zero` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1127 |
| `LocalCenter` | `CapsuleShape` | `Vector3 LocalCenter` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1214 |
| `LocalCenter` | `ChildShape` | `Vector3 LocalCenter = Vector3.Zero` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1634 |
| `LocalCenter` | `ConvexHullShape` | `Vector3 LocalCenter = Vector3.Zero` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1406 |
| `LocalCenter` | `HeightfieldShape` | `Vector3 LocalCenter` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1730 |
| `LocalCenter` | `MeshShape` | `Vector3 LocalCenter = Vector3.Zero` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1482 |
| `LocalCenter` | `PlaneShape` | `Vector3 LocalCenter = Vector3.Zero` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1369 |
| `LocalCenter` | `SphereShape` | `Vector3 LocalCenter = Vector3.Zero` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1081 |
| `LocalInertiaTensor` | `RagdollBone` | `Matrix4x4 LocalInertiaTensor = Matrix4x4.Identity` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 161 |
| `LocalOffset` | `PhysicsShapeInfo` | `Vector3 LocalOffset` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2291 |
| `LocalOffset` | `SerializedShape` | `Vector3 LocalOffset` | `YamaEngine/Physics/PhysicsSerialization.cs` | 227 |
| `LocalOffset` | `ShapeInstance` | `Vector3 LocalOffset` | `YamaEngine/Physics/ShapeDatabase.cs` | 867 |
| `LocalPivotA` | `BallConstraint` | `Vector3 LocalPivotA` | `YamaEngine/Physics/Constraints.cs` | 176 |
| `LocalPivotA` | `DistanceConstraint` | `Vector3 LocalPivotA` | `YamaEngine/Physics/Constraints.cs` | 276 |
| `LocalPivotA` | `HingeConstraint` | `Vector3 LocalPivotA` | `YamaEngine/Physics/Constraints.cs` | 206 |
| `LocalPivotA` | `SliderConstraint` | `Vector3 LocalPivotA` | `YamaEngine/Physics/Constraints.cs` | 238 |
| `LocalPivotB` | `BallConstraint` | `Vector3 LocalPivotB` | `YamaEngine/Physics/Constraints.cs` | 179 |
| `LocalPivotB` | `DistanceConstraint` | `Vector3 LocalPivotB` | `YamaEngine/Physics/Constraints.cs` | 279 |
| `LocalPivotB` | `HingeConstraint` | `Vector3 LocalPivotB` | `YamaEngine/Physics/Constraints.cs` | 212 |
| `LocalPivotB` | `SliderConstraint` | `Vector3 LocalPivotB` | `YamaEngine/Physics/Constraints.cs` | 244 |
| `LocalRotation` | `PhysicsShapeInfo` | `Quaternion LocalRotation = Quaternion.Identity` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2292 |
| `LocalRotation` | `SerializedShape` | `Quaternion LocalRotation = Quaternion.Identity` | `YamaEngine/Physics/PhysicsSerialization.cs` | 228 |
| `LocalRotation` | `ShapeInstance` | `Quaternion LocalRotation = Quaternion.Identity` | `YamaEngine/Physics/ShapeDatabase.cs` | 868 |
| `LocalRotationA` | `Dof6SpringConstraint` | `PhysicsQuaternion LocalRotationA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1116 |
| `LocalRotationB` | `Dof6SpringConstraint` | `PhysicsQuaternion LocalRotationB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1117 |
| `LocalShapeAxis` | `RagdollBone` | `Vector3 LocalShapeAxis = Vector3.UnitY;  // 胶囊沿哪个轴` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 167 |
| `LocalShapeOffset` | `RagdollBone` | `Vector3 LocalShapeOffset = Vector3.Zero` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 164 |
| `LogWarning` | `PhysicsDebugger` | `void LogWarning(string message, Vector3? position = null)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1042 |
| `LongitudinalForce` | `WheelComponent` | `Vector3 LongitudinalForce` | `YamaEngine/Physics/VehiclePhysics.cs` | 291 |
| `LongitudinalFrictionMultiplier` | `PacejkaTireModel` | `float LongitudinalFrictionMultiplier` | `YamaEngine/Physics/VehiclePhysics.cs` | 88 |
| `LookAt` | `ThirdPersonFollowCamera` | `Vector3 LookAt` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2459 |
| `LowCcd` | `LODConfig` | `bool LowCcd = false` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 961 |
| `LowDistance` | `LODConfig` | `float LowDistance = 60f` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 940 |
| `LowIterations` | `LODConfig` | `int LowIterations = 3` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 949 |
| `LowSpeedTimer` | `ChunkState` | `float LowSpeedTimer` | `YamaEngine/Physics/DestructibleSystem.cs` | 570 |
| `LowSubsteps` | `LODConfig` | `int LowSubsteps = 1` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 955 |
| `LowerLimit` | `UnityHingeJoint` | `float LowerLimit` | `YamaEngine/Physics/UnityJointSystem.cs` | 199 |
| `M03` | `PhysicsMatrix4x4` | `float M00, M01, M02, M03` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 594 |
| `M13` | `PhysicsMatrix4x4` | `float M10, M11, M12, M13` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 595 |
| `M23` | `PhysicsMatrix4x4` | `float M20, M21, M22, M23` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 596 |
| `M33` | `PhysicsMatrix4x4` | `float M30, M31, M32, M33` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 597 |
| `MagneticBody` | `MagneticBody` | `MagneticBody()` | `YamaEngine/Physics/MagnetismSystem.cs` | 209 |
| `MagneticFieldLineGenerator` | `MagneticFieldLineGenerator` | `MagneticFieldLineGenerator(MagnetismSystem system)` | `YamaEngine/Physics/MagnetismSystem.cs` | 771 |
| `Manager` | `PhysicsFieldSystem` | `PhysicsFieldManager Manager` | `YamaEngine/Physics/PhysicsField.cs` | 1153 |
| `Manager` | `PhysicsFieldUpdateSystem` | `PhysicsFieldManager? Manager` | `YamaEngine/Physics/PhysicsField.cs` | 1097 |
| `Margin` | `UpdateAabbJob` | `float Margin` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 429 |
| `Mask` | `CollisionFilter` | `int Mask` | `YamaEngine/Physics/BroadphaseReal.cs` | 945 |
| `Mass` | `BodyDebugData` | `float Mass` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2203 |
| `Mass` | `BodyDesc` | `float Mass` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1198 |
| `Mass` | `BodySlot` | `float Mass` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 134 |
| `Mass` | `BuoyantBody` | `float Mass` | `YamaEngine/Physics/BuoyancySystem.cs` | 361 |
| `Mass` | `CharacterConfig` | `float Mass` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 170 |
| `Mass` | `CharacterSettings` | `float Mass = 70.0f` | `YamaEngine/Physics/CharacterController.cs` | 77 |
| `Mass` | `ChunkState` | `float Mass` | `YamaEngine/Physics/DestructibleSystem.cs` | 568 |
| `Mass` | `ClothPBDParticle` | `float Mass` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 38 |
| `Mass` | `EnhancedPhysicsBody` | `float Mass = 1f` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 46 |
| `Mass` | `FluidParticle` | `float Mass` | `YamaEngine/Physics/FluidParticleSystem.cs` | 50 |
| `Mass` | `Fragment` | `float Mass` | `YamaEngine/Physics/DestructionSystem.cs` | 39 |
| `Mass` | `MagneticBody` | `float Mass` | `YamaEngine/Physics/MagnetismSystem.cs` | 196 |
| `Mass` | `MassProperties` | `float Mass` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 429 |
| `Mass` | `PBDParticle` | `readonly float Mass` | `YamaEngine/Physics/PBDSolver.cs` | 44 |
| `Mass` | `ParticleEmitterConfig` | `float Mass = 0.001f` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 141 |
| `Mass` | `PhysicsBodyInfo` | `float Mass = 1f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2254 |
| `Mass` | `RagdollBone` | `float Mass = 1f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 157 |
| `Mass` | `RagdollBoneConfig` | `float Mass` | `YamaEngine/Physics/RagdollSystem.cs` | 75 |
| `Mass` | `RigidBody` | `float Mass` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 55 |
| `Mass` | `RigidbodyComponent` | `float Mass` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 127 |
| `Mass` | `RopeNode` | `float Mass` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 30 |
| `Mass` | `SPHFluidParticle` | `float Mass` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 57 |
| `Mass` | `SelectedBodyInfo` | `float Mass` | `YamaEngine/Physics/PhysicsDebugger.cs` | 341 |
| `Mass` | `SerializedBody` | `float Mass = 1f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 284 |
| `Mass` | `ShipConfig` | `float Mass` | `YamaEngine/Physics/BuoyancySystem.cs` | 1028 |
| `Mass` | `SoftBodyParticle` | `float Mass` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 20 |
| `Mass` | `SoftParticle` | `float Mass` | `YamaEngine/Physics/SoftBodySystem.cs` | 34 |
| `Mass` | `UnityCharacterSettings` | `float Mass = 70f` | `YamaEngine/Physics/UnityCharacterController.cs` | 72 |
| `Mass` | `WheelComponent` | `float Mass` | `YamaEngine/Physics/VehiclePhysics.cs` | 261 |
| `Mass` | `WheeledVehicleComponent` | `float Mass = 1200f` | `YamaEngine/Physics/VehiclePhysics.cs` | 920 |
| `Mass` | `WindAffectedBody` | `float Mass` | `YamaEngine/Physics/WindFieldSystem.cs` | 290 |
| `MassColorMax` | `DebugDrawConfig` | `float MassColorMax = 100f;          // 质量着色的最大值` | `YamaEngine/Physics/PhysicsDebugger.cs` | 295 |
| `MassScale` | `RagdollConfig` | `float MassScale = 1f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 508 |
| `MassVariance` | `ParticleEmitterConfig` | `float MassVariance = 0.0001f` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 142 |
| `Masses` | `ParticleData` | `float[] Masses` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 199 |
| `Material` | `ColliderComponent` | `PhysicsMaterial? Material` | `YamaEngine/Physics/UnityColliderSystem.cs` | 71 |
| `Material` | `EnhancedPhysicsBody` | `PhysicsMaterialEnhanced? Material` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 51 |
| `Material` | `RaycastHitEx` | `PhysicsMaterial? Material` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 53 |
| `MaterialA` | `CollisionEvent` | `PhysicsMaterial? MaterialA` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 82 |
| `MaterialB` | `CollisionEvent` | `PhysicsMaterial? MaterialB` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 85 |
| `MaterialCount` | `SerializationResult` | `int MaterialCount` | `YamaEngine/Physics/PhysicsSerialization.cs` | 124 |
| `MaterialId` | `PhysicsBodyInfo` | `int MaterialId = -1` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2257 |
| `MaterialId` | `SerializedBody` | `int MaterialId = -1` | `YamaEngine/Physics/PhysicsSerialization.cs` | 291 |
| `MaterialIndices` | `PhysicsHeightfieldInfo` | `byte[]? MaterialIndices` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2312 |
| `MaterialIndices` | `SerializedHeightfield` | `byte[] MaterialIndices` | `YamaEngine/Physics/PhysicsSerialization.cs` | 248 |
| `MaterialNames` | `PhysicsMaterialTable` | `IEnumerable<string> MaterialNames` | `YamaEngine/Physics/PhysicsMaterial.cs` | 544 |
| `MaterialsLoaded` | `DeserializationResult` | `int MaterialsLoaded` | `YamaEngine/Physics/PhysicsSerialization.cs` | 157 |
| `Max` | `AABB` | `Vector3 Max` | `YamaEngine/Physics/BroadphaseSystem.cs` | 52 |
| `Max` | `AABBShape` | `PhysicsVector3 Max` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1484 |
| `Max` | `BVHNode` | `Vector3 Max` | `YamaEngine/Physics/CollisionBaker.cs` | 337 |
| `Max` | `BroadphaseSystem` | `float Max` | `YamaEngine/Physics/BroadphaseSystem.cs` | 872 |
| `Max` | `FieldBVHNode` | `Vector3 Max` | `YamaEngine/Physics/ForceFieldSystem.cs` | 393 |
| `Max` | `PhysicsVector3` | `static PhysicsVector3 Max(PhysicsVector3 a, PhysicsVector3 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 176 |
| `Max` | `SAPInterval` | `float Max` | `YamaEngine/Physics/BroadphaseReal.cs` | 548 |
| `MaxActiveParticles` | `ParticlePhysicsSystem` | `int MaxActiveParticles` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 538 |
| `MaxActiveRagdolls` | `RagdollManager` | `int MaxActiveRagdolls` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1817 |
| `MaxAirSpeed` | `CharacterConfig` | `float MaxAirSpeed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 110 |
| `MaxAngle` | `HingeJoint` | `float MaxAngle` | `YamaEngine/Physics/ConstraintSystem.cs` | 308 |
| `MaxAngle` | `SolverHingeConstraint` | `float MaxAngle` | `YamaEngine/Physics/CollisionSolverReal.cs` | 687 |
| `MaxAngularVelocity` | `NativeBodyCreationSettings` | `float MaxAngularVelocity` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 121 |
| `MaxBodies` | `NativePhysicsSettings` | `int MaxBodies` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 88 |
| `MaxBodies` | `PerformanceWarningConfig` | `int MaxBodies = 20000` | `YamaEngine/Physics/PhysicsProfiler.cs` | 618 |
| `MaxBodies` | `PhysicsSceneConfig` | `int MaxBodies` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 40 |
| `MaxBodies` | `PhysicsWorldConfig` | `int MaxBodies` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 61 |
| `MaxBodies` | `PhysicsWorldSettings` | `int MaxBodies = 4096` | `YamaEngine/Physics/PhysicsWorld.cs` | 32 |
| `MaxBodies` | `SerializationOptions` | `int MaxBodies = 1000000` | `YamaEngine/Physics/PhysicsSerialization.cs` | 93 |
| `MaxBodyPairs` | `NativePhysicsSettings` | `int MaxBodyPairs` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 89 |
| `MaxBodyPairs` | `PhysicsWorldSettings` | `int MaxBodyPairs = 65536` | `YamaEngine/Physics/PhysicsWorld.cs` | 33 |
| `MaxBrakeTorque` | `BrakeSystem` | `float MaxBrakeTorque = 2500f` | `YamaEngine/Physics/VehiclePhysics.cs` | 689 |
| `MaxCCDBodiesPerFrame` | `CCDConfig` | `int MaxCCDBodiesPerFrame` | `YamaEngine/Physics/CCDSystem.cs` | 39 |
| `MaxCCDSteps` | `CCDConfig` | `int MaxCCDSteps` | `YamaEngine/Physics/CCDSystem.cs` | 36 |
| `MaxChunksPerOwner` | `DestructibleSystem` | `int MaxChunksPerOwner = 64` | `YamaEngine/Physics/DestructibleSystem.cs` | 528 |
| `MaxCollisionShapes` | `CollisionCookingOptions` | `int MaxCollisionShapes = 4` | `YamaEngine/Physics/CollisionBaker.cs` | 47 |
| `MaxConstraints` | `SerializationOptions` | `int MaxConstraints = 100000` | `YamaEngine/Physics/PhysicsSerialization.cs` | 99 |
| `MaxContactConstraints` | `NativePhysicsSettings` | `int MaxContactConstraints` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 90 |
| `MaxContactConstraints` | `PhysicsWorldSettings` | `int MaxContactConstraints = 8192` | `YamaEngine/Physics/PhysicsWorld.cs` | 34 |
| `MaxContacts` | `PerformanceWarningConfig` | `int MaxContacts = 50000` | `YamaEngine/Physics/PhysicsProfiler.cs` | 619 |
| `MaxConvexHullVertices` | `CollisionCookingOptions` | `int MaxConvexHullVertices = 256` | `YamaEngine/Physics/CollisionBaker.cs` | 53 |
| `MaxCrouchSpeed` | `CharacterConfig` | `float MaxCrouchSpeed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 107 |
| `MaxDestructibleDepth` | `DestructibleMaterial` | `int MaxDestructibleDepth = 2` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 589 |
| `MaxDistance` | `ConstraintConfig` | `float MinAngle, MaxAngle, MinDistance, MaxDistance` | `YamaEngine/Physics/PhysicsSystem.cs` | 36 |
| `MaxDistance` | `DistanceConstraint` | `float MaxDistance` | `YamaEngine/Physics/Constraints.cs` | 285 |
| `MaxDistance` | `DistanceJoint` | `float MaxDistance` | `YamaEngine/Physics/ConstraintSystem.cs` | 184 |
| `MaxDistance` | `RaycastDebugData` | `float MaxDistance` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2275 |
| `MaxDistance` | `SolverDistanceConstraint` | `float MaxDistance = float.MaxValue` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1034 |
| `MaxDistance` | `SolverSliderConstraint` | `float MaxDistance` | `YamaEngine/Physics/CollisionSolverReal.cs` | 815 |
| `MaxDistance` | `UnitySpringJoint` | `float MaxDistance` | `YamaEngine/Physics/UnityJointSystem.cs` | 295 |
| `MaxFallSpeed` | `CharacterConfig` | `float MaxFallSpeed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 212 |
| `MaxFallSpeed` | `CharacterControllerConfig` | `float MaxFallSpeed` | `YamaEngine/Physics/CharacterControllerReal.cs` | 66 |
| `MaxFileSize` | `SerializationOptions` | `long MaxFileSize = 1024 * 1024 * 1024; // 1GB` | `YamaEngine/Physics/PhysicsSerialization.cs` | 102 |
| `MaxForce` | `JointDrive` | `float MaxForce` | `YamaEngine/Physics/UnityJointSystem.cs` | 48 |
| `MaxForce` | `PulleyConstraint` | `float MaxForce = float.MaxValue` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1289 |
| `MaxFrameTime` | `PerformanceTarget` | `double MaxFrameTime = 33.33;        // 最低30FPS` | `YamaEngine/Physics/PhysicsProfiler.cs` | 906 |
| `MaxGlobalIterations` | `JacobianSolver` | `int MaxGlobalIterations` | `YamaEngine/Physics/ConstraintSystem.cs` | 1178 |
| `MaxHeight` | `GlobalWindConfig` | `float MaxHeight` | `YamaEngine/Physics/WindFieldSystem.cs` | 329 |
| `MaxHeight` | `PhysicsHeightfieldInfo` | `float MaxHeight` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2314 |
| `MaxHeight` | `SerializedHeightfield` | `float MaxHeight` | `YamaEngine/Physics/PhysicsSerialization.cs` | 250 |
| `MaxHeight` | `WindField` | `float MaxHeight = 0f` | `YamaEngine/Physics/ForceFieldSystem.cs` | 625 |
| `MaxInflightBodyPairs` | `NativePhysicsSettings` | `float MaxInflightBodyPairs` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 100 |
| `MaxIterations` | `CcdConfig` | `int MaxIterations = 16` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 64 |
| `MaxIterationsPerJoint` | `JacobianSolver` | `int MaxIterationsPerJoint` | `YamaEngine/Physics/ConstraintSystem.cs` | 1175 |
| `MaxJobTimeMs` | `JobStats` | `double MaxJobTimeMs` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 71 |
| `MaxJumpCount` | `CharacterConfig` | `int MaxJumpCount` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 125 |
| `MaxLifetime` | `ParticleSystemConfig` | `float MaxLifetime` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 96 |
| `MaxLifetimes` | `ParticleData` | `float[] MaxLifetimes` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 202 |
| `MaxLimit` | `ConstraintDebugData` | `float MaxLimit` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2254 |
| `MaxLimit` | `ConstraintDesc` | `float MaxLimit` | `YamaEngine/Physics/ConstraintSolver.cs` | 639 |
| `MaxLimit` | `PhysicsConstraintInfo` | `float MaxLimit = float.MaxValue` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2342 |
| `MaxLimit` | `SerializedConstraint` | `float MaxLimit = float.MaxValue` | `YamaEngine/Physics/PhysicsSerialization.cs` | 324 |
| `MaxLimit` | `SliderConstraint` | `float MaxLimit` | `YamaEngine/Physics/Constraints.cs` | 253 |
| `MaxLinearVelocity` | `NativeBodyCreationSettings` | `float MaxLinearVelocity` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 120 |
| `MaxMotorForce` | `SolverSliderConstraint` | `float MaxMotorForce` | `YamaEngine/Physics/CollisionSolverReal.cs` | 818 |
| `MaxMotorTorque` | `SolverHingeConstraint` | `float MaxMotorTorque` | `YamaEngine/Physics/CollisionSolverReal.cs` | 690 |
| `MaxMs` | `HotspotInfo` | `double MaxMs` | `YamaEngine/Physics/PhysicsProfiler.cs` | 893 |
| `MaxPairs` | `PerformanceWarningConfig` | `int MaxPairs = 100000` | `YamaEngine/Physics/PhysicsProfiler.cs` | 620 |
| `MaxParallelIslands` | `PhysicsWorldV2Settings` | `int MaxParallelIslands = 16` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 74 |
| `MaxParticles` | `ParticleSystemConfig` | `int MaxParticles` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 82 |
| `MaxPosition` | `SliderJoint` | `float MaxPosition` | `YamaEngine/Physics/ConstraintSystem.cs` | 554 |
| `MaxPositionCorrection` | `StabilityParams` | `float MaxPositionCorrection` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1357 |
| `MaxPressure` | `SPHFluidStats` | `float MaxPressure` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 69 |
| `MaxPrimitives` | `DebugDrawConfig` | `int MaxPrimitives = 50000` | `YamaEngine/Physics/PhysicsDebugger.cs` | 275 |
| `MaxPropellerRpm` | `ShipConfig` | `float MaxPropellerRpm = 3000f` | `YamaEngine/Physics/BuoyancySystem.cs` | 1039 |
| `MaxRPM` | `EngineModel` | `float MaxRPM = 7000f` | `YamaEngine/Physics/VehiclePhysics.cs` | 410 |
| `MaxRecordedEvents` | `CcdConfig` | `int MaxRecordedEvents = 1000` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 88 |
| `MaxRpm` | `Engine` | `float MaxRpm = 7000f;        // 最大转速` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 71 |
| `MaxRunSpeed` | `CharacterConfig` | `float MaxRunSpeed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 104 |
| `MaxSaves` | `PhysicsAutoSaver` | `int MaxSaves` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2463 |
| `MaxShapes` | `SerializationOptions` | `int MaxShapes = 100000` | `YamaEngine/Physics/PhysicsSerialization.cs` | 96 |
| `MaxSlopeAngle` | `CharacterConfig` | `float MaxSlopeAngle` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 152 |
| `MaxSlopeAngle` | `CharacterControllerConfig` | `float MaxSlopeAngle` | `YamaEngine/Physics/CharacterControllerReal.cs` | 54 |
| `MaxSlopeAngle` | `CharacterSettings` | `float MaxSlopeAngle = 50f * MathF.PI / 180f` | `YamaEngine/Physics/CharacterController.cs` | 53 |
| `MaxSlopeCos` | `CharacterControllerConfig` | `float MaxSlopeCos` | `YamaEngine/Physics/CharacterControllerReal.cs` | 72 |
| `MaxSpeed` | `DebugStatsSnapshot` | `float MaxSpeed` | `YamaEngine/Physics/PhysicsDebugger.cs` | 320 |
| `MaxSpeed` | `SerializedStats` | `float MaxSpeed` | `YamaEngine/Physics/PhysicsSerialization.cs` | 342 |
| `MaxSteerAngle` | `SteeringSystem` | `float MaxSteerAngle = 35f` | `YamaEngine/Physics/VehiclePhysics.cs` | 629 |
| `MaxSubSteps` | `PhysXWorld` | `int MaxSubSteps` | `YamaEngine/Physics/PhysXIntegration.cs` | 188 |
| `MaxSubSteps` | `PhysicsSceneConfig` | `int MaxSubSteps` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 28 |
| `MaxSubSteps` | `PhysicsWorldV2Settings` | `int MaxSubSteps = 8` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 38 |
| `MaxSubsteps` | `AdaptiveSubstepper` | `int MaxSubsteps` | `YamaEngine/Physics/Innovations/AdaptiveSubstepper.cs` | 23 |
| `MaxSubsteps` | `CcdConfig` | `int MaxSubsteps = 8` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 67 |
| `MaxSuspensionCompression` | `Wheel` | `float MaxSuspensionCompression` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 37 |
| `MaxTOIIterations` | `CCDConfig` | `int MaxTOIIterations` | `YamaEngine/Physics/CCDSystem.cs` | 38 |
| `MaxTexts` | `DebugDrawConfig` | `int MaxTexts = 1000` | `YamaEngine/Physics/PhysicsDebugger.cs` | 277 |
| `MaxTimeMs` | `ContinuousCollisionDetector` | `double MaxTimeMs` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 186 |
| `MaxTimeMs` | `ProfileEntry` | `double MaxTimeMs` | `YamaEngine/Physics/PhysicsProfiler.cs` | 66 |
| `MaxTorque` | `GearConstraint` | `float MaxTorque = float.MaxValue` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1243 |
| `MaxTravel` | `RaycastSuspension` | `float MaxTravel = 0.5f` | `YamaEngine/Physics/VehiclePhysics.cs` | 152 |
| `MaxTrianglesPerSubMesh` | `CollisionCookingOptions` | `int MaxTrianglesPerSubMesh = 256` | `YamaEngine/Physics/CollisionBaker.cs` | 56 |
| `MaxUtilization` | `JobSystemMonitor` | `double MaxUtilization` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1760 |
| `MaxValue` | `CounterEntry` | `long MaxValue` | `YamaEngine/Physics/PhysicsProfiler.cs` | 134 |
| `MaxVelocity` | `FluidConfig` | `float MaxVelocity` | `YamaEngine/Physics/FluidParticleSystem.cs` | 192 |
| `MaxVelocityCorrection` | `StabilityParams` | `float MaxVelocityCorrection` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1359 |
| `MaxVelocityRadius` | `VortexField` | `float MaxVelocityRadius` | `YamaEngine/Physics/PhysicsField.cs` | 629 |
| `MaxWalkSpeed` | `CharacterConfig` | `float MaxWalkSpeed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 101 |
| `MediumCcd` | `LODConfig` | `bool MediumCcd = false` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 960 |
| `MediumDistance` | `LODConfig` | `float MediumDistance = 30f` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 939 |
| `MediumIterations` | `LODConfig` | `int MediumIterations = 6` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 948 |
| `MediumSubsteps` | `LODConfig` | `int MediumSubsteps = 2` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 954 |
| `MemoryThresholdMB` | `PerformanceWarningConfig` | `double MemoryThresholdMB = 500.0` | `YamaEngine/Physics/PhysicsProfiler.cs` | 621 |
| `MemoryUsageBytes` | `DebugStatsSnapshot` | `long MemoryUsageBytes` | `YamaEngine/Physics/PhysicsDebugger.cs` | 326 |
| `MemoryUsageBytes` | `FrameStats` | `long MemoryUsageBytes` | `YamaEngine/Physics/PhysicsProfiler.cs` | 124 |
| `Mercury` | `FluidProperties` | `static FluidProperties Mercury` | `YamaEngine/Physics/BuoyancySystem.cs` | 175 |
| `Merge` | `AABB` | `static AABB Merge(in AABB a, in AABB b)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 83 |
| `MergeCoplanarFaces` | `CollisionCookingOptions` | `bool MergeCoplanarFaces = true` | `YamaEngine/Physics/CollisionBaker.cs` | 65 |
| `MergeDistance` | `DestructibleSystem` | `float MergeDistance = 0.4f` | `YamaEngine/Physics/DestructibleSystem.cs` | 525 |
| `Mesh` | `FractureRequest` | `EditableMesh? Mesh` | `YamaEngine/Physics/DestructibleSystem.cs` | 67 |
| `MeshData` | `SimplifiedCollisionGenerator` | `CollisionMeshData MeshData` | `YamaEngine/Physics/CollisionBaker.cs` | 1438 |
| `MeshDispatch` | `CollisionDispatcher` | `static void MeshDispatch(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 984 |
| `MeshIndices` | `ColliderComponent` | `uint[]? MeshIndices` | `YamaEngine/Physics/UnityColliderSystem.cs` | 92 |
| `MeshIndices` | `CollisionShape` | `uint[] MeshIndices = Array.Empty<uint>()` | `YamaEngine/Physics/CollisionBaker.cs` | 106 |
| `MeshIndices` | `PhysicsShapeInfo` | `int[]? MeshIndices` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2288 |
| `MeshIndices` | `SerializedShape` | `int[]? MeshIndices` | `YamaEngine/Physics/PhysicsSerialization.cs` | 224 |
| `MeshShape` | `MeshTriangle` | `MeshShape(Vector3[] vertices, int[] indices)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1496 |
| `MeshVertices` | `ColliderComponent` | `Vector3[]? MeshVertices` | `YamaEngine/Physics/UnityColliderSystem.cs` | 89 |
| `MeshVertices` | `CollisionShape` | `Vector3[] MeshVertices = Array.Empty<Vector3>()` | `YamaEngine/Physics/CollisionBaker.cs` | 105 |
| `MeshVertices` | `PhysicsShapeInfo` | `Vector3[]? MeshVertices` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2287 |
| `MeshVertices` | `SerializedShape` | `Vector3[]? MeshVertices` | `YamaEngine/Physics/PhysicsSerialization.cs` | 223 |
| `Message` | `PerformanceWarning` | `string Message` | `YamaEngine/Physics/PhysicsProfiler.cs` | 603 |
| `Metal` | `PhysicsMaterialEnhanced` | `static PhysicsMaterialEnhanced Metal` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 30 |
| `Method` | `CcdConfig` | `CcdMethod Method = CcdMethod.SphereSweep` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 55 |
| `Method` | `CcdEvent` | `CcdMethod Method` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 156 |
| `Method` | `CcdResult` | `CcdMethod Method` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 126 |
| `Method` | `FractureRequest` | `FractureMethod Method = FractureMethod.Voronoi` | `YamaEngine/Physics/DestructibleSystem.cs` | 70 |
| `Min` | `AABB` | `Vector3 Min` | `YamaEngine/Physics/BroadphaseSystem.cs` | 51 |
| `Min` | `AABBShape` | `PhysicsVector3 Min` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1483 |
| `Min` | `BVHNode` | `Vector3 Min` | `YamaEngine/Physics/CollisionBaker.cs` | 334 |
| `Min` | `BroadphaseSystem` | `float Min` | `YamaEngine/Physics/BroadphaseSystem.cs` | 871 |
| `Min` | `FieldBVHNode` | `Vector3 Min` | `YamaEngine/Physics/ForceFieldSystem.cs` | 391 |
| `Min` | `PhysicsVector3` | `static PhysicsVector3 Min(PhysicsVector3 a, PhysicsVector3 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 172 |
| `Min` | `SAPInterval` | `float Min` | `YamaEngine/Physics/BroadphaseReal.cs` | 547 |
| `MinAngle` | `HingeJoint` | `float MinAngle` | `YamaEngine/Physics/ConstraintSystem.cs` | 305 |
| `MinAngle` | `SolverHingeConstraint` | `float MinAngle` | `YamaEngine/Physics/CollisionSolverReal.cs` | 686 |
| `MinBodyExtent` | `AdaptiveSubstepper` | `float MinBodyExtent` | `YamaEngine/Physics/Innovations/AdaptiveSubstepper.cs` | 25 |
| `MinCompatible` | `PhysicsSerializationVersion` | `const int MinCompatible = 1` | `YamaEngine/Physics/PhysicsSerialization.cs` | 44 |
| `MinContactImpulse` | `DebugDrawConfig` | `float MinContactImpulse = 0f` | `YamaEngine/Physics/PhysicsDebugger.cs` | 279 |
| `MinDistance` | `DistanceConstraint` | `float MinDistance` | `YamaEngine/Physics/Constraints.cs` | 282 |
| `MinDistance` | `DistanceJoint` | `float MinDistance` | `YamaEngine/Physics/ConstraintSystem.cs` | 181 |
| `MinDistance` | `SolverDistanceConstraint` | `float MinDistance = 0` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1033 |
| `MinDistance` | `SolverSliderConstraint` | `float MinDistance` | `YamaEngine/Physics/CollisionSolverReal.cs` | 814 |
| `MinDistance` | `UnitySpringJoint` | `float MinDistance` | `YamaEngine/Physics/UnityJointSystem.cs` | 292 |
| `MinForce` | `DebugDrawConfig` | `float MinForce = 0.1f` | `YamaEngine/Physics/PhysicsDebugger.cs` | 283 |
| `MinHeight` | `GlobalWindConfig` | `float MinHeight` | `YamaEngine/Physics/WindFieldSystem.cs` | 328 |
| `MinHeight` | `PhysicsHeightfieldInfo` | `float MinHeight` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2313 |
| `MinHeight` | `SerializedHeightfield` | `float MinHeight` | `YamaEngine/Physics/PhysicsSerialization.cs` | 249 |
| `MinHeight` | `WindField` | `float MinHeight = 0f` | `YamaEngine/Physics/ForceFieldSystem.cs` | 628 |
| `MinLimit` | `ConstraintDebugData` | `float MinLimit` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2253 |
| `MinLimit` | `ConstraintDesc` | `float MinLimit` | `YamaEngine/Physics/ConstraintSolver.cs` | 638 |
| `MinLimit` | `PhysicsConstraintInfo` | `float MinLimit = float.MinValue` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2341 |
| `MinLimit` | `SerializedConstraint` | `float MinLimit = float.MinValue` | `YamaEngine/Physics/PhysicsSerialization.cs` | 323 |
| `MinLimit` | `SliderConstraint` | `float MinLimit` | `YamaEngine/Physics/Constraints.cs` | 250 |
| `MinMassForChunk` | `DestructibleSystem` | `float MinMassForChunk = 0.05f` | `YamaEngine/Physics/DestructibleSystem.cs` | 534 |
| `MinMoveDistance` | `CharacterControllerConfig` | `float MinMoveDistance` | `YamaEngine/Physics/CharacterControllerReal.cs` | 60 |
| `MinPosition` | `SliderJoint` | `float MinPosition` | `YamaEngine/Physics/ConstraintSystem.cs` | 551 |
| `MinPressure` | `SPHFluidStats` | `float MinPressure` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 70 |
| `MinSubstepTime` | `CcdConfig` | `float MinSubstepTime = 1f / 240f` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 70 |
| `MinSubsteps` | `AdaptiveSubstepper` | `int MinSubsteps` | `YamaEngine/Physics/Innovations/AdaptiveSubstepper.cs` | 21 |
| `MinTimeMs` | `ProfileEntry` | `double MinTimeMs = double.MaxValue` | `YamaEngine/Physics/PhysicsProfiler.cs` | 67 |
| `MinValue` | `CounterEntry` | `long MinValue = long.MaxValue` | `YamaEngine/Physics/PhysicsProfiler.cs` | 133 |
| `MinVelocity` | `DebugDrawConfig` | `float MinVelocity = 0.1f` | `YamaEngine/Physics/PhysicsDebugger.cs` | 281 |
| `MistCount` | `EnhancedFluidStats` | `int MistCount` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 804 |
| `Mobile` | `PerformanceTarget` | `static PerformanceTarget Mobile` | `YamaEngine/Physics/PhysicsProfiler.cs` | 926 |
| `Mode` | `CharacterControllerSystem` | `MovementMode Mode` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 522 |
| `Mode` | `CharacterDebugInfo` | `MovementMode Mode` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2043 |
| `Mode` | `CharacterOutput` | `MovementMode Mode` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 414 |
| `Mode` | `CharacterStateSnapshotNetwork` | `MovementMode Mode` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2312 |
| `Mode` | `ForceField` | `ForceFieldMode Mode` | `YamaEngine/Physics/PhysicsField.cs` | 306 |
| `Mode` | `JointDrive` | `JointDriveMode Mode` | `YamaEngine/Physics/UnityJointSystem.cs` | 39 |
| `Mode` | `Transmission` | `GearboxMode Mode = GearboxMode.Automatic` | `YamaEngine/Physics/VehiclePhysics.cs` | 490 |
| `MotionType` | `BodyDesc` | `BodyMotionType MotionType` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1193 |
| `MotionType` | `BodySlot` | `BodyMotionType MotionType` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 126 |
| `Motor` | `UnityHingeJoint` | `JointDrive Motor` | `YamaEngine/Physics/UnityJointSystem.cs` | 208 |
| `MotorEnabled` | `SolverHingeConstraint` | `bool MotorEnabled` | `YamaEngine/Physics/CollisionSolverReal.cs` | 691 |
| `MotorEnabled` | `SolverSliderConstraint` | `bool MotorEnabled` | `YamaEngine/Physics/CollisionSolverReal.cs` | 819 |
| `MotorForce` | `SliderJoint` | `float MotorForce` | `YamaEngine/Physics/ConstraintSystem.cs` | 557 |
| `MotorMaxForce` | `ConstraintConfig` | `bool EnableLimit, EnableMotor; public float MotorTarget, MotorMaxForce` | `YamaEngine/Physics/PhysicsSystem.cs` | 38 |
| `MotorMaxTorque` | `HingeJoint` | `float MotorMaxTorque` | `YamaEngine/Physics/ConstraintSystem.cs` | 314 |
| `MotorSpeed` | `HingeJoint` | `float MotorSpeed` | `YamaEngine/Physics/ConstraintSystem.cs` | 311 |
| `MotorSpeed` | `SliderJoint` | `float MotorSpeed` | `YamaEngine/Physics/ConstraintSystem.cs` | 560 |
| `MotorSpeed` | `SolverHingeConstraint` | `float MotorSpeed` | `YamaEngine/Physics/CollisionSolverReal.cs` | 689 |
| `MotorSpeed` | `SolverSliderConstraint` | `float MotorSpeed` | `YamaEngine/Physics/CollisionSolverReal.cs` | 817 |
| `Movable` | `ClothParticle` | `bool Movable` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 74 |
| `Move` | `CharacterController` | `void Move(Vector3 worldDirection, bool sprint = false)` | `YamaEngine/Physics/CharacterController.cs` | 253 |
| `Move` | `CharacterControllerReal` | `CharacterMoveResult Move(PhysicsVector3 motion)` | `YamaEngine/Physics/CharacterControllerReal.cs` | 185 |
| `Move` | `UnityCharacterController` | `void Move(Vector3 direction, bool run, float dt, Vector3 gravity)` | `YamaEngine/Physics/UnityCharacterController.cs` | 210 |
| `MoveDirection` | `CharacterDebugInfo` | `Vector3 MoveDirection` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2051 |
| `MoveDirection` | `CharacterInput` | `Vector2 MoveDirection` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 360 |
| `MoveNext` | `Enumerator` | `bool MoveNext()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 503 |
| `MovePosition` | `RigidbodyComponent` | `void MovePosition(Vector3 position)` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 392 |
| `Mud` | `FluidProperties` | `static FluidProperties Mud` | `YamaEngine/Physics/BuoyancySystem.cs` | 137 |
| `Multiply` | `PhysicsMatrix3x3` | `PhysicsVector3 Multiply(PhysicsVector3 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 507 |
| `Multiply` | `PhysicsMatrix3x3` | `PhysicsMatrix3x3 Multiply(PhysicsMatrix3x3 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 522 |
| `Multiply` | `PhysicsMatrix4x4` | `PhysicsMatrix4x4 Multiply(PhysicsMatrix4x4 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 633 |
| `MultiplyDirection` | `PhysicsMatrix4x4` | `PhysicsVector3 MultiplyDirection(PhysicsVector3 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 624 |
| `MultiplyPoint` | `PhysicsMatrix4x4` | `PhysicsVector3 MultiplyPoint(PhysicsVector3 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 614 |
| `Name` | `BroadphaseJob` | `string Name` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 231 |
| `Name` | `ClothAsset` | `string Name = ""` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 137 |
| `Name` | `ClothSystem` | `string Name` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 806 |
| `Name` | `CollisionPair` | `string Name` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 283 |
| `Name` | `ContactConstraint` | `string Name` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 361 |
| `Name` | `CounterEntry` | `string Name` | `YamaEngine/Physics/PhysicsProfiler.cs` | 131 |
| `Name` | `DestructibleAsset` | `string Name = ""` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 640 |
| `Name` | `DestructibleMaterial` | `string Name = ""` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 581 |
| `Name` | `DestructibleSystem` | `string Name` | `YamaEngine/Physics/DestructibleSystem.cs` | 494 |
| `Name` | `EnhancedPhysicsBody` | `string Name = ""` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 37 |
| `Name` | `FlyingVehicleExtension` | `string Name` | `YamaEngine/Physics/VehiclePhysics.cs` | 857 |
| `Name` | `ForceFieldSystem` | `string Name` | `YamaEngine/Physics/ForceFieldSystem.cs` | 707 |
| `Name` | `HotspotInfo` | `string Name` | `YamaEngine/Physics/PhysicsProfiler.cs` | 889 |
| `Name` | `IntegrateIslandJob` | `string Name` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 165 |
| `Name` | `IntegratePositionJob` | `string Name` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 511 |
| `Name` | `IntegrateVelocityJob` | `string Name` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 475 |
| `Name` | `JoltNativeLib` | `const string Name = "YamaJolt"` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 40 |
| `Name` | `MagneticSource` | `string Name = ""` | `YamaEngine/Physics/MagnetismSystem.cs` | 58 |
| `Name` | `MotorcycleExtension` | `string Name` | `YamaEngine/Physics/VehiclePhysics.cs` | 805 |
| `Name` | `ParallelForJob` | `readonly string Name` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 129 |
| `Name` | `ParticleEmitter` | `string Name = ""` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 289 |
| `Name` | `ParticleGroup` | `string Name = ""` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1330 |
| `Name` | `PhysicsBodyInfo` | `string? Name` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2245 |
| `Name` | `PhysicsConstraintInfo` | `string? Name` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2333 |
| `Name` | `PhysicsFieldUpdateSystem` | `string Name` | `YamaEngine/Physics/PhysicsField.cs` | 1100 |
| `Name` | `PhysicsMaterial` | `string Name` | `YamaEngine/Physics/PhysicsMaterial.cs` | 84 |
| `Name` | `PhysicsMaterialEnhanced` | `string Name` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 19 |
| `Name` | `PhysicsMaterialInfo` | `string? Name` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2321 |
| `Name` | `PhysicsShapeInfo` | `string? Name` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2275 |
| `Name` | `ProfileEntry` | `string Name` | `YamaEngine/Physics/PhysicsProfiler.cs` | 63 |
| `Name` | `RagdollBone` | `string Name = ""` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 108 |
| `Name` | `SerializedBody` | `string Name = string.Empty` | `YamaEngine/Physics/PhysicsSerialization.cs` | 269 |
| `Name` | `SerializedConstraint` | `string Name = string.Empty` | `YamaEngine/Physics/PhysicsSerialization.cs` | 315 |
| `Name` | `SerializedMaterial` | `string Name = string.Empty` | `YamaEngine/Physics/PhysicsSerialization.cs` | 257 |
| `Name` | `SerializedShape` | `string Name = string.Empty` | `YamaEngine/Physics/PhysicsSerialization.cs` | 211 |
| `Name` | `ShapeExportData` | `string? Name` | `YamaEngine/Physics/ShapeDatabase.cs` | 728 |
| `Name` | `SimpleActionJob` | `string Name` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1733 |
| `Name` | `SleepCheckJob` | `string Name` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 559 |
| `Name` | `TankExtension` | `string Name` | `YamaEngine/Physics/VehiclePhysics.cs` | 834 |
| `Name` | `UpdateAabbJob` | `string Name` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 431 |
| `Name` | `VehicleSimulationSystem` | `string Name` | `YamaEngine/Physics/VehiclePhysics.cs` | 1143 |
| `Name` | `WaterBody` | `string Name = ""` | `YamaEngine/Physics/BuoyancySystem.cs` | 213 |
| `Name` | `WindZone` | `string Name = ""` | `YamaEngine/Physics/WindFieldSystem.cs` | 73 |
| `NamedCount` | `ShapeDatabase` | `int NamedCount` | `YamaEngine/Physics/ShapeDatabase.cs` | 52 |
| `NarrowphaseJob` | `CollisionPair` | `NarrowphaseJob()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 286 |
| `NarrowphaseMs` | `FrameStats` | `double NarrowphaseMs` | `YamaEngine/Physics/PhysicsProfiler.cs` | 114 |
| `NarrowphasePairCount` | `DebugStatsSnapshot` | `int NarrowphasePairCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 316 |
| `NarrowphaseScope` | `PhysicsProfilerExtensions` | `static ProfileScope NarrowphaseScope(this PhysicsProfiler p)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 769 |
| `NarrowphaseThreshold` | `PerformanceWarningConfig` | `double NarrowphaseThreshold = 8.0` | `YamaEngine/Physics/PhysicsProfiler.cs` | 615 |
| `NarrowphaseTimeMs` | `DebugStatsSnapshot` | `float NarrowphaseTimeMs` | `YamaEngine/Physics/PhysicsDebugger.cs` | 323 |
| `NarrowphaseTimeMs` | `PipelineStats` | `double NarrowphaseTimeMs` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1357 |
| `NativeHandle` | `PhysicsWorld` | `PhysicsSystemHandle NativeHandle` | `YamaEngine/Physics/PhysicsWorld.cs` | 69 |
| `NativeHandle` | `PhysicsWorldReal` | `YamaEngine.Physics.PhysicsSystemHandle NativeHandle` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 162 |
| `NativeId` | `Constraint` | `uint NativeId` | `YamaEngine/Physics/Constraints.cs` | 60 |
| `NativeId` | `UnityJoint` | `uint NativeId` | `YamaEngine/Physics/UnityJointSystem.cs` | 86 |
| `NativeQuat` | `NativeQuat` | `NativeQuat(float x, float y, float z, float w)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 75 |
| `NativeQuat` | `NativeQuat` | `static implicit operator NativeQuat(Quaternion q)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 77 |
| `NativeVec3` | `NativeVec3` | `NativeVec3(float x, float y, float z)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 56 |
| `NativeVec3` | `NativeVec3` | `static implicit operator NativeVec3(Vector3 v)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 58 |
| `NeighborCount` | `FluidParticle` | `int NeighborCount` | `YamaEngine/Physics/FluidParticleSystem.cs` | 59 |
| `NewInternal` | `BroadphaseSystem` | `static TreeNode NewInternal()` | `YamaEngine/Physics/BroadphaseSystem.cs` | 460 |
| `NewLeaf` | `BroadphaseSystem` | `static TreeNode NewLeaf(int bodyId, AABB box)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 447 |
| `Nickel` | `MagneticMaterials` | `static MagneticBody Nickel` | `YamaEngine/Physics/MagnetismSystem.cs` | 904 |
| `NoCollision` | `CcdResult` | `static CcdResult NoCollision` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 138 |
| `NodeA` | `RopeSegment` | `int NodeA` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 40 |
| `NodeB` | `RopeSegment` | `int NodeB` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 41 |
| `NodeCount` | `JobGraph` | `int NodeCount` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1217 |
| `NodeCount` | `RopeSimulationSystem` | `int NodeCount` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 69 |
| `NoiseEvolutionSpeed` | `ForceField` | `float NoiseEvolutionSpeed` | `YamaEngine/Physics/PhysicsField.cs` | 329 |
| `NoiseField` | `NoiseField` | `NoiseField()` | `YamaEngine/Physics/PhysicsField.cs` | 691 |
| `NoiseFrequency` | `ForceField` | `float NoiseFrequency` | `YamaEngine/Physics/PhysicsField.cs` | 326 |
| `NoiseTime` | `ForceFieldComponent` | `float NoiseTime` | `YamaEngine/Physics/ForceFieldSystem.cs` | 354 |
| `None` | `TuningAdvice` | `static TuningAdvice None` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1586 |
| `Normal` | `CCDHit` | `PhysicsVector3 Normal` | `YamaEngine/Physics/CCDSystem.cs` | 61 |
| `Normal` | `CharacterCollisionInfo` | `Vector3 Normal` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 282 |
| `Normal` | `CharacterEvent` | `Vector3 Normal` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1994 |
| `Normal` | `CollisionEvent` | `Vector3 Normal` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 58 |
| `Normal` | `ContactConstraintEnhanced` | `Vector3 ContactPoint, Normal` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 82 |
| `Normal` | `ContactManifold` | `PhysicsVector3 Normal` | `YamaEngine/Physics/CollisionSolverReal.cs` | 128 |
| `Normal` | `ContactPoint` | `PhysicsVector3 Normal` | `YamaEngine/Physics/CollisionSolverReal.cs` | 35 |
| `Normal` | `ContactSolver` | `Vector3 Normal` | `YamaEngine/Physics/ContactSolver.cs` | 42 |
| `Normal` | `EPAContactInfo` | `PhysicsVector3 Normal` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1310 |
| `Normal` | `EPAEdge` | `PhysicsVector3 Normal` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1211 |
| `Normal` | `EPATriangle` | `PhysicsVector3 Normal` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1219 |
| `Normal` | `EnhancedCollisionEvent` | `Vector3 ContactPoint, Normal` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 89 |
| `Normal` | `HitResult` | `bool Hit; public float Distance; public Vector3 Point, Normal` | `YamaEngine/Physics/PhysicsSystem.cs` | 28 |
| `Normal` | `NarrowphaseSystem` | `Vector3 Normal` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 823 |
| `Normal` | `NativeContactPoint` | `NativeVec3 Normal` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 168 |
| `Normal` | `NativeRaycastResult` | `NativeVec3 Normal` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 137 |
| `Normal` | `ParticleContact` | `Vector3 Normal` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 171 |
| `Normal` | `PlaneShape` | `Vector3 Normal = Vector3.UnitY` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1368 |
| `Normal` | `RagdollContact` | `Vector3 Normal` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 728 |
| `Normal` | `RayHitEnhanced` | `Vector3 Point, Normal` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 96 |
| `Normal` | `RaycastHit` | `Vector3 Normal` | `YamaEngine/Physics/PhysXIntegration.cs` | 139 |
| `Normal` | `RaycastHitData` | `PhysicsVector3 Normal` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1861 |
| `Normal` | `RaycastHitEx` | `Vector3 Normal` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 32 |
| `Normal` | `RaycastResult` | `Vector3 Normal` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1250 |
| `Normal` | `RealPlaneShape` | `PhysicsVector3 Normal` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2454 |
| `NormalColor` | `DebugDrawConfig` | `Vector4 NormalColor = DebugColors.Cyan` | `YamaEngine/Physics/PhysicsDebugger.cs` | 251 |
| `NormalForce` | `WheelComponent` | `float NormalForce` | `YamaEngine/Physics/VehiclePhysics.cs` | 288 |
| `NormalImpulse` | `ContactDebugData` | `float NormalImpulse` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2235 |
| `NormalImpulse` | `ContactPoint` | `float NormalImpulse` | `YamaEngine/Physics/CollisionSolverReal.cs` | 50 |
| `NormalImpulse` | `ContactSolver` | `float NormalImpulse` | `YamaEngine/Physics/ContactSolver.cs` | 57 |
| `NormalImpulse` | `EnhancedContactSolverData` | `float NormalImpulse` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 77 |
| `NormalLength` | `DebugDrawConfig` | `float NormalLength = 0.5f` | `YamaEngine/Physics/PhysicsDebugger.cs` | 261 |
| `NormalMass` | `ContactSolver` | `float NormalMass` | `YamaEngine/Physics/ContactSolver.cs` | 52 |
| `Normalize` | `ContactManifold` | `void Normalize()` | `YamaEngine/Physics/CollisionSolverReal.cs` | 140 |
| `Normalized` | `PhysicsQuaternion` | `PhysicsQuaternion Normalized()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 367 |
| `Normalized` | `PhysicsVector3` | `PhysicsVector3 Normalized()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 128 |
| `NormalizedDistance` | `ForceFieldShape` | `readonly float NormalizedDistance(Vector3 position)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 185 |
| `NormalizedDistance` | `PhysicsFieldVolume` | `readonly float NormalizedDistance(Vector3 position)` | `YamaEngine/Physics/PhysicsField.cs` | 212 |
| `Normals` | `ConvexMeshShape` | `PhysicsVector3[] Normals` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2240 |
| `Nothing` | `PhysicsLayerMask` | `const uint Nothing = 0x00000000` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 105 |
| `NumBodyMutexes` | `NativePhysicsSettings` | `int NumBodyMutexes` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 91 |
| `NumLayers` | `CollisionFilterMatrix` | `int NumLayers` | `YamaEngine/Physics/BroadphaseReal.cs` | 1027 |
| `OBBShape` | `OBBShape` | `OBBShape(PhysicsVector3 center, PhysicsVector3 halfExtents, PhysicsQuaternion rotation)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1528 |
| `ObjectLayer` | `CharacterSettings` | `ushort ObjectLayer = 1` | `YamaEngine/Physics/CharacterController.cs` | 83 |
| `ObjectLayerCount` | `NativePhysicsSettings` | `int ObjectLayerCount` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 93 |
| `Offset` | `ChildShape` | `Vector3 Offset` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1626 |
| `Offset` | `CollisionShape` | `Vector3 Offset` | `YamaEngine/Physics/CollisionBaker.cs` | 128 |
| `Offset` | `HeightFieldShape` | `PhysicsVector3 Offset` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2326 |
| `Offset` | `PhysicsSubShapeInfo` | `Vector3 Offset` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2300 |
| `Offset` | `SerializedSubShape` | `Vector3 Offset` | `YamaEngine/Physics/PhysicsSerialization.cs` | 236 |
| `Offset` | `SimplifiedCollisionGenerator` | `Vector3 Offset` | `YamaEngine/Physics/CollisionBaker.cs` | 1439 |
| `Oil` | `FluidProperties` | `static FluidProperties Oil` | `YamaEngine/Physics/BuoyancySystem.cs` | 99 |
| `Ok` | `DeserializationResult` | `static DeserializationResult Ok(int bodies, int shapes, int constraints,` | `YamaEngine/Physics/PhysicsSerialization.cs` | 162 |
| `Ok` | `SerializationResult` | `static SerializationResult Ok(int bodies, int shapes, int constraints, int materials,` | `YamaEngine/Physics/PhysicsSerialization.cs` | 128 |
| `OldPosition` | `SPHFluidParticle` | `Vector3 OldPosition` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 59 |
| `OnBreak` | `PhysicsJoint` | `event Action<PhysicsJoint> OnBreak` | `YamaEngine/Physics/ConstraintSystem.cs` | 99 |
| `OnChunkMerged` | `DestructibleSystem` | `event Action<int, int>? OnChunkMerged` | `YamaEngine/Physics/DestructibleSystem.cs` | 545 |
| `OnCollisionEnter` | `CollisionEventSystem` | `event Action<int, int, CollisionEvent>? OnCollisionEnter` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 234 |
| `OnCollisionEnter` | `PhysXWorld` | `event Action<int, int>? OnCollisionEnter` | `YamaEngine/Physics/PhysXIntegration.cs` | 197 |
| `OnCollisionEnter` | `PhysicsWorld` | `event Action<NativeContactManifold>? OnCollisionEnter` | `YamaEngine/Physics/PhysicsWorld.cs` | 508 |
| `OnCollisionEnter` | `PhysicsWorldReal` | `event Action<CollisionEvent> OnCollisionEnter` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 734 |
| `OnCollisionExit` | `CollisionEventSystem` | `event Action<int, int>? OnCollisionExit` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 240 |
| `OnCollisionExit` | `PhysXWorld` | `event Action<int, int>? OnCollisionExit` | `YamaEngine/Physics/PhysXIntegration.cs` | 199 |
| `OnCollisionExit` | `PhysicsEngineEnhanced` | `Action<EnhancedCollisionEvent>? OnCollisionEnter, OnCollisionStay, OnCollisionExit` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 124 |
| `OnCollisionExit` | `PhysicsWorld` | `event Action<uint, uint>? OnCollisionExit` | `YamaEngine/Physics/PhysicsWorld.cs` | 510 |
| `OnCollisionExit` | `PhysicsWorldReal` | `event Action<CollisionEvent> OnCollisionExit` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 738 |
| `OnCollisionStay` | `CollisionEventSystem` | `event Action<int, int, CollisionEvent>? OnCollisionStay` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 237 |
| `OnCollisionStay` | `PhysXWorld` | `event Action<int, int>? OnCollisionStay` | `YamaEngine/Physics/PhysXIntegration.cs` | 198 |
| `OnCollisionStay` | `PhysicsWorld` | `event Action<NativeContactManifold>? OnCollisionStay` | `YamaEngine/Physics/PhysicsWorld.cs` | 509 |
| `OnCollisionStay` | `PhysicsWorldReal` | `event Action<CollisionEvent> OnCollisionStay` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 736 |
| `OnConstraintBreak` | `PhysicsWorldReal` | `event Action<Constraint> OnConstraintBreak` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 744 |
| `OnFractured` | `DestructibleSystem` | `event Action<int, Vector3, FractureResult>? OnFractured` | `YamaEngine/Physics/DestructibleSystem.cs` | 542 |
| `OnObjectEnteredWater` | `EnhancedFluidSystem` | `void OnObjectEnteredWater(Vector3 position, Vector3 velocity, float radius)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 613 |
| `OnProgress` | `CollisionCooker` | `event EventHandler<CookingProgressEventArgs>? OnProgress` | `YamaEngine/Physics/CollisionBaker.cs` | 1666 |
| `OnRawCollisionEnter` | `CollisionEventSystem` | `event Action<uint, uint, CollisionEvent>? OnRawCollisionEnter` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 256 |
| `OnRawCollisionExit` | `CollisionEventSystem` | `event Action<uint, uint>? OnRawCollisionExit` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 259 |
| `OnStepComplete` | `SPHSimulator` | `event Action<float> OnStepComplete` | `YamaEngine/Physics/FluidParticleSystem.cs` | 258 |
| `OnTriggerEnter` | `CollisionEventSystem` | `event Action<int, int, CollisionEvent>? OnTriggerEnter` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 245 |
| `OnTriggerEnter` | `PhysXWorld` | `event Action<int, int>? OnTriggerEnter` | `YamaEngine/Physics/PhysXIntegration.cs` | 200 |
| `OnTriggerEnter` | `PhysicsWorldReal` | `event Action<TriggerEvent> OnTriggerEnter` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 740 |
| `OnTriggerExit` | `CollisionEventSystem` | `event Action<int, int>? OnTriggerExit` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 251 |
| `OnTriggerExit` | `PhysXWorld` | `event Action<int, int>? OnTriggerExit` | `YamaEngine/Physics/PhysXIntegration.cs` | 201 |
| `OnTriggerExit` | `PhysicsEngineEnhanced` | `Action<EnhancedCollisionEvent>? OnTriggerEnter, OnTriggerExit` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 125 |
| `OnTriggerExit` | `PhysicsWorldReal` | `event Action<TriggerEvent> OnTriggerExit` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 742 |
| `OnTriggerStay` | `CollisionEventSystem` | `event Action<int, int, CollisionEvent>? OnTriggerStay` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 248 |
| `Options` | `PhysicsSerializer` | `SerializationOptions Options` | `YamaEngine/Physics/PhysicsSerialization.cs` | 690 |
| `Orientation` | `BodyDebugData` | `Quaternion Orientation` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2197 |
| `Orientation` | `BodyDesc` | `Quaternion Orientation` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1195 |
| `Orientation` | `BodySlot` | `Quaternion Orientation` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 129 |
| `Orientation` | `CharacterControllerSystem` | `Quaternion Orientation` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 510 |
| `Orientation` | `CharacterDebugInfo` | `Quaternion Orientation` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2039 |
| `Orientation` | `CharacterInputFrame` | `Quaternion Orientation` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2387 |
| `Orientation` | `CharacterOutput` | `Quaternion Orientation` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 402 |
| `Orientation` | `CharacterStateSnapshotNetwork` | `Quaternion Orientation` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2308 |
| `Orientation` | `EnhancedPhysicsBody` | `Quaternion Orientation = Quaternion.Identity` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 41 |
| `Orientation` | `Fragment` | `Quaternion Orientation` | `YamaEngine/Physics/DestructionSystem.cs` | 44 |
| `Orientation` | `MagneticSource` | `Quaternion Orientation = Quaternion.Identity` | `YamaEngine/Physics/MagnetismSystem.cs` | 61 |
| `Orientation` | `PhysicsBodyInfo` | `Quaternion Orientation = Quaternion.Identity` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2249 |
| `Orientation` | `RagdollBone` | `Quaternion Orientation = Quaternion.Identity` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 150 |
| `Orientation` | `SelectedBodyInfo` | `Quaternion Orientation` | `YamaEngine/Physics/PhysicsDebugger.cs` | 338 |
| `Orientation` | `SerializedBody` | `Quaternion Orientation = Quaternion.Identity` | `YamaEngine/Physics/PhysicsSerialization.cs` | 275 |
| `Orientation` | `ShipPhysics` | `Quaternion Orientation` | `YamaEngine/Physics/BuoyancySystem.cs` | 1072 |
| `Orientations` | `BroadphaseJob` | `Quaternion[] Orientations = Array.Empty<Quaternion>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 226 |
| `Orientations` | `IntegrateIslandJob` | `Quaternion[] Orientations` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 155 |
| `Orientations` | `IntegratePositionJob` | `Quaternion[] Orientations = Array.Empty<Quaternion>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 505 |
| `Orientations` | `PipelineStats` | `ReadOnlySpan<Quaternion> Orientations` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1538 |
| `Orientations` | `RagdollSnapshot` | `Quaternion[] Orientations` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 2043 |
| `Orientations` | `UpdateAabbJob` | `Quaternion[] Orientations = Array.Empty<Quaternion>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 423 |
| `Origin` | `GizmoArrow` | `Vector3 Origin` | `YamaEngine/Physics/ForceFieldSystem.cs` | 902 |
| `Origin` | `HeightfieldShape` | `Vector3 Origin` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1728 |
| `Origin` | `OriginShiftCoordinator` | `Vector3 Origin` | `YamaEngine/Physics/Innovations/OriginShiftCoordinator.cs` | 23 |
| `Origin` | `PhysicsHeightfieldInfo` | `Vector3 Origin` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2310 |
| `Origin` | `RaycastDebugData` | `Vector3 Origin` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2272 |
| `Origin` | `SerializedHeightfield` | `Vector3 Origin` | `YamaEngine/Physics/PhysicsSerialization.cs` | 246 |
| `OriginShift` | `PhysicsWorld` | `OriginShiftCoordinator? OriginShift` | `YamaEngine/Physics/PhysicsWorld.cs` | 503 |
| `OriginShiftCoordinator` | `OriginShiftCoordinator` | `OriginShiftCoordinator(PhysicsWorld world, Vector3 initialOrigin)` | `YamaEngine/Physics/Innovations/OriginShiftCoordinator.cs` | 29 |
| `OriginalFaceCount` | `FractureResult` | `int OriginalFaceCount` | `YamaEngine/Physics/DestructibleSystem.cs` | 103 |
| `OriginalVertexCount` | `FractureResult` | `int OriginalVertexCount` | `YamaEngine/Physics/DestructibleSystem.cs` | 100 |
| `OtherBodyIndex` | `BodySpringForce` | `int OtherBodyIndex` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 561 |
| `OtherEntityId` | `ParticleContact` | `int OtherEntityId` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 173 |
| `OtherEntityId` | `RagdollContact` | `int OtherEntityId` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 731 |
| `OtherMs` | `FrameStats` | `double OtherMs` | `YamaEngine/Physics/PhysicsProfiler.cs` | 117 |
| `OtherVelocity` | `CharacterCollisionInfo` | `Vector3 OtherVelocity` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 291 |
| `OtherVelocity` | `RagdollContact` | `Vector3 OtherVelocity` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 730 |
| `OutputPairs` | `BroadphaseJob` | `ConcurrentBag<(int a, int b)> OutputPairs` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 229 |
| `Outward` | `RadialVectorField` | `bool Outward` | `YamaEngine/Physics/PhysicsField.cs` | 579 |
| `OverlapBox` | `PhysicsWorld` | `int OverlapBox(Vector3 center, Vector3 halfExtent, uint[] bodyIds, uint mask = 0xFFFF)` | `YamaEngine/Physics/PhysicsWorld.cs` | 441 |
| `OverlapBox` | `PhysicsWorldStats` | `List<BodyHandle> OverlapBox(Vector3 center, Vector3 halfExtents, int layerMask = ~0)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1049 |
| `OverlapBox` | `RaycastSystem` | `List<int> OverlapBox(Vector3 center, Vector3 halfExtents,` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 413 |
| `OverlapCapsule` | `PhysicsWorld` | `int OverlapCapsule(Vector3 p1, Vector3 p2, float radius, uint[] bodyIds, uint mask = 0xFFFF)` | `YamaEngine/Physics/PhysicsWorld.cs` | 444 |
| `OverlapCapsule` | `RaycastSystem` | `List<int> OverlapCapsule(Vector3 point1, Vector3 point2, float radius,` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 444 |
| `OverlapColor` | `DebugDrawConfig` | `Vector4 OverlapColor = DebugColors.Yellow` | `YamaEngine/Physics/PhysicsDebugger.cs` | 248 |
| `OverlapPairs` | `DynamicAABBTree` | `void OverlapPairs(Action<int, int> callback)` | `YamaEngine/Physics/BroadphaseReal.cs` | 213 |
| `OverlapSphere` | `PhysicsWorld` | `int OverlapSphere(Vector3 center, float radius, uint[] bodyIds, uint mask = 0xFFFF)` | `YamaEngine/Physics/PhysicsWorld.cs` | 438 |
| `OverlapSphere` | `RaycastSystem` | `List<int> OverlapSphere(Vector3 center, float radius,` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 382 |
| `OverlapTest` | `PhysicsWorldReal` | `List<int> OverlapTest(AABBShape aabb)` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 715 |
| `OverrideGravity` | `CharacterSettings` | `Vector3? OverrideGravity` | `YamaEngine/Physics/CharacterController.cs` | 74 |
| `OwnerId` | `ChunkState` | `int OwnerId` | `YamaEngine/Physics/DestructibleSystem.cs` | 566 |
| `P3` | `SoftBodySystem` | `int P0, P1, P2, P3` | `YamaEngine/Physics/SoftBodySystem.cs` | 93 |
| `PBDParticle` | `PBDParticle` | `PBDParticle(Vector3 position, float mass, float radius = 0.05f)` | `YamaEngine/Physics/PBDSolver.cs` | 46 |
| `PX_PHYSICS_VERSION` | `PhysXNative` | `const uint PX_PHYSICS_VERSION = 0x00050000` | `YamaEngine/Physics/PhysXIntegration.cs` | 28 |
| `Padding` | `ClothGPUSimulator` | `float Padding` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 448 |
| `PairCount` | `FrameStats` | `int PairCount` | `YamaEngine/Physics/PhysicsProfiler.cs` | 123 |
| `PairKey` | `CollisionPair` | `long PairKey` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1505 |
| `Pairs` | `CollisionPair` | `CollisionPair[] Pairs = Array.Empty<CollisionPair>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 278 |
| `ParallelAxisTheorem` | `RigidBodyDynamics` | `static Matrix4x4 ParallelAxisTheorem(Matrix4x4 inertiaCM, float mass, Vector3 offset)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 400 |
| `ParallelFor` | `PhysicsJobSystem` | `void ParallelFor(string name, int count, Action<int> body, int batchSize = 0)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1021 |
| `ParallelForJob` | `ParallelForJob` | `ParallelForJob(string name, int start, int end, Action<int> body)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 132 |
| `Parent` | `BroadphaseSystem` | `int Parent` | `YamaEngine/Physics/BroadphaseSystem.cs` | 440 |
| `Parent` | `DynamicTreeNode` | `int Parent` | `YamaEngine/Physics/BroadphaseReal.cs` | 32 |
| `ParentBoneName` | `RagdollBone` | `string ParentBoneName = ""` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 115 |
| `ParentBoneName` | `RagdollBoneConfig` | `string ParentBoneName` | `YamaEngine/Physics/RagdollSystem.cs` | 51 |
| `ParentId` | `DestructibleChunk` | `int ParentId = -1` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 607 |
| `ParentId` | `RagdollBone` | `int ParentId = -1` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 145 |
| `ParticleA` | `ClothPBDConstraint` | `int ParticleA` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 57 |
| `ParticleA` | `ParticleConstraint` | `int ParticleA` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1402 |
| `ParticleA` | `SoftBodySpring` | `int ParticleA` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 48 |
| `ParticleA` | `SoftSpring` | `int ParticleA` | `YamaEngine/Physics/SoftBodySystem.cs` | 44 |
| `ParticleB` | `ClothPBDConstraint` | `int ParticleB` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 58 |
| `ParticleB` | `ParticleConstraint` | `int ParticleB` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1403 |
| `ParticleB` | `SoftBodySpring` | `int ParticleB` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 49 |
| `ParticleB` | `SoftSpring` | `int ParticleB` | `YamaEngine/Physics/SoftBodySystem.cs` | 45 |
| `ParticleConstraintSystem` | `ParticleConstraintSystem` | `ParticleConstraintSystem(ParticleData data)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1418 |
| `ParticleCount` | `ClothGPUSimulator` | `int ParticleCount` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 445 |
| `ParticleCount` | `ClothSimulationSystem` | `int ParticleCount` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 108 |
| `ParticleCount` | `FluidConfig` | `int ParticleCount` | `YamaEngine/Physics/FluidParticleSystem.cs` | 168 |
| `ParticleCount` | `FluidSimulationSystem` | `int ParticleCount` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 110 |
| `ParticleCount` | `PBDSolver` | `int ParticleCount` | `YamaEngine/Physics/PBDSolver.cs` | 420 |
| `ParticleCount` | `SPHFluidStats` | `int ParticleCount` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 67 |
| `ParticleCount` | `SPHSimulator` | `int ParticleCount` | `YamaEngine/Physics/FluidParticleSystem.cs` | 243 |
| `ParticleCount` | `SoftBodyPhysicsSystem` | `int ParticleCount` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 117 |
| `ParticleCount` | `SoftBodySystem` | `int ParticleCount` | `YamaEngine/Physics/SoftBodySystem.cs` | 87 |
| `ParticleCount` | `UnityClothSimulator` | `int ParticleCount` | `YamaEngine/Physics/UnityClothSystem.cs` | 250 |
| `ParticleData` | `ParticleData` | `ParticleData(int capacity)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 219 |
| `ParticleEmitterConfig` | `ParticleEmitterConfig` | `ParticleEmitterConfig()` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 158 |
| `ParticleGroupManager` | `ParticleGroupManager` | `ParticleGroupManager(ParticlePhysicsSystem system)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1345 |
| `ParticleIndex` | `ParticleContact` | `int ParticleIndex` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 169 |
| `ParticleMass` | `ClothConfig` | `float ParticleMass = 0.02f` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 107 |
| `ParticleMass` | `FluidConfig` | `float ParticleMass` | `YamaEngine/Physics/FluidParticleSystem.cs` | 189 |
| `ParticleMass` | `UnityClothSettings` | `float ParticleMass = 0.02f` | `YamaEngine/Physics/UnityClothSystem.cs` | 159 |
| `ParticlePhysicsSystem` | `ParticlePhysicsSystem` | `ParticlePhysicsSystem() : this(ParticleSystemConfig.Default)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 549 |
| `ParticlePhysicsSystem` | `ParticlePhysicsSystem` | `ParticlePhysicsSystem(ParticleSystemConfig config)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 551 |
| `ParticleRadius` | `FluidConfig` | `float ParticleRadius` | `YamaEngine/Physics/FluidParticleSystem.cs` | 150 |
| `ParticleSpatialGrid` | `ParticleSpatialGrid` | `ParticleSpatialGrid(float cellSize)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 432 |
| `Particles` | `ClothComponent` | `ClothParticle[]? Particles` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 150 |
| `Particles` | `ClothSimulationSystem` | `ClothPBDParticle[] Particles` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 130 |
| `Particles` | `ClothSimulator` | `ClothParticle[]? Particles` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 171 |
| `Particles` | `DestructibleSystem` | `ParticleSystemCore? Particles` | `YamaEngine/Physics/DestructibleSystem.cs` | 502 |
| `Particles` | `FluidSimulationSystem` | `IReadOnlyList<SPHFluidParticle> Particles` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 113 |
| `Particles` | `PBDSolver` | `PBDParticle[] Particles` | `YamaEngine/Physics/PBDSolver.cs` | 426 |
| `Particles` | `SPHSimulator` | `FluidParticle[] Particles` | `YamaEngine/Physics/FluidParticleSystem.cs` | 240 |
| `Particles` | `SoftBodyPhysicsSystem` | `SoftBodyParticle[] Particles` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 133 |
| `Particles` | `UnityClothComponent` | `ClothParticleEx[]? Particles` | `YamaEngine/Physics/UnityClothSystem.cs` | 207 |
| `Particles` | `UnityClothSimulator` | `ClothParticleEx[] Particles` | `YamaEngine/Physics/UnityClothSystem.cs` | 241 |
| `Passes` | `CollisionFilter` | `bool Passes(CollisionFilter other)` | `YamaEngine/Physics/BroadphaseReal.cs` | 962 |
| `Pause` | `PhysXPhysicsSystem` | `void Pause()` | `YamaEngine/Physics/PhysXIntegration.cs` | 492 |
| `Pause` | `RagdollPhysicsSystem` | `void Pause()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 969 |
| `PauseScene` | `PhysicsSceneManager` | `void PauseScene(PhysicsSceneHandle handle)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 337 |
| `PeakMemoryBytes` | `PhysicsProfiler` | `long PeakMemoryBytes` | `YamaEngine/Physics/PhysicsProfiler.cs` | 231 |
| `PeakQueueLength` | `JobSystemMonitor` | `int PeakQueueLength` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1761 |
| `PendingJobCount` | `PhysicsJobSystem` | `int PendingJobCount` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 827 |
| `Penetration` | `CCDHit` | `float Penetration` | `YamaEngine/Physics/CCDSystem.cs` | 62 |
| `Penetration` | `CharacterCollisionInfo` | `float Penetration` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 285 |
| `Penetration` | `ContactPoint` | `float Penetration` | `YamaEngine/Physics/CollisionSolverReal.cs` | 63 |
| `Penetration` | `ContactSolver` | `float Penetration` | `YamaEngine/Physics/ContactSolver.cs` | 63 |
| `Penetration` | `EnhancedCollisionEvent` | `float Penetration` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 90 |
| `Penetration` | `ParticleContact` | `float Penetration` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 172 |
| `Penetration` | `RagdollContact` | `float Penetration` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 729 |
| `PenetrationDepth` | `CcdResult` | `float PenetrationDepth` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 123 |
| `PenetrationDepth` | `CollisionEvent` | `float PenetrationDepth` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 61 |
| `PenetrationDepth` | `ContactConstraint` | `float PenetrationDepth` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 336 |
| `PenetrationDepth` | `ContactDebugData` | `float PenetrationDepth` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2234 |
| `PenetrationDepth` | `ContactPoint` | `float PenetrationDepth` | `YamaEngine/Physics/CollisionSolverReal.cs` | 38 |
| `PenetrationDepth` | `NarrowphaseResult` | `float PenetrationDepth` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 324 |
| `PenetrationDepth` | `NativeContactManifold` | `float PenetrationDepth` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 153 |
| `PenetrationSlop` | `NativePhysicsSettings` | `float PenetrationSlop` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 98 |
| `PenetrationSlop` | `PhysicsSceneConfig` | `float PenetrationSlop` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 37 |
| `PenetrationSlop` | `PhysicsWorldSettings` | `float PenetrationSlop = 0.02f` | `YamaEngine/Physics/PhysicsWorld.cs` | 39 |
| `PenetrationSlop` | `PhysicsWorldV2Settings` | `float PenetrationSlop = 0.005f` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 71 |
| `PenetrationTolerance` | `CcdConfig` | `float PenetrationTolerance = 0.01f` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 73 |
| `Percentage` | `HotspotInfo` | `double Percentage` | `YamaEngine/Physics/PhysicsProfiler.cs` | 895 |
| `PerformanceTarget` | `PerformanceTarget` | `PerformanceTarget()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 914 |
| `PerformanceTargetChecker` | `PerformanceTargetChecker` | `PerformanceTargetChecker(PhysicsProfiler profiler, PerformanceTarget target)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 955 |
| `PerformanceWarningSystem` | `PerformanceWarningSystem` | `PerformanceWarningSystem(PhysicsProfiler profiler)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 644 |
| `Perpendicular` | `PhysicsVector3` | `PhysicsVector3 Perpendicular()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 154 |
| `PersistFrom` | `ContactManifold` | `void PersistFrom(ContactManifold oldManifold, float positionTolerance = 0.01f)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 157 |
| `PersistentContacts` | `DebugDrawConfig` | `bool PersistentContacts = false;   // 接触点持续显示` | `YamaEngine/Physics/PhysicsDebugger.cs` | 287 |
| `PersistentPairCount` | `CollisionPair` | `int PersistentPairCount` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1559 |
| `PersistentPrimitives` | `PhysicsDebugger` | `IReadOnlyList<DebugPrimitive> PersistentPrimitives` | `YamaEngine/Physics/PhysicsDebugger.cs` | 409 |
| `PersistentTexts` | `PhysicsDebugger` | `IReadOnlyList<DebugText> PersistentTexts` | `YamaEngine/Physics/PhysicsDebugger.cs` | 410 |
| `PhysicsAutoSaver` | `PhysicsAutoSaver` | `PhysicsAutoSaver(PhysicsSerializer serializer, IPhysicsSerializableWorld world,` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2465 |
| `PhysicsBinaryReader` | `PhysicsBinaryReader` | `PhysicsBinaryReader(byte[] data)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 533 |
| `PhysicsBinaryWriter` | `PhysicsBinaryWriter` | `PhysicsBinaryWriter()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 370 |
| `PhysicsDebugConsole` | `PhysicsDebugConsole` | `PhysicsDebugConsole(PhysicsDebugger debugger)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2378 |
| `PhysicsDebugOverlay` | `PhysicsDebugOverlay` | `PhysicsDebugOverlay(PhysicsDebugger debugger)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2340 |
| `PhysicsDebugger` | `PhysicsDebugger` | `PhysicsDebugger()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 416 |
| `PhysicsDebugger` | `PhysicsDebugger` | `PhysicsDebugger(DebugDrawConfig config)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 418 |
| `PhysicsEntityId` | `DestructibleChunk` | `int PhysicsEntityId = -1` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 627 |
| `PhysicsFieldManager` | `VelocityApplicationMode` | `PhysicsFieldManager(PhysicsWorld? world = null)` | `YamaEngine/Physics/PhysicsField.cs` | 956 |
| `PhysicsFieldSystem` | `PhysicsFieldSystem` | `PhysicsFieldSystem(PhysicsWorld? world = null)` | `YamaEngine/Physics/PhysicsField.cs` | 1147 |
| `PhysicsFieldUpdateSystem` | `PhysicsFieldUpdateSystem` | `PhysicsFieldUpdateSystem(PhysicsFieldManager? manager = null)` | `YamaEngine/Physics/PhysicsField.cs` | 1102 |
| `PhysicsJobSystem` | `PhysicsJobSystem` | `PhysicsJobSystem(int workerCount = 0)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 861 |
| `PhysicsJoint` | `PhysicsJoint` | `PhysicsJoint(JointType type, RigidBody bodyA, RigidBody bodyB,` | `YamaEngine/Physics/ConstraintSystem.cs` | 101 |
| `PhysicsLayerCollisionMatrix` | `PhysicsLayerCollisionMatrix` | `PhysicsLayerCollisionMatrix()` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 172 |
| `PhysicsLayerCollisionMatrix` | `PhysicsLayerCollisionMatrix` | `PhysicsLayerCollisionMatrix(uint[] masks)` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 179 |
| `PhysicsMaterial` | `PhysicsMaterial` | `PhysicsMaterial()` | `YamaEngine/Physics/PhysicsMaterial.cs` | 91 |
| `PhysicsMaterial` | `PhysicsMaterial` | `PhysicsMaterial(float friction, float restitution, float density = 1000f)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 94 |
| `PhysicsMaterial` | `PhysicsMaterial` | `PhysicsMaterial(string name, float friction, float restitution, float density,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 103 |
| `PhysicsMatrix3x3` | `PhysicsMatrix3x3` | `PhysicsMatrix3x3(` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 495 |
| `PhysicsMatrix3x3` | `PhysicsMatrix3x3` | `static readonly PhysicsMatrix3x3 Identity = new PhysicsMatrix3x3(` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 587 |
| `PhysicsMatrix4x4` | `PhysicsMatrix4x4` | `PhysicsMatrix4x4(` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 600 |
| `PhysicsMatrix4x4` | `PhysicsMatrix4x4` | `static readonly PhysicsMatrix4x4 Identity = new PhysicsMatrix4x4(` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 747 |
| `PhysicsOptimizationSystem` | `SpatialHash` | `PhysicsOptimizationSystem(float hashCellSize = 4f)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1336 |
| `PhysicsPipeline` | `PipelineStats` | `PhysicsPipeline(PhysicsJobSystem jobSystem)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1367 |
| `PhysicsProfiler` | `PhysicsProfiler` | `PhysicsProfiler(int maxFrameHistory = 300)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 234 |
| `PhysicsQuaternion` | `PhysicsQuaternion` | `PhysicsQuaternion(float x, float y, float z, float w)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 336 |
| `PhysicsQuaternion` | `PhysicsQuaternion` | `PhysicsQuaternion(Quaternion q)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 339 |
| `PhysicsQuaternion` | `PhysicsQuaternion` | `static implicit operator PhysicsQuaternion(Quaternion q)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 345 |
| `PhysicsQuaternion` | `PhysicsQuaternion` | `static readonly PhysicsQuaternion Identity = new PhysicsQuaternion(0, 0, 0, 1)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 447 |
| `PhysicsRenderBridge` | `PhysicsRenderBridge` | `PhysicsRenderBridge(PhysicsWorldReal physicsWorld, AssetDatabase? assets = null)` | `YamaEngine/Physics/PhysicsRenderBridge.cs` | 39 |
| `PhysicsScene` | `PhysicsScene` | `PhysicsScene()` | `YamaEngine/EngineSubsystemScaffold.cs` | 195 |
| `PhysicsSceneHandle` | `PhysicsSceneHandle` | `PhysicsSceneHandle(int value)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 70 |
| `PhysicsSystemHandle` | `PhysicsSystemHandle` | `PhysicsSystemHandle(IntPtr v)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 268 |
| `PhysicsTransform` | `PhysicsTransform` | `PhysicsTransform(PhysicsVector3 position, PhysicsQuaternion rotation, PhysicsVector3 scale)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 758 |
| `PhysicsTransform` | `PhysicsTransform` | `PhysicsTransform(PhysicsVector3 position, PhysicsQuaternion rotation)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 763 |
| `PhysicsTransform` | `PhysicsTransform` | `static readonly PhysicsTransform Identity = new PhysicsTransform(` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 790 |
| `PhysicsVector2` | `PhysicsVector2` | `PhysicsVector2(float x, float y)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 243 |
| `PhysicsVector2` | `PhysicsVector2` | `PhysicsVector2(Vector2 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 246 |
| `PhysicsVector2` | `PhysicsVector2` | `static implicit operator PhysicsVector2(Vector2 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 252 |
| `PhysicsVector2` | `PhysicsVector2` | `static readonly PhysicsVector2 Zero = new PhysicsVector2(0, 0)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 294 |
| `PhysicsVector2` | `PhysicsVector2` | `static readonly PhysicsVector2 One = new PhysicsVector2(1, 1)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 295 |
| `PhysicsVector2` | `PhysicsVector2` | `static readonly PhysicsVector2 UnitX = new PhysicsVector2(1, 0)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 296 |
| `PhysicsVector2` | `PhysicsVector2` | `static readonly PhysicsVector2 UnitY = new PhysicsVector2(0, 1)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 297 |
| `PhysicsVector3` | `NativeVec3` | `static implicit operator PhysicsVector3(NativeVec3 v)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 60 |
| `PhysicsVector3` | `PhysicsVector3` | `PhysicsVector3(float x, float y, float z)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 36 |
| `PhysicsVector3` | `PhysicsVector3` | `PhysicsVector3(float s)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 40 |
| `PhysicsVector3` | `PhysicsVector3` | `PhysicsVector3(Vector3 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 43 |
| `PhysicsVector3` | `PhysicsVector3` | `static readonly PhysicsVector3 Zero = new PhysicsVector3(0f)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 46 |
| `PhysicsVector3` | `PhysicsVector3` | `static readonly PhysicsVector3 UnitX = new PhysicsVector3(1f, 0f, 0f)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 49 |
| `PhysicsVector3` | `PhysicsVector3` | `static readonly PhysicsVector3 UnitY = new PhysicsVector3(0f, 1f, 0f)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 52 |
| `PhysicsVector3` | `PhysicsVector3` | `static readonly PhysicsVector3 UnitZ = new PhysicsVector3(0f, 0f, 1f)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 55 |
| `PhysicsVector3` | `PhysicsVector3` | `static implicit operator PhysicsVector3(Vector3 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 61 |
| `PhysicsVector3` | `PhysicsVector3` | `static readonly PhysicsVector3 One = new PhysicsVector3(1, 1, 1)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 230 |
| `PhysicsVector3` | `PhysicsVector3` | `static readonly PhysicsVector3 MaxValue = new PhysicsVector3(float.MaxValue, float.MaxValue, float.MaxValue)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 231 |
| `PhysicsVector3` | `PhysicsVector3` | `static readonly PhysicsVector3 MinValue = new PhysicsVector3(float.MinValue, float.MinValue, float.MinValue)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 232 |
| `PhysicsVector3` | `RagdollBone` | `PhysicsVector3 ColliderHalfExtents = new PhysicsVector3(0.05f, 0.15f, 0.05f)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 121 |
| `PhysicsVector3` | `RagdollBone` | `PhysicsVector3 AnchorOffsetSelf = new PhysicsVector3(0, 0.15f, 0)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 130 |
| `PhysicsVector3` | `RagdollBone` | `PhysicsVector3 AnchorOffsetParent = new PhysicsVector3(0, -0.15f, 0)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 133 |
| `PhysicsVector4` | `PhysicsVector4` | `PhysicsVector4(float x, float y, float z, float w)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 308 |
| `PhysicsVector4` | `PhysicsVector4` | `PhysicsVector4(PhysicsVector3 v, float w)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 311 |
| `PhysicsVector4` | `PhysicsVector4` | `static implicit operator PhysicsVector4(Vector4 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 317 |
| `PhysicsWorker` | `PhysicsWorker` | `PhysicsWorker(PhysicsJobSystem system, int id)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 614 |
| `PhysicsWorld` | `ClothSystem` | `PhysicsWorld? PhysicsWorld` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 809 |
| `PhysicsWorld` | `PhysicsWorld` | `PhysicsWorld(PhysicsWorldSettings? settings = null)` | `YamaEngine/Physics/PhysicsWorld.cs` | 100 |
| `PhysicsWorld` | `WheeledVehicleComponent` | `PhysicsWorld? PhysicsWorld` | `YamaEngine/Physics/VehiclePhysics.cs` | 884 |
| `PhysicsWorldReal` | `PhysicsWorldReal` | `PhysicsWorldReal(PhysicsWorldConfig config = default)` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 118 |
| `PhysicsWorldV2` | `PhysicsWorldStats` | `PhysicsWorldV2() : this(PhysicsWorldV2Settings.Default)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 320 |
| `PhysicsWorldV2` | `PhysicsWorldStats` | `PhysicsWorldV2(PhysicsWorldV2Settings settings)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 322 |
| `PinCorners` | `ClothConfig` | `bool PinCorners = true` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 121 |
| `PinCorners` | `UnityClothSettings` | `bool PinCorners = false` | `YamaEngine/Physics/UnityClothSystem.cs` | 186 |
| `PinNode` | `RopeSimulationSystem` | `void PinNode(int idx)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 379 |
| `PinParticle` | `ClothSimulationSystem` | `void PinParticle(int index, Vector3? position = null)` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 144 |
| `PinParticle` | `PBDSolver` | `void PinParticle(int index)` | `YamaEngine/Physics/PBDSolver.cs` | 445 |
| `PinParticle` | `SoftBodyPhysicsSystem` | `void PinParticle(int index)` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 156 |
| `PinParticle` | `SoftBodySystem` | `void PinParticle(int idx)` | `YamaEngine/Physics/SoftBodySystem.cs` | 490 |
| `PinTopRow` | `ClothConfig` | `bool PinTopRow = true` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 123 |
| `PinTopRow` | `UnityClothSettings` | `bool PinTopRow = true` | `YamaEngine/Physics/UnityClothSystem.cs` | 183 |
| `Pinned` | `ClothPBDParticle` | `bool Pinned` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 40 |
| `Pinned` | `ClothParticle` | `int Pinned` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 71 |
| `Pinned` | `PBDParticle` | `bool Pinned` | `YamaEngine/Physics/PBDSolver.cs` | 42 |
| `Pinned` | `RopeNode` | `bool Pinned` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 32 |
| `Pinned` | `SoftBodyParticle` | `bool Pinned` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 23 |
| `PinnedPosition` | `ClothPBDParticle` | `Vector3 PinnedPosition` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 41 |
| `PinnedPosition` | `RopeNode` | `Vector3 PinnedPosition` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 33 |
| `PinnedPosition` | `SoftParticle` | `Vector3 PinnedPosition` | `YamaEngine/Physics/SoftBodySystem.cs` | 38 |
| `Pitch` | `ThirdPersonFollowCamera` | `float Pitch` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2465 |
| `PlaneNormal` | `BodyDebugData` | `Vector3 PlaneNormal` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2222 |
| `PlaneShape` | `PlaneShape` | `PlaneShape(Vector3 normal)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1376 |
| `PlaneShape` | `PlaneShape` | `PlaneShape(float a, float b, float c)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1377 |
| `PlatformerCharacter` | `CharacterPresets` | `static CharacterConfig PlatformerCharacter` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1777 |
| `Point` | `CCDHit` | `PhysicsVector3 Point` | `YamaEngine/Physics/CCDSystem.cs` | 60 |
| `Point` | `CharacterCollisionInfo` | `Vector3 Point` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 279 |
| `Point` | `ContactDebugData` | `Vector3 Point` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2232 |
| `Point` | `ContactPoint` | `Vector3 Point` | `YamaEngine/Physics/CollisionSolverReal.cs` | 61 |
| `Point` | `FractureRequest` | `Vector3 Point` | `YamaEngine/Physics/DestructibleSystem.cs` | 73 |
| `Point` | `ParticleContact` | `Vector3 Point` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 170 |
| `Point` | `RagdollContact` | `Vector3 Point` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 727 |
| `Point` | `RaycastHitData` | `PhysicsVector3 Point` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1860 |
| `Point` | `RaycastHitEx` | `Vector3 Point` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 29 |
| `Point` | `RaycastResult` | `Vector3 Point` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1249 |
| `Point0` | `NarrowphaseContactManifold` | `ManifoldPoint Point0` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 45 |
| `Point1` | `NarrowphaseContactManifold` | `ManifoldPoint Point1` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 46 |
| `Point2` | `NarrowphaseContactManifold` | `ManifoldPoint Point2` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 47 |
| `Point3` | `NarrowphaseContactManifold` | `ManifoldPoint Point3` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 48 |
| `PointA` | `CapsuleShapeData` | `PhysicsVector3 PointA` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1590 |
| `PointA` | `ClothCollider` | `Vector3 PointA` | `YamaEngine/Physics/UnityClothSystem.cs` | 94 |
| `PointB` | `CapsuleShapeData` | `PhysicsVector3 PointB` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1591 |
| `PointB` | `ClothCollider` | `Vector3 PointB` | `YamaEngine/Physics/UnityClothSystem.cs` | 97 |
| `PointConstraint` | `PointConstraint` | `PointConstraint(int bodyA, int bodyB,` | `YamaEngine/Physics/CollisionSolverReal.cs` | 615 |
| `PointCount` | `NarrowphaseContactManifold` | `int PointCount` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 44 |
| `PointInAABB` | `ShapeQuery` | `static bool PointInAABB(Vector3 point, Vector3 min, Vector3 max)` | `YamaEngine/Physics/ShapeDatabase.cs` | 786 |
| `PointJoint` | `PointJoint` | `PointJoint(RigidBody bodyA, RigidBody bodyB,` | `YamaEngine/Physics/ConstraintSystem.cs` | 1157 |
| `Points` | `ContactManifold` | `List<ContactPoint> Points = new List<ContactPoint>()` | `YamaEngine/Physics/CollisionSolverReal.cs` | 125 |
| `Points` | `FlagPhysics` | `Vector3[] Points` | `YamaEngine/Physics/WindFieldSystem.cs` | 1024 |
| `Points` | `MagneticFieldLine` | `Vector3[] Points` | `YamaEngine/Physics/MagnetismSystem.cs` | 762 |
| `Points` | `NativeContactManifold` | `NativeContactPoint[]? Points` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 160 |
| `Pole` | `MagneticSource` | `MagneticPole Pole = MagneticPole.Dipole` | `YamaEngine/Physics/MagnetismSystem.cs` | 63 |
| `Poly6` | `SPHKernel` | `static float Poly6(float rSquared, float h)` | `YamaEngine/Physics/FluidParticleSystem.cs` | 80 |
| `Poly6Kernel` | `FluidSimulationSystem` | `float Poly6Kernel(float rSquared)` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 440 |
| `PosA` | `CollisionPair` | `Vector3 PosA` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 272 |
| `PosA` | `CollisionQueryInput` | `Vector3 PosA` | `YamaEngine/Physics/CollisionDispatcher.cs` | 77 |
| `PosA` | `ContactConstraint` | `Vector3 PosA` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 341 |
| `PosB` | `CollisionPair` | `Vector3 PosB` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 274 |
| `PosB` | `CollisionQueryInput` | `Vector3 PosB` | `YamaEngine/Physics/CollisionDispatcher.cs` | 81 |
| `PosB` | `ContactConstraint` | `Vector3 PosB` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 342 |
| `Position` | `BodyDebugData` | `Vector3 Position` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2196 |
| `Position` | `BodyDesc` | `Vector3 Position` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1194 |
| `Position` | `BodySlot` | `Vector3 Position` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 128 |
| `Position` | `BuoyancyForceField` | `Vector3 Position` | `YamaEngine/Physics/BuoyancySystem.cs` | 339 |
| `Position` | `CharacterController` | `Vector3 Position` | `YamaEngine/Physics/CharacterController.cs` | 175 |
| `Position` | `CharacterControllerReal` | `PhysicsVector3 Position` | `YamaEngine/Physics/CharacterControllerReal.cs` | 173 |
| `Position` | `CharacterControllerSystem` | `Vector3 Position` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 507 |
| `Position` | `CharacterDebugInfo` | `Vector3 Position` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2038 |
| `Position` | `CharacterEvent` | `Vector3 Position` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1993 |
| `Position` | `CharacterInputFrame` | `Vector3 Position` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2386 |
| `Position` | `CharacterOutput` | `Vector3 Position` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 399 |
| `Position` | `CharacterStateSnapshot` | `readonly Vector3 Position` | `YamaEngine/Physics/CharacterController.cs` | 101 |
| `Position` | `CharacterStateSnapshotNetwork` | `Vector3 Position` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2307 |
| `Position` | `ClothPBDParticle` | `Vector3 Position` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 34 |
| `Position` | `ClothParticle` | `Vector3 Position` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 63 |
| `Position` | `ClothParticleEx` | `Vector3 Position` | `YamaEngine/Physics/UnityClothSystem.cs` | 29 |
| `Position` | `ContactPoint` | `PhysicsVector3 Position` | `YamaEngine/Physics/CollisionSolverReal.cs` | 32 |
| `Position` | `DebrisParticle` | `Vector3 Position` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 672 |
| `Position` | `DebugVertex` | `Vector3 Position` | `YamaEngine/Physics/PhysicsDebugger.cs` | 150 |
| `Position` | `EnhancedPhysicsBody` | `Vector3 Position` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 40 |
| `Position` | `FluidParticle` | `PhysicsVector3 Position` | `YamaEngine/Physics/FluidParticleSystem.cs` | 32 |
| `Position` | `FoamParticle` | `Vector3 Position` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 54 |
| `Position` | `Fragment` | `Vector3 Position` | `YamaEngine/Physics/DestructionSystem.cs` | 43 |
| `Position` | `MagneticSource` | `Vector3 Position` | `YamaEngine/Physics/MagnetismSystem.cs` | 60 |
| `Position` | `NativeBodyCreationSettings` | `NativeVec3 Position` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 111 |
| `Position` | `NativeContactPoint` | `NativeVec3 Position` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 167 |
| `Position` | `NativeRaycastResult` | `NativeVec3 Position` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 136 |
| `Position` | `PBDParticle` | `Vector3 Position` | `YamaEngine/Physics/PBDSolver.cs` | 36 |
| `Position` | `ParticleEmitterConfig` | `Vector3 Position` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 133 |
| `Position` | `PhysicsBinaryReader` | `long Position` | `YamaEngine/Physics/PhysicsSerialization.cs` | 539 |
| `Position` | `PhysicsBodyInfo` | `Vector3 Position` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2248 |
| `Position` | `PhysicsTransform` | `PhysicsVector3 Position` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 754 |
| `Position` | `RagdollBone` | `Vector3 Position` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 149 |
| `Position` | `RaycastHit` | `Vector3 Position` | `YamaEngine/Physics/PhysXIntegration.cs` | 138 |
| `Position` | `RigidBody` | `PhysicsVector3 Position` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 39 |
| `Position` | `RigidColliderProxy` | `Vector3 Position` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 75 |
| `Position` | `RigidbodyComponent` | `Vector3 Position` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 215 |
| `Position` | `RopeNode` | `Vector3 Position` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 28 |
| `Position` | `SPHFluidParticle` | `Vector3 Position` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 51 |
| `Position` | `SelectedBodyInfo` | `Vector3 Position` | `YamaEngine/Physics/PhysicsDebugger.cs` | 337 |
| `Position` | `SerializedBody` | `Vector3 Position` | `YamaEngine/Physics/PhysicsSerialization.cs` | 274 |
| `Position` | `ShipPhysics` | `Vector3 Position` | `YamaEngine/Physics/BuoyancySystem.cs` | 1071 |
| `Position` | `SoftBodyParticle` | `Vector3 Position` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 17 |
| `Position` | `SoftParticle` | `Vector3 Position` | `YamaEngine/Physics/SoftBodySystem.cs` | 30 |
| `Position` | `ThirdPersonFollowCamera` | `Vector3 Position` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2458 |
| `Position` | `UnityCharacterController` | `Vector3 Position` | `YamaEngine/Physics/UnityCharacterController.cs` | 157 |
| `Position` | `UnityCharacterState` | `Vector3 Position` | `YamaEngine/Physics/UnityCharacterController.cs` | 97 |
| `Position` | `VegetationWindData` | `Vector3 Position` | `YamaEngine/Physics/WindFieldSystem.cs` | 941 |
| `Position` | `WaterSoundEvent` | `Vector3 Position` | `YamaEngine/Physics/BuoyancySystem.cs` | 1294 |
| `Position` | `WindVisualizationData` | `Vector3 Position` | `YamaEngine/Physics/WindFieldSystem.cs` | 928 |
| `Position` | `WindZone` | `Vector3 Position` | `YamaEngine/Physics/WindFieldSystem.cs` | 75 |
| `PositionConstraintSolver` | `PositionConstraintSolver` | `PositionConstraintSolver(SolverSettings settings)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 487 |
| `PositionCorrectionFactor` | `StabilityParams` | `float PositionCorrectionFactor` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1349 |
| `PositionIterations` | `PhysXWorld` | `int PositionIterations` | `YamaEngine/Physics/PhysXIntegration.cs` | 187 |
| `PositionIterations` | `PhysicsWorldConfig` | `int PositionIterations` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 58 |
| `PositionIterations` | `PhysicsWorldV2Settings` | `int PositionIterations = 3` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 47 |
| `PositionIterations` | `SolverSettings` | `int PositionIterations` | `YamaEngine/Physics/CollisionSolverReal.cs` | 203 |
| `PositionSlop` | `StabilityParams` | `float PositionSlop` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1351 |
| `Positions` | `BroadphaseJob` | `Vector3[] Positions = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 225 |
| `Positions` | `IntegrateIslandJob` | `Vector3[] Positions` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 154 |
| `Positions` | `IntegratePositionJob` | `Vector3[] Positions = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 504 |
| `Positions` | `ParticleData` | `Vector3[] Positions` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 196 |
| `Positions` | `PipelineStats` | `ReadOnlySpan<Vector3> Positions` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1537 |
| `Positions` | `RagdollSnapshot` | `Vector3[] Positions` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 2042 |
| `Positions` | `UpdateAabbJob` | `Vector3[] Positions = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 422 |
| `Precision` | `CcdConfig` | `float Precision = 0.9f` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 61 |
| `PredictStep` | `PredictCorrectState` | `void PredictStep(` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1448 |
| `PredictedAngularVelocity` | `PredictCorrectState` | `Vector3 PredictedAngularVelocity` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1440 |
| `PredictedOrientation` | `PredictCorrectState` | `Quaternion PredictedOrientation` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1438 |
| `PredictedPosition` | `PBDParticle` | `Vector3 PredictedPosition` | `YamaEngine/Physics/PBDSolver.cs` | 37 |
| `PredictedPosition` | `PredictCorrectState` | `Vector3 PredictedPosition` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1437 |
| `PredictedVelocity` | `PredictCorrectState` | `Vector3 PredictedVelocity` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1439 |
| `PresetToRadians` | `SmartEdgeFilterSettings` | `static float PresetToRadians(EdgeFilterPreset preset)` | `YamaEngine/Physics/Innovations/SmartEdgeFilterSettings.cs` | 29 |
| `Pressure` | `FluidParticle` | `float Pressure` | `YamaEngine/Physics/FluidParticleSystem.cs` | 41 |
| `Pressure` | `SPHFluidParticle` | `float Pressure` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 56 |
| `PressureConstant` | `SoftBodyPhysicsSystem` | `float PressureConstant` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 114 |
| `PressureRestVolume` | `SoftBodyPhysicsSystem` | `float PressureRestVolume` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 115 |
| `PrevPosition` | `ClothParticle` | `Vector3 PrevPosition` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 65 |
| `PreviousPosition` | `ClothPBDParticle` | `Vector3 PreviousPosition` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 35 |
| `PreviousPosition` | `ClothParticleEx` | `Vector3 PreviousPosition` | `YamaEngine/Physics/UnityClothSystem.cs` | 32 |
| `PreviousPosition` | `RopeNode` | `Vector3 PreviousPosition` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 29 |
| `PrimitiveCount` | `DebugSnapshot` | `int PrimitiveCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2304 |
| `PrimitiveCount` | `PhysicsDebugger` | `int PrimitiveCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 403 |
| `Primitives` | `DebugSnapshot` | `DebugPrimitive[]? Primitives` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2307 |
| `Priority` | `BroadphaseJob` | `JobPriority Priority` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 232 |
| `Priority` | `CollisionPair` | `JobPriority Priority` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 284 |
| `Priority` | `ContactConstraint` | `JobPriority Priority` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 362 |
| `Priority` | `IntegrateIslandJob` | `JobPriority Priority` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 166 |
| `Priority` | `IntegratePositionJob` | `JobPriority Priority` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 512 |
| `Priority` | `IntegrateVelocityJob` | `JobPriority Priority` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 476 |
| `Priority` | `ParallelForJob` | `readonly JobPriority Priority` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 130 |
| `Priority` | `SimpleActionJob` | `JobPriority Priority` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1734 |
| `Priority` | `SleepCheckJob` | `JobPriority Priority` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 560 |
| `Priority` | `UpdateAabbJob` | `JobPriority Priority` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 432 |
| `ProfileEntry` | `ProfileEntry` | `ProfileEntry(string name, ProfileSectionType type)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 75 |
| `ProfileScope` | `ProfileScope` | `ProfileScope(PhysicsProfiler profiler, string name, ProfileSectionType type)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 176 |
| `Progress` | `CookingProgressEventArgs` | `float Progress` | `YamaEngine/Physics/CollisionBaker.cs` | 1646 |
| `Project` | `CollisionPBDConstraint` | `void Project(PBDParticle[] particles, float stiffnessScale)` | `YamaEngine/Physics/PBDSolver.cs` | 145 |
| `Project` | `DistancePBDConstraint` | `void Project(PBDParticle[] particles, float stiffnessScale)` | `YamaEngine/Physics/PBDSolver.cs` | 102 |
| `Project` | `PhysicsVector3` | `PhysicsVector3 Project(PhysicsVector3 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 145 |
| `Project` | `ShapeMatchingPBDConstraint` | `void Project(PBDParticle[] particles, float stiffnessScale)` | `YamaEngine/Physics/PBDSolver.cs` | 269 |
| `Project` | `VolumePBDConstraint` | `void Project(PBDParticle[] particles, float stiffnessScale)` | `YamaEngine/Physics/PBDSolver.cs` | 196 |
| `ProjectPosition` | `PositionConstraintSolver` | `static void ProjectPosition(` | `YamaEngine/Physics/CollisionSolverReal.cs` | 551 |
| `PropellerRpm` | `ShipConfig` | `float PropellerRpm` | `YamaEngine/Physics/BuoyancySystem.cs` | 1038 |
| `PropellerRpm` | `ShipPhysics` | `float PropellerRpm` | `YamaEngine/Physics/BuoyancySystem.cs` | 1076 |
| `PropellerThrust` | `ShipConfig` | `float PropellerThrust = 5000f` | `YamaEngine/Physics/BuoyancySystem.cs` | 1037 |
| `PruneOldContacts` | `ContactManifold` | `void PruneOldContacts(float maxAge)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 151 |
| `PulleyConstraint` | `PulleyConstraint` | `PulleyConstraint(int bodyA, int bodyB,` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1291 |
| `PushForce` | `CharacterConfig` | `float PushForce` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 167 |
| `PushMass` | `CharacterControllerConfig` | `float PushMass` | `YamaEngine/Physics/CharacterControllerReal.cs` | 69 |
| `PutToSleep` | `PhysXWorld` | `void PutToSleep(IntPtr actor)` | `YamaEngine/Physics/PhysXIntegration.cs` | 422 |
| `PxActorTypeFlagRigidDynamic` | `PhysXNative` | `const uint PxActorTypeFlagRigidDynamic = 1 << 1` | `YamaEngine/Physics/PhysXIntegration.cs` | 118 |
| `PxActorTypeFlagRigidStatic` | `PhysXNative` | `const uint PxActorTypeFlagRigidStatic = 1 << 2` | `YamaEngine/Physics/PhysXIntegration.cs` | 119 |
| `PxForceModeAcceleration` | `PhysXNative` | `const uint PxForceModeAcceleration = 3` | `YamaEngine/Physics/PhysXIntegration.cs` | 123 |
| `PxForceModeForce` | `PhysXNative` | `const uint PxForceModeForce = 0` | `YamaEngine/Physics/PhysXIntegration.cs` | 120 |
| `PxForceModeImpulse` | `PhysXNative` | `const uint PxForceModeImpulse = 1` | `YamaEngine/Physics/PhysXIntegration.cs` | 121 |
| `PxForceModeVelocityChange` | `PhysXNative` | `const uint PxForceModeVelocityChange = 2` | `YamaEngine/Physics/PhysXIntegration.cs` | 122 |
| `PxHitFlagDefault` | `PhysXNative` | `const uint PxHitFlagDefault = PxHitFlagPosition \| PxHitFlagNormal \| PxHitFlagDistance` | `YamaEngine/Physics/PhysXIntegration.cs` | 131 |
| `PxHitFlagDistance` | `PhysXNative` | `const uint PxHitFlagDistance = 1 << 2` | `YamaEngine/Physics/PhysXIntegration.cs` | 130 |
| `PxHitFlagNormal` | `PhysXNative` | `const uint PxHitFlagNormal = 1 << 1` | `YamaEngine/Physics/PhysXIntegration.cs` | 129 |
| `PxHitFlagPosition` | `PhysXNative` | `const uint PxHitFlagPosition = 1 << 0` | `YamaEngine/Physics/PhysXIntegration.cs` | 128 |
| `PxRigidBodyFlagKinematic` | `PhysXNative` | `const uint PxRigidBodyFlagKinematic = 1 << 0` | `YamaEngine/Physics/PhysXIntegration.cs` | 127 |
| `PxShapeFlagSceneQueryShape` | `PhysXNative` | `const uint PxShapeFlagSceneQueryShape = 1 << 1` | `YamaEngine/Physics/PhysXIntegration.cs` | 125 |
| `PxShapeFlagSimulationShape` | `PhysXNative` | `const uint PxShapeFlagSimulationShape = 1 << 0` | `YamaEngine/Physics/PhysXIntegration.cs` | 124 |
| `PxShapeFlagTriggerShape` | `PhysXNative` | `const uint PxShapeFlagTriggerShape = 1 << 2` | `YamaEngine/Physics/PhysXIntegration.cs` | 126 |
| `QuadraticDrag` | `DragForce` | `float QuadraticDrag` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 645 |
| `Quaternion` | `NativeQuat` | `static implicit operator Quaternion(NativeQuat q)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 78 |
| `Quaternion` | `PhysicsQuaternion` | `static implicit operator Quaternion(PhysicsQuaternion q)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 342 |
| `Query` | `DynamicAABBTree` | `void Query(AABBShape aabb, Action<int, object> callback)` | `YamaEngine/Physics/BroadphaseReal.cs` | 130 |
| `Query` | `DynamicBVH` | `void Query(Frustum f, List<int> r)` | `YamaEngine/Physics/PhysicsSystem.cs` | 80 |
| `Query` | `ParticleSpatialGrid` | `void Query(Vector3 position, float radius, List<int> results)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 454 |
| `Query` | `SpatialHashGrid` | `void Query(AABBShape aabb, Action<int> callback)` | `YamaEngine/Physics/BroadphaseReal.cs` | 820 |
| `QueryAABB` | `BroadphaseSystem` | `List<int> QueryAABB(Vector3 min, Vector3 max)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 313 |
| `QueryAABB` | `BroadphaseSystem` | `void QueryAABB(AABB aabb, List<int> results)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 842 |
| `QueryAABB` | `BroadphaseSystem` | `void QueryAABB(AABB aabb, List<int> results)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 937 |
| `QueryAABB` | `BroadphaseSystem` | `void QueryAABB(AABB aabb, List<int> results)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 1030 |
| `QueryAABB` | `BroadphaseSystem` | `void QueryAABB(AABB aabb, List<int> results)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 1179 |
| `QueryAABB` | `FieldQuery` | `List<uint> QueryAABB(Vector3 min, Vector3 max)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 520 |
| `QueryAABB` | `SpatialHash` | `List<int> QueryAABB(Vector3 min, Vector3 max)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1276 |
| `QueryMultiple` | `DynamicAABBTree` | `void QueryMultiple(AABBShape[] aabbs, Action<int, object> callback)` | `YamaEngine/Physics/BroadphaseReal.cs` | 158 |
| `QueryNearby` | `SpatialHash` | `List<int> QueryNearby(Vector3 position, int radius = 1)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1249 |
| `QueryNeighbors` | `ParticleSpatialGrid` | `void QueryNeighbors(Vector3 position, List<int> results)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 477 |
| `QueryOverlap` | `DynamicBVH` | `void QueryOverlap(AABB b, List<int> r)` | `YamaEngine/Physics/PhysicsSystem.cs` | 92 |
| `QueryOverlapPairs` | `SpatialHashGrid` | `List<(int a, int b)> QueryOverlapPairs()` | `YamaEngine/Physics/BroadphaseReal.cs` | 849 |
| `QueryPairs` | `BroadphaseSystem` | `void QueryPairs(List<CandidatePair> results)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 792 |
| `QueryPairs` | `BroadphaseSystem` | `void QueryPairs(List<CandidatePair> results)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 915 |
| `QueryPairs` | `BroadphaseSystem` | `void QueryPairs(List<CandidatePair> results)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 1011 |
| `QueryPairs` | `BroadphaseSystem` | `void QueryPairs(List<CandidatePair> results)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 1151 |
| `QueryRay` | `DynamicBVH` | `void QueryRay(Ray ray, List<int> r, float maxDist = float.MaxValue)` | `YamaEngine/Physics/PhysicsSystem.cs` | 86 |
| `QueryShape` | `FieldQuery` | `List<uint> QueryShape(ForceFieldShape shape)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 572 |
| `QuerySphere` | `FieldQuery` | `List<uint> QuerySphere(Vector3 center, float radius)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 549 |
| `QuickDrawBody` | `PhysicsDebugger` | `void QuickDrawBody(int bodyId, Vector3 pos, Quaternion rot,` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1825 |
| `RA` | `ConstraintSolver` | `Vector3 RA` | `YamaEngine/Physics/ConstraintSolver.cs` | 53 |
| `RA` | `ContactSolver` | `Vector3 RA` | `YamaEngine/Physics/ContactSolver.cs` | 48 |
| `RA` | `EnhancedContactSolverData` | `Vector3 RA` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 69 |
| `RB` | `ConstraintSolver` | `Vector3 RB` | `YamaEngine/Physics/ConstraintSolver.cs` | 54 |
| `RB` | `ContactSolver` | `Vector3 RB` | `YamaEngine/Physics/ContactSolver.cs` | 49 |
| `RB` | `EnhancedContactSolverData` | `Vector3 RB` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 70 |
| `RPM` | `WheelComponent` | `float RPM` | `YamaEngine/Physics/VehiclePhysics.cs` | 279 |
| `RadialFracture` | `DestructionSystem` | `List<Fragment> RadialFracture(Vector3[] sourceVertices, int[] sourceIndices,` | `YamaEngine/Physics/DestructionSystem.cs` | 135 |
| `RadialOutward` | `ForceField` | `bool RadialOutward` | `YamaEngine/Physics/PhysicsField.cs` | 320 |
| `RadialOutward` | `ForceFieldComponent` | `bool RadialOutward` | `YamaEngine/Physics/ForceFieldSystem.cs` | 333 |
| `RadialVectorField` | `RadialVectorField` | `RadialVectorField()` | `YamaEngine/Physics/PhysicsField.cs` | 584 |
| `RadiansToDegrees` | `SmartEdgeFilterSettings` | `static float RadiansToDegrees(float radians)` | `YamaEngine/Physics/Innovations/SmartEdgeFilterSettings.cs` | 38 |
| `Radius` | `BuoyancyForceField` | `float Radius` | `YamaEngine/Physics/BuoyancySystem.cs` | 340 |
| `Radius` | `CapsuleShape` | `float Radius` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1212 |
| `Radius` | `CapsuleShapeData` | `float Radius` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1592 |
| `Radius` | `CharacterControllerConfig` | `float Radius` | `YamaEngine/Physics/CharacterControllerReal.cs` | 45 |
| `Radius` | `CharacterSettings` | `float Radius = 0.3f` | `YamaEngine/Physics/CharacterController.cs` | 44 |
| `Radius` | `ClothCollider` | `float Radius` | `YamaEngine/Physics/UnityClothSystem.cs` | 91 |
| `Radius` | `ClothPBDParticle` | `float Radius` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 42 |
| `Radius` | `ColliderComponent` | `float Radius` | `YamaEngine/Physics/UnityColliderSystem.cs` | 59 |
| `Radius` | `CollisionShape` | `float Radius` | `YamaEngine/Physics/CollisionBaker.cs` | 131 |
| `Radius` | `EnhancedPhysicsBody` | `float Radius` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 48 |
| `Radius` | `ForceFieldShape` | `float Radius` | `YamaEngine/Physics/ForceFieldSystem.cs` | 105 |
| `Radius` | `PBDParticle` | `float Radius` | `YamaEngine/Physics/PBDSolver.cs` | 41 |
| `Radius` | `RagdollDebugDraw` | `float Radius` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1933 |
| `Radius` | `RealCapsuleShape` | `float Radius` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2406 |
| `Radius` | `RealSphereShape` | `float Radius` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2175 |
| `Radius` | `RopeNode` | `float Radius` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 34 |
| `Radius` | `SoftBodyParticle` | `float Radius` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 22 |
| `Radius` | `SphereShape` | `float Radius` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1080 |
| `Radius` | `SphereShapeData` | `float Radius` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1579 |
| `Radius` | `UnityCharacterSettings` | `float Radius = 0.3f` | `YamaEngine/Physics/UnityCharacterController.cs` | 30 |
| `Radius` | `Wheel` | `float Radius` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 32 |
| `Radius` | `WheelComponent` | `float Radius` | `YamaEngine/Physics/VehiclePhysics.cs` | 258 |
| `Radius` | `ZoneEffect` | `float Radius` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2108 |
| `RagdollController` | `RagdollController` | `RagdollController(RagdollInstance instance)` | `YamaEngine/Physics/RagdollSystem.cs` | 614 |
| `RagdollInstance` | `RagdollInstance` | `RagdollInstance(RagdollConfig config, int entityId)` | `YamaEngine/Physics/RagdollSystem.cs` | 124 |
| `RagdollPhysicsSystem` | `RagdollPhysicsSystem` | `RagdollPhysicsSystem(RagdollConfig config)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 797 |
| `Rain` | `ParticleEffectPresets` | `static ParticleEmitterConfig Rain` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1228 |
| `Range` | `MagneticSource` | `float Range = float.MaxValue; // 影响范围` | `YamaEngine/Physics/MagnetismSystem.cs` | 65 |
| `Ratio` | `GearConstraint` | `float Ratio` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1242 |
| `Ratio` | `PulleyConstraint` | `float Ratio = 1.0f` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1288 |
| `RayAABB` | `ShapeQuery` | `static bool RayAABB(Vector3 origin, Vector3 direction, Vector3 min, Vector3 max,` | `YamaEngine/Physics/ShapeDatabase.cs` | 810 |
| `RayMesh` | `CollisionUtils` | `static bool RayMesh(Ray r, Vector3[] verts, int[] indices, out float t, out int tri)` | `YamaEngine/Physics/PhysicsSystem.cs` | 132 |
| `RayTriangle` | `CollisionUtils` | `static bool RayTriangle(Ray r, Vector3 v0, Vector3 v1, Vector3 v2, out float t)` | `YamaEngine/Physics/PhysicsSystem.cs` | 123 |
| `Raycast` | `AABB` | `bool Raycast(Vector3 origin, Vector3 dir, out float tmin)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 110 |
| `Raycast` | `BoxShape` | `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1168 |
| `Raycast` | `BroadphaseSystem` | `bool Raycast(List<BodySlot> bodies, ShapeDatabase shapes,` | `YamaEngine/Physics/BroadphaseSystem.cs` | 367 |
| `Raycast` | `CapsuleShape` | `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1256 |
| `Raycast` | `ChildShape` | `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1703 |
| `Raycast` | `ConvexHullShape` | `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1468 |
| `Raycast` | `DynamicAABBTree` | `void Raycast(PhysicsVector3 origin, PhysicsVector3 direction, float maxDistance,` | `YamaEngine/Physics/BroadphaseReal.cs` | 167 |
| `Raycast` | `GJK` | `static bool Raycast(` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1152 |
| `Raycast` | `HeightfieldShape` | `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1796 |
| `Raycast` | `MeshTriangle` | `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1560 |
| `Raycast` | `PhysXWorld` | `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, out RaycastHit hit)` | `YamaEngine/Physics/PhysXIntegration.cs` | 382 |
| `Raycast` | `PhysicsEngineEnhanced` | `RayHitEnhanced? Raycast(Vector3 origin, Vector3 direction, float maxDist = float.MaxValue)` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 489 |
| `Raycast` | `PhysicsWorld` | `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | `YamaEngine/Physics/PhysicsWorld.cs` | 423 |
| `Raycast` | `PhysicsWorldReal` | `bool Raycast(PhysicsVector3 origin, PhysicsVector3 direction, float maxDistance,` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 629 |
| `Raycast` | `PhysicsWorldStats` | `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, out RaycastResult result)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1043 |
| `Raycast` | `PlaneShape` | `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1390 |
| `Raycast` | `RaycastSystem` | `RaycastHitEx Raycast(` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 142 |
| `Raycast` | `ShapeDatabase` | `bool Raycast(ShapeId id, Vector3 origin, Vector3 direction, float maxDistance,` | `YamaEngine/Physics/ShapeDatabase.cs` | 330 |
| `Raycast` | `ShapeDatabase` | `bool Raycast(ShapeId id, Vector3 origin, Vector3 direction, float maxDistance,` | `YamaEngine/Physics/ShapeDatabase.cs` | 340 |
| `Raycast` | `SphereShape` | `bool Raycast(Vector3 origin, Vector3 direction, float maxDistance,` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1104 |
| `RaycastAABB` | `Raycast` | `static bool RaycastAABB(PhysicsVector3 origin, PhysicsVector3 direction,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1889 |
| `RaycastAll` | `BroadphaseSystem` | `List<int> RaycastAll(Vector3 origin, Vector3 dir, float maxDist)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 336 |
| `RaycastAll` | `RaycastSystem` | `List<RaycastHitEx> RaycastAll(` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 180 |
| `RaycastAny` | `RaycastSystem` | `bool RaycastAny(` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 220 |
| `RaycastBatch` | `RaycastSystem` | `RaycastHitEx[] RaycastBatch(` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 359 |
| `RaycastCapsule` | `Raycast` | `static bool RaycastCapsule(PhysicsVector3 origin, PhysicsVector3 direction,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2023 |
| `RaycastColor` | `DebugDrawConfig` | `Vector4 RaycastColor = DebugColors.Cyan` | `YamaEngine/Physics/PhysicsDebugger.cs` | 246 |
| `RaycastConvexMesh` | `Raycast` | `static bool RaycastConvexMesh(PhysicsVector3 origin, PhysicsVector3 direction,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1971 |
| `RaycastHeightField` | `Raycast` | `static bool RaycastHeightField(PhysicsVector3 origin, PhysicsVector3 direction,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2062 |
| `RaycastHitColor` | `DebugDrawConfig` | `Vector4 RaycastHitColor = DebugColors.Red` | `YamaEngine/Physics/PhysicsDebugger.cs` | 247 |
| `RaycastMulti` | `PhysicsWorld` | `int RaycastMulti(Vector3 origin, Vector3 direction, float maxDistance,` | `YamaEngine/Physics/PhysicsWorld.cs` | 433 |
| `RaycastOBB` | `Raycast` | `static bool RaycastOBB(PhysicsVector3 origin, PhysicsVector3 direction,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1920 |
| `RaycastSphere` | `Raycast` | `static bool RaycastSphere(PhysicsVector3 origin, PhysicsVector3 direction,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1871 |
| `RaycastSurface` | `BuoyancySystem` | `bool RaycastSurface(Vector3 origin, Vector3 direction, float maxDistance, out Vector3 hitPoint)` | `YamaEngine/Physics/BuoyancySystem.cs` | 955 |
| `RaycastTriangle` | `Raycast` | `static bool RaycastTriangle(PhysicsVector3 origin, PhysicsVector3 direction,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1947 |
| `ReactivateOnShift` | `OriginShiftCoordinator` | `bool ReactivateOnShift` | `YamaEngine/Physics/Innovations/OriginShiftCoordinator.cs` | 27 |
| `ReadBool` | `PhysicsBinaryReader` | `bool ReadBool()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 552 |
| `ReadByte` | `PhysicsBinaryReader` | `byte ReadByte()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 550 |
| `ReadByteArray` | `PhysicsBinaryReader` | `byte[]? ReadByteArray()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 644 |
| `ReadDouble` | `PhysicsBinaryReader` | `double ReadDouble()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 560 |
| `ReadFloatArray` | `PhysicsBinaryReader` | `float[]? ReadFloatArray()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 594 |
| `ReadInt16` | `PhysicsBinaryReader` | `short ReadInt16()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 553 |
| `ReadInt32` | `PhysicsBinaryReader` | `int ReadInt32()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 555 |
| `ReadInt64` | `PhysicsBinaryReader` | `long ReadInt64()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 557 |
| `ReadIntArray` | `PhysicsBinaryReader` | `int[]? ReadIntArray()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 610 |
| `ReadMatrix4x4` | `PhysicsBinaryReader` | `Matrix4x4 ReadMatrix4x4()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 572 |
| `ReadQuaternion` | `PhysicsBinaryReader` | `Quaternion ReadQuaternion()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 569 |
| `ReadSByte` | `PhysicsBinaryReader` | `sbyte ReadSByte()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 551 |
| `ReadSingle` | `PhysicsBinaryReader` | `float ReadSingle()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 559 |
| `ReadString` | `PhysicsBinaryReader` | `string? ReadString()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 581 |
| `ReadStringDict` | `PhysicsBinaryReader` | `Dictionary<string, string> ReadStringDict()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 656 |
| `ReadUInt16` | `PhysicsBinaryReader` | `ushort ReadUInt16()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 554 |
| `ReadUInt32` | `PhysicsBinaryReader` | `uint ReadUInt32()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 556 |
| `ReadUInt64` | `PhysicsBinaryReader` | `ulong ReadUInt64()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 558 |
| `ReadVector2` | `PhysicsBinaryReader` | `Vector2 ReadVector2()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 562 |
| `ReadVector3` | `PhysicsBinaryReader` | `Vector3 ReadVector3()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 564 |
| `ReadVector3Array` | `PhysicsBinaryReader` | `Vector3[]? ReadVector3Array()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 626 |
| `ReadVector4` | `PhysicsBinaryReader` | `Vector4 ReadVector4()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 566 |
| `ReadbackParticles` | `ClothGPUSimulator` | `void ReadbackParticles(ClothParticle[] dst)` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 563 |
| `RealBoxShape` | `RealBoxShape` | `RealBoxShape(PhysicsVector3 halfExtents)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2204 |
| `RealCapsuleShape` | `RealCapsuleShape` | `RealCapsuleShape(float radius, float halfHeight)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2409 |
| `RealPlaneShape` | `RealPlaneShape` | `RealPlaneShape(PhysicsVector3 normal, float distance)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2457 |
| `RealSphereShape` | `RealSphereShape` | `RealSphereShape(float radius)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2177 |
| `RearAxleDistance` | `SteeringSystem` | `float RearAxleDistance = 1.5f` | `YamaEngine/Physics/VehiclePhysics.cs` | 638 |
| `Rebuild` | `FieldQuery` | `void Rebuild(IEnumerable<(uint bodyId, Vector3 position)> bodies)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 419 |
| `Record` | `CharacterStateHistory` | `void Record(CharacterControllerSystem controller, int sequence, float timestamp)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2332 |
| `Record` | `ProfileEntry` | `void Record(double timeMs)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 83 |
| `RecordCommand` | `PhysicsDebugger` | `void RecordCommand(string command, params object[] args)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1933 |
| `RecordEvent` | `ContinuousCollisionDetector` | `void RecordEvent(CcdEvent evt)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 745 |
| `RecordEvents` | `CcdConfig` | `bool RecordEvents = true` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 85 |
| `RecordFrame` | `CharacterInputRecorder` | `void RecordFrame(CharacterInput input, Vector3 pos, Quaternion ori, float dt)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2412 |
| `RecordSection` | `PhysicsProfiler` | `void RecordSection(string name, ProfileSectionType type, double timeMs)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 292 |
| `ReduceIterations` | `TuningAdvice` | `bool ReduceIterations` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1577 |
| `ReduceSubsteps` | `TuningAdvice` | `bool ReduceSubsteps` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1582 |
| `ReferenceRotation` | `RagdollJoint` | `Quaternion ReferenceRotation = Quaternion.Identity` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 417 |
| `Reflect` | `PhysicsVector3` | `PhysicsVector3 Reflect(PhysicsVector3 normal)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 137 |
| `ReflectionStrength` | `EnhancedFluidSystem` | `float ReflectionStrength` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 348 |
| `RefractionStrength` | `EnhancedFluidSystem` | `float RefractionStrength` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 347 |
| `RegionSize` | `MagneticSource` | `Vector3 RegionSize = Vector3.One;       // 对FieldRegion` | `YamaEngine/Physics/MagnetismSystem.cs` | 69 |
| `Register` | `ChunkState` | `void Register(int entityId, EditableMesh mesh,` | `YamaEngine/Physics/DestructibleSystem.cs` | 606 |
| `Register` | `PhysicsMaterialTable` | `void Register(string name, PhysicsMaterial material)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 520 |
| `Register` | `PhysicsRenderBridge` | `void Register(int bodyIndex, SceneObject sceneObject)` | `YamaEngine/Physics/PhysicsRenderBridge.cs` | 50 |
| `Register` | `PhysicsRenderBridge` | `void Register(int bodyIndex, PhysicsRenderTarget renderTarget)` | `YamaEngine/Physics/PhysicsRenderBridge.cs` | 61 |
| `Register` | `ShapeCollisionDispatcher` | `void Register(RealShapeType a, RealShapeType b, CollisionTest test)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2557 |
| `Register` | `ShapeDatabase` | `ShapeId Register(ICollisionShape shape, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 61 |
| `Register` | `SleepManager` | `void Register(int bodyId)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1710 |
| `Register` | `VehicleSimulationSystem` | `void Register(WheeledVehicleComponent vehicle)` | `YamaEngine/Physics/VehiclePhysics.cs` | 1151 |
| `RegisterAllPresets` | `PhysicsMaterialTable` | `void RegisterAllPresets()` | `YamaEngine/Physics/PhysicsMaterial.cs` | 581 |
| `RegisterBody` | `BuoyancySystem` | `void RegisterBody(BuoyantBody body)` | `YamaEngine/Physics/BuoyancySystem.cs` | 542 |
| `RegisterBody` | `BuoyancySystem` | `void RegisterBody(int bodyId, float mass, float volume, BuoyancyShapeType shapeType,` | `YamaEngine/Physics/BuoyancySystem.cs` | 550 |
| `RegisterBody` | `MagnetismSystem` | `void RegisterBody(MagneticBody body)` | `YamaEngine/Physics/MagnetismSystem.cs` | 375 |
| `RegisterBody` | `PhysicsOptimizationSystem` | `void RegisterBody(int bodyId, bool isImportant = false)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1042 |
| `RegisterBody` | `WindFieldSystem` | `void RegisterBody(WindAffectedBody body)` | `YamaEngine/Physics/WindFieldSystem.cs` | 541 |
| `RegisterBody` | `WindFieldSystem` | `void RegisterBody(int bodyId, float mass, float dragCoef, float frontalArea,` | `YamaEngine/Physics/WindFieldSystem.cs` | 547 |
| `RegisterBodyExtent` | `AdaptiveSubstepper` | `void RegisterBodyExtent(uint bodyId, float minExtent)` | `YamaEngine/Physics/Innovations/AdaptiveSubstepper.cs` | 37 |
| `RegisterChargedParticle` | `MagnetismSystem` | `void RegisterChargedParticle(int bodyId, float mass, float charge)` | `YamaEngine/Physics/MagnetismSystem.cs` | 411 |
| `RegisterDetector` | `CollisionDispatcher` | `void RegisterDetector(CollisionShapeType a, CollisionShapeType b, CollisionDetector detector)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 263 |
| `RegisterFerromagnetic` | `MagnetismSystem` | `void RegisterFerromagnetic(int bodyId, float mass, float volume, float multiplier = 1f)` | `YamaEngine/Physics/MagnetismSystem.cs` | 381 |
| `RegisterPermanentMagnet` | `MagnetismSystem` | `void RegisterPermanentMagnet(int bodyId, float mass, Vector3 magneticMoment, float multiplier = 1f)` | `YamaEngine/Physics/MagnetismSystem.cs` | 396 |
| `RegisterToManager` | `PhysicsFieldComponent` | `bool RegisterToManager` | `YamaEngine/Physics/PhysicsField.cs` | 1087 |
| `RelativeVelocity` | `CollisionEvent` | `Vector3 RelativeVelocity` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 67 |
| `RelaxationFactor` | `ConeTwistConstraint` | `float RelaxationFactor = 1.0f` | `YamaEngine/Physics/CollisionSolverReal.cs` | 933 |
| `RelaxationFactor` | `ConeTwistJoint` | `float RelaxationFactor` | `YamaEngine/Physics/ConstraintSystem.cs` | 945 |
| `RelaxationFactor` | `RagdollJoint` | `float RelaxationFactor = 1f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 441 |
| `RemainingBytes` | `PhysicsBinaryReader` | `long RemainingBytes` | `YamaEngine/Physics/PhysicsSerialization.cs` | 677 |
| `RemainingMotion` | `CharacterMoveResult` | `PhysicsVector3 RemainingMotion` | `YamaEngine/Physics/CharacterControllerReal.cs` | 96 |
| `Remove` | `CharacterControllerManager` | `bool Remove(int id)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1634 |
| `Remove` | `DynamicAABBTree` | `void Remove(int proxyId)` | `YamaEngine/Physics/BroadphaseReal.cs` | 101 |
| `Remove` | `DynamicBVH` | `void Remove(int id)` | `YamaEngine/Physics/PhysicsSystem.cs` | 69 |
| `Remove` | `ForceRegistry` | `void Remove(BodyHandle body, IForceGenerator generator)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 674 |
| `Remove` | `PhysicsMaterialTable` | `bool Remove(string name)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 533 |
| `Remove` | `RagdollManager` | `bool Remove(int id)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1866 |
| `Remove` | `ShapeContainer` | `bool Remove(ShapeInstance instance)` | `YamaEngine/Physics/ShapeDatabase.cs` | 931 |
| `Remove` | `SpatialHash` | `void Remove(int bodyId)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1235 |
| `Remove` | `SpatialHashGrid` | `void Remove(int objectId)` | `YamaEngine/Physics/BroadphaseReal.cs` | 798 |
| `RemoveAbsorbedParticles` | `FluidSimulationSystem` | `void RemoveAbsorbedParticles()` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 552 |
| `RemoveBody` | `PhysicsWorld` | `void RemoveBody(uint bodyId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 278 |
| `RemoveBody` | `PhysicsWorldReal` | `void RemoveBody(int bodyIndex)` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 216 |
| `RemoveBody` | `PhysicsWorldSystem` | `void RemoveBody(int i)` | `YamaEngine/Physics/PhysicsSystem.cs` | 188 |
| `RemoveBrokenJoints` | `JacobianSolver` | `int RemoveBrokenJoints()` | `YamaEngine/Physics/ConstraintSystem.cs` | 1356 |
| `RemoveConstraint` | `PhysicsWorldReal` | `void RemoveConstraint(Constraint constraint)` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 256 |
| `RemoveConstraint` | `PhysicsWorldStats` | `bool RemoveConstraint(int constraintId)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1023 |
| `RemoveContact` | `PersistentContactManager` | `bool RemoveContact(uint bodyA, uint bodyB)` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 136 |
| `RemoveEmitter` | `ParticlePhysicsSystem` | `bool RemoveEmitter(int emitterId)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 579 |
| `RemoveEntityBinding` | `PhysXWorld` | `void RemoveEntityBinding(int entityId)` | `YamaEngine/Physics/PhysXIntegration.cs` | 325 |
| `RemoveField` | `VelocityApplicationMode` | `bool RemoveField(IPhysicsField field)` | `YamaEngine/Physics/PhysicsField.cs` | 969 |
| `RemoveForceField` | `PhysicsWorldReal` | `void RemoveForceField(IForceField field)` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 270 |
| `RemoveFragment` | `DestructionSystem` | `void RemoveFragment(int idx)` | `YamaEngine/Physics/DestructionSystem.cs` | 459 |
| `RemoveFromGroup` | `ParticleGroupManager` | `bool RemoveFromGroup(int groupId, int particleIndex)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1364 |
| `RemoveGroup` | `ParticleGroupManager` | `bool RemoveGroup(int groupId)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1389 |
| `RemoveInvalidTriangles` | `EPAMesh` | `void RemoveInvalidTriangles()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1260 |
| `RemoveJoint` | `JacobianSolver` | `bool RemoveJoint(PhysicsJoint joint)` | `YamaEngine/Physics/ConstraintSystem.cs` | 1206 |
| `RemoveParticle` | `ParticlePhysicsSystem` | `void RemoveParticle(int idx)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 641 |
| `RemoveRigidBody` | `PhysicsScene` | `object RemoveRigidBody(params object[] __args)` | `YamaEngine/EngineSubsystemScaffold.cs` | 205 |
| `RemoveSimulator` | `UnityClothSystemManager` | `void RemoveSimulator(int entityId)` | `YamaEngine/Physics/UnityClothSystem.cs` | 597 |
| `RemoveSource` | `MagnetismSystem` | `bool RemoveSource(int sourceId)` | `YamaEngine/Physics/MagnetismSystem.cs` | 348 |
| `RemoveVertex` | `GJKSimplex` | `void RemoveVertex(int idx)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 833 |
| `RemoveWaterBody` | `BuoyancySystem` | `bool RemoveWaterBody(int waterId)` | `YamaEngine/Physics/BuoyancySystem.cs` | 466 |
| `RemoveWindZone` | `WindFieldSystem` | `bool RemoveWindZone(int zoneId)` | `YamaEngine/Physics/WindFieldSystem.cs` | 516 |
| `RemoveZone` | `CharacterZoneManager` | `void RemoveZone(ZoneEffect zone)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2125 |
| `RenderBuffer` | `PhysicsDebugger` | `IReadOnlyList<DebugPrimitive> RenderBuffer` | `YamaEngine/Physics/PhysicsDebugger.cs` | 407 |
| `RenderTargets` | `PhysicsDemoSetup` | `List<PhysicsRenderTarget> RenderTargets` | `YamaEngine/Physics/PhysicsDemoScene.cs` | 294 |
| `Renderer` | `ForceFieldSystemManager` | `ForceFieldRenderer Renderer` | `YamaEngine/Physics/ForceFieldSystem.cs` | 1199 |
| `RepairAllJoints` | `RagdollPhysicsSystem` | `void RepairAllJoints()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1774 |
| `Report` | `GlobalProfiler` | `static string Report()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 824 |
| `RequiredRestFrames` | `StackStabilizer` | `int RequiredRestFrames` | `YamaEngine/Physics/Innovations/StackStabilizer.cs` | 24 |
| `Reset` | `CCDSystem` | `void Reset()` | `YamaEngine/Physics/CCDSystem.cs` | 311 |
| `Reset` | `CharacterControllerReal` | `void Reset(PhysicsVector3 position)` | `YamaEngine/Physics/CharacterControllerReal.cs` | 769 |
| `Reset` | `CharacterControllerSystem` | `void Reset()` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 578 |
| `Reset` | `CounterEntry` | `void Reset()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 155 |
| `Reset` | `JobStats` | `void Reset()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 77 |
| `Reset` | `JobSystemMonitor` | `void Reset()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1796 |
| `Reset` | `PhysicsProfiler` | `void Reset()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 518 |
| `Reset` | `PhysicsWorldReal` | `void Reset()` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 811 |
| `Reset` | `ProfileEntry` | `void Reset()` | `YamaEngine/Physics/PhysicsProfiler.cs` | 94 |
| `Reset` | `SPHSimulator` | `void Reset()` | `YamaEngine/Physics/FluidParticleSystem.cs` | 663 |
| `Reset` | `SleepManager` | `void Reset()` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1879 |
| `Reset` | `StackStabilizer` | `void Reset()` | `YamaEngine/Physics/Innovations/StackStabilizer.cs` | 71 |
| `ResetAccumulators` | `BallSocketJoint` | `override void ResetAccumulators()` | `YamaEngine/Physics/ConstraintSystem.cs` | 1137 |
| `ResetAccumulators` | `ConeTwistJoint` | `override void ResetAccumulators()` | `YamaEngine/Physics/ConstraintSystem.cs` | 1068 |
| `ResetAccumulators` | `DistanceJoint` | `override void ResetAccumulators()` | `YamaEngine/Physics/ConstraintSystem.cs` | 280 |
| `ResetAccumulators` | `FixedJoint` | `override void ResetAccumulators()` | `YamaEngine/Physics/ConstraintSystem.cs` | 915 |
| `ResetAccumulators` | `HingeJoint` | `override void ResetAccumulators()` | `YamaEngine/Physics/ConstraintSystem.cs` | 527 |
| `ResetAccumulators` | `PhysicsJoint` | `virtual void ResetAccumulators()` | `YamaEngine/Physics/ConstraintSystem.cs` | 132 |
| `ResetAccumulators` | `SliderJoint` | `override void ResetAccumulators()` | `YamaEngine/Physics/ConstraintSystem.cs` | 709 |
| `ResetAccumulators` | `SpringJoint` | `override void ResetAccumulators()` | `YamaEngine/Physics/ConstraintSystem.cs` | 800 |
| `ResetBody` | `StackStabilizer` | `void ResetBody(uint bodyId)` | `YamaEngine/Physics/Innovations/StackStabilizer.cs` | 68 |
| `ResetStats` | `ContinuousCollisionDetector` | `void ResetStats()` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 762 |
| `ResetStats` | `PhysicsJobSystem` | `void ResetStats()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1133 |
| `ResetStats` | `TuningAdvice` | `void ResetStats()` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1654 |
| `ResetToDefaults` | `PhysicsLayerCollisionMatrix` | `void ResetToDefaults()` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 387 |
| `ResetVelocities` | `PBDSolver` | `void ResetVelocities()` | `YamaEngine/Physics/PBDSolver.cs` | 592 |
| `ResolutionX` | `VectorField` | `int ResolutionX` | `YamaEngine/Physics/PhysicsField.cs` | 735 |
| `ResolutionY` | `VectorField` | `int ResolutionY` | `YamaEngine/Physics/PhysicsField.cs` | 736 |
| `ResolutionZ` | `VectorField` | `int ResolutionZ` | `YamaEngine/Physics/PhysicsField.cs` | 737 |
| `Resolve` | `ClothCollider` | `readonly bool Resolve(ref Vector3 position)` | `YamaEngine/Physics/UnityClothSystem.cs` | 109 |
| `RestAngularThreshold` | `StackStabilizer` | `float RestAngularThreshold` | `YamaEngine/Physics/Innovations/StackStabilizer.cs` | 22 |
| `RestDensity` | `FluidConfig` | `float RestDensity` | `YamaEngine/Physics/FluidParticleSystem.cs` | 156 |
| `RestLength` | `BodySpringForce` | `float RestLength` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 564 |
| `RestLength` | `ClothConstraint` | `float RestLength` | `YamaEngine/Physics/UnityClothSystem.cs` | 70 |
| `RestLength` | `ClothPBDConstraint` | `float RestLength` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 59 |
| `RestLength` | `ClothSpring` | `float RestLength` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 88 |
| `RestLength` | `ConstraintConfig` | `float Stiffness, Damping, RestLength` | `YamaEngine/Physics/PhysicsSystem.cs` | 37 |
| `RestLength` | `DistancePBDConstraint` | `float RestLength` | `YamaEngine/Physics/PBDSolver.cs` | 90 |
| `RestLength` | `ParticleConstraint` | `float RestLength` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1404 |
| `RestLength` | `RaycastSuspension` | `float RestLength = 0.3f` | `YamaEngine/Physics/VehiclePhysics.cs` | 161 |
| `RestLength` | `RopeSegment` | `float RestLength` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 42 |
| `RestLength` | `SoftBodySpring` | `float RestLength` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 50 |
| `RestLength` | `SoftSpring` | `float RestLength` | `YamaEngine/Physics/SoftBodySystem.cs` | 46 |
| `RestLength` | `SpringForce` | `float RestLength` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 517 |
| `RestLength` | `SpringJoint` | `float RestLength` | `YamaEngine/Physics/ConstraintSystem.cs` | 728 |
| `RestLinearThreshold` | `StackStabilizer` | `float RestLinearThreshold` | `YamaEngine/Physics/Innovations/StackStabilizer.cs` | 20 |
| `RestVolume` | `ShapeMatchingPBDConstraint` | `float RestVolume` | `YamaEngine/Physics/PBDSolver.cs` | 253 |
| `RestVolume` | `SoftBodySystem` | `float RestVolume` | `YamaEngine/Physics/SoftBodySystem.cs` | 94 |
| `RestVolume` | `VolumePBDConstraint` | `float RestVolume` | `YamaEngine/Physics/PBDSolver.cs` | 185 |
| `Restitution` | `BodyDesc` | `float Restitution` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1202 |
| `Restitution` | `ContactConstraint` | `float Restitution` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 347 |
| `Restitution` | `ContactDebugData` | `float Restitution` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2238 |
| `Restitution` | `ContactMaterialParams` | `float Restitution` | `YamaEngine/Physics/PhysicsMaterial.cs` | 383 |
| `Restitution` | `ContactPoint` | `float Restitution` | `YamaEngine/Physics/CollisionSolverReal.cs` | 65 |
| `Restitution` | `ContactSolver` | `float Restitution` | `YamaEngine/Physics/ContactSolver.cs` | 61 |
| `Restitution` | `EnhancedContactSolverData` | `float Restitution` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 89 |
| `Restitution` | `NativeBodyCreationSettings` | `float Restitution` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 116 |
| `Restitution` | `ParticleContact` | `float Restitution` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 174 |
| `Restitution` | `ParticleEmitterConfig` | `float Restitution = 0.3f` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 150 |
| `Restitution` | `PhysicsMaterial` | `float Restitution` | `YamaEngine/Physics/PhysicsMaterial.cs` | 61 |
| `Restitution` | `PhysicsMaterialEnhanced` | `float Restitution` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 22 |
| `Restitution` | `PhysicsMaterialInfo` | `float Restitution = 0.2f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2323 |
| `Restitution` | `PhysicsWorld` | `float Restitution` | `YamaEngine/Physics/PhysicsWorld.cs` | 389 |
| `Restitution` | `RagdollConfig` | `float Restitution = 0.1f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 514 |
| `Restitution` | `RagdollContact` | `float Restitution` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 733 |
| `Restitution` | `RigidBody` | `float Restitution` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 101 |
| `Restitution` | `RigidbodyComponent` | `float Restitution` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 224 |
| `Restitution` | `SerializedMaterial` | `float Restitution = 0.2f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 259 |
| `RestitutionCombine` | `PhysicsMaterial` | `PhysicsMaterialCombineMode RestitutionCombine` | `YamaEngine/Physics/PhysicsMaterial.cs` | 64 |
| `RestitutionVelocityThreshold` | `SolverSettings` | `float RestitutionVelocityThreshold` | `YamaEngine/Physics/CollisionSolverReal.cs` | 215 |
| `Restitutions` | `ParticleData` | `float[] Restitutions` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 208 |
| `Results` | `CollisionPair` | `ConcurrentBag<NarrowphaseResult> Results` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 281 |
| `Resume` | `PhysXPhysicsSystem` | `void Resume()` | `YamaEngine/Physics/PhysXIntegration.cs` | 493 |
| `Resume` | `RagdollPhysicsSystem` | `void Resume()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 980 |
| `ResumeScene` | `PhysicsSceneManager` | `void ResumeScene(PhysicsSceneHandle handle)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 346 |
| `ReverseGear` | `VehiclePhysicsSystem` | `bool ReverseGear` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 150 |
| `ReverseRatio` | `Drivetrain` | `float ReverseRatio = 3.0f` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 95 |
| `Right` | `BroadphaseSystem` | `int Right` | `YamaEngine/Physics/BroadphaseSystem.cs` | 442 |
| `Right` | `BroadphaseSystem` | `int Right` | `YamaEngine/Physics/BroadphaseSystem.cs` | 1066 |
| `Right` | `DynamicTreeNode` | `int Right` | `YamaEngine/Physics/BroadphaseReal.cs` | 31 |
| `Right` | `FieldBVHNode` | `FieldBVHNode Right` | `YamaEngine/Physics/ForceFieldSystem.cs` | 399 |
| `RightChild` | `BVHNode` | `int RightChild` | `YamaEngine/Physics/CollisionBaker.cs` | 343 |
| `RightWheelAngle` | `SteeringSystem` | `float RightWheelAngle` | `YamaEngine/Physics/VehiclePhysics.cs` | 647 |
| `RigidBody` | `RigidBody` | `RigidBody()` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 134 |
| `RigidBody` | `RigidBody` | `RigidBody(Shape shape, float mass)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 148 |
| `RigidBodyConfig` | `RigidBodyConfig` | `RigidBodyConfig()` | `YamaEngine/Physics/PhysicsSystem.cs` | 21 |
| `RigidCollisionFriction` | `SoftBodyPhysicsSystem` | `float RigidCollisionFriction` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 110 |
| `RigidCollisionStiffness` | `SoftBodyPhysicsSystem` | `float RigidCollisionStiffness` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 109 |
| `RippleField` | `RippleField` | `RippleField(int gridW, int gridH, float cellSize = 0.1f, float waveSpeed = 2.0f, float damping = 0.995f)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 89 |
| `Ripples` | `EnhancedFluidSystem` | `RippleField? Ripples` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 337 |
| `RollBar` | `VehiclePhysicsSystem` | `float RollBar = 0.1f;             // 防倾杆系数` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 156 |
| `RollingFriction` | `ContactMaterialParams` | `float RollingFriction` | `YamaEngine/Physics/PhysicsMaterial.cs` | 385 |
| `RollingFriction` | `EnhancedContactSolverData` | `float RollingFriction` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 86 |
| `RollingFriction` | `FrictionConfig` | `float RollingFriction` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 42 |
| `RollingFriction` | `PhysicsMaterial` | `float RollingFriction` | `YamaEngine/Physics/PhysicsMaterial.cs` | 53 |
| `RollingFriction` | `RigidBody` | `float RollingFriction` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 102 |
| `Root` | `DynamicAABBTree` | `int Root` | `YamaEngine/Physics/BroadphaseReal.cs` | 248 |
| `Root` | `RagdollPhysicsSystem` | `RagdollBone? Root` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 791 |
| `RootChunkId` | `DestructibleAsset` | `int RootChunkId = -1` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 644 |
| `RotA` | `CollisionPair` | `Quaternion RotA` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 273 |
| `RotA` | `CollisionQueryInput` | `Quaternion RotA` | `YamaEngine/Physics/CollisionDispatcher.cs` | 78 |
| `RotB` | `CollisionPair` | `Quaternion RotB` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 275 |
| `RotB` | `CollisionQueryInput` | `Quaternion RotB` | `YamaEngine/Physics/CollisionDispatcher.cs` | 82 |
| `Rotate` | `PhysicsQuaternion` | `PhysicsVector3 Rotate(PhysicsVector3 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 386 |
| `RotateBy` | `PhysicsVector3` | `PhysicsVector3 RotateBy(PhysicsVector3 axis, float angleRadians)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 203 |
| `Rotation` | `CharacterController` | `Quaternion Rotation` | `YamaEngine/Physics/CharacterController.cs` | 178 |
| `Rotation` | `CharacterStateSnapshot` | `readonly Quaternion Rotation` | `YamaEngine/Physics/CharacterController.cs` | 104 |
| `Rotation` | `ChildShape` | `Quaternion Rotation` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1627 |
| `Rotation` | `NativeBodyCreationSettings` | `NativeQuat Rotation` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 112 |
| `Rotation` | `OBBShape` | `PhysicsQuaternion Rotation` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1526 |
| `Rotation` | `PhysicsSubShapeInfo` | `Quaternion Rotation = Quaternion.Identity` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2301 |
| `Rotation` | `PhysicsTransform` | `PhysicsQuaternion Rotation` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 755 |
| `Rotation` | `RigidBody` | `PhysicsQuaternion Rotation` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 40 |
| `Rotation` | `RigidColliderProxy` | `Quaternion Rotation` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 76 |
| `Rotation` | `RigidbodyComponent` | `Quaternion Rotation` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 218 |
| `Rotation` | `SerializedSubShape` | `Quaternion Rotation = Quaternion.Identity` | `YamaEngine/Physics/PhysicsSerialization.cs` | 237 |
| `Rotation` | `UnityCharacterController` | `Quaternion Rotation` | `YamaEngine/Physics/UnityCharacterController.cs` | 160 |
| `Rotation` | `UnityCharacterState` | `Quaternion Rotation` | `YamaEngine/Physics/UnityCharacterController.cs` | 100 |
| `RotationSpeed` | `CharacterSettings` | `float RotationSpeed = 12.0f` | `YamaEngine/Physics/CharacterController.cs` | 92 |
| `RotationSpeed` | `UnityCharacterSettings` | `float RotationSpeed = 12f` | `YamaEngine/Physics/UnityCharacterController.cs` | 63 |
| `Rows` | `ClothConfig` | `int Rows = 20` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 103 |
| `Rows` | `UnityClothSettings` | `int Rows = 10` | `YamaEngine/Physics/UnityClothSystem.cs` | 153 |
| `Rubber` | `PhysicsMaterialEnhanced` | `static PhysicsMaterialEnhanced Rubber` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 28 |
| `RudderAngle` | `ShipPhysics` | `float RudderAngle` | `YamaEngine/Physics/BuoyancySystem.cs` | 1061 |
| `RudderArea` | `ShipConfig` | `float RudderArea = 2f` | `YamaEngine/Physics/BuoyancySystem.cs` | 1035 |
| `RudderMaxAngle` | `ShipConfig` | `float RudderMaxAngle = 0.5f; // 弧度` | `YamaEngine/Physics/BuoyancySystem.cs` | 1036 |
| `RunCCD` | `CCDSystem` | `void RunCCD(float dt, List<ContactManifold> allManifolds,` | `YamaEngine/Physics/CCDSystem.cs` | 100 |
| `RunSpeed` | `UnityCharacterSettings` | `float RunSpeed = 8f` | `YamaEngine/Physics/UnityCharacterController.cs` | 39 |
| `RuntimeChunks` | `DestructibleComponent` | `List<DestructibleChunk>? RuntimeChunks` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 659 |
| `SJ_Body_Activate` | `JoltNative` | `static extern void SJ_Body_Activate(PhysicsSystemHandle system, uint bodyId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 553 |
| `SJ_Body_AddForce` | `JoltNative` | `static extern void SJ_Body_AddForce(PhysicsSystemHandle system, uint bodyId, NativeVec3 force, int activation)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 509 |
| `SJ_Body_AddImpulse` | `JoltNative` | `static extern void SJ_Body_AddImpulse(PhysicsSystemHandle system, uint bodyId, NativeVec3 impulse, int activation)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 513 |
| `SJ_Body_AddImpulseAtPosition` | `JoltNative` | `static extern void SJ_Body_AddImpulseAtPosition(PhysicsSystemHandle system, uint bodyId, NativeVec3 impulse, NativeVec3 worldPos, int activation)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 517 |
| `SJ_Body_AddTorque` | `JoltNative` | `static extern void SJ_Body_AddTorque(PhysicsSystemHandle system, uint bodyId, NativeVec3 torque, int activation)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 521 |
| `SJ_Body_CreateAndAdd` | `JoltNative` | `static extern uint SJ_Body_CreateAndAdd(PhysicsSystemHandle system, in NativeBodyCreationSettings settings)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 464 |
| `SJ_Body_Deactivate` | `JoltNative` | `static extern void SJ_Body_Deactivate(PhysicsSystemHandle system, uint bodyId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 557 |
| `SJ_Body_GetAngularVelocity` | `JoltNative` | `static extern NativeVec3 SJ_Body_GetAngularVelocity(PhysicsSystemHandle system, uint bodyId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 505 |
| `SJ_Body_GetFriction` | `JoltNative` | `static extern float SJ_Body_GetFriction(PhysicsSystemHandle system, uint bodyId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 537 |
| `SJ_Body_GetLinearVelocity` | `JoltNative` | `static extern NativeVec3 SJ_Body_GetLinearVelocity(PhysicsSystemHandle system, uint bodyId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 497 |
| `SJ_Body_GetMotionType` | `JoltNative` | `static extern int SJ_Body_GetMotionType(PhysicsSystemHandle system, uint bodyId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 545 |
| `SJ_Body_GetPosition` | `JoltNative` | `static extern void SJ_Body_GetPosition(PhysicsSystemHandle system, uint bodyId, out NativeVec3 pos, out NativeQuat rot)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 481 |
| `SJ_Body_GetPositionOnly` | `JoltNative` | `static extern NativeVec3 SJ_Body_GetPositionOnly(PhysicsSystemHandle system, uint bodyId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 485 |
| `SJ_Body_GetRestitution` | `JoltNative` | `static extern float SJ_Body_GetRestitution(PhysicsSystemHandle system, uint bodyId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 533 |
| `SJ_Body_GetRotation` | `JoltNative` | `static extern NativeQuat SJ_Body_GetRotation(PhysicsSystemHandle system, uint bodyId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 489 |
| `SJ_Body_GetUserData` | `JoltNative` | `static extern int SJ_Body_GetUserData(PhysicsSystemHandle system, uint bodyId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 584 |
| `SJ_Body_GetWorldBounds` | `JoltNative` | `static extern void SJ_Body_GetWorldBounds(PhysicsSystemHandle system, uint bodyId, out NativeVec3 min, out NativeVec3 max)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 578 |
| `SJ_Body_IsActive` | `JoltNative` | `static extern bool SJ_Body_IsActive(PhysicsSystemHandle system, uint bodyId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 562 |
| `SJ_Body_IsValid` | `JoltNative` | `static extern bool SJ_Body_IsValid(PhysicsSystemHandle system, uint bodyId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 473 |
| `SJ_Body_RemoveAndDestroy` | `JoltNative` | `static extern void SJ_Body_RemoveAndDestroy(PhysicsSystemHandle system, uint bodyId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 468 |
| `SJ_Body_SetAngularVelocity` | `JoltNative` | `static extern void SJ_Body_SetAngularVelocity(PhysicsSystemHandle system, uint bodyId, NativeVec3 vel)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 501 |
| `SJ_Body_SetFriction` | `JoltNative` | `static extern void SJ_Body_SetFriction(PhysicsSystemHandle system, uint bodyId, float friction)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 529 |
| `SJ_Body_SetGravityFactor` | `JoltNative` | `static extern void SJ_Body_SetGravityFactor(PhysicsSystemHandle system, uint bodyId, float factor)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 566 |
| `SJ_Body_SetIsSensor` | `JoltNative` | `static extern void SJ_Body_SetIsSensor(PhysicsSystemHandle system, uint bodyId, [MarshalAs(UnmanagedType.U1)] bool isSensor)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 570 |
| `SJ_Body_SetLinearVelocity` | `JoltNative` | `static extern void SJ_Body_SetLinearVelocity(PhysicsSystemHandle system, uint bodyId, NativeVec3 vel)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 493 |
| `SJ_Body_SetMotionQuality` | `JoltNative` | `static extern void SJ_Body_SetMotionQuality(PhysicsSystemHandle system, uint bodyId, int quality)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 549 |
| `SJ_Body_SetMotionType` | `JoltNative` | `static extern void SJ_Body_SetMotionType(PhysicsSystemHandle system, uint bodyId, int motionType, int activation)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 541 |
| `SJ_Body_SetObjectLayer` | `JoltNative` | `static extern void SJ_Body_SetObjectLayer(PhysicsSystemHandle system, uint bodyId, ushort layer, ushort mask)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 574 |
| `SJ_Body_SetPosition` | `JoltNative` | `static extern void SJ_Body_SetPosition(PhysicsSystemHandle system, uint bodyId, NativeVec3 pos, NativeQuat rot, int activation)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 477 |
| `SJ_Body_SetRestitution` | `JoltNative` | `static extern void SJ_Body_SetRestitution(PhysicsSystemHandle system, uint bodyId, float restitution)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 525 |
| `SJ_Body_SetUserData` | `JoltNative` | `static extern void SJ_Body_SetUserData(PhysicsSystemHandle system, uint bodyId, int entityId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 588 |
| `SJ_Character_Create` | `JoltNative` | `static extern CharacterHandle SJ_Character_Create(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 761 |
| `SJ_Character_Destroy` | `JoltNative` | `static extern void SJ_Character_Destroy(PhysicsSystemHandle system, CharacterHandle character)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 775 |
| `SJ_Character_GetGroundBodyId` | `JoltNative` | `static extern uint SJ_Character_GetGroundBodyId(PhysicsSystemHandle system, CharacterHandle character)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 830 |
| `SJ_Character_GetGroundNormal` | `JoltNative` | `static extern NativeVec3 SJ_Character_GetGroundNormal(PhysicsSystemHandle system, CharacterHandle character)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 822 |
| `SJ_Character_GetGroundPosition` | `JoltNative` | `static extern NativeVec3 SJ_Character_GetGroundPosition(PhysicsSystemHandle system, CharacterHandle character)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 826 |
| `SJ_Character_GetGroundState` | `JoltNative` | `static extern byte SJ_Character_GetGroundState(PhysicsSystemHandle system, CharacterHandle character)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 818 |
| `SJ_Character_GetLinearVelocity` | `JoltNative` | `static extern NativeVec3 SJ_Character_GetLinearVelocity(PhysicsSystemHandle system, CharacterHandle character)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 810 |
| `SJ_Character_GetPosition` | `JoltNative` | `static extern NativeVec3 SJ_Character_GetPosition(PhysicsSystemHandle system, CharacterHandle character)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 798 |
| `SJ_Character_GetRotation` | `JoltNative` | `static extern NativeQuat SJ_Character_GetRotation(PhysicsSystemHandle system, CharacterHandle character)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 802 |
| `SJ_Character_SetEnhancedInternalEdgeRemoval` | `JoltNative` | `static extern void SJ_Character_SetEnhancedInternalEdgeRemoval(PhysicsSystemHandle system, CharacterHandle character, [MarshalAs(UnmanagedType.U1)] bool enabled)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 834 |
| `SJ_Character_SetLinearVelocity` | `JoltNative` | `static extern void SJ_Character_SetLinearVelocity(PhysicsSystemHandle system, CharacterHandle character, NativeVec3 velocity)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 814 |
| `SJ_Character_SetPosition` | `JoltNative` | `static extern void SJ_Character_SetPosition(PhysicsSystemHandle system, CharacterHandle character, NativeVec3 position)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 794 |
| `SJ_Character_SetRotation` | `JoltNative` | `static extern void SJ_Character_SetRotation(PhysicsSystemHandle system, CharacterHandle character, NativeQuat rotation)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 806 |
| `SJ_Character_Update` | `JoltNative` | `static extern NativeVec3 SJ_Character_Update(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 782 |
| `SJ_Compound_AddChild` | `JoltNative` | `static extern int SJ_Compound_AddChild(ShapeSettingsHandle compound, ShapeHandle shape, NativeVec3 pos, NativeQuat rot)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 441 |
| `SJ_Constraint_Activate` | `JoltNative` | `static extern void SJ_Constraint_Activate(PhysicsSystemHandle system, uint constraintId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 719 |
| `SJ_Constraint_CreateDistance` | `JoltNative` | `static extern uint SJ_Constraint_CreateDistance(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 712 |
| `SJ_Constraint_CreateFixed` | `JoltNative` | `static extern uint SJ_Constraint_CreateFixed(PhysicsSystemHandle system, uint bodyA, uint bodyB)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 687 |
| `SJ_Constraint_CreateHinge` | `JoltNative` | `static extern uint SJ_Constraint_CreateHinge(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 697 |
| `SJ_Constraint_CreatePoint` | `JoltNative` | `static extern uint SJ_Constraint_CreatePoint(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 691 |
| `SJ_Constraint_CreateSlider` | `JoltNative` | `static extern uint SJ_Constraint_CreateSlider(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 704 |
| `SJ_Constraint_Destroy` | `JoltNative` | `static extern void SJ_Constraint_Destroy(PhysicsSystemHandle system, uint constraintId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 723 |
| `SJ_Constraint_Hinge_SetLimits` | `JoltNative` | `static extern void SJ_Constraint_Hinge_SetLimits(PhysicsSystemHandle system, uint constraintId, float minAngle, float maxAngle)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 727 |
| `SJ_Constraint_SetDamping` | `JoltNative` | `static extern void SJ_Constraint_SetDamping(PhysicsSystemHandle system, uint constraintId, float damping)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 739 |
| `SJ_Constraint_SetFrequency` | `JoltNative` | `static extern void SJ_Constraint_SetFrequency(PhysicsSystemHandle system, uint constraintId, float frequencyHz)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 735 |
| `SJ_Constraint_SetMaxMotorForce` | `JoltNative` | `static extern void SJ_Constraint_SetMaxMotorForce(PhysicsSystemHandle system, uint constraintId, float maxForce)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 751 |
| `SJ_Constraint_SetMotorState` | `JoltNative` | `static extern void SJ_Constraint_SetMotorState(PhysicsSystemHandle system, uint constraintId, int motorState)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 743 |
| `SJ_Constraint_SetTargetVelocity` | `JoltNative` | `static extern void SJ_Constraint_SetTargetVelocity(PhysicsSystemHandle system, uint constraintId, float velocity)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 747 |
| `SJ_Constraint_Slider_SetLimits` | `JoltNative` | `static extern void SJ_Constraint_Slider_SetLimits(PhysicsSystemHandle system, uint constraintId, float minLimit, float maxLimit)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 731 |
| `SJ_Debug_GetBodyStats` | `JoltNative` | `static extern int SJ_Debug_GetBodyStats(PhysicsSystemHandle system, [Out] uint[] bodyIds, int maxCount)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 840 |
| `SJ_GetVersion` | `JoltNative` | `static extern IntPtr SJ_GetVersion()` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 363 |
| `SJ_GroundState` | `NativeGroundState` | `byte GroundState;              // SJ_GroundState` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 176 |
| `SJ_Init` | `JoltNative` | `static extern bool SJ_Init(int maxJobs, int maxBarriers, uint tempAllocatorSize)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 355 |
| `SJ_MotionType` | `NativeBodyCreationSettings` | `int MotionType;               // SJ_MotionType` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 123 |
| `SJ_PhysicsSystem_Create` | `JoltNative` | `static extern PhysicsSystemHandle SJ_PhysicsSystem_Create(in NativePhysicsSettings settings)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 369 |
| `SJ_PhysicsSystem_Destroy` | `JoltNative` | `static extern void SJ_PhysicsSystem_Destroy(PhysicsSystemHandle system)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 373 |
| `SJ_PhysicsSystem_GetActiveBodyCount` | `JoltNative` | `static extern int SJ_PhysicsSystem_GetActiveBodyCount(PhysicsSystemHandle system)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 392 |
| `SJ_PhysicsSystem_GetBodyCount` | `JoltNative` | `static extern int SJ_PhysicsSystem_GetBodyCount(PhysicsSystemHandle system)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 396 |
| `SJ_PhysicsSystem_GetGravity` | `JoltNative` | `static extern NativeVec3 SJ_PhysicsSystem_GetGravity(PhysicsSystemHandle system)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 388 |
| `SJ_PhysicsSystem_SetContactListener` | `JoltNative` | `static extern void SJ_PhysicsSystem_SetContactListener(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 400 |
| `SJ_PhysicsSystem_SetGravity` | `JoltNative` | `static extern void SJ_PhysicsSystem_SetGravity(PhysicsSystemHandle system, NativeVec3 gravity)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 384 |
| `SJ_PhysicsSystem_Step` | `JoltNative` | `static extern int SJ_PhysicsSystem_Step(PhysicsSystemHandle system, float deltaTime, int collisionSteps)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 380 |
| `SJ_Query_CollideShape` | `JoltNative` | `static extern int SJ_Query_CollideShape(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 673 |
| `SJ_Query_OverlapBox` | `JoltNative` | `static extern int SJ_Query_OverlapBox(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 635 |
| `SJ_Query_OverlapCapsule` | `JoltNative` | `static extern int SJ_Query_OverlapCapsule(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 646 |
| `SJ_Query_OverlapShape` | `JoltNative` | `static extern int SJ_Query_OverlapShape(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 658 |
| `SJ_Query_OverlapSphere` | `JoltNative` | `static extern int SJ_Query_OverlapSphere(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 624 |
| `SJ_Query_Raycast` | `JoltNative` | `static extern bool SJ_Query_Raycast(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 597 |
| `SJ_Query_RaycastMulti` | `JoltNative` | `static extern int SJ_Query_RaycastMulti(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 610 |
| `SJ_ShapeSettings_Destroy` | `JoltNative` | `static extern void SJ_ShapeSettings_Destroy(ShapeSettingsHandle settings)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 452 |
| `SJ_Shape_Box_Create` | `JoltNative` | `static extern ShapeSettingsHandle SJ_Shape_Box_Create(NativeVec3 halfExtent)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 410 |
| `SJ_Shape_Capsule_Create` | `JoltNative` | `static extern ShapeSettingsHandle SJ_Shape_Capsule_Create(float halfHeightOfCylinder, float radius)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 416 |
| `SJ_Shape_Compound_Create` | `JoltNative` | `static extern ShapeSettingsHandle SJ_Shape_Compound_Create()` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 435 |
| `SJ_Shape_Cylinder_Create` | `JoltNative` | `static extern ShapeSettingsHandle SJ_Shape_Cylinder_Create(float halfHeight, float radius)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 419 |
| `SJ_Shape_Destroy` | `JoltNative` | `static extern void SJ_Shape_Destroy(ShapeHandle shape)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 456 |
| `SJ_Shape_Finalize` | `JoltNative` | `static extern ShapeHandle SJ_Shape_Finalize(ShapeSettingsHandle settings)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 448 |
| `SJ_Shape_Finalize` | `NativeBodyCreationSettings` | `IntPtr Shape;                 // Immutable Shape* (from SJ_Shape_Finalize)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 110 |
| `SJ_Shape_Mesh_Create` | `JoltNative` | `static extern ShapeSettingsHandle SJ_Shape_Mesh_Create(` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 429 |
| `SJ_Shape_Plane_Create` | `JoltNative` | `static extern ShapeSettingsHandle SJ_Shape_Plane_Create(NativeVec3 normal, float constant)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 422 |
| `SJ_Shape_Sphere_Create` | `JoltNative` | `static extern ShapeSettingsHandle SJ_Shape_Sphere_Create(float radius)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 413 |
| `SJ_Shutdown` | `JoltNative` | `static extern void SJ_Shutdown()` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 359 |
| `SJ_SmartEdgeFilter_Enable` | `JoltNative` | `static extern void SJ_SmartEdgeFilter_Enable(PhysicsSystemHandle system, [MarshalAs(UnmanagedType.U1)] bool enabled)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 854 |
| `SJ_SmartEdgeFilter_GetBodyThreshold` | `JoltNative` | `static extern float SJ_SmartEdgeFilter_GetBodyThreshold(PhysicsSystemHandle system, uint bodyId)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 850 |
| `SJ_SmartEdgeFilter_SetBodyThreshold` | `JoltNative` | `static extern void SJ_SmartEdgeFilter_SetBodyThreshold(PhysicsSystemHandle system, uint bodyId, float angleThresholdRadians)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 846 |
| `SPHFluidType` | `SPHFluidParticle` | `SPHFluidType SPHFluidType` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 61 |
| `SPHSimulator` | `SPHSimulator` | `SPHSimulator(FluidConfig config)` | `YamaEngine/Physics/FluidParticleSystem.cs` | 260 |
| `SafetyFactor` | `AdaptiveSubstepper` | `float SafetyFactor` | `YamaEngine/Physics/Innovations/AdaptiveSubstepper.cs` | 27 |
| `Sample` | `CurlNoise` | `static Vector3 Sample(Vector3 pos, Vector3 timeOffset)` | `YamaEngine/Physics/PhysicsField.cs` | 449 |
| `Sample` | `ForceField` | `Vector3 Sample(Vector3 position, float deltaTime)` | `YamaEngine/Physics/PhysicsField.cs` | 339 |
| `Sample` | `NoiseField` | `Vector3 Sample(Vector3 position, float deltaTime)` | `YamaEngine/Physics/PhysicsField.cs` | 696 |
| `Sample` | `RadialVectorField` | `Vector3 Sample(Vector3 position, float deltaTime)` | `YamaEngine/Physics/PhysicsField.cs` | 589 |
| `Sample` | `UniformVectorField` | `Vector3 Sample(Vector3 position, float deltaTime)` | `YamaEngine/Physics/PhysicsField.cs` | 555 |
| `Sample` | `VectorField` | `Vector3 Sample(Vector3 position, float deltaTime)` | `YamaEngine/Physics/PhysicsField.cs` | 826 |
| `Sample` | `VortexField` | `Vector3 Sample(Vector3 position, float deltaTime)` | `YamaEngine/Physics/PhysicsField.cs` | 636 |
| `Sample` | `WindField` | `Vector3 Sample(Vector3 position, float deltaTime)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 635 |
| `SampleAt` | `VelocityApplicationMode` | `(Vector3 totalForce, Vector3 totalVelocity) SampleAt(Vector3 position, float deltaTime)` | `YamaEngine/Physics/PhysicsField.cs` | 986 |
| `SampleCaustics` | `CausticsApproximator` | `float SampleCaustics(float x, float z, float depth = 0f)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 253 |
| `SampleCount` | `CounterEntry` | `long SampleCount` | `YamaEngine/Physics/PhysicsProfiler.cs` | 136 |
| `SampleHeight` | `HeightFieldShape` | `float SampleHeight(float x, float z)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2375 |
| `SamplePoints` | `BuoyancyDebugDraw` | `Vector3[] SamplePoints` | `YamaEngine/Physics/BuoyancySystem.cs` | 1261 |
| `SampleSpacing` | `PhysicsHeightfieldInfo` | `Vector2 SampleSpacing = Vector2.One` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2309 |
| `SampleSpacing` | `SerializedHeightfield` | `Vector2 SampleSpacing` | `YamaEngine/Physics/PhysicsSerialization.cs` | 245 |
| `SampleSubmersions` | `BuoyancyDebugDraw` | `float[] SampleSubmersions` | `YamaEngine/Physics/BuoyancySystem.cs` | 1262 |
| `SampleVertexCount` | `CollisionCookingOptions` | `int SampleVertexCount = 64` | `YamaEngine/Physics/CollisionBaker.cs` | 50 |
| `SaveConstraints` | `SerializationOptions` | `bool SaveConstraints = true` | `YamaEngine/Physics/PhysicsSerialization.cs` | 72 |
| `SaveContacts` | `SerializationOptions` | `bool SaveContacts = false` | `YamaEngine/Physics/PhysicsSerialization.cs` | 69 |
| `SaveDynamicState` | `SerializationOptions` | `bool SaveDynamicState = true` | `YamaEngine/Physics/PhysicsSerialization.cs` | 66 |
| `SaveIslands` | `SerializationOptions` | `bool SaveIslands = false` | `YamaEngine/Physics/PhysicsSerialization.cs` | 78 |
| `SaveMaterials` | `SerializationOptions` | `bool SaveMaterials = true` | `YamaEngine/Physics/PhysicsSerialization.cs` | 75 |
| `SaveNow` | `PhysicsAutoSaver` | `SerializationResult SaveNow()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2492 |
| `SaveShapeGeometry` | `SerializationOptions` | `bool SaveShapeGeometry = true` | `YamaEngine/Physics/PhysicsSerialization.cs` | 63 |
| `SaveSleepState` | `SerializationOptions` | `bool SaveSleepState = true` | `YamaEngine/Physics/PhysicsSerialization.cs` | 81 |
| `SaveState` | `RagdollSerializationExtensions` | `static RagdollSnapshot SaveState(this RagdollPhysicsSystem ragdoll)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 2054 |
| `SaveToFile` | `CharacterInputRecorder` | `void SaveToFile(string path)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2427 |
| `SaveToFile` | `PhysicsSerializer` | `SerializationResult SaveToFile(IPhysicsSerializableWorld world, string path)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 750 |
| `Scale` | `CausticsApproximator` | `float Scale` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 228 |
| `Scale` | `HeightFieldShape` | `PhysicsVector3 Scale` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2325 |
| `Scale` | `PhysicsTransform` | `PhysicsVector3 Scale` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 756 |
| `ScaleBox` | `ShapeDatabase` | `ShapeId ScaleBox(ShapeId source, Vector3 scale, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 509 |
| `ScaleConvexHull` | `ShapeDatabase` | `ShapeId ScaleConvexHull(ShapeId source, Vector3 scale, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 517 |
| `ScaleSphere` | `ShapeDatabase` | `ShapeId ScaleSphere(ShapeId source, float scale, string? name = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 501 |
| `ScaleWithTransform` | `ColliderComponent` | `bool ScaleWithTransform` | `YamaEngine/Physics/UnityColliderSystem.cs` | 83 |
| `Scene` | `DestructibleSystem` | `PhysicsScene? Scene` | `YamaEngine/Physics/DestructibleSystem.cs` | 499 |
| `SceneCount` | `PhysicsSceneManager` | `int SceneCount` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 266 |
| `SceneFilter` | `PhysicsSceneManager` | `SceneCollisionFilter SceneFilter` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 263 |
| `SceneFilter` | `RaycastSystem` | `SceneCollisionFilter? SceneFilter` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 119 |
| `Schedule` | `PhysicsJobBatch` | `void Schedule(IPhysicsJob job)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 713 |
| `ScheduleIslandIntegration` | `JobScheduler` | `void ScheduleIslandIntegration(List<(int islandId, int bodyCount)> islands,` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1640 |
| `Scope` | `GlobalProfiler` | `static ProfileScope Scope(string name, ProfileSectionType type = ProfileSectionType.Custom)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 815 |
| `ScreenSize` | `BodyLODInfo` | `float ScreenSize` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1010 |
| `ScreenSizeBasedLOD` | `LODConfig` | `bool ScreenSizeBasedLOD = false` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 944 |
| `SeaWater` | `FluidProperties` | `static FluidProperties SeaWater` | `YamaEngine/Physics/BuoyancySystem.cs` | 80 |
| `SectionRecorded` | `PhysicsProfiler` | `event Action<string, ProfileSectionType, double>? SectionRecorded` | `YamaEngine/Physics/PhysicsProfiler.cs` | 220 |
| `Seed` | `FractureRequest` | `int Seed` | `YamaEngine/Physics/DestructibleSystem.cs` | 82 |
| `SegmentAABB` | `ShapeQuery` | `static bool SegmentAABB(Vector3 p0, Vector3 p1, Vector3 min, Vector3 max)` | `YamaEngine/Physics/ShapeDatabase.cs` | 845 |
| `SegmentCount` | `RopeSimulationSystem` | `int SegmentCount` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 70 |
| `SelectBody` | `PhysicsDebugger` | `void SelectBody(int bodyId, SelectedBodyInfo info)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1086 |
| `SelectedBodies` | `PhysicsDebugger` | `IReadOnlyDictionary<int, SelectedBodyInfo> SelectedBodies` | `YamaEngine/Physics/PhysicsDebugger.cs` | 399 |
| `SelectedBodyIds` | `DebugSnapshot` | `int[]? SelectedBodyIds` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2308 |
| `SelectedInfoPosition` | `PhysicsDebugOverlay` | `Vector2 SelectedInfoPosition` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2334 |
| `SelfCollisionBias` | `RagdollConfig` | `float SelfCollisionBias = 0.01f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 498 |
| `SelfCollisionDistance` | `UnityClothSettings` | `float SelfCollisionDistance = 0f` | `YamaEngine/Physics/UnityClothSystem.cs` | 189 |
| `SelfCollisionRadius` | `ClothSimulationSystem` | `float SelfCollisionRadius` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 96 |
| `SelfCollisionStiffness` | `SoftBodyPhysicsSystem` | `float SelfCollisionStiffness` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 108 |
| `Separated` | `GJKResult` | `bool Separated` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1026 |
| `Separation` | `NativeContactPoint` | `float Separation` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 169 |
| `SeparationDirection` | `GJKResult` | `PhysicsVector3 SeparationDirection` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1027 |
| `SeparationDistance` | `GJKResult` | `float SeparationDistance` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1028 |
| `SequentialImpulseSolver` | `SequentialImpulseSolver` | `SequentialImpulseSolver(SolverSettings settings)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 263 |
| `SerializeToBytes` | `PhysicsSerializer` | `(byte[] data, SerializationResult result) SerializeToBytes(` | `YamaEngine/Physics/PhysicsSerialization.cs` | 701 |
| `Set` | `CounterEntry` | `void Set(long value)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 141 |
| `SetActiveBodyCount` | `PhysicsProfiler` | `void SetActiveBodyCount(int count)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 402 |
| `SetActorPosition` | `PhysXWorld` | `void SetActorPosition(IntPtr actor, Vector3 position)` | `YamaEngine/Physics/PhysXIntegration.cs` | 391 |
| `SetActorRotation` | `PhysXWorld` | `void SetActorRotation(IntPtr actor, Quaternion rotation)` | `YamaEngine/Physics/PhysXIntegration.cs` | 397 |
| `SetAlgorithm` | `BroadphaseSystem` | `void SetAlgorithm(BroadphaseAlgorithm algo)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 182 |
| `SetAngularDamping` | `PhysXWorld` | `void SetAngularDamping(IntPtr actor, float damping)` | `YamaEngine/Physics/PhysXIntegration.cs` | 419 |
| `SetAngularVelocity` | `PhysXWorld` | `void SetAngularVelocity(IntPtr actor, Vector3 velocity)` | `YamaEngine/Physics/PhysXIntegration.cs` | 413 |
| `SetAngularVelocity` | `PhysicsWorld` | `void SetAngularVelocity(uint bodyId, Vector3 velocity)` | `YamaEngine/Physics/PhysicsWorld.cs` | 378 |
| `SetAnimTarget` | `RagdollPhysicsSystem` | `void SetAnimTarget(Dictionary<RagdollBoneType, Quaternion> targetRotations, float weight)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1739 |
| `SetBasis` | `PhysicsMatrix3x3` | `static PhysicsMatrix3x3 SetBasis(PhysicsVector3 col0, PhysicsVector3 col1, PhysicsVector3 col2)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 575 |
| `SetBodies` | `PipelineStats` | `void SetBodies(int count)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1373 |
| `SetBodyCount` | `PhysicsProfiler` | `void SetBodyCount(int count)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 401 |
| `SetBodyImportant` | `PhysicsOptimizationSystem` | `void SetBodyImportant(int bodyId, bool important)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1059 |
| `SetBodyState` | `PipelineStats` | `void SetBodyState(int index, Vector3 pos, Quaternion rot, Vector3 vel,` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1546 |
| `SetBoneTransform` | `RagdollController` | `void SetBoneTransform(string boneName, PhysicsTransform transform)` | `YamaEngine/Physics/RagdollSystem.cs` | 719 |
| `SetBrake` | `VehiclePhysicsSystem` | `void SetBrake(float brake)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 419 |
| `SetCellSize` | `BroadphaseSystem` | `void SetCellSize(Vector3 size)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 969 |
| `SetCollision` | `CollisionFilterMatrix` | `void SetCollision(int layerA, int layerB, bool collide)` | `YamaEngine/Physics/BroadphaseReal.cs` | 1009 |
| `SetCollision` | `PhysicsLayerCollisionMatrix` | `void SetCollision(PhysicsLayer layerA, PhysicsLayer layerB, bool collide)` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 310 |
| `SetCollisionLayers` | `UnityCharacterController` | `void SetCollisionLayers(PhysicsLayer layer, uint layerMask)` | `YamaEngine/Physics/UnityCharacterController.cs` | 380 |
| `SetConfig` | `CCDSystem` | `void SetConfig(CCDConfig config)` | `YamaEngine/Physics/CCDSystem.cs` | 96 |
| `SetConfig` | `PhysicsDebugger` | `void SetConfig(DebugDrawConfig cfg)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 379 |
| `SetConstraintCount` | `PhysicsProfiler` | `void SetConstraintCount(int count)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 404 |
| `SetConstraintMaxMotorForce` | `PhysicsWorld` | `void SetConstraintMaxMotorForce(uint constraintId, float maxForce)` | `YamaEngine/Physics/PhysicsWorld.cs` | 465 |
| `SetConstraintMotorState` | `PhysicsWorld` | `void SetConstraintMotorState(uint constraintId, int motorState)` | `YamaEngine/Physics/PhysicsWorld.cs` | 463 |
| `SetConstraintTargetVelocity` | `PhysicsWorld` | `void SetConstraintTargetVelocity(uint constraintId, float velocity)` | `YamaEngine/Physics/PhysicsWorld.cs` | 464 |
| `SetContactCount` | `PhysicsProfiler` | `void SetContactCount(int count)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 403 |
| `SetCounter` | `GlobalProfiler` | `static void SetCounter(string name, long value)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 822 |
| `SetCounter` | `PhysicsProfiler` | `void SetCounter(string name, long value)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 360 |
| `SetDamping` | `Constraint` | `void SetDamping(float damping)` | `YamaEngine/Physics/Constraints.cs` | 115 |
| `SetDamping` | `RopeSimulationSystem` | `void SetDamping(float d)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 77 |
| `SetEdgeFilterThreshold` | `PhysicsWorld` | `void SetEdgeFilterThreshold(uint bodyId, float angleThresholdRadians)` | `YamaEngine/Physics/PhysicsWorld.cs` | 471 |
| `SetElectromagnetCurrent` | `MagnetismSystem` | `void SetElectromagnetCurrent(int sourceId, float current)` | `YamaEngine/Physics/MagnetismSystem.cs` | 666 |
| `SetEnhancedEdgeRemoval` | `CharacterController` | `void SetEnhancedEdgeRemoval(bool enabled)` | `YamaEngine/Physics/CharacterController.cs` | 425 |
| `SetEnhancedEdgeRemoval` | `UnityCharacterController` | `void SetEnhancedEdgeRemoval(bool enabled)` | `YamaEngine/Physics/UnityCharacterController.cs` | 366 |
| `SetFluidType` | `FluidSimulationSystem` | `void SetFluidType(SPHFluidType type)` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 167 |
| `SetFractureMethod` | `ChunkState` | `void SetFractureMethod(int entityId, FractureMethod method)` | `YamaEngine/Physics/DestructibleSystem.cs` | 617 |
| `SetFragmentLifetime` | `DestructionSystem` | `void SetFragmentLifetime(float t)` | `YamaEngine/Physics/DestructionSystem.cs` | 67 |
| `SetFrequency` | `Constraint` | `void SetFrequency(float frequencyHz)` | `YamaEngine/Physics/Constraints.cs` | 108 |
| `SetFriction` | `PhysicsWorld` | `void SetFriction(uint bodyId, float f)` | `YamaEngine/Physics/PhysicsWorld.cs` | 391 |
| `SetGlobalDamping` | `SoftBodySystem` | `void SetGlobalDamping(float d)` | `YamaEngine/Physics/SoftBodySystem.cs` | 99 |
| `SetGlobalWind` | `WindFieldSystem` | `void SetGlobalWind(Vector3 direction, float strength)` | `YamaEngine/Physics/WindFieldSystem.cs` | 801 |
| `SetGravity` | `PhysXPhysicsSystem` | `void SetGravity(Vector3 gravity)` | `YamaEngine/Physics/PhysXIntegration.cs` | 490 |
| `SetGravity` | `RopeSimulationSystem` | `void SetGravity(Vector3 g)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 76 |
| `SetGravity` | `SoftBodySystem` | `void SetGravity(Vector3 g)` | `YamaEngine/Physics/SoftBodySystem.cs` | 98 |
| `SetGravityFactor` | `PhysicsWorld` | `void SetGravityFactor(uint bodyId, float factor)` | `YamaEngine/Physics/PhysicsWorld.cs` | 404 |
| `SetGround` | `RopeSimulationSystem` | `void SetGround(float y)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 85 |
| `SetGround` | `SoftBodySystem` | `void SetGround(float y)` | `YamaEngine/Physics/SoftBodySystem.cs` | 100 |
| `SetGroupVelocity` | `ParticleGroupManager` | `void SetGroupVelocity(int groupId, Vector3 velocity)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1379 |
| `SetHandbrake` | `VehiclePhysicsSystem` | `void SetHandbrake(float hb)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 422 |
| `SetHingeLimits` | `PhysicsWorld` | `void SetHingeLimits(uint constraintId, float minAngle, float maxAngle)` | `YamaEngine/Physics/PhysicsWorld.cs` | 461 |
| `SetImpulseThreshold` | `DestructionSystem` | `void SetImpulseThreshold(float t)` | `YamaEngine/Physics/DestructionSystem.cs` | 65 |
| `SetIsSensor` | `PhysicsWorld` | `void SetIsSensor(uint bodyId, bool sensor)` | `YamaEngine/Physics/PhysicsWorld.cs` | 405 |
| `SetIslandCount` | `PhysicsProfiler` | `void SetIslandCount(int count)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 405 |
| `SetLimits` | `UnityHingeJoint` | `void SetLimits(float lowerDeg, float upperDeg)` | `YamaEngine/Physics/UnityJointSystem.cs` | 235 |
| `SetLinearDamping` | `PhysXWorld` | `void SetLinearDamping(IntPtr actor, float damping)` | `YamaEngine/Physics/PhysXIntegration.cs` | 418 |
| `SetLinearVelocity` | `PhysXWorld` | `void SetLinearVelocity(IntPtr actor, Vector3 velocity)` | `YamaEngine/Physics/PhysXIntegration.cs` | 411 |
| `SetLinearVelocity` | `PhysicsWorld` | `void SetLinearVelocity(uint bodyId, Vector3 velocity)` | `YamaEngine/Physics/PhysicsWorld.cs` | 375 |
| `SetLinearVelocity` | `PhysicsWorldStats` | `void SetLinearVelocity(BodyHandle handle, Vector3 velocity)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1076 |
| `SetMass` | `PhysXWorld` | `void SetMass(IntPtr actor, float mass)` | `YamaEngine/Physics/PhysXIntegration.cs` | 416 |
| `SetMass` | `RagdollBone` | `void SetMass(float mass)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 220 |
| `SetMaxFragments` | `DestructionSystem` | `void SetMaxFragments(int n)` | `YamaEngine/Physics/DestructionSystem.cs` | 64 |
| `SetMotionQuality` | `PhysicsWorld` | `void SetMotionQuality(uint bodyId, SJ_MotionQuality quality)` | `YamaEngine/Physics/PhysicsWorld.cs` | 400 |
| `SetMotionType` | `PhysicsWorld` | `void SetMotionType(uint bodyId, BodyMotionType type, bool activate = true)` | `YamaEngine/Physics/PhysicsWorld.cs` | 395 |
| `SetMotor` | `UnityHingeJoint` | `void SetMotor(JointDrive drive)` | `YamaEngine/Physics/UnityJointSystem.cs` | 247 |
| `SetNeverSleep` | `SleepManager` | `void SetNeverSleep(int bodyId, bool neverSleep)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1724 |
| `SetNodePosition` | `RopeSimulationSystem` | `void SetNodePosition(int idx, Vector3 pos)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 370 |
| `SetObjectLayer` | `PhysicsWorld` | `void SetObjectLayer(uint bodyId, uint layer, uint mask)` | `YamaEngine/Physics/PhysicsWorld.cs` | 406 |
| `SetOrientation` | `CharacterControllerSystem` | `void SetOrientation(Quaternion orientation)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 565 |
| `SetPairCount` | `PhysicsProfiler` | `void SetPairCount(int count)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 406 |
| `SetParticlePosition` | `SoftBodySystem` | `void SetParticlePosition(int idx, Vector3 pos)` | `YamaEngine/Physics/SoftBodySystem.cs` | 481 |
| `SetParticles` | `ClothSimulationSystem` | `void SetParticles(ClothPBDParticle[] particles)` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 125 |
| `SetParticles` | `PBDSolver` | `void SetParticles(PBDParticle[] particles)` | `YamaEngine/Physics/PBDSolver.cs` | 429 |
| `SetParticles` | `SoftBodyPhysicsSystem` | `void SetParticles(SoftBodyParticle[] particles)` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 127 |
| `SetPinned` | `FlagPhysics` | `void SetPinned(int x, int y, bool pinned)` | `YamaEngine/Physics/WindFieldSystem.cs` | 1118 |
| `SetPinnedPosition` | `UnityClothSimulator` | `void SetPinnedPosition(int index, Vector3 position)` | `YamaEngine/Physics/UnityClothSystem.cs` | 426 |
| `SetPosition` | `CharacterController` | `void SetPosition(Vector3 position)` | `YamaEngine/Physics/CharacterController.cs` | 213 |
| `SetPosition` | `CharacterControllerSystem` | `void SetPosition(Vector3 position)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 559 |
| `SetPosition` | `PhysicsWorld` | `void SetPosition(uint bodyId, Vector3 position, Quaternion rotation, bool activate = true)` | `YamaEngine/Physics/PhysicsWorld.cs` | 365 |
| `SetPosition` | `PhysicsWorldStats` | `void SetPosition(BodyHandle handle, Vector3 position)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1066 |
| `SetPositionAndRotation` | `RigidbodyComponent` | `void SetPositionAndRotation(Vector3 position, Quaternion rotation)` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 379 |
| `SetRestitution` | `PhysicsWorld` | `void SetRestitution(uint bodyId, float r)` | `YamaEngine/Physics/PhysicsWorld.cs` | 390 |
| `SetReverse` | `VehiclePhysicsSystem` | `void SetReverse(bool reverse)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 425 |
| `SetRotation` | `CharacterController` | `void SetRotation(Quaternion rotation)` | `YamaEngine/Physics/CharacterController.cs` | 222 |
| `SetRotation` | `UnityCharacterController` | `void SetRotation(Quaternion rotation)` | `YamaEngine/Physics/UnityCharacterController.cs` | 345 |
| `SetSceneSpeed` | `PhysicsSceneManager` | `void SetSceneSpeed(PhysicsSceneHandle handle, float speed)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 355 |
| `SetSliderLimits` | `PhysicsWorld` | `void SetSliderLimits(uint constraintId, float min, float max)` | `YamaEngine/Physics/PhysicsWorld.cs` | 462 |
| `SetSolverIterations` | `RopeSimulationSystem` | `void SetSolverIterations(int n)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 83 |
| `SetSteering` | `VehiclePhysicsSystem` | `void SetSteering(float steer)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 413 |
| `SetStressThreshold` | `DestructionSystem` | `void SetStressThreshold(float t)` | `YamaEngine/Physics/DestructionSystem.cs` | 66 |
| `SetSubSteps` | `RopeSimulationSystem` | `void SetSubSteps(int n)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 84 |
| `SetSubSteps` | `SoftBodySystem` | `void SetSubSteps(int n)` | `YamaEngine/Physics/SoftBodySystem.cs` | 101 |
| `SetTarget` | `AICharacterController` | `void SetTarget(Vector3 target, bool run = false)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2236 |
| `SetTargetPosition` | `UnityConfigurableJoint` | `void SetTargetPosition(Vector3 position)` | `YamaEngine/Physics/UnityJointSystem.cs` | 427 |
| `SetTargetVelocity` | `UnityConfigurableJoint` | `void SetTargetVelocity(Vector3 velocity)` | `YamaEngine/Physics/UnityJointSystem.cs` | 433 |
| `SetThrottle` | `VehiclePhysicsSystem` | `void SetThrottle(float throttle)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 416 |
| `SetTransform` | `PhysicsWorld` | `void SetTransform(uint bodyId, Vector3 position, Quaternion rotation, bool activate = true)` | `YamaEngine/Physics/PhysicsWorld.cs` | 370 |
| `SetTransform` | `PhysicsWorldSystem` | `void SetTransform(int i, Vector3 pos, Quaternion rot)` | `YamaEngine/Physics/PhysicsSystem.cs` | 189 |
| `SetTransform` | `RigidBody` | `void SetTransform(PhysicsTransform transform)` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 181 |
| `SetUserData` | `PhysicsWorld` | `void SetUserData(uint bodyId, int entityId)` | `YamaEngine/Physics/PhysicsWorld.cs` | 415 |
| `SetVelocity` | `CharacterControllerSystem` | `void SetVelocity(Vector3 horizontal, float vertical)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 571 |
| `SetVoxel` | `VectorField` | `void SetVoxel(int x, int y, int z, Vector3 velocity)` | `YamaEngine/Physics/PhysicsField.cs` | 763 |
| `SetWarningLifetime` | `PhysicsDebugger` | `void SetWarningLifetime(float seconds)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1049 |
| `SetWind` | `RopeSimulationSystem` | `void SetWind(float strength, Vector3 dir)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 78 |
| `SetWindField` | `ClothSimulationSystem` | `void SetWindField(WindFieldSystem? windField)` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 122 |
| `Settings` | `CharacterController` | `CharacterSettings Settings` | `YamaEngine/Physics/CharacterController.cs` | 163 |
| `Settings` | `UnityCharacterController` | `UnityCharacterSettings Settings` | `YamaEngine/Physics/UnityCharacterController.cs` | 151 |
| `Settings` | `UnityClothComponent` | `UnityClothSettings? Settings` | `YamaEngine/Physics/UnityClothSystem.cs` | 204 |
| `SetupDefaultCar` | `VehiclePhysicsSystem` | `void SetupDefaultCar(Vector3 chassisHalfExtents)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 198 |
| `ShallowColor` | `EnhancedFluidSystem` | `Vector3 ShallowColor` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 344 |
| `Shape` | `ChildShape` | `ICollisionShape Shape` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1625 |
| `Shape` | `EnhancedPhysicsBody` | `EnhancedColliderShape Shape` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 39 |
| `Shape` | `ForceFieldComponent` | `ForceFieldShape Shape` | `YamaEngine/Physics/ForceFieldSystem.cs` | 327 |
| `Shape` | `RaycastHit` | `IntPtr Shape` | `YamaEngine/Physics/PhysXIntegration.cs` | 144 |
| `ShapeA` | `CollisionQueryInput` | `ICollisionShape ShapeA` | `YamaEngine/Physics/CollisionDispatcher.cs` | 79 |
| `ShapeB` | `CollisionQueryInput` | `ICollisionShape ShapeB` | `YamaEngine/Physics/CollisionDispatcher.cs` | 83 |
| `ShapeCollisionDispatcher` | `ShapeCollisionDispatcher` | `ShapeCollisionDispatcher()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2551 |
| `ShapeColor` | `DebugDrawConfig` | `Vector4 ShapeColor = DebugColors.White` | `YamaEngine/Physics/PhysicsDebugger.cs` | 221 |
| `ShapeColorKinematic` | `DebugDrawConfig` | `Vector4 ShapeColorKinematic = DebugColors.Green` | `YamaEngine/Physics/PhysicsDebugger.cs` | 223 |
| `ShapeColorSelected` | `DebugDrawConfig` | `Vector4 ShapeColorSelected = DebugColors.Magenta` | `YamaEngine/Physics/PhysicsDebugger.cs` | 226 |
| `ShapeColorSleeping` | `DebugDrawConfig` | `Vector4 ShapeColorSleeping = DebugColors.Blue` | `YamaEngine/Physics/PhysicsDebugger.cs` | 222 |
| `ShapeColorStatic` | `DebugDrawConfig` | `Vector4 ShapeColorStatic = DebugColors.Gray` | `YamaEngine/Physics/PhysicsDebugger.cs` | 224 |
| `ShapeColorTrigger` | `DebugDrawConfig` | `Vector4 ShapeColorTrigger = DebugColors.Yellow` | `YamaEngine/Physics/PhysicsDebugger.cs` | 225 |
| `ShapeContainer` | `ShapeContainer` | `ShapeContainer(ShapeDatabase db)` | `YamaEngine/Physics/ShapeDatabase.cs` | 913 |
| `ShapeCount` | `SerializationResult` | `int ShapeCount` | `YamaEngine/Physics/PhysicsSerialization.cs` | 122 |
| `ShapeHandle` | `ShapeHandle` | `ShapeHandle(IntPtr v)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 292 |
| `ShapeId` | `BodyDesc` | `int ShapeId` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1209 |
| `ShapeId` | `PhysicsBodyInfo` | `int ShapeId = -1` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2256 |
| `ShapeId` | `PhysicsSubShapeInfo` | `int ShapeId` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2299 |
| `ShapeId` | `SerializedBody` | `int ShapeId = -1` | `YamaEngine/Physics/PhysicsSerialization.cs` | 288 |
| `ShapeId` | `SerializedSubShape` | `int ShapeId` | `YamaEngine/Physics/PhysicsSerialization.cs` | 235 |
| `ShapeId` | `ShapeId` | `ShapeId(int value)` | `YamaEngine/Physics/ShapeDatabase.cs` | 30 |
| `ShapeId` | `ShapeInstance` | `ShapeId ShapeId` | `YamaEngine/Physics/ShapeDatabase.cs` | 866 |
| `ShapeIndexA` | `ContactPoint` | `int ShapeIndexA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 44 |
| `ShapeIndexB` | `ContactPoint` | `int ShapeIndexB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 47 |
| `ShapeInstance` | `ShapeInstance` | `ShapeInstance(ShapeId shapeId, Vector3? offset = null, Quaternion? rotation = null)` | `YamaEngine/Physics/ShapeDatabase.cs` | 874 |
| `ShapeMatchingPBDConstraint` | `ShapeMatchingPBDConstraint` | `ShapeMatchingPBDConstraint(int[] indices, Vector3[] restPositions, float stiffness = 1.0f, float beta = 0f)` | `YamaEngine/Physics/PBDSolver.cs` | 258 |
| `ShapeName` | `SelectedBodyInfo` | `string ShapeName = string.Empty` | `YamaEngine/Physics/PhysicsDebugger.cs` | 349 |
| `ShapeSettingsHandle` | `ShapeSettingsHandle` | `ShapeSettingsHandle(IntPtr v)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 281 |
| `ShapeSupport` | `ShapeSupport` | `ShapeSupport(ICollisionShape shape, Vector3 position, Quaternion rotation)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1872 |
| `ShapeType` | `BodyDebugData` | `DebugShapeType ShapeType` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2215 |
| `ShapeType` | `BuoyantBody` | `BuoyancyShapeType ShapeType` | `YamaEngine/Physics/BuoyancySystem.cs` | 370 |
| `ShapeType` | `CharacterConfig` | `CharacterShapeType ShapeType` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 89 |
| `ShapeType` | `WindAffectedBody` | `WindAffectedShapeType ShapeType` | `YamaEngine/Physics/WindFieldSystem.cs` | 296 |
| `ShapesLoaded` | `DeserializationResult` | `int ShapesLoaded` | `YamaEngine/Physics/PhysicsSerialization.cs` | 155 |
| `Shatter` | `DestructionSystem` | `List<Fragment> Shatter(Vector3[] vertices, int[] indices,` | `YamaEngine/Physics/DestructionSystem.cs` | 525 |
| `ShearStiffness` | `ClothConfig` | `float ShearStiffness = 0.7f` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 111 |
| `ShiftDown` | `Drivetrain` | `void ShiftDown()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 117 |
| `ShiftDown` | `Transmission` | `void ShiftDown()` | `YamaEngine/Physics/VehiclePhysics.cs` | 528 |
| `ShiftDown` | `VehiclePhysicsSystem` | `void ShiftDown()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 434 |
| `ShiftOrigin` | `OriginShiftCoordinator` | `void ShiftOrigin(Vector3 newOriginWorld)` | `YamaEngine/Physics/Innovations/OriginShiftCoordinator.cs` | 49 |
| `ShiftThreshold` | `OriginShiftCoordinator` | `float ShiftThreshold` | `YamaEngine/Physics/Innovations/OriginShiftCoordinator.cs` | 25 |
| `ShiftTime` | `Transmission` | `float ShiftTime = 0.2f` | `YamaEngine/Physics/VehiclePhysics.cs` | 502 |
| `ShiftTimer` | `Transmission` | `float ShiftTimer` | `YamaEngine/Physics/VehiclePhysics.cs` | 511 |
| `ShiftUp` | `Drivetrain` | `void ShiftUp()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 112 |
| `ShiftUp` | `Transmission` | `void ShiftUp()` | `YamaEngine/Physics/VehiclePhysics.cs` | 519 |
| `ShiftUp` | `VehiclePhysicsSystem` | `void ShiftUp()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 433 |
| `ShipPhysics` | `ShipPhysics` | `ShipPhysics(ShipConfig config, BuoyancySystem buoyancy, int bodyId)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1078 |
| `ShouldCollide` | `CollisionFilterMatrix` | `bool ShouldCollide(int layerA, int layerB)` | `YamaEngine/Physics/BroadphaseReal.cs` | 1019 |
| `ShouldCollide` | `CollisionFilterUtils` | `static bool ShouldCollide(CollisionFilter a, CollisionFilter b)` | `YamaEngine/Physics/BroadphaseReal.cs` | 972 |
| `ShouldCollide` | `CollisionFilterUtils` | `static bool ShouldCollide(int layerA, int maskA, int groupA,` | `YamaEngine/Physics/BroadphaseReal.cs` | 984 |
| `ShouldFracture` | `DestructionSystem` | `bool ShouldFracture(float impulse, Vector3 impactPoint, Vector3 impactNormal)` | `YamaEngine/Physics/DestructionSystem.cs` | 300 |
| `ShouldIgnore` | `QueryFilter` | `bool ShouldIgnore(uint bodyId, int entityId, bool isSensor)` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 101 |
| `ShowAABBs` | `DebugDrawConfig` | `bool ShowAABBs = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 192 |
| `ShowActiveBodies` | `DebugDrawConfig` | `bool ShowActiveBodies = true` | `YamaEngine/Physics/PhysicsDebugger.cs` | 205 |
| `ShowAngularVelocities` | `DebugDrawConfig` | `bool ShowAngularVelocities = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 200 |
| `ShowAxes` | `DebugDrawConfig` | `bool ShowAxes = true` | `YamaEngine/Physics/PhysicsDebugger.cs` | 216 |
| `ShowBodyInfo` | `DebugDrawConfig` | `bool ShowBodyInfo = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 208 |
| `ShowBroadphasePairs` | `DebugDrawConfig` | `bool ShowBroadphasePairs = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 213 |
| `ShowCenterOfMass` | `DebugDrawConfig` | `bool ShowCenterOfMass = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 206 |
| `ShowConstraintLimits` | `DebugDrawConfig` | `bool ShowConstraintLimits = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 198 |
| `ShowConstraints` | `DebugDrawConfig` | `bool ShowConstraints = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 197 |
| `ShowContactImpulses` | `DebugDrawConfig` | `bool ShowContactImpulses = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 196 |
| `ShowContactNormals` | `DebugDrawConfig` | `bool ShowContactNormals = true` | `YamaEngine/Physics/PhysicsDebugger.cs` | 195 |
| `ShowContacts` | `DebugDrawConfig` | `bool ShowContacts = true` | `YamaEngine/Physics/PhysicsDebugger.cs` | 194 |
| `ShowForces` | `DebugDrawConfig` | `bool ShowForces = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 201 |
| `ShowGrid` | `DebugDrawConfig` | `bool ShowGrid = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 215 |
| `ShowInertiaAxes` | `DebugDrawConfig` | `bool ShowInertiaAxes = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 207 |
| `ShowIslands` | `DebugDrawConfig` | `bool ShowIslands = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 203 |
| `ShowNormals` | `DebugDrawConfig` | `bool ShowNormals = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 214 |
| `ShowOverlaps` | `DebugDrawConfig` | `bool ShowOverlaps = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 211 |
| `ShowRaycasts` | `DebugDrawConfig` | `bool ShowRaycasts = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 210 |
| `ShowSelectedInfo` | `PhysicsDebugOverlay` | `bool ShowSelectedInfo` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2337 |
| `ShowShapes` | `DebugDrawConfig` | `bool ShowShapes = true` | `YamaEngine/Physics/PhysicsDebugger.cs` | 193 |
| `ShowSleepingBodies` | `DebugDrawConfig` | `bool ShowSleepingBodies = true` | `YamaEngine/Physics/PhysicsDebugger.cs` | 204 |
| `ShowStatistics` | `DebugDrawConfig` | `bool ShowStatistics = true;         // 显示统计信息` | `YamaEngine/Physics/PhysicsDebugger.cs` | 290 |
| `ShowStats` | `DebugDrawConfig` | `bool ShowStats = true` | `YamaEngine/Physics/PhysicsDebugger.cs` | 209 |
| `ShowStats` | `PhysicsDebugOverlay` | `bool ShowStats` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2336 |
| `ShowSweptShapes` | `DebugDrawConfig` | `bool ShowSweptShapes = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 212 |
| `ShowTorques` | `DebugDrawConfig` | `bool ShowTorques = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 202 |
| `ShowVelocities` | `DebugDrawConfig` | `bool ShowVelocities = false` | `YamaEngine/Physics/PhysicsDebugger.cs` | 199 |
| `ShowWarnings` | `DebugDrawConfig` | `bool ShowWarnings = true` | `YamaEngine/Physics/PhysicsDebugger.cs` | 217 |
| `ShowWarnings` | `PhysicsDebugOverlay` | `bool ShowWarnings` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2338 |
| `Shutdown` | `JoltBridge` | `static void Shutdown()` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 913 |
| `Shutdown` | `PhysXPhysicsSystem` | `void Shutdown()` | `YamaEngine/Physics/PhysXIntegration.cs` | 484 |
| `Shutdown` | `PhysicsJobSystem` | `void Shutdown()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 880 |
| `SimpleActionJob` | `SimpleActionJob` | `SimpleActionJob(string name, Action action)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1736 |
| `SimpleMove` | `UnityCharacterController` | `void SimpleMove(Vector2 input, bool run, float dt, Vector3 gravity)` | `YamaEngine/Physics/UnityCharacterController.cs` | 316 |
| `Simplex` | `GJKResult` | `GJKSimplex Simplex` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1029 |
| `SimplifyConvexHull` | `SimplifyStrategy` | `static Vector3[] SimplifyConvexHull(Vector3[] vertices, int targetCount)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 2000 |
| `Simulate` | `RaycastSuspension` | `float Simulate(PhysicsWorld world, uint bodyId, Vector3 bodyPos,` | `YamaEngine/Physics/VehiclePhysics.cs` | 196 |
| `SimulateSpeed` | `PhysicsSceneConfig` | `float SimulateSpeed` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 46 |
| `SimulateSpeed` | `PhysicsSceneInstance` | `float SimulateSpeed` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 112 |
| `SimulationTime` | `SPHSimulator` | `float SimulationTime` | `YamaEngine/Physics/FluidParticleSystem.cs` | 252 |
| `SimulatorCount` | `UnityClothSystemManager` | `int SimulatorCount` | `YamaEngine/Physics/UnityClothSystem.cs` | 570 |
| `Size` | `AABB` | `Vector3 Size` | `YamaEngine/Physics/BroadphaseSystem.cs` | 58 |
| `Size` | `CollisionShape` | `Vector3 Size` | `YamaEngine/Physics/CollisionBaker.cs` | 134 |
| `Size` | `DebrisParticle` | `float Size` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 676 |
| `Size` | `DebugText` | `float Size` | `YamaEngine/Physics/PhysicsDebugger.cs` | 177 |
| `Sizes` | `ParticleData` | `float[] Sizes` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 203 |
| `SkidSteerStrength` | `TankExtension` | `float SkidSteerStrength = 2f` | `YamaEngine/Physics/VehiclePhysics.cs` | 836 |
| `SkinWidth` | `CharacterControllerConfig` | `float SkinWidth` | `YamaEngine/Physics/CharacterControllerReal.cs` | 57 |
| `Sleep` | `RigidbodyComponent` | `void Sleep()` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 368 |
| `SleepAccelerationThreshold` | `PhysicsEngineEnhanced` | `float SleepAccelerationThreshold` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 116 |
| `SleepAngularVelocityThreshold` | `PhysicsWorldV2Settings` | `float SleepAngularVelocityThreshold = 0.05f` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 62 |
| `SleepDelay` | `SleepSettings` | `float SleepDelay` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 771 |
| `SleepEnabled` | `SleepManager` | `bool SleepEnabled = true` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1694 |
| `SleepEnabled` | `SleepSettings` | `bool SleepEnabled` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 774 |
| `SleepLinearVelocityThreshold` | `PhysicsWorldV2Settings` | `float SleepLinearVelocityThreshold = 0.05f` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 59 |
| `SleepManager` | `SleepManager` | `SleepManager(SleepSettings settings)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1697 |
| `SleepMode` | `RigidbodyComponent` | `RigidbodySleepMode SleepMode` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 250 |
| `SleepScope` | `PhysicsProfilerExtensions` | `static ProfileScope SleepScope(this PhysicsProfiler p)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 778 |
| `SleepSpeedThreshold` | `DestructibleSystem` | `float SleepSpeedThreshold = 0.25f` | `YamaEngine/Physics/DestructibleSystem.cs` | 516 |
| `SleepTime` | `ParticleSystemConfig` | `float SleepTime` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 92 |
| `SleepTime` | `PhysicsPipeline` | `float SleepTime = 1f` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1348 |
| `SleepTime` | `SleepCheckJob` | `float SleepTime = 1f` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 556 |
| `SleepTimeMs` | `PipelineStats` | `double SleepTimeMs` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1360 |
| `SleepTimeRequired` | `DestructibleSystem` | `float SleepTimeRequired = 1.5f` | `YamaEngine/Physics/DestructibleSystem.cs` | 519 |
| `SleepTimeRequired` | `PhysicsEngineEnhanced` | `float SleepTimeRequired` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 117 |
| `SleepTimeThreshold` | `PhysicsWorldV2Settings` | `float SleepTimeThreshold = 1.0f` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 65 |
| `SleepTimeThreshold` | `RagdollConfig` | `float SleepTimeThreshold = 1f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 495 |
| `SleepTimeThreshold` | `SleepManager` | `float SleepTimeThreshold = 1f;           // 秒` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1687 |
| `SleepTimeThreshold` | `UnityClothSettings` | `float SleepTimeThreshold = 2f` | `YamaEngine/Physics/UnityClothSystem.cs` | 195 |
| `SleepTimer` | `BodyDebugData` | `float SleepTimer` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2208 |
| `SleepTimer` | `EnhancedPhysicsBody` | `float SleepTimer` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 56 |
| `SleepTimer` | `IslandDebugData` | `float SleepTimer` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2266 |
| `SleepTimer` | `PhysicsBodyInfo` | `float SleepTimer` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2263 |
| `SleepTimer` | `RagdollBone` | `float SleepTimer` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 179 |
| `SleepTimer` | `SelectedBodyInfo` | `float SleepTimer` | `YamaEngine/Physics/PhysicsDebugger.cs` | 348 |
| `SleepTimer` | `SerializedBody` | `float SleepTimer` | `YamaEngine/Physics/PhysicsSerialization.cs` | 299 |
| `SleepTimers` | `ParticleData` | `float[] SleepTimers` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 212 |
| `SleepTimers` | `SleepCheckJob` | `float[] SleepTimers = Array.Empty<float>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 553 |
| `SleepVelocity` | `ParticleSystemConfig` | `float SleepVelocity` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 91 |
| `SleepVelocityThreshold` | `PhysicsEngineEnhanced` | `float SleepVelocityThreshold` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 115 |
| `SleepVelocityThreshold` | `UnityClothSettings` | `float SleepVelocityThreshold = 0.1f` | `YamaEngine/Physics/UnityClothSystem.cs` | 192 |
| `Sleeping` | `PipelineStats` | `ReadOnlySpan<bool> Sleeping` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1543 |
| `Sleeping` | `SleepCheckJob` | `bool[] Sleeping = Array.Empty<bool>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 552 |
| `SleepingBodyCount` | `DebugStatsSnapshot` | `int SleepingBodyCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 309 |
| `SleepingBodyCount` | `PhysicsWorldStats` | `int SleepingBodyCount` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 311 |
| `SleepingBodyCount` | `SerializedStats` | `int SleepingBodyCount` | `YamaEngine/Physics/PhysicsSerialization.cs` | 335 |
| `SleepingCount` | `PipelineStats` | `int SleepingCount` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1363 |
| `SleepingCount` | `SleepManager` | `int SleepingCount` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1706 |
| `SleepingLifetime` | `DestructibleSystem` | `float SleepingLifetime = 10f` | `YamaEngine/Physics/DestructibleSystem.cs` | 522 |
| `SleepingTimer` | `ChunkState` | `float SleepingTimer` | `YamaEngine/Physics/DestructibleSystem.cs` | 571 |
| `Slerp` | `PhysicsQuaternion` | `static PhysicsQuaternion Slerp(PhysicsQuaternion a, PhysicsQuaternion b, float t)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 429 |
| `Slerp` | `PhysicsVector3` | `static PhysicsVector3 Slerp(PhysicsVector3 a, PhysicsVector3 b, float t)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 187 |
| `SliceConvexHull` | `DestructionSystem` | `(Fragment? positive, Fragment? negative) SliceConvexHull(` | `YamaEngine/Physics/DestructionSystem.cs` | 204 |
| `SliceMultiple` | `DestructionSystem` | `List<Fragment> SliceMultiple(Vector3[] vertices, int[] indices,` | `YamaEngine/Physics/DestructionSystem.cs` | 261 |
| `SlideAcceleration` | `CharacterConfig` | `float SlideAcceleration` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 185 |
| `SlideDeceleration` | `CharacterConfig` | `float SlideDeceleration` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 188 |
| `SlideMinSpeed` | `CharacterConfig` | `float SlideMinSpeed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 182 |
| `SlidePressed` | `CharacterInput` | `bool SlidePressed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 381 |
| `SliderJoint` | `SliderJoint` | `SliderJoint(RigidBody bodyA, RigidBody bodyB,` | `YamaEngine/Physics/ConstraintSystem.cs` | 565 |
| `SlipAngle` | `WheelComponent` | `float SlipAngle` | `YamaEngine/Physics/VehiclePhysics.cs` | 285 |
| `SlipRatio` | `WheelComponent` | `float SlipRatio` | `YamaEngine/Physics/VehiclePhysics.cs` | 282 |
| `Slop` | `PhysicsEngineEnhanced` | `float Slop` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 121 |
| `Slop` | `SolverSettings` | `float Slop` | `YamaEngine/Physics/CollisionSolverReal.cs` | 212 |
| `Slope` | `ContactConstraint` | `float Slope` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 349 |
| `SlopeLimit` | `UnityCharacterSettings` | `float SlopeLimit = 50f` | `YamaEngine/Physics/UnityCharacterController.cs` | 51 |
| `SmallCreature` | `CharacterPresets` | `static CharacterConfig SmallCreature` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1870 |
| `Smoke` | `ParticleEffectPresets` | `static ParticleEmitterConfig Smoke` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1184 |
| `SmoothDamp` | `MathHelper` | `static float SmoothDamp(float current, float target, ref float velocity,` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1559 |
| `SmoothingRadius` | `FluidConfig` | `float SmoothingRadius` | `YamaEngine/Physics/FluidParticleSystem.cs` | 153 |
| `Smoothstep` | `Falloff` | `static float Smoothstep(float t)` | `YamaEngine/Physics/PhysicsField.cs` | 92 |
| `Snow` | `ParticleEffectPresets` | `static ParticleEmitterConfig Snow` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1251 |
| `SoftBodyParticle` | `SoftBodyParticle` | `SoftBodyParticle(Vector3 position, float mass, float radius = 0.05f)` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 25 |
| `SoftBodyPhysicsSystem` | `SoftBodyPhysicsSystem` | `SoftBodyPhysicsSystem(int maxParticles = 256)` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 121 |
| `SoftBodyRigidbodyCollider` | `SoftBodyRigidbodyCollider` | `SoftBodyRigidbodyCollider(SoftBodySystem softBody)` | `YamaEngine/Physics/SoftBodySystem.cs` | 574 |
| `SoftBodySpring` | `SoftBodySpring` | `SoftBodySpring(int a, int b, float restLength, float stiffness, float damping, SoftBodySpringType type)` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 55 |
| `SoftSpring` | `SoftSpring` | `SoftSpring(int a, int b, float restLength, float stiffness, float damping, SpringType type)` | `YamaEngine/Physics/SoftBodySystem.cs` | 51 |
| `Softness` | `ConeTwistConstraint` | `float Softness = 0.8f` | `YamaEngine/Physics/CollisionSolverReal.cs` | 931 |
| `Softness` | `ConeTwistJoint` | `float Softness` | `YamaEngine/Physics/ConstraintSystem.cs` | 939 |
| `Softness` | `ConstraintData` | `float Softness` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 179 |
| `Softness` | `ConstraintDesc` | `float Softness` | `YamaEngine/Physics/ConstraintSolver.cs` | 640 |
| `Softness` | `PhysicsIsland` | `float Softness` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 215 |
| `Softness` | `PointConstraint` | `float Softness = 0.0f` | `YamaEngine/Physics/CollisionSolverReal.cs` | 611 |
| `Softness` | `RagdollJoint` | `float Softness = 0.1f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 439 |
| `Softness` | `SolverSettings` | `float Softness` | `YamaEngine/Physics/CollisionSolverReal.cs` | 209 |
| `Solve` | `BallSocketJoint` | `void Solve(float dt)` | `YamaEngine/Physics/ConstraintSystem.cs` | 1095 |
| `Solve` | `ConeTwistJoint` | `void Solve(float dt)` | `YamaEngine/Physics/ConstraintSystem.cs` | 962 |
| `Solve` | `ConstraintSolver` | `void Solve(System.Span<Vector3> positions, System.Span<Quaternion> rotations, float dt)` | `YamaEngine/Physics/ConstraintSolver.cs` | 132 |
| `Solve` | `DistanceJoint` | `void Solve(float dt)` | `YamaEngine/Physics/ConstraintSystem.cs` | 209 |
| `Solve` | `FixedJoint` | `void Solve(float dt)` | `YamaEngine/Physics/ConstraintSystem.cs` | 838 |
| `Solve` | `HingeJoint` | `void Solve(float dt)` | `YamaEngine/Physics/ConstraintSystem.cs` | 340 |
| `Solve` | `ParticleConstraintSystem` | `void Solve(float dt)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1441 |
| `Solve` | `SliderJoint` | `void Solve(float dt)` | `YamaEngine/Physics/ConstraintSystem.cs` | 575 |
| `Solve` | `SpringJoint` | `void Solve(float dt)` | `YamaEngine/Physics/ConstraintSystem.cs` | 749 |
| `SolveAll` | `JacobianSolver` | `void SolveAll(float dt)` | `YamaEngine/Physics/ConstraintSystem.cs` | 1266 |
| `SolveDamping` | `ContactSolverEnhanced` | `void SolveDamping(IRigidBodyProxy body, float dt)` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 432 |
| `SolveDamping` | `SequentialImpulseSolver` | `void SolveDamping(IRigidBodyProxy body, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 466 |
| `SolveFrictionImpulse` | `SequentialImpulseSolver` | `PhysicsVector3 SolveFrictionImpulse(` | `YamaEngine/Physics/CollisionSolverReal.cs` | 407 |
| `SolveIsland` | `ConstraintSolver` | `void SolveIsland(List<BodySlot> bodies, List<ConstraintData> constraints,` | `YamaEngine/Physics/ConstraintSolver.cs` | 100 |
| `SolveIsland` | `ContactSolver` | `void SolveIsland(List<BodySlot> bodies, List<ContactPoint> contacts,` | `YamaEngine/Physics/ContactSolver.cs` | 76 |
| `SolveJoints` | `RagdollController` | `void SolveJoints(float dt)` | `YamaEngine/Physics/RagdollSystem.cs` | 769 |
| `SolveNormalImpulse` | `SequentialImpulseSolver` | `float SolveNormalImpulse(` | `YamaEngine/Physics/CollisionSolverReal.cs` | 359 |
| `SolvePosition` | `ConeTwistConstraint` | `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1002 |
| `SolvePosition` | `Constraint` | `virtual void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/Constraints.cs` | 150 |
| `SolvePosition` | `ContactConstraint` | `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1391 |
| `SolvePosition` | `Dof6SpringConstraint` | `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1211 |
| `SolvePosition` | `GearConstraint` | `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1275 |
| `SolvePosition` | `PointConstraint` | `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 654 |
| `SolvePosition` | `PulleyConstraint` | `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1339 |
| `SolvePosition` | `SolverConstraint` | `abstract void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 597 |
| `SolvePosition` | `SolverDistanceConstraint` | `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1080 |
| `SolvePosition` | `SolverHingeConstraint` | `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 781 |
| `SolvePosition` | `SolverSliderConstraint` | `override void SolvePosition(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 895 |
| `SolvePositionConstraints` | `ContactSolverEnhanced` | `void SolvePositionConstraints(` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 313 |
| `SolvePositionConstraints` | `PositionConstraintSolver` | `void SolvePositionConstraints(` | `YamaEngine/Physics/CollisionSolverReal.cs` | 493 |
| `SolveRollingFriction` | `SequentialImpulseSolver` | `PhysicsVector3 SolveRollingFriction(` | `YamaEngine/Physics/CollisionSolverReal.cs` | 446 |
| `SolveVelocity` | `ConeTwistConstraint` | `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 947 |
| `SolveVelocity` | `Constraint` | `virtual void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/Constraints.cs` | 144 |
| `SolveVelocity` | `ContactConstraint` | `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1385 |
| `SolveVelocity` | `Dof6SpringConstraint` | `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1147 |
| `SolveVelocity` | `GearConstraint` | `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1254 |
| `SolveVelocity` | `PointConstraint` | `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 630 |
| `SolveVelocity` | `PulleyConstraint` | `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1302 |
| `SolveVelocity` | `SolverConstraint` | `abstract void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 594 |
| `SolveVelocity` | `SolverDistanceConstraint` | `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1047 |
| `SolveVelocity` | `SolverHingeConstraint` | `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 715 |
| `SolveVelocity` | `SolverSliderConstraint` | `override void SolveVelocity(IRigidBodyProxy[] bodies, float dt)` | `YamaEngine/Physics/CollisionSolverReal.cs` | 838 |
| `SolveVelocityConstraints` | `ContactSolverEnhanced` | `void SolveVelocityConstraints(` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 142 |
| `SolveVelocityConstraints` | `SequentialImpulseSolver` | `void SolveVelocityConstraints(` | `YamaEngine/Physics/CollisionSolverReal.cs` | 269 |
| `Solver` | `RagdollInstance` | `JacobianSolver Solver` | `YamaEngine/Physics/RagdollSystem.cs` | 122 |
| `SolverDistanceConstraint` | `SolverDistanceConstraint` | `SolverDistanceConstraint(int bodyA, int bodyB,` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1038 |
| `SolverHingeConstraint` | `SolverHingeConstraint` | `SolverHingeConstraint(int bodyA, int bodyB,` | `YamaEngine/Physics/CollisionSolverReal.cs` | 695 |
| `SolverIterations` | `ClothSimulationSystem` | `int SolverIterations` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 92 |
| `SolverIterations` | `PhysicsEngineEnhanced` | `int SolverIterations` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 113 |
| `SolverIterations` | `PhysicsPipeline` | `int SolverIterations = 8` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1350 |
| `SolverIterations` | `RagdollConfig` | `int SolverIterations = 10` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 496 |
| `SolverIterations` | `UnityClothSettings` | `int SolverIterations = 5` | `YamaEngine/Physics/UnityClothSystem.cs` | 180 |
| `SolverMs` | `FrameStats` | `double SolverMs` | `YamaEngine/Physics/PhysicsProfiler.cs` | 115 |
| `SolverScope` | `PhysicsProfilerExtensions` | `static ProfileScope SolverScope(this PhysicsProfiler p)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 772 |
| `SolverSliderConstraint` | `SolverSliderConstraint` | `SolverSliderConstraint(int bodyA, int bodyB,` | `YamaEngine/Physics/CollisionSolverReal.cs` | 823 |
| `SolverThreshold` | `PerformanceWarningConfig` | `double SolverThreshold = 6.0` | `YamaEngine/Physics/PhysicsProfiler.cs` | 616 |
| `SolverTimeMs` | `DebugStatsSnapshot` | `float SolverTimeMs` | `YamaEngine/Physics/PhysicsDebugger.cs` | 324 |
| `SolverTimeMs` | `PipelineStats` | `double SolverTimeMs` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1358 |
| `SolverTolerance` | `JacobianSolver` | `float SolverTolerance` | `YamaEngine/Physics/ConstraintSystem.cs` | 1187 |
| `Sources` | `MagnetismSystem` | `IReadOnlyList<MagneticSource> Sources` | `YamaEngine/Physics/MagnetismSystem.cs` | 243 |
| `Spacing` | `ClothConfig` | `float Spacing = 0.1f` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 105 |
| `Spacing` | `UnityClothSettings` | `float Spacing = 0.1f` | `YamaEngine/Physics/UnityClothSystem.cs` | 156 |
| `SpanRef` | `SpanRef` | `SpanRef(List<T> list)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 492 |
| `Sparks` | `ParticleEffectPresets` | `static ParticleEmitterConfig Sparks` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1162 |
| `SpatialGridCellSize` | `ParticleSystemConfig` | `int SpatialGridCellSize` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 89 |
| `SpatialHash` | `SpatialHash` | `SpatialHash(float cellSize = 4f)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1192 |
| `SpatialHashGrid` | `SpatialHashGrid` | `SpatialHashGrid(float cellSize)` | `YamaEngine/Physics/BroadphaseReal.cs` | 750 |
| `SpatialHashGrid` | `SpatialHashGrid` | `SpatialHashGrid(float cellSize, int capacity)` | `YamaEngine/Physics/BroadphaseReal.cs` | 881 |
| `Spawn` | `WheeledVehicleComponent` | `void Spawn(PhysicsWorld world, Vector3 position, Quaternion rotation)` | `YamaEngine/Physics/VehiclePhysics.cs` | 947 |
| `SpeculativeContactDistance` | `NativePhysicsSettings` | `float SpeculativeContactDistance` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 97 |
| `SpeculativeContactDistance` | `PhysicsWorldSettings` | `float SpeculativeContactDistance = 0.02f` | `YamaEngine/Physics/PhysicsWorld.cs` | 38 |
| `Speed` | `CharacterEvent` | `float Speed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1995 |
| `Speed` | `CharacterOutput` | `float Speed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 453 |
| `Speed` | `ShipConfig` | `float Speed` | `YamaEngine/Physics/BuoyancySystem.cs` | 1041 |
| `Speed` | `ShipPhysics` | `float Speed` | `YamaEngine/Physics/BuoyancySystem.cs` | 1075 |
| `SpeedAtImpact` | `CcdEvent` | `float SpeedAtImpact` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 153 |
| `SpeedColorMax` | `DebugDrawConfig` | `float SpeedColorMax = 20f;          // 速度着色的最大值` | `YamaEngine/Physics/PhysicsDebugger.cs` | 294 |
| `SpeedKmh` | `VehiclePhysicsSystem` | `float SpeedKmh` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 160 |
| `SpeedKmh` | `WheeledVehicleComponent` | `float SpeedKmh` | `YamaEngine/Physics/VehiclePhysics.cs` | 942 |
| `SpeedVariance` | `ParticleEmitterConfig` | `float SpeedVariance = 1f` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 137 |
| `Sphere` | `ClothCollider` | `static ClothCollider Sphere(Vector3 center, float radius)` | `YamaEngine/Physics/UnityClothSystem.cs` | 100 |
| `Sphere` | `ForceFieldShape` | `static ForceFieldShape Sphere(Vector3 center, float radius)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 123 |
| `Sphere` | `PhysicsFieldVolume` | `static PhysicsFieldVolume Sphere(Vector3 center, float radius,` | `YamaEngine/Physics/PhysicsField.cs` | 144 |
| `Sphere` | `RigidColliderProxy` | `static RigidColliderProxy Sphere(Vector3 center, float radius, float inverseMass = 0f)` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 83 |
| `SphereAABB` | `ShapeQuery` | `static bool SphereAABB(Vector3 center, float radius, Vector3 min, Vector3 max)` | `YamaEngine/Physics/ShapeDatabase.cs` | 839 |
| `SphereBox` | `CollisionDispatcher` | `static void SphereBox(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 436 |
| `SphereCapsule` | `CollisionDispatcher` | `static void SphereCapsule(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 491 |
| `SphereCast` | `PhysicsEngineEnhanced` | `RayHitEnhanced? SphereCast(Vector3 origin, float radius, Vector3 direction, float maxDist)` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 538 |
| `SphereCast` | `RaycastSystem` | `RaycastHitEx SphereCast(` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 239 |
| `SphereInertia` | `RigidBodyDynamics` | `static Matrix4x4 SphereInertia(float mass, float radius)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 35 |
| `SpherePlane` | `CollisionDispatcher` | `static void SpherePlane(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 539 |
| `SphereRadius` | `BodyDebugData` | `float SphereRadius` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2217 |
| `SphereRadius` | `BuoyantBody` | `float SphereRadius` | `YamaEngine/Physics/BuoyancySystem.cs` | 371 |
| `SphereRadius` | `CollisionShape` | `float SphereRadius` | `YamaEngine/Physics/CollisionBaker.cs` | 94 |
| `SphereRadius` | `PhysicsFieldVolume` | `float SphereRadius` | `YamaEngine/Physics/PhysicsField.cs` | 132 |
| `SphereRadius` | `PhysicsShapeInfo` | `float SphereRadius = 0.5f` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2278 |
| `SphereRadius` | `SerializedShape` | `float SphereRadius` | `YamaEngine/Physics/PhysicsSerialization.cs` | 214 |
| `SphereRadius` | `WindAffectedBody` | `float SphereRadius` | `YamaEngine/Physics/WindFieldSystem.cs` | 297 |
| `SphereShape` | `SphereShape` | `SphereShape(float radius)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1088 |
| `SphereShapeData` | `SphereShapeData` | `SphereShapeData(PhysicsVector3 center, float radius)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1581 |
| `SphereSphere` | `CollisionDispatcher` | `static void SphereSphere(ref CollisionQueryInput input, ref CollisionQueryOutput output)` | `YamaEngine/Physics/CollisionDispatcher.cs` | 396 |
| `SphereSphere` | `CollisionUtils` | `static bool SphereSphere(Vector3 ca, float ra, Vector3 cb, float rb, out ContactPoint cp)` | `YamaEngine/Physics/PhysicsSystem.cs` | 106 |
| `SphereSweep` | `SweepTester` | `static SweepResult SphereSweep(` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 813 |
| `SphericalJoint` | `SphericalJoint` | `SphericalJoint(RigidBody bodyA, RigidBody bodyB,` | `YamaEngine/Physics/ConstraintSystem.cs` | 1147 |
| `SpikeMultiplier` | `PerformanceWarningConfig` | `double SpikeMultiplier = 3.0;           // 超过平均N倍算spike` | `YamaEngine/Physics/PhysicsProfiler.cs` | 622 |
| `SpikyGradient` | `SPHKernel` | `static float SpikyGradient(float r, float h)` | `YamaEngine/Physics/FluidParticleSystem.cs` | 96 |
| `SpikyKernelGradient` | `FluidSimulationSystem` | `float SpikyKernelGradient(float r)` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 448 |
| `Splash` | `ParticleEffectPresets` | `static ParticleEmitterConfig Splash` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1274 |
| `SprayCount` | `EnhancedFluidStats` | `int SprayCount` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 803 |
| `SprayThreshold` | `EnhancedFluidSystem` | `float SprayThreshold` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 350 |
| `Spring` | `JointDrive` | `float Spring` | `YamaEngine/Physics/UnityJointSystem.cs` | 42 |
| `SpringCount` | `ClothGPUSimulator` | `int SpringCount` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 446 |
| `SpringCount` | `SoftBodyPhysicsSystem` | `int SpringCount` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 118 |
| `SpringCount` | `SoftBodySystem` | `int SpringCount` | `YamaEngine/Physics/SoftBodySystem.cs` | 88 |
| `SpringDamper` | `UnitySpringJoint` | `float SpringDamper` | `YamaEngine/Physics/UnityJointSystem.cs` | 286 |
| `SpringForce` | `SpringForce` | `SpringForce(Vector3 anchor, Vector3 localAttach, float restLength,` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 521 |
| `SpringJoint` | `SpringJoint` | `SpringJoint(RigidBody bodyA, RigidBody bodyB,` | `YamaEngine/Physics/ConstraintSystem.cs` | 738 |
| `SpringStiffness` | `RaycastSuspension` | `float SpringStiffness = 35000f` | `YamaEngine/Physics/VehiclePhysics.cs` | 155 |
| `SpringStiffness` | `UnitySpringJoint` | `float SpringStiffness` | `YamaEngine/Physics/UnityJointSystem.cs` | 283 |
| `Springs` | `ClothComponent` | `ClothSpring[]? Springs` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 152 |
| `Springs` | `ClothSimulator` | `ClothSpring[]? Springs` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 173 |
| `SprintMultiplier` | `CharacterSettings` | `float SprintMultiplier = 1.8f` | `YamaEngine/Physics/CharacterController.cs` | 62 |
| `StabilizeBody` | `StabilityParams` | `void StabilizeBody(` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1382 |
| `StabilizeTorque` | `MotorcycleExtension` | `float StabilizeTorque = 500f` | `YamaEngine/Physics/VehiclePhysics.cs` | 809 |
| `Stage` | `CollisionEvent` | `CollisionEventStage Stage` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 40 |
| `Stage` | `CookingProgressEventArgs` | `string Stage` | `YamaEngine/Physics/CollisionBaker.cs` | 1649 |
| `Start` | `GizmoLine` | `Vector3 Start` | `YamaEngine/Physics/ForceFieldSystem.cs` | 891 |
| `StartIndex` | `BroadphaseJob` | `int StartIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 223 |
| `StartIndex` | `CollisionPair` | `int StartIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 279 |
| `StartIndex` | `ContactConstraint` | `int StartIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 353 |
| `StartIndex` | `IntegratePositionJob` | `int StartIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 502 |
| `StartIndex` | `IntegrateVelocityJob` | `int StartIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 462 |
| `StartIndex` | `ParallelForJob` | `int StartIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 125 |
| `StartIndex` | `SleepCheckJob` | `int StartIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 547 |
| `StartIndex` | `UpdateAabbJob` | `int StartIndex` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 427 |
| `StartRagdoll` | `RagdollController` | `void StartRagdoll(PhysicsVector3 initialVelocity)` | `YamaEngine/Physics/RagdollSystem.cs` | 624 |
| `StartRecording` | `CharacterInputRecorder` | `void StartRecording()` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2400 |
| `StartSize` | `ParticleEmitterConfig` | `float StartSize = 0.05f` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 143 |
| `StartTriangle` | `BVHNode` | `int StartTriangle` | `YamaEngine/Physics/CollisionBaker.cs` | 346 |
| `StartTriangle` | `TriangleMeshSubMesh` | `int StartTriangle` | `YamaEngine/Physics/CollisionBaker.cs` | 318 |
| `State` | `BodyDebugData` | `BodyDebugState State` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2204 |
| `State` | `CharacterController` | `CharacterStateSnapshot State` | `YamaEngine/Physics/CharacterController.cs` | 169 |
| `State` | `CharacterControllerReal` | `CharacterControllerState State` | `YamaEngine/Physics/CharacterControllerReal.cs` | 176 |
| `State` | `CharacterControllerSystem` | `CharacterState State` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 519 |
| `State` | `CharacterDebugInfo` | `CharacterState State` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2042 |
| `State` | `CharacterOutput` | `CharacterState State` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 411 |
| `State` | `CharacterStateSnapshotNetwork` | `CharacterState State` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2311 |
| `State` | `ChunkState` | `ChunkState State = ChunkState.Active` | `YamaEngine/Physics/DestructibleSystem.cs` | 569 |
| `State` | `JobNode` | `JobState State = JobState.Created` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1200 |
| `State` | `RagdollController` | `RagdollState State` | `YamaEngine/Physics/RagdollSystem.cs` | 597 |
| `State` | `RigidBody` | `BodyState State` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 89 |
| `State` | `SelectedBodyInfo` | `BodyDebugState State` | `YamaEngine/Physics/PhysicsDebugger.cs` | 344 |
| `State` | `UnityCharacterController` | `UnityCharacterState State` | `YamaEngine/Physics/UnityCharacterController.cs` | 154 |
| `StaticBodyCount` | `DebugStatsSnapshot` | `int StaticBodyCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 310 |
| `StaticBodyCount` | `PhysXWorld` | `int StaticBodyCount` | `YamaEngine/Physics/PhysXIntegration.cs` | 194 |
| `StaticBodyCount` | `SerializedStats` | `int StaticBodyCount` | `YamaEngine/Physics/PhysicsSerialization.cs` | 336 |
| `StaticFriction` | `ContactMaterialParams` | `float StaticFriction` | `YamaEngine/Physics/PhysicsMaterial.cs` | 381 |
| `StaticFriction` | `EnhancedContactSolverData` | `float StaticFriction` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 82 |
| `StaticFriction` | `FrictionConfig` | `float StaticFriction` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 33 |
| `StaticFriction` | `PhysicsMaterial` | `float StaticFriction` | `YamaEngine/Physics/PhysicsMaterial.cs` | 50 |
| `StaticFriction` | `PhysicsMaterialEnhanced` | `float StaticFriction` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 20 |
| `Stats` | `DebugSnapshot` | `DebugStatsSnapshot Stats` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2303 |
| `Stats` | `PhysicsJobSystem` | `ref JobStats Stats` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 812 |
| `Stats` | `PhysicsSceneData` | `SerializedStats? Stats` | `YamaEngine/Physics/PhysicsSerialization.cs` | 204 |
| `Stats` | `PipelineStats` | `PipelineStats Stats` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1365 |
| `StatsPosition` | `PhysicsDebugOverlay` | `Vector2 StatsPosition` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2333 |
| `SteerAngle` | `WheelComponent` | `float SteerAngle` | `YamaEngine/Physics/VehiclePhysics.cs` | 273 |
| `SteerSpeed` | `VehiclePhysicsSystem` | `float SteerSpeed = 3f;            // 转向回正速度` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 154 |
| `Steering` | `WheeledVehicleComponent` | `SteeringSystem Steering` | `YamaEngine/Physics/VehiclePhysics.cs` | 908 |
| `Step` | `ClothSimulationSystem` | `void Step(float deltaTime)` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 247 |
| `Step` | `FluidSimulationSystem` | `void Step(float deltaTime)` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 233 |
| `Step` | `PBDSolver` | `void Step(float deltaTime)` | `YamaEngine/Physics/PBDSolver.cs` | 474 |
| `Step` | `PhysXWorld` | `void Step(float deltaTime)` | `YamaEngine/Physics/PhysXIntegration.cs` | 335 |
| `Step` | `PhysicsEngineEnhanced` | `void Step(float dt)` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 152 |
| `Step` | `PhysicsSceneInstance` | `int Step(float deltaTime)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 149 |
| `Step` | `PhysicsWorld` | `void Step(float deltaTime, int collisionSteps)` | `YamaEngine/Physics/PhysicsWorld.cs` | 171 |
| `Step` | `PhysicsWorld` | `void Step(float deltaTime)` | `YamaEngine/Physics/PhysicsWorld.cs` | 181 |
| `Step` | `PhysicsWorldReal` | `void Step()` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 277 |
| `Step` | `PhysicsWorldReal` | `void Step(float dt)` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 283 |
| `Step` | `PhysicsWorldStats` | `void Step(float deltaTime)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 437 |
| `Step` | `PhysicsWorldSystem` | `void Step(float dt)` | `YamaEngine/Physics/PhysicsSystem.cs` | 191 |
| `Step` | `PipelineStats` | `void Step(float dt)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1404 |
| `Step` | `RopeSimulationSystem` | `void Step(float dt)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 200 |
| `Step` | `SPHSimulator` | `void Step(float dt)` | `YamaEngine/Physics/FluidParticleSystem.cs` | 323 |
| `Step` | `SoftBodyPhysicsSystem` | `void Step(float deltaTime)` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 231 |
| `Step` | `SoftBodySystem` | `void Step(float dt)` | `YamaEngine/Physics/SoftBodySystem.cs` | 276 |
| `Step` | `UnityClothSimulator` | `void Step(float dt, Vector3 gravity)` | `YamaEngine/Physics/UnityClothSystem.cs` | 365 |
| `Step` | `UnityClothSystemManager` | `void Step(int entityId, float dt, Vector3 gravity)` | `YamaEngine/Physics/UnityClothSystem.cs` | 617 |
| `StepAdaptive` | `AdaptiveSubstepper` | `void StepAdaptive(PhysicsWorld world, float dt)` | `YamaEngine/Physics/Innovations/AdaptiveSubstepper.cs` | 83 |
| `StepAll` | `PhysicsSceneManager` | `void StepAll(float deltaTime)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 317 |
| `StepAll` | `UnityClothSystemManager` | `void StepAll(float dt, Vector3 gravity)` | `YamaEngine/Physics/UnityClothSystem.cs` | 605 |
| `StepAndSync` | `PhysicsDemoSetup` | `void StepAndSync(float dt)` | `YamaEngine/Physics/PhysicsDemoScene.cs` | 300 |
| `StepAndSyncWithAccumulator` | `PhysicsDemoSetup` | `void StepAndSyncWithAccumulator(float frameDt)` | `YamaEngine/Physics/PhysicsDemoScene.cs` | 310 |
| `StepCPU` | `ClothSimulator` | `void StepCPU(float dt, Vector3 gravity, Vector3 collisionCenter)` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 256 |
| `StepCount` | `RagdollPhysicsSystem` | `int StepCount` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 781 |
| `StepCount` | `RagdollSnapshot` | `int StepCount` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 2048 |
| `StepGPU` | `ClothSimulator` | `void StepGPU(float dt, Vector3 gravity, Vector3 collisionCenter, RHICommandList cmd)` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 401 |
| `StepHeight` | `CharacterConfig` | `float StepHeight` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 155 |
| `StepHeight` | `CharacterControllerConfig` | `float StepHeight` | `YamaEngine/Physics/CharacterControllerReal.cs` | 51 |
| `StepHeight` | `CharacterSettings` | `float StepHeight = 0.3f` | `YamaEngine/Physics/CharacterController.cs` | 56 |
| `StepHeight` | `UnityCharacterSettings` | `float StepHeight = 0.3f` | `YamaEngine/Physics/UnityCharacterController.cs` | 54 |
| `StepHeightClimbed` | `UnityCharacterState` | `float StepHeightClimbed` | `YamaEngine/Physics/UnityCharacterController.cs` | 124 |
| `StepScene` | `PhysicsSceneManager` | `void StepScene(PhysicsSceneHandle handle, float deltaTime)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 328 |
| `StepTimeMs` | `DebugStatsSnapshot` | `float StepTimeMs` | `YamaEngine/Physics/PhysicsDebugger.cs` | 321 |
| `StepWithAccumulator` | `PhysicsWorldReal` | `void StepWithAccumulator(float frameDt)` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 771 |
| `StickToFloorDistance` | `CharacterSettings` | `float StickToFloorDistance = 0.05f` | `YamaEngine/Physics/CharacterController.cs` | 80 |
| `StickToGroundDistance` | `UnityCharacterSettings` | `float StickToGroundDistance = 0.05f` | `YamaEngine/Physics/UnityCharacterController.cs` | 69 |
| `StictionSpeedThreshold` | `EnhancedContactSolverData` | `float StictionSpeedThreshold` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 85 |
| `StictionSpeedThreshold` | `FrictionConfig` | `float StictionSpeedThreshold` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 39 |
| `Stiffness` | `BodySpringForce` | `float Stiffness` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 565 |
| `Stiffness` | `ClothConstraint` | `float Stiffness` | `YamaEngine/Physics/UnityClothSystem.cs` | 73 |
| `Stiffness` | `ClothPBDConstraint` | `float Stiffness` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 60 |
| `Stiffness` | `ClothSpring` | `float Stiffness` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 90 |
| `Stiffness` | `CollisionPBDConstraint` | `float Stiffness` | `YamaEngine/Physics/PBDSolver.cs` | 134 |
| `Stiffness` | `DistanceJoint` | `float Stiffness` | `YamaEngine/Physics/ConstraintSystem.cs` | 187 |
| `Stiffness` | `DistancePBDConstraint` | `float Stiffness` | `YamaEngine/Physics/PBDSolver.cs` | 91 |
| `Stiffness` | `ParticleConstraint` | `float Stiffness` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1405 |
| `Stiffness` | `ShapeMatchingPBDConstraint` | `float Stiffness` | `YamaEngine/Physics/PBDSolver.cs` | 254 |
| `Stiffness` | `SoftBodySpring` | `float Stiffness` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 51 |
| `Stiffness` | `SoftBodySystem` | `float Stiffness` | `YamaEngine/Physics/SoftBodySystem.cs` | 95 |
| `Stiffness` | `SolverDistanceConstraint` | `float Stiffness = 1.0f` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1035 |
| `Stiffness` | `SpringForce` | `float Stiffness` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 518 |
| `Stiffness` | `SpringJoint` | `float Stiffness` | `YamaEngine/Physics/ConstraintSystem.cs` | 731 |
| `Stiffness` | `VolumePBDConstraint` | `float Stiffness` | `YamaEngine/Physics/PBDSolver.cs` | 186 |
| `Stop` | `CharacterControllerSystem` | `void Stop()` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1512 |
| `Stop` | `PhysicsWorker` | `void Stop()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 673 |
| `StopDistance` | `AICharacterController` | `float StopDistance` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2218 |
| `StopRagdoll` | `RagdollController` | `void StopRagdoll()` | `YamaEngine/Physics/RagdollSystem.cs` | 645 |
| `StopRecording` | `CharacterInputRecorder` | `void StopRecording()` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2407 |
| `Strategy` | `JobScheduler` | `ScheduleStrategy Strategy` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1622 |
| `Strength` | `BuoyancyForceField` | `float Strength` | `YamaEngine/Physics/BuoyancySystem.cs` | 342 |
| `Strength` | `ForceField` | `float Strength` | `YamaEngine/Physics/PhysicsField.cs` | 312 |
| `Strength` | `ForceFieldComponent` | `float Strength` | `YamaEngine/Physics/ForceFieldSystem.cs` | 318 |
| `Strength` | `MagneticFieldLine` | `float Strength` | `YamaEngine/Physics/MagnetismSystem.cs` | 763 |
| `Strength` | `NoiseField` | `float Strength` | `YamaEngine/Physics/PhysicsField.cs` | 679 |
| `Strength` | `RadialVectorField` | `float Strength` | `YamaEngine/Physics/PhysicsField.cs` | 574 |
| `Strength` | `UniformVectorField` | `float Strength` | `YamaEngine/Physics/PhysicsField.cs` | 543 |
| `Strength` | `VectorField` | `float Strength` | `YamaEngine/Physics/PhysicsField.cs` | 730 |
| `Strength` | `VortexField` | `float Strength` | `YamaEngine/Physics/PhysicsField.cs` | 621 |
| `Strength` | `WindField` | `float Strength = 5f` | `YamaEngine/Physics/ForceFieldSystem.cs` | 610 |
| `Strength` | `WindVisualizationData` | `float Strength` | `YamaEngine/Physics/WindFieldSystem.cs` | 930 |
| `Strength` | `ZoneEffect` | `float Strength` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2106 |
| `Stress` | `DestructibleChunk` | `float Stress` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 623 |
| `StretchStiffness` | `UnityClothSettings` | `float StretchStiffness = 0.8f` | `YamaEngine/Physics/UnityClothSystem.cs` | 162 |
| `StructuralStiffness` | `ClothConfig` | `float StructuralStiffness = 0.9f` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 109 |
| `SubMeshes` | `CollisionShape` | `TriangleMeshSubMesh[] SubMeshes = Array.Empty<TriangleMeshSubMesh>()` | `YamaEngine/Physics/CollisionBaker.cs` | 107 |
| `SubShapeCount` | `BodyDebugData` | `int SubShapeCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2224 |
| `SubShapeId` | `RaycastHitEx` | `byte SubShapeId` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 56 |
| `SubShapeIdA` | `NativeContactManifold` | `ushort SubShapeIdA` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 149 |
| `SubShapeIdB` | `NativeContactManifold` | `ushort SubShapeIdB` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 150 |
| `SubShapeOffsets` | `CollisionShape` | `Vector3[] SubShapeOffsets = Array.Empty<Vector3>()` | `YamaEngine/Physics/CollisionBaker.cs` | 120 |
| `SubShapeRotations` | `CollisionShape` | `Quaternion[] SubShapeRotations = Array.Empty<Quaternion>()` | `YamaEngine/Physics/CollisionBaker.cs` | 121 |
| `SubShapes` | `CollisionShape` | `CollisionShape[] SubShapes = Array.Empty<CollisionShape>()` | `YamaEngine/Physics/CollisionBaker.cs` | 119 |
| `SubSteps` | `ClothSimulationSystem` | `int SubSteps` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 93 |
| `SubSteps` | `PBDSolver` | `int SubSteps` | `YamaEngine/Physics/PBDSolver.cs` | 411 |
| `SubSteps` | `PhysicsWorldConfig` | `int SubSteps` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 52 |
| `SubSteps` | `PhysicsWorldReal` | `int SubSteps` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 146 |
| `SubStepsLastFrame` | `PhysicsWorldStats` | `int SubStepsLastFrame` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 317 |
| `Submersion` | `BuoyancyDebugDraw` | `float Submersion` | `YamaEngine/Physics/BuoyancySystem.cs` | 1260 |
| `SubstepUpdate` | `ContinuousCollisionDetector` | `void SubstepUpdate(float dt, Action<float> stepCallback)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 711 |
| `Success` | `DeserializationResult` | `bool Success` | `YamaEngine/Physics/PhysicsSerialization.cs` | 152 |
| `Success` | `FractureResult` | `bool Success` | `YamaEngine/Physics/DestructibleSystem.cs` | 97 |
| `Success` | `SerializationResult` | `bool Success` | `YamaEngine/Physics/PhysicsSerialization.cs` | 119 |
| `SumRadius` | `CollisionPBDConstraint` | `float SumRadius` | `YamaEngine/Physics/PBDSolver.cs` | 133 |
| `Superconductor` | `MagneticMaterials` | `static MagneticBody Superconductor` | `YamaEngine/Physics/MagnetismSystem.cs` | 939 |
| `SurfaceArea` | `AABB` | `float SurfaceArea` | `YamaEngine/Physics/BroadphaseSystem.cs` | 67 |
| `SurfaceArea` | `AABBShape` | `float SurfaceArea()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1500 |
| `SurfaceKind` | `CharacterCollisionInfo` | `SurfaceType SurfaceKind` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 300 |
| `SurfaceNeighborThreshold` | `FluidConfig` | `int SurfaceNeighborThreshold` | `YamaEngine/Physics/FluidParticleSystem.cs` | 180 |
| `SurfaceNormalKernel` | `SPHKernel` | `static float SurfaceNormalKernel(float r, float h)` | `YamaEngine/Physics/FluidParticleSystem.cs` | 122 |
| `SurfaceTension` | `FluidConfig` | `float SurfaceTension` | `YamaEngine/Physics/FluidParticleSystem.cs` | 177 |
| `Suspension` | `WheelComponent` | `RaycastSuspension Suspension` | `YamaEngine/Physics/VehiclePhysics.cs` | 252 |
| `SweepAndPrune` | `SweepAndPrune` | `SweepAndPrune(int maxBodies = 4096)` | `YamaEngine/Physics/BroadphaseReal.cs` | 567 |
| `SweepTest` | `PhysicsWorldReal` | `bool SweepTest(Shape shape, PhysicsVector3 origin, PhysicsVector3 direction,` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 668 |
| `SwimSpeed` | `CharacterConfig` | `float SwimSpeed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 203 |
| `Swing1Restitution` | `RagdollJoint` | `float Swing1Restitution = 0.1f;        // 摆动到极限的反弹` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 423 |
| `Swing2Limit` | `RagdollJoint` | `float Swing2Limit = MathF.PI * 0.5f;   // 绕Z轴摆动角度限制` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 421 |
| `Swing2Restitution` | `RagdollJoint` | `float Swing2Restitution = 0.1f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 424 |
| `SwingDamping` | `RagdollJoint` | `float SwingDamping = 0f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 430 |
| `SwingSpan` | `ConeTwistConstraint` | `float SwingSpan` | `YamaEngine/Physics/CollisionSolverReal.cs` | 929 |
| `SwingSpan` | `ConeTwistJoint` | `float SwingSpan` | `YamaEngine/Physics/ConstraintSystem.cs` | 933 |
| `SwingStiffness` | `RagdollJoint` | `float SwingStiffness = 0f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 429 |
| `SwingTargetRotation` | `RagdollJoint` | `Quaternion SwingTargetRotation = Quaternion.Identity` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 431 |
| `SyncBounds` | `BroadphaseSystem` | `void SyncBounds(List<BodySlot> bodies)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 193 |
| `SyncTransforms` | `PhysicsRenderBridge` | `void SyncTransforms()` | `YamaEngine/Physics/PhysicsRenderBridge.cs` | 92 |
| `System` | `CharacterController` | `PhysicsSystemHandle System` | `YamaEngine/Physics/CharacterController.cs` | 157 |
| `System` | `Constraint` | `PhysicsSystemHandle System` | `YamaEngine/Physics/Constraints.cs` | 57 |
| `System` | `ForceFieldSystemManager` | `ForceFieldSystem System` | `YamaEngine/Physics/ForceFieldSystem.cs` | 1196 |
| `System` | `UnityJoint` | `PhysicsSystemHandle System` | `YamaEngine/Physics/UnityJointSystem.cs` | 83 |
| `T` | `RaycastHitData` | `float T` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1863 |
| `TOI` | `CCDHit` | `float TOI` | `YamaEngine/Physics/CCDSystem.cs` | 59 |
| `TOITolerance` | `CCDConfig` | `float TOITolerance` | `YamaEngine/Physics/CCDSystem.cs` | 37 |
| `Tag` | `Constraint` | `object? Tag` | `YamaEngine/Physics/Constraints.cs` | 75 |
| `Tag` | `RigidBody` | `string Tag` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 115 |
| `Tag` | `UnityJoint` | `object? Tag` | `YamaEngine/Physics/UnityJointSystem.cs` | 130 |
| `TakeSnapshot` | `PhysicsDebugger` | `DebugSnapshot TakeSnapshot()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1950 |
| `Tangent1` | `ContactPoint` | `Vector3 Tangent1` | `YamaEngine/Physics/CollisionSolverReal.cs` | 69 |
| `Tangent1` | `ContactSolver` | `Vector3 Tangent1` | `YamaEngine/Physics/ContactSolver.cs` | 43 |
| `Tangent2` | `ContactPoint` | `Vector3 Tangent2` | `YamaEngine/Physics/CollisionSolverReal.cs` | 71 |
| `Tangent2` | `ContactSolver` | `Vector3 Tangent2` | `YamaEngine/Physics/ContactSolver.cs` | 44 |
| `TangentImpulse` | `ContactDebugData` | `Vector3 TangentImpulse` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2236 |
| `TangentImpulse` | `ContactPoint` | `PhysicsVector2 TangentImpulse` | `YamaEngine/Physics/CollisionSolverReal.cs` | 53 |
| `TangentImpulse1` | `ContactPoint` | `float TangentImpulse1` | `YamaEngine/Physics/CollisionSolverReal.cs` | 73 |
| `TangentImpulse1` | `ContactSolver` | `float TangentImpulse1` | `YamaEngine/Physics/ContactSolver.cs` | 58 |
| `TangentImpulse2` | `ContactPoint` | `float TangentImpulse2` | `YamaEngine/Physics/CollisionSolverReal.cs` | 75 |
| `TangentImpulse2` | `ContactSolver` | `float TangentImpulse2` | `YamaEngine/Physics/ContactSolver.cs` | 59 |
| `TangentMass1` | `ContactSolver` | `float TangentMass1` | `YamaEngine/Physics/ContactSolver.cs` | 53 |
| `TangentMass2` | `ContactSolver` | `float TangentMass2` | `YamaEngine/Physics/ContactSolver.cs` | 54 |
| `Target` | `AICharacterController` | `Vector3 Target` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2216 |
| `Target` | `JointDrive` | `float Target` | `YamaEngine/Physics/UnityJointSystem.cs` | 51 |
| `Target` | `PerformanceTargetChecker` | `PerformanceTarget Target` | `YamaEngine/Physics/PhysicsProfiler.cs` | 948 |
| `TargetBatchSize` | `JobScheduler` | `int TargetBatchSize` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1628 |
| `TargetBodyCount` | `PerformanceTarget` | `int TargetBodyCount = 5000` | `YamaEngine/Physics/PhysicsProfiler.cs` | 911 |
| `TargetBodyMask` | `ForceFieldComponent` | `uint TargetBodyMask` | `YamaEngine/Physics/ForceFieldSystem.cs` | 351 |
| `TargetBroadphase` | `PerformanceTarget` | `double TargetBroadphase = 2.0` | `YamaEngine/Physics/PhysicsProfiler.cs` | 907 |
| `TargetContactCount` | `PerformanceTarget` | `int TargetContactCount = 10000` | `YamaEngine/Physics/PhysicsProfiler.cs` | 912 |
| `TargetDistance` | `SolverDistanceConstraint` | `float TargetDistance` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1032 |
| `TargetDistance` | `UnitySpringJoint` | `float TargetDistance` | `YamaEngine/Physics/UnityJointSystem.cs` | 289 |
| `TargetFrameTime` | `PerformanceTarget` | `double TargetFrameTime = 16.67;     // 60FPS` | `YamaEngine/Physics/PhysicsProfiler.cs` | 905 |
| `TargetIntegration` | `PerformanceTarget` | `double TargetIntegration = 1.0` | `YamaEngine/Physics/PhysicsProfiler.cs` | 910 |
| `TargetNarrowphase` | `PerformanceTarget` | `double TargetNarrowphase = 4.0` | `YamaEngine/Physics/PhysicsProfiler.cs` | 908 |
| `TargetPosition` | `UnityConfigurableJoint` | `Vector3 TargetPosition` | `YamaEngine/Physics/UnityJointSystem.cs` | 383 |
| `TargetShape` | `CollisionCookingOptions` | `CollisionShapeKind TargetShape = CollisionShapeKind.Auto` | `YamaEngine/Physics/CollisionBaker.cs` | 44 |
| `TargetSolver` | `PerformanceTarget` | `double TargetSolver = 3.0` | `YamaEngine/Physics/PhysicsProfiler.cs` | 909 |
| `TargetVelocity` | `UnityConfigurableJoint` | `Vector3 TargetVelocity` | `YamaEngine/Physics/UnityJointSystem.cs` | 386 |
| `TearThreshold` | `ClothPBDConstraint` | `float TearThreshold` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 63 |
| `Teleport` | `CharacterControllerSystem` | `void Teleport(Vector3 position, Quaternion? orientation = null)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1500 |
| `Teleport` | `UnityCharacterController` | `void Teleport(Vector3 position)` | `YamaEngine/Physics/UnityCharacterController.cs` | 333 |
| `TestCollision` | `ShapeCollisionDispatcher` | `bool TestCollision(Shape a, PhysicsTransform tA, Shape b, PhysicsTransform tB,` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2569 |
| `TestGJK` | `NarrowphaseSystem` | `bool TestGJK(ISupportShape a, ISupportShape b, out Vector3 normal, out float pen)` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 1175 |
| `TestSphereSphere` | `NarrowphaseSystem` | `bool TestSphereSphere(Vector3 posA, float rA, Vector3 posB, float rB,` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 1163 |
| `Text` | `DebugText` | `string Text` | `YamaEngine/Physics/PhysicsDebugger.cs` | 175 |
| `TextBuffer` | `PhysicsDebugger` | `IReadOnlyList<DebugText> TextBuffer` | `YamaEngine/Physics/PhysicsDebugger.cs` | 408 |
| `TextCount` | `DebugSnapshot` | `int TextCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2305 |
| `TextCount` | `PhysicsDebugger` | `int TextCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 405 |
| `TextEncoding` | `SerializationOptions` | `Encoding TextEncoding = Encoding.UTF8` | `YamaEngine/Physics/PhysicsSerialization.cs` | 84 |
| `TextSize` | `DebugDrawConfig` | `float TextSize = 14f` | `YamaEngine/Physics/PhysicsDebugger.cs` | 267 |
| `ThirdPersonFollowCamera` | `ThirdPersonFollowCamera` | `ThirdPersonFollowCamera(Vector3 initialPos)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2476 |
| `Threshold` | `PerformanceWarning` | `double Threshold` | `YamaEngine/Physics/PhysicsProfiler.cs` | 605 |
| `Throttle` | `EngineModel` | `float Throttle` | `YamaEngine/Physics/VehiclePhysics.cs` | 422 |
| `Throttle` | `ShipPhysics` | `float Throttle` | `YamaEngine/Physics/BuoyancySystem.cs` | 1066 |
| `ThrowIfDisposed` | `Constraint` | `void ThrowIfDisposed()` | `YamaEngine/Physics/Constraints.cs` | 134 |
| `Thrust` | `FlyingVehicleExtension` | `Vector3 Thrust = Vector3.Zero; // 由输入设置` | `YamaEngine/Physics/VehiclePhysics.cs` | 860 |
| `Time` | `MagnetismSystem` | `float Time` | `YamaEngine/Physics/MagnetismSystem.cs` | 246 |
| `Time` | `ParticlePhysicsSystem` | `float Time` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 539 |
| `Time` | `PhysicsProfilerExtensions` | `static double Time(this PhysicsProfiler profiler, string name, Action action)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 744 |
| `Time` | `WaveGenerator` | `float Time` | `YamaEngine/Physics/BuoyancySystem.cs` | 1165 |
| `Time` | `WindFieldSystem` | `float Time` | `YamaEngine/Physics/WindFieldSystem.cs` | 376 |
| `TimeMicroseconds` | `CcdResult` | `long TimeMicroseconds` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 132 |
| `TimeMs` | `DeserializationResult` | `double TimeMs` | `YamaEngine/Physics/PhysicsSerialization.cs` | 159 |
| `TimeMs` | `SerializationResult` | `double TimeMs` | `YamaEngine/Physics/PhysicsSerialization.cs` | 126 |
| `TimeOfImpact` | `CcdEvent` | `float TimeOfImpact` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 150 |
| `TimeOfImpact` | `CcdResult` | `float TimeOfImpact` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 114 |
| `TimeOfImpact` | `RayHitEnhanced` | `float Distance, TimeOfImpact` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 97 |
| `TimeStep` | `FluidConfig` | `float TimeStep` | `YamaEngine/Physics/FluidParticleSystem.cs` | 174 |
| `Timestamp` | `CcdEvent` | `double Timestamp` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 155 |
| `Timestamp` | `CharacterInputFrame` | `float Timestamp` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2384 |
| `Timestamp` | `CharacterStateSnapshotNetwork` | `float Timestamp` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2316 |
| `Timestamp` | `ContactManifold` | `float Timestamp` | `YamaEngine/Physics/CollisionSolverReal.cs` | 137 |
| `Timestamp` | `DebugSnapshot` | `double Timestamp` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2302 |
| `Timestamp` | `DebugText` | `double Timestamp` | `YamaEngine/Physics/PhysicsDebugger.cs` | 180 |
| `Timestamp` | `FrameStats` | `DateTime Timestamp` | `YamaEngine/Physics/PhysicsProfiler.cs` | 125 |
| `Timestamp` | `PerformanceWarning` | `DateTime Timestamp` | `YamaEngine/Physics/PhysicsProfiler.cs` | 607 |
| `Timestamp` | `RagdollWound` | `float Timestamp` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1991 |
| `TireModel` | `WheelComponent` | `PacejkaTireModel TireModel = PacejkaTireModel.DryAsphalt` | `YamaEngine/Physics/VehiclePhysics.cs` | 255 |
| `To` | `ConvexHullBuilder` | `int From, To` | `YamaEngine/Physics/CollisionBaker.cs` | 429 |
| `ToAABB` | `OBBShape` | `AABBShape ToAABB()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1541 |
| `ToArray` | `PhysicsBinaryWriter` | `byte[] ToArray()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 376 |
| `ToAxisAngle` | `PhysicsQuaternion` | `void ToAxisAngle(out PhysicsVector3 axis, out float angle)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 466 |
| `ToAxisAngle` | `PhysicsQuaternion` | `PhysicsVector3 ToAxisAngle()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 480 |
| `ToBodyDescriptor` | `CollisionShape` | `BodyDescriptor ToBodyDescriptor(int entityId = 0,` | `YamaEngine/Physics/CollisionBaker.cs` | 274 |
| `ToCompoundShape` | `ColliderSystem` | `ShapeHandle ToCompoundShape(IReadOnlyList<ColliderComponent> colliders)` | `YamaEngine/Physics/UnityColliderSystem.cs` | 218 |
| `ToMatrix` | `PhysicsTransform` | `PhysicsMatrix4x4 ToMatrix()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 766 |
| `ToMatrix3x3` | `PhysicsMatrix4x4` | `PhysicsMatrix3x3 ToMatrix3x3()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 656 |
| `ToMatrix3x3` | `PhysicsQuaternion` | `PhysicsMatrix3x3 ToMatrix3x3()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 406 |
| `ToNative` | `NativeVectorExtensions` | `static NativeVec3 ToNative(this Vector3 v)` | `YamaEngine/Physics/PhysicsWorld.cs` | 553 |
| `ToNative` | `NativeVectorExtensions` | `static NativeQuat ToNative(this Quaternion q)` | `YamaEngine/Physics/PhysicsWorld.cs` | 554 |
| `ToPhysicsVector3` | `PhysicsVector4` | `PhysicsVector3 ToPhysicsVector3()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 320 |
| `ToPhysicsVector3` | `Vector4Extensions` | `static PhysicsVector3 ToPhysicsVector3(this Vector4 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2674 |
| `ToQuaternion` | `NativeVectorExtensions` | `static Quaternion ToQuaternion(this NativeQuat q)` | `YamaEngine/Physics/PhysicsWorld.cs` | 552 |
| `ToShape` | `ColliderSystem` | `ShapeHandle ToShape(in ColliderComponent collider)` | `YamaEngine/Physics/UnityColliderSystem.cs` | 194 |
| `ToString` | `CollisionEvent` | `override string ToString()` | `YamaEngine/Physics/UnityCollisionEventsSystem.cs` | 96 |
| `ToString` | `ContactMaterialParams` | `override string ToString()` | `YamaEngine/Physics/PhysicsMaterial.cs` | 391 |
| `ToString` | `DebugSnapshot` | `override string ToString()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2310 |
| `ToString` | `EnhancedFluidStats` | `override string ToString()` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 807 |
| `ToString` | `PhysicsMaterial` | `override string ToString()` | `YamaEngine/Physics/PhysicsMaterial.cs` | 360 |
| `ToString` | `PhysicsVector2` | `override string ToString()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 299 |
| `ToString` | `PhysicsVector3` | `override string ToString()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 234 |
| `ToString` | `RaycastHitEx` | `override string ToString()` | `YamaEngine/Physics/UnityRaycastSystem.cs` | 58 |
| `ToString` | `ShapeId` | `override string ToString()` | `YamaEngine/Physics/ShapeDatabase.cs` | 37 |
| `ToVector3` | `NativeVectorExtensions` | `static Vector3 ToVector3(this NativeVec3 v)` | `YamaEngine/Physics/PhysicsWorld.cs` | 551 |
| `ToVector4` | `Vector4Extensions` | `static Vector4 ToVector4(this PhysicsVector3 v, float w = 1.0f)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2678 |
| `Torn` | `ClothPBDConstraint` | `bool Torn` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 62 |
| `Torque` | `BodyDebugData` | `Vector3 Torque` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2201 |
| `Torque` | `PhysicsBodyInfo` | `Vector3 Torque` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2253 |
| `Torque` | `RagdollBone` | `Vector3 Torque` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 154 |
| `Torque` | `RigidBody` | `PhysicsVector3 Torque` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 44 |
| `Torque` | `SelectedBodyInfo` | `Vector3 Torque` | `YamaEngine/Physics/PhysicsDebugger.cs` | 353 |
| `Torque` | `SerializedBody` | `Vector3 Torque` | `YamaEngine/Physics/PhysicsSerialization.cs` | 281 |
| `TorqueAccumulator` | `BodySlot` | `Vector3 TorqueAccumulator` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 133 |
| `TorqueAccumulator` | `EnhancedPhysicsBody` | `Vector3 TorqueAccumulator` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 45 |
| `TorqueColor` | `DebugDrawConfig` | `Vector4 TorqueColor = DebugColors.Purple` | `YamaEngine/Physics/PhysicsDebugger.cs` | 233 |
| `TorqueCurve` | `Engine` | `Func<float, float> TorqueCurve = rpm` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 79 |
| `TorqueVector` | `BuoyancyDebugDraw` | `Vector3 TorqueVector` | `YamaEngine/Physics/BuoyancySystem.cs` | 1259 |
| `Torques` | `IntegrateVelocityJob` | `Vector3[] Torques = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 467 |
| `TotalActiveTimeMs` | `PhysicsWorker` | `double TotalActiveTimeMs` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 611 |
| `TotalBytesAllocated` | `JobStats` | `long TotalBytesAllocated` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 72 |
| `TotalChecks` | `ContinuousCollisionDetector` | `long TotalChecks` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 183 |
| `TotalCollisions` | `ContinuousCollisionDetector` | `long TotalCollisions` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 184 |
| `TotalDispatches` | `CollisionDispatcher` | `int TotalDispatches` | `YamaEngine/Physics/CollisionDispatcher.cs` | 144 |
| `TotalForceApplied` | `BuoyancySystem` | `float TotalForceApplied` | `YamaEngine/Physics/BuoyancySystem.cs` | 993 |
| `TotalForceApplied` | `MagnetismSystem` | `float TotalForceApplied` | `YamaEngine/Physics/MagnetismSystem.cs` | 247 |
| `TotalForceApplied` | `WindFieldSystem` | `float TotalForceApplied` | `YamaEngine/Physics/WindFieldSystem.cs` | 377 |
| `TotalFragments` | `DestructionStats` | `int TotalFragments` | `YamaEngine/Physics/DestructionSystem.cs` | 560 |
| `TotalIdleTimeMs` | `PhysicsWorker` | `double TotalIdleTimeMs` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 612 |
| `TotalJobsCancelled` | `JobStats` | `int TotalJobsCancelled` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 68 |
| `TotalJobsCompleted` | `JobStats` | `int TotalJobsCompleted` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 66 |
| `TotalJobsFailed` | `JobStats` | `int TotalJobsFailed` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 67 |
| `TotalJobsScheduled` | `JobStats` | `int TotalJobsScheduled` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 65 |
| `TotalMass` | `DebugStatsSnapshot` | `float TotalMass` | `YamaEngine/Physics/PhysicsDebugger.cs` | 318 |
| `TotalMass` | `DestructionStats` | `float TotalMass` | `YamaEngine/Physics/DestructionSystem.cs` | 562 |
| `TotalMass` | `RagdollConfig` | `float TotalMass = 75f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 490 |
| `TotalMass` | `SerializedStats` | `float TotalMass` | `YamaEngine/Physics/PhysicsSerialization.cs` | 340 |
| `TotalMemoryUsageMB` | `ShapeDatabase` | `float TotalMemoryUsageMB` | `YamaEngine/Physics/ShapeDatabase.cs` | 54 |
| `TotalMs` | `HotspotInfo` | `double TotalMs` | `YamaEngine/Physics/PhysicsProfiler.cs` | 891 |
| `TotalOptimizationTimeMs` | `PhysicsOptimizationSystem` | `long TotalOptimizationTimeMs` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1033 |
| `TotalTimeMs` | `FrameStats` | `double TotalTimeMs` | `YamaEngine/Physics/PhysicsProfiler.cs` | 112 |
| `TotalTimeMs` | `JobStats` | `double TotalTimeMs` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 69 |
| `TotalTimeMs` | `PhysicsJobBatch` | `double TotalTimeMs` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 705 |
| `TotalTimeMs` | `PipelineStats` | `double TotalTimeMs` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1355 |
| `TotalTimeMs` | `ProfileEntry` | `double TotalTimeMs` | `YamaEngine/Physics/PhysicsProfiler.cs` | 65 |
| `TotalTorqueApplied` | `BuoyancySystem` | `float TotalTorqueApplied` | `YamaEngine/Physics/BuoyancySystem.cs` | 994 |
| `TotalTorqueApplied` | `MagnetismSystem` | `float TotalTorqueApplied` | `YamaEngine/Physics/MagnetismSystem.cs` | 248 |
| `TotalValue` | `CounterEntry` | `long TotalValue` | `YamaEngine/Physics/PhysicsProfiler.cs` | 135 |
| `TotalVisualParticles` | `EnhancedFluidStats` | `int TotalVisualParticles` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 805 |
| `TouchCount` | `DynamicTreeNode` | `int TouchCount` | `YamaEngine/Physics/BroadphaseReal.cs` | 36 |
| `TraceFieldLine` | `MagneticFieldLineGenerator` | `MagneticFieldLine TraceFieldLine(Vector3 start, int maxSteps, float stepSize)` | `YamaEngine/Physics/MagnetismSystem.cs` | 777 |
| `TrackWidth` | `SteeringSystem` | `float TrackWidth = 1.6f` | `YamaEngine/Physics/VehiclePhysics.cs` | 641 |
| `TrackedBodies` | `DestructionStats` | `int TrackedBodies` | `YamaEngine/Physics/DestructionSystem.cs` | 561 |
| `TrackedCount` | `SleepManager` | `int TrackedCount` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1707 |
| `TransformByInertia` | `RigidBodyDynamics` | `static Vector3 TransformByInertia(Vector3 v, Matrix4x4 m)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 361 |
| `TransformDirection` | `PhysicsTransform` | `PhysicsVector3 TransformDirection(PhysicsVector3 d)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 783 |
| `TransformInertiaTensor` | `InertiaTransform` | `static PhysicsMatrix3x3 TransformInertiaTensor(` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 728 |
| `TransformInertiaToWorld` | `RigidBodyDynamics` | `static Matrix4x4 TransformInertiaToWorld(Matrix4x4 localInertia, Quaternion orientation)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 142 |
| `TransformPoint` | `PhysicsTransform` | `PhysicsVector3 TransformPoint(PhysicsVector3 p)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 780 |
| `TransformVector` | `PhysicsTransform` | `PhysicsVector3 TransformVector(PhysicsVector3 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 787 |
| `Transparency` | `EnhancedFluidSystem` | `float Transparency` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 346 |
| `Transpose` | `PhysicsMatrix3x3` | `PhysicsMatrix3x3 Transpose()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 538 |
| `TriangleCount` | `BVHNode` | `int TriangleCount` | `YamaEngine/Physics/CollisionBaker.cs` | 349 |
| `TriangleCount` | `CollisionMeshData` | `int TriangleCount` | `YamaEngine/Physics/CollisionBaker.cs` | 403 |
| `TriangleCount` | `SoftBodyPhysicsSystem` | `int TriangleCount` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 119 |
| `TriangleCount` | `TriangleMeshSubMesh` | `int TriangleCount` | `YamaEngine/Physics/CollisionBaker.cs` | 321 |
| `TriangleShape` | `TriangleShape` | `TriangleShape(Vector3 a, Vector3 b, Vector3 c)` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 1193 |
| `TriangleSupport` | `TriangleShape` | `TriangleSupport(Vector3 a, Vector3 b, Vector3 c, Vector3 pos, Quaternion rot)` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 1224 |
| `Triangles` | `EPAMesh` | `List<EPATriangle> Triangles = new List<EPATriangle>()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1231 |
| `Triangles` | `MeshTriangle` | `MeshTriangle[] Triangles` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1494 |
| `TriggerPulse` | `WindFieldSystem` | `void TriggerPulse(int zoneId, float strength, float duration)` | `YamaEngine/Physics/WindFieldSystem.cs` | 791 |
| `TriggerPulse` | `WindZone` | `void TriggerPulse(float strength, float duration)` | `YamaEngine/Physics/WindFieldSystem.cs` | 267 |
| `TryDequeue` | `CharacterEventQueue` | `bool TryDequeue(out CharacterEvent evt)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2019 |
| `TryDequeueEvent` | `WaterSoundDetector` | `bool TryDequeueEvent(out WaterSoundEvent evt)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1312 |
| `TryGetBoneBody` | `RagdollInstance` | `bool TryGetBoneBody(string boneName, out RigidBody body)` | `YamaEngine/Physics/RagdollSystem.cs` | 131 |
| `TryGetJoint` | `RagdollInstance` | `bool TryGetJoint(string boneName, out PhysicsJoint joint)` | `YamaEngine/Physics/RagdollSystem.cs` | 137 |
| `TryGetSnapshot` | `CharacterStateHistory` | `bool TryGetSnapshot(int sequence, out CharacterStateSnapshotNetwork snapshot)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2352 |
| `TurbulenceEvolutionSpeed` | `ForceFieldComponent` | `float TurbulenceEvolutionSpeed` | `YamaEngine/Physics/ForceFieldSystem.cs` | 342 |
| `TurbulenceFrequency` | `ForceFieldComponent` | `float TurbulenceFrequency` | `YamaEngine/Physics/ForceFieldSystem.cs` | 339 |
| `TurbulenceFrequency` | `WindField` | `float TurbulenceFrequency = 0.3f` | `YamaEngine/Physics/ForceFieldSystem.cs` | 616 |
| `TurbulenceFrequency` | `WindZone` | `float TurbulenceFrequency = 0.5f` | `YamaEngine/Physics/WindFieldSystem.cs` | 84 |
| `TurbulenceStrength` | `WindField` | `float TurbulenceStrength = 0.3f` | `YamaEngine/Physics/ForceFieldSystem.cs` | 613 |
| `TurnRate` | `ShipConfig` | `float TurnRate` | `YamaEngine/Physics/BuoyancySystem.cs` | 1040 |
| `TurnSpeed` | `CharacterConfig` | `float TurnSpeed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 215 |
| `TwistAxisA` | `ConeTwistJoint` | `PhysicsVector3 TwistAxisA` | `YamaEngine/Physics/ConstraintSystem.cs` | 948 |
| `TwistDamping` | `RagdollJoint` | `float TwistDamping = 0f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 435 |
| `TwistLimit` | `RagdollJoint` | `float TwistLimit = MathF.PI * 0.3f;    // 绕Y轴扭转限制` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 422 |
| `TwistRestitution` | `RagdollJoint` | `float TwistRestitution = 0.1f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 425 |
| `TwistSpan` | `ConeTwistConstraint` | `float TwistSpan` | `YamaEngine/Physics/CollisionSolverReal.cs` | 930 |
| `TwistSpan` | `ConeTwistJoint` | `float TwistSpan` | `YamaEngine/Physics/ConstraintSystem.cs` | 936 |
| `TwistStiffness` | `RagdollJoint` | `float TwistStiffness = 0f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 434 |
| `TwistTargetAngle` | `RagdollJoint` | `float TwistTargetAngle = 0f` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 436 |
| `Type` | `BoxShape` | `override ShapeType Type` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1130 |
| `Type` | `BuoyancyForceField` | `BuoyancyForceFieldType Type` | `YamaEngine/Physics/BuoyancySystem.cs` | 343 |
| `Type` | `CapsuleShape` | `override ShapeType Type` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1220 |
| `Type` | `CharacterEvent` | `CharacterEventType Type` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1992 |
| `Type` | `ChildShape` | `override ShapeType Type` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1637 |
| `Type` | `ClothCollider` | `ColliderType Type` | `YamaEngine/Physics/UnityClothSystem.cs` | 85 |
| `Type` | `ClothConstraint` | `ClothConstraintType Type` | `YamaEngine/Physics/UnityClothSystem.cs` | 76 |
| `Type` | `ClothPBDConstraint` | `ClothPBDConstraintType Type` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 61 |
| `Type` | `ClothSpring` | `ClothSpringType Type` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 92 |
| `Type` | `ColliderComponent` | `ColliderType Type` | `YamaEngine/Physics/UnityColliderSystem.cs` | 50 |
| `Type` | `CollisionPBDConstraint` | `PBDConstraintType Type` | `YamaEngine/Physics/PBDSolver.cs` | 135 |
| `Type` | `CollisionShape` | `ShapeType Type` | `YamaEngine/Physics/CollisionBaker.cs` | 125 |
| `Type` | `CompositeShape` | `override ShapeType Type` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2488 |
| `Type` | `ConstraintData` | `ConstraintType Type` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 171 |
| `Type` | `ConstraintDebugData` | `DebugConstraintType Type` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2248 |
| `Type` | `ConstraintDesc` | `ConstraintType Type` | `YamaEngine/Physics/ConstraintSolver.cs` | 634 |
| `Type` | `ConstraintSolver` | `ConstraintType Type` | `YamaEngine/Physics/ConstraintSolver.cs` | 46 |
| `Type` | `ConvexHullShape` | `override ShapeType Type` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1409 |
| `Type` | `ConvexMeshShape` | `override ShapeType Type` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2275 |
| `Type` | `DebugPrimitive` | `DebugPrimitiveType Type` | `YamaEngine/Physics/PhysicsDebugger.cs` | 158 |
| `Type` | `Differential` | `DifferentialType Type = DifferentialType.Open` | `YamaEngine/Physics/VehiclePhysics.cs` | 573 |
| `Type` | `DistancePBDConstraint` | `PBDConstraintType Type` | `YamaEngine/Physics/PBDSolver.cs` | 92 |
| `Type` | `FluidProperties` | `FluidType Type` | `YamaEngine/Physics/BuoyancySystem.cs` | 45 |
| `Type` | `FoamParticle` | `FoamParticleType Type` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 59 |
| `Type` | `ForceFieldShape` | `ForceFieldShapeType Type` | `YamaEngine/Physics/ForceFieldSystem.cs` | 99 |
| `Type` | `HeightFieldShape` | `override ShapeType Type` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2336 |
| `Type` | `HeightfieldShape` | `override ShapeType Type` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1733 |
| `Type` | `HotspotInfo` | `ProfileSectionType Type` | `YamaEngine/Physics/PhysicsProfiler.cs` | 890 |
| `Type` | `MagneticBody` | `MagneticBodyType Type` | `YamaEngine/Physics/MagnetismSystem.cs` | 195 |
| `Type` | `MagneticSource` | `MagneticSourceType Type` | `YamaEngine/Physics/MagnetismSystem.cs` | 59 |
| `Type` | `MeshShape` | `override ShapeType Type` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1486 |
| `Type` | `ParticleEmitterConfig` | `ParticleType Type = ParticleType.Spark` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 148 |
| `Type` | `PerformanceWarning` | `PerformanceWarningType Type` | `YamaEngine/Physics/PhysicsProfiler.cs` | 602 |
| `Type` | `PhysicsConstraintInfo` | `SerializationConstraintType Type` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2334 |
| `Type` | `PhysicsFieldVolume` | `FieldVolumeType Type` | `YamaEngine/Physics/PhysicsField.cs` | 126 |
| `Type` | `PhysicsIsland` | `ConstraintType Type` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 211 |
| `Type` | `PhysicsJoint` | `JointType Type` | `YamaEngine/Physics/ConstraintSystem.cs` | 65 |
| `Type` | `PhysicsShapeInfo` | `CollisionShapeType Type` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2276 |
| `Type` | `PlaneShape` | `override ShapeType Type` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1372 |
| `Type` | `ProfileEntry` | `ProfileSectionType Type` | `YamaEngine/Physics/PhysicsProfiler.cs` | 64 |
| `Type` | `RagdollJoint` | `RagdollJointType Type` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 410 |
| `Type` | `RealBoxShape` | `override ShapeType Type` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2206 |
| `Type` | `RealCapsuleShape` | `override ShapeType Type` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2415 |
| `Type` | `RealPlaneShape` | `override ShapeType Type` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2462 |
| `Type` | `RealSphereShape` | `override ShapeType Type` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2179 |
| `Type` | `SerializedConstraint` | `SerializationConstraintType Type` | `YamaEngine/Physics/PhysicsSerialization.cs` | 316 |
| `Type` | `SerializedShape` | `CollisionShapeType Type` | `YamaEngine/Physics/PhysicsSerialization.cs` | 212 |
| `Type` | `Shape` | `abstract ShapeType Type` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2143 |
| `Type` | `ShapeExportData` | `CollisionShapeType Type` | `YamaEngine/Physics/ShapeDatabase.cs` | 729 |
| `Type` | `ShapeMatchingPBDConstraint` | `PBDConstraintType Type` | `YamaEngine/Physics/PBDSolver.cs` | 256 |
| `Type` | `SoftBodySpring` | `SoftBodySpringType Type` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 53 |
| `Type` | `SoftSpring` | `SpringType Type` | `YamaEngine/Physics/SoftBodySystem.cs` | 49 |
| `Type` | `SphereShape` | `override ShapeType Type` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1084 |
| `Type` | `TriangleShape` | `override ShapeType Type` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 1198 |
| `Type` | `VolumePBDConstraint` | `PBDConstraintType Type` | `YamaEngine/Physics/PBDSolver.cs` | 187 |
| `Type` | `WaterSoundEvent` | `WaterSoundEventType Type` | `YamaEngine/Physics/BuoyancySystem.cs` | 1293 |
| `Type` | `WindZone` | `WindZoneType Type` | `YamaEngine/Physics/WindFieldSystem.cs` | 74 |
| `Type` | `ZoneEffect` | `ZoneEffectType Type` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2105 |
| `Types` | `ParticleData` | `ParticleType[] Types` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 205 |
| `UV` | `DebugVertex` | `Vector2 UV` | `YamaEngine/Physics/PhysicsDebugger.cs` | 152 |
| `UniformGrid` | `BroadphaseSystem` | `UniformGrid()` | `YamaEngine/Physics/BroadphaseSystem.cs` | 962 |
| `UniformVectorField` | `UniformVectorField` | `UniformVectorField()` | `YamaEngine/Physics/PhysicsField.cs` | 550 |
| `Union` | `AABB` | `static AABB Union(in AABB a, in AABB b)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 76 |
| `Union` | `AABBShape` | `static AABBShape Union(AABBShape a, AABBShape b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1517 |
| `UnityClothSimulator` | `UnityClothSimulator` | `UnityClothSimulator(UnityClothSettings settings)` | `YamaEngine/Physics/UnityClothSystem.cs` | 255 |
| `UnityJoint` | `UnityJoint` | `UnityJoint(PhysicsSystemHandle system, uint bodyA, uint bodyB, uint nativeId)` | `YamaEngine/Physics/UnityJointSystem.cs` | 132 |
| `UnpinNode` | `RopeSimulationSystem` | `void UnpinNode(int idx)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 389 |
| `UnpinParticle` | `ClothSimulationSystem` | `void UnpinParticle(int index, float mass)` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 153 |
| `UnpinParticle` | `PBDSolver` | `void UnpinParticle(int index, float mass)` | `YamaEngine/Physics/PBDSolver.cs` | 455 |
| `UnpinParticle` | `SoftBodySystem` | `void UnpinParticle(int idx)` | `YamaEngine/Physics/SoftBodySystem.cs` | 500 |
| `Unregister` | `ChunkState` | `void Unregister(int entityId)` | `YamaEngine/Physics/DestructibleSystem.cs` | 623 |
| `Unregister` | `PhysicsRenderBridge` | `void Unregister(int bodyIndex)` | `YamaEngine/Physics/PhysicsRenderBridge.cs` | 70 |
| `Unregister` | `ShapeDatabase` | `bool Unregister(ShapeId id)` | `YamaEngine/Physics/ShapeDatabase.cs` | 116 |
| `Unregister` | `SleepManager` | `void Unregister(int bodyId)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1716 |
| `Unregister` | `VehicleSimulationSystem` | `bool Unregister(WheeledVehicleComponent vehicle)` | `YamaEngine/Physics/VehiclePhysics.cs` | 1154 |
| `UnregisterBody` | `AdaptiveSubstepper` | `void UnregisterBody(uint bodyId)` | `YamaEngine/Physics/Innovations/AdaptiveSubstepper.cs` | 46 |
| `UnregisterBody` | `BuoyancySystem` | `bool UnregisterBody(int bodyId)` | `YamaEngine/Physics/BuoyancySystem.cs` | 648 |
| `UnregisterBody` | `MagnetismSystem` | `bool UnregisterBody(int bodyId)` | `YamaEngine/Physics/MagnetismSystem.cs` | 425 |
| `UnregisterBody` | `PhysicsOptimizationSystem` | `void UnregisterBody(int bodyId)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1053 |
| `UnregisterBody` | `WindFieldSystem` | `bool UnregisterBody(int bodyId)` | `YamaEngine/Physics/WindFieldSystem.cs` | 563 |
| `UnresolvedDependencies` | `JobNode` | `int UnresolvedDependencies` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1201 |
| `Update` | `AICharacterController` | `CharacterOutput Update(Quaternion cameraRotation, float dt)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2250 |
| `Update` | `BroadphaseSystem` | `void Update(int bodyId, AABB box)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 523 |
| `Update` | `BuoyancySystem` | `void Update(float dt, Func<int, (Vector3 pos, Quaternion rot, Vector3 linVel, Vector3 angVel)> getState,` | `YamaEngine/Physics/BuoyancySystem.cs` | 678 |
| `Update` | `CausticsApproximator` | `void Update(float deltaTime)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 247 |
| `Update` | `CharacterController` | `CharacterStateSnapshot Update(float dt, Vector3 worldGravity)` | `YamaEngine/Physics/CharacterController.cs` | 279 |
| `Update` | `CharacterControllerSystem` | `CharacterOutput Update(CharacterInput input, float dt)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 603 |
| `Update` | `ChunkState` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Physics/DestructibleSystem.cs` | 817 |
| `Update` | `ClothSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 821 |
| `Update` | `DynamicAABBTree` | `bool Update(int proxyId, AABBShape newAABB)` | `YamaEngine/Physics/BroadphaseReal.cs` | 110 |
| `Update` | `DynamicBVH` | `void Update(int id, AABB b)` | `YamaEngine/Physics/PhysicsSystem.cs` | 78 |
| `Update` | `ElectromagneticInductionCalculator` | `void Update(int bodyId, Vector3 pos, Vector3 vel, Quaternion rot, Vector3 angVel,` | `YamaEngine/Physics/MagnetismSystem.cs` | 849 |
| `Update` | `Engine` | `void Update(float dt, float wheelAngularVel, int drivenWheelCount)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 81 |
| `Update` | `EngineModel` | `float Update(float drivenWheelRPM, float dt)` | `YamaEngine/Physics/VehiclePhysics.cs` | 460 |
| `Update` | `EnhancedFluidSystem` | `void Update(float deltaTime)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 371 |
| `Update` | `FlagPhysics` | `void Update(float dt)` | `YamaEngine/Physics/WindFieldSystem.cs` | 1051 |
| `Update` | `FlyingVehicleExtension` | `void Update(WheeledVehicleComponent vehicle, float dt)` | `YamaEngine/Physics/VehiclePhysics.cs` | 862 |
| `Update` | `ForceFieldSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 721 |
| `Update` | `GroundContactDetection` | `void Update(float dt)` | `YamaEngine/Physics/RagdollSystem.cs` | 814 |
| `Update` | `JobSystemMonitor` | `void Update()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1770 |
| `Update` | `MagnetismSystem` | `void Update(float dt, Func<int, (Vector3 pos, Quaternion rot, Vector3 vel)> getState,` | `YamaEngine/Physics/MagnetismSystem.cs` | 441 |
| `Update` | `MotorcycleExtension` | `void Update(WheeledVehicleComponent vehicle, float dt)` | `YamaEngine/Physics/VehiclePhysics.cs` | 811 |
| `Update` | `NarrowphaseSystem` | `bool Update(ref Vector3 dir)` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 696 |
| `Update` | `ParticlePhysicsSystem` | `void Update(float dt)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 660 |
| `Update` | `PhysXPhysicsSystem` | `void Update(float deltaTime)` | `YamaEngine/Physics/PhysXIntegration.cs` | 478 |
| `Update` | `PhysicsAutoSaver` | `void Update(float dt)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2479 |
| `Update` | `PhysicsFieldUpdateSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Physics/PhysicsField.cs` | 1107 |
| `Update` | `PhysicsScene` | `object Update(params object[] __args)` | `YamaEngine/EngineSubsystemScaffold.cs` | 204 |
| `Update` | `RagdollController` | `void Update(float dt)` | `YamaEngine/Physics/RagdollSystem.cs` | 747 |
| `Update` | `RagdollPhysicsSystem` | `void Update(float dt)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 994 |
| `Update` | `RippleField` | `void Update(float deltaTime)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 134 |
| `Update` | `ShipPhysics` | `void Update(float dt, Action<Vector3, Vector3, Vector3, Vector3> applyForceTorque)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1103 |
| `Update` | `SleepManager` | `void Update(int bodyId, Vector3 velocity, Vector3 angularVelocity, float dt)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1739 |
| `Update` | `SpatialHash` | `void Update(int bodyId, Vector3 newPosition)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1221 |
| `Update` | `SteeringSystem` | `void Update()` | `YamaEngine/Physics/VehiclePhysics.cs` | 653 |
| `Update` | `TankExtension` | `void Update(WheeledVehicleComponent vehicle, float dt)` | `YamaEngine/Physics/VehiclePhysics.cs` | 838 |
| `Update` | `ThirdPersonFollowCamera` | `void Update(Vector3 targetPos, float dt, Vector2 lookDelta)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2482 |
| `Update` | `VegetationWindSystem` | `void Update(float dt)` | `YamaEngine/Physics/WindFieldSystem.cs` | 977 |
| `Update` | `VehiclePhysicsSystem` | `void Update(float dt)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 215 |
| `Update` | `VehicleSimulationSystem` | `void Update(float dt, ECS.EntityComponentSystem ecs)` | `YamaEngine/Physics/VehiclePhysics.cs` | 1156 |
| `Update` | `VelocityApplicationMode` | `void Update(float deltaTime)` | `YamaEngine/Physics/PhysicsField.cs` | 1060 |
| `Update` | `WaterBody` | `void Update(float dt)` | `YamaEngine/Physics/BuoyancySystem.cs` | 330 |
| `Update` | `WaterSoundDetector` | `void Update(float dt, Dictionary<int, (Vector3 pos, Quaternion rot)> bodyStates)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1317 |
| `Update` | `WaveGenerator` | `void Update(float dt)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1188 |
| `Update` | `WheelComponent` | `void Update(Vector3 bodyLinearVel, float dt)` | `YamaEngine/Physics/VehiclePhysics.cs` | 325 |
| `Update` | `WheeledVehicleComponent` | `void Update(float dt)` | `YamaEngine/Physics/VehiclePhysics.cs` | 967 |
| `Update` | `WindFieldSystem` | `void Update(float dt, Func<int, (Vector3 pos, Quaternion rot, Vector3 vel)> getState,` | `YamaEngine/Physics/WindFieldSystem.cs` | 581 |
| `Update` | `WindZone` | `void Update(float dt)` | `YamaEngine/Physics/WindFieldSystem.cs` | 257 |
| `UpdateAll` | `CharacterControllerManager` | `void UpdateAll(Dictionary<int, CharacterInput> inputs, float dt)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1647 |
| `UpdateAll` | `CharacterControllerManager` | `void UpdateAll(CharacterInput input, float dt)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1659 |
| `UpdateAll` | `RagdollManager` | `void UpdateAll(float dt)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1879 |
| `UpdateAndQuery` | `SweepAndPrune` | `List<(int a, int b)> UpdateAndQuery(` | `YamaEngine/Physics/BroadphaseReal.cs` | 581 |
| `UpdateAuto` | `Transmission` | `void UpdateAuto(float engineRPM, float throttle, float dt)` | `YamaEngine/Physics/VehiclePhysics.cs` | 538 |
| `UpdateAutomatic` | `Drivetrain` | `void UpdateAutomatic(float rpm)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 122 |
| `UpdateBodyState` | `BuoyancySystem` | `void UpdateBodyState(int bodyId, Vector3 position, Quaternion orientation,` | `YamaEngine/Physics/BuoyancySystem.cs` | 663 |
| `UpdateBoneTransforms` | `RagdollInstance` | `void UpdateBoneTransforms()` | `YamaEngine/Physics/RagdollSystem.cs` | 143 |
| `UpdateCollisionPairs` | `CollisionPair` | `void UpdateCollisionPairs(List<(int a, int b, Vector3 point, Vector3 normal)> currentContacts)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1511 |
| `UpdateConfiguration` | `UnityConfigurableJoint` | `void UpdateConfiguration()` | `YamaEngine/Physics/UnityJointSystem.cs` | 420 |
| `UpdateFocus` | `OriginShiftCoordinator` | `void UpdateFocus(Vector3 focusWorldPos)` | `YamaEngine/Physics/Innovations/OriginShiftCoordinator.cs` | 41 |
| `UpdateInertiaWorld` | `RigidBody` | `void UpdateInertiaWorld()` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 167 |
| `UpdateLODs` | `PhysicsOptimizationSystem` | `void UpdateLODs(Dictionary<int, Vector3> bodyPositions)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1069 |
| `UpdateLifetimes` | `DestructionSystem` | `void UpdateLifetimes(float dt)` | `YamaEngine/Physics/DestructionSystem.cs` | 466 |
| `UpdatePlatformFollow` | `CharacterControllerReal` | `void UpdatePlatformFollow(float dt)` | `YamaEngine/Physics/CharacterControllerReal.cs` | 709 |
| `UpdatePosition` | `ParticleEmitter` | `void UpdatePosition(Vector3 pos, Vector3 vel, Quaternion rot)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 301 |
| `UpdateSleep` | `SleepManager` | `void UpdateSleep(List<RigidBody> bodies, float dt)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1836 |
| `UpdateState` | `ShipPhysics` | `void UpdateState(Vector3 pos, Quaternion rot, Vector3 linVel, Vector3 angVel)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1137 |
| `UpdateStats` | `PhysicsDebugger` | `void UpdateStats(DebugStatsSnapshot stats)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1181 |
| `UpdateTime` | `PhysicsDebugger` | `void UpdateTime(double time)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 493 |
| `UpdateWorldInertia` | `RagdollBone` | `void UpdateWorldInertia()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 276 |
| `UploadParticles` | `ClothGPUSimulator` | `void UploadParticles(ClothParticle[] particles, ClothSpring[] springs)` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 507 |
| `UploadToGPU` | `VectorField` | `void UploadToGPU(RHIDevice device)` | `YamaEngine/Physics/PhysicsField.cs` | 784 |
| `UpperLimit` | `UnityHingeJoint` | `float UpperLimit` | `YamaEngine/Physics/UnityJointSystem.cs` | 196 |
| `UpshiftRPM` | `Transmission` | `float UpshiftRPM = 6000f` | `YamaEngine/Physics/VehiclePhysics.cs` | 505 |
| `UseAdaptiveSubstepping` | `PhysicsWorld` | `AdaptiveSubstepper UseAdaptiveSubstepping(AdaptiveSubstepper? existing = null)` | `YamaEngine/Physics/PhysicsWorld.cs` | 482 |
| `UseCCD` | `BodyDebugData` | `bool UseCCD` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2209 |
| `UseCCD` | `PhysicsBodyInfo` | `bool UseCCD` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2261 |
| `UseCCD` | `SelectedBodyInfo` | `bool UseCCD` | `YamaEngine/Physics/PhysicsDebugger.cs` | 357 |
| `UseCCD` | `SerializedBody` | `bool UseCCD` | `YamaEngine/Physics/PhysicsSerialization.cs` | 297 |
| `UseDefaultHumanoid` | `RagdollConfig` | `bool UseDefaultHumanoid = true` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 502 |
| `UseGPU` | `ClothComponent` | `bool UseGPU` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 156 |
| `UseGravity` | `RigidbodyComponent` | `bool UseGravity` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 154 |
| `UseLimits` | `UnityHingeJoint` | `bool UseLimits` | `YamaEngine/Physics/UnityJointSystem.cs` | 202 |
| `UseMotor` | `UnityHingeJoint` | `bool UseMotor` | `YamaEngine/Physics/UnityJointSystem.cs` | 205 |
| `UseOriginShift` | `PhysicsWorld` | `OriginShiftCoordinator UseOriginShift(Vector3? initialOrigin = null, OriginShiftCoordinator? existing = null)` | `YamaEngine/Physics/PhysicsWorld.cs` | 489 |
| `UseSimplerShapes` | `TuningAdvice` | `bool UseSimplerShapes` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1581 |
| `UseStackStabilizer` | `PhysicsWorld` | `StackStabilizer UseStackStabilizer(StackStabilizer? existing = null)` | `YamaEngine/Physics/PhysicsWorld.cs` | 496 |
| `UserData` | `BodyDesc` | `object? UserData` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 1210 |
| `UserData` | `DynamicTreeNode` | `object UserData` | `YamaEngine/Physics/BroadphaseReal.cs` | 34 |
| `UserData` | `RigidBody` | `object UserData` | `YamaEngine/Physics/RigidBodyDynamicsReal.cs` | 114 |
| `V` | `RaycastHit` | `float U, V` | `YamaEngine/Physics/PhysXIntegration.cs` | 141 |
| `V0` | `DebugPrimitive` | `DebugVertex V0` | `YamaEngine/Physics/PhysicsDebugger.cs` | 160 |
| `V1` | `DebugPrimitive` | `DebugVertex V1` | `YamaEngine/Physics/PhysicsDebugger.cs` | 161 |
| `V2` | `DebugPrimitive` | `DebugVertex V2` | `YamaEngine/Physics/PhysicsDebugger.cs` | 162 |
| `V2` | `SoftBodyTriangle` | `int V0, V1, V2` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 69 |
| `VR` | `PerformanceTarget` | `static PerformanceTarget VR` | `YamaEngine/Physics/PhysicsProfiler.cs` | 916 |
| `Valid` | `ContactPoint` | `bool Valid` | `YamaEngine/Physics/CollisionSolverReal.cs` | 79 |
| `Valid` | `NarrowphaseContactManifold` | `bool Valid` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 49 |
| `ValidateOnLoad` | `SerializationOptions` | `bool ValidateOnLoad = true` | `YamaEngine/Physics/PhysicsSerialization.cs` | 90 |
| `Value` | `CharacterHandle` | `readonly IntPtr Value` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 302 |
| `Value` | `CounterEntry` | `long Value` | `YamaEngine/Physics/PhysicsProfiler.cs` | 132 |
| `Value` | `PerformanceWarning` | `double Value` | `YamaEngine/Physics/PhysicsProfiler.cs` | 604 |
| `Value` | `PhysicsSceneHandle` | `readonly int Value` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 68 |
| `Value` | `PhysicsSystemHandle` | `readonly IntPtr Value` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 267 |
| `Value` | `ShapeHandle` | `readonly IntPtr Value` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 291 |
| `Value` | `ShapeId` | `readonly int Value` | `YamaEngine/Physics/ShapeDatabase.cs` | 26 |
| `Value` | `ShapeSettingsHandle` | `readonly IntPtr Value` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 280 |
| `Vector2` | `PhysicsVector2` | `static implicit operator Vector2(PhysicsVector2 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 249 |
| `Vector3` | `NativeVec3` | `static implicit operator Vector3(NativeVec3 v)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 59 |
| `Vector3` | `PhysicsVector3` | `static implicit operator Vector3(PhysicsVector3 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 58 |
| `Vector4` | `PhysicsVector4` | `static implicit operator Vector4(PhysicsVector4 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 314 |
| `VectorField` | `VectorField` | `VectorField()` | `YamaEngine/Physics/PhysicsField.cs` | 749 |
| `Vegetation` | `VegetationWindSystem` | `IReadOnlyList<VegetationWindData> Vegetation` | `YamaEngine/Physics/WindFieldSystem.cs` | 1002 |
| `VegetationWindSystem` | `VegetationWindSystem` | `VegetationWindSystem(WindFieldSystem wind)` | `YamaEngine/Physics/WindFieldSystem.cs` | 955 |
| `Vehicle` | `WheelComponent` | `WheeledVehicleComponent? Vehicle` | `YamaEngine/Physics/VehiclePhysics.cs` | 249 |
| `VehiclePhysicsSystem` | `VehiclePhysicsSystem` | `VehiclePhysicsSystem(PhysicsWorldV2 world, BodyHandle chassis)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 167 |
| `VehicleSimulationSystem` | `VehicleSimulationSystem` | `VehicleSimulationSystem(PhysicsWorld world)` | `YamaEngine/Physics/VehiclePhysics.cs` | 1145 |
| `VelA` | `ContactConstraint` | `Vector3 VelA` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 343 |
| `VelB` | `ContactConstraint` | `Vector3 VelB` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 344 |
| `Velocities` | `IntegrateIslandJob` | `Vector3[] Velocities` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 156 |
| `Velocities` | `IntegratePositionJob` | `Vector3[] Velocities = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 506 |
| `Velocities` | `IntegrateVelocityJob` | `Vector3[] Velocities = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 464 |
| `Velocities` | `ParticleData` | `Vector3[] Velocities` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 197 |
| `Velocities` | `PipelineStats` | `ReadOnlySpan<Vector3> Velocities` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1539 |
| `Velocities` | `SleepCheckJob` | `Vector3[] Velocities = Array.Empty<Vector3>()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 549 |
| `Velocity` | `BodyDebugData` | `Vector3 Velocity` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2198 |
| `Velocity` | `CharacterController` | `Vector3 Velocity` | `YamaEngine/Physics/CharacterController.cs` | 181 |
| `Velocity` | `CharacterControllerReal` | `PhysicsVector3 Velocity` | `YamaEngine/Physics/CharacterControllerReal.cs` | 174 |
| `Velocity` | `CharacterDebugInfo` | `Vector3 Velocity` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2040 |
| `Velocity` | `CharacterStateSnapshot` | `readonly Vector3 Velocity` | `YamaEngine/Physics/CharacterController.cs` | 107 |
| `Velocity` | `ClothPBDParticle` | `Vector3 Velocity` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 36 |
| `Velocity` | `ClothParticle` | `Vector3 Velocity` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 67 |
| `Velocity` | `ClothParticleEx` | `Vector3 Velocity` | `YamaEngine/Physics/UnityClothSystem.cs` | 35 |
| `Velocity` | `DebrisParticle` | `Vector3 Velocity` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 674 |
| `Velocity` | `EnhancedPhysicsBody` | `Vector3 Velocity` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 42 |
| `Velocity` | `FluidParticle` | `PhysicsVector3 Velocity` | `YamaEngine/Physics/FluidParticleSystem.cs` | 35 |
| `Velocity` | `FoamParticle` | `Vector3 Velocity` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 55 |
| `Velocity` | `PBDParticle` | `Vector3 Velocity` | `YamaEngine/Physics/PBDSolver.cs` | 38 |
| `Velocity` | `RigidColliderProxy` | `Vector3 Velocity` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 80 |
| `Velocity` | `SPHFluidParticle` | `Vector3 Velocity` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 52 |
| `Velocity` | `SelectedBodyInfo` | `Vector3 Velocity` | `YamaEngine/Physics/PhysicsDebugger.cs` | 339 |
| `Velocity` | `SoftBodyParticle` | `Vector3 Velocity` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 18 |
| `Velocity` | `SoftParticle` | `Vector3 Velocity` | `YamaEngine/Physics/SoftBodySystem.cs` | 32 |
| `Velocity` | `UniformVectorField` | `Vector3 Velocity` | `YamaEngine/Physics/PhysicsField.cs` | 548 |
| `Velocity` | `UnityCharacterController` | `Vector3 Velocity` | `YamaEngine/Physics/UnityCharacterController.cs` | 163 |
| `Velocity` | `UnityCharacterState` | `Vector3 Velocity` | `YamaEngine/Physics/UnityCharacterController.cs` | 103 |
| `VelocityA` | `CollisionQueryInput` | `Vector3 VelocityA` | `YamaEngine/Physics/CollisionDispatcher.cs` | 87 |
| `VelocityB` | `CollisionQueryInput` | `Vector3 VelocityB` | `YamaEngine/Physics/CollisionDispatcher.cs` | 88 |
| `VelocityBias` | `ContactSolver` | `float VelocityBias` | `YamaEngine/Physics/ContactSolver.cs` | 64 |
| `VelocityColor` | `DebugDrawConfig` | `Vector4 VelocityColor = DebugColors.Green` | `YamaEngine/Physics/PhysicsDebugger.cs` | 230 |
| `VelocityCorrectionFactor` | `StabilityParams` | `float VelocityCorrectionFactor` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1353 |
| `VelocityDamping` | `ClothSimulationSystem` | `float VelocityDamping` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 94 |
| `VelocityDamping` | `FluidSimulationSystem` | `float VelocityDamping` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 102 |
| `VelocityDamping` | `PBDSolver` | `float VelocityDamping` | `YamaEngine/Physics/PBDSolver.cs` | 414 |
| `VelocityHalf` | `FluidParticle` | `PhysicsVector3 VelocityHalf` | `YamaEngine/Physics/FluidParticleSystem.cs` | 56 |
| `VelocityIterations` | `PhysXWorld` | `int VelocityIterations` | `YamaEngine/Physics/PhysXIntegration.cs` | 186 |
| `VelocityIterations` | `PhysicsWorldConfig` | `int VelocityIterations` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 55 |
| `VelocityIterations` | `PhysicsWorldV2Settings` | `int VelocityIterations = 8` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 44 |
| `VelocityIterations` | `SolverSettings` | `int VelocityIterations` | `YamaEngine/Physics/CollisionSolverReal.cs` | 200 |
| `VelocityMode` | `VelocityApplicationMode` | `VelocityApplicationMode VelocityMode` | `YamaEngine/Physics/PhysicsField.cs` | 951 |
| `VelocityScale` | `DebugDrawConfig` | `float VelocityScale = 0.1f;      // 1m/s画多长` | `YamaEngine/Physics/PhysicsDebugger.cs` | 258 |
| `VelocitySlop` | `StabilityParams` | `float VelocitySlop` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1355 |
| `VelocityThreshold` | `CCDConfig` | `float VelocityThreshold` | `YamaEngine/Physics/CCDSystem.cs` | 35 |
| `VelocityThreshold` | `CcdConfig` | `float VelocityThreshold = 5f` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 58 |
| `Verlet用` | `SoftParticle` | `Vector3 OldPosition;       // Verlet用` | `YamaEngine/Physics/SoftBodySystem.cs` | 31 |
| `Version` | `DeserializationResult` | `int Version` | `YamaEngine/Physics/PhysicsSerialization.cs` | 158 |
| `Version` | `JoltBridge` | `static string? Version` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 876 |
| `Version` | `PhysicsSceneData` | `int Version = PhysicsSerializationVersion.Current` | `YamaEngine/Physics/PhysicsSerialization.cs` | 191 |
| `VertexA` | `EPAEdge` | `int VertexA` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1209 |
| `VertexB` | `EPAEdge` | `int VertexB` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1210 |
| `VertexC` | `EPATriangle` | `int VertexA, VertexB, VertexC` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1218 |
| `VerticalVelocity` | `CharacterControllerSystem` | `float VerticalVelocity` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 516 |
| `VerticalVelocity` | `CharacterOutput` | `float VerticalVelocity` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 408 |
| `VerticalVelocity` | `CharacterStateSnapshotNetwork` | `float VerticalVelocity` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2310 |
| `Vertices` | `CollisionMeshData` | `Vector3[] Vertices = Array.Empty<Vector3>()` | `YamaEngine/Physics/CollisionBaker.cs` | 365 |
| `Vertices` | `ConvexHullShape` | `Vector3[] Vertices` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1405 |
| `Vertices` | `ConvexMeshShape` | `PhysicsVector3[] Vertices` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2238 |
| `Vertices` | `EPAMesh` | `List<PhysicsVector3> Vertices = new List<PhysicsVector3>()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1230 |
| `Vertices` | `MeshShape` | `Vector3[] Vertices` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1480 |
| `Vertices` | `NarrowphaseSystem` | `Vector3[] Vertices = new Vector3[4]` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 634 |
| `VeryLowCcd` | `LODConfig` | `bool VeryLowCcd = false` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 962 |
| `VeryLowDistance` | `LODConfig` | `float VeryLowDistance = 100f` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 941 |
| `VeryLowIterations` | `LODConfig` | `int VeryLowIterations = 1` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 950 |
| `VeryLowSubsteps` | `LODConfig` | `int VeryLowSubsteps = 1` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 956 |
| `Viscosity` | `FluidConfig` | `float Viscosity` | `YamaEngine/Physics/FluidParticleSystem.cs` | 162 |
| `ViscosityKernelLaplacian` | `FluidSimulationSystem` | `float ViscosityKernelLaplacian(float r)` | `YamaEngine/Physics/FluidSimulationSystem.cs` | 456 |
| `ViscosityLaplacian` | `SPHKernel` | `static float ViscosityLaplacian(float r, float h)` | `YamaEngine/Physics/FluidParticleSystem.cs` | 110 |
| `Volume` | `AABB` | `float Volume` | `YamaEngine/Physics/BroadphaseSystem.cs` | 59 |
| `Volume` | `AABBShape` | `float Volume()` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 1507 |
| `Volume` | `BoxShape` | `float Volume` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1132 |
| `Volume` | `CapsuleShape` | `float Volume` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1222 |
| `Volume` | `ChildShape` | `float Volume` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1639 |
| `Volume` | `ConvexHullShape` | `float Volume` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1411 |
| `Volume` | `ForceField` | `PhysicsFieldVolume Volume` | `YamaEngine/Physics/PhysicsField.cs` | 310 |
| `Volume` | `HeightfieldShape` | `float Volume` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1735 |
| `Volume` | `MagneticBody` | `float Volume` | `YamaEngine/Physics/MagnetismSystem.cs` | 198 |
| `Volume` | `MeshShape` | `float Volume` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1488 |
| `Volume` | `NoiseField` | `PhysicsFieldVolume Volume` | `YamaEngine/Physics/PhysicsField.cs` | 677 |
| `Volume` | `PlaneShape` | `float Volume` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1374 |
| `Volume` | `RadialVectorField` | `PhysicsFieldVolume Volume` | `YamaEngine/Physics/PhysicsField.cs` | 572 |
| `Volume` | `ShapeExportData` | `float Volume` | `YamaEngine/Physics/ShapeDatabase.cs` | 730 |
| `Volume` | `SphereShape` | `float Volume` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1086 |
| `Volume` | `UniformVectorField` | `PhysicsFieldVolume Volume` | `YamaEngine/Physics/PhysicsField.cs` | 541 |
| `Volume` | `VectorField` | `PhysicsFieldVolume Volume` | `YamaEngine/Physics/PhysicsField.cs` | 728 |
| `Volume` | `VortexField` | `PhysicsFieldVolume Volume` | `YamaEngine/Physics/PhysicsField.cs` | 619 |
| `VolumePBDConstraint` | `VolumePBDConstraint` | `VolumePBDConstraint(int i0, int i1, int i2, int i3, float restVolume, float stiffness = 1.0f)` | `YamaEngine/Physics/PBDSolver.cs` | 189 |
| `VoronoiFracture` | `DestructionSystem` | `List<Fragment> VoronoiFracture(Vector3[] sourceVertices, int[] sourceIndices,` | `YamaEngine/Physics/DestructionSystem.cs` | 79 |
| `VortexAxis` | `ForceField` | `Vector3 VortexAxis` | `YamaEngine/Physics/PhysicsField.cs` | 323 |
| `VortexConfig` | `WindZone` | `VortexConfig? VortexConfig` | `YamaEngine/Physics/WindFieldSystem.cs` | 90 |
| `VortexField` | `VortexField` | `VortexField()` | `YamaEngine/Physics/PhysicsField.cs` | 631 |
| `W` | `NativeQuat` | `float W` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 73 |
| `W` | `PhysicsQuaternion` | `float X, Y, Z, W` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 333 |
| `W` | `PhysicsVector4` | `float X, Y, Z, W` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 305 |
| `Wait` | `PhysicsJobBatch` | `void Wait()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 755 |
| `Wait` | `PhysicsJobBatch` | `bool Wait(int timeoutMs)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 763 |
| `Wait` | `PhysicsJobBatch` | `bool Wait(TimeSpan timeout)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 771 |
| `WaitIdle` | `PhysicsJobSystem` | `int WaitIdle(int timeoutMs = 10000)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1092 |
| `WaitIdle` | `PhysicsJobSystem` | `bool WaitIdle(TimeSpan timeout)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1105 |
| `Wake` | `PhysicsWorker` | `void Wake()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 629 |
| `WakeAll` | `PipelineStats` | `void WakeAll()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1583 |
| `WakeOnCollision` | `SleepManager` | `void WakeOnCollision(RigidBody bodyA, RigidBody bodyB)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1821 |
| `WakeUp` | `EnhancedPhysicsBody` | `void WakeUp()` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 73 |
| `WakeUp` | `PhysXWorld` | `void WakeUp(IntPtr actor)` | `YamaEngine/Physics/PhysXIntegration.cs` | 421 |
| `WakeUp` | `PhysicsWorldStats` | `void WakeUp(BodyHandle handle)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 880 |
| `WakeUp` | `RagdollBone` | `void WakeUp()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 325 |
| `WakeUp` | `RigidbodyComponent` | `void WakeUp()` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 361 |
| `WakeUp` | `SleepManager` | `void WakeUp(int bodyId)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1775 |
| `WakeUp` | `UnityClothSimulator` | `void WakeUp()` | `YamaEngine/Physics/UnityClothSystem.cs` | 411 |
| `WakeUpAll` | `PhysicsWorldReal` | `void WakeUpAll()` | `YamaEngine/Physics/PhysicsWorldReal.cs` | 808 |
| `WakeUpAll` | `SleepManager` | `void WakeUpAll()` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1795 |
| `WakeUpAll` | `SleepManager` | `void WakeUpAll(List<RigidBody> bodies)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1805 |
| `WakeUpInRange` | `SleepManager` | `void WakeUpInRange(Dictionary<int, Vector3> positions, Vector3 center, float radius)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1782 |
| `WakeUpRadius` | `SleepManager` | `float WakeUpRadius = 2f;                  // 唤醒半径` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1688 |
| `WalkSpeed` | `CharacterSettings` | `float WalkSpeed = 5.0f` | `YamaEngine/Physics/CharacterController.cs` | 59 |
| `WalkSpeed` | `UnityCharacterSettings` | `float WalkSpeed = 5f` | `YamaEngine/Physics/UnityCharacterController.cs` | 36 |
| `WalkStairsExtraDistance` | `NativeCharacterUpdateSettings` | `float WalkStairsExtraDistance` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 192 |
| `WalkStairsUpExtraHeight` | `NativeCharacterUpdateSettings` | `float WalkStairsUpExtraHeight` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 193 |
| `WallFriction` | `UnityCharacterSettings` | `float WallFriction = 0.1f` | `YamaEngine/Physics/UnityCharacterController.cs` | 88 |
| `WallJumpHorizontalSpeed` | `CharacterConfig` | `float WallJumpHorizontalSpeed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 146 |
| `WallJumpVerticalSpeed` | `CharacterConfig` | `float WallJumpVerticalSpeed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 149 |
| `WallNormal` | `CharacterDebugInfo` | `Vector3 WallNormal` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2050 |
| `WallNormal` | `UnityCharacterState` | `Vector3 WallNormal` | `YamaEngine/Physics/UnityCharacterController.cs` | 118 |
| `WallSlideMaxSpeed` | `CharacterConfig` | `float WallSlideMaxSpeed` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 140 |
| `WarmStartFactor` | `EnhancedContactSolverData` | `float WarmStartFactor` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 92 |
| `WarmStartFactor` | `JacobianSolver` | `float WarmStartFactor` | `YamaEngine/Physics/ConstraintSystem.cs` | 1181 |
| `WarmStartingFactor` | `StabilityParams` | `float WarmStartingFactor` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1365 |
| `WarmstartFactor` | `SolverSettings` | `float WarmstartFactor` | `YamaEngine/Physics/CollisionSolverReal.cs` | 218 |
| `WarningColor` | `DebugDrawConfig` | `Vector4 WarningColor = DebugColors.Orange` | `YamaEngine/Physics/PhysicsDebugger.cs` | 252 |
| `WarningCount` | `DebugSnapshot` | `int WarningCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2306 |
| `WarningCount` | `PerformanceWarningSystem` | `int WarningCount` | `YamaEngine/Physics/PhysicsProfiler.cs` | 732 |
| `WarningCount` | `PhysicsDebugger` | `int WarningCount` | `YamaEngine/Physics/PhysicsDebugger.cs` | 1079 |
| `WarningPosition` | `PhysicsDebugOverlay` | `Vector2 WarningPosition` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2335 |
| `WarningRaised` | `PerformanceWarningSystem` | `event Action<PerformanceWarning>? WarningRaised` | `YamaEngine/Physics/PhysicsProfiler.cs` | 642 |
| `Warnings` | `DeserializationResult` | `List<string>? Warnings` | `YamaEngine/Physics/PhysicsSerialization.cs` | 160 |
| `Water` | `FluidConfig` | `static FluidConfig Water` | `YamaEngine/Physics/FluidParticleSystem.cs` | 195 |
| `Water` | `FluidProperties` | `static FluidProperties Water` | `YamaEngine/Physics/BuoyancySystem.cs` | 61 |
| `Water` | `MagneticMaterials` | `static MagneticBody Water` | `YamaEngine/Physics/MagnetismSystem.cs` | 932 |
| `WaterBodies` | `BuoyancySystem` | `IReadOnlyList<WaterBody> WaterBodies` | `YamaEngine/Physics/BuoyancySystem.cs` | 419 |
| `WaterBody` | `WaterBody` | `WaterBody()` | `YamaEngine/Physics/BuoyancySystem.cs` | 226 |
| `WaterColor` | `EnhancedFluidSystem` | `Vector3 WaterColor` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 343 |
| `WaterDepth` | `CharacterOutput` | `float WaterDepth` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 441 |
| `WaterDepth` | `EnhancedFluidSystem` | `float WaterDepth` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 342 |
| `WaterDrag` | `CharacterConfig` | `float WaterDrag` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 209 |
| `WaterLevel` | `EnhancedFluidSystem` | `float WaterLevel` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 341 |
| `WaterSoundDetector` | `WaterSoundDetector` | `WaterSoundDetector(BuoyancySystem buoyancy)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1307 |
| `WaveAmplitudeMultiplier` | `WaterBody` | `float WaveAmplitudeMultiplier = 1f` | `YamaEngine/Physics/BuoyancySystem.cs` | 223 |
| `WaveCount` | `WaveGenerator` | `int WaveCount` | `YamaEngine/Physics/BuoyancySystem.cs` | 1164 |
| `WetAsphalt` | `PacejkaTireModel` | `static PacejkaTireModel WetAsphalt` | `YamaEngine/Physics/VehiclePhysics.cs` | 101 |
| `WheelComponent` | `WheelComponent` | `WheelComponent()` | `YamaEngine/Physics/VehiclePhysics.cs` | 314 |
| `Wheels` | `WheeledVehicleComponent` | `List<WheelComponent> Wheels` | `YamaEngine/Physics/VehiclePhysics.cs` | 896 |
| `Width` | `FlagPhysics` | `int Width` | `YamaEngine/Physics/WindFieldSystem.cs` | 1022 |
| `Width` | `HeightFieldShape` | `int Width` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 2323 |
| `Width` | `ShipConfig` | `float Width` | `YamaEngine/Physics/BuoyancySystem.cs` | 1026 |
| `Wind` | `ClothGPUSimulator` | `Vector3 Wind` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 441 |
| `Wind` | `ForceFieldSystem` | `WindField Wind` | `YamaEngine/Physics/ForceFieldSystem.cs` | 704 |
| `Wind` | `ForceFieldSystemManager` | `WindField Wind` | `YamaEngine/Physics/ForceFieldSystem.cs` | 1202 |
| `WindDragCoefficient` | `ClothSimulationSystem` | `float WindDragCoefficient` | `YamaEngine/Physics/ClothSimulationSystem.cs` | 95 |
| `WindFieldSystem` | `WindFieldSystem` | `WindFieldSystem()` | `YamaEngine/Physics/WindFieldSystem.cs` | 380 |
| `WindMultiplier` | `ParticleSystemConfig` | `float WindMultiplier` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 98 |
| `WindStrength` | `ClothConfig` | `float WindStrength = 0.5f` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 119 |
| `WindStrength` | `UnityClothSettings` | `float WindStrength = 2f` | `YamaEngine/Physics/UnityClothSystem.cs` | 174 |
| `WindTurbulence` | `UnityClothSettings` | `float WindTurbulence = 0.3f` | `YamaEngine/Physics/UnityClothSystem.cs` | 177 |
| `WindVector` | `WindVisualizationData` | `Vector3 WindVector` | `YamaEngine/Physics/WindFieldSystem.cs` | 929 |
| `WindVelocity` | `ParticlePhysicsSystem` | `Vector3 WindVelocity` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 540 |
| `WindZones` | `WindFieldSystem` | `IReadOnlyList<WindZone> WindZones` | `YamaEngine/Physics/WindFieldSystem.cs` | 368 |
| `WingArea` | `FlyingVehicleExtension` | `float WingArea = 16f` | `YamaEngine/Physics/VehiclePhysics.cs` | 858 |
| `WireSegments` | `GizmoArrow` | `int WireSegments` | `YamaEngine/Physics/ForceFieldSystem.cs` | 922 |
| `WorkerCount` | `PhysicsJobSystem` | `int WorkerCount` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 800 |
| `WorkerId` | `PhysicsWorker` | `int WorkerId` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 607 |
| `World` | `OriginShiftCoordinator` | `Vector3 World(Vector3 localPos)` | `YamaEngine/Physics/Innovations/OriginShiftCoordinator.cs` | 38 |
| `World` | `PhysXPhysicsSystem` | `PhysXWorld World` | `YamaEngine/Physics/PhysXIntegration.cs` | 469 |
| `World` | `PhysicsDemoSetup` | `PhysicsWorldReal World` | `YamaEngine/Physics/PhysicsDemoScene.cs` | 288 |
| `World` | `PhysicsScene` | `PhysicsWorld? World` | `YamaEngine/EngineSubsystemScaffold.cs` | 196 |
| `World` | `PhysicsSceneInstance` | `PhysicsWorldReal World` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 94 |
| `World` | `RigidbodyComponent` | `PhysicsWorld World` | `YamaEngine/Physics/UnityRigidbodySystem.cs` | 117 |
| `World` | `VehiclePhysicsSystem` | `PhysicsWorldV2? World` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 140 |
| `WorldAnchorA` | `PulleyConstraint` | `PhysicsVector3 WorldAnchorA` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1284 |
| `WorldAnchorB` | `PulleyConstraint` | `PhysicsVector3 WorldAnchorB` | `YamaEngine/Physics/CollisionSolverReal.cs` | 1285 |
| `WorldOffset` | `UnityClothComponent` | `Vector3 WorldOffset` | `YamaEngine/Physics/UnityClothSystem.cs` | 216 |
| `WrapAngle` | `MathHelper` | `static float WrapAngle(float angle)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1542 |
| `WrapAnglePositive` | `MathHelper` | `static float WrapAnglePositive(float angle)` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 1551 |
| `WriteBool` | `PhysicsBinaryWriter` | `void WriteBool(bool v)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 396 |
| `WriteByte` | `PhysicsBinaryWriter` | `void WriteByte(byte v)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 394 |
| `WriteByteArray` | `PhysicsBinaryWriter` | `void WriteByteArray(byte[]? arr)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 498 |
| `WriteDouble` | `PhysicsBinaryWriter` | `void WriteDouble(double v)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 404 |
| `WriteFloatArray` | `PhysicsBinaryWriter` | `void WriteFloatArray(float[]? arr)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 458 |
| `WriteInt16` | `PhysicsBinaryWriter` | `void WriteInt16(short v)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 397 |
| `WriteInt32` | `PhysicsBinaryWriter` | `void WriteInt32(int v)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 399 |
| `WriteInt64` | `PhysicsBinaryWriter` | `void WriteInt64(long v)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 401 |
| `WriteIntArray` | `PhysicsBinaryWriter` | `void WriteIntArray(int[]? arr)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 470 |
| `WriteMatrix4x4` | `PhysicsBinaryWriter` | `void WriteMatrix4x4(Matrix4x4 m)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 436 |
| `WriteQuaternion` | `PhysicsBinaryWriter` | `void WriteQuaternion(Quaternion q)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 428 |
| `WriteSByte` | `PhysicsBinaryWriter` | `void WriteSByte(sbyte v)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 395 |
| `WriteSingle` | `PhysicsBinaryWriter` | `void WriteSingle(float v)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 403 |
| `WriteString` | `PhysicsBinaryWriter` | `void WriteString(string? s)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 445 |
| `WriteStringDict` | `PhysicsBinaryWriter` | `void WriteStringDict(Dictionary<string, string>? dict)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 511 |
| `WriteUInt16` | `PhysicsBinaryWriter` | `void WriteUInt16(ushort v)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 398 |
| `WriteUInt32` | `PhysicsBinaryWriter` | `void WriteUInt32(uint v)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 400 |
| `WriteUInt64` | `PhysicsBinaryWriter` | `void WriteUInt64(ulong v)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 402 |
| `WriteVector2` | `PhysicsBinaryWriter` | `void WriteVector2(Vector2 v)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 407 |
| `WriteVector3` | `PhysicsBinaryWriter` | `void WriteVector3(Vector3 v)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 413 |
| `WriteVector3Array` | `PhysicsBinaryWriter` | `void WriteVector3Array(Vector3[]? arr)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 482 |
| `WriteVector4` | `PhysicsBinaryWriter` | `void WriteVector4(Vector4 v)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 420 |
| `X` | `NativeQuat` | `float X` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 70 |
| `X` | `NativeVec3` | `float X` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 52 |
| `XDrive` | `UnityConfigurableJoint` | `JointDrive XDrive` | `YamaEngine/Physics/UnityJointSystem.cs` | 389 |
| `XMotion` | `UnityConfigurableJoint` | `ConfigurableJointMotion XMotion` | `YamaEngine/Physics/UnityJointSystem.cs` | 353 |
| `Y` | `NativeQuat` | `float Y` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 71 |
| `Y` | `NativeVec3` | `float Y` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 53 |
| `Y` | `PhysicsVector2` | `float X, Y` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 240 |
| `YDrive` | `UnityConfigurableJoint` | `JointDrive YDrive` | `YamaEngine/Physics/UnityJointSystem.cs` | 392 |
| `YMotion` | `UnityConfigurableJoint` | `ConfigurableJointMotion YMotion` | `YamaEngine/Physics/UnityJointSystem.cs` | 356 |
| `Yaw` | `ThirdPersonFollowCamera` | `float Yaw` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2460 |
| `Z` | `NativeQuat` | `float Z` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 72 |
| `Z` | `NativeVec3` | `float Z` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 54 |
| `Z` | `PhysicsVector3` | `float X, Y, Z` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 33 |
| `ZDrive` | `UnityConfigurableJoint` | `JointDrive ZDrive` | `YamaEngine/Physics/UnityJointSystem.cs` | 395 |
| `ZMotion` | `UnityConfigurableJoint` | `ConfigurableJointMotion ZMotion` | `YamaEngine/Physics/UnityJointSystem.cs` | 359 |
| `ZoneCount` | `CharacterZoneManager` | `int ZoneCount` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2118 |
| `_accumulatedForce` | `PhysicsJoint` | `float _accumulatedForce` | `YamaEngine/Physics/ConstraintSystem.cs` | 92 |
| `_accumulatedTorque` | `PhysicsJoint` | `float _accumulatedTorque` | `YamaEngine/Physics/ConstraintSystem.cs` | 93 |
| `angle` | `NativeCharacterUpdateSettings` | `float MaxSlopeAngle;           // Max walkable slope angle (radians)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 188 |
| `angle` | `NativeGroundState` | `float SlopeCosAngle;           // Cosine of slope angle` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 181 |
| `b` | `PhysicsQuaternion` | `static PhysicsQuaternion operator *(PhysicsQuaternion a, PhysicsQuaternion b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 348 |
| `b` | `PhysicsVector2` | `static PhysicsVector2 operator +(PhysicsVector2 a, PhysicsVector2 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 255 |
| `b` | `PhysicsVector2` | `static PhysicsVector2 operator -(PhysicsVector2 a, PhysicsVector2 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 259 |
| `b` | `PhysicsVector2` | `static PhysicsVector2 operator *(PhysicsVector2 a, PhysicsVector2 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 275 |
| `b` | `PhysicsVector3` | `static PhysicsVector3 operator +(PhysicsVector3 a, PhysicsVector3 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 64 |
| `b` | `PhysicsVector3` | `static PhysicsVector3 operator -(PhysicsVector3 a, PhysicsVector3 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 68 |
| `b` | `PhysicsVector3` | `static PhysicsVector3 operator +(PhysicsVector3 a, Vector3 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 73 |
| `b` | `PhysicsVector3` | `static PhysicsVector3 operator +(Vector3 a, PhysicsVector3 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 77 |
| `b` | `PhysicsVector3` | `static PhysicsVector3 operator -(PhysicsVector3 a, Vector3 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 81 |
| `b` | `PhysicsVector3` | `static PhysicsVector3 operator -(Vector3 a, PhysicsVector3 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 85 |
| `b` | `PhysicsVector3` | `static PhysicsVector3 operator *(PhysicsVector3 a, PhysicsVector3 b)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 101 |
| `batchSize` | `PhysicsJobSystem` | `T[] ParallelForCollect<T>(string name, int count, Func<int, T> body, int batchSize = 0)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1052 |
| `body局部系上的连接点` | `SpringForce` | `Vector3 LocalAttach;      // body局部系上的连接点` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 516 |
| `climbed` | `NativeCharacterUpdateSettings` | `float UpStandHeight;           // Step height that can be climbed` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 189 |
| `count` | `SpatialHashGrid` | `void Build<T>(T[] particles, int count)` | `YamaEngine/Physics/BroadphaseReal.cs` | 887 |
| `descended` | `NativeCharacterUpdateSettings` | `float DownStandHeight;         // Step height that can be descended` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 190 |
| `direction` | `NativeCharacterUpdateSettings` | `NativeVec3 Up;                 // Up direction (usually 0,1,0)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 194 |
| `distance` | `NativeCharacterUpdateSettings` | `float StickToFloorDistance;    // Keep character stuck to floor within this distance` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 191 |
| `distance` | `NativeRaycastResult` | `float Distance;               // World-space distance` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 139 |
| `factor` | `NativePhysicsSettings` | `float Baumgarte;              // Position correction factor (0..1)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 96 |
| `fighting` | `DebugPrimitive` | `float DepthBias;     // 用来避免Z-fighting` | `YamaEngine/Physics/PhysicsDebugger.cs` | 164 |
| `filtering` | `NativeBodyCreationSettings` | `ushort CollisionMask;         // Mask for filtering` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 125 |
| `i` | `SpanRef` | `ref T this[int i]` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 494 |
| `id` | `DebugPrimitive` | `int UserData;        // 关联的body/constraint id` | `YamaEngine/Physics/PhysicsDebugger.cs` | 166 |
| `layer` | `NativeBodyCreationSettings` | `ushort ObjectLayer;           // Collision layer` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 124 |
| `layer` | `PhysicsLayerCollisionMatrix` | `uint this[PhysicsLayer layer]` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 165 |
| `layerIndex` | `PhysicsLayerCollisionMatrix` | `uint this[int layerIndex]` | `YamaEngine/Physics/UnityPhysicsLayerSystem.cs` | 154 |
| `list` | `ListAsSpanExtensions` | `static Span<T> AsSpan<T>(this List<T> list)` | `YamaEngine/Physics/ListAsSpanExtensions.cs` | 24 |
| `mesh` | `NativeRaycastResult` | `byte SubShapeId;              // triangle / face id within compound/mesh` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 140 |
| `m³` | `FluidProperties` | `float Density;           // kg/m³` | `YamaEngine/Physics/BuoyancySystem.cs` | 46 |
| `new` | `BodyHandle` | `static readonly BodyHandle Null = new(-1, 0)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 92 |
| `new` | `ChildShape` | `List<ChildShape> Children = new()` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1633 |
| `new` | `ClothAsset` | `ClothConfig Config = new()` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 139 |
| `new` | `ClothConfig` | `Vector3 WindDirection = new(1, 0, 0)` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 117 |
| `new` | `ClothSystem` | `Vector3 Gravity = new(0, -9.81f, 0)` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 815 |
| `new` | `ConstraintData` | `readonly List<int> BodyIndices = new(16)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 163 |
| `new` | `ConstraintData` | `readonly List<int> ContactIndices = new(16)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 164 |
| `new` | `ConstraintData` | `readonly List<int> ConstraintIndices = new(16)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 165 |
| `new` | `DebugColors` | `static readonly Vector4 White = new(1, 1, 1, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 74 |
| `new` | `DebugColors` | `static readonly Vector4 Black = new(0, 0, 0, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 75 |
| `new` | `DebugColors` | `static readonly Vector4 Red = new(1, 0, 0, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 76 |
| `new` | `DebugColors` | `static readonly Vector4 Green = new(0, 1, 0, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 77 |
| `new` | `DebugColors` | `static readonly Vector4 Blue = new(0, 0.4f, 1, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 78 |
| `new` | `DebugColors` | `static readonly Vector4 Yellow = new(1, 1, 0, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 79 |
| `new` | `DebugColors` | `static readonly Vector4 Cyan = new(0, 1, 1, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 80 |
| `new` | `DebugColors` | `static readonly Vector4 Magenta = new(1, 0, 1, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 81 |
| `new` | `DebugColors` | `static readonly Vector4 Orange = new(1, 0.5f, 0, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 82 |
| `new` | `DebugColors` | `static readonly Vector4 Purple = new(0.6f, 0, 0.8f, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 83 |
| `new` | `DebugColors` | `static readonly Vector4 Gray = new(0.5f, 0.5f, 0.5f, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 84 |
| `new` | `DebugColors` | `static readonly Vector4 DarkGray = new(0.25f, 0.25f, 0.25f, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 85 |
| `new` | `DebugColors` | `static readonly Vector4 LightGray = new(0.75f, 0.75f, 0.75f, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 86 |
| `new` | `DebugColors` | `static readonly Vector4 Brown = new(0.5f, 0.3f, 0.1f, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 87 |
| `new` | `DebugColors` | `static readonly Vector4 Pink = new(1, 0.5f, 0.7f, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 88 |
| `new` | `DebugColors` | `static readonly Vector4 Lime = new(0.5f, 1, 0, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 89 |
| `new` | `DebugColors` | `static readonly Vector4 Teal = new(0, 0.5f, 0.5f, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 90 |
| `new` | `DebugColors` | `static readonly Vector4 Navy = new(0, 0, 0.5f, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 91 |
| `new` | `DebugColors` | `static readonly Vector4 Maroon = new(0.5f, 0, 0, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 92 |
| `new` | `DebugColors` | `static readonly Vector4 Olive = new(0.5f, 0.5f, 0, 1)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 93 |
| `new` | `DebugDrawConfig` | `Vector4 GridColor = new(0.3f, 0.3f, 0.3f, 0.5f)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 242 |
| `new` | `DebugDrawConfig` | `Vector4 SweptShapeColor = new(1, 1, 0, 0.3f)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 249 |
| `new` | `DebugDrawConfig` | `Vector4 BroadphasePairColor = new(1, 1, 0, 0.2f)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 250 |
| `new` | `DestructibleAsset` | `List<DestructibleChunk> Chunks = new()` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 642 |
| `new` | `DestructibleAsset` | `DestructibleMaterial Material = new()` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 646 |
| `new` | `DestructibleAsset` | `Vector3 HalfExtents = new(0.5f, 0.5f, 0.5f)` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 648 |
| `new` | `DestructibleChunk` | `List<Vector3> Vertices = new()` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 615 |
| `new` | `DestructibleChunk` | `List<int> Indices = new()` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 617 |
| `new` | `DestructibleChunk` | `List<int> Children = new()` | `YamaEngine/Physics/ClothDestructionSystem.cs` | 619 |
| `new` | `DestructibleSystem` | `Vector3 CameraPosition = new(0, 0, -10f)` | `YamaEngine/Physics/DestructibleSystem.cs` | 508 |
| `new` | `DestructibleSystem` | `Random RNG = new(1337)` | `YamaEngine/Physics/DestructibleSystem.cs` | 511 |
| `new` | `EngineModel` | `List<(float rpm, float torque)> TorqueCurve = new()` | `YamaEngine/Physics/VehiclePhysics.cs` | 419 |
| `new` | `FractureResult` | `List<EditableMesh> ChunkMeshes = new()` | `YamaEngine/Physics/DestructibleSystem.cs` | 91 |
| `new` | `FractureResult` | `List<Vector3> ChunkPositions = new()` | `YamaEngine/Physics/DestructibleSystem.cs` | 94 |
| `new` | `GizmoArrow` | `Vector4 RangeColor = new(0.2f, 0.8f, 1.0f, 0.6f)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 912 |
| `new` | `GizmoArrow` | `Vector4 DirectionColor = new(1.0f, 0.9f, 0.2f, 1.0f)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 915 |
| `new` | `GizmoArrow` | `Vector4 OutwardColor = new(1.0f, 0.3f, 0.3f, 1.0f)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 918 |
| `new` | `GizmoArrow` | `Vector4 InwardColor = new(0.3f, 0.5f, 1.0f, 1.0f)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 919 |
| `new` | `JobNode` | `List<JobNode> Dependencies = new()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1198 |
| `new` | `JobNode` | `List<JobNode> Dependents = new()` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1199 |
| `new` | `MagneticSource` | `List<MagneticPole> ActivePoles = new(); // 多极磁体` | `YamaEngine/Physics/MagnetismSystem.cs` | 72 |
| `new` | `ParticleEmitterConfig` | `Vector3 StartColor = new(1f, 0.8f, 0.2f)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 145 |
| `new` | `ParticleEmitterConfig` | `Vector3 EndColor = new(0.5f, 0.1f, 0f)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 146 |
| `new` | `ParticleGroup` | `HashSet<int> ParticleIndices = new()` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 1331 |
| `new` | `PhysicsBodyInfo` | `Dictionary<string, string> CustomProperties = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2268 |
| `new` | `PhysicsConstraintInfo` | `Dictionary<string, string> Properties = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2345 |
| `new` | `PhysicsIsland` | `readonly List<int> BodyIndices = new(16)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 227 |
| `new` | `PhysicsIsland` | `readonly List<int> ContactIndices = new(16)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 229 |
| `new` | `PhysicsIsland` | `readonly List<int> ConstraintIndices = new(16)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 231 |
| `new` | `PhysicsMaterialInfo` | `Vector4 DebugColor = new(1, 1, 1, 1)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2325 |
| `new` | `PhysicsMaterialInfo` | `Dictionary<string, string> Properties = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2326 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial Default = new("Default", 0.6f, 0.2f, 1000f)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 406 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial Metal = new("Metal", 0.3f, 0.3f, 7800f,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 409 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial PolishedMetal = new("PolishedMetal", 0.15f, 0.4f, 7800f,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 413 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial Wood = new("Wood", 0.5f, 0.25f, 600f,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 417 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial Rubber = new("Rubber", 0.9f, 0.8f, 1100f,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 421 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial Ice = new("Ice", 0.02f, 0.1f, 920f,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 425 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial Concrete = new("Concrete", 0.7f, 0.15f, 2400f,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 430 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial Glass = new("Glass", 0.4f, 0.5f, 2500f,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 434 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial Flesh = new("Flesh", 0.8f, 0.05f, 1050f,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 438 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial Grass = new("Grass", 0.6f, 0.2f, 1200f,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 442 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial Sand = new("Sand", 0.65f, 0.05f, 1600f,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 446 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial Mud = new("Mud", 0.5f, 0.02f, 1700f,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 450 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial Plastic = new("Plastic", 0.5f, 0.35f, 950f,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 454 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial Sponge = new("Sponge", 0.7f, 0.1f, 50f,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 458 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial Frictionless = new("Frictionless", 0f, 0f, 1000f,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 462 |
| `new` | `PhysicsMaterialPresets` | `static readonly PhysicsMaterial Bouncy = new("Bouncy", 0.3f, 1.0f, 1200f,` | `YamaEngine/Physics/PhysicsMaterial.cs` | 468 |
| `new` | `PhysicsPipeline` | `Vector3 Gravity = new(0, -9.81f, 0)` | `YamaEngine/Physics/PhysicsJobSystem.cs` | 1343 |
| `new` | `PhysicsSceneData` | `Vector3 Gravity = new(0, -9.81f, 0)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 194 |
| `new` | `PhysicsSceneData` | `List<SerializedShape> Shapes = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 197 |
| `new` | `PhysicsSceneData` | `List<SerializedMaterial> Materials = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 198 |
| `new` | `PhysicsSceneData` | `List<SerializedBody> Bodies = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 199 |
| `new` | `PhysicsSceneData` | `List<SerializedConstraint> Constraints = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 200 |
| `new` | `PhysicsSceneData` | `Dictionary<string, string> Metadata = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 201 |
| `new` | `PhysicsShapeInfo` | `Vector3 BoxHalfExtents = new(0.5f)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2277 |
| `new` | `PhysicsWorldSettings` | `Vector3 Gravity = new(0, -9.81f, 0)` | `YamaEngine/Physics/PhysicsWorld.cs` | 35 |
| `new` | `PhysicsWorldV2` | `PhysicsWorldStats Stats = new()` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 304 |
| `new` | `PhysicsWorldV2Settings` | `Vector3 Gravity = new(0f, -9.81f, 0f)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 41 |
| `new` | `RagdollBone` | `List<int> ChildIds = new(4)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 146 |
| `new` | `RagdollConfig` | `List<RagdollBone> Bones = new()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 487 |
| `new` | `RagdollConfig` | `List<RagdollJoint> Joints = new()` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 488 |
| `new` | `RagdollConfig` | `Vector3 Gravity = new(0, -9.81f, 0)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 489 |
| `new` | `RaycastSuspension` | `Vector3 LocalRayDir = new(0, -1, 0)` | `YamaEngine/Physics/VehiclePhysics.cs` | 167 |
| `new` | `SceneDiff` | `List<SerializedBody> AddedBodies = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2189 |
| `new` | `SceneDiff` | `List<SerializedBody> RemovedBodies = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2190 |
| `new` | `SceneDiff` | `List<SerializedBody> ModifiedBodies = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2191 |
| `new` | `SceneDiff` | `List<SerializedShape> AddedShapes = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2192 |
| `new` | `SceneDiff` | `List<SerializedShape> RemovedShapes = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2193 |
| `new` | `SceneDiff` | `List<SerializedConstraint> AddedConstraints = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2194 |
| `new` | `SceneDiff` | `List<SerializedConstraint> RemovedConstraints = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 2195 |
| `new` | `SelectedBodyInfo` | `List<int> Contacts = new()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 360 |
| `new` | `SelectedBodyInfo` | `List<int> Constraints = new()` | `YamaEngine/Physics/PhysicsDebugger.cs` | 361 |
| `new` | `SerializedBody` | `Dictionary<string, string> CustomProperties = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 308 |
| `new` | `SerializedConstraint` | `Dictionary<string, string> Properties = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 327 |
| `new` | `SerializedMaterial` | `Vector4 DebugColor = new(1, 1, 1, 1)` | `YamaEngine/Physics/PhysicsSerialization.cs` | 261 |
| `new` | `SerializedMaterial` | `Dictionary<string, string> Properties = new()` | `YamaEngine/Physics/PhysicsSerialization.cs` | 262 |
| `new` | `UnityClothSettings` | `Vector3 WindDirection = new(1, 0, 0)` | `YamaEngine/Physics/UnityClothSystem.cs` | 171 |
| `new` | `VehiclePhysicsSystem` | `readonly List<Wheel> Wheels = new(4)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 141 |
| `new` | `VehiclePhysicsSystem` | `readonly Engine EngineData = new()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 142 |
| `new` | `VehiclePhysicsSystem` | `readonly Drivetrain DrivetrainData = new()` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 143 |
| `new` | `WaterBody` | `Vector4 Color = new(0.1f, 0.3f, 0.7f, 0.7f)` | `YamaEngine/Physics/BuoyancySystem.cs` | 220 |
| `new` | `WaterBody` | `Vector4 DeepColor = new(0.01f, 0.05f, 0.2f, 0.9f)` | `YamaEngine/Physics/BuoyancySystem.cs` | 221 |
| `new` | `WheeledVehicleComponent` | `Vector3 HalfExtents = new(1f, 0.6f, 2.2f)` | `YamaEngine/Physics/VehiclePhysics.cs` | 923 |
| `new` | `WheeledVehicleComponent` | `Vector3 CenterOfMassOffset = new(0, -0.3f, 0)` | `YamaEngine/Physics/VehiclePhysics.cs` | 926 |
| `new` | `WindField` | `Vector3 WindDirection = new(1, 0, 0)` | `YamaEngine/Physics/ForceFieldSystem.cs` | 607 |
| `null表示作用在质心` | `ConstantForce` | `Vector3? LocalPoint;  // null表示作用在质心` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 621 |
| `operator` | `AABB` | `static bool operator ==(AABB a, AABB b)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 103 |
| `operator` | `AABB` | `static bool operator !=(AABB a, AABB b)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 104 |
| `operator` | `BodyHandle` | `static bool operator ==(BodyHandle a, BodyHandle b)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 104 |
| `operator` | `BodyHandle` | `static bool operator !=(BodyHandle a, BodyHandle b)` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 105 |
| `operator` | `PhysicsMaterial` | `static bool operator ==(PhysicsMaterial? left, PhysicsMaterial? right)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 365 |
| `operator` | `PhysicsMaterial` | `static bool operator !=(PhysicsMaterial? left, PhysicsMaterial? right)` | `YamaEngine/Physics/PhysicsMaterial.cs` | 368 |
| `operator` | `PhysicsSceneHandle` | `static bool operator ==(PhysicsSceneHandle a, PhysicsSceneHandle b)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 74 |
| `operator` | `PhysicsSceneHandle` | `static bool operator !=(PhysicsSceneHandle a, PhysicsSceneHandle b)` | `YamaEngine/Physics/UnityPhysicsSceneSystem.cs` | 75 |
| `operator` | `PhysicsSystemHandle` | `static bool operator ==(PhysicsSystemHandle a, PhysicsSystemHandle b)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 274 |
| `operator` | `PhysicsSystemHandle` | `static bool operator !=(PhysicsSystemHandle a, PhysicsSystemHandle b)` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 275 |
| `operator` | `ShapeId` | `static bool operator ==(ShapeId a, ShapeId b)` | `YamaEngine/Physics/ShapeDatabase.cs` | 35 |
| `operator` | `ShapeId` | `static bool operator !=(ShapeId a, ShapeId b)` | `YamaEngine/Physics/ShapeDatabase.cs` | 36 |
| `position` | `NativeGroundState` | `float GroundY;                 // Y coordinate of ground at character position` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 179 |
| `ray` | `NativeRaycastResult` | `float Fraction;               // 0..1 along the ray` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 138 |
| `readonly` | `ForceFieldShape` | `readonly (Vector3 min, Vector3 max) GetAABB()` | `YamaEngine/Physics/ForceFieldSystem.cs` | 212 |
| `result` | `SpatialHashGrid` | `void FindNeighbors<T>(T[] particles, int index, List<int> result)` | `YamaEngine/Physics/BroadphaseReal.cs` | 908 |
| `s` | `PhysicsVector2` | `static PhysicsVector2 operator *(PhysicsVector2 v, float s)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 267 |
| `s` | `PhysicsVector2` | `static PhysicsVector2 operator /(PhysicsVector2 v, float s)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 279 |
| `s` | `PhysicsVector3` | `static PhysicsVector3 operator *(PhysicsVector3 v, float s)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 93 |
| `s` | `PhysicsVector3` | `static PhysicsVector3 operator /(PhysicsVector3 v, float s)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 105 |
| `speed` | `NativePhysicsSettings` | `float LinearCastThreshold;    // Use continuous collision detection above this speed` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 99 |
| `static` | `FractureProcessor` | `static (Vector3 min, Vector3 max) MeshBounds(EditableMesh mesh)` | `YamaEngine/Physics/DestructibleSystem.cs` | 456 |
| `static` | `NativeBodyCreationSettings` | `float Mass;                   // 0 for static` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 113 |
| `static` | `PhysicsMaterialEnhanced` | `static (float friction, float restitution) Combine(PhysicsMaterialEnhanced a, PhysicsMaterialEnhanced b)` | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 25 |
| `static` | `PhysicsProfilerExtensions` | `static (T result, double ms) Time<T>(this PhysicsProfiler profiler, string name, Func<T> func)` | `YamaEngine/Physics/PhysicsProfiler.cs` | 755 |
| `static` | `SimplifyStrategy` | `static (Vector3 center, float radius) SimplifyToSphere(Vector3[] vertices)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1924 |
| `static` | `SimplifyStrategy` | `static (Vector3 min, Vector3 max) SimplifyToBox(Vector3[] vertices)` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1946 |
| `static` | `SimplifyStrategy` | `static (Vector3 center, Vector3 axis, float radius, float halfHeight) SimplifyToCapsule(` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1962 |
| `struct` | `SpanRefExtensions` | `static SpanRef<T> AsSpanRef<T>(this List<T> list) where T : struct` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 482 |
| `true` | `DebugText` | `bool WorldSpace;         // true=3D世界空间, false=屏幕空间` | `YamaEngine/Physics/PhysicsDebugger.cs` | 179 |
| `v` | `PhysicsMatrix3x3` | `static PhysicsVector3 operator *(PhysicsMatrix3x3 m, Vector3 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 517 |
| `v` | `PhysicsVector2` | `static PhysicsVector2 operator -(PhysicsVector2 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 263 |
| `v` | `PhysicsVector2` | `static PhysicsVector2 operator *(float s, PhysicsVector2 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 271 |
| `v` | `PhysicsVector3` | `static PhysicsVector3 operator -(PhysicsVector3 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 89 |
| `v` | `PhysicsVector3` | `static PhysicsVector3 operator *(float s, PhysicsVector3 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 97 |
| `v` | `PhysicsVector4` | `static PhysicsVector4 operator *(PhysicsQuaternion q, PhysicsVector4 v)` | `YamaEngine/Physics/CollisionDetectionReal.cs` | 323 |
| `value` | `NativeRaycastResult` | `uint BodyId;                  // Jolt BodyID value` | `YamaEngine/Physics/JoltPhysicsBridge.cs` | 135 |
| `world变换用` | `ChildShape` | `Vector3 LocalPos;      // 子形状局部位置（world变换用）` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1628 |
| `xyz` | `CollisionQueryOutput` | `Vector4[] Contacts;      // xyz=点, w=穿透` | `YamaEngine/Physics/CollisionDispatcher.cs` | 100 |
| `xy两轴` | `EnhancedContactSolverData` | `Vector3 TangentImpulse;    // 切线冲量（xy两轴）` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 78 |
| `一次性发射数量` | `ParticleEmitterConfig` | `float BurstCount;                // 一次性发射数量(0=持续发射)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 154 |
| `三角形索引` | `Fragment` | `int[] Indices;          // 三角形索引` | `YamaEngine/Physics/DestructionSystem.cs` | 37 |
| `上限` | `ConstraintSolver` | `float MaxLimit;       // 上限` | `YamaEngine/Physics/ConstraintSolver.cs` | 83 |
| `不等式约束下限` | `ConstraintSolver` | `float MinLimit;       // 不等式约束下限` | `YamaEngine/Physics/ConstraintSolver.cs` | 82 |
| `世界坐标` | `DebugText` | `Vector3 Position;        // 世界坐标(nullptr表示屏幕坐标)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 173 |
| `世界系接触位置` | `EnhancedContactSolverData` | `Vector3 ContactPoint;      // 世界系接触位置` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 64 |
| `世界系接触点` | `ManifoldPoint` | `Vector3 Point;        // 世界系接触点` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 30 |
| `二次阻力系数` | `FluidProperties` | `float QuadraticDrag;     // 二次阻力系数` | `YamaEngine/Physics/BuoyancySystem.cs` | 48 |
| `产生时的源速度` | `FoamParticle` | `Vector3 SourceVelocity; // 产生时的源速度 (用于方向)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 61 |
| `从A指向B` | `CollisionQueryOutput` | `Vector3 Normal;          // 从A指向B` | `YamaEngine/Physics/CollisionDispatcher.cs` | 97 |
| `从A指向B` | `ManifoldPoint` | `Vector3 Normal;       // 从A指向B` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 31 |
| `从A指向B` | `NarrowphaseContactManifold` | `Vector3 Normal;       // 从A指向B` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 42 |
| `从B指向A` | `ContactDebugData` | `Vector3 Normal;          // 从B指向A` | `YamaEngine/Physics/PhysicsDebugger.cs` | 2233 |
| `从B指向A` | `EnhancedContactSolverData` | `Vector3 Normal;            // 法线（从B指向A）` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 65 |
| `优先级` | `WindZone` | `float Priority;          // 优先级(多个风区叠加时用)` | `YamaEngine/Physics/WindFieldSystem.cs` | 89 |
| `伤害` | `FluidProperties` | `float DamagePerSecond;   // 伤害(岩浆/酸液)` | `YamaEngine/Physics/BuoyancySystem.cs` | 59 |
| `位置修正bias` | `ConstraintSolver` | `float Bias1;          // 位置修正bias` | `YamaEngine/Physics/ConstraintSolver.cs` | 70 |
| `体积保持系数` | `ShapeMatchingPBDConstraint` | `float Beta; // 体积保持系数 (0=刚体, 1=完全可塑)` | `YamaEngine/Physics/PBDSolver.cs` | 255 |
| `侧滑摩擦` | `Wheel` | `float FrictionSlip;          // 侧滑摩擦` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 38 |
| `全局湍流` | `GlobalWindConfig` | `float Turbulence;            // 全局湍流(0~1)` | `YamaEngine/Physics/WindFieldSystem.cs` | 323 |
| `关联的两个体是否互碰` | `ConstraintDesc` | `bool EnableCollisionBetweenBodies;  // 关联的两个体是否互碰` | `YamaEngine/Physics/ConstraintSolver.cs` | 642 |
| `内部时间` | `WaterBody` | `float CurrentTime;       // 内部时间(波浪相位)` | `YamaEngine/Physics/BuoyancySystem.cs` | 219 |
| `内部节点` | `BroadphaseSystem` | `int Left;       // 内部节点` | `YamaEngine/Physics/BroadphaseSystem.cs` | 1065 |
| `内部节点的两个子节点` | `BroadphaseSystem` | `int Left;             // 内部节点的两个子节点` | `YamaEngine/Physics/BroadphaseSystem.cs` | 441 |
| `凸包顶点` | `Fragment` | `Vector3[] Vertices;     // 凸包顶点` | `YamaEngine/Physics/DestructionSystem.cs` | 36 |
| `切线两个轴的有效质量` | `EnhancedContactSolverData` | `Vector3 TangentMass;       // 切线两个轴的有效质量` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 74 |
| `刚度` | `VegetationWindData` | `float Stiffness;     // 刚度(越硬越不动)` | `YamaEngine/Physics/WindFieldSystem.cs` | 942 |
| `刚度k` | `SoftSpring` | `float Stiffness;           // 刚度k` | `YamaEngine/Physics/SoftBodySystem.cs` | 47 |
| `创建时间` | `DebugPrimitive` | `double Timestamp;    // 创建时间(用于超时清理)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 167 |
| `删了又加会换代` | `BodySlot` | `int Generation;           // 用于句柄校验，删了又加会换代` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 127 |
| `刹车轮` | `Wheel` | `bool IsBrakeWheel;           // 刹车轮` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 42 |
| `前轮` | `Wheel` | `bool IsFrontWheel;           // 前轮(转向用)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 40 |
| `剩余生命` | `FoamParticle` | `float Life;           // 剩余生命 (秒)` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 56 |
| `功率` | `ElectromagneticInduction` | `float Power;             // 功率` | `YamaEngine/Physics/MagnetismSystem.cs` | 834 |
| `包围盒半尺寸` | `WaterBody` | `Vector3 HalfExtents;     // 包围盒半尺寸(长方体水体)` | `YamaEngine/Physics/BuoyancySystem.cs` | 216 |
| `压缩阻尼` | `SuspensionDamping` | `float Compression;   // 压缩阻尼` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 63 |
| `原点到平面的有符号距离` | `ConvexHullBuilder` | `float Distance;       // 原点到平面的有符号距离` | `YamaEngine/Physics/CollisionBaker.cs` | 423 |
| `发射锥角` | `ParticleEmitterConfig` | `float ConeAngle = 0.3f;          // 发射锥角(弧度)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 138 |
| `叶子节点` | `BroadphaseSystem` | `int BodyId;     // 叶子节点` | `YamaEngine/Physics/BroadphaseSystem.cs` | 1067 |
| `吃水深度` | `ShipConfig` | `float Draft;             // 吃水深度` | `YamaEngine/Physics/BuoyancySystem.cs` | 1029 |
| `各种约束的额外轴参数` | `ConstraintData` | `Vector3 ExtraAxis;    // 各种约束的额外轴参数` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 176 |
| `各轴有效质量的倒数` | `ConstraintSolver` | `float InvMass1;       // 各轴有效质量的倒数` | `YamaEngine/Physics/ConstraintSolver.cs` | 64 |
| `向上力` | `VortexConfig` | `float UpwardForce;       // 向上力` | `YamaEngine/Physics/WindFieldSystem.cs` | 281 |
| `向心力` | `VortexConfig` | `float InwardForce;       // 向心力` | `YamaEngine/Physics/WindFieldSystem.cs` | 280 |
| `噪声变化速度` | `GlobalWindConfig` | `float WindNoiseSpeed;        // 噪声变化速度` | `YamaEngine/Physics/WindFieldSystem.cs` | 331 |
| `噪声尺度` | `GlobalWindConfig` | `float WindNoiseScale;        // 噪声尺度` | `YamaEngine/Physics/WindFieldSystem.cs` | 330 |
| `回弹阻尼` | `SuspensionDamping` | `float Relaxation;    // 回弹阻尼` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 64 |
| `固定点` | `SpringForce` | `Vector3 Anchor;           // 固定点(世界系)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 515 |
| `在父骨头坐标系下的关节锚点` | `RagdollBone` | `Vector3 LocalAnchorParent;   // 在父骨头坐标系下的关节锚点` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 187 |
| `在自己坐标系下的关节锚点` | `RagdollBone` | `Vector3 LocalAnchorSelf;     // 在自己坐标系下的关节锚点` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 188 |
| `在骨头局部系下的位置` | `RagdollWound` | `Vector3 LocalPosition;   // 在骨头局部系下的位置` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 1987 |
| `基准水面高度` | `WaterBody` | `float BaseWaterLevel;    // 基准水面高度(Y)` | `YamaEngine/Physics/BuoyancySystem.cs` | 217 |
| `基础强度` | `GlobalWindConfig` | `float BaseStrength;          // 基础强度` | `YamaEngine/Physics/WindFieldSystem.cs` | 322 |
| `基础强度` | `WindZone` | `float Strength;          // 基础强度` | `YamaEngine/Physics/WindFieldSystem.cs` | 77 |
| `基础风向` | `GlobalWindConfig` | `Vector3 BaseWind;            // 基础风向` | `YamaEngine/Physics/WindFieldSystem.cs` | 321 |
| `外法线` | `ConvexHullBuilder` | `Vector3 Normal;       // 外法线` | `YamaEngine/Physics/CollisionBaker.cs` | 422 |
| `子形状在ShapeDatabase中的ID` | `ChildShape` | `int ShapeId;           // 子形状在ShapeDatabase中的ID` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1630 |
| `子形状局部旋转` | `ChildShape` | `Quaternion LocalRot;   // 子形状局部旋转` | `YamaEngine/Physics/CollisionDispatcher.cs` | 1629 |
| `子骨头` | `RagdollJoint` | `int BoneBId;     // 子骨头` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 409 |
| `存活时间` | `DebugText` | `float Lifetime;          // 存活时间(秒)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 181 |
| `宽相位用` | `BodySlot` | `Vector3 AABBMin;          // 世界AABB（宽相位用）` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 150 |
| `局部坐标系` | `ShipConfig` | `Vector3 CenterOfMass;    // 局部坐标系` | `YamaEngine/Physics/BuoyancySystem.cs` | 1042 |
| `局部水流` | `WaterBody` | `List<BuoyancyForceField>? LocalCurrents;  // 局部水流` | `YamaEngine/Physics/BuoyancySystem.cs` | 224 |
| `局部系` | `MassProperties` | `Matrix4x4 InertiaTensor;   // 局部系(以质心为原点)` | `YamaEngine/Physics/RigidBodyDynamics.cs` | 431 |
| `局部系下的逆惯性张量` | `BodySlot` | `Matrix4x4 InvInertiaLocal;   // 局部系下的逆惯性张量` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 136 |
| `屏幕坐标` | `DebugText` | `Vector2 ScreenPos;       // 屏幕坐标(像素)` | `YamaEngine/Physics/PhysicsDebugger.cs` | 174 |
| `带电粒子的电荷` | `MagneticBody` | `float Charge;                      // 带电粒子的电荷` | `YamaEngine/Physics/MagnetismSystem.cs` | 200 |
| `平衡用` | `BroadphaseSystem` | `int Height;           // 子树高度，平衡用` | `YamaEngine/Physics/BroadphaseSystem.cs` | 444 |
| `引擎层挂EntityId之类` | `BodySlot` | `object? UserData;         // 用户数据，引擎层挂EntityId之类` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 154 |
| `弹性系数` | `BodySlot` | `float Restitution;        // 弹性系数` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 146 |
| `弹簧刚度` | `Wheel` | `float SuspensionStiffness;   // 弹簧刚度` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 34 |
| `当前刹车扭矩` | `Wheel` | `float BrakeTorque;           // 当前刹车扭矩` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 46 |
| `当前引擎施加的扭矩` | `Wheel` | `float EngineTorque;          // 当前引擎施加的扭矩` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 45 |
| `当前悬挂力` | `Wheel` | `float SuspensionForce;       // 当前悬挂力` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 50 |
| `当前悬挂长度` | `Wheel` | `float SuspensionLength;      // 当前悬挂长度` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 51 |
| `当前旋转角` | `Wheel` | `float RotationAngle;         // 当前旋转角(视觉效果)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 44 |
| `当前浸没深度` | `BuoyantBody` | `float SubmersionDepth;   // 当前浸没深度(0~1)` | `YamaEngine/Physics/BuoyancySystem.cs` | 365 |
| `当前浸没系数` | `BuoyancySamplePoint` | `float Submersion;        // 当前浸没系数` | `YamaEngine/Physics/BuoyancySystem.cs` | 401 |
| `当前磁矩` | `MagneticBody` | `Vector3 CurrentMagneticMoment;     // 当前磁矩(永磁+感应)` | `YamaEngine/Physics/MagnetismSystem.cs` | 202 |
| `当前转向角` | `Wheel` | `float SteerAngle;            // 当前转向角(弧度)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 43 |
| `当前轮子前向` | `Wheel` | `Vector3 WheelForwardDir;     // 当前轮子前向(世界系)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 53 |
| `当前轮子右向` | `Wheel` | `Vector3 WheelRightDir;       // 当前轮子右向(世界系)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 54 |
| `总生命` | `FoamParticle` | `float MaxLife;        // 总生命` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 57 |
| `悬挂最大拉伸` | `Wheel` | `float MaxSuspensionLength;   // 悬挂最大拉伸` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 36 |
| `悬挂静止长度` | `Wheel` | `float SuspensionRestLength;  // 悬挂静止长度` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 33 |
| `感应电动势` | `ElectromagneticInduction` | `float InducedEMF;        // 感应电动势` | `YamaEngine/Physics/MagnetismSystem.cs` | 832 |
| `感应电流方向` | `ElectromagneticInduction` | `Vector3 InducedCurrent;  // 感应电流方向` | `YamaEngine/Physics/MagnetismSystem.cs` | 833 |
| `所在水体密度` | `FoamParticle` | `float Density;        // 所在水体密度` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 60 |
| `持续低速的时间` | `BodySlot` | `float SleepTimer;         // 持续低速的时间` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 140 |
| `指向ShapeDatabase` | `BodySlot` | `int ShapeId;              // 形状ID，指向ShapeDatabase` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 143 |
| `振幅` | `Wave` | `float Amplitude;     // 振幅` | `YamaEngine/Physics/BuoyancySystem.cs` | 1242 |
| `接触法线` | `Wheel` | `Vector3 ContactNormal;       // 接触法线` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 49 |
| `接触点` | `Wheel` | `Vector3 ContactPoint;        // 接触点(世界系)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 48 |
| `摩擦系数` | `BodySlot` | `float Friction;           // 摩擦系数` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 147 |
| `断裂标记` | `RopeSegment` | `bool Broken;         // 断裂标记` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 45 |
| `方向` | `Wave` | `Vector2 Direction;   // 方向` | `YamaEngine/Physics/BuoyancySystem.cs` | 1244 |
| `旋风高度` | `VortexConfig` | `float Height;            // 旋风高度` | `YamaEngine/Physics/WindFieldSystem.cs` | 278 |
| `无限大水体` | `WaterBody` | `bool IsInfinite;         // 无限大水体(海洋)` | `YamaEngine/Physics/BuoyancySystem.cs` | 218 |
| `是否做深度测试` | `DebugPrimitive` | `bool DepthTest;      // 是否做深度测试` | `YamaEngine/Physics/PhysicsDebugger.cs` | 165 |
| `是否允许自动休眠` | `BodySlot` | `bool AutoSleep;           // 是否允许自动休眠` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 149 |
| `是否参与模拟` | `BodySlot` | `bool Active;              // 是否参与模拟` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 125 |
| `是否对风敏感` | `WindAffectedBody` | `bool IsWindSensitive;    // 是否对风敏感(轻物体)` | `YamaEngine/Physics/WindFieldSystem.cs` | 303 |
| `是否接触地面` | `Wheel` | `bool IsInContact;            // 是否接触地面` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 47 |
| `最大允许长度` | `RopeSegment` | `float MaxLength;     // 最大允许长度(防过度拉伸)` | `YamaEngine/Physics/RopeSimulationSystem.cs` | 44 |
| `最大发射数` | `ParticleEmitterConfig` | `int MaxEmit = -1;                // 最大发射数(-1无限)` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 152 |
| `最大弯曲角度` | `VegetationWindData` | `float MaxBend;       // 最大弯曲角度` | `YamaEngine/Physics/WindFieldSystem.cs` | 944 |
| `最大扭矩` | `Engine` | `float MaxTorque = 500f;      // 最大扭矩(N·m)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 70 |
| `最大穿透` | `NarrowphaseContactManifold` | `float Penetration;    // 最大穿透` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 43 |
| `最大转向角` | `VehiclePhysicsSystem` | `float MaxSteerAngle = 0.5f;       // 最大转向角(弧度，约30度)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 153 |
| `期望浮在水面下的比例` | `BuoyantBody` | `float FloatLevel;        // 期望浮在水面下的比例(0~1)` | `YamaEngine/Physics/BuoyancySystem.cs` | 378 |
| `正值表示穿透` | `ManifoldPoint` | `float Penetration;    // 正值表示穿透` | `YamaEngine/Physics/NarrowphaseSystem.cs` | 32 |
| `每帧更新` | `BodySlot` | `Matrix4x4 InvInertiaWorld;   // 世界系下的逆惯性张量（每帧更新）` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 137 |
| `水体中心` | `WaterBody` | `Vector3 Center;          // 水体中心` | `YamaEngine/Physics/BuoyancySystem.cs` | 215 |
| `水线相对船底的高度` | `ShipConfig` | `float WaterlineOffset;   // 水线相对船底的高度` | `YamaEngine/Physics/BuoyancySystem.cs` | 1043 |
| `水阻力倍率` | `BuoyantBody` | `float WaterDragMultiplier;   // 水阻力倍率` | `YamaEngine/Physics/BuoyancySystem.cs` | 376 |
| `永磁体的磁矩` | `MagneticBody` | `Vector3 PermanentMagneticMoment;   // 永磁体的磁矩` | `YamaEngine/Physics/MagnetismSystem.cs` | 199 |
| `沿侧向的速度` | `Wheel` | `float SideSpeed;             // 沿侧向的速度(侧滑)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 56 |
| `沿前向的速度` | `Wheel` | `float ForwardSpeed;          // 沿前向的速度` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 55 |
| `法线方向有效质量` | `EnhancedContactSolverData` | `float NormalMass;          // 法线方向有效质量` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 73 |
| `波浪传播速度` | `FluidProperties` | `float WaveSpeed;         // 波浪传播速度` | `YamaEngine/Physics/BuoyancySystem.cs` | 56 |
| `波浪频率` | `FluidProperties` | `float WaveFrequency;     // 波浪频率` | `YamaEngine/Physics/BuoyancySystem.cs` | 55 |
| `波浪高度` | `FluidProperties` | `float WaveHeight;        // 波浪高度` | `YamaEngine/Physics/BuoyancySystem.cs` | 54 |
| `波长` | `Wave` | `float Wavelength;    // 波长` | `YamaEngine/Physics/BuoyancySystem.cs` | 1243 |
| `流体深度` | `FluidProperties` | `float Depth;             // 流体深度(无限=负值)` | `YamaEngine/Physics/BuoyancySystem.cs` | 58 |
| `流向` | `FluidProperties` | `Vector3 FlowDirection;   // 流向` | `YamaEngine/Physics/BuoyancySystem.cs` | 53 |
| `流速` | `FluidProperties` | `float FlowVelocity;      // 流速(简化:单方向)` | `YamaEngine/Physics/BuoyancySystem.cs` | 52 |
| `浮心` | `BuoyantBody` | `Vector3 CenterOfBuoyancy;// 浮心(物体局部系，浸没部分的形心)` | `YamaEngine/Physics/BuoyancySystem.cs` | 364 |
| `湍流强度` | `WindZone` | `float Turbulence = 0.2f; // 湍流强度(0~1)` | `YamaEngine/Physics/WindFieldSystem.cs` | 83 |
| `滚动摩擦` | `Wheel` | `float RollFriction;          // 滚动摩擦` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 39 |
| `滚动摩擦冲量` | `EnhancedContactSolverData` | `float RollingImpulse;      // 滚动摩擦冲量` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 79 |
| `点大小` | `DebugPrimitive` | `float Size;          // 线宽/点大小` | `YamaEngine/Physics/PhysicsDebugger.cs` | 163 |
| `父骨头` | `RagdollJoint` | `int BoneAId;     // 父骨头` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 408 |
| `物体局部系位置` | `BuoyancySamplePoint` | `Vector3 LocalPosition;   // 物体局部系位置` | `YamaEngine/Physics/BuoyancySystem.cs` | 399 |
| `物体总体积` | `BuoyantBody` | `float Volume;            // 物体总体积` | `YamaEngine/Physics/BuoyancySystem.cs` | 362 |
| `球形半径` | `WindZone` | `float Radius;            // 球形半径` | `YamaEngine/Physics/WindFieldSystem.cs` | 78 |
| `用AABB算迎风面` | `WindAffectedBody` | `bool UseAABBProjection;  // 用AABB算迎风面` | `YamaEngine/Physics/WindFieldSystem.cs` | 294 |
| `用于回滚` | `CharacterStateSnapshotNetwork` | `int SequenceNumber;  // 帧序号，用于回滚` | `YamaEngine/Physics/CharacterControllerSystem.cs` | 2315 |
| `用于碰撞` | `SoftParticle` | `float Radius;              // 用于碰撞` | `YamaEngine/Physics/SoftBodySystem.cs` | 36 |
| `电流` | `MagneticSource` | `float Current;           // 电流(对Electromagnet)` | `YamaEngine/Physics/MagnetismSystem.cs` | 70 |
| `盒半尺寸` | `RigidColliderProxy` | `Vector3 HalfExtents;     // 盒半尺寸 (Sphere时X=半径)` | `YamaEngine/Physics/SoftBodyPhysicsSystem.cs` | 77 |
| `盒形尺寸` | `WindZone` | `Vector3 BoxSize;         // 盒形尺寸` | `YamaEngine/Physics/WindFieldSystem.cs` | 79 |
| `相位偏移` | `VegetationWindData` | `float PhaseOffset;   // 相位偏移(让每棵树不同步)` | `YamaEngine/Physics/WindFieldSystem.cs` | 943 |
| `相对父骨头的位置` | `RagdollBone` | `Vector3 LocalPosition;       // 相对父骨头的位置(骨骼空间)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 170 |
| `相对父骨头的旋转` | `RagdollBone` | `Quaternion LocalRotation;    // 相对父骨头的旋转` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 171 |
| `相对质心的静止位置` | `ShapeMatchingPBDConstraint` | `Vector3[] RestPositions;  // 相对质心的静止位置` | `YamaEngine/Physics/PBDSolver.cs` | 252 |
| `碰撞层` | `BodySlot` | `int CollisionLayer;       // 碰撞层` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 144 |
| `碰撞掩码` | `BodySlot` | `int CollisionMask;        // 碰撞掩码` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 145 |
| `磁偶极矩` | `MagneticSource` | `Vector3 DipoleMoment;    // 磁偶极矩(对Dipole类型)` | `YamaEngine/Physics/MagnetismSystem.cs` | 64 |
| `磁化强度` | `MagneticBody` | `float MagnetizationStrength;       // 磁化强度(被磁化后的磁矩)` | `YamaEngine/Physics/MagnetismSystem.cs` | 201 |
| `磁化率` | `MagneticBody` | `float MagneticSusceptibility;  // 磁化率(铁磁>1000, 顺磁~0.001, 抗磁~-0.001)` | `YamaEngine/Physics/MagnetismSystem.cs` | 197 |
| `磁场强度` | `MagneticSource` | `float Strength;          // 磁场强度(A/m或自定义单位)` | `YamaEngine/Physics/MagnetismSystem.cs` | 62 |
| `稳心高度` | `ShipConfig` | `float MetacenterHeight;  // 稳心高度(越大越稳)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1030 |
| `穿透深度` | `EnhancedContactSolverData` | `float Penetration;         // 穿透深度` | `YamaEngine/Physics/ContactSolverEnhanced.cs` | 66 |
| `粒子半径` | `FoamParticle` | `float Size;           // 粒子半径` | `YamaEngine/Physics/EnhancedFluidSystem.cs` | 58 |
| `粘度` | `FluidProperties` | `float Viscosity;         // 粘度(影响阻力)` | `YamaEngine/Physics/BuoyancySystem.cs` | 50 |
| `累积冲量` | `ConstraintSolver` | `float Lambda1;        // 累积冲量` | `YamaEngine/Physics/ConstraintSolver.cs` | 76 |
| `约束轴` | `ConstraintDesc` | `Vector3 Axis;        // 约束轴(局部系)` | `YamaEngine/Physics/ConstraintSolver.cs` | 637 |
| `约束轴1` | `ConstraintSolver` | `Vector3 Axis1;        // 约束轴1` | `YamaEngine/Physics/ConstraintSolver.cs` | 58 |
| `约束轴2` | `ConstraintSolver` | `Vector3 Axis2;        // 约束轴2` | `YamaEngine/Physics/ConstraintSolver.cs` | 59 |
| `约束轴3` | `ConstraintSolver` | `Vector3 Axis3;        // 约束轴3` | `YamaEngine/Physics/ConstraintSolver.cs` | 60 |
| `线圈匝数` | `MagneticSource` | `int CoilCount;           // 线圈匝数` | `YamaEngine/Physics/MagnetismSystem.cs` | 71 |
| `线性阻力系数` | `FluidProperties` | `float LinearDrag;        // 线性阻力系数` | `YamaEngine/Physics/BuoyancySystem.cs` | 47 |
| `绕X轴摆动角度限制` | `RagdollJoint` | `float Swing1Limit = MathF.PI * 0.5f;   // 绕X轴摆动角度限制(弧度)` | `YamaEngine/Physics/RagdollPhysicsSystem.cs` | 420 |
| `继承发射器速度` | `ParticleEmitterConfig` | `Vector3 InheritVelocity;          // 继承发射器速度` | `YamaEngine/Physics/ParticlePhysicsSystem.cs` | 155 |
| `脉冲剩余时间` | `WindZone` | `float PulseTimer;        // 脉冲剩余时间` | `YamaEngine/Physics/WindFieldSystem.cs` | 86 |
| `脉冲强度` | `WindZone` | `float PulseStrength;     // 脉冲强度` | `YamaEngine/Physics/WindFieldSystem.cs` | 87 |
| `脉冲持续时间` | `WindZone` | `float PulseDuration;     // 脉冲持续时间` | `YamaEngine/Physics/WindFieldSystem.cs` | 85 |
| `自定义浮力倍率` | `BuoyantBody` | `float CustomBuoyancyFactor;  // 自定义浮力倍率(船>1, 重物<1)` | `YamaEngine/Physics/BuoyancySystem.cs` | 375 |
| `船体Y方向阻力` | `ShipConfig` | `float HullDragY = 0.8f;  // 船体Y方向阻力(上下)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1033 |
| `节点的AABB` | `BroadphaseSystem` | `AABB Box;             // 节点的AABB(可能是叶子=物体AABB，或内部=子树并集)` | `YamaEngine/Physics/BroadphaseSystem.cs` | 439 |
| `表面张力` | `FluidProperties` | `float SurfaceTension;    // 表面张力(简化)` | `YamaEngine/Physics/BuoyancySystem.cs` | 51 |
| `衰减幂` | `MagneticSource` | `float FalloffPower = 2f;  // 衰减幂(2=平方反比)` | `YamaEngine/Physics/MagnetismSystem.cs` | 66 |
| `角度约束轴` | `ConstraintSolver` | `Vector3 Axis4;        // 角度约束轴(铰链用)` | `YamaEngine/Physics/ConstraintSolver.cs` | 61 |
| `角阻力系数` | `FluidProperties` | `float AngularDrag;       // 角阻力系数` | `YamaEngine/Physics/BuoyancySystem.cs` | 49 |
| `触发器不产生碰撞响应` | `BodySlot` | `bool IsTrigger;           // 触发器不产生碰撞响应` | `YamaEngine/Physics/PhysicsWorldV2.cs` | 148 |
| `该采样点代表的体积` | `BuoyancySamplePoint` | `float Volume;            // 该采样点代表的体积` | `YamaEngine/Physics/BuoyancySystem.cs` | 400 |
| `负数` | `CollisionQueryOutput` | `float Distance;          // 负数=穿透` | `YamaEngine/Physics/CollisionDispatcher.cs` | 98 |
| `质心` | `BuoyantBody` | `Vector3 CenterOfMass;    // 质心(物体局部系)` | `YamaEngine/Physics/BuoyancySystem.cs` | 363 |
| `质心降低偏移` | `VehiclePhysicsSystem` | `float CenterOfMassOffset = 0f;    // 质心降低偏移(防翻车)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 157 |
| `车辆局部系下的位置` | `Wheel` | `Vector3 LocalPosition;       // 车辆局部系下的位置` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 31 |
| `轮子自转角速度` | `Wheel` | `float AngularVelocity;       // 轮子自转角速度` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 57 |
| `软约束系数` | `ConstraintSolver` | `float Softness;       // 软约束系数` | `YamaEngine/Physics/ConstraintSolver.cs` | 85 |
| `迎风面积` | `WindAffectedBody` | `float FrontalArea;       // 迎风面积` | `YamaEngine/Physics/WindFieldSystem.cs` | 292 |
| `速度` | `Wave` | `float Speed;         // 速度` | `YamaEngine/Physics/BuoyancySystem.cs` | 1245 |
| `重要物体永远High` | `BodyLODInfo` | `bool IsImportant;  // 玩家、重要物体永远High` | `YamaEngine/Physics/PhysicsOptimizationSystem.cs` | 1011 |
| `钉住不动` | `SoftParticle` | `bool Pinned;               // 钉住不动` | `YamaEngine/Physics/SoftBodySystem.cs` | 37 |
| `锥角` | `WindZone` | `float FanAngle = 0.5f;   // 锥角(弧度)` | `YamaEngine/Physics/WindFieldSystem.cs` | 80 |
| `阵风强度` | `GlobalWindConfig` | `float GustStrength;          // 阵风强度` | `YamaEngine/Physics/WindFieldSystem.cs` | 325 |
| `阵风持续时间` | `GlobalWindConfig` | `float GustDuration;          // 阵风持续时间` | `YamaEngine/Physics/WindFieldSystem.cs` | 326 |
| `阵风频率` | `GlobalWindConfig` | `float GustFrequency;         // 阵风频率` | `YamaEngine/Physics/WindFieldSystem.cs` | 324 |
| `阻尼` | `ConstraintSolver` | `float Damping;        // 阻尼` | `YamaEngine/Physics/ConstraintSolver.cs` | 86 |
| `阻尼c` | `SoftSpring` | `float Damping;             // 阻尼c` | `YamaEngine/Physics/SoftBodySystem.cs` | 48 |
| `阻尼系数` | `Wheel` | `SuspensionDamping SuspensionDamping;           // 阻尼系数` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 35 |
| `陡度` | `Wave` | `float Steepness;     // 陡度(0~1)` | `YamaEngine/Physics/BuoyancySystem.cs` | 1246 |
| `面外侧可见的点` | `ConvexHullBuilder` | `List<int> VisiblePoints; // 面外侧可见的点` | `YamaEngine/Physics/CollisionBaker.cs` | 424 |
| `顶点索引` | `ConvexHullBuilder` | `int A, B, C;          // 顶点索引 (逆时针方向, 从外侧看)` | `YamaEngine/Physics/CollisionBaker.cs` | 421 |
| `风力倍率` | `WindAffectedBody` | `float WindMultiplier;    // 风力倍率(轻物体>1, 重物体<1)` | `YamaEngine/Physics/WindFieldSystem.cs` | 293 |
| `风阻系数` | `WindAffectedBody` | `float DragCoefficient;   // 风阻系数` | `YamaEngine/Physics/WindFieldSystem.cs` | 291 |
| `驱动轮` | `Wheel` | `bool IsDrivenWheel;          // 驱动轮(引擎扭矩传到这)` | `YamaEngine/Physics/VehiclePhysicsSystem.cs` | 41 |
| `高度衰减` | `GlobalWindConfig` | `float HeightFalloff;         // 高度衰减(越高风越大，地面风小)` | `YamaEngine/Physics/WindFieldSystem.cs` | 327 |
