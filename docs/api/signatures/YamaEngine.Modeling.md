# 签名倒排索引 · `YamaEngine.Modeling`

> 466 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 466 |
| 不同成员名 | 339 |
| 涉及类型 | 67 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `A` | `Triangle` | `readonly Vector3 A` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 111 |
| `AABBOverlap` | `BoolMathUtil` | `static bool AABBOverlap(Vector3 minA, Vector3 maxA, Vector3 minB, Vector3 maxB, float eps = 0f)` | `YamaEngine/Modeling/BooleanOperations.cs` | 259 |
| `AABBOverlap` | `BooleanMath` | `static bool AABBOverlap(Vector3 minA, Vector3 maxA, Vector3 minB, Vector3 maxB, float eps = 0f)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 246 |
| `AddBone` | `SkeletonRig` | `Bone AddBone(string name, int parent = -1, Vector3 head = default, Vector3 tail = default)` | `YamaEngine/Modeling/SkinningTools.cs` | 92 |
| `AddVertex` | `MeshChart` | `void AddVertex(int index)` | `YamaEngine/Modeling/UVUnwrapper.cs` | 534 |
| `AddVertex` | `UVIsland` | `void AddVertex(int vertexIndex)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 51 |
| `AddWeight` | `SkinWeights` | `void AddWeight(int vertex, int bone, float delta)` | `YamaEngine/Modeling/SkinningTools.cs` | 203 |
| `AffectedVertices` | `SculptStrokeResult` | `int AffectedVertices` | `YamaEngine/Modeling/SculptingTools.cs` | 990 |
| `AllowRotation` | `UVUnwrapProcessor` | `bool AllowRotation = true` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 156 |
| `Analyze` | `MeshBooleanDebugger` | `void Analyze(EditableMesh meshA, EditableMesh meshB)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1278 |
| `AngleThreshold` | `UVUnwrapProcessor` | `float AngleThreshold = 60f` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 150 |
| `Apply` | `BrushOperation` | `static EditableMesh Apply(EditableMesh target,` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1166 |
| `Apply` | `BrushOperation` | `static EditableMesh Apply(EditableMesh target, EditableMesh brush, BooleanOperation op)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1182 |
| `Apply` | `SculptOperations` | `static SculptStrokeResult Apply(SculptMesh mesh, SculptBrush brush)` | `YamaEngine/Modeling/SculptingTools.cs` | 759 |
| `Apply` | `SculptTool` | `static SculptResult Apply(EditableMesh mesh, SculptBrushSettings settings)` | `YamaEngine/Modeling/SculptTool.cs` | 7 |
| `Apply` | `WeightPainting` | `void Apply(List<Vector3> positions, SkinWeights weights, List<HashSet<int>> adjacency)` | `YamaEngine/Modeling/SkinningTools.cs` | 807 |
| `ApplyLevelToMesh` | `Multiresolution` | `void ApplyLevelToMesh()` | `YamaEngine/Modeling/SculptingTools.cs` | 702 |
| `Area` | `UVIsland` | `float Area` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 88 |
| `AutoFix` | `SkinningValidator` | `static void AutoFix(SkinWeights weights, int vertexCount, int maxInfluences = 4)` | `YamaEngine/Modeling/SkinningTools.cs` | 1084 |
| `AutoSmooth` | `SculptBrush` | `float AutoSmooth = 0f` | `YamaEngine/Modeling/SculptingTools.cs` | 148 |
| `Avg3DArea` | `UVQualityMetrics` | `float Avg3DArea` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 1067 |
| `AvgUVArea` | `UVQualityMetrics` | `float AvgUVArea` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 1070 |
| `B` | `Triangle` | `readonly Vector3 B` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 112 |
| `BVH` | `SculptMesh` | `SculptBVH BVH` | `YamaEngine/Modeling/SculptingTools.cs` | 355 |
| `BVHDirty` | `SculptMesh` | `bool BVHDirty = true` | `YamaEngine/Modeling/SculptingTools.cs` | 364 |
| `Bevel` | `MeshEditToolkit` | `static void Bevel(PolygonMesh mesh, float amount, int segments = 1)` | `YamaEngine/Modeling/MeshEditTools.cs` | 917 |
| `BevelEdge` | `MeshEditOperations` | `static BevelResult BevelEdge(EditableMesh mesh, int faceIndex, int edgeStart, int edgeEnd, float amount)` | `YamaEngine/Modeling/MeshEditOperations.cs` | 87 |
| `BindMatrix` | `Bone` | `Matrix4x4 BindMatrix = Matrix4x4.Identity` | `YamaEngine/Modeling/SkinningTools.cs` | 44 |
| `Bone` | `Bone` | `Bone(string name, int index, int parent = -1)` | `YamaEngine/Modeling/SkinningTools.cs` | 55 |
| `BoneIndex` | `WeightPainting` | `int BoneIndex = 0` | `YamaEngine/Modeling/SkinningTools.cs` | 791 |
| `BoneWeights` | `EditableMesh` | `List<MeshBoneWeight> BoneWeights` | `YamaEngine/Modeling/EditableMesh.cs` | 17 |
| `BoolBVH` | `BoolBVH` | `BoolBVH(List<BoolTriData> triangles)` | `YamaEngine/Modeling/BooleanOperations.cs` | 488 |
| `BoolTri` | `BoolTri` | `BoolTri(BoolVert a, BoolVert b, BoolVert c)` | `YamaEngine/Modeling/BooleanOperations.cs` | 127 |
| `BoolVert` | `BoolVert` | `BoolVert(Vector3 pos, Vector3 normal, Vector2 uv)` | `YamaEngine/Modeling/BooleanOperations.cs` | 82 |
| `BooleanProcessor` | `BooleanProcessor` | `BooleanProcessor() : this(BooleanConfig.Default)` | `YamaEngine/Modeling/BooleanOperations.cs` | 935 |
| `BooleanProcessor` | `BooleanProcessor` | `BooleanProcessor(BooleanConfig config)` | `YamaEngine/Modeling/BooleanOperations.cs` | 938 |
| `BoundaryEdgeCount` | `MeshStatistics` | `int BoundaryEdgeCount` | `YamaEngine/Modeling/MeshEditTools.cs` | 1876 |
| `Bridge` | `MeshEditToolkit` | `static void Bridge(PolygonMesh mesh, int[] loopA, int[] loopB, bool flipB = false)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1038 |
| `BridgeEdges` | `MeshEditOperations` | `static BridgeResult BridgeEdges(EditableMesh mesh, int a0, int a1, int b0, int b1)` | `YamaEngine/Modeling/MeshEditOperations.cs` | 157 |
| `BridgeLoops` | `MeshEditOperations` | `static BridgeResult BridgeLoops(EditableMesh mesh, IReadOnlyList<int> loopA, IReadOnlyList<int> loopB)` | `YamaEngine/Modeling/MeshEditOperations.cs` | 174 |
| `Build` | `PolyHalfEdgeStructure` | `static PolyHalfEdgeStructure Build(PolygonMesh mesh)` | `YamaEngine/Modeling/MeshEditTools.cs` | 148 |
| `Build` | `SculptBVH` | `static SculptBVH Build(List<Vector3> positions)` | `YamaEngine/Modeling/SculptingTools.cs` | 220 |
| `BuildAdjacency` | `SculptMesh` | `void BuildAdjacency()` | `YamaEngine/Modeling/SculptingTools.cs` | 415 |
| `BuildBVHFromTris` | `BoolMeshConverter` | `static BoolBVH BuildBVHFromTris(List<BoolTri> tris)` | `YamaEngine/Modeling/BooleanOperations.cs` | 1496 |
| `BuildEdgeFaceMap` | `PolygonMesh` | `Dictionary<(int, int), List<int>> BuildEdgeFaceMap()` | `YamaEngine/Modeling/MeshEditTools.cs` | 496 |
| `BuildEdges` | `EditableMesh` | `List<MeshEdge> BuildEdges()` | `YamaEngine/Modeling/EditableMesh.cs` | 267 |
| `BuildEdges` | `PolygonMesh` | `void BuildEdges()` | `YamaEngine/Modeling/MeshEditTools.cs` | 342 |
| `BuildFromMesh` | `HalfEdgeStructure` | `static HalfEdgeStructure BuildFromMesh(EditableMesh mesh)` | `YamaEngine/Modeling/EditableMesh.cs` | 446 |
| `BuildHalfEdgeStructure` | `EditableMesh` | `HalfEdgeStructure BuildHalfEdgeStructure()` | `YamaEngine/Modeling/EditableMesh.cs` | 305 |
| `BuildIslands` | `UVUnwrapProcessor` | `List<UVIsland> BuildIslands(List<Vector3> vertices, List<(int A, int B, int C)> triangles, HashSet<(int, int)> seams)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 206 |
| `BuildVertexAdjacency` | `EditableMesh` | `List<HashSet<int>> BuildVertexAdjacency()` | `YamaEngine/Modeling/EditableMesh.cs` | 290 |
| `BuildVertexEdgeAdjacency` | `PolygonMesh` | `List<List<int>> BuildVertexEdgeAdjacency()` | `YamaEngine/Modeling/MeshEditTools.cs` | 517 |
| `C` | `BoolTri` | `BoolVert A, B, C` | `YamaEngine/Modeling/BooleanOperations.cs` | 111 |
| `C` | `BoolTriangle` | `BoolVertex A, B, C` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 692 |
| `C` | `Triangle` | `readonly Vector3 C` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 113 |
| `CSGNode` | `CSGNode` | `CSGNode(EditableMesh mesh)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1215 |
| `CSGNode` | `CSGNode` | `CSGNode(CSGNode left, CSGNode right, BooleanOperation op)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1222 |
| `Center` | `SculptBrush` | `Vector3 Center = Vector3.Zero` | `YamaEngine/Modeling/SculptingTools.cs` | 133 |
| `Center` | `SculptBrushSettings` | `Vector3 Center` | `YamaEngine/Modeling/SculptTool.cs` | 132 |
| `Center` | `WeightPainting` | `Vector3 Center = Vector3.Zero` | `YamaEngine/Modeling/SkinningTools.cs` | 782 |
| `Centroid` | `BoolTri` | `Vector3 Centroid` | `YamaEngine/Modeling/BooleanOperations.cs` | 114 |
| `Centroid` | `BoolTriData` | `Vector3 Centroid` | `YamaEngine/Modeling/BooleanOperations.cs` | 151 |
| `Centroid` | `BoolTriangle` | `Vector3 Centroid` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 695 |
| `ClassifyTriangles` | `BoolRaycaster` | `static TriClassification[] ClassifyTriangles(List<BoolTri> triangles, BoolBVH otherBVH)` | `YamaEngine/Modeling/BooleanOperations.cs` | 826 |
| `Clear` | `SculptMask` | `void Clear()` | `YamaEngine/Modeling/SculptTool.cs` | 170 |
| `ClearSelection` | `EditableMesh` | `void ClearSelection()` | `YamaEngine/Modeling/EditableMesh.cs` | 176 |
| `ClearSelection` | `PolygonMesh` | `void ClearSelection()` | `YamaEngine/Modeling/MeshEditTools.cs` | 432 |
| `ClipPolygonAgainstPlane` | `TriangleClipper` | `static List<Vector3> ClipPolygonAgainstPlane(List<Vector3> polygon, Vector4 plane)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 560 |
| `ClipTriangleAgainstPlane` | `TriangleClipper` | `static List<Vector3> ClipTriangleAgainstPlane(Vector3 v0, Vector3 v1, Vector3 v2, Vector4 plane)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 551 |
| `ClosestPointOnTriangle` | `BooleanMath` | `static Vector3 ClosestPointOnTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 191 |
| `Color` | `MeshVertex` | `Vector4 Color` | `YamaEngine/Modeling/MeshEditTools.cs` | 37 |
| `Colors` | `EditableMesh` | `List<Vector4> Colors` | `YamaEngine/Modeling/EditableMesh.cs` | 15 |
| `Combine` | `CSGNode` | `static CSGNode Combine(CSGNode left, CSGNode right, BooleanOperation op)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1249 |
| `Component` | `BooleanMath` | `static float Component(Vector3 v, int i)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 254 |
| `Compute` | `MeshStatistics` | `static MeshStatistics Compute(PolygonMesh mesh)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1879 |
| `Compute` | `UVQualityMetrics` | `static UVQualityMetrics Compute(List<Vector3> positions, List<Vector2> uvs, List<(int A, int B, int C)> triangles)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 1081 |
| `ComputeBindMatrices` | `SkeletonRig` | `void ComputeBindMatrices()` | `YamaEngine/Modeling/SkinningTools.cs` | 111 |
| `ComputeFaceCentroid` | `MeshEditToolkit` | `static Vector3 ComputeFaceCentroid(PolygonMesh mesh, PolyFace face)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1704 |
| `ComputeFaceNormal` | `MeshEditToolkit` | `static Vector3 ComputeFaceNormal(PolygonMesh mesh, PolyFace face)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1688 |
| `ComputeIntersection` | `TriangleTriangleIntersection` | `static IntersectionResult ComputeIntersection(Vector3 a0, Vector3 a1, Vector3 a2,` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 322 |
| `Contains` | `MaxRectsPacker` | `bool Contains(in Rect other)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 810 |
| `Contains` | `PointInMeshTest` | `static bool Contains(EditableMesh mesh, Vector3 point)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 608 |
| `Contains` | `PolyEdge` | `readonly bool Contains(int v)` | `YamaEngine/Modeling/MeshEditTools.cs` | 76 |
| `Contains` | `struct` | `bool Contains(int vertex)` | `YamaEngine/Modeling/EditableMesh.cs` | 419 |
| `Create` | `BoolTriData` | `static BoolTriData Create(int sourceIndex, Vector3 v0, Vector3 v1, Vector3 v2)` | `YamaEngine/Modeling/BooleanOperations.cs` | 154 |
| `CreateCube` | `EditableMesh` | `static EditableMesh CreateCube(string name = "EditableCube", float size = 1f)` | `YamaEngine/Modeling/EditableMesh.cs` | 33 |
| `CurrentLevel` | `Multiresolution` | `int CurrentLevel = 0` | `YamaEngine/Modeling/SculptingTools.cs` | 621 |
| `DedupPoints` | `BoolMathUtil` | `static void DedupPoints(List<Vector3> pts, float eps)` | `YamaEngine/Modeling/BooleanOperations.cs` | 313 |
| `Default` | `BooleanConfig` | `static BooleanConfig Default` | `YamaEngine/Modeling/BooleanOperations.cs` | 864 |
| `Default` | `MeshBooleanSettings` | `static MeshBooleanSettings Default` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 87 |
| `Delete` | `MeshEditToolkit` | `static void Delete(PolygonMesh mesh)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1475 |
| `DeselectFace` | `EditableMesh` | `void DeselectFace(int index)` | `YamaEngine/Modeling/EditableMesh.cs` | 173 |
| `DeselectVertex` | `EditableMesh` | `void DeselectVertex(int index)` | `YamaEngine/Modeling/EditableMesh.cs` | 170 |
| `DetectSeams` | `UVUnwrapProcessor` | `HashSet<(int, int)> DetectSeams(List<Vector3> vertices, List<(int A, int B, int C)> triangles)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 166 |
| `Direction` | `Bone` | `Vector3 Direction` | `YamaEngine/Modeling/SkinningTools.cs` | 63 |
| `Direction` | `Ray` | `readonly Vector3 Direction` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 98 |
| `Direction` | `SculptBrushSettings` | `Vector3 Direction` | `YamaEngine/Modeling/SculptTool.cs` | 133 |
| `DirectionOrDefault` | `SculptBrushSettings` | `Vector3 DirectionOrDefault(Vector3 fallback)` | `YamaEngine/Modeling/SculptTool.cs` | 145 |
| `DirectionOrNormal` | `SculptBrushSettings` | `Vector3 DirectionOrNormal(Vector3 normal)` | `YamaEngine/Modeling/SculptTool.cs` | 150 |
| `Distortion` | `UVQualityMetrics` | `float Distortion` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 1061 |
| `DragDirection` | `SculptBrush` | `Vector3 DragDirection = Vector3.Zero` | `YamaEngine/Modeling/SculptingTools.cs` | 154 |
| `Duplicate` | `MeshEditToolkit` | `static void Duplicate(PolygonMesh mesh)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1607 |
| `DynamicTopo` | `SculptMesh` | `DynamicTopology DynamicTopo` | `YamaEngine/Modeling/SculptingTools.cs` | 358 |
| `DynamicTopology` | `DynamicTopology` | `DynamicTopology(SculptMesh mesh)` | `YamaEngine/Modeling/SculptingTools.cs` | 504 |
| `Edge` | `PolyHalfEdge` | `int Edge = -1;   // 对应的无向边索引` | `YamaEngine/Modeling/MeshEditTools.cs` | 132 |
| `EdgeCount` | `MeshStatistics` | `int EdgeCount` | `YamaEngine/Modeling/MeshEditTools.cs` | 1870 |
| `EdgeIndices` | `PolyFace` | `int[] EdgeIndices` | `YamaEngine/Modeling/MeshEditTools.cs` | 88 |
| `EdgeToHalfEdges` | `HalfEdgeStructure` | `Dictionary<(int, int), (int, int)> EdgeToHalfEdges` | `YamaEngine/Modeling/EditableMesh.cs` | 441 |
| `Empty` | `SculptStrokeResult` | `static SculptStrokeResult Empty` | `YamaEngine/Modeling/SculptingTools.cs` | 1001 |
| `Empty` | `struct` | `static SculptResult Empty` | `YamaEngine/Modeling/SculptTool.cs` | 196 |
| `Enabled` | `DynamicTopology` | `bool Enabled = false` | `YamaEngine/Modeling/SculptingTools.cs` | 502 |
| `Epsilon` | `BoolMathUtil` | `const float Epsilon = 1e-6f` | `YamaEngine/Modeling/BooleanOperations.cs` | 184 |
| `Epsilon` | `BooleanConfig` | `float Epsilon = 1e-6f` | `YamaEngine/Modeling/BooleanOperations.cs` | 849 |
| `Epsilon` | `BooleanMath` | `const float Epsilon = 1e-6f` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 132 |
| `Evaluate` | `BrushFalloffCurve` | `static float Evaluate(float x, BrushFalloff type)` | `YamaEngine/Modeling/SculptingTools.cs` | 92 |
| `Evaluate` | `CSGNode` | `EditableMesh Evaluate()` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1233 |
| `Execute` | `BooleanProcessor` | `BooleanResult Execute(EditableMesh meshA, EditableMesh meshB, MeshBooleanOp op)` | `YamaEngine/Modeling/BooleanOperations.cs` | 949 |
| `Execute` | `BooleanProcessor` | `BooleanResult Execute(EditableMesh meshA, EditableMesh meshB,` | `YamaEngine/Modeling/BooleanOperations.cs` | 957 |
| `Execute` | `MeshBoolean` | `static EditableMesh Execute(EditableMesh meshA, EditableMesh meshB, BooleanOperation op)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 946 |
| `Execute` | `MeshBoolean` | `static EditableMesh Execute(EditableMesh meshA, EditableMesh meshB,` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 952 |
| `Extrude` | `MeshEditToolkit` | `static void Extrude(PolygonMesh mesh, float offset)` | `YamaEngine/Modeling/MeshEditTools.cs` | 721 |
| `ExtrudeFace` | `MeshEditOperations` | `static ExtrudeResult ExtrudeFace(EditableMesh mesh, int faceIndex, float distance)` | `YamaEngine/Modeling/MeshEditOperations.cs` | 18 |
| `ExtrudeFaces` | `MeshEditToolkit` | `static void ExtrudeFaces(PolygonMesh mesh, float offset)` | `YamaEngine/Modeling/MeshEditTools.cs` | 774 |
| `Face` | `HalfEdge` | `int Face` | `YamaEngine/Modeling/EditableMesh.cs` | 554 |
| `FaceCount` | `MeshStatistics` | `int FaceCount` | `YamaEngine/Modeling/MeshEditTools.cs` | 1871 |
| `FaceNormal` | `BoolTri` | `Vector3 FaceNormal` | `YamaEngine/Modeling/BooleanOperations.cs` | 117 |
| `FaceToHalfEdge` | `HalfEdgeStructure` | `Dictionary<int, int> FaceToHalfEdge` | `YamaEngine/Modeling/EditableMesh.cs` | 439 |
| `FaceToHalfEdge` | `PolyHalfEdgeStructure` | `Dictionary<int, int> FaceToHalfEdge` | `YamaEngine/Modeling/MeshEditTools.cs` | 143 |
| `Faces` | `EditableMesh` | `List<MeshFace> Faces` | `YamaEngine/Modeling/EditableMesh.cs` | 16 |
| `Faces` | `MeshChart` | `List<int> Faces` | `YamaEngine/Modeling/UVUnwrapper.cs` | 527 |
| `Falloff` | `SculptBrush` | `BrushFalloff Falloff = BrushFalloff.Smooth` | `YamaEngine/Modeling/SculptingTools.cs` | 142 |
| `Falloff` | `SculptBrushSettings` | `SculptFalloff Falloff` | `YamaEngine/Modeling/SculptTool.cs` | 136 |
| `Falloff` | `WeightPainting` | `BrushFalloff Falloff = BrushFalloff.Smooth` | `YamaEngine/Modeling/SkinningTools.cs` | 797 |
| `FindBoundaryEdges` | `EditableMesh` | `List<MeshEdge> FindBoundaryEdges()` | `YamaEngine/Modeling/EditableMesh.cs` | 311 |
| `FindEdge` | `PolygonMesh` | `int FindEdge(int v0, int v1)` | `YamaEngine/Modeling/MeshEditTools.cs` | 418 |
| `FindExcessiveInfluences` | `SkinningValidator` | `static List<int> FindExcessiveInfluences(SkinWeights weights, int maxInfluences = 4)` | `YamaEngine/Modeling/SkinningTools.cs` | 987 |
| `FindIntersection` | `BoolTriIntersection` | `static bool FindIntersection(Vector3 a0, Vector3 a1, Vector3 a2,` | `YamaEngine/Modeling/BooleanOperations.cs` | 363 |
| `FindIsolatedVertices` | `MeshValidator` | `static List<int> FindIsolatedVertices(PolygonMesh mesh)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1787 |
| `FindMissingWeights` | `SkinningValidator` | `static List<int> FindMissingWeights(SkinWeights weights, int vertexCount)` | `YamaEngine/Modeling/SkinningTools.cs` | 975 |
| `FindNonManifoldEdges` | `MeshValidator` | `static List<(int V0, int V1, int FaceCount)> FindNonManifoldEdges(PolygonMesh mesh)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1845 |
| `FindOverlappingVertices` | `MeshValidator` | `static List<(int, int)> FindOverlappingVertices(PolygonMesh mesh, float threshold)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1802 |
| `FindUnnormalizedWeights` | `SkinningValidator` | `static List<int> FindUnnormalizedWeights(SkinWeights weights, int vertexCount, float tolerance = 0.01f)` | `YamaEngine/Modeling/SkinningTools.cs` | 999 |
| `FlattenIsland` | `UVUnwrapProcessor` | `void FlattenIsland(UVIsland island, List<Vector3> vertices, List<(int A, int B, int C)> triangles)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 263 |
| `FlipNormals` | `MeshEditToolkit` | `static void FlipNormals(PolygonMesh mesh)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1654 |
| `FromEditableMesh` | `PolygonMesh` | `static PolygonMesh FromEditableMesh(EditableMesh mesh)` | `YamaEngine/Modeling/MeshEditTools.cs` | 289 |
| `FromEditableMesh` | `SculptMesh` | `static SculptMesh FromEditableMesh(EditableMesh mesh)` | `YamaEngine/Modeling/SculptingTools.cs` | 377 |
| `GenerateSkeleton` | `AutoRigger` | `static SkeletonRig GenerateSkeleton(List<Vector3> positions, List<(int A, int B, int C)> triangles)` | `YamaEngine/Modeling/SkinningTools.cs` | 285 |
| `GeometryEpsilon` | `MeshBooleanSettings` | `float GeometryEpsilon = 1e-6f` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 84 |
| `GetBounds` | `BoolBVH` | `(Vector3 Min, Vector3 Max) GetBounds()` | `YamaEngine/Modeling/BooleanOperations.cs` | 624 |
| `GetComponent` | `BoolMathUtil` | `static float GetComponent(Vector3 v, int i)` | `YamaEngine/Modeling/BooleanOperations.cs` | 299 |
| `GetEffectiveNormal` | `SculptBrush` | `Vector3 GetEffectiveNormal(Vector3 fallback)` | `YamaEngine/Modeling/SculptingTools.cs` | 190 |
| `GetEffectiveSelectedVertices` | `PolygonMesh` | `HashSet<int> GetEffectiveSelectedVertices()` | `YamaEngine/Modeling/MeshEditTools.cs` | 480 |
| `GetFaceHalfEdges` | `HalfEdgeStructure` | `List<int> GetFaceHalfEdges(int faceIndex)` | `YamaEngine/Modeling/EditableMesh.cs` | 527 |
| `GetInfluenceCount` | `SkinWeights` | `int GetInfluenceCount(int vertex)` | `YamaEngine/Modeling/SkinningTools.cs` | 236 |
| `GetInfluencingBones` | `SkinWeights` | `List<int> GetInfluencingBones(int vertex)` | `YamaEngine/Modeling/SkinningTools.cs` | 230 |
| `GetMask` | `SculptMesh` | `float GetMask(int index)` | `YamaEngine/Modeling/SculptingTools.cs` | 477 |
| `GetSegmentMidpoints` | `MeshBooleanDebugger` | `List<Vector3> GetSegmentMidpoints()` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1350 |
| `GetSelectedEdges` | `PolygonMesh` | `List<int> GetSelectedEdges()` | `YamaEngine/Modeling/MeshEditTools.cs` | 463 |
| `GetSelectedFaces` | `PolygonMesh` | `List<int> GetSelectedFaces()` | `YamaEngine/Modeling/MeshEditTools.cs` | 471 |
| `GetSelectedVertices` | `PolygonMesh` | `List<int> GetSelectedVertices()` | `YamaEngine/Modeling/MeshEditTools.cs` | 455 |
| `GetSelectionBounds` | `EditableMesh` | `(Vector3 Min, Vector3 Max) GetSelectionBounds()` | `YamaEngine/Modeling/EditableMesh.cs` | 201 |
| `GetSymmetryCenters` | `SculptBrush` | `List<Vector3> GetSymmetryCenters()` | `YamaEngine/Modeling/SculptingTools.cs` | 169 |
| `GetTotalWeight` | `SkinWeights` | `float GetTotalWeight(int vertex)` | `YamaEngine/Modeling/SkinningTools.cs` | 242 |
| `GetUV` | `UVIsland` | `Vector2 GetUV(int vertexIndex)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 74 |
| `GetVertexBoundaryEdges` | `PolyHalfEdgeStructure` | `List<(int V0, int V1)> GetVertexBoundaryEdges(int vertex)` | `YamaEngine/Modeling/MeshEditTools.cs` | 250 |
| `GetVertexFaces` | `PolyHalfEdgeStructure` | `List<int> GetVertexFaces(int vertex)` | `YamaEngine/Modeling/MeshEditTools.cs` | 231 |
| `GetVertexNeighbors` | `HalfEdgeStructure` | `List<int> GetVertexNeighbors(int vertex)` | `YamaEngine/Modeling/EditableMesh.cs` | 506 |
| `GetVertexNeighbors` | `PolyHalfEdgeStructure` | `List<int> GetVertexNeighbors(int vertex)` | `YamaEngine/Modeling/MeshEditTools.cs` | 217 |
| `GetWeight` | `SculptMask` | `float GetWeight(int vertexIndex)` | `YamaEngine/Modeling/SculptTool.cs` | 165 |
| `GetWeight` | `SkinWeights` | `float GetWeight(int vertex, int bone)` | `YamaEngine/Modeling/SkinningTools.cs` | 190 |
| `GetWeightColor` | `WeightPainting` | `static Vector4 GetWeightColor(float weight)` | `YamaEngine/Modeling/SkinningTools.cs` | 924 |
| `GetWorldHead` | `SkeletonRig` | `Vector3 GetWorldHead(int boneIdx)` | `YamaEngine/Modeling/SkinningTools.cs` | 160 |
| `GetWorldMatrix` | `SkeletonRig` | `Matrix4x4 GetWorldMatrix(int boneIdx)` | `YamaEngine/Modeling/SkinningTools.cs` | 149 |
| `GetWorldTail` | `SkeletonRig` | `Vector3 GetWorldTail(int boneIdx)` | `YamaEngine/Modeling/SkinningTools.cs` | 166 |
| `Guid` | `EditableMesh` | `string Guid` | `YamaEngine/Modeling/EditableMesh.cs` | 10 |
| `HalfEdges` | `HalfEdgeStructure` | `List<HalfEdge> HalfEdges` | `YamaEngine/Modeling/EditableMesh.cs` | 435 |
| `HalfEdges` | `PolyHalfEdgeStructure` | `List<PolyHalfEdge> HalfEdges` | `YamaEngine/Modeling/MeshEditTools.cs` | 141 |
| `HeadPosition` | `Bone` | `Vector3 HeadPosition` | `YamaEngine/Modeling/SkinningTools.cs` | 47 |
| `HeatmapWeights` | `AutoRigger` | `static SkinWeights HeatmapWeights(` | `YamaEngine/Modeling/SkinningTools.cs` | 420 |
| `Height` | `MaxRectsPacker` | `float Height` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 798 |
| `Height` | `UVIsland` | `float Height` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 85 |
| `Index` | `Bone` | `int Index` | `YamaEngine/Modeling/SkinningTools.cs` | 38 |
| `Indices` | `struct` | `IReadOnlyList<int> Indices` | `YamaEngine/Modeling/EditableMesh.cs` | 410 |
| `Init` | `SkinWeights` | `void Init(int vertexCount)` | `YamaEngine/Modeling/SkinningTools.cs` | 183 |
| `InitBaseLevel` | `Multiresolution` | `void InitBaseLevel()` | `YamaEngine/Modeling/SculptingTools.cs` | 629 |
| `Insert` | `MaxRectsPacker` | `Vector2? Insert(float width, float height)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 723 |
| `Inset` | `MeshEditToolkit` | `static void Inset(PolygonMesh mesh, float factor)` | `YamaEngine/Modeling/MeshEditTools.cs` | 849 |
| `InsetFace` | `MeshEditOperations` | `static InsetResult InsetFace(EditableMesh mesh, int faceIndex, float factor)` | `YamaEngine/Modeling/MeshEditOperations.cs` | 54 |
| `Interpolate` | `BoolVertex` | `static BoolVertex Interpolate(BoolVertex a, BoolVertex b, float t)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 675 |
| `Intersect` | `BoolTriIntersection` | `static bool Intersect(Vector3 a0, Vector3 a1, Vector3 a2,` | `YamaEngine/Modeling/BooleanOperations.cs` | 349 |
| `Intersect` | `TriangleTriangleIntersection` | `static bool Intersect(Vector3 a0, Vector3 a1, Vector3 a2,` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 311 |
| `IntersectingPairs` | `MeshBooleanDebugger` | `List<(int FaceA, int FaceB)> IntersectingPairs` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1269 |
| `IntersectionPairs` | `BooleanResult` | `int IntersectionPairs` | `YamaEngine/Modeling/BooleanOperations.cs` | 892 |
| `IntersectionPoints` | `MeshBooleanDebugger` | `List<Vector3> IntersectionPoints` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1263 |
| `IntersectionResult` | `IntersectionResult` | `IntersectionResult(bool intersects, Vector3 p1, Vector3 p2, bool isSegment)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 287 |
| `IntersectionSegments` | `MeshBooleanDebugger` | `List<(Vector3 Start, Vector3 End)> IntersectionSegments` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1266 |
| `Intersects` | `IntersectionResult` | `readonly bool Intersects` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 279 |
| `Intersects` | `MaxRectsPacker` | `bool Intersects(in Rect other)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 805 |
| `InvertVertexSelection` | `EditableMesh` | `void InvertVertexSelection()` | `YamaEngine/Modeling/EditableMesh.cs` | 191 |
| `IsBoundaryEdge` | `HalfEdgeStructure` | `bool IsBoundaryEdge(int halfEdgeIndex)` | `YamaEngine/Modeling/EditableMesh.cs` | 541 |
| `IsBoundaryVertex` | `PolyHalfEdgeStructure` | `bool IsBoundaryVertex(int vertex)` | `YamaEngine/Modeling/MeshEditTools.cs` | 241 |
| `IsInside` | `BoolRaycaster` | `static bool IsInside(Vector3 point, BoolBVH bvh)` | `YamaEngine/Modeling/BooleanOperations.cs` | 792 |
| `IsLeaf` | `BoolBVHNode` | `bool IsLeaf` | `YamaEngine/Modeling/BooleanOperations.cs` | 466 |
| `IsLeaf` | `CSGNode` | `bool IsLeaf` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1212 |
| `IsLeaf` | `SculptBVHNode` | `bool IsLeaf` | `YamaEngine/Modeling/SculptingTools.cs` | 208 |
| `IsManifold` | `MeshValidator` | `static bool IsManifold(PolygonMesh mesh)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1775 |
| `IsPointInsideMesh` | `AutoRigger` | `static bool IsPointInsideMesh(Vector3 point, List<Vector3> positions, List<(int A, int B, int C)> triangles)` | `YamaEngine/Modeling/SkinningTools.cs` | 717 |
| `IsQuad` | `PolyFace` | `bool IsQuad` | `YamaEngine/Modeling/MeshEditTools.cs` | 110 |
| `IsSegment` | `IntersectionResult` | `readonly bool IsSegment` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 285 |
| `IsTriangle` | `PolyFace` | `bool IsTriangle` | `YamaEngine/Modeling/MeshEditTools.cs` | 109 |
| `IsValidFor` | `struct` | `bool IsValidFor(int vertexCount)` | `YamaEngine/Modeling/EditableMesh.cs` | 404 |
| `IsolatedVertexCount` | `MeshStatistics` | `int IsolatedVertexCount` | `YamaEngine/Modeling/MeshEditTools.cs` | 1877 |
| `Knife` | `MeshEditToolkit` | `static void Knife(PolygonMesh mesh, Vector3 planePoint, Vector3 planeNormal)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1191 |
| `LayerHeight` | `SculptBrush` | `float LayerHeight = 0.1f` | `YamaEngine/Modeling/SculptingTools.cs` | 157 |
| `Leaf` | `CSGNode` | `static CSGNode Leaf(EditableMesh mesh)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1246 |
| `LeafMesh` | `CSGNode` | `EditableMesh? LeafMesh` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1200 |
| `Left` | `BoolBVHNode` | `BoolBVHNode? Left` | `YamaEngine/Modeling/BooleanOperations.cs` | 460 |
| `Left` | `CSGNode` | `CSGNode? Left` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1203 |
| `Left` | `SculptBVHNode` | `SculptBVHNode Left` | `YamaEngine/Modeling/SculptingTools.cs` | 205 |
| `Length` | `Bone` | `float Length` | `YamaEngine/Modeling/SkinningTools.cs` | 73 |
| `Length` | `struct` | `float Length(IReadOnlyList<Vector3> vertices)` | `YamaEngine/Modeling/EditableMesh.cs` | 423 |
| `Lerp` | `BoolVert` | `static BoolVert Lerp(BoolVert a, BoolVert b, float t)` | `YamaEngine/Modeling/BooleanOperations.cs` | 90 |
| `LoopCut` | `MeshEditOperations` | `static LoopCutResult LoopCut(EditableMesh mesh, int faceIndexA, int faceIndexB, int sharedStart, int sharedEnd, float t = 0.5f)` | `YamaEngine/Modeling/MeshEditOperations.cs` | 129 |
| `LoopCut` | `MeshEditToolkit` | `static void LoopCut(PolygonMesh mesh, int startEdgeIndex, float t = 0.5f)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1277 |
| `MarkSeamBySharpAngle` | `UVUnwrapper` | `static IReadOnlyList<int> MarkSeamBySharpAngle(EditableMesh mesh, float angleDegrees)` | `YamaEngine/Modeling/UVUnwrapper.cs` | 87 |
| `Mask` | `SculptBrushSettings` | `SculptMask? Mask` | `YamaEngine/Modeling/SculptTool.cs` | 137 |
| `MaterialID` | `PolyFace` | `int MaterialID` | `YamaEngine/Modeling/MeshEditTools.cs` | 89 |
| `Max` | `BoolTriData` | `Vector3 Min, Max` | `YamaEngine/Modeling/BooleanOperations.cs` | 148 |
| `Max` | `MeshSplitter` | `Vector3 Min, Max` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 804 |
| `Max` | `SculptBVHNode` | `Vector3 Max` | `YamaEngine/Modeling/SculptingTools.cs` | 204 |
| `MaxBVHDepth` | `BooleanConfig` | `int MaxBVHDepth = 64` | `YamaEngine/Modeling/BooleanOperations.cs` | 861 |
| `MaxDisplacement` | `SculptStrokeResult` | `float MaxDisplacement` | `YamaEngine/Modeling/SculptingTools.cs` | 992 |
| `MaxDistortion` | `UVQualityMetrics` | `float MaxDistortion` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 1064 |
| `MaxEdgeLength` | `DynamicTopology` | `float MaxEdgeLength = 0.05f` | `YamaEngine/Modeling/SculptingTools.cs` | 496 |
| `MaxLevel` | `Multiresolution` | `int MaxLevel` | `YamaEngine/Modeling/SculptingTools.cs` | 624 |
| `MaxRectsPacker` | `MaxRectsPacker` | `MaxRectsPacker(float width, float height, float margin = 0f)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 714 |
| `MaxStretch` | `UVQualityMetrics` | `float MaxStretch` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 1058 |
| `Merge` | `MeshEditToolkit` | `static void Merge(PolygonMesh mesh)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1068 |
| `MergeDuplicateVertices` | `EditableMesh` | `int MergeDuplicateVertices(float threshold = 0.0001f)` | `YamaEngine/Modeling/EditableMesh.cs` | 338 |
| `MergeVertices` | `BooleanConfig` | `bool MergeVertices = true` | `YamaEngine/Modeling/BooleanOperations.cs` | 858 |
| `MergeVertices` | `MeshEditOperations` | `static MergeVerticesResult MergeVertices(EditableMesh mesh, IReadOnlyList<int> vertexIndices, Vector3? targetPosition = null)` | `YamaEngine/Modeling/MeshEditOperations.cs` | 207 |
| `MeshVertex` | `MeshVertex` | `MeshVertex(Vector3 position)` | `YamaEngine/Modeling/MeshEditTools.cs` | 40 |
| `MeshVertex` | `MeshVertex` | `MeshVertex(Vector3 position, Vector3 normal, Vector2 uv)` | `YamaEngine/Modeling/MeshEditTools.cs` | 49 |
| `Min` | `SculptBVHNode` | `Vector3 Min` | `YamaEngine/Modeling/SculptingTools.cs` | 203 |
| `MinEdgeLength` | `DynamicTopology` | `float MinEdgeLength = 0.01f` | `YamaEngine/Modeling/SculptingTools.cs` | 499 |
| `Mode` | `PolygonMesh` | `SelectionMode Mode = SelectionMode.Vertex` | `YamaEngine/Modeling/MeshEditTools.cs` | 282 |
| `Mode` | `WeightPainting` | `WeightBrushMode Mode = WeightBrushMode.Add` | `YamaEngine/Modeling/SkinningTools.cs` | 794 |
| `Multires` | `SculptMesh` | `Multiresolution Multires` | `YamaEngine/Modeling/SculptingTools.cs` | 361 |
| `Multiresolution` | `Multiresolution` | `Multiresolution(SculptMesh mesh)` | `YamaEngine/Modeling/SculptingTools.cs` | 626 |
| `Name` | `Bone` | `string Name` | `YamaEngine/Modeling/SkinningTools.cs` | 32 |
| `Name` | `EditableMesh` | `string Name` | `YamaEngine/Modeling/EditableMesh.cs` | 11 |
| `Name` | `PolygonMesh` | `string Name = "PolygonMesh"` | `YamaEngine/Modeling/MeshEditTools.cs` | 278 |
| `Next` | `HalfEdge` | `int Next = -1` | `YamaEngine/Modeling/EditableMesh.cs` | 558 |
| `Next` | `PolyHalfEdge` | `int Next = -1;   // 同面内下一条半边` | `YamaEngine/Modeling/MeshEditTools.cs` | 130 |
| `NgonCount` | `MeshStatistics` | `int NgonCount` | `YamaEngine/Modeling/MeshEditTools.cs` | 1874 |
| `Normal` | `BoolVert` | `Vector3 Normal` | `YamaEngine/Modeling/BooleanOperations.cs` | 79 |
| `Normal` | `BoolVertex` | `Vector3 Normal` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 672 |
| `Normal` | `MeshVertex` | `Vector3 Normal` | `YamaEngine/Modeling/MeshEditTools.cs` | 35 |
| `NormalizeAll` | `SkinWeights` | `void NormalizeAll()` | `YamaEngine/Modeling/SkinningTools.cs` | 223 |
| `NormalizeAllIslands` | `UVUnwrapProcessor` | `void NormalizeAllIslands(List<UVIsland> islands)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 530 |
| `NormalizeIslandUVs` | `UVUnwrapProcessor` | `void NormalizeIslandUVs(UVIsland island)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 506 |
| `NormalizeToLocal` | `UVIsland` | `void NormalizeToLocal()` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 91 |
| `NormalizeVertex` | `SkinWeights` | `void NormalizeVertex(int vertex)` | `YamaEngine/Modeling/SkinningTools.cs` | 210 |
| `Normals` | `EditableMesh` | `List<Vector3> Normals` | `YamaEngine/Modeling/EditableMesh.cs` | 13 |
| `Operation` | `BooleanResult` | `MeshBooleanOp Operation` | `YamaEngine/Modeling/BooleanOperations.cs` | 907 |
| `Operation` | `CSGNode` | `BooleanOperation Operation` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1209 |
| `Origin` | `Ray` | `readonly Vector3 Origin` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 97 |
| `OriginalTrianglesA` | `BooleanResult` | `int OriginalTrianglesA` | `YamaEngine/Modeling/BooleanOperations.cs` | 880 |
| `OriginalTrianglesB` | `BooleanResult` | `int OriginalTrianglesB` | `YamaEngine/Modeling/BooleanOperations.cs` | 883 |
| `Other` | `PolyEdge` | `readonly int Other(int v)` | `YamaEngine/Modeling/MeshEditTools.cs` | 77 |
| `Other` | `struct` | `int Other(int vertex)` | `YamaEngine/Modeling/EditableMesh.cs` | 421 |
| `OverrideNormal` | `SculptBrush` | `Vector3 OverrideNormal = Vector3.Zero` | `YamaEngine/Modeling/SculptingTools.cs` | 160 |
| `PackIslands` | `UVUnwrapProcessor` | `void PackIslands(List<UVIsland> islands, float uvArea = 1f)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 461 |
| `PackingMargin` | `UVUnwrapProcessor` | `float PackingMargin = 0.01f` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 153 |
| `Parent` | `Bone` | `int Parent = -1` | `YamaEngine/Modeling/SkinningTools.cs` | 35 |
| `PinUV` | `UVTools` | `static HashSet<int> PinUV(HashSet<int> existing, IEnumerable<int> toPin)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 899 |
| `Plane` | `BoolTriData` | `Vector4 Plane` | `YamaEngine/Modeling/BooleanOperations.cs` | 145 |
| `Plane` | `MeshSplitter` | `Vector4 Plane` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 803 |
| `PlaneFromTriangle` | `BoolMathUtil` | `static Vector4 PlaneFromTriangle(Vector3 a, Vector3 b, Vector3 c)` | `YamaEngine/Modeling/BooleanOperations.cs` | 191 |
| `PlaneFromTriangle` | `BooleanMath` | `static Vector4 PlaneFromTriangle(Vector3 a, Vector3 b, Vector3 c)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 139 |
| `Point1` | `IntersectionResult` | `readonly Vector3 Point1` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 281 |
| `Point2` | `IntersectionResult` | `readonly Vector3 Point2` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 283 |
| `PointToSegmentDistance` | `AutoRigger` | `static float PointToSegmentDistance(Vector3 point, Vector3 segStart, Vector3 segEnd)` | `YamaEngine/Modeling/SkinningTools.cs` | 705 |
| `PolyEdge` | `PolyEdge` | `PolyEdge(int v0, int v1)` | `YamaEngine/Modeling/MeshEditTools.cs` | 69 |
| `PolyFace` | `PolyFace` | `PolyFace()` | `YamaEngine/Modeling/MeshEditTools.cs` | 92 |
| `PolyFace` | `PolyFace` | `PolyFace(params int[] vertexIndices)` | `YamaEngine/Modeling/MeshEditTools.cs` | 100 |
| `Position` | `BoolVert` | `Vector3 Position` | `YamaEngine/Modeling/BooleanOperations.cs` | 78 |
| `Position` | `BoolVertex` | `Vector3 Position` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 671 |
| `Position` | `MeshVertex` | `Vector3 Position` | `YamaEngine/Modeling/MeshEditTools.cs` | 34 |
| `ProjectBox` | `UVUnwrapper` | `static void ProjectBox(EditableMesh mesh)` | `YamaEngine/Modeling/UVUnwrapper.cs` | 33 |
| `ProjectPlanar` | `UVUnwrapper` | `static void ProjectPlanar(EditableMesh mesh, UvProjectionAxis axis = UvProjectionAxis.Y)` | `YamaEngine/Modeling/UVUnwrapper.cs` | 14 |
| `ProjectSpherical` | `UVUnwrapper` | `static void ProjectSpherical(EditableMesh mesh)` | `YamaEngine/Modeling/UVUnwrapper.cs` | 62 |
| `ProjectToPlane` | `BoolMathUtil` | `static Vector3 ProjectToPlane(Vector3 p, Vector4 plane)` | `YamaEngine/Modeling/BooleanOperations.cs` | 305 |
| `ProjectToPlane` | `BooleanMath` | `static Vector3 ProjectToPlane(Vector3 p, Vector4 plane)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 260 |
| `ProjectUV` | `UVTools` | `static List<Vector2> ProjectUV(List<Vector3> positions, List<(int A, int B, int C)> triangles,` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 923 |
| `QuadCount` | `MeshStatistics` | `int QuadCount` | `YamaEngine/Modeling/MeshEditTools.cs` | 1873 |
| `QuadRatio` | `MeshStatistics` | `float QuadRatio` | `YamaEngine/Modeling/MeshEditTools.cs` | 1875 |
| `QueryOverlap` | `BoolBVH` | `List<int> QueryOverlap(Vector3 queryMin, Vector3 queryMax)` | `YamaEngine/Modeling/BooleanOperations.cs` | 552 |
| `QuerySphere` | `SculptBVH` | `List<int> QuerySphere(Vector3 center, float radius)` | `YamaEngine/Modeling/SculptingTools.cs` | 278 |
| `Radius` | `SculptBrush` | `float Radius = 0.5f` | `YamaEngine/Modeling/SculptingTools.cs` | 136 |
| `Radius` | `SculptBrushSettings` | `float Radius` | `YamaEngine/Modeling/SculptTool.cs` | 134 |
| `Radius` | `WeightPainting` | `float Radius = 0.5f` | `YamaEngine/Modeling/SkinningTools.cs` | 785 |
| `Ray` | `Ray` | `Ray(Vector3 origin, Vector3 direction)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 100 |
| `RayAABBIntersect` | `BoolMathUtil` | `static bool RayAABBIntersect(Vector3 origin, Vector3 invDir,` | `YamaEngine/Modeling/BooleanOperations.cs` | 270 |
| `RayCast` | `BoolBVH` | `List<(int TriIndex, float T)> RayCast(Vector3 origin, Vector3 dir)` | `YamaEngine/Modeling/BooleanOperations.cs` | 579 |
| `RayTriangleIntersect` | `BoolMathUtil` | `static bool RayTriangleIntersect(Vector3 origin, Vector3 dir,` | `YamaEngine/Modeling/BooleanOperations.cs` | 211 |
| `RayTriangleIntersect` | `BooleanMath` | `static bool RayTriangleIntersect(Vector3 rayOrigin, Vector3 rayDir,` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 164 |
| `Read` | `EditableMesh` | `static EditableMesh Read(string path)` | `YamaEngine/Modeling/EditableMesh.cs` | 117 |
| `RebuildBVH` | `SculptMesh` | `void RebuildBVH()` | `YamaEngine/Modeling/SculptingTools.cs` | 430 |
| `RecalculateNormals` | `BooleanConfig` | `bool RecalculateNormals = true` | `YamaEngine/Modeling/BooleanOperations.cs` | 855 |
| `RecalculateNormals` | `EditableMesh` | `void RecalculateNormals()` | `YamaEngine/Modeling/EditableMesh.cs` | 63 |
| `RecalculateNormals` | `PolygonMesh` | `void RecalculateNormals()` | `YamaEngine/Modeling/MeshEditTools.cs` | 372 |
| `RecalculateNormals` | `SculptMesh` | `void RecalculateNormals()` | `YamaEngine/Modeling/SculptingTools.cs` | 437 |
| `Rect` | `MaxRectsPacker` | `Rect(float x0, float y0, float x1, float y1)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 800 |
| `ReduceLevel` | `Multiresolution` | `void ReduceLevel()` | `YamaEngine/Modeling/SculptingTools.cs` | 673 |
| `RelaxUV` | `UVTools` | `static void RelaxUV(List<Vector2> uvs, List<(int A, int B, int C)> triangles,` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 834 |
| `RestMatrix` | `Bone` | `Matrix4x4 RestMatrix = Matrix4x4.Identity` | `YamaEngine/Modeling/SkinningTools.cs` | 41 |
| `ResultTriangles` | `BooleanResult` | `int ResultTriangles` | `YamaEngine/Modeling/BooleanOperations.cs` | 895 |
| `ResultVertices` | `BooleanResult` | `int ResultVertices` | `YamaEngine/Modeling/BooleanOperations.cs` | 898 |
| `Right` | `BoolBVHNode` | `BoolBVHNode? Right` | `YamaEngine/Modeling/BooleanOperations.cs` | 463 |
| `Right` | `CSGNode` | `CSGNode? Right` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1206 |
| `Right` | `SculptBVHNode` | `SculptBVHNode Right` | `YamaEngine/Modeling/SculptingTools.cs` | 206 |
| `Root` | `BoolBVH` | `BoolBVHNode? Root` | `YamaEngine/Modeling/BooleanOperations.cs` | 483 |
| `Root` | `SculptBVH` | `SculptBVHNode Root` | `YamaEngine/Modeling/SculptingTools.cs` | 217 |
| `Rotate90` | `UVIsland` | `void Rotate90()` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 109 |
| `RotateSelection` | `EditableMesh` | `void RotateSelection(Quaternion rotation, Vector3? pivot = null)` | `YamaEngine/Modeling/EditableMesh.cs` | 238 |
| `Rotated` | `UVIsland` | `bool Rotated = false` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 48 |
| `SafeNormal` | `SculptMesh` | `Vector3 SafeNormal(int index)` | `YamaEngine/Modeling/SculptingTools.cs` | 469 |
| `ScaleSelection` | `EditableMesh` | `void ScaleSelection(Vector3 scaleFactors, Vector3? pivot = null)` | `YamaEngine/Modeling/EditableMesh.cs` | 228 |
| `SculptMesh` | `SculptMesh` | `SculptMesh()` | `YamaEngine/Modeling/SculptingTools.cs` | 370 |
| `SculptStrokeResult` | `SculptStrokeResult` | `SculptStrokeResult(int affected, float total, float max)` | `YamaEngine/Modeling/SculptingTools.cs` | 994 |
| `SegmentTriangleIntersect` | `BoolMathUtil` | `static bool SegmentTriangleIntersect(Vector3 segStart, Vector3 segEnd,` | `YamaEngine/Modeling/BooleanOperations.cs` | 236 |
| `SelectAll` | `PolygonMesh` | `void SelectAll()` | `YamaEngine/Modeling/MeshEditTools.cs` | 439 |
| `SelectAllVertices` | `EditableMesh` | `void SelectAllVertices()` | `YamaEngine/Modeling/EditableMesh.cs` | 184 |
| `SelectFace` | `EditableMesh` | `void SelectFace(int index, bool additive = false)` | `YamaEngine/Modeling/EditableMesh.cs` | 148 |
| `SelectVertex` | `EditableMesh` | `void SelectVertex(int index, bool additive = false)` | `YamaEngine/Modeling/EditableMesh.cs` | 140 |
| `SelectVerticesInBox` | `EditableMesh` | `void SelectVerticesInBox(Vector3 min, Vector3 max, bool additive = false)` | `YamaEngine/Modeling/EditableMesh.cs` | 156 |
| `Selected` | `MeshVertex` | `bool Selected` | `YamaEngine/Modeling/MeshEditTools.cs` | 38 |
| `Selected` | `PolyEdge` | `bool Selected` | `YamaEngine/Modeling/MeshEditTools.cs` | 67 |
| `Selected` | `PolyFace` | `bool Selected` | `YamaEngine/Modeling/MeshEditTools.cs` | 90 |
| `SelectedEdges` | `EditableMesh` | `HashSet<int> SelectedEdges` | `YamaEngine/Modeling/EditableMesh.cs` | 24 |
| `SelectedFaces` | `EditableMesh` | `HashSet<int> SelectedFaces` | `YamaEngine/Modeling/EditableMesh.cs` | 22 |
| `SelectedVertices` | `EditableMesh` | `HashSet<int> SelectedVertices` | `YamaEngine/Modeling/EditableMesh.cs` | 20 |
| `SetLevel` | `Multiresolution` | `void SetLevel(int level)` | `YamaEngine/Modeling/SculptingTools.cs` | 686 |
| `SetUV` | `UVIsland` | `void SetUV(int vertexIndex, Vector2 uv)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 61 |
| `SetWeight` | `SculptMask` | `void SetWeight(int vertexIndex, float weight)` | `YamaEngine/Modeling/SculptTool.cs` | 160 |
| `SetWeight` | `SkinWeights` | `void SetWeight(int vertex, int bone, float weight)` | `YamaEngine/Modeling/SkinningTools.cs` | 195 |
| `SewUV` | `UVTools` | `static void SewUV(List<Vector2> uvs, List<((int V0, int V1), (int V0, int V1))> edges)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 881 |
| `SignedDistanceToPlane` | `BoolMathUtil` | `static float SignedDistanceToPlane(Vector3 p, Vector4 plane)` | `YamaEngine/Modeling/BooleanOperations.cs` | 201 |
| `SignedDistanceToPlane` | `BooleanMath` | `static float SignedDistanceToPlane(Vector3 p, Vector4 plane)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 154 |
| `SmoothVertex` | `SkinWeights` | `void SmoothVertex(int vertex, List<HashSet<int>> adjacency, List<Vector3> positions)` | `YamaEngine/Modeling/SkinningTools.cs` | 248 |
| `SourceIndex` | `BoolTriData` | `int SourceIndex` | `YamaEngine/Modeling/BooleanOperations.cs` | 139 |
| `SphereAABBIntersect` | `SculptBVH` | `static bool SphereAABBIntersect(Vector3 center, float radius, Vector3 min, Vector3 max)` | `YamaEngine/Modeling/SculptingTools.cs` | 307 |
| `Split` | `MeshEditToolkit` | `static void Split(PolygonMesh mesh)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1134 |
| `SplitByMesh` | `MeshSplitter` | `static EditableMesh SplitByMesh(EditableMesh target, EditableMesh cutter)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 713 |
| `SplitTriangle` | `BoolTriSplitter` | `static List<BoolTri> SplitTriangle(BoolTri tri, List<Vector4> planes, float eps)` | `YamaEngine/Modeling/BooleanOperations.cs` | 650 |
| `SplitTrianglesA` | `BooleanResult` | `int SplitTrianglesA` | `YamaEngine/Modeling/BooleanOperations.cs` | 886 |
| `SplitTrianglesA` | `MeshBooleanDebugger` | `List<Vector3> SplitTrianglesA` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1272 |
| `SplitTrianglesB` | `BooleanResult` | `int SplitTrianglesB` | `YamaEngine/Modeling/BooleanOperations.cs` | 889 |
| `SplitTrianglesB` | `MeshBooleanDebugger` | `List<Vector3> SplitTrianglesB` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1275 |
| `Strength` | `SculptBrush` | `float Strength = 0.3f` | `YamaEngine/Modeling/SculptingTools.cs` | 139 |
| `Strength` | `SculptBrushSettings` | `float Strength` | `YamaEngine/Modeling/SculptTool.cs` | 135 |
| `Strength` | `WeightPainting` | `float Strength = 0.5f` | `YamaEngine/Modeling/SkinningTools.cs` | 788 |
| `Stretch` | `UVQualityMetrics` | `float Stretch` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 1055 |
| `Subdivide` | `MeshEditOperations` | `static SubdivideResult Subdivide(EditableMesh mesh)` | `YamaEngine/Modeling/MeshEditOperations.cs` | 255 |
| `Subdivide` | `MeshEditToolkit` | `static void Subdivide(PolygonMesh mesh, int iterations = 1)` | `YamaEngine/Modeling/MeshEditTools.cs` | 551 |
| `SubdivideFace` | `MeshEditOperations` | `static SubdivideResult SubdivideFace(EditableMesh mesh, int faceIndex)` | `YamaEngine/Modeling/MeshEditOperations.cs` | 294 |
| `SubdivideInBrushRange` | `DynamicTopology` | `void SubdivideInBrushRange(Vector3 center, float radius)` | `YamaEngine/Modeling/SculptingTools.cs` | 510 |
| `SubdivideLevel` | `Multiresolution` | `void SubdivideLevel()` | `YamaEngine/Modeling/SculptingTools.cs` | 642 |
| `Success` | `BooleanResult` | `bool Success = true` | `YamaEngine/Modeling/BooleanOperations.cs` | 901 |
| `Symmetry` | `SculptBrush` | `SymmetryMode Symmetry = SymmetryMode.None` | `YamaEngine/Modeling/SculptingTools.cs` | 145 |
| `TailPosition` | `Bone` | `Vector3 TailPosition` | `YamaEngine/Modeling/SkinningTools.cs` | 50 |
| `ToBoolTris` | `BoolMeshConverter` | `static List<BoolTri> ToBoolTris(EditableMesh mesh)` | `YamaEngine/Modeling/BooleanOperations.cs` | 1450 |
| `ToEditableMesh` | `BoolMeshConverter` | `static EditableMesh ToEditableMesh(List<BoolTri> tris, string name = "BoolMesh")` | `YamaEngine/Modeling/BooleanOperations.cs` | 1475 |
| `ToEditableMesh` | `PolygonMesh` | `EditableMesh ToEditableMesh()` | `YamaEngine/Modeling/MeshEditTools.cs` | 313 |
| `ToEditableMesh` | `SculptMesh` | `EditableMesh ToEditableMesh()` | `YamaEngine/Modeling/SculptingTools.cs` | 403 |
| `ToString` | `Bone` | `override string ToString()` | `YamaEngine/Modeling/SkinningTools.cs` | 75 |
| `ToString` | `MeshStatistics` | `override string ToString()` | `YamaEngine/Modeling/MeshEditTools.cs` | 1911 |
| `ToString` | `UVQualityMetrics` | `override string ToString()` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 1072 |
| `TopologyRake` | `SculptBrush` | `float TopologyRake = 0f` | `YamaEngine/Modeling/SculptingTools.cs` | 151 |
| `TotalDisplacement` | `SculptStrokeResult` | `float TotalDisplacement` | `YamaEngine/Modeling/SculptingTools.cs` | 991 |
| `TransformAll` | `EditableMesh` | `void TransformAll(Vector3 translation, Quaternion rotation, Vector3 scale)` | `YamaEngine/Modeling/EditableMesh.cs` | 248 |
| `Translate` | `UVIsland` | `void Translate(Vector2 offset)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 100 |
| `TranslateSelection` | `EditableMesh` | `void TranslateSelection(Vector3 translation)` | `YamaEngine/Modeling/EditableMesh.cs` | 220 |
| `TraverseDFS` | `SkeletonRig` | `IEnumerable<Bone> TraverseDFS()` | `YamaEngine/Modeling/SkinningTools.cs` | 133 |
| `Triangle` | `Triangle` | `Triangle(Vector3 a, Vector3 b, Vector3 c)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 115 |
| `TriangleAABB` | `BoolMathUtil` | `static void TriangleAABB(Vector3 a, Vector3 b, Vector3 c, out Vector3 min, out Vector3 max)` | `YamaEngine/Modeling/BooleanOperations.cs` | 252 |
| `TriangleAABB` | `BooleanMath` | `static void TriangleAABB(Vector3 a, Vector3 b, Vector3 c, out Vector3 min, out Vector3 max)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 239 |
| `TriangleCount` | `MeshStatistics` | `int TriangleCount` | `YamaEngine/Modeling/MeshEditTools.cs` | 1872 |
| `TriangleIndex` | `BoolBVHNode` | `int TriangleIndex = -1` | `YamaEngine/Modeling/BooleanOperations.cs` | 457 |
| `Triangles` | `BoolBVH` | `IReadOnlyList<BoolTriData> Triangles` | `YamaEngine/Modeling/BooleanOperations.cs` | 480 |
| `Twin` | `HalfEdge` | `int Twin = -1` | `YamaEngine/Modeling/EditableMesh.cs` | 556 |
| `Type` | `SculptBrush` | `BrushType Type = BrushType.Draw` | `YamaEngine/Modeling/SculptingTools.cs` | 130 |
| `Type` | `SculptBrushSettings` | `SculptBrushType Type` | `YamaEngine/Modeling/SculptTool.cs` | 131 |
| `UV` | `BoolVert` | `Vector2 UV` | `YamaEngine/Modeling/BooleanOperations.cs` | 80 |
| `UV` | `BoolVertex` | `Vector2 UV` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 673 |
| `UV` | `MeshVertex` | `Vector2 UV` | `YamaEngine/Modeling/MeshEditTools.cs` | 36 |
| `UV0` | `EditableMesh` | `List<Vector2> UV0` | `YamaEngine/Modeling/EditableMesh.cs` | 14 |
| `UnpinUV` | `UVTools` | `static HashSet<int> UnpinUV(HashSet<int> existing, IEnumerable<int> toUnpin)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 908 |
| `Unwrap` | `UVUnwrapProcessor` | `List<Vector2> Unwrap(List<Vector3> vertices, List<(int A, int B, int C)> triangles)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 544 |
| `UnwrapLSCM` | `UVUnwrapper` | `static void UnwrapLSCM(EditableMesh mesh, float seamAngleDegrees = 40f)` | `YamaEngine/Modeling/UVUnwrapper.cs` | 125 |
| `UpdateDisplacements` | `SculptMesh` | `void UpdateDisplacements()` | `YamaEngine/Modeling/SculptingTools.cs` | 459 |
| `V0` | `PolyEdge` | `int V0` | `YamaEngine/Modeling/MeshEditTools.cs` | 65 |
| `V1` | `PolyEdge` | `int V1` | `YamaEngine/Modeling/MeshEditTools.cs` | 66 |
| `V2` | `BoolTriData` | `Vector3 V0, V1, V2` | `YamaEngine/Modeling/BooleanOperations.cs` | 142 |
| `V2` | `MeshSplitter` | `Vector3 V0, V1, V2` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 802 |
| `Validate` | `EditableMesh` | `List<string> Validate()` | `YamaEngine/Modeling/EditableMesh.cs` | 85 |
| `Validate` | `MeshValidator` | `static List<string> Validate(PolygonMesh mesh)` | `YamaEngine/Modeling/MeshEditTools.cs` | 1724 |
| `Validate` | `SculptBrush` | `void Validate()` | `YamaEngine/Modeling/SculptingTools.cs` | 162 |
| `Validate` | `SculptBrushSettings` | `void Validate()` | `YamaEngine/Modeling/SculptTool.cs` | 139 |
| `Validate` | `SkinningValidator` | `static List<string> Validate(SkinWeights weights, SkeletonRig rig, int vertexCount)` | `YamaEngine/Modeling/SkinningTools.cs` | 948 |
| `ValidateRig` | `SkinningValidator` | `static List<string> ValidateRig(SkeletonRig rig)` | `YamaEngine/Modeling/SkinningTools.cs` | 1012 |
| `Version` | `EditableMesh` | `int Version` | `YamaEngine/Modeling/EditableMesh.cs` | 9 |
| `Vertex` | `HalfEdge` | `int Vertex` | `YamaEngine/Modeling/EditableMesh.cs` | 552 |
| `VertexCount` | `MeshStatistics` | `int VertexCount` | `YamaEngine/Modeling/MeshEditTools.cs` | 1869 |
| `VertexCount` | `PolyFace` | `int VertexCount` | `YamaEngine/Modeling/MeshEditTools.cs` | 108 |
| `VertexIndices` | `PolyFace` | `int[] VertexIndices` | `YamaEngine/Modeling/MeshEditTools.cs` | 87 |
| `VertexList` | `MeshChart` | `List<int> VertexList` | `YamaEngine/Modeling/UVUnwrapper.cs` | 532 |
| `VertexOutHalfEdges` | `PolyHalfEdgeStructure` | `Dictionary<int, List<int>> VertexOutHalfEdges` | `YamaEngine/Modeling/MeshEditTools.cs` | 142 |
| `VertexSet` | `MeshChart` | `IReadOnlyCollection<int> VertexSet` | `YamaEngine/Modeling/UVUnwrapper.cs` | 531 |
| `VertexToHalfEdge` | `HalfEdgeStructure` | `Dictionary<int, int> VertexToHalfEdge` | `YamaEngine/Modeling/EditableMesh.cs` | 437 |
| `Vertices` | `EditableMesh` | `List<Vector3> Vertices` | `YamaEngine/Modeling/EditableMesh.cs` | 12 |
| `VoxelWeights` | `AutoRigger` | `static SkinWeights VoxelWeights(` | `YamaEngine/Modeling/SkinningTools.cs` | 515 |
| `WeldThreshold` | `BooleanConfig` | `float WeldThreshold = 1e-4f` | `YamaEngine/Modeling/BooleanOperations.cs` | 852 |
| `WeldThreshold` | `MeshBooleanSettings` | `float WeldThreshold = 0.0001f` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 81 |
| `Width` | `MaxRectsPacker` | `float Width` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 797 |
| `Width` | `UVIsland` | `float Width` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 82 |
| `Write` | `EditableMesh` | `void Write(string path)` | `YamaEngine/Modeling/EditableMesh.cs` | 98 |
| `Y1` | `MaxRectsPacker` | `float X0, Y0, X1, Y1` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 796 |
| `bFlipBackfaces` | `MeshBooleanSettings` | `bool bFlipBackfaces = false` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 78 |
| `bMergeVertices` | `MeshBooleanSettings` | `bool bMergeVertices = true` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 75 |
| `bRecalculateNormals` | `MeshBooleanSettings` | `bool bRecalculateNormals = true` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 72 |
| `new` | `Bone` | `List<int> Children = new()` | `YamaEngine/Modeling/SkinningTools.cs` | 53 |
| `new` | `BoolBVHNode` | `Vector3 Min = new(float.MaxValue)` | `YamaEngine/Modeling/BooleanOperations.cs` | 451 |
| `new` | `BoolBVHNode` | `Vector3 Max = new(float.MinValue)` | `YamaEngine/Modeling/BooleanOperations.cs` | 454 |
| `new` | `BooleanResult` | `EditableMesh Mesh = new()` | `YamaEngine/Modeling/BooleanOperations.cs` | 877 |
| `new` | `BooleanResult` | `List<string> Warnings = new()` | `YamaEngine/Modeling/BooleanOperations.cs` | 904 |
| `new` | `Multiresolution` | `List<List<Vector3>> BasePositions = new()` | `YamaEngine/Modeling/SculptingTools.cs` | 612 |
| `new` | `Multiresolution` | `List<List<Vector3>> Displacements = new()` | `YamaEngine/Modeling/SculptingTools.cs` | 615 |
| `new` | `Multiresolution` | `List<List<(int, int, int)>> LevelTriangles = new()` | `YamaEngine/Modeling/SculptingTools.cs` | 618 |
| `new` | `PolygonMesh` | `List<MeshVertex> Vertices = new()` | `YamaEngine/Modeling/MeshEditTools.cs` | 279 |
| `new` | `PolygonMesh` | `List<PolyEdge> Edges = new()` | `YamaEngine/Modeling/MeshEditTools.cs` | 280 |
| `new` | `PolygonMesh` | `List<PolyFace> Faces = new()` | `YamaEngine/Modeling/MeshEditTools.cs` | 281 |
| `new` | `SculptMesh` | `List<Vector3> Positions = new()` | `YamaEngine/Modeling/SculptingTools.cs` | 331 |
| `new` | `SculptMesh` | `List<Vector3> Normals = new()` | `YamaEngine/Modeling/SculptingTools.cs` | 334 |
| `new` | `SculptMesh` | `List<Vector3> OriginalPositions = new()` | `YamaEngine/Modeling/SculptingTools.cs` | 337 |
| `new` | `SculptMesh` | `List<Vector3> Displacements = new()` | `YamaEngine/Modeling/SculptingTools.cs` | 340 |
| `new` | `SculptMesh` | `List<Vector2> UVs = new()` | `YamaEngine/Modeling/SculptingTools.cs` | 343 |
| `new` | `SculptMesh` | `List<(int A, int B, int C)> Triangles = new()` | `YamaEngine/Modeling/SculptingTools.cs` | 346 |
| `new` | `SculptMesh` | `List<float> Masks = new()` | `YamaEngine/Modeling/SculptingTools.cs` | 349 |
| `new` | `SculptMesh` | `List<HashSet<int>> Adjacency = new()` | `YamaEngine/Modeling/SculptingTools.cs` | 352 |
| `new` | `SkeletonRig` | `List<Bone> Bones = new()` | `YamaEngine/Modeling/SkinningTools.cs` | 88 |
| `new` | `SkeletonRig` | `List<int> RootBones = new()` | `YamaEngine/Modeling/SkinningTools.cs` | 89 |
| `new` | `SkinWeights` | `List<Dictionary<int, float>> VertexWeights = new()` | `YamaEngine/Modeling/SkinningTools.cs` | 181 |
| `new` | `UVIsland` | `List<int> FaceIndices = new()` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 32 |
| `new` | `UVIsland` | `HashSet<int> Vertices = new()` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 35 |
| `new` | `UVIsland` | `List<Vector2> UVs = new()` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 38 |
| `new` | `UVIsland` | `Dictionary<int, int> VertexToUVIndex = new()` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 41 |
| `new` | `UVIsland` | `Vector2 Min = new(float.MaxValue)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 44 |
| `new` | `UVIsland` | `Vector2 Max = new(float.MinValue)` | `YamaEngine/Modeling/UVUnwrapTools.cs` | 45 |
| `readonly` | `PolyEdge` | `readonly (int, int) Key` | `YamaEngine/Modeling/MeshEditTools.cs` | 78 |
| `static` | `PointInMeshTest` | `static (bool hit, float t) RayTriangleIntersect(Ray ray, Triangle tri)` | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 653 |
| `仅叶节点` | `SculptBVHNode` | `List<int> VertexIndices; // 仅叶节点` | `YamaEngine/Modeling/SculptingTools.cs` | 207 |
| `所属面索引` | `PolyHalfEdge` | `int Face;        // 所属面索引 (-1 表示虚拟边界面)` | `YamaEngine/Modeling/MeshEditTools.cs` | 129 |
| `起始顶点索引` | `PolyHalfEdge` | `int Origin;      // 起始顶点索引` | `YamaEngine/Modeling/MeshEditTools.cs` | 128 |
| `配对半边` | `PolyHalfEdge` | `int Twin = -1;   // 配对半边 (反方向), -1 表示边界` | `YamaEngine/Modeling/MeshEditTools.cs` | 131 |
