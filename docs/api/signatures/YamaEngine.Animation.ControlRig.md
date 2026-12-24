# 签名倒排索引 · `YamaEngine.Animation.ControlRig`

> 127 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 127 |
| 不同成员名 | 104 |
| 涉及类型 | 20 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AddElement` | `RigHierarchy` | `int AddElement(RigElement element)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 289 |
| `AimAxis` | `AimConstraint` | `Vector3 AimAxis = Vector3.UnitX` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 134 |
| `AimSpace` | `AimConstraint` | `RigSpace AimSpace = RigSpace.World` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 133 |
| `AimTarget` | `AimConstraint` | `int AimTarget = -1` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 132 |
| `Apply` | `AimConstraint` | `override void Apply(RigSolveContext ctx)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 139 |
| `Apply` | `IKConstraint` | `override void Apply(RigSolveContext ctx)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 196 |
| `Apply` | `ParentConstraint` | `override void Apply(RigSolveContext ctx)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 119 |
| `Apply` | `RigConstraint` | `abstract void Apply(RigSolveContext ctx)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 93 |
| `Apply` | `TransformConstraint` | `override void Apply(RigSolveContext ctx)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 171 |
| `AsBoneIndex` | `RigValue` | `int AsBoneIndex()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 72 |
| `AsBool` | `RigValue` | `bool AsBool()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 64 |
| `AsFloat` | `RigValue` | `float AsFloat()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 55 |
| `AsInt` | `RigValue` | `int AsInt()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 63 |
| `AsQuaternion` | `RigValue` | `System.Numerics.Quaternion AsQuaternion()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 66 |
| `AsString` | `RigValue` | `string AsString()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 65 |
| `AsTransform` | `RigValue` | `RigTransform AsTransform()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 42 |
| `AsVector3` | `RigValue` | `System.Numerics.Vector3 AsVector3()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 48 |
| `Blend` | `RigConstraint` | `static RigTransform Blend(RigTransform from, RigTransform to, float w)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 96 |
| `BoneIndex` | `RigValue` | `static RigValue BoneIndex(int i)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 40 |
| `Bool` | `RigValue` | `static RigValue Bool(bool b)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 37 |
| `ComputeGlobals` | `RigHierarchy` | `void ComputeGlobals(IReadOnlyList<RigTransform> locals, List<RigTransform> globals)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 315 |
| `ConnectedFromNode` | `RigPortSpec` | `string? ConnectedFromNode` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 175 |
| `ConnectedFromPort` | `RigPortSpec` | `string? ConnectedFromPort` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 176 |
| `ControlRigControl` | `ControlRigControl` | `ControlRigControl()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 134 |
| `ControlRigEvaluator` | `ControlRigEvaluator` | `ControlRigEvaluator(ControlRigAsset asset)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 366 |
| `Current` | `ControlRigControl` | `RigTransform Current = RigTransform.Identity` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 132 |
| `Data` | `RigValue` | `object? Data` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 31 |
| `Default` | `RigPortSpec` | `RigValue? Default` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 173 |
| `Elements` | `RigHierarchy` | `IReadOnlyList<RigElement> Elements` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 287 |
| `Enabled` | `RigConstraint` | `bool Enabled = true` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 88 |
| `EntryNodeId` | `ControlRigAsset` | `string EntryNodeId = ""` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 213 |
| `Evaluate` | `ControlRigEvaluator` | `void Evaluate(ControlRigAsset asset, YamaEngine.Skinning.Skeleton skeleton, YamaEngine.Skinning.SkeletonPose pose,` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 378 |
| `ExecuteNext` | `RigNodeData` | `string? ExecuteNext` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 190 |
| `FindControl` | `ControlRigAsset` | `ControlRigControl? FindControl(string name)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 217 |
| `FindCurve` | `ControlRigAsset` | `RigCurve? FindCurve(string name)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 224 |
| `FindElement` | `RigHierarchy` | `int FindElement(string name)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 295 |
| `Float` | `RigValue` | `static RigValue Float(float f)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 35 |
| `FromMatrix` | `RigTransform` | `static RigTransform FromMatrix(Matrix4x4 m)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 100 |
| `GetElement` | `RigHierarchy` | `RigElement? GetElement(string name)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 302 |
| `GetGlobal` | `ControlRigEvaluator` | `RigTransform GetGlobal(int index)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 473 |
| `GetGlobal` | `RigSolveContext` | `RigTransform GetGlobal(int index)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 56 |
| `GetParent` | `RigSolveContext` | `Func<int, int> GetParent` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 54 |
| `GetParentGlobal` | `RigSolveContext` | `RigTransform GetParentGlobal(int index)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 62 |
| `GetParentIndex` | `RigHierarchy` | `int GetParentIndex(int index)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 308 |
| `Global` | `RigElementPose` | `RigTransform Global` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 41 |
| `Hierarchy` | `ControlRigEvaluator` | `RigHierarchy Hierarchy` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 372 |
| `In` | `RigNodeData` | `RigPortSpec In(string name, RigValueType type, RigValue? def = null)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 197 |
| `InitialTransform` | `RigElement` | `RigTransform InitialTransform = RigTransform.Identity` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 125 |
| `Int` | `RigValue` | `static RigValue Int(int i)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 36 |
| `Inverse` | `RigTransform` | `RigTransform Inverse()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 106 |
| `Load` | `ControlRigAsset` | `static ControlRigAsset Load(string path)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 244 |
| `Local` | `RigElementPose` | `RigTransform Local` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 40 |
| `LocalMatrix` | `RigMath` | `static Matrix4x4 LocalMatrix(Skeleton sk, SkeletonPose pose, int idx)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 311 |
| `MaintainOffset` | `ParentConstraint` | `bool MaintainOffset = true` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 114 |
| `MaintainPosition` | `AimConstraint` | `bool MaintainPosition = true` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 135 |
| `MatchRotation` | `TransformConstraint` | `bool MatchRotation = true` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 166 |
| `MatchScale` | `TransformConstraint` | `bool MatchScale = false` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 167 |
| `MatchTranslation` | `TransformConstraint` | `bool MatchTranslation = true` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 165 |
| `Modified` | `RigSolveContext` | `List<int> Modified` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 53 |
| `Name` | `ControlRigAsset` | `string Name = "ControlRig"` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 209 |
| `Name` | `RigConstraint` | `string Name = ""` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 83 |
| `Name` | `RigCurve` | `string Name = ""` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 142 |
| `Name` | `RigElement` | `string Name = ""` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 121 |
| `Name` | `RigPortSpec` | `string Name = ""` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 170 |
| `NewGuid` | `RigNodeData` | `string Id = Guid.NewGuid().ToString("N")[..8]` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 181 |
| `Offset` | `ParentConstraint` | `RigTransform Offset = RigTransform.Identity` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 115 |
| `Out` | `RigNodeData` | `RigPortSpec Out(string name, RigValueType type)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 199 |
| `ParamB` | `RigNodeData` | `bool ParamB(string n, bool d = false)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 195 |
| `ParamF` | `RigNodeData` | `float ParamF(string n, float d = 0)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 193 |
| `ParamI` | `RigNodeData` | `int ParamI(string n, int d = 0)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 194 |
| `ParamStr` | `RigNodeData` | `string ParamStr(string n, string d = "")` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 192 |
| `ParentElement` | `ParentConstraint` | `int ParentElement = -1` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 111 |
| `ParentIndex` | `RigElement` | `int ParentIndex = -1` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 124 |
| `ParentSpace` | `ParentConstraint` | `RigSpace ParentSpace = RigSpace.Parent` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 112 |
| `PoleTarget` | `IKConstraint` | `int PoleTarget = -1` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 192 |
| `Poses` | `RigSolveContext` | `RigElementPose[] Poses` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 51 |
| `Propagate` | `RigHierarchy` | `void Propagate(int index, IReadOnlyList<RigTransform> locals, List<RigTransform> globals)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 331 |
| `Quaternion` | `RigValue` | `static RigValue Quaternion(System.Numerics.Quaternion q)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 39 |
| `Read` | `RigValueConverter` | `override RigValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 260 |
| `Reset` | `ControlRigControl` | `void Reset()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 136 |
| `RigTransform` | `RigTransform` | `RigTransform(Vector3 translation, Quaternion rotation, Vector3 scale)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 92 |
| `Rotation` | `RigTransform` | `Quaternion Rotation` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 82 |
| `RotationFromTo` | `RigMath` | `static Quaternion RotationFromTo(Vector3 from, Vector3 to)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 359 |
| `Sample` | `RigCurve` | `float Sample(float t)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 146 |
| `Save` | `ControlRigAsset` | `void Save(string path)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 238 |
| `Scale` | `RigTransform` | `Vector3 Scale` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 83 |
| `SetGlobal` | `RigSolveContext` | `void SetGlobal(int index, RigTransform global)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 68 |
| `SetWorldRotation` | `RigMath` | `static void SetWorldRotation(Skeleton sk, SkeletonPose pose, int idx, Quaternion worldRot)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 352 |
| `SetWorldTransform` | `RigMath` | `static void SetWorldTransform(Skeleton sk, SkeletonPose pose, int idx, RigTransform world)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 332 |
| `SourceElement` | `TransformConstraint` | `int SourceElement = -1` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 163 |
| `SourceSpace` | `TransformConstraint` | `RigSpace SourceSpace = RigSpace.Parent` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 164 |
| `String` | `RigValue` | `static RigValue String(string s)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 38 |
| `TargetElement` | `RigConstraint` | `int TargetElement = -1` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 85 |
| `TargetPosition` | `IKConstraint` | `Vector3 TargetPosition` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 189 |
| `TargetSpace` | `IKConstraint` | `RigSpace TargetSpace = RigSpace.World` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 190 |
| `Times` | `RigCurve` | `float[] Times = Array.Empty<float>()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 143 |
| `Title` | `RigNodeData` | `string Title = ""` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 184 |
| `ToLocal` | `RigSpaceUtil` | `static RigTransform ToLocal(RigTransform world, RigTransform parentGlobal)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 264 |
| `ToMatrix` | `RigTransform` | `Matrix4x4 ToMatrix()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 97 |
| `ToWorld` | `RigSpaceUtil` | `static RigTransform ToWorld(RigTransform t, RigSpace space, RigTransform parentGlobal)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 237 |
| `ToWorldPosition` | `RigSpaceUtil` | `static Vector3 ToWorldPosition(Vector3 p, RigSpace space, RigTransform parentGlobal)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 257 |
| `Transform` | `RigValue` | `static RigValue Transform(RigTransform t)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 33 |
| `Translation` | `RigTransform` | `Vector3 Translation` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 81 |
| `Type` | `RigElement` | `RigElementType Type = RigElementType.Null` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 122 |
| `Type` | `RigPortSpec` | `RigValueType Type = RigValueType.Transform` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 171 |
| `Type` | `RigValue` | `RigValueType Type` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 30 |
| `TypeName` | `AimConstraint` | `override string TypeName` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 137 |
| `TypeName` | `IKConstraint` | `override string TypeName` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 194 |
| `TypeName` | `ParentConstraint` | `override string TypeName` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 117 |
| `TypeName` | `RigConstraint` | `abstract string TypeName` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 90 |
| `TypeName` | `RigNodeData` | `string TypeName = ""` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 183 |
| `TypeName` | `TransformConstraint` | `override string TypeName` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 169 |
| `Values` | `RigCurve` | `float[] Values = Array.Empty<float>()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 144 |
| `Vector3` | `RigValue` | `static RigValue Vector3(System.Numerics.Vector3 v)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 34 |
| `Weight` | `RigConstraint` | `float Weight = 1f` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 87 |
| `WorldMatrix` | `RigMath` | `static Matrix4x4 WorldMatrix(Skeleton sk, SkeletonPose pose, int idx)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 320 |
| `WorldTransform` | `RigMath` | `static RigTransform WorldTransform(Skeleton sk, SkeletonPose pose, int idx)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 328 |
| `Write` | `RigValueConverter` | `override void Write(Utf8JsonWriter writer, RigValue value, JsonSerializerOptions options)` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 289 |
| `WriteToPose` | `ControlRigEvaluator` | `void WriteToPose(YamaEngine.Skinning.Skeleton skeleton, YamaEngine.Skinning.SkeletonPose pose)` | `YamaEngine/Animation/ControlRig/ControlRigConstraints.cs` | 451 |
| `new` | `ControlRigAsset` | `List<RigElement> Elements = new()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 210 |
| `new` | `ControlRigAsset` | `List<RigCurve> Curves = new()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 211 |
| `new` | `ControlRigAsset` | `List<RigNodeData> Nodes = new()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 212 |
| `new` | `ControlRigAsset` | `List<RigConstraint> Constraints = new()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 215 |
| `new` | `RigNodeData` | `Dictionary<string, RigValue> Params = new()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 186 |
| `new` | `RigNodeData` | `List<RigPortSpec> Inputs = new()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 187 |
| `new` | `RigNodeData` | `List<RigPortSpec> Outputs = new()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 188 |
| `new` | `RigTransform` | `static readonly RigTransform Identity = new()` | `YamaEngine/Animation/ControlRig/ControlRigCore.cs` | 85 |
