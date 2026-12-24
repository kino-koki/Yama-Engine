# 签名倒排索引 · `YamaEngine.Animation.FullBodyIKSystem`

> 45 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 45 |
| 不同成员名 | 39 |
| 涉及类型 | 9 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `1` | `FootPlacementState` | `float Phase;                // 步态相位 [0..1]` | `YamaEngine/Animation/FullBodyIK.cs` | 245 |
| `AddFoot` | `FootPlacementSystem` | `FootPlacementState AddFoot(int footBoneIndex, Vector3 homePosition)` | `YamaEngine/Animation/FullBodyIK.cs` | 270 |
| `BoneIndices` | `FullBodyIKChain` | `int[] BoneIndices = Array.Empty<int>()` | `YamaEngine/Animation/FullBodyIK.cs` | 26 |
| `CalfIndex` | `FootLockTrack` | `int CalfIndex = -1` | `YamaEngine/Animation/FullBodyIK.cs` | 169 |
| `Chains` | `FullBodyIKSolver` | `List<FullBodyIKChain> Chains` | `YamaEngine/Animation/FullBodyIK.cs` | 47 |
| `Damping` | `FullBodyIKSolver` | `float Damping = 0.001f` | `YamaEngine/Animation/FullBodyIK.cs` | 50 |
| `ExtractRotation` | `IKMath` | `static Quaternion ExtractRotation(Matrix4x4 m)` | `YamaEngine/Animation/FullBodyIK.cs` | 356 |
| `Feet` | `FootPlacementSystem` | `List<FootPlacementState> Feet` | `YamaEngine/Animation/FullBodyIK.cs` | 254 |
| `FootBoneIndex` | `FootLockTrack` | `int FootBoneIndex = -1` | `YamaEngine/Animation/FullBodyIK.cs` | 166 |
| `FootBoneIndex` | `FootPlacementState` | `int FootBoneIndex = -1` | `YamaEngine/Animation/FullBodyIK.cs` | 240 |
| `FootLockKey` | `FootLockKey` | `FootLockKey()` | `YamaEngine/Animation/FullBodyIK.cs` | 159 |
| `FootLockKey` | `FootLockKey` | `FootLockKey(float time, bool locked)` | `YamaEngine/Animation/FullBodyIK.cs` | 160 |
| `Forward` | `FootPlacementSystem` | `Vector3 Forward = Vector3.UnitZ` | `YamaEngine/Animation/FullBodyIK.cs` | 264 |
| `GetPhase` | `FootPlacementSystem` | `float GetPhase(int footIndex)` | `YamaEngine/Animation/FullBodyIK.cs` | 306 |
| `HasKeys` | `FootLockTrack` | `bool HasKeys` | `YamaEngine/Animation/FullBodyIK.cs` | 185 |
| `IsLockedAt` | `FootLockTrack` | `bool IsLockedAt(float time)` | `YamaEngine/Animation/FullBodyIK.cs` | 173 |
| `IsValid` | `FullBodyIKChain` | `bool IsValid` | `YamaEngine/Animation/FullBodyIK.cs` | 38 |
| `Iterations` | `FootLockSystem` | `int Iterations = 16` | `YamaEngine/Animation/FullBodyIK.cs` | 197 |
| `Iterations` | `FullBodyIKChain` | `int Iterations = 8` | `YamaEngine/Animation/FullBodyIK.cs` | 36 |
| `LiftHeight` | `FootPlacementSystem` | `float LiftHeight = 0.1f` | `YamaEngine/Animation/FullBodyIK.cs` | 260 |
| `Locked` | `FootLockKey` | `bool Locked` | `YamaEngine/Animation/FullBodyIK.cs` | 158 |
| `LockedWorldPosition` | `FootLockTrack` | `Vector3 LockedWorldPosition` | `YamaEngine/Animation/FullBodyIK.cs` | 172 |
| `MaxPasses` | `FullBodyIKSolver` | `int MaxPasses = 4` | `YamaEngine/Animation/FullBodyIK.cs` | 49 |
| `PoleVector` | `FullBodyIKChain` | `Vector3 PoleVector = Vector3.Zero` | `YamaEngine/Animation/FullBodyIK.cs` | 30 |
| `Priority` | `FullBodyIKChain` | `int Priority = 0` | `YamaEngine/Animation/FullBodyIK.cs` | 34 |
| `RotationFromTo` | `IKMath` | `static Quaternion RotationFromTo(Vector3 from, Vector3 to)` | `YamaEngine/Animation/FullBodyIK.cs` | 362 |
| `Solve` | `FootLockSystem` | `void Solve(YamaEngine.Skinning.Skeleton skeleton, YamaEngine.Skinning.SkeletonPose pose, float animTime)` | `YamaEngine/Animation/FullBodyIK.cs` | 202 |
| `Solve` | `FullBodyIKSolver` | `void Solve(YamaEngine.Skinning.Skeleton skeleton, YamaEngine.Skinning.SkeletonPose pose, float deltaTime)` | `YamaEngine/Animation/FullBodyIK.cs` | 56 |
| `Solve` | `TwoBoneIK` | `static Vector3[] Solve(Vector3 rootPos, Vector3 midPos, Vector3 endPos, Vector3 target, Vector3 poleTarget)` | `YamaEngine/Animation/FullBodyIK.cs` | 312 |
| `StanceWidth` | `FootPlacementSystem` | `float StanceWidth = 0.2f` | `YamaEngine/Animation/FullBodyIK.cs` | 262 |
| `StepFrequency` | `FootPlacementSystem` | `float StepFrequency = 2f` | `YamaEngine/Animation/FullBodyIK.cs` | 256 |
| `StepLength` | `FootPlacementSystem` | `float StepLength = 0.6f` | `YamaEngine/Animation/FullBodyIK.cs` | 258 |
| `TargetPosition` | `FullBodyIKChain` | `Vector3 TargetPosition` | `YamaEngine/Animation/FullBodyIK.cs` | 28 |
| `ThighIndex` | `FootLockTrack` | `int ThighIndex = -1` | `YamaEngine/Animation/FullBodyIK.cs` | 168 |
| `Time` | `FootLockKey` | `float Time` | `YamaEngine/Animation/FullBodyIK.cs` | 157 |
| `Tracks` | `FootLockSystem` | `List<FootLockTrack> Tracks` | `YamaEngine/Animation/FullBodyIK.cs` | 193 |
| `Up` | `FootPlacementSystem` | `Vector3 Up = Vector3.UnitY` | `YamaEngine/Animation/FullBodyIK.cs` | 263 |
| `Update` | `FootPlacementSystem` | `void Update(float deltaTime, Vector3 rootWorldPosition)` | `YamaEngine/Animation/FullBodyIK.cs` | 278 |
| `Weight` | `FootLockSystem` | `float Weight = 1f` | `YamaEngine/Animation/FullBodyIK.cs` | 195 |
| `Weight` | `FullBodyIKChain` | `float Weight = 1f` | `YamaEngine/Animation/FullBodyIK.cs` | 32 |
| `new` | `FootLockTrack` | `List<FootLockKey> Keys = new()` | `YamaEngine/Animation/FullBodyIK.cs` | 170 |
| `上一目标点` | `FootPlacementState` | `Vector3 PreviousTarget;     // 上一目标点` | `YamaEngine/Animation/FullBodyIK.cs` | 243 |
| `原位` | `FootPlacementState` | `Vector3 HomePosition;       // 绑定/原位` | `YamaEngine/Animation/FullBodyIK.cs` | 241 |
| `当前目标点` | `FootPlacementState` | `Vector3 CurrentTarget;      // 当前目标点` | `YamaEngine/Animation/FullBodyIK.cs` | 242 |
| `本步已放置` | `FootPlacementState` | `bool Placed;                // 本步已放置` | `YamaEngine/Animation/FullBodyIK.cs` | 244 |
