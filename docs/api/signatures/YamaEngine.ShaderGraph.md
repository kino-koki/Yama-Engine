# 签名倒排索引 · `YamaEngine.ShaderGraph`

> 895 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 895 |
| 不同成员名 | 558 |
| 涉及类型 | 237 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `ACESNode` | `ACESNode` | `ACESNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2066 |
| `AbsNode` | `AbsNode` | `AbsNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 497 |
| `AddDynamicKeyword` | `MaterialVariantManager` | `void AddDynamicKeyword(string name, bool defaultValue = false, string description = "")` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 927 |
| `AddError` | `ShaderGraphValidationResult` | `void AddError(string nodeId, string message, string pinId = "")` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 896 |
| `AddInfo` | `ShaderGraphValidationResult` | `void AddInfo(string nodeId, string message)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 914 |
| `AddInput` | `ShaderGraphNode` | `ShaderGraphPin AddInput(string name, ShaderGraphDataType dataType,` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 592 |
| `AddLevel` | `MaterialLOD` | `void AddLevel(float screenSize, ShaderGraph graph)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 751 |
| `AddNode` | `AddNode` | `AddNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 449 |
| `AddNode` | `MaterialEditor` | `ShaderGraphNode AddNode(string nodeType, Vector2 position)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 117 |
| `AddNode` | `ShaderGraph` | `void AddNode(ShaderGraphNode node)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 984 |
| `AddNodeAction` | `AddNodeAction` | `AddNodeAction(ShaderGraphNode node)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 351 |
| `AddOutput` | `ShaderGraphNode` | `ShaderGraphPin AddOutput(string name, ShaderGraphDataType dataType,` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 609 |
| `AddProperty` | `MaterialEditor` | `ShaderProperty AddProperty(string name, ShaderPropertyType type)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 199 |
| `AddProperty` | `ShaderGraph` | `void AddProperty(ShaderProperty prop)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1079 |
| `AddStaticKeyword` | `MaterialVariantManager` | `void AddStaticKeyword(string name, bool defaultValue = false, string description = "")` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 914 |
| `AddSubGraph` | `ShaderGraph` | `void AddSubGraph(ShaderSubGraph sub)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1094 |
| `AddWarning` | `ShaderGraphValidationResult` | `void AddWarning(string nodeId, string message, string pinId = "")` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 905 |
| `AlignSelectedNodes` | `MaterialEditor` | `void AlignSelectedNodes(NodeAlignment mode)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 291 |
| `AllNode` | `AllNode` | `AllNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2655 |
| `AlphaCutoff` | `ShaderGraph` | `float AlphaCutoff` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 961 |
| `AlphaCutoff` | `ShaderGraphData` | `float AlphaCutoff` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 81 |
| `AmbientColor` | `MaterialPreviewScene` | `Vector3 AmbientColor` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 505 |
| `AmbientLightNode` | `AmbientLightNode` | `AmbientLightNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2110 |
| `AmbientOcclusionNode` | `AmbientOcclusionNode` | `AmbientOcclusionNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2359 |
| `AndNode` | `AndNode` | `AndNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2688 |
| `AnisotropyNode` | `AnisotropyNode` | `AnisotropyNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2332 |
| `AnyNode` | `AnyNode` | `AnyNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2666 |
| `ApplyPreset` | `MaterialPreviewScene` | `void ApplyPreset(PreviewLightingEnvironment env)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 523 |
| `ArcCosineNode` | `ArcCosineNode` | `ArcCosineNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 557 |
| `ArcSineNode` | `ArcSineNode` | `ArcSineNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 551 |
| `ArcTangent2Node` | `ArcTangent2Node` | `ArcTangent2Node()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 569 |
| `ArcTangentNode` | `ArcTangentNode` | `ArcTangentNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 563 |
| `AreTypesCompatible` | `ShaderGraphPin` | `static bool AreTypesCompatible(ShaderGraphDataType source, ShaderGraphDataType target)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 279 |
| `ArrayNode` | `ArrayNode` | `ArrayNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2917 |
| `AutoCompile` | `MaterialEditor` | `bool AutoCompile` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 74 |
| `AutoRotate` | `MaterialPreview` | `bool AutoRotate` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 401 |
| `AutoRotateSpeed` | `MaterialPreview` | `float AutoRotateSpeed` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 404 |
| `BRDFLutPath` | `MaterialPreviewScene` | `string? BRDFLutPath` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 517 |
| `BackgroundColor` | `MaterialPreviewScene` | `Vector4 BackgroundColor` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 520 |
| `BinaryMathNode` | `BinaryMathNode` | `BinaryMathNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 41 |
| `BindProperty` | `PropertyNode` | `void BindProperty(ShaderProperty prop)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 349 |
| `BitangentNode` | `BitangentNode` | `BitangentNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 149 |
| `BlendMode` | `ShaderGraph` | `ShaderGraphBlendMode BlendMode` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 949 |
| `BlendMode` | `ShaderGraphData` | `string BlendMode` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 77 |
| `BlendNode` | `BlendNode` | `BlendNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1895 |
| `BoolDefault` | `PinData` | `bool BoolDefault` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 121 |
| `BoolDefaultValue` | `ShaderGraphPin` | `bool BoolDefaultValue` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 204 |
| `BoolValue` | `MaterialParameterValue` | `bool BoolValue` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 699 |
| `BoolValue` | `PropertyData` | `bool BoolValue` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 154 |
| `BoolValue` | `ShaderProperty` | `bool BoolValue` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 742 |
| `BranchNode` | `BranchNode` | `BranchNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2582 |
| `BreakMatrixNode` | `BreakMatrixNode` | `BreakMatrixNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1053 |
| `BreakVector2Node` | `BreakVector2Node` | `BreakVector2Node()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 996 |
| `BreakVector3Node` | `BreakVector3Node` | `BreakVector3Node()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1013 |
| `BreakVector4Node` | `BreakVector4Node` | `BreakVector4Node()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1032 |
| `BrickNode` | `BrickNode` | `BrickNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1752 |
| `CacheHit` | `ShaderGraphCompileResult` | `bool CacheHit` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 123 |
| `CachedVariantCount` | `ShaderGraphCompiler` | `int CachedVariantCount` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 724 |
| `CameraColorTextureNode` | `CameraColorTextureNode` | `CameraColorTextureNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 327 |
| `CameraDepthTextureNode` | `CameraDepthTextureNode` | `CameraDepthTextureNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 312 |
| `CameraDistance` | `MaterialPreview` | `float CameraDistance` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 407 |
| `CameraPitch` | `MaterialPreview` | `float CameraPitch` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 410 |
| `CameraPositionNode` | `CameraPositionNode` | `CameraPositionNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 240 |
| `CeilingNode` | `CeilingNode` | `CeilingNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 509 |
| `CellularNoiseNode` | `CellularNoiseNode` | `CellularNoiseNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1629 |
| `ChannelMixerNode` | `ChannelMixerNode` | `ChannelMixerNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1963 |
| `ChartData` | `NodePreviewData` | `float[]? ChartData` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 361 |
| `CheckerboardNode` | `CheckerboardNode` | `CheckerboardNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1695 |
| `ChildGuid` | `MaterialInheritance` | `string ChildGuid` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 716 |
| `CircleNode` | `CircleNode` | `CircleNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1786 |
| `ClampNode` | `ClampNode` | `ClampNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 588 |
| `ClearCache` | `ShaderGraphCompiler` | `void ClearCache()` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 706 |
| `ClearCoatNode` | `ClearCoatNode` | `ClearCoatNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2318 |
| `ClearSelection` | `MaterialEditor` | `void ClearSelection()` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 157 |
| `Clone` | `ShaderGraph` | `ShaderGraph Clone()` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1325 |
| `CodeLineCount` | `MaterialStats` | `int CodeLineCount` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 825 |
| `CodeNode` | `CodeNode` | `CodeNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2847 |
| `Collapsed` | `NodeData` | `bool Collapsed` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 102 |
| `Collapsed` | `ShaderGraphNode` | `bool Collapsed` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 569 |
| `ColorCorrectionNode` | `ColorCorrectionNode` | `ColorCorrectionNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1933 |
| `ColorNode` | `ColorNode` | `ColorNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 184 |
| `ColorTag` | `NodeData` | `string ColorTag` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 103 |
| `ColorTag` | `ShaderGraphNode` | `string ColorTag` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 572 |
| `ColorToGrayscaleNode` | `ColorToGrayscaleNode` | `ColorToGrayscaleNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1851 |
| `Column` | `MaterialCompileError` | `int Column` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 870 |
| `CombineNode` | `CombineNode` | `CombineNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1102 |
| `CombinedSource` | `HLSLGenerateResult` | `string? CombinedSource` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 113 |
| `Comment` | `NodeData` | `string Comment` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 104 |
| `Comment` | `ShaderGraphNode` | `string Comment` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 587 |
| `CommentNode` | `CommentNode` | `CommentNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2749 |
| `CompareNode` | `CompareNode` | `CompareNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2626 |
| `Compile` | `ShaderGraphCompiler` | `ShaderGraphCompileResult Compile(ShaderGraph graph, ShaderGraphCompileOptions? options = null)` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 256 |
| `CompileAllVariantsAsync` | `ShaderGraphCompiler` | `async Task<ShaderGraphCompileResult> CompileAllVariantsAsync(` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 350 |
| `CompileAsync` | `ShaderGraphCompiler` | `async Task<ShaderGraphCompileResult> CompileAsync(` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 338 |
| `CompileErrors` | `MaterialEditor` | `List<MaterialCompileError> CompileErrors` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 80 |
| `CompileTimeMs` | `MaterialStats` | `long CompileTimeMs` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 822 |
| `CompletedVariants` | `CompileProgressEventArgs` | `int CompletedVariants` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 220 |
| `ComputeHash` | `ShaderGraphSerializer` | `static string ComputeHash(ShaderGraph graph)` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 775 |
| `ComputePreview` | `PreviewNode` | `override NodePreviewData ComputePreview()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2740 |
| `ComputePreview` | `ShaderGraphNode` | `virtual NodePreviewData ComputePreview()` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 675 |
| `ComputeShader` | `ShaderGraphCompileResult` | `RHIShaderBytecode? ComputeShader` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 102 |
| `ComputeShaderSource` | `HLSLGenerateResult` | `string? ComputeShaderSource` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 101 |
| `ComputeThreadGroupSize` | `HLSLGenerateOptions` | `Vector3 ComputeThreadGroupSize` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 85 |
| `ComputeVariantCount` | `MaterialVariantManager` | `int ComputeVariantCount()` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 939 |
| `Configure` | `SubGraphNode` | `void Configure(ShaderSubGraph sub)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2772 |
| `Connect` | `MaterialEditor` | `ShaderGraphConnection? Connect(` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 164 |
| `Connect` | `ShaderGraph` | `ShaderGraphConnection? Connect(` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1020 |
| `Connection` | `ShaderGraphPin` | `ShaderGraphConnection? Connection` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 219 |
| `Connections` | `ShaderGraph` | `List<ShaderGraphConnection> Connections` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 967 |
| `Connections` | `ShaderGraphData` | `List<ConnectionData> Connections` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 83 |
| `ConstantBufferFields` | `MaterialParameterLayout` | `List<MaterialParameterField> ConstantBufferFields` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 162 |
| `ConstantBufferSize` | `MaterialParameterLayout` | `int ConstantBufferSize` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 171 |
| `ConstantBufferSize` | `MaterialStats` | `int ConstantBufferSize` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 834 |
| `ConstantFolding` | `HLSLGenerateOptions` | `bool ConstantFolding` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 67 |
| `ConstantFolding` | `ShaderGraphCompileOptions` | `bool ConstantFolding` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 59 |
| `CosineNode` | `CosineNode` | `CosineNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 539 |
| `Count` | `ShaderNodeRegistry` | `static int Count` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 3226 |
| `CreateDefaultGraph` | `MaterialEditor` | `static ShaderGraph CreateDefaultGraph()` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 99 |
| `CreateNode` | `ShaderNodeRegistry` | `static ShaderGraphNode? CreateNode(string nodeType)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 3207 |
| `CrossProductNode` | `CrossProductNode` | `CrossProductNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 768 |
| `CurlNoiseNode` | `CurlNoiseNode` | `CurlNoiseNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1834 |
| `Current` | `ShaderGraphVersion` | `const int Current = 3` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 55 |
| `CustomFunctionNode` | `CustomFunctionNode` | `CustomFunctionNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2818 |
| `DDXNode` | `DDXNode` | `DDXNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 677 |
| `DDYNode` | `DDYNode` | `DDYNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 683 |
| `DataType` | `PinData` | `string DataType` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 115 |
| `DataType` | `ShaderGraphPin` | `ShaderGraphDataType DataType` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 195 |
| `DataType` | `ShaderSubGraphOutput` | `ShaderGraphDataType DataType` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 861 |
| `DataType` | `ShaderSubGraphParameter` | `ShaderGraphDataType DataType` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 852 |
| `DataTypeToHlsl` | `ShaderGraphPin` | `static string DataTypeToHlsl(ShaderGraphDataType type)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 243 |
| `DeadCodeElimination` | `HLSLGenerateOptions` | `bool DeadCodeElimination` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 70 |
| `DeadCodeElimination` | `ShaderGraphCompileOptions` | `bool DeadCodeElimination` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 62 |
| `Debug` | `ShaderGraphCompileOptions` | `bool Debug` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 50 |
| `Declarations` | `HLSLGenerateResult` | `List<string> Declarations` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 116 |
| `Declarations` | `NodeCodegenContext` | `List<string> Declarations` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 427 |
| `DefW` | `PinData` | `float DefW` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 119 |
| `DefX` | `PinData` | `float DefX` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 116 |
| `DefY` | `PinData` | `float DefY` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 117 |
| `DefZ` | `PinData` | `float DefZ` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 118 |
| `DefaultHlslLiteral` | `ShaderGraphPin` | `string DefaultHlslLiteral` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 228 |
| `DefaultValue` | `MaterialKeyword` | `bool DefaultValue` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 999 |
| `DefaultValue` | `ShaderGraphPin` | `Vector4 DefaultValue` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 198 |
| `DefaultValue` | `ShaderSubGraphParameter` | `Vector4 DefaultValue` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 853 |
| `Defines` | `HLSLGenerateOptions` | `Dictionary<string, string> Defines` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 79 |
| `Defines` | `ShaderGraphCompileOptions` | `Dictionary<string, string> Defines` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 71 |
| `DeleteSelectedNodes` | `MaterialEditor` | `void DeleteSelectedNodes()` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 129 |
| `DepthFadeNode` | `DepthFadeNode` | `DepthFadeNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2495 |
| `Description` | `MaterialKeyword` | `string Description` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 1005 |
| `Description` | `NodeData` | `string Description` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 96 |
| `Description` | `ShaderGraph` | `string Description` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 940 |
| `Description` | `ShaderGraphData` | `string Description` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 74 |
| `Description` | `ShaderGraphNode` | `string Description` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 557 |
| `Description` | `ShaderSubGraph` | `string Description` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 830 |
| `Description` | `ShaderSubGraphOutput` | `string Description` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 862 |
| `Description` | `ShaderSubGraphParameter` | `string Description` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 854 |
| `Description` | `SubGraphRefData` | `string Description` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 169 |
| `DeterminantNode` | `DeterminantNode` | `DeterminantNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 689 |
| `Device` | `ShaderGraphCompileOptions` | `RHIDevice? Device` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 80 |
| `Device` | `ShaderGraphCompiler` | `RHIDevice? Device` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 236 |
| `Direction` | `ShaderGraphPin` | `ShaderGraphPinDirection Direction` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 192 |
| `DirectionalLightNode` | `DirectionalLightNode` | `DirectionalLightNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2121 |
| `Dirty` | `NodePreviewData` | `bool Dirty` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 364 |
| `Disconnect` | `MaterialEditor` | `void Disconnect(string connectionId)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 178 |
| `Disconnect` | `ShaderGraph` | `bool Disconnect(string connectionId)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1059 |
| `DisplayName` | `PropertyData` | `string DisplayName` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 144 |
| `DisplayName` | `ShaderProperty` | `string DisplayName` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 724 |
| `DistanceCullNode` | `DistanceCullNode` | `DistanceCullNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2513 |
| `DistanceNode` | `DistanceNode` | `DistanceNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 744 |
| `DivideNode` | `DivideNode` | `DivideNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 467 |
| `DomainShaderSource` | `HLSLGenerateResult` | `string? DomainShaderSource` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 107 |
| `DotProductNode` | `DotProductNode` | `DotProductNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 756 |
| `DoubleSided` | `ShaderGraph` | `bool DoubleSided` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 955 |
| `DoubleSided` | `ShaderGraphData` | `bool DoubleSided` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 79 |
| `DynamicKeywords` | `MaterialVariantManager` | `List<MaterialKeyword> DynamicKeywords` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 898 |
| `ElapsedMs` | `HLSLGenerateResult` | `long ElapsedMs` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 128 |
| `ElapsedMs` | `ShaderGraphCompileResult` | `long ElapsedMs` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 117 |
| `EmbedTextureAsBase64` | `ShaderGraphSerializer` | `static string EmbedTextureAsBase64(string texturePath)` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 631 |
| `Emit` | `NodeCodegenContext` | `void Emit(string statement)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 498 |
| `EmitDebugComments` | `HLSLGenerateOptions` | `bool EmitDebugComments` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 73 |
| `EmitDeclaration` | `NodeCodegenContext` | `void EmitDeclaration(string decl)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 501 |
| `Empty` | `NodePreviewData` | `static NodePreviewData Empty` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 366 |
| `EnableDithering` | `MaterialLODLevel` | `bool EnableDithering` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 791 |
| `EnableNodePreview` | `MaterialEditor` | `bool EnableNodePreview` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 71 |
| `Enabled` | `ConnectionData` | `bool Enabled` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 136 |
| `Enabled` | `NodeData` | `bool Enabled` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 101 |
| `Enabled` | `ShaderGraphConnection` | `bool Enabled` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 336 |
| `Enabled` | `ShaderGraphNode` | `bool Enabled` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 566 |
| `ErosionNode` | `ErosionNode` | `ErosionNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1818 |
| `ErrorCode` | `MaterialCompileError` | `string ErrorCode` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 873 |
| `ErrorMessage` | `HLSLGenerateResult` | `string ErrorMessage` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 125 |
| `Errors` | `ShaderGraphCompileResult` | `List<MaterialCompileError> Errors` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 111 |
| `Errors` | `ShaderGraphValidationResult` | `List<ValidationError> Errors` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 894 |
| `Errors` | `ShaderVariantCompileResult` | `List<MaterialCompileError> Errors` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 152 |
| `EstimatedInstructions` | `HLSLGenerateResult` | `int EstimatedInstructions` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 131 |
| `ExpNode` | `ExpNode` | `ExpNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 491 |
| `Expanded` | `ParameterGroup` | `bool Expanded` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 679 |
| `ExportCSharpScript` | `ShaderGraphSerializer` | `static void ExportCSharpScript(ShaderGraph graph, string path, string className = "GeneratedMaterial")` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 664 |
| `ExportHLSL` | `ShaderGraphSerializer` | `static void ExportHLSL(ShaderGraph graph, string path, HLSLGenerateOptions? options = null)` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 655 |
| `ExportMaterialInstance` | `ShaderGraphSerializer` | `static string ExportMaterialInstance(MaterialInstance instance)` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 726 |
| `ExportShGraph` | `ShaderGraphSerializer` | `static void ExportShGraph(ShaderGraph graph, string path, bool compress = false)` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 649 |
| `ExtractTextureFromBase64` | `ShaderGraphSerializer` | `static byte[] ExtractTextureFromBase64(string base64)` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 639 |
| `FaceForwardNode` | `FaceForwardNode` | `FaceForwardNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 832 |
| `FbmNode` | `FbmNode` | `FbmNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1800 |
| `FilePath` | `ShaderSubGraph` | `string FilePath` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 833 |
| `FilePath` | `SubGraphRefData` | `string FilePath` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 170 |
| `FindPinById` | `ShaderGraphNode` | `ShaderGraphPin? FindPinById(string pinId)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 633 |
| `FloorNode` | `FloorNode` | `FloorNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 503 |
| `FmodNode` | `FmodNode` | `FmodNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 665 |
| `FormatHlsl` | `HLSLGenerator` | `static string FormatHlsl(string source, string indent = "    ")` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 1187 |
| `FractionNode` | `FractionNode` | `FractionNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 527 |
| `FragCoordNode` | `FragCoordNode` | `FragCoordNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 276 |
| `FresnelEffectNode` | `FresnelEffectNode` | `FresnelEffectNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2193 |
| `FresnelNode` | `FresnelNode` | `FresnelNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2178 |
| `FromChart` | `NodePreviewData` | `static NodePreviewData FromChart(float[] data)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 387 |
| `FromColor` | `NodePreviewData` | `static NodePreviewData FromColor(Vector4 c)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 375 |
| `FromFile` | `ShaderGraphSerializer` | `static ShaderGraph FromFile(string path)` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 235 |
| `FromJson` | `ShaderGraphSerializer` | `static ShaderGraph FromJson(string json)` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 223 |
| `FromScalar` | `NodePreviewData` | `static NodePreviewData FromScalar(float v)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 368 |
| `FromTexture` | `NodePreviewData` | `static NodePreviewData FromTexture(string path)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 381 |
| `FunctionNode` | `FunctionNode` | `FunctionNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2869 |
| `FwidthNode` | `FwidthNode` | `FwidthNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 671 |
| `Generate` | `HLSLGenerator` | `HLSLGenerateResult Generate()` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 180 |
| `GenerateAllVariants` | `ShaderGraphCompileOptions` | `bool GenerateAllVariants` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 65 |
| `GenerateCode` | `AmbientLightNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2115 |
| `GenerateCode` | `AmbientOcclusionNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2365 |
| `GenerateCode` | `AnisotropyNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2339 |
| `GenerateCode` | `ArrayNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2924 |
| `GenerateCode` | `BinaryMathNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 51 |
| `GenerateCode` | `BitangentNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 154 |
| `GenerateCode` | `BlendNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1904 |
| `GenerateCode` | `BranchNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2590 |
| `GenerateCode` | `BreakMatrixNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1060 |
| `GenerateCode` | `BreakVector2Node` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1003 |
| `GenerateCode` | `BreakVector3Node` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1021 |
| `GenerateCode` | `BreakVector4Node` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1041 |
| `GenerateCode` | `BrickNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1759 |
| `GenerateCode` | `CameraColorTextureNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 332 |
| `GenerateCode` | `CameraDepthTextureNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 317 |
| `GenerateCode` | `CameraPositionNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 245 |
| `GenerateCode` | `CellularNoiseNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1637 |
| `GenerateCode` | `ChannelMixerNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1972 |
| `GenerateCode` | `CheckerboardNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1704 |
| `GenerateCode` | `CircleNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1793 |
| `GenerateCode` | `ClampNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 596 |
| `GenerateCode` | `ClearCoatNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2326 |
| `GenerateCode` | `CodeNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2854 |
| `GenerateCode` | `ColorCorrectionNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1945 |
| `GenerateCode` | `ColorNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 191 |
| `GenerateCode` | `CombineNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1111 |
| `GenerateCode` | `CommentNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2755 |
| `GenerateCode` | `CompareNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2634 |
| `GenerateCode` | `CurlNoiseNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1841 |
| `GenerateCode` | `CustomFunctionNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2826 |
| `GenerateCode` | `DepthFadeNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2501 |
| `GenerateCode` | `DirectionalLightNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2127 |
| `GenerateCode` | `DistanceCullNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2519 |
| `GenerateCode` | `ErosionNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1826 |
| `GenerateCode` | `FbmNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1810 |
| `GenerateCode` | `FragCoordNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 281 |
| `GenerateCode` | `FresnelEffectNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2202 |
| `GenerateCode` | `FresnelNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2186 |
| `GenerateCode` | `FunctionNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2877 |
| `GenerateCode` | `GetVarNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2943 |
| `GenerateCode` | `GradientNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1676 |
| `GenerateCode` | `GridNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1739 |
| `GenerateCode` | `HexagonNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1779 |
| `GenerateCode` | `InstanceIDNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 293 |
| `GenerateCode` | `InverseLerpNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 632 |
| `GenerateCode` | `InverseViewMatrixNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1287 |
| `GenerateCode` | `IridescenceNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2353 |
| `GenerateCode` | `LerpNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 617 |
| `GenerateCode` | `LoopNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2900 |
| `GenerateCode` | `MakeMatrixNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 989 |
| `GenerateCode` | `MakeVector2Node` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 947 |
| `GenerateCode` | `MakeVector3Node` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 961 |
| `GenerateCode` | `MakeVector4Node` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 976 |
| `GenerateCode` | `MapRangeNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 880 |
| `GenerateCode` | `MatrixMultiplyNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1236 |
| `GenerateCode` | `MipMapCountNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1511 |
| `GenerateCode` | `NoiseNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 917 |
| `GenerateCode` | `NormalNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 119 |
| `GenerateCode` | `PBRMasterNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2275 |
| `GenerateCode` | `ParallaxMappingNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2436 |
| `GenerateCode` | `ParallaxOcclusionMappingNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2458 |
| `GenerateCode` | `PerlinNoiseNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1584 |
| `GenerateCode` | `PlanarReflectionNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2228 |
| `GenerateCode` | `PointLightNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2144 |
| `GenerateCode` | `PositionBasedNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2571 |
| `GenerateCode` | `PositionNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 94 |
| `GenerateCode` | `PosterizeNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2001 |
| `GenerateCode` | `PreviewNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2738 |
| `GenerateCode` | `ProjectionMatrixNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1257 |
| `GenerateCode` | `PropertyNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 357 |
| `GenerateCode` | `RandomRangeNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 901 |
| `GenerateCode` | `ReflectionProbeNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2216 |
| `GenerateCode` | `ReflectionVectorNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2241 |
| `GenerateCode` | `RefractNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 800 |
| `GenerateCode` | `RefractionVectorNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2255 |
| `GenerateCode` | `ReplaceColorNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2031 |
| `GenerateCode` | `Rotate2DNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1169 |
| `GenerateCode` | `Rotate3DNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1189 |
| `GenerateCode` | `RotateNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1148 |
| `GenerateCode` | `SamplerStateNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 431 |
| `GenerateCode` | `ScreenPositionNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 257 |
| `GenerateCode` | `ScreenUVNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 269 |
| `GenerateCode` | `SetVarNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2960 |
| `GenerateCode` | `ShaderGraphNode` | `virtual void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 661 |
| `GenerateCode` | `SheenNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2312 |
| `GenerateCode` | `SimplexNoiseNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1597 |
| `GenerateCode` | `SmoothstepNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 647 |
| `GenerateCode` | `SplitNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1127 |
| `GenerateCode` | `SpotLightNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2166 |
| `GenerateCode` | `StripeNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1724 |
| `GenerateCode` | `SubGraphNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2790 |
| `GenerateCode` | `SubsurfaceScatteringNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2299 |
| `GenerateCode` | `SwitchNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2607 |
| `GenerateCode` | `SwizzleNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1080 |
| `GenerateCode` | `TangentNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 142 |
| `GenerateCode` | `TangentToLocalNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2476 |
| `GenerateCode` | `TangentToWorldNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2488 |
| `GenerateCode` | `TernaryNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2721 |
| `GenerateCode` | `TexelSizeNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1492 |
| `GenerateCode` | `Texture2DArrayNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 412 |
| `GenerateCode` | `Texture2DNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 376 |
| `GenerateCode` | `TextureArraySampleNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1558 |
| `GenerateCode` | `TextureCubeNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 394 |
| `GenerateCode` | `TextureGatherNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1450 |
| `GenerateCode` | `TextureLoadNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1411 |
| `GenerateCode` | `TextureSampleGradNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1364 |
| `GenerateCode` | `TextureSampleLODNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1338 |
| `GenerateCode` | `TextureSampleLevelNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1388 |
| `GenerateCode` | `TextureSampleNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1309 |
| `GenerateCode` | `TextureSizeNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1473 |
| `GenerateCode` | `TextureStoreNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1431 |
| `GenerateCode` | `TimeNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 210 |
| `GenerateCode` | `TintNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2015 |
| `GenerateCode` | `TonemapNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2086 |
| `GenerateCode` | `TransformNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1205 |
| `GenerateCode` | `TriplanarMappingNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1533 |
| `GenerateCode` | `UVNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 167 |
| `GenerateCode` | `UVTileNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2412 |
| `GenerateCode` | `UVTransformNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2386 |
| `GenerateCode` | `UnaryMathNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 74 |
| `GenerateCode` | `ValueNoiseNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1610 |
| `GenerateCode` | `VertexIDNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 305 |
| `GenerateCode` | `ViewDirectionNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 228 |
| `GenerateCode` | `ViewMatrixNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1247 |
| `GenerateCode` | `ViewProjectionMatrixNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1267 |
| `GenerateCode` | `VoronoiNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1657 |
| `GenerateCode` | `WorldAlignedNormalNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2552 |
| `GenerateCode` | `WorldAlignedTextureNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2533 |
| `GenerateCode` | `WorldMatrixNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1277 |
| `GenerateCode` | `WorleyNoiseNode` | `override void GenerateCode(NodeCodegenContext ctx)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1623 |
| `GenerateComputeShader` | `HLSLGenerateOptions` | `bool GenerateComputeShader` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 58 |
| `GenerateComputeShader` | `HLSLGenerator` | `string GenerateComputeShader(string evalCode = "")` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 641 |
| `GenerateDomainShader` | `HLSLGenerator` | `string GenerateDomainShader(string evalCode = "")` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 712 |
| `GenerateGeometryShader` | `HLSLGenerateOptions` | `bool GenerateGeometryShader` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 64 |
| `GenerateGeometryShader` | `HLSLGenerator` | `string GenerateGeometryShader(string evalCode = "")` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 743 |
| `GenerateHullShader` | `HLSLGenerator` | `string GenerateHullShader(string evalCode = "")` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 672 |
| `GeneratePixelShader` | `HLSLGenerateOptions` | `bool GeneratePixelShader` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 55 |
| `GeneratePixelShader` | `HLSLGenerator` | `string GeneratePixelShader(string evalCode = "")` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 542 |
| `GenerateTessellation` | `HLSLGenerateOptions` | `bool GenerateTessellation` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 61 |
| `GenerateVariants` | `MaterialVariantManager` | `List<HashSet<string>> GenerateVariants()` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 949 |
| `GenerateVertexShader` | `HLSLGenerateOptions` | `bool GenerateVertexShader` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 52 |
| `GenerateVertexShader` | `HLSLGenerator` | `string GenerateVertexShader(string evalCode = "")` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 492 |
| `GeometryShaderSource` | `HLSLGenerateResult` | `string? GeometryShaderSource` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 110 |
| `GetBoolMeta` | `ShaderGraphNode` | `bool GetBoolMeta(string key, bool def = false)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 648 |
| `GetCameraPosition` | `MaterialPreview` | `Vector3 GetCameraPosition()` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 481 |
| `GetCategory` | `ShaderNodeRegistry` | `static string GetCategory(string nodeType)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 3218 |
| `GetConnectionToInput` | `ShaderGraph` | `ShaderGraphConnection? GetConnectionToInput(string nodeId, string pinId)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1069 |
| `GetConnectionsFromOutput` | `ShaderGraph` | `IEnumerable<ShaderGraphConnection> GetConnectionsFromOutput(string nodeId, string pinId)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1073 |
| `GetDimension` | `ShaderGraphPin` | `static int GetDimension(ShaderGraphDataType type)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 263 |
| `GetErrorString` | `ShaderGraphCompileResult` | `string GetErrorString()` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 126 |
| `GetEvaluationOrder` | `ShaderGraph` | `List<ShaderGraphNode> GetEvaluationOrder()` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1300 |
| `GetFloatMeta` | `ShaderGraphNode` | `float GetFloatMeta(string key, float def = 0f)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 639 |
| `GetInput` | `NodeCodegenContext` | `string GetInput(string pinName)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 450 |
| `GetInputPin` | `ShaderGraphNode` | `ShaderGraphPin? GetInputPin(string name)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 625 |
| `GetInputPinObj` | `NodeCodegenContext` | `ShaderGraphPin? GetInputPinObj(string pinName)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 459 |
| `GetIntMeta` | `ShaderGraphNode` | `int GetIntMeta(string key, int def = 0)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 651 |
| `GetNode` | `ShaderGraph` | `ShaderGraphNode? GetNode(string nodeId)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1008 |
| `GetNodesInRect` | `MaterialEditor` | `List<ShaderGraphNode> GetNodesInRect(Vector2 min, Vector2 max)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 283 |
| `GetOutput` | `NodeCodegenContext` | `string? GetOutput(string pinName)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 491 |
| `GetOutputNames` | `NodeCodegenContext` | `IEnumerable<string> GetOutputNames()` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 495 |
| `GetOutputNode` | `ShaderGraph` | `ShaderGraphNode? GetOutputNode()` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1016 |
| `GetOutputPin` | `ShaderGraphNode` | `ShaderGraphPin? GetOutputPin(string name)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 629 |
| `GetProperty` | `ShaderGraph` | `ShaderProperty? GetProperty(string name)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1088 |
| `GetReachableNodes` | `ShaderGraph` | `List<ShaderGraphNode> GetReachableNodes(string startNodeId)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1228 |
| `GetRegisteredTypes` | `ShaderNodeRegistry` | `static IEnumerable<string> GetRegisteredTypes()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 3215 |
| `GetStringMeta` | `ShaderGraphNode` | `string GetStringMeta(string key, string def = "")` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 645 |
| `GetSummary` | `MaterialStats` | `string GetSummary()` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 837 |
| `GetTargetProfile` | `HLSLGenerator` | `static string GetTargetProfile(RHIShaderStage stage, RHIShaderModel sm)` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 1169 |
| `GetTransitionFactor` | `MaterialLOD` | `float GetTransitionFactor(float screenSize)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 774 |
| `GetTypesByCategory` | `ShaderNodeRegistry` | `static IEnumerable<string> GetTypesByCategory(string category)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 3222 |
| `GetVarNode` | `GetVarNode` | `GetVarNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2937 |
| `GetVectorMeta` | `ShaderGraphNode` | `Vector4 GetVectorMeta(string key, Vector4 def = default)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 642 |
| `GradientNode` | `GradientNode` | `GradientNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1669 |
| `Graph` | `MaterialEditor` | `ShaderGraph Graph` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 44 |
| `Graph` | `MaterialLODLevel` | `ShaderGraph? Graph` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 790 |
| `Graph` | `NodeCodegenContext` | `ShaderGraph Graph` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 415 |
| `Graph` | `ShaderSubGraph` | `ShaderGraph? Graph` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 842 |
| `GrayscaleToColorNode` | `GrayscaleToColorNode` | `GrayscaleToColorNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1862 |
| `GridNode` | `GridNode` | `GridNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1731 |
| `Group` | `MaterialKeyword` | `string Group` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 1008 |
| `Group` | `PropertyData` | `string Group` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 159 |
| `Group` | `ShaderProperty` | `string Group` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 757 |
| `Groups` | `MaterialParameterPanel` | `List<ParameterGroup> Groups` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 567 |
| `Guid` | `ShaderGraph` | `string Guid` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 934 |
| `Guid` | `ShaderGraphData` | `string Guid` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 72 |
| `Guid` | `ShaderSubGraph` | `string Guid` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 824 |
| `Guid` | `SubGraphRefData` | `string Guid` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 167 |
| `HLSLGenerator` | `HLSLGenerator` | `HLSLGenerator(ShaderGraph graph, HLSLGenerateOptions? options = null)` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 171 |
| `HLSLSource` | `ShaderGraphCompileResult` | `string? HLSLSource` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 93 |
| `HLSLSource` | `ShaderVariantCompileResult` | `string? HLSLSource` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 155 |
| `HSVToRGBNode` | `HSVToRGBNode` | `HSVToRGBNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1872 |
| `HasCycle` | `ShaderGraph` | `bool HasCycle()` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1189 |
| `HexagonNode` | `HexagonNode` | `HexagonNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1772 |
| `HlslDefaultValue` | `ShaderProperty` | `string HlslDefaultValue` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 796 |
| `HlslType` | `MaterialParameterField` | `string HlslType` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 184 |
| `HlslType` | `MaterialShaderSignature` | `string HlslType` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 211 |
| `HlslType` | `ShaderGraphPin` | `string HlslType` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 225 |
| `HlslType` | `ShaderProperty` | `string HlslType` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 781 |
| `HullShaderSource` | `HLSLGenerateResult` | `string? HullShaderSource` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 104 |
| `IBLTexturePath` | `MaterialPreview` | `string? IBLTexturePath` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 416 |
| `Id` | `ConnectionData` | `string Id` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 131 |
| `Id` | `NodeData` | `string Id` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 93 |
| `Id` | `PinData` | `string Id` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 113 |
| `Id` | `PropertyData` | `string Id` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 142 |
| `Id` | `ShaderGraphConnection` | `string Id` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 321 |
| `Id` | `ShaderGraphNode` | `string Id` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 548 |
| `Id` | `ShaderGraphPin` | `string Id` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 186 |
| `Id` | `ShaderProperty` | `string Id` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 718 |
| `ImportMaterialInstance` | `ShaderGraphSerializer` | `static MaterialInstance ImportMaterialInstance(string json)` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 732 |
| `Includes` | `HLSLGenerateOptions` | `List<string> Includes` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 82 |
| `Indent` | `HLSLGenerateOptions` | `string Indent` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 88 |
| `Inherit` | `MaterialInheritance` | `ShaderGraph Inherit(ShaderGraph parent, MaterialInstance overrides)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 722 |
| `InputPins` | `NodeData` | `List<PinData> InputPins` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 105 |
| `InputPins` | `ShaderGraphNode` | `List<ShaderGraphPin> InputPins` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 575 |
| `InstanceIDNode` | `InstanceIDNode` | `InstanceIDNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 288 |
| `IntDefault` | `PinData` | `int IntDefault` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 120 |
| `IntDefaultValue` | `ShaderGraphPin` | `int IntDefaultValue` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 201 |
| `IntValue` | `MaterialParameterValue` | `int IntValue` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 700 |
| `IntValue` | `PropertyData` | `int IntValue` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 155 |
| `IntValue` | `ShaderProperty` | `int IntValue` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 745 |
| `InvalidateCache` | `ShaderGraphCompiler` | `void InvalidateCache(string graphHash)` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 713 |
| `InverseLerpNode` | `InverseLerpNode` | `InverseLerpNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 624 |
| `InverseMatrixNode` | `InverseMatrixNode` | `InverseMatrixNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 711 |
| `InverseViewMatrixNode` | `InverseViewMatrixNode` | `InverseViewMatrixNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1282 |
| `InvertColorsNode` | `InvertColorsNode` | `InvertColorsNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1982 |
| `IridescenceNode` | `IridescenceNode` | `IridescenceNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2345 |
| `IrradianceMapPath` | `MaterialPreviewScene` | `string? IrradianceMapPath` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 511 |
| `IsDirty` | `MaterialEditor` | `bool IsDirty` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 87 |
| `IsDirty` | `MaterialPreview` | `bool IsDirty` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 425 |
| `IsLoaded` | `ShaderSubGraph` | `bool IsLoaded` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 845 |
| `IsMasterNode` | `PBRMasterNode` | `override bool IsMasterNode` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2274 |
| `IsMasterNode` | `ShaderGraphNode` | `virtual bool IsMasterNode` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 681 |
| `IsStatic` | `MaterialKeyword` | `bool IsStatic` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 1002 |
| `IsTexture` | `ShaderProperty` | `bool IsTexture` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 808 |
| `IsTextureType` | `ShaderGraphPin` | `static bool IsTextureType(ShaderGraphDataType type)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 305 |
| `IsValid` | `ShaderGraphValidationResult` | `bool IsValid` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 893 |
| `Keywords` | `HLSLGenerateOptions` | `HashSet<string> Keywords` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 76 |
| `Keywords` | `NodeCodegenContext` | `HashSet<string> Keywords` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 424 |
| `Keywords` | `ShaderGraph` | `List<string> Keywords` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 976 |
| `Keywords` | `ShaderGraphCompileOptions` | `HashSet<string>? Keywords` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 68 |
| `Keywords` | `ShaderGraphData` | `List<string> Keywords` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 86 |
| `Keywords` | `ShaderVariantCompileResult` | `HashSet<string> Keywords` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 137 |
| `LODIndex` | `MaterialLODLevel` | `int LODIndex` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 788 |
| `LastStats` | `MaterialEditor` | `MaterialStats? LastStats` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 77 |
| `LengthNode` | `LengthNode` | `LengthNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 733 |
| `LerpNode` | `LerpNode` | `LerpNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 609 |
| `Level` | `MaterialCompileError` | `ValidationErrorLevel Level` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 855 |
| `Level` | `ValidationError` | `ValidationErrorLevel Level` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 880 |
| `Levels` | `MaterialLOD` | `List<MaterialLODLevel> Levels` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 748 |
| `Lighting` | `MaterialPreview` | `PreviewLightingEnvironment Lighting` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 395 |
| `Line` | `MaterialCompileError` | `int Line` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 867 |
| `Line` | `ValidationError` | `int Line` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 884 |
| `LinearToSRGBNode` | `LinearToSRGBNode` | `LinearToSRGBNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2054 |
| `LoadGraph` | `MaterialEditor` | `void LoadGraph(ShaderGraph graph)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 271 |
| `LogNode` | `LogNode` | `LogNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 485 |
| `LoopNode` | `LoopNode` | `LoopNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2892 |
| `MakeMatrixNode` | `MakeMatrixNode` | `MakeMatrixNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 982 |
| `MakeVector2Node` | `MakeVector2Node` | `MakeVector2Node()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 940 |
| `MakeVector3Node` | `MakeVector3Node` | `MakeVector3Node()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 953 |
| `MakeVector4Node` | `MakeVector4Node` | `MakeVector4Node()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 967 |
| `MapRangeNode` | `MapRangeNode` | `MapRangeNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 869 |
| `MarkDirty` | `MaterialPreview` | `void MarkDirty()` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 442 |
| `MaterialEditor` | `MaterialEditor` | `MaterialEditor(ShaderGraph? graph = null)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 90 |
| `MaterialParameterPanel` | `MaterialParameterPanel` | `MaterialParameterPanel(ShaderGraph graph)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 569 |
| `MaterialPreview` | `MaterialPreview` | `MaterialPreview(ShaderGraph graph)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 430 |
| `MaterialVariantManager` | `MaterialVariantManager` | `MaterialVariantManager(ShaderGraph graph)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 903 |
| `MatrixMultiplyNode` | `MatrixMultiplyNode` | `MatrixMultiplyNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1229 |
| `MaxNode` | `MaxNode` | `MaxNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 581 |
| `MaxValue` | `PropertyData` | `float MaxValue` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 157 |
| `MaxValue` | `ShaderProperty` | `float MaxValue` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 751 |
| `MaxVariantCount` | `MaterialVariantManager` | `int MaxVariantCount` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 901 |
| `Message` | `MaterialCompileError` | `string Message` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 858 |
| `Message` | `ValidationError` | `string Message` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 883 |
| `Metadata` | `NodeData` | `Dictionary<string, JsonElement> Metadata` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 107 |
| `Metadata` | `ShaderGraphNode` | `Dictionary<string, object> Metadata` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 584 |
| `MinNode` | `MinNode` | `MinNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 575 |
| `MinValue` | `PropertyData` | `float MinValue` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 156 |
| `MinValue` | `ShaderProperty` | `float MinValue` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 748 |
| `Minimum` | `ShaderGraphVersion` | `const int Minimum = 1` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 58 |
| `MipMapCountNode` | `MipMapCountNode` | `MipMapCountNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1505 |
| `Mode` | `NodePreviewData` | `NodePreviewMode Mode` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 349 |
| `ModelType` | `MaterialPreview` | `PreviewModelType ModelType` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 392 |
| `ModuloNode` | `ModuloNode` | `ModuloNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 659 |
| `MoveSelectedNodes` | `MaterialEditor` | `void MoveSelectedNodes(Vector2 delta)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 186 |
| `MoveToGroup` | `MaterialParameterPanel` | `void MoveToGroup(string propertyName, string groupName)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 646 |
| `MultiplyNode` | `MultiplyNode` | `MultiplyNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 461 |
| `Name` | `MaterialKeyword` | `string Name` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 996 |
| `Name` | `MaterialParameterField` | `string Name` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 183 |
| `Name` | `MaterialSamplerInfo` | `string Name` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 202 |
| `Name` | `MaterialShaderSignature` | `string Name` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 209 |
| `Name` | `MaterialTextureResource` | `string Name` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 193 |
| `Name` | `ParameterGroup` | `string Name` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 678 |
| `Name` | `PinData` | `string Name` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 114 |
| `Name` | `PropertyData` | `string Name` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 143 |
| `Name` | `ShaderGraph` | `string Name` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 937 |
| `Name` | `ShaderGraphData` | `string Name` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 73 |
| `Name` | `ShaderGraphPin` | `string Name` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 189 |
| `Name` | `ShaderProperty` | `string Name` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 721 |
| `Name` | `ShaderSubGraph` | `string Name` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 827 |
| `Name` | `ShaderSubGraphOutput` | `string Name` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 860 |
| `Name` | `ShaderSubGraphParameter` | `string Name` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 851 |
| `Name` | `SubGraphRefData` | `string Name` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 168 |
| `NegateNode` | `NegateNode` | `NegateNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 844 |
| `Node` | `NodeCodegenContext` | `ShaderGraphNode Node` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 418 |
| `NodeCodegenContext` | `NodeCodegenContext` | `NodeCodegenContext(ShaderGraph graph, ShaderGraphNode node)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 438 |
| `NodeCount` | `MaterialStats` | `int NodeCount` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 828 |
| `NodeFunctions` | `HLSLGenerateResult` | `List<string> NodeFunctions` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 119 |
| `NodeId` | `MaterialCompileError` | `string NodeId` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 861 |
| `NodeId` | `ValidationError` | `string NodeId` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 881 |
| `NodePreview` | `ShaderGraphNode` | `NodePreviewData NodePreview` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 581 |
| `NodeType` | `ShaderGraphNode` | `string NodeType` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 551 |
| `Nodes` | `ShaderGraph` | `List<ShaderGraphNode> Nodes` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 964 |
| `Nodes` | `ShaderGraphData` | `List<NodeData> Nodes` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 82 |
| `NoiseNode` | `NoiseNode` | `NoiseNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 909 |
| `NormalNode` | `NormalNode` | `NormalNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 112 |
| `NormalizeNode` | `NormalizeNode` | `NormalizeNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 722 |
| `NotNode` | `NotNode` | `NotNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2677 |
| `Offset` | `MaterialParameterField` | `int Offset` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 185 |
| `OneMinusNode` | `OneMinusNode` | `OneMinusNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 850 |
| `Op` | `ACESNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2072 |
| `Op` | `AbsNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 498 |
| `Op` | `AddNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 450 |
| `Op` | `AllNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2661 |
| `Op` | `AndNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2695 |
| `Op` | `AnyNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2672 |
| `Op` | `ArcCosineNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 558 |
| `Op` | `ArcSineNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 552 |
| `Op` | `ArcTangent2Node` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 570 |
| `Op` | `ArcTangentNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 564 |
| `Op` | `BinaryMathNode` | `abstract string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 49 |
| `Op` | `CeilingNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 510 |
| `Op` | `ColorToGrayscaleNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1857 |
| `Op` | `CosineNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 540 |
| `Op` | `CrossProductNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 775 |
| `Op` | `DDXNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 678 |
| `Op` | `DDYNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 684 |
| `Op` | `DeterminantNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 695 |
| `Op` | `DistanceNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 751 |
| `Op` | `DivideNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 468 |
| `Op` | `DotProductNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 763 |
| `Op` | `ExpNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 492 |
| `Op` | `FaceForwardNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 839 |
| `Op` | `FloorNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 504 |
| `Op` | `FmodNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 666 |
| `Op` | `FractionNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 528 |
| `Op` | `FwidthNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 672 |
| `Op` | `GrayscaleToColorNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1867 |
| `Op` | `HSVToRGBNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1878 |
| `Op` | `InverseMatrixNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 717 |
| `Op` | `InvertColorsNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1988 |
| `Op` | `LengthNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 739 |
| `Op` | `LinearToSRGBNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2060 |
| `Op` | `LogNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 486 |
| `Op` | `MaxNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 582 |
| `Op` | `MinNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 576 |
| `Op` | `ModuloNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 660 |
| `Op` | `MultiplyNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 462 |
| `Op` | `NegateNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 845 |
| `Op` | `NormalizeNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 728 |
| `Op` | `NotNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2683 |
| `Op` | `OneMinusNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 851 |
| `Op` | `OrNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2707 |
| `Op` | `PowerNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 474 |
| `Op` | `ProjectNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 813 |
| `Op` | `RGBToHSVNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1889 |
| `Op` | `ReciprocalNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 857 |
| `Op` | `ReflectNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 787 |
| `Op` | `RemainderNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 863 |
| `Op` | `RoundNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 516 |
| `Op` | `SRGBToLinearNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2049 |
| `Op` | `SaturateNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 603 |
| `Op` | `SineNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 534 |
| `Op` | `SquareRootNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 480 |
| `Op` | `StepNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 654 |
| `Op` | `SubtractNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 456 |
| `Op` | `TanNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 546 |
| `Op` | `TransposeNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 706 |
| `Op` | `TruncateNode` | `override string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 522 |
| `Op` | `UnaryMathNode` | `abstract string Op(string x)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 72 |
| `Op` | `UnprojectNode` | `override string Op(string a, string b)` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 826 |
| `OptimizationLevel` | `ShaderGraphCompileOptions` | `int OptimizationLevel` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 56 |
| `Optimize` | `ShaderGraphCompileOptions` | `bool Optimize` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 53 |
| `OrNode` | `OrNode` | `OrNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2700 |
| `OutputNodeId` | `ShaderGraph` | `string? OutputNodeId` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 979 |
| `OutputNodeId` | `ShaderGraphData` | `string? OutputNodeId` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 87 |
| `OutputPins` | `NodeData` | `List<PinData> OutputPins` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 106 |
| `OutputPins` | `ShaderGraphNode` | `List<ShaderGraphPin> OutputPins` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 578 |
| `Outputs` | `ShaderSubGraph` | `List<ShaderSubGraphOutput> Outputs` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 839 |
| `OverriddenProperties` | `MaterialInheritance` | `HashSet<string> OverriddenProperties` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 719 |
| `PBRMasterNode` | `PBRMasterNode` | `PBRMasterNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2262 |
| `PSInstructionCount` | `MaterialStats` | `int PSInstructionCount` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 807 |
| `PSOutputs` | `MaterialParameterLayout` | `List<MaterialShaderSignature> PSOutputs` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 177 |
| `PSRegisterCount` | `MaterialStats` | `int PSRegisterCount` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 813 |
| `Pan` | `MaterialEditor` | `Vector2 Pan` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 65 |
| `ParallaxMappingNode` | `ParallaxMappingNode` | `ParallaxMappingNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2428 |
| `ParallaxOcclusionMappingNode` | `ParallaxOcclusionMappingNode` | `ParallaxOcclusionMappingNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2449 |
| `ParameterLayout` | `ShaderGraphCompileResult` | `MaterialParameterLayout? ParameterLayout` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 120 |
| `ParameterPanel` | `MaterialEditor` | `MaterialParameterPanel ParameterPanel` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 50 |
| `Parameters` | `ShaderSubGraph` | `List<ShaderSubGraphParameter> Parameters` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 836 |
| `ParentGuid` | `MaterialInheritance` | `string ParentGuid` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 713 |
| `PerlinNoiseNode` | `PerlinNoiseNode` | `PerlinNoiseNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1577 |
| `PinId` | `MaterialCompileError` | `string PinId` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 864 |
| `PinId` | `ValidationError` | `string PinId` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 882 |
| `PixelShader` | `ShaderGraphCompileResult` | `RHIShaderBytecode? PixelShader` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 99 |
| `PixelShader` | `ShaderVariantCompileResult` | `RHIShaderBytecode? PixelShader` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 146 |
| `PixelShaderSource` | `HLSLGenerateResult` | `string? PixelShaderSource` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 98 |
| `PlanarReflectionNode` | `PlanarReflectionNode` | `PlanarReflectionNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2222 |
| `PointLightNode` | `PointLightNode` | `PointLightNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2136 |
| `PosX` | `NodeData` | `float PosX` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 97 |
| `PosY` | `NodeData` | `float PosY` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 98 |
| `Position` | `ShaderGraphNode` | `Vector2 Position` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 560 |
| `PositionBasedNode` | `PositionBasedNode` | `PositionBasedNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2564 |
| `PositionNode` | `PositionNode` | `PositionNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 87 |
| `PosterizeNode` | `PosterizeNode` | `PosterizeNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1994 |
| `PowerNode` | `PowerNode` | `PowerNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 473 |
| `Precision` | `NodeCodegenContext` | `ShaderGraphPrecision Precision` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 421 |
| `Precision` | `ShaderGraph` | `ShaderGraphPrecision Precision` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 946 |
| `Precision` | `ShaderGraphData` | `string Precision` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 76 |
| `PrecisionPrefix` | `NodeCodegenContext` | `string PrecisionPrefix` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 508 |
| `PrefilterMapPath` | `MaterialPreviewScene` | `string? PrefilterMapPath` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 514 |
| `Preview` | `MaterialEditor` | `MaterialPreview Preview` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 47 |
| `Preview` | `ShaderGraphPin` | `NodePreviewData? Preview` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 222 |
| `PreviewNode` | `PreviewNode` | `PreviewNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2732 |
| `PreviewPixels` | `MaterialPreview` | `byte[]? PreviewPixels` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 428 |
| `PreviewSize` | `MaterialPreview` | `Vector2 PreviewSize` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 413 |
| `Progress` | `CompileProgressEventArgs` | `float Progress` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 218 |
| `ProgressChanged` | `ShaderGraphCompiler` | `event EventHandler<CompileProgressEventArgs>? ProgressChanged` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 245 |
| `ProjectNode` | `ProjectNode` | `ProjectNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 806 |
| `ProjectionMatrixNode` | `ProjectionMatrixNode` | `ProjectionMatrixNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1252 |
| `Properties` | `ParameterGroup` | `List<ShaderProperty> Properties` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 680 |
| `Properties` | `ShaderGraph` | `List<ShaderProperty> Properties` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 970 |
| `Properties` | `ShaderGraphData` | `List<PropertyData> Properties` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 84 |
| `PropertyCount` | `MaterialStats` | `int PropertyCount` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 831 |
| `PropertyName` | `PropertyNode` | `string PropertyName` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 342 |
| `PropertyNode` | `PropertyNode` | `PropertyNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 344 |
| `PropertyType` | `PropertyData` | `string PropertyType` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 146 |
| `PropertyType` | `ShaderProperty` | `ShaderPropertyType PropertyType` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 730 |
| `RGBToHSVNode` | `RGBToHSVNode` | `RGBToHSVNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1883 |
| `RandomRangeNode` | `RandomRangeNode` | `RandomRangeNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 893 |
| `ReciprocalNode` | `ReciprocalNode` | `ReciprocalNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 856 |
| `Redo` | `AddNodeAction` | `override void Redo(ShaderGraph graph)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 353 |
| `Redo` | `EditorAction` | `abstract void Redo(ShaderGraph graph)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 344 |
| `Redo` | `MaterialEditor` | `bool Redo()` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 254 |
| `ReferenceType` | `SubGraphRefData` | `string ReferenceType` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 171 |
| `ReflectNode` | `ReflectNode` | `ReflectNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 780 |
| `ReflectionProbeNode` | `ReflectionProbeNode` | `ReflectionProbeNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2209 |
| `ReflectionVectorNode` | `ReflectionVectorNode` | `ReflectionVectorNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2234 |
| `RefractNode` | `RefractNode` | `RefractNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 792 |
| `RefractionVectorNode` | `RefractionVectorNode` | `RefractionVectorNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2247 |
| `Refresh` | `MaterialParameterPanel` | `void Refresh()` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 582 |
| `Register` | `MaterialShaderSignature` | `int Register` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 212 |
| `RegisterSlot` | `MaterialParameterField` | `int RegisterSlot` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 187 |
| `RegisterSlot` | `MaterialSamplerInfo` | `int RegisterSlot` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 203 |
| `RegisterSlot` | `MaterialTextureResource` | `int RegisterSlot` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 195 |
| `RemainderNode` | `RemainderNode` | `RemainderNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 862 |
| `RemoveKeyword` | `MaterialVariantManager` | `void RemoveKeyword(string name)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 984 |
| `RemoveNode` | `ShaderGraph` | `bool RemoveNode(string nodeId)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 995 |
| `RemoveProperty` | `MaterialEditor` | `void RemoveProperty(string propertyId)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 215 |
| `Reorder` | `MaterialParameterPanel` | `void Reorder(string propertyName, int newSortOrder)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 657 |
| `ReplaceColorNode` | `ReplaceColorNode` | `ReplaceColorNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2022 |
| `RequestRecompile` | `MaterialEditor` | `void RequestRecompile()` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 227 |
| `Required` | `PinData` | `bool Required` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 123 |
| `Required` | `ShaderGraphPin` | `bool Required` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 210 |
| `ResetCamera` | `MaterialPreview` | `void ResetCamera()` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 459 |
| `ResolveSubGraphPath` | `ShaderGraphSerializer` | `static string ResolveSubGraphPath(string referencePath, string baseDirectory,` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 601 |
| `ResultType` | `BinaryMathNode` | `ShaderGraphDataType ResultType` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 39 |
| `ResultType` | `UnaryMathNode` | `ShaderGraphDataType ResultType` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 64 |
| `Rotate2DNode` | `Rotate2DNode` | `Rotate2DNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1162 |
| `Rotate3DNode` | `Rotate3DNode` | `Rotate3DNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1181 |
| `RotateNode` | `RotateNode` | `RotateNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1140 |
| `RotationY` | `MaterialPreview` | `float RotationY` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 398 |
| `RoundNode` | `RoundNode` | `RoundNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 515 |
| `SRGBToLinearNode` | `SRGBToLinearNode` | `SRGBToLinearNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2043 |
| `SamplerStateNode` | `SamplerStateNode` | `SamplerStateNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 424 |
| `Samplers` | `MaterialParameterLayout` | `List<MaterialSamplerInfo> Samplers` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 168 |
| `SaturateNode` | `SaturateNode` | `SaturateNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 602 |
| `ScalarValue` | `MaterialParameterValue` | `float ScalarValue` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 696 |
| `ScalarValue` | `NodePreviewData` | `float ScalarValue` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 352 |
| `ScalarValue` | `PropertyData` | `float ScalarValue` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 147 |
| `ScalarValue` | `ShaderProperty` | `float ScalarValue` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 733 |
| `ScreenPositionNode` | `ScreenPositionNode` | `ScreenPositionNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 252 |
| `ScreenSize` | `MaterialLODLevel` | `float ScreenSize` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 789 |
| `ScreenUVNode` | `ScreenUVNode` | `ScreenUVNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 264 |
| `SelectAll` | `MaterialEditor` | `void SelectAll()` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 149 |
| `SelectLOD` | `MaterialLOD` | `MaterialLODLevel? SelectLOD(float screenSize)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 763 |
| `SelectNode` | `MaterialEditor` | `void SelectNode(string nodeId, bool additive = false)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 142 |
| `SelectVariant` | `MaterialVariantManager` | `HashSet<string> SelectVariant(Dictionary<string, bool> staticSwitchValues)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 970 |
| `SelectedConnectionId` | `MaterialEditor` | `string? SelectedConnectionId` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 59 |
| `SelectedNodeIds` | `MaterialEditor` | `HashSet<string> SelectedNodeIds` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 56 |
| `Semantic` | `MaterialShaderSignature` | `string Semantic` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 210 |
| `SetBool` | `MaterialParameterPanel` | `void SetBool(string propertyName, bool value)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 635 |
| `SetBoolMeta` | `ShaderGraphNode` | `void SetBoolMeta(string key, bool v)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 650 |
| `SetFloatMeta` | `ShaderGraphNode` | `void SetFloatMeta(string key, float v)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 641 |
| `SetGraph` | `MaterialParameterPanel` | `void SetGraph(ShaderGraph graph)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 575 |
| `SetGraph` | `MaterialPreview` | `void SetGraph(ShaderGraph graph)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 435 |
| `SetGraph` | `MaterialVariantManager` | `void SetGraph(ShaderGraph graph)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 908 |
| `SetInput` | `NodeCodegenContext` | `void SetInput(string pinName, string expr)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 445 |
| `SetIntMeta` | `ShaderGraphNode` | `void SetIntMeta(string key, int v)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 653 |
| `SetLighting` | `MaterialPreview` | `void SetLighting(PreviewLightingEnvironment env)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 474 |
| `SetModel` | `MaterialPreview` | `void SetModel(PreviewModelType type)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 467 |
| `SetOutput` | `NodeCodegenContext` | `void SetOutput(string pinName, string expr)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 488 |
| `SetOutputNode` | `ShaderGraph` | `void SetOutputNode(ShaderGraphNode node)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1440 |
| `SetScalar` | `MaterialParameterPanel` | `void SetScalar(string propertyName, float value)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 602 |
| `SetStringMeta` | `ShaderGraphNode` | `void SetStringMeta(string key, string v)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 647 |
| `SetTexture` | `MaterialParameterPanel` | `void SetTexture(string propertyName, string path)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 624 |
| `SetVarNode` | `SetVarNode` | `SetVarNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2953 |
| `SetVector` | `MaterialParameterPanel` | `void SetVector(string propertyName, Vector4 value)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 613 |
| `SetVectorMeta` | `ShaderGraphNode` | `void SetVectorMeta(string key, Vector4 v)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 644 |
| `ShaderGraphCompiler` | `ShaderGraphCompiler` | `ShaderGraphCompiler(RHIDevice? device = null)` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 248 |
| `ShaderGraphNode` | `ShaderGraph` | `T? GetNode<T>() where T : ShaderGraphNode` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1012 |
| `ShaderModel` | `HLSLGenerateOptions` | `RHIShaderModel ShaderModel` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 49 |
| `ShaderModel` | `ShaderGraphCompileOptions` | `RHIShaderModel ShaderModel` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 47 |
| `ShaderModelString` | `HLSLGenerator` | `static string ShaderModelString(RHIShaderModel sm)` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 1153 |
| `ShadingModel` | `ShaderGraph` | `ShaderGraphShadingModel ShadingModel` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 952 |
| `ShadingModel` | `ShaderGraphData` | `string ShadingModel` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 78 |
| `SheenNode` | `SheenNode` | `SheenNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2305 |
| `ShowAxes` | `MaterialPreview` | `bool ShowAxes` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 422 |
| `ShowGrid` | `MaterialEditor` | `bool ShowGrid` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 68 |
| `ShowGround` | `MaterialPreview` | `bool ShowGround` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 419 |
| `SimplexNoiseNode` | `SimplexNoiseNode` | `SimplexNoiseNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1590 |
| `SineNode` | `SineNode` | `SineNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 533 |
| `Size` | `MaterialParameterField` | `int Size` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 186 |
| `Size` | `ShaderGraphNode` | `Vector2 Size` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 563 |
| `SizeX` | `NodeData` | `float SizeX` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 99 |
| `SizeY` | `NodeData` | `float SizeY` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 100 |
| `SkyboxPath` | `MaterialPreviewScene` | `string? SkyboxPath` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 508 |
| `SliderMax` | `PinData` | `float SliderMax` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 125 |
| `SliderMax` | `ShaderGraphPin` | `float SliderMax` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 216 |
| `SliderMin` | `PinData` | `float SliderMin` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 124 |
| `SliderMin` | `ShaderGraphPin` | `float SliderMin` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 213 |
| `SmoothstepNode` | `SmoothstepNode` | `SmoothstepNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 639 |
| `SortOrder` | `PropertyData` | `int SortOrder` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 160 |
| `SortOrder` | `ShaderProperty` | `int SortOrder` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 760 |
| `SourceName` | `ShaderGraphCompileOptions` | `string SourceName` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 83 |
| `SourceNodeId` | `ConnectionData` | `string SourceNodeId` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 132 |
| `SourceNodeId` | `ShaderGraphConnection` | `string SourceNodeId` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 324 |
| `SourcePinId` | `ConnectionData` | `string SourcePinId` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 133 |
| `SourcePinId` | `ShaderGraphConnection` | `string SourcePinId` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 327 |
| `Space` | `MaterialTextureResource` | `int Space` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 196 |
| `SplitNode` | `SplitNode` | `SplitNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1118 |
| `SpotLightNode` | `SpotLightNode` | `SpotLightNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2159 |
| `SquareRootNode` | `SquareRootNode` | `SquareRootNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 479 |
| `Statements` | `NodeCodegenContext` | `List<string> Statements` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 430 |
| `StaticKeywords` | `MaterialVariantManager` | `List<MaterialKeyword> StaticKeywords` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 895 |
| `Stats` | `ShaderGraphCompileResult` | `MaterialStats? Stats` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 108 |
| `Status` | `CompileProgressEventArgs` | `string Status` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 219 |
| `StepNode` | `StepNode` | `StepNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 653 |
| `StringDefault` | `PinData` | `string StringDefault` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 122 |
| `StringDefaultValue` | `ShaderGraphPin` | `string StringDefaultValue` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 207 |
| `StripeNode` | `StripeNode` | `StripeNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1716 |
| `SubGraph` | `SubGraphNode` | `ShaderSubGraph? SubGraph` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2765 |
| `SubGraphGuid` | `SubGraphNode` | `string SubGraphGuid` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2764 |
| `SubGraphNode` | `SubGraphNode` | `SubGraphNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2767 |
| `SubGraphs` | `ShaderGraph` | `List<ShaderSubGraph> SubGraphs` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 973 |
| `SubGraphs` | `ShaderGraphData` | `List<SubGraphRefData> SubGraphs` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 85 |
| `SubsurfaceScatteringNode` | `SubsurfaceScatteringNode` | `SubsurfaceScatteringNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2291 |
| `SubtractNode` | `SubtractNode` | `SubtractNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 455 |
| `Success` | `HLSLGenerateResult` | `bool Success` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 122 |
| `Success` | `ShaderGraphCompileResult` | `bool Success` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 90 |
| `Success` | `ShaderVariantCompileResult` | `bool Success` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 149 |
| `SunColor` | `MaterialPreviewScene` | `Vector3 SunColor` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 502 |
| `SunDirection` | `MaterialPreviewScene` | `Vector3 SunDirection` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 496 |
| `SunIntensity` | `MaterialPreviewScene` | `float SunIntensity` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 499 |
| `SupportedVersions` | `ShaderGraphVersion` | `static readonly int[] SupportedVersions =` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 61 |
| `SwitchNode` | `SwitchNode` | `SwitchNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2597 |
| `SwizzleNode` | `SwizzleNode` | `SwizzleNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1073 |
| `TanNode` | `TanNode` | `TanNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 545 |
| `TangentNode` | `TangentNode` | `TangentNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 137 |
| `TangentToLocalNode` | `TangentToLocalNode` | `TangentToLocalNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2470 |
| `TangentToWorldNode` | `TangentToWorldNode` | `TangentToWorldNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2482 |
| `Target` | `ShaderGraph` | `ShaderGraphTarget Target` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 943 |
| `Target` | `ShaderGraphData` | `string Target` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 75 |
| `TargetNodeId` | `ConnectionData` | `string TargetNodeId` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 134 |
| `TargetNodeId` | `ShaderGraphConnection` | `string TargetNodeId` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 330 |
| `TargetPinId` | `ConnectionData` | `string TargetPinId` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 135 |
| `TargetPinId` | `ShaderGraphConnection` | `string TargetPinId` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 333 |
| `TernaryNode` | `TernaryNode` | `TernaryNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2713 |
| `TexelSizeNode` | `TexelSizeNode` | `TexelSizeNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1486 |
| `Texture2DArrayNode` | `Texture2DArrayNode` | `Texture2DArrayNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 406 |
| `Texture2DNode` | `Texture2DNode` | `Texture2DNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 369 |
| `TextureArraySampleNode` | `TextureArraySampleNode` | `TextureArraySampleNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1549 |
| `TextureCubeNode` | `TextureCubeNode` | `TextureCubeNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 388 |
| `TextureGatherNode` | `TextureGatherNode` | `TextureGatherNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1442 |
| `TextureGuid` | `PropertyData` | `string TextureGuid` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 153 |
| `TextureLoadNode` | `TextureLoadNode` | `TextureLoadNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1403 |
| `TexturePath` | `MaterialParameterValue` | `string TexturePath` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 698 |
| `TexturePath` | `PropertyData` | `string TexturePath` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 152 |
| `TexturePath` | `ShaderProperty` | `string TexturePath` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 739 |
| `TextureSampleCount` | `HLSLGenerateResult` | `int TextureSampleCount` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 134 |
| `TextureSampleCount` | `MaterialStats` | `int TextureSampleCount` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 816 |
| `TextureSampleGradNode` | `TextureSampleGradNode` | `TextureSampleGradNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1354 |
| `TextureSampleLODNode` | `TextureSampleLODNode` | `TextureSampleLODNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1329 |
| `TextureSampleLevelNode` | `TextureSampleLevelNode` | `TextureSampleLevelNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1379 |
| `TextureSampleNode` | `TextureSampleNode` | `TextureSampleNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1297 |
| `TextureSizeNode` | `TextureSizeNode` | `TextureSizeNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1465 |
| `TextureStoreNode` | `TextureStoreNode` | `TextureStoreNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1423 |
| `TextureThumbnailPath` | `NodePreviewData` | `string? TextureThumbnailPath` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 358 |
| `TextureType` | `MaterialTextureResource` | `string TextureType` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 194 |
| `Textures` | `MaterialParameterLayout` | `List<MaterialTextureResource> Textures` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 165 |
| `TimeNode` | `TimeNode` | `TimeNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 202 |
| `TimeoutMs` | `ShaderGraphCompileOptions` | `int TimeoutMs` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 77 |
| `TintNode` | `TintNode` | `TintNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2008 |
| `Title` | `NodeData` | `string Title` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 95 |
| `Title` | `ShaderGraphNode` | `string Title` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 554 |
| `ToFile` | `ShaderGraphSerializer` | `static void ToFile(ShaderGraph graph, string path, bool compress = false)` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 204 |
| `ToJson` | `ShaderGraphSerializer` | `static string ToJson(ShaderGraph graph, bool indented = true)` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 194 |
| `ToPinType` | `ShaderProperty` | `ShaderGraphDataType ToPinType()` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 766 |
| `ToString` | `MaterialCompileError` | `override string ToString()` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 875 |
| `ToString` | `ValidationError` | `override string ToString()` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 886 |
| `ToggleGroup` | `MaterialParameterPanel` | `void ToggleGroup(string groupName)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 668 |
| `TonemapNode` | `TonemapNode` | `TonemapNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2078 |
| `Tooltip` | `PropertyData` | `string Tooltip` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 145 |
| `Tooltip` | `ShaderProperty` | `string Tooltip` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 727 |
| `TopologicalSort` | `ShaderGraph` | `List<ShaderGraphNode> TopologicalSort()` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1258 |
| `TotalVariants` | `CompileProgressEventArgs` | `int TotalVariants` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 221 |
| `TransformNode` | `TransformNode` | `TransformNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1197 |
| `TransposeNode` | `TransposeNode` | `TransposeNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 700 |
| `TriplanarMappingNode` | `TriplanarMappingNode` | `TriplanarMappingNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1524 |
| `TruncateNode` | `TruncateNode` | `TruncateNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 521 |
| `TryGetInputFloat` | `NodeCodegenContext` | `bool TryGetInputFloat(string pinName, out float value)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 462 |
| `Type` | `MaterialParameterValue` | `ShaderPropertyType Type` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 695 |
| `Type` | `NodeData` | `string Type` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 94 |
| `TypeOf` | `NodeCodegenContext` | `string TypeOf(ShaderGraphDataType type)` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 517 |
| `UVNode` | `UVNode` | `UVNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 161 |
| `UVTileNode` | `UVTileNode` | `UVTileNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2403 |
| `UVTransformNode` | `UVTransformNode` | `UVTransformNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2376 |
| `UnaryMathNode` | `UnaryMathNode` | `UnaryMathNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 66 |
| `Undo` | `AddNodeAction` | `override void Undo(ShaderGraph graph)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 352 |
| `Undo` | `EditorAction` | `abstract void Undo(ShaderGraph graph)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 343 |
| `Undo` | `MaterialEditor` | `bool Undo()` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 243 |
| `UnprojectNode` | `UnprojectNode` | `UnprojectNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 819 |
| `Update` | `MaterialPreview` | `void Update(float deltaTime)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 445 |
| `UpdatePreview` | `MaterialEditor` | `void UpdatePreview(float deltaTime)` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 235 |
| `UpdatePreviews` | `ShaderGraph` | `void UpdatePreviews()` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1308 |
| `UseCache` | `ShaderGraphCompileOptions` | `bool UseCache` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 74 |
| `UseRange` | `PropertyData` | `bool UseRange` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 158 |
| `UseRange` | `ShaderProperty` | `bool UseRange` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 754 |
| `VSInputs` | `MaterialParameterLayout` | `List<MaterialShaderSignature> VSInputs` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 174 |
| `VSInstructionCount` | `MaterialStats` | `int VSInstructionCount` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 804 |
| `VSRegisterCount` | `MaterialStats` | `int VSRegisterCount` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 810 |
| `Validate` | `ShaderGraph` | `ShaderGraphValidationResult Validate()` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 1105 |
| `Validation` | `ShaderGraphCompileResult` | `ShaderGraphValidationResult? Validation` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 114 |
| `ValueNoiseNode` | `ValueNoiseNode` | `ValueNoiseNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1603 |
| `VariantCount` | `MaterialStats` | `int VariantCount` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 819 |
| `VariantHash` | `ShaderVariantCompileResult` | `string VariantHash` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 140 |
| `VariantManager` | `MaterialEditor` | `MaterialVariantManager VariantManager` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 53 |
| `Variants` | `ShaderGraphCompileResult` | `List<ShaderVariantCompileResult> Variants` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 105 |
| `VecW` | `PropertyData` | `float VecW` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 151 |
| `VecX` | `PropertyData` | `float VecX` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 148 |
| `VecY` | `PropertyData` | `float VecY` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 149 |
| `VecZ` | `PropertyData` | `float VecZ` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 150 |
| `VectorValue` | `MaterialParameterValue` | `Vector4 VectorValue` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 697 |
| `VectorValue` | `NodePreviewData` | `Vector4 VectorValue` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 355 |
| `VectorValue` | `ShaderProperty` | `Vector4 VectorValue` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 736 |
| `Version` | `ShaderGraphData` | `int Version` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 71 |
| `VertexIDNode` | `VertexIDNode` | `VertexIDNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 300 |
| `VertexShader` | `ShaderGraphCompileResult` | `RHIShaderBytecode? VertexShader` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 96 |
| `VertexShader` | `ShaderVariantCompileResult` | `RHIShaderBytecode? VertexShader` | `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs` | 143 |
| `VertexShaderSource` | `HLSLGenerateResult` | `string? VertexShaderSource` | `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs` | 95 |
| `ViewDirectionNode` | `ViewDirectionNode` | `ViewDirectionNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 222 |
| `ViewMatrixNode` | `ViewMatrixNode` | `ViewMatrixNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1242 |
| `ViewProjectionMatrixNode` | `ViewProjectionMatrixNode` | `ViewProjectionMatrixNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1262 |
| `Visible` | `PropertyData` | `bool Visible` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 161 |
| `Visible` | `ShaderProperty` | `bool Visible` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 763 |
| `VoronoiNode` | `VoronoiNode` | `VoronoiNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1649 |
| `Wireframe` | `ShaderGraph` | `bool Wireframe` | `YamaEngine/ShaderGraph/ShaderGraphCore.cs` | 958 |
| `Wireframe` | `ShaderGraphData` | `bool Wireframe` | `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs` | 80 |
| `WorldAlignedNormalNode` | `WorldAlignedNormalNode` | `WorldAlignedNormalNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2546 |
| `WorldAlignedTextureNode` | `WorldAlignedTextureNode` | `WorldAlignedTextureNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 2526 |
| `WorldMatrixNode` | `WorldMatrixNode` | `WorldMatrixNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1272 |
| `WorleyNoiseNode` | `WorleyNoiseNode` | `WorleyNoiseNode()` | `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs` | 1616 |
| `Zoom` | `MaterialEditor` | `float Zoom` | `YamaEngine/ShaderGraph/MaterialEditorSystem.cs` | 62 |
