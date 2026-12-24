# API 参考 · Shaders

> 源码目录 `Shaders` 下 3 个 C# 文件、25 个类型声明、212 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 25 |
| 公开/受保护成员 | 212 |
| 带 XML/行注释的类型 | 25 |
| 源码行数（含注释与空行） | 2763 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Shaders` — 25 个类型

## 类型与成员

### 源文件 `YamaEngine/Shaders/DxcCompiler.cs`

该文件 444 行；下列 2 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Runtime.InteropServices`, `System.Text`, `YamaEngine.RHI`

#### `YamaEngine.Shaders.DxcNative`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Shaders/DxcCompiler.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary>DXC COM 互操作: dxcompiler.dll 导出函数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static extern int DxcCreateInstance(` | 30 |  |
| `static readonly Guid CLSID_DxcCompiler = new(` | 34 |  |
| `static readonly Guid CLSID_DxcUtils = new(` | 38 |  |
| `static readonly Guid IID_IDxcCompiler3 = new(` | 42 |  |
| `static readonly Guid IID_IDxcUtils = new(` | 46 |  |
| `static readonly Guid IID_IDxcBlob = new(` | 50 |  |
| `static readonly Guid IID_IDxcOperationResult = new(` | 55 |  |
| `static bool IsAvailable()` | 59 | summary>检查 dxcompiler.dll 是否可用。</summary> |

#### `YamaEngine.Shaders.DxcCompiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/DxcCompiler.cs:70`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / DXC 编译器: 通过 COM 互操作或 dxc.exe 命令行编译 HLSL 着色器。 / 支持 Shader Model 6.0~6.8, Mesh Shader, Ray Tracing, Wave Intrinsics。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ShaderDirectory` | 80 | summary>着色器源码根目录。</summary> |
| `string CacheDirectory` | 82 | summary>磁盘缓存目录。</summary> |
| `bool UseComInterop` | 84 | summary>是否使用 DXC COM 互操作 (否则回退到 dxc.exe)。</summary> |
| `bool IsAvailable` | 86 | summary>DXC 是否可用。</summary> |
| `DxcCompiler(string shaderDir, string? cacheDir = null, bool useDebug = false)` | 92 | summary>构造 DXC 编译器。</summary> |
| `RHIShaderBytecode Compile(` | 135 | summary> |
| `RHIShaderBytecode CompileFromFile(` | 185 | summary>从文件编译。</summary> |
| `static string GetTargetProfile(RHIShaderStage stage, RHIShaderModel sm)` | 361 | summary>获取着色器目标 profile 字符串。</summary> |
| `void Dispose()` | 434 |  |

### 源文件 `YamaEngine/Shaders/ShaderCompilationPipeline.cs`

该文件 2015 行；下列 21 个类型声明。
文件级 using（9）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Runtime.InteropServices`, `System.Security.Cryptography`, `System.Text`

#### `YamaEngine.Shaders.ShaderCompilationResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 着色器编译结果。包含编译后的字节码和元数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `byte[] Bytecode` | 44 | summary>编译后的字节码。</summary> |
| `bool Success` | 47 | summary>编译是否成功。</summary> |
| `string Errors` | 50 | summary>错误信息（失败时）。</summary> |
| `string Warnings` | 53 | summary>警告信息。</summary> |
| `long CompilationTimeMs` | 56 | summary>编译耗时（毫秒）。</summary> |
| `string SourceHash` | 59 | summary>源码哈希（用于缓存键）。</summary> |
| `string TargetProfile` | 62 | summary>目标平台。</summary> |
| `string EntryPoint` | 65 | summary>入口点名称。</summary> |
| `string CompilerType` | 68 | summary>编译器类型。</summary> |

#### `YamaEngine.Shaders.IShaderCompilerBackend`

- 类别：`public interface`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:74`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 着色器编译器后端接口。所有编译器后端必须实现此接口。 / /summary>

#### `YamaEngine.Shaders.D3DCompilerBackend`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:104`
- 继承/泛型尾缀：`: IShaderCompilerBackend`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / D3DCompiler 后端（Windows 专用）。 / 使用 dxcompiler.dll (DXC) 进行 Shader Model 6.0+ 编译，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 108 |  |
| `bool IsAvailable` | 110 |  |
| `HashSet<string> SupportedTargets` | 120 |  |
| `ShaderCompilationResult Compile(` | 133 |  |
| `ShaderCompilationResult CompileFile(` | 259 |  |
| `void Dispose()` | 295 |  |

#### `YamaEngine.Shaders.GlslangBackend`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:307`
- 继承/泛型尾缀：`: IShaderCompilerBackend`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / Glslang 后端（跨平台）。通过 P/Invoke 调用 glslang 进行 HLSL/GLSL → SPIR-V 编译。 / 支持 GLSL 4.6 / HLSL SM 6.0 输入。

#### `YamaEngine.Shaders.GlslangNative`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:325`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary>glslang C API P/Invoke 声明。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static extern int glslang_initialize(int version)` | 328 |  |
| `static extern void glslang_finalize()` | 331 |  |
| `static extern IntPtr glslang_shader_create(int stage, [MarshalAs(UnmanagedType.LPUTF8Str)] string source,` | 334 |  |
| `static extern void glslang_shader_delete(IntPtr shader)` | 338 |  |
| `static extern int glslang_shader_preprocess(IntPtr shader, int defaultVersion, int defaultProfile,` | 341 |  |
| `static extern int glslang_shader_parse(IntPtr shader, int defaultVersion, int defaultProfile,` | 346 |  |
| `static extern IntPtr glslang_program_link(IntPtr shader, [MarshalAs(UnmanagedType.LPUTF8Str)] string messages)` | 350 |  |
| `static extern int glslang_program_SPIRV_generate(IntPtr program, int stage)` | 353 |  |
| `static extern void glslang_program_SPIRV_get(IntPtr program, out IntPtr outData, out int outSize)` | 356 |  |
| `static extern void glslang_program_delete(IntPtr program)` | 359 |  |
| `const int GLSLANG_SOURCE_GLSL = 0` | 362 |  |
| `const int GLSLANG_SOURCE_HLSL = 1` | 363 |  |
| `const int GLSLANG_TARGET_SPV = 0` | 366 |  |
| `const int GLSLANG_STAGE_VERTEX = 0` | 369 |  |
| `const int GLSLANG_STAGE_FRAGMENT = 4` | 370 |  |
| `const int GLSLANG_STAGE_COMPUTE = 5` | 371 |  |
| `const int GLSLANG_STAGE_GEOMETRY = 3` | 372 |  |
| `const int GLSLANG_STAGE_TESSCONTROL = 1` | 373 |  |
| `const int GLSLANG_STAGE_TESSEVALUATION = 2` | 374 |  |
| `string Name` | 377 |  |
| `bool IsAvailable` | 379 |  |
| `HashSet<string> SupportedTargets` | 388 |  |
| `ShaderCompilationResult Compile(` | 395 |  |
| `ShaderCompilationResult CompileFile(` | 547 |  |
| `void Dispose()` | 565 |  |

#### `YamaEngine.Shaders.SPIRVBackend`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:577`
- 继承/泛型尾缀：`: IShaderCompilerBackend`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / SPIRV 后端（Vulkan 专用）。从 GLSL/HLSL 生成 SPIR-V 字节码。 / 内部使用 GlslangBackend 或 shaderc。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 581 |  |
| `bool IsAvailable` | 583 |  |
| `HashSet<string> SupportedTargets` | 585 |  |
| `ShaderCompilationResult Compile(` | 592 |  |
| `ShaderCompilationResult CompileFile(` | 603 |  |
| `void Dispose()` | 610 |  |

#### `YamaEngine.Shaders.ShaderIncludeResolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:622`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 着色器 #include 解析器。 / 支持相对路径、绝对路径和引擎内置 include 目录。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyDictionary<string, string> ResolvedCache` | 629 | summary>已解析的 include 缓存（文件路径 → 文件内容）。</summary> |
| `void AddSearchPath(string path)` | 632 | summary>添加 include 搜索路径。</summary> |
| `string ResolveIncludes(string source, string? sourceFilePath = null)` | 644 | summary> |
| `void ClearCache()` | 742 | summary>清除缓存。</summary> |

#### `YamaEngine.Shaders.VariantKey`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:756`
- 继承/泛型尾缀：`: IEquatable<VariantKey>`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 着色器变体排列键。由多个 #define 参数组合唯一确定一个变体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Hash` | 758 |  |
| `VariantKey(Dictionary<string, string> defines)` | 760 |  |
| `bool Equals(VariantKey other)` | 773 |  |
| `override bool Equals(object? obj)` | 774 |  |
| `override int GetHashCode()` | 775 |  |
| `static bool operator ==(VariantKey a, VariantKey b)` | 776 |  |
| `static bool operator !=(VariantKey a, VariantKey b)` | 777 |  |
| `VariantKey(int hash)` | 780 | summary>从哈希值创建（用于序列化场景）。</summary> |

#### `YamaEngine.Shaders.ShaderPermutationDefines`

- 类别：`public static class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:786`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：31
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 预定义的着色器排列参数常量。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string MATERIAL_LIT = "MATERIAL_LIT"` | 789 |  |
| `const string MATERIAL_UNLIT = "MATERIAL_UNLIT"` | 790 |  |
| `const string MATERIAL_TRANSPARENT = "MATERIAL_TRANSPARENT"` | 791 |  |
| `const string MATERIAL_SUBSURFACE = "MATERIAL_SUBSURFACE"` | 792 |  |
| `const string MATERIAL_CLEAR_COAT = "MATERIAL_CLEAR_COAT"` | 793 |  |
| `const string MATERIAL_TWO_SIDED = "MATERIAL_TWO_SIDED"` | 794 |  |
| `const string USE_SHADOWS = "USE_SHADOWS"` | 797 |  |
| `const string USE_CASCADE_SHADOWS = "USE_CASCADE_SHADOWS"` | 798 |  |
| `const string USE_CONTACT_SHADOWS = "USE_CONTACT_SHADOWS"` | 799 |  |
| `const string USE_FOG = "USE_FOG"` | 800 |  |
| `const string USE_VOLUMETRIC_FOG = "USE_VOLUMETRIC_FOG"` | 801 |  |
| `const string USE_ENV_LIGHT = "USE_ENV_LIGHT"` | 802 |  |
| `const string USE_SKINNING = "USE_SKINNING"` | 805 |  |
| `const string USE_MORPH_TARGETS = "USE_MORPH_TARGETS"` | 806 |  |
| `const string USE_INSTANCING = "USE_INSTANCING"` | 807 |  |
| `const string USE_PREPASS = "USE_PREPASS"` | 808 |  |
| `const string USE_VELOCITY = "USE_VELOCITY"` | 809 |  |
| `const string USE_BASE_COLOR_MAP = "USE_BASE_COLOR_MAP"` | 812 |  |
| `const string USE_NORMAL_MAP = "USE_NORMAL_MAP"` | 813 |  |
| `const string USE_ROUGHNESS_MAP = "USE_ROUGHNESS_MAP"` | 814 |  |
| `const string USE_METALLIC_MAP = "USE_METALLIC_MAP"` | 815 |  |
| `const string USE_AO_MAP = "USE_AO_MAP"` | 816 |  |
| `const string USE_EMISSIVE_MAP = "USE_EMISSIVE_MAP"` | 817 |  |
| `const string USE_IBL = "USE_IBL"` | 820 |  |
| `const string USE_SSR = "USE_SSR"` | 821 |  |
| `const string USE_SSGI = "USE_SSGI"` | 822 |  |
| `const string USE_LUMEN = "USE_LUMEN"` | 823 |  |
| `const string USE_NANITE = "USE_NANITE"` | 824 |  |
| `const string USE_VIRTUAL_SHADOW_MAP = "USE_VIRTUAL_SHADOW_MAP"` | 825 |  |
| `const string SHADER_DEBUG = "SHADER_DEBUG"` | 828 |  |
| `const string SHADER_WIREFRAME = "SHADER_WIREFRAME"` | 829 |  |

#### `YamaEngine.Shaders.ShaderVariantManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:837`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 着色器变体管理器。 / 负责管理 #define 组合排列，自动生成所有需要的变体，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event EventHandler<(string ShaderName, VariantKey Key, ShaderCompilationResult Result)>? OnVariantRecompiled` | 855 | summary>热编译事件（变体重新编译完成）。</summary> |
| `event EventHandler<(string ShaderName, VariantKey Key, string Errors)>? OnVariantCompilationFailed` | 858 | summary>变体编译失败事件。</summary> |
| `ShaderVariantManager()` | 860 |  |
| `void SetShaderRoot(string rootDir)` | 866 | summary>设置着色器根目录。</summary> |
| `void RegisterDefinition(string shaderName, ShaderVariantDefinition definition)` | 872 | summary>注册着色器的排列定义。</summary> |
| `List<(VariantKey Key, Dictionary<string, string> Defines)> GenerateAllVariants(string shaderName)` | 890 | summary>生成指定着色器的所有变体组合。</summary> |
| `int CompileAllVariants(string shaderName, IShaderCompilerBackend compiler, string targetProfile)` | 927 | summary>编译指定着色器的所有变体。</summary> |
| `ShaderCompilationResult CompileVariant(` | 942 | summary>编译单个变体。</summary> |
| `ShaderCompilationResult? GetCompiledVariant(string shaderName, VariantKey key)` | 980 | summary>获取已编译的变体。</summary> |
| `void Dispose()` | 1063 |  |

#### `YamaEngine.Shaders.ShaderVariantDefinition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:1078`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 着色器排列定义。描述一个着色器可以有哪些排列组合。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ShaderPath` | 1081 | summary>着色器文件路径（相对于着色器根目录）。</summary> |
| `string DefaultEntryPoint` | 1084 | summary>默认入口点名称。</summary> |
| `List<PermutationAxis> Permutations` | 1087 | summary>排列轴列表。每个轴代表一个可配置的 #define 宏。</summary> |
| `List<VariantKey> ExcludedVariants` | 1090 | summary>排除的变体组合（优化：避免编译不会使用的组合）。</summary> |

#### `YamaEngine.Shaders.PermutationAxis`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:1096`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 排列轴。代表一个 #define 宏及其可选值。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1099 | summary>宏名称（如 MATERIAL_LIT）。</summary> |
| `List<string> Values` | 1102 | summary>可选值列表（空列表表示此宏不定义也是合法变体）。</summary> |
| `string DefaultValue` | 1105 | summary>默认值。</summary> |

#### `YamaEngine.Shaders.ShaderCache`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:1118`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 多级着色器缓存系统。 / 包括内存缓存（VariantKey → CompiledShader）、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MemoryHitCount` | 1134 | summary>内存缓存命中率。</summary> |
| `int MemoryMissCount` | 1136 | summary>内存缓存未命中数。</summary> |
| `int DiskHitCount` | 1138 | summary>磁盘缓存命中数。</summary> |
| `void Initialize(string cacheDir, bool enableDiskCache = true)` | 1143 | summary>初始化着色器缓存。</summary> |
| `byte[]? GetFromMemory(string key)` | 1162 | summary>从内存缓存获取字节码。</summary> |
| `void StoreInMemory(string key, byte[] bytecode)` | 1174 | summary>写入内存缓存。</summary> |
| `void ClearMemoryCache()` | 1181 | summary>清除内存缓存。</summary> |
| `byte[]? GetFromDisk(string hash)` | 1190 | summary>从磁盘缓存获取字节码。</summary> |
| `void StoreOnDisk(string hash, byte[] bytecode)` | 1210 | summary>写入磁盘缓存。</summary> |
| `byte[]? LoadPipelineCache()` | 1227 | summary>加载原生 Pipeline Cache（Vulkan VkPipelineCache / D3D12 ID3D12PipelineState）。</summary> |
| `void SavePipelineCache(byte[] data)` | 1242 | summary>保存 Pipeline Cache 到磁盘。</summary> |
| `byte[]? GetPipelineCacheData()` | 1255 | summary>获取当前 Pipeline Cache 数据。</summary> |
| `void MergePipelineCache(byte[] newData)` | 1258 | summary>合并新的 Pipeline Cache 数据。</summary> |
| `byte[]? FindOrLoad(string memoryKey, string diskHash)` | 1283 | summary> |
| `void Store(string memoryKey, string diskHash, byte[] bytecode)` | 1303 | summary> |
| `string GetStatistics()` | 1310 | summary>获取缓存统计信息。</summary> |
| `void Dispose()` | 1319 |  |

#### `YamaEngine.Shaders.ShaderResourceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:1334`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 资源绑定类型。 / /summary>

#### `YamaEngine.Shaders.ShaderResourceBinding`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:1353`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 资源绑定描述。从编译后的字节码反射提取。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1356 | summary>资源名称。</summary> |
| `ShaderResourceType Type` | 1359 | summary>资源类型。</summary> |
| `int BindSlot` | 1362 | summary>绑定槽位。</summary> |
| `int BindSpace` | 1365 | summary>绑定空间（Register Space）。</summary> |
| `int ArraySize` | 1368 | summary>数组大小（1 表示非数组）。</summary> |
| `int VisibilityStages` | 1371 | summary>着色器可见阶段标志。</summary> |
| `bool IsReadOnly` | 1374 | summary>是否为只读。</summary> |
| `int Size` | 1377 | summary>数据大小（字节）。</summary> |

#### `YamaEngine.Shaders.RootSignatureParameter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:1383`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / Root Signature 参数描述。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ParameterType` | 1386 | summary>参数类型 (RootConstant / RootDescriptor / DescriptorTable)。</summary> |
| `int RootIndex` | 1389 | summary>根参数索引。</summary> |
| `List<ShaderResourceBinding> Ranges` | 1392 | summary>关联的描述符范围。</summary> |
| `int ConstantCount` | 1395 | summary>常量数量（RootConstant 类型）。</summary> |
| `int VisibilityStages` | 1398 | summary>着色器可见阶段。</summary> |

#### `YamaEngine.Shaders.RootSignatureDescription`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:1404`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / Root Signature 描述。自动生成的管线签名。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<RootSignatureParameter> Parameters` | 1407 | summary>根参数列表。</summary> |
| `List<(string Name, int Slot, int Space)> StaticSamplers` | 1410 | summary>静态采样器列表。</summary> |
| `(int Offset, int Size, int Stages) PushConstantRange` | 1413 | summary>需要的 push constant 范围。</summary> |

#### `YamaEngine.Shaders.ShaderReflection`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:1420`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 着色器反射器。从编译后的字节码提取资源绑定信息， / 自动推导 CBV/SRV/UAV 描述符布局和 Root Signature。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<ShaderResourceBinding> ResourceBindings` | 1427 | summary>提取的资源绑定列表。</summary> |
| `RootSignatureDescription? InferredRootSignature` | 1430 | summary>推断的 Root Signature。</summary> |
| `bool ReflectSPIRV(byte[] bytecode)` | 1447 | summary> |
| `bool ReflectDXBC(byte[] bytecode)` | 1496 | summary> |
| `void InferRootSignature()` | 1548 | summary> |
| `void AddResourceBinding(ShaderResourceBinding binding)` | 1618 | summary>添加手动资源绑定（用于预注册场景）。</summary> |
| `ShaderResourceBinding? FindBinding(string name)` | 1626 | summary>按名称查找资源绑定。</summary> |
| `ShaderResourceBinding? FindBinding(int slot, int space = 0)` | 1632 | summary>按绑定槽查找。</summary> |
| `void Clear()` | 1638 | summary>清除反射结果。</summary> |

#### `YamaEngine.Shaders.ShaderSourceCollection`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:1654`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 着色器源码文件集合。管理引擎中的所有着色器源文件， / 提供按名称查找、批量加载、依赖追踪等功能。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 1661 | summary>源码条目数量。</summary> |
| `void Initialize(string rootDir)` | 1664 | summary>初始化集合，扫描着色器目录。</summary> |
| `ShaderSourceEntry? GetEntry(string nameOrPath)` | 1709 | summary>按名称或相对路径获取着色器源码。</summary> |
| `List<ShaderSourceEntry> GetAllShaderEntries()` | 1726 | summary>获取所有着色器入口点文件列表。</summary> |
| `List<ShaderSourceEntry> GetAllHeaderFiles()` | 1734 | summary>获取所有头文件列表。</summary> |
| `bool HasChanged(string nameOrPath)` | 1742 | summary>检查文件是否有变化。</summary> |
| `bool Reload(string nameOrPath)` | 1754 | summary>重新加载指定的着色器。</summary> |

#### `YamaEngine.Shaders.ShaderSourceEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:1771`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 着色器源码条目。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1774 | summary>着色器名称（不含扩展名）。</summary> |
| `string RelativePath` | 1777 | summary>相对路径。</summary> |
| `string FullPath` | 1780 | summary>完整路径。</summary> |
| `string Source` | 1783 | summary>源码内容。</summary> |
| `DateTime LastModified` | 1786 | summary>最后修改时间。</summary> |
| `bool IsHeader` | 1789 | summary>是否为头文件（.hlsli / .glslh）。</summary> |

#### `YamaEngine.Shaders.ShaderCompilationPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderCompilationPipeline.cs:1800`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 着色器编译管线主类。协调后端编译器、变体管理、 / 缓存系统和反射系统，提供完整的着色器编译流程。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderVariantManager VariantManager` | 1817 | summary>变体管理器。</summary> |
| `ShaderCache Cache` | 1819 | summary>缓存系统。</summary> |
| `ShaderIncludeResolver IncludeResolver` | 1821 | summary>Include 解析器。</summary> |
| `ShaderSourceCollection SourceCollection` | 1823 | source>源码集合。</summary> |
| `ShaderReflection Reflection` | 1825 | summary>反射器。</summary> |
| `void Initialize(` | 1832 | summary>初始化编译管线。</summary> |
| `void RegisterBackend(IShaderCompilerBackend backend)` | 1862 | summary>注册编译后端。</summary> |
| `IShaderCompilerBackend? GetCurrentBackend()` | 1881 | summary>获取当前使用的编译后端。</summary> |
| `ShaderCompilationResult CompileShader(` | 1889 | summary> |
| `List<string> GetAvailableBackends()` | 1989 | summary>获取所有已注册的后端名称。</summary> |
| `bool SwitchBackend(string backendName)` | 1992 | summary>切换当前编译后端。</summary> |
| `void Dispose()` | 2002 |  |

### 源文件 `YamaEngine/Shaders/ShaderManager.cs`

该文件 304 行；下列 2 个类型声明。
文件级 using（6）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.IO`, `System.Reflection`, `YamaEngine.RHI`

#### `YamaEngine.Shaders.ShaderKey`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Shaders/ShaderManager.cs:29`
- 继承/泛型尾缀：`: IEquatable<ShaderKey>`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 着色器排列键: 由着色器名 + 入口点 + 目标 + define 组合唯一确定。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string ShaderName;      // e.g. "ProbeField/SSGI"` | 31 |  |
| `readonly string EntryPoint;      // e.g. "SSGICS"` | 32 |  |
| `readonly string Target;          // e.g. "cs_6_6"` | 33 |  |
| `readonly int DefinesHash;        // define 组合的哈希` | 34 |  |
| `ShaderKey(string name, string entry, string target, int definesHash)` | 36 |  |
| `bool Equals(ShaderKey o)` | 41 |  |
| `override bool Equals(object? o)` | 43 |  |
| `override int GetHashCode()` | 44 |  |
| `static bool operator ==(ShaderKey a, ShaderKey b)` | 45 |  |
| `static bool operator !=(ShaderKey a, ShaderKey b)` | 46 |  |

#### `YamaEngine.Shaders.ShaderManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Shaders/ShaderManager.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Shaders`
- 源码注释摘要：summary> / 着色器管理器: 统一管理着色器编译、缓存和加载。 / 线程安全, 支持并行编译。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ShaderManager Instance` | 57 | summary>全局实例 (惰性自举: 自动定位着色器目录并初始化)。</summary> |
| `bool IsInitialized` | 111 | summary>是否已初始化。</summary> |
| `bool DxcAvailable` | 113 | summary>DXC 是否可用。</summary> |
| `RHIShaderModel DefaultShaderModel` | 115 | summary>默认着色器模型。</summary> |
| `string ShaderDirectory` | 117 | summary>着色器源码根目录。</summary> |
| `void Initialize(string shaderDir, RHIShaderModel defaultSM = RHIShaderModel.SM_6_6, bool useDebug = false)` | 120 | summary>初始化着色器管理器。</summary> |
| `RHIShaderBytecode GetBytecode(` | 146 | summary> |
| `RHIShaderBytecode CompileFromSource(` | 167 | summary>从 HLSL 源码字符串编译 (非文件)。</summary> |
| `void RegisterPermutation(string shaderName, params string[] defineNames)` | 178 | summary>注册着色器排列定义 (用于批量预编译)。</summary> |
| `void PrecompileAll()` | 186 | summary>预编译所有已注册的着色器排列。</summary> |
| `void ClearCache()` | 292 | summary>清除所有缓存。</summary> |
| `(int memCount, string cacheDir, bool dxcAvailable) GetStats()` | 299 | summary>获取缓存统计。</summary> |

