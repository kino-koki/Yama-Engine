# 深度说明 · DCC

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 7 |
| 类型声明 | 61 |
| 公开/受保护成员 | 388 |
| 源码行数 | 5830 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 14 |
| 平均成员/类型 | 6.36 |

---

## 结构画像

本组共 61 个类型声明，类型形态分布：`class` 47、`struct` 9、`enum` 4、`record` 1。
公开/受保护成员 388 个，平均每个类型 6.36 个。
命名空间分布：`YamaEngine.DCC` 61。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/DCC/DCCBridge.cs` | 1964 | 9 | 129 |
| `YamaEngine/DCC/BlenderPythonPlugin.cs` | 1044 | 1 | 10 |
| `YamaEngine/DCC/GlTFImporter.cs` | 967 | 40 | 182 |
| `YamaEngine/DCC/LiveLinkServer.cs` | 834 | 5 | 45 |
| `YamaEngine/DCC/MayaPythonPlugin.cs` | 769 | 1 | 11 |
| `YamaEngine/DCC/GlTFSceneExtensions.cs` | 202 | 1 | 5 |
| `YamaEngine/DCC/DccConnectorCatalog.cs` | 50 | 4 | 6 |

## 行数最高的十个文件

- `YamaEngine/DCC/DCCBridge.cs` — 1964 行
- `YamaEngine/DCC/BlenderPythonPlugin.cs` — 1044 行
- `YamaEngine/DCC/GlTFImporter.cs` — 967 行
- `YamaEngine/DCC/LiveLinkServer.cs` — 834 行
- `YamaEngine/DCC/MayaPythonPlugin.cs` — 769 行
- `YamaEngine/DCC/GlTFSceneExtensions.cs` — 202 行
- `YamaEngine/DCC/DccConnectorCatalog.cs` — 50 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `YamaEngine.Assets.Importers` | 41 |
| `System.Text.Json` | 40 |
| `System.Text.Json.Serialization` | 40 |
| `YamaEngine.Assets` | 40 |
| `System.IO` | 16 |
| `System.Text` | 16 |
| `System.Collections.Generic` | 15 |
| `System.Numerics` | 15 |
| `System.Diagnostics` | 14 |
| `System.Threading.Tasks` | 14 |
| `System.Runtime.InteropServices` | 9 |
| `System.Net` | 5 |
| `System.Net.Sockets` | 5 |
| `System.Threading` | 5 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/DCC.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `BlenderPythonPlugin` | `class` | 10 | `YamaEngine/DCC/BlenderPythonPlugin.cs` | 35 |
| `DCCApplication` | `enum` | 0 | `YamaEngine/DCC/DCCBridge.cs` | 12 |
| `DCCTransform` | `struct` | 5 | `YamaEngine/DCC/DCCBridge.cs` | 27 |
| `DCCVertex` | `class` | 8 | `YamaEngine/DCC/DCCBridge.cs` | 51 |
| `DCCMeshData` | `class` | 18 | `YamaEngine/DCC/DCCBridge.cs` | 63 |
| `DCCMaterialData` | `class` | 18 | `YamaEngine/DCC/DCCBridge.cs` | 400 |
| `DCCLightData` | `class` | 13 | `YamaEngine/DCC/DCCBridge.cs` | 434 |
| `DCCCameraData` | `class` | 11 | `YamaEngine/DCC/DCCBridge.cs` | 454 |
| `DCCSceneData` | `class` | 13 | `YamaEngine/DCC/DCCBridge.cs` | 476 |
| `DCCBridge` | `class` | 43 | `YamaEngine/DCC/DCCBridge.cs` | 514 |
| `DccConnectorCatalog` | `class` | 3 | `YamaEngine/DCC/DccConnectorCatalog.cs` | 3 |
| `DccConnectorDescriptor` | `record` | 0 | `YamaEngine/DCC/DccConnectorCatalog.cs` | 33 |
| `DccCorePolicy` | `class` | 3 | `YamaEngine/DCC/DccConnectorCatalog.cs` | 38 |
| `DccIntegrationBoundary` | `enum` | 0 | `YamaEngine/DCC/DccConnectorCatalog.cs` | 45 |
| `GlTFImportConfig` | `class` | 11 | `YamaEngine/DCC/GlTFImporter.cs` | 19 |
| `GlTFRoot` | `class` | 16 | `YamaEngine/DCC/GlTFImporter.cs` | 38 |
| `GlTFAsset` | `class` | 4 | `YamaEngine/DCC/GlTFImporter.cs` | 59 |
| `GlTFScene` | `class` | 2 | `YamaEngine/DCC/GlTFImporter.cs` | 67 |
| `GlTFNode` | `class` | 10 | `YamaEngine/DCC/GlTFImporter.cs` | 73 |
| `GlTFMesh` | `class` | 3 | `YamaEngine/DCC/GlTFImporter.cs` | 87 |
| `GlTFPrimitive` | `class` | 5 | `YamaEngine/DCC/GlTFImporter.cs` | 94 |
| `GlTFMorphTarget` | `class` | 1 | `YamaEngine/DCC/GlTFImporter.cs` | 103 |
| `GlTFComponentType` | `enum` | 0 | `YamaEngine/DCC/GlTFImporter.cs` | 108 |
| `GlTFAccessorType` | `enum` | 0 | `YamaEngine/DCC/GlTFImporter.cs` | 118 |
| `GlTFAccessor` | `class` | 9 | `YamaEngine/DCC/GlTFImporter.cs` | 123 |
| `GlTFSparse` | `class` | 3 | `YamaEngine/DCC/GlTFImporter.cs` | 136 |
| `GlTFSparseIndices` | `class` | 3 | `YamaEngine/DCC/GlTFImporter.cs` | 143 |
| `GlTFSparseValues` | `class` | 2 | `YamaEngine/DCC/GlTFImporter.cs` | 150 |
| `GlTFBufferView` | `class` | 5 | `YamaEngine/DCC/GlTFImporter.cs` | 156 |
| `GlTFBuffer` | `class` | 2 | `YamaEngine/DCC/GlTFImporter.cs` | 165 |
| `GlTFMaterial` | `class` | 9 | `YamaEngine/DCC/GlTFImporter.cs` | 171 |
| `GlTFPbrMetallicRoughness` | `class` | 5 | `YamaEngine/DCC/GlTFImporter.cs` | 184 |
| `GlTFTextureInfo` | `class` | 2 | `YamaEngine/DCC/GlTFImporter.cs` | 193 |
| `GlTFNormalTextureInfo` | `class` | 3 | `YamaEngine/DCC/GlTFImporter.cs` | 199 |
| `GlTFOcclusionTextureInfo` | `class` | 3 | `YamaEngine/DCC/GlTFImporter.cs` | 206 |
| `GlTFTexture` | `class` | 2 | `YamaEngine/DCC/GlTFImporter.cs` | 213 |
| `GlTFImage` | `class` | 3 | `YamaEngine/DCC/GlTFImporter.cs` | 219 |
| `GlTFSampler` | `class` | 4 | `YamaEngine/DCC/GlTFImporter.cs` | 226 |
| `GlTFSkin` | `class` | 4 | `YamaEngine/DCC/GlTFImporter.cs` | 234 |
| `GlTFAnimation` | `class` | 3 | `YamaEngine/DCC/GlTFImporter.cs` | 242 |
| `GlTFAnimationChannel` | `class` | 2 | `YamaEngine/DCC/GlTFImporter.cs` | 249 |
| `GlTFAnimationTarget` | `class` | 2 | `YamaEngine/DCC/GlTFImporter.cs` | 255 |
| `GlTFAnimationSampler` | `class` | 3 | `YamaEngine/DCC/GlTFImporter.cs` | 261 |
| `GlTFCamera` | `class` | 4 | `YamaEngine/DCC/GlTFImporter.cs` | 268 |
| `GlTFPerspectiveCamera` | `class` | 4 | `YamaEngine/DCC/GlTFImporter.cs` | 276 |
| `GlTFOrthographicCamera` | `class` | 4 | `YamaEngine/DCC/GlTFImporter.cs` | 284 |
| `GlTFAccessorData` | `struct` | 4 | `YamaEngine/DCC/GlTFImporter.cs` | 296 |
| `GlTFImportMesh` | `struct` | 12 | `YamaEngine/DCC/GlTFImporter.cs` | 308 |
| `GlTFImportMaterial` | `struct` | 13 | `YamaEngine/DCC/GlTFImporter.cs` | 324 |
| `GlTFImportNode` | `struct` | 6 | `YamaEngine/DCC/GlTFImporter.cs` | 341 |
| `GlTFImportAnimation` | `struct` | 2 | `YamaEngine/DCC/GlTFImporter.cs` | 351 |
| `GlTFImportChannel` | `struct` | 5 | `YamaEngine/DCC/GlTFImporter.cs` | 357 |
| `GlTFImportSkin` | `struct` | 3 | `YamaEngine/DCC/GlTFImporter.cs` | 366 |
| `GlTFImporter` | `class` | 4 | `YamaEngine/DCC/GlTFImporter.cs` | 377 |
| `GlTFSceneExtensions` | `class` | 5 | `YamaEngine/DCC/GlTFSceneExtensions.cs` | 13 |
| `LiveLinkServer` | `class` | 28 | `YamaEngine/DCC/LiveLinkServer.cs` | 18 |
| `LiveLinkMessage` | `class` | 2 | `YamaEngine/DCC/LiveLinkServer.cs` | 790 |
| `LiveLinkAnimationFrame` | `class` | 5 | `YamaEngine/DCC/LiveLinkServer.cs` | 797 |
| `LiveLinkBoneTransform` | `struct` | 5 | `YamaEngine/DCC/LiveLinkServer.cs` | 812 |
| `TimeSyncResult` | `class` | 5 | `YamaEngine/DCC/LiveLinkServer.cs` | 826 |
| `MayaPythonPlugin` | `class` | 11 | `YamaEngine/DCC/MayaPythonPlugin.cs` | 36 |
