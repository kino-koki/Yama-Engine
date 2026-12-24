# API 参考 · Materials

> 源码目录 `Materials` 下 8 个 C# 文件、98 个类型声明、697 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 8 |
| 类型声明 | 98 |
| 公开/受保护成员 | 697 |
| 带 XML/行注释的类型 | 90 |
| 源码行数（含注释与空行） | 8773 |
| 涉及命名空间 | 2 |

---

## 本组命名空间

- `YamaEngine.Materials` — 93 个类型
- `Vortice.D3DCompiler` — 5 个类型

## 类型与成员

### 源文件 `YamaEngine/Materials/MaterialEditor.cs`

该文件 1552 行；下列 16 个类型声明。
文件级 using（11）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text`, `System.Text.Json`, `YamaEngine.Assets`, `YamaEngine.RHI`, `YamaEngine.Rendering`, `YamaEngine.Scripting`

#### `YamaEngine.Materials.MaterialBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质混合模式。决定像素如何与帧缓冲混合，影响 PSO 的 BlendState 设置。 / /summary>

#### `YamaEngine.Materials.MaterialShadingModel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 着色模型。决定像素着色阶段使用的 BRDF/BSDF 计算路径。 / /summary>

#### `YamaEngine.Materials.MaterialProperty`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质属性输出通道。对应主输出节点上的各个输入引脚。 / /summary>

#### `YamaEngine.Materials.NodeCategory`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>节点分类，用于编辑器调色板分组显示。</summary>

#### `YamaEngine.Materials.EditorNodeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 编辑器节点类型。比旧版 MaterialNodeType 更丰富，覆盖编辑器所需全部节点。 / /summary>

#### `YamaEngine.Materials.MaterialPin`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:184`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质引脚(Pin)。每个节点拥有若干输入/输出引脚，引脚之间通过 <see cref="MaterialConnection"/> / 连接。引脚携带数据类型，连接时会执行类型兼容性检查与自动提升(标量->向量)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 187 | summary>引脚唯一标识。</summary> |
| `string OwnerNodeId` | 190 | summary>所属节点 Id。</summary> |
| `string Name` | 193 | summary>引脚显示名称(如 "A"、"BaseColor"、"UV")。</summary> |
| `PinDirection Direction` | 196 | summary>引脚方向。</summary> |
| `PinDataType DataType` | 199 | summary>引脚数据类型。</summary> |
| `Vector4 DefaultValue` | 202 | summary>默认值(未连接时使用)。以 float4 存储，使用时按类型截取。</summary> |
| `Vector2 EditorOffset` | 205 | summary>编辑器中的相对位置偏移(用于绘制连线锚点)。</summary> |
| `bool AllowMultiple` | 208 | summary>是否允许多个输入连入(仅对输入引脚有意义)。默认 false：单一连接。</summary> |
| `string HlslType` | 211 | summary>返回该引脚在 HLSL 中对应的类型字符串。</summary> |
| `string DefaultLiteral()` | 223 | summary>将默认值转换为对应类型的字符串字面量(用于 HLSL 代码生成)。</summary> |

#### `YamaEngine.Materials.MaterialEditorNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:240`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质编辑器节点。封装节点元数据、引脚列表与节点参数。 / 与旧版 <see cref="MaterialNode"/> 不同，本节点使用强类型引脚系统。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 243 | summary>节点唯一标识。</summary> |
| `EditorNodeType NodeType` | 246 | summary>节点类型。</summary> |
| `string Name` | 249 | summary>节点显示名称。</summary> |
| `NodeCategory Category` | 252 | summary>节点分类。</summary> |
| `Vector2 Position` | 255 | summary>编辑器画布坐标。</summary> |
| `string Comment` | 258 | summary>节点注释/备注。</summary> |
| `bool Enabled` | 261 | summary>是否启用(禁用的节点在编译时跳过)。</summary> |
| `List<MaterialPin> InputPins` | 264 | summary>输入引脚列表。</summary> |
| `List<MaterialPin> OutputPins` | 267 | summary>输出引脚列表。</summary> |
| `Dictionary<string, string> Parameters` | 270 | summary>节点参数字典(如纹理路径、UV 通道、遮罩掩码、常量值等)。</summary> |
| `MaterialPin? GetInput(string name)` | 273 | summary>便捷访问：获取指定名称的输入引脚。</summary> |
| `MaterialPin? GetOutput(string name)` | 277 | summary>便捷访问：获取指定名称的输出引脚。</summary> |
| `MaterialPin AddInput(string name, PinDataType type, Vector4? defaultValue = null)` | 281 | summary>添加一个输入引脚并返回该引脚。</summary> |
| `MaterialPin AddOutput(string name, PinDataType type)` | 296 | summary>添加一个输出引脚并返回该引脚。</summary> |

#### `YamaEngine.Materials.MaterialConnection`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:314`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 引脚间连接。一条连接从某个输出引脚指向某个输入引脚。 / 连接具有方向性：From = 输出端，To = 输入端。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 317 | summary>连接唯一标识。</summary> |
| `string FromNodeId` | 320 | summary>源节点 Id(数据产生方)。</summary> |
| `string FromPinId` | 323 | summary>源引脚 Id(输出引脚)。</summary> |
| `string ToNodeId` | 326 | summary>目标节点 Id(数据消费方)。</summary> |
| `string ToPinId` | 329 | summary>目标引脚 Id(输入引脚)。</summary> |

#### `YamaEngine.Materials.MaterialFunction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:341`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质函数(Material Function)。一段可复用的节点子图，拥有输入/输出引脚签名， / 可在任意材质中被 <see cref="EditorNodeType.FunctionCall"/> 节点调用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Guid` | 344 | summary>函数唯一标识。</summary> |
| `string Name` | 347 | summary>函数名称(作为 HLSL 函数名，需合法标识符)。</summary> |
| `string Description` | 350 | summary>函数描述。</summary> |
| `List<FunctionParameter> InputParameters` | 353 | summary>函数输入参数签名(名称 + 类型)。</summary> |
| `List<FunctionParameter> OutputParameters` | 356 | summary>函数输出参数签名(名称 + 类型)。</summary> |
| `List<MaterialEditorNode> Nodes` | 359 | summary>函数内部节点。</summary> |
| `List<MaterialConnection> Connections` | 362 | summary>函数内部连接。</summary> |
| `List<string> Validate()` | 365 | summary>验证函数签名完整性。</summary> |

#### `YamaEngine.Materials.FunctionParameter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:383`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>材质函数/参数的参数签名描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 385 |  |
| `PinDataType DataType` | 386 |  |
| `Vector4 DefaultValue` | 387 |  |

#### `YamaEngine.Materials.MaterialParameter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:393`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质参数。命名的可动画/可覆盖值，运行时可通过常量缓冲更新。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 396 | summary>参数名(在材质内唯一，用作 HLSL uniform 名)。</summary> |
| `PinDataType DataType` | 399 | summary>参数类型。</summary> |
| `Vector4 DefaultValue` | 402 | summary>默认值。</summary> |
| `string Group` | 405 | summary>参数分组(编辑器中折叠分组显示)。</summary> |
| `int SortOrder` | 408 | summary>排序索引。</summary> |
| `bool InstanceEditable` | 411 | summary>是否在材质实例中可覆盖。</summary> |
| `bool Animatable` | 414 | summary>是否参与材质实例动画系统。</summary> |
| `string? DisplayName` | 417 | summary>显示名称(图表参数收集时设置)。</summary> |
| `MaterialParameterType ParameterType` | 420 | summary>参数类型(标量/向量/纹理等)。</summary> |
| `float FloatValue` | 423 | summary>标量默认值。</summary> |
| `Vector4 VectorValue` | 426 | summary>向量默认值。</summary> |
| `string? TexturePath` | 429 | summary>纹理路径(纹理参数)。</summary> |
| `string? HlslType` | 432 | summary>HLSL 类型名(float/float3/float4/sampler2D 等)，用于常量缓冲声明。</summary> |
| `Vector2 Range` | 435 | summary>取值范围(可选)。</summary> |
| `string ToHlslDeclaration()` | 438 | summary>生成 HLSL uniform 声明语句。</summary> |

#### `YamaEngine.Materials.MaterialInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:456`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质实例：基于父材质图的参数覆盖。 / 记录实例名称与其父材质路径，供运行时动态覆盖参数，无需重编译。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 459 | summary>实例名称。</summary> |
| `string ParentMaterialPath` | 462 | summary>父材质路径(资源路径或图名)。</summary> |
| `Dictionary<string, Vector4> Overrides` | 465 | summary>参数覆盖表(参数名 -> 覆盖值)。</summary> |
| `void SetOverride(string parameterName, Vector4 value)` | 468 | summary>设置参数覆盖值。</summary> |
| `Vector4? GetOverride(string parameterName)` | 474 | summary>获取参数覆盖值(未覆盖则返回 null)。</summary> |

#### `YamaEngine.Materials.MaterialEditorGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:501`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质编辑器图。包含节点、连接、混合模式、着色模型、参数列表与引用的参数集合。 / 这是编辑器与编译器共同操作的核心数据结构。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 504 | summary>图版本号(序列化兼容性)。</summary> |
| `string Guid` | 507 | summary>图唯一标识。</summary> |
| `string Name` | 510 | summary>材质名称。</summary> |
| `MaterialBlendMode BlendMode` | 513 | summary>混合模式。</summary> |
| `MaterialShadingModel ShadingModel` | 516 | summary>着色模型。</summary> |
| `bool DoubleSided` | 519 | summary>是否双面渲染。</summary> |
| `float OpacityMaskClipValue` | 522 | summary>Masked 模式下的 Alpha 裁剪阈值。</summary> |
| `bool UsesWorldPositionOffset` | 525 | summary>是否在像素阶段使用置换/世界位置偏移。</summary> |
| `List<MaterialEditorNode> Nodes` | 528 | summary>节点列表。</summary> |
| `List<MaterialConnection> Connections` | 531 | summary>连接列表。</summary> |
| `List<MaterialParameter> Parameters` | 534 | summary>材质参数列表(从参数节点自动收集)。</summary> |
| `List<string> ParameterCollectionRefs` | 537 | summary>引用的材质参数集合路径列表。</summary> |
| `List<MaterialKeyword> Keywords` | 540 | summary>静态关键字定义(用于着色器变体)。</summary> |
| `MaterialGraph ToMaterialGraph()` | 546 | summary> |
| `HashSet<string> SelectedNodeIds` | 634 | summary>编辑器中选中的节点 Id 集合。</summary> |
| `MaterialEditorNode AddNode(MaterialEditorNode node)` | 646 | summary>添加节点到图中。</summary> |
| `MaterialEditorNode CreateNode(EditorNodeType type, string name, Vector2 position)` | 655 | summary>按类型创建并添加节点。</summary> |
| `bool RemoveNode(string nodeId)` | 669 | summary>删除节点及其相关连接。</summary> |
| `MaterialConnection? Connect(string fromNodeId, string fromPinId,` | 681 | summary>在两个引脚之间建立连接，返回连接对象；若类型不兼容则返回 null。</summary> |
| `bool Disconnect(string connectionId)` | 712 | summary>断开指定连接。</summary> |
| `MaterialConnection? GetIncomingConnection(string nodeId, string pinId)` | 718 | summary>获取连入指定输入引脚的连接(取最后一条)。</summary> |
| `List<MaterialConnection> GetOutgoingConnections(string nodeId, string pinId)` | 724 | summary>获取从指定输出引脚连出的所有连接。</summary> |
| `static bool IsTypeCompatible(PinDataType output, PinDataType input)` | 736 | summary> |
| `static int DimensionOf(PinDataType t)` | 754 | summary>返回数据类型的分量维度(Texture/Bool 视为 0)。</summary> |
| `MaterialEditorNode? GetMasterNode()` | 954 | summary>获取图中的主输出节点；不存在则返回 null。</summary> |
| `List<string> Validate()` | 960 | summary>校验图的完整性，返回错误信息列表(空列表表示通过)。</summary> |
| `bool HasCycle()` | 999 | summary>检测图中是否存在环路(DFS)。</summary> |
| `void CollectParameters()` | 1026 | summary>从图中收集所有参数节点并更新 <see cref="Parameters"/> 列表。</summary> |
| `void Write(string path)` | 1067 | summary>序列化为 .shmat JSON 文件。</summary> |
| `static MaterialEditorGraph Read(string path)` | 1100 | summary>从 .shmat 文件反序列化。</summary> |

#### `YamaEngine.Materials.MaterialKeyword`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:1120`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>材质静态关键字(用于着色器变体)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1123 | summary>关键字名称(用于 #define / #if)。</summary> |
| `bool DefaultValue` | 1126 | summary>默认值。</summary> |
| `string Description` | 1129 | summary>描述。</summary> |

#### `YamaEngine.Materials.MaterialPreviewRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:1140`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质预览渲染器。使用一个预览球网格，将编译后的材质着色器绑定到 PSO， / 在离屏渲染目标上绘制预览图像，供编辑器缩略图使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 1149 | summary>预览渲染分辨率宽。</summary> |
| `int Height` | 1152 | summary>预览渲染分辨率高。</summary> |
| `MaterialPreviewRenderer(RHIDevice device, int width = 256, int height = 256)` | 1160 | summary> |
| `void Render(RHICommandList cmdList, RHIPipelineState pso,` | 1189 | summary> |
| `RHIDescriptorHandle GetRenderTargetSRV()` | 1215 | summary>获取渲染目标的 SRV 句柄(用于读取预览结果)。</summary> |
| `RHITexture GetRenderTarget()` | 1221 | summary>获取渲染目标纹理(供截图/回读)。</summary> |
| `void Dispose()` | 1224 | summary>释放资源。</summary> |

#### `YamaEngine.Materials.MaterialEditorSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialEditor.cs:1238`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质编辑器主系统。作为编辑器与运行时的统一入口，管理当前编辑的材质图、 / 材质函数库、参数集合、材质实例，并负责驱动着色器编译与 PSO 创建。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MaterialEditorGraph? CurrentGraph` | 1247 | summary>当前正在编辑的材质图。</summary> |
| `IReadOnlyDictionary<string, MaterialFunction> FunctionLibrary` | 1250 | summary>材质函数库(函数名 -> 函数对象)。</summary> |
| `IReadOnlyDictionary<string, MaterialParameterCollection> ParameterCollections` | 1253 | summary>材质参数集合(集合名 -> 集合对象)。</summary> |
| `IReadOnlyDictionary<string, MaterialInstance> Instances` | 1256 | summary>材质实例表(实例名 -> 实例对象)。</summary> |
| `MaterialPreviewRenderer PreviewRenderer` | 1259 | summary>预览渲染器。</summary> |
| `MaterialEditorSystem(RHIDevice device, int previewSize = 256)` | 1266 | summary> |
| `MaterialEditorGraph CreateNewMaterial(string name, MaterialBlendMode blend = MaterialBlendMode.Opaque,` | 1275 | summary>创建并打开一个新的材质图进行编辑。</summary> |
| `MaterialEditorGraph OpenMaterial(string path)` | 1291 | summary>打开已有材质图文件。</summary> |
| `void SaveCurrent(string path)` | 1298 | summary>保存当前材质图。</summary> |
| `MaterialEditorGraph CreateDefaultPbr(string name)` | 1308 | summary>创建一个默认 PBR 材质图(常量色 + 金属度/粗糙度)。</summary> |
| `void RegisterFunction(MaterialFunction function)` | 1328 | summary>注册材质函数到函数库。</summary> |
| `bool UnregisterFunction(string name)` | 1337 | summary>从函数库中移除材质函数。</summary> |
| `MaterialFunction? GetFunction(string name)` | 1340 | summary>获取材质函数。</summary> |
| `void RegisterParameterCollection(MaterialParameterCollection collection)` | 1346 | summary>注册材质参数集合。</summary> |
| `MaterialParameterCollection? GetParameterCollection(string name)` | 1352 | summary>获取参数集合。</summary> |
| `void UpdateParameter(string collectionName, string paramName, Vector4 value)` | 1356 | summary>更新参数集合中某参数的运行时值(供游戏逻辑调用)。</summary> |
| `MaterialInstance CreateInstance(string instanceName, string parentMaterialPath)` | 1365 | summary>基于当前材质图创建材质实例。</summary> |
| `MaterialInstance? GetInstance(string name)` | 1377 | summary>获取材质实例。</summary> |
| `RHIPipelineState? CompileCurrentMaterial(ShaderGraphCompiler compiler,` | 1391 | summary> |
| `void RenderPreview(RHICommandList cmdList, RHIPipelineState pso,` | 1538 | summary> |
| `void Dispose()` | 1547 | summary>释放编辑器系统持有的资源。</summary> |

### 源文件 `YamaEngine/Materials/MaterialGraph.cs`

该文件 1277 行；下列 12 个类型声明。
文件级 using（10）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text`, `System.Text.Json`, `System.Text.Json.Serialization`, `YamaEngine.Assets`, `YamaEngine.Scripting`

#### `YamaEngine.Materials.PinDataType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/MaterialGraph.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>引脚数据类型，决定节点间连接的类型兼容性。</summary>

#### `YamaEngine.Materials.Pin`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialGraph.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 引脚：定义节点的一个输入或输出端口。 / 每个引脚具有唯一名称、数据类型和方向，以及可选默认值。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 60 | summary>引脚唯一标识。</summary> |
| `string Name` | 63 | summary>引脚显示名称(如 "BaseColor", "UV", "Result")。</summary> |
| `PinDirection Direction` | 66 | summary>引脚方向(输入/输出)。</summary> |
| `PinDataType DataType` | 69 | summary>引脚数据类型。</summary> |
| `Vector4 DefaultValue` | 72 | summary>默认值(未连接时的回退值)。</summary> |
| `string DefaultLiteral` | 75 | summary>默认的 HLSL 字面量表达式。</summary> |

#### `YamaEngine.Materials.MaterialNodeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/MaterialGraph.cs:99`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质节点类型。覆盖常量、数学、纹理、PBR 主节点等。 / /summary>

#### `YamaEngine.Materials.MaterialNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialGraph.cs:164`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质节点：材质图的基本运算单元。 / 每个节点具有类型、输入/输出引脚集和参数字典。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 169 | summary>节点唯一标识 (GUID 格式)。</summary> |
| `string Name` | 172 | summary>节点显示名称。</summary> |
| `MaterialNodeType Type` | 175 | summary>节点类型。</summary> |
| `Vector2 Position` | 178 | summary>节点在编辑器中的位置 (用于布局还原)。</summary> |
| `bool Enabled` | 181 | summary>节点是否启用 (禁用的节点在求值和编译时被跳过)。</summary> |
| `float FloatValue` | 184 | summary>标量常量值 (Constant 节点使用)。</summary> |
| `Vector4 VectorValue` | 187 | summary>向量常量值 (ConstantColor 节点使用)。</summary> |
| `bool BoolValue` | 190 | summary>布尔常量值 (ConstantBool 节点使用)。</summary> |
| `string TexturePath` | 193 | summary>纹理资源路径 (TextureSample / NormalMap 节点使用)。</summary> |
| `string CubeMapPath` | 196 | summary>立方体贴图资源路径。</summary> |
| `int UVChannel` | 199 | summary>UV 通道索引 (TexCoord 节点使用，0~7)。</summary> |
| `Dictionary<string, string> Properties` | 202 | summary>自定义属性字典 (用于扩展参数或关键字绑定)。</summary> |
| `List<Pin> InputPins` | 205 | summary>输入引脚列表。</summary> |
| `List<Pin> OutputPins` | 208 | summary>输出引脚列表。</summary> |
| `MaterialNode InitializePins()` | 214 | summary> |
| `Pin? GetInput(string name)` | 459 | summary>按名称获取输入引脚 (大小写不敏感)。</summary> |
| `Pin? GetOutput(string name)` | 465 | summary>按名称获取输出引脚 (大小写不敏感)。</summary> |

#### `YamaEngine.Materials.MaterialEdge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialGraph.cs:479`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 节点连接(边)：从源节点的输出引脚到目标节点的输入引脚。 / 一个输入引脚最多接受一条连接(最后连接的生效)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 482 | summary>边唯一标识。</summary> |
| `string FromNodeId` | 485 | summary>源节点 ID。</summary> |
| `string FromPinId` | 488 | summary>源引脚 ID。</summary> |
| `string ToNodeId` | 491 | summary>目标节点 ID。</summary> |
| `string ToPinId` | 494 | summary>目标引脚 ID。</summary> |

#### `YamaEngine.Materials.MaterialParameterType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/MaterialGraph.cs:504`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质参数类型。 / /summary>

#### `YamaEngine.Materials.MaterialParameterOverride`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialGraph.cs:529`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>材质参数覆盖值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ParameterName` | 531 |  |
| `MaterialParameterType OverrideType` | 532 |  |
| `float FloatValue` | 533 |  |
| `Vector4 VectorValue` | 534 |  |
| `string TexturePath` | 535 |  |

#### `YamaEngine.Materials.MaterialGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialGraph.cs:547`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质图：完整的材质编辑器后端数据模型。 / 包含节点集、边集、材质参数和编译选项。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 550 | summary>序列化版本。</summary> |
| `string Guid` | 553 | summary>材质图唯一标识。</summary> |
| `string Name` | 556 | summary>材质图名称。</summary> |
| `List<MaterialNode> Nodes` | 559 | summary>节点列表。</summary> |
| `List<MaterialEdge> Edges` | 562 | summary>连接(边)列表。</summary> |
| `List<MaterialParameter> Parameters` | 565 | summary>材质参数列表 (编译后写入 cbuffer)。</summary> |
| `List<ShaderKeyword> Keywords` | 568 | summary>静态关键字列表 (用于 shader variant 生成)。</summary> |
| `MaterialBlendMode BlendMode` | 571 | summary>混合模式。</summary> |
| `MaterialShadingModel ShadingModel` | 574 | summary>着色模型。</summary> |
| `bool DoubleSided` | 577 | summary>双面渲染。</summary> |
| `float OpacityMaskClipValue` | 580 | summary>Alpha 裁剪阈值 (Masked 模式)。</summary> |
| `List<string> Includes` | 583 | summary>自定义 include 文件列表。</summary> |
| `List<string> CustomDefines` | 586 | summary>自定义 defines 列表。</summary> |
| `static MaterialGraph Create(string name)` | 598 | summary>创建空白材质图。</summary> |
| `static MaterialGraph CreateDefaultPbr(string name)` | 607 | summary>创建默认 PBR 材质图。</summary> |
| `MaterialNode AddNode(MaterialNodeType type, string name)` | 644 | summary>添加节点并初始化引脚。</summary> |
| `bool RemoveNode(string nodeId)` | 658 | summary>移除节点及其所有连接。</summary> |
| `MaterialEdge Connect(string fromNodeId, string fromPinId, string toNodeId, string toPinId)` | 668 | summary>添加连接。</summary> |
| `MaterialEdge ConnectByPinName(string fromNodeId, string fromSocket, string toNodeId, string toSocket)` | 686 | summary>通过引脚名称添加连接(便捷方法)。</summary> |
| `bool RemoveEdge(string edgeId)` | 702 | summary>移除连接。</summary> |
| `MaterialEdge? GetIncomingConnection(string nodeId, string inputPinId)` | 708 | summary>获取连接到指定输入引脚的边。</summary> |
| `List<MaterialEdge> GetOutgoingConnections(string nodeId, string outputPinId)` | 714 | summary>获取从指定输出引脚出发的所有边。</summary> |
| `MaterialNode? GetMasterNode()` | 720 | summary>获取 PBR 主节点。</summary> |
| `void CollectParameters()` | 726 | summary>收集图中所有参数节点的参数。</summary> |
| `MaterialPreviewResult EvaluatePreview()` | 759 | summary>求值预览：从 PBR 主节点的 Metallic / Roughness 输入回溯常量值。</summary> |
| `List<string> Validate()` | 798 | summary>校验材质图完整性，返回错误列表。</summary> |
| `static int DimensionOf(PinDataType type)` | 881 | summary>获取数据类型的维度数。</summary> |
| `List<MaterialNode> TopologicalSort()` | 902 | summary> |
| `void Write(string path)` | 967 | summary>序列化到文件。</summary> |
| `static MaterialGraph Read(string path)` | 999 | summary>从文件反序列化。</summary> |

#### `YamaEngine.Materials.ShaderKeyword`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialGraph.cs:1034`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 着色器静态关键字。控制 shader variant 的编译时分支。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1037 | summary>关键字名称 (用于 #define KW_XXX)。</summary> |
| `string DisplayName` | 1040 | summary>关键字显示名称。</summary> |
| `bool DefaultValue` | 1043 | summary>默认是否启用。</summary> |

#### `YamaEngine.Materials.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Materials/MaterialGraph.cs:1064`
- 继承/泛型尾缀：`MaterialValue(float Float, Vector4 Vector, string TexturePath)`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质值：表示节点求值的运行时结果。 / 支持标量、向量和纹理路径三种语义。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MaterialValue(float value) : this(value, new Vector4(value, value, value, value), string.Empty)` | 1066 |  |
| `MaterialValue(Vector4 value) : this(value.X, value, string.Empty)` | 1067 |  |
| `MaterialValue(string texturePath) : this(0f, Vector4.Zero, texturePath)` | 1068 |  |
| `MaterialValue Add(MaterialValue other)` | 1070 |  |
| `MaterialValue Subtract(MaterialValue other)` | 1075 |  |
| `MaterialValue Multiply(MaterialValue other)` | 1080 |  |
| `static MaterialValue Lerp(MaterialValue a, MaterialValue b, float t)` | 1085 |  |

#### `YamaEngine.Materials.ShaderPreview`

- 类别：`public static class`
- 声明位置：`YamaEngine/Materials/MaterialGraph.cs:1102`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质图预览求值器：在 CPU 端模拟节点图求值，生成 PbrMaterial 快照。 / 用于编辑器实时预览，不依赖 GPU 编译。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PbrMaterial Evaluate(MaterialGraph graph)` | 1107 | summary> |

#### `YamaEngine.Materials.MaterialPreviewResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialGraph.cs:1271`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>材质图预览求值结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Metallic` | 1273 |  |
| `float Roughness` | 1274 |  |
| `Vector4 BaseColor = new Vector4(0.8f, 0.8f, 0.8f, 1f)` | 1275 |  |

### 源文件 `YamaEngine/Materials/MaterialLayeringSystem.cs`

该文件 996 行；下列 14 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.ECS`, `YamaEngine.RHI`

#### `YamaEngine.Materials.LayerBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/MaterialLayeringSystem.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 层混合模式。决定该层如何与下层合并, 对应 HLSL 中的 blend 运算。 / /summary>

#### `YamaEngine.Materials.VertexColorChannel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/MaterialLayeringSystem.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>顶点色通道, 用于 <see cref="VertexColorMask"/> 选择遮罩来源。</summary>

#### `YamaEngine.Materials.MaskDriveMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/MaterialLayeringSystem.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>遮罩驱动方式: 决定层的可见区域由什么数据控制。</summary>

#### `YamaEngine.Materials.MaterialLayerProperties`

- 类别：`public struct`
- 声明位置：`YamaEngine/Materials/MaterialLayeringSystem.cs:78`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Materials`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 Color` | 81 | summary>基础颜色 (线性, 0~1)。</summary> |
| `float Roughness` | 83 | summary>粗糙度 (0=镜面, 1=漫反射)。</summary> |
| `float Metallic` | 85 | summary>金属度 (0=非金属, 1=金属)。</summary> |
| `float NormalScale` | 87 | summary>法线缩放 (法线纹理强度的倍数)。</summary> |
| `Vector3 Emissive` | 89 | summary>自发光颜色 (线性)。</summary> |
| `float EmissiveIntensity` | 91 | summary>自发光强度。</summary> |
| `float Height` | 93 | summary>高度 (用于高度混合与视差)。</summary> |
| `float Opacity` | 95 | summary>不透明度 (整体透明度)。</summary> |
| `static MaterialLayerProperties Default` | 98 | summary>创建默认属性 (中性灰, 非金属, 半粗糙)。</summary> |

#### `YamaEngine.Materials.VertexColorMask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialLayeringSystem.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 顶点色遮罩。利用网格顶点色的某个通道 (R/G/B/A) 控制层的可见性, / 常用于地形涂抹、破损区域过渡等无需额外纹理的混合场景。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VertexColorChannel Channel = VertexColorChannel.Red` | 122 | summary>使用的顶点色通道。</summary> |
| `float RemapMin` | 124 | summary>遮罩重映射范围下限 (低于此值视为完全不可见)。</summary> |
| `float RemapMax = 1f` | 126 | summary>遮罩重映射范围上限 (高于此值视为完全可见)。</summary> |
| `bool Invert` | 128 | summary>是否反转遮罩 (1-原值)。</summary> |
| `float Contrast = 1f` | 130 | summary>对比度增强系数 (1=线性, >1 提升锐度)。</summary> |
| `float Evaluate(float rawChannelValue)` | 133 | summary>将原始顶点色通道值 [0,1] 映射为最终遮罩权重 [0,1]。</summary> |

#### `YamaEngine.Materials.MaterialLayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialLayeringSystem.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质层。分层材质的一个独立层, 包含基础材质引用、遮罩、混合模式、 / 权重与可覆盖属性。支持运行时权重过渡动画 (从当前权重平滑过渡到目标权重)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 158 | summary>层唯一标识。</summary> |
| `string Name` | 160 | summary>层显示名 (便于调试与编辑器展示)。</summary> |
| `bool Enabled` | 162 | summary>是否启用 (禁用的层不参与混合)。</summary> |
| `PbrMaterial? BaseMaterial` | 165 | summary>基础材质引用 (可指向 PbrMaterial 或 MaterialGraph)。</summary> |
| `MaterialGraph? BaseGraph` | 167 | summary>关联的材质图 (可选, 用于程序化材质)。</summary> |
| `string MaskTexturePath` | 170 | summary>遮罩纹理路径 (控制该层可见区域)。空字符串表示无纹理遮罩。</summary> |
| `MaskDriveMode MaskMode` | 172 | summary>遮罩驱动方式。</summary> |
| `VertexColorMask? VertexColorMask` | 174 | summary>顶点色遮罩 (当 MaskMode == VertexColor 时使用)。</summary> |
| `Vector3 WorldMaskAxis = Vector3.UnitY` | 176 | summary>世界坐标遮罩的轴与范围 (当 MaskMode == WorldPosition 时使用)。</summary> |
| `float WorldMaskMin` | 177 |  |
| `float WorldMaskMax = 1f` | 178 |  |
| `LayerBlendMode BlendMode` | 181 | summary>该层与下层的混合模式。</summary> |
| `float Weight` | 183 | summary>当前混合权重 [0,1] (运行时会被过渡动画修改)。</summary> |
| `float TargetWeight` | 185 | summary>目标混合权重 (过渡动画的终点)。</summary> |
| `float WeightTransitionSpeed` | 187 | summary>权重过渡速度 (单位: 1/秒, 越大过渡越快)。</summary> |
| `bool IsTransitioning` | 189 | summary>是否正在过渡权重。</summary> |
| `MaterialLayerProperties Properties = MaterialLayerProperties.Default` | 192 | summary>该层覆盖的属性 (未覆盖项沿用基础材质)。</summary> |
| `int SortOrder` | 195 | summary>层排序键 (数值越小越靠下, 越先绘制)。</summary> |
| `void TransitionTo(float targetWeight)` | 198 | summary>启动权重过渡: 将权重平滑过渡到 <paramref name="targetWeight"/>。</summary> |
| `bool UpdateTransition(float dt)` | 205 | summary>每帧更新权重过渡动画。返回是否仍在过渡中。</summary> |
| `void CompleteTransition()` | 227 | summary>立即完成过渡 (跳到目标权重)。</summary> |

#### `YamaEngine.Materials.MaterialLayerBlend`

- 类别：`public static class`
- 声明位置：`YamaEngine/Materials/MaterialLayeringSystem.cs:244`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 层混合器。封装多种层间混合算法。CPU 端实现用于编辑器预览与离线烘焙, / GPU 端实现对应 HLSL 函数 (见 Shaders 目录下的材质分层 shader)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int MaxLayers = 8` | 247 | summary>最大支持层数 (受 GPU 常量缓冲与纹理槽位约束)。</summary> |
| `static Vector4 WeightBlend(Vector4 a, Vector4 b, float weight)` | 255 | summary> |
| `static float WeightBlend(float a, float b, float weight)` | 262 | summary>加权线性混合 (标量版本)。</summary> |
| `static float HeightBlend(float heightA, float heightB, float weight, float sharpness = 1f)` | 279 | summary> |
| `static Vector3 NormalBlend(Vector3 baseNormal, Vector3 detailNormal)` | 304 | summary> |
| `static MaterialLayerProperties DetailBlend(` | 323 | summary> |
| `static Vector4 ApplyBlendMode(LayerBlendMode mode, Vector4 dest, Vector4 src, float weight)` | 349 | summary> |

#### `YamaEngine.Materials.MaterialLayerStack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialLayeringSystem.cs:386`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质层栈。维护一个有序的 <see cref="MaterialLayer"/> 列表, / 提供按排序键自动排序、运行时添加/移除/插入/重排等管理能力。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 391 | summary>层数量。</summary> |
| `bool IsFull` | 393 | summary>是否已满 (达到 <see cref="MaterialLayerBlend.MaxLayers"/>)。</summary> |
| `IReadOnlyList<MaterialLayer> Layers` | 395 | summary>只读层列表 (按当前排序顺序)。</summary> |
| `bool Add(MaterialLayer layer)` | 398 | summary>添加一个层到栈顶。超过最大层数则返回 false。</summary> |
| `bool Insert(int index, MaterialLayer layer)` | 409 | summary>在指定索引处插入层。</summary> |
| `bool Remove(MaterialLayer layer)` | 419 | summary>移除指定层。</summary> |
| `bool RemoveById(string id)` | 426 | summary>按 Id 移除层。</summary> |
| `MaterialLayer? Find(string id)` | 435 | summary>按 Id 查找层。</summary> |
| `void Clear()` | 438 | summary>清空所有层。</summary> |
| `void Sort()` | 441 | summary>按 SortOrder 升序排序 (值小者先绘制, 作为下层)。</summary> |
| `void MoveUp(MaterialLayer layer)` | 447 | summary>将层上移一层 (减小 SortOrder)。</summary> |
| `void MoveDown(MaterialLayer layer)` | 457 | summary>将层下移一层 (增大 SortOrder)。</summary> |
| `List<MaterialLayer> GetActiveLayers()` | 467 | summary>获取所有已启用且权重 > 0 的层 (实际参与混合的层)。</summary> |

#### `YamaEngine.Materials.LayeredMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialLayeringSystem.cs:486`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 分层材质。将多个 <see cref="MaterialLayer"/> 组合为一个材质资产, / 运行时由 GPU 按遮罩与权重混合。支持运行时动态添加/移除/调整层,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Guid` | 489 | summary>材质唯一标识。</summary> |
| `string Name` | 491 | summary>材质名。</summary> |
| `MaterialLayerStack Stack` | 493 | summary>层栈。</summary> |
| `bool UseVertexColorMask` | 496 | summary>是否启用顶点色驱动遮罩 (全局开关)。</summary> |
| `bool UseWorldPositionMask` | 498 | summary>是否启用世界坐标驱动遮罩。</summary> |
| `float BlendSharpness` | 500 | summary>全局混合锐度 (高度混合时使用)。</summary> |
| `bool AddLayer(MaterialLayer layer)` | 503 | summary>添加层 (委托给层栈)。</summary> |
| `bool RemoveLayer(MaterialLayer layer)` | 506 | summary>移除层。</summary> |
| `void SetLayerVisible(string layerId, bool visible, bool transition = true)` | 512 | summary>运行时切换层可见性 (带过渡动画)。</summary> |
| `void SetLayerWeight(string layerId, float weight, bool transition = true)` | 527 | summary>运行时调整层权重 (带过渡动画)。</summary> |
| `void UpdateTransitions(float dt)` | 541 | summary>每帧更新所有层的权重过渡动画。</summary> |
| `float[] EvaluateLayerWeights(Vector3 worldPos, Vector4 vertexColor)` | 551 | summary>计算在给定世界位置 / 顶点色下的层遮罩权重 (CPU 端预览)。</summary> |
| `static LayeredMaterial FromGraph(MaterialGraph graph)` | 596 | summary>从 MaterialGraph 构建分层材质 (将图中的材质节点转为层)。</summary> |

#### `YamaEngine.Materials.TerrainMaterialLayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialLayeringSystem.cs:643`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 地形材质层。专用于地形系统, 额外携带高度范围与坡度范围约束, / 使该层仅在特定海拔与坡度的地形区域显现。与 YamaEngine.World.TerrainLayer 对齐。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 646 | summary>层唯一标识。</summary> |
| `string Name` | 648 | summary>层名 (如 "Grass" / "Rock" / "Snow")。</summary> |
| `PbrMaterial? BaseMaterial` | 651 | summary>基础材质引用。</summary> |
| `MaterialLayerProperties Properties = MaterialLayerProperties.Default` | 653 | summary>层属性。</summary> |
| `float MinHeight` | 656 | summary>生效高度范围下限 (世界 Y 坐标)。</summary> |
| `float MaxHeight` | 658 | summary>生效高度范围上限 (世界 Y 坐标)。</summary> |
| `float MinSlope` | 660 | summary>生效坡度下限 (度, 0=水平)。</summary> |
| `float MaxSlope` | 662 | summary>生效坡度上限 (度, 90=垂直)。</summary> |
| `string WeightMapPath` | 665 | summary>图层权重纹理 (地形涂抹图, RGBA 四通道可存 4 层权重)。</summary> |
| `VertexColorChannel WeightChannel` | 667 | summary>使用的权重纹理通道 (R/G/B/A)。</summary> |
| `LayerBlendMode BlendMode` | 670 | summary>混合模式。</summary> |
| `float Weight` | 672 | summary>整体权重。</summary> |
| `float HeightBlendOffset` | 674 | summary>高度混合偏移 (用于 Height-blend)。</summary> |
| `float EvaluateMask(float worldHeight, float slopeDegrees, float smoothRange = 2f)` | 683 | summary> |

#### `YamaEngine.Materials.LayerShaderConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Materials/MaterialLayeringSystem.cs:713`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Materials`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 Color;            // 16B: 颜色 + 不透明度` | 715 |  |
| `Vector4 EmissiveHeight;   // 16B: 自发光RGB + 高度` | 716 |  |
| `Vector4 MaskParams;       // 16B: 权重 + 粗糙度 + 金属度 + 法线缩放` | 717 |  |
| `int BlendMode;            // 4B: 混合模式 (LayerBlendMode 转 int)` | 718 |  |
| `int Enabled;              // 4B: 是否启用` | 719 |  |
| `float EmissiveIntensity;  // 4B` | 720 |  |
| `float Padding;            // 4B: 对齐填充` | 721 |  |

#### `YamaEngine.Materials.LayeringGlobalConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Materials/MaterialLayeringSystem.cs:728`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Materials`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 WorldMaskParams;   // 16B: 世界遮罩轴 + 锐度` | 730 |  |
| `int LayerCount;            // 4B: 活动层数` | 731 |  |
| `int UseVertexColorMask;    // 4B` | 732 |  |
| `int UseWorldPositionMask;  // 4B` | 733 |  |
| `float BlendSharpness;      // 4B` | 734 |  |
| `Vector3 Padding;           // 12B: 对齐到 16B 边界` | 735 |  |
| `float Reserved;            // 4B` | 736 |  |

#### `YamaEngine.Materials.MaterialLayerComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Materials/MaterialLayeringSystem.cs:748`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质分层 ECS 组件。挂在实体上, 关联一个 <see cref="LayeredMaterial"/> 实例, / 由 <see cref="MaterialLayerSystem"/> 每帧更新。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LayeredMaterial? Material` | 751 | summary>该实体的分层材质实例。</summary> |
| `bool Enabled` | 753 | summary>是否启用每帧更新 (过渡动画 / GPU 参数上传)。</summary> |
| `RHIBuffer? ConstantBuffer` | 755 | summary>关联的 RHI 常量缓冲 (由系统分配, 存放层参数)。</summary> |
| `bool Dirty` | 757 | summary>是否需要重建 GPU 资源 (层增删后置 true)。</summary> |
| `bool NeedsGPUUpload` | 759 | summary>是否需要上传常量缓冲到 GPU。</summary> |

#### `YamaEngine.Materials.MaterialLayerSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialLayeringSystem.cs:774`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质分层 ECS 系统。实现 <see cref="ISystem"/>, 注册到 / see cref="EntityComponentSystem.AddSystem"/> 后每帧执行:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 777 | summary>系统名。</summary> |
| `MaterialLayerSystem(RHIDevice? device = null)` | 786 | summary>创建系统。传入 RHI 设备以分配常量缓冲 (可为 null, 用于无 GPU 的编辑器预览)。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 792 | summary>每帧更新所有拥有 <see cref="MaterialLayerComponent"/> 的实体。</summary> |
| `void BindConstantBuffers(RHICommandList cmdList, in MaterialLayerComponent comp,` | 932 | summary>在命令录制阶段绑定常量缓冲到着色器 (供渲染器调用)。</summary> |
| `static void AddLayerToEntity(EntityComponentSystem ecs, int entityId, MaterialLayer layer)` | 951 | summary>运行时为实体的分层材质添加一个层, 并标记为脏。</summary> |
| `static void RemoveLayerFromEntity(EntityComponentSystem ecs, int entityId, MaterialLayer layer)` | 965 | summary>运行时从实体的分层材质移除一个层, 并标记为脏。</summary> |
| `static void SetEntityLayerWeight(EntityComponentSystem ecs, int entityId,` | 979 | summary>运行时调整实体某层的权重 (带过渡动画)。</summary> |
| `void ReleaseEntityResources(int entityId)` | 991 | summary>释放指定实体的 GPU 资源 (实体销毁时调用)。</summary> |

### 源文件 `YamaEngine/Materials/MaterialSystemReal.cs`

该文件 1095 行；下列 20 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Numerics`, `System.Text`, `System.Text.Json`, `Vortice.D3DCompiler`

#### `YamaEngine.Materials.MaterialBlendModeReal`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>材质混合模式。</summary>

#### `YamaEngine.Materials.MaterialRenderPassReal`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:41`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`

#### `YamaEngine.Materials.MaterialShadingModelReal`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>材质着色模型。</summary>

#### `YamaEngine.Materials.TextureHandleReal`

- 类别：`public struct`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>纹理句柄（引擎侧抽象，不依赖具体 RHI）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 65 |  |
| `string Name` | 66 |  |
| `TextureHandleReal(int id, string name)` | 67 |  |
| `bool IsValid` | 68 |  |
| `static TextureHandleReal Invalid` | 69 |  |

#### `YamaEngine.Materials.MaterialNameHash`

- 类别：`public static class`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / FNV-1a 字符串哈希。用于参数名快速查找，避免每帧字符串比较。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ulong Hash(string s)` | 85 | summary>计算字符串的 FNV-1a 64 位哈希。</summary> |
| `static ulong HashIgnoreCase(string s)` | 98 | summary>计算小写不变哈希（参数名大小写不敏感）。</summary> |

#### `YamaEngine.Materials.ScalarParamEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:118`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>标量参数条目。</summary>

#### `YamaEngine.Materials.VectorParamEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:120`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>向量参数条目。</summary>

#### `YamaEngine.Materials.TextureParamEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:122`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>纹理参数条目。</summary>

#### `YamaEngine.Materials.MatrixParamEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:124`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>矩阵参数条目。</summary>

#### `YamaEngine.Materials.MaterialParameterCollection`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:130`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质参数集合。使用 FNV-1a 哈希 + 字典实现 O(1) 查找， / 并维护脏标记以避免每帧重传未变化的常量缓冲区。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<ScalarParamEntry> Scalars = new()` | 137 |  |
| `List<VectorParamEntry> Vectors = new()` | 138 |  |
| `List<TextureParamEntry> Textures = new()` | 139 |  |
| `List<MatrixParamEntry> Matrices = new()` | 140 |  |
| `Dictionary<string, float[]> ScalarArrays = new()` | 143 | summary>标量数组参数（如粒子数据上传）。</summary> |
| `Dictionary<string, Vector4[]> VectorArrays = new()` | 145 | summary>向量数组参数。</summary> |
| `bool IsDirty = true` | 148 | summary>脏标记：本次更新是否有变化。</summary> |
| `string Name` | 151 | summary>参数集合名称(供编辑器/外部引用)。</summary> |
| `void SetScalarParameter(string name, float value)` | 154 | summary>设置标量参数（哈希查找 → 更新值 → 标记脏）。</summary> |
| `float GetScalarParameter(string name, float fallback = 0f)` | 171 | summary>获取标量参数。</summary> |
| `void SetVectorParameter(string name, Vector4 value)` | 178 | summary>设置向量参数。</summary> |
| `Vector4 GetVectorParameter(string name, Vector4 fallback = default)` | 195 | summary>获取向量参数。</summary> |
| `void SetValue(string name, Vector4 value)` | 202 | summary>按名称设置参数值(标量/向量兼容)。若参数不存在则作为向量参数添加。</summary> |
| `void SetTextureParameter(string name, TextureHandleReal value)` | 215 | summary>设置纹理参数。</summary> |
| `TextureHandleReal GetTextureParameter(string name)` | 232 | summary>获取纹理参数。</summary> |
| `void SetMatrixParameter(string name, Matrix4x4 value)` | 239 | summary>设置矩阵参数。</summary> |
| `Matrix4x4 GetMatrixParameter(string name, Matrix4x4 fallback = default)` | 256 | summary>获取矩阵参数。</summary> |
| `void SetScalarArray(string name, float[] values)` | 263 | summary>设置标量数组参数。</summary> |
| `void SetVectorArray(string name, Vector4[] values)` | 270 | summary>设置向量数组参数。</summary> |
| `void ClearDirty()` | 277 | summary>确认已上传到 GPU，清除脏标记。</summary> |

#### `YamaEngine.Materials.MaterialSortKey`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:288`
- 继承/泛型尾缀：`: IComparable<MaterialSortKey>`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质排序键。将 ShaderID/BlendMode/RenderPass/Flags 打包为单一 ulong， / 使渲染器按排序键排序以最小化 PSO 切换。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly ulong Key` | 290 |  |
| `MaterialSortKey(ulong key)` | 292 |  |
| `MaterialSortKey(int shaderId, MaterialBlendModeReal blend, MaterialRenderPassReal pass, ushort flags)` | 295 | summary>构造排序键。</summary> |
| `int ShaderId` | 304 |  |
| `MaterialBlendModeReal BlendMode` | 305 |  |
| `MaterialRenderPassReal RenderPass` | 306 |  |
| `ushort Flags` | 307 |  |
| `int CompareTo(MaterialSortKey other)` | 309 |  |
| `override string ToString()` | 311 |  |

#### `YamaEngine.Materials.MaterialReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:322`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 真实材质。包含着色器引用、参数集合、渲染通道、混合模式、双面、深度测试/写入。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Material"` | 325 | summary>材质名称。</summary> |
| `int ShaderId = -1` | 328 | summary>着色器 ID（编译后分配）。</summary> |
| `string ShaderName = "DefaultLit"` | 331 | summary>着色器名称/路径。</summary> |
| `MaterialParameterCollection Parameters = new()` | 334 | summary>参数集合。</summary> |
| `MaterialBlendModeReal BlendMode = MaterialBlendModeReal.Opaque` | 337 | summary>混合模式。</summary> |
| `MaterialRenderPassReal RenderPasses = MaterialRenderPassReal.GeometryBuffer \| MaterialRenderPassReal.DepthOnly` | 340 | summary>渲染通道。</summary> |
| `MaterialShadingModelReal ShadingModel = MaterialShadingModelReal.Lit` | 343 | summary>着色模型。</summary> |
| `bool TwoSided` | 346 | summary>双面渲染。</summary> |
| `bool DepthTest = true` | 349 | summary>深度测试。</summary> |
| `bool DepthWrite = true` | 352 | summary>深度写入。</summary> |
| `float MaskClipValue = 0.5f` | 355 | summary>透明度裁剪阈值（Masked 模式）。</summary> |
| `HashSet<string> Keywords = new()` | 358 | summary>材质关键字（变体开关）。</summary> |
| `bool Compiled` | 361 | summary>是否已编译。</summary> |
| `MaterialSortKey SortKey` | 364 | summary>编译后的排序键。</summary> |
| `MaterialProxy? Proxy` | 367 | summary>关联的材质代理（渲染线程侧）。</summary> |
| `MaterialReal()` | 369 |  |
| `MaterialReal(string name)` | 370 |  |
| `MaterialSortKey ComputeSortKey()` | 373 | summary>计算排序键。</summary> |
| `void SetScalarParameter(string name, float value)` | 381 | summary>设置标量参数。</summary> |
| `void SetVectorParameter(string name, Vector4 value)` | 385 | summary>设置向量参数。</summary> |
| `void SetTextureParameter(string name, TextureHandleReal value)` | 389 | summary>设置纹理参数。</summary> |
| `void SetMatrixParameter(string name, Matrix4x4 value)` | 393 | summary>设置矩阵参数。</summary> |
| `MaterialProxy CreateProxy()` | 397 | summary>创建材质代理并绑定。</summary> |
| `void EnableKeyword(string keyword)` | 404 | summary>启用关键字。</summary> |
| `void DisableKeyword(string keyword)` | 410 | summary>禁用关键字。</summary> |

#### `YamaEngine.Materials.ParameterOverride`

- 类别：`public struct`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:421`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>参数覆盖条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 423 |  |
| `ulong Hash` | 424 |  |
| `bool Overridden` | 425 |  |
| `float ScalarValue` | 426 |  |
| `Vector4 VectorValue` | 427 |  |
| `TextureHandleReal TextureValue` | 428 |  |

#### `YamaEngine.Materials.MaterialInstanceReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:434`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质实例。继承父材质，可覆盖部分参数而无需重新编译着色器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MaterialReal Parent` | 437 | summary>父材质。</summary> |
| `MaterialParameterCollection MergedParameters = new()` | 447 | summary>实例自身的参数集合（合并父材质 + 覆盖）。</summary> |
| `bool NeedsMerge = true` | 450 | summary>是否需要重新合并。</summary> |
| `MaterialInstanceReal(MaterialReal parent)` | 452 |  |
| `void OverrideScalarParameter(string name, float value)` | 458 | summary>覆盖标量参数。</summary> |
| `void OverrideVectorParameter(string name, Vector4 value)` | 467 | summary>覆盖向量参数。</summary> |
| `void OverrideTextureParameter(string name, TextureHandleReal value)` | 476 | summary>覆盖纹理参数。</summary> |
| `void ClearScalarOverride(string name)` | 485 | summary>清除某标量覆盖。</summary> |
| `MaterialParameterCollection GetMergedParameters()` | 492 | summary>合并父材质参数与覆盖，生成最终参数集合。</summary> |
| `MaterialSortKey GetSortKey()` | 533 | summary>获取实例排序键（与父材质相同）。</summary> |

#### `YamaEngine.Materials.RenderThreadCommand`

- 类别：`public struct`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:541`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>渲染线程命令。</summary>

#### `YamaEngine.Materials.CmdType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:543`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Materials`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CmdType Type` | 544 |  |
| `MaterialParameterCollection? Parameters` | 545 |  |
| `MaterialSortKey SortKey` | 546 |  |
| `MaterialBlendModeReal BlendMode` | 547 |  |
| `ulong FrameNumber` | 548 |  |

#### `YamaEngine.Materials.MaterialProxy`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:554`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质代理。渲染线程侧的材质数据镜像，通过命令队列实现游戏线程→渲染线程的线程安全同步。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MaterialReal Source` | 557 | summary>源材质（游戏线程）。</summary> |
| `MaterialParameterCollection RenderThreadParameters = new()` | 560 | summary>渲染线程侧的参数快照。</summary> |
| `MaterialSortKey RenderThreadSortKey` | 563 | summary>渲染线程侧的排序键快照。</summary> |
| `ulong FrameNumber` | 570 | summary>当前帧号。</summary> |
| `MaterialProxy(MaterialReal source)` | 572 |  |
| `void EnqueueUpdateParameters(MaterialParameterCollection parameters)` | 579 | summary>游戏线程：将参数变更入队（线程安全）。</summary> |
| `void EnqueueSortKeyUpdate(MaterialSortKey key)` | 591 | summary>游戏线程：将排序键变更入队。</summary> |
| `void EnqueueBlendModeUpdate(MaterialBlendModeReal mode)` | 602 | summary>游戏线程：将混合模式变更入队。</summary> |
| `void UpdateRenderThreadData()` | 615 | summary> |

#### `YamaEngine.Materials.MaterialCompileResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:668`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>编译结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 670 |  |
| `string ErrorMessage` | 671 |  |
| `byte[] VertexBytecode` | 672 |  |
| `byte[] PixelBytecode` | 673 |  |
| `string GeneratedHLSL` | 674 |  |
| `ulong VariantHash` | 675 |  |

#### `YamaEngine.Materials.MaterialCompiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:682`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 材质编译器。完整编译流程： / 材质参数 + 关键字 → 生成 HLSL → D3DCompile → 字节码 → PSO 缓存 → 变体管理

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<ulong, MaterialCompileResult> Cache = new()` | 685 | summary>PSO/着色器字节码缓存（按变体哈希）。</summary> |
| `uint CompileFlags = 0x1 /*D3DCOMPILE_DEBUG*/ \| 0x2 /*D3DCOMPILE_SKIP_OPTIMIZATION*/` | 691 | summary>D3D 编译标志。</summary> |
| `MaterialCompileResult Compile(MaterialReal material)` | 694 | summary>编译材质（生成 HLSL + D3D 编译 + 缓存）。</summary> |
| `static ulong ComputeVariantHash(MaterialReal material)` | 743 | summary>计算变体哈希（材质名 + 关键字 + 混合模式 + 着色模型）。</summary> |
| `static ulong HashCombine(ulong seed, ulong value)` | 759 | summary>哈希组合（boost hash_combine 算法）。</summary> |
| `string GenerateHLSL(MaterialReal material)` | 804 | summary> |
| `void PrecompileVariants(MaterialReal material, List<HashSet<string>> keywordCombinations)` | 939 | summary>预热所有变体（按需编译）。</summary> |

#### `YamaEngine.Materials.MaterialParameterSerializer`

- 类别：`public static class`
- 声明位置：`YamaEngine/Materials/MaterialSystemReal.cs:958`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>材质参数序列化/反序列化（JSON 格式）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string Serialize(MaterialReal material)` | 961 | summary>序列化材质参数到 JSON 字符串。</summary> |
| `static MaterialReal Deserialize(string json)` | 1024 | summary>从 JSON 反序列化材质参数。</summary> |
| `static void SaveToFile(MaterialReal material, string path)` | 1088 | summary>保存到文件。</summary> |
| `static MaterialReal LoadFromFile(string path)` | 1092 | summary>从文件加载。</summary> |

### 源文件 `YamaEngine/Materials/PbrMaterial.cs`

该文件 242 行；下列 3 个类型声明。
文件级 using（3）：`System.Numerics`, `System.Text.Json`, `YamaEngine.Assets`

#### `YamaEngine.Materials.PbrMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/PbrMaterial.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Materials`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 9 |  |
| `string Guid` | 10 |  |
| `string Name` | 11 |  |
| `Vector3 BaseColor` | 18 | summary>反照率 (Albedo) 基色, 线性空间 RGB</summary> |
| `float Metallic` | 20 | summary>金属度 [0..1], 0 = 电介质, 1 = 金属</summary> |
| `float Roughness` | 22 | summary>粗糙度 [0..1], 0 = 镜面反射, 1 = 完全漫反射</summary> |
| `float Alpha` | 24 | summary>不透明度 [0..1]</summary> |
| `float AmbientOcclusion` | 26 | summary>环境光遮蔽 (AO) 标量 [0..1], 与 OcclusionMap 相乘</summary> |
| `Vector3 EmissiveColor` | 28 | summary>自发光颜色, 线性空间 RGB</summary> |
| `float EmissiveIntensity` | 30 | summary>自发光强度 (>= 0)</summary> |
| `float NormalScale` | 32 | summary>法线贴图强度 (默认 1.0, 负值翻转)</summary> |
| `float AlphaCutoff` | 34 | summary>Alpha 截断阈值 (BlendMode == Cutout 时使用)</summary> |
| `string BaseColorMap` | 40 |  |
| `string NormalMap` | 41 |  |
| `string MetallicMap` | 42 |  |
| `string RoughnessMap` | 43 |  |
| `string OcclusionMap` | 44 |  |
| `string EmissiveMap` | 45 |  |
| `Vector2 UVTiling` | 52 | summary>UV 平铺 (默认 1,1)</summary> |
| `Vector2 UVOffset` | 54 | summary>UV 偏移 (默认 0,0)</summary> |
| `bool DoubleSided` | 60 |  |
| `PbrBlendMode BlendMode` | 61 |  |
| `Dictionary<string, string> Keywords` | 62 |  |
| `static PbrMaterial Create(string name)` | 71 |  |
| `List<string> Validate()` | 79 |  |

#### `YamaEngine.Materials.PbrMaterialConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Materials/PbrMaterial.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 打包后的 PBR 材质常量缓冲区, 遵循 HLSL cbuffer 16 字节对齐规则。 / 总大小: 80 字节 (5 x float4)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 BaseColorAlpha` | 115 | summary>rgb = Albedo 基色, a = Alpha 不透明度</summary> |
| `Vector4 Emissive` | 117 | summary>rgb = 自发光颜色, a = 自发光强度</summary> |
| `Vector4 PBRParams` | 119 | summary>x = Metallic, y = Roughness, z = AmbientOcclusion, w = NormalScale</summary> |
| `Vector4 UVTransform` | 121 | summary>xy = UV 平铺, zw = UV 偏移</summary> |
| `Vector4 BlendParams` | 123 | summary>x = AlphaCutoff, y = BlendMode, z = DoubleSided(0/1), w = 保留</summary> |
| `const int SizeInBytes = 80` | 126 | summary>常量缓冲区总大小 (字节)</summary> |
| `PbrMaterialConstants GetPackedConstants()` | 134 | summary> |
| `byte[] GetPackedConstantsBytes()` | 155 | summary> |
| `void Write(string path)` | 180 |  |
| `static PbrMaterial Read(string path)` | 216 |  |

#### `YamaEngine.Materials.PbrBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/PbrMaterial.cs:235`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`

### 源文件 `YamaEngine/Materials/ShaderGraphCompiler.cs`

该文件 1992 行；下列 10 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Security.Cryptography`, `System.Text`, `YamaEngine.RHI`

#### `YamaEngine.Materials.ShaderTargetLanguage`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/ShaderGraphCompiler.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>着色器目标语言。</summary>

#### `YamaEngine.Materials.ShaderCompileOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphCompiler.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>着色器编译选项。控制编译目标、启用的关键字与生成的着色器阶段。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIShaderModel TargetShaderModel` | 51 |  |
| `ShaderTargetLanguage Language` | 52 |  |
| `HashSet<string> Keywords` | 53 |  |
| `bool GenerateVertexShader` | 54 |  |
| `bool GeneratePixelShader` | 55 |  |
| `bool GenerateComputeShader` | 56 |  |
| `bool GenerateMeshShader` | 57 |  |
| `bool UseCache` | 58 |  |
| `bool EmitDebugComments` | 59 |  |
| `Vector3 ComputeThreadGroupSize` | 62 | summary>计算着色器线程组大小 (X, Y, Z)。</summary> |

#### `YamaEngine.Materials.ShaderCompileResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphCompiler.cs:66`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>着色器编译结果。包含生成的源码与编译状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 68 |  |
| `bool GenerateMeshShader` | 70 | summary>是否生成了 Mesh Shader 源（与 <see cref="MeshShaderSource"/> 对应）。</summary> |
| `string ErrorMessage` | 71 |  |
| `string? VertexShaderSource` | 72 |  |
| `string? PixelShaderSource` | 73 |  |
| `string? ComputeShaderSource` | 74 |  |
| `string? MeshShaderSource` | 75 |  |
| `string ContentHash` | 76 |  |
| `long ElapsedMs` | 77 |  |
| `bool CacheHit` | 78 |  |

#### `YamaEngine.Materials.ShaderVariantKey`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Materials/ShaderGraphCompiler.cs:86`
- 继承/泛型尾缀：`: IEquatable<ShaderVariantKey>`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>着色器变体描述。由启用的关键字集合唯一定义一个变体。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string KeyString` | 88 |  |
| `ulong Hash` | 89 |  |
| `ShaderVariantKey(IEnumerable<string> keywords)` | 91 |  |
| `bool Equals(ShaderVariantKey other)` | 105 |  |
| `override bool Equals(object? obj)` | 106 |  |
| `override int GetHashCode()` | 107 |  |
| `static bool operator ==(ShaderVariantKey a, ShaderVariantKey b)` | 108 |  |
| `static bool operator !=(ShaderVariantKey a, ShaderVariantKey b)` | 109 |  |

#### `YamaEngine.Materials.ShaderPermutationBuilder`

- 类别：`public static class`
- 声明位置：`YamaEngine/Materials/ShaderGraphCompiler.cs:116`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / Permutation 生成器。根据材质图中定义的所有关键字，枚举可能的变体排列组合， / 并通过可达性分析剔除实际不会用到的冗余变体。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<ShaderVariantKey> EnumerateVariants(MaterialGraph graph)` | 119 | summary>枚举材质图的所有有效变体。</summary> |

#### `YamaEngine.Materials.ShaderCacheEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphCompiler.cs:174`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary>着色器缓存条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Hash` | 176 |  |
| `string MaterialGuid` | 177 |  |
| `ulong VariantHash` | 178 |  |
| `string VertexSource` | 179 |  |
| `string PixelSource` | 180 |  |
| `string ComputeSource` | 181 |  |
| `string MeshSource` | 182 |  |
| `DateTime CompiledAt` | 183 |  |
| `DateTime SourceModified` | 184 |  |

#### `YamaEngine.Materials.ShaderCache`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphCompiler.cs:190`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 着色器磁盘缓存。基于 SHA-256 内容哈希实现增量编译。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string CacheDirectory` | 195 |  |
| `ShaderCache(string? cacheDir = null)` | 197 |  |
| `string ComputeHash(MaterialGraph graph, ShaderCompileOptions options)` | 204 | summary>计算材质图 + 选项的内容哈希 (SHA-256 截断为 16 字节十六进制)。</summary> |
| `bool TryGet(string hash, ulong variantHash, out ShaderCacheEntry? entry)` | 247 |  |
| `void Put(ShaderCacheEntry entry)` | 275 |  |
| `void Clear()` | 292 |  |

#### `YamaEngine.Materials.UvSetManager`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphCompiler.cs:323`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / UV 集合管理器。跟踪材质图中实际使用了哪些 UV 通道 (UV0 ~ UV7)， / 并在着色器中声明对应的 TEXCOORD 语义。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void MarkUsed(int channel)` | 328 | summary>标记使用某个 UV 通道。</summary> |
| `void ScanGraph(MaterialGraph graph)` | 335 | summary>自动扫描材质图，标记所有 TexCoord 节点使用的通道。</summary> |
| `List<int> GetUsedChannels()` | 347 | summary>获取排序后的已用 UV 通道列表。</summary> |
| `int Count` | 350 | summary>获取使用的 UV 通道数量。</summary> |
| `string GenerateVertexInputDeclarations()` | 355 | summary> |
| `string GeneratePixelInputDeclarations(int extraOffset)` | 370 | summary> |
| `string GenerateVSUvPassthrough(int extraOffset)` | 385 | summary> |

#### `YamaEngine.Materials.ShaderIncludeDefineManager`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphCompiler.cs:407`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / Includes 和 Defines 管理器。 / 负责收集材质图的 include 路径和自定义宏定义，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderIncludeDefineManager(MaterialGraph graph, ShaderCompileOptions options)` | 416 |  |
| `void Collect()` | 427 | summary> |
| `string GenerateIncludeBlock()` | 456 | summary>生成 #include 指令块。</summary> |
| `string GenerateDefineBlock()` | 469 | summary>生成 #define 指令块。</summary> |
| `IReadOnlyDictionary<string, string> Defines` | 482 | summary>获取所有定义的 key。</summary> |

#### `YamaEngine.Materials.ShaderGraphCompiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphCompiler.cs:509`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 着色器图编译器。将 MaterialGraph 编译为 HLSL 源码。 / 编译流程:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderCache Cache` | 514 |  |
| `ShaderGraphCompiler(ShaderCache? cache = null)` | 516 |  |
| `void RegisterFunction(MaterialFunction function)` | 522 | summary>注册材质函数(供 FunctionCall 节点内联展开)。</summary> |
| `ShaderCompileResult Compile(MaterialEditorGraph graph, ShaderCompileOptions options)` | 529 | summary>编译编辑器材质图为着色器源码。</summary> |
| `ShaderCompileResult Compile(MaterialGraph graph, ShaderCompileOptions options)` | 536 | summary>编译材质图为着色器源码。</summary> |
| `MaterialGraph Graph` | 683 |  |
| `ShaderCompileOptions Options` | 684 |  |
| `Dictionary<string, MaterialFunction> Functions` | 685 |  |
| `Dictionary<string, string> PinVarNames` | 688 | summary>引脚 Id -> 生成的 HLSL 变量名。</summary> |
| `int NextTextureRegister` | 691 | summary>下一个纹理寄存器索引。</summary> |
| `int NextSamplerRegister` | 694 | summary>下一个 Sampler 寄存器索引。</summary> |
| `List<TextureBinding> TextureBindings` | 697 | summary>收集到的纹理绑定。</summary> |
| `List<MaterialParameter> Parameters` | 700 | summary>收集到的材质参数。</summary> |
| `NodeCodeGenContext(MaterialGraph graph, ShaderCompileOptions options,` | 702 |  |
| `string AllocVarName(MaterialNode node, Pin pin)` | 711 | summary>为节点输出引脚分配唯一变量名。</summary> |
| `string GetInputExpr(MaterialNode node, string pinName)` | 722 | summary>获取输入引脚的表达式。未连接则返回默认值。</summary> |
| `string Register` | 804 |  |
| `string SamplerRegister` | 805 |  |
| `string ParameterName` | 806 |  |
| `string TexturePath` | 807 |  |
| `PinDataType SampleType` | 808 |  |
| `bool IsCubeMap` | 809 |  |
| `(RHIShaderBytecode VS, RHIShaderBytecode PS)? CompileToBytecode(` | 1936 | summary>编译材质图并通过 RHI 设备生成着色器字节码。</summary> |
| `Dictionary<ShaderVariantKey, (RHIShaderBytecode VS, RHIShaderBytecode PS)> CompileAllVariants(` | 1953 | summary>批量编译所有有效变体 (Permutation)。</summary> |
| `ShaderCompileResult CompileIncremental(MaterialGraph graph, ShaderCompileOptions options)` | 1986 | summary>增量编译 (缓存优先)。</summary> |

### 源文件 `YamaEngine/Materials/ShaderGraphSystem.cs`

该文件 1522 行；下列 18 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text`, `System.Text.Json`, `System.Text.Json.Serialization`

#### `YamaEngine.Materials.ShaderGraphPinType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 着色器图引脚数据类型。覆盖 HLSL 所有常用标量/向量/矩阵/纹理/采样器类型。 / 类型兼容性规则:

#### `YamaEngine.Materials.ShaderGraphPinDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 引脚方向。 / /summary>

#### `YamaEngine.Materials.ShaderGraphPinDisplayMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:101`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 引脚显示模式。控制引脚在编辑器中的视觉呈现方式。 / /summary>

#### `YamaEngine.Materials.ShaderGraphPinPreview`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:126`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 引脚预览数据。携带节点输出值的可视化缩略图, 用于编辑器实时反馈。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderGraphPreviewMode Mode` | 129 | summary>预览模式: 无预览 / 标量数值 / 颜色 / 纹理缩略图 / 小型图表。</summary> |
| `float ScalarValue` | 132 | summary>标量预览值 (用于 Float/Int/Bool 引脚)。</summary> |
| `Vector4 VectorValue` | 135 | summary>向量预览值 (用于 Float2/Float3/Float4/Color 引脚)。</summary> |
| `string? TextureThumbnailPath` | 138 | summary>纹理预览缩略图路径 (用于 Texture2D/TextureCube 引脚)。</summary> |
| `float[]? ChartData` | 141 | summary>迷你图表数据 (用于噪声/曲线等函数预览, 最多 64 个采样点)。</summary> |
| `bool Dirty` | 144 | summary>预览是否过期 (节点或上游连接发生变化后置为 true)。</summary> |
| `static ShaderGraphPinPreview Empty` | 147 | summary>创建空预览。</summary> |
| `static ShaderGraphPinPreview FromScalar(float value)` | 150 | summary>创建标量预览。</summary> |
| `static ShaderGraphPinPreview FromColor(Vector4 color)` | 158 | summary>创建颜色预览。</summary> |
| `static ShaderGraphPinPreview FromTexture(string texturePath)` | 165 | summary>创建纹理预览。</summary> |
| `static ShaderGraphPinPreview FromChart(float[] data)` | 172 | summary>创建迷你图表预览。</summary> |

#### `YamaEngine.Materials.ShaderGraphPreviewMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:182`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 引脚预览显示模式。 / /summary>

#### `YamaEngine.Materials.ShaderGraphPin`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:205`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 着色器图引脚。定义节点的一个输入或输出端口。 / 每个引脚具有唯一 ID、方向、数据类型、显示名称、默认值和显示模式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 208 | summary>引脚唯一标识 (GUID 格式, 在节点内唯一)。</summary> |
| `string Name` | 211 | summary>引脚显示名称 (如 "BaseColor", "UV", "Result")。</summary> |
| `ShaderGraphPinDirection Direction` | 214 | summary>引脚方向 (输入/输出)。</summary> |
| `ShaderGraphPinType DataType` | 217 | summary>引脚数据类型。</summary> |
| `Vector4 DefaultValue` | 220 | summary>默认值 (未连接时的回退值, 存储为 Vector4 以统一标量/向量/颜色)。</summary> |
| `int IntDefaultValue` | 223 | summary>整数默认值 (仅 Int 类型使用)。</summary> |
| `bool BoolDefaultValue` | 226 | summary>布尔默认值 (仅 Bool 类型使用)。</summary> |
| `string StringDefaultValue` | 229 | summary>字符串默认值 (纹理路径/采样器名称等)。</summary> |
| `ShaderGraphPinDisplayMode DisplayMode` | 232 | summary>显示模式 (控制编辑器中如何渲染此引脚)。</summary> |
| `float SliderMin` | 235 | summary>滑块范围下限 (DisplayMode == Slider 时使用)。</summary> |
| `float SliderMax` | 238 | summary>滑块范围上限 (DisplayMode == Slider 时使用)。</summary> |
| `string[]? DropdownOptions` | 241 | summary>下拉菜单选项 (DisplayMode == Dropdown 时使用)。</summary> |
| `ShaderGraphPinPreview Preview` | 244 | summary>预览数据 (编辑器中实时更新的引脚值可视化)。</summary> |
| `string HlslTypeString` | 247 | summary>获取引脚对应的 HLSL 类型字符串。</summary> |
| `string DefaultHlslLiteral` | 269 | summary>获取默认值的 HLSL 字面量表达式。</summary> |
| `static int GetDimension(ShaderGraphPinType type)` | 290 | summary>获取数据类型的维度 (标量 = 1, 向量 = 分量数, 其他 = 0)。</summary> |
| `static bool AreTypesCompatible(ShaderGraphPinType source, ShaderGraphPinType target)` | 306 | summary> |

#### `YamaEngine.Materials.ShaderGraphConnection`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:352`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 着色器图连接: 从源节点的输出引脚到目标节点的输入引脚。 / 一个输入引脚最多接受一条连接 (最后连接的生效, 替换旧的)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 355 | summary>连接唯一标识。</summary> |
| `string SourceNodeId` | 358 | summary>源节点 ID。</summary> |
| `string SourcePinId` | 361 | summary>源引脚 ID。</summary> |
| `string TargetNodeId` | 364 | summary>目标节点 ID。</summary> |
| `string TargetPinId` | 367 | summary>目标引脚 ID。</summary> |
| `bool Enabled` | 370 | summary>连接是否启用 (禁用后不参与编译)。</summary> |

#### `YamaEngine.Materials.ShaderGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:382`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：29
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 着色器图节点基类。节点是着色器图的基本运算单元, / 每个节点携带输入引脚集、输出引脚集和可选的预览数据。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 385 | summary>节点唯一标识 (GUID 格式)。</summary> |
| `string NodeType` | 389 | summary>节点类型名称 (如 "Add", "TextureSample", "MaterialOutput")。 |
| `string Title` | 392 | summary>节点标题 (显示在编辑器节点窗口的标题栏, 用户可自定义)。</summary> |
| `string Description` | 395 | summary>节点描述信息 (鼠标悬停时的 tooltip)。</summary> |
| `Vector2 Position` | 398 | summary>节点在编辑器画布上的位置 (像素坐标)。</summary> |
| `Vector2 Size` | 401 | summary>节点大小 (编辑器中渲染的宽高, 像素)。</summary> |
| `bool Enabled` | 404 | summary>节点是否启用 (禁用的节点在求值和编译时被跳过, 灰色显示)。</summary> |
| `bool Collapsed` | 407 | summary>节点是否折叠 (编辑器中折叠后只显示标题栏)。</summary> |
| `string ColorTag` | 410 | summary>节点颜色标签 (用于编辑器中的分类着色)。</summary> |
| `List<ShaderGraphPin> InputPins` | 413 | summary>输入引脚列表。</summary> |
| `List<ShaderGraphPin> OutputPins` | 416 | summary>输出引脚列表。</summary> |
| `ShaderGraphPinPreview NodePreview` | 419 | summary>节点预览缩略图 (显示在节点标题下方的迷你预览)。</summary> |
| `Dictionary<string, object> Metadata` | 422 | summary>自定义元数据字典 (用于存储节点特有的参数, 如常量值/纹理路径等)。</summary> |
| `string Comment` | 425 | summary>注释文本 (显示在节点下方)。</summary> |
| `ShaderGraphPin AddInput(string name, ShaderGraphPinType dataType,` | 430 | summary>添加输入引脚。</summary> |
| `ShaderGraphPin AddOutput(string name, ShaderGraphPinType dataType,` | 447 | summary>添加输出引脚。</summary> |
| `ShaderGraphPin? GetInputPin(string name)` | 464 | summary>按名称查找输入引脚 (大小写不敏感)。</summary> |
| `ShaderGraphPin? GetOutputPin(string name)` | 468 | summary>按名称查找输出引脚 (大小写不敏感)。</summary> |
| `ShaderGraphPin? FindPinById(string pinId)` | 472 | summary>按 ID 查找引脚 (输入+输出都搜索)。</summary> |
| `float GetFloatMeta(string key, float defaultValue = 0f)` | 479 | summary>获取浮点元数据 (不存在则返回默认值)。</summary> |
| `void SetFloatMeta(string key, float value)` | 486 | summary>设置浮点元数据。</summary> |
| `Vector4 GetVectorMeta(string key, Vector4 defaultValue = default)` | 489 | summary>获取向量元数据。</summary> |
| `void SetVectorMeta(string key, Vector4 value)` | 496 | summary>设置向量元数据。</summary> |
| `string GetStringMeta(string key, string defaultValue = "")` | 499 | summary>获取字符串元数据。</summary> |
| `void SetStringMeta(string key, string value)` | 506 | summary>设置字符串元数据。</summary> |
| `bool GetBoolMeta(string key, bool defaultValue = false)` | 509 | summary>获取布尔元数据。</summary> |
| `void SetBoolMeta(string key, bool value)` | 516 | summary>设置布尔元数据。</summary> |
| `int GetIntMeta(string key, int defaultValue = 0)` | 519 | summary>获取整数元数据。</summary> |
| `void SetIntMeta(string key, int value)` | 526 | summary>设置整数元数据。</summary> |

#### `YamaEngine.Materials.ShaderGraphPropertyType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:536`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 着色器图属性类型。决定材质参数在 GPU 中的存储方式。 / /summary>

#### `YamaEngine.Materials.ShaderGraphProperty`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:563`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 着色器图属性。定义材质图中可由外部 (材质实例/引擎/脚本) 设置的参数。 / 属性在编译后写入 cbuffer, 运行时通过 RHI 更新。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 566 | summary>属性唯一标识。</summary> |
| `string Name` | 569 | summary>属性名称 (cbuffer 中的字段名, 必须是合法 HLSL 标识符)。</summary> |
| `string DisplayName` | 572 | summary>属性显示名称 (编辑器中显示的用户友好名称)。</summary> |
| `ShaderGraphPropertyType PropertyType` | 575 | summary>属性类型。</summary> |
| `float ScalarValue` | 578 | summary>标量默认值。</summary> |
| `Vector4 VectorValue` | 581 | summary>向量/颜色默认值。</summary> |
| `string TexturePath` | 584 | summary>纹理资源路径。</summary> |
| `bool BoolValue` | 587 | summary>布尔默认值。</summary> |
| `int IntValue` | 590 | summary>整数默认值 (用于 StaticSwitch)。</summary> |
| `string Group` | 593 | summary>所属的属性组名称 (用于编辑器分组显示, 如 "PBR Parameters")。</summary> |
| `bool Visible` | 596 | summary>是否在编辑器中显示 (隐藏的属性仍参与编译, 但不出现在属性面板)。</summary> |
| `float MinValue` | 599 | summary>标量范围下限 (用于编辑器滑块)。</summary> |
| `float MaxValue` | 602 | summary>标量范围上限 (用于编辑器滑块)。</summary> |
| `string HlslType` | 605 | summary>获取 HLSL 类型字符串。</summary> |
| `string HlslDefaultValue` | 620 | summary>获取 HLSL 默认值字面量。</summary> |

#### `YamaEngine.Materials.ShaderGraphValidationErrorLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:639`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 验证错误严重级别。 / /summary>

#### `YamaEngine.Materials.ShaderGraphValidationError`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:652`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 验证错误条目。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderGraphValidationErrorLevel Level` | 655 | summary>错误级别。</summary> |
| `string Message` | 658 | summary>错误消息。</summary> |
| `string? NodeId` | 661 | summary>关联的节点 ID (可为空)。</summary> |
| `string? PinId` | 664 | summary>关联的引脚 ID (可为空)。</summary> |
| `string? ConnectionId` | 667 | summary>关联的连接 ID (可为空)。</summary> |

#### `YamaEngine.Materials.ShaderGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:686`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：42
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 着色器图: 完整的可视化着色器编辑器后端数据模型。 / 包含节点集、连接集、属性集, 支持拓扑校验、序列化和 HLSL 编译。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 689 | summary>序列化版本号。</summary> |
| `string Guid` | 692 | summary>着色器图唯一标识。</summary> |
| `string Name` | 695 | summary>着色器图名称。</summary> |
| `string Description` | 698 | summary>着色器图描述。</summary> |
| `List<ShaderGraphNode> Nodes` | 701 | summary>节点列表。</summary> |
| `List<ShaderGraphConnection> Connections` | 704 | summary>连接列表。</summary> |
| `List<ShaderGraphProperty> Properties` | 707 | summary>材质属性列表 (编译后写入 cbuffer)。</summary> |
| `string TargetShaderModel` | 710 | summary>着色器目标模型 (SM5.0 / SM6.0 / SM6.5)。</summary> |
| `string MaterialDomain` | 713 | summary>材质域 (Surface / Deferred / PostProcess 等)。</summary> |
| `string BlendMode` | 716 | summary>混合模式 (Opaque / Translucent / Masked 等)。</summary> |
| `string ShadingModel` | 719 | summary>着色模型 (DefaultLit / Unlit / Subsurface 等)。</summary> |
| `bool DoubleSided` | 722 | summary>是否双面渲染。</summary> |
| `List<string> CustomIncludes` | 725 | summary>自定义 includes 列表 (HLSL #include 文件路径)。</summary> |
| `List<string> CustomDefines` | 728 | summary>自定义 defines 列表 (HLSL #define 宏)。</summary> |
| `string CustomPreprocessorCode` | 731 | summary>自定义预处理器代码 (插入到生成 HLSL 的头部)。</summary> |
| `static ShaderGraph Create(string name)` | 744 | summary>创建空着色器图。</summary> |
| `ShaderGraphNode AddNode(ShaderGraphNode node)` | 755 | summary>添加节点到图中。</summary> |
| `ShaderGraphNode CreateNode(string nodeType, string title, Vector2 position)` | 763 | summary>创建并添加新节点。</summary> |
| `bool RemoveNode(string nodeId)` | 776 | summary>移除节点及其所有关联连接。</summary> |
| `ShaderGraphNode? FindNode(string nodeId)` | 787 | summary>按 ID 查找节点。</summary> |
| `List<ShaderGraphNode> FindNodesByType(string nodeType)` | 791 | summary>按类型查找所有节点。</summary> |
| `ShaderGraphNode? GetOutputNode()` | 795 | summary>获取主输出节点 (MaterialOutput 节点)。</summary> |
| `ShaderGraphConnection? Connect(` | 804 | summary> |
| `ShaderGraphConnection? ConnectByPinName(` | 841 | summary> |
| `bool Disconnect(string connectionId)` | 857 | summary>断开连接。</summary> |
| `void DisconnectPin(string nodeId, string pinId)` | 861 | summary>断开指定引脚上的所有连接。</summary> |
| `ShaderGraphConnection? GetIncomingConnection(string nodeId, string inputPinId)` | 867 | summary>获取连接到指定输入引脚的连接。</summary> |
| `List<ShaderGraphConnection> GetOutgoingConnections(string nodeId, string outputPinId)` | 872 | summary>获取从指定输出引脚出发的所有连接。</summary> |
| `ShaderGraphProperty AddProperty(ShaderGraphProperty property)` | 879 | summary>添加材质属性。</summary> |
| `ShaderGraphProperty CreateScalarProperty(string name, float defaultValue = 0f,` | 886 | summary>创建标量属性。</summary> |
| `ShaderGraphProperty CreateColorProperty(string name, Vector4 defaultValue,` | 904 | summary>创建颜色属性。</summary> |
| `ShaderGraphProperty CreateTextureProperty(string name, string texturePath = "",` | 920 | summary>创建纹理属性。</summary> |
| `List<ShaderGraphNode> TopologicalSort()` | 941 | summary> |
| `bool HasCycle()` | 980 | summary>检测图中是否存在循环依赖。</summary> |
| `List<ShaderGraphValidationError> Validate()` | 1018 | summary> |
| `HashSet<string> GetReachableNodeIds()` | 1170 | summary> |
| `void InvalidateAllPreviews()` | 1203 | summary> |
| `ShaderGraphCompileResult Compile(ShaderGraphCompilerOptions? options = null)` | 1219 | summary> |
| `void Write(string path)` | 1239 | summary>序列化到 JSON 文件。</summary> |
| `static ShaderGraph Read(string path)` | 1252 | summary>从 JSON 文件反序列化。</summary> |
| `string ToJson()` | 1283 | summary>序列化为 JSON 字符串。</summary> |
| `static ShaderGraph FromJson(string json)` | 1286 | summary>从 JSON 字符串反序列化。</summary> |

#### `YamaEngine.Materials.ShaderGraphCompileResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:1301`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 着色器图编译结果。包含生成的 HLSL 源码和编译状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 1304 | summary>编译是否成功。</summary> |
| `string ErrorMessage` | 1307 | summary>错误消息。</summary> |
| `string? VertexShaderSource` | 1310 | summary>生成的顶点着色器 HLSL 源码。</summary> |
| `string? PixelShaderSource` | 1313 | summary>生成的像素着色器 HLSL 源码。</summary> |
| `List<ShaderGraphValidationError> Errors` | 1316 | summary>验证错误列表。</summary> |
| `long ElapsedMs` | 1319 | summary>编译耗时 (毫秒)。</summary> |
| `ShaderGraphStatistics? Statistics` | 1322 | summary>材质统计信息 (指令数/纹理采样数等)。</summary> |

#### `YamaEngine.Materials.ShaderGraphStatistics`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:1328`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 着色器图统计信息。估算着色器的复杂度指标。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalNodeCount` | 1331 | summary>节点总数。</summary> |
| `int ActiveNodeCount` | 1334 | summary>参与编译的节点数 (可达节点)。</summary> |
| `int ConnectionCount` | 1337 | summary>连接总数。</summary> |
| `int EstimatedVSInstructions` | 1340 | summary>估算顶点着色器指令数。</summary> |
| `int EstimatedPSInstructions` | 1343 | summary>估算像素着色器指令数。</summary> |
| `int TextureSampleCount` | 1346 | summary>纹理采样次数。</summary> |
| `int ConstantBufferSize` | 1349 | summary>常量缓冲区大小 (字节, 16字节对齐)。</summary> |
| `int TextureSlotCount` | 1352 | summary>使用的纹理槽位数。</summary> |
| `int SamplerSlotCount` | 1355 | summary>使用的采样器槽位数。</summary> |
| `int VariantCount` | 1358 | summary>着色器变体数量 (基于静态开关排列)。</summary> |

#### `YamaEngine.Materials.ShaderGraphCompilerOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:1364`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 着色器图编译器选项。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TargetShaderModel` | 1367 | summary>目标着色器模型 (默认 sm_5_0)。</summary> |
| `bool GenerateVertexShader` | 1370 | summary>是否生成顶点着色器。</summary> |
| `bool GeneratePixelShader` | 1373 | summary>是否生成像素着色器。</summary> |
| `bool OptimizeUnusedNodes` | 1376 | summary>是否优化无用节点。</summary> |
| `bool ConstantFolding` | 1379 | summary>是否折叠常量表达式。</summary> |
| `bool InlineSimpleNodes` | 1382 | summary>是否内联简单节点 (单输入节点)。</summary> |
| `bool EmitDebugComments` | 1385 | summary>是否生成调试注释 (行号/节点ID映射)。</summary> |
| `string? CommonHeaderPath` | 1388 | summary>包含的公共头文件路径。</summary> |

#### `YamaEngine.Materials.ShaderGraphHlslCompiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:1399`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / HLSL 编译器占位类。实际的编译逻辑在 ShaderGraphCompiler.cs 中实现。 / 此处提供最小实现以确保 ShaderGraph.Compile() 可编译。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderGraphCompileResult Compile(ShaderGraph graph, ShaderGraphCompilerOptions options)` | 1402 | summary>编译着色器图为 HLSL。</summary> |

#### `YamaEngine.Materials.MetadataJsonConverter`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Materials/ShaderGraphSystem.cs:1447`
- 继承/泛型尾缀：`: JsonConverter<Dictionary<string, object>>`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Materials`
- 源码注释摘要：summary> / 元数据字典 JSON 转换器。处理 Dictionary&lt;string, object&gt; 的序列化, / 支持基本类型 (float/int/bool/string/Vector4) 的自动识别。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override Dictionary<string, object>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)` | 1449 |  |
| `override void Write(Utf8JsonWriter writer, Dictionary<string, object> value, JsonSerializerOptions options)` | 1483 |  |

### 源文件 `YamaEngine/Materials/VorticeD3DCompilerShim.cs`

该文件 97 行；下列 5 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `Vortice.D3DCompiler.Macro`

- 类别：`public struct`
- 声明位置：`YamaEngine/Materials/VorticeD3DCompilerShim.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`Vortice.D3DCompiler`
- 源码注释摘要：summary>预处理器宏（兼容 D3D 宏定义）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Macro(string name, string? definition)` | 23 |  |
| `string? Name` | 28 |  |
| `string? Definition` | 29 |  |

#### `Vortice.D3DCompiler.CompileFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/Materials/VorticeD3DCompilerShim.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`Vortice.D3DCompiler`

#### `Vortice.D3DCompiler.CompilationResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/VorticeD3DCompilerShim.cs:46`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：5
- 命名空间：`Vortice.D3DCompiler`
- 源码注释摘要：summary>编译结果（占位实现）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CompilationResult(byte[] bytecode, bool hasErrors, string? errorMessage)` | 48 |  |
| `Blob Bytecode` | 56 | summary>编译后的着色器字节码（占位：空）。</summary> |
| `bool HasErrors` | 59 | summary>是否存在错误。</summary> |
| `string? ErrorMessage` | 62 | summary>错误信息（若有）。</summary> |
| `void Dispose()` | 64 |  |

#### `Vortice.D3DCompiler.Blob`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Materials/VorticeD3DCompilerShim.cs:68`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：3
- 命名空间：`Vortice.D3DCompiler`
- 源码注释摘要：summary>字节码 Blob（占位）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Blob(byte[] data)` | 71 |  |
| `byte[] ToArray()` | 72 |  |
| `void Dispose()` | 73 |  |

#### `Vortice.D3DCompiler.Compiler`

- 类别：`public static class`
- 声明位置：`YamaEngine/Materials/VorticeD3DCompilerShim.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`Vortice.D3DCompiler`
- 源码注释摘要：summary>静态编译器入口（占位）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static CompilationResult Compile(` | 83 | summary> |

