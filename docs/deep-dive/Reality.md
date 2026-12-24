# 深度说明 · Reality

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 45 |
| 类型声明 | 80 |
| 公开/受保护成员 | 688 |
| 源码行数 | 7967 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 0 |
| 平均成员/类型 | 8.6 |

---

## 结构画像

本组共 80 个类型声明，类型形态分布：`class` 47、`struct` 31、`enum` 2。
公开/受保护成员 688 个，平均每个类型 8.6 个。
命名空间分布：`YamaEngine.Reality` 80。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Reality/YrContactSolver.cs` | 560 | 4 | 56 |
| `YamaEngine/Reality/YrContactReduction.cs` | 498 | 2 | 14 |
| `YamaEngine/Reality/YrPhysicsPipeline.cs` | 458 | 2 | 67 |
| `YamaEngine/Reality/YrFaceClipping.cs` | 401 | 3 | 22 |
| `YamaEngine/Reality/YrDynamicAabbTree.cs` | 359 | 2 | 17 |
| `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 329 | 3 | 25 |
| `YamaEngine/Reality/YrNarrowPhase.cs` | 292 | 2 | 24 |
| `YamaEngine/Reality/YrDistributedCombustion.cs` | 289 | 1 | 25 |
| `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 282 | 3 | 21 |
| `YamaEngine/Reality/NativeKernel.cs` | 235 | 1 | 11 |
| `YamaEngine/Reality/YrAngularMomentumCa.cs` | 226 | 4 | 22 |
| `YamaEngine/Reality/YrSweptBroadphase.cs` | 203 | 1 | 19 |
| `YamaEngine/Reality/YrSweptObb.cs` | 184 | 1 | 7 |
| `YamaEngine/Reality/PbfFluid.cs` | 179 | 1 | 9 |
| `YamaEngine/Reality/YrSecantCa.cs` | 175 | 2 | 14 |
| `YamaEngine/Reality/YrFullRotationalCa.cs` | 172 | 2 | 13 |
| `YamaEngine/Reality/YrContactBlockMatrix.cs` | 169 | 1 | 5 |
| `YamaEngine/Reality/YrToiAdvance.cs` | 161 | 2 | 17 |
| `YamaEngine/Reality/YrJoint.cs` | 158 | 3 | 13 |
| `YamaEngine/Reality/YrConservativeAdvancement.cs` | 157 | 2 | 12 |
| `YamaEngine/Reality/YrCombustionScenario.cs` | 152 | 2 | 14 |
| `YamaEngine/Reality/YrContactEffectiveMass.cs` | 151 | 2 | 14 |
| `YamaEngine/Reality/RigidBody3D.cs` | 148 | 2 | 26 |
| `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 137 | 2 | 24 |
| `YamaEngine/Reality/ThermoFluidCoupler.cs` | 133 | 1 | 5 |
| `YamaEngine/Reality/YrReactionNet.cs` | 133 | 3 | 19 |
| `YamaEngine/Reality/YrShapeMatch.cs` | 125 | 1 | 6 |
| `YamaEngine/Reality/YrBroadPhase.cs` | 124 | 2 | 9 |
| `YamaEngine/Reality/RealityPhysicsWorld.cs` | 119 | 1 | 14 |
| `YamaEngine/Reality/XpbdSolver.cs` | 116 | 3 | 17 |
| `YamaEngine/Reality/YrVolumeConstraint.cs` | 106 | 1 | 7 |
| `YamaEngine/Reality/YrIsland.cs` | 103 | 1 | 8 |
| `YamaEngine/Reality/YrRollback.cs` | 99 | 2 | 11 |
| `YamaEngine/Reality/ConservationLedger.cs` | 98 | 1 | 11 |
| `YamaEngine/Reality/YrConvex.cs` | 92 | 3 | 12 |
| `YamaEngine/Reality/YrMat3.cs` | 91 | 1 | 15 |
| `YamaEngine/Reality/YrFluidRigid.cs` | 74 | 1 | 5 |
| `YamaEngine/Reality/SpatialHashGrid.cs` | 71 | 1 | 4 |
| `YamaEngine/Reality/FractureModel.cs` | 65 | 1 | 8 |
| `YamaEngine/Reality/RealityMath.cs` | 62 | 2 | 19 |
| `YamaEngine/Reality/EquationOfState.cs` | 61 | 1 | 9 |
| `YamaEngine/Reality/YrContactManifold.cs` | 61 | 1 | 3 |
| `YamaEngine/Reality/YrFixedClock.cs` | 56 | 1 | 8 |
| `YamaEngine/Reality/ContactFriction.cs` | 54 | 1 | 4 |
| `YamaEngine/Reality/ContinuousCollision.cs` | 49 | 1 | 3 |

## 行数最高的十个文件

- `YamaEngine/Reality/YrContactSolver.cs` — 560 行
- `YamaEngine/Reality/YrContactReduction.cs` — 498 行
- `YamaEngine/Reality/YrPhysicsPipeline.cs` — 458 行
- `YamaEngine/Reality/YrFaceClipping.cs` — 401 行
- `YamaEngine/Reality/YrDynamicAabbTree.cs` — 359 行
- `YamaEngine/Reality/YrBlockLinearSolvers.cs` — 329 行
- `YamaEngine/Reality/YrNarrowPhase.cs` — 292 行
- `YamaEngine/Reality/YrDistributedCombustion.cs` — 289 行
- `YamaEngine/Reality/YrContactMassMatrix3x3.cs` — 282 行
- `YamaEngine/Reality/NativeKernel.cs` — 235 行

## 外部依赖面（using 命名空间，按出现次数）

本组未出现带命名空间层级的跨命名空间 using。

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Reality.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `ConservationLedger` | `class` | 11 | `YamaEngine/Reality/ConservationLedger.cs` | 8 |
| `ContactFriction` | `class` | 4 | `YamaEngine/Reality/ContactFriction.cs` | 9 |
| `ContinuousCollision` | `class` | 3 | `YamaEngine/Reality/ContinuousCollision.cs` | 9 |
| `EquationOfState` | `class` | 9 | `YamaEngine/Reality/EquationOfState.cs` | 9 |
| `FractureModel` | `class` | 8 | `YamaEngine/Reality/FractureModel.cs` | 9 |
| `NativeKernel` | `class` | 11 | `YamaEngine/Reality/NativeKernel.cs` | 12 |
| `PbfFluid` | `class` | 9 | `YamaEngine/Reality/PbfFluid.cs` | 9 |
| `RVec3` | `struct` | 13 | `YamaEngine/Reality/RealityMath.cs` | 5 |
| `RealityKernels` | `class` | 6 | `YamaEngine/Reality/RealityMath.cs` | 28 |
| `RealityPhysicsWorld` | `class` | 14 | `YamaEngine/Reality/RealityPhysicsWorld.cs` | 9 |
| `RQuat` | `struct` | 8 | `YamaEngine/Reality/RigidBody3D.cs` | 5 |
| `RigidBody3D` | `class` | 18 | `YamaEngine/Reality/RigidBody3D.cs` | 60 |
| `SpatialHashGrid` | `class` | 4 | `YamaEngine/Reality/SpatialHashGrid.cs` | 8 |
| `ThermoFluidCoupler` | `class` | 5 | `YamaEngine/Reality/ThermoFluidCoupler.cs` | 11 |
| `RealityMaterial` | `struct` | 13 | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 5 |
| `ThermoStructuralCoupler` | `class` | 11 | `YamaEngine/Reality/ThermoStructuralCoupler.cs` | 36 |
| `XpbdSolver` | `class` | 0 | `YamaEngine/Reality/XpbdSolver.cs` | 10 |
| `Particle` | `struct` | 4 | `YamaEngine/Reality/XpbdSolver.cs` | 12 |
| `DistanceConstraint` | `struct` | 13 | `YamaEngine/Reality/XpbdSolver.cs` | 20 |
| `YrAngularMomentumCa` | `class` | 3 | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 25 |
| `YrAmCaResult` | `struct` | 6 | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 31 |
| `YrAmState` | `struct` | 7 | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 44 |
| `YrAmIntegrator` | `class` | 6 | `YamaEngine/Reality/YrAngularMomentumCa.cs` | 106 |
| `YrBlockSolveMode` | `enum` | 0 | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 5 |
| `YrBlockLinearTrace` | `struct` | 10 | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 18 |
| `YrBlockLinearSolvers` | `class` | 15 | `YamaEngine/Reality/YrBlockLinearSolvers.cs` | 60 |
| `YrAabb` | `struct` | 5 | `YamaEngine/Reality/YrBroadPhase.cs` | 5 |
| `YrBroadPhase` | `class` | 4 | `YamaEngine/Reality/YrBroadPhase.cs` | 27 |
| `YrScenarioFrame` | `struct` | 6 | `YamaEngine/Reality/YrCombustionScenario.cs` | 5 |
| `YrCombustionScenario` | `class` | 8 | `YamaEngine/Reality/YrCombustionScenario.cs` | 31 |
| `YrConservativeAdvancement` | `class` | 2 | `YamaEngine/Reality/YrConservativeAdvancement.cs` | 26 |
| `YrCaResult` | `struct` | 10 | `YamaEngine/Reality/YrConservativeAdvancement.cs` | 31 |
| `YrContactBlockMatrix` | `class` | 5 | `YamaEngine/Reality/YrContactBlockMatrix.cs` | 27 |
| `YrContactMass` | `struct` | 7 | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 8 |
| `YrContactEffectiveMass` | `class` | 7 | `YamaEngine/Reality/YrContactEffectiveMass.cs` | 50 |
| `YrContactManifold` | `class` | 3 | `YamaEngine/Reality/YrContactManifold.cs` | 14 |
| `YrMat3Sym` | `struct` | 4 | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 5 |
| `YrMat3Full` | `struct` | 3 | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 23 |
| `YrContactMassMatrix3x3` | `class` | 14 | `YamaEngine/Reality/YrContactMassMatrix3x3.cs` | 56 |
| `YrContactReduction` | `class` | 0 | `YamaEngine/Reality/YrContactReduction.cs` | 15 |
| `YrReducedPoint` | `struct` | 14 | `YamaEngine/Reality/YrContactReduction.cs` | 17 |
| `YrContact` | `struct` | 13 | `YamaEngine/Reality/YrContactSolver.cs` | 5 |
| `YrCoupledSolveTrace` | `struct` | 7 | `YamaEngine/Reality/YrContactSolver.cs` | 35 |
| `YrGlobalBlockTrace` | `struct` | 8 | `YamaEngine/Reality/YrContactSolver.cs` | 53 |
| `YrContactSolver` | `class` | 28 | `YamaEngine/Reality/YrContactSolver.cs` | 69 |
| `YrObb` | `struct` | 5 | `YamaEngine/Reality/YrConvex.cs` | 5 |
| `YrSatHit` | `struct` | 6 | `YamaEngine/Reality/YrConvex.cs` | 17 |
| `YrConvex` | `class` | 1 | `YamaEngine/Reality/YrConvex.cs` | 32 |
| `YrDistributedCombustion` | `class` | 25 | `YamaEngine/Reality/YrDistributedCombustion.cs` | 24 |
| `YrDynamicAabbTree` | `class` | 0 | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 20 |
| `YrDynNode` | `struct` | 17 | `YamaEngine/Reality/YrDynamicAabbTree.cs` | 22 |
| `YrFaceClipping` | `class` | 4 | `YamaEngine/Reality/YrFaceClipping.cs` | 19 |
| `YrClippedPoint` | `struct` | 3 | `YamaEngine/Reality/YrFaceClipping.cs` | 37 |
| `RefFace` | `struct` | 15 | `YamaEngine/Reality/YrFaceClipping.cs` | 57 |
| `YrFixedClock` | `class` | 8 | `YamaEngine/Reality/YrFixedClock.cs` | 10 |
| `YrFluidRigid` | `class` | 5 | `YamaEngine/Reality/YrFluidRigid.cs` | 10 |
| `YrFullRotationalCa` | `class` | 2 | `YamaEngine/Reality/YrFullRotationalCa.cs` | 35 |
| `YrFullCaResult` | `struct` | 11 | `YamaEngine/Reality/YrFullRotationalCa.cs` | 40 |
| `YrIslandSolver` | `class` | 8 | `YamaEngine/Reality/YrIsland.cs` | 10 |
| `YrJointKind` | `enum` | 0 | `YamaEngine/Reality/YrJoint.cs` | 4 |
| `YrJoint` | `struct` | 7 | `YamaEngine/Reality/YrJoint.cs` | 14 |
| `YrJointSolver` | `class` | 6 | `YamaEngine/Reality/YrJoint.cs` | 31 |
| `YrMat3` | `struct` | 15 | `YamaEngine/Reality/YrMat3.cs` | 5 |
| `YrSurface` | `struct` | 5 | `YamaEngine/Reality/YrNarrowPhase.cs` | 5 |
| `YrNarrowPhase` | `class` | 19 | `YamaEngine/Reality/YrNarrowPhase.cs` | 23 |
| `YrFrameStats` | `struct` | 8 | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 5 |
| `YrPhysicsPipeline` | `class` | 59 | `YamaEngine/Reality/YrPhysicsPipeline.cs` | 30 |
| `YrSpecies` | `class` | 2 | `YamaEngine/Reality/YrReactionNet.cs` | 5 |
| `YrReactionStep` | `class` | 9 | `YamaEngine/Reality/YrReactionNet.cs` | 15 |
| `YrReactionNetwork` | `class` | 8 | `YamaEngine/Reality/YrReactionNet.cs` | 33 |
| `YrRollbackBuffer` | `class` | 0 | `YamaEngine/Reality/YrRollback.cs` | 10 |
| `Frame` | `struct` | 11 | `YamaEngine/Reality/YrRollback.cs` | 12 |
| `YrSecantCa` | `class` | 4 | `YamaEngine/Reality/YrSecantCa.cs` | 30 |
| `YrSecantResult` | `struct` | 10 | `YamaEngine/Reality/YrSecantCa.cs` | 37 |
| `YrShapeMatch` | `class` | 6 | `YamaEngine/Reality/YrShapeMatch.cs` | 10 |
| `YrSweptBroadphase` | `class` | 19 | `YamaEngine/Reality/YrSweptBroadphase.cs` | 16 |
| `YrSweptObb` | `class` | 7 | `YamaEngine/Reality/YrSweptObb.cs` | 17 |
| `YrToiStepInfo` | `struct` | 4 | `YamaEngine/Reality/YrToiAdvance.cs` | 5 |
| `YrToiAdvance` | `class` | 13 | `YamaEngine/Reality/YrToiAdvance.cs` | 27 |
| `YrVolumeConstraint` | `class` | 7 | `YamaEngine/Reality/YrVolumeConstraint.cs` | 12 |
