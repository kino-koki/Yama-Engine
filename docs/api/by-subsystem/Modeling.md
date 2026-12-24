# API 参考 · Modeling

> 源码目录 `Modeling` 下 10 个 C# 文件、89 个类型声明、466 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 10 |
| 类型声明 | 89 |
| 公开/受保护成员 | 466 |
| 带 XML/行注释的类型 | 70 |
| 源码行数（含注释与空行） | 9783 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Modeling` — 89 个类型

## 类型与成员

### 源文件 `YamaEngine/Modeling/BooleanOperations.cs`

该文件 1507 行；下列 15 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.Modeling.MeshBooleanOp`

- 类别：`public enum`
- 声明位置：`YamaEngine/Modeling/BooleanOperations.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 布尔运算类型 —— 与 MeshBooleanSystem.cs 中的 BooleanOperation 区别命名。 / 描述两个网格 (A 与 B) 之间的实体布尔组合方式。

#### `YamaEngine.Modeling.TriClassification`

- 类别：`public enum`
- 声明位置：`YamaEngine/Modeling/BooleanOperations.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 三角形分类结果 —— 子三角形相对于另一个网格的位置关系。 / /summary>

#### `YamaEngine.Modeling.BoolVert`

- 类别：`public struct`
- 声明位置：`YamaEngine/Modeling/BooleanOperations.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 布尔运算工作顶点 —— 在切分过程中携带位置 / 法线 / UV, / 切分产生的新顶点通过线性插值继承原始属性。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 78 |  |
| `Vector3 Normal` | 79 |  |
| `Vector2 UV` | 80 |  |
| `BoolVert(Vector3 pos, Vector3 normal, Vector2 uv)` | 82 |  |
| `static BoolVert Lerp(BoolVert a, BoolVert b, float t)` | 90 | summary>在两个顶点之间线性插值 (用于切分时生成交点顶点)。</summary> |

#### `YamaEngine.Modeling.BoolTri`

- 类别：`public struct`
- 声明位置：`YamaEngine/Modeling/BooleanOperations.cs:109`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 布尔运算工作三角形 —— 三个 BoolVert, 携带完整属性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BoolVert A, B, C` | 111 |  |
| `Vector3 Centroid` | 114 | summary>三角形质心位置 (用于点在网格内分类)。</summary> |
| `Vector3 FaceNormal` | 117 | summary>三角形面法线 (按叉积计算并归一化)。</summary> |
| `BoolTri(BoolVert a, BoolVert b, BoolVert c)` | 127 |  |

#### `YamaEngine.Modeling.BoolTriData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Modeling/BooleanOperations.cs:136`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 三角形预计算数据 —— 用于 BVH 构建和查询, 缓存平面方程和 AABB。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SourceIndex` | 139 | summary>三角形在原始列表中的索引。</summary> |
| `Vector3 V0, V1, V2` | 142 | summary>三个顶点位置。</summary> |
| `Vector4 Plane` | 145 | summary>平面方程 ax+by+cz+d=0, (a,b,c) 为单位法线。</summary> |
| `Vector3 Min, Max` | 148 | summary>AABB 最小/最大角。</summary> |
| `Vector3 Centroid` | 151 | summary>质心。</summary> |
| `static BoolTriData Create(int sourceIndex, Vector3 v0, Vector3 v1, Vector3 v2)` | 154 | summary>从三个顶点构建预计算数据。</summary> |

#### `YamaEngine.Modeling.BoolMathUtil`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/BooleanOperations.cs:181`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 布尔运算所需的底层几何数学工具集合。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float Epsilon = 1e-6f` | 184 | summary>全局几何 epsilon。</summary> |
| `static Vector4 PlaneFromTriangle(Vector3 a, Vector3 b, Vector3 c)` | 191 | summary> |
| `static float SignedDistanceToPlane(Vector3 p, Vector4 plane)` | 201 | summary>点到平面的有符号距离。</summary> |
| `static bool RayTriangleIntersect(Vector3 origin, Vector3 dir,` | 211 | summary> |
| `static bool SegmentTriangleIntersect(Vector3 segStart, Vector3 segEnd,` | 236 | summary> |
| `static void TriangleAABB(Vector3 a, Vector3 b, Vector3 c, out Vector3 min, out Vector3 max)` | 252 | summary>计算三角形的 AABB。</summary> |
| `static bool AABBOverlap(Vector3 minA, Vector3 maxA, Vector3 minB, Vector3 maxB, float eps = 0f)` | 259 | summary>两个 AABB 是否重叠。</summary> |
| `static bool RayAABBIntersect(Vector3 origin, Vector3 invDir,` | 270 | summary> |
| `static float GetComponent(Vector3 v, int i)` | 299 | summary>取 Vector3 第 i 个分量 (i=0,1,2)。</summary> |
| `static Vector3 ProjectToPlane(Vector3 p, Vector4 plane)` | 305 | summary>将点投影到平面上。</summary> |
| `static void DedupPoints(List<Vector3> pts, float eps)` | 313 | summary>对点列表按距离去重。</summary> |

#### `YamaEngine.Modeling.BoolTriIntersection`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/BooleanOperations.cs:344`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 三角形-三角形相交检测 —— 基于 Möller-Trumbore 的边-三角形测试变体。 / 将每个三角形的 3 条边作为线段, 与另一个三角形做精确相交检测,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool Intersect(Vector3 a0, Vector3 a1, Vector3 a2,` | 349 | summary> |
| `static bool FindIntersection(Vector3 a0, Vector3 a1, Vector3 a2,` | 363 | summary> |

#### `YamaEngine.Modeling.BoolBVHNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/BooleanOperations.cs:448`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / BVH 节点 —— 包含 AABB 包围盒, 叶子节点持有三角形索引, 内部节点持有左右子节点。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Min = new(float.MaxValue)` | 451 | summary>AABB 最小角。</summary> |
| `Vector3 Max = new(float.MinValue)` | 454 | summary>AABB 最大角。</summary> |
| `int TriangleIndex = -1` | 457 | summary>叶子节点的三角形索引 (-1 表示内部节点)。</summary> |
| `BoolBVHNode? Left` | 460 | summary>左子节点。</summary> |
| `BoolBVHNode? Right` | 463 | summary>右子节点。</summary> |
| `bool IsLeaf` | 466 | summary>是否为叶子节点。</summary> |

#### `YamaEngine.Modeling.BoolBVH`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/BooleanOperations.cs:474`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 层次包围盒 (BVH) —— 加速三角形空间查询。 / 构建: 自顶向下递归, 每次选择最长轴, 按质心中位数分割。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<BoolTriData> Triangles` | 480 | summary>BVH 中的三角形数据列表 (只读访问)。</summary> |
| `BoolBVHNode? Root` | 483 | summary>根节点。</summary> |
| `BoolBVH(List<BoolTriData> triangles)` | 488 | summary> |
| `List<int> QueryOverlap(Vector3 queryMin, Vector3 queryMax)` | 552 | summary> |
| `List<(int TriIndex, float T)> RayCast(Vector3 origin, Vector3 dir)` | 579 | summary> |
| `(Vector3 Min, Vector3 Max) GetBounds()` | 624 | summary>获取整个 BVH 的包围盒。</summary> |

#### `YamaEngine.Modeling.BoolTriSplitter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/BooleanOperations.cs:644`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 三角形切分器 —— 沿平面集合递归切分三角形, 使每个子三角形不再跨越任何平面。 / 算法: 对每个平面, 用 Sutherland-Hodgman 将多边形分为正侧和负侧两部分,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<BoolTri> SplitTriangle(BoolTri tri, List<Vector4> planes, float eps)` | 650 | summary> |

#### `YamaEngine.Modeling.BoolRaycaster`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/BooleanOperations.cs:773`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / BVH 加速的射线点内/外测试 —— 用于布尔运算中的三角形分类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool IsInside(Vector3 point, BoolBVH bvh)` | 792 | summary> |
| `static TriClassification[] ClassifyTriangles(List<BoolTri> triangles, BoolBVH otherBVH)` | 826 | summary> |

#### `YamaEngine.Modeling.BooleanConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/BooleanOperations.cs:846`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 布尔运算配置 —— 控制 epsilon / 顶点焊接 / 法线重算等后处理选项。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Epsilon = 1e-6f` | 849 | summary>几何 epsilon, 用于判定点是否在平面上 / 距离是否为零。</summary> |
| `float WeldThreshold = 1e-4f` | 852 | summary>顶点合并阈值 (距离小于该值的顶点视为同一顶点)。</summary> |
| `bool RecalculateNormals = true` | 855 | summary>运算后是否重新计算顶点法线。</summary> |
| `bool MergeVertices = true` | 858 | summary>运算后是否合并重复顶点 (焊接)。</summary> |
| `int MaxBVHDepth = 64` | 861 | summary>BVH 最大递归深度 (防止栈溢出)。</summary> |
| `static BooleanConfig Default` | 864 | summary>默认配置。</summary> |

#### `YamaEngine.Modeling.BooleanResult`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/BooleanOperations.cs:874`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 布尔运算结果 —— 包含输出网格和运算过程的统计信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EditableMesh Mesh = new()` | 877 | summary>输出网格。</summary> |
| `int OriginalTrianglesA` | 880 | summary>网格 A 的原始三角形数。</summary> |
| `int OriginalTrianglesB` | 883 | summary>网格 B 的原始三角形数。</summary> |
| `int SplitTrianglesA` | 886 | summary>网格 A 切分后的三角形数。</summary> |
| `int SplitTrianglesB` | 889 | summary>网格 B 切分后的三角形数。</summary> |
| `int IntersectionPairs` | 892 | summary>相交三角形对数。</summary> |
| `int ResultTriangles` | 895 | summary>结果三角形数。</summary> |
| `int ResultVertices` | 898 | summary>结果顶点数。</summary> |
| `bool Success = true` | 901 | summary>运算是否成功。</summary> |
| `List<string> Warnings = new()` | 904 | summary>警告信息列表。</summary> |
| `MeshBooleanOp Operation` | 907 | summary>运算类型。</summary> |

#### `YamaEngine.Modeling.BooleanProcessor`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/BooleanOperations.cs:929`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 布尔运算主处理器 —— 对两个封闭三角网格执行 Union / Intersect / Subtract 运算。 / 使用 BVH 加速相交检测和点在网格内测试, 显著提升大规模网格的运算性能。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BooleanProcessor() : this(BooleanConfig.Default)` | 935 | summary>使用默认配置创建处理器。</summary> |
| `BooleanProcessor(BooleanConfig config)` | 938 | summary>使用自定义配置创建处理器。</summary> |
| `BooleanResult Execute(EditableMesh meshA, EditableMesh meshB, MeshBooleanOp op)` | 949 | summary>使用默认配置执行布尔运算。</summary> |
| `BooleanResult Execute(EditableMesh meshA, EditableMesh meshB,` | 957 | summary> |

#### `YamaEngine.Modeling.BoolMeshConverter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/BooleanOperations.cs:1447`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / EditableMesh 与布尔运算工作类型之间的转换工具。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<BoolTri> ToBoolTris(EditableMesh mesh)` | 1450 | summary>将 EditableMesh 转换为工作三角形列表。</summary> |
| `static EditableMesh ToEditableMesh(List<BoolTri> tris, string name = "BoolMesh")` | 1475 | summary>将工作三角形列表转换回 EditableMesh (每个三角形独立 3 顶点, 不合并)。</summary> |
| `static BoolBVH BuildBVHFromTris(List<BoolTri> tris)` | 1496 | summary>从工作三角形列表构建 BVH。</summary> |

### 源文件 `YamaEngine/Modeling/EditableMesh.cs`

该文件 560 行；下列 6 个类型声明。
文件级 using（3）：`System.Numerics`, `System.Text.Json`, `YamaEngine.Assets`

#### `YamaEngine.Modeling.EditableMesh`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Modeling/EditableMesh.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：35
- 命名空间：`YamaEngine.Modeling`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 9 |  |
| `string Guid` | 10 |  |
| `string Name` | 11 |  |
| `List<Vector3> Vertices` | 12 |  |
| `List<Vector3> Normals` | 13 |  |
| `List<Vector2> UV0` | 14 |  |
| `List<Vector4> Colors` | 15 |  |
| `List<MeshFace> Faces` | 16 |  |
| `List<MeshBoneWeight> BoneWeights` | 17 |  |
| `HashSet<int> SelectedVertices` | 20 | summary>选中的顶点索引集合。</summary> |
| `HashSet<int> SelectedFaces` | 22 | summary>选中的面索引集合。</summary> |
| `HashSet<int> SelectedEdges` | 24 | summary>选中的边索引集合 (基于 BuildEdges 计算的边列表)。</summary> |
| `static EditableMesh CreateCube(string name = "EditableCube", float size = 1f)` | 33 |  |
| `void RecalculateNormals()` | 63 |  |
| `List<string> Validate()` | 85 |  |
| `void Write(string path)` | 98 |  |
| `static EditableMesh Read(string path)` | 117 |  |
| `void SelectVertex(int index, bool additive = false)` | 140 | summary>选中单个顶点。</summary> |
| `void SelectFace(int index, bool additive = false)` | 148 | summary>选中单个面。</summary> |
| `void SelectVerticesInBox(Vector3 min, Vector3 max, bool additive = false)` | 156 | summary>框选顶点 (在给定的世界空间 AABB 内)。</summary> |
| `void DeselectVertex(int index)` | 170 | summary>取消选中某个顶点。</summary> |
| `void DeselectFace(int index)` | 173 | summary>取消选中某个面。</summary> |
| `void ClearSelection()` | 176 | summary>清空所有选择。</summary> |
| `void SelectAllVertices()` | 184 | summary>全选顶点。</summary> |
| `void InvertVertexSelection()` | 191 | summary>反选顶点。</summary> |
| `(Vector3 Min, Vector3 Max) GetSelectionBounds()` | 201 | summary>获取选中顶点的包围盒。</summary> |
| `void TranslateSelection(Vector3 translation)` | 220 | summary>平移选中顶点。</summary> |
| `void ScaleSelection(Vector3 scaleFactors, Vector3? pivot = null)` | 228 | summary>绕中心点缩放选中顶点。</summary> |
| `void RotateSelection(Quaternion rotation, Vector3? pivot = null)` | 238 | summary>绕轴旋转选中顶点。</summary> |
| `void TransformAll(Vector3 translation, Quaternion rotation, Vector3 scale)` | 248 | summary>变换全部顶点 (平移 + 旋转 + 缩放)。</summary> |
| `List<MeshEdge> BuildEdges()` | 267 | summary>构建边列表 (去重, 每条无向边只出现一次)。</summary> |
| `List<HashSet<int>> BuildVertexAdjacency()` | 290 | summary>构建顶点邻接表 (每个顶点连接的顶点集合)。</summary> |
| `HalfEdgeStructure BuildHalfEdgeStructure()` | 305 | summary>构建半边数据结构, 用于高效拓扑查询。</summary> |
| `List<MeshEdge> FindBoundaryEdges()` | 311 | summary>查找边界边 (只被一个面引用的边)。</summary> |
| `int MergeDuplicateVertices(float threshold = 0.0001f)` | 338 | summary>合并重复顶点 (距离小于 threshold 的顶点合并为一个)。</summary> |

#### `YamaEngine.Modeling.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Modeling/EditableMesh.cs:402`
- 继承/泛型尾缀：`MeshFace(int A, int B, int C)`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Modeling`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsValidFor(int vertexCount)` | 404 |  |
| `IReadOnlyList<int> Indices` | 410 | summary>按顶点索引数组形式返回三个索引（兼容高层调用方）。</summary> |

#### `YamaEngine.Modeling.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Modeling/EditableMesh.cs:413`
- 继承/泛型尾缀：`MeshBoneWeight(int Bone0, int Bone1, int Bone2, int Bone3, float Weight0, float Weight1, float Weight2, float Weight3)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`

#### `YamaEngine.Modeling.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Modeling/EditableMesh.cs:416`
- 继承/泛型尾缀：`MeshEdge(int A, int B)`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary>无向边 (两个顶点索引)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Contains(int vertex)` | 419 | summary>判断顶点是否属于此边。</summary> |
| `int Other(int vertex)` | 421 | summary>获取边的另一端顶点。</summary> |
| `float Length(IReadOnlyList<Vector3> vertices)` | 423 | summary>边长度。</summary> |

#### `YamaEngine.Modeling.HalfEdgeStructure`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Modeling/EditableMesh.cs:432`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 半边数据结构: 为网格构建高效的拓扑查询。 / 每条有向半边记录起始顶点、所属面、配对半边和下一条半边。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<HalfEdge> HalfEdges` | 435 | summary>所有半边。</summary> |
| `Dictionary<int, int> VertexToHalfEdge` | 437 | summary>顶点到出发半边的映射。</summary> |
| `Dictionary<int, int> FaceToHalfEdge` | 439 | summary>面到第一条半边的映射。</summary> |
| `Dictionary<(int, int), (int, int)> EdgeToHalfEdges` | 441 | summary>边 (无向) 到半边对的映射。</summary> |
| `static HalfEdgeStructure BuildFromMesh(EditableMesh mesh)` | 446 | summary>从 EditableMesh 构建半边结构。</summary> |
| `List<int> GetVertexNeighbors(int vertex)` | 506 | summary>获取顶点的所有邻接顶点。</summary> |
| `List<int> GetFaceHalfEdges(int faceIndex)` | 527 | summary>获取面周围的所有半边 (按顺序)。</summary> |
| `bool IsBoundaryEdge(int halfEdgeIndex)` | 541 | summary>判断边是否为边界边 (没有 twin)。</summary> |

#### `YamaEngine.Modeling.HalfEdge`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/EditableMesh.cs:549`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary>半边: 有向边, 从 Vertex 指向下一个顶点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Vertex` | 552 | summary>起始顶点索引。</summary> |
| `int Face` | 554 | summary>所属面索引。</summary> |
| `int Twin = -1` | 556 | summary>配对半边 (反方向) 索引, -1 表示边界。</summary> |
| `int Next = -1` | 558 | summary>同面内下一条半边索引。</summary> |

### 源文件 `YamaEngine/Modeling/MeshBooleanSystem.cs`

该文件 1358 行；下列 16 个类型声明。
文件级 using（2）：`System.Numerics`, `YamaEngine.Assets`

#### `YamaEngine.Modeling.BooleanOperation`

- 类别：`public enum`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 布尔运算类型 —— 对齐 UE5 Modeling Mode Boolean Operations 的运算模式。 / 描述两个网格 (A 与 B) 之间的实体布尔组合方式。

#### `YamaEngine.Modeling.MeshBooleanSettings`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 布尔运算设置 —— 控制运算后处理流程。 / 对应 UE5 Modeling Boolean 工具面板中的 "Recalculate Normals" / "Weld Vertices" 等选项。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool bRecalculateNormals = true` | 72 | summary>运算后是否重新计算顶点法线 (按面法线加权平滑)。</summary> |
| `bool bMergeVertices = true` | 75 | summary>运算后是否合并重复顶点 (焊接)。</summary> |
| `bool bFlipBackfaces = false` | 78 | summary>是否翻转背面 (将绕序与法线一致的三角形统一朝外)。</summary> |
| `float WeldThreshold = 0.0001f` | 81 | summary>顶点合并阈值 (距离小于该值的顶点视为同一顶点)。</summary> |
| `float GeometryEpsilon = 1e-6f` | 84 | summary>几何 epsilon, 用于判定点是否在平面上 / 距离是否为零。</summary> |
| `static MeshBooleanSettings Default` | 87 | summary>默认设置。</summary> |

#### `YamaEngine.Modeling.Ray`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:95`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary>射线 (起点 + 单位方向)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Vector3 Origin` | 97 |  |
| `readonly Vector3 Direction` | 98 |  |
| `Ray(Vector3 origin, Vector3 direction)` | 100 |  |

#### `YamaEngine.Modeling.Triangle`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:109`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary>三角形 (三个顶点位置)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Vector3 A` | 111 |  |
| `readonly Vector3 B` | 112 |  |
| `readonly Vector3 C` | 113 |  |
| `Triangle(Vector3 a, Vector3 b, Vector3 c)` | 115 |  |

#### `YamaEngine.Modeling.BooleanMath`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:129`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 布尔运算所需的底层几何数学工具集合。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float Epsilon = 1e-6f` | 132 | summary>全局几何 epsilon。</summary> |
| `static Vector4 PlaneFromTriangle(Vector3 a, Vector3 b, Vector3 c)` | 139 | summary> |
| `static float SignedDistanceToPlane(Vector3 p, Vector4 plane)` | 154 | summary> |
| `static bool RayTriangleIntersect(Vector3 rayOrigin, Vector3 rayDir,` | 164 | summary> |
| `static Vector3 ClosestPointOnTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c)` | 191 | summary> |
| `static void TriangleAABB(Vector3 a, Vector3 b, Vector3 c, out Vector3 min, out Vector3 max)` | 239 | summary>计算三角形的轴对齐包围盒 (AABB)。</summary> |
| `static bool AABBOverlap(Vector3 minA, Vector3 maxA, Vector3 minB, Vector3 maxB, float eps = 0f)` | 246 | summary>两个 AABB 是否重叠 (可附加容差 eps 用于相交判定)。</summary> |
| `static float Component(Vector3 v, int i)` | 254 | summary>取 Vector3 的第 i 个分量 (i=0,1,2 对应 X,Y,Z)。</summary> |
| `static Vector3 ProjectToPlane(Vector3 p, Vector4 plane)` | 260 | summary>沿平面法线方向把点投影到平面上 (用于把交点贴合到平面, 减小浮点误差)。</summary> |

#### `YamaEngine.Modeling.IntersectionResult`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:276`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 三角形-三角形相交检测结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly bool Intersects` | 279 | summary>两个三角形是否相交。</summary> |
| `readonly Vector3 Point1` | 281 | summary>交线段端点 1 (仅当 IsSegment 为真时有意义)。</summary> |
| `readonly Vector3 Point2` | 283 | summary>交线段端点 2 (仅当 IsSegment 为真时有意义)。</summary> |
| `readonly bool IsSegment` | 285 | summary>是否为有效线段 (共面重叠 / 顶点接触时为 false)。</summary> |
| `IntersectionResult(bool intersects, Vector3 p1, Vector3 p2, bool isSegment)` | 287 |  |

#### `YamaEngine.Modeling.TriangleTriangleIntersection`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:306`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 三角形-三角形相交检测 —— Möller 1997 算法。 / 算法流程:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool Intersect(Vector3 a0, Vector3 a1, Vector3 a2,` | 311 | summary> |
| `static IntersectionResult ComputeIntersection(Vector3 a0, Vector3 a1, Vector3 a2,` | 322 | summary> |

#### `YamaEngine.Modeling.TriangleClipper`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:545`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 三角形裁剪器 —— 用平面裁剪三角形, 风格参照 Sutherland-Hodgman 多边形裁剪算法。 / 裁剪保留平面正侧 (SignedDistance &gt;= 0) 的部分, 可生成 0/1/2 个三角形的多边形。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<Vector3> ClipTriangleAgainstPlane(Vector3 v0, Vector3 v1, Vector3 v2, Vector4 plane)` | 551 | summary> |
| `static List<Vector3> ClipPolygonAgainstPlane(List<Vector3> polygon, Vector4 plane)` | 560 | summary> |

#### `YamaEngine.Modeling.PointInMeshTest`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:605`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 点在网格内测试 —— 射线法 (Ray Casting)。 / 从测试点出发沿某方向发射射线, 统计与网格三角形相交次数, 奇数次=在内部, 偶数次=在外部。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool Contains(EditableMesh mesh, Vector3 point)` | 608 | summary>测试点 point 是否在网格 mesh 内部。</summary> |
| `static (bool hit, float t) RayTriangleIntersect(Ray ray, Triangle tri)` | 653 | summary> |

#### `YamaEngine.Modeling.BoolVertex`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:669`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 布尔运算内部工作顶点 —— 在三角形切分过程中携带位置 / 法线 / UV, / 以便切分产生的新顶点能通过线性插值继承原始属性。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 671 |  |
| `Vector3 Normal` | 672 |  |
| `Vector2 UV` | 673 |  |
| `static BoolVertex Interpolate(BoolVertex a, BoolVertex b, float t)` | 675 |  |

#### `YamaEngine.Modeling.BoolTriangle`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:690`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary>内部工作三角形 (三个 BoolVertex)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BoolVertex A, B, C` | 692 |  |
| `Vector3 Centroid` | 695 | summary>三角形质心位置 (用于点在网格内分类)。</summary> |

#### `YamaEngine.Modeling.MeshSplitter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:707`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 网格切分器 —— 对齐 UE5 Modeling 中 "把相交三角形沿交线对齐切分" 的步骤。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static EditableMesh SplitByMesh(EditableMesh target, EditableMesh cutter)` | 713 | summary> |
| `Vector3 V0, V1, V2` | 802 |  |
| `Vector4 Plane` | 803 |  |
| `Vector3 Min, Max` | 804 |  |

#### `YamaEngine.Modeling.MeshBoolean`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:943`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 网格布尔运算核心 —— 对齐 UE5 Modeling Mode "Boolean" 工具。 / 对两个封闭网格执行 并集 / 交集 / 差集 / 对称差集 / 切口 运算, 生成新网格。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static EditableMesh Execute(EditableMesh meshA, EditableMesh meshB, BooleanOperation op)` | 946 | summary>使用默认设置执行布尔运算。</summary> |
| `static EditableMesh Execute(EditableMesh meshA, EditableMesh meshB,` | 952 | summary>使用自定义设置执行布尔运算。</summary> |

#### `YamaEngine.Modeling.BrushOperation`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:1160`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 笔刷布尔 —— 对齐 UE5 Modeling 中 "连续对一个主网格应用多个布尔笔刷" 的工作流。 / 例如: 对一个主网格依次应用多次差集, 挖出多个洞。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static EditableMesh Apply(EditableMesh target,` | 1166 | summary> |
| `static EditableMesh Apply(EditableMesh target, EditableMesh brush, BooleanOperation op)` | 1182 | summary>便捷重载: 单次笔刷运算。</summary> |

#### `YamaEngine.Modeling.CSGNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:1197`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / CSG (Constructive Solid Geometry) 树节点 —— 对齐 UE5 中以二叉树表达布尔组合的方式。 / 叶子节点持有单个网格; 内部节点持有左右子树与一个布尔运算。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EditableMesh? LeafMesh` | 1200 | summary>叶子节点的网格 (内部节点为 null)。</summary> |
| `CSGNode? Left` | 1203 | summary>内部节点的左子树。</summary> |
| `CSGNode? Right` | 1206 | summary>内部节点的右子树。</summary> |
| `BooleanOperation Operation` | 1209 | summary>内部节点的布尔运算类型。</summary> |
| `bool IsLeaf` | 1212 | summary>是否为叶子节点。</summary> |
| `CSGNode(EditableMesh mesh)` | 1215 | summary>构造叶子节点。</summary> |
| `CSGNode(CSGNode left, CSGNode right, BooleanOperation op)` | 1222 | summary>构造内部节点 (left OP right)。</summary> |
| `EditableMesh Evaluate()` | 1233 | summary> |
| `static CSGNode Leaf(EditableMesh mesh)` | 1246 | summary>便捷工厂: 叶子节点。</summary> |
| `static CSGNode Combine(CSGNode left, CSGNode right, BooleanOperation op)` | 1249 | summary>便捷工厂: 内部节点。</summary> |

#### `YamaEngine.Modeling.MeshBooleanDebugger`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/MeshBooleanSystem.cs:1260`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 布尔运算调试器 —— 对齐 UE5 Modeling 编辑器中对布尔运算中间结果的可视化需求。 / 提供相交线段端点集合与切分后的三角形集合, 供编辑器视口绘制线框/高亮。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> IntersectionPoints` | 1263 | summary>所有相交线段的端点集合 (每段 2 个点)。</summary> |
| `List<(Vector3 Start, Vector3 End)> IntersectionSegments` | 1266 | summary>所有相交线段 (起点, 终点)。</summary> |
| `List<(int FaceA, int FaceB)> IntersectingPairs` | 1269 | summary>相交的三角形对索引 (A 面索引, B 面索引)。</summary> |
| `List<Vector3> SplitTrianglesA` | 1272 | summary>切分后 (A 沿 B 切分) 的三角形顶点列表 (每 3 个顶点为一个三角形, 供可视化)。</summary> |
| `List<Vector3> SplitTrianglesB` | 1275 | summary>切分后 (B 沿 A 切分) 的三角形顶点列表。</summary> |
| `void Analyze(EditableMesh meshA, EditableMesh meshB)` | 1278 | summary>分析两个网格的相交关系并填充上述可视化数据。</summary> |
| `List<Vector3> GetSegmentMidpoints()` | 1350 | summary>获取所有相交线段的中点 (便于编辑器以点云形式高亮相交区域)。</summary> |

### 源文件 `YamaEngine/Modeling/MeshEditOperations.cs`

该文件 428 行；下列 8 个类型声明。
文件级 using（1）：`System.Numerics`

#### `YamaEngine.Modeling.MeshEditOperations`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/MeshEditOperations.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / Professional polygon editing operations on <see cref="EditableMesh"/>. / Implements Extrude, Inset, Bevel and Loop Cut similar to Blender / Maya / 3ds Max workflows.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ExtrudeResult ExtrudeFace(EditableMesh mesh, int faceIndex, float distance)` | 18 | summary> |
| `static InsetResult InsetFace(EditableMesh mesh, int faceIndex, float factor)` | 54 | summary> |
| `static BevelResult BevelEdge(EditableMesh mesh, int faceIndex, int edgeStart, int edgeEnd, float amount)` | 87 | summary> |
| `static LoopCutResult LoopCut(EditableMesh mesh, int faceIndexA, int faceIndexB, int sharedStart, int sharedEnd, float t = 0.5f)` | 129 | summary> |
| `static BridgeResult BridgeEdges(EditableMesh mesh, int a0, int a1, int b0, int b1)` | 157 | summary> |
| `static BridgeResult BridgeLoops(EditableMesh mesh, IReadOnlyList<int> loopA, IReadOnlyList<int> loopB)` | 174 | summary> |
| `static MergeVerticesResult MergeVertices(EditableMesh mesh, IReadOnlyList<int> vertexIndices, Vector3? targetPosition = null)` | 207 | summary> |
| `static SubdivideResult Subdivide(EditableMesh mesh)` | 255 | summary> |
| `static SubdivideResult SubdivideFace(EditableMesh mesh, int faceIndex)` | 294 | summary> |

#### `YamaEngine.Modeling.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Modeling/MeshEditOperations.cs:421`
- 继承/泛型尾缀：`ExtrudeResult(int CapFaceIndex, int[] CapVertices)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`

#### `YamaEngine.Modeling.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Modeling/MeshEditOperations.cs:422`
- 继承/泛型尾缀：`InsetResult(int CapFaceIndex, int[] InnerVertices)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`

#### `YamaEngine.Modeling.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Modeling/MeshEditOperations.cs:423`
- 继承/泛型尾缀：`BevelResult(int[] InsertedVertices)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`

#### `YamaEngine.Modeling.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Modeling/MeshEditOperations.cs:424`
- 继承/泛型尾缀：`LoopCutResult(int InsertedVertex)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`

#### `YamaEngine.Modeling.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Modeling/MeshEditOperations.cs:425`
- 继承/泛型尾缀：`BridgeResult(int[] BridgeVertices)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`

#### `YamaEngine.Modeling.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Modeling/MeshEditOperations.cs:426`
- 继承/泛型尾缀：`MergeVerticesResult(int KeptVertexIndex, int RemovedFaceCount)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`

#### `YamaEngine.Modeling.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Modeling/MeshEditOperations.cs:427`
- 继承/泛型尾缀：`SubdivideResult(int AddedVertices, int AddedFaces)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`

### 源文件 `YamaEngine/Modeling/MeshEditTools.cs`

该文件 1919 行；下列 10 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.Modeling.MeshVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Modeling/MeshEditTools.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 可编辑网格顶点 —— 携带位置 / 法线 / UV / 顶点色 / 选择状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 34 |  |
| `Vector3 Normal` | 35 |  |
| `Vector2 UV` | 36 |  |
| `Vector4 Color` | 37 |  |
| `bool Selected` | 38 |  |
| `MeshVertex(Vector3 position)` | 40 |  |
| `MeshVertex(Vector3 position, Vector3 normal, Vector2 uv)` | 49 |  |

#### `YamaEngine.Modeling.PolyEdge`

- 类别：`public struct`
- 声明位置：`YamaEngine/Modeling/MeshEditTools.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 可编辑边 —— 由两个顶点索引组成, 携带选择状态。 / 与已有 MeshEdge(A,B) 区别: 使用 V0/V1 命名, 内含 Selected 标志。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int V0` | 65 |  |
| `int V1` | 66 |  |
| `bool Selected` | 67 |  |
| `PolyEdge(int v0, int v1)` | 69 |  |
| `readonly bool Contains(int v)` | 76 |  |
| `readonly int Other(int v)` | 77 |  |
| `readonly (int, int) Key` | 78 |  |

#### `YamaEngine.Modeling.PolyFace`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/MeshEditTools.cs:85`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 可编辑面 —— 支持任意多边形 (三角形 / 四边形 / n-gon)。 / 携带顶点索引数组 / 边索引数组 / 材质 ID / 选择状态。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int[] VertexIndices` | 87 |  |
| `int[] EdgeIndices` | 88 |  |
| `int MaterialID` | 89 |  |
| `bool Selected` | 90 |  |
| `PolyFace()` | 92 |  |
| `PolyFace(params int[] vertexIndices)` | 100 |  |
| `int VertexCount` | 108 |  |
| `bool IsTriangle` | 109 |  |
| `bool IsQuad` | 110 |  |

#### `YamaEngine.Modeling.SelectionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Modeling/MeshEditTools.cs:114`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary>选择模式 (互斥)。</summary>

#### `YamaEngine.Modeling.PolyHalfEdge`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/MeshEditTools.cs:126`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary>半边: 有向边, 从 Origin 顶点指向下一个顶点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Origin;      // 起始顶点索引` | 128 |  |
| `int Face;        // 所属面索引 (-1 表示虚拟边界面)` | 129 |  |
| `int Next = -1;   // 同面内下一条半边` | 130 |  |
| `int Twin = -1;   // 配对半边 (反方向), -1 表示边界` | 131 |  |
| `int Edge = -1;   // 对应的无向边索引` | 132 |  |

#### `YamaEngine.Modeling.PolyHalfEdgeStructure`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/MeshEditTools.cs:139`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 多边形半边结构 —— 为任意多边形网格构建高效拓扑查询。 / 支持: 顶点邻居查询 / 顶点邻接面查询 / 边邻接面查询 / 边界检测。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<PolyHalfEdge> HalfEdges` | 141 |  |
| `Dictionary<int, List<int>> VertexOutHalfEdges` | 142 |  |
| `Dictionary<int, int> FaceToHalfEdge` | 143 |  |
| `static PolyHalfEdgeStructure Build(PolygonMesh mesh)` | 148 | summary>从 PolygonMesh 构建半边结构。</summary> |
| `List<int> GetVertexNeighbors(int vertex)` | 217 | summary>获取顶点的所有邻接顶点。</summary> |
| `List<int> GetVertexFaces(int vertex)` | 231 | summary>获取顶点邻接的所有面。</summary> |
| `bool IsBoundaryVertex(int vertex)` | 241 | summary>判断顶点是否为边界顶点 (有任意一条邻接半边无 twin)。</summary> |
| `List<(int V0, int V1)> GetVertexBoundaryEdges(int vertex)` | 250 | summary>获取顶点的边界边 (twin == -1 的邻接半边对应的边)。</summary> |

#### `YamaEngine.Modeling.PolygonMesh`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/MeshEditTools.cs:276`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 可编辑多边形网格 —— 类似 Blender Edit Mode 的核心数据结构。 / 支持任意多边形面 (三角形 / 四边形 / n-gon)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "PolygonMesh"` | 278 |  |
| `List<MeshVertex> Vertices = new()` | 279 |  |
| `List<PolyEdge> Edges = new()` | 280 |  |
| `List<PolyFace> Faces = new()` | 281 |  |
| `SelectionMode Mode = SelectionMode.Vertex` | 282 |  |
| `static PolygonMesh FromEditableMesh(EditableMesh mesh)` | 289 | summary>从已有 EditableMesh (三角形网格) 转换为 PolygonMesh。</summary> |
| `EditableMesh ToEditableMesh()` | 313 | summary>转换为已有 EditableMesh (三角形网格)。n-gon 使用扇形三角化。</summary> |
| `void BuildEdges()` | 342 | summary>从面列表构建边列表 (去重, 每条无向边只出现一次)。</summary> |
| `void RecalculateNormals()` | 372 | summary>重新计算所有顶点法线 (面法线面积加权平均)。</summary> |
| `int FindEdge(int v0, int v1)` | 418 | summary>查找两个顶点之间的边索引, 不存在返回 -1。</summary> |
| `void ClearSelection()` | 432 |  |
| `void SelectAll()` | 439 |  |
| `List<int> GetSelectedVertices()` | 455 |  |
| `List<int> GetSelectedEdges()` | 463 |  |
| `List<int> GetSelectedFaces()` | 471 |  |
| `HashSet<int> GetEffectiveSelectedVertices()` | 480 | summary>获取选中顶点 (包括选中面/边涉及的顶点)。</summary> |
| `Dictionary<(int, int), List<int>> BuildEdgeFaceMap()` | 496 | summary>构建边-面邻接表。</summary> |
| `List<List<int>> BuildVertexEdgeAdjacency()` | 517 | summary>构建顶点-边邻接表。</summary> |

#### `YamaEngine.Modeling.MeshEditToolkit`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/MeshEditTools.cs:538`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 网格编辑操作集合 —— 类似 Blender Edit Mode 的建模工具。 / 所有操作直接修改传入的 PolygonMesh。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Subdivide(PolygonMesh mesh, int iterations = 1)` | 551 | summary> |
| `static void Extrude(PolygonMesh mesh, float offset)` | 721 | summary> |
| `static void ExtrudeFaces(PolygonMesh mesh, float offset)` | 774 | summary> |
| `static void Inset(PolygonMesh mesh, float factor)` | 849 | summary> |
| `static void Bevel(PolygonMesh mesh, float amount, int segments = 1)` | 917 | summary> |
| `static void Bridge(PolygonMesh mesh, int[] loopA, int[] loopB, bool flipB = false)` | 1038 | summary> |
| `static void Merge(PolygonMesh mesh)` | 1068 | summary> |
| `static void Split(PolygonMesh mesh)` | 1134 | summary> |
| `static void Knife(PolygonMesh mesh, Vector3 planePoint, Vector3 planeNormal)` | 1191 | summary> |
| `static void LoopCut(PolygonMesh mesh, int startEdgeIndex, float t = 0.5f)` | 1277 | summary> |
| `static void Delete(PolygonMesh mesh)` | 1475 | summary> |
| `static void Duplicate(PolygonMesh mesh)` | 1607 | summary> |
| `static void FlipNormals(PolygonMesh mesh)` | 1654 | summary> |
| `static Vector3 ComputeFaceNormal(PolygonMesh mesh, PolyFace face)` | 1688 | summary>使用 Newell 方法计算多边形面法线。</summary> |
| `static Vector3 ComputeFaceCentroid(PolygonMesh mesh, PolyFace face)` | 1704 | summary>计算面的质心。</summary> |

#### `YamaEngine.Modeling.MeshValidator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/MeshEditTools.cs:1721`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 网格完整性验证工具。 / 检查: 流形性 / 孤立顶点 / 重叠顶点 / 退化面 / 引用有效性。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<string> Validate(PolygonMesh mesh)` | 1724 | summary>执行完整验证, 返回所有发现的问题列表。</summary> |
| `static bool IsManifold(PolygonMesh mesh)` | 1775 | summary> |
| `static List<int> FindIsolatedVertices(PolygonMesh mesh)` | 1787 | summary>查找孤立顶点 (不被任何面引用的顶点)。</summary> |
| `static List<(int, int)> FindOverlappingVertices(PolygonMesh mesh, float threshold)` | 1802 | summary>查找重叠顶点 (距离小于 threshold 的顶点对)。</summary> |
| `static List<(int V0, int V1, int FaceCount)> FindNonManifoldEdges(PolygonMesh mesh)` | 1845 | summary>查找非流形边 (被 3 个或更多面共享的边)。</summary> |

#### `YamaEngine.Modeling.MeshStatistics`

- 类别：`public struct`
- 声明位置：`YamaEngine/Modeling/MeshEditTools.cs:1867`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 网格统计信息: 顶点数 / 边数 / 面数 / 三角形数 / 四边形数 / 四边形比例。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int VertexCount` | 1869 |  |
| `int EdgeCount` | 1870 |  |
| `int FaceCount` | 1871 |  |
| `int TriangleCount` | 1872 |  |
| `int QuadCount` | 1873 |  |
| `int NgonCount` | 1874 |  |
| `float QuadRatio` | 1875 |  |
| `int BoundaryEdgeCount` | 1876 |  |
| `int IsolatedVertexCount` | 1877 |  |
| `static MeshStatistics Compute(PolygonMesh mesh)` | 1879 |  |
| `override string ToString()` | 1911 |  |

### 源文件 `YamaEngine/Modeling/SculptTool.cs`

该文件 198 行；下列 6 个类型声明。
文件级 using（1）：`System.Numerics`

#### `YamaEngine.Modeling.SculptTool`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/SculptTool.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Modeling`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static SculptResult Apply(EditableMesh mesh, SculptBrushSettings settings)` | 7 |  |

#### `YamaEngine.Modeling.SculptBrushSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Modeling/SculptTool.cs:129`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Modeling`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SculptBrushType Type` | 131 |  |
| `Vector3 Center` | 132 |  |
| `Vector3 Direction` | 133 |  |
| `float Radius` | 134 |  |
| `float Strength` | 135 |  |
| `SculptFalloff Falloff` | 136 |  |
| `SculptMask? Mask` | 137 |  |
| `void Validate()` | 139 |  |
| `Vector3 DirectionOrDefault(Vector3 fallback)` | 145 |  |
| `Vector3 DirectionOrNormal(Vector3 normal)` | 150 |  |

#### `YamaEngine.Modeling.SculptMask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Modeling/SculptTool.cs:156`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Modeling`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void SetWeight(int vertexIndex, float weight)` | 160 |  |
| `float GetWeight(int vertexIndex)` | 165 |  |
| `void Clear()` | 170 |  |

#### `YamaEngine.Modeling.SculptBrushType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Modeling/SculptTool.cs:176`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`

#### `YamaEngine.Modeling.SculptFalloff`

- 类别：`public enum`
- 声明位置：`YamaEngine/Modeling/SculptTool.cs:186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`

#### `YamaEngine.Modeling.struct`

- 类别：`public record`
- 声明位置：`YamaEngine/Modeling/SculptTool.cs:194`
- 继承/泛型尾缀：`SculptResult(int AffectedVertices, float TotalDisplacement, float MaxDisplacement)`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Modeling`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static SculptResult Empty` | 196 |  |

### 源文件 `YamaEngine/Modeling/SculptingTools.cs`

该文件 1003 行；下列 12 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.Modeling.BrushType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Modeling/SculptingTools.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 雕刻笔刷类型 —— 对齐 ZBrush / Blender Sculpt Mode 的笔刷分类。 / /summary>

#### `YamaEngine.Modeling.BrushFalloff`

- 类别：`public enum`
- 声明位置：`YamaEngine/Modeling/SculptingTools.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 笔刷衰减曲线类型。 / /summary>

#### `YamaEngine.Modeling.SymmetryMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Modeling/SculptingTools.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`

#### `YamaEngine.Modeling.BrushFalloffCurve`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/SculptingTools.cs:86`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 笔刷衰减曲线计算 —— 根据归一化距离 [0,1] 返回衰减权重 [0,1]。 / x=0 表示笔刷中心, x=1 表示笔刷边缘。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Evaluate(float x, BrushFalloff type)` | 92 | summary> |

#### `YamaEngine.Modeling.SculptBrush`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/SculptingTools.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 雕刻笔刷参数 —— 控制笔刷的行为和效果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BrushType Type = BrushType.Draw` | 130 | summary>笔刷类型。</summary> |
| `Vector3 Center = Vector3.Zero` | 133 | summary>笔刷中心 (世界空间)。</summary> |
| `float Radius = 0.5f` | 136 | summary>笔刷半径 (世界空间)。</summary> |
| `float Strength = 0.3f` | 139 | summary>笔刷强度 (0~1)。</summary> |
| `BrushFalloff Falloff = BrushFalloff.Smooth` | 142 | summary>衰减曲线类型。</summary> |
| `SymmetryMode Symmetry = SymmetryMode.None` | 145 | summary>对称模式 (X/Y/Z 轴镜像)。</summary> |
| `float AutoSmooth = 0f` | 148 | summary>自动平滑: 每笔自动应用平滑 (0=关闭, 1=完全平滑)。</summary> |
| `float TopologyRake = 0f` | 151 | summary>拓扑梳理: 梳理顶点使其更均匀 (0~1)。</summary> |
| `Vector3 DragDirection = Vector3.Zero` | 154 | summary>拖拽方向 (用于 Grab / SnakeHook)。</summary> |
| `float LayerHeight = 0.1f` | 157 | summary>层高度 (用于 Layer 笔刷)。</summary> |
| `Vector3 OverrideNormal = Vector3.Zero` | 160 | summary>笔刷影响的法线方向 (为 Zero 时使用顶点法线)。</summary> |
| `void Validate()` | 162 |  |
| `List<Vector3> GetSymmetryCenters()` | 169 | summary>获取对称中心列表 (包括原始中心和镜像中心)。</summary> |
| `Vector3 GetEffectiveNormal(Vector3 fallback)` | 190 | summary>获取法线方向 (使用 OverrideNormal 或回退到给定法线)。</summary> |

#### `YamaEngine.Modeling.SculptBVHNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/SculptingTools.cs:201`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary>BVH 节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Min` | 203 |  |
| `Vector3 Max` | 204 |  |
| `SculptBVHNode Left` | 205 |  |
| `SculptBVHNode Right` | 206 |  |
| `List<int> VertexIndices; // 仅叶节点` | 207 |  |
| `bool IsLeaf` | 208 |  |

#### `YamaEngine.Modeling.SculptBVH`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/SculptingTools.cs:215`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / BVH 加速结构 —— 用于快速查找笔刷影响范围内的顶点。 / 使用球-AABB 相交检测。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SculptBVHNode Root` | 217 |  |
| `static SculptBVH Build(List<Vector3> positions)` | 220 | summary>从顶点位置列表构建 BVH。</summary> |
| `List<int> QuerySphere(Vector3 center, float radius)` | 278 | summary> |
| `static bool SphereAABBIntersect(Vector3 center, float radius, Vector3 min, Vector3 max)` | 307 | summary> |

#### `YamaEngine.Modeling.SculptMesh`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/SculptingTools.cs:328`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 雕刻网格 —— 高分辨率网格, 支持动态拓扑和多分辨率。 / 顶点位移缓冲: 仅修改位移, 不破坏原始拓扑。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> Positions = new()` | 331 | summary>顶点位置 (当前)。</summary> |
| `List<Vector3> Normals = new()` | 334 | summary>顶点法线 (当前)。</summary> |
| `List<Vector3> OriginalPositions = new()` | 337 | summary>原始顶点位置 (用于位移缓冲)。</summary> |
| `List<Vector3> Displacements = new()` | 340 | summary>顶点位移 (相对于原始位置)。</summary> |
| `List<Vector2> UVs = new()` | 343 | summary>UV 坐标。</summary> |
| `List<(int A, int B, int C)> Triangles = new()` | 346 | summary>面 (三角形索引)。</summary> |
| `List<float> Masks = new()` | 349 | summary>顶点遮罩 (0=完全遮罩, 1=完全影响)。</summary> |
| `List<HashSet<int>> Adjacency = new()` | 352 | summary>顶点邻居列表 (用于平滑等操作)。</summary> |
| `SculptBVH BVH` | 355 | summary>BVH 加速结构。</summary> |
| `DynamicTopology DynamicTopo` | 358 | summary>动态拓扑控制器。</summary> |
| `Multiresolution Multires` | 361 | summary>多分辨率控制器。</summary> |
| `bool BVHDirty = true` | 364 | summary>BVH 是否需要重建。</summary> |
| `SculptMesh()` | 370 |  |
| `static SculptMesh FromEditableMesh(EditableMesh mesh)` | 377 | summary>从 EditableMesh 初始化雕刻网格。</summary> |
| `EditableMesh ToEditableMesh()` | 403 | summary>转换为 EditableMesh。</summary> |
| `void BuildAdjacency()` | 415 | summary>构建顶点邻接表。</summary> |
| `void RebuildBVH()` | 430 | summary>重建 BVH。</summary> |
| `void RecalculateNormals()` | 437 | summary>重新计算法线 (面法线加权平均)。</summary> |
| `void UpdateDisplacements()` | 459 | summary>更新位移缓冲 (位移 = 当前位置 - 原始位置)。</summary> |
| `Vector3 SafeNormal(int index)` | 469 | summary>获取安全法线。</summary> |
| `float GetMask(int index)` | 477 | summary>获取遮罩权重。</summary> |

#### `YamaEngine.Modeling.DynamicTopology`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/SculptingTools.cs:491`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 动态拓扑 —— 笔刷接触时自动细分/合并网格。 / 当三角形边长 > maxEdgeLength 时细分, < minEdgeLength 时合并。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxEdgeLength = 0.05f` | 496 | summary>最大边长 (超过此长度时细分)。</summary> |
| `float MinEdgeLength = 0.01f` | 499 | summary>最小边长 (低于此长度时合并, 暂未实现)。</summary> |
| `bool Enabled = false` | 502 | summary>是否启用动态拓扑。</summary> |
| `DynamicTopology(SculptMesh mesh)` | 504 |  |
| `void SubdivideInBrushRange(Vector3 center, float radius)` | 510 | summary> |

#### `YamaEngine.Modeling.Multiresolution`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/SculptingTools.cs:607`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 多分辨率系统 —— 基础网格 + 多级细分 + 位移数据。 / 可以在不同细分级别之间切换, 每级保存独立的位移数据。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<List<Vector3>> BasePositions = new()` | 612 | summary>各级别的原始位置 (细分后的基础位置, 不含位移)。</summary> |
| `List<List<Vector3>> Displacements = new()` | 615 | summary>各级别的位移数据。</summary> |
| `List<List<(int, int, int)>> LevelTriangles = new()` | 618 | summary>各级别的面数据。</summary> |
| `int CurrentLevel = 0` | 621 | summary>当前活动级别 (0 = 基础网格)。</summary> |
| `int MaxLevel` | 624 | summary>最高级别。</summary> |
| `Multiresolution(SculptMesh mesh)` | 626 |  |
| `void InitBaseLevel()` | 629 | summary>初始化级别 0 (当前网格作为基础)。</summary> |
| `void SubdivideLevel()` | 642 | summary>提升一级细分 (线性细分: 每个三角形分成 4 个)。</summary> |
| `void ReduceLevel()` | 673 | summary>降低一级 (返回上一级)。</summary> |
| `void SetLevel(int level)` | 686 | summary>切换到指定级别。</summary> |
| `void ApplyLevelToMesh()` | 702 | summary>将当前级别的数据应用到雕刻网格。</summary> |

#### `YamaEngine.Modeling.SculptOperations`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/SculptingTools.cs:753`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 雕刻操作集合 —— 实现各种笔刷类型的顶点变形算法。 / 所有操作直接修改 SculptMesh 的顶点位置。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static SculptStrokeResult Apply(SculptMesh mesh, SculptBrush brush)` | 759 | summary> |

#### `YamaEngine.Modeling.SculptStrokeResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Modeling/SculptingTools.cs:988`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary>雕刻笔触结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AffectedVertices` | 990 |  |
| `float TotalDisplacement` | 991 |  |
| `float MaxDisplacement` | 992 |  |
| `SculptStrokeResult(int affected, float total, float max)` | 994 |  |
| `static SculptStrokeResult Empty` | 1001 |  |

### 源文件 `YamaEngine/Modeling/SkinningTools.cs`

该文件 1111 行；下列 7 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.Modeling.Bone`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/SkinningTools.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 骨骼 —— 骨骼层级中的一个节点。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 32 | summary>骨骼名称。</summary> |
| `int Parent = -1` | 35 | summary>父骨骼索引 (-1 = 根骨骼)。</summary> |
| `int Index` | 38 | summary>骨骼索引 (在 SkeletonRig 中的位置)。</summary> |
| `Matrix4x4 RestMatrix = Matrix4x4.Identity` | 41 | summary>绑定姿态的局部变换矩阵 (相对父骨骼)。</summary> |
| `Matrix4x4 BindMatrix = Matrix4x4.Identity` | 44 | summary>绑定姿态的逆世界变换矩阵 (用于蒙皮)。</summary> |
| `Vector3 HeadPosition` | 47 | summary>骨骼在绑定姿态下的世界位置 (头部)。</summary> |
| `Vector3 TailPosition` | 50 | summary>骨骼在绑定姿态下的世界位置 (尾部)。</summary> |
| `List<int> Children = new()` | 53 | summary>子骨骼索引列表。</summary> |
| `Bone(string name, int index, int parent = -1)` | 55 |  |
| `Vector3 Direction` | 63 | summary>骨骼方向 (Head -> Tail 的单位向量)。</summary> |
| `float Length` | 73 | summary>骨骼长度。</summary> |
| `override string ToString()` | 75 |  |

#### `YamaEngine.Modeling.SkeletonRig`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/SkinningTools.cs:86`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 骨骼层级 —— 管理一组骨骼的层级关系。 / 支持层级遍历 (根骨骼→子骨骼递归) 和世界变换计算。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Bone> Bones = new()` | 88 |  |
| `List<int> RootBones = new()` | 89 |  |
| `Bone AddBone(string name, int parent = -1, Vector3 head = default, Vector3 tail = default)` | 92 | summary>添加骨骼到层级中。</summary> |
| `void ComputeBindMatrices()` | 111 | summary>计算所有骨骼的世界变换矩阵和绑定矩阵。</summary> |
| `IEnumerable<Bone> TraverseDFS()` | 133 | summary>深度优先遍历所有骨骼。</summary> |
| `Matrix4x4 GetWorldMatrix(int boneIdx)` | 149 | summary>获取骨骼的世界变换矩阵 (递归)。</summary> |
| `Vector3 GetWorldHead(int boneIdx)` | 160 | summary>获取骨骼的世界头部位置。</summary> |
| `Vector3 GetWorldTail(int boneIdx)` | 166 | summary>获取骨骼的世界尾部位置。</summary> |

#### `YamaEngine.Modeling.SkinWeights`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/SkinningTools.cs:179`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 顶点蒙皮权重存储 —— 每个顶点存储一个 {骨骼索引: 权重} 字典。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Dictionary<int, float>> VertexWeights = new()` | 181 |  |
| `void Init(int vertexCount)` | 183 |  |
| `float GetWeight(int vertex, int bone)` | 190 |  |
| `void SetWeight(int vertex, int bone, float weight)` | 195 |  |
| `void AddWeight(int vertex, int bone, float delta)` | 203 |  |
| `void NormalizeVertex(int vertex)` | 210 | summary>归一化单个顶点的权重 (总和 = 1)。</summary> |
| `void NormalizeAll()` | 223 | summary>归一化所有顶点。</summary> |
| `List<int> GetInfluencingBones(int vertex)` | 230 | summary>获取影响顶点的骨骼列表。</summary> |
| `int GetInfluenceCount(int vertex)` | 236 | summary>获取顶点的影响骨骼数量。</summary> |
| `float GetTotalWeight(int vertex)` | 242 | summary>获取顶点的总权重。</summary> |
| `void SmoothVertex(int vertex, List<HashSet<int>> adjacency, List<Vector3> positions)` | 248 | summary>平滑单个顶点的权重 (邻居平均)。</summary> |

#### `YamaEngine.Modeling.AutoRigger`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/SkinningTools.cs:275`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 自动绑定工具 —— 从网格自动生成骨骼和权重。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static SkeletonRig GenerateSkeleton(List<Vector3> positions, List<(int A, int B, int C)> triangles)` | 285 | summary> |
| `static SkinWeights HeatmapWeights(` | 420 | summary> |
| `static SkinWeights VoxelWeights(` | 515 | summary> |
| `static float PointToSegmentDistance(Vector3 point, Vector3 segStart, Vector3 segEnd)` | 705 | summary>计算点到线段的距离。</summary> |
| `static bool IsPointInsideMesh(Vector3 point, List<Vector3> positions, List<(int A, int B, int C)> triangles)` | 717 | summary>使用射线投射判断点是否在网格内部 (奇偶规则)。</summary> |

#### `YamaEngine.Modeling.WeightBrushMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Modeling/SkinningTools.cs:763`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary>权重绘制笔刷模式。</summary>

#### `YamaEngine.Modeling.WeightPainting`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/SkinningTools.cs:779`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 权重绘制工具 —— 类似 Blender Weight Paint 模式。 / 支持笔刷式权重编辑 (Add / Subtract / Smooth / Normalize)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Center = Vector3.Zero` | 782 | summary>笔刷中心 (世界空间)。</summary> |
| `float Radius = 0.5f` | 785 | summary>笔刷半径。</summary> |
| `float Strength = 0.5f` | 788 | summary>笔刷强度 (0~1)。</summary> |
| `int BoneIndex = 0` | 791 | summary>当前正在绘制的骨骼索引。</summary> |
| `WeightBrushMode Mode = WeightBrushMode.Add` | 794 | summary>笔刷模式。</summary> |
| `BrushFalloff Falloff = BrushFalloff.Smooth` | 797 | summary>衰减曲线类型。</summary> |
| `void Apply(List<Vector3> positions, SkinWeights weights, List<HashSet<int>> adjacency)` | 807 | summary> |
| `static Vector4 GetWeightColor(float weight)` | 924 | summary>获取权重可视化颜色 (红色=高权重, 蓝色=低权重)。</summary> |

#### `YamaEngine.Modeling.SkinningValidator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/SkinningTools.cs:945`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / 蒙皮验证工具 —— 检查权重和骨骼层级的完整性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<string> Validate(SkinWeights weights, SkeletonRig rig, int vertexCount)` | 948 | summary>执行完整验证, 返回所有问题列表。</summary> |
| `static List<int> FindMissingWeights(SkinWeights weights, int vertexCount)` | 975 | summary>查找无权重顶点 (总权重 = 0)。</summary> |
| `static List<int> FindExcessiveInfluences(SkinWeights weights, int maxInfluences = 4)` | 987 | summary>查找影响骨骼过多的顶点 (influenceCount > maxInfluences)。</summary> |
| `static List<int> FindUnnormalizedWeights(SkinWeights weights, int vertexCount, float tolerance = 0.01f)` | 999 | summary>查找权重未归一化的顶点 (总权重 ≠ 1)。</summary> |
| `static List<string> ValidateRig(SkeletonRig rig)` | 1012 | summary>验证骨骼层级完整性。</summary> |
| `static void AutoFix(SkinWeights weights, int vertexCount, int maxInfluences = 4)` | 1084 | summary>自动修复权重: 补全缺失权重, 限制影响数, 归一化。</summary> |

### 源文件 `YamaEngine/Modeling/UVUnwrapTools.cs`

该文件 1163 行；下列 6 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.Modeling.UVIsland`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/UVUnwrapTools.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / UV 岛 —— 一个连通的 UV 面组, 展开后作为一个整体进行装箱排列。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<int> FaceIndices = new()` | 32 | summary>岛中包含的面索引列表。</summary> |
| `HashSet<int> Vertices = new()` | 35 | summary>岛中包含的顶点索引集合。</summary> |
| `List<Vector2> UVs = new()` | 38 | summary>岛中所有面的 UV 坐标 (展开后)。</summary> |
| `Dictionary<int, int> VertexToUVIndex = new()` | 41 | summary>顶点索引到 UV 列表中的索引映射。</summary> |
| `Vector2 Min = new(float.MaxValue)` | 44 | summary>岛在 UV 空间的包围盒。</summary> |
| `Vector2 Max = new(float.MinValue)` | 45 |  |
| `bool Rotated = false` | 48 | summary>是否旋转 90 度 (装箱时使用)。</summary> |
| `void AddVertex(int vertexIndex)` | 51 | summary>添加顶点到岛中。</summary> |
| `void SetUV(int vertexIndex, Vector2 uv)` | 61 | summary>设置顶点的 UV 坐标。</summary> |
| `Vector2 GetUV(int vertexIndex)` | 74 | summary>获取顶点的 UV 坐标。</summary> |
| `float Width` | 82 | summary>岛在 UV 空间的宽。</summary> |
| `float Height` | 85 | summary>岛在 UV 空间的高。</summary> |
| `float Area` | 88 | summary>岛在 UV 空间的面积。</summary> |
| `void NormalizeToLocal()` | 91 | summary>将岛的 UV 平移, 使 Min 为 (0,0)。</summary> |
| `void Translate(Vector2 offset)` | 100 | summary>将岛的 UV 平移到指定位置。</summary> |
| `void Rotate90()` | 109 | summary>旋转 UV 90 度。</summary> |

#### `YamaEngine.Modeling.UVProjectionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Modeling/UVUnwrapTools.cs:128`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary>UV 投影类型。</summary>

#### `YamaEngine.Modeling.UVUnwrapProcessor`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/UVUnwrapTools.cs:147`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / UV 展开处理器 —— 自动 UV 展开管线。 / 1. DetectSeams: 检测切割边 (锐角边 + 边界边)

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float AngleThreshold = 60f` | 150 | summary>切割边的角度阈值 (度)。</summary> |
| `float PackingMargin = 0.01f` | 153 | summary>装箱时的 UV 间距。</summary> |
| `bool AllowRotation = true` | 156 | summary>允许 90 度旋转。</summary> |
| `HashSet<(int, int)> DetectSeams(List<Vector3> vertices, List<(int A, int B, int C)> triangles)` | 166 | summary> |
| `List<UVIsland> BuildIslands(List<Vector3> vertices, List<(int A, int B, int C)> triangles, HashSet<(int, int)> seams)` | 206 | summary> |
| `void FlattenIsland(UVIsland island, List<Vector3> vertices, List<(int A, int B, int C)> triangles)` | 263 | summary> |
| `void PackIslands(List<UVIsland> islands, float uvArea = 1f)` | 461 | summary> |
| `void NormalizeIslandUVs(UVIsland island)` | 506 | summary>归一化单个岛的 UV 到 [0, 1] 范围。</summary> |
| `void NormalizeAllIslands(List<UVIsland> islands)` | 530 | summary>归一化所有岛的 UV 到 [0, 1] 范围。</summary> |
| `List<Vector2> Unwrap(List<Vector3> vertices, List<(int A, int B, int C)> triangles)` | 544 | summary> |

#### `YamaEngine.Modeling.MaxRectsPacker`

- 类别：`public class`
- 声明位置：`YamaEngine/Modeling/UVUnwrapTools.cs:707`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / MaxRects 装箱算法 —— 用于 UV 岛的矩形装箱排列。 / 维护一组 "最大矩形" (自由空间), 每次插入时选择最佳位置并分割剩余空间。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MaxRectsPacker(float width, float height, float margin = 0f)` | 714 |  |
| `Vector2? Insert(float width, float height)` | 723 | summary>尝试插入一个矩形, 返回左下角位置 (成功) 或 null (失败)。</summary> |
| `float X0, Y0, X1, Y1` | 796 |  |
| `float Width` | 797 |  |
| `float Height` | 798 |  |
| `Rect(float x0, float y0, float x1, float y1)` | 800 |  |
| `bool Intersects(in Rect other)` | 805 |  |
| `bool Contains(in Rect other)` | 810 |  |

#### `YamaEngine.Modeling.UVTools`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/UVUnwrapTools.cs:824`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / UV 工具集 —— UV 松弛 / 缝合 / 钉住 / 投影。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void RelaxUV(List<Vector2> uvs, List<(int A, int B, int C)> triangles,` | 834 | summary> |
| `static void SewUV(List<Vector2> uvs, List<((int V0, int V1), (int V0, int V1))> edges)` | 881 | summary> |
| `static HashSet<int> PinUV(HashSet<int> existing, IEnumerable<int> toPin)` | 899 | summary> |
| `static HashSet<int> UnpinUV(HashSet<int> existing, IEnumerable<int> toUnpin)` | 908 | summary>取消钉住顶点。</summary> |
| `static List<Vector2> ProjectUV(List<Vector3> positions, List<(int A, int B, int C)> triangles,` | 923 | summary> |

#### `YamaEngine.Modeling.UVQualityMetrics`

- 类别：`public struct`
- 声明位置：`YamaEngine/Modeling/UVUnwrapTools.cs:1052`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary> / UV 质量度量 —— 衡量 UV 展开的质量。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Stretch` | 1055 | summary>拉伸度量: 3D 面积 / UV 面积 的比值 (越接近 1 越好)。</summary> |
| `float MaxStretch` | 1058 | summary>最大拉伸。</summary> |
| `float Distortion` | 1061 | summary>扭曲度量: 3D 角度 / UV 角度 的比值 (越接近 1 越好)。</summary> |
| `float MaxDistortion` | 1064 | summary>最大扭曲。</summary> |
| `float Avg3DArea` | 1067 | summary>平均 3D 三角形面积。</summary> |
| `float AvgUVArea` | 1070 | summary>平均 UV 三角形面积。</summary> |
| `override string ToString()` | 1072 |  |
| `static UVQualityMetrics Compute(List<Vector3> positions, List<Vector2> uvs, List<(int A, int B, int C)> triangles)` | 1081 | summary> |

### 源文件 `YamaEngine/Modeling/UVUnwrapper.cs`

该文件 536 行；下列 3 个类型声明。
文件级 using（1）：`System.Numerics`

#### `YamaEngine.Modeling.UvProjectionAxis`

- 类别：`public enum`
- 声明位置：`YamaEngine/Modeling/UVUnwrapper.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Modeling`

#### `YamaEngine.Modeling.UVUnwrapper`

- 类别：`public static class`
- 声明位置：`YamaEngine/Modeling/UVUnwrapper.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Modeling`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void ProjectPlanar(EditableMesh mesh, UvProjectionAxis axis = UvProjectionAxis.Y)` | 14 |  |
| `static void ProjectBox(EditableMesh mesh)` | 33 |  |
| `static void ProjectSpherical(EditableMesh mesh)` | 62 |  |
| `static IReadOnlyList<int> MarkSeamBySharpAngle(EditableMesh mesh, float angleDegrees)` | 87 |  |
| `static void UnwrapLSCM(EditableMesh mesh, float seamAngleDegrees = 40f)` | 125 | summary> |

#### `YamaEngine.Modeling.MeshChart`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Modeling/UVUnwrapper.cs:525`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Modeling`
- 源码注释摘要：summary>UV 展开 chart: 一组连通的面及其顶点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<int> Faces` | 527 |  |
| `IReadOnlyCollection<int> VertexSet` | 531 |  |
| `List<int> VertexList` | 532 |  |
| `void AddVertex(int index)` | 534 |  |

