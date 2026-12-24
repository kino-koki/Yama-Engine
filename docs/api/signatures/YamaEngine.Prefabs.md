# 签名倒排索引 · `YamaEngine.Prefabs`

> 44 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 44 |
| 不同成员名 | 42 |
| 涉及类型 | 6 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AddNestedPrefab` | `PrefabSystem` | `SceneObject AddNestedPrefab(SceneObject parent, string childPrefabGuid, Vector3 localPosition)` | `YamaEngine/Prefabs/PrefabSystem.cs` | 241 |
| `AddVariantOverride` | `PrefabSystem` | `void AddVariantOverride(string variantGuid, string propertyPath, object value)` | `YamaEngine/Prefabs/PrefabSystem.cs` | 287 |
| `BaseColor` | `PrefabObject` | `Vector3Record BaseColor` | `YamaEngine/Prefabs/PrefabSystem.cs` | 30 |
| `CastShadow` | `PrefabObject` | `bool CastShadow` | `YamaEngine/Prefabs/PrefabSystem.cs` | 33 |
| `Children` | `PrefabObject` | `List<PrefabObject> Children` | `YamaEngine/Prefabs/PrefabSystem.cs` | 36 |
| `CreateVariant` | `PrefabSystem` | `PrefabAsset CreateVariant(string parentPrefabGuid, string variantAssetPath, string variantName)` | `YamaEngine/Prefabs/PrefabSystem.cs` | 256 |
| `From` | `struct` | `static Vector3Record From(Vector3 value)` | `YamaEngine/Prefabs/PrefabSystem.cs` | 60 |
| `From` | `struct` | `static QuaternionRecord From(Quaternion value)` | `YamaEngine/Prefabs/PrefabSystem.cs` | 67 |
| `GetInstances` | `PrefabSystem` | `IReadOnlyList<PrefabInstanceData> GetInstances(string prefabGuid)` | `YamaEngine/Prefabs/PrefabSystem.cs` | 229 |
| `Guid` | `PrefabAsset` | `string Guid` | `YamaEngine/Prefabs/PrefabSystem.cs` | 11 |
| `Identity` | `struct` | `static QuaternionRecord Identity` | `YamaEngine/Prefabs/PrefabSystem.cs` | 66 |
| `InstanceId` | `PrefabInstanceData` | `System.Guid InstanceId` | `YamaEngine/Prefabs/PrefabSystem.cs` | 53 |
| `InstantiatePrefab` | `PrefabSystem` | `SceneObject InstantiatePrefab(string guid, Vector3 position)` | `YamaEngine/Prefabs/PrefabSystem.cs` | 121 |
| `InstantiatePrefabTracked` | `PrefabSystem` | `SceneObject InstantiatePrefabTracked(string guid, Vector3 position)` | `YamaEngine/Prefabs/PrefabSystem.cs` | 141 |
| `IsVisible` | `PrefabObject` | `bool IsVisible` | `YamaEngine/Prefabs/PrefabSystem.cs` | 23 |
| `Layer` | `PrefabObject` | `int Layer` | `YamaEngine/Prefabs/PrefabSystem.cs` | 24 |
| `MaterialAssetPath` | `PrefabObject` | `string MaterialAssetPath` | `YamaEngine/Prefabs/PrefabSystem.cs` | 29 |
| `MeshAssetPath` | `PrefabObject` | `string MeshAssetPath` | `YamaEngine/Prefabs/PrefabSystem.cs` | 28 |
| `Metallic` | `PrefabObject` | `float Metallic` | `YamaEngine/Prefabs/PrefabSystem.cs` | 31 |
| `Name` | `PrefabAsset` | `string Name` | `YamaEngine/Prefabs/PrefabSystem.cs` | 12 |
| `Name` | `PrefabObject` | `string Name` | `YamaEngine/Prefabs/PrefabSystem.cs` | 22 |
| `One` | `struct` | `static Vector3Record One` | `YamaEngine/Prefabs/PrefabSystem.cs` | 59 |
| `Overrides` | `PrefabInstanceData` | `List<PrefabOverride> Overrides` | `YamaEngine/Prefabs/PrefabSystem.cs` | 52 |
| `ParentPrefabGuid` | `PrefabAsset` | `string? ParentPrefabGuid` | `YamaEngine/Prefabs/PrefabSystem.cs` | 15 |
| `Position` | `PrefabObject` | `Vector3Record Position` | `YamaEngine/Prefabs/PrefabSystem.cs` | 25 |
| `PrefabSystem` | `PrefabSystem` | `PrefabSystem(string projectRoot, AssetDatabase assets)` | `YamaEngine/Prefabs/PrefabSystem.cs` | 86 |
| `PropagatePrefabChanges` | `PrefabSystem` | `int PropagatePrefabChanges(string prefabGuid)` | `YamaEngine/Prefabs/PrefabSystem.cs` | 197 |
| `PropertyPath` | `PrefabOverride` | `string PropertyPath` | `YamaEngine/Prefabs/PrefabSystem.cs` | 43 |
| `ReceiveShadow` | `PrefabObject` | `bool ReceiveShadow` | `YamaEngine/Prefabs/PrefabSystem.cs` | 34 |
| `RecordOverride` | `PrefabSystem` | `void RecordOverride(System.Guid instanceId, string propertyPath, object value)` | `YamaEngine/Prefabs/PrefabSystem.cs` | 155 |
| `ResolvePrefab` | `PrefabSystem` | `PrefabAsset? ResolvePrefab(string guid)` | `YamaEngine/Prefabs/PrefabSystem.cs` | 310 |
| `RevertOverride` | `PrefabSystem` | `void RevertOverride(System.Guid instanceId, string propertyPath)` | `YamaEngine/Prefabs/PrefabSystem.cs` | 175 |
| `Root` | `PrefabAsset` | `PrefabObject Root` | `YamaEngine/Prefabs/PrefabSystem.cs` | 13 |
| `Rotation` | `PrefabObject` | `QuaternionRecord Rotation` | `YamaEngine/Prefabs/PrefabSystem.cs` | 26 |
| `Roughness` | `PrefabObject` | `float Roughness` | `YamaEngine/Prefabs/PrefabSystem.cs` | 32 |
| `SavePrefab` | `PrefabSystem` | `PrefabAsset SavePrefab(SceneObject source, string assetPath)` | `YamaEngine/Prefabs/PrefabSystem.cs` | 92 |
| `Scale` | `PrefabObject` | `Vector3Record Scale` | `YamaEngine/Prefabs/PrefabSystem.cs` | 27 |
| `SerializedValue` | `PrefabOverride` | `string SerializedValue` | `YamaEngine/Prefabs/PrefabSystem.cs` | 45 |
| `SourcePrefabGuid` | `PrefabInstanceData` | `string SourcePrefabGuid` | `YamaEngine/Prefabs/PrefabSystem.cs` | 51 |
| `ToQuaternion` | `struct` | `Quaternion ToQuaternion()` | `YamaEngine/Prefabs/PrefabSystem.cs` | 68 |
| `ToVector3` | `struct` | `Vector3 ToVector3()` | `YamaEngine/Prefabs/PrefabSystem.cs` | 61 |
| `VariantOverrides` | `PrefabAsset` | `List<PrefabOverride> VariantOverrides` | `YamaEngine/Prefabs/PrefabSystem.cs` | 17 |
| `Version` | `PrefabAsset` | `int Version` | `YamaEngine/Prefabs/PrefabSystem.cs` | 10 |
| `Zero` | `struct` | `static Vector3Record Zero` | `YamaEngine/Prefabs/PrefabSystem.cs` | 58 |
