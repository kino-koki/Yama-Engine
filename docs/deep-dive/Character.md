# 深度说明 · Character

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 6 |
| 类型声明 | 49 |
| 公开/受保护成员 | 359 |
| 源码行数 | 2627 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 7 |
| 平均成员/类型 | 7.33 |

---

## 结构画像

本组共 49 个类型声明，类型形态分布：`class` 35、`enum` 14。
公开/受保护成员 359 个，平均每个类型 7.33 个。
命名空间分布：`YamaEngine.Character` 49。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Character/DigitalHumanCreator.cs` | 1966 | 40 | 337 |
| `YamaEngine/Character/CharacterDNA.cs` | 561 | 5 | 18 |
| `YamaEngine/Character/ClothingSystem.cs` | 28 | 1 | 1 |
| `YamaEngine/Character/BodyRigSystem.cs` | 24 | 1 | 1 |
| `YamaEngine/Character/FacialRigSystem.cs` | 24 | 1 | 1 |
| `YamaEngine/Character/HairGroomingSystem.cs` | 24 | 1 | 1 |

## 行数最高的十个文件

- `YamaEngine/Character/DigitalHumanCreator.cs` — 1966 行
- `YamaEngine/Character/CharacterDNA.cs` — 561 行
- `YamaEngine/Character/ClothingSystem.cs` — 28 行
- `YamaEngine/Character/BodyRigSystem.cs` — 24 行
- `YamaEngine/Character/FacialRigSystem.cs` — 24 行
- `YamaEngine/Character/HairGroomingSystem.cs` — 24 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 49 |
| `System.Numerics` | 48 |
| `System.IO` | 45 |
| `System.Linq` | 45 |
| `System.Text.Json` | 45 |
| `System.Threading` | 40 |
| `YamaEngine.Rendering` | 40 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Character.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `BodyRigSystem` | `class` | 1 | `YamaEngine/Character/BodyRigSystem.cs` | 18 |
| `DnaMorphMapping` | `class` | 5 | `YamaEngine/Character/CharacterDNA.cs` | 31 |
| `DnaMorphMap` | `class` | 2 | `YamaEngine/Character/CharacterDNA.cs` | 49 |
| `CharacterDNAExtensions` | `class` | 4 | `YamaEngine/Character/CharacterDNA.cs` | 154 |
| `DnaPreset` | `class` | 4 | `YamaEngine/Character/CharacterDNA.cs` | 378 |
| `DnaPresetLibrary` | `class` | 3 | `YamaEngine/Character/CharacterDNA.cs` | 394 |
| `ClothingSystemLegacy` | `class` | 1 | `YamaEngine/Character/ClothingSystem.cs` | 22 |
| `Gender` | `enum` | 0 | `YamaEngine/Character/DigitalHumanCreator.cs` | 32 |
| `Ethnicity` | `enum` | 0 | `YamaEngine/Character/DigitalHumanCreator.cs` | 35 |
| `AgeGroup` | `enum` | 0 | `YamaEngine/Character/DigitalHumanCreator.cs` | 42 |
| `BodyType` | `enum` | 0 | `YamaEngine/Character/DigitalHumanCreator.cs` | 45 |
| `ClothingSlot` | `enum` | 0 | `YamaEngine/Character/DigitalHumanCreator.cs` | 48 |
| `ClothingLayer` | `enum` | 0 | `YamaEngine/Character/DigitalHumanCreator.cs` | 51 |
| `EmotionType` | `enum` | 0 | `YamaEngine/Character/DigitalHumanCreator.cs` | 54 |
| `FacialFeatureCategory` | `enum` | 0 | `YamaEngine/Character/DigitalHumanCreator.cs` | 57 |
| `CharacterLOD` | `enum` | 0 | `YamaEngine/Character/DigitalHumanCreator.cs` | 60 |
| `BoneConstraintType` | `enum` | 0 | `YamaEngine/Character/DigitalHumanCreator.cs` | 73 |
| `HairPhysicsMode` | `enum` | 0 | `YamaEngine/Character/DigitalHumanCreator.cs` | 79 |
| `ClothIntegrationMethod` | `enum` | 0 | `YamaEngine/Character/DigitalHumanCreator.cs` | 92 |
| `MaterialType` | `enum` | 0 | `YamaEngine/Character/DigitalHumanCreator.cs` | 98 |
| `CharacterDNA` | `class` | 14 | `YamaEngine/Character/DigitalHumanCreator.cs` | 108 |
| `FaceDNA` | `class` | 61 | `YamaEngine/Character/DigitalHumanCreator.cs` | 222 |
| `BodyDNA` | `class` | 39 | `YamaEngine/Character/DigitalHumanCreator.cs` | 408 |
| `SkinDNA` | `class` | 11 | `YamaEngine/Character/DigitalHumanCreator.cs` | 524 |
| `HairDNA` | `class` | 14 | `YamaEngine/Character/DigitalHumanCreator.cs` | 541 |
| `ARKitBlendShapes` | `class` | 5 | `YamaEngine/Character/DigitalHumanCreator.cs` | 565 |
| `ARKitBlendShapeRig` | `class` | 8 | `YamaEngine/Character/DigitalHumanCreator.cs` | 633 |
| `BoneData` | `class` | 10 | `YamaEngine/Character/DigitalHumanCreator.cs` | 684 |
| `IKTarget` | `class` | 10 | `YamaEngine/Character/DigitalHumanCreator.cs` | 699 |
| `BodyRig` | `class` | 7 | `YamaEngine/Character/DigitalHumanCreator.cs` | 714 |
| `FacialRig` | `class` | 10 | `YamaEngine/Character/DigitalHumanCreator.cs` | 853 |
| `ExpressionPreset` | `class` | 5 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1023 |
| `HairStrand` | `class` | 10 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1044 |
| `ScalpRegion` | `class` | 6 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1069 |
| `WindParameters` | `class` | 5 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1080 |
| `HairGroomingSystem` | `class` | 14 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1090 |
| `ClothingColorScheme` | `class` | 3 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1244 |
| `ClothingAsset` | `class` | 9 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1252 |
| `ClothSimulationParams` | `class` | 10 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1269 |
| `ClothingSystem` | `class` | 11 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1284 |
| `CharacterMaterialSet` | `class` | 6 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1452 |
| `LODConfig` | `class` | 11 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1473 |
| `LODManager` | `class` | 11 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1522 |
| `AssemblyStage` | `enum` | 1 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1582 |
| `DigitalHumanInstance` | `class` | 11 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1601 |
| `DigitalHumanAssembly` | `class` | 5 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1629 |
| `DigitalHumanCreator` | `class` | 30 | `YamaEngine/Character/DigitalHumanCreator.cs` | 1737 |
| `FacialRigSystem` | `class` | 1 | `YamaEngine/Character/FacialRigSystem.cs` | 18 |
| `HairGroomingSystemLegacy` | `class` | 1 | `YamaEngine/Character/HairGroomingSystem.cs` | 18 |
