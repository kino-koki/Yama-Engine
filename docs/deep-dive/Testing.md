# 深度说明 · Testing

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 16 |
| 类型声明 | 57 |
| 公开/受保护成员 | 230 |
| 源码行数 | 2618 |
| 命名空间 | 3 |
| 外部 using 命名空间 | 11 |
| 平均成员/类型 | 4.04 |

---

## 结构画像

本组共 57 个类型声明，类型形态分布：`class` 53、`struct` 4。
公开/受保护成员 230 个，平均每个类型 4.04 个。
命名空间分布：`YamaEngine.Testing` 23、`MockEngine` 18、`YamaEngine.Tests` 16。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Testing/EngineTestFramework.cs` | 961 | 34 | 126 |
| `YamaEngine/Testing/RenderTests.cs` | 221 | 1 | 9 |
| `YamaEngine/Testing/RuntimeTests.cs` | 148 | 1 | 9 |
| `YamaEngine/Testing/GameplayTests.cs` | 141 | 3 | 17 |
| `YamaEngine/Testing/AssetTests.cs` | 135 | 1 | 6 |
| `YamaEngine/Testing/AnimationTests.cs` | 124 | 1 | 6 |
| `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 123 | 7 | 23 |
| `YamaEngine/Testing/SceneTests.cs` | 116 | 1 | 5 |
| `YamaEngine/Testing/ModelingTests.cs` | 114 | 1 | 6 |
| `YamaEngine/Testing/BuildTests.cs` | 110 | 1 | 3 |
| `YamaEngine/Testing/EditorTests.cs` | 86 | 1 | 2 |
| `YamaEngine/Testing/MaterialTests.cs` | 86 | 1 | 3 |
| `YamaEngine/Testing/DiagnosticsTests.cs` | 78 | 1 | 2 |
| `YamaEngine/Testing/MathTests.cs` | 70 | 1 | 6 |
| `YamaEngine/Testing/EcsTests.cs` | 62 | 1 | 4 |
| `YamaEngine/Testing/PhysicsTests.cs` | 43 | 1 | 3 |

## 行数最高的十个文件

- `YamaEngine/Testing/EngineTestFramework.cs` — 961 行
- `YamaEngine/Testing/RenderTests.cs` — 221 行
- `YamaEngine/Testing/RuntimeTests.cs` — 148 行
- `YamaEngine/Testing/GameplayTests.cs` — 141 行
- `YamaEngine/Testing/AssetTests.cs` — 135 行
- `YamaEngine/Testing/AnimationTests.cs` — 124 行
- `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` — 123 行
- `YamaEngine/Testing/SceneTests.cs` — 116 行
- `YamaEngine/Testing/ModelingTests.cs` — 114 行
- `YamaEngine/Testing/BuildTests.cs` — 110 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 41 |
| `System.Diagnostics` | 41 |
| `System.Linq` | 41 |
| `System.Text.Json` | 35 |
| `System.Collections` | 34 |
| `System.IO` | 34 |
| `System.Reflection` | 34 |
| `System.Text` | 34 |
| `System.Threading` | 34 |
| `System.Threading.Tasks` | 34 |
| `YamaEngine.MicroCluster` | 34 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Testing.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `AutomationRunFilter` | `class` | 1 | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 8 |
| `AutomationTestResult` | `class` | 4 | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 13 |
| `AutomationRunReport` | `class` | 1 | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 21 |
| `AdvancedAutomationRunner` | `class` | 6 | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 26 |
| `BenchmarkResult` | `class` | 4 | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 71 |
| `BenchmarkReport` | `class` | 1 | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 79 |
| `AdvancedBenchmarkRunner` | `class` | 6 | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 84 |
| `AnimationTests` | `class` | 6 | `YamaEngine/Testing/AnimationTests.cs` | 9 |
| `AssetTests` | `class` | 6 | `YamaEngine/Testing/AssetTests.cs` | 10 |
| `BuildTests` | `class` | 3 | `YamaEngine/Testing/BuildTests.cs` | 10 |
| `DiagnosticsTests` | `class` | 2 | `YamaEngine/Testing/DiagnosticsTests.cs` | 9 |
| `EcsTests` | `class` | 4 | `YamaEngine/Testing/EcsTests.cs` | 10 |
| `EditorTests` | `class` | 2 | `YamaEngine/Testing/EditorTests.cs` | 9 |
| `TestClassAttribute` | `class` | 0 | `YamaEngine/Testing/EngineTestFramework.cs` | 19 |
| `TestMethodAttribute` | `class` | 0 | `YamaEngine/Testing/EngineTestFramework.cs` | 22 |
| `TestAttribute` | `class` | 0 | `YamaEngine/Testing/EngineTestFramework.cs` | 25 |
| `SetupAttribute` | `class` | 0 | `YamaEngine/Testing/EngineTestFramework.cs` | 28 |
| `TeardownAttribute` | `class` | 0 | `YamaEngine/Testing/EngineTestFramework.cs` | 31 |
| `TimeoutAttribute` | `class` | 2 | `YamaEngine/Testing/EngineTestFramework.cs` | 34 |
| `IgnoreAttribute` | `class` | 2 | `YamaEngine/Testing/EngineTestFramework.cs` | 41 |
| `Assert` | `class` | 12 | `YamaEngine/Testing/EngineTestFramework.cs` | 49 |
| `AssertException` | `class` | 1 | `YamaEngine/Testing/EngineTestFramework.cs` | 137 |
| `TestResult` | `class` | 8 | `YamaEngine/Testing/EngineTestFramework.cs` | 144 |
| `TestClassResult` | `class` | 6 | `YamaEngine/Testing/EngineTestFramework.cs` | 156 |
| `TestMethodInfo` | `class` | 8 | `YamaEngine/Testing/EngineTestFramework.cs` | 168 |
| `TestDiscovery` | `class` | 1 | `YamaEngine/Testing/EngineTestFramework.cs` | 180 |
| `TestRunner` | `class` | 5 | `YamaEngine/Testing/EngineTestFramework.cs` | 223 |
| `TestReport` | `class` | 11 | `YamaEngine/Testing/EngineTestFramework.cs` | 337 |
| `EngineTestFixture` | `class` | 6 | `YamaEngine/Testing/EngineTestFramework.cs` | 483 |
| `Vector3` | `struct` | 14 | `YamaEngine/Testing/EngineTestFramework.cs` | 523 |
| `Quaternion` | `struct` | 4 | `YamaEngine/Testing/EngineTestFramework.cs` | 541 |
| `Matrix4x4` | `struct` | 4 | `YamaEngine/Testing/EngineTestFramework.cs` | 554 |
| `Entity` | `class` | 6 | `YamaEngine/Testing/EngineTestFramework.cs` | 590 |
| `ComponentA` | `class` | 0 | `YamaEngine/Testing/EngineTestFramework.cs` | 601 |
| `ComponentB` | `class` | 0 | `YamaEngine/Testing/EngineTestFramework.cs` | 602 |
| `Scene` | `class` | 2 | `YamaEngine/Testing/EngineTestFramework.cs` | 604 |
| `Ray` | `class` | 2 | `YamaEngine/Testing/EngineTestFramework.cs` | 610 |
| `RaycastHit` | `struct` | 3 | `YamaEngine/Testing/EngineTestFramework.cs` | 616 |
| `PhysicsWorld` | `class` | 2 | `YamaEngine/Testing/EngineTestFramework.cs` | 623 |
| `Mesh` | `class` | 4 | `YamaEngine/Testing/EngineTestFramework.cs` | 639 |
| `MeshOperations` | `class` | 2 | `YamaEngine/Testing/EngineTestFramework.cs` | 647 |
| `ECSTest` | `class` | 4 | `YamaEngine/Testing/EngineTestFramework.cs` | 675 |
| `MathTest` | `class` | 6 | `YamaEngine/Testing/EngineTestFramework.cs` | 729 |
| `PhysicsTest` | `class` | 3 | `YamaEngine/Testing/EngineTestFramework.cs` | 791 |
| `SerializationTest` | `class` | 3 | `YamaEngine/Testing/EngineTestFramework.cs` | 826 |
| `MeshTest` | `class` | 4 | `YamaEngine/Testing/EngineTestFramework.cs` | 859 |
| `EngineTestEntry` | `class` | 1 | `YamaEngine/Testing/EngineTestFramework.cs` | 928 |
| `GameplayTests` | `class` | 4 | `YamaEngine/Testing/GameplayTests.cs` | 9 |
| `TrackingActor` | `class` | 6 | `YamaEngine/Testing/GameplayTests.cs` | 116 |
| `TrackingComponent` | `class` | 7 | `YamaEngine/Testing/GameplayTests.cs` | 127 |
| `MaterialTests` | `class` | 3 | `YamaEngine/Testing/MaterialTests.cs` | 9 |
| `MathTests` | `class` | 6 | `YamaEngine/Testing/MathTests.cs` | 10 |
| `ModelingTests` | `class` | 6 | `YamaEngine/Testing/ModelingTests.cs` | 9 |
| `PhysicsTests` | `class` | 3 | `YamaEngine/Testing/PhysicsTests.cs` | 10 |
| `RenderTests` | `class` | 9 | `YamaEngine/Testing/RenderTests.cs` | 10 |
| `RuntimeTests` | `class` | 9 | `YamaEngine/Testing/RuntimeTests.cs` | 9 |
| `SceneTests` | `class` | 5 | `YamaEngine/Testing/SceneTests.cs` | 9 |
