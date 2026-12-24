# 深度说明 · Scenes

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 16 |
| 公开/受保护成员 | 121 |
| 源码行数 | 2245 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 13 |
| 平均成员/类型 | 7.56 |

---

## 结构画像

本组共 16 个类型声明，类型形态分布：`class` 14、`record` 2。
公开/受保护成员 121 个，平均每个类型 7.56 个。
命名空间分布：`YamaEngine.Scenes` 16。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Scenes/SceneSerializer.cs` | 1154 | 14 | 84 |
| `YamaEngine/Scenes/JsonToYamlConverter.cs` | 709 | 1 | 9 |
| `YamaEngine/Scenes/SceneManager.cs` | 382 | 1 | 28 |

## 行数最高的十个文件

- `YamaEngine/Scenes/SceneSerializer.cs` — 1154 行
- `YamaEngine/Scenes/JsonToYamlConverter.cs` — 709 行
- `YamaEngine/Scenes/SceneManager.cs` — 382 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 16 |
| `System.Linq` | 15 |
| `System.Text` | 15 |
| `System.Text.Json` | 15 |
| `System.IO` | 15 |
| `YamaEngine.ECS` | 15 |
| `System.Numerics` | 14 |
| `System.Text.Json.Serialization` | 14 |
| `YamaEngine.Assets` | 14 |
| `YamaEngine.Rendering` | 14 |
| `System.Globalization` | 1 |
| `System.Text.Json.Nodes` | 1 |
| `System.Threading` | 1 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EntityComponentSystem` | 14 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Scenes.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `JsonToYamlConverter` | `class` | 9 | `YamaEngine/Scenes/JsonToYamlConverter.cs` | 32 |
| `SceneManager` | `class` | 28 | `YamaEngine/Scenes/SceneManager.cs` | 25 |
| `SceneSerializer` | `class` | 5 | `YamaEngine/Scenes/SceneSerializer.cs` | 19 |
| `SceneDocument` | `class` | 5 | `YamaEngine/Scenes/SceneSerializer.cs` | 102 |
| `SceneObjectRecord` | `class` | 18 | `YamaEngine/Scenes/SceneSerializer.cs` | 111 |
| `ComponentRecord` | `class` | 12 | `YamaEngine/Scenes/SceneSerializer.cs` | 206 |
| `struct` | `record` | 4 | `YamaEngine/Scenes/SceneSerializer.cs` | 267 |
| `struct` | `record` | 3 | `YamaEngine/Scenes/SceneSerializer.cs` | 275 |
| `SceneData` | `class` | 3 | `YamaEngine/Scenes/SceneSerializer.cs` | 290 |
| `EntityData` | `class` | 7 | `YamaEngine/Scenes/SceneSerializer.cs` | 303 |
| `ScriptData` | `class` | 4 | `YamaEngine/Scenes/SceneSerializer.cs` | 328 |
| `TransformData` | `class` | 7 | `YamaEngine/Scenes/SceneSerializer.cs` | 344 |
| `ComponentData` | `class` | 3 | `YamaEngine/Scenes/SceneSerializer.cs` | 364 |
| `SceneJsonSerializer` | `class` | 8 | `YamaEngine/Scenes/SceneSerializer.cs` | 380 |
| `PrefabSerializer` | `class` | 3 | `YamaEngine/Scenes/SceneSerializer.cs` | 1003 |
| `ObjectJsonConverter` | `class` | 2 | `YamaEngine/Scenes/SceneSerializer.cs` | 1096 |
