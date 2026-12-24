# 签名倒排索引 · `YamaEngine.Skinning`

> 44 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 44 |
| 不同成员名 | 38 |
| 涉及类型 | 6 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AddBone` | `Skeleton` | `int AddBone(string name, int parentIndex, Vector3 localPosition)` | `YamaEngine/Skinning/Skeleton.cs` | 30 |
| `AutoBind` | `SkinBinding` | `static SkinBinding AutoBind(EditableMesh mesh, Skeleton skeleton, int maxInfluences = MaxInfluencesPerVertex)` | `YamaEngine/Skinning/SkinBinding.cs` | 29 |
| `BoneCount` | `SkeletonPose` | `int BoneCount` | `YamaEngine/Skinning/Skeleton.cs` | 175 |
| `Bones` | `Skeleton` | `List<Bone> Bones` | `YamaEngine/Skinning/Skeleton.cs` | 21 |
| `Clone` | `SkeletonPose` | `SkeletonPose Clone()` | `YamaEngine/Skinning/Skeleton.cs` | 257 |
| `ComputeWorldMatrices` | `Skeleton` | `Matrix4x4[] ComputeWorldMatrices(SkeletonPose? pose = null)` | `YamaEngine/Skinning/Skeleton.cs` | 66 |
| `CopyFrom` | `SkeletonPose` | `void CopyFrom(SkeletonPose other)` | `YamaEngine/Skinning/Skeleton.cs` | 245 |
| `CreateBindPose` | `Skeleton` | `SkeletonPose CreateBindPose()` | `YamaEngine/Skinning/Skeleton.cs` | 82 |
| `CreateBiped` | `Skeleton` | `static Skeleton CreateBiped(string name = "Biped")` | `YamaEngine/Skinning/Skeleton.cs` | 87 |
| `Deform` | `CpuSkinning` | `static List<Vector3> Deform(EditableMesh mesh, Skeleton skeleton, SkinBinding binding, SkeletonPose pose)` | `YamaEngine/Skinning/CpuSkinning.cs` | 8 |
| `FindBone` | `Skeleton` | `int FindBone(string name)` | `YamaEngine/Skinning/Skeleton.cs` | 43 |
| `GetRotation` | `SkeletonPose` | `Quaternion GetRotation(int boneIndex)` | `YamaEngine/Skinning/Skeleton.cs` | 180 |
| `GetScaleOffset` | `SkeletonPose` | `Vector3 GetScaleOffset(int boneIndex)` | `YamaEngine/Skinning/Skeleton.cs` | 182 |
| `GetTranslationOffset` | `SkeletonPose` | `Vector3 GetTranslationOffset(int boneIndex)` | `YamaEngine/Skinning/Skeleton.cs` | 181 |
| `Guid` | `Skeleton` | `string Guid` | `YamaEngine/Skinning/Skeleton.cs` | 19 |
| `Influences` | `VertexWeight` | `List<BoneInfluence> Influences` | `YamaEngine/Skinning/SkinBinding.cs` | 11 |
| `InverseBindPoses` | `SkinBinding` | `List<Matrix4x4> InverseBindPoses` | `YamaEngine/Skinning/SkinBinding.cs` | 18 |
| `LocalPosition` | `Bone` | `Vector3 LocalPosition` | `YamaEngine/Skinning/Skeleton.cs` | 11 |
| `LocalRotation` | `Bone` | `Quaternion LocalRotation` | `YamaEngine/Skinning/Skeleton.cs` | 12 |
| `LocalScale` | `Bone` | `Vector3 LocalScale` | `YamaEngine/Skinning/Skeleton.cs` | 13 |
| `MaxInfluencesPerVertex` | `SkinBinding` | `const int MaxInfluencesPerVertex = 4` | `YamaEngine/Skinning/SkinBinding.cs` | 27 |
| `Name` | `Bone` | `string Name` | `YamaEngine/Skinning/Skeleton.cs` | 9 |
| `Name` | `Skeleton` | `string Name` | `YamaEngine/Skinning/Skeleton.cs` | 20 |
| `ParentIndex` | `Bone` | `int ParentIndex` | `YamaEngine/Skinning/Skeleton.cs` | 10 |
| `Read` | `Skeleton` | `static Skeleton Read(string path)` | `YamaEngine/Skinning/Skeleton.cs` | 135 |
| `Read` | `SkinBinding` | `static SkinBinding Read(string path)` | `YamaEngine/Skinning/SkinBinding.cs` | 90 |
| `RootMotion` | `SkeletonPose` | `Vector3? RootMotion` | `YamaEngine/Skinning/Skeleton.cs` | 178 |
| `Rotate` | `SkeletonPose` | `void Rotate(string boneName, Quaternion rotation)` | `YamaEngine/Skinning/Skeleton.cs` | 220 |
| `Scale` | `SkeletonPose` | `void Scale(string boneName, Vector3 scale)` | `YamaEngine/Skinning/Skeleton.cs` | 234 |
| `SetRotation` | `SkeletonPose` | `void SetRotation(int boneIndex, Quaternion rotation)` | `YamaEngine/Skinning/Skeleton.cs` | 184 |
| `SetRotation` | `SkeletonPose` | `void SetRotation(string boneName, Quaternion rotation)` | `YamaEngine/Skinning/Skeleton.cs` | 189 |
| `SetScaleOffset` | `SkeletonPose` | `void SetScaleOffset(int boneIndex, Vector3 scale)` | `YamaEngine/Skinning/Skeleton.cs` | 208 |
| `SetScaleOffset` | `SkeletonPose` | `void SetScaleOffset(string boneName, Vector3 scale)` | `YamaEngine/Skinning/Skeleton.cs` | 213 |
| `SetTranslationOffset` | `SkeletonPose` | `void SetTranslationOffset(int boneIndex, Vector3 offset)` | `YamaEngine/Skinning/Skeleton.cs` | 196 |
| `SetTranslationOffset` | `SkeletonPose` | `void SetTranslationOffset(string boneName, Vector3 offset)` | `YamaEngine/Skinning/Skeleton.cs` | 201 |
| `Skeleton` | `SkeletonPose` | `Skeleton Skeleton` | `YamaEngine/Skinning/Skeleton.cs` | 176 |
| `SkeletonGuid` | `SkinBinding` | `string SkeletonGuid` | `YamaEngine/Skinning/SkinBinding.cs` | 16 |
| `SkeletonPose` | `SkeletonPose` | `SkeletonPose(Skeleton skeleton)` | `YamaEngine/Skinning/Skeleton.cs` | 161 |
| `Translate` | `SkeletonPose` | `void Translate(string boneName, Vector3 offset)` | `YamaEngine/Skinning/Skeleton.cs` | 227 |
| `Validate` | `Skeleton` | `List<string> Validate()` | `YamaEngine/Skinning/Skeleton.cs` | 52 |
| `Version` | `Skeleton` | `int Version` | `YamaEngine/Skinning/Skeleton.cs` | 18 |
| `Weights` | `SkinBinding` | `List<VertexWeight> Weights` | `YamaEngine/Skinning/SkinBinding.cs` | 17 |
| `Write` | `Skeleton` | `void Write(string path)` | `YamaEngine/Skinning/Skeleton.cs` | 116 |
| `Write` | `SkinBinding` | `void Write(string path)` | `YamaEngine/Skinning/SkinBinding.cs` | 84 |
