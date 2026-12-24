# 深度说明 · ShaderGraph

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 6 |
| 类型声明 | 249 |
| 公开/受保护成员 | 895 |
| 源码行数 | 8429 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 14 |
| 平均成员/类型 | 3.59 |

---

## 结构画像

本组共 249 个类型声明，类型形态分布：`class` 237、`enum` 12。
公开/受保护成员 895 个，平均每个类型 3.59 个。
命名空间分布：`YamaEngine.ShaderGraph` 249。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 3228 | 189 | 392 |
| `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1446 | 21 | 168 |
| `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 1211 | 3 | 39 |
| `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 1010 | 18 | 137 |
| `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 783 | 8 | 92 |
| `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 751 | 10 | 67 |

## 行数最高的十个文件

- `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` — 3228 行
- `YamaEngine/ShaderGraph/ShaderGraphCore.cs` — 1446 行
- `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` — 1211 行
- `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` — 1010 行
- `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` — 783 行
- `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` — 751 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Linq` | 249 |
| `System.Numerics` | 249 |
| `System.Collections.Generic` | 60 |
| `YamaEngine.Rendering` | 26 |
| `System.IO` | 18 |
| `YamaEngine.RHI` | 13 |
| `System.Text` | 11 |
| `System.Collections.Concurrent` | 10 |
| `System.Threading` | 10 |
| `System.Threading.Tasks` | 10 |
| `System.IO.Compression` | 8 |
| `System.Text.Json` | 8 |
| `System.Text.Json.Serialization` | 8 |
| `System.Globalization` | 3 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/ShaderGraph.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `HLSLGenerateOptions` | `class` | 14 | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 46 |
| `HLSLGenerateResult` | `class` | 14 | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 92 |
| `HLSLGenerator` | `class` | 11 | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 152 |
| `MaterialEditor` | `class` | 33 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 41 |
| `NodeAlignment` | `enum` | 0 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 330 |
| `EditorAction` | `class` | 2 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 341 |
| `AddNodeAction` | `class` | 3 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 348 |
| `PreviewModelType` | `enum` | 0 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 361 |
| `PreviewLightingEnvironment` | `enum` | 0 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 374 |
| `MaterialPreview` | `class` | 21 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 387 |
| `MaterialPreviewScene` | `class` | 10 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 493 |
| `MaterialParameterPanel` | `class` | 11 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 562 |
| `ParameterGroup` | `class` | 3 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 676 |
| `MaterialParameterValue` | `class` | 6 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 693 |
| `MaterialInheritance` | `class` | 4 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 710 |
| `MaterialLOD` | `class` | 4 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 745 |
| `MaterialLODLevel` | `class` | 4 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 786 |
| `MaterialStats` | `class` | 12 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 801 |
| `MaterialCompileError` | `class` | 8 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 852 |
| `MaterialVariantManager` | `class` | 11 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 890 |
| `MaterialKeyword` | `class` | 5 | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 993 |
| `ShaderGraphCompileOptions` | `class` | 13 | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 44 |
| `ShaderGraphCompileResult` | `class` | 13 | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 87 |
| `ShaderVariantCompileResult` | `class` | 7 | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 134 |
| `MaterialParameterLayout` | `class` | 6 | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 159 |
| `MaterialParameterField` | `class` | 5 | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 181 |
| `MaterialTextureResource` | `class` | 4 | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 191 |
| `MaterialSamplerInfo` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 200 |
| `MaterialShaderSignature` | `class` | 4 | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 207 |
| `CompileProgressEventArgs` | `class` | 4 | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 216 |
| `ShaderGraphCompiler` | `class` | 9 | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 233 |
| `ShaderGraphDataType` | `enum` | 0 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 50 |
| `ShaderGraphPinDirection` | `enum` | 0 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 83 |
| `ShaderGraphTarget` | `enum` | 0 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 98 |
| `ShaderGraphPrecision` | `enum` | 0 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 125 |
| `ShaderGraphBlendMode` | `enum` | 0 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 136 |
| `ShaderGraphShadingModel` | `enum` | 0 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 153 |
| `ShaderGraphPin` | `class` | 19 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 183 |
| `ShaderGraphConnection` | `class` | 6 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 318 |
| `NodePreviewData` | `class` | 11 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 346 |
| `NodePreviewMode` | `enum` | 0 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 395 |
| `NodeCodegenContext` | `class` | 18 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 412 |
| `ShaderGraphNode` | `class` | 32 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 545 |
| `ShaderPropertyType` | `enum` | 0 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 689 |
| `ShaderProperty` | `class` | 20 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 715 |
| `ShaderSubGraph` | `class` | 8 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 821 |
| `ShaderSubGraphParameter` | `class` | 4 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 849 |
| `ShaderSubGraphOutput` | `class` | 3 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 858 |
| `ValidationErrorLevel` | `enum` | 0 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 870 |
| `ValidationError` | `class` | 6 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 878 |
| `ShaderGraphValidationResult` | `class` | 5 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 891 |
| `ShaderGraph` | `class` | 36 | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 931 |
| `ShaderGraphVersion` | `class` | 3 | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 52 |
| `ShaderGraphData` | `class` | 17 | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 69 |
| `NodeData` | `class` | 15 | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 91 |
| `PinData` | `class` | 13 | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 111 |
| `ConnectionData` | `class` | 6 | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 129 |
| `PropertyData` | `class` | 20 | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 140 |
| `SubGraphRefData` | `class` | 5 | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 165 |
| `ShaderGraphSerializer` | `class` | 13 | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 181 |
| `BinaryMathNode` | `class` | 4 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 37 |
| `UnaryMathNode` | `class` | 4 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 62 |
| `PositionNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 85 |
| `NormalNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 110 |
| `TangentNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 135 |
| `BitangentNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 147 |
| `UVNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 159 |
| `ColorNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 182 |
| `TimeNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 200 |
| `ViewDirectionNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 220 |
| `CameraPositionNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 238 |
| `ScreenPositionNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 250 |
| `ScreenUVNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 262 |
| `FragCoordNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 274 |
| `InstanceIDNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 286 |
| `VertexIDNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 298 |
| `CameraDepthTextureNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 310 |
| `CameraColorTextureNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 325 |
| `PropertyNode` | `class` | 4 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 340 |
| `Texture2DNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 367 |
| `TextureCubeNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 386 |
| `Texture2DArrayNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 404 |
| `SamplerStateNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 422 |
| `AddNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 447 |
| `SubtractNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 453 |
| `MultiplyNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 459 |
| `DivideNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 465 |
| `PowerNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 471 |
| `SquareRootNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 477 |
| `LogNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 483 |
| `ExpNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 489 |
| `AbsNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 495 |
| `FloorNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 501 |
| `CeilingNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 507 |
| `RoundNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 513 |
| `TruncateNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 519 |
| `FractionNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 525 |
| `SineNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 531 |
| `CosineNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 537 |
| `TanNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 543 |
| `ArcSineNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 549 |
| `ArcCosineNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 555 |
| `ArcTangentNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 561 |
| `ArcTangent2Node` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 567 |
| `MinNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 573 |
| `MaxNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 579 |
| `ClampNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 586 |
| `SaturateNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 600 |
| `LerpNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 607 |
| `InverseLerpNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 622 |
| `SmoothstepNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 637 |
| `StepNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 651 |
| `ModuloNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 657 |
| `FmodNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 663 |
| `FwidthNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 669 |
| `DDXNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 675 |
| `DDYNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 681 |
| `DeterminantNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 687 |
| `TransposeNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 698 |
| `InverseMatrixNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 709 |
| `NormalizeNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 720 |
| `LengthNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 731 |
| `DistanceNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 742 |
| `DotProductNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 754 |
| `CrossProductNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 766 |
| `ReflectNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 778 |
| `RefractNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 790 |
| `ProjectNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 804 |
| `UnprojectNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 817 |
| `FaceForwardNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 830 |
| `NegateNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 842 |
| `OneMinusNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 848 |
| `ReciprocalNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 854 |
| `RemainderNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 860 |
| `MapRangeNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 867 |
| `RandomRangeNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 891 |
| `NoiseNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 907 |
| `MakeVector2Node` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 938 |
| `MakeVector3Node` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 951 |
| `MakeVector4Node` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 965 |
| `MakeMatrixNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 980 |
| `BreakVector2Node` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 994 |
| `BreakVector3Node` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1011 |
| `BreakVector4Node` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1030 |
| `BreakMatrixNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1051 |
| `SwizzleNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1071 |
| `CombineNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1100 |
| `SplitNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1116 |
| `RotateNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1138 |
| `Rotate2DNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1160 |
| `Rotate3DNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1179 |
| `TransformNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1195 |
| `MatrixMultiplyNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1227 |
| `ViewMatrixNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1240 |
| `ProjectionMatrixNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1250 |
| `ViewProjectionMatrixNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1260 |
| `WorldMatrixNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1270 |
| `InverseViewMatrixNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1280 |
| `TextureSampleNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1295 |
| `TextureSampleLODNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1327 |
| `TextureSampleGradNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1352 |
| `TextureSampleLevelNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1377 |
| `TextureLoadNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1401 |
| `TextureStoreNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1421 |
| `TextureGatherNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1440 |
| `TextureSizeNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1463 |
| `TexelSizeNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1484 |
| `MipMapCountNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1503 |
| `TriplanarMappingNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1522 |
| `TextureArraySampleNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1547 |
| `PerlinNoiseNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1575 |
| `SimplexNoiseNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1588 |
| `ValueNoiseNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1601 |
| `WorleyNoiseNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1614 |
| `CellularNoiseNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1627 |
| `VoronoiNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1647 |
| `GradientNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1667 |
| `CheckerboardNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1693 |
| `StripeNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1714 |
| `GridNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1729 |
| `BrickNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1750 |
| `HexagonNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1770 |
| `CircleNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1784 |
| `FbmNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1798 |
| `ErosionNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1816 |
| `CurlNoiseNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1832 |
| `ColorToGrayscaleNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1849 |
| `GrayscaleToColorNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1860 |
| `HSVToRGBNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1870 |
| `RGBToHSVNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1881 |
| `BlendNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1893 |
| `ColorCorrectionNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1931 |
| `ChannelMixerNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1961 |
| `InvertColorsNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1980 |
| `PosterizeNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1992 |
| `TintNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2006 |
| `ReplaceColorNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2020 |
| `SRGBToLinearNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2041 |
| `LinearToSRGBNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2052 |
| `ACESNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2064 |
| `TonemapNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2076 |
| `AmbientLightNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2108 |
| `DirectionalLightNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2119 |
| `PointLightNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2134 |
| `SpotLightNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2157 |
| `FresnelNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2176 |
| `FresnelEffectNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2191 |
| `ReflectionProbeNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2207 |
| `PlanarReflectionNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2220 |
| `ReflectionVectorNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2232 |
| `RefractionVectorNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2245 |
| `PBRMasterNode` | `class` | 3 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2260 |
| `SubsurfaceScatteringNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2289 |
| `SheenNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2303 |
| `ClearCoatNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2316 |
| `AnisotropyNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2330 |
| `IridescenceNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2343 |
| `AmbientOcclusionNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2357 |
| `UVTransformNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2374 |
| `UVTileNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2401 |
| `ParallaxMappingNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2426 |
| `ParallaxOcclusionMappingNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2447 |
| `TangentToLocalNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2468 |
| `TangentToWorldNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2480 |
| `DepthFadeNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2493 |
| `DistanceCullNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2511 |
| `WorldAlignedTextureNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2524 |
| `WorldAlignedNormalNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2544 |
| `PositionBasedNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2562 |
| `BranchNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2580 |
| `SwitchNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2595 |
| `CompareNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2624 |
| `AllNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2653 |
| `AnyNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2664 |
| `NotNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2675 |
| `AndNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2686 |
| `OrNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2698 |
| `TernaryNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2711 |
| `PreviewNode` | `class` | 3 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2730 |
| `CommentNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2747 |
| `SubGraphNode` | `class` | 5 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2762 |
| `CustomFunctionNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2816 |
| `CodeNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2845 |
| `FunctionNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2867 |
| `LoopNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2890 |
| `ArrayNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2915 |
| `GetVarNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2935 |
| `SetVarNode` | `class` | 2 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2951 |
| `ShaderNodeRegistry` | `class` | 5 | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2976 |
