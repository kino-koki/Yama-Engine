# 签名倒排索引 · `YamaEngine.Animation.BlendSpaces`

> 105 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 105 |
| 不同成员名 | 71 |
| 涉及类型 | 15 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `A` | `BlendSpaceTriangle` | `readonly int A` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 340 |
| `AddSample` | `BlendSpace1D` | `void AddSample(AnimationClip clip, float x)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 190 |
| `AddSample` | `BlendSpace2D` | `void AddSample(AnimationClip clip, Vector2 position)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 378 |
| `AddSample` | `BlendSpace2D` | `void AddSample(AnimationClip clip, float x, float y)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 386 |
| `AddSample` | `BlendSpace3D` | `void AddSample(AnimationClip clip, Vector3 position)` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 71 |
| `AddSample` | `BlendSpace3D` | `void AddSample(AnimationClip clip, float x, float y, float z)` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 79 |
| `AxisNameX` | `BlendSpaceEditorData` | `string AxisNameX` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 724 |
| `AxisNameY` | `BlendSpaceEditorData` | `string AxisNameY` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 725 |
| `B` | `BlendSpaceTriangle` | `readonly int B` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 341 |
| `Barycentric` | `BlendSpaceGeometry` | `static void Barycentric(Vector2 a, Vector2 b, Vector2 c, Vector2 p, out float u, out float v, out float w)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 311 |
| `BlendParameter` | `BlendSpace1D` | `float BlendParameter` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 183 |
| `BlendParameterX` | `BlendSpace2D` | `float BlendParameterX` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 360 |
| `BlendParameterX` | `BlendSpace3D` | `float BlendParameterX` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 54 |
| `BlendParameterY` | `BlendSpace2D` | `float BlendParameterY` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 363 |
| `BlendParameterY` | `BlendSpace3D` | `float BlendParameterY` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 55 |
| `BlendParameterZ` | `BlendSpace3D` | `float BlendParameterZ` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 56 |
| `BlendPoses` | `BlendSpaceBase` | `static void BlendPoses(AnimPoseOutput dst, AnimPoseOutput[] poses, float[] weights, int count)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 113 |
| `BlendPosition` | `BlendSpace2D` | `Vector2 BlendPosition` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 366 |
| `BlendPosition` | `BlendSpace3D` | `Vector3 BlendPosition` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 59 |
| `BlendSampleWeight` | `BlendSampleWeight` | `BlendSampleWeight(int index, float weight)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 29 |
| `BlendSpace1D` | `BlendSpace1D` | `BlendSpace1D(Skeleton skeleton) : base(skeleton)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 187 |
| `BlendSpace2D` | `BlendSpace2D` | `BlendSpace2D(Skeleton skeleton) : base(skeleton)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 375 |
| `BlendSpace3D` | `BlendSpace3D` | `BlendSpace3D(Skeleton skeleton) : base(skeleton)` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 68 |
| `BlendSpaceBase` | `BlendSpaceBase` | `BlendSpaceBase(Skeleton skeleton)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 80 |
| `BlendSpaceSample1D` | `BlendSpaceSample1D` | `BlendSpaceSample1D()` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 43 |
| `BlendSpaceSample1D` | `BlendSpaceSample1D` | `BlendSpaceSample1D(AnimationClip clip, float x)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 44 |
| `BlendSpaceSample2D` | `BlendSpaceSample2D` | `BlendSpaceSample2D()` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 53 |
| `BlendSpaceSample2D` | `BlendSpaceSample2D` | `BlendSpaceSample2D(AnimationClip clip, Vector2 position)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 54 |
| `BlendSpaceSample2D` | `BlendSpaceSample2D` | `BlendSpaceSample2D(AnimationClip clip, float x, float y)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 55 |
| `BlendSpaceSample3D` | `BlendSpaceSample3D` | `BlendSpaceSample3D(AnimationClip clip, Vector3 position)` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 31 |
| `BlendSpaceTetrahedron` | `BlendSpaceTetrahedron` | `BlendSpaceTetrahedron(int a, int b, int c, int d)` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 42 |
| `BlendSpaceTriangle` | `BlendSpaceTriangle` | `BlendSpaceTriangle(int a, int b, int c)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 343 |
| `Build` | `BlendSpaceGrid` | `void Build(BlendSpace2D blendSpace)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 666 |
| `C` | `BlendSpaceTriangle` | `readonly int C` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 342 |
| `Cells` | `BlendSpaceGrid` | `List<BlendSpaceGridCell> Cells` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 663 |
| `Center` | `BlendSpaceGridPoint` | `Vector2 Center` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 624 |
| `Clip` | `BlendSpaceSample1D` | `AnimationClip Clip` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 39 |
| `Clip` | `BlendSpaceSample2D` | `AnimationClip Clip` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 50 |
| `Clip` | `BlendSpaceSample3D` | `AnimationClip Clip` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 27 |
| `Corners` | `BlendSpaceGridCell` | `(int p00, int p10, int p01, int p11) Corners` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 637 |
| `CurrentTime` | `BlendSpaceBase` | `float CurrentTime` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 75 |
| `D` | `BlendSpaceTetrahedron` | `readonly int A, B, C, D` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 41 |
| `DivisionsX` | `BlendSpaceGrid` | `int DivisionsX` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 655 |
| `DivisionsY` | `BlendSpaceGrid` | `int DivisionsY` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 657 |
| `GetPoint` | `BlendSpaceGrid` | `BlendSpaceGridPoint? GetPoint(int ix, int iy)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 712 |
| `GetSampleWeights` | `BlendSpace1D` | `List<BlendSampleWeight> GetSampleWeights(float x)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 210 |
| `GetSampleWeights` | `BlendSpace2D` | `List<BlendSampleWeight> GetSampleWeights(Vector2 pos)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 421 |
| `GetSampleWeights` | `BlendSpace3D` | `List<BlendSampleWeight> GetSampleWeights(Vector3 pos)` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 114 |
| `GetTetrahedra` | `BlendSpace3D` | `List<BlendSpaceTetrahedron> GetTetrahedra()` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 96 |
| `GetTriangles` | `BlendSpace2D` | `List<BlendSpaceTriangle> GetTriangles()` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 403 |
| `Grid` | `BlendSpaceEditorData` | `BlendSpaceGrid Grid` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 740 |
| `GridDivisionsX` | `BlendSpaceEditorData` | `int GridDivisionsX` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 730 |
| `GridDivisionsY` | `BlendSpaceEditorData` | `int GridDivisionsY` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 731 |
| `IX` | `BlendSpaceGridCell` | `int IX` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 634 |
| `IX` | `BlendSpaceGridPoint` | `int IX` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 622 |
| `IY` | `BlendSpaceGridCell` | `int IY` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 635 |
| `IY` | `BlendSpaceGridPoint` | `int IY` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 623 |
| `InCircle` | `BlendSpaceGeometry` | `static bool InCircle(Vector2 a, Vector2 b, Vector2 c, Vector2 d)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 293 |
| `Index` | `BlendSampleWeight` | `readonly int Index` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 27 |
| `LengthSeconds` | `BlendSpaceBase` | `float LengthSeconds` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 78 |
| `Loop` | `BlendSpaceBase` | `bool Loop` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 69 |
| `MarkDirty` | `BlendSpace2D` | `void MarkDirty()` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 390 |
| `MarkDirty` | `BlendSpace3D` | `void MarkDirty()` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 83 |
| `MaxX` | `BlendSpaceEditorData` | `float MaxX` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 727 |
| `MaxX` | `BlendSpaceGrid` | `float MaxX` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 649 |
| `MaxY` | `BlendSpaceEditorData` | `float MaxY` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 729 |
| `MaxY` | `BlendSpaceGrid` | `float MaxY` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 653 |
| `MinX` | `BlendSpaceEditorData` | `float MinX` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 726 |
| `MinX` | `BlendSpaceGrid` | `float MinX` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 647 |
| `MinY` | `BlendSpaceEditorData` | `float MinY` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 728 |
| `MinY` | `BlendSpaceGrid` | `float MinY` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 651 |
| `NearestThreeWeights` | `BlendSpace2D` | `List<BlendSampleWeight> NearestThreeWeights(Vector2 pos)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 462 |
| `Orient` | `BlendSpaceGeometry` | `static float Orient(Vector2 a, Vector2 b, Vector2 c)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 289 |
| `PlayRate` | `BlendSpaceBase` | `float PlayRate` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 72 |
| `Points` | `BlendSpaceGrid` | `BlendSpaceGridPoint[,] Points` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 660 |
| `Position` | `BlendSpaceSample2D` | `Vector2 Position` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 51 |
| `Position` | `BlendSpaceSample3D` | `Vector3 Position` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 28 |
| `Rebuild` | `BlendSpace1D` | `void Rebuild()` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 198 |
| `Rebuild` | `BlendSpace2D` | `void Rebuild()` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 393 |
| `Rebuild` | `BlendSpace3D` | `void Rebuild()` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 86 |
| `Rebuild` | `BlendSpaceEditorData` | `void Rebuild(BlendSpace2D blendSpace)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 743 |
| `RuntimeWeight` | `BlendSpaceSample1D` | `float RuntimeWeight` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 42 |
| `RuntimeWeight` | `BlendSpaceSample2D` | `float RuntimeWeight` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 52 |
| `RuntimeWeight` | `BlendSpaceSample3D` | `float RuntimeWeight` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 29 |
| `Sample` | `BlendSpace1D` | `AnimPoseOutput Sample()` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 246 |
| `Sample` | `BlendSpace1D` | `AnimPoseOutput Sample(float x, float time)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 252 |
| `Sample` | `BlendSpace2D` | `AnimPoseOutput Sample()` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 497 |
| `Sample` | `BlendSpace2D` | `AnimPoseOutput Sample(Vector2 pos, float time)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 503 |
| `Sample` | `BlendSpace3D` | `AnimPoseOutput Sample()` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 157 |
| `Sample` | `BlendSpace3D` | `AnimPoseOutput Sample(Vector3 pos, float time)` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 163 |
| `SampleClip` | `BlendSpaceBase` | `AnimPoseOutput SampleClip(AnimationClip clip, float time, int boneCount)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 99 |
| `Samples` | `BlendSpace1D` | `List<BlendSpaceSample1D> Samples` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 180 |
| `Samples` | `BlendSpace2D` | `List<BlendSpaceSample2D> Samples` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 357 |
| `Samples` | `BlendSpace3D` | `List<BlendSpaceSample3D> Samples` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 52 |
| `ShowGrid` | `BlendSpaceEditorData` | `bool ShowGrid` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 732 |
| `ShowSampleLabels` | `BlendSpaceEditorData` | `bool ShowSampleLabels` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 734 |
| `ShowTriangles` | `BlendSpaceEditorData` | `bool ShowTriangles` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 733 |
| `Skeleton` | `BlendSpaceBase` | `Skeleton Skeleton` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 66 |
| `Tetrahedralize` | `BlendSpace3D` | `List<BlendSpaceTetrahedron> Tetrahedralize()` | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 103 |
| `Tick` | `BlendSpaceBase` | `virtual void Tick(float deltaTime)` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 86 |
| `Triangles` | `BlendSpaceEditorData` | `List<BlendSpaceTriangle> Triangles` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 737 |
| `Triangulate` | `BlendSpace2D` | `List<BlendSpaceTriangle> Triangulate()` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 410 |
| `Weight` | `BlendSampleWeight` | `readonly float Weight` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 28 |
| `Weights` | `BlendSpaceGridPoint` | `List<BlendSampleWeight> Weights` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 626 |
| `X` | `BlendSpaceSample1D` | `float X` | `YamaEngine/Animation/BlendSpaceSystem.cs` | 40 |
