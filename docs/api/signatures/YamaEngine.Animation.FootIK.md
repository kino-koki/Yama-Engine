# 签名倒排索引 · `YamaEngine.Animation.FootIK`

> 56 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 56 |
| 不同成员名 | 51 |
| 涉及类型 | 9 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AddKey` | `FootIKWeightCurve` | `void AddKey(float speed, float weight)` | `YamaEngine/Animation/FootIKSystem.cs` | 311 |
| `AddLeg` | `FootIKSolver` | `FootIKLeg AddLeg(FootIKLegSetup setup)` | `YamaEngine/Animation/FootIKSystem.cs` | 415 |
| `AlignFootToNormal` | `FootIKSolver` | `bool AlignFootToNormal` | `YamaEngine/Animation/FootIKSystem.cs` | 387 |
| `CalfIndex` | `FootIKLegSetup` | `int CalfIndex` | `YamaEngine/Animation/FootIKSystem.cs` | 265 |
| `CurrentWeight` | `FootIKLeg` | `float CurrentWeight` | `YamaEngine/Animation/FootIKSystem.cs` | 281 |
| `DefaultLocomotion` | `FootIKWeightCurve` | `static FootIKWeightCurve DefaultLocomotion()` | `YamaEngine/Animation/FootIKSystem.cs` | 335 |
| `Distance` | `GroundProbeResult` | `float Distance` | `YamaEngine/Animation/FootIKSystem.cs` | 40 |
| `EnableHipAdjustment` | `FootIKSolver` | `bool EnableHipAdjustment` | `YamaEngine/Animation/FootIKSystem.cs` | 396 |
| `Evaluate` | `FootIKWeightCurve` | `float Evaluate(float speed)` | `YamaEngine/Animation/FootIKSystem.cs` | 317 |
| `FootForwardAxis` | `FootIKSolver` | `Vector3 FootForwardAxis` | `YamaEngine/Animation/FootIKSystem.cs` | 393 |
| `FootIKSolver` | `FootIKSolver` | `FootIKSolver()` | `YamaEngine/Animation/FootIKSystem.cs` | 412 |
| `FootIndex` | `FootIKLegSetup` | `int FootIndex` | `YamaEngine/Animation/FootIKSystem.cs` | 266 |
| `FootOffset` | `FootIKLeg` | `float FootOffset` | `YamaEngine/Animation/FootIKSystem.cs` | 299 |
| `FootOffset` | `FootIKSolver` | `float FootOffset` | `YamaEngine/Animation/FootIKSystem.cs` | 372 |
| `FuncGroundProbe` | `FuncGroundProbe` | `FuncGroundProbe(Func<Vector3, Vector3, float, GroundProbeResult> trace)` | `YamaEngine/Animation/FootIKSystem.cs` | 90 |
| `GetWorldPosition` | `FootRigMath` | `static Vector3 GetWorldPosition(Matrix4x4[] world, int index)` | `YamaEngine/Animation/FootIKSystem.cs` | 105 |
| `GetWorldRotation` | `FootRigMath` | `static Quaternion GetWorldRotation(Skeleton skeleton, SkeletonPose pose, int index)` | `YamaEngine/Animation/FootIKSystem.cs` | 109 |
| `GroundHeight` | `FlatGroundProbe` | `float GroundHeight` | `YamaEngine/Animation/FootIKSystem.cs` | 63 |
| `GroundProbe` | `FootIKSolver` | `IGroundProbe? GroundProbe` | `YamaEngine/Animation/FootIKSystem.cs` | 360 |
| `Grounded` | `FootIKLeg` | `bool Grounded` | `YamaEngine/Animation/FootIKSystem.cs` | 293 |
| `HipAdjustWeight` | `FootIKSolver` | `float HipAdjustWeight` | `YamaEngine/Animation/FootIKSystem.cs` | 402 |
| `HipBoneIndex` | `FootIKSolver` | `int HipBoneIndex` | `YamaEngine/Animation/FootIKSystem.cs` | 399 |
| `HipLerpSpeed` | `FootIKSolver` | `float HipLerpSpeed` | `YamaEngine/Animation/FootIKSystem.cs` | 405 |
| `Hit` | `GroundProbeResult` | `bool Hit` | `YamaEngine/Animation/FootIKSystem.cs` | 34 |
| `Initialized` | `FootIKLeg` | `bool Initialized` | `YamaEngine/Animation/FootIKSystem.cs` | 290 |
| `IsValid` | `FlatGroundProbe` | `bool IsValid` | `YamaEngine/Animation/FootIKSystem.cs` | 65 |
| `IsValid` | `FootIKLegSetup` | `bool IsValid` | `YamaEngine/Animation/FootIKSystem.cs` | 268 |
| `IsValid` | `FuncGroundProbe` | `bool IsValid` | `YamaEngine/Animation/FootIKSystem.cs` | 88 |
| `KneeForwardBias` | `FootIKLeg` | `float KneeForwardBias` | `YamaEngine/Animation/FootIKSystem.cs` | 296 |
| `Legs` | `FootIKSolver` | `List<FootIKLeg> Legs` | `YamaEngine/Animation/FootIKSystem.cs` | 357 |
| `MaintainFootRotation` | `FootIKSolver` | `bool MaintainFootRotation` | `YamaEngine/Animation/FootIKSystem.cs` | 390 |
| `Miss` | `GroundProbeResult` | `static GroundProbeResult Miss` | `YamaEngine/Animation/FootIKSystem.cs` | 42 |
| `Normal` | `GroundProbeResult` | `Vector3 Normal` | `YamaEngine/Animation/FootIKSystem.cs` | 38 |
| `NormalLerpSpeed` | `FootIKSolver` | `float NormalLerpSpeed` | `YamaEngine/Animation/FootIKSystem.cs` | 384 |
| `Point` | `GroundProbeResult` | `Vector3 Point` | `YamaEngine/Animation/FootIKSystem.cs` | 36 |
| `PositionLerpSpeed` | `FootIKSolver` | `float PositionLerpSpeed` | `YamaEngine/Animation/FootIKSystem.cs` | 381 |
| `ProbeDistance` | `FootIKSolver` | `float ProbeDistance` | `YamaEngine/Animation/FootIKSystem.cs` | 369 |
| `ProbeStartHeight` | `FootIKSolver` | `float ProbeStartHeight` | `YamaEngine/Animation/FootIKSystem.cs` | 366 |
| `RotationFromTo` | `FootRigMath` | `static Quaternion RotationFromTo(Vector3 from, Vector3 to)` | `YamaEngine/Animation/FootIKSystem.cs` | 132 |
| `SetLocomotion` | `FootIKSolver` | `void SetLocomotion(float speed, bool grounded)` | `YamaEngine/Animation/FootIKSystem.cs` | 425 |
| `SetWorldRotation` | `FootRigMath` | `static void SetWorldRotation(Skeleton skeleton, SkeletonPose pose, int index, Quaternion worldRot)` | `YamaEngine/Animation/FootIKSystem.cs` | 122 |
| `Setup` | `FootIKLeg` | `FootIKLegSetup Setup` | `YamaEngine/Animation/FootIKSystem.cs` | 275 |
| `SmoothedFootPosition` | `FootIKLeg` | `Vector3 SmoothedFootPosition` | `YamaEngine/Animation/FootIKSystem.cs` | 284 |
| `SmoothedNormal` | `FootIKLeg` | `Vector3 SmoothedNormal` | `YamaEngine/Animation/FootIKSystem.cs` | 287 |
| `Solve` | `FootIKSolver` | `void Solve(Skeleton skeleton, SkeletonPose pose, float deltaTime)` | `YamaEngine/Animation/FootIKSystem.cs` | 441 |
| `Solve` | `TwoBoneIK` | `static void Solve(` | `YamaEngine/Animation/FootIKSystem.cs` | 175 |
| `TargetWeight` | `FootIKLeg` | `float TargetWeight` | `YamaEngine/Animation/FootIKSystem.cs` | 278 |
| `ThighIndex` | `FootIKLegSetup` | `int ThighIndex` | `YamaEngine/Animation/FootIKSystem.cs` | 264 |
| `ToeIndex` | `FootIKLegSetup` | `int ToeIndex` | `YamaEngine/Animation/FootIKSystem.cs` | 267 |
| `TotalWeight` | `FootIKSolver` | `float TotalWeight` | `YamaEngine/Animation/FootIKSystem.cs` | 375 |
| `Trace` | `FlatGroundProbe` | `GroundProbeResult Trace(Vector3 origin, Vector3 direction, float maxDistance)` | `YamaEngine/Animation/FootIKSystem.cs` | 67 |
| `Trace` | `FuncGroundProbe` | `GroundProbeResult Trace(Vector3 origin, Vector3 direction, float maxDistance)` | `YamaEngine/Animation/FootIKSystem.cs` | 95 |
| `Up` | `FlatGroundProbe` | `Vector3 Up` | `YamaEngine/Animation/FootIKSystem.cs` | 64 |
| `UpVector` | `FootIKSolver` | `Vector3 UpVector` | `YamaEngine/Animation/FootIKSystem.cs` | 363 |
| `WeightCurve` | `FootIKSolver` | `FootIKWeightCurve? WeightCurve` | `YamaEngine/Animation/FootIKSystem.cs` | 408 |
| `WeightLerpSpeed` | `FootIKSolver` | `float WeightLerpSpeed` | `YamaEngine/Animation/FootIKSystem.cs` | 378 |
