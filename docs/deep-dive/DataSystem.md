# 深度说明 · DataSystem

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 9 |
| 类型声明 | 66 |
| 公开/受保护成员 | 595 |
| 源码行数 | 5916 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 13 |
| 平均成员/类型 | 9.02 |

---

## 结构画像

本组共 66 个类型声明，类型形态分布：`class` 52、`enum` 12、`interface` 2。
公开/受保护成员 595 个，平均每个类型 9.02 个。
命名空间分布：`YamaEngine.DataSystem` 66。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/DataSystem/EngineSerializerReal.cs` | 1202 | 4 | 59 |
| `YamaEngine/DataSystem/RuntimeSerializer.cs` | 1083 | 13 | 78 |
| `YamaEngine/DataSystem/ConfigSystem.cs` | 692 | 8 | 80 |
| `YamaEngine/DataSystem/DataTableSystem.cs` | 635 | 16 | 127 |
| `YamaEngine/DataSystem/DataAssetSystem.cs` | 533 | 7 | 61 |
| `YamaEngine/DataSystem/TagSystem.cs` | 519 | 5 | 69 |
| `YamaEngine/DataSystem/CurveTableSystem.cs` | 493 | 4 | 32 |
| `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 404 | 6 | 36 |
| `YamaEngine/DataSystem/SmartEnumSystem.cs` | 355 | 3 | 53 |

## 行数最高的十个文件

- `YamaEngine/DataSystem/EngineSerializerReal.cs` — 1202 行
- `YamaEngine/DataSystem/RuntimeSerializer.cs` — 1083 行
- `YamaEngine/DataSystem/ConfigSystem.cs` — 692 行
- `YamaEngine/DataSystem/DataTableSystem.cs` — 635 行
- `YamaEngine/DataSystem/DataAssetSystem.cs` — 533 行
- `YamaEngine/DataSystem/TagSystem.cs` — 519 行
- `YamaEngine/DataSystem/CurveTableSystem.cs` — 493 行
- `YamaEngine/DataSystem/LocalizationStringSystem.cs` — 404 行
- `YamaEngine/DataSystem/SmartEnumSystem.cs` — 355 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 66 |
| `System.Linq` | 66 |
| `System.Text` | 56 |
| `System.IO` | 52 |
| `System.Text.Json` | 44 |
| `System.Numerics` | 41 |
| `System.Globalization` | 34 |
| `System.Reflection` | 20 |
| `System.Collections` | 17 |
| `System.Text.Json.Serialization` | 16 |
| `System.Collections.Concurrent` | 13 |
| `System.Text.RegularExpressions` | 6 |
| `YamaEngine.Sequencer` | 4 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/DataSystem.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `ConfigType` | `enum` | 0 | `YamaEngine/DataSystem/ConfigSystem.cs` | 23 |
| `ConfigFormat` | `enum` | 0 | `YamaEngine/DataSystem/ConfigSystem.cs` | 38 |
| `ConfigValidationRule` | `class` | 9 | `YamaEngine/DataSystem/ConfigSystem.cs` | 52 |
| `GameConfig` | `class` | 26 | `YamaEngine/DataSystem/ConfigSystem.cs` | 113 |
| `CVarDataType` | `enum` | 0 | `YamaEngine/DataSystem/ConfigSystem.cs` | 312 |
| `CVar` | `class` | 15 | `YamaEngine/DataSystem/ConfigSystem.cs` | 326 |
| `CVarManager` | `class` | 20 | `YamaEngine/DataSystem/ConfigSystem.cs` | 390 |
| `LayeredConfigManager` | `class` | 10 | `YamaEngine/DataSystem/ConfigSystem.cs` | 596 |
| `CurveInterpMode` | `enum` | 0 | `YamaEngine/DataSystem/CurveTableSystem.cs` | 25 |
| `CurveData` | `class` | 13 | `YamaEngine/DataSystem/CurveTableSystem.cs` | 41 |
| `CurveExtrapolation` | `enum` | 0 | `YamaEngine/DataSystem/CurveTableSystem.cs` | 229 |
| `CurveTable` | `class` | 19 | `YamaEngine/DataSystem/CurveTableSystem.cs` | 243 |
| `DataAssetCategoryAttribute` | `class` | 3 | `YamaEngine/DataSystem/DataAssetSystem.cs` | 21 |
| `DataAssetDisplayNameAttribute` | `class` | 2 | `YamaEngine/DataSystem/DataAssetSystem.cs` | 37 |
| `DataAsset` | `class` | 14 | `YamaEngine/DataSystem/DataAssetSystem.cs` | 51 |
| `DataAsset` | `class` | 1 | `YamaEngine/DataSystem/DataAssetSystem.cs` | 123 |
| `DataAssetReference` | `class` | 7 | `YamaEngine/DataSystem/DataAssetSystem.cs` | 138 |
| `DataAssetRegistry` | `class` | 12 | `YamaEngine/DataSystem/DataAssetSystem.cs` | 179 |
| `DataAssetManager` | `class` | 22 | `YamaEngine/DataSystem/DataAssetSystem.cs` | 318 |
| `DataTableRow` | `class` | 4 | `YamaEngine/DataSystem/DataTableSystem.cs` | 25 |
| `DataTableValidationResult` | `class` | 6 | `YamaEngine/DataSystem/DataTableSystem.cs` | 34 |
| `IDataTableEditorIntegration` | `interface` | 0 | `YamaEngine/DataSystem/DataTableSystem.cs` | 52 |
| `DataTable` | `class` | 40 | `YamaEngine/DataSystem/DataTableSystem.cs` | 67 |
| `DataTableImporter` | `class` | 5 | `YamaEngine/DataSystem/DataTableSystem.cs` | 345 |
| `DataTableExporter` | `class` | 4 | `YamaEngine/DataSystem/DataTableSystem.cs` | 391 |
| `CurveType` | `enum` | 0 | `YamaEngine/DataSystem/DataTableSystem.cs` | 409 |
| `VectorCurveData` | `class` | 5 | `YamaEngine/DataSystem/DataTableSystem.cs` | 414 |
| `SimpleCurveData` | `class` | 7 | `YamaEngine/DataSystem/DataTableSystem.cs` | 424 |
| `ConfigLayer` | `enum` | 0 | `YamaEngine/DataSystem/DataTableSystem.cs` | 441 |
| `ConfigManager` | `class` | 13 | `YamaEngine/DataSystem/DataTableSystem.cs` | 447 |
| `SmartObjectInteractionType` | `enum` | 0 | `YamaEngine/DataSystem/DataTableSystem.cs` | 522 |
| `SmartObjectSlot` | `class` | 10 | `YamaEngine/DataSystem/DataTableSystem.cs` | 525 |
| `SmartObjectDefinition` | `class` | 14 | `YamaEngine/DataSystem/DataTableSystem.cs` | 540 |
| `SmartObjectQuery` | `class` | 5 | `YamaEngine/DataSystem/DataTableSystem.cs` | 560 |
| `SmartObjectSystem` | `class` | 14 | `YamaEngine/DataSystem/DataTableSystem.cs` | 570 |
| `BinaryFormatWriter` | `class` | 26 | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 26 |
| `BinaryFormatReader` | `class` | 26 | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 129 |
| `EngineSerializer` | `class` | 3 | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 260 |
| `JsonEngineSerializer` | `class` | 4 | `YamaEngine/DataSystem/EngineSerializerReal.cs` | 733 |
| `FTextMarkupType` | `enum` | 0 | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 21 |
| `FText` | `class` | 22 | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 40 |
| `FTextArgument` | `class` | 5 | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 196 |
| `FTextFormatter` | `class` | 5 | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 236 |
| `FTextFromString` | `class` | 2 | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 368 |
| `FTextFromTable` | `class` | 2 | `YamaEngine/DataSystem/LocalizationStringSystem.cs` | 387 |
| `FieldType` | `enum` | 0 | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 24 |
| `SerializedAttribute` | `class` | 4 | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 55 |
| `NonSerializedAttribute` | `class` | 0 | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 68 |
| `VersionAttribute` | `class` | 3 | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 75 |
| `ISerializable` | `interface` | 0 | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 89 |
| `PropertySerializer` | `class` | 53 | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 105 |
| `BinarySerializer` | `class` | 4 | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 401 |
| `JsonSerializer2` | `class` | 4 | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 760 |
| `DeltaSerializer` | `class` | 3 | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 838 |
| `DeltaChangeType` | `enum` | 0 | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 922 |
| `DeltaChange` | `class` | 4 | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 930 |
| `ReflectionSerializer` | `class` | 2 | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 946 |
| `YamaRuntimeHelpers` | `class` | 1 | `YamaEngine/DataSystem/RuntimeSerializer.cs` | 1079 |
| `SmartEnum` | `class` | 39 | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 20 |
| `SmartEnumExtensions` | `class` | 9 | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 260 |
| `SmartEnumRegistry` | `class` | 5 | `YamaEngine/DataSystem/SmartEnumSystem.cs` | 318 |
| `GameplayTag` | `class` | 19 | `YamaEngine/DataSystem/TagSystem.cs` | 21 |
| `GameplayTagContainer` | `class` | 30 | `YamaEngine/DataSystem/TagSystem.cs` | 154 |
| `TagQueryMatchMode` | `enum` | 0 | `YamaEngine/DataSystem/TagSystem.cs` | 351 |
| `TagQuery` | `class` | 8 | `YamaEngine/DataSystem/TagSystem.cs` | 364 |
| `GameplayTagManager` | `class` | 12 | `YamaEngine/DataSystem/TagSystem.cs` | 432 |
