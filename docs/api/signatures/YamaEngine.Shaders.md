# 签名倒排索引 · `YamaEngine.Shaders`

> 212 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 212 |
| 不同成员名 | 170 |
| 涉及类型 | 22 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AddResourceBinding` | `ShaderReflection` | `void AddResourceBinding(ShaderResourceBinding binding)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1618 |
| `AddSearchPath` | `ShaderIncludeResolver` | `void AddSearchPath(string path)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 632 |
| `ArraySize` | `ShaderResourceBinding` | `int ArraySize` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1368 |
| `BindSlot` | `ShaderResourceBinding` | `int BindSlot` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1362 |
| `BindSpace` | `ShaderResourceBinding` | `int BindSpace` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1365 |
| `Bytecode` | `ShaderCompilationResult` | `byte[] Bytecode` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 44 |
| `Cache` | `ShaderCompilationPipeline` | `ShaderCache Cache` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1819 |
| `CacheDirectory` | `DxcCompiler` | `string CacheDirectory` | `YamaEngine/Shaders/DxcCompiler.cs` | 82 |
| `Clear` | `ShaderReflection` | `void Clear()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1638 |
| `ClearCache` | `ShaderIncludeResolver` | `void ClearCache()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 742 |
| `ClearCache` | `ShaderManager` | `void ClearCache()` | `YamaEngine/Shaders/ShaderManager.cs` | 292 |
| `ClearMemoryCache` | `ShaderCache` | `void ClearMemoryCache()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1181 |
| `CompilationTimeMs` | `ShaderCompilationResult` | `long CompilationTimeMs` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 56 |
| `Compile` | `D3DCompilerBackend` | `ShaderCompilationResult Compile(` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 133 |
| `Compile` | `DxcCompiler` | `RHIShaderBytecode Compile(` | `YamaEngine/Shaders/DxcCompiler.cs` | 135 |
| `Compile` | `GlslangNative` | `ShaderCompilationResult Compile(` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 395 |
| `Compile` | `SPIRVBackend` | `ShaderCompilationResult Compile(` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 592 |
| `CompileAllVariants` | `ShaderVariantManager` | `int CompileAllVariants(string shaderName, IShaderCompilerBackend compiler, string targetProfile)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 927 |
| `CompileFile` | `D3DCompilerBackend` | `ShaderCompilationResult CompileFile(` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 259 |
| `CompileFile` | `GlslangNative` | `ShaderCompilationResult CompileFile(` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 547 |
| `CompileFile` | `SPIRVBackend` | `ShaderCompilationResult CompileFile(` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 603 |
| `CompileFromFile` | `DxcCompiler` | `RHIShaderBytecode CompileFromFile(` | `YamaEngine/Shaders/DxcCompiler.cs` | 185 |
| `CompileFromSource` | `ShaderManager` | `RHIShaderBytecode CompileFromSource(` | `YamaEngine/Shaders/ShaderManager.cs` | 167 |
| `CompileShader` | `ShaderCompilationPipeline` | `ShaderCompilationResult CompileShader(` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1889 |
| `CompileVariant` | `ShaderVariantManager` | `ShaderCompilationResult CompileVariant(` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 942 |
| `CompilerType` | `ShaderCompilationResult` | `string CompilerType` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 68 |
| `ConstantCount` | `RootSignatureParameter` | `int ConstantCount` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1395 |
| `Count` | `ShaderSourceCollection` | `int Count` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1661 |
| `DefaultEntryPoint` | `ShaderVariantDefinition` | `string DefaultEntryPoint` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1084 |
| `DefaultShaderModel` | `ShaderManager` | `RHIShaderModel DefaultShaderModel` | `YamaEngine/Shaders/ShaderManager.cs` | 115 |
| `DefaultValue` | `PermutationAxis` | `string DefaultValue` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1105 |
| `DiskHitCount` | `ShaderCache` | `int DiskHitCount` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1138 |
| `Dispose` | `D3DCompilerBackend` | `void Dispose()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 295 |
| `Dispose` | `DxcCompiler` | `void Dispose()` | `YamaEngine/Shaders/DxcCompiler.cs` | 434 |
| `Dispose` | `GlslangNative` | `void Dispose()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 565 |
| `Dispose` | `SPIRVBackend` | `void Dispose()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 610 |
| `Dispose` | `ShaderCache` | `void Dispose()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1319 |
| `Dispose` | `ShaderCompilationPipeline` | `void Dispose()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 2002 |
| `Dispose` | `ShaderVariantManager` | `void Dispose()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1063 |
| `DxcAvailable` | `ShaderManager` | `bool DxcAvailable` | `YamaEngine/Shaders/ShaderManager.cs` | 113 |
| `DxcCompiler` | `DxcCompiler` | `DxcCompiler(string shaderDir, string? cacheDir = null, bool useDebug = false)` | `YamaEngine/Shaders/DxcCompiler.cs` | 92 |
| `DxcCreateInstance` | `DxcNative` | `static extern int DxcCreateInstance(` | `YamaEngine/Shaders/DxcCompiler.cs` | 30 |
| `EntryPoint` | `ShaderCompilationResult` | `string EntryPoint` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 65 |
| `Equals` | `ShaderKey` | `bool Equals(ShaderKey o)` | `YamaEngine/Shaders/ShaderManager.cs` | 41 |
| `Equals` | `ShaderKey` | `override bool Equals(object? o)` | `YamaEngine/Shaders/ShaderManager.cs` | 43 |
| `Equals` | `VariantKey` | `bool Equals(VariantKey other)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 773 |
| `Equals` | `VariantKey` | `override bool Equals(object? obj)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 774 |
| `Errors` | `ShaderCompilationResult` | `string Errors` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 50 |
| `ExcludedVariants` | `ShaderVariantDefinition` | `List<VariantKey> ExcludedVariants` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1090 |
| `FindBinding` | `ShaderReflection` | `ShaderResourceBinding? FindBinding(string name)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1626 |
| `FindBinding` | `ShaderReflection` | `ShaderResourceBinding? FindBinding(int slot, int space = 0)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1632 |
| `FindOrLoad` | `ShaderCache` | `byte[]? FindOrLoad(string memoryKey, string diskHash)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1283 |
| `FullPath` | `ShaderSourceEntry` | `string FullPath` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1780 |
| `GLSLANG_SOURCE_GLSL` | `GlslangNative` | `const int GLSLANG_SOURCE_GLSL = 0` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 362 |
| `GLSLANG_SOURCE_HLSL` | `GlslangNative` | `const int GLSLANG_SOURCE_HLSL = 1` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 363 |
| `GLSLANG_STAGE_COMPUTE` | `GlslangNative` | `const int GLSLANG_STAGE_COMPUTE = 5` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 371 |
| `GLSLANG_STAGE_FRAGMENT` | `GlslangNative` | `const int GLSLANG_STAGE_FRAGMENT = 4` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 370 |
| `GLSLANG_STAGE_GEOMETRY` | `GlslangNative` | `const int GLSLANG_STAGE_GEOMETRY = 3` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 372 |
| `GLSLANG_STAGE_TESSCONTROL` | `GlslangNative` | `const int GLSLANG_STAGE_TESSCONTROL = 1` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 373 |
| `GLSLANG_STAGE_TESSEVALUATION` | `GlslangNative` | `const int GLSLANG_STAGE_TESSEVALUATION = 2` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 374 |
| `GLSLANG_STAGE_VERTEX` | `GlslangNative` | `const int GLSLANG_STAGE_VERTEX = 0` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 369 |
| `GLSLANG_TARGET_SPV` | `GlslangNative` | `const int GLSLANG_TARGET_SPV = 0` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 366 |
| `GenerateAllVariants` | `ShaderVariantManager` | `List<(VariantKey Key, Dictionary<string, string> Defines)> GenerateAllVariants(string shaderName)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 890 |
| `GetAllHeaderFiles` | `ShaderSourceCollection` | `List<ShaderSourceEntry> GetAllHeaderFiles()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1734 |
| `GetAllShaderEntries` | `ShaderSourceCollection` | `List<ShaderSourceEntry> GetAllShaderEntries()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1726 |
| `GetAvailableBackends` | `ShaderCompilationPipeline` | `List<string> GetAvailableBackends()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1989 |
| `GetBytecode` | `ShaderManager` | `RHIShaderBytecode GetBytecode(` | `YamaEngine/Shaders/ShaderManager.cs` | 146 |
| `GetCompiledVariant` | `ShaderVariantManager` | `ShaderCompilationResult? GetCompiledVariant(string shaderName, VariantKey key)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 980 |
| `GetCurrentBackend` | `ShaderCompilationPipeline` | `IShaderCompilerBackend? GetCurrentBackend()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1881 |
| `GetEntry` | `ShaderSourceCollection` | `ShaderSourceEntry? GetEntry(string nameOrPath)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1709 |
| `GetFromDisk` | `ShaderCache` | `byte[]? GetFromDisk(string hash)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1190 |
| `GetFromMemory` | `ShaderCache` | `byte[]? GetFromMemory(string key)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1162 |
| `GetHashCode` | `ShaderKey` | `override int GetHashCode()` | `YamaEngine/Shaders/ShaderManager.cs` | 44 |
| `GetHashCode` | `VariantKey` | `override int GetHashCode()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 775 |
| `GetPipelineCacheData` | `ShaderCache` | `byte[]? GetPipelineCacheData()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1255 |
| `GetStatistics` | `ShaderCache` | `string GetStatistics()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1310 |
| `GetStats` | `ShaderManager` | `(int memCount, string cacheDir, bool dxcAvailable) GetStats()` | `YamaEngine/Shaders/ShaderManager.cs` | 299 |
| `GetTargetProfile` | `DxcCompiler` | `static string GetTargetProfile(RHIShaderStage stage, RHIShaderModel sm)` | `YamaEngine/Shaders/DxcCompiler.cs` | 361 |
| `HasChanged` | `ShaderSourceCollection` | `bool HasChanged(string nameOrPath)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1742 |
| `Hash` | `VariantKey` | `readonly int Hash` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 758 |
| `IncludeResolver` | `ShaderCompilationPipeline` | `ShaderIncludeResolver IncludeResolver` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1821 |
| `InferRootSignature` | `ShaderReflection` | `void InferRootSignature()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1548 |
| `InferredRootSignature` | `ShaderReflection` | `RootSignatureDescription? InferredRootSignature` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1430 |
| `Initialize` | `ShaderCache` | `void Initialize(string cacheDir, bool enableDiskCache = true)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1143 |
| `Initialize` | `ShaderCompilationPipeline` | `void Initialize(` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1832 |
| `Initialize` | `ShaderManager` | `void Initialize(string shaderDir, RHIShaderModel defaultSM = RHIShaderModel.SM_6_6, bool useDebug = false)` | `YamaEngine/Shaders/ShaderManager.cs` | 120 |
| `Initialize` | `ShaderSourceCollection` | `void Initialize(string rootDir)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1664 |
| `Instance` | `ShaderManager` | `static ShaderManager Instance` | `YamaEngine/Shaders/ShaderManager.cs` | 57 |
| `IsAvailable` | `D3DCompilerBackend` | `bool IsAvailable` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 110 |
| `IsAvailable` | `DxcCompiler` | `bool IsAvailable` | `YamaEngine/Shaders/DxcCompiler.cs` | 86 |
| `IsAvailable` | `DxcNative` | `static bool IsAvailable()` | `YamaEngine/Shaders/DxcCompiler.cs` | 59 |
| `IsAvailable` | `GlslangNative` | `bool IsAvailable` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 379 |
| `IsAvailable` | `SPIRVBackend` | `bool IsAvailable` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 583 |
| `IsHeader` | `ShaderSourceEntry` | `bool IsHeader` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1789 |
| `IsInitialized` | `ShaderManager` | `bool IsInitialized` | `YamaEngine/Shaders/ShaderManager.cs` | 111 |
| `IsReadOnly` | `ShaderResourceBinding` | `bool IsReadOnly` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1374 |
| `LastModified` | `ShaderSourceEntry` | `DateTime LastModified` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1786 |
| `LoadPipelineCache` | `ShaderCache` | `byte[]? LoadPipelineCache()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1227 |
| `MATERIAL_CLEAR_COAT` | `ShaderPermutationDefines` | `const string MATERIAL_CLEAR_COAT = "MATERIAL_CLEAR_COAT"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 793 |
| `MATERIAL_LIT` | `ShaderPermutationDefines` | `const string MATERIAL_LIT = "MATERIAL_LIT"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 789 |
| `MATERIAL_SUBSURFACE` | `ShaderPermutationDefines` | `const string MATERIAL_SUBSURFACE = "MATERIAL_SUBSURFACE"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 792 |
| `MATERIAL_TRANSPARENT` | `ShaderPermutationDefines` | `const string MATERIAL_TRANSPARENT = "MATERIAL_TRANSPARENT"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 791 |
| `MATERIAL_TWO_SIDED` | `ShaderPermutationDefines` | `const string MATERIAL_TWO_SIDED = "MATERIAL_TWO_SIDED"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 794 |
| `MATERIAL_UNLIT` | `ShaderPermutationDefines` | `const string MATERIAL_UNLIT = "MATERIAL_UNLIT"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 790 |
| `MemoryHitCount` | `ShaderCache` | `int MemoryHitCount` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1134 |
| `MemoryMissCount` | `ShaderCache` | `int MemoryMissCount` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1136 |
| `MergePipelineCache` | `ShaderCache` | `void MergePipelineCache(byte[] newData)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1258 |
| `Name` | `D3DCompilerBackend` | `string Name` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 108 |
| `Name` | `GlslangNative` | `string Name` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 377 |
| `Name` | `PermutationAxis` | `string Name` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1099 |
| `Name` | `SPIRVBackend` | `string Name` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 581 |
| `Name` | `ShaderResourceBinding` | `string Name` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1356 |
| `Name` | `ShaderSourceEntry` | `string Name` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1774 |
| `OnVariantCompilationFailed` | `ShaderVariantManager` | `event EventHandler<(string ShaderName, VariantKey Key, string Errors)>? OnVariantCompilationFailed` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 858 |
| `OnVariantRecompiled` | `ShaderVariantManager` | `event EventHandler<(string ShaderName, VariantKey Key, ShaderCompilationResult Result)>? OnVariantRecompiled` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 855 |
| `ParameterType` | `RootSignatureParameter` | `string ParameterType` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1386 |
| `Parameters` | `RootSignatureDescription` | `List<RootSignatureParameter> Parameters` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1407 |
| `Permutations` | `ShaderVariantDefinition` | `List<PermutationAxis> Permutations` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1087 |
| `PrecompileAll` | `ShaderManager` | `void PrecompileAll()` | `YamaEngine/Shaders/ShaderManager.cs` | 186 |
| `PushConstantRange` | `RootSignatureDescription` | `(int Offset, int Size, int Stages) PushConstantRange` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1413 |
| `Ranges` | `RootSignatureParameter` | `List<ShaderResourceBinding> Ranges` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1392 |
| `ReflectDXBC` | `ShaderReflection` | `bool ReflectDXBC(byte[] bytecode)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1496 |
| `ReflectSPIRV` | `ShaderReflection` | `bool ReflectSPIRV(byte[] bytecode)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1447 |
| `Reflection` | `ShaderCompilationPipeline` | `ShaderReflection Reflection` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1825 |
| `RegisterBackend` | `ShaderCompilationPipeline` | `void RegisterBackend(IShaderCompilerBackend backend)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1862 |
| `RegisterDefinition` | `ShaderVariantManager` | `void RegisterDefinition(string shaderName, ShaderVariantDefinition definition)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 872 |
| `RegisterPermutation` | `ShaderManager` | `void RegisterPermutation(string shaderName, params string[] defineNames)` | `YamaEngine/Shaders/ShaderManager.cs` | 178 |
| `RelativePath` | `ShaderSourceEntry` | `string RelativePath` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1777 |
| `Reload` | `ShaderSourceCollection` | `bool Reload(string nameOrPath)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1754 |
| `ResolveIncludes` | `ShaderIncludeResolver` | `string ResolveIncludes(string source, string? sourceFilePath = null)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 644 |
| `ResolvedCache` | `ShaderIncludeResolver` | `IReadOnlyDictionary<string, string> ResolvedCache` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 629 |
| `ResourceBindings` | `ShaderReflection` | `IReadOnlyList<ShaderResourceBinding> ResourceBindings` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1427 |
| `RootIndex` | `RootSignatureParameter` | `int RootIndex` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1389 |
| `SHADER_DEBUG` | `ShaderPermutationDefines` | `const string SHADER_DEBUG = "SHADER_DEBUG"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 828 |
| `SHADER_WIREFRAME` | `ShaderPermutationDefines` | `const string SHADER_WIREFRAME = "SHADER_WIREFRAME"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 829 |
| `SSGI` | `ShaderKey` | `readonly string ShaderName;      // e.g. "ProbeField/SSGI"` | `YamaEngine/Shaders/ShaderManager.cs` | 31 |
| `SSGICS` | `ShaderKey` | `readonly string EntryPoint;      // e.g. "SSGICS"` | `YamaEngine/Shaders/ShaderManager.cs` | 32 |
| `SavePipelineCache` | `ShaderCache` | `void SavePipelineCache(byte[] data)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1242 |
| `SetShaderRoot` | `ShaderVariantManager` | `void SetShaderRoot(string rootDir)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 866 |
| `ShaderDirectory` | `DxcCompiler` | `string ShaderDirectory` | `YamaEngine/Shaders/DxcCompiler.cs` | 80 |
| `ShaderDirectory` | `ShaderManager` | `string ShaderDirectory` | `YamaEngine/Shaders/ShaderManager.cs` | 117 |
| `ShaderKey` | `ShaderKey` | `ShaderKey(string name, string entry, string target, int definesHash)` | `YamaEngine/Shaders/ShaderManager.cs` | 36 |
| `ShaderPath` | `ShaderVariantDefinition` | `string ShaderPath` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1081 |
| `ShaderVariantManager` | `ShaderVariantManager` | `ShaderVariantManager()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 860 |
| `Size` | `ShaderResourceBinding` | `int Size` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1377 |
| `Source` | `ShaderSourceEntry` | `string Source` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1783 |
| `SourceCollection` | `ShaderCompilationPipeline` | `ShaderSourceCollection SourceCollection` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1823 |
| `SourceHash` | `ShaderCompilationResult` | `string SourceHash` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 59 |
| `StaticSamplers` | `RootSignatureDescription` | `List<(string Name, int Slot, int Space)> StaticSamplers` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1410 |
| `Store` | `ShaderCache` | `void Store(string memoryKey, string diskHash, byte[] bytecode)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1303 |
| `StoreInMemory` | `ShaderCache` | `void StoreInMemory(string key, byte[] bytecode)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1174 |
| `StoreOnDisk` | `ShaderCache` | `void StoreOnDisk(string hash, byte[] bytecode)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1210 |
| `Success` | `ShaderCompilationResult` | `bool Success` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 47 |
| `SupportedTargets` | `D3DCompilerBackend` | `HashSet<string> SupportedTargets` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 120 |
| `SupportedTargets` | `GlslangNative` | `HashSet<string> SupportedTargets` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 388 |
| `SupportedTargets` | `SPIRVBackend` | `HashSet<string> SupportedTargets` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 585 |
| `SwitchBackend` | `ShaderCompilationPipeline` | `bool SwitchBackend(string backendName)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1992 |
| `TargetProfile` | `ShaderCompilationResult` | `string TargetProfile` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 62 |
| `Type` | `ShaderResourceBinding` | `ShaderResourceType Type` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1359 |
| `USE_AO_MAP` | `ShaderPermutationDefines` | `const string USE_AO_MAP = "USE_AO_MAP"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 816 |
| `USE_BASE_COLOR_MAP` | `ShaderPermutationDefines` | `const string USE_BASE_COLOR_MAP = "USE_BASE_COLOR_MAP"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 812 |
| `USE_CASCADE_SHADOWS` | `ShaderPermutationDefines` | `const string USE_CASCADE_SHADOWS = "USE_CASCADE_SHADOWS"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 798 |
| `USE_CONTACT_SHADOWS` | `ShaderPermutationDefines` | `const string USE_CONTACT_SHADOWS = "USE_CONTACT_SHADOWS"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 799 |
| `USE_EMISSIVE_MAP` | `ShaderPermutationDefines` | `const string USE_EMISSIVE_MAP = "USE_EMISSIVE_MAP"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 817 |
| `USE_ENV_LIGHT` | `ShaderPermutationDefines` | `const string USE_ENV_LIGHT = "USE_ENV_LIGHT"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 802 |
| `USE_FOG` | `ShaderPermutationDefines` | `const string USE_FOG = "USE_FOG"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 800 |
| `USE_IBL` | `ShaderPermutationDefines` | `const string USE_IBL = "USE_IBL"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 820 |
| `USE_INSTANCING` | `ShaderPermutationDefines` | `const string USE_INSTANCING = "USE_INSTANCING"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 807 |
| `USE_LUMEN` | `ShaderPermutationDefines` | `const string USE_LUMEN = "USE_LUMEN"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 823 |
| `USE_METALLIC_MAP` | `ShaderPermutationDefines` | `const string USE_METALLIC_MAP = "USE_METALLIC_MAP"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 815 |
| `USE_MORPH_TARGETS` | `ShaderPermutationDefines` | `const string USE_MORPH_TARGETS = "USE_MORPH_TARGETS"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 806 |
| `USE_NANITE` | `ShaderPermutationDefines` | `const string USE_NANITE = "USE_NANITE"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 824 |
| `USE_NORMAL_MAP` | `ShaderPermutationDefines` | `const string USE_NORMAL_MAP = "USE_NORMAL_MAP"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 813 |
| `USE_PREPASS` | `ShaderPermutationDefines` | `const string USE_PREPASS = "USE_PREPASS"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 808 |
| `USE_ROUGHNESS_MAP` | `ShaderPermutationDefines` | `const string USE_ROUGHNESS_MAP = "USE_ROUGHNESS_MAP"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 814 |
| `USE_SHADOWS` | `ShaderPermutationDefines` | `const string USE_SHADOWS = "USE_SHADOWS"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 797 |
| `USE_SKINNING` | `ShaderPermutationDefines` | `const string USE_SKINNING = "USE_SKINNING"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 805 |
| `USE_SSGI` | `ShaderPermutationDefines` | `const string USE_SSGI = "USE_SSGI"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 822 |
| `USE_SSR` | `ShaderPermutationDefines` | `const string USE_SSR = "USE_SSR"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 821 |
| `USE_VELOCITY` | `ShaderPermutationDefines` | `const string USE_VELOCITY = "USE_VELOCITY"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 809 |
| `USE_VIRTUAL_SHADOW_MAP` | `ShaderPermutationDefines` | `const string USE_VIRTUAL_SHADOW_MAP = "USE_VIRTUAL_SHADOW_MAP"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 825 |
| `USE_VOLUMETRIC_FOG` | `ShaderPermutationDefines` | `const string USE_VOLUMETRIC_FOG = "USE_VOLUMETRIC_FOG"` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 801 |
| `UseComInterop` | `DxcCompiler` | `bool UseComInterop` | `YamaEngine/Shaders/DxcCompiler.cs` | 84 |
| `Values` | `PermutationAxis` | `List<string> Values` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1102 |
| `VariantKey` | `VariantKey` | `VariantKey(Dictionary<string, string> defines)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 760 |
| `VariantKey` | `VariantKey` | `VariantKey(int hash)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 780 |
| `VariantManager` | `ShaderCompilationPipeline` | `ShaderVariantManager VariantManager` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1817 |
| `VisibilityStages` | `RootSignatureParameter` | `int VisibilityStages` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1398 |
| `VisibilityStages` | `ShaderResourceBinding` | `int VisibilityStages` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 1371 |
| `Warnings` | `ShaderCompilationResult` | `string Warnings` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 53 |
| `cs_6_6` | `ShaderKey` | `readonly string Target;          // e.g. "cs_6_6"` | `YamaEngine/Shaders/ShaderManager.cs` | 33 |
| `glslang_finalize` | `GlslangNative` | `static extern void glslang_finalize()` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 331 |
| `glslang_initialize` | `GlslangNative` | `static extern int glslang_initialize(int version)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 328 |
| `glslang_program_SPIRV_generate` | `GlslangNative` | `static extern int glslang_program_SPIRV_generate(IntPtr program, int stage)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 353 |
| `glslang_program_SPIRV_get` | `GlslangNative` | `static extern void glslang_program_SPIRV_get(IntPtr program, out IntPtr outData, out int outSize)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 356 |
| `glslang_program_delete` | `GlslangNative` | `static extern void glslang_program_delete(IntPtr program)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 359 |
| `glslang_program_link` | `GlslangNative` | `static extern IntPtr glslang_program_link(IntPtr shader, [MarshalAs(UnmanagedType.LPUTF8Str)] string messages)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 350 |
| `glslang_shader_create` | `GlslangNative` | `static extern IntPtr glslang_shader_create(int stage, [MarshalAs(UnmanagedType.LPUTF8Str)] string source,` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 334 |
| `glslang_shader_delete` | `GlslangNative` | `static extern void glslang_shader_delete(IntPtr shader)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 338 |
| `glslang_shader_parse` | `GlslangNative` | `static extern int glslang_shader_parse(IntPtr shader, int defaultVersion, int defaultProfile,` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 346 |
| `glslang_shader_preprocess` | `GlslangNative` | `static extern int glslang_shader_preprocess(IntPtr shader, int defaultVersion, int defaultProfile,` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 341 |
| `new` | `DxcNative` | `static readonly Guid CLSID_DxcCompiler = new(` | `YamaEngine/Shaders/DxcCompiler.cs` | 34 |
| `new` | `DxcNative` | `static readonly Guid CLSID_DxcUtils = new(` | `YamaEngine/Shaders/DxcCompiler.cs` | 38 |
| `new` | `DxcNative` | `static readonly Guid IID_IDxcCompiler3 = new(` | `YamaEngine/Shaders/DxcCompiler.cs` | 42 |
| `new` | `DxcNative` | `static readonly Guid IID_IDxcUtils = new(` | `YamaEngine/Shaders/DxcCompiler.cs` | 46 |
| `new` | `DxcNative` | `static readonly Guid IID_IDxcBlob = new(` | `YamaEngine/Shaders/DxcCompiler.cs` | 50 |
| `new` | `DxcNative` | `static readonly Guid IID_IDxcOperationResult = new(` | `YamaEngine/Shaders/DxcCompiler.cs` | 55 |
| `operator` | `ShaderKey` | `static bool operator ==(ShaderKey a, ShaderKey b)` | `YamaEngine/Shaders/ShaderManager.cs` | 45 |
| `operator` | `ShaderKey` | `static bool operator !=(ShaderKey a, ShaderKey b)` | `YamaEngine/Shaders/ShaderManager.cs` | 46 |
| `operator` | `VariantKey` | `static bool operator ==(VariantKey a, VariantKey b)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 776 |
| `operator` | `VariantKey` | `static bool operator !=(VariantKey a, VariantKey b)` | `YamaEngine/Shaders/ShaderCompilationPipeline.cs` | 777 |
| `组合的哈希` | `ShaderKey` | `readonly int DefinesHash;        // define 组合的哈希` | `YamaEngine/Shaders/ShaderManager.cs` | 34 |
