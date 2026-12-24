# API 参考 · Packages

> 源码目录 `Packages` 下 2 个 C# 文件、18 个类型声明、111 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 2 |
| 类型声明 | 18 |
| 公开/受保护成员 | 111 |
| 带 XML/行注释的类型 | 5 |
| 源码行数（含注释与空行） | 856 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Packages` — 18 个类型

## 类型与成员

### 源文件 `YamaEngine/Packages/AssetBundle.cs`

该文件 174 行；下列 4 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Packages.AssetType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Packages/AssetBundle.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Packages`
- 源码注释摘要：summary>资源类型（运行时加载类别）。</summary>

#### `YamaEngine.Packages.AssetRef`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Packages/AssetBundle.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Packages`
- 源码注释摘要：summary> / 资源引用：一个已加载（或可加载）的独立资源。 / 纯数据层：Handle 为不透明句柄（如 RHI 纹理指针 / 资源对象），

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 30 |  |
| `string Path` | 31 |  |
| `AssetType Type` | 32 |  |
| `object? Handle` | 35 | summary>不透明加载句柄（可为空，表示尚未加载）。</summary> |
| `string? SourceBundle` | 38 | summary>所属包/集名。</summary> |
| `bool IsLoaded` | 41 | summary>是否已加载。</summary> |

#### `YamaEngine.Packages.AssetBundle`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Packages/AssetBundle.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Packages`
- 源码注释摘要：summary> / 资源包：一组编目的资源，支持按名/按类型加载与查找。 / 纯逻辑层；加载由传入的 loader 委托完成，避免直接 IO 耦合。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 51 | summary>包名。</summary> |
| `string Version` | 54 | summary>包版本。</summary> |
| `int Count` | 59 |  |
| `IReadOnlyCollection<string> AssetNames` | 60 |  |
| `void Register(AssetRef asset)` | 63 | summary>注册一个资源（按 Name 唯一）。</summary> |
| `bool Contains(string name)` | 74 |  |
| `AssetRef? Get(string name)` | 76 |  |
| `T? Load<T>(string name) where T : class` | 80 | summary>加载资源为指定类型。</summary> |
| `T? LoadOrCreate<T>(string name, Func<AssetRef, T>? loader = null) where T : class` | 90 | summary> |
| `IEnumerable<AssetRef> LoadAll(AssetType type)` | 108 |  |
| `void Clear()` | 119 |  |

#### `YamaEngine.Packages.AssetPackage`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Packages/AssetBundle.cs:130`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Packages`
- 源码注释摘要：summary> / 资源包集合：聚合多个 AssetBundle，跨包解析与依赖。 / 纯逻辑层。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 132 |  |
| `PackageVersion? Version` | 133 |  |
| `string Description` | 134 |  |
| `IReadOnlyCollection<string> BundleNames` | 138 |  |
| `int BundleCount` | 139 |  |
| `void AddBundle(AssetBundle bundle)` | 141 |  |
| `AssetBundle? GetBundle(string name)` | 143 |  |
| `AssetRef? Resolve(string name, string? bundleName = null)` | 149 | summary> |
| `IEnumerable<AssetRef> ResolveAll(AssetType type)` | 162 |  |
| `void Clear()` | 172 | summary>清空所有包（释放句柄由调用方负责）。</summary> |

### 源文件 `YamaEngine/Packages/PackageManager.cs`

该文件 682 行；下列 14 个类型声明。
文件级 using（11）：`System`, `System.Collections.Generic`, `System.IO`, `System.IO.Compression`, `System.Linq`, `System.Net.Http`, `System.Security.Cryptography`, `System.Text`, `System.Text.Json`, `System.Text.Json.Serialization`, `System.Threading.Tasks`

#### `YamaEngine.Packages.PackageContentType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Packages/PackageManager.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Packages`

#### `YamaEngine.Packages.PackageSourceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Packages/PackageManager.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Packages`

#### `YamaEngine.Packages.PackageVersion`

- 类别：`public class`
- 声明位置：`YamaEngine/Packages/PackageManager.cs:41`
- 继承/泛型尾缀：`: IComparable<PackageVersion?>`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Packages`
- 源码注释摘要：summary> / SemVer 解析与范围匹配。支持 ^, ~, >=, <=, >, <, = 运算符。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Major` | 43 |  |
| `int Minor` | 44 |  |
| `int Patch` | 45 |  |
| `string? Prerelease` | 46 |  |
| `string? Build` | 47 |  |
| `PackageVersion(int major, int minor, int patch, string? prerelease = null, string? build = null)` | 49 |  |
| `static PackageVersion Parse(string version)` | 55 |  |
| `bool Satisfies(string range)` | 76 |  |
| `int CompareTo(PackageVersion? other)` | 115 |  |
| `override bool Equals(object? obj)` | 129 |  |
| `override int GetHashCode()` | 130 |  |
| `static bool operator ==(PackageVersion? a, PackageVersion? b)` | 131 |  |
| `static bool operator !=(PackageVersion? a, PackageVersion? b)` | 132 |  |
| `static bool operator <(PackageVersion a, PackageVersion b)` | 133 |  |
| `static bool operator >(PackageVersion a, PackageVersion b)` | 134 |  |
| `static bool operator <=(PackageVersion a, PackageVersion b)` | 135 |  |
| `static bool operator >=(PackageVersion a, PackageVersion b)` | 136 |  |
| `override string ToString()` | 137 |  |

#### `YamaEngine.Packages.PackageContent`

- 类别：`public class`
- 声明位置：`YamaEngine/Packages/PackageManager.cs:149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Packages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PackageContentType Type` | 151 |  |
| `string? Path` | 152 |  |
| `string? Checksum` | 153 |  |
| `ulong Size` | 154 |  |

#### `YamaEngine.Packages.DependencyInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Packages/PackageManager.cs:157`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Packages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Name` | 159 |  |
| `string? VersionRange` | 160 |  |
| `bool Optional` | 161 |  |
| `string? Source` | 162 |  |

#### `YamaEngine.Packages.PackageManifest`

- 类别：`public class`
- 声明位置：`YamaEngine/Packages/PackageManager.cs:167`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Packages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Name` | 169 |  |
| `string? Version` | 170 |  |
| `string? Description` | 171 |  |
| `string? Author` | 172 |  |
| `string? License` | 173 |  |
| `List<string> Tags` | 174 |  |
| `List<DependencyInfo> Dependencies` | 175 |  |
| `List<PackageContent> Contents` | 176 |  |
| `Dictionary<string, string> Metadata` | 177 |  |
| `PackageVersion ParsedVersion` | 180 |  |
| `static PackageManifest? FromJson(string json)` | 182 |  |
| `string ToJson()` | 183 |  |

#### `YamaEngine.Packages.PackageSource`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Packages/PackageManager.cs:188`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Packages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Name` | 190 |  |
| `PackageSourceType SourceType` | 191 |  |
| `abstract Task<Stream?> DownloadAsync(string packageName, string version)` | 192 |  |
| `abstract Task<PackageManifest?> GetManifestAsync(string packageName, string version)` | 193 |  |
| `abstract Task<List<string>> ListVersionsAsync(string packageName)` | 194 |  |
| `abstract Task<List<string>> SearchAsync(string query)` | 195 |  |

#### `YamaEngine.Packages.LocalSource`

- 类别：`public class`
- 声明位置：`YamaEngine/Packages/PackageManager.cs:198`
- 继承/泛型尾缀：`: PackageSource`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Packages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string RootDirectory` | 200 |  |
| `LocalSource(string rootDirectory)` | 202 |  |
| `override Task<Stream?> DownloadAsync(string packageName, string version)` | 208 |  |
| `override Task<PackageManifest?> GetManifestAsync(string packageName, string version)` | 216 |  |
| `override Task<List<string>> ListVersionsAsync(string packageName)` | 226 |  |
| `override Task<List<string>> SearchAsync(string query)` | 235 |  |

#### `YamaEngine.Packages.RemoteSource`

- 类别：`public class`
- 声明位置：`YamaEngine/Packages/PackageManager.cs:252`
- 继承/泛型尾缀：`: PackageSource`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Packages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string BaseUrl` | 254 |  |
| `RemoteSource(string baseUrl)` | 257 |  |
| `override async Task<Stream?> DownloadAsync(string packageName, string version)` | 264 |  |
| `override async Task<PackageManifest?> GetManifestAsync(string packageName, string version)` | 272 |  |
| `override async Task<List<string>> ListVersionsAsync(string packageName)` | 279 |  |
| `override async Task<List<string>> SearchAsync(string query)` | 286 |  |

#### `YamaEngine.Packages.GitSource`

- 类别：`public class`
- 声明位置：`YamaEngine/Packages/PackageManager.cs:294`
- 继承/泛型尾缀：`: PackageSource`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Packages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string RepositoryUrl` | 296 |  |
| `string Branch` | 297 |  |
| `GitSource(string repositoryUrl)` | 299 |  |
| `override Task<Stream?> DownloadAsync(string packageName, string version)` | 305 |  |
| `override Task<PackageManifest?> GetManifestAsync(string packageName, string version)` | 311 |  |
| `override Task<List<string>> ListVersionsAsync(string packageName)` | 316 |  |
| `override Task<List<string>> SearchAsync(string query)` | 322 |  |

#### `YamaEngine.Packages.PackageLockEntry`

- 类别：`public class`
- 声明位置：`YamaEngine/Packages/PackageManager.cs:330`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Packages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Name` | 332 |  |
| `string? Version` | 333 |  |
| `string? Resolved` | 334 |  |
| `string? Integrity` | 335 |  |
| `List<string> Dependencies` | 336 |  |

#### `YamaEngine.Packages.PackageLock`

- 类别：`public class`
- 声明位置：`YamaEngine/Packages/PackageManager.cs:339`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Packages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LockfileVersion` | 341 |  |
| `Dictionary<string, PackageLockEntry> Packages` | 342 |  |
| `static PackageLock Load(string path)` | 344 |  |
| `void Save(string path)` | 352 |  |
| `void AddOrUpdate(PackageLockEntry entry)` | 358 |  |

#### `YamaEngine.Packages.PackageManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Packages/PackageManager.cs:366`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Packages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PackageManager(string packagesDirectory, string? lockFilePath = null)` | 374 |  |
| `void AddSource(PackageSource source)` | 383 |  |
| `IReadOnlyList<PackageSource> Sources` | 384 |  |
| `async Task<bool> InstallAsync(string packageName, string versionRange)` | 386 |  |
| `bool Uninstall(string packageName)` | 452 |  |
| `async Task<bool> UpdateAsync(string packageName)` | 485 |  |
| `IReadOnlyDictionary<string, InstalledPackage> ListInstalled()` | 504 |  |
| `async Task<List<string>> SearchAsync(string query)` | 506 |  |
| `List<PackageManifest> ResolveDependencies(PackageManifest root)` | 521 |  |

#### `YamaEngine.Packages.InstalledPackage`

- 类别：`public class`
- 声明位置：`YamaEngine/Packages/PackageManager.cs:677`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Packages`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PackageManifest Manifest` | 679 |  |
| `string InstallPath` | 680 |  |

