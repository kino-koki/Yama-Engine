# 类型索引 · `YamaEngine.NPC.Runtime`

> 命名空间 YamaEngine.NPC.Runtime 下的全部类型声明，按源文件顺序排列。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 类型声明 | 50 |
| 公开/受保护成员 | 354 |
| 涉及源文件 | 11 |

---

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `NpcCharacterHost` | `class` | 8 | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 13 |
| `NpcBrainExecutor` | `class` | 5 | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 64 |
| `NpcRuntimeLlmAdapter` | `class` | 2 | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 105 |
| `NpcRuntimeBridge` | `class` | 1 | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 118 |
| `NpcRtBelief` | `class` | 10 | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 11 |
| `NpcRtBeliefStore` | `class` | 13 | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 30 |
| `NpcRtScope` | `enum` | 0 | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 11 |
| `NpcRtFact` | `struct` | 5 | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 13 |
| `NpcRuntimeBlackboard` | `class` | 17 | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 23 |
| `NpcRtMemoryRecord` | `class` | 16 | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 9 |
| `NpcRtMemoryStore` | `class` | 9 | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 29 |
| `NpcRtSocialEdge` | `class` | 4 | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 185 |
| `NpcRtSocialGraph` | `class` | 11 | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 193 |
| `NpcRtCandidate` | `class` | 5 | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 291 |
| `NpcRtMotivationArbiter` | `class` | 6 | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 300 |
| `NpcRtPhase` | `enum` | 0 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 11 |
| `NpcRtLod` | `enum` | 0 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 12 |
| `NpcRtNeed` | `enum` | 0 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 13 |
| `NpcRtMemoryKind` | `enum` | 0 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 14 |
| `NpcRtIntentNames` | `class` | 11 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 17 |
| `NpcRtRandom` | `class` | 8 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 34 |
| `NpcRtStateBag` | `class` | 18 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 55 |
| `INpcRtStateful` | `interface` | 0 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 104 |
| `NpcRtActor` | `class` | 19 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 111 |
| `NpcRtPercept` | `struct` | 7 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 164 |
| `NpcRtCommand` | `class` | 9 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 178 |
| `NpcRtArbitration` | `struct` | 5 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 192 |
| `NpcRtBudget` | `class` | 8 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 202 |
| `INpcRtHost` | `interface` | 0 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 215 |
| `INpcRtExecutor` | `interface` | 0 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 225 |
| `INpcRtLlmPort` | `interface` | 0 | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 233 |
| `NpcRtStarvationReport` | `class` | 7 | `YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs` | 9 |
| `NpcRtFairScheduler` | `class` | 4 | `YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs` | 23 |
| `NpcRtGuardResult` | `class` | 8 | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 13 |
| `NpcRuntimeGuard` | `class` | 11 | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 25 |
| `INpcRtPathSource` | `interface` | 0 | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 11 |
| `NpcRtStraightPathSource` | `class` | 2 | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 17 |
| `NpcRtWaypointPlanner` | `class` | 15 | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 29 |
| `NpcRtWaypointExecutor` | `class` | 6 | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 139 |
| `NpcRtRingLog` | `class` | 10 | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 11 |
| `NpcRtConflictResolver` | `class` | 4 | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 90 |
| `NpcRtScaleReport` | `class` | 7 | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 124 |
| `NpcRtScaleProbe` | `class` | 1 | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 138 |
| `NpcRuntimeWorld` | `class` | 34 | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 10 |
| `NpcHeatRequest` | `struct` | 4 | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 15 |
| `SimulationBridgeStats` | `class` | 8 | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 24 |
| `ConservationGate` | `class` | 6 | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 40 |
| `SimulationCoordinator` | `class` | 23 | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 60 |
| `SimulationChaos` | `class` | 0 | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 253 |
| `ChaosReport` | `class` | 7 | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 255 |
