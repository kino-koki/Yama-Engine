# API 参考 · YamaCLI

> 源码目录 `YamaCLI` 下 6 个 C# 文件、6 个类型声明、16 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 6 |
| 类型声明 | 6 |
| 公开/受保护成员 | 16 |
| 带 XML/行注释的类型 | 6 |
| 源码行数（含注释与空行） | 1072 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaCLI` — 6 个类型

## 类型与成员

### 源文件 `YamaCLI/CliSupport.cs`

该文件 158 行；下列 1 个类型声明。
文件级 using（4）：`System.Security.Cryptography`, `System.Text.Json`, `System.Text.Json.Nodes`, `YamaEngine.Assets`

#### `YamaCLI.Cli`

- 类别：`internal static class`
- 声明位置：`YamaCLI/CliSupport.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaCLI`
- 源码注释摘要：summary> / 三个 CLI 命令共享的基建：参数/平台校验、输出目录守卫、确定性文件收集、 / 流式 SHA256（含单遍「边拷边算」）、清单写出与 runtimeReady 诚实标注。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly string[] Platforms =` | 16 |  |
| `static bool TryParseOptions(string[] args, int start, Dictionary<string, string> options,` | 26 | summary>解析 <c>--key value</c>；未知参数返回错误文案。</summary> |
| `static bool CheckPlatform(string? value, out string platform)` | 42 |  |
| `static bool RequireProjectDir(string path)` | 60 |  |
| `static CookTargetPlatform MapCookPlatform(string p)` | 67 |  |
| `static bool PrepareOutput(string destination)` | 80 | summary>仅在目录为空或由本工具生成时才复用，拒绝覆盖无关目录。</summary> |
| `static List<(string Full, string Rel)> CollectFiles(string root, bool skipMeta = false)` | 98 | summary>按相对路径 Ordinal 排序；统一排除 Library/、Builds/、.git/。</summary> |
| `static (long Bytes, string Sha) HashFile(string path)` | 115 |  |
| `static (long Bytes, string Sha) CopyHash(string source, string target)` | 123 | summary>单遍 IO：拷贝同时计算 SHA256，不产生整文件字节数组。</summary> |
| `static void WriteManifest(string path, JsonObject manifest)` | 149 |  |
| `static void MarkRuntimeNotReady(JsonObject manifest, string reason)` | 153 | summary>契约包一律显式标注非可运行发行包，附原因。</summary> |

### 源文件 `YamaCLI/CookCommand.cs`

该文件 172 行；下列 1 个类型声明。
文件级 using（5）：`System.Security.Cryptography`, `System.Text`, `System.Text.Json.Nodes`, `YamaEngine.Assets`, `YamaEngine.Projects`

#### `YamaCLI.CookCommand`

- 类别：`internal static class`
- 声明位置：`YamaCLI/CookCommand.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaCLI`
- 源码注释摘要：summary> / 确定性资产烘焙入口（E2E_ACCEPTANCE.md 的 S11 无头落点）。 / 与引擎内 AssetDatabase.ImportAsset 的区别：后者用 Guid.NewGuid() 生成导入路径，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int Run(string[] args)` | 24 |  |

### 源文件 `YamaCLI/ExportCommand.cs`

该文件 158 行；下列 1 个类型声明。
文件级 using（2）：`System.Text.Json`, `System.Text.Json.Nodes`

#### `YamaCLI.ExportCommand`

- 类别：`internal static class`
- 声明位置：`YamaCLI/ExportCommand.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaCLI`
- 源码注释摘要：summary> / 平台导出契约包生成器：把项目内容与 Templates/Export/&lt;platform&gt;/template.json 的 / 平台契约合并为一个可核对、可复现的导出目录（E2E_ACCEPTANCE.md 的 S12 落点）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int Run(string[] args)` | 18 |  |

### 源文件 `YamaCLI/MatrixCommand.cs`

该文件 146 行；下列 1 个类型声明。
文件级 using（3）：`System.Text.Json.Nodes`, `YamaEngine.Assets`, `YamaEngine.Projects`

#### `YamaCLI.MatrixCommand`

- 类别：`internal static class`
- 声明位置：`YamaCLI/MatrixCommand.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaCLI`
- 源码注释摘要：summary> / 多平台矩阵入口：一条命令对 <see cref="Cli.Platforms"/> 的全部平台产出导出契约包， / 并把分散在「导出契约模板 / 烘焙平台配置 / 资源清单」三处的数据合并成一份

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int Run(string[] args)` | 25 |  |

### 源文件 `YamaCLI/Program.cs`

该文件 250 行；下列 1 个类型声明。
文件级 using（4）：`YamaEngine.Assets`, `YamaEngine.Core`, `YamaEngine.Projects`, `YamaEngine.Runtime`

#### `YamaCLI.Program`

- 类别：`internal static class`
- 声明位置：`YamaCLI/Program.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaCLI`
- 源码注释摘要：summary> / Yama Engine 命令行接口 —— 无需 GUI，直接驱动引擎库真实子系统： / 项目创建/加载、资产导入/列举、无头引擎冒烟测试。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int Main(string[] args)` | 17 |  |

### 源文件 `YamaCLI/SceneCommand.cs`

该文件 188 行；下列 1 个类型声明。
文件级 using（6）：`System.Globalization`, `System.Numerics`, `System.Text.Json`, `System.Text.Json.Nodes`, `YamaEngine.Projects`, `YamaEngine.Scenes`

#### `YamaCLI.SceneCommand`

- 类别：`internal static class`
- 声明位置：`YamaCLI/SceneCommand.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaCLI`
- 源码注释摘要：summary> / 场景序列化 roundtrip 的无头验收入口（E2E_ACCEPTANCE.md 的 S3 字段级部分）。 / 加载 startupScene → Materialize → Save → 再次 Load，逐对象逐字段比较

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int Run(string[] args)` | 25 |  |

