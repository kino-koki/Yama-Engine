# 深度说明 · ci

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 26 |
| 类型声明 | 26 |
| 公开/受保护成员 | 830 |
| 源码行数 | 10596 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 22 |
| 平均成员/类型 | 31.92 |

---

## 结构画像

本组共 26 个类型声明，类型形态分布：`class` 26。
公开/受保护成员 830 个，平均每个类型 31.92 个。
命名空间分布：`YamaEngine.Tests` 26。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 760 | 1 | 75 |
| `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 740 | 1 | 51 |
| `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 696 | 1 | 68 |
| `ci/quarantine-tests/CelGOAPDepthTests.cs` | 647 | 1 | 47 |
| `ci/quarantine-tests/CelEQSDepthTests.cs` | 614 | 1 | 51 |
| `ci/quarantine-tests/MassCrowdDepthTests.cs` | 604 | 1 | 45 |
| `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 573 | 1 | 46 |
| `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 521 | 1 | 51 |
| `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 514 | 1 | 39 |
| `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 494 | 1 | 41 |
| `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 460 | 1 | 31 |
| `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 417 | 1 | 32 |
| `ci/quarantine-tests/CelFSMDepthTests.cs` | 400 | 1 | 30 |
| `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 306 | 1 | 27 |
| `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 305 | 1 | 19 |
| `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 301 | 1 | 24 |
| `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 283 | 1 | 20 |
| `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 273 | 1 | 21 |
| `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 265 | 1 | 22 |
| `ci/quarantine-tests/NpcRuntimeTests.cs` | 260 | 1 | 23 |
| `ci/quarantine-tests/UnityBundleVersionDepthTests.cs` | 251 | 1 | 11 |
| `ci/quarantine-tests/UnityAssetDatabaseDepthTests.cs` | 227 | 1 | 11 |
| `ci/quarantine-tests/RealityCombustionDistributedTests.cs` | 209 | 1 | 8 |
| `ci/quarantine-tests/NpcRuntimeRegression.cs` | 183 | 1 | 14 |
| `ci/quarantine-tests/SimulationBridgeTests.cs` | 164 | 1 | 12 |
| `ci/quarantine-tests/UnityEditorSerializationDepthTests.cs` | 129 | 1 | 11 |

## 行数最高的十个文件

- `ci/quarantine-tests/AudioDSPRealDepthTests.cs` — 760 行
- `ci/quarantine-tests/SmartObjectsDepthTests.cs` — 740 行
- `ci/quarantine-tests/CelStateTreeDepthTests.cs` — 696 行
- `ci/quarantine-tests/CelGOAPDepthTests.cs` — 647 行
- `ci/quarantine-tests/CelEQSDepthTests.cs` — 614 行
- `ci/quarantine-tests/MassCrowdDepthTests.cs` — 604 行
- `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` — 573 行
- `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` — 521 行
- `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` — 514 行
- `ci/quarantine-tests/UnityCinemachineDepthTests.cs` — 494 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `YamaEngine.Tests.TestHelpers` | 25 |
| `System.Numerics` | 15 |
| `System.Collections.Generic` | 12 |
| `YamaEngine.AI` | 11 |
| `System.Linq` | 9 |
| `YamaEngine.NPC.Runtime` | 4 |
| `YamaEngine.GameFramework` | 3 |
| `System.IO` | 3 |
| `YamaEngine.Physics.Reality` | 3 |
| `YamaEngine.ECS` | 2 |
| `YamaEngine.Build` | 2 |
| `YamaEngine.Scripting` | 2 |
| `YamaEngine.Audio` | 1 |
| `System.Text` | 1 |
| `YamaEngine.Physics` | 1 |
| `System.Reflection` | 1 |
| `YamaEngine.Reality` | 1 |
| `YamaEngine.Assets` | 1 |
| `YamaEngine.Sequencer` | 1 |
| `YamaEngine.Rendering` | 1 |
| `System.Collections` | 1 |
| `YamaEngine.Packages` | 1 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EntityComponentSystem` | 9 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/ci.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `AdvancedNavigationDepthTests` | `class` | 32 | `ci/quarantine-tests/AdvancedNavigationDepthTests.cs` | 14 |
| `AudioDSPRealDepthTests` | `class` | 75 | `ci/quarantine-tests/AudioDSPRealDepthTests.cs` | 13 |
| `CelEQSDepthTests` | `class` | 51 | `ci/quarantine-tests/CelEQSDepthTests.cs` | 14 |
| `CelFSMDepthTests` | `class` | 30 | `ci/quarantine-tests/CelFSMDepthTests.cs` | 10 |
| `CelGOAPDepthTests` | `class` | 47 | `ci/quarantine-tests/CelGOAPDepthTests.cs` | 13 |
| `CelStateTreeDepthTests` | `class` | 68 | `ci/quarantine-tests/CelStateTreeDepthTests.cs` | 14 |
| `EnhancedPerceptionDepthTests` | `class` | 46 | `ci/quarantine-tests/EnhancedPerceptionDepthTests.cs` | 15 |
| `LLMIntelligenceDepthTests` | `class` | 51 | `ci/quarantine-tests/LLMIntelligenceDepthTests.cs` | 16 |
| `MassCrowdDepthTests` | `class` | 45 | `ci/quarantine-tests/MassCrowdDepthTests.cs` | 14 |
| `NavMeshBakingRealDepthTests` | `class` | 31 | `ci/quarantine-tests/NavMeshBakingRealDepthTests.cs` | 14 |
| `NavMeshQueryRealDepthTests` | `class` | 39 | `ci/quarantine-tests/NavMeshQueryRealDepthTests.cs` | 15 |
| `NpcRuntimeDeepTests` | `class` | 27 | `ci/quarantine-tests/NpcRuntimeDeepTests.cs` | 10 |
| `NpcRuntimeRegression` | `class` | 14 | `ci/quarantine-tests/NpcRuntimeRegression.cs` | 11 |
| `NpcRuntimeTests` | `class` | 23 | `ci/quarantine-tests/NpcRuntimeTests.cs` | 9 |
| `RealityCombustionDistributedTests` | `class` | 8 | `ci/quarantine-tests/RealityCombustionDistributedTests.cs` | 13 |
| `SimulationBridgeTests` | `class` | 12 | `ci/quarantine-tests/SimulationBridgeTests.cs` | 10 |
| `SmartObjectsDepthTests` | `class` | 51 | `ci/quarantine-tests/SmartObjectsDepthTests.cs` | 15 |
| `UnityAssetDatabaseDepthTests` | `class` | 11 | `ci/quarantine-tests/UnityAssetDatabaseDepthTests.cs` | 11 |
| `UnityBuildPipelineDepthTests` | `class` | 19 | `ci/quarantine-tests/UnityBuildPipelineDepthTests.cs` | 11 |
| `UnityBundleVersionDepthTests` | `class` | 11 | `ci/quarantine-tests/UnityBundleVersionDepthTests.cs` | 11 |
| `UnityCinemachineDepthTests` | `class` | 41 | `ci/quarantine-tests/UnityCinemachineDepthTests.cs` | 15 |
| `UnityColorGradingDepthTests` | `class` | 24 | `ci/quarantine-tests/UnityColorGradingDepthTests.cs` | 12 |
| `UnityCoroutineYieldDepthTests` | `class` | 20 | `ci/quarantine-tests/UnityCoroutineYieldDepthTests.cs` | 12 |
| `UnityEditorSerializationDepthTests` | `class` | 11 | `ci/quarantine-tests/UnityEditorSerializationDepthTests.cs` | 10 |
| `UnityPackageVersionDepthTests` | `class` | 22 | `ci/quarantine-tests/UnityPackageVersionDepthTests.cs` | 10 |
| `UnitySceneManagerDepthTests` | `class` | 21 | `ci/quarantine-tests/UnitySceneManagerDepthTests.cs` | 10 |
