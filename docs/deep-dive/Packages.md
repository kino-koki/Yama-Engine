# 深度说明 · Packages

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 2 |
| 类型声明 | 18 |
| 公开/受保护成员 | 111 |
| 源码行数 | 856 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 10 |
| 平均成员/类型 | 6.17 |

---

## 结构画像

本组共 18 个类型声明，类型形态分布：`class` 15、`enum` 3。
公开/受保护成员 111 个，平均每个类型 6.17 个。
命名空间分布：`YamaEngine.Packages` 18。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Packages/PackageManager.cs` | 682 | 14 | 84 |
| `YamaEngine/Packages/AssetBundle.cs` | 174 | 4 | 27 |

## 行数最高的十个文件

- `YamaEngine/Packages/PackageManager.cs` — 682 行
- `YamaEngine/Packages/AssetBundle.cs` — 174 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 18 |
| `System.IO` | 14 |
| `System.IO.Compression` | 14 |
| `System.Linq` | 14 |
| `System.Net.Http` | 14 |
| `System.Security.Cryptography` | 14 |
| `System.Text` | 14 |
| `System.Text.Json` | 14 |
| `System.Text.Json.Serialization` | 14 |
| `System.Threading.Tasks` | 14 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Packages.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `AssetType` | `enum` | 0 | `YamaEngine/Packages/AssetBundle.cs` | 7 |
| `AssetRef` | `class` | 6 | `YamaEngine/Packages/AssetBundle.cs` | 28 |
| `AssetBundle` | `class` | 11 | `YamaEngine/Packages/AssetBundle.cs` | 48 |
| `AssetPackage` | `class` | 10 | `YamaEngine/Packages/AssetBundle.cs` | 130 |
| `PackageContentType` | `enum` | 0 | `YamaEngine/Packages/PackageManager.cs` | 17 |
| `PackageSourceType` | `enum` | 0 | `YamaEngine/Packages/PackageManager.cs` | 29 |
| `PackageVersion` | `class` | 18 | `YamaEngine/Packages/PackageManager.cs` | 41 |
| `PackageContent` | `class` | 4 | `YamaEngine/Packages/PackageManager.cs` | 149 |
| `DependencyInfo` | `class` | 4 | `YamaEngine/Packages/PackageManager.cs` | 157 |
| `PackageManifest` | `class` | 12 | `YamaEngine/Packages/PackageManager.cs` | 167 |
| `PackageSource` | `class` | 6 | `YamaEngine/Packages/PackageManager.cs` | 188 |
| `LocalSource` | `class` | 6 | `YamaEngine/Packages/PackageManager.cs` | 198 |
| `RemoteSource` | `class` | 6 | `YamaEngine/Packages/PackageManager.cs` | 252 |
| `GitSource` | `class` | 7 | `YamaEngine/Packages/PackageManager.cs` | 294 |
| `PackageLockEntry` | `class` | 5 | `YamaEngine/Packages/PackageManager.cs` | 330 |
| `PackageLock` | `class` | 5 | `YamaEngine/Packages/PackageManager.cs` | 339 |
| `PackageManager` | `class` | 9 | `YamaEngine/Packages/PackageManager.cs` | 366 |
| `InstalledPackage` | `class` | 2 | `YamaEngine/Packages/PackageManager.cs` | 677 |
