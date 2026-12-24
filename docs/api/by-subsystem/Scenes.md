# API 参考 · Scenes

> 源码目录 `Scenes` 下 3 个 C# 文件、16 个类型声明、121 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 16 |
| 公开/受保护成员 | 121 |
| 带 XML/行注释的类型 | 11 |
| 源码行数（含注释与空行） | 2245 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Scenes` — 16 个类型

## 类型与成员

### 源文件 `YamaEngine/Scenes/JsonToYamlConverter.cs`

该文件 709 行；下列 1 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.Linq`, `System.Text`, `System.Text.Json`, `System.Text.Json.Nodes`

#### `YamaEngine.Scenes.JsonToYamlConverter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scenes/JsonToYamlConverter.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Scenes`
- 源码注释摘要：summary> / JSON 与 YAML 之间的轻量级双向转换器。 / 用于将引擎场景文件以 YAML（人类可读）或 JSON（机器高效）两种格式存储。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string JsonToYaml(string json)` | 39 | summary>将 JSON 字符串转换为 YAML 字符串。</summary> |
| `static string JsonNodeToYaml(JsonNode node)` | 52 | summary>将 <see cref="JsonNode"/> 转换为 YAML 字符串。</summary> |
| `static JsonNode? YamlToJsonNode(string yaml)` | 311 | summary> |
| `static string YamlToJson(string yaml)` | 320 | summary>将 YAML 字符串转换为 JSON 字符串。</summary> |
| `YamlLineReader(string[] lines)` | 688 |  |
| `bool IsEnd` | 694 |  |
| `(int Indent, string Line) Peek()` | 696 |  |
| `void Advance()` | 704 |  |
| `void Rewind()` | 706 |  |

### 源文件 `YamaEngine/Scenes/SceneManager.cs`

该文件 382 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `System.Threading`, `YamaEngine.ECS`

#### `YamaEngine.Scenes.SceneManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scenes/SceneManager.cs:25`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Scenes`
- 源码注释摘要：summary> / 场景管理器。管理当前场景的生命周期、自动保存与场景栈， / 通过 <see cref="EntityComponentSystem"/> 实例化场景实体。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SceneData? CurrentScene` | 42 | summary>当前场景数据（可能为 null 表示无场景）。</summary> |
| `string? CurrentScenePath` | 45 | summary>当前场景文件路径（加载或保存时记录）。</summary> |
| `int SceneStackDepth` | 48 | summary>场景栈深度（叠加的子场景数量）。</summary> |
| `bool IsDirty` | 51 | summary>场景是否有未保存更改。</summary> |
| `float AutoSaveInterval` | 54 | summary>自动保存间隔（秒）。</summary> |
| `int AutoSaveKeepCount` | 65 | summary>自动保存保留的文件数量（旧的自动清理）。</summary> |
| `string AutoSaveDirectory` | 72 | summary>自动保存目录。</summary> |
| `SceneManager(EntityComponentSystem ecs, YamaEngine.Scripting.ScriptRegistry? scriptRegistry = null, string? autoSaveDir = null)` | 80 | summary> |
| `SceneData NewScene(string name = "Untitled")` | 92 | summary>创建一个新的空场景，并清空当前 ECS。</summary> |
| `Dictionary<Guid, int> LoadScene(string path)` | 102 | summary>从文件加载场景，清空当前 ECS 并实例化新场景实体。返回 GUID→实体ID 映射。</summary> |
| `Dictionary<Guid, int> LoadScene(SceneData data)` | 115 | summary>从 SceneData 加载场景，清空当前 ECS 并实例化。返回 GUID→实体ID 映射。</summary> |
| `void UnloadCurrentScene()` | 126 | summary>卸载当前场景：清空 ECS 中所有实体并重置场景引用。</summary> |
| `void SaveCurrentScene(string? path = null)` | 142 | summary>保存当前场景到文件。先从 ECS 重建最新数据再写入。</summary> |
| `bool TrySaveCurrentScene(string? path, out string? error)` | 161 | summary>尝试保存当前场景，返回是否成功（不抛异常）。</summary> |
| `Dictionary<Guid, int> SwitchScene(string path)` | 184 | summary> |
| `Dictionary<Guid, int>? PopScene()` | 205 | summary> |
| `Dictionary<Guid, int> PushSubScene(string path)` | 221 | summary> |
| `Dictionary<Guid, int> PushSubScene(SceneData data)` | 228 | summary>从 SceneData 叠加子场景到当前 ECS（不清空）。</summary> |
| `void ClearSceneStack()` | 235 | summary>清空场景栈（不影响当前场景）。</summary> |
| `Dictionary<Guid, int> InstantiateScene(SceneData data)` | 248 | summary> |
| `Dictionary<Guid, int> InstantiateSceneFromFile(string path)` | 256 | summary>从文件实例化场景实体到当前 ECS（不清空）。</summary> |
| `void StartAutoSave(float intervalSeconds)` | 266 | summary>启动定时自动保存。每隔 intervalSeconds 秒将当前场景序列化到临时目录。</summary> |
| `void StopAutoSave()` | 280 | summary>停止自动保存。</summary> |
| `void AutoSaveNow()` | 290 | summary>立即执行一次自动保存（不影响定时器调度）。</summary> |
| `void SyncFromECS()` | 353 | summary>从 ECS 同步最新状态到 CurrentScene（不写文件）。</summary> |
| `void Dispose()` | 364 |  |
| `SceneData Scene` | 378 |  |
| `string? Path` | 379 |  |

### 源文件 `YamaEngine/Scenes/SceneSerializer.cs`

该文件 1154 行；下列 14 个类型声明。
文件级 using（11）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text`, `System.Text.Json`, `System.Text.Json.Serialization`, `YamaEngine.Assets`, `YamaEngine.ECS`, `YamaEngine.Rendering`

#### `YamaEngine.Scenes.SceneSerializer`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scenes/SceneSerializer.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Scenes`
- 源码注释摘要：summary> / 统一读写 Yama 场景文件（.yama）。 / JSON 布局、格式版本和资产引用都集中在这里，AssetDatabase 只负责索引和场景对象管理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int CurrentFormatVersion = 1` | 21 |  |
| `static SceneDocument Save(string filePath, IEnumerable<SceneObject> objects, string sceneName = "Main")` | 31 |  |
| `static SceneDocument Load(string filePath)` | 51 |  |
| `static bool TryLoad(string filePath, out SceneDocument? document, out string? error)` | 71 |  |
| `static List<SceneObject> Materialize(SceneDocument document)` | 87 |  |

#### `YamaEngine.Scenes.SceneDocument`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scenes/SceneSerializer.cs:102`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Scenes`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FormatVersion` | 104 |  |
| `string Engine` | 105 |  |
| `string Name` | 106 |  |
| `DateTime SavedAtUtc` | 107 |  |
| `List<SceneObjectRecord> Objects` | 108 |  |

#### `YamaEngine.Scenes.SceneObjectRecord`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scenes/SceneSerializer.cs:111`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Scenes`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 113 |  |
| `string Name` | 114 |  |
| `bool IsVisible` | 115 |  |
| `int Layer` | 116 |  |
| `Vector3Record Position` | 117 |  |
| `QuaternionRecord Rotation` | 118 |  |
| `Vector3Record Scale` | 119 |  |
| `string MeshAssetPath` | 120 |  |
| `string MaterialAssetPath` | 121 |  |
| `Vector3Record BaseColor` | 122 |  |
| `float Metallic` | 123 |  |
| `float Roughness` | 124 |  |
| `bool CastShadow` | 125 |  |
| `bool ReceiveShadow` | 126 |  |
| `string PrefabSourceGuid` | 127 |  |
| `List<ComponentRecord> Components` | 128 |  |
| `static SceneObjectRecord FromSceneObject(SceneObject obj)` | 130 |  |
| `SceneObject ToSceneObject()` | 157 |  |

#### `YamaEngine.Scenes.ComponentRecord`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scenes/SceneSerializer.cs:206`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Scenes`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Type` | 208 |  |
| `bool IsMain` | 209 |  |
| `float FieldOfView` | 210 |  |
| `float NearClip` | 211 |  |
| `float FarClip` | 212 |  |
| `string LightType` | 213 |  |
| `Vector3Record Color` | 214 |  |
| `float Intensity` | 215 |  |
| `float Range` | 216 |  |
| `bool CastsShadows` | 217 |  |
| `static ComponentRecord? FromComponent(IAssetComponent component)` | 219 |  |
| `void Apply(SceneObject target)` | 244 |  |

#### `YamaEngine.Scenes.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Scenes/SceneSerializer.cs:267`
- 继承/泛型尾缀：`Vector3Record(float X, float Y, float Z)`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scenes`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3Record Zero` | 269 |  |
| `static Vector3Record One` | 270 |  |
| `static Vector3Record From(Vector3 value)` | 271 |  |
| `Vector3 ToVector3()` | 272 |  |

#### `YamaEngine.Scenes.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Scenes/SceneSerializer.cs:275`
- 继承/泛型尾缀：`QuaternionRecord(float X, float Y, float Z, float W)`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scenes`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static QuaternionRecord Identity` | 277 |  |
| `static QuaternionRecord From(Quaternion value)` | 278 |  |
| `Quaternion ToQuaternion()` | 279 |  |

#### `YamaEngine.Scenes.SceneData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scenes/SceneSerializer.cs:290`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scenes`
- 源码注释摘要：summary>场景数据结构（ECS 版），包含名称、版本与全部实体。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 293 | summary>场景名称。</summary> |
| `int Version` | 296 | summary>序列化格式版本。</summary> |
| `List<EntityData> Entities` | 299 | summary>场景内的全部实体数据。</summary> |

#### `YamaEngine.Scenes.EntityData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scenes/SceneSerializer.cs:303`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Scenes`
- 源码注释摘要：summary>实体数据（ECS 版），描述单个实体的标识、变换、父子关系与组件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid GUID` | 306 | summary>实体在场景文件内的稳定标识（运行时 int ID 不被序列化）。</summary> |
| `string Name` | 309 | summary>实体名称。</summary> |
| `Guid ParentGUID` | 312 | summary>父实体 GUID；Guid.Empty 表示根实体。</summary> |
| `bool Active` | 315 | summary>实体是否激活。</summary> |
| `TransformData Transform` | 318 | summary>实体变换（Position / Rotation / Scale）。</summary> |
| `List<ComponentData> Components` | 321 | summary>实体携带的组件列表（不含 Transform，Transform 单独存储）。</summary> |
| `List<ScriptData> Scripts` | 324 | summary>实体附加的脚本列表（由 ScriptRegistry 管理，非 ECS 组件）。</summary> |

#### `YamaEngine.Scenes.ScriptData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scenes/SceneSerializer.cs:328`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scenes`
- 源码注释摘要：summary>脚本数据，描述附加到实体的脚本类型、启用状态和序列化字段。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TypeName` | 331 | summary>脚本类型全名（命名空间.类名）。</summary> |
| `string SourcePath` | 334 | summary>脚本源文件路径（用于热重载和编辑器定位）。</summary> |
| `bool Enabled` | 337 | summary>是否启用。</summary> |
| `Dictionary<string, object?> Fields` | 340 | summary>序列化的公共字段值 [字段名 → 值]。</summary> |

#### `YamaEngine.Scenes.TransformData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scenes/SceneSerializer.cs:344`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Scenes`
- 源码注释摘要：summary>变换数据，以 float 数组存储以避免向量类型的序列化差异。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float[] Position` | 346 |  |
| `float[] Rotation` | 347 |  |
| `float[] Scale` | 348 |  |
| `static TransformData From(Vector3 pos, Quaternion rot, Vector3 scale)` | 350 |  |
| `Vector3 ToPosition()` | 358 |  |
| `Quaternion ToRotation()` | 359 |  |
| `Vector3 ToScale()` | 360 |  |

#### `YamaEngine.Scenes.ComponentData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scenes/SceneSerializer.cs:364`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scenes`
- 源码注释摘要：summary>组件数据，以类型名 + 属性字典存储，支持任意组件的通用序列化。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TypeName` | 367 | summary>组件类型名（如 "MeshComponent"、"LightComponent"）。</summary> |
| `string ComponentType` | 370 | summary>组件类型别名（EditorSceneController 等使用）。</summary> |
| `Dictionary<string, object?> Properties` | 373 | summary>组件属性键值对，值为标量/数组/嵌套字典。</summary> |

#### `YamaEngine.Scenes.SceneJsonSerializer`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scenes/SceneSerializer.cs:380`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Scenes`
- 源码注释摘要：summary> / ECS 场景 JSON 序列化器。提供 SceneData 与 JSON 字符串、文件之间的转换， / 以及与 EntityComponentSystem 的双向构建。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int CurrentVersion = 1` | 383 | summary>当前序列化格式版本。</summary> |
| `static string Serialize(SceneData scene)` | 396 | summary>将 SceneData 序列化为 JSON 字符串。</summary> |
| `static SceneData Deserialize(string json)` | 403 | summary>从 JSON 字符串反序列化为 SceneData。</summary> |
| `static void SaveToFile(SceneData scene, string filePath)` | 415 | summary>将 SceneData 保存到文件。</summary> |
| `static SceneData LoadFromFile(string filePath)` | 426 | summary>从文件加载 SceneData。</summary> |
| `static bool TryLoadFromFile(string filePath, out SceneData? scene, out string? error)` | 433 | summary>尝试从文件加载 SceneData，返回是否成功。</summary> |
| `static SceneData BuildFromECS(EntityComponentSystem ecs, string sceneName = "Scene", YamaEngine.Scripting.ScriptRegistry? scriptRegistry = null)` | 455 | summary>从 ECS 收集全部实体与组件，构建 SceneData。</summary> |
| `static Dictionary<Guid, int> RestoreToECS(SceneData scene, EntityComponentSystem ecs, YamaEngine.Scripting.ScriptRegistry? scriptRegistry = null)` | 679 | summary> |

#### `YamaEngine.Scenes.PrefabSerializer`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scenes/SceneSerializer.cs:1003`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scenes`
- 源码注释摘要：summary> / 预制体序列化器。将单个 EntityData 序列化为 .prefab 文件，并可实例化到 ECS。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void SavePrefab(EntityData entity, string path)` | 1014 | summary>将实体数据保存为预制体文件。</summary> |
| `static EntityData LoadPrefab(string path)` | 1025 | summary>从文件加载预制体实体数据。</summary> |
| `static int InstantiatePrefab(EntityData prefab, EntityComponentSystem ecs)` | 1037 | summary> |

#### `YamaEngine.Scenes.ObjectJsonConverter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scenes/SceneSerializer.cs:1096`
- 继承/泛型尾缀：`: JsonConverter<object?>`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scenes`
- 源码注释摘要：summary> / 处理 Dictionary&lt;string, object?&gt; 中 object 值的多态 JSON 序列化/反序列化， / 将 JSON 标量/数组/对象还原为 CLR 基础类型。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override object? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)` | 1098 |  |
| `override void Write(Utf8JsonWriter writer, object? value, JsonSerializerOptions options)` | 1113 |  |

