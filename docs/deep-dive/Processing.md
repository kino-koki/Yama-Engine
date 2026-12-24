# 深度说明 · Processing

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 50 |
| 公开/受保护成员 | 247 |
| 源码行数 | 4605 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 3 |
| 平均成员/类型 | 4.94 |

---

## 结构画像

本组共 50 个类型声明，类型形态分布：`class` 32、`enum` 10、`struct` 8。
公开/受保护成员 247 个，平均每个类型 4.94 个。
命名空间分布：`YamaEngine.Processing` 50。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Processing/LightmapBaker.cs` | 1757 | 22 | 110 |
| `YamaEngine/Processing/TextureProcessor.cs` | 1686 | 18 | 73 |
| `YamaEngine/Processing/LODGeneratorSystem.cs` | 1162 | 10 | 64 |

## 行数最高的十个文件

- `YamaEngine/Processing/LightmapBaker.cs` — 1757 行
- `YamaEngine/Processing/TextureProcessor.cs` — 1686 行
- `YamaEngine/Processing/LODGeneratorSystem.cs` — 1162 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 50 |
| `System.Numerics` | 50 |
| `System.Runtime.InteropServices` | 50 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Processing.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `MeshData` | `class` | 6 | `YamaEngine/Processing/LODGeneratorSystem.cs` | 42 |
| `LODLevel` | `class` | 8 | `YamaEngine/Processing/LODGeneratorSystem.cs` | 67 |
| `QEMatrix` | `struct` | 10 | `YamaEngine/Processing/LODGeneratorSystem.cs` | 117 |
| `EdgeCollapse` | `class` | 6 | `YamaEngine/Processing/LODGeneratorSystem.cs` | 233 |
| `QEMeshSimplifier` | `class` | 8 | `YamaEngine/Processing/LODGeneratorSystem.cs` | 266 |
| `LODChain` | `class` | 3 | `YamaEngine/Processing/LODGeneratorSystem.cs` | 719 |
| `LODEntry` | `class` | 5 | `YamaEngine/Processing/LODGeneratorSystem.cs` | 734 |
| `LODChainGenerator` | `class` | 5 | `YamaEngine/Processing/LODGeneratorSystem.cs` | 761 |
| `LODSwitchController` | `class` | 8 | `YamaEngine/Processing/LODGeneratorSystem.cs` | 941 |
| `CrossFadeState` | `class` | 5 | `YamaEngine/Processing/LODGeneratorSystem.cs` | 1154 |
| `BakingScene` | `class` | 4 | `YamaEngine/Processing/LightmapBaker.cs` | 28 |
| `BakingMesh` | `class` | 6 | `YamaEngine/Processing/LightmapBaker.cs` | 41 |
| `BakingLight` | `class` | 7 | `YamaEngine/Processing/LightmapBaker.cs` | 58 |
| `BakingLightType` | `enum` | 0 | `YamaEngine/Processing/LightmapBaker.cs` | 77 |
| `LightmapSettings` | `class` | 9 | `YamaEngine/Processing/LightmapBaker.cs` | 96 |
| `LightmapMode` | `enum` | 0 | `YamaEngine/Processing/LightmapBaker.cs` | 127 |
| `AmbientOcclusionMode` | `enum` | 0 | `YamaEngine/Processing/LightmapBaker.cs` | 138 |
| `LightmapUVGenerator` | `class` | 6 | `YamaEngine/Processing/LightmapBaker.cs` | 154 |
| `UVChart` | `class` | 8 | `YamaEngine/Processing/LightmapBaker.cs` | 476 |
| `Rect` | `struct` | 1 | `YamaEngine/Processing/LightmapBaker.cs` | 489 |
| `Ray` | `struct` | 6 | `YamaEngine/Processing/LightmapBaker.cs` | 501 |
| `AABB` | `struct` | 9 | `YamaEngine/Processing/LightmapBaker.cs` | 527 |
| `Triangle` | `struct` | 6 | `YamaEngine/Processing/LightmapBaker.cs` | 607 |
| `BVHNode` | `struct` | 4 | `YamaEngine/Processing/LightmapBaker.cs` | 682 |
| `HitResult` | `struct` | 8 | `YamaEngine/Processing/LightmapBaker.cs` | 698 |
| `BVHBuilder` | `class` | 4 | `YamaEngine/Processing/LightmapBaker.cs` | 721 |
| `BakedLightmap` | `class` | 6 | `YamaEngine/Processing/LightmapBaker.cs` | 991 |
| `ProgressReport` | `class` | 7 | `YamaEngine/Processing/LightmapBaker.cs` | 1016 |
| `LightmapBaker` | `class` | 3 | `YamaEngine/Processing/LightmapBaker.cs` | 1053 |
| `IrradianceProbeBaker` | `class` | 9 | `YamaEngine/Processing/LightmapBaker.cs` | 1454 |
| `IrradianceProbeData` | `class` | 6 | `YamaEngine/Processing/LightmapBaker.cs` | 1727 |
| `Vector3AxisExtensions` | `class` | 1 | `YamaEngine/Processing/LightmapBaker.cs` | 1747 |
| `TextureBuffer` | `class` | 10 | `YamaEngine/Processing/TextureProcessor.cs` | 28 |
| `TexturePixelFormat` | `enum` | 0 | `YamaEngine/Processing/TextureProcessor.cs` | 110 |
| `MipmapGenerator` | `class` | 0 | `YamaEngine/Processing/TextureProcessor.cs` | 132 |
| `FilterMode` | `enum` | 5 | `YamaEngine/Processing/TextureProcessor.cs` | 135 |
| `NormalMapGenerator` | `class` | 5 | `YamaEngine/Processing/TextureProcessor.cs` | 393 |
| `NormalMapChannelMapping` | `enum` | 0 | `YamaEngine/Processing/TextureProcessor.cs` | 528 |
| `BlockCompressionFormat` | `enum` | 0 | `YamaEngine/Processing/TextureProcessor.cs` | 541 |
| `QualityPreset` | `enum` | 0 | `YamaEngine/Processing/TextureProcessor.cs` | 558 |
| `TextureCompressor` | `class` | 7 | `YamaEngine/Processing/TextureProcessor.cs` | 572 |
| `TextureAtlasPacker` | `class` | 5 | `YamaEngine/Processing/TextureProcessor.cs` | 1069 |
| `TextureInput` | `class` | 8 | `YamaEngine/Processing/TextureProcessor.cs` | 1375 |
| `AtlasPage` | `class` | 6 | `YamaEngine/Processing/TextureProcessor.cs` | 1396 |
| `AtlasRegion` | `class` | 10 | `YamaEngine/Processing/TextureProcessor.cs` | 1413 |
| `UVRemap` | `class` | 7 | `YamaEngine/Processing/TextureProcessor.cs` | 1438 |
| `AtlasRect` | `struct` | 1 | `YamaEngine/Processing/TextureProcessor.cs` | 1464 |
| `PackingAlgorithm` | `enum` | 0 | `YamaEngine/Processing/TextureProcessor.cs` | 1470 |
| `HDRProcessor` | `class` | 9 | `YamaEngine/Processing/TextureProcessor.cs` | 1485 |
| `ToneMappingAlgorithm` | `enum` | 0 | `YamaEngine/Processing/TextureProcessor.cs` | 1677 |
