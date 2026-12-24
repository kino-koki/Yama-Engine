# 深度说明 · YamaEngine(root)

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 29 |
| 公开/受保护成员 | 182 |
| 源码行数 | 2502 |
| 命名空间 | 10 |
| 外部 using 命名空间 | 20 |
| 平均成员/类型 | 6.28 |

---

## 结构画像

本组共 29 个类型声明，类型形态分布：`class` 24、`enum` 4、`struct` 1。
公开/受保护成员 182 个，平均每个类型 6.28 个。
命名空间分布：`YamaEngine` 11、`YamaEngine.Rendering` 6、`YamaEngine.Core` 4、`YamaEngine.Diagnostics` 2、`YamaEngine.CodeEditing` 1、`YamaEngine.GameFramework` 1、`YamaEngine.Physics` 1、`YamaEngine.Animation` 1、`YamaEngine.World` 1、`YamaEngine.VFX` 1。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/EngineApplication.cs` | 1831 | 2 | 16 |
| `YamaEngine/EngineSubsystemScaffold.cs` | 448 | 19 | 97 |
| `YamaEngine/EngineCompatTypes.cs` | 223 | 8 | 69 |

## 行数最高的十个文件

- `YamaEngine/EngineApplication.cs` — 1831 行
- `YamaEngine/EngineSubsystemScaffold.cs` — 448 行
- `YamaEngine/EngineCompatTypes.cs` — 223 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Numerics` | 29 |
| `YamaEngine.RHI` | 29 |
| `System.Collections.Generic` | 27 |
| `System.Drawing` | 8 |
| `System.IO` | 2 |
| `System.Linq` | 2 |
| `YamaEngine.Platform` | 2 |
| `YamaEngine.ECS` | 2 |
| `YamaEngine.Input` | 2 |
| `YamaEngine.Assets` | 2 |
| `YamaEngine.Assets.Importers` | 2 |
| `YamaEngine.Modeling` | 2 |
| `YamaEngine.NPC.AiNpc` | 2 |
| `YamaEngine.Gameplay` | 2 |
| `YamaEngine.Scenes` | 2 |
| `YamaEngine.UI` | 2 |
| `YamaEngine.Particles` | 2 |
| `YamaEngine.AI` | 2 |
| `YamaEngine.Network` | 2 |
| `YamaEngine.Audio` | 2 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EngineApplication` | 13 |
| `SceneRendererReal` | 12 |
| `EntityComponentSystem` | 5 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/YamaEngine_root_.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `EngineApplication` | `class` | 0 | `YamaEngine/EngineApplication.cs` | 45 |
| `AppConfig` | `class` | 16 | `YamaEngine/EngineApplication.cs` | 51 |
| `CameraMode` | `enum` | 0 | `YamaEngine/EngineCompatTypes.cs` | 27 |
| `Camera` | `struct` | 20 | `YamaEngine/EngineCompatTypes.cs` | 37 |
| `DemoMeshType` | `enum` | 0 | `YamaEngine/EngineCompatTypes.cs` | 87 |
| `PhysicsRenderTarget` | `class` | 10 | `YamaEngine/EngineCompatTypes.cs` | 98 |
| `BodyDescriptor` | `class` | 25 | `YamaEngine/EngineCompatTypes.cs` | 126 |
| `ColoredSegment` | `class` | 3 | `YamaEngine/EngineCompatTypes.cs` | 166 |
| `CameraManager` | `class` | 4 | `YamaEngine/EngineCompatTypes.cs` | 182 |
| `BuiltinMaterials` | `class` | 7 | `YamaEngine/EngineCompatTypes.cs` | 202 |
| `ShaderStage` | `enum` | 0 | `YamaEngine/EngineSubsystemScaffold.cs` | 25 |
| `ShadingRate` | `enum` | 0 | `YamaEngine/EngineSubsystemScaffold.cs` | 36 |
| `MaterialLibrary` | `class` | 14 | `YamaEngine/EngineSubsystemScaffold.cs` | 47 |
| `Material` | `class` | 8 | `YamaEngine/EngineSubsystemScaffold.cs` | 139 |
| `SceneComponent` | `class` | 6 | `YamaEngine/EngineSubsystemScaffold.cs` | 174 |
| `PhysicsScene` | `class` | 9 | `YamaEngine/EngineSubsystemScaffold.cs` | 193 |
| `BlendSpace` | `class` | 5 | `YamaEngine/EngineSubsystemScaffold.cs` | 219 |
| `TerrainSystem` | `class` | 7 | `YamaEngine/EngineSubsystemScaffold.cs` | 238 |
| `ParticleModuleCoreCore` | `class` | 1 | `YamaEngine/EngineSubsystemScaffold.cs` | 257 |
| `CPUHotSpot` | `class` | 4 | `YamaEngine/EngineSubsystemScaffold.cs` | 268 |
| `LeakSuspect` | `class` | 3 | `YamaEngine/EngineSubsystemScaffold.cs` | 296 |
| `SwapChain` | `class` | 13 | `YamaEngine/EngineSubsystemScaffold.cs` | 332 |
| `PhysicsSystem` | `class` | 4 | `YamaEngine/EngineSubsystemScaffold.cs` | 362 |
| `UISystem` | `class` | 2 | `YamaEngine/EngineSubsystemScaffold.cs` | 373 |
| `GameInstance` | `class` | 2 | `YamaEngine/EngineSubsystemScaffold.cs` | 382 |
| `RenderResource` | `class` | 2 | `YamaEngine/EngineSubsystemScaffold.cs` | 394 |
| `ProbeFieldHardwareRayTracer` | `class` | 3 | `YamaEngine/EngineSubsystemScaffold.cs` | 403 |
| `ProbeFieldVoxelSystem` | `class` | 4 | `YamaEngine/EngineSubsystemScaffold.cs` | 415 |
| `ProbeFieldIntegration` | `class` | 10 | `YamaEngine/EngineSubsystemScaffold.cs` | 426 |
