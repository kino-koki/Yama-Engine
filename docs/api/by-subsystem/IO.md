# API 参考 · IO

> 源码目录 `IO` 下 1 个 C# 文件、8 个类型声明、46 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 1 |
| 类型声明 | 8 |
| 公开/受保护成员 | 46 |
| 带 XML/行注释的类型 | 1 |
| 源码行数（含注释与空行） | 521 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.IO` — 8 个类型

## 类型与成员

### 源文件 `YamaEngine/IO/VirtualFileSystem.cs`

该文件 521 行；下列 8 个类型声明。
文件级 using（9）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.IO`, `System.IO.Compression`, `System.Runtime.CompilerServices`, `System.Text`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.IO.FileEventType`

- 类别：`public enum`
- 声明位置：`YamaEngine/IO/VirtualFileSystem.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.IO`

#### `YamaEngine.IO.FileEvent`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/IO/VirtualFileSystem.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.IO`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FileEventType Type` | 29 |  |
| `string VirtualPath` | 30 |  |
| `string PhysicalPath` | 31 |  |
| `FileEvent(FileEventType type, string virtualPath, string physicalPath)` | 33 |  |

#### `YamaEngine.IO.MountPoint`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/IO/VirtualFileSystem.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.IO`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string VirtualRoot` | 42 |  |
| `string PhysicalRoot` | 43 |  |
| `bool IsReadOnly` | 44 |  |
| `int Priority` | 45 |  |
| `string? ArchivePath` | 46 |  |
| `MountPoint(string virtualRoot, string physicalRoot, bool readOnly = false, int priority = 0, string? archivePath = null)` | 50 |  |

#### `YamaEngine.IO.FileLoadResult`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/IO/VirtualFileSystem.cs:66`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.IO`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly byte[] Data` | 68 |  |
| `readonly string VirtualPath` | 69 |  |
| `readonly bool Success` | 70 |  |
| `readonly string? Error` | 71 |  |
| `FileLoadResult(byte[] data, string path, bool success, string? error = null)` | 73 |  |
| `string AsString()` | 78 |  |
| `int Length` | 79 |  |

#### `YamaEngine.IO.LoadPriority`

- 类别：`public enum`
- 声明位置：`YamaEngine/IO/VirtualFileSystem.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.IO`

#### `YamaEngine.IO.VirtualFileSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/IO/VirtualFileSystem.cs:100`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.IO`
- 源码注释摘要：summary> / yama引擎虚拟文件系统。支持： / - 多挂载点叠层（类似 Linux mount）

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static VirtualFileSystem Instance` | 103 |  |
| `int CacheSize` | 112 |  |
| `event Action<FileEvent>? OnFileChanged` | 117 |  |
| `int TotalMounts` | 125 |  |
| `int PendingLoads` | 126 |  |
| `int TotalFileEvents` | 127 |  |
| `void Mount(string virtualRoot, string physicalPath, bool readOnly = false, int priority = 50, string? archivePath = null)` | 139 | summary>挂载一个物理目录到虚拟路径。</summary> |
| `void Unmount(string virtualRoot)` | 173 | summary>卸载虚拟路径。</summary> |
| `string? ResolvePhysicalPath(string virtualPath)` | 184 | summary>将虚拟路径解析为物理路径。</summary> |
| `FileLoadResult ReadFile(string virtualPath)` | 215 | summary>同步读取文件到字节数组。</summary> |
| `string ReadText(string virtualPath)` | 273 | summary>同步读取文本文件。</summary> |
| `Task<FileLoadResult> ReadFileAsync(string virtualPath, LoadPriority priority = LoadPriority.Normal)` | 281 | summary>异步读取文件。返回 Task。</summary> |
| `async Task<string> ReadTextAsync(string virtualPath)` | 302 | summary>异步读取文本。</summary> |
| `bool WriteFile(string virtualPath, byte[] data)` | 310 | summary>写入文件到首个非只读挂载点。</summary> |
| `bool WriteText(string virtualPath, string text)` | 347 | summary>写入文本文件。</summary> |
| `bool FileExists(string virtualPath)` | 351 |  |
| `string[] GetFiles(string virtualPath, string pattern = "*", bool recursive = false)` | 359 |  |
| `void StartWatching(string? physicalPath = null)` | 392 | summary>启动文件监视器。</summary> |
| `void StopWatching()` | 428 |  |
| `bool TryDequeueFileEvent(out FileEvent evt)` | 461 | summary>消费文件事件队列。</summary> |
| `void ClearCache()` | 464 |  |
| `void SetCacheEnabled(bool enabled)` | 470 |  |

#### `YamaEngine.IO.LoadRequest`

- 类别：`internal struct`
- 声明位置：`YamaEngine/IO/VirtualFileSystem.cs:473`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.IO`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Path` | 475 |  |
| `LoadPriority Priority` | 476 |  |
| `TaskCompletionSource<FileLoadResult> Completion` | 477 |  |
| `void Dispose()` | 481 |  |

#### `YamaEngine.IO.FileExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/IO/VirtualFileSystem.cs:496`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.IO`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static T? ReadJson<T>(this VirtualFileSystem vfs, string path) where T : class` | 499 | summary>快速读取 JSON 并反序列化。</summary> |
| `static bool WriteJson<T>(this VirtualFileSystem vfs, string path, T obj) where T : class` | 507 | summary>快速写入 JSON。</summary> |
| `static MemoryStream? ReadStream(this VirtualFileSystem vfs, string path)` | 515 | summary>读取文件作为 Stream。</summary> |

