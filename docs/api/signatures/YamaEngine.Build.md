# 签名倒排索引 · `YamaEngine.Build`

> 909 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 909 |
| 不同成员名 | 631 |
| 涉及类型 | 105 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AddManualEntry` | `AssetBundleBuilder` | `void AddManualEntry(BundleBuildEntry entry)` | `YamaEngine/Build/AssetBundleSystem.cs` | 340 |
| `AddRef` | `LoadedBundle` | `void AddRef()` | `YamaEngine/Build/AssetBundleSystem.cs` | 270 |
| `AddRule` | `AssetBundleBuilder` | `void AddRule(BundleBuildRule rule)` | `YamaEngine/Build/AssetBundleSystem.cs` | 334 |
| `AddTime` | `AssetCacheReal` | `DateTime AddTime` | `YamaEngine/Build/AssetPackagingReal.cs` | 1230 |
| `AddedBundles` | `BundleVersionDiff` | `List<string> AddedBundles` | `YamaEngine/Build/AssetBundleSystem.cs` | 1035 |
| `AddedFileCount` | `HotUpdatePackageInfo` | `int AddedFileCount` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 381 |
| `AddedFiles` | `HotUpdateManifest` | `List<FileManifestEntry> AddedFiles` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1403 |
| `AdditionalDlls` | `PackageConfig` | `List<string> AdditionalDlls` | `YamaEngine/Build/PackageSystem.cs` | 105 |
| `AllowMultiMonitorFullscreen` | `WindowDescriptor` | `bool AllowMultiMonitorFullscreen` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 253 |
| `AnalyzeBottlenecks` | `BuildProfiler` | `BuildBottleneckReport AnalyzeBottlenecks(BuildProfileData profile)` | `YamaEngine/Build/BuildProfilerSystem.cs` | 269 |
| `AnalyzeText` | `AdvancedCodeHealthAnalyzer` | `static CodeHealthReport AnalyzeText(string path, string source)` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 83 |
| `AndroidActivityClass` | `PackageConfig` | `string AndroidActivityClass` | `YamaEngine/Build/PackageSystem.cs` | 87 |
| `AndroidMinSdk` | `PackageConfig` | `int AndroidMinSdk` | `YamaEngine/Build/PackageSystem.cs` | 90 |
| `AndroidTargetSdk` | `PackageConfig` | `int AndroidTargetSdk` | `YamaEngine/Build/PackageSystem.cs` | 93 |
| `AnimationCount` | `AssetStatistics` | `int AnimationCount` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 291 |
| `AotCompiler` | `AotCompiler` | `AotCompiler(BuildProfile profile, TargetPlatform platform,` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 693 |
| `AotStats` | `AdvancedBuildReport` | `AotCompileStats? AotStats` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 242 |
| `AotStats` | `AdvancedBuildResult` | `AotCompileStats? AotStats` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 186 |
| `AppVersion` | `AssetBundleManifest` | `string AppVersion` | `YamaEngine/Build/AssetBundleSystem.cs` | 146 |
| `Architecture` | `BuildConfig` | `PlatformArchitecture Architecture` | `YamaEngine/Build/BuildPipelineReal.cs` | 145 |
| `Architecture` | `PackageConfig` | `PackageArchitecture Architecture` | `YamaEngine/Build/PackageSystem.cs` | 54 |
| `Architecture` | `PlatformInfo` | `SystemArchitecture Architecture` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 55 |
| `Arm64` | `Platform` | `dynamic Arm64` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 654 |
| `AssembliesAnalyzed` | `AotCompileStats` | `int AssembliesAnalyzed` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 327 |
| `AssemblyPath` | `CompiledScriptResult` | `string AssemblyPath` | `YamaEngine/Build/BuildPipelineReal.cs` | 307 |
| `AssemblySize` | `CompiledScriptResult` | `long AssemblySize` | `YamaEngine/Build/BuildPipelineReal.cs` | 310 |
| `AssetAlias` | `BundleBuildEntry` | `string? AssetAlias` | `YamaEngine/Build/AssetBundleSystem.cs` | 70 |
| `AssetBundleLoader` | `AssetBundleLoader` | `AssetBundleLoader(string bundleRootPath)` | `YamaEngine/Build/AssetBundleSystem.cs` | 717 |
| `AssetCacheReal` | `AssetCacheReal` | `AssetCacheReal(int maxMemoryMB = 256, string? diskCachePath = null)` | `YamaEngine/Build/AssetPackagingReal.cs` | 986 |
| `AssetCookerReal` | `AssetCookerReal` | `AssetCookerReal(BuildConfig config, IBuildProgress? progress = null)` | `YamaEngine/Build/BuildPipelineReal.cs` | 537 |
| `AssetCount` | `BuildResultLegacy` | `int AssetCount` | `YamaEngine/Build/BuildPipeline.cs` | 62 |
| `AssetCount` | `BuildTimeRecord` | `int AssetCount` | `YamaEngine/Build/BuildProfilerSystem.cs` | 167 |
| `AssetCount` | `SplitPackageInfo` | `int AssetCount` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 364 |
| `AssetEntries` | `AssetPackageReal` | `List<AssetEntry> AssetEntries` | `YamaEngine/Build/AssetPackagingReal.cs` | 40 |
| `AssetFolders` | `BuildConfiguration` | `List<string> AssetFolders` | `YamaEngine/Build/BuildConfiguration.cs` | 39 |
| `AssetHash` | `AssetDescriptor` | `ulong AssetHash` | `YamaEngine/Build/BuildPipelineReal.cs` | 285 |
| `AssetHash` | `CookedAsset` | `ulong AssetHash` | `YamaEngine/Build/BuildPipelineReal.cs` | 297 |
| `AssetPath` | `AssetDescriptor` | `string AssetPath` | `YamaEngine/Build/BuildPipelineReal.cs` | 284 |
| `AssetPath` | `AssetEntry` | `string AssetPath` | `YamaEngine/Build/AssetPackagingReal.cs` | 24 |
| `AssetPath` | `BuildCache` | `string AssetPath` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1201 |
| `AssetPath` | `BuildTaskProfile` | `string AssetPath` | `YamaEngine/Build/BuildProfilerSystem.cs` | 30 |
| `AssetPath` | `BundleBuildEntry` | `string AssetPath` | `YamaEngine/Build/AssetBundleSystem.cs` | 64 |
| `AssetPath` | `CookLogEntry` | `string? AssetPath` | `YamaEngine/Build/CookingSystem.cs` | 580 |
| `AssetPath` | `CookedAsset` | `string AssetPath` | `YamaEngine/Build/BuildPipelineReal.cs` | 296 |
| `AssetPaths` | `BundleManifestEntry` | `List<string> AssetPaths` | `YamaEngine/Build/AssetBundleSystem.cs` | 128 |
| `AssetPaths` | `CookCommand` | `List<string>? AssetPaths` | `YamaEngine/Build/CookingSystem.cs` | 197 |
| `AssetResults` | `CookResult` | `List<CookedAssetResult> AssetResults` | `YamaEngine/Build/CookingSystem.cs` | 282 |
| `AssetRootDirectory` | `CookConfiguration` | `string AssetRootDirectory` | `YamaEngine/Build/CookingSystem.cs` | 130 |
| `AssetStats` | `AdvancedBuildReport` | `AssetStatistics AssetStats` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 238 |
| `AssetType` | `BundleBuildEntry` | `string AssetType` | `YamaEngine/Build/AssetBundleSystem.cs` | 76 |
| `AssetType` | `CookWorkItem` | `AssetType AssetType` | `YamaEngine/Build/CookingSystem.cs` | 548 |
| `Assets` | `AdvancedBuildOptions` | `AssetDatabase? Assets` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 121 |
| `Assets` | `BuildOptions` | `YamaEngine.Assets.AssetDatabase? Assets` | `YamaEngine/Build/BuildPipeline.cs` | 88 |
| `Assets` | `CookingSystem` | `List<CookManifestEntry> Assets` | `YamaEngine/Build/CookingSystem.cs` | 1215 |
| `AssetsComplete` | `PackageValidationResult` | `bool AssetsComplete` | `YamaEngine/Build/PackageSystem.cs` | 193 |
| `AssetsPerSecond` | `CookProgress` | `double AssetsPerSecond` | `YamaEngine/Build/CookingSystem.cs` | 669 |
| `AudioCount` | `AssetStatistics` | `int AudioCount` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 289 |
| `AudioQuality` | `CookConfiguration` | `int AudioQuality` | `YamaEngine/Build/CookingSystem.cs` | 157 |
| `AudioSettings` | `AdvancedBuildOptions` | `AudioCookSettings? AudioSettings` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 157 |
| `AutoDownload` | `HotUpdateConfig` | `bool AutoDownload` | `YamaEngine/Build/HotUpdateSystem.cs` | 31 |
| `AvailableMemoryBytes` | `PlatformInfo` | `long AvailableMemoryBytes` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 67 |
| `AverageHitTimeSavedSeconds` | `BuildCacheStatistics` | `double AverageHitTimeSavedSeconds` | `YamaEngine/Build/BuildCacheSystem.cs` | 77 |
| `Backend` | `AdvancedBuildResult` | `RHIBackend Backend` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 180 |
| `BackupBeforeDeploy` | `DeployConfig` | `bool BackupBeforeDeploy` | `YamaEngine/Build/DeploySystem.cs` | 90 |
| `BackupDirectory` | `HotUpdateConfig` | `string BackupDirectory` | `YamaEngine/Build/HotUpdateSystem.cs` | 35 |
| `BaseVersion` | `HotUpdateManifest` | `string BaseVersion` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1399 |
| `BaseVersion` | `HotUpdatePackageInfo` | `string BaseVersion` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 373 |
| `BeginPhase` | `BuildProfiler` | `Stopwatch BeginPhase(string phaseName)` | `YamaEngine/Build/BuildProfilerSystem.cs` | 251 |
| `BeginProfile` | `BuildProfiler` | `BuildProfileData BeginProfile(string projectName, string platform, string buildConfig)` | `YamaEngine/Build/BuildProfilerSystem.cs` | 196 |
| `BitDepth` | `DisplayInfo` | `int BitDepth` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 199 |
| `Build` | `AdvancedBuildPipeline` | `static AdvancedBuildResult Build(AdvancedBuildOptions options)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1473 |
| `Build` | `AssetBundleBuilder` | `BundleBuildResult Build(string assetRoot, string outputDir, string? version = null)` | `YamaEngine/Build/AssetBundleSystem.cs` | 348 |
| `Build` | `BuildPipeline` | `static BuildResultLegacy Build(BuildOptions options)` | `YamaEngine/Build/BuildPipeline.cs` | 126 |
| `Build` | `BuildPipeline` | `BuildResultLegacy Build()` | `YamaEngine/Build/BuildPipeline.cs` | 245 |
| `Build` | `BuildPipelineReal` | `BuildResult Build(BuildConfig config, IBuildProgress? progress = null)` | `YamaEngine/Build/BuildPipelineReal.cs` | 1946 |
| `Build` | `PackageBuilder` | `PackageResult Build(PackageConfig config)` | `YamaEngine/Build/PackageSystem.cs` | 221 |
| `Build` | `SplitPackageBuilder` | `List<SplitPackageInfo> Build(string cookOutputDir, string outputDir)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 958 |
| `BuildCache` | `BuildCache` | `BuildCache(string cacheDir)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1087 |
| `BuildCacheDirectory` | `AdvancedBuildOptions` | `string? BuildCacheDirectory` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 161 |
| `BuildCacheSystem` | `BuildCacheSystem` | `BuildCacheSystem(string? cacheDirectory = null)` | `YamaEngine/Build/BuildCacheSystem.cs` | 110 |
| `BuildConfig` | `BuildProfileData` | `string BuildConfig` | `YamaEngine/Build/BuildProfilerSystem.cs` | 84 |
| `BuildConfig` | `BuildTimeRecord` | `string BuildConfig` | `YamaEngine/Build/BuildProfilerSystem.cs` | 165 |
| `BuildConfigFileName` | `AdvancedBuildPipeline` | `const string BuildConfigFileName = "build_config.json"` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1459 |
| `BuildDate` | `BuildConfiguration` | `DateTime BuildDate` | `YamaEngine/Build/BuildConfiguration.cs` | 78 |
| `BuildGraph` | `DependencyResolverReal` | `void BuildGraph(AssetDescriptor[] assets)` | `YamaEngine/Build/BuildPipelineReal.cs` | 346 |
| `BuildName` | `BuildConfiguration` | `string BuildName` | `YamaEngine/Build/BuildConfiguration.cs` | 27 |
| `BuildNumber` | `BuildConfiguration` | `int BuildNumber` | `YamaEngine/Build/BuildConfiguration.cs` | 81 |
| `BuildPipeline` | `BuildPipeline` | `BuildPipeline(BuildConfiguration config)` | `YamaEngine/Build/BuildPipeline.cs` | 239 |
| `BuildProfiler` | `BuildProfiler` | `BuildProfiler(string? historyDirectory = null)` | `YamaEngine/Build/BuildProfilerSystem.cs` | 188 |
| `BuildType` | `BuildConfig` | `BuildType BuildType` | `YamaEngine/Build/BuildPipelineReal.cs` | 141 |
| `BuildValidationSnapshot` | `BuildValidationSnapshot` | `BuildValidationSnapshot(IEnumerable<string> files, IEnumerable<string> directories, Dictionary<string, string> settings)` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 13 |
| `BuiltAtUtc` | `AdvancedBuildReport` | `DateTime BuiltAtUtc` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 228 |
| `BuiltAtUtc` | `AdvancedBuildResult` | `DateTime BuiltAtUtc` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 204 |
| `BundleCount` | `AssetBundleManifest` | `int BundleCount` | `YamaEngine/Build/AssetBundleSystem.cs` | 152 |
| `BundleCount` | `BundleBuildResult` | `int BundleCount` | `YamaEngine/Build/AssetBundleSystem.cs` | 313 |
| `BundleIdentifier` | `PackageConfig` | `string BundleIdentifier` | `YamaEngine/Build/PackageSystem.cs` | 84 |
| `BundleName` | `BundleBuildEntry` | `string BundleName` | `YamaEngine/Build/AssetBundleSystem.cs` | 67 |
| `BundleName` | `BundleManifestEntry` | `string BundleName` | `YamaEngine/Build/AssetBundleSystem.cs` | 116 |
| `BundleName` | `BundleVersionManager` | `string BundleName` | `YamaEngine/Build/AssetBundleSystem.cs` | 1021 |
| `BundleName` | `LoadedBundle` | `string BundleName` | `YamaEngine/Build/AssetBundleSystem.cs` | 243 |
| `BundleVersionManager` | `BundleVersionManager` | `BundleVersionManager(string versionRootPath)` | `YamaEngine/Build/AssetBundleSystem.cs` | 923 |
| `Bundles` | `AssetBundleManifest` | `List<BundleManifestEntry> Bundles` | `YamaEngine/Build/AssetBundleSystem.cs` | 158 |
| `CacheDirectory` | `CookConfiguration` | `string? CacheDirectory` | `YamaEngine/Build/CookingSystem.cs` | 163 |
| `CacheHitRate` | `ShaderCompileStats` | `float CacheHitRate` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 320 |
| `CacheHits` | `AssetCacheReal` | `long CacheHits` | `YamaEngine/Build/AssetPackagingReal.cs` | 983 |
| `CacheHits` | `BuildCache` | `int CacheHits` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1077 |
| `CacheHits` | `ShaderCompileStats` | `int CacheHits` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 310 |
| `CacheKey` | `BuildCacheEntry` | `string CacheKey` | `YamaEngine/Build/BuildCacheSystem.cs` | 26 |
| `CacheMisses` | `AssetCacheReal` | `long CacheMisses` | `YamaEngine/Build/AssetPackagingReal.cs` | 984 |
| `CacheMisses` | `BuildCache` | `int CacheMisses` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1079 |
| `CachedAtUtc` | `BuildCache` | `DateTime CachedAtUtc` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1204 |
| `CachedCount` | `AssetCacheReal` | `int CachedCount` | `YamaEngine/Build/AssetPackagingReal.cs` | 980 |
| `CachedCount` | `CookResult` | `int CachedCount` | `YamaEngine/Build/CookingSystem.cs` | 267 |
| `CachedCount` | `CookingSystem` | `int CachedCount` | `YamaEngine/Build/CookingSystem.cs` | 1210 |
| `CachedHash` | `AssetDescriptor` | `byte[]? CachedHash` | `YamaEngine/Build/BuildPipelineReal.cs` | 290 |
| `CachedPath` | `BuildCache` | `string CachedPath` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1203 |
| `Cancel` | `BuildPipelineReal` | `void Cancel()` | `YamaEngine/Build/BuildPipelineReal.cs` | 3260 |
| `CancelCook` | `CookingSystem` | `void CancelCook()` | `YamaEngine/Build/CookingSystem.cs` | 702 |
| `Capabilities` | `Platform` | `PlatformCapabilities Capabilities` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 284 |
| `Category` | `BuildSizeCategory` | `string Category` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 270 |
| `ChangeType` | `PatchFileEntry` | `PatchFileChangeType ChangeType` | `YamaEngine/Build/HotUpdateSystem.cs` | 44 |
| `ChangedFileCount` | `HotUpdatePackageInfo` | `int ChangedFileCount` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 379 |
| `ChangedFiles` | `HotUpdateManifest` | `List<FileManifestEntry> ChangedFiles` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1405 |
| `CheckForUpdateAsync` | `HotUpdateManager` | `async Task<UpdateCheckResult> CheckForUpdateAsync()` | `YamaEngine/Build/HotUpdateSystem.cs` | 565 |
| `ChunkSize` | `HotUpdateConfig` | `int ChunkSize` | `YamaEngine/Build/HotUpdateSystem.cs` | 38 |
| `CleanOutputFirst` | `CookCommand` | `bool CleanOutputFirst` | `YamaEngine/Build/CookingSystem.cs` | 200 |
| `Cleanup` | `BuildCacheSystem` | `int Cleanup(CacheCleanupPolicy policy, long maxCacheSizeBytes = 0, int maxAgeDays = 30, int maxEntriesToRemove = 100)` | `YamaEngine/Build/BuildCacheSystem.cs` | 252 |
| `Cleanup` | `PatchInstaller` | `void Cleanup()` | `YamaEngine/Build/HotUpdateSystem.cs` | 471 |
| `CleanupDiskCache` | `AssetCacheReal` | `int CleanupDiskCache(TimeSpan maxAge)` | `YamaEngine/Build/AssetPackagingReal.cs` | 1196 |
| `Clear` | `AssetCacheReal` | `void Clear()` | `YamaEngine/Build/AssetPackagingReal.cs` | 1119 |
| `Clear` | `BuildCache` | `void Clear()` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1189 |
| `ClearAll` | `BuildCacheSystem` | `void ClearAll()` | `YamaEngine/Build/BuildCacheSystem.cs` | 227 |
| `Code` | `BuildValidationIssue` | `string Code` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 23 |
| `Code` | `CodeHealthIssue` | `string Code` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 71 |
| `CodeOptimization` | `BuildConfig` | `CodeOptimization CodeOptimization` | `YamaEngine/Build/BuildPipelineReal.cs` | 143 |
| `CollectDependencies` | `BundleBuildRule` | `bool CollectDependencies` | `YamaEngine/Build/AssetBundleSystem.cs` | 100 |
| `CompanyName` | `BuildConfiguration` | `string CompanyName` | `YamaEngine/Build/BuildConfiguration.cs` | 60 |
| `CompanyName` | `PackageConfig` | `string CompanyName` | `YamaEngine/Build/PackageSystem.cs` | 78 |
| `CompareBuilds` | `BuildProfiler` | `Dictionary<string, (double OldMs, double NewMs, double DeltaMs, double DeltaPercent)> CompareBuilds(` | `YamaEngine/Build/BuildProfilerSystem.cs` | 356 |
| `CompareVersions` | `BundleVersionManager` | `BundleVersionDiff CompareVersions(AssetBundleManifest oldManifest, AssetBundleManifest newManifest)` | `YamaEngine/Build/AssetBundleSystem.cs` | 967 |
| `Compile` | `AotCompiler` | `AotCompileStats Compile(string scriptSourceDir, string outputDir)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 708 |
| `CompileAll` | `ShaderPermutationCompiler` | `ShaderCompileStats CompileAll(` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 529 |
| `CompileAllShaderVariants` | `CookConfiguration` | `bool CompileAllShaderVariants` | `YamaEngine/Build/CookingSystem.cs` | 142 |
| `CompileTimeMs` | `AotCompileStats` | `double CompileTimeMs` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 341 |
| `CompileTimeMs` | `ShaderCompileStats` | `double CompileTimeMs` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 316 |
| `Compiled` | `ShaderCompileStats` | `int Compiled` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 312 |
| `CompletedFiles` | `PatchDownloadResult` | `int CompletedFiles` | `YamaEngine/Build/HotUpdateSystem.cs` | 174 |
| `CompressAssets` | `BuildConfiguration` | `bool CompressAssets` | `YamaEngine/Build/BuildConfiguration.cs` | 51 |
| `CompressLZ4` | `AssetPackagerReal` | `static byte[] CompressLZ4(byte[] source)` | `YamaEngine/Build/AssetPackagingReal.cs` | 421 |
| `CompressLZ4` | `BuildPipelineReal` | `static byte[] CompressLZ4(byte[] source)` | `YamaEngine/Build/BuildPipelineReal.cs` | 2972 |
| `CompressLZMA` | `AssetPackagerReal` | `static byte[] CompressLZMA(byte[] source)` | `YamaEngine/Build/AssetPackagingReal.cs` | 653 |
| `CompressLZMA` | `BuildPipelineReal` | `static byte[] CompressLZMA(byte[] source)` | `YamaEngine/Build/BuildPipelineReal.cs` | 3090 |
| `CompressZlib` | `AssetPackagerReal` | `static byte[] CompressZlib(byte[] source)` | `YamaEngine/Build/AssetPackagingReal.cs` | 846 |
| `CompressZlib` | `BuildPipelineReal` | `static byte[] CompressZlib(byte[] source)` | `YamaEngine/Build/BuildPipelineReal.cs` | 3162 |
| `CompressedSize` | `AssetEntry` | `long CompressedSize` | `YamaEngine/Build/AssetPackagingReal.cs` | 27 |
| `Compression` | `AssetEntry` | `CompressionAlgorithm Compression` | `YamaEngine/Build/AssetPackagingReal.cs` | 30 |
| `Compression` | `BuildConfig` | `CompressionAlgorithm Compression` | `YamaEngine/Build/BuildPipelineReal.cs` | 144 |
| `Compression` | `BundleBuildRule` | `BundleCompression Compression` | `YamaEngine/Build/AssetBundleSystem.cs` | 103 |
| `Compression` | `BundleManifestEntry` | `BundleCompression Compression` | `YamaEngine/Build/AssetBundleSystem.cs` | 125 |
| `CompressionRatio` | `AssetStatistics` | `float CompressionRatio` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 299 |
| `CompressionRatio` | `CookedAssetResult` | `float CompressionRatio` | `YamaEngine/Build/CookingSystem.cs` | 234 |
| `CompressionType` | `AssetPackageReal` | `CompressionAlgorithm CompressionType` | `YamaEngine/Build/AssetPackagingReal.cs` | 41 |
| `ComputeFNV1a` | `AssetPackagerReal` | `static ulong ComputeFNV1a(string text)` | `YamaEngine/Build/AssetPackagingReal.cs` | 353 |
| `ComputeFNV1a` | `BuildPipelineReal` | `static ulong ComputeFNV1a(string text)` | `YamaEngine/Build/BuildPipelineReal.cs` | 3208 |
| `ComputeFNV1aBytes` | `AssetPackagerReal` | `static ulong ComputeFNV1aBytes(byte[] data)` | `YamaEngine/Build/AssetPackagingReal.cs` | 370 |
| `ComputeFileHash` | `BuildCache` | `static string ComputeFileHash(string filePath)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1179 |
| `ComputeNormals` | `AssetCookerReal` | `float[] ComputeNormals(float[] vertices, int[] indices)` | `YamaEngine/Build/BuildPipelineReal.cs` | 1100 |
| `ComputeTangents` | `AssetCookerReal` | `float[] ComputeTangents(float[] vertices, int[] indices, float[] normals, float[]? uvs)` | `YamaEngine/Build/BuildPipelineReal.cs` | 1159 |
| `ConfigSignature` | `BuildCacheEntry` | `string ConfigSignature` | `YamaEngine/Build/BuildCacheSystem.cs` | 50 |
| `ConfigSignature` | `CookWorkItem` | `string ConfigSignature` | `YamaEngine/Build/CookingSystem.cs` | 554 |
| `Configuration` | `CookCommand` | `CookConfiguration? Configuration` | `YamaEngine/Build/CookingSystem.cs` | 203 |
| `ConnectAsync` | `DeployMethod` | `abstract Task<bool> ConnectAsync(DeployConfig config)` | `YamaEngine/Build/DeploySystem.cs` | 194 |
| `ConnectAsync` | `FTPDeploy` | `override Task<bool> ConnectAsync(DeployConfig config)` | `YamaEngine/Build/DeploySystem.cs` | 411 |
| `ConnectAsync` | `HTTPDeploy` | `override Task<bool> ConnectAsync(DeployConfig config)` | `YamaEngine/Build/DeploySystem.cs` | 504 |
| `ConnectAsync` | `LANDeploy` | `override Task<bool> ConnectAsync(DeployConfig config)` | `YamaEngine/Build/DeploySystem.cs` | 332 |
| `ConnectAsync` | `LocalDeploy` | `override Task<bool> ConnectAsync(DeployConfig config)` | `YamaEngine/Build/DeploySystem.cs` | 220 |
| `Contains` | `AssetCacheReal` | `bool Contains(ulong hash)` | `YamaEngine/Build/AssetPackagingReal.cs` | 1127 |
| `ContentHash` | `BuildCacheEntry` | `string ContentHash` | `YamaEngine/Build/BuildCacheSystem.cs` | 29 |
| `ContentHash` | `CookWorkItem` | `string ContentHash` | `YamaEngine/Build/CookingSystem.cs` | 551 |
| `ContentHash` | `CookingSystem` | `string ContentHash` | `YamaEngine/Build/CookingSystem.cs` | 1198 |
| `ConvertPath` | `Platform` | `string ConvertPath(string path)` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 510 |
| `CookAudio` | `AssetCookerReal` | `byte[] CookAudio(byte[] pcmData, int sampleRate, int channels, int bitsPerSample,` | `YamaEngine/Build/BuildPipelineReal.cs` | 1492 |
| `CookMesh` | `AssetCookerReal` | `byte[] CookMesh(float[] vertices, int[] indices, float[]? normals,` | `YamaEngine/Build/BuildPipelineReal.cs` | 1040 |
| `CookProgressDelegate` | `CookProgress` | `delegate void CookProgressDelegate(CookProgress progress)` | `YamaEngine/Build/CookingSystem.cs` | 675 |
| `CookReport` | `AdvancedBuildResult` | `CookReport? CookReport` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 184 |
| `CookShader` | `AssetCookerReal` | `byte[] CookShader(string hlslSource, string entryPoint,` | `YamaEngine/Build/BuildPipelineReal.cs` | 1812 |
| `CookTexture` | `AssetCookerReal` | `byte[] CookTexture(byte[] sourceData, int width, int height, int channels,` | `YamaEngine/Build/BuildPipelineReal.cs` | 571 |
| `CookWorker` | `CookWorker` | `CookWorker(` | `YamaEngine/Build/CookingSystem.cs` | 314 |
| `CookedAssetCount` | `BuildResult` | `int CookedAssetCount` | `YamaEngine/Build/BuildPipelineReal.cs` | 323 |
| `CookedAssetsDirectory` | `PackageConfig` | `string CookedAssetsDirectory` | `YamaEngine/Build/PackageSystem.cs` | 66 |
| `CookedAtUtc` | `CookingSystem` | `DateTime CookedAtUtc` | `YamaEngine/Build/CookingSystem.cs` | 1207 |
| `CookedData` | `CookedAsset` | `byte[] CookedData` | `YamaEngine/Build/BuildPipelineReal.cs` | 299 |
| `CookedSize` | `CookedAsset` | `long CookedSize` | `YamaEngine/Build/BuildPipelineReal.cs` | 300 |
| `Copyright` | `PackageConfig` | `string Copyright` | `YamaEngine/Build/PackageSystem.cs` | 81 |
| `CpuCoreCount` | `BuildProfileData` | `int CpuCoreCount` | `YamaEngine/Build/BuildProfilerSystem.cs` | 117 |
| `CpuIdleTasks` | `BuildBottleneckReport` | `List<BuildTaskProfile> CpuIdleTasks` | `YamaEngine/Build/BuildProfilerSystem.cs` | 147 |
| `CpuName` | `PlatformInfo` | `string CpuName` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 73 |
| `CpuTimeMs` | `BuildTaskProfile` | `double CpuTimeMs` | `YamaEngine/Build/BuildProfilerSystem.cs` | 45 |
| `CpuUtilization` | `BuildProfileData` | `double CpuUtilization` | `YamaEngine/Build/BuildProfilerSystem.cs` | 120 |
| `CrashReportConfigJson` | `PackageResult` | `string CrashReportConfigJson` | `YamaEngine/Build/PackageSystem.cs` | 169 |
| `CrashReportConfigPath` | `PackageResult` | `string CrashReportConfigPath` | `YamaEngine/Build/PackageSystem.cs` | 166 |
| `CrashReportEndpoint` | `PackageConfig` | `string? CrashReportEndpoint` | `YamaEngine/Build/PackageSystem.cs` | 117 |
| `CrashReportingEnabled` | `PackageResult` | `bool CrashReportingEnabled` | `YamaEngine/Build/PackageSystem.cs` | 163 |
| `CrashReportsDirectory` | `PackageConfig` | `string CrashReportsDirectory` | `YamaEngine/Build/PackageSystem.cs` | 114 |
| `Crc32` | `BundleManifestEntry` | `uint Crc32` | `YamaEngine/Build/AssetBundleSystem.cs` | 134 |
| `Crc32Table` | `AssetBundleManifest` | `Dictionary<string, uint> Crc32Table` | `YamaEngine/Build/AssetBundleSystem.cs` | 161 |
| `CreateDefaultOptions` | `AdvancedBuildPipeline` | `static AdvancedBuildOptions CreateDefaultOptions(` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1971 |
| `CreateInstaller` | `BuildConfiguration` | `bool CreateInstaller` | `YamaEngine/Build/BuildConfiguration.cs` | 54 |
| `CreatePackage` | `AssetPackagerReal` | `string CreatePackage(List<AssetEntry> entries, string outputPath,` | `YamaEngine/Build/AssetPackagingReal.cs` | 79 |
| `CreateShippingOptions` | `AdvancedBuildPipeline` | `static AdvancedBuildOptions CreateShippingOptions(` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1994 |
| `CreatedAtUtc` | `BuildCacheEntry` | `DateTime CreatedAtUtc` | `YamaEngine/Build/BuildCacheSystem.cs` | 41 |
| `CreatedAtUtc` | `FileManifestData` | `DateTime CreatedAtUtc` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1429 |
| `CreatedAtUtc` | `HotUpdateManifest` | `DateTime CreatedAtUtc` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1401 |
| `Current` | `Platform` | `static Platform Current` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 314 |
| `CurrentAssetPath` | `CookProgress` | `string? CurrentAssetPath` | `YamaEngine/Build/CookingSystem.cs` | 666 |
| `CurrentDirectory` | `PlatformInfo` | `string CurrentDirectory` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 85 |
| `CurrentMemoryUsage` | `AssetCacheReal` | `long CurrentMemoryUsage` | `YamaEngine/Build/AssetPackagingReal.cs` | 979 |
| `CurrentPhase` | `CookProgress` | `string CurrentPhase` | `YamaEngine/Build/CookingSystem.cs` | 648 |
| `CurrentPlatform` | `Platform` | `RuntimePlatform CurrentPlatform` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 290 |
| `CurrentState` | `HotUpdateManager` | `HotUpdateState CurrentState` | `YamaEngine/Build/HotUpdateSystem.cs` | 549 |
| `CurrentStep` | `BuildProgress` | `int CurrentStep` | `YamaEngine/Build/BuildPipeline.cs` | 45 |
| `CurrentVersion` | `HotUpdateConfig` | `string CurrentVersion` | `YamaEngine/Build/HotUpdateSystem.cs` | 28 |
| `CurrentVersion` | `UpdateCheckResult` | `string CurrentVersion` | `YamaEngine/Build/HotUpdateSystem.cs` | 528 |
| `CustomConfig` | `PackageConfig` | `Dictionary<string, string> CustomConfig` | `YamaEngine/Build/PackageSystem.cs` | 108 |
| `CustomHeaders` | `DeployConfig` | `Dictionary<string, string>? CustomHeaders` | `YamaEngine/Build/DeploySystem.cs` | 96 |
| `Data` | `AssetCacheReal` | `byte[] Data` | `YamaEngine/Build/AssetPackagingReal.cs` | 1228 |
| `Data` | `AssetEntry` | `byte[] Data` | `YamaEngine/Build/AssetPackagingReal.cs` | 29 |
| `Data` | `BuildPipelineReal` | `object? Data` | `YamaEngine/Build/BuildPipelineReal.cs` | 2071 |
| `Data` | `LoadedBundle` | `byte[]? Data` | `YamaEngine/Build/AssetBundleSystem.cs` | 255 |
| `Debug` | `PackageConfig` | `bool Debug` | `YamaEngine/Build/PackageSystem.cs` | 60 |
| `DecompressLZ4` | `AssetPackagerReal` | `static byte[] DecompressLZ4(byte[] compressed, int expectedSize)` | `YamaEngine/Build/AssetPackagingReal.cs` | 570 |
| `DecompressLZMA` | `AssetPackagerReal` | `static byte[] DecompressLZMA(byte[] compressed, int expectedSize)` | `YamaEngine/Build/AssetPackagingReal.cs` | 751 |
| `DecompressZlib` | `AssetPackagerReal` | `static byte[] DecompressZlib(byte[] compressed, int expectedSize)` | `YamaEngine/Build/AssetPackagingReal.cs` | 900 |
| `DedicatedMemoryBudgetBytes` | `PlatformCapabilities` | `long DedicatedMemoryBudgetBytes` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 163 |
| `DedicatedMemoryBytes` | `GpuInfo` | `long DedicatedMemoryBytes` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 103 |
| `Default` | `BuildConfiguration` | `static BuildConfiguration Default` | `YamaEngine/Build/BuildConfiguration.cs` | 83 |
| `DeleteFileAsync` | `DeployMethod` | `abstract Task<bool> DeleteFileAsync(DeployConfig config, string remotePath, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 200 |
| `DeleteFileAsync` | `FTPDeploy` | `override Task<bool> DeleteFileAsync(DeployConfig config, string remotePath, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 451 |
| `DeleteFileAsync` | `HTTPDeploy` | `override Task<bool> DeleteFileAsync(DeployConfig config, string remotePath, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 552 |
| `DeleteFileAsync` | `LANDeploy` | `override Task<bool> DeleteFileAsync(DeployConfig config, string remotePath, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 370 |
| `DeleteFileAsync` | `LocalDeploy` | `override Task<bool> DeleteFileAsync(DeployConfig config, string remotePath, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 252 |
| `DeletedFiles` | `PatchInstallResult` | `int DeletedFiles` | `YamaEngine/Build/HotUpdateSystem.cs` | 351 |
| `DemoFolderName` | `BuildPipeline` | `const string DemoFolderName = "Demo"` | `YamaEngine/Build/BuildPipeline.cs` | 108 |
| `Dependencies` | `AssetDescriptor` | `string[] Dependencies` | `YamaEngine/Build/BuildPipelineReal.cs` | 287 |
| `Dependencies` | `BundleManifestEntry` | `List<string> Dependencies` | `YamaEngine/Build/AssetBundleSystem.cs` | 131 |
| `DependencyCheckPassed` | `PackageValidationResult` | `bool DependencyCheckPassed` | `YamaEngine/Build/PackageSystem.cs` | 184 |
| `DependencyGraph` | `AdvancedBuildOptions` | `AssetDependencyGraph? DependencyGraph` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 123 |
| `DeployAllAsync` | `DeployManager` | `async Task<List<DeployResult>> DeployAllAsync(string sourceDirectory, CancellationToken ct = default)` | `YamaEngine/Build/DeploySystem.cs` | 655 |
| `DeployManager` | `DeployManager` | `DeployManager(string? historyDir = null)` | `YamaEngine/Build/DeploySystem.cs` | 626 |
| `DeployProgressDelegate` | `LANDevice` | `delegate void DeployProgressDelegate(string filePath, long transferredBytes, long totalBytes, double progress)` | `YamaEngine/Build/DeploySystem.cs` | 614 |
| `DeployToTargetAsync` | `DeployManager` | `async Task<DeployResult> DeployToTargetAsync(string targetName, DeployConfig config, string sourceDirectory, CancellationToken ct = default)` | `YamaEngine/Build/DeploySystem.cs` | 667 |
| `Description` | `PackageConfig` | `string Description` | `YamaEngine/Build/PackageSystem.cs` | 75 |
| `DevelopmentBuild` | `BuildConfiguration` | `bool DevelopmentBuild` | `YamaEngine/Build/BuildConfiguration.cs` | 48 |
| `DeviceId` | `GpuInfo` | `string DeviceId` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 109 |
| `Directories` | `BuildValidationSnapshot` | `HashSet<string> Directories` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 10 |
| `DisconnectAsync` | `DeployMethod` | `abstract Task DisconnectAsync()` | `YamaEngine/Build/DeploySystem.cs` | 206 |
| `DisconnectAsync` | `FTPDeploy` | `override Task DisconnectAsync()` | `YamaEngine/Build/DeploySystem.cs` | 475 |
| `DisconnectAsync` | `HTTPDeploy` | `override Task DisconnectAsync()` | `YamaEngine/Build/DeploySystem.cs` | 568 |
| `DisconnectAsync` | `LANDeploy` | `override Task DisconnectAsync()` | `YamaEngine/Build/DeploySystem.cs` | 372 |
| `DisconnectAsync` | `LocalDeploy` | `override Task DisconnectAsync()` | `YamaEngine/Build/DeploySystem.cs` | 275 |
| `DiscoveredDevices` | `LANDeploy` | `List<LANDevice> DiscoveredDevices` | `YamaEngine/Build/DeploySystem.cs` | 330 |
| `Displays` | `Platform` | `List<DisplayInfo> Displays` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 287 |
| `Dispose` | `BuildCacheSystem` | `void Dispose()` | `YamaEngine/Build/BuildCacheSystem.cs` | 428 |
| `DownloadAsync` | `PatchDownloader` | `async Task<PatchDownloadResult> DownloadAsync(PatchManifest manifest, CancellationToken ct = default)` | `YamaEngine/Build/HotUpdateSystem.cs` | 194 |
| `DownloadFileCount` | `PatchManifest` | `int DownloadFileCount` | `YamaEngine/Build/HotUpdateSystem.cs` | 64 |
| `DownloadProgressDelegate` | `DownloadStatus` | `delegate void DownloadProgressDelegate(DownloadFileState state)` | `YamaEngine/Build/HotUpdateSystem.cs` | 167 |
| `DownloadTimeoutMs` | `HotUpdateConfig` | `int DownloadTimeoutMs` | `YamaEngine/Build/HotUpdateSystem.cs` | 32 |
| `DownloadUrl` | `DownloadFileState` | `string DownloadUrl` | `YamaEngine/Build/HotUpdateSystem.cs` | 155 |
| `DownloadUrl` | `PatchFileEntry` | `string DownloadUrl` | `YamaEngine/Build/HotUpdateSystem.cs` | 49 |
| `DownloadedBytes` | `DownloadFileState` | `long DownloadedBytes` | `YamaEngine/Build/HotUpdateSystem.cs` | 157 |
| `DpiScale` | `DisplayInfo` | `float DpiScale` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 202 |
| `DriverVersion` | `GpuInfo` | `string DriverVersion` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 100 |
| `Duration` | `BuildResultLegacy` | `TimeSpan Duration` | `YamaEngine/Build/BuildPipeline.cs` | 64 |
| `DurationMs` | `BuildTaskProfile` | `double DurationMs` | `YamaEngine/Build/BuildProfilerSystem.cs` | 42 |
| `DurationMs` | `CookedAssetResult` | `double DurationMs` | `YamaEngine/Build/CookingSystem.cs` | 225 |
| `DurationMs` | `CookingSystem` | `double DurationMs` | `YamaEngine/Build/CookingSystem.cs` | 1214 |
| `DurationMs` | `DeployFileResult` | `double DurationMs` | `YamaEngine/Build/DeploySystem.cs` | 121 |
| `ElapsedMs` | `BuildPipelineReal` | `double ElapsedMs` | `YamaEngine/Build/BuildPipelineReal.cs` | 2070 |
| `ElapsedMs` | `CookProgress` | `double ElapsedMs` | `YamaEngine/Build/CookingSystem.cs` | 660 |
| `EnableAot` | `AdvancedBuildOptions` | `bool EnableAot` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 135 |
| `EnableCompression` | `CookConfiguration` | `bool EnableCompression` | `YamaEngine/Build/CookingSystem.cs` | 133 |
| `EnableCompression` | `DeployConfig` | `bool EnableCompression` | `YamaEngine/Build/DeploySystem.cs` | 69 |
| `EnableCrashReporting` | `PackageConfig` | `bool EnableCrashReporting` | `YamaEngine/Build/PackageSystem.cs` | 111 |
| `EnableObfuscation` | `AdvancedBuildOptions` | `bool EnableObfuscation` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 139 |
| `EnableResume` | `HotUpdateConfig` | `bool EnableResume` | `YamaEngine/Build/HotUpdateSystem.cs` | 37 |
| `EnableTrimming` | `AdvancedBuildOptions` | `bool EnableTrimming` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 137 |
| `EnableVerification` | `DeployConfig` | `bool EnableVerification` | `YamaEngine/Build/DeploySystem.cs` | 72 |
| `EndPhase` | `BuildProfiler` | `void EndPhase(string phaseName, Stopwatch sw)` | `YamaEngine/Build/BuildProfilerSystem.cs` | 258 |
| `EndProfile` | `BuildProfiler` | `BuildProfileData EndProfile()` | `YamaEngine/Build/BuildProfilerSystem.cs` | 211 |
| `EndTimeUtc` | `BuildProfileData` | `DateTime EndTimeUtc` | `YamaEngine/Build/BuildProfilerSystem.cs` | 90 |
| `EndTimeUtc` | `BuildTaskProfile` | `DateTime EndTimeUtc` | `YamaEngine/Build/BuildProfilerSystem.cs` | 39 |
| `Engine` | `AdvancedBuildReport` | `string Engine` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 230 |
| `Entries` | `BuildCache` | `List<CacheEntry> Entries` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1209 |
| `EntryCount` | `CookLogger` | `int EntryCount` | `YamaEngine/Build/CookingSystem.cs` | 593 |
| `EntryHash` | `AssetEntry` | `ulong EntryHash` | `YamaEngine/Build/AssetPackagingReal.cs` | 25 |
| `Error` | `BuildTaskProfile` | `string? Error` | `YamaEngine/Build/BuildProfilerSystem.cs` | 63 |
| `Error` | `CookedAssetResult` | `string? Error` | `YamaEngine/Build/CookingSystem.cs` | 237 |
| `Error` | `DeployFileResult` | `string? Error` | `YamaEngine/Build/DeploySystem.cs` | 130 |
| `Error` | `DownloadFileState` | `string? Error` | `YamaEngine/Build/HotUpdateSystem.cs` | 160 |
| `Error` | `LoadedBundle` | `string? Error` | `YamaEngine/Build/AssetBundleSystem.cs` | 264 |
| `Errors` | `AdvancedBuildReport` | `List<string> Errors` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 248 |
| `Errors` | `AdvancedBuildResult` | `List<string> Errors` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 200 |
| `Errors` | `BuildPipelineReal` | `List<string> Errors` | `YamaEngine/Build/BuildPipelineReal.cs` | 2072 |
| `Errors` | `BuildResult` | `List<string> Errors` | `YamaEngine/Build/BuildPipelineReal.cs` | 326 |
| `Errors` | `BuildResultLegacy` | `List<string> Errors` | `YamaEngine/Build/BuildPipeline.cs` | 59 |
| `Errors` | `BundleBuildResult` | `List<string> Errors` | `YamaEngine/Build/AssetBundleSystem.cs` | 322 |
| `Errors` | `CompiledScriptResult` | `List<string> Errors` | `YamaEngine/Build/BuildPipelineReal.cs` | 312 |
| `Errors` | `CookResult` | `List<string> Errors` | `YamaEngine/Build/CookingSystem.cs` | 288 |
| `Errors` | `DeployResult` | `List<string> Errors` | `YamaEngine/Build/DeploySystem.cs` | 172 |
| `Errors` | `PackageResult` | `List<string> Errors` | `YamaEngine/Build/PackageSystem.cs` | 160 |
| `Errors` | `PatchDownloadResult` | `List<string> Errors` | `YamaEngine/Build/HotUpdateSystem.cs` | 179 |
| `Errors` | `PatchInstallResult` | `List<string> Errors` | `YamaEngine/Build/HotUpdateSystem.cs` | 353 |
| `EstimatedRemainingMs` | `CookProgress` | `double EstimatedRemainingMs` | `YamaEngine/Build/CookingSystem.cs` | 663 |
| `EstimatedTimeSavedSeconds` | `BuildCacheStatistics` | `double EstimatedTimeSavedSeconds` | `YamaEngine/Build/BuildCacheSystem.cs` | 74 |
| `Evict` | `AssetCacheReal` | `void Evict(int count = 1)` | `YamaEngine/Build/AssetPackagingReal.cs` | 1078 |
| `ExecutableExists` | `PackageValidationResult` | `bool ExecutableExists` | `YamaEngine/Build/PackageSystem.cs` | 187 |
| `ExecutablePath` | `PackageResult` | `string ExecutablePath` | `YamaEngine/Build/PackageSystem.cs` | 139 |
| `Execute` | `CookingSystem` | `CookResult Execute(CookCommand command, CookProgressDelegate? progressCallback = null)` | `YamaEngine/Build/CookingSystem.cs` | 710 |
| `ExecuteUpdateAsync` | `HotUpdateManager` | `async Task<bool> ExecuteUpdateAsync(PatchManifest manifest, string installRoot, CancellationToken ct = default)` | `YamaEngine/Build/HotUpdateSystem.cs` | 608 |
| `ExportCacheManifest` | `BuildCacheSystem` | `string ExportCacheManifest()` | `YamaEngine/Build/BuildCacheSystem.cs` | 311 |
| `Failed` | `ShaderCompileStats` | `int Failed` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 314 |
| `FailedCount` | `BuildProfileData` | `int FailedCount` | `YamaEngine/Build/BuildProfilerSystem.cs` | 108 |
| `FailedCount` | `CookResult` | `int FailedCount` | `YamaEngine/Build/CookingSystem.cs` | 270 |
| `FailedCount` | `CookingSystem` | `int FailedCount` | `YamaEngine/Build/CookingSystem.cs` | 1211 |
| `FailedCount` | `DeployResult` | `int FailedCount` | `YamaEngine/Build/DeploySystem.cs` | 163 |
| `FailedFiles` | `PackageValidationResult` | `List<string> FailedFiles` | `YamaEngine/Build/PackageSystem.cs` | 199 |
| `FailedFiles` | `PatchDownloadResult` | `int FailedFiles` | `YamaEngine/Build/HotUpdateSystem.cs` | 175 |
| `FailedFiles` | `PatchInstallResult` | `int FailedFiles` | `YamaEngine/Build/HotUpdateSystem.cs` | 352 |
| `FileCount` | `BuildSizeCategory` | `int FileCount` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 276 |
| `FileCount` | `PackageResult` | `int FileCount` | `YamaEngine/Build/PackageSystem.cs` | 148 |
| `FileExistsAsync` | `DeployMethod` | `abstract Task<bool> FileExistsAsync(DeployConfig config, string remotePath, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 209 |
| `FileExistsAsync` | `FTPDeploy` | `override Task<bool> FileExistsAsync(DeployConfig config, string remotePath, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 477 |
| `FileExistsAsync` | `HTTPDeploy` | `override Task<bool> FileExistsAsync(DeployConfig config, string remotePath, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 569 |
| `FileExistsAsync` | `LANDeploy` | `override Task<bool> FileExistsAsync(DeployConfig config, string remotePath, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 373 |
| `FileExistsAsync` | `LocalDeploy` | `override Task<bool> FileExistsAsync(DeployConfig config, string remotePath, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 277 |
| `FileManifestFileName` | `AdvancedBuildPipeline` | `const string FileManifestFileName = "file_manifest.json"` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1461 |
| `FilePath` | `AssetPackageReal` | `string FilePath` | `YamaEngine/Build/AssetPackagingReal.cs` | 39 |
| `FilePath` | `DeployFileResult` | `string FilePath` | `YamaEngine/Build/DeploySystem.cs` | 112 |
| `FilePath` | `DownloadFileState` | `string FilePath` | `YamaEngine/Build/HotUpdateSystem.cs` | 154 |
| `FilePath` | `LoadedBundle` | `string FilePath` | `YamaEngine/Build/AssetBundleSystem.cs` | 246 |
| `FilePath` | `PatchFileEntry` | `string FilePath` | `YamaEngine/Build/HotUpdateSystem.cs` | 45 |
| `FileResults` | `DeployResult` | `List<DeployFileResult> FileResults` | `YamaEngine/Build/DeploySystem.cs` | 169 |
| `FileStates` | `PatchDownloadResult` | `List<DownloadFileState> FileStates` | `YamaEngine/Build/HotUpdateSystem.cs` | 178 |
| `Files` | `BuildValidationSnapshot` | `HashSet<string> Files` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 9 |
| `Files` | `FileManifestData` | `List<FileManifestEntry> Files` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1425 |
| `Files` | `PackageBuilder` | `List<PackageFileEntry> Files` | `YamaEngine/Build/PackageSystem.cs` | 876 |
| `Files` | `PatchManifest` | `List<PatchFileEntry> Files` | `YamaEngine/Build/HotUpdateSystem.cs` | 61 |
| `Filter` | `BundleBuildRule` | `string? Filter` | `YamaEngine/Build/AssetBundleSystem.cs` | 91 |
| `ForceRebuild` | `AdvancedBuildOptions` | `bool ForceRebuild` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 151 |
| `FormatVersion` | `PatchManifest` | `int FormatVersion` | `YamaEngine/Build/HotUpdateSystem.cs` | 56 |
| `FromJson` | `AssetBundleManifest` | `static AssetBundleManifest FromJson(string json)` | `YamaEngine/Build/AssetBundleSystem.cs` | 174 |
| `FromJson` | `PatchManifest` | `static PatchManifest FromJson(string json)` | `YamaEngine/Build/HotUpdateSystem.cs` | 67 |
| `FromVersion` | `PatchManifest` | `string FromVersion` | `YamaEngine/Build/HotUpdateSystem.cs` | 57 |
| `Fullscreen` | `BuildConfiguration` | `bool Fullscreen` | `YamaEngine/Build/BuildConfiguration.cs` | 72 |
| `GameAssemblyName` | `BuildConfig` | `string GameAssemblyName` | `YamaEngine/Build/BuildPipelineReal.cs` | 151 |
| `Generate` | `HotUpdatePackGenerator` | `HotUpdatePackageInfo Generate(string version, string baseVersion, string outputDir)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1243 |
| `Generate` | `PatchGenerator` | `PatchManifest Generate(string fromVersion, string toVersion, string oldDir, string newDir, string serverUrl)` | `YamaEngine/Build/HotUpdateSystem.cs` | 82 |
| `GenerateCacheKey` | `BuildCacheSystem` | `static string GenerateCacheKey(string assetPath, string platform, string configSignature)` | `YamaEngine/Build/BuildCacheSystem.cs` | 137 |
| `GenerateConfigSignature` | `BuildCacheSystem` | `static string GenerateConfigSignature(IDictionary<string, object> configParams)` | `YamaEngine/Build/BuildCacheSystem.cs` | 148 |
| `GenerateHotUpdatePackage` | `AdvancedBuildOptions` | `bool GenerateHotUpdatePackage` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 143 |
| `GenerateHtmlReport` | `BuildProfiler` | `string GenerateHtmlReport(BuildProfileData profile, BuildBottleneckReport? bottleneck = null)` | `YamaEngine/Build/BuildProfilerSystem.cs` | 405 |
| `GenerateJsonReport` | `BuildProfiler` | `string GenerateJsonReport(BuildProfileData profile, BuildBottleneckReport? bottleneck = null)` | `YamaEngine/Build/BuildProfilerSystem.cs` | 375 |
| `GenerateLOD` | `CookConfiguration` | `bool GenerateLOD` | `YamaEngine/Build/CookingSystem.cs` | 136 |
| `GenerateSplitPackages` | `AdvancedBuildOptions` | `bool GenerateSplitPackages` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 141 |
| `GenerateSymbols` | `BuildConfig` | `bool GenerateSymbols` | `YamaEngine/Build/BuildPipelineReal.cs` | 146 |
| `GeneratedAtUtc` | `AssetBundleManifest` | `DateTime GeneratedAtUtc` | `YamaEngine/Build/AssetBundleSystem.cs` | 149 |
| `GeneratedAtUtc` | `PackageBuilder` | `DateTime GeneratedAtUtc` | `YamaEngine/Build/PackageSystem.cs` | 875 |
| `GeneratedAtUtc` | `PatchManifest` | `DateTime GeneratedAtUtc` | `YamaEngine/Build/HotUpdateSystem.cs` | 59 |
| `Get` | `AssetCacheReal` | `byte[] Get(ulong hash, Func<byte[]> readAssetFunc)` | `YamaEngine/Build/AssetPackagingReal.cs` | 1005 |
| `GetArchitecture` | `PlatformMapping` | `static string GetArchitecture(TargetPlatform platform)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 461 |
| `GetAvailableResolutions` | `Platform` | `List<(int Width, int Height, int RefreshRate)> GetAvailableResolutions()` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 621 |
| `GetBundleState` | `AssetBundleLoader` | `BundleLoadState GetBundleState(string bundleName)` | `YamaEngine/Build/AssetBundleSystem.cs` | 902 |
| `GetDefaultBackend` | `PlatformMapping` | `static RHIBackend GetDefaultBackend(TargetPlatform platform)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 404 |
| `GetDefineString` | `BuildConfig` | `string GetDefineString()` | `YamaEngine/Build/BuildPipelineReal.cs` | 156 |
| `GetDependencies` | `DependencyResolverReal` | `List<string> GetDependencies(string assetPath)` | `YamaEngine/Build/BuildPipelineReal.cs` | 491 |
| `GetDependencyChain` | `AssetBundleManifest` | `List<string> GetDependencyChain(string bundleName)` | `YamaEngine/Build/AssetBundleSystem.cs` | 197 |
| `GetDepth` | `DependencyResolverReal` | `int GetDepth(string assetPath)` | `YamaEngine/Build/BuildPipelineReal.cs` | 500 |
| `GetEngineEnvironmentVariables` | `Platform` | `Dictionary<string, string> GetEngineEnvironmentVariables()` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 575 |
| `GetEnvironmentVariable` | `Platform` | `string? GetEnvironmentVariable(string name)` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 563 |
| `GetExecutableExtension` | `PlatformMapping` | `static string GetExecutableExtension(TargetPlatform platform)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 449 |
| `GetHitRate` | `AssetCacheReal` | `double GetHitRate()` | `YamaEngine/Build/AssetPackagingReal.cs` | 1139 |
| `GetPackageFormat` | `PlatformMapping` | `static PackageFormat GetPackageFormat(TargetPlatform platform)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 419 |
| `GetPrimaryDisplay` | `Platform` | `DisplayInfo? GetPrimaryDisplay()` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 615 |
| `GetRecommendedWindowDescriptor` | `Platform` | `WindowDescriptor GetRecommendedWindowDescriptor()` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 597 |
| `GetRuntimeIdentifier` | `BuildConfig` | `string GetRuntimeIdentifier()` | `YamaEngine/Build/BuildPipelineReal.cs` | 188 |
| `GetShaderTarget` | `PlatformMapping` | `static string GetShaderTarget(RHIBackend backend)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 476 |
| `GetSize` | `AssetCacheReal` | `int GetSize(ulong hash)` | `YamaEngine/Build/AssetPackagingReal.cs` | 1133 |
| `GetStatistics` | `BuildCacheSystem` | `BuildCacheStatistics GetStatistics()` | `YamaEngine/Build/BuildCacheSystem.cs` | 119 |
| `GetTargetExtension` | `BuildConfig` | `string GetTargetExtension()` | `YamaEngine/Build/BuildPipelineReal.cs` | 171 |
| `GetTextureFormat` | `CookConfiguration` | `CookTextureFormat GetTextureFormat()` | `YamaEngine/Build/CookingSystem.cs` | 169 |
| `GetTimeTrend` | `BuildProfiler` | `List<BuildTimeRecord> GetTimeTrend(int lastN = 20)` | `YamaEngine/Build/BuildProfilerSystem.cs` | 347 |
| `Gpus` | `PlatformInfo` | `List<GpuInfo> Gpus` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 76 |
| `HasChanges` | `BundleVersionDiff` | `bool HasChanges` | `YamaEngine/Build/AssetBundleSystem.cs` | 1044 |
| `HasCycle` | `DependencyResolverReal` | `bool HasCycle(out List<string> cyclePath)` | `YamaEngine/Build/BuildPipelineReal.cs` | 414 |
| `HasFeature` | `Platform` | `bool HasFeature(string feature)` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 633 |
| `Hash` | `BundleManifestEntry` | `string Hash` | `YamaEngine/Build/AssetBundleSystem.cs` | 119 |
| `Hash` | `BundleVersionManager` | `string Hash` | `YamaEngine/Build/AssetBundleSystem.cs` | 1023 |
| `Hash` | `CookingSystem` | `string Hash` | `YamaEngine/Build/CookingSystem.cs` | 1223 |
| `Hash` | `FileManifestEntry` | `string Hash` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1416 |
| `Hash` | `PackageBuilder` | `string Hash` | `YamaEngine/Build/PackageSystem.cs` | 882 |
| `HashAlgorithm` | `DeployConfig` | `string HashAlgorithm` | `YamaEngine/Build/DeploySystem.cs` | 75 |
| `HashToEntry` | `AssetPackageReal` | `Dictionary<ulong, AssetEntry> HashToEntry` | `YamaEngine/Build/AssetPackagingReal.cs` | 46 |
| `Height` | `DisplayInfo` | `int Height` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 193 |
| `Height` | `WindowDescriptor` | `int Height` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 235 |
| `HitCount` | `BuildCacheStatistics` | `long HitCount` | `YamaEngine/Build/BuildCacheSystem.cs` | 59 |
| `HitRate` | `BuildCacheStatistics` | `double HitRate` | `YamaEngine/Build/BuildCacheSystem.cs` | 65 |
| `HostName` | `LANDevice` | `string HostName` | `YamaEngine/Build/DeploySystem.cs` | 595 |
| `HotUpdateBaseVersion` | `AdvancedBuildOptions` | `string? HotUpdateBaseVersion` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 145 |
| `HotUpdateManager` | `HotUpdateManager` | `HotUpdateManager(HotUpdateConfig config)` | `YamaEngine/Build/HotUpdateSystem.cs` | 551 |
| `HotUpdatePackGenerator` | `HotUpdatePackGenerator` | `HotUpdatePackGenerator(string currentCookDir, string buildCacheDir)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1231 |
| `HotUpdatePackage` | `AdvancedBuildResult` | `HotUpdatePackageInfo? HotUpdatePackage` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 192 |
| `HotUpdateStateDelegate` | `HotUpdateState` | `delegate void HotUpdateStateDelegate(HotUpdateState state, string message)` | `YamaEngine/Build/HotUpdateSystem.cs` | 538 |
| `HtmlCanvasHeight` | `PackageConfig` | `int HtmlCanvasHeight` | `YamaEngine/Build/PackageSystem.cs` | 102 |
| `HtmlCanvasWidth` | `PackageConfig` | `int HtmlCanvasWidth` | `YamaEngine/Build/PackageSystem.cs` | 99 |
| `HtmlTitle` | `PackageConfig` | `string HtmlTitle` | `YamaEngine/Build/PackageSystem.cs` | 96 |
| `IPAddress` | `LANDevice` | `string IPAddress` | `YamaEngine/Build/DeploySystem.cs` | 598 |
| `IconPath` | `BuildConfiguration` | `string? IconPath` | `YamaEngine/Build/BuildConfiguration.cs` | 66 |
| `IconPath` | `PackageConfig` | `string? IconPath` | `YamaEngine/Build/PackageSystem.cs` | 63 |
| `IlSizeAfterTrim` | `AotCompileStats` | `long IlSizeAfterTrim` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 347 |
| `IlSizeBeforeTrim` | `AotCompileStats` | `long IlSizeBeforeTrim` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 345 |
| `ImportCacheManifest` | `BuildCacheSystem` | `void ImportCacheManifest(string jsonManifest)` | `YamaEngine/Build/BuildCacheSystem.cs` | 330 |
| `IncludeScripts` | `BuildConfiguration` | `bool IncludeScripts` | `YamaEngine/Build/BuildConfiguration.cs` | 42 |
| `IncludeSource` | `BuildConfiguration` | `bool IncludeSource` | `YamaEngine/Build/BuildConfiguration.cs` | 45 |
| `Incremental` | `AdvancedBuildOptions` | `bool Incremental` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 133 |
| `Incremental` | `CookConfiguration` | `bool Incremental` | `YamaEngine/Build/CookingSystem.cs` | 160 |
| `Incremental` | `DeployConfig` | `bool Incremental` | `YamaEngine/Build/DeploySystem.cs` | 78 |
| `IncrementalBuild` | `BuildConfig` | `bool IncrementalBuild` | `YamaEngine/Build/BuildPipelineReal.cs` | 153 |
| `Index` | `DisplayInfo` | `int Index` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 184 |
| `Info` | `Platform` | `PlatformInfo Info` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 281 |
| `InputSizeBytes` | `BuildTaskProfile` | `long InputSizeBytes` | `YamaEngine/Build/BuildProfilerSystem.cs` | 54 |
| `Install` | `PatchInstaller` | `PatchInstallResult Install(PatchManifest manifest, string installRoot, string downloadedDir)` | `YamaEngine/Build/HotUpdateSystem.cs` | 366 |
| `InstalledFiles` | `PatchInstallResult` | `int InstalledFiles` | `YamaEngine/Build/HotUpdateSystem.cs` | 350 |
| `InstallerPath` | `BuildResultLegacy` | `string? InstallerPath` | `YamaEngine/Build/BuildPipeline.cs` | 58 |
| `IntegrityCheckPassed` | `PackageValidationResult` | `bool IntegrityCheckPassed` | `YamaEngine/Build/PackageSystem.cs` | 181 |
| `IntermediateDirectory` | `BuildConfig` | `string IntermediateDirectory` | `YamaEngine/Build/BuildPipelineReal.cs` | 150 |
| `Invalidate` | `BuildCacheSystem` | `void Invalidate(string cacheKey)` | `YamaEngine/Build/BuildCacheSystem.cs` | 208 |
| `IoHeavyTasks` | `BuildBottleneckReport` | `List<BuildTaskProfile> IoHeavyTasks` | `YamaEngine/Build/BuildProfilerSystem.cs` | 141 |
| `IoWaitMs` | `BuildTaskProfile` | `double IoWaitMs` | `YamaEngine/Build/BuildProfilerSystem.cs` | 48 |
| `Is64BitOS` | `PlatformInfo` | `bool Is64BitOS` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 82 |
| `Is64BitProcess` | `PlatformInfo` | `bool Is64BitProcess` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 79 |
| `IsAvailable` | `LANDevice` | `bool IsAvailable` | `YamaEngine/Build/DeploySystem.cs` | 604 |
| `IsCaseSensitive` | `Platform` | `bool IsCaseSensitive` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 548 |
| `IsCooking` | `CookingSystem` | `bool IsCooking` | `YamaEngine/Build/CookingSystem.cs` | 699 |
| `IsDependency` | `BundleBuildEntry` | `bool IsDependency` | `YamaEngine/Build/AssetBundleSystem.cs` | 79 |
| `IsDesktop` | `Platform` | `bool IsDesktop` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 308 |
| `IsError` | `BuildProgress` | `bool IsError` | `YamaEngine/Build/BuildPipeline.cs` | 48 |
| `IsLinux` | `Platform` | `bool IsLinux` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 299 |
| `IsLoaded` | `AssetPackageReal` | `bool IsLoaded` | `YamaEngine/Build/AssetPackagingReal.cs` | 43 |
| `IsMacOS` | `Platform` | `bool IsMacOS` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 302 |
| `IsMobile` | `Platform` | `bool IsMobile` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 305 |
| `IsMobilePlatform` | `PlatformCapabilities` | `bool IsMobilePlatform` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 166 |
| `IsPrimary` | `DisplayInfo` | `bool IsPrimary` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 205 |
| `IsValid` | `PackageValidationResult` | `bool IsValid` | `YamaEngine/Build/PackageSystem.cs` | 178 |
| `IsWeb` | `Platform` | `bool IsWeb` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 311 |
| `IsWindows` | `Platform` | `bool IsWindows` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 296 |
| `Issues` | `BuildValidationReport` | `List<BuildValidationIssue> Issues` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 29 |
| `Issues` | `CodeHealthReport` | `List<CodeHealthIssue> Issues` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 78 |
| `LastAccessTime` | `AssetCacheReal` | `DateTime LastAccessTime` | `YamaEngine/Build/AssetPackagingReal.cs` | 1231 |
| `LastAccessTime` | `LoadedBundle` | `DateTime LastAccessTime` | `YamaEngine/Build/AssetBundleSystem.cs` | 267 |
| `LastAccessTimeUtc` | `BuildCacheEntry` | `DateTime LastAccessTimeUtc` | `YamaEngine/Build/BuildCacheSystem.cs` | 44 |
| `LastDeployManifestPath` | `DeployConfig` | `string? LastDeployManifestPath` | `YamaEngine/Build/DeploySystem.cs` | 81 |
| `LastModified` | `AssetEntry` | `DateTime LastModified` | `YamaEngine/Build/AssetPackagingReal.cs` | 31 |
| `LatestVersion` | `UpdateCheckResult` | `string LatestVersion` | `YamaEngine/Build/HotUpdateSystem.cs` | 527 |
| `LaunchScriptFileName` | `BuildPipeline` | `const string LaunchScriptFileName = "launch.bat"` | `YamaEngine/Build/BuildPipeline.cs` | 114 |
| `Level` | `CookLogEntry` | `CookLogLevel Level` | `YamaEngine/Build/CookingSystem.cs` | 578 |
| `LevelPath` | `CookCommand` | `string? LevelPath` | `YamaEngine/Build/CookingSystem.cs` | 194 |
| `Line` | `CodeHealthIssue` | `int Line` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 73 |
| `Load` | `AssetBundleManifest` | `static AssetBundleManifest Load(string path)` | `YamaEngine/Build/AssetBundleSystem.cs` | 190 |
| `Load` | `PatchManifest` | `static PatchManifest Load(string path)` | `YamaEngine/Build/HotUpdateSystem.cs` | 69 |
| `LoadBundle` | `AssetBundleLoader` | `LoadedBundle? LoadBundle(string bundleName)` | `YamaEngine/Build/AssetBundleSystem.cs` | 735 |
| `LoadBundleAsync` | `AssetBundleLoader` | `async Task<LoadedBundle?> LoadBundleAsync(string bundleName)` | `YamaEngine/Build/AssetBundleSystem.cs` | 812 |
| `LoadBundleFromMemory` | `AssetBundleLoader` | `LoadedBundle LoadBundleFromMemory(string bundleName, byte[] data)` | `YamaEngine/Build/AssetBundleSystem.cs` | 820 |
| `LoadDurationMs` | `LoadedBundle` | `double LoadDurationMs` | `YamaEngine/Build/AssetBundleSystem.cs` | 258 |
| `LoadManifest` | `AssetBundleLoader` | `void LoadManifest()` | `YamaEngine/Build/AssetBundleSystem.cs` | 723 |
| `LoadedAssetCount` | `LoadedBundle` | `int LoadedAssetCount` | `YamaEngine/Build/AssetBundleSystem.cs` | 261 |
| `LoadedCount` | `AssetBundleLoader` | `int LoadedCount` | `YamaEngine/Build/AssetBundleSystem.cs` | 700 |
| `Log` | `CookLogger` | `void Log(CookLogLevel level, string message, string? assetPath = null, int workerId = -1)` | `YamaEngine/Build/CookingSystem.cs` | 596 |
| `LogFilePath` | `CookResult` | `string? LogFilePath` | `YamaEngine/Build/CookingSystem.cs` | 291 |
| `Lookup` | `BuildCacheSystem` | `BuildCacheEntry? Lookup(string cacheKey, string expectedContentHash)` | `YamaEngine/Build/BuildCacheSystem.cs` | 160 |
| `Manifest` | `BundleBuildResult` | `AssetBundleManifest? Manifest` | `YamaEngine/Build/AssetBundleSystem.cs` | 307 |
| `Manifest` | `UpdateCheckResult` | `PatchManifest? Manifest` | `YamaEngine/Build/HotUpdateSystem.cs` | 531 |
| `ManifestFileName` | `BuildPipeline` | `const string ManifestFileName = "build_manifest.json"` | `YamaEngine/Build/BuildPipeline.cs` | 111 |
| `ManifestPath` | `HotUpdatePackageInfo` | `string ManifestPath` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 387 |
| `ManualEntries` | `BundleBuildRule` | `List<BundleBuildEntry>? ManualEntries` | `YamaEngine/Build/AssetBundleSystem.cs` | 94 |
| `MaterialCount` | `AssetStatistics` | `int MaterialCount` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 293 |
| `MaxAnisotropy` | `PlatformCapabilities` | `int MaxAnisotropy` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 148 |
| `MaxBundleSizeBytes` | `BundleBuildRule` | `long MaxBundleSizeBytes` | `YamaEngine/Build/AssetBundleSystem.cs` | 97 |
| `MaxComputeThreadGroupSize` | `PlatformCapabilities` | `(int X, int Y, int Z) MaxComputeThreadGroupSize` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 157 |
| `MaxDirect3DVersion` | `PlatformCapabilities` | `string MaxDirect3DVersion` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 175 |
| `MaxMemoryBytes` | `AssetCacheReal` | `long MaxMemoryBytes` | `YamaEngine/Build/AssetPackagingReal.cs` | 978 |
| `MaxMetalVersion` | `PlatformCapabilities` | `string MaxMetalVersion` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 172 |
| `MaxParallelCookJobs` | `BuildConfig` | `int MaxParallelCookJobs` | `YamaEngine/Build/BuildPipelineReal.cs` | 152 |
| `MaxParallelDownloads` | `HotUpdateConfig` | `int MaxParallelDownloads` | `YamaEngine/Build/HotUpdateSystem.cs` | 33 |
| `MaxParallelTransfers` | `DeployConfig` | `int MaxParallelTransfers` | `YamaEngine/Build/DeploySystem.cs` | 84 |
| `MaxParallelWorkers` | `CookConfiguration` | `int MaxParallelWorkers` | `YamaEngine/Build/CookingSystem.cs` | 148 |
| `MaxRenderTargets` | `PlatformCapabilities` | `int MaxRenderTargets` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 160 |
| `MaxRetries` | `DeployConfig` | `int MaxRetries` | `YamaEngine/Build/DeploySystem.cs` | 93 |
| `MaxTexture3DSize` | `PlatformCapabilities` | `int MaxTexture3DSize` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 151 |
| `MaxTextureArrayLayers` | `PlatformCapabilities` | `int MaxTextureArrayLayers` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 154 |
| `MaxTextureResolution` | `CookConfiguration` | `int MaxTextureResolution` | `YamaEngine/Build/CookingSystem.cs` | 151 |
| `MaxTextureSize` | `PlatformCapabilities` | `int MaxTextureSize` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 145 |
| `MaxVulkanVersion` | `PlatformCapabilities` | `string MaxVulkanVersion` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 169 |
| `MemoryHeavyTasks` | `BuildBottleneckReport` | `List<BuildTaskProfile> MemoryHeavyTasks` | `YamaEngine/Build/BuildProfilerSystem.cs` | 144 |
| `MeshCount` | `AssetStatistics` | `int MeshCount` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 287 |
| `MeshLODCount` | `CookConfiguration` | `int MeshLODCount` | `YamaEngine/Build/CookingSystem.cs` | 154 |
| `MeshSettings` | `AdvancedBuildOptions` | `MeshCookSettings? MeshSettings` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 155 |
| `Message` | `BuildProgress` | `string Message` | `YamaEngine/Build/BuildPipeline.cs` | 47 |
| `Message` | `BuildValidationIssue` | `string Message` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 24 |
| `Message` | `CodeHealthIssue` | `string Message` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 72 |
| `Message` | `CookLogEntry` | `string Message` | `YamaEngine/Build/CookingSystem.cs` | 579 |
| `Metadata` | `DeployConfig` | `Dictionary<string, string> Metadata` | `YamaEngine/Build/DeploySystem.cs` | 99 |
| `MethodName` | `DeployMethod` | `abstract string MethodName` | `YamaEngine/Build/DeploySystem.cs` | 188 |
| `MethodName` | `FTPDeploy` | `override string MethodName` | `YamaEngine/Build/DeploySystem.cs` | 408 |
| `MethodName` | `HTTPDeploy` | `override string MethodName` | `YamaEngine/Build/DeploySystem.cs` | 501 |
| `MethodName` | `LANDeploy` | `override string MethodName` | `YamaEngine/Build/DeploySystem.cs` | 326 |
| `MethodName` | `LocalDeploy` | `override string MethodName` | `YamaEngine/Build/DeploySystem.cs` | 217 |
| `MethodsIdentified` | `AotCompileStats` | `int MethodsIdentified` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 331 |
| `MethodsPrecompiled` | `AotCompileStats` | `int MethodsPrecompiled` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 333 |
| `MethodsTrimmed` | `AotCompileStats` | `int MethodsTrimmed` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 337 |
| `MinHeight` | `WindowDescriptor` | `int MinHeight` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 262 |
| `MinWidth` | `WindowDescriptor` | `int MinWidth` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 259 |
| `MissCount` | `BuildCacheStatistics` | `long MissCount` | `YamaEngine/Build/BuildCacheSystem.cs` | 62 |
| `MissingFiles` | `PackageValidationResult` | `List<string> MissingFiles` | `YamaEngine/Build/PackageSystem.cs` | 196 |
| `Mode` | `WindowDescriptor` | `WindowMode Mode` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 244 |
| `ModifiedBundles` | `BundleVersionDiff` | `List<string> ModifiedBundles` | `YamaEngine/Build/AssetBundleSystem.cs` | 1041 |
| `MountPackage` | `AssetPackagerReal` | `AssetPackageReal MountPackage(string path, string? mountPoint = null)` | `YamaEngine/Build/AssetPackagingReal.cs` | 158 |
| `MountPoint` | `AssetPackageReal` | `string MountPoint` | `YamaEngine/Build/AssetPackagingReal.cs` | 42 |
| `MountedPackages` | `AssetPackagerReal` | `IReadOnlyList<AssetPackageReal> MountedPackages` | `YamaEngine/Build/AssetPackagingReal.cs` | 67 |
| `Name` | `DisplayInfo` | `string Name` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 187 |
| `Name` | `GpuInfo` | `string Name` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 97 |
| `Name` | `SplitPackageInfo` | `string Name` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 356 |
| `NativeCodeSize` | `AotCompileStats` | `long NativeCodeSize` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 343 |
| `NewFilePath` | `PatchFileEntry` | `string? NewFilePath` | `YamaEngine/Build/HotUpdateSystem.cs` | 50 |
| `NewHash` | `PatchFileEntry` | `string NewHash` | `YamaEngine/Build/HotUpdateSystem.cs` | 46 |
| `NormalizePath` | `Platform` | `string NormalizePath(string path)` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 537 |
| `OSName` | `PlatformInfo` | `string OSName` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 58 |
| `OSVersion` | `PlatformInfo` | `string OSVersion` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 61 |
| `Offset` | `AssetEntry` | `long Offset` | `YamaEngine/Build/AssetPackagingReal.cs` | 26 |
| `OldHash` | `PatchFileEntry` | `string OldHash` | `YamaEngine/Build/HotUpdateSystem.cs` | 47 |
| `OnBuildComplete` | `ConsoleBuildProgress` | `void OnBuildComplete(BuildStatus status, double totalMs)` | `YamaEngine/Build/BuildPipelineReal.cs` | 252 |
| `OnBuildError` | `ConsoleBuildProgress` | `void OnBuildError(BuildStep step, string message, string? detail)` | `YamaEngine/Build/BuildPipelineReal.cs` | 264 |
| `OnBuildLog` | `ConsoleBuildProgress` | `void OnBuildLog(BuildStep step, string message)` | `YamaEngine/Build/BuildPipelineReal.cs` | 271 |
| `OnProgress` | `BuildPipeline` | `event Action<BuildProgress>? OnProgress` | `YamaEngine/Build/BuildPipeline.cs` | 103 |
| `OnStepComplete` | `ConsoleBuildProgress` | `void OnStepComplete(BuildStep step, double elapsedMs)` | `YamaEngine/Build/BuildPipelineReal.cs` | 247 |
| `OnStepProgress` | `ConsoleBuildProgress` | `void OnStepProgress(BuildStep step, int current, int total, float percent)` | `YamaEngine/Build/BuildPipelineReal.cs` | 232 |
| `OnStepStart` | `ConsoleBuildProgress` | `void OnStepStart(BuildStep step, string description)` | `YamaEngine/Build/BuildPipelineReal.cs` | 226 |
| `OutputDirectory` | `AdvancedBuildOptions` | `string OutputDirectory` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 119 |
| `OutputDirectory` | `AdvancedBuildResult` | `string OutputDirectory` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 172 |
| `OutputDirectory` | `BuildConfig` | `string OutputDirectory` | `YamaEngine/Build/BuildPipelineReal.cs` | 149 |
| `OutputDirectory` | `BuildOptions` | `string OutputDirectory` | `YamaEngine/Build/BuildPipeline.cs` | 82 |
| `OutputDirectory` | `BuildResultLegacy` | `string OutputDirectory` | `YamaEngine/Build/BuildPipeline.cs` | 67 |
| `OutputDirectory` | `BundleBuildResult` | `string OutputDirectory` | `YamaEngine/Build/AssetBundleSystem.cs` | 304 |
| `OutputDirectory` | `CookConfiguration` | `string OutputDirectory` | `YamaEngine/Build/CookingSystem.cs` | 127 |
| `OutputDirectory` | `CookResult` | `string OutputDirectory` | `YamaEngine/Build/CookingSystem.cs` | 255 |
| `OutputDirectory` | `PackageConfig` | `string OutputDirectory` | `YamaEngine/Build/PackageSystem.cs` | 72 |
| `OutputDirectory` | `PackageResult` | `string OutputDirectory` | `YamaEngine/Build/PackageSystem.cs` | 133 |
| `OutputPath` | `BuildCacheEntry` | `string OutputPath` | `YamaEngine/Build/BuildCacheSystem.cs` | 35 |
| `OutputPath` | `BuildConfiguration` | `string OutputPath` | `YamaEngine/Build/BuildConfiguration.cs` | 24 |
| `OutputPath` | `BuildResult` | `string OutputPath` | `YamaEngine/Build/BuildPipelineReal.cs` | 320 |
| `OutputPath` | `BuildResultLegacy` | `string OutputPath` | `YamaEngine/Build/BuildPipeline.cs` | 57 |
| `OutputPath` | `CookWorkItem` | `string OutputPath` | `YamaEngine/Build/CookingSystem.cs` | 545 |
| `OutputPath` | `CookedAssetResult` | `string OutputPath` | `YamaEngine/Build/CookingSystem.cs` | 219 |
| `OutputPath` | `CookingSystem` | `string OutputPath` | `YamaEngine/Build/CookingSystem.cs` | 1199 |
| `OutputPath` | `CookingSystem` | `string OutputPath` | `YamaEngine/Build/CookingSystem.cs` | 1221 |
| `OutputPath` | `HotUpdatePackageInfo` | `string OutputPath` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 375 |
| `OutputPath` | `SplitPackageInfo` | `string OutputPath` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 360 |
| `OutputSizeBytes` | `BuildCacheEntry` | `long OutputSizeBytes` | `YamaEngine/Build/BuildCacheSystem.cs` | 38 |
| `OutputSizeBytes` | `BuildTaskProfile` | `long OutputSizeBytes` | `YamaEngine/Build/BuildProfilerSystem.cs` | 57 |
| `OutputSizeBytes` | `CookedAssetResult` | `long OutputSizeBytes` | `YamaEngine/Build/CookingSystem.cs` | 231 |
| `PackageFormat` | `AdvancedBuildResult` | `PackageFormat PackageFormat` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 182 |
| `PackageFormat` | `PackageResult` | `string PackageFormat` | `YamaEngine/Build/PackageSystem.cs` | 136 |
| `PackageName` | `AssetPackageReal` | `string PackageName` | `YamaEngine/Build/AssetPackagingReal.cs` | 37 |
| `PackageSizeBytes` | `BuildResult` | `long PackageSizeBytes` | `YamaEngine/Build/BuildPipelineReal.cs` | 325 |
| `Password` | `DeployConfig` | `string? Password` | `YamaEngine/Build/DeploySystem.cs` | 63 |
| `PatchDescription` | `UpdateCheckResult` | `string PatchDescription` | `YamaEngine/Build/HotUpdateSystem.cs` | 530 |
| `PatchDownloader` | `PatchDownloader` | `PatchDownloader(HotUpdateConfig config)` | `YamaEngine/Build/HotUpdateSystem.cs` | 190 |
| `PatchInstaller` | `PatchInstaller` | `PatchInstaller(HotUpdateConfig config)` | `YamaEngine/Build/HotUpdateSystem.cs` | 363 |
| `PatchSizeBytes` | `UpdateCheckResult` | `long PatchSizeBytes` | `YamaEngine/Build/HotUpdateSystem.cs` | 529 |
| `PatchStorageDirectory` | `HotUpdateConfig` | `string PatchStorageDirectory` | `YamaEngine/Build/HotUpdateSystem.cs` | 34 |
| `Path` | `PackageBuilder` | `string Path` | `YamaEngine/Build/PackageSystem.cs` | 881 |
| `PathEquals` | `Platform` | `bool PathEquals(string pathA, string pathB)` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 553 |
| `PathToEntry` | `AssetPackageReal` | `Dictionary<string, AssetEntry> PathToEntry` | `YamaEngine/Build/AssetPackagingReal.cs` | 47 |
| `PdbPath` | `CompiledScriptResult` | `string PdbPath` | `YamaEngine/Build/BuildPipelineReal.cs` | 308 |
| `PeakGcMemoryBytes` | `BuildProfileData` | `long PeakGcMemoryBytes` | `YamaEngine/Build/BuildProfilerSystem.cs` | 114 |
| `PeakMemoryDeltaBytes` | `BuildTaskProfile` | `long PeakMemoryDeltaBytes` | `YamaEngine/Build/BuildProfilerSystem.cs` | 51 |
| `PeakProcessMemoryBytes` | `BuildProfileData` | `long PeakProcessMemoryBytes` | `YamaEngine/Build/BuildProfilerSystem.cs` | 111 |
| `Percent` | `BuildProgress` | `float Percent` | `YamaEngine/Build/BuildPipeline.cs` | 50 |
| `Percentage` | `BuildSizeCategory` | `float Percentage` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 274 |
| `PhaseTimingsMs` | `AdvancedBuildReport` | `Dictionary<string, double> PhaseTimingsMs` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 244 |
| `PhaseTimingsMs` | `AdvancedBuildResult` | `Dictionary<string, double> PhaseTimingsMs` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 196 |
| `PhaseTimingsMs` | `BuildProfileData` | `Dictionary<string, double> PhaseTimingsMs` | `YamaEngine/Build/BuildProfilerSystem.cs` | 96 |
| `PhaseTimingsMs` | `BuildTimeRecord` | `Dictionary<string, double> PhaseTimingsMs` | `YamaEngine/Build/BuildProfilerSystem.cs` | 169 |
| `PhaseTimingsMs` | `PackageResult` | `Dictionary<string, double> PhaseTimingsMs` | `YamaEngine/Build/PackageSystem.cs` | 151 |
| `Platform` | `AdvancedBuildOptions` | `TargetPlatform Platform` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 115 |
| `Platform` | `AdvancedBuildReport` | `string Platform` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 220 |
| `Platform` | `AdvancedBuildResult` | `TargetPlatform Platform` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 176 |
| `Platform` | `BuildCacheEntry` | `string Platform` | `YamaEngine/Build/BuildCacheSystem.cs` | 47 |
| `Platform` | `BuildProfileData` | `string Platform` | `YamaEngine/Build/BuildProfilerSystem.cs` | 81 |
| `Platform` | `BuildTimeRecord` | `string Platform` | `YamaEngine/Build/BuildProfilerSystem.cs` | 164 |
| `Platform` | `CookConfiguration` | `CookPlatform Platform` | `YamaEngine/Build/CookingSystem.cs` | 124 |
| `Platform` | `CookResult` | `CookPlatform Platform` | `YamaEngine/Build/CookingSystem.cs` | 252 |
| `Platform` | `CookingSystem` | `string Platform` | `YamaEngine/Build/CookingSystem.cs` | 1206 |
| `Platform` | `PackageBuilder` | `string Platform` | `YamaEngine/Build/PackageSystem.cs` | 874 |
| `Platform` | `PlatformInfo` | `RuntimePlatform Platform` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 52 |
| `PlatformName` | `Platform` | `string PlatformName` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 293 |
| `Port` | `DeployConfig` | `int Port` | `YamaEngine/Build/DeploySystem.cs` | 57 |
| `Port` | `LANDevice` | `int Port` | `YamaEngine/Build/DeploySystem.cs` | 601 |
| `PreferredMonitor` | `WindowDescriptor` | `int PreferredMonitor` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 256 |
| `PreprocessorDefines` | `BuildConfig` | `Dictionary<string, string> PreprocessorDefines` | `YamaEngine/Build/BuildPipelineReal.cs` | 154 |
| `ProcessedAssets` | `CookProgress` | `int ProcessedAssets` | `YamaEngine/Build/CookingSystem.cs` | 654 |
| `ProcessedCount` | `CookWorker` | `int ProcessedCount` | `YamaEngine/Build/CookingSystem.cs` | 312 |
| `ProcessorCount` | `PlatformInfo` | `int ProcessorCount` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 70 |
| `ProductName` | `BuildConfiguration` | `string ProductName` | `YamaEngine/Build/BuildConfiguration.cs` | 63 |
| `Profile` | `AdvancedBuildOptions` | `BuildProfile Profile` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 117 |
| `Profile` | `AdvancedBuildReport` | `string Profile` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 222 |
| `Profile` | `AdvancedBuildResult` | `BuildProfile Profile` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 178 |
| `ProfileId` | `BuildProfileData` | `string ProfileId` | `YamaEngine/Build/BuildProfilerSystem.cs` | 75 |
| `Progress` | `CookProgress` | `double Progress` | `YamaEngine/Build/CookingSystem.cs` | 657 |
| `Progress` | `DownloadFileState` | `double Progress` | `YamaEngine/Build/HotUpdateSystem.cs` | 158 |
| `ProjectName` | `AdvancedBuildOptions` | `string ProjectName` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 113 |
| `ProjectName` | `AdvancedBuildReport` | `string ProjectName` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 218 |
| `ProjectName` | `BuildOptions` | `string ProjectName` | `YamaEngine/Build/BuildPipeline.cs` | 79 |
| `ProjectName` | `BuildProfileData` | `string ProjectName` | `YamaEngine/Build/BuildProfilerSystem.cs` | 78 |
| `ProjectName` | `BuildTimeRecord` | `string ProjectName` | `YamaEngine/Build/BuildProfilerSystem.cs` | 163 |
| `ProjectName` | `PackageBuilder` | `string ProjectName` | `YamaEngine/Build/PackageSystem.cs` | 872 |
| `ProjectName` | `PackageConfig` | `string ProjectName` | `YamaEngine/Build/PackageSystem.cs` | 42 |
| `ProjectPath` | `BuildConfiguration` | `string ProjectPath` | `YamaEngine/Build/BuildConfiguration.cs` | 21 |
| `ProjectRoot` | `BuildConfig` | `string ProjectRoot` | `YamaEngine/Build/BuildPipelineReal.cs` | 148 |
| `Put` | `AssetCacheReal` | `void Put(ulong hash, byte[] data)` | `YamaEngine/Build/AssetPackagingReal.cs` | 1034 |
| `PutCached` | `BuildCache` | `void PutCached(string assetPath, string sourceHash, string processedFile)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1128 |
| `RHIBackend` | `AdvancedBuildReport` | `string RHIBackend` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 224 |
| `ReadAsset` | `AssetPackagerReal` | `byte[] ReadAsset(AssetPackageReal package, ulong entryHash)` | `YamaEngine/Build/AssetPackagingReal.cs` | 258 |
| `ReadAssetByPath` | `AssetPackagerReal` | `byte[] ReadAssetByPath(AssetPackageReal package, string assetPath)` | `YamaEngine/Build/AssetPackagingReal.cs` | 271 |
| `ReadAssetFromAny` | `AssetPackagerReal` | `byte[] ReadAssetFromAny(ulong entryHash)` | `YamaEngine/Build/AssetPackagingReal.cs` | 338 |
| `ReadmeFileName` | `BuildPipeline` | `const string ReadmeFileName = "README.txt"` | `YamaEngine/Build/BuildPipeline.cs` | 117 |
| `Recommendations` | `BuildBottleneckReport` | `List<string> Recommendations` | `YamaEngine/Build/BuildProfilerSystem.cs` | 150 |
| `RecordTask` | `BuildProfiler` | `void RecordTask(BuildTaskProfile task)` | `YamaEngine/Build/BuildProfilerSystem.cs` | 244 |
| `RecordVersion` | `BundleVersionManager` | `void RecordVersion(string bundleName, string version, string hash, long size)` | `YamaEngine/Build/AssetBundleSystem.cs` | 931 |
| `RefCount` | `LoadedBundle` | `int RefCount` | `YamaEngine/Build/AssetBundleSystem.cs` | 252 |
| `Refresh` | `Platform` | `void Refresh()` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 324 |
| `RefreshRate` | `DisplayInfo` | `int RefreshRate` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 196 |
| `RegisterTarget` | `DeployManager` | `void RegisterTarget(string name, DeployConfig config)` | `YamaEngine/Build/DeploySystem.cs` | 641 |
| `RelativePath` | `FileManifestEntry` | `string RelativePath` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1414 |
| `Release` | `LoadedBundle` | `bool Release()` | `YamaEngine/Build/AssetBundleSystem.cs` | 277 |
| `RemotePath` | `DeployConfig` | `string RemotePath` | `YamaEngine/Build/DeploySystem.cs` | 66 |
| `Remove` | `AssetCacheReal` | `bool Remove(ulong hash)` | `YamaEngine/Build/AssetPackagingReal.cs` | 1108 |
| `RemovedBundles` | `BundleVersionDiff` | `List<string> RemovedBundles` | `YamaEngine/Build/AssetBundleSystem.cs` | 1038 |
| `RemovedFileCount` | `HotUpdatePackageInfo` | `int RemovedFileCount` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 383 |
| `RemovedFiles` | `HotUpdateManifest` | `List<string> RemovedFiles` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1407 |
| `ReportFileName` | `AdvancedBuildPipeline` | `const string ReportFileName = "advanced_build_report.json"` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1457 |
| `ReportFileName` | `BuildPipeline` | `const string ReportFileName = "build_report.json"` | `YamaEngine/Build/BuildPipeline.cs` | 120 |
| `ReportPath` | `AdvancedBuildResult` | `string ReportPath` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 174 |
| `ReportPath` | `BuildResultLegacy` | `string ReportPath` | `YamaEngine/Build/BuildPipeline.cs` | 70 |
| `RequireDirectory` | `AdvancedBuildValidationPipeline` | `AdvancedBuildValidationPipeline RequireDirectory(string path)` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 43 |
| `RequireFile` | `AdvancedBuildValidationPipeline` | `AdvancedBuildValidationPipeline RequireFile(string path)` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 37 |
| `RequireSetting` | `AdvancedBuildValidationPipeline` | `AdvancedBuildValidationPipeline RequireSetting(string key, string value)` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 49 |
| `Resizable` | `WindowDescriptor` | `bool Resizable` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 247 |
| `Resolve` | `DependencyResolverReal` | `List<string> Resolve(AssetDescriptor[] assets)` | `YamaEngine/Build/BuildPipelineReal.cs` | 477 |
| `Rollback` | `PatchInstaller` | `bool Rollback(string installRoot)` | `YamaEngine/Build/HotUpdateSystem.cs` | 453 |
| `RollbackAsync` | `DeployManager` | `async Task<bool> RollbackAsync(string targetName, CancellationToken ct = default)` | `YamaEngine/Build/DeploySystem.cs` | 817 |
| `RootSignature` | `HotUpdatePackageInfo` | `string RootSignature` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 385 |
| `RuleType` | `BundleBuildRule` | `BundleRuleType RuleType` | `YamaEngine/Build/AssetBundleSystem.cs` | 88 |
| `Run` | `CookWorker` | `void Run()` | `YamaEngine/Build/CookingSystem.cs` | 331 |
| `RuntimeBinaryDirectory` | `AdvancedBuildOptions` | `string? RuntimeBinaryDirectory` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 129 |
| `RuntimeBinaryDirectory` | `PackageConfig` | `string RuntimeBinaryDirectory` | `YamaEngine/Build/PackageSystem.cs` | 69 |
| `RuntimeDllsComplete` | `PackageValidationResult` | `bool RuntimeDllsComplete` | `YamaEngine/Build/PackageSystem.cs` | 190 |
| `Save` | `AssetBundleManifest` | `void Save(string path)` | `YamaEngine/Build/AssetBundleSystem.cs` | 183 |
| `Save` | `PatchManifest` | `void Save(string path)` | `YamaEngine/Build/HotUpdateSystem.cs` | 68 |
| `SaveIndex` | `BuildCache` | `void SaveIndex()` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1146 |
| `SaveReport` | `BuildProfiler` | `void SaveReport(BuildProfileData profile, string? directory = null)` | `YamaEngine/Build/BuildProfilerSystem.cs` | 448 |
| `SaveToFile` | `CookLogger` | `void SaveToFile(string path)` | `YamaEngine/Build/CookingSystem.cs` | 608 |
| `SavedAtUtc` | `BuildCache` | `DateTime SavedAtUtc` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1210 |
| `SceneCount` | `BuildResultLegacy` | `int SceneCount` | `YamaEngine/Build/BuildPipeline.cs` | 61 |
| `SceneName` | `AdvancedBuildOptions` | `string SceneName` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 125 |
| `SceneName` | `BuildOptions` | `string SceneName` | `YamaEngine/Build/BuildPipeline.cs` | 85 |
| `Scenes` | `BuildConfiguration` | `List<string> Scenes` | `YamaEngine/Build/BuildConfiguration.cs` | 36 |
| `ScriptBackend` | `BuildConfig` | `ScriptBackend ScriptBackend` | `YamaEngine/Build/BuildPipelineReal.cs` | 142 |
| `ScriptCount` | `CompiledScriptResult` | `int ScriptCount` | `YamaEngine/Build/BuildPipelineReal.cs` | 309 |
| `ScriptSourceDirectory` | `AdvancedBuildOptions` | `string? ScriptSourceDirectory` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 127 |
| `SelectTextureFormat` | `AssetCookerReal` | `TextureCompressionFormat SelectTextureFormat(AssetDescriptor asset)` | `YamaEngine/Build/BuildPipelineReal.cs` | 544 |
| `ServerUrl` | `HotUpdateConfig` | `string ServerUrl` | `YamaEngine/Build/HotUpdateSystem.cs` | 29 |
| `SetEnvironmentVariable` | `Platform` | `void SetEnvironmentVariable(string name, string? value)` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 569 |
| `SetProgressCallback` | `DeployManager` | `void SetProgressCallback(DeployProgressDelegate callback)` | `YamaEngine/Build/DeploySystem.cs` | 647 |
| `SetProgressCallback` | `PatchDownloader` | `void SetProgressCallback(DownloadProgressDelegate callback)` | `YamaEngine/Build/HotUpdateSystem.cs` | 191 |
| `SetStateCallback` | `HotUpdateManager` | `void SetStateCallback(HotUpdateStateDelegate callback)` | `YamaEngine/Build/HotUpdateSystem.cs` | 556 |
| `Settings` | `BuildValidationSnapshot` | `Dictionary<string, string> Settings` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 11 |
| `ShaderCacheDirectory` | `AdvancedBuildOptions` | `string? ShaderCacheDirectory` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 159 |
| `ShaderPermutationCompiler` | `ShaderPermutationCompiler` | `ShaderPermutationCompiler(string cacheDir, RHIBackend backend)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 514 |
| `ShaderSourceDirectory` | `AdvancedBuildOptions` | `string? ShaderSourceDirectory` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 131 |
| `ShaderStats` | `AdvancedBuildReport` | `ShaderCompileStats? ShaderStats` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 240 |
| `ShaderStats` | `AdvancedBuildResult` | `ShaderCompileStats? ShaderStats` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 188 |
| `ShaderVariantMacros` | `CookConfiguration` | `List<string> ShaderVariantMacros` | `YamaEngine/Build/CookingSystem.cs` | 145 |
| `Shipping` | `PackageConfig` | `bool Shipping` | `YamaEngine/Build/PackageSystem.cs` | 57 |
| `ShippingBuild` | `CookConfiguration` | `bool ShippingBuild` | `YamaEngine/Build/CookingSystem.cs` | 166 |
| `ShowTitleBar` | `WindowDescriptor` | `bool ShowTitleBar` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 250 |
| `Size` | `AssetCacheReal` | `long Size` | `YamaEngine/Build/AssetPackagingReal.cs` | 1229 |
| `Size` | `FileManifestEntry` | `long Size` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1418 |
| `SizeAnalysis` | `AdvancedBuildReport` | `List<BuildSizeCategory> SizeAnalysis` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 236 |
| `SizeBytes` | `BuildSizeCategory` | `long SizeBytes` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 272 |
| `SizeBytes` | `BundleManifestEntry` | `long SizeBytes` | `YamaEngine/Build/AssetBundleSystem.cs` | 122 |
| `SizeBytes` | `BundleVersionManager` | `long SizeBytes` | `YamaEngine/Build/AssetBundleSystem.cs` | 1024 |
| `SizeBytes` | `CookingSystem` | `long SizeBytes` | `YamaEngine/Build/CookingSystem.cs` | 1222 |
| `SizeBytes` | `HotUpdatePackageInfo` | `long SizeBytes` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 377 |
| `SizeBytes` | `PackageBuilder` | `long SizeBytes` | `YamaEngine/Build/PackageSystem.cs` | 883 |
| `SizeBytes` | `PatchFileEntry` | `long SizeBytes` | `YamaEngine/Build/HotUpdateSystem.cs` | 48 |
| `SizeBytes` | `SplitPackageInfo` | `long SizeBytes` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 362 |
| `Skipped` | `DeployFileResult` | `bool Skipped` | `YamaEngine/Build/DeploySystem.cs` | 127 |
| `SkippedCount` | `CookResult` | `int SkippedCount` | `YamaEngine/Build/CookingSystem.cs` | 273 |
| `SkippedCount` | `DeployResult` | `int SkippedCount` | `YamaEngine/Build/DeploySystem.cs` | 160 |
| `SlowestPhases` | `BuildBottleneckReport` | `List<(string Phase, double TotalMs)> SlowestPhases` | `YamaEngine/Build/BuildProfilerSystem.cs` | 138 |
| `SlowestTasks` | `BuildBottleneckReport` | `List<BuildTaskProfile> SlowestTasks` | `YamaEngine/Build/BuildProfilerSystem.cs` | 135 |
| `SourceFilePath` | `AssetDescriptor` | `string SourceFilePath` | `YamaEngine/Build/BuildPipelineReal.cs` | 289 |
| `SourceFileSize` | `AssetDescriptor` | `long SourceFileSize` | `YamaEngine/Build/BuildPipelineReal.cs` | 288 |
| `SourceHash` | `BuildCache` | `string SourceHash` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1202 |
| `SourcePath` | `BuildCacheEntry` | `string SourcePath` | `YamaEngine/Build/BuildCacheSystem.cs` | 32 |
| `SourcePath` | `CookWorkItem` | `string SourcePath` | `YamaEngine/Build/CookingSystem.cs` | 542 |
| `SourcePath` | `CookedAssetResult` | `string SourcePath` | `YamaEngine/Build/CookingSystem.cs` | 216 |
| `SourcePath` | `CookingSystem` | `string SourcePath` | `YamaEngine/Build/CookingSystem.cs` | 1220 |
| `SourceSizeBytes` | `CookedAssetResult` | `long SourceSizeBytes` | `YamaEngine/Build/CookingSystem.cs` | 228 |
| `SpeedMbps` | `DeployFileResult` | `double SpeedMbps` | `YamaEngine/Build/DeploySystem.cs` | 124 |
| `SplitPackageBuilder` | `SplitPackageBuilder` | `SplitPackageBuilder(TargetPlatform platform, BuildProfile profile)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 946 |
| `SplitPackages` | `AdvancedBuildReport` | `List<SplitPackageInfo> SplitPackages` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 250 |
| `SplitPackages` | `AdvancedBuildResult` | `List<SplitPackageInfo> SplitPackages` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 190 |
| `SplitType` | `SplitPackageInfo` | `string SplitType` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 358 |
| `Stage` | `BuildProgress` | `string Stage` | `YamaEngine/Build/BuildPipeline.cs` | 44 |
| `StartSceneIndex` | `BuildConfiguration` | `int StartSceneIndex` | `YamaEngine/Build/BuildConfiguration.cs` | 33 |
| `StartTimeUtc` | `BuildProfileData` | `DateTime StartTimeUtc` | `YamaEngine/Build/BuildProfilerSystem.cs` | 87 |
| `StartTimeUtc` | `BuildTaskProfile` | `DateTime StartTimeUtc` | `YamaEngine/Build/BuildProfilerSystem.cs` | 36 |
| `State` | `LoadedBundle` | `BundleLoadState State` | `YamaEngine/Build/AssetBundleSystem.cs` | 249 |
| `Stats` | `AotCompiler` | `AotCompileStats Stats` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 688 |
| `Stats` | `ShaderPermutationCompiler` | `ShaderCompileStats Stats` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 507 |
| `Status` | `BuildPipelineReal` | `BuildStatus Status` | `YamaEngine/Build/BuildPipelineReal.cs` | 1934 |
| `Status` | `BuildResult` | `BuildStatus Status` | `YamaEngine/Build/BuildPipelineReal.cs` | 319 |
| `Status` | `CookedAssetResult` | `CookAssetStatus Status` | `YamaEngine/Build/CookingSystem.cs` | 222 |
| `Status` | `DownloadFileState` | `DownloadStatus Status` | `YamaEngine/Build/HotUpdateSystem.cs` | 159 |
| `StepTimes` | `BuildResult` | `Dictionary<BuildStep, double> StepTimes` | `YamaEngine/Build/BuildPipelineReal.cs` | 322 |
| `Store` | `BuildCacheSystem` | `void Store(BuildCacheEntry entry)` | `YamaEngine/Build/BuildCacheSystem.cs` | 183 |
| `StripEngineCode` | `BuildConfig` | `bool StripEngineCode` | `YamaEngine/Build/BuildPipelineReal.cs` | 147 |
| `Success` | `AdvancedBuildReport` | `bool Success` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 232 |
| `Success` | `AdvancedBuildResult` | `bool Success` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 170 |
| `Success` | `BuildPipelineReal` | `bool Success` | `YamaEngine/Build/BuildPipelineReal.cs` | 2069 |
| `Success` | `BuildResultLegacy` | `bool Success` | `YamaEngine/Build/BuildPipeline.cs` | 56 |
| `Success` | `BuildTaskProfile` | `bool Success` | `YamaEngine/Build/BuildProfilerSystem.cs` | 60 |
| `Success` | `BuildTimeRecord` | `bool Success` | `YamaEngine/Build/BuildProfilerSystem.cs` | 168 |
| `Success` | `BuildValidationReport` | `bool Success` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 30 |
| `Success` | `BundleBuildResult` | `bool Success` | `YamaEngine/Build/AssetBundleSystem.cs` | 301 |
| `Success` | `CompiledScriptResult` | `bool Success` | `YamaEngine/Build/BuildPipelineReal.cs` | 311 |
| `Success` | `CookResult` | `bool Success` | `YamaEngine/Build/CookingSystem.cs` | 249 |
| `Success` | `DeployFileResult` | `bool Success` | `YamaEngine/Build/DeploySystem.cs` | 115 |
| `Success` | `DeployResult` | `bool Success` | `YamaEngine/Build/DeploySystem.cs` | 148 |
| `Success` | `PackageResult` | `bool Success` | `YamaEngine/Build/PackageSystem.cs` | 130 |
| `Success` | `PatchDownloadResult` | `bool Success` | `YamaEngine/Build/HotUpdateSystem.cs` | 172 |
| `Success` | `PatchInstallResult` | `bool Success` | `YamaEngine/Build/HotUpdateSystem.cs` | 349 |
| `SuccessCount` | `BuildProfileData` | `int SuccessCount` | `YamaEngine/Build/BuildProfilerSystem.cs` | 105 |
| `SuccessCount` | `CookResult` | `int SuccessCount` | `YamaEngine/Build/CookingSystem.cs` | 264 |
| `SuccessCount` | `CookingSystem` | `int SuccessCount` | `YamaEngine/Build/CookingSystem.cs` | 1209 |
| `SuccessCount` | `DeployResult` | `int SuccessCount` | `YamaEngine/Build/DeploySystem.cs` | 157 |
| `SupportedTarget` | `DeployMethod` | `abstract DeployTarget SupportedTarget` | `YamaEngine/Build/DeploySystem.cs` | 191 |
| `SupportedTarget` | `FTPDeploy` | `override DeployTarget SupportedTarget` | `YamaEngine/Build/DeploySystem.cs` | 409 |
| `SupportedTarget` | `HTTPDeploy` | `override DeployTarget SupportedTarget` | `YamaEngine/Build/DeploySystem.cs` | 502 |
| `SupportedTarget` | `LANDeploy` | `override DeployTarget SupportedTarget` | `YamaEngine/Build/DeploySystem.cs` | 327 |
| `SupportedTarget` | `LocalDeploy` | `override DeployTarget SupportedTarget` | `YamaEngine/Build/DeploySystem.cs` | 218 |
| `SupportsComputeShader` | `PlatformCapabilities` | `bool SupportsComputeShader` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 118 |
| `SupportsGeometryShader` | `PlatformCapabilities` | `bool SupportsGeometryShader` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 142 |
| `SupportsMeshShader` | `PlatformCapabilities` | `bool SupportsMeshShader` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 121 |
| `SupportsRayTracing` | `PlatformCapabilities` | `bool SupportsRayTracing` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 124 |
| `SupportsSamplerFeedback` | `PlatformCapabilities` | `bool SupportsSamplerFeedback` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 130 |
| `SupportsStereoRendering` | `PlatformCapabilities` | `bool SupportsStereoRendering` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 136 |
| `SupportsTessellation` | `PlatformCapabilities` | `bool SupportsTessellation` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 139 |
| `SupportsVR` | `PlatformCapabilities` | `bool SupportsVR` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 133 |
| `SupportsVariableRateShading` | `PlatformCapabilities` | `bool SupportsVariableRateShading` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 127 |
| `SymbolsObfuscated` | `AotCompileStats` | `int SymbolsObfuscated` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 339 |
| `Tags` | `BuildTaskProfile` | `Dictionary<string, string> Tags` | `YamaEngine/Build/BuildProfilerSystem.cs` | 66 |
| `Tags` | `BundleBuildEntry` | `List<string> Tags` | `YamaEngine/Build/AssetBundleSystem.cs` | 73 |
| `Target` | `BuildConfig` | `BuildTarget Target` | `YamaEngine/Build/BuildPipelineReal.cs` | 140 |
| `Target` | `BuildConfiguration` | `BuildTarget Target` | `YamaEngine/Build/BuildConfiguration.cs` | 30 |
| `Target` | `DeployResult` | `DeployTarget Target` | `YamaEngine/Build/DeploySystem.cs` | 142 |
| `TargetAddress` | `DeployConfig` | `string TargetAddress` | `YamaEngine/Build/DeploySystem.cs` | 54 |
| `TargetAddress` | `DeployResult` | `string TargetAddress` | `YamaEngine/Build/DeploySystem.cs` | 145 |
| `TargetPlatform` | `PackageConfig` | `CookPlatform TargetPlatform` | `YamaEngine/Build/PackageSystem.cs` | 51 |
| `TargetType` | `DeployConfig` | `DeployTarget TargetType` | `YamaEngine/Build/DeploySystem.cs` | 51 |
| `TaskName` | `BuildTaskProfile` | `string TaskName` | `YamaEngine/Build/BuildProfilerSystem.cs` | 24 |
| `TaskType` | `BuildTaskProfile` | `string TaskType` | `YamaEngine/Build/BuildProfilerSystem.cs` | 27 |
| `Tasks` | `BuildProfileData` | `List<BuildTaskProfile> Tasks` | `YamaEngine/Build/BuildProfilerSystem.cs` | 99 |
| `TempDownloadDirectory` | `HotUpdateConfig` | `string TempDownloadDirectory` | `YamaEngine/Build/HotUpdateSystem.cs` | 36 |
| `TempFilePath` | `DownloadFileState` | `string TempFilePath` | `YamaEngine/Build/HotUpdateSystem.cs` | 161 |
| `TempOutputPath` | `CookedAsset` | `string TempOutputPath` | `YamaEngine/Build/BuildPipelineReal.cs` | 301 |
| `TextureCount` | `AssetStatistics` | `int TextureCount` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 285 |
| `TextureFormatOverride` | `CookConfiguration` | `CookTextureFormat? TextureFormatOverride` | `YamaEngine/Build/CookingSystem.cs` | 139 |
| `TextureSettings` | `AdvancedBuildOptions` | `TextureCookSettings? TextureSettings` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 153 |
| `ThreadId` | `BuildTaskProfile` | `int ThreadId` | `YamaEngine/Build/BuildProfilerSystem.cs` | 33 |
| `TimeoutMs` | `DeployConfig` | `int TimeoutMs` | `YamaEngine/Build/DeploySystem.cs` | 87 |
| `Timestamp` | `BundleVersionManager` | `DateTime Timestamp` | `YamaEngine/Build/AssetBundleSystem.cs` | 1025 |
| `Timestamp` | `CookLogEntry` | `DateTime Timestamp` | `YamaEngine/Build/CookingSystem.cs` | 577 |
| `Timestamp` | `CookingSystem` | `DateTime Timestamp` | `YamaEngine/Build/CookingSystem.cs` | 1200 |
| `TimestampUtc` | `BuildTimeRecord` | `DateTime TimestampUtc` | `YamaEngine/Build/BuildProfilerSystem.cs` | 162 |
| `Title` | `WindowDescriptor` | `string Title` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 229 |
| `ToCookPlatform` | `PlatformMapping` | `static CookTargetPlatform ToCookPlatform(TargetPlatform platform)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 434 |
| `ToJson` | `AssetBundleManifest` | `string ToJson()` | `YamaEngine/Build/AssetBundleSystem.cs` | 164 |
| `ToJson` | `PatchManifest` | `string ToJson()` | `YamaEngine/Build/HotUpdateSystem.cs` | 66 |
| `ToVersion` | `PatchManifest` | `string ToVersion` | `YamaEngine/Build/HotUpdateSystem.cs` | 58 |
| `TopologicalSort` | `DependencyResolverReal` | `List<string> TopologicalSort()` | `YamaEngine/Build/BuildPipelineReal.cs` | 381 |
| `TotalAssetCount` | `BuildResult` | `int TotalAssetCount` | `YamaEngine/Build/BuildPipelineReal.cs` | 324 |
| `TotalAssets` | `AssetStatistics` | `int TotalAssets` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 283 |
| `TotalAssets` | `CookProgress` | `int TotalAssets` | `YamaEngine/Build/CookingSystem.cs` | 651 |
| `TotalAssets` | `CookResult` | `int TotalAssets` | `YamaEngine/Build/CookingSystem.cs` | 261 |
| `TotalAssets` | `CookingSystem` | `int TotalAssets` | `YamaEngine/Build/CookingSystem.cs` | 1208 |
| `TotalBuildSize` | `AdvancedBuildReport` | `long TotalBuildSize` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 234 |
| `TotalBuildSize` | `AdvancedBuildResult` | `long TotalBuildSize` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 202 |
| `TotalBytecodeSize` | `ShaderCompileStats` | `long TotalBytecodeSize` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 318 |
| `TotalBytes` | `DownloadFileState` | `long TotalBytes` | `YamaEngine/Build/HotUpdateSystem.cs` | 156 |
| `TotalCacheSizeBytes` | `BuildCacheStatistics` | `long TotalCacheSizeBytes` | `YamaEngine/Build/BuildCacheSystem.cs` | 71 |
| `TotalCompressedSize` | `AssetPackageReal` | `long TotalCompressedSize` | `YamaEngine/Build/AssetPackagingReal.cs` | 45 |
| `TotalCookedSize` | `AssetStatistics` | `long TotalCookedSize` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 297 |
| `TotalDownloadedBytes` | `PatchDownloadResult` | `long TotalDownloadedBytes` | `YamaEngine/Build/HotUpdateSystem.cs` | 176 |
| `TotalDurationMs` | `BuildProfileData` | `double TotalDurationMs` | `YamaEngine/Build/BuildProfilerSystem.cs` | 93 |
| `TotalDurationMs` | `BuildTimeRecord` | `double TotalDurationMs` | `YamaEngine/Build/BuildProfilerSystem.cs` | 166 |
| `TotalDurationMs` | `BundleBuildResult` | `double TotalDurationMs` | `YamaEngine/Build/AssetBundleSystem.cs` | 310 |
| `TotalDurationMs` | `CookResult` | `double TotalDurationMs` | `YamaEngine/Build/CookingSystem.cs` | 258 |
| `TotalDurationMs` | `DeployResult` | `double TotalDurationMs` | `YamaEngine/Build/DeploySystem.cs` | 151 |
| `TotalDurationMs` | `PackageResult` | `double TotalDurationMs` | `YamaEngine/Build/PackageSystem.cs` | 142 |
| `TotalDurationMs` | `PatchDownloadResult` | `double TotalDurationMs` | `YamaEngine/Build/HotUpdateSystem.cs` | 177 |
| `TotalEntries` | `BuildCacheStatistics` | `int TotalEntries` | `YamaEngine/Build/BuildCacheSystem.cs` | 68 |
| `TotalFiles` | `DeployResult` | `int TotalFiles` | `YamaEngine/Build/DeploySystem.cs` | 154 |
| `TotalFiles` | `PatchDownloadResult` | `int TotalFiles` | `YamaEngine/Build/HotUpdateSystem.cs` | 173 |
| `TotalLoadedMemoryBytes` | `AssetBundleLoader` | `long TotalLoadedMemoryBytes` | `YamaEngine/Build/AssetBundleSystem.cs` | 706 |
| `TotalOriginalSize` | `AssetStatistics` | `long TotalOriginalSize` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 295 |
| `TotalOutputSizeBytes` | `BundleBuildResult` | `long TotalOutputSizeBytes` | `YamaEngine/Build/AssetBundleSystem.cs` | 316 |
| `TotalOutputSizeBytes` | `CookResult` | `long TotalOutputSizeBytes` | `YamaEngine/Build/CookingSystem.cs` | 279 |
| `TotalOutputSizeBytes` | `CookingSystem` | `long TotalOutputSizeBytes` | `YamaEngine/Build/CookingSystem.cs` | 1213 |
| `TotalPatchSizeBytes` | `PatchManifest` | `long TotalPatchSizeBytes` | `YamaEngine/Build/HotUpdateSystem.cs` | 60 |
| `TotalPermutations` | `ShaderCompileStats` | `int TotalPermutations` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 308 |
| `TotalPhysicalMemoryBytes` | `PlatformInfo` | `long TotalPhysicalMemoryBytes` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 64 |
| `TotalSeconds` | `AdvancedBuildResult` | `double TotalSeconds` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 194 |
| `TotalShaders` | `ShaderCompileStats` | `int TotalShaders` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 306 |
| `TotalSizeBytes` | `AssetBundleManifest` | `long TotalSizeBytes` | `YamaEngine/Build/AssetBundleSystem.cs` | 155 |
| `TotalSizeBytes` | `BuildResultLegacy` | `long TotalSizeBytes` | `YamaEngine/Build/BuildPipeline.cs` | 63 |
| `TotalSizeBytes` | `PackageResult` | `long TotalSizeBytes` | `YamaEngine/Build/PackageSystem.cs` | 145 |
| `TotalSourceSizeBytes` | `CookResult` | `long TotalSourceSizeBytes` | `YamaEngine/Build/CookingSystem.cs` | 276 |
| `TotalSourceSizeBytes` | `CookingSystem` | `long TotalSourceSizeBytes` | `YamaEngine/Build/CookingSystem.cs` | 1212 |
| `TotalSteps` | `BuildProgress` | `int TotalSteps` | `YamaEngine/Build/BuildPipeline.cs` | 46 |
| `TotalTaskCount` | `BuildProfileData` | `int TotalTaskCount` | `YamaEngine/Build/BuildProfilerSystem.cs` | 102 |
| `TotalTimeMs` | `BuildResult` | `double TotalTimeMs` | `YamaEngine/Build/BuildPipelineReal.cs` | 321 |
| `TotalTransferredBytes` | `DeployResult` | `long TotalTransferredBytes` | `YamaEngine/Build/DeploySystem.cs` | 166 |
| `TotalUncompressedSize` | `AssetPackageReal` | `long TotalUncompressedSize` | `YamaEngine/Build/AssetPackagingReal.cs` | 44 |
| `TransferredBytes` | `DeployFileResult` | `long TransferredBytes` | `YamaEngine/Build/DeploySystem.cs` | 118 |
| `TrimRatio` | `AotCompileStats` | `float TrimRatio` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 349 |
| `TryGetCached` | `BuildCache` | `bool TryGetCached(string assetPath, string sourceHash, out string cachedOutputPath)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1103 |
| `TryLoadFromDisk` | `AssetCacheReal` | `byte[]? TryLoadFromDisk(ulong hash)` | `YamaEngine/Build/AssetPackagingReal.cs` | 1146 |
| `Type` | `AssetDescriptor` | `AssetType Type` | `YamaEngine/Build/BuildPipelineReal.cs` | 286 |
| `Type` | `CookCommand` | `CookCommandType Type` | `YamaEngine/Build/CookingSystem.cs` | 191 |
| `Type` | `CookedAsset` | `AssetType Type` | `YamaEngine/Build/BuildPipelineReal.cs` | 298 |
| `TypesDiscovered` | `AotCompileStats` | `int TypesDiscovered` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 329 |
| `TypesTrimmed` | `AotCompileStats` | `int TypesTrimmed` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 335 |
| `UncompressedSize` | `AssetEntry` | `long UncompressedSize` | `YamaEngine/Build/AssetPackagingReal.cs` | 28 |
| `UnloadAll` | `AssetBundleLoader` | `void UnloadAll()` | `YamaEngine/Build/AssetBundleSystem.cs` | 863 |
| `UnloadBundle` | `AssetBundleLoader` | `void UnloadBundle(string bundleName, bool unloadAllLoadedAssets = false)` | `YamaEngine/Build/AssetBundleSystem.cs` | 842 |
| `UnloadUnused` | `AssetBundleLoader` | `int UnloadUnused()` | `YamaEngine/Build/AssetBundleSystem.cs` | 880 |
| `UnmountPackage` | `AssetPackagerReal` | `bool UnmountPackage(string path)` | `YamaEngine/Build/AssetPackagingReal.cs` | 240 |
| `UpdateAvailable` | `UpdateCheckResult` | `bool UpdateAvailable` | `YamaEngine/Build/HotUpdateSystem.cs` | 526 |
| `UploadFileAsync` | `DeployMethod` | `abstract Task<DeployFileResult> UploadFileAsync(DeployConfig config, string localPath, string remotePath, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 197 |
| `UploadFileAsync` | `FTPDeploy` | `override async Task<DeployFileResult> UploadFileAsync(DeployConfig config, string localPath, string remotePath, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 417 |
| `UploadFileAsync` | `HTTPDeploy` | `override async Task<DeployFileResult> UploadFileAsync(DeployConfig config, string localPath, string remotePath, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 509 |
| `UploadFileAsync` | `LANDeploy` | `override Task<DeployFileResult> UploadFileAsync(DeployConfig config, string localPath, string remotePath, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 343 |
| `UploadFileAsync` | `LocalDeploy` | `override Task<DeployFileResult> UploadFileAsync(DeployConfig config, string localPath, string remotePath, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 227 |
| `UserHomeDirectory` | `PlatformInfo` | `string UserHomeDirectory` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 88 |
| `Username` | `DeployConfig` | `string? Username` | `YamaEngine/Build/DeploySystem.cs` | 60 |
| `VSync` | `BuildConfiguration` | `bool VSync` | `YamaEngine/Build/BuildConfiguration.cs` | 75 |
| `Validate` | `AdvancedBuildValidationPipeline` | `BuildValidationReport Validate(BuildValidationSnapshot snapshot)` | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 57 |
| `Validation` | `PackageResult` | `PackageValidationResult? Validation` | `YamaEngine/Build/PackageSystem.cs` | 154 |
| `Vendor` | `GpuInfo` | `string Vendor` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 106 |
| `VerificationPassed` | `DeployFileResult` | `bool VerificationPassed` | `YamaEngine/Build/DeploySystem.cs` | 133 |
| `VerifyFileAsync` | `DeployMethod` | `abstract Task<bool> VerifyFileAsync(DeployConfig config, string remotePath, string expectedHash, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 203 |
| `VerifyFileAsync` | `FTPDeploy` | `override Task<bool> VerifyFileAsync(DeployConfig config, string remotePath, string expectedHash, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 469 |
| `VerifyFileAsync` | `HTTPDeploy` | `override Task<bool> VerifyFileAsync(DeployConfig config, string remotePath, string expectedHash, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 567 |
| `VerifyFileAsync` | `LANDeploy` | `override Task<bool> VerifyFileAsync(DeployConfig config, string remotePath, string expectedHash, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 371 |
| `VerifyFileAsync` | `LocalDeploy` | `override Task<bool> VerifyFileAsync(DeployConfig config, string remotePath, string expectedHash, CancellationToken ct)` | `YamaEngine/Build/DeploySystem.cs` | 267 |
| `VerifyKey` | `HotUpdateConfig` | `string? VerifyKey` | `YamaEngine/Build/HotUpdateSystem.cs` | 30 |
| `Version` | `AdvancedBuildOptions` | `string Version` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 147 |
| `Version` | `AdvancedBuildReport` | `string Version` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 226 |
| `Version` | `AssetBundleManifest` | `int Version` | `YamaEngine/Build/AssetBundleSystem.cs` | 143 |
| `Version` | `AssetPackageReal` | `string Version` | `YamaEngine/Build/AssetPackagingReal.cs` | 38 |
| `Version` | `BuildConfiguration` | `string Version` | `YamaEngine/Build/BuildConfiguration.cs` | 57 |
| `Version` | `BundleVersionManager` | `string Version` | `YamaEngine/Build/AssetBundleSystem.cs` | 1022 |
| `Version` | `FileManifestData` | `string Version` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1427 |
| `Version` | `HotUpdateManifest` | `string Version` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 1397 |
| `Version` | `HotUpdatePackageInfo` | `string Version` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 371 |
| `Version` | `PackageBuilder` | `string Version` | `YamaEngine/Build/PackageSystem.cs` | 873 |
| `Version` | `PackageConfig` | `string Version` | `YamaEngine/Build/PackageSystem.cs` | 45 |
| `VersionCode` | `AdvancedBuildOptions` | `int VersionCode` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 149 |
| `VersionCode` | `PackageConfig` | `int VersionCode` | `YamaEngine/Build/PackageSystem.cs` | 48 |
| `Warnings` | `AdvancedBuildReport` | `List<string> Warnings` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 246 |
| `Warnings` | `AdvancedBuildResult` | `List<string> Warnings` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 198 |
| `Warnings` | `BuildResult` | `List<string> Warnings` | `YamaEngine/Build/BuildPipelineReal.cs` | 327 |
| `Warnings` | `BuildResultLegacy` | `List<string> Warnings` | `YamaEngine/Build/BuildPipeline.cs` | 60 |
| `Warnings` | `BundleBuildResult` | `List<string> Warnings` | `YamaEngine/Build/AssetBundleSystem.cs` | 319 |
| `Warnings` | `CompiledScriptResult` | `List<string> Warnings` | `YamaEngine/Build/BuildPipelineReal.cs` | 313 |
| `Warnings` | `CookResult` | `List<string> Warnings` | `YamaEngine/Build/CookingSystem.cs` | 285 |
| `Warnings` | `CookedAssetResult` | `List<string> Warnings` | `YamaEngine/Build/CookingSystem.cs` | 240 |
| `Warnings` | `DeployResult` | `List<string> Warnings` | `YamaEngine/Build/DeploySystem.cs` | 175 |
| `Warnings` | `PackageResult` | `List<string> Warnings` | `YamaEngine/Build/PackageSystem.cs` | 157 |
| `Width` | `DisplayInfo` | `int Width` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 190 |
| `Width` | `WindowDescriptor` | `int Width` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 232 |
| `WindowSize` | `BuildConfiguration` | `(int Width, int Height) WindowSize` | `YamaEngine/Build/BuildConfiguration.cs` | 69 |
| `WorkerId` | `CookLogEntry` | `int WorkerId` | `YamaEngine/Build/CookingSystem.cs` | 581 |
| `Write` | `AdvancedBuildReport` | `void Write(string path)` | `YamaEngine/Build/AdvancedBuildPipeline.cs` | 259 |
| `X` | `WindowDescriptor` | `int X` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 238 |
| `X64` | `Platform` | `dynamic X64` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 655 |
| `Y` | `WindowDescriptor` | `int Y` | `YamaEngine/Build/PlatformAbstractionLayer.cs` | 241 |
