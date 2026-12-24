# 深度说明 · Modeling

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 10 |
| 类型声明 | 89 |
| 公开/受保护成员 | 466 |
| 源码行数 | 9783 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 5 |
| 平均成员/类型 | 5.24 |

---

## 结构画像

本组共 89 个类型声明，类型形态分布：`class` 53、`struct` 13、`enum` 12、`record` 11。
公开/受保护成员 466 个，平均每个类型 5.24 个。
命名空间分布：`YamaEngine.Modeling` 89。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Modeling/MeshEditTools.cs` | 1919 | 10 | 85 |
| `YamaEngine/Modeling/BooleanOperations.cs` | 1507 | 15 | 67 |
| `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1358 | 16 | 64 |
| `YamaEngine/Modeling/UVUnwrapTools.cs` | 1163 | 6 | 47 |
| `YamaEngine/Modeling/SkinningTools.cs` | 1111 | 7 | 50 |
| `YamaEngine/Modeling/SculptingTools.cs` | 1003 | 12 | 68 |
| `YamaEngine/Modeling/EditableMesh.cs` | 560 | 6 | 52 |
| `YamaEngine/Modeling/UVUnwrapper.cs` | 536 | 3 | 9 |
| `YamaEngine/Modeling/MeshEditOperations.cs` | 428 | 8 | 9 |
| `YamaEngine/Modeling/SculptTool.cs` | 198 | 6 | 15 |

## 行数最高的十个文件

- `YamaEngine/Modeling/MeshEditTools.cs` — 1919 行
- `YamaEngine/Modeling/BooleanOperations.cs` — 1507 行
- `YamaEngine/Modeling/MeshBooleanSystem.cs` — 1358 行
- `YamaEngine/Modeling/UVUnwrapTools.cs` — 1163 行
- `YamaEngine/Modeling/SkinningTools.cs` — 1111 行
- `YamaEngine/Modeling/SculptingTools.cs` — 1003 行
- `YamaEngine/Modeling/EditableMesh.cs` — 560 行
- `YamaEngine/Modeling/UVUnwrapper.cs` — 536 行
- `YamaEngine/Modeling/MeshEditOperations.cs` — 428 行
- `YamaEngine/Modeling/SculptTool.cs` — 198 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Numerics` | 89 |
| `System.Collections.Generic` | 50 |
| `System.Linq` | 50 |
| `YamaEngine.Assets` | 22 |
| `System.Text.Json` | 6 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Modeling.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `MeshBooleanOp` | `enum` | 0 | `YamaEngine/Modeling/BooleanOperations.cs` | 40 |
| `TriClassification` | `enum` | 0 | `YamaEngine/Modeling/BooleanOperations.cs` | 55 |
| `BoolVert` | `struct` | 5 | `YamaEngine/Modeling/BooleanOperations.cs` | 76 |
| `BoolTri` | `struct` | 4 | `YamaEngine/Modeling/BooleanOperations.cs` | 109 |
| `BoolTriData` | `struct` | 6 | `YamaEngine/Modeling/BooleanOperations.cs` | 136 |
| `BoolMathUtil` | `class` | 11 | `YamaEngine/Modeling/BooleanOperations.cs` | 181 |
| `BoolTriIntersection` | `class` | 2 | `YamaEngine/Modeling/BooleanOperations.cs` | 344 |
| `BoolBVHNode` | `class` | 6 | `YamaEngine/Modeling/BooleanOperations.cs` | 448 |
| `BoolBVH` | `class` | 6 | `YamaEngine/Modeling/BooleanOperations.cs` | 474 |
| `BoolTriSplitter` | `class` | 1 | `YamaEngine/Modeling/BooleanOperations.cs` | 644 |
| `BoolRaycaster` | `class` | 2 | `YamaEngine/Modeling/BooleanOperations.cs` | 773 |
| `BooleanConfig` | `class` | 6 | `YamaEngine/Modeling/BooleanOperations.cs` | 846 |
| `BooleanResult` | `class` | 11 | `YamaEngine/Modeling/BooleanOperations.cs` | 874 |
| `BooleanProcessor` | `class` | 4 | `YamaEngine/Modeling/BooleanOperations.cs` | 929 |
| `BoolMeshConverter` | `class` | 3 | `YamaEngine/Modeling/BooleanOperations.cs` | 1447 |
| `EditableMesh` | `class` | 35 | `YamaEngine/Modeling/EditableMesh.cs` | 7 |
| `struct` | `record` | 2 | `YamaEngine/Modeling/EditableMesh.cs` | 402 |
| `struct` | `record` | 0 | `YamaEngine/Modeling/EditableMesh.cs` | 413 |
| `struct` | `record` | 3 | `YamaEngine/Modeling/EditableMesh.cs` | 416 |
| `HalfEdgeStructure` | `class` | 8 | `YamaEngine/Modeling/EditableMesh.cs` | 432 |
| `HalfEdge` | `class` | 4 | `YamaEngine/Modeling/EditableMesh.cs` | 549 |
| `BooleanOperation` | `enum` | 0 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 43 |
| `MeshBooleanSettings` | `class` | 6 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 69 |
| `Ray` | `struct` | 3 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 95 |
| `Triangle` | `struct` | 4 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 109 |
| `BooleanMath` | `class` | 9 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 129 |
| `IntersectionResult` | `struct` | 5 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 276 |
| `TriangleTriangleIntersection` | `class` | 2 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 306 |
| `TriangleClipper` | `class` | 2 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 545 |
| `PointInMeshTest` | `class` | 2 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 605 |
| `BoolVertex` | `struct` | 4 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 669 |
| `BoolTriangle` | `struct` | 2 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 690 |
| `MeshSplitter` | `class` | 4 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 707 |
| `MeshBoolean` | `class` | 2 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 943 |
| `BrushOperation` | `class` | 2 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1160 |
| `CSGNode` | `class` | 10 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1197 |
| `MeshBooleanDebugger` | `class` | 7 | `YamaEngine/Modeling/MeshBooleanSystem.cs` | 1260 |
| `MeshEditOperations` | `class` | 9 | `YamaEngine/Modeling/MeshEditOperations.cs` | 10 |
| `struct` | `record` | 0 | `YamaEngine/Modeling/MeshEditOperations.cs` | 421 |
| `struct` | `record` | 0 | `YamaEngine/Modeling/MeshEditOperations.cs` | 422 |
| `struct` | `record` | 0 | `YamaEngine/Modeling/MeshEditOperations.cs` | 423 |
| `struct` | `record` | 0 | `YamaEngine/Modeling/MeshEditOperations.cs` | 424 |
| `struct` | `record` | 0 | `YamaEngine/Modeling/MeshEditOperations.cs` | 425 |
| `struct` | `record` | 0 | `YamaEngine/Modeling/MeshEditOperations.cs` | 426 |
| `struct` | `record` | 0 | `YamaEngine/Modeling/MeshEditOperations.cs` | 427 |
| `MeshVertex` | `struct` | 7 | `YamaEngine/Modeling/MeshEditTools.cs` | 32 |
| `PolyEdge` | `struct` | 7 | `YamaEngine/Modeling/MeshEditTools.cs` | 63 |
| `PolyFace` | `class` | 9 | `YamaEngine/Modeling/MeshEditTools.cs` | 85 |
| `SelectionMode` | `enum` | 0 | `YamaEngine/Modeling/MeshEditTools.cs` | 114 |
| `PolyHalfEdge` | `class` | 5 | `YamaEngine/Modeling/MeshEditTools.cs` | 126 |
| `PolyHalfEdgeStructure` | `class` | 8 | `YamaEngine/Modeling/MeshEditTools.cs` | 139 |
| `PolygonMesh` | `class` | 18 | `YamaEngine/Modeling/MeshEditTools.cs` | 276 |
| `MeshEditToolkit` | `class` | 15 | `YamaEngine/Modeling/MeshEditTools.cs` | 538 |
| `MeshValidator` | `class` | 5 | `YamaEngine/Modeling/MeshEditTools.cs` | 1721 |
| `MeshStatistics` | `struct` | 11 | `YamaEngine/Modeling/MeshEditTools.cs` | 1867 |
| `SculptTool` | `class` | 1 | `YamaEngine/Modeling/SculptTool.cs` | 5 |
| `SculptBrushSettings` | `class` | 10 | `YamaEngine/Modeling/SculptTool.cs` | 129 |
| `SculptMask` | `class` | 3 | `YamaEngine/Modeling/SculptTool.cs` | 156 |
| `SculptBrushType` | `enum` | 0 | `YamaEngine/Modeling/SculptTool.cs` | 176 |
| `SculptFalloff` | `enum` | 0 | `YamaEngine/Modeling/SculptTool.cs` | 186 |
| `struct` | `record` | 1 | `YamaEngine/Modeling/SculptTool.cs` | 194 |
| `BrushType` | `enum` | 0 | `YamaEngine/Modeling/SculptingTools.cs` | 31 |
| `BrushFalloff` | `enum` | 0 | `YamaEngine/Modeling/SculptingTools.cs` | 56 |
| `SymmetryMode` | `enum` | 0 | `YamaEngine/Modeling/SculptingTools.cs` | 70 |
| `BrushFalloffCurve` | `class` | 1 | `YamaEngine/Modeling/SculptingTools.cs` | 86 |
| `SculptBrush` | `class` | 14 | `YamaEngine/Modeling/SculptingTools.cs` | 127 |
| `SculptBVHNode` | `class` | 6 | `YamaEngine/Modeling/SculptingTools.cs` | 201 |
| `SculptBVH` | `class` | 4 | `YamaEngine/Modeling/SculptingTools.cs` | 215 |
| `SculptMesh` | `class` | 21 | `YamaEngine/Modeling/SculptingTools.cs` | 328 |
| `DynamicTopology` | `class` | 5 | `YamaEngine/Modeling/SculptingTools.cs` | 491 |
| `Multiresolution` | `class` | 11 | `YamaEngine/Modeling/SculptingTools.cs` | 607 |
| `SculptOperations` | `class` | 1 | `YamaEngine/Modeling/SculptingTools.cs` | 753 |
| `SculptStrokeResult` | `struct` | 5 | `YamaEngine/Modeling/SculptingTools.cs` | 988 |
| `Bone` | `class` | 12 | `YamaEngine/Modeling/SkinningTools.cs` | 29 |
| `SkeletonRig` | `class` | 8 | `YamaEngine/Modeling/SkinningTools.cs` | 86 |
| `SkinWeights` | `class` | 11 | `YamaEngine/Modeling/SkinningTools.cs` | 179 |
| `AutoRigger` | `class` | 5 | `YamaEngine/Modeling/SkinningTools.cs` | 275 |
| `WeightBrushMode` | `enum` | 0 | `YamaEngine/Modeling/SkinningTools.cs` | 763 |
| `WeightPainting` | `class` | 8 | `YamaEngine/Modeling/SkinningTools.cs` | 779 |
| `SkinningValidator` | `class` | 6 | `YamaEngine/Modeling/SkinningTools.cs` | 945 |
| `UVIsland` | `class` | 16 | `YamaEngine/Modeling/UVUnwrapTools.cs` | 29 |
| `UVProjectionType` | `enum` | 0 | `YamaEngine/Modeling/UVUnwrapTools.cs` | 128 |
| `UVUnwrapProcessor` | `class` | 10 | `YamaEngine/Modeling/UVUnwrapTools.cs` | 147 |
| `MaxRectsPacker` | `class` | 8 | `YamaEngine/Modeling/UVUnwrapTools.cs` | 707 |
| `UVTools` | `class` | 5 | `YamaEngine/Modeling/UVUnwrapTools.cs` | 824 |
| `UVQualityMetrics` | `struct` | 8 | `YamaEngine/Modeling/UVUnwrapTools.cs` | 1052 |
| `UvProjectionAxis` | `enum` | 0 | `YamaEngine/Modeling/UVUnwrapper.cs` | 5 |
| `UVUnwrapper` | `class` | 5 | `YamaEngine/Modeling/UVUnwrapper.cs` | 12 |
| `MeshChart` | `class` | 4 | `YamaEngine/Modeling/UVUnwrapper.cs` | 525 |
