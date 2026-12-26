# 签名倒排索引 · `YamaEngine.Materials`

> 685 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 685 |
| 不同成员名 | 453 |
| 涉及类型 | 66 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `4B` | `LayerShaderConstants` | `float EmissiveIntensity;  // 4B` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 720 |
| `4B` | `LayeringGlobalConstants` | `int UseVertexColorMask;    // 4B` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 732 |
| `4B` | `LayeringGlobalConstants` | `int UseWorldPositionMask;  // 4B` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 733 |
| `4B` | `LayeringGlobalConstants` | `float BlendSharpness;      // 4B` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 734 |
| `4B` | `LayeringGlobalConstants` | `float Reserved;            // 4B` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 736 |
| `ActiveNodeCount` | `ShaderGraphStatistics` | `int ActiveNodeCount` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1334 |
| `Add` | `MaterialLayerStack` | `bool Add(MaterialLayer layer)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 398 |
| `Add` | `struct` | `MaterialValue Add(MaterialValue other)` | `YamaEngine/Materials/MaterialGraph.cs` | 1070 |
| `AddInput` | `MaterialEditorNode` | `MaterialPin AddInput(string name, PinDataType type, Vector4? defaultValue = null)` | `YamaEngine/Materials/MaterialEditor.cs` | 281 |
| `AddInput` | `ShaderGraphNode` | `ShaderGraphPin AddInput(string name, ShaderGraphPinType dataType,` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 430 |
| `AddLayer` | `LayeredMaterial` | `bool AddLayer(MaterialLayer layer)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 503 |
| `AddLayerToEntity` | `MaterialLayerSystem` | `static void AddLayerToEntity(EntityComponentSystem ecs, int entityId, MaterialLayer layer)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 951 |
| `AddNode` | `MaterialEditorGraph` | `MaterialEditorNode AddNode(MaterialEditorNode node)` | `YamaEngine/Materials/MaterialEditor.cs` | 646 |
| `AddNode` | `MaterialGraph` | `MaterialNode AddNode(MaterialNodeType type, string name)` | `YamaEngine/Materials/MaterialGraph.cs` | 644 |
| `AddNode` | `ShaderGraph` | `ShaderGraphNode AddNode(ShaderGraphNode node)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 755 |
| `AddOutput` | `MaterialEditorNode` | `MaterialPin AddOutput(string name, PinDataType type)` | `YamaEngine/Materials/MaterialEditor.cs` | 296 |
| `AddOutput` | `ShaderGraphNode` | `ShaderGraphPin AddOutput(string name, ShaderGraphPinType dataType,` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 447 |
| `AddProperty` | `ShaderGraph` | `ShaderGraphProperty AddProperty(ShaderGraphProperty property)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 879 |
| `AllocVarName` | `ShaderGraphCompiler` | `string AllocVarName(MaterialNode node, Pin pin)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 711 |
| `AllowMultiple` | `MaterialPin` | `bool AllowMultiple` | `YamaEngine/Materials/MaterialEditor.cs` | 208 |
| `Alpha` | `PbrMaterial` | `float Alpha` | `YamaEngine/Materials/PbrMaterial.cs` | 24 |
| `AlphaCutoff` | `PbrMaterial` | `float AlphaCutoff` | `YamaEngine/Materials/PbrMaterial.cs` | 34 |
| `AmbientOcclusion` | `PbrMaterial` | `float AmbientOcclusion` | `YamaEngine/Materials/PbrMaterial.cs` | 26 |
| `Animatable` | `MaterialParameter` | `bool Animatable` | `YamaEngine/Materials/MaterialEditor.cs` | 414 |
| `ApplyBlendMode` | `MaterialLayerBlend` | `static Vector4 ApplyBlendMode(LayerBlendMode mode, Vector4 dest, Vector4 src, float weight)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 349 |
| `AreTypesCompatible` | `ShaderGraphPin` | `static bool AreTypesCompatible(ShaderGraphPinType source, ShaderGraphPinType target)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 306 |
| `BaseColor` | `PbrMaterial` | `Vector3 BaseColor` | `YamaEngine/Materials/PbrMaterial.cs` | 18 |
| `BaseColorAlpha` | `PbrMaterialConstants` | `Vector4 BaseColorAlpha` | `YamaEngine/Materials/PbrMaterial.cs` | 115 |
| `BaseColorMap` | `PbrMaterial` | `string BaseColorMap` | `YamaEngine/Materials/PbrMaterial.cs` | 40 |
| `BaseGraph` | `MaterialLayer` | `MaterialGraph? BaseGraph` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 167 |
| `BaseMaterial` | `MaterialLayer` | `PbrMaterial? BaseMaterial` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 165 |
| `BaseMaterial` | `TerrainMaterialLayer` | `PbrMaterial? BaseMaterial` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 651 |
| `BindConstantBuffers` | `MaterialLayerSystem` | `void BindConstantBuffers(RHICommandList cmdList, in MaterialLayerComponent comp,` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 932 |
| `BlendMode` | `CmdType` | `MaterialBlendModeReal BlendMode` | `YamaEngine/Materials/MaterialSystemReal.cs` | 547 |
| `BlendMode` | `MaterialEditorGraph` | `MaterialBlendMode BlendMode` | `YamaEngine/Materials/MaterialEditor.cs` | 513 |
| `BlendMode` | `MaterialGraph` | `MaterialBlendMode BlendMode` | `YamaEngine/Materials/MaterialGraph.cs` | 571 |
| `BlendMode` | `MaterialLayer` | `LayerBlendMode BlendMode` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 181 |
| `BlendMode` | `MaterialReal` | `MaterialBlendModeReal BlendMode = MaterialBlendModeReal.Opaque` | `YamaEngine/Materials/MaterialSystemReal.cs` | 337 |
| `BlendMode` | `MaterialSortKey` | `MaterialBlendModeReal BlendMode` | `YamaEngine/Materials/MaterialSystemReal.cs` | 305 |
| `BlendMode` | `PbrMaterial` | `PbrBlendMode BlendMode` | `YamaEngine/Materials/PbrMaterial.cs` | 61 |
| `BlendMode` | `ShaderGraph` | `string BlendMode` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 716 |
| `BlendMode` | `TerrainMaterialLayer` | `LayerBlendMode BlendMode` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 670 |
| `BlendParams` | `PbrMaterialConstants` | `Vector4 BlendParams` | `YamaEngine/Materials/PbrMaterial.cs` | 123 |
| `BlendSharpness` | `LayeredMaterial` | `float BlendSharpness` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 500 |
| `BoolDefaultValue` | `ShaderGraphPin` | `bool BoolDefaultValue` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 226 |
| `BoolValue` | `MaterialNode` | `bool BoolValue` | `YamaEngine/Materials/MaterialGraph.cs` | 190 |
| `BoolValue` | `ShaderGraphProperty` | `bool BoolValue` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 587 |
| `Cache` | `ShaderGraphCompiler` | `ShaderCache Cache` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 514 |
| `CacheDirectory` | `ShaderCache` | `string CacheDirectory` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 195 |
| `CacheHit` | `ShaderCompileResult` | `bool CacheHit` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 78 |
| `Category` | `MaterialEditorNode` | `NodeCategory Category` | `YamaEngine/Materials/MaterialEditor.cs` | 252 |
| `Channel` | `VertexColorMask` | `VertexColorChannel Channel = VertexColorChannel.Red` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 122 |
| `ChartData` | `ShaderGraphPinPreview` | `float[]? ChartData` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 141 |
| `Clear` | `MaterialLayerStack` | `void Clear()` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 438 |
| `Clear` | `ShaderCache` | `void Clear()` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 292 |
| `ClearDirty` | `MaterialParameterCollection` | `void ClearDirty()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 277 |
| `ClearScalarOverride` | `MaterialInstanceReal` | `void ClearScalarOverride(string name)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 485 |
| `Collapsed` | `ShaderGraphNode` | `bool Collapsed` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 407 |
| `Collect` | `ShaderIncludeDefineManager` | `void Collect()` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 427 |
| `CollectParameters` | `MaterialEditorGraph` | `void CollectParameters()` | `YamaEngine/Materials/MaterialEditor.cs` | 1026 |
| `CollectParameters` | `MaterialGraph` | `void CollectParameters()` | `YamaEngine/Materials/MaterialGraph.cs` | 726 |
| `Color` | `MaterialLayerProperties` | `Vector4 Color` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 81 |
| `ColorTag` | `ShaderGraphNode` | `string ColorTag` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 410 |
| `Comment` | `MaterialEditorNode` | `string Comment` | `YamaEngine/Materials/MaterialEditor.cs` | 258 |
| `Comment` | `ShaderGraphNode` | `string Comment` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 425 |
| `CommonHeaderPath` | `ShaderGraphCompilerOptions` | `string? CommonHeaderPath` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1388 |
| `CompareTo` | `MaterialSortKey` | `int CompareTo(MaterialSortKey other)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 309 |
| `Compile` | `MaterialCompiler` | `MaterialCompileResult Compile(MaterialReal material)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 694 |
| `Compile` | `ShaderGraph` | `ShaderGraphCompileResult Compile(ShaderGraphCompilerOptions? options = null)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1219 |
| `Compile` | `ShaderGraphCompiler` | `ShaderCompileResult Compile(MaterialEditorGraph graph, ShaderCompileOptions options)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 529 |
| `Compile` | `ShaderGraphCompiler` | `ShaderCompileResult Compile(MaterialGraph graph, ShaderCompileOptions options)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 536 |
| `Compile` | `ShaderGraphHlslCompiler` | `ShaderGraphCompileResult Compile(ShaderGraph graph, ShaderGraphCompilerOptions options)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1402 |
| `CompileAllVariants` | `ShaderGraphCompiler` | `Dictionary<ShaderVariantKey, (RHIShaderBytecode VS, RHIShaderBytecode PS)> CompileAllVariants(` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 1952 |
| `CompileCurrentMaterial` | `MaterialEditorSystem` | `RHIPipelineState? CompileCurrentMaterial(ShaderGraphCompiler compiler,` | `YamaEngine/Materials/MaterialEditor.cs` | 1391 |
| `CompileFlags` | `MaterialCompiler` | `uint CompileFlags = 0x1 /*D3DCOMPILE_DEBUG*/ \| 0x2 /*D3DCOMPILE_SKIP_OPTIMIZATION*/` | `YamaEngine/Materials/MaterialSystemReal.cs` | 691 |
| `CompileIncremental` | `ShaderGraphCompiler` | `ShaderCompileResult CompileIncremental(MaterialGraph graph, ShaderCompileOptions options)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 1985 |
| `CompileToBytecode` | `ShaderGraphCompiler` | `(RHIShaderBytecode VS, RHIShaderBytecode PS)? CompileToBytecode(` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 1935 |
| `Compiled` | `MaterialReal` | `bool Compiled` | `YamaEngine/Materials/MaterialSystemReal.cs` | 361 |
| `CompiledAt` | `ShaderCacheEntry` | `DateTime CompiledAt` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 183 |
| `CompleteTransition` | `MaterialLayer` | `void CompleteTransition()` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 227 |
| `ComputeHash` | `ShaderCache` | `string ComputeHash(MaterialGraph graph, ShaderCompileOptions options)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 204 |
| `ComputeShaderSource` | `ShaderCompileResult` | `string? ComputeShaderSource` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 74 |
| `ComputeSortKey` | `MaterialReal` | `MaterialSortKey ComputeSortKey()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 373 |
| `ComputeSource` | `ShaderCacheEntry` | `string ComputeSource` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 181 |
| `ComputeThreadGroupSize` | `ShaderCompileOptions` | `Vector3 ComputeThreadGroupSize` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 62 |
| `ComputeVariantHash` | `MaterialCompiler` | `static ulong ComputeVariantHash(MaterialReal material)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 743 |
| `Connect` | `MaterialEditorGraph` | `MaterialConnection? Connect(string fromNodeId, string fromPinId,` | `YamaEngine/Materials/MaterialEditor.cs` | 681 |
| `Connect` | `MaterialGraph` | `MaterialEdge Connect(string fromNodeId, string fromPinId, string toNodeId, string toPinId)` | `YamaEngine/Materials/MaterialGraph.cs` | 668 |
| `Connect` | `ShaderGraph` | `ShaderGraphConnection? Connect(` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 804 |
| `ConnectByPinName` | `MaterialGraph` | `MaterialEdge ConnectByPinName(string fromNodeId, string fromSocket, string toNodeId, string toSocket)` | `YamaEngine/Materials/MaterialGraph.cs` | 686 |
| `ConnectByPinName` | `ShaderGraph` | `ShaderGraphConnection? ConnectByPinName(` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 841 |
| `ConnectionCount` | `ShaderGraphStatistics` | `int ConnectionCount` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1337 |
| `ConnectionId` | `ShaderGraphValidationError` | `string? ConnectionId` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 667 |
| `Connections` | `MaterialEditorGraph` | `List<MaterialConnection> Connections` | `YamaEngine/Materials/MaterialEditor.cs` | 531 |
| `Connections` | `MaterialFunction` | `List<MaterialConnection> Connections` | `YamaEngine/Materials/MaterialEditor.cs` | 362 |
| `Connections` | `ShaderGraph` | `List<ShaderGraphConnection> Connections` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 704 |
| `ConstantBuffer` | `MaterialLayerComponent` | `RHIBuffer? ConstantBuffer` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 755 |
| `ConstantBufferSize` | `ShaderGraphStatistics` | `int ConstantBufferSize` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1349 |
| `ConstantFolding` | `ShaderGraphCompilerOptions` | `bool ConstantFolding` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1379 |
| `ContentHash` | `ShaderCompileResult` | `string ContentHash` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 76 |
| `Contrast` | `VertexColorMask` | `float Contrast = 1f` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 130 |
| `Count` | `MaterialLayerStack` | `int Count` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 391 |
| `Count` | `UvSetManager` | `int Count` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 350 |
| `Create` | `MaterialGraph` | `static MaterialGraph Create(string name)` | `YamaEngine/Materials/MaterialGraph.cs` | 598 |
| `Create` | `PbrMaterial` | `static PbrMaterial Create(string name)` | `YamaEngine/Materials/PbrMaterial.cs` | 71 |
| `Create` | `ShaderGraph` | `static ShaderGraph Create(string name)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 744 |
| `CreateColorProperty` | `ShaderGraph` | `ShaderGraphProperty CreateColorProperty(string name, Vector4 defaultValue,` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 904 |
| `CreateDefaultPbr` | `MaterialEditorSystem` | `MaterialEditorGraph CreateDefaultPbr(string name)` | `YamaEngine/Materials/MaterialEditor.cs` | 1308 |
| `CreateDefaultPbr` | `MaterialGraph` | `static MaterialGraph CreateDefaultPbr(string name)` | `YamaEngine/Materials/MaterialGraph.cs` | 607 |
| `CreateInstance` | `MaterialEditorSystem` | `MaterialInstance CreateInstance(string instanceName, string parentMaterialPath)` | `YamaEngine/Materials/MaterialEditor.cs` | 1365 |
| `CreateNewMaterial` | `MaterialEditorSystem` | `MaterialEditorGraph CreateNewMaterial(string name, MaterialBlendMode blend = MaterialBlendMode.Opaque,` | `YamaEngine/Materials/MaterialEditor.cs` | 1275 |
| `CreateNode` | `MaterialEditorGraph` | `MaterialEditorNode CreateNode(EditorNodeType type, string name, Vector2 position)` | `YamaEngine/Materials/MaterialEditor.cs` | 655 |
| `CreateNode` | `ShaderGraph` | `ShaderGraphNode CreateNode(string nodeType, string title, Vector2 position)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 763 |
| `CreateProxy` | `MaterialReal` | `MaterialProxy CreateProxy()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 397 |
| `CreateScalarProperty` | `ShaderGraph` | `ShaderGraphProperty CreateScalarProperty(string name, float defaultValue = 0f,` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 886 |
| `CreateTextureProperty` | `ShaderGraph` | `ShaderGraphProperty CreateTextureProperty(string name, string texturePath = "",` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 920 |
| `CubeMapPath` | `MaterialNode` | `string CubeMapPath` | `YamaEngine/Materials/MaterialGraph.cs` | 196 |
| `CurrentGraph` | `MaterialEditorSystem` | `MaterialEditorGraph? CurrentGraph` | `YamaEngine/Materials/MaterialEditor.cs` | 1247 |
| `CustomDefines` | `MaterialGraph` | `List<string> CustomDefines` | `YamaEngine/Materials/MaterialGraph.cs` | 586 |
| `CustomDefines` | `ShaderGraph` | `List<string> CustomDefines` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 728 |
| `CustomIncludes` | `ShaderGraph` | `List<string> CustomIncludes` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 725 |
| `CustomPreprocessorCode` | `ShaderGraph` | `string CustomPreprocessorCode` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 731 |
| `DataType` | `FunctionParameter` | `PinDataType DataType` | `YamaEngine/Materials/MaterialEditor.cs` | 386 |
| `DataType` | `MaterialParameter` | `PinDataType DataType` | `YamaEngine/Materials/MaterialEditor.cs` | 399 |
| `DataType` | `MaterialPin` | `PinDataType DataType` | `YamaEngine/Materials/MaterialEditor.cs` | 199 |
| `DataType` | `Pin` | `PinDataType DataType` | `YamaEngine/Materials/MaterialGraph.cs` | 69 |
| `DataType` | `ShaderGraphPin` | `ShaderGraphPinType DataType` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 217 |
| `Default` | `MaterialLayerProperties` | `static MaterialLayerProperties Default` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 98 |
| `DefaultHlslLiteral` | `ShaderGraphPin` | `string DefaultHlslLiteral` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 269 |
| `DefaultLiteral` | `MaterialPin` | `string DefaultLiteral()` | `YamaEngine/Materials/MaterialEditor.cs` | 223 |
| `DefaultLiteral` | `Pin` | `string DefaultLiteral` | `YamaEngine/Materials/MaterialGraph.cs` | 75 |
| `DefaultValue` | `FunctionParameter` | `Vector4 DefaultValue` | `YamaEngine/Materials/MaterialEditor.cs` | 387 |
| `DefaultValue` | `MaterialKeyword` | `bool DefaultValue` | `YamaEngine/Materials/MaterialEditor.cs` | 1126 |
| `DefaultValue` | `MaterialParameter` | `Vector4 DefaultValue` | `YamaEngine/Materials/MaterialEditor.cs` | 402 |
| `DefaultValue` | `MaterialPin` | `Vector4 DefaultValue` | `YamaEngine/Materials/MaterialEditor.cs` | 202 |
| `DefaultValue` | `Pin` | `Vector4 DefaultValue` | `YamaEngine/Materials/MaterialGraph.cs` | 72 |
| `DefaultValue` | `ShaderGraphPin` | `Vector4 DefaultValue` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 220 |
| `DefaultValue` | `ShaderKeyword` | `bool DefaultValue` | `YamaEngine/Materials/MaterialGraph.cs` | 1043 |
| `Defines` | `ShaderIncludeDefineManager` | `IReadOnlyDictionary<string, string> Defines` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 482 |
| `DepthTest` | `MaterialReal` | `bool DepthTest = true` | `YamaEngine/Materials/MaterialSystemReal.cs` | 349 |
| `DepthWrite` | `MaterialReal` | `bool DepthWrite = true` | `YamaEngine/Materials/MaterialSystemReal.cs` | 352 |
| `Description` | `MaterialFunction` | `string Description` | `YamaEngine/Materials/MaterialEditor.cs` | 350 |
| `Description` | `MaterialKeyword` | `string Description` | `YamaEngine/Materials/MaterialEditor.cs` | 1129 |
| `Description` | `ShaderGraph` | `string Description` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 698 |
| `Description` | `ShaderGraphNode` | `string Description` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 395 |
| `Deserialize` | `MaterialParameterSerializer` | `static MaterialReal Deserialize(string json)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 1024 |
| `DetailBlend` | `MaterialLayerBlend` | `static MaterialLayerProperties DetailBlend(` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 323 |
| `DimensionOf` | `MaterialEditorGraph` | `static int DimensionOf(PinDataType t)` | `YamaEngine/Materials/MaterialEditor.cs` | 754 |
| `DimensionOf` | `MaterialGraph` | `static int DimensionOf(PinDataType type)` | `YamaEngine/Materials/MaterialGraph.cs` | 881 |
| `Direction` | `MaterialPin` | `PinDirection Direction` | `YamaEngine/Materials/MaterialEditor.cs` | 196 |
| `Direction` | `Pin` | `PinDirection Direction` | `YamaEngine/Materials/MaterialGraph.cs` | 66 |
| `Direction` | `ShaderGraphPin` | `ShaderGraphPinDirection Direction` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 214 |
| `Dirty` | `MaterialLayerComponent` | `bool Dirty` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 757 |
| `Dirty` | `ShaderGraphPinPreview` | `bool Dirty` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 144 |
| `DisableKeyword` | `MaterialReal` | `void DisableKeyword(string keyword)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 410 |
| `Disconnect` | `MaterialEditorGraph` | `bool Disconnect(string connectionId)` | `YamaEngine/Materials/MaterialEditor.cs` | 712 |
| `Disconnect` | `ShaderGraph` | `bool Disconnect(string connectionId)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 857 |
| `DisconnectPin` | `ShaderGraph` | `void DisconnectPin(string nodeId, string pinId)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 861 |
| `DisplayMode` | `ShaderGraphPin` | `ShaderGraphPinDisplayMode DisplayMode` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 232 |
| `DisplayName` | `MaterialParameter` | `string? DisplayName` | `YamaEngine/Materials/MaterialEditor.cs` | 417 |
| `DisplayName` | `ShaderGraphProperty` | `string DisplayName` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 572 |
| `DisplayName` | `ShaderKeyword` | `string DisplayName` | `YamaEngine/Materials/MaterialGraph.cs` | 1040 |
| `Dispose` | `MaterialEditorSystem` | `void Dispose()` | `YamaEngine/Materials/MaterialEditor.cs` | 1547 |
| `Dispose` | `MaterialPreviewRenderer` | `void Dispose()` | `YamaEngine/Materials/MaterialEditor.cs` | 1224 |
| `DoubleSided` | `MaterialEditorGraph` | `bool DoubleSided` | `YamaEngine/Materials/MaterialEditor.cs` | 519 |
| `DoubleSided` | `MaterialGraph` | `bool DoubleSided` | `YamaEngine/Materials/MaterialGraph.cs` | 577 |
| `DoubleSided` | `PbrMaterial` | `bool DoubleSided` | `YamaEngine/Materials/PbrMaterial.cs` | 60 |
| `DoubleSided` | `ShaderGraph` | `bool DoubleSided` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 722 |
| `DropdownOptions` | `ShaderGraphPin` | `string[]? DropdownOptions` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 241 |
| `Edges` | `MaterialGraph` | `List<MaterialEdge> Edges` | `YamaEngine/Materials/MaterialGraph.cs` | 562 |
| `EditorOffset` | `MaterialPin` | `Vector2 EditorOffset` | `YamaEngine/Materials/MaterialEditor.cs` | 205 |
| `ElapsedMs` | `ShaderCompileResult` | `long ElapsedMs` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 77 |
| `ElapsedMs` | `ShaderGraphCompileResult` | `long ElapsedMs` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1319 |
| `Emissive` | `MaterialLayerProperties` | `Vector3 Emissive` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 89 |
| `Emissive` | `PbrMaterialConstants` | `Vector4 Emissive` | `YamaEngine/Materials/PbrMaterial.cs` | 117 |
| `EmissiveColor` | `PbrMaterial` | `Vector3 EmissiveColor` | `YamaEngine/Materials/PbrMaterial.cs` | 28 |
| `EmissiveIntensity` | `MaterialLayerProperties` | `float EmissiveIntensity` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 91 |
| `EmissiveIntensity` | `PbrMaterial` | `float EmissiveIntensity` | `YamaEngine/Materials/PbrMaterial.cs` | 30 |
| `EmissiveMap` | `PbrMaterial` | `string EmissiveMap` | `YamaEngine/Materials/PbrMaterial.cs` | 45 |
| `EmitDebugComments` | `ShaderCompileOptions` | `bool EmitDebugComments` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 59 |
| `EmitDebugComments` | `ShaderGraphCompilerOptions` | `bool EmitDebugComments` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1385 |
| `Empty` | `ShaderGraphPinPreview` | `static ShaderGraphPinPreview Empty` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 147 |
| `EnableKeyword` | `MaterialReal` | `void EnableKeyword(string keyword)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 404 |
| `Enabled` | `MaterialEditorNode` | `bool Enabled` | `YamaEngine/Materials/MaterialEditor.cs` | 261 |
| `Enabled` | `MaterialLayer` | `bool Enabled` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 162 |
| `Enabled` | `MaterialLayerComponent` | `bool Enabled` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 753 |
| `Enabled` | `MaterialNode` | `bool Enabled` | `YamaEngine/Materials/MaterialGraph.cs` | 181 |
| `Enabled` | `ShaderGraphConnection` | `bool Enabled` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 370 |
| `Enabled` | `ShaderGraphNode` | `bool Enabled` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 404 |
| `EnqueueBlendModeUpdate` | `MaterialProxy` | `void EnqueueBlendModeUpdate(MaterialBlendModeReal mode)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 602 |
| `EnqueueSortKeyUpdate` | `MaterialProxy` | `void EnqueueSortKeyUpdate(MaterialSortKey key)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 591 |
| `EnqueueUpdateParameters` | `MaterialProxy` | `void EnqueueUpdateParameters(MaterialParameterCollection parameters)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 579 |
| `EnumerateVariants` | `ShaderPermutationBuilder` | `static List<ShaderVariantKey> EnumerateVariants(MaterialGraph graph)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 119 |
| `Equals` | `ShaderVariantKey` | `bool Equals(ShaderVariantKey other)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 105 |
| `Equals` | `ShaderVariantKey` | `override bool Equals(object? obj)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 106 |
| `ErrorMessage` | `MaterialCompileResult` | `string ErrorMessage` | `YamaEngine/Materials/MaterialSystemReal.cs` | 671 |
| `ErrorMessage` | `ShaderCompileResult` | `string ErrorMessage` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 71 |
| `ErrorMessage` | `ShaderGraphCompileResult` | `string ErrorMessage` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1307 |
| `Errors` | `ShaderGraphCompileResult` | `List<ShaderGraphValidationError> Errors` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1316 |
| `EstimatedPSInstructions` | `ShaderGraphStatistics` | `int EstimatedPSInstructions` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1343 |
| `EstimatedVSInstructions` | `ShaderGraphStatistics` | `int EstimatedVSInstructions` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1340 |
| `Evaluate` | `ShaderPreview` | `static PbrMaterial Evaluate(MaterialGraph graph)` | `YamaEngine/Materials/MaterialGraph.cs` | 1107 |
| `Evaluate` | `VertexColorMask` | `float Evaluate(float rawChannelValue)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 133 |
| `EvaluateLayerWeights` | `LayeredMaterial` | `float[] EvaluateLayerWeights(Vector3 worldPos, Vector4 vertexColor)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 551 |
| `EvaluateMask` | `TerrainMaterialLayer` | `float EvaluateMask(float worldHeight, float slopeDegrees, float smoothRange = 2f)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 683 |
| `EvaluatePreview` | `MaterialGraph` | `MaterialPreviewResult EvaluatePreview()` | `YamaEngine/Materials/MaterialGraph.cs` | 759 |
| `Find` | `MaterialLayerStack` | `MaterialLayer? Find(string id)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 435 |
| `FindNode` | `ShaderGraph` | `ShaderGraphNode? FindNode(string nodeId)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 787 |
| `FindNodesByType` | `ShaderGraph` | `List<ShaderGraphNode> FindNodesByType(string nodeType)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 791 |
| `FindPinById` | `ShaderGraphNode` | `ShaderGraphPin? FindPinById(string pinId)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 472 |
| `Flags` | `MaterialSortKey` | `ushort Flags` | `YamaEngine/Materials/MaterialSystemReal.cs` | 307 |
| `FloatValue` | `MaterialNode` | `float FloatValue` | `YamaEngine/Materials/MaterialGraph.cs` | 184 |
| `FloatValue` | `MaterialParameter` | `float FloatValue` | `YamaEngine/Materials/MaterialEditor.cs` | 423 |
| `FloatValue` | `MaterialParameterOverride` | `float FloatValue` | `YamaEngine/Materials/MaterialGraph.cs` | 533 |
| `FrameNumber` | `CmdType` | `ulong FrameNumber` | `YamaEngine/Materials/MaterialSystemReal.cs` | 548 |
| `FrameNumber` | `MaterialProxy` | `ulong FrameNumber` | `YamaEngine/Materials/MaterialSystemReal.cs` | 570 |
| `FromChart` | `ShaderGraphPinPreview` | `static ShaderGraphPinPreview FromChart(float[] data)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 172 |
| `FromColor` | `ShaderGraphPinPreview` | `static ShaderGraphPinPreview FromColor(Vector4 color)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 158 |
| `FromGraph` | `LayeredMaterial` | `static LayeredMaterial FromGraph(MaterialGraph graph)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 596 |
| `FromJson` | `ShaderGraph` | `static ShaderGraph FromJson(string json)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1286 |
| `FromNodeId` | `MaterialConnection` | `string FromNodeId` | `YamaEngine/Materials/MaterialEditor.cs` | 320 |
| `FromNodeId` | `MaterialEdge` | `string FromNodeId` | `YamaEngine/Materials/MaterialGraph.cs` | 485 |
| `FromPinId` | `MaterialConnection` | `string FromPinId` | `YamaEngine/Materials/MaterialEditor.cs` | 323 |
| `FromPinId` | `MaterialEdge` | `string FromPinId` | `YamaEngine/Materials/MaterialGraph.cs` | 488 |
| `FromScalar` | `ShaderGraphPinPreview` | `static ShaderGraphPinPreview FromScalar(float value)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 150 |
| `FromTexture` | `ShaderGraphPinPreview` | `static ShaderGraphPinPreview FromTexture(string texturePath)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 165 |
| `FunctionLibrary` | `MaterialEditorSystem` | `IReadOnlyDictionary<string, MaterialFunction> FunctionLibrary` | `YamaEngine/Materials/MaterialEditor.cs` | 1250 |
| `Functions` | `ShaderGraphCompiler` | `Dictionary<string, MaterialFunction> Functions` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 685 |
| `GenerateComputeShader` | `ShaderCompileOptions` | `bool GenerateComputeShader` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 56 |
| `GenerateDefineBlock` | `ShaderIncludeDefineManager` | `string GenerateDefineBlock()` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 469 |
| `GenerateHLSL` | `MaterialCompiler` | `string GenerateHLSL(MaterialReal material)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 804 |
| `GenerateIncludeBlock` | `ShaderIncludeDefineManager` | `string GenerateIncludeBlock()` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 456 |
| `GenerateMeshShader` | `ShaderCompileOptions` | `bool GenerateMeshShader` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 57 |
| `GenerateMeshShader` | `ShaderCompileResult` | `bool GenerateMeshShader` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 70 |
| `GeneratePixelInputDeclarations` | `UvSetManager` | `string GeneratePixelInputDeclarations(int extraOffset)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 370 |
| `GeneratePixelShader` | `ShaderCompileOptions` | `bool GeneratePixelShader` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 55 |
| `GeneratePixelShader` | `ShaderGraphCompilerOptions` | `bool GeneratePixelShader` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1373 |
| `GenerateVSUvPassthrough` | `UvSetManager` | `string GenerateVSUvPassthrough(int extraOffset)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 385 |
| `GenerateVertexInputDeclarations` | `UvSetManager` | `string GenerateVertexInputDeclarations()` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 355 |
| `GenerateVertexShader` | `ShaderCompileOptions` | `bool GenerateVertexShader` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 54 |
| `GenerateVertexShader` | `ShaderGraphCompilerOptions` | `bool GenerateVertexShader` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1370 |
| `GeneratedHLSL` | `MaterialCompileResult` | `string GeneratedHLSL` | `YamaEngine/Materials/MaterialSystemReal.cs` | 674 |
| `GetActiveLayers` | `MaterialLayerStack` | `List<MaterialLayer> GetActiveLayers()` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 467 |
| `GetBoolMeta` | `ShaderGraphNode` | `bool GetBoolMeta(string key, bool defaultValue = false)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 509 |
| `GetDimension` | `ShaderGraphPin` | `static int GetDimension(ShaderGraphPinType type)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 290 |
| `GetFloatMeta` | `ShaderGraphNode` | `float GetFloatMeta(string key, float defaultValue = 0f)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 479 |
| `GetFunction` | `MaterialEditorSystem` | `MaterialFunction? GetFunction(string name)` | `YamaEngine/Materials/MaterialEditor.cs` | 1340 |
| `GetHashCode` | `ShaderVariantKey` | `override int GetHashCode()` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 107 |
| `GetIncomingConnection` | `MaterialEditorGraph` | `MaterialConnection? GetIncomingConnection(string nodeId, string pinId)` | `YamaEngine/Materials/MaterialEditor.cs` | 718 |
| `GetIncomingConnection` | `MaterialGraph` | `MaterialEdge? GetIncomingConnection(string nodeId, string inputPinId)` | `YamaEngine/Materials/MaterialGraph.cs` | 708 |
| `GetIncomingConnection` | `ShaderGraph` | `ShaderGraphConnection? GetIncomingConnection(string nodeId, string inputPinId)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 867 |
| `GetInput` | `MaterialEditorNode` | `MaterialPin? GetInput(string name)` | `YamaEngine/Materials/MaterialEditor.cs` | 273 |
| `GetInput` | `MaterialNode` | `Pin? GetInput(string name)` | `YamaEngine/Materials/MaterialGraph.cs` | 459 |
| `GetInputExpr` | `ShaderGraphCompiler` | `string GetInputExpr(MaterialNode node, string pinName)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 722 |
| `GetInputPin` | `ShaderGraphNode` | `ShaderGraphPin? GetInputPin(string name)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 464 |
| `GetInstance` | `MaterialEditorSystem` | `MaterialInstance? GetInstance(string name)` | `YamaEngine/Materials/MaterialEditor.cs` | 1377 |
| `GetIntMeta` | `ShaderGraphNode` | `int GetIntMeta(string key, int defaultValue = 0)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 519 |
| `GetMasterNode` | `MaterialEditorGraph` | `MaterialEditorNode? GetMasterNode()` | `YamaEngine/Materials/MaterialEditor.cs` | 954 |
| `GetMasterNode` | `MaterialGraph` | `MaterialNode? GetMasterNode()` | `YamaEngine/Materials/MaterialGraph.cs` | 720 |
| `GetMatrixParameter` | `MaterialParameterCollection` | `Matrix4x4 GetMatrixParameter(string name, Matrix4x4 fallback = default)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 256 |
| `GetMergedParameters` | `MaterialInstanceReal` | `MaterialParameterCollection GetMergedParameters()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 492 |
| `GetOutgoingConnections` | `MaterialEditorGraph` | `List<MaterialConnection> GetOutgoingConnections(string nodeId, string pinId)` | `YamaEngine/Materials/MaterialEditor.cs` | 724 |
| `GetOutgoingConnections` | `MaterialGraph` | `List<MaterialEdge> GetOutgoingConnections(string nodeId, string outputPinId)` | `YamaEngine/Materials/MaterialGraph.cs` | 714 |
| `GetOutgoingConnections` | `ShaderGraph` | `List<ShaderGraphConnection> GetOutgoingConnections(string nodeId, string outputPinId)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 872 |
| `GetOutput` | `MaterialEditorNode` | `MaterialPin? GetOutput(string name)` | `YamaEngine/Materials/MaterialEditor.cs` | 277 |
| `GetOutput` | `MaterialNode` | `Pin? GetOutput(string name)` | `YamaEngine/Materials/MaterialGraph.cs` | 465 |
| `GetOutputNode` | `ShaderGraph` | `ShaderGraphNode? GetOutputNode()` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 795 |
| `GetOutputPin` | `ShaderGraphNode` | `ShaderGraphPin? GetOutputPin(string name)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 468 |
| `GetOverride` | `MaterialInstance` | `Vector4? GetOverride(string parameterName)` | `YamaEngine/Materials/MaterialEditor.cs` | 474 |
| `GetPackedConstants` | `PbrMaterialConstants` | `PbrMaterialConstants GetPackedConstants()` | `YamaEngine/Materials/PbrMaterial.cs` | 134 |
| `GetPackedConstantsBytes` | `PbrMaterialConstants` | `byte[] GetPackedConstantsBytes()` | `YamaEngine/Materials/PbrMaterial.cs` | 155 |
| `GetParameterCollection` | `MaterialEditorSystem` | `MaterialParameterCollection? GetParameterCollection(string name)` | `YamaEngine/Materials/MaterialEditor.cs` | 1352 |
| `GetReachableNodeIds` | `ShaderGraph` | `HashSet<string> GetReachableNodeIds()` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1170 |
| `GetRenderTarget` | `MaterialPreviewRenderer` | `RHITexture GetRenderTarget()` | `YamaEngine/Materials/MaterialEditor.cs` | 1221 |
| `GetRenderTargetSRV` | `MaterialPreviewRenderer` | `RHIDescriptorHandle GetRenderTargetSRV()` | `YamaEngine/Materials/MaterialEditor.cs` | 1215 |
| `GetScalarParameter` | `MaterialParameterCollection` | `float GetScalarParameter(string name, float fallback = 0f)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 171 |
| `GetSortKey` | `MaterialInstanceReal` | `MaterialSortKey GetSortKey()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 533 |
| `GetStringMeta` | `ShaderGraphNode` | `string GetStringMeta(string key, string defaultValue = "")` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 499 |
| `GetTextureParameter` | `MaterialParameterCollection` | `TextureHandleReal GetTextureParameter(string name)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 232 |
| `GetUsedChannels` | `UvSetManager` | `List<int> GetUsedChannels()` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 347 |
| `GetVectorMeta` | `ShaderGraphNode` | `Vector4 GetVectorMeta(string key, Vector4 defaultValue = default)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 489 |
| `GetVectorParameter` | `MaterialParameterCollection` | `Vector4 GetVectorParameter(string name, Vector4 fallback = default)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 195 |
| `Graph` | `ShaderGraphCompiler` | `MaterialGraph Graph` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 683 |
| `Group` | `MaterialParameter` | `string Group` | `YamaEngine/Materials/MaterialEditor.cs` | 405 |
| `Group` | `ShaderGraphProperty` | `string Group` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 593 |
| `Guid` | `LayeredMaterial` | `string Guid` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 489 |
| `Guid` | `MaterialEditorGraph` | `string Guid` | `YamaEngine/Materials/MaterialEditor.cs` | 507 |
| `Guid` | `MaterialFunction` | `string Guid` | `YamaEngine/Materials/MaterialEditor.cs` | 344 |
| `Guid` | `MaterialGraph` | `string Guid` | `YamaEngine/Materials/MaterialGraph.cs` | 553 |
| `Guid` | `PbrMaterial` | `string Guid` | `YamaEngine/Materials/PbrMaterial.cs` | 10 |
| `Guid` | `ShaderGraph` | `string Guid` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 692 |
| `HasCycle` | `MaterialEditorGraph` | `bool HasCycle()` | `YamaEngine/Materials/MaterialEditor.cs` | 999 |
| `HasCycle` | `ShaderGraph` | `bool HasCycle()` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 980 |
| `Hash` | `MaterialNameHash` | `static ulong Hash(string s)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 85 |
| `Hash` | `ParameterOverride` | `ulong Hash` | `YamaEngine/Materials/MaterialSystemReal.cs` | 424 |
| `Hash` | `ShaderCacheEntry` | `string Hash` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 176 |
| `Hash` | `ShaderVariantKey` | `ulong Hash` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 89 |
| `HashCombine` | `MaterialCompiler` | `static ulong HashCombine(ulong seed, ulong value)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 759 |
| `HashIgnoreCase` | `MaterialNameHash` | `static ulong HashIgnoreCase(string s)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 98 |
| `Height` | `MaterialLayerProperties` | `float Height` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 93 |
| `Height` | `MaterialPreviewRenderer` | `int Height` | `YamaEngine/Materials/MaterialEditor.cs` | 1152 |
| `HeightBlend` | `MaterialLayerBlend` | `static float HeightBlend(float heightA, float heightB, float weight, float sharpness = 1f)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 279 |
| `HeightBlendOffset` | `TerrainMaterialLayer` | `float HeightBlendOffset` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 674 |
| `HlslDefaultValue` | `ShaderGraphProperty` | `string HlslDefaultValue` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 620 |
| `HlslType` | `MaterialParameter` | `string? HlslType` | `YamaEngine/Materials/MaterialEditor.cs` | 432 |
| `HlslType` | `MaterialPin` | `string HlslType` | `YamaEngine/Materials/MaterialEditor.cs` | 211 |
| `HlslType` | `ShaderGraphProperty` | `string HlslType` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 605 |
| `HlslTypeString` | `ShaderGraphPin` | `string HlslTypeString` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 247 |
| `Id` | `MaterialConnection` | `string Id` | `YamaEngine/Materials/MaterialEditor.cs` | 317 |
| `Id` | `MaterialEdge` | `string Id` | `YamaEngine/Materials/MaterialGraph.cs` | 482 |
| `Id` | `MaterialEditorNode` | `string Id` | `YamaEngine/Materials/MaterialEditor.cs` | 243 |
| `Id` | `MaterialLayer` | `string Id` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 158 |
| `Id` | `MaterialNode` | `string Id` | `YamaEngine/Materials/MaterialGraph.cs` | 169 |
| `Id` | `MaterialPin` | `string Id` | `YamaEngine/Materials/MaterialEditor.cs` | 187 |
| `Id` | `Pin` | `string Id` | `YamaEngine/Materials/MaterialGraph.cs` | 60 |
| `Id` | `ShaderGraphConnection` | `string Id` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 355 |
| `Id` | `ShaderGraphNode` | `string Id` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 385 |
| `Id` | `ShaderGraphPin` | `string Id` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 208 |
| `Id` | `ShaderGraphProperty` | `string Id` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 566 |
| `Id` | `TerrainMaterialLayer` | `string Id` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 646 |
| `Id` | `TextureHandleReal` | `int Id` | `YamaEngine/Materials/MaterialSystemReal.cs` | 65 |
| `Includes` | `MaterialGraph` | `List<string> Includes` | `YamaEngine/Materials/MaterialGraph.cs` | 583 |
| `InitializePins` | `MaterialNode` | `MaterialNode InitializePins()` | `YamaEngine/Materials/MaterialGraph.cs` | 214 |
| `InlineSimpleNodes` | `ShaderGraphCompilerOptions` | `bool InlineSimpleNodes` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1382 |
| `InputParameters` | `MaterialFunction` | `List<FunctionParameter> InputParameters` | `YamaEngine/Materials/MaterialEditor.cs` | 353 |
| `InputPins` | `MaterialEditorNode` | `List<MaterialPin> InputPins` | `YamaEngine/Materials/MaterialEditor.cs` | 264 |
| `InputPins` | `MaterialNode` | `List<Pin> InputPins` | `YamaEngine/Materials/MaterialGraph.cs` | 205 |
| `InputPins` | `ShaderGraphNode` | `List<ShaderGraphPin> InputPins` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 413 |
| `Insert` | `MaterialLayerStack` | `bool Insert(int index, MaterialLayer layer)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 409 |
| `InstanceEditable` | `MaterialParameter` | `bool InstanceEditable` | `YamaEngine/Materials/MaterialEditor.cs` | 411 |
| `Instances` | `MaterialEditorSystem` | `IReadOnlyDictionary<string, MaterialInstance> Instances` | `YamaEngine/Materials/MaterialEditor.cs` | 1256 |
| `IntDefaultValue` | `ShaderGraphPin` | `int IntDefaultValue` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 223 |
| `IntValue` | `ShaderGraphProperty` | `int IntValue` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 590 |
| `Invalid` | `TextureHandleReal` | `static TextureHandleReal Invalid` | `YamaEngine/Materials/MaterialSystemReal.cs` | 69 |
| `InvalidateAllPreviews` | `ShaderGraph` | `void InvalidateAllPreviews()` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1203 |
| `Invert` | `VertexColorMask` | `bool Invert` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 128 |
| `IsCubeMap` | `ShaderGraphCompiler` | `bool IsCubeMap` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 809 |
| `IsDirty` | `MaterialParameterCollection` | `bool IsDirty = true` | `YamaEngine/Materials/MaterialSystemReal.cs` | 148 |
| `IsFull` | `MaterialLayerStack` | `bool IsFull` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 393 |
| `IsTransitioning` | `MaterialLayer` | `bool IsTransitioning` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 189 |
| `IsTypeCompatible` | `MaterialEditorGraph` | `static bool IsTypeCompatible(PinDataType output, PinDataType input)` | `YamaEngine/Materials/MaterialEditor.cs` | 736 |
| `IsValid` | `TextureHandleReal` | `bool IsValid` | `YamaEngine/Materials/MaterialSystemReal.cs` | 68 |
| `Key` | `MaterialSortKey` | `readonly ulong Key` | `YamaEngine/Materials/MaterialSystemReal.cs` | 290 |
| `KeyString` | `ShaderVariantKey` | `string KeyString` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 88 |
| `Keywords` | `MaterialEditorGraph` | `List<MaterialKeyword> Keywords` | `YamaEngine/Materials/MaterialEditor.cs` | 540 |
| `Keywords` | `MaterialGraph` | `List<ShaderKeyword> Keywords` | `YamaEngine/Materials/MaterialGraph.cs` | 568 |
| `Keywords` | `PbrMaterial` | `Dictionary<string, string> Keywords` | `YamaEngine/Materials/PbrMaterial.cs` | 62 |
| `Keywords` | `ShaderCompileOptions` | `HashSet<string> Keywords` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 53 |
| `Language` | `ShaderCompileOptions` | `ShaderTargetLanguage Language` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 52 |
| `Layers` | `MaterialLayerStack` | `IReadOnlyList<MaterialLayer> Layers` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 395 |
| `Lerp` | `struct` | `static MaterialValue Lerp(MaterialValue a, MaterialValue b, float t)` | `YamaEngine/Materials/MaterialGraph.cs` | 1085 |
| `Level` | `ShaderGraphValidationError` | `ShaderGraphValidationErrorLevel Level` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 655 |
| `LoadFromFile` | `MaterialParameterSerializer` | `static MaterialReal LoadFromFile(string path)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 1092 |
| `MarkUsed` | `UvSetManager` | `void MarkUsed(int channel)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 328 |
| `MaskClipValue` | `MaterialReal` | `float MaskClipValue = 0.5f` | `YamaEngine/Materials/MaterialSystemReal.cs` | 355 |
| `MaskMode` | `MaterialLayer` | `MaskDriveMode MaskMode` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 172 |
| `MaskTexturePath` | `MaterialLayer` | `string MaskTexturePath` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 170 |
| `Material` | `MaterialLayerComponent` | `LayeredMaterial? Material` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 751 |
| `MaterialDomain` | `ShaderGraph` | `string MaterialDomain` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 713 |
| `MaterialEditorSystem` | `MaterialEditorSystem` | `MaterialEditorSystem(RHIDevice device, int previewSize = 256)` | `YamaEngine/Materials/MaterialEditor.cs` | 1266 |
| `MaterialGuid` | `ShaderCacheEntry` | `string MaterialGuid` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 177 |
| `MaterialInstanceReal` | `MaterialInstanceReal` | `MaterialInstanceReal(MaterialReal parent)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 452 |
| `MaterialLayerSystem` | `MaterialLayerSystem` | `MaterialLayerSystem(RHIDevice? device = null)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 786 |
| `MaterialPreviewRenderer` | `MaterialPreviewRenderer` | `MaterialPreviewRenderer(RHIDevice device, int width = 256, int height = 256)` | `YamaEngine/Materials/MaterialEditor.cs` | 1160 |
| `MaterialProxy` | `MaterialProxy` | `MaterialProxy(MaterialReal source)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 572 |
| `MaterialReal` | `MaterialReal` | `MaterialReal()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 369 |
| `MaterialReal` | `MaterialReal` | `MaterialReal(string name)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 370 |
| `MaterialSortKey` | `MaterialSortKey` | `MaterialSortKey(ulong key)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 292 |
| `MaterialSortKey` | `MaterialSortKey` | `MaterialSortKey(int shaderId, MaterialBlendModeReal blend, MaterialRenderPassReal pass, ushort flags)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 295 |
| `MaterialValue` | `struct` | `MaterialValue(float value) : this(value, new Vector4(value, value, value, value), string.Empty)` | `YamaEngine/Materials/MaterialGraph.cs` | 1066 |
| `MaterialValue` | `struct` | `MaterialValue(Vector4 value) : this(value.X, value, string.Empty)` | `YamaEngine/Materials/MaterialGraph.cs` | 1067 |
| `MaterialValue` | `struct` | `MaterialValue(string texturePath) : this(0f, Vector4.Zero, texturePath)` | `YamaEngine/Materials/MaterialGraph.cs` | 1068 |
| `MaxHeight` | `TerrainMaterialLayer` | `float MaxHeight` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 658 |
| `MaxLayers` | `MaterialLayerBlend` | `const int MaxLayers = 8` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 247 |
| `MaxSlope` | `TerrainMaterialLayer` | `float MaxSlope` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 662 |
| `MaxValue` | `ShaderGraphProperty` | `float MaxValue` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 602 |
| `MeshShaderSource` | `ShaderCompileResult` | `string? MeshShaderSource` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 75 |
| `MeshSource` | `ShaderCacheEntry` | `string MeshSource` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 182 |
| `Message` | `ShaderGraphValidationError` | `string Message` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 658 |
| `Metadata` | `ShaderGraphNode` | `Dictionary<string, object> Metadata` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 422 |
| `Metallic` | `MaterialLayerProperties` | `float Metallic` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 85 |
| `Metallic` | `MaterialPreviewResult` | `float Metallic` | `YamaEngine/Materials/MaterialGraph.cs` | 1273 |
| `Metallic` | `PbrMaterial` | `float Metallic` | `YamaEngine/Materials/PbrMaterial.cs` | 20 |
| `MetallicMap` | `PbrMaterial` | `string MetallicMap` | `YamaEngine/Materials/PbrMaterial.cs` | 42 |
| `MinHeight` | `TerrainMaterialLayer` | `float MinHeight` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 656 |
| `MinSlope` | `TerrainMaterialLayer` | `float MinSlope` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 660 |
| `MinValue` | `ShaderGraphProperty` | `float MinValue` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 599 |
| `Mode` | `ShaderGraphPinPreview` | `ShaderGraphPreviewMode Mode` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 129 |
| `MoveDown` | `MaterialLayerStack` | `void MoveDown(MaterialLayer layer)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 457 |
| `MoveUp` | `MaterialLayerStack` | `void MoveUp(MaterialLayer layer)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 447 |
| `Multiply` | `struct` | `MaterialValue Multiply(MaterialValue other)` | `YamaEngine/Materials/MaterialGraph.cs` | 1080 |
| `Name` | `FunctionParameter` | `string Name` | `YamaEngine/Materials/MaterialEditor.cs` | 385 |
| `Name` | `LayeredMaterial` | `string Name` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 491 |
| `Name` | `MaterialEditorGraph` | `string Name` | `YamaEngine/Materials/MaterialEditor.cs` | 510 |
| `Name` | `MaterialEditorNode` | `string Name` | `YamaEngine/Materials/MaterialEditor.cs` | 249 |
| `Name` | `MaterialFunction` | `string Name` | `YamaEngine/Materials/MaterialEditor.cs` | 347 |
| `Name` | `MaterialGraph` | `string Name` | `YamaEngine/Materials/MaterialGraph.cs` | 556 |
| `Name` | `MaterialInstance` | `string Name` | `YamaEngine/Materials/MaterialEditor.cs` | 459 |
| `Name` | `MaterialKeyword` | `string Name` | `YamaEngine/Materials/MaterialEditor.cs` | 1123 |
| `Name` | `MaterialLayer` | `string Name` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 160 |
| `Name` | `MaterialLayerSystem` | `string Name` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 777 |
| `Name` | `MaterialNode` | `string Name` | `YamaEngine/Materials/MaterialGraph.cs` | 172 |
| `Name` | `MaterialParameter` | `string Name` | `YamaEngine/Materials/MaterialEditor.cs` | 396 |
| `Name` | `MaterialParameterCollection` | `string Name` | `YamaEngine/Materials/MaterialSystemReal.cs` | 151 |
| `Name` | `MaterialPin` | `string Name` | `YamaEngine/Materials/MaterialEditor.cs` | 193 |
| `Name` | `MaterialReal` | `string Name = "Material"` | `YamaEngine/Materials/MaterialSystemReal.cs` | 325 |
| `Name` | `ParameterOverride` | `string Name` | `YamaEngine/Materials/MaterialSystemReal.cs` | 423 |
| `Name` | `PbrMaterial` | `string Name` | `YamaEngine/Materials/PbrMaterial.cs` | 11 |
| `Name` | `Pin` | `string Name` | `YamaEngine/Materials/MaterialGraph.cs` | 63 |
| `Name` | `ShaderGraph` | `string Name` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 695 |
| `Name` | `ShaderGraphPin` | `string Name` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 211 |
| `Name` | `ShaderGraphProperty` | `string Name` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 569 |
| `Name` | `ShaderKeyword` | `string Name` | `YamaEngine/Materials/MaterialGraph.cs` | 1037 |
| `Name` | `TerrainMaterialLayer` | `string Name` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 648 |
| `Name` | `TextureHandleReal` | `string Name` | `YamaEngine/Materials/MaterialSystemReal.cs` | 66 |
| `NeedsGPUUpload` | `MaterialLayerComponent` | `bool NeedsGPUUpload` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 759 |
| `NeedsMerge` | `MaterialInstanceReal` | `bool NeedsMerge = true` | `YamaEngine/Materials/MaterialSystemReal.cs` | 450 |
| `NextSamplerRegister` | `ShaderGraphCompiler` | `int NextSamplerRegister` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 694 |
| `NextTextureRegister` | `ShaderGraphCompiler` | `int NextTextureRegister` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 691 |
| `NodeCodeGenContext` | `ShaderGraphCompiler` | `NodeCodeGenContext(MaterialGraph graph, ShaderCompileOptions options,` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 702 |
| `NodeId` | `ShaderGraphValidationError` | `string? NodeId` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 661 |
| `NodePreview` | `ShaderGraphNode` | `ShaderGraphPinPreview NodePreview` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 419 |
| `NodeType` | `MaterialEditorNode` | `EditorNodeType NodeType` | `YamaEngine/Materials/MaterialEditor.cs` | 246 |
| `NodeType` | `ShaderGraphNode` | `string NodeType` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 389 |
| `Nodes` | `MaterialEditorGraph` | `List<MaterialEditorNode> Nodes` | `YamaEngine/Materials/MaterialEditor.cs` | 528 |
| `Nodes` | `MaterialFunction` | `List<MaterialEditorNode> Nodes` | `YamaEngine/Materials/MaterialEditor.cs` | 359 |
| `Nodes` | `MaterialGraph` | `List<MaterialNode> Nodes` | `YamaEngine/Materials/MaterialGraph.cs` | 559 |
| `Nodes` | `ShaderGraph` | `List<ShaderGraphNode> Nodes` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 701 |
| `NormalBlend` | `MaterialLayerBlend` | `static Vector3 NormalBlend(Vector3 baseNormal, Vector3 detailNormal)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 304 |
| `NormalMap` | `PbrMaterial` | `string NormalMap` | `YamaEngine/Materials/PbrMaterial.cs` | 41 |
| `NormalScale` | `MaterialLayerProperties` | `float NormalScale` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 87 |
| `NormalScale` | `PbrMaterial` | `float NormalScale` | `YamaEngine/Materials/PbrMaterial.cs` | 32 |
| `OcclusionMap` | `PbrMaterial` | `string OcclusionMap` | `YamaEngine/Materials/PbrMaterial.cs` | 44 |
| `Opacity` | `MaterialLayerProperties` | `float Opacity` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 95 |
| `OpacityMaskClipValue` | `MaterialEditorGraph` | `float OpacityMaskClipValue` | `YamaEngine/Materials/MaterialEditor.cs` | 522 |
| `OpacityMaskClipValue` | `MaterialGraph` | `float OpacityMaskClipValue` | `YamaEngine/Materials/MaterialGraph.cs` | 580 |
| `OpenMaterial` | `MaterialEditorSystem` | `MaterialEditorGraph OpenMaterial(string path)` | `YamaEngine/Materials/MaterialEditor.cs` | 1291 |
| `OptimizeUnusedNodes` | `ShaderGraphCompilerOptions` | `bool OptimizeUnusedNodes` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1376 |
| `Options` | `ShaderGraphCompiler` | `ShaderCompileOptions Options` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 684 |
| `OutputParameters` | `MaterialFunction` | `List<FunctionParameter> OutputParameters` | `YamaEngine/Materials/MaterialEditor.cs` | 356 |
| `OutputPins` | `MaterialEditorNode` | `List<MaterialPin> OutputPins` | `YamaEngine/Materials/MaterialEditor.cs` | 267 |
| `OutputPins` | `MaterialNode` | `List<Pin> OutputPins` | `YamaEngine/Materials/MaterialGraph.cs` | 208 |
| `OutputPins` | `ShaderGraphNode` | `List<ShaderGraphPin> OutputPins` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 416 |
| `Overridden` | `ParameterOverride` | `bool Overridden` | `YamaEngine/Materials/MaterialSystemReal.cs` | 425 |
| `OverrideScalarParameter` | `MaterialInstanceReal` | `void OverrideScalarParameter(string name, float value)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 458 |
| `OverrideTextureParameter` | `MaterialInstanceReal` | `void OverrideTextureParameter(string name, TextureHandleReal value)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 476 |
| `OverrideType` | `MaterialParameterOverride` | `MaterialParameterType OverrideType` | `YamaEngine/Materials/MaterialGraph.cs` | 532 |
| `OverrideVectorParameter` | `MaterialInstanceReal` | `void OverrideVectorParameter(string name, Vector4 value)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 467 |
| `Overrides` | `MaterialInstance` | `Dictionary<string, Vector4> Overrides` | `YamaEngine/Materials/MaterialEditor.cs` | 465 |
| `OwnerNodeId` | `MaterialPin` | `string OwnerNodeId` | `YamaEngine/Materials/MaterialEditor.cs` | 190 |
| `PBRParams` | `PbrMaterialConstants` | `Vector4 PBRParams` | `YamaEngine/Materials/PbrMaterial.cs` | 119 |
| `ParameterCollectionRefs` | `MaterialEditorGraph` | `List<string> ParameterCollectionRefs` | `YamaEngine/Materials/MaterialEditor.cs` | 537 |
| `ParameterCollections` | `MaterialEditorSystem` | `IReadOnlyDictionary<string, MaterialParameterCollection> ParameterCollections` | `YamaEngine/Materials/MaterialEditor.cs` | 1253 |
| `ParameterName` | `MaterialParameterOverride` | `string ParameterName` | `YamaEngine/Materials/MaterialGraph.cs` | 531 |
| `ParameterName` | `ShaderGraphCompiler` | `string ParameterName` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 806 |
| `ParameterType` | `MaterialParameter` | `MaterialParameterType ParameterType` | `YamaEngine/Materials/MaterialEditor.cs` | 420 |
| `Parameters` | `CmdType` | `MaterialParameterCollection? Parameters` | `YamaEngine/Materials/MaterialSystemReal.cs` | 545 |
| `Parameters` | `MaterialEditorGraph` | `List<MaterialParameter> Parameters` | `YamaEngine/Materials/MaterialEditor.cs` | 534 |
| `Parameters` | `MaterialEditorNode` | `Dictionary<string, string> Parameters` | `YamaEngine/Materials/MaterialEditor.cs` | 270 |
| `Parameters` | `MaterialGraph` | `List<MaterialParameter> Parameters` | `YamaEngine/Materials/MaterialGraph.cs` | 565 |
| `Parameters` | `ShaderGraphCompiler` | `List<MaterialParameter> Parameters` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 700 |
| `Parent` | `MaterialInstanceReal` | `MaterialReal Parent` | `YamaEngine/Materials/MaterialSystemReal.cs` | 437 |
| `ParentMaterialPath` | `MaterialInstance` | `string ParentMaterialPath` | `YamaEngine/Materials/MaterialEditor.cs` | 462 |
| `PinId` | `ShaderGraphValidationError` | `string? PinId` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 664 |
| `PinVarNames` | `ShaderGraphCompiler` | `Dictionary<string, string> PinVarNames` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 688 |
| `PixelBytecode` | `MaterialCompileResult` | `byte[] PixelBytecode` | `YamaEngine/Materials/MaterialSystemReal.cs` | 673 |
| `PixelShaderSource` | `ShaderCompileResult` | `string? PixelShaderSource` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 73 |
| `PixelShaderSource` | `ShaderGraphCompileResult` | `string? PixelShaderSource` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1313 |
| `PixelSource` | `ShaderCacheEntry` | `string PixelSource` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 180 |
| `Position` | `MaterialEditorNode` | `Vector2 Position` | `YamaEngine/Materials/MaterialEditor.cs` | 255 |
| `Position` | `MaterialNode` | `Vector2 Position` | `YamaEngine/Materials/MaterialGraph.cs` | 178 |
| `Position` | `ShaderGraphNode` | `Vector2 Position` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 398 |
| `PrecompileVariants` | `MaterialCompiler` | `void PrecompileVariants(MaterialReal material, List<HashSet<string>> keywordCombinations)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 939 |
| `Preview` | `ShaderGraphPin` | `ShaderGraphPinPreview Preview` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 244 |
| `PreviewRenderer` | `MaterialEditorSystem` | `MaterialPreviewRenderer PreviewRenderer` | `YamaEngine/Materials/MaterialEditor.cs` | 1259 |
| `Properties` | `MaterialLayer` | `MaterialLayerProperties Properties = MaterialLayerProperties.Default` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 192 |
| `Properties` | `MaterialNode` | `Dictionary<string, string> Properties` | `YamaEngine/Materials/MaterialGraph.cs` | 202 |
| `Properties` | `ShaderGraph` | `List<ShaderGraphProperty> Properties` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 707 |
| `Properties` | `TerrainMaterialLayer` | `MaterialLayerProperties Properties = MaterialLayerProperties.Default` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 653 |
| `PropertyType` | `ShaderGraphProperty` | `ShaderGraphPropertyType PropertyType` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 575 |
| `Proxy` | `MaterialReal` | `MaterialProxy? Proxy` | `YamaEngine/Materials/MaterialSystemReal.cs` | 367 |
| `Put` | `ShaderCache` | `void Put(ShaderCacheEntry entry)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 275 |
| `Range` | `MaterialParameter` | `Vector2 Range` | `YamaEngine/Materials/MaterialEditor.cs` | 435 |
| `Read` | `MaterialEditorGraph` | `static MaterialEditorGraph Read(string path)` | `YamaEngine/Materials/MaterialEditor.cs` | 1100 |
| `Read` | `MaterialGraph` | `static MaterialGraph Read(string path)` | `YamaEngine/Materials/MaterialGraph.cs` | 999 |
| `Read` | `MetadataJsonConverter` | `override Dictionary<string, object>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1449 |
| `Read` | `PbrMaterialConstants` | `static PbrMaterial Read(string path)` | `YamaEngine/Materials/PbrMaterial.cs` | 216 |
| `Read` | `ShaderGraph` | `static ShaderGraph Read(string path)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1252 |
| `Register` | `ShaderGraphCompiler` | `string Register` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 804 |
| `RegisterFunction` | `MaterialEditorSystem` | `void RegisterFunction(MaterialFunction function)` | `YamaEngine/Materials/MaterialEditor.cs` | 1328 |
| `RegisterFunction` | `ShaderGraphCompiler` | `void RegisterFunction(MaterialFunction function)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 522 |
| `RegisterParameterCollection` | `MaterialEditorSystem` | `void RegisterParameterCollection(MaterialParameterCollection collection)` | `YamaEngine/Materials/MaterialEditor.cs` | 1346 |
| `ReleaseEntityResources` | `MaterialLayerSystem` | `void ReleaseEntityResources(int entityId)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 991 |
| `RemapMax` | `VertexColorMask` | `float RemapMax = 1f` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 126 |
| `RemapMin` | `VertexColorMask` | `float RemapMin` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 124 |
| `Remove` | `MaterialLayerStack` | `bool Remove(MaterialLayer layer)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 419 |
| `RemoveById` | `MaterialLayerStack` | `bool RemoveById(string id)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 426 |
| `RemoveEdge` | `MaterialGraph` | `bool RemoveEdge(string edgeId)` | `YamaEngine/Materials/MaterialGraph.cs` | 702 |
| `RemoveLayer` | `LayeredMaterial` | `bool RemoveLayer(MaterialLayer layer)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 506 |
| `RemoveLayerFromEntity` | `MaterialLayerSystem` | `static void RemoveLayerFromEntity(EntityComponentSystem ecs, int entityId, MaterialLayer layer)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 965 |
| `RemoveNode` | `MaterialEditorGraph` | `bool RemoveNode(string nodeId)` | `YamaEngine/Materials/MaterialEditor.cs` | 669 |
| `RemoveNode` | `MaterialGraph` | `bool RemoveNode(string nodeId)` | `YamaEngine/Materials/MaterialGraph.cs` | 658 |
| `RemoveNode` | `ShaderGraph` | `bool RemoveNode(string nodeId)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 776 |
| `Render` | `MaterialPreviewRenderer` | `void Render(RHICommandList cmdList, RHIPipelineState pso,` | `YamaEngine/Materials/MaterialEditor.cs` | 1189 |
| `RenderPass` | `MaterialSortKey` | `MaterialRenderPassReal RenderPass` | `YamaEngine/Materials/MaterialSystemReal.cs` | 306 |
| `RenderPasses` | `MaterialReal` | `MaterialRenderPassReal RenderPasses = MaterialRenderPassReal.GeometryBuffer \| MaterialRenderPassReal.DepthOnly` | `YamaEngine/Materials/MaterialSystemReal.cs` | 340 |
| `RenderPreview` | `MaterialEditorSystem` | `void RenderPreview(RHICommandList cmdList, RHIPipelineState pso,` | `YamaEngine/Materials/MaterialEditor.cs` | 1538 |
| `RenderThreadSortKey` | `MaterialProxy` | `MaterialSortKey RenderThreadSortKey` | `YamaEngine/Materials/MaterialSystemReal.cs` | 563 |
| `Roughness` | `MaterialLayerProperties` | `float Roughness` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 83 |
| `Roughness` | `MaterialPreviewResult` | `float Roughness` | `YamaEngine/Materials/MaterialGraph.cs` | 1274 |
| `Roughness` | `PbrMaterial` | `float Roughness` | `YamaEngine/Materials/PbrMaterial.cs` | 22 |
| `RoughnessMap` | `PbrMaterial` | `string RoughnessMap` | `YamaEngine/Materials/PbrMaterial.cs` | 43 |
| `SampleType` | `ShaderGraphCompiler` | `PinDataType SampleType` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 808 |
| `SamplerRegister` | `ShaderGraphCompiler` | `string SamplerRegister` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 805 |
| `SamplerSlotCount` | `ShaderGraphStatistics` | `int SamplerSlotCount` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1355 |
| `SaveCurrent` | `MaterialEditorSystem` | `void SaveCurrent(string path)` | `YamaEngine/Materials/MaterialEditor.cs` | 1298 |
| `SaveToFile` | `MaterialParameterSerializer` | `static void SaveToFile(MaterialReal material, string path)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 1088 |
| `ScalarValue` | `ParameterOverride` | `float ScalarValue` | `YamaEngine/Materials/MaterialSystemReal.cs` | 426 |
| `ScalarValue` | `ShaderGraphPinPreview` | `float ScalarValue` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 132 |
| `ScalarValue` | `ShaderGraphProperty` | `float ScalarValue` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 578 |
| `ScanGraph` | `UvSetManager` | `void ScanGraph(MaterialGraph graph)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 335 |
| `SelectedNodeIds` | `MaterialEditorGraph` | `HashSet<string> SelectedNodeIds` | `YamaEngine/Materials/MaterialEditor.cs` | 634 |
| `Serialize` | `MaterialParameterSerializer` | `static string Serialize(MaterialReal material)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 961 |
| `SetBoolMeta` | `ShaderGraphNode` | `void SetBoolMeta(string key, bool value)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 516 |
| `SetEntityLayerWeight` | `MaterialLayerSystem` | `static void SetEntityLayerWeight(EntityComponentSystem ecs, int entityId,` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 979 |
| `SetFloatMeta` | `ShaderGraphNode` | `void SetFloatMeta(string key, float value)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 486 |
| `SetIntMeta` | `ShaderGraphNode` | `void SetIntMeta(string key, int value)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 526 |
| `SetLayerVisible` | `LayeredMaterial` | `void SetLayerVisible(string layerId, bool visible, bool transition = true)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 512 |
| `SetLayerWeight` | `LayeredMaterial` | `void SetLayerWeight(string layerId, float weight, bool transition = true)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 527 |
| `SetMatrixParameter` | `MaterialParameterCollection` | `void SetMatrixParameter(string name, Matrix4x4 value)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 239 |
| `SetMatrixParameter` | `MaterialReal` | `void SetMatrixParameter(string name, Matrix4x4 value)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 393 |
| `SetOverride` | `MaterialInstance` | `void SetOverride(string parameterName, Vector4 value)` | `YamaEngine/Materials/MaterialEditor.cs` | 468 |
| `SetScalarArray` | `MaterialParameterCollection` | `void SetScalarArray(string name, float[] values)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 263 |
| `SetScalarParameter` | `MaterialParameterCollection` | `void SetScalarParameter(string name, float value)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 154 |
| `SetScalarParameter` | `MaterialReal` | `void SetScalarParameter(string name, float value)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 381 |
| `SetStringMeta` | `ShaderGraphNode` | `void SetStringMeta(string key, string value)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 506 |
| `SetTextureParameter` | `MaterialParameterCollection` | `void SetTextureParameter(string name, TextureHandleReal value)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 215 |
| `SetTextureParameter` | `MaterialReal` | `void SetTextureParameter(string name, TextureHandleReal value)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 389 |
| `SetValue` | `MaterialParameterCollection` | `void SetValue(string name, Vector4 value)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 202 |
| `SetVectorArray` | `MaterialParameterCollection` | `void SetVectorArray(string name, Vector4[] values)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 270 |
| `SetVectorMeta` | `ShaderGraphNode` | `void SetVectorMeta(string key, Vector4 value)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 496 |
| `SetVectorParameter` | `MaterialParameterCollection` | `void SetVectorParameter(string name, Vector4 value)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 178 |
| `SetVectorParameter` | `MaterialReal` | `void SetVectorParameter(string name, Vector4 value)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 385 |
| `ShaderCache` | `ShaderCache` | `ShaderCache(string? cacheDir = null)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 197 |
| `ShaderGraphCompiler` | `ShaderGraphCompiler` | `ShaderGraphCompiler(ShaderCache? cache = null)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 516 |
| `ShaderId` | `MaterialReal` | `int ShaderId = -1` | `YamaEngine/Materials/MaterialSystemReal.cs` | 328 |
| `ShaderId` | `MaterialSortKey` | `int ShaderId` | `YamaEngine/Materials/MaterialSystemReal.cs` | 304 |
| `ShaderIncludeDefineManager` | `ShaderIncludeDefineManager` | `ShaderIncludeDefineManager(MaterialGraph graph, ShaderCompileOptions options)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 416 |
| `ShaderName` | `MaterialReal` | `string ShaderName = "DefaultLit"` | `YamaEngine/Materials/MaterialSystemReal.cs` | 331 |
| `ShaderVariantKey` | `ShaderVariantKey` | `ShaderVariantKey(IEnumerable<string> keywords)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 91 |
| `ShadingModel` | `MaterialEditorGraph` | `MaterialShadingModel ShadingModel` | `YamaEngine/Materials/MaterialEditor.cs` | 516 |
| `ShadingModel` | `MaterialGraph` | `MaterialShadingModel ShadingModel` | `YamaEngine/Materials/MaterialGraph.cs` | 574 |
| `ShadingModel` | `MaterialReal` | `MaterialShadingModelReal ShadingModel = MaterialShadingModelReal.Lit` | `YamaEngine/Materials/MaterialSystemReal.cs` | 343 |
| `ShadingModel` | `ShaderGraph` | `string ShadingModel` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 719 |
| `Size` | `ShaderGraphNode` | `Vector2 Size` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 401 |
| `SizeInBytes` | `PbrMaterialConstants` | `const int SizeInBytes = 80` | `YamaEngine/Materials/PbrMaterial.cs` | 126 |
| `SliderMax` | `ShaderGraphPin` | `float SliderMax` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 238 |
| `SliderMin` | `ShaderGraphPin` | `float SliderMin` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 235 |
| `Sort` | `MaterialLayerStack` | `void Sort()` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 441 |
| `SortKey` | `CmdType` | `MaterialSortKey SortKey` | `YamaEngine/Materials/MaterialSystemReal.cs` | 546 |
| `SortKey` | `MaterialReal` | `MaterialSortKey SortKey` | `YamaEngine/Materials/MaterialSystemReal.cs` | 364 |
| `SortOrder` | `MaterialLayer` | `int SortOrder` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 195 |
| `SortOrder` | `MaterialParameter` | `int SortOrder` | `YamaEngine/Materials/MaterialEditor.cs` | 408 |
| `Source` | `MaterialProxy` | `MaterialReal Source` | `YamaEngine/Materials/MaterialSystemReal.cs` | 557 |
| `SourceModified` | `ShaderCacheEntry` | `DateTime SourceModified` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 184 |
| `SourceNodeId` | `ShaderGraphConnection` | `string SourceNodeId` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 358 |
| `SourcePinId` | `ShaderGraphConnection` | `string SourcePinId` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 361 |
| `Stack` | `LayeredMaterial` | `MaterialLayerStack Stack` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 493 |
| `Statistics` | `ShaderGraphCompileResult` | `ShaderGraphStatistics? Statistics` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1322 |
| `StringDefaultValue` | `ShaderGraphPin` | `string StringDefaultValue` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 229 |
| `Subtract` | `struct` | `MaterialValue Subtract(MaterialValue other)` | `YamaEngine/Materials/MaterialGraph.cs` | 1075 |
| `Success` | `MaterialCompileResult` | `bool Success` | `YamaEngine/Materials/MaterialSystemReal.cs` | 670 |
| `Success` | `ShaderCompileResult` | `bool Success` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 68 |
| `Success` | `ShaderGraphCompileResult` | `bool Success` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1304 |
| `TargetNodeId` | `ShaderGraphConnection` | `string TargetNodeId` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 364 |
| `TargetPinId` | `ShaderGraphConnection` | `string TargetPinId` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 367 |
| `TargetShaderModel` | `ShaderCompileOptions` | `RHIShaderModel TargetShaderModel` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 51 |
| `TargetShaderModel` | `ShaderGraph` | `string TargetShaderModel` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 710 |
| `TargetShaderModel` | `ShaderGraphCompilerOptions` | `string TargetShaderModel` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1367 |
| `TargetWeight` | `MaterialLayer` | `float TargetWeight` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 185 |
| `TextureBindings` | `ShaderGraphCompiler` | `List<TextureBinding> TextureBindings` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 697 |
| `TextureHandleReal` | `TextureHandleReal` | `TextureHandleReal(int id, string name)` | `YamaEngine/Materials/MaterialSystemReal.cs` | 67 |
| `TexturePath` | `MaterialNode` | `string TexturePath` | `YamaEngine/Materials/MaterialGraph.cs` | 193 |
| `TexturePath` | `MaterialParameter` | `string? TexturePath` | `YamaEngine/Materials/MaterialEditor.cs` | 429 |
| `TexturePath` | `MaterialParameterOverride` | `string TexturePath` | `YamaEngine/Materials/MaterialGraph.cs` | 535 |
| `TexturePath` | `ShaderGraphCompiler` | `string TexturePath` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 807 |
| `TexturePath` | `ShaderGraphProperty` | `string TexturePath` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 584 |
| `TextureSampleCount` | `ShaderGraphStatistics` | `int TextureSampleCount` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1346 |
| `TextureSlotCount` | `ShaderGraphStatistics` | `int TextureSlotCount` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1352 |
| `TextureThumbnailPath` | `ShaderGraphPinPreview` | `string? TextureThumbnailPath` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 138 |
| `TextureValue` | `ParameterOverride` | `TextureHandleReal TextureValue` | `YamaEngine/Materials/MaterialSystemReal.cs` | 428 |
| `Title` | `ShaderGraphNode` | `string Title` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 392 |
| `ToHlslDeclaration` | `MaterialParameter` | `string ToHlslDeclaration()` | `YamaEngine/Materials/MaterialEditor.cs` | 438 |
| `ToJson` | `ShaderGraph` | `string ToJson()` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1283 |
| `ToMaterialGraph` | `MaterialEditorGraph` | `MaterialGraph ToMaterialGraph()` | `YamaEngine/Materials/MaterialEditor.cs` | 546 |
| `ToNodeId` | `MaterialConnection` | `string ToNodeId` | `YamaEngine/Materials/MaterialEditor.cs` | 326 |
| `ToNodeId` | `MaterialEdge` | `string ToNodeId` | `YamaEngine/Materials/MaterialGraph.cs` | 491 |
| `ToPinId` | `MaterialConnection` | `string ToPinId` | `YamaEngine/Materials/MaterialEditor.cs` | 329 |
| `ToPinId` | `MaterialEdge` | `string ToPinId` | `YamaEngine/Materials/MaterialGraph.cs` | 494 |
| `ToString` | `MaterialSortKey` | `override string ToString()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 311 |
| `TopologicalSort` | `MaterialGraph` | `List<MaterialNode> TopologicalSort()` | `YamaEngine/Materials/MaterialGraph.cs` | 902 |
| `TopologicalSort` | `ShaderGraph` | `List<ShaderGraphNode> TopologicalSort()` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 941 |
| `TotalNodeCount` | `ShaderGraphStatistics` | `int TotalNodeCount` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1331 |
| `TransitionTo` | `MaterialLayer` | `void TransitionTo(float targetWeight)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 198 |
| `TryGet` | `ShaderCache` | `bool TryGet(string hash, ulong variantHash, out ShaderCacheEntry? entry)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 247 |
| `TwoSided` | `MaterialReal` | `bool TwoSided` | `YamaEngine/Materials/MaterialSystemReal.cs` | 346 |
| `Type` | `CmdType` | `CmdType Type` | `YamaEngine/Materials/MaterialSystemReal.cs` | 544 |
| `Type` | `MaterialNode` | `MaterialNodeType Type` | `YamaEngine/Materials/MaterialGraph.cs` | 175 |
| `UVChannel` | `MaterialNode` | `int UVChannel` | `YamaEngine/Materials/MaterialGraph.cs` | 199 |
| `UVOffset` | `PbrMaterial` | `Vector2 UVOffset` | `YamaEngine/Materials/PbrMaterial.cs` | 54 |
| `UVTiling` | `PbrMaterial` | `Vector2 UVTiling` | `YamaEngine/Materials/PbrMaterial.cs` | 52 |
| `UVTransform` | `PbrMaterialConstants` | `Vector4 UVTransform` | `YamaEngine/Materials/PbrMaterial.cs` | 121 |
| `UnregisterFunction` | `MaterialEditorSystem` | `bool UnregisterFunction(string name)` | `YamaEngine/Materials/MaterialEditor.cs` | 1337 |
| `Update` | `MaterialLayerSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 792 |
| `UpdateParameter` | `MaterialEditorSystem` | `void UpdateParameter(string collectionName, string paramName, Vector4 value)` | `YamaEngine/Materials/MaterialEditor.cs` | 1356 |
| `UpdateRenderThreadData` | `MaterialProxy` | `void UpdateRenderThreadData()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 615 |
| `UpdateTransition` | `MaterialLayer` | `bool UpdateTransition(float dt)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 205 |
| `UpdateTransitions` | `LayeredMaterial` | `void UpdateTransitions(float dt)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 541 |
| `UseCache` | `ShaderCompileOptions` | `bool UseCache` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 58 |
| `UseVertexColorMask` | `LayeredMaterial` | `bool UseVertexColorMask` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 496 |
| `UseWorldPositionMask` | `LayeredMaterial` | `bool UseWorldPositionMask` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 498 |
| `UsesWorldPositionOffset` | `MaterialEditorGraph` | `bool UsesWorldPositionOffset` | `YamaEngine/Materials/MaterialEditor.cs` | 525 |
| `Validate` | `MaterialEditorGraph` | `List<string> Validate()` | `YamaEngine/Materials/MaterialEditor.cs` | 960 |
| `Validate` | `MaterialFunction` | `List<string> Validate()` | `YamaEngine/Materials/MaterialEditor.cs` | 365 |
| `Validate` | `MaterialGraph` | `List<string> Validate()` | `YamaEngine/Materials/MaterialGraph.cs` | 798 |
| `Validate` | `PbrMaterial` | `List<string> Validate()` | `YamaEngine/Materials/PbrMaterial.cs` | 79 |
| `Validate` | `ShaderGraph` | `List<ShaderGraphValidationError> Validate()` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1018 |
| `VariantCount` | `ShaderGraphStatistics` | `int VariantCount` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1358 |
| `VariantHash` | `MaterialCompileResult` | `ulong VariantHash` | `YamaEngine/Materials/MaterialSystemReal.cs` | 675 |
| `VariantHash` | `ShaderCacheEntry` | `ulong VariantHash` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 178 |
| `Vector4` | `MaterialPreviewResult` | `Vector4 BaseColor = new Vector4(0.8f, 0.8f, 0.8f, 1f)` | `YamaEngine/Materials/MaterialGraph.cs` | 1275 |
| `VectorValue` | `MaterialNode` | `Vector4 VectorValue` | `YamaEngine/Materials/MaterialGraph.cs` | 187 |
| `VectorValue` | `MaterialParameter` | `Vector4 VectorValue` | `YamaEngine/Materials/MaterialEditor.cs` | 426 |
| `VectorValue` | `MaterialParameterOverride` | `Vector4 VectorValue` | `YamaEngine/Materials/MaterialGraph.cs` | 534 |
| `VectorValue` | `ParameterOverride` | `Vector4 VectorValue` | `YamaEngine/Materials/MaterialSystemReal.cs` | 427 |
| `VectorValue` | `ShaderGraphPinPreview` | `Vector4 VectorValue` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 135 |
| `VectorValue` | `ShaderGraphProperty` | `Vector4 VectorValue` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 581 |
| `Version` | `MaterialEditorGraph` | `int Version` | `YamaEngine/Materials/MaterialEditor.cs` | 504 |
| `Version` | `MaterialGraph` | `int Version` | `YamaEngine/Materials/MaterialGraph.cs` | 550 |
| `Version` | `PbrMaterial` | `int Version` | `YamaEngine/Materials/PbrMaterial.cs` | 9 |
| `Version` | `ShaderGraph` | `int Version` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 689 |
| `VertexBytecode` | `MaterialCompileResult` | `byte[] VertexBytecode` | `YamaEngine/Materials/MaterialSystemReal.cs` | 672 |
| `VertexColorMask` | `MaterialLayer` | `VertexColorMask? VertexColorMask` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 174 |
| `VertexShaderSource` | `ShaderCompileResult` | `string? VertexShaderSource` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 72 |
| `VertexShaderSource` | `ShaderGraphCompileResult` | `string? VertexShaderSource` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1310 |
| `VertexSource` | `ShaderCacheEntry` | `string VertexSource` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 179 |
| `Visible` | `ShaderGraphProperty` | `bool Visible` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 596 |
| `Weight` | `MaterialLayer` | `float Weight` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 183 |
| `Weight` | `TerrainMaterialLayer` | `float Weight` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 672 |
| `WeightBlend` | `MaterialLayerBlend` | `static Vector4 WeightBlend(Vector4 a, Vector4 b, float weight)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 255 |
| `WeightBlend` | `MaterialLayerBlend` | `static float WeightBlend(float a, float b, float weight)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 262 |
| `WeightChannel` | `TerrainMaterialLayer` | `VertexColorChannel WeightChannel` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 667 |
| `WeightMapPath` | `TerrainMaterialLayer` | `string WeightMapPath` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 665 |
| `WeightTransitionSpeed` | `MaterialLayer` | `float WeightTransitionSpeed` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 187 |
| `Width` | `MaterialPreviewRenderer` | `int Width` | `YamaEngine/Materials/MaterialEditor.cs` | 1149 |
| `WorldMaskAxis` | `MaterialLayer` | `Vector3 WorldMaskAxis = Vector3.UnitY` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 176 |
| `WorldMaskMax` | `MaterialLayer` | `float WorldMaskMax = 1f` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 178 |
| `WorldMaskMin` | `MaterialLayer` | `float WorldMaskMin` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 177 |
| `Write` | `MaterialEditorGraph` | `void Write(string path)` | `YamaEngine/Materials/MaterialEditor.cs` | 1067 |
| `Write` | `MaterialGraph` | `void Write(string path)` | `YamaEngine/Materials/MaterialGraph.cs` | 967 |
| `Write` | `MetadataJsonConverter` | `override void Write(Utf8JsonWriter writer, Dictionary<string, object> value, JsonSerializerOptions options)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1483 |
| `Write` | `PbrMaterialConstants` | `void Write(string path)` | `YamaEngine/Materials/PbrMaterial.cs` | 180 |
| `Write` | `ShaderGraph` | `void Write(string path)` | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1239 |
| `new` | `MaterialCompiler` | `Dictionary<ulong, MaterialCompileResult> Cache = new()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 685 |
| `new` | `MaterialInstanceReal` | `MaterialParameterCollection MergedParameters = new()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 447 |
| `new` | `MaterialParameterCollection` | `List<ScalarParamEntry> Scalars = new()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 137 |
| `new` | `MaterialParameterCollection` | `List<VectorParamEntry> Vectors = new()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 138 |
| `new` | `MaterialParameterCollection` | `List<TextureParamEntry> Textures = new()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 139 |
| `new` | `MaterialParameterCollection` | `List<MatrixParamEntry> Matrices = new()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 140 |
| `new` | `MaterialParameterCollection` | `Dictionary<string, float[]> ScalarArrays = new()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 143 |
| `new` | `MaterialParameterCollection` | `Dictionary<string, Vector4[]> VectorArrays = new()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 145 |
| `new` | `MaterialProxy` | `MaterialParameterCollection RenderThreadParameters = new()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 560 |
| `new` | `MaterialReal` | `MaterialParameterCollection Parameters = new()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 334 |
| `new` | `MaterialReal` | `HashSet<string> Keywords = new()` | `YamaEngine/Materials/MaterialSystemReal.cs` | 358 |
| `operator` | `ShaderVariantKey` | `static bool operator ==(ShaderVariantKey a, ShaderVariantKey b)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 108 |
| `operator` | `ShaderVariantKey` | `static bool operator !=(ShaderVariantKey a, ShaderVariantKey b)` | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 109 |
| `不透明度` | `LayerShaderConstants` | `Vector4 Color;            // 16B: 颜色 + 不透明度` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 715 |
| `对齐填充` | `LayerShaderConstants` | `float Padding;            // 4B: 对齐填充` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 721 |
| `是否启用` | `LayerShaderConstants` | `int Enabled;              // 4B: 是否启用` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 719 |
| `法线缩放` | `LayerShaderConstants` | `Vector4 MaskParams;       // 16B: 权重 + 粗糙度 + 金属度 + 法线缩放` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 717 |
| `活动层数` | `LayeringGlobalConstants` | `int LayerCount;            // 4B: 活动层数` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 731 |
| `混合模式` | `LayerShaderConstants` | `int BlendMode;            // 4B: 混合模式 (LayerBlendMode 转 int)` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 718 |
| `边界` | `LayeringGlobalConstants` | `Vector3 Padding;           // 12B: 对齐到 16B 边界` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 735 |
| `锐度` | `LayeringGlobalConstants` | `Vector4 WorldMaskParams;   // 16B: 世界遮罩轴 + 锐度` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 730 |
| `高度` | `LayerShaderConstants` | `Vector4 EmissiveHeight;   // 16B: 自发光RGB + 高度` | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 716 |
