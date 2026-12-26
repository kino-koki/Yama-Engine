# API 参考 · Build

> 源码目录 `Build` 下 14 个 C# 文件、136 个类型声明、909 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 14 |
| 类型声明 | 136 |
| 公开/受保护成员 | 909 |
| 带 XML/行注释的类型 | 126 |
| 源码行数（含注释与空行） | 13661 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Build` — 136 个类型

## 类型与成员

### 源文件 `YamaEngine/Build/AdvancedBuildPipeline.cs`

该文件 2014 行；下列 23 个类型声明。
文件级 using（13）：`Microsoft.CodeAnalysis`, `Microsoft.CodeAnalysis.CSharp`, `Microsoft.CodeAnalysis.Emit`, `System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Reflection`, `System.Security.Cryptography`, `System.Text`, `System.Text.Json`, `YamaEngine.Assets`, `YamaEngine.Scenes`

#### `YamaEngine.Build.TargetPlatform`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 目标构建平台。决定打包格式、RHI 后端、Cook 策略与可用特性集。 / /summary>

#### `YamaEngine.Build.BuildProfile`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 构建配置 Profile。决定优化级别、调试符号、裁剪策略与可用功能。 / /summary>

#### `YamaEngine.Build.RHIBackend`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / RHI 后端类型。与 <see cref="TargetPlatform"/> 联动选择。 / /summary>

#### `YamaEngine.Build.PackageFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 打包格式。不同平台使用不同的应用包格式。 / /summary>

#### `YamaEngine.Build.AdvancedBuildOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 高级构建选项。描述一次构建的全部参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ProjectName` | 113 | summary>项目名称。</summary> |
| `TargetPlatform Platform` | 115 | summary>目标平台。</summary> |
| `BuildProfile Profile` | 117 | summary>构建配置。</summary> |
| `string OutputDirectory` | 119 | summary>输出根目录。</summary> |
| `AssetDatabase? Assets` | 121 | summary>资产数据库 (必需)。</summary> |
| `AssetDependencyGraph? DependencyGraph` | 123 | summary>资产依赖图 (可选, 用于增量 Cook 与依赖序列化)。</summary> |
| `string SceneName` | 125 | summary>场景名称。</summary> |
| `string? ScriptSourceDirectory` | 127 | summary>脚本程序集目录 (C# 源码或编译后的 DLL)。</summary> |
| `string? RuntimeBinaryDirectory` | 129 | summary>引擎运行时二进制目录 (YamaRuntime 构建产物)。</summary> |
| `string? ShaderSourceDirectory` | 131 | summary>着色器源码目录 (含 .hlsl 文件)。</summary> |
| `bool Incremental` | 133 | summary>是否启用增量构建。</summary> |
| `bool EnableAot` | 135 | summary>是否启用 AOT 编译 (IL2CPP 风格)。</summary> |
| `bool EnableTrimming` | 137 | summary>是否启用字节码裁剪。</summary> |
| `bool EnableObfuscation` | 139 | summary>是否启用代码混淆 (Shipping)。</summary> |
| `bool GenerateSplitPackages` | 141 | summary>是否生成分包 (APK Split / Asset Bundle)。</summary> |
| `bool GenerateHotUpdatePackage` | 143 | summary>是否生成热更新包。</summary> |
| `string? HotUpdateBaseVersion` | 145 | summary>热更新基础版本号 (用于差量计算)。</summary> |
| `string Version` | 147 | summary>构建版本号。</summary> |
| `int VersionCode` | 149 | summary>构建版本码 (整数, Android / iOS 使用)。</summary> |
| `bool ForceRebuild` | 151 | summary>是否强制完整重建 (忽略缓存)。</summary> |
| `TextureCookSettings? TextureSettings` | 153 | summary>纹理 Cook 设置覆盖 (null = 使用默认)。</summary> |
| `MeshCookSettings? MeshSettings` | 155 | summary>网格 Cook 设置覆盖。</summary> |
| `AudioCookSettings? AudioSettings` | 157 | summary>音频 Cook 设置覆盖。</summary> |
| `string? ShaderCacheDirectory` | 159 | summary>着色器 Permutation 缓存目录。</summary> |
| `string? BuildCacheDirectory` | 161 | summary>构建缓存目录。</summary> |

#### `YamaEngine.Build.AdvancedBuildResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:167`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 高级构建结果。包含构建状态、输出路径、各阶段耗时与统计。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 170 | summary>是否成功。</summary> |
| `string OutputDirectory` | 172 | summary>输出目录。</summary> |
| `string ReportPath` | 174 | summary>构建报告路径。</summary> |
| `TargetPlatform Platform` | 176 | summary>目标平台。</summary> |
| `BuildProfile Profile` | 178 | summary>构建配置。</summary> |
| `RHIBackend Backend` | 180 | summary>选择的 RHI 后端。</summary> |
| `PackageFormat PackageFormat` | 182 | summary>打包格式。</summary> |
| `CookReport? CookReport` | 184 | summary>Cook 报告。</summary> |
| `AotCompileStats? AotStats` | 186 | summary>AOT 编译统计。</summary> |
| `ShaderCompileStats? ShaderStats` | 188 | summary>着色器编译统计。</summary> |
| `List<SplitPackageInfo> SplitPackages` | 190 | summary>分包列表。</summary> |
| `HotUpdatePackageInfo? HotUpdatePackage` | 192 | summary>热更新包信息。</summary> |
| `double TotalSeconds` | 194 | summary>构建总耗时 (秒)。</summary> |
| `Dictionary<string, double> PhaseTimingsMs` | 196 | summary>各阶段耗时 (毫秒)。</summary> |
| `List<string> Warnings` | 198 | summary>警告列表。</summary> |
| `List<string> Errors` | 200 | summary>错误列表。</summary> |
| `long TotalBuildSize` | 202 | summary>构建产物总大小 (字节)。</summary> |
| `DateTime BuiltAtUtc` | 204 | summary>构建时间戳 (UTC)。</summary> |

#### `YamaEngine.Build.AdvancedBuildReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:215`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 完整构建报告。包含大小分析、资源统计、编译统计, / 序列化为 JSON 供编辑器展示与 CI 记录。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ProjectName` | 218 | summary>项目名称。</summary> |
| `string Platform` | 220 | summary>目标平台。</summary> |
| `string Profile` | 222 | summary>构建配置。</summary> |
| `string RHIBackend` | 224 | summary>RHI 后端。</summary> |
| `string Version` | 226 | summary>版本号。</summary> |
| `DateTime BuiltAtUtc` | 228 | summary>构建时间 (UTC)。</summary> |
| `string Engine` | 230 | summary>引擎标识。</summary> |
| `bool Success` | 232 | summary>构建是否成功。</summary> |
| `long TotalBuildSize` | 234 | summary>总构建大小 (字节)。</summary> |
| `List<BuildSizeCategory> SizeAnalysis` | 236 | summary>按类别的大小分析。</summary> |
| `AssetStatistics AssetStats` | 238 | summary>资源统计。</summary> |
| `ShaderCompileStats? ShaderStats` | 240 | summary>着色器编译统计。</summary> |
| `AotCompileStats? AotStats` | 242 | summary>AOT 编译统计。</summary> |
| `Dictionary<string, double> PhaseTimingsMs` | 244 | summary>阶段耗时。</summary> |
| `List<string> Warnings` | 246 | summary>警告列表。</summary> |
| `List<string> Errors` | 248 | summary>错误列表。</summary> |
| `List<SplitPackageInfo> SplitPackages` | 250 | summary>分包列表。</summary> |
| `void Write(string path)` | 259 | summary>序列化为 JSON 文件。</summary> |

#### `YamaEngine.Build.BuildSizeCategory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:267`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>构建大小分类条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Category` | 270 | summary>分类名称 (如 "纹理"、"网格"、"音频"、"脚本")。</summary> |
| `long SizeBytes` | 272 | summary>该分类大小 (字节)。</summary> |
| `float Percentage` | 274 | summary>占总大小百分比。</summary> |
| `int FileCount` | 276 | summary>文件数量。</summary> |

#### `YamaEngine.Build.AssetStatistics`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:280`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>资源统计信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalAssets` | 283 | summary>总资产数。</summary> |
| `int TextureCount` | 285 | summary>纹理数。</summary> |
| `int MeshCount` | 287 | summary>网格数。</summary> |
| `int AudioCount` | 289 | summary>音频数。</summary> |
| `int AnimationCount` | 291 | summary>动画数。</summary> |
| `int MaterialCount` | 293 | summary>材质数。</summary> |
| `long TotalOriginalSize` | 295 | summary>Cook 前总大小 (字节)。</summary> |
| `long TotalCookedSize` | 297 | summary>Cook 后总大小 (字节)。</summary> |
| `float CompressionRatio` | 299 | summary>全局压缩率。</summary> |

#### `YamaEngine.Build.ShaderCompileStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:303`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>着色器编译统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalShaders` | 306 | summary>着色器总数。</summary> |
| `int TotalPermutations` | 308 | summary>Permutation 总数。</summary> |
| `int CacheHits` | 310 | summary>缓存命中数。</summary> |
| `int Compiled` | 312 | summary>实际编译数。</summary> |
| `int Failed` | 314 | summary>编译失败数。</summary> |
| `double CompileTimeMs` | 316 | summary>编译耗时 (毫秒)。</summary> |
| `long TotalBytecodeSize` | 318 | summary>着色器字节码总大小 (字节)。</summary> |
| `float CacheHitRate` | 320 | summary>缓存命中率。</summary> |

#### `YamaEngine.Build.AotCompileStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:324`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>AOT 编译统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AssembliesAnalyzed` | 327 | summary>分析的程序集数。</summary> |
| `int TypesDiscovered` | 329 | summary>发现的类型总数。</summary> |
| `int MethodsIdentified` | 331 | summary>识别的方法总数。</summary> |
| `int MethodsPrecompiled` | 333 | summary>预编译的方法数。</summary> |
| `int TypesTrimmed` | 335 | summary>裁剪移除的类型数。</summary> |
| `int MethodsTrimmed` | 337 | summary>裁剪移除的方法数。</summary> |
| `int SymbolsObfuscated` | 339 | summary>混淆重命名的符号数。</summary> |
| `double CompileTimeMs` | 341 | summary>编译耗时 (毫秒)。</summary> |
| `long NativeCodeSize` | 343 | summary>输出原生代码大小 (字节)。</summary> |
| `long IlSizeBeforeTrim` | 345 | summary>IL 字节码裁剪前大小 (字节)。</summary> |
| `long IlSizeAfterTrim` | 347 | summary>IL 字节码裁剪后大小 (字节)。</summary> |
| `float TrimRatio` | 349 | summary>裁剪率。</summary> |

#### `YamaEngine.Build.SplitPackageInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:353`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>分包信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 356 | summary>分包名称。</summary> |
| `string SplitType` | 358 | summary>分包类型 (base / arm64 / armv7 / x64 / hd-textures 等)。</summary> |
| `string OutputPath` | 360 | summary>输出路径。</summary> |
| `long SizeBytes` | 362 | summary>分包大小 (字节)。</summary> |
| `int AssetCount` | 364 | summary>包含的资产数。</summary> |

#### `YamaEngine.Build.HotUpdatePackageInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:368`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>热更新包信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Version` | 371 | summary>版本号。</summary> |
| `string BaseVersion` | 373 | summary>基础版本 (差量基准)。</summary> |
| `string OutputPath` | 375 | summary>输出路径。</summary> |
| `long SizeBytes` | 377 | summary>包大小 (字节)。</summary> |
| `int ChangedFileCount` | 379 | summary>变更文件数。</summary> |
| `int AddedFileCount` | 381 | summary>新增文件数。</summary> |
| `int RemovedFileCount` | 383 | summary>删除文件数。</summary> |
| `string RootSignature` | 385 | summary>包根签名 (SHA-256)。</summary> |
| `string ManifestPath` | 387 | summary>清单文件路径。</summary> |

#### `YamaEngine.Build.PlatformMapping`

- 类别：`public static class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:397`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 平台映射工具。提供目标平台与 RHI 后端、打包格式、Cook 平台的映射。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHIBackend GetDefaultBackend(TargetPlatform platform)` | 404 | summary> |
| `static PackageFormat GetPackageFormat(TargetPlatform platform)` | 419 | summary>根据目标平台选择打包格式。</summary> |
| `static CookTargetPlatform ToCookPlatform(TargetPlatform platform)` | 434 | summary>将构建目标平台映射到 Cook 平台枚举。</summary> |
| `static string GetExecutableExtension(TargetPlatform platform)` | 449 | summary>获取平台的可执行文件扩展名。</summary> |
| `static string GetArchitecture(TargetPlatform platform)` | 461 | summary>获取平台架构标识 (用于分包命名)。</summary> |
| `static string GetShaderTarget(RHIBackend backend)` | 476 | summary>获取 RHI 后端对应的着色器目标格式。</summary> |

#### `YamaEngine.Build.ShaderPermutationCompiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:498`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 着色器 Permutation 编译与缓存系统。 / 枚举材质的所有关键字组合, 为每种组合编译着色器变体,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShaderCompileStats Stats` | 507 | summary>编译统计。</summary> |
| `ShaderPermutationCompiler(string cacheDir, RHIBackend backend)` | 514 | summary> |
| `ShaderCompileStats CompileAll(` | 529 | summary> |

#### `YamaEngine.Build.AotCompiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:677`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / IL2CPP 风格的 AOT (Ahead-Of-Time) 编译器。 / 使用 Roslyn 进行静态分析: 加载脚本程序集 -> 发现所有类型与方法 ->

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AotCompileStats Stats` | 688 | summary>编译统计。</summary> |
| `AotCompiler(BuildProfile profile, TargetPlatform platform,` | 693 | summary> |
| `AotCompileStats Compile(string scriptSourceDir, string outputDir)` | 708 | summary> |

#### `YamaEngine.Build.SplitPackageBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:938`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 分包构建器。 / 支持两种分包模式:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SplitPackageBuilder(TargetPlatform platform, BuildProfile profile)` | 946 | summary>构造分包构建器。</summary> |
| `List<SplitPackageInfo> Build(string cookOutputDir, string outputDir)` | 958 | summary> |

#### `YamaEngine.Build.BuildCache`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:1067`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 构建缓存。使用内容寻址 (content-addressed) 策略, / 基于源文件内容哈希判断是否需要重新处理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CacheHits` | 1077 | summary>缓存命中数。</summary> |
| `int CacheMisses` | 1079 | summary>缓存未命中数。</summary> |
| `BuildCache(string cacheDir)` | 1087 | summary>构造构建缓存。</summary> |
| `bool TryGetCached(string assetPath, string sourceHash, out string cachedOutputPath)` | 1103 | summary> |
| `void PutCached(string assetPath, string sourceHash, string processedFile)` | 1128 | summary> |
| `void SaveIndex()` | 1146 | summary>保存缓存索引到磁盘。</summary> |
| `static string ComputeFileHash(string filePath)` | 1179 | summary>计算文件内容哈希。</summary> |
| `void Clear()` | 1189 | summary>清空缓存。</summary> |
| `string AssetPath` | 1201 |  |
| `string SourceHash` | 1202 |  |
| `string CachedPath` | 1203 |  |
| `DateTime CachedAtUtc` | 1204 |  |
| `List<CacheEntry> Entries` | 1209 |  |
| `DateTime SavedAtUtc` | 1210 |  |

#### `YamaEngine.Build.HotUpdatePackGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:1223`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 热更新包生成器。 / 通过对比当前版本与基础版本的 Cook 产物, 生成差量更新包。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HotUpdatePackGenerator(string currentCookDir, string buildCacheDir)` | 1231 | summary>构造热更新包生成器。</summary> |
| `HotUpdatePackageInfo Generate(string version, string baseVersion, string outputDir)` | 1243 | summary> |

#### `YamaEngine.Build.HotUpdateManifest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:1394`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>热更新清单。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Version` | 1397 | summary>目标版本。</summary> |
| `string BaseVersion` | 1399 | summary>基础版本。</summary> |
| `DateTime CreatedAtUtc` | 1401 | summary>创建时间 (UTC)。</summary> |
| `List<FileManifestEntry> AddedFiles` | 1403 | summary>新增文件列表。</summary> |
| `List<FileManifestEntry> ChangedFiles` | 1405 | summary>变更文件列表。</summary> |
| `List<string> RemovedFiles` | 1407 | summary>删除文件列表 (相对路径)。</summary> |

#### `YamaEngine.Build.FileManifestEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:1411`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>文件清单条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string RelativePath` | 1414 | summary>相对路径。</summary> |
| `string Hash` | 1416 | summary>SHA-256 哈希。</summary> |
| `long Size` | 1418 | summary>文件大小 (字节)。</summary> |

#### `YamaEngine.Build.FileManifestData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:1422`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>文件清单数据 (序列化容器)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<FileManifestEntry> Files` | 1425 | summary>文件列表。</summary> |
| `string Version` | 1427 | summary>版本。</summary> |
| `DateTime CreatedAtUtc` | 1429 | summary>创建时间 (UTC)。</summary> |

#### `YamaEngine.Build.AdvancedBuildPipeline`

- 类别：`public static class`
- 声明位置：`YamaEngine/Build/AdvancedBuildPipeline.cs:1454`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 高级构建管线。 / 协调资源 Cook、着色器编译、AOT 编译、分包、热更新等各阶段,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string ReportFileName = "advanced_build_report.json"` | 1457 | summary>构建报告文件名。</summary> |
| `const string BuildConfigFileName = "build_config.json"` | 1459 | summary>构建配置文件名。</summary> |
| `const string FileManifestFileName = "file_manifest.json"` | 1461 | summary>文件清单文件名。</summary> |
| `static AdvancedBuildResult Build(AdvancedBuildOptions options)` | 1473 | summary> |
| `static AdvancedBuildOptions CreateDefaultOptions(` | 1971 | summary> |
| `static AdvancedBuildOptions CreateShippingOptions(` | 1994 | summary> |

### 源文件 `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs`

该文件 104 行；下列 7 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Linq`

#### `YamaEngine.Build.BuildValidationSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Build`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HashSet<string> Files` | 9 |  |
| `HashSet<string> Directories` | 10 |  |
| `Dictionary<string, string> Settings` | 11 |  |
| `BuildValidationSnapshot(IEnumerable<string> files, IEnumerable<string> directories, Dictionary<string, string> settings)` | 13 |  |

#### `YamaEngine.Build.BuildValidationIssue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Build`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Code` | 23 |  |
| `string Message` | 24 |  |

#### `YamaEngine.Build.BuildValidationReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Build`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<BuildValidationIssue> Issues` | 29 |  |
| `bool Success` | 30 |  |

#### `YamaEngine.Build.AdvancedBuildValidationPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Build`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AdvancedBuildValidationPipeline RequireFile(string path)` | 37 |  |
| `AdvancedBuildValidationPipeline RequireDirectory(string path)` | 43 |  |
| `AdvancedBuildValidationPipeline RequireSetting(string key, string value)` | 49 |  |
| `BuildValidationReport Validate(BuildValidationSnapshot snapshot)` | 57 |  |

#### `YamaEngine.Build.CodeHealthIssue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Build`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Code` | 71 |  |
| `string Message` | 72 |  |
| `int Line` | 73 |  |

#### `YamaEngine.Build.CodeHealthReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Build`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<CodeHealthIssue> Issues` | 78 |  |

#### `YamaEngine.Build.AdvancedCodeHealthAnalyzer`

- 类别：`public static class`
- 声明位置：`YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Build`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static CodeHealthReport AnalyzeText(string path, string source)` | 83 |  |

### 源文件 `YamaEngine/Build/AssetBundleSystem.cs`

该文件 1046 行；下列 13 个类型声明。
文件级 using（11）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Security.Cryptography`, `System.Text`, `System.Text.Json`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Build.BundleCompression`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/AssetBundleSystem.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / Bundle 压缩算法。 / /summary>

#### `YamaEngine.Build.BundleRuleType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/AssetBundleSystem.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 打包规则类型。决定资产如何分组到 Bundle。 / /summary>

#### `YamaEngine.Build.BundleBuildEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AssetBundleSystem.cs:61`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 资产到 Bundle 的映射条目。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssetPath` | 64 | summary>资产源路径。</summary> |
| `string BundleName` | 67 | summary>目标 Bundle 名称（不含扩展名）。</summary> |
| `string? AssetAlias` | 70 | summary>资产在 Bundle 内的别名（可选，默认使用文件名）。</summary> |
| `List<string> Tags` | 73 | summary>资产标签（用于按标签规则分组）。</summary> |
| `string AssetType` | 76 | summary>资产类型标识。</summary> |
| `bool IsDependency` | 79 | summary>是否为依赖资产（非主动引用）。</summary> |

#### `YamaEngine.Build.BundleBuildRule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AssetBundleSystem.cs:85`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / Bundle 打包规则。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BundleRuleType RuleType` | 88 | summary>规则类型。</summary> |
| `string? Filter` | 91 | summary>规则筛选条件（如目录路径/标签名称/类型名称）。</summary> |
| `List<BundleBuildEntry>? ManualEntries` | 94 | summary>手动映射条目列表（Manual 规则时使用）。</summary> |
| `long MaxBundleSizeBytes` | 97 | summary>Bundle 大小上限 (字节)，超出则拆分。</summary> |
| `bool CollectDependencies` | 100 | summary>是否启用依赖收集（自动将依赖资产打入同一 Bundle）。</summary> |
| `BundleCompression Compression` | 103 | summary>压缩算法。</summary> |

#### `YamaEngine.Build.BundleManifestEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AssetBundleSystem.cs:113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 单个 Bundle 的清单条目。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string BundleName` | 116 | summary>Bundle 名称。</summary> |
| `string Hash` | 119 | summary>Bundle 文件哈希 (SHA256)。</summary> |
| `long SizeBytes` | 122 | summary>Bundle 文件大小 (字节)。</summary> |
| `BundleCompression Compression` | 125 | summary>Bundle 压缩算法。</summary> |
| `List<string> AssetPaths` | 128 | summary>包含的资产路径列表。</summary> |
| `List<string> Dependencies` | 131 | summary>依赖的 Bundle 名称列表。</summary> |
| `uint Crc32` | 134 | summary>Bundle CRC32 校验值。</summary> |

#### `YamaEngine.Build.AssetBundleManifest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AssetBundleSystem.cs:140`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 资产 Bundle 总清单。记录所有 Bundle 的元信息与依赖关系。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 143 | summary>清单版本号。</summary> |
| `string AppVersion` | 146 | summary>应用版本号。</summary> |
| `DateTime GeneratedAtUtc` | 149 | summary>生成时间 (UTC)。</summary> |
| `int BundleCount` | 152 | summary>Bundle 总数量。</summary> |
| `long TotalSizeBytes` | 155 | summary>所有 Bundle 总大小 (字节)。</summary> |
| `List<BundleManifestEntry> Bundles` | 158 | summary>Bundle 清单条目列表。</summary> |
| `Dictionary<string, uint> Crc32Table` | 161 | summary>全局 CRC32 表（用于完整性校验）。</summary> |
| `string ToJson()` | 164 | summary>序列化为 JSON。</summary> |
| `static AssetBundleManifest FromJson(string json)` | 174 | summary>从 JSON 反序列化。</summary> |
| `void Save(string path)` | 183 | summary>保存到文件。</summary> |
| `static AssetBundleManifest Load(string path)` | 190 | summary>从文件加载。</summary> |
| `List<string> GetDependencyChain(string bundleName)` | 197 | summary>获取指定 Bundle 的依赖链（递归展开所有依赖）。</summary> |

#### `YamaEngine.Build.BundleLoadState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/AssetBundleSystem.cs:223`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / Bundle 加载状态。 / /summary>

#### `YamaEngine.Build.LoadedBundle`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AssetBundleSystem.cs:240`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 已加载的 Bundle 实例。管理 Bundle 的内存生命周期与引用计数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string BundleName` | 243 | summary>Bundle 名称。</summary> |
| `string FilePath` | 246 | summary>Bundle 文件路径。</summary> |
| `BundleLoadState State` | 249 | summary>加载状态。</summary> |
| `int RefCount` | 252 | summary>引用计数。</summary> |
| `byte[]? Data` | 255 | summary>Bundle 数据（内存中的字节）。</summary> |
| `double LoadDurationMs` | 258 | summary>加载耗时 (毫秒)。</summary> |
| `int LoadedAssetCount` | 261 | summary>已加载的资产数量。</summary> |
| `string? Error` | 264 | summary>加载错误信息。</summary> |
| `DateTime LastAccessTime` | 267 | summary>最后访问时间。</summary> |
| `void AddRef()` | 270 | summary>增加引用计数。</summary> |
| `bool Release()` | 277 | summary>减少引用计数。返回 true 表示引用计数归零可卸载。</summary> |

#### `YamaEngine.Build.BundleBuildResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AssetBundleSystem.cs:298`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / Bundle 构建结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 301 | summary>构建是否成功。</summary> |
| `string OutputDirectory` | 304 | summary>输出目录。</summary> |
| `AssetBundleManifest? Manifest` | 307 | summary>生成的清单。</summary> |
| `double TotalDurationMs` | 310 | summary>总耗时 (毫秒)。</summary> |
| `int BundleCount` | 313 | summary>构建的 Bundle 总数。</summary> |
| `long TotalOutputSizeBytes` | 316 | summary>总输出大小 (字节)。</summary> |
| `List<string> Warnings` | 319 | summary>警告列表。</summary> |
| `List<string> Errors` | 322 | summary>错误列表。</summary> |

#### `YamaEngine.Build.AssetBundleBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AssetBundleSystem.cs:328`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 资产 Bundle 构建器。将资产按规则分组、打包、压缩并生成清单。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void AddRule(BundleBuildRule rule)` | 334 | summary>添加打包规则。</summary> |
| `void AddManualEntry(BundleBuildEntry entry)` | 340 | summary>添加手动映射条目。</summary> |
| `BundleBuildResult Build(string assetRoot, string outputDir, string? version = null)` | 348 | summary> |

#### `YamaEngine.Build.AssetBundleLoader`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AssetBundleSystem.cs:692`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / Bundle 加载器。支持同步/异步加载、依赖解析与引用计数管理。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LoadedCount` | 700 | summary>当前加载的 Bundle 数量。</summary> |
| `long TotalLoadedMemoryBytes` | 706 | summary>已加载 Bundle 总内存大小 (字节)。</summary> |
| `AssetBundleLoader(string bundleRootPath)` | 717 |  |
| `void LoadManifest()` | 723 | summary>加载清单。</summary> |
| `LoadedBundle? LoadBundle(string bundleName)` | 735 | summary> |
| `async Task<LoadedBundle?> LoadBundleAsync(string bundleName)` | 812 | summary> |
| `LoadedBundle LoadBundleFromMemory(string bundleName, byte[] data)` | 820 | summary> |
| `void UnloadBundle(string bundleName, bool unloadAllLoadedAssets = false)` | 842 | summary> |
| `void UnloadAll()` | 863 | summary> |
| `int UnloadUnused()` | 880 | summary> |
| `BundleLoadState GetBundleState(string bundleName)` | 902 | summary>获取指定 Bundle 的加载状态。</summary> |

#### `YamaEngine.Build.BundleVersionManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AssetBundleSystem.cs:918`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / Bundle 版本管理器。跟踪 Bundle 版本变更，支持热更新差异比对。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BundleVersionManager(string versionRootPath)` | 923 |  |
| `void RecordVersion(string bundleName, string version, string hash, long size)` | 931 | summary>记录新版本的 Bundle。</summary> |
| `BundleVersionDiff CompareVersions(AssetBundleManifest oldManifest, AssetBundleManifest newManifest)` | 967 | summary>对比两个版本的差异。</summary> |
| `string BundleName` | 1021 |  |
| `string Version` | 1022 |  |
| `string Hash` | 1023 |  |
| `long SizeBytes` | 1024 |  |
| `DateTime Timestamp` | 1025 |  |

#### `YamaEngine.Build.BundleVersionDiff`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/AssetBundleSystem.cs:1032`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 两个版本之间的差异。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> AddedBundles` | 1035 | summary>新增的 Bundle。</summary> |
| `List<string> RemovedBundles` | 1038 | summary>删除的 Bundle。</summary> |
| `List<string> ModifiedBundles` | 1041 | summary>内容变更的 Bundle。</summary> |
| `bool HasChanges` | 1044 | summary>是否存在差异。</summary> |

### 源文件 `YamaEngine/Build/AssetPackagingReal.cs`

该文件 1236 行；下列 4 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Text`

#### `YamaEngine.Build.AssetEntry`

- 类别：`public class`
- 声明位置：`YamaEngine/Build/AssetPackagingReal.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>资产条目</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssetPath` | 24 |  |
| `ulong EntryHash` | 25 |  |
| `long Offset` | 26 |  |
| `long CompressedSize` | 27 |  |
| `long UncompressedSize` | 28 |  |
| `byte[] Data` | 29 |  |
| `CompressionAlgorithm Compression` | 30 |  |
| `DateTime LastModified` | 31 |  |

#### `YamaEngine.Build.AssetPackageReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Build/AssetPackagingReal.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>资产包</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PackageName` | 37 |  |
| `string Version` | 38 |  |
| `string FilePath` | 39 |  |
| `List<AssetEntry> AssetEntries` | 40 |  |
| `CompressionAlgorithm CompressionType` | 41 |  |
| `string MountPoint` | 42 |  |
| `bool IsLoaded` | 43 |  |
| `long TotalUncompressedSize` | 44 |  |
| `long TotalCompressedSize` | 45 |  |
| `Dictionary<ulong, AssetEntry> HashToEntry` | 46 |  |
| `Dictionary<string, AssetEntry> PathToEntry` | 47 |  |

#### `YamaEngine.Build.AssetPackagerReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Build/AssetPackagingReal.cs:58`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 真实资产打包器 / 包含：创建包/挂载包/读取资产/压缩算法实现

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<AssetPackageReal> MountedPackages` | 67 | summary>已挂载的包列表</summary> |
| `string CreatePackage(List<AssetEntry> entries, string outputPath,` | 79 | summary> |
| `AssetPackageReal MountPackage(string path, string? mountPoint = null)` | 158 | summary> |
| `bool UnmountPackage(string path)` | 240 | summary>卸载包</summary> |
| `byte[] ReadAsset(AssetPackageReal package, ulong entryHash)` | 258 | summary> |
| `byte[] ReadAssetByPath(AssetPackageReal package, string assetPath)` | 271 | summary>按路径读取资产</summary> |
| `byte[] ReadAssetFromAny(ulong entryHash)` | 338 | summary>在所有已挂载的包中搜索资产</summary> |
| `static ulong ComputeFNV1a(string text)` | 353 | summary>FNV-1a哈希 - 资产路径 -> ulong</summary> |
| `static ulong ComputeFNV1aBytes(byte[] data)` | 370 | summary>FNV-1a哈希 - byte[] -> ulong</summary> |
| `static byte[] CompressLZ4(byte[] source)` | 421 | summary> |
| `static byte[] DecompressLZ4(byte[] compressed, int expectedSize)` | 570 | summary>LZ4块解压 - 真实实现</summary> |
| `static byte[] CompressLZMA(byte[] source)` | 653 | summary> |
| `static byte[] DecompressLZMA(byte[] compressed, int expectedSize)` | 751 | summary>LZMA解压</summary> |
| `static byte[] CompressZlib(byte[] source)` | 846 | summary> |
| `static byte[] DecompressZlib(byte[] compressed, int expectedSize)` | 900 | summary>Zlib解压</summary> |

#### `YamaEngine.Build.AssetCacheReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Build/AssetPackagingReal.cs:968`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 真实资产缓存 - LRU内存缓存 + 磁盘缓存 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long MaxMemoryBytes` | 978 | summary>内存缓存容量（字节）</summary> |
| `long CurrentMemoryUsage` | 979 |  |
| `int CachedCount` | 980 |  |
| `long CacheHits` | 983 | summary>缓存命中/未命中统计</summary> |
| `long CacheMisses` | 984 |  |
| `AssetCacheReal(int maxMemoryMB = 256, string? diskCachePath = null)` | 986 |  |
| `byte[] Get(ulong hash, Func<byte[]> readAssetFunc)` | 1005 | summary> |
| `void Put(ulong hash, byte[] data)` | 1034 | summary>直接放入缓存</summary> |
| `void Evict(int count = 1)` | 1078 | summary> |
| `bool Remove(ulong hash)` | 1108 | summary>移除指定资产缓存</summary> |
| `void Clear()` | 1119 | summary>清除所有缓存</summary> |
| `bool Contains(ulong hash)` | 1127 | summary>检查是否在缓存中</summary> |
| `int GetSize(ulong hash)` | 1133 | summary>获取缓存大小</summary> |
| `double GetHitRate()` | 1139 | summary>获取缓存命中率</summary> |
| `byte[]? TryLoadFromDisk(ulong hash)` | 1146 | summary>尝试从磁盘缓存加载</summary> |
| `int CleanupDiskCache(TimeSpan maxAge)` | 1196 | summary>清理过期的磁盘缓存</summary> |
| `byte[] Data` | 1228 |  |
| `long Size` | 1229 |  |
| `DateTime AddTime` | 1230 |  |
| `DateTime LastAccessTime` | 1231 |  |

### 源文件 `YamaEngine/Build/BuildCacheSystem.cs`

该文件 435 行；下列 4 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Security.Cryptography`, `System.Text`, `System.Text.Json`

#### `YamaEngine.Build.BuildCacheEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/BuildCacheSystem.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 单个构建缓存条目。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string CacheKey` | 26 | summary>缓存键（资产路径+配置签名哈希）。</summary> |
| `string ContentHash` | 29 | summary>源文件内容哈希 (SHA256)。</summary> |
| `string SourcePath` | 32 | summary>源文件路径。</summary> |
| `string OutputPath` | 35 | summary>缓存输出路径。</summary> |
| `long OutputSizeBytes` | 38 | summary>输出文件大小 (字节)。</summary> |
| `DateTime CreatedAtUtc` | 41 | summary>缓存创建时间 (UTC)。</summary> |
| `DateTime LastAccessTimeUtc` | 44 | summary>最后访问时间 (UTC)。</summary> |
| `string Platform` | 47 | summary>构建平台。</summary> |
| `string ConfigSignature` | 50 | summary>构建配置签名。</summary> |

#### `YamaEngine.Build.BuildCacheStatistics`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/BuildCacheSystem.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 缓存统计信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long HitCount` | 59 | summary>缓存命中次数。</summary> |
| `long MissCount` | 62 | summary>缓存未命中次数。</summary> |
| `double HitRate` | 65 | summary>命中率 (0.0 ~ 1.0)。</summary> |
| `int TotalEntries` | 68 | summary>缓存总条目数。</summary> |
| `long TotalCacheSizeBytes` | 71 | summary>缓存总大小 (字节)。</summary> |
| `double EstimatedTimeSavedSeconds` | 74 | summary>预估节省的构建时间 (秒)。</summary> |
| `double AverageHitTimeSavedSeconds` | 77 | summary>平均每次命中节省时间 (秒)。</summary> |

#### `YamaEngine.Build.CacheCleanupPolicy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/BuildCacheSystem.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 缓存清理策略。 / /summary>

#### `YamaEngine.Build.BuildCacheSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/BuildCacheSystem.cs:98`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 构建缓存系统。基于内容寻址，支持缓存命中检测与多种清理策略。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BuildCacheSystem(string? cacheDirectory = null)` | 110 |  |
| `BuildCacheStatistics GetStatistics()` | 119 | summary>获取缓存统计。</summary> |
| `static string GenerateCacheKey(string assetPath, string platform, string configSignature)` | 137 | summary> |
| `static string GenerateConfigSignature(IDictionary<string, object> configParams)` | 148 | summary> |
| `BuildCacheEntry? Lookup(string cacheKey, string expectedContentHash)` | 160 | summary> |
| `void Store(BuildCacheEntry entry)` | 183 | summary> |
| `void Invalidate(string cacheKey)` | 208 | summary> |
| `void ClearAll()` | 227 | summary> |
| `int Cleanup(CacheCleanupPolicy policy, long maxCacheSizeBytes = 0, int maxAgeDays = 30, int maxEntriesToRemove = 100)` | 252 | summary> |
| `string ExportCacheManifest()` | 311 | summary> |
| `void ImportCacheManifest(string jsonManifest)` | 330 | summary> |
| `void Dispose()` | 428 |  |

### 源文件 `YamaEngine/Build/BuildConfiguration.cs`

该文件 85 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Build.BuildConfiguration`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/BuildConfiguration.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>构建配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ProjectPath` | 21 | summary>项目根目录。</summary> |
| `string OutputPath` | 24 | summary>构建输出目录。</summary> |
| `string BuildName` | 27 | summary>构建名称（用于生成目录名）。</summary> |
| `BuildTarget Target` | 30 | summary>目标平台。</summary> |
| `int StartSceneIndex` | 33 | summary>起始场景索引（在 Scenes 列表中的位置）。</summary> |
| `List<string> Scenes` | 36 | summary>要包含的场景文件路径列表。</summary> |
| `List<string> AssetFolders` | 39 | summary>要包含的资产目录列表。</summary> |
| `bool IncludeScripts` | 42 | summary>是否包含脚本 DLL。</summary> |
| `bool IncludeSource` | 45 | summary>是否包含源码（用于调试）。</summary> |
| `bool DevelopmentBuild` | 48 | summary>是否为开发构建（包含调试符号）。</summary> |
| `bool CompressAssets` | 51 | summary>压缩资产包。</summary> |
| `bool CreateInstaller` | 54 | summary>生成安装包 (.zip)。</summary> |
| `string Version` | 57 | summary>版本号。</summary> |
| `string CompanyName` | 60 | summary>公司名称。</summary> |
| `string ProductName` | 63 | summary>产品名称。</summary> |
| `string? IconPath` | 66 | summary>图标路径。</summary> |
| `(int Width, int Height) WindowSize` | 69 | summary>窗口启动尺寸。</summary> |
| `bool Fullscreen` | 72 | summary>全屏启动。</summary> |
| `bool VSync` | 75 | summary>垂直同步。</summary> |
| `DateTime BuildDate` | 78 | summary>构建日期。</summary> |
| `int BuildNumber` | 81 | summary>构建号（自动生成）。</summary> |
| `static BuildConfiguration Default` | 83 |  |

### 源文件 `YamaEngine/Build/BuildPipeline.cs`

该文件 639 行；下列 5 个类型声明。
文件级 using（15）：`System`, `System.Collections.Generic`, `System.IO`, `System.IO.Compression`, `System.Linq`, `System.Numerics`, `System.Text.Json`, `YamaEngine`, `YamaEngine.Animation`, `YamaEngine.Audio`, `YamaEngine.ECS`, `YamaEngine.Rendering`, `YamaEngine.Runtime.Physics`, `YamaEngine.Scenes`, `YamaEngine.Scripting`

#### `YamaEngine.Build.BuildProgress`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/BuildPipeline.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>构建进度报告。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Stage` | 44 |  |
| `int CurrentStep` | 45 |  |
| `int TotalSteps` | 46 |  |
| `string Message` | 47 |  |
| `bool IsError` | 48 |  |
| `float Percent` | 50 |  |

#### `YamaEngine.Build.BuildResultLegacy`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/BuildPipeline.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>构建结果（旧版，BuildPipeline.cs 专用；与 BuildPipelineReal.BuildResult 区分）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 56 |  |
| `string OutputPath` | 57 |  |
| `string? InstallerPath` | 58 |  |
| `List<string> Errors` | 59 |  |
| `List<string> Warnings` | 60 |  |
| `int SceneCount` | 61 |  |
| `int AssetCount` | 62 |  |
| `long TotalSizeBytes` | 63 |  |
| `TimeSpan Duration` | 64 |  |
| `string OutputDirectory` | 67 | summary>导出根目录（Demo 子文件夹），供调用方定位产物。</summary> |
| `string ReportPath` | 70 | summary>构建报告文件路径（build_report.json）。</summary> |

#### `YamaEngine.Build.BuildOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/BuildPipeline.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 演示/测试构建选项：描述一次简单推理构建的输入。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ProjectName` | 79 | summary>项目名称。</summary> |
| `string OutputDirectory` | 82 | summary>输出根目录（产物写入其下的 Demo 子文件夹）。</summary> |
| `string SceneName` | 85 | summary>场景名称（用于生成 Content/&lt;SceneName&gt;.yama）。</summary> |
| `YamaEngine.Assets.AssetDatabase? Assets` | 88 | summary>资产数据库，用于收集场景对象与资源引用。</summary> |

#### `YamaEngine.Build.BuildPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/BuildPipeline.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 游戏打包构建管线。将编辑器项目导出为独立可运行的游戏。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<BuildProgress>? OnProgress` | 103 | summary>进度报告事件。</summary> |
| `const string DemoFolderName = "Demo"` | 108 | summary>演示构建的子文件夹名。</summary> |
| `const string ManifestFileName = "build_manifest.json"` | 111 | summary>构建清单文件名。</summary> |
| `const string LaunchScriptFileName = "launch.bat"` | 114 | summary>启动脚本文件名。</summary> |
| `const string ReadmeFileName = "README.txt"` | 117 | summary>说明文件（README）文件名。</summary> |
| `const string ReportFileName = "build_report.json"` | 120 | summary>构建报告文件名。</summary> |
| `static BuildResultLegacy Build(BuildOptions options)` | 126 | summary> |
| `BuildPipeline(BuildConfiguration config)` | 239 |  |
| `BuildResultLegacy Build()` | 245 | summary>执行完整构建流程。</summary> |

#### `YamaEngine.Build.GameLauncher`

- 类别：`internal class`
- 声明位置：`YamaEngine/Build/BuildPipeline.cs:513`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`

### 源文件 `YamaEngine/Build/BuildPipelineReal.cs`

该文件 3273 行；下列 20 个类型声明。
文件级 using（12）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Security.Cryptography`, `System.Text`, `System.Text.Json`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.Assets`

#### `YamaEngine.Build.BuildTarget`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>构建目标平台</summary>

#### `YamaEngine.Build.BuildType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>构建类型</summary>

#### `YamaEngine.Build.ScriptBackend`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>脚本后端</summary>

#### `YamaEngine.Build.CodeOptimization`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:58`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>代码优化级别</summary>

#### `YamaEngine.Build.CompressionAlgorithm`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>压缩算法</summary>

#### `YamaEngine.Build.PlatformArchitecture`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>平台架构</summary>

#### `YamaEngine.Build.TextureCompressionFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:86`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>纹理压缩格式</summary>

#### `YamaEngine.Build.AudioCodec`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>音频编解码器</summary>

#### `YamaEngine.Build.BuildStep`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>构建步骤</summary>

#### `YamaEngine.Build.BuildStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:124`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>构建状态</summary>

#### `YamaEngine.Build.BuildConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:138`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>构建配置</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BuildTarget Target` | 140 |  |
| `BuildType BuildType` | 141 |  |
| `ScriptBackend ScriptBackend` | 142 |  |
| `CodeOptimization CodeOptimization` | 143 |  |
| `CompressionAlgorithm Compression` | 144 |  |
| `PlatformArchitecture Architecture` | 145 |  |
| `bool GenerateSymbols` | 146 |  |
| `bool StripEngineCode` | 147 |  |
| `string ProjectRoot` | 148 |  |
| `string OutputDirectory` | 149 |  |
| `string IntermediateDirectory` | 150 |  |
| `string GameAssemblyName` | 151 |  |
| `int MaxParallelCookJobs` | 152 |  |
| `bool IncrementalBuild` | 153 |  |
| `Dictionary<string, string> PreprocessorDefines` | 154 |  |
| `string GetDefineString()` | 156 |  |
| `string GetTargetExtension()` | 171 |  |
| `string GetRuntimeIdentifier()` | 188 |  |

#### `YamaEngine.Build.IBuildProgress`

- 类别：`public interface`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:212`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>构建进度报告接口</summary>

#### `YamaEngine.Build.ConsoleBuildProgress`

- 类别：`public class`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:222`
- 继承/泛型尾缀：`: IBuildProgress`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Build`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void OnStepStart(BuildStep step, string description)` | 226 |  |
| `void OnStepProgress(BuildStep step, int current, int total, float percent)` | 232 |  |
| `void OnStepComplete(BuildStep step, double elapsedMs)` | 247 |  |
| `void OnBuildComplete(BuildStatus status, double totalMs)` | 252 |  |
| `void OnBuildError(BuildStep step, string message, string? detail)` | 264 |  |
| `void OnBuildLog(BuildStep step, string message)` | 271 |  |

#### `YamaEngine.Build.AssetDescriptor`

- 类别：`public class`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:282`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>资产条目描述</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssetPath` | 284 |  |
| `ulong AssetHash` | 285 |  |
| `AssetType Type` | 286 |  |
| `string[] Dependencies` | 287 |  |
| `long SourceFileSize` | 288 |  |
| `string SourceFilePath` | 289 |  |
| `byte[]? CachedHash` | 290 |  |

#### `YamaEngine.Build.CookedAsset`

- 类别：`public class`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:294`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>烘焙后的资产</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssetPath` | 296 |  |
| `ulong AssetHash` | 297 |  |
| `AssetType Type` | 298 |  |
| `byte[] CookedData` | 299 |  |
| `long CookedSize` | 300 |  |
| `string TempOutputPath` | 301 |  |

#### `YamaEngine.Build.CompiledScriptResult`

- 类别：`public class`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:305`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>编译后的脚本结果</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssemblyPath` | 307 |  |
| `string PdbPath` | 308 |  |
| `int ScriptCount` | 309 |  |
| `long AssemblySize` | 310 |  |
| `bool Success` | 311 |  |
| `List<string> Errors` | 312 |  |
| `List<string> Warnings` | 313 |  |

#### `YamaEngine.Build.BuildResult`

- 类别：`public class`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:317`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>构建结果</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BuildStatus Status` | 319 |  |
| `string OutputPath` | 320 |  |
| `double TotalTimeMs` | 321 |  |
| `Dictionary<BuildStep, double> StepTimes` | 322 |  |
| `int CookedAssetCount` | 323 |  |
| `int TotalAssetCount` | 324 |  |
| `long PackageSizeBytes` | 325 |  |
| `List<string> Errors` | 326 |  |
| `List<string> Warnings` | 327 |  |

#### `YamaEngine.Build.DependencyResolverReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:337`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 真实依赖解析器 - Kahn拓扑排序 + DFS回边检测 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void BuildGraph(AssetDescriptor[] assets)` | 346 | summary>构建依赖图</summary> |
| `List<string> TopologicalSort()` | 381 | summary> |
| `bool HasCycle(out List<string> cyclePath)` | 414 | summary> |
| `List<string> Resolve(AssetDescriptor[] assets)` | 477 | summary>获取完整的排序结果（含环检测）</summary> |
| `List<string> GetDependencies(string assetPath)` | 491 | summary>获取节点的所有直接依赖</summary> |
| `int GetDepth(string assetPath)` | 500 | summary>获取节点的依赖深度</summary> |

#### `YamaEngine.Build.AssetCookerReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:531`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 真实资产烘焙器 - 纹理压缩 / 网格优化 / 音频压缩 / 着色器编译 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AssetCookerReal(BuildConfig config, IBuildProgress? progress = null)` | 537 |  |
| `TextureCompressionFormat SelectTextureFormat(AssetDescriptor asset)` | 544 | summary>选择纹理压缩格式</summary> |
| `byte[] CookTexture(byte[] sourceData, int width, int height, int channels,` | 571 | summary> |
| `byte[] CookMesh(float[] vertices, int[] indices, float[]? normals,` | 1040 | summary> |
| `float[] ComputeNormals(float[] vertices, int[] indices)` | 1100 | summary> |
| `float[] ComputeTangents(float[] vertices, int[] indices, float[] normals, float[]? uvs)` | 1159 | summary> |
| `byte[] CookAudio(byte[] pcmData, int sampleRate, int channels, int bitsPerSample,` | 1492 | summary> |
| `byte[] CookShader(string hlslSource, string entryPoint,` | 1812 | summary> |

#### `YamaEngine.Build.BuildPipelineReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Build/BuildPipelineReal.cs:1924`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 真实构建管线 - 完整构建流程 / 包含增量构建、并行处理、进度报告

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BuildStatus Status` | 1934 | summary>当前构建状态</summary> |
| `BuildResult Build(BuildConfig config, IBuildProgress? progress = null)` | 1946 | summary> |
| `bool Success` | 2069 |  |
| `double ElapsedMs` | 2070 |  |
| `object? Data` | 2071 |  |
| `List<string> Errors` | 2072 |  |
| `static byte[] CompressLZ4(byte[] source)` | 2972 | summary> |
| `static byte[] CompressLZMA(byte[] source)` | 3090 | summary> |
| `static byte[] CompressZlib(byte[] source)` | 3162 | summary> |
| `static ulong ComputeFNV1a(string text)` | 3208 | summary>FNV-1a哈希</summary> |
| `void Cancel()` | 3260 | summary>取消构建</summary> |

### 源文件 `YamaEngine/Build/BuildProfilerSystem.cs`

该文件 510 行；下列 5 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Text`, `System.Text.Json`

#### `YamaEngine.Build.BuildTaskProfile`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/BuildProfilerSystem.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 单个构建任务的性能采样。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TaskName` | 24 | summary>任务名称。</summary> |
| `string TaskType` | 27 | summary>任务类型 (Cook/Package/Deploy/Compile)。</summary> |
| `string AssetPath` | 30 | summary>资产路径。</summary> |
| `int ThreadId` | 33 | summary>线程 ID。</summary> |
| `DateTime StartTimeUtc` | 36 | summary>开始时间 (UTC)。</summary> |
| `DateTime EndTimeUtc` | 39 | summary>结束时间 (UTC)。</summary> |
| `double DurationMs` | 42 | summary>总耗时 (毫秒)。</summary> |
| `double CpuTimeMs` | 45 | summary>CPU 时间 (毫秒，用户态+内核态)。</summary> |
| `double IoWaitMs` | 48 | summary>IO 等待时间 (毫秒)。</summary> |
| `long PeakMemoryDeltaBytes` | 51 | summary>峰值内存增量 (字节)。</summary> |
| `long InputSizeBytes` | 54 | summary>输入大小 (字节)。</summary> |
| `long OutputSizeBytes` | 57 | summary>输出大小 (字节)。</summary> |
| `bool Success` | 60 | summary>是否成功。</summary> |
| `string? Error` | 63 | summary>错误信息。</summary> |
| `Dictionary<string, string> Tags` | 66 | summary>自定义标签。</summary> |

#### `YamaEngine.Build.BuildProfileData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/BuildProfilerSystem.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 完整构建性能 Profile 数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ProfileId` | 75 | summary>Profile ID。</summary> |
| `string ProjectName` | 78 | summary>项目名称。</summary> |
| `string Platform` | 81 | summary>目标平台。</summary> |
| `string BuildConfig` | 84 | summary>构建配置。</summary> |
| `DateTime StartTimeUtc` | 87 | summary>Profile 开始时间 (UTC)。</summary> |
| `DateTime EndTimeUtc` | 90 | summary>Profile 结束时间 (UTC)。</summary> |
| `double TotalDurationMs` | 93 | summary>总耗时 (毫秒)。</summary> |
| `Dictionary<string, double> PhaseTimingsMs` | 96 | summary>各阶段耗时 (毫秒)。</summary> |
| `List<BuildTaskProfile> Tasks` | 99 | summary>所有任务 Profile 列表。</summary> |
| `int TotalTaskCount` | 102 | summary>总任务数。</summary> |
| `int SuccessCount` | 105 | summary>成功任务数。</summary> |
| `int FailedCount` | 108 | summary>失败任务数。</summary> |
| `long PeakProcessMemoryBytes` | 111 | summary>峰值进程内存 (字节)。</summary> |
| `long PeakGcMemoryBytes` | 114 | summary>峰值 GC 内存 (字节)。</summary> |
| `int CpuCoreCount` | 117 | summary>CPU 核心数。</summary> |
| `double CpuUtilization` | 120 | summary>CPU 利用率 (0.0 ~ 1.0，估算)。</summary> |

#### `YamaEngine.Build.BuildBottleneckReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/BuildProfilerSystem.cs:132`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 构建瓶颈报告。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<BuildTaskProfile> SlowestTasks` | 135 | summary>最慢的 N 个任务（按耗时降序）。</summary> |
| `List<(string Phase, double TotalMs)> SlowestPhases` | 138 | summary>最慢的阶段（按阶段名分组求和）。</summary> |
| `List<BuildTaskProfile> IoHeavyTasks` | 141 | summary>IO 等待最严重的任务。</summary> |
| `List<BuildTaskProfile> MemoryHeavyTasks` | 144 | summary>内存峰值最高的任务。</summary> |
| `List<BuildTaskProfile> CpuIdleTasks` | 147 | summary>CPU 利用率最低的任务（可能是 IO 瓶颈）。</summary> |
| `List<string> Recommendations` | 150 | summary>瓶颈建议。</summary> |

#### `YamaEngine.Build.BuildTimeRecord`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/BuildProfilerSystem.cs:160`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 单次构建的时间记录。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DateTime TimestampUtc` | 162 |  |
| `string ProjectName` | 163 |  |
| `string Platform` | 164 |  |
| `string BuildConfig` | 165 |  |
| `double TotalDurationMs` | 166 |  |
| `int AssetCount` | 167 |  |
| `bool Success` | 168 |  |
| `Dictionary<string, double> PhaseTimingsMs` | 169 |  |

#### `YamaEngine.Build.BuildProfiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/BuildProfilerSystem.cs:179`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / yama引擎构建性能分析器。追踪构建任务、识别瓶颈、记录历史趋势、生成报告。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BuildProfiler(string? historyDirectory = null)` | 188 |  |
| `BuildProfileData BeginProfile(string projectName, string platform, string buildConfig)` | 196 | summary>开始一次构建 Profile。</summary> |
| `BuildProfileData EndProfile()` | 211 | summary>结束当前构建 Profile。</summary> |
| `void RecordTask(BuildTaskProfile task)` | 244 | summary>记录单个构建任务。</summary> |
| `Stopwatch BeginPhase(string phaseName)` | 251 | summary>开始计时构建阶段。</summary> |
| `void EndPhase(string phaseName, Stopwatch sw)` | 258 | summary>结束计时构建阶段并记录。</summary> |
| `BuildBottleneckReport AnalyzeBottlenecks(BuildProfileData profile)` | 269 | summary>分析瓶颈。</summary> |
| `List<BuildTimeRecord> GetTimeTrend(int lastN = 20)` | 347 | summary>获取构建时间趋势（最近 N 次）。</summary> |
| `Dictionary<string, (double OldMs, double NewMs, double DeltaMs, double DeltaPercent)> CompareBuilds(` | 356 | summary>对比两次构建的各阶段耗时。</summary> |
| `string GenerateJsonReport(BuildProfileData profile, BuildBottleneckReport? bottleneck = null)` | 375 | summary>生成 JSON 报告。</summary> |
| `string GenerateHtmlReport(BuildProfileData profile, BuildBottleneckReport? bottleneck = null)` | 405 | summary>生成 HTML 报告。</summary> |
| `void SaveReport(BuildProfileData profile, string? directory = null)` | 448 | summary>保存报告到文件。</summary> |

### 源文件 `YamaEngine/Build/CookingSystem.cs`

该文件 1226 行；下列 15 个类型声明。
文件级 using（12）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Security.Cryptography`, `System.Text`, `System.Text.Json`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.Assets`

#### `YamaEngine.Build.CookPlatform`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/CookingSystem.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / Cook 目标平台枚举。涵盖所有yama引擎支持的目标平台。 / /summary>

#### `YamaEngine.Build.CookTextureFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/CookingSystem.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 纹理压缩格式枚举，用于 Cook 阶段的目标格式选择。 / /summary>

#### `YamaEngine.Build.CookCommandType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/CookingSystem.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / Cook 指令类型。描述一次 Cook 操作的范围与策略。 / /summary>

#### `YamaEngine.Build.CookAssetStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/CookingSystem.cs:102`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 单个资产的 Cook 状态。 / /summary>

#### `YamaEngine.Build.CookConfiguration`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/CookingSystem.cs:121`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / Cook 配置。描述一次完整 Cook 操作的全部参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CookPlatform Platform` | 124 | summary>目标平台。</summary> |
| `string OutputDirectory` | 127 | summary>Cook 输出根目录。</summary> |
| `string AssetRootDirectory` | 130 | summary>项目资产根目录（源资产位置）。</summary> |
| `bool EnableCompression` | 133 | summary>是否启用压缩。</summary> |
| `bool GenerateLOD` | 136 | summary>是否生成 LOD 链（网格）。</summary> |
| `CookTextureFormat? TextureFormatOverride` | 139 | summary>纹理目标格式 (None = 按平台自动选择)。</summary> |
| `bool CompileAllShaderVariants` | 142 | summary>着色器是否编译所有变体。</summary> |
| `List<string> ShaderVariantMacros` | 145 | summary>着色器变体宏定义列表。</summary> |
| `int MaxParallelWorkers` | 148 | summary>最大并行 Worker 数量。</summary> |
| `int MaxTextureResolution` | 151 | summary>纹理最大分辨率（超出则缩放）。</summary> |
| `int MeshLODCount` | 154 | summary>网格 LOD 数量。</summary> |
| `int AudioQuality` | 157 | summary>音频编码质量 (0-100)。</summary> |
| `bool Incremental` | 160 | summary>是否启用增量 Cook（文件哈希对比）。</summary> |
| `string? CacheDirectory` | 163 | summary>构建缓存目录（用于增量检测）。</summary> |
| `bool ShippingBuild` | 166 | summary>是否为发布构建（去除调试信息）。</summary> |
| `CookTextureFormat GetTextureFormat()` | 169 | summary>根据平台自动选择最优纹理格式。</summary> |

#### `YamaEngine.Build.CookCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/CookingSystem.cs:188`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / Cook 指令。描述要 Cook 的内容与策略。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CookCommandType Type` | 191 | summary>指令类型。</summary> |
| `string? LevelPath` | 194 | summary>关卡/场景路径（CookLevel 时使用）。</summary> |
| `List<string>? AssetPaths` | 197 | summary>指定资产路径列表（CookSpecific 时使用）。</summary> |
| `bool CleanOutputFirst` | 200 | summary>是否清理输出目录后再 Cook。</summary> |
| `CookConfiguration? Configuration` | 203 | summary>关联的 Cook 配置。</summary> |

#### `YamaEngine.Build.CookedAssetResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/CookingSystem.cs:213`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 单个资产的 Cook 结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SourcePath` | 216 | summary>资产源路径。</summary> |
| `string OutputPath` | 219 | summary>资产输出路径。</summary> |
| `CookAssetStatus Status` | 222 | summary>Cook 状态。</summary> |
| `double DurationMs` | 225 | summary>处理耗时 (毫秒)。</summary> |
| `long SourceSizeBytes` | 228 | summary>源文件大小 (字节)。</summary> |
| `long OutputSizeBytes` | 231 | summary>输出文件大小 (字节)。</summary> |
| `float CompressionRatio` | 234 | summary>压缩率 (输出/源, <1 表示变小)。</summary> |
| `string? Error` | 237 | summary>错误信息（如果失败）。</summary> |
| `List<string> Warnings` | 240 | summary>警告信息列表。</summary> |

#### `YamaEngine.Build.CookResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/CookingSystem.cs:246`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 完整 Cook 操作结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 249 | summary>是否成功（全部资产 Cook 成功）。</summary> |
| `CookPlatform Platform` | 252 | summary>目标平台。</summary> |
| `string OutputDirectory` | 255 | summary>Cook 输出目录。</summary> |
| `double TotalDurationMs` | 258 | summary>总耗时 (毫秒)。</summary> |
| `int TotalAssets` | 261 | summary>处理的资产总数。</summary> |
| `int SuccessCount` | 264 | summary>成功数量。</summary> |
| `int CachedCount` | 267 | summary>缓存命中数量。</summary> |
| `int FailedCount` | 270 | summary>失败数量。</summary> |
| `int SkippedCount` | 273 | summary>跳过数量。</summary> |
| `long TotalSourceSizeBytes` | 276 | summary>源文件总大小 (字节)。</summary> |
| `long TotalOutputSizeBytes` | 279 | summary>输出文件总大小 (字节)。</summary> |
| `List<CookedAssetResult> AssetResults` | 282 | summary>各资产 Cook 结果列表。</summary> |
| `List<string> Warnings` | 285 | summary>全部警告。</summary> |
| `List<string> Errors` | 288 | summary>全部错误。</summary> |
| `string? LogFilePath` | 291 | summary>Cook 日志路径。</summary> |

#### `YamaEngine.Build.CookWorker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/CookingSystem.cs:302`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / Cook 工作单元。从队列中取出待处理资产，执行 Cook 后汇报结果。 / 支持多线程并行处理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ProcessedCount` | 312 | summary>该 Worker 已处理资产数量。</summary> |
| `CookWorker(` | 314 |  |
| `void Run()` | 331 | summary>启动 Worker 处理循环。</summary> |

#### `YamaEngine.Build.CookWorkItem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/CookingSystem.cs:539`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 单个 Cook 工作项，包含源资产信息与目标路径。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SourcePath` | 542 | summary>资产源路径。</summary> |
| `string OutputPath` | 545 | summary>Cook 输出路径。</summary> |
| `AssetType AssetType` | 548 | summary>资产类型。</summary> |
| `string ContentHash` | 551 | summary>资产内容哈希 (SHA256)，用于增量 Cook。</summary> |
| `string ConfigSignature` | 554 | summary>Cook 配置签名 (平台+设置哈希)，用于缓存键。</summary> |

#### `YamaEngine.Build.CookLogLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/CookingSystem.cs:564`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / Cook 日志级别。 / /summary>

#### `YamaEngine.Build.CookLogEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/CookingSystem.cs:575`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / Cook 日志条目。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DateTime Timestamp` | 577 |  |
| `CookLogLevel Level` | 578 |  |
| `string Message` | 579 |  |
| `string? AssetPath` | 580 |  |
| `int WorkerId` | 581 |  |

#### `YamaEngine.Build.CookLogger`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/CookingSystem.cs:587`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / Cook 日志收集器。线程安全地收集日志条目，支持持久化。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntryCount` | 593 | summary>日志条目总数。</summary> |
| `void Log(CookLogLevel level, string message, string? assetPath = null, int workerId = -1)` | 596 | summary>记录一条日志。</summary> |
| `void SaveToFile(string path)` | 608 | summary>将日志保存到文件。</summary> |

#### `YamaEngine.Build.CookProgress`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/CookingSystem.cs:645`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / Cook 进度报告。用于 UI 展示 Cook 进度。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string CurrentPhase` | 648 | summary>当前阶段名称。</summary> |
| `int TotalAssets` | 651 | summary>总资产数量。</summary> |
| `int ProcessedAssets` | 654 | summary>已处理数量。</summary> |
| `double Progress` | 657 | summary>进度百分比 (0.0 ~ 1.0)。</summary> |
| `double ElapsedMs` | 660 | summary>已用时间 (毫秒)。</summary> |
| `double EstimatedRemainingMs` | 663 | summary>预估剩余时间 (毫秒)。</summary> |
| `string? CurrentAssetPath` | 666 | summary>当前正在处理的资产路径。</summary> |
| `double AssetsPerSecond` | 669 | summary>当前处理速度 (资产/秒)。</summary> |
| `delegate void CookProgressDelegate(CookProgress progress)` | 675 | summary> |

#### `YamaEngine.Build.CookingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/CookingSystem.cs:685`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / yama引擎资产烘焙系统核心。 / 负责：收集待 Cook 资产 -> 增量检测 -> 并行处理 -> 结果汇总 -> 报告生成。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsCooking` | 699 | summary>当前 Cook 是否正在运行。</summary> |
| `void CancelCook()` | 702 | summary>取消当前 Cook 操作。</summary> |
| `CookResult Execute(CookCommand command, CookProgressDelegate? progressCallback = null)` | 710 | summary> |
| `string ContentHash` | 1198 |  |
| `string OutputPath` | 1199 |  |
| `DateTime Timestamp` | 1200 |  |
| `string Platform` | 1206 |  |
| `DateTime CookedAtUtc` | 1207 |  |
| `int TotalAssets` | 1208 |  |
| `int SuccessCount` | 1209 |  |
| `int CachedCount` | 1210 |  |
| `int FailedCount` | 1211 |  |
| `long TotalSourceSizeBytes` | 1212 |  |
| `long TotalOutputSizeBytes` | 1213 |  |
| `double DurationMs` | 1214 |  |
| `List<CookManifestEntry> Assets` | 1215 |  |
| `string SourcePath` | 1220 |  |
| `string OutputPath` | 1221 |  |
| `long SizeBytes` | 1222 |  |
| `string Hash` | 1223 |  |

### 源文件 `YamaEngine/Build/DeploySystem.cs`

该文件 908 行；下列 11 个类型声明。
文件级 using（12）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Net`, `System.Security.Cryptography`, `System.Text`, `System.Text.Json`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Build.DeployTarget`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/DeploySystem.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 部署目标类型。 / /summary>

#### `YamaEngine.Build.DeployConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/DeploySystem.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 部署配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DeployTarget TargetType` | 51 | summary>部署目标类型。</summary> |
| `string TargetAddress` | 54 | summary>目标地址/路径。</summary> |
| `int Port` | 57 | summary>目标端口。</summary> |
| `string? Username` | 60 | summary>用户名。</summary> |
| `string? Password` | 63 | summary>密码。</summary> |
| `string RemotePath` | 66 | summary>远程路径（部署到服务器上的目标路径）。</summary> |
| `bool EnableCompression` | 69 | summary>是否启用压缩传输。</summary> |
| `bool EnableVerification` | 72 | summary>是否启用完整性校验（部署后验证）。</summary> |
| `string HashAlgorithm` | 75 | summary>校验算法 (MD5/SHA256)。</summary> |
| `bool Incremental` | 78 | summary>是否启用增量部署（仅传输变更文件）。</summary> |
| `string? LastDeployManifestPath` | 81 | summary>上次部署的清单路径（用于增量比对）。</summary> |
| `int MaxParallelTransfers` | 84 | summary>最大并行传输数。</summary> |
| `int TimeoutMs` | 87 | summary>超时时间 (毫秒)。</summary> |
| `bool BackupBeforeDeploy` | 90 | summary>部署前是否备份现有版本。</summary> |
| `int MaxRetries` | 93 | summary>最大重试次数。</summary> |
| `Dictionary<string, string>? CustomHeaders` | 96 | summary>自定义 HTTP Headers。</summary> |
| `Dictionary<string, string> Metadata` | 99 | summary>自定义元数据。</summary> |

#### `YamaEngine.Build.DeployFileResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/DeploySystem.cs:109`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 单文件部署结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FilePath` | 112 | summary>文件相对路径。</summary> |
| `bool Success` | 115 | summary>是否成功。</summary> |
| `long TransferredBytes` | 118 | summary>传输大小 (字节)。</summary> |
| `double DurationMs` | 121 | summary>传输耗时 (毫秒)。</summary> |
| `double SpeedMbps` | 124 | summary>传输速度 (MB/s)。</summary> |
| `bool Skipped` | 127 | summary>是否为增量跳过（文件未变更）。</summary> |
| `string? Error` | 130 | summary>错误信息。</summary> |
| `bool VerificationPassed` | 133 | summary>校验是否通过。</summary> |

#### `YamaEngine.Build.DeployResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/DeploySystem.cs:139`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 部署任务结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DeployTarget Target` | 142 | summary>部署目标。</summary> |
| `string TargetAddress` | 145 | summary>目标地址。</summary> |
| `bool Success` | 148 | summary>是否成功。</summary> |
| `double TotalDurationMs` | 151 | summary>总耗时 (毫秒)。</summary> |
| `int TotalFiles` | 154 | summary>传输文件总数。</summary> |
| `int SuccessCount` | 157 | summary>成功文件数。</summary> |
| `int SkippedCount` | 160 | summary>跳过文件数（增量）。</summary> |
| `int FailedCount` | 163 | summary>失败文件数。</summary> |
| `long TotalTransferredBytes` | 166 | summary>总传输大小 (字节)。</summary> |
| `List<DeployFileResult> FileResults` | 169 | summary>各文件结果。</summary> |
| `List<string> Errors` | 172 | summary>错误列表。</summary> |
| `List<string> Warnings` | 175 | summary>警告列表。</summary> |

#### `YamaEngine.Build.DeployMethod`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Build/DeploySystem.cs:185`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 部署方法基类。定义部署操作的通用接口。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract string MethodName` | 188 | summary>部署方法名称。</summary> |
| `abstract DeployTarget SupportedTarget` | 191 | summary>支持的部署目标类型。</summary> |
| `abstract Task<bool> ConnectAsync(DeployConfig config)` | 194 | summary>连接到部署目标。</summary> |
| `abstract Task<DeployFileResult> UploadFileAsync(DeployConfig config, string localPath, string remotePath, CancellationToken ct)` | 197 | summary>上传单个文件。</summary> |
| `abstract Task<bool> DeleteFileAsync(DeployConfig config, string remotePath, CancellationToken ct)` | 200 | summary>删除远程文件。</summary> |
| `abstract Task<bool> VerifyFileAsync(DeployConfig config, string remotePath, string expectedHash, CancellationToken ct)` | 203 | summary>验证远程文件完整性。</summary> |
| `abstract Task DisconnectAsync()` | 206 | summary>断开连接。</summary> |
| `abstract Task<bool> FileExistsAsync(DeployConfig config, string remotePath, CancellationToken ct)` | 209 | summary>检查文件是否存在于远程。</summary> |

#### `YamaEngine.Build.LocalDeploy`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/DeploySystem.cs:215`
- 继承/泛型尾缀：`: DeployMethod`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 本地目录部署。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string MethodName` | 217 |  |
| `override DeployTarget SupportedTarget` | 218 |  |
| `override Task<bool> ConnectAsync(DeployConfig config)` | 220 |  |
| `override Task<DeployFileResult> UploadFileAsync(DeployConfig config, string localPath, string remotePath, CancellationToken ct)` | 227 |  |
| `override Task<bool> DeleteFileAsync(DeployConfig config, string remotePath, CancellationToken ct)` | 252 |  |
| `override Task<bool> VerifyFileAsync(DeployConfig config, string remotePath, string expectedHash, CancellationToken ct)` | 267 |  |
| `override Task DisconnectAsync()` | 275 |  |
| `override Task<bool> FileExistsAsync(DeployConfig config, string remotePath, CancellationToken ct)` | 277 |  |

#### `YamaEngine.Build.LANDeploy`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/DeploySystem.cs:324`
- 继承/泛型尾缀：`: DeployMethod`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 局域网部署（发现+传输）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string MethodName` | 326 |  |
| `override DeployTarget SupportedTarget` | 327 |  |
| `List<LANDevice> DiscoveredDevices` | 330 | summary>发现的局域网设备列表。</summary> |
| `override Task<bool> ConnectAsync(DeployConfig config)` | 332 |  |
| `override Task<DeployFileResult> UploadFileAsync(DeployConfig config, string localPath, string remotePath, CancellationToken ct)` | 343 |  |
| `override Task<bool> DeleteFileAsync(DeployConfig config, string remotePath, CancellationToken ct)` | 370 |  |
| `override Task<bool> VerifyFileAsync(DeployConfig config, string remotePath, string expectedHash, CancellationToken ct)` | 371 |  |
| `override Task DisconnectAsync()` | 372 |  |
| `override Task<bool> FileExistsAsync(DeployConfig config, string remotePath, CancellationToken ct)` | 373 |  |

#### `YamaEngine.Build.FTPDeploy`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/DeploySystem.cs:406`
- 继承/泛型尾缀：`: DeployMethod`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / FTP 部署。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string MethodName` | 408 |  |
| `override DeployTarget SupportedTarget` | 409 |  |
| `override Task<bool> ConnectAsync(DeployConfig config)` | 411 |  |
| `override async Task<DeployFileResult> UploadFileAsync(DeployConfig config, string localPath, string remotePath, CancellationToken ct)` | 417 |  |
| `override Task<bool> DeleteFileAsync(DeployConfig config, string remotePath, CancellationToken ct)` | 451 |  |
| `override Task<bool> VerifyFileAsync(DeployConfig config, string remotePath, string expectedHash, CancellationToken ct)` | 469 |  |
| `override Task DisconnectAsync()` | 475 |  |
| `override Task<bool> FileExistsAsync(DeployConfig config, string remotePath, CancellationToken ct)` | 477 |  |

#### `YamaEngine.Build.HTTPDeploy`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/DeploySystem.cs:499`
- 继承/泛型尾缀：`: DeployMethod`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / HTTP 分块上传部署。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string MethodName` | 501 |  |
| `override DeployTarget SupportedTarget` | 502 |  |
| `override Task<bool> ConnectAsync(DeployConfig config)` | 504 |  |
| `override async Task<DeployFileResult> UploadFileAsync(DeployConfig config, string localPath, string remotePath, CancellationToken ct)` | 509 |  |
| `override Task<bool> DeleteFileAsync(DeployConfig config, string remotePath, CancellationToken ct)` | 552 |  |
| `override Task<bool> VerifyFileAsync(DeployConfig config, string remotePath, string expectedHash, CancellationToken ct)` | 567 |  |
| `override Task DisconnectAsync()` | 568 |  |
| `override Task<bool> FileExistsAsync(DeployConfig config, string remotePath, CancellationToken ct)` | 569 |  |

#### `YamaEngine.Build.LANDevice`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/DeploySystem.cs:592`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 局域网设备信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string HostName` | 595 | summary>主机名。</summary> |
| `string IPAddress` | 598 | summary>IP 地址。</summary> |
| `int Port` | 601 | summary>端口。</summary> |
| `bool IsAvailable` | 604 | summary>是否可用。</summary> |
| `delegate void DeployProgressDelegate(string filePath, long transferredBytes, long totalBytes, double progress)` | 614 | summary> |

#### `YamaEngine.Build.DeployManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/DeploySystem.cs:619`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / yama引擎部署管理器。支持多目标并行部署、增量部署、验证与回滚。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DeployManager(string? historyDir = null)` | 626 |  |
| `void RegisterTarget(string name, DeployConfig config)` | 641 | summary>注册部署目标。</summary> |
| `void SetProgressCallback(DeployProgressDelegate callback)` | 647 | summary>设置进度回调。</summary> |
| `async Task<List<DeployResult>> DeployAllAsync(string sourceDirectory, CancellationToken ct = default)` | 655 | summary> |
| `async Task<DeployResult> DeployToTargetAsync(string targetName, DeployConfig config, string sourceDirectory, CancellationToken ct = default)` | 667 | summary> |
| `async Task<bool> RollbackAsync(string targetName, CancellationToken ct = default)` | 817 | summary> |

### 源文件 `YamaEngine/Build/HotUpdateSystem.cs`

该文件 642 行；下列 14 个类型声明。
文件级 using（11）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Security.Cryptography`, `System.Text`, `System.Text.Json`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Build.PatchFileChangeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/HotUpdateSystem.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>文件变更类型。</summary>

#### `YamaEngine.Build.HotUpdateConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/HotUpdateSystem.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>热更新配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string CurrentVersion` | 28 |  |
| `string ServerUrl` | 29 |  |
| `string? VerifyKey` | 30 |  |
| `bool AutoDownload` | 31 |  |
| `int DownloadTimeoutMs` | 32 |  |
| `int MaxParallelDownloads` | 33 |  |
| `string PatchStorageDirectory` | 34 |  |
| `string BackupDirectory` | 35 |  |
| `string TempDownloadDirectory` | 36 |  |
| `bool EnableResume` | 37 |  |
| `int ChunkSize` | 38 |  |

#### `YamaEngine.Build.PatchFileEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/HotUpdateSystem.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>单个文件的变更信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PatchFileChangeType ChangeType` | 44 |  |
| `string FilePath` | 45 |  |
| `string NewHash` | 46 |  |
| `string OldHash` | 47 |  |
| `long SizeBytes` | 48 |  |
| `string DownloadUrl` | 49 |  |
| `string? NewFilePath` | 50 |  |

#### `YamaEngine.Build.PatchManifest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/HotUpdateSystem.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>版本差异补丁清单。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FormatVersion` | 56 |  |
| `string FromVersion` | 57 |  |
| `string ToVersion` | 58 |  |
| `DateTime GeneratedAtUtc` | 59 |  |
| `long TotalPatchSizeBytes` | 60 |  |
| `List<PatchFileEntry> Files` | 61 |  |
| `int DownloadFileCount` | 64 | summary>需要下载的文件数（排除删除）。</summary> |
| `string ToJson()` | 66 |  |
| `static PatchManifest FromJson(string json)` | 67 |  |
| `void Save(string path)` | 68 |  |
| `static PatchManifest Load(string path)` | 69 |  |

#### `YamaEngine.Build.PatchGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/HotUpdateSystem.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 补丁生成器。对比两个版本的文件清单，生成差异补丁。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PatchManifest Generate(string fromVersion, string toVersion, string oldDir, string newDir, string serverUrl)` | 82 | summary>生成差异补丁。</summary> |

#### `YamaEngine.Build.DownloadFileState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/HotUpdateSystem.cs:152`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>单文件下载状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FilePath` | 154 |  |
| `string DownloadUrl` | 155 |  |
| `long TotalBytes` | 156 |  |
| `long DownloadedBytes` | 157 |  |
| `double Progress` | 158 |  |
| `DownloadStatus Status` | 159 |  |
| `string? Error` | 160 |  |
| `string TempFilePath` | 161 |  |

#### `YamaEngine.Build.DownloadStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/HotUpdateSystem.cs:164`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Build`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `delegate void DownloadProgressDelegate(DownloadFileState state)` | 167 | summary>下载进度回调。</summary> |

#### `YamaEngine.Build.PatchDownloadResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/HotUpdateSystem.cs:170`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>下载结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 172 |  |
| `int TotalFiles` | 173 |  |
| `int CompletedFiles` | 174 |  |
| `int FailedFiles` | 175 |  |
| `long TotalDownloadedBytes` | 176 |  |
| `double TotalDurationMs` | 177 |  |
| `List<DownloadFileState> FileStates` | 178 |  |
| `List<string> Errors` | 179 |  |

#### `YamaEngine.Build.PatchDownloader`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/HotUpdateSystem.cs:185`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 补丁下载器。支持断点续传、多线程并行下载、进度追踪与完整性校验。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PatchDownloader(HotUpdateConfig config)` | 190 |  |
| `void SetProgressCallback(DownloadProgressDelegate callback)` | 191 |  |
| `async Task<PatchDownloadResult> DownloadAsync(PatchManifest manifest, CancellationToken ct = default)` | 194 | summary>下载补丁中的所有文件。</summary> |

#### `YamaEngine.Build.PatchInstallResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/HotUpdateSystem.cs:347`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>安装结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 349 |  |
| `int InstalledFiles` | 350 |  |
| `int DeletedFiles` | 351 |  |
| `int FailedFiles` | 352 |  |
| `List<string> Errors` | 353 |  |

#### `YamaEngine.Build.PatchInstaller`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/HotUpdateSystem.cs:359`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 补丁安装器。执行流程：备份 → 替换 → 验证 → 清理。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PatchInstaller(HotUpdateConfig config)` | 363 |  |
| `PatchInstallResult Install(PatchManifest manifest, string installRoot, string downloadedDir)` | 366 | summary>安装补丁。</summary> |
| `bool Rollback(string installRoot)` | 453 | summary>版本回滚：从备份还原。</summary> |
| `void Cleanup()` | 471 | summary>清理临时下载文件与备份。</summary> |

#### `YamaEngine.Build.UpdateCheckResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/HotUpdateSystem.cs:524`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>更新检查结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool UpdateAvailable` | 526 |  |
| `string LatestVersion` | 527 |  |
| `string CurrentVersion` | 528 |  |
| `long PatchSizeBytes` | 529 |  |
| `string PatchDescription` | 530 |  |
| `PatchManifest? Manifest` | 531 |  |

#### `YamaEngine.Build.HotUpdateState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/HotUpdateSystem.cs:535`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary>热更新状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `delegate void HotUpdateStateDelegate(HotUpdateState state, string message)` | 538 | summary>热更新状态变更回调。</summary> |

#### `YamaEngine.Build.HotUpdateManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/HotUpdateSystem.cs:543`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 热更新管理器。完整流程：检查更新 → 下载 → 安装 → 清理/重启。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HotUpdateState CurrentState` | 549 |  |
| `HotUpdateManager(HotUpdateConfig config)` | 551 |  |
| `void SetStateCallback(HotUpdateStateDelegate callback)` | 556 |  |
| `async Task<UpdateCheckResult> CheckForUpdateAsync()` | 565 | summary>检查服务器是否有可用更新。</summary> |
| `async Task<bool> ExecuteUpdateAsync(PatchManifest manifest, string installRoot, CancellationToken ct = default)` | 608 | summary>执行完整的热更新流程。</summary> |

### 源文件 `YamaEngine/Build/PackageSystem.cs`

该文件 886 行；下列 5 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Text`, `System.Text.Json`, `System.Text.Json.Serialization`, `YamaEngine.Diagnostics`

#### `YamaEngine.Build.PackageArchitecture`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/PackageSystem.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 目标架构。 / /summary>

#### `YamaEngine.Build.PackageConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/PackageSystem.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 打包配置。描述一次打包操作的全部参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ProjectName` | 42 | summary>项目名称。</summary> |
| `string Version` | 45 | summary>项目版本号。</summary> |
| `int VersionCode` | 48 | summary>版本码 (整数, 用于 Android/iOS)。</summary> |
| `CookPlatform TargetPlatform` | 51 | summary>目标平台。</summary> |
| `PackageArchitecture Architecture` | 54 | summary>目标架构。</summary> |
| `bool Shipping` | 57 | summary>是否为发布构建（去除调试信息）。</summary> |
| `bool Debug` | 60 | summary>是否为调试构建（包含调试符号和 Profiler）。</summary> |
| `string? IconPath` | 63 | summary>项目图标路径 (.png/.ico)。</summary> |
| `string CookedAssetsDirectory` | 66 | summary>Cook 后资产目录（CookingSystem 输出目录）。</summary> |
| `string RuntimeBinaryDirectory` | 69 | summary>运行时二进制目录。</summary> |
| `string OutputDirectory` | 72 | summary>输出根目录。</summary> |
| `string Description` | 75 | summary>项目描述。</summary> |
| `string CompanyName` | 78 | summary>公司/组织名称。</summary> |
| `string Copyright` | 81 | summary>Copyright 信息。</summary> |
| `string BundleIdentifier` | 84 | summary>Bundle ID (用于 Android/iOS)。</summary> |
| `string AndroidActivityClass` | 87 | summary>Android Activity 类名。</summary> |
| `int AndroidMinSdk` | 90 | summary>Android 最小 SDK 版本。</summary> |
| `int AndroidTargetSdk` | 93 | summary>Android 目标 SDK 版本。</summary> |
| `string HtmlTitle` | 96 | summary>HTML5 页面标题。</summary> |
| `int HtmlCanvasWidth` | 99 | summary>HTML5 Canvas 分辨率宽度。</summary> |
| `int HtmlCanvasHeight` | 102 | summary>HTML5 Canvas 分辨率高度。</summary> |
| `List<string> AdditionalDlls` | 105 | summary>额外 DLL 依赖列表。</summary> |
| `Dictionary<string, string> CustomConfig` | 108 | summary>自定义配置键值对。</summary> |
| `bool EnableCrashReporting` | 111 | summary>是否启用崩溃上报 (打包时生成 CrashReporterConfig.json)。</summary> |
| `string CrashReportsDirectory` | 114 | summary>崩溃报告输出目录 (包内相对路径)。</summary> |
| `string? CrashReportEndpoint` | 117 | summary>崩溃上报远端端点 (可选; 为空则仅本地落盘)。</summary> |

#### `YamaEngine.Build.PackageResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/PackageSystem.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 打包结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 130 | summary>是否成功。</summary> |
| `string OutputDirectory` | 133 | summary>输出目录。</summary> |
| `string PackageFormat` | 136 | summary>打包格式描述。</summary> |
| `string ExecutablePath` | 139 | summary>主可执行文件路径（桌面平台）。</summary> |
| `double TotalDurationMs` | 142 | summary>总耗时 (毫秒)。</summary> |
| `long TotalSizeBytes` | 145 | summary>输出总大小 (字节)。</summary> |
| `int FileCount` | 148 | summary>包含的文件数量。</summary> |
| `Dictionary<string, double> PhaseTimingsMs` | 151 | summary>各阶段耗时 (毫秒)。</summary> |
| `PackageValidationResult? Validation` | 154 | summary>验证结果。</summary> |
| `List<string> Warnings` | 157 | summary>警告列表。</summary> |
| `List<string> Errors` | 160 | summary>错误列表。</summary> |
| `bool CrashReportingEnabled` | 163 | summary>崩溃上报是否已集成。</summary> |
| `string CrashReportConfigPath` | 166 | summary>崩溃上报配置文件路径 (包内)。</summary> |
| `string CrashReportConfigJson` | 169 | summary>崩溃上报配置文件内容 (验证用)。</summary> |

#### `YamaEngine.Build.PackageValidationResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/PackageSystem.cs:175`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 打包验证结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsValid` | 178 | summary>验证是否全部通过。</summary> |
| `bool IntegrityCheckPassed` | 181 | summary>完整性校验通过。</summary> |
| `bool DependencyCheckPassed` | 184 | summary>依赖检查通过。</summary> |
| `bool ExecutableExists` | 187 | summary>可执行文件存在。</summary> |
| `bool RuntimeDllsComplete` | 190 | summary>运行时 DLL 完整。</summary> |
| `bool AssetsComplete` | 193 | summary>资产文件完整。</summary> |
| `List<string> MissingFiles` | 196 | summary>缺少的文件列表。</summary> |
| `List<string> FailedFiles` | 199 | summary>校验失败的文件列表。</summary> |

#### `YamaEngine.Build.PackageBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/PackageSystem.cs:210`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / yama引擎打包构建器。 / 流程：Cook资产 -> 复制运行时 -> 复制依赖DLL -> 生成配置文件 -> 创建启动器 -> 打包压缩 -> 验证。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PackageResult Build(PackageConfig config)` | 221 | summary> |
| `string ProjectName` | 872 |  |
| `string Version` | 873 |  |
| `string Platform` | 874 |  |
| `DateTime GeneratedAtUtc` | 875 |  |
| `List<PackageFileEntry> Files` | 876 |  |
| `string Path` | 881 |  |
| `string Hash` | 882 |  |
| `long SizeBytes` | 883 |  |

### 源文件 `YamaEngine/Build/PlatformAbstractionLayer.cs`

该文件 657 行；下列 9 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Runtime.InteropServices`

#### `YamaEngine.Build.RuntimePlatform`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/PlatformAbstractionLayer.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 平台类型枚举（运行时检测）。 / /summary>

#### `YamaEngine.Build.SystemArchitecture`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/PlatformAbstractionLayer.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 系统架构枚举。 / /summary>

#### `YamaEngine.Build.PlatformInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/PlatformAbstractionLayer.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 平台信息。描述当前运行环境的硬件与操作系统信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RuntimePlatform Platform` | 52 | summary>运行时平台。</summary> |
| `SystemArchitecture Architecture` | 55 | summary>系统架构。</summary> |
| `string OSName` | 58 | summary>操作系统名称。</summary> |
| `string OSVersion` | 61 | summary>操作系统版本。</summary> |
| `long TotalPhysicalMemoryBytes` | 64 | summary>总物理内存 (字节)。</summary> |
| `long AvailableMemoryBytes` | 67 | summary>可用物理内存 (字节)。</summary> |
| `int ProcessorCount` | 70 | summary>逻辑 CPU 核心数。</summary> |
| `string CpuName` | 73 | summary>CPU 名称。</summary> |
| `List<GpuInfo> Gpus` | 76 | summary>GPU 信息列表。</summary> |
| `bool Is64BitProcess` | 79 | summary>是否为 64 位进程。</summary> |
| `bool Is64BitOS` | 82 | summary>是否为 64 位操作系统。</summary> |
| `string CurrentDirectory` | 85 | summary>进程当前工作目录。</summary> |
| `string UserHomeDirectory` | 88 | summary>用户主目录。</summary> |

#### `YamaEngine.Build.GpuInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/PlatformAbstractionLayer.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / GPU 信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 97 | summary>GPU 名称。</summary> |
| `string DriverVersion` | 100 | summary>GPU 驱动版本。</summary> |
| `long DedicatedMemoryBytes` | 103 | summary>显存大小 (字节)。</summary> |
| `string Vendor` | 106 | summary>供应商 (NVIDIA/AMD/Intel/Apple/Qualcomm)。</summary> |
| `string DeviceId` | 109 | summary>GPU ID / 设备 ID。</summary> |

#### `YamaEngine.Build.PlatformCapabilities`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/PlatformAbstractionLayer.cs:115`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 平台特性能力。描述当前平台支持的图形/计算特性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool SupportsComputeShader` | 118 | summary>是否支持 Compute Shader。</summary> |
| `bool SupportsMeshShader` | 121 | summary>是否支持 Mesh Shader。</summary> |
| `bool SupportsRayTracing` | 124 | summary>是否支持 Ray Tracing (硬件光线追踪)。</summary> |
| `bool SupportsVariableRateShading` | 127 | summary>是否支持 Variable Rate Shading (VRS)。</summary> |
| `bool SupportsSamplerFeedback` | 130 | summary>是否支持 Sampler Feedback。</summary> |
| `bool SupportsVR` | 133 | summary>是否支持 VR。</summary> |
| `bool SupportsStereoRendering` | 136 | summary>是否支持立体渲染 (3D)。</summary> |
| `bool SupportsTessellation` | 139 | summary>是否支持 Tessellation Shader。</summary> |
| `bool SupportsGeometryShader` | 142 | summary>是否支持 Geometry Shader。</summary> |
| `int MaxTextureSize` | 145 | summary>最大纹理尺寸。</summary> |
| `int MaxAnisotropy` | 148 | summary>最大各向异性过滤等级。</summary> |
| `int MaxTexture3DSize` | 151 | summary>最大 3D 纹理尺寸。</summary> |
| `int MaxTextureArrayLayers` | 154 | summary>最大纹理数组层数。</summary> |
| `(int X, int Y, int Z) MaxComputeThreadGroupSize` | 157 | summary>最大 Compute Shader 线程组 (X, Y, Z)。</summary> |
| `int MaxRenderTargets` | 160 | summary>最大 Render Target 数。</summary> |
| `long DedicatedMemoryBudgetBytes` | 163 | summary>显存预算 (字节)。</summary> |
| `bool IsMobilePlatform` | 166 | summary>是否为移动平台（低功耗设备）。</summary> |
| `string MaxVulkanVersion` | 169 | summary>支持的最大 Vulkan 版本 (主版本.次版本)。</summary> |
| `string MaxMetalVersion` | 172 | summary>支持的最大 Metal 版本。</summary> |
| `string MaxDirect3DVersion` | 175 | summary>支持的最高 Direct3D 版本。</summary> |

#### `YamaEngine.Build.DisplayInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/PlatformAbstractionLayer.cs:181`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 显示器信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index` | 184 | summary>显示器索引。</summary> |
| `string Name` | 187 | summary>显示器名称。</summary> |
| `int Width` | 190 | summary>分辨率宽度 (像素)。</summary> |
| `int Height` | 193 | summary>分辨率高度 (像素)。</summary> |
| `int RefreshRate` | 196 | summary>刷新率 (Hz)。</summary> |
| `int BitDepth` | 199 | summary>色深 (位/像素)。</summary> |
| `float DpiScale` | 202 | summary>DPI 缩放。</summary> |
| `bool IsPrimary` | 205 | summary>是否为主显示器。</summary> |

#### `YamaEngine.Build.WindowMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Build/PlatformAbstractionLayer.cs:211`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 窗口模式。 / /summary>

#### `YamaEngine.Build.WindowDescriptor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/PlatformAbstractionLayer.cs:226`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / 窗口描述。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Title` | 229 | summary>窗口标题。</summary> |
| `int Width` | 232 | summary>窗口宽度。</summary> |
| `int Height` | 235 | summary>窗口高度。</summary> |
| `int X` | 238 | summary>窗口 X 位置 (-1 = 居中)。</summary> |
| `int Y` | 241 | summary>窗口 Y 位置 (-1 = 居中)。</summary> |
| `WindowMode Mode` | 244 | summary>窗口模式。</summary> |
| `bool Resizable` | 247 | summary>是否可调整大小。</summary> |
| `bool ShowTitleBar` | 250 | summary>是否显示标题栏。</summary> |
| `bool AllowMultiMonitorFullscreen` | 253 | summary>是否支持多显示器全屏。</summary> |
| `int PreferredMonitor` | 256 | summary>首选显示器索引。</summary> |
| `int MinWidth` | 259 | summary>最低分辨率宽度。</summary> |
| `int MinHeight` | 262 | summary>最低分辨率高度。</summary> |

#### `YamaEngine.Build.Platform`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Build/PlatformAbstractionLayer.cs:273`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Build`
- 源码注释摘要：summary> / yama引擎平台抽象层。提供运行时平台检测、路径转换、环境变量、 / 窗口管理与特性查询的统一接口。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PlatformInfo Info` | 281 | summary>平台信息。</summary> |
| `PlatformCapabilities Capabilities` | 284 | summary>平台特性。</summary> |
| `List<DisplayInfo> Displays` | 287 | summary>显示器列表。</summary> |
| `RuntimePlatform CurrentPlatform` | 290 | summary>当前平台枚举值。</summary> |
| `string PlatformName` | 293 | summary>当前平台名称。</summary> |
| `bool IsWindows` | 296 | summary>是否为 Windows。</summary> |
| `bool IsLinux` | 299 | summary>是否为 Linux。</summary> |
| `bool IsMacOS` | 302 | summary>是否为 macOS。</summary> |
| `bool IsMobile` | 305 | summary>是否为移动平台。</summary> |
| `bool IsDesktop` | 308 | summary>是否为桌面平台。</summary> |
| `bool IsWeb` | 311 | summary>是否为 Web 平台。</summary> |
| `static Platform Current` | 314 | summary>单例访问。</summary> |
| `void Refresh()` | 324 | summary>重新检测平台信息（例如显示器变化后）。</summary> |
| `string ConvertPath(string path)` | 510 | summary> |
| `string NormalizePath(string path)` | 537 | summary> |
| `bool IsCaseSensitive` | 548 | summary> |
| `bool PathEquals(string pathA, string pathB)` | 553 | summary> |
| `string? GetEnvironmentVariable(string name)` | 563 | summary>获取环境变量。</summary> |
| `void SetEnvironmentVariable(string name, string? value)` | 569 | summary>设置环境变量。</summary> |
| `Dictionary<string, string> GetEngineEnvironmentVariables()` | 575 | summary>获取所有引擎相关的环境变量。</summary> |
| `WindowDescriptor GetRecommendedWindowDescriptor()` | 597 | summary>获取推荐窗口描述（基于当前显示器）。</summary> |
| `DisplayInfo? GetPrimaryDisplay()` | 615 | summary>获取主显示器信息。</summary> |
| `List<(int Width, int Height, int RefreshRate)> GetAvailableResolutions()` | 621 | summary>获取所有可用分辨率。</summary> |
| `bool HasFeature(string feature)` | 633 | summary>检查运行时条件，替代编译期 #if。</summary> |
| `dynamic Arm64` | 654 |  |
| `dynamic X64` | 655 |  |

