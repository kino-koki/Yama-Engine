# API 参考 · MicroCluster

> 源码目录 `MicroCluster` 下 5 个 C# 文件、29 个类型声明、191 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 5 |
| 类型声明 | 29 |
| 公开/受保护成员 | 191 |
| 带 XML/行注释的类型 | 11 |
| 源码行数（含注释与空行） | 3816 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.MicroCluster` — 29 个类型

## 类型与成员

### 源文件 `YamaEngine/MicroCluster/MicroClusterClusterizer.cs`

该文件 131 行；下列 2 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.RHI`

#### `YamaEngine.MicroCluster.MicroClusterClusterizer`

- 类别：`public class`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterClusterizer.cs:13`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.MicroCluster`
- 源码注释摘要：summary> / MicroCluster聚类器 — 将网格三角形分组成簇，用于LOD层级构建。 / 基于相似三角形法线和面积的分组算法。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TargetTrianglesPerCluster` | 15 |  |
| `float NormalThreshold` | 16 |  |
| `float MaxEdgeLengthRatio` | 17 |  |
| `int MaxTrianglesPerCluster` | 20 | summary>每个聚类的最大三角形数。</summary> |
| `MicroClusterClusterizer()` | 28 |  |
| `MicroClusterClusterizer(RHIDevice device)` | 30 |  |
| `void Dispose()` | 35 |  |
| `List<MicroClusterCluster> Clusterize(Mesh mesh)` | 37 |  |

#### `YamaEngine.MicroCluster.Triangle`

- 类别：`public class`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterClusterizer.cs:100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.MicroCluster`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 V0, V1, V2` | 102 |  |
| `Vector3 Normal` | 103 |  |
| `Vector3 Center` | 104 |  |
| `float Area` | 105 |  |
| `int Index` | 106 |  |
| `Triangle(Vector3 v0, Vector3 v1, Vector3 v2, int index)` | 108 |  |
| `bool SharesEdge(Triangle other)` | 118 |  |

### 源文件 `YamaEngine/MicroCluster/MicroClusterComputeShaders.cs`

该文件 1611 行；下列 15 个类型声明。
文件级 using（3）：`System`, `System.Runtime.InteropServices`, `YamaEngine.Rendering`

#### `YamaEngine.MicroCluster.MicroClusterClusterData`

- 类别：`public struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterComputeShaders.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.MicroCluster`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 BoundsCenter` | 27 | summary> |
| `Vector3 BoundsExtent` | 32 | summary> |
| `int LODCount` | 38 | summary> |
| `int ParentClusterIndex` | 44 | summary> |
| `int PageOffset` | 50 | summary> |
| `int TriangleCount` | 55 | summary> |
| `float ScreenSpaceError` | 61 | summary> |
| `MicroClusterClusterData(` | 72 | summary> |

#### `YamaEngine.MicroCluster.MicroClusterVisibilityResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterComputeShaders.cs:97`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.MicroCluster`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int VisibleClusterCount` | 102 | summary> |
| `int MaxVisibleClusters` | 107 | summary> |
| `int TotalClusterCount` | 112 | summary> |
| `int LODSwitchCount` | 117 | summary> |
| `MicroClusterVisibilityResult(int visibleClusterCount, int maxVisibleClusters)` | 122 | summary> |

#### `YamaEngine.MicroCluster.MicroClusterComputeShaders`

- 类别：`public static class`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterComputeShaders.cs:136`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.MicroCluster`
- 源码注释摘要：summary> / MicroCluster 计算着色器集合。 / 包含所有以 HLSL 字符串常量形式定义的着色器代码，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string SharedHLSLHeader = @"` | 146 | summary> |

#### `YamaEngine.MicroCluster.ClusterData`

- 类别：`internal struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterComputeShaders.cs:166`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.MicroCluster`

#### `YamaEngine.MicroCluster.QuantizedVertex`

- 类别：`internal struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterComputeShaders.cs:182`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.MicroCluster`

#### `YamaEngine.MicroCluster.ClusterTriangle`

- 类别：`internal struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterComputeShaders.cs:192`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.MicroCluster`

#### `YamaEngine.MicroCluster.VisibleClusterEntry`

- 类别：`internal struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterComputeShaders.cs:201`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.MicroCluster`

#### `YamaEngine.MicroCluster.FrustumPlanes`

- 类别：`internal struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterComputeShaders.cs:212`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.MicroCluster`

#### `YamaEngine.MicroCluster.EdgeCollapseCandidate`

- 类别：`internal struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterComputeShaders.cs:220`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.MicroCluster`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string ClusterCullCS = @"` | 401 | summary> |
| `const string ClusterRenderVS = @"` | 598 | summary> |

#### `YamaEngine.MicroCluster.VS_INPUT`

- 类别：`internal struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterComputeShaders.cs:638`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.MicroCluster`

#### `YamaEngine.MicroCluster.VS_OUTPUT`

- 类别：`internal struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterComputeShaders.cs:647`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.MicroCluster`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string ClusterRenderPS = @"` | 763 | summary> |

#### `YamaEngine.MicroCluster.PS_INPUT`

- 类别：`internal struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterComputeShaders.cs:796`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.MicroCluster`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string EdgeCollapseCS = @"` | 957 | summary> |
| `const string ImpostorRenderVS = @"` | 1218 | summary> |

#### `YamaEngine.MicroCluster.IMPOSTOR_VS_INPUT`

- 类别：`internal struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterComputeShaders.cs:1255`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.MicroCluster`

#### `YamaEngine.MicroCluster.IMPOSTOR_VS_OUTPUT`

- 类别：`internal struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterComputeShaders.cs:1265`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.MicroCluster`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string ImpostorRenderPS = @"` | 1398 | summary> |

#### `YamaEngine.MicroCluster.IMPOSTOR_PS_INPUT`

- 类别：`internal struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterComputeShaders.cs:1430`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.MicroCluster`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string GetClusterCullCSSource()` | 1537 | summary> |
| `static string GetClusterRenderVSSource()` | 1545 | summary> |
| `static string GetClusterRenderPSSource()` | 1553 | summary> |
| `static string GetEdgeCollapseCSSource()` | 1561 | summary> |
| `static string GetImpostorRenderVSSource()` | 1569 | summary> |
| `static string GetImpostorRenderPSSource()` | 1577 | summary> |
| `static readonly string[] ShaderNames = new string[]` | 1585 | summary> |
| `static string[] GetAllShaderSources()` | 1598 | summary> |

### 源文件 `YamaEngine/MicroCluster/MicroClusterDataCompression.cs`

该文件 1514 行；下列 9 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `System.Runtime.InteropServices`, `System.Text`

#### `YamaEngine.MicroCluster.MicroClusterCluster`

- 类别：`public class`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterDataCompression.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.MicroCluster`
- 源码注释摘要：summary> / 表示一个 MicroCluster 聚类，包含一组连续的三角形及其顶点数据。 / 聚类是 MicroCluster 管线中视锥剔除和 LOD 切换的基本单位。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ClusterId` | 30 | summary>聚类唯一标识符。</summary> |
| `List<ClusterVertex> Vertices` | 33 | summary>聚类中的顶点数据列表 (Position, Normal, UV)。</summary> |
| `List<ushort> Indices` | 36 | summary>聚类中的三角形索引列表（每3个索引构成一个三角形）。</summary> |
| `Vector3 BoundsMin` | 39 | summary>聚类的本地空间包围盒最小值。</summary> |
| `Vector3 BoundsMax` | 42 | summary>聚类的本地空间包围盒最大值。</summary> |
| `int LODLevel` | 45 | summary>聚类所属的 LOD 层级（0=最高精度）。</summary> |
| `int ParentClusterId` | 48 | summary>父聚类ID（-1表示根聚类）。</summary> |
| `MicroClusterCluster? ParentCluster` | 51 | summary>父聚类（运行时由可见性/LOD 系统填充）。</summary> |
| `YamaEngine.Rendering.BoundingBox Bounds` | 54 | summary>聚类的世界/本地空间包围盒。</summary> |
| `List<int> ChildClusterIds` | 58 | summary>子聚类ID列表。</summary> |
| `int MaterialIndex` | 61 | summary>材质索引。</summary> |
| `float ScreenSpaceError` | 64 | summary>该聚类的平均屏幕空间误差。</summary> |
| `float GeometricError` | 67 | summary>几何误差（LOD 简化误差，用于层级选择）。</summary> |
| `int LodLevel` | 70 | summary>LOD 层级别名（与 <see cref="LODLevel"/> 互通，兼容上层命名）。</summary> |
| `int Id` | 77 | summary>聚类 ID 别名（与 <see cref="ClusterId"/> 互通）。</summary> |
| `int FirstTriangle` | 84 | summary>该聚类在全局三角形缓冲中的起始三角形索引。</summary> |
| `int ParentGroup` | 87 | summary>父分组标识。</summary> |
| `List<MicroCluster.Triangle> Triangles` | 90 | summary>聚类持有的三角形集合（聚类器/虚拟几何体使用）。</summary> |
| `void CalculateBounds()` | 93 | summary>根据当前三角形/顶点信息重算包围盒。</summary> |
| `void CalculateParentError()` | 107 | summary>计算父节点几何误差（占位实现）。</summary> |
| `int TriangleCount` | 112 | summary>获取三角形数量（可被上层重写赋值）。</summary> |
| `Vector3 BoundsCenter` | 121 | summary>获取/设置聚类包围盒中心。</summary> |
| `float BoundsRadius` | 134 | summary>获取/设置聚类包围盒半径 (set 时覆盖计算值)。</summary> |
| `Vector3 NormalConeAxis` | 151 | summary>法线锥轴 (归一化平均法线)。</summary> |
| `float NormalConeCos` | 160 | summary>法线锥最大半角的余弦。</summary> |

#### `YamaEngine.MicroCluster.ClusterVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterDataCompression.cs:174`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.MicroCluster`
- 源码注释摘要：summary> / 聚类内的单个顶点数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 176 |  |
| `Vector3 Normal` | 177 |  |
| `Vector2 UV` | 178 |  |
| `ClusterVertex(Vector3 position, Vector3 normal, Vector2 uv)` | 180 |  |

#### `YamaEngine.MicroCluster.Mesh`

- 类别：`public class`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterDataCompression.cs:195`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.MicroCluster`
- 源码注释摘要：summary> / 简化的网格数据结构，用于压缩/解压缩接口。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 198 | summary>网格名称。</summary> |
| `List<Vector3> Positions` | 201 | summary>顶点位置列表。</summary> |
| `List<Vector3> Vertices` | 204 | summary>顶点位置别名（兼容聚类器命名）。</summary> |
| `List<Vector3> Normals` | 207 | summary>顶点法线列表。</summary> |
| `List<Vector2> UVs` | 210 | summary>纹理坐标列表。</summary> |
| `List<int> Indices` | 213 | summary>三角形索引列表。</summary> |
| `List<int> MaterialIndices` | 216 | summary>材质索引列表（每个三角形对应一个材质）。</summary> |
| `Vector3 BoundsMin` | 219 | summary>包围盒最小值。</summary> |
| `Vector3 BoundsMax` | 222 | summary>包围盒最大值。</summary> |
| `int VertexCount` | 225 | summary>获取顶点数量。</summary> |
| `int TriangleCount` | 228 | summary>获取三角形数量。</summary> |

#### `YamaEngine.MicroCluster.BitStream`

- 类别：`public class`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterDataCompression.cs:244`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.MicroCluster`
- 源码注释摘要：summary> / 位流读写器，支持按位写入和读取数据。 / 用于 MicroCluster 聚类数据的高效压缩。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LengthBits` | 251 | summary>获取位流中的总位数。</summary> |
| `int LengthBytes` | 254 | summary>获取位流中的总字节数（向上取整）。</summary> |
| `BitStream(int initialCapacityBytes = 256)` | 259 | summary> |
| `BitStream(byte[] data)` | 269 | summary> |
| `void WriteBits(uint value, int bitCount)` | 297 | summary> |
| `uint ReadBits(int bitCount)` | 324 | summary> |
| `void WriteUInt16BE(ushort value)` | 350 | summary> |
| `void WriteUInt32BE(uint value)` | 359 | summary> |
| `ushort ReadUInt16BE()` | 370 | summary> |
| `uint ReadUInt32BE()` | 380 | summary> |
| `byte[] ToArray()` | 392 | summary> |

#### `YamaEngine.MicroCluster.PositionQuantizer`

- 类别：`public class`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterDataCompression.cs:410`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.MicroCluster`
- 源码注释摘要：summary> / 位置量化器，将 float3 位置量化到 16bit 精度。 / 基于本地原点（包围盒最小值）和量化缩放因子，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PositionQuantizer(Vector3 boundsMin, Vector3 boundsMax)` | 424 | summary> |
| `void Quantize(Vector3 position, out ushort x, out ushort y, out ushort z)` | 451 | summary> |
| `Vector3 Dequantize(ushort x, ushort y, ushort z)` | 465 | summary> |
| `Vector3 Origin` | 474 | summary>获取量化原点（包围盒最小值）。</summary> |

#### `YamaEngine.MicroCluster.NormalOctahedralEncoder`

- 类别：`public static class`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterDataCompression.cs:491`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.MicroCluster`
- 源码注释摘要：summary> / 法线八面体编码/解码器。 / 将单位法线向量（3 x float32 = 96bit）编码为

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Encode(Vector3 normal, out ushort octX, out ushort octY)` | 499 | summary> |
| `static Vector3 Decode(ushort octX, ushort octY)` | 548 | summary> |
| `static uint EncodeToUInt32(Vector3 normal)` | 600 | summary> |
| `static Vector3 DecodeFromUInt32(uint packed)` | 609 | summary> |

#### `YamaEngine.MicroCluster.MicroClusterFileHeader`

- 类别：`public struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterDataCompression.cs:626`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.MicroCluster`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Magic` | 629 | summary>文件魔数标识，固定为 "NANI" (0x494E414E)。</summary> |
| `uint Version` | 632 | summary>文件格式版本号。当前为 1。</summary> |
| `uint MeshCount` | 635 | summary>文件中包含的网格总数。</summary> |
| `uint ClusterCount` | 638 | summary>文件中包含的聚类总数。</summary> |
| `uint TotalDataSize` | 641 | summary>文件的总数据大小（不含此头部）。</summary> |
| `uint Flags` | 644 | summary>标志位（保留扩展用）。</summary> |
| `static readonly int HeaderSize = 28` | 647 | summary>文件头大小（字节），固定为 32。</summary> |
| `static readonly uint NANITE_MAGIC = 0x494E414E` | 650 | summary>文件魔数常量: "NANI" (little-endian)。</summary> |
| `static readonly uint CURRENT_VERSION = 1` | 653 | summary>当前文件格式版本。</summary> |
| `const uint FLAG_COMPRESSED_NORMALS = 0x01` | 656 | summary>标志位: 启用法线压缩。</summary> |
| `const uint FLAG_QUANTIZED_POSITIONS = 0x02` | 659 | summary>标志位: 启用位置量化。</summary> |
| `const uint FLAG_DELTA_INDICES = 0x04` | 662 | summary>标志位: 启用索引Delta编码。</summary> |
| `static MicroClusterFileHeader CreateDefault(uint meshCount, uint clusterCount, uint totalSize, uint flags = 0)` | 667 | summary> |
| `static MicroClusterFileHeader Read(BinaryReader reader)` | 683 | summary> |
| `void Write(BinaryWriter writer)` | 698 | summary> |
| `bool IsValid()` | 711 | summary> |

#### `YamaEngine.MicroCluster.MicroClusterMeshHeader`

- 类别：`public struct`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterDataCompression.cs:726`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.MicroCluster`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint NameLength` | 729 | summary>网格名称的长度（字节，UTF-8编码）。</summary> |
| `uint VertexCount` | 732 | summary>网格中的顶点数量。</summary> |
| `uint TriangleCount` | 735 | summary>网格中的三角形数量。</summary> |
| `uint ClusterCount` | 738 | summary>网格中的聚类数量。</summary> |
| `uint LODCount` | 741 | summary>网格的 LOD 层级数量。</summary> |
| `uint DataOffset` | 744 | summary>该网格的压缩数据在文件中的偏移量。</summary> |
| `uint DataSize` | 747 | summary>该网格的压缩数据大小（字节）。</summary> |
| `float BoundsMinX` | 750 | summary>网格的包围盒最小值X。</summary> |
| `float BoundsMinY` | 753 | summary>网格的包围盒最小值Y。</summary> |
| `float BoundsMinZ` | 756 | summary>网格的包围盒最小值Z。</summary> |
| `float BoundsMaxX` | 759 | summary>网格的包围盒最大值X。</summary> |
| `float BoundsMaxY` | 762 | summary>网格的包围盒最大值Y。</summary> |
| `float BoundsMaxZ` | 765 | summary>网格的包围盒最大值Z。</summary> |
| `static readonly int HeaderSize = 56` | 768 | summary>头部的固定大小（字节）。</summary> |
| `static MicroClusterMeshHeader Read(BinaryReader reader)` | 773 | summary> |
| `void Write(BinaryWriter writer)` | 795 | summary> |
| `Vector3 GetBoundsMin()` | 813 | summary>获取包围盒最小值。</summary> |
| `Vector3 GetBoundsMax()` | 816 | summary>获取包围盒最大值。</summary> |

#### `YamaEngine.MicroCluster.MicroClusterDataCompression`

- 类别：`public class`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterDataCompression.cs:828`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.MicroCluster`
- 源码注释摘要：summary> / MicroCluster 数据压缩核心类。 / 提供网格级别的压缩/解压缩、聚类级别的压缩/解压缩、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `byte[] CompressMesh(Mesh mesh)` | 854 | summary> |
| `Mesh DecompressMesh(byte[] data)` | 930 | summary> |
| `byte[] CompressCluster(MicroClusterCluster cluster)` | 1028 | summary> |
| `MicroClusterCluster DecompressCluster(byte[] data)` | 1098 | summary> |
| `float ComputeClusterBoundsDelta(MicroClusterCluster parent, MicroClusterCluster child)` | 1184 | summary> |
| `void CompressToStream(Stream stream, List<Mesh> meshes)` | 1280 | summary> |
| `List<Mesh> DecompressFromStream(Stream stream)` | 1351 | summary> |
| `static void ComputeBounds(List<Vector3> positions, out Vector3 boundsMin, out Vector3 boundsMax)` | 1433 | summary> |
| `static void ComputeClusterBounds(` | 1462 | summary> |
| `(long originalSize, long compressedSize, float compressionRatio) GetCompressionStats(Mesh mesh)` | 1496 | summary> |

### 源文件 `YamaEngine/MicroCluster/MicroClusterStreaming.cs`

该文件 138 行；下列 2 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `System.Threading.Tasks`, `YamaEngine.RHI`

#### `YamaEngine.MicroCluster.MicroClusterStreaming`

- 类别：`public class`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterStreaming.cs:13`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.MicroCluster`
- 源码注释摘要：summary> / MicroCluster流送系统 — 按需加载/卸载MicroCluster数据页。 / 管理磁盘上的.microcluster资源文件和内存缓存。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MicroClusterStreaming(string assetBasePath)` | 25 |  |
| `MicroClusterStreaming(RHIDevice device, MicroClusterClusterizer clusterizer)` | 30 |  |
| `void SetMaxStreamingBandwidth(long bytesPerSecond)` | 38 | summary>设置最大流送带宽（字节/秒）。</summary> |
| `async Task<MicroClusterPage?> RequestPageAsync(string assetId, int pageIndex)` | 43 |  |
| `void EvictAll()` | 117 |  |
| `void Dispose()` | 124 |  |

#### `YamaEngine.MicroCluster.MicroClusterPage`

- 类别：`public class`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterStreaming.cs:130`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.MicroCluster`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssetId` | 132 |  |
| `int PageIndex` | 133 |  |
| `byte[] Data` | 134 |  |
| `int CompressedSize` | 135 |  |
| `bool IsCompressed` | 136 |  |

### 源文件 `YamaEngine/MicroCluster/MicroClusterVisibility.cs`

该文件 422 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.RHI`, `YamaEngine.Rendering`

#### `YamaEngine.MicroCluster.MicroClusterVisibility`

- 类别：`public class`
- 声明位置：`YamaEngine/MicroCluster/MicroClusterVisibility.cs:16`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：34
- 命名空间：`YamaEngine.MicroCluster`
- 源码注释摘要：summary> / MicroCluster可见性系统 — GPU驱动的遮挡剔除和LOD选择。 / 使用硬件光栅化进行可见性缓冲生成。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int VisibilityTextureWidth` | 27 |  |
| `int VisibilityTextureHeight` | 28 |  |
| `int FrameIndex` | 50 | summary>当前帧索引 (BeginFrame 递增)。</summary> |
| `int VisibleClusterCount` | 53 | summary>当前帧可见聚类数。</summary> |
| `IReadOnlyList<int> VisibleClusterIds` | 56 | summary>当前帧可见聚类 ID 列表 (只读快照)。</summary> |
| `int FrustumCulledCount` | 59 | summary>本帧被视锥剔除的聚类数。</summary> |
| `double LastVisibilityMs` | 62 | summary>最近一次可见性计算的耗时 (毫秒)。</summary> |
| `float ScreenErrorThreshold` | 65 | summary>LOD 切换的屏幕误差阈值 (投影像素低于该值时回退到父聚类)。</summary> |
| `float ScreenHeightPixels` | 68 | summary>用于 LOD 投影估算的屏幕高度 (像素)。</summary> |
| `float MinLodDistance` | 71 | summary>视锥测试使用的最小距离 (防止除零)。</summary> |
| `MicroClusterVisibility(RHIDevice? device)` | 73 |  |
| `MicroClusterVisibility(RHIDevice? device, int bufferSizeBytes)` | 79 |  |
| `RHIBuffer? ClusterBuffer` | 85 | summary>聚类数据缓冲（渲染面可读取）。</summary> |
| `RHIBuffer? VisibleClusterBuffer` | 88 | summary>可见聚类缓冲。</summary> |
| `RHIBuffer? PageIndexBuffer` | 91 | summary>间接参数/页索引缓冲。</summary> |
| `bool IsRegistered` | 94 | summary>是否已注册到场景。</summary> |
| `int TotalClusterCount` | 97 | summary>聚类总数。</summary> |
| `int TotalPageCount` | 100 | summary>页总数。</summary> |
| `void RegisterCluster(MicroClusterCluster cluster)` | 120 | summary> |
| `void RegisterClusters(IEnumerable<MicroClusterCluster> clusters)` | 136 | summary>批量注册聚类。</summary> |
| `bool RemoveCluster(int clusterId)` | 143 | summary>移除指定聚类 (按 ID)。</summary> |
| `void ClearClusters()` | 155 | summary>清空全部聚类。</summary> |
| `MicroClusterCluster? GetCluster(int clusterId)` | 165 | summary>按 ID 查询聚类。</summary> |
| `bool IsClusterVisible(int clusterId)` | 169 | summary>查询某聚类在当前帧是否可见。</summary> |
| `bool IsStreamedIn(int clusterId)` | 172 | summary>查询某聚类是否已流式加载 (未标记为流式卸载)。</summary> |
| `void UpdateVisibility(Matrix4x4 view, Matrix4x4 proj, ViewFrustum frustum)` | 182 | summary> |
| `void PopulateCullResult(SceneCullResult result)` | 238 | summary> |
| `bool IsVisible(int clusterId)` | 246 | summary>查询当前帧是否可见 (供测试/调试)。</summary> |
| `void RenderClusters(RHICommandList cmd, SceneRenderView renderView)` | 256 | summary> |
| `void HandleStreamingRequest(SceneStreamingRequest request)` | 269 | summary> |
| `void BeginFrame()` | 286 | summary>场景帧开始 (重置每帧可见性状态)。由 OnSceneBeginFrame 驱动。</summary> |
| `void EndFrame()` | 295 | summary>场景帧结束 (推进缓冲/统计)。由 OnSceneEndFrame 驱动。</summary> |
| `void BuildVisibilityTexture(RHICommandList cmd, Matrix4x4 viewProj, List<MicroClusterCluster> clusters)` | 378 | summary>构建/更新可见性纹理 (硬件光栅化可见性缓冲)。</summary> |
| `void Dispose()` | 412 |  |

