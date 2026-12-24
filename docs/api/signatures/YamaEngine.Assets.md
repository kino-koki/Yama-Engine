# 签名倒排索引 · `YamaEngine.Assets`

> 1009 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 1009 |
| 不同成员名 | 710 |
| 涉及类型 | 144 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `0` | `ObjFaceVertex` | `readonly int TexCoordIndex;   // 1-based, 0 = 未指定` | `YamaEngine/Assets/ObjImporter.cs` | 28 |
| `0` | `ObjFaceVertex` | `readonly int NormalIndex;     // 1-based, 0 = 未指定` | `YamaEngine/Assets/ObjImporter.cs` | 29 |
| `AABB` | `AABB` | `AABB(Vector3 min, Vector3 max)` | `YamaEngine/Assets/MeshImporterBridge.cs` | 38 |
| `Accept` | `IncrementalImportDatabase` | `void Accept(string sourcePath, AssetImportArtifact artifact)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 150 |
| `Accessors` | `GlTFModel` | `List<GlTFAccessor>? Accessors` | `YamaEngine/Assets/glTFImporter.cs` | 85 |
| `ActiveCount` | `ImportQueue` | `int ActiveCount` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 162 |
| `Add` | `ContentCatalogBuilderV2` | `void Add(string address, AssetImportArtifact artifact)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 220 |
| `Add` | `ResourceCache` | `void Add(string key, object resource, ulong sizeBytes = 0)` | `YamaEngine/Assets/ResourceLoader.cs` | 117 |
| `AddDependency` | `GlobalAssetDatabase` | `void AddDependency(Guid assetGuid, Guid dependencyGuid)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 754 |
| `AddKeyframe` | `ObjectAnimationClip` | `void AddKeyframe(float time, Vector3 position, Quaternion rotation, Vector3 scale)` | `YamaEngine/Assets/ObjectAnimationClip.cs` | 45 |
| `AddNode` | `InterchangeBaseNodeContainer` | `void AddNode(InterchangeBaseNode node, string? parentUid = null)` | `YamaEngine/Assets/InterchangeSystem.cs` | 210 |
| `AddObject` | `AssetDatabase` | `SceneObject AddObject(SceneObject obj)` | `YamaEngine/Assets/AssetDatabase.cs` | 520 |
| `AddTags` | `GlobalAssetDatabase` | `void AddTags(Guid guid, params string[] tags)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 905 |
| `AllEntries` | `GlobalAssetDatabase` | `IEnumerable<AssetEntry> AllEntries` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 368 |
| `AllocateArtifactPath` | `AssetImportContext` | `string AllocateArtifactPath(AssetGuid guid, string extension)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 52 |
| `Alpha` | `InterchangeMaterialNode` | `float Alpha = 1f` | `YamaEngine/Assets/InterchangeSystem.cs` | 375 |
| `Alpha` | `MaterialAsset` | `float Alpha = 1f` | `YamaEngine/Assets/InterchangeSystem.cs` | 2550 |
| `AlphaCutoff` | `GlTFMaterial` | `double? AlphaCutoff` | `YamaEngine/Assets/glTFImporter.cs` | 211 |
| `AlphaCutoff` | `InterchangeMaterialNode` | `float AlphaCutoff = 0.5f` | `YamaEngine/Assets/InterchangeSystem.cs` | 377 |
| `AlphaCutoff` | `LoadedMaterial` | `float AlphaCutoff` | `YamaEngine/Assets/glTFImporter.cs` | 319 |
| `AlphaCutoff` | `MaterialAsset` | `float AlphaCutoff = 0.5f` | `YamaEngine/Assets/InterchangeSystem.cs` | 2551 |
| `AlphaMap` | `ObjMaterial` | `string? AlphaMap` | `YamaEngine/Assets/ObjImporter.cs` | 147 |
| `AlphaMode` | `GlTFMaterial` | `string? AlphaMode` | `YamaEngine/Assets/glTFImporter.cs` | 210 |
| `AlphaMode` | `LoadedMaterial` | `string AlphaMode` | `YamaEngine/Assets/glTFImporter.cs` | 316 |
| `Ambient` | `ObjMaterial` | `Vector3 Ambient` | `YamaEngine/Assets/ObjImporter.cs` | 161 |
| `AmbientColor` | `ObjMaterial` | `Vector3 AmbientColor` | `YamaEngine/Assets/ObjImporter.cs` | 105 |
| `AmbientTexture` | `ObjMaterial` | `string? AmbientTexture` | `YamaEngine/Assets/ObjImporter.cs` | 179 |
| `AnisotropicFiltering` | `TextureCookSettings` | `bool AnisotropicFiltering` | `YamaEngine/Assets/AssetCooker.cs` | 135 |
| `AppliedCompression` | `AssetCookResult` | `string AppliedCompression` | `YamaEngine/Assets/AssetCooker.cs` | 368 |
| `ArtifactRoot` | `AssetImportContext` | `string ArtifactRoot` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 31 |
| `AsTypeIdentifier` | `InterchangeNodeExtensions` | `static string AsTypeIdentifier(this InterchangeBaseNode node)` | `YamaEngine/Assets/InterchangeSystem.cs` | 3129 |
| `AspectRatio` | `CameraComponent` | `float AspectRatio = 1.777f` | `YamaEngine/Assets/AssetDatabase.cs` | 202 |
| `Asset` | `GlTFModel` | `GlTFAsset? Asset` | `YamaEngine/Assets/glTFImporter.cs` | 80 |
| `Asset` | `InterchangeFactoryResult` | `object? Asset` | `YamaEngine/Assets/InterchangeSystem.cs` | 2285 |
| `AssetCooker` | `AssetCooker` | `AssetCooker(AssetDatabase assetDatabase, CookPlatformConfig platformConfig)` | `YamaEngine/Assets/AssetCooker.cs` | 1685 |
| `AssetCount` | `AssetDatabase` | `int AssetCount` | `YamaEngine/Assets/AssetDatabase.cs` | 292 |
| `AssetDatabase` | `AssetDatabase` | `AssetDatabase(string rootPath)` | `YamaEngine/Assets/AssetDatabase.cs` | 301 |
| `AssetGuid` | `AssetCookResult` | `string AssetGuid` | `YamaEngine/Assets/AssetCooker.cs` | 354 |
| `AssetGuid` | `AssetSignature` | `string AssetGuid` | `YamaEngine/Assets/AssetCooker.cs` | 1639 |
| `AssetImportContext` | `AssetImportContext` | `AssetImportContext(string artifactRoot)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 35 |
| `AssetPath` | `AssetMeta` | `string AssetPath` | `YamaEngine/Assets/AssetMeta.cs` | 8 |
| `AssetPath` | `AssetMetadata` | `string AssetPath = string.Empty` | `YamaEngine/Assets/AssetDatabase.cs` | 39 |
| `AssetType` | `AssetCookResult` | `AssetType AssetType` | `YamaEngine/Assets/AssetCooker.cs` | 360 |
| `AssetType` | `GenericAssetImporter` | `AssetType AssetType` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 1253 |
| `AssetType` | `InterchangeBaseNode` | `InterchangeAssetType AssetType` | `YamaEngine/Assets/InterchangeSystem.cs` | 166 |
| `Assets` | `AssetDependencyGraphOptions` | `AssetDatabase? Assets` | `YamaEngine/Assets/AssetDependencyGraph.cs` | 211 |
| `Assets` | `AssetManifest` | `List<AssetEntry> Assets` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 290 |
| `AtlasCandidate` | `TextureCookSettings` | `bool AtlasCandidate` | `YamaEngine/Assets/AssetCooker.cs` | 131 |
| `AttachChild` | `SceneObject` | `void AttachChild(SceneObject child)` | `YamaEngine/Assets/AssetDatabase.cs` | 172 |
| `Attributes` | `GlTFPrimitive` | `Dictionary<string, int>? Attributes` | `YamaEngine/Assets/glTFImporter.cs` | 129 |
| `AxisTransformPipeline` | `AxisTransformPipeline` | `AxisTransformPipeline()` | `YamaEngine/Assets/InterchangeSystem.cs` | 524 |
| `BakePipeline` | `BakePipeline` | `BakePipeline()` | `YamaEngine/Assets/InterchangeSystem.cs` | 1213 |
| `BakeStaticParameters` | `MaterialCookSettings` | `bool BakeStaticParameters` | `YamaEngine/Assets/AssetCooker.cs` | 215 |
| `BakeTransformsOnImport` | `InterchangeSettings` | `bool BakeTransformsOnImport = false` | `YamaEngine/Assets/InterchangeSystem.cs` | 2940 |
| `BaseColor` | `DefaultMaterial` | `Vector4 BaseColor` | `YamaEngine/Assets/EngineContent.cs` | 311 |
| `BaseColor` | `InterchangeMaterialNode` | `Vector3 BaseColor = Vector3.One` | `YamaEngine/Assets/InterchangeSystem.cs` | 365 |
| `BaseColor` | `MaterialAsset` | `Vector3 BaseColor = Vector3.One` | `YamaEngine/Assets/InterchangeSystem.cs` | 2545 |
| `BaseColor` | `SceneObject` | `Vector3 BaseColor = Vector3.One` | `YamaEngine/Assets/AssetDatabase.cs` | 78 |
| `BaseColor` | `Slots` | `const string BaseColor = "BaseColor"` | `YamaEngine/Assets/InterchangeSystem.cs` | 392 |
| `BaseColorFactor` | `GlTFPBRMetallicRoughness` | `float[]? BaseColorFactor` | `YamaEngine/Assets/glTFImporter.cs` | 217 |
| `BaseColorFactor` | `LoadedMaterial` | `Vector4 BaseColorFactor` | `YamaEngine/Assets/glTFImporter.cs` | 304 |
| `BaseColorTexture` | `GlTFPBRMetallicRoughness` | `GlTFTextureInfo? BaseColorTexture` | `YamaEngine/Assets/glTFImporter.cs` | 220 |
| `BaseColorTexturePath` | `LoadedMaterial` | `string? BaseColorTexturePath` | `YamaEngine/Assets/glTFImporter.cs` | 325 |
| `BinChunkType` | `GlbChunk` | `static readonly uint BinChunkType = 0x004E4942;  // "BIN\0"` | `YamaEngine/Assets/glTFImporter.cs` | 68 |
| `BitsPerPixel` | `TextureCooker` | `static float BitsPerPixel(TextureCompressionFormat fmt)` | `YamaEngine/Assets/AssetCooker.cs` | 464 |
| `BitsPerSample` | `LoadedAudio` | `int BitsPerSample` | `YamaEngine/Assets/ResourceLoader.cs` | 362 |
| `BitsPerSample` | `ResourceLoader` | `int BitsPerSample` | `YamaEngine/Assets/ResourceLoader.cs` | 880 |
| `Bone3` | `InterchangeBoneWeight` | `readonly string Bone0; public readonly string Bone1; public readonly string Bone2; public readonly string Bone3` | `YamaEngine/Assets/InterchangeSystem.cs` | 351 |
| `BoneName` | `InterchangeAnimationTrack` | `string BoneName = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 429 |
| `BoneName` | `Track` | `string BoneName = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 2578 |
| `Bounds` | `ImportedMeshData` | `AABB Bounds` | `YamaEngine/Assets/MeshImporterBridge.cs` | 103 |
| `Bounds` | `SceneObject` | `BoundingBox Bounds` | `YamaEngine/Assets/AssetDatabase.cs` | 84 |
| `Buffer` | `GlTFBufferView` | `int Buffer` | `YamaEngine/Assets/glTFImporter.cs` | 185 |
| `BufferView` | `GlTFAccessor` | `int BufferView` | `YamaEngine/Assets/glTFImporter.cs` | 137 |
| `BufferView` | `GlTFImage` | `int? BufferView` | `YamaEngine/Assets/glTFImporter.cs` | 241 |
| `BufferViews` | `GlTFModel` | `List<GlTFBufferView>? BufferViews` | `YamaEngine/Assets/glTFImporter.cs` | 86 |
| `Buffers` | `GlTFModel` | `List<GlTFBuffer>? Buffers` | `YamaEngine/Assets/glTFImporter.cs` | 87 |
| `Build` | `AssetDependencyGraph` | `static AssetDependencyGraph Build(AssetDependencyGraphOptions options)` | `YamaEngine/Assets/AssetDependencyGraph.cs` | 23 |
| `BumpTexture` | `ObjMaterial` | `string? BumpTexture` | `YamaEngine/Assets/ObjImporter.cs` | 191 |
| `ByteLength` | `GlTFBuffer` | `int ByteLength` | `YamaEngine/Assets/glTFImporter.cs` | 194 |
| `ByteLength` | `GlTFBufferView` | `int ByteLength` | `YamaEngine/Assets/glTFImporter.cs` | 188 |
| `ByteOffset` | `GlTFAccessor` | `int ByteOffset` | `YamaEngine/Assets/glTFImporter.cs` | 138 |
| `ByteOffset` | `GlTFBufferView` | `int ByteOffset` | `YamaEngine/Assets/glTFImporter.cs` | 186 |
| `ByteStride` | `GlTFBufferView` | `int ByteStride` | `YamaEngine/Assets/glTFImporter.cs` | 187 |
| `Cache` | `ResourceLoader` | `ResourceCache Cache` | `YamaEngine/Assets/ResourceLoader.cs` | 468 |
| `CacheAsset` | `GlobalAssetDatabase` | `void CacheAsset(Guid guid, object asset)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 952 |
| `CalculateMipLevels` | `ResourceLoader` | `static int CalculateMipLevels(int width, int height)` | `YamaEngine/Assets/ResourceLoader.cs` | 800 |
| `CalculateSceneBounds` | `AssetDatabase` | `BoundingBox CalculateSceneBounds()` | `YamaEngine/Assets/AssetDatabase.cs` | 696 |
| `Camera` | `GlTFNode` | `int? Camera` | `YamaEngine/Assets/glTFImporter.cs` | 116 |
| `CameraComponent` | `SceneObject` | `YamaEngine.ECS.CameraComponent? CameraComponent` | `YamaEngine/Assets/AssetDatabase.cs` | 129 |
| `CanCreate` | `AnimationFactory` | `bool CanCreate(InterchangeBaseNode node)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2459 |
| `CanCreate` | `MaterialFactory` | `bool CanCreate(InterchangeBaseNode node)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2370 |
| `CanCreate` | `MeshFactory` | `bool CanCreate(InterchangeBaseNode node)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2319 |
| `CanCreate` | `SkeletonFactory` | `bool CanCreate(InterchangeBaseNode node)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2503 |
| `CanCreate` | `TextureFactory` | `bool CanCreate(InterchangeBaseNode node)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2413 |
| `Cancel` | `InterchangeJobManager` | `void Cancel(InterchangeJob job)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2863 |
| `CancelAll` | `InterchangeJobManager` | `void CancelAll()` | `YamaEngine/Assets/InterchangeSystem.cs` | 2869 |
| `CancellationToken` | `ImportTask` | `CancellationToken CancellationToken` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 268 |
| `CancellationToken` | `ResourceRequest` | `CancellationToken CancellationToken` | `YamaEngine/Assets/ResourceLoader.cs` | 56 |
| `CastShadow` | `SceneObject` | `bool CastShadow = true` | `YamaEngine/Assets/AssetDatabase.cs` | 82 |
| `CastsShadows` | `LightComponent` | `bool CastsShadows = true` | `YamaEngine/Assets/AssetDatabase.cs` | 244 |
| `Center` | `AABB` | `Vector3 Center` | `YamaEngine/Assets/MeshImporterBridge.cs` | 33 |
| `Channels` | `LoadedAudio` | `int Channels` | `YamaEngine/Assets/ResourceLoader.cs` | 359 |
| `Channels` | `ResourceLoader` | `int Channels` | `YamaEngine/Assets/ResourceLoader.cs` | 879 |
| `CheckerboardTexture` | `EngineContent` | `LoadedTexture? CheckerboardTexture` | `YamaEngine/Assets/EngineContent.cs` | 734 |
| `ChildIndices` | `LoadedNode` | `List<int> ChildIndices` | `YamaEngine/Assets/glTFImporter.cs` | 347 |
| `Children` | `GlTFNode` | `List<int>? Children` | `YamaEngine/Assets/glTFImporter.cs` | 109 |
| `ChunkLength` | `GlbChunk` | `uint ChunkLength` | `YamaEngine/Assets/glTFImporter.cs` | 59 |
| `ChunkType` | `GlbChunk` | `uint ChunkType` | `YamaEngine/Assets/glTFImporter.cs` | 62 |
| `Clear` | `ResourceCache` | `void Clear()` | `YamaEngine/Assets/ResourceLoader.cs` | 212 |
| `ClearCache` | `GlobalAssetDatabase` | `void ClearCache()` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 981 |
| `ClearCache` | `PlatformAssetPathMapper` | `void ClearCache()` | `YamaEngine/Assets/AssetCooker.cs` | 1510 |
| `ClearScene` | `AssetDatabase` | `void ClearScene()` | `YamaEngine/Assets/AssetDatabase.cs` | 642 |
| `Clip` | `ObjectAnimatorComponent` | `ObjectAnimationClip? Clip` | `YamaEngine/Assets/ObjectAnimatorComponent.cs` | 19 |
| `ClipAssetPath` | `ObjectAnimatorComponent` | `string ClipAssetPath` | `YamaEngine/Assets/ObjectAnimatorComponent.cs` | 22 |
| `Codec` | `AudioCookSettings` | `AudioCodecFormat Codec` | `YamaEngine/Assets/AssetCooker.cs` | 177 |
| `CollectDirtyClosure` | `AssetDependencyGraphV2` | `IReadOnlyList<string> CollectDirtyClosure(IEnumerable<string> changedFiles)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 124 |
| `ColliderSize` | `RigidbodyComponent` | `Vector3 ColliderSize = Vector3.One` | `YamaEngine/Assets/AssetDatabase.cs` | 266 |
| `ColliderType` | `RigidbodyComponent` | `YamaEngine.Physics.ColliderType ColliderType = YamaEngine.Physics.ColliderType.Box` | `YamaEngine/Assets/AssetDatabase.cs` | 265 |
| `Color` | `LightComponent` | `Vector3 Color = Vector3.One` | `YamaEngine/Assets/AssetDatabase.cs` | 239 |
| `CompareTo` | `ResourceRequest` | `int CompareTo(ResourceRequest? other)` | `YamaEngine/Assets/ResourceLoader.cs` | 65 |
| `Compile` | `ScriptComponent` | `bool Compile()` | `YamaEngine/Assets/ScriptComponent.cs` | 157 |
| `CompileAndRun` | `ScriptComponent` | `bool CompileAndRun()` | `YamaEngine/Assets/ScriptComponent.cs` | 199 |
| `CompileAsync` | `ScriptComponent` | `Task<bool> CompileAsync()` | `YamaEngine/Assets/ScriptComponent.cs` | 228 |
| `ComponentType` | `GlTFAccessor` | `int ComponentType` | `YamaEngine/Assets/glTFImporter.cs` | 139 |
| `Compression` | `MeshCookSettings` | `VertexCompressionLevel Compression` | `YamaEngine/Assets/AssetCooker.cs` | 158 |
| `CompressionFormat` | `TextureCookSettings` | `TextureCompressionFormat CompressionFormat` | `YamaEngine/Assets/AssetCooker.cs` | 133 |
| `CompressionRatio` | `AssetCookResult` | `float CompressionRatio` | `YamaEngine/Assets/AssetCooker.cs` | 375 |
| `Compute` | `AssetHash` | `static string Compute(string text)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 79 |
| `ComputeFile` | `AssetHash` | `static string ComputeFile(string path)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 86 |
| `Container` | `InterchangeJob` | `InterchangeBaseNodeContainer? Container` | `YamaEngine/Assets/InterchangeSystem.cs` | 2659 |
| `Contains` | `ResourceCache` | `bool Contains(string key)` | `YamaEngine/Assets/ResourceLoader.cs` | 183 |
| `ContentHash` | `AssetEntry` | `string ContentHash` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 69 |
| `ContentHash` | `InterchangeSourceNode` | `string ContentHash = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 125 |
| `Convert` | `ModelToMeshConverter` | `static List<EditableMesh> Convert(InterchangeScene scene)` | `YamaEngine/Assets/ModelToMeshConverter.cs` | 18 |
| `ConvertMesh` | `ModelToMeshConverter` | `static EditableMesh ConvertMesh(InterchangeMesh mesh, Matrix4x4? transform = null)` | `YamaEngine/Assets/ModelToMeshConverter.cs` | 97 |
| `Cook` | `AnimationCooker` | `static AssetCookResult Cook(` | `YamaEngine/Assets/AssetCooker.cs` | 1051 |
| `Cook` | `AudioCooker` | `static AssetCookResult Cook(` | `YamaEngine/Assets/AssetCooker.cs` | 904 |
| `Cook` | `MaterialCooker` | `static AssetCookResult Cook(` | `YamaEngine/Assets/AssetCooker.cs` | 1179 |
| `Cook` | `MeshCooker` | `static AssetCookResult Cook(` | `YamaEngine/Assets/AssetCooker.cs` | 666 |
| `Cook` | `TextureCooker` | `static AssetCookResult Cook(` | `YamaEngine/Assets/AssetCooker.cs` | 522 |
| `CookAll` | `AssetCooker` | `CookReport CookAll(string outputDir, AssetDependencyGraph? dependencyGraph = null)` | `YamaEngine/Assets/AssetCooker.cs` | 1700 |
| `CookSingle` | `AssetCooker` | `AssetCookResult CookSingle(AssetMetadata asset, string outputDir)` | `YamaEngine/Assets/AssetCooker.cs` | 1810 |
| `CookTimeMs` | `AssetCookResult` | `double CookTimeMs` | `YamaEngine/Assets/AssetCooker.cs` | 366 |
| `CookedSize` | `AssetCookResult` | `long CookedSize` | `YamaEngine/Assets/AssetCooker.cs` | 364 |
| `CoordSystem` | `InterchangeSourceNode` | `InterchangeCoordSystem CoordSystem = InterchangeCoordSystem.RightHanded` | `YamaEngine/Assets/InterchangeSystem.cs` | 121 |
| `Copyright` | `GlTFAsset` | `string? Copyright` | `YamaEngine/Assets/glTFImporter.cs` | 98 |
| `Count` | `GlTFAccessor` | `int Count` | `YamaEngine/Assets/glTFImporter.cs` | 141 |
| `Count` | `ResourceCache` | `int Count` | `YamaEngine/Assets/ResourceLoader.cs` | 90 |
| `CreateAsset` | `AnimationFactory` | `InterchangeFactoryResult CreateAsset(InterchangeBaseNode node, AssetDatabase database)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2462 |
| `CreateAsset` | `MaterialFactory` | `InterchangeFactoryResult CreateAsset(InterchangeBaseNode node, AssetDatabase database)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2373 |
| `CreateAsset` | `MeshFactory` | `InterchangeFactoryResult CreateAsset(InterchangeBaseNode node, AssetDatabase database)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2322 |
| `CreateAsset` | `SkeletonFactory` | `InterchangeFactoryResult CreateAsset(InterchangeBaseNode node, AssetDatabase database)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2506 |
| `CreateAsset` | `TextureFactory` | `InterchangeFactoryResult CreateAsset(InterchangeBaseNode node, AssetDatabase database)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2416 |
| `CreateBuiltin` | `DefaultMaterial` | `static DefaultMaterial CreateBuiltin()` | `YamaEngine/Assets/EngineContent.cs` | 349 |
| `CreateCamera` | `AssetDatabase` | `SceneObject CreateCamera(Vector3? position = null, bool isMain = true)` | `YamaEngine/Assets/AssetDatabase.cs` | 550 |
| `CreateDefault` | `AssetImportPipelineV2` | `static AssetImportPipelineV2 CreateDefault()` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 205 |
| `CreateDefaultMaterial` | `MaterialImporterBridge` | `MaterialAsset CreateDefaultMaterial()` | `YamaEngine/Assets/MaterialImporterBridge.cs` | 94 |
| `CreateExportJob` | `InterchangeJobManager` | `InterchangeJob CreateExportJob(string targetFile, List<InterchangePipelineBase>? pipelines = null)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2743 |
| `CreateImportJob` | `InterchangeJobManager` | `InterchangeJob CreateImportJob(string sourceFile, List<InterchangePipelineBase>? pipelines = null)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2729 |
| `CreateLight` | `AssetDatabase` | `SceneObject CreateLight(string type = "Directional", Vector3? position = null, Vector3? color = null)` | `YamaEngine/Assets/AssetDatabase.cs` | 529 |
| `CreateObject` | `AssetDatabase` | `SceneObject CreateObject(string? name = null, string meshType = "Box", Vector3? position = null)` | `YamaEngine/Assets/AssetDatabase.cs` | 487 |
| `CreatedAt` | `ResourceRequest` | `DateTime CreatedAt` | `YamaEngine/Assets/ResourceLoader.cs` | 50 |
| `CurrentGroupName` | `ObjLoader` | `string? CurrentGroupName = null` | `YamaEngine/Assets/ObjImporter.cs` | 919 |
| `CurrentMaterialName` | `ObjLoader` | `string CurrentMaterialName = string.Empty` | `YamaEngine/Assets/ObjImporter.cs` | 920 |
| `CurrentObjectName` | `ObjLoader` | `string? CurrentObjectName = null` | `YamaEngine/Assets/ObjImporter.cs` | 918 |
| `CurrentSceneName` | `AssetDatabase` | `string CurrentSceneName` | `YamaEngine/Assets/AssetDatabase.cs` | 296 |
| `CurrentTime` | `ObjectAnimatorComponent` | `float CurrentTime` | `YamaEngine/Assets/ObjectAnimatorComponent.cs` | 34 |
| `Data` | `LoadedAudio` | `byte[] Data` | `YamaEngine/Assets/ResourceLoader.cs` | 350 |
| `DataLength` | `GlbHeader` | `uint DataLength` | `YamaEngine/Assets/glTFImporter.cs` | 31 |
| `DataOffset` | `GlbChunk` | `int DataOffset` | `YamaEngine/Assets/glTFImporter.cs` | 65 |
| `Database` | `AssetImportPipelineV2` | `IncrementalImportDatabase Database` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 172 |
| `DecomposeTRS` | `MatrixDecomposer` | `static void DecomposeTRS(Matrix4x4 m, out Vector3 translation, out Quaternion rotation, out Vector3 scale)` | `YamaEngine/Assets/InterchangeSystem.cs` | 3098 |
| `DefaultAudioCodec` | `CookPlatformConfig` | `AudioCodecFormat DefaultAudioCodec` | `YamaEngine/Assets/AssetCooker.cs` | 239 |
| `DefaultCube` | `EngineContent` | `ProceduralMesh? DefaultCube` | `YamaEngine/Assets/EngineContent.cs` | 737 |
| `DefaultMaterial` | `EngineContent` | `DefaultMaterial DefaultMaterial` | `YamaEngine/Assets/EngineContent.cs` | 746 |
| `DefaultPixelShader` | `EngineBuiltinShaders` | `const string DefaultPixelShader =` | `YamaEngine/Assets/EngineContent.cs` | 80 |
| `DefaultPlane` | `EngineContent` | `ProceduralMesh? DefaultPlane` | `YamaEngine/Assets/EngineContent.cs` | 743 |
| `DefaultSampleRate` | `CookPlatformConfig` | `int DefaultSampleRate` | `YamaEngine/Assets/AssetCooker.cs` | 241 |
| `DefaultScene` | `GlTFModel` | `int? DefaultScene` | `YamaEngine/Assets/glTFImporter.cs` | 82 |
| `DefaultSphere` | `EngineContent` | `ProceduralMesh? DefaultSphere` | `YamaEngine/Assets/EngineContent.cs` | 740 |
| `DefaultTargetUnitScale` | `InterchangeSettings` | `float DefaultTargetUnitScale = 1.0f` | `YamaEngine/Assets/InterchangeSystem.cs` | 2938 |
| `DefaultTargetUpAxis` | `InterchangeSettings` | `InterchangeUpAxis DefaultTargetUpAxis = InterchangeUpAxis.YUp` | `YamaEngine/Assets/InterchangeSystem.cs` | 2936 |
| `DefaultTextureFormat` | `CookPlatformConfig` | `TextureCompressionFormat DefaultTextureFormat` | `YamaEngine/Assets/AssetCooker.cs` | 233 |
| `DefaultVertexShader` | `EngineBuiltinShaders` | `const string DefaultVertexShader =` | `YamaEngine/Assets/EngineContent.cs` | 32 |
| `DeleteMemoryFile` | `VFileSystem` | `bool DeleteMemoryFile(MountPoint memoryMount, string relativePath)` | `YamaEngine/Assets/FileSystem.cs` | 603 |
| `DeltaTime` | `ScriptGlobals` | `float DeltaTime` | `YamaEngine/Assets/ScriptComponent.cs` | 25 |
| `Dependencies` | `AssetEntry` | `Guid[] Dependencies` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 54 |
| `Dependencies` | `AssetImportContext` | `IReadOnlyList<string> Dependencies` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 32 |
| `Dependencies` | `AssetImportPipelineV2` | `AssetDependencyGraphV2 Dependencies` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 173 |
| `Dependencies` | `AssetMeta` | `List<string> Dependencies` | `YamaEngine/Assets/AssetMeta.cs` | 13 |
| `DependsOn` | `AssetImportContext` | `void DependsOn(string path)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 41 |
| `Deserialize` | `AssetDependencySerializer` | `static DependencyManifest Deserialize(string inputPath)` | `YamaEngine/Assets/AssetCooker.cs` | 1340 |
| `DetachFromParent` | `SceneObject` | `void DetachFromParent()` | `YamaEngine/Assets/AssetDatabase.cs` | 180 |
| `Device` | `ResourceLoader` | `RHIDevice Device` | `YamaEngine/Assets/ResourceLoader.cs` | 480 |
| `Diffuse` | `ObjMaterial` | `Vector3 Diffuse` | `YamaEngine/Assets/ObjImporter.cs` | 159 |
| `DiffuseColor` | `ObjMaterial` | `Vector3 DiffuseColor` | `YamaEngine/Assets/ObjImporter.cs` | 102 |
| `DiffuseMap` | `ObjMaterial` | `string? DiffuseMap` | `YamaEngine/Assets/ObjImporter.cs` | 132 |
| `DiffuseTexture` | `ObjMaterial` | `string? DiffuseTexture` | `YamaEngine/Assets/ObjImporter.cs` | 175 |
| `DiffuseTexturePath` | `DefaultMaterial` | `string? DiffuseTexturePath` | `YamaEngine/Assets/EngineContent.cs` | 326 |
| `DiffuseTexturePath` | `ObjMaterial` | `string? DiffuseTexturePath` | `YamaEngine/Assets/ObjImporter.cs` | 177 |
| `DisplacementTexture` | `ObjMaterial` | `string? DisplacementTexture` | `YamaEngine/Assets/ObjImporter.cs` | 201 |
| `DisplayLabel` | `InterchangeBaseNode` | `string DisplayLabel = "Node"` | `YamaEngine/Assets/InterchangeSystem.cs` | 162 |
| `DisplayName` | `AssetEntry` | `string DisplayName` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 81 |
| `Dispose` | `AssetDatabase` | `void Dispose()` | `YamaEngine/Assets/AssetDatabase.cs` | 312 |
| `Dispose` | `EngineContent` | `void Dispose()` | `YamaEngine/Assets/EngineContent.cs` | 856 |
| `Dispose` | `GlobalAssetDatabase` | `void Dispose()` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 1226 |
| `Dispose` | `ImportQueue` | `void Dispose()` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 250 |
| `Dispose` | `LoadedAudio` | `void Dispose()` | `YamaEngine/Assets/ResourceLoader.cs` | 378 |
| `Dispose` | `LoadedModel` | `void Dispose()` | `YamaEngine/Assets/ResourceLoader.cs` | 439 |
| `Dispose` | `LoadedTexture` | `void Dispose()` | `YamaEngine/Assets/ResourceLoader.cs` | 304 |
| `Dispose` | `ProceduralMesh` | `void Dispose()` | `YamaEngine/Assets/EngineContent.cs` | 444 |
| `Dispose` | `ResourceCache` | `void Dispose()` | `YamaEngine/Assets/ResourceLoader.cs` | 256 |
| `Dispose` | `ResourceLoader` | `void Dispose()` | `YamaEngine/Assets/ResourceLoader.cs` | 984 |
| `Dispose` | `VFileSystem` | `void Dispose()` | `YamaEngine/Assets/FileSystem.cs` | 724 |
| `Dissolve` | `ObjMaterial` | `float Dissolve` | `YamaEngine/Assets/ObjImporter.cs` | 120 |
| `DoubleSided` | `DefaultMaterial` | `bool DoubleSided` | `YamaEngine/Assets/EngineContent.cs` | 341 |
| `DoubleSided` | `GlTFMaterial` | `bool? DoubleSided` | `YamaEngine/Assets/glTFImporter.cs` | 212 |
| `DoubleSided` | `InterchangeMaterialNode` | `bool DoubleSided = false` | `YamaEngine/Assets/InterchangeSystem.cs` | 379 |
| `DoubleSided` | `LoadedMaterial` | `bool DoubleSided` | `YamaEngine/Assets/glTFImporter.cs` | 322 |
| `DoubleSided` | `MaterialAsset` | `bool DoubleSided = false` | `YamaEngine/Assets/InterchangeSystem.cs` | 2552 |
| `DoubleSided` | `ObjMaterial` | `bool DoubleSided` | `YamaEngine/Assets/ObjImporter.cs` | 150 |
| `DumpNodeTree` | `InterchangeDebugger` | `static string DumpNodeTree(InterchangeBaseNodeContainer container)` | `YamaEngine/Assets/InterchangeSystem.cs` | 3040 |
| `DuplicateObject` | `AssetDatabase` | `SceneObject? DuplicateObject(SceneObject? source)` | `YamaEngine/Assets/AssetDatabase.cs` | 617 |
| `Duration` | `AnimationClipAsset` | `float Duration = 0f` | `YamaEngine/Assets/InterchangeSystem.cs` | 2572 |
| `Duration` | `InterchangeAnimationNode` | `float Duration = 0f` | `YamaEngine/Assets/InterchangeSystem.cs` | 447 |
| `Edges` | `AssetDependencyGraph` | `IReadOnlyList<AssetDependencyEdge> Edges` | `YamaEngine/Assets/AssetDependencyGraph.cs` | 13 |
| `Edges` | `DependencyManifest` | `List<DependencyEdgeEntry> Edges` | `YamaEngine/Assets/AssetCooker.cs` | 1365 |
| `Emissive` | `DefaultMaterial` | `float Emissive` | `YamaEngine/Assets/EngineContent.cs` | 320 |
| `Emissive` | `InterchangeMaterialNode` | `Vector3 Emissive = Vector3.Zero` | `YamaEngine/Assets/InterchangeSystem.cs` | 371 |
| `Emissive` | `MaterialAsset` | `Vector3 Emissive = Vector3.Zero` | `YamaEngine/Assets/InterchangeSystem.cs` | 2548 |
| `Emissive` | `ObjMaterial` | `Vector3 Emissive` | `YamaEngine/Assets/ObjImporter.cs` | 165 |
| `Emissive` | `Slots` | `const string Emissive = "Emissive"` | `YamaEngine/Assets/InterchangeSystem.cs` | 395 |
| `EmissiveColor` | `ObjMaterial` | `Vector3 EmissiveColor` | `YamaEngine/Assets/ObjImporter.cs` | 111 |
| `EmissiveFactor` | `GlTFMaterial` | `float[]? EmissiveFactor` | `YamaEngine/Assets/glTFImporter.cs` | 209 |
| `EmissiveFactor` | `LoadedMaterial` | `Vector3 EmissiveFactor` | `YamaEngine/Assets/glTFImporter.cs` | 313 |
| `EmissiveIntensity` | `InterchangeMaterialNode` | `float EmissiveIntensity = 0f` | `YamaEngine/Assets/InterchangeSystem.cs` | 373 |
| `EmissiveIntensity` | `MaterialAsset` | `float EmissiveIntensity = 0f` | `YamaEngine/Assets/InterchangeSystem.cs` | 2549 |
| `EmissiveTexture` | `GlTFMaterial` | `GlTFTextureInfo? EmissiveTexture` | `YamaEngine/Assets/glTFImporter.cs` | 208 |
| `EmissiveTexture` | `ObjMaterial` | `string? EmissiveTexture` | `YamaEngine/Assets/ObjImporter.cs` | 185 |
| `EnableCompression` | `AnimationCookSettings` | `bool EnableCompression` | `YamaEngine/Assets/AssetCooker.cs` | 194 |
| `EnableMicroClusterPreprocess` | `MeshCookSettings` | `bool EnableMicroClusterPreprocess` | `YamaEngine/Assets/AssetCooker.cs` | 160 |
| `Enabled` | `InterchangePipelineBase` | `bool Enabled = true` | `YamaEngine/Assets/InterchangeSystem.cs` | 499 |
| `Enabled` | `ScriptComponent` | `bool Enabled` | `YamaEngine/Assets/ScriptComponent.cs` | 80 |
| `EngineContent` | `EngineContent` | `EngineContent(RHIDevice device)` | `YamaEngine/Assets/EngineContent.cs` | 748 |
| `EngineVersion` | `AssetSignature` | `string EngineVersion` | `YamaEngine/Assets/AssetCooker.cs` | 1649 |
| `Enqueue` | `ImportQueue` | `void Enqueue(ImportTask task)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 188 |
| `Enqueue` | `ImportQueue` | `void Enqueue(string filePath, Guid guid, string virtualPath, int priority = 0)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 196 |
| `Enqueue` | `InterchangeJobManager` | `void Enqueue(InterchangeJob job)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2757 |
| `EnsureBuiltinContentLoaded` | `EngineContent` | `void EnsureBuiltinContentLoaded()` | `YamaEngine/Assets/EngineContent.cs` | 756 |
| `Entries` | `ContentCatalogBuilderV2` | `IReadOnlyList<ContentCatalogEntry> Entries` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 218 |
| `Entry` | `AssetImportResult` | `AssetEntry Entry` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 129 |
| `EntryPoint` | `LoadedShader` | `string EntryPoint` | `YamaEngine/Assets/ResourceLoader.cs` | 323 |
| `EntryPoint` | `ResourceLoader` | `string EntryPoint` | `YamaEngine/Assets/ResourceLoader.cs` | 729 |
| `EnumerateDirectories` | `VFileSystem` | `List<string> EnumerateDirectories(string virtualDirectory)` | `YamaEngine/Assets/FileSystem.cs` | 523 |
| `EnumerateFiles` | `VFileSystem` | `List<string> EnumerateFiles(string virtualDirectory, string searchPattern = "*",` | `YamaEngine/Assets/FileSystem.cs` | 442 |
| `Equals` | `ObjFaceVertex` | `bool Equals(ObjFaceVertex other)` | `YamaEngine/Assets/ObjImporter.cs` | 38 |
| `Equals` | `ObjFaceVertex` | `override bool Equals(object obj)` | `YamaEngine/Assets/ObjImporter.cs` | 43 |
| `Error` | `FbxImportResult` | `string Error` | `YamaEngine/Assets/FBXTextImporter.cs` | 507 |
| `ErrorMessage` | `AssetImportResult` | `string? ErrorMessage` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 138 |
| `EstimateCookedSize` | `TextureCooker` | `static long EstimateCookedSize(int width, int height, TextureCompressionFormat fmt, bool mipmaps)` | `YamaEngine/Assets/AssetCooker.cs` | 488 |
| `Execute` | `AxisTransformPipeline` | `override void Execute(InterchangeBaseNodeContainer container)` | `YamaEngine/Assets/InterchangeSystem.cs` | 527 |
| `Execute` | `BakePipeline` | `override void Execute(InterchangeBaseNodeContainer container)` | `YamaEngine/Assets/InterchangeSystem.cs` | 1216 |
| `Execute` | `InterchangePipelineBase` | `abstract void Execute(InterchangeBaseNodeContainer container)` | `YamaEngine/Assets/InterchangeSystem.cs` | 502 |
| `Execute` | `MaterialPipeline` | `override void Execute(InterchangeBaseNodeContainer container)` | `YamaEngine/Assets/InterchangeSystem.cs` | 737 |
| `Execute` | `MeshPipeline` | `override void Execute(InterchangeBaseNodeContainer container)` | `YamaEngine/Assets/InterchangeSystem.cs` | 610 |
| `Execute` | `OptimizationPipeline` | `override void Execute(InterchangeBaseNodeContainer container)` | `YamaEngine/Assets/InterchangeSystem.cs` | 808 |
| `Exists` | `VFileSystem` | `bool Exists(string virtualPath)` | `YamaEngine/Assets/FileSystem.cs` | 234 |
| `Extension` | `AssetEntry` | `string Extension` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 86 |
| `Extensions` | `TextAssetImporterV2` | `IReadOnlyList<string> Extensions` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 62 |
| `Extents` | `AABB` | `Vector3 Extents` | `YamaEngine/Assets/MeshImporterBridge.cs` | 36 |
| `ExtractMeshFromNode` | `MeshImporterBridge` | `ImportedMeshData ExtractMeshFromNode(InterchangeMeshNode node)` | `YamaEngine/Assets/MeshImporterBridge.cs` | 197 |
| `Factories` | `InterchangeJobManager` | `List<IInterchangeFactory> Factories` | `YamaEngine/Assets/InterchangeSystem.cs` | 2679 |
| `FailureCount` | `CookReport` | `int FailureCount` | `YamaEngine/Assets/AssetCooker.cs` | 398 |
| `FarClip` | `CameraComponent` | `float FarClip = 1000f` | `YamaEngine/Assets/AssetDatabase.cs` | 201 |
| `FieldOfView` | `CameraComponent` | `float FieldOfView = 60f` | `YamaEngine/Assets/AssetDatabase.cs` | 199 |
| `FilePath` | `AssetSignature` | `string FilePath` | `YamaEngine/Assets/AssetCooker.cs` | 1641 |
| `FilePath` | `ImportTask` | `string FilePath` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 264 |
| `FilePath` | `InterchangeJob` | `string FilePath = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 2643 |
| `FilePath` | `InterchangeSourceNode` | `string FilePath = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 115 |
| `FilePath` | `InterchangeTextureNode` | `string FilePath = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 409 |
| `FileSize` | `AssetEntry` | `long FileSize` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 60 |
| `FileSize` | `AssetMetadata` | `long FileSize` | `YamaEngine/Assets/AssetDatabase.cs` | 43 |
| `FileSize` | `AssetSignature` | `long FileSize` | `YamaEngine/Assets/AssetCooker.cs` | 1643 |
| `FindByAllTags` | `GlobalAssetDatabase` | `AssetEntry[] FindByAllTags(params string[] tags)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 625 |
| `FindByGUID` | `GlobalAssetDatabase` | `AssetEntry? FindByGUID(Guid guid)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 595 |
| `FindByPath` | `GlobalAssetDatabase` | `AssetEntry? FindByPath(string path)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 601 |
| `FindByTag` | `GlobalAssetDatabase` | `AssetEntry[] FindByTag(params string[] tags)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 608 |
| `FindByType` | `GlobalAssetDatabase` | `AssetEntry[] FindByType(AssetType type)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 650 |
| `FindImporter` | `GlobalAssetDatabase` | `IAssetImporter? FindImporter(string extension)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 1096 |
| `FindObjectByName` | `AssetDatabase` | `SceneObject? FindObjectByName(string name)` | `YamaEngine/Assets/AssetDatabase.cs` | 580 |
| `FinishedAtUtc` | `CookReport` | `DateTime FinishedAtUtc` | `YamaEngine/Assets/AssetCooker.cs` | 388 |
| `ForPlatform` | `CookPlatformConfig` | `static CookPlatformConfig ForPlatform(CookTargetPlatform platform)` | `YamaEngine/Assets/AssetCooker.cs` | 252 |
| `Format` | `InterchangeSourceNode` | `string Format = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 117 |
| `Format` | `InterchangeTextureNode` | `string Format = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 411 |
| `Format` | `LoadedAudio` | `AudioFormat Format` | `YamaEngine/Assets/ResourceLoader.cs` | 353 |
| `Format` | `LoadedTexture` | `RHIFormat Format` | `YamaEngine/Assets/ResourceLoader.cs` | 284 |
| `Format` | `TextureAsset` | `string Format = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 2562 |
| `FormatFromExtension` | `InterchangeSourceNode` | `static string FormatFromExtension(string filePath)` | `YamaEngine/Assets/InterchangeSystem.cs` | 128 |
| `FormatVersion` | `GlbHeader` | `uint FormatVersion` | `YamaEngine/Assets/glTFImporter.cs` | 34 |
| `FrameRate` | `AnimationClipAsset` | `float FrameRate = 30f` | `YamaEngine/Assets/InterchangeSystem.cs` | 2573 |
| `FrameRate` | `InterchangeAnimationNode` | `float FrameRate = 30f` | `YamaEngine/Assets/InterchangeSystem.cs` | 449 |
| `FromJson` | `AssetEntry` | `static AssetEntry? FromJson(string json)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 97 |
| `FromMetadata` | `AssetMeta` | `static AssetMeta FromMetadata(AssetMetadata metadata)` | `YamaEngine/Assets/AssetMeta.cs` | 21 |
| `FromPoints` | `AABB` | `static AABB FromPoints(IEnumerable<Vector3> points)` | `YamaEngine/Assets/MeshImporterBridge.cs` | 45 |
| `GUID` | `AssetEntry` | `Guid GUID` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 42 |
| `GUID` | `ImportTask` | `Guid GUID` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 265 |
| `GenerateBlackPixel` | `EngineBuiltinTextures` | `static byte[] GenerateBlackPixel()` | `YamaEngine/Assets/EngineContent.cs` | 197 |
| `GenerateCheckerboardTexture` | `EngineBuiltinTextures` | `static byte[] GenerateCheckerboardTexture(` | `YamaEngine/Assets/EngineContent.cs` | 217 |
| `GenerateCube` | `EngineBuiltinGeometry` | `static ProceduralMesh GenerateCube(float size = 1.0f)` | `YamaEngine/Assets/EngineContent.cs` | 464 |
| `GenerateDisc` | `EngineBuiltinGeometry` | `static ProceduralMesh GenerateDisc(float radius = 0.5f, int segments = 32)` | `YamaEngine/Assets/EngineContent.cs` | 674 |
| `GenerateFlatNormalMap` | `EngineBuiltinTextures` | `static byte[] GenerateFlatNormalMap(int width = 1, int height = 1)` | `YamaEngine/Assets/EngineContent.cs` | 281 |
| `GenerateGradientTexture` | `EngineBuiltinTextures` | `static byte[] GenerateGradientTexture(` | `YamaEngine/Assets/EngineContent.cs` | 251 |
| `GenerateHash` | `AssetDatabase` | `string GenerateHash(string input)` | `YamaEngine/Assets/AssetDatabase.cs` | 329 |
| `GenerateLod` | `MeshCookSettings` | `bool GenerateLod` | `YamaEngine/Assets/AssetCooker.cs` | 152 |
| `GenerateMeshNormals` | `MeshPipeline` | `static void GenerateMeshNormals(InterchangeMeshNode mesh)` | `YamaEngine/Assets/InterchangeSystem.cs` | 664 |
| `GenerateMeshTangents` | `MeshPipeline` | `static void GenerateMeshTangents(InterchangeMeshNode mesh)` | `YamaEngine/Assets/InterchangeSystem.cs` | 682 |
| `GenerateMipmaps` | `TextureCookSettings` | `bool GenerateMipmaps` | `YamaEngine/Assets/AssetCooker.cs` | 123 |
| `GenerateNormals` | `MeshPipeline` | `bool GenerateNormals = true` | `YamaEngine/Assets/InterchangeSystem.cs` | 598 |
| `GeneratePlane` | `EngineBuiltinGeometry` | `static ProceduralMesh GeneratePlane(` | `YamaEngine/Assets/EngineContent.cs` | 614 |
| `GenerateSphere` | `EngineBuiltinGeometry` | `static ProceduralMesh GenerateSphere(float radius = 0.5f, int segments = 32, int rings = 16)` | `YamaEngine/Assets/EngineContent.cs` | 546 |
| `GenerateTangents` | `MeshPipeline` | `bool GenerateTangents = true` | `YamaEngine/Assets/InterchangeSystem.cs` | 600 |
| `GenerateTransparentPixel` | `EngineBuiltinTextures` | `static byte[] GenerateTransparentPixel()` | `YamaEngine/Assets/EngineContent.cs` | 205 |
| `GenerateWhitePixel` | `EngineBuiltinTextures` | `static byte[] GenerateWhitePixel()` | `YamaEngine/Assets/EngineContent.cs` | 189 |
| `GeneratedAt` | `AssetManifest` | `DateTime GeneratedAt` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 284 |
| `Generator` | `GlTFAsset` | `string? Generator` | `YamaEngine/Assets/glTFImporter.cs` | 97 |
| `GenericAssetImporter` | `GenericAssetImporter` | `GenericAssetImporter(string[] extensions, AssetType type)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 1255 |
| `GeometryUid` | `InterchangeSceneNode` | `string? GeometryUid` | `YamaEngine/Assets/InterchangeSystem.cs` | 303 |
| `Get` | `ResourceCache` | `object? Get(string key)` | `YamaEngine/Assets/ResourceLoader.cs` | 154 |
| `GetAllAssets` | `AssetDatabase` | `List<AssetMetadata> GetAllAssets(AssetType? filter = null)` | `YamaEngine/Assets/AssetDatabase.cs` | 472 |
| `GetAsset` | `AssetDatabase` | `AssetMetadata? GetAsset(Guid guid)` | `YamaEngine/Assets/AssetDatabase.cs` | 423 |
| `GetAsset` | `AssetDatabase` | `AssetMetadata? GetAsset(string path)` | `YamaEngine/Assets/AssetDatabase.cs` | 466 |
| `GetAssetByGuid` | `AssetDatabase` | `AssetMetadata? GetAssetByGuid(string guid)` | `YamaEngine/Assets/AssetDatabase.cs` | 437 |
| `GetBytesPerVertex` | `MeshCooker` | `static int GetBytesPerVertex(VertexCompressionLevel level)` | `YamaEngine/Assets/AssetCooker.cs` | 795 |
| `GetCachePath` | `AssetMetadata` | `string GetCachePath()` | `YamaEngine/Assets/AssetDatabase.cs` | 49 |
| `GetChildren` | `InterchangeBaseNodeContainer` | `List<InterchangeBaseNode> GetChildren(string uid)` | `YamaEngine/Assets/InterchangeSystem.cs` | 239 |
| `GetComponentSize` | `GlTFAccessor` | `int GetComponentSize()` | `YamaEngine/Assets/glTFImporter.cs` | 164 |
| `GetContentRoot` | `PlatformAssetPathMapper` | `string GetContentRoot()` | `YamaEngine/Assets/AssetCooker.cs` | 1504 |
| `GetCookedExtension` | `PlatformAssetPathMapper` | `static string GetCookedExtension(AssetType assetType)` | `YamaEngine/Assets/AssetCooker.cs` | 1483 |
| `GetDependencies` | `AssetDependencyGraphV2` | `IReadOnlyList<string> GetDependencies(string asset)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 118 |
| `GetDependencies` | `GlobalAssetDatabase` | `Guid[] GetDependencies(Guid guid)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 713 |
| `GetDependents` | `AssetDependencyGraphV2` | `IReadOnlyList<string> GetDependents(string asset)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 121 |
| `GetDirectDependencies` | `AssetDependencyGraph` | `IEnumerable<string> GetDirectDependencies(string nodeId)` | `YamaEngine/Assets/AssetDependencyGraph.cs` | 35 |
| `GetDirectDependents` | `AssetDependencyGraph` | `IEnumerable<string> GetDirectDependents(string nodeId)` | `YamaEngine/Assets/AssetDependencyGraph.cs` | 42 |
| `GetFormatForFile` | `InterchangeSettings` | `string GetFormatForFile(string filePath)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2945 |
| `GetHashCode` | `ObjFaceVertex` | `override int GetHashCode()` | `YamaEngine/Assets/ObjImporter.cs` | 44 |
| `GetMesh` | `EngineContent` | `ProceduralMesh? GetMesh(string name)` | `YamaEngine/Assets/EngineContent.cs` | 816 |
| `GetMeshData` | `AssetDatabase` | `DCC.DCCMeshData? GetMeshData(string cacheKey)` | `YamaEngine/Assets/AssetDatabase.cs` | 482 |
| `GetMetadata` | `InterchangeBaseNode` | `string GetMetadata(string key, string defaultValue = "")` | `YamaEngine/Assets/InterchangeSystem.cs` | 175 |
| `GetNode` | `InterchangeBaseNodeContainer` | `InterchangeBaseNode? GetNode(string uid)` | `YamaEngine/Assets/InterchangeSystem.cs` | 231 |
| `GetNodesByType` | `InterchangeBaseNodeContainer` | `List<InterchangeBaseNode> GetNodesByType(InterchangeAssetType type)` | `YamaEngine/Assets/InterchangeSystem.cs` | 251 |
| `GetNumComponents` | `GlTFAccessor` | `int GetNumComponents()` | `YamaEngine/Assets/glTFImporter.cs` | 148 |
| `GetPathMapper` | `AssetCooker` | `PlatformAssetPathMapper GetPathMapper()` | `YamaEngine/Assets/AssetCooker.cs` | 1884 |
| `GetPlatformConfig` | `AssetCooker` | `CookPlatformConfig GetPlatformConfig()` | `YamaEngine/Assets/AssetCooker.cs` | 1889 |
| `GetProjectionMatrix` | `CameraComponent` | `Matrix4x4 GetProjectionMatrix()` | `YamaEngine/Assets/AssetDatabase.cs` | 208 |
| `GetReferenceCount` | `GlobalAssetDatabase` | `int GetReferenceCount(Guid guid)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 829 |
| `GetReferences` | `GlobalAssetDatabase` | `Guid[] GetReferences(Guid guid)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 744 |
| `GetRoots` | `InterchangeBaseNodeContainer` | `List<InterchangeBaseNode> GetRoots()` | `YamaEngine/Assets/InterchangeSystem.cs` | 235 |
| `GetSelectedObjects` | `AssetDatabase` | `List<SceneObject> GetSelectedObjects()` | `YamaEngine/Assets/AssetDatabase.cs` | 610 |
| `GetShader` | `EngineContent` | `LoadedShader? GetShader(string name)` | `YamaEngine/Assets/EngineContent.cs` | 807 |
| `GetTexture` | `EngineContent` | `LoadedTexture? GetTexture(string name)` | `YamaEngine/Assets/EngineContent.cs` | 798 |
| `GetTransitiveClosure` | `AssetDependencySerializer` | `static List<string> GetTransitiveClosure(AssetDependencyGraph graph, string assetId)` | `YamaEngine/Assets/AssetCooker.cs` | 1353 |
| `GetTransitiveDependencies` | `AssetDependencyGraph` | `IEnumerable<string> GetTransitiveDependencies(string nodeId)` | `YamaEngine/Assets/AssetDependencyGraph.cs` | 49 |
| `GetViewProjectionMatrix` | `CameraComponent` | `Matrix4x4 GetViewProjectionMatrix()` | `YamaEngine/Assets/AssetDatabase.cs` | 215 |
| `GlbMagic` | `GlbHeader` | `static readonly uint GlbMagic = 0x46546C67; // "glTF" little-endian` | `YamaEngine/Assets/glTFImporter.cs` | 36 |
| `GlobalCompressionRatio` | `CookReport` | `float GlobalCompressionRatio` | `YamaEngine/Assets/AssetCooker.cs` | 404 |
| `GpuIndexBuffer` | `ProceduralMesh` | `RHIBuffer? GpuIndexBuffer` | `YamaEngine/Assets/EngineContent.cs` | 402 |
| `GpuTexture` | `LoadedTexture` | `RHITexture? GpuTexture` | `YamaEngine/Assets/ResourceLoader.cs` | 272 |
| `GpuVertexBuffer` | `ProceduralMesh` | `RHIBuffer? GpuVertexBuffer` | `YamaEngine/Assets/EngineContent.cs` | 399 |
| `Guid` | `AssetMeta` | `string Guid` | `YamaEngine/Assets/AssetMeta.cs` | 7 |
| `Guid` | `AssetMetadata` | `Guid Guid` | `YamaEngine/Assets/AssetDatabase.cs` | 38 |
| `Hash` | `AssetMetadata` | `string Hash = string.Empty` | `YamaEngine/Assets/AssetDatabase.cs` | 46 |
| `HdrFormat` | `CookPlatformConfig` | `TextureCompressionFormat HdrFormat` | `YamaEngine/Assets/AssetCooker.cs` | 237 |
| `Height` | `InterchangeTextureNode` | `int Height` | `YamaEngine/Assets/InterchangeSystem.cs` | 417 |
| `Height` | `LoadedTexture` | `int Height` | `YamaEngine/Assets/ResourceLoader.cs` | 278 |
| `Height` | `TextureAsset` | `int Height` | `YamaEngine/Assets/InterchangeSystem.cs` | 2565 |
| `IAssetComponent` | `SceneObject` | `T? GetComponent<T>() where T : class, IAssetComponent` | `YamaEngine/Assets/AssetDatabase.cs` | 94 |
| `Id` | `DependencyNodeEntry` | `string Id` | `YamaEngine/Assets/AssetCooker.cs` | 1376 |
| `Id` | `TextAssetImporterV2` | `string Id` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 61 |
| `IlluminationModel` | `ObjMaterial` | `int IlluminationModel` | `YamaEngine/Assets/ObjImporter.cs` | 153 |
| `Images` | `GlTFModel` | `List<GlTFImage>? Images` | `YamaEngine/Assets/glTFImporter.cs` | 90 |
| `Import` | `GenericAssetImporter` | `AssetImportResult Import(string filePath, Guid guid, string virtualPath)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 1261 |
| `Import` | `GlobalAssetDatabase` | `AssetEntry? Import(string filePath)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 533 |
| `Import` | `TextAssetImporterV2` | `AssetImportArtifact Import(AssetImportInput input, AssetImportContext context)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 64 |
| `ImportAsset` | `AssetDatabase` | `AssetMetadata? ImportAsset(string sourceFile, AssetType type = AssetType.Unknown)` | `YamaEngine/Assets/AssetDatabase.cs` | 338 |
| `ImportAsync` | `GlobalAssetDatabase` | `Task<AssetEntry?> ImportAsync(string filePath, CancellationToken cancellationToken = default)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 585 |
| `ImportChanged` | `AssetImportPipelineV2` | `IReadOnlyList<AssetImportArtifact> ImportChanged(IEnumerable<string> sourceFiles, string artifactRoot)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 181 |
| `ImportFromInterchange` | `MeshImporterBridge` | `List<MeshGpuResource> ImportFromInterchange(string filePath, RHIDevice device)` | `YamaEngine/Assets/MeshImporterBridge.cs` | 139 |
| `ImportFromInterchangeAsync` | `MeshImporterBridge` | `async Task<List<MeshGpuResource>> ImportFromInterchangeAsync(string filePath, RHIDevice device)` | `YamaEngine/Assets/MeshImporterBridge.cs` | 184 |
| `ImportMaterialFromInterchange` | `MaterialImporterBridge` | `MaterialAsset ImportMaterialFromInterchange(InterchangeMaterialNode node, string basePath)` | `YamaEngine/Assets/MaterialImporterBridge.cs` | 44 |
| `ImportQueue` | `ImportQueue` | `ImportQueue(int maxParallelism = 4)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 170 |
| `ImportQueueInstance` | `GlobalAssetDatabase` | `ImportQueue ImportQueueInstance` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 365 |
| `ImportSettings` | `AssetMeta` | `Dictionary<string, string> ImportSettings` | `YamaEngine/Assets/AssetMeta.cs` | 12 |
| `ImportTime` | `AssetEntry` | `DateTime ImportTime` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 63 |
| `ImportedAt` | `AssetMetadata` | `DateTime ImportedAt` | `YamaEngine/Assets/AssetDatabase.cs` | 44 |
| `ImportedAtUtc` | `AssetMeta` | `DateTime ImportedAtUtc` | `YamaEngine/Assets/AssetMeta.cs` | 10 |
| `Index` | `GlTFTextureInfo` | `int Index` | `YamaEngine/Assets/glTFImporter.cs` | 226 |
| `IndexBuffer` | `LoadedModel` | `RHIBuffer? IndexBuffer` | `YamaEngine/Assets/ResourceLoader.cs` | 402 |
| `IndexCount` | `LoadedModel` | `int IndexCount` | `YamaEngine/Assets/ResourceLoader.cs` | 408 |
| `IndexCount` | `ModelSubMesh` | `int IndexCount` | `YamaEngine/Assets/glTFImporter.cs` | 277 |
| `IndexCount` | `ObjObject` | `int IndexCount` | `YamaEngine/Assets/ObjImporter.cs` | 83 |
| `IndexCount` | `SubMeshRange` | `readonly int IndexCount` | `YamaEngine/Assets/MeshImporterBridge.cs` | 71 |
| `IndexStart` | `ModelSubMesh` | `int IndexStart` | `YamaEngine/Assets/glTFImporter.cs` | 270 |
| `Indices` | `GlTFPrimitive` | `int? Indices` | `YamaEngine/Assets/glTFImporter.cs` | 130 |
| `Indices` | `ModelSubMesh` | `uint[] Indices` | `YamaEngine/Assets/glTFImporter.cs` | 267 |
| `Indices` | `ObjObject` | `uint[] Indices` | `YamaEngine/Assets/ObjImporter.cs` | 74 |
| `Indices` | `ProceduralMesh` | `uint[] Indices` | `YamaEngine/Assets/EngineContent.cs` | 396 |
| `Initialize` | `GlobalAssetDatabase` | `static void Initialize(string projectRoot, int maxImportParallelism = 4)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 385 |
| `InnerAngle` | `LightComponent` | `float InnerAngle = 30f` | `YamaEngine/Assets/AssetDatabase.cs` | 242 |
| `Input` | `ScriptGlobals` | `ScriptInput Input` | `YamaEngine/Assets/ScriptComponent.cs` | 28 |
| `Instance` | `GlobalAssetDatabase` | `static GlobalAssetDatabase Instance` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 374 |
| `Instance` | `VFileSystem` | `static VFileSystem Instance` | `YamaEngine/Assets/FileSystem.cs` | 623 |
| `Intensity` | `LightComponent` | `float Intensity = 1.0f` | `YamaEngine/Assets/AssetDatabase.cs` | 240 |
| `InterchangeAnimationNode` | `InterchangeAnimationNode` | `InterchangeAnimationNode()` | `YamaEngine/Assets/InterchangeSystem.cs` | 452 |
| `InterchangeBaseNode` | `InterchangeBaseNodeContainer` | `List<T> GetNodes<T>() where T : InterchangeBaseNode` | `YamaEngine/Assets/InterchangeSystem.cs` | 247 |
| `InterchangeBoneWeight` | `InterchangeBoneWeight` | `InterchangeBoneWeight(string b0, float w0, string b1 = "", float w1 = 0f, string b2 = "", float w2 = 0f, string b3 = "", float w3 = 0f)` | `YamaEngine/Assets/InterchangeSystem.cs` | 354 |
| `InterchangeJobManager` | `InterchangeJobManager` | `InterchangeJobManager(AssetDatabase database, InterchangeSettings? settings = null)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2692 |
| `InterchangeMaterialNode` | `InterchangeMaterialNode` | `InterchangeMaterialNode()` | `YamaEngine/Assets/InterchangeSystem.cs` | 387 |
| `InterchangeMeshNode` | `InterchangeMeshNode` | `InterchangeMeshNode()` | `YamaEngine/Assets/InterchangeSystem.cs` | 341 |
| `InterchangeSceneNode` | `InterchangeSceneNode` | `InterchangeSceneNode()` | `YamaEngine/Assets/InterchangeSystem.cs` | 308 |
| `InterchangeSkeletonNode` | `InterchangeSkeletonNode` | `InterchangeSkeletonNode()` | `YamaEngine/Assets/InterchangeSystem.cs` | 465 |
| `InterchangeTextureNode` | `InterchangeTextureNode` | `InterchangeTextureNode()` | `YamaEngine/Assets/InterchangeSystem.cs` | 420 |
| `InterchangeTranslator` | `InterchangeTranslator` | `InterchangeTranslator(AssetDatabase database)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2967 |
| `IsCompleted` | `ResourceRequest` | `bool IsCompleted` | `YamaEngine/Assets/ResourceLoader.cs` | 53 |
| `IsEnabled` | `MountPoint` | `bool IsEnabled` | `YamaEngine/Assets/FileSystem.cs` | 50 |
| `IsFloat` | `GlTFAccessor` | `bool IsFloat` | `YamaEngine/Assets/glTFImporter.cs` | 180 |
| `IsFloat` | `ResourceLoader` | `bool IsFloat` | `YamaEngine/Assets/ResourceLoader.cs` | 881 |
| `IsInitialized` | `GlobalAssetDatabase` | `static bool IsInitialized` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 378 |
| `IsKeyDown` | `ScriptInput` | `bool IsKeyDown(string key)` | `YamaEngine/Assets/ScriptComponent.cs` | 44 |
| `IsKeyPressed` | `ScriptInput` | `bool IsKeyPressed(string key)` | `YamaEngine/Assets/ScriptComponent.cs` | 53 |
| `IsKinematic` | `RigidbodyComponent` | `bool IsKinematic` | `YamaEngine/Assets/AssetDatabase.cs` | 267 |
| `IsLoaded` | `AssetEntry` | `bool IsLoaded` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 75 |
| `IsMain` | `CameraComponent` | `bool IsMain` | `YamaEngine/Assets/AssetDatabase.cs` | 203 |
| `IsPlaying` | `ObjectAnimatorComponent` | `bool IsPlaying` | `YamaEngine/Assets/ObjectAnimatorComponent.cs` | 31 |
| `IsReferenced` | `GlobalAssetDatabase` | `bool IsReferenced(Guid guid)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 823 |
| `IsSelected` | `SceneObject` | `bool IsSelected` | `YamaEngine/Assets/AssetDatabase.cs` | 61 |
| `IsUnsignedByte` | `GlTFAccessor` | `bool IsUnsignedByte` | `YamaEngine/Assets/glTFImporter.cs` | 179 |
| `IsUnsignedInt` | `GlTFAccessor` | `bool IsUnsignedInt` | `YamaEngine/Assets/glTFImporter.cs` | 177 |
| `IsUnsignedShort` | `GlTFAccessor` | `bool IsUnsignedShort` | `YamaEngine/Assets/glTFImporter.cs` | 178 |
| `IsVisible` | `SceneObject` | `bool IsVisible = true` | `YamaEngine/Assets/AssetDatabase.cs` | 60 |
| `JobType` | `InterchangeJob` | `InterchangeJobType JobType = InterchangeJobType.Import` | `YamaEngine/Assets/InterchangeSystem.cs` | 2641 |
| `JsonChunkType` | `GlbChunk` | `static readonly uint JsonChunkType = 0x4E4F534A; // "JSON"` | `YamaEngine/Assets/glTFImporter.cs` | 67 |
| `KeyframeReductionThreshold` | `AnimationCookSettings` | `float KeyframeReductionThreshold` | `YamaEngine/Assets/AssetCooker.cs` | 196 |
| `Keyframes` | `ObjectAnimationClip` | `List<ObjectKeyframe> Keyframes` | `YamaEngine/Assets/ObjectAnimationClip.cs` | 42 |
| `LODReductionRatio` | `OptimizationPipeline` | `float LODReductionRatio = 1.0f` | `YamaEngine/Assets/InterchangeSystem.cs` | 802 |
| `LastAccessTime` | `ResourceCache` | `DateTime LastAccessTime` | `YamaEngine/Assets/ResourceLoader.cs` | 110 |
| `LastError` | `ScriptComponent` | `string LastError` | `YamaEngine/Assets/ScriptComponent.cs` | 83 |
| `LastModified` | `AssetMetadata` | `DateTime LastModified` | `YamaEngine/Assets/AssetDatabase.cs` | 45 |
| `LastModifiedTime` | `AssetEntry` | `DateTime LastModifiedTime` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 66 |
| `Layer` | `SceneObject` | `int Layer = 0` | `YamaEngine/Assets/AssetDatabase.cs` | 62 |
| `LengthSeconds` | `ObjectAnimationClip` | `float LengthSeconds` | `YamaEngine/Assets/ObjectAnimationClip.cs` | 40 |
| `LibraryPath` | `AssetDatabase` | `string LibraryPath` | `YamaEngine/Assets/AssetDatabase.cs` | 299 |
| `LightComponent` | `SceneObject` | `YamaEngine.ECS.LightComponent? LightComponent` | `YamaEngine/Assets/AssetDatabase.cs` | 108 |
| `LightType` | `LightComponent` | `string LightType = "Directional"` | `YamaEngine/Assets/AssetDatabase.cs` | 238 |
| `LinearSimplification` | `AnimationCookSettings` | `bool LinearSimplification` | `YamaEngine/Assets/AssetCooker.cs` | 202 |
| `Load` | `FbxImportResult` | `FbxImportResult Load(string path)` | `YamaEngine/Assets/FBXTextImporter.cs` | 513 |
| `Load` | `GlTFLoader` | `static LoadedModel Load(string path)` | `YamaEngine/Assets/glTFImporter.cs` | 367 |
| `Load` | `OBJImporter` | `LoadedModel Load(string path)` | `YamaEngine/Assets/FBXTextImporter.cs` | 32 |
| `Load` | `ObjLoader` | `static LoadedObjModel Load(string path)` | `YamaEngine/Assets/ObjImporter.cs` | 308 |
| `LoadAsync` | `FbxImportResult` | `System.Threading.Tasks.Task<FbxImportResult> LoadAsync(string path)` | `YamaEngine/Assets/FBXTextImporter.cs` | 552 |
| `LoadAsync` | `ResourceLoader` | `void LoadAsync(ResourceRequest request)` | `YamaEngine/Assets/ResourceLoader.cs` | 686 |
| `LoadAudio` | `ResourceLoader` | `LoadedAudio LoadAudio(string path)` | `YamaEngine/Assets/ResourceLoader.cs` | 618 |
| `LoadManifest` | `GlobalAssetDatabase` | `bool LoadManifest(string? filePath = null)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 1033 |
| `LoadModel` | `ResourceLoader` | `LoadedModel LoadModel(string path)` | `YamaEngine/Assets/ResourceLoader.cs` | 665 |
| `LoadMtl` | `ObjLoader` | `static Dictionary<string, ObjMaterial> LoadMtl(string path)` | `YamaEngine/Assets/ObjImporter.cs` | 328 |
| `LoadScene` | `AssetDatabase` | `bool LoadScene(string filePath)` | `YamaEngine/Assets/AssetDatabase.cs` | 667 |
| `LoadShader` | `ResourceLoader` | `LoadedShader LoadShader(string path, string entryPoint = "main", string? shaderModel = null)` | `YamaEngine/Assets/ResourceLoader.cs` | 597 |
| `LoadShaderAsync` | `ResourceLoader` | `void LoadShaderAsync(string path, int priority = 0,` | `YamaEngine/Assets/ResourceLoader.cs` | 715 |
| `LoadSignature` | `AssetSigner` | `static AssetSignature LoadSignature(string signaturePath)` | `YamaEngine/Assets/AssetCooker.cs` | 1601 |
| `LoadTexture` | `ResourceLoader` | `LoadedTexture LoadTexture(string path)` | `YamaEngine/Assets/ResourceLoader.cs` | 505 |
| `LoadTextureAsync` | `ResourceLoader` | `void LoadTextureAsync(string path, int priority = 0,` | `YamaEngine/Assets/ResourceLoader.cs` | 701 |
| `LoadedAssetCount` | `GlobalAssetDatabase` | `int LoadedAssetCount` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 359 |
| `LoadedAudio` | `LoadedAudio` | `LoadedAudio(byte[] data, AudioFormat format, int sampleRate, int channels,` | `YamaEngine/Assets/ResourceLoader.cs` | 367 |
| `LoadedModel` | `LoadedModel` | `LoadedModel(string sourcePath = "")` | `YamaEngine/Assets/ResourceLoader.cs` | 434 |
| `LoadedShader` | `LoadedShader` | `LoadedShader(string sourceCode, string entryPoint, string shaderModel, string sourcePath)` | `YamaEngine/Assets/ResourceLoader.cs` | 331 |
| `LoadedTexture` | `LoadedTexture` | `LoadedTexture(RHITexture? gpuTexture, int width, int height, int mipLevels,` | `YamaEngine/Assets/ResourceLoader.cs` | 292 |
| `LocalMatrix` | `InterchangeSceneNode` | `Matrix4x4 LocalMatrix` | `YamaEngine/Assets/InterchangeSystem.cs` | 311 |
| `LocalPosition` | `Bone` | `Vector3 LocalPosition = Vector3.Zero` | `YamaEngine/Assets/InterchangeSystem.cs` | 2595 |
| `LocalPosition` | `InterchangeBone` | `Vector3 LocalPosition = Vector3.Zero` | `YamaEngine/Assets/InterchangeSystem.cs` | 476 |
| `LocalPosition` | `SceneObject` | `Vector3 LocalPosition = Vector3.Zero` | `YamaEngine/Assets/AssetDatabase.cs` | 67 |
| `LocalRotation` | `Bone` | `Quaternion LocalRotation = Quaternion.Identity` | `YamaEngine/Assets/InterchangeSystem.cs` | 2596 |
| `LocalRotation` | `InterchangeBone` | `Quaternion LocalRotation = Quaternion.Identity` | `YamaEngine/Assets/InterchangeSystem.cs` | 478 |
| `LocalRotation` | `SceneObject` | `Quaternion LocalRotation = Quaternion.Identity` | `YamaEngine/Assets/AssetDatabase.cs` | 68 |
| `LocalScale` | `Bone` | `Vector3 LocalScale = Vector3.One` | `YamaEngine/Assets/InterchangeSystem.cs` | 2597 |
| `LocalScale` | `InterchangeBone` | `Vector3 LocalScale = Vector3.One` | `YamaEngine/Assets/InterchangeSystem.cs` | 480 |
| `LocalScale` | `SceneObject` | `Vector3 LocalScale = Vector3.One` | `YamaEngine/Assets/AssetDatabase.cs` | 69 |
| `LocalToWorldMatrix` | `SceneObject` | `Matrix4x4 LocalToWorldMatrix` | `YamaEngine/Assets/AssetDatabase.cs` | 89 |
| `LocalTransform` | `LoadedNode` | `Matrix4x4 LocalTransform` | `YamaEngine/Assets/glTFImporter.cs` | 344 |
| `LodCount` | `MeshCookSettings` | `int LodCount` | `YamaEngine/Assets/AssetCooker.cs` | 154 |
| `LodScreenRatios` | `MeshCookSettings` | `float[] LodScreenRatios` | `YamaEngine/Assets/AssetCooker.cs` | 156 |
| `Log` | `ScriptGlobals` | `void Log(object? message)` | `YamaEngine/Assets/ScriptComponent.cs` | 31 |
| `Looping` | `ObjectAnimationClip` | `bool Looping` | `YamaEngine/Assets/ObjectAnimationClip.cs` | 41 |
| `LruNode` | `ResourceCache` | `LinkedListNode<string> LruNode` | `YamaEngine/Assets/ResourceLoader.cs` | 111 |
| `Magic` | `GlbHeader` | `uint Magic` | `YamaEngine/Assets/glTFImporter.cs` | 28 |
| `MapToRuntimePath` | `PlatformAssetPathMapper` | `string MapToRuntimePath(string editorAssetPath, AssetType assetType)` | `YamaEngine/Assets/AssetCooker.cs` | 1435 |
| `Mass` | `RigidbodyComponent` | `float Mass = 1f` | `YamaEngine/Assets/AssetDatabase.cs` | 268 |
| `Material` | `GlTFPrimitive` | `int? Material` | `YamaEngine/Assets/glTFImporter.cs` | 131 |
| `Material` | `ModelSubMesh` | `LoadedMaterial Material` | `YamaEngine/Assets/glTFImporter.cs` | 293 |
| `Material` | `ObjObject` | `ObjMaterial Material` | `YamaEngine/Assets/ObjImporter.cs` | 86 |
| `MaterialAssetPath` | `SceneObject` | `string MaterialAssetPath = string.Empty` | `YamaEngine/Assets/AssetDatabase.cs` | 75 |
| `MaterialImporterBridge` | `MaterialImporterBridge` | `MaterialImporterBridge(AssetDatabase assetDatabase)` | `YamaEngine/Assets/MaterialImporterBridge.cs` | 29 |
| `MaterialIndex` | `ModelSubMesh` | `int MaterialIndex` | `YamaEngine/Assets/glTFImporter.cs` | 290 |
| `MaterialIndex` | `SubMeshRange` | `readonly int MaterialIndex` | `YamaEngine/Assets/MeshImporterBridge.cs` | 73 |
| `MaterialName` | `OBJSourceParser` | `string MaterialName = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 1473 |
| `MaterialName` | `ObjObject` | `string MaterialName` | `YamaEngine/Assets/ObjImporter.cs` | 62 |
| `MaterialPath` | `SceneObject` | `string MaterialPath` | `YamaEngine/Assets/AssetDatabase.cs` | 77 |
| `MaterialPipeline` | `MaterialPipeline` | `MaterialPipeline()` | `YamaEngine/Assets/InterchangeSystem.cs` | 734 |
| `Materials` | `GlTFModel` | `List<GlTFMaterial>? Materials` | `YamaEngine/Assets/glTFImporter.cs` | 88 |
| `Materials` | `LoadedModel` | `List<LoadedMaterial> Materials` | `YamaEngine/Assets/ResourceLoader.cs` | 429 |
| `Materials` | `LoadedObjModel` | `Dictionary<string, ObjMaterial> Materials` | `YamaEngine/Assets/ObjImporter.cs` | 239 |
| `Matrix` | `GlTFNode` | `float[]? Matrix` | `YamaEngine/Assets/glTFImporter.cs` | 113 |
| `Max` | `AABB` | `Vector3 Max` | `YamaEngine/Assets/MeshImporterBridge.cs` | 30 |
| `Max` | `GlTFAccessor` | `float[]? Max` | `YamaEngine/Assets/glTFImporter.cs` | 143 |
| `MaxItems` | `ResourceCache` | `int MaxItems` | `YamaEngine/Assets/ResourceLoader.cs` | 99 |
| `MaxMipLevels` | `TextureCookSettings` | `int MaxMipLevels` | `YamaEngine/Assets/AssetCooker.cs` | 125 |
| `MaxResolution` | `TextureCookSettings` | `int MaxResolution` | `YamaEngine/Assets/AssetCooker.cs` | 139 |
| `MaxTextureResolution` | `CookPlatformConfig` | `int MaxTextureResolution` | `YamaEngine/Assets/AssetCooker.cs` | 245 |
| `MergeDuplicateVertices` | `MeshPipeline` | `bool MergeDuplicateVertices = true` | `YamaEngine/Assets/InterchangeSystem.cs` | 596 |
| `MergeDuplicates` | `MeshPipeline` | `static void MergeDuplicates(InterchangeMeshNode mesh)` | `YamaEngine/Assets/InterchangeSystem.cs` | 626 |
| `MergeInstances` | `MaterialCookSettings` | `bool MergeInstances` | `YamaEngine/Assets/AssetCooker.cs` | 219 |
| `MergeSameMaterialMeshes` | `OptimizationPipeline` | `bool MergeSameMaterialMeshes = true` | `YamaEngine/Assets/InterchangeSystem.cs` | 800 |
| `Mesh` | `GlTFNode` | `int? Mesh` | `YamaEngine/Assets/glTFImporter.cs` | 114 |
| `MeshAssetPath` | `SceneObject` | `string MeshAssetPath = string.Empty` | `YamaEngine/Assets/AssetDatabase.cs` | 74 |
| `MeshImporterBridge` | `MeshImporterBridge` | `MeshImporterBridge(AssetDatabase assetDatabase)` | `YamaEngine/Assets/MeshImporterBridge.cs` | 120 |
| `MeshIndex` | `LoadedNode` | `int MeshIndex` | `YamaEngine/Assets/glTFImporter.cs` | 346 |
| `MeshPipeline` | `MeshPipeline` | `MeshPipeline()` | `YamaEngine/Assets/InterchangeSystem.cs` | 607 |
| `Meshes` | `GlTFModel` | `List<GlTFMesh>? Meshes` | `YamaEngine/Assets/glTFImporter.cs` | 84 |
| `Message` | `InterchangeJob` | `string Message = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 2655 |
| `Meta` | `AssetEntry` | `Dictionary<string, object> Meta` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 72 |
| `Metadata` | `InterchangeFactoryResult` | `AssetMetadata? Metadata` | `YamaEngine/Assets/InterchangeSystem.cs` | 2287 |
| `Metallic` | `DefaultMaterial` | `float Metallic` | `YamaEngine/Assets/EngineContent.cs` | 314 |
| `Metallic` | `InterchangeMaterialNode` | `float Metallic = 0f` | `YamaEngine/Assets/InterchangeSystem.cs` | 367 |
| `Metallic` | `MaterialAsset` | `float Metallic = 0f` | `YamaEngine/Assets/InterchangeSystem.cs` | 2546 |
| `Metallic` | `ObjMaterial` | `float Metallic` | `YamaEngine/Assets/ObjImporter.cs` | 129 |
| `Metallic` | `SceneObject` | `float Metallic` | `YamaEngine/Assets/AssetDatabase.cs` | 79 |
| `MetallicFactor` | `GlTFPBRMetallicRoughness` | `double? MetallicFactor` | `YamaEngine/Assets/glTFImporter.cs` | 218 |
| `MetallicFactor` | `LoadedMaterial` | `float MetallicFactor` | `YamaEngine/Assets/glTFImporter.cs` | 307 |
| `MetallicMap` | `ObjMaterial` | `string? MetallicMap` | `YamaEngine/Assets/ObjImporter.cs` | 144 |
| `MetallicRoughness` | `Slots` | `const string MetallicRoughness = "MetallicRoughness"` | `YamaEngine/Assets/InterchangeSystem.cs` | 393 |
| `MetallicRoughnessTexture` | `GlTFPBRMetallicRoughness` | `GlTFTextureInfo? MetallicRoughnessTexture` | `YamaEngine/Assets/glTFImporter.cs` | 221 |
| `MetallicRoughnessTexturePath` | `LoadedMaterial` | `string? MetallicRoughnessTexturePath` | `YamaEngine/Assets/glTFImporter.cs` | 331 |
| `MetallicTexture` | `ObjMaterial` | `string? MetallicTexture` | `YamaEngine/Assets/ObjImporter.cs` | 199 |
| `MimeType` | `GlTFImage` | `string? MimeType` | `YamaEngine/Assets/glTFImporter.cs` | 240 |
| `Min` | `AABB` | `Vector3 Min` | `YamaEngine/Assets/MeshImporterBridge.cs` | 28 |
| `Min` | `GlTFAccessor` | `float[]? Min` | `YamaEngine/Assets/glTFImporter.cs` | 144 |
| `MipLevels` | `LoadedTexture` | `int MipLevels` | `YamaEngine/Assets/ResourceLoader.cs` | 281 |
| `MipmapFilter` | `TextureCookSettings` | `string MipmapFilter` | `YamaEngine/Assets/AssetCooker.cs` | 137 |
| `MissingReferences` | `AssetDependencyGraph` | `List<AssetMissingReference> MissingReferences` | `YamaEngine/Assets/AssetDependencyGraph.cs` | 16 |
| `MissingReferences` | `DependencyManifest` | `List<MissingRefEntry> MissingReferences` | `YamaEngine/Assets/AssetCooker.cs` | 1367 |
| `Mode` | `GlTFPrimitive` | `string? Mode` | `YamaEngine/Assets/glTFImporter.cs` | 132 |
| `Model` | `FbxImportResult` | `LoadedModel? Model` | `YamaEngine/Assets/FBXTextImporter.cs` | 505 |
| `Model` | `ObjLoader` | `LoadedObjModel Model` | `YamaEngine/Assets/ObjImporter.cs` | 913 |
| `Mount` | `VFileSystem` | `void Mount(MountPoint mount)` | `YamaEngine/Assets/FileSystem.cs` | 140 |
| `MountCount` | `VFileSystem` | `int MountCount` | `YamaEngine/Assets/FileSystem.cs` | 88 |
| `MountDirectory` | `VFileSystem` | `MountPoint MountDirectory(string virtualPath, string physicalDirectory, int priority = 0)` | `YamaEngine/Assets/FileSystem.cs` | 105 |
| `MountMemory` | `VFileSystem` | `MountPoint MountMemory(string virtualPath, int priority = 20)` | `YamaEngine/Assets/FileSystem.cs` | 130 |
| `MountPakFile` | `VFileSystem` | `MountPoint MountPakFile(string virtualPath, string pakFilePath, int priority = 10)` | `YamaEngine/Assets/FileSystem.cs` | 115 |
| `MountPoint` | `MountPoint` | `MountPoint(string virtualPath, string physicalPath, MountType type, int priority = 0)` | `YamaEngine/Assets/FileSystem.cs` | 61 |
| `Name` | `AnimationClipAsset` | `string Name = "Animation"` | `YamaEngine/Assets/InterchangeSystem.cs` | 2571 |
| `Name` | `AssetMetadata` | `string Name = string.Empty` | `YamaEngine/Assets/AssetDatabase.cs` | 41 |
| `Name` | `Bone` | `string Name = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 2593 |
| `Name` | `CameraComponent` | `string Name` | `YamaEngine/Assets/AssetDatabase.cs` | 198 |
| `Name` | `DefaultMaterial` | `string Name` | `YamaEngine/Assets/EngineContent.cs` | 308 |
| `Name` | `DependencyNodeEntry` | `string Name` | `YamaEngine/Assets/AssetCooker.cs` | 1380 |
| `Name` | `GlTFImage` | `string? Name` | `YamaEngine/Assets/glTFImporter.cs` | 242 |
| `Name` | `GlTFMaterial` | `string? Name` | `YamaEngine/Assets/glTFImporter.cs` | 204 |
| `Name` | `GlTFMesh` | `string? Name` | `YamaEngine/Assets/glTFImporter.cs` | 124 |
| `Name` | `GlTFNode` | `string? Name` | `YamaEngine/Assets/glTFImporter.cs` | 117 |
| `Name` | `GlTFScene` | `string? Name` | `YamaEngine/Assets/glTFImporter.cs` | 104 |
| `Name` | `GlTFTexture` | `string? Name` | `YamaEngine/Assets/glTFImporter.cs` | 234 |
| `Name` | `ImportedMeshData` | `string Name = string.Empty` | `YamaEngine/Assets/MeshImporterBridge.cs` | 100 |
| `Name` | `InterchangeBone` | `string Name = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 472 |
| `Name` | `InterchangePipelineBase` | `string Name = "Pipeline"` | `YamaEngine/Assets/InterchangeSystem.cs` | 497 |
| `Name` | `LightComponent` | `string Name` | `YamaEngine/Assets/AssetDatabase.cs` | 237 |
| `Name` | `LoadedMaterial` | `string Name` | `YamaEngine/Assets/glTFImporter.cs` | 301 |
| `Name` | `LoadedModel` | `string Name` | `YamaEngine/Assets/ResourceLoader.cs` | 393 |
| `Name` | `LoadedNode` | `string Name` | `YamaEngine/Assets/glTFImporter.cs` | 343 |
| `Name` | `LoadedObjModel` | `string Name` | `YamaEngine/Assets/ObjImporter.cs` | 233 |
| `Name` | `MaterialAsset` | `string Name = "Material"` | `YamaEngine/Assets/InterchangeSystem.cs` | 2544 |
| `Name` | `ModelSubMesh` | `string Name` | `YamaEngine/Assets/glTFImporter.cs` | 255 |
| `Name` | `ObjMaterial` | `string Name` | `YamaEngine/Assets/ObjImporter.cs` | 99 |
| `Name` | `ObjObject` | `string Name` | `YamaEngine/Assets/ObjImporter.cs` | 59 |
| `Name` | `ObjectAnimationClip` | `string Name` | `YamaEngine/Assets/ObjectAnimationClip.cs` | 39 |
| `Name` | `ObjectAnimatorComponent` | `string Name` | `YamaEngine/Assets/ObjectAnimatorComponent.cs` | 16 |
| `Name` | `RigidbodyComponent` | `string Name` | `YamaEngine/Assets/AssetDatabase.cs` | 264 |
| `Name` | `SceneObject` | `string Name = "GameObject"` | `YamaEngine/Assets/AssetDatabase.cs` | 59 |
| `Name` | `ScriptComponent` | `string Name` | `YamaEngine/Assets/ScriptComponent.cs` | 71 |
| `Name` | `SkeletonAsset` | `string Name = "Skeleton"` | `YamaEngine/Assets/InterchangeSystem.cs` | 2588 |
| `Name` | `TextureAsset` | `string Name = "Texture"` | `YamaEngine/Assets/InterchangeSystem.cs` | 2560 |
| `NearClip` | `CameraComponent` | `float NearClip = 0.1f` | `YamaEngine/Assets/AssetDatabase.cs` | 200 |
| `NeedsImport` | `IncrementalImportDatabase` | `bool NeedsImport(string sourcePath)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 144 |
| `NeedsReimport` | `GenericAssetImporter` | `bool NeedsReimport(string filePath, string lastContentHash)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 1280 |
| `NewGuid` | `InterchangeJob` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Assets/InterchangeSystem.cs` | 2639 |
| `NewGuid` | `SceneObject` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Assets/AssetDatabase.cs` | 58 |
| `NewGuid` | `struct` | `static AssetGuid NewGuid()` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 13 |
| `NodeCount` | `InterchangeBaseNodeContainer` | `int NodeCount` | `YamaEngine/Assets/InterchangeSystem.cs` | 202 |
| `Nodes` | `AssetDependencyGraph` | `IReadOnlyList<AssetDependencyNode> Nodes` | `YamaEngine/Assets/AssetDependencyGraph.cs` | 12 |
| `Nodes` | `DependencyManifest` | `List<DependencyNodeEntry> Nodes` | `YamaEngine/Assets/AssetCooker.cs` | 1363 |
| `Nodes` | `GlTFModel` | `List<GlTFNode>? Nodes` | `YamaEngine/Assets/glTFImporter.cs` | 83 |
| `Nodes` | `GlTFScene` | `List<int>? Nodes` | `YamaEngine/Assets/glTFImporter.cs` | 103 |
| `Nodes` | `LoadedModel` | `List<LoadedNode> Nodes` | `YamaEngine/Assets/ResourceLoader.cs` | 396 |
| `Normal` | `ProceduralVertex` | `Vector3 Normal` | `YamaEngine/Assets/EngineContent.cs` | 372 |
| `Normal` | `Slots` | `const string Normal = "Normal"` | `YamaEngine/Assets/InterchangeSystem.cs` | 394 |
| `NormalMap` | `ObjMaterial` | `string? NormalMap` | `YamaEngine/Assets/ObjImporter.cs` | 135 |
| `NormalMapFormat` | `CookPlatformConfig` | `TextureCompressionFormat NormalMapFormat` | `YamaEngine/Assets/AssetCooker.cs` | 235 |
| `NormalScale` | `InterchangeMaterialNode` | `float NormalScale = 1f` | `YamaEngine/Assets/InterchangeSystem.cs` | 381 |
| `NormalScale` | `MaterialAsset` | `float NormalScale = 1f` | `YamaEngine/Assets/InterchangeSystem.cs` | 2553 |
| `NormalTexture` | `GlTFMaterial` | `GlTFTextureInfo? NormalTexture` | `YamaEngine/Assets/glTFImporter.cs` | 206 |
| `NormalTexture` | `ObjMaterial` | `string? NormalTexture` | `YamaEngine/Assets/ObjImporter.cs` | 187 |
| `NormalTexturePath` | `DefaultMaterial` | `string? NormalTexturePath` | `YamaEngine/Assets/EngineContent.cs` | 329 |
| `NormalTexturePath` | `LoadedMaterial` | `string? NormalTexturePath` | `YamaEngine/Assets/glTFImporter.cs` | 328 |
| `NormalTexturePath` | `ObjMaterial` | `string? NormalTexturePath` | `YamaEngine/Assets/ObjImporter.cs` | 189 |
| `NormalizePath` | `VFileSystem` | `static string NormalizePath(string path)` | `YamaEngine/Assets/FileSystem.cs` | 178 |
| `Normalized` | `GlTFAccessor` | `bool Normalized` | `YamaEngine/Assets/glTFImporter.cs` | 140 |
| `Normals` | `ModelSubMesh` | `float[]? Normals` | `YamaEngine/Assets/glTFImporter.cs` | 261 |
| `Normals` | `ObjObject` | `float[] Normals` | `YamaEngine/Assets/ObjImporter.cs` | 68 |
| `ORM` | `Slots` | `const string ORM = "ORM"` | `YamaEngine/Assets/InterchangeSystem.cs` | 398 |
| `ObjFaceVertex` | `ObjFaceVertex` | `ObjFaceVertex(int position, int texCoord, int normal)` | `YamaEngine/Assets/ObjImporter.cs` | 31 |
| `ObjectCount` | `AssetDatabase` | `int ObjectCount` | `YamaEngine/Assets/AssetDatabase.cs` | 293 |
| `ObjectKeyframe` | `ObjectKeyframe` | `ObjectKeyframe()` | `YamaEngine/Assets/ObjectAnimationClip.cs` | 22 |
| `ObjectKeyframe` | `ObjectKeyframe` | `ObjectKeyframe(float time, Vector3 position, Quaternion rotation, Vector3 scale)` | `YamaEngine/Assets/ObjectAnimationClip.cs` | 24 |
| `Objects` | `LoadedObjModel` | `List<ObjObject> Objects` | `YamaEngine/Assets/ObjImporter.cs` | 236 |
| `Occlusion` | `Slots` | `const string Occlusion = "Occlusion"` | `YamaEngine/Assets/InterchangeSystem.cs` | 396 |
| `OcclusionTexture` | `GlTFMaterial` | `GlTFTextureInfo? OcclusionTexture` | `YamaEngine/Assets/glTFImporter.cs` | 207 |
| `OnAssetCooked` | `AssetCooker` | `Action<AssetCookResult>? OnAssetCooked` | `YamaEngine/Assets/AssetCooker.cs` | 1678 |
| `OnAssetDeleted` | `AssetDatabase` | `event Action<string>? OnAssetDeleted` | `YamaEngine/Assets/AssetDatabase.cs` | 286 |
| `OnAssetDeleted` | `GlobalAssetDatabase` | `event Action<AssetEntry>? OnAssetDeleted` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 349 |
| `OnAssetImported` | `AssetDatabase` | `event Action<AssetMetadata>? OnAssetImported` | `YamaEngine/Assets/AssetDatabase.cs` | 284 |
| `OnAssetImported` | `GlobalAssetDatabase` | `event Action<AssetEntry>? OnAssetImported` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 346 |
| `OnAssetModified` | `GlobalAssetDatabase` | `event Action<AssetEntry>? OnAssetModified` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 352 |
| `OnAssetUpdated` | `AssetDatabase` | `event Action<AssetMetadata>? OnAssetUpdated` | `YamaEngine/Assets/AssetDatabase.cs` | 285 |
| `OnCompleted` | `ResourceRequest` | `Action<object?>? OnCompleted` | `YamaEngine/Assets/ResourceLoader.cs` | 41 |
| `OnDestroy` | `ScriptComponent` | `void OnDestroy()` | `YamaEngine/Assets/ScriptComponent.cs` | 129 |
| `OnFailed` | `ResourceRequest` | `Action<Exception?>? OnFailed` | `YamaEngine/Assets/ResourceLoader.cs` | 44 |
| `OnImportCompleted` | `ImportQueue` | `event Action<AssetEntry>? OnImportCompleted` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 165 |
| `OnImportFailed` | `ImportQueue` | `event Action<string, Exception>? OnImportFailed` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 168 |
| `OnJobCompleted` | `InterchangeJobManager` | `event Action<InterchangeJob>? OnJobCompleted` | `YamaEngine/Assets/InterchangeSystem.cs` | 2686 |
| `OnLog` | `InterchangeJobManager` | `event Action<InterchangeJob, string, string>? OnLog` | `YamaEngine/Assets/InterchangeSystem.cs` | 2684 |
| `OnObjectCreated` | `AssetDatabase` | `event Action<SceneObject>? OnObjectCreated` | `YamaEngine/Assets/AssetDatabase.cs` | 287 |
| `OnObjectSelected` | `AssetDatabase` | `event Action<SceneObject>? OnObjectSelected` | `YamaEngine/Assets/AssetDatabase.cs` | 288 |
| `OnProgress` | `AssetCooker` | `Action<int, int, string>? OnProgress` | `YamaEngine/Assets/AssetCooker.cs` | 1676 |
| `OnProgress` | `InterchangeJobManager` | `event Action<InterchangeJob, float, string>? OnProgress` | `YamaEngine/Assets/InterchangeSystem.cs` | 2682 |
| `OnSceneChanged` | `AssetDatabase` | `event Action? OnSceneChanged` | `YamaEngine/Assets/AssetDatabase.cs` | 289 |
| `OnStart` | `ScriptComponent` | `void OnStart()` | `YamaEngine/Assets/ScriptComponent.cs` | 99 |
| `OnUpdate` | `ScriptComponent` | `void OnUpdate(float dt)` | `YamaEngine/Assets/ScriptComponent.cs` | 108 |
| `Opacity` | `DefaultMaterial` | `float Opacity` | `YamaEngine/Assets/EngineContent.cs` | 323 |
| `Opacity` | `ObjMaterial` | `float Opacity` | `YamaEngine/Assets/ObjImporter.cs` | 168 |
| `OpacityTexture` | `ObjMaterial` | `string? OpacityTexture` | `YamaEngine/Assets/ObjImporter.cs` | 193 |
| `OpticalDensity` | `ObjMaterial` | `float OpticalDensity` | `YamaEngine/Assets/ObjImporter.cs` | 123 |
| `OptimizationPipeline` | `OptimizationPipeline` | `OptimizationPipeline()` | `YamaEngine/Assets/InterchangeSystem.cs` | 805 |
| `OptimizeIndexBuffer` | `MeshCookSettings` | `bool OptimizeIndexBuffer` | `YamaEngine/Assets/AssetCooker.cs` | 150 |
| `OptimizeVertexCache` | `MeshCookSettings` | `bool OptimizeVertexCache` | `YamaEngine/Assets/AssetCooker.cs` | 148 |
| `OptimizeVertexCacheOrder` | `MeshCooker` | `static int[] OptimizeVertexCacheOrder(int[] indices, int cacheSize = 32)` | `YamaEngine/Assets/AssetCooker.cs` | 834 |
| `Orientation` | `SceneObject` | `Quaternion Orientation` | `YamaEngine/Assets/AssetDatabase.cs` | 65 |
| `OriginalSize` | `AssetCookResult` | `long OriginalSize` | `YamaEngine/Assets/AssetCooker.cs` | 362 |
| `OuterAngle` | `LightComponent` | `float OuterAngle = 45f` | `YamaEngine/Assets/AssetDatabase.cs` | 243 |
| `OutputPath` | `AssetCookResult` | `string OutputPath` | `YamaEngine/Assets/AssetCooker.cs` | 358 |
| `Owner` | `ScriptGlobals` | `SceneObject Owner` | `YamaEngine/Assets/ScriptComponent.cs` | 22 |
| `PackToConstantBuffer` | `MaterialCookSettings` | `bool PackToConstantBuffer` | `YamaEngine/Assets/AssetCooker.cs` | 217 |
| `ParallelExecution` | `InterchangeJobManager` | `bool ParallelExecution = false` | `YamaEngine/Assets/InterchangeSystem.cs` | 2689 |
| `Parent` | `SceneObject` | `SceneObject? Parent` | `YamaEngine/Assets/AssetDatabase.cs` | 71 |
| `ParentGuid` | `SceneObject` | `string ParentGuid = string.Empty` | `YamaEngine/Assets/AssetDatabase.cs` | 87 |
| `ParentName` | `Bone` | `string ParentName = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 2594 |
| `ParentName` | `InterchangeBone` | `string ParentName = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 474 |
| `ParentUid` | `InterchangeBaseNode` | `string? ParentUid` | `YamaEngine/Assets/InterchangeSystem.cs` | 164 |
| `Parse` | `FBXSourceParser` | `InterchangeBaseNodeContainer Parse(string filePath)` | `YamaEngine/Assets/InterchangeSystem.cs` | 1292 |
| `Parse` | `GenericImageParser` | `InterchangeBaseNodeContainer Parse(string filePath)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2166 |
| `Parse` | `GlTFSourceParser` | `InterchangeBaseNodeContainer Parse(string filePath)` | `YamaEngine/Assets/InterchangeSystem.cs` | 1646 |
| `Parse` | `OBJSourceParser` | `InterchangeBaseNodeContainer Parse(string filePath)` | `YamaEngine/Assets/InterchangeSystem.cs` | 1368 |
| `Parse` | `USDSourceParser` | `InterchangeBaseNodeContainer Parse(string filePath)` | `YamaEngine/Assets/InterchangeSystem.cs` | 1317 |
| `ParseContext` | `ObjLoader` | `ParseContext(LoadedObjModel model)` | `YamaEngine/Assets/ObjImporter.cs` | 922 |
| `Parser` | `InterchangeJob` | `IInterchangeSourceParser? Parser` | `YamaEngine/Assets/InterchangeSystem.cs` | 2645 |
| `Parsers` | `InterchangeJobManager` | `Dictionary<string, IInterchangeSourceParser> Parsers` | `YamaEngine/Assets/InterchangeSystem.cs` | 2677 |
| `Path` | `AssetEntry` | `string Path` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 45 |
| `Path` | `ResourceRequest` | `string Path` | `YamaEngine/Assets/ResourceLoader.cs` | 32 |
| `Pause` | `ObjectAnimatorComponent` | `void Pause()` | `YamaEngine/Assets/ObjectAnimatorComponent.cs` | 48 |
| `PbrMetallicRoughness` | `GlTFMaterial` | `GlTFPBRMetallicRoughness? PbrMetallicRoughness` | `YamaEngine/Assets/glTFImporter.cs` | 205 |
| `PendingCount` | `ImportQueue` | `int PendingCount` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 159 |
| `PendingRequests` | `ResourceLoader` | `int PendingRequests` | `YamaEngine/Assets/ResourceLoader.cs` | 471 |
| `PhysicalPath` | `MountPoint` | `string PhysicalPath` | `YamaEngine/Assets/FileSystem.cs` | 44 |
| `PixelData` | `LoadedTexture` | `byte[]? PixelData` | `YamaEngine/Assets/ResourceLoader.cs` | 287 |
| `PixelShaderPath` | `DefaultMaterial` | `string? PixelShaderPath` | `YamaEngine/Assets/EngineContent.cs` | 335 |
| `Platform` | `CookPlatformConfig` | `CookTargetPlatform Platform` | `YamaEngine/Assets/AssetCooker.cs` | 231 |
| `Platform` | `CookReport` | `CookTargetPlatform Platform` | `YamaEngine/Assets/AssetCooker.cs` | 384 |
| `PlatformAssetPathMapper` | `PlatformAssetPathMapper` | `PlatformAssetPathMapper(CookPlatformConfig platform)` | `YamaEngine/Assets/AssetCooker.cs` | 1426 |
| `Play` | `ObjectAnimatorComponent` | `void Play()` | `YamaEngine/Assets/ObjectAnimatorComponent.cs` | 40 |
| `PlayOnStart` | `ObjectAnimatorComponent` | `bool PlayOnStart` | `YamaEngine/Assets/ObjectAnimatorComponent.cs` | 25 |
| `Position` | `ObjectKeyframe` | `Vector3 Position` | `YamaEngine/Assets/ObjectAnimationClip.cs` | 18 |
| `Position` | `ProceduralVertex` | `Vector3 Position` | `YamaEngine/Assets/EngineContent.cs` | 371 |
| `Position` | `SceneObject` | `Vector3 Position = Vector3.Zero` | `YamaEngine/Assets/AssetDatabase.cs` | 63 |
| `Positions` | `ModelSubMesh` | `float[] Positions` | `YamaEngine/Assets/glTFImporter.cs` | 258 |
| `Positions` | `ObjObject` | `float[] Positions` | `YamaEngine/Assets/ObjImporter.cs` | 65 |
| `PrecompileVariants` | `MaterialCookSettings` | `bool PrecompileVariants` | `YamaEngine/Assets/AssetCooker.cs` | 213 |
| `PrefabSourceGuid` | `SceneObject` | `string PrefabSourceGuid = string.Empty` | `YamaEngine/Assets/AssetDatabase.cs` | 85 |
| `PreserveRootMotion` | `AnimationCookSettings` | `bool PreserveRootMotion` | `YamaEngine/Assets/AssetCooker.cs` | 204 |
| `Primitives` | `GlTFMesh` | `List<GlTFPrimitive>? Primitives` | `YamaEngine/Assets/glTFImporter.cs` | 122 |
| `Priority` | `ImportTask` | `int Priority` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 267 |
| `Priority` | `MountPoint` | `int Priority` | `YamaEngine/Assets/FileSystem.cs` | 47 |
| `Priority` | `ResourceRequest` | `int Priority` | `YamaEngine/Assets/ResourceLoader.cs` | 38 |
| `ProceduralMesh` | `ProceduralMesh` | `ProceduralMesh(ProceduralVertex[] vertices, uint[] indices)` | `YamaEngine/Assets/EngineContent.cs` | 404 |
| `ProceduralVertex` | `ProceduralVertex` | `ProceduralVertex(Vector3 position, Vector3 normal, Vector2 texCoord, Vector3 tangent)` | `YamaEngine/Assets/EngineContent.cs` | 378 |
| `Progress` | `InterchangeJob` | `float Progress` | `YamaEngine/Assets/InterchangeSystem.cs` | 2653 |
| `ProjectRoot` | `AssetDependencyGraphOptions` | `string ProjectRoot` | `YamaEngine/Assets/AssetDependencyGraph.cs` | 210 |
| `ProjectRoot` | `AssetManifest` | `string ProjectRoot` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 287 |
| `ProjectRoot` | `GlobalAssetDatabase` | `string ProjectRoot` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 362 |
| `Properties` | `DefaultMaterial` | `Dictionary<string, object> Properties` | `YamaEngine/Assets/EngineContent.cs` | 344 |
| `Quality` | `AudioCookSettings` | `int Quality` | `YamaEngine/Assets/AssetCooker.cs` | 179 |
| `Range` | `LightComponent` | `float Range = 10f` | `YamaEngine/Assets/AssetDatabase.cs` | 241 |
| `RawIndexData` | `LoadedModel` | `byte[]? RawIndexData` | `YamaEngine/Assets/ResourceLoader.cs` | 423 |
| `RawVertexData` | `LoadedModel` | `byte[]? RawVertexData` | `YamaEngine/Assets/ResourceLoader.cs` | 420 |
| `Read` | `AssetMeta` | `static AssetMeta Read(string path)` | `YamaEngine/Assets/AssetMeta.cs` | 39 |
| `Read` | `GlbHeader` | `static GlbHeader Read(byte[] data)` | `YamaEngine/Assets/glTFImporter.cs` | 39 |
| `ReadAllBytes` | `VFileSystem` | `byte[] ReadAllBytes(string virtualPath)` | `YamaEngine/Assets/FileSystem.cs` | 279 |
| `ReadAllText` | `VFileSystem` | `string ReadAllText(string virtualPath)` | `YamaEngine/Assets/FileSystem.cs` | 331 |
| `ReadAsync` | `VFileSystem` | `async Task<byte[]> ReadAsync(string virtualPath, CancellationToken cancellationToken = default)` | `YamaEngine/Assets/FileSystem.cs` | 339 |
| `ReadTextAsync` | `VFileSystem` | `async Task<string> ReadTextAsync(string virtualPath, CancellationToken cancellationToken = default)` | `YamaEngine/Assets/FileSystem.cs` | 428 |
| `Reason` | `MissingRefEntry` | `string Reason` | `YamaEngine/Assets/AssetCooker.cs` | 1400 |
| `ReceiveShadow` | `SceneObject` | `bool ReceiveShadow = true` | `YamaEngine/Assets/AssetDatabase.cs` | 83 |
| `References` | `AssetEntry` | `Guid[] References` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 57 |
| `ReflectionTexture` | `ObjMaterial` | `string? ReflectionTexture` | `YamaEngine/Assets/ObjImporter.cs` | 195 |
| `RefractionIndex` | `ObjMaterial` | `float RefractionIndex` | `YamaEngine/Assets/ObjImporter.cs` | 172 |
| `Register` | `AssetImportPipelineV2` | `void Register(IAssetImporterV2 importer)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 175 |
| `RegisterAsset` | `AssetDatabase` | `AssetMetadata RegisterAsset(string assetPath, Guid guid, AssetType type, string name)` | `YamaEngine/Assets/AssetDatabase.cs` | 443 |
| `RegisterImporter` | `GlobalAssetDatabase` | `void RegisterImporter(IAssetImporter importer)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 1089 |
| `Remove` | `ResourceCache` | `bool Remove(string key)` | `YamaEngine/Assets/ResourceLoader.cs` | 192 |
| `RemoveAsset` | `AssetDatabase` | `bool RemoveAsset(Guid guid)` | `YamaEngine/Assets/AssetDatabase.cs` | 410 |
| `RemoveAsset` | `GlobalAssetDatabase` | `bool RemoveAsset(Guid guid, bool force = false)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 844 |
| `RemoveDegenerateTriangles` | `MeshCookSettings` | `bool RemoveDegenerateTriangles` | `YamaEngine/Assets/AssetCooker.cs` | 162 |
| `RemoveDependency` | `GlobalAssetDatabase` | `void RemoveDependency(Guid assetGuid, Guid dependencyGuid)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 792 |
| `RemoveNode` | `InterchangeBaseNodeContainer` | `bool RemoveNode(string uid)` | `YamaEngine/Assets/InterchangeSystem.cs` | 272 |
| `RemoveObject` | `AssetDatabase` | `bool RemoveObject(SceneObject obj)` | `YamaEngine/Assets/AssetDatabase.cs` | 567 |
| `RemoveTags` | `GlobalAssetDatabase` | `void RemoveTags(Guid guid, params string[] tags)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 927 |
| `ResolveTexturePaths` | `MaterialPipeline` | `bool ResolveTexturePaths = true` | `YamaEngine/Assets/InterchangeSystem.cs` | 731 |
| `Resource` | `ResourceCache` | `object Resource` | `YamaEngine/Assets/ResourceLoader.cs` | 108 |
| `ResourceCache` | `ResourceCache` | `ResourceCache(int maxItems = 256)` | `YamaEngine/Assets/ResourceLoader.cs` | 101 |
| `ResourceLoader` | `ResourceLoader` | `ResourceLoader(RHIDevice device, VFileSystem? vfs = null, int cacheSize = 256)` | `YamaEngine/Assets/ResourceLoader.cs` | 482 |
| `ResourceRequest` | `ResourceRequest` | `ResourceRequest(string path, AssetType type, int priority = 0)` | `YamaEngine/Assets/ResourceLoader.cs` | 58 |
| `Results` | `CookReport` | `List<AssetCookResult> Results` | `YamaEngine/Assets/AssetCooker.cs` | 392 |
| `RigidbodyComponent` | `SceneObject` | `YamaEngine.ECS.RigidbodyComponent? RigidbodyComponent` | `YamaEngine/Assets/AssetDatabase.cs` | 147 |
| `RootPath` | `AssetDatabase` | `string RootPath` | `YamaEngine/Assets/AssetDatabase.cs` | 298 |
| `RootTransform` | `LoadedModel` | `System.Numerics.Matrix4x4 RootTransform` | `YamaEngine/Assets/ResourceLoader.cs` | 432 |
| `RootUids` | `InterchangeBaseNodeContainer` | `IReadOnlyList<string> RootUids` | `YamaEngine/Assets/InterchangeSystem.cs` | 205 |
| `Rotation` | `GlTFNode` | `float[]? Rotation` | `YamaEngine/Assets/glTFImporter.cs` | 111 |
| `Rotation` | `InterchangeSceneNode` | `Quaternion Rotation = Quaternion.Identity` | `YamaEngine/Assets/InterchangeSystem.cs` | 299 |
| `Rotation` | `ObjectKeyframe` | `Quaternion Rotation` | `YamaEngine/Assets/ObjectAnimationClip.cs` | 19 |
| `Rotation` | `SceneObject` | `Quaternion Rotation = Quaternion.Identity` | `YamaEngine/Assets/AssetDatabase.cs` | 64 |
| `Roughness` | `DefaultMaterial` | `float Roughness` | `YamaEngine/Assets/EngineContent.cs` | 317 |
| `Roughness` | `InterchangeMaterialNode` | `float Roughness = 0.5f` | `YamaEngine/Assets/InterchangeSystem.cs` | 369 |
| `Roughness` | `MaterialAsset` | `float Roughness = 0.5f` | `YamaEngine/Assets/InterchangeSystem.cs` | 2547 |
| `Roughness` | `ObjMaterial` | `float Roughness` | `YamaEngine/Assets/ObjImporter.cs` | 126 |
| `Roughness` | `SceneObject` | `float Roughness = 0.5f` | `YamaEngine/Assets/AssetDatabase.cs` | 80 |
| `RoughnessFactor` | `GlTFPBRMetallicRoughness` | `double? RoughnessFactor` | `YamaEngine/Assets/glTFImporter.cs` | 219 |
| `RoughnessFactor` | `LoadedMaterial` | `float RoughnessFactor` | `YamaEngine/Assets/glTFImporter.cs` | 310 |
| `RoughnessMap` | `ObjMaterial` | `string? RoughnessMap` | `YamaEngine/Assets/ObjImporter.cs` | 141 |
| `RoughnessTexture` | `ObjMaterial` | `string? RoughnessTexture` | `YamaEngine/Assets/ObjImporter.cs` | 197 |
| `RunJobAsync` | `InterchangeJobManager` | `async Task<InterchangeJob> RunJobAsync(InterchangeJob job)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2763 |
| `RunQueueAsync` | `InterchangeJobManager` | `async Task RunQueueAsync()` | `YamaEngine/Assets/InterchangeSystem.cs` | 2848 |
| `RuntimeAsset` | `AssetEntry` | `object? RuntimeAsset` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 78 |
| `RuntimeAsset` | `AssetImportResult` | `object? RuntimeAsset` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 132 |
| `SRgb` | `InterchangeTextureNode` | `bool SRgb = true` | `YamaEngine/Assets/InterchangeSystem.cs` | 413 |
| `SRgb` | `TextureAsset` | `bool SRgb = true` | `YamaEngine/Assets/InterchangeSystem.cs` | 2563 |
| `Sample` | `ObjectAnimationClip` | `(Vector3 position, Quaternion rotation, Vector3 scale) Sample(float time)` | `YamaEngine/Assets/ObjectAnimationClip.cs` | 53 |
| `SampleRate` | `LoadedAudio` | `int SampleRate` | `YamaEngine/Assets/ResourceLoader.cs` | 356 |
| `SampleRate` | `ResourceLoader` | `int SampleRate` | `YamaEngine/Assets/ResourceLoader.cs` | 878 |
| `Sampler` | `GlTFTexture` | `int? Sampler` | `YamaEngine/Assets/glTFImporter.cs` | 233 |
| `SaveManifest` | `GlobalAssetDatabase` | `bool SaveManifest(string? filePath = null)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 999 |
| `SaveScene` | `AssetDatabase` | `bool SaveScene(string filePath)` | `YamaEngine/Assets/AssetDatabase.cs` | 648 |
| `SaveScene` | `AssetDatabase` | `bool SaveScene(string filePath, string sceneName)` | `YamaEngine/Assets/AssetDatabase.cs` | 653 |
| `Scale` | `GlTFNode` | `float[]? Scale` | `YamaEngine/Assets/glTFImporter.cs` | 112 |
| `Scale` | `InterchangeSceneNode` | `Vector3 Scale = Vector3.One` | `YamaEngine/Assets/InterchangeSystem.cs` | 301 |
| `Scale` | `ObjectKeyframe` | `Vector3 Scale` | `YamaEngine/Assets/ObjectAnimationClip.cs` | 20 |
| `Scale` | `SceneObject` | `Vector3 Scale = Vector3.One` | `YamaEngine/Assets/AssetDatabase.cs` | 66 |
| `ScanDirectory` | `GlobalAssetDatabase` | `List<AssetEntry> ScanDirectory(string directoryPath, bool recursive = true)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 455 |
| `ScanProject` | `GlobalAssetDatabase` | `List<AssetEntry> ScanProject()` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 521 |
| `SceneName` | `AssetDependencyGraphOptions` | `string SceneName` | `YamaEngine/Assets/AssetDependencyGraph.cs` | 212 |
| `SceneObjects` | `AssetDatabase` | `IReadOnlyList<SceneObject> SceneObjects` | `YamaEngine/Assets/AssetDatabase.cs` | 291 |
| `Scenes` | `GlTFModel` | `List<GlTFScene>? Scenes` | `YamaEngine/Assets/glTFImporter.cs` | 81 |
| `ScriptAssetPath` | `ScriptComponent` | `string ScriptAssetPath` | `YamaEngine/Assets/ScriptComponent.cs` | 74 |
| `ScriptText` | `ScriptComponent` | `string ScriptText` | `YamaEngine/Assets/ScriptComponent.cs` | 77 |
| `SeamlessLoop` | `AudioCookSettings` | `bool SeamlessLoop` | `YamaEngine/Assets/AssetCooker.cs` | 185 |
| `Search` | `GlobalAssetDatabase` | `AssetEntry[] Search(string query)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 662 |
| `SelectFormat` | `TextureCooker` | `static TextureCompressionFormat SelectFormat(` | `YamaEngine/Assets/AssetCooker.cs` | 501 |
| `SelectObject` | `AssetDatabase` | `void SelectObject(SceneObject? obj, bool additive = false)` | `YamaEngine/Assets/AssetDatabase.cs` | 587 |
| `SelectObjects` | `AssetDatabase` | `void SelectObjects(List<SceneObject> objects)` | `YamaEngine/Assets/AssetDatabase.cs` | 600 |
| `SelectParser` | `InterchangeJobManager` | `IInterchangeSourceParser? SelectParser(string filePath)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2722 |
| `Serialize` | `AssetDependencySerializer` | `static void Serialize(AssetDependencyGraph graph, string outputPath)` | `YamaEngine/Assets/AssetCooker.cs` | 1308 |
| `SerializedAt` | `DependencyManifest` | `DateTime SerializedAt` | `YamaEngine/Assets/AssetCooker.cs` | 1369 |
| `SetDependencies` | `AssetDependencyGraphV2` | `void SetDependencies(string asset, IEnumerable<string> dependencies)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 100 |
| `SetMetadata` | `InterchangeBaseNode` | `void SetMetadata(string key, string value)` | `YamaEngine/Assets/InterchangeSystem.cs` | 173 |
| `Sha256` | `AssetSignature` | `string Sha256` | `YamaEngine/Assets/AssetCooker.cs` | 1645 |
| `ShaderModel` | `LoadedShader` | `string ShaderModel` | `YamaEngine/Assets/ResourceLoader.cs` | 326 |
| `ShaderModel` | `ResourceLoader` | `string? ShaderModel` | `YamaEngine/Assets/ResourceLoader.cs` | 730 |
| `ShadowBias` | `LightComponent` | `float ShadowBias = 0.005f` | `YamaEngine/Assets/AssetDatabase.cs` | 245 |
| `Shininess` | `ObjMaterial` | `float Shininess` | `YamaEngine/Assets/ObjImporter.cs` | 170 |
| `Shutdown` | `GlobalAssetDatabase` | `static void Shutdown()` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 395 |
| `Sign` | `AssetSigner` | `static AssetSignature Sign(string assetPath, string assetGuid)` | `YamaEngine/Assets/AssetCooker.cs` | 1531 |
| `SignCookDirectory` | `AssetSigner` | `static string SignCookDirectory(string cookDir, out int signedFileCount)` | `YamaEngine/Assets/AssetCooker.cs` | 1614 |
| `SignatureExtension` | `AssetSigner` | `const string SignatureExtension = ".sig"` | `YamaEngine/Assets/AssetCooker.cs` | 1525 |
| `SignedAtUtc` | `AssetSignature` | `DateTime SignedAtUtc` | `YamaEngine/Assets/AssetCooker.cs` | 1647 |
| `SizeByType` | `CookReport` | `Dictionary<string, long> SizeByType` | `YamaEngine/Assets/AssetCooker.cs` | 394 |
| `SizeBytes` | `ResourceCache` | `ulong SizeBytes` | `YamaEngine/Assets/ResourceLoader.cs` | 109 |
| `SizeInBytes` | `ProceduralVertex` | `static readonly int SizeInBytes = System.Runtime.InteropServices.Marshal.SizeOf<ProceduralVertex>()` | `YamaEngine/Assets/EngineContent.cs` | 376 |
| `SkeletonUid` | `InterchangeMeshNode` | `string? SkeletonUid` | `YamaEngine/Assets/InterchangeSystem.cs` | 336 |
| `Skin` | `GlTFNode` | `int? Skin` | `YamaEngine/Assets/glTFImporter.cs` | 115 |
| `SolidColorPixelShader` | `EngineBuiltinShaders` | `const string SolidColorPixelShader =` | `YamaEngine/Assets/EngineContent.cs` | 163 |
| `Source` | `DependencyEdgeEntry` | `string Source` | `YamaEngine/Assets/AssetCooker.cs` | 1387 |
| `Source` | `GlTFTexture` | `int? Source` | `YamaEngine/Assets/glTFImporter.cs` | 232 |
| `Source` | `MissingRefEntry` | `string Source` | `YamaEngine/Assets/AssetCooker.cs` | 1396 |
| `SourceCode` | `LoadedShader` | `string SourceCode` | `YamaEngine/Assets/ResourceLoader.cs` | 320 |
| `SourceDirectory` | `MaterialPipeline` | `string? SourceDirectory` | `YamaEngine/Assets/InterchangeSystem.cs` | 729 |
| `SourceFile` | `AssetMetadata` | `string SourceFile = string.Empty` | `YamaEngine/Assets/AssetDatabase.cs` | 40 |
| `SourceHash` | `AssetMeta` | `string SourceHash` | `YamaEngine/Assets/AssetMeta.cs` | 11 |
| `SourceNode` | `InterchangeFactoryResult` | `InterchangeBaseNode? SourceNode` | `YamaEngine/Assets/InterchangeSystem.cs` | 2289 |
| `SourcePath` | `AssetCookResult` | `string SourcePath` | `YamaEngine/Assets/AssetCooker.cs` | 356 |
| `SourcePath` | `LoadedAudio` | `string SourcePath` | `YamaEngine/Assets/ResourceLoader.cs` | 365 |
| `SourcePath` | `LoadedModel` | `string SourcePath` | `YamaEngine/Assets/ResourceLoader.cs` | 417 |
| `SourcePath` | `LoadedShader` | `string SourcePath` | `YamaEngine/Assets/ResourceLoader.cs` | 329 |
| `SourcePath` | `LoadedTexture` | `string SourcePath` | `YamaEngine/Assets/ResourceLoader.cs` | 290 |
| `SourcePath` | `TextureAsset` | `string SourcePath = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 2561 |
| `Sparse` | `GlTFAccessor` | `Dictionary<string, object>? Sparse` | `YamaEngine/Assets/glTFImporter.cs` | 145 |
| `Specular` | `ObjMaterial` | `Vector3 Specular` | `YamaEngine/Assets/ObjImporter.cs` | 163 |
| `SpecularColor` | `ObjMaterial` | `Vector3 SpecularColor` | `YamaEngine/Assets/ObjImporter.cs` | 108 |
| `SpecularExponent` | `ObjMaterial` | `float SpecularExponent` | `YamaEngine/Assets/ObjImporter.cs` | 117 |
| `SpecularMap` | `ObjMaterial` | `string? SpecularMap` | `YamaEngine/Assets/ObjImporter.cs` | 138 |
| `SpecularTexture` | `ObjMaterial` | `string? SpecularTexture` | `YamaEngine/Assets/ObjImporter.cs` | 181 |
| `SpecularTexturePath` | `ObjMaterial` | `string? SpecularTexturePath` | `YamaEngine/Assets/ObjImporter.cs` | 183 |
| `Speed` | `ObjectAnimatorComponent` | `float Speed` | `YamaEngine/Assets/ObjectAnimatorComponent.cs` | 28 |
| `SplitAlpha` | `TextureCookSettings` | `bool SplitAlpha` | `YamaEngine/Assets/AssetCooker.cs` | 129 |
| `Srgb` | `TextureCookSettings` | `bool Srgb` | `YamaEngine/Assets/AssetCooker.cs` | 127 |
| `Start` | `ImportQueue` | `void Start()` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 176 |
| `StartIndex` | `SubMeshRange` | `readonly int StartIndex` | `YamaEngine/Assets/MeshImporterBridge.cs` | 69 |
| `StartedAtUtc` | `CookReport` | `DateTime StartedAtUtc` | `YamaEngine/Assets/AssetCooker.cs` | 386 |
| `State` | `InterchangeJob` | `InterchangeJobState State = InterchangeJobState.Pending` | `YamaEngine/Assets/InterchangeSystem.cs` | 2651 |
| `Stop` | `ObjectAnimatorComponent` | `void Stop()` | `YamaEngine/Assets/ObjectAnimatorComponent.cs` | 54 |
| `StreamChunkSize` | `AudioCookSettings` | `int StreamChunkSize` | `YamaEngine/Assets/AssetCooker.cs` | 183 |
| `Streaming` | `AudioCookSettings` | `bool Streaming` | `YamaEngine/Assets/AssetCooker.cs` | 181 |
| `StripUnreferenced` | `OptimizationPipeline` | `bool StripUnreferenced = true` | `YamaEngine/Assets/InterchangeSystem.cs` | 798 |
| `StripUnreferencedNodes` | `InterchangeSettings` | `bool StripUnreferencedNodes = true` | `YamaEngine/Assets/InterchangeSystem.cs` | 2942 |
| `SubMeshRange` | `SubMeshRange` | `SubMeshRange(int startIndex, int indexCount, int materialIndex)` | `YamaEngine/Assets/MeshImporterBridge.cs` | 75 |
| `SubMeshes` | `LoadedModel` | `List<ModelSubMesh> SubMeshes` | `YamaEngine/Assets/ResourceLoader.cs` | 414 |
| `Success` | `AssetCookResult` | `bool Success` | `YamaEngine/Assets/AssetCooker.cs` | 372 |
| `Success` | `AssetImportResult` | `bool Success` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 135 |
| `Success` | `FbxImportResult` | `bool Success` | `YamaEngine/Assets/FBXTextImporter.cs` | 506 |
| `SuccessCount` | `CookReport` | `int SuccessCount` | `YamaEngine/Assets/AssetCooker.cs` | 396 |
| `SupportedExtensions` | `GenericAssetImporter` | `string[] SupportedExtensions` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 1252 |
| `SupportedFormat` | `FBXSourceParser` | `string SupportedFormat` | `YamaEngine/Assets/InterchangeSystem.cs` | 1289 |
| `SupportedFormat` | `GenericImageParser` | `string SupportedFormat` | `YamaEngine/Assets/InterchangeSystem.cs` | 2163 |
| `SupportedFormat` | `GlTFSourceParser` | `string SupportedFormat` | `YamaEngine/Assets/InterchangeSystem.cs` | 1643 |
| `SupportedFormat` | `OBJSourceParser` | `string SupportedFormat` | `YamaEngine/Assets/InterchangeSystem.cs` | 1339 |
| `SupportedFormat` | `USDSourceParser` | `string SupportedFormat` | `YamaEngine/Assets/InterchangeSystem.cs` | 1314 |
| `SupportsMeshShaders` | `CookPlatformConfig` | `bool SupportsMeshShaders` | `YamaEngine/Assets/AssetCooker.cs` | 247 |
| `SupportsMicroCluster` | `CookPlatformConfig` | `bool SupportsMicroCluster` | `YamaEngine/Assets/AssetCooker.cs` | 243 |
| `Tags` | `AssetEntry` | `string[] Tags` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 51 |
| `Tangent` | `ProceduralVertex` | `Vector3 Tangent` | `YamaEngine/Assets/EngineContent.cs` | 374 |
| `Target` | `DependencyEdgeEntry` | `string Target` | `YamaEngine/Assets/AssetCooker.cs` | 1389 |
| `Target` | `GlTFBufferView` | `int? Target` | `YamaEngine/Assets/glTFImporter.cs` | 189 |
| `Target` | `MissingRefEntry` | `string Target` | `YamaEngine/Assets/AssetCooker.cs` | 1398 |
| `TargetChannels` | `AudioCookSettings` | `int TargetChannels` | `YamaEngine/Assets/AssetCooker.cs` | 175 |
| `TargetSampleRate` | `AudioCookSettings` | `int TargetSampleRate` | `YamaEngine/Assets/AssetCooker.cs` | 173 |
| `TargetShaderModel` | `MaterialCookSettings` | `string TargetShaderModel` | `YamaEngine/Assets/AssetCooker.cs` | 221 |
| `TargetType` | `AnimationFactory` | `InterchangeAssetType TargetType` | `YamaEngine/Assets/InterchangeSystem.cs` | 2456 |
| `TargetType` | `MaterialFactory` | `InterchangeAssetType TargetType` | `YamaEngine/Assets/InterchangeSystem.cs` | 2367 |
| `TargetType` | `MeshFactory` | `InterchangeAssetType TargetType` | `YamaEngine/Assets/InterchangeSystem.cs` | 2316 |
| `TargetType` | `SkeletonFactory` | `InterchangeAssetType TargetType` | `YamaEngine/Assets/InterchangeSystem.cs` | 2500 |
| `TargetType` | `TextureFactory` | `InterchangeAssetType TargetType` | `YamaEngine/Assets/InterchangeSystem.cs` | 2410 |
| `TargetUnitScale` | `AxisTransformPipeline` | `float TargetUnitScale = 1.0f` | `YamaEngine/Assets/InterchangeSystem.cs` | 521 |
| `TargetUpAxis` | `AxisTransformPipeline` | `InterchangeUpAxis TargetUpAxis = InterchangeUpAxis.YUp` | `YamaEngine/Assets/InterchangeSystem.cs` | 519 |
| `TexCoord` | `GlTFTextureInfo` | `int? TexCoord` | `YamaEngine/Assets/glTFImporter.cs` | 227 |
| `TexCoord` | `ProceduralVertex` | `Vector2 TexCoord` | `YamaEngine/Assets/EngineContent.cs` | 373 |
| `TexCoords` | `ObjObject` | `float[] TexCoords` | `YamaEngine/Assets/ObjImporter.cs` | 71 |
| `TexCoords0` | `ModelSubMesh` | `float[]? TexCoords0` | `YamaEngine/Assets/glTFImporter.cs` | 264 |
| `TextureAssetPath` | `SceneObject` | `string? TextureAssetPath` | `YamaEngine/Assets/AssetDatabase.cs` | 81 |
| `TextureSamplers` | `GlTFModel` | `List<GlTFTextureInfo>? TextureSamplers` | `YamaEngine/Assets/glTFImporter.cs` | 91 |
| `Textures` | `GlTFModel` | `List<GlTFTexture>? Textures` | `YamaEngine/Assets/glTFImporter.cs` | 89 |
| `Tick` | `ScriptComponent` | `void Tick(float dt, SceneObject owner)` | `YamaEngine/Assets/ScriptComponent.cs` | 220 |
| `TimeSeconds` | `ObjectKeyframe` | `float TimeSeconds` | `YamaEngine/Assets/ObjectAnimationClip.cs` | 17 |
| `ToJson` | `AssetEntry` | `string ToJson()` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 91 |
| `ToJsonLike` | `ContentCatalogBuilderV2` | `string ToJsonLike()` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 240 |
| `ToLoadedMaterial` | `ObjMaterial` | `LoadedMaterial ToLoadedMaterial()` | `YamaEngine/Assets/ObjImporter.cs` | 204 |
| `ToLoadedModel` | `LoadedObjModel` | `LoadedModel ToLoadedModel()` | `YamaEngine/Assets/ObjImporter.cs` | 264 |
| `ToRHIFormat` | `TextureCooker` | `static RHIFormat ToRHIFormat(TextureCompressionFormat fmt, bool srgb)` | `YamaEngine/Assets/AssetCooker.cs` | 438 |
| `ToString` | `InterchangePipelineBase` | `override string ToString()` | `YamaEngine/Assets/InterchangeSystem.cs` | 504 |
| `ToString` | `struct` | `override string ToString()` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 14 |
| `TotalAssets` | `GlobalAssetDatabase` | `int TotalAssets` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 356 |
| `TotalCookedSize` | `CookReport` | `long TotalCookedSize` | `YamaEngine/Assets/AssetCooker.cs` | 402 |
| `TotalOriginalSize` | `CookReport` | `long TotalOriginalSize` | `YamaEngine/Assets/AssetCooker.cs` | 400 |
| `TotalSeconds` | `CookReport` | `double TotalSeconds` | `YamaEngine/Assets/AssetCooker.cs` | 390 |
| `TotalSizeBytes` | `ResourceCache` | `ulong TotalSizeBytes` | `YamaEngine/Assets/ResourceLoader.cs` | 228 |
| `TotalTriangleCount` | `LoadedObjModel` | `int TotalTriangleCount` | `YamaEngine/Assets/ObjImporter.cs` | 253 |
| `TotalVertexCount` | `LoadedObjModel` | `int TotalVertexCount` | `YamaEngine/Assets/ObjImporter.cs` | 242 |
| `Translate` | `InterchangeTranslator` | `List<SceneObject> Translate(InterchangeBaseNodeContainer container)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2973 |
| `Translation` | `GlTFNode` | `float[]? Translation` | `YamaEngine/Assets/glTFImporter.cs` | 110 |
| `Translation` | `InterchangeSceneNode` | `Vector3 Translation = Vector3.Zero` | `YamaEngine/Assets/InterchangeSystem.cs` | 297 |
| `TransmissionFilter` | `ObjMaterial` | `Vector3 TransmissionFilter` | `YamaEngine/Assets/ObjImporter.cs` | 114 |
| `Traverse` | `InterchangeBaseNodeContainer` | `IEnumerable<InterchangeBaseNode> Traverse()` | `YamaEngine/Assets/InterchangeSystem.cs` | 255 |
| `TriangleCount` | `InterchangeMeshNode` | `int TriangleCount` | `YamaEngine/Assets/InterchangeSystem.cs` | 344 |
| `TriangleCount` | `ModelSubMesh` | `int TriangleCount` | `YamaEngine/Assets/glTFImporter.cs` | 284 |
| `TriangleCount` | `ObjObject` | `int TriangleCount` | `YamaEngine/Assets/ObjImporter.cs` | 80 |
| `TryGetArtifact` | `IncrementalImportDatabase` | `bool TryGetArtifact(string sourcePath, out AssetImportArtifact artifact)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 156 |
| `TryGetMetadata` | `InterchangeBaseNode` | `bool TryGetMetadata(string key, out string value)` | `YamaEngine/Assets/InterchangeSystem.cs` | 178 |
| `Type` | `AssetEntry` | `AssetType Type` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 48 |
| `Type` | `AssetMeta` | `string Type` | `YamaEngine/Assets/AssetMeta.cs` | 9 |
| `Type` | `AssetMetadata` | `AssetType Type = AssetType.Unknown` | `YamaEngine/Assets/AssetDatabase.cs` | 42 |
| `Type` | `DependencyNodeEntry` | `string Type` | `YamaEngine/Assets/AssetCooker.cs` | 1378 |
| `Type` | `GlTFAccessor` | `string? Type` | `YamaEngine/Assets/glTFImporter.cs` | 142 |
| `Type` | `MountPoint` | `MountType Type` | `YamaEngine/Assets/FileSystem.cs` | 41 |
| `Type` | `ResourceRequest` | `AssetType Type` | `YamaEngine/Assets/ResourceLoader.cs` | 35 |
| `UVOffset` | `MeshPipeline` | `Vector2 UVOffset = Vector2.Zero` | `YamaEngine/Assets/InterchangeSystem.cs` | 604 |
| `UVTiling` | `MeshPipeline` | `Vector2 UVTiling = Vector2.One` | `YamaEngine/Assets/InterchangeSystem.cs` | 602 |
| `UncacheAsset` | `GlobalAssetDatabase` | `void UncacheAsset(Guid guid)` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 970 |
| `UniformSampleRate` | `AnimationCookSettings` | `int UniformSampleRate` | `YamaEngine/Assets/AssetCooker.cs` | 200 |
| `UniformSampling` | `AnimationCookSettings` | `bool UniformSampling` | `YamaEngine/Assets/AssetCooker.cs` | 198 |
| `UniqueId` | `InterchangeBaseNode` | `string UniqueId = string.Empty` | `YamaEngine/Assets/InterchangeSystem.cs` | 160 |
| `UnitScale` | `InterchangeSourceNode` | `float UnitScale = 1.0f` | `YamaEngine/Assets/InterchangeSystem.cs` | 123 |
| `Unload` | `ResourceLoader` | `bool Unload(string path)` | `YamaEngine/Assets/ResourceLoader.cs` | 965 |
| `UnloadAll` | `ResourceLoader` | `void UnloadAll()` | `YamaEngine/Assets/ResourceLoader.cs` | 973 |
| `Unmount` | `VFileSystem` | `bool Unmount(MountPoint mount)` | `YamaEngine/Assets/FileSystem.cs` | 154 |
| `UpAxis` | `InterchangeSourceNode` | `InterchangeUpAxis UpAxis = InterchangeUpAxis.ZUp` | `YamaEngine/Assets/InterchangeSystem.cs` | 119 |
| `Update` | `CameraComponent` | `void Update(float deltaTime, SceneObject owner)` | `YamaEngine/Assets/AssetDatabase.cs` | 217 |
| `Update` | `LightComponent` | `void Update(float deltaTime, SceneObject owner)` | `YamaEngine/Assets/AssetDatabase.cs` | 247 |
| `Update` | `ObjectAnimatorComponent` | `void Update(float deltaTime, SceneObject owner)` | `YamaEngine/Assets/ObjectAnimatorComponent.cs` | 64 |
| `Update` | `RigidbodyComponent` | `void Update(float deltaTime, SceneObject owner)` | `YamaEngine/Assets/AssetDatabase.cs` | 270 |
| `Update` | `ScriptComponent` | `void Update(float deltaTime, SceneObject owner)` | `YamaEngine/Assets/ScriptComponent.cs` | 144 |
| `UploadToGpu` | `ProceduralMesh` | `void UploadToGpu(RHIDevice device, string name = "")` | `YamaEngine/Assets/EngineContent.cs` | 413 |
| `Uri` | `GlTFBuffer` | `string? Uri` | `YamaEngine/Assets/glTFImporter.cs` | 195 |
| `Uri` | `GlTFImage` | `string? Uri` | `YamaEngine/Assets/glTFImporter.cs` | 239 |
| `Use32BitIndices` | `LoadedModel` | `bool Use32BitIndices` | `YamaEngine/Assets/ResourceLoader.cs` | 426 |
| `Use32BitIndices` | `ModelSubMesh` | `bool Use32BitIndices` | `YamaEngine/Assets/glTFImporter.cs` | 287 |
| `UserState` | `ResourceRequest` | `object? UserState` | `YamaEngine/Assets/ResourceLoader.cs` | 47 |
| `Validate` | `ContentCatalogBuilderV2` | `IReadOnlyList<string> Validate()` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 227 |
| `Verify` | `AssetSigner` | `static bool Verify(string assetPath, AssetSignature expectedSignature)` | `YamaEngine/Assets/AssetCooker.cs` | 1575 |
| `Version` | `AssetManifest` | `int Version` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 281 |
| `Version` | `GlTFAsset` | `string? Version` | `YamaEngine/Assets/glTFImporter.cs` | 96 |
| `VertexBuffer` | `LoadedModel` | `RHIBuffer? VertexBuffer` | `YamaEngine/Assets/ResourceLoader.cs` | 399 |
| `VertexCount` | `LoadedModel` | `int VertexCount` | `YamaEngine/Assets/ResourceLoader.cs` | 405 |
| `VertexCount` | `ModelSubMesh` | `int VertexCount` | `YamaEngine/Assets/glTFImporter.cs` | 273 |
| `VertexCount` | `ObjObject` | `int VertexCount` | `YamaEngine/Assets/ObjImporter.cs` | 77 |
| `VertexShaderPath` | `DefaultMaterial` | `string? VertexShaderPath` | `YamaEngine/Assets/EngineContent.cs` | 332 |
| `VertexStride` | `LoadedModel` | `int VertexStride` | `YamaEngine/Assets/ResourceLoader.cs` | 411 |
| `Vertices` | `ProceduralMesh` | `ProceduralVertex[] Vertices` | `YamaEngine/Assets/EngineContent.cs` | 393 |
| `ViewMatrix` | `CameraComponent` | `Matrix4x4 ViewMatrix` | `YamaEngine/Assets/AssetDatabase.cs` | 206 |
| `VirtualPath` | `ImportTask` | `string VirtualPath` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 266 |
| `VirtualPath` | `MountPoint` | `string VirtualPath` | `YamaEngine/Assets/FileSystem.cs` | 38 |
| `W3` | `InterchangeBoneWeight` | `readonly float W0; public readonly float W1; public readonly float W2; public readonly float W3` | `YamaEngine/Assets/InterchangeSystem.cs` | 353 |
| `Warn` | `AssetImportContext` | `void Warn(string message)` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 47 |
| `Warnings` | `AssetCookResult` | `List<string> Warnings` | `YamaEngine/Assets/AssetCooker.cs` | 370 |
| `Warnings` | `AssetImportContext` | `IReadOnlyList<string> Warnings` | `YamaEngine/Assets/AssetImportPipelineV2.cs` | 33 |
| `Warnings` | `CookReport` | `List<string> Warnings` | `YamaEngine/Assets/AssetCooker.cs` | 407 |
| `Weights` | `GlTFMesh` | `List<float[]>? Weights` | `YamaEngine/Assets/glTFImporter.cs` | 123 |
| `WeldThreshold` | `MeshCookSettings` | `float WeldThreshold` | `YamaEngine/Assets/AssetCooker.cs` | 164 |
| `WhiteTexture` | `EngineContent` | `LoadedTexture? WhiteTexture` | `YamaEngine/Assets/EngineContent.cs` | 731 |
| `Width` | `InterchangeTextureNode` | `int Width` | `YamaEngine/Assets/InterchangeSystem.cs` | 415 |
| `Width` | `LoadedTexture` | `int Width` | `YamaEngine/Assets/ResourceLoader.cs` | 275 |
| `Width` | `TextureAsset` | `int Width` | `YamaEngine/Assets/InterchangeSystem.cs` | 2564 |
| `Wireframe` | `DefaultMaterial` | `bool Wireframe` | `YamaEngine/Assets/EngineContent.cs` | 338 |
| `WireframePixelShader` | `EngineBuiltinShaders` | `const string WireframePixelShader =` | `YamaEngine/Assets/EngineContent.cs` | 153 |
| `WireframeVertexShader` | `EngineBuiltinShaders` | `const string WireframeVertexShader =` | `YamaEngine/Assets/EngineContent.cs` | 122 |
| `WorldMatrix` | `SceneObject` | `Matrix4x4 WorldMatrix` | `YamaEngine/Assets/AssetDatabase.cs` | 70 |
| `WorldTransform` | `LoadedNode` | `Matrix4x4 WorldTransform` | `YamaEngine/Assets/glTFImporter.cs` | 345 |
| `Write` | `AssetMeta` | `void Write(string path)` | `YamaEngine/Assets/AssetMeta.cs` | 45 |
| `Write` | `CookReport` | `void Write(string path)` | `YamaEngine/Assets/AssetCooker.cs` | 416 |
| `WriteMemoryFile` | `VFileSystem` | `void WriteMemoryFile(MountPoint memoryMount, string relativePath, byte[] data)` | `YamaEngine/Assets/FileSystem.cs` | 588 |
| `based` | `ObjFaceVertex` | `readonly int PositionIndex;   // 1-based` | `YamaEngine/Assets/ObjImporter.cs` | 27 |
| `class` | `AssetDatabase` | `T? GetAsset<T>(Guid guid) where T : class` | `YamaEngine/Assets/AssetDatabase.cs` | 432 |
| `class` | `GlobalAssetDatabase` | `T? GetCachedAsset<T>(Guid guid) where T : class` | `YamaEngine/Assets/AssetDatabaseAdvanced.cs` | 964 |
| `class` | `ResourceCache` | `T? Get<T>(string key) where T : class` | `YamaEngine/Assets/ResourceLoader.cs` | 175 |
| `new` | `AnimationClipAsset` | `List<Track> Tracks = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 2574 |
| `new` | `AssetMetadata` | `Dictionary<string, object> Properties = new()` | `YamaEngine/Assets/AssetDatabase.cs` | 47 |
| `new` | `ImportedMeshData` | `List<RenderVertex> Vertices = new()` | `YamaEngine/Assets/MeshImporterBridge.cs` | 91 |
| `new` | `ImportedMeshData` | `List<uint> Indices = new()` | `YamaEngine/Assets/MeshImporterBridge.cs` | 94 |
| `new` | `ImportedMeshData` | `List<SubMeshRange> SubMeshes = new()` | `YamaEngine/Assets/MeshImporterBridge.cs` | 97 |
| `new` | `InterchangeAnimationNode` | `List<InterchangeAnimationTrack> Tracks = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 445 |
| `new` | `InterchangeAnimationTrack` | `List<(float Time, Vector3 Value)> PositionKeys = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 431 |
| `new` | `InterchangeAnimationTrack` | `List<(float Time, Quaternion Value)> RotationKeys = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 433 |
| `new` | `InterchangeAnimationTrack` | `List<(float Time, Vector3 Value)> ScaleKeys = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 435 |
| `new` | `InterchangeBaseNode` | `List<string> ChildrenUids = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 168 |
| `new` | `InterchangeBaseNode` | `Dictionary<string, string> Metadata = new(StringComparer.Ordinal)` | `YamaEngine/Assets/InterchangeSystem.cs` | 170 |
| `new` | `InterchangeBaseNodeContainer` | `InterchangeSourceNode Source = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 199 |
| `new` | `InterchangeJob` | `List<InterchangePipelineBase> Pipelines = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 2647 |
| `new` | `InterchangeJob` | `List<IInterchangeFactory> Factories = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 2649 |
| `new` | `InterchangeJob` | `List<InterchangeFactoryResult> Results = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 2657 |
| `new` | `InterchangeMaterialNode` | `Dictionary<string, string> TextureSlots = new(StringComparer.Ordinal)` | `YamaEngine/Assets/InterchangeSystem.cs` | 384 |
| `new` | `InterchangeMeshNode` | `List<Vector3> Vertices = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 324 |
| `new` | `InterchangeMeshNode` | `List<int> Indices = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 326 |
| `new` | `InterchangeMeshNode` | `List<Vector3> Normals = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 328 |
| `new` | `InterchangeMeshNode` | `List<Vector2> UV0 = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 330 |
| `new` | `InterchangeMeshNode` | `List<Vector4> Tangents = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 332 |
| `new` | `InterchangeMeshNode` | `List<InterchangeBoneWeight> BoneWeights = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 334 |
| `new` | `InterchangeMeshNode` | `List<string> MaterialUids = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 338 |
| `new` | `InterchangeSceneNode` | `List<string> MaterialUids = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 305 |
| `new` | `InterchangeSettings` | `List<InterchangePipelineBase> DefaultPipelines = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 2903 |
| `new` | `InterchangeSettings` | `List<string> AutoImportDirectories = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 2913 |
| `new` | `InterchangeSettings` | `Dictionary<string, string> FileAssociation = new(StringComparer.OrdinalIgnoreCase)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2916 |
| `new` | `InterchangeSkeletonNode` | `List<InterchangeBone> Bones = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 462 |
| `new` | `MaterialAsset` | `Dictionary<string, string> TextureSlots = new(StringComparer.Ordinal)` | `YamaEngine/Assets/InterchangeSystem.cs` | 2554 |
| `new` | `OBJSourceParser` | `List<string> Faces = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 1474 |
| `new` | `ObjLoader` | `List<Vector3> Positions = new()` | `YamaEngine/Assets/ObjImporter.cs` | 914 |
| `new` | `ObjLoader` | `List<Vector3> Normals = new()` | `YamaEngine/Assets/ObjImporter.cs` | 915 |
| `new` | `ObjLoader` | `List<Vector3> TexCoords = new()` | `YamaEngine/Assets/ObjImporter.cs` | 916 |
| `new` | `ObjLoader` | `List<ObjFaceVertex> FaceTriangles = new()` | `YamaEngine/Assets/ObjImporter.cs` | 917 |
| `new` | `SceneObject` | `List<SceneObject> Children = new()` | `YamaEngine/Assets/AssetDatabase.cs` | 72 |
| `new` | `SceneObject` | `List<IAssetComponent> Components = new()` | `YamaEngine/Assets/AssetDatabase.cs` | 73 |
| `new` | `SceneObject` | `T AddComponent<T>() where T : IAssetComponent, new()` | `YamaEngine/Assets/AssetDatabase.cs` | 100 |
| `new` | `SkeletonAsset` | `List<Bone> Bones = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 2589 |
| `new` | `Track` | `List<(float Time, Vector3 Value)> PositionKeys = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 2579 |
| `new` | `Track` | `List<(float Time, Quaternion Value)> RotationKeys = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 2580 |
| `new` | `Track` | `List<(float Time, Vector3 Value)> ScaleKeys = new()` | `YamaEngine/Assets/InterchangeSystem.cs` | 2581 |
| `operator` | `ObjFaceVertex` | `static bool operator ==(ObjFaceVertex a, ObjFaceVertex b)` | `YamaEngine/Assets/ObjImporter.cs` | 45 |
| `operator` | `ObjFaceVertex` | `static bool operator !=(ObjFaceVertex a, ObjFaceVertex b)` | `YamaEngine/Assets/ObjImporter.cs` | 46 |
