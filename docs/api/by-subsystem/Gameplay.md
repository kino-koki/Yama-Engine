# API 参考 · Gameplay

> 源码目录 `Gameplay` 下 20 个 C# 文件、381 个类型声明、2698 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 20 |
| 类型声明 | 381 |
| 公开/受保护成员 | 2698 |
| 带 XML/行注释的类型 | 367 |
| 源码行数（含注释与空行） | 28578 |
| 涉及命名空间 | 3 |

---

## 本组命名空间

- `YamaEngine.Gameplay` — 333 个类型
- `YamaEngine.Gameplay.Full` — 30 个类型
- `YamaEngine.Gameplay.Effects` — 18 个类型

## 类型与成员

### 源文件 `YamaEngine/Gameplay/AbilitySystem.cs`

该文件 87 行；下列 5 个类型声明。
文件级 using（1）：`YamaEngine.Gameplay.Effects`

#### `YamaEngine.Gameplay.AbilityInput`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/AbilitySystem.cs:4`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`

#### `YamaEngine.Gameplay.AbilityState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/AbilitySystem.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`

#### `YamaEngine.Gameplay.EffectType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/AbilitySystem.cs:6`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`

#### `YamaEngine.Gameplay.DamageType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/AbilitySystem.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`

#### `YamaEngine.Gameplay.GameplayEffectManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/AbilitySystem.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Gameplay`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<ActiveEffect> Effects` | 17 |  |
| `event Action<GameplayEffectSpec, bool>? OnEffectApplied, OnEffectRemoved` | 18 |  |
| `void ApplyEffect(GameplayEffectSpec spec, GameplayTagContainer tags, int sourceLevel = 1)` | 20 |  |
| `void Tick(float dt, GameplayTagContainer tags, ref Dictionary<string, float> stats)` | 46 |  |
| `void RemoveAll()` | 81 |  |
| `void Remove(string name)` | 82 |  |
| `bool HasEffect(string name)` | 83 |  |
| `int GetStackCount(string name)` | 84 |  |

### 源文件 `YamaEngine/Gameplay/AchievementSystem.cs`

该文件 268 行；下列 4 个类型声明。
文件级 using（3）：`System.Collections.Concurrent`, `System.Text.Json`, `YamaEngine.Core`

#### `YamaEngine.Gameplay.AchievementSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/AchievementSystem.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Achievement/trophy tracking system. / Supports progress-based achievements, hidden achievements,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<AchievementDef>? OnAchievementUnlocked` | 20 | summary>Fired when an achievement is unlocked.</summary> |
| `event Action<AchievementDef, double>? OnProgressChanged` | 23 | summary>Fired when achievement progress changes.</summary> |
| `IReadOnlyCollection<AchievementDef> Definitions` | 26 | summary>All defined achievements.</summary> |
| `int UnlockedCount` | 29 | summary>Number of unlocked achievements.</summary> |
| `int TotalCount` | 32 | summary>Total achievements defined.</summary> |
| `double CompletionPercent` | 35 | summary>Completion percentage (0.0 - 1.0).</summary> |
| `AchievementSystem(string? savePath = null)` | 37 |  |
| `AchievementDef Register(string id, string displayName, string description,` | 48 | summary>Register an achievement definition.</summary> |
| `void RegisterRange(params (string id, string name, string desc, bool hidden)[] achievements)` | 66 | summary>Register multiple achievements at once.</summary> |
| `bool IsRegistered(string id)` | 73 | summary>Check if an achievement is registered.</summary> |
| `bool Unlock(string id)` | 80 | summary>Unlock an achievement immediately.</summary> |
| `bool SetProgress(string id, double progress)` | 101 | summary>Set progress for a progress-based achievement.</summary> |
| `bool AddProgress(string id, double delta)` | 125 | summary>Increment progress by a delta.</summary> |
| `double GetProgress(string id)` | 132 | summary>Get current progress for an achievement.</summary> |
| `bool IsUnlocked(string id)` | 138 | summary>Check if an achievement is unlocked.</summary> |
| `DateTime? GetUnlockTime(string id)` | 144 | summary>Get unlock time for an achievement.</summary> |
| `int UnlockAll(params string[] ids)` | 155 | summary>Unlock multiple achievements at once.</summary> |
| `bool Reset(string id)` | 164 | summary>Reset a specific achievement.</summary> |
| `void ResetAll()` | 173 | summary>Reset all achievements.</summary> |
| `AchievementDef[] GetRecentUnlocks(int count = 5)` | 181 | summary>Get recently unlocked achievements (newest first).</summary> |
| `void Save()` | 198 | summary>Save achievement state to disk.</summary> |
| `void Load()` | 217 | summary>Load achievement state from disk.</summary> |

#### `YamaEngine.Gameplay.AchievementDef`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/AchievementSystem.cs:243`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>An achievement definition (registered once, immutable at runtime).</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 245 |  |
| `string DisplayName` | 246 |  |
| `string Description` | 247 |  |
| `string IconPath` | 248 |  |
| `bool Hidden` | 249 |  |
| `double MaxProgress` | 250 |  |

#### `YamaEngine.Gameplay.AchievementState`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Gameplay/AchievementSystem.cs:254`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>Runtime state of an achievement (persisted).</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 256 |  |
| `bool Unlocked` | 257 |  |
| `DateTime UnlockTime` | 258 |  |
| `double Progress` | 259 |  |

#### `YamaEngine.Gameplay.AchievementSaveData`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Gameplay/AchievementSystem.cs:262`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<AchievementState> States` | 264 |  |
| `DateTime LastUpdated` | 265 |  |

### 源文件 `YamaEngine/Gameplay/CharacterCustomization.cs`

该文件 1112 行；下列 18 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text.Json`, `YamaEngine.ECS`, `YamaEngine.Modeling`, `YamaEngine.Skinning`

#### `YamaEngine.Gameplay.Gender`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>性别。</summary>

#### `YamaEngine.Gameplay.BodyType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>体型。</summary>

#### `YamaEngine.Gameplay.CharacterPartSlot`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>角色部件插槽（部件挂载位置）。</summary>

#### `YamaEngine.Gameplay.MorphCategory`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>形变类别。</summary>

#### `YamaEngine.Gameplay.MorphPreset`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>形变预设（一键套用一组形变权重）。</summary>

#### `YamaEngine.Gameplay.PartSocket`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 部件插槽（Socket）：定义部件挂载到骨骼上的局部变换。 / 挂载时：socketWorld = boneWorldMatrix * LocalMatrix。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 59 | summary>插槽名称。</summary> |
| `string BoneName` | 61 | summary>绑定的骨骼名称（Skeleton.FindBone）。</summary> |
| `Vector3 LocalPosition` | 63 | summary>相对骨骼的局部位置。</summary> |
| `Quaternion LocalRotation` | 65 | summary>相对骨骼的局部旋转。</summary> |
| `Vector3 LocalScale` | 67 | summary>相对骨骼的局部缩放。</summary> |
| `Matrix4x4 LocalMatrix` | 70 | summary>局部变换矩阵。</summary> |
| `Matrix4x4 ComputeWorld(Matrix4x4 boneWorld)` | 76 | summary>计算插槽在给定骨骼世界矩阵下的世界变换。</summary> |

#### `YamaEngine.Gameplay.CharacterPartVariant`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>部件变体：同一部件的多个可选网格（含 LOD 分级）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 83 | summary>变体 Id。</summary> |
| `string Name` | 85 | summary>变体名称。</summary> |
| `Guid MeshGuid` | 87 | summary>基础网格 Guid（用于 ECS MeshComponent.MeshId）。</summary> |
| `string MeshPath` | 89 | summary>基础网格文件路径（运行时加载用）。</summary> |
| `Dictionary<int, string> LodVariants` | 91 | summary>按 LOD（0=最低/远 .. N=最高/近）分级的网格路径；缺省回退到 MeshPath。</summary> |
| `Dictionary<string, Vector4> MaterialOverride` | 93 | summary>材质覆盖（材质参数名 -> 值）。</summary> |
| `string GetMeshPath(int lod)` | 96 | summary>获取指定 LOD 的网格路径。</summary> |

#### `YamaEngine.Gameplay.CharacterPart`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:106`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 角色部件：可挂载到骨骼插槽上的网格集合（头/躯干/手臂/腿/发型/胡须/饰品/服装）。 / 一个部件包含多个可选变体与材质覆盖。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 109 | summary>部件 Id。</summary> |
| `string Name` | 111 | summary>部件名称。</summary> |
| `CharacterPartSlot Slot` | 113 | summary>所属插槽。</summary> |
| `PartSocket? Socket` | 115 | summary>挂载插槽。</summary> |
| `List<CharacterPartVariant> Variants` | 117 | summary>可选变体列表。</summary> |
| `int CurrentVariantIndex` | 119 | summary>当前选中的变体索引。</summary> |
| `Dictionary<string, Vector4> MaterialOverride` | 121 | summary>部件级材质覆盖（覆盖该部件所有变体）。</summary> |
| `bool IsEnabled` | 123 | summary>是否启用。</summary> |
| `CharacterPartVariant? CurrentVariant` | 126 | summary>当前变体。</summary> |
| `string? GetCurrentMeshPath(int lod)` | 130 | summary>获取当前 LOD 下的网格路径。</summary> |

#### `YamaEngine.Gameplay.BlendShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:143`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 形变目标（BlendShape）：存储相对基础网格的逐顶点位移增量。 / 应用时：vertex = baseVertex + delta * weight。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 146 | summary>形变名称。</summary> |
| `string TargetMeshPath` | 148 | summary>目标网格文件路径（标识作用于哪个 EditableMesh）。</summary> |
| `List<(int Index, Vector3 Delta)> Deltas` | 150 | summary>逐顶点位移增量（顶点索引 -> 位移）。</summary> |
| `void Apply(List<Vector3> vertices, float weight)` | 153 | summary>把该形变按权重叠加到顶点缓冲（在已有的顶点基础上累加）。</summary> |
| `static BlendShape FromMeshes(string name, EditableMesh baseMesh, EditableMesh targetMesh)` | 164 | summary>从两个网格的差异构造形变（target - base）。</summary> |

#### `YamaEngine.Gameplay.CharacterMorph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:182`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 角色形变：一个 BlendShape 滑块（0~1 权重），归属某类别，可挂预设权重。 / 预设形变（脸型/眼型/鼻型/嘴型/体型）与形变预设（肌肉/肥胖/瘦弱/运动型）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 185 | summary>形变 Id。</summary> |
| `string Name` | 187 | summary>滑块名称。</summary> |
| `MorphCategory Category` | 189 | summary>类别。</summary> |
| `BlendShape? BlendShape` | 191 | summary>关联的 BlendShape。</summary> |
| `float Weight` | 193 | summary>当前权重（0~1）。</summary> |
| `float Min` | 195 | summary>最小权重。</summary> |
| `float Max` | 197 | summary>最大权重。</summary> |
| `Dictionary<MorphPreset, float> PresetWeights` | 199 | summary>预设权重（一键套用）。</summary> |
| `void SetWeight(float w)` | 202 | summary>设置权重并钳制到 [Min, Max]。</summary> |
| `void ApplyPreset(MorphPreset preset)` | 205 | summary>套用某预设。</summary> |

#### `YamaEngine.Gameplay.CharacterAppearance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:218`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 外观配置：肤色色相/眼睛颜色/毛发颜色/纹身/疤痕/妆容等材质参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 SkinColor` | 222 | summary>肤色基础色（线性 RGB）。</summary> |
| `float SkinHueShift` | 224 | summary>肤色色相偏移（-1~1）。</summary> |
| `float SkinSaturation` | 226 | summary>肤色饱和度（0~2）。</summary> |
| `float SkinBrightness` | 228 | summary>肤色亮度（0~2）。</summary> |
| `Vector3 EyeColor` | 232 | summary>眼睛虹膜颜色。</summary> |
| `Vector3 HairColor` | 236 | summary>毛发颜色。</summary> |
| `Vector3 HairRootColor` | 238 | summary>毛发发根颜色（用于渐变）。</summary> |
| `bool MakeupEnabled` | 242 | summary>是否启用妆容。</summary> |
| `Vector3 LipstickColor` | 244 | summary>口红颜色。</summary> |
| `float LipstickIntensity` | 246 | summary>口红强度（0~1）。</summary> |
| `Vector3 BlushColor` | 248 | summary>腮红颜色。</summary> |
| `float BlushIntensity` | 250 | summary>腮红强度。</summary> |
| `Vector3 EyeshadowColor` | 252 | summary>眼影颜色。</summary> |
| `float EyeshadowIntensity` | 254 | summary>眼影强度。</summary> |
| `string TattooMaskPath` | 258 | summary>纹身遮罩纹理路径。</summary> |
| `float TattooIntensity` | 260 | summary>纹身强度（0~1）。</summary> |
| `string ScarMaskPath` | 262 | summary>疤痕遮罩纹理路径。</summary> |
| `float ScarIntensity` | 264 | summary>疤痕强度。</summary> |
| `float FrecklesIntensity` | 266 | summary>雀斑强度（0~1）。</summary> |
| `Dictionary<string, Vector4> ToMaterialParameters()` | 269 | summary>导出为材质参数字典（供渲染器读取并写入材质常量）。</summary> |
| `CharacterAppearance Clone()` | 287 | summary>深拷贝。</summary> |

#### `YamaEngine.Gameplay.CharacterPreset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:311`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 角色预设：体型/性别/肤色/发型/面部特征等可序列化配置，用于保存与加载。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 314 | summary>预设名称。</summary> |
| `Gender Gender` | 316 | summary>性别。</summary> |
| `BodyType BodyType` | 318 | summary>体型。</summary> |
| `Vector3 SkinTone` | 320 | summary>肤色。</summary> |
| `Guid HairStylePartId` | 322 | summary>发型部件 Id。</summary> |
| `Guid BeardPartId` | 324 | summary>胡须部件 Id。</summary> |
| `Dictionary<string, float> FacialFeatureMorphs` | 326 | summary>面部特征形变权重（形变名 -> 权重）。</summary> |
| `Dictionary<CharacterPartSlot, Guid> PartAssignments` | 328 | summary>各插槽部件分配（插槽 -> 部件 Id）。</summary> |
| `Dictionary<string, float> MorphWeights` | 330 | summary>全部形变权重（形变名 -> 权重）。</summary> |
| `CharacterAppearance Appearance` | 332 | summary>外观配置。</summary> |
| `CharacterPreset Clone()` | 342 | summary>深拷贝。</summary> |
| `void Save(string path)` | 360 | summary>保存到文件（JSON）。</summary> |
| `static CharacterPreset Load(string path)` | 367 | summary>从文件加载。</summary> |

#### `YamaEngine.Gameplay.CharacterConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:382`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 角色自定义运行时数据：持有部件、形变、外观、基础网格与骨骼，以及已挂载的部件实体。 / 由 CharacterCustomizationComponent 引用，由 CharacterCustomizationSystem 应用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 385 | summary>角色配置 Id。</summary> |
| `string Name` | 387 | summary>角色名称。</summary> |
| `Skeleton? Skeleton` | 389 | summary>骨架（用于计算骨骼插槽变换；可为 null）。</summary> |
| `SkeletonPose? BindPose` | 391 | summary>骨架绑定姿势。</summary> |
| `EditableMesh? BaseMesh` | 393 | summary>基础身体网格（形变作用对象）。</summary> |
| `List<Vector3> BasePositions` | 395 | summary>基础网格的原始顶点位置（形变重算基准）。</summary> |
| `Dictionary<CharacterPartSlot, CharacterPart> Parts` | 397 | summary>各插槽的部件（插槽 -> 部件）。</summary> |
| `List<CharacterMorph> Morphs` | 399 | summary>形变滑块列表。</summary> |
| `CharacterAppearance Appearance` | 401 | summary>外观配置。</summary> |
| `CharacterPreset Preset` | 403 | summary>当前预设。</summary> |
| `Dictionary<CharacterPartSlot, int> AttachedPartEntities` | 405 | summary>已挂载的部件实体 Id（插槽 -> 实体 Id）。</summary> |
| `int CurrentLod` | 407 | summary>当前 LOD（0=最低/远 .. N=最高/近）。</summary> |
| `Dictionary<string, Vector4> MaterialParameters` | 409 | summary>当前生效的材质参数（外观应用后生成，供渲染器读取）。</summary> |
| `void CaptureBasePositions()` | 412 | summary>初始化基础位置快照（在设置 BaseMesh 后调用一次）。</summary> |
| `CharacterMorph? FindMorph(string name)` | 420 | summary>按名称查找形变。</summary> |
| `CharacterPart? GetPart(CharacterPartSlot slot)` | 427 | summary>获取某插槽的部件。</summary> |

#### `YamaEngine.Gameplay.CharacterCustomizationComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:439`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 角色自定义组件（ECS）。挂载到角色实体上，引用 CharacterConfig， / 并用脏标记驱动系统按需应用部件/形变/外观。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CharacterConfig? Config` | 442 | summary>角色自定义运行时数据。</summary> |
| `bool PartsDirty` | 445 | summary>部件有变更（挂载/卸载/替换）。</summary> |
| `bool MorphsDirty` | 448 | summary>形变权重有变更。</summary> |
| `bool AppearanceDirty` | 451 | summary>外观配置有变更。</summary> |
| `bool LodDirty` | 454 | summary>LOD 有变更（驱动部件 LOD 同步）。</summary> |

#### `YamaEngine.Gameplay.CharacterCustomizationSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:461`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 角色自定义系统（ECS ISystem）。每帧对带有 CharacterCustomizationComponent 的 / 角色实体应用：部件挂载/替换、形变目标、外观材质参数、部件 LOD 同步。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 467 | summary>系统名称。</summary> |
| `void SetCameraPosition(Vector3 position)` | 470 | summary>外部注入摄像机位置（用于部件 LOD 同步）。</summary> |
| `void ClearCameraPosition()` | 477 | summary>清除外部摄像机位置。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 480 | summary>每帧更新。</summary> |

#### `YamaEngine.Gameplay.CharacterCustomizer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:669`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 角色自定义器：针对单个角色实体的运行时 API，封装部件/形变/外观/预设/随机生成。 / 内部修改 CharacterConfig 并通过脏标记驱动 CharacterCustomizationSystem 应用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CharacterCustomizer(EntityComponentSystem ecs, int entityId)` | 675 | summary>构造：绑定角色实体（须已挂载 CharacterCustomizationComponent）。</summary> |
| `CharacterConfig Config` | 684 | summary>角色配置。</summary> |
| `void SetPart(CharacterPartSlot slot, Guid partId)` | 717 | summary>设置某插槽的部件（按部件 Id 选择；若不存在则移除该插槽部件）。</summary> |
| `void SetPartVariant(CharacterPartSlot slot, int variantIndex)` | 742 | summary>切换某插槽部件的变体（按变体索引）。</summary> |
| `void RemovePart(CharacterPartSlot slot)` | 753 | summary>移除某插槽部件。</summary> |
| `void SetMorph(string morphName, float weight)` | 761 | summary>设置形变权重（按名称）。</summary> |
| `void ApplyMorphPreset(MorphPreset preset)` | 772 | summary>套用形变预设。</summary> |
| `void SetAppearance(string param, float value)` | 781 | summary>设置外观参数（浮点类）。</summary> |
| `void SetAppearance(string param, Vector3 value)` | 801 | summary>设置外观参数（向量类）。</summary> |
| `void SetMakeupEnabled(bool enabled)` | 819 | summary>启用/禁用妆容。</summary> |
| `void SavePreset(string path)` | 828 | summary>从当前配置生成预设并保存到文件。</summary> |
| `void LoadPreset(string path)` | 841 | summary>从文件加载预设并应用到当前配置。</summary> |
| `void Randomize(int seed)` | 863 | summary>随机生成外观（性别/体型/肤色/毛发/眼睛/形变/妆容）。</summary> |

#### `YamaEngine.Gameplay.DnaSystem`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:927`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / DNA 遗传系统：基于父母双方预设，按简单孟德尔式随机继承 + 轻微突变， / 生成后代角色预设。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static CharacterPreset GenerateOffspring(CharacterPreset parentA, CharacterPreset parentB, int seed = -1)` | 933 | summary>由两位父母预设生成后代预设。</summary> |

#### `YamaEngine.Gameplay.CharacterMeshMerger`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/CharacterCustomization.cs:1013`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 角色网格合并器：把多个部件网格（按各自插槽变换）烘焙合并为单一 EditableMesh。 / 用于把角色身体 + 各部件合并为一张可整体蒙皮/绘制网格。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static EditableMesh Merge(List<EditableMesh> meshes, List<Matrix4x4> transforms)` | 1019 | summary>合并多个网格。</summary> |
| `static EditableMesh MergeCharacter(CharacterConfig cfg)` | 1072 | summary>合并一个角色的基础网格与所有已启用部件网格（按插槽变换）。</summary> |

### 源文件 `YamaEngine/Gameplay/CinematicCameraSystem.cs`

该文件 1000 行；下列 20 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.Physics`

#### `YamaEngine.Gameplay.CameraViewMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>摄像机视角模式。决定基础跟随几何与默认参数。</summary>

#### `YamaEngine.Gameplay.CameraBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>摄像机混合方式，控制两台相机之间切换时的过渡。</summary>

#### `YamaEngine.Gameplay.EaseType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:62`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>缓动函数类型，用于 CameraBlendMode.Ease。</summary>

#### `YamaEngine.Gameplay.CameraComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:75`
- 继承/泛型尾缀：`: ActorComponent`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 基础相机组件。挂在 Actor 上，提供视图矩阵、投影矩阵与可调参数。 / 它是 SpringArm 与 CinematicCamera 的共同基类。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FieldOfView` | 78 | summary>垂直视场角（度）。</summary> |
| `float AspectRatio` | 81 | summary>宽高比（宽 / 高）。</summary> |
| `float NearClip` | 84 | summary>近裁剪面距离（米）。</summary> |
| `float FarClip` | 87 | summary>远裁剪面距离（米）。</summary> |
| `bool IsOrthographic` | 90 | summary>是否使用正交投影（俯视 / 侧视常用）。</summary> |
| `float OrthographicSize` | 93 | summary>正交投影半高（世界单位）。</summary> |
| `bool IsMain` | 96 | summary>是否作为主相机输出到屏幕。</summary> |
| `Vector3 LocalOffset` | 99 | summary>相机的局部位置偏移（相对于所属 Actor）。</summary> |
| `virtual void SetWorldTransform(Vector3 position, Quaternion rotation)` | 102 | summary>写入最终世界变换（基类空实现，CinematicCamera 覆盖以合并抖动）。</summary> |
| `CameraViewMode ViewMode` | 108 | summary>当前视角模式。</summary> |
| `Actor? Target` | 111 | summary>跟随目标 Actor（通常是被观察的 Pawn）。</summary> |
| `Vector3 WorldPosition` | 118 | summary>相机在世界空间中的位置。</summary> |
| `Quaternion WorldRotation` | 121 | summary>相机在世界空间中的朝向。</summary> |
| `Vector3 Forward` | 124 | summary>相机前向（看向的方向）。</summary> |
| `Vector3 Right` | 127 | summary>相机右向。</summary> |
| `Vector3 Up` | 130 | summary>相机上向。</summary> |
| `Matrix4x4 ViewMatrix` | 133 | summary>计算视图矩阵（世界 → 观察）。</summary> |
| `Matrix4x4 ProjectionMatrix` | 144 | summary>计算投影矩阵（观察 → 裁剪）。</summary> |
| `Matrix4x4 ViewProjection` | 156 | summary>视图 × 投影组合矩阵。</summary> |
| `virtual void UpdateTransform(float deltaTime)` | 161 | summary> |
| `override void OnTick(float deltaTime)` | 203 |  |
| `static Quaternion LookRotation(Vector3 forward, Vector3 up)` | 206 | summary>用前向与上向构造朝向四元数。</summary> |

#### `YamaEngine.Gameplay.SpringArmComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:233`
- 继承/泛型尾缀：`: ActorComponent`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 弹簧臂组件。负责在相机与目标之间插入一段"臂"，提供： / - 延迟跟随（位置 / 朝向的弹簧阻尼平滑）

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TargetArmLength` | 236 | summary>弹簧臂长度（米）。</summary> |
| `Vector3 SocketOffset` | 239 | summary>插座偏移（在臂端坐标系下）。</summary> |
| `float PositionLag` | 242 | summary>位置延迟系数（0=瞬时跟随，1=几乎不跟随）。</summary> |
| `float RotationLag` | 245 | summary>朝向延迟系数。</summary> |
| `bool DoCollisionTest` | 248 | summary>是否启用碰撞回缩。</summary> |
| `float ProbeRadius` | 251 | summary>碰撞探测用的球体半径。</summary> |
| `float MinArmLength` | 254 | summary>碰撞回缩时保留的最小臂长。</summary> |
| `PhysicsWorld? PhysicsWorld` | 257 | summary>关联的物理世界（用于碰撞射线/球体探测）。</summary> |
| `Vector3 SocketWorldPosition` | 265 | summary>当前臂端世界位置（含碰撞回缩后的实际位置）。</summary> |
| `Quaternion SocketWorldRotation` | 268 | summary>当前臂端世界朝向。</summary> |
| `float CurrentArmLength` | 271 | summary>当前实际臂长（可能因碰撞短于 TargetArmLength）。</summary> |
| `override void OnTick(float deltaTime)` | 273 |  |
| `void AttachCamera(CameraComponent camera)` | 326 | summary>把指定相机组件绑定到本弹簧臂的臂端。</summary> |
| `void Reset()` | 340 | summary>重置平滑状态（用于瞬移后的重新锚定）。</summary> |

#### `YamaEngine.Gameplay.CinematicCameraSettings`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:353`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 电影相机参数集合。模仿真实摄影机的物理量，用于景深 / 曝光 / 动态模糊等后处理。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FocalLengthMm` | 356 | summary>焦距（毫米）。影响 FOV 与景深。</summary> |
| `float ApertureFStop` | 359 | summary>光圈 f 值（如 1.8 / 2.8 / 5.6）。越小光圈越大，景深越浅。</summary> |
| `float ShutterSpeed` | 362 | summary>快门速度（秒的倒数，如 1/60 = 0.0167）。</summary> |
| `float ISO` | 365 | summary>感光度 ISO。</summary> |
| `float FocusDistance` | 368 | summary>对焦距离（米）。</summary> |
| `bool EnableDepthOfField` | 371 | summary>是否启用景深。</summary> |
| `float BokehIntensity` | 374 | summary>景深模糊强度（后处理用）。</summary> |
| `static CinematicCameraSettings Default` | 377 | summary>默认配置（50mm / f2.8 / 1/60 / ISO 400）。</summary> |
| `readonly float ComputeHorizontalFOV(float sensorWidthMm = 36f)` | 391 | summary> |
| `readonly float ComputeEV100()` | 397 | summary>计算曝光值 EV100。</summary> |

#### `YamaEngine.Gameplay.CinematicCamera`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:408`
- 继承/泛型尾缀：`: CameraComponent`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 电影摄像机。在 CameraComponent 基础上附加电影参数、景深控制，并可由修改器/抖动进一步 / 调整最终输出变换。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CinematicCameraSettings CinematicSettings` | 411 | summary>电影参数。</summary> |
| `SpringArmComponent? SpringArm` | 414 | summary>绑定的弹簧臂（可选）。若设置，则变换由弹簧臂驱动。</summary> |
| `Vector3? LookAtTarget` | 417 | summary>Look-At 约束目标（世界位置）。设置后相机会始终注视该点。</summary> |
| `Vector3 LookAtUp` | 420 | summary>Look-At 上向量。</summary> |
| `float LookAtLag` | 423 | summary>Look-At 平滑系数（0=瞬时，1=极慢）。</summary> |
| `Vector3 ShakeOffset` | 430 | summary>抖动产生的位置偏移（已应用衰减）。</summary> |
| `Quaternion ShakeRotation` | 433 | summary>抖动产生的旋转偏移。</summary> |
| `override void SetWorldTransform(Vector3 position, Quaternion rotation)` | 436 | summary>外部写入最终世界变换（供 SpringArm / 系统调用）。</summary> |
| `override void UpdateTransform(float deltaTime)` | 456 |  |
| `Vector3 FinalWorldPosition` | 501 | summary>抖动/约束叠加后的最终世界位置（供渲染读取）。</summary> |
| `Quaternion FinalWorldRotation` | 502 |  |
| `Matrix4x4 FinalViewMatrix` | 503 |  |

#### `YamaEngine.Gameplay.ShakeDecay`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:527`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>抖动衰减方式。</summary>

#### `YamaEngine.Gameplay.CameraShake`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:538`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>摄像机抖动基类。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 PositionAmplitude = Vector3.One * 0.1f` | 541 | summary>位置幅度（世界单位）。</summary> |
| `Vector3 RotationAmplitude = new(1f, 1f, 1f)` | 544 | summary>旋转幅度（度）。</summary> |
| `float Frequency = 10f` | 547 | summary>抖动频率（Hz）。</summary> |
| `ShakeDecay Decay = ShakeDecay.Exponential` | 550 | summary>衰减方式。</summary> |
| `float Duration = 0.5f` | 553 | summary>衰减时长（秒），0 表示瞬时。</summary> |
| `float Elapsed` | 556 | summary>已运行时间。</summary> |
| `bool IsFinished` | 559 | summary>是否已完成。</summary> |
| `float ComputeBlend(float dt)` | 562 | summary>计算当前衰减系数（0..1）。</summary> |
| `abstract (Vector3 offset, Quaternion rotation) Sample(float dt)` | 577 | summary>子类实现：根据时间与衰减生成 (位置偏移, 旋转偏移四元数)。</summary> |

#### `YamaEngine.Gameplay.NoiseCameraShake`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:581`
- 继承/泛型尾缀：`: CameraShake`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>噪声驱动的摄像机抖动（伪 Perlin，由多频正弦叠加近似）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NoiseCameraShake()` | 585 |  |
| `override (Vector3, Quaternion) Sample(float dt)` | 593 |  |

#### `YamaEngine.Gameplay.CurveCameraShake`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:611`
- 继承/泛型尾缀：`: CameraShake`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>曲线驱动的摄像机抖动（使用预置衰减包络）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float AttackRatio = 0.1f` | 614 | summary>包络函数：攻击时间占比。</summary> |
| `override (Vector3, Quaternion) Sample(float dt)` | 616 |  |

#### `YamaEngine.Gameplay.CameraModifier`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:645`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 摄像机修改器基类。修改器以栈的方式叠加在相机之上，可对最终视图变换做进一步调整 / （例如固定方向、抖动、特殊视角）。每个修改器有自己的优先级与启用状态。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Priority` | 648 | summary>优先级（越大越后处理，越接近最终输出）。</summary> |
| `bool Enabled` | 651 | summary>是否启用。</summary> |
| `bool IsDestroyed` | 654 | summary>是否已销毁（不再参与处理）。</summary> |
| `abstract (Vector3 position, Quaternion rotation) Modify(` | 657 | summary>对输入变换做修改并返回输出变换。</summary> |
| `virtual void Destroy()` | 661 | summary>销毁本修改器。</summary> |

#### `YamaEngine.Gameplay.FixedOffsetModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:665`
- 继承/泛型尾缀：`: CameraModifier`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>固定偏移修改器：在最终位置上叠加一个固定偏移。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Offset = Vector3.Zero` | 667 |  |
| `override (Vector3, Quaternion) Modify(Vector3 inPosition, Quaternion inRotation, float dt)` | 669 |  |

#### `YamaEngine.Gameplay.CameraModifierStack`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:676`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 摄像机修改器栈。按优先级排序，依次调用 Modify。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Add(CameraModifier modifier)` | 680 |  |
| `bool Remove(CameraModifier modifier)` | 687 |  |
| `void ClearDestroyed()` | 689 |  |
| `(Vector3 position, Quaternion rotation) Apply(` | 695 | summary>依次应用所有启用的修改器。</summary> |

#### `YamaEngine.Gameplay.CameraBlendState`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:714`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 一次摄像机混合的描述：从 A 相机过渡到 B 相机。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CinematicCamera From` | 716 |  |
| `CinematicCamera To` | 717 |  |
| `CameraBlendMode Mode` | 718 |  |
| `EaseType Ease` | 719 |  |
| `float Duration` | 720 |  |
| `float Elapsed` | 721 |  |
| `bool Active` | 722 |  |
| `readonly float Alpha` | 725 | summary>混合进度 0..1。</summary> |

#### `YamaEngine.Gameplay.CameraBlending`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:729`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>多摄像机混合管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void BlendTo(CinematicCamera from, CinematicCamera to, CameraBlendMode mode,` | 734 | summary>触发一次混合。</summary> |
| `void CutTo(CinematicCamera to)` | 750 | summary>硬切：立即切换到目标相机。</summary> |
| `bool IsBlending` | 761 | summary>当前混合是否仍在进行。</summary> |
| `CinematicCamera? Update(float dt)` | 764 | summary>推进混合并返回当前应使用的相机（混合中则返回 To，并在其上注入插值变换）。</summary> |

#### `YamaEngine.Gameplay.RigType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:806`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>摇臂类型。</summary>

#### `YamaEngine.Gameplay.CameraRig`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:812`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 摄像机摇臂/轨道/起重机。沿预设路径驱动一个锚点 Actor，相机挂在锚点上， / 用于实现电影感运镜。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RigType Type` | 815 | summary>摇臂类型。</summary> |
| `Actor? RigActor` | 818 | summary>锚点 Actor（相机挂载点）。</summary> |
| `Vector3 TrackStart` | 821 | summary>轨道起点（世界坐标）。</summary> |
| `Vector3 TrackEnd` | 824 | summary>轨道终点（世界坐标）。</summary> |
| `float CraneArmLength` | 827 | summary>起重机臂长（米）。</summary> |
| `float CranePitch` | 830 | summary>起重机臂俯仰角（度）。</summary> |
| `float Progress` | 833 | summary>运动进度 0..1（外部驱动）。</summary> |
| `bool Loop` | 836 | summary>是否循环（轨道用）。</summary> |
| `float Speed` | 839 | summary>前进速度（进度/秒）。</summary> |
| `void Update(float dt)` | 844 | summary>每帧推进摇臂。</summary> |

#### `YamaEngine.Gameplay.CameraCollision`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:884`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 摄像机碰撞工具。除了弹簧臂内置的回缩，这里提供更完整的穿透回缩逻辑： / 当目标与相机之间被遮挡时，把相机拉到命中点前方，避免穿墙。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 ResolvePenetration(PhysicsWorld physics, Vector3 target,` | 895 | summary> |

#### `YamaEngine.Gameplay.CinematicCameraSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/CinematicCameraSystem.cs:924`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 电影摄像机系统。每帧： / 1. 更新所有 CinematicCamera（含弹簧臂 / Look-At / 电影参数）

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 932 |  |
| `CameraBlending Blending` | 934 |  |
| `CameraRig Rig` | 935 |  |
| `void Register(CinematicCamera camera)` | 938 | summary>注册一个电影摄像机。</summary> |
| `bool Unregister(CinematicCamera camera)` | 941 | summary>注销。</summary> |
| `void PlayShake(CinematicCamera camera, CameraShake shake)` | 944 | summary>为指定相机播放抖动。</summary> |
| `CameraModifierStack GetModifiers(CinematicCamera camera)` | 951 | summary>为指定相机获取（或创建）修改器栈。</summary> |
| `void BlendTo(CinematicCamera from, CinematicCamera to, CameraBlendMode mode,` | 962 | summary>请求混合到新相机。</summary> |
| `void CutTo(CinematicCamera to)` | 967 | summary>硬切到新相机。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 969 |  |

### 源文件 `YamaEngine/Gameplay/DialogueSystem.cs`

该文件 1198 行；下列 17 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Text`, `YamaEngine.Audio`, `YamaEngine.Core`, `YamaEngine.ECS`, `YamaEngine.UI`

#### `YamaEngine.Gameplay.DialogueNodeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>对话节点类型, 决定节点在对话流中的行为。</summary>

#### `YamaEngine.Gameplay.DialogueVariableScope`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:58`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>对话变量作用域。</summary>

#### `YamaEngine.Gameplay.DialogueVariableType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>对话变量值类型。</summary>

#### `YamaEngine.Gameplay.DialogueConditionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>对话条件类型。</summary>

#### `YamaEngine.Gameplay.DialogueCameraMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:85`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>对话摄像机镜头模式。</summary>

#### `YamaEngine.Gameplay.DialogueVariable`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:107`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话变量。支持全局 / 本地作用域, 以及布尔 / 整数 / 浮点 / 字符串四种类型。 / 全局变量由 <see cref="DialogueSystem"/> 统一管理并持久化, 本地变量随对话图生命周期存在。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 110 | summary>变量名 (键)。</summary> |
| `DialogueVariableScope Scope` | 112 | summary>作用域。</summary> |
| `DialogueVariableType Type` | 114 | summary>值类型。</summary> |
| `object? Value` | 119 | summary>当前值 (运行时读写)。</summary> |
| `bool AsBoolean()` | 146 |  |
| `int AsInteger()` | 147 |  |
| `float AsFloat()` | 148 |  |
| `string AsString()` | 149 |  |
| `static DialogueVariable Bool(string name, bool value, DialogueVariableScope scope = DialogueVariableScope.Local)` | 152 | summary>创建布尔变量。</summary> |
| `static DialogueVariable Int(string name, int value, DialogueVariableScope scope = DialogueVariableScope.Local)` | 156 | summary>创建整数变量。</summary> |
| `static DialogueVariable Float(string name, float value, DialogueVariableScope scope = DialogueVariableScope.Local)` | 160 | summary>创建浮点变量。</summary> |
| `static DialogueVariable String(string name, string value, DialogueVariableScope scope = DialogueVariableScope.Local)` | 164 | summary>创建字符串变量。</summary> |

#### `YamaEngine.Gameplay.DialogueCondition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:176`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话条件。用于分支节点与选项的前置判断, 支持变量比较 / 物品 / 任务 / 关系 / 标志检查。 / 评估逻辑由 <see cref="DialogueSystem.EvaluateCondition"/> 执行, 可注入外部查询回调。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DialogueConditionType Type` | 179 | summary>条件类型。</summary> |
| `string Key` | 182 | summary>变量名 / 物品ID / 任务ID / 角色ID (取决于 Type)。</summary> |
| `string Operator` | 184 | summary>比较运算符 (VariableCompare 时使用)。</summary> |
| `string TargetValue` | 186 | summary>比较目标值。</summary> |
| `float Threshold` | 189 | summary>关系/好感度阈值 (RelationshipCheck 时使用)。</summary> |
| `static Func<DialogueCondition, DialogueSystem, bool>? ExternalEvaluator` | 195 | summary> |
| `bool Evaluate(DialogueSystem system)` | 198 | summary>评估此条件是否满足 (委托给外部评估器或默认实现)。</summary> |

#### `YamaEngine.Gameplay.DialogueSpeaker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:213`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 说话者。描述一个参与对话的角色, 包含显示名 / 头像 / 语音配置 / 口型动画绑定。 / 一个对话图可包含多个说话者。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string CharacterId` | 216 | summary>角色唯一 ID。</summary> |
| `string DisplayName` | 218 | summary>显示名 (可为本地化键, 由 Localization 查找)。</summary> |
| `string PortraitTexture` | 220 | summary>头像纹理资源名。</summary> |
| `Vector4 PortraitTint = Vector4.One` | 222 | summary>头像边框颜色 (UI 显示用)。</summary> |
| `string VoiceClipName` | 225 | summary>默认语音音频片段名 (在 AudioSystem 中注册)。</summary> |
| `float VoiceVolume` | 227 | summary>语音音量倍数。</summary> |
| `float VoicePitch` | 229 | summary>语音音调倍数。</summary> |
| `string LipSyncBoneName` | 232 | summary>口型动画绑定 (骨骼/BlendShape 名称)。</summary> |
| `float LipSyncMaxOpen` | 234 | summary>口型动画最大张合度。</summary> |
| `Vector3 WorldPosition` | 237 | summary>说话者位置 (世界坐标, 用于 3D 语音定位)。</summary> |
| `string GetLocalizedDisplayName()` | 240 | summary>获取本地化后的显示名。</summary> |

#### `YamaEngine.Gameplay.DialogueChoice`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:258`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话选择项。用于 Choice 类型节点, 玩家选择后跳转到目标节点, / 并可设置结果标志 / 触发动作。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Text` | 261 | summary>选项文本 (可为本地化键)。</summary> |
| `DialogueCondition? Condition` | 263 | summary>显示此选项所需满足的前置条件 (null 表示无条件)。</summary> |
| `string TargetNodeId` | 265 | summary>选择后跳转的目标节点 Id (空表示结束对话)。</summary> |
| `List<KeyValuePair<string, string>> ResultFlags` | 267 | summary>选择后设置的结果标志 (Key=Value 形式)。</summary> |
| `string ActionEvent` | 269 | summary>选择后触发的动作事件名。</summary> |
| `string GetLocalizedText()` | 272 | summary>获取本地化后的选项文本。</summary> |

#### `YamaEngine.Gameplay.DialogueNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:288`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话节点。对话图中的一个节点, 携带节点类型 / 说话者 / 文本 / 语音 / 动画表情触发 / 摄像机镜头 / 下一节点列表等数据。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 291 | summary>节点唯一 Id。</summary> |
| `DialogueNodeType Type` | 293 | summary>节点类型。</summary> |
| `string SpeakerId` | 296 | summary>说话者角色 Id (引用 DialogueGraph.Speakers 中的条目)。</summary> |
| `string Text` | 298 | summary>文本内容 (可为本地化键或直接文本)。</summary> |
| `string VoiceClip` | 300 | summary>语音音频片段名 (在 AudioSystem 中注册, 空表示无语音)。</summary> |
| `string AnimationTrigger` | 303 | summary>动画触发 (如 "Talk"/"Wave", 由动画系统响应)。</summary> |
| `string ExpressionTrigger` | 305 | summary>表情触发 (如 "Happy"/"Angry", 由表情系统响应)。</summary> |
| `DialogueCameraMode CameraMode` | 308 | summary>摄像机镜头模式。</summary> |
| `List<string> NextNodeIds` | 311 | summary>下一节点列表 (Text 节点通常只有一个; Choice 节点的选项各自带目标)。</summary> |
| `List<DialogueChoice> Choices` | 313 | summary>本节点的选择项 (仅 Choice 类型节点使用)。</summary> |
| `DialogueCondition? BranchCondition` | 316 | summary>分支条件 (Branch 节点: 满足条件跳 NextNodeIds[0], 否则 [1])。</summary> |
| `DialogueCondition? Condition` | 318 | summary>Condition 节点的条件。</summary> |
| `List<KeyValuePair<string, string>> SetFlags` | 320 | summary>SetFlag 节点要设置的标志列表。</summary> |
| `string ActionEvent` | 322 | summary>Action 节点要触发的动作事件名。</summary> |
| `string EventTag` | 324 | summary>Event 节点要广播的事件标签。</summary> |
| `string GetLocalizedText()` | 327 | summary>获取本地化后的节点文本 (对接 LocalizationSystem)。</summary> |
| `bool IsExitNode` | 336 | summary>是否为出口节点 (无下一节点)。</summary> |

#### `YamaEngine.Gameplay.DialogueGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:348`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话图。由若干 <see cref="DialogueNode"/> 组成的有向图, / 持有入口节点与出口节点, 以及参与对话的说话者集合。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 351 | summary>图唯一 Id。</summary> |
| `string Name` | 353 | summary>图名。</summary> |
| `Dictionary<string, DialogueNode> Nodes` | 356 | summary>节点字典 (Id -> Node)。</summary> |
| `Dictionary<string, DialogueSpeaker> Speakers` | 358 | summary>参与对话的说话者 (CharacterId -> Speaker)。</summary> |
| `string EntryNodeId` | 361 | summary>入口节点 Id。</summary> |
| `List<string> ExitNodeIds` | 363 | summary>出口节点 Id 列表 (到达即结束对话)。</summary> |
| `List<DialogueVariable> LocalVariables` | 366 | summary>本地变量初始值 (对话开始时初始化)。</summary> |
| `void AddNode(DialogueNode node)` | 369 | summary>添加节点。</summary> |
| `void AddSpeaker(DialogueSpeaker speaker)` | 377 | summary>添加说话者。</summary> |
| `DialogueNode? GetEntryNode()` | 384 | summary>获取入口节点。</summary> |
| `DialogueNode? GetNode(string id)` | 388 | summary>按 Id 获取节点。</summary> |
| `DialogueSpeaker? GetSpeaker(string characterId)` | 392 | summary>获取说话者。</summary> |
| `List<string> Validate()` | 397 | summary>验证图完整性 (入口存在 / 无悬空跳转)。</summary> |

#### `YamaEngine.Gameplay.DialogueHistoryEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:425`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>对话历史条目, 记录一句已播放的台词。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string GraphId` | 428 | summary>所属对话图 Id。</summary> |
| `string NodeId` | 430 | summary>节点 Id。</summary> |
| `string SpeakerName` | 432 | summary>说话者名。</summary> |
| `string Text` | 434 | summary>台词文本 (已本地化)。</summary> |
| `DateTime Timestamp` | 436 | summary>播放时间戳。</summary> |
| `string? SelectedChoiceText` | 438 | summary>玩家是否做出了选择 (Choice 节点时记录所选选项文本)。</summary> |

#### `YamaEngine.Gameplay.DialogueHistory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:444`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话历史。记录已播放的对话条目, 用于回顾与跳过已读对话。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 450 | summary>历史条目数。</summary> |
| `IReadOnlyList<DialogueHistoryEntry> Entries` | 452 | summary>只读条目列表。</summary> |
| `void Add(DialogueHistoryEntry entry)` | 455 | summary>记录一条对话历史。</summary> |
| `bool HasSeenNode(string nodeId)` | 463 | summary>某节点是否已播放过 (用于跳过已读)。</summary> |
| `void Clear()` | 466 | summary>清空历史。</summary> |
| `string ExportText()` | 473 | summary>导出历史为纯文本 (用于日志 / 调试)。</summary> |

#### `YamaEngine.Gameplay.DialogueComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:493`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话 ECS 组件。挂在触发对话的实体上, 标记其正在参与对话, / 并持有对 <see cref="DialogueSystem"/> 的引用。遵循引擎 ECS 约定: 组件为 struct。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DialogueSystem? System` | 496 | summary>对话系统实例引用 (由世界持有)。</summary> |
| `string SpeakerId` | 498 | summary>该实体参与对话的说话者 Id。</summary> |
| `bool InDialogue` | 500 | summary>是否正在对话中。</summary> |
| `string ActiveGraphId` | 502 | summary>当前对话图 Id。</summary> |

#### `YamaEngine.Gameplay.DialogueSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:513`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话系统核心。管理对话图库 / 变量 / 标志, 驱动对话流程, / 并与本地化 / 音频 / UI 系统对接。提供开始 / 推进 / 选择 / 条件评估等接口。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DialogueHistory History` | 531 | summary>对话历史。</summary> |
| `DialogueGraph? ActiveGraph` | 533 | summary>当前对话图。</summary> |
| `DialogueNode? CurrentNode` | 535 | summary>当前节点。</summary> |
| `bool IsActive` | 537 | summary>是否正在对话中。</summary> |
| `IReadOnlyList<DialogueSpeaker> Participants` | 539 | summary>当前参与对话的说话者。</summary> |
| `event Action<string>? OnDialogueStart` | 543 | summary>对话开始事件。参数: 对话图 Id。</summary> |
| `event Action<DialogueNode>? OnNodeEnter` | 545 | summary>进入节点事件。参数: 节点。</summary> |
| `Action<int>? OnChoiceSelected` | 547 | summary>玩家选择选项事件。参数: 选项索引。</summary> |
| `event Action? OnDialogueEnd` | 549 | summary>对话结束事件。</summary> |
| `event Action<string>? OnActionTriggered` | 551 | summary>节点动作触发事件。参数: 动作事件名。</summary> |
| `event Action<string>? OnEventBroadcast` | 553 | summary>节点事件广播。参数: 事件标签。</summary> |
| `DialogueSystem(AudioSystem? audio = null)` | 556 | summary>创建对话系统。传入音频系统以播放语音 (可为 null)。</summary> |
| `void RegisterGraph(DialogueGraph graph)` | 564 | summary>注册一个对话图。</summary> |
| `DialogueGraph? GetGraph(string graphId)` | 570 | summary>按 Id 获取对话图。</summary> |
| `void SetVariable(DialogueVariable variable)` | 577 | summary>设置变量 (自动按作用域分发到全局/本地存储)。</summary> |
| `DialogueVariable? GetVariable(string name)` | 585 | summary>获取变量值。</summary> |
| `T GetVariable<T>(string name, T defaultValue = default!)` | 593 | summary>获取变量值 (类型化便捷方法)。</summary> |
| `void SetFlag(string flagName, bool value = true)` | 612 | summary>设置剧情标志 (布尔全局变量)。</summary> |
| `bool HasFlag(string flagName)` | 620 | summary>检查剧情标志是否已设置。</summary> |
| `void ClearFlags()` | 623 | summary>清除所有剧情标志 (调试用)。</summary> |
| `bool EvaluateCondition(DialogueCondition condition)` | 631 | summary> |
| `bool StartDialogue(string graphId, List<DialogueSpeaker>? participants = null)` | 705 | summary> |
| `void Advance()` | 829 | summary> |
| `void SelectChoice(int index)` | 840 | summary> |
| `List<DialogueChoice> GetAvailableChoices()` | 870 | summary>获取当前节点的可选选项 (过滤掉条件不满足的)。</summary> |
| `void EndDialogue()` | 883 | summary>结束当前对话。</summary> |
| `void StopVoice()` | 913 | summary>停止所有正在播放的语音。</summary> |
| `void Update(float dt)` | 921 | summary>每帧更新 (主要用于 UI 打字机推进, 由 ECS 系统调用)。</summary> |

#### `YamaEngine.Gameplay.DialogueUIController`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:934`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话 UI 控制器。基于引擎 UMG Widget 系统, 实现对话框显示/隐藏、 / 打字机逐字效果、选项按钮动态生成、说话者头像与名称显示。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TypewriterSpeed` | 952 | summary>打字机每字间隔 (秒)。</summary> |
| `bool IsTyping` | 954 | summary>是否正在播放打字机效果。</summary> |
| `bool IsVisible` | 956 | summary>对话框是否可见。</summary> |
| `Func<string, int, TextWidget>? CreateChoiceButton` | 959 | summary>选项按钮生成回调 (由外部 UI 系统实现具体按钮创建)。</summary> |
| `Action<string, Vector4>? OnShowPortrait` | 962 | summary>头像显示回调 (参数: 头像纹理名, 边框色)。</summary> |
| `DialogueUIController(DialogueSystem system, AudioSystem? audio = null)` | 967 | summary>创建控制器。</summary> |
| `void BindWidgets(PanelWidget rootPanel, TextWidget speakerNameText, PanelWidget choicePanel)` | 979 | summary>绑定 UI 控件根面板与子控件。</summary> |
| `void Update(float dt)` | 1034 | summary>每帧更新打字机效果 (由游戏主循环调用)。</summary> |
| `void SkipTypewriter()` | 1050 | summary>立即显示全部文本 (跳过打字机)。</summary> |
| `void Show()` | 1107 | summary>显示对话框。</summary> |
| `void Hide()` | 1114 | summary>隐藏对话框。</summary> |
| `void HandleClick()` | 1122 | summary>处理玩家点击 (推进对话或完成打字机)。</summary> |
| `void HandleChoiceSelect(int index)` | 1138 | summary>处理玩家选择选项。</summary> |
| `void Dispose()` | 1144 | summary>销毁控制器, 取消事件订阅。</summary> |

#### `YamaEngine.Gameplay.DialogueUpdateSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/DialogueSystem.cs:1160`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话 ECS 更新系统。实现 <see cref="ISystem"/>, 每帧驱动 / see cref="DialogueSystem.Update"/> 与 <see cref="DialogueUIController.Update"/>。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1163 | summary>系统名。</summary> |
| `DialogueUpdateSystem(DialogueSystem system, DialogueUIController? ui = null)` | 1171 | summary>创建系统。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 1178 | summary>每帧更新所有拥有 <see cref="DialogueComponent"/> 的实体。</summary> |

### 源文件 `YamaEngine/Gameplay/EffectsSystem.cs`

该文件 1008 行；下列 18 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.ECS`

#### `YamaEngine.Gameplay.Effects.GameplayTagManager`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary> / 标签管理器 —— 维护全局标签树, 负责注册/查询。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayTagNode Root` | 55 | summary>根节点。</summary> |
| `static int Count` | 58 | summary>已注册标签数。</summary> |
| `static bool IsRegistered(string fullName)` | 61 | summary>标签是否已注册。</summary> |
| `static GameplayTag RegisterNative(string fullName)` | 65 | summary>注册一个原生标签 (引擎/代码侧)。</summary> |
| `static GameplayTagNode? FindNode(string fullName)` | 89 | summary>按完整名查找节点。</summary> |

#### `YamaEngine.Gameplay.Effects.AttributeModifierOp`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:103`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary>属性修改器运算类型。</summary>

#### `YamaEngine.Gameplay.Effects.GameplayAttribute`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:129`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary> / 游戏属性 —— 持有基础值、当前值与修改器列表, 提供重算/钳制/事件。 / 计算公式:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 132 | summary>属性名。</summary> |
| `float BaseValue` | 134 | summary>基础值。</summary> |
| `float CurrentValue` | 136 | summary>当前值 (重算后)。</summary> |
| `float Min` | 138 | summary>最小钳制值。</summary> |
| `float Max` | 140 | summary>最大钳制值。</summary> |
| `event Action<string, float, float>? OnValueChanged` | 145 | summary>属性值变化事件。参数: (属性名, 旧值, 新值)。</summary> |
| `GameplayAttribute() : this("", 0f)` | 148 | summary>创建属性。</summary> |
| `GameplayAttribute(string name, float baseValue = 0f, float min = float.MinValue, float max = float.MaxValue)` | 151 | summary>创建属性。</summary> |
| `void AddModifier(AttributeModifier mod)` | 161 | summary>添加修改器。</summary> |
| `void RemoveModifiersFrom(int sourceHandle)` | 164 | summary>移除指定来源句柄的全部修改器。</summary> |
| `void ClearModifiers()` | 170 | summary>移除全部修改器。</summary> |
| `int ModifierCount` | 173 | summary>修改器数量。</summary> |
| `void Recalculate()` | 179 | summary> |
| `void SetBaseValue(float value)` | 209 | summary>直接设置基础值并重算。</summary> |
| `override string ToString()` | 216 | summary>快照当前修改器量值汇总 (调试用)。</summary> |

#### `YamaEngine.Gameplay.Effects.EEffectDurationPolicy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:236`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary>效果持续时间策略。</summary>

#### `YamaEngine.Gameplay.Effects.EStackingPolicy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:247`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary>效果堆叠策略。</summary>

#### `YamaEngine.Gameplay.Effects.EffectModifierDef`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:258`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary>效果修改器定义 (在效果定义中, 运行时转化为 AttributeModifier)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AttributeName` | 261 | summary>目标属性名。</summary> |
| `AttributeModifierOp Op` | 263 | summary>运算类型。</summary> |
| `float Magnitude` | 265 | summary>量值。</summary> |

#### `YamaEngine.Gameplay.Effects.GameplayEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:271`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary> / 游戏效果定义 —— 描述对属性的修改方式与生命周期。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 274 | summary>效果名。</summary> |
| `EEffectDurationPolicy DurationPolicy` | 276 | summary>持续时间策略。</summary> |
| `float Duration` | 278 | summary>持续时间 (秒), Duration 策略时使用。</summary> |
| `float Period` | 280 | summary>周期 (秒), >0 时按周期重复施加即时修改器。</summary> |
| `EStackingPolicy StackingPolicy` | 282 | summary>堆叠策略。</summary> |
| `int MaxStacks` | 284 | summary>最大堆叠层数。</summary> |
| `List<EffectModifierDef> Modifiers` | 286 | summary>修改器定义列表。</summary> |
| `GameplayTagContainer GrantedTags` | 288 | summary>效果授予的标签 (施加时添加, 移除时撤销)。</summary> |
| `GameplayTagContainer CueTagsOnApply` | 290 | summary>施加时触发的 GameplayCue 标签。</summary> |
| `GameplayTagContainer CueTagsOnRemove` | 292 | summary>移除时触发的 GameplayCue 标签。</summary> |
| `float ChanceToApply` | 294 | summary>应用概率 (0~1), 低于 1 时随机决定是否施加。</summary> |

#### `YamaEngine.Gameplay.Effects.ActiveEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:300`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary> / 效果运行时实例 —— 一个 GameplayEffect 在特定 ASC 上的实例化。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Handle` | 305 | summary>唯一句柄。</summary> |
| `GameplayEffect Def` | 307 | summary>效果定义。</summary> |
| `int Stacks` | 309 | summary>当前层数。</summary> |
| `float ElapsedTime` | 311 | summary>已持续时间 (秒)。</summary> |
| `float NextPeriodTime` | 313 | summary>下次周期执行时间 (秒)。</summary> |
| `GameplayTagContainer GrantedTags` | 315 | summary>授予的标签快照 (用于移除时撤销)。</summary> |
| `bool IsExpired` | 318 | summary>是否已过期 (Duration 策略)。</summary> |
| `GameplayEffectSpec? Spec` | 322 |  |
| `float RemainingTime` | 323 |  |
| `float PeriodTimer` | 324 |  |
| `int SourceLevel` | 325 |  |
| `bool Paused` | 326 |  |
| `ActiveEffect(GameplayEffect def)` | 329 | summary>创建实例。</summary> |
| `ActiveEffect()` | 334 |  |
| `ActiveEffect(int handle, YamaEngine.Gameplay.GameplayEffectSpec spec)` | 339 | summary> |

#### `YamaEngine.Gameplay.Effects.ECueEventType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:353`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary>GameplayCue 触发类型。</summary>

#### `YamaEngine.Gameplay.Effects.ParticleCueParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:368`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary> / 粒子特效参数 —— 定义触发哪种粒子, 在何处, 以什么参数播放。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SystemName` | 371 | summary>粒子系统资源名。</summary> |
| `bool AttachToOwner` | 373 | summary>是否跟随拥有者 (否则在固定位置播放)。</summary> |
| `string AttachBoneName` | 375 | summary>附着骨骼名 (AttachToOwner 为 true 时使用)。</summary> |
| `Vector3 Offset` | 377 | summary>位置偏移。</summary> |
| `Vector3 Scale` | 379 | summary>缩放。</summary> |
| `float Lifetime` | 381 | summary>存活时间 (秒, <=0 表示使用粒子系统自带寿命)。</summary> |
| `static ParticleCueParams Default` | 383 |  |

#### `YamaEngine.Gameplay.Effects.SoundCueParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:397`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary> / 音效参数 —— 定义触发哪种音效, 音量/音调/3D 位置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ClipName` | 400 | summary>音频片段名。</summary> |
| `float Volume` | 402 | summary>音量 (0~2)。</summary> |
| `float Pitch` | 404 | summary>音调 (0.5~2.0)。</summary> |
| `bool Spatial` | 406 | summary>是否 3D 空间化。</summary> |
| `bool Loop` | 408 | summary>是否循环。</summary> |
| `static SoundCueParams Default` | 410 |  |

#### `YamaEngine.Gameplay.Effects.CameraShakeParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:423`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary> / 相机震动参数 —— 定义震动幅度/频率/衰减。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ShakeName` | 426 | summary>震动名 (用于在管理器中查找震动曲线)。</summary> |
| `float Amplitude` | 428 | summary>振幅倍数。</summary> |
| `float Frequency` | 430 | summary>频率 (Hz)。</summary> |
| `float Duration` | 432 | summary>持续时间 (秒)。</summary> |
| `float FadeOutTime` | 434 | summary>衰减时间 (秒)。</summary> |
| `Vector3 PositionAmplitude` | 436 | summary>位置偏移幅度。</summary> |
| `Vector3 RotationAmplitude` | 438 | summary>旋转偏移幅度 (弧度)。</summary> |
| `static CameraShakeParams Default` | 440 |  |

#### `YamaEngine.Gameplay.Effects.TimeDilationParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:455`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary> / 时间膨胀参数 —— 定义全局时间缩放, 用于慢动作/子弹时间效果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TimeScale` | 458 | summary>时间缩放系数 (1.0=正常, 0.2=慢动作, 2.0=加速)。</summary> |
| `float Duration` | 460 | summary>持续时间 (秒), 到期后恢复 1.0。</summary> |
| `float FadeInTime` | 462 | summary>淡入时间 (秒)。</summary> |
| `float FadeOutTime` | 464 | summary>淡出时间 (秒)。</summary> |
| `static TimeDilationParams Default` | 466 |  |

#### `YamaEngine.Gameplay.Effects.GameplayCue`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:480`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary> / GameplayCue —— 游戏提示定义。 / 描述在效果施加/移除/周期/持续时触发哪些粒子/音效/相机震动/时间膨胀。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameplayTag Tag` | 483 | summary>Cue 标签 (用于路由, 如 "Cue.Hit.Fireball")。</summary> |
| `ECueEventType EventType` | 485 | summary>触发事件类型。</summary> |
| `ParticleCueParams Particle` | 487 | summary>粒子参数 (SystemName 为空则不触发粒子)。</summary> |
| `SoundCueParams Sound` | 489 | summary>音效参数 (ClipName 为空则不触发音效)。</summary> |
| `CameraShakeParams CameraShake` | 491 | summary>相机震动参数 (ShakeName 为空则不震动)。</summary> |
| `TimeDilationParams TimeDilation` | 493 | summary>时间膨胀参数 (Duration <= 0 则不触发)。</summary> |
| `bool EnableParticle` | 495 | summary>是否启用粒子。</summary> |
| `bool EnableSound` | 497 | summary>是否启用音效。</summary> |
| `bool EnableCameraShake` | 499 | summary>是否启用相机震动。</summary> |
| `bool EnableTimeDilation` | 501 | summary>是否启用时间膨胀。</summary> |
| `GameplayCue(GameplayTag tag)` | 504 | summary>创建 Cue。</summary> |

#### `YamaEngine.Gameplay.Effects.GameplayCueManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:515`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary> / GameplayCue 管理器 —— 注册 Cue 定义, 按标签路由触发。 / 通过回调委托对接实际子系统 (粒子系统/音频系统/相机系统/时间管理器),

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Action<string, Vector3, Vector3, Vector3, float>? OnSpawnParticle` | 522 | summary>粒子触发回调: (系统名, 世界位置, 偏移, 缩放, 存活时间)。</summary> |
| `Action<string, Vector3, float, float, bool, bool>? OnPlaySound` | 524 | summary>音效触发回调: (片段名, 世界位置, 音量, 音调, 是否3D, 是否循环)。</summary> |
| `Action<string>? OnStopSound` | 526 | summary>停止音效回调: (片段名)。</summary> |
| `Action<string, float, float, float, float, Vector3, Vector3>? OnCameraShake` | 528 | summary>相机震动回调: (震动名, 振幅, 频率, 持续时间, 衰减时间, 位置幅度, 旋转幅度)。</summary> |
| `Action<float, float, float, float>? OnTimeDilation` | 530 | summary>时间膨胀回调: (时间缩放, 持续时间, 淡入, 淡出)。</summary> |
| `void RegisterCue(GameplayCue cue)` | 533 | summary>注册一个 Cue。</summary> |
| `void RegisterCue(string tag, ECueEventType evt,` | 546 | summary>按标签名注册简单 Cue (快捷方法)。</summary> |
| `void Trigger(GameplayTag tag, ECueEventType eventType, Vector3 worldPosition)` | 575 | summary> |
| `void StopCueSounds(GameplayTag tag)` | 626 | summary>停止匹配标签的全部持续音效 (WhileActive 时启动的循环音)。</summary> |
| `int CueCount` | 642 | summary>已注册 Cue 数量。</summary> |
| `void Clear()` | 645 | summary>清除全部注册。</summary> |

#### `YamaEngine.Gameplay.Effects.AbilitySystemComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:657`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary> / 效果系统组件 —— 管理一个实体的属性集、活跃效果列表、动态标签, / 并路由 GameplayCue 触发。与 ECS 通过 AbilitySystemComponentData 对接。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 666 | summary>实体 Id (ECS)。</summary> |
| `Vector3 WorldPosition` | 668 | summary>世界位置 (用于 Cue 触发)。</summary> |
| `AttributeSet Attributes` | 670 | summary>属性集。</summary> |
| `GameplayCueManager? CueManager` | 672 | summary>Cue 管理器引用 (全局共享)。</summary> |
| `float Time` | 674 | summary>内部时间 (秒)。</summary> |
| `event Action<ActiveEffect>? OnEffectApplied` | 678 | summary>效果施加事件。</summary> |
| `event Action<ActiveEffect>? OnEffectRemoved` | 680 | summary>效果移除事件。</summary> |
| `event Action<GameplayTag, bool>? OnTagChanged` | 682 | summary>标签变化事件: (标签, 是否添加)。</summary> |
| `float GetAttributeValue(string name)` | 687 | summary>获取属性当前值。</summary> |
| `float GetAttributeBaseValue(string name)` | 690 | summary>获取属性基础值。</summary> |
| `GameplayTagContainer BuildTagContainer()` | 695 | summary>构建当前全部标签容器 (动态 + 效果授予)。</summary> |
| `bool HasTag(GameplayTag tag)` | 703 | summary>是否拥有标签 (层级匹配)。</summary> |
| `bool HasAllTags(GameplayTagContainer? all)` | 706 | summary>是否拥有全部标签。</summary> |
| `bool HasAnyTag(GameplayTagContainer? any)` | 709 | summary>是否拥有任一标签。</summary> |
| `void AddDynamicTags(GameplayTagContainer tags)` | 712 | summary>添加动态标签。</summary> |
| `void RemoveDynamicTags(GameplayTagContainer tags)` | 727 | summary>移除动态标签。</summary> |
| `int ApplyEffect(GameplayEffect effect, float level = 1f)` | 745 | summary> |
| `bool RemoveEffect(int handle)` | 860 | summary>按句柄移除效果。</summary> |
| `void RemoveAllEffects()` | 888 | summary>移除全部效果。</summary> |
| `int ActiveEffectCount` | 895 | summary>当前活跃效果数。</summary> |
| `IReadOnlyList<ActiveEffect> ActiveEffects` | 898 | summary>获取活跃效果快照。</summary> |
| `void Tick(float dt)` | 916 | summary> |

#### `YamaEngine.Gameplay.Effects.AbilitySystemComponentData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:960`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary> / ECS 组件 —— 标记实体拥有 ASC, 持有运行时引用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AbilitySystemComponent? ASC` | 963 | summary>ASC 运行时实例 (由外部创建并注入)。</summary> |
| `bool TickEnabled` | 965 | summary>是否启用 Tick。</summary> |

#### `YamaEngine.Gameplay.Effects.AbilitySystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/EffectsSystem.cs:971`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay.Effects`
- 源码注释摘要：summary> / ECS 更新系统 —— 每帧驱动所有拥有 ASC 的实体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 974 | summary>系统名。</summary> |
| `AbilitySystem(GameplayCueManager cueManager)` | 980 | summary>创建系统。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 986 | summary>每帧更新。</summary> |

### 源文件 `YamaEngine/Gameplay/GameplayAbilitySystem.cs`

该文件 1824 行；下列 31 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Text`, `YamaEngine.Animation`, `YamaEngine.ECS`, `YamaEngine.Gameplay.Effects`

#### `YamaEngine.Gameplay.GameplayTagManager`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签管理器 —— 全局静态标签树, 负责注册、查询与动态标签管理。 / 所有 GameplayTag 在使用前应通过 Register 注册 (Parse 会自动注册)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayTag RegisterNative(string tagName)` | 61 | summary>注册一个原生标签 (带线程安全)。</summary> |
| `static void RegisterMany(IEnumerable<string> tagNames)` | 73 | summary>批量注册标签。</summary> |
| `static bool IsRegistered(string tagName)` | 84 | summary>查询标签是否已注册。</summary> |
| `static GameplayTagNode? FindNode(string tagName)` | 91 | summary>请求已注册标签的节点。</summary> |
| `static List<GameplayTag> GetDirectChildren(string tagName)` | 98 | summary>获取指定标签的直接子标签 (不含后代)。</summary> |
| `static List<GameplayTag> GetAllDescendants(string tagName)` | 111 | summary>递归获取所有后代标签。</summary> |
| `static int RegisteredCount` | 149 | summary>已注册标签总数。</summary> |

#### `YamaEngine.Gameplay.EAttributeModifierOp`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:163`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>属性修改器运算类型。</summary>

#### `YamaEngine.Gameplay.AttributeChangeInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:178`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>属性变化信息, 随事件分发。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 181 | summary>所属实体 Id。</summary> |
| `string AttributeName` | 183 | summary>属性名。</summary> |
| `float OldValue` | 185 | summary>旧当前值。</summary> |
| `float NewValue` | 187 | summary>新当前值。</summary> |
| `float BaseValue` | 189 | summary>基础值 (变化后)。</summary> |
| `float Delta` | 191 | summary>变化量。</summary> |

#### `YamaEngine.Gameplay.AttributeSet`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:198`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性集合 —— 一个 ASC 可挂载多个 AttributeSet, 每个集合持有若干属性。 / 提供默认战斗属性, 并在属性变化时分发 <see cref="OnAttributeChanged"/> 事件。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<AttributeChangeInfo>? OnAttributeChanged` | 203 | summary>属性变化事件。参数为变化信息。</summary> |
| `AbilitySystemComponent? Owner` | 206 | summary>所属 ASC (可为空, 便于独立测试)。</summary> |
| `AttributeSet()` | 208 |  |
| `virtual void InitDefaults()` | 211 | summary>初始化默认战斗属性。子类可重写以定制。</summary> |
| `void Add(string name, float baseValue)` | 229 | summary>添加一个属性 (初始基础值=当前值)。</summary> |
| `bool Has(string name)` | 236 | summary>是否含某属性。</summary> |
| `GameplayAttribute? Get(string name)` | 239 | summary>获取属性结构 (不存在返回默认)。</summary> |
| `float GetCurrentValue(string name)` | 243 | summary>获取当前值。</summary> |
| `float GetBaseValue(string name)` | 247 | summary>获取基础值。</summary> |
| `void SetBaseValue(string name, float value)` | 251 | summary>直接设置基础值 (用于即时 Add 效果或初始化)。</summary> |
| `void SetCurrentValue(string name, float value, int entityId = 0)` | 262 | summary> |
| `IEnumerable<string> AttributeNames` | 290 | summary>枚举所有属性名。</summary> |
| `int Count` | 293 | summary>属性数量。</summary> |
| `void AddModifier(string attributeName, AttributeModifier mod)` | 296 | summary>向指定属性添加一个修改器。</summary> |
| `void RecalculateAll()` | 303 | summary>重算全部属性的当前值。</summary> |
| `GameplayAttribute? GetAttribute(string name)` | 309 | summary>获取属性结构 (不存在返回 null)。</summary> |
| `void RemoveModifiersFrom(int sourceHandle)` | 313 | summary>移除指定来源句柄在全部属性上的修改器。</summary> |

#### `YamaEngine.Gameplay.EEffectDurationPolicy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:328`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>效果持续策略。</summary>

#### `YamaEngine.Gameplay.EStackingPolicy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:339`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>效果叠加策略。</summary>

#### `YamaEngine.Gameplay.ScalableFloat`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:352`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 可缩放浮点 —— 量值可由等级查表 (曲线) 缩放, 用于随能力等级增长的效果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float BaseValue` | 355 | summary>基础量值。</summary> |
| `Func<float, float>? Curve` | 357 | summary>可选等级曲线 (等级->倍率); 为空则直接用 BaseValue。</summary> |
| `ScalableFloat(float baseValue)` | 359 |  |
| `ScalableFloat(float baseValue, Func<float, float> curve)` | 360 |  |
| `float Evaluate(float level)` | 363 | summary>按等级求值。</summary> |

#### `YamaEngine.Gameplay.EffectModifier`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:371`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>效果修改器: 作用属性 + 运算 + 可缩放量值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AttributeName` | 374 | summary>作用属性名。</summary> |
| `EAttributeModifierOp Op` | 376 | summary>运算类型。</summary> |
| `ScalableFloat Magnitude` | 378 | summary>量值 (随等级缩放)。</summary> |
| `EffectModifier(string attr, EAttributeModifierOp op, float magnitude)` | 380 |  |

#### `YamaEngine.Gameplay.EffectContext`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:389`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>效果施加上下文 —— 记录来源/施法者/触发能力等元数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AbilitySystemComponent? Instigator` | 392 | summary>施法者 ASC (产生效果的一方)。</summary> |
| `AbilitySystemComponent? Source` | 394 | summary>效果来源 ASC (承载效果的一方, 通常等于 Instigator)。</summary> |
| `GameplayAbility? SourceAbility` | 396 | summary>触发该效果的 GameplayAbility (可为空)。</summary> |
| `int InstigatorEntityId` | 398 | summary>施法者实体 Id。</summary> |
| `object? OptionalPayload` | 400 | summary>可选载荷。</summary> |
| `Vector3? Location` | 402 | summary>世界空间作用位置 (可选)。</summary> |
| `static EffectContext Create(AbilitySystemComponent? instigator, GameplayAbility? ability = null)` | 404 |  |

#### `YamaEngine.Gameplay.GameplayEffectTags`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:419`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果标签集合 —— 区分授予标签、施加要求/排斥标签、免疫标签。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameplayTagContainer Granted = new()` | 422 | summary>效果激活期间授予目标的标签 (移除时回收)。</summary> |
| `GameplayTagContainer ApplicationRequired = new()` | 424 | summary>施加时目标必须拥有的全部标签。</summary> |
| `GameplayTagContainer ApplicationBlocked = new()` | 426 | summary>施加时目标必须不拥有其中任意标签。</summary> |
| `GameplayTagContainer OngoingRequired = new()` | 428 | summary>持续期间目标必须持续拥有的标签, 一旦失去则效果移除。</summary> |
| `GameplayTagContainer Immunity = new()` | 430 | summary>免疫标签: 目标拥有其中任意标签则该效果被免疫。</summary> |

#### `YamaEngine.Gameplay.GameplayEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:437`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / GameplayEffect —— 效果定义 (数据模板, 不可变)。 / 描述持续策略、修改器、周期、叠加、标签要求与免疫。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Effect"` | 440 | summary>效果名 (调试/堆叠分组用)。</summary> |
| `EEffectDurationPolicy DurationPolicy = EEffectDurationPolicy.HasDuration` | 442 | summary>持续策略。</summary> |
| `float Duration = 5f` | 444 | summary>持续时间 (秒, 仅 HasDuration 有效)。</summary> |
| `float Period = 0f` | 446 | summary>周期 (秒, >0 时为周期效果, 周期到达施加一次即时修改器)。</summary> |
| `List<EffectModifier> Modifiers = new()` | 448 | summary>修改器列表。</summary> |
| `GameplayEffectTags Tags = new()` | 450 | summary>标签集合。</summary> |
| `EStackingPolicy StackingPolicy = EStackingPolicy.NoStack` | 452 | summary>叠加策略。</summary> |
| `int MaxStacks = 1` | 454 | summary>最大叠加层数 (AggregateByTarget 有效)。</summary> |
| `GameplayTag StackingTag = GameplayTag.None` | 456 | summary>用于堆叠分组的标签 (同组才叠加)。</summary> |
| `float Priority` | 458 | summary>效果优先级 (数值越大越后施加, 用于 Override 排序)。</summary> |
| `static GameplayEffect CreateInstantAdd(string attr, float magnitude, string name = "InstantAdd")` | 461 | summary>快速构造一个即时加法效果。</summary> |
| `static GameplayEffect CreateDurationAdd(string attr, float magnitude, float duration, string name = "DurationAdd")` | 469 | summary>快速构造一个持续加法效果。</summary> |
| `static GameplayEffect CreatePeriodicDamage(string attr, float perTick, float period, float duration, string name = "Poison")` | 477 | summary>快速构造一个周期伤害效果 (如中毒)。</summary> |

#### `YamaEngine.Gameplay.EffectSpec`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:489`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果实例 —— GameplayEffect 在施加时创建的快照, 含等级/上下文/运行时计时。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameplayEffect Def` | 492 | summary>效果定义。</summary> |
| `float Level = 1f` | 494 | summary>等级 (影响可缩放量值)。</summary> |
| `EffectContext Context` | 496 | summary>上下文。</summary> |
| `float StartTime` | 498 | summary>创建时间 (秒, 相对 ASC 时间轴)。</summary> |
| `float DurationRemaining` | 500 | summary>剩余持续时间 (秒)。</summary> |
| `float NextPeriodTime` | 502 | summary>下次周期触发时间 (秒)。</summary> |
| `int StackCount = 1` | 504 | summary>当前叠加层数。</summary> |
| `bool IsValid = true` | 506 | summary>是否已被移除。</summary> |
| `EffectSpec(GameplayEffect def, EffectContext context, float level = 1f)` | 508 |  |
| `float CalcMagnitude(EffectModifier mod)` | 517 | summary>计算某修改器在该等级下的量值。</summary> |
| `bool IsPersistent` | 520 | summary>是否为持续/无限 (驻留型) 效果。</summary> |
| `bool IsPeriodic` | 523 | summary>是否为周期效果。</summary> |

#### `YamaEngine.Gameplay.EAbilityState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:538`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>能力运行状态。</summary>

#### `YamaEngine.Gameplay.AbilityTags`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:557`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力标签集合 —— 控制能力的激活条件与互斥。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameplayTagContainer Ability = new()` | 560 | summary>该能力本身的标签 (标识)。</summary> |
| `GameplayTagContainer ActivationOwned = new()` | 562 | summary>激活时授予拥有者的标签 (激活期间持有)。</summary> |
| `GameplayTagContainer ActivationRequired = new()` | 564 | summary>拥有者必须拥有的标签才能激活。</summary> |
| `GameplayTagContainer ActivationBlocked = new()` | 566 | summary>拥有者拥有其中任意标签则不能激活。</summary> |
| `GameplayTagContainer BlockAbilitiesWithTag = new()` | 568 | summary>与该能力互斥的能力标签 (拥有这些标签的能力不能同时激活)。</summary> |
| `GameplayTagContainer CancelAbilitiesWithTag = new()` | 570 | summary>该能力激活时取消拥有这些标签的其他能力。</summary> |

#### `YamaEngine.Gameplay.WaitTargetDataTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:581`
- 继承/泛型尾缀：`: AbilityTask`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 等待目标数据任务: 等待外部提供目标数据 (如点击位置/选中实体)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `object? TargetData` | 584 | summary>目标数据。</summary> |
| `WaitTargetDataTask(float timeoutSeconds = 5f)` | 588 |  |
| `void ProvideTargetData(object data)` | 591 | summary>外部设置目标数据并完成任务。</summary> |
| `override void OnActivate()` | 597 |  |
| `new void Tick(float dt)` | 599 |  |

#### `YamaEngine.Gameplay.WaitInputReleaseTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:614`
- 继承/泛型尾缀：`: AbilityTask`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 等待输入释放任务: 等待指定输入按键被释放 (用于蓄力/长按)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TotalHoldTime` | 620 |  |
| `WaitInputReleaseTask(int inputId)` | 622 |  |
| `void NotifyReleased()` | 625 | summary>外部通知输入已释放。</summary> |
| `override void OnActivate()` | 631 |  |
| `new void Tick(float dt)` | 633 |  |

#### `YamaEngine.Gameplay.PlayMontageTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:645`
- 继承/泛型尾缀：`: AbilityTask`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 播放蒙太奇任务: 通过动画桥接播放一段蒙太奇 (动画状态), 完成时回调。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PlayMontageTask(string montageName, float playRate = 1f, float blendIn = 0.2f)` | 653 |  |
| `override void OnActivate()` | 660 |  |
| `new void Tick(float dt)` | 669 |  |
| `override void OnCancel()` | 676 |  |

#### `YamaEngine.Gameplay.MoveToTargetTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:686`
- 继承/泛型尾缀：`: AbilityTask`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 移动到目标任务: 每帧将拥有者向目标位置移动, 到达后完成。 / 通过 ECS 写回 TransformComponent。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MoveToTargetTask(Vector3 destination, float speed, float acceptance = 0.1f)` | 692 |  |
| `override void OnActivate()` | 699 |  |
| `new void Tick(float dt)` | 701 |  |

#### `YamaEngine.Gameplay.GameplayAbility`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:728`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / GameplayAbility —— 能力基类。定义激活/取消/结束生命周期与条件检查。 / 子类重写 <see cref="OnActivateAbility"/> 实现具体逻辑。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Ability"` | 731 | summary>能力名。</summary> |
| `AbilityTags Tags = new()` | 733 | summary>能力标签。</summary> |
| `GameplayEffect? CooldownEffect` | 735 | summary>冷却效果 (激活时施加到自身)。</summary> |
| `GameplayEffect? CostEffect` | 737 | summary>消耗效果 (激活时即时施加, 通常扣蓝/扣耐力)。</summary> |
| `int InputId = -1` | 739 | summary>默认输入 Id (绑定到 ASC 输入)。</summary> |
| `bool NeedsConfirmation` | 741 | summary>是否需要确认 (目标选择类能力)。</summary> |
| `virtual bool CanActivateAbility(AbilitySystemComponent asc, EffectContext? context = null)` | 744 | summary>检查能否激活: 标签要求 / 冷却 / 资源消耗。</summary> |
| `bool IsOnCooldown(AbilitySystemComponent asc)` | 759 | summary>是否处于冷却 (拥有冷却标签)。</summary> |
| `virtual bool CanAffordCost(AbilitySystemComponent asc)` | 769 | summary>预览能否承受消耗 (简单: 不让属性跌破 0)。</summary> |
| `void ActivateAbility(AbilitySystemComponent asc, EffectContext? context = null)` | 783 | summary>激活能力入口 (由 ASC 调用)。</summary> |
| `virtual void CommitAbility(AbilitySystemComponent asc, EffectContext context)` | 792 | summary>提交能力: 施加消耗与冷却效果, 授予激活标签。</summary> |
| `abstract void OnActivateAbility(AbilitySystemComponent asc, EffectContext context)` | 802 | summary>子类实现激活逻辑 (启动任务/施加效果等)。</summary> |
| `virtual void CancelAbility(AbilitySystemComponent asc, EffectContext? context = null)` | 805 | summary>取消能力 (先执行子类取消逻辑, 再委托 ASC 完成清理与状态切换)。</summary> |
| `virtual void OnCancelAbility(AbilitySystemComponent asc)` | 812 | summary>子类取消逻辑 (在 ASC 清理前调用)。</summary> |
| `virtual void EndAbility(AbilitySystemComponent asc, EffectContext? context = null)` | 815 | summary>结束能力 (正常结束或被取消时调用, 委托 ASC 完成清理与状态切换)。</summary> |
| `T StartTask<T>(AbilitySystemComponent asc) where T : AbilityTask, new()` | 821 | summary>由能力启动一个任务并注册到 ASC。</summary> |

#### `YamaEngine.Gameplay.IAbilityAnimationBridge`

- 类别：`public interface`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:847`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 动画桥接接口 —— 能力系统通过它播放蒙太奇/获取根运动, 解耦具体动画实现。 / 默认实现 <see cref="AnimatorAbilityBridge"/> 包装 YamaEngine.Animation.Animator。

#### `YamaEngine.Gameplay.AnimatorAbilityBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:864`
- 继承/泛型尾缀：`: IAbilityAnimationBridge`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 基于 Animator 的动画桥接实现。将蒙太奇名映射为 Animator 状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimatorAbilityBridge(Animator animator)` | 870 |  |
| `float PlayMontage(string montageName, float rate = 1f, float blendIn = 0.2f)` | 875 |  |
| `void StopMontage(float blendOut = 0.2f)` | 885 |  |
| `bool IsMontagePlaying(string montageName)` | 892 |  |
| `float GetMontageProgress(string montageName)` | 895 |  |
| `Vector3 ConsumeRootMotionDelta()` | 898 |  |

#### `YamaEngine.Gameplay.IAbilitySystemNetworkBridge`

- 类别：`public interface`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:911`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 网络桥接接口 —— ASC 通过它发起 RPC (服务器激活 / 多播施加效果)。 / 由 Networking.NetworkReplicationSystem 提供实现。

#### `YamaEngine.Gameplay.AbilitySystemComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:929`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：41
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Ability System Component —— 能力系统核心组件, 每实体一个。 / 管理属性集合、活跃效果、已赋予能力、动态标签, 驱动效果与能力每帧更新。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 942 | summary>所属实体 Id (ECS)。</summary> |
| `EntityComponentSystem? ECS` | 944 | summary>关联的 ECS (可空)。</summary> |
| `IAbilityAnimationBridge? AnimationBridge` | 946 | summary>动画桥接。</summary> |
| `IAbilitySystemNetworkBridge? NetworkBridge` | 948 | summary>网络桥接。</summary> |
| `event Action<AttributeChangeInfo>? OnAttributeChanged` | 952 | summary>属性变化事件。</summary> |
| `event Action<ActiveEffect>? OnGameplayEffectApplied` | 954 | summary>效果被施加事件。</summary> |
| `event Action<ActiveEffect>? OnGameplayEffectRemoved` | 956 | summary>效果被移除事件。</summary> |
| `event Action<GameplayTag, bool>? OnTagChanged` | 958 | summary>标签变化事件 (tag, added)。</summary> |
| `event Action<GameplayAbility>? OnAbilityActivated` | 960 | summary>能力激活事件。</summary> |
| `event Action<GameplayAbility>? OnAbilityEnded` | 962 | summary>能力结束事件。</summary> |
| `AbilitySystemComponent(int entityId = 0, EntityComponentSystem? ecs = null)` | 964 |  |
| `void BindEntity(int entityId, EntityComponentSystem ecs)` | 971 | summary>绑定 ECS 实体 (可后绑定)。</summary> |
| `void AddAttributeSet(AttributeSet set)` | 980 | summary>添加属性集合。</summary> |
| `float GetAttributeValue(string name)` | 993 | summary>获取属性当前值 (跨所有集合)。</summary> |
| `float GetAttributeBaseValue(string name)` | 1001 | summary>获取属性基础值。</summary> |
| `bool HasMatchingTag(GameplayTag tag)` | 1018 | summary>是否拥有某标签 (考虑层级)。</summary> |
| `bool HasMatchingTag(string tagName)` | 1021 | summary>是否拥有某标签 (考虑层级) 的字符串重载。</summary> |
| `bool HasAll(GameplayTagContainer all)` | 1024 | summary>是否同时拥有全部标签 (考虑层级)。</summary> |
| `bool HasAny(GameplayTagContainer any)` | 1027 | summary>是否拥有其中任意标签 (考虑层级)。</summary> |
| `void AddDynamicTags(GameplayTagContainer tags)` | 1030 | summary>添加动态标签 (来自能力激活等, 非效果授予)。</summary> |
| `void RemoveDynamicTags(GameplayTagContainer tags)` | 1048 | summary>移除动态标签。</summary> |
| `GameplayTagContainer BuildTagContainer()` | 1103 | summary>构建当前所有标签的容器快照 (动态 + 授予)。</summary> |
| `int ApplyEffectToSelf(GameplayEffect effect, EffectContext? context = null, float level = 1f)` | 1114 | summary>向自身施加效果, 返回活跃效果句柄 (0 表示被免疫/失败)。</summary> |
| `static int ApplyEffectToTarget(GameplayEffect effect, AbilitySystemComponent target,` | 1120 | summary>向目标 ASC 施加效果。</summary> |
| `void RecomputeAttribute(string name)` | 1222 | summary>重算单个属性当前值 = aggregate(BaseValue, 所有活跃效果修改器)。</summary> |
| `void RecomputeAllAttributes()` | 1259 | summary>重算全部属性。</summary> |
| `bool RemoveActiveEffect(int handle)` | 1266 | summary>移除指定句柄的活跃效果。</summary> |
| `int RemoveEffectsWithTag(GameplayTag tag)` | 1283 | summary>移除所有拥有指定标签的活跃效果。</summary> |
| `int GiveAbility(GameplayAbility def, float level = 1f)` | 1305 | summary>赋予一个能力, 返回其句柄。</summary> |
| `AbilitySpec? GetAbilitySpec(int handle)` | 1314 | summary>按句柄取能力实例。</summary> |
| `AbilitySpec? FindAbilityByInput(int inputId)` | 1318 | summary>按输入 Id 查找能力实例。</summary> |
| `bool RemoveAbility(int handle)` | 1325 | summary>移除能力。</summary> |
| `bool TryActivateAbility(int handle, EffectContext? context = null)` | 1328 | summary>尝试激活能力 (按句柄)。</summary> |
| `bool TryActivateAbilityByInput(int inputId, EffectContext? context = null)` | 1343 | summary>按输入 Id 尝试激活。</summary> |
| `void CancelAbility(int handle)` | 1350 | summary>取消能力 (按句柄)。</summary> |
| `void EndAbility(int handle)` | 1356 | summary>结束能力 (按句柄)。</summary> |
| `void HandleGameplayEvent(GameplayTag eventTag, GameplayEventData data)` | 1421 | summary> |
| `void Tick(float dt)` | 1438 | summary>每帧驱动效果计时 / 周期 / 能力任务 / 冷却恢复。</summary> |
| `float CurrentTime` | 1521 | summary>当前 ASC 时间。</summary> |
| `int ActiveEffectCount` | 1523 | summary>活跃效果数量。</summary> |
| `int AbilityCount` | 1525 | summary>已赋予能力数量。</summary> |

#### `YamaEngine.Gameplay.AbilitySystemComponentData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:1535`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / ECS 组件 —— 持有对 ASC 的引用, 使能力系统融入 EntityComponentSystem。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AbilitySystemComponent Component` | 1538 | summary>该实体的能力系统组件。</summary> |
| `bool Enabled` | 1540 | summary>是否启用每帧更新。</summary> |

#### `YamaEngine.Gameplay.AbilitySystemUpdateSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:1547`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / ECS 系统 —— 每帧 Tick 所有拥有 AbilitySystemComponentData 的实体。 / 对接 ECS.ISystem, 注册到 EntityComponentSystem.AddSystem 即可工作。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1550 | summary>系统名。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 1553 | summary>每帧更新所有 ASC。</summary> |

#### `YamaEngine.Gameplay.AbilitySystemActorComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:1571`
- 继承/泛型尾缀：`: ActorComponent`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Actor 桥接组件 —— 将 ASC 挂载到 Gameplay 框架的 Actor 上, / 使 Pawn/Actor 同时具备 ECS 与 OOP 玩法层接入。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AbilitySystemComponent ASC` | 1574 | summary>关联的 ASC。</summary> |
| `AbilitySystemActorComponent() : this(0, null)` | 1576 |  |
| `AbilitySystemActorComponent(int entityId, EntityComponentSystem? ecs)` | 1578 |  |
| `override void OnTick(float deltaTime)` | 1584 |  |

#### `YamaEngine.Gameplay.GameplayEventData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:1597`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>Gameplay 事件数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameplayTag EventTag` | 1600 | summary>事件标签 (路由键)。</summary> |
| `AbilitySystemComponent? Target` | 1602 | summary>目标 ASC (受事件影响的一方)。</summary> |
| `AbilitySystemComponent? Instigator` | 1604 | summary>施法者 ASC (产生事件的一方)。</summary> |
| `AbilitySystemComponent? Source` | 1606 | summary>来源 ASC。</summary> |
| `float Magnitude` | 1608 | summary>事件量值 (如伤害数值)。</summary> |
| `object? OptionalPayload` | 1610 | summary>可选载荷对象。</summary> |
| `Vector3? Location` | 1612 | summary>世界空间位置 (可选)。</summary> |
| `float Timestamp` | 1614 | summary>触发时间。</summary> |

#### `YamaEngine.Gameplay.GameplayEventRouter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:1621`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 事件路由器 —— 维护事件标签到处理委托的映射, 可广播事件给多个监听者。 / 既可路由到 ASC.HandleGameplayEvent, 也可路由到自定义处理器。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Register(string eventTag, Action<GameplayEventData> handler)` | 1626 | summary>注册一个事件标签的处理器。</summary> |
| `static void Unregister(string eventTag, Action<GameplayEventData> handler)` | 1638 | summary>注销处理器。</summary> |
| `static void Broadcast(GameplayEventData data)` | 1645 | summary>广播事件: 调用所有匹配标签 (含层级) 的处理器, 并转发到目标 ASC。</summary> |
| `static void Clear()` | 1657 | summary>清空所有处理器。</summary> |

#### `YamaEngine.Gameplay.GameplayEventPresets`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:1664`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 预置 Gameplay 事件标签。提供常见战斗事件的统一标签常量, / 便于在效果/能力/系统中复用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly GameplayTag OnHit = GameplayTag.Parse("GameplayEvent.OnHit")` | 1667 | summary>命中事件。</summary> |
| `static readonly GameplayTag OnKill = GameplayTag.Parse("GameplayEvent.OnKill")` | 1669 | summary>击杀事件。</summary> |
| `static readonly GameplayTag OnDamaged = GameplayTag.Parse("GameplayEvent.OnDamaged")` | 1671 | summary>受击/受伤事件。</summary> |
| `static readonly GameplayTag OnHealed = GameplayTag.Parse("GameplayEvent.OnHealed")` | 1673 | summary>治疗事件。</summary> |
| `static readonly GameplayTag OnStunned = GameplayTag.Parse("GameplayEvent.OnStunned")` | 1675 | summary>眩晕事件。</summary> |
| `static readonly GameplayTag OnDeath = GameplayTag.Parse("GameplayEvent.OnDeath")` | 1677 | summary>死亡事件。</summary> |
| `static readonly GameplayTag OnSpawn = GameplayTag.Parse("GameplayEvent.OnSpawn")` | 1679 | summary>出生事件。</summary> |
| `static GameplayEventData Damage(AbilitySystemComponent target, AbilitySystemComponent instigator,` | 1682 | summary>便捷构造伤害事件数据。</summary> |
| `static GameplayEventData Heal(AbilitySystemComponent target, AbilitySystemComponent instigator,` | 1697 | summary>便捷构造治疗事件数据。</summary> |

#### `YamaEngine.Gameplay.MeleeAttackAbility`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:1720`
- 继承/泛型尾缀：`: GameplayAbility`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 一个示例伤害能力: 激活时对自身播放攻击蒙太奇, 并对目标施加即时伤害效果。 / 演示 Ability + Task + Effect + Event 的组合用法。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AbilitySystemComponent? Target` | 1723 | summary>目标 ASC (外部设置)。</summary> |
| `float Damage = 15f` | 1725 | summary>伤害量。</summary> |
| `string MontageName = "Attack"` | 1727 | summary>攻击蒙太奇名。</summary> |
| `MeleeAttackAbility()` | 1729 |  |
| `override void OnActivateAbility(AbilitySystemComponent asc, EffectContext context)` | 1737 |  |

#### `YamaEngine.Gameplay.StatusEffectPresets`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystem.cs:1776`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 一个示例中毒效果施加器: 演示周期持续效果与免疫/标签要求。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayEffect CreateBurning(float dps = 5f, float duration = 5f)` | 1779 | summary>燃烧: 每秒掉血, 持续 5 秒, 授予 "Status.Burning" 标签。</summary> |
| `static GameplayEffect CreateStun()` | 1790 | summary>眩晕: 无限持续, 授予 "State.Stunned" 阻止行动。</summary> |
| `static GameplayEffect CreateShield(float defense = 50f, float duration = 10f)` | 1804 | summary>护盾: 持续 10 秒, +50 防御, 授予 "Buff.Shielded"。</summary> |
| `static GameplayEffect CreateFireImmunity(float duration = 8f)` | 1812 | summary>火抗免疫: 持续期间拥有 "Immunity.Burning", 阻止燃烧效果施加。</summary> |

### 源文件 `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs`

该文件 3406 行；下列 44 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.Gameplay.Effects`

#### `YamaEngine.Gameplay.AbilityNetSyncMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:20`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力网络同步模式 这个决定了能力怎么在网络里跑 / /summary>

#### `YamaEngine.Gameplay.AbilityActivationResult`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:35`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力激活结果 跟UE一样返回个枚举 方便调试 / /summary>

#### `YamaEngine.Gameplay.AbilityCancelReason`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:60`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力取消原因 停下来的理由各种各样 / /summary>

#### `YamaEngine.Gameplay.AbilityInputId`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:79`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力输入 这个对应玩家按键 / /summary>

#### `YamaEngine.Gameplay.AbilityTriggerType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:97`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力激活方式 怎么触发 / /summary>

#### `YamaEngine.Gameplay.AbilitySpec`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：44
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力规格 一份能力的静态描述 跟UE的UGameplayAbility类似 / 这里装满了能力的元数据 各种参数都写在这

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AbilityId` | 122 |  |
| `string Name` | 125 |  |
| `string Description` | 128 |  |
| `AbilityNetSyncMode NetSyncMode` | 131 |  |
| `AbilityTriggerType TriggerType` | 134 |  |
| `AbilityInputId InputId` | 137 |  |
| `float CooldownDuration` | 140 |  |
| `int CooldownEffectId` | 143 |  |
| `Dictionary<string, float> Costs` | 146 |  |
| `List<string> ActivationRequiredTags` | 149 |  |
| `List<string> ActivationBlockedTags` | 152 |  |
| `List<string> ActivationOwnedTags` | 155 |  |
| `float Duration` | 158 |  |
| `int Priority` | 161 |  |
| `string InstanceTypeName` | 164 |  |
| `bool AllowMultipleInstances` | 167 |  |
| `float CooldownStartDelay` | 170 |  |
| `string CooldownGroup` | 173 |  |
| `float CastRange` | 176 |  |
| `float CastRadius` | 179 |  |
| `string TargetingConfigName` | 182 |  |
| `List<int> CueIds` | 185 |  |
| `List<int> ApplyEffectIds` | 188 |  |
| `string IconPath` | 191 |  |
| `int AnimMontageId` | 194 |  |
| `bool WaitAnimNotify` | 197 |  |
| `float CastTime` | 200 |  |
| `float RecoveryTime` | 203 |  |
| `bool CancelOnMove` | 206 |  |
| `bool CancelOnDamage` | 209 |  |
| `Dictionary<string, string> Metadata` | 212 |  |
| `GameplayAbility? Def` | 217 | summary>能力定义。</summary> |
| `int Handle` | 220 | summary>在 ASC 中的句柄。</summary> |
| `float Level` | 223 | summary>赋予等级 (影响可缩放数值)。</summary> |
| `EAbilityState State` | 226 | summary>当前运行状态。</summary> |
| `List<AbilityTask> ActiveTasks` | 229 | summary>该能力当前活跃的任务列表。</summary> |
| `AbilitySpec()` | 232 | summary>无参构造 (用于静态配置/克隆)。</summary> |
| `AbilitySpec(GameplayAbility def, int handle)` | 235 | summary>构造一个能力运行时实例。</summary> |
| `bool TryActivate(AbilitySystemComponent asc, EffectContext? context = null)` | 242 | summary>尝试激活能力。</summary> |
| `void Cancel(AbilitySystemComponent asc)` | 253 | summary>取消能力: 取消活跃任务并委托 ASC 清理与状态切换。</summary> |
| `void End(AbilitySystemComponent asc)` | 262 | summary>结束能力: 取消活跃任务并委托 ASC 清理与状态切换。</summary> |
| `void TickTasks(float dt)` | 271 | summary>每帧 Tick 活跃任务, 并移除已完成的任务。</summary> |
| `AbilitySpec Clone()` | 286 |  |
| `override string ToString()` | 340 |  |

#### `YamaEngine.Gameplay.AbilitySpecRepository`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:350`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力配置仓库 管理所有能力的静态配置 / 用ID索引查找很快

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Register(AbilitySpec spec)` | 367 | summary> |
| `bool Unregister(int abilityId)` | 409 | summary> |
| `AbilitySpec? GetById(int abilityId)` | 443 | summary> |
| `AbilitySpec? GetByName(string name)` | 460 | summary> |
| `List<int> GetAbilitiesByInput(AbilityInputId inputId)` | 481 | summary> |
| `List<AbilitySpec> GetAll()` | 499 | summary> |
| `void Clear()` | 515 | summary> |
| `int Count` | 533 | summary> |

#### `YamaEngine.Gameplay.AbilityInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:558`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力实例 运行时的能力状态 每次激活创建一个 / 跟UE的FGameplayAbilitySpec差不多 但融合了实例逻辑

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long InstanceId` | 561 |  |
| `AbilitySpec Spec` | 564 |  |
| `GameplayAbilityComponent? OwnerComponent` | 567 |  |
| `int Level` | 570 |  |
| `bool IsActive` | 573 |  |
| `float ActivationTime` | 576 |  |
| `float ElapsedTime` | 579 |  |
| `float LastActivationTime` | 582 |  |
| `Dictionary<string, object?> CustomData` | 585 |  |
| `AbilityInstanceState State` | 588 |  |
| `event Action<AbilityInstance, AbilityActivationResult>? OnActivated` | 591 |  |
| `event Action<AbilityInstance, AbilityCancelReason>? OnEnded` | 592 |  |
| `event Action<AbilityInstance>? OnTick` | 593 |  |
| `AbilityInstance(AbilitySpec spec)` | 598 |  |
| `bool IsOnCooldown(float currentTime)` | 606 | summary> |
| `float GetCooldownRemaining(float currentTime)` | 618 | summary> |
| `float GetCooldownProgress(float currentTime)` | 631 | summary> |
| `override string ToString()` | 669 |  |

#### `YamaEngine.Gameplay.AbilityInstanceState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:679`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力实例状态机 / 跟踪能力处于哪个阶段

#### `YamaEngine.Gameplay.GameplayAbilityComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:704`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力组件 挂在角色上的核心组件 / 跟UE的UAbilitySystemComponent对齐

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `object? OwnerActor` | 707 |  |
| `long ComponentId` | 710 |  |
| `GameplayTagContainer Tags` | 719 |  |
| `GameplayAttributeSet? Attributes` | 722 |  |
| `GameplayEffectContainer? Effects` | 725 |  |
| `float CurrentTime` | 740 |  |
| `event Action<GameplayAbilityComponent, AbilityInstance, AbilityActivationResult>? AbilityActivated` | 743 |  |
| `event Action<GameplayAbilityComponent, AbilityInstance, AbilityCancelReason>? AbilityEnded` | 746 |  |
| `event Action<GameplayAbilityComponent, AbilityInstance>? AbilityGranted` | 749 |  |
| `event Action<GameplayAbilityComponent, AbilityInstance>? AbilityRemoved` | 752 |  |
| `GameplayAbilityComponent()` | 757 | summary> |
| `AbilityInstance? GrantAbility(AbilitySpec spec, int level = 1)` | 765 | summary> |
| `bool RemoveAbility(int abilityId)` | 794 | summary> |
| `AbilityInstance? GetGrantedAbility(int abilityId)` | 816 | summary> |
| `List<AbilityInstance> GetAllGrantedAbilities()` | 828 | summary> |
| `List<AbilityInstance> GetActiveAbilities()` | 839 | summary> |
| `AbilityActivationResult TryActivateAbility(int abilityId)` | 851 | summary> |
| `List<AbilityActivationResult> TryActivateByInput(AbilityInputId inputId, AbilityTriggerType triggerType)` | 866 | summary> |
| `bool CancelAbility(AbilityInstance instance, AbilityCancelReason reason)` | 991 | summary> |
| `void CancelAllAbilities(AbilityCancelReason reason)` | 1018 | summary> |
| `int InterruptLowerPriority(int minPriority, AbilityCancelReason reason)` | 1035 | summary> |
| `void Tick(float deltaTime)` | 1060 | summary> |
| `void OnOwnerDeath()` | 1145 | summary> |
| `void OnDamaged()` | 1153 | summary> |
| `void OnMove()` | 1172 | summary> |
| `float GetCooldownRemaining(int abilityId)` | 1191 | summary> |
| `void ResetCooldown(int abilityId)` | 1204 | summary> |
| `void ClearAllAbilities()` | 1223 | summary> |

#### `YamaEngine.Gameplay.GameplayAttributeSet`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:1251`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性集 占位类型 真实实现在GameplayAttributeSystem.cs / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameplayAttribute? GetAttribute(string name)` | 1257 |  |
| `void SetAttribute(string name, float baseValue)` | 1267 |  |
| `bool ModifyAttribute(string name, float delta)` | 1282 |  |
| `List<GameplayAttribute> GetAllAttributes()` | 1293 |  |
| `void AddModifier(string attributeName, AttributeModifier mod)` | 1304 | summary> |
| `int RemoveModifiersBySource(string sourceName, string sourceKey)` | 1324 | summary> |

#### `YamaEngine.Gameplay.GameplayEffectContainer`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:1351`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果容器 占位类型 真实实现在GameplayEffectSystem.cs / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void ApplyEffect(int effectId)` | 1356 |  |
| `void RemoveEffect(int effectId)` | 1364 |  |
| `List<int> GetActiveEffects()` | 1372 |  |
| `int ActiveEffectCount` | 1380 |  |

#### `YamaEngine.Gameplay.GameplayAbilitySystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:1401`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力系统管理器 全局入口 / 管理所有AbilitySpec和AbilityComponent

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayAbilitySystem Instance` | 1410 | summary> |
| `AbilitySpecRepository Specs` | 1426 |  |
| `event Action<GameplayAbilityComponent, AbilityInstance, AbilityActivationResult>? GlobalAbilityActivated` | 1433 |  |
| `event Action<GameplayAbilityComponent, AbilityInstance, AbilityCancelReason>? GlobalAbilityEnded` | 1434 |  |
| `void RegisterComponent(GameplayAbilityComponent component)` | 1447 | summary> |
| `void UnregisterComponent(GameplayAbilityComponent component)` | 1464 | summary> |
| `List<GameplayAbilityComponent> GetAllComponents()` | 1479 | summary> |
| `GameplayAbilityComponent? GetComponent(long componentId)` | 1490 | summary> |
| `void Tick(float deltaTime)` | 1502 | summary> |
| `float GlobalTime` | 1521 | summary> |
| `void LoadSpecsFromConfig(IEnumerable<AbilitySpec> specs)` | 1527 | summary> |
| `void Shutdown()` | 1540 | summary> |

#### `YamaEngine.Gameplay.AbilityTask`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:1564`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力任务 异步执行的能力逻辑 / 比如等待一段时间 等待输入 等待动画事件

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AbilityInstance? OwnerAbility` | 1567 |  |
| `YamaEngine.Gameplay.AbilitySystemComponent? OwnerASC` | 1573 | summary>所属 ASC(旧模型, 由 <see cref="Init"/> 注入)。</summary> |
| `bool IsCompleted` | 1576 |  |
| `bool IsActive` | 1579 |  |
| `event Action<AbilityTask>? OnCompleted` | 1582 |  |
| `void Activate()` | 1587 | summary> |
| `abstract void OnActivate()` | 1597 | summary> |
| `void Tick(float deltaTime)` | 1602 | summary> |
| `virtual void OnTick(float deltaTime)` | 1611 | summary> |
| `void Complete()` | 1616 | summary> |
| `void Finish()` | 1627 | summary> |
| `virtual void Init(YamaEngine.Gameplay.GameplayAbility ability, YamaEngine.Gameplay.AbilitySystemComponent asc)` | 1633 | summary> |
| `event Action<AbilityTask>? Completed` | 1641 | summary> |
| `void Cancel()` | 1650 | summary> |
| `virtual void OnCancel()` | 1662 | summary> |

#### `YamaEngine.Gameplay.WaitTask`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:1668`
- 继承/泛型尾缀：`: AbilityTask`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 等待任务 等待指定时间后完成 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaitTask(float duration)` | 1673 |  |
| `override void OnActivate()` | 1678 |  |
| `override void OnTick(float deltaTime)` | 1680 |  |

#### `YamaEngine.Gameplay.WaitForInputTask`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:1693`
- 继承/泛型尾缀：`: AbilityTask`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 等待输入任务 等待玩家按下某个输入 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaitForInputTask(AbilityInputId inputId)` | 1698 |  |
| `void NotifyInput(AbilityInputId inputId)` | 1703 |  |
| `override void OnActivate()` | 1711 |  |
| `override void OnTick(float deltaTime)` | 1713 |  |

#### `YamaEngine.Gameplay.LoopTask`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:1725`
- 继承/泛型尾缀：`: AbilityTask`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 定时循环任务 每隔一段时间触发一次回调 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LoopTask(float interval, Action callback, int maxIterations = -1)` | 1733 |  |
| `override void OnActivate()` | 1740 |  |
| `override void OnTick(float deltaTime)` | 1742 |  |

#### `YamaEngine.Gameplay.AbilityTaskManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:1762`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力任务管理器 跟踪一个能力实例的所有任务 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `T AddTask<T>(T task) where T : AbilityTask` | 1770 | summary> |
| `void Tick(float deltaTime)` | 1786 | summary> |
| `void CancelAll()` | 1808 | summary> |
| `int TaskCount` | 1823 | summary> |

#### `YamaEngine.Gameplay.AbilityEvent`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:1843`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力事件 用于事件触发的能力 / 比如被击中时触发的反击能力

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string EventName` | 1845 |  |
| `GameplayAbilityComponent? Source` | 1846 |  |
| `GameplayAbilityComponent? Target` | 1847 |  |
| `Dictionary<string, object?> Payload` | 1848 |  |
| `AbilityEvent(string eventName)` | 1850 |  |
| `void SetPayload(string key, object? value)` | 1855 |  |
| `T? GetPayload<T>(string key)` | 1860 |  |

#### `YamaEngine.Gameplay.AbilityEventDispatcher`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:1871`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力事件分发器 管理事件监听 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Subscribe(string eventName, Action<AbilityEvent> callback)` | 1879 | summary> |
| `void Unsubscribe(string eventName, Action<AbilityEvent> callback)` | 1897 | summary> |
| `void Dispatch(AbilityEvent evt)` | 1915 | summary> |
| `void Clear()` | 1944 | summary> |

#### `YamaEngine.Gameplay.AbilityActivationContext`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:1961`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力激活上下文 包含激活时的所有环境信息 / 比如目标位置 朝向 输入状态等

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameplayAbilityComponent? Source` | 1964 |  |
| `List<GameplayAbilityComponent> Targets` | 1967 |  |
| `System.Numerics.Vector3 TargetLocation` | 1970 |  |
| `System.Numerics.Vector3 TargetDirection` | 1973 |  |
| `AbilityInputId InputId` | 1976 |  |
| `bool ShiftHeld` | 1979 |  |
| `bool CtrlHeld` | 1980 |  |
| `bool AltHeld` | 1981 |  |
| `Dictionary<string, object?> Parameters` | 1984 |  |
| `void AddTarget(GameplayAbilityComponent target)` | 1989 | summary> |
| `void SetParameter(string key, object? value)` | 2000 | summary> |
| `T? GetParameter<T>(string key)` | 2008 | summary> |

#### `YamaEngine.Gameplay.AbilityActivator`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2024`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力激活器 封装完整的激活流程 / 包括目标选择 资源消耗 效果应用

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AbilityActivator(GameplayAbilitySystem system)` | 2028 |  |
| `AbilityActivationResult Activate(` | 2036 | summary> |
| `List<AbilityActivationResult> ActivateByInput(` | 2081 | summary> |

#### `YamaEngine.Gameplay.AbilitySystemDebugger`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2098`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力系统调试器 提供运行时分析数据 / 用于性能监控和bug排查

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AbilitySystemDebugger(GameplayAbilitySystem system)` | 2110 |  |
| `string GetSnapshot()` | 2138 | summary> |
| `void ResetStats()` | 2173 | summary> |

#### `YamaEngine.Gameplay.AbilityConfigLoader`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力配置加载器 从JSON格式加载能力规格 / 简化版 不依赖Newtonsoft.Json 用手写解析

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AbilityConfigLoader(GameplayAbilitySystem system)` | 2195 |  |
| `int LoadFromSpecs(IEnumerable<AbilitySpec> specs)` | 2205 | summary> |
| `AbilitySpec CreateDefaultSpec(int id, string name)` | 2219 | summary> |
| `List<AbilitySpec> CreateTestSpecs(int count)` | 2240 | summary> |

#### `YamaEngine.Gameplay.AbilityPermissionManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2259`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力权限管理 控制谁能用哪些能力 / 比如职业限制 等级限制

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void SetClassAbilities(string className, IEnumerable<int> abilityIds)` | 2272 | summary> |
| `void SetLevelRequirement(int abilityId, int minLevel)` | 2285 | summary> |
| `bool CanUseAbility(string className, int abilityId, int currentLevel)` | 2296 | summary> |
| `List<int> GetClassAbilities(string className)` | 2321 | summary> |

#### `YamaEngine.Gameplay.ComboNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2342`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 连招节点 连招中的一个步骤 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AbilityId` | 2344 |  |
| `AbilityInputId InputId` | 2345 |  |
| `float WindowStart` | 2346 |  |
| `float WindowEnd` | 2347 |  |
| `int NextNodeId` | 2348 |  |

#### `YamaEngine.Gameplay.ComboDefinition`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2354`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 连招定义 一系列能力按顺序触发 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ComboId` | 2356 |  |
| `string Name` | 2357 |  |
| `List<ComboNode> Nodes` | 2358 |  |

#### `YamaEngine.Gameplay.ComboState`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2364`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 连招状态 跟踪当前进度 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ComboId` | 2366 |  |
| `int CurrentNodeIndex` | 2367 |  |
| `float WindowStartTime` | 2368 |  |
| `bool IsActive` | 2369 |  |

#### `YamaEngine.Gameplay.ComboSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2375`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 连招系统 管理连招的检测和推进 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void RegisterCombo(ComboDefinition combo)` | 2384 | summary> |
| `bool TryAdvanceCombo(GameplayAbilityComponent component, AbilityInputId input, float currentTime)` | 2396 | summary> |
| `void Tick(float currentTime)` | 2460 | summary> |

#### `YamaEngine.Gameplay.CooldownGroupManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2500`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 冷却组管理 共享冷却的能力组 / 比如所有火系法术共享一个冷却

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void DefineGroup(string groupName, float cooldownDuration)` | 2509 | summary> |
| `void TriggerCooldown(string groupName, float currentTime)` | 2522 | summary> |
| `bool IsOnCooldown(string groupName, float currentTime)` | 2535 | summary> |
| `float GetRemainingCooldown(string groupName, float currentTime)` | 2554 | summary> |
| `void ResetGroup(string groupName)` | 2574 | summary> |
| `void ResetAll()` | 2585 | summary> |

#### `YamaEngine.Gameplay.AbilityPredictionData`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2602`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力预测数据 客户端预测激活时记录 / 用于服务端确认或回滚

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long PredictionId` | 2604 |  |
| `long ComponentId` | 2605 |  |
| `int AbilityId` | 2606 |  |
| `float PredictionTime` | 2607 |  |
| `AbilityActivationResult PredictedResult` | 2608 |  |
| `Dictionary<string, object?> StateSnapshot` | 2609 |  |

#### `YamaEngine.Gameplay.AbilityPredictionManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2615`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 预测管理器 客户端预测和服务端确认 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AbilityPredictionData CreatePrediction(long componentId, int abilityId, float currentTime)` | 2624 | summary> |
| `bool ConfirmPrediction(long predictionId, AbilityActivationResult serverResult)` | 2646 | summary> |
| `void CleanupExpired(float currentTime, float timeout = 5f)` | 2677 | summary> |
| `int PendingCount` | 2696 | summary> |

#### `YamaEngine.Gameplay.IAbilityModifier`

- 类别：`public interface`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2716`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力修饰器接口 运行时修改能力行为 / 比如减少冷却 增加伤害 范围扩大

#### `YamaEngine.Gameplay.CooldownReductionModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2725`
- 继承/泛型尾缀：`: IAbilityModifier`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 冷却缩减修饰器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ModifierName` | 2727 |  |
| `CooldownReductionModifier(float reductionPercent)` | 2730 |  |
| `void ModifySpec(AbilitySpec spec)` | 2735 |  |

#### `YamaEngine.Gameplay.RangeExpansionModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2744`
- 继承/泛型尾缀：`: IAbilityModifier`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 范围扩大修饰器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ModifierName` | 2746 |  |
| `RangeExpansionModifier(float expansionPercent)` | 2749 |  |
| `void ModifySpec(AbilitySpec spec)` | 2754 |  |

#### `YamaEngine.Gameplay.DamageBoostModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2764`
- 继承/泛型尾缀：`: IAbilityModifier`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 伤害加成修饰器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ModifierName` | 2766 |  |
| `DamageBoostModifier(float boostPercent)` | 2769 |  |
| `void ModifySpec(AbilitySpec spec)` | 2774 |  |

#### `YamaEngine.Gameplay.AbilityModifierManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2784`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 修饰器管理器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void AddGlobalModifier(IAbilityModifier modifier)` | 2793 | summary> |
| `void AddAbilityModifier(int abilityId, IAbilityModifier modifier)` | 2805 | summary> |
| `void ApplyModifiers(AbilitySpec spec)` | 2822 | summary> |
| `void Clear()` | 2846 | summary> |

#### `YamaEngine.Gameplay.AbilityUIData`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2863`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力UI数据 提供给UI层显示 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AbilityId` | 2865 |  |
| `string Name` | 2866 |  |
| `string Description` | 2867 |  |
| `string IconPath` | 2868 |  |
| `int Level` | 2869 |  |
| `bool IsActive` | 2870 |  |
| `float CooldownProgress` | 2871 |  |
| `float CooldownRemaining` | 2872 |  |
| `bool IsGranted` | 2873 |  |
| `bool CanActivate` | 2874 |  |
| `AbilityInputId InputId` | 2875 |  |

#### `YamaEngine.Gameplay.AbilityUIDataCollector`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2881`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力UI数据收集器 从组件收集UI数据 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<AbilityUIData> Collect(GameplayAbilityComponent component)` | 2886 | summary> |

#### `YamaEngine.Gameplay.AbilityInstanceFactory`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:2924`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力实例工厂 根据类型名创建实例 / 支持反射创建自定义能力逻辑

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void RegisterType(string typeName, Type type)` | 2933 | summary> |
| `AbilityInstance? CreateInstance(AbilitySpec spec)` | 2946 | summary> |
| `int AutoRegisterFromAssembly(System.Reflection.Assembly assembly)` | 2982 | summary> |

#### `YamaEngine.Gameplay.AbilitySystemBootstrap`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:3017`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 系统集成辅助方法 用于测试和初始化 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayAbilitySystem Initialize()` | 3022 | summary> |
| `static GameplayAbilityComponent CreateTestComponent()` | 3110 | summary> |
| `static string RunSmokeTest()` | 3134 | summary> |

#### `YamaEngine.Gameplay.AbilityActivationRecord`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:3185`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力激活记录 用于回放 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Timestamp` | 3187 |  |
| `long ComponentId` | 3188 |  |
| `int AbilityId` | 3189 |  |
| `AbilityActivationResult Result` | 3190 |  |

#### `YamaEngine.Gameplay.AbilityRecorder`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:3196`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力录制器 记录所有激活事件 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void StartRecording()` | 3205 | summary> |
| `void StopRecording()` | 3217 | summary> |
| `void Record(AbilityActivationRecord record)` | 3228 | summary> |
| `List<AbilityActivationRecord> GetRecords()` | 3241 | summary> |
| `int RecordCount` | 3252 | summary> |
| `void BindToSystem(GameplayAbilitySystem system)` | 3266 | summary> |

#### `YamaEngine.Gameplay.AbilitySystemSerializer`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAbilitySystemV2.cs:3288`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 能力系统序列化器 用于存档 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SerializeComponent(GameplayAbilityComponent component)` | 3293 | summary> |
| `string SerializeSpec(AbilitySpec spec)` | 3335 | summary> |

### 源文件 `YamaEngine/Gameplay/GameplayAttributeSystem.cs`

该文件 1914 行；下列 21 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Text`

#### `YamaEngine.Gameplay.AttributeCategory`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:19`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性类型 分类用 / /summary>

#### `YamaEngine.Gameplay.AttributeValueType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:40`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性值类型 决定怎么显示和处理 / /summary>

#### `YamaEngine.Gameplay.AttributeModifierOp`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:59`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性修饰器操作符 / /summary>

#### `YamaEngine.Gameplay.AttributeModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:85`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性修饰器 临时修改属性值 / 比如装备加成 buff加成 技能加成

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long ModifierId` | 88 |  |
| `AttributeModifierOp Op` | 91 |  |
| `float Magnitude` | 94 |  |
| `string SourceTag` | 97 |  |
| `int Priority` | 100 |  |
| `bool IsTemporary` | 103 |  |
| `float RemainingDuration` | 106 |  |
| `float ElapsedDuration` | 109 |  |
| `List<string> Tags` | 112 |  |
| `Dictionary<string, string> Metadata` | 115 |  |
| `bool IsExpired` | 118 |  |
| `int SourceEffectHandle` | 128 |  |
| `AttributeModifier()` | 130 |  |
| `AttributeModifier(AttributeModifierOp op, float magnitude, int sourceHandle = 0)` | 138 | summary> |
| `static AttributeModifier CreateAdd(float magnitude, string sourceTag = "")` | 151 | summary> |
| `static AttributeModifier CreatePercentAdd(float percent, string sourceTag = "")` | 164 | summary> |
| `static AttributeModifier CreateTemporary(AttributeModifierOp op, float magnitude, float duration, string sourceTag = "")` | 177 | summary> |
| `override string ToString()` | 189 |  |

#### `YamaEngine.Gameplay.IAttributeFormula`

- 类别：`public interface`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:215`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性计算公式接口 自定义计算逻辑 / /summary>

#### `YamaEngine.Gameplay.AttributeCalculationContext`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:223`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性计算上下文 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameplayAttributeSetFull? AttributeSet` | 226 |  |
| `string AttributeName` | 229 |  |
| `float BaseValue` | 232 |  |
| `List<AttributeModifier> Modifiers` | 235 |  |
| `Dictionary<string, object?> CustomData` | 238 |  |
| `float GetAttributeValue(string name)` | 243 | summary> |
| `float GetAttributeBaseValue(string name)` | 251 | summary> |

#### `YamaEngine.Gameplay.SimpleFormula`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:260`
- 继承/泛型尾缀：`: IAttributeFormula`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 简单公式 基础值+所有加法修饰器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Calculate(AttributeCalculationContext context)` | 262 |  |

#### `YamaEngine.Gameplay.DerivedAttributeFormula`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:330`
- 继承/泛型尾缀：`: IAttributeFormula`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 派生属性公式 根据其他属性计算 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DerivedAttributeFormula(string sourceAttributeName, float coefficient, float offset = 0f)` | 336 |  |
| `float Calculate(AttributeCalculationContext context)` | 343 |  |

#### `YamaEngine.Gameplay.LinearAttributeFormula`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:353`
- 继承/泛型尾缀：`: IAttributeFormula`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 线性公式 result = a*level + b*attr + c / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LinearAttributeFormula(string sourceAttr, float a, float b, float c)` | 360 |  |
| `float Calculate(AttributeCalculationContext context)` | 368 |  |

#### `YamaEngine.Gameplay.AttributeDefinition`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:382`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性定义 静态描述一个属性 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 385 |  |
| `string DisplayName` | 388 |  |
| `string Description` | 391 |  |
| `AttributeCategory Category` | 394 |  |
| `AttributeValueType ValueType` | 397 |  |
| `float DefaultValue` | 400 |  |
| `float MinValue` | 403 |  |
| `float MaxValue` | 406 |  |
| `bool HasMaxCap` | 409 |  |
| `string? MaxAttribute` | 412 |  |
| `bool AllowNegative` | 415 |  |
| `bool RecalculatePerFrame` | 418 |  |
| `IAttributeFormula? Formula` | 421 |  |
| `List<string> Dependencies` | 424 |  |
| `string IconPath` | 427 |  |
| `string Unit` | 430 |  |
| `bool IsVisible` | 433 |  |
| `Dictionary<string, string> Metadata` | 436 |  |
| `override string ToString()` | 438 |  |

#### `YamaEngine.Gameplay.AttributeDefinitionRepository`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:447`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性定义仓库 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Register(AttributeDefinition def)` | 452 |  |
| `AttributeDefinition? Get(string name)` | 464 |  |
| `List<AttributeDefinition> GetAll()` | 474 |  |
| `List<AttributeDefinition> GetByCategory(AttributeCategory category)` | 482 |  |
| `void Clear()` | 490 |  |
| `int Count` | 498 |  |

#### `YamaEngine.Gameplay.GameplayAttributeFull`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:512`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性实例 完整实现 替代GAS V2里的占位 / 一个属性包含基础值 当前值 修饰器列表

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AttributeDefinition Definition` | 515 |  |
| `float BaseValue` | 518 |  |
| `float CurrentValue` | 521 |  |
| `GameplayAttributeSetFull? OwnerSet` | 531 |  |
| `event Action<GameplayAttributeFull, float, float>? ValueChanged` | 534 |  |
| `GameplayAttributeFull(AttributeDefinition definition)` | 536 |  |
| `int ModifierCount` | 546 | summary> |
| `void AddModifier(AttributeModifier modifier)` | 560 | summary> |
| `bool RemoveModifier(long modifierId)` | 576 | summary> |
| `int RemoveModifiersBySource(string sourceTag)` | 594 | summary> |
| `List<AttributeModifier> GetAllModifiers()` | 611 | summary> |
| `void SetBaseValue(float value)` | 622 | summary> |
| `void ModifyBaseValue(float delta)` | 632 | summary> |
| `void ModifyCurrentValue(float delta)` | 643 | summary> |
| `void SetCurrentValue(float value)` | 658 | summary> |
| `void Recalculate()` | 673 | summary> |
| `void RecalculateIfNeeded()` | 721 | summary> |
| `void MarkDirty()` | 732 | summary> |
| `void Tick(float deltaTime)` | 766 | summary> |
| `void ClearAllModifiers()` | 807 | summary> |
| `void ResetToBase()` | 820 | summary> |
| `float GetPercentage()` | 829 | summary> |
| `override string ToString()` | 843 |  |

#### `YamaEngine.Gameplay.GameplayAttributeSetFull`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:857`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性集 完整实现 替代GAS V2里的占位 / 管理一组属性 提供统一访问

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameplayAbilityComponent? OwnerComponent` | 869 |  |
| `event Action<GameplayAttributeSetFull, GameplayAttributeFull, float, float>? AttributeChanged` | 872 |  |
| `GameplayAttributeSetFull(AttributeDefinitionRepository defs)` | 874 |  |
| `int Count` | 882 | summary> |
| `GameplayAttributeFull? CreateAttribute(string name)` | 896 | summary> |
| `GameplayAttributeFull? GetAttribute(string name)` | 948 | summary> |
| `void SetAttribute(string name, float baseValue)` | 961 | summary> |
| `bool ModifyAttribute(string name, float delta)` | 986 | summary> |
| `bool SetAttributeValue(string name, float value)` | 997 | summary> |
| `float GetAttributeValue(string name)` | 1008 | summary> |
| `float GetAttributeBaseValue(string name)` | 1017 | summary> |
| `bool AddModifier(string name, AttributeModifier modifier)` | 1026 | summary> |
| `int RemoveModifiersBySource(string name, string sourceTag)` | 1037 | summary> |
| `List<GameplayAttributeFull> GetAllAttributes()` | 1047 | summary> |
| `List<GameplayAttributeFull> GetAttributesByCategory(AttributeCategory category)` | 1058 | summary> |
| `void InitializeFromDefinitions()` | 1071 | summary> |
| `void Tick(float deltaTime)` | 1082 | summary> |
| `void RecalculateAll()` | 1099 | summary> |
| `void Clear()` | 1116 | summary> |
| `override string ToString()` | 1127 | summary> |

#### `YamaEngine.Gameplay.GameplayAttributeSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:1149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性系统管理器 全局入口 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayAttributeSystem Instance` | 1155 |  |
| `AttributeDefinitionRepository Definitions` | 1171 |  |
| `event Action<GameplayAttributeSetFull, GameplayAttributeFull, float, float>? GlobalAttributeChanged` | 1178 |  |
| `GameplayAttributeSetFull CreateSet()` | 1185 | summary> |
| `void DestroySet(GameplayAttributeSetFull set)` | 1205 | summary> |
| `List<GameplayAttributeSetFull> GetAllSets()` | 1218 | summary> |
| `void Tick(float deltaTime)` | 1229 | summary> |
| `bool RegisterDefinition(AttributeDefinition def)` | 1246 | summary> |
| `void Shutdown()` | 1254 | summary> |

#### `YamaEngine.Gameplay.AttributePresetFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:1275`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性预设工厂 创建常用属性定义 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AttributeDefinition CreateHealth()` | 1280 | summary> |
| `static AttributeDefinition CreateMaxHealth()` | 1302 | summary> |
| `static AttributeDefinition CreateMana()` | 1321 | summary> |
| `static AttributeDefinition CreateMaxMana()` | 1342 | summary> |
| `static AttributeDefinition CreateStamina()` | 1358 | summary> |
| `static AttributeDefinition CreateMaxStamina()` | 1378 | summary> |
| `static AttributeDefinition CreateAttack()` | 1394 | summary> |
| `static AttributeDefinition CreateSpellPower()` | 1411 | summary> |
| `static AttributeDefinition CreateDefense()` | 1428 | summary> |
| `static AttributeDefinition CreateMagicResist()` | 1445 | summary> |
| `static AttributeDefinition CreateMoveSpeed()` | 1462 | summary> |
| `static AttributeDefinition CreateAttackSpeed()` | 1480 | summary> |
| `static AttributeDefinition CreateCritRate()` | 1497 | summary> |
| `static AttributeDefinition CreateCritDamage()` | 1515 | summary> |
| `static AttributeDefinition CreateShield()` | 1533 | summary> |
| `static AttributeDefinition CreateLevel()` | 1550 | summary> |
| `static AttributeDefinition CreateExperience()` | 1568 | summary> |
| `static AttributeDefinition CreateGold()` | 1585 | summary> |
| `static List<AttributeDefinition> GetAllPresets()` | 1602 | summary> |
| `static void RegisterAll(GameplayAttributeSystem system)` | 1630 | summary> |

#### `YamaEngine.Gameplay.AttributeUIData`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:1646`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性UI数据 提供给前端显示 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1648 |  |
| `string DisplayName` | 1649 |  |
| `string Description` | 1650 |  |
| `float BaseValue` | 1651 |  |
| `float CurrentValue` | 1652 |  |
| `float Percentage` | 1653 |  |
| `AttributeValueType ValueType` | 1654 |  |
| `string Unit` | 1655 |  |
| `string IconPath` | 1656 |  |
| `AttributeCategory Category` | 1657 |  |
| `bool IsVisible` | 1658 |  |
| `List<string> ModifierSources` | 1659 |  |

#### `YamaEngine.Gameplay.AttributeUIDataCollector`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:1665`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性UI数据收集器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<AttributeUIData> Collect(GameplayAttributeSetFull set, bool onlyVisible = true)` | 1670 | summary> |
| `static List<AttributeUIData> CollectByCategory(GameplayAttributeSetFull set, AttributeCategory category)` | 1706 | summary> |

#### `YamaEngine.Gameplay.AttributeSetSnapshot`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:1745`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性快照 用于存档 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, float> BaseValues` | 1747 |  |
| `Dictionary<string, float> CurrentValues` | 1748 |  |
| `List<ModifierSnapshot> Modifiers` | 1749 |  |

#### `YamaEngine.Gameplay.ModifierSnapshot`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:1755`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 修饰器快照 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AttributeName` | 1757 |  |
| `AttributeModifierOp Op` | 1758 |  |
| `float Magnitude` | 1759 |  |
| `string SourceTag` | 1760 |  |
| `bool IsTemporary` | 1761 |  |
| `float RemainingDuration` | 1762 |  |

#### `YamaEngine.Gameplay.AttributeSetSnapshotTool`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:1768`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性快照工具 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AttributeSetSnapshot CreateSnapshot(GameplayAttributeSetFull set)` | 1773 | summary> |
| `static void RestoreFromSnapshot(GameplayAttributeSetFull set, AttributeSetSnapshot snapshot)` | 1804 | summary> |

#### `YamaEngine.Gameplay.AttributeSystemBootstrap`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayAttributeSystem.cs:1844`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性系统启动器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayAttributeSystem Initialize()` | 1846 |  |
| `static string RunSmokeTest()` | 1853 |  |

### 源文件 `YamaEngine/Gameplay/GameplayCueSystem.cs`

该文件 1686 行；下列 22 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Text`

#### `YamaEngine.Gameplay.CueType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:20`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue类型 表现的类型 / /summary>

#### `YamaEngine.Gameplay.CueTriggerMoment`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:41`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue触发时机 / /summary>

#### `YamaEngine.Gameplay.CuePriority`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:62`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue优先级 / /summary>

#### `YamaEngine.Gameplay.CuePlayMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:77`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue播放模式 / /summary>

#### `YamaEngine.Gameplay.CueParameters`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue参数 传递给表现层的数据 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Location` | 97 |  |
| `Vector3 Direction` | 100 |  |
| `Quaternion Rotation` | 103 |  |
| `float Scale` | 106 |  |
| `GameplayAbilityComponent? SourceComponent` | 109 |  |
| `GameplayAbilityComponent? TargetComponent` | 112 |  |
| `float Magnitude` | 115 |  |
| `string? Text` | 118 |  |
| `Vector4 Color` | 121 |  |
| `float Duration` | 124 |  |
| `Dictionary<string, object?> CustomData` | 127 |  |
| `long EffectInstanceId` | 130 |  |
| `long AbilityInstanceId` | 133 |  |
| `List<string> Tags` | 136 |  |
| `void SetCustomData(string key, object? value)` | 141 | summary> |
| `T? GetCustomData<T>(string key)` | 149 | summary> |
| `CueParameters Clone()` | 156 |  |

#### `YamaEngine.Gameplay.GameplayCueSpec`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue规格 静态描述一个表现 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CueId` | 194 |  |
| `string Name` | 197 |  |
| `CueType Type` | 200 |  |
| `CueTriggerMoment TriggerMoment` | 203 |  |
| `CuePriority Priority` | 206 |  |
| `CuePlayMode PlayMode` | 209 |  |
| `string AssetPath` | 212 |  |
| `List<string> AlternateAssetPaths` | 215 |  |
| `float DefaultDuration` | 218 |  |
| `float Volume` | 221 |  |
| `float Pitch` | 224 |  |
| `bool AttachToTarget` | 227 |  |
| `string AttachSocket` | 230 |  |
| `Vector3 LocationOffset` | 233 |  |
| `Quaternion RotationOffset` | 236 |  |
| `float MaxPlayDistance` | 239 |  |
| `bool DistanceAttenuation` | 242 |  |
| `int MaxConcurrentPlays` | 245 |  |
| `float Cooldown` | 248 |  |
| `float RandomDelayMin` | 251 |  |
| `float RandomDelayMax` | 252 |  |
| `List<int> ChildCueIds` | 255 |  |
| `List<string> RequiredTags` | 258 |  |
| `List<string> BlockedTags` | 261 |  |
| `Dictionary<string, string> Metadata` | 264 |  |
| `override string ToString()` | 266 |  |

#### `YamaEngine.Gameplay.GameplayCueSpecRepository`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:275`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue规格仓库 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Register(GameplayCueSpec spec)` | 281 |  |
| `bool Unregister(int cueId)` | 295 |  |
| `GameplayCueSpec? GetById(int cueId)` | 307 |  |
| `GameplayCueSpec? GetByName(string name)` | 316 |  |
| `List<GameplayCueSpec> GetAll()` | 327 |  |
| `List<GameplayCueSpec> GetByType(CueType type)` | 335 |  |
| `List<GameplayCueSpec> GetByTriggerMoment(CueTriggerMoment moment)` | 343 |  |
| `void Clear()` | 351 |  |
| `int Count` | 360 |  |

#### `YamaEngine.Gameplay.GameplayCueInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:373`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue实例 运行时播放中的Cue / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long InstanceId` | 376 |  |
| `GameplayCueSpec Spec` | 379 |  |
| `CueParameters Parameters` | 382 |  |
| `float StartTime` | 385 |  |
| `float ElapsedTime` | 388 |  |
| `bool IsActive` | 391 |  |
| `bool IsStopped` | 394 |  |
| `GameplayCueInstance(GameplayCueSpec spec, CueParameters parameters)` | 399 |  |
| `bool ShouldAutoEnd` | 409 | summary> |
| `float GetProgress()` | 422 | summary> |
| `void Stop()` | 432 | summary> |
| `override string ToString()` | 439 |  |

#### `YamaEngine.Gameplay.IGameplayCueHandler`

- 类别：`public interface`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:453`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue处理器接口 实际执行表现的逻辑 / 每种类型有不同的处理器

#### `YamaEngine.Gameplay.VisualCueHandler`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:477`
- 继承/泛型尾缀：`: IGameplayCueHandler`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 视觉特效处理器 占位实现 / 实际项目里对接粒子系统

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CueType HandledType` | 479 |  |
| `GameplayCueInstance HandlePlay(GameplayCueSpec spec, CueParameters parameters)` | 481 |  |
| `void HandleStop(GameplayCueInstance instance)` | 494 |  |
| `void HandleUpdate(GameplayCueInstance instance, float deltaTime)` | 500 |  |

#### `YamaEngine.Gameplay.AudioCueHandler`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:509`
- 继承/泛型尾缀：`: IGameplayCueHandler`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 音效处理器 占位实现 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CueType HandledType` | 511 |  |
| `GameplayCueInstance HandlePlay(GameplayCueSpec spec, CueParameters parameters)` | 513 |  |
| `void HandleStop(GameplayCueInstance instance)` | 526 |  |
| `void HandleUpdate(GameplayCueInstance instance, float deltaTime)` | 531 |  |

#### `YamaEngine.Gameplay.CameraShakeCueHandler`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:540`
- 继承/泛型尾缀：`: IGameplayCueHandler`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 震屏处理器 占位实现 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CueType HandledType` | 542 |  |
| `GameplayCueInstance HandlePlay(GameplayCueSpec spec, CueParameters parameters)` | 544 |  |
| `void HandleStop(GameplayCueInstance instance)` | 551 |  |
| `void HandleUpdate(GameplayCueInstance instance, float deltaTime)` | 556 |  |

#### `YamaEngine.Gameplay.UICueHandler`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:565`
- 继承/泛型尾缀：`: IGameplayCueHandler`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / UI提示处理器 飘字等 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CueType HandledType` | 567 |  |
| `GameplayCueInstance HandlePlay(GameplayCueSpec spec, CueParameters parameters)` | 569 |  |
| `void HandleStop(GameplayCueInstance instance)` | 576 |  |
| `void HandleUpdate(GameplayCueInstance instance, float deltaTime)` | 581 |  |

#### `YamaEngine.Gameplay.CompositeCueHandler`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:590`
- 继承/泛型尾缀：`: IGameplayCueHandler`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 组合Cue处理器 同时触发多个子Cue / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CueType HandledType` | 592 |  |
| `CompositeCueHandler(GameplayCueManager manager)` | 596 |  |
| `GameplayCueInstance HandlePlay(GameplayCueSpec spec, CueParameters parameters)` | 601 |  |
| `void HandleStop(GameplayCueInstance instance)` | 614 |  |
| `void HandleUpdate(GameplayCueInstance instance, float deltaTime)` | 620 |  |

#### `YamaEngine.Gameplay.GameplayCueManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:632`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue管理器 全局管理Cue的播放 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayCueManager Instance` | 638 |  |
| `GameplayCueSpecRepository Specs` | 654 |  |
| `Vector3 ObserverPosition` | 668 |  |
| `event Action<GameplayCueInstance>? CuePlayed` | 674 |  |
| `event Action<GameplayCueInstance>? CueStopped` | 675 |  |
| `float CurrentTime` | 678 |  |
| `void RegisterHandler(IGameplayCueHandler handler)` | 697 | summary> |
| `GameplayCueInstance? PlayCue(int cueId, CueParameters? parameters = null)` | 709 | summary> |
| `GameplayCueInstance? PlayCueByName(string name, CueParameters? parameters = null)` | 720 | summary> |
| `bool StopCue(long instanceId)` | 855 | summary> |
| `int StopAllBySpecId(int cueId)` | 870 | summary> |
| `void StopAll()` | 923 | summary> |
| `List<GameplayCueInstance> GetAllActiveCues()` | 940 | summary> |
| `int ActiveCueCount` | 951 | summary> |
| `void Tick(float deltaTime)` | 965 | summary> |
| `void Shutdown()` | 1032 | summary> |

#### `YamaEngine.Gameplay.CueEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:1056`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue事件 由能力/效果系统触发 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CueId` | 1058 |  |
| `CueTriggerMoment Moment` | 1059 |  |
| `CueParameters Parameters` | 1060 |  |
| `CueEvent(int cueId, CueTriggerMoment moment, CueParameters parameters)` | 1062 |  |

#### `YamaEngine.Gameplay.CueEventHandler`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:1073`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue事件处理器 把GAS事件转换为Cue播放 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CueEventHandler(GameplayCueManager manager)` | 1077 |  |
| `void OnEffectApplied(GameplayEffectContainerFull container, GameplayEffectInstance instance)` | 1085 | summary> |
| `void OnEffectRemoved(GameplayEffectContainerFull container, GameplayEffectInstance instance, EffectRemoveReason reason)` | 1102 | summary> |
| `void OnEffectPeriodTriggered(GameplayEffectContainerFull container, GameplayEffectInstance instance)` | 1118 | summary> |
| `void OnAbilityActivated(GameplayAbilityComponent component, AbilityInstance instance, AbilityActivationResult result)` | 1135 | summary> |

#### `YamaEngine.Gameplay.GameplayCueFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:1159`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue预设工厂 创建常用Cue / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayCueSpec CreateDamageNumberCue(int cueId)` | 1164 | summary> |
| `static GameplayCueSpec CreateHealNumberCue(int cueId)` | 1182 | summary> |
| `static GameplayCueSpec CreateHitEffectCue(int cueId)` | 1200 | summary> |
| `static GameplayCueSpec CreateFireballCue(int cueId)` | 1219 | summary> |
| `static GameplayCueSpec CreateHitSoundCue(int cueId)` | 1236 | summary> |
| `static GameplayCueSpec CreateCastSoundCue(int cueId)` | 1257 | summary> |
| `static GameplayCueSpec CreateCameraShakeCue(int cueId, float intensity)` | 1277 | summary> |
| `static GameplayCueSpec CreateBuffAuraCue(int cueId)` | 1298 | summary> |
| `static GameplayCueSpec CreateDebuffEffectCue(int cueId)` | 1317 | summary> |
| `static GameplayCueSpec CreateDeathEffectCue(int cueId)` | 1336 | summary> |
| `static List<GameplayCueSpec> GetAllPresets()` | 1353 | summary> |
| `static void RegisterAll(GameplayCueManager manager)` | 1373 | summary> |

#### `YamaEngine.Gameplay.GameplayCueNotifier`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:1389`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue通知器 提供简化的触发接口 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Initialize(GameplayCueManager manager)` | 1393 |  |
| `static void NotifyDamage(Vector3 location, float damage, bool isCrit = false)` | 1401 | summary> |
| `static void NotifyHeal(Vector3 location, float heal)` | 1420 | summary> |
| `static void NotifyHit(Vector3 location, Vector3 direction)` | 1438 | summary> |
| `static void NotifyCast(Vector3 location, Vector3 direction)` | 1455 | summary> |
| `static void NotifyCameraShake(float intensity)` | 1471 | summary> |

#### `YamaEngine.Gameplay.CueStatistics`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:1491`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue统计信息 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalSpecs` | 1493 |  |
| `int ActiveInstances` | 1494 |  |
| `Dictionary<CueType, int> ActiveByType` | 1495 |  |
| `Dictionary<int, int> PlayCountBySpec` | 1496 |  |
| `List<string> TopPlayedCues` | 1497 |  |

#### `YamaEngine.Gameplay.CueAnalyzer`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:1503`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue分析器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CueAnalyzer(GameplayCueManager manager)` | 1511 |  |
| `CueStatistics CollectStatistics()` | 1528 | summary> |
| `string ExportReport()` | 1564 | summary> |
| `void Reset()` | 1593 | summary> |

#### `YamaEngine.Gameplay.CueSystemBootstrap`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayCueSystem.cs:1609`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Cue系统启动器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayCueManager Initialize()` | 1611 |  |
| `static string RunSmokeTest()` | 1619 |  |

### 源文件 `YamaEngine/Gameplay/GameplayEffectSystem.cs`

该文件 1954 行；下列 30 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Linq`

#### `YamaEngine.Gameplay.EffectDurationType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:17`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果持续类型 决定效果怎么过期 / /summary>

#### `YamaEngine.Gameplay.EffectPeriodType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:30`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果周期类型 效果怎么周期触发 / /summary>

#### `YamaEngine.Gameplay.EffectStackingMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:45`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果叠加模式 多个相同效果怎么处理 / /summary>

#### `YamaEngine.Gameplay.EffectOperator`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:62`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果操作符 怎么修改属性 / /summary>

#### `YamaEngine.Gameplay.EffectApplicationTarget`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:89`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果施加位置 在哪一端执行 / /summary>

#### `YamaEngine.Gameplay.EffectSourceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:104`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果来源类型 标记效果从哪来的 / /summary>

#### `YamaEngine.Gameplay.GameplayModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:128`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性修改器 描述怎么修改一个属性 / 一个效果可以有多个修改器 同时改多个属性

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AttributeName` | 131 |  |
| `EffectOperator Operator` | 134 |  |
| `float Magnitude` | 137 |  |
| `string? BasedOnAttribute` | 140 |  |
| `float BasedOnCoefficient` | 143 |  |
| `List<string> Tags` | 146 |  |
| `bool ImmuneToCrit` | 149 |  |
| `Dictionary<string, string> Metadata` | 152 |  |
| `float CalculateMagnitude(GameplayAttributeSet? attributes)` | 157 | summary> |
| `GameplayModifier Clone()` | 173 |  |

#### `YamaEngine.Gameplay.GameplayEffectSpec`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:198`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：40
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果规格 静态描述 一个buff/debuff的定义 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EffectId` | 201 |  |
| `string Name` | 204 |  |
| `string Description` | 207 |  |
| `EffectDurationType DurationType` | 210 |  |
| `float Duration` | 213 |  |
| `EffectPeriodType PeriodType` | 216 |  |
| `float PeriodInterval` | 219 |  |
| `int PeriodCount` | 222 |  |
| `EffectStackingMode StackingMode` | 225 |  |
| `int MaxStacks` | 228 |  |
| `List<GameplayModifier> Modifiers` | 231 |  |
| `List<string> GrantedTags` | 234 |  |
| `List<string> RequiredTags` | 237 |  |
| `List<string> BlockedTags` | 240 |  |
| `List<string> RemoveTags` | 243 |  |
| `EffectApplicationTarget ApplicationTarget` | 246 |  |
| `EffectSourceType SourceType` | 249 |  |
| `int Priority` | 252 |  |
| `List<int> OnApplyCueIds` | 255 |  |
| `List<int> OnRemoveCueIds` | 258 |  |
| `List<int> OnPeriodCueIds` | 261 |  |
| `bool IsDispellable` | 264 |  |
| `int DispelLevel` | 267 |  |
| `bool IsBeneficial` | 270 |  |
| `string IconPath` | 273 |  |
| `bool RecalculatePerTick` | 276 |  |
| `bool Stackable` | 279 |  |
| `float Period` | 280 |  |
| `EffectType Type` | 281 |  |
| `Dictionary<string, string> Metadata` | 292 |  |
| `GameplayEffect? Def` | 297 | summary>效果定义 (运行时, 指向 GameplayAbilitySystem 的 GameplayEffect)。</summary> |
| `int StackCount` | 300 | summary>当前叠加层数。</summary> |
| `float DurationRemaining` | 303 | summary>剩余持续时间 (秒)。</summary> |
| `float NextPeriodTime` | 306 | summary>下次周期触发时间 (秒)。</summary> |
| `bool IsValid` | 309 | summary>是否仍有效 (未被移除)。</summary> |
| `bool IsPeriodic` | 312 | summary>是否为周期效果。</summary> |
| `float CalcMagnitude(EffectModifier mod)` | 315 | summary>计算某修改器在当前等级下的量值。</summary> |
| `GameplayEffectSpec Clone()` | 319 |  |
| `override string ToString()` | 358 |  |
| `static implicit operator GameplayEffectSpec(EffectSpec spec)` | 366 | summary> |

#### `YamaEngine.Gameplay.GameplayEffectSpecRepository`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:385`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果规格仓库 管理所有效果定义 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Register(GameplayEffectSpec spec)` | 391 |  |
| `bool Unregister(int effectId)` | 405 |  |
| `GameplayEffectSpec? GetById(int effectId)` | 417 |  |
| `GameplayEffectSpec? GetByName(string name)` | 426 |  |
| `List<GameplayEffectSpec> GetAll()` | 437 |  |
| `void Clear()` | 445 |  |
| `int Count` | 454 |  |

#### `YamaEngine.Gameplay.GameplayEffectInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:472`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果实例 运行时的效果 / 一个效果规格被应用后创建一个实例

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long InstanceId` | 475 |  |
| `GameplayEffectSpec Spec` | 478 |  |
| `int StackCount` | 481 |  |
| `float RemainingDuration` | 484 |  |
| `float ElapsedDuration` | 487 |  |
| `float PeriodTimer` | 490 |  |
| `int PeriodTriggeredCount` | 493 |  |
| `float AppliedTime` | 496 |  |
| `GameplayAbilityComponent? SourceComponent` | 499 |  |
| `GameplayAbilityComponent? TargetComponent` | 502 |  |
| `bool IsActive` | 505 |  |
| `bool IsRemoved` | 508 |  |
| `Dictionary<string, object?> CustomData` | 511 |  |
| `GameplayEffectInstance(GameplayEffectSpec spec)` | 516 |  |
| `bool IsInstant` | 526 | summary> |
| `bool IsExpired` | 531 | summary> |
| `float GetDurationProgress()` | 544 | summary> |
| `void RefreshDuration()` | 554 | summary> |
| `bool AddStack()` | 563 | summary> |
| `bool RemoveStack()` | 573 | summary> |
| `override string ToString()` | 580 |  |

#### `YamaEngine.Gameplay.GameplayEffectContainerFull`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:595`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果容器 替换GAS V2里的占位类型 / 这是完整的实现 挂在能力组件上

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameplayAbilityComponent? OwnerComponent` | 598 |  |
| `event Action<GameplayEffectContainerFull, GameplayEffectInstance>? EffectApplied` | 610 |  |
| `event Action<GameplayEffectContainerFull, GameplayEffectInstance, EffectRemoveReason>? EffectRemoved` | 613 |  |
| `event Action<GameplayEffectContainerFull, GameplayEffectInstance>? EffectStackChanged` | 616 |  |
| `event Action<GameplayEffectContainerFull, GameplayEffectInstance>? EffectPeriodTriggered` | 619 |  |
| `GameplayEffectInstance? ApplyEffect(` | 624 | summary> |
| `bool RemoveEffect(long instanceId, EffectRemoveReason reason)` | 850 | summary> |
| `int RemoveAllBySpecId(int specId, EffectRemoveReason reason)` | 888 | summary> |
| `int DispelAll(int maxDispelLevel, EffectRemoveReason reason)` | 910 | summary> |
| `int RemoveAllDebuffs(EffectRemoveReason reason)` | 933 | summary> |
| `int RemoveAllBuffs(EffectRemoveReason reason)` | 956 | summary> |
| `void ClearAllEffects(EffectRemoveReason reason)` | 979 | summary> |
| `List<GameplayEffectInstance> GetAllActiveEffects()` | 996 | summary> |
| `List<GameplayEffectInstance> GetEffectsBySpecId(int specId)` | 1007 | summary> |
| `bool HasEffect(int specId)` | 1020 | summary> |
| `int ActiveEffectCount` | 1031 | summary> |
| `void Tick(float deltaTime)` | 1045 | summary> |

#### `YamaEngine.Gameplay.EffectRemoveReason`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1141`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果移除原因 / /summary>

#### `YamaEngine.Gameplay.GameplayEffectSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1160`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果系统管理器 全局入口 / 管理效果规格仓库和所有效果容器

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayEffectSystem Instance` | 1166 |  |
| `GameplayEffectSpecRepository Specs` | 1182 |  |
| `event Action<GameplayEffectContainerFull, GameplayEffectInstance>? GlobalEffectApplied` | 1189 |  |
| `event Action<GameplayEffectContainerFull, GameplayEffectInstance, EffectRemoveReason>? GlobalEffectRemoved` | 1190 |  |
| `GameplayEffectContainerFull CreateContainer(GameplayAbilityComponent owner)` | 1197 | summary> |
| `void DestroyContainer(GameplayEffectContainerFull container)` | 1218 | summary> |
| `void Tick(float deltaTime)` | 1230 | summary> |
| `void LoadSpecsFromConfig(IEnumerable<GameplayEffectSpec> specs)` | 1247 | summary> |
| `void Shutdown()` | 1259 | summary> |

#### `YamaEngine.Gameplay.GameplayEffectFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1280`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果工厂 创建常用效果 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayEffectSpec CreateDamageEffect(int effectId, string name, float damage)` | 1285 | summary> |
| `static GameplayEffectSpec CreateHealEffect(int effectId, string name, float heal)` | 1310 | summary> |
| `static GameplayEffectSpec CreateDotEffect(int effectId, string name, float damagePerTick, float interval, float duration)` | 1335 | summary> |
| `static GameplayEffectSpec CreateHotEffect(int effectId, string name, float healPerTick, float interval, float duration)` | 1365 | summary> |
| `static GameplayEffectSpec CreateStatBuffEffect(` | 1393 | summary> |
| `static GameplayEffectSpec CreateStunEffect(int effectId, string name, float duration)` | 1422 | summary> |
| `static GameplayEffectSpec CreateSlowEffect(int effectId, string name, float slowPercent, float duration)` | 1443 | summary> |
| `static GameplayEffectSpec CreateShieldEffect(int effectId, string name, float shieldAmount, float duration)` | 1472 | summary> |

#### `YamaEngine.Gameplay.EffectCalculationContext`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1504`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果计算上下文 包含计算修改量时的所有信息 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameplayAbilityComponent? Source` | 1506 |  |
| `GameplayAbilityComponent? Target` | 1507 |  |
| `GameplayEffectSpec? EffectSpec` | 1508 |  |
| `int StackCount` | 1509 |  |
| `Dictionary<string, object?> CustomData` | 1510 |  |
| `float SourceLevel` | 1512 |  |
| `float TargetLevel` | 1513 |  |
| `float GetSourceAttribute(string name)` | 1518 | summary> |
| `float GetTargetAttribute(string name)` | 1526 | summary> |

#### `YamaEngine.Gameplay.IEffectCalculator`

- 类别：`public interface`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1535`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果计算器 自定义计算逻辑 / /summary>

#### `YamaEngine.Gameplay.LinearCalculator`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1543`
- 继承/泛型尾缀：`: IEffectCalculator`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 简单线性计算 magnitude = a * level + b / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LinearCalculator(float coefficient, float baseValue)` | 1548 |  |
| `float CalculateMagnitude(GameplayModifier modifier, EffectCalculationContext context)` | 1554 |  |

#### `YamaEngine.Gameplay.PercentCalculator`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1563`
- 继承/泛型尾缀：`: IEffectCalculator`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 百分比计算 magnitude = base * percent / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PercentCalculator(string baseAttributeName, float percent)` | 1568 |  |
| `float CalculateMagnitude(GameplayModifier modifier, EffectCalculationContext context)` | 1574 |  |

#### `YamaEngine.Gameplay.EffectCalculatorRegistry`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1584`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 计算器注册表 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Register(string name, IEffectCalculator calculator)` | 1589 |  |
| `IEffectCalculator? Get(string name)` | 1598 |  |

#### `YamaEngine.Gameplay.IEffectCondition`

- 类别：`public interface`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1616`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果应用条件接口 / /summary>

#### `YamaEngine.Gameplay.AttributeCondition`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1624`
- 继承/泛型尾缀：`: IEffectCondition`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 属性条件 检查属性是否满足要求 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AttributeCondition(string attributeName, float minValue = float.MinValue, float maxValue = float.MaxValue)` | 1630 |  |
| `bool CanApply(EffectCalculationContext context)` | 1637 |  |

#### `YamaEngine.Gameplay.TagCondition`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1647`
- 继承/泛型尾缀：`: IEffectCondition`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签条件 检查标签 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TagCondition(IEnumerable<string>? required = null, IEnumerable<string>? blocked = null)` | 1652 |  |
| `bool CanApply(EffectCalculationContext context)` | 1658 |  |

#### `YamaEngine.Gameplay.ChanceCondition`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1681`
- 继承/泛型尾缀：`: IEffectCondition`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 概率条件 按概率应用 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ChanceCondition(float probability, int? seed = null)` | 1686 |  |
| `bool CanApply(EffectCalculationContext context)` | 1692 |  |

#### `YamaEngine.Gameplay.AndCondition`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1701`
- 继承/泛型尾缀：`: IEffectCondition`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 组合条件 AND / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AndCondition(params IEffectCondition[] conditions)` | 1705 |  |
| `bool CanApply(EffectCalculationContext context)` | 1710 |  |

#### `YamaEngine.Gameplay.OrCondition`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1724`
- 继承/泛型尾缀：`: IEffectCondition`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 组合条件 OR / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OrCondition(params IEffectCondition[] conditions)` | 1728 |  |
| `bool CanApply(EffectCalculationContext context)` | 1733 |  |

#### `YamaEngine.Gameplay.EffectPreset`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1752`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果预制体 一组效果的组合 / 比如一个技能同时造成伤害+减速+灼烧

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PresetId` | 1754 |  |
| `string Name` | 1755 |  |
| `List<int> EffectIds` | 1756 |  |
| `Dictionary<string, string> Metadata` | 1757 |  |

#### `YamaEngine.Gameplay.EffectPresetRepository`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1763`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 预制体仓库 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Register(EffectPreset preset)` | 1768 |  |
| `EffectPreset? GetById(int presetId)` | 1778 |  |
| `int ApplyPreset(int presetId, GameplayEffectContainerFull target, GameplayAbilityComponent? source = null)` | 1790 | summary> |

#### `YamaEngine.Gameplay.EffectUIData`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1816`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果UI数据 提供给前端显示buff/debuff条 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long InstanceId` | 1818 |  |
| `int EffectId` | 1819 |  |
| `string Name` | 1820 |  |
| `string Description` | 1821 |  |
| `string IconPath` | 1822 |  |
| `int StackCount` | 1823 |  |
| `float RemainingDuration` | 1824 |  |
| `float DurationProgress` | 1825 |  |
| `bool IsBeneficial` | 1826 |  |
| `bool IsDispellable` | 1827 |  |
| `EffectDurationType DurationType` | 1828 |  |

#### `YamaEngine.Gameplay.EffectUIDataCollector`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1834`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果UI数据收集器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<EffectUIData> Collect(GameplayEffectContainerFull container)` | 1836 |  |

#### `YamaEngine.Gameplay.EffectSystemBootstrap`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayEffectSystem.cs:1873`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 效果系统启动器 注册默认效果 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayEffectSystem Initialize()` | 1875 |  |
| `static string RunSmokeTest()` | 1893 |  |

### 源文件 `YamaEngine/Gameplay/GameplayFramework.cs`

该文件 501 行；下列 11 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.GameFramework`

#### `YamaEngine.Gameplay.ActorLifecycleState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayFramework.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`

#### `YamaEngine.Gameplay.Actor`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFramework.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 所有运行时游戏对象的基类。提供 Tick、生命周期与组件聚合。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 32 |  |
| `string Name` | 33 |  |
| `Vector3 Position` | 35 |  |
| `Quaternion Rotation` | 36 |  |
| `Vector3 Scale` | 37 |  |
| `bool TickEnabled` | 39 |  |
| `ActorLifecycleState LifecycleState` | 40 |  |
| `GameplayWorld? World` | 41 |  |
| `IReadOnlyList<ActorComponent> Components` | 42 |  |
| `Matrix4x4 GetWorldMatrix()` | 44 |  |
| `T AddComponent<T>() where T : ActorComponent, new()` | 51 |  |
| `T AttachComponent<T>(T component) where T : ActorComponent` | 58 |  |
| `T? GetComponent<T>() where T : ActorComponent` | 72 |  |
| `IEnumerable<T> GetComponents<T>() where T : ActorComponent` | 79 |  |
| `bool RemoveComponent(ActorComponent component)` | 85 |  |
| `virtual void OnBeginPlay()` | 130 |  |
| `virtual void OnTick(float deltaTime)` | 131 |  |
| `virtual void OnEndPlay()` | 132 |  |

#### `YamaEngine.Gameplay.ActorComponent`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Gameplay/GameplayFramework.cs:138`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Actor 的组件基类。区别于 ECS 里轻量 IComponent，ActorComponent 是有状态、可 Tick 的 OOP 组件。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 140 |  |
| `string Name` | 141 |  |
| `bool TickEnabled` | 142 |  |
| `Actor? Owner` | 143 |  |
| `bool HasBegunPlay` | 144 |  |
| `virtual void OnBeginPlay()` | 162 |  |
| `virtual void OnTick(float deltaTime)` | 163 |  |
| `virtual void OnEndPlay()` | 164 |  |

#### `YamaEngine.Gameplay.SceneObjectComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/GameplayFramework.cs:170`
- 继承/泛型尾缀：`: ActorComponent`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 一个把场景物件（SceneObject）和渲染数据接入 Gameplay 的桥组件。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SceneObject? Scene` | 172 |  |
| `void SyncFromOwner()` | 174 |  |
| `override void OnTick(float deltaTime)` | 182 |  |

#### `YamaEngine.Gameplay.Pawn`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFramework.cs:188`
- 继承/泛型尾缀：`: Actor`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 一个可被 Controller 占据并接收输入的 Actor。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Controller? CurrentController` | 190 |  |
| `Vector3 PendingMovementInput` | 191 |  |
| `float MoveSpeed` | 192 |  |
| `void AddMovementInput(Vector3 worldDirection, float scale = 1f)` | 194 |  |
| `Vector3 ConsumeMovementInput()` | 201 |  |
| `override void OnTick(float deltaTime)` | 208 |  |

#### `YamaEngine.Gameplay.Controller`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Gameplay/GameplayFramework.cs:222`
- 继承/泛型尾缀：`: Actor`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Controller —— 决定一个 Pawn 接受什么输入/AI 决策。是"灵魂"，Pawn 是"躯体"。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Pawn? PossessedPawn` | 224 |  |
| `void Possess(Pawn pawn)` | 226 |  |
| `void UnPossess()` | 235 |  |
| `virtual void OnPossess(Pawn pawn)` | 244 |  |
| `virtual void OnUnPossess(Pawn pawn)` | 245 |  |

#### `YamaEngine.Gameplay.PlayerController`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFramework.cs:252`
- 继承/泛型尾缀：`: Controller`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 由本地玩家操控的 Controller。负责将 InputCommand 翻译成 Pawn 的运动输入。 / 占据（Possess）一个 Pawn 后，收到的输入命令会被转换成该 Pawn 的运动输入。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `virtual void HandleInput(PlayerInputCommand command)` | 257 | summary> |

#### `YamaEngine.Gameplay.PlayerInputKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayFramework.cs:275`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`

#### `YamaEngine.Gameplay.PlayerInputCommand`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Gameplay/GameplayFramework.cs:285`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PlayerInputKind Kind` | 287 |  |
| `float Scale` | 288 |  |
| `string CustomName` | 289 |  |
| `PlayerInputCommand(PlayerInputKind kind, float scale = 1f, string customName = "")` | 291 |  |

#### `YamaEngine.Gameplay.GameMode`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFramework.cs:302`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 决定关卡的玩法规则：默认 Pawn 类、Controller 类、得分、胜利条件等。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 305 | summary>玩法规则名称。</summary> |
| `Func<Pawn>? DefaultPawnFactory` | 308 | summary>默认 Pawn 工厂，用于在 Start 时为本地玩家生成默认 Pawn。</summary> |
| `int PlayerScore` | 311 | summary>当前玩家得分。</summary> |
| `bool MatchHasEnded` | 314 | summary>比赛是否已结束。</summary> |
| `string EndReason` | 317 | summary>比赛结束原因。</summary> |
| `virtual void AddScore(int amount)` | 320 | summary>增加玩家得分（比赛已结束时忽略）。</summary> |
| `virtual void EndMatch(string reason)` | 327 | summary>结束比赛并记录结束原因。</summary> |
| `virtual PlayerController SpawnPlayerController(GameplayWorld world)` | 334 | summary>为所在世界生成本地玩家控制器。</summary> |
| `virtual void SpawnDefaultPawnFor(PlayerController controller, GameplayWorld world)` | 340 | summary>为指定控制器生成并占据默认 Pawn。</summary> |

#### `YamaEngine.Gameplay.GameplayWorld`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/GameplayFramework.cs:356`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 玩法世界 —— 管理所有 Actor 的生命周期、Tick 顺序与 GameMode。 / 它不是 RuntimeWorld（后者是渲染快照容器），而是 OOP 玩法层。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameMode GameMode` | 363 |  |
| `PlayerController? LocalPlayerController` | 364 |  |
| `Pawn? LocalPlayerPawn` | 365 |  |
| `IReadOnlyList<Actor> Actors` | 366 |  |
| `float TimeSeconds` | 367 |  |
| `GameplayWorld(GameMode? gameMode = null)` | 369 |  |
| `T RegisterActor<T>(T actor) where T : Actor` | 374 |  |
| `bool DestroyActor(Actor actor)` | 391 |  |
| `void Start()` | 399 |  |
| `void Tick(float deltaTime)` | 410 |  |
| `void Shutdown()` | 420 |  |
| `T? FindActor<T>() where T : Actor` | 432 |  |
| `IEnumerable<T> FindActors<T>() where T : Actor` | 438 |  |
| `void DispatchInput(PlayerInputCommand command)` | 443 |  |

### 源文件 `YamaEngine/Gameplay/GameplayFrameworkFull.cs`

该文件 2519 行；下列 30 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Gameplay.Full.GLifecyclePhase`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary>GActor 生命周期状态。</summary>

#### `YamaEngine.Gameplay.Full.GMatchState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary>匹配状态 — UE6 完整状态机。</summary>

#### `YamaEngine.Gameplay.Full.GMovementMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary>移动模式。</summary>

#### `YamaEngine.Gameplay.Full.GNetRole`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:84`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary>网络角色 — 用于判定 Replicated 行为。</summary>

#### `YamaEngine.Gameplay.Full.GDamageType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:97`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary>伤害类型枚举。</summary>

#### `YamaEngine.Gameplay.Full.GCollisionResponse`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:124`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary>碰撞响应类型。</summary>

#### `YamaEngine.Gameplay.Full.GCollisionChannel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:132`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary>碰撞通道。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `delegate void MatchStateChangedDelegate(GMatchState oldState, GMatchState newState)` | 150 | summary>MatchState 变化委托。</summary> |
| `delegate void DamageTakenDelegate(float damage, GDamageType type, GActor? instigator)` | 153 | summary>伤害事件委托。</summary> |
| `delegate void DeathDelegate(GActor? killer, GActor? victim)` | 156 | summary>死亡事件委托。</summary> |
| `delegate void PlayerJoinedDelegate(GPlayerController player)` | 159 | summary>玩家加入/离开委托。</summary> |
| `delegate void PlayerLeftDelegate(GPlayerController player)` | 160 |  |

#### `YamaEngine.Gameplay.Full.GRpcMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:163`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary>RPC 调用模式。</summary>

#### `YamaEngine.Gameplay.Full.GActorComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:183`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GActorComponent — 组件基类。 / 提供 Register/Unregister 生命周期、Tick 能力、Owner 引用与网络复制标记。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 186 | summary>组件唯一标识。</summary> |
| `string ComponentName` | 189 | summary>组件显示名称。</summary> |
| `GActor? Owner` | 192 | summary>所属 Actor。</summary> |
| `bool ComponentTickEnabled` | 195 | summary>是否允许 Tick。</summary> |
| `int TickPriority` | 198 | summary>Tick 优先级（数值越小越先执行）。</summary> |
| `bool IsRegistered` | 201 | summary>是否已注册到 Owner。</summary> |
| `bool HasBegunPlay` | 204 | summary>是否已 BeginPlay。</summary> |
| `bool IsReplicated` | 207 | summary>是否需要网络复制。</summary> |
| `GNetRole NetRole` | 210 | summary>网络角色（从 Owner 继承）。</summary> |
| `virtual void RegisterComponent()` | 215 | summary>注册此组件到 Owner。由 Owner.AddComponent 自动调用。</summary> |
| `virtual void UnregisterComponent()` | 223 | summary>从 Owner 注销此组件。由 Owner.RemoveComponent 自动调用。</summary> |
| `virtual void DestroyComponent()` | 231 | summary>销毁组件。</summary> |
| `virtual void OnRegister()` | 263 |  |
| `virtual void OnUnregister()` | 264 |  |
| `virtual void OnBeginPlay()` | 265 |  |
| `virtual void OnTick(float deltaTime)` | 266 |  |
| `virtual void OnEndPlay()` | 267 |  |

#### `YamaEngine.Gameplay.Full.GMovementComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:278`
- 继承/泛型尾缀：`: GActorComponent`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GMovementComponent — 移动组件。 / 封装移动逻辑：速度、加速度、最大速度、重力、移动模式切换。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GMovementMode MovementMode` | 281 | summary>当前移动模式。</summary> |
| `float MoveSpeed` | 284 | summary>移动速度（单位/秒）。</summary> |
| `float MaxMoveSpeed` | 287 | summary>最大移动速度。</summary> |
| `float Acceleration` | 290 | summary>加速度。</summary> |
| `float Deceleration` | 293 | summary>减速度。</summary> |
| `float GravityScale` | 296 | summary>重力强度 (0 = 无重力)。</summary> |
| `float JumpVelocity` | 299 | summary>跳跃速度。</summary> |
| `Vector3 Velocity` | 302 | summary>当前速度向量。</summary> |
| `Vector3 CurrentAcceleration` | 305 | summary>当前加速度向量。</summary> |
| `bool IsGrounded` | 308 | summary>是否在地面。</summary> |
| `bool IsJumping` | 311 | summary>是否正在跳跃。</summary> |
| `GMovementComponent()` | 315 |  |
| `void AddMovementInput(Vector3 worldDirection, float scale = 1f)` | 321 | summary>添加移动输入（世界方向）。</summary> |
| `bool Jump()` | 329 | summary>请求跳跃。</summary> |
| `override void OnTick(float deltaTime)` | 338 |  |

#### `YamaEngine.Gameplay.Full.GCollisionComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:393`
- 继承/泛型尾缀：`: GActorComponent`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GCollisionComponent — 碰撞组件。 / 支持球体/胶囊体/AABB 碰撞体、碰撞通道、碰撞响应设置。

#### `YamaEngine.Gameplay.Full.GCollisionShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:396`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary>碰撞体类型。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GCollisionShape Shape` | 404 | summary>碰撞体形状。</summary> |
| `float SphereRadius` | 407 | summary>球体半径（Sphere 用）。</summary> |
| `float CapsuleRadius` | 410 | summary>胶囊体半径。</summary> |
| `float CapsuleHalfHeight` | 413 | summary>胶囊体半高。</summary> |
| `Vector3 BoxExtent` | 416 | summary>盒子半尺寸。</summary> |
| `GCollisionChannel CollisionChannel` | 419 | summary>碰撞通道。</summary> |
| `GCollisionResponse PawnResponse` | 422 | summary>对 Pawn 的响应。</summary> |
| `GCollisionResponse WorldStaticResponse` | 425 | summary>对 WorldStatic 的响应。</summary> |
| `GCollisionResponse WorldDynamicResponse` | 428 | summary>对 WorldDynamic 的响应。</summary> |
| `event Action<GCollisionComponent, GCollisionComponent, Vector3, Vector3>? OnHit` | 431 | summary>碰撞发生事件。</summary> |
| `event Action<GCollisionComponent, GCollisionComponent>? OnOverlapBegin` | 434 | summary>重叠开始事件。</summary> |
| `event Action<GCollisionComponent, GCollisionComponent>? OnOverlapEnd` | 437 | summary>重叠结束事件。</summary> |
| `GCollisionComponent()` | 439 |  |
| `Vector3 GetWorldCenter()` | 445 | summary>获取碰撞体世界位置（使用 Owner 变换）。</summary> |
| `bool Intersects(GCollisionComponent other)` | 452 | summary>简化 AABB 碰撞检测。</summary> |

#### `YamaEngine.Gameplay.Full.GHealthComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:475`
- 继承/泛型尾缀：`: GActorComponent`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GHealthComponent — 生命值组件。 / 管理生命值、护甲、死亡判定，对接 DamageSystem。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxHealth` | 478 | summary>最大生命值。</summary> |
| `float CurrentHealth` | 481 | summary>当前生命值。</summary> |
| `float MaxArmor` | 484 | summary>最大护甲值。</summary> |
| `float CurrentArmor` | 487 | summary>当前护甲值。</summary> |
| `float ArmorAbsorptionRatio` | 490 | summary>护甲吸收比例 (0~1)。</summary> |
| `bool IsDead` | 493 | summary>是否已死亡。</summary> |
| `bool IsInvulnerable` | 496 | summary>是否无敌。</summary> |
| `event DamageTakenDelegate? OnDamageTaken` | 499 | summary>受伤事件。</summary> |
| `event DeathDelegate? OnDeath` | 502 | summary>死亡事件。</summary> |
| `event Action<float, float>? OnHealthChanged` | 505 | summary>生命值变化事件。</summary> |
| `GHealthComponent()` | 507 |  |
| `override void OnBeginPlay()` | 513 | summary>初始化生命值（BeginPlay 时调用）。</summary> |
| `float ApplyDamage(float rawDamage, GDamageType type, GActor? instigator)` | 520 | summary>应用伤害。返回实际造成的伤害量。</summary> |
| `void SetHealth(float health, float armor = -1f)` | 561 | summary>直接设置生命值（用于初始化或复活）。</summary> |
| `void Respawn()` | 570 | summary>复活（完全恢复）。</summary> |

#### `YamaEngine.Gameplay.Full.GActor`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:587`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：37
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GActor — 所有运行时游戏对象的基类。 / 提供层级管理（Attach/Detach）、生命周期（BeginPlay/EndPlay/Tick）、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 597 | summary>全局唯一标识。</summary> |
| `string ActorName` | 600 | summary>显示名称。</summary> |
| `HashSet<string> Tags` | 603 | summary>标签集合。</summary> |
| `bool HasTag(string tag)` | 606 | summary>是否拥有指定标签。</summary> |
| `void AddTag(string tag)` | 609 | summary>添加标签。</summary> |
| `bool RemoveTag(string tag)` | 612 | summary>移除标签。</summary> |
| `Vector3 Position` | 621 | summary>世界位置。</summary> |
| `Quaternion Rotation` | 628 | summary>世界旋转。</summary> |
| `Vector3 Scale` | 635 | summary>世界缩放。</summary> |
| `Matrix4x4 GetWorldMatrix()` | 642 | summary>获取世界矩阵。</summary> |
| `GLifecyclePhase LifecyclePhase` | 652 | summary>当前生命周期阶段。</summary> |
| `bool TickEnabled` | 655 | summary>是否允许 Tick。</summary> |
| `bool IsDestroyed` | 658 | summary>是否已销毁。</summary> |
| `GGameWorld? World` | 661 | summary>所属 World。</summary> |
| `GActor? Parent` | 666 | summary>父 Actor。</summary> |
| `IReadOnlyList<GActor> Children` | 669 | summary>子 Actor 列表。</summary> |
| `IReadOnlyList<GActorComponent> Components` | 674 | summary>所有组件。</summary> |
| `int ComponentCount` | 677 | summary>组件数量。</summary> |
| `GNetRole NetRole` | 682 | summary>网络角色。</summary> |
| `bool IsReplicated` | 685 | summary>是否需要网络复制。</summary> |
| `GNetRole RemoteRole` | 688 | summary>远程角色 (由网络系统设置)。</summary> |
| `GActor()` | 692 |  |
| `virtual void Initialize()` | 697 | summary>构造后初始化（设置属性后再调用）。</summary> |
| `T AddComponent<T>() where T : GActorComponent, new()` | 707 | summary>添加并注册一个组件。</summary> |
| `T AttachComponent<T>(T component) where T : GActorComponent` | 714 | summary>附加已有组件并注册。</summary> |
| `bool RemoveComponent(GActorComponent component)` | 732 | summary>移除并注销组件。</summary> |
| `T? GetComponent<T>() where T : GActorComponent` | 746 | summary>按类型查找组件。</summary> |
| `IEnumerable<T> GetComponents<T>() where T : GActorComponent` | 754 | summary>按类型查找所有组件。</summary> |
| `bool HasComponent<T>() where T : GActorComponent` | 761 | summary>是否拥有指定类型的组件。</summary> |
| `void AttachToActor(GActor? parentActor, string? socketName = null)` | 766 | summary>附加到目标 Actor。</summary> |
| `void DetachFromActor()` | 786 | summary>从父 Actor 脱离。</summary> |
| `void Destroy()` | 792 | summary>销毁此 Actor。</summary> |
| `virtual void OnInit()` | 858 | summary>初始化回调。</summary> |
| `virtual void OnBeginPlay()` | 861 | summary>BeginPlay 回调 — 游戏开始时调用一次。</summary> |
| `virtual void OnTick(float deltaTime)` | 864 | summary>每帧 Tick。</summary> |
| `virtual void OnEndPlay()` | 867 | summary>EndPlay 回调 — 游戏结束或销毁时调用。</summary> |
| `virtual void OnTransformChanged()` | 870 | summary>变换变化回调。</summary> |

#### `YamaEngine.Gameplay.Full.GPawn`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:881`
- 继承/泛型尾缀：`: GActor`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GPawn — 可被 GPlayerController 或 AIController 占据的实体。 / 内置移动组件和碰撞组件，支持 Possess/Unpossess。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GController? CurrentController` | 886 | summary>当前控制此 Pawn 的 Controller。</summary> |
| `GController? PreviousController` | 889 | summary>上一次控制此 Pawn 的 Controller。</summary> |
| `GMovementComponent MovementComponent` | 898 | summary>移动组件（首次访问时自动创建）。</summary> |
| `GCollisionComponent CollisionComponent` | 910 | summary>碰撞组件（首次访问时自动创建）。</summary> |
| `GHealthComponent HealthComponent` | 922 | summary>生命组件（首次访问时自动创建）。</summary> |
| `bool CanBePossessed` | 934 | summary>是否可被控制。</summary> |
| `Vector3 PendingMovementInput` | 939 | summary>等待处理的移动输入。</summary> |
| `void AddMovementInput(Vector3 worldDirection, float scale = 1f)` | 942 | summary>添加移动输入。</summary> |
| `Vector3 ConsumeMovementInput()` | 951 | summary>清空并返回待处理输入。</summary> |
| `virtual bool Jump()` | 959 | summary>请求跳跃。</summary> |
| `GPawn()` | 966 |  |
| `virtual void PossessedBy(GController controller)` | 972 | summary>被 Controller 占据时调用。</summary> |
| `virtual void Unpossessed()` | 980 | summary>被 Controller 释放时调用。</summary> |
| `virtual void OnPossessed(GController controller)` | 989 |  |
| `virtual void OnUnpossessed(GController? controller)` | 990 |  |
| `override void OnTick(float deltaTime)` | 992 |  |

#### `YamaEngine.Gameplay.Full.GController`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:1016`
- 继承/泛型尾缀：`: GActor`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GController — 控制器基类。 / 决定 Pawn 接受什么输入或 AI 决策。是"灵魂"，Pawn 是"躯体"。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GPawn? PossessedPawn` | 1019 | summary>当前占据的 Pawn。</summary> |
| `GPlayerState? PlayerState` | 1022 | summary>关联的 PlayerState。</summary> |
| `virtual void Possess(GPawn pawn)` | 1025 | summary>占据目标 Pawn。</summary> |
| `virtual void UnPossess()` | 1043 | summary>释放当前占据的 Pawn。</summary> |
| `virtual void OnPawnDeath(GPawn pawn)` | 1053 | summary>Pawn 死亡时调用。</summary> |
| `virtual void OnPossess(GPawn pawn)` | 1061 |  |
| `virtual void OnUnPossess(GPawn pawn)` | 1062 |  |

#### `YamaEngine.Gameplay.Full.GInputBinding`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:1072`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / 输入绑定描述。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ActionName` | 1074 |  |
| `Action<float> Action` | 1075 |  |
| `bool IsAxis` | 1076 |  |
| `GInputBinding(string actionName, Action<float> action, bool isAxis = false)` | 1078 |  |

#### `YamaEngine.Gameplay.Full.GRpcCall`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:1089`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / RPC 调用描述。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FunctionName` | 1091 |  |
| `GRpcMode Mode` | 1092 |  |
| `bool Reliable` | 1093 |  |
| `GRpcCall(string functionName, GRpcMode mode, bool reliable = true)` | 1095 |  |

#### `YamaEngine.Gameplay.Full.GPlayerController`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:1107`
- 继承/泛型尾缀：`: GController`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GPlayerController — 玩家控制器。 / 负责输入处理、RPC 调用、相机管理、PlayerState 同步。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool InputBlocked` | 1114 | summary>是否屏蔽输入。</summary> |
| `IReadOnlyDictionary<string, GInputBinding> InputBindings` | 1117 | summary>所有输入绑定。</summary> |
| `int NetConnectionId` | 1126 | summary>网络连接 ID (0 = 本地)。</summary> |
| `bool IsLocalPlayer` | 1129 | summary>是否为本地玩家。</summary> |
| `int Ping` | 1132 | summary>网络延迟 (ms)。</summary> |
| `float CameraFOV` | 1137 | summary>相机 FOV。</summary> |
| `Vector3 CameraOffset` | 1140 | summary>相机位置偏移。</summary> |
| `GPlayerController()` | 1142 |  |
| `void BindAction(string actionName, Action<float> action)` | 1150 | summary>绑定一个动作输入（按下/释放）。</summary> |
| `void BindAxis(string axisName, Action<float> action)` | 1157 | summary>绑定一个轴输入（持续值）。</summary> |
| `void UnbindInput(string actionName)` | 1164 | summary>解除绑定。</summary> |
| `void ProcessInputEvent(string actionName, float value)` | 1170 | summary>处理输入事件。</summary> |
| `void HandleMovementInput(Vector3 direction, float scale = 1f)` | 1180 | summary>处理移动输入（转发到 Pawn）。</summary> |
| `void HandleActionInput(string actionName)` | 1187 | summary>处理动作输入（如跳跃、开火）。</summary> |
| `void RegisterRpcHandler(string functionName, Action<object?> handler)` | 1196 | summary>注册 RPC 处理器。</summary> |
| `void CallRpc(GRpcCall rpc, params object?[] args)` | 1204 | summary>调用 RPC。</summary> |
| `override void OnPossess(GPawn pawn)` | 1245 |  |

#### `YamaEngine.Gameplay.Full.GPlayerState`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:1263`
- 继承/泛型尾缀：`: GActor`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GPlayerState — 玩家状态。 / 记录玩家的分数、队伍、击杀/死亡、Ping 等数据。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PlayerName` | 1268 | summary>玩家显示名称。</summary> |
| `int PlayerId` | 1271 | summary>玩家 ID。</summary> |
| `int TeamId` | 1274 | summary>队伍编号 (-1 = 无队伍)。</summary> |
| `int Score` | 1279 | summary>当前分数。</summary> |
| `int Kills` | 1282 | summary>击杀数。</summary> |
| `int Deaths` | 1285 | summary>死亡数。</summary> |
| `int Assists` | 1288 | summary>助攻数。</summary> |
| `float KDA` | 1291 | summary>KDA 比率。</summary> |
| `int Ping` | 1296 | summary>网络延迟 (ms)。</summary> |
| `bool IsReady` | 1299 | summary>是否已准备。</summary> |
| `GPawn? Pawn` | 1304 | summary>关联的 Pawn。</summary> |
| `GPlayerController? PlayerController` | 1307 | summary>关联的 PlayerController。</summary> |
| `event Action<int, int>? OnScoreChanged` | 1312 | summary>分数变化事件。</summary> |
| `event Action? OnKill` | 1315 | summary>击杀事件。</summary> |
| `event Action? OnDeath` | 1318 | summary>死亡事件。</summary> |
| `GPlayerState()` | 1322 |  |
| `void AddScore(int amount)` | 1329 | summary>增加分数。</summary> |
| `void SetScore(int newScore)` | 1337 | summary>设置分数。</summary> |
| `void RecordKill()` | 1345 | summary>记录击杀。</summary> |
| `void RecordDeath()` | 1352 | summary>记录死亡。</summary> |
| `void RecordAssist()` | 1359 | summary>记录助攻。</summary> |
| `void ResetStats()` | 1365 | summary>重置统计数据。</summary> |

#### `YamaEngine.Gameplay.Full.GGameState`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:1383`
- 继承/泛型尾缀：`: GActor`
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GGameState — 游戏全局状态。 / 同步 MatchState、分数、比赛时间、玩家列表到所有客户端。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GMatchState MatchState` | 1390 | summary>当前匹配状态。</summary> |
| `event MatchStateChangedDelegate? OnMatchStateChanged` | 1403 | summary>匹配状态变化事件。</summary> |
| `float MatchTime` | 1408 | summary>比赛已经过时间（秒）。</summary> |
| `float MaxMatchTime` | 1411 | summary>比赛最大时间（秒，0 = 无限）。</summary> |
| `float RemainingTime` | 1414 | summary>剩余时间（秒，仅在 MaxMatchTime > 0 时有效）。</summary> |
| `Dictionary<int, int> TeamScores` | 1421 | summary>团队分数 (TeamId -> Score)。</summary> |
| `int TotalScore` | 1424 | summary>全局分数。</summary> |
| `readonly List<GPlayerState> Players = new()` | 1429 | summary>所有 PlayerState。</summary> |
| `int PlayerCount` | 1432 | summary>玩家数量。</summary> |
| `int MaxPlayers` | 1435 | summary>最大玩家数。</summary> |
| `bool ReplicatedState` | 1440 | summary>是否需要复制。</summary> |
| `event PlayerJoinedDelegate? OnPlayerJoined` | 1445 | summary>玩家加入事件。</summary> |
| `event PlayerLeftDelegate? OnPlayerLeft` | 1448 | summary>玩家离开事件。</summary> |
| `event Action<string>? OnMatchEnded` | 1451 | summary>比赛结束事件。</summary> |
| `GGameState()` | 1455 |  |
| `void SetReady()` | 1464 | summary>进入 Ready 阶段 (WaitingToStart)。</summary> |
| `void SetInProgress()` | 1471 | summary>进入 Active 阶段 (InProgress)。</summary> |
| `void SetPaused()` | 1477 | summary>暂停比赛。</summary> |
| `void SetResumed()` | 1484 | summary>恢复比赛。</summary> |
| `void SetEnded(string reason = "")` | 1491 | summary>结束比赛。</summary> |
| `void SetAborted()` | 1498 | summary>中止比赛。</summary> |
| `void AddPlayer(GPlayerState playerState)` | 1506 | summary>添加玩家。</summary> |
| `void RemovePlayer(GPlayerState playerState)` | 1515 | summary>移除玩家。</summary> |
| `GPlayerState? FindPlayerById(int playerId)` | 1525 | summary>按 ID 查找玩家。</summary> |
| `void SetTeamScore(int teamId, int score)` | 1535 | summary>设置团队分数。</summary> |
| `void AddTeamScore(int teamId, int amount)` | 1541 | summary>增加团队分数。</summary> |
| `void AddTotalScore(int amount)` | 1549 | summary>增加全局分数。</summary> |
| `override void OnTick(float deltaTime)` | 1562 |  |

#### `YamaEngine.Gameplay.Full.GDamageEvent`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:1585`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GDamageEvent — 伤害事件数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float BaseDamage` | 1588 | summary>原始伤害量。</summary> |
| `float ActualDamage` | 1591 | summary>实际造成的伤害量。</summary> |
| `GDamageType DamageType` | 1594 | summary>伤害类型。</summary> |
| `GActor? Instigator` | 1597 | summary>造成伤害的 Actor。</summary> |
| `GController? InstigatorController` | 1600 | summary>造成伤害的 Controller。</summary> |
| `Vector3 HitLocation` | 1603 | summary>命中点（世界坐标）。</summary> |
| `Vector3 HitNormal` | 1606 | summary>命中法线。</summary> |
| `Vector3 DamageDirection` | 1609 | summary>伤害方向。</summary> |
| `bool IsCritical` | 1612 | summary>是否暴击。</summary> |
| `float CriticalMultiplier` | 1615 | summary>暴击倍率。</summary> |
| `float Timestamp` | 1618 | summary>时间戳。</summary> |
| `GDamageEvent()` | 1620 |  |
| `static GDamageEvent Create(` | 1626 | summary>创建一个标准伤害事件。</summary> |

#### `YamaEngine.Gameplay.Full.GDamageModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:1648`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GDamageModifier — 伤害修改器（用于护甲、buff/debuff 等）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ModifierName` | 1651 | summary>修改器名称。</summary> |
| `float DamageMultiplier` | 1654 | summary>伤害乘数 (1.0 = 不变, 0.5 = 减半, 2.0 = 加倍)。</summary> |
| `float FlatReduction` | 1657 | summary>固定减伤值。</summary> |
| `int Priority` | 1660 | summary>优先级（数值越小越先执行）。</summary> |
| `GDamageType? ApplicableDamageType` | 1663 | summary>生效的伤害类型 (null = 所有类型)。</summary> |
| `bool IsActive` | 1666 | summary>是否启用。</summary> |
| `float Apply(float damage, GDamageType type)` | 1669 | summary>应用修改器到伤害值。</summary> |

#### `YamaEngine.Gameplay.Full.GArmorComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:1683`
- 继承/泛型尾缀：`: GActorComponent`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GArmorComponent — 护甲组件。 / 提供物理护甲和特殊抗性，支持不同伤害类型的不同抗性。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float BaseArmor` | 1686 | summary>基础护甲值（减少固定伤害）。</summary> |
| `float CurrentArmor` | 1689 | summary>当前护甲值。</summary> |
| `float ArmorDurability` | 1692 | summary>护甲耐久度（护甲损坏后不再生效）。</summary> |
| `float CurrentDurability` | 1695 | summary>当前耐久度。</summary> |
| `Dictionary<GDamageType, float> TypeResistances` | 1698 | summary>伤害类型抗性 (DamageType -> 抗性比例 0~1)。</summary> |
| `event Action? OnArmorBroken` | 1701 | summary>护甲破损事件。</summary> |
| `event Action? OnArmorRepaired` | 1704 | summary>护甲修复事件。</summary> |
| `GArmorComponent()` | 1706 |  |
| `override void OnBeginPlay()` | 1718 |  |
| `float CalculateReducedDamage(float damage, GDamageType type)` | 1725 | summary>计算护甲减免后的伤害。</summary> |
| `void RepairArmor(float amount)` | 1748 | summary>修复护甲。</summary> |
| `void ResetArmor()` | 1757 | summary>重置护甲。</summary> |

#### `YamaEngine.Gameplay.Full.DamageSystem`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:1768`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / DamageSystem — 静态伤害处理工具类。 / 提供伤害计算、应用、传播的核心逻辑。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float ApplyDamage(GActor target, GDamageEvent damageEvent)` | 1772 | summary>应用伤害到目标 Actor。</summary> |
| `static float ApplyDamage(` | 1809 | summary>创建并应用一个标准伤害事件。</summary> |
| `static float Heal(GActor target, float amount, GActor? instigator = null)` | 1820 | summary>治疗目标。</summary> |
| `static List<(GActor target, float damage)> ApplyRadialDamage(` | 1828 | summary>创建一个爆炸伤害事件，应用到范围内所有目标。</summary> |

#### `YamaEngine.Gameplay.Full.GLoginResult`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:1867`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary>玩家登录结果。</summary>

#### `YamaEngine.Gameplay.Full.GGameMode`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:1881`
- 继承/泛型尾缀：`: GActor`
- 公开/受保护成员：38
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GGameMode — 游戏规则管理核心。 / 定义默认 Pawn/PlayerController/GameState/PlayerState 类型引用，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Func<GPawn> DefaultPawnFactory` | 1886 | summary>默认 Pawn 类型工厂。</summary> |
| `Func<GPlayerController> PlayerControllerFactory` | 1890 | summary>默认 PlayerController 类型工厂。</summary> |
| `Func<GGameState> GameStateFactory` | 1894 | summary>默认 GameState 类型工厂。</summary> |
| `Func<GPlayerState> PlayerStateFactory` | 1898 | summary>默认 PlayerState 类型工厂。</summary> |
| `GGameState? GameState` | 1904 | summary>当前 GameState 实例。</summary> |
| `readonly List<GPlayerController> PlayerControllers = new()` | 1907 | summary>所有已注册的 PlayerController。</summary> |
| `readonly List<GPlayerState> PlayerStates = new()` | 1910 | summary>所有已注册的 PlayerState。</summary> |
| `int MaxPlayers` | 1915 | summary>最大玩家数。</summary> |
| `int MinPlayersToStart` | 1918 | summary>最小开始人数。</summary> |
| `float CountdownTime` | 1921 | summary>比赛开始前倒计时（秒）。</summary> |
| `float MatchTimeLimit` | 1924 | summary>比赛最大时间（秒，0 = 无限）。</summary> |
| `bool AllowSpectators` | 1927 | summary>是否允许观察者。</summary> |
| `int ScoreToWin` | 1932 | summary>胜利分数（达到此分数自动结束比赛）。</summary> |
| `int Score` | 1935 | summary>当前全局分数。</summary> |
| `string EndReason` | 1938 | summary>比赛结束原因。</summary> |
| `bool HasMatchEnded` | 1941 | summary>是否比赛已结束。</summary> |
| `event Action<string, GLoginResult>? OnPlayerLogin` | 1946 | summary>玩家登录事件。</summary> |
| `event Action<GPlayerController>? OnPlayerJoined` | 1949 | summary>玩家加入事件。</summary> |
| `event Action<GPlayerController>? OnPlayerLeft` | 1952 | summary>玩家离开事件。</summary> |
| `event Action? OnMatchStarted` | 1955 | summary>比赛开始事件。</summary> |
| `event Action<string>? OnMatchEnded` | 1958 | summary>比赛结束事件。</summary> |
| `event Action<int, int>? OnScoreChanged` | 1961 | summary>分数变化事件。</summary> |
| `GGameMode()` | 1965 |  |
| `override void Initialize()` | 1971 | summary>初始化 GameMode（创建 GameState 等实例）。</summary> |
| `virtual GLoginResult PreLogin(string playerName, int playerId)` | 1980 | summary>预登录检查。</summary> |
| `virtual GPlayerController? Login(string playerName, int playerId)` | 1994 | summary>正式登录。</summary> |
| `virtual GPlayerState CreatePlayerState(string playerName, int playerId)` | 2010 | summary>创建 PlayerState。</summary> |
| `virtual void PostLogin(GPlayerController playerController)` | 2020 | summary>玩家加入后处理。</summary> |
| `virtual void Logout(GPlayerController playerController)` | 2039 | summary>玩家离开处理。</summary> |
| `virtual void StartCountdown()` | 2060 | summary>开始倒计时。</summary> |
| `virtual void StartMatch()` | 2066 | summary>开始比赛。</summary> |
| `virtual void EndMatch(string reason = "")` | 2085 | summary>结束比赛。</summary> |
| `virtual void RestartMatch()` | 2096 | summary>重启比赛。</summary> |
| `virtual GPawn SpawnDefaultPawnFor(GPlayerController playerController)` | 2119 | summary>为 PlayerController 生成默认 Pawn。</summary> |
| `virtual void AddScore(int amount, GPlayerController? scorer = null)` | 2140 | summary>增加分数。</summary> |
| `virtual void RecordKill(GPlayerController killer, GPlayerController victim)` | 2159 | summary>记录击杀。</summary> |
| `virtual int? CheckWinCondition()` | 2169 | summary>检查胜利条件（子类覆写）。</summary> |
| `override void OnTick(float deltaTime)` | 2189 |  |

#### `YamaEngine.Gameplay.Full.GGameWorld`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:2217`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GGameWorld — 游戏世界容器。 / 管理所有 GActor 的生命周期、Tick 顺序、GameMode 集成。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GGameMode GameMode` | 2225 | summary>GameMode 实例。</summary> |
| `GPlayerController? LocalPlayerController` | 2228 | summary>本地玩家控制器。</summary> |
| `GPawn? LocalPlayerPawn` | 2231 | summary>本地玩家 Pawn。</summary> |
| `IReadOnlyList<GActor> Actors` | 2234 | summary>所有 Actor。</summary> |
| `int ActorCount` | 2237 | summary>Actor 数量。</summary> |
| `float TimeSeconds` | 2240 | summary>世界运行时间（秒）。</summary> |
| `bool IsStarted` | 2243 | summary>世界是否已启动。</summary> |
| `GGameState? GameState` | 2246 | summary>GameState 快捷访问。</summary> |
| `GGameWorld(GGameMode? gameMode = null)` | 2250 |  |
| `T RegisterActor<T>(T actor) where T : GActor` | 2259 | summary>注册 Actor 到世界。</summary> |
| `bool UnregisterActor(GActor actor)` | 2276 | summary>从世界移除并销毁 Actor。</summary> |
| `T? FindActor<T>() where T : GActor` | 2285 | summary>按类型查找 Actor。</summary> |
| `GActor? FindActorByName(string name)` | 2293 | summary>按名称查找 Actor。</summary> |
| `IEnumerable<GActor> FindActorsByTag(string tag)` | 2301 | summary>按标签查找 Actor。</summary> |
| `IEnumerable<T> FindActors<T>() where T : GActor` | 2308 | summary>按类型查找所有 Actor。</summary> |
| `T SpawnActor<T>(Vector3 position, T? template = null) where T : GActor, new()` | 2315 | summary>在世界中生成 Actor。</summary> |
| `void DestroyActor(GActor actor)` | 2333 | summary>销毁 Actor。</summary> |
| `GPlayerController? LoginPlayer(string playerName, int playerId = 0)` | 2342 | summary>登录新玩家。</summary> |
| `void DispatchMovementInput(Vector3 direction, float scale = 1f)` | 2360 | summary>分发移动输入。</summary> |
| `void DispatchActionInput(string actionName, float value = 1f)` | 2366 | summary>分发动作输入。</summary> |
| `void Start()` | 2374 | summary>启动世界。</summary> |
| `void Tick(float deltaTime)` | 2406 | summary>每帧更新。</summary> |
| `void Shutdown()` | 2422 | summary>关闭世界。</summary> |

#### `YamaEngine.Gameplay.Full.GameplayBridge`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:2480`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / GameplayBridge — 桥接适配器。 / 可将 GGameWorld 中的 Full 框架实体桥接到现有 Gameplay.Actor/World。

#### `YamaEngine.Gameplay.Full.GPawnBridgeComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayFrameworkFull.cs:2485`
- 继承/泛型尾缀：`: GActorComponent`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay.Full`
- 源码注释摘要：summary> / 创建一个将 GPawn 的位置/旋转同步到目标 Action 的桥接组件。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Action<Vector3, Quaternion>? OnTransformSync` | 2488 | summary>外部同步回调。</summary> |
| `GPawnBridgeComponent()` | 2490 |  |
| `override void OnTick(float deltaTime)` | 2495 |  |
| `static GPawnBridgeComponent CreatePawnBridge(` | 2503 | summary>将 GPawn 的变换同步到外部系统。</summary> |
| `static GGameWorld CreateBridgedWorld()` | 2514 | summary>从现有 GameplayWorld 创建桥接的 GGameWorld。</summary> |

### 源文件 `YamaEngine/Gameplay/GameplayTagSystem.cs`

该文件 1796 行；下列 18 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Text`

#### `YamaEngine.Gameplay.GameplayTagNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签节点 树形结构的一个节点 / 标签是层级式的 比如 State.Stunned.Hard

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 25 |  |
| `string FullPath` | 28 |  |
| `string FullName` | 31 |  |
| `string CompleteName` | 34 |  |
| `GameplayTagNode? Parent` | 37 |  |
| `Dictionary<string, GameplayTagNode> Children` | 43 |  |
| `int Depth` | 46 |  |
| `int HashCode` | 49 |  |
| `bool IsLeaf` | 52 |  |
| `Dictionary<string, string> Metadata` | 55 |  |
| `GameplayTagNode(string name, string fullPath, GameplayTagNode? parent)` | 57 |  |
| `GameplayTagNode? FindChild(string childName)` | 90 | summary> |
| `List<GameplayTagNode> GetAllDescendants()` | 99 | summary> |
| `List<GameplayTagNode> GetAllAncestors()` | 118 | summary> |
| `bool IsAncestorOf(GameplayTagNode other)` | 133 | summary> |
| `bool IsDescendantOf(GameplayTagNode other)` | 148 | summary> |
| `override string ToString()` | 153 |  |
| `override int GetHashCode()` | 158 |  |
| `override bool Equals(object? obj)` | 163 |  |

#### `YamaEngine.Gameplay.GameplayTag`

- 类别：`public struct`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:181`
- 继承/泛型尾缀：`: IEquatable<GameplayTag>`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签 —— 树中节点的轻量引用。 / 一个标签包含完整路径和可选节点引用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string FullPath` | 184 | summary>完整标签路径, 例如 "State.Stunned"。</summary> |
| `readonly GameplayTagNode? Node` | 187 | summary>对应的树节点 (可为空)。</summary> |
| `static readonly GameplayTag None = default` | 190 | summary>空标签。</summary> |
| `GameplayTag(string fullPath)` | 192 |  |
| `GameplayTag(string fullPath, GameplayTagNode? node)` | 198 |  |
| `string Name` | 205 | summary>简短名 (最后一段)。</summary> |
| `bool IsValid` | 216 | summary>是否有有效值。</summary> |
| `bool HasValue` | 218 | summary>是否持有值 (兼容 Nullable 语义)。</summary> |
| `object? Value` | 220 | summary>标签的值 (即完整路径)。</summary> |
| `static GameplayTag Parse(string tagPath)` | 223 | summary>从路径字符串解析标签。</summary> |
| `bool Matches(GameplayTag other)` | 230 | summary>是否匹配给定标签 (自身或其祖先)。</summary> |
| `bool Equals(GameplayTag other)` | 239 |  |
| `override bool Equals(object? o)` | 241 |  |
| `override int GetHashCode()` | 242 |  |
| `override string ToString()` | 243 |  |
| `static bool operator ==(GameplayTag a, GameplayTag b)` | 244 |  |
| `static bool operator !=(GameplayTag a, GameplayTag b)` | 245 |  |

#### `YamaEngine.Gameplay.GameplayTagContainer`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:251`
- 继承/泛型尾缀：`: IEnumerable<GameplayTag>`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签容器 —— 持有一组 GameplayTag, 支持 HasTag / HasMatchingTag / HasAll / HasAny / 枚举。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 256 | summary>标签数量。</summary> |
| `bool IsEmpty` | 258 | summary>是否为空。</summary> |
| `void Add(GameplayTag tag)` | 260 |  |
| `void Add(string tagName)` | 261 |  |
| `void AddTag(string tagName)` | 262 |  |
| `void AddRange(params string[] names)` | 263 |  |
| `void AddTags(GameplayTagContainer other)` | 264 |  |
| `bool Remove(GameplayTag tag)` | 266 |  |
| `bool Remove(string tagName)` | 267 |  |
| `bool RemoveTag(string tagName)` | 268 |  |
| `void RemoveTags(GameplayTagContainer other)` | 269 |  |
| `bool Contains(string tagName)` | 271 |  |
| `bool HasTag(string tagName)` | 272 |  |
| `bool HasTag(GameplayTag tag)` | 273 |  |
| `bool HasTagExact(string tagName)` | 274 |  |
| `bool HasMatchingTag(GameplayTag tag)` | 276 |  |
| `bool HasMatchingTag(string tagName)` | 281 |  |
| `bool HasAll(GameplayTagContainer? all)` | 283 |  |
| `bool HasAny(GameplayTagContainer? any)` | 289 |  |
| `bool HasAllTags(GameplayTagContainer? all)` | 295 |  |
| `bool HasAnyTag(GameplayTagContainer? any)` | 296 |  |
| `bool HasAllTags(IEnumerable<string> names)` | 297 |  |
| `bool HasAnyTag(IEnumerable<string> names)` | 303 |  |
| `GameplayTagContainer Clone()` | 311 | summary>浅拷贝。</summary> |
| `void Clear()` | 318 |  |
| `IEnumerator<GameplayTag> GetEnumerator()` | 320 |  |

#### `YamaEngine.Gameplay.GameplayTagTree`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:332`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签树 管理所有标签的层级结构 / 所有标签必须先注册到树里 才能使用

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 344 |  |
| `GameplayTag Register(string tagPath)` | 359 | summary> |
| `int RegisterRange(IEnumerable<string> tagPaths)` | 417 | summary> |
| `GameplayTag Find(string tagPath)` | 432 | summary> |
| `GameplayTagNode? FindNode(string tagPath)` | 451 | summary> |
| `List<GameplayTagNode> GetRoots()` | 467 | summary> |
| `List<string> GetAllTagPaths()` | 478 | summary> |
| `List<GameplayTag> GetDescendantTags(string tagPath)` | 489 | summary> |
| `List<GameplayTag> GetAncestorTags(string tagPath)` | 506 | summary> |
| `bool Matches(string tagA, string tagB)` | 523 | summary> |
| `void Clear()` | 546 | summary> |
| `string ExportTree()` | 558 | summary> |

#### `YamaEngine.Gameplay.GameplayTagContainerFull`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:592`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签容器 这个是完整的实现 替代GAS V2里的占位 / 管理一组标签 提供快速查询

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<GameplayTagContainerFull, GameplayTag>? TagAdded` | 607 |  |
| `event Action<GameplayTagContainerFull, GameplayTag>? TagRemoved` | 608 |  |
| `GameplayTagContainerFull(GameplayTagTree tree)` | 610 |  |
| `int Count` | 618 | summary> |
| `bool AddTag(string tagPath)` | 632 | summary> |
| `int AddTags(IEnumerable<string> tagPaths)` | 659 | summary> |
| `bool AddTag(GameplayTag tag)` | 674 | summary> |
| `bool RemoveTag(string tagPath)` | 697 | summary> |
| `int RemoveTags(IEnumerable<string> tagPaths)` | 725 | summary> |
| `bool RemoveTag(GameplayTag tag)` | 740 | summary> |
| `bool HasTag(string tagPath)` | 749 | summary> |
| `bool HasTag(GameplayTag tag)` | 761 | summary> |
| `bool HasAnyTag(IEnumerable<string> tagPaths)` | 771 | summary> |
| `bool HasAllTags(IEnumerable<string> tagPaths)` | 802 | summary> |
| `bool HasNoneOfTags(IEnumerable<string> tagPaths)` | 845 | summary> |
| `List<GameplayTag> GetAllTags()` | 853 | summary> |
| `List<string> GetAllTagPaths()` | 864 | summary> |
| `List<GameplayTag> GetAllTagsIncludingAncestors()` | 875 | summary> |
| `List<GameplayTag> GetMatchingTags(string tagPath)` | 906 | summary> |
| `void Clear()` | 930 | summary> |
| `int GetRefCount(string tagPath)` | 949 | summary> |
| `void ForceRemoveTag(string tagPath)` | 961 | summary> |
| `override string ToString()` | 985 | summary> |

#### `YamaEngine.Gameplay.GameplayTagQuery`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:1002`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签查询过滤器 描述一组标签的匹配规则 / 用于能力激活条件 效果应用条件等

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> AllOfTags` | 1005 |  |
| `List<string> AnyOfTags` | 1008 |  |
| `List<string> NoneOfTags` | 1011 |  |
| `bool Matches(GameplayTagContainerFull container)` | 1016 | summary> |
| `static GameplayTagQuery Create(` | 1038 | summary> |
| `override string ToString()` | 1050 |  |

#### `YamaEngine.Gameplay.GameplayTagQueryBuilder`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:1068`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签查询构建器 流式API / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameplayTagQueryBuilder AllOf(params string[] tags)` | 1072 |  |
| `GameplayTagQueryBuilder AnyOf(params string[] tags)` | 1078 |  |
| `GameplayTagQueryBuilder NoneOf(params string[] tags)` | 1084 |  |
| `GameplayTagQuery Build()` | 1090 |  |

#### `YamaEngine.Gameplay.TagRelationType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:1103`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签关系类型 / /summary>

#### `YamaEngine.Gameplay.GameplayTagRelation`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:1116`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签关系 两个标签之间的额外关系 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TagRelationType RelationType` | 1118 |  |
| `string TagA` | 1119 |  |
| `string TagB` | 1120 |  |

#### `YamaEngine.Gameplay.GameplayTagRelationManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:1126`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签关系管理器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void AddRelation(TagRelationType type, string tagA, string tagB)` | 1134 | summary> |
| `void SetMutuallyExclusive(string tagA, string tagB)` | 1152 | summary> |
| `bool CanAddTag(GameplayTagContainerFull container, string tagPath)` | 1161 | summary> |
| `List<string> GetImpliedTags(string tagPath)` | 1193 | summary> |
| `void Clear()` | 1214 | summary> |

#### `YamaEngine.Gameplay.GameplayTagCatalog`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:1231`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：54
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签目录 预定义常用标签 / 方便快速引用 避免拼写错误

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string State = "State"` | 1234 |  |
| `const string State_Stunned = "State.Stunned"` | 1235 |  |
| `const string State_Silenced = "State.Silenced"` | 1236 |  |
| `const string State_Rooted = "State.Rooted"` | 1237 |  |
| `const string State_Slowed = "State.Slowed"` | 1238 |  |
| `const string State_Hasted = "State.Hasted"` | 1239 |  |
| `const string State_Poisoned = "State.Poisoned"` | 1240 |  |
| `const string State_Burning = "State.Burning"` | 1241 |  |
| `const string State_Frozen = "State.Frozen"` | 1242 |  |
| `const string State_Shielded = "State.Shielded"` | 1243 |  |
| `const string State_Stealthed = "State.Stealthed"` | 1244 |  |
| `const string State_Dead = "State.Dead"` | 1245 |  |
| `const string State_Stunned_Hard = "State.Stunned.Hard"` | 1246 |  |
| `const string State_Immune = "State.Immune"` | 1247 |  |
| `const string State_Immune_Stun = "State.Immune.Stun"` | 1248 |  |
| `const string State_Immune_Poison = "State.Immune.Poison"` | 1249 |  |
| `const string State_Invulnerable = "State.Invulnerable"` | 1250 |  |
| `const string Character = "Character"` | 1253 |  |
| `const string Character_Hero = "Character.Hero"` | 1254 |  |
| `const string Character_Enemy = "Character.Enemy"` | 1255 |  |
| `const string Character_NPC = "Character.NPC"` | 1256 |  |
| `const string Character_Hero_Warrior = "Character.Hero.Warrior"` | 1257 |  |
| `const string Character_Hero_Mage = "Character.Hero.Mage"` | 1258 |  |
| `const string Character_Hero_Rogue = "Character.Hero.Rogue"` | 1259 |  |
| `const string Character_Enemy_Boss = "Character.Enemy.Boss"` | 1260 |  |
| `const string Character_Enemy_Minion = "Character.Enemy.Minion"` | 1261 |  |
| `const string Damage = "Damage"` | 1264 |  |
| `const string Damage_Physical = "Damage.Physical"` | 1265 |  |
| `const string Damage_Magical = "Damage.Magical"` | 1266 |  |
| `const string Damage_True = "Damage.True"` | 1267 |  |
| `const string Damage_Fire = "Damage.Fire"` | 1268 |  |
| `const string Damage_Ice = "Damage.Ice"` | 1269 |  |
| `const string Damage_Lightning = "Damage.Lightning"` | 1270 |  |
| `const string Damage_Poison = "Damage.Poison"` | 1271 |  |
| `const string Ability = "Ability"` | 1274 |  |
| `const string Ability_Attack = "Ability.Attack"` | 1275 |  |
| `const string Ability_Spell = "Ability.Spell"` | 1276 |  |
| `const string Ability_Heal = "Ability.Heal"` | 1277 |  |
| `const string Ability_Buff = "Ability.Buff"` | 1278 |  |
| `const string Ability_Debuff = "Ability.Debuff"` | 1279 |  |
| `const string Ability_Movement = "Ability.Movement"` | 1280 |  |
| `const string Ability_Ultimate = "Ability.Ultimate"` | 1281 |  |
| `const string Item = "Item"` | 1284 |  |
| `const string Item_Weapon = "Item.Weapon"` | 1285 |  |
| `const string Item_Armor = "Item.Armor"` | 1286 |  |
| `const string Item_Consumable = "Item.Consumable"` | 1287 |  |
| `const string Item_Material = "Item.Material"` | 1288 |  |
| `const string Item_Quest = "Item.Quest"` | 1289 |  |
| `const string Team = "Team"` | 1292 |  |
| `const string Team_Player = "Team.Player"` | 1293 |  |
| `const string Team_Enemy = "Team.Enemy"` | 1294 |  |
| `const string Team_Neutral = "Team.Neutral"` | 1295 |  |
| `static readonly string[] AllTags = new[]` | 1298 |  |
| `static void RegisterAll(GameplayTagTree tree)` | 1318 | summary> |

#### `YamaEngine.Gameplay.GameplayTagSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:1333`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签系统管理器 全局入口 / 管理标签树和关系

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayTagSystem Instance` | 1339 |  |
| `GameplayTagTree Tree` | 1355 |  |
| `GameplayTagRelationManager Relations` | 1358 |  |
| `GameplayTagContainerFull CreateContainer()` | 1369 | summary> |
| `void DestroyContainer(GameplayTagContainerFull container)` | 1384 | summary> |
| `List<GameplayTagContainerFull> GetAllContainers()` | 1399 | summary> |
| `GameplayTag RegisterTag(string tagPath)` | 1410 | summary> |
| `int RegisterTags(IEnumerable<string> tagPaths)` | 1418 | summary> |
| `GameplayTag FindTag(string tagPath)` | 1426 | summary> |
| `void SetMutuallyExclusive(string tagA, string tagB)` | 1434 | summary> |
| `void Initialize()` | 1442 | summary> |
| `void Shutdown()` | 1456 | summary> |
| `string DumpTree()` | 1474 | summary> |

#### `YamaEngine.Gameplay.TagChangedEventArgs`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:1487`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签变化事件参数 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameplayTagContainerFull Container` | 1489 |  |
| `GameplayTag Tag` | 1490 |  |
| `bool WasAdded` | 1491 |  |
| `TagChangedEventArgs(GameplayTagContainerFull container, GameplayTag tag, bool wasAdded)` | 1493 |  |

#### `YamaEngine.Gameplay.TagEventBus`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:1504`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签事件总线 全局标签事件分发 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Subscribe(string tagPath, EventHandler<TagChangedEventArgs> handler)` | 1512 | summary> |
| `void Unsubscribe(string tagPath, EventHandler<TagChangedEventArgs> handler)` | 1530 | summary> |
| `void Publish(TagChangedEventArgs args)` | 1548 | summary> |
| `void Clear()` | 1577 | summary> |

#### `YamaEngine.Gameplay.DynamicTagGenerator`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:1594`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 动态标签生成器 运行时动态生成标签 / 比如根据物品ID生成 Item.Weapon.12345

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DynamicTagGenerator(GameplayTagTree tree)` | 1599 |  |
| `GameplayTag GenerateItemTag(string category, int itemId)` | 1607 | summary> |
| `GameplayTag GenerateAbilityTag(string category, int abilityId)` | 1615 | summary> |
| `GameplayTag GenerateCharacterTag(string type, int characterId)` | 1623 | summary> |
| `GameplayTag GenerateCustomTag(params string[] parts)` | 1631 | summary> |

#### `YamaEngine.Gameplay.TagStatistics`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:1647`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签统计信息 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalTags` | 1649 |  |
| `int TotalContainers` | 1650 |  |
| `Dictionary<string, int> TagUsageCount` | 1651 |  |
| `List<string> MostUsedTags` | 1652 |  |

#### `YamaEngine.Gameplay.TagAnalyzer`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:1658`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签分析器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TagAnalyzer(GameplayTagSystem system)` | 1662 |  |
| `TagStatistics CollectStatistics()` | 1670 | summary> |
| `string ExportReport()` | 1701 | summary> |

#### `YamaEngine.Gameplay.TagSystemBootstrap`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayTagSystem.cs:1732`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 标签系统启动器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayTagSystem Initialize()` | 1734 |  |
| `static string RunSmokeTest()` | 1741 |  |

### 源文件 `YamaEngine/Gameplay/GameplayTargetingSystem.cs`

该文件 1591 行；下列 14 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.Gameplay.TargetingType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayTargetingSystem.cs:19`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 目标选择类型 怎么选目标 / /summary>

#### `YamaEngine.Gameplay.TargetFilterType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayTargetingSystem.cs:52`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 目标筛选方式 / /summary>

#### `YamaEngine.Gameplay.TargetSortType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/GameplayTargetingSystem.cs:71`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 目标排序方式 / /summary>

#### `YamaEngine.Gameplay.ITargetable`

- 类别：`public interface`
- 声明位置：`YamaEngine/Gameplay/GameplayTargetingSystem.cs:97`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 可被选为目标的对象接口 / 任何想被技能影响的对象都要实现这个接口

#### `YamaEngine.Gameplay.TargetInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTargetingSystem.cs:130`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 目标信息 选择结果 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ITargetable Target` | 132 |  |
| `float Distance` | 133 |  |
| `float Angle` | 134 |  |
| `Vector3 HitLocation` | 135 |  |
| `Vector3 HitNormal` | 136 |  |
| `TargetInfo(ITargetable target)` | 138 |  |

#### `YamaEngine.Gameplay.TargetingResult`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTargetingSystem.cs:147`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 目标选择结果 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ITargetable? Source` | 150 |  |
| `List<TargetInfo> Targets` | 153 |  |
| `Vector3 Origin` | 156 |  |
| `Vector3 Direction` | 159 |  |
| `TargetingType TargetingType` | 162 |  |
| `bool Success` | 165 |  |
| `int Count` | 168 |  |
| `void AddTarget(ITargetable target, Vector3 origin)` | 173 | summary> |
| `List<GameplayAbilityComponent> GetTargetComponents()` | 186 | summary> |
| `void Clear()` | 200 | summary> |

#### `YamaEngine.Gameplay.TargetingConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTargetingSystem.cs:213`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 目标选择配置 描述一次选择的所有参数 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 216 |  |
| `TargetingType Type` | 219 |  |
| `TargetFilterType FilterType` | 222 |  |
| `TargetSortType SortType` | 225 |  |
| `float Range` | 228 |  |
| `float Radius` | 231 |  |
| `float Height` | 234 |  |
| `float Width` | 237 |  |
| `float Angle` | 240 |  |
| `int MaxTargets` | 243 |  |
| `float MinDistance` | 246 |  |
| `float MaxDistance` | 249 |  |
| `bool IncludeSelf` | 252 |  |
| `bool RequireLineOfSight` | 255 |  |
| `float LineOfSightOffset` | 258 |  |
| `List<string> RequiredTags` | 261 |  |
| `List<string> ExcludedTags` | 264 |  |
| `List<string> PreferredTags` | 267 |  |
| `Dictionary<string, float> MinAttributeValues` | 270 |  |
| `Dictionary<string, float> MaxAttributeValues` | 273 |  |
| `Func<ITargetable, bool>? CustomFilter` | 276 |  |
| `Comparison<ITargetable>? CustomSort` | 279 |  |
| `Vector3 Offset` | 282 |  |
| `bool UseCursorLocation` | 285 |  |
| `override string ToString()` | 287 |  |

#### `YamaEngine.Gameplay.TargetingConfigRepository`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTargetingSystem.cs:296`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 目标选择配置仓库 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Register(TargetingConfig config)` | 301 |  |
| `TargetingConfig? Get(string name)` | 311 |  |
| `List<TargetingConfig> GetAll()` | 321 |  |
| `void Clear()` | 329 |  |
| `int Count` | 337 |  |

#### `YamaEngine.Gameplay.GameplayTargetSelector`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTargetingSystem.cs:350`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 目标选择器 执行目标选择逻辑 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void RegisterTarget(ITargetable target)` | 366 | summary> |
| `void UnregisterTarget(ITargetable target)` | 386 | summary> |
| `void UpdateTargetPosition(ITargetable target)` | 403 | summary> |
| `void SetSpatialHash(TargetSpatialHash hash)` | 415 | summary> |
| `TargetingResult SelectTargets(TargetingConfig config, ITargetable? source, Vector3? cursorLocation = null)` | 435 | summary> |
| `int CandidateCount` | 912 | summary> |
| `void ClearAllCandidates()` | 926 | summary> |

#### `YamaEngine.Gameplay.TargetSpatialHash`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTargetingSystem.cs:948`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 目标空间哈希 加速范围查询 / 实际项目里可以对接World模块的SpatialHashSystem

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TargetSpatialHash(float cellSize = 10f)` | 961 |  |
| `void Add(ITargetable target)` | 969 | summary> |
| `void Remove(ITargetable target)` | 990 | summary> |
| `void Update(ITargetable target)` | 1012 | summary> |
| `List<ITargetable> Query(Vector3 center, float radius)` | 1047 | summary> |
| `void Clear()` | 1086 | summary> |
| `int CellCount` | 1098 | summary> |
| `int TargetCount` | 1112 | summary> |

#### `YamaEngine.Gameplay.GameplayTargetingSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTargetingSystem.cs:1131`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 目标选择系统管理器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayTargetingSystem Instance` | 1137 |  |
| `GameplayTargetSelector Selector` | 1153 |  |
| `TargetingConfigRepository Configs` | 1156 |  |
| `TargetSpatialHash SpatialHash` | 1159 |  |
| `TargetingResult SelectTargets(string configName, ITargetable? source, Vector3? cursorLocation = null)` | 1169 | summary> |
| `TargetingResult SelectTargets(TargetingConfig config, ITargetable? source, Vector3? cursorLocation = null)` | 1183 | summary> |
| `void RegisterTarget(ITargetable target)` | 1191 | summary> |
| `void UnregisterTarget(ITargetable target)` | 1199 | summary> |
| `void UpdateTargetPosition(ITargetable target)` | 1207 | summary> |
| `bool RegisterConfig(TargetingConfig config)` | 1215 | summary> |
| `void Shutdown()` | 1223 | summary> |

#### `YamaEngine.Gameplay.TargetingPresetFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayTargetingSystem.cs:1238`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 目标选择预设工厂 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static TargetingConfig CreateSelf()` | 1243 | summary> |
| `static TargetingConfig CreateSingleEnemy(float range = 10f)` | 1256 | summary> |
| `static TargetingConfig CreateCircleEnemies(float radius = 5f)` | 1272 | summary> |
| `static TargetingConfig CreateSphereAll(float radius = 5f)` | 1288 | summary> |
| `static TargetingConfig CreateBoxEnemies(float range = 8f, float width = 3f)` | 1302 | summary> |
| `static TargetingConfig CreateConeEnemies(float range = 6f, float angle = 90f)` | 1317 | summary> |
| `static TargetingConfig CreateAllAllies(float range = 20f)` | 1332 | summary> |
| `static TargetingConfig CreateAllEnemies(float range = 20f)` | 1347 | summary> |
| `static TargetingConfig CreateRandomEnemy(float range = 10f, int count = 1)` | 1361 | summary> |
| `static TargetingConfig CreateMultipleEnemies(float range = 10f, int maxTargets = 3)` | 1377 | summary> |
| `static TargetingConfig CreateLowestHealthAlly(float range = 15f)` | 1393 | summary> |
| `static TargetingConfig CreateCapsuleForward(float range = 8f, float radius = 2f)` | 1417 | summary> |
| `static TargetingConfig CreateLinePiercing(float range = 15f, float width = 1f)` | 1432 | summary> |
| `static List<TargetingConfig> GetAllPresets()` | 1447 | summary> |
| `static void RegisterAll(GameplayTargetingSystem system)` | 1470 | summary> |

#### `YamaEngine.Gameplay.TestTarget`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/GameplayTargetingSystem.cs:1486`
- 继承/泛型尾缀：`: ITargetable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 测试用目标实现 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long TargetId` | 1488 |  |
| `Vector3 Position` | 1489 |  |
| `Vector3 Forward` | 1490 |  |
| `float Radius` | 1491 |  |
| `bool IsAlive` | 1492 |  |
| `int TeamId` | 1493 |  |
| `GameplayAbilityComponent? AbilityComponent` | 1494 |  |
| `GameplayTagContainerFull? Tags` | 1495 |  |
| `float Height` | 1496 |  |
| `TestTarget()` | 1500 |  |
| `TestTarget(Vector3 position, int teamId) : this()` | 1505 |  |

#### `YamaEngine.Gameplay.TargetingSystemBootstrap`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/GameplayTargetingSystem.cs:1519`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 目标选择系统启动器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GameplayTargetingSystem Initialize()` | 1521 |  |
| `static string RunSmokeTest()` | 1528 |  |

### 源文件 `YamaEngine/Gameplay/InventorySystem.cs`

该文件 2071 行；下列 17 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Text`

#### `YamaEngine.Gameplay.ItemType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:19`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 物品类型分类 / /summary>

#### `YamaEngine.Gameplay.ItemRarity`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:50`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 物品稀有度 / /summary>

#### `YamaEngine.Gameplay.EquipSlot`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:69`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 装备槽位 / /summary>

#### `YamaEngine.Gameplay.ItemOperationResult`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:110`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 物品操作结果 / /summary>

#### `YamaEngine.Gameplay.ItemSpec`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:145`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 物品规格 静态定义 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ItemId` | 148 |  |
| `string Name` | 151 |  |
| `string Description` | 154 |  |
| `ItemType Type` | 157 |  |
| `ItemRarity Rarity` | 160 |  |
| `int MaxStack` | 163 |  |
| `bool IsStackable` | 166 |  |
| `bool IsDroppable` | 169 |  |
| `bool IsSellable` | 172 |  |
| `bool IsTradable` | 175 |  |
| `bool IsUnique` | 178 |  |
| `bool IsUniqueEquipped` | 181 |  |
| `int SellPrice` | 184 |  |
| `int BuyPrice` | 187 |  |
| `float Weight` | 190 |  |
| `int RequiredLevel` | 193 |  |
| `List<string> RequiredClasses` | 196 |  |
| `EquipSlot EquipSlot` | 199 |  |
| `Dictionary<string, float> AttributeBonuses` | 202 |  |
| `List<int> UseEffectIds` | 205 |  |
| `float UseCooldown` | 208 |  |
| `string IconPath` | 211 |  |
| `string ModelPath` | 214 |  |
| `List<string> Tags` | 217 |  |
| `int MaxDurability` | 220 |  |
| `bool BindOnPickup` | 223 |  |
| `bool BindOnEquip` | 226 |  |
| `int SetId` | 229 |  |
| `Dictionary<string, string> Metadata` | 232 |  |
| `override string ToString()` | 234 |  |

#### `YamaEngine.Gameplay.ItemSpecRepository`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:243`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 物品规格仓库 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Register(ItemSpec spec)` | 249 |  |
| `ItemSpec? GetById(int itemId)` | 262 |  |
| `ItemSpec? GetByName(string name)` | 271 |  |
| `List<ItemSpec> GetByType(ItemType type)` | 282 |  |
| `List<ItemSpec> GetByRarity(ItemRarity rarity)` | 290 |  |
| `List<ItemSpec> GetAll()` | 298 |  |
| `void Clear()` | 306 |  |
| `int Count` | 315 |  |

#### `YamaEngine.Gameplay.ItemInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:328`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 物品实例 背包里的一个物品 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long InstanceId` | 331 |  |
| `ItemSpec Spec` | 334 |  |
| `string Name` | 337 |  |
| `int StackCount` | 340 |  |
| `int Durability` | 343 |  |
| `bool IsBound` | 346 |  |
| `long BoundPlayerId` | 349 |  |
| `bool IsLocked` | 352 |  |
| `DateTime CreatedTime` | 355 |  |
| `Dictionary<string, float> InstanceAttributeBonuses` | 358 |  |
| `List<int> EnchantIds` | 361 |  |
| `List<int?> GemSlots` | 364 |  |
| `Dictionary<string, object?> CustomData` | 367 |  |
| `ItemInstance(ItemSpec spec)` | 372 |  |
| `bool CanStackMore(int count)` | 383 | summary> |
| `int AvailableStackSpace` | 392 | summary> |
| `bool NeedsRepair` | 404 | summary> |
| `bool IsBroken` | 409 | summary> |
| `Dictionary<string, float> GetAllAttributeBonuses()` | 414 | summary> |
| `void Bind(long playerId)` | 436 | summary> |
| `void ReduceDurability(int amount)` | 445 | summary> |
| `void Repair(int amount = -1)` | 454 | summary> |
| `override string ToString()` | 460 |  |

#### `YamaEngine.Gameplay.InventorySlot`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:473`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 背包槽位 存放物品的位置 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index` | 476 |  |
| `ItemInstance? Item` | 479 |  |
| `ItemType? FilterType` | 482 |  |
| `bool IsLocked` | 485 |  |
| `InventorySlot(int index)` | 487 |  |
| `bool IsEmpty` | 495 | summary> |
| `bool CanAccept(ItemInstance item)` | 500 | summary> |
| `void SetItem(ItemInstance? item)` | 514 | summary> |
| `ItemInstance? Clear()` | 522 | summary> |

#### `YamaEngine.Gameplay.Inventory`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:537`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：33
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 背包 管理一组物品 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long InventoryId` | 540 |  |
| `string Name` | 543 |  |
| `int SlotCount` | 549 |  |
| `int UsedSlotCount` | 552 |  |
| `int FreeSlotCount` | 561 |  |
| `long OwnerPlayerId` | 564 |  |
| `event Action<Inventory, int, ItemInstance?>? SlotChanged` | 570 |  |
| `event Action<Inventory, ItemInstance, int>? ItemAdded` | 571 |  |
| `event Action<Inventory, ItemInstance, int>? ItemRemoved` | 572 |  |
| `Inventory(int slotCount)` | 580 | summary> |
| `InventorySlot? GetSlot(int index)` | 593 | summary> |
| `List<InventorySlot> GetAllSlots()` | 605 | summary> |
| `ItemOperationResult AddItem(ItemInstance item, out int addedCount)` | 616 | summary> |
| `ItemOperationResult AddItem(ItemInstance item)` | 717 | summary> |
| `ItemOperationResult AddItem(ItemSpec spec, int count)` | 725 | summary> |
| `ItemOperationResult RemoveItem(int slotIndex, int count = -1)` | 750 | summary> |
| `ItemOperationResult RemoveItem(int itemId, int count, out int removedCount)` | 786 | summary> |
| `ItemOperationResult MoveItem(int fromSlot, int toSlot)` | 827 | summary> |
| `ItemOperationResult SwapSlots(int slotA, int slotB)` | 894 | summary> |
| `ItemOperationResult SplitStack(int fromSlot, int toSlot, int count)` | 902 | summary> |
| `ItemOperationResult UseItem(int slotIndex, GameplayAbilityComponent? user)` | 946 | summary> |
| `bool HasItem(int itemId)` | 996 | summary> |
| `int GetItemCount(int itemId)` | 1007 | summary> |
| `List<ItemInstance> GetAllItems()` | 1020 | summary> |
| `List<ItemInstance> GetItemsByType(ItemType type)` | 1034 | summary> |
| `List<int> FindSlotsWithItem(int itemId)` | 1048 | summary> |
| `List<int> FindEmptySlots()` | 1062 | summary> |
| `void Expand(int additionalSlots)` | 1076 | summary> |
| `void Sort()` | 1093 | summary> |
| `void Clear()` | 1125 | summary> |
| `long GetTotalValue()` | 1145 | summary> |
| `float GetTotalWeight()` | 1158 | summary> |
| `override string ToString()` | 1171 | summary> |

#### `YamaEngine.Gameplay.EquipmentManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:1184`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 装备管理器 管理装备槽 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GameplayAbilityComponent? OwnerComponent` | 1193 |  |
| `event Action<EquipmentManager, EquipSlot, ItemInstance?>? EquipmentChanged` | 1199 |  |
| `EquipmentManager(Inventory inventory)` | 1201 |  |
| `ItemOperationResult Equip(ItemInstance item, EquipSlot? specificSlot = null)` | 1218 | summary> |
| `ItemOperationResult Unequip(EquipSlot slot)` | 1292 | summary> |
| `ItemInstance? GetEquipment(EquipSlot slot)` | 1325 | summary> |
| `Dictionary<EquipSlot, ItemInstance> GetAllEquipment()` | 1336 | summary> |
| `void RefreshAllBonuses()` | 1378 | summary> |
| `int GetSetCount(int setId)` | 1396 | summary> |
| `void ReduceAllDurability(int amount)` | 1410 | summary> |
| `void RepairAll()` | 1427 | summary> |
| `void UnequipAll()` | 1441 | summary> |

#### `YamaEngine.Gameplay.InventorySystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:1461`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 背包系统管理器 全局入口 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static InventorySystem Instance` | 1467 |  |
| `ItemSpecRepository ItemSpecs` | 1483 |  |
| `Inventory CreateInventory(int slotCount, long ownerPlayerId = 0)` | 1494 | summary> |
| `void DestroyInventory(Inventory inventory)` | 1512 | summary> |
| `Inventory? GetInventory(long inventoryId)` | 1525 | summary> |
| `List<Inventory> GetAllInventories()` | 1537 | summary> |
| `bool RegisterItemSpec(ItemSpec spec)` | 1548 | summary> |
| `void Shutdown()` | 1556 | summary> |

#### `YamaEngine.Gameplay.ItemFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:1577`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 物品工厂 创建常用物品 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ItemSpec CreateHealthPotion(int itemId)` | 1582 | summary> |
| `static ItemSpec CreateManaPotion(int itemId)` | 1605 | summary> |
| `static ItemSpec CreateIronSword(int itemId)` | 1625 | summary> |
| `static ItemSpec CreateLegendarySword(int itemId)` | 1652 | summary> |
| `static ItemSpec CreateLeatherArmor(int itemId)` | 1682 | summary> |
| `static ItemSpec CreateIronOre(int itemId)` | 1710 | summary> |
| `static ItemSpec CreateQuestItem(int itemId, string name)` | 1728 | summary> |
| `static ItemSpec CreateGold(int itemId)` | 1747 | summary> |
| `static List<ItemSpec> GetAllPresets()` | 1764 | summary> |
| `static void RegisterAll(InventorySystem system)` | 1782 | summary> |

#### `YamaEngine.Gameplay.ItemUIData`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:1798`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 物品UI数据 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ItemId` | 1800 |  |
| `long InstanceId` | 1801 |  |
| `string Name` | 1802 |  |
| `string Description` | 1803 |  |
| `ItemType Type` | 1804 |  |
| `ItemRarity Rarity` | 1805 |  |
| `int StackCount` | 1806 |  |
| `string IconPath` | 1807 |  |
| `bool IsBound` | 1808 |  |
| `bool IsEquipped` | 1809 |  |
| `EquipSlot? EquipSlot` | 1810 |  |
| `int Durability` | 1811 |  |
| `int MaxDurability` | 1812 |  |
| `Dictionary<string, float> AttributeBonuses` | 1813 |  |
| `int RequiredLevel` | 1814 |  |
| `int SellPrice` | 1815 |  |

#### `YamaEngine.Gameplay.InventoryUIData`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:1821`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 背包UI数据 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long InventoryId` | 1823 |  |
| `string Name` | 1824 |  |
| `int SlotCount` | 1825 |  |
| `int UsedSlotCount` | 1826 |  |
| `List<ItemUIData?> Slots` | 1827 |  |
| `float TotalWeight` | 1828 |  |
| `long TotalValue` | 1829 |  |

#### `YamaEngine.Gameplay.InventoryUIDataCollector`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:1835`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 物品UI数据收集器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static InventoryUIData Collect(Inventory inventory)` | 1837 |  |

#### `YamaEngine.Gameplay.ItemTrade`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:1889`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 物品交易 在两个背包之间 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Inventory FromInventory` | 1891 |  |
| `Inventory ToInventory` | 1892 |  |
| `ItemTrade(Inventory from, Inventory to)` | 1894 |  |
| `ItemOperationResult Trade(int fromSlot, int count = -1)` | 1903 | summary> |
| `ItemOperationResult Buy(int itemId, int count, int price, long buyerPlayerId)` | 1935 | summary> |
| `ItemOperationResult Sell(int fromSlot, int count, long sellerPlayerId)` | 1958 | summary> |

#### `YamaEngine.Gameplay.InventorySystemBootstrap`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/InventorySystem.cs:1992`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 背包系统启动器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static InventorySystem Initialize()` | 1994 |  |
| `static string RunSmokeTest()` | 2001 |  |

### 源文件 `YamaEngine/Gameplay/NPCDialogSystem.cs`

该文件 1298 行；下列 24 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Text`, `System.Text.Json`, `System.Text.Json.Serialization`

#### `YamaEngine.Gameplay.DialogNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话节点。包含说话者、多行文本、分支选项、显示条件、选择后果等信息。 / 是对话图中的基本单元。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ID` | 37 | summary>节点唯一 ID。</summary> |
| `string SpeakerName` | 40 | summary>说话者名称 (NPC 或玩家名称)。</summary> |
| `string SpeakerPortrait` | 43 | summary>说话者头像纹理路径 (可为本地化键)。</summary> |
| `string[] Lines` | 46 | summary>多行对话文本 (按顺序逐行显示)。</summary> |
| `DialogChoice[] Choices` | 49 | summary>分支选项 (玩家可做的选择)。无选项时自动跳转到 NextNodeID。</summary> |
| `IDialogCondition[] Conditions` | 52 | summary>显示此节点的条件 (不满足则跳过此节点)。</summary> |
| `IDialogConsequence[] Consequences` | 55 | summary>进入此节点时执行的后果 (无条件触发)。</summary> |
| `string NextNodeID` | 61 | summary> |
| `string Script` | 67 | summary> |
| `bool CanRevisit` | 70 | summary>节点是否可重复访问 (false = 只能访问一次)。</summary> |
| `int Priority` | 73 | summary>节点优先级 (同层节点选择时, 优先级高的先评估)。</summary> |
| `Dictionary<string, object> UserData` | 76 | summary>附加自定义数据。</summary> |

#### `YamaEngine.Gameplay.DialogChoice`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话分支选项。玩家可选择后跳转到指定节点。 / 可设置显示条件和禁用状态。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Text` | 90 | summary>选项显示文本 (玩家看到的内容)。</summary> |
| `string TargetNodeID` | 93 | summary>选择后跳转的目标节点 ID。</summary> |
| `IDialogCondition[] Conditions` | 96 | summary>显示此选项所需的条件 (不满足则隐藏)。</summary> |
| `IDialogConsequence[] Consequences` | 99 | summary>选择此选项后执行的后果。</summary> |
| `bool IsDisabled` | 102 | summary>是否禁用。</summary> |
| `string DisabledReason` | 105 | summary>禁用原因 (IsDisabled 为 true 时向玩家显示)。</summary> |
| `string Script` | 108 | summary>C# 脚本片段。</summary> |

#### `YamaEngine.Gameplay.IDialogCondition`

- 类别：`public interface`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:118`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话条件接口。实现此接口以创建自定义的对话显示条件。 / /summary>

#### `YamaEngine.Gameplay.IDialogContext`

- 类别：`public interface`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:140`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话运行时上下文接口。提供对游戏状态的访问, 用于条件评估和后果执行。 / /summary>

#### `YamaEngine.Gameplay.DialogCondition_HasItem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:181`
- 继承/泛型尾缀：`: IDialogCondition`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>检查玩家是否拥有某物品。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ConditionType` | 183 |  |
| `string ItemID` | 186 | summary>物品 ID。</summary> |
| `int RequiredCount` | 189 | summary>所需数量 (默认 1)。</summary> |
| `bool Evaluate(IDialogContext context)` | 191 |  |
| `Dictionary<string, object> Serialize()` | 196 |  |
| `void Deserialize(Dictionary<string, object> data)` | 205 |  |

#### `YamaEngine.Gameplay.DialogCondition_QuestState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:213`
- 继承/泛型尾缀：`: IDialogCondition`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>检查任务状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ConditionType` | 215 |  |
| `string QuestID` | 218 | summary>任务 ID。</summary> |
| `QuestState ExpectedState` | 221 | summary>期望的任务状态。</summary> |
| `bool Evaluate(IDialogContext context)` | 223 |  |
| `Dictionary<string, object> Serialize()` | 228 |  |
| `void Deserialize(Dictionary<string, object> data)` | 237 |  |

#### `YamaEngine.Gameplay.DialogCondition_Flag`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:246`
- 继承/泛型尾缀：`: IDialogCondition`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>检查全局 Flag。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ConditionType` | 248 |  |
| `string FlagName` | 251 | summary>Flag 名称。</summary> |
| `bool ExpectedValue` | 254 | summary>期望值 (默认 true)。</summary> |
| `bool Evaluate(IDialogContext context)` | 256 |  |
| `Dictionary<string, object> Serialize()` | 261 |  |
| `void Deserialize(Dictionary<string, object> data)` | 270 |  |

#### `YamaEngine.Gameplay.DialogCondition_StatCheck`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:278`
- 继承/泛型尾缀：`: IDialogCondition`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>属性值检查 (如力量 >= 10)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ConditionType` | 280 |  |
| `string StatName` | 283 | summary>属性名称。</summary> |
| `string Operator` | 286 | summary>比较运算符。</summary> |
| `float TargetValue` | 289 | summary>比较值。</summary> |
| `bool Evaluate(IDialogContext context)` | 291 |  |
| `Dictionary<string, object> Serialize()` | 306 |  |
| `void Deserialize(Dictionary<string, object> data)` | 316 |  |

#### `YamaEngine.Gameplay.DialogCondition_Composite`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:325`
- 继承/泛型尾缀：`: IDialogCondition`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>AND/OR/NOT 组合条件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ConditionType` | 327 |  |
| `CompositeLogicOperator LogicOp` | 330 | summary>逻辑运算符。</summary> |
| `IDialogCondition[] SubConditions` | 333 | summary>子条件列表。</summary> |
| `bool Evaluate(IDialogContext context)` | 335 |  |
| `Dictionary<string, object> Serialize()` | 348 |  |
| `void Deserialize(Dictionary<string, object> data)` | 363 |  |

#### `YamaEngine.Gameplay.CompositeLogicOperator`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:389`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>组合逻辑运算符。</summary>

#### `YamaEngine.Gameplay.ConditionFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:399`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>条件工厂: 根据类型字符串创建条件实例。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Register(string type, Func<IDialogCondition> creator)` | 411 | summary>注册自定义条件类型。</summary> |
| `static IDialogCondition Create(string type)` | 417 | summary>根据类型创建条件实例。</summary> |

#### `YamaEngine.Gameplay.IDialogConsequence`

- 类别：`public interface`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:432`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话后果接口。实现此接口以创建自定义的对话选择后果。 / /summary>

#### `YamaEngine.Gameplay.DialogConsequence_GiveItem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:453`
- 继承/泛型尾缀：`: IDialogConsequence`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>给予物品。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ConsequenceType` | 455 |  |
| `string ItemID` | 458 | summary>物品 ID。</summary> |
| `int Count` | 461 | summary>数量。</summary> |
| `void Execute(IDialogContext context)` | 463 |  |
| `Dictionary<string, object> Serialize()` | 469 |  |
| `void Deserialize(Dictionary<string, object> data)` | 474 |  |

#### `YamaEngine.Gameplay.DialogConsequence_RemoveItem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:482`
- 继承/泛型尾缀：`: IDialogConsequence`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>移除物品。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ConsequenceType` | 484 |  |
| `string ItemID` | 486 |  |
| `int Count` | 487 |  |
| `void Execute(IDialogContext context)` | 489 |  |
| `Dictionary<string, object> Serialize()` | 494 |  |
| `void Deserialize(Dictionary<string, object> data)` | 499 |  |

#### `YamaEngine.Gameplay.DialogConsequence_SetFlag`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:507`
- 继承/泛型尾缀：`: IDialogConsequence`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>设置全局 Flag。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ConsequenceType` | 509 |  |
| `string FlagName` | 511 |  |
| `bool Value` | 512 |  |
| `void Execute(IDialogContext context)` | 514 |  |
| `Dictionary<string, object> Serialize()` | 519 |  |
| `void Deserialize(Dictionary<string, object> data)` | 524 |  |

#### `YamaEngine.Gameplay.DialogConsequence_ModifyStat`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:532`
- 继承/泛型尾缀：`: IDialogConsequence`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>修改属性值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ConsequenceType` | 534 |  |
| `string StatName` | 536 |  |
| `float Delta` | 537 |  |
| `void Execute(IDialogContext context)` | 539 |  |
| `Dictionary<string, object> Serialize()` | 544 |  |
| `void Deserialize(Dictionary<string, object> data)` | 549 |  |

#### `YamaEngine.Gameplay.DialogConsequence_StartQuest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:557`
- 继承/泛型尾缀：`: IDialogConsequence`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>开始任务。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ConsequenceType` | 559 |  |
| `string QuestID` | 561 |  |
| `void Execute(IDialogContext context)` | 563 |  |
| `Dictionary<string, object> Serialize()` | 568 |  |
| `void Deserialize(Dictionary<string, object> data)` | 573 |  |

#### `YamaEngine.Gameplay.DialogConsequence_CompleteQuest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:580`
- 继承/泛型尾缀：`: IDialogConsequence`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>完成任务。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ConsequenceType` | 582 |  |
| `string QuestID` | 584 |  |
| `void Execute(IDialogContext context)` | 586 |  |
| `Dictionary<string, object> Serialize()` | 591 |  |
| `void Deserialize(Dictionary<string, object> data)` | 596 |  |

#### `YamaEngine.Gameplay.DialogConsequence_Script`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:603`
- 继承/泛型尾缀：`: IDialogConsequence`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>执行 C# 脚本片段。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ConsequenceType` | 605 |  |
| `string ScriptCode` | 607 |  |
| `void Execute(IDialogContext context)` | 609 |  |
| `Dictionary<string, object> Serialize()` | 614 |  |
| `void Deserialize(Dictionary<string, object> data)` | 619 |  |

#### `YamaEngine.Gameplay.ConsequenceFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:626`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>后果工厂。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Register(string type, Func<IDialogConsequence> creator)` | 639 |  |
| `static IDialogConsequence Create(string type)` | 644 |  |

#### `YamaEngine.Gameplay.DialogGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:660`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话图。由节点和边 (通过 NextNodeID 和 Choices.TargetNodeID) 构成的有向图。 / 包含验证、序列化/反序列化功能。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, DialogNode> Nodes` | 663 | summary>节点字典 (Key = NodeID)。</summary> |
| `string StartNodeID` | 666 | summary>起始节点 ID。</summary> |
| `string GraphID` | 669 | summary>对话图 ID (用于数据库索引)。</summary> |
| `string DisplayName` | 672 | summary>对话图显示名称。</summary> |
| `string NPCID` | 675 | summary>关联的 NPC ID。</summary> |
| `int Version` | 678 | summary>对话图版本 (用于热更新)。</summary> |
| `Dictionary<string, object> Meta` | 681 | summary>附加元数据。</summary> |
| `DialogGraphValidationResult Validate()` | 688 | summary> |
| `string Serialize()` | 811 | summary>序列化为 JSON 字符串。</summary> |
| `static DialogGraph? Deserialize(string json)` | 817 | summary>从 JSON 字符串反序列化。</summary> |
| `static DialogGraph? LoadFromFile(string filePath)` | 832 | summary>从 JSON 文件加载对话图。</summary> |
| `bool SaveToFile(string filePath)` | 840 | summary>保存到 JSON 文件。</summary> |

#### `YamaEngine.Gameplay.DialogGraphValidationResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:859`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>对话图验证结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> Errors` | 861 |  |
| `List<string> Warnings` | 862 |  |
| `bool IsValid` | 864 |  |
| `void AddError(string error)` | 866 |  |
| `void AddWarning(string warning)` | 867 |  |
| `override string ToString()` | 869 |  |

#### `YamaEngine.Gameplay.DialogGraphSerializerContext`

- 类别：`public partial class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:885`
- 继承/泛型尾缀：`: JsonSerializerContext`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`

#### `YamaEngine.Gameplay.DialogEngine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/NPCDialogSystem.cs:895`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 对话运行时引擎。驱动对话图的执行: / 节点推进、条件评估、后果执行、事件通知、暂停/恢复/中断。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IDialogContext? Context` | 909 | summary>对话运行时上下文 (由外部注入)。</summary> |
| `DialogNode? CurrentNode` | 913 | summary>当前节点。</summary> |
| `IReadOnlyList<DialogChoice> CurrentChoices` | 916 | summary>当前可用的选择列表 (已过滤条件和禁用状态)。</summary> |
| `int CurrentLineIndex` | 919 | summary>当前文本行索引。</summary> |
| `string[] CurrentLines` | 922 | summary>当前对话文本行 (所有行)。</summary> |
| `bool IsRunning` | 925 | summary>对话是否正在运行。</summary> |
| `bool IsPaused` | 928 | summary>对话是否暂停。</summary> |
| `DialogGraph? CurrentGraph` | 931 | summary>当前对话图。</summary> |
| `event Action<DialogGraph>? OnDialogStart` | 935 | summary>对话开始事件。</summary> |
| `event Action<DialogNode>? OnNodeEnter` | 938 | summary>进入节点事件。</summary> |
| `event Action<string, string, string>? OnShowLine; // (speakerName, line, portrait)` | 941 | summary>显示文本行事件。</summary> |
| `event Action<DialogChoice[]>? OnChoicesReady` | 944 | summary>选项列表就绪事件。</summary> |
| `event Action<DialogChoice, int>? OnChoiceMade` | 947 | summary>选择已做出事件。</summary> |
| `event Action? OnDialogEnd` | 950 | summary>对话结束事件。</summary> |
| `bool Start(DialogGraph graph, IDialogContext? context = null, string? startNodeId = null)` | 962 | summary> |
| `bool AdvanceText()` | 999 | summary> |
| `bool Advance(int choiceIndex)` | 1022 | summary> |
| `bool Continue()` | 1070 | summary> |
| `void Pause()` | 1085 | summary>暂停对话。</summary> |
| `void Resume()` | 1092 | summary>恢复对话。</summary> |
| `void Interrupt()` | 1105 | summary>中断对话 (不执行后续后果)。</summary> |
| `void Dispose()` | 1281 |  |

### 源文件 `YamaEngine/Gameplay/QuestSystem.cs`

该文件 1671 行；下列 21 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Text`

#### `YamaEngine.Gameplay.QuestType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:19`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务类型 / /summary>

#### `YamaEngine.Gameplay.QuestState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:40`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务状态 / /summary>

#### `YamaEngine.Gameplay.QuestObjectiveType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:63`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务目标类型 / /summary>

#### `YamaEngine.Gameplay.QuestOperationResult`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:88`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务操作结果 / /summary>

#### `YamaEngine.Gameplay.QuestObjective`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务目标定义 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ObjectiveId` | 113 |  |
| `string Description` | 116 |  |
| `QuestObjectiveType Type` | 119 |  |
| `int TargetId` | 122 |  |
| `string TargetName` | 125 |  |
| `int RequiredCount` | 128 |  |
| `System.Numerics.Vector3? TargetLocation` | 131 |  |
| `float ReachRadius` | 134 |  |
| `bool IsOptional` | 137 |  |
| `List<int> BonusRewardIds` | 140 |  |

#### `YamaEngine.Gameplay.QuestObjectiveProgress`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:146`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务目标进度 运行时 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `QuestObjective Objective` | 149 |  |
| `int CurrentCount` | 152 |  |
| `bool IsCompleted` | 155 |  |
| `QuestObjectiveProgress(QuestObjective objective)` | 157 |  |
| `float Progress` | 165 | summary> |
| `void AddProgress(int count)` | 177 | summary> |
| `void SetCompleted()` | 190 | summary> |
| `void Reset()` | 199 | summary> |
| `override string ToString()` | 205 |  |

#### `YamaEngine.Gameplay.QuestRewardType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:218`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务奖励类型 / /summary>

#### `YamaEngine.Gameplay.QuestReward`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:245`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务奖励 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int RewardId` | 247 |  |
| `QuestRewardType Type` | 248 |  |
| `int TargetId` | 249 |  |
| `int Amount` | 250 |  |
| `string Description` | 251 |  |
| `bool IsOptional` | 252 |  |

#### `YamaEngine.Gameplay.QuestDefinition`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:262`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务定义 静态描述 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int QuestId` | 265 |  |
| `string Name` | 268 |  |
| `string Description` | 271 |  |
| `QuestType Type` | 274 |  |
| `int MinLevel` | 277 |  |
| `int MaxLevel` | 280 |  |
| `List<string> RequiredClasses` | 283 |  |
| `List<int> PrerequisiteQuestIds` | 286 |  |
| `bool RequireAllPrerequisites` | 289 |  |
| `List<int> ExclusiveQuestIds` | 292 |  |
| `List<QuestObjective> Objectives` | 295 |  |
| `List<QuestReward> BaseRewards` | 298 |  |
| `List<QuestReward> OptionalRewards` | 301 |  |
| `int AcceptNPCId` | 304 |  |
| `int TurnInNPCId` | 307 |  |
| `bool IsAbandonable` | 310 |  |
| `bool IsRepeatable` | 313 |  |
| `float RepeatCooldownHours` | 316 |  |
| `float TimeLimit` | 319 |  |
| `bool AutoComplete` | 322 |  |
| `bool AutoAccept` | 325 |  |
| `bool IsShareable` | 328 |  |
| `List<int> NextQuestIds` | 331 |  |
| `int RewardExperience` | 334 |  |
| `int RewardGold` | 337 |  |
| `Dictionary<string, string> Metadata` | 340 |  |
| `override string ToString()` | 342 |  |

#### `YamaEngine.Gameplay.QuestDefinitionRepository`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:351`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务定义仓库 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Register(QuestDefinition quest)` | 356 |  |
| `QuestDefinition? GetById(int questId)` | 366 |  |
| `List<QuestDefinition> GetByType(QuestType type)` | 375 |  |
| `List<QuestDefinition> GetByNPC(int npcId)` | 383 |  |
| `List<QuestDefinition> GetAll()` | 391 |  |
| `void Clear()` | 399 |  |
| `int Count` | 407 |  |

#### `YamaEngine.Gameplay.QuestInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:420`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务实例 玩家接取的任务 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long InstanceId` | 423 |  |
| `QuestDefinition Definition` | 426 |  |
| `QuestState State` | 429 |  |
| `DateTime AcceptTime` | 435 |  |
| `DateTime? CompleteTime` | 438 |  |
| `DateTime? TurnInTime` | 441 |  |
| `int? SelectedOptionalRewardId` | 444 |  |
| `long PlayerId` | 447 |  |
| `float RemainingTime` | 450 |  |
| `QuestInstance(QuestDefinition definition)` | 455 |  |
| `List<QuestObjectiveProgress> GetObjectiveProgress()` | 475 | summary> |
| `QuestObjectiveProgress? GetObjectiveProgress(int objectiveId)` | 483 | summary> |
| `bool AddObjectiveProgress(QuestObjectiveType type, int targetId, int count)` | 491 | summary> |
| `bool SetObjectiveCompleted(QuestObjectiveType type, int targetId)` | 511 | summary> |
| `bool AreAllObjectivesCompleted()` | 531 | summary> |
| `float GetOverallProgress()` | 544 | summary> |
| `int GetCompletedOptionalCount()` | 561 | summary> |
| `void Tick(float deltaTime)` | 569 | summary> |
| `bool IsExpired` | 585 | summary> |
| `List<QuestReward> GetRewards()` | 590 | summary> |
| `override string ToString()` | 604 |  |

#### `YamaEngine.Gameplay.PlayerQuestLog`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:617`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 玩家任务日志 管理一个玩家的所有任务 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long PlayerId` | 620 |  |
| `int PlayerLevel` | 623 |  |
| `string PlayerClass` | 626 |  |
| `event Action<PlayerQuestLog, QuestInstance>? QuestAccepted` | 638 |  |
| `event Action<PlayerQuestLog, QuestInstance>? QuestCompleted` | 639 |  |
| `event Action<PlayerQuestLog, QuestInstance>? QuestTurnedIn` | 640 |  |
| `event Action<PlayerQuestLog, QuestInstance>? QuestAbandoned` | 641 |  |
| `event Action<PlayerQuestLog, QuestInstance>? QuestFailed` | 642 |  |
| `event Action<PlayerQuestLog, QuestInstance, QuestObjectiveType, int, int>? ObjectiveProgressChanged` | 643 |  |
| `PlayerQuestLog(long playerId)` | 645 |  |
| `int ActiveQuestCount` | 653 | summary> |
| `QuestOperationResult CanAcceptQuest(QuestDefinition quest)` | 667 | summary> |
| `QuestOperationResult AcceptQuest(QuestDefinition quest)` | 733 | summary> |
| `QuestOperationResult AbandonQuest(int questId)` | 757 | summary> |
| `bool UpdateObjectiveProgress(QuestObjectiveType type, int targetId, int count)` | 777 | summary> |
| `bool SetObjectiveCompleted(QuestObjectiveType type, int targetId)` | 817 | summary> |
| `QuestOperationResult TurnInQuest(int questId, int? selectedOptionalRewardId = null)` | 855 | summary> |
| `QuestInstance? GetActiveQuest(int questId)` | 880 | summary> |
| `List<QuestInstance> GetAllActiveQuests()` | 892 | summary> |
| `List<QuestInstance> GetQuestsByState(QuestState state)` | 903 | summary> |
| `bool HasCompletedQuest(int questId)` | 914 | summary> |
| `bool HasActiveQuest(int questId)` | 925 | summary> |
| `List<int> GetCompletedQuestIds()` | 936 | summary> |
| `List<QuestDefinition> GetAvailableQuests(QuestDefinitionRepository repo)` | 947 | summary> |
| `List<QuestInstance> GetTurnInReadyQuests()` | 965 | summary> |
| `void Tick(float deltaTime)` | 976 | summary> |
| `void Clear()` | 1012 | summary> |

#### `YamaEngine.Gameplay.QuestSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:1029`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务系统管理器 全局入口 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static QuestSystem Instance` | 1035 |  |
| `QuestDefinitionRepository Definitions` | 1051 |  |
| `PlayerQuestLog GetPlayerLog(long playerId)` | 1062 | summary> |
| `void RemovePlayerLog(long playerId)` | 1078 | summary> |
| `bool RegisterQuest(QuestDefinition quest)` | 1089 | summary> |
| `void NotifyObjectiveProgress(long playerId, QuestObjectiveType type, int targetId, int count)` | 1097 | summary> |
| `void Tick(float deltaTime)` | 1106 | summary> |
| `void Shutdown()` | 1123 | summary> |

#### `YamaEngine.Gameplay.QuestFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:1144`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务工厂 创建常用任务 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static QuestDefinition CreateKillQuest(int questId, string name, int monsterId, string monsterName, int count)` | 1149 | summary> |
| `static QuestDefinition CreateCollectQuest(int questId, string name, int itemId, string itemName, int count)` | 1179 | summary> |
| `static QuestDefinition CreateTalkQuest(int questId, string name, int npcId, string npcName)` | 1208 | summary> |
| `static QuestDefinition CreateEscortQuest(int questId, string name, int npcId, string npcName)` | 1238 | summary> |
| `static QuestDefinition CreateMainQuest(int questId, string name, string description, int minLevel)` | 1268 | summary> |
| `static QuestDefinition CreateDailyQuest(int questId, string name, int monsterId, string monsterName, int count)` | 1288 | summary> |
| `static List<QuestDefinition> GetAllPresets()` | 1320 | summary> |
| `static void RegisterAll(QuestSystem system)` | 1336 | summary> |

#### `YamaEngine.Gameplay.QuestUIData`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:1352`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务UI数据 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int QuestId` | 1354 |  |
| `string Name` | 1355 |  |
| `string Description` | 1356 |  |
| `QuestType Type` | 1357 |  |
| `QuestState State` | 1358 |  |
| `float OverallProgress` | 1359 |  |
| `List<ObjectiveUIData> Objectives` | 1360 |  |
| `int RewardExperience` | 1361 |  |
| `int RewardGold` | 1362 |  |
| `List<string> RewardItems` | 1363 |  |
| `float RemainingTime` | 1364 |  |
| `bool CanTurnIn` | 1365 |  |
| `bool CanAbandon` | 1366 |  |

#### `YamaEngine.Gameplay.ObjectiveUIData`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:1372`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 目标UI数据 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 1374 |  |
| `int CurrentCount` | 1375 |  |
| `int RequiredCount` | 1376 |  |
| `bool IsCompleted` | 1377 |  |
| `bool IsOptional` | 1378 |  |

#### `YamaEngine.Gameplay.QuestUIDataCollector`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:1384`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务UI数据收集器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static QuestUIData Collect(QuestInstance instance)` | 1386 |  |
| `static List<QuestUIData> CollectAll(PlayerQuestLog log)` | 1418 |  |

#### `YamaEngine.Gameplay.QuestEventBridge`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:1438`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务事件桥接 把游戏事件转换为任务进度 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `QuestEventBridge(QuestSystem system)` | 1442 |  |
| `void OnMonsterKilled(long playerId, int monsterId, int count = 1)` | 1450 | summary> |
| `void OnItemCollected(long playerId, int itemId, int count = 1)` | 1458 | summary> |
| `void OnNPCInteraction(long playerId, int npcId)` | 1466 | summary> |
| `void OnReachLocation(long playerId, int locationId)` | 1474 | summary> |
| `void OnItemUsed(long playerId, int itemId, int count = 1)` | 1482 | summary> |
| `void OnDungeonCompleted(long playerId, int dungeonId)` | 1490 | summary> |
| `void OnPVPVictory(long playerId, int count = 1)` | 1498 | summary> |

#### `YamaEngine.Gameplay.QuestChain`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:1511`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务链 一系列相关任务 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ChainId` | 1513 |  |
| `string Name` | 1514 |  |
| `List<int> QuestIds` | 1515 |  |
| `int? GetNextQuest(int currentQuestId)` | 1520 | summary> |
| `float GetChainProgress(PlayerQuestLog log)` | 1530 | summary> |

#### `YamaEngine.Gameplay.QuestChainRepository`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:1548`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务链仓库 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Register(QuestChain chain)` | 1553 |  |
| `QuestChain? GetById(int chainId)` | 1563 |  |
| `List<QuestChain> GetAll()` | 1572 |  |

#### `YamaEngine.Gameplay.QuestSystemBootstrap`

- 类别：`public static class`
- 声明位置：`YamaEngine/Gameplay/QuestSystem.cs:1588`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 任务系统启动器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static QuestSystem Initialize()` | 1590 |  |
| `static string RunSmokeTest()` | 1597 |  |

### 源文件 `YamaEngine/Gameplay/SaveGameSystem.cs`

该文件 338 行；下列 4 个类型声明。
文件级 using（5）：`System.Collections.Concurrent`, `System.IO.Compression`, `System.Text`, `System.Text.Json`, `YamaEngine.Core`

#### `YamaEngine.Gameplay.SaveGameSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/SaveGameSystem.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / Game save/load system for user progress persistence. / Supports multiple save slots, metadata, compression, and versioning.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<string, bool>? OnSaveComplete` | 20 | summary>Fired when a save operation completes.</summary> |
| `event Action<string, bool>? OnLoadComplete` | 23 | summary>Fired when a load operation completes.</summary> |
| `SaveGameSystem(string gameName, string? customPath = null)` | 25 |  |
| `SaveSlotInfo[] ListSlots()` | 44 | summary>Get list of all save slots with metadata.</summary> |
| `bool SlotExists(string slotName)` | 58 | summary>Check if a save slot exists.</summary> |
| `bool DeleteSlot(string slotName)` | 65 | summary>Delete a save slot.</summary> |
| `long GetTotalDiskUsage()` | 85 | summary>Get total disk space used by saves in bytes.</summary> |
| `bool Save<T>(string slotName, T data, SaveMetadata? metadata = null) where T : class` | 97 | summary>Save game data to a slot.</summary> |
| `T? Load<T>(string slotName) where T : class` | 131 | summary>Load game data from a slot.</summary> |
| `System.Threading.Tasks.Task<bool> SaveAsync<T>(string slotName, T data, SaveMetadata? metadata = null) where T : class` | 168 | summary>Async save using thread pool.</summary> |
| `System.Threading.Tasks.Task<T?> LoadAsync<T>(string slotName) where T : class` | 174 | summary>Async load using thread pool.</summary> |
| `bool AutoSave<T>(T data, double minIntervalSeconds = 120) where T : class` | 187 | summary>Perform auto-save if enough time has passed since last auto-save.</summary> |
| `string? GetLastAutoSaveSlot()` | 220 | summary>Get the most recent auto-save slot name.</summary> |

#### `YamaEngine.Gameplay.SaveMetadata`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/SaveGameSystem.cs:285`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>Save slot metadata (readable without loading full save).</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SlotName` | 287 |  |
| `string GameName` | 288 |  |
| `int SaveVersion` | 289 |  |
| `DateTime Timestamp` | 290 |  |
| `bool IsAutoSave` | 291 |  |
| `TimeSpan PlayTime` | 292 |  |
| `string? ScreenshotPath` | 293 |  |
| `string? LevelName` | 294 |  |
| `int PlayerLevel` | 295 |  |

#### `YamaEngine.Gameplay.SaveSlotInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Gameplay/SaveGameSystem.cs:299`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>Save slot info (for save selection UI).</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SlotName` | 301 |  |
| `string GameName` | 302 |  |
| `int SaveVersion` | 303 |  |
| `DateTime Timestamp` | 304 |  |
| `bool IsAutoSave` | 305 |  |
| `long FileSize` | 306 |  |
| `DateTime LastWriteTime` | 307 |  |
| `string FileSizeFormatted` | 309 |  |
| `string TimeAgo` | 316 |  |

#### `YamaEngine.Gameplay.SaveFile`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Gameplay/SaveGameSystem.cs:331`
- 继承/泛型尾缀：`<T> where T : class`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>Internal save file wrapper.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SaveMetadata? Metadata` | 333 |  |
| `T? GameData` | 334 |  |
| `string FormatVersion` | 335 |  |

### 源文件 `YamaEngine/Gameplay/SaveSystem.cs`

该文件 1336 行；下列 12 个类型声明。
文件级 using（13）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.IO.Compression`, `System.Linq`, `System.Numerics`, `System.Reflection`, `System.Text`, `System.Text.Json`, `System.Text.Json.Serialization`, `System.Threading.Tasks`, `YamaEngine.ECS`

#### `YamaEngine.Gameplay.SaveFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/SaveSystem.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>存档序列化格式。</summary>

#### `YamaEngine.Gameplay.SaveCompression`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/SaveSystem.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>存档压缩算法。</summary>

#### `YamaEngine.Gameplay.SaveSlotStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/Gameplay/SaveSystem.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary>存档槽位状态。</summary>

#### `YamaEngine.Gameplay.SaveSlot`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/SaveSystem.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Gameplay`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 86 | summary>存档显示名称。</summary> |
| `DateTime Timestamp = DateTime.UtcNow` | 89 | summary>最后保存时间 (UTC)。</summary> |
| `string ThumbnailPath = string.Empty` | 92 | summary>缩略图路径 (存档选择界面展示)。</summary> |
| `float PlayDuration` | 95 | summary>游戏内累计时长 (秒)。</summary> |
| `int Version` | 98 | summary>存档数据版本号 (用于版本迁移)。</summary> |
| `Dictionary<string, string> Metadata = new()` | 101 | summary>附加元数据 (键值对)。</summary> |
| `SaveSlotStatus Status = SaveSlotStatus.Empty` | 104 | summary>槽位状态。</summary> |

#### `YamaEngine.Gameplay.ComponentSnapshot`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/SaveSystem.cs:111`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Gameplay`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TypeName = string.Empty` | 114 | summary>组件/对象类型全名。</summary> |
| `Dictionary<string, string> Fields = new()` | 117 | summary>字段映射 (字段名 -> 字符串值)。</summary> |

#### `YamaEngine.Gameplay.EntitySnapshot`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/SaveSystem.cs:124`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 127 | summary>实体 ID。</summary> |
| `string Name = string.Empty` | 130 | summary>实体名称。</summary> |
| `Vector3 Position = Vector3.Zero` | 133 | summary>世界位置。</summary> |
| `Quaternion Rotation = Quaternion.Identity` | 136 | summary>旋转 (四元数)。</summary> |
| `Vector3 Scale = new(1f, 1f, 1f)` | 139 | summary>缩放。</summary> |
| `List<ComponentSnapshot> Components = new()` | 142 | summary>组件快照列表。</summary> |

#### `YamaEngine.Gameplay.SaveData`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/SaveSystem.cs:149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Gameplay`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 152 | summary>存档数据版本号。</summary> |
| `string SceneName = string.Empty` | 155 | summary>场景名称。</summary> |
| `float TimeOfDay` | 158 | summary>一天内的时间 (0~24)。</summary> |
| `float ElapsedTime` | 161 | summary>本局游戏已流逝时间 (秒)。</summary> |
| `DateTime SavedAt = DateTime.UtcNow` | 164 | summary>保存时刻 (UTC)。</summary> |
| `List<EntitySnapshot> Entities = new()` | 167 | summary>世界实体快照列表。</summary> |
| `Dictionary<string, string> GlobalVariables = new()` | 170 | summary>全局游戏变量。</summary> |
| `Dictionary<string, string> PlayerState = new()` | 173 | summary>玩家状态 (键值对)。</summary> |
| `List<ComponentSnapshot> SaveableObjects = new()` | 176 | summary>全局可存档对象数据 (ISaveableObject 产出)。</summary> |

#### `YamaEngine.Gameplay.ISaveableObject`

- 类别：`public interface`
- 声明位置：`YamaEngine/Gameplay/SaveSystem.cs:185`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 可存档对象接口。任意需要参与存档的对象 (如游戏管理器、脚本实例) 实现该接口, / 即可由 <see cref="SaveSystem"/> 自动捕获与还原其状态。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `delegate SaveData? SaveMigrator(SaveData data, SaveLoadContext context)` | 195 | summary>版本迁移委托: 将 <paramref name="data"/> 从某版本升级到下一版本 (返回 null 表示保持原数据)。</summary> |

#### `YamaEngine.Gameplay.SaveLoadContext`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/SaveSystem.cs:202`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 存读档上下文。携带 ECS 引用与资产解析回调, 供迁移器与可存档对象使用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EntityComponentSystem? ECS` | 205 | summary>实体组件系统 (可能为 null, 如纯文件校验场景)。</summary> |
| `Func<string, object?>? ResolveAsset` | 208 | summary>资产解析回调: 输入资产标识 (GUID/路径), 返回运行时资产。</summary> |
| `Dictionary<string, object?> UserData` | 211 | summary>自定义用户数据 (供迁移器传递任意上下文)。</summary> |
| `SaveLoadContext()` | 213 |  |
| `SaveLoadContext(EntityComponentSystem? ecs)` | 215 |  |
| `SaveLoadContext(EntityComponentSystem? ecs, Func<string, object?>? resolveAsset)` | 217 |  |

#### `YamaEngine.Gameplay.VersionMigration`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/SaveSystem.cs:228`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 版本迁移器。按链式迁移将旧版本 <see cref="SaveData"/> 逐步升级到当前版本。 / 每个迁移器负责将 "版本 N" 升级到 "版本 N+1"。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly int CurrentVersion = 1` | 231 | summary>当前存档数据版本。</summary> |
| `void Register(int fromVersion, SaveMigrator migrator)` | 236 | summary>注册迁移器: 将 <paramref name="fromVersion"/> 升级到 fromVersion+1。</summary> |
| `SaveData Migrate(SaveData data, SaveLoadContext context)` | 243 | summary>按迁移链将 <paramref name="data"/> 升级到 <see cref="CurrentVersion"/>。</summary> |

#### `YamaEngine.Gameplay.SaveSerializer`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/SaveSystem.cs:269`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 存档序列化器。在 <see cref="SaveData"/> 与字节数组之间转换, / 支持二进制 / JSON 两种编码, 可选 Gzip 压缩, 并写入 CRC32 校验。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const uint Magic = 0x50475953; // 'S','Y','G','P'` | 272 | summary>文件头魔数 ("SYGP" 小端)。</summary> |
| `SaveFormat Format` | 275 | summary>编码格式 (实例序列化时使用)。</summary> |
| `SaveCompression Compression` | 278 | summary>压缩方式 (实例序列化时使用)。</summary> |
| `static readonly JsonSerializerOptions JsonOpts = new()` | 281 | summary>JSON 选项 (公共字段 + 枚举字符串 + 自定义向量转换器)。</summary> |
| `SaveSerializer()` | 290 |  |
| `SaveSerializer(SaveFormat format, SaveCompression compression)` | 292 |  |
| `byte[] Serialize(SaveData data)` | 301 | summary>使用实例配置将 <see cref="SaveData"/> 序列化为带自描述头的字节数组。</summary> |
| `SaveData Deserialize(byte[] raw)` | 304 | summary>从带自描述头的字节数组反序列化 (自动识别编码与压缩, 校验 CRC)。</summary> |
| `static byte[] Serialize(SaveData data, SaveFormat format, SaveCompression compression)` | 309 | summary>按指定格式与压缩方式序列化为带自描述头的字节数组。</summary> |
| `static byte[] EncodeBinary(SaveData data)` | 364 | summary>将 <see cref="SaveData"/> 编码为二进制负载 (无自描述头)。</summary> |
| `static SaveData DecodeBinary(byte[] payload)` | 374 | summary>从二进制负载 (无头) 解码 <see cref="SaveData"/>。</summary> |
| `static byte[] EncodeJson(SaveData data)` | 512 | summary>将 <see cref="SaveData"/> 编码为 JSON 负载 (UTF-8 字节, 无头)。</summary> |
| `static SaveData DecodeJson(byte[] payload)` | 516 | summary>从 JSON 负载 (UTF-8 字节, 无头) 解码 <see cref="SaveData"/>。</summary> |
| `static byte[] Compress(byte[] data)` | 522 | summary>使用 Gzip 压缩字节数据。</summary> |
| `static byte[] Decompress(byte[] compressed)` | 531 | summary>使用 Gzip 解压字节数据。</summary> |
| `static uint ComputeCrc32(byte[] data)` | 543 | summary>计算字节数组的 CRC32 校验值。</summary> |
| `static Vector3 ParseVector3(string s)` | 568 | summary>解析 "X,Y,Z" 为 <see cref="Vector3"/>。</summary> |
| `static Quaternion ParseQuaternion(string s)` | 580 | summary>解析 "X,Y,Z,W" 为 <see cref="Quaternion"/>。</summary> |
| `static Vector4 ParseVector4(string s)` | 593 | summary>解析 "X,Y,Z,W" 为 <see cref="Vector4"/>。</summary> |
| `static Vector2 ParseVector2(string s)` | 606 | summary>解析 "X,Y" 为 <see cref="Vector2"/>。</summary> |
| `override Vector3 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)` | 620 |  |
| `override void Write(Utf8JsonWriter writer, Vector3 value, JsonSerializerOptions options)` | 645 |  |
| `override Quaternion Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)` | 652 |  |
| `override void Write(Utf8JsonWriter writer, Quaternion value, JsonSerializerOptions options)` | 678 |  |

#### `YamaEngine.Gameplay.SaveSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Gameplay/SaveSystem.cs:690`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：38
- 命名空间：`YamaEngine.Gameplay`
- 源码注释摘要：summary> / 存档系统。提供槽位存读、自动存档计时器、快存快取、槽位枚举与校验, / 并负责在 <see cref="EntityComponentSystem"/> 与 <see cref="SaveData"/> 之间转换。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int QuickSaveSlotIndex = -1` | 693 | summary>快存快取使用的特殊槽位索引。</summary> |
| `const int AutoSaveSlotIndex = 0` | 696 | summary>自动存档默认槽位索引。</summary> |
| `string SaveDirectory` | 707 | summary>存档根目录。</summary> |
| `SaveFormat Format` | 710 | summary>序列化格式。</summary> |
| `SaveCompression Compression` | 717 | summary>压缩方式。</summary> |
| `VersionMigration Migration` | 724 | summary>版本迁移器。</summary> |
| `bool AutoSaveEnabled` | 729 | summary>是否启用自动存档。</summary> |
| `float AutoSaveInterval` | 732 | summary>自动存档间隔 (秒)。</summary> |
| `int AutoSaveSlot` | 735 | summary>自动存档使用的槽位索引。</summary> |
| `event Action<string>? OnSaveCompleted` | 740 | summary>保存完成事件 (参数: 文件路径)。</summary> |
| `event Action<string>? OnLoadCompleted` | 743 | summary>加载完成事件 (参数: 文件路径)。</summary> |
| `event Action<string, Exception>? OnError` | 746 | summary>错误事件 (参数: 操作名, 异常)。</summary> |
| `SaveSystem(string saveDirectory)` | 748 |  |
| `SaveSystem(string saveDirectory, SaveFormat format, SaveCompression compression)` | 754 |  |
| `void RegisterSaveable(ISaveableObject saveable)` | 764 | summary>注册全局可存档对象 (游戏管理器等, 按 TypeName 匹配还原)。</summary> |
| `bool UnregisterSaveable(ISaveableObject saveable)` | 771 | summary>取消注册全局可存档对象。</summary> |
| `SaveData CaptureFromECS(` | 781 | summary> |
| `void RestoreToECS(SaveData data, EntityComponentSystem ecs, bool clearExisting = true)` | 849 | summary> |
| `void Save(SaveData data, string filePath)` | 962 | summary>保存到任意文件路径。</summary> |
| `SaveData? Load(string filePath)` | 973 | summary>从任意文件路径加载 (自动迁移)。文件不存在返回 null。</summary> |
| `string GetSlotPath(int slotIndex)` | 988 | summary>获取槽位数据文件路径。</summary> |
| `string GetSlotMetaPath(int slotIndex)` | 992 | summary>获取槽位元数据文件路径。</summary> |
| `string GetSlotLockPath(int slotIndex)` | 996 | summary>获取槽位锁文件路径。</summary> |
| `void SaveToSlot(int slotIndex, SaveData data, string? thumbnailPath = null, string? displayName = null)` | 1004 | summary>保存到指定槽位 (同时写入数据与元数据)。</summary> |
| `SaveData? LoadFromSlot(int slotIndex)` | 1045 | summary>从指定槽位加载 (自动迁移)。槽位不存在返回 null。</summary> |
| `bool DeleteSlot(int slotIndex)` | 1060 | summary>删除指定槽位的存档 (数据与元数据)。</summary> |
| `List<SaveSlot> ListSlots()` | 1076 | summary>枚举所有槽位的元数据 (不含快存快取槽)。</summary> |
| `SaveSlot ValidateSlot(int slotIndex)` | 1108 | summary> |
| `void QuickSave(SaveData data, string? thumbnailPath = null)` | 1148 | summary>快速保存 (内存缓存 + 落盘到快存槽)。</summary> |
| `SaveData? QuickLoad()` | 1156 | summary>快速加载 (优先内存缓存, 其次快存槽)。</summary> |
| `void ClearQuickSaveCache()` | 1163 | summary>清除快存缓存。</summary> |
| `void EnableAutoSave(float intervalSeconds, Func<SaveData> dataProvider, int slotIndex = AutoSaveSlotIndex)` | 1171 | summary>启用自动存档。</summary> |
| `void DisableAutoSave()` | 1182 | summary>禁用自动存档。</summary> |
| `void Update(float dt)` | 1189 | summary>每帧更新: 推进自动存档计时器, 到时触发存档。</summary> |
| `Task SaveAsync(string filePath, SaveData data)` | 1207 | summary>异步保存到文件。</summary> |
| `Task<SaveData?> LoadAsync(string filePath)` | 1211 | summary>异步从文件加载。</summary> |
| `Task SaveToSlotAsync(int slotIndex, SaveData data, string? thumbnailPath = null, string? displayName = null)` | 1215 | summary>异步保存到槽位。</summary> |
| `Task<SaveData?> LoadFromSlotAsync(int slotIndex)` | 1219 | summary>异步从槽位加载。</summary> |

