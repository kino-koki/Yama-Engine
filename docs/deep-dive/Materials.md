# 深度说明 · Materials

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 8 |
| 类型声明 | 98 |
| 公开/受保护成员 | 697 |
| 源码行数 | 8773 |
| 命名空间 | 2 |
| 外部 using 命名空间 | 15 |
| 平均成员/类型 | 7.11 |

---

## 结构画像

本组共 98 个类型声明，类型形态分布：`class` 57、`enum` 24、`struct` 16、`record` 1。
公开/受保护成员 697 个，平均每个类型 7.11 个。
命名空间分布：`YamaEngine.Materials` 93、`Vortice.D3DCompiler` 5。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Materials/ShaderGraphCompiler.cs` | 1992 | 10 | 81 |
| `YamaEngine/Materials/MaterialEditor.cs` | 1552 | 16 | 121 |
| `YamaEngine/Materials/ShaderGraphSystem.cs` | 1522 | 18 | 153 |
| `YamaEngine/Materials/MaterialGraph.cs` | 1277 | 12 | 77 |
| `YamaEngine/Materials/MaterialSystemReal.cs` | 1095 | 20 | 108 |
| `YamaEngine/Materials/MaterialLayeringSystem.cs` | 996 | 14 | 110 |
| `YamaEngine/Materials/PbrMaterial.cs` | 242 | 3 | 35 |
| `YamaEngine/Materials/VorticeD3DCompilerShim.cs` | 97 | 5 | 12 |

## 行数最高的十个文件

- `YamaEngine/Materials/ShaderGraphCompiler.cs` — 1992 行
- `YamaEngine/Materials/MaterialEditor.cs` — 1552 行
- `YamaEngine/Materials/ShaderGraphSystem.cs` — 1522 行
- `YamaEngine/Materials/MaterialGraph.cs` — 1277 行
- `YamaEngine/Materials/MaterialSystemReal.cs` — 1095 行
- `YamaEngine/Materials/MaterialLayeringSystem.cs` — 996 行
- `YamaEngine/Materials/PbrMaterial.cs` — 242 行
- `YamaEngine/Materials/VorticeD3DCompilerShim.cs` — 97 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 95 |
| `System.Numerics` | 93 |
| `System.IO` | 76 |
| `System.Text` | 76 |
| `System.Text.Json` | 69 |
| `System.Linq` | 56 |
| `YamaEngine.RHI` | 40 |
| `YamaEngine.Assets` | 31 |
| `System.Text.Json.Serialization` | 30 |
| `YamaEngine.Scripting` | 28 |
| `System.Globalization` | 20 |
| `YamaEngine.Rendering` | 16 |
| `System.Runtime.InteropServices` | 14 |
| `YamaEngine.ECS` | 14 |
| `System.Security.Cryptography` | 10 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EntityComponentSystem` | 6 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Materials.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `MaterialBlendMode` | `enum` | 0 | `YamaEngine/Materials/MaterialEditor.cs` | 45 |
| `MaterialShadingModel` | `enum` | 0 | `YamaEngine/Materials/MaterialEditor.cs` | 60 |
| `MaterialProperty` | `enum` | 0 | `YamaEngine/Materials/MaterialEditor.cs` | 79 |
| `NodeCategory` | `enum` | 0 | `YamaEngine/Materials/MaterialEditor.cs` | 100 |
| `EditorNodeType` | `enum` | 0 | `YamaEngine/Materials/MaterialEditor.cs` | 119 |
| `MaterialPin` | `class` | 10 | `YamaEngine/Materials/MaterialEditor.cs` | 184 |
| `MaterialEditorNode` | `class` | 14 | `YamaEngine/Materials/MaterialEditor.cs` | 240 |
| `MaterialConnection` | `class` | 5 | `YamaEngine/Materials/MaterialEditor.cs` | 314 |
| `MaterialFunction` | `class` | 8 | `YamaEngine/Materials/MaterialEditor.cs` | 341 |
| `FunctionParameter` | `class` | 3 | `YamaEngine/Materials/MaterialEditor.cs` | 383 |
| `MaterialParameter` | `class` | 15 | `YamaEngine/Materials/MaterialEditor.cs` | 393 |
| `MaterialInstance` | `class` | 5 | `YamaEngine/Materials/MaterialEditor.cs` | 456 |
| `MaterialEditorGraph` | `class` | 30 | `YamaEngine/Materials/MaterialEditor.cs` | 501 |
| `MaterialKeyword` | `class` | 3 | `YamaEngine/Materials/MaterialEditor.cs` | 1120 |
| `MaterialPreviewRenderer` | `class` | 7 | `YamaEngine/Materials/MaterialEditor.cs` | 1140 |
| `MaterialEditorSystem` | `class` | 21 | `YamaEngine/Materials/MaterialEditor.cs` | 1238 |
| `PinDataType` | `enum` | 0 | `YamaEngine/Materials/MaterialGraph.cs` | 42 |
| `Pin` | `class` | 6 | `YamaEngine/Materials/MaterialGraph.cs` | 57 |
| `MaterialNodeType` | `enum` | 0 | `YamaEngine/Materials/MaterialGraph.cs` | 99 |
| `MaterialNode` | `class` | 17 | `YamaEngine/Materials/MaterialGraph.cs` | 164 |
| `MaterialEdge` | `class` | 5 | `YamaEngine/Materials/MaterialGraph.cs` | 479 |
| `MaterialParameterType` | `enum` | 0 | `YamaEngine/Materials/MaterialGraph.cs` | 504 |
| `MaterialParameterOverride` | `class` | 5 | `YamaEngine/Materials/MaterialGraph.cs` | 529 |
| `MaterialGraph` | `class` | 30 | `YamaEngine/Materials/MaterialGraph.cs` | 547 |
| `ShaderKeyword` | `class` | 3 | `YamaEngine/Materials/MaterialGraph.cs` | 1034 |
| `struct` | `record` | 7 | `YamaEngine/Materials/MaterialGraph.cs` | 1064 |
| `ShaderPreview` | `class` | 1 | `YamaEngine/Materials/MaterialGraph.cs` | 1102 |
| `MaterialPreviewResult` | `class` | 3 | `YamaEngine/Materials/MaterialGraph.cs` | 1271 |
| `LayerBlendMode` | `enum` | 0 | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 35 |
| `VertexColorChannel` | `enum` | 0 | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 52 |
| `MaskDriveMode` | `enum` | 0 | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 55 |
| `MaterialLayerProperties` | `struct` | 9 | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 78 |
| `VertexColorMask` | `class` | 6 | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 119 |
| `MaterialLayer` | `class` | 21 | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 155 |
| `MaterialLayerBlend` | `class` | 7 | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 244 |
| `MaterialLayerStack` | `class` | 13 | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 386 |
| `LayeredMaterial` | `class` | 13 | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 486 |
| `TerrainMaterialLayer` | `class` | 14 | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 643 |
| `LayerShaderConstants` | `struct` | 7 | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 713 |
| `LayeringGlobalConstants` | `struct` | 7 | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 728 |
| `MaterialLayerComponent` | `struct` | 5 | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 748 |
| `MaterialLayerSystem` | `class` | 8 | `YamaEngine/Materials/MaterialLayeringSystem.cs` | 774 |
| `MaterialBlendModeReal` | `enum` | 0 | `YamaEngine/Materials/MaterialSystemReal.cs` | 30 |
| `MaterialRenderPassReal` | `enum` | 0 | `YamaEngine/Materials/MaterialSystemReal.cs` | 41 |
| `MaterialShadingModelReal` | `enum` | 0 | `YamaEngine/Materials/MaterialSystemReal.cs` | 53 |
| `TextureHandleReal` | `struct` | 5 | `YamaEngine/Materials/MaterialSystemReal.cs` | 63 |
| `MaterialNameHash` | `class` | 2 | `YamaEngine/Materials/MaterialSystemReal.cs` | 79 |
| `ScalarParamEntry` | `struct` | 0 | `YamaEngine/Materials/MaterialSystemReal.cs` | 118 |
| `VectorParamEntry` | `struct` | 0 | `YamaEngine/Materials/MaterialSystemReal.cs` | 120 |
| `TextureParamEntry` | `struct` | 0 | `YamaEngine/Materials/MaterialSystemReal.cs` | 122 |
| `MatrixParamEntry` | `struct` | 0 | `YamaEngine/Materials/MaterialSystemReal.cs` | 124 |
| `MaterialParameterCollection` | `class` | 20 | `YamaEngine/Materials/MaterialSystemReal.cs` | 130 |
| `MaterialSortKey` | `struct` | 9 | `YamaEngine/Materials/MaterialSystemReal.cs` | 288 |
| `MaterialReal` | `class` | 25 | `YamaEngine/Materials/MaterialSystemReal.cs` | 322 |
| `ParameterOverride` | `struct` | 6 | `YamaEngine/Materials/MaterialSystemReal.cs` | 421 |
| `MaterialInstanceReal` | `class` | 10 | `YamaEngine/Materials/MaterialSystemReal.cs` | 434 |
| `RenderThreadCommand` | `struct` | 0 | `YamaEngine/Materials/MaterialSystemReal.cs` | 541 |
| `CmdType` | `enum` | 5 | `YamaEngine/Materials/MaterialSystemReal.cs` | 543 |
| `MaterialProxy` | `class` | 9 | `YamaEngine/Materials/MaterialSystemReal.cs` | 554 |
| `MaterialCompileResult` | `struct` | 6 | `YamaEngine/Materials/MaterialSystemReal.cs` | 668 |
| `MaterialCompiler` | `class` | 7 | `YamaEngine/Materials/MaterialSystemReal.cs` | 682 |
| `MaterialParameterSerializer` | `class` | 4 | `YamaEngine/Materials/MaterialSystemReal.cs` | 958 |
| `PbrMaterial` | `class` | 25 | `YamaEngine/Materials/PbrMaterial.cs` | 7 |
| `PbrMaterialConstants` | `struct` | 10 | `YamaEngine/Materials/PbrMaterial.cs` | 112 |
| `PbrBlendMode` | `enum` | 0 | `YamaEngine/Materials/PbrMaterial.cs` | 235 |
| `ShaderTargetLanguage` | `enum` | 0 | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 42 |
| `ShaderCompileOptions` | `class` | 10 | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 49 |
| `ShaderCompileResult` | `class` | 10 | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 66 |
| `ShaderVariantKey` | `struct` | 8 | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 86 |
| `ShaderPermutationBuilder` | `class` | 1 | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 116 |
| `ShaderCacheEntry` | `class` | 9 | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 174 |
| `ShaderCache` | `class` | 6 | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 190 |
| `UvSetManager` | `class` | 7 | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 323 |
| `ShaderIncludeDefineManager` | `class` | 5 | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 407 |
| `ShaderGraphCompiler` | `class` | 25 | `YamaEngine/Materials/ShaderGraphCompiler.cs` | 509 |
| `ShaderGraphPinType` | `enum` | 0 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 51 |
| `ShaderGraphPinDirection` | `enum` | 0 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 90 |
| `ShaderGraphPinDisplayMode` | `enum` | 0 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 101 |
| `ShaderGraphPinPreview` | `class` | 11 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 126 |
| `ShaderGraphPreviewMode` | `enum` | 0 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 182 |
| `ShaderGraphPin` | `class` | 17 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 205 |
| `ShaderGraphConnection` | `class` | 6 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 352 |
| `ShaderGraphNode` | `class` | 29 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 382 |
| `ShaderGraphPropertyType` | `enum` | 0 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 536 |
| `ShaderGraphProperty` | `class` | 15 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 563 |
| `ShaderGraphValidationErrorLevel` | `enum` | 0 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 639 |
| `ShaderGraphValidationError` | `class` | 5 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 652 |
| `ShaderGraph` | `class` | 42 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 686 |
| `ShaderGraphCompileResult` | `class` | 7 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1301 |
| `ShaderGraphStatistics` | `class` | 10 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1328 |
| `ShaderGraphCompilerOptions` | `class` | 8 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1364 |
| `ShaderGraphHlslCompiler` | `class` | 1 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1399 |
| `MetadataJsonConverter` | `class` | 2 | `YamaEngine/Materials/ShaderGraphSystem.cs` | 1447 |
| `Macro` | `struct` | 3 | `YamaEngine/Materials/VorticeD3DCompilerShim.cs` | 21 |
| `CompileFlags` | `enum` | 0 | `YamaEngine/Materials/VorticeD3DCompilerShim.cs` | 34 |
| `CompilationResult` | `class` | 5 | `YamaEngine/Materials/VorticeD3DCompilerShim.cs` | 46 |
| `Blob` | `class` | 3 | `YamaEngine/Materials/VorticeD3DCompilerShim.cs` | 68 |
| `Compiler` | `class` | 1 | `YamaEngine/Materials/VorticeD3DCompilerShim.cs` | 77 |
