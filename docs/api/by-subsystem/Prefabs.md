# API 参考 · Prefabs

> 源码目录 `Prefabs` 下 1 个 C# 文件、7 个类型声明、44 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 1 |
| 类型声明 | 7 |
| 公开/受保护成员 | 44 |
| 带 XML/行注释的类型 | 2 |
| 源码行数（含注释与空行） | 563 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Prefabs` — 7 个类型

## 类型与成员

### 源文件 `YamaEngine/Prefabs/PrefabSystem.cs`

该文件 563 行；下列 7 个类型声明。
文件级 using（4）：`System.Linq`, `System.Numerics`, `System.Text.Json`, `YamaEngine.Assets`

#### `YamaEngine.Prefabs.PrefabAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Prefabs/PrefabSystem.cs:8`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Prefabs`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 10 |  |
| `string Guid` | 11 |  |
| `string Name` | 12 |  |
| `PrefabObject Root` | 13 |  |
| `string? ParentPrefabGuid` | 15 | summary>父预制体 GUID。若非空, 则此预制体为变体 (Variant), 继承父预制体并叠加自身覆盖。</summary> |
| `List<PrefabOverride> VariantOverrides` | 17 | summary>变体覆盖列表 (仅当 ParentPrefabGuid 非空时使用)。</summary> |

#### `YamaEngine.Prefabs.PrefabObject`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Prefabs/PrefabSystem.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Prefabs`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 22 |  |
| `bool IsVisible` | 23 |  |
| `int Layer` | 24 |  |
| `Vector3Record Position` | 25 |  |
| `QuaternionRecord Rotation` | 26 |  |
| `Vector3Record Scale` | 27 |  |
| `string MeshAssetPath` | 28 |  |
| `string MaterialAssetPath` | 29 |  |
| `Vector3Record BaseColor` | 30 |  |
| `float Metallic` | 31 |  |
| `float Roughness` | 32 |  |
| `bool CastShadow` | 33 |  |
| `bool ReceiveShadow` | 34 |  |
| `List<PrefabObject> Children` | 36 | summary>子对象列表 (支持嵌套预制体)。</summary> |

#### `YamaEngine.Prefabs.PrefabOverride`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Prefabs/PrefabSystem.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Prefabs`
- 源码注释摘要：summary>预制体属性覆盖: 记录被修改的属性路径和值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PropertyPath` | 43 | summary>属性路径, 格式 "Root.Child[0].Position"。</summary> |
| `string SerializedValue` | 45 | summary>序列化后的属性值 (JSON)。</summary> |

#### `YamaEngine.Prefabs.PrefabInstanceData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Prefabs/PrefabSystem.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Prefabs`
- 源码注释摘要：summary>预制体实例数据: 记录源预制体 GUID 和实例级覆盖。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SourcePrefabGuid` | 51 |  |
| `List<PrefabOverride> Overrides` | 52 |  |
| `System.Guid InstanceId` | 53 |  |

#### `YamaEngine.Prefabs.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Prefabs/PrefabSystem.cs:56`
- 继承/泛型尾缀：`Vector3Record(float X, float Y, float Z)`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Prefabs`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3Record Zero` | 58 |  |
| `static Vector3Record One` | 59 |  |
| `static Vector3Record From(Vector3 value)` | 60 |  |
| `Vector3 ToVector3()` | 61 |  |

#### `YamaEngine.Prefabs.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Prefabs/PrefabSystem.cs:64`
- 继承/泛型尾缀：`QuaternionRecord(float X, float Y, float Z, float W)`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Prefabs`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static QuaternionRecord Identity` | 66 |  |
| `static QuaternionRecord From(Quaternion value)` | 67 |  |
| `Quaternion ToQuaternion()` | 68 |  |

#### `YamaEngine.Prefabs.PrefabSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Prefabs/PrefabSystem.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Prefabs`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PrefabSystem(string projectRoot, AssetDatabase assets)` | 86 |  |
| `PrefabAsset SavePrefab(SceneObject source, string assetPath)` | 92 |  |
| `SceneObject InstantiatePrefab(string guid, Vector3 position)` | 121 |  |
| `SceneObject InstantiatePrefabTracked(string guid, Vector3 position)` | 141 | summary>实例化预制体并注册到实例表, 支持后续覆盖传播。</summary> |
| `void RecordOverride(System.Guid instanceId, string propertyPath, object value)` | 155 | summary>记录实例上的属性覆盖 (当用户修改实例属性时调用)。</summary> |
| `void RevertOverride(System.Guid instanceId, string propertyPath)` | 175 | summary>撤销某个属性的覆盖, 恢复为源预制体的值。</summary> |
| `int PropagatePrefabChanges(string prefabGuid)` | 197 | summary> |
| `IReadOnlyList<PrefabInstanceData> GetInstances(string prefabGuid)` | 229 | summary>获取预制体的所有已注册实例。</summary> |
| `SceneObject AddNestedPrefab(SceneObject parent, string childPrefabGuid, Vector3 localPosition)` | 241 | summary>将一个预制体作为子对象嵌套到另一个场景对象中。</summary> |
| `PrefabAsset CreateVariant(string parentPrefabGuid, string variantAssetPath, string variantName)` | 256 | summary> |
| `void AddVariantOverride(string variantGuid, string propertyPath, object value)` | 287 | summary>向变体添加一条覆盖。</summary> |
| `PrefabAsset? ResolvePrefab(string guid)` | 310 | summary> |

