# 签名倒排索引 · `YamaEngine.IO`

> 46 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 46 |
| 不同成员名 | 43 |
| 涉及类型 | 6 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `ArchivePath` | `MountPoint` | `string? ArchivePath` | `YamaEngine/IO/VirtualFileSystem.cs` | 46 |
| `AsString` | `FileLoadResult` | `string AsString()` | `YamaEngine/IO/VirtualFileSystem.cs` | 78 |
| `CacheSize` | `VirtualFileSystem` | `int CacheSize` | `YamaEngine/IO/VirtualFileSystem.cs` | 112 |
| `ClearCache` | `VirtualFileSystem` | `void ClearCache()` | `YamaEngine/IO/VirtualFileSystem.cs` | 464 |
| `Completion` | `LoadRequest` | `TaskCompletionSource<FileLoadResult> Completion` | `YamaEngine/IO/VirtualFileSystem.cs` | 477 |
| `Data` | `FileLoadResult` | `readonly byte[] Data` | `YamaEngine/IO/VirtualFileSystem.cs` | 68 |
| `Dispose` | `LoadRequest` | `void Dispose()` | `YamaEngine/IO/VirtualFileSystem.cs` | 481 |
| `Error` | `FileLoadResult` | `readonly string? Error` | `YamaEngine/IO/VirtualFileSystem.cs` | 71 |
| `FileEvent` | `FileEvent` | `FileEvent(FileEventType type, string virtualPath, string physicalPath)` | `YamaEngine/IO/VirtualFileSystem.cs` | 33 |
| `FileExists` | `VirtualFileSystem` | `bool FileExists(string virtualPath)` | `YamaEngine/IO/VirtualFileSystem.cs` | 351 |
| `FileLoadResult` | `FileLoadResult` | `FileLoadResult(byte[] data, string path, bool success, string? error = null)` | `YamaEngine/IO/VirtualFileSystem.cs` | 73 |
| `GetFiles` | `VirtualFileSystem` | `string[] GetFiles(string virtualPath, string pattern = "*", bool recursive = false)` | `YamaEngine/IO/VirtualFileSystem.cs` | 359 |
| `Instance` | `VirtualFileSystem` | `static VirtualFileSystem Instance` | `YamaEngine/IO/VirtualFileSystem.cs` | 103 |
| `IsReadOnly` | `MountPoint` | `bool IsReadOnly` | `YamaEngine/IO/VirtualFileSystem.cs` | 44 |
| `Length` | `FileLoadResult` | `int Length` | `YamaEngine/IO/VirtualFileSystem.cs` | 79 |
| `Mount` | `VirtualFileSystem` | `void Mount(string virtualRoot, string physicalPath, bool readOnly = false, int priority = 50, string? archivePath = null)` | `YamaEngine/IO/VirtualFileSystem.cs` | 139 |
| `MountPoint` | `MountPoint` | `MountPoint(string virtualRoot, string physicalRoot, bool readOnly = false, int priority = 0, string? archivePath = null)` | `YamaEngine/IO/VirtualFileSystem.cs` | 50 |
| `OnFileChanged` | `VirtualFileSystem` | `event Action<FileEvent>? OnFileChanged` | `YamaEngine/IO/VirtualFileSystem.cs` | 117 |
| `Path` | `LoadRequest` | `string Path` | `YamaEngine/IO/VirtualFileSystem.cs` | 475 |
| `PendingLoads` | `VirtualFileSystem` | `int PendingLoads` | `YamaEngine/IO/VirtualFileSystem.cs` | 126 |
| `PhysicalPath` | `FileEvent` | `string PhysicalPath` | `YamaEngine/IO/VirtualFileSystem.cs` | 31 |
| `PhysicalRoot` | `MountPoint` | `string PhysicalRoot` | `YamaEngine/IO/VirtualFileSystem.cs` | 43 |
| `Priority` | `LoadRequest` | `LoadPriority Priority` | `YamaEngine/IO/VirtualFileSystem.cs` | 476 |
| `Priority` | `MountPoint` | `int Priority` | `YamaEngine/IO/VirtualFileSystem.cs` | 45 |
| `ReadFile` | `VirtualFileSystem` | `FileLoadResult ReadFile(string virtualPath)` | `YamaEngine/IO/VirtualFileSystem.cs` | 215 |
| `ReadFileAsync` | `VirtualFileSystem` | `Task<FileLoadResult> ReadFileAsync(string virtualPath, LoadPriority priority = LoadPriority.Normal)` | `YamaEngine/IO/VirtualFileSystem.cs` | 281 |
| `ReadStream` | `FileExtensions` | `static MemoryStream? ReadStream(this VirtualFileSystem vfs, string path)` | `YamaEngine/IO/VirtualFileSystem.cs` | 515 |
| `ReadText` | `VirtualFileSystem` | `string ReadText(string virtualPath)` | `YamaEngine/IO/VirtualFileSystem.cs` | 273 |
| `ReadTextAsync` | `VirtualFileSystem` | `async Task<string> ReadTextAsync(string virtualPath)` | `YamaEngine/IO/VirtualFileSystem.cs` | 302 |
| `ResolvePhysicalPath` | `VirtualFileSystem` | `string? ResolvePhysicalPath(string virtualPath)` | `YamaEngine/IO/VirtualFileSystem.cs` | 184 |
| `SetCacheEnabled` | `VirtualFileSystem` | `void SetCacheEnabled(bool enabled)` | `YamaEngine/IO/VirtualFileSystem.cs` | 470 |
| `StartWatching` | `VirtualFileSystem` | `void StartWatching(string? physicalPath = null)` | `YamaEngine/IO/VirtualFileSystem.cs` | 392 |
| `StopWatching` | `VirtualFileSystem` | `void StopWatching()` | `YamaEngine/IO/VirtualFileSystem.cs` | 428 |
| `Success` | `FileLoadResult` | `readonly bool Success` | `YamaEngine/IO/VirtualFileSystem.cs` | 70 |
| `TotalFileEvents` | `VirtualFileSystem` | `int TotalFileEvents` | `YamaEngine/IO/VirtualFileSystem.cs` | 127 |
| `TotalMounts` | `VirtualFileSystem` | `int TotalMounts` | `YamaEngine/IO/VirtualFileSystem.cs` | 125 |
| `TryDequeueFileEvent` | `VirtualFileSystem` | `bool TryDequeueFileEvent(out FileEvent evt)` | `YamaEngine/IO/VirtualFileSystem.cs` | 461 |
| `Type` | `FileEvent` | `FileEventType Type` | `YamaEngine/IO/VirtualFileSystem.cs` | 29 |
| `Unmount` | `VirtualFileSystem` | `void Unmount(string virtualRoot)` | `YamaEngine/IO/VirtualFileSystem.cs` | 173 |
| `VirtualPath` | `FileEvent` | `string VirtualPath` | `YamaEngine/IO/VirtualFileSystem.cs` | 30 |
| `VirtualPath` | `FileLoadResult` | `readonly string VirtualPath` | `YamaEngine/IO/VirtualFileSystem.cs` | 69 |
| `VirtualRoot` | `MountPoint` | `string VirtualRoot` | `YamaEngine/IO/VirtualFileSystem.cs` | 42 |
| `WriteFile` | `VirtualFileSystem` | `bool WriteFile(string virtualPath, byte[] data)` | `YamaEngine/IO/VirtualFileSystem.cs` | 310 |
| `WriteText` | `VirtualFileSystem` | `bool WriteText(string virtualPath, string text)` | `YamaEngine/IO/VirtualFileSystem.cs` | 347 |
| `class` | `FileExtensions` | `static T? ReadJson<T>(this VirtualFileSystem vfs, string path) where T : class` | `YamaEngine/IO/VirtualFileSystem.cs` | 499 |
| `class` | `FileExtensions` | `static bool WriteJson<T>(this VirtualFileSystem vfs, string path, T obj) where T : class` | `YamaEngine/IO/VirtualFileSystem.cs` | 507 |
