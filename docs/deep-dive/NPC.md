# 深度说明 · NPC

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 25 |
| 类型声明 | 118 |
| 公开/受保护成员 | 701 |
| 源码行数 | 6339 |
| 命名空间 | 3 |
| 外部 using 命名空间 | 22 |
| 平均成员/类型 | 5.94 |

---

## 结构画像

本组共 118 个类型声明，类型形态分布：`class` 89、`enum` 14、`struct` 8、`interface` 7。
公开/受保护成员 701 个，平均每个类型 5.94 个。
命名空间分布：`YamaEngine.NPC.Runtime` 50、`YamaEngine.NPC` 38、`YamaEngine.NPC.AiNpc` 30。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/NPC/NpcBrain.cs` | 895 | 15 | 64 |
| `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 700 | 3 | 40 |
| `YamaEngine/NPC/NpcSystem.cs` | 567 | 15 | 90 |
| `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 375 | 6 | 51 |
| `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 363 | 1 | 34 |
| `YamaEngine/NPC/AiNpc/AiNpcMotionPostProcessor.cs` | 305 | 1 | 4 |
| `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 302 | 6 | 48 |
| `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 296 | 3 | 22 |
| `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs` | 237 | 2 | 11 |
| `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 236 | 16 | 85 |
| `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 194 | 2 | 19 |
| `YamaEngine/NPC/NpcDecisionSystem.cs` | 192 | 1 | 13 |
| `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 176 | 4 | 23 |
| `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 167 | 4 | 22 |
| `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 165 | 2 | 23 |
| `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 158 | 5 | 44 |
| `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 142 | 4 | 16 |
| `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 140 | 3 | 22 |
| `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 131 | 2 | 15 |
| `YamaEngine/NPC/AiNpc/KimodoMotionClient.cs` | 123 | 3 | 9 |
| `YamaEngine/NPC/NpcBrainWiring.cs` | 114 | 5 | 14 |
| `YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs` | 101 | 7 | 2 |
| `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs` | 98 | 5 | 9 |
| `YamaEngine/NPC/AiNpc/AiNpcRuntime.cs` | 87 | 1 | 10 |
| `YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs` | 75 | 2 | 11 |

## 行数最高的十个文件

- `YamaEngine/NPC/NpcBrain.cs` — 895 行
- `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` — 700 行
- `YamaEngine/NPC/NpcSystem.cs` — 567 行
- `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` — 375 行
- `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` — 363 行
- `YamaEngine/NPC/AiNpc/AiNpcMotionPostProcessor.cs` — 305 行
- `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` — 302 行
- `YamaEngine/NPC/AiNpc/MossLiveClient.cs` — 296 行
- `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs` — 237 行
- `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` — 236 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Numerics` | 81 |
| `System.Text` | 44 |
| `YamaEngine.AI` | 40 |
| `System.Text.Json` | 35 |
| `System.Collections.Generic` | 27 |
| `System.Text.Json.Serialization` | 27 |
| `System.Globalization` | 21 |
| `System.Threading` | 11 |
| `System.Threading.Tasks` | 11 |
| `System.Collections.Concurrent` | 7 |
| `YamaEngine.Animation` | 7 |
| `YamaEngine.Physics.Reality` | 6 |
| `System.IO` | 5 |
| `YamaEngine.Assets` | 4 |
| `System.Diagnostics` | 4 |
| `System.Net.Http` | 3 |
| `System.Net.Http.Json` | 3 |
| `System.Net.WebSockets` | 3 |
| `YamaEngine.Physics.Real` | 2 |
| `YamaEngine.Rendering` | 2 |
| `YamaEngine.Animation.FootIK` | 1 |
| `YamaEngine.ECS` | 1 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/NPC.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `AiNpcState` | `enum` | 0 | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 13 |
| `AiNpcAudioChunk` | `class` | 5 | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 23 |
| `AiNpcAgent` | `class` | 35 | `YamaEngine/NPC/AiNpc/AiNpcAgent.cs` | 41 |
| `AiNpcConfig` | `class` | 8 | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 11 |
| `KimodoConfig` | `class` | 11 | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 80 |
| `MossLiveConfig` | `class` | 9 | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 100 |
| `LipSyncConfig` | `class` | 2 | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 114 |
| `AiNpcRigConfig` | `class` | 14 | `YamaEngine/NPC/AiNpc/AiNpcConfig.cs` | 125 |
| `AiNpcMotionPostProcessor` | `class` | 4 | `YamaEngine/NPC/AiNpc/AiNpcMotionPostProcessor.cs` | 26 |
| `AiNpcRuntime` | `class` | 10 | `YamaEngine/NPC/AiNpc/AiNpcRuntime.cs` | 14 |
| `IKimodoMotionSource` | `interface` | 0 | `YamaEngine/NPC/AiNpc/KimodoMotionClient.cs` | 13 |
| `KimodoIntegrationException` | `class` | 3 | `YamaEngine/NPC/AiNpc/KimodoMotionClient.cs` | 19 |
| `KimodoMotionClient` | `class` | 6 | `YamaEngine/NPC/AiNpc/KimodoMotionClient.cs` | 37 |
| `KimodoConvertedMotion` | `class` | 8 | `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs` | 10 |
| `KimodoMotionConverter` | `class` | 3 | `YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs` | 32 |
| `KimodoGenerateRequest` | `class` | 0 | `YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs` | 12 |
| `KimodoConstraint` | `class` | 0 | `YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs` | 30 |
| `KimodoHealthResponse` | `class` | 0 | `YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs` | 46 |
| `KimodoMotionResponse` | `class` | 1 | `YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs` | 59 |
| `KimodoSkeletonDef` | `class` | 0 | `YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs` | 79 |
| `KimodoJointDef` | `class` | 0 | `YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs` | 85 |
| `KimodoJson` | `class` | 1 | `YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs` | 94 |
| `IMossLiveTransport` | `interface` | 0 | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 13 |
| `WebSocketMossTransport` | `class` | 6 | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 23 |
| `MossLiveClient` | `class` | 16 | `YamaEngine/NPC/AiNpc/MossLiveClient.cs` | 88 |
| `MossLiveProtocol` | `class` | 1 | `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs` | 11 |
| `MossServerEvent` | `class` | 1 | `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs` | 17 |
| `MossClientMessage` | `class` | 0 | `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs` | 56 |
| `MossSessionInfo` | `class` | 7 | `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs` | 77 |
| `MossConnectionState` | `enum` | 0 | `YamaEngine/NPC/AiNpc/MossLiveProtocol.cs` | 92 |
| `NpcIntentKind` | `enum` | 0 | `YamaEngine/NPC/NpcBrain.cs` | 35 |
| `NpcIntent` | `class` | 1 | `YamaEngine/NPC/NpcBrain.cs` | 41 |
| `NpcNeedType` | `enum` | 0 | `YamaEngine/NPC/NpcBrain.cs` | 62 |
| `NpcNeeds` | `class` | 7 | `YamaEngine/NPC/NpcBrain.cs` | 77 |
| `NpcBrain` | `class` | 15 | `YamaEngine/NPC/NpcBrain.cs` | 180 |
| `NpcQuestKind` | `enum` | 0 | `YamaEngine/NPC/NpcBrain.cs` | 438 |
| `NpcQuestState` | `enum` | 0 | `YamaEngine/NPC/NpcBrain.cs` | 439 |
| `NpcQuest` | `class` | 14 | `YamaEngine/NPC/NpcBrain.cs` | 442 |
| `NpcQuestSystem` | `class` | 6 | `YamaEngine/NPC/NpcBrain.cs` | 475 |
| `NpcSocialEvent` | `struct` | 5 | `YamaEngine/NPC/NpcBrain.cs` | 509 |
| `NpcSocialSimulation` | `class` | 6 | `YamaEngine/NPC/NpcBrain.cs` | 525 |
| `NpcDialogueResult` | `class` | 3 | `YamaEngine/NPC/NpcBrain.cs` | 628 |
| `NpcToNpcConversation` | `class` | 4 | `YamaEngine/NPC/NpcBrain.cs` | 640 |
| `NpcActivityKindExtension` | `class` | 1 | `YamaEngine/NPC/NpcBrain.cs` | 758 |
| `NpcRoutineGenerator` | `class` | 2 | `YamaEngine/NPC/NpcBrain.cs` | 780 |
| `NpcBrainKeys` | `class` | 7 | `YamaEngine/NPC/NpcBrainWiring.cs` | 22 |
| `NpcBrainResolver` | `class` | 1 | `YamaEngine/NPC/NpcBrainWiring.cs` | 34 |
| `BTService_NpcBrain` | `class` | 2 | `YamaEngine/NPC/NpcBrainWiring.cs` | 44 |
| `BTTask_NpcIntent` | `class` | 2 | `YamaEngine/NPC/NpcBrainWiring.cs` | 67 |
| `StateTreeTask_NpcIntent` | `class` | 2 | `YamaEngine/NPC/NpcBrainWiring.cs` | 94 |
| `NpcDecisionSystem` | `class` | 13 | `YamaEngine/NPC/NpcDecisionSystem.cs` | 30 |
| `NpcPersonality` | `struct` | 9 | `YamaEngine/NPC/NpcSystem.cs` | 29 |
| `NpcEmotionType` | `enum` | 0 | `YamaEngine/NPC/NpcSystem.cs` | 77 |
| `NpcEmotionState` | `class` | 7 | `YamaEngine/NPC/NpcSystem.cs` | 83 |
| `NpcMemoryKind` | `enum` | 0 | `YamaEngine/NPC/NpcSystem.cs` | 135 |
| `NpcMemoryEntry` | `class` | 7 | `YamaEngine/NPC/NpcSystem.cs` | 138 |
| `NpcMemory` | `class` | 6 | `YamaEngine/NPC/NpcSystem.cs` | 151 |
| `NpcRelationship` | `class` | 8 | `YamaEngine/NPC/NpcSystem.cs` | 212 |
| `NpcActivityKind` | `enum` | 0 | `YamaEngine/NPC/NpcSystem.cs` | 243 |
| `NpcScheduleActivity` | `struct` | 4 | `YamaEngine/NPC/NpcSystem.cs` | 246 |
| `NpcSchedule` | `class` | 4 | `YamaEngine/NPC/NpcSystem.cs` | 262 |
| `NpcDialogue` | `class` | 8 | `YamaEngine/NPC/NpcSystem.cs` | 305 |
| `NpcCharacter` | `class` | 15 | `YamaEngine/NPC/NpcSystem.cs` | 373 |
| `NpcWorld` | `class` | 7 | `YamaEngine/NPC/NpcSystem.cs` | 435 |
| `NpcPerceivedEntity` | `class` | 7 | `YamaEngine/NPC/NpcSystem.cs` | 470 |
| `NpcPerception` | `class` | 8 | `YamaEngine/NPC/NpcSystem.cs` | 488 |
| `ExplosionEvent` | `struct` | 4 | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 25 |
| `PhysicsEmotionCrowdBridge` | `class` | 11 | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 43 |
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
