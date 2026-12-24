# 签名倒排索引 · `YamaEngine.Processing`

> 247 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 247 |
| 不同成员名 | 224 |
| 涉及类型 | 40 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `0` | `BVHNode` | `int Count; // > 0 = leaf count, 0 = internal` | `YamaEngine/Processing/LightmapBaker.cs` | 692 |
| `AABB` | `AABB` | `AABB(Vector3 min, Vector3 max)` | `YamaEngine/Processing/LightmapBaker.cs` | 532 |
| `ACES` | `HDRProcessor` | `static Vector3 ACES(Vector3 x)` | `YamaEngine/Processing/TextureProcessor.cs` | 1581 |
| `AOSamples` | `LightmapSettings` | `int AOSamples` | `YamaEngine/Processing/LightmapBaker.cs` | 108 |
| `AddPlane` | `QEMatrix` | `void AddPlane(Vector3 normal, Vector3 point)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 148 |
| `Algorithm` | `TextureAtlasPacker` | `PackingAlgorithm Algorithm` | `YamaEngine/Processing/TextureProcessor.cs` | 1081 |
| `AmbientColor` | `BakingScene` | `Vector3 AmbientColor` | `YamaEngine/Processing/LightmapBaker.cs` | 35 |
| `AmbientMode` | `LightmapSettings` | `AmbientOcclusionMode AmbientMode` | `YamaEngine/Processing/LightmapBaker.cs` | 123 |
| `ApplyExposure` | `HDRProcessor` | `static Vector4 ApplyExposure(Vector4 color, float exposureEV)` | `YamaEngine/Processing/TextureProcessor.cs` | 1566 |
| `Area` | `Triangle` | `float Area()` | `YamaEngine/Processing/LightmapBaker.cs` | 671 |
| `At` | `Ray` | `Vector3 At(float t)` | `YamaEngine/Processing/LightmapBaker.cs` | 521 |
| `BakeProbes` | `IrradianceProbeBaker` | `IrradianceProbeData[] BakeProbes(BakedLightmap[] bakedLightmaps, List<BakingMesh> meshes,` | `YamaEngine/Processing/LightmapBaker.cs` | 1476 |
| `BakeScene` | `LightmapBaker` | `BakedLightmap[] BakeScene(BakingScene scene, LightmapSettings settings)` | `YamaEngine/Processing/LightmapBaker.cs` | 1069 |
| `BlendFactor` | `CrossFadeState` | `float BlendFactor` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 1159 |
| `BoundaryWeight` | `QEMeshSimplifier` | `float BoundaryWeight` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 271 |
| `BoundingSphereRadius` | `LODChain` | `float BoundingSphereRadius` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 728 |
| `Bounds` | `BVHNode` | `AABB Bounds` | `YamaEngine/Processing/LightmapBaker.cs` | 685 |
| `BoxFilter` | `FilterMode` | `static TextureBuffer BoxFilter(TextureBuffer source, int targetWidth, int targetHeight)` | `YamaEngine/Processing/TextureProcessor.cs` | 196 |
| `BoxFilterNearest` | `FilterMode` | `static TextureBuffer BoxFilterNearest(TextureBuffer source, int targetWidth, int targetHeight)` | `YamaEngine/Processing/TextureProcessor.cs` | 232 |
| `Build` | `BVHBuilder` | `void Build(List<Triangle> triangles)` | `YamaEngine/Processing/LightmapBaker.cs` | 733 |
| `BuildDefaultLODLevels` | `LODChainGenerator` | `static LODLevel[] BuildDefaultLODLevels(int originalTriangleCount)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 883 |
| `BuildEdgeList` | `QEMeshSimplifier` | `static List<(int A, int B)> BuildEdgeList(List<int[]> triangles)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 384 |
| `Center` | `AABB` | `Vector3 Center` | `YamaEngine/Processing/LightmapBaker.cs` | 601 |
| `ChannelMapping` | `NormalMapGenerator` | `NormalMapChannelMapping ChannelMapping` | `YamaEngine/Processing/TextureProcessor.cs` | 399 |
| `ChartId` | `UVChart` | `int ChartId` | `YamaEngine/Processing/LightmapBaker.cs` | 478 |
| `CollapsePosition` | `EdgeCollapse` | `Vector3 CollapsePosition` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 242 |
| `Color` | `BakingLight` | `Vector3 Color` | `YamaEngine/Processing/LightmapBaker.cs` | 65 |
| `ColorData` | `BakedLightmap` | `Vector3[] ColorData` | `YamaEngine/Processing/LightmapBaker.cs` | 998 |
| `CompareTo` | `EdgeCollapse` | `int CompareTo(EdgeCollapse? other)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 250 |
| `Compress` | `TextureCompressor` | `byte[] Compress(TextureBuffer source, BlockCompressionFormat format)` | `YamaEngine/Processing/TextureProcessor.cs` | 580 |
| `CompressASTC` | `TextureCompressor` | `static byte[] CompressASTC(TextureBuffer source, int blockSize = 4, int blockSizeY = 4)` | `YamaEngine/Processing/TextureProcessor.cs` | 857 |
| `CompressBC1` | `TextureCompressor` | `static byte[] CompressBC1(TextureBuffer source)` | `YamaEngine/Processing/TextureProcessor.cs` | 618 |
| `CompressBC3` | `TextureCompressor` | `static byte[] CompressBC3(TextureBuffer source)` | `YamaEngine/Processing/TextureProcessor.cs` | 718 |
| `CompressBC5` | `TextureCompressor` | `static byte[] CompressBC5(TextureBuffer source)` | `YamaEngine/Processing/TextureProcessor.cs` | 790 |
| `CompressBC7` | `TextureCompressor` | `static byte[] CompressBC7(TextureBuffer source)` | `YamaEngine/Processing/TextureProcessor.cs` | 832 |
| `ComputeEdgeCollapseCost` | `QEMeshSimplifier` | `float ComputeEdgeCollapseCost(int v0, int v1, out Vector3 collapsePos)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 439 |
| `ComputeScreenSizeThresholds` | `LODChainGenerator` | `void ComputeScreenSizeThresholds(LODChain chain)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 859 |
| `ComputeVertexQuadrics` | `QEMeshSimplifier` | `QEMatrix[] ComputeVertexQuadrics()` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 404 |
| `Create` | `TextureBuffer` | `static TextureBuffer Create(int width, int height)` | `YamaEngine/Processing/TextureProcessor.cs` | 84 |
| `CrossFadeFrames` | `LODSwitchController` | `int CrossFadeFrames` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 954 |
| `Data` | `TextureBuffer` | `float[] Data` | `YamaEngine/Processing/TextureProcessor.cs` | 37 |
| `DefaultLODCount` | `LODChainGenerator` | `const int DefaultLODCount = 5` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 764 |
| `DefaultTriangleRatios` | `LODChainGenerator` | `static readonly float[] DefaultTriangleRatios =` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 767 |
| `DenoiseIterations` | `LightmapSettings` | `int DenoiseIterations` | `YamaEngine/Processing/LightmapBaker.cs` | 117 |
| `DenoiseLightmap` | `LightmapBaker` | `static void DenoiseLightmap(BakedLightmap lightmap, int iterations)` | `YamaEngine/Processing/LightmapBaker.cs` | 1298 |
| `DirectSamples` | `LightmapSettings` | `int DirectSamples` | `YamaEngine/Processing/LightmapBaker.cs` | 105 |
| `Direction` | `Ray` | `Vector3 Direction` | `YamaEngine/Processing/LightmapBaker.cs` | 506 |
| `DirectionalityData` | `BakedLightmap` | `Vector3[] DirectionalityData` | `YamaEngine/Processing/LightmapBaker.cs` | 1000 |
| `Empty` | `AABB` | `static AABB Empty` | `YamaEngine/Processing/LightmapBaker.cs` | 539 |
| `Error` | `EdgeCollapse` | `float Error` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 245 |
| `EstimatedRemainingMs` | `ProgressReport` | `long EstimatedRemainingMs` | `YamaEngine/Processing/LightmapBaker.cs` | 1023 |
| `Evaluate` | `QEMatrix` | `float Evaluate(Vector3 vertex)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 171 |
| `EvaluateSHBasisL2` | `IrradianceProbeBaker` | `static float[] EvaluateSHBasisL2(Vector3 dir)` | `YamaEngine/Processing/LightmapBaker.cs` | 1607 |
| `EvaluateSHIrradiance` | `IrradianceProbeBaker` | `static Vector3 EvaluateSHIrradiance(float[] shR, float[] shG, float[] shB, Vector3 dir)` | `YamaEngine/Processing/LightmapBaker.cs` | 1628 |
| `Expand` | `AABB` | `void Expand(Vector3 point)` | `YamaEngine/Processing/LightmapBaker.cs` | 580 |
| `Exposure` | `HDRProcessor` | `float Exposure` | `YamaEngine/Processing/TextureProcessor.cs` | 1491 |
| `Faces` | `UVChart` | `List<int> Faces` | `YamaEngine/Processing/LightmapBaker.cs` | 479 |
| `Format` | `TextureBuffer` | `TexturePixelFormat Format` | `YamaEngine/Processing/TextureProcessor.cs` | 35 |
| `FromGrayscale` | `TextureBuffer` | `static TextureBuffer FromGrayscale(int width, int height, float[] gray)` | `YamaEngine/Processing/TextureProcessor.cs` | 95 |
| `FromHeightMap` | `NormalMapGenerator` | `TextureBuffer FromHeightMap(TextureBuffer heightMap)` | `YamaEngine/Processing/TextureProcessor.cs` | 405 |
| `FromTexture` | `NormalMapGenerator` | `TextureBuffer FromTexture(TextureBuffer colorTexture)` | `YamaEngine/Processing/TextureProcessor.cs` | 452 |
| `GenerateAtlas` | `TextureAtlasPacker` | `AtlasPage[] GenerateAtlas(TextureInput[] inputs)` | `YamaEngine/Processing/TextureProcessor.cs` | 1088 |
| `GenerateCharts` | `LightmapUVGenerator` | `List<UVChart> GenerateCharts(BakingMesh mesh)` | `YamaEngine/Processing/LightmapBaker.cs` | 203 |
| `GenerateLODChain` | `LODChainGenerator` | `LODChain GenerateLODChain(MeshData mesh, LODLevel[]? lodLevels = null)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 775 |
| `GenerateLightmapUVs` | `LightmapUVGenerator` | `List<Vector2> GenerateLightmapUVs(BakingMesh mesh)` | `YamaEngine/Processing/LightmapBaker.cs` | 168 |
| `GenerateMipChain` | `FilterMode` | `TextureBuffer[] GenerateMipChain(TextureBuffer source, FilterMode filter = FilterMode.Box)` | `YamaEngine/Processing/TextureProcessor.cs` | 153 |
| `GenerateOctahedralMap` | `IrradianceProbeBaker` | `Vector3[] GenerateOctahedralMap(IrradianceProbeData probe, int resolution)` | `YamaEngine/Processing/LightmapBaker.cs` | 1645 |
| `GenerateProbeGrid` | `IrradianceProbeBaker` | `Vector3[] GenerateProbeGrid(AABB bounds)` | `YamaEngine/Processing/LightmapBaker.cs` | 1565 |
| `GetAxis` | `Vector3AxisExtensions` | `static float GetAxis(this Vector3 v, int axis)` | `YamaEngine/Processing/LightmapBaker.cs` | 1749 |
| `GetBounds` | `Triangle` | `AABB GetBounds()` | `YamaEngine/Processing/LightmapBaker.cs` | 662 |
| `GetColor` | `BakedLightmap` | `Vector3 GetColor(int x, int y)` | `YamaEngine/Processing/LightmapBaker.cs` | 1003 |
| `GetCrossFadeState` | `LODSwitchController` | `(int OldLevel, int NewLevel, float BlendFactor) GetCrossFadeState(int meshId)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 1064 |
| `GetPixel` | `TextureBuffer` | `Vector4 GetPixel(int x, int y)` | `YamaEngine/Processing/TextureProcessor.cs` | 43 |
| `GridResolution` | `IrradianceProbeBaker` | `int GridResolution` | `YamaEngine/Processing/LightmapBaker.cs` | 1460 |
| `Height` | `AtlasPage` | `int Height` | `YamaEngine/Processing/TextureProcessor.cs` | 1401 |
| `Height` | `AtlasRect` | `int X, Y, Width, Height` | `YamaEngine/Processing/TextureProcessor.cs` | 1466 |
| `Height` | `AtlasRegion` | `int Height` | `YamaEngine/Processing/TextureProcessor.cs` | 1424 |
| `Height` | `BakedLightmap` | `int Height` | `YamaEngine/Processing/LightmapBaker.cs` | 996 |
| `Height` | `Rect` | `int X, Y, Width, Height` | `YamaEngine/Processing/LightmapBaker.cs` | 491 |
| `Height` | `TextureBuffer` | `int Height` | `YamaEngine/Processing/TextureProcessor.cs` | 33 |
| `Height` | `TextureInput` | `int Height` | `YamaEngine/Processing/TextureProcessor.cs` | 1384 |
| `Height` | `UVChart` | `int Height` | `YamaEngine/Processing/LightmapBaker.cs` | 485 |
| `Hit` | `HitResult` | `bool Hit` | `YamaEngine/Processing/LightmapBaker.cs` | 713 |
| `HysteresisFactor` | `LODSwitchController` | `float HysteresisFactor` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 946 |
| `Indices` | `BakingMesh` | `List<uint> Indices` | `YamaEngine/Processing/LightmapBaker.cs` | 50 |
| `Indices` | `MeshData` | `List<uint> Indices` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 51 |
| `IndirectBounces` | `LightmapSettings` | `int IndirectBounces` | `YamaEngine/Processing/LightmapBaker.cs` | 111 |
| `IndirectSamples` | `LightmapSettings` | `int IndirectSamples` | `YamaEngine/Processing/LightmapBaker.cs` | 114 |
| `InnerConeAngle` | `BakingLight` | `float InnerConeAngle` | `YamaEngine/Processing/LightmapBaker.cs` | 71 |
| `InputName` | `AtlasRegion` | `string InputName` | `YamaEngine/Processing/TextureProcessor.cs` | 1416 |
| `Intensity` | `BakingLight` | `float Intensity` | `YamaEngine/Processing/LightmapBaker.cs` | 67 |
| `Intersect` | `AABB` | `bool Intersect(Ray ray, out float tNear, out float tFar)` | `YamaEngine/Processing/LightmapBaker.cs` | 544 |
| `Intersect` | `Triangle` | `bool Intersect(Ray ray, out float t, out float u, out float v)` | `YamaEngine/Processing/LightmapBaker.cs` | 629 |
| `IsActive` | `CrossFadeState` | `bool IsActive` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 1156 |
| `IsBoundary` | `EdgeCollapse` | `bool IsBoundary` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 248 |
| `IsLeaf` | `BVHNode` | `bool IsLeaf` | `YamaEngine/Processing/LightmapBaker.cs` | 694 |
| `KaiserFilter` | `FilterMode` | `static TextureBuffer KaiserFilter(TextureBuffer source, int targetWidth, int targetHeight)` | `YamaEngine/Processing/TextureProcessor.cs` | 255 |
| `LODLevel` | `LODLevel` | `LODLevel()` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 90 |
| `LODLevel` | `LODLevel` | `LODLevel(int level, float screenSize, int maxTriangles, float targetError)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 92 |
| `LeftFirst` | `BVHNode` | `int LeftFirst` | `YamaEngine/Processing/LightmapBaker.cs` | 691 |
| `Level` | `LODEntry` | `int Level` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 737 |
| `Level` | `LODLevel` | `int Level` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 70 |
| `Levels` | `LODChain` | `List<LODEntry> Levels` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 722 |
| `LightmapUVs` | `BakingMesh` | `List<Vector2> LightmapUVs` | `YamaEngine/Processing/LightmapBaker.cs` | 48 |
| `Lights` | `BakingScene` | `List<BakingLight> Lights` | `YamaEngine/Processing/LightmapBaker.cs` | 33 |
| `LinearToSRGB` | `HDRProcessor` | `static Vector3 LinearToSRGB(Vector3 linear)` | `YamaEngine/Processing/TextureProcessor.cs` | 1542 |
| `M03` | `QEMatrix` | `float M00, M01, M02, M03` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 120 |
| `M13` | `QEMatrix` | `float M11, M12, M13` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 121 |
| `M23` | `QEMatrix` | `float M22, M23` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 122 |
| `M33` | `QEMatrix` | `float M33` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 123 |
| `MaterialIndex` | `BakingMesh` | `int MaterialIndex` | `YamaEngine/Processing/LightmapBaker.cs` | 52 |
| `Max` | `AABB` | `Vector3 Max` | `YamaEngine/Processing/LightmapBaker.cs` | 530 |
| `MaxAtlasSize` | `TextureAtlasPacker` | `int MaxAtlasSize` | `YamaEngine/Processing/TextureProcessor.cs` | 1072 |
| `MaxErrorThreshold` | `QEMeshSimplifier` | `float MaxErrorThreshold` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 280 |
| `MaxScreenCoverage` | `LODSwitchController` | `float MaxScreenCoverage` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 949 |
| `MaxTriangles` | `LODLevel` | `int MaxTriangles` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 82 |
| `MaxVertices` | `LODLevel` | `int MaxVertices` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 79 |
| `Mesh` | `LODEntry` | `MeshData Mesh` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 743 |
| `Meshes` | `BakingScene` | `List<BakingMesh> Meshes` | `YamaEngine/Processing/LightmapBaker.cs` | 31 |
| `Min` | `AABB` | `Vector3 Min` | `YamaEngine/Processing/LightmapBaker.cs` | 529 |
| `Miss` | `HitResult` | `static HitResult Miss` | `YamaEngine/Processing/LightmapBaker.cs` | 715 |
| `Mode` | `LightmapSettings` | `LightmapMode Mode` | `YamaEngine/Processing/LightmapBaker.cs` | 102 |
| `NPOTResize` | `FilterMode` | `static TextureBuffer NPOTResize(TextureBuffer source)` | `YamaEngine/Processing/TextureProcessor.cs` | 324 |
| `Name` | `TextureInput` | `string Name` | `YamaEngine/Processing/TextureProcessor.cs` | 1378 |
| `NewLevel` | `CrossFadeState` | `int NewLevel` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 1158 |
| `Nodes` | `BVHBuilder` | `List<BVHNode> Nodes` | `YamaEngine/Processing/LightmapBaker.cs` | 730 |
| `Normal` | `HitResult` | `Vector3 Normal` | `YamaEngine/Processing/LightmapBaker.cs` | 705 |
| `Normal` | `Triangle` | `Vector3 Normal` | `YamaEngine/Processing/LightmapBaker.cs` | 611 |
| `NormalWeight` | `QEMeshSimplifier` | `float NormalWeight` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 277 |
| `Normals` | `BakingMesh` | `List<Vector3> Normals` | `YamaEngine/Processing/LightmapBaker.cs` | 46 |
| `Normals` | `MeshData` | `List<Vector3> Normals` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 47 |
| `OctahedralMap` | `IrradianceProbeData` | `Vector3[]? OctahedralMap` | `YamaEngine/Processing/LightmapBaker.cs` | 1738 |
| `OffsetU` | `UVRemap` | `float OffsetU` | `YamaEngine/Processing/TextureProcessor.cs` | 1445 |
| `OffsetV` | `UVRemap` | `float OffsetV` | `YamaEngine/Processing/TextureProcessor.cs` | 1447 |
| `OldLevel` | `CrossFadeState` | `int OldLevel` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 1157 |
| `OnProgress` | `LightmapBaker` | `Action<ProgressReport>? OnProgress` | `YamaEngine/Processing/LightmapBaker.cs` | 1061 |
| `OnProgressChanged` | `ProgressReport` | `event Action<ProgressReport>? OnProgressChanged` | `YamaEngine/Processing/LightmapBaker.cs` | 1030 |
| `OptimalPosition` | `QEMatrix` | `Vector3 OptimalPosition()` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 190 |
| `Origin` | `Ray` | `Vector3 Origin` | `YamaEngine/Processing/LightmapBaker.cs` | 504 |
| `OriginalHeight` | `TextureInput` | `int OriginalHeight` | `YamaEngine/Processing/TextureProcessor.cs` | 1388 |
| `OriginalTriangleCount` | `LODChain` | `int OriginalTriangleCount` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 725 |
| `OriginalWidth` | `TextureInput` | `int OriginalWidth` | `YamaEngine/Processing/TextureProcessor.cs` | 1386 |
| `OuterConeAngle` | `BakingLight` | `float OuterConeAngle` | `YamaEngine/Processing/LightmapBaker.cs` | 73 |
| `PackCharts` | `LightmapUVGenerator` | `void PackCharts(List<UVChart> charts, int textureSize, int padding)` | `YamaEngine/Processing/LightmapBaker.cs` | 281 |
| `PackX` | `UVChart` | `int PackX` | `YamaEngine/Processing/LightmapBaker.cs` | 482 |
| `PackY` | `UVChart` | `int PackY` | `YamaEngine/Processing/LightmapBaker.cs` | 483 |
| `PackedUVs` | `UVChart` | `List<Vector2> PackedUVs` | `YamaEngine/Processing/LightmapBaker.cs` | 481 |
| `Padding` | `LightmapSettings` | `int Padding` | `YamaEngine/Processing/LightmapBaker.cs` | 120 |
| `Padding` | `LightmapUVGenerator` | `int Padding` | `YamaEngine/Processing/LightmapBaker.cs` | 160 |
| `Padding` | `TextureAtlasPacker` | `int Padding` | `YamaEngine/Processing/TextureProcessor.cs` | 1075 |
| `PixelCount` | `TextureBuffer` | `int PixelCount` | `YamaEngine/Processing/TextureProcessor.cs` | 40 |
| `Point` | `HitResult` | `Vector3 Point` | `YamaEngine/Processing/LightmapBaker.cs` | 703 |
| `Position` | `IrradianceProbeData` | `Vector3 Position` | `YamaEngine/Processing/LightmapBaker.cs` | 1730 |
| `PositionOrDirection` | `BakingLight` | `Vector3 PositionOrDirection` | `YamaEngine/Processing/LightmapBaker.cs` | 63 |
| `Positions` | `BakingMesh` | `List<Vector3> Positions` | `YamaEngine/Processing/LightmapBaker.cs` | 44 |
| `Positions` | `MeshData` | `List<Vector3> Positions` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 45 |
| `ProbeSpacing` | `IrradianceProbeBaker` | `float ProbeSpacing` | `YamaEngine/Processing/LightmapBaker.cs` | 1466 |
| `ProcessedCount` | `ProgressReport` | `int ProcessedCount` | `YamaEngine/Processing/LightmapBaker.cs` | 1025 |
| `Progress` | `ProgressReport` | `float Progress` | `YamaEngine/Processing/LightmapBaker.cs` | 1019 |
| `Quality` | `TextureCompressor` | `QualityPreset Quality` | `YamaEngine/Processing/TextureProcessor.cs` | 575 |
| `Range` | `BakingLight` | `float Range` | `YamaEngine/Processing/LightmapBaker.cs` | 69 |
| `Ray` | `Ray` | `Ray(Vector3 origin, Vector3 direction, float tMin = 0.001f, float tMax = float.MaxValue)` | `YamaEngine/Processing/LightmapBaker.cs` | 512 |
| `Regions` | `AtlasPage` | `List<AtlasRegion> Regions` | `YamaEngine/Processing/TextureProcessor.cs` | 1409 |
| `Reinhard` | `HDRProcessor` | `static Vector3 Reinhard(Vector3 x)` | `YamaEngine/Processing/TextureProcessor.cs` | 1597 |
| `RemainingFrames` | `CrossFadeState` | `int RemainingFrames` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 1160 |
| `Remap` | `UVRemap` | `Vector2 Remap(Vector2 originalUV)` | `YamaEngine/Processing/TextureProcessor.cs` | 1454 |
| `RemapNormalToColor` | `NormalMapGenerator` | `Vector4 RemapNormalToColor(Vector3 normal)` | `YamaEngine/Processing/TextureProcessor.cs` | 489 |
| `Report` | `ProgressReport` | `void Report(float progress, string stage, long remainingMs = 0, int processed = 0, int total = 0)` | `YamaEngine/Processing/LightmapBaker.cs` | 1033 |
| `Reset` | `LODSwitchController` | `void Reset(int meshId)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 1075 |
| `ResetGroup` | `LODSwitchController` | `void ResetGroup(int actorId)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 1083 |
| `Resolution` | `LightmapSettings` | `int Resolution` | `YamaEngine/Processing/LightmapBaker.cs` | 99 |
| `SHCoefficientsB` | `IrradianceProbeData` | `float[] SHCoefficientsB` | `YamaEngine/Processing/LightmapBaker.cs` | 1736 |
| `SHCoefficientsG` | `IrradianceProbeData` | `float[] SHCoefficientsG` | `YamaEngine/Processing/LightmapBaker.cs` | 1734 |
| `SHCoefficientsR` | `IrradianceProbeData` | `float[] SHCoefficientsR` | `YamaEngine/Processing/LightmapBaker.cs` | 1732 |
| `SHL2CoeffCount` | `IrradianceProbeBaker` | `const int SHL2CoeffCount = 9` | `YamaEngine/Processing/LightmapBaker.cs` | 1457 |
| `SRGBToLinear` | `HDRProcessor` | `static Vector3 SRGBToLinear(Vector3 srgb)` | `YamaEngine/Processing/TextureProcessor.cs` | 1554 |
| `SampleBilinear` | `TextureBuffer` | `Vector4 SampleBilinear(float u, float v)` | `YamaEngine/Processing/TextureProcessor.cs` | 60 |
| `SamplesPerProbe` | `IrradianceProbeBaker` | `int SamplesPerProbe` | `YamaEngine/Processing/LightmapBaker.cs` | 1463 |
| `ScaleU` | `UVRemap` | `float ScaleU` | `YamaEngine/Processing/TextureProcessor.cs` | 1441 |
| `ScaleV` | `UVRemap` | `float ScaleV` | `YamaEngine/Processing/TextureProcessor.cs` | 1443 |
| `ScreenSize` | `LODLevel` | `float ScreenSize` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 76 |
| `ScreenSizeThreshold` | `LODEntry` | `float ScreenSizeThreshold` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 740 |
| `SetColor` | `BakedLightmap` | `void SetColor(int x, int y, Vector3 color)` | `YamaEngine/Processing/LightmapBaker.cs` | 1006 |
| `SetPixel` | `TextureBuffer` | `void SetPixel(int x, int y, Vector4 color)` | `YamaEngine/Processing/TextureProcessor.cs` | 50 |
| `SharpAngleThreshold` | `LightmapUVGenerator` | `float SharpAngleThreshold` | `YamaEngine/Processing/LightmapBaker.cs` | 157 |
| `Simplify` | `QEMeshSimplifier` | `MeshData Simplify(MeshData input, int targetTriangles)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 299 |
| `SourceHeight` | `AtlasRegion` | `int SourceHeight` | `YamaEngine/Processing/TextureProcessor.cs` | 1428 |
| `SourceWidth` | `AtlasRegion` | `int SourceWidth` | `YamaEngine/Processing/TextureProcessor.cs` | 1426 |
| `Stage` | `ProgressReport` | `string Stage` | `YamaEngine/Processing/LightmapBaker.cs` | 1021 |
| `Strength` | `NormalMapGenerator` | `float Strength` | `YamaEngine/Processing/TextureProcessor.cs` | 396 |
| `SurfaceArea` | `AABB` | `float SurfaceArea()` | `YamaEngine/Processing/LightmapBaker.cs` | 594 |
| `T` | `HitResult` | `float T` | `YamaEngine/Processing/LightmapBaker.cs` | 701 |
| `TMax` | `Ray` | `float TMax` | `YamaEngine/Processing/LightmapBaker.cs` | 510 |
| `TMin` | `Ray` | `float TMin` | `YamaEngine/Processing/LightmapBaker.cs` | 508 |
| `TargetError` | `LODLevel` | `float TargetError` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 85 |
| `TexCoordWeight` | `QEMeshSimplifier` | `float TexCoordWeight` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 274 |
| `TexCoords` | `MeshData` | `List<Vector2> TexCoords` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 49 |
| `Texture` | `TextureInput` | `TextureBuffer? Texture` | `YamaEngine/Processing/TextureProcessor.cs` | 1380 |
| `TextureData` | `AtlasPage` | `TextureBuffer? TextureData` | `YamaEngine/Processing/TextureProcessor.cs` | 1407 |
| `TextureSize` | `LightmapUVGenerator` | `int TextureSize` | `YamaEngine/Processing/LightmapBaker.cs` | 163 |
| `ToneMap` | `HDRProcessor` | `TextureBuffer ToneMap(TextureBuffer source, ToneMappingAlgorithm? algorithm = null)` | `YamaEngine/Processing/TextureProcessor.cs` | 1496 |
| `ToneMapping` | `HDRProcessor` | `ToneMappingAlgorithm ToneMapping` | `YamaEngine/Processing/TextureProcessor.cs` | 1488 |
| `TotalCount` | `ProgressReport` | `int TotalCount` | `YamaEngine/Processing/LightmapBaker.cs` | 1027 |
| `Trace` | `BVHBuilder` | `HitResult Trace(Ray ray)` | `YamaEngine/Processing/LightmapBaker.cs` | 758 |
| `Transform` | `BakingMesh` | `Matrix4x4 Transform` | `YamaEngine/Processing/LightmapBaker.cs` | 54 |
| `Triangle` | `Triangle` | `Triangle(Vector3 v0, Vector3 v1, Vector3 v2)` | `YamaEngine/Processing/LightmapBaker.cs` | 613 |
| `TriangleCount` | `LODEntry` | `int TriangleCount` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 746 |
| `TriangleCount` | `MeshData` | `int TriangleCount` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 54 |
| `TriangleIndex` | `HitResult` | `int TriangleIndex` | `YamaEngine/Processing/LightmapBaker.cs` | 711 |
| `TriangleRatio` | `LODEntry` | `float TriangleRatio` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 749 |
| `TriangleRatio` | `LODLevel` | `float TriangleRatio` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 88 |
| `Triangles` | `BVHBuilder` | `List<Triangle> Triangles` | `YamaEngine/Processing/LightmapBaker.cs` | 727 |
| `TrimOffsetU` | `UVRemap` | `float TrimOffsetU` | `YamaEngine/Processing/TextureProcessor.cs` | 1449 |
| `TrimOffsetV` | `UVRemap` | `float TrimOffsetV` | `YamaEngine/Processing/TextureProcessor.cs` | 1451 |
| `TrimTransparent` | `TextureAtlasPacker` | `bool TrimTransparent` | `YamaEngine/Processing/TextureProcessor.cs` | 1078 |
| `TrimmedOffsetX` | `TextureInput` | `int TrimmedOffsetX` | `YamaEngine/Processing/TextureProcessor.cs` | 1390 |
| `TrimmedOffsetY` | `TextureInput` | `int TrimmedOffsetY` | `YamaEngine/Processing/TextureProcessor.cs` | 1392 |
| `TrimmedX` | `AtlasRegion` | `int TrimmedX` | `YamaEngine/Processing/TextureProcessor.cs` | 1430 |
| `TrimmedY` | `AtlasRegion` | `int TrimmedY` | `YamaEngine/Processing/TextureProcessor.cs` | 1432 |
| `Type` | `BakingLight` | `BakingLightType Type` | `YamaEngine/Processing/LightmapBaker.cs` | 61 |
| `U` | `HitResult` | `float U` | `YamaEngine/Processing/LightmapBaker.cs` | 707 |
| `UVRemap` | `AtlasRegion` | `UVRemap? UVRemap` | `YamaEngine/Processing/TextureProcessor.cs` | 1434 |
| `Uncharted2Filmic` | `HDRProcessor` | `static Vector3 Uncharted2Filmic(Vector3 x)` | `YamaEngine/Processing/TextureProcessor.cs` | 1610 |
| `Union` | `AABB` | `void Union(AABB other)` | `YamaEngine/Processing/LightmapBaker.cs` | 587 |
| `UpdateGroupLOD` | `LODSwitchController` | `void UpdateGroupLOD(int actorId, List<int> meshIds, LODChain lodChain,` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 1017 |
| `UpdateLOD` | `LODSwitchController` | `int UpdateLOD(int meshId, LODChain lodChain, float screenCoverage)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 984 |
| `UsedHeight` | `AtlasPage` | `int UsedHeight` | `YamaEngine/Processing/TextureProcessor.cs` | 1405 |
| `UsedWidth` | `AtlasPage` | `int UsedWidth` | `YamaEngine/Processing/TextureProcessor.cs` | 1403 |
| `V` | `HitResult` | `float V` | `YamaEngine/Processing/LightmapBaker.cs` | 709 |
| `V0` | `EdgeCollapse` | `int V0` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 236 |
| `V1` | `EdgeCollapse` | `int V1` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 239 |
| `V2` | `Triangle` | `Vector3 V0, V1, V2` | `YamaEngine/Processing/LightmapBaker.cs` | 609 |
| `Valid` | `IrradianceProbeData` | `bool Valid` | `YamaEngine/Processing/LightmapBaker.cs` | 1740 |
| `VertexCount` | `MeshData` | `int VertexCount` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 56 |
| `Vertices` | `UVChart` | `List<int> Vertices` | `YamaEngine/Processing/LightmapBaker.cs` | 480 |
| `Width` | `AtlasPage` | `int Width` | `YamaEngine/Processing/TextureProcessor.cs` | 1399 |
| `Width` | `AtlasRegion` | `int Width` | `YamaEngine/Processing/TextureProcessor.cs` | 1422 |
| `Width` | `BakedLightmap` | `int Width` | `YamaEngine/Processing/LightmapBaker.cs` | 994 |
| `Width` | `TextureBuffer` | `int Width` | `YamaEngine/Processing/TextureProcessor.cs` | 31 |
| `Width` | `TextureInput` | `int Width` | `YamaEngine/Processing/TextureProcessor.cs` | 1382 |
| `Width` | `UVChart` | `int Width` | `YamaEngine/Processing/LightmapBaker.cs` | 484 |
| `WorldBounds` | `BakingScene` | `AABB WorldBounds` | `YamaEngine/Processing/LightmapBaker.cs` | 37 |
| `X` | `AtlasRegion` | `int X` | `YamaEngine/Processing/TextureProcessor.cs` | 1418 |
| `Y` | `AtlasRegion` | `int Y` | `YamaEngine/Processing/TextureProcessor.cs` | 1420 |
| `Zero` | `QEMatrix` | `static QEMatrix Zero` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 126 |
| `b` | `QEMatrix` | `static QEMatrix operator +(QEMatrix a, QEMatrix b)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 129 |
| `s` | `QEMatrix` | `static QEMatrix operator *(QEMatrix q, float s)` | `YamaEngine/Processing/LODGeneratorSystem.cs` | 214 |
