# 签名倒排索引 · `YamaEngine.Packages`

> 111 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 111 |
| 不同成员名 | 81 |
| 涉及类型 | 15 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AddBundle` | `AssetPackage` | `void AddBundle(AssetBundle bundle)` | `YamaEngine/Packages/AssetBundle.cs` | 141 |
| `AddOrUpdate` | `PackageLock` | `void AddOrUpdate(PackageLockEntry entry)` | `YamaEngine/Packages/PackageManager.cs` | 358 |
| `AddSource` | `PackageManager` | `void AddSource(PackageSource source)` | `YamaEngine/Packages/PackageManager.cs` | 383 |
| `AssetNames` | `AssetBundle` | `IReadOnlyCollection<string> AssetNames` | `YamaEngine/Packages/AssetBundle.cs` | 60 |
| `Author` | `PackageManifest` | `string? Author` | `YamaEngine/Packages/PackageManager.cs` | 172 |
| `BaseUrl` | `RemoteSource` | `string BaseUrl` | `YamaEngine/Packages/PackageManager.cs` | 254 |
| `Branch` | `GitSource` | `string Branch` | `YamaEngine/Packages/PackageManager.cs` | 297 |
| `Build` | `PackageVersion` | `string? Build` | `YamaEngine/Packages/PackageManager.cs` | 47 |
| `BundleCount` | `AssetPackage` | `int BundleCount` | `YamaEngine/Packages/AssetBundle.cs` | 139 |
| `BundleNames` | `AssetPackage` | `IReadOnlyCollection<string> BundleNames` | `YamaEngine/Packages/AssetBundle.cs` | 138 |
| `Checksum` | `PackageContent` | `string? Checksum` | `YamaEngine/Packages/PackageManager.cs` | 153 |
| `Clear` | `AssetBundle` | `void Clear()` | `YamaEngine/Packages/AssetBundle.cs` | 119 |
| `Clear` | `AssetPackage` | `void Clear()` | `YamaEngine/Packages/AssetBundle.cs` | 172 |
| `CompareTo` | `PackageVersion` | `int CompareTo(PackageVersion? other)` | `YamaEngine/Packages/PackageManager.cs` | 115 |
| `Contains` | `AssetBundle` | `bool Contains(string name)` | `YamaEngine/Packages/AssetBundle.cs` | 74 |
| `Contents` | `PackageManifest` | `List<PackageContent> Contents` | `YamaEngine/Packages/PackageManager.cs` | 176 |
| `Count` | `AssetBundle` | `int Count` | `YamaEngine/Packages/AssetBundle.cs` | 59 |
| `Dependencies` | `PackageLockEntry` | `List<string> Dependencies` | `YamaEngine/Packages/PackageManager.cs` | 336 |
| `Dependencies` | `PackageManifest` | `List<DependencyInfo> Dependencies` | `YamaEngine/Packages/PackageManager.cs` | 175 |
| `Description` | `AssetPackage` | `string Description` | `YamaEngine/Packages/AssetBundle.cs` | 134 |
| `Description` | `PackageManifest` | `string? Description` | `YamaEngine/Packages/PackageManager.cs` | 171 |
| `DownloadAsync` | `GitSource` | `override Task<Stream?> DownloadAsync(string packageName, string version)` | `YamaEngine/Packages/PackageManager.cs` | 305 |
| `DownloadAsync` | `LocalSource` | `override Task<Stream?> DownloadAsync(string packageName, string version)` | `YamaEngine/Packages/PackageManager.cs` | 208 |
| `DownloadAsync` | `PackageSource` | `abstract Task<Stream?> DownloadAsync(string packageName, string version)` | `YamaEngine/Packages/PackageManager.cs` | 192 |
| `DownloadAsync` | `RemoteSource` | `override async Task<Stream?> DownloadAsync(string packageName, string version)` | `YamaEngine/Packages/PackageManager.cs` | 264 |
| `Equals` | `PackageVersion` | `override bool Equals(object? obj)` | `YamaEngine/Packages/PackageManager.cs` | 129 |
| `FromJson` | `PackageManifest` | `static PackageManifest? FromJson(string json)` | `YamaEngine/Packages/PackageManager.cs` | 182 |
| `Get` | `AssetBundle` | `AssetRef? Get(string name)` | `YamaEngine/Packages/AssetBundle.cs` | 76 |
| `GetBundle` | `AssetPackage` | `AssetBundle? GetBundle(string name)` | `YamaEngine/Packages/AssetBundle.cs` | 143 |
| `GetHashCode` | `PackageVersion` | `override int GetHashCode()` | `YamaEngine/Packages/PackageManager.cs` | 130 |
| `GetManifestAsync` | `GitSource` | `override Task<PackageManifest?> GetManifestAsync(string packageName, string version)` | `YamaEngine/Packages/PackageManager.cs` | 311 |
| `GetManifestAsync` | `LocalSource` | `override Task<PackageManifest?> GetManifestAsync(string packageName, string version)` | `YamaEngine/Packages/PackageManager.cs` | 216 |
| `GetManifestAsync` | `PackageSource` | `abstract Task<PackageManifest?> GetManifestAsync(string packageName, string version)` | `YamaEngine/Packages/PackageManager.cs` | 193 |
| `GetManifestAsync` | `RemoteSource` | `override async Task<PackageManifest?> GetManifestAsync(string packageName, string version)` | `YamaEngine/Packages/PackageManager.cs` | 272 |
| `GitSource` | `GitSource` | `GitSource(string repositoryUrl)` | `YamaEngine/Packages/PackageManager.cs` | 299 |
| `Handle` | `AssetRef` | `object? Handle` | `YamaEngine/Packages/AssetBundle.cs` | 35 |
| `Id` | `AssetPackage` | `string Id` | `YamaEngine/Packages/AssetBundle.cs` | 132 |
| `InstallAsync` | `PackageManager` | `async Task<bool> InstallAsync(string packageName, string versionRange)` | `YamaEngine/Packages/PackageManager.cs` | 386 |
| `InstallPath` | `InstalledPackage` | `string InstallPath` | `YamaEngine/Packages/PackageManager.cs` | 680 |
| `Integrity` | `PackageLockEntry` | `string? Integrity` | `YamaEngine/Packages/PackageManager.cs` | 335 |
| `IsLoaded` | `AssetRef` | `bool IsLoaded` | `YamaEngine/Packages/AssetBundle.cs` | 41 |
| `License` | `PackageManifest` | `string? License` | `YamaEngine/Packages/PackageManager.cs` | 173 |
| `ListInstalled` | `PackageManager` | `IReadOnlyDictionary<string, InstalledPackage> ListInstalled()` | `YamaEngine/Packages/PackageManager.cs` | 504 |
| `ListVersionsAsync` | `GitSource` | `override Task<List<string>> ListVersionsAsync(string packageName)` | `YamaEngine/Packages/PackageManager.cs` | 316 |
| `ListVersionsAsync` | `LocalSource` | `override Task<List<string>> ListVersionsAsync(string packageName)` | `YamaEngine/Packages/PackageManager.cs` | 226 |
| `ListVersionsAsync` | `PackageSource` | `abstract Task<List<string>> ListVersionsAsync(string packageName)` | `YamaEngine/Packages/PackageManager.cs` | 194 |
| `ListVersionsAsync` | `RemoteSource` | `override async Task<List<string>> ListVersionsAsync(string packageName)` | `YamaEngine/Packages/PackageManager.cs` | 279 |
| `Load` | `PackageLock` | `static PackageLock Load(string path)` | `YamaEngine/Packages/PackageManager.cs` | 344 |
| `LoadAll` | `AssetBundle` | `IEnumerable<AssetRef> LoadAll(AssetType type)` | `YamaEngine/Packages/AssetBundle.cs` | 108 |
| `LocalSource` | `LocalSource` | `LocalSource(string rootDirectory)` | `YamaEngine/Packages/PackageManager.cs` | 202 |
| `LockfileVersion` | `PackageLock` | `int LockfileVersion` | `YamaEngine/Packages/PackageManager.cs` | 341 |
| `Major` | `PackageVersion` | `int Major` | `YamaEngine/Packages/PackageManager.cs` | 43 |
| `Manifest` | `InstalledPackage` | `PackageManifest Manifest` | `YamaEngine/Packages/PackageManager.cs` | 679 |
| `Metadata` | `PackageManifest` | `Dictionary<string, string> Metadata` | `YamaEngine/Packages/PackageManager.cs` | 177 |
| `Minor` | `PackageVersion` | `int Minor` | `YamaEngine/Packages/PackageManager.cs` | 44 |
| `Name` | `AssetBundle` | `string Name` | `YamaEngine/Packages/AssetBundle.cs` | 51 |
| `Name` | `AssetRef` | `string Name` | `YamaEngine/Packages/AssetBundle.cs` | 30 |
| `Name` | `DependencyInfo` | `string? Name` | `YamaEngine/Packages/PackageManager.cs` | 159 |
| `Name` | `PackageLockEntry` | `string? Name` | `YamaEngine/Packages/PackageManager.cs` | 332 |
| `Name` | `PackageManifest` | `string? Name` | `YamaEngine/Packages/PackageManager.cs` | 169 |
| `Name` | `PackageSource` | `string? Name` | `YamaEngine/Packages/PackageManager.cs` | 190 |
| `Optional` | `DependencyInfo` | `bool Optional` | `YamaEngine/Packages/PackageManager.cs` | 161 |
| `PackageManager` | `PackageManager` | `PackageManager(string packagesDirectory, string? lockFilePath = null)` | `YamaEngine/Packages/PackageManager.cs` | 374 |
| `PackageVersion` | `PackageVersion` | `PackageVersion(int major, int minor, int patch, string? prerelease = null, string? build = null)` | `YamaEngine/Packages/PackageManager.cs` | 49 |
| `Packages` | `PackageLock` | `Dictionary<string, PackageLockEntry> Packages` | `YamaEngine/Packages/PackageManager.cs` | 342 |
| `Parse` | `PackageVersion` | `static PackageVersion Parse(string version)` | `YamaEngine/Packages/PackageManager.cs` | 55 |
| `ParsedVersion` | `PackageManifest` | `PackageVersion ParsedVersion` | `YamaEngine/Packages/PackageManager.cs` | 180 |
| `Patch` | `PackageVersion` | `int Patch` | `YamaEngine/Packages/PackageManager.cs` | 45 |
| `Path` | `AssetRef` | `string Path` | `YamaEngine/Packages/AssetBundle.cs` | 31 |
| `Path` | `PackageContent` | `string? Path` | `YamaEngine/Packages/PackageManager.cs` | 152 |
| `Prerelease` | `PackageVersion` | `string? Prerelease` | `YamaEngine/Packages/PackageManager.cs` | 46 |
| `Register` | `AssetBundle` | `void Register(AssetRef asset)` | `YamaEngine/Packages/AssetBundle.cs` | 63 |
| `RemoteSource` | `RemoteSource` | `RemoteSource(string baseUrl)` | `YamaEngine/Packages/PackageManager.cs` | 257 |
| `RepositoryUrl` | `GitSource` | `string RepositoryUrl` | `YamaEngine/Packages/PackageManager.cs` | 296 |
| `Resolve` | `AssetPackage` | `AssetRef? Resolve(string name, string? bundleName = null)` | `YamaEngine/Packages/AssetBundle.cs` | 149 |
| `ResolveAll` | `AssetPackage` | `IEnumerable<AssetRef> ResolveAll(AssetType type)` | `YamaEngine/Packages/AssetBundle.cs` | 162 |
| `ResolveDependencies` | `PackageManager` | `List<PackageManifest> ResolveDependencies(PackageManifest root)` | `YamaEngine/Packages/PackageManager.cs` | 521 |
| `Resolved` | `PackageLockEntry` | `string? Resolved` | `YamaEngine/Packages/PackageManager.cs` | 334 |
| `RootDirectory` | `LocalSource` | `string RootDirectory` | `YamaEngine/Packages/PackageManager.cs` | 200 |
| `Satisfies` | `PackageVersion` | `bool Satisfies(string range)` | `YamaEngine/Packages/PackageManager.cs` | 76 |
| `Save` | `PackageLock` | `void Save(string path)` | `YamaEngine/Packages/PackageManager.cs` | 352 |
| `SearchAsync` | `GitSource` | `override Task<List<string>> SearchAsync(string query)` | `YamaEngine/Packages/PackageManager.cs` | 322 |
| `SearchAsync` | `LocalSource` | `override Task<List<string>> SearchAsync(string query)` | `YamaEngine/Packages/PackageManager.cs` | 235 |
| `SearchAsync` | `PackageManager` | `async Task<List<string>> SearchAsync(string query)` | `YamaEngine/Packages/PackageManager.cs` | 506 |
| `SearchAsync` | `PackageSource` | `abstract Task<List<string>> SearchAsync(string query)` | `YamaEngine/Packages/PackageManager.cs` | 195 |
| `SearchAsync` | `RemoteSource` | `override async Task<List<string>> SearchAsync(string query)` | `YamaEngine/Packages/PackageManager.cs` | 286 |
| `Size` | `PackageContent` | `ulong Size` | `YamaEngine/Packages/PackageManager.cs` | 154 |
| `Source` | `DependencyInfo` | `string? Source` | `YamaEngine/Packages/PackageManager.cs` | 162 |
| `SourceBundle` | `AssetRef` | `string? SourceBundle` | `YamaEngine/Packages/AssetBundle.cs` | 38 |
| `SourceType` | `PackageSource` | `PackageSourceType SourceType` | `YamaEngine/Packages/PackageManager.cs` | 191 |
| `Sources` | `PackageManager` | `IReadOnlyList<PackageSource> Sources` | `YamaEngine/Packages/PackageManager.cs` | 384 |
| `Tags` | `PackageManifest` | `List<string> Tags` | `YamaEngine/Packages/PackageManager.cs` | 174 |
| `ToJson` | `PackageManifest` | `string ToJson()` | `YamaEngine/Packages/PackageManager.cs` | 183 |
| `ToString` | `PackageVersion` | `override string ToString()` | `YamaEngine/Packages/PackageManager.cs` | 137 |
| `Type` | `AssetRef` | `AssetType Type` | `YamaEngine/Packages/AssetBundle.cs` | 32 |
| `Type` | `PackageContent` | `PackageContentType Type` | `YamaEngine/Packages/PackageManager.cs` | 151 |
| `Uninstall` | `PackageManager` | `bool Uninstall(string packageName)` | `YamaEngine/Packages/PackageManager.cs` | 452 |
| `UpdateAsync` | `PackageManager` | `async Task<bool> UpdateAsync(string packageName)` | `YamaEngine/Packages/PackageManager.cs` | 485 |
| `Version` | `AssetBundle` | `string Version` | `YamaEngine/Packages/AssetBundle.cs` | 54 |
| `Version` | `AssetPackage` | `PackageVersion? Version` | `YamaEngine/Packages/AssetBundle.cs` | 133 |
| `Version` | `PackageLockEntry` | `string? Version` | `YamaEngine/Packages/PackageManager.cs` | 333 |
| `Version` | `PackageManifest` | `string? Version` | `YamaEngine/Packages/PackageManager.cs` | 170 |
| `VersionRange` | `DependencyInfo` | `string? VersionRange` | `YamaEngine/Packages/PackageManager.cs` | 160 |
| `b` | `PackageVersion` | `static bool operator <(PackageVersion a, PackageVersion b)` | `YamaEngine/Packages/PackageManager.cs` | 133 |
| `b` | `PackageVersion` | `static bool operator >(PackageVersion a, PackageVersion b)` | `YamaEngine/Packages/PackageManager.cs` | 134 |
| `class` | `AssetBundle` | `T? Load<T>(string name) where T : class` | `YamaEngine/Packages/AssetBundle.cs` | 80 |
| `loader` | `AssetBundle` | `T? LoadOrCreate<T>(string name, Func<AssetRef, T>? loader = null) where T : class` | `YamaEngine/Packages/AssetBundle.cs` | 90 |
| `operator` | `PackageVersion` | `static bool operator ==(PackageVersion? a, PackageVersion? b)` | `YamaEngine/Packages/PackageManager.cs` | 131 |
| `operator` | `PackageVersion` | `static bool operator !=(PackageVersion? a, PackageVersion? b)` | `YamaEngine/Packages/PackageManager.cs` | 132 |
| `operator` | `PackageVersion` | `static bool operator <=(PackageVersion a, PackageVersion b)` | `YamaEngine/Packages/PackageManager.cs` | 135 |
| `operator` | `PackageVersion` | `static bool operator >=(PackageVersion a, PackageVersion b)` | `YamaEngine/Packages/PackageManager.cs` | 136 |
