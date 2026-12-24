# API 参考 · Projects

> 源码目录 `Projects` 下 1 个 C# 文件、2 个类型声明、11 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 1 |
| 类型声明 | 2 |
| 公开/受保护成员 | 11 |
| 带 XML/行注释的类型 | 0 |
| 源码行数（含注释与空行） | 126 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Projects` — 2 个类型

## 类型与成员

### 源文件 `YamaEngine/Projects/ProjectSystem.cs`

该文件 126 行；下列 2 个类型声明。
文件级 using（1）：`System.Text.Json`

#### `YamaEngine.Projects.YamaProject`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Projects/ProjectSystem.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Projects`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 7 |  |
| `string Engine` | 8 |  |
| `int FormatVersion` | 9 |  |
| `string ProjectPath` | 10 |  |
| `string StartupScene` | 11 |  |
| `string ScriptBinding` | 13 | summary>脚本绑定声明目录，来自 yama.project.json 的 scriptBinding。</summary> |
| `List<string> Folders` | 14 |  |

#### `YamaEngine.Projects.ProjectSystem`

- 类别：`public static class`
- 声明位置：`YamaEngine/Projects/ProjectSystem.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Projects`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static YamaProject CreateProject(string projectPath, string projectName, string templatePath)` | 35 |  |
| `static YamaProject LoadProject(string projectPath)` | 69 |  |
| `static YamaEngine.Scripting.Abi.YamaScriptBindingLoadResult LoadScriptBindings(` | 85 | summary> |
| `static void SaveProject(YamaProject project)` | 100 |  |

