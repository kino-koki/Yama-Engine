# 深度说明 · Build

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 14 |
| 类型声明 | 136 |
| 公开/受保护成员 | 909 |
| 源码行数 | 13661 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 28 |
| 平均成员/类型 | 6.68 |

---

## 结构画像

本组共 136 个类型声明，类型形态分布：`class` 104、`enum` 31、`interface` 1。
公开/受保护成员 909 个，平均每个类型 6.68 个。
命名空间分布：`YamaEngine.Build` 136。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Build/BuildPipelineReal.cs` | 3273 | 20 | 78 |
| `YamaEngine/Build/AdvancedBuildPipeline.cs` | 2014 | 23 | 156 |
| `YamaEngine/Build/AssetPackagingReal.cs` | 1236 | 4 | 54 |
| `YamaEngine/Build/CookingSystem.cs` | 1226 | 15 | 90 |
| `YamaEngine/Build/AssetBundleSystem.cs` | 1046 | 13 | 76 |
| `YamaEngine/Build/DeploySystem.cs` | 908 | 11 | 89 |
| `YamaEngine/Build/PackageSystem.cs` | 886 | 5 | 57 |
| `YamaEngine/Build/PlatformAbstractionLayer.cs` | 657 | 9 | 84 |
| `YamaEngine/Build/HotUpdateSystem.cs` | 642 | 14 | 71 |
| `YamaEngine/Build/BuildPipeline.cs` | 639 | 5 | 30 |
| `YamaEngine/Build/BuildProfilerSystem.cs` | 510 | 5 | 57 |
| `YamaEngine/Build/BuildCacheSystem.cs` | 435 | 4 | 28 |
| `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 104 | 7 | 17 |
| `YamaEngine/Build/BuildConfiguration.cs` | 85 | 1 | 22 |

## 行数最高的十个文件

- `YamaEngine/Build/BuildPipelineReal.cs` — 3273 行
- `YamaEngine/Build/AdvancedBuildPipeline.cs` — 2014 行
- `YamaEngine/Build/AssetPackagingReal.cs` — 1236 行
- `YamaEngine/Build/CookingSystem.cs` — 1226 行
- `YamaEngine/Build/AssetBundleSystem.cs` — 1046 行
- `YamaEngine/Build/DeploySystem.cs` — 908 行
- `YamaEngine/Build/PackageSystem.cs` — 886 行
- `YamaEngine/Build/PlatformAbstractionLayer.cs` — 657 行
- `YamaEngine/Build/HotUpdateSystem.cs` — 642 行
- `YamaEngine/Build/BuildPipeline.cs` — 639 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 136 |
| `System.Linq` | 135 |
| `System.IO` | 133 |
| `System.Text.Json` | 120 |
| `System.Text` | 114 |
| `System.Security.Cryptography` | 100 |
| `System.Diagnostics` | 87 |
| `System.Collections.Concurrent` | 73 |
| `System.Threading` | 73 |
| `System.Threading.Tasks` | 73 |
| `YamaEngine.Assets` | 58 |
| `YamaEngine.Scenes` | 33 |
| `System.Reflection` | 23 |
| `Microsoft.CodeAnalysis` | 23 |
| `Microsoft.CodeAnalysis.CSharp` | 23 |
| `Microsoft.CodeAnalysis.Emit` | 23 |
| `System.Net` | 11 |
| `System.Runtime.InteropServices` | 9 |
| `System.IO.Compression` | 5 |
| `System.Numerics` | 5 |
| `YamaEngine.ECS` | 5 |
| `YamaEngine.Rendering` | 5 |
| `YamaEngine.Scripting` | 5 |
| `YamaEngine.Audio` | 5 |
| `YamaEngine.Runtime.Physics` | 5 |
| `YamaEngine.Animation` | 5 |
| `System.Text.Json.Serialization` | 5 |
| `YamaEngine.Diagnostics` | 5 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EntityComponentSystem` | 1 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Build.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `TargetPlatform` | `enum` | 0 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 40 |
| `BuildProfile` | `enum` | 0 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 59 |
| `RHIBackend` | `enum` | 0 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 72 |
| `PackageFormat` | `enum` | 0 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 87 |
| `AdvancedBuildOptions` | `class` | 25 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 110 |
| `AdvancedBuildResult` | `class` | 18 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 167 |
| `AdvancedBuildReport` | `class` | 18 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 215 |
| `BuildSizeCategory` | `class` | 4 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 267 |
| `AssetStatistics` | `class` | 9 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 280 |
| `ShaderCompileStats` | `class` | 8 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 303 |
| `AotCompileStats` | `class` | 12 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 324 |
| `SplitPackageInfo` | `class` | 5 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 353 |
| `HotUpdatePackageInfo` | `class` | 9 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 368 |
| `PlatformMapping` | `class` | 6 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 397 |
| `ShaderPermutationCompiler` | `class` | 3 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 498 |
| `AotCompiler` | `class` | 3 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 677 |
| `SplitPackageBuilder` | `class` | 2 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 938 |
| `BuildCache` | `class` | 14 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1067 |
| `HotUpdatePackGenerator` | `class` | 2 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1223 |
| `HotUpdateManifest` | `class` | 6 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1394 |
| `FileManifestEntry` | `class` | 3 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1411 |
| `FileManifestData` | `class` | 3 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1422 |
| `AdvancedBuildPipeline` | `class` | 6 | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1454 |
| `BuildValidationSnapshot` | `class` | 4 | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 7 |
| `BuildValidationIssue` | `class` | 2 | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 21 |
| `BuildValidationReport` | `class` | 2 | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 27 |
| `AdvancedBuildValidationPipeline` | `class` | 4 | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 33 |
| `CodeHealthIssue` | `class` | 3 | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 69 |
| `CodeHealthReport` | `class` | 1 | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 76 |
| `AdvancedCodeHealthAnalyzer` | `class` | 1 | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 81 |
| `BundleCompression` | `enum` | 0 | `YamaEngine/Build/AssetBundleSystem.cs` | 25 |
| `BundleRuleType` | `enum` | 0 | `YamaEngine/Build/AssetBundleSystem.cs` | 38 |
| `BundleBuildEntry` | `class` | 6 | `YamaEngine/Build/AssetBundleSystem.cs` | 61 |
| `BundleBuildRule` | `class` | 6 | `YamaEngine/Build/AssetBundleSystem.cs` | 85 |
| `BundleManifestEntry` | `class` | 7 | `YamaEngine/Build/AssetBundleSystem.cs` | 113 |
| `AssetBundleManifest` | `class` | 12 | `YamaEngine/Build/AssetBundleSystem.cs` | 140 |
| `BundleLoadState` | `enum` | 0 | `YamaEngine/Build/AssetBundleSystem.cs` | 223 |
| `LoadedBundle` | `class` | 11 | `YamaEngine/Build/AssetBundleSystem.cs` | 240 |
| `BundleBuildResult` | `class` | 8 | `YamaEngine/Build/AssetBundleSystem.cs` | 298 |
| `AssetBundleBuilder` | `class` | 3 | `YamaEngine/Build/AssetBundleSystem.cs` | 328 |
| `AssetBundleLoader` | `class` | 11 | `YamaEngine/Build/AssetBundleSystem.cs` | 692 |
| `BundleVersionManager` | `class` | 8 | `YamaEngine/Build/AssetBundleSystem.cs` | 918 |
| `BundleVersionDiff` | `class` | 4 | `YamaEngine/Build/AssetBundleSystem.cs` | 1032 |
| `AssetEntry` | `class` | 8 | `YamaEngine/Build/AssetPackagingReal.cs` | 22 |
| `AssetPackageReal` | `class` | 11 | `YamaEngine/Build/AssetPackagingReal.cs` | 35 |
| `AssetPackagerReal` | `class` | 15 | `YamaEngine/Build/AssetPackagingReal.cs` | 58 |
| `AssetCacheReal` | `class` | 20 | `YamaEngine/Build/AssetPackagingReal.cs` | 968 |
| `BuildCacheEntry` | `class` | 9 | `YamaEngine/Build/BuildCacheSystem.cs` | 23 |
| `BuildCacheStatistics` | `class` | 7 | `YamaEngine/Build/BuildCacheSystem.cs` | 56 |
| `CacheCleanupPolicy` | `enum` | 0 | `YamaEngine/Build/BuildCacheSystem.cs` | 83 |
| `BuildCacheSystem` | `class` | 12 | `YamaEngine/Build/BuildCacheSystem.cs` | 98 |
| `BuildConfiguration` | `class` | 22 | `YamaEngine/Build/BuildConfiguration.cs` | 18 |
| `BuildProgress` | `class` | 6 | `YamaEngine/Build/BuildPipeline.cs` | 42 |
| `BuildResultLegacy` | `class` | 11 | `YamaEngine/Build/BuildPipeline.cs` | 54 |
| `BuildOptions` | `class` | 4 | `YamaEngine/Build/BuildPipeline.cs` | 76 |
| `BuildPipeline` | `class` | 9 | `YamaEngine/Build/BuildPipeline.cs` | 94 |
| `GameLauncher` | `class` | 0 | `YamaEngine/Build/BuildPipeline.cs` | 513 |
| `BuildTarget` | `enum` | 0 | `YamaEngine/Build/BuildPipelineReal.cs` | 27 |
| `BuildType` | `enum` | 0 | `YamaEngine/Build/BuildPipelineReal.cs` | 43 |
| `ScriptBackend` | `enum` | 0 | `YamaEngine/Build/BuildPipelineReal.cs` | 51 |
| `CodeOptimization` | `enum` | 0 | `YamaEngine/Build/BuildPipelineReal.cs` | 58 |
| `CompressionAlgorithm` | `enum` | 0 | `YamaEngine/Build/BuildPipelineReal.cs` | 67 |
| `PlatformArchitecture` | `enum` | 0 | `YamaEngine/Build/BuildPipelineReal.cs` | 76 |
| `TextureCompressionFormat` | `enum` | 0 | `YamaEngine/Build/BuildPipelineReal.cs` | 86 |
| `AudioCodec` | `enum` | 0 | `YamaEngine/Build/BuildPipelineReal.cs` | 103 |
| `BuildStep` | `enum` | 0 | `YamaEngine/Build/BuildPipelineReal.cs` | 112 |
| `BuildStatus` | `enum` | 0 | `YamaEngine/Build/BuildPipelineReal.cs` | 124 |
| `BuildConfig` | `class` | 18 | `YamaEngine/Build/BuildPipelineReal.cs` | 138 |
| `IBuildProgress` | `interface` | 0 | `YamaEngine/Build/BuildPipelineReal.cs` | 212 |
| `ConsoleBuildProgress` | `class` | 6 | `YamaEngine/Build/BuildPipelineReal.cs` | 222 |
| `AssetDescriptor` | `class` | 7 | `YamaEngine/Build/BuildPipelineReal.cs` | 282 |
| `CookedAsset` | `class` | 6 | `YamaEngine/Build/BuildPipelineReal.cs` | 294 |
| `CompiledScriptResult` | `class` | 7 | `YamaEngine/Build/BuildPipelineReal.cs` | 305 |
| `BuildResult` | `class` | 9 | `YamaEngine/Build/BuildPipelineReal.cs` | 317 |
| `DependencyResolverReal` | `class` | 6 | `YamaEngine/Build/BuildPipelineReal.cs` | 337 |
| `AssetCookerReal` | `class` | 8 | `YamaEngine/Build/BuildPipelineReal.cs` | 531 |
| `BuildPipelineReal` | `class` | 11 | `YamaEngine/Build/BuildPipelineReal.cs` | 1924 |
| `BuildTaskProfile` | `class` | 15 | `YamaEngine/Build/BuildProfilerSystem.cs` | 21 |
| `BuildProfileData` | `class` | 16 | `YamaEngine/Build/BuildProfilerSystem.cs` | 72 |
| `BuildBottleneckReport` | `class` | 6 | `YamaEngine/Build/BuildProfilerSystem.cs` | 132 |
| `BuildTimeRecord` | `class` | 8 | `YamaEngine/Build/BuildProfilerSystem.cs` | 160 |
| `BuildProfiler` | `class` | 12 | `YamaEngine/Build/BuildProfilerSystem.cs` | 179 |
| `CookPlatform` | `enum` | 0 | `YamaEngine/Build/CookingSystem.cs` | 27 |
| `CookTextureFormat` | `enum` | 0 | `YamaEngine/Build/CookingSystem.cs` | 50 |
| `CookCommandType` | `enum` | 0 | `YamaEngine/Build/CookingSystem.cs` | 81 |
| `CookAssetStatus` | `enum` | 0 | `YamaEngine/Build/CookingSystem.cs` | 102 |
| `CookConfiguration` | `class` | 16 | `YamaEngine/Build/CookingSystem.cs` | 121 |
| `CookCommand` | `class` | 5 | `YamaEngine/Build/CookingSystem.cs` | 188 |
| `CookedAssetResult` | `class` | 9 | `YamaEngine/Build/CookingSystem.cs` | 213 |
| `CookResult` | `class` | 15 | `YamaEngine/Build/CookingSystem.cs` | 246 |
| `CookWorker` | `class` | 3 | `YamaEngine/Build/CookingSystem.cs` | 302 |
| `CookWorkItem` | `class` | 5 | `YamaEngine/Build/CookingSystem.cs` | 539 |
| `CookLogLevel` | `enum` | 0 | `YamaEngine/Build/CookingSystem.cs` | 564 |
| `CookLogEntry` | `class` | 5 | `YamaEngine/Build/CookingSystem.cs` | 575 |
| `CookLogger` | `class` | 3 | `YamaEngine/Build/CookingSystem.cs` | 587 |
| `CookProgress` | `class` | 9 | `YamaEngine/Build/CookingSystem.cs` | 645 |
| `CookingSystem` | `class` | 20 | `YamaEngine/Build/CookingSystem.cs` | 685 |
| `DeployTarget` | `enum` | 0 | `YamaEngine/Build/DeploySystem.cs` | 27 |
| `DeployConfig` | `class` | 17 | `YamaEngine/Build/DeploySystem.cs` | 48 |
| `DeployFileResult` | `class` | 8 | `YamaEngine/Build/DeploySystem.cs` | 109 |
| `DeployResult` | `class` | 12 | `YamaEngine/Build/DeploySystem.cs` | 139 |
| `DeployMethod` | `class` | 8 | `YamaEngine/Build/DeploySystem.cs` | 185 |
| `LocalDeploy` | `class` | 8 | `YamaEngine/Build/DeploySystem.cs` | 215 |
| `LANDeploy` | `class` | 9 | `YamaEngine/Build/DeploySystem.cs` | 324 |
| `FTPDeploy` | `class` | 8 | `YamaEngine/Build/DeploySystem.cs` | 406 |
| `HTTPDeploy` | `class` | 8 | `YamaEngine/Build/DeploySystem.cs` | 499 |
| `LANDevice` | `class` | 5 | `YamaEngine/Build/DeploySystem.cs` | 592 |
| `DeployManager` | `class` | 6 | `YamaEngine/Build/DeploySystem.cs` | 619 |
| `PatchFileChangeType` | `enum` | 0 | `YamaEngine/Build/HotUpdateSystem.cs` | 23 |
| `HotUpdateConfig` | `class` | 11 | `YamaEngine/Build/HotUpdateSystem.cs` | 26 |
| `PatchFileEntry` | `class` | 7 | `YamaEngine/Build/HotUpdateSystem.cs` | 42 |
| `PatchManifest` | `class` | 11 | `YamaEngine/Build/HotUpdateSystem.cs` | 54 |
| `PatchGenerator` | `class` | 1 | `YamaEngine/Build/HotUpdateSystem.cs` | 79 |
| `DownloadFileState` | `class` | 8 | `YamaEngine/Build/HotUpdateSystem.cs` | 152 |
| `DownloadStatus` | `enum` | 1 | `YamaEngine/Build/HotUpdateSystem.cs` | 164 |
| `PatchDownloadResult` | `class` | 8 | `YamaEngine/Build/HotUpdateSystem.cs` | 170 |
| `PatchDownloader` | `class` | 3 | `YamaEngine/Build/HotUpdateSystem.cs` | 185 |
| `PatchInstallResult` | `class` | 5 | `YamaEngine/Build/HotUpdateSystem.cs` | 347 |
| `PatchInstaller` | `class` | 4 | `YamaEngine/Build/HotUpdateSystem.cs` | 359 |
| `UpdateCheckResult` | `class` | 6 | `YamaEngine/Build/HotUpdateSystem.cs` | 524 |
| `HotUpdateState` | `enum` | 1 | `YamaEngine/Build/HotUpdateSystem.cs` | 535 |
| `HotUpdateManager` | `class` | 5 | `YamaEngine/Build/HotUpdateSystem.cs` | 543 |
| `PackageArchitecture` | `enum` | 0 | `YamaEngine/Build/PackageSystem.cs` | 24 |
| `PackageConfig` | `class` | 26 | `YamaEngine/Build/PackageSystem.cs` | 39 |
| `PackageResult` | `class` | 14 | `YamaEngine/Build/PackageSystem.cs` | 127 |
| `PackageValidationResult` | `class` | 8 | `YamaEngine/Build/PackageSystem.cs` | 175 |
| `PackageBuilder` | `class` | 9 | `YamaEngine/Build/PackageSystem.cs` | 210 |
| `RuntimePlatform` | `enum` | 0 | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 20 |
| `SystemArchitecture` | `enum` | 0 | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 36 |
| `PlatformInfo` | `class` | 13 | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 49 |
| `GpuInfo` | `class` | 5 | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 94 |
| `PlatformCapabilities` | `class` | 20 | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 115 |
| `DisplayInfo` | `class` | 8 | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 181 |
| `WindowMode` | `enum` | 0 | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 211 |
| `WindowDescriptor` | `class` | 12 | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 226 |
| `Platform` | `class` | 26 | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 273 |
