# API 参考 · DCC

> 源码目录 `DCC` 下 7 个 C# 文件、61 个类型声明、388 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 7 |
| 类型声明 | 61 |
| 公开/受保护成员 | 388 |
| 带 XML/行注释的类型 | 7 |
| 源码行数（含注释与空行） | 5831 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.DCC` — 61 个类型

## 类型与成员

### 源文件 `YamaEngine/DCC/BlenderPythonPlugin.cs`

该文件 1044 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.IO`, `System.Text`

#### `YamaEngine.DCC.BlenderPythonPlugin`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DCC/BlenderPythonPlugin.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.DCC`
- 源码注释摘要：summary> / Blender Python 插件生成器。 / 生成可直接安装到 Blender 3.x/4.x 的 Python 插件源码。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PluginName` | 46 | summary>插件名称。</summary> |
| `string PluginId` | 48 | summary>插件 ID。</summary> |
| `string Author` | 50 | summary>作者。</summary> |
| `string Version` | 52 | summary>版本号。</summary> |
| `string Description` | 54 | summary>描述。</summary> |
| `string WebSocketHost` | 56 | summary>WebSocket 主机地址。</summary> |
| `string ExportDirectory` | 58 | summary>默认导出目录。</summary> |
| `string GenerateSourceCode()` | 64 | summary> |
| `void GenerateToFile(string outputPath)` | 86 | summary> |
| `string InstallToBlenderAddons(string blenderAddonsDir)` | 97 | summary> |

### 源文件 `YamaEngine/DCC/DCCBridge.cs`

该文件 1964 行；下列 9 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Numerics`, `System.Runtime.InteropServices`, `System.Text`, `System.Threading.Tasks`

#### `YamaEngine.DCC.DCCApplication`

- 类别：`public enum`
- 声明位置：`YamaEngine/DCC/DCCBridge.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DCC`

#### `YamaEngine.DCC.DCCTransform`

- 类别：`public struct`
- 声明位置：`YamaEngine/DCC/DCCBridge.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 29 |  |
| `Quaternion Rotation` | 30 |  |
| `Vector3 Scale` | 31 |  |
| `Matrix4x4 Matrix` | 33 |  |
| `static DCCTransform Identity` | 43 |  |

#### `YamaEngine.DCC.DCCVertex`

- 类别：`public class`
- 声明位置：`YamaEngine/DCC/DCCBridge.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 53 |  |
| `Vector3 Normal` | 54 |  |
| `Vector4 Tangent` | 55 |  |
| `Vector2 UV0` | 56 |  |
| `Vector2 UV1` | 57 |  |
| `Vector2 UV2` | 58 |  |
| `Vector4 Color` | 59 |  |
| `int MaterialIndex` | 60 |  |

#### `YamaEngine.DCC.DCCMeshData`

- 类别：`public class`
- 声明位置：`YamaEngine/DCC/DCCBridge.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 65 |  |
| `List<DCCVertex> Vertices = new()` | 66 |  |
| `List<int> Indices = new()` | 67 |  |
| `List<string> MaterialNames = new()` | 68 |  |
| `List<Vector3> MaterialColors = new()` | 69 |  |
| `DCCTransform Transform` | 70 |  |
| `YamaEngine.Assets.AABB Bounds` | 71 |  |
| `bool HasNormals` | 72 |  |
| `bool HasTangents` | 73 |  |
| `bool HasUVs` | 74 |  |
| `bool HasVertexColors` | 75 |  |
| `int TriangleCount` | 76 |  |
| `int VertexCount` | 77 |  |
| `static DCCMeshData CreateBox(float size = 1f)` | 79 |  |
| `static DCCMeshData CreateSphere(float radius = 0.5f, int segments = 24)` | 145 |  |
| `static DCCMeshData CreatePlane(float size = 10f, int subdivisions = 10)` | 196 |  |
| `static DCCMeshData CreateCylinder(float radius = 0.5f, float height = 2f, int segments = 16)` | 242 |  |
| `static DCCMeshData CreateTorus(float majorRadius = 1f, float minorRadius = 0.3f, int majorSegments = 32, int minorSegments = 16)` | 341 |  |

#### `YamaEngine.DCC.DCCMaterialData`

- 类别：`public class`
- 声明位置：`YamaEngine/DCC/DCCBridge.cs:400`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DCCMaterialData()` | 402 |  |
| `string Name = string.Empty` | 406 |  |
| `Vector3 BaseColor` | 407 |  |
| `float Metallic` | 408 |  |
| `float Roughness` | 409 |  |
| `float Specular` | 410 |  |
| `float Emissive` | 411 |  |
| `float Opacity = 1f` | 412 |  |
| `string DiffuseMapPath = string.Empty` | 413 |  |
| `string NormalMapPath = string.Empty` | 414 |  |
| `string RoughnessMapPath = string.Empty` | 415 |  |
| `string MetallicMapPath = string.Empty` | 416 |  |
| `string EmissiveMapPath = string.Empty` | 417 |  |
| `string AOMapPath = string.Empty` | 418 |  |
| `string OpacityMapPath = string.Empty` | 419 |  |
| `Vector2 Tiling = new(1, 1)` | 420 |  |
| `Vector2 Offset = new(0, 0)` | 421 |  |
| `static DCCMaterialData Default` | 423 |  |

#### `YamaEngine.DCC.DCCLightData`

- 类别：`public class`
- 声明位置：`YamaEngine/DCC/DCCBridge.cs:434`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DCCLightData()` | 436 |  |
| `string Name = string.Empty` | 440 |  |
| `string Type = "directional"` | 441 |  |
| `Vector3 Position` | 442 |  |
| `Quaternion Rotation` | 443 |  |
| `Vector3 Color = Vector3.One` | 444 |  |
| `float Intensity = 1f` | 445 |  |
| `float Range = 10f` | 446 |  |
| `float InnerConeAngle = 30f` | 447 |  |
| `float OuterConeAngle = 45f` | 448 |  |
| `bool CastsShadow = true` | 449 |  |
| `float ShadowBias = 0.005f` | 450 |  |
| `float ShadowSoftness = 1f` | 451 |  |

#### `YamaEngine.DCC.DCCCameraData`

- 类别：`public class`
- 声明位置：`YamaEngine/DCC/DCCBridge.cs:454`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DCCCameraData()` | 456 |  |
| `string Name = string.Empty` | 460 |  |
| `Vector3 Position` | 461 |  |
| `Quaternion Rotation` | 462 |  |
| `float FieldOfView = 70f` | 463 |  |
| `float FOV` | 464 |  |
| `float AspectRatio = 1.77777f` | 469 |  |
| `float NearClip = 0.1f` | 470 |  |
| `float FarClip = 1000f` | 471 |  |
| `float Aperture = 16f` | 472 |  |
| `float FocusDistance = 10f` | 473 |  |

#### `YamaEngine.DCC.DCCSceneData`

- 类别：`public class`
- 声明位置：`YamaEngine/DCC/DCCBridge.cs:476`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DCCSceneData()` | 478 |  |
| `string Name = string.Empty` | 482 |  |
| `string SourceFile = string.Empty` | 483 |  |
| `DCCApplication SourceApplication` | 484 |  |
| `List<DCCMeshData> Meshes = new()` | 485 |  |
| `List<DCCMaterialData> Materials = new()` | 486 |  |
| `List<DCCLightData> Lights = new()` | 487 |  |
| `List<DCCCameraData> Cameras = new()` | 488 |  |
| `DCCTransform RootTransform` | 489 |  |
| `Vector3 UpAxis = new(0, 1, 0)` | 490 |  |
| `float UnitScale = 1f` | 491 |  |
| `int TotalTriangles` | 493 |  |
| `int TotalVertices` | 503 |  |

#### `YamaEngine.DCC.DCCBridge`

- 类别：`public class`
- 声明位置：`YamaEngine/DCC/DCCBridge.cs:514`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：43
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<string, DCCSceneData>? OnSceneImported` | 519 |  |
| `event Action<DCCApplication, string>? OnApplicationLaunched` | 520 |  |
| `event Action<string>? OnLogMessage` | 521 |  |
| `IReadOnlyDictionary<DCCApplication, string> ApplicationPaths` | 523 |  |
| `DCCBridge()` | 525 |  |
| `void SetApplicationPath(DCCApplication app, string path)` | 545 |  |
| `string GetApplicationName(DCCApplication app)` | 551 |  |
| `bool IsApplicationAvailable(DCCApplication app)` | 556 |  |
| `bool LaunchApplication(DCCApplication app, string fileToOpen = null)` | 611 |  |
| `DCCSceneData ImportScene(string filePath)` | 640 |  |
| `bool ExportScene(string filePath, DCCSceneData scene)` | 1076 |  |
| `bool SendToBlender(DCCSceneData scene, bool launchBlender = true)` | 1181 |  |
| `bool SendToMaya(DCCSceneData scene)` | 1207 |  |
| `bool SendToMax(DCCSceneData scene)` | 1234 |  |
| `List<string> GetSupportedImportFormats()` | 1261 |  |
| `List<string> GetSupportedExportFormats()` | 1278 |  |
| `const uint ASSIMP_CALCTANGENTS = 0x00000004` | 1327 |  |
| `const uint ASSIMP_JOINVERTICES = 0x00000002` | 1328 |  |
| `const uint ASSIMP_TRIANGULATE = 0x00000020` | 1329 |  |
| `const uint ASSIMP_GENNORMALS = 0x00000040` | 1330 |  |
| `const uint ASSIMP_GEN_SMOOTH_NORMALS = 0x00000100` | 1331 |  |
| `const uint ASSIMP_PRETRANSFORM_VERTICES = 0x00001000` | 1332 |  |
| `const uint ASSIMP_LIMITBONEWEIGHTS = 0x00000080` | 1333 |  |
| `const uint ASSIMP_VALIDATEDS = 0x00000200` | 1334 |  |
| `const uint ASSIMP_IMPROVECACHELOCALITY = 0x00000400` | 1335 |  |
| `const uint ASSIMP_FIXINFACINGNORMALS = 0x00000800` | 1336 |  |
| `const uint ASSIMP_SORTBYPTYPE = 0x00000001` | 1337 |  |
| `const uint ASSIMP_FINDINVALIDDATA = 0x00002000` | 1338 |  |
| `const uint ASSIMP_GENUVCOORDS = 0x00004000` | 1339 |  |
| `const uint ASSIMP_FLIPUVS = 0x00008000` | 1340 |  |
| `const uint ASSIMP_FLIPWINDINGORDER = 0x00010000` | 1341 |  |
| `const uint ASSIMP_DEBONE = 0x00020000` | 1342 |  |
| `const uint ASSIMP_SPLITLARGE = 0x00040000` | 1343 |  |
| `DCCSceneData ImportWithAssimp(string filePath, bool calculateTangents = true, bool triangulate = true, bool genSmoothNormals = true)` | 1350 | summary> |
| `LiveLinkServer LiveLink` | 1679 |  |
| `bool StartLiveLink(int port = 18888)` | 1685 | summary> |
| `void StopLiveLink()` | 1711 | summary> |
| `void RequestBlenderScene()` | 1732 | summary> |
| `void SelectInBlender(string objectName)` | 1740 | summary> |
| `DCCSceneData SmartImport(string filePath)` | 1753 | summary> |
| `List<DCCSceneData> ImportDirectory(string directory, bool recursive = false, string[] extensions = null)` | 1808 | summary> |
| `List<DCCMeshData> GenerateLODs(DCCMeshData original, int levels = 4, float ratio = 0.5f)` | 1853 | summary> |
| `DCCMeshData MergeMeshes(List<DCCMeshData> meshes)` | 1914 | summary> |

### 源文件 `YamaEngine/DCC/DccConnectorCatalog.cs`

该文件 50 行；下列 4 个类型声明。

#### `YamaEngine.DCC.DccConnectorCatalog`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DCC/DccConnectorCatalog.cs:3`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<DccConnectorDescriptor> Connectors` | 5 |  |
| `DccCorePolicy CorePolicy` | 6 |  |
| `static DccConnectorCatalog CreateDefault()` | 8 |  |

#### `YamaEngine.DCC.DccConnectorDescriptor`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/DCC/DccConnectorCatalog.cs:33`
- 继承/泛型尾缀：`(`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DCC`

#### `YamaEngine.DCC.DccCorePolicy`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DCC/DccConnectorCatalog.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PolicyName` | 40 |  |
| `bool RequiresSelfDevelopedRuntimeCore` | 41 |  |
| `bool AllowsExternalAuthoringTools` | 42 |  |

#### `YamaEngine.DCC.DccIntegrationBoundary`

- 类别：`public enum`
- 声明位置：`YamaEngine/DCC/DccConnectorCatalog.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DCC`

### 源文件 `YamaEngine/DCC/GlTFImporter.cs`

该文件 967 行；下列 40 个类型声明。
文件级 using（4）：`System.Text.Json`, `System.Text.Json.Serialization`, `YamaEngine.Assets`, `YamaEngine.Assets.Importers`

#### `YamaEngine.DCC.GlTFImportConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool ImportGeometry` | 21 |  |
| `bool ImportMaterials` | 22 |  |
| `bool ImportTextures` | 23 |  |
| `bool ImportAnimations` | 24 |  |
| `bool ImportSkins` | 25 |  |
| `bool ImportCameras` | 26 |  |
| `bool ImportLights` | 27 |  |
| `bool ImportMorphTargets` | 28 |  |
| `bool GenerateTangents` | 29 |  |
| `bool FlipUVs` | 30 |  |
| `float ScaleFactor` | 31 |  |

#### `YamaEngine.DCC.GlTFRoot`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GlTFAsset? Asset` | 40 |  |
| `int? Scene` | 41 |  |
| `GlTFScene[]? Scenes` | 42 |  |
| `GlTFNode[]? Nodes` | 43 |  |
| `GlTFMesh[]? Meshes` | 44 |  |
| `GlTFAccessor[]? Accessors` | 45 |  |
| `GlTFBufferView[]? BufferViews` | 46 |  |
| `GlTFBuffer[]? Buffers` | 47 |  |
| `GlTFMaterial[]? Materials` | 48 |  |
| `GlTFTexture[]? Textures` | 49 |  |
| `GlTFImage[]? Images` | 50 |  |
| `GlTFSampler[]? Samplers` | 51 |  |
| `GlTFSkin[]? Skins` | 52 |  |
| `GlTFAnimation[]? Animations` | 53 |  |
| `GlTFCamera[]? Cameras` | 54 |  |
| `Dictionary<string, JsonElement>? ExtensionData` | 56 |  |

#### `YamaEngine.DCC.GlTFAsset`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Version` | 61 |  |
| `string? Generator` | 62 |  |
| `string? Copyright` | 63 |  |
| `string? MinVersion` | 64 |  |

#### `YamaEngine.DCC.GlTFScene`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Name` | 69 |  |
| `int[]? Nodes` | 70 |  |

#### `YamaEngine.DCC.GlTFNode`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Name` | 75 |  |
| `int? Mesh` | 76 |  |
| `int? Skin` | 77 |  |
| `int? Camera` | 78 |  |
| `int[]? Children` | 79 |  |
| `float[]? Matrix` | 80 |  |
| `float[]? Translation` | 81 |  |
| `float[]? Rotation` | 82 |  |
| `float[]? Scale` | 83 |  |
| `float[]? Weights` | 84 |  |

#### `YamaEngine.DCC.GlTFMesh`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Name` | 89 |  |
| `GlTFPrimitive[]? Primitives` | 90 |  |
| `float[]? Weights` | 91 |  |

#### `YamaEngine.DCC.GlTFPrimitive`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, int>? Attributes` | 96 |  |
| `int? Indices` | 97 |  |
| `int? Material` | 98 |  |
| `int Mode` | 99 |  |
| `GlTFMorphTarget[]? Targets` | 100 |  |

#### `YamaEngine.DCC.GlTFMorphTarget`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, int>? Attributes` | 105 |  |

#### `YamaEngine.DCC.GlTFComponentType`

- 类别：`internal enum`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DCC`

#### `YamaEngine.DCC.GlTFAccessorType`

- 类别：`internal enum`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:118`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.DCC`

#### `YamaEngine.DCC.GlTFAccessor`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int? BufferView` | 125 |  |
| `int ByteOffset` | 126 |  |
| `int ComponentType` | 127 |  |
| `int Count` | 128 |  |
| `string? Type` | 129 |  |
| `bool Normalized` | 130 |  |
| `float[]? Min` | 131 |  |
| `float[]? Max` | 132 |  |
| `GlTFSparse? Sparse` | 133 |  |

#### `YamaEngine.DCC.GlTFSparse`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:136`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 138 |  |
| `GlTFSparseIndices? Indices` | 139 |  |
| `GlTFSparseValues? Values` | 140 |  |

#### `YamaEngine.DCC.GlTFSparseIndices`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:143`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int? BufferView` | 145 |  |
| `int ByteOffset` | 146 |  |
| `int ComponentType` | 147 |  |

#### `YamaEngine.DCC.GlTFSparseValues`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:150`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int? BufferView` | 152 |  |
| `int ByteOffset` | 153 |  |

#### `YamaEngine.DCC.GlTFBufferView`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:156`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int? Buffer` | 158 |  |
| `int ByteOffset` | 159 |  |
| `int ByteLength` | 160 |  |
| `int? ByteStride` | 161 |  |
| `int? Target` | 162 |  |

#### `YamaEngine.DCC.GlTFBuffer`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:165`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ByteLength` | 167 |  |
| `string? Uri` | 168 |  |

#### `YamaEngine.DCC.GlTFMaterial`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:171`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Name` | 173 |  |
| `GlTFPbrMetallicRoughness? PbrMetallicRoughness` | 174 |  |
| `GlTFNormalTextureInfo? NormalTexture` | 175 |  |
| `GlTFOcclusionTextureInfo? OcclusionTexture` | 176 |  |
| `GlTFTextureInfo? EmissiveTexture` | 177 |  |
| `float[]? EmissiveFactor` | 178 |  |
| `string? AlphaMode` | 179 |  |
| `float AlphaCutoff` | 180 |  |
| `bool DoubleSided` | 181 |  |

#### `YamaEngine.DCC.GlTFPbrMetallicRoughness`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:184`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float[]? BaseColorFactor` | 186 |  |
| `GlTFTextureInfo? BaseColorTexture` | 187 |  |
| `float MetallicFactor` | 188 |  |
| `float RoughnessFactor` | 189 |  |
| `GlTFTextureInfo? MetallicRoughnessTexture` | 190 |  |

#### `YamaEngine.DCC.GlTFTextureInfo`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:193`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index` | 195 |  |
| `int TexCoord` | 196 |  |

#### `YamaEngine.DCC.GlTFNormalTextureInfo`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:199`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index` | 201 |  |
| `int TexCoord` | 202 |  |
| `float Scale` | 203 |  |

#### `YamaEngine.DCC.GlTFOcclusionTextureInfo`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:206`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index` | 208 |  |
| `int TexCoord` | 209 |  |
| `float Strength` | 210 |  |

#### `YamaEngine.DCC.GlTFTexture`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:213`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int? Source` | 215 |  |
| `int? Sampler` | 216 |  |

#### `YamaEngine.DCC.GlTFImage`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:219`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Uri` | 221 |  |
| `string? MimeType` | 222 |  |
| `int? BufferView` | 223 |  |

#### `YamaEngine.DCC.GlTFSampler`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:226`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int? MagFilter` | 228 |  |
| `int? MinFilter` | 229 |  |
| `int? WrapS` | 230 |  |
| `int? WrapT` | 231 |  |

#### `YamaEngine.DCC.GlTFSkin`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:234`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Name` | 236 |  |
| `int? InverseBindMatrices` | 237 |  |
| `int[]? Joints` | 238 |  |
| `int? Skeleton` | 239 |  |

#### `YamaEngine.DCC.GlTFAnimation`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:242`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Name` | 244 |  |
| `GlTFAnimationChannel[]? Channels` | 245 |  |
| `GlTFAnimationSampler[]? Samplers` | 246 |  |

#### `YamaEngine.DCC.GlTFAnimationChannel`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:249`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Sampler` | 251 |  |
| `GlTFAnimationTarget? Target` | 252 |  |

#### `YamaEngine.DCC.GlTFAnimationTarget`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:255`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int? Node` | 257 |  |
| `string? Path` | 258 |  |

#### `YamaEngine.DCC.GlTFAnimationSampler`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:261`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Input` | 263 |  |
| `int Output` | 264 |  |
| `string? Interpolation` | 265 |  |

#### `YamaEngine.DCC.GlTFCamera`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:268`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Name` | 270 |  |
| `string? Type` | 271 |  |
| `GlTFPerspectiveCamera? Perspective` | 272 |  |
| `GlTFOrthographicCamera? Orthographic` | 273 |  |

#### `YamaEngine.DCC.GlTFPerspectiveCamera`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:276`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float? AspectRatio` | 278 |  |
| `float YFov` | 279 |  |
| `float ZFar` | 280 |  |
| `float ZNear` | 281 |  |

#### `YamaEngine.DCC.GlTFOrthographicCamera`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:284`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float XMag` | 286 |  |
| `float YMag` | 287 |  |
| `float ZFar` | 288 |  |
| `float ZNear` | 289 |  |

#### `YamaEngine.DCC.GlTFAccessorData`

- 类别：`internal struct`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:296`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float[] FloatData` | 298 |  |
| `int[] IntData` | 299 |  |
| `int ComponentsPerElement` | 300 |  |
| `int Count` | 301 |  |

#### `YamaEngine.DCC.GlTFImportMesh`

- 类别：`public struct`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:308`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 310 |  |
| `int[] Indices` | 311 |  |
| `float[] Positions` | 312 |  |
| `float[] Normals` | 313 |  |
| `float[] Tangents` | 314 |  |
| `float[] UV0` | 315 |  |
| `float[] UV1` | 316 |  |
| `float[] Colors` | 317 |  |
| `float[] Joints` | 318 |  |
| `float[] Weights` | 319 |  |
| `int MaterialIndex` | 320 |  |
| `int PrimitiveMode` | 321 |  |

#### `YamaEngine.DCC.GlTFImportMaterial`

- 类别：`public struct`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:324`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 326 |  |
| `float[] BaseColorFactor` | 327 |  |
| `int BaseColorTextureIndex` | 328 |  |
| `float MetallicFactor` | 329 |  |
| `float RoughnessFactor` | 330 |  |
| `int MetallicRoughnessTextureIndex` | 331 |  |
| `int NormalTextureIndex` | 332 |  |
| `int OcclusionTextureIndex` | 333 |  |
| `float[] EmissiveFactor` | 334 |  |
| `int EmissiveTextureIndex` | 335 |  |
| `string AlphaMode` | 336 |  |
| `float AlphaCutoff` | 337 |  |
| `bool DoubleSided` | 338 |  |

#### `YamaEngine.DCC.GlTFImportNode`

- 类别：`public struct`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:341`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 343 |  |
| `int? MeshIndex` | 344 |  |
| `int? SkinIndex` | 345 |  |
| `int? CameraIndex` | 346 |  |
| `int[] Children` | 347 |  |
| `float[] LocalMatrix` | 348 |  |

#### `YamaEngine.DCC.GlTFImportAnimation`

- 类别：`public struct`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:351`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 353 |  |
| `GlTFImportChannel[] Channels` | 354 |  |

#### `YamaEngine.DCC.GlTFImportChannel`

- 类别：`public struct`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:357`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NodeIndex` | 359 |  |
| `string TargetPath` | 360 |  |
| `float[] KeyframeTimes` | 361 |  |
| `float[] KeyframeValues` | 362 |  |
| `string Interpolation` | 363 |  |

#### `YamaEngine.DCC.GlTFImportSkin`

- 类别：`public struct`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:366`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 368 |  |
| `int[] JointIndices` | 369 |  |
| `float[] InverseBindMatrices` | 370 |  |

#### `YamaEngine.DCC.GlTFImporter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DCC/GlTFImporter.cs:377`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeScene? Scene` | 389 |  |
| `GlTFImporter(string filePath, GlTFImportConfig? config = null)` | 417 |  |
| `bool Import()` | 423 |  |
| `string[] GetMessages()` | 443 |  |

### 源文件 `YamaEngine/DCC/GlTFSceneExtensions.cs`

该文件 202 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Assets.Importers`

#### `YamaEngine.DCC.GlTFSceneExtensions`

- 类别：`internal static class`
- 声明位置：`YamaEngine/DCC/GlTFSceneExtensions.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.DCC`
- 源码注释摘要：summary> / InterchangeScene 的 glTF 导入扩展方法。 / 将 GlTFImport* 中间数据转换并填充到 InterchangeScene 的

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void SetImportMeshes(this InterchangeScene scene, GlTFImportMesh[] meshes)` | 15 |  |
| `static void SetImportMaterials(this InterchangeScene scene, GlTFImportMaterial[] materials)` | 32 |  |
| `static void SetImportAnimations(this InterchangeScene scene, GlTFImportAnimation[] animations)` | 56 |  |
| `static void SetImportSkins(this InterchangeScene scene, GlTFImportSkin[] skins)` | 88 |  |
| `static void SetImportNodes(this InterchangeScene scene, GlTFImportNode[] nodes, int[] rootNodes)` | 105 |  |

### 源文件 `YamaEngine/DCC/LiveLinkServer.cs`

该文件 835 行；下列 5 个类型声明。
文件级 using（10）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Net`, `System.Net.Sockets`, `System.Numerics`, `System.Text`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.DCC.LiveLinkServer`

- 类别：`public class`
- 声明位置：`YamaEngine/DCC/LiveLinkServer.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.DCC`
- 源码注释摘要：summary> / WebSocket 风格的 TCP 实时同步服务器 / 在编辑器端运行,接收 Blender 发送的场景更新

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<string>? OnLogMessage` | 40 |  |
| `event Action<DCCSceneData>? OnSceneReceived` | 41 |  |
| `event Action<string[]>? OnSelectionReceived` | 42 |  |
| `event Action<string, Matrix4x4>? OnTransformReceived` | 43 |  |
| `event Action<LiveLinkAnimationFrame>? OnAnimationFrameReceived` | 44 |  |
| `event Action<TimeSyncResult>? OnTimeSyncCompleted` | 45 |  |
| `event Action? OnClientConnected` | 46 |  |
| `event Action? OnClientDisconnected` | 47 |  |
| `bool IsConnected` | 49 |  |
| `bool IsRunning` | 50 |  |
| `string ClientAddress` | 51 |  |
| `double RoundTripTimeMs` | 53 | summary>最近一次时间同步的往返延迟 (毫秒)。</summary> |
| `double ClockOffsetMs` | 55 | summary>时钟偏移 (毫秒), DCC 时间 = 引擎时间 + 偏移。</summary> |
| `LiveLinkServer(int port = 18888, int udpPort = 18889)` | 57 |  |
| `bool Start()` | 63 |  |
| `void Stop()` | 91 |  |
| `void SendCommand(string type, object? payload = null)` | 545 |  |
| `void RequestScene()` | 570 |  |
| `void SelectObject(string name)` | 571 |  |
| `void SetActiveObject(string name)` | 572 |  |
| `void SendUdp(string host, int port, string type, object? payload = null)` | 640 | summary>通过 UDP 发送数据 (用于高频命令, 无可靠保证)。</summary> |
| `void PlayAnimation(string clipName, float startTime = 0f)` | 709 | summary>发送动画播放控制命令到 DCC。</summary> |
| `void StopAnimation()` | 711 |  |
| `void SetAnimationTime(float time)` | 712 |  |
| `void RequestTimeSync()` | 719 | summary>发起时间同步请求 (测量 RTT 和时钟偏移)。</summary> |
| `long GetSyncedDccTimeMs()` | 765 | summary>获取同步后的 DCC 当前时间 (毫秒)。</summary> |
| `double GetSyncedDccTimeSeconds()` | 771 | summary>获取同步后的 DCC 当前时间 (秒)。</summary> |
| `List<string> GetSupportedFormats()` | 773 |  |

#### `YamaEngine.DCC.LiveLinkMessage`

- 类别：`public class`
- 声明位置：`YamaEngine/DCC/LiveLinkServer.cs:791`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.DCC`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Type` | 793 |  |
| `object? Payload` | 794 |  |

#### `YamaEngine.DCC.LiveLinkAnimationFrame`

- 类别：`public class`
- 声明位置：`YamaEngine/DCC/LiveLinkServer.cs:798`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.DCC`
- 源码注释摘要：summary>LiveLink 动画帧数据: 包含骨骼变换和变形目标权重。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FrameTime` | 801 | summary>帧时间 (秒)。</summary> |
| `int FrameIndex` | 803 | summary>帧索引。</summary> |
| `float Fps` | 805 | summary>帧率 (FPS)。</summary> |
| `List<LiveLinkBoneTransform> BoneTransforms` | 807 | summary>骨骼变换列表。</summary> |
| `Dictionary<string, float> MorphTargetWeights` | 809 | summary>变形目标 (Morph Target) 权重。</summary> |

#### `YamaEngine.DCC.LiveLinkBoneTransform`

- 类别：`public struct`
- 声明位置：`YamaEngine/DCC/LiveLinkServer.cs:813`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.DCC`
- 源码注释摘要：summary>单个骨骼的变换数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string BoneName` | 815 |  |
| `Vector3 Position` | 816 |  |
| `Quaternion Rotation` | 817 |  |
| `Vector3 Scale` | 818 |  |
| `readonly Matrix4x4 ToMatrix()` | 820 |  |

#### `YamaEngine.DCC.TimeSyncResult`

- 类别：`public class`
- 声明位置：`YamaEngine/DCC/LiveLinkServer.cs:827`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.DCC`
- 源码注释摘要：summary>时间同步结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long SyncId` | 829 |  |
| `double RoundTripTimeMs` | 830 |  |
| `double ClockOffsetMs` | 831 |  |
| `long EngineTimeMs` | 832 |  |
| `long DccTimeMs` | 833 |  |

### 源文件 `YamaEngine/DCC/MayaPythonPlugin.cs`

该文件 769 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.IO`, `System.Text`

#### `YamaEngine.DCC.MayaPythonPlugin`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/DCC/MayaPythonPlugin.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.DCC`
- 源码注释摘要：summary> / Maya Python 插件生成器。 / 生成可直接安装到 Autodesk Maya 2022+ 的 Python 插件源码。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PluginName` | 48 | summary>插件名称。</summary> |
| `string PluginId` | 50 | summary>插件 ID。</summary> |
| `string Author` | 52 | summary>作者。</summary> |
| `string Version` | 54 | summary>版本号。</summary> |
| `string Description` | 56 | summary>描述。</summary> |
| `string TcpHost` | 58 | summary>LiveLink 服务器 IP 地址。</summary> |
| `int TcpPort` | 60 | summary>LiveLink 服务器 TCP 端口。</summary> |
| `string ExportDirectory` | 62 | summary>默认导出目录。</summary> |
| `string GenerateSourceCode()` | 68 | summary> |
| `void GenerateToFile(string outputPath)` | 90 | summary> |
| `string InstallToMayaScripts(string mayaScriptsDir)` | 101 | summary> |

