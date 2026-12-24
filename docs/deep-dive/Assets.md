# 深度说明 · Assets

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 34 |
| 类型声明 | 300 |
| 公开/受保护成员 | 1714 |
| 源码行数 | 30588 |
| 命名空间 | 2 |
| 外部 using 命名空间 | 25 |
| 平均成员/类型 | 5.71 |

---

## 结构画像

本组共 300 个类型声明，类型形态分布：`class` 230、`enum` 35、`struct` 22、`record` 7、`interface` 6。
公开/受保护成员 1714 个，平均每个类型 5.71 个。
命名空间分布：`YamaEngine.Assets` 174、`YamaEngine.Assets.Importers` 126。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Assets/InterchangeSystem.cs` | 3143 | 50 | 215 |
| `YamaEngine/Assets/Importers/glTFImporter.cs` | 2304 | 31 | 183 |
| `YamaEngine/Assets/Importers/TextureImporter.cs` | 1933 | 10 | 34 |
| `YamaEngine/Assets/AssetCooker.cs` | 1891 | 26 | 119 |
| `YamaEngine/Assets/Importers/UsdImporter.cs` | 1654 | 8 | 38 |
| `YamaEngine/Assets/Importers/FbxImporter.cs` | 1594 | 2 | 74 |
| `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 1298 | 9 | 84 |
| `YamaEngine/Assets/Importers/AnimationImporter.cs` | 1256 | 6 | 27 |
| `YamaEngine/Assets/Importers/AudioImporter.cs` | 1237 | 7 | 28 |
| `YamaEngine/Assets/glTFImporter.cs` | 1050 | 20 | 117 |
| `YamaEngine/Assets/ResourceLoader.cs` | 998 | 7 | 85 |
| `YamaEngine/Assets/Importers/AlembicImporter.cs` | 970 | 7 | 31 |
| `YamaEngine/Assets/Importers/PLYImporter.cs` | 949 | 9 | 28 |
| `YamaEngine/Assets/ObjImporter.cs` | 928 | 5 | 77 |
| `YamaEngine/Assets/Importers/OBJImporter.cs` | 878 | 4 | 21 |
| `YamaEngine/Assets/EngineContent.cs` | 871 | 12 | 54 |
| `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 778 | 5 | 51 |
| `YamaEngine/Assets/FileSystem.cs` | 740 | 3 | 24 |
| `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 716 | 8 | 27 |
| `YamaEngine/Assets/AssetDatabase.cs` | 710 | 8 | 112 |
| `YamaEngine/Assets/Importers/AssetImportManager.cs` | 643 | 9 | 46 |
| `YamaEngine/Assets/Importers/STLImporter.cs` | 619 | 7 | 19 |
| `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 603 | 4 | 23 |
| `YamaEngine/Assets/FBXTextImporter.cs` | 557 | 3 | 6 |
| `YamaEngine/Assets/Importers/InterchangeScene.cs` | 533 | 9 | 75 |
| `YamaEngine/Assets/MeshImporterBridge.cs` | 416 | 4 | 19 |
| `YamaEngine/Assets/AssetImportPipelineV2.cs` | 263 | 12 | 30 |
| `YamaEngine/Assets/ScriptComponent.cs` | 247 | 3 | 19 |
| `YamaEngine/Assets/AssetDependencyGraph.cs` | 232 | 6 | 10 |
| `YamaEngine/Assets/MaterialImporterBridge.cs` | 177 | 1 | 3 |
| `YamaEngine/Assets/ModelToMeshConverter.cs` | 164 | 1 | 2 |
| `YamaEngine/Assets/ObjectAnimatorComponent.cs` | 93 | 1 | 11 |
| `YamaEngine/Assets/ObjectAnimationClip.cs` | 92 | 2 | 12 |
| `YamaEngine/Assets/AssetMeta.cs` | 51 | 1 | 10 |

## 行数最高的十个文件

- `YamaEngine/Assets/InterchangeSystem.cs` — 3143 行
- `YamaEngine/Assets/Importers/glTFImporter.cs` — 2304 行
- `YamaEngine/Assets/Importers/TextureImporter.cs` — 1933 行
- `YamaEngine/Assets/AssetCooker.cs` — 1891 行
- `YamaEngine/Assets/Importers/UsdImporter.cs` — 1654 行
- `YamaEngine/Assets/Importers/FbxImporter.cs` — 1594 行
- `YamaEngine/Assets/AssetDatabaseAdvanced.cs` — 1298 行
- `YamaEngine/Assets/Importers/AnimationImporter.cs` — 1256 行
- `YamaEngine/Assets/Importers/AudioImporter.cs` — 1237 行
- `YamaEngine/Assets/glTFImporter.cs` — 1050 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 291 |
| `System.IO` | 264 |
| `System.Numerics` | 233 |
| `System.Text` | 167 |
| `System.Text.Json` | 143 |
| `System.Linq` | 134 |
| `System.Threading.Tasks` | 102 |
| `System.Threading` | 95 |
| `System.Globalization` | 82 |
| `System.Security.Cryptography` | 55 |
| `YamaEngine.Modeling` | 51 |
| `YamaEngine.RHI` | 49 |
| `YamaEngine.Audio` | 40 |
| `YamaEngine.Rendering` | 38 |
| `System.Collections.Concurrent` | 28 |
| `YamaEngine.Materials` | 26 |
| `System.Text.Json.Serialization` | 9 |
| `YamaEngine.Scenes` | 8 |
| `System.IO.Compression` | 8 |
| `System.Runtime.InteropServices` | 7 |
| `YamaEngine.Prefabs` | 6 |
| `System.Xml` | 6 |
| `Microsoft.CodeAnalysis.CSharp.Scripting` | 3 |
| `Microsoft.CodeAnalysis.Scripting` | 3 |
| `YamaEngine.Input` | 3 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Assets.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `CookTargetPlatform` | `enum` | 0 | `YamaEngine/Assets/AssetCooker.cs` | 36 |
| `TextureCompressionFormat` | `enum` | 0 | `YamaEngine/Assets/AssetCooker.cs` | 56 |
| `VertexCompressionLevel` | `enum` | 0 | `YamaEngine/Assets/AssetCooker.cs` | 88 |
| `AudioCodecFormat` | `enum` | 0 | `YamaEngine/Assets/AssetCooker.cs` | 101 |
| `TextureCookSettings` | `class` | 9 | `YamaEngine/Assets/AssetCooker.cs` | 120 |
| `MeshCookSettings` | `class` | 9 | `YamaEngine/Assets/AssetCooker.cs` | 145 |
| `AudioCookSettings` | `class` | 7 | `YamaEngine/Assets/AssetCooker.cs` | 170 |
| `AnimationCookSettings` | `class` | 6 | `YamaEngine/Assets/AssetCooker.cs` | 191 |
| `MaterialCookSettings` | `class` | 5 | `YamaEngine/Assets/AssetCooker.cs` | 210 |
| `CookPlatformConfig` | `class` | 10 | `YamaEngine/Assets/AssetCooker.cs` | 228 |
| `AssetCookResult` | `class` | 11 | `YamaEngine/Assets/AssetCooker.cs` | 351 |
| `CookReport` | `class` | 13 | `YamaEngine/Assets/AssetCooker.cs` | 381 |
| `TextureCooker` | `class` | 5 | `YamaEngine/Assets/AssetCooker.cs` | 432 |
| `MeshCooker` | `class` | 3 | `YamaEngine/Assets/AssetCooker.cs` | 659 |
| `AudioCooker` | `class` | 1 | `YamaEngine/Assets/AssetCooker.cs` | 898 |
| `AnimationCooker` | `class` | 1 | `YamaEngine/Assets/AssetCooker.cs` | 1045 |
| `MaterialCooker` | `class` | 1 | `YamaEngine/Assets/AssetCooker.cs` | 1172 |
| `AssetDependencySerializer` | `class` | 3 | `YamaEngine/Assets/AssetCooker.cs` | 1296 |
| `DependencyManifest` | `class` | 4 | `YamaEngine/Assets/AssetCooker.cs` | 1360 |
| `DependencyNodeEntry` | `class` | 3 | `YamaEngine/Assets/AssetCooker.cs` | 1373 |
| `DependencyEdgeEntry` | `class` | 2 | `YamaEngine/Assets/AssetCooker.cs` | 1384 |
| `MissingRefEntry` | `class` | 3 | `YamaEngine/Assets/AssetCooker.cs` | 1393 |
| `PlatformAssetPathMapper` | `class` | 5 | `YamaEngine/Assets/AssetCooker.cs` | 1415 |
| `AssetSigner` | `class` | 5 | `YamaEngine/Assets/AssetCooker.cs` | 1522 |
| `AssetSignature` | `class` | 6 | `YamaEngine/Assets/AssetCooker.cs` | 1636 |
| `AssetCooker` | `class` | 7 | `YamaEngine/Assets/AssetCooker.cs` | 1667 |
| `AssetType` | `enum` | 0 | `YamaEngine/Assets/AssetDatabase.cs` | 13 |
| `AssetMetadata` | `class` | 11 | `YamaEngine/Assets/AssetDatabase.cs` | 36 |
| `SceneObject` | `class` | 36 | `YamaEngine/Assets/AssetDatabase.cs` | 56 |
| `IAssetComponent` | `interface` | 0 | `YamaEngine/Assets/AssetDatabase.cs` | 190 |
| `CameraComponent` | `class` | 10 | `YamaEngine/Assets/AssetDatabase.cs` | 196 |
| `LightComponent` | `class` | 10 | `YamaEngine/Assets/AssetDatabase.cs` | 235 |
| `RigidbodyComponent` | `class` | 6 | `YamaEngine/Assets/AssetDatabase.cs` | 262 |
| `AssetDatabase` | `class` | 39 | `YamaEngine/Assets/AssetDatabase.cs` | 274 |
| `AssetEntry` | `class` | 17 | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 39 |
| `IAssetImporter` | `interface` | 0 | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 110 |
| `AssetImportResult` | `class` | 4 | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 126 |
| `ImportQueue` | `class` | 9 | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 148 |
| `ImportTask` | `class` | 5 | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 262 |
| `AssetManifest` | `class` | 4 | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 278 |
| `AssetManifestSerializerContext` | `class` | 0 | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 298 |
| `GlobalAssetDatabase` | `class` | 40 | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 308 |
| `GenericAssetImporter` | `class` | 5 | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 1250 |
| `AssetDependencyGraph` | `class` | 7 | `YamaEngine/Assets/AssetDependencyGraph.cs` | 6 |
| `AssetDependencyGraphOptions` | `class` | 3 | `YamaEngine/Assets/AssetDependencyGraph.cs` | 208 |
| `AssetDependencyNode` | `record` | 0 | `YamaEngine/Assets/AssetDependencyGraph.cs` | 215 |
| `AssetDependencyEdge` | `record` | 0 | `YamaEngine/Assets/AssetDependencyGraph.cs` | 217 |
| `AssetMissingReference` | `record` | 0 | `YamaEngine/Assets/AssetDependencyGraph.cs` | 219 |
| `AssetDependencyNodeType` | `enum` | 0 | `YamaEngine/Assets/AssetDependencyGraph.cs` | 221 |
| `struct` | `record` | 2 | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 11 |
| `AssetImportInput` | `record` | 0 | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 17 |
| `AssetImportArtifact` | `record` | 0 | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 18 |
| `IAssetImporterV2` | `interface` | 0 | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 20 |
| `AssetImportContext` | `class` | 7 | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 27 |
| `TextAssetImporterV2` | `class` | 3 | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 59 |
| `AssetHash` | `class` | 2 | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 77 |
| `AssetDependencyGraphV2` | `class` | 4 | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 95 |
| `IncrementalImportDatabase` | `class` | 3 | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 139 |
| `AssetImportPipelineV2` | `class` | 5 | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 169 |
| `ContentCatalogEntry` | `record` | 0 | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 213 |
| `ContentCatalogBuilderV2` | `class` | 4 | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 215 |
| `AssetMeta` | `class` | 10 | `YamaEngine/Assets/AssetMeta.cs` | 5 |
| `EngineBuiltinShaders` | `class` | 1 | `YamaEngine/Assets/EngineContent.cs` | 26 |
| `VSInput` | `struct` | 0 | `YamaEngine/Assets/EngineContent.cs` | 41 |
| `VSOutput` | `struct` | 1 | `YamaEngine/Assets/EngineContent.cs` | 49 |
| `PSInput` | `struct` | 1 | `YamaEngine/Assets/EngineContent.cs` | 95 |
| `VSInput` | `struct` | 0 | `YamaEngine/Assets/EngineContent.cs` | 130 |
| `VSOutput` | `struct` | 2 | `YamaEngine/Assets/EngineContent.cs` | 135 |
| `EngineBuiltinTextures` | `class` | 6 | `YamaEngine/Assets/EngineContent.cs` | 184 |
| `DefaultMaterial` | `class` | 14 | `YamaEngine/Assets/EngineContent.cs` | 305 |
| `ProceduralVertex` | `struct` | 6 | `YamaEngine/Assets/EngineContent.cs` | 369 |
| `ProceduralMesh` | `class` | 7 | `YamaEngine/Assets/EngineContent.cs` | 390 |
| `EngineBuiltinGeometry` | `class` | 4 | `YamaEngine/Assets/EngineContent.cs` | 454 |
| `EngineContent` | `class` | 12 | `YamaEngine/Assets/EngineContent.cs` | 722 |
| `OBJImporter` | `class` | 1 | `YamaEngine/Assets/FBXTextImporter.cs` | 27 |
| `FbxStubImporter` | `class` | 0 | `YamaEngine/Assets/FBXTextImporter.cs` | 500 |
| `FbxImportResult` | `class` | 5 | `YamaEngine/Assets/FBXTextImporter.cs` | 503 |
| `MountType` | `enum` | 0 | `YamaEngine/Assets/FileSystem.cs` | 22 |
| `MountPoint` | `class` | 6 | `YamaEngine/Assets/FileSystem.cs` | 35 |
| `VFileSystem` | `class` | 18 | `YamaEngine/Assets/FileSystem.cs` | 82 |
| `AbcImportOptions` | `class` | 12 | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 36 |
| `AbcSchemaType` | `enum` | 0 | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 80 |
| `AbcObjectNode` | `class` | 6 | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 101 |
| `AbcTimeSample` | `class` | 3 | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 112 |
| `AbcMeshSample` | `class` | 5 | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 124 |
| `AlembicImporter` | `class` | 3 | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 142 |
| `AlembicImporterAdapter` | `class` | 2 | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 958 |
| `AnimationImportOptions` | `class` | 11 | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 38 |
| `AnimationSplitRange` | `class` | 4 | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 75 |
| `AnimationFormat` | `enum` | 0 | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 88 |
| `BvhNode` | `class` | 7 | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 102 |
| `AnimationImporter` | `class` | 3 | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 121 |
| `AnimationImporterAdapter` | `class` | 2 | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 1244 |
| `ImportResultStatus` | `enum` | 0 | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 29 |
| `ImportResult` | `class` | 9 | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 39 |
| `ImportTaskState` | `enum` | 0 | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 74 |
| `ImportTask` | `class` | 8 | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 84 |
| `IAssetImporter` | `interface` | 0 | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 138 |
| `FbxImporterAdapter` | `class` | 2 | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 152 |
| `UsdImporterAdapter` | `class` | 2 | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 164 |
| `AssetImportManager` | `class` | 22 | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 188 |
| `ImportManagerStats` | `class` | 3 | `YamaEngine/Assets/Importers/AssetImportManager.cs` | 632 |
| `AudioFormat` | `enum` | 0 | `YamaEngine/Assets/Importers/AudioImporter.cs` | 33 |
| `ImportedAudio` | `class` | 15 | `YamaEngine/Assets/Importers/AudioImporter.cs` | 52 |
| `AudioImportOptions` | `class` | 10 | `YamaEngine/Assets/Importers/AudioImporter.cs` | 105 |
| `ResampleQuality` | `enum` | 0 | `YamaEngine/Assets/Importers/AudioImporter.cs` | 139 |
| `NormalizeMode` | `enum` | 0 | `YamaEngine/Assets/Importers/AudioImporter.cs` | 149 |
| `AudioCompression` | `enum` | 0 | `YamaEngine/Assets/Importers/AudioImporter.cs` | 157 |
| `AudioImporter` | `class` | 3 | `YamaEngine/Assets/Importers/AudioImporter.cs` | 174 |
| `FbxBinaryNode` | `class` | 4 | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 33 |
| `FbxBinaryProperty` | `class` | 5 | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 54 |
| `FbxBinaryTypeCodes` | `class` | 21 | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 80 |
| `FbxBinaryParser` | `class` | 9 | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 115 |
| `XzStream` | `class` | 12 | `YamaEngine/Assets/Importers/FbxBinaryParser.cs` | 746 |
| `FbxImporter` | `class` | 73 | `YamaEngine/Assets/Importers/FbxImporter.cs` | 18 |
| `FbxImporterFactory` | `class` | 1 | `YamaEngine/Assets/Importers/FbxImporter.cs` | 1585 |
| `InterchangeScene` | `class` | 10 | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 28 |
| `InterchangeNode` | `class` | 11 | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 88 |
| `InterchangeMesh` | `class` | 12 | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 145 |
| `InterchangeVertexWeight` | `struct` | 8 | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 191 |
| `InterchangeMaterial` | `class` | 16 | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 242 |
| `InterchangeBone` | `class` | 8 | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 300 |
| `InterchangeAnimationClip` | `class` | 5 | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 332 |
| `InterchangeBoneTrack` | `class` | 4 | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 357 |
| `InterchangeSceneBridge` | `class` | 1 | `YamaEngine/Assets/Importers/InterchangeScene.cs` | 383 |
| `LODLevel` | `enum` | 0 | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 30 |
| `SimplificationConfig` | `class` | 7 | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 47 |
| `MeshSimplifier` | `class` | 13 | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 79 |
| `MeshSimplifierFactory` | `class` | 3 | `YamaEngine/Assets/Importers/MeshSimplifier.cs` | 578 |
| `ObjImportOptions` | `class` | 9 | `YamaEngine/Assets/Importers/OBJImporter.cs` | 33 |
| `ObjFace` | `struct` | 7 | `YamaEngine/Assets/Importers/OBJImporter.cs` | 74 |
| `OBJImporter` | `class` | 3 | `YamaEngine/Assets/Importers/OBJImporter.cs` | 94 |
| `OBJImporterAdapter` | `class` | 2 | `YamaEngine/Assets/Importers/OBJImporter.cs` | 866 |
| `PlyImportOptions` | `class` | 6 | `YamaEngine/Assets/Importers/PLYImporter.cs` | 31 |
| `PlyFormat` | `enum` | 0 | `YamaEngine/Assets/Importers/PLYImporter.cs` | 57 |
| `PlyDataType` | `enum` | 0 | `YamaEngine/Assets/Importers/PLYImporter.cs` | 65 |
| `PlyProperty` | `class` | 5 | `YamaEngine/Assets/Importers/PLYImporter.cs` | 83 |
| `PlyElement` | `class` | 3 | `YamaEngine/Assets/Importers/PLYImporter.cs` | 94 |
| `PlyVertex` | `struct` | 8 | `YamaEngine/Assets/Importers/PLYImporter.cs` | 102 |
| `PlyFace` | `struct` | 1 | `YamaEngine/Assets/Importers/PLYImporter.cs` | 115 |
| `PLYImporter` | `class` | 3 | `YamaEngine/Assets/Importers/PLYImporter.cs` | 128 |
| `PLYImporterAdapter` | `class` | 2 | `YamaEngine/Assets/Importers/PLYImporter.cs` | 937 |
| `StlImportOptions` | `class` | 7 | `YamaEngine/Assets/Importers/STLImporter.cs` | 27 |
| `StlUVGenerationMode` | `enum` | 0 | `YamaEngine/Assets/Importers/STLImporter.cs` | 52 |
| `StlUnitType` | `enum` | 0 | `YamaEngine/Assets/Importers/STLImporter.cs` | 63 |
| `StlTriangle` | `struct` | 5 | `YamaEngine/Assets/Importers/STLImporter.cs` | 76 |
| `STLImporter` | `class` | 3 | `YamaEngine/Assets/Importers/STLImporter.cs` | 93 |
| `Vector3EqualityComparer` | `class` | 2 | `YamaEngine/Assets/Importers/STLImporter.cs` | 581 |
| `STLImporterAdapter` | `class` | 2 | `YamaEngine/Assets/Importers/STLImporter.cs` | 607 |
| `ImportedTexture` | `class` | 18 | `YamaEngine/Assets/Importers/TextureImporter.cs` | 43 |
| `TextureImportOptions` | `class` | 13 | `YamaEngine/Assets/Importers/TextureImporter.cs` | 105 |
| `TextureColorSpace` | `enum` | 0 | `YamaEngine/Assets/Importers/TextureImporter.cs` | 148 |
| `TextureType` | `enum` | 0 | `YamaEngine/Assets/Importers/TextureImporter.cs` | 155 |
| `MipmapFilter` | `enum` | 0 | `YamaEngine/Assets/Importers/TextureImporter.cs` | 167 |
| `TextureResizeMode` | `enum` | 0 | `YamaEngine/Assets/Importers/TextureImporter.cs` | 177 |
| `TextureCompression` | `enum` | 0 | `YamaEngine/Assets/Importers/TextureImporter.cs` | 186 |
| `AlphaHandling` | `enum` | 0 | `YamaEngine/Assets/Importers/TextureImporter.cs` | 202 |
| `ImageFormat` | `enum` | 0 | `YamaEngine/Assets/Importers/TextureImporter.cs` | 215 |
| `TextureImporter` | `class` | 3 | `YamaEngine/Assets/Importers/TextureImporter.cs` | 239 |
| `UsdCrateHeader` | `struct` | 3 | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 28 |
| `UsdCrateSectionType` | `enum` | 0 | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 43 |
| `UsdCrateSection` | `struct` | 3 | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 59 |
| `UsdCrateData` | `class` | 7 | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 77 |
| `UsdCrateField` | `class` | 4 | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 102 |
| `UsdCrateSpec` | `class` | 3 | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 117 |
| `UsdCrateFieldIndex` | `struct` | 2 | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 130 |
| `UsdCrateParser` | `class` | 5 | `YamaEngine/Assets/Importers/UsdCrateParser.cs` | 146 |
| `UsdImporter` | `class` | 3 | `YamaEngine/Assets/Importers/UsdImporter.cs` | 39 |
| `UsdAdvancedImportOptions` | `class` | 13 | `YamaEngine/Assets/Importers/UsdImporter.cs` | 247 |
| `UsdPrimType` | `enum` | 0 | `YamaEngine/Assets/Importers/UsdImporter.cs` | 294 |
| `UsdInterpolation` | `enum` | 0 | `YamaEngine/Assets/Importers/UsdImporter.cs` | 318 |
| `UsdPrimNode` | `class` | 11 | `YamaEngine/Assets/Importers/UsdImporter.cs` | 332 |
| `UsdAttribute` | `class` | 6 | `YamaEngine/Assets/Importers/UsdImporter.cs` | 348 |
| `USDImporterAdvanced` | `class` | 3 | `YamaEngine/Assets/Importers/UsdImporter.cs` | 367 |
| `USDImporterAdvancedAdapter` | `class` | 2 | `YamaEngine/Assets/Importers/UsdImporter.cs` | 1642 |
| `GltfImportOptions` | `class` | 15 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 37 |
| `GltfDocument` | `class` | 19 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 96 |
| `GltfAsset` | `class` | 4 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 119 |
| `GltfScene` | `class` | 2 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 127 |
| `GltfNode` | `class` | 11 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 133 |
| `GltfMesh` | `class` | 3 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 148 |
| `GltfPrimitive` | `class` | 6 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 155 |
| `GltfMorphTarget` | `class` | 1 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 165 |
| `GltfMaterial` | `class` | 12 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 170 |
| `GltfPbrMetallicRoughness` | `class` | 5 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 186 |
| `GltfPbrSpecularGlossiness` | `class` | 5 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 195 |
| `GltfTextureInfo` | `class` | 5 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 204 |
| `GltfTexture` | `class` | 4 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 213 |
| `GltfImage` | `class` | 4 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 221 |
| `GltfSampler` | `class` | 5 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 229 |
| `GltfBuffer` | `class` | 4 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 238 |
| `GltfBufferView` | `class` | 6 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 246 |
| `GltfAccessor` | `class` | 9 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 256 |
| `GltfSkin` | `class` | 4 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 269 |
| `GltfAnimation` | `class` | 3 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 277 |
| `GltfAnimationChannel` | `class` | 2 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 284 |
| `GltfAnimationTarget` | `class` | 2 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 290 |
| `GltfAnimationSampler` | `class` | 3 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 296 |
| `GltfCamera` | `class` | 4 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 303 |
| `GltfCameraPerspective` | `class` | 4 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 311 |
| `GltfCameraOrthographic` | `class` | 4 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 319 |
| `GltfConstants` | `class` | 26 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 331 |
| `GlbHeader` | `struct` | 3 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 401 |
| `GlbChunk` | `struct` | 3 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 409 |
| `GlTFImporter` | `class` | 3 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 424 |
| `GlTFImporterAdapter` | `class` | 2 | `YamaEngine/Assets/Importers/glTFImporter.cs` | 2292 |
| `InterchangeAssetType` | `enum` | 0 | `YamaEngine/Assets/InterchangeSystem.cs` | 60 |
| `InterchangeUpAxis` | `enum` | 0 | `YamaEngine/Assets/InterchangeSystem.cs` | 91 |
| `InterchangeCoordSystem` | `enum` | 0 | `YamaEngine/Assets/InterchangeSystem.cs` | 100 |
| `InterchangeSourceNode` | `class` | 7 | `YamaEngine/Assets/InterchangeSystem.cs` | 112 |
| `InterchangeBaseNode` | `class` | 9 | `YamaEngine/Assets/InterchangeSystem.cs` | 157 |
| `InterchangeBaseNodeContainer` | `class` | 11 | `YamaEngine/Assets/InterchangeSystem.cs` | 193 |
| `InterchangeSceneNode` | `class` | 7 | `YamaEngine/Assets/InterchangeSystem.cs` | 294 |
| `InterchangeMeshNode` | `class` | 10 | `YamaEngine/Assets/InterchangeSystem.cs` | 321 |
| `InterchangeBoneWeight` | `struct` | 3 | `YamaEngine/Assets/InterchangeSystem.cs` | 348 |
| `InterchangeMaterialNode` | `class` | 11 | `YamaEngine/Assets/InterchangeSystem.cs` | 362 |
| `Slots` | `class` | 6 | `YamaEngine/Assets/InterchangeSystem.cs` | 390 |
| `InterchangeTextureNode` | `class` | 6 | `YamaEngine/Assets/InterchangeSystem.cs` | 406 |
| `InterchangeAnimationTrack` | `class` | 4 | `YamaEngine/Assets/InterchangeSystem.cs` | 426 |
| `InterchangeAnimationNode` | `class` | 4 | `YamaEngine/Assets/InterchangeSystem.cs` | 442 |
| `InterchangeSkeletonNode` | `class` | 2 | `YamaEngine/Assets/InterchangeSystem.cs` | 459 |
| `InterchangeBone` | `class` | 5 | `YamaEngine/Assets/InterchangeSystem.cs` | 469 |
| `InterchangePipelineBase` | `class` | 4 | `YamaEngine/Assets/InterchangeSystem.cs` | 494 |
| `AxisTransformPipeline` | `class` | 4 | `YamaEngine/Assets/InterchangeSystem.cs` | 516 |
| `MeshPipeline` | `class` | 10 | `YamaEngine/Assets/InterchangeSystem.cs` | 593 |
| `MaterialPipeline` | `class` | 4 | `YamaEngine/Assets/InterchangeSystem.cs` | 726 |
| `OptimizationPipeline` | `class` | 5 | `YamaEngine/Assets/InterchangeSystem.cs` | 795 |
| `BakePipeline` | `class` | 2 | `YamaEngine/Assets/InterchangeSystem.cs` | 1210 |
| `IInterchangeSourceParser` | `interface` | 0 | `YamaEngine/Assets/InterchangeSystem.cs` | 1272 |
| `FBXSourceParser` | `class` | 2 | `YamaEngine/Assets/InterchangeSystem.cs` | 1286 |
| `USDSourceParser` | `class` | 2 | `YamaEngine/Assets/InterchangeSystem.cs` | 1311 |
| `OBJSourceParser` | `class` | 4 | `YamaEngine/Assets/InterchangeSystem.cs` | 1336 |
| `GlTFSourceParser` | `class` | 2 | `YamaEngine/Assets/InterchangeSystem.cs` | 1637 |
| `GenericImageParser` | `class` | 2 | `YamaEngine/Assets/InterchangeSystem.cs` | 2160 |
| `InterchangeFactoryResult` | `class` | 3 | `YamaEngine/Assets/InterchangeSystem.cs` | 2282 |
| `IInterchangeFactory` | `interface` | 0 | `YamaEngine/Assets/InterchangeSystem.cs` | 2296 |
| `MeshFactory` | `class` | 3 | `YamaEngine/Assets/InterchangeSystem.cs` | 2313 |
| `MaterialFactory` | `class` | 3 | `YamaEngine/Assets/InterchangeSystem.cs` | 2364 |
| `TextureFactory` | `class` | 3 | `YamaEngine/Assets/InterchangeSystem.cs` | 2407 |
| `AnimationFactory` | `class` | 3 | `YamaEngine/Assets/InterchangeSystem.cs` | 2453 |
| `SkeletonFactory` | `class` | 3 | `YamaEngine/Assets/InterchangeSystem.cs` | 2497 |
| `MaterialAsset` | `class` | 11 | `YamaEngine/Assets/InterchangeSystem.cs` | 2542 |
| `TextureAsset` | `class` | 6 | `YamaEngine/Assets/InterchangeSystem.cs` | 2558 |
| `AnimationClipAsset` | `class` | 4 | `YamaEngine/Assets/InterchangeSystem.cs` | 2569 |
| `Track` | `class` | 4 | `YamaEngine/Assets/InterchangeSystem.cs` | 2576 |
| `SkeletonAsset` | `class` | 2 | `YamaEngine/Assets/InterchangeSystem.cs` | 2586 |
| `Bone` | `class` | 5 | `YamaEngine/Assets/InterchangeSystem.cs` | 2591 |
| `InterchangeJobType` | `enum` | 0 | `YamaEngine/Assets/InterchangeSystem.cs` | 2609 |
| `InterchangeJobState` | `enum` | 0 | `YamaEngine/Assets/InterchangeSystem.cs` | 2618 |
| `InterchangeJob` | `class` | 11 | `YamaEngine/Assets/InterchangeSystem.cs` | 2636 |
| `InterchangeJobManager` | `class` | 15 | `YamaEngine/Assets/InterchangeSystem.cs` | 2669 |
| `InterchangeSettings` | `class` | 8 | `YamaEngine/Assets/InterchangeSystem.cs` | 2900 |
| `InterchangeTranslator` | `class` | 2 | `YamaEngine/Assets/InterchangeSystem.cs` | 2962 |
| `InterchangeDebugger` | `class` | 1 | `YamaEngine/Assets/InterchangeSystem.cs` | 3037 |
| `MatrixDecomposer` | `class` | 1 | `YamaEngine/Assets/InterchangeSystem.cs` | 3095 |
| `InterchangeNodeExtensions` | `class` | 1 | `YamaEngine/Assets/InterchangeSystem.cs` | 3127 |
| `MaterialImporterBridge` | `class` | 3 | `YamaEngine/Assets/MaterialImporterBridge.cs` | 23 |
| `AABB` | `struct` | 6 | `YamaEngine/Assets/MeshImporterBridge.cs` | 25 |
| `SubMeshRange` | `struct` | 4 | `YamaEngine/Assets/MeshImporterBridge.cs` | 66 |
| `ImportedMeshData` | `class` | 5 | `YamaEngine/Assets/MeshImporterBridge.cs` | 88 |
| `MeshImporterBridge` | `class` | 4 | `YamaEngine/Assets/MeshImporterBridge.cs` | 114 |
| `ModelToMeshConverter` | `class` | 2 | `YamaEngine/Assets/ModelToMeshConverter.cs` | 12 |
| `ObjFaceVertex` | `struct` | 9 | `YamaEngine/Assets/ObjImporter.cs` | 25 |
| `ObjObject` | `class` | 10 | `YamaEngine/Assets/ObjImporter.cs` | 56 |
| `ObjMaterial` | `class` | 41 | `YamaEngine/Assets/ObjImporter.cs` | 96 |
| `LoadedObjModel` | `class` | 6 | `YamaEngine/Assets/ObjImporter.cs` | 230 |
| `ObjLoader` | `class` | 11 | `YamaEngine/Assets/ObjImporter.cs` | 301 |
| `ObjectKeyframe` | `class` | 6 | `YamaEngine/Assets/ObjectAnimationClip.cs` | 15 |
| `ObjectAnimationClip` | `class` | 6 | `YamaEngine/Assets/ObjectAnimationClip.cs` | 37 |
| `ObjectAnimatorComponent` | `class` | 11 | `YamaEngine/Assets/ObjectAnimatorComponent.cs` | 14 |
| `ResourceRequest` | `class` | 11 | `YamaEngine/Assets/ResourceLoader.cs` | 29 |
| `ResourceCache` | `class` | 15 | `YamaEngine/Assets/ResourceLoader.cs` | 82 |
| `LoadedTexture` | `class` | 9 | `YamaEngine/Assets/ResourceLoader.cs` | 269 |
| `LoadedShader` | `class` | 5 | `YamaEngine/Assets/ResourceLoader.cs` | 317 |
| `LoadedAudio` | `class` | 8 | `YamaEngine/Assets/ResourceLoader.cs` | 347 |
| `LoadedModel` | `class` | 16 | `YamaEngine/Assets/ResourceLoader.cs` | 390 |
| `ResourceLoader` | `class` | 21 | `YamaEngine/Assets/ResourceLoader.cs` | 456 |
| `ScriptGlobals` | `class` | 4 | `YamaEngine/Assets/ScriptComponent.cs` | 19 |
| `ScriptInput` | `class` | 2 | `YamaEngine/Assets/ScriptComponent.cs` | 37 |
| `ScriptComponent` | `class` | 13 | `YamaEngine/Assets/ScriptComponent.cs` | 69 |
| `GlbHeader` | `struct` | 5 | `YamaEngine/Assets/glTFImporter.cs` | 25 |
| `GlbChunk` | `struct` | 5 | `YamaEngine/Assets/glTFImporter.cs` | 56 |
| `GlTFModel` | `class` | 12 | `YamaEngine/Assets/glTFImporter.cs` | 78 |
| `GlTFAsset` | `class` | 3 | `YamaEngine/Assets/glTFImporter.cs` | 94 |
| `GlTFScene` | `class` | 2 | `YamaEngine/Assets/glTFImporter.cs` | 101 |
| `GlTFNode` | `class` | 9 | `YamaEngine/Assets/glTFImporter.cs` | 107 |
| `GlTFMesh` | `class` | 3 | `YamaEngine/Assets/glTFImporter.cs` | 120 |
| `GlTFPrimitive` | `class` | 4 | `YamaEngine/Assets/glTFImporter.cs` | 127 |
| `GlTFAccessor` | `class` | 15 | `YamaEngine/Assets/glTFImporter.cs` | 135 |
| `GlTFBufferView` | `class` | 5 | `YamaEngine/Assets/glTFImporter.cs` | 183 |
| `GlTFBuffer` | `class` | 2 | `YamaEngine/Assets/glTFImporter.cs` | 192 |
| `GlTFMaterial` | `class` | 9 | `YamaEngine/Assets/glTFImporter.cs` | 202 |
| `GlTFPBRMetallicRoughness` | `class` | 5 | `YamaEngine/Assets/glTFImporter.cs` | 215 |
| `GlTFTextureInfo` | `class` | 2 | `YamaEngine/Assets/glTFImporter.cs` | 224 |
| `GlTFTexture` | `class` | 3 | `YamaEngine/Assets/glTFImporter.cs` | 230 |
| `GlTFImage` | `class` | 4 | `YamaEngine/Assets/glTFImporter.cs` | 237 |
| `ModelSubMesh` | `class` | 12 | `YamaEngine/Assets/glTFImporter.cs` | 252 |
| `LoadedMaterial` | `class` | 11 | `YamaEngine/Assets/glTFImporter.cs` | 299 |
| `LoadedNode` | `class` | 5 | `YamaEngine/Assets/glTFImporter.cs` | 341 |
| `GlTFLoader` | `class` | 1 | `YamaEngine/Assets/glTFImporter.cs` | 357 |
