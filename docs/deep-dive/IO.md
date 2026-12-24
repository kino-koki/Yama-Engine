# 深度说明 · IO

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 1 |
| 类型声明 | 8 |
| 公开/受保护成员 | 46 |
| 源码行数 | 521 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 8 |
| 平均成员/类型 | 5.75 |

---

## 结构画像

本组共 8 个类型声明，类型形态分布：`struct` 3、`class` 3、`enum` 2。
公开/受保护成员 46 个，平均每个类型 5.75 个。
命名空间分布：`YamaEngine.IO` 8。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/IO/VirtualFileSystem.cs` | 521 | 8 | 46 |

## 行数最高的十个文件

- `YamaEngine/IO/VirtualFileSystem.cs` — 521 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Concurrent` | 8 |
| `System.Collections.Generic` | 8 |
| `System.IO` | 8 |
| `System.IO.Compression` | 8 |
| `System.Runtime.CompilerServices` | 8 |
| `System.Text` | 8 |
| `System.Threading` | 8 |
| `System.Threading.Tasks` | 8 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/IO.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `FileEventType` | `enum` | 0 | `YamaEngine/IO/VirtualFileSystem.cs` | 25 |
| `FileEvent` | `struct` | 4 | `YamaEngine/IO/VirtualFileSystem.cs` | 27 |
| `MountPoint` | `class` | 6 | `YamaEngine/IO/VirtualFileSystem.cs` | 40 |
| `FileLoadResult` | `struct` | 7 | `YamaEngine/IO/VirtualFileSystem.cs` | 66 |
| `LoadPriority` | `enum` | 0 | `YamaEngine/IO/VirtualFileSystem.cs` | 83 |
| `VirtualFileSystem` | `class` | 22 | `YamaEngine/IO/VirtualFileSystem.cs` | 100 |
| `LoadRequest` | `struct` | 4 | `YamaEngine/IO/VirtualFileSystem.cs` | 473 |
| `FileExtensions` | `class` | 3 | `YamaEngine/IO/VirtualFileSystem.cs` | 496 |
