# 签名倒排索引 · `YamaEngine.MicroCluster`

> 191 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 191 |
| 不同成员名 | 167 |
| 涉及类型 | 22 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Area` | `Triangle` | `float Area` | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 105 |
| `AssetId` | `MicroClusterPage` | `string AssetId` | `YamaEngine/MicroCluster/MicroClusterStreaming.cs` | 132 |
| `BeginFrame` | `MicroClusterVisibility` | `void BeginFrame()` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 286 |
| `BitStream` | `BitStream` | `BitStream(int initialCapacityBytes = 256)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 259 |
| `BitStream` | `BitStream` | `BitStream(byte[] data)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 269 |
| `Bounds` | `MicroClusterCluster` | `YamaEngine.Rendering.BoundingBox Bounds` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 54 |
| `BoundsCenter` | `MicroClusterCluster` | `Vector3 BoundsCenter` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 121 |
| `BoundsCenter` | `MicroClusterClusterData` | `Vector3 BoundsCenter` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 27 |
| `BoundsExtent` | `MicroClusterClusterData` | `Vector3 BoundsExtent` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 32 |
| `BoundsMax` | `Mesh` | `Vector3 BoundsMax` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 222 |
| `BoundsMax` | `MicroClusterCluster` | `Vector3 BoundsMax` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 42 |
| `BoundsMaxX` | `MicroClusterMeshHeader` | `float BoundsMaxX` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 759 |
| `BoundsMaxY` | `MicroClusterMeshHeader` | `float BoundsMaxY` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 762 |
| `BoundsMaxZ` | `MicroClusterMeshHeader` | `float BoundsMaxZ` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 765 |
| `BoundsMin` | `Mesh` | `Vector3 BoundsMin` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 219 |
| `BoundsMin` | `MicroClusterCluster` | `Vector3 BoundsMin` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 39 |
| `BoundsMinX` | `MicroClusterMeshHeader` | `float BoundsMinX` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 750 |
| `BoundsMinY` | `MicroClusterMeshHeader` | `float BoundsMinY` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 753 |
| `BoundsMinZ` | `MicroClusterMeshHeader` | `float BoundsMinZ` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 756 |
| `BoundsRadius` | `MicroClusterCluster` | `float BoundsRadius` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 134 |
| `BuildVisibilityTexture` | `MicroClusterVisibility` | `void BuildVisibilityTexture(RHICommandList cmd, Matrix4x4 viewProj, List<MicroClusterCluster> clusters)` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 378 |
| `CURRENT_VERSION` | `MicroClusterFileHeader` | `static readonly uint CURRENT_VERSION = 1` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 653 |
| `CalculateBounds` | `MicroClusterCluster` | `void CalculateBounds()` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 93 |
| `CalculateParentError` | `MicroClusterCluster` | `void CalculateParentError()` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 107 |
| `Center` | `Triangle` | `Vector3 Center` | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 104 |
| `ChildClusterIds` | `MicroClusterCluster` | `List<int> ChildClusterIds` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 58 |
| `ClearClusters` | `MicroClusterVisibility` | `void ClearClusters()` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 155 |
| `ClusterBuffer` | `MicroClusterVisibility` | `RHIBuffer? ClusterBuffer` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 85 |
| `ClusterCount` | `MicroClusterFileHeader` | `uint ClusterCount` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 638 |
| `ClusterCount` | `MicroClusterMeshHeader` | `uint ClusterCount` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 738 |
| `ClusterCullCS` | `EdgeCollapseCandidate` | `const string ClusterCullCS = @"` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 401 |
| `ClusterId` | `MicroClusterCluster` | `int ClusterId` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 30 |
| `ClusterRenderPS` | `VS_OUTPUT` | `const string ClusterRenderPS = @"` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 763 |
| `ClusterRenderVS` | `EdgeCollapseCandidate` | `const string ClusterRenderVS = @"` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 598 |
| `ClusterVertex` | `ClusterVertex` | `ClusterVertex(Vector3 position, Vector3 normal, Vector2 uv)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 180 |
| `Clusterize` | `MicroClusterClusterizer` | `List<MicroClusterCluster> Clusterize(Mesh mesh)` | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 37 |
| `CompressCluster` | `MicroClusterDataCompression` | `byte[] CompressCluster(MicroClusterCluster cluster)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 1028 |
| `CompressMesh` | `MicroClusterDataCompression` | `byte[] CompressMesh(Mesh mesh)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 854 |
| `CompressToStream` | `MicroClusterDataCompression` | `void CompressToStream(Stream stream, List<Mesh> meshes)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 1280 |
| `CompressedSize` | `MicroClusterPage` | `int CompressedSize` | `YamaEngine/MicroCluster/MicroClusterStreaming.cs` | 135 |
| `ComputeBounds` | `MicroClusterDataCompression` | `static void ComputeBounds(List<Vector3> positions, out Vector3 boundsMin, out Vector3 boundsMax)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 1433 |
| `ComputeClusterBounds` | `MicroClusterDataCompression` | `static void ComputeClusterBounds(` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 1462 |
| `ComputeClusterBoundsDelta` | `MicroClusterDataCompression` | `float ComputeClusterBoundsDelta(MicroClusterCluster parent, MicroClusterCluster child)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 1184 |
| `CreateDefault` | `MicroClusterFileHeader` | `static MicroClusterFileHeader CreateDefault(uint meshCount, uint clusterCount, uint totalSize, uint flags = 0)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 667 |
| `Data` | `MicroClusterPage` | `byte[] Data` | `YamaEngine/MicroCluster/MicroClusterStreaming.cs` | 134 |
| `DataOffset` | `MicroClusterMeshHeader` | `uint DataOffset` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 744 |
| `DataSize` | `MicroClusterMeshHeader` | `uint DataSize` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 747 |
| `Decode` | `NormalOctahedralEncoder` | `static Vector3 Decode(ushort octX, ushort octY)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 548 |
| `DecodeFromUInt32` | `NormalOctahedralEncoder` | `static Vector3 DecodeFromUInt32(uint packed)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 609 |
| `DecompressCluster` | `MicroClusterDataCompression` | `MicroClusterCluster DecompressCluster(byte[] data)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 1098 |
| `DecompressFromStream` | `MicroClusterDataCompression` | `List<Mesh> DecompressFromStream(Stream stream)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 1351 |
| `DecompressMesh` | `MicroClusterDataCompression` | `Mesh DecompressMesh(byte[] data)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 930 |
| `Dequantize` | `PositionQuantizer` | `Vector3 Dequantize(ushort x, ushort y, ushort z)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 465 |
| `Dispose` | `MicroClusterClusterizer` | `void Dispose()` | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 35 |
| `Dispose` | `MicroClusterStreaming` | `void Dispose()` | `YamaEngine/MicroCluster/MicroClusterStreaming.cs` | 124 |
| `Dispose` | `MicroClusterVisibility` | `void Dispose()` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 412 |
| `EdgeCollapseCS` | `PS_INPUT` | `const string EdgeCollapseCS = @"` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 957 |
| `Encode` | `NormalOctahedralEncoder` | `static void Encode(Vector3 normal, out ushort octX, out ushort octY)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 499 |
| `EncodeToUInt32` | `NormalOctahedralEncoder` | `static uint EncodeToUInt32(Vector3 normal)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 600 |
| `EndFrame` | `MicroClusterVisibility` | `void EndFrame()` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 295 |
| `EvictAll` | `MicroClusterStreaming` | `void EvictAll()` | `YamaEngine/MicroCluster/MicroClusterStreaming.cs` | 117 |
| `FLAG_COMPRESSED_NORMALS` | `MicroClusterFileHeader` | `const uint FLAG_COMPRESSED_NORMALS = 0x01` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 656 |
| `FLAG_DELTA_INDICES` | `MicroClusterFileHeader` | `const uint FLAG_DELTA_INDICES = 0x04` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 662 |
| `FLAG_QUANTIZED_POSITIONS` | `MicroClusterFileHeader` | `const uint FLAG_QUANTIZED_POSITIONS = 0x02` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 659 |
| `FirstTriangle` | `MicroClusterCluster` | `int FirstTriangle` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 84 |
| `Flags` | `MicroClusterFileHeader` | `uint Flags` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 644 |
| `FrameIndex` | `MicroClusterVisibility` | `int FrameIndex` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 50 |
| `FrustumCulledCount` | `MicroClusterVisibility` | `int FrustumCulledCount` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 59 |
| `GeometricError` | `MicroClusterCluster` | `float GeometricError` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 67 |
| `GetAllShaderSources` | `IMPOSTOR_PS_INPUT` | `static string[] GetAllShaderSources()` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 1598 |
| `GetBoundsMax` | `MicroClusterMeshHeader` | `Vector3 GetBoundsMax()` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 816 |
| `GetBoundsMin` | `MicroClusterMeshHeader` | `Vector3 GetBoundsMin()` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 813 |
| `GetCluster` | `MicroClusterVisibility` | `MicroClusterCluster? GetCluster(int clusterId)` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 165 |
| `GetClusterCullCSSource` | `IMPOSTOR_PS_INPUT` | `static string GetClusterCullCSSource()` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 1537 |
| `GetClusterRenderPSSource` | `IMPOSTOR_PS_INPUT` | `static string GetClusterRenderPSSource()` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 1553 |
| `GetClusterRenderVSSource` | `IMPOSTOR_PS_INPUT` | `static string GetClusterRenderVSSource()` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 1545 |
| `GetCompressionStats` | `MicroClusterDataCompression` | `(long originalSize, long compressedSize, float compressionRatio) GetCompressionStats(Mesh mesh)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 1496 |
| `GetEdgeCollapseCSSource` | `IMPOSTOR_PS_INPUT` | `static string GetEdgeCollapseCSSource()` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 1561 |
| `GetImpostorRenderPSSource` | `IMPOSTOR_PS_INPUT` | `static string GetImpostorRenderPSSource()` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 1577 |
| `GetImpostorRenderVSSource` | `IMPOSTOR_PS_INPUT` | `static string GetImpostorRenderVSSource()` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 1569 |
| `HandleStreamingRequest` | `MicroClusterVisibility` | `void HandleStreamingRequest(SceneStreamingRequest request)` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 269 |
| `HeaderSize` | `MicroClusterFileHeader` | `static readonly int HeaderSize = 28` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 647 |
| `HeaderSize` | `MicroClusterMeshHeader` | `static readonly int HeaderSize = 56` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 768 |
| `Id` | `MicroClusterCluster` | `int Id` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 77 |
| `ImpostorRenderPS` | `IMPOSTOR_VS_OUTPUT` | `const string ImpostorRenderPS = @"` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 1398 |
| `ImpostorRenderVS` | `PS_INPUT` | `const string ImpostorRenderVS = @"` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 1218 |
| `Index` | `Triangle` | `int Index` | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 106 |
| `Indices` | `Mesh` | `List<int> Indices` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 213 |
| `Indices` | `MicroClusterCluster` | `List<ushort> Indices` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 36 |
| `IsClusterVisible` | `MicroClusterVisibility` | `bool IsClusterVisible(int clusterId)` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 169 |
| `IsCompressed` | `MicroClusterPage` | `bool IsCompressed` | `YamaEngine/MicroCluster/MicroClusterStreaming.cs` | 136 |
| `IsRegistered` | `MicroClusterVisibility` | `bool IsRegistered` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 94 |
| `IsStreamedIn` | `MicroClusterVisibility` | `bool IsStreamedIn(int clusterId)` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 172 |
| `IsValid` | `MicroClusterFileHeader` | `bool IsValid()` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 711 |
| `IsVisible` | `MicroClusterVisibility` | `bool IsVisible(int clusterId)` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 246 |
| `LODCount` | `MicroClusterClusterData` | `int LODCount` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 38 |
| `LODCount` | `MicroClusterMeshHeader` | `uint LODCount` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 741 |
| `LODLevel` | `MicroClusterCluster` | `int LODLevel` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 45 |
| `LODSwitchCount` | `MicroClusterVisibilityResult` | `int LODSwitchCount` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 117 |
| `LastVisibilityMs` | `MicroClusterVisibility` | `double LastVisibilityMs` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 62 |
| `LengthBits` | `BitStream` | `int LengthBits` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 251 |
| `LengthBytes` | `BitStream` | `int LengthBytes` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 254 |
| `LodLevel` | `MicroClusterCluster` | `int LodLevel` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 70 |
| `Magic` | `MicroClusterFileHeader` | `uint Magic` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 629 |
| `MaterialIndex` | `MicroClusterCluster` | `int MaterialIndex` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 61 |
| `MaterialIndices` | `Mesh` | `List<int> MaterialIndices` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 216 |
| `MaxEdgeLengthRatio` | `MicroClusterClusterizer` | `float MaxEdgeLengthRatio` | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 17 |
| `MaxTrianglesPerCluster` | `MicroClusterClusterizer` | `int MaxTrianglesPerCluster` | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 20 |
| `MaxVisibleClusters` | `MicroClusterVisibilityResult` | `int MaxVisibleClusters` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 107 |
| `MeshCount` | `MicroClusterFileHeader` | `uint MeshCount` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 635 |
| `MicroClusterClusterData` | `MicroClusterClusterData` | `MicroClusterClusterData(` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 72 |
| `MicroClusterClusterizer` | `MicroClusterClusterizer` | `MicroClusterClusterizer()` | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 28 |
| `MicroClusterClusterizer` | `MicroClusterClusterizer` | `MicroClusterClusterizer(RHIDevice device)` | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 30 |
| `MicroClusterStreaming` | `MicroClusterStreaming` | `MicroClusterStreaming(string assetBasePath)` | `YamaEngine/MicroCluster/MicroClusterStreaming.cs` | 25 |
| `MicroClusterStreaming` | `MicroClusterStreaming` | `MicroClusterStreaming(RHIDevice device, MicroClusterClusterizer clusterizer)` | `YamaEngine/MicroCluster/MicroClusterStreaming.cs` | 30 |
| `MicroClusterVisibility` | `MicroClusterVisibility` | `MicroClusterVisibility(RHIDevice? device)` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 73 |
| `MicroClusterVisibility` | `MicroClusterVisibility` | `MicroClusterVisibility(RHIDevice? device, int bufferSizeBytes)` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 79 |
| `MicroClusterVisibilityResult` | `MicroClusterVisibilityResult` | `MicroClusterVisibilityResult(int visibleClusterCount, int maxVisibleClusters)` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 122 |
| `MinLodDistance` | `MicroClusterVisibility` | `float MinLodDistance` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 71 |
| `NANITE_MAGIC` | `MicroClusterFileHeader` | `static readonly uint NANITE_MAGIC = 0x494E414E` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 650 |
| `Name` | `Mesh` | `string Name` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 198 |
| `NameLength` | `MicroClusterMeshHeader` | `uint NameLength` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 729 |
| `Normal` | `ClusterVertex` | `Vector3 Normal` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 177 |
| `Normal` | `Triangle` | `Vector3 Normal` | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 103 |
| `NormalConeAxis` | `MicroClusterCluster` | `Vector3 NormalConeAxis` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 151 |
| `NormalConeCos` | `MicroClusterCluster` | `float NormalConeCos` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 160 |
| `NormalThreshold` | `MicroClusterClusterizer` | `float NormalThreshold` | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 16 |
| `Normals` | `Mesh` | `List<Vector3> Normals` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 207 |
| `Origin` | `PositionQuantizer` | `Vector3 Origin` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 474 |
| `PageIndex` | `MicroClusterPage` | `int PageIndex` | `YamaEngine/MicroCluster/MicroClusterStreaming.cs` | 133 |
| `PageIndexBuffer` | `MicroClusterVisibility` | `RHIBuffer? PageIndexBuffer` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 91 |
| `PageOffset` | `MicroClusterClusterData` | `int PageOffset` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 50 |
| `ParentCluster` | `MicroClusterCluster` | `MicroClusterCluster? ParentCluster` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 51 |
| `ParentClusterId` | `MicroClusterCluster` | `int ParentClusterId` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 48 |
| `ParentClusterIndex` | `MicroClusterClusterData` | `int ParentClusterIndex` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 44 |
| `ParentGroup` | `MicroClusterCluster` | `int ParentGroup` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 87 |
| `PopulateCullResult` | `MicroClusterVisibility` | `void PopulateCullResult(SceneCullResult result)` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 238 |
| `Position` | `ClusterVertex` | `Vector3 Position` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 176 |
| `PositionQuantizer` | `PositionQuantizer` | `PositionQuantizer(Vector3 boundsMin, Vector3 boundsMax)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 424 |
| `Positions` | `Mesh` | `List<Vector3> Positions` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 201 |
| `Quantize` | `PositionQuantizer` | `void Quantize(Vector3 position, out ushort x, out ushort y, out ushort z)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 451 |
| `Read` | `MicroClusterFileHeader` | `static MicroClusterFileHeader Read(BinaryReader reader)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 683 |
| `Read` | `MicroClusterMeshHeader` | `static MicroClusterMeshHeader Read(BinaryReader reader)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 773 |
| `ReadBits` | `BitStream` | `uint ReadBits(int bitCount)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 324 |
| `ReadUInt16BE` | `BitStream` | `ushort ReadUInt16BE()` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 370 |
| `ReadUInt32BE` | `BitStream` | `uint ReadUInt32BE()` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 380 |
| `RegisterCluster` | `MicroClusterVisibility` | `void RegisterCluster(MicroClusterCluster cluster)` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 120 |
| `RegisterClusters` | `MicroClusterVisibility` | `void RegisterClusters(IEnumerable<MicroClusterCluster> clusters)` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 136 |
| `RemoveCluster` | `MicroClusterVisibility` | `bool RemoveCluster(int clusterId)` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 143 |
| `RenderClusters` | `MicroClusterVisibility` | `void RenderClusters(RHICommandList cmd, SceneRenderView renderView)` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 256 |
| `RequestPageAsync` | `MicroClusterStreaming` | `async Task<MicroClusterPage?> RequestPageAsync(string assetId, int pageIndex)` | `YamaEngine/MicroCluster/MicroClusterStreaming.cs` | 43 |
| `ScreenErrorThreshold` | `MicroClusterVisibility` | `float ScreenErrorThreshold` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 65 |
| `ScreenHeightPixels` | `MicroClusterVisibility` | `float ScreenHeightPixels` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 68 |
| `ScreenSpaceError` | `MicroClusterCluster` | `float ScreenSpaceError` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 64 |
| `ScreenSpaceError` | `MicroClusterClusterData` | `float ScreenSpaceError` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 61 |
| `SetMaxStreamingBandwidth` | `MicroClusterStreaming` | `void SetMaxStreamingBandwidth(long bytesPerSecond)` | `YamaEngine/MicroCluster/MicroClusterStreaming.cs` | 38 |
| `ShaderNames` | `IMPOSTOR_PS_INPUT` | `static readonly string[] ShaderNames = new string[]` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 1585 |
| `SharedHLSLHeader` | `MicroClusterComputeShaders` | `const string SharedHLSLHeader = @"` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 146 |
| `SharesEdge` | `Triangle` | `bool SharesEdge(Triangle other)` | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 118 |
| `TargetTrianglesPerCluster` | `MicroClusterClusterizer` | `int TargetTrianglesPerCluster` | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 15 |
| `ToArray` | `BitStream` | `byte[] ToArray()` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 392 |
| `TotalClusterCount` | `MicroClusterVisibility` | `int TotalClusterCount` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 97 |
| `TotalClusterCount` | `MicroClusterVisibilityResult` | `int TotalClusterCount` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 112 |
| `TotalDataSize` | `MicroClusterFileHeader` | `uint TotalDataSize` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 641 |
| `TotalPageCount` | `MicroClusterVisibility` | `int TotalPageCount` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 100 |
| `Triangle` | `Triangle` | `Triangle(Vector3 v0, Vector3 v1, Vector3 v2, int index)` | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 108 |
| `TriangleCount` | `Mesh` | `int TriangleCount` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 228 |
| `TriangleCount` | `MicroClusterCluster` | `int TriangleCount` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 112 |
| `TriangleCount` | `MicroClusterClusterData` | `int TriangleCount` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 55 |
| `TriangleCount` | `MicroClusterMeshHeader` | `uint TriangleCount` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 735 |
| `Triangles` | `MicroClusterCluster` | `List<MicroCluster.Triangle> Triangles` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 90 |
| `UV` | `ClusterVertex` | `Vector2 UV` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 178 |
| `UVs` | `Mesh` | `List<Vector2> UVs` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 210 |
| `UpdateVisibility` | `MicroClusterVisibility` | `void UpdateVisibility(Matrix4x4 view, Matrix4x4 proj, ViewFrustum frustum)` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 182 |
| `V2` | `Triangle` | `Vector3 V0, V1, V2` | `YamaEngine/MicroCluster/MicroClusterClusterizer.cs` | 102 |
| `Version` | `MicroClusterFileHeader` | `uint Version` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 632 |
| `VertexCount` | `Mesh` | `int VertexCount` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 225 |
| `VertexCount` | `MicroClusterMeshHeader` | `uint VertexCount` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 732 |
| `Vertices` | `Mesh` | `List<Vector3> Vertices` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 204 |
| `Vertices` | `MicroClusterCluster` | `List<ClusterVertex> Vertices` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 33 |
| `VisibilityTextureHeight` | `MicroClusterVisibility` | `int VisibilityTextureHeight` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 28 |
| `VisibilityTextureWidth` | `MicroClusterVisibility` | `int VisibilityTextureWidth` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 27 |
| `VisibleClusterBuffer` | `MicroClusterVisibility` | `RHIBuffer? VisibleClusterBuffer` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 88 |
| `VisibleClusterCount` | `MicroClusterVisibility` | `int VisibleClusterCount` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 53 |
| `VisibleClusterCount` | `MicroClusterVisibilityResult` | `int VisibleClusterCount` | `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs` | 102 |
| `VisibleClusterIds` | `MicroClusterVisibility` | `IReadOnlyList<int> VisibleClusterIds` | `YamaEngine/MicroCluster/MicroClusterVisibility.cs` | 56 |
| `Write` | `MicroClusterFileHeader` | `void Write(BinaryWriter writer)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 698 |
| `Write` | `MicroClusterMeshHeader` | `void Write(BinaryWriter writer)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 795 |
| `WriteBits` | `BitStream` | `void WriteBits(uint value, int bitCount)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 297 |
| `WriteUInt16BE` | `BitStream` | `void WriteUInt16BE(ushort value)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 350 |
| `WriteUInt32BE` | `BitStream` | `void WriteUInt32BE(uint value)` | `YamaEngine/MicroCluster/MicroClusterDataCompression.cs` | 359 |
