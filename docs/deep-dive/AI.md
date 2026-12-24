# 深度说明 · AI

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 34 |
| 类型声明 | 595 |
| 公开/受保护成员 | 4034 |
| 源码行数 | 40083 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 17 |
| 平均成员/类型 | 6.78 |

---

## 结构画像

本组共 595 个类型声明，类型形态分布：`class` 464、`enum` 69、`struct` 52、`interface` 10。
公开/受保护成员 4034 个，平均每个类型 6.78 个。
命名空间分布：`YamaEngine.AI` 595。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/AI/NavMeshBakingReal.cs` | 2243 | 16 | 167 |
| `YamaEngine/AI/AdvancedNavigationSystem.cs` | 2073 | 15 | 178 |
| `YamaEngine/AI/NavMeshQueryReal.cs` | 2066 | 20 | 153 |
| `YamaEngine/AI/ZoneGraphSystem.cs` | 2050 | 17 | 153 |
| `YamaEngine/AI/BehaviorTreeSystem.cs` | 2038 | 60 | 297 |
| `YamaEngine/AI/StateTreeSystem.cs` | 2037 | 31 | 188 |
| `YamaEngine/AI/MassCrowdSystem.cs` | 1797 | 28 | 165 |
| `YamaEngine/AI/NavMeshGenerator.cs` | 1715 | 8 | 79 |
| `YamaEngine/AI/NavigationSystem.cs` | 1670 | 15 | 155 |
| `YamaEngine/AI/SmartObjectsSystem.cs` | 1578 | 20 | 131 |
| `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1436 | 32 | 157 |
| `YamaEngine/AI/CrowdSimulationReal.cs` | 1290 | 10 | 135 |
| `YamaEngine/AI/NavMeshBaker.cs` | 1279 | 12 | 69 |
| `YamaEngine/AI/PathfindingSystem.cs` | 1278 | 14 | 78 |
| `YamaEngine/AI/AIControllerSystem.cs` | 1244 | 18 | 155 |
| `YamaEngine/AI/BehaviorTreeV2.cs` | 1197 | 27 | 153 |
| `YamaEngine/AI/AIPerceptionSystem.cs` | 1046 | 17 | 123 |
| `YamaEngine/AI/EnvironmentQuerySystem.cs` | 894 | 25 | 137 |
| `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 894 | 17 | 114 |
| `YamaEngine/AI/PerceptionSystem.cs` | 894 | 19 | 136 |
| `YamaEngine/AI/SteeringSystem.cs` | 869 | 22 | 114 |
| `YamaEngine/AI/CrowdSimulationSystem.cs` | 857 | 11 | 77 |
| `YamaEngine/AI/GOAPPlanner.cs` | 842 | 12 | 112 |
| `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 809 | 23 | 133 |
| `YamaEngine/AI/SpatialReasoningSystem.cs` | 765 | 16 | 82 |
| `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 739 | 16 | 105 |
| `YamaEngine/AI/FiniteStateMachineSystem.cs` | 720 | 6 | 84 |
| `YamaEngine/AI/TacticalAnalysisSystem.cs` | 716 | 16 | 86 |
| `YamaEngine/AI/UtilityAISystem.cs` | 710 | 12 | 98 |
| `YamaEngine/AI/PathSmoother.cs` | 706 | 6 | 39 |
| `YamaEngine/AI/FormationSystem.cs` | 699 | 10 | 47 |
| `YamaEngine/AI/NavigationMeshSystem.cs` | 689 | 13 | 94 |
| `YamaEngine/AI/BehaviorTreeBuilder.cs` | 174 | 10 | 33 |
| `YamaEngine/AI/LLMConfigFactory.cs` | 69 | 1 | 7 |

## 行数最高的十个文件

- `YamaEngine/AI/NavMeshBakingReal.cs` — 2243 行
- `YamaEngine/AI/AdvancedNavigationSystem.cs` — 2073 行
- `YamaEngine/AI/NavMeshQueryReal.cs` — 2066 行
- `YamaEngine/AI/ZoneGraphSystem.cs` — 2050 行
- `YamaEngine/AI/BehaviorTreeSystem.cs` — 2038 行
- `YamaEngine/AI/StateTreeSystem.cs` — 2037 行
- `YamaEngine/AI/MassCrowdSystem.cs` — 1797 行
- `YamaEngine/AI/NavMeshGenerator.cs` — 1715 行
- `YamaEngine/AI/NavigationSystem.cs` — 1670 行
- `YamaEngine/AI/SmartObjectsSystem.cs` — 1578 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 584 |
| `System.Numerics` | 528 |
| `YamaEngine.ECS` | 153 |
| `System.Linq` | 148 |
| `YamaEngine.Physics` | 131 |
| `System.Text` | 78 |
| `System.Globalization` | 32 |
| `System.IO` | 32 |
| `System.Net.Http` | 32 |
| `System.Net.Http.Headers` | 32 |
| `System.Text.Json` | 32 |
| `System.Threading` | 32 |
| `System.Threading.Tasks` | 32 |
| `YamaEngine.GameFramework` | 23 |
| `System.Diagnostics` | 16 |
| `YamaEngine.Rendering` | 13 |
| `YamaEngine.Modeling` | 12 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EntityComponentSystem` | 24 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/AI.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `AIStateType` | `enum` | 0 | `YamaEngine/AI/AIControllerSystem.cs` | 34 |
| `AIState` | `class` | 12 | `YamaEngine/AI/AIControllerSystem.cs` | 57 |
| `AIStateTransition` | `class` | 9 | `YamaEngine/AI/AIControllerSystem.cs` | 102 |
| `AIAction` | `class` | 12 | `YamaEngine/AI/AIControllerSystem.cs` | 150 |
| `AIAction_Patrol` | `class` | 6 | `YamaEngine/AI/AIControllerSystem.cs` | 188 |
| `AIAction_Chase` | `class` | 8 | `YamaEngine/AI/AIControllerSystem.cs` | 229 |
| `AIAction_Attack` | `class` | 7 | `YamaEngine/AI/AIControllerSystem.cs` | 281 |
| `AIAction_Flee` | `class` | 8 | `YamaEngine/AI/AIControllerSystem.cs` | 332 |
| `AIAction_Search` | `class` | 7 | `YamaEngine/AI/AIControllerSystem.cs` | 382 |
| `AIAction_UseCover` | `class` | 6 | `YamaEngine/AI/AIControllerSystem.cs` | 420 |
| `AIAction_Heal` | `class` | 7 | `YamaEngine/AI/AIControllerSystem.cs` | 456 |
| `AIAction_Rally` | `class` | 6 | `YamaEngine/AI/AIControllerSystem.cs` | 497 |
| `AIDecisionMaker` | `class` | 9 | `YamaEngine/AI/AIControllerSystem.cs` | 539 |
| `AIMemory` | `class` | 17 | `YamaEngine/AI/AIControllerSystem.cs` | 640 |
| `AICommunication` | `class` | 0 | `YamaEngine/AI/AIControllerSystem.cs` | 786 |
| `MessageType` | `enum` | 0 | `YamaEngine/AI/AIControllerSystem.cs` | 788 |
| `AIMessage` | `class` | 15 | `YamaEngine/AI/AIControllerSystem.cs` | 803 |
| `AIController` | `class` | 26 | `YamaEngine/AI/AIControllerSystem.cs` | 915 |
| `AIPerceptionState` | `enum` | 0 | `YamaEngine/AI/AIPerceptionSystem.cs` | 34 |
| `AIPerceptionEventType` | `enum` | 0 | `YamaEngine/AI/AIPerceptionSystem.cs` | 44 |
| `AISenseType` | `enum` | 0 | `YamaEngine/AI/AIPerceptionSystem.cs` | 55 |
| `AITeamId` | `enum` | 0 | `YamaEngine/AI/AIPerceptionSystem.cs` | 68 |
| `AIStimulus` | `class` | 12 | `YamaEngine/AI/AIPerceptionSystem.cs` | 84 |
| `AIPerceptionEvent` | `class` | 6 | `YamaEngine/AI/AIPerceptionSystem.cs` | 138 |
| `AISenseConfig` | `class` | 7 | `YamaEngine/AI/AIPerceptionSystem.cs` | 164 |
| `AIPerceptionConfig` | `class` | 5 | `YamaEngine/AI/AIPerceptionSystem.cs` | 178 |
| `AISense` | `class` | 8 | `YamaEngine/AI/AIPerceptionSystem.cs` | 213 |
| `AISense_Sight` | `class` | 14 | `YamaEngine/AI/AIPerceptionSystem.cs` | 244 |
| `AISense_Hearing` | `class` | 11 | `YamaEngine/AI/AIPerceptionSystem.cs` | 388 |
| `AISense_Damage` | `class` | 7 | `YamaEngine/AI/AIPerceptionSystem.cs` | 484 |
| `AISense_Touch` | `class` | 6 | `YamaEngine/AI/AIPerceptionSystem.cs` | 558 |
| `AISense_Prediction` | `class` | 9 | `YamaEngine/AI/AIPerceptionSystem.cs` | 615 |
| `AIPerceptionComponent` | `class` | 25 | `YamaEngine/AI/AIPerceptionSystem.cs` | 697 |
| `AITeamPerception` | `class` | 6 | `YamaEngine/AI/AIPerceptionSystem.cs` | 937 |
| `AIPerceptionDebug` | `class` | 7 | `YamaEngine/AI/AIPerceptionSystem.cs` | 1012 |
| `AdvancedNavMeshConfig` | `class` | 16 | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 51 |
| `SpanRegion` | `enum` | 0 | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 99 |
| `CompactHeightfield` | `class` | 26 | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 121 |
| `DetailedMesh` | `class` | 4 | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 220 |
| `NavMeshTile` | `class` | 23 | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 241 |
| `TileBvhNode` | `class` | 6 | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 355 |
| `NavMeshLinkType` | `enum` | 0 | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 376 |
| `NavMeshLink` | `class` | 13 | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 394 |
| `NavMeshModifier` | `class` | 10 | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 454 |
| `NavMeshTileCache` | `class` | 12 | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 510 |
| `AdvancedNavMeshGenerator` | `class` | 4 | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 667 |
| `AdvancedPathSmoother` | `class` | 4 | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1245 |
| `DynamicNavMesh` | `class` | 15 | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1413 |
| `AdvancedCrowdManager` | `class` | 13 | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1620 |
| `AdvancedNavigationSystem` | `class` | 32 | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1859 |
| `BehaviorTreeBuilder` | `class` | 13 | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 3 |
| `BehaviorStatus` | `enum` | 0 | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 81 |
| `BehaviorNode` | `class` | 3 | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 83 |
| `ActionNode` | `class` | 2 | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 90 |
| `ConditionNode` | `class` | 2 | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 97 |
| `CompositeNode` | `class` | 2 | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 104 |
| `SelectorNode` | `class` | 3 | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 110 |
| `SequenceNode` | `class` | 3 | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 128 |
| `ParallelNode` | `class` | 2 | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 146 |
| `DecoratorNode` | `class` | 3 | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 166 |
| `BTNodeState` | `enum` | 0 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 44 |
| `BTAbortCondition` | `enum` | 0 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 61 |
| `BTParallelMode` | `enum` | 0 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 72 |
| `BlackboardKeyType` | `enum` | 0 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 81 |
| `BTBlackboardKeyDef` | `class` | 7 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 103 |
| `BlackboardKeySelector` | `class` | 6 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 123 |
| `BTBlackboardDefinition` | `class` | 7 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 152 |
| `Blackboard` | `class` | 27 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 206 |
| `BTBlackboard` | `class` | 0 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 454 |
| `BlackboardComponent` | `class` | 11 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 466 |
| `BTNodeContext` | `class` | 7 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 533 |
| `BTNode` | `class` | 19 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 551 |
| `BTComposite` | `class` | 5 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 660 |
| `BTSimpleParallel` | `class` | 2 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 694 |
| `BTConditionalBranch` | `class` | 3 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 728 |
| `BTForLoop` | `class` | 6 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 758 |
| `BTWhileLoop` | `class` | 4 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 816 |
| `BTSwitch` | `class` | 4 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 861 |
| `BTWeightedSelector` | `class` | 4 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 895 |
| `BTDecorator` | `class` | 8 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 952 |
| `LoopDecorator` | `class` | 5 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 991 |
| `TimeLimit` | `class` | 6 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1015 |
| `Cooldown` | `class` | 5 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1039 |
| `ForceSuccess` | `class` | 2 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1067 |
| `ForceFailure` | `class` | 2 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1074 |
| `KeepRunning` | `class` | 3 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1081 |
| `UntilFail` | `class` | 2 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1097 |
| `Repeat` | `class` | 4 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1110 |
| `BTDecoratorInverter` | `class` | 2 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1133 |
| `BTService` | `class` | 7 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1152 |
| `BTService_UpdateBlackboard` | `class` | 4 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1189 |
| `BTService_Default` | `class` | 3 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1205 |
| `BTService_Custom` | `class` | 7 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1218 |
| `BTTaskV1` | `class` | 2 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1249 |
| `BTTask_MoveTo` | `class` | 5 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1261 |
| `BTTask_Wait` | `class` | 6 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1286 |
| `BTTask_PlayAnim` | `class` | 6 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1322 |
| `BTTask_WaitBlackboardTime` | `class` | 5 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1356 |
| `BTTask_SetBlackboardValue` | `class` | 5 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1386 |
| `BTTask_ClearBlackboardValue` | `class` | 3 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1409 |
| `BTTask_TurnTo` | `class` | 5 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1427 |
| `BTTask_RunBehaviorTree` | `class` | 5 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1448 |
| `BTTask_ActorAction` | `class` | 5 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1481 |
| `BTTask_SpawnActor` | `class` | 4 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1499 |
| `BTTask_RandomSelector` | `class` | 3 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1519 |
| `BTTask_Log` | `class` | 4 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1537 |
| `IAIMovable` | `interface` | 0 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1558 |
| `IAIAnimated` | `interface` | 0 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1564 |
| `IAIAttackable` | `interface` | 0 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1570 |
| `IAITurnable` | `interface` | 0 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1575 |
| `BehaviorTree` | `class` | 11 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1587 |
| `BTTree` | `class` | 1 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1639 |
| `BehaviorTreeInstance` | `class` | 16 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1651 |
| `BTInstance` | `class` | 0 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1728 |
| `BehaviorTreeManager` | `class` | 17 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1741 |
| `BTInstancePool` | `class` | 6 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1885 |
| `BTVisualNode` | `class` | 4 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1940 |
| `BTVisualConnection` | `class` | 2 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1948 |
| `BTVisualGraph` | `class` | 3 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1954 |
| `BTDebugger` | `class` | 7 | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1993 |
| `BTNodeStatus` | `enum` | 0 | `YamaEngine/AI/BehaviorTreeV2.cs` | 29 |
| `BlackboardEntry` | `class` | 9 | `YamaEngine/AI/BehaviorTreeV2.cs` | 56 |
| `BTNodeV2` | `class` | 12 | `YamaEngine/AI/BehaviorTreeV2.cs` | 111 |
| `BTDecoratorV2` | `class` | 4 | `YamaEngine/AI/BehaviorTreeV2.cs` | 160 |
| `BTSequence` | `class` | 4 | `YamaEngine/AI/BehaviorTreeV2.cs` | 185 |
| `BTSelector` | `class` | 4 | `YamaEngine/AI/BehaviorTreeV2.cs` | 239 |
| `BTParallelPolicy` | `enum` | 0 | `YamaEngine/AI/BehaviorTreeV2.cs` | 295 |
| `BTParallel` | `class` | 5 | `YamaEngine/AI/BehaviorTreeV2.cs` | 304 |
| `BTRandomSelector` | `class` | 4 | `YamaEngine/AI/BehaviorTreeV2.cs` | 337 |
| `BTWeightedRandomSelector` | `class` | 4 | `YamaEngine/AI/BehaviorTreeV2.cs` | 393 |
| `BTCondition` | `class` | 4 | `YamaEngine/AI/BehaviorTreeV2.cs` | 445 |
| `BTInverter` | `class` | 2 | `YamaEngine/AI/BehaviorTreeV2.cs` | 472 |
| `BTRepeater` | `class` | 5 | `YamaEngine/AI/BehaviorTreeV2.cs` | 490 |
| `BTTimeout` | `class` | 4 | `YamaEngine/AI/BehaviorTreeV2.cs` | 533 |
| `BTCoolDown` | `class` | 4 | `YamaEngine/AI/BehaviorTreeV2.cs` | 564 |
| `BTBlackboardCheck` | `class` | 4 | `YamaEngine/AI/BehaviorTreeV2.cs` | 593 |
| `ComparisonOp` | `enum` | 2 | `YamaEngine/AI/BehaviorTreeV2.cs` | 600 |
| `BTUntilSuccess` | `class` | 4 | `YamaEngine/AI/BehaviorTreeV2.cs` | 651 |
| `BTNoOp` | `class` | 2 | `YamaEngine/AI/BehaviorTreeV2.cs` | 695 |
| `BTWait` | `class` | 4 | `YamaEngine/AI/BehaviorTreeV2.cs` | 706 |
| `BTWaitForCondition` | `class` | 5 | `YamaEngine/AI/BehaviorTreeV2.cs` | 730 |
| `BTTask` | `class` | 3 | `YamaEngine/AI/BehaviorTreeV2.cs` | 766 |
| `BTMoveTo` | `class` | 6 | `YamaEngine/AI/BehaviorTreeV2.cs` | 791 |
| `BTPlayAnimation` | `class` | 5 | `YamaEngine/AI/BehaviorTreeV2.cs` | 834 |
| `BTContext` | `class` | 19 | `YamaEngine/AI/BehaviorTreeV2.cs` | 879 |
| `BehaviorTreeV2` | `class` | 13 | `YamaEngine/AI/BehaviorTreeV2.cs` | 917 |
| `BTBuilder` | `class` | 21 | `YamaEngine/AI/BehaviorTreeV2.cs` | 1011 |
| `ORCAPlane` | `struct` | 5 | `YamaEngine/AI/CrowdSimulationReal.cs` | 32 |
| `RVOAgent` | `class` | 24 | `YamaEngine/AI/CrowdSimulationReal.cs` | 55 |
| `RVOObstacle` | `class` | 12 | `YamaEngine/AI/CrowdSimulationReal.cs` | 137 |
| `RVOSimulator` | `class` | 30 | `YamaEngine/AI/CrowdSimulationReal.cs` | 176 |
| `KaptchaAgent` | `class` | 7 | `YamaEngine/AI/CrowdSimulationReal.cs` | 749 |
| `FormationType` | `enum` | 0 | `YamaEngine/AI/CrowdSimulationReal.cs` | 821 |
| `FormationSlot` | `class` | 14 | `YamaEngine/AI/CrowdSimulationReal.cs` | 848 |
| `Formation` | `class` | 24 | `YamaEngine/AI/CrowdSimulationReal.cs` | 885 |
| `LeaderAgent` | `class` | 11 | `YamaEngine/AI/CrowdSimulationReal.cs` | 1166 |
| `FollowerAgent` | `class` | 8 | `YamaEngine/AI/CrowdSimulationReal.cs` | 1245 |
| `CrowdAgentParams` | `struct` | 13 | `YamaEngine/AI/CrowdSimulationSystem.cs` | 33 |
| `CrowdObstacle` | `struct` | 3 | `YamaEngine/AI/CrowdSimulationSystem.cs` | 70 |
| `AgentGroup` | `class` | 6 | `YamaEngine/AI/CrowdSimulationSystem.cs` | 78 |
| `VelocityObstacle` | `struct` | 7 | `YamaEngine/AI/CrowdSimulationSystem.cs` | 96 |
| `ORCASolver` | `class` | 4 | `YamaEngine/AI/CrowdSimulationSystem.cs` | 127 |
| `CrowdSimulationSystem` | `class` | 24 | `YamaEngine/AI/CrowdSimulationSystem.cs` | 372 |
| `CrowdStats` | `struct` | 7 | `YamaEngine/AI/CrowdSimulationSystem.cs` | 716 |
| `CrowdSceneGenerator` | `class` | 3 | `YamaEngine/AI/CrowdSimulationSystem.cs` | 734 |
| `CrowdDebugData` | `class` | 7 | `YamaEngine/AI/CrowdSimulationSystem.cs` | 795 |
| `CrowdDebugger` | `class` | 1 | `YamaEngine/AI/CrowdSimulationSystem.cs` | 816 |
| `SpatialHashGridCrowdExtensions` | `class` | 2 | `YamaEngine/AI/CrowdSimulationSystem.cs` | 836 |
| `EnhancedSenseChannel` | `enum` | 0 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 29 |
| `EnhancedPerceptionEvent` | `enum` | 0 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 40 |
| `EnhancedPerceptionTarget` | `class` | 12 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 53 |
| `EnhancedStimulus` | `class` | 7 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 79 |
| `AABBObstacle` | `struct` | 3 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 95 |
| `AABBOcclusionChecker` | `class` | 4 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 105 |
| `PerceptionFilter` | `class` | 5 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 194 |
| `EnhancedSense` | `class` | 4 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 245 |
| `EnhancedSightSense` | `class` | 7 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 254 |
| `EnhancedHearingSense` | `class` | 6 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 302 |
| `EnhancedSmellSense` | `class` | 6 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 342 |
| `EnhancedTouchSense` | `class` | 6 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 402 |
| `ShortTermMemoryEntry` | `struct` | 3 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 442 |
| `ShortTermMemory` | `class` | 7 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 450 |
| `LongTermMemoryEntry` | `class` | 6 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 489 |
| `ForgettingCurve` | `class` | 2 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 503 |
| `LongTermMemory` | `class` | 5 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 515 |
| `PerceptionMemorySystem` | `class` | 6 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 550 |
| `AttentionEntry` | `class` | 4 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 576 |
| `AttentionSystem` | `class` | 7 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 588 |
| `PerceptionDebugDraw` | `class` | 3 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 646 |
| `EnhancedPerceptionComponent` | `class` | 29 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 657 |
| `PerceptionMath` | `class` | 1 | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 801 |
| `EQSQueryItem` | `class` | 8 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 34 |
| `EQSContext` | `class` | 12 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 65 |
| `EQSResult` | `class` | 9 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 106 |
| `EQSGenerator` | `class` | 4 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 169 |
| `EQSGenerator_AllActorsOfClass` | `class` | 4 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 184 |
| `EQSGenerator_ActorsInRadius` | `class` | 4 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 212 |
| `EQSGenerator_PointsInRadius` | `class` | 5 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 242 |
| `EQSGenerator_Grid` | `class` | 7 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 274 |
| `EQSGenerator_AlongPath` | `class` | 5 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 312 |
| `EQSGenerator_CurrentLocation` | `class` | 2 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 359 |
| `EQSCurveType` | `enum` | 0 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 382 |
| `EQSMultipleSampling` | `enum` | 0 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 394 |
| `EQSTest` | `class` | 11 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 404 |
| `EQSTest_Distance` | `class` | 5 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 454 |
| `EQSTest_Trace` | `class` | 6 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 475 |
| `EQSTest_Dot` | `class` | 4 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 503 |
| `EQSTest_Angle` | `class` | 5 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 526 |
| `EQSTest_PathCost` | `class` | 3 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 553 |
| `EQSTest_Blackboard` | `class` | 5 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 575 |
| `EQSTest_Noise` | `class` | 3 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 599 |
| `EQSTest_Height` | `class` | 5 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 617 |
| `EQSTest_Cover` | `class` | 6 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 642 |
| `EQSTest_Multiple` | `class` | 6 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 674 |
| `EQSQuery` | `class` | 8 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 730 |
| `EQSManager` | `class` | 10 | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 805 |
| `Transition` | `class` | 10 | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 42 |
| `State` | `class` | 19 | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 93 |
| `StateMachine` | `class` | 22 | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 186 |
| `ParallelStateMachine` | `class` | 9 | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 439 |
| `HierarchicalStateMachine` | `class` | 18 | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 515 |
| `StateMachineBuilder` | `class` | 6 | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 678 |
| `FormationTemplate` | `class` | 9 | `YamaEngine/AI/FormationSystem.cs` | 34 |
| `SlotUpdateMode` | `enum` | 0 | `YamaEngine/AI/FormationSystem.cs` | 262 |
| `IFormationModifier` | `interface` | 0 | `YamaEngine/AI/FormationSystem.cs` | 277 |
| `BreathingModifier` | `class` | 3 | `YamaEngine/AI/FormationSystem.cs` | 283 |
| `WaveModifier` | `class` | 5 | `YamaEngine/AI/FormationSystem.cs` | 295 |
| `DynamicSpacingModifier` | `class` | 4 | `YamaEngine/AI/FormationSystem.cs` | 309 |
| `SlotAssignmentStrategy` | `enum` | 0 | `YamaEngine/AI/FormationSystem.cs` | 325 |
| `SlotAssigner` | `class` | 1 | `YamaEngine/AI/FormationSystem.cs` | 338 |
| `FormationSystem` | `class` | 22 | `YamaEngine/AI/FormationSystem.cs` | 473 |
| `FormationDebugData` | `class` | 3 | `YamaEngine/AI/FormationSystem.cs` | 693 |
| `WorldState` | `class` | 17 | `YamaEngine/AI/GOAPPlanner.cs` | 34 |
| `GOAPActionV2` | `class` | 16 | `YamaEngine/AI/GOAPPlanner.cs` | 127 |
| `GOAPGoalV2` | `class` | 10 | `YamaEngine/AI/GOAPPlanner.cs` | 182 |
| `GOAPContext` | `class` | 9 | `YamaEngine/AI/GOAPPlanner.cs` | 228 |
| `SmartObjectRef` | `struct` | 3 | `YamaEngine/AI/GOAPPlanner.cs` | 252 |
| `GOAPNode` | `class` | 8 | `YamaEngine/AI/GOAPPlanner.cs` | 264 |
| `GOAPPlannerV2` | `class` | 12 | `YamaEngine/AI/GOAPPlanner.cs` | 289 |
| `GOAPExecState` | `enum` | 0 | `YamaEngine/AI/GOAPPlanner.cs` | 431 |
| `GOAPExecutor` | `class` | 20 | `YamaEngine/AI/GOAPPlanner.cs` | 446 |
| `GOAPMemory` | `class` | 6 | `YamaEngine/AI/GOAPPlanner.cs` | 660 |
| `GOAPDomainBuilder` | `class` | 5 | `YamaEngine/AI/GOAPPlanner.cs` | 706 |
| `GOAPActionPresets` | `class` | 6 | `YamaEngine/AI/GOAPPlanner.cs` | 755 |
| `GOAPValueType` | `enum` | 0 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 33 |
| `GOAPStateKey` | `class` | 6 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 45 |
| `GOAPState` | `class` | 12 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 70 |
| `GOAPAction` | `class` | 12 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 168 |
| `GOAPAction_MoveTo` | `class` | 6 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 217 |
| `GOAPAction_Attack` | `class` | 6 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 254 |
| `GOAPAction_PickupItem` | `class` | 4 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 298 |
| `GOAPAction_DropItem` | `class` | 3 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 321 |
| `GOAPAction_UseItem` | `class` | 6 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 340 |
| `GOAPAction_OpenDoor` | `class` | 2 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 366 |
| `GOAPAction_Hide` | `class` | 2 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 386 |
| `GOAPAction_Flee` | `class` | 3 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 404 |
| `GOAPAction_Heal` | `class` | 3 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 434 |
| `GOAPAction_Reload` | `class` | 2 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 456 |
| `GOAPGoal` | `class` | 6 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 482 |
| `GOAPPlanner` | `class` | 12 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 510 |
| `GOAPAgent` | `class` | 29 | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 660 |
| `LLMConfigFactory` | `class` | 7 | `YamaEngine/AI/LLMConfigFactory.cs` | 23 |
| `LLMPlatform` | `enum` | 0 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 39 |
| `LLMRole` | `enum` | 0 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 50 |
| `LLMConfig` | `class` | 16 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 59 |
| `LLMMessage` | `class` | 7 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 85 |
| `LLMUsage` | `class` | 3 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 106 |
| `LLMResponse` | `class` | 8 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 114 |
| `LLMConversation` | `class` | 9 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 131 |
| `TokenEstimator` | `class` | 0 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 203 |
| `ModelFamily` | `enum` | 2 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 205 |
| `SSEEvent` | `struct` | 3 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 241 |
| `SSEParser` | `class` | 1 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 251 |
| `ILLMProvider` | `interface` | 0 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 296 |
| `LLMProviderBase` | `class` | 11 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 306 |
| `OpenAIProvider` | `class` | 5 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 348 |
| `AnthropicProvider` | `class` | 5 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 476 |
| `OllamaProvider` | `class` | 5 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 599 |
| `QwenProvider` | `class` | 5 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 683 |
| `ErnieProvider` | `class` | 5 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 791 |
| `LLMClient` | `class` | 9 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 903 |
| `LLMBehaviorNode` | `class` | 4 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1035 |
| `LLMToBehaviorTree` | `class` | 3 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1047 |
| `NPCPersona` | `class` | 5 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1149 |
| `NPCMemoryEntry` | `class` | 5 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1159 |
| `NPCEmotion` | `struct` | 5 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1169 |
| `NPCDialogueSystem` | `class` | 7 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1196 |
| `QuestObjective` | `class` | 4 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1248 |
| `QuestSpec` | `class` | 5 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1256 |
| `QuestGenerator` | `class` | 4 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1266 |
| `PlayerBehaviorSnapshot` | `class` | 7 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1336 |
| `GameEvent` | `class` | 3 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1348 |
| `GameMasterAI` | `class` | 9 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1356 |
| `LocalRuleInference` | `class` | 2 | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1414 |
| `MassAgentState` | `enum` | 0 | `YamaEngine/AI/MassCrowdSystem.cs` | 26 |
| `MassBehaviorType` | `enum` | 0 | `YamaEngine/AI/MassCrowdSystem.cs` | 41 |
| `MassAgentLod` | `enum` | 0 | `YamaEngine/AI/MassCrowdSystem.cs` | 62 |
| `MassFormationType` | `enum` | 0 | `YamaEngine/AI/MassCrowdSystem.cs` | 75 |
| `MassAgent` | `struct` | 21 | `YamaEngine/AI/MassCrowdSystem.cs` | 98 |
| `MassAgentChunk` | `class` | 24 | `YamaEngine/AI/MassCrowdSystem.cs` | 161 |
| `MassEntityManager` | `class` | 18 | `YamaEngine/AI/MassCrowdSystem.cs` | 253 |
| `MassBehaviorContext` | `class` | 7 | `YamaEngine/AI/MassCrowdSystem.cs` | 469 |
| `MassBehaviorBase` | `class` | 4 | `YamaEngine/AI/MassCrowdSystem.cs` | 492 |
| `MassSeekBehavior` | `class` | 2 | `YamaEngine/AI/MassCrowdSystem.cs` | 532 |
| `FleeBehavior` | `class` | 2 | `YamaEngine/AI/MassCrowdSystem.cs` | 608 |
| `MassWanderBehavior` | `class` | 2 | `YamaEngine/AI/MassCrowdSystem.cs` | 645 |
| `PatrolBehavior` | `class` | 2 | `YamaEngine/AI/MassCrowdSystem.cs` | 672 |
| `QueueBehavior` | `class` | 2 | `YamaEngine/AI/MassCrowdSystem.cs` | 711 |
| `FormationBehavior` | `class` | 2 | `YamaEngine/AI/MassCrowdSystem.cs` | 779 |
| `OrcaLine` | `struct` | 2 | `YamaEngine/AI/MassCrowdSystem.cs` | 823 |
| `RVOAvoidance` | `class` | 3 | `YamaEngine/AI/MassCrowdSystem.cs` | 847 |
| `NeighborInfo` | `struct` | 4 | `YamaEngine/AI/MassCrowdSystem.cs` | 1016 |
| `MassGroup` | `class` | 7 | `YamaEngine/AI/MassCrowdSystem.cs` | 1040 |
| `MassFormationManager` | `class` | 8 | `YamaEngine/AI/MassCrowdSystem.cs` | 1064 |
| `MassCrowdSpawner` | `class` | 5 | `YamaEngine/AI/MassCrowdSystem.cs` | 1212 |
| `MassCrowdLifecycle` | `class` | 4 | `YamaEngine/AI/MassCrowdSystem.cs` | 1324 |
| `MassCrowdComponent` | `struct` | 2 | `YamaEngine/AI/MassCrowdSystem.cs` | 1418 |
| `MassCrowdConfig` | `class` | 20 | `YamaEngine/AI/MassCrowdSystem.cs` | 1430 |
| `MassCrowdSystem` | `class` | 17 | `YamaEngine/AI/MassCrowdSystem.cs` | 1490 |
| `MassEntityManagerExtensions` | `class` | 5 | `YamaEngine/AI/MassCrowdSystem.cs` | 1719 |
| `MassBehaviorBaseStatic` | `class` | 1 | `YamaEngine/AI/MassCrowdSystem.cs` | 1781 |
| `RandomShared` | `class` | 1 | `YamaEngine/AI/MassCrowdSystem.cs` | 1791 |
| `RegionPartitioning` | `enum` | 0 | `YamaEngine/AI/NavMeshBaker.cs` | 30 |
| `NavMeshBakeConfig` | `class` | 15 | `YamaEngine/AI/NavMeshBaker.cs` | 43 |
| `VoxelSpan` | `class` | 9 | `YamaEngine/AI/NavMeshBaker.cs` | 100 |
| `VoxelHeightfield` | `class` | 11 | `YamaEngine/AI/NavMeshBaker.cs` | 137 |
| `BakerCompactSpan` | `struct` | 3 | `YamaEngine/AI/NavMeshBaker.cs` | 226 |
| `BakerCompactHeightfield` | `class` | 14 | `YamaEngine/AI/NavMeshBaker.cs` | 237 |
| `VoxelizationStage` | `class` | 3 | `YamaEngine/AI/NavMeshBaker.cs` | 279 |
| `ContourVertex` | `struct` | 2 | `YamaEngine/AI/NavMeshBaker.cs` | 606 |
| `BakerContour` | `class` | 2 | `YamaEngine/AI/NavMeshBaker.cs` | 615 |
| `BakedNavMeshData` | `class` | 7 | `YamaEngine/AI/NavMeshBaker.cs` | 632 |
| `NavMeshBaker` | `class` | 2 | `YamaEngine/AI/NavMeshBaker.cs` | 656 |
| `NullableExtensions` | `class` | 1 | `YamaEngine/AI/NavMeshBaker.cs` | 1273 |
| `RcMath` | `class` | 21 | `YamaEngine/AI/NavMeshBakingReal.cs` | 30 |
| `RcContext` | `class` | 10 | `YamaEngine/AI/NavMeshBakingReal.cs` | 93 |
| `RcLogLevel` | `enum` | 0 | `YamaEngine/AI/NavMeshBakingReal.cs` | 137 |
| `NavMeshGeometry` | `class` | 10 | `YamaEngine/AI/NavMeshBakingReal.cs` | 149 |
| `VoxelizationConfig` | `class` | 14 | `YamaEngine/AI/NavMeshBakingReal.cs` | 204 |
| `RcHeightfield` | `class` | 11 | `YamaEngine/AI/NavMeshBakingReal.cs` | 239 |
| `Span` | `class` | 6 | `YamaEngine/AI/NavMeshBakingReal.cs` | 279 |
| `RcCompactHeightfield` | `class` | 14 | `YamaEngine/AI/NavMeshBakingReal.cs` | 302 |
| `CompactCell` | `class` | 2 | `YamaEngine/AI/NavMeshBakingReal.cs` | 336 |
| `CompactSpan` | `class` | 21 | `YamaEngine/AI/NavMeshBakingReal.cs` | 343 |
| `ContourSet` | `class` | 6 | `YamaEngine/AI/NavMeshBakingReal.cs` | 407 |
| `Contour` | `class` | 10 | `YamaEngine/AI/NavMeshBakingReal.cs` | 417 |
| `PolyMesh` | `class` | 14 | `YamaEngine/AI/NavMeshBakingReal.cs` | 437 |
| `PolyMeshDetail` | `class` | 6 | `YamaEngine/AI/NavMeshBakingReal.cs` | 455 |
| `NavMeshBakerReal` | `class` | 14 | `YamaEngine/AI/NavMeshBakingReal.cs` | 469 |
| `NavMeshBakeResult` | `class` | 8 | `YamaEngine/AI/NavMeshBakingReal.cs` | 2227 |
| `NavMeshBuildSettings` | `class` | 14 | `YamaEngine/AI/NavMeshGenerator.cs` | 29 |
| `NavMeshBuildGeometry` | `struct` | 3 | `YamaEngine/AI/NavMeshGenerator.cs` | 68 |
| `Heightfield` | `class` | 19 | `YamaEngine/AI/NavMeshGenerator.cs` | 89 |
| `PolyVertex` | `struct` | 2 | `YamaEngine/AI/NavMeshGenerator.cs` | 195 |
| `NavDetailTriangle` | `struct` | 1 | `YamaEngine/AI/NavMeshGenerator.cs` | 204 |
| `GeneratedNavMesh` | `class` | 16 | `YamaEngine/AI/NavMeshGenerator.cs` | 211 |
| `NavMeshGenerator` | `class` | 0 | `YamaEngine/AI/NavMeshGenerator.cs` | 370 |
| `NavMeshBuildConfig` | `class` | 24 | `YamaEngine/AI/NavMeshGenerator.cs` | 376 |
| `NavMeshHeader` | `class` | 12 | `YamaEngine/AI/NavMeshQueryReal.cs` | 29 |
| `NavMeshPolyRef` | `struct` | 14 | `YamaEngine/AI/NavMeshQueryReal.cs` | 46 |
| `NavMeshPoly` | `class` | 7 | `YamaEngine/AI/NavMeshQueryReal.cs` | 76 |
| `NavMeshBVNode` | `class` | 4 | `YamaEngine/AI/NavMeshQueryReal.cs` | 103 |
| `NavMeshOffMeshConnection` | `class` | 7 | `YamaEngine/AI/NavMeshQueryReal.cs` | 112 |
| `NavMeshTileHeader` | `class` | 15 | `YamaEngine/AI/NavMeshQueryReal.cs` | 125 |
| `NavMeshQueryData` | `class` | 10 | `YamaEngine/AI/NavMeshQueryReal.cs` | 145 |
| `NavMeshFilter` | `class` | 6 | `YamaEngine/AI/NavMeshQueryReal.cs` | 169 |
| `DefaultFilter` | `class` | 1 | `YamaEngine/AI/NavMeshQueryReal.cs` | 194 |
| `WalkFilter` | `class` | 1 | `YamaEngine/AI/NavMeshQueryReal.cs` | 203 |
| `SwimFilter` | `class` | 1 | `YamaEngine/AI/NavMeshQueryReal.cs` | 213 |
| `JumpFilter` | `class` | 1 | `YamaEngine/AI/NavMeshQueryReal.cs` | 223 |
| `AStarNode` | `class` | 7 | `YamaEngine/AI/NavMeshQueryReal.cs` | 237 |
| `BinaryMinHeap` | `class` | 7 | `YamaEngine/AI/NavMeshQueryReal.cs` | 252 |
| `NavDrawPoly` | `class` | 1 | `YamaEngine/AI/NavMeshQueryReal.cs` | 363 |
| `NavDrawLink` | `class` | 2 | `YamaEngine/AI/NavMeshQueryReal.cs` | 369 |
| `NavMesh` | `class` | 20 | `YamaEngine/AI/NavMeshQueryReal.cs` | 375 |
| `NavMeshQuery` | `class` | 18 | `YamaEngine/AI/NavMeshQueryReal.cs` | 601 |
| `PathOptimizer` | `class` | 4 | `YamaEngine/AI/NavMeshQueryReal.cs` | 1776 |
| `PathFollowing` | `class` | 15 | `YamaEngine/AI/NavMeshQueryReal.cs` | 1976 |
| `NavAreaFlag` | `enum` | 0 | `YamaEngine/AI/NavigationMeshSystem.cs` | 38 |
| `NavPathType` | `enum` | 0 | `YamaEngine/AI/NavigationMeshSystem.cs` | 54 |
| `NavPathState` | `enum` | 0 | `YamaEngine/AI/NavigationMeshSystem.cs` | 65 |
| `NavLinkDirection` | `enum` | 0 | `YamaEngine/AI/NavigationMeshSystem.cs` | 75 |
| `NavMeshBuildState` | `enum` | 0 | `YamaEngine/AI/NavigationMeshSystem.cs` | 85 |
| `NavMeshArea` | `class` | 12 | `YamaEngine/AI/NavigationMeshSystem.cs` | 112 |
| `NavMeshObstacle` | `class` | 9 | `YamaEngine/AI/NavigationMeshSystem.cs` | 169 |
| `NavMeshModifierVolume` | `class` | 6 | `YamaEngine/AI/NavigationMeshSystem.cs` | 201 |
| `NavPath` | `class` | 13 | `YamaEngine/AI/NavigationMeshSystem.cs` | 238 |
| `NavAgentProperties` | `class` | 13 | `YamaEngine/AI/NavigationMeshSystem.cs` | 334 |
| `NavAgent` | `class` | 17 | `YamaEngine/AI/NavigationMeshSystem.cs` | 358 |
| `NavCrowd` | `class` | 13 | `YamaEngine/AI/NavigationMeshSystem.cs` | 521 |
| `NavMeshDebug` | `class` | 11 | `YamaEngine/AI/NavigationMeshSystem.cs` | 621 |
| `NavArea` | `class` | 10 | `YamaEngine/AI/NavigationSystem.cs` | 18 |
| `NavLink` | `class` | 10 | `YamaEngine/AI/NavigationSystem.cs` | 47 |
| `LinkType` | `enum` | 0 | `YamaEngine/AI/NavigationSystem.cs` | 72 |
| `NavPoly` | `class` | 15 | `YamaEngine/AI/NavigationSystem.cs` | 92 |
| `NavTile` | `class` | 12 | `YamaEngine/AI/NavigationSystem.cs` | 155 |
| `NavMeshData` | `class` | 17 | `YamaEngine/AI/NavigationSystem.cs` | 186 |
| `NavQueryFilter` | `class` | 7 | `YamaEngine/AI/NavigationSystem.cs` | 274 |
| `Pathfinding` | `class` | 3 | `YamaEngine/AI/NavigationSystem.cs` | 326 |
| `PathSmoother` | `class` | 1 | `YamaEngine/AI/NavigationSystem.cs` | 557 |
| `CrowdAgent` | `class` | 28 | `YamaEngine/AI/NavigationSystem.cs` | 708 |
| `CrowdManager` | `class` | 8 | `YamaEngine/AI/NavigationSystem.cs` | 782 |
| `NavQuery` | `class` | 3 | `YamaEngine/AI/NavigationSystem.cs` | 1006 |
| `DynamicNavModifier` | `class` | 5 | `YamaEngine/AI/NavigationSystem.cs` | 1179 |
| `NavAgentComponent` | `struct` | 6 | `YamaEngine/AI/NavigationSystem.cs` | 1271 |
| `NavigationSystem` | `class` | 30 | `YamaEngine/AI/NavigationSystem.cs` | 1304 |
| `FunnelSmoother` | `class` | 0 | `YamaEngine/AI/PathSmoother.cs` | 28 |
| `FunnelPortal` | `struct` | 12 | `YamaEngine/AI/PathSmoother.cs` | 31 |
| `PathCorridor` | `class` | 14 | `YamaEngine/AI/PathSmoother.cs` | 206 |
| `IterativePathSmoother` | `class` | 0 | `YamaEngine/AI/PathSmoother.cs` | 340 |
| `SmoothMethod` | `enum` | 8 | `YamaEngine/AI/PathSmoother.cs` | 343 |
| `PathOptimizationUtils` | `class` | 5 | `YamaEngine/AI/PathSmoother.cs` | 620 |
| `IPathGraph` | `interface` | 0 | `YamaEngine/AI/PathfindingSystem.cs` | 29 |
| `PathState` | `enum` | 0 | `YamaEngine/AI/PathfindingSystem.cs` | 46 |
| `PathResult` | `class` | 9 | `YamaEngine/AI/PathfindingSystem.cs` | 55 |
| `PathfindingAlgorithm` | `enum` | 0 | `YamaEngine/AI/PathfindingSystem.cs` | 70 |
| `PathfindingOptions` | `struct` | 6 | `YamaEngine/AI/PathfindingSystem.cs` | 79 |
| `MinHeap` | `class` | 7 | `YamaEngine/AI/PathfindingSystem.cs` | 105 |
| `AStarPathfinder` | `class` | 6 | `YamaEngine/AI/PathfindingSystem.cs` | 223 |
| `ThetaStarPathfinder` | `class` | 5 | `YamaEngine/AI/PathfindingSystem.cs` | 385 |
| `DStarLitePathfinder` | `class` | 5 | `YamaEngine/AI/PathfindingSystem.cs` | 516 |
| `JPSPlusPathfinder` | `class` | 3 | `YamaEngine/AI/PathfindingSystem.cs` | 703 |
| `GridGraph` | `class` | 18 | `YamaEngine/AI/PathfindingSystem.cs` | 880 |
| `NavMeshGraphAdapter` | `class` | 7 | `YamaEngine/AI/PathfindingSystem.cs` | 988 |
| `PathfindingSystem` | `class` | 8 | `YamaEngine/AI/PathfindingSystem.cs` | 1074 |
| `PathUtils` | `class` | 4 | `YamaEngine/AI/PathfindingSystem.cs` | 1198 |
| `PerceptionSenseFlags` | `enum` | 0 | `YamaEngine/AI/PerceptionSystem.cs` | 34 |
| `PerceptionState` | `enum` | 0 | `YamaEngine/AI/PerceptionSystem.cs` | 46 |
| `PerceptionStimulus` | `class` | 13 | `YamaEngine/AI/PerceptionSystem.cs` | 67 |
| `PerceptionEvent` | `struct` | 6 | `YamaEngine/AI/PerceptionSystem.cs` | 94 |
| `PerceptionTarget` | `class` | 14 | `YamaEngine/AI/PerceptionSystem.cs` | 111 |
| `SightConfig` | `struct` | 9 | `YamaEngine/AI/PerceptionSystem.cs` | 147 |
| `HearingConfig` | `struct` | 4 | `YamaEngine/AI/PerceptionSystem.cs` | 172 |
| `SmellConfig` | `struct` | 4 | `YamaEngine/AI/PerceptionSystem.cs` | 187 |
| `DamageConfig` | `struct` | 2 | `YamaEngine/AI/PerceptionSystem.cs` | 202 |
| `PerceptionSense` | `class` | 4 | `YamaEngine/AI/PerceptionSystem.cs` | 216 |
| `VisualSense` | `class` | 5 | `YamaEngine/AI/PerceptionSystem.cs` | 235 |
| `HearingSense` | `class` | 5 | `YamaEngine/AI/PerceptionSystem.cs` | 302 |
| `SmellSense` | `class` | 7 | `YamaEngine/AI/PerceptionSystem.cs` | 367 |
| `DamageSense` | `class` | 5 | `YamaEngine/AI/PerceptionSystem.cs` | 435 |
| `TouchSense` | `class` | 3 | `YamaEngine/AI/PerceptionSystem.cs` | 471 |
| `PerceptionComponent` | `class` | 25 | `YamaEngine/AI/PerceptionSystem.cs` | 500 |
| `PerceptionSystem` | `class` | 19 | `YamaEngine/AI/PerceptionSystem.cs` | 657 |
| `PerceptionMemory` | `class` | 0 | `YamaEngine/AI/PerceptionSystem.cs` | 844 |
| `MemoryEntry` | `struct` | 11 | `YamaEngine/AI/PerceptionSystem.cs` | 846 |
| `SmartObjectTag` | `enum` | 0 | `YamaEngine/AI/SmartObjectsSystem.cs` | 54 |
| `SmartObjectSlotState` | `enum` | 0 | `YamaEngine/AI/SmartObjectsSystem.cs` | 93 |
| `SlotRef` | `struct` | 11 | `YamaEngine/AI/SmartObjectsSystem.cs` | 113 |
| `SmartObjectSlot` | `class` | 16 | `YamaEngine/AI/SmartObjectsSystem.cs` | 149 |
| `SmartObjectEntry` | `class` | 7 | `YamaEngine/AI/SmartObjectsSystem.cs` | 232 |
| `SmartObjectQuerySortMode` | `enum` | 0 | `YamaEngine/AI/SmartObjectsSystem.cs` | 258 |
| `SmartObjectSlotQuery` | `class` | 8 | `YamaEngine/AI/SmartObjectsSystem.cs` | 272 |
| `SmartObjectQueryResult` | `struct` | 6 | `YamaEngine/AI/SmartObjectsSystem.cs` | 295 |
| `SmartObjectDatabase` | `class` | 17 | `YamaEngine/AI/SmartObjectsSystem.cs` | 327 |
| `SmartObjectComponent` | `struct` | 3 | `YamaEngine/AI/SmartObjectsSystem.cs` | 744 |
| `SmartObjectUserComponent` | `struct` | 3 | `YamaEngine/AI/SmartObjectsSystem.cs` | 759 |
| `SmartObjectsSystem` | `class` | 8 | `YamaEngine/AI/SmartObjectsSystem.cs` | 781 |
| `ISmartObjectInteraction` | `interface` | 0 | `YamaEngine/AI/SmartObjectsSystem.cs` | 894 |
| `SmartObjectInteractionBase` | `class` | 8 | `YamaEngine/AI/SmartObjectsSystem.cs` | 910 |
| `SitInteraction` | `class` | 8 | `YamaEngine/AI/SmartObjectsSystem.cs` | 1047 |
| `CoverInteraction` | `class` | 9 | `YamaEngine/AI/SmartObjectsSystem.cs` | 1143 |
| `PatrolSentryInteraction` | `class` | 9 | `YamaEngine/AI/SmartObjectsSystem.cs` | 1257 |
| `BTTask_UseSmartObject` | `class` | 10 | `YamaEngine/AI/SmartObjectsSystem.cs` | 1363 |
| `SmartObjectDebugSlot` | `struct` | 6 | `YamaEngine/AI/SmartObjectsSystem.cs` | 1502 |
| `SmartObjectDebugger` | `class` | 2 | `YamaEngine/AI/SmartObjectsSystem.cs` | 1529 |
| `ISpatialQuery` | `interface` | 0 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 32 |
| `CoverType` | `enum` | 0 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 51 |
| `CoverStance` | `enum` | 0 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 61 |
| `CoverPoint` | `struct` | 13 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 71 |
| `CoverSystem` | `class` | 8 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 105 |
| `VantagePoint` | `struct` | 7 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 272 |
| `VantageSystem` | `class` | 3 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 286 |
| `ChokePoint` | `struct` | 6 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 349 |
| `ChokePointSystem` | `class` | 2 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 360 |
| `LineOfSightField` | `class` | 8 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 406 |
| `ThreatField` | `class` | 9 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 478 |
| `FlankingRoute` | `struct` | 7 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 568 |
| `FlankingSide` | `enum` | 0 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 579 |
| `FlankingSystem` | `class` | 2 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 582 |
| `SpatialReasoningSystem` | `class` | 11 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 659 |
| `TacticalPosition` | `struct` | 6 | `YamaEngine/AI/SpatialReasoningSystem.cs` | 756 |
| `EStateTreeTransitionType` | `enum` | 0 | `YamaEngine/AI/StateTreeSystem.cs` | 58 |
| `EStateTreeRunStatus` | `enum` | 0 | `YamaEngine/AI/StateTreeSystem.cs` | 108 |
| `StateTreeHandle` | `struct` | 9 | `YamaEngine/AI/StateTreeSystem.cs` | 133 |
| `StateTreeTask` | `class` | 6 | `YamaEngine/AI/StateTreeSystem.cs` | 183 |
| `MoveToTask` | `class` | 9 | `YamaEngine/AI/StateTreeSystem.cs` | 237 |
| `WaitTask` | `class` | 5 | `YamaEngine/AI/StateTreeSystem.cs` | 370 |
| `RotateToTask` | `class` | 6 | `YamaEngine/AI/StateTreeSystem.cs` | 406 |
| `SetBlackboardTask` | `class` | 11 | `YamaEngine/AI/StateTreeSystem.cs` | 482 |
| `BlackboardValueType` | `enum` | 0 | `YamaEngine/AI/StateTreeSystem.cs` | 551 |
| `PlayAnimationStateTask` | `class` | 7 | `YamaEngine/AI/StateTreeSystem.cs` | 573 |
| `LookAtTask` | `class` | 7 | `YamaEngine/AI/StateTreeSystem.cs` | 625 |
| `SendMessageTask` | `class` | 6 | `YamaEngine/AI/StateTreeSystem.cs` | 688 |
| `StateTreeCondition` | `class` | 3 | `YamaEngine/AI/StateTreeSystem.cs` | 733 |
| `EStateTreeComparisonOp` | `enum` | 0 | `YamaEngine/AI/StateTreeSystem.cs` | 756 |
| `BlackboardCondition` | `class` | 7 | `YamaEngine/AI/StateTreeSystem.cs` | 779 |
| `DistanceCondition` | `class` | 7 | `YamaEngine/AI/StateTreeSystem.cs` | 826 |
| `HasTargetCondition` | `class` | 3 | `YamaEngine/AI/StateTreeSystem.cs` | 887 |
| `HealthCondition` | `class` | 5 | `YamaEngine/AI/StateTreeSystem.cs` | 916 |
| `TimerCondition` | `class` | 3 | `YamaEngine/AI/StateTreeSystem.cs` | 955 |
| `TagCondition` | `class` | 5 | `YamaEngine/AI/StateTreeSystem.cs` | 977 |
| `LineOfSightCondition` | `class` | 6 | `YamaEngine/AI/StateTreeSystem.cs` | 1026 |
| `StateTreeStateData` | `class` | 7 | `YamaEngine/AI/StateTreeSystem.cs` | 1106 |
| `StateTreeTransition` | `class` | 6 | `YamaEngine/AI/StateTreeSystem.cs` | 1156 |
| `StateTreeState` | `class` | 7 | `YamaEngine/AI/StateTreeSystem.cs` | 1207 |
| `StateTreeAsset` | `class` | 8 | `YamaEngine/AI/StateTreeSystem.cs` | 1257 |
| `StateTreeContext` | `class` | 11 | `YamaEngine/AI/StateTreeSystem.cs` | 1308 |
| `StateTreeInstance` | `class` | 15 | `YamaEngine/AI/StateTreeSystem.cs` | 1366 |
| `StateTreeComponent` | `struct` | 6 | `YamaEngine/AI/StateTreeSystem.cs` | 1758 |
| `StateTreeSystem` | `class` | 10 | `YamaEngine/AI/StateTreeSystem.cs` | 1789 |
| `StateTreeDebugger` | `class` | 5 | `YamaEngine/AI/StateTreeSystem.cs` | 1931 |
| `StateTreeDebugSnapshot` | `class` | 8 | `YamaEngine/AI/StateTreeSystem.cs` | 2011 |
| `SteeringAgent` | `class` | 17 | `YamaEngine/AI/SteeringSystem.cs` | 36 |
| `SteeringObstacle` | `struct` | 3 | `YamaEngine/AI/SteeringSystem.cs` | 89 |
| `SteeringWall` | `struct` | 4 | `YamaEngine/AI/SteeringSystem.cs` | 97 |
| `SteeringBehaviorsConfig` | `class` | 14 | `YamaEngine/AI/SteeringSystem.cs` | 106 |
| `ISteeringBehavior` | `interface` | 0 | `YamaEngine/AI/SteeringSystem.cs` | 129 |
| `SteeringBehaviorBase` | `class` | 4 | `YamaEngine/AI/SteeringSystem.cs` | 137 |
| `SeekBehavior` | `class` | 3 | `YamaEngine/AI/SteeringSystem.cs` | 155 |
| `ArrivalBehavior` | `class` | 6 | `YamaEngine/AI/SteeringSystem.cs` | 172 |
| `WanderBehavior` | `class` | 5 | `YamaEngine/AI/SteeringSystem.cs` | 204 |
| `PursuitBehavior` | `class` | 3 | `YamaEngine/AI/SteeringSystem.cs` | 240 |
| `EvadeBehavior` | `class` | 4 | `YamaEngine/AI/SteeringSystem.cs` | 260 |
| `OffsetPursuitBehavior` | `class` | 4 | `YamaEngine/AI/SteeringSystem.cs` | 285 |
| `ObstacleAvoidanceBehavior` | `class` | 4 | `YamaEngine/AI/SteeringSystem.cs` | 314 |
| `WallAvoidanceBehavior` | `class` | 4 | `YamaEngine/AI/SteeringSystem.cs` | 366 |
| `FlockingBehaviorBase` | `class` | 3 | `YamaEngine/AI/SteeringSystem.cs` | 428 |
| `SeparationBehavior` | `class` | 1 | `YamaEngine/AI/SteeringSystem.cs` | 435 |
| `AlignmentBehavior` | `class` | 1 | `YamaEngine/AI/SteeringSystem.cs` | 463 |
| `CohesionBehavior` | `class` | 1 | `YamaEngine/AI/SteeringSystem.cs` | 488 |
| `FlowFieldFollowBehavior` | `class` | 6 | `YamaEngine/AI/SteeringSystem.cs` | 523 |
| `PathFollowBehavior` | `class` | 6 | `YamaEngine/AI/SteeringSystem.cs` | 557 |
| `SteeringSystem` | `class` | 19 | `YamaEngine/AI/SteeringSystem.cs` | 608 |
| `FlowFieldGenerator` | `class` | 2 | `YamaEngine/AI/SteeringSystem.cs` | 797 |
| `Boid` | `class` | 10 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 27 |
| `BoidFlock` | `class` | 9 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 45 |
| `FlowField` | `class` | 13 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 198 |
| `FlowHeap` | `class` | 3 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 302 |
| `SwarmFormationShape` | `enum` | 0 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 343 |
| `SwarmFormationSlot` | `class` | 3 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 346 |
| `SwarmFormation` | `class` | 7 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 354 |
| `InfluenceMap` | `class` | 13 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 441 |
| `ThreatMap` | `class` | 2 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 504 |
| `InterestMap` | `class` | 2 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 511 |
| `ExplorationMap` | `class` | 3 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 518 |
| `SwarmTacticalAnalyzer` | `class` | 10 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 526 |
| `SwarmTaskType` | `enum` | 0 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 580 |
| `SwarmTask` | `class` | 4 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 583 |
| `SwarmAgent` | `class` | 11 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 594 |
| `SwarmCommander` | `class` | 15 | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 623 |
| `TacticalRole` | `enum` | 0 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 29 |
| `TacticalRoleTraits` | `class` | 3 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 44 |
| `ThreatType` | `enum` | 0 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 79 |
| `ThreatLevel` | `enum` | 0 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 90 |
| `ThreatAssessment` | `struct` | 13 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 100 |
| `BattleLine` | `struct` | 7 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 124 |
| `TacticalObjectiveType` | `enum` | 0 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 140 |
| `TacticalObjective` | `struct` | 8 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 155 |
| `EngagementStrategy` | `enum` | 0 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 172 |
| `EngagementDecision` | `struct` | 10 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 184 |
| `SquadMember` | `struct` | 9 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 203 |
| `SquadStatus` | `struct` | 7 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 217 |
| `TacticalAnalyzer` | `class` | 7 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 235 |
| `TacticalReport` | `struct` | 13 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 502 |
| `TargetAssigner` | `class` | 2 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 528 |
| `TacticalCommander` | `class` | 7 | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 595 |
| `CurveType` | `enum` | 0 | `YamaEngine/AI/UtilityAISystem.cs` | 30 |
| `ResponseCurve` | `struct` | 16 | `YamaEngine/AI/UtilityAISystem.cs` | 47 |
| `Consideration` | `class` | 9 | `YamaEngine/AI/UtilityAISystem.cs` | 110 |
| `ScoringMethod` | `enum` | 0 | `YamaEngine/AI/UtilityAISystem.cs` | 151 |
| `UtilityAction` | `class` | 19 | `YamaEngine/AI/UtilityAISystem.cs` | 174 |
| `UtilityAIContext` | `class` | 10 | `YamaEngine/AI/UtilityAISystem.cs` | 330 |
| `UtilityAIBrain` | `class` | 18 | `YamaEngine/AI/UtilityAISystem.cs` | 359 |
| `SelectionStrategy` | `enum` | 0 | `YamaEngine/AI/UtilityAISystem.cs` | 502 |
| `ConsiderationPresets` | `class` | 12 | `YamaEngine/AI/UtilityAISystem.cs` | 515 |
| `UtilityActionPresets` | `class` | 5 | `YamaEngine/AI/UtilityAISystem.cs` | 571 |
| `ConsiderationExtensions` | `class` | 1 | `YamaEngine/AI/UtilityAISystem.cs` | 650 |
| `UtilityAIManager` | `class` | 8 | `YamaEngine/AI/UtilityAISystem.cs` | 666 |
| `ZoneLaneType` | `enum` | 0 | `YamaEngine/AI/ZoneGraphSystem.cs` | 59 |
| `ZoneLaneDirection` | `enum` | 0 | `YamaEngine/AI/ZoneGraphSystem.cs` | 83 |
| `ZoneTag` | `enum` | 0 | `YamaEngine/AI/ZoneGraphSystem.cs` | 103 |
| `TrafficLightPhase` | `enum` | 0 | `YamaEngine/AI/ZoneGraphSystem.cs` | 151 |
| `ZoneLane` | `class` | 24 | `YamaEngine/AI/ZoneGraphSystem.cs` | 170 |
| `ZoneShape` | `class` | 10 | `YamaEngine/AI/ZoneGraphSystem.cs` | 429 |
| `ZoneSpatialHash` | `class` | 12 | `YamaEngine/AI/ZoneGraphSystem.cs` | 526 |
| `ZoneGraphData` | `class` | 19 | `YamaEngine/AI/ZoneGraphSystem.cs` | 686 |
| `ZonePath` | `class` | 9 | `YamaEngine/AI/ZoneGraphSystem.cs` | 935 |
| `ZonePathfinder` | `class` | 9 | `YamaEngine/AI/ZoneGraphSystem.cs` | 1023 |
| `ZoneGraphComponent` | `struct` | 5 | `YamaEngine/AI/ZoneGraphSystem.cs` | 1171 |
| `ZoneGraphSystem` | `class` | 14 | `YamaEngine/AI/ZoneGraphSystem.cs` | 1198 |
| `ZoneLaneFollowing` | `class` | 5 | `YamaEngine/AI/ZoneGraphSystem.cs` | 1411 |
| `ZoneTrafficSystem` | `class` | 19 | `YamaEngine/AI/ZoneGraphSystem.cs` | 1530 |
| `TrafficLightRuntime` | `class` | 3 | `YamaEngine/AI/ZoneGraphSystem.cs` | 1736 |
| `ZoneGraphBuilder` | `class` | 16 | `YamaEngine/AI/ZoneGraphSystem.cs` | 1756 |
| `ZoneGraphDebugger` | `class` | 8 | `YamaEngine/AI/ZoneGraphSystem.cs` | 1901 |
