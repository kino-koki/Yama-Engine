# API 参考 · ShaderGraph

> 源码目录 `ShaderGraph` 下 6 个 C# 文件、249 个类型声明、895 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 6 |
| 类型声明 | 249 |
| 公开/受保护成员 | 895 |
| 带 XML/行注释的类型 | 156 |
| 源码行数（含注释与空行） | 8429 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.ShaderGraph` — 249 个类型

## 类型与成员

### 源文件 `YamaEngine/ShaderGraph/HLSLCodeGenerator.cs`

该文件 1211 行；下列 3 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.Linq`, `System.Numerics`, `System.Text`, `YamaEngine.RHI`

#### `YamaEngine.ShaderGraph.HLSLGenerateOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/HLSLCodeGenerator.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>HLSL 代码生成选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIShaderModel ShaderModel` | 49 | summary>目标 Shader Model。</summary> |
| `bool GenerateVertexShader` | 52 | summary>是否生成顶点着色器。</summary> |
| `bool GeneratePixelShader` | 55 | summary>是否生成像素着色器。</summary> |
| `bool GenerateComputeShader` | 58 | summary>是否生成计算着色器。</summary> |
| `bool GenerateTessellation` | 61 | summary>是否生成外壳/域着色器 (曲面细分)。</summary> |
| `bool GenerateGeometryShader` | 64 | summary>是否生成几何着色器。</summary> |
| `bool ConstantFolding` | 67 | summary>是否启用常量折叠优化。</summary> |
| `bool DeadCodeElimination` | 70 | summary>是否启用死代码消除。</summary> |
| `bool EmitDebugComments` | 73 | summary>是否在生成的代码中包含调试注释。</summary> |
| `HashSet<string> Keywords` | 76 | summary>启用的着色器关键字 (变体)。</summary> |
| `Dictionary<string, string> Defines` | 79 | summary>额外的宏定义 (名称 -> 值)。</summary> |
| `List<string> Includes` | 82 | summary>额外的 include 头文件路径。</summary> |
| `Vector3 ComputeThreadGroupSize` | 85 | summary>计算着色器线程组大小。</summary> |
| `string Indent` | 88 | summary>缩进字符串。</summary> |

#### `YamaEngine.ShaderGraph.HLSLGenerateResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/HLSLCodeGenerator.cs:92`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>HLSL 代码生成结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? VertexShaderSource` | 95 | summary>顶点着色器源码 (含完整结构体与函数)。</summary> |
| `string? PixelShaderSource` | 98 | summary>像素着色器源码。</summary> |
| `string? ComputeShaderSource` | 101 | summary>计算着色器源码。</summary> |
| `string? HullShaderSource` | 104 | summary>外壳着色器源码。</summary> |
| `string? DomainShaderSource` | 107 | summary>域着色器源码。</summary> |
| `string? GeometryShaderSource` | 110 | summary>几何着色器源码。</summary> |
| `string? CombinedSource` | 113 | summary>合并的 HLSL 源码 (VS + PS 在同一文件)。</summary> |
| `List<string> Declarations` | 116 | summary>收集的全局声明 (纹理/SamplerState/cbuffer)。</summary> |
| `List<string> NodeFunctions` | 119 | summary>生成的节点求值函数列表。</summary> |
| `bool Success` | 122 | summary>是否成功。</summary> |
| `string ErrorMessage` | 125 | summary>错误信息。</summary> |
| `long ElapsedMs` | 128 | summary>生成耗时 (毫秒)。</summary> |
| `int EstimatedInstructions` | 131 | summary>指令数估算 (生成的语句数)。</summary> |
| `int TextureSampleCount` | 134 | summary>纹理采样次数。</summary> |

#### `YamaEngine.ShaderGraph.HLSLGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/HLSLCodeGenerator.cs:152`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / HLSL 代码生成器。将 ShaderGraph 转换为完整的 HLSL 源码。 / 生成流程:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HLSLGenerator(ShaderGraph graph, HLSLGenerateOptions? options = null)` | 171 | summary>构造生成器。</summary> |
| `HLSLGenerateResult Generate()` | 180 | summary>生成所有着色器源码。</summary> |
| `string GenerateVertexShader(string evalCode = "")` | 492 | summary>生成顶点着色器源码。</summary> |
| `string GeneratePixelShader(string evalCode = "")` | 542 | summary>生成像素着色器源码。</summary> |
| `string GenerateComputeShader(string evalCode = "")` | 641 | summary>生成计算着色器源码。</summary> |
| `string GenerateHullShader(string evalCode = "")` | 672 | summary>生成外壳着色器源码。</summary> |
| `string GenerateDomainShader(string evalCode = "")` | 712 | summary>生成域着色器源码。</summary> |
| `string GenerateGeometryShader(string evalCode = "")` | 743 | summary>生成几何着色器源码。</summary> |
| `static string ShaderModelString(RHIShaderModel sm)` | 1153 | summary>ShaderModel 枚举 -> HLSL 目标字符串。</summary> |
| `static string GetTargetProfile(RHIShaderStage stage, RHIShaderModel sm)` | 1169 | summary>获取着色器阶段目标字符串 (如 "vs_6_6")。</summary> |
| `static string FormatHlsl(string source, string indent = "    ")` | 1187 | summary>格式化代码 (统一缩进)。简单实现: 保持原样。</summary> |

### 源文件 `YamaEngine/ShaderGraph/MaterialEditorSystem.cs`

该文件 1010 行；下列 18 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.Rendering`

#### `YamaEngine.ShaderGraph.MaterialEditor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：33
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 材质编辑器。管理着色器图的编辑状态、选区、预览、属性面板与工具栏。 / 这是编辑器的核心数据模型, UI 层通过绑定/订阅实现可视化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderGraph Graph` | 44 | summary>当前编辑的着色器图。</summary> |
| `MaterialPreview Preview` | 47 | summary>预览系统。</summary> |
| `MaterialParameterPanel ParameterPanel` | 50 | summary>参数面板。</summary> |
| `MaterialVariantManager VariantManager` | 53 | summary>变体管理器。</summary> |
| `HashSet<string> SelectedNodeIds` | 56 | summary>选中的节点 ID 列表。</summary> |
| `string? SelectedConnectionId` | 59 | summary>选中的连接 ID。</summary> |
| `float Zoom` | 62 | summary>画布缩放。</summary> |
| `Vector2 Pan` | 65 | summary>画布平移。</summary> |
| `bool ShowGrid` | 68 | summary>是否显示网格。</summary> |
| `bool EnableNodePreview` | 71 | summary>是否启用节点预览。</summary> |
| `bool AutoCompile` | 74 | summary>是否自动编译。</summary> |
| `MaterialStats? LastStats` | 77 | summary>编译统计。</summary> |
| `List<MaterialCompileError> CompileErrors` | 80 | summary>编译错误列表。</summary> |
| `bool IsDirty` | 87 | summary>编辑器是否已修改 (未保存)。</summary> |
| `MaterialEditor(ShaderGraph? graph = null)` | 90 | summary>构造材质编辑器。</summary> |
| `static ShaderGraph CreateDefaultGraph()` | 99 | summary>创建默认着色器图 (含 PBR 主节点)。</summary> |
| `ShaderGraphNode AddNode(string nodeType, Vector2 position)` | 117 | summary>在画布指定位置添加节点。</summary> |
| `void DeleteSelectedNodes()` | 129 | summary>删除选中的节点。</summary> |
| `void SelectNode(string nodeId, bool additive = false)` | 142 | summary>选中节点。</summary> |
| `void SelectAll()` | 149 | summary>全选节点。</summary> |
| `void ClearSelection()` | 157 | summary>清除选区。</summary> |
| `ShaderGraphConnection? Connect(` | 164 | summary>创建连接。</summary> |
| `void Disconnect(string connectionId)` | 178 | summary>断开连接。</summary> |
| `void MoveSelectedNodes(Vector2 delta)` | 186 | summary>移动选中节点。</summary> |
| `ShaderProperty AddProperty(string name, ShaderPropertyType type)` | 199 | summary>添加属性。</summary> |
| `void RemoveProperty(string propertyId)` | 215 | summary>删除属性。</summary> |
| `void RequestRecompile()` | 227 | summary>请求重新编译 (触发编译流程)。</summary> |
| `void UpdatePreview(float deltaTime)` | 235 | summary>更新预览。</summary> |
| `bool Undo()` | 243 | summary>撤销。</summary> |
| `bool Redo()` | 254 | summary>重做。</summary> |
| `void LoadGraph(ShaderGraph graph)` | 271 | summary>加载着色器图。</summary> |
| `List<ShaderGraphNode> GetNodesInRect(Vector2 min, Vector2 max)` | 283 | summary>获取画布中指定矩形区域内的节点。</summary> |
| `void AlignSelectedNodes(NodeAlignment mode)` | 291 | summary>对齐选中节点。</summary> |

#### `YamaEngine.ShaderGraph.NodeAlignment`

- 类别：`public enum`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:330`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>节点对齐模式。</summary>

#### `YamaEngine.ShaderGraph.EditorAction`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:341`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>编辑器动作基类。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract void Undo(ShaderGraph graph)` | 343 |  |
| `abstract void Redo(ShaderGraph graph)` | 344 |  |

#### `YamaEngine.ShaderGraph.AddNodeAction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:348`
- 继承/泛型尾缀：`: EditorAction`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>添加节点动作。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AddNodeAction(ShaderGraphNode node)` | 351 |  |
| `override void Undo(ShaderGraph graph)` | 352 |  |
| `override void Redo(ShaderGraph graph)` | 353 |  |

#### `YamaEngine.ShaderGraph.PreviewModelType`

- 类别：`public enum`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:361`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>预览模型类型。</summary>

#### `YamaEngine.ShaderGraph.PreviewLightingEnvironment`

- 类别：`public enum`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:374`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>预览光照环境。</summary>

#### `YamaEngine.ShaderGraph.MaterialPreview`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:387`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 材质预览。实时渲染材质应用到预览模型, 支持旋转/光照环境/IBL。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PreviewModelType ModelType` | 392 | summary>预览模型类型。</summary> |
| `PreviewLightingEnvironment Lighting` | 395 | summary>光照环境。</summary> |
| `float RotationY` | 398 | summary>模型旋转角度 (弧度)。</summary> |
| `bool AutoRotate` | 401 | summary>是否自动旋转。</summary> |
| `float AutoRotateSpeed` | 404 | summary>自动旋转速度 (弧度/秒)。</summary> |
| `float CameraDistance` | 407 | summary>摄像机距离。</summary> |
| `float CameraPitch` | 410 | summary>摄像机俯仰角。</summary> |
| `Vector2 PreviewSize` | 413 | summary>预览尺寸。</summary> |
| `string? IBLTexturePath` | 416 | summary>IBL 环境贴图路径 (CustomIBL 模式)。</summary> |
| `bool ShowGround` | 419 | summary>是否显示网格地面。</summary> |
| `bool ShowAxes` | 422 | summary>是否显示坐标轴。</summary> |
| `bool IsDirty` | 425 | summary>预览是否过期。</summary> |
| `byte[]? PreviewPixels` | 428 | summary>渲染的预览图像数据 (RGBA, 由渲染线程填充)。</summary> |
| `MaterialPreview(ShaderGraph graph)` | 430 |  |
| `void SetGraph(ShaderGraph graph)` | 435 |  |
| `void MarkDirty()` | 442 | summary>标记预览过期。</summary> |
| `void Update(float deltaTime)` | 445 | summary>更新预览 (每帧调用)。</summary> |
| `void ResetCamera()` | 459 | summary>重置摄像机。</summary> |
| `void SetModel(PreviewModelType type)` | 467 | summary>设置预览模型。</summary> |
| `void SetLighting(PreviewLightingEnvironment env)` | 474 | summary>设置光照环境。</summary> |
| `Vector3 GetCameraPosition()` | 481 | summary>获取预览摄像机位置。</summary> |

#### `YamaEngine.ShaderGraph.MaterialPreviewScene`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:493`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 材质预览场景。管理预览渲染所需的光照/环境/网格资源。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 SunDirection` | 496 | summary>方向光方向。</summary> |
| `float SunIntensity` | 499 | summary>方向光强度。</summary> |
| `Vector3 SunColor` | 502 | summary>方向光颜色。</summary> |
| `Vector3 AmbientColor` | 505 | summary>环境光颜色。</summary> |
| `string? SkyboxPath` | 508 | summary>天空盒贴图路径。</summary> |
| `string? IrradianceMapPath` | 511 | summary>IBL 辐照度贴图路径。</summary> |
| `string? PrefilterMapPath` | 514 | summary>IBL 预滤波贴图路径。</summary> |
| `string? BRDFLutPath` | 517 | summary>BRDF LUT 贴图路径。</summary> |
| `Vector4 BackgroundColor` | 520 | summary>背景颜色 (无天空盒时)。</summary> |
| `void ApplyPreset(PreviewLightingEnvironment env)` | 523 | summary>应用预设光照环境。</summary> |

#### `YamaEngine.ShaderGraph.MaterialParameterPanel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:562`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 材质参数面板。管理图属性的编辑/排序/分组/拖拽状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<ParameterGroup> Groups` | 567 | summary>分组列表 (按分组组织的属性)。</summary> |
| `MaterialParameterPanel(ShaderGraph graph)` | 569 |  |
| `void SetGraph(ShaderGraph graph)` | 575 |  |
| `void Refresh()` | 582 | summary>刷新分组列表。</summary> |
| `void SetScalar(string propertyName, float value)` | 602 | summary>设置属性值 (标量)。</summary> |
| `void SetVector(string propertyName, Vector4 value)` | 613 | summary>设置属性值 (向量/颜色)。</summary> |
| `void SetTexture(string propertyName, string path)` | 624 | summary>设置属性值 (纹理路径)。</summary> |
| `void SetBool(string propertyName, bool value)` | 635 | summary>设置属性值 (布尔)。</summary> |
| `void MoveToGroup(string propertyName, string groupName)` | 646 | summary>移动属性到指定分组。</summary> |
| `void Reorder(string propertyName, int newSortOrder)` | 657 | summary>重排序属性。</summary> |
| `void ToggleGroup(string groupName)` | 668 | summary>折叠/展开分组。</summary> |

#### `YamaEngine.ShaderGraph.ParameterGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:676`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>参数分组。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 678 |  |
| `bool Expanded` | 679 |  |
| `List<ShaderProperty> Properties` | 680 |  |

#### `YamaEngine.ShaderGraph.MaterialParameterValue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:693`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>材质参数值 (覆盖值容器)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderPropertyType Type` | 695 |  |
| `float ScalarValue` | 696 |  |
| `Vector4 VectorValue` | 697 |  |
| `string TexturePath` | 698 |  |
| `bool BoolValue` | 699 |  |
| `int IntValue` | 700 |  |

#### `YamaEngine.ShaderGraph.MaterialInheritance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:710`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 材质继承系统。子材质继承父材质的图结构与属性, 可覆盖部分属性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ParentGuid` | 713 | summary>父材质 GUID。</summary> |
| `string ChildGuid` | 716 | summary>子材质 GUID。</summary> |
| `HashSet<string> OverriddenProperties` | 719 | summary>被覆盖的属性名列表。</summary> |
| `ShaderGraph Inherit(ShaderGraph parent, MaterialInstance overrides)` | 722 | summary>从父材质继承并应用覆盖。</summary> |

#### `YamaEngine.ShaderGraph.MaterialLOD`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:745`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 材质 LOD。不同距离使用不同着色器/参数, 并在 LOD 之间过渡。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<MaterialLODLevel> Levels` | 748 | summary>LOD 级别列表。</summary> |
| `void AddLevel(float screenSize, ShaderGraph graph)` | 751 | summary>添加 LOD 级别。</summary> |
| `MaterialLODLevel? SelectLOD(float screenSize)` | 763 | summary>根据屏幕占比选择 LOD 级别。</summary> |
| `float GetTransitionFactor(float screenSize)` | 774 | summary>LOD 过渡因子 (0=当前级别, 1=下一级别)。</summary> |

#### `YamaEngine.ShaderGraph.MaterialLODLevel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:786`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>材质 LOD 级别。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LODIndex` | 788 |  |
| `float ScreenSize` | 789 |  |
| `ShaderGraph? Graph` | 790 |  |
| `bool EnableDithering` | 791 |  |

#### `YamaEngine.ShaderGraph.MaterialStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:801`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 材质编译统计。包含指令数/寄存器数/纹理采样数/变体数/编译时间。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int VSInstructionCount` | 804 | summary>顶点着色器指令数。</summary> |
| `int PSInstructionCount` | 807 | summary>像素着色器指令数。</summary> |
| `int VSRegisterCount` | 810 | summary>顶点着色器寄存器数。</summary> |
| `int PSRegisterCount` | 813 | summary>像素着色器寄存器数。</summary> |
| `int TextureSampleCount` | 816 | summary>纹理采样次数。</summary> |
| `int VariantCount` | 819 | summary>变体数量。</summary> |
| `long CompileTimeMs` | 822 | summary>编译耗时 (毫秒)。</summary> |
| `int CodeLineCount` | 825 | summary>生成代码行数。</summary> |
| `int NodeCount` | 828 | summary>节点总数。</summary> |
| `int PropertyCount` | 831 | summary>属性总数。</summary> |
| `int ConstantBufferSize` | 834 | summary>常量缓冲区大小 (字节)。</summary> |
| `string GetSummary()` | 837 | summary>生成统计摘要字符串。</summary> |

#### `YamaEngine.ShaderGraph.MaterialCompileError`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:852`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>材质编译错误。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ValidationErrorLevel Level` | 855 | summary>错误级别。</summary> |
| `string Message` | 858 | summary>错误消息。</summary> |
| `string NodeId` | 861 | summary>关联的节点 ID (错误节点高亮)。</summary> |
| `string PinId` | 864 | summary>关联的引脚 ID。</summary> |
| `int Line` | 867 | summary>源码行号。</summary> |
| `int Column` | 870 | summary>源码列号。</summary> |
| `string ErrorCode` | 873 | summary>错误代码。</summary> |
| `override string ToString()` | 875 |  |

#### `YamaEngine.ShaderGraph.MaterialVariantManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:890`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 材质变体管理器。管理着色器关键字/静态分支/动态分支, 控制变体数量。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<MaterialKeyword> StaticKeywords` | 895 | summary>静态关键字 (影响变体)。</summary> |
| `List<MaterialKeyword> DynamicKeywords` | 898 | summary>动态关键字 (运行时切换, 不生成新变体)。</summary> |
| `int MaxVariantCount` | 901 | summary>最大变体数量限制。</summary> |
| `MaterialVariantManager(ShaderGraph graph)` | 903 |  |
| `void SetGraph(ShaderGraph graph)` | 908 |  |
| `void AddStaticKeyword(string name, bool defaultValue = false, string description = "")` | 914 | summary>添加静态关键字。</summary> |
| `void AddDynamicKeyword(string name, bool defaultValue = false, string description = "")` | 927 | summary>添加动态关键字。</summary> |
| `int ComputeVariantCount()` | 939 | summary>计算变体总数 (静态关键字的笛卡尔积)。</summary> |
| `List<HashSet<string>> GenerateVariants()` | 949 | summary>生成所有变体的关键字组合。</summary> |
| `HashSet<string> SelectVariant(Dictionary<string, bool> staticSwitchValues)` | 970 | summary>根据静态开关值选择变体。</summary> |
| `void RemoveKeyword(string name)` | 984 | summary>移除关键字。</summary> |

#### `YamaEngine.ShaderGraph.MaterialKeyword`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/MaterialEditorSystem.cs:993`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>材质关键字。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 996 | summary>关键字名称。</summary> |
| `bool DefaultValue` | 999 | summary>默认值。</summary> |
| `bool IsStatic` | 1002 | summary>是否为静态关键字 (影响变体)。</summary> |
| `string Description` | 1005 | summary>描述。</summary> |
| `string Group` | 1008 | summary>所属分组。</summary> |

### 源文件 `YamaEngine/ShaderGraph/ShaderGraphCompiler.cs`

该文件 751 行；下列 10 个类型声明。
文件级 using（9）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.RHI`

#### `YamaEngine.ShaderGraph.ShaderGraphCompileOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCompiler.cs:44`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>着色器图编译选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIShaderModel ShaderModel` | 47 | summary>目标 Shader Model。</summary> |
| `bool Debug` | 50 | summary>是否生成调试信息。</summary> |
| `bool Optimize` | 53 | summary>是否启用优化。</summary> |
| `int OptimizationLevel` | 56 | summary>优化级别 (0-3)。</summary> |
| `bool ConstantFolding` | 59 | summary>是否启用常量折叠。</summary> |
| `bool DeadCodeElimination` | 62 | summary>是否启用死代码消除。</summary> |
| `bool GenerateAllVariants` | 65 | summary>是否生成所有变体。</summary> |
| `HashSet<string>? Keywords` | 68 | summary>启用的关键字 (指定变体)。</summary> |
| `Dictionary<string, string> Defines` | 71 | summary>额外的宏定义。</summary> |
| `bool UseCache` | 74 | summary>是否使用编译缓存。</summary> |
| `int TimeoutMs` | 77 | summary>编译超时 (毫秒, 0=无限)。</summary> |
| `RHIDevice? Device` | 80 | summary>RHI 设备 (提供 CompileShader)。</summary> |
| `string SourceName` | 83 | summary>源文件名 (用于错误报告)。</summary> |

#### `YamaEngine.ShaderGraph.ShaderGraphCompileResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCompiler.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>着色器图编译结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 90 | summary>是否成功。</summary> |
| `string? HLSLSource` | 93 | summary>HLSL 源码。</summary> |
| `RHIShaderBytecode? VertexShader` | 96 | summary>顶点着色器字节码。</summary> |
| `RHIShaderBytecode? PixelShader` | 99 | summary>像素着色器字节码。</summary> |
| `RHIShaderBytecode? ComputeShader` | 102 | summary>计算着色器字节码。</summary> |
| `List<ShaderVariantCompileResult> Variants` | 105 | summary>所有变体的编译结果。</summary> |
| `MaterialStats? Stats` | 108 | summary>编译统计。</summary> |
| `List<MaterialCompileError> Errors` | 111 | summary>编译错误列表。</summary> |
| `ShaderGraphValidationResult? Validation` | 114 | summary>验证结果。</summary> |
| `long ElapsedMs` | 117 | summary>编译耗时 (毫秒)。</summary> |
| `MaterialParameterLayout? ParameterLayout` | 120 | summary>材质参数布局。</summary> |
| `bool CacheHit` | 123 | summary>编译缓存命中 (增量编译)。</summary> |
| `string GetErrorString()` | 126 | summary>合并错误信息为字符串。</summary> |

#### `YamaEngine.ShaderGraph.ShaderVariantCompileResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCompiler.cs:134`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>着色器变体编译结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HashSet<string> Keywords` | 137 | summary>变体关键字组合。</summary> |
| `string VariantHash` | 140 | summary>变体哈希。</summary> |
| `RHIShaderBytecode? VertexShader` | 143 | summary>顶点着色器字节码。</summary> |
| `RHIShaderBytecode? PixelShader` | 146 | summary>像素着色器字节码。</summary> |
| `bool Success` | 149 | summary>是否成功。</summary> |
| `List<MaterialCompileError> Errors` | 152 | summary>错误信息。</summary> |
| `string? HLSLSource` | 155 | summary>HLSL 源码。</summary> |

#### `YamaEngine.ShaderGraph.MaterialParameterLayout`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCompiler.cs:159`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>材质参数布局 (编译后的反射信息)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<MaterialParameterField> ConstantBufferFields` | 162 | summary>常量缓冲区字段。</summary> |
| `List<MaterialTextureResource> Textures` | 165 | summary>纹理资源。</summary> |
| `List<MaterialSamplerInfo> Samplers` | 168 | summary>采样器状态。</summary> |
| `int ConstantBufferSize` | 171 | summary>常量缓冲区总大小 (字节)。</summary> |
| `List<MaterialShaderSignature> VSInputs` | 174 | summary>顶点着色器输入签名。</summary> |
| `List<MaterialShaderSignature> PSOutputs` | 177 | summary>像素着色器输出签名。</summary> |

#### `YamaEngine.ShaderGraph.MaterialParameterField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCompiler.cs:181`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>材质参数字段。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 183 |  |
| `string HlslType` | 184 |  |
| `int Offset` | 185 |  |
| `int Size` | 186 |  |
| `int RegisterSlot` | 187 |  |

#### `YamaEngine.ShaderGraph.MaterialTextureResource`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCompiler.cs:191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>材质纹理资源。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 193 |  |
| `string TextureType` | 194 |  |
| `int RegisterSlot` | 195 |  |
| `int Space` | 196 |  |

#### `YamaEngine.ShaderGraph.MaterialSamplerInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCompiler.cs:200`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>材质采样器信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 202 |  |
| `int RegisterSlot` | 203 |  |

#### `YamaEngine.ShaderGraph.MaterialShaderSignature`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCompiler.cs:207`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>着色器签名元素。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 209 |  |
| `string Semantic` | 210 |  |
| `string HlslType` | 211 |  |
| `int Register` | 212 |  |

#### `YamaEngine.ShaderGraph.CompileProgressEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCompiler.cs:216`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>编译进度事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Progress` | 218 |  |
| `string Status` | 219 |  |
| `int CompletedVariants` | 220 |  |
| `int TotalVariants` | 221 |  |

#### `YamaEngine.ShaderGraph.ShaderGraphCompiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCompiler.cs:233`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 着色器图编译器。实现完整的编译管线: / 验证 -> 拓扑排序 -> 常量折叠 -> 死代码消除 -> HLSL 生成 -> D3D 编译 -> 反射 -> 参数布局。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDevice? Device` | 236 | summary>RHI 设备 (提供 CompileShader)。</summary> |
| `event EventHandler<CompileProgressEventArgs>? ProgressChanged` | 245 | summary>编译进度回调。</summary> |
| `ShaderGraphCompiler(RHIDevice? device = null)` | 248 | summary>构造编译器。</summary> |
| `ShaderGraphCompileResult Compile(ShaderGraph graph, ShaderGraphCompileOptions? options = null)` | 256 | summary>同步编译着色器图。</summary> |
| `async Task<ShaderGraphCompileResult> CompileAsync(` | 338 | summary>异步编译着色器图 (后台线程)。</summary> |
| `async Task<ShaderGraphCompileResult> CompileAllVariantsAsync(` | 350 | summary>异步编译所有变体 (并行)。</summary> |
| `void ClearCache()` | 706 | summary>清除编译缓存。</summary> |
| `void InvalidateCache(string graphHash)` | 713 | summary>从缓存中移除指定图的变体。</summary> |
| `int CachedVariantCount` | 724 | summary>获取缓存中的变体数量。</summary> |

### 源文件 `YamaEngine/ShaderGraph/ShaderGraphCore.cs`

该文件 1446 行；下列 21 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.ShaderGraph.ShaderGraphDataType`

- 类别：`public enum`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 着色器图引脚数据类型。覆盖 HLSL 常用标量/向量/矩阵/纹理/采样器类型。 / 类型兼容性规则:

#### `YamaEngine.ShaderGraph.ShaderGraphPinDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>引脚方向。</summary>

#### `YamaEngine.ShaderGraph.ShaderGraphTarget`

- 类别：`public enum`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 着色器图目标平台/渲染路径。决定生成的 HLSL 结构与主输出节点。 / /summary>

#### `YamaEngine.ShaderGraph.ShaderGraphPrecision`

- 类别：`public enum`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:125`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>着色器精度。影响生成 HLSL 中的标量/向量类型前缀。</summary>

#### `YamaEngine.ShaderGraph.ShaderGraphBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:136`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>材质混合模式。</summary>

#### `YamaEngine.ShaderGraph.ShaderGraphShadingModel`

- 类别：`public enum`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:153`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>着色模型 (决定 BRDF 计算)。</summary>

#### `YamaEngine.ShaderGraph.ShaderGraphPin`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:183`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 着色器图引脚。定义节点的一个输入或输出端口。 / 输入引脚最多接受一条连接; 输出引脚可扇出到多个输入引脚。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 186 | summary>引脚唯一标识 (节点内唯一)。</summary> |
| `string Name` | 189 | summary>引脚显示名称 (如 "BaseColor", "UV", "Result")。</summary> |
| `ShaderGraphPinDirection Direction` | 192 | summary>引脚方向。</summary> |
| `ShaderGraphDataType DataType` | 195 | summary>引脚数据类型。</summary> |
| `Vector4 DefaultValue` | 198 | summary>浮点/向量默认值 (统一存储为 Vector4)。</summary> |
| `int IntDefaultValue` | 201 | summary>整数默认值 (Int/UInt 类型)。</summary> |
| `bool BoolDefaultValue` | 204 | summary>布尔默认值 (Bool 类型)。</summary> |
| `string StringDefaultValue` | 207 | summary>字符串默认值 (纹理路径/采样器名称)。</summary> |
| `bool Required` | 210 | summary>是否为必需连接 (未连接时编译报错)。</summary> |
| `float SliderMin` | 213 | summary>滑块范围下限。</summary> |
| `float SliderMax` | 216 | summary>滑块范围上限。</summary> |
| `ShaderGraphConnection? Connection` | 219 | summary>当前连接到此引脚的连接 (输入引脚最多一条)。</summary> |
| `NodePreviewData? Preview` | 222 | summary>引脚预览数据。</summary> |
| `string HlslType` | 225 | summary>获取 HLSL 类型字符串。</summary> |
| `string DefaultHlslLiteral` | 228 | summary>获取默认值的 HLSL 字面量。</summary> |
| `static string DataTypeToHlsl(ShaderGraphDataType type)` | 243 | summary>数据类型 -> HLSL 类型字符串。</summary> |
| `static int GetDimension(ShaderGraphDataType type)` | 263 | summary>获取数据类型维度 (标量=1, 向量=分量数, 其他=0)。</summary> |
| `static bool AreTypesCompatible(ShaderGraphDataType source, ShaderGraphDataType target)` | 279 | summary> |
| `static bool IsTextureType(ShaderGraphDataType type)` | 305 | summary>是否为纹理类型。</summary> |

#### `YamaEngine.ShaderGraph.ShaderGraphConnection`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:318`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 着色器图连接: 从源节点的输出引脚到目标节点的输入引脚。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 321 | summary>连接唯一标识。</summary> |
| `string SourceNodeId` | 324 | summary>源节点 ID。</summary> |
| `string SourcePinId` | 327 | summary>源引脚 ID。</summary> |
| `string TargetNodeId` | 330 | summary>目标节点 ID。</summary> |
| `string TargetPinId` | 333 | summary>目标引脚 ID。</summary> |
| `bool Enabled` | 336 | summary>连接是否启用。</summary> |

#### `YamaEngine.ShaderGraph.NodePreviewData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:346`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 节点预览数据。携带节点输出值的可视化缩略图, 用于编辑器实时反馈。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NodePreviewMode Mode` | 349 | summary>预览模式。</summary> |
| `float ScalarValue` | 352 | summary>标量预览值。</summary> |
| `Vector4 VectorValue` | 355 | summary>向量/颜色预览值。</summary> |
| `string? TextureThumbnailPath` | 358 | summary>纹理缩略图路径。</summary> |
| `float[]? ChartData` | 361 | summary>迷你图表数据 (最多 64 采样点)。</summary> |
| `bool Dirty` | 364 | summary>预览是否过期。</summary> |
| `static NodePreviewData Empty` | 366 |  |
| `static NodePreviewData FromScalar(float v)` | 368 |  |
| `static NodePreviewData FromColor(Vector4 c)` | 375 |  |
| `static NodePreviewData FromTexture(string path)` | 381 |  |
| `static NodePreviewData FromChart(float[] data)` | 387 |  |

#### `YamaEngine.ShaderGraph.NodePreviewMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:395`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>节点预览显示模式。</summary>

#### `YamaEngine.ShaderGraph.NodeCodegenContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:412`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 节点代码生成上下文。在 HLSL 代码生成阶段传递给每个节点, / 提供输入引脚的已求值表达式, 并收集节点输出的表达式与附加声明/语句。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderGraph Graph` | 415 | summary>所属着色器图。</summary> |
| `ShaderGraphNode Node` | 418 | summary>当前节点。</summary> |
| `ShaderGraphPrecision Precision` | 421 | summary>精度。</summary> |
| `HashSet<string> Keywords` | 424 | summary>启用的着色器关键字 (用于变体)。</summary> |
| `List<string> Declarations` | 427 | summary>附加的全局声明 (纹理/SamplerState/cbuffer 字段)。</summary> |
| `List<string> Statements` | 430 | summary>当前节点需要额外发出的语句 (在输出变量赋值之前)。</summary> |
| `NodeCodegenContext(ShaderGraph graph, ShaderGraphNode node)` | 438 |  |
| `void SetInput(string pinName, string expr)` | 445 | summary>设置输入引脚表达式。</summary> |
| `string GetInput(string pinName)` | 450 | summary> |
| `ShaderGraphPin? GetInputPinObj(string pinName)` | 459 | summary>获取输入引脚 (可能为 null)。</summary> |
| `bool TryGetInputFloat(string pinName, out float value)` | 462 | summary>尝试获取输入引脚的常量浮点值 (用于常量折叠)。</summary> |
| `void SetOutput(string pinName, string expr)` | 488 | summary>设置输出引脚表达式。</summary> |
| `string? GetOutput(string pinName)` | 491 | summary>获取输出引脚表达式。</summary> |
| `IEnumerable<string> GetOutputNames()` | 495 | summary>获取所有已设置的输出引脚名称。</summary> |
| `void Emit(string statement)` | 498 | summary>发出附加语句。</summary> |
| `void EmitDeclaration(string decl)` | 501 | summary>发出全局声明。</summary> |
| `string PrecisionPrefix` | 508 | summary>精度前缀 (half/float/double)。</summary> |
| `string TypeOf(ShaderGraphDataType type)` | 517 | summary>获取类型的精度化 HLSL 类型字符串。</summary> |

#### `YamaEngine.ShaderGraph.ShaderGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:545`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：32
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 着色器图节点基类。节点是着色器图的基本运算单元。 / 派生类通过重写 GenerateCode 实现节点 -> HLSL 代码生成。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 548 | summary>节点唯一标识。</summary> |
| `string NodeType` | 551 | summary>节点类型名称 (如 "Add", "TextureSample", "PBRMaster")。</summary> |
| `string Title` | 554 | summary>节点标题 (编辑器显示)。</summary> |
| `string Description` | 557 | summary>节点描述 (tooltip)。</summary> |
| `Vector2 Position` | 560 | summary>节点在画布上的位置。</summary> |
| `Vector2 Size` | 563 | summary>节点大小。</summary> |
| `bool Enabled` | 566 | summary>节点是否启用。</summary> |
| `bool Collapsed` | 569 | summary>节点是否折叠。</summary> |
| `string ColorTag` | 572 | summary>颜色标签。</summary> |
| `List<ShaderGraphPin> InputPins` | 575 | summary>输入引脚列表。</summary> |
| `List<ShaderGraphPin> OutputPins` | 578 | summary>输出引脚列表。</summary> |
| `NodePreviewData NodePreview` | 581 | summary>节点预览。</summary> |
| `Dictionary<string, object> Metadata` | 584 | summary>自定义元数据。</summary> |
| `string Comment` | 587 | summary>注释文本。</summary> |
| `ShaderGraphPin AddInput(string name, ShaderGraphDataType dataType,` | 592 | summary>添加输入引脚。</summary> |
| `ShaderGraphPin AddOutput(string name, ShaderGraphDataType dataType,` | 609 | summary>添加输出引脚。</summary> |
| `ShaderGraphPin? GetInputPin(string name)` | 625 | summary>按名称查找输入引脚。</summary> |
| `ShaderGraphPin? GetOutputPin(string name)` | 629 | summary>按名称查找输出引脚。</summary> |
| `ShaderGraphPin? FindPinById(string pinId)` | 633 | summary>按 ID 查找引脚。</summary> |
| `float GetFloatMeta(string key, float def = 0f)` | 639 |  |
| `void SetFloatMeta(string key, float v)` | 641 |  |
| `Vector4 GetVectorMeta(string key, Vector4 def = default)` | 642 |  |
| `void SetVectorMeta(string key, Vector4 v)` | 644 |  |
| `string GetStringMeta(string key, string def = "")` | 645 |  |
| `void SetStringMeta(string key, string v)` | 647 |  |
| `bool GetBoolMeta(string key, bool def = false)` | 648 |  |
| `void SetBoolMeta(string key, bool v)` | 650 |  |
| `int GetIntMeta(string key, int def = 0)` | 651 |  |
| `void SetIntMeta(string key, int v)` | 653 |  |
| `virtual void GenerateCode(NodeCodegenContext ctx)` | 661 | summary> |
| `virtual NodePreviewData ComputePreview()` | 675 | summary> |
| `virtual bool IsMasterNode` | 681 | summary>节点是否为输出/主节点 (图的终点)。</summary> |

#### `YamaEngine.ShaderGraph.ShaderPropertyType`

- 类别：`public enum`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:689`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>着色器图属性类型。</summary>

#### `YamaEngine.ShaderGraph.ShaderProperty`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:715`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 着色器图属性。定义材质图中可由外部设置的参数。 / 属性在编译后写入 cbuffer, 运行时通过 RHI 更新。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 718 | summary>属性唯一标识。</summary> |
| `string Name` | 721 | summary>属性名称 (cbuffer 字段名, 合法 HLSL 标识符)。</summary> |
| `string DisplayName` | 724 | summary>显示名称 (编辑器中)。</summary> |
| `string Tooltip` | 727 | summary>工具提示。</summary> |
| `ShaderPropertyType PropertyType` | 730 | summary>属性类型。</summary> |
| `float ScalarValue` | 733 | summary>标量默认值。</summary> |
| `Vector4 VectorValue` | 736 | summary>向量/颜色默认值。</summary> |
| `string TexturePath` | 739 | summary>纹理资源路径。</summary> |
| `bool BoolValue` | 742 | summary>布尔默认值。</summary> |
| `int IntValue` | 745 | summary>整数默认值。</summary> |
| `float MinValue` | 748 | summary>范围下限。</summary> |
| `float MaxValue` | 751 | summary>范围上限。</summary> |
| `bool UseRange` | 754 | summary>是否使用范围 (滑块)。</summary> |
| `string Group` | 757 | summary>所属分组。</summary> |
| `int SortOrder` | 760 | summary>排序索引。</summary> |
| `bool Visible` | 763 | summary>是否可见。</summary> |
| `ShaderGraphDataType ToPinType()` | 766 | summary>对应的引脚数据类型。</summary> |
| `string HlslType` | 781 | summary>HLSL 类型字符串。</summary> |
| `string HlslDefaultValue` | 796 | summary>HLSL 默认值字面量。</summary> |
| `bool IsTexture` | 808 | summary>是否为纹理类属性。</summary> |

#### `YamaEngine.ShaderGraph.ShaderSubGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:821`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 着色器子图。可嵌套复用的着色器图片段, 通过参数节点接收输入, / 通过输出节点返回结果。子图在编译时内联展开。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Guid` | 824 | summary>子图唯一标识 (GUID)。</summary> |
| `string Name` | 827 | summary>子图名称。</summary> |
| `string Description` | 830 | summary>子图描述。</summary> |
| `string FilePath` | 833 | summary>子图文件路径 (相对/绝对)。</summary> |
| `List<ShaderSubGraphParameter> Parameters` | 836 | summary>子图输入参数定义 (参数名 -> 类型)。</summary> |
| `List<ShaderSubGraphOutput> Outputs` | 839 | summary>子图输出定义。</summary> |
| `ShaderGraph? Graph` | 842 | summary>子图内部的着色器图 (展开后使用)。</summary> |
| `bool IsLoaded` | 845 | summary>是否已加载。</summary> |

#### `YamaEngine.ShaderGraph.ShaderSubGraphParameter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:849`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>子图参数定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 851 |  |
| `ShaderGraphDataType DataType` | 852 |  |
| `Vector4 DefaultValue` | 853 |  |
| `string Description` | 854 |  |

#### `YamaEngine.ShaderGraph.ShaderSubGraphOutput`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:858`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>子图输出定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 860 |  |
| `ShaderGraphDataType DataType` | 861 |  |
| `string Description` | 862 |  |

#### `YamaEngine.ShaderGraph.ValidationErrorLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:870`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>验证错误严重级别。</summary>

#### `YamaEngine.ShaderGraph.ValidationError`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:878`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>验证错误信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ValidationErrorLevel Level` | 880 |  |
| `string NodeId` | 881 |  |
| `string PinId` | 882 |  |
| `string Message` | 883 |  |
| `int Line` | 884 |  |
| `override string ToString()` | 886 |  |

#### `YamaEngine.ShaderGraph.ShaderGraphValidationResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:891`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>图验证结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsValid` | 893 |  |
| `List<ValidationError> Errors` | 894 |  |
| `void AddError(string nodeId, string message, string pinId = "")` | 896 |  |
| `void AddWarning(string nodeId, string message, string pinId = "")` | 905 |  |
| `void AddInfo(string nodeId, string message)` | 914 |  |

#### `YamaEngine.ShaderGraph.ShaderGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphCore.cs:931`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：36
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 着色器图。包含节点、连接、属性、子图、输出节点和目标平台设置。 / 提供图验证、拓扑排序、预览渲染等核心功能。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Guid` | 934 | summary>图唯一标识。</summary> |
| `string Name` | 937 | summary>图名称。</summary> |
| `string Description` | 940 | summary>图描述。</summary> |
| `ShaderGraphTarget Target` | 943 | summary>目标平台。</summary> |
| `ShaderGraphPrecision Precision` | 946 | summary>精度。</summary> |
| `ShaderGraphBlendMode BlendMode` | 949 | summary>混合模式。</summary> |
| `ShaderGraphShadingModel ShadingModel` | 952 | summary>着色模型。</summary> |
| `bool DoubleSided` | 955 | summary>是否双面渲染。</summary> |
| `bool Wireframe` | 958 | summary>是否开启线框模式。</summary> |
| `float AlphaCutoff` | 961 | summary>Alpha 截断阈值 (BlendMode == Masked)。</summary> |
| `List<ShaderGraphNode> Nodes` | 964 | summary>节点列表。</summary> |
| `List<ShaderGraphConnection> Connections` | 967 | summary>连接列表。</summary> |
| `List<ShaderProperty> Properties` | 970 | summary>属性列表。</summary> |
| `List<ShaderSubGraph> SubGraphs` | 973 | summary>子图引用列表。</summary> |
| `List<string> Keywords` | 976 | summary>着色器关键字 (用于变体生成)。</summary> |
| `string? OutputNodeId` | 979 | summary>输出节点 ID (图的终点)。</summary> |
| `void AddNode(ShaderGraphNode node)` | 984 | summary>添加节点。</summary> |
| `bool RemoveNode(string nodeId)` | 995 | summary>移除节点 (同时移除相关连接)。</summary> |
| `ShaderGraphNode? GetNode(string nodeId)` | 1008 | summary>按 ID 查找节点。</summary> |
| `T? GetNode<T>() where T : ShaderGraphNode` | 1012 | summary>按类型查找节点。</summary> |
| `ShaderGraphNode? GetOutputNode()` | 1016 | summary>获取主输出节点。</summary> |
| `ShaderGraphConnection? Connect(` | 1020 | summary>添加连接 (自动校验类型兼容性)。</summary> |
| `bool Disconnect(string connectionId)` | 1059 | summary>断开连接。</summary> |
| `ShaderGraphConnection? GetConnectionToInput(string nodeId, string pinId)` | 1069 | summary>获取连接到指定输入引脚的连接。</summary> |
| `IEnumerable<ShaderGraphConnection> GetConnectionsFromOutput(string nodeId, string pinId)` | 1073 | summary>获取从指定输出引脚出发的所有连接。</summary> |
| `void AddProperty(ShaderProperty prop)` | 1079 | summary>添加属性。</summary> |
| `ShaderProperty? GetProperty(string name)` | 1088 | summary>按名称查找属性。</summary> |
| `void AddSubGraph(ShaderSubGraph sub)` | 1094 | summary>添加子图引用。</summary> |
| `ShaderGraphValidationResult Validate()` | 1105 | summary> |
| `bool HasCycle()` | 1189 | summary>检测图中是否存在循环 (基于连接的图)。</summary> |
| `List<ShaderGraphNode> GetReachableNodes(string startNodeId)` | 1228 | summary>获取从指定节点出发可达的所有上游节点 (含自身)。</summary> |
| `List<ShaderGraphNode> TopologicalSort()` | 1258 | summary> |
| `List<ShaderGraphNode> GetEvaluationOrder()` | 1300 | summary> |
| `void UpdatePreviews()` | 1308 | summary> |
| `ShaderGraph Clone()` | 1325 | summary>创建图的深拷贝 (用于子图内联展开)。</summary> |
| `void SetOutputNode(ShaderGraphNode node)` | 1440 | summary>设置输出节点。</summary> |

### 源文件 `YamaEngine/ShaderGraph/ShaderGraphSerializer.cs`

该文件 783 行；下列 8 个类型声明。
文件级 using（10）：`System`, `System.Collections.Generic`, `System.IO`, `System.IO.Compression`, `System.Linq`, `System.Numerics`, `System.Text`, `System.Text.Json`, `System.Text.Json.Serialization`, `YamaEngine.Rendering`

#### `YamaEngine.ShaderGraph.ShaderGraphVersion`

- 类别：`public static class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphSerializer.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>着色器图序列化格式版本。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int Current = 3` | 55 | summary>当前版本号。</summary> |
| `const int Minimum = 1` | 58 | summary>支持的最低版本号。</summary> |
| `static readonly int[] SupportedVersions =` | 61 | summary>版本历史。</summary> |

#### `YamaEngine.ShaderGraph.ShaderGraphData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphSerializer.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>着色器图序列化根对象。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 71 |  |
| `string Guid` | 72 |  |
| `string Name` | 73 |  |
| `string Description` | 74 |  |
| `string Target` | 75 |  |
| `string Precision` | 76 |  |
| `string BlendMode` | 77 |  |
| `string ShadingModel` | 78 |  |
| `bool DoubleSided` | 79 |  |
| `bool Wireframe` | 80 |  |
| `float AlphaCutoff` | 81 |  |
| `List<NodeData> Nodes` | 82 |  |
| `List<ConnectionData> Connections` | 83 |  |
| `List<PropertyData> Properties` | 84 |  |
| `List<SubGraphRefData> SubGraphs` | 85 |  |
| `List<string> Keywords` | 86 |  |
| `string? OutputNodeId` | 87 |  |

#### `YamaEngine.ShaderGraph.NodeData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphSerializer.cs:91`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>节点序列化数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 93 |  |
| `string Type` | 94 |  |
| `string Title` | 95 |  |
| `string Description` | 96 |  |
| `float PosX` | 97 |  |
| `float PosY` | 98 |  |
| `float SizeX` | 99 |  |
| `float SizeY` | 100 |  |
| `bool Enabled` | 101 |  |
| `bool Collapsed` | 102 |  |
| `string ColorTag` | 103 |  |
| `string Comment` | 104 |  |
| `List<PinData> InputPins` | 105 |  |
| `List<PinData> OutputPins` | 106 |  |
| `Dictionary<string, JsonElement> Metadata` | 107 |  |

#### `YamaEngine.ShaderGraph.PinData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphSerializer.cs:111`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>引脚序列化数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 113 |  |
| `string Name` | 114 |  |
| `string DataType` | 115 |  |
| `float DefX` | 116 |  |
| `float DefY` | 117 |  |
| `float DefZ` | 118 |  |
| `float DefW` | 119 |  |
| `int IntDefault` | 120 |  |
| `bool BoolDefault` | 121 |  |
| `string StringDefault` | 122 |  |
| `bool Required` | 123 |  |
| `float SliderMin` | 124 |  |
| `float SliderMax` | 125 |  |

#### `YamaEngine.ShaderGraph.ConnectionData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphSerializer.cs:129`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>连接序列化数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 131 |  |
| `string SourceNodeId` | 132 |  |
| `string SourcePinId` | 133 |  |
| `string TargetNodeId` | 134 |  |
| `string TargetPinId` | 135 |  |
| `bool Enabled` | 136 |  |

#### `YamaEngine.ShaderGraph.PropertyData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphSerializer.cs:140`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>属性序列化数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 142 |  |
| `string Name` | 143 |  |
| `string DisplayName` | 144 |  |
| `string Tooltip` | 145 |  |
| `string PropertyType` | 146 |  |
| `float ScalarValue` | 147 |  |
| `float VecX` | 148 |  |
| `float VecY` | 149 |  |
| `float VecZ` | 150 |  |
| `float VecW` | 151 |  |
| `string TexturePath` | 152 |  |
| `string TextureGuid` | 153 |  |
| `bool BoolValue` | 154 |  |
| `int IntValue` | 155 |  |
| `float MinValue` | 156 |  |
| `float MaxValue` | 157 |  |
| `bool UseRange` | 158 |  |
| `string Group` | 159 |  |
| `int SortOrder` | 160 |  |
| `bool Visible` | 161 |  |

#### `YamaEngine.ShaderGraph.SubGraphRefData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphSerializer.cs:165`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>子图引用序列化数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Guid` | 167 |  |
| `string Name` | 168 |  |
| `string Description` | 169 |  |
| `string FilePath` | 170 |  |
| `string ReferenceType` | 171 |  |

#### `YamaEngine.ShaderGraph.ShaderGraphSerializer`

- 类别：`public static class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderGraphSerializer.cs:181`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 着色器图序列化器。负责图 <-> JSON 的转换, 支持版本迁移与压缩。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string ToJson(ShaderGraph graph, bool indented = true)` | 194 | summary>将着色器图序列化为 JSON 字符串。</summary> |
| `static void ToFile(ShaderGraph graph, string path, bool compress = false)` | 204 | summary>将着色器图序列化到文件 (.shgraph)。</summary> |
| `static ShaderGraph FromJson(string json)` | 223 | summary>从 JSON 字符串反序列化着色器图。</summary> |
| `static ShaderGraph FromFile(string path)` | 235 | summary>从文件反序列化着色器图 (.shgraph)。</summary> |
| `static string ResolveSubGraphPath(string referencePath, string baseDirectory,` | 601 | summary>解析子图引用路径 (相对/绝对/GUID)。</summary> |
| `static string EmbedTextureAsBase64(string texturePath)` | 631 | summary>将纹理引用序列化为 Base64 内嵌数据。</summary> |
| `static byte[] ExtractTextureFromBase64(string base64)` | 639 | summary>从 Base64 内嵌数据提取纹理。</summary> |
| `static void ExportShGraph(ShaderGraph graph, string path, bool compress = false)` | 649 | summary>导出为 .shgraph JSON 文件。</summary> |
| `static void ExportHLSL(ShaderGraph graph, string path, HLSLGenerateOptions? options = null)` | 655 | summary>导出为 .hlsl 文件 (直接编译为 HLSL 源码)。</summary> |
| `static void ExportCSharpScript(ShaderGraph graph, string path, string className = "GeneratedMaterial")` | 664 | summary>导出为 .cs 脚本化材质 (生成 C# 代码构建图)。</summary> |
| `static string ExportMaterialInstance(MaterialInstance instance)` | 726 | summary>导出为材质实例 JSON。</summary> |
| `static MaterialInstance ImportMaterialInstance(string json)` | 732 | summary>导入材质实例 JSON。</summary> |
| `static string ComputeHash(ShaderGraph graph)` | 775 | summary>计算图的序列化哈希 (用于缓存)。</summary> |

### 源文件 `YamaEngine/ShaderGraph/ShaderNodeLibrary.cs`

该文件 3228 行；下列 189 个类型声明。
文件级 using（3）：`System`, `System.Linq`, `System.Numerics`

#### `YamaEngine.ShaderGraph.BinaryMathNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:37`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 二元数学运算节点基类。提供 A/B 输入与 Result 输出, / 派生类只需重写 Op(string a, string b) 返回运算表达式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderGraphDataType ResultType` | 39 |  |
| `BinaryMathNode()` | 41 |  |
| `abstract string Op(string a, string b)` | 49 | summary>返回运算表达式。</summary> |
| `override void GenerateCode(NodeCodegenContext ctx)` | 51 |  |

#### `YamaEngine.ShaderGraph.UnaryMathNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:62`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 一元数学运算节点基类。提供 X 输入与 Result 输出。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderGraphDataType ResultType` | 64 |  |
| `UnaryMathNode()` | 66 |  |
| `abstract string Op(string x)` | 72 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 74 |  |

#### `YamaEngine.ShaderGraph.PositionNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:85`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>位置节点 (世界/模型/视图/切线空间)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PositionNode()` | 87 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 94 |  |

#### `YamaEngine.ShaderGraph.NormalNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:110`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>法线节点 (世界/模型/视图/切线空间)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NormalNode()` | 112 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 119 |  |

#### `YamaEngine.ShaderGraph.TangentNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:135`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>切线节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TangentNode()` | 137 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 142 |  |

#### `YamaEngine.ShaderGraph.BitangentNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:147`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>副切线节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BitangentNode()` | 149 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 154 |  |

#### `YamaEngine.ShaderGraph.UVNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:159`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>UV 节点 (UV0/UV1/UV2/UV3)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UVNode()` | 161 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 167 |  |

#### `YamaEngine.ShaderGraph.ColorNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:182`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>常量颜色节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ColorNode()` | 184 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 191 |  |

#### `YamaEngine.ShaderGraph.TimeNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:200`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>时间节点 (时间/正弦时间/余弦时间/帧时间)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TimeNode()` | 202 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 210 |  |

#### `YamaEngine.ShaderGraph.ViewDirectionNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:220`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>视图方向节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ViewDirectionNode()` | 222 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 228 |  |

#### `YamaEngine.ShaderGraph.CameraPositionNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:238`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>摄像机位置节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CameraPositionNode()` | 240 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 245 |  |

#### `YamaEngine.ShaderGraph.ScreenPositionNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:250`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>屏幕位置节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScreenPositionNode()` | 252 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 257 |  |

#### `YamaEngine.ShaderGraph.ScreenUVNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:262`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>屏幕 UV 节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScreenUVNode()` | 264 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 269 |  |

#### `YamaEngine.ShaderGraph.FragCoordNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:274`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>片元坐标节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FragCoordNode()` | 276 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 281 |  |

#### `YamaEngine.ShaderGraph.InstanceIDNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:286`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>实例 ID 节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InstanceIDNode()` | 288 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 293 |  |

#### `YamaEngine.ShaderGraph.VertexIDNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:298`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>顶点 ID 节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VertexIDNode()` | 300 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 305 |  |

#### `YamaEngine.ShaderGraph.CameraDepthTextureNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:310`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>摄像机深度纹理节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CameraDepthTextureNode()` | 312 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 317 |  |

#### `YamaEngine.ShaderGraph.CameraColorTextureNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:325`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>摄像机颜色纹理节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CameraColorTextureNode()` | 327 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 332 |  |

#### `YamaEngine.ShaderGraph.PropertyNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:340`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>属性节点 (引用图属性)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PropertyName` | 342 |  |
| `PropertyNode()` | 344 |  |
| `void BindProperty(ShaderProperty prop)` | 349 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 357 |  |

#### `YamaEngine.ShaderGraph.Texture2DNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:367`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>2D 纹理资产节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Texture2DNode()` | 369 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 376 |  |

#### `YamaEngine.ShaderGraph.TextureCubeNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:386`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>立方体贴图资产节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextureCubeNode()` | 388 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 394 |  |

#### `YamaEngine.ShaderGraph.Texture2DArrayNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:404`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>2D 纹理数组资产节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Texture2DArrayNode()` | 406 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 412 |  |

#### `YamaEngine.ShaderGraph.SamplerStateNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:422`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>采样器状态节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SamplerStateNode()` | 424 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 431 |  |

#### `YamaEngine.ShaderGraph.AddNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:447`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AddNode()` | 449 |  |
| `override string Op(string a, string b)` | 450 |  |

#### `YamaEngine.ShaderGraph.SubtractNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:453`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SubtractNode()` | 455 |  |
| `override string Op(string a, string b)` | 456 |  |

#### `YamaEngine.ShaderGraph.MultiplyNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:459`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MultiplyNode()` | 461 |  |
| `override string Op(string a, string b)` | 462 |  |

#### `YamaEngine.ShaderGraph.DivideNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:465`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DivideNode()` | 467 |  |
| `override string Op(string a, string b)` | 468 |  |

#### `YamaEngine.ShaderGraph.PowerNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:471`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PowerNode()` | 473 |  |
| `override string Op(string a, string b)` | 474 |  |

#### `YamaEngine.ShaderGraph.SquareRootNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:477`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SquareRootNode()` | 479 |  |
| `override string Op(string x)` | 480 |  |

#### `YamaEngine.ShaderGraph.LogNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:483`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LogNode()` | 485 |  |
| `override string Op(string x)` | 486 |  |

#### `YamaEngine.ShaderGraph.ExpNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:489`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ExpNode()` | 491 |  |
| `override string Op(string x)` | 492 |  |

#### `YamaEngine.ShaderGraph.AbsNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:495`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AbsNode()` | 497 |  |
| `override string Op(string x)` | 498 |  |

#### `YamaEngine.ShaderGraph.FloorNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:501`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FloorNode()` | 503 |  |
| `override string Op(string x)` | 504 |  |

#### `YamaEngine.ShaderGraph.CeilingNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:507`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CeilingNode()` | 509 |  |
| `override string Op(string x)` | 510 |  |

#### `YamaEngine.ShaderGraph.RoundNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:513`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RoundNode()` | 515 |  |
| `override string Op(string x)` | 516 |  |

#### `YamaEngine.ShaderGraph.TruncateNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:519`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TruncateNode()` | 521 |  |
| `override string Op(string x)` | 522 |  |

#### `YamaEngine.ShaderGraph.FractionNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:525`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FractionNode()` | 527 |  |
| `override string Op(string x)` | 528 |  |

#### `YamaEngine.ShaderGraph.SineNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:531`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SineNode()` | 533 |  |
| `override string Op(string x)` | 534 |  |

#### `YamaEngine.ShaderGraph.CosineNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:537`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CosineNode()` | 539 |  |
| `override string Op(string x)` | 540 |  |

#### `YamaEngine.ShaderGraph.TanNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:543`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TanNode()` | 545 |  |
| `override string Op(string x)` | 546 |  |

#### `YamaEngine.ShaderGraph.ArcSineNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:549`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ArcSineNode()` | 551 |  |
| `override string Op(string x)` | 552 |  |

#### `YamaEngine.ShaderGraph.ArcCosineNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:555`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ArcCosineNode()` | 557 |  |
| `override string Op(string x)` | 558 |  |

#### `YamaEngine.ShaderGraph.ArcTangentNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:561`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ArcTangentNode()` | 563 |  |
| `override string Op(string x)` | 564 |  |

#### `YamaEngine.ShaderGraph.ArcTangent2Node`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:567`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ArcTangent2Node()` | 569 |  |
| `override string Op(string a, string b)` | 570 |  |

#### `YamaEngine.ShaderGraph.MinNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:573`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MinNode()` | 575 |  |
| `override string Op(string a, string b)` | 576 |  |

#### `YamaEngine.ShaderGraph.MaxNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:579`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MaxNode()` | 581 |  |
| `override string Op(string a, string b)` | 582 |  |

#### `YamaEngine.ShaderGraph.ClampNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:586`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>钳制节点 (Clamp(Min, Max))。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ClampNode()` | 588 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 596 |  |

#### `YamaEngine.ShaderGraph.SaturateNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:600`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SaturateNode()` | 602 |  |
| `override string Op(string x)` | 603 |  |

#### `YamaEngine.ShaderGraph.LerpNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:607`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>线性插值节点 (Lerp(A, B, T))。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LerpNode()` | 609 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 617 |  |

#### `YamaEngine.ShaderGraph.InverseLerpNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:622`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>反线性插值节点 (InverseLerp(A, B, T) = (T-A)/(B-A))。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InverseLerpNode()` | 624 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 632 |  |

#### `YamaEngine.ShaderGraph.SmoothstepNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:637`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>平滑阶梯节点 (Smoothstep(Min, Max, X))。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SmoothstepNode()` | 639 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 647 |  |

#### `YamaEngine.ShaderGraph.StepNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:651`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StepNode()` | 653 |  |
| `override string Op(string a, string b)` | 654 |  |

#### `YamaEngine.ShaderGraph.ModuloNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:657`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ModuloNode()` | 659 |  |
| `override string Op(string a, string b)` | 660 |  |

#### `YamaEngine.ShaderGraph.FmodNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:663`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FmodNode()` | 665 |  |
| `override string Op(string a, string b)` | 666 |  |

#### `YamaEngine.ShaderGraph.FwidthNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:669`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FwidthNode()` | 671 |  |
| `override string Op(string x)` | 672 |  |

#### `YamaEngine.ShaderGraph.DDXNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:675`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DDXNode()` | 677 |  |
| `override string Op(string x)` | 678 |  |

#### `YamaEngine.ShaderGraph.DDYNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:681`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DDYNode()` | 683 |  |
| `override string Op(string x)` | 684 |  |

#### `YamaEngine.ShaderGraph.DeterminantNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:687`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DeterminantNode()` | 689 |  |
| `override string Op(string x)` | 695 |  |

#### `YamaEngine.ShaderGraph.TransposeNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:698`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TransposeNode()` | 700 |  |
| `override string Op(string x)` | 706 |  |

#### `YamaEngine.ShaderGraph.InverseMatrixNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:709`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InverseMatrixNode()` | 711 |  |
| `override string Op(string x)` | 717 |  |

#### `YamaEngine.ShaderGraph.NormalizeNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:720`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NormalizeNode()` | 722 |  |
| `override string Op(string x)` | 728 |  |

#### `YamaEngine.ShaderGraph.LengthNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:731`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LengthNode()` | 733 |  |
| `override string Op(string x)` | 739 |  |

#### `YamaEngine.ShaderGraph.DistanceNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:742`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DistanceNode()` | 744 |  |
| `override string Op(string a, string b)` | 751 |  |

#### `YamaEngine.ShaderGraph.DotProductNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:754`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DotProductNode()` | 756 |  |
| `override string Op(string a, string b)` | 763 |  |

#### `YamaEngine.ShaderGraph.CrossProductNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:766`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CrossProductNode()` | 768 |  |
| `override string Op(string a, string b)` | 775 |  |

#### `YamaEngine.ShaderGraph.ReflectNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:778`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReflectNode()` | 780 |  |
| `override string Op(string a, string b)` | 787 |  |

#### `YamaEngine.ShaderGraph.RefractNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:790`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RefractNode()` | 792 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 800 |  |

#### `YamaEngine.ShaderGraph.ProjectNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:804`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProjectNode()` | 806 |  |
| `override string Op(string a, string b)` | 813 |  |

#### `YamaEngine.ShaderGraph.UnprojectNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:817`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UnprojectNode()` | 819 |  |
| `override string Op(string a, string b)` | 826 |  |

#### `YamaEngine.ShaderGraph.FaceForwardNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:830`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FaceForwardNode()` | 832 |  |
| `override string Op(string a, string b)` | 839 |  |

#### `YamaEngine.ShaderGraph.NegateNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:842`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NegateNode()` | 844 |  |
| `override string Op(string x)` | 845 |  |

#### `YamaEngine.ShaderGraph.OneMinusNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:848`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OneMinusNode()` | 850 |  |
| `override string Op(string x)` | 851 |  |

#### `YamaEngine.ShaderGraph.ReciprocalNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:854`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReciprocalNode()` | 856 |  |
| `override string Op(string x)` | 857 |  |

#### `YamaEngine.ShaderGraph.RemainderNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:860`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RemainderNode()` | 862 |  |
| `override string Op(string a, string b)` | 863 |  |

#### `YamaEngine.ShaderGraph.MapRangeNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:867`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>范围映射节点 (输入范围 -> 输出范围)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MapRangeNode()` | 869 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 880 |  |

#### `YamaEngine.ShaderGraph.RandomRangeNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:891`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>随机范围节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RandomRangeNode()` | 893 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 901 |  |

#### `YamaEngine.ShaderGraph.NoiseNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:907`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>通用噪声节点 (Perlin/Simplex/WhiteNoise/ValueNoise)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NoiseNode()` | 909 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 917 |  |

#### `YamaEngine.ShaderGraph.MakeVector2Node`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:938`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MakeVector2Node()` | 940 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 947 |  |

#### `YamaEngine.ShaderGraph.MakeVector3Node`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:951`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MakeVector3Node()` | 953 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 961 |  |

#### `YamaEngine.ShaderGraph.MakeVector4Node`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:965`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MakeVector4Node()` | 967 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 976 |  |

#### `YamaEngine.ShaderGraph.MakeMatrixNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:980`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MakeMatrixNode()` | 982 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 989 |  |

#### `YamaEngine.ShaderGraph.BreakVector2Node`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:994`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BreakVector2Node()` | 996 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1003 |  |

#### `YamaEngine.ShaderGraph.BreakVector3Node`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1011`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BreakVector3Node()` | 1013 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1021 |  |

#### `YamaEngine.ShaderGraph.BreakVector4Node`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1030`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BreakVector4Node()` | 1032 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1041 |  |

#### `YamaEngine.ShaderGraph.BreakMatrixNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1051`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BreakMatrixNode()` | 1053 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1060 |  |

#### `YamaEngine.ShaderGraph.SwizzleNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1071`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>Swizzle 节点 (分量重排)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SwizzleNode()` | 1073 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1080 |  |

#### `YamaEngine.ShaderGraph.CombineNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1100`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>合并节点 (Combine 多个分量)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CombineNode()` | 1102 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1111 |  |

#### `YamaEngine.ShaderGraph.SplitNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1116`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>拆分节点 (Split RGBA)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SplitNode()` | 1118 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1127 |  |

#### `YamaEngine.ShaderGraph.RotateNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1138`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>旋转节点 (通用)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RotateNode()` | 1140 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1148 |  |

#### `YamaEngine.ShaderGraph.Rotate2DNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1160`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>2D 旋转节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Rotate2DNode()` | 1162 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1169 |  |

#### `YamaEngine.ShaderGraph.Rotate3DNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1179`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>3D 旋转节点 (绕轴旋转)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Rotate3DNode()` | 1181 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1189 |  |

#### `YamaEngine.ShaderGraph.TransformNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1195`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>空间变换节点 (世界<->模型<->视图<->切线<->屏幕)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TransformNode()` | 1197 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1205 |  |

#### `YamaEngine.ShaderGraph.MatrixMultiplyNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1227`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>矩阵乘法节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MatrixMultiplyNode()` | 1229 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1236 |  |

#### `YamaEngine.ShaderGraph.ViewMatrixNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1240`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ViewMatrixNode()` | 1242 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1247 |  |

#### `YamaEngine.ShaderGraph.ProjectionMatrixNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1250`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProjectionMatrixNode()` | 1252 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1257 |  |

#### `YamaEngine.ShaderGraph.ViewProjectionMatrixNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1260`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ViewProjectionMatrixNode()` | 1262 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1267 |  |

#### `YamaEngine.ShaderGraph.WorldMatrixNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1270`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WorldMatrixNode()` | 1272 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1277 |  |

#### `YamaEngine.ShaderGraph.InverseViewMatrixNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1280`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InverseViewMatrixNode()` | 1282 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1287 |  |

#### `YamaEngine.ShaderGraph.TextureSampleNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1295`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>纹理采样节点 (标准/三线性/各向异性)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextureSampleNode()` | 1297 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1309 |  |

#### `YamaEngine.ShaderGraph.TextureSampleLODNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1327`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>指定 LOD 采样节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextureSampleLODNode()` | 1329 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1338 |  |

#### `YamaEngine.ShaderGraph.TextureSampleGradNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1352`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>指定梯度采样节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextureSampleGradNode()` | 1354 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1364 |  |

#### `YamaEngine.ShaderGraph.TextureSampleLevelNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1377`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>指定级别采样节点 (与 LOD 类似, 但支持 mip 级别)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextureSampleLevelNode()` | 1379 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1388 |  |

#### `YamaEngine.ShaderGraph.TextureLoadNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1401`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>直接读取纹素节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextureLoadNode()` | 1403 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1411 |  |

#### `YamaEngine.ShaderGraph.TextureStoreNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1421`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>写入纹素节点 (仅 Compute)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextureStoreNode()` | 1423 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1431 |  |

#### `YamaEngine.ShaderGraph.TextureGatherNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1440`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>Gather 采样节点 (4 个相邻纹素)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextureGatherNode()` | 1442 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1450 |  |

#### `YamaEngine.ShaderGraph.TextureSizeNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1463`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>纹理尺寸节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextureSizeNode()` | 1465 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1473 |  |

#### `YamaEngine.ShaderGraph.TexelSizeNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1484`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>纹素尺寸节点 (1/width, 1/height)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TexelSizeNode()` | 1486 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1492 |  |

#### `YamaEngine.ShaderGraph.MipMapCountNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1503`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>MipMap 数量节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MipMapCountNode()` | 1505 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1511 |  |

#### `YamaEngine.ShaderGraph.TriplanarMappingNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1522`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>三平面映射采样节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TriplanarMappingNode()` | 1524 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1533 |  |

#### `YamaEngine.ShaderGraph.TextureArraySampleNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1547`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>纹理数组采样节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextureArraySampleNode()` | 1549 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1558 |  |

#### `YamaEngine.ShaderGraph.PerlinNoiseNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1575`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PerlinNoiseNode()` | 1577 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1584 |  |

#### `YamaEngine.ShaderGraph.SimplexNoiseNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1588`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SimplexNoiseNode()` | 1590 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1597 |  |

#### `YamaEngine.ShaderGraph.ValueNoiseNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1601`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ValueNoiseNode()` | 1603 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1610 |  |

#### `YamaEngine.ShaderGraph.WorleyNoiseNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1614`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WorleyNoiseNode()` | 1616 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1623 |  |

#### `YamaEngine.ShaderGraph.CellularNoiseNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1627`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CellularNoiseNode()` | 1629 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1637 |  |

#### `YamaEngine.ShaderGraph.VoronoiNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1647`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>Voronoi 节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VoronoiNode()` | 1649 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1657 |  |

#### `YamaEngine.ShaderGraph.GradientNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1667`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>渐变节点 (线性/径向/角度/菱形)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GradientNode()` | 1669 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1676 |  |

#### `YamaEngine.ShaderGraph.CheckerboardNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1693`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>棋盘格节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CheckerboardNode()` | 1695 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1704 |  |

#### `YamaEngine.ShaderGraph.StripeNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1714`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>条纹节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StripeNode()` | 1716 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1724 |  |

#### `YamaEngine.ShaderGraph.GridNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1729`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>网格节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GridNode()` | 1731 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1739 |  |

#### `YamaEngine.ShaderGraph.BrickNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1750`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>砖块节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BrickNode()` | 1752 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1759 |  |

#### `YamaEngine.ShaderGraph.HexagonNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1770`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>六边形节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HexagonNode()` | 1772 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1779 |  |

#### `YamaEngine.ShaderGraph.CircleNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1784`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>圆形节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CircleNode()` | 1786 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1793 |  |

#### `YamaEngine.ShaderGraph.FbmNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1798`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>分形布朗运动节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FbmNode()` | 1800 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1810 |  |

#### `YamaEngine.ShaderGraph.ErosionNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1816`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>侵蚀效果节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ErosionNode()` | 1818 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1826 |  |

#### `YamaEngine.ShaderGraph.CurlNoiseNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1832`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>Curl 噪声节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CurlNoiseNode()` | 1834 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1841 |  |

#### `YamaEngine.ShaderGraph.ColorToGrayscaleNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1849`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ColorToGrayscaleNode()` | 1851 |  |
| `override string Op(string x)` | 1857 |  |

#### `YamaEngine.ShaderGraph.GrayscaleToColorNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1860`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GrayscaleToColorNode()` | 1862 |  |
| `override string Op(string x)` | 1867 |  |

#### `YamaEngine.ShaderGraph.HSVToRGBNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1870`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HSVToRGBNode()` | 1872 |  |
| `override string Op(string x)` | 1878 |  |

#### `YamaEngine.ShaderGraph.RGBToHSVNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1881`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RGBToHSVNode()` | 1883 |  |
| `override string Op(string x)` | 1889 |  |

#### `YamaEngine.ShaderGraph.BlendNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1893`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>颜色混合节点 (多种混合模式)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BlendNode()` | 1895 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1904 |  |

#### `YamaEngine.ShaderGraph.ColorCorrectionNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1931`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>色彩校正节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ColorCorrectionNode()` | 1933 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1945 |  |

#### `YamaEngine.ShaderGraph.ChannelMixerNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1961`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>通道混合节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ChannelMixerNode()` | 1963 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 1972 |  |

#### `YamaEngine.ShaderGraph.InvertColorsNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1980`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InvertColorsNode()` | 1982 |  |
| `override string Op(string x)` | 1988 |  |

#### `YamaEngine.ShaderGraph.PosterizeNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:1992`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>色调分离节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PosterizeNode()` | 1994 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2001 |  |

#### `YamaEngine.ShaderGraph.TintNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2006`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>着色节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TintNode()` | 2008 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2015 |  |

#### `YamaEngine.ShaderGraph.ReplaceColorNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2020`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>替换颜色节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReplaceColorNode()` | 2022 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2031 |  |

#### `YamaEngine.ShaderGraph.SRGBToLinearNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2041`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SRGBToLinearNode()` | 2043 |  |
| `override string Op(string x)` | 2049 |  |

#### `YamaEngine.ShaderGraph.LinearToSRGBNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2052`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LinearToSRGBNode()` | 2054 |  |
| `override string Op(string x)` | 2060 |  |

#### `YamaEngine.ShaderGraph.ACESNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2064`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>ACES 色调映射节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ACESNode()` | 2066 |  |
| `override string Op(string x)` | 2072 |  |

#### `YamaEngine.ShaderGraph.TonemapNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2076`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>色调映射节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TonemapNode()` | 2078 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2086 |  |

#### `YamaEngine.ShaderGraph.AmbientLightNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2108`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AmbientLightNode()` | 2110 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2115 |  |

#### `YamaEngine.ShaderGraph.DirectionalLightNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2119`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DirectionalLightNode()` | 2121 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2127 |  |

#### `YamaEngine.ShaderGraph.PointLightNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2134`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PointLightNode()` | 2136 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2144 |  |

#### `YamaEngine.ShaderGraph.SpotLightNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2157`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SpotLightNode()` | 2159 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2166 |  |

#### `YamaEngine.ShaderGraph.FresnelNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2176`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>菲涅尔节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FresnelNode()` | 2178 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2186 |  |

#### `YamaEngine.ShaderGraph.FresnelEffectNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2191`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>菲涅尔效果节点 (带基础反射率)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FresnelEffectNode()` | 2193 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2202 |  |

#### `YamaEngine.ShaderGraph.ReflectionProbeNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2207`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReflectionProbeNode()` | 2209 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2216 |  |

#### `YamaEngine.ShaderGraph.PlanarReflectionNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2220`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PlanarReflectionNode()` | 2222 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2228 |  |

#### `YamaEngine.ShaderGraph.ReflectionVectorNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2232`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReflectionVectorNode()` | 2234 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2241 |  |

#### `YamaEngine.ShaderGraph.RefractionVectorNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2245`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RefractionVectorNode()` | 2247 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2255 |  |

#### `YamaEngine.ShaderGraph.PBRMasterNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2260`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>PBR 主节点 (Albedo/Metallic/Roughness/Normal/AO/Emission/Alpha)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PBRMasterNode()` | 2262 |  |
| `override bool IsMasterNode` | 2274 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2275 |  |

#### `YamaEngine.ShaderGraph.SubsurfaceScatteringNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2289`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SubsurfaceScatteringNode()` | 2291 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2299 |  |

#### `YamaEngine.ShaderGraph.SheenNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2303`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SheenNode()` | 2305 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2312 |  |

#### `YamaEngine.ShaderGraph.ClearCoatNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2316`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ClearCoatNode()` | 2318 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2326 |  |

#### `YamaEngine.ShaderGraph.AnisotropyNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2330`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnisotropyNode()` | 2332 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2339 |  |

#### `YamaEngine.ShaderGraph.IridescenceNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2343`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IridescenceNode()` | 2345 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2353 |  |

#### `YamaEngine.ShaderGraph.AmbientOcclusionNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2357`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AmbientOcclusionNode()` | 2359 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2365 |  |

#### `YamaEngine.ShaderGraph.UVTransformNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2374`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>UV 变换节点 (平移/旋转/缩放)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UVTransformNode()` | 2376 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2386 |  |

#### `YamaEngine.ShaderGraph.UVTileNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2401`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>UV 分块节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UVTileNode()` | 2403 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2412 |  |

#### `YamaEngine.ShaderGraph.ParallaxMappingNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2426`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>视差映射节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ParallaxMappingNode()` | 2428 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2436 |  |

#### `YamaEngine.ShaderGraph.ParallaxOcclusionMappingNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2447`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>视差遮蔽映射节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ParallaxOcclusionMappingNode()` | 2449 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2458 |  |

#### `YamaEngine.ShaderGraph.TangentToLocalNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2468`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TangentToLocalNode()` | 2470 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2476 |  |

#### `YamaEngine.ShaderGraph.TangentToWorldNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2480`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TangentToWorldNode()` | 2482 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2488 |  |

#### `YamaEngine.ShaderGraph.DepthFadeNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2493`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>深度淡入节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DepthFadeNode()` | 2495 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2501 |  |

#### `YamaEngine.ShaderGraph.DistanceCullNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2511`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>距离剔除节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DistanceCullNode()` | 2513 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2519 |  |

#### `YamaEngine.ShaderGraph.WorldAlignedTextureNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2524`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>世界对齐纹理节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WorldAlignedTextureNode()` | 2526 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2533 |  |

#### `YamaEngine.ShaderGraph.WorldAlignedNormalNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2544`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>世界对齐法线节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WorldAlignedNormalNode()` | 2546 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2552 |  |

#### `YamaEngine.ShaderGraph.PositionBasedNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2562`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>基于位置的节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PositionBasedNode()` | 2564 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2571 |  |

#### `YamaEngine.ShaderGraph.BranchNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2580`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>分支节点 (if/else)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BranchNode()` | 2582 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2590 |  |

#### `YamaEngine.ShaderGraph.SwitchNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2595`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>开关节点 (on Int/Bool/Enum)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SwitchNode()` | 2597 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2607 |  |

#### `YamaEngine.ShaderGraph.CompareNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2624`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>比较节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CompareNode()` | 2626 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2634 |  |

#### `YamaEngine.ShaderGraph.AllNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2653`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AllNode()` | 2655 |  |
| `override string Op(string x)` | 2661 |  |

#### `YamaEngine.ShaderGraph.AnyNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2664`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnyNode()` | 2666 |  |
| `override string Op(string x)` | 2672 |  |

#### `YamaEngine.ShaderGraph.NotNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2675`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NotNode()` | 2677 |  |
| `override string Op(string x)` | 2683 |  |

#### `YamaEngine.ShaderGraph.AndNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2686`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AndNode()` | 2688 |  |
| `override string Op(string a, string b)` | 2695 |  |

#### `YamaEngine.ShaderGraph.OrNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2698`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OrNode()` | 2700 |  |
| `override string Op(string a, string b)` | 2707 |  |

#### `YamaEngine.ShaderGraph.TernaryNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2711`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>三元运算节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TernaryNode()` | 2713 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2721 |  |

#### `YamaEngine.ShaderGraph.PreviewNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2730`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>预览节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PreviewNode()` | 2732 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2738 |  |
| `override NodePreviewData ComputePreview()` | 2740 |  |

#### `YamaEngine.ShaderGraph.CommentNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2747`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>注释节点 (不参与编译)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CommentNode()` | 2749 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2755 |  |

#### `YamaEngine.ShaderGraph.SubGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2762`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>子图调用节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SubGraphGuid` | 2764 |  |
| `ShaderSubGraph? SubGraph` | 2765 |  |
| `SubGraphNode()` | 2767 |  |
| `void Configure(ShaderSubGraph sub)` | 2772 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2790 |  |

#### `YamaEngine.ShaderGraph.CustomFunctionNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2816`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>自定义函数节点 (自定义 HLSL 代码)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CustomFunctionNode()` | 2818 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2826 |  |

#### `YamaEngine.ShaderGraph.CodeNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2845`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>内联代码节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CodeNode()` | 2847 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2854 |  |

#### `YamaEngine.ShaderGraph.FunctionNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2867`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>函数声明节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FunctionNode()` | 2869 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2877 |  |

#### `YamaEngine.ShaderGraph.LoopNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2890`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>循环节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LoopNode()` | 2892 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2900 |  |

#### `YamaEngine.ShaderGraph.ArrayNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2915`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>数组节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ArrayNode()` | 2917 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2924 |  |

#### `YamaEngine.ShaderGraph.GetVarNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2935`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>获取变量节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GetVarNode()` | 2937 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2943 |  |

#### `YamaEngine.ShaderGraph.SetVarNode`

- 类别：`public class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2951`
- 继承/泛型尾缀：`: ShaderGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary>设置变量节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SetVarNode()` | 2953 |  |
| `override void GenerateCode(NodeCodegenContext ctx)` | 2960 |  |

#### `YamaEngine.ShaderGraph.ShaderNodeRegistry`

- 类别：`public static class`
- 声明位置：`YamaEngine/ShaderGraph/ShaderNodeLibrary.cs:2976`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.ShaderGraph`
- 源码注释摘要：summary> / 着色器节点注册表。维护所有可用节点类型的工厂方法, 供编辑器创建节点。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ShaderGraphNode? CreateNode(string nodeType)` | 3207 | summary>按类型名创建节点实例。</summary> |
| `static IEnumerable<string> GetRegisteredTypes()` | 3215 | summary>获取所有已注册节点类型名。</summary> |
| `static string GetCategory(string nodeType)` | 3218 | summary>获取节点分类。</summary> |
| `static IEnumerable<string> GetTypesByCategory(string category)` | 3222 | summary>按分类获取节点类型列表。</summary> |
| `static int Count` | 3226 | summary>已注册节点总数。</summary> |

