# 签名倒排索引 · `YamaEngine.Reality`

> 688 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 688 |
| 不同成员名 | 508 |
| 涉及类型 | 74 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `1` | `YrDynNode` | `int Body;      // 叶：刚体索引；内部节点：-1` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 28 |
| `A` | `YrJoint` | `int A` | `YamaEngine/Reality/YrJoint.cs` | 16 |
| `A22` | `YrMat3Full` | `readonly float A00, A01, A02, A10, A11, A12, A20, A21, A22` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 25 |
| `AcceleratedSteps` | `YrSecantResult` | `readonly int AcceleratedSteps` | `YamaEngine/Reality/YrSecantCa.cs` | 45 |
| `Accumulate` | `FractureModel` | `void Accumulate(int i, float stress, float ultimateTensile, float cycles)` | `YamaEngine/Reality/FractureModel.cs` | 38 |
| `Accumulator` | `YrFixedClock` | `double Accumulator` | `YamaEngine/Reality/YrFixedClock.cs` | 27 |
| `ActivationEnergy` | `YrReactionStep` | `float ActivationEnergy` | `YamaEngine/Reality/YrReactionNet.cs` | 22 |
| `Advance` | `YrFixedClock` | `int Advance(double realDt)` | `YamaEngine/Reality/YrFixedClock.cs` | 37 |
| `Advance` | `YrToiAdvance` | `void Advance(RigidBody3D[] bodies, YrObb[] obbs, RVec3[] halfExtents,` | `YamaEngine/Reality/YrToiAdvance.cs` | 64 |
| `AdvanceTo` | `YrAmState` | `static void AdvanceTo(ref YrAmState st, RVec3 L,` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 62 |
| `AdvectScalar` | `ThermoFluidCoupler` | `static float[] AdvectScalar(float[] field, float[] vx, float[] vy, float[] vz,` | `YamaEngine/Reality/ThermoFluidCoupler.cs` | 38 |
| `AnchorError` | `YrJointSolver` | `float AnchorError(in YrJoint j)` | `YamaEngine/Reality/YrJoint.cs` | 73 |
| `AngularInflation` | `YrSweptObb` | `static float AngularInflation(float omegaMagnitude, float boundingRadius, float dt)` | `YamaEngine/Reality/YrSweptObb.cs` | 92 |
| `AngularVelocityWorld` | `RigidBody3D` | `RVec3 AngularVelocityWorld()` | `YamaEngine/Reality/RigidBody3D.cs` | 106 |
| `ApplyAngularImpulse` | `RigidBody3D` | `void ApplyAngularImpulse(RVec3 impulse)` | `YamaEngine/Reality/RigidBody3D.cs` | 103 |
| `ApplyBoundaryVelocity` | `YrFluidRigid` | `static int ApplyBoundaryVelocity(float[] px, float[] py, float[] pz,` | `YamaEngine/Reality/YrFluidRigid.cs` | 40 |
| `ApplyBuoyancy` | `ThermoFluidCoupler` | `static void ApplyBuoyancy(float[] temperatures, float[] vy,` | `YamaEngine/Reality/ThermoFluidCoupler.cs` | 22 |
| `ApplyFluidForceToBody` | `YrFluidRigid` | `static void ApplyFluidForceToBody(RigidBody3D body, RVec3 worldPoint,` | `YamaEngine/Reality/YrFluidRigid.cs` | 65 |
| `ApplyForce` | `RigidBody3D` | `void ApplyForce(RVec3 force, RVec3 worldPoint)` | `YamaEngine/Reality/RigidBody3D.cs` | 92 |
| `ApplyImpulse` | `ContactFriction` | `static RVec3 ApplyImpulse(RVec3 relativeVelocity, RVec3 normal,` | `YamaEngine/Reality/ContactFriction.cs` | 42 |
| `ApplyImpulsePair` | `YrContactSolver` | `void ApplyImpulsePair(in YrContact c, RVec3 jOnB)` | `YamaEngine/Reality/YrContactSolver.cs` | 189 |
| `ApplyLinearImpulse` | `RigidBody3D` | `void ApplyLinearImpulse(RVec3 impulse)` | `YamaEngine/Reality/RigidBody3D.cs` | 102 |
| `ApplyPreconditioner` | `YrBlockLinearSolvers` | `static float[] ApplyPreconditioner(float[] lowers, int m, float[] r)` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 176 |
| `ApplyTorque` | `RigidBody3D` | `void ApplyTorque(RVec3 torque)` | `YamaEngine/Reality/RigidBody3D.cs` | 101 |
| `ApplyWorldInvInertia` | `YrContactEffectiveMass` | `static RVec3 ApplyWorldInvInertia(RQuat q, RVec3 invI, RVec3 v)` | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 53 |
| `ArtificialPressureK` | `PbfFluid` | `float ArtificialPressureK` | `YamaEngine/Reality/PbfFluid.cs` | 27 |
| `At` | `YrMat3Full` | `float At(int i, int j)` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 31 |
| `At` | `YrMat3Sym` | `float At(int i, int j)` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 12 |
| `AttachIslands` | `RealityPhysicsWorld` | `void AttachIslands(int particleCount, (int A, int B)[] edges)` | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 89 |
| `AxisAligned` | `YrObb` | `static YrObb AxisAligned(RVec3 center, RVec3 halfExtents)` | `YamaEngine/Reality/YrConvex.cs` | 12 |
| `B` | `DistanceConstraint` | `int A, B` | `YamaEngine/Reality/XpbdSolver.cs` | 22 |
| `B` | `EquationOfState` | `float B` | `YamaEngine/Reality/EquationOfState.cs` | 14 |
| `B` | `YrJoint` | `int B` | `YamaEngine/Reality/YrJoint.cs` | 17 |
| `Basis` | `YrContactMassMatrix3x3` | `static void Basis(RVec3 normal, out RVec3 n, out RVec3 t1, out RVec3 t2)` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 61 |
| `BlockLinearFallbackCount` | `YrContactSolver` | `int BlockLinearFallbackCount` | `YamaEngine/Reality/YrContactSolver.cs` | 101 |
| `BlockLinearFallbackCount` | `YrPhysicsPipeline` | `int BlockLinearFallbackCount` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 136 |
| `Bodies` | `YrContactSolver` | `RigidBody3D[] Bodies` | `YamaEngine/Reality/YrContactSolver.cs` | 141 |
| `Bodies` | `YrPhysicsPipeline` | `RigidBody3D[] Bodies` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 58 |
| `BodyA` | `YrContact` | `int BodyA` | `YamaEngine/Reality/YrContactSolver.cs` | 7 |
| `BodyB` | `YrContact` | `int BodyB` | `YamaEngine/Reality/YrContactSolver.cs` | 8 |
| `BoundaryWork` | `ConservationLedger` | `void BoundaryWork(double energy, RVec3 momentum)` | `YamaEngine/Reality/ConservationLedger.cs` | 52 |
| `BoundingRadius` | `YrNarrowPhase` | `static float BoundingRadius(in YrObb o)` | `YamaEngine/Reality/YrNarrowPhase.cs` | 86 |
| `Box` | `YrDynNode` | `YrAabb Box` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 24 |
| `Box` | `YrSweptBroadphase` | `YrAabb Box` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 23 |
| `BoxInertia` | `RigidBody3D` | `static RVec3 BoxInertia(float mass, float sx, float sy, float sz)` | `YamaEngine/Reality/RigidBody3D.cs` | 74 |
| `Boxes` | `YrSweptBroadphase` | `YrAabb[] Boxes` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 38 |
| `BroadPhasePairs` | `YrFrameStats` | `readonly int BroadPhasePairs` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 8 |
| `BrokenCount` | `YrScenarioFrame` | `readonly int BrokenCount` | `YamaEngine/Reality/YrCombustionScenario.cs` | 10 |
| `Build` | `RefFace` | `static RVec3[] Build(in YrObb a, in YrObb b, in YrSatHit hit)` | `YamaEngine/Reality/YrFaceClipping.cs` | 220 |
| `Build` | `SpatialHashGrid` | `void Build(float[] px, float[] py, float[] pz, int n, float h)` | `YamaEngine/Reality/SpatialHashGrid.cs` | 28 |
| `Build` | `YrContactManifold` | `static RVec3[] Build(in YrObb a, in YrObb b, in YrSatHit hit)` | `YamaEngine/Reality/YrContactManifold.cs` | 29 |
| `Build` | `YrIslandSolver` | `void Build(int n, (int A, int B)[] edges)` | `YamaEngine/Reality/YrIsland.cs` | 38 |
| `Build` | `YrNarrowPhase` | `YrContact[] Build((int, int)[] pairs, YrObb[] obbs,` | `YamaEngine/Reality/YrNarrowPhase.cs` | 107 |
| `Build` | `YrSweptBroadphase` | `void Build(YrAabb[] boxes)` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 95 |
| `BuildBlockPreconditioner` | `YrBlockLinearSolvers` | `static bool BuildBlockPreconditioner(float[] a, int n, int m,` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 158 |
| `BuildDampedSystem` | `YrBlockLinearSolvers` | `static float[] BuildDampedSystem(float[] k, int n, float damping)` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 67 |
| `BuildGlobalK` | `YrContactBlockMatrix` | `static float[] BuildGlobalK(YrContact[] contacts, int[] idx, int m,` | `YamaEngine/Reality/YrContactBlockMatrix.cs` | 82 |
| `BuildK` | `YrContactMassMatrix3x3` | `static YrMat3Sym BuildK(in YrContactMass m, RVec3 point)` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 65 |
| `BuildK` | `YrContactMassMatrix3x3` | `static YrMat3Sym BuildK(in YrContactMass m, RVec3 point, RVec3 normal)` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 68 |
| `BuildK` | `YrContactMassMatrix3x3` | `static YrMat3Sym BuildK(in YrContactMass m, RVec3 point,` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 80 |
| `BuildMultiFace` | `RefFace` | `static YrClippedPoint[] BuildMultiFace(in YrObb a, in YrObb b,` | `YamaEngine/Reality/YrFaceClipping.cs` | 255 |
| `BuildMultiFaceReduced` | `RefFace` | `static YrClippedPoint[] BuildMultiFaceReduced(in YrObb a, in YrObb b,` | `YamaEngine/Reality/YrFaceClipping.cs` | 369 |
| `BuildSweptBoxes` | `YrSweptBroadphase` | `static YrAabb[] BuildSweptBoxes(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 81 |
| `BuildTagged` | `RefFace` | `static YrClippedPoint[] BuildTagged(in YrObb a, in YrObb b, in YrSatHit hit)` | `YamaEngine/Reality/YrFaceClipping.cs` | 171 |
| `BuoyancyAcceleration` | `ThermoFluidCoupler` | `static RVec3 BuoyancyAcceleration(float temperature, float referenceTemperature,` | `YamaEngine/Reality/ThermoFluidCoupler.cs` | 16 |
| `BurnedFuel` | `YrCombustionScenario` | `float BurnedFuel` | `YamaEngine/Reality/YrCombustionScenario.cs` | 92 |
| `BurnedFuel` | `YrScenarioFrame` | `readonly float BurnedFuel` | `YamaEngine/Reality/YrCombustionScenario.cs` | 9 |
| `CacheWarm` | `YrNarrowPhase` | `void CacheWarm(YrContact[] contacts)` | `YamaEngine/Reality/YrNarrowPhase.cs` | 275 |
| `CapMultiplier` | `YrSecantCa` | `const float CapMultiplier = 4f` | `YamaEngine/Reality/YrSecantCa.cs` | 34 |
| `CellSize` | `SpatialHashGrid` | `float CellSize` | `YamaEngine/Reality/SpatialHashGrid.cs` | 19 |
| `Center` | `RefFace` | `readonly RVec3 Center` | `YamaEngine/Reality/YrFaceClipping.cs` | 59 |
| `Center` | `YrObb` | `readonly RVec3 Center` | `YamaEngine/Reality/YrConvex.cs` | 7 |
| `CenterB` | `YrContactMass` | `readonly RVec3 CenterA, CenterB` | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 13 |
| `Checksum` | `Frame` | `static ulong Checksum(float[] state, long tick)` | `YamaEngine/Reality/YrRollback.cs` | 27 |
| `Child1` | `YrDynNode` | `int Child1` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 26 |
| `Child2` | `YrDynNode` | `int Child2` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 27 |
| `Cholesky` | `YrContactBlockMatrix` | `static bool Cholesky(float[] a, int n, float damping, out float[] lower)` | `YamaEngine/Reality/YrContactBlockMatrix.cs` | 36 |
| `Cholesky` | `YrContactMassMatrix3x3` | `static bool Cholesky(in YrMat3Sym k, out YrMat3Full lower)` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 103 |
| `Cholesky3` | `YrBlockLinearSolvers` | `static bool Cholesky3(float[] blk, out float[] lower)` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 113 |
| `Clamp` | `RealityKernels` | `static float Clamp(float v, float lo, float hi)` | `YamaEngine/Reality/RealityMath.cs` | 59 |
| `Clamp01` | `RealityKernels` | `static float Clamp01(float v)` | `YamaEngine/Reality/RealityMath.cs` | 60 |
| `ClearWarmCache` | `YrNarrowPhase` | `void ClearWarmCache()` | `YamaEngine/Reality/YrNarrowPhase.cs` | 78 |
| `Clock` | `RealityPhysicsWorld` | `YrFixedClock Clock` | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 31 |
| `Clock` | `YrPhysicsPipeline` | `YrFixedClock Clock` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 60 |
| `ClosedResidual` | `ConservationLedger` | `double ClosedResidual()` | `YamaEngine/Reality/ConservationLedger.cs` | 86 |
| `CohesionFactor` | `EquationOfState` | `static float CohesionFactor(float r, float h, float sigma)` | `YamaEngine/Reality/EquationOfState.cs` | 43 |
| `CohesionForce` | `EquationOfState` | `static RVec3 CohesionForce(RVec3 fromI, RVec3 toJ, float h, float sigma, float mass)` | `YamaEngine/Reality/EquationOfState.cs` | 52 |
| `Compliance` | `DistanceConstraint` | `float Compliance` | `YamaEngine/Reality/XpbdSolver.cs` | 24 |
| `Compliance` | `YrVolumeConstraint` | `float Compliance` | `YamaEngine/Reality/YrVolumeConstraint.cs` | 20 |
| `ComputeToi` | `YrAmIntegrator` | `static YrAmCaResult ComputeToi(in YrObb a, RVec3 va, RVec3 La, RVec3 invIa,` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 151 |
| `ComputeToi` | `YrCaResult` | `static YrCaResult ComputeToi(in YrObb a, RVec3 va, RVec3 wa,` | `YamaEngine/Reality/YrConservativeAdvancement.cs` | 80 |
| `ComputeToi` | `YrFullCaResult` | `static YrFullCaResult ComputeToi(in YrObb a, RVec3 va, RVec3 wa,` | `YamaEngine/Reality/YrFullRotationalCa.cs` | 97 |
| `ComputeToi` | `YrSecantResult` | `static YrSecantResult ComputeToi(` | `YamaEngine/Reality/YrSecantCa.cs` | 53 |
| `ComputeToi` | `YrSweptObb` | `static float ComputeToi(in YrObb a, RVec3 va,` | `YamaEngine/Reality/YrSweptObb.cs` | 51 |
| `ComputeToiWithAngular` | `YrSweptObb` | `static float ComputeToiWithAngular(in YrObb a, RVec3 va, RVec3 wa,` | `YamaEngine/Reality/YrSweptObb.cs` | 100 |
| `Conc` | `YrDistributedCombustion` | `float Conc(int species, int cell)` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 146 |
| `Conductivity` | `RealityMaterial` | `readonly float Conductivity` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 8 |
| `ConstraintCount` | `DistanceConstraint` | `int ConstraintCount` | `YamaEngine/Reality/XpbdSolver.cs` | 34 |
| `Constraints` | `DistanceConstraint` | `DistanceConstraint[] Constraints` | `YamaEngine/Reality/XpbdSolver.cs` | 40 |
| `ContactJacobianRow` | `YrReducedPoint` | `static float[] ContactJacobianRow(RVec3 p, RVec3 center, RVec3 normal,` | `YamaEngine/Reality/YrContactReduction.cs` | 320 |
| `ContactPoint` | `YrSatHit` | `readonly RVec3 ContactPoint` | `YamaEngine/Reality/YrConvex.cs` | 22 |
| `ContactPoints` | `YrFrameStats` | `readonly int ContactPoints` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 10 |
| `Contacts` | `YrContactSolver` | `YrContact[] Contacts` | `YamaEngine/Reality/YrContactSolver.cs` | 140 |
| `Contacts` | `YrToiStepInfo` | `readonly int Contacts` | `YamaEngine/Reality/YrToiAdvance.cs` | 8 |
| `Contains` | `YrAabb` | `bool Contains(RVec3 p, float tol = 1e-4f)` | `YamaEngine/Reality/YrBroadPhase.cs` | 16 |
| `Converged` | `YrAmCaResult` | `readonly bool Converged` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 35 |
| `Converged` | `YrBlockLinearTrace` | `readonly bool Converged` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 26 |
| `Converged` | `YrCaResult` | `readonly bool Converged` | `YamaEngine/Reality/YrConservativeAdvancement.cs` | 35 |
| `Converged` | `YrFullCaResult` | `readonly bool Converged` | `YamaEngine/Reality/YrFullRotationalCa.cs` | 44 |
| `Converged` | `YrSecantResult` | `readonly bool Converged` | `YamaEngine/Reality/YrSecantCa.cs` | 41 |
| `CorrectPositions` | `YrContactSolver` | `void CorrectPositions(float beta, float slop)` | `YamaEngine/Reality/YrContactSolver.cs` | 511 |
| `CorrectPositions` | `YrJointSolver` | `void CorrectPositions(float beta)` | `YamaEngine/Reality/YrJoint.cs` | 141 |
| `Count` | `FractureModel` | `int Count` | `YamaEngine/Reality/FractureModel.cs` | 26 |
| `Count` | `Frame` | `int Count` | `YamaEngine/Reality/YrRollback.cs` | 24 |
| `Count` | `SpatialHashGrid` | `int Count` | `YamaEngine/Reality/SpatialHashGrid.cs` | 18 |
| `Count` | `ThermoStructuralCoupler` | `int Count` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 55 |
| `Count` | `YrDistributedCombustion` | `int Count` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 139 |
| `Count` | `YrShapeMatch` | `int Count` | `YamaEngine/Reality/YrShapeMatch.cs` | 20 |
| `Count` | `YrSweptBroadphase` | `int Count` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 27 |
| `CoupledContactRow` | `YrContactMassMatrix3x3` | `static float[] CoupledContactRow(in YrContactMass m,` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 220 |
| `CoupledSteps` | `YrCoupledSolveTrace` | `readonly int CoupledSteps` | `YamaEngine/Reality/YrContactSolver.cs` | 38 |
| `CovarianceAccum` | `NativeKernel` | `static void CovarianceAccum(float[] p, float[] q, float[] out9, int n)` | `YamaEngine/Reality/NativeKernel.cs` | 200 |
| `Cross` | `RVec3` | `RVec3 Cross(RVec3 b)` | `YamaEngine/Reality/RealityMath.cs` | 16 |
| `D` | `YrFaceClipping` | `float U, V, D` | `YamaEngine/Reality/YrFaceClipping.cs` | 26 |
| `Default` | `YrSurface` | `static YrSurface Default` | `YamaEngine/Reality/YrNarrowPhase.cs` | 12 |
| `DefaultDamping` | `YrContactBlockMatrix` | `const float DefaultDamping = 1e-3f` | `YamaEngine/Reality/YrContactBlockMatrix.cs` | 30 |
| `DefaultGravity` | `ThermoFluidCoupler` | `static RVec3 DefaultGravity` | `YamaEngine/Reality/ThermoFluidCoupler.cs` | 33 |
| `DefaultMax` | `YrReducedPoint` | `const int DefaultMax = 4` | `YamaEngine/Reality/YrContactReduction.cs` | 26 |
| `DefaultMaxInnerIterations` | `YrBlockLinearSolvers` | `const int DefaultMaxInnerIterations = 60` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 64 |
| `DefaultSolutionTolerance` | `YrBlockLinearSolvers` | `const float DefaultSolutionTolerance = 1e-3f` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 63 |
| `DefaultTolerance` | `YrBlockLinearSolvers` | `const float DefaultTolerance = 1e-5f` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 62 |
| `DeformationGradient` | `YrShapeMatch` | `YrMat3 DeformationGradient(float[] px, float[] py, float[] pz)` | `YamaEngine/Reality/YrShapeMatch.cs` | 61 |
| `Density` | `PbfFluid` | `float[] Density` | `YamaEngine/Reality/PbfFluid.cs` | 29 |
| `Density` | `RealityMaterial` | `readonly float Density` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 16 |
| `DensityPass` | `NativeKernel` | `static void DensityPass(float[] positions, float[] densities, int n,` | `YamaEngine/Reality/NativeKernel.cs` | 69 |
| `DensityPassCsr` | `NativeKernel` | `static void DensityPassCsr(float[] positions, int[] offsets, int[] indices,` | `YamaEngine/Reality/NativeKernel.cs` | 139 |
| `Depth` | `YrContact` | `float Depth` | `YamaEngine/Reality/YrContactSolver.cs` | 11 |
| `Depth` | `YrReducedPoint` | `readonly float Depth` | `YamaEngine/Reality/YrContactReduction.cs` | 21 |
| `Depth` | `YrSatHit` | `readonly float Depth` | `YamaEngine/Reality/YrConvex.cs` | 21 |
| `Determinant` | `YrMat3` | `float Determinant()` | `YamaEngine/Reality/YrMat3.cs` | 41 |
| `Dot` | `RVec3` | `float Dot(RVec3 b)` | `YamaEngine/Reality/RealityMath.cs` | 15 |
| `Dot` | `YrBlockLinearSolvers` | `static float Dot(float[] u, float[] v)` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 102 |
| `DragForce` | `YrFluidRigid` | `static RVec3 DragForce(RVec3 relativeVelocity, float density,` | `YamaEngine/Reality/YrFluidRigid.cs` | 24 |
| `DynamicTree` | `YrPhysicsPipeline` | `YrDynamicAabbTree? DynamicTree` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 218 |
| `EarliestToi` | `YrAmIntegrator` | `static float EarliestToi((int, int)[] pairs, YrObb[] obbs,` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 207 |
| `EarliestToi` | `YrCaResult` | `static float EarliestToi((int, int)[] pairs, YrObb[] obbs,` | `YamaEngine/Reality/YrConservativeAdvancement.cs` | 138 |
| `EarliestToi` | `YrFrameStats` | `readonly float EarliestToi` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 12 |
| `EarliestToi` | `YrFullCaResult` | `static float EarliestToi((int, int)[] pairs, YrObb[] obbs,` | `YamaEngine/Reality/YrFullRotationalCa.cs` | 153 |
| `EarliestToi` | `YrNarrowPhase` | `static float EarliestToi((int, int)[] pairs, YrObb[] obbs,` | `YamaEngine/Reality/YrNarrowPhase.cs` | 89 |
| `EarliestToi` | `YrSecantResult` | `static float EarliestToi((int, int)[] pairs, YrObb[] obbs,` | `YamaEngine/Reality/YrSecantCa.cs` | 156 |
| `EarliestToi` | `YrSweptObb` | `static float EarliestToi((int, int)[] pairs, YrObb[] obbs,` | `YamaEngine/Reality/YrSweptObb.cs` | 149 |
| `EarliestToiAll` | `YrAmIntegrator` | `static float EarliestToiAll(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 189 |
| `EarliestToiAll` | `YrCaResult` | `static float EarliestToiAll(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | `YamaEngine/Reality/YrConservativeAdvancement.cs` | 120 |
| `EarliestToiAll` | `YrFullCaResult` | `static float EarliestToiAll(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | `YamaEngine/Reality/YrFullRotationalCa.cs` | 135 |
| `EarliestToiAll` | `YrSecantResult` | `static float EarliestToiAll(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | `YamaEngine/Reality/YrSecantCa.cs` | 138 |
| `EarliestToiAll` | `YrSweptObb` | `static float EarliestToiAll(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | `YamaEngine/Reality/YrSweptObb.cs` | 169 |
| `EarliestToiAllAngular` | `YrSweptObb` | `static float EarliestToiAllAngular(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | `YamaEngine/Reality/YrSweptObb.cs` | 132 |
| `EffectiveMass` | `YrContactEffectiveMass` | `static float EffectiveMass(in YrContactMass m, RVec3 point, RVec3 dir)` | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 73 |
| `EffectiveMass` | `YrContactSolver` | `float EffectiveMass(in YrContact c, RVec3 dir)` | `YamaEngine/Reality/YrContactSolver.cs` | 179 |
| `EffectiveMassReciprocal` | `YrContactEffectiveMass` | `static float EffectiveMassReciprocal(in YrContactMass m,` | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 60 |
| `EigenTolerance` | `YrContactMassMatrix3x3` | `const float EigenTolerance = 1e-9f` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 59 |
| `ElemC` | `YrDistributedCombustion` | `const int ElemC = 0` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 34 |
| `ElemH` | `YrDistributedCombustion` | `const int ElemH = 1` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 35 |
| `ElemO` | `YrDistributedCombustion` | `const int ElemO = 2` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 36 |
| `ElementCount` | `YrDistributedCombustion` | `const int ElementCount = 3` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 37 |
| `ElementInventory` | `YrDistributedCombustion` | `double ElementInventory(int element)` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 177 |
| `ElementInventory` | `YrReactionNetwork` | `double ElementInventory(int element, float[] conc)` | `YamaEngine/Reality/YrReactionNet.cs` | 124 |
| `ElementSum` | `ConservationLedger` | `double ElementSum()` | `YamaEngine/Reality/ConservationLedger.cs` | 72 |
| `Elements` | `YrSpecies` | `double[] Elements` | `YamaEngine/Reality/YrReactionNet.cs` | 8 |
| `EnergyReleaseRate` | `FractureModel` | `float EnergyReleaseRate(int i, float stress, float youngModulus)` | `YamaEngine/Reality/FractureModel.cs` | 59 |
| `EnergyStored` | `ConservationLedger` | `double EnergyStored` | `YamaEngine/Reality/ConservationLedger.cs` | 21 |
| `Enthalpy` | `YrReactionStep` | `float Enthalpy` | `YamaEngine/Reality/YrReactionNet.cs` | 23 |
| `EnumerateAxes` | `YrSweptObb` | `static RVec3[] EnumerateAxes(in YrObb a, in YrObb b)` | `YamaEngine/Reality/YrSweptObb.cs` | 31 |
| `Epsilon` | `PbfFluid` | `float Epsilon` | `YamaEngine/Reality/PbfFluid.cs` | 26 |
| `Epsilon` | `YrAngularMomentumCa` | `const float Epsilon = 1e-4f` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 27 |
| `Epsilon` | `YrConservativeAdvancement` | `const float Epsilon = 1e-4f` | `YamaEngine/Reality/YrConservativeAdvancement.cs` | 28 |
| `Epsilon` | `YrFullRotationalCa` | `const float Epsilon = 1e-4f` | `YamaEngine/Reality/YrFullRotationalCa.cs` | 37 |
| `Epsilon` | `YrSecantCa` | `const float Epsilon = 1e-4f` | `YamaEngine/Reality/YrSecantCa.cs` | 32 |
| `EquationOfState` | `EquationOfState` | `EquationOfState(float restDensity, float soundSpeed, float gamma)` | `YamaEngine/Reality/EquationOfState.cs` | 16 |
| `EquilibriumK0` | `YrReactionStep` | `float EquilibriumK0` | `YamaEngine/Reality/YrReactionNet.cs` | 24 |
| `Evaluate` | `FractureModel` | `float Evaluate(int i, float stress, float youngModulus, float area)` | `YamaEngine/Reality/FractureModel.cs` | 47 |
| `Expansion` | `RealityMaterial` | `readonly float Expansion` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 9 |
| `ExportWarm` | `YrNarrowPhase` | `(int, int, float)[] ExportWarm()` | `YamaEngine/Reality/YrNarrowPhase.cs` | 228 |
| `ExportWarmPoints` | `YrNarrowPhase` | `(int, int, int, float)[] ExportWarmPoints()` | `YamaEngine/Reality/YrNarrowPhase.cs` | 249 |
| `ExtractRotation` | `YrMat3` | `static YrMat3 ExtractRotation(YrMat3 a)` | `YamaEngine/Reality/YrMat3.cs` | 79 |
| `FaceId` | `RefFace` | `static int FaceId(int axis, int sign)` | `YamaEngine/Reality/YrFaceClipping.cs` | 238 |
| `FallbackGroups` | `YrGlobalBlockTrace` | `readonly int FallbackGroups` | `YamaEngine/Reality/YrContactSolver.cs` | 59 |
| `FallbackSteps` | `YrCoupledSolveTrace` | `readonly int FallbackSteps` | `YamaEngine/Reality/YrContactSolver.cs` | 39 |
| `Fat` | `YrSweptBroadphase` | `static YrAabb Fat(in YrAabb b)` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 48 |
| `FatMargin` | `YrSweptBroadphase` | `const float FatMargin = 0.02f` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 19 |
| `Fatigue` | `FractureModel` | `float[] Fatigue` | `YamaEngine/Reality/FractureModel.cs` | 27 |
| `FinalResidual` | `YrBlockLinearTrace` | `readonly float FinalResidual` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 23 |
| `FixedDt` | `YrFixedClock` | `float FixedDt` | `YamaEngine/Reality/YrFixedClock.cs` | 24 |
| `FixedStepAdvance` | `RealityPhysicsWorld` | `int FixedStepAdvance(float realDt)` | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 81 |
| `Fluid` | `RealityPhysicsWorld` | `PbfFluid Fluid` | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 28 |
| `ForwardOrder` | `YrReactionStep` | `float[] ForwardOrder` | `YamaEngine/Reality/YrReactionNet.cs` | 19 |
| `Fracture` | `RealityPhysicsWorld` | `FractureModel Fracture` | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 30 |
| `Fracture` | `YrCombustionScenario` | `FractureModel Fracture` | `YamaEngine/Reality/YrCombustionScenario.cs` | 94 |
| `FractureModel` | `FractureModel` | `FractureModel(float toughness, float exponent, ConservationLedger ledger)` | `YamaEngine/Reality/FractureModel.cs` | 19 |
| `Frame` | `Frame` | `Frame(long tick, float[] state, ulong hash)` | `YamaEngine/Reality/YrRollback.cs` | 17 |
| `Frames` | `Frame` | `System.Collections.Generic.IReadOnlyList<Frame> Frames` | `YamaEngine/Reality/YrRollback.cs` | 25 |
| `FrictionDynamic` | `YrContact` | `float FrictionDynamic` | `YamaEngine/Reality/YrContactSolver.cs` | 14 |
| `FrictionDynamic` | `YrSurface` | `readonly float FrictionDynamic` | `YamaEngine/Reality/YrNarrowPhase.cs` | 9 |
| `FrictionStatic` | `YrContact` | `float FrictionStatic` | `YamaEngine/Reality/YrContactSolver.cs` | 13 |
| `FrictionStatic` | `YrSurface` | `readonly float FrictionStatic` | `YamaEngine/Reality/YrNarrowPhase.cs` | 8 |
| `Frobenius` | `YrMat3` | `float Frobenius()` | `YamaEngine/Reality/YrMat3.cs` | 37 |
| `FromAxisAngle` | `RQuat` | `static RQuat FromAxisAngle(RVec3 axis, float angle)` | `YamaEngine/Reality/RigidBody3D.cs` | 11 |
| `FromObb` | `YrBroadPhase` | `static YrAabb FromObb(in YrObb o)` | `YamaEngine/Reality/YrBroadPhase.cs` | 34 |
| `Fuel` | `ThermoStructuralCoupler` | `float[] Fuel` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 59 |
| `Fuel` | `YrDistributedCombustion` | `const int Fuel = 0;       // CH4` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 27 |
| `Gamma` | `EquationOfState` | `float Gamma` | `YamaEngine/Reality/EquationOfState.cs` | 13 |
| `GasConstant` | `YrDistributedCombustion` | `const float GasConstant = 8.314462618f` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 51 |
| `GasConstant` | `YrReactionNetwork` | `const float GasConstant = 8.314462618f` | `YamaEngine/Reality/YrReactionNet.cs` | 35 |
| `GlobalBlockDamping` | `YrContactSolver` | `float GlobalBlockDamping` | `YamaEngine/Reality/YrContactSolver.cs` | 82 |
| `GlobalBlockDamping` | `YrPhysicsPipeline` | `float GlobalBlockDamping` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 104 |
| `GlobalBlockInnerIterations` | `YrContactSolver` | `int GlobalBlockInnerIterations` | `YamaEngine/Reality/YrContactSolver.cs` | 90 |
| `GlobalBlockInnerIterations` | `YrPhysicsPipeline` | `int GlobalBlockInnerIterations` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 120 |
| `GlobalBlockInnerTolerance` | `YrContactSolver` | `float GlobalBlockInnerTolerance` | `YamaEngine/Reality/YrContactSolver.cs` | 92 |
| `GlobalBlockInnerTolerance` | `YrPhysicsPipeline` | `float GlobalBlockInnerTolerance` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 125 |
| `GlobalBlockSolutionTolerance` | `YrContactSolver` | `float GlobalBlockSolutionTolerance` | `YamaEngine/Reality/YrContactSolver.cs` | 94 |
| `GlobalBlockSolutionTolerance` | `YrPhysicsPipeline` | `float GlobalBlockSolutionTolerance` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 130 |
| `GlobalBlockSolveMode` | `YrContactSolver` | `YrBlockSolveMode GlobalBlockSolveMode` | `YamaEngine/Reality/YrContactSolver.cs` | 89 |
| `GlobalBlockSolveMode` | `YrPhysicsPipeline` | `YrBlockSolveMode GlobalBlockSolveMode` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 115 |
| `Gradients` | `YrVolumeConstraint` | `RVec3[] Gradients(int t, float[] px, float[] py, float[] pz)` | `YamaEngine/Reality/YrVolumeConstraint.cs` | 55 |
| `Gravity` | `DistanceConstraint` | `float Gravity` | `YamaEngine/Reality/XpbdSolver.cs` | 35 |
| `Groups` | `YrGlobalBlockTrace` | `readonly int Groups` | `YamaEngine/Reality/YrContactSolver.cs` | 55 |
| `H2` | `RefFace` | `readonly float H1, H2` | `YamaEngine/Reality/YrFaceClipping.cs` | 61 |
| `HalfExtents` | `YrObb` | `readonly RVec3 HalfExtents` | `YamaEngine/Reality/YrConvex.cs` | 9 |
| `HasHandle` | `NativeKernel` | `static bool HasHandle` | `YamaEngine/Reality/NativeKernel.cs` | 66 |
| `Hash` | `Frame` | `readonly ulong Hash` | `YamaEngine/Reality/YrRollback.cs` | 16 |
| `HeatOfCombustion` | `RealityMaterial` | `readonly float HeatOfCombustion` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 15 |
| `Height` | `YrDynNode` | `int Height` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 50 |
| `Height` | `YrSweptBroadphase` | `int Height` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 37 |
| `Hit` | `YrSatHit` | `readonly bool Hit` | `YamaEngine/Reality/YrConvex.cs` | 19 |
| `HitPairs` | `YrFrameStats` | `readonly int HitPairs` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 9 |
| `Id` | `YrClippedPoint` | `readonly int Id` | `YamaEngine/Reality/YrFaceClipping.cs` | 40 |
| `Id` | `YrFaceClipping` | `int Id` | `YamaEngine/Reality/YrFaceClipping.cs` | 33 |
| `Id` | `YrReducedPoint` | `readonly int Id` | `YamaEngine/Reality/YrContactReduction.cs` | 20 |
| `Identity` | `RQuat` | `static RQuat Identity` | `YamaEngine/Reality/RigidBody3D.cs` | 9 |
| `Identity` | `YrMat3` | `static YrMat3 Identity` | `YamaEngine/Reality/YrMat3.cs` | 13 |
| `Identity` | `YrMat3Sym` | `static YrMat3Sym Identity` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 19 |
| `Ignite` | `YrDistributedCombustion` | `void Ignite(int cell, float temperature)` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 167 |
| `IgnitedCount` | `YrDistributedCombustion` | `int IgnitedCount()` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 155 |
| `IgnitionPoint` | `RealityMaterial` | `readonly float IgnitionPoint` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 14 |
| `ImportWarm` | `YrNarrowPhase` | `void ImportWarm((int, int, float)[] entries)` | `YamaEngine/Reality/YrNarrowPhase.cs` | 240 |
| `ImportWarmPoints` | `YrNarrowPhase` | `void ImportWarmPoints((int, int, int, float)[] entries)` | `YamaEngine/Reality/YrNarrowPhase.cs` | 265 |
| `IncidentFace` | `RefFace` | `static RVec3[] IncidentFace(in YrObb b, RVec3 n)` | `YamaEngine/Reality/YrFaceClipping.cs` | 83 |
| `IncidentFaceFor` | `RefFace` | `static RVec3[] IncidentFaceFor(in YrObb b, RVec3 faceNormal)` | `YamaEngine/Reality/YrFaceClipping.cs` | 109 |
| `Inflate` | `YrSweptBroadphase` | `static YrAabb Inflate(in YrAabb b, float m)` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 64 |
| `InitialNormalVelocity` | `YrContact` | `float InitialNormalVelocity` | `YamaEngine/Reality/YrContactSolver.cs` | 18 |
| `InitialResidual` | `YrBlockLinearTrace` | `readonly float InitialResidual` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 22 |
| `Initialize` | `FractureModel` | `void Initialize(int n, float initialCrack)` | `YamaEngine/Reality/FractureModel.cs` | 30 |
| `Initialize` | `ThermoStructuralCoupler` | `void Initialize(float[] temperature, float[] fuel)` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 62 |
| `Initialize` | `YrShapeMatch` | `void Initialize(float[] rx, float[] ry, float[] rz)` | `YamaEngine/Reality/YrShapeMatch.cs` | 24 |
| `Initialize` | `YrVolumeConstraint` | `void Initialize(int[] tetrahedra, float[] px, float[] py, float[] pz,` | `YamaEngine/Reality/YrVolumeConstraint.cs` | 22 |
| `InnerIterations` | `YrBlockLinearTrace` | `readonly int InnerIterations` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 21 |
| `Insert` | `YrDynNode` | `int Insert(int body, in YrAabb box)` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 104 |
| `InsideCone` | `ContactFriction` | `static bool InsideCone(RVec3 tangentImpulse, float normalImpulse, float mu)` | `YamaEngine/Reality/ContactFriction.cs` | 51 |
| `InsideFrictionCone` | `YrContactEffectiveMass` | `static bool InsideFrictionCone(float lambdaNormal,` | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 91 |
| `InsideReference` | `RefFace` | `static bool InsideReference(in RefFace rf, RVec3 p, float tol = 1e-3f)` | `YamaEngine/Reality/YrFaceClipping.cs` | 394 |
| `Integrate` | `RigidBody3D` | `void Integrate(float dt)` | `YamaEngine/Reality/RigidBody3D.cs` | 121 |
| `IntegrateOrientation` | `YrFullCaResult` | `static RQuat IntegrateOrientation(RQuat q0, RVec3 omega, float t)` | `YamaEngine/Reality/YrFullRotationalCa.cs` | 54 |
| `InterpolationAlpha` | `YrFixedClock` | `float InterpolationAlpha()` | `YamaEngine/Reality/YrFixedClock.cs` | 30 |
| `InvInertiaLocalB` | `YrContactMass` | `readonly RVec3 InvInertiaLocalA, InvInertiaLocalB` | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 11 |
| `InvMass` | `Particle` | `float InvMass` | `YamaEngine/Reality/XpbdSolver.cs` | 17 |
| `InvMass` | `RigidBody3D` | `float InvMass` | `YamaEngine/Reality/RigidBody3D.cs` | 71 |
| `InvMassB` | `YrContactMass` | `readonly float InvMassA, InvMassB` | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 10 |
| `InverseSqrt` | `YrContactMassMatrix3x3` | `static YrMat3Sym InverseSqrt(in YrMat3Sym k)` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 193 |
| `IsAvailable` | `NativeKernel` | `static bool IsAvailable` | `YamaEngine/Reality/NativeKernel.cs` | 63 |
| `IsBalanced` | `ConservationLedger` | `bool IsBalanced(double tol = 1e-6)` | `YamaEngine/Reality/ConservationLedger.cs` | 96 |
| `IsBalanced` | `YrReactionNetwork` | `bool IsBalanced(double tol = 1e-6)` | `YamaEngine/Reality/YrReactionNet.cs` | 51 |
| `IsBroken` | `FractureModel` | `bool IsBroken(int i)` | `YamaEngine/Reality/FractureModel.cs` | 28 |
| `IsCovarianceAvailable` | `NativeKernel` | `static bool IsCovarianceAvailable` | `YamaEngine/Reality/NativeKernel.cs` | 65 |
| `IsCsrAvailable` | `NativeKernel` | `static bool IsCsrAvailable` | `YamaEngine/Reality/NativeKernel.cs` | 64 |
| `IsIgnited` | `YrDistributedCombustion` | `bool IsIgnited(int cell)` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 151 |
| `IsSleeping` | `YrIslandSolver` | `bool IsSleeping(int particle)` | `YamaEngine/Reality/YrIsland.cs` | 97 |
| `IslandCount` | `YrFrameStats` | `readonly int IslandCount` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 11 |
| `IslandCount` | `YrIslandSolver` | `int IslandCount` | `YamaEngine/Reality/YrIsland.cs` | 21 |
| `IslandOf` | `YrIslandSolver` | `int IslandOf(int particle)` | `YamaEngine/Reality/YrIsland.cs` | 64 |
| `Islands` | `RealityPhysicsWorld` | `YrIslandSolver Islands` | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 32 |
| `Islands` | `YrPhysicsPipeline` | `YrIslandSolver Islands` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 61 |
| `Iterate` | `YrBlockLinearSolvers` | `static float[] Iterate(YrBlockSolveMode mode, float[] a, int n, int m,` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 199 |
| `Iterations` | `YrAmCaResult` | `readonly int Iterations` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 34 |
| `Iterations` | `YrCaResult` | `readonly int Iterations` | `YamaEngine/Reality/YrConservativeAdvancement.cs` | 34 |
| `Iterations` | `YrFullCaResult` | `readonly int Iterations` | `YamaEngine/Reality/YrFullRotationalCa.cs` | 43 |
| `Iterations` | `YrSecantResult` | `readonly int Iterations` | `YamaEngine/Reality/YrSecantCa.cs` | 40 |
| `JacobiEigen` | `YrContactMassMatrix3x3` | `static void JacobiEigen(in YrMat3Sym k, out RVec3 lambda, out YrMat3Full q)` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 154 |
| `JacobiSweeps` | `YrContactMassMatrix3x3` | `const int JacobiSweeps = 48` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 58 |
| `Joints` | `YrJointSolver` | `YrJoint[] Joints` | `YamaEngine/Reality/YrJoint.cs` | 36 |
| `Kind` | `YrJoint` | `YrJointKind Kind` | `YamaEngine/Reality/YrJoint.cs` | 21 |
| `KineticEnergy` | `RigidBody3D` | `float KineticEnergy()` | `YamaEngine/Reality/RigidBody3D.cs` | 140 |
| `Labels` | `YrIslandSolver` | `int[] Labels` | `YamaEngine/Reality/YrIsland.cs` | 22 |
| `Lambda` | `DistanceConstraint` | `float Lambda` | `YamaEngine/Reality/XpbdSolver.cs` | 25 |
| `LastBlockLinearTrace` | `YrContactSolver` | `YrBlockLinearTrace LastBlockLinearTrace` | `YamaEngine/Reality/YrContactSolver.cs` | 100 |
| `LastBlockLinearTrace` | `YrPhysicsPipeline` | `YrBlockLinearTrace LastBlockLinearTrace` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 135 |
| `LastCandidatePairs` | `YrNarrowPhase` | `int LastCandidatePairs` | `YamaEngine/Reality/YrNarrowPhase.cs` | 32 |
| `LastCcdPairs` | `YrPhysicsPipeline` | `int LastCcdPairs` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 220 |
| `LastCcdPairs` | `YrToiAdvance` | `int LastCcdPairs` | `YamaEngine/Reality/YrToiAdvance.cs` | 54 |
| `LastContactPoints` | `YrToiAdvance` | `int LastContactPoints` | `YamaEngine/Reality/YrToiAdvance.cs` | 57 |
| `LastCoupledTrace` | `YrContactSolver` | `YrCoupledSolveTrace LastCoupledTrace` | `YamaEngine/Reality/YrContactSolver.cs` | 128 |
| `LastCoupledTrace` | `YrPhysicsPipeline` | `YrCoupledSolveTrace LastCoupledTrace` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 86 |
| `LastDynamicTreeHeight` | `YrPhysicsPipeline` | `int LastDynamicTreeHeight` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 219 |
| `LastEarliestToi` | `YrNarrowPhase` | `float LastEarliestToi` | `YamaEngine/Reality/YrNarrowPhase.cs` | 31 |
| `LastGlobalBlockTrace` | `YrContactSolver` | `YrGlobalBlockTrace LastGlobalBlockTrace` | `YamaEngine/Reality/YrContactSolver.cs` | 109 |
| `LastGlobalBlockTrace` | `YrPhysicsPipeline` | `YrGlobalBlockTrace LastGlobalBlockTrace` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 109 |
| `LastHitPairs` | `YrNarrowPhase` | `int LastHitPairs` | `YamaEngine/Reality/YrNarrowPhase.cs` | 33 |
| `LastHits` | `YrToiAdvance` | `int LastHits` | `YamaEngine/Reality/YrToiAdvance.cs` | 56 |
| `LastK` | `YrCoupledSolveTrace` | `readonly YrMat3Sym LastK` | `YamaEngine/Reality/YrContactSolver.cs` | 41 |
| `LastReducedPoints` | `YrNarrowPhase` | `int LastReducedPoints` | `YamaEngine/Reality/YrNarrowPhase.cs` | 58 |
| `LastReducedPoints` | `YrPhysicsPipeline` | `int LastReducedPoints` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 94 |
| `LastStats` | `YrPhysicsPipeline` | `YrFrameStats LastStats` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 66 |
| `LastSteps` | `YrToiAdvance` | `YrToiStepInfo[] LastSteps` | `YamaEngine/Reality/YrToiAdvance.cs` | 58 |
| `LastSubsteps` | `YrToiAdvance` | `int LastSubsteps` | `YamaEngine/Reality/YrToiAdvance.cs` | 55 |
| `LastToiContactPoints` | `YrPhysicsPipeline` | `int LastToiContactPoints` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 223 |
| `LastToiHits` | `YrPhysicsPipeline` | `int LastToiHits` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 222 |
| `LastToiSubsteps` | `YrPhysicsPipeline` | `int LastToiSubsteps` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 221 |
| `LastUsedCoupling` | `YrCoupledSolveTrace` | `readonly bool LastUsedCoupling` | `YamaEngine/Reality/YrContactSolver.cs` | 42 |
| `LastUsedGlobal` | `YrGlobalBlockTrace` | `readonly bool LastUsedGlobal` | `YamaEngine/Reality/YrContactSolver.cs` | 61 |
| `LatentHeat` | `RealityMaterial` | `readonly float LatentHeat` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 13 |
| `LeafCapacity` | `YrSweptBroadphase` | `const int LeafCapacity = 4` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 18 |
| `LeafOfBody` | `YrDynNode` | `int LeafOfBody(int body)` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 52 |
| `Ledger` | `RealityPhysicsWorld` | `ConservationLedger Ledger` | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 26 |
| `Ledger` | `ThermoStructuralCoupler` | `ConservationLedger Ledger` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 60 |
| `Ledger` | `YrCombustionScenario` | `ConservationLedger Ledger` | `YamaEngine/Reality/YrCombustionScenario.cs` | 91 |
| `Ledger` | `YrDistributedCombustion` | `ConservationLedger Ledger` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 141 |
| `Ledger` | `YrPhysicsPipeline` | `ConservationLedger Ledger` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 64 |
| `LedgerResidual` | `YrFrameStats` | `readonly double LedgerResidual` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 13 |
| `LedgerResidual` | `YrScenarioFrame` | `readonly double LedgerResidual` | `YamaEngine/Reality/YrCombustionScenario.cs` | 11 |
| `Left` | `YrSweptBroadphase` | `int Left` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 24 |
| `Length` | `RVec3` | `float Length()` | `YamaEngine/Reality/RealityMath.cs` | 19 |
| `LengthSq` | `RVec3` | `float LengthSq()` | `YamaEngine/Reality/RealityMath.cs` | 18 |
| `LinearVelocity` | `RigidBody3D` | `RVec3 LinearVelocity` | `YamaEngine/Reality/RigidBody3D.cs` | 64 |
| `LocalAnchorA` | `YrJoint` | `RVec3 LocalAnchorA` | `YamaEngine/Reality/YrJoint.cs` | 18 |
| `LocalAnchorB` | `YrJoint` | `RVec3 LocalAnchorB` | `YamaEngine/Reality/YrJoint.cs` | 19 |
| `LocalSoundSpeed` | `EquationOfState` | `float LocalSoundSpeed(float density)` | `YamaEngine/Reality/EquationOfState.cs` | 31 |
| `M22` | `YrMat3` | `readonly float M00, M01, M02, M10, M11, M12, M20, M21, M22` | `YamaEngine/Reality/YrMat3.cs` | 7 |
| `M22` | `YrMat3Sym` | `readonly float M00, M01, M02, M11, M12, M22` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 7 |
| `Mass` | `RigidBody3D` | `float Mass = 1f` | `YamaEngine/Reality/RigidBody3D.cs` | 66 |
| `MassStored` | `ConservationLedger` | `double MassStored` | `YamaEngine/Reality/ConservationLedger.cs` | 20 |
| `Max` | `YrAabb` | `readonly RVec3 Max` | `YamaEngine/Reality/YrBroadPhase.cs` | 8 |
| `MaxAbsDiff` | `YrBlockLinearSolvers` | `static float MaxAbsDiff(float[] u, float[] v)` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 284 |
| `MaxCrossBlock` | `YrGlobalBlockTrace` | `readonly float MaxCrossBlock` | `YamaEngine/Reality/YrContactSolver.cs` | 60 |
| `MaxCrossBlockNorm` | `YrContactBlockMatrix` | `static float MaxCrossBlockNorm(float[] k, int m)` | `YamaEngine/Reality/YrContactBlockMatrix.cs` | 146 |
| `MaxDensityError` | `PbfFluid` | `float MaxDensityError()` | `YamaEngine/Reality/PbfFluid.cs` | 168 |
| `MaxIterations` | `YrAngularMomentumCa` | `const int MaxIterations = 128` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 28 |
| `MaxIterations` | `YrConservativeAdvancement` | `const int MaxIterations = 32` | `YamaEngine/Reality/YrConservativeAdvancement.cs` | 29 |
| `MaxIterations` | `YrFullRotationalCa` | `const int MaxIterations = 128` | `YamaEngine/Reality/YrFullRotationalCa.cs` | 38 |
| `MaxIterations` | `YrSecantCa` | `const int MaxIterations = 64` | `YamaEngine/Reality/YrSecantCa.cs` | 33 |
| `MaxOffDiagonal` | `YrCoupledSolveTrace` | `readonly float MaxOffDiagonal` | `YamaEngine/Reality/YrContactSolver.cs` | 40 |
| `MaxPoints` | `YrContactManifold` | `const int MaxPoints = 4` | `YamaEngine/Reality/YrContactManifold.cs` | 16 |
| `MaxPoints` | `YrFaceClipping` | `const int MaxPoints = 4` | `YamaEngine/Reality/YrFaceClipping.cs` | 21 |
| `MaxPointsPerGroup` | `YrGlobalBlockTrace` | `readonly int MaxPointsPerGroup` | `YamaEngine/Reality/YrContactSolver.cs` | 56 |
| `MaxResidual` | `YrBlockLinearTrace` | `readonly float MaxResidual` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 24 |
| `MaxSubSteps` | `YrFixedClock` | `int MaxSubSteps` | `YamaEngine/Reality/YrFixedClock.cs` | 26 |
| `MaxSubstep` | `YrAngularMomentumCa` | `const float MaxSubstep = 2.5e-4f` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 29 |
| `MeltingPoint` | `RealityMaterial` | `readonly float MeltingPoint` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 12 |
| `Min` | `YrAabb` | `readonly RVec3 Min` | `YamaEngine/Reality/YrBroadPhase.cs` | 7 |
| `MinSlope` | `YrSecantCa` | `const float MinSlope = 1e-9f` | `YamaEngine/Reality/YrSecantCa.cs` | 35 |
| `MinStep` | `YrToiAdvance` | `const float MinStep = 1e-6f` | `YamaEngine/Reality/YrToiAdvance.cs` | 30 |
| `Miss` | `YrSatHit` | `static YrSatHit Miss` | `YamaEngine/Reality/YrConvex.cs` | 25 |
| `Mode` | `YrBlockLinearTrace` | `readonly YrBlockSolveMode Mode` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 20 |
| `MomentumStored` | `ConservationLedger` | `RVec3 MomentumStored` | `YamaEngine/Reality/ConservationLedger.cs` | 22 |
| `MotionBound` | `YrAmState` | `static float MotionBound(in YrObb a, RVec3 va, RVec3 La, RVec3 invIa,` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 96 |
| `MotionBound` | `YrCaResult` | `static float MotionBound(in YrObb a, RVec3 va, RVec3 wa,` | `YamaEngine/Reality/YrConservativeAdvancement.cs` | 42 |
| `MotionBound` | `YrFullCaResult` | `static float MotionBound(in YrObb a, RVec3 va, RVec3 wa,` | `YamaEngine/Reality/YrFullRotationalCa.cs` | 64 |
| `Mu` | `YrContactMass` | `readonly float Mu` | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 14 |
| `Mul` | `YrContactMassMatrix3x3` | `static RVec3 Mul(in YrMat3Sym m, RVec3 v)` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 211 |
| `Multiply` | `YrBlockLinearSolvers` | `static float[] Multiply(float[] a, int n, float[] x)` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 75 |
| `Multiply` | `YrMat3` | `RVec3 Multiply(RVec3 v)` | `YamaEngine/Reality/YrMat3.cs` | 31 |
| `Name` | `YrReactionStep` | `string Name` | `YamaEngine/Reality/YrReactionNet.cs` | 17 |
| `Name` | `YrSpecies` | `string Name` | `YamaEngine/Reality/YrReactionNet.cs` | 7 |
| `Narrow` | `YrPhysicsPipeline` | `YrNarrowPhase Narrow` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 62 |
| `NeighborsOf` | `SpatialHashGrid` | `int[] NeighborsOf(int i)` | `YamaEngine/Reality/SpatialHashGrid.cs` | 55 |
| `NodeCount` | `YrDynNode` | `int NodeCount` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 49 |
| `NodeCount` | `YrSweptBroadphase` | `int NodeCount` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 36 |
| `Nodes` | `YrDynNode` | `YrDynNode[] Nodes` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 51 |
| `Norm` | `YrBlockLinearSolvers` | `static float Norm(float[] v)` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 95 |
| `Normal` | `RefFace` | `readonly RVec3 Normal` | `YamaEngine/Reality/YrFaceClipping.cs` | 62 |
| `Normal` | `YrContact` | `RVec3 Normal` | `YamaEngine/Reality/YrContactSolver.cs` | 10 |
| `NormalImpulse` | `ContactFriction` | `static float NormalImpulse(RVec3 relativeVelocity, RVec3 normal,` | `YamaEngine/Reality/ContactFriction.cs` | 12 |
| `NormalLambda` | `YrContact` | `float NormalLambda` | `YamaEngine/Reality/YrContactSolver.cs` | 15 |
| `Normalized` | `RQuat` | `RQuat Normalized()` | `YamaEngine/Reality/RigidBody3D.cs` | 19 |
| `Normalized` | `RVec3` | `RVec3 Normalized()` | `YamaEngine/Reality/RealityMath.cs` | 20 |
| `ObbVertices` | `YrBroadPhase` | `static RVec3[] ObbVertices(in YrObb o)` | `YamaEngine/Reality/YrBroadPhase.cs` | 48 |
| `Obbs` | `YrPhysicsPipeline` | `YrObb[] Obbs` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 59 |
| `OmegaAt` | `YrAmState` | `static RVec3 OmegaAt(RQuat q, RVec3 angularMomentumWorld,` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 52 |
| `Orientation` | `RigidBody3D` | `RQuat Orientation = RQuat.Identity` | `YamaEngine/Reality/RigidBody3D.cs` | 63 |
| `Orientation` | `YrObb` | `readonly RQuat Orientation` | `YamaEngine/Reality/YrConvex.cs` | 8 |
| `OrientationAt` | `YrAmState` | `static RQuat OrientationAt(RQuat q0, RVec3 L,` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 84 |
| `Overlaps` | `YrAabb` | `bool Overlaps(in YrAabb o)` | `YamaEngine/Reality/YrBroadPhase.cs` | 11 |
| `Oxidizer` | `YrDistributedCombustion` | `const int Oxidizer = 1;   // O2` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 28 |
| `P` | `YrFaceClipping` | `RVec3 P` | `YamaEngine/Reality/YrFaceClipping.cs` | 27 |
| `Parent` | `YrDynNode` | `int Parent` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 25 |
| `ParticleCount` | `DistanceConstraint` | `int ParticleCount` | `YamaEngine/Reality/XpbdSolver.cs` | 33 |
| `ParticleCount` | `YrIslandSolver` | `int ParticleCount` | `YamaEngine/Reality/YrIsland.cs` | 20 |
| `ParticleMass` | `PbfFluid` | `float ParticleMass` | `YamaEngine/Reality/PbfFluid.cs` | 24 |
| `Particles` | `DistanceConstraint` | `Particle[] Particles` | `YamaEngine/Reality/XpbdSolver.cs` | 39 |
| `PeakTemperature` | `YrScenarioFrame` | `readonly float PeakTemperature` | `YamaEngine/Reality/YrCombustionScenario.cs` | 8 |
| `Point` | `YrClippedPoint` | `readonly RVec3 Point` | `YamaEngine/Reality/YrFaceClipping.cs` | 39 |
| `Point` | `YrContact` | `RVec3 Point` | `YamaEngine/Reality/YrContactSolver.cs` | 9 |
| `Point` | `YrReducedPoint` | `readonly RVec3 Point` | `YamaEngine/Reality/YrContactReduction.cs` | 19 |
| `PointWarmCacheCount` | `YrNarrowPhase` | `int PointWarmCacheCount` | `YamaEngine/Reality/YrNarrowPhase.cs` | 59 |
| `PointWarmCacheCount` | `YrPhysicsPipeline` | `int PointWarmCacheCount` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 215 |
| `Poly6` | `RealityKernels` | `static float Poly6(float r2, float h, float coef)` | `YamaEngine/Reality/RealityMath.cs` | 44 |
| `Poly6Coef` | `RealityKernels` | `static float Poly6Coef(float h)` | `YamaEngine/Reality/RealityMath.cs` | 31 |
| `Position` | `Particle` | `RVec3 Position` | `YamaEngine/Reality/XpbdSolver.cs` | 14 |
| `Position` | `RigidBody3D` | `RVec3 Position` | `YamaEngine/Reality/RigidBody3D.cs` | 62 |
| `PositionCorrectionBeta` | `YrPhysicsPipeline` | `float PositionCorrectionBeta` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 143 |
| `PreExponential` | `YrReactionStep` | `float PreExponential` | `YamaEngine/Reality/YrReactionNet.cs` | 21 |
| `Prepare` | `YrContactSolver` | `void Prepare()` | `YamaEngine/Reality/YrContactSolver.cs` | 204 |
| `Pressure` | `EquationOfState` | `float Pressure(float density)` | `YamaEngine/Reality/EquationOfState.cs` | 24 |
| `PressureForce` | `YrFluidRigid` | `static RVec3 PressureForce(float gaugePressure, float area, RVec3 outwardNormal)` | `YamaEngine/Reality/YrFluidRigid.cs` | 33 |
| `Previous` | `Particle` | `RVec3 Previous` | `YamaEngine/Reality/XpbdSolver.cs` | 15 |
| `ProductA` | `YrDistributedCombustion` | `const int ProductA = 2;   // CO2` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 29 |
| `ProductB` | `YrDistributedCombustion` | `const int ProductB = 3;   // H2O` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 30 |
| `ProjectToFrictionCone` | `YrContactEffectiveMass` | `static RVec3 ProjectToFrictionCone(float lambdaNormal,` | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 100 |
| `ProjectedRadius` | `YrContactManifold` | `static float ProjectedRadius(in YrObb o, RVec3 n)` | `YamaEngine/Reality/YrContactManifold.cs` | 19 |
| `Push` | `Frame` | `void Push(long tick, float[] state)` | `YamaEngine/Reality/YrRollback.cs` | 49 |
| `Q` | `YrAmState` | `RQuat Q` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 47 |
| `QB` | `YrContactMass` | `readonly RQuat QA, QB` | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 12 |
| `QueryPairs` | `YrDynNode` | `(int, int)[] QueryPairs()` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 301 |
| `QueryPairs` | `YrSweptBroadphase` | `(int, int)[] QueryPairs()` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 149 |
| `RQuat` | `RQuat` | `RQuat(float x, float y, float z, float w)` | `YamaEngine/Reality/RigidBody3D.cs` | 8 |
| `RVec3` | `RVec3` | `RVec3(float x, float y, float z)` | `YamaEngine/Reality/RealityMath.cs` | 8 |
| `RVec3` | `RigidBody3D` | `RVec3 InvInertiaLocal = new RVec3(1f, 1f, 1f)` | `YamaEngine/Reality/RigidBody3D.cs` | 67 |
| `Rate` | `YrReactionNetwork` | `float Rate(int stepIndex, float[] conc, float temperature)` | `YamaEngine/Reality/YrReactionNet.cs` | 71 |
| `React` | `ConservationLedger` | `void React(string from, string to, double mass, double energyDelta, RVec3 momentumDelta)` | `YamaEngine/Reality/ConservationLedger.cs` | 41 |
| `ReactionHeat` | `ConservationLedger` | `double ReactionHeat` | `YamaEngine/Reality/ConservationLedger.cs` | 63 |
| `RealityMaterial` | `RealityMaterial` | `RealityMaterial(float cp, float k, float alpha, float E, float yield,` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 18 |
| `RealityPhysicsWorld` | `RealityPhysicsWorld` | `RealityPhysicsWorld()` | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 20 |
| `RebuildFrom` | `YrDynNode` | `static YrDynamicAabbTree RebuildFrom(YrAabb[] boxes)` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 352 |
| `Reduce` | `YrReducedPoint` | `static YrReducedPoint[] Reduce(RVec3[] points, int[] ids,` | `YamaEngine/Reality/YrContactReduction.cs` | 28 |
| `ReduceByContactJacobian` | `YrReducedPoint` | `static YrReducedPoint[] ReduceByContactJacobian(` | `YamaEngine/Reality/YrContactReduction.cs` | 242 |
| `ReduceByCoupledMass` | `YrContactMassMatrix3x3` | `static YrContactReduction.YrReducedPoint[] ReduceByCoupledMass(` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 258 |
| `ReduceByEffectiveMass` | `YrReducedPoint` | `static YrReducedPoint[] ReduceByEffectiveMass(` | `YamaEngine/Reality/YrContactReduction.cs` | 453 |
| `ReduceByRows` | `YrReducedPoint` | `static YrReducedPoint[] ReduceByRows(float[][] rows, int[] ids,` | `YamaEngine/Reality/YrContactReduction.cs` | 388 |
| `ReduceByWrench` | `YrReducedPoint` | `static YrReducedPoint[] ReduceByWrench(RVec3[] points, int[] ids,` | `YamaEngine/Reality/YrContactReduction.cs` | 99 |
| `RefFace` | `RefFace` | `RefFace(RVec3 center, RVec3 t1, RVec3 t2, float h1, float h2, RVec3 normal)` | `YamaEngine/Reality/YrFaceClipping.cs` | 63 |
| `RefFaceFor` | `RefFace` | `static RefFace RefFaceFor(in YrObb a, int axis, int sign)` | `YamaEngine/Reality/YrFaceClipping.cs` | 229 |
| `ReferenceFace` | `RefFace` | `static RefFace ReferenceFace(in YrObb a, RVec3 n)` | `YamaEngine/Reality/YrFaceClipping.cs` | 67 |
| `RelativeVelocityAt` | `YrContactSolver` | `RVec3 RelativeVelocityAt(in YrContact c)` | `YamaEngine/Reality/YrContactSolver.cs` | 169 |
| `Remove` | `YrDynNode` | `void Remove(int body)` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 158 |
| `Reset` | `YrFixedClock` | `void Reset()` | `YamaEngine/Reality/YrFixedClock.cs` | 54 |
| `ResetBlockLinearTrace` | `YrContactSolver` | `void ResetBlockLinearTrace()` | `YamaEngine/Reality/YrContactSolver.cs` | 102 |
| `ResetBlockLinearTrace` | `YrPhysicsPipeline` | `void ResetBlockLinearTrace()` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 137 |
| `ResetCoupledTrace` | `YrContactSolver` | `void ResetCoupledTrace()` | `YamaEngine/Reality/YrContactSolver.cs` | 131 |
| `ResetCoupledTrace` | `YrPhysicsPipeline` | `void ResetCoupledTrace()` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 87 |
| `ResetGlobalBlockTrace` | `YrContactSolver` | `void ResetGlobalBlockTrace()` | `YamaEngine/Reality/YrContactSolver.cs` | 112 |
| `ResetGlobalBlockTrace` | `YrPhysicsPipeline` | `void ResetGlobalBlockTrace()` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 110 |
| `Residual` | `YrAmCaResult` | `readonly float Residual` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 36 |
| `Residual` | `YrBlockLinearSolvers` | `static float[] Residual(float[] a, int n, float[] b, float[] x)` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 87 |
| `Residual` | `YrCaResult` | `readonly float Residual` | `YamaEngine/Reality/YrConservativeAdvancement.cs` | 36 |
| `Residual` | `YrFullCaResult` | `readonly float Residual` | `YamaEngine/Reality/YrFullRotationalCa.cs` | 45 |
| `Residual` | `YrSecantResult` | `readonly float Residual` | `YamaEngine/Reality/YrSecantCa.cs` | 42 |
| `ResidualMonotonic` | `YrBlockLinearTrace` | `readonly bool ResidualMonotonic` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 28 |
| `RestDensity` | `EquationOfState` | `float RestDensity` | `YamaEngine/Reality/EquationOfState.cs` | 11 |
| `RestDensity` | `PbfFluid` | `float RestDensity` | `YamaEngine/Reality/PbfFluid.cs` | 23 |
| `RestLength` | `DistanceConstraint` | `float RestLength` | `YamaEngine/Reality/XpbdSolver.cs` | 23 |
| `Restitution` | `YrContact` | `float Restitution` | `YamaEngine/Reality/YrContactSolver.cs` | 12 |
| `Restitution` | `YrSurface` | `readonly float Restitution` | `YamaEngine/Reality/YrNarrowPhase.cs` | 7 |
| `Restore` | `YrPhysicsPipeline` | `void Restore(float[] state)` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 400 |
| `ReverseOrder` | `YrReactionStep` | `float[] ReverseOrder` | `YamaEngine/Reality/YrReactionNet.cs` | 20 |
| `Reversible` | `YrReactionStep` | `bool Reversible` | `YamaEngine/Reality/YrReactionNet.cs` | 25 |
| `Rewind` | `Frame` | `int Rewind(long tick)` | `YamaEngine/Reality/YrRollback.cs` | 71 |
| `RewindTo` | `YrPhysicsPipeline` | `bool RewindTo(long tick)` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 450 |
| `Right` | `YrSweptBroadphase` | `int Right` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 25 |
| `RigidOnly` | `YrShapeMatch` | `bool RigidOnly` | `YamaEngine/Reality/YrShapeMatch.cs` | 21 |
| `Rollback` | `YrPhysicsPipeline` | `YrRollbackBuffer Rollback` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 63 |
| `Root` | `YrDynNode` | `int Root` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 48 |
| `Rotate` | `RQuat` | `RVec3 Rotate(RVec3 v)` | `YamaEngine/Reality/RigidBody3D.cs` | 32 |
| `RotateInverse` | `RQuat` | `RVec3 RotateInverse(RVec3 v)` | `YamaEngine/Reality/RigidBody3D.cs` | 47 |
| `SatObbObb` | `YrConvex` | `static YrSatHit SatObbObb(in YrObb a, in YrObb b)` | `YamaEngine/Reality/YrConvex.cs` | 52 |
| `SaveFrame` | `YrPhysicsPipeline` | `void SaveFrame()` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 359 |
| `ScalarCovarianceAccum` | `NativeKernel` | `static void ScalarCovarianceAccum(float[] p, float[] q, float[] out9, int n)` | `YamaEngine/Reality/NativeKernel.cs` | 221 |
| `ScalarDensityPass` | `NativeKernel` | `static void ScalarDensityPass(float[] positions, float[] densities, int n,` | `YamaEngine/Reality/NativeKernel.cs` | 92 |
| `ScalarDensityPassCsr` | `NativeKernel` | `static void ScalarDensityPassCsr(float[] positions, int[] offsets, int[] indices,` | `YamaEngine/Reality/NativeKernel.cs` | 168 |
| `SeparationAt` | `YrAmIntegrator` | `float SeparationAt(float t)` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 123 |
| `SeparationAt` | `YrFullCaResult` | `static float SeparationAt(in YrObb a, RVec3 va, RVec3 wa,` | `YamaEngine/Reality/YrFullRotationalCa.cs` | 74 |
| `SeparationLowerBound` | `YrCaResult` | `static float SeparationLowerBound(in YrObb a, RVec3 va, RVec3 wa,` | `YamaEngine/Reality/YrConservativeAdvancement.cs` | 54 |
| `SetBodies` | `YrContactSolver` | `void SetBodies(RigidBody3D[] bodies)` | `YamaEngine/Reality/YrContactSolver.cs` | 135 |
| `SetBodies` | `YrJointSolver` | `void SetBodies(RigidBody3D[] bodies)` | `YamaEngine/Reality/YrJoint.cs` | 38 |
| `SetConstraints` | `DistanceConstraint` | `void SetConstraints(DistanceConstraint[] constraints)` | `YamaEngine/Reality/XpbdSolver.cs` | 38 |
| `SetContacts` | `YrContactSolver` | `void SetContacts(YrContact[] contacts)` | `YamaEngine/Reality/YrContactSolver.cs` | 137 |
| `SetInertia` | `RigidBody3D` | `void SetInertia(RVec3 principal)` | `YamaEngine/Reality/RigidBody3D.cs` | 84 |
| `SetJoints` | `YrJointSolver` | `void SetJoints(YrJoint[] joints)` | `YamaEngine/Reality/YrJoint.cs` | 40 |
| `SetJoints` | `YrPhysicsPipeline` | `void SetJoints(YrJoint[] joints)` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 225 |
| `SetParticles` | `DistanceConstraint` | `void SetParticles(Particle[] particles)` | `YamaEngine/Reality/XpbdSolver.cs` | 37 |
| `Sink` | `ConservationLedger` | `void Sink(double mass, string element, double energy, RVec3 momentum)` | `YamaEngine/Reality/ConservationLedger.cs` | 32 |
| `SleepEnabled` | `YrPhysicsPipeline` | `bool SleepEnabled` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 69 |
| `SleepFrames` | `YrPhysicsPipeline` | `int SleepFrames` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 71 |
| `SleepSpeedThreshold` | `YrPhysicsPipeline` | `float SleepSpeedThreshold` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 70 |
| `SmoothingLength` | `PbfFluid` | `float SmoothingLength` | `YamaEngine/Reality/PbfFluid.cs` | 25 |
| `Snapshot` | `RealityPhysicsWorld` | `float[] Snapshot()` | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 93 |
| `Snapshot` | `YrCombustionScenario` | `float[] Snapshot()` | `YamaEngine/Reality/YrCombustionScenario.cs` | 134 |
| `Snapshot` | `YrDistributedCombustion` | `float[] Snapshot()` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 277 |
| `Snapshot` | `YrPhysicsPipeline` | `float[] Snapshot()` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 362 |
| `SolutionDiscrepancy` | `YrBlockLinearTrace` | `readonly float SolutionDiscrepancy` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 25 |
| `Solve` | `YrContactBlockMatrix` | `static float[] Solve(float[] lower, int n, float[] b)` | `YamaEngine/Reality/YrContactBlockMatrix.cs` | 58 |
| `Solve` | `YrContactMassMatrix3x3` | `static RVec3 Solve(in YrMat3Sym k, RVec3 b)` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 124 |
| `Solve` | `YrContactSolver` | `void Solve(int iterations)` | `YamaEngine/Reality/YrContactSolver.cs` | 222 |
| `Solve` | `YrJointSolver` | `void Solve(float dt, int iterations)` | `YamaEngine/Reality/YrJoint.cs` | 80 |
| `Solve` | `YrShapeMatch` | `void Solve(float[] px, float[] py, float[] pz)` | `YamaEngine/Reality/YrShapeMatch.cs` | 107 |
| `Solve` | `YrVolumeConstraint` | `void Solve(float[] px, float[] py, float[] pz,` | `YamaEngine/Reality/YrVolumeConstraint.cs` | 70 |
| `Solve3` | `YrBlockLinearSolvers` | `static float[] Solve3(float[] lower, float[] r)` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 135 |
| `SolvedGroups` | `YrGlobalBlockTrace` | `readonly int SolvedGroups` | `YamaEngine/Reality/YrContactSolver.cs` | 58 |
| `SolverIterations` | `YrPhysicsPipeline` | `int SolverIterations` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 72 |
| `SortByMinX` | `YrBroadPhase` | `static int[] SortByMinX(YrAabb[] boxes)` | `YamaEngine/Reality/YrBroadPhase.cs` | 65 |
| `SoundSpeed` | `EquationOfState` | `float SoundSpeed` | `YamaEngine/Reality/EquationOfState.cs` | 12 |
| `Span` | `YrToiStepInfo` | `readonly float Span` | `YamaEngine/Reality/YrToiAdvance.cs` | 7 |
| `SpeciesCount` | `YrDistributedCombustion` | `const int SpeciesCount = 4` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 31 |
| `SpeciesCount` | `YrReactionNetwork` | `int SpeciesCount` | `YamaEngine/Reality/YrReactionNet.cs` | 47 |
| `SpeciesElements` | `YrDistributedCombustion` | `static readonly double[][] SpeciesElements =` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 40 |
| `SpecificHeat` | `RealityMaterial` | `readonly float SpecificHeat` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 7 |
| `SphereInertia` | `RigidBody3D` | `static RVec3 SphereInertia(float mass, float radius)` | `YamaEngine/Reality/RigidBody3D.cs` | 79 |
| `SpikyGradCoef` | `RealityKernels` | `static float SpikyGradCoef(float h)` | `YamaEngine/Reality/RealityMath.cs` | 38 |
| `SpikyGradFactor` | `RealityKernels` | `static float SpikyGradFactor(float r, float h, float coef)` | `YamaEngine/Reality/RealityMath.cs` | 52 |
| `Spread` | `YrReducedPoint` | `static float Spread(RVec3[] points)` | `YamaEngine/Reality/YrContactReduction.cs` | 480 |
| `Start` | `YrSweptBroadphase` | `int Start` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 26 |
| `State` | `Frame` | `readonly float[] State` | `YamaEngine/Reality/YrRollback.cs` | 15 |
| `Steel` | `RealityMaterial` | `static RealityMaterial Steel()` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 26 |
| `Step` | `DistanceConstraint` | `void Step(float dt, int substeps, int iterations, float groundY)` | `YamaEngine/Reality/XpbdSolver.cs` | 42 |
| `Step` | `PbfFluid` | `void Step(float[] px, float[] py, float[] pz,` | `YamaEngine/Reality/PbfFluid.cs` | 31 |
| `Step` | `RealityPhysicsWorld` | `void Step(float dt)` | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 35 |
| `Step` | `ThermoStructuralCoupler` | `void Step(float dt)` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 73 |
| `Step` | `YrCombustionScenario` | `YrScenarioFrame Step(float dt)` | `YamaEngine/Reality/YrCombustionScenario.cs` | 96 |
| `Step` | `YrDistributedCombustion` | `float Step(float dt)` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 190 |
| `Step` | `YrPhysicsPipeline` | `int Step(double realDt)` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 256 |
| `Step` | `YrReactionNetwork` | `float Step(float[] conc, float temperature, float dt, int substeps)` | `YamaEngine/Reality/YrReactionNet.cs` | 101 |
| `StepCount` | `YrReactionNetwork` | `int StepCount` | `YamaEngine/Reality/YrReactionNet.cs` | 48 |
| `StepFixed` | `YrPhysicsPipeline` | `void StepFixed(float dt)` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 310 |
| `StepFixedToi` | `YrPhysicsPipeline` | `void StepFixedToi(float dt)` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 271 |
| `StepWithBuoyancy` | `RealityPhysicsWorld` | `void StepWithBuoyancy(float[] px, float[] py, float[] pz,` | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 53 |
| `Stiffness` | `YrShapeMatch` | `float Stiffness` | `YamaEngine/Reality/YrShapeMatch.cs` | 22 |
| `Stoich` | `YrDistributedCombustion` | `static readonly float[] Stoich =` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 49 |
| `Stoich` | `YrReactionStep` | `float[] Stoich` | `YamaEngine/Reality/YrReactionNet.cs` | 18 |
| `Strength` | `ThermoStructuralCoupler` | `float[] Strength` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 57 |
| `StrengthAt` | `ThermoStructuralCoupler` | `float StrengthAt(int i)` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 134 |
| `StressAt` | `ThermoStructuralCoupler` | `float StressAt(int i)` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 135 |
| `Substeps` | `YrAmCaResult` | `readonly int Substeps` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 37 |
| `Substeps` | `YrAmIntegrator` | `int Substeps` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 111 |
| `Substeps` | `YrSecantResult` | `readonly int Substeps` | `YamaEngine/Reality/YrSecantCa.cs` | 43 |
| `Supply` | `ConservationLedger` | `void Supply(double mass, string element, double energy, RVec3 momentum)` | `YamaEngine/Reality/ConservationLedger.cs` | 24 |
| `Surface` | `YrPhysicsPipeline` | `YrSurface Surface` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 73 |
| `SurfaceVelocity` | `YrFluidRigid` | `static RVec3 SurfaceVelocity(RigidBody3D body, RVec3 worldPoint)` | `YamaEngine/Reality/YrFluidRigid.cs` | 13 |
| `SweptBox` | `YrSweptBroadphase` | `static YrAabb SweptBox(in YrObb o, RVec3 velocity, float omega, float dt)` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 71 |
| `SweptSpherePlane` | `ContinuousCollision` | `static float SweptSpherePlane(RVec3 p0, RVec3 velocity, float radius,` | `YamaEngine/Reality/ContinuousCollision.cs` | 12 |
| `SweptSphereSphere` | `ContinuousCollision` | `static float SweptSphereSphere(RVec3 p0, RVec3 v0, float r0,` | `YamaEngine/Reality/ContinuousCollision.cs` | 27 |
| `T` | `YrAmState` | `float T` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 46 |
| `T2` | `RefFace` | `readonly RVec3 T1, T2` | `YamaEngine/Reality/YrFaceClipping.cs` | 60 |
| `TangentBasis` | `YrReducedPoint` | `static void TangentBasis(RVec3 normal, out RVec3 n,` | `YamaEngine/Reality/YrContactReduction.cs` | 307 |
| `TangentImpulse` | `ContactFriction` | `static RVec3 TangentImpulse(RVec3 relativeVelocity, RVec3 normal,` | `YamaEngine/Reality/ContactFriction.cs` | 24 |
| `TangentLambda1` | `YrContact` | `float TangentLambda1` | `YamaEngine/Reality/YrContactSolver.cs` | 16 |
| `TangentLambda2` | `YrContact` | `float TangentLambda2` | `YamaEngine/Reality/YrContactSolver.cs` | 17 |
| `TangentialConeScale` | `YrContactEffectiveMass` | `static float TangentialConeScale(in YrContactMass m, RVec3 point,` | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 80 |
| `TargetNormalVelocity` | `YrContact` | `float TargetNormalVelocity` | `YamaEngine/Reality/YrContactSolver.cs` | 19 |
| `Temperature` | `ThermoStructuralCoupler` | `float[] Temperature` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 56 |
| `Temperature` | `YrDistributedCombustion` | `float[] Temperature` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 142 |
| `TetrahedronCount` | `YrVolumeConstraint` | `int TetrahedronCount` | `YamaEngine/Reality/YrVolumeConstraint.cs` | 19 |
| `Thermal` | `RealityPhysicsWorld` | `ThermoStructuralCoupler Thermal` | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 29 |
| `Thermal` | `YrCombustionScenario` | `ThermoStructuralCoupler Thermal` | `YamaEngine/Reality/YrCombustionScenario.cs` | 93 |
| `ThermalStress` | `ThermoStructuralCoupler` | `float[] ThermalStress` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 58 |
| `ThermoStructuralCoupler` | `ThermoStructuralCoupler` | `ThermoStructuralCoupler(RealityMaterial material, ConservationLedger ledger)` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 49 |
| `Tick` | `Frame` | `readonly long Tick` | `YamaEngine/Reality/YrRollback.cs` | 14 |
| `Tick` | `RealityPhysicsWorld` | `int Tick` | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 33 |
| `Tick` | `YrCombustionScenario` | `int Tick` | `YamaEngine/Reality/YrCombustionScenario.cs` | 90 |
| `Tick` | `YrDistributedCombustion` | `int Tick` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 140 |
| `Tick` | `YrFixedClock` | `long Tick` | `YamaEngine/Reality/YrFixedClock.cs` | 25 |
| `Tick` | `YrFrameStats` | `readonly long Tick` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 7 |
| `Tick` | `YrPhysicsPipeline` | `long Tick` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 65 |
| `Tick` | `YrScenarioFrame` | `readonly int Tick` | `YamaEngine/Reality/YrCombustionScenario.cs` | 7 |
| `TimeOfImpactClamped` | `ContinuousCollision` | `static float TimeOfImpactClamped(float toi, float dt)` | `YamaEngine/Reality/ContinuousCollision.cs` | 46 |
| `Toi` | `YrAmCaResult` | `readonly float Toi` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 33 |
| `Toi` | `YrCaResult` | `readonly float Toi` | `YamaEngine/Reality/YrConservativeAdvancement.cs` | 33 |
| `Toi` | `YrFullCaResult` | `readonly float Toi` | `YamaEngine/Reality/YrFullRotationalCa.cs` | 42 |
| `Toi` | `YrSecantResult` | `readonly float Toi` | `YamaEngine/Reality/YrSecantCa.cs` | 39 |
| `Toi` | `YrToiStepInfo` | `readonly float Toi` | `YamaEngine/Reality/YrToiAdvance.cs` | 9 |
| `ToiMaxSubsteps` | `YrPhysicsPipeline` | `int ToiMaxSubsteps` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 150 |
| `ToiSlop` | `YrToiAdvance` | `const float ToiSlop = 1e-3f` | `YamaEngine/Reality/YrToiAdvance.cs` | 29 |
| `TotalAngularMomentum` | `YrContactSolver` | `static RVec3 TotalAngularMomentum(RigidBody3D[] bodies)` | `YamaEngine/Reality/YrContactSolver.cs` | 533 |
| `TotalHeatReleased` | `YrDistributedCombustion` | `float TotalHeatReleased` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 143 |
| `TotalIterations` | `YrGlobalBlockTrace` | `readonly int TotalIterations` | `YamaEngine/Reality/YrContactSolver.cs` | 57 |
| `TotalKineticEnergy` | `DistanceConstraint` | `float TotalKineticEnergy()` | `YamaEngine/Reality/XpbdSolver.cs` | 103 |
| `TotalLinearMomentum` | `YrContactSolver` | `static RVec3 TotalLinearMomentum(RigidBody3D[] bodies)` | `YamaEngine/Reality/YrContactSolver.cs` | 547 |
| `TotalSteps` | `YrCoupledSolveTrace` | `readonly int TotalSteps` | `YamaEngine/Reality/YrContactSolver.cs` | 37 |
| `TotalVolume` | `YrVolumeConstraint` | `float TotalVolume(float[] px, float[] py, float[] pz)` | `YamaEngine/Reality/YrVolumeConstraint.cs` | 47 |
| `Trace` | `YrMat3` | `float Trace()` | `YamaEngine/Reality/YrMat3.cs` | 36 |
| `Translate` | `YrSweptBroadphase` | `static YrAabb Translate(in YrAabb b, RVec3 d)` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 61 |
| `Transpose` | `YrMat3` | `YrMat3 Transpose()` | `YamaEngine/Reality/YrMat3.cs` | 29 |
| `TryGet` | `Frame` | `bool TryGet(long tick, out float[] state)` | `YamaEngine/Reality/YrRollback.cs` | 56 |
| `TryInverse` | `YrMat3` | `bool TryInverse(out YrMat3 inv)` | `YamaEngine/Reality/YrMat3.cs` | 47 |
| `TrySolve` | `YrBlockLinearSolvers` | `static float[] TrySolve(YrBlockSolveMode mode,` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 298 |
| `TrySolve` | `YrContactMassMatrix3x3` | `static bool TrySolve(in YrMat3Sym k, RVec3 b, out RVec3 x)` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 140 |
| `Uniform` | `YrContactMass` | `static YrContactMass Uniform(float invMass, RVec3 invInertia,` | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 27 |
| `Union` | `YrSweptBroadphase` | `static YrAabb Union(in YrAabb a, in YrAabb b)` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 54 |
| `Update` | `YrDynNode` | `int Update(int body, in YrAabb box)` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 192 |
| `Update` | `YrIslandSolver` | `void Update(float[] vx, float[] vy, float[] vz,` | `YamaEngine/Reality/YrIsland.cs` | 68 |
| `UseAngularInflation` | `YrToiAdvance` | `bool UseAngularInflation` | `YamaEngine/Reality/YrToiAdvance.cs` | 33 |
| `UseAngularMomentumCa` | `YrPhysicsPipeline` | `bool UseAngularMomentumCa` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 180 |
| `UseAngularMomentumCa` | `YrToiAdvance` | `bool UseAngularMomentumCa` | `YamaEngine/Reality/YrToiAdvance.cs` | 48 |
| `UseAngularSweep` | `YrPhysicsPipeline` | `bool UseAngularSweep` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 157 |
| `UseBvhCcdPairs` | `YrPhysicsPipeline` | `bool UseBvhCcdPairs` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 155 |
| `UseCoupledMassMatrix` | `YrContactSolver` | `bool UseCoupledMassMatrix` | `YamaEngine/Reality/YrContactSolver.cs` | 121 |
| `UseCoupledMassMatrix` | `YrPhysicsPipeline` | `bool UseCoupledMassMatrix` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 81 |
| `UseCoupledMassReduction` | `YrNarrowPhase` | `bool UseCoupledMassReduction` | `YamaEngine/Reality/YrNarrowPhase.cs` | 57 |
| `UseCoupledMassReduction` | `YrPhysicsPipeline` | `bool UseCoupledMassReduction` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 89 |
| `UseDynamicTree` | `YrPhysicsPipeline` | `bool UseDynamicTree` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 217 |
| `UseExactCa` | `YrPhysicsPipeline` | `bool UseExactCa` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 162 |
| `UseExactCa` | `YrToiAdvance` | `bool UseExactCa` | `YamaEngine/Reality/YrToiAdvance.cs` | 38 |
| `UseFaceClipping` | `YrNarrowPhase` | `bool UseFaceClipping` | `YamaEngine/Reality/YrNarrowPhase.cs` | 38 |
| `UseFaceClipping` | `YrPhysicsPipeline` | `bool UseFaceClipping` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 201 |
| `UseFullRotationalCa` | `YrPhysicsPipeline` | `bool UseFullRotationalCa` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 171 |
| `UseFullRotationalCa` | `YrToiAdvance` | `bool UseFullRotationalCa` | `YamaEngine/Reality/YrToiAdvance.cs` | 43 |
| `UseGlobalBlockSolve` | `YrContactSolver` | `bool UseGlobalBlockSolve` | `YamaEngine/Reality/YrContactSolver.cs` | 79 |
| `UseGlobalBlockSolve` | `YrPhysicsPipeline` | `bool UseGlobalBlockSolve` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 99 |
| `UseMultiFace` | `YrNarrowPhase` | `bool UseMultiFace` | `YamaEngine/Reality/YrNarrowPhase.cs` | 49 |
| `UseMultiFace` | `YrPhysicsPipeline` | `bool UseMultiFace` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 195 |
| `UsePointWarmCache` | `YrNarrowPhase` | `bool UsePointWarmCache` | `YamaEngine/Reality/YrNarrowPhase.cs` | 44 |
| `UsePointWarmCache` | `YrPhysicsPipeline` | `bool UsePointWarmCache` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 210 |
| `UseSecantCa` | `YrPhysicsPipeline` | `bool UseSecantCa` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 189 |
| `UseSecantCa` | `YrToiAdvance` | `bool UseSecantCa` | `YamaEngine/Reality/YrToiAdvance.cs` | 53 |
| `UseToiSubsteps` | `YrPhysicsPipeline` | `bool UseToiSubsteps` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 149 |
| `UsedFallback` | `YrBlockLinearTrace` | `readonly bool UsedFallback` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 27 |
| `Velocity` | `Particle` | `RVec3 Velocity` | `YamaEngine/Reality/XpbdSolver.cs` | 16 |
| `VerifyDeterministic` | `Frame` | `static bool VerifyDeterministic(` | `YamaEngine/Reality/YrRollback.cs` | 84 |
| `Volume` | `YrVolumeConstraint` | `float Volume(int t, float[] px, float[] py, float[] pz)` | `YamaEngine/Reality/YrVolumeConstraint.cs` | 36 |
| `VorticityConfinement` | `ThermoFluidCoupler` | `static void VorticityConfinement(float[] vx, float[] vy, float[] vz,` | `YamaEngine/Reality/ThermoFluidCoupler.cs` | 85 |
| `W` | `RQuat` | `readonly float X, Y, Z, W` | `YamaEngine/Reality/RigidBody3D.cs` | 7 |
| `Wake` | `YrIslandSolver` | `void Wake(int particle)` | `YamaEngine/Reality/YrIsland.cs` | 90 |
| `WeightedContactRow` | `YrContactEffectiveMass` | `static float[] WeightedContactRow(in YrContactMass m,` | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 114 |
| `Wood` | `RealityMaterial` | `static RealityMaterial Wood()` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 28 |
| `WorldInvInertiaApply` | `RigidBody3D` | `RVec3 WorldInvInertiaApply(RVec3 worldVector)` | `YamaEngine/Reality/RigidBody3D.cs` | 113 |
| `WrenchIndependence` | `YrReducedPoint` | `static float WrenchIndependence(RVec3[] points, RVec3 normal, RVec3 center)` | `YamaEngine/Reality/YrContactReduction.cs` | 211 |
| `Xpbd` | `RealityPhysicsWorld` | `XpbdSolver Xpbd` | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 27 |
| `XsphViscosity` | `PbfFluid` | `float XsphViscosity` | `YamaEngine/Reality/PbfFluid.cs` | 28 |
| `YieldStrength` | `RealityMaterial` | `readonly float YieldStrength` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 11 |
| `YoungModulus` | `RealityMaterial` | `readonly float YoungModulus` | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 10 |
| `YrAabb` | `YrAabb` | `YrAabb(RVec3 min, RVec3 max)` | `YamaEngine/Reality/YrBroadPhase.cs` | 9 |
| `YrAmCaResult` | `YrAmCaResult` | `YrAmCaResult(float toi, int iterations, bool converged,` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 38 |
| `YrAmIntegrator` | `YrAmIntegrator` | `YrAmIntegrator(in YrObb a, RVec3 va, RVec3 La, RVec3 invIa,` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 113 |
| `YrAmState` | `YrAmState` | `YrAmState(RQuat q0)` | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 48 |
| `YrBlockLinearTrace` | `YrBlockLinearTrace` | `YrBlockLinearTrace(YrBlockSolveMode mode, int iters,` | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 29 |
| `YrCaResult` | `YrCaResult` | `YrCaResult(float toi, int iterations, bool converged, float residual)` | `YamaEngine/Reality/YrConservativeAdvancement.cs` | 37 |
| `YrClippedPoint` | `YrClippedPoint` | `YrClippedPoint(RVec3 point, int id)` | `YamaEngine/Reality/YrFaceClipping.cs` | 41 |
| `YrCombustionScenario` | `YrCombustionScenario` | `YrCombustionScenario(int cells, float ambientTemperature,` | `YamaEngine/Reality/YrCombustionScenario.cs` | 46 |
| `YrContactMass` | `YrContactMass` | `YrContactMass(float invMassA, float invMassB,` | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 16 |
| `YrCoupledSolveTrace` | `YrCoupledSolveTrace` | `YrCoupledSolveTrace(int total, int coupled, int fallback,` | `YamaEngine/Reality/YrContactSolver.cs` | 43 |
| `YrDistributedCombustion` | `YrDistributedCombustion` | `YrDistributedCombustion(` | `YamaEngine/Reality/YrDistributedCombustion.cs` | 74 |
| `YrDynamicAabbTree` | `YrDynNode` | `YrDynamicAabbTree(int capacity = 64)` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 39 |
| `YrFixedClock` | `YrFixedClock` | `YrFixedClock(double fixedDt = 1.0 / 60.0, int maxSubSteps = 8)` | `YamaEngine/Reality/YrFixedClock.cs` | 17 |
| `YrFrameStats` | `YrFrameStats` | `YrFrameStats(long tick, int broad, int hit, int pts, int islands,` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 14 |
| `YrFullCaResult` | `YrFullCaResult` | `YrFullCaResult(float toi, int iterations, bool converged, float residual)` | `YamaEngine/Reality/YrFullRotationalCa.cs` | 46 |
| `YrGlobalBlockTrace` | `YrGlobalBlockTrace` | `YrGlobalBlockTrace(int groups, int maxPts, int iters,` | `YamaEngine/Reality/YrContactSolver.cs` | 62 |
| `YrMat3` | `YrMat3` | `YrMat3(float m00, float m01, float m02,` | `YamaEngine/Reality/YrMat3.cs` | 8 |
| `YrMat3Full` | `YrMat3Full` | `YrMat3Full(float a00, float a01, float a02,` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 26 |
| `YrMat3Sym` | `YrMat3Sym` | `YrMat3Sym(float m00, float m01, float m02,` | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 8 |
| `YrObb` | `YrObb` | `YrObb(RVec3 center, RQuat orientation, RVec3 halfExtents)` | `YamaEngine/Reality/YrConvex.cs` | 10 |
| `YrPhysicsPipeline` | `YrPhysicsPipeline` | `YrPhysicsPipeline(RigidBody3D[] bodies, RVec3[] halfExtents)` | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 46 |
| `YrReactionNetwork` | `YrReactionNetwork` | `YrReactionNetwork(YrSpecies[] species, YrReactionStep[] steps, ConservationLedger ledger)` | `YamaEngine/Reality/YrReactionNet.cs` | 40 |
| `YrReducedPoint` | `YrReducedPoint` | `YrReducedPoint(RVec3 point, int id, float depth)` | `YamaEngine/Reality/YrContactReduction.cs` | 22 |
| `YrSatHit` | `YrSatHit` | `YrSatHit(bool hit, RVec3 normal, float depth, RVec3 point)` | `YamaEngine/Reality/YrConvex.cs` | 23 |
| `YrScenarioFrame` | `YrScenarioFrame` | `YrScenarioFrame(int tick, float peak, float burned, int broken, double residual)` | `YamaEngine/Reality/YrCombustionScenario.cs` | 12 |
| `YrSecantResult` | `YrSecantResult` | `YrSecantResult(float toi, int iterations, bool converged,` | `YamaEngine/Reality/YrSecantCa.cs` | 46 |
| `YrSurface` | `YrSurface` | `YrSurface(float restitution, float frictionStatic, float frictionDynamic)` | `YamaEngine/Reality/YrNarrowPhase.cs` | 10 |
| `YrToiStepInfo` | `YrToiStepInfo` | `YrToiStepInfo(float span, int contacts, float toi)` | `YamaEngine/Reality/YrToiAdvance.cs` | 10 |
| `Z` | `RVec3` | `readonly float X, Y, Z` | `YamaEngine/Reality/RealityMath.cs` | 7 |
| `Zero` | `RVec3` | `static RVec3 Zero` | `YamaEngine/Reality/RealityMath.cs` | 9 |
| `Zero` | `YrMat3` | `static YrMat3 Zero` | `YamaEngine/Reality/YrMat3.cs` | 14 |
| `a` | `RVec3` | `static RVec3 operator *(float s, RVec3 a)` | `YamaEngine/Reality/RealityMath.cs` | 13 |
| `a` | `RVec3` | `static RVec3 operator -(RVec3 a)` | `YamaEngine/Reality/RealityMath.cs` | 14 |
| `a` | `YrMat3` | `static YrMat3 operator *(float s, YrMat3 a)` | `YamaEngine/Reality/YrMat3.cs` | 27 |
| `b` | `RQuat` | `static RQuat operator *(RQuat a, RQuat b)` | `YamaEngine/Reality/RigidBody3D.cs` | 25 |
| `b` | `RVec3` | `static RVec3 operator +(RVec3 a, RVec3 b)` | `YamaEngine/Reality/RealityMath.cs` | 10 |
| `b` | `RVec3` | `static RVec3 operator -(RVec3 a, RVec3 b)` | `YamaEngine/Reality/RealityMath.cs` | 11 |
| `b` | `YrMat3` | `static YrMat3 operator +(YrMat3 a, YrMat3 b)` | `YamaEngine/Reality/YrMat3.cs` | 16 |
| `b` | `YrMat3` | `static YrMat3 operator -(YrMat3 a, YrMat3 b)` | `YamaEngine/Reality/YrMat3.cs` | 20 |
| `b` | `YrSatHit` | `readonly RVec3 Normal;   // 从 a 指向 b` | `YamaEngine/Reality/YrConvex.cs` | 20 |
| `s` | `RVec3` | `static RVec3 operator *(RVec3 a, float s)` | `YamaEngine/Reality/RealityMath.cs` | 12 |
| `s` | `YrMat3` | `static YrMat3 operator *(YrMat3 a, float s)` | `YamaEngine/Reality/YrMat3.cs` | 24 |
| `static` | `NativeKernel` | `static (int[] offsets, int[] indices) BuildNeighborCsr(` | `YamaEngine/Reality/NativeKernel.cs` | 118 |
| `static` | `YrBroadPhase` | `static (int, int)[] SweepAndPrune(YrObb[] obbs)` | `YamaEngine/Reality/YrBroadPhase.cs` | 96 |
| `static` | `YrContactSolver` | `static (RVec3 T1, RVec3 T2) Basis(RVec3 normal)` | `YamaEngine/Reality/YrContactSolver.cs` | 148 |
| `static` | `YrContactSolver` | `static (RVec3 T1, RVec3 T2) BasisFromAxis(RVec3 axis)` | `YamaEngine/Reality/YrContactSolver.cs` | 158 |
| `static` | `YrNarrowPhase` | `static (RVec3[] Points, int[] Ids) ReducePointsByCoupledMass(` | `YamaEngine/Reality/YrNarrowPhase.cs` | 65 |
| `static` | `YrSweptBroadphase` | `static (int, int)[] SweptPairs(YrObb[] obbs, RigidBody3D[] bodies, float dt)` | `YamaEngine/Reality/YrSweptBroadphase.cs` | 196 |
| `世界系` | `RigidBody3D` | `RVec3 AngularMomentum;      // 世界系` | `YamaEngine/Reality/RigidBody3D.cs` | 65 |
| `使用` | `YrJoint` | `RVec3 Axis;          // 世界系轴，Slider/Hinge 使用` | `YamaEngine/Reality/YrJoint.cs` | 20 |
| `叶` | `YrDynNode` | `int Height;    // 叶 = 0` | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 29 |
| `改用位置投影` | `YrJoint` | `float Beta;          // 速度级位置偏差，默认 0（改用位置投影）` | `YamaEngine/Reality/YrJoint.cs` | 22 |
