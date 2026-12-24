# API 参考 · Skinning

> 源码目录 `Skinning` 下 3 个 C# 文件、7 个类型声明、44 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 7 |
| 公开/受保护成员 | 44 |
| 带 XML/行注释的类型 | 0 |
| 源码行数（含注释与空行） | 403 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Skinning` — 7 个类型

## 类型与成员

### 源文件 `YamaEngine/Skinning/CpuSkinning.cs`

该文件 43 行；下列 1 个类型声明。
文件级 using（2）：`System.Numerics`, `YamaEngine.Modeling`

#### `YamaEngine.Skinning.CpuSkinning`

- 类别：`public static class`
- 声明位置：`YamaEngine/Skinning/CpuSkinning.cs:6`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Skinning`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<Vector3> Deform(EditableMesh mesh, Skeleton skeleton, SkinBinding binding, SkeletonPose pose)` | 8 |  |

### 源文件 `YamaEngine/Skinning/Skeleton.cs`

该文件 264 行；下列 3 个类型声明。
文件级 using（3）：`System.Numerics`, `System.Text.Json`, `YamaEngine.Assets`

#### `YamaEngine.Skinning.Bone`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Skinning/Skeleton.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Skinning`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 9 |  |
| `int ParentIndex` | 10 |  |
| `Vector3 LocalPosition` | 11 |  |
| `Quaternion LocalRotation` | 12 |  |
| `Vector3 LocalScale` | 13 |  |

#### `YamaEngine.Skinning.Skeleton`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Skinning/Skeleton.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Skinning`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 18 |  |
| `string Guid` | 19 |  |
| `string Name` | 20 |  |
| `List<Bone> Bones` | 21 |  |
| `int AddBone(string name, int parentIndex, Vector3 localPosition)` | 30 |  |
| `int FindBone(string name)` | 43 |  |
| `List<string> Validate()` | 52 |  |
| `Matrix4x4[] ComputeWorldMatrices(SkeletonPose? pose = null)` | 66 |  |
| `SkeletonPose CreateBindPose()` | 82 |  |
| `static Skeleton CreateBiped(string name = "Biped")` | 87 |  |
| `void Write(string path)` | 116 |  |
| `static Skeleton Read(string path)` | 135 |  |

#### `YamaEngine.Skinning.SkeletonPose`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Skinning/Skeleton.cs:154`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Skinning`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SkeletonPose(Skeleton skeleton)` | 161 |  |
| `int BoneCount` | 175 |  |
| `Skeleton Skeleton` | 176 |  |
| `Vector3? RootMotion` | 178 |  |
| `Quaternion GetRotation(int boneIndex)` | 180 |  |
| `Vector3 GetTranslationOffset(int boneIndex)` | 181 |  |
| `Vector3 GetScaleOffset(int boneIndex)` | 182 |  |
| `void SetRotation(int boneIndex, Quaternion rotation)` | 184 |  |
| `void SetRotation(string boneName, Quaternion rotation)` | 189 |  |
| `void SetTranslationOffset(int boneIndex, Vector3 offset)` | 196 |  |
| `void SetTranslationOffset(string boneName, Vector3 offset)` | 201 |  |
| `void SetScaleOffset(int boneIndex, Vector3 scale)` | 208 |  |
| `void SetScaleOffset(string boneName, Vector3 scale)` | 213 |  |
| `void Rotate(string boneName, Quaternion rotation)` | 220 |  |
| `void Translate(string boneName, Vector3 offset)` | 227 |  |
| `void Scale(string boneName, Vector3 scale)` | 234 |  |
| `void CopyFrom(SkeletonPose other)` | 245 | summary> |
| `SkeletonPose Clone()` | 257 |  |

### 源文件 `YamaEngine/Skinning/SkinBinding.cs`

该文件 96 行；下列 3 个类型声明。
文件级 using（3）：`System.Numerics`, `System.Text.Json`, `YamaEngine.Modeling`

#### `YamaEngine.Skinning.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Skinning/SkinBinding.cs:7`
- 继承/泛型尾缀：`BoneInfluence(int BoneIndex, float Weight)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Skinning`

#### `YamaEngine.Skinning.VertexWeight`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Skinning/SkinBinding.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Skinning`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<BoneInfluence> Influences` | 11 |  |

#### `YamaEngine.Skinning.SkinBinding`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Skinning/SkinBinding.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Skinning`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SkeletonGuid` | 16 |  |
| `List<VertexWeight> Weights` | 17 |  |
| `List<Matrix4x4> InverseBindPoses` | 18 |  |
| `const int MaxInfluencesPerVertex = 4` | 27 |  |
| `static SkinBinding AutoBind(EditableMesh mesh, Skeleton skeleton, int maxInfluences = MaxInfluencesPerVertex)` | 29 |  |
| `void Write(string path)` | 84 |  |
| `static SkinBinding Read(string path)` | 90 |  |

