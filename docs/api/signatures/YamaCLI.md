# 签名倒排索引 · `YamaCLI`

> 16 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 16 |
| 不同成员名 | 12 |
| 涉及类型 | 6 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `CheckPlatform` | `Cli` | `static bool CheckPlatform(string? value, out string platform)` | `YamaCLI/CliSupport.cs` | 42 |
| `CollectFiles` | `Cli` | `static List<(string Full, string Rel)> CollectFiles(string root, bool skipMeta = false)` | `YamaCLI/CliSupport.cs` | 98 |
| `Main` | `Program` | `static int Main(string[] args)` | `YamaCLI/Program.cs` | 17 |
| `MapCookPlatform` | `Cli` | `static CookTargetPlatform MapCookPlatform(string p)` | `YamaCLI/CliSupport.cs` | 67 |
| `MarkRuntimeNotReady` | `Cli` | `static void MarkRuntimeNotReady(JsonObject manifest, string reason)` | `YamaCLI/CliSupport.cs` | 153 |
| `Platforms` | `Cli` | `static readonly string[] Platforms =` | `YamaCLI/CliSupport.cs` | 16 |
| `PrepareOutput` | `Cli` | `static bool PrepareOutput(string destination)` | `YamaCLI/CliSupport.cs` | 80 |
| `RequireProjectDir` | `Cli` | `static bool RequireProjectDir(string path)` | `YamaCLI/CliSupport.cs` | 60 |
| `Run` | `CookCommand` | `static int Run(string[] args)` | `YamaCLI/CookCommand.cs` | 24 |
| `Run` | `ExportCommand` | `static int Run(string[] args)` | `YamaCLI/ExportCommand.cs` | 18 |
| `Run` | `MatrixCommand` | `static int Run(string[] args)` | `YamaCLI/MatrixCommand.cs` | 25 |
| `Run` | `SceneCommand` | `static int Run(string[] args)` | `YamaCLI/SceneCommand.cs` | 25 |
| `TryParseOptions` | `Cli` | `static bool TryParseOptions(string[] args, int start, Dictionary<string, string> options,` | `YamaCLI/CliSupport.cs` | 26 |
| `WriteManifest` | `Cli` | `static void WriteManifest(string path, JsonObject manifest)` | `YamaCLI/CliSupport.cs` | 149 |
| `static` | `Cli` | `static (long Bytes, string Sha) HashFile(string path)` | `YamaCLI/CliSupport.cs` | 115 |
| `static` | `Cli` | `static (long Bytes, string Sha) CopyHash(string source, string target)` | `YamaCLI/CliSupport.cs` | 123 |
