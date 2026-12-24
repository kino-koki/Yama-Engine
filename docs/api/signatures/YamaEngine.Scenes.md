# 签名倒排索引 · `YamaEngine.Scenes`

> 121 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 121 |
| 不同成员名 | 109 |
| 涉及类型 | 15 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Active` | `EntityData` | `bool Active` | `YamaEngine/Scenes/SceneSerializer.cs` | 315 |
| `Advance` | `JsonToYamlConverter` | `void Advance()` | `YamaEngine/Scenes/JsonToYamlConverter.cs` | 704 |
| `Apply` | `ComponentRecord` | `void Apply(SceneObject target)` | `YamaEngine/Scenes/SceneSerializer.cs` | 244 |
| `AutoSaveDirectory` | `SceneManager` | `string AutoSaveDirectory` | `YamaEngine/Scenes/SceneManager.cs` | 72 |
| `AutoSaveInterval` | `SceneManager` | `float AutoSaveInterval` | `YamaEngine/Scenes/SceneManager.cs` | 54 |
| `AutoSaveKeepCount` | `SceneManager` | `int AutoSaveKeepCount` | `YamaEngine/Scenes/SceneManager.cs` | 65 |
| `AutoSaveNow` | `SceneManager` | `void AutoSaveNow()` | `YamaEngine/Scenes/SceneManager.cs` | 290 |
| `BaseColor` | `SceneObjectRecord` | `Vector3Record BaseColor` | `YamaEngine/Scenes/SceneSerializer.cs` | 122 |
| `BuildFromECS` | `SceneJsonSerializer` | `static SceneData BuildFromECS(EntityComponentSystem ecs, string sceneName = "Scene", YamaEngine.Scripting.ScriptRegistry? scriptRegistry = null)` | `YamaEngine/Scenes/SceneSerializer.cs` | 455 |
| `CastShadow` | `SceneObjectRecord` | `bool CastShadow` | `YamaEngine/Scenes/SceneSerializer.cs` | 125 |
| `CastsShadows` | `ComponentRecord` | `bool CastsShadows` | `YamaEngine/Scenes/SceneSerializer.cs` | 217 |
| `ClearSceneStack` | `SceneManager` | `void ClearSceneStack()` | `YamaEngine/Scenes/SceneManager.cs` | 235 |
| `Color` | `ComponentRecord` | `Vector3Record Color` | `YamaEngine/Scenes/SceneSerializer.cs` | 214 |
| `ComponentType` | `ComponentData` | `string ComponentType` | `YamaEngine/Scenes/SceneSerializer.cs` | 370 |
| `Components` | `EntityData` | `List<ComponentData> Components` | `YamaEngine/Scenes/SceneSerializer.cs` | 321 |
| `Components` | `SceneObjectRecord` | `List<ComponentRecord> Components` | `YamaEngine/Scenes/SceneSerializer.cs` | 128 |
| `CurrentFormatVersion` | `SceneSerializer` | `const int CurrentFormatVersion = 1` | `YamaEngine/Scenes/SceneSerializer.cs` | 21 |
| `CurrentScene` | `SceneManager` | `SceneData? CurrentScene` | `YamaEngine/Scenes/SceneManager.cs` | 42 |
| `CurrentScenePath` | `SceneManager` | `string? CurrentScenePath` | `YamaEngine/Scenes/SceneManager.cs` | 45 |
| `CurrentVersion` | `SceneJsonSerializer` | `const int CurrentVersion = 1` | `YamaEngine/Scenes/SceneSerializer.cs` | 383 |
| `Deserialize` | `SceneJsonSerializer` | `static SceneData Deserialize(string json)` | `YamaEngine/Scenes/SceneSerializer.cs` | 403 |
| `Dispose` | `SceneManager` | `void Dispose()` | `YamaEngine/Scenes/SceneManager.cs` | 364 |
| `Enabled` | `ScriptData` | `bool Enabled` | `YamaEngine/Scenes/SceneSerializer.cs` | 337 |
| `Engine` | `SceneDocument` | `string Engine` | `YamaEngine/Scenes/SceneSerializer.cs` | 105 |
| `Entities` | `SceneData` | `List<EntityData> Entities` | `YamaEngine/Scenes/SceneSerializer.cs` | 299 |
| `FarClip` | `ComponentRecord` | `float FarClip` | `YamaEngine/Scenes/SceneSerializer.cs` | 212 |
| `FieldOfView` | `ComponentRecord` | `float FieldOfView` | `YamaEngine/Scenes/SceneSerializer.cs` | 210 |
| `Fields` | `ScriptData` | `Dictionary<string, object?> Fields` | `YamaEngine/Scenes/SceneSerializer.cs` | 340 |
| `FormatVersion` | `SceneDocument` | `int FormatVersion` | `YamaEngine/Scenes/SceneSerializer.cs` | 104 |
| `From` | `TransformData` | `static TransformData From(Vector3 pos, Quaternion rot, Vector3 scale)` | `YamaEngine/Scenes/SceneSerializer.cs` | 350 |
| `From` | `struct` | `static Vector3Record From(Vector3 value)` | `YamaEngine/Scenes/SceneSerializer.cs` | 271 |
| `From` | `struct` | `static QuaternionRecord From(Quaternion value)` | `YamaEngine/Scenes/SceneSerializer.cs` | 278 |
| `FromComponent` | `ComponentRecord` | `static ComponentRecord? FromComponent(IAssetComponent component)` | `YamaEngine/Scenes/SceneSerializer.cs` | 219 |
| `FromSceneObject` | `SceneObjectRecord` | `static SceneObjectRecord FromSceneObject(SceneObject obj)` | `YamaEngine/Scenes/SceneSerializer.cs` | 130 |
| `GUID` | `EntityData` | `Guid GUID` | `YamaEngine/Scenes/SceneSerializer.cs` | 306 |
| `Id` | `SceneObjectRecord` | `Guid Id` | `YamaEngine/Scenes/SceneSerializer.cs` | 113 |
| `Identity` | `struct` | `static QuaternionRecord Identity` | `YamaEngine/Scenes/SceneSerializer.cs` | 277 |
| `InstantiatePrefab` | `PrefabSerializer` | `static int InstantiatePrefab(EntityData prefab, EntityComponentSystem ecs)` | `YamaEngine/Scenes/SceneSerializer.cs` | 1037 |
| `InstantiateScene` | `SceneManager` | `Dictionary<Guid, int> InstantiateScene(SceneData data)` | `YamaEngine/Scenes/SceneManager.cs` | 248 |
| `InstantiateSceneFromFile` | `SceneManager` | `Dictionary<Guid, int> InstantiateSceneFromFile(string path)` | `YamaEngine/Scenes/SceneManager.cs` | 256 |
| `Intensity` | `ComponentRecord` | `float Intensity` | `YamaEngine/Scenes/SceneSerializer.cs` | 215 |
| `IsDirty` | `SceneManager` | `bool IsDirty` | `YamaEngine/Scenes/SceneManager.cs` | 51 |
| `IsEnd` | `JsonToYamlConverter` | `bool IsEnd` | `YamaEngine/Scenes/JsonToYamlConverter.cs` | 694 |
| `IsMain` | `ComponentRecord` | `bool IsMain` | `YamaEngine/Scenes/SceneSerializer.cs` | 209 |
| `IsVisible` | `SceneObjectRecord` | `bool IsVisible` | `YamaEngine/Scenes/SceneSerializer.cs` | 115 |
| `JsonNodeToYaml` | `JsonToYamlConverter` | `static string JsonNodeToYaml(JsonNode node)` | `YamaEngine/Scenes/JsonToYamlConverter.cs` | 52 |
| `JsonToYaml` | `JsonToYamlConverter` | `static string JsonToYaml(string json)` | `YamaEngine/Scenes/JsonToYamlConverter.cs` | 39 |
| `Layer` | `SceneObjectRecord` | `int Layer` | `YamaEngine/Scenes/SceneSerializer.cs` | 116 |
| `LightType` | `ComponentRecord` | `string LightType` | `YamaEngine/Scenes/SceneSerializer.cs` | 213 |
| `Load` | `SceneSerializer` | `static SceneDocument Load(string filePath)` | `YamaEngine/Scenes/SceneSerializer.cs` | 51 |
| `LoadFromFile` | `SceneJsonSerializer` | `static SceneData LoadFromFile(string filePath)` | `YamaEngine/Scenes/SceneSerializer.cs` | 426 |
| `LoadPrefab` | `PrefabSerializer` | `static EntityData LoadPrefab(string path)` | `YamaEngine/Scenes/SceneSerializer.cs` | 1025 |
| `LoadScene` | `SceneManager` | `Dictionary<Guid, int> LoadScene(string path)` | `YamaEngine/Scenes/SceneManager.cs` | 102 |
| `LoadScene` | `SceneManager` | `Dictionary<Guid, int> LoadScene(SceneData data)` | `YamaEngine/Scenes/SceneManager.cs` | 115 |
| `MaterialAssetPath` | `SceneObjectRecord` | `string MaterialAssetPath` | `YamaEngine/Scenes/SceneSerializer.cs` | 121 |
| `Materialize` | `SceneSerializer` | `static List<SceneObject> Materialize(SceneDocument document)` | `YamaEngine/Scenes/SceneSerializer.cs` | 87 |
| `MeshAssetPath` | `SceneObjectRecord` | `string MeshAssetPath` | `YamaEngine/Scenes/SceneSerializer.cs` | 120 |
| `Metallic` | `SceneObjectRecord` | `float Metallic` | `YamaEngine/Scenes/SceneSerializer.cs` | 123 |
| `Name` | `EntityData` | `string Name` | `YamaEngine/Scenes/SceneSerializer.cs` | 309 |
| `Name` | `SceneData` | `string Name` | `YamaEngine/Scenes/SceneSerializer.cs` | 293 |
| `Name` | `SceneDocument` | `string Name` | `YamaEngine/Scenes/SceneSerializer.cs` | 106 |
| `Name` | `SceneObjectRecord` | `string Name` | `YamaEngine/Scenes/SceneSerializer.cs` | 114 |
| `NearClip` | `ComponentRecord` | `float NearClip` | `YamaEngine/Scenes/SceneSerializer.cs` | 211 |
| `NewScene` | `SceneManager` | `SceneData NewScene(string name = "Untitled")` | `YamaEngine/Scenes/SceneManager.cs` | 92 |
| `Objects` | `SceneDocument` | `List<SceneObjectRecord> Objects` | `YamaEngine/Scenes/SceneSerializer.cs` | 108 |
| `One` | `struct` | `static Vector3Record One` | `YamaEngine/Scenes/SceneSerializer.cs` | 270 |
| `ParentGUID` | `EntityData` | `Guid ParentGUID` | `YamaEngine/Scenes/SceneSerializer.cs` | 312 |
| `Path` | `SceneManager` | `string? Path` | `YamaEngine/Scenes/SceneManager.cs` | 379 |
| `Peek` | `JsonToYamlConverter` | `(int Indent, string Line) Peek()` | `YamaEngine/Scenes/JsonToYamlConverter.cs` | 696 |
| `PopScene` | `SceneManager` | `Dictionary<Guid, int>? PopScene()` | `YamaEngine/Scenes/SceneManager.cs` | 205 |
| `Position` | `SceneObjectRecord` | `Vector3Record Position` | `YamaEngine/Scenes/SceneSerializer.cs` | 117 |
| `Position` | `TransformData` | `float[] Position` | `YamaEngine/Scenes/SceneSerializer.cs` | 346 |
| `PrefabSourceGuid` | `SceneObjectRecord` | `string PrefabSourceGuid` | `YamaEngine/Scenes/SceneSerializer.cs` | 127 |
| `Properties` | `ComponentData` | `Dictionary<string, object?> Properties` | `YamaEngine/Scenes/SceneSerializer.cs` | 373 |
| `PushSubScene` | `SceneManager` | `Dictionary<Guid, int> PushSubScene(string path)` | `YamaEngine/Scenes/SceneManager.cs` | 221 |
| `PushSubScene` | `SceneManager` | `Dictionary<Guid, int> PushSubScene(SceneData data)` | `YamaEngine/Scenes/SceneManager.cs` | 228 |
| `Range` | `ComponentRecord` | `float Range` | `YamaEngine/Scenes/SceneSerializer.cs` | 216 |
| `Read` | `ObjectJsonConverter` | `override object? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)` | `YamaEngine/Scenes/SceneSerializer.cs` | 1098 |
| `ReceiveShadow` | `SceneObjectRecord` | `bool ReceiveShadow` | `YamaEngine/Scenes/SceneSerializer.cs` | 126 |
| `RestoreToECS` | `SceneJsonSerializer` | `static Dictionary<Guid, int> RestoreToECS(SceneData scene, EntityComponentSystem ecs, YamaEngine.Scripting.ScriptRegistry? scriptRegistry = null)` | `YamaEngine/Scenes/SceneSerializer.cs` | 679 |
| `Rewind` | `JsonToYamlConverter` | `void Rewind()` | `YamaEngine/Scenes/JsonToYamlConverter.cs` | 706 |
| `Rotation` | `SceneObjectRecord` | `QuaternionRecord Rotation` | `YamaEngine/Scenes/SceneSerializer.cs` | 118 |
| `Rotation` | `TransformData` | `float[] Rotation` | `YamaEngine/Scenes/SceneSerializer.cs` | 347 |
| `Roughness` | `SceneObjectRecord` | `float Roughness` | `YamaEngine/Scenes/SceneSerializer.cs` | 124 |
| `Save` | `SceneSerializer` | `static SceneDocument Save(string filePath, IEnumerable<SceneObject> objects, string sceneName = "Main")` | `YamaEngine/Scenes/SceneSerializer.cs` | 31 |
| `SaveCurrentScene` | `SceneManager` | `void SaveCurrentScene(string? path = null)` | `YamaEngine/Scenes/SceneManager.cs` | 142 |
| `SavePrefab` | `PrefabSerializer` | `static void SavePrefab(EntityData entity, string path)` | `YamaEngine/Scenes/SceneSerializer.cs` | 1014 |
| `SaveToFile` | `SceneJsonSerializer` | `static void SaveToFile(SceneData scene, string filePath)` | `YamaEngine/Scenes/SceneSerializer.cs` | 415 |
| `SavedAtUtc` | `SceneDocument` | `DateTime SavedAtUtc` | `YamaEngine/Scenes/SceneSerializer.cs` | 107 |
| `Scale` | `SceneObjectRecord` | `Vector3Record Scale` | `YamaEngine/Scenes/SceneSerializer.cs` | 119 |
| `Scale` | `TransformData` | `float[] Scale` | `YamaEngine/Scenes/SceneSerializer.cs` | 348 |
| `Scene` | `SceneManager` | `SceneData Scene` | `YamaEngine/Scenes/SceneManager.cs` | 378 |
| `SceneManager` | `SceneManager` | `SceneManager(EntityComponentSystem ecs, YamaEngine.Scripting.ScriptRegistry? scriptRegistry = null, string? autoSaveDir = null)` | `YamaEngine/Scenes/SceneManager.cs` | 80 |
| `SceneStackDepth` | `SceneManager` | `int SceneStackDepth` | `YamaEngine/Scenes/SceneManager.cs` | 48 |
| `Scripts` | `EntityData` | `List<ScriptData> Scripts` | `YamaEngine/Scenes/SceneSerializer.cs` | 324 |
| `Serialize` | `SceneJsonSerializer` | `static string Serialize(SceneData scene)` | `YamaEngine/Scenes/SceneSerializer.cs` | 396 |
| `SourcePath` | `ScriptData` | `string SourcePath` | `YamaEngine/Scenes/SceneSerializer.cs` | 334 |
| `StartAutoSave` | `SceneManager` | `void StartAutoSave(float intervalSeconds)` | `YamaEngine/Scenes/SceneManager.cs` | 266 |
| `StopAutoSave` | `SceneManager` | `void StopAutoSave()` | `YamaEngine/Scenes/SceneManager.cs` | 280 |
| `SwitchScene` | `SceneManager` | `Dictionary<Guid, int> SwitchScene(string path)` | `YamaEngine/Scenes/SceneManager.cs` | 184 |
| `SyncFromECS` | `SceneManager` | `void SyncFromECS()` | `YamaEngine/Scenes/SceneManager.cs` | 353 |
| `ToPosition` | `TransformData` | `Vector3 ToPosition()` | `YamaEngine/Scenes/SceneSerializer.cs` | 358 |
| `ToQuaternion` | `struct` | `Quaternion ToQuaternion()` | `YamaEngine/Scenes/SceneSerializer.cs` | 279 |
| `ToRotation` | `TransformData` | `Quaternion ToRotation()` | `YamaEngine/Scenes/SceneSerializer.cs` | 359 |
| `ToScale` | `TransformData` | `Vector3 ToScale()` | `YamaEngine/Scenes/SceneSerializer.cs` | 360 |
| `ToSceneObject` | `SceneObjectRecord` | `SceneObject ToSceneObject()` | `YamaEngine/Scenes/SceneSerializer.cs` | 157 |
| `ToVector3` | `struct` | `Vector3 ToVector3()` | `YamaEngine/Scenes/SceneSerializer.cs` | 272 |
| `Transform` | `EntityData` | `TransformData Transform` | `YamaEngine/Scenes/SceneSerializer.cs` | 318 |
| `TryLoad` | `SceneSerializer` | `static bool TryLoad(string filePath, out SceneDocument? document, out string? error)` | `YamaEngine/Scenes/SceneSerializer.cs` | 71 |
| `TryLoadFromFile` | `SceneJsonSerializer` | `static bool TryLoadFromFile(string filePath, out SceneData? scene, out string? error)` | `YamaEngine/Scenes/SceneSerializer.cs` | 433 |
| `TrySaveCurrentScene` | `SceneManager` | `bool TrySaveCurrentScene(string? path, out string? error)` | `YamaEngine/Scenes/SceneManager.cs` | 161 |
| `Type` | `ComponentRecord` | `string Type` | `YamaEngine/Scenes/SceneSerializer.cs` | 208 |
| `TypeName` | `ComponentData` | `string TypeName` | `YamaEngine/Scenes/SceneSerializer.cs` | 367 |
| `TypeName` | `ScriptData` | `string TypeName` | `YamaEngine/Scenes/SceneSerializer.cs` | 331 |
| `UnloadCurrentScene` | `SceneManager` | `void UnloadCurrentScene()` | `YamaEngine/Scenes/SceneManager.cs` | 126 |
| `Version` | `SceneData` | `int Version` | `YamaEngine/Scenes/SceneSerializer.cs` | 296 |
| `Write` | `ObjectJsonConverter` | `override void Write(Utf8JsonWriter writer, object? value, JsonSerializerOptions options)` | `YamaEngine/Scenes/SceneSerializer.cs` | 1113 |
| `YamlLineReader` | `JsonToYamlConverter` | `YamlLineReader(string[] lines)` | `YamaEngine/Scenes/JsonToYamlConverter.cs` | 688 |
| `YamlToJson` | `JsonToYamlConverter` | `static string YamlToJson(string yaml)` | `YamaEngine/Scenes/JsonToYamlConverter.cs` | 320 |
| `YamlToJsonNode` | `JsonToYamlConverter` | `static JsonNode? YamlToJsonNode(string yaml)` | `YamaEngine/Scenes/JsonToYamlConverter.cs` | 311 |
| `Zero` | `struct` | `static Vector3Record Zero` | `YamaEngine/Scenes/SceneSerializer.cs` | 269 |
