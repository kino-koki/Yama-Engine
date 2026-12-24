# API 参考 · Processing

> 源码目录 `Processing` 下 3 个 C# 文件、50 个类型声明、247 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 50 |
| 公开/受保护成员 | 247 |
| 带 XML/行注释的类型 | 48 |
| 源码行数（含注释与空行） | 4605 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Processing` — 50 个类型

## 类型与成员

### 源文件 `YamaEngine/Processing/LODGeneratorSystem.cs`

该文件 1162 行；下列 10 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Processing.MeshData`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LODGeneratorSystem.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / Processing 管线使用的网格数据容器。包含顶点位置、法线、纹理坐标与索引缓冲。 / 三角形以索引三元组形式存储 (每三个 uint 构成一个三角形)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> Positions` | 45 | summary>顶点位置列表。</summary> |
| `List<Vector3> Normals` | 47 | summary>顶点法线列表。</summary> |
| `List<Vector2> TexCoords` | 49 | summary>顶点纹理坐标列表。</summary> |
| `List<uint> Indices` | 51 | summary>索引缓冲 (三角形列表，长度 = 3 * 三角形数)。</summary> |
| `int TriangleCount` | 54 | summary>三角形数量。</summary> |
| `int VertexCount` | 56 | summary>顶点数量。</summary> |

#### `YamaEngine.Processing.LODLevel`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LODGeneratorSystem.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 单个 LOD 级别定义。描述该级别在屏幕空间覆盖率阈值、 / 最大顶点数与目标几何误差。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Level` | 70 | summary>LOD 级别索引 (0 = 最高细节)。</summary> |
| `float ScreenSize` | 76 | summary> |
| `int MaxVertices` | 79 | summary>该级别允许的最大顶点数。</summary> |
| `int MaxTriangles` | 82 | summary>该级别允许的最大三角形数。</summary> |
| `float TargetError` | 85 | summary>目标几何误差 (二次误差度量单位)。</summary> |
| `float TriangleRatio` | 88 | summary>三角形比例 (相对于原始网格)。</summary> |
| `LODLevel()` | 90 |  |
| `LODLevel(int level, float screenSize, int maxTriangles, float targetError)` | 92 |  |

#### `YamaEngine.Processing.QEMatrix`

- 类别：`public struct`
- 声明位置：`YamaEngine/Processing/LODGeneratorSystem.cs:117`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Processing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float M00, M01, M02, M03` | 120 |  |
| `float M11, M12, M13` | 121 |  |
| `float M22, M23` | 122 |  |
| `float M33` | 123 |  |
| `static QEMatrix Zero` | 126 | summary>创建零矩阵。</summary> |
| `static QEMatrix operator +(QEMatrix a, QEMatrix b)` | 129 | summary>矩阵加法。</summary> |
| `void AddPlane(Vector3 normal, Vector3 point)` | 148 | summary> |
| `float Evaluate(Vector3 vertex)` | 171 | summary> |
| `Vector3 OptimalPosition()` | 190 | summary> |
| `static QEMatrix operator *(QEMatrix q, float s)` | 214 | summary>标量乘法 (用于权重缩放)。</summary> |

#### `YamaEngine.Processing.EdgeCollapse`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LODGeneratorSystem.cs:233`
- 继承/泛型尾缀：`: IComparable<EdgeCollapse>`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 边折叠操作记录。描述将边 (v0, v1) 折叠到 collapsePosition 的操作及其误差代价。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int V0` | 236 | summary>边的一个端点索引。</summary> |
| `int V1` | 239 | summary>边的另一个端点索引。</summary> |
| `Vector3 CollapsePosition` | 242 | summary>折叠后的新顶点位置。</summary> |
| `float Error` | 245 | summary>折叠代价 (二次误差值)。</summary> |
| `bool IsBoundary` | 248 | summary>是否为边界边。</summary> |
| `int CompareTo(EdgeCollapse? other)` | 250 |  |

#### `YamaEngine.Processing.QEMeshSimplifier`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LODGeneratorSystem.cs:266`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 基于二次误差度量 (QEM) 的渐进式网格简化器。 / 使用 Garland-Heckbert 算法，通过反复折叠代价最小的边来简化网格。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float BoundaryWeight` | 271 | summary>边界边保护权重 (越大越不容易折叠边界边)。默认 10.0。</summary> |
| `float TexCoordWeight` | 274 | summary>纹理坐标保留权重 (越大越保留纹理坐标连续性)。默认 1.0。</summary> |
| `float NormalWeight` | 277 | summary>法线保留权重 (越大越保留法线连续性)。默认 1.0。</summary> |
| `float MaxErrorThreshold` | 280 | summary>折叠最大误差阈值 (超过此值停止简化)。</summary> |
| `MeshData Simplify(MeshData input, int targetTriangles)` | 299 | summary> |
| `static List<(int A, int B)> BuildEdgeList(List<int[]> triangles)` | 384 | summary> |
| `QEMatrix[] ComputeVertexQuadrics()` | 404 | summary> |
| `float ComputeEdgeCollapseCost(int v0, int v1, out Vector3 collapsePos)` | 439 | summary> |

#### `YamaEngine.Processing.LODChain`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LODGeneratorSystem.cs:719`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / LOD 链: 包含一组从高到低细节的 LOD 网格。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<LODEntry> Levels` | 722 | summary>LOD 级别列表 (按细节从高到低排列)。</summary> |
| `int OriginalTriangleCount` | 725 | summary>原始网格的三角形数。</summary> |
| `float BoundingSphereRadius` | 728 | summary>原始网格的包围球半径 (用于 ScreenSize 计算)。</summary> |

#### `YamaEngine.Processing.LODEntry`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LODGeneratorSystem.cs:734`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 单个 LOD 级别条目。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Level` | 737 | summary>LOD 级别 (0 = 最高)。</summary> |
| `float ScreenSizeThreshold` | 740 | summary>屏幕空间覆盖率切换阈值。</summary> |
| `MeshData Mesh` | 743 | summary>该级别的网格数据。</summary> |
| `int TriangleCount` | 746 | summary>该级别的三角形数。</summary> |
| `float TriangleRatio` | 749 | summary>相对于原始网格的三角形比例。</summary> |

#### `YamaEngine.Processing.LODChainGenerator`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LODGeneratorSystem.cs:761`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / LOD 链生成器。从原始网格自动生成多级 LOD。 / 默认生成 5 级: 100% / 50% / 25% / 12.5% / 6.25%。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int DefaultLODCount = 5` | 764 | summary>默认 LOD 级别数。</summary> |
| `static readonly float[] DefaultTriangleRatios =` | 767 | summary>默认三角形比例序列 (每级减半)。</summary> |
| `LODChain GenerateLODChain(MeshData mesh, LODLevel[]? lodLevels = null)` | 775 | summary> |
| `void ComputeScreenSizeThresholds(LODChain chain)` | 859 | summary> |
| `static LODLevel[] BuildDefaultLODLevels(int originalTriangleCount)` | 883 | summary>构建默认 5 级 LOD 级别定义。</summary> |

#### `YamaEngine.Processing.LODSwitchController`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LODGeneratorSystem.cs:941`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 运行时 LOD 切换控制器。基于屏幕空间覆盖率选择合适的 LOD 级别。 / 特性:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float HysteresisFactor` | 946 | summary>滞后系数 (上下阈值差 = 20%)。</summary> |
| `float MaxScreenCoverage` | 949 | summary>屏幕空间覆盖率上限 (归一化 0~1)。</summary> |
| `int CrossFadeFrames` | 954 | summary>CrossFade 过渡帧数。</summary> |
| `int UpdateLOD(int meshId, LODChain lodChain, float screenCoverage)` | 984 | summary> |
| `void UpdateGroupLOD(int actorId, List<int> meshIds, LODChain lodChain,` | 1017 | summary> |
| `(int OldLevel, int NewLevel, float BlendFactor) GetCrossFadeState(int meshId)` | 1064 | summary>获取指定 Mesh 的 CrossFade 混合权重。</summary> |
| `void Reset(int meshId)` | 1075 | summary>重置指定 Mesh 的 LOD 状态。</summary> |
| `void ResetGroup(int actorId)` | 1083 | summary>重置指定 Actor 群组的 LOD 状态。</summary> |

#### `YamaEngine.Processing.CrossFadeState`

- 类别：`internal class`
- 声明位置：`YamaEngine/Processing/LODGeneratorSystem.cs:1154`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>CrossFade 过渡状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsActive` | 1156 |  |
| `int OldLevel` | 1157 |  |
| `int NewLevel` | 1158 |  |
| `float BlendFactor` | 1159 |  |
| `int RemainingFrames` | 1160 |  |

### 源文件 `YamaEngine/Processing/LightmapBaker.cs`

该文件 1757 行；下列 22 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Processing.BakingScene`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>烘焙用场景描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<BakingMesh> Meshes` | 31 | summary>场景中的网格列表。</summary> |
| `List<BakingLight> Lights` | 33 | summary>场景中的光源列表。</summary> |
| `Vector3 AmbientColor` | 35 | summary>场景全局环境光颜色 (HDR)。</summary> |
| `AABB WorldBounds` | 37 | summary>世界空间包围盒。</summary> |

#### `YamaEngine.Processing.BakingMesh`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>烘焙用网格。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> Positions` | 44 | summary>顶点位置。</summary> |
| `List<Vector3> Normals` | 46 | summary>顶点法线。</summary> |
| `List<Vector2> LightmapUVs` | 48 | summary>顶点纹理坐标 (光照图 UV 通道)。</summary> |
| `List<uint> Indices` | 50 | summary>索引缓冲。</summary> |
| `int MaterialIndex` | 52 | summary>材质索引。</summary> |
| `Matrix4x4 Transform` | 54 | summary>变换矩阵 (世界空间)。</summary> |

#### `YamaEngine.Processing.BakingLight`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:58`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>烘焙用光源。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BakingLightType Type` | 61 | summary>光源类型。</summary> |
| `Vector3 PositionOrDirection` | 63 | summary>光源位置 (点光源/聚光灯) 或方向 (平行光)。</summary> |
| `Vector3 Color` | 65 | summary>光源颜色 (HDR)。</summary> |
| `float Intensity` | 67 | summary>光源强度。</summary> |
| `float Range` | 69 | summary>衰减范围 (点光源/聚光灯)。</summary> |
| `float InnerConeAngle` | 71 | summary>聚光灯内角 (弧度)。</summary> |
| `float OuterConeAngle` | 73 | summary>聚光灯外角 (弧度)。</summary> |

#### `YamaEngine.Processing.BakingLightType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>烘焙光源类型。</summary>

#### `YamaEngine.Processing.LightmapSettings`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:96`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 光照烘焙设置。控制分辨率、光照模式、采样数与降噪参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Resolution` | 99 | summary>光照图分辨率 (每网格的像素尺寸)。</summary> |
| `LightmapMode Mode` | 102 | summary>光照模式: 直接光 + 间接光。</summary> |
| `int DirectSamples` | 105 | summary>每个 Texel 的直接光照采样数。</summary> |
| `int AOSamples` | 108 | summary>每个 Texel 的环境光遮蔽半球采样数。</summary> |
| `int IndirectBounces` | 111 | summary>间接光照反弹次数 (1 = 一次弹射)。</summary> |
| `int IndirectSamples` | 114 | summary>每个间接光照采样点的采样数。</summary> |
| `int DenoiseIterations` | 117 | summary>Jacobi 降噪迭代次数。</summary> |
| `int Padding` | 120 | summary>UV 边距 (像素)。</summary> |
| `AmbientOcclusionMode AmbientMode` | 123 | summary>环境光采样模式。</summary> |

#### `YamaEngine.Processing.LightmapMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>光照烘焙模式。</summary>

#### `YamaEngine.Processing.AmbientOcclusionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:138`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>环境光遮蔽模式。</summary>

#### `YamaEngine.Processing.LightmapUVGenerator`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:154`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 光照图 UV 生成器。负责将 3D 网格展开到 2D UV 空间。 / 使用锐角边分割 Chart，矩形装箱算法打包 UV 岛。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SharpAngleThreshold` | 157 | summary>锐角阈值 (度)，超过此角度的边视为接缝边。</summary> |
| `int Padding` | 160 | summary>UV 岛边缘预留像素边距。</summary> |
| `int TextureSize` | 163 | summary>目标纹理尺寸 (用于 Padding 计算)。</summary> |
| `List<Vector2> GenerateLightmapUVs(BakingMesh mesh)` | 168 | summary> |
| `List<UVChart> GenerateCharts(BakingMesh mesh)` | 203 | summary> |
| `void PackCharts(List<UVChart> charts, int textureSize, int padding)` | 281 | summary> |

#### `YamaEngine.Processing.UVChart`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:476`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>UV Chart: 一组被展开的相连三角面。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ChartId` | 478 |  |
| `List<int> Faces` | 479 |  |
| `List<int> Vertices` | 480 |  |
| `List<Vector2> PackedUVs` | 481 |  |
| `int PackX` | 482 |  |
| `int PackY` | 483 |  |
| `int Width` | 484 |  |
| `int Height` | 485 |  |

#### `YamaEngine.Processing.Rect`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:489`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>矩形 (像素坐标)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int X, Y, Width, Height` | 491 |  |

#### `YamaEngine.Processing.Ray`

- 类别：`public struct`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:501`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 光线 (Ray): origin + direction + 参数范围。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Origin` | 504 | summary>射线起点。</summary> |
| `Vector3 Direction` | 506 | summary>射线方向 (单位向量)。</summary> |
| `float TMin` | 508 | summary>最小参数 t。</summary> |
| `float TMax` | 510 | summary>最大参数 t。</summary> |
| `Ray(Vector3 origin, Vector3 direction, float tMin = 0.001f, float tMax = float.MaxValue)` | 512 |  |
| `Vector3 At(float t)` | 521 | summary>射线在参数 t 处的点。</summary> |

#### `YamaEngine.Processing.AABB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:527`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 轴对齐包围盒 (AABB)。使用 Slab 法进行射线求交。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Min` | 529 |  |
| `Vector3 Max` | 530 |  |
| `AABB(Vector3 min, Vector3 max)` | 532 |  |
| `static AABB Empty` | 539 | summary>空包围盒。</summary> |
| `bool Intersect(Ray ray, out float tNear, out float tFar)` | 544 | summary>Slab 法射线-AABB 求交。</summary> |
| `void Expand(Vector3 point)` | 580 | summary>扩展包围盒以包含点。</summary> |
| `void Union(AABB other)` | 587 | summary>扩展包围盒以包含另一个 AABB。</summary> |
| `float SurfaceArea()` | 594 | summary>表面积。</summary> |
| `Vector3 Center` | 601 | summary>中心点。</summary> |

#### `YamaEngine.Processing.Triangle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:607`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 三角形: 使用 Moller-Trumbore 算法进行射线-三角形求交。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 V0, V1, V2` | 609 |  |
| `Vector3 Normal` | 611 | summary>面法线 (预计算)。</summary> |
| `Triangle(Vector3 v0, Vector3 v1, Vector3 v2)` | 613 |  |
| `bool Intersect(Ray ray, out float t, out float u, out float v)` | 629 | summary> |
| `AABB GetBounds()` | 662 | summary>三角形的包围盒。</summary> |
| `float Area()` | 671 | summary>三角形面积。</summary> |

#### `YamaEngine.Processing.BVHNode`

- 类别：`public struct`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:682`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / BVH 二叉节点。叶节点存储三角形索引范围；内部节点存储子节点偏移。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AABB Bounds` | 685 | summary>节点包围盒。</summary> |
| `int LeftFirst` | 691 | summary> |
| `int Count; // > 0 = leaf count, 0 = internal` | 692 |  |
| `bool IsLeaf` | 694 |  |

#### `YamaEngine.Processing.HitResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:698`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>射线命中结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float T` | 701 | summary>命中参数 t。</summary> |
| `Vector3 Point` | 703 | summary>命中点位置。</summary> |
| `Vector3 Normal` | 705 | summary>命中点法线。</summary> |
| `float U` | 707 | summary>重心坐标 u。</summary> |
| `float V` | 709 | summary>重心坐标 v。</summary> |
| `int TriangleIndex` | 711 | summary>命中的三角形索引。</summary> |
| `bool Hit` | 713 | summary>是否命中。</summary> |
| `static HitResult Miss` | 715 |  |

#### `YamaEngine.Processing.BVHBuilder`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:721`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / BVH 构建器。使用 SAH (Surface Area Heuristic) 选择最优分割平面。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Triangle> Triangles` | 727 | summary>三角形列表 (全局)。</summary> |
| `List<BVHNode> Nodes` | 730 | summary>BVH 节点列表。</summary> |
| `void Build(List<Triangle> triangles)` | 733 | summary>构建 BVH。</summary> |
| `HitResult Trace(Ray ray)` | 758 | summary> |

#### `YamaEngine.Processing.BakedLightmap`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:991`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 烘焙后的光照图。包含颜色数据与方向性数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 994 | summary>光照图宽度 (像素)。</summary> |
| `int Height` | 996 | summary>光照图高度 (像素)。</summary> |
| `Vector3[] ColorData` | 998 | summary>颜色数据 (Width * Height, RGB)。</summary> |
| `Vector3[] DirectionalityData` | 1000 | summary>方向性数据 (Width * Height, 用于法线偏移烘焙)。</summary> |
| `Vector3 GetColor(int x, int y)` | 1003 | summary>获取指定像素的颜色。</summary> |
| `void SetColor(int x, int y, Vector3 color)` | 1006 | summary>设置指定像素的颜色。</summary> |

#### `YamaEngine.Processing.ProgressReport`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:1016`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 烘焙进度报告。用于回调通知烘焙进度。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Progress` | 1019 | summary>总进度百分比 (0.0 ~ 1.0)。</summary> |
| `string Stage` | 1021 | summary>当前阶段描述。</summary> |
| `long EstimatedRemainingMs` | 1023 | summary>预估剩余时间 (毫秒)。</summary> |
| `int ProcessedCount` | 1025 | summary>已处理的像素/Texel 数量。</summary> |
| `int TotalCount` | 1027 | summary>总像素/Texel 数量。</summary> |
| `event Action<ProgressReport>? OnProgressChanged` | 1030 | summary>进度变更事件。</summary> |
| `void Report(float progress, string stage, long remainingMs = 0, int processed = 0, int total = 0)` | 1033 | summary>报告进度。</summary> |

#### `YamaEngine.Processing.LightmapBaker`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:1053`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / CPU 光照烘焙器。对场景中每个网格的光照图进行逐 Texel 射线采样。 / 支持直接光照、间接光照 (1 次反弹)、环境光遮蔽。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Action<ProgressReport>? OnProgress` | 1061 | summary>进度回调 (可选)。</summary> |
| `BakedLightmap[] BakeScene(BakingScene scene, LightmapSettings settings)` | 1069 | summary> |
| `static void DenoiseLightmap(BakedLightmap lightmap, int iterations)` | 1298 | summary> |

#### `YamaEngine.Processing.IrradianceProbeBaker`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:1454`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 辐照度探针烘焙器。在 3D 空间中均匀放置探针网格， / 通过球谐函数 (SH) L2 (9 系数) 投影存储辐照度。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int SHL2CoeffCount = 9` | 1457 | summary>球谐 L2 系数数量 (3 阶 = 9 系数)。</summary> |
| `int GridResolution` | 1460 | summary>探针网格分辨率 (每轴探针数)。</summary> |
| `int SamplesPerProbe` | 1463 | summary>每个探针的采样方向数 (用于 SH 投影)。</summary> |
| `float ProbeSpacing` | 1466 | summary>探针之间的间距 (世界单位)。</summary> |
| `IrradianceProbeData[] BakeProbes(BakedLightmap[] bakedLightmaps, List<BakingMesh> meshes,` | 1476 | summary> |
| `Vector3[] GenerateProbeGrid(AABB bounds)` | 1565 | summary>生成 3D 探针网格。</summary> |
| `static float[] EvaluateSHBasisL2(Vector3 dir)` | 1607 | summary> |
| `static Vector3 EvaluateSHIrradiance(float[] shR, float[] shG, float[] shB, Vector3 dir)` | 1628 | summary> |
| `Vector3[] GenerateOctahedralMap(IrradianceProbeData probe, int resolution)` | 1645 | summary> |

#### `YamaEngine.Processing.IrradianceProbeData`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:1727`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 辐照度探针数据。存储位置、SH 系数与八面体卷积纹理。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 1730 | summary>探针世界空间位置。</summary> |
| `float[] SHCoefficientsR` | 1732 | summary>SH L2 系数 (R 通道, 9 个)。</summary> |
| `float[] SHCoefficientsG` | 1734 | summary>SH L2 系数 (G 通道, 9 个)。</summary> |
| `float[] SHCoefficientsB` | 1736 | summary>SH L2 系数 (B 通道, 9 个)。</summary> |
| `Vector3[]? OctahedralMap` | 1738 | summary>八面体卷积方向纹理 (运行时采样用)。</summary> |
| `bool Valid` | 1740 | summary>探针是否有效 (不在几何体内部)。</summary> |

#### `YamaEngine.Processing.Vector3AxisExtensions`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Processing/LightmapBaker.cs:1747`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Processing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float GetAxis(this Vector3 v, int axis)` | 1749 |  |

### 源文件 `YamaEngine/Processing/TextureProcessor.cs`

该文件 1686 行；下列 18 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Processing.TextureBuffer`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 纹理数据缓冲。存储像素颜色数据，支持 RGBA Float32 格式。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 31 | summary>纹理宽度。</summary> |
| `int Height` | 33 | summary>纹理高度。</summary> |
| `TexturePixelFormat Format` | 35 | summary>像素格式。</summary> |
| `float[] Data` | 37 | summary>像素数据 (Width * Height * 4 floats = RGBA)。</summary> |
| `int PixelCount` | 40 | summary>总像素数。</summary> |
| `Vector4 GetPixel(int x, int y)` | 43 | summary>获取像素颜色 (RGBA)。</summary> |
| `void SetPixel(int x, int y, Vector4 color)` | 50 | summary>设置像素颜色。</summary> |
| `Vector4 SampleBilinear(float u, float v)` | 60 | summary>双线性采样。</summary> |
| `static TextureBuffer Create(int width, int height)` | 84 | summary>创建指定尺寸的空纹理缓冲。</summary> |
| `static TextureBuffer FromGrayscale(int width, int height, float[] gray)` | 95 | summary>从灰度数组创建 (单通道)。</summary> |

#### `YamaEngine.Processing.TexturePixelFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>纹理像素格式。</summary>

#### `YamaEngine.Processing.MipmapGenerator`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:132`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / Mip 链生成器。提供 Box 滤波、Kaiser 窗 Sinc 滤波、 / 三线性采样与非 2 的幂纹理 Pad。

#### `YamaEngine.Processing.FilterMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:135`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>滤波模式。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextureBuffer[] GenerateMipChain(TextureBuffer source, FilterMode filter = FilterMode.Box)` | 153 | summary> |
| `static TextureBuffer BoxFilter(TextureBuffer source, int targetWidth, int targetHeight)` | 196 | summary> |
| `static TextureBuffer BoxFilterNearest(TextureBuffer source, int targetWidth, int targetHeight)` | 232 | summary> |
| `static TextureBuffer KaiserFilter(TextureBuffer source, int targetWidth, int targetHeight)` | 255 | summary> |
| `static TextureBuffer NPOTResize(TextureBuffer source)` | 324 | summary> |

#### `YamaEngine.Processing.NormalMapGenerator`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:393`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 法线贴图生成器。从高度图或彩色纹理生成法线贴图。 / 支持 Sobel 算子与 Du/Dv 差分法。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Strength` | 396 | summary>法线强度 (高度缩放因子)。</summary> |
| `NormalMapChannelMapping ChannelMapping` | 399 | summary>法线通道映射 (DX: X+→R, Y+→G, Z+→B)。</summary> |
| `TextureBuffer FromHeightMap(TextureBuffer heightMap)` | 405 | summary> |
| `TextureBuffer FromTexture(TextureBuffer colorTexture)` | 452 | summary> |
| `Vector4 RemapNormalToColor(Vector3 normal)` | 489 | summary> |

#### `YamaEngine.Processing.NormalMapChannelMapping`

- 类别：`public enum`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:528`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>法线贴图通道映射约定。</summary>

#### `YamaEngine.Processing.BlockCompressionFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:541`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>块压缩格式。</summary>

#### `YamaEngine.Processing.QualityPreset`

- 类别：`public enum`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:558`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>压缩质量预设。</summary>

#### `YamaEngine.Processing.TextureCompressor`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:572`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 纹理块压缩编码器。支持 BC1/BC3/BC5/BC7 格式。 / ASTC 为占位接口 (需要集成 ARM ASTC 编码器)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `QualityPreset Quality` | 575 | summary>压缩质量预设。</summary> |
| `byte[] Compress(TextureBuffer source, BlockCompressionFormat format)` | 580 | summary> |
| `static byte[] CompressBC1(TextureBuffer source)` | 618 | summary> |
| `static byte[] CompressBC3(TextureBuffer source)` | 718 | summary> |
| `static byte[] CompressBC5(TextureBuffer source)` | 790 | summary> |
| `static byte[] CompressBC7(TextureBuffer source)` | 832 | summary> |
| `static byte[] CompressASTC(TextureBuffer source, int blockSize = 4, int blockSizeY = 4)` | 857 | summary>ASTC 占位方法。需要集成 ARM astcenc 库。</summary> |

#### `YamaEngine.Processing.TextureAtlasPacker`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:1069`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / 纹理图集打包器。将多张小纹理合并到一张大纹理 (图集) 中。 / 支持自动裁剪透明边距、UV 重映射数据生成。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxAtlasSize` | 1072 | summary>最大图集页尺寸。</summary> |
| `int Padding` | 1075 | summary>页间边距 (像素)。</summary> |
| `bool TrimTransparent` | 1078 | summary>启用/禁用透明边距裁剪。</summary> |
| `PackingAlgorithm Algorithm` | 1081 | summary>装箱算法。</summary> |
| `AtlasPage[] GenerateAtlas(TextureInput[] inputs)` | 1088 | summary> |

#### `YamaEngine.Processing.TextureInput`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:1375`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>纹理输入 (待打包)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1378 | summary>纹理名称 (用作标识)。</summary> |
| `TextureBuffer? Texture` | 1380 | summary>纹理数据。</summary> |
| `int Width` | 1382 | summary>纹理宽度。</summary> |
| `int Height` | 1384 | summary>纹理高度。</summary> |
| `int OriginalWidth` | 1386 | summary>原始宽度 (裁剪前)。</summary> |
| `int OriginalHeight` | 1388 | summary>原始高度 (裁剪前)。</summary> |
| `int TrimmedOffsetX` | 1390 | summary>裁剪偏移 X。</summary> |
| `int TrimmedOffsetY` | 1392 | summary>裁剪偏移 Y。</summary> |

#### `YamaEngine.Processing.AtlasPage`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:1396`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>图集页。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 1399 | summary>页宽度。</summary> |
| `int Height` | 1401 | summary>页高度。</summary> |
| `int UsedWidth` | 1403 | summary>实际使用宽度。</summary> |
| `int UsedHeight` | 1405 | summary>实际使用高度。</summary> |
| `TextureBuffer? TextureData` | 1407 | summary>该页的纹理数据。</summary> |
| `List<AtlasRegion> Regions` | 1409 | summary>该页的区域列表。</summary> |

#### `YamaEngine.Processing.AtlasRegion`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:1413`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>图集区域。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string InputName` | 1416 | summary>源纹理名称。</summary> |
| `int X` | 1418 | summary>在图集中的 X 位置 (含 Padding)。</summary> |
| `int Y` | 1420 | summary>在图集中的 Y 位置 (含 Padding)。</summary> |
| `int Width` | 1422 | summary>区域宽度 (含 Padding)。</summary> |
| `int Height` | 1424 | summary>区域高度 (含 Padding)。</summary> |
| `int SourceWidth` | 1426 | summary>源纹理实际宽度。</summary> |
| `int SourceHeight` | 1428 | summary>源纹理实际高度。</summary> |
| `int TrimmedX` | 1430 | summary>裁剪偏移 X。</summary> |
| `int TrimmedY` | 1432 | summary>裁剪偏移 Y。</summary> |
| `UVRemap? UVRemap` | 1434 | summary>UV 重映射数据。</summary> |

#### `YamaEngine.Processing.UVRemap`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:1438`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>UV 重映射数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float ScaleU` | 1441 | summary>UV 缩放 U。</summary> |
| `float ScaleV` | 1443 | summary>UV 缩放 V。</summary> |
| `float OffsetU` | 1445 | summary>UV 偏移 U。</summary> |
| `float OffsetV` | 1447 | summary>UV 偏移 V。</summary> |
| `float TrimOffsetU` | 1449 | summary>裁剪偏移 U。</summary> |
| `float TrimOffsetV` | 1451 | summary>裁剪偏移 V。</summary> |
| `Vector2 Remap(Vector2 originalUV)` | 1454 | summary>重映射 UV 坐标。</summary> |

#### `YamaEngine.Processing.AtlasRect`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:1464`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>内部矩形结构。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int X, Y, Width, Height` | 1466 |  |

#### `YamaEngine.Processing.PackingAlgorithm`

- 类别：`public enum`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:1470`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>装箱算法枚举。</summary>

#### `YamaEngine.Processing.HDRProcessor`

- 类别：`public class`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:1485`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary> / HDR 处理器。提供色调映射算法、色彩空间转换与曝光调整。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ToneMappingAlgorithm ToneMapping` | 1488 | summary>色调映射算法。</summary> |
| `float Exposure` | 1491 | summary>曝光值 (EV)。</summary> |
| `TextureBuffer ToneMap(TextureBuffer source, ToneMappingAlgorithm? algorithm = null)` | 1496 | summary> |
| `static Vector3 LinearToSRGB(Vector3 linear)` | 1542 | summary> |
| `static Vector3 SRGBToLinear(Vector3 srgb)` | 1554 | summary> |
| `static Vector4 ApplyExposure(Vector4 color, float exposureEV)` | 1566 | summary> |
| `static Vector3 ACES(Vector3 x)` | 1581 | summary> |
| `static Vector3 Reinhard(Vector3 x)` | 1597 | summary> |
| `static Vector3 Uncharted2Filmic(Vector3 x)` | 1610 | summary> |

#### `YamaEngine.Processing.ToneMappingAlgorithm`

- 类别：`public enum`
- 声明位置：`YamaEngine/Processing/TextureProcessor.cs:1677`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Processing`
- 源码注释摘要：summary>色调映射算法。</summary>

