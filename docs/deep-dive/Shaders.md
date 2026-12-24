# 深度说明 · Shaders

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 25 |
| 公开/受保护成员 | 212 |
| 源码行数 | 2763 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 10 |
| 平均成员/类型 | 8.48 |

---

## 结构画像

本组共 25 个类型声明，类型形态分布：`class` 21、`struct` 2、`interface` 1、`enum` 1。
公开/受保护成员 212 个，平均每个类型 8.48 个。
命名空间分布：`YamaEngine.Shaders` 25。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 2015 | 21 | 173 |
| `YamaEngine/Shaders/DxcCompiler.cs` | 444 | 2 | 17 |
| `YamaEngine/Shaders/ShaderManager.cs` | 304 | 2 | 22 |

## 行数最高的十个文件

- `YamaEngine/Shaders/ShaderCompilationPipeline.cs` — 2015 行
- `YamaEngine/Shaders/DxcCompiler.cs` — 444 行
- `YamaEngine/Shaders/ShaderManager.cs` — 304 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 25 |
| `System.IO` | 25 |
| `System.Diagnostics` | 23 |
| `System.Runtime.InteropServices` | 23 |
| `System.Text` | 23 |
| `System.Collections.Concurrent` | 23 |
| `System.Linq` | 21 |
| `System.Security.Cryptography` | 21 |
| `YamaEngine.RHI` | 4 |
| `System.Reflection` | 2 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Shaders.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `DxcNative` | `class` | 8 | `YamaEngine/Shaders/DxcCompiler.cs` | 25 |
| `DxcCompiler` | `class` | 9 | `YamaEngine/Shaders/DxcCompiler.cs` | 70 |
| `ShaderCompilationResult` | `class` | 9 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 41 |
| `IShaderCompilerBackend` | `interface` | 0 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 74 |
| `D3DCompilerBackend` | `class` | 6 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 104 |
| `GlslangBackend` | `class` | 0 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 307 |
| `GlslangNative` | `class` | 25 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 325 |
| `SPIRVBackend` | `class` | 6 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 577 |
| `ShaderIncludeResolver` | `class` | 4 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 622 |
| `VariantKey` | `struct` | 8 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 756 |
| `ShaderPermutationDefines` | `class` | 31 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 786 |
| `ShaderVariantManager` | `class` | 10 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 837 |
| `ShaderVariantDefinition` | `class` | 4 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1078 |
| `PermutationAxis` | `class` | 3 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1096 |
| `ShaderCache` | `class` | 17 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1118 |
| `ShaderResourceType` | `enum` | 0 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1334 |
| `ShaderResourceBinding` | `class` | 8 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1353 |
| `RootSignatureParameter` | `class` | 5 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1383 |
| `RootSignatureDescription` | `class` | 3 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1404 |
| `ShaderReflection` | `class` | 9 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1420 |
| `ShaderSourceCollection` | `class` | 7 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1654 |
| `ShaderSourceEntry` | `class` | 6 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1771 |
| `ShaderCompilationPipeline` | `class` | 12 | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1800 |
| `ShaderKey` | `struct` | 10 | `YamaEngine/Shaders/ShaderManager.cs` | 29 |
| `ShaderManager` | `class` | 12 | `YamaEngine/Shaders/ShaderManager.cs` | 53 |
