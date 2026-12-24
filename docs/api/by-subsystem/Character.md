# API 参考 · Character

> 源码目录 `Character` 下 6 个 C# 文件、49 个类型声明、359 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 6 |
| 类型声明 | 49 |
| 公开/受保护成员 | 359 |
| 带 XML/行注释的类型 | 45 |
| 源码行数（含注释与空行） | 2627 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Character` — 49 个类型

## 类型与成员

### 源文件 `YamaEngine/Character/BodyRigSystem.cs`

该文件 24 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Character.BodyRigSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/BodyRigSystem.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Character`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly string MigrationNote =` | 20 |  |

### 源文件 `YamaEngine/Character/CharacterDNA.cs`

该文件 561 行；下列 5 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text.Json`

#### `YamaEngine.Character.DnaMorphMapping`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/CharacterDNA.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary> / DNA 到 Morph 映射条目：一个 DNA 参数映射到一个或多个 BlendShape 权重。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string DnaParameter` | 34 | summary>DNA 参数名称。</summary> |
| `string BlendShapeName` | 36 | summary>目标 BlendShape 名称。</summary> |
| `bool Invert` | 38 | summary>是否反向（true 时 weight = 1 - dnaValue）。</summary> |
| `float Scale` | 40 | summary>权重缩放系数。</summary> |
| `float Offset` | 42 | summary>权重偏移。</summary> |

#### `YamaEngine.Character.DnaMorphMap`

- 类别：`public static class`
- 声明位置：`YamaEngine/Character/CharacterDNA.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary> / DNA -> Morph 映射表：将 CharacterDNA 参数转换为 BlendShape 权重字典。 / 提供默认映射规则，并支持自定义扩展。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static IReadOnlyList<DnaMorphMapping> GetDefaultMappings()` | 121 | summary>获取默认映射规则（只读）。</summary> |
| `static Dictionary<string, float> ToBlendShapeWeights(CharacterDNA dna)` | 126 | summary> |

#### `YamaEngine.Character.CharacterDNAExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Character/CharacterDNA.cs:154`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary> / CharacterDNA 扩展工具类：提供高级 DNA 操作。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static CharacterDNA BreedAdvanced(CharacterDNA parentA, CharacterDNA parentB,` | 159 | summary> |
| `static void RandomizeAdvanced(CharacterDNA dna, int seed = -1)` | 273 | summary> |
| `static float ComputeDifference(CharacterDNA a, CharacterDNA b)` | 326 | summary> |
| `static CharacterDNA DeepClone(this CharacterDNA dna)` | 357 | summary> |

#### `YamaEngine.Character.DnaPreset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/CharacterDNA.cs:378`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>DNA 预设：完整的角色 DNA 快照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 380 |  |
| `string Description` | 381 |  |
| `CharacterDNA DNA` | 382 |  |
| `CharacterDNA Instantiate()` | 385 | summary>从预设创建 CharacterDNA 副本。</summary> |

#### `YamaEngine.Character.DnaPresetLibrary`

- 类别：`public static class`
- 声明位置：`YamaEngine/Character/CharacterDNA.cs:394`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>内置 DNA 预设库。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static IReadOnlyList<DnaPreset> GetAllPresets()` | 399 | summary>获取所有内置预设。</summary> |
| `static DnaPreset? Find(string name)` | 402 | summary>按名称查找预设。</summary> |
| `static bool ApplyPreset(CharacterDNA dna, string presetName)` | 406 | summary>从预设初始化 CharacterDNA。</summary> |

### 源文件 `YamaEngine/Character/ClothingSystem.cs`

该文件 28 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Character.ClothingSystemLegacy`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/ClothingSystem.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Character`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly string MigrationNote =` | 24 |  |

### 源文件 `YamaEngine/Character/DigitalHumanCreator.cs`

该文件 1966 行；下列 40 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text.Json`, `System.Threading`, `YamaEngine.Rendering`

#### `YamaEngine.Character.Gender`

- 类别：`public enum`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>性别。</summary>

#### `YamaEngine.Character.Ethnicity`

- 类别：`public enum`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>种族预设。</summary>

#### `YamaEngine.Character.AgeGroup`

- 类别：`public enum`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>年龄分组。</summary>

#### `YamaEngine.Character.BodyType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>体型。</summary>

#### `YamaEngine.Character.ClothingSlot`

- 类别：`public enum`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>服装部位类型。</summary>

#### `YamaEngine.Character.ClothingLayer`

- 类别：`public enum`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>服装层次（由内到外）。</summary>

#### `YamaEngine.Character.EmotionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>情绪类型。</summary>

#### `YamaEngine.Character.FacialFeatureCategory`

- 类别：`public enum`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>面部特征类别。</summary>

#### `YamaEngine.Character.CharacterLOD`

- 类别：`public enum`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>LOD 级别。</summary>

#### `YamaEngine.Character.BoneConstraintType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>骨骼约束类型。</summary>

#### `YamaEngine.Character.HairPhysicsMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>毛发物理模式。</summary>

#### `YamaEngine.Character.ClothIntegrationMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:92`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>布料积分方法。</summary>

#### `YamaEngine.Character.MaterialType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>材质类型。</summary>

#### `YamaEngine.Character.CharacterDNA`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary> / 角色完整 DNA：所有外观参数的统一数据容器。 / 所有基因值 0~1 归一化（身高/体重除外，使用物理单位）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 111 | summary>角色名称。</summary> |
| `Gender Gender` | 113 | summary>性别。</summary> |
| `Ethnicity Ethnicity` | 115 | summary>种族。</summary> |
| `AgeGroup AgeGroup` | 117 | summary>年龄分组。</summary> |
| `FaceDNA Face` | 119 | summary>面部 DNA（50+ 参数）。</summary> |
| `BodyDNA Body` | 121 | summary>身体 DNA（30+ 参数）。</summary> |
| `SkinDNA Skin` | 123 | summary>肤色 DNA。</summary> |
| `HairDNA Hair` | 125 | summary>毛发 DNA。</summary> |
| `int Version` | 127 | summary>版本号（用于序列化迁移）。</summary> |
| `Dictionary<string, float> CollectAllGenes()` | 130 | summary>收集所有 DNA 基因到统一字典。</summary> |
| `void ApplyAllGenes(Dictionary<string, float> genes)` | 139 | summary>从统一字典批量设置所有 DNA 基因。</summary> |
| `void Save(string path)` | 155 | summary>JSON 序列化保存。</summary> |
| `static CharacterDNA Load(string path)` | 162 | summary>JSON 反序列化加载。</summary> |
| `static CharacterDNA Breed(CharacterDNA parentA, CharacterDNA parentB, float mutationRate = 0.05f)` | 170 | summary>DNA 混合（孟德尔式遗传 + 突变）。</summary> |

#### `YamaEngine.Character.FaceDNA`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:222`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：61
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary> / 面部 DNA：50+ 参数化面部特征。所有参数归一化到 [0,1]。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float EyeSpacing` | 225 |  |
| `float EyeSize` | 226 |  |
| `float EyeHeight` | 227 |  |
| `float EyeTilt` | 228 |  |
| `float EyeDepth` | 229 |  |
| `float UpperEyelidPosition` | 230 |  |
| `float LowerEyelidPosition` | 231 |  |
| `float EyeBagIntensity` | 232 |  |
| `float EyelidCrease` | 233 |  |
| `float BrowThickness` | 235 |  |
| `float BrowHeight` | 236 |  |
| `float BrowAngle` | 237 |  |
| `float BrowSpacing` | 238 |  |
| `float BrowLength` | 239 |  |
| `float BrowRidgeProminence` | 240 |  |
| `float NoseBridgeHeight` | 242 |  |
| `float NoseBridgeWidth` | 243 |  |
| `float NoseTipLength` | 244 |  |
| `float NoseTipAngle` | 245 |  |
| `float NostrilWidth` | 246 |  |
| `float NoseTipSize` | 247 |  |
| `float NostrilVisibility` | 248 |  |
| `float NoseBridgeCurve` | 249 |  |
| `float NoseLength` | 250 |  |
| `float LipThickness` | 252 |  |
| `float UpperLipThickness` | 253 |  |
| `float LowerLipThickness` | 254 |  |
| `float MouthWidth` | 255 |  |
| `float MouthCornerHeight` | 256 |  |
| `float LipCupidBow` | 257 |  |
| `float MouthProtrusion` | 258 |  |
| `float PhiltrumLength` | 259 |  |
| `float PhiltrumWidth` | 260 |  |
| `float ChinLength` | 262 |  |
| `float ChinWidth` | 263 |  |
| `float ChinProtrusion` | 264 |  |
| `float JawWidth` | 265 |  |
| `float JawAngle` | 266 |  |
| `float JawlineDefinition` | 267 |  |
| `float CheekboneHeight` | 269 |  |
| `float CheekboneWidth` | 270 |  |
| `float CheekFullness` | 271 |  |
| `float CheekboneProminence` | 272 |  |
| `float ForeheadHeight` | 274 |  |
| `float ForeheadWidth` | 275 |  |
| `float ForeheadTilt` | 276 |  |
| `float TempleWidth` | 277 |  |
| `float SkullWidth` | 278 |  |
| `float SkullLength` | 279 |  |
| `float EarSize` | 281 |  |
| `float EarAngle` | 282 |  |
| `float EarlobeSize` | 283 |  |
| `float EarHeight` | 284 |  |
| `float FaceWidth` | 286 |  |
| `float FaceHeight` | 287 |  |
| `float FaceDepth` | 288 |  |
| `float MidfaceProtrusion` | 289 |  |
| `List<(string Name, float Value)> CollectParameters()` | 292 | summary>收集所有参数。</summary> |
| `void ApplyParameters(IEnumerable<(string Name, float Value)> parameters)` | 330 | summary>批量设置参数。</summary> |
| `FaceDNA Clone()` | 400 | summary>深拷贝。</summary> |
| `int ParameterCount` | 402 | summary>参数数量。</summary> |

#### `YamaEngine.Character.BodyDNA`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:408`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：39
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary> / 身体 DNA：30+ 参数化身体特征。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Height` | 411 |  |
| `float Weight` | 412 |  |
| `float HeadToBodyRatio` | 413 |  |
| `float ArmLength` | 414 |  |
| `float LegLength` | 415 |  |
| `float TorsoLength` | 416 |  |
| `float NeckLength` | 417 |  |
| `float HandSize` | 418 |  |
| `float FootSize` | 419 |  |
| `float MuscleMass` | 421 |  |
| `float BodyFat` | 422 |  |
| `float BicepSize` | 423 |  |
| `float DeltoidSize` | 424 |  |
| `float ForearmMuscle` | 425 |  |
| `float PectoralSize` | 426 |  |
| `float AbdominalDefinition` | 427 |  |
| `float LatWidth` | 428 |  |
| `float QuadricepSize` | 429 |  |
| `float CalfSize` | 430 |  |
| `float GluteSize` | 431 |  |
| `float TrapeziusSize` | 432 |  |
| `float ShoulderWidth` | 434 |  |
| `float ChestGirth` | 435 |  |
| `float WaistGirth` | 436 |  |
| `float HipGirth` | 437 |  |
| `float UpperArmGirth` | 438 |  |
| `float ForearmGirth` | 439 |  |
| `float ThighGirth` | 440 |  |
| `float CalfGirth` | 441 |  |
| `float NeckGirth` | 442 |  |
| `float WristGirth` | 443 |  |
| `float AnkleGirth` | 444 |  |
| `float PelvisWidth` | 446 |  |
| `float SpineCurvature` | 447 |  |
| `float ShoulderRoll` | 448 |  |
| `List<(string Name, float Value)> CollectParameters()` | 451 | summary>收集所有参数。</summary> |
| `void ApplyParameters(IEnumerable<(string Name, float Value)> parameters)` | 477 | summary>批量设置参数。</summary> |
| `BodyDNA Clone()` | 518 | summary>深拷贝。</summary> |
| `int ParameterCount` | 520 | summary>参数数量。</summary> |

#### `YamaEngine.Character.SkinDNA`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:524`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>肤色 DNA。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 SkinColor` | 526 |  |
| `float Melanin` | 527 |  |
| `float Hemoglobin` | 528 |  |
| `float SssRadius` | 529 |  |
| `Vector3 SssColor` | 530 |  |
| `float Oiliness` | 531 |  |
| `float Roughness` | 532 |  |
| `float Freckles` | 533 |  |
| `float PoreVisibility` | 534 |  |
| `Vector3 EyeColor` | 535 |  |
| `SkinDNA Clone()` | 537 |  |

#### `YamaEngine.Character.HairDNA`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:541`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>毛发 DNA。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 RootColor` | 543 |  |
| `Vector3 TipColor` | 544 |  |
| `Vector3 SpecularColor` | 545 |  |
| `float Density` | 546 |  |
| `float Length` | 547 |  |
| `float Curliness` | 548 |  |
| `float Roughness` | 549 |  |
| `float Thickness` | 550 |  |
| `float Anisotropy` | 551 |  |
| `float IOR` | 552 |  |
| `int HairStylePreset` | 553 |  |
| `float BeardDensity` | 554 |  |
| `float EyebrowDensity` | 555 |  |
| `HairDNA Clone()` | 557 |  |

#### `YamaEngine.Character.ARKitBlendShapes`

- 类别：`public static class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:565`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>ARKit 兼容 52 个 BlendShape 名称库。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly string[] Names = new[]` | 567 |  |
| `const int Count = 52` | 592 |  |
| `static readonly Dictionary<string, string> SymmetryPairs = new()` | 594 |  |
| `static string GetSymmetricName(string name)` | 616 |  |
| `static string[] GetGroup(string group)` | 619 |  |

#### `YamaEngine.Character.ARKitBlendShapeRig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:633`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>ARKit BlendShape 权重绑定。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, float> Weights` | 635 |  |
| `ARKitBlendShapeRig()` | 637 |  |
| `void SetWeight(string name, float weight)` | 642 |  |
| `float GetWeight(string name)` | 648 |  |
| `void SetWeightSymmetric(string name, float weight)` | 651 |  |
| `void Reset()` | 658 |  |
| `ARKitBlendShapeRig Clone()` | 664 |  |
| `void Blend(ARKitBlendShapeRig a, ARKitBlendShapeRig b, float t)` | 671 |  |

#### `YamaEngine.Character.BoneData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:684`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>骨骼数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 686 |  |
| `int ParentIndex` | 687 |  |
| `Vector3 LocalPosition` | 688 |  |
| `Quaternion LocalRotation` | 689 |  |
| `Vector3 LocalScale` | 690 |  |
| `BoneConstraintType ConstraintType` | 691 |  |
| `Vector3 MinRotation` | 692 |  |
| `Vector3 MaxRotation` | 693 |  |
| `Vector3 MinTranslation` | 694 |  |
| `Vector3 MaxTranslation` | 695 |  |

#### `YamaEngine.Character.IKTarget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:699`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>IK 目标。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 701 |  |
| `string ChainRootBone` | 702 |  |
| `string EndEffectorBone` | 703 |  |
| `int ChainLength` | 704 |  |
| `Vector3 TargetPosition` | 705 |  |
| `Quaternion TargetRotation` | 706 |  |
| `float PoleVectorAngle` | 707 |  |
| `Vector3 PoleVectorDirection` | 708 |  |
| `float Weight` | 709 |  |
| `bool Enabled` | 710 |  |

#### `YamaEngine.Character.BodyRig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:714`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>身体骨骼绑定系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<BoneData> Bones` | 717 | summary>骨骼列表（有序，索引即 BoneId）。</summary> |
| `List<IKTarget> IKTargets` | 720 | summary>IK 目标列表。</summary> |
| `BodyRig()` | 726 | summary>构造标准人体骨骼（70+ 骨骼）。</summary> |
| `int FindBoneIndex(string name)` | 810 | summary>通过名称获取骨骼索引。</summary> |
| `BoneData? FindBone(string name)` | 814 | summary>通过名称获取骨骼数据。</summary> |
| `void ApplyBodyProportions(BodyDNA body)` | 821 | summary>根据 BodyDNA 调整骨骼比例。</summary> |
| `int BoneCount` | 845 | summary>获取骨骼总数。</summary> |

#### `YamaEngine.Character.FacialRig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:853`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>面部骨骼绑定。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ARKitBlendShapeRig BlendShapes` | 856 | summary>52 个 FACS 混合变形目标权重。</summary> |
| `EmotionType CurrentEmotion` | 862 | summary>当前激活情绪。</summary> |
| `float EmotionWeight` | 865 | summary>情绪混合权重 (0~1)。</summary> |
| `float MicroExpressionNoise` | 868 | summary>微表情噪声强度。</summary> |
| `Vector2 GazeDirection` | 871 | summary>眼球注视方向（归一化）。</summary> |
| `FacialRig()` | 877 |  |
| `void SetEmotion(EmotionType emotion, float weight = 1f)` | 891 | summary>设置情绪并应用对应表情。</summary> |
| `void TransitionEmotion(EmotionType from, EmotionType to, float t)` | 901 | summary>在两种情绪间平滑过渡。</summary> |
| `void SetGaze(float horizontal, float vertical)` | 912 | summary>设置眼球注视方向。</summary> |
| `void Update(float deltaTime)` | 920 | summary>每帧更新（自动眨眼 + 微表情）。</summary> |

#### `YamaEngine.Character.ExpressionPreset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1023`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>表情预设。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1025 |  |
| `EmotionType Emotion` | 1026 |  |
| `Dictionary<string, float> Weights` | 1027 |  |
| `float Intensity` | 1028 |  |
| `void ApplyTo(ARKitBlendShapeRig rig, float weight = 1f)` | 1030 |  |

#### `YamaEngine.Character.HairStrand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1044`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>单根毛发数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> ControlPoints` | 1047 | summary>控制点（Catmull-Rom 样条节点）。</summary> |
| `Vector3 RootPosition` | 1049 | summary>发根世界坐标。</summary> |
| `Vector3 RootNormal` | 1051 | summary>发根法线。</summary> |
| `float Length` | 1053 | summary>毛发长度（世界单位）。</summary> |
| `float Width` | 1055 | summary>宽度（世界单位）。</summary> |
| `float Curliness` | 1057 | summary>卷曲度 [0,1]。</summary> |
| `float Roughness` | 1059 | summary>粗糙度。</summary> |
| `Vector3 RootColor` | 1061 | summary>发根颜色。</summary> |
| `Vector3 TipColor` | 1063 | summary>发梢颜色。</summary> |
| `float Opacity` | 1065 | summary>不透明度。</summary> |

#### `YamaEngine.Character.ScalpRegion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1069`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>头皮区域定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1071 |  |
| `Vector2 UVMin` | 1072 |  |
| `Vector2 UVMax` | 1073 |  |
| `float DensityFactor` | 1074 |  |
| `float LengthFactor` | 1075 |  |
| `Vector3 GrowthDirectionBias` | 1076 |  |

#### `YamaEngine.Character.WindParameters`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1080`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>风力参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 WindDirection` | 1082 |  |
| `float WindStrength` | 1083 |  |
| `float Turbulence` | 1084 |  |
| `float GustFrequency` | 1085 |  |
| `float GustAmplitude` | 1086 |  |

#### `YamaEngine.Character.HairGroomingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1090`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>毛发梳理系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<HairStrand> Strands` | 1093 | summary>生成的发束列表。</summary> |
| `List<ScalpRegion> ScalpRegions` | 1096 | summary>头皮区域定义。</summary> |
| `HairPhysicsMode PhysicsMode` | 1099 | summary>物理模式。</summary> |
| `WindParameters Wind` | 1102 | summary>风力参数。</summary> |
| `int GuideHairCount` | 1105 | summary>全局毛发密度（Guide 数量系数）。</summary> |
| `int InterpolationMultiplier` | 1108 | summary>插值倍率（Guide -> Strand）。</summary> |
| `float TimeStep` | 1111 | summary>时间步长。</summary> |
| `float SpringStiffness` | 1114 | summary>弹簧刚度。</summary> |
| `float Damping` | 1117 | summary>阻尼系数。</summary> |
| `Vector3 Gravity` | 1120 | summary>重力。</summary> |
| `List<(Vector3 Center, float Radius)> CollisionCapsules` | 1123 | summary>碰撞体列表（头部/肩部胶囊体中心+半径）。</summary> |
| `HairGroomingSystem()` | 1125 |  |
| `void GenerateStrands(HairDNA hairDna, Vector3 headCenter, float headRadius)` | 1135 | summary>根据 HairDNA 生成发束。</summary> |
| `void Simulate(float deltaTime)` | 1194 | summary>物理模拟步进（弹簧质点法）。</summary> |

#### `YamaEngine.Character.ClothingColorScheme`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1244`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>服装颜色方案。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 PrimaryColor` | 1246 |  |
| `Vector3 SecondaryColor` | 1247 |  |
| `Vector3 AccentColor` | 1248 |  |

#### `YamaEngine.Character.ClothingAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1252`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>服装资产定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1254 |  |
| `ClothingSlot Slot` | 1255 |  |
| `ClothingLayer Layer` | 1256 |  |
| `int VertexCount` | 1257 |  |
| `int TriangleCount` | 1258 |  |
| `ClothingColorScheme Colors` | 1259 |  |
| `List<Vector3> Vertices` | 1261 | summary>物理顶点位置列表（布料模拟用）。</summary> |
| `List<int> Indices` | 1263 | summary>三角索引。</summary> |
| `Dictionary<int, float> PinConstraints` | 1265 | summary>布料固定约束（顶点索引 -> 固定权重，1.0=完全固定）。</summary> |

#### `YamaEngine.Character.ClothSimulationParams`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1269`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>布料模拟参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ClothIntegrationMethod Method` | 1271 |  |
| `float Stiffness` | 1272 |  |
| `float BendingStiffness` | 1273 |  |
| `float Damping` | 1274 |  |
| `float Friction` | 1275 |  |
| `int SolverIterations` | 1276 |  |
| `float CollisionThickness` | 1277 |  |
| `float SelfCollisionDistance` | 1278 |  |
| `Vector3 Gravity` | 1279 |  |
| `WindParameters? Wind` | 1280 |  |

#### `YamaEngine.Character.ClothingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1284`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>服装系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<ClothingSlot, ClothingAsset> EquippedItems` | 1287 | summary>当前穿着的服装资产（按槽位索引）。</summary> |
| `List<ClothingAsset> LoadedAssets` | 1290 | summary>所有已加载的服装资产。</summary> |
| `ClothSimulationParams SimParams` | 1293 | summary>布料模拟参数。</summary> |
| `bool SimulationEnabled` | 1296 | summary>是否启用布料模拟。</summary> |
| `List<(Vector3 Center, float Radius)> BodyColliders` | 1299 | summary>碰撞体列表（来自 BodyRig）。</summary> |
| `bool Equip(ClothingAsset asset)` | 1302 | summary>穿上一件服装。</summary> |
| `bool Unequip(ClothingSlot slot)` | 1320 | summary>脱下一件服装。</summary> |
| `void FitToBody(BodyDNA body, BodyRig bodyRig)` | 1326 | summary>根据 BodyDNA 自动适配体型。</summary> |
| `void Simulate(float deltaTime)` | 1358 | summary>布料模拟步进。</summary> |
| `int GetTotalVertexCount()` | 1440 | summary>获取已装备服装的总顶点数。</summary> |
| `int GetTotalTriangleCount()` | 1442 | summary>获取已装备服装的总三角面数。</summary> |

#### `YamaEngine.Character.CharacterMaterialSet`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1452`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>角色材质集合。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MaterialInstance SkinMaterial` | 1454 |  |
| `MaterialInstance EyeMaterial` | 1455 |  |
| `MaterialInstance HairMaterial` | 1456 |  |
| `Dictionary<string, MaterialInstance> ClothingMaterials` | 1457 |  |
| `MaterialInstance AccessoryMaterial` | 1458 |  |
| `CharacterMaterialSet(CharacterDNA dna)` | 1460 |  |

#### `YamaEngine.Character.LODConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1473`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>LOD 配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CharacterLOD Level` | 1475 |  |
| `int MaxTriangles` | 1476 |  |
| `int MaxVertices` | 1477 |  |
| `float ScreenSize` | 1478 |  |
| `bool EnableHairPhysics` | 1479 |  |
| `bool EnableClothPhysics` | 1480 |  |
| `bool EnableFacialRig` | 1481 |  |
| `int HairStrandCount` | 1482 |  |
| `int FacialBlendShapes` | 1483 |  |
| `float MeshSimplificationFactor` | 1484 |  |
| `static LODConfig CreateDefault(CharacterLOD level)` | 1487 | summary>构建默认 LOD 配置。</summary> |

#### `YamaEngine.Character.LODManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1522`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>LOD 管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CharacterLOD CurrentLOD` | 1527 | summary>当前 LOD 级别。</summary> |
| `LODManager()` | 1529 |  |
| `CharacterLOD SelectLOD(float screenSizeRatio)` | 1536 | summary>根据屏幕大小自动选择 LOD。</summary> |
| `void ForceLOD(CharacterLOD lod)` | 1553 | summary>强制设置 LOD。</summary> |
| `LODConfig GetCurrentConfig()` | 1556 | summary>获取当前 LOD 配置。</summary> |
| `LODConfig GetConfig(CharacterLOD lod)` | 1559 | summary>获取指定 LOD 配置。</summary> |
| `bool NeedsHairPhysics` | 1562 | summary>是否需要毛发物理。</summary> |
| `bool NeedsClothPhysics` | 1565 | summary>是否需要布料物理。</summary> |
| `bool NeedsFacialRig` | 1568 | summary>是否需要面部绑定。</summary> |
| `int MaxHairStrands` | 1571 | summary>当前 LOD 毛发数量上限。</summary> |
| `int ActiveBlendShapes` | 1574 | summary>当前 LOD 面部 BlendShape 数量。</summary> |

#### `YamaEngine.Character.AssemblyStage`

- 类别：`public enum`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1582`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>组装阶段。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `delegate void AssemblyProgressCallback(AssemblyStage stage, float progress, string message)` | 1598 | summary>组装进度回调。</summary> |

#### `YamaEngine.Character.DigitalHumanInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1601`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>角色实例：组装完成后的完整角色对象。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1603 |  |
| `CharacterDNA DNA` | 1604 |  |
| `BodyRig BodyRig` | 1605 |  |
| `FacialRig FacialRig` | 1606 |  |
| `HairGroomingSystem HairSystem` | 1607 |  |
| `ClothingSystem ClothingSystem` | 1608 |  |
| `CharacterMaterialSet Materials` | 1609 |  |
| `LODManager LODManager` | 1610 |  |
| `AssemblyStage Status` | 1611 |  |
| `Dictionary<CharacterLOD, int> LODTriangleCounts` | 1614 | summary>LOD 网格缓存 (LOD -> 三角面数)。</summary> |
| `DigitalHumanInstance(CharacterDNA dna)` | 1616 |  |

#### `YamaEngine.Character.DigitalHumanAssembly`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1629`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary>角色组装流水线：DNA -> Mesh -> Rig -> Clothing -> Hair。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event AssemblyProgressCallback? OnProgress` | 1632 | summary>组装进度回调。</summary> |
| `event Action<DigitalHumanInstance>? OnComplete` | 1635 | summary>异步组装完成回调。</summary> |
| `event Action<Exception>? OnFailed` | 1638 | summary>组装失败回调。</summary> |
| `AssemblyStage CurrentStage` | 1643 | summary>当前组装阶段。</summary> |
| `DigitalHumanInstance Assemble(CharacterDNA dna)` | 1646 | summary>同步组装角色（阻塞）。</summary> |

#### `YamaEngine.Character.DigitalHumanCreator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/DigitalHumanCreator.cs:1737`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.Character`
- 源码注释摘要：summary> / DigitalHuman 角色创建器 —— UE6 级角色创建系统的统一入口。 / 整合 DNA / 面部 / 身体 / 肤色 / 服装 / 毛发 / 材质 / LOD 的完整工具链。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CharacterDNA DNA` | 1740 | summary>角色 DNA 数据核心。</summary> |
| `BodyRig BodyRig` | 1743 | summary>身体骨骼绑定。</summary> |
| `FacialRig FacialRig` | 1746 | summary>面部绑定。</summary> |
| `HairGroomingSystem HairSystem` | 1749 | summary>毛发梳理系统。</summary> |
| `ClothingSystem ClothingSystem` | 1752 | summary>服装系统。</summary> |
| `CharacterMaterialSet Materials` | 1755 | summary>材质集合。</summary> |
| `LODManager LODManager` | 1758 | summary>LOD 管理器。</summary> |
| `DigitalHumanAssembly Assembly` | 1761 | summary>角色组装流水线。</summary> |
| `bool SymmetricEditing` | 1764 | summary>对称编辑模式。</summary> |
| `Dictionary<string, float> BlendShapeWeights` | 1767 | summary>BlendShape 权重缓存。</summary> |
| `DigitalHumanCreator()` | 1771 |  |
| `void SetFaceGene(string paramName, float value)` | 1779 | summary>设置面部 DNA 参数。</summary> |
| `void SetBodyGene(string paramName, float value)` | 1787 | summary>设置身体 DNA 参数。</summary> |
| `void SetSkinColor(Vector3 color)` | 1795 | summary>设置肤色。</summary> |
| `void SetEyeColor(Vector3 color)` | 1802 | summary>设置眼色。</summary> |
| `void SetHairColor(Vector3 rootColor, Vector3 tipColor)` | 1809 | summary>设置发色。</summary> |
| `void SetHeight(float heightCm)` | 1817 | summary>设置身高。</summary> |
| `void SetWeight(float weightKg)` | 1824 | summary>设置体重。</summary> |
| `void SetEmotion(EmotionType emotion, float weight = 1f)` | 1837 | summary>设置情绪表情。</summary> |
| `void TransitionEmotion(EmotionType from, EmotionType to, float t)` | 1843 | summary>情绪过渡。</summary> |
| `void SetGaze(float horizontal, float vertical)` | 1849 | summary>设置眼球注视。</summary> |
| `bool EquipClothing(ClothingAsset asset)` | 1857 | summary>装备服装。</summary> |
| `bool UnequipClothing(ClothingSlot slot)` | 1865 | summary>卸下服装。</summary> |
| `void RegenerateHair()` | 1870 | summary>重新生成毛发。</summary> |
| `void Update(float deltaTime)` | 1880 | summary>每帧更新（面部+毛发+服装物理）。</summary> |
| `DigitalHumanInstance Build()` | 1890 | summary>组装完整角色实例。</summary> |
| `void Randomize()` | 1898 | summary>随机生成角色参数。</summary> |
| `void SavePreset(string path)` | 1941 | summary>保存角色预设。</summary> |
| `void LoadPreset(string path)` | 1944 | summary>加载角色预设。</summary> |
| `string GetStats()` | 1953 | summary>获取角色统计信息。</summary> |

### 源文件 `YamaEngine/Character/FacialRigSystem.cs`

该文件 24 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Character.FacialRigSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/FacialRigSystem.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Character`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly string MigrationNote =` | 20 |  |

### 源文件 `YamaEngine/Character/HairGroomingSystem.cs`

该文件 24 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Character.HairGroomingSystemLegacy`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Character/HairGroomingSystem.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Character`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly string MigrationNote =` | 20 |  |

