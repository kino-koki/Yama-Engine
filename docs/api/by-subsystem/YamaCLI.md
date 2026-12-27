# API 参考 · YamaCLI

> 源码目录 `YamaCLI` 下 4 个 C# 文件、4 个类型声明、4 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 4 |
| 类型声明 | 4 |
| 公开/受保护成员 | 4 |
| 带 XML/行注释的类型 | 4 |
| 源码行数（含注释与空行） | 983 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaCLI` — 4 个类型

## 类型与成员

### 源文件 `YamaCLI/CookCommand.cs`

该文件 269 行；下列 1 个类型声明。
文件级 using（6）：`System.Security.Cryptography`, `System.Text`, `System.Text.Json`, `System.Text.Json.Nodes`, `YamaEngine.Assets`, `YamaEngine.Projects`

#### `YamaCLI.CookCommand`

- 类别：`internal static class`
- 声明位置：`YamaCLI/CookCommand.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaCLI`
- 源码注释摘要：summary> / 确定性资产烘焙入口（E2E_ACCEPTANCE.md 的 S11 无头落点）。 / 与引擎内 AssetDatabase.ImportAsset 的区别：后者用 Guid.NewGuid() 生成导入路径，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int Run(string[] args)` | 29 |  |

### 源文件 `YamaCLI/ExportCommand.cs`

该文件 238 行；下列 1 个类型声明。
文件级 using（3）：`System.Security.Cryptography`, `System.Text.Json`, `System.Text.Json.Nodes`

#### `YamaCLI.ExportCommand`

- 类别：`internal static class`
- 声明位置：`YamaCLI/ExportCommand.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaCLI`
- 源码注释摘要：summary> / 平台导出契约包生成器：把项目内容与 Templates/Export/&lt;platform&gt;/template.json 的 / 平台契约合并为一个可核对、可复现的导出目录（E2E_ACCEPTANCE.md 的 S12 落点）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int Run(string[] args)` | 20 |  |

### 源文件 `YamaCLI/Program.cs`

该文件 248 行；下列 1 个类型声明。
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

该文件 228 行；下列 1 个类型声明。
文件级 using（6）：`System.Globalization`, `System.Numerics`, `System.Text.Json`, `System.Text.Json.Nodes`, `YamaEngine.Projects`, `YamaEngine.Scenes`

#### `YamaCLI.SceneCommand`

- 类别：`internal static class`
- 声明位置：`YamaCLI/SceneCommand.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaCLI`
- 源码注释摘要：summary> / 场景序列化 roundtrip 的无头验收入口（E2E_ACCEPTANCE.md 的 S3 字段级部分）。 / 加载项目 startupScene → SceneSerializer.Materialize → Save → 再次 Load，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int Run(string[] args)` | 26 |  |

