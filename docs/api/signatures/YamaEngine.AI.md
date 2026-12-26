# 签名倒排索引 · `YamaEngine.AI`

> 4034 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 4034 |
| 不同成员名 | 2407 |
| 涉及类型 | 511 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `0` | `AStarNode` | `int State;   // 0=closed, 1=open` | `YamaEngine/AI/NavMeshQueryReal.cs` | 244 |
| `1` | `ChokePoint` | `float StrategicValue; // 战略价值 0~1` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 356 |
| `1` | `EnhancedPerceptionTarget` | `float Threat;            // 威胁等级 0~1` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 59 |
| `1` | `EnhancedStimulus` | `float Strength;       // 0~1` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 84 |
| `1` | `FlankingRoute` | `float StealthScore; // 隐蔽程度 0~1` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 575 |
| `1` | `GameEvent` | `float Intensity; // 0~1` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1352 |
| `1` | `NPCEmotion` | `float Pleasure; // -1~1` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1171 |
| `1` | `NPCEmotion` | `float Arousal;  // -1~1` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1172 |
| `1` | `NPCEmotion` | `float Dominance;// -1~1` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1173 |
| `1` | `PlayerBehaviorSnapshot` | `float ExplorationRatio; // 0~1` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1344 |
| `1` | `Span` | `int Next;         // 同列中下一个Span的索引, -1=末尾` | `YamaEngine/AI/NavMeshBakingReal.cs` | 284 |
| `1` | `SquadStatus` | `float Cohesion;     // 凝聚度 0~1` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 223 |
| `1` | `SquadStatus` | `float Morale;       // 士气 0~1` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 224 |
| `1` | `ThreatAssessment` | `float ThreatScore;       // 0~1` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 106 |
| `1` | `ThreatAssessment` | `float Health;             // 0~1` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 111 |
| `AABBObstacle` | `AABBObstacle` | `AABBObstacle(Vector3 min, Vector3 max)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 99 |
| `AIAction_Attack` | `AIAction_Attack` | `AIAction_Attack()` | `YamaEngine/AI/AIControllerSystem.cs` | 287 |
| `AIAction_Chase` | `AIAction_Chase` | `AIAction_Chase()` | `YamaEngine/AI/AIControllerSystem.cs` | 235 |
| `AIAction_Flee` | `AIAction_Flee` | `AIAction_Flee()` | `YamaEngine/AI/AIControllerSystem.cs` | 337 |
| `AIAction_Heal` | `AIAction_Heal` | `AIAction_Heal()` | `YamaEngine/AI/AIControllerSystem.cs` | 462 |
| `AIAction_Patrol` | `AIAction_Patrol` | `AIAction_Patrol()` | `YamaEngine/AI/AIControllerSystem.cs` | 193 |
| `AIAction_Rally` | `AIAction_Rally` | `AIAction_Rally()` | `YamaEngine/AI/AIControllerSystem.cs` | 501 |
| `AIAction_Search` | `AIAction_Search` | `AIAction_Search()` | `YamaEngine/AI/AIControllerSystem.cs` | 388 |
| `AIAction_UseCover` | `AIAction_UseCover` | `AIAction_UseCover()` | `YamaEngine/AI/AIControllerSystem.cs` | 424 |
| `AIPerceptionComponent` | `AIPerceptionComponent` | `AIPerceptionComponent()` | `YamaEngine/AI/AIPerceptionSystem.cs` | 730 |
| `AIPerceptionEvent` | `AIPerceptionEvent` | `AIPerceptionEvent()` | `YamaEngine/AI/AIPerceptionSystem.cs` | 145 |
| `AIPerceptionEvent` | `AIPerceptionEvent` | `AIPerceptionEvent(AIPerceptionEventType type, YamaEngine.GameFramework.Actor target,` | `YamaEngine/AI/AIPerceptionSystem.cs` | 147 |
| `AISense` | `AIPerceptionComponent` | `T GetSense<T>() where T : AISense` | `YamaEngine/AI/AIPerceptionSystem.cs` | 772 |
| `AISense_Damage` | `AISense_Damage` | `AISense_Damage()` | `YamaEngine/AI/AIPerceptionSystem.cs` | 494 |
| `AISense_Hearing` | `AISense_Hearing` | `AISense_Hearing()` | `YamaEngine/AI/AIPerceptionSystem.cs` | 400 |
| `AISense_Prediction` | `AISense_Prediction` | `AISense_Prediction()` | `YamaEngine/AI/AIPerceptionSystem.cs` | 622 |
| `AISense_Sight` | `AISense_Sight` | `AISense_Sight()` | `YamaEngine/AI/AIPerceptionSystem.cs` | 268 |
| `AISense_Touch` | `AISense_Touch` | `AISense_Touch()` | `YamaEngine/AI/AIPerceptionSystem.cs` | 567 |
| `AIStateTransition` | `AIStateTransition` | `AIStateTransition()` | `YamaEngine/AI/AIControllerSystem.cs` | 120 |
| `AIStateTransition` | `AIStateTransition` | `AIStateTransition(AIStateType from, AIStateType to, Func<AIController, bool>? condition,` | `YamaEngine/AI/AIControllerSystem.cs` | 122 |
| `AIStimulus` | `AIStimulus` | `AIStimulus()` | `YamaEngine/AI/AIPerceptionSystem.cs` | 103 |
| `AIStimulus` | `AIStimulus` | `AIStimulus(YamaEngine.GameFramework.Actor source, Vector3 position, AISenseType senseType,` | `YamaEngine/AI/AIPerceptionSystem.cs` | 108 |
| `AStar` | `Pathfinding` | `static List<int>? AStar(NavMeshData navData, int startPolyRef, int endPolyRef,` | `YamaEngine/AI/NavigationSystem.cs` | 339 |
| `AStarPathfinder` | `AStarPathfinder` | `AStarPathfinder(IPathGraph graph)` | `YamaEngine/AI/PathfindingSystem.cs` | 236 |
| `Abort` | `AIAction` | `virtual void Abort(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 177 |
| `Abort` | `AIAction_Chase` | `override void Abort(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 273 |
| `Abort` | `AIAction_Flee` | `override void Abort(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 374 |
| `Abort` | `AIAction_Patrol` | `override void Abort(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 221 |
| `Abort` | `AIAction_Rally` | `override void Abort(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 525 |
| `Abort` | `AIAction_Search` | `override void Abort(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 412 |
| `Abort` | `AIAction_UseCover` | `override void Abort(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 448 |
| `Abort` | `BTComposite` | `override void Abort(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 665 |
| `Abort` | `BTDecorator` | `override void Abort(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 965 |
| `Abort` | `BTForLoop` | `override void Abort(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 806 |
| `Abort` | `BTNode` | `virtual void Abort(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 574 |
| `Abort` | `BTNodeV2` | `virtual void Abort(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 138 |
| `Abort` | `BTTask_PlayAnim` | `override void Abort(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1352 |
| `Abort` | `BTTask_RunBehaviorTree` | `override void Abort(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1472 |
| `Abort` | `BTTask_UseSmartObject` | `override void Abort(BTContext ctx)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1466 |
| `Abort` | `BTTask_Wait` | `override void Abort(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1318 |
| `Abort` | `BTTask_WaitBlackboardTime` | `override void Abort(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1382 |
| `Abort` | `BehaviorTreeInstance` | `void Abort()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1700 |
| `Abort` | `BehaviorTreeV2` | `void Abort()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 981 |
| `Abort` | `Cooldown` | `override void Abort(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1063 |
| `Abort` | `GOAPAction` | `virtual void Abort(GOAPAgent agent)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 192 |
| `Abort` | `GOAPExecutor` | `void Abort()` | `YamaEngine/AI/GOAPPlanner.cs` | 631 |
| `Abort` | `LoopDecorator` | `override void Abort(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1011 |
| `Abort` | `Repeat` | `override void Abort(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1129 |
| `Abort` | `TimeLimit` | `override void Abort(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1035 |
| `AbortAll` | `BehaviorTreeManager` | `void AbortAll()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1859 |
| `AbortCondition` | `BTComposite` | `BTAbortCondition AbortCondition` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 663 |
| `AbortCondition` | `BTDecorator` | `BTAbortCondition AbortCondition` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 956 |
| `AbortCurrentAction` | `GOAPAgent` | `void AbortCurrentAction()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 871 |
| `AbortOnFail` | `BTCondition` | `bool AbortOnFail = true; // 失败时是否中止子节点` | `YamaEngine/AI/BehaviorTreeV2.cs` | 448 |
| `AbortResult` | `BTDecorator` | `BTNodeState AbortResult` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 955 |
| `Abs` | `RcMath` | `static float Abs(float v)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 43 |
| `Acceleration` | `Boid` | `Vector3 Acceleration` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 32 |
| `Acceleration` | `NavAgentProperties` | `float Acceleration` | `YamaEngine/AI/NavigationMeshSystem.cs` | 341 |
| `AcceptRadius` | `GOAPAction_MoveTo` | `float AcceptRadius` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 220 |
| `AcceptanceAngle` | `RotateToTask` | `float AcceptanceAngle = 5f` | `YamaEngine/AI/StateTreeSystem.cs` | 418 |
| `AcceptanceRadius` | `BTMoveTo` | `float AcceptanceRadius = 0.5f` | `YamaEngine/AI/BehaviorTreeV2.cs` | 794 |
| `AcceptanceRadius` | `BTTask_MoveTo` | `float AcceptanceRadius` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1264 |
| `AcceptanceRadius` | `CoverInteraction` | `float AcceptanceRadius = 0.4f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1152 |
| `AcceptanceRadius` | `MoveToTask` | `float AcceptanceRadius = 0.5f` | `YamaEngine/AI/StateTreeSystem.cs` | 249 |
| `AcceptanceRadius` | `PathFollowing` | `float AcceptanceRadius` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1980 |
| `AcceptanceRadius` | `PatrolSentryInteraction` | `float AcceptanceRadius = 0.4f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1268 |
| `AcceptanceRadius` | `SitInteraction` | `float AcceptanceRadius = 0.4f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1058 |
| `Acquire` | `BTInstancePool` | `BehaviorTreeInstance? Acquire(Guid assetId)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1903 |
| `AcquireInstance` | `BehaviorTreeManager` | `BehaviorTreeInstance? AcquireInstance(Guid treeAssetId)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1797 |
| `Action` | `BehaviorTreeBuilder` | `BehaviorTreeBuilder Action(string name, Func<BehaviorStatus> action)` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 16 |
| `Action` | `GOAPDomainBuilder` | `GOAPDomainBuilder Action(string name, float cost,` | `YamaEngine/AI/GOAPPlanner.cs` | 713 |
| `Action` | `GOAPNode` | `GOAPActionV2? Action` | `YamaEngine/AI/GOAPPlanner.cs` | 267 |
| `Action` | `GOAPPlanner` | `GOAPAction? Action` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 636 |
| `ActionCount` | `UtilityAIBrain` | `int ActionCount` | `YamaEngine/AI/UtilityAISystem.cs` | 379 |
| `ActionFunc` | `BTTask_ActorAction` | `Func<BTNodeContext, BTNodeState>? ActionFunc` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1485 |
| `ActionName` | `AIAction` | `string ActionName` | `YamaEngine/AI/AIControllerSystem.cs` | 152 |
| `ActionName` | `BTTask_ActorAction` | `string ActionName` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1483 |
| `ActionName` | `GOAPAction` | `string ActionName` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 170 |
| `ActionNode` | `ActionNode` | `ActionNode(string n, Func<BehaviorStatus> a)` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 93 |
| `Actions` | `UtilityAIBrain` | `IReadOnlyList<UtilityAction> Actions` | `YamaEngine/AI/UtilityAISystem.cs` | 380 |
| `ActivateInstance` | `BehaviorTreeManager` | `void ActivateInstance(BehaviorTreeInstance instance)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1821 |
| `Active` | `MassAgentChunk` | `readonly bool[] Active = new bool[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 203 |
| `Active` | `MassCrowdSystem` | `static MassCrowdSystem? Active` | `YamaEngine/AI/MassCrowdSystem.cs` | 1496 |
| `Active` | `SmartObjectDatabase` | `static SmartObjectDatabase? Active` | `YamaEngine/AI/SmartObjectsSystem.cs` | 347 |
| `Active` | `ZoneGraphSystem` | `static ZoneGraphSystem? Active` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1213 |
| `ActiveAgents` | `CrowdSimulationSystem` | `int ActiveAgents` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 393 |
| `ActiveAgents` | `CrowdStats` | `int ActiveAgents` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 719 |
| `ActiveCount` | `MassAgentChunk` | `int ActiveCount` | `YamaEngine/AI/MassCrowdSystem.cs` | 206 |
| `ActiveCount` | `MassEntityManager` | `int ActiveCount` | `YamaEngine/AI/MassCrowdSystem.cs` | 266 |
| `ActiveGoal` | `GOAPAgent` | `GOAPGoal? ActiveGoal` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 678 |
| `ActiveInstance` | `BTDebugger` | `BehaviorTreeInstance? ActiveInstance` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1995 |
| `ActiveInstanceCount` | `BehaviorTreeManager` | `int ActiveInstanceCount` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1759 |
| `ActiveInstanceCount` | `StateTreeSystem` | `int ActiveInstanceCount` | `YamaEngine/AI/StateTreeSystem.cs` | 1804 |
| `ActiveNode` | `BTNodeContext` | `BTNode? ActiveNode` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 538 |
| `Actor` | `AIMemory` | `YamaEngine.GameFramework.Actor? Actor` | `YamaEngine/AI/AIControllerSystem.cs` | 651 |
| `Actor` | `EnhancedPerceptionTarget` | `Actor? Actor` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 55 |
| `ActorTag` | `EQSGenerator_ActorsInRadius` | `string ActorTag` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 215 |
| `ActorTag` | `EQSGenerator_AllActorsOfClass` | `string ActorTag` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 187 |
| `ActorType` | `EQSGenerator_AllActorsOfClass` | `Type ActorType` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 186 |
| `AdaptRate` | `GameMasterAI` | `float AdaptRate = 0.15f` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1361 |
| `Add` | `MassAgentChunk` | `int Add()` | `YamaEngine/AI/MassCrowdSystem.cs` | 212 |
| `AddAction` | `UtilityAIBrain` | `void AddAction(UtilityAction action)` | `YamaEngine/AI/UtilityAISystem.cs` | 388 |
| `AddAgent` | `AdvancedCrowdManager` | `CrowdAgent AddAgent(Vector3 position, float radius = 0.5f, float maxSpeed = 3.5f, int entityId = -1)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1648 |
| `AddAgent` | `CrowdManager` | `CrowdAgent AddAgent(Vector3 position, float radius = 0.5f, float maxSpeed = 3.5f)` | `YamaEngine/AI/NavigationSystem.cs` | 799 |
| `AddAgent` | `CrowdSimulationSystem` | `CrowdAgent AddAgent(int id, Vector3 position, CrowdAgentParams? parameters = null)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 401 |
| `AddAgent` | `Formation` | `bool AddAgent(int agentId, string? role = null)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 939 |
| `AddAgent` | `NavCrowd` | `NavAgent AddAgent(Vector3 position, NavAgentProperties properties = null)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 541 |
| `AddAgent` | `RVOSimulator` | `int AddAgent(Vector3 position, float radius = 0.3f, float maxSpeed = 3.0f)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 213 |
| `AddAgent` | `RVOSimulator` | `int AddAgent(RVOAgent agent)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 222 |
| `AddAgent` | `SwarmCommander` | `void AddAgent(SwarmAgent a)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 636 |
| `AddAgentToFormation` | `FormationSystem` | `bool AddAgentToFormation(int formationId, int agentId, string? role = null)` | `YamaEngine/AI/FormationSystem.cs` | 520 |
| `AddAgentToSlot` | `Formation` | `void AddAgentToSlot(int agentId, int slotIdx)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 959 |
| `AddArrival` | `SteeringSystem` | `ArrivalBehavior AddArrival(int agentId, Vector3 target)` | `YamaEngine/AI/SteeringSystem.cs` | 667 |
| `AddBehavior` | `SteeringSystem` | `void AddBehavior(int agentId, ISteeringBehavior behavior)` | `YamaEngine/AI/SteeringSystem.cs` | 642 |
| `AddBoid` | `BoidFlock` | `Boid AddBoid(Vector3 pos, float maxSpeed = 5f)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 63 |
| `AddBox` | `AABBOcclusionChecker` | `void AddBox(Vector3 center, Vector3 halfExtents)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 109 |
| `AddChoke` | `ChokePointSystem` | `int AddChoke(Vector3 pos, Vector3 normal, float width, float length)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 364 |
| `AddConsideration` | `UtilityAction` | `UtilityAction AddConsideration(Consideration c)` | `YamaEngine/AI/UtilityAISystem.cs` | 202 |
| `AddCover` | `CoverSystem` | `int AddCover(Vector3 pos, Vector3 normal, CoverType type, float height = 1.5f)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 115 |
| `AddDesiredState` | `GOAPGoal` | `GOAPGoal AddDesiredState(string key, object value)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 496 |
| `AddEffect` | `GOAPAction` | `GOAPAction AddEffect(string key, object value)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 205 |
| `AddFlocking` | `SteeringSystem` | `void AddFlocking(int agentId, float sepW, float aliW, float cohW)` | `YamaEngine/AI/SteeringSystem.cs` | 690 |
| `AddFollower` | `LeaderAgent` | `void AddFollower(FollowerAgent follower)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1221 |
| `AddGoal` | `GOAPAgent` | `void AddGoal(GOAPGoal goal)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 751 |
| `AddInfluence` | `InfluenceMap` | `void AddInfluence(Vector3 world, float value, float radius)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 461 |
| `AddKey` | `BTBlackboardDefinition` | `void AddKey(BTBlackboardKeyDef key)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 159 |
| `AddKey` | `BTBlackboardDefinition` | `BTBlackboardKeyDef? AddKey(string name, BlackboardKeyType type, object? defaultValue = null)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 168 |
| `AddLane` | `ZoneGraphData` | `void AddLane(ZoneLane lane)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 713 |
| `AddLane` | `ZoneSpatialHash` | `void AddLane(ZoneLane lane)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 560 |
| `AddLaneFromSpline` | `ZoneGraphBuilder` | `int AddLaneFromSpline(List<Vector3> splinePoints, float width,` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1791 |
| `AddLink` | `AdvancedNavigationSystem` | `NavMeshLink? AddLink(Vector3 start, Vector3 end, NavMeshLinkType type = NavMeshLinkType.Jump)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 2002 |
| `AddLink` | `DynamicNavMesh` | `NavMeshLink AddLink(Vector3 start, Vector3 end, NavMeshLinkType type = NavMeshLinkType.Jump,` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1494 |
| `AddMachine` | `ParallelStateMachine` | `void AddMachine(string name, StateMachine<T> machine)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 451 |
| `AddMember` | `MassFormationManager` | `void AddMember(MassGroup group, int agentId)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1089 |
| `AddModifier` | `AdvancedNavigationSystem` | `NavMeshModifier? AddModifier(Vector3 center, Vector3 halfSize, int areaId = -1, float cost = -1f)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 2006 |
| `AddModifier` | `DynamicNavMesh` | `NavMeshModifier AddModifier(Vector3 center, Vector3 halfSize, int areaId = -1, float cost = -1f)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1462 |
| `AddNavLink` | `NavigationSystem` | `NavLink AddNavLink(Vector3 start, Vector3 end, LinkType type = LinkType.Jump)` | `YamaEngine/AI/NavigationSystem.cs` | 1563 |
| `AddObserver` | `Blackboard` | `void AddObserver(string keyName, Action<object?, object?> observer)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 271 |
| `AddObstacle` | `AdvancedNavigationSystem` | `void AddObstacle(Vector3 position, float radius)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1996 |
| `AddObstacle` | `CrowdSimulationSystem` | `void AddObstacle(Vector3 p1, Vector3 p2)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 445 |
| `AddObstacle` | `DynamicNavMesh` | `void AddObstacle(Vector3 position, float radius)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1450 |
| `AddObstacle` | `DynamicNavModifier` | `void AddObstacle(Vector3 position, float radius)` | `YamaEngine/AI/NavigationSystem.cs` | 1218 |
| `AddObstacle` | `NavCrowd` | `void AddObstacle(NavMeshObstacle obstacle)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 560 |
| `AddObstacle` | `NavMesh` | `void AddObstacle(NavMeshObstacle obstacle)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 425 |
| `AddObstacle` | `NavigationSystem` | `void AddObstacle(Vector3 position, float radius)` | `YamaEngine/AI/NavigationSystem.cs` | 1625 |
| `AddObstacle` | `RVOSimulator` | `void AddObstacle(Vector2 a, Vector2 b)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 242 |
| `AddObstacle` | `RVOSimulator` | `void AddObstacle(Vector3 a, Vector3 b)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 251 |
| `AddObstacleAvoidance` | `SteeringSystem` | `ObstacleAvoidanceBehavior AddObstacleAvoidance(int agentId, List<SteeringObstacle> obstacles)` | `YamaEngine/AI/SteeringSystem.cs` | 681 |
| `AddObstaclePolygon` | `CrowdSimulationSystem` | `void AddObstaclePolygon(List<Vector3> verts)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 450 |
| `AddPathFollow` | `SteeringSystem` | `PathFollowBehavior AddPathFollow(int agentId, List<Vector3> path)` | `YamaEngine/AI/SteeringSystem.cs` | 700 |
| `AddPortal` | `FunnelPortal` | `void AddPortal(Vector3 left, Vector3 right, int polyIdx = -1)` | `YamaEngine/AI/PathSmoother.cs` | 52 |
| `AddPortals` | `FunnelPortal` | `void AddPortals(IEnumerable<FunnelPortal> portals)` | `YamaEngine/AI/PathSmoother.cs` | 58 |
| `AddPrecondition` | `GOAPAction` | `GOAPAction AddPrecondition(string key, object value)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 198 |
| `AddRootState` | `HierarchicalStateMachine` | `State<T>? AddRootState(State<T> state)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 535 |
| `AddRootState` | `HierarchicalStateMachine` | `State<T>? AddRootState(string name)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 541 |
| `AddRootTransition` | `HierarchicalStateMachine` | `Transition<T>? AddRootTransition(Transition<T> transition)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 547 |
| `AddRootTransition` | `HierarchicalStateMachine` | `Transition<T> AddRootTransition(string from, string to,` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 553 |
| `AddRule` | `LocalRuleInference` | `void AddRule(string keyword, string response)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1434 |
| `AddSeek` | `SteeringSystem` | `SeekBehavior AddSeek(int agentId, Vector3 target)` | `YamaEngine/AI/SteeringSystem.cs` | 660 |
| `AddSense` | `AIPerceptionComponent` | `void AddSense(AISense sense)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 760 |
| `AddSense` | `PerceptionComponent` | `void AddSense(PerceptionSense sense)` | `YamaEngine/AI/PerceptionSystem.cs` | 525 |
| `AddShape` | `ZoneGraphData` | `void AddShape(ZoneShape shape)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 719 |
| `AddShape` | `ZoneSpatialHash` | `void AddShape(ZoneShape shape)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 585 |
| `AddShapeFromPolygon` | `ZoneGraphBuilder` | `int AddShapeFromPolygon(List<Vector3> poly, ZoneTag tags)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1810 |
| `AddSpan` | `CompactHeightfield` | `int AddSpan(int cellX, int cellZ, int bottom, int top, SpanRegion region)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 201 |
| `AddSpan` | `Heightfield` | `void AddSpan(int x, int z, float height, bool walkable)` | `YamaEngine/AI/NavMeshGenerator.cs` | 135 |
| `AddSpan` | `Heightfield` | `void AddSpan(int x, int z, int minY, int maxY, byte area)` | `YamaEngine/AI/NavMeshGenerator.cs` | 158 |
| `AddSpan` | `VoxelHeightfield` | `void AddSpan(int x, int z, float yMinF, float yMaxF, bool walkable, float areaNormal = 0)` | `YamaEngine/AI/NavMeshBaker.cs` | 166 |
| `AddState` | `AIController` | `void AddState(AIState state)` | `YamaEngine/AI/AIControllerSystem.cs` | 1148 |
| `AddState` | `StateMachine` | `State<T>? AddState(State<T>? state)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 226 |
| `AddState` | `StateMachine` | `State<T>? AddState(string name)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 236 |
| `AddState` | `StateTreeAsset` | `void AddState(StateTreeState state)` | `YamaEngine/AI/StateTreeSystem.cs` | 1279 |
| `AddThreat` | `ThreatField` | `void AddThreat(Vector3 threatPos, float range, float intensity = 1f)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 495 |
| `AddTile` | `NavMesh` | `NavMeshPolyRef AddTile(int x, int y, NavMeshTile tile)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 452 |
| `AddToGroup` | `CrowdSimulationSystem` | `void AddToGroup(int agentId, int groupId)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 473 |
| `AddTransition` | `AIController` | `void AddTransition(AIStateTransition transition)` | `YamaEngine/AI/AIControllerSystem.cs` | 1154 |
| `AddTransition` | `State` | `Transition<T> AddTransition(Transition<T> transition)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 163 |
| `AddTransition` | `State` | `Transition<T> AddTransition(string targetState, TransitionCondition<T> condition,` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 170 |
| `AddTransition` | `StateMachine` | `Transition<T>? AddTransition(Transition<T>? transition)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 243 |
| `AddTransition` | `StateMachine` | `Transition<T> AddTransition(string from, string to, TransitionCondition<T>? condition,` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 251 |
| `AddWander` | `SteeringSystem` | `WanderBehavior AddWander(int agentId)` | `YamaEngine/AI/SteeringSystem.cs` | 674 |
| `AdjustAffinity` | `NPCDialogueSystem` | `void AdjustAffinity(string playerId, float delta)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1238 |
| `AdjustPosition` | `PathCorridor` | `void AdjustPosition(Vector3 newPos)` | `YamaEngine/AI/PathSmoother.cs` | 329 |
| `Advance` | `StateTreeStateData` | `void Advance(float dt)` | `YamaEngine/AI/StateTreeSystem.cs` | 1132 |
| `AdvancedCrowdManager` | `AdvancedCrowdManager` | `AdvancedCrowdManager(NavigationSystem navSystem)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1642 |
| `AdvancedNavMeshGenerator` | `AdvancedNavMeshGenerator` | `AdvancedNavMeshGenerator() : this(new AdvancedNavMeshConfig())` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 673 |
| `AdvancedNavMeshGenerator` | `AdvancedNavMeshGenerator` | `AdvancedNavMeshGenerator(AdvancedNavMeshConfig config)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 676 |
| `AdvancedNavigationSystem` | `AdvancedNavigationSystem` | `AdvancedNavigationSystem()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1904 |
| `AdvancedTiles` | `AdvancedNavigationSystem` | `Dictionary<(int x, int z), NavMeshTile> AdvancedTiles` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1886 |
| `Affinity` | `NPCMemoryEntry` | `float Affinity = 0.5f; // 好感度 0~1` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1165 |
| `Age` | `AIStimulus` | `float Age` | `YamaEngine/AI/AIPerceptionSystem.cs` | 91 |
| `AgeDecayRate` | `AISense_Hearing` | `float AgeDecayRate` | `YamaEngine/AI/AIPerceptionSystem.cs` | 393 |
| `Agent` | `FollowerAgent` | `RVOAgent Agent` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1247 |
| `Agent` | `FormationSlot` | `RVOAgent Agent` | `YamaEngine/AI/CrowdSimulationReal.cs` | 852 |
| `Agent` | `LeaderAgent` | `RVOAgent Agent` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1168 |
| `AgentCount` | `AdvancedCrowdManager` | `int AgentCount` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1639 |
| `AgentCount` | `CrowdManager` | `int AgentCount` | `YamaEngine/AI/NavigationSystem.cs` | 789 |
| `AgentCount` | `CrowdSimulationSystem` | `int AgentCount` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 389 |
| `AgentCount` | `CrowdStats` | `int AgentCount` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 718 |
| `AgentCount` | `NavCrowd` | `int AgentCount` | `YamaEngine/AI/NavigationMeshSystem.cs` | 533 |
| `AgentCount` | `SteeringSystem` | `int AgentCount` | `YamaEngine/AI/SteeringSystem.cs` | 616 |
| `AgentHeight` | `AdvancedNavMeshConfig` | `float AgentHeight = 2.0f` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 62 |
| `AgentHeight` | `NavMeshBakeConfig` | `float AgentHeight = 2.0f` | `YamaEngine/AI/NavMeshBaker.cs` | 53 |
| `AgentHeight` | `NavMeshBuildConfig` | `float AgentHeight = 2.0f` | `YamaEngine/AI/NavMeshGenerator.cs` | 385 |
| `AgentHeight` | `NavMeshBuildSettings` | `float AgentHeight = 1.8f` | `YamaEngine/AI/NavMeshGenerator.cs` | 38 |
| `AgentId` | `BTContext` | `int AgentId` | `YamaEngine/AI/BehaviorTreeV2.cs` | 884 |
| `AgentId` | `GOAPContext` | `int AgentId` | `YamaEngine/AI/GOAPPlanner.cs` | 230 |
| `AgentId` | `PerceptionComponent` | `int AgentId` | `YamaEngine/AI/PerceptionSystem.cs` | 502 |
| `AgentId` | `SquadMember` | `int AgentId` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 205 |
| `AgentId` | `UtilityAIContext` | `int AgentId` | `YamaEngine/AI/UtilityAISystem.cs` | 332 |
| `AgentMaxClimb` | `NavMeshBakeConfig` | `float AgentMaxClimb = 0.9f` | `YamaEngine/AI/NavMeshBaker.cs` | 57 |
| `AgentMaxSlope` | `AdvancedNavMeshConfig` | `float AgentMaxSlope = 45.0f` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 66 |
| `AgentMaxSlope` | `NavMeshBakeConfig` | `float AgentMaxSlope = 45.0f` | `YamaEngine/AI/NavMeshBaker.cs` | 59 |
| `AgentMaxSlope` | `NavMeshBuildSettings` | `float AgentMaxSlope = 45f` | `YamaEngine/AI/NavMeshGenerator.cs` | 42 |
| `AgentMaxStep` | `AdvancedNavMeshConfig` | `float AgentMaxStep = 0.4f` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 64 |
| `AgentMaxStep` | `NavMeshBuildSettings` | `float AgentMaxStep = 0.3f` | `YamaEngine/AI/NavMeshGenerator.cs` | 40 |
| `AgentObject` | `GOAPContext` | `object? AgentObject` | `YamaEngine/AI/GOAPPlanner.cs` | 232 |
| `AgentObject` | `UtilityAIContext` | `object? AgentObject` | `YamaEngine/AI/UtilityAISystem.cs` | 334 |
| `AgentRadius` | `AdvancedNavMeshConfig` | `float AgentRadius = 0.5f` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 60 |
| `AgentRadius` | `NavMeshBakeConfig` | `float AgentRadius = 0.5f` | `YamaEngine/AI/NavMeshBaker.cs` | 55 |
| `AgentRadius` | `NavMeshBuildConfig` | `float AgentRadius = 0.5f` | `YamaEngine/AI/NavMeshGenerator.cs` | 383 |
| `AgentRadius` | `NavMeshBuildSettings` | `float AgentRadius = 0.5f` | `YamaEngine/AI/NavMeshGenerator.cs` | 36 |
| `AgentRadius` | `RVOSimulator` | `float AgentRadius` | `YamaEngine/AI/CrowdSimulationReal.cs` | 192 |
| `AgentToSlot` | `Formation` | `Dictionary<int, int> AgentToSlot` | `YamaEngine/AI/CrowdSimulationReal.cs` | 911 |
| `Agents` | `RVOSimulator` | `List<RVOAgent> Agents` | `YamaEngine/AI/CrowdSimulationReal.cs` | 195 |
| `Algorithm` | `PathfindingOptions` | `PathfindingAlgorithm Algorithm` | `YamaEngine/AI/PathfindingSystem.cs` | 81 |
| `AlignmentWeight` | `BoidFlock` | `float AlignmentWeight = 1.0f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 51 |
| `AlignmentWeight` | `NavCrowd` | `float AlignmentWeight` | `YamaEngine/AI/NavigationMeshSystem.cs` | 530 |
| `AlignmentWeight` | `SteeringBehaviorsConfig` | `float AlignmentWeight = 1f` | `YamaEngine/AI/SteeringSystem.cs` | 117 |
| `AliveCount` | `SquadStatus` | `int AliveCount` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 221 |
| `AllocPolyRef` | `NavMeshData` | `int AllocPolyRef(int tileIdx, int polyIdx)` | `YamaEngine/AI/NavigationSystem.cs` | 235 |
| `Allocate` | `MassEntityManager` | `int Allocate(Vector3 position, float radius = 0.4f, float maxSpeed = 1.4f)` | `YamaEngine/AI/MassCrowdSystem.cs` | 291 |
| `Allocate` | `MassEntityManager` | `List<int> Allocate(int count, Vector3 center, float spread = 4f)` | `YamaEngine/AI/MassCrowdSystem.cs` | 342 |
| `AllyCenter` | `BattleLine` | `Vector3 AllyCenter` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 126 |
| `AllyPositions` | `BattleLine` | `List<Vector3> AllyPositions` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 130 |
| `AlwaysSucceed` | `BehaviorTreeBuilder` | `BehaviorTreeBuilder AlwaysSucceed(string name = "AlwaysSucceed")` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 62 |
| `AmbientNoise` | `AISense_Hearing` | `float AmbientNoise` | `YamaEngine/AI/AIPerceptionSystem.cs` | 394 |
| `AmbientNoise` | `PerceptionFilter` | `float AmbientNoise = 0.05f` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 198 |
| `Amplitude` | `BreathingModifier` | `float Amplitude = 0.1f` | `YamaEngine/AI/FormationSystem.cs` | 286 |
| `Amplitude` | `WaveModifier` | `float Amplitude = 0.3f` | `YamaEngine/AI/FormationSystem.cs` | 298 |
| `AnalysisInterval` | `TacticalAnalyzer` | `float AnalysisInterval` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 245 |
| `AnalyzeSquad` | `TacticalAnalyzer` | `SquadStatus AnalyzeSquad(List<SquadMember> members, float currentTime)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 314 |
| `Anchor` | `UtilityAction` | `float Anchor = 0f; // 0=无锚点` | `YamaEngine/AI/UtilityAISystem.cs` | 194 |
| `Angle` | `AISenseConfig` | `float Angle` | `YamaEngine/AI/AIPerceptionSystem.cs` | 169 |
| `AngularResolution` | `LineOfSightField` | `int AngularResolution = 36; // 每 10 度一个采样` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 410 |
| `AnimName` | `BTPlayAnimation` | `string AnimName` | `YamaEngine/AI/BehaviorTreeV2.cs` | 836 |
| `AnimationName` | `BTTask_PlayAnim` | `string AnimationName` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1324 |
| `AnimationState` | `PlayAnimationStateTask` | `string AnimationState = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 576 |
| `ApiKey` | `LLMConfig` | `string ApiKey = ""` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 62 |
| `Append` | `LLMConversation` | `void Append(LLMMessage msg)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 139 |
| `Apply` | `BreathingModifier` | `Vector3 Apply(FormationSlot slot, Vector3 localPos, float phase)` | `YamaEngine/AI/FormationSystem.cs` | 287 |
| `Apply` | `DynamicSpacingModifier` | `Vector3 Apply(FormationSlot slot, Vector3 localPos, float phase)` | `YamaEngine/AI/FormationSystem.cs` | 314 |
| `Apply` | `NPCEmotion` | `void Apply(float dP, float dA, float dD)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1187 |
| `Apply` | `WaveModifier` | `Vector3 Apply(FormationSlot slot, Vector3 localPos, float phase)` | `YamaEngine/AI/FormationSystem.cs` | 301 |
| `ApplyAllModifiers` | `DynamicNavMesh` | `void ApplyAllModifiers()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1568 |
| `ApplyCurve` | `EQSTest` | `float ApplyCurve(float rawValue, float minValue, float maxValue)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 418 |
| `ApplyEffects` | `GOAPState` | `void ApplyEffects(Dictionary<string, object> effects)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 118 |
| `ApplyEffects` | `WorldState` | `WorldState ApplyEffects(WorldState effects)` | `YamaEngine/AI/GOAPPlanner.cs` | 99 |
| `ApplyResult` | `BTDecorator` | `virtual BTNodeState ApplyResult(BTNodeState childResult)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 959 |
| `ApplyResult` | `BTDecoratorInverter` | `override BTNodeState ApplyResult(BTNodeState childResult)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1137 |
| `ApplyResult` | `Cooldown` | `override BTNodeState ApplyResult(BTNodeState childResult)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1056 |
| `ApplyResult` | `ForceFailure` | `override BTNodeState ApplyResult(BTNodeState childResult)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1077 |
| `ApplyResult` | `ForceSuccess` | `override BTNodeState ApplyResult(BTNodeState childResult)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1070 |
| `ApplyResult` | `KeepRunning` | `override BTNodeState ApplyResult(BTNodeState childResult)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1088 |
| `ApplyResult` | `LoopDecorator` | `override BTNodeState ApplyResult(BTNodeState childResult)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 999 |
| `ApplyResult` | `Repeat` | `override BTNodeState ApplyResult(BTNodeState childResult)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1117 |
| `ApplyResult` | `TimeLimit` | `override BTNodeState ApplyResult(BTNodeState childResult)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1029 |
| `ApplyResult` | `UntilFail` | `override BTNodeState ApplyResult(BTNodeState childResult)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1101 |
| `ApplyToPoly` | `NavMeshModifier` | `bool ApplyToPoly(NavMeshData data, int polyRef)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 488 |
| `ApplyVariation` | `SwarmAgent` | `void ApplyVariation(Random rng, float speedJitter, float rangeJitter, float viewJitter)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 609 |
| `ApplyVariation` | `SwarmCommander` | `void ApplyVariation(float speedJitter = 0.15f, float rangeJitter = 0.2f, float viewJitter = 0.15f)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 715 |
| `Area` | `CompactHeightfield` | `byte[] Area` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 166 |
| `Area` | `CompactSpan` | `byte Area` | `YamaEngine/AI/NavMeshBakingReal.cs` | 365 |
| `Area` | `NavMeshModifierVolume` | `NavMeshArea Area` | `YamaEngine/AI/NavigationMeshSystem.cs` | 204 |
| `Area` | `NavPoly` | `byte Area` | `YamaEngine/AI/NavigationSystem.cs` | 115 |
| `Area` | `RcCompactHeightfield` | `List<int> Area = new List<int>()` | `YamaEngine/AI/NavMeshBakingReal.cs` | 313 |
| `Area` | `VoxelSpan` | `byte Area` | `YamaEngine/AI/NavMeshBaker.cs` | 105 |
| `AreaCost` | `NavMeshFilter` | `float[] AreaCost = new float[64]; // 每个区域的通行成本` | `YamaEngine/AI/NavMeshQueryReal.cs` | 173 |
| `AreaCostTable` | `NavAgentProperties` | `Dictionary<int, float> AreaCostTable` | `YamaEngine/AI/NavigationMeshSystem.cs` | 345 |
| `AreaId` | `NavPoly` | `byte AreaId` | `YamaEngine/AI/NavigationSystem.cs` | 101 |
| `Areas` | `BakerCompactHeightfield` | `byte[] Areas` | `YamaEngine/AI/NavMeshBaker.cs` | 250 |
| `Areas` | `PolyMesh` | `List<int> Areas = new List<int>();        // 多边形区域` | `YamaEngine/AI/NavMeshBakingReal.cs` | 442 |
| `ArrivalBehavior` | `ArrivalBehavior` | `ArrivalBehavior(Vector3 target)` | `YamaEngine/AI/SteeringSystem.cs` | 178 |
| `ArrivalRadius` | `CrowdAgent` | `float ArrivalRadius = 0.5f` | `YamaEngine/AI/NavigationSystem.cs` | 761 |
| `ArrivalRadius` | `FollowerAgent` | `float ArrivalRadius` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1250 |
| `ArrivalRadius` | `NavAgent` | `float ArrivalRadius` | `YamaEngine/AI/NavigationMeshSystem.cs` | 375 |
| `ArrivalSlowRadius` | `PathFollowBehavior` | `float ArrivalSlowRadius = 2f` | `YamaEngine/AI/SteeringSystem.cs` | 563 |
| `ArrivalWeight` | `SteeringBehaviorsConfig` | `float ArrivalWeight = 1f` | `YamaEngine/AI/SteeringSystem.cs` | 110 |
| `AssessThreat` | `TacticalAnalyzer` | `ThreatAssessment AssessThreat(SquadMember self, SquadMember enemy, float currentTime)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 259 |
| `Asset` | `StateTreeComponent` | `StateTreeAsset? Asset` | `YamaEngine/AI/StateTreeSystem.cs` | 1761 |
| `Asset` | `StateTreeInstance` | `StateTreeAsset? Asset` | `YamaEngine/AI/StateTreeSystem.cs` | 1369 |
| `AssetId` | `BehaviorTree` | `Guid AssetId` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1589 |
| `AssetName` | `BehaviorTree` | `string AssetName` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1590 |
| `AssetName` | `StateTreeDebugSnapshot` | `string AssetName = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 2017 |
| `AssetName` | `StateTreeInstance` | `string AssetName = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 1375 |
| `Assign` | `SlotAssigner` | `static void Assign(Formation formation, Dictionary<int, Vector3> agentPositions,` | `YamaEngine/AI/FormationSystem.cs` | 341 |
| `AssignByRole` | `TargetAssigner` | `Dictionary<int, int> AssignByRole(List<SquadMember> allies, List<ThreatAssessment> threats)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 557 |
| `AssignFollowers` | `LeaderAgent` | `void AssignFollowers()` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1211 |
| `AssignRoles` | `TacticalCommander` | `void AssignRoles(List<SquadMember> members)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 609 |
| `AssignStateTree` | `StateTreeSystem` | `void AssignStateTree(EntityComponentSystem ecs, int entityId,` | `YamaEngine/AI/StateTreeSystem.cs` | 1902 |
| `AssignTargets` | `TargetAssigner` | `Dictionary<int, int> AssignTargets(List<SquadMember> allies, List<int> enemies, Dictionary<int, Vector3> positions)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 531 |
| `AssignTask` | `SwarmCommander` | `void AssignTask(SwarmTask task)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 647 |
| `AssignedAgentId` | `FormationSlot` | `int AssignedAgentId` | `YamaEngine/AI/CrowdSimulationReal.cs` | 868 |
| `AssociatedActor` | `EQSQueryItem` | `YamaEngine.GameFramework.Actor AssociatedActor` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 43 |
| `Attack` | `GOAPActionPresets` | `static GOAPActionV2 Attack(string targetKey)` | `YamaEngine/AI/GOAPPlanner.cs` | 775 |
| `Attack` | `UtilityActionPresets` | `static UtilityAction Attack(` | `YamaEngine/AI/UtilityAISystem.cs` | 574 |
| `AttackCooldown` | `AIAction_Attack` | `float AttackCooldown` | `YamaEngine/AI/AIControllerSystem.cs` | 284 |
| `AttackRange` | `AIAction_Attack` | `float AttackRange` | `YamaEngine/AI/AIControllerSystem.cs` | 283 |
| `AttackRange` | `GOAPAction_Attack` | `float AttackRange` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 256 |
| `AttackRange` | `SwarmAgent` | `float AttackRange = 2f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 600 |
| `AutoLink` | `NavMeshArea` | `bool AutoLink` | `YamaEngine/AI/NavigationMeshSystem.cs` | 119 |
| `AutoRepath` | `PathCorridor` | `bool AutoRepath` | `YamaEngine/AI/PathSmoother.cs` | 215 |
| `AutoReplan` | `GOAPExecutor` | `bool AutoReplan = true` | `YamaEngine/AI/GOAPPlanner.cs` | 481 |
| `AutoUpdateLeaderRotation` | `FormationSystem` | `bool AutoUpdateLeaderRotation` | `YamaEngine/AI/FormationSystem.cs` | 482 |
| `AutoUpdateNeighbors` | `SteeringSystem` | `bool AutoUpdateNeighbors` | `YamaEngine/AI/SteeringSystem.cs` | 617 |
| `AvailableActions` | `GOAPAgent` | `List<GOAPAction> AvailableActions` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 666 |
| `AverageHealth` | `SquadStatus` | `float AverageHealth` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 222 |
| `AverageSpeed` | `CrowdStats` | `float AverageSpeed` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 723 |
| `AverageThreat` | `TacticalReport` | `float AverageThreat` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 509 |
| `AvgReactionMs` | `PlayerBehaviorSnapshot` | `float AvgReactionMs = 500f` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1343 |
| `AvoidAreas` | `NavAgentProperties` | `NavAreaFlag AvoidAreas` | `YamaEngine/AI/NavigationMeshSystem.cs` | 344 |
| `AvoidObstacles` | `PathOptimizer` | `List<Vector3> AvoidObstacles(List<Vector3> path, List<(Vector3 pos, float radius)> obstacles, float margin = 0.5f)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1943 |
| `AvoidThreatWeight` | `SwarmTacticalAnalyzer` | `float AvoidThreatWeight = 1.5f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 532 |
| `AvoidanceEnabled` | `NavMeshObstacle` | `bool AvoidanceEnabled` | `YamaEngine/AI/NavigationMeshSystem.cs` | 174 |
| `AvoidanceHeight` | `NavAgentProperties` | `float AvoidanceHeight` | `YamaEngine/AI/NavigationMeshSystem.cs` | 348 |
| `AvoidanceRadius` | `NavAgentProperties` | `float AvoidanceRadius` | `YamaEngine/AI/NavigationMeshSystem.cs` | 347 |
| `AvoidanceTimeHorizon` | `MassCrowdConfig` | `float AvoidanceTimeHorizon = 1.5f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1439 |
| `BMax` | `CompactHeightfield` | `Vector3 BMax` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 150 |
| `BMax` | `ContourSet` | `Vector3 BMax` | `YamaEngine/AI/NavMeshBakingReal.cs` | 412 |
| `BMax` | `NavMeshGeometry` | `Vector3 BMax` | `YamaEngine/AI/NavMeshBakingReal.cs` | 157 |
| `BMax` | `PolyMesh` | `Vector3 BMax` | `YamaEngine/AI/NavMeshBakingReal.cs` | 449 |
| `BMax` | `RcCompactHeightfield` | `Vector3 BMax` | `YamaEngine/AI/NavMeshBakingReal.cs` | 327 |
| `BMax` | `RcHeightfield` | `Vector3 BMax` | `YamaEngine/AI/NavMeshBakingReal.cs` | 256 |
| `BMin` | `CompactHeightfield` | `Vector3 BMin` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 148 |
| `BMin` | `ContourSet` | `Vector3 BMin` | `YamaEngine/AI/NavMeshBakingReal.cs` | 411 |
| `BMin` | `NavMeshGeometry` | `Vector3 BMin` | `YamaEngine/AI/NavMeshBakingReal.cs` | 156 |
| `BMin` | `PolyMesh` | `Vector3 BMin` | `YamaEngine/AI/NavMeshBakingReal.cs` | 448 |
| `BMin` | `RcCompactHeightfield` | `Vector3 BMin` | `YamaEngine/AI/NavMeshBakingReal.cs` | 325 |
| `BMin` | `RcHeightfield` | `Vector3 BMin` | `YamaEngine/AI/NavMeshBakingReal.cs` | 254 |
| `BTBlackboardCheck` | `ComparisonOp` | `BTBlackboardCheck(string key, BlackboardKeyType type, ComparisonOp op, object? expected = null, BTNodeV2? child = null)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 612 |
| `BTBlackboardKeyDef` | `BTBlackboardKeyDef` | `BTBlackboardKeyDef()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 111 |
| `BTBlackboardKeyDef` | `BTBlackboardKeyDef` | `BTBlackboardKeyDef(string name, BlackboardKeyType type, object? defaultValue = null)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 112 |
| `BTBuilder` | `BTBuilder` | `BTBuilder(string name = "")` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1016 |
| `BTCondition` | `BTCondition` | `BTCondition(Func<BTContext, bool> condition, BTNodeV2? child = null)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 450 |
| `BTConditionalBranch` | `BTConditionalBranch` | `BTConditionalBranch()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 730 |
| `BTCoolDown` | `BTCoolDown` | `BTCoolDown(float seconds, BTNodeV2? child = null) : base(child ?? new BTNoOp())` | `YamaEngine/AI/BehaviorTreeV2.cs` | 569 |
| `BTDecorator` | `BTNode` | `T AddDecorator<T>(T decorator) where T : BTDecorator` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 596 |
| `BTDecoratorInverter` | `BTDecoratorInverter` | `BTDecoratorInverter()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1135 |
| `BTDecoratorV2` | `BTDecoratorV2` | `BTDecoratorV2(BTNodeV2 child)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 165 |
| `BTForLoop` | `BTForLoop` | `BTForLoop()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 760 |
| `BTInverter` | `BTInverter` | `BTInverter(BTNodeV2? child = null) : base(child ?? new BTNoOp())` | `YamaEngine/AI/BehaviorTreeV2.cs` | 474 |
| `BTMoveTo` | `BTMoveTo` | `BTMoveTo(Func<BTContext, Vector3> getTarget, float acceptance = 0.5f)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 799 |
| `BTNoOp` | `BTNoOp` | `BTNoOp()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 697 |
| `BTNode` | `BTNode` | `T AddChild<T>(T child) where T : BTNode` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 589 |
| `BTNodeContext` | `BTNodeContext` | `BTNodeContext(BehaviorTreeInstance inst)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 542 |
| `BTNodeV2` | `BTNodeV2` | `T AddChild<T>(T child) where T : BTNodeV2` | `YamaEngine/AI/BehaviorTreeV2.cs` | 151 |
| `BTParallel` | `BTParallel` | `BTParallel()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 309 |
| `BTParallel` | `BTParallel` | `BTParallel(params BTNodeV2[] children)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 310 |
| `BTPlayAnimation` | `BTPlayAnimation` | `BTPlayAnimation(string animName, bool waitComplete = true)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 840 |
| `BTRandomSelector` | `BTRandomSelector` | `BTRandomSelector()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 343 |
| `BTRandomSelector` | `BTRandomSelector` | `BTRandomSelector(params BTNodeV2[] children)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 344 |
| `BTRepeater` | `BTRepeater` | `BTRepeater(BTNodeV2? child = null, int count = -1) : base(child ?? new BTNoOp())` | `YamaEngine/AI/BehaviorTreeV2.cs` | 496 |
| `BTSelector` | `BTSelector` | `BTSelector()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 243 |
| `BTSelector` | `BTSelector` | `BTSelector(params BTNodeV2[] children)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 244 |
| `BTSequence` | `BTSequence` | `BTSequence()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 189 |
| `BTSequence` | `BTSequence` | `BTSequence(params BTNodeV2[] children)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 190 |
| `BTService` | `BTNode` | `T AddService<T>(T service) where T : BTService` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 603 |
| `BTService_Custom` | `BTService_Custom` | `BTService_Custom()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1224 |
| `BTService_Default` | `BTService_Default` | `BTService_Default()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1207 |
| `BTService_UpdateBlackboard` | `BTService_UpdateBlackboard` | `BTService_UpdateBlackboard()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1194 |
| `BTSimpleParallel` | `BTSimpleParallel` | `BTSimpleParallel()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 696 |
| `BTSwitch` | `BTSwitch` | `BTSwitch()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 866 |
| `BTTask` | `BTTask` | `BTTask(string name, Func<BTContext, BTNodeStatus> task)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 770 |
| `BTTask_ActorAction` | `BTTask_ActorAction` | `BTTask_ActorAction()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1487 |
| `BTTask_ClearBlackboardValue` | `BTTask_ClearBlackboardValue` | `BTTask_ClearBlackboardValue()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1413 |
| `BTTask_Log` | `BTTask_Log` | `BTTask_Log()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1542 |
| `BTTask_MoveTo` | `BTTask_MoveTo` | `BTTask_MoveTo()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1267 |
| `BTTask_PlayAnim` | `BTTask_PlayAnim` | `BTTask_PlayAnim()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1329 |
| `BTTask_RandomSelector` | `BTTask_RandomSelector` | `BTTask_RandomSelector()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1523 |
| `BTTask_RunBehaviorTree` | `BTTask_RunBehaviorTree` | `BTTask_RunBehaviorTree()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1453 |
| `BTTask_SetBlackboardValue` | `BTTask_SetBlackboardValue` | `BTTask_SetBlackboardValue()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1392 |
| `BTTask_SpawnActor` | `BTTask_SpawnActor` | `BTTask_SpawnActor()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1504 |
| `BTTask_TurnTo` | `BTTask_TurnTo` | `BTTask_TurnTo()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1433 |
| `BTTask_Wait` | `BTTask_Wait` | `BTTask_Wait()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1293 |
| `BTTask_WaitBlackboardTime` | `BTTask_WaitBlackboardTime` | `BTTask_WaitBlackboardTime()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1362 |
| `BTTimeout` | `BTTimeout` | `BTTimeout(float seconds, BTNodeV2? child = null) : base(child ?? new BTNoOp())` | `YamaEngine/AI/BehaviorTreeV2.cs` | 538 |
| `BTTree` | `BTTree` | `BTTree() : base()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1641 |
| `BTUntilSuccess` | `BTUntilSuccess` | `BTUntilSuccess(BTNodeV2? child = null, int maxAttempts = -1) : base(child ?? new BTNoOp())` | `YamaEngine/AI/BehaviorTreeV2.cs` | 656 |
| `BTWait` | `BTWait` | `BTWait(float seconds)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 711 |
| `BTWaitForCondition` | `BTWaitForCondition` | `BTWaitForCondition(Func<BTContext, bool> condition)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 736 |
| `BTWeightedRandomSelector` | `BTWeightedRandomSelector` | `BTWeightedRandomSelector()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 399 |
| `BTWeightedSelector` | `BTWeightedSelector` | `BTWeightedSelector()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 900 |
| `BTWhileLoop` | `BTWhileLoop` | `BTWhileLoop()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 818 |
| `BVNodeCount` | `NavMeshHeader` | `int BVNodeCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 41 |
| `BVNodeCount` | `NavMeshTileHeader` | `int BVNodeCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 136 |
| `Background` | `NPCPersona` | `string Background = "村庄商人"` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1153 |
| `Bake` | `NavMeshBaker` | `BakedNavMeshData Bake(EditableMesh mesh)` | `YamaEngine/AI/NavMeshBaker.cs` | 668 |
| `Bake` | `NavMeshBakerReal` | `NavMeshBakeResult Bake(NavMeshGeometry geometry, VoxelizationConfig config)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 490 |
| `BakeTimeMs` | `BakedNavMeshData` | `long BakeTimeMs` | `YamaEngine/AI/NavMeshBaker.cs` | 646 |
| `BakerCompactHeightfield` | `BakerCompactHeightfield` | `BakerCompactHeightfield(int width, int height, Vector3 bmin, Vector3 bmax, float cs, float ch)` | `YamaEngine/AI/NavMeshBaker.cs` | 252 |
| `BaseCost` | `GOAPActionV2` | `float BaseCost = 1f` | `YamaEngine/AI/GOAPPlanner.cs` | 131 |
| `BaseSystem` | `AdvancedNavigationSystem` | `NavigationSystem? BaseSystem` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1865 |
| `BaseTile` | `NavMeshTile` | `NavTile? BaseTile` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 259 |
| `BaseWeight` | `UtilityAction` | `float BaseWeight = 1f` | `YamaEngine/AI/UtilityAISystem.cs` | 180 |
| `BattleLine` | `TacticalReport` | `BattleLine? BattleLine` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 514 |
| `Behavior` | `MassAgent` | `MassBehaviorType Behavior` | `YamaEngine/AI/MassCrowdSystem.cs` | 139 |
| `BehaviorTreeInstance` | `AIController` | `BehaviorTreeInstance? BehaviorTreeInstance` | `YamaEngine/AI/AIControllerSystem.cs` | 930 |
| `BehaviorTreeV2` | `BehaviorTreeV2` | `BehaviorTreeV2()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 928 |
| `BehaviorTreeV2` | `BehaviorTreeV2` | `BehaviorTreeV2(string name)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 929 |
| `BehaviorType` | `FleeBehavior` | `override MassBehaviorType BehaviorType` | `YamaEngine/AI/MassCrowdSystem.cs` | 610 |
| `BehaviorType` | `FormationBehavior` | `override MassBehaviorType BehaviorType` | `YamaEngine/AI/MassCrowdSystem.cs` | 781 |
| `BehaviorType` | `MassBehaviorBase` | `abstract MassBehaviorType BehaviorType` | `YamaEngine/AI/MassCrowdSystem.cs` | 495 |
| `BehaviorType` | `MassGroup` | `MassBehaviorType BehaviorType` | `YamaEngine/AI/MassCrowdSystem.cs` | 1047 |
| `BehaviorType` | `MassSeekBehavior` | `override MassBehaviorType BehaviorType` | `YamaEngine/AI/MassCrowdSystem.cs` | 534 |
| `BehaviorType` | `MassWanderBehavior` | `override MassBehaviorType BehaviorType` | `YamaEngine/AI/MassCrowdSystem.cs` | 647 |
| `BehaviorType` | `PatrolBehavior` | `override MassBehaviorType BehaviorType` | `YamaEngine/AI/MassCrowdSystem.cs` | 674 |
| `BehaviorType` | `QueueBehavior` | `override MassBehaviorType BehaviorType` | `YamaEngine/AI/MassCrowdSystem.cs` | 713 |
| `BehaviorTypes` | `MassAgentChunk` | `readonly MassBehaviorType[] BehaviorTypes = new MassBehaviorType[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 192 |
| `BestItem` | `EQSResult` | `EQSQueryItem BestItem` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 111 |
| `BestMoveDirection` | `SwarmTacticalAnalyzer` | `Vector3 BestMoveDirection(Vector3 pos, float sampleRadius, int samples)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 551 |
| `BestScore` | `UtilityAIBrain` | `float BestScore` | `YamaEngine/AI/UtilityAISystem.cs` | 377 |
| `BezierSmooth` | `AdvancedPathSmoother` | `static List<Vector3> BezierSmooth(List<Vector3> path, int segmentsPerSpan = 8, float control = 0.3f)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1322 |
| `Bidirectional` | `NavMeshLink` | `bool Bidirectional = true` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 409 |
| `BiggestThreat` | `TacticalReport` | `ThreatAssessment BiggestThreat` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 508 |
| `BinaryMinHeap` | `BinaryMinHeap` | `BinaryMinHeap(int capacity)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 258 |
| `Bind` | `AdvancedNavigationSystem` | `void Bind(NavigationSystem baseSystem, EntityComponentSystem ecs)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1911 |
| `Bind` | `StateTreeInstance` | `bool Bind(StateTreeAsset asset)` | `YamaEngine/AI/StateTreeSystem.cs` | 1419 |
| `BindECS` | `NavigationSystem` | `void BindECS(EntityComponentSystem ecs)` | `YamaEngine/AI/NavigationSystem.cs` | 1436 |
| `BindEntity` | `MassCrowdSystem` | `int BindEntity(EntityComponentSystem ecs, int entityId, Vector3 pos)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1560 |
| `BindNavigation` | `MassCrowdSystem` | `void BindNavigation(NavigationSystem nav)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1551 |
| `BindNavigation` | `SmartObjectDatabase` | `void BindNavigation(NavigationSystem navigation)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 367 |
| `BindNavigation` | `SmartObjectsSystem` | `void BindNavigation(NavigationSystem navigation)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 806 |
| `BindNavigation` | `StateTreeSystem` | `void BindNavigation(NavigationSystem nav)` | `YamaEngine/AI/StateTreeSystem.cs` | 1889 |
| `BindNavigation` | `ZoneGraphSystem` | `void BindNavigation(NavigationSystem navigation)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1237 |
| `BindPhysics` | `SmartObjectDatabase` | `void BindPhysics(PhysicsWorld physics)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 364 |
| `BindPhysics` | `SmartObjectsSystem` | `void BindPhysics(PhysicsWorld physics)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 803 |
| `BindPhysics` | `StateTreeSystem` | `void BindPhysics(PhysicsWorld world)` | `YamaEngine/AI/StateTreeSystem.cs` | 1892 |
| `BindZoneGraph` | `MassCrowdSystem` | `void BindZoneGraph(ZoneGraphSystem zg)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1554 |
| `Blackboard` | `BTContext` | `Blackboard Blackboard` | `YamaEngine/AI/BehaviorTreeV2.cs` | 881 |
| `Blackboard` | `BTNodeContext` | `Blackboard? Blackboard` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 536 |
| `Blackboard` | `BehaviorTreeInstance` | `Blackboard Blackboard` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1654 |
| `Blackboard` | `Blackboard` | `Blackboard()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 359 |
| `Blackboard` | `BlackboardComponent` | `Blackboard? Blackboard` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 469 |
| `Blackboard` | `EQSContext` | `Blackboard Blackboard` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 74 |
| `Blackboard` | `StateTreeContext` | `Blackboard Blackboard` | `YamaEngine/AI/StateTreeSystem.cs` | 1332 |
| `Blackboard` | `StateTreeInstance` | `Blackboard Blackboard` | `YamaEngine/AI/StateTreeSystem.cs` | 1372 |
| `BlackboardCheck` | `BTBuilder` | `BTBuilder BlackboardCheck(string key, BlackboardKeyType type, BTBlackboardCheck.ComparisonOp op, object? expected = null)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1095 |
| `BlackboardComponent` | `BlackboardComponent` | `BlackboardComponent()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 477 |
| `BlackboardComponent` | `BlackboardComponent` | `BlackboardComponent(BTBlackboardDefinition definition)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 479 |
| `BlackboardCondition` | `BlackboardCondition` | `BlackboardCondition()` | `YamaEngine/AI/StateTreeSystem.cs` | 796 |
| `BlackboardDefinition` | `BehaviorTree` | `BTBlackboardDefinition BlackboardDefinition` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1594 |
| `BlackboardEntry` | `BlackboardEntry` | `BlackboardEntry(string key, BlackboardKeyType type)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 64 |
| `BlockedScore` | `EQSTest_Trace` | `float BlockedScore` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 480 |
| `Bmax` | `NavMeshBVNode` | `Vector3 Bmax` | `YamaEngine/AI/NavMeshQueryReal.cs` | 106 |
| `Bmax` | `NavMeshTile` | `Vector3 Bmax` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 283 |
| `BmaxZ` | `NavMeshTileHeader` | `float BmaxX, BmaxY, BmaxZ` | `YamaEngine/AI/NavMeshQueryReal.cs` | 139 |
| `Bmin` | `NavMeshBVNode` | `Vector3 Bmin` | `YamaEngine/AI/NavMeshQueryReal.cs` | 105 |
| `Bmin` | `NavMeshTile` | `Vector3 Bmin` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 281 |
| `BminZ` | `NavMeshTileHeader` | `float BminX, BminY, BminZ` | `YamaEngine/AI/NavMeshQueryReal.cs` | 138 |
| `Boid` | `Boid` | `Boid(int id, Vector3 pos)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 39 |
| `BoidFlock` | `BoidFlock` | `BoidFlock()` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 62 |
| `BoolValue` | `SetBlackboardTask` | `bool BoolValue` | `YamaEngine/AI/StateTreeSystem.cs` | 491 |
| `Bottom` | `CompactSpan` | `int Bottom` | `YamaEngine/AI/NavMeshBakingReal.cs` | 355 |
| `BottomY` | `CompactSpan` | `ushort BottomY` | `YamaEngine/AI/NavMeshBakingReal.cs` | 359 |
| `BoundEntityId` | `SmartObjectSlot` | `int BoundEntityId = -1` | `YamaEngine/AI/SmartObjectsSystem.cs` | 184 |
| `BoundNavigation` | `ZoneGraphSystem` | `NavigationSystem? BoundNavigation` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1210 |
| `BoundingRadius` | `NavPoly` | `float BoundingRadius` | `YamaEngine/AI/NavigationSystem.cs` | 107 |
| `Bounds` | `NavMeshModifierVolume` | `BoundingBox Bounds` | `YamaEngine/AI/NavigationMeshSystem.cs` | 203 |
| `BoundsMax` | `BakerCompactHeightfield` | `Vector3 BoundsMax` | `YamaEngine/AI/NavMeshBaker.cs` | 244 |
| `BoundsMax` | `CompactHeightfield` | `Vector3 BoundsMax` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 146 |
| `BoundsMax` | `GeneratedNavMesh` | `Vector3 BoundsMax` | `YamaEngine/AI/NavMeshGenerator.cs` | 216 |
| `BoundsMax` | `Heightfield` | `Vector3 BoundsMax` | `YamaEngine/AI/NavMeshGenerator.cs` | 95 |
| `BoundsMax` | `NavMeshTile` | `Vector3 BoundsMax` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 250 |
| `BoundsMax` | `NavTile` | `Vector3 BoundsMax` | `YamaEngine/AI/NavigationSystem.cs` | 170 |
| `BoundsMax` | `TileBvhNode` | `Vector3 BoundsMax` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 360 |
| `BoundsMax` | `VoxelHeightfield` | `Vector3 BoundsMax` | `YamaEngine/AI/NavMeshBaker.cs` | 142 |
| `BoundsMax` | `ZoneShape` | `Vector3 BoundsMax` | `YamaEngine/AI/ZoneGraphSystem.cs` | 440 |
| `BoundsMaxXZ` | `ZoneLane` | `Vector2 BoundsMaxXZ` | `YamaEngine/AI/ZoneGraphSystem.cs` | 405 |
| `BoundsMin` | `BakerCompactHeightfield` | `Vector3 BoundsMin` | `YamaEngine/AI/NavMeshBaker.cs` | 243 |
| `BoundsMin` | `CompactHeightfield` | `Vector3 BoundsMin` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 144 |
| `BoundsMin` | `GeneratedNavMesh` | `Vector3 BoundsMin` | `YamaEngine/AI/NavMeshGenerator.cs` | 215 |
| `BoundsMin` | `Heightfield` | `Vector3 BoundsMin` | `YamaEngine/AI/NavMeshGenerator.cs` | 94 |
| `BoundsMin` | `NavMeshTile` | `Vector3 BoundsMin` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 248 |
| `BoundsMin` | `NavTile` | `Vector3 BoundsMin` | `YamaEngine/AI/NavigationSystem.cs` | 168 |
| `BoundsMin` | `TileBvhNode` | `Vector3 BoundsMin` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 358 |
| `BoundsMin` | `VoxelHeightfield` | `Vector3 BoundsMin` | `YamaEngine/AI/NavMeshBaker.cs` | 141 |
| `BoundsMin` | `ZoneShape` | `Vector3 BoundsMin` | `YamaEngine/AI/ZoneGraphSystem.cs` | 438 |
| `BoundsMinXZ` | `ZoneLane` | `Vector2 BoundsMinXZ` | `YamaEngine/AI/ZoneGraphSystem.cs` | 390 |
| `BrakingWeight` | `ObstacleAvoidanceBehavior` | `float BrakingWeight = 0.2f` | `YamaEngine/AI/SteeringSystem.cs` | 318 |
| `Broadcast` | `AIMessage` | `void Broadcast(AITeamId teamId, AIMessage message)` | `YamaEngine/AI/AIControllerSystem.cs` | 841 |
| `BroadcastVariable` | `UtilityAIManager` | `void BroadcastVariable(string key, float value)` | `YamaEngine/AI/UtilityAISystem.cs` | 704 |
| `Build` | `AdvancedNavMeshGenerator` | `NavMeshData Build(Vector3[] vertices, int[] indices, Vector3 origin, Vector3 worldSize,` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 690 |
| `Build` | `BTBuilder` | `BehaviorTreeV2 Build()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1161 |
| `Build` | `BehaviorTreeBuilder` | `BehaviorTree Build()` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 76 |
| `Build` | `GOAPDomainBuilder` | `(GOAPPlannerV2 planner, List<GOAPGoalV2> goals) Build()` | `YamaEngine/AI/GOAPPlanner.cs` | 744 |
| `Build` | `LLMToBehaviorTree` | `static BehaviorTreeV2 Build(LLMBehaviorNode spec, Func<string, Func<BTContext, BTNodeStatus>> taskFactory, string treeName = "LLMTree")` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1074 |
| `Build` | `NavMeshBuildConfig` | `GeneratedNavMesh Build(NavMeshBuildGeometry geom, NavMeshBuildSettings? settings = null)` | `YamaEngine/AI/NavMeshGenerator.cs` | 459 |
| `Build` | `NavMeshBuildConfig` | `NavMeshData Build(Vector3[] vertices, int[] indices, Vector3 origin, Vector3 worldSize)` | `YamaEngine/AI/NavMeshGenerator.cs` | 513 |
| `Build` | `StateMachineBuilder` | `StateMachine<T> Build()` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 715 |
| `Build` | `VoxelizationStage` | `VoxelHeightfield Build(EditableMesh mesh)` | `YamaEngine/AI/NavMeshBaker.cs` | 291 |
| `Build` | `ZoneGraphBuilder` | `ZoneGraphData Build()` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1872 |
| `BuildBakerCompactHeightfield` | `VoxelizationStage` | `BakerCompactHeightfield BuildBakerCompactHeightfield(VoxelHeightfield hf)` | `YamaEngine/AI/NavMeshBaker.cs` | 484 |
| `BuildBehaviorPrompt` | `LLMToBehaviorTree` | `static string BuildBehaviorPrompt(string scenario, string goal)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1135 |
| `BuildBvh` | `NavMeshTile` | `void BuildBvh()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 297 |
| `BuildCompactHeightfield` | `NavMeshBakerReal` | `RcCompactHeightfield BuildCompactHeightfield(VoxelizationConfig config, RcHeightfield hf)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 902 |
| `BuildContours` | `NavMeshBakerReal` | `ContourSet BuildContours(VoxelizationConfig config, RcCompactHeightfield chf,` | `YamaEngine/AI/NavMeshBakingReal.cs` | 1413 |
| `BuildDetailMesh` | `NavMeshBuildSettings` | `bool BuildDetailMesh = true` | `YamaEngine/AI/NavMeshGenerator.cs` | 52 |
| `BuildDistanceField` | `NavMeshBakerReal` | `void BuildDistanceField(RcCompactHeightfield chf)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 1190 |
| `BuildFormation` | `SwarmCommander` | `void BuildFormation()` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 639 |
| `BuildFromTree` | `BTVisualGraph` | `void BuildFromTree(BehaviorTree tree)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1959 |
| `BuildLog` | `NavMeshBakeResult` | `string BuildLog` | `YamaEngine/AI/NavMeshBakingReal.cs` | 2234 |
| `BuildMessages` | `LLMProviderBase` | `static List<object> BuildMessages(LLMConversation conv)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 329 |
| `BuildNavMesh` | `AdvancedNavigationSystem` | `void BuildNavMesh(Vector3[] vertices, int[] indices, Vector3 origin, Vector3 worldSize,` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1924 |
| `BuildNavMesh` | `NavigationSystem` | `void BuildNavMesh(Vector3[] vertices, int[] indices, Vector3 origin, Vector3 worldSize,` | `YamaEngine/AI/NavigationSystem.cs` | 1454 |
| `BuildNavMeshWaypoints` | `ZoneGraphSystem` | `List<Vector3>? BuildNavMeshWaypoints(ZonePath path, Vector3 currentPos, int samplesPerLane = 3)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1279 |
| `BuildPolyMesh` | `NavMeshBakerReal` | `PolyMesh BuildPolyMesh(VoxelizationConfig config, List<int> verts, List<int> polys, int nconts)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 1710 |
| `BuildPolyMeshDetail` | `NavMeshBakerReal` | `PolyMeshDetail BuildPolyMeshDetail(VoxelizationConfig config, PolyMesh mesh,` | `YamaEngine/AI/NavMeshBakingReal.cs` | 2035 |
| `BuildRegions` | `NavMeshBakerReal` | `void BuildRegions(VoxelizationConfig config, RcCompactHeightfield chf)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 1251 |
| `BuildSpatialHash` | `GeneratedNavMesh` | `void BuildSpatialHash()` | `YamaEngine/AI/NavMeshGenerator.cs` | 232 |
| `BuildSpatialHash` | `ZoneGraphData` | `void BuildSpatialHash()` | `YamaEngine/AI/ZoneGraphSystem.cs` | 747 |
| `BvhRoot` | `NavMeshTile` | `int BvhRoot = -1` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 271 |
| `CacheDuration` | `EQSManager` | `float CacheDuration` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 819 |
| `CacheHits` | `NavMeshTileCache` | `int CacheHits` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 526 |
| `CacheMisses` | `NavMeshTileCache` | `int CacheMisses` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 528 |
| `CachePlan` | `GOAPMemory` | `void CachePlan(string goalKey, List<GOAPActionV2> plan, float currentTime)` | `YamaEngine/AI/GOAPPlanner.cs` | 680 |
| `CachedIndex` | `BlackboardKeySelector` | `int CachedIndex` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 126 |
| `CalcVoxelCounts` | `NavMeshBuildSettings` | `void CalcVoxelCounts(Vector3 min, Vector3 max, out int w, out int h, out int d)` | `YamaEngine/AI/NavMeshGenerator.cs` | 59 |
| `Calculate` | `AlignmentBehavior` | `override Vector3 Calculate(SteeringAgent agent, float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 465 |
| `Calculate` | `ArrivalBehavior` | `override Vector3 Calculate(SteeringAgent agent, float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 179 |
| `Calculate` | `CohesionBehavior` | `override Vector3 Calculate(SteeringAgent agent, float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 490 |
| `Calculate` | `EvadeBehavior` | `override Vector3 Calculate(SteeringAgent agent, float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 265 |
| `Calculate` | `FlowFieldFollowBehavior` | `override Vector3 Calculate(SteeringAgent agent, float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 535 |
| `Calculate` | `ObstacleAvoidanceBehavior` | `override Vector3 Calculate(SteeringAgent agent, float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 320 |
| `Calculate` | `OffsetPursuitBehavior` | `override Vector3 Calculate(SteeringAgent agent, float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 290 |
| `Calculate` | `PathFollowBehavior` | `override Vector3 Calculate(SteeringAgent agent, float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 565 |
| `Calculate` | `PursuitBehavior` | `override Vector3 Calculate(SteeringAgent agent, float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 244 |
| `Calculate` | `SeekBehavior` | `override Vector3 Calculate(SteeringAgent agent, float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 159 |
| `Calculate` | `SeparationBehavior` | `override Vector3 Calculate(SteeringAgent agent, float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 437 |
| `Calculate` | `SteeringBehaviorBase` | `abstract Vector3 Calculate(SteeringAgent agent, float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 141 |
| `Calculate` | `WallAvoidanceBehavior` | `override Vector3 Calculate(SteeringAgent agent, float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 371 |
| `Calculate` | `WanderBehavior` | `override Vector3 Calculate(SteeringAgent agent, float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 212 |
| `CalculateScore` | `UtilityAction` | `float CalculateScore(UtilityAIContext ctx)` | `YamaEngine/AI/UtilityAISystem.cs` | 209 |
| `Camouflage` | `EnhancedPerceptionTarget` | `float Camouflage = 1f;   // 伪装等级: 1=正常可见, <1=更难发现, >1=更易发现` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 60 |
| `CanBeDisabled` | `EQSTest` | `bool CanBeDisabled` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 412 |
| `CanBeInterrupted` | `GOAPGoal` | `bool CanBeInterrupted` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 487 |
| `CanExecute` | `GOAPActionV2` | `bool CanExecute(GOAPContext context)` | `YamaEngine/AI/GOAPPlanner.cs` | 155 |
| `CanExecute` | `UtilityAction` | `Func<UtilityAIContext, bool>? CanExecute` | `YamaEngine/AI/UtilityAISystem.cs` | 184 |
| `CanGenerate` | `NavMeshArea` | `bool CanGenerate` | `YamaEngine/AI/NavigationMeshSystem.cs` | 118 |
| `CanPass` | `ZoneTrafficSystem` | `bool CanPass(int laneId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1657 |
| `CanRun` | `UtilityAction` | `bool CanRun(UtilityAIContext ctx)` | `YamaEngine/AI/UtilityAISystem.cs` | 305 |
| `CanSee` | `LineOfSightField` | `bool CanSee(Vector3 target)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 448 |
| `Capacity` | `MassEntityManager` | `int Capacity` | `YamaEngine/AI/MassCrowdSystem.cs` | 275 |
| `Capacity` | `NavMeshTileCache` | `int Capacity` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 522 |
| `CarveNavMesh` | `NavMeshObstacle` | `bool CarveNavMesh` | `YamaEngine/AI/NavigationMeshSystem.cs` | 176 |
| `Ceil` | `RcMath` | `static float Ceil(float v)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 42 |
| `CellHeight` | `AdvancedNavMeshConfig` | `float CellHeight = 0.2f` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 56 |
| `CellHeight` | `BakerCompactHeightfield` | `float CellHeight` | `YamaEngine/AI/NavMeshBaker.cs` | 246 |
| `CellHeight` | `CompactHeightfield` | `float CellHeight` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 154 |
| `CellHeight` | `ContourSet` | `float CellHeight` | `YamaEngine/AI/NavMeshBakingReal.cs` | 414 |
| `CellHeight` | `GeneratedNavMesh` | `float CellSize, CellHeight` | `YamaEngine/AI/NavMeshGenerator.cs` | 218 |
| `CellHeight` | `Heightfield` | `float CellHeight` | `YamaEngine/AI/NavMeshGenerator.cs` | 97 |
| `CellHeight` | `NavMeshBakeConfig` | `float CellHeight = 0.2f` | `YamaEngine/AI/NavMeshBaker.cs` | 49 |
| `CellHeight` | `NavMeshBuildConfig` | `float CellHeight = 0.2f` | `YamaEngine/AI/NavMeshGenerator.cs` | 381 |
| `CellHeight` | `NavMeshData` | `float CellHeight = 0.2f` | `YamaEngine/AI/NavigationSystem.cs` | 209 |
| `CellHeight` | `NavMeshQueryData` | `float CellHeight` | `YamaEngine/AI/NavMeshQueryReal.cs` | 151 |
| `CellHeight` | `PolyMesh` | `float CellHeight` | `YamaEngine/AI/NavMeshBakingReal.cs` | 451 |
| `CellHeight` | `RcCompactHeightfield` | `float CellHeight` | `YamaEngine/AI/NavMeshBakingReal.cs` | 323 |
| `CellHeight` | `RcHeightfield` | `float CellHeight` | `YamaEngine/AI/NavMeshBakingReal.cs` | 252 |
| `CellHeight` | `VoxelHeightfield` | `float CellHeight` | `YamaEngine/AI/NavMeshBaker.cs` | 144 |
| `CellHeight` | `VoxelizationConfig` | `float CellHeight = 0.2f;          // Y轴的体素高度` | `YamaEngine/AI/NavMeshBakingReal.cs` | 208 |
| `CellSize` | `AdvancedNavMeshConfig` | `float CellSize = 0.3f` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 54 |
| `CellSize` | `BakerCompactHeightfield` | `float CellSize` | `YamaEngine/AI/NavMeshBaker.cs` | 245 |
| `CellSize` | `CompactHeightfield` | `float CellSize` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 152 |
| `CellSize` | `ContourSet` | `float CellSize` | `YamaEngine/AI/NavMeshBakingReal.cs` | 413 |
| `CellSize` | `EQSGenerator_Grid` | `float CellSize` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 277 |
| `CellSize` | `FlowField` | `readonly float CellSize` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 201 |
| `CellSize` | `FlowFieldFollowBehavior` | `float CellSize` | `YamaEngine/AI/SteeringSystem.cs` | 528 |
| `CellSize` | `GridGraph` | `float CellSize` | `YamaEngine/AI/PathfindingSystem.cs` | 883 |
| `CellSize` | `Heightfield` | `float CellSize` | `YamaEngine/AI/NavMeshGenerator.cs` | 96 |
| `CellSize` | `InfluenceMap` | `readonly float CellSize` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 444 |
| `CellSize` | `NavMeshBakeConfig` | `float CellSize = 0.3f` | `YamaEngine/AI/NavMeshBaker.cs` | 47 |
| `CellSize` | `NavMeshBuildConfig` | `float CellSize = 0.3f` | `YamaEngine/AI/NavMeshGenerator.cs` | 379 |
| `CellSize` | `NavMeshData` | `float CellSize = 0.3f` | `YamaEngine/AI/NavigationSystem.cs` | 207 |
| `CellSize` | `NavMeshQueryData` | `float CellSize` | `YamaEngine/AI/NavMeshQueryReal.cs` | 150 |
| `CellSize` | `PolyMesh` | `float CellSize` | `YamaEngine/AI/NavMeshBakingReal.cs` | 450 |
| `CellSize` | `RcCompactHeightfield` | `float CellSize` | `YamaEngine/AI/NavMeshBakingReal.cs` | 321 |
| `CellSize` | `RcHeightfield` | `float CellSize` | `YamaEngine/AI/NavMeshBakingReal.cs` | 250 |
| `CellSize` | `SmartObjectDatabase` | `float CellSize` | `YamaEngine/AI/SmartObjectsSystem.cs` | 350 |
| `CellSize` | `ThreatField` | `float CellSize` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 483 |
| `CellSize` | `VoxelHeightfield` | `float CellSize` | `YamaEngine/AI/NavMeshBaker.cs` | 143 |
| `CellSize` | `VoxelizationConfig` | `float CellSize = 0.3f;           // XZ平面的体素边长` | `YamaEngine/AI/NavMeshBakingReal.cs` | 207 |
| `CellSize` | `ZoneSpatialHash` | `float CellSize` | `YamaEngine/AI/ZoneGraphSystem.cs` | 529 |
| `Cells` | `CompactHeightfield` | `CompactSpan[,,] Cells` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 162 |
| `Cells` | `RcCompactHeightfield` | `List<CompactCell> Cells = new List<CompactCell>()` | `YamaEngine/AI/NavMeshBakingReal.cs` | 309 |
| `Center` | `NavMeshModifier` | `Vector3 Center` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 459 |
| `Center` | `NavPoly` | `Vector3 Center` | `YamaEngine/AI/NavigationSystem.cs` | 105 |
| `Center` | `SquadStatus` | `Vector3 Center` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 220 |
| `Center` | `SteeringObstacle` | `Vector3 Center` | `YamaEngine/AI/SteeringSystem.cs` | 91 |
| `CenterOnQuerier` | `EQSGenerator_Grid` | `bool CenterOnQuerier` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 280 |
| `CenterXZ` | `ZoneShape` | `Vector2 CenterXZ` | `YamaEngine/AI/ZoneGraphSystem.cs` | 512 |
| `ChangeFormationType` | `FormationSystem` | `void ChangeFormationType(int formationId, FormationType newType, float spacing)` | `YamaEngine/AI/FormationSystem.cs` | 642 |
| `Channel` | `EnhancedSense` | `EnhancedSenseChannel Channel` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 247 |
| `Channel` | `EnhancedStimulus` | `EnhancedSenseChannel Channel` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 81 |
| `ChaseRadius` | `AIAction_Chase` | `float ChaseRadius` | `YamaEngine/AI/AIControllerSystem.cs` | 231 |
| `ChatAsync` | `AnthropicProvider` | `override async Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 480 |
| `ChatAsync` | `ErnieProvider` | `override async Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 805 |
| `ChatAsync` | `LLMClient` | `Task<LLMResponse> ChatAsync(LLMConversation conv, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 981 |
| `ChatAsync` | `LLMProviderBase` | `abstract Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 324 |
| `ChatAsync` | `OllamaProvider` | `override async Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 603 |
| `ChatAsync` | `OpenAIProvider` | `override async Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 352 |
| `ChatAsync` | `QwenProvider` | `override async Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 687 |
| `Child` | `BTDecoratorV2` | `BTNodeV2? Child` | `YamaEngine/AI/BehaviorTreeV2.cs` | 163 |
| `Child` | `DecoratorNode` | `BehaviorNode? Child` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 169 |
| `Children` | `BTNode` | `List<BTNode> Children` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 556 |
| `ChokeSystem` | `SpatialReasoningSystem` | `ChokePointSystem ChokeSystem` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 664 |
| `Chunk` | `MassAgent` | `readonly MassAgentChunk Chunk` | `YamaEngine/AI/MassCrowdSystem.cs` | 101 |
| `ChunkCapacity` | `MassAgentChunk` | `const int ChunkCapacity = 256` | `YamaEngine/AI/MassCrowdSystem.cs` | 164 |
| `ChunkCount` | `MassEntityManager` | `int ChunkCount` | `YamaEngine/AI/MassCrowdSystem.cs` | 269 |
| `ChunkIndex` | `MassAgentChunk` | `int ChunkIndex` | `YamaEngine/AI/MassCrowdSystem.cs` | 209 |
| `Chunks` | `MassEntityManager` | `IReadOnlyList<MassAgentChunk> Chunks` | `YamaEngine/AI/MassCrowdSystem.cs` | 272 |
| `CircleRadius` | `Formation` | `float CircleRadius` | `YamaEngine/AI/CrowdSimulationReal.cs` | 890 |
| `CircleRadius` | `SwarmFormation` | `float CircleRadius = 4f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 358 |
| `Clamp` | `RcMath` | `static int Clamp(int v, int lo, int hi)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 46 |
| `Clamp` | `RcMath` | `static float Clamp(float v, float lo, float hi)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 47 |
| `ClampScore` | `EQSTest` | `float ClampScore(float score)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 436 |
| `ClampToCorridor` | `FunnelPortal` | `bool ClampToCorridor` | `YamaEngine/AI/PathSmoother.cs` | 42 |
| `Cleanup` | `BTComposite` | `override void Cleanup(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 673 |
| `Cleanup` | `BTDecorator` | `override void Cleanup(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 971 |
| `Cleanup` | `BTNode` | `virtual void Cleanup(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 582 |
| `Cleanup` | `BehaviorTreeInstance` | `void Cleanup()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1710 |
| `CleanupDestroyedUsers` | `SmartObjectDatabase` | `void CleanupDestroyedUsers(Predicate<int> entityExists)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 509 |
| `Clear` | `BTInstancePool` | `void Clear()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1928 |
| `Clear` | `BinaryMinHeap` | `void Clear()` | `YamaEngine/AI/NavMeshQueryReal.cs` | 352 |
| `Clear` | `Blackboard` | `void Clear()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 443 |
| `Clear` | `CrowdDebugData` | `void Clear()` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 804 |
| `Clear` | `CrowdManager` | `void Clear()` | `YamaEngine/AI/NavigationSystem.cs` | 831 |
| `Clear` | `EnhancedPerceptionComponent` | `void Clear()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 787 |
| `Clear` | `FunnelPortal` | `void Clear()` | `YamaEngine/AI/PathSmoother.cs` | 64 |
| `Clear` | `GOAPMemory` | `void Clear()` | `YamaEngine/AI/GOAPPlanner.cs` | 692 |
| `Clear` | `InfluenceMap` | `void Clear()` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 500 |
| `Clear` | `LLMConversation` | `void Clear()` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 192 |
| `Clear` | `LongTermMemory` | `void Clear()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 546 |
| `Clear` | `MassEntityManager` | `void Clear()` | `YamaEngine/AI/MassCrowdSystem.cs` | 437 |
| `Clear` | `MinHeap` | `void Clear()` | `YamaEngine/AI/PathfindingSystem.cs` | 121 |
| `Clear` | `NavMeshTileCache` | `void Clear()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 629 |
| `Clear` | `NavPath` | `void Clear()` | `YamaEngine/AI/NavigationMeshSystem.cs` | 310 |
| `Clear` | `ShortTermMemory` | `void Clear()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 485 |
| `Clear` | `ThreatField` | `void Clear()` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 533 |
| `Clear` | `ZoneGraphBuilder` | `void Clear()` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1884 |
| `Clear` | `ZoneSpatialHash` | `void Clear()` | `YamaEngine/AI/ZoneGraphSystem.cs` | 550 |
| `ClearActions` | `GOAPPlannerV2` | `void ClearActions()` | `YamaEngine/AI/GOAPPlanner.cs` | 307 |
| `ClearActions` | `UtilityAIBrain` | `void ClearActions()` | `YamaEngine/AI/UtilityAISystem.cs` | 390 |
| `ClearAgentTarget` | `CrowdSimulationSystem` | `void ClearAgentTarget(int agentId)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 427 |
| `ClearAll` | `AIMemory` | `void ClearAll()` | `YamaEngine/AI/AIControllerSystem.cs` | 773 |
| `ClearAll` | `AIPerceptionComponent` | `void ClearAll()` | `YamaEngine/AI/AIPerceptionSystem.cs` | 923 |
| `ClearAllBreakpoints` | `BTDebugger` | `void ClearAllBreakpoints()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 2025 |
| `ClearBehaviors` | `SteeringSystem` | `void ClearBehaviors(int agentId)` | `YamaEngine/AI/SteeringSystem.cs` | 648 |
| `ClearCache` | `EQSManager` | `void ClearCache()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 870 |
| `ClearCache` | `GOAPAgent` | `void ClearCache()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 889 |
| `ClearDynamicValues` | `Blackboard` | `void ClearDynamicValues()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 296 |
| `ClearExpiredCache` | `EQSManager` | `void ClearExpiredCache(float currentTime)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 876 |
| `ClearFrame` | `StateTreeDebugger` | `void ClearFrame()` | `YamaEngine/AI/StateTreeSystem.cs` | 1940 |
| `ClearObstacles` | `CrowdSimulationSystem` | `void ClearObstacles()` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 460 |
| `ClearObstacles` | `RVOSimulator` | `void ClearObstacles()` | `YamaEngine/AI/CrowdSimulationReal.cs` | 257 |
| `ClearPlan` | `GOAPAgent` | `void ClearPlan()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 881 |
| `ClearPool` | `BehaviorTreeManager` | `void ClearPool()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1866 |
| `ClearTargets` | `PerceptionComponent` | `void ClearTargets()` | `YamaEngine/AI/PerceptionSystem.cs` | 647 |
| `ClearValue` | `Blackboard` | `void ClearValue(string name)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 302 |
| `ClearValue` | `BlackboardComponent` | `void ClearValue(string keyName)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 513 |
| `Clone` | `BTDecorator` | `override BTNode Clone()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 977 |
| `Clone` | `BTNode` | `virtual BTNode Clone()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 637 |
| `Clone` | `BTService` | `virtual BTService Clone()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1179 |
| `Clone` | `BTWeightedSelector` | `override BTNode Clone()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 936 |
| `Clone` | `EQSGenerator` | `virtual EQSGenerator Clone()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 177 |
| `Clone` | `EQSQuery` | `EQSQuery Clone()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 787 |
| `Clone` | `EQSTest` | `virtual EQSTest Clone()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 441 |
| `Clone` | `EQSTest_Multiple` | `override EQSTest Clone()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 713 |
| `Clone` | `GOAPState` | `GOAPState Clone()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 138 |
| `Clone` | `Span` | `Span Clone()` | `YamaEngine/AI/NavMeshBakingReal.cs` | 288 |
| `Clone` | `WorldState` | `WorldState Clone()` | `YamaEngine/AI/GOAPPlanner.cs` | 63 |
| `ClosestPtPointSegment` | `RcMath` | `static float ClosestPtPointSegment(Vector2 p, Vector2 a, Vector2 b, out Vector2 closest)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 68 |
| `CohesionRadius` | `AgentGroup` | `float CohesionRadius = 3f` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 82 |
| `CohesionStrength` | `SwarmCommander` | `float CohesionStrength = 1f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 632 |
| `CohesionWeight` | `BoidFlock` | `float CohesionWeight = 1.0f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 53 |
| `CohesionWeight` | `NavCrowd` | `float CohesionWeight` | `YamaEngine/AI/NavigationMeshSystem.cs` | 529 |
| `CohesionWeight` | `SteeringBehaviorsConfig` | `float CohesionWeight = 1f` | `YamaEngine/AI/SteeringSystem.cs` | 118 |
| `Collect` | `CrowdDebugger` | `static CrowdDebugData Collect(CrowdSimulationSystem crowd)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 818 |
| `CollectSlots` | `SmartObjectDebugger` | `static List<SmartObjectDebugSlot> CollectSlots(SmartObjectDatabase db)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1532 |
| `CollisionCheck` | `SmoothMethod` | `Func<Vector3, bool>? CollisionCheck` | `YamaEngine/AI/PathSmoother.cs` | 363 |
| `ColumnCounts` | `CompactHeightfield` | `int[] ColumnCounts` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 142 |
| `ColumnHeads` | `CompactHeightfield` | `int[] ColumnHeads` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 130 |
| `ColumnOffsets` | `CompactHeightfield` | `int[] ColumnOffsets` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 140 |
| `Columns` | `EQSGenerator_Grid` | `int Columns` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 279 |
| `CombatMultiplier` | `DynamicSpacingModifier` | `float CombatMultiplier = 1.5f` | `YamaEngine/AI/FormationSystem.cs` | 311 |
| `Communication` | `AIController` | `AICommunication Communication` | `YamaEngine/AI/AIControllerSystem.cs` | 950 |
| `CompactField` | `NavMeshTile` | `CompactHeightfield? CompactField` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 262 |
| `CompactHeightfield` | `CompactHeightfield` | `CompactHeightfield(int width, int height)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 169 |
| `CompactHeightfield` | `CompactHeightfield` | `CompactHeightfield(int width, int height, int depth, int spanCount)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 184 |
| `CompareValue` | `BlackboardCondition` | `float CompareValue` | `YamaEngine/AI/StateTreeSystem.cs` | 788 |
| `CompleteAsync` | `AnthropicProvider` | `override Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 535 |
| `CompleteAsync` | `ErnieProvider` | `override Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 849 |
| `CompleteAsync` | `LLMClient` | `Task<LLMResponse> CompleteAsync(string prompt, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 984 |
| `CompleteAsync` | `LLMProviderBase` | `abstract Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 325 |
| `CompleteAsync` | `OllamaProvider` | `override Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 632 |
| `CompleteAsync` | `OpenAIProvider` | `override async Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 372 |
| `CompleteAsync` | `QwenProvider` | `override Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 731 |
| `CompletionTokens` | `LLMUsage` | `int CompletionTokens` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 109 |
| `ComponentCount` | `PerceptionSystem` | `int ComponentCount` | `YamaEngine/AI/PerceptionSystem.cs` | 672 |
| `Compute` | `LineOfSightField` | `void Compute()` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 423 |
| `ComputeAvoidance` | `NavAgent` | `Vector3 ComputeAvoidance(List<NavAgent> otherAgents, List<NavMeshObstacle> obstacles)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 480 |
| `ComputeAvoidanceForce` | `KaptchaAgent` | `Vector3 ComputeAvoidanceForce(List<RVOAgent> neighbors)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 771 |
| `ComputeAvoidanceVelocity` | `RVOAvoidance` | `static Vector2 ComputeAvoidanceVelocity(` | `YamaEngine/AI/MassCrowdSystem.cs` | 860 |
| `ComputeBounds` | `NavMeshGeometry` | `void ComputeBounds()` | `YamaEngine/AI/NavMeshBakingReal.cs` | 186 |
| `ComputeDT` | `KaptchaAgent` | `float ComputeDT(RVOAgent agent, float dt)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 763 |
| `ComputeFormationOffset` | `MassFormationManager` | `Vector3 ComputeFormationOffset(MassFormationType type, int index, int count, float spacing)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1115 |
| `ComputeNormals` | `NavMeshGeometry` | `void ComputeNormals()` | `YamaEngine/AI/NavMeshBakingReal.cs` | 170 |
| `ComputeORCAPlanes` | `RVOSimulator` | `void ComputeORCAPlanes()` | `YamaEngine/AI/CrowdSimulationReal.cs` | 362 |
| `ComputePathLength` | `PathfindingSystem` | `static float ComputePathLength(PathResult path)` | `YamaEngine/AI/PathfindingSystem.cs` | 1184 |
| `ComputePreferredVelocity` | `RVOAgent` | `void ComputePreferredVelocity(float dt)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 100 |
| `Con` | `CompactSpan` | `int[] Con = new int[MaxConnections]` | `YamaEngine/AI/NavMeshBakingReal.cs` | 377 |
| `Con0` | `CompactSpan` | `ushort Con0` | `YamaEngine/AI/NavMeshBakingReal.cs` | 369 |
| `Con1` | `CompactSpan` | `ushort Con1` | `YamaEngine/AI/NavMeshBakingReal.cs` | 371 |
| `Con2` | `CompactSpan` | `ushort Con2` | `YamaEngine/AI/NavMeshBakingReal.cs` | 373 |
| `Con3` | `CompactSpan` | `ushort Con3` | `YamaEngine/AI/NavMeshBakingReal.cs` | 375 |
| `Condition` | `AIStateTransition` | `Func<AIController, bool>? Condition` | `YamaEngine/AI/AIControllerSystem.cs` | 109 |
| `Condition` | `BTBuilder` | `BTBuilder Condition(Func<BTContext, bool> cond)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1055 |
| `Condition` | `BTCondition` | `Func<BTContext, bool> Condition` | `YamaEngine/AI/BehaviorTreeV2.cs` | 447 |
| `Condition` | `BTConditionalBranch` | `Func<BTNodeContext, bool>? Condition` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 733 |
| `Condition` | `BTWaitForCondition` | `Func<BTContext, bool> Condition` | `YamaEngine/AI/BehaviorTreeV2.cs` | 732 |
| `Condition` | `BehaviorTreeBuilder` | `BehaviorTreeBuilder Condition(string name, Func<bool> condition)` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 11 |
| `Condition` | `Transition` | `TransitionCondition<T>? Condition` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 49 |
| `ConditionCheck` | `BTDecorator` | `virtual bool ConditionCheck(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 958 |
| `ConditionCheck` | `Cooldown` | `override bool ConditionCheck(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1046 |
| `ConditionCheck` | `TimeLimit` | `override bool ConditionCheck(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1023 |
| `ConditionKey` | `BTWhileLoop` | `string ConditionKey` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 823 |
| `ConditionNode` | `ConditionNode` | `ConditionNode(string n, Func<bool> c)` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 100 |
| `Confidence` | `LongTermMemory` | `float Confidence(string typeTag, float currentTime)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 534 |
| `Config` | `AIPerceptionComponent` | `AIPerceptionConfig Config` | `YamaEngine/AI/AIPerceptionSystem.cs` | 703 |
| `Config` | `AdvancedNavMeshGenerator` | `AdvancedNavMeshConfig Config` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 670 |
| `Config` | `BakedNavMeshData` | `NavMeshBakeConfig? Config` | `YamaEngine/AI/NavMeshBaker.cs` | 635 |
| `Config` | `DamageSense` | `DamageConfig Config = DamageConfig.Default` | `YamaEngine/AI/PerceptionSystem.cs` | 437 |
| `Config` | `HearingSense` | `HearingConfig Config = HearingConfig.Default` | `YamaEngine/AI/PerceptionSystem.cs` | 304 |
| `Config` | `LLMClient` | `LLMConfig Config` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 910 |
| `Config` | `MassBehaviorContext` | `MassCrowdConfig Config = null!` | `YamaEngine/AI/MassCrowdSystem.cs` | 480 |
| `Config` | `MassCrowdSystem` | `MassCrowdConfig Config` | `YamaEngine/AI/MassCrowdSystem.cs` | 1514 |
| `Config` | `SmellSense` | `SmellConfig Config = SmellConfig.Default` | `YamaEngine/AI/PerceptionSystem.cs` | 369 |
| `Config` | `SteeringSystem` | `SteeringBehaviorsConfig Config` | `YamaEngine/AI/SteeringSystem.cs` | 615 |
| `Config` | `VisualSense` | `SightConfig Config = SightConfig.Default` | `YamaEngine/AI/PerceptionSystem.cs` | 237 |
| `Configure` | `AISense` | `virtual void Configure(AISenseConfig config)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 229 |
| `Configure` | `AISense_Damage` | `override void Configure(AISenseConfig config)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 500 |
| `Configure` | `AISense_Hearing` | `override void Configure(AISenseConfig config)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 406 |
| `Configure` | `AISense_Prediction` | `override void Configure(AISenseConfig config)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 628 |
| `Configure` | `AISense_Sight` | `override void Configure(AISenseConfig config)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 274 |
| `Configure` | `AISense_Touch` | `override void Configure(AISenseConfig config)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 573 |
| `CongestionThreshold` | `ZoneTrafficSystem` | `int CongestionThreshold = 8` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1549 |
| `ConnectLanes` | `ZoneGraphBuilder` | `void ConnectLanes(int fromId, int toId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1828 |
| `ConnectLanesBidirectional` | `ZoneGraphBuilder` | `void ConnectLanesBidirectional(int laneA, int laneB)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1840 |
| `ConnectedLanes` | `ZoneLane` | `List<int> ConnectedLanes` | `YamaEngine/AI/ZoneGraphSystem.cs` | 193 |
| `Connections` | `BTVisualGraph` | `List<BTVisualConnection> Connections` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1957 |
| `Consideration` | `Consideration` | `Consideration(string name, Func<UtilityAIContext, float> inputFn, ResponseCurve curve)` | `YamaEngine/AI/UtilityAISystem.cs` | 124 |
| `Contains` | `MinHeap` | `bool Contains(int node)` | `YamaEngine/AI/PathfindingSystem.cs` | 127 |
| `Contains` | `NavMeshModifier` | `bool Contains(Vector3 p)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 474 |
| `Contains` | `VelocityObstacle` | `bool Contains(Vector3 velocity)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 106 |
| `ContainsPoint` | `NavMeshModifierVolume` | `bool ContainsPoint(Vector3 point)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 209 |
| `ContainsPoint` | `NavMeshObstacle` | `bool ContainsPoint(Vector3 point, float margin = 0f)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 182 |
| `ContainsPoint` | `NavPoly` | `bool ContainsPoint(Vector3 point, NavTile tile)` | `YamaEngine/AI/NavigationSystem.cs` | 134 |
| `ContainsPoint` | `ZoneShape` | `bool ContainsPoint(Vector3 pos)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 478 |
| `ContainsPointXZ` | `ZoneLane` | `bool ContainsPointXZ(Vector3 pos)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 380 |
| `Content` | `LLMMessage` | `string Content = ""` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 88 |
| `Content` | `LLMResponse` | `string Content = ""` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 116 |
| `Context` | `BehaviorTreeInstance` | `BTNodeContext Context` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1656 |
| `ContextData` | `EQSQueryItem` | `Dictionary<string, object> ContextData` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 45 |
| `ContourMaxError` | `AdvancedNavMeshConfig` | `float ContourMaxError = 1.3f` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 74 |
| `ContourMaxError` | `NavMeshBuildSettings` | `float ContourMaxError = 1.2f` | `YamaEngine/AI/NavMeshGenerator.cs` | 46 |
| `ContourSet` | `NavMeshBakeResult` | `ContourSet ContourSet` | `YamaEngine/AI/NavMeshBakingReal.cs` | 2231 |
| `Contours` | `ContourSet` | `List<Contour> Contours = new List<Contour>()` | `YamaEngine/AI/NavMeshBakingReal.cs` | 409 |
| `CoolDown` | `BTBuilder` | `BTBuilder CoolDown(float seconds)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1087 |
| `CoolDown` | `GOAPGoalV2` | `float CoolDown = 0f` | `YamaEngine/AI/GOAPPlanner.cs` | 194 |
| `CoolDown` | `UtilityAction` | `float CoolDown = 0f` | `YamaEngine/AI/UtilityAISystem.cs` | 186 |
| `CoolDownSeconds` | `BTCoolDown` | `float CoolDownSeconds` | `YamaEngine/AI/BehaviorTreeV2.cs` | 566 |
| `Cooldown` | `BehaviorTreeBuilder` | `BehaviorTreeBuilder Cooldown(string name, float cooldown)` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 50 |
| `Cooldown` | `Cooldown` | `Cooldown()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1044 |
| `CooldownTime` | `Cooldown` | `float CooldownTime` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1041 |
| `CoordinateAttack` | `AIMessage` | `void CoordinateAttack(AITeamId teamId, YamaEngine.GameFramework.Actor sender,` | `YamaEngine/AI/AIControllerSystem.cs` | 881 |
| `CoordinateAttack` | `SwarmCommander` | `void CoordinateAttack(Vector3 target, int batchSize = 3)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 721 |
| `CornerRadius` | `PathCorridor` | `float CornerRadius` | `YamaEngine/AI/PathSmoother.cs` | 214 |
| `Cost` | `AIAction` | `float Cost` | `YamaEngine/AI/AIControllerSystem.cs` | 153 |
| `Cost` | `GOAPAction` | `float Cost` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 171 |
| `Cost` | `NavArea` | `float Cost = 1f` | `YamaEngine/AI/NavigationSystem.cs` | 25 |
| `Cost` | `NavMeshArea` | `float Cost` | `YamaEngine/AI/NavigationMeshSystem.cs` | 116 |
| `CostModifier` | `NavLink` | `float CostModifier = 1f` | `YamaEngine/AI/NavigationSystem.cs` | 66 |
| `CostModifier` | `NavMeshLink` | `float CostModifier = 1.0f` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 413 |
| `CostMultiplier` | `GOAPActionV2` | `Func<GOAPContext, float>? CostMultiplier` | `YamaEngine/AI/GOAPPlanner.cs` | 139 |
| `CostOverride` | `NavMeshModifierVolume` | `float CostOverride` | `YamaEngine/AI/NavigationMeshSystem.cs` | 206 |
| `Costs` | `GridGraph` | `float[] Costs` | `YamaEngine/AI/PathfindingSystem.cs` | 886 |
| `Count` | `BTRepeater` | `int Count = -1; // -1=无限` | `YamaEngine/AI/BehaviorTreeV2.cs` | 492 |
| `Count` | `BinaryMinHeap` | `int Count` | `YamaEngine/AI/NavMeshQueryReal.cs` | 256 |
| `Count` | `FlowHeap` | `int Count` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 305 |
| `Count` | `MinHeap` | `int Count` | `YamaEngine/AI/PathfindingSystem.cs` | 111 |
| `Count` | `UtilityAIManager` | `int Count` | `YamaEngine/AI/UtilityAISystem.cs` | 671 |
| `Count` | `WorldState` | `int Count` | `YamaEngine/AI/GOAPPlanner.cs` | 41 |
| `CountStates` | `SmartObjectDebugger` | `static void CountStates(SmartObjectDatabase db,` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1551 |
| `CoverAvailable` | `ConsiderationPresets` | `static Consideration CoverAvailable(Func<UtilityAIContext, float> coverFn)` | `YamaEngine/AI/UtilityAISystem.cs` | 554 |
| `CoverCheckDistance` | `EQSTest_Cover` | `float CoverCheckDistance` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 644 |
| `CoverCheckRadius` | `EQSTest_Cover` | `float CoverCheckRadius` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 645 |
| `CoverId` | `TacticalPosition` | `int CoverId` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 761 |
| `CoverPosition` | `AIAction_UseCover` | `Vector3 CoverPosition` | `YamaEngine/AI/AIControllerSystem.cs` | 422 |
| `CoverQuality` | `TacticalPosition` | `float CoverQuality` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 760 |
| `CoverSystem` | `CoverSystem` | `CoverSystem(ISpatialQuery spatial)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 112 |
| `CoverSystem` | `SpatialReasoningSystem` | `CoverSystem CoverSystem` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 662 |
| `CoverTarget` | `EngagementDecision` | `Vector3? CoverTarget` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 189 |
| `CoverageRatio` | `LineOfSightField` | `float CoverageRatio()` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 461 |
| `Create` | `NavMeshPolyRef` | `static NavMeshPolyRef Create(uint salt, int tile, int poly)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 63 |
| `CreateAgent` | `SteeringSystem` | `SteeringAgent CreateAgent(int id)` | `YamaEngine/AI/SteeringSystem.cs` | 626 |
| `CreateBattleLine` | `FormationSystem` | `Formation CreateBattleLine(Vector3 leaderPos, float leaderRot, int count)` | `YamaEngine/AI/FormationSystem.cs` | 622 |
| `CreateBlackboard` | `BTBlackboardDefinition` | `Blackboard CreateBlackboard()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 187 |
| `CreateClient` | `LLMConfigFactory` | `static LLMClient CreateClient(LLMConfig config)` | `YamaEngine/AI/LLMConfigFactory.cs` | 64 |
| `CreateFormation` | `FormationSystem` | `Formation CreateFormation(FormationType type, int slotCount, float spacing = 1.5f, string name = "")` | `YamaEngine/AI/FormationSystem.cs` | 490 |
| `CreateFormationFromTemplate` | `FormationSystem` | `Formation CreateFormationFromTemplate(FormationTemplate template, string name = "")` | `YamaEngine/AI/FormationSystem.cs` | 499 |
| `CreateGroup` | `CrowdSimulationSystem` | `AgentGroup CreateGroup(int groupId)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 466 |
| `CreateGroup` | `MassFormationManager` | `MassGroup CreateGroup(MassBehaviorType behavior, MassFormationType formation)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1076 |
| `CreateHeightfield` | `NavMeshBakerReal` | `RcHeightfield CreateHeightfield(VoxelizationConfig config, NavMeshGeometry geom)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 554 |
| `CreateInstance` | `BehaviorTree` | `BehaviorTreeInstance CreateInstance()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1600 |
| `CreateInstance` | `BehaviorTree` | `BehaviorTreeInstance CreateInstance(Blackboard sharedBlackboard)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1607 |
| `CreateInstance` | `BehaviorTreeManager` | `BehaviorTreeInstance? CreateInstance(Guid treeAssetId)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1790 |
| `CreateMarchingColumn` | `FormationSystem` | `Formation CreateMarchingColumn(Vector3 leaderPos, float leaderRot, int count)` | `YamaEngine/AI/FormationSystem.cs` | 613 |
| `CreateSquad` | `FormationSystem` | `Formation CreateSquad(Vector3 leaderPos, float leaderRot)` | `YamaEngine/AI/FormationSystem.cs` | 599 |
| `Cross2D` | `RcMath` | `static float Cross2D(Vector2 a, Vector2 b)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 83 |
| `CrouchTime` | `CoverInteraction` | `float CrouchTime = 0.4f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1154 |
| `Crowd` | `AdvancedNavigationSystem` | `AdvancedCrowdManager? Crowd` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1883 |
| `Crowd` | `NavigationSystem` | `CrowdManager? Crowd` | `YamaEngine/AI/NavigationSystem.cs` | 1317 |
| `CrowdAgent` | `CrowdAgent` | `CrowdAgent()` | `YamaEngine/AI/NavigationSystem.cs` | 765 |
| `CrowdAgent` | `CrowdAgent` | `CrowdAgent(int id)` | `YamaEngine/AI/NavigationSystem.cs` | 770 |
| `CrowdAgentCount` | `NavigationSystem` | `int CrowdAgentCount` | `YamaEngine/AI/NavigationSystem.cs` | 1343 |
| `CrowdAgentId` | `NavAgentComponent` | `int CrowdAgentId` | `YamaEngine/AI/NavigationSystem.cs` | 1282 |
| `CrowdManager` | `CrowdManager` | `CrowdManager(NavigationSystem navSystem)` | `YamaEngine/AI/NavigationSystem.cs` | 793 |
| `CrowdSimulationSystem` | `CrowdSimulationSystem` | `CrowdSimulationSystem()` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 395 |
| `CurrentAction` | `AIDecisionMaker` | `AIAction? CurrentAction` | `YamaEngine/AI/AIControllerSystem.cs` | 545 |
| `CurrentAction` | `GOAPAgent` | `GOAPAction? CurrentAction` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 675 |
| `CurrentAction` | `GOAPExecutor` | `GOAPActionV2? CurrentAction` | `YamaEngine/AI/GOAPPlanner.cs` | 462 |
| `CurrentAction` | `UtilityAIBrain` | `UtilityAction? CurrentAction` | `YamaEngine/AI/UtilityAISystem.cs` | 367 |
| `CurrentBehaviorTree` | `AIController` | `BehaviorTree? CurrentBehaviorTree` | `YamaEngine/AI/AIControllerSystem.cs` | 929 |
| `CurrentCorner` | `CrowdAgent` | `int CurrentCorner` | `YamaEngine/AI/NavigationSystem.cs` | 749 |
| `CurrentCornerIndex` | `NavPath` | `int CurrentCornerIndex` | `YamaEngine/AI/NavigationMeshSystem.cs` | 246 |
| `CurrentDifficulty` | `GameMasterAI` | `float CurrentDifficulty = 0.5f; // 0~1` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1359 |
| `CurrentGoal` | `GOAPExecutor` | `GOAPGoalV2? CurrentGoal` | `YamaEngine/AI/GOAPPlanner.cs` | 461 |
| `CurrentIdx` | `PathFollowBehavior` | `int CurrentIdx = 0` | `YamaEngine/AI/SteeringSystem.cs` | 560 |
| `CurrentLaneId` | `MassAgent` | `int CurrentLaneId` | `YamaEngine/AI/MassCrowdSystem.cs` | 145 |
| `CurrentLaneId` | `ZoneGraphComponent` | `int CurrentLaneId` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1174 |
| `CurrentLaneIds` | `MassAgentChunk` | `readonly int[] CurrentLaneIds = new int[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 198 |
| `CurrentObjective` | `SquadMember` | `TacticalObjective? CurrentObjective` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 213 |
| `CurrentPath` | `NavAgent` | `NavPath CurrentPath` | `YamaEngine/AI/NavigationMeshSystem.cs` | 369 |
| `CurrentPlan` | `GOAPAgent` | `Queue<GOAPAction>? CurrentPlan` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 672 |
| `CurrentPlan` | `GOAPExecutor` | `Queue<GOAPActionV2>? CurrentPlan` | `YamaEngine/AI/GOAPPlanner.cs` | 463 |
| `CurrentPolyRef` | `CrowdAgent` | `int CurrentPolyRef` | `YamaEngine/AI/NavigationSystem.cs` | 735 |
| `CurrentRootStateName` | `HierarchicalStateMachine` | `string CurrentRootStateName` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 527 |
| `CurrentScore` | `UtilityAction` | `float CurrentScore` | `YamaEngine/AI/UtilityAISystem.cs` | 198 |
| `CurrentState` | `BehaviorTreeInstance` | `BTNodeState CurrentState` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1657 |
| `CurrentState` | `StateMachine` | `State<T>? CurrentState` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 212 |
| `CurrentState` | `StateTreeContext` | `string CurrentState = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 1335 |
| `CurrentState` | `StateTreeDebugSnapshot` | `string CurrentState = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 2020 |
| `CurrentStateName` | `StateMachine` | `string CurrentStateName` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 209 |
| `CurrentStateName` | `StateTreeInstance` | `string CurrentStateName = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 1387 |
| `CurrentStateType` | `AIController` | `AIStateType CurrentStateType` | `YamaEngine/AI/AIControllerSystem.cs` | 922 |
| `CurrentTarget` | `PathFollowing` | `Vector3 CurrentTarget` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1988 |
| `CurrentTarget` | `SquadMember` | `int? CurrentTarget` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 212 |
| `CurrentTask` | `SwarmCommander` | `SwarmTask? CurrentTask` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 633 |
| `CurrentTime` | `EQSContext` | `float CurrentTime` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 76 |
| `CurrentTime` | `GOAPContext` | `float CurrentTime` | `YamaEngine/AI/GOAPPlanner.cs` | 233 |
| `CurrentTime` | `PerceptionComponent` | `float CurrentTime` | `YamaEngine/AI/PerceptionSystem.cs` | 506 |
| `CurrentTime` | `UtilityAIContext` | `float CurrentTime` | `YamaEngine/AI/UtilityAISystem.cs` | 333 |
| `CurrentWaypoint` | `PathFollowing` | `int CurrentWaypoint` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1979 |
| `Curve` | `Consideration` | `ResponseCurve Curve` | `YamaEngine/AI/UtilityAISystem.cs` | 116 |
| `CurveType` | `EQSTest` | `EQSCurveType CurveType` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 411 |
| `Custom` | `ResponseCurve` | `static ResponseCurve Custom(Func<float, float> fn)` | `YamaEngine/AI/UtilityAISystem.cs` | 78 |
| `CustomFn` | `ResponseCurve` | `Func<float, float>? CustomFn` | `YamaEngine/AI/UtilityAISystem.cs` | 55 |
| `CustomOffset` | `Formation` | `Vector3 CustomOffset` | `YamaEngine/AI/CrowdSimulationReal.cs` | 891 |
| `DStarLitePathfinder` | `DStarLitePathfinder` | `DStarLitePathfinder(IPathGraph graph)` | `YamaEngine/AI/PathfindingSystem.cs` | 527 |
| `DamageAmount` | `GOAPAction_Attack` | `float DamageAmount` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 257 |
| `DamageConfig` | `AIPerceptionConfig` | `AISenseConfig DamageConfig` | `YamaEngine/AI/AIPerceptionSystem.cs` | 190 |
| `DamageDealt` | `PlayerBehaviorSnapshot` | `float DamageDealt` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1341 |
| `DamageRange` | `AISense_Damage` | `float DamageRange` | `YamaEngine/AI/AIPerceptionSystem.cs` | 486 |
| `DamageSense` | `DamageSense` | `DamageSense()` | `YamaEngine/AI/PerceptionSystem.cs` | 440 |
| `DamageTaken` | `PlayerBehaviorSnapshot` | `float DamageTaken` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1342 |
| `DamageThreshold` | `DamageConfig` | `float DamageThreshold` | `YamaEngine/AI/PerceptionSystem.cs` | 204 |
| `Data` | `AIMessage` | `Dictionary<string, object> Data` | `YamaEngine/AI/AIControllerSystem.cs` | 810 |
| `Data` | `NavMesh` | `NavMeshQueryData Data` | `YamaEngine/AI/NavMeshQueryReal.cs` | 413 |
| `Database` | `BTTask_UseSmartObject` | `SmartObjectDatabase? Database` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1369 |
| `Database` | `SmartObjectsSystem` | `SmartObjectDatabase Database` | `YamaEngine/AI/SmartObjectsSystem.cs` | 787 |
| `DeactivateInstance` | `BehaviorTreeManager` | `void DeactivateInstance(BehaviorTreeInstance instance)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1829 |
| `Deaths` | `PlayerBehaviorSnapshot` | `int Deaths` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1340 |
| `DebugBuildTimeMs` | `NavMeshBuildConfig` | `float DebugBuildTimeMs` | `YamaEngine/AI/NavMeshGenerator.cs` | 418 |
| `DebugColor` | `NavMeshArea` | `Vector3 DebugColor` | `YamaEngine/AI/NavigationMeshSystem.cs` | 120 |
| `DebugContourCount` | `NavMeshBuildConfig` | `int DebugContourCount` | `YamaEngine/AI/NavMeshGenerator.cs` | 417 |
| `DebugDraw` | `AISense` | `virtual void DebugDraw(AIPerceptionComponent perceptionComponent,` | `YamaEngine/AI/AIPerceptionSystem.cs` | 232 |
| `DebugDraw` | `AISenseConfig` | `bool DebugDraw` | `YamaEngine/AI/AIPerceptionSystem.cs` | 172 |
| `DebugDraw` | `AISense_Hearing` | `override void DebugDraw(AIPerceptionComponent perceptionComponent,` | `YamaEngine/AI/AIPerceptionSystem.cs` | 467 |
| `DebugDraw` | `AISense_Sight` | `override void DebugDraw(AIPerceptionComponent perceptionComponent,` | `YamaEngine/AI/AIPerceptionSystem.cs` | 341 |
| `DebugDraw` | `EnhancedHearingSense` | `override void DebugDraw(EnhancedPerceptionComponent comp, PerceptionDebugDraw draw)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 337 |
| `DebugDraw` | `EnhancedPerceptionComponent` | `PerceptionDebugDraw? DebugDraw` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 679 |
| `DebugDraw` | `EnhancedSense` | `virtual void DebugDraw(EnhancedPerceptionComponent comp, PerceptionDebugDraw draw)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 250 |
| `DebugDraw` | `EnhancedSightSense` | `override void DebugDraw(EnhancedPerceptionComponent comp, PerceptionDebugDraw draw)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 286 |
| `DebugDraw` | `EnhancedSmellSense` | `override void DebugDraw(EnhancedPerceptionComponent comp, PerceptionDebugDraw draw)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 397 |
| `DebugDraw` | `EnhancedTouchSense` | `override void DebugDraw(EnhancedPerceptionComponent comp, PerceptionDebugDraw draw)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 433 |
| `DebugEnabled` | `EnhancedPerceptionComponent` | `bool DebugEnabled` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 678 |
| `DebugRegionCount` | `NavMeshBuildConfig` | `int DebugRegionCount` | `YamaEngine/AI/NavMeshGenerator.cs` | 416 |
| `DebugSpanCount` | `NavMeshBuildConfig` | `int DebugSpanCount` | `YamaEngine/AI/NavMeshGenerator.cs` | 414 |
| `DebugWalkableSpanCount` | `NavMeshBuildConfig` | `int DebugWalkableSpanCount` | `YamaEngine/AI/NavMeshGenerator.cs` | 415 |
| `Debugger` | `StateTreeSystem` | `StateTreeDebugger Debugger` | `YamaEngine/AI/StateTreeSystem.cs` | 1807 |
| `Decay` | `ExplorationMap` | `override void Decay(float dt)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 522 |
| `Decay` | `InfluenceMap` | `virtual void Decay(float dt)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 479 |
| `Decay` | `ThreatField` | `void Decay(float rate)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 525 |
| `DecayRate` | `InfluenceMap` | `float DecayRate = 0.5f; // 每秒指数衰减系数` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 447 |
| `Deceleration` | `ArrivalBehavior` | `float Deceleration = 1f; // 1=fast, 2=normal, 3=slow` | `YamaEngine/AI/SteeringSystem.cs` | 177 |
| `Deceleration` | `NavAgentProperties` | `float Deceleration` | `YamaEngine/AI/NavigationMeshSystem.cs` | 342 |
| `DecideBestAction` | `AIDecisionMaker` | `AIAction? DecideBestAction(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 571 |
| `DecisionInterval` | `UtilityAIBrain` | `float DecisionInterval = 0.2f` | `YamaEngine/AI/UtilityAISystem.cs` | 369 |
| `DecisionMaker` | `AIController` | `AIDecisionMaker DecisionMaker` | `YamaEngine/AI/AIControllerSystem.cs` | 942 |
| `DecoratorNode` | `DecoratorNode` | `DecoratorNode(string n, Func<BehaviorNode, BehaviorStatus> d)` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 170 |
| `Decorators` | `BTNode` | `List<BTDecorator> Decorators` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 558 |
| `DecreaseKey` | `BinaryMinHeap` | `void DecreaseKey(AStarNode node, float newTotal)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 296 |
| `DeepSeek` | `LLMConfigFactory` | `static LLMConfig DeepSeek(string apiKey, string model = "deepseek-chat")` | `YamaEngine/AI/LLMConfigFactory.cs` | 30 |
| `Default` | `CrowdAgentParams` | `static CrowdAgentParams Default` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 48 |
| `Default` | `DamageConfig` | `static DamageConfig Default` | `YamaEngine/AI/PerceptionSystem.cs` | 206 |
| `Default` | `HearingConfig` | `static HearingConfig Default` | `YamaEngine/AI/PerceptionSystem.cs` | 178 |
| `Default` | `NavArea` | `static NavArea Default` | `YamaEngine/AI/NavigationSystem.cs` | 32 |
| `Default` | `PathfindingOptions` | `static PathfindingOptions Default` | `YamaEngine/AI/PathfindingSystem.cs` | 87 |
| `Default` | `SightConfig` | `static SightConfig Default` | `YamaEngine/AI/PerceptionSystem.cs` | 158 |
| `Default` | `SmellConfig` | `static SmellConfig Default` | `YamaEngine/AI/PerceptionSystem.cs` | 193 |
| `DefaultAgentRadius` | `MassCrowdConfig` | `float DefaultAgentRadius = 0.4f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1475 |
| `DefaultAreaCost` | `NavQueryFilter` | `float DefaultAreaCost = 1f` | `YamaEngine/AI/NavigationSystem.cs` | 283 |
| `DefaultEndpoint` | `LLMProviderBase` | `static string DefaultEndpoint(LLMPlatform p)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 314 |
| `DefaultFilter` | `DefaultFilter` | `DefaultFilter()` | `YamaEngine/AI/NavMeshQueryReal.cs` | 196 |
| `DefaultForgetTime` | `AIMemory` | `float DefaultForgetTime` | `YamaEngine/AI/AIControllerSystem.cs` | 645 |
| `DefaultIndex` | `BTSwitch` | `int DefaultIndex` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 864 |
| `DefaultLoopCount` | `BTForLoop` | `int DefaultLoopCount` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 765 |
| `DefaultMaxSpeed` | `MassCrowdConfig` | `float DefaultMaxSpeed = 1.4f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1477 |
| `DefaultOptions` | `PathfindingSystem` | `PathfindingOptions DefaultOptions` | `YamaEngine/AI/PathfindingSystem.cs` | 1080 |
| `DefaultValue` | `BTBlackboardKeyDef` | `object? DefaultValue` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 107 |
| `DefaultValue` | `GOAPStateKey` | `object? DefaultValue` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 49 |
| `DefaultWalkable` | `NavMeshArea` | `static NavMeshArea DefaultWalkable` | `YamaEngine/AI/NavigationMeshSystem.cs` | 122 |
| `Definition` | `Blackboard` | `BTBlackboardDefinition? Definition` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 213 |
| `Definition` | `BlackboardComponent` | `BTBlackboardDefinition? Definition` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 475 |
| `DeltaTime` | `BTContext` | `float DeltaTime` | `YamaEngine/AI/BehaviorTreeV2.cs` | 882 |
| `DeltaTime` | `BTNodeContext` | `float DeltaTime` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 537 |
| `DeltaTime` | `EQSContext` | `float DeltaTime` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 78 |
| `DeltaTime` | `StateTreeContext` | `float DeltaTime` | `YamaEngine/AI/StateTreeSystem.cs` | 1314 |
| `DensityExceeds` | `MassCrowdSpawner` | `bool DensityExceeds(Vector3 center, float radius, int maxCount)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1295 |
| `Depth` | `CompactHeightfield` | `int Depth` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 128 |
| `Depth` | `GOAPNode` | `int Depth` | `YamaEngine/AI/GOAPPlanner.cs` | 272 |
| `Depth` | `Heightfield` | `int Depth` | `YamaEngine/AI/NavMeshGenerator.cs` | 93 |
| `Description` | `BTNode` | `string Description` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 554 |
| `Description` | `BehaviorTree` | `string Description` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1595 |
| `Description` | `GameEvent` | `string Description` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1351 |
| `Description` | `QuestObjective` | `string Description = ""` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1250 |
| `Description` | `QuestSpec` | `string Description = ""` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1259 |
| `Description` | `State` | `string Description` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 98 |
| `Description` | `TacticalObjective` | `string Description` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 162 |
| `Deserialize` | `Blackboard` | `void Deserialize(Dictionary<string, object> dict)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 338 |
| `Deserialize` | `GOAPState` | `void Deserialize(Dictionary<string, object> data)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 150 |
| `Deserialize` | `NavMeshBuildConfig` | `GeneratedNavMesh Deserialize(byte[] data)` | `YamaEngine/AI/NavMeshGenerator.cs` | 1662 |
| `DesiredLaneId` | `ZoneGraphComponent` | `int DesiredLaneId` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1178 |
| `DesiredState` | `GOAPGoal` | `Dictionary<string, object> DesiredState` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 485 |
| `DesiredVelocities` | `MassAgentChunk` | `readonly Vector3[] DesiredVelocities = new Vector3[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 174 |
| `DesiredVelocity` | `CrowdAgent` | `Vector3 DesiredVelocity` | `YamaEngine/AI/NavigationSystem.cs` | 717 |
| `DesiredVelocity` | `MassAgent` | `Vector3 DesiredVelocity` | `YamaEngine/AI/MassCrowdSystem.cs` | 124 |
| `DesiredVelocity` | `RVOAgent` | `Vector3 DesiredVelocity` | `YamaEngine/AI/CrowdSimulationReal.cs` | 60 |
| `DesiredVelocity` | `SteeringAgent` | `Vector3 DesiredVelocity` | `YamaEngine/AI/SteeringSystem.cs` | 55 |
| `Despawn` | `MassCrowdSpawner` | `void Despawn(int agentId)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1287 |
| `Detail` | `NavMeshTile` | `DetailedMesh? Detail` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 265 |
| `DetailMeshCount` | `NavMeshHeader` | `int DetailMeshCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 38 |
| `DetailMeshCount` | `NavMeshTileHeader` | `int DetailMeshCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 133 |
| `DetailSampleDist` | `NavMeshBakeConfig` | `float DetailSampleDist = 6.0f` | `YamaEngine/AI/NavMeshBaker.cs` | 79 |
| `DetailSampleDist` | `NavMeshBuildSettings` | `float DetailSampleDist = 6f` | `YamaEngine/AI/NavMeshGenerator.cs` | 54 |
| `DetailSampleDist` | `VoxelizationConfig` | `float DetailSampleDist = 6.0f;   // 细节采样距离` | `YamaEngine/AI/NavMeshBakingReal.cs` | 223 |
| `DetailSampleMaxError` | `NavMeshBakeConfig` | `float DetailSampleMaxError = 1.0f` | `YamaEngine/AI/NavMeshBaker.cs` | 81 |
| `DetailSampleMaxError` | `NavMeshBuildSettings` | `float DetailSampleMaxError = 0.1f` | `YamaEngine/AI/NavMeshGenerator.cs` | 56 |
| `DetailSampleMaxError` | `VoxelizationConfig` | `float DetailSampleMaxError = 1.0f; // 细节采样最大误差` | `YamaEngine/AI/NavMeshBakingReal.cs` | 224 |
| `DetailTriCount` | `NavMeshHeader` | `int DetailTriCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 40 |
| `DetailTriCount` | `NavMeshTileHeader` | `int DetailTriCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 135 |
| `DetailTriangles` | `GeneratedNavMesh` | `NavDetailTriangle[] DetailTriangles = Array.Empty<NavDetailTriangle>()` | `YamaEngine/AI/NavMeshGenerator.cs` | 228 |
| `DetailVertCount` | `NavMeshHeader` | `int DetailVertCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 39 |
| `DetailVertCount` | `NavMeshTileHeader` | `int DetailVertCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 134 |
| `DetailVertices` | `GeneratedNavMesh` | `Vector3[] DetailVertices = Array.Empty<Vector3>()` | `YamaEngine/AI/NavMeshGenerator.cs` | 226 |
| `DetectionLength` | `ObstacleAvoidanceBehavior` | `float DetectionLength = 3f` | `YamaEngine/AI/SteeringSystem.cs` | 317 |
| `DetectionRange` | `SteeringWall` | `float DetectionRange = 2f` | `YamaEngine/AI/SteeringSystem.cs` | 102 |
| `Dijkstra` | `Pathfinding` | `static List<int>? Dijkstra(NavMeshData navData, int startPolyRef, int endPolyRef,` | `YamaEngine/AI/NavigationSystem.cs` | 399 |
| `Direction` | `AIStimulus` | `Vector3 Direction` | `YamaEngine/AI/AIPerceptionSystem.cs` | 99 |
| `Direction` | `EnhancedStimulus` | `Vector3 Direction` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 83 |
| `Direction` | `PerceptionTarget` | `Vector3 Direction` | `YamaEngine/AI/PerceptionSystem.cs` | 128 |
| `Direction` | `RVOObstacle` | `Vector2 Direction` | `YamaEngine/AI/CrowdSimulationReal.cs` | 142 |
| `Direction` | `ZoneLane` | `ZoneLaneDirection Direction` | `YamaEngine/AI/ZoneGraphSystem.cs` | 191 |
| `DirtyTileCount` | `DynamicNavMesh` | `int DirtyTileCount` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1427 |
| `DirtyTileCount` | `DynamicNavModifier` | `int DirtyTileCount` | `YamaEngine/AI/NavigationSystem.cs` | 1185 |
| `DisableNavigation` | `NavMeshModifierVolume` | `bool DisableNavigation` | `YamaEngine/AI/NavigationMeshSystem.cs` | 205 |
| `Dispose` | `NavigationSystem` | `void Dispose()` | `YamaEngine/AI/NavigationSystem.cs` | 1404 |
| `Dist` | `CompactHeightfield` | `ushort[] Dist` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 164 |
| `Dist` | `RcCompactHeightfield` | `List<int> Dist = new List<int>()` | `YamaEngine/AI/NavMeshBakingReal.cs` | 315 |
| `Dist0` | `CompactSpan` | `ushort Dist0` | `YamaEngine/AI/NavMeshBakingReal.cs` | 367 |
| `Distance` | `DistanceCondition` | `float Distance = 5f` | `YamaEngine/AI/StateTreeSystem.cs` | 838 |
| `Distance` | `PerceptionTarget` | `float Distance` | `YamaEngine/AI/PerceptionSystem.cs` | 126 |
| `Distance` | `SmartObjectQueryResult` | `readonly float Distance` | `YamaEngine/AI/SmartObjectsSystem.cs` | 304 |
| `Distance` | `ThreatAssessment` | `float Distance` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 107 |
| `DistanceCondition` | `DistanceCondition` | `DistanceCondition()` | `YamaEngine/AI/StateTreeSystem.cs` | 840 |
| `DistanceTo` | `WorldState` | `int DistanceTo(WorldState other)` | `YamaEngine/AI/GOAPPlanner.cs` | 74 |
| `Dot2D` | `RcMath` | `static float Dot2D(Vector2 a, Vector2 b)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 86 |
| `Draw` | `AIPerceptionDebug` | `void Draw(AIPerceptionComponent perceptionComponent)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 1023 |
| `DrawAgent` | `NavMeshDebug` | `void DrawAgent(NavAgent agent)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 676 |
| `DrawBox` | `NavMeshDebug` | `Action<Vector3, Vector3> DrawBox` | `YamaEngine/AI/NavigationMeshSystem.cs` | 633 |
| `DrawLine` | `AIPerceptionDebug` | `Action<string, Vector3, Vector3> DrawLine` | `YamaEngine/AI/AIPerceptionSystem.cs` | 1019 |
| `DrawLine` | `NavMeshDebug` | `Action<string, Vector3, Vector3> DrawLine` | `YamaEngine/AI/NavigationMeshSystem.cs` | 631 |
| `DrawNavMesh` | `NavMeshDebug` | `void DrawNavMesh(NavMesh navMesh)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 636 |
| `DrawSphere` | `AIPerceptionDebug` | `Action<Vector3, float, Vector3> DrawSphere` | `YamaEngine/AI/AIPerceptionSystem.cs` | 1020 |
| `DrawSphere` | `NavMeshDebug` | `Action<Vector3, float, Vector3> DrawSphere` | `YamaEngine/AI/NavigationMeshSystem.cs` | 632 |
| `DropScent` | `EnhancedSmellSense` | `void DropScent(int targetId, Vector3 pos, float time)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 352 |
| `Dt` | `MassBehaviorContext` | `float Dt` | `YamaEngine/AI/MassCrowdSystem.cs` | 484 |
| `Duration` | `PlayAnimationStateTask` | `float Duration = 1f` | `YamaEngine/AI/StateTreeSystem.cs` | 579 |
| `Duration` | `ShortTermMemory` | `float Duration = 5f` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 452 |
| `Duration` | `TimerCondition` | `float Duration = 2f` | `YamaEngine/AI/StateTreeSystem.cs` | 958 |
| `Dynamic` | `AdvancedNavigationSystem` | `DynamicNavMesh? Dynamic` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1880 |
| `DynamicNavMesh` | `DynamicNavMesh` | `DynamicNavMesh(NavMeshData data, AdvancedNavMeshGenerator generator,` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1434 |
| `DynamicNavModifier` | `DynamicNavModifier` | `DynamicNavModifier(NavMeshData data, NavMeshGenerator generator)` | `YamaEngine/AI/NavigationSystem.cs` | 1187 |
| `DynamicPriority` | `GOAPGoalV2` | `Func<GOAPContext, float>? DynamicPriority` | `YamaEngine/AI/GOAPPlanner.cs` | 190 |
| `DynamicSpacingModifier` | `DynamicSpacingModifier` | `DynamicSpacingModifier(Func<bool> isCombat)` | `YamaEngine/AI/FormationSystem.cs` | 313 |
| `ECS` | `BTContext` | `YamaEngine.ECS.EntityComponentSystem? ECS` | `YamaEngine/AI/BehaviorTreeV2.cs` | 888 |
| `ECS` | `StateTreeContext` | `EntityComponentSystem? ECS` | `YamaEngine/AI/StateTreeSystem.cs` | 1320 |
| `EQSContext` | `EQSContext` | `EQSContext()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 88 |
| `EQSGenerator_ActorsInRadius` | `EQSGenerator_ActorsInRadius` | `EQSGenerator_ActorsInRadius()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 217 |
| `EQSGenerator_AllActorsOfClass` | `EQSGenerator_AllActorsOfClass` | `EQSGenerator_AllActorsOfClass()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 189 |
| `EQSGenerator_AlongPath` | `EQSGenerator_AlongPath` | `EQSGenerator_AlongPath()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 320 |
| `EQSGenerator_CurrentLocation` | `EQSGenerator_CurrentLocation` | `EQSGenerator_CurrentLocation()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 361 |
| `EQSGenerator_Grid` | `EQSGenerator_Grid` | `EQSGenerator_Grid()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 282 |
| `EQSGenerator_PointsInRadius` | `EQSGenerator_PointsInRadius` | `EQSGenerator_PointsInRadius()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 249 |
| `EQSQuery` | `AIController` | `EQSQuery? EQSQuery` | `YamaEngine/AI/AIControllerSystem.cs` | 1220 |
| `EQSQueryItem` | `EQSQueryItem` | `EQSQueryItem()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 49 |
| `EQSQueryItem` | `EQSQueryItem` | `EQSQueryItem(Vector3 position, YamaEngine.GameFramework.Actor actor = null)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 51 |
| `EQSResult` | `EQSResult` | `EQSResult()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 117 |
| `EQSTest` | `EQSQuery` | `T AddTest<T>(T test) where T : EQSTest` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 780 |
| `EQSTest_Angle` | `EQSTest_Angle` | `EQSTest_Angle()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 532 |
| `EQSTest_Blackboard` | `EQSTest_Blackboard` | `EQSTest_Blackboard()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 581 |
| `EQSTest_Cover` | `EQSTest_Cover` | `EQSTest_Cover()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 649 |
| `EQSTest_Distance` | `EQSTest_Distance` | `EQSTest_Distance()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 460 |
| `EQSTest_Dot` | `EQSTest_Dot` | `EQSTest_Dot()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 508 |
| `EQSTest_Height` | `EQSTest_Height` | `EQSTest_Height()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 623 |
| `EQSTest_Multiple` | `EQSTest_Multiple` | `EQSTest_Multiple()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 680 |
| `EQSTest_Noise` | `EQSTest_Noise` | `EQSTest_Noise()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 604 |
| `EQSTest_PathCost` | `EQSTest_PathCost` | `EQSTest_PathCost()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 557 |
| `EQSTest_Trace` | `EQSTest_Trace` | `EQSTest_Trace()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 482 |
| `EdgeMaxError` | `NavMeshBakeConfig` | `float EdgeMaxError = 1.3f` | `YamaEngine/AI/NavMeshBaker.cs` | 71 |
| `EdgeMaxLen` | `NavMeshBakeConfig` | `float EdgeMaxLen = 12.0f` | `YamaEngine/AI/NavMeshBaker.cs` | 69 |
| `EffectKey` | `GOAPAction_UseItem` | `string EffectKey` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 343 |
| `EffectValue` | `GOAPAction_UseItem` | `object? EffectValue` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 344 |
| `Effects` | `GOAPAction` | `Dictionary<string, object> Effects` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 177 |
| `ElapsedMs` | `LLMResponse` | `float ElapsedMs` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 122 |
| `ElapsedTime` | `AIState` | `float ElapsedTime` | `YamaEngine/AI/AIControllerSystem.cs` | 63 |
| `ElapsedTime` | `BTContext` | `float ElapsedTime` | `YamaEngine/AI/BehaviorTreeV2.cs` | 883 |
| `ElapsedTime` | `State` | `float ElapsedTime` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 118 |
| `ElapsedTime` | `StateTreeStateData` | `float ElapsedTime` | `YamaEngine/AI/StateTreeSystem.cs` | 1112 |
| `EmbedAsync` | `AnthropicProvider` | `override async Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 541 |
| `EmbedAsync` | `ErnieProvider` | `override async Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 855 |
| `EmbedAsync` | `LLMClient` | `async Task<float[]> EmbedAsync(string text, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 987 |
| `EmbedAsync` | `LLMProviderBase` | `abstract Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 326 |
| `EmbedAsync` | `OllamaProvider` | `override async Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 638 |
| `EmbedAsync` | `OpenAIProvider` | `override async Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 379 |
| `EmbedAsync` | `QwenProvider` | `override async Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 737 |
| `Emotion` | `NPCDialogueSystem` | `NPCEmotion Emotion` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1200 |
| `EnableAdaptiveSampling` | `CrowdSimulationSystem` | `bool EnableAdaptiveSampling = true` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 388 |
| `EnableAvoidance` | `MassCrowdConfig` | `bool EnableAvoidance = true` | `YamaEngine/AI/MassCrowdSystem.cs` | 1437 |
| `EnableCache` | `EQSManager` | `bool EnableCache` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 822 |
| `EnableCache` | `GOAPAgent` | `bool EnableCache` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 713 |
| `EnableDynamicReplanning` | `GOAPAgent` | `bool EnableDynamicReplanning` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 726 |
| `EnableGroups` | `CrowdSimulationSystem` | `bool EnableGroups = true` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 386 |
| `EnableHistory` | `StateMachine` | `bool EnableHistory` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 206 |
| `EnableHistory` | `StateMachineBuilder` | `StateMachineBuilder<T> EnableHistory(bool enable = true)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 688 |
| `EnableLightInfluence` | `AISense_Sight` | `bool EnableLightInfluence` | `YamaEngine/AI/AIPerceptionSystem.cs` | 261 |
| `EnableLog` | `RcContext` | `bool EnableLog` | `YamaEngine/AI/NavMeshBakingReal.cs` | 95 |
| `EnableMultiGoal` | `GOAPAgent` | `bool EnableMultiGoal` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 721 |
| `EnableOcclusion` | `PerceptionFilter` | `bool EnableOcclusion = true` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 197 |
| `EnableOcclusionCheck` | `AISense_Sight` | `bool EnableOcclusionCheck` | `YamaEngine/AI/AIPerceptionSystem.cs` | 259 |
| `EnableQueue` | `AdvancedCrowdManager` | `bool EnableQueue = true` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1630 |
| `EnableRVO` | `AdvancedCrowdManager` | `bool EnableRVO = true` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1632 |
| `EnableSeparation` | `AdvancedCrowdManager` | `bool EnableSeparation = true` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1628 |
| `EnableSharing` | `AITeamPerception` | `bool EnableSharing` | `YamaEngine/AI/AIPerceptionSystem.cs` | 946 |
| `EnableStreaming` | `AdvancedNavigationSystem` | `bool EnableStreaming = true` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1895 |
| `EnableStreaming` | `LLMConfig` | `bool EnableStreaming = false` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 73 |
| `Enabled` | `AISenseConfig` | `bool Enabled` | `YamaEngine/AI/AIPerceptionSystem.cs` | 166 |
| `Enabled` | `Consideration` | `bool Enabled = true` | `YamaEngine/AI/UtilityAISystem.cs` | 120 |
| `Enabled` | `EnhancedSense` | `bool Enabled = true` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 248 |
| `Enabled` | `PerceptionSense` | `bool Enabled = true` | `YamaEngine/AI/PerceptionSystem.cs` | 219 |
| `Enabled` | `SmartObjectComponent` | `bool Enabled` | `YamaEngine/AI/SmartObjectsSystem.cs` | 751 |
| `Enabled` | `SmartObjectEntry` | `bool Enabled = true` | `YamaEngine/AI/SmartObjectsSystem.cs` | 245 |
| `Enabled` | `SteeringBehaviorBase` | `bool Enabled` | `YamaEngine/AI/SteeringSystem.cs` | 140 |
| `Encounter` | `LongTermMemory` | `void Encounter(string typeTag, float threat, float time)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 520 |
| `EncounterCount` | `LongTermMemoryEntry` | `int EncounterCount` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 493 |
| `End` | `BTBuilder` | `BTBuilder End()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1149 |
| `End` | `BehaviorTreeBuilder` | `void End()` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 75 |
| `End` | `NavDrawLink` | `Vector3 End` | `YamaEngine/AI/NavMeshQueryReal.cs` | 372 |
| `End` | `NavLink` | `Vector3 End` | `YamaEngine/AI/NavigationSystem.cs` | 54 |
| `End` | `NavMeshLink` | `Vector3 End` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 401 |
| `End` | `ZoneLane` | `Vector3 End` | `YamaEngine/AI/ZoneGraphSystem.cs` | 179 |
| `EndThreshold` | `ZoneLaneFollowing` | `float EndThreshold = 0.95f` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1418 |
| `Endpoint` | `LLMConfig` | `string Endpoint = "";          // 留空则用平台默认` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 64 |
| `EnemyCenter` | `BattleLine` | `Vector3 EnemyCenter` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 127 |
| `EnemyClose` | `ConsiderationPresets` | `static Consideration EnemyClose(Func<UtilityAIContext, float> distFn)` | `YamaEngine/AI/UtilityAISystem.cs` | 526 |
| `EnemyCount` | `TacticalReport` | `int EnemyCount` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 507 |
| `EnemyFar` | `ConsiderationPresets` | `static Consideration EnemyFar(Func<UtilityAIContext, float> distFn)` | `YamaEngine/AI/UtilityAISystem.cs` | 530 |
| `EnemyPositions` | `BattleLine` | `List<Vector3> EnemyPositions` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 131 |
| `EnemyStatMultiplier` | `GameMasterAI` | `float EnemyStatMultiplier` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1404 |
| `EnhancedHearingSense` | `EnhancedHearingSense` | `EnhancedHearingSense()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 308 |
| `EnhancedPerceptionComponent` | `EnhancedPerceptionComponent` | `EnhancedPerceptionComponent()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 681 |
| `EnhancedPerceptionComponent` | `EnhancedPerceptionComponent` | `EnhancedPerceptionComponent(Actor owner)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 682 |
| `EnhancedPerceptionTarget` | `EnhancedPerceptionTarget` | `EnhancedPerceptionTarget(int id)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 67 |
| `EnhancedSightSense` | `EnhancedSightSense` | `EnhancedSightSense()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 261 |
| `EnhancedSmellSense` | `EnhancedSmellSense` | `EnhancedSmellSense()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 349 |
| `EnhancedTouchSense` | `EnhancedTouchSense` | `EnhancedTouchSense()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 408 |
| `Enter` | `AIState` | `void Enter(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 74 |
| `Enter` | `LookAtTask` | `override void Enter(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 641 |
| `Enter` | `MoveToTask` | `override void Enter(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 265 |
| `Enter` | `PlayAnimationStateTask` | `override void Enter(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 592 |
| `Enter` | `SendMessageTask` | `override void Enter(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 704 |
| `Enter` | `SetBlackboardTask` | `override void Enter(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 513 |
| `Enter` | `State` | `void Enter(T context)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 132 |
| `Enter` | `StateTreeTask` | `virtual void Enter(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 196 |
| `Enter` | `WaitTask` | `override void Enter(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 383 |
| `EnterTime` | `StateTreeStateData` | `float EnterTime` | `YamaEngine/AI/StateTreeSystem.cs` | 1109 |
| `EntityId` | `BTContext` | `int EntityId` | `YamaEngine/AI/BehaviorTreeV2.cs` | 889 |
| `EntityId` | `CrowdAgent` | `int EntityId = -1` | `YamaEngine/AI/NavigationSystem.cs` | 733 |
| `EntityId` | `StateTreeContext` | `int EntityId` | `YamaEngine/AI/StateTreeSystem.cs` | 1311 |
| `EntityId` | `StateTreeDebugSnapshot` | `int EntityId` | `YamaEngine/AI/StateTreeSystem.cs` | 2014 |
| `EntityId` | `StateTreeHandle` | `int EntityId` | `YamaEngine/AI/StateTreeSystem.cs` | 136 |
| `EntityIdValue` | `SetBlackboardTask` | `int EntityIdValue` | `YamaEngine/AI/StateTreeSystem.cs` | 506 |
| `EntityManager` | `MassCrowdSystem` | `MassEntityManager EntityManager` | `YamaEngine/AI/MassCrowdSystem.cs` | 1499 |
| `EnumerateObjectIds` | `SmartObjectDatabase` | `IEnumerable<int> EnumerateObjectIds()` | `YamaEngine/AI/SmartObjectsSystem.cs` | 426 |
| `Equals` | `GOAPStateKey` | `override bool Equals(object obj)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 58 |
| `Equals` | `SlotRef` | `bool Equals(SlotRef other)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 132 |
| `Equals` | `SlotRef` | `override bool Equals(object? obj)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 133 |
| `Ernie` | `LLMConfigFactory` | `static LLMConfig Ernie(string apiKey, string secretKey, string model = "ernie-4.0-8k")` | `YamaEngine/AI/LLMConfigFactory.cs` | 43 |
| `ErodeWalkableArea` | `NavMeshBakerReal` | `void ErodeWalkableArea(VoxelizationConfig config, RcCompactHeightfield chf)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 1074 |
| `Error` | `BTContext` | `void Error(string msg)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 907 |
| `Error` | `LLMResponse` | `string? Error` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 121 |
| `Estimate` | `ModelFamily` | `static int Estimate(string text, ModelFamily family)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 207 |
| `EstimatedDuration` | `GOAPActionV2` | `float EstimatedDuration = 1f` | `YamaEngine/AI/GOAPPlanner.cs` | 145 |
| `EstimatedTokens` | `LLMMessage` | `int EstimatedTokens` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 90 |
| `EstimatedVelocity` | `PerceptionTarget` | `Vector3 EstimatedVelocity` | `YamaEngine/AI/PerceptionSystem.cs` | 130 |
| `EvadeBehavior` | `EvadeBehavior` | `EvadeBehavior(SteeringAgent pursuer)` | `YamaEngine/AI/SteeringSystem.cs` | 264 |
| `EvadeWeight` | `SteeringBehaviorsConfig` | `float EvadeWeight = 1f` | `YamaEngine/AI/SteeringSystem.cs` | 113 |
| `Evader` | `PursuitBehavior` | `SteeringAgent Evader` | `YamaEngine/AI/SteeringSystem.cs` | 242 |
| `Evaluate` | `AIStateTransition` | `bool Evaluate(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 131 |
| `Evaluate` | `ActionNode` | `override BehaviorStatus Evaluate()` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 94 |
| `Evaluate` | `BehaviorNode` | `abstract BehaviorStatus Evaluate()` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 86 |
| `Evaluate` | `BlackboardCondition` | `override bool Evaluate(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 801 |
| `Evaluate` | `ConditionNode` | `override BehaviorStatus Evaluate()` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 101 |
| `Evaluate` | `DecoratorNode` | `override BehaviorStatus Evaluate()` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 171 |
| `Evaluate` | `DistanceCondition` | `override bool Evaluate(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 845 |
| `Evaluate` | `HasTargetCondition` | `override bool Evaluate(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 897 |
| `Evaluate` | `HealthCondition` | `override bool Evaluate(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 932 |
| `Evaluate` | `LineOfSightCondition` | `override bool Evaluate(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 1045 |
| `Evaluate` | `ParallelNode` | `override BehaviorStatus Evaluate()` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 150 |
| `Evaluate` | `ResponseCurve` | `float Evaluate(float input)` | `YamaEngine/AI/UtilityAISystem.cs` | 82 |
| `Evaluate` | `SelectorNode` | `override BehaviorStatus Evaluate()` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 114 |
| `Evaluate` | `SequenceNode` | `override BehaviorStatus Evaluate()` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 132 |
| `Evaluate` | `StateTreeCondition` | `abstract bool Evaluate(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 743 |
| `Evaluate` | `StateTreeTransition` | `bool Evaluate(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 1180 |
| `Evaluate` | `TagCondition` | `override bool Evaluate(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 993 |
| `Evaluate` | `TimerCondition` | `override bool Evaluate(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 965 |
| `Evaluate` | `Transition` | `bool Evaluate(T context)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 74 |
| `Evaluate` | `VantageSystem` | `VantagePoint Evaluate(Vector3 pos, int sampleCount = 16, float sampleRadius = 15f)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 294 |
| `EvaluateAvailability` | `AIAction` | `virtual bool EvaluateAvailability(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 159 |
| `EvaluateAvailability` | `AIAction_Attack` | `override bool EvaluateAvailability(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 294 |
| `EvaluateAvailability` | `AIAction_Chase` | `override bool EvaluateAvailability(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 242 |
| `EvaluateAvailability` | `AIAction_Flee` | `override bool EvaluateAvailability(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 344 |
| `EvaluateAvailability` | `AIAction_Heal` | `override bool EvaluateAvailability(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 469 |
| `EvaluateCost` | `AIAction` | `virtual float EvaluateCost(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 162 |
| `EvaluateCover` | `CoverSystem` | `void EvaluateCover(CoverPoint cover, Vector3 threatPos)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 148 |
| `EvaluateEnterConditions` | `StateTreeState` | `bool EvaluateEnterConditions(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 1229 |
| `EvaluatePosition` | `SpatialReasoningSystem` | `float EvaluatePosition(Vector3 pos, Vector3 threatPos)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 736 |
| `EvaluateScore` | `AIAction` | `virtual float EvaluateScore(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 165 |
| `EventType` | `AIPerceptionEvent` | `AIPerceptionEventType EventType` | `YamaEngine/AI/AIPerceptionSystem.cs` | 140 |
| `ExcludeFlags` | `NavMeshFilter` | `ushort ExcludeFlags = 0` | `YamaEngine/AI/NavMeshQueryReal.cs` | 172 |
| `ExcludeFlags` | `NavQueryFilter` | `ushort ExcludeFlags = 0` | `YamaEngine/AI/NavigationSystem.cs` | 279 |
| `ExcludedTags` | `BTTask_UseSmartObject` | `SmartObjectTag ExcludedTags = SmartObjectTag.None` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1374 |
| `ExcludedTags` | `SmartObjectSlotQuery` | `SmartObjectTag ExcludedTags = SmartObjectTag.None` | `YamaEngine/AI/SmartObjectsSystem.cs` | 277 |
| `Execute` | `AIAction` | `virtual void Execute(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 171 |
| `Execute` | `AIAction_Attack` | `override void Execute(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 302 |
| `Execute` | `AIAction_Chase` | `override void Execute(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 247 |
| `Execute` | `AIAction_Flee` | `override void Execute(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 349 |
| `Execute` | `AIAction_Heal` | `override void Execute(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 474 |
| `Execute` | `AIAction_Patrol` | `override void Execute(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 200 |
| `Execute` | `AIAction_Rally` | `override void Execute(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 508 |
| `Execute` | `AIAction_Search` | `override void Execute(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 395 |
| `Execute` | `AIAction_UseCover` | `override void Execute(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 431 |
| `Execute` | `BTCondition` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 457 |
| `Execute` | `BTConditionalBranch` | `override BTNodeState Execute(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 735 |
| `Execute` | `BTCoolDown` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 574 |
| `Execute` | `BTDecorator` | `override BTNodeState Execute(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 963 |
| `Execute` | `BTForLoop` | `override BTNodeState Execute(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 779 |
| `Execute` | `BTInverter` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 476 |
| `Execute` | `BTMoveTo` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 804 |
| `Execute` | `BTNoOp` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 698 |
| `Execute` | `BTNode` | `abstract BTNodeState Execute(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 572 |
| `Execute` | `BTNodeV2` | `abstract BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 125 |
| `Execute` | `BTParallel` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 312 |
| `Execute` | `BTPlayAnimation` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 845 |
| `Execute` | `BTRandomSelector` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 346 |
| `Execute` | `BTRepeater` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 501 |
| `Execute` | `BTSelector` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 246 |
| `Execute` | `BTSequence` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 192 |
| `Execute` | `BTSimpleParallel` | `override BTNodeState Execute(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 698 |
| `Execute` | `BTSwitch` | `override BTNodeState Execute(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 868 |
| `Execute` | `BTTask` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 775 |
| `Execute` | `BTTaskV1` | `sealed override BTNodeState Execute(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1251 |
| `Execute` | `BTTask_UseSmartObject` | `override BTNodeStatus Execute(BTContext ctx)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1396 |
| `Execute` | `BTTimeout` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 543 |
| `Execute` | `BTUntilSuccess` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 661 |
| `Execute` | `BTWait` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 713 |
| `Execute` | `BTWaitForCondition` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 738 |
| `Execute` | `BTWeightedRandomSelector` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 401 |
| `Execute` | `BTWeightedSelector` | `override BTNodeState Execute(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 902 |
| `Execute` | `BTWhileLoop` | `override BTNodeState Execute(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 825 |
| `Execute` | `ComparisonOp` | `override BTNodeStatus Execute(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 619 |
| `Execute` | `EQSQuery` | `EQSResult Execute(EQSContext ctx)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 743 |
| `Execute` | `GOAPAction` | `abstract bool Execute(GOAPAgent agent, float deltaTime)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 189 |
| `Execute` | `GOAPActionV2` | `bool Execute(GOAPContext context)` | `YamaEngine/AI/GOAPPlanner.cs` | 170 |
| `Execute` | `GOAPAction_Attack` | `override bool Execute(GOAPAgent agent, float deltaTime)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 284 |
| `Execute` | `GOAPAction_DropItem` | `override bool Execute(GOAPAgent agent, float deltaTime)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 332 |
| `Execute` | `GOAPAction_Flee` | `override bool Execute(GOAPAgent agent, float deltaTime)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 417 |
| `Execute` | `GOAPAction_Heal` | `override bool Execute(GOAPAgent agent, float deltaTime)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 448 |
| `Execute` | `GOAPAction_Hide` | `override bool Execute(GOAPAgent agent, float deltaTime)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 397 |
| `Execute` | `GOAPAction_MoveTo` | `override bool Execute(GOAPAgent agent, float deltaTime)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 242 |
| `Execute` | `GOAPAction_OpenDoor` | `override bool Execute(GOAPAgent agent, float deltaTime)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 378 |
| `Execute` | `GOAPAction_PickupItem` | `override bool Execute(GOAPAgent agent, float deltaTime)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 311 |
| `Execute` | `GOAPAction_Reload` | `override bool Execute(GOAPAgent agent, float deltaTime)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 468 |
| `Execute` | `GOAPAction_UseItem` | `override bool Execute(GOAPAgent agent, float deltaTime)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 355 |
| `Execute` | `UtilityAction` | `void Execute(UtilityAIContext ctx)` | `YamaEngine/AI/UtilityAISystem.cs` | 313 |
| `ExecuteBestAction` | `AIDecisionMaker` | `void ExecuteBestAction(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 591 |
| `ExecuteQuery` | `EQSManager` | `EQSResult ExecuteQuery(string name, EQSContext ctx)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 839 |
| `ExecuteQuery` | `EQSManager` | `EQSResult ExecuteQuery(EQSQuery query, string cacheKey, EQSContext ctx)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 848 |
| `ExecuteTask` | `BTTaskV1` | `abstract BTNodeState ExecuteTask(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1258 |
| `ExecuteTask` | `BTTask_ActorAction` | `override BTNodeState ExecuteTask(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1489 |
| `ExecuteTask` | `BTTask_ClearBlackboardValue` | `override BTNodeState ExecuteTask(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1415 |
| `ExecuteTask` | `BTTask_Log` | `override BTNodeState ExecuteTask(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1544 |
| `ExecuteTask` | `BTTask_MoveTo` | `override BTNodeState ExecuteTask(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1269 |
| `ExecuteTask` | `BTTask_PlayAnim` | `override BTNodeState ExecuteTask(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1331 |
| `ExecuteTask` | `BTTask_RandomSelector` | `override BTNodeState ExecuteTask(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1528 |
| `ExecuteTask` | `BTTask_RunBehaviorTree` | `override BTNodeState ExecuteTask(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1462 |
| `ExecuteTask` | `BTTask_SetBlackboardValue` | `override BTNodeState ExecuteTask(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1394 |
| `ExecuteTask` | `BTTask_SpawnActor` | `override BTNodeState ExecuteTask(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1506 |
| `ExecuteTask` | `BTTask_TurnTo` | `override BTNodeState ExecuteTask(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1435 |
| `ExecuteTask` | `BTTask_Wait` | `override BTNodeState ExecuteTask(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1307 |
| `ExecuteTask` | `BTTask_WaitBlackboardTime` | `override BTNodeState ExecuteTask(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1371 |
| `ExecutionCount` | `BTNode` | `int ExecutionCount` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 563 |
| `ExecutionStack` | `BehaviorTreeInstance` | `Stack<BTNode> ExecutionStack` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1662 |
| `Executor` | `GOAPActionV2` | `Func<GOAPContext, bool>? Executor` | `YamaEngine/AI/GOAPPlanner.cs` | 141 |
| `Executor` | `UtilityAction` | `Action<UtilityAIContext>? Executor` | `YamaEngine/AI/UtilityAISystem.cs` | 182 |
| `Exit` | `AIState` | `void Exit(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 87 |
| `Exit` | `LookAtTask` | `override void Exit(StateTreeContext ctx, EStateTreeRunStatus status)` | `YamaEngine/AI/StateTreeSystem.cs` | 656 |
| `Exit` | `MoveToTask` | `override void Exit(StateTreeContext ctx, EStateTreeRunStatus status)` | `YamaEngine/AI/StateTreeSystem.cs` | 353 |
| `Exit` | `State` | `void Exit(T context)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 153 |
| `Exit` | `StateTreeTask` | `virtual void Exit(StateTreeContext ctx, EStateTreeRunStatus status)` | `YamaEngine/AI/StateTreeSystem.cs` | 215 |
| `ExpectedValue` | `BTBlackboardCheck` | `object ExpectedValue` | `YamaEngine/AI/BehaviorTreeV2.cs` | 597 |
| `ExpectedValue` | `EQSTest_Blackboard` | `float ExpectedValue` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 578 |
| `ExplorationMap` | `ExplorationMap` | `ExplorationMap(int w, int h, float cs, Vector2 o) : base(w, h, cs, o)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 520 |
| `ExplorationRate` | `UtilityAIBrain` | `float ExplorationRate = 0f` | `YamaEngine/AI/UtilityAISystem.cs` | 375 |
| `Explored` | `SwarmTacticalAnalyzer` | `ExplorationMap Explored` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 530 |
| `ExploredPenalty` | `SwarmTacticalAnalyzer` | `float ExploredPenalty = 0.6f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 536 |
| `Exponential` | `ResponseCurve` | `static ResponseCurve Exponential(float exponent = 2f)` | `YamaEngine/AI/UtilityAISystem.cs` | 63 |
| `ExternalBlackboard` | `StateTreeComponent` | `Blackboard? ExternalBlackboard` | `YamaEngine/AI/StateTreeSystem.cs` | 1776 |
| `ExtractMin` | `BinaryMinHeap` | `AStarNode? ExtractMin()` | `YamaEngine/AI/NavMeshQueryReal.cs` | 272 |
| `EyeHeight` | `LineOfSightCondition` | `float EyeHeight = 1.7f` | `YamaEngine/AI/StateTreeSystem.cs` | 1038 |
| `F` | `GOAPNode` | `float F` | `YamaEngine/AI/GOAPPlanner.cs` | 271 |
| `FCost` | `GOAPPlanner` | `float FCost` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 641 |
| `FaceDirection` | `SmartObjectInteractionBase` | `static bool FaceDirection(BTContext ctx, Vector3 direction, float turnSpeed)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1010 |
| `FaceRotation` | `SmartObjectInteractionBase` | `static bool FaceRotation(BTContext ctx, Quaternion targetRot, float turnSpeed)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 994 |
| `Facing` | `PerceptionComponent` | `Vector3 Facing` | `YamaEngine/AI/PerceptionSystem.cs` | 504 |
| `FactionId` | `MemoryEntry` | `int FactionId` | `YamaEngine/AI/PerceptionSystem.cs` | 854 |
| `FactionId` | `PerceptionComponent` | `int FactionId = -1` | `YamaEngine/AI/PerceptionSystem.cs` | 507 |
| `FactionId` | `PerceptionStimulus` | `int FactionId = -1` | `YamaEngine/AI/PerceptionSystem.cs` | 82 |
| `FactionId` | `SquadMember` | `int FactionId` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 210 |
| `FailurePolicy` | `BTParallel` | `BTParallelPolicy FailurePolicy = BTParallelPolicy.Any` | `YamaEngine/AI/BehaviorTreeV2.cs` | 307 |
| `FallbackToLocal` | `LLMConfig` | `bool FallbackToLocal = true` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 74 |
| `FamilyFor` | `ModelFamily` | `static ModelFamily FamilyFor(LLMPlatform p)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 228 |
| `Field` | `FlowFieldFollowBehavior` | `Vector3[,]? Field` | `YamaEngine/AI/SteeringSystem.cs` | 525 |
| `FieldOfView` | `AISense_Sight` | `float FieldOfView` | `YamaEngine/AI/AIPerceptionSystem.cs` | 249 |
| `FieldOfView` | `EnhancedSightSense` | `float FieldOfView = 90f;    // 度` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 257 |
| `Filled` | `FormationSlot` | `bool Filled` | `YamaEngine/AI/CrowdSimulationReal.cs` | 854 |
| `Filter` | `NavAgentComponent` | `NavQueryFilter? Filter` | `YamaEngine/AI/NavigationSystem.cs` | 1284 |
| `FilterLedgeSpans` | `NavMeshBakerReal` | `void FilterLedgeSpans(RcHeightfield hf, VoxelizationConfig config)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 803 |
| `FilterLowHangingSpans` | `NavMeshBakerReal` | `void FilterLowHangingSpans(RcHeightfield hf)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 758 |
| `FilterWalkableLowHeightSpans` | `NavMeshBakerReal` | `void FilterWalkableLowHeightSpans(RcHeightfield hf, VoxelizationConfig config)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 880 |
| `FindBestCover` | `CoverSystem` | `CoverPoint? FindBestCover(Vector3 agentPos, Vector3 threatPos, float maxRadius = 20f)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 168 |
| `FindBestTacticalPosition` | `SpatialReasoningSystem` | `TacticalPosition FindBestTacticalPosition(Vector3 agentPos, Vector3 threatPos, float searchRadius = 20f)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 712 |
| `FindBestVantage` | `VantageSystem` | `VantagePoint? FindBestVantage(Vector3 near, float searchRadius = 30f)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 327 |
| `FindChokesOnPath` | `ChokePointSystem` | `List<ChokePoint> FindChokesOnPath(List<Vector3> path)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 380 |
| `FindDistanceToWall` | `AdvancedNavigationSystem` | `float FindDistanceToWall(Vector3 center, float maxRadius, out Vector3 hitPos, out Vector3 hitNormal)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1977 |
| `FindDistanceToWall` | `NavMeshQuery` | `float FindDistanceToWall(Vector3 center, float maxRadius, out Vector3 hitPos, out Vector3 hitNormal)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1449 |
| `FindLanesInRadius` | `ZoneGraphData` | `List<ZoneLane> FindLanesInRadius(Vector3 pos, float radius)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 820 |
| `FindLocalNeighbourhood` | `NavMeshQuery` | `List<NavMeshPolyRef> FindLocalNeighbourhood(` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1761 |
| `FindNearestLane` | `ZoneGraphData` | `ZoneLane? FindNearestLane(Vector3 pos, ZoneTag? requiredTags = null)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 764 |
| `FindNearestPoly` | `AdvancedNavigationSystem` | `int FindNearestPoly(Vector3 pos, out Vector3 closestPos, out bool posOverPoly)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1959 |
| `FindNearestPoly` | `NavMeshQuery` | `bool FindNearestPoly(Vector3 point, Vector3 extents, NavMeshFilter filter,` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1378 |
| `FindNearestPoly` | `NavMeshQuery` | `int FindNearestPoly(Vector3 pos, out Vector3 closestPos, out bool posOverPoly)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1522 |
| `FindNearestPoly` | `NavQuery` | `int FindNearestPoly(Vector3 pos, out Vector3 closestPos, out bool posOverPoly)` | `YamaEngine/AI/NavigationSystem.cs` | 1021 |
| `FindNearestPoly` | `NavigationSystem` | `int FindNearestPoly(Vector3 pos, out Vector3 closestPos, out bool posOverPoly)` | `YamaEngine/AI/NavigationSystem.cs` | 1526 |
| `FindNearestShape` | `ZoneGraphData` | `ZoneShape? FindNearestShape(Vector3 pos)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 862 |
| `FindNearestWalkable` | `PathfindingSystem` | `int FindNearestWalkable(Vector3 worldPos, float maxRadius = 50f)` | `YamaEngine/AI/PathfindingSystem.cs` | 1155 |
| `FindPath` | `AStarPathfinder` | `PathResult FindPath(int start, int goal, PathfindingOptions? opts = null)` | `YamaEngine/AI/PathfindingSystem.cs` | 248 |
| `FindPath` | `AdvancedNavigationSystem` | `List<Vector3>? FindPath(Vector3 start, Vector3 end)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1953 |
| `FindPath` | `DStarLitePathfinder` | `PathResult FindPath()` | `YamaEngine/AI/PathfindingSystem.cs` | 612 |
| `FindPath` | `JPSPlusPathfinder` | `PathResult FindPath(int startX, int startZ, int goalX, int goalZ)` | `YamaEngine/AI/PathfindingSystem.cs` | 791 |
| `FindPath` | `NavMeshQuery` | `bool FindPath(NavMeshPolyRef startRef, NavMeshPolyRef endRef,` | `YamaEngine/AI/NavMeshQueryReal.cs` | 645 |
| `FindPath` | `NavMeshQuery` | `NavPath FindPath(Vector3 start, Vector3 end, NavPathType type = NavPathType.StraightWithCorners)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1550 |
| `FindPath` | `NavMeshQuery` | `List<Vector3>? FindPath(Vector3 start, Vector3 end)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1558 |
| `FindPath` | `NavigationSystem` | `List<Vector3>? FindPath(Vector3 start, Vector3 end)` | `YamaEngine/AI/NavigationSystem.cs` | 1480 |
| `FindPath` | `NavigationSystem` | `List<Vector3>? FindPath(Vector3 start, Vector3 end, string algorithm)` | `YamaEngine/AI/NavigationSystem.cs` | 1503 |
| `FindPath` | `PathfindingSystem` | `PathResult FindPath(int start, int goal, PathfindingOptions? opts = null)` | `YamaEngine/AI/PathfindingSystem.cs` | 1096 |
| `FindPath` | `ThetaStarPathfinder` | `PathResult FindPath(int start, int goal)` | `YamaEngine/AI/PathfindingSystem.cs` | 407 |
| `FindPath` | `ZonePathfinder` | `ZonePath? FindPath(int startLaneId, int endLaneId, ZoneTag? requiredTags = null)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1050 |
| `FindPathToPosition` | `ZoneGraphSystem` | `ZonePath? FindPathToPosition(EntityComponentSystem ecs, int entityId, Vector3 targetPos)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1259 |
| `FindPathsBatch` | `PathfindingSystem` | `List<PathResult> FindPathsBatch(List<(int start, int goal)> requests, bool parallel = false)` | `YamaEngine/AI/PathfindingSystem.cs` | 1139 |
| `FindPolysAroundPoint` | `NavMeshQuery` | `List<(NavMeshPolyRef, Vector3)> FindPolysAroundPoint(` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1720 |
| `FindRandomPoint` | `AdvancedNavigationSystem` | `bool FindRandomPoint(out Vector3 point)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1988 |
| `FindRandomPoint` | `NavMeshQuery` | `bool FindRandomPoint(out Vector3 point)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1483 |
| `FindSafestPoint` | `ThreatField` | `Vector3 FindSafestPoint(Vector3 near, float radius)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 539 |
| `FindSharpCorners` | `PathOptimizationUtils` | `static List<int> FindSharpCorners(List<Vector3> path, float thresholdDeg = 90f)` | `YamaEngine/AI/PathSmoother.cs` | 623 |
| `FindStraightPath` | `NavMeshQuery` | `bool FindStraightPath(Vector3 startPos, Vector3 endPos,` | `YamaEngine/AI/NavMeshQueryReal.cs` | 976 |
| `Fingerprint` | `WorldState` | `string Fingerprint()` | `YamaEngine/AI/GOAPPlanner.cs` | 110 |
| `FinishReason` | `LLMResponse` | `string FinishReason = "stop"` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 117 |
| `FirstSensedTime` | `PerceptionTarget` | `float FirstSensedTime` | `YamaEngine/AI/PerceptionSystem.cs` | 122 |
| `FixedFrameDt` | `MassCrowdConfig` | `float FixedFrameDt = 1f / 30f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1459 |
| `FixedTimeStep` | `CrowdSimulationSystem` | `float FixedTimeStep = 0.02f` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 382 |
| `Flags` | `NavArea` | `ushort Flags = 1` | `YamaEngine/AI/NavigationSystem.cs` | 27 |
| `Flags` | `NavMeshArea` | `NavAreaFlag Flags` | `YamaEngine/AI/NavigationMeshSystem.cs` | 117 |
| `Flags` | `NavPoly` | `ushort Flags` | `YamaEngine/AI/NavigationSystem.cs` | 103 |
| `Flags` | `PolyMesh` | `List<int> Flags = new List<int>();        // 多边形标志` | `YamaEngine/AI/NavMeshBakingReal.cs` | 441 |
| `Flank` | `AIMessage` | `void Flank(AITeamId teamId, YamaEngine.GameFramework.Actor sender,` | `YamaEngine/AI/AIControllerSystem.cs` | 895 |
| `FlankSide` | `EngagementDecision` | `FlankingSide FlankSide` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 191 |
| `FlankSystem` | `SpatialReasoningSystem` | `FlankingSystem FlankSystem` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 665 |
| `FlankingSystem` | `FlankingSystem` | `FlankingSystem(ISpatialQuery spatial, ThreatField? threatField = null)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 587 |
| `Flatten` | `SteeringBehaviorBase` | `static Vector3 Flatten(Vector3 v, bool is2D)` | `YamaEngine/AI/SteeringSystem.cs` | 144 |
| `Flee` | `GOAPActionPresets` | `static GOAPActionV2 Flee(string threatKey)` | `YamaEngine/AI/GOAPPlanner.cs` | 830 |
| `Flee` | `UtilityActionPresets` | `static UtilityAction Flee(` | `YamaEngine/AI/UtilityAISystem.cs` | 593 |
| `FleeDistance` | `AIAction_Flee` | `float FleeDistance` | `YamaEngine/AI/AIControllerSystem.cs` | 334 |
| `FleeDistance` | `GOAPAction_Flee` | `float FleeDistance` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 406 |
| `FleeSafeDistance` | `MassCrowdConfig` | `float FleeSafeDistance = 20f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1469 |
| `FleeWeight` | `SteeringBehaviorsConfig` | `float FleeWeight = 1f` | `YamaEngine/AI/SteeringSystem.cs` | 109 |
| `FloatValue` | `SetBlackboardTask` | `float FloatValue` | `YamaEngine/AI/StateTreeSystem.cs` | 497 |
| `Flock` | `SwarmCommander` | `BoidFlock? Flock` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 627 |
| `Floor` | `RcMath` | `static float Floor(float v)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 41 |
| `Flow` | `SwarmCommander` | `FlowField? Flow` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 628 |
| `FlowField` | `FlowField` | `FlowField(int width, int height, float cellSize, Vector2 origin)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 207 |
| `FlowFieldGenerator` | `FlowFieldGenerator` | `FlowFieldGenerator(GridGraph grid)` | `YamaEngine/AI/SteeringSystem.cs` | 801 |
| `FlowFieldWeight` | `SteeringBehaviorsConfig` | `float FlowFieldWeight = 1f` | `YamaEngine/AI/SteeringSystem.cs` | 119 |
| `FocalPoint` | `MassBehaviorContext` | `Vector3 FocalPoint` | `YamaEngine/AI/MassCrowdSystem.cs` | 482 |
| `FocalPoint` | `MassCrowdSystem` | `Vector3 FocalPoint` | `YamaEngine/AI/MassCrowdSystem.cs` | 1523 |
| `FocusTarget` | `AttentionSystem` | `EnhancedPerceptionTarget? FocusTarget` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 594 |
| `FocusThreshold` | `AttentionSystem` | `float FocusThreshold = 0.3f` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 592 |
| `FollowerAgent` | `FollowerAgent` | `FollowerAgent()` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1253 |
| `FollowerAgent` | `FollowerAgent` | `FollowerAgent(RVOAgent agent)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1255 |
| `Followers` | `LeaderAgent` | `List<FollowerAgent> Followers` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1172 |
| `ForEachChunk` | `MassEntityManager` | `void ForEachChunk(Action<MassAgentChunk> callback)` | `YamaEngine/AI/MassCrowdSystem.cs` | 428 |
| `ForceAction` | `AIDecisionMaker` | `void ForceAction(AIAction? action, AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 621 |
| `ForceAction` | `UtilityAIBrain` | `void ForceAction(string name)` | `YamaEngine/AI/UtilityAISystem.cs` | 478 |
| `ForceFailure` | `ForceFailure` | `ForceFailure()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1076 |
| `ForceReplan` | `GOAPExecutor` | `void ForceReplan()` | `YamaEngine/AI/GOAPPlanner.cs` | 638 |
| `ForceRootState` | `HierarchicalStateMachine` | `void ForceRootState(string stateName)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 603 |
| `ForceState` | `AIController` | `void ForceState(AIStateType stateType)` | `YamaEngine/AI/AIControllerSystem.cs` | 1160 |
| `ForceState` | `StateMachine` | `void ForceState(string stateName, T context)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 351 |
| `ForceSuccess` | `ForceSuccess` | `ForceSuccess()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1069 |
| `Forget` | `ShortTermMemory` | `void Forget(int targetId)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 484 |
| `ForgetDuration` | `PerceptionComponent` | `float ForgetDuration = 10f` | `YamaEngine/AI/PerceptionSystem.cs` | 514 |
| `ForgetTarget` | `AIPerceptionComponent` | `void ForgetTarget(YamaEngine.GameFramework.Actor target)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 844 |
| `Formation` | `Formation` | `Formation()` | `YamaEngine/AI/CrowdSimulationReal.cs` | 913 |
| `Formation` | `Formation` | `Formation(int id, FormationTemplate template)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 916 |
| `Formation` | `LeaderAgent` | `Formation Formation` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1169 |
| `Formation` | `MassGroup` | `MassFormationType Formation = MassFormationType.None` | `YamaEngine/AI/MassCrowdSystem.cs` | 1049 |
| `FormationCount` | `FormationSystem` | `int FormationCount` | `YamaEngine/AI/FormationSystem.cs` | 480 |
| `FormationManager` | `MassCrowdSystem` | `MassFormationManager FormationManager` | `YamaEngine/AI/MassCrowdSystem.cs` | 1505 |
| `FormationSlot` | `FormationSlot` | `FormationSlot()` | `YamaEngine/AI/CrowdSimulationReal.cs` | 872 |
| `FormationSlot` | `FormationSlot` | `FormationSlot(Vector3 offset, float weight = 1.0f, int index = 0)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 874 |
| `FormationSystem` | `FormationSystem` | `FormationSystem()` | `YamaEngine/AI/FormationSystem.cs` | 484 |
| `FormationTemplate` | `FormationTemplate` | `FormationTemplate(string name, FormationType type)` | `YamaEngine/AI/FormationSystem.cs` | 48 |
| `Forward` | `LeaderAgent` | `Vector3 Forward` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1170 |
| `Forward` | `MassAgent` | `Vector3 Forward` | `YamaEngine/AI/MassCrowdSystem.cs` | 122 |
| `Forward` | `SmartObjectDebugSlot` | `readonly Vector3 Forward` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1507 |
| `Forward` | `SteeringAgent` | `Vector3 Forward` | `YamaEngine/AI/SteeringSystem.cs` | 41 |
| `Forwards` | `MassAgentChunk` | `readonly Vector3[] Forwards = new Vector3[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 172 |
| `Free` | `MassEntityManager` | `void Free(int agentId)` | `YamaEngine/AI/MassCrowdSystem.cs` | 357 |
| `Frequency` | `BreathingModifier` | `float Frequency = 1f` | `YamaEngine/AI/FormationSystem.cs` | 285 |
| `Frequency` | `WaveModifier` | `float Frequency = 2f` | `YamaEngine/AI/FormationSystem.cs` | 297 |
| `From` | `BTVisualConnection` | `BTVisualNode? From` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1950 |
| `From` | `StateMachine` | `Transition<T> From(string stateName)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 264 |
| `FromEnvironment` | `LLMConfigFactory` | `static LLMConfig? FromEnvironment()` | `YamaEngine/AI/LLMConfigFactory.cs` | 51 |
| `FromPoly` | `NavLink` | `int FromPoly` | `YamaEngine/AI/NavigationSystem.cs` | 56 |
| `FromPolyRef` | `NavMeshLink` | `int FromPolyRef` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 403 |
| `FromState` | `AIStateTransition` | `AIStateType FromState` | `YamaEngine/AI/AIControllerSystem.cs` | 105 |
| `FromState` | `Transition` | `string? FromState` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 45 |
| `FullHealth` | `ConsiderationPresets` | `static Consideration FullHealth(Func<UtilityAIContext, float> healthFn)` | `YamaEngine/AI/UtilityAISystem.cs` | 522 |
| `FunnelSmooth` | `AdvancedPathSmoother` | `static List<Vector3> FunnelSmooth(NavMeshData navData, List<int> polyPath, Vector3 startPos, Vector3 endPos)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1248 |
| `FunnelSmoother` | `FunnelPortal` | `FunnelSmoother()` | `YamaEngine/AI/PathSmoother.cs` | 49 |
| `GCost` | `GOAPPlanner` | `float GCost` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 639 |
| `GOAPActionV2` | `GOAPActionV2` | `GOAPActionV2(string name)` | `YamaEngine/AI/GOAPPlanner.cs` | 149 |
| `GOAPAction_Attack` | `GOAPAction_Attack` | `GOAPAction_Attack()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 261 |
| `GOAPAction_DropItem` | `GOAPAction_DropItem` | `GOAPAction_DropItem()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 325 |
| `GOAPAction_Flee` | `GOAPAction_Flee` | `GOAPAction_Flee()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 408 |
| `GOAPAction_Heal` | `GOAPAction_Heal` | `GOAPAction_Heal()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 438 |
| `GOAPAction_Hide` | `GOAPAction_Hide` | `GOAPAction_Hide()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 388 |
| `GOAPAction_MoveTo` | `GOAPAction_MoveTo` | `GOAPAction_MoveTo()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 223 |
| `GOAPAction_OpenDoor` | `GOAPAction_OpenDoor` | `GOAPAction_OpenDoor()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 368 |
| `GOAPAction_PickupItem` | `GOAPAction_PickupItem` | `GOAPAction_PickupItem()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 302 |
| `GOAPAction_Reload` | `GOAPAction_Reload` | `GOAPAction_Reload()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 458 |
| `GOAPAction_UseItem` | `GOAPAction_UseItem` | `GOAPAction_UseItem()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 346 |
| `GOAPContext` | `GOAPContext` | `GOAPContext(int agentId, WorldState worldState)` | `YamaEngine/AI/GOAPPlanner.cs` | 239 |
| `GOAPDomainBuilder` | `GOAPDomainBuilder` | `GOAPDomainBuilder()` | `YamaEngine/AI/GOAPPlanner.cs` | 711 |
| `GOAPExecutor` | `GOAPExecutor` | `GOAPExecutor(GOAPPlannerV2 planner, List<GOAPGoalV2> goals)` | `YamaEngine/AI/GOAPPlanner.cs` | 491 |
| `GOAPGoalV2` | `GOAPGoalV2` | `GOAPGoalV2(string name)` | `YamaEngine/AI/GOAPPlanner.cs` | 197 |
| `GOAPNode` | `GOAPNode` | `GOAPNode(WorldState state, GOAPNode? parent, GOAPActionV2? action, float g, float h, int depth)` | `YamaEngine/AI/GOAPPlanner.cs` | 274 |
| `GOAPPlannerV2` | `GOAPPlannerV2` | `GOAPPlannerV2()` | `YamaEngine/AI/GOAPPlanner.cs` | 303 |
| `GOAPStateKey` | `GOAPStateKey` | `GOAPStateKey(string key, GOAPValueType valueType, object? defaultValue = null)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 51 |
| `GameMasterAI` | `GameMasterAI` | `GameMasterAI(LLMClient client)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1367 |
| `Gaussian` | `ResponseCurve` | `static ResponseCurve Gaussian(float center = 0.5f, float width = 0.2f)` | `YamaEngine/AI/UtilityAISystem.cs` | 69 |
| `Generate` | `FlowField` | `void Generate(int goalX, int goalY)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 235 |
| `Generate` | `FlowFieldGenerator` | `Vector3[,] Generate(int targetX, int targetZ)` | `YamaEngine/AI/SteeringSystem.cs` | 804 |
| `Generate` | `SwarmFormation` | `void Generate(int count)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 362 |
| `GenerateAsync` | `QuestGenerator` | `async Task<QuestSpec> GenerateAsync(string theme, int difficulty, string region)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1274 |
| `GenerateBidirectionalFlow` | `CrowdSceneGenerator` | `static void GenerateBidirectionalFlow(CrowdSimulationSystem crowd, Vector3 start1, Vector3 end1,` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 769 |
| `GenerateEventAsync` | `GameMasterAI` | `async Task<GameEvent> GenerateEventAsync(string context)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1386 |
| `GenerateFlank` | `FlankingSystem` | `FlankingRoute? GenerateFlank(Vector3 agentPos, Vector3 targetPos, float flankDist = 10f)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 594 |
| `GenerateFromGeometry` | `CoverSystem` | `void GenerateFromGeometry(List<Vector3> wallPoints, List<(Vector3 p1, Vector3 p2)> walls)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 237 |
| `GenerateItems` | `EQSGenerator` | `abstract List<EQSQueryItem> GenerateItems(EQSContext ctx)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 175 |
| `GenerateItems` | `EQSGenerator_ActorsInRadius` | `override List<EQSQueryItem> GenerateItems(EQSContext ctx)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 222 |
| `GenerateItems` | `EQSGenerator_AllActorsOfClass` | `override List<EQSQueryItem> GenerateItems(EQSContext ctx)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 194 |
| `GenerateItems` | `EQSGenerator_AlongPath` | `override List<EQSQueryItem> GenerateItems(EQSContext ctx)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 325 |
| `GenerateItems` | `EQSGenerator_CurrentLocation` | `override List<EQSQueryItem> GenerateItems(EQSContext ctx)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 366 |
| `GenerateItems` | `EQSGenerator_Grid` | `override List<EQSQueryItem> GenerateItems(EQSContext ctx)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 287 |
| `GenerateItems` | `EQSGenerator_PointsInRadius` | `override List<EQSQueryItem> GenerateItems(EQSContext ctx)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 254 |
| `GenerateObjectives` | `TacticalCommander` | `List<TacticalObjective> GenerateObjectives(TacticalReport report)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 669 |
| `GenerateReport` | `TacticalAnalyzer` | `TacticalReport GenerateReport(SquadStatus ownStatus, List<ThreatAssessment> threats, float currentTime)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 372 |
| `GenerateRing` | `CrowdSceneGenerator` | `static void GenerateRing(CrowdSimulationSystem crowd, Vector3 center, float innerR, float outerR,` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 753 |
| `GenerateSlots` | `Formation` | `void GenerateSlots(int memberCount)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1017 |
| `GenerateSlots` | `FormationTemplate` | `void GenerateSlots(int count, float spacing = 1.5f)` | `YamaEngine/AI/FormationSystem.cs` | 51 |
| `GenerateUniformGrid` | `CrowdSceneGenerator` | `static void GenerateUniformGrid(CrowdSimulationSystem crowd, Vector3 min, Vector3 max,` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 737 |
| `GeneratedTime` | `TacticalReport` | `float GeneratedTime` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 504 |
| `Generator` | `AdvancedNavigationSystem` | `AdvancedNavMeshGenerator? Generator` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1871 |
| `Generator` | `EQSQuery` | `EQSGenerator Generator` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 736 |
| `GeneratorName` | `EQSGenerator` | `string GeneratorName` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 171 |
| `Get` | `MassAgentChunk` | `MassAgent Get(int slot)` | `YamaEngine/AI/MassCrowdSystem.cs` | 239 |
| `Get` | `MemoryEntry` | `MemoryEntry? Get(int targetId)` | `YamaEngine/AI/PerceptionSystem.cs` | 873 |
| `Get` | `NavMeshTileCache` | `NavMeshTile? Get(int x, int z)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 561 |
| `GetAgent` | `AdvancedCrowdManager` | `CrowdAgent? GetAgent(int agentId)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1674 |
| `GetAgent` | `CrowdSimulationSystem` | `CrowdAgent? GetAgent(int id)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 413 |
| `GetAgent` | `MassEntityManager` | `MassAgent GetAgent(int agentId)` | `YamaEngine/AI/MassCrowdSystem.cs` | 373 |
| `GetAgent` | `SteeringSystem` | `SteeringAgent? GetAgent(int id)` | `YamaEngine/AI/SteeringSystem.cs` | 640 |
| `GetAgentCount` | `RVOSimulator` | `int GetAgentCount()` | `YamaEngine/AI/CrowdSimulationReal.cs` | 732 |
| `GetAgentFormation` | `FormationSystem` | `Formation? GetAgentFormation(int agentId)` | `YamaEngine/AI/FormationSystem.cs` | 538 |
| `GetAgentIdByLocation` | `MassEntityManager` | `int GetAgentIdByLocation(MassAgentChunk chunk, int slot)` | `YamaEngine/AI/MassCrowdSystem.cs` | 451 |
| `GetAgentIdByLocation` | `MassEntityManagerExtensions` | `static int GetAgentIdByLocation(this MassEntityManager mgr, MassAgentChunk chunk, int slot)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1731 |
| `GetAgentPosition` | `BTContext` | `Vector3 GetAgentPosition()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 904 |
| `GetAgentPositionFn` | `BTContext` | `Func<Vector3>? GetAgentPositionFn` | `YamaEngine/AI/BehaviorTreeV2.cs` | 895 |
| `GetAgentTargetPosition` | `Formation` | `Vector3? GetAgentTargetPosition(int agentId)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 993 |
| `GetAgentTargetPosition` | `FormationSystem` | `Vector3? GetAgentTargetPosition(int agentId)` | `YamaEngine/AI/FormationSystem.cs` | 542 |
| `GetAgents` | `AdvancedCrowdManager` | `List<CrowdAgent> GetAgents()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1678 |
| `GetAgents` | `CrowdManager` | `List<CrowdAgent> GetAgents()` | `YamaEngine/AI/NavigationSystem.cs` | 828 |
| `GetAgents` | `NavCrowd` | `IReadOnlyList<NavAgent> GetAgents()` | `YamaEngine/AI/NavigationMeshSystem.cs` | 611 |
| `GetAgentsSeeingTarget` | `PerceptionSystem` | `List<int> GetAgentsSeeingTarget(int targetId)` | `YamaEngine/AI/PerceptionSystem.cs` | 824 |
| `GetAllAgents` | `CrowdSimulationSystem` | `IEnumerable<CrowdAgent> GetAllAgents()` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 414 |
| `GetAllAgents` | `SteeringSystem` | `IEnumerable<SteeringAgent> GetAllAgents()` | `YamaEngine/AI/SteeringSystem.cs` | 654 |
| `GetAllCurrentStates` | `ParallelStateMachine` | `Dictionary<string, string> GetAllCurrentStates()` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 499 |
| `GetAllFormations` | `FormationSystem` | `IEnumerable<Formation> GetAllFormations()` | `YamaEngine/AI/FormationSystem.cs` | 517 |
| `GetAllLastKnownPositions` | `MemoryEntry` | `Dictionary<int, Vector3> GetAllLastKnownPositions()` | `YamaEngine/AI/PerceptionSystem.cs` | 877 |
| `GetAllScores` | `UtilityAIBrain` | `List<(string name, float score)> GetAllScores()` | `YamaEngine/AI/UtilityAISystem.cs` | 488 |
| `GetAllTargets` | `PerceptionComponent` | `IEnumerable<PerceptionTarget> GetAllTargets()` | `YamaEngine/AI/PerceptionSystem.cs` | 531 |
| `GetAllTiles` | `NavMesh` | `IReadOnlyList<NavMeshTile> GetAllTiles()` | `YamaEngine/AI/NavMeshQueryReal.cs` | 548 |
| `GetArea` | `NavMeshData` | `NavArea GetArea(byte areaId)` | `YamaEngine/AI/NavigationSystem.cs` | 231 |
| `GetAreaCost` | `NavQueryFilter` | `float GetAreaCost(byte areaId)` | `YamaEngine/AI/NavigationSystem.cs` | 294 |
| `GetAssignedTarget` | `TacticalCommander` | `int? GetAssignedTarget(int agentId)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 665 |
| `GetAvailableActions` | `AIDecisionMaker` | `IReadOnlyList<AIAction> GetAvailableActions()` | `YamaEngine/AI/AIControllerSystem.cs` | 630 |
| `GetAverageScore` | `EQSResult` | `float GetAverageScore()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 155 |
| `GetBool` | `Blackboard` | `bool GetBool(string key)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 365 |
| `GetBool` | `WorldState` | `bool GetBool(string key, bool def = false)` | `YamaEngine/AI/GOAPPlanner.cs` | 44 |
| `GetBrain` | `UtilityAIManager` | `UtilityAIBrain? GetBrain(int agentId)` | `YamaEngine/AI/UtilityAISystem.cs` | 689 |
| `GetClosestHostile` | `PerceptionComponent` | `PerceptionTarget? GetClosestHostile(int myFaction)` | `YamaEngine/AI/PerceptionSystem.cs` | 629 |
| `GetClosestHostile` | `PerceptionSystem` | `int? GetClosestHostile(int agentId)` | `YamaEngine/AI/PerceptionSystem.cs` | 816 |
| `GetClosestPoint` | `ZoneLane` | `Vector3 GetClosestPoint(Vector3 pos)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 296 |
| `GetClosestTarget` | `AIMemory` | `YamaEngine.GameFramework.Actor? GetClosestTarget(Vector3 fromPosition)` | `YamaEngine/AI/AIControllerSystem.cs` | 714 |
| `GetClosestTarget` | `AIPerceptionComponent` | `YamaEngine.GameFramework.Actor GetClosestTarget()` | `YamaEngine/AI/AIPerceptionSystem.cs` | 868 |
| `GetColumn` | `VoxelHeightfield` | `VoxelSpan? GetColumn(int x, int z)` | `YamaEngine/AI/NavMeshBaker.cs` | 159 |
| `GetComponent` | `PerceptionSystem` | `PerceptionComponent? GetComponent(int agentId)` | `YamaEngine/AI/PerceptionSystem.cs` | 694 |
| `GetConnectedLaneIds` | `ZoneGraphData` | `List<int> GetConnectedLaneIds(int laneId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 918 |
| `GetConnectedLanes` | `ZoneGraphData` | `List<ZoneLane> GetConnectedLanes(int laneId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 903 |
| `GetConnection` | `CompactSpan` | `int GetConnection(int dir)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 379 |
| `GetCorner` | `PathCorridor` | `Vector3 GetCorner()` | `YamaEngine/AI/PathSmoother.cs` | 316 |
| `GetCost` | `GOAPActionV2` | `float GetCost(GOAPContext context)` | `YamaEngine/AI/GOAPPlanner.cs` | 163 |
| `GetCost` | `GridGraph` | `float GetCost(int from, int to)` | `YamaEngine/AI/PathfindingSystem.cs` | 914 |
| `GetCost` | `NavMeshFilter` | `virtual float GetCost(NavMeshPoly poly)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 188 |
| `GetCost` | `NavMeshGraphAdapter` | `float GetCost(int from, int to)` | `YamaEngine/AI/PathfindingSystem.cs` | 1031 |
| `GetCurrentDirection` | `NavPath` | `Vector3 GetCurrentDirection()` | `YamaEngine/AI/NavigationMeshSystem.cs` | 297 |
| `GetCurrentNode` | `BTDebugger` | `BTNode? GetCurrentNode()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1998 |
| `GetCurrentState` | `StateTreeHandle` | `readonly string GetCurrentState()` | `YamaEngine/AI/StateTreeSystem.cs` | 152 |
| `GetCurrentState` | `StateTreeInstance` | `string GetCurrentState()` | `YamaEngine/AI/StateTreeSystem.cs` | 1430 |
| `GetCurrentStateHierarchy` | `HierarchicalStateMachine` | `List<State<T>> GetCurrentStateHierarchy()` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 625 |
| `GetCurrentStatePath` | `HierarchicalStateMachine` | `string GetCurrentStatePath()` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 609 |
| `GetDebugData` | `FormationSystem` | `FormationDebugData GetDebugData()` | `YamaEngine/AI/FormationSystem.cs` | 668 |
| `GetDebugInfo` | `PlayAnimationStateTask` | `override string GetDebugInfo()` | `YamaEngine/AI/StateTreeSystem.cs` | 616 |
| `GetDebugInfo` | `StateTreeCondition` | `virtual string GetDebugInfo()` | `YamaEngine/AI/StateTreeSystem.cs` | 746 |
| `GetDebugInfo` | `StateTreeTask` | `virtual string GetDebugInfo()` | `YamaEngine/AI/StateTreeSystem.cs` | 221 |
| `GetDebugInfo` | `WaitTask` | `override string GetDebugInfo()` | `YamaEngine/AI/StateTreeSystem.cs` | 397 |
| `GetDebugInfo` | `ZoneGraphDebugger` | `string GetDebugInfo()` | `YamaEngine/AI/ZoneGraphSystem.cs` | 2005 |
| `GetDebugSummary` | `StateTreeDebugger` | `string GetDebugSummary()` | `YamaEngine/AI/StateTreeSystem.cs` | 1988 |
| `GetEntityId` | `Blackboard` | `int GetEntityId(string key)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 421 |
| `GetEntry` | `LongTermMemory` | `LongTermMemoryEntry? GetEntry(string typeTag)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 540 |
| `GetEntry` | `SmartObjectDatabase` | `SmartObjectEntry? GetEntry(int objectId)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 422 |
| `GetExecutionPath` | `BTDebugger` | `List<BTNode> GetExecutionPath()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 2006 |
| `GetFloat` | `Blackboard` | `float GetFloat(string key)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 393 |
| `GetFloat` | `WorldState` | `float GetFloat(string key, float def = 0f)` | `YamaEngine/AI/GOAPPlanner.cs` | 54 |
| `GetFocusTarget` | `EnhancedPerceptionComponent` | `EnhancedPerceptionTarget? GetFocusTarget()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 784 |
| `GetFormation` | `FormationSystem` | `Formation? GetFormation(int id)` | `YamaEngine/AI/FormationSystem.cs` | 516 |
| `GetForward` | `PerceptionComponent` | `Vector3 GetForward()` | `YamaEngine/AI/PerceptionSystem.cs` | 535 |
| `GetFullLog` | `RcContext` | `string GetFullLog()` | `YamaEngine/AI/NavMeshBakingReal.cs` | 134 |
| `GetGroup` | `MassFormationManager` | `MassGroup? GetGroup(int groupId)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1085 |
| `GetHashCode` | `GOAPStateKey` | `override int GetHashCode()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 64 |
| `GetHashCode` | `SlotRef` | `override int GetHashCode()` | `YamaEngine/AI/SmartObjectsSystem.cs` | 134 |
| `GetHeight` | `Heightfield` | `float GetHeight(int x, int z)` | `YamaEngine/AI/NavMeshGenerator.cs` | 151 |
| `GetHeuristic` | `GridGraph` | `float GetHeuristic(int from, int to)` | `YamaEngine/AI/PathfindingSystem.cs` | 925 |
| `GetHeuristic` | `NavMeshGraphAdapter` | `float GetHeuristic(int from, int to)` | `YamaEngine/AI/PathfindingSystem.cs` | 1041 |
| `GetHighestThreatTarget` | `AIMemory` | `YamaEngine.GameFramework.Actor? GetHighestThreatTarget()` | `YamaEngine/AI/AIControllerSystem.cs` | 732 |
| `GetInt` | `Blackboard` | `int GetInt(string key)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 379 |
| `GetInt` | `WorldState` | `int GetInt(string key, int def = 0)` | `YamaEngine/AI/GOAPPlanner.cs` | 49 |
| `GetKey` | `BTBlackboardDefinition` | `BTBlackboardKeyDef? GetKey(string name)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 181 |
| `GetKeyIndex` | `BTBlackboardDefinition` | `int GetKeyIndex(string name)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 175 |
| `GetKeys` | `GOAPState` | `IEnumerable<string> GetKeys()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 97 |
| `GetKnownTargets` | `AIMemory` | `List<YamaEngine.GameFramework.Actor> GetKnownTargets()` | `YamaEngine/AI/AIControllerSystem.cs` | 705 |
| `GetKnownTargets` | `AIPerceptionComponent` | `Dictionary<YamaEngine.GameFramework.Actor, AIStimulus> GetKnownTargets()` | `YamaEngine/AI/AIPerceptionSystem.cs` | 855 |
| `GetLane` | `ZoneGraphData` | `ZoneLane? GetLane(int laneId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 725 |
| `GetLaneBoundaries` | `ZoneGraphDebugger` | `List<(Vector3 start, Vector3 end, ZoneTag tags)> GetLaneBoundaries()` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1936 |
| `GetLaneConnections` | `ZoneGraphDebugger` | `List<(Vector3 from, Vector3 to)> GetLaneConnections()` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1986 |
| `GetLaneOccupancyCount` | `ZoneTrafficSystem` | `int GetLaneOccupancyCount(int laneId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1629 |
| `GetLaneOccupants` | `ZoneTrafficSystem` | `List<int> GetLaneOccupants(int laneId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1635 |
| `GetLaneSegments` | `ZoneGraphDebugger` | `List<(Vector3 start, Vector3 end, ZoneTag tags)> GetLaneSegments()` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1917 |
| `GetLaneTypeStats` | `ZoneGraphDebugger` | `Dictionary<ZoneLaneType, int> GetLaneTypeStats()` | `YamaEngine/AI/ZoneGraphSystem.cs` | 2037 |
| `GetLanesAtCell` | `ZoneSpatialHash` | `List<int> GetLanesAtCell(Vector3 pos)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 606 |
| `GetLanesNear` | `ZoneSpatialHash` | `List<int> GetLanesNear(Vector3 pos, float radius)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 618 |
| `GetLastKnownPosition` | `AIMemory` | `Vector3? GetLastKnownPosition(YamaEngine.GameFramework.Actor target)` | `YamaEngine/AI/AIControllerSystem.cs` | 689 |
| `GetLastKnownPosition` | `AIMemory` | `Vector3? GetLastKnownPosition()` | `YamaEngine/AI/AIControllerSystem.cs` | 697 |
| `GetLastKnownPosition` | `EnhancedPerceptionComponent` | `Vector3? GetLastKnownPosition(int targetId)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 785 |
| `GetLastKnownPosition` | `PerceptionComponent` | `Vector3? GetLastKnownPosition(int targetId)` | `YamaEngine/AI/PerceptionSystem.cs` | 643 |
| `GetLightPhase` | `ZoneTrafficSystem` | `TrafficLightPhase GetLightPhase(int laneId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1649 |
| `GetLinks` | `DynamicNavMesh` | `List<NavMeshLink> GetLinks()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1588 |
| `GetMachine` | `ParallelStateMachine` | `StateMachine<T>? GetMachine(string name)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 467 |
| `GetModifiers` | `DynamicNavMesh` | `List<NavMeshModifier> GetModifiers()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1591 |
| `GetNeighbors` | `GridGraph` | `IEnumerable<(int neighbor, float cost)> GetNeighbors(int node)` | `YamaEngine/AI/PathfindingSystem.cs` | 935 |
| `GetNeighbors` | `NavMeshGraphAdapter` | `IEnumerable<(int neighbor, float cost)> GetNeighbors(int node)` | `YamaEngine/AI/PathfindingSystem.cs` | 1044 |
| `GetNextStateName` | `StateTreeAsset` | `string? GetNextStateName(string currentName)` | `YamaEngine/AI/StateTreeSystem.cs` | 1289 |
| `GetNodePosition` | `GridGraph` | `Vector3 GetNodePosition(int node)` | `YamaEngine/AI/PathfindingSystem.cs` | 957 |
| `GetNodePosition` | `NavMeshGraphAdapter` | `Vector3 GetNodePosition(int node)` | `YamaEngine/AI/PathfindingSystem.cs` | 1047 |
| `GetOccupiedSlots` | `Formation` | `IEnumerable<(int slotIdx, int agentId)> GetOccupiedSlots()` | `YamaEngine/AI/CrowdSimulationReal.cs` | 984 |
| `GetOwnerForward` | `EnhancedPerceptionComponent` | `Vector3 GetOwnerForward()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 701 |
| `GetOwnerPosition` | `EnhancedPerceptionComponent` | `Vector3 GetOwnerPosition()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 699 |
| `GetPath` | `MassEntityManager` | `List<Vector3>? GetPath(int agentId)` | `YamaEngine/AI/MassCrowdSystem.cs` | 408 |
| `GetPatrolLoop` | `MassEntityManager` | `List<Vector3>? GetPatrolLoop(int agentId)` | `YamaEngine/AI/MassCrowdSystem.cs` | 419 |
| `GetPointAt` | `NavPath` | `Vector3 GetPointAt(float parameter)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 275 |
| `GetPoly` | `NavMesh` | `NavMeshPoly? GetPoly(NavMeshPolyRef ref_)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 518 |
| `GetPolyNeighbors` | `NavMesh` | `List<(NavMeshPolyRef neighbor, int edge)> GetPolyNeighbors(NavMeshPolyRef ref_)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 562 |
| `GetPolyVertex` | `NavMesh` | `Vector3 GetPolyVertex(NavMeshTile tile, int vertIdx)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 554 |
| `GetPositionAtDistance` | `ZoneLane` | `Vector3 GetPositionAtDistance(float distance)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 271 |
| `GetPositionAtDistance` | `ZonePath` | `Vector3 GetPositionAtDistance(float distance)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 979 |
| `GetPositionAtT` | `ZoneLane` | `Vector3 GetPositionAtT(float t)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 261 |
| `GetPositionAtT` | `ZonePath` | `Vector3 GetPositionAtT(float t)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1005 |
| `GetPriority` | `GOAPGoalV2` | `float GetPriority(GOAPContext ctx)` | `YamaEngine/AI/GOAPPlanner.cs` | 200 |
| `GetProgress` | `PathFollowing` | `float GetProgress()` | `YamaEngine/AI/NavMeshQueryReal.cs` | 2046 |
| `GetRandomTopItem` | `EQSResult` | `EQSQueryItem GetRandomTopItem(float percentage = 0.3f)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 145 |
| `GetRegisteredQueryNames` | `EQSManager` | `List<string> GetRegisteredQueryNames()` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 889 |
| `GetRegisteredTreeNames` | `BehaviorTreeManager` | `List<string> GetRegisteredTreeNames()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1872 |
| `GetRemainingDistance` | `PathFollowing` | `float GetRemainingDistance(Vector3 agentPos)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 2053 |
| `GetRemainingPath` | `PathCorridor` | `List<Vector3> GetRemainingPath()` | `YamaEngine/AI/PathSmoother.cs` | 320 |
| `GetShape` | `ZoneGraphData` | `ZoneShape? GetShape(int shapeId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 731 |
| `GetShapeOutlines` | `ZoneGraphDebugger` | `List<List<Vector3>> GetShapeOutlines()` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1967 |
| `GetShapesNear` | `ZoneSpatialHash` | `List<int> GetShapesNear(Vector3 pos)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 643 |
| `GetShapesNear` | `ZoneSpatialHash` | `List<int> GetShapesNear(Vector3 pos, float radius)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 652 |
| `GetSlot` | `SmartObjectDatabase` | `SmartObjectSlot? GetSlot(SlotRef slotRef)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 414 |
| `GetSlotWorldPosition` | `Formation` | `Vector3 GetSlotWorldPosition(int slotIndex, Vector3 leaderPosition, Vector3 leaderForward)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1133 |
| `GetSmellAt` | `SmellSense` | `float GetSmellAt(Vector3 pos)` | `YamaEngine/AI/PerceptionSystem.cs` | 427 |
| `GetSnapshot` | `StateTreeDebugger` | `StateTreeDebugSnapshot? GetSnapshot(int entityId)` | `YamaEngine/AI/StateTreeSystem.cs` | 1977 |
| `GetSpan` | `Heightfield` | `VoxelSpan? GetSpan(int x, int z)` | `YamaEngine/AI/NavMeshGenerator.cs` | 172 |
| `GetSpanIndex` | `BakerCompactHeightfield` | `int GetSpanIndex(int x, int z, int i)` | `YamaEngine/AI/NavMeshBaker.cs` | 265 |
| `GetStandPosition` | `CoverPoint` | `Vector3 GetStandPosition(float offset = 0.3f)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 95 |
| `GetState` | `StateMachine` | `State<T>? GetState(string name)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 272 |
| `GetState` | `StateTreeAsset` | `StateTreeState? GetState(string name)` | `YamaEngine/AI/StateTreeSystem.cs` | 1275 |
| `GetStateAtPath` | `HierarchicalStateMachine` | `State<T>? GetStateAtPath(string path)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 643 |
| `GetStateDescription` | `BTDebugger` | `string GetStateDescription()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 2000 |
| `GetStateHash` | `GOAPState` | `int GetStateHash()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 126 |
| `GetStateNames` | `StateMachine` | `List<string> GetStateNames()` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 279 |
| `GetStats` | `CrowdSimulationSystem` | `CrowdStats GetStats()` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 691 |
| `GetStatsString` | `AdvancedNavigationSystem` | `string GetStatsString()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 2059 |
| `GetStatsString` | `NavigationSystem` | `string GetStatsString()` | `YamaEngine/AI/NavigationSystem.cs` | 1657 |
| `GetStatus` | `StateTreeHandle` | `readonly EStateTreeRunStatus GetStatus()` | `YamaEngine/AI/StateTreeSystem.cs` | 156 |
| `GetStatus` | `StateTreeInstance` | `EStateTreeRunStatus GetStatus()` | `YamaEngine/AI/StateTreeSystem.cs` | 1433 |
| `GetStimulus` | `PerceptionSystem` | `PerceptionStimulus? GetStimulus(int id)` | `YamaEngine/AI/PerceptionSystem.cs` | 720 |
| `GetStimulusForTarget` | `AIPerceptionComponent` | `AIStimulus GetStimulusForTarget(YamaEngine.GameFramework.Actor target)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 861 |
| `GetString` | `WorldState` | `string GetString(string key, string def = "")` | `YamaEngine/AI/GOAPPlanner.cs` | 59 |
| `GetTAtClosestPoint` | `ZoneLane` | `float GetTAtClosestPoint(Vector3 pos)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 334 |
| `GetTarget` | `BTMoveTo` | `Func<BTContext, Vector3> GetTarget` | `YamaEngine/AI/BehaviorTreeV2.cs` | 793 |
| `GetTarget` | `PerceptionComponent` | `PerceptionTarget? GetTarget(int targetId)` | `YamaEngine/AI/PerceptionSystem.cs` | 532 |
| `GetTargetsBySense` | `AIPerceptionComponent` | `List<YamaEngine.GameFramework.Actor> GetTargetsBySense(AISenseType senseType)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 888 |
| `GetTeamMemberCount` | `AITeamPerception` | `int GetTeamMemberCount(AITeamId teamId)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 997 |
| `GetThreat` | `ThreatField` | `float GetThreat(Vector3 pos)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 516 |
| `GetTile` | `NavMesh` | `NavMeshTile? GetTile(NavMeshPolyRef ref_)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 509 |
| `GetTileAt` | `NavMesh` | `NavMeshTile? GetTileAt(int x, int y)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 502 |
| `GetTopItems` | `EQSResult` | `List<EQSQueryItem> GetTopItems(int count)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 139 |
| `GetTree` | `BehaviorTreeManager` | `BehaviorTree? GetTree(Guid assetId)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1783 |
| `GetValue` | `BlackboardKeySelector` | `T? GetValue(Blackboard bb)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 129 |
| `GetVar` | `UtilityAIContext` | `float GetVar(string key, float def = 0f)` | `YamaEngine/AI/UtilityAISystem.cs` | 342 |
| `GetVector3` | `Blackboard` | `Vector3 GetVector3(string key)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 407 |
| `GetVertices` | `NavPoly` | `List<Vector3> GetVertices(NavTile tile)` | `YamaEngine/AI/NavigationSystem.cs` | 124 |
| `GetVertices` | `RVOObstacle` | `(Vector2 left, Vector2 right) GetVertices()` | `YamaEngine/AI/CrowdSimulationReal.cs` | 162 |
| `GetVisibleTargets` | `PerceptionComponent` | `List<PerceptionTarget> GetVisibleTargets()` | `YamaEngine/AI/PerceptionSystem.cs` | 620 |
| `GetVisibleTargets` | `PerceptionSystem` | `List<int> GetVisibleTargets(int agentId)` | `YamaEngine/AI/PerceptionSystem.cs` | 806 |
| `Giver` | `QuestSpec` | `string Giver = ""` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1260 |
| `GlobalDecisionInterval` | `UtilityAIManager` | `float GlobalDecisionInterval` | `YamaEngine/AI/UtilityAISystem.cs` | 672 |
| `GlobalLineOfSight` | `PerceptionSystem` | `Func<Vector3, Vector3, bool>? GlobalLineOfSight` | `YamaEngine/AI/PerceptionSystem.cs` | 667 |
| `GoToHistoryState` | `StateMachine` | `void GoToHistoryState(string sourceState, T context)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 368 |
| `Goal` | `GOAPDomainBuilder` | `GOAPDomainBuilder Goal(string name, float priority, Action<WorldState> desired)` | `YamaEngine/AI/GOAPPlanner.cs` | 728 |
| `GoalDynamic` | `GOAPDomainBuilder` | `GOAPDomainBuilder GoalDynamic(string name, Func<GOAPContext, float> priorityFn, Action<WorldState> desired)` | `YamaEngine/AI/GOAPPlanner.cs` | 736 |
| `GoalName` | `GOAPGoal` | `string GoalName` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 484 |
| `Goals` | `GOAPAgent` | `List<GOAPGoal> Goals` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 669 |
| `Graph` | `PathfindingSystem` | `IPathGraph? Graph` | `YamaEngine/AI/PathfindingSystem.cs` | 1086 |
| `Graph` | `ZoneGraphDebugger` | `ZoneGraphData Graph` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1904 |
| `Graph` | `ZoneGraphSystem` | `ZoneGraphData Graph` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1204 |
| `Graph` | `ZoneLaneFollowing` | `ZoneGraphData Graph` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1414 |
| `Graph` | `ZonePath` | `ZoneGraphData? Graph` | `YamaEngine/AI/ZoneGraphSystem.cs` | 942 |
| `Graph` | `ZonePathfinder` | `ZoneGraphData Graph` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1026 |
| `Graph` | `ZoneTrafficSystem` | `ZoneGraphData Graph` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1533 |
| `Grass` | `NavArea` | `static NavArea Grass` | `YamaEngine/AI/NavigationSystem.cs` | 36 |
| `Grass` | `NavMeshArea` | `static NavMeshArea Grass` | `YamaEngine/AI/NavigationMeshSystem.cs` | 134 |
| `GreenDuration` | `ZoneTrafficSystem` | `float GreenDuration = 15f` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1542 |
| `GridCellSize` | `SmellSense` | `float GridCellSize = 2f` | `YamaEngine/AI/PerceptionSystem.cs` | 372 |
| `GridGraph` | `GridGraph` | `GridGraph(int w, int h, float cellSize, Vector3 origin)` | `YamaEngine/AI/PathfindingSystem.cs` | 891 |
| `GridH` | `FlowFieldFollowBehavior` | `int GridW, GridH` | `YamaEngine/AI/SteeringSystem.cs` | 526 |
| `GridSize` | `EQSGenerator_Grid` | `float GridSize` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 276 |
| `GridX` | `NavMeshTile` | `int GridX` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 244 |
| `GridX` | `NavTile` | `int GridX` | `YamaEngine/AI/NavigationSystem.cs` | 160 |
| `GridZ` | `NavMeshTile` | `int GridZ` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 246 |
| `GridZ` | `NavTile` | `int GridZ` | `YamaEngine/AI/NavigationSystem.cs` | 162 |
| `GroupCenter` | `AgentGroup` | `Vector3 GroupCenter` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 84 |
| `GroupCount` | `CrowdStats` | `int GroupCount` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 722 |
| `GroupId` | `CrowdAgent` | `int GroupId` | `YamaEngine/AI/NavigationSystem.cs` | 757 |
| `GroupId` | `MassAgent` | `int GroupId` | `YamaEngine/AI/MassCrowdSystem.cs` | 143 |
| `GroupId` | `MassGroup` | `int GroupId` | `YamaEngine/AI/MassCrowdSystem.cs` | 1043 |
| `GroupIds` | `MassAgentChunk` | `readonly int[] GroupIds = new int[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 196 |
| `GroupVelocity` | `AgentGroup` | `Vector3 GroupVelocity` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 85 |
| `Groups` | `MassFormationManager` | `IReadOnlyCollection<MassGroup> Groups` | `YamaEngine/AI/MassCrowdSystem.cs` | 1073 |
| `HCost` | `GOAPPlanner` | `float HCost` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 640 |
| `HalfSize` | `NavMeshModifier` | `Vector3 HalfSize` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 461 |
| `HasAgent` | `MassEntityManager` | `bool HasAgent(int agentId)` | `YamaEngine/AI/MassCrowdSystem.cs` | 370 |
| `HasAllTags` | `ZoneLane` | `bool HasAllTags(ZoneTag required)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 371 |
| `HasAllTags` | `ZoneShape` | `bool HasAllTags(ZoneTag required)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 509 |
| `HasAmmo` | `ConsiderationPresets` | `static Consideration HasAmmo(Func<UtilityAIContext, float> ammoFn)` | `YamaEngine/AI/UtilityAISystem.cs` | 534 |
| `HasAnyTag` | `ZoneLane` | `bool HasAnyTag(ZoneTag any)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 374 |
| `HasArrived` | `NavAgent` | `bool HasArrived` | `YamaEngine/AI/NavigationMeshSystem.cs` | 373 |
| `HasBool` | `WorldState` | `bool HasBool(string key)` | `YamaEngine/AI/GOAPPlanner.cs` | 46 |
| `HasBreakpoint` | `BTNode` | `bool HasBreakpoint` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 562 |
| `HasCover` | `TacticalPosition` | `bool HasCover` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 759 |
| `HasCoverScore` | `EQSTest_Cover` | `float HasCoverScore` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 647 |
| `HasDesiredLane` | `ZoneGraphComponent` | `bool HasDesiredLane` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1183 |
| `HasFloat` | `WorldState` | `bool HasFloat(string key)` | `YamaEngine/AI/GOAPPlanner.cs` | 56 |
| `HasFreeSlot` | `MassAgentChunk` | `bool HasFreeSlot` | `YamaEngine/AI/MassCrowdSystem.cs` | 242 |
| `HasInt` | `WorldState` | `bool HasInt(string key)` | `YamaEngine/AI/GOAPPlanner.cs` | 51 |
| `HasKey` | `Blackboard` | `bool HasKey(string name)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 317 |
| `HasKey` | `GOAPState` | `bool HasKey(string key)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 91 |
| `HasLane` | `ZoneGraphComponent` | `bool HasLane` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1181 |
| `HasLineOfSight` | `ThreatAssessment` | `bool HasLineOfSight` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 108 |
| `HasPath` | `PathCorridor` | `bool HasPath` | `YamaEngine/AI/PathSmoother.cs` | 218 |
| `HasPath` | `PathFollowing` | `bool HasPath` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1986 |
| `HasPlan` | `GOAPExecutor` | `bool HasPlan` | `YamaEngine/AI/GOAPPlanner.cs` | 464 |
| `HasTag` | `ZoneLane` | `bool HasTag(ZoneTag tag)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 368 |
| `HasTag` | `ZoneShape` | `bool HasTag(ZoneTag tag)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 506 |
| `HasTarget` | `CrowdAgent` | `bool HasTarget` | `YamaEngine/AI/NavigationSystem.cs` | 745 |
| `HasTargetCondition` | `HasTargetCondition` | `HasTargetCondition()` | `YamaEngine/AI/StateTreeSystem.cs` | 892 |
| `HashCellSize` | `ZoneGraphBuilder` | `float HashCellSize = 16f` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1767 |
| `HashCellSize` | `ZoneGraphData` | `float HashCellSize` | `YamaEngine/AI/ZoneGraphSystem.cs` | 695 |
| `HashGridSize` | `GeneratedNavMesh` | `int HashGridSize = 16` | `YamaEngine/AI/NavMeshGenerator.cs` | 223 |
| `HashKey` | `GeneratedNavMesh` | `long HashKey(Vector3 p)` | `YamaEngine/AI/NavMeshGenerator.cs` | 246 |
| `Header` | `NavMeshQueryData` | `NavMeshHeader Header` | `YamaEngine/AI/NavMeshQueryReal.cs` | 147 |
| `Heal` | `UtilityActionPresets` | `static UtilityAction Heal(` | `YamaEngine/AI/UtilityAISystem.cs` | 635 |
| `HealAmount` | `AIAction_Heal` | `float HealAmount` | `YamaEngine/AI/AIControllerSystem.cs` | 458 |
| `HealAmount` | `GOAPAction_Heal` | `float HealAmount` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 436 |
| `HealInterval` | `AIAction_Heal` | `float HealInterval` | `YamaEngine/AI/AIControllerSystem.cs` | 459 |
| `Health` | `SquadMember` | `float Health` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 209 |
| `HealthCondition` | `HealthCondition` | `HealthCondition()` | `YamaEngine/AI/StateTreeSystem.cs` | 927 |
| `HealthKey` | `HealthCondition` | `string HealthKey = "Health"` | `YamaEngine/AI/StateTreeSystem.cs` | 919 |
| `HealthPercent` | `AIController` | `float HealthPercent` | `YamaEngine/AI/AIControllerSystem.cs` | 955 |
| `HearingConfig` | `AIPerceptionConfig` | `AISenseConfig HearingConfig` | `YamaEngine/AI/AIPerceptionSystem.cs` | 185 |
| `HearingRange` | `AISense_Hearing` | `float HearingRange` | `YamaEngine/AI/AIPerceptionSystem.cs` | 390 |
| `HearingSense` | `HearingSense` | `HearingSense()` | `YamaEngine/AI/PerceptionSystem.cs` | 308 |
| `HearingStrength` | `PerceptionFilter` | `float HearingStrength(Vector3 ownerPos, float range, Vector3 soundPos, float noiseLoudness)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 232 |
| `Height` | `BakerCompactHeightfield` | `int Height` | `YamaEngine/AI/NavMeshBaker.cs` | 240 |
| `Height` | `BakerCompactSpan` | `ushort Height` | `YamaEngine/AI/NavMeshBaker.cs` | 229 |
| `Height` | `CompactHeightfield` | `int Height` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 126 |
| `Height` | `FlowField` | `readonly int Width, Height` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 200 |
| `Height` | `GridGraph` | `int Width, Height` | `YamaEngine/AI/PathfindingSystem.cs` | 882 |
| `Height` | `Heightfield` | `int Height` | `YamaEngine/AI/NavMeshGenerator.cs` | 92 |
| `Height` | `InfluenceMap` | `readonly int Width, Height` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 443 |
| `Height` | `NavAgentProperties` | `float Height` | `YamaEngine/AI/NavigationMeshSystem.cs` | 337 |
| `Height` | `NavMeshObstacle` | `float Height` | `YamaEngine/AI/NavigationMeshSystem.cs` | 173 |
| `Height` | `RVOAgent` | `float Height` | `YamaEngine/AI/CrowdSimulationReal.cs` | 66 |
| `Height` | `RcCompactHeightfield` | `int Height` | `YamaEngine/AI/NavMeshBakingReal.cs` | 307 |
| `Height` | `RcHeightfield` | `int Height` | `YamaEngine/AI/NavMeshBakingReal.cs` | 244 |
| `Height` | `Span` | `int Height` | `YamaEngine/AI/NavMeshBakingReal.cs` | 286 |
| `Height` | `ThreatField` | `int Width, Height` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 481 |
| `Height` | `VoxelHeightfield` | `int Height` | `YamaEngine/AI/NavMeshBaker.cs` | 140 |
| `Heightfield` | `Heightfield` | `Heightfield(int w, int h, int d, Vector3 min, Vector3 max, float cs, float ch)` | `YamaEngine/AI/NavMeshGenerator.cs` | 107 |
| `Heightfield` | `Heightfield` | `Heightfield(int width, int height)` | `YamaEngine/AI/NavMeshGenerator.cs` | 118 |
| `Heuristic` | `ZonePathfinder` | `float Heuristic(ZoneLane a, ZoneLane b)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1140 |
| `HeuristicWeight` | `AStarPathfinder` | `float HeuristicWeight` | `YamaEngine/AI/PathfindingSystem.cs` | 232 |
| `HeuristicWeight` | `GOAPPlannerV2` | `float HeuristicWeight = 1f` | `YamaEngine/AI/GOAPPlanner.cs` | 297 |
| `HeuristicWeight` | `ThetaStarPathfinder` | `float HeuristicWeight` | `YamaEngine/AI/PathfindingSystem.cs` | 394 |
| `HierarchicalStateMachine` | `HierarchicalStateMachine` | `HierarchicalStateMachine()` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 532 |
| `HighFatigue` | `ConsiderationPresets` | `static Consideration HighFatigue(Func<UtilityAIContext, float> fatigueFn)` | `YamaEngine/AI/UtilityAISystem.cs` | 550 |
| `HighThreat` | `ConsiderationPresets` | `static Consideration HighThreat(Func<UtilityAIContext, float> threatFn)` | `YamaEngine/AI/UtilityAISystem.cs` | 546 |
| `HistoryWindow` | `GameMasterAI` | `int HistoryWindow = 10` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1363 |
| `HoldDuration` | `CoverInteraction` | `float HoldDuration = 4f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1155 |
| `HoldDuration` | `PatrolSentryInteraction` | `float HoldDuration = 6f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1272 |
| `HttpClient` | `LLMProviderBase` | `static readonly HttpClient Http = new HttpClient()` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 309 |
| `Hungry` | `ConsiderationPresets` | `static Consideration Hungry(Func<UtilityAIContext, float> hungerFn)` | `YamaEngine/AI/UtilityAISystem.cs` | 558 |
| `ID` | `RVOAgent` | `int ID` | `YamaEngine/AI/CrowdSimulationReal.cs` | 57 |
| `ID` | `RVOObstacle` | `int ID` | `YamaEngine/AI/CrowdSimulationReal.cs` | 139 |
| `IDAStar` | `Pathfinding` | `static List<int>? IDAStar(NavMeshData navData, int startPolyRef, int endPolyRef,` | `YamaEngine/AI/NavigationSystem.cs` | 453 |
| `Id` | `AgentGroup` | `int Id` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 80 |
| `Id` | `Boid` | `int Id` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 29 |
| `Id` | `ChokePoint` | `int Id` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 355 |
| `Id` | `CoverPoint` | `int Id` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 81 |
| `Id` | `CrowdAgent` | `int Id` | `YamaEngine/AI/NavigationSystem.cs` | 711 |
| `Id` | `CrowdObstacle` | `int Id` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 74 |
| `Id` | `EnhancedPerceptionTarget` | `int Id` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 56 |
| `Id` | `FlankingRoute` | `int Id` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 576 |
| `Id` | `Formation` | `int Id` | `YamaEngine/AI/CrowdSimulationReal.cs` | 897 |
| `Id` | `NavArea` | `byte Id` | `YamaEngine/AI/NavigationSystem.cs` | 21 |
| `Id` | `NavLink` | `int Id` | `YamaEngine/AI/NavigationSystem.cs` | 50 |
| `Id` | `NavMeshArea` | `int Id` | `YamaEngine/AI/NavigationMeshSystem.cs` | 114 |
| `Id` | `NavMeshLink` | `int Id` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 397 |
| `Id` | `NavMeshModifier` | `int Id` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 457 |
| `Id` | `PerceptionStimulus` | `int Id` | `YamaEngine/AI/PerceptionSystem.cs` | 69 |
| `Id` | `SmartObjectRef` | `int Id` | `YamaEngine/AI/GOAPPlanner.cs` | 254 |
| `Id` | `SteeringAgent` | `int Id` | `YamaEngine/AI/SteeringSystem.cs` | 38 |
| `Id` | `SteeringObstacle` | `int Id` | `YamaEngine/AI/SteeringSystem.cs` | 93 |
| `Id` | `SwarmAgent` | `int Id` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 596 |
| `Id` | `VantagePoint` | `int Id` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 279 |
| `Idle` | `ConsiderationPresets` | `static Consideration Idle(Func<UtilityAIContext, bool> idleFn)` | `YamaEngine/AI/UtilityAISystem.cs` | 562 |
| `IgnoreFriendly` | `AISense_Sight` | `bool IgnoreFriendly` | `YamaEngine/AI/AIPerceptionSystem.cs` | 257 |
| `IgnoreY` | `NavMeshModifier` | `bool IgnoreY = true` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 469 |
| `InBounds` | `FlowField` | `bool InBounds(int x, int y)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 218 |
| `InBounds` | `Heightfield` | `bool InBounds(int x, int z)` | `YamaEngine/AI/NavMeshGenerator.cs` | 174 |
| `InBounds` | `InfluenceMap` | `bool InBounds(int x, int y)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 456 |
| `IncludeFlags` | `NavMeshFilter` | `ushort IncludeFlags = 0xFFFF` | `YamaEngine/AI/NavMeshQueryReal.cs` | 171 |
| `IncludeFlags` | `NavQueryFilter` | `ushort IncludeFlags = 0xFFFF` | `YamaEngine/AI/NavigationSystem.cs` | 277 |
| `Index` | `BTBlackboardKeyDef` | `int Index` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 108 |
| `Index` | `CompactHeightfield` | `int Index(int x, int z)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 198 |
| `Index` | `FlowField` | `int Index(int x, int y)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 217 |
| `Index` | `FormationSlot` | `int Index` | `YamaEngine/AI/CrowdSimulationReal.cs` | 858 |
| `Index` | `Heightfield` | `int Index(int x, int z)` | `YamaEngine/AI/NavMeshGenerator.cs` | 132 |
| `Index` | `InfluenceMap` | `int Index(int x, int y)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 455 |
| `Index` | `NavPoly` | `int Index` | `YamaEngine/AI/NavigationSystem.cs` | 95 |
| `Index` | `NavTile` | `int Index` | `YamaEngine/AI/NavigationSystem.cs` | 158 |
| `Index` | `RcCompactHeightfield` | `int Index(int x, int z)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 332 |
| `Index` | `RcHeightfield` | `int Index(int x, int z)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 275 |
| `Index` | `SwarmFormationSlot` | `int Index` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 349 |
| `InertiaWeight` | `UtilityAIBrain` | `float InertiaWeight = 0.1f` | `YamaEngine/AI/UtilityAISystem.cs` | 373 |
| `InfiniteLoop` | `LoopDecorator` | `bool InfiniteLoop` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 994 |
| `InfluenceMap` | `InfluenceMap` | `InfluenceMap(int width, int height, float cellSize, Vector2 origin)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 449 |
| `InfluenceRadius` | `NavMeshObstacle` | `float InfluenceRadius` | `YamaEngine/AI/NavigationMeshSystem.cs` | 175 |
| `Init` | `NavMesh` | `bool Init(NavMeshQueryData data)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 437 |
| `InitNode` | `BTForLoop` | `override void InitNode(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 769 |
| `InitNode` | `BTNode` | `virtual void InitNode(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 565 |
| `InitNode` | `BTTask_RunBehaviorTree` | `override void InitNode(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1455 |
| `InitNode` | `BTTask_Wait` | `override void InitNode(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1295 |
| `InitNode` | `BTTask_WaitBlackboardTime` | `override void InitNode(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1364 |
| `InitPersona` | `NPCDialogueSystem` | `void InitPersona(NPCPersona persona)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1206 |
| `InitialState` | `StateMachine` | `string InitialState` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 199 |
| `Initialize` | `AIPerceptionComponent` | `void Initialize(YamaEngine.GameFramework.Pawn owner)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 733 |
| `Initialize` | `BlackboardComponent` | `void Initialize(YamaEngine.GameFramework.Pawn owner, BTBlackboardDefinition definition)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 486 |
| `Initialize` | `BlackboardComponent` | `void Initialize(YamaEngine.GameFramework.Pawn owner, Blackboard sharedBlackboard)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 494 |
| `Initialize` | `DStarLitePathfinder` | `void Initialize(int start, int goal)` | `YamaEngine/AI/PathfindingSystem.cs` | 538 |
| `Initialize` | `NavigationSystem` | `void Initialize(YamaEngine.Core.NavMeshConfig config)` | `YamaEngine/AI/NavigationSystem.cs` | 1365 |
| `InitializeContext` | `BehaviorTreeV2` | `void InitializeContext(int agentId, Func<Vector3> getPos)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 938 |
| `InitializeTrafficLights` | `ZoneTrafficSystem` | `void InitializeTrafficLights()` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1564 |
| `InnerTest` | `EQSTest_Multiple` | `EQSTest InnerTest` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 676 |
| `InputFn` | `Consideration` | `Func<UtilityAIContext, float> InputFn` | `YamaEngine/AI/UtilityAISystem.cs` | 114 |
| `Insert` | `BinaryMinHeap` | `void Insert(AStarNode node)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 264 |
| `Insert` | `SpatialHashGridCrowdExtensions` | `static void Insert(this SpatialHashGrid grid, Vector3 pos, int id)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 839 |
| `Instance` | `BehaviorTreeManager` | `static BehaviorTreeManager Instance` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1745 |
| `Instance` | `EQSManager` | `static EQSManager Instance` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 809 |
| `Instance` | `SmartObjectRef` | `object Instance` | `YamaEngine/AI/GOAPPlanner.cs` | 256 |
| `Instance` | `StateTreeComponent` | `StateTreeInstance? Instance` | `YamaEngine/AI/StateTreeSystem.cs` | 1764 |
| `Instance` | `StateTreeContext` | `StateTreeInstance? Instance` | `YamaEngine/AI/StateTreeSystem.cs` | 1341 |
| `Instance` | `StateTreeHandle` | `StateTreeInstance? Instance` | `YamaEngine/AI/StateTreeSystem.cs` | 139 |
| `IntValue` | `SetBlackboardTask` | `int IntValue` | `YamaEngine/AI/StateTreeSystem.cs` | 494 |
| `Integrate` | `SteeringAgent` | `void Integrate(float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 68 |
| `Intensity` | `AIStimulus` | `float Intensity` | `YamaEngine/AI/AIPerceptionSystem.cs` | 93 |
| `InteractionCount` | `NPCMemoryEntry` | `int InteractionCount` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1163 |
| `InterestMap` | `InterestMap` | `InterestMap(int w, int h, float cs, Vector2 o) : base(w, h, cs, o)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 513 |
| `Interests` | `SwarmTacticalAnalyzer` | `InterestMap Interests` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 529 |
| `InterpolateUniform` | `AdvancedPathSmoother` | `static List<Vector3> InterpolateUniform(List<Vector3> path, float spacing)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1351 |
| `Interruptible` | `GOAPActionV2` | `bool Interruptible = true` | `YamaEngine/AI/GOAPPlanner.cs` | 143 |
| `Invalid` | `NavMeshPolyRef` | `static readonly NavMeshPolyRef Invalid = new NavMeshPolyRef` | `YamaEngine/AI/NavMeshQueryReal.cs` | 55 |
| `Invalid` | `SlotRef` | `static SlotRef Invalid` | `YamaEngine/AI/SmartObjectsSystem.cs` | 130 |
| `InverseLinear` | `ResponseCurve` | `static ResponseCurve InverseLinear(float slope = -1f, float center = 1f)` | `YamaEngine/AI/UtilityAISystem.cs` | 75 |
| `Invert` | `BehaviorTreeBuilder` | `BehaviorTreeBuilder Invert(string name = "Invert")` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 26 |
| `InvertInput` | `Consideration` | `bool InvertInput = false` | `YamaEngine/AI/UtilityAISystem.cs` | 122 |
| `Inverter` | `BTBuilder` | `BTBuilder Inverter()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1063 |
| `Is2D` | `SteeringAgent` | `bool Is2D = true; // 2D 模式只在 XZ 平面计算` | `YamaEngine/AI/SteeringSystem.cs` | 49 |
| `IsAborted` | `TacticalObjective` | `bool IsAborted` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 164 |
| `IsActive` | `BehaviorTreeV2` | `bool IsActive = true` | `YamaEngine/AI/BehaviorTreeV2.cs` | 922 |
| `IsActive` | `CrowdAgent` | `bool IsActive = true` | `YamaEngine/AI/NavigationSystem.cs` | 751 |
| `IsActive` | `Formation` | `bool IsActive` | `YamaEngine/AI/CrowdSimulationReal.cs` | 901 |
| `IsActive` | `MassAgent` | `bool IsActive` | `YamaEngine/AI/MassCrowdSystem.cs` | 153 |
| `IsActive` | `NavMeshModifierVolume` | `bool IsActive` | `YamaEngine/AI/NavigationMeshSystem.cs` | 207 |
| `IsActive` | `NavMeshObstacle` | `bool IsActive` | `YamaEngine/AI/NavigationMeshSystem.cs` | 177 |
| `IsActive` | `PerceptionStimulus` | `bool IsActive = true` | `YamaEngine/AI/PerceptionSystem.cs` | 86 |
| `IsAlive` | `SquadMember` | `bool IsAlive` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 211 |
| `IsAnimationFinished` | `BTContext` | `Func<string?, bool>? IsAnimationFinished` | `YamaEngine/AI/BehaviorTreeV2.cs` | 899 |
| `IsAreaPassable` | `NavQueryFilter` | `bool IsAreaPassable(byte areaId, ushort flags)` | `YamaEngine/AI/NavigationSystem.cs` | 286 |
| `IsAssigned` | `FollowerAgent` | `bool IsAssigned` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1251 |
| `IsAvailable` | `AIAction` | `bool IsAvailable` | `YamaEngine/AI/AIControllerSystem.cs` | 155 |
| `IsAvailable` | `GOAPAction` | `virtual bool IsAvailable(GOAPAgent agent)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 186 |
| `IsBidirectional` | `NavLink` | `bool IsBidirectional = true` | `YamaEngine/AI/NavigationSystem.cs` | 62 |
| `IsBlocked` | `SpatialReasoningSystem` | `bool IsBlocked(Vector3 from, Vector3 to, int fromId = -1, int toId = -1)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 697 |
| `IsBuilt` | `NavigationSystem` | `bool IsBuilt` | `YamaEngine/AI/NavigationSystem.cs` | 1335 |
| `IsColliding` | `VelocityObstacle` | `bool IsColliding` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 102 |
| `IsComplete` | `AIAction` | `virtual bool IsComplete(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 180 |
| `IsComplete` | `AIAction_Attack` | `override bool IsComplete(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 323 |
| `IsComplete` | `AIAction_Chase` | `override bool IsComplete(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 268 |
| `IsComplete` | `AIAction_Flee` | `override bool IsComplete(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 369 |
| `IsComplete` | `AIAction_Heal` | `override bool IsComplete(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 490 |
| `IsComplete` | `AIAction_Patrol` | `override bool IsComplete(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 219 |
| `IsComplete` | `AIAction_Rally` | `override bool IsComplete(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 520 |
| `IsComplete` | `AIAction_Search` | `override bool IsComplete(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 410 |
| `IsComplete` | `AIAction_UseCover` | `override bool IsComplete(AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 443 |
| `IsCompleted` | `TacticalObjective` | `bool IsCompleted` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 163 |
| `IsContinuous` | `UtilityAction` | `bool IsContinuous = false` | `YamaEngine/AI/UtilityAISystem.cs` | 190 |
| `IsCurrentlyVisible` | `PerceptionTarget` | `bool IsCurrentlyVisible` | `YamaEngine/AI/PerceptionSystem.cs` | 138 |
| `IsDebugMode` | `BTNodeContext` | `bool IsDebugMode` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 540 |
| `IsDisposed` | `NavigationSystem` | `bool IsDisposed` | `YamaEngine/AI/NavigationSystem.cs` | 1331 |
| `IsDurationExpired` | `AIState` | `bool IsDurationExpired()` | `YamaEngine/AI/AIControllerSystem.cs` | 92 |
| `IsDurationExpired` | `State` | `bool IsDurationExpired()` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 160 |
| `IsEnabled` | `AISense` | `bool IsEnabled` | `YamaEngine/AI/AIPerceptionSystem.cs` | 217 |
| `IsEnabled` | `BTDebugger` | `bool IsEnabled` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1996 |
| `IsEnabled` | `EQSGenerator` | `bool IsEnabled` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 172 |
| `IsEnabled` | `EQSTest` | `bool IsEnabled` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 407 |
| `IsEnabled` | `NavLink` | `bool IsEnabled = true` | `YamaEngine/AI/NavigationSystem.cs` | 68 |
| `IsEnabled` | `NavMeshLink` | `bool IsEnabled = true` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 415 |
| `IsEnabled` | `NavMeshModifier` | `bool IsEnabled = true` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 471 |
| `IsEnabled` | `PerceptionComponent` | `bool IsEnabled = true` | `YamaEngine/AI/PerceptionSystem.cs` | 505 |
| `IsEndOfPath` | `NavPath` | `bool IsEndOfPath(int currentIndex)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 307 |
| `IsExecuting` | `AIAction` | `bool IsExecuting` | `YamaEngine/AI/AIControllerSystem.cs` | 156 |
| `IsFeasible` | `ORCAPlane` | `bool IsFeasible(Vector2 velocity)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 46 |
| `IsFeasible` | `ORCASolver` | `bool IsFeasible(Vector3 v)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 361 |
| `IsInCombat` | `DynamicSpacingModifier` | `Func<bool> IsInCombat` | `YamaEngine/AI/FormationSystem.cs` | 312 |
| `IsInCombat` | `SquadStatus` | `bool IsInCombat` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 225 |
| `IsInCover` | `ThreatAssessment` | `bool IsInCover` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 110 |
| `IsInRange` | `GOAPAction` | `virtual bool IsInRange(GOAPAgent agent)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 183 |
| `IsInRange` | `GOAPAction_Attack` | `override bool IsInRange(GOAPAgent agent)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 277 |
| `IsInRange` | `GOAPAction_MoveTo` | `override bool IsInRange(GOAPAgent agent)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 235 |
| `IsInitialized` | `NavigationSystem` | `bool IsInitialized` | `YamaEngine/AI/NavigationSystem.cs` | 1329 |
| `IsInteracting` | `SmartObjectUserComponent` | `bool IsInteracting` | `YamaEngine/AI/SmartObjectsSystem.cs` | 764 |
| `IsLaneCongested` | `ZoneTrafficSystem` | `bool IsLaneCongested(int laneId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1643 |
| `IsLeaf` | `TileBvhNode` | `bool IsLeaf` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 362 |
| `IsLoaded` | `NavMeshTile` | `bool IsLoaded = true` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 254 |
| `IsLoaded` | `NavMeshTileCache` | `bool IsLoaded(int x, int z)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 587 |
| `IsLoaded` | `NavTile` | `bool IsLoaded` | `YamaEngine/AI/NavigationSystem.cs` | 178 |
| `IsMoving` | `NavAgent` | `bool IsMoving` | `YamaEngine/AI/NavigationMeshSystem.cs` | 371 |
| `IsMoving` | `NavAgentComponent` | `bool IsMoving` | `YamaEngine/AI/NavigationSystem.cs` | 1280 |
| `IsNew` | `EnhancedStimulus` | `bool IsNew` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 87 |
| `IsOccluded` | `AABBOcclusionChecker` | `bool IsOccluded(Vector3 from, Vector3 to)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 115 |
| `IsOccupied` | `CoverPoint` | `bool IsOccupied` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 82 |
| `IsOccupied` | `SmartObjectUserComponent` | `bool IsOccupied` | `YamaEngine/AI/SmartObjectsSystem.cs` | 767 |
| `IsOneShot` | `Transition` | `bool IsOneShot` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 53 |
| `IsPassable` | `NavMeshFilter` | `virtual bool IsPassable(NavMeshPoly poly)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 181 |
| `IsPathValid` | `PathfindingSystem` | `bool IsPathValid(PathResult path)` | `YamaEngine/AI/PathfindingSystem.cs` | 1172 |
| `IsPaused` | `CrowdAgent` | `bool IsPaused` | `YamaEngine/AI/NavigationSystem.cs` | 753 |
| `IsReachable` | `AdvancedNavigationSystem` | `bool IsReachable(Vector3 start, Vector3 end)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1985 |
| `IsReachable` | `NavMeshQuery` | `bool IsReachable(Vector3 start, Vector3 end)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1468 |
| `IsResolved` | `BlackboardKeySelector` | `bool IsResolved` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 127 |
| `IsRunning` | `BTNodeV2` | `bool IsRunning` | `YamaEngine/AI/BehaviorTreeV2.cs` | 122 |
| `IsRunning` | `BehaviorTreeInstance` | `bool IsRunning` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1658 |
| `IsRunning` | `HierarchicalStateMachine` | `bool IsRunning` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 524 |
| `IsRunning` | `ParallelStateMachine` | `bool IsRunning` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 445 |
| `IsRunning` | `StateMachine` | `bool IsRunning` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 215 |
| `IsSameTeam` | `AIPerceptionComponent` | `bool IsSameTeam(YamaEngine.GameFramework.Actor other)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 900 |
| `IsSatisfied` | `GOAPGoal` | `bool IsSatisfied(GOAPState worldState)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 490 |
| `IsSuccessful` | `EQSResult` | `bool IsSuccessful` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 115 |
| `IsSuspended` | `BehaviorTreeInstance` | `bool IsSuspended` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1659 |
| `IsTracked` | `AttentionSystem` | `bool IsTracked(int targetId)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 634 |
| `IsValid` | `AIMemory` | `bool IsValid` | `YamaEngine/AI/AIControllerSystem.cs` | 655 |
| `IsValid` | `EQSQueryItem` | `bool IsValid` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 47 |
| `IsValid` | `GOAPGoalV2` | `bool IsValid(GOAPContext ctx, float currentTime)` | `YamaEngine/AI/GOAPPlanner.cs` | 207 |
| `IsValid` | `MassAgent` | `bool IsValid` | `YamaEngine/AI/MassCrowdSystem.cs` | 113 |
| `IsValid` | `MassCrowdComponent` | `bool IsValid` | `YamaEngine/AI/MassCrowdSystem.cs` | 1424 |
| `IsValid` | `NavMeshPolyRef` | `bool IsValid` | `YamaEngine/AI/NavMeshQueryReal.cs` | 71 |
| `IsValid` | `PathResult` | `bool IsValid` | `YamaEngine/AI/PathfindingSystem.cs` | 65 |
| `IsValid` | `SlotRef` | `bool IsValid` | `YamaEngine/AI/SmartObjectsSystem.cs` | 127 |
| `IsValid` | `SmartObjectQueryResult` | `bool IsValid` | `YamaEngine/AI/SmartObjectsSystem.cs` | 315 |
| `IsValid` | `StateTreeHandle` | `readonly bool IsValid` | `YamaEngine/AI/StateTreeSystem.cs` | 149 |
| `IsValid` | `ZonePath` | `bool IsValid` | `YamaEngine/AI/ZoneGraphSystem.cs` | 967 |
| `IsValidFunc` | `GOAPGoalV2` | `Func<GOAPContext, bool>? IsValidFunc` | `YamaEngine/AI/GOAPPlanner.cs` | 192 |
| `IsWalkable` | `GridGraph` | `bool IsWalkable(int x, int z)` | `YamaEngine/AI/PathfindingSystem.cs` | 901 |
| `IsWalkable` | `Heightfield` | `bool IsWalkable(int x, int z)` | `YamaEngine/AI/NavMeshGenerator.cs` | 144 |
| `ItemName` | `GOAPAction_DropItem` | `string ItemName` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 323 |
| `ItemName` | `GOAPAction_PickupItem` | `string ItemName` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 300 |
| `ItemName` | `GOAPAction_UseItem` | `string ItemName` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 342 |
| `Items` | `EQSResult` | `List<EQSQueryItem> Items` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 109 |
| `Iterations` | `SmoothMethod` | `int Iterations` | `YamaEngine/AI/PathSmoother.cs` | 359 |
| `IterativeOptimize` | `FunnelPortal` | `bool IterativeOptimize` | `YamaEngine/AI/PathSmoother.cs` | 46 |
| `IterativePathSmoother` | `SmoothMethod` | `IterativePathSmoother()` | `YamaEngine/AI/PathSmoother.cs` | 367 |
| `J` | `LLMProviderBase` | `static string J(Dictionary<string, object> o)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 311 |
| `JPSPlusPathfinder` | `JPSPlusPathfinder` | `JPSPlusPathfinder(GridGraph grid)` | `YamaEngine/AI/PathfindingSystem.cs` | 720 |
| `JumpFilter` | `JumpFilter` | `JumpFilter()` | `YamaEngine/AI/NavMeshQueryReal.cs` | 225 |
| `KaptchaAgent` | `KaptchaAgent` | `KaptchaAgent() : base()` | `YamaEngine/AI/CrowdSimulationReal.cs` | 755 |
| `KaptchaAgent` | `KaptchaAgent` | `KaptchaAgent(int id, Vector3 position, float radius = 0.3f, float maxSpeed = 3.0f)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 757 |
| `KeepCondition` | `KeepRunning` | `Func<BTNodeContext, bool>? KeepCondition` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1084 |
| `KeepRunning` | `KeepRunning` | `KeepRunning()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1086 |
| `Key` | `BTBlackboardCheck` | `string Key` | `YamaEngine/AI/BehaviorTreeV2.cs` | 595 |
| `Key` | `BlackboardCondition` | `string Key = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 782 |
| `Key` | `BlackboardEntry` | `string Key` | `YamaEngine/AI/BehaviorTreeV2.cs` | 58 |
| `Key` | `GOAPStateKey` | `string Key` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 47 |
| `Key` | `SetBlackboardTask` | `string Key = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 485 |
| `KeyName` | `BTTask_ClearBlackboardValue` | `string KeyName` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1411 |
| `KeyName` | `BTTask_SetBlackboardValue` | `string KeyName` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1388 |
| `KeyName` | `EQSTest_Blackboard` | `string KeyName` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 577 |
| `KeyType` | `BTBlackboardCheck` | `BlackboardKeyType KeyType` | `YamaEngine/AI/BehaviorTreeV2.cs` | 596 |
| `KeyType` | `BTBlackboardKeyDef` | `BlackboardKeyType KeyType` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 106 |
| `Keys` | `BTBlackboardDefinition` | `IReadOnlyList<BTBlackboardKeyDef> Keys` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 157 |
| `Kills` | `PlayerBehaviorSnapshot` | `int Kills` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1339 |
| `Kind` | `LLMBehaviorNode` | `string Kind = "Task";   // Sequence/Selector/Parallel/Condition/Repeater/Inverter/Task/Wait/MoveTo` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1037 |
| `KnowledgeTopics` | `NPCPersona` | `string[] KnowledgeTopics = Array.Empty<string>()` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1155 |
| `LLMClient` | `LLMClient` | `LLMClient(LLMConfig config)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 913 |
| `LLMConfig` | `LLMConfig` | `LLMConfig()` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 76 |
| `LLMConfig` | `LLMConfig` | `LLMConfig(LLMPlatform platform, string apiKey, string model)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 77 |
| `LLMMessage` | `LLMMessage` | `LLMMessage()` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 92 |
| `LLMMessage` | `LLMMessage` | `LLMMessage(LLMRole role, string content)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 93 |
| `LaneCells` | `ZoneSpatialHash` | `Dictionary<(int cx, int cz), List<int>> LaneCells` | `YamaEngine/AI/ZoneGraphSystem.cs` | 531 |
| `LaneCost` | `ZonePathfinder` | `float LaneCost(ZoneLane lane)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1122 |
| `LaneCount` | `ZoneGraphData` | `int LaneCount` | `YamaEngine/AI/ZoneGraphSystem.cs` | 708 |
| `LaneId` | `ZoneLane` | `int LaneId` | `YamaEngine/AI/ZoneGraphSystem.cs` | 173 |
| `LaneIds` | `ZonePath` | `List<int> LaneIds` | `YamaEngine/AI/ZoneGraphSystem.cs` | 938 |
| `LaneOccupancy` | `ZoneTrafficSystem` | `Dictionary<int, List<int>> LaneOccupancy` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1536 |
| `LaneT` | `ZoneGraphComponent` | `float LaneT` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1176 |
| `LaneType` | `ZoneLane` | `ZoneLaneType LaneType` | `YamaEngine/AI/ZoneGraphSystem.cs` | 185 |
| `Lanes` | `ZoneGraphBuilder` | `List<ZoneLane> Lanes` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1759 |
| `Lanes` | `ZoneGraphData` | `Dictionary<int, ZoneLane> Lanes` | `YamaEngine/AI/ZoneGraphSystem.cs` | 689 |
| `LastAccessFrame` | `NavMeshTile` | `long LastAccessFrame` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 256 |
| `LastExecutedTime` | `UtilityAction` | `float LastExecutedTime = -1e9f` | `YamaEngine/AI/UtilityAISystem.cs` | 188 |
| `LastInteractionTime` | `NPCMemoryEntry` | `float LastInteractionTime` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1164 |
| `LastKnownPosition` | `AIMemory` | `Vector3 LastKnownPosition` | `YamaEngine/AI/AIControllerSystem.cs` | 652 |
| `LastKnownPosition` | `MemoryEntry` | `Vector3 LastKnownPosition` | `YamaEngine/AI/PerceptionSystem.cs` | 849 |
| `LastKnownPosition` | `PerceptionMemorySystem` | `Vector3? LastKnownPosition(int targetId)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 567 |
| `LastKnownPosition` | `PerceptionTarget` | `Vector3 LastKnownPosition` | `YamaEngine/AI/PerceptionSystem.cs` | 118 |
| `LastKnownPosition` | `ShortTermMemory` | `Vector3? LastKnownPosition(int targetId)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 478 |
| `LastNodesSearched` | `GOAPPlanner` | `int LastNodesSearched` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 519 |
| `LastPlanNodesExpanded` | `GOAPPlannerV2` | `int LastPlanNodesExpanded` | `YamaEngine/AI/GOAPPlanner.cs` | 299 |
| `LastPlanNodesGenerated` | `GOAPPlannerV2` | `int LastPlanNodesGenerated` | `YamaEngine/AI/GOAPPlanner.cs` | 300 |
| `LastPlanTimeMs` | `GOAPPlannerV2` | `float LastPlanTimeMs` | `YamaEngine/AI/GOAPPlanner.cs` | 301 |
| `LastPlanningTimeMs` | `GOAPPlanner` | `float LastPlanningTimeMs` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 520 |
| `LastReport` | `TacticalCommander` | `TacticalReport? LastReport` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 603 |
| `LastSeenTime` | `AIMemory` | `float LastSeenTime` | `YamaEngine/AI/AIControllerSystem.cs` | 653 |
| `LastSeenTime` | `LongTermMemoryEntry` | `float LastSeenTime` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 494 |
| `LastSeenTime` | `MemoryEntry` | `float LastSeenTime` | `YamaEngine/AI/PerceptionSystem.cs` | 850 |
| `LastSensedTime` | `PerceptionTarget` | `float LastSensedTime` | `YamaEngine/AI/PerceptionSystem.cs` | 120 |
| `LastState` | `BTNode` | `BTNodeState LastState` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 560 |
| `LastUpdateTime` | `BehaviorTreeInstance` | `float LastUpdateTime` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1665 |
| `LastUpdateTimeMs` | `CrowdSimulationSystem` | `float LastUpdateTimeMs` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 392 |
| `LastUpdateTimeMs` | `CrowdStats` | `float LastUpdateTimeMs` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 724 |
| `LastUpdated` | `ThreatAssessment` | `float LastUpdated` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 114 |
| `LastUsedTime` | `CoverPoint` | `float LastUsedTime` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 84 |
| `Leader` | `OffsetPursuitBehavior` | `SteeringAgent Leader` | `YamaEngine/AI/SteeringSystem.cs` | 287 |
| `LeaderAgent` | `LeaderAgent` | `LeaderAgent()` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1174 |
| `LeaderAgent` | `LeaderAgent` | `LeaderAgent(RVOAgent agent, FormationType formationType, int memberCount)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1176 |
| `LeaderAgentId` | `Formation` | `int LeaderAgentId` | `YamaEngine/AI/CrowdSimulationReal.cs` | 903 |
| `LeaderAgentId` | `MassGroup` | `int LeaderAgentId` | `YamaEngine/AI/MassCrowdSystem.cs` | 1045 |
| `LeaderFollowDistance` | `NavCrowd` | `float LeaderFollowDistance` | `YamaEngine/AI/NavigationMeshSystem.cs` | 531 |
| `LeaderForward` | `SwarmCommander` | `Vector3 LeaderForward = Vector3.UnitZ` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 631 |
| `LeaderPosition` | `Formation` | `Vector3 LeaderPosition` | `YamaEngine/AI/CrowdSimulationReal.cs` | 905 |
| `LeaderPosition` | `SwarmCommander` | `Vector3 LeaderPosition` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 630 |
| `LeaderRotation` | `Formation` | `float LeaderRotation` | `YamaEngine/AI/CrowdSimulationReal.cs` | 907 |
| `LeaderVelocity` | `Formation` | `Vector3 LeaderVelocity` | `YamaEngine/AI/CrowdSimulationReal.cs` | 909 |
| `LeaveDistance` | `CoverInteraction` | `float LeaveDistance = 3f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1156 |
| `LeaveDistance` | `PatrolSentryInteraction` | `float LeaveDistance = 2.5f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1273 |
| `Left` | `FunnelPortal` | `Vector3 Left` | `YamaEngine/AI/PathSmoother.cs` | 33 |
| `Left` | `TileBvhNode` | `int Left = -1` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 364 |
| `Length` | `FlankingRoute` | `float Length` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 573 |
| `Length` | `NavPath` | `float Length` | `YamaEngine/AI/NavigationMeshSystem.cs` | 243 |
| `Length` | `PathResult` | `int Length` | `YamaEngine/AI/PathfindingSystem.cs` | 66 |
| `Length` | `RVOObstacle` | `float Length` | `YamaEngine/AI/CrowdSimulationReal.cs` | 144 |
| `Length` | `ZoneLane` | `float Length` | `YamaEngine/AI/ZoneGraphSystem.cs` | 197 |
| `Lerp` | `RcMath` | `static float Lerp(float a, float b, float t)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 48 |
| `Level` | `ThreatAssessment` | `ThreatLevel Level` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 105 |
| `Lifecycle` | `MassCrowdSystem` | `MassCrowdLifecycle Lifecycle` | `YamaEngine/AI/MassCrowdSystem.cs` | 1511 |
| `LightInfluence` | `AISense_Sight` | `float LightInfluence` | `YamaEngine/AI/AIPerceptionSystem.cs` | 263 |
| `LineOfSight` | `GridGraph` | `bool LineOfSight(int from, int to)` | `YamaEngine/AI/PathfindingSystem.cs` | 963 |
| `LineOfSight` | `NavMeshGraphAdapter` | `bool LineOfSight(int from, int to)` | `YamaEngine/AI/PathfindingSystem.cs` | 1049 |
| `LineOfSightCondition` | `LineOfSightCondition` | `LineOfSightCondition()` | `YamaEngine/AI/StateTreeSystem.cs` | 1040 |
| `LineOfSightField` | `LineOfSightField` | `LineOfSightField(Vector3 origin, float maxRadius, ISpatialQuery spatial)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 414 |
| `LineOfSightTest` | `VisualSense` | `Func<Vector3, Vector3, bool>? LineOfSightTest` | `YamaEngine/AI/PerceptionSystem.cs` | 239 |
| `Linear` | `ResponseCurve` | `static ResponseCurve Linear(float slope = 1f, float center = 0f)` | `YamaEngine/AI/UtilityAISystem.cs` | 57 |
| `LinkCount` | `DynamicNavMesh` | `int LinkCount` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1431 |
| `LinkCount` | `NavMeshTileHeader` | `int LinkCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 132 |
| `Links` | `NavMesh` | `List<NavDrawLink> Links` | `YamaEngine/AI/NavMeshQueryReal.cs` | 419 |
| `Load` | `BehaviorTree` | `void Load(Dictionary<string, object> data)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1625 |
| `LoadedCount` | `NavMeshTileCache` | `int LoadedCount` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 524 |
| `LocalOllama` | `LLMConfigFactory` | `static LLMConfig LocalOllama(string model = "llama3",` | `YamaEngine/AI/LLMConfigFactory.cs` | 34 |
| `LocalPosition` | `FormationSlot` | `Vector3 LocalPosition` | `YamaEngine/AI/CrowdSimulationReal.cs` | 860 |
| `LocalPosition` | `SmartObjectSlot` | `Vector3 LocalPosition` | `YamaEngine/AI/SmartObjectsSystem.cs` | 155 |
| `LocalRotation` | `FormationSlot` | `float LocalRotation` | `YamaEngine/AI/CrowdSimulationReal.cs` | 862 |
| `LocalRotation` | `SmartObjectSlot` | `Quaternion LocalRotation = Quaternion.Identity` | `YamaEngine/AI/SmartObjectsSystem.cs` | 157 |
| `LocalUserEntryOffset` | `SmartObjectSlot` | `Vector3 LocalUserEntryOffset` | `YamaEngine/AI/SmartObjectsSystem.cs` | 159 |
| `LocalUserEntryRotation` | `SmartObjectSlot` | `Quaternion LocalUserEntryRotation = Quaternion.Identity` | `YamaEngine/AI/SmartObjectsSystem.cs` | 161 |
| `LockToLeaderRotation` | `FormationTemplate` | `bool LockToLeaderRotation = true` | `YamaEngine/AI/FormationSystem.cs` | 42 |
| `Lod` | `MassAgent` | `MassAgentLod Lod` | `YamaEngine/AI/MassCrowdSystem.cs` | 141 |
| `LodFarUpdateInterval` | `MassCrowdConfig` | `float LodFarUpdateInterval = 16f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1457 |
| `LodMidDistance` | `MassCrowdConfig` | `float LodMidDistance = 120f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1451 |
| `LodMidUpdateInterval` | `MassCrowdConfig` | `float LodMidUpdateInterval = 4f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1455 |
| `LodNearDistance` | `MassCrowdConfig` | `float LodNearDistance = 40f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1449 |
| `LodNearUpdateInterval` | `MassCrowdConfig` | `float LodNearUpdateInterval = 1f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1453 |
| `Lods` | `MassAgentChunk` | `readonly MassAgentLod[] Lods = new MassAgentLod[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 194 |
| `Log` | `BehaviorTreeBuilder` | `BehaviorTreeBuilder Log(string msg)` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 24 |
| `Log` | `RcContext` | `void Log(RcLogLevel level, string message)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 101 |
| `LogBuilder` | `RcContext` | `StringBuilder LogBuilder` | `YamaEngine/AI/NavMeshBakingReal.cs` | 96 |
| `LogError` | `BTContext` | `Action<string>? LogError` | `YamaEngine/AI/BehaviorTreeV2.cs` | 902 |
| `LogKey` | `BTTask_Log` | `string LogKey` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1540 |
| `LogMessage` | `BTTask_Log` | `string LogMessage` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1539 |
| `LogWarning` | `BTContext` | `Action<string>? LogWarning` | `YamaEngine/AI/BehaviorTreeV2.cs` | 901 |
| `Logarithmic` | `ResponseCurve` | `static ResponseCurve Logarithmic()` | `YamaEngine/AI/UtilityAISystem.cs` | 66 |
| `Logistic` | `ResponseCurve` | `static ResponseCurve Logistic(float slope = 4f, float center = 0.5f)` | `YamaEngine/AI/UtilityAISystem.cs` | 60 |
| `LookAheadDistance` | `ZoneLaneFollowing` | `float LookAheadDistance = 3f` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1416 |
| `LookAheadTime` | `KaptchaAgent` | `float LookAheadTime` | `YamaEngine/AI/CrowdSimulationReal.cs` | 751 |
| `LookAtTask` | `LookAtTask` | `LookAtTask()` | `YamaEngine/AI/StateTreeSystem.cs` | 636 |
| `LookDuration` | `PatrolSentryInteraction` | `float LookDuration = 4f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1270 |
| `LookSweepAngle` | `PatrolSentryInteraction` | `float LookSweepAngle = MathF.PI * 0.6f; // 约 108°` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1271 |
| `Loop` | `PathFollowBehavior` | `bool Loop = false` | `YamaEngine/AI/SteeringSystem.cs` | 562 |
| `LoopCondition` | `BTWhileLoop` | `Func<BTNodeContext, bool>? LoopCondition` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 821 |
| `LoopCount` | `LoopDecorator` | `int LoopCount` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 993 |
| `LoopCountKey` | `BTForLoop` | `string LoopCountKey` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 763 |
| `LoopDecorator` | `LoopDecorator` | `LoopDecorator()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 997 |
| `LosCacheDuration` | `SpatialReasoningSystem` | `float LosCacheDuration = 0.5f` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 670 |
| `Loudness` | `PerceptionEvent` | `float Loudness` | `YamaEngine/AI/PerceptionSystem.cs` | 97 |
| `Loudness` | `PerceptionStimulus` | `float Loudness = 0f` | `YamaEngine/AI/PerceptionSystem.cs` | 78 |
| `LowAmmo` | `ConsiderationPresets` | `static Consideration LowAmmo(Func<UtilityAIContext, float> ammoFn)` | `YamaEngine/AI/UtilityAISystem.cs` | 538 |
| `LowHealth` | `ConsiderationPresets` | `static Consideration LowHealth(Func<UtilityAIContext, float> healthFn)` | `YamaEngine/AI/UtilityAISystem.cs` | 518 |
| `LowHealthThreshold` | `AIAction_Flee` | `float LowHealthThreshold` | `YamaEngine/AI/AIControllerSystem.cs` | 335 |
| `Magic` | `NavMeshHeader` | `const uint Magic = 0x444E5601; // 'D' 'N' 'V' 0x01` | `YamaEngine/AI/NavMeshQueryReal.cs` | 31 |
| `Magic` | `NavMeshTileHeader` | `int Magic` | `YamaEngine/AI/NavMeshQueryReal.cs` | 127 |
| `MaintainFormation` | `AgentGroup` | `bool MaintainFormation = false` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 83 |
| `MakeEngagementDecision` | `TacticalAnalyzer` | `EngagementDecision MakeEngagementDecision(SquadMember self, TacticalReport report, List<SquadMember> allies)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 406 |
| `Manager` | `MassBehaviorContext` | `MassEntityManager Manager = null!` | `YamaEngine/AI/MassCrowdSystem.cs` | 472 |
| `MarkAreaDirty` | `DynamicNavModifier` | `void MarkAreaDirty(Vector3 center, float radius)` | `YamaEngine/AI/NavigationSystem.cs` | 1198 |
| `MarkExplored` | `ExplorationMap` | `void MarkExplored(Vector3 pos, float radius = 4f)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 521 |
| `Mass` | `SteeringAgent` | `float Mass = 1f` | `YamaEngine/AI/SteeringSystem.cs` | 48 |
| `MassAgent` | `MassAgent` | `MassAgent(MassAgentChunk chunk, int slot)` | `YamaEngine/AI/MassCrowdSystem.cs` | 106 |
| `MassAgentId` | `MassCrowdComponent` | `int MassAgentId` | `YamaEngine/AI/MassCrowdSystem.cs` | 1421 |
| `MassCrowdLifecycle` | `MassCrowdLifecycle` | `MassCrowdLifecycle(MassEntityManager manager, MassCrowdSpawner spawner)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1330 |
| `MassCrowdSpawner` | `MassCrowdSpawner` | `MassCrowdSpawner(MassEntityManager manager, SpatialHashGrid spatial)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1218 |
| `MassCrowdSystem` | `MassCrowdSystem` | `MassCrowdSystem()` | `YamaEngine/AI/MassCrowdSystem.cs` | 1531 |
| `MassFormationManager` | `MassFormationManager` | `MassFormationManager(MassEntityManager manager)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1070 |
| `MassGroup` | `MassGroup` | `MassGroup(int groupId)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1056 |
| `Max` | `AABBObstacle` | `Vector3 Max` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 98 |
| `Max` | `RcMath` | `static float Max(float a, float b)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 45 |
| `MaxAcceleration` | `CrowdAgent` | `float MaxAcceleration = 10f` | `YamaEngine/AI/NavigationSystem.cs` | 723 |
| `MaxAcceleration` | `SteeringAgent` | `float MaxAcceleration = 8f` | `YamaEngine/AI/SteeringSystem.cs` | 44 |
| `MaxAge` | `AISenseConfig` | `float MaxAge` | `YamaEngine/AI/AIPerceptionSystem.cs` | 170 |
| `MaxAge` | `AISense_Damage` | `float MaxAge` | `YamaEngine/AI/AIPerceptionSystem.cs` | 488 |
| `MaxAge` | `AISense_Hearing` | `float MaxAge` | `YamaEngine/AI/AIPerceptionSystem.cs` | 392 |
| `MaxAge` | `AISense_Prediction` | `float MaxAge` | `YamaEngine/AI/AIPerceptionSystem.cs` | 619 |
| `MaxAge` | `AISense_Sight` | `float MaxAge` | `YamaEngine/AI/AIPerceptionSystem.cs` | 253 |
| `MaxAge` | `AISense_Touch` | `float MaxAge` | `YamaEngine/AI/AIPerceptionSystem.cs` | 561 |
| `MaxAge` | `EnhancedHearingSense` | `float MaxAge = 5f` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 305 |
| `MaxAge` | `EnhancedTouchSense` | `float MaxAge = 0.5f` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 405 |
| `MaxAgentHeight` | `NavMeshData` | `float MaxAgentHeight = 2f` | `YamaEngine/AI/NavigationSystem.cs` | 205 |
| `MaxAgentRadius` | `NavMeshData` | `float MaxAgentRadius = 0.5f` | `YamaEngine/AI/NavigationSystem.cs` | 203 |
| `MaxAgents` | `MassCrowdConfig` | `int MaxAgents = 20000` | `YamaEngine/AI/MassCrowdSystem.cs` | 1433 |
| `MaxAngle` | `EQSTest_Angle` | `float MaxAngle` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 529 |
| `MaxAttempts` | `BTUntilSuccess` | `int MaxAttempts = -1` | `YamaEngine/AI/BehaviorTreeV2.cs` | 653 |
| `MaxCacheSize` | `GOAPAgent` | `int MaxCacheSize` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 716 |
| `MaxClimbAngle` | `NavMeshBuildConfig` | `float MaxClimbAngle = 40f` | `YamaEngine/AI/NavMeshGenerator.cs` | 389 |
| `MaxConnections` | `CompactSpan` | `const int MaxConnections = 4` | `YamaEngine/AI/NavMeshBakingReal.cs` | 347 |
| `MaxContextTokens` | `LLMConversation` | `int MaxContextTokens = 8000` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 135 |
| `MaxDepth` | `GOAPPlannerV2` | `int MaxDepth = 12` | `YamaEngine/AI/GOAPPlanner.cs` | 293 |
| `MaxDistance` | `EQSTest_Distance` | `float MaxDistance` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 457 |
| `MaxDistance` | `LineOfSightCondition` | `float MaxDistance = 50f` | `YamaEngine/AI/StateTreeSystem.cs` | 1035 |
| `MaxDistance` | `SmartObjectSlotQuery` | `float MaxDistance = float.MaxValue` | `YamaEngine/AI/SmartObjectsSystem.cs` | 279 |
| `MaxDot` | `EQSTest_Dot` | `float MaxDot` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 506 |
| `MaxDuration` | `AIState` | `float MaxDuration` | `YamaEngine/AI/AIControllerSystem.cs` | 62 |
| `MaxDuration` | `State` | `float MaxDuration` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 115 |
| `MaxEdgeLen` | `VoxelizationConfig` | `float MaxEdgeLen = 12.0f;        // 轮廓最大边长` | `YamaEngine/AI/NavMeshBakingReal.cs` | 216 |
| `MaxEntries` | `ShortTermMemory` | `int MaxEntries = 30` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 453 |
| `MaxForce` | `Boid` | `float MaxForce = 3f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 34 |
| `MaxForce` | `RVOAgent` | `float MaxForce` | `YamaEngine/AI/CrowdSimulationReal.cs` | 65 |
| `MaxForce` | `SteeringAgent` | `float MaxForce = 10f` | `YamaEngine/AI/SteeringSystem.cs` | 43 |
| `MaxHeightDifference` | `EQSTest_Height` | `float MaxHeightDifference` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 620 |
| `MaxIterations` | `CrowdSimulationSystem` | `int MaxIterations = 1` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 384 |
| `MaxIterations` | `FunnelPortal` | `int MaxIterations` | `YamaEngine/AI/PathSmoother.cs` | 47 |
| `MaxNeighborCount` | `RVOSimulator` | `int MaxNeighborCount` | `YamaEngine/AI/CrowdSimulationReal.cs` | 190 |
| `MaxNeighbors` | `MassCrowdConfig` | `int MaxNeighbors = 16` | `YamaEngine/AI/MassCrowdSystem.cs` | 1443 |
| `MaxNeighbors` | `RVOSimulator` | `const float MaxNeighbors = 20` | `YamaEngine/AI/CrowdSimulationReal.cs` | 182 |
| `MaxNodes` | `GOAPPlannerV2` | `int MaxNodes = 2000` | `YamaEngine/AI/GOAPPlanner.cs` | 295 |
| `MaxNodesExpanded` | `AStarPathfinder` | `int MaxNodesExpanded` | `YamaEngine/AI/PathfindingSystem.cs` | 231 |
| `MaxNodesExpanded` | `JPSPlusPathfinder` | `int MaxNodesExpanded` | `YamaEngine/AI/PathfindingSystem.cs` | 718 |
| `MaxNodesExpanded` | `ThetaStarPathfinder` | `int MaxNodesExpanded` | `YamaEngine/AI/PathfindingSystem.cs` | 393 |
| `MaxNodesToSearch` | `GOAPPlanner` | `int MaxNodesToSearch` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 513 |
| `MaxPathCost` | `EQSTest_PathCost` | `float MaxPathCost` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 555 |
| `MaxPenetrations` | `EQSTest_Trace` | `int MaxPenetrations` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 478 |
| `MaxPolys` | `NavMeshHeader` | `int MaxPolys` | `YamaEngine/AI/NavMeshQueryReal.cs` | 37 |
| `MaxPolys` | `NavMeshTileHeader` | `int MaxPolys` | `YamaEngine/AI/NavMeshQueryReal.cs` | 131 |
| `MaxPolys` | `PolyMesh` | `int MaxPolys` | `YamaEngine/AI/NavMeshBakingReal.cs` | 446 |
| `MaxPoolSize` | `BTInstancePool` | `int MaxPoolSize` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1893 |
| `MaxPoolSize` | `BehaviorTreeManager` | `int MaxPoolSize` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1753 |
| `MaxRadius` | `LineOfSightField` | `float MaxRadius` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 409 |
| `MaxRegions` | `CompactHeightfield` | `int MaxRegions` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 138 |
| `MaxRegions` | `RcCompactHeightfield` | `int MaxRegions` | `YamaEngine/AI/NavMeshBakingReal.cs` | 319 |
| `MaxReplanAttempts` | `GOAPExecutor` | `int MaxReplanAttempts = 3` | `YamaEngine/AI/GOAPPlanner.cs` | 479 |
| `MaxResults` | `EQSQuery` | `int MaxResults` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 740 |
| `MaxResults` | `SmartObjectSlotQuery` | `int MaxResults = 1` | `YamaEngine/AI/SmartObjectsSystem.cs` | 287 |
| `MaxRetries` | `LLMConfig` | `int MaxRetries = 3` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 70 |
| `MaxSamples` | `EQSGenerator_AlongPath` | `int MaxSamples` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 315 |
| `MaxScoreClamp` | `EQSTest` | `float MaxScoreClamp` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 410 |
| `MaxSimplificationError` | `VoxelizationConfig` | `float MaxSimplificationError = 1.3f; // 最大简化误差` | `YamaEngine/AI/NavMeshBakingReal.cs` | 217 |
| `MaxSlope` | `NavAgentProperties` | `float MaxSlope` | `YamaEngine/AI/NavigationMeshSystem.cs` | 339 |
| `MaxSpansPerColumn` | `BakerCompactHeightfield` | `int MaxSpansPerColumn` | `YamaEngine/AI/NavMeshBaker.cs` | 242 |
| `MaxSpeed` | `Boid` | `float MaxSpeed = 5f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 33 |
| `MaxSpeed` | `CrowdAgent` | `float MaxSpeed = 3.5f` | `YamaEngine/AI/NavigationSystem.cs` | 721 |
| `MaxSpeed` | `MassAgent` | `float MaxSpeed` | `YamaEngine/AI/MassCrowdSystem.cs` | 132 |
| `MaxSpeed` | `NavAgentComponent` | `float MaxSpeed` | `YamaEngine/AI/NavigationSystem.cs` | 1276 |
| `MaxSpeed` | `NavAgentProperties` | `float MaxSpeed` | `YamaEngine/AI/NavigationMeshSystem.cs` | 340 |
| `MaxSpeed` | `PathFollowing` | `float MaxSpeed` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1982 |
| `MaxSpeed` | `RVOAgent` | `float MaxSpeed` | `YamaEngine/AI/CrowdSimulationReal.cs` | 64 |
| `MaxSpeed` | `RVOSimulator` | `float MaxSpeed` | `YamaEngine/AI/CrowdSimulationReal.cs` | 193 |
| `MaxSpeed` | `SteeringAgent` | `float MaxSpeed = 5f` | `YamaEngine/AI/SteeringSystem.cs` | 42 |
| `MaxSpeed` | `SwarmAgent` | `float MaxSpeed = 5f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 599 |
| `MaxSpeeds` | `MassAgentChunk` | `readonly float[] MaxSpeeds = new float[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 183 |
| `MaxTargetsPerUpdate` | `PerceptionComponent` | `int MaxTargetsPerUpdate = 20` | `YamaEngine/AI/PerceptionSystem.cs` | 516 |
| `MaxTiles` | `NavMeshQueryData` | `int MaxTiles` | `YamaEngine/AI/NavMeshQueryReal.cs` | 155 |
| `MaxTime` | `TimeLimit` | `float MaxTime` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1017 |
| `MaxTokens` | `LLMConfig` | `int MaxTokens = 1024` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 67 |
| `MaxTraceDistance` | `EQSTest_Trace` | `float MaxTraceDistance` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 477 |
| `MaxTracked` | `AttentionSystem` | `int MaxTracked = 5` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 590 |
| `MaxTrailAge` | `EnhancedSmellSense` | `float MaxTrailAge = 8f` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 345 |
| `MaxTurnRate` | `MassCrowdConfig` | `float MaxTurnRate = 8f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1463 |
| `MaxTurnRate` | `SteeringAgent` | `float MaxTurnRate = 8f` | `YamaEngine/AI/SteeringSystem.cs` | 46 |
| `MaxUsers` | `SmartObjectSlot` | `int MaxUsers = 1` | `YamaEngine/AI/SmartObjectsSystem.cs` | 186 |
| `MaxVerts` | `PolyMesh` | `int MaxVerts` | `YamaEngine/AI/NavMeshBakingReal.cs` | 447 |
| `MaxVertsPerPoly` | `AdvancedNavMeshConfig` | `int MaxVertsPerPoly = 6` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 76 |
| `MaxVertsPerPoly` | `NavMeshBuildSettings` | `int MaxVertsPerPoly = 6` | `YamaEngine/AI/NavMeshGenerator.cs` | 48 |
| `MaxVertsPerPoly` | `VoxelizationConfig` | `int MaxVertsPerPoly = 6;          // 每个多边形最大顶点数` | `YamaEngine/AI/NavMeshBakingReal.cs` | 220 |
| `MaxY` | `VoxelSpan` | `int MaxY` | `YamaEngine/AI/NavMeshBaker.cs` | 109 |
| `MeetsAllConditions` | `GOAPState` | `bool MeetsAllConditions(Dictionary<string, object> conditions)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 107 |
| `MeetsCondition` | `GOAPState` | `bool MeetsCondition(string key, object value)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 100 |
| `Members` | `SquadStatus` | `List<SquadMember> Members` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 219 |
| `Memory` | `AIController` | `AIMemory Memory` | `YamaEngine/AI/AIControllerSystem.cs` | 946 |
| `MemoryDuration` | `PerceptionComponent` | `float MemoryDuration = 5f` | `YamaEngine/AI/PerceptionSystem.cs` | 513 |
| `MemoryStrength` | `LongTermMemoryEntry` | `float MemoryStrength = 1f;   // 遗忘曲线的 S 参数` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 495 |
| `MergeRegionArea` | `AdvancedNavMeshConfig` | `int MergeRegionArea = 20` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 72 |
| `MergeRegionArea` | `NavMeshBuildConfig` | `int MergeRegionArea = 20` | `YamaEngine/AI/NavMeshGenerator.cs` | 393 |
| `MergeRegionArea` | `VoxelizationConfig` | `float MergeRegionArea = 20.0f;   // 合并区域面积阈值` | `YamaEngine/AI/NavMeshBakingReal.cs` | 219 |
| `Meshes` | `PolyMeshDetail` | `List<int> Meshes = new List<int>();       // 每个多边形对应的细节信息: [vStart, tStart, nTris, nVerts]` | `YamaEngine/AI/NavMeshBakingReal.cs` | 459 |
| `MessageLifespan` | `AIMessage` | `float MessageLifespan` | `YamaEngine/AI/AIControllerSystem.cs` | 822 |
| `MessageName` | `SendMessageTask` | `string MessageName = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 691 |
| `MessageParam` | `SendMessageTask` | `float MessageParam` | `YamaEngine/AI/StateTreeSystem.cs` | 697 |
| `Method` | `SmoothMethod` | `SmoothMethod Method` | `YamaEngine/AI/PathSmoother.cs` | 355 |
| `Method` | `UtilityAction` | `ScoringMethod Method = ScoringMethod.Multiply` | `YamaEngine/AI/UtilityAISystem.cs` | 178 |
| `Min` | `AABBObstacle` | `Vector3 Min` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 97 |
| `Min` | `RcMath` | `static float Min(float a, float b)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 44 |
| `MinAngle` | `EQSTest_Angle` | `float MinAngle` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 528 |
| `MinConfidence` | `AISense_Prediction` | `float MinConfidence` | `YamaEngine/AI/AIPerceptionSystem.cs` | 620 |
| `MinDamageIntensity` | `AISense_Damage` | `float MinDamageIntensity` | `YamaEngine/AI/AIPerceptionSystem.cs` | 487 |
| `MinDistance` | `EQSTest_Distance` | `float MinDistance` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 456 |
| `MinDistanceBetweenPoints` | `EQSGenerator_PointsInRadius` | `float MinDistanceBetweenPoints` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 246 |
| `MinDot` | `EQSTest_Dot` | `float MinDot` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 505 |
| `MinDuration` | `AIState` | `float MinDuration` | `YamaEngine/AI/AIControllerSystem.cs` | 61 |
| `MinDuration` | `State` | `float MinDuration` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 113 |
| `MinHeap` | `MinHeap` | `MinHeap(int capacity, int nodeCount)` | `YamaEngine/AI/PathfindingSystem.cs` | 113 |
| `MinIntensity` | `AISenseConfig` | `float MinIntensity` | `YamaEngine/AI/AIPerceptionSystem.cs` | 171 |
| `MinIntensity` | `AISense_Sight` | `float MinIntensity` | `YamaEngine/AI/AIPerceptionSystem.cs` | 255 |
| `MinNoiseIntensity` | `AISense_Hearing` | `float MinNoiseIntensity` | `YamaEngine/AI/AIPerceptionSystem.cs` | 391 |
| `MinRegionArea` | `AdvancedNavMeshConfig` | `int MinRegionArea = 8` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 70 |
| `MinRegionArea` | `NavMeshBuildConfig` | `int MinRegionArea = 8` | `YamaEngine/AI/NavMeshGenerator.cs` | 391 |
| `MinRegionArea` | `VoxelizationConfig` | `float MinRegionArea = 8.0f;      // 最小区域面积` | `YamaEngine/AI/NavMeshBakingReal.cs` | 218 |
| `MinScoreClamp` | `EQSTest` | `float MinScoreClamp` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 409 |
| `MinScoreThreshold` | `UtilityAction` | `float MinScoreThreshold = 0f` | `YamaEngine/AI/UtilityAISystem.cs` | 196 |
| `MinWaypointDist` | `FunnelPortal` | `float MinWaypointDist` | `YamaEngine/AI/PathSmoother.cs` | 44 |
| `MinY` | `VoxelSpan` | `int MinY` | `YamaEngine/AI/NavMeshBaker.cs` | 111 |
| `Model` | `LLMConfig` | `string Model = "gpt-4o-mini"` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 65 |
| `ModifierCount` | `DynamicNavMesh` | `int ModifierCount` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1429 |
| `Modify` | `BinaryMinHeap` | `void Modify(AStarNode node)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 306 |
| `MoodLabel` | `NPCEmotion` | `string MoodLabel` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1175 |
| `Move` | `PathCorridor` | `bool Move(Vector3 target, float maxMove)` | `YamaEngine/AI/PathSmoother.cs` | 288 |
| `MoveAlongSurface` | `NavMeshQuery` | `Vector3 MoveAlongSurface(NavMeshPolyRef startRef, Vector3 startPos,` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1324 |
| `MoveSpeed` | `CoverInteraction` | `float MoveSpeed = 4.0f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1151 |
| `MoveSpeed` | `MoveToTask` | `float MoveSpeed = 4f` | `YamaEngine/AI/StateTreeSystem.cs` | 246 |
| `MoveSpeed` | `PatrolSentryInteraction` | `float MoveSpeed = 3.5f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1267 |
| `MoveSpeed` | `SitInteraction` | `float MoveSpeed = 3.5f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1056 |
| `MoveStart` | `DStarLitePathfinder` | `void MoveStart(int newStart)` | `YamaEngine/AI/PathfindingSystem.cs` | 659 |
| `MoveTarget` | `EngagementDecision` | `Vector3? MoveTarget` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 188 |
| `MoveTo` | `AIController` | `void MoveTo(Vector3 target)` | `YamaEngine/AI/AIControllerSystem.cs` | 1207 |
| `MoveTo` | `BTBuilder` | `BTBuilder MoveTo(Func<BTContext, Vector3> getTarget, float acceptance = 0.5f)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1130 |
| `MoveTo` | `GOAPActionPresets` | `static GOAPActionV2 MoveTo(string targetKey, float range = 1.5f)` | `YamaEngine/AI/GOAPPlanner.cs` | 758 |
| `MoveTo` | `GOAPAgent` | `Action<Vector3>? MoveTo` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 687 |
| `MoveTo` | `NavAgent` | `bool MoveTo(Vector3 target)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 395 |
| `MoveToPosition` | `SmartObjectInteractionBase` | `static bool MoveToPosition(BTContext ctx, Vector3 target, float speed, float acceptance,` | `YamaEngine/AI/SmartObjectsSystem.cs` | 935 |
| `MoveToTask` | `MoveToTask` | `MoveToTask()` | `YamaEngine/AI/StateTreeSystem.cs` | 260 |
| `MovingAgents` | `CrowdStats` | `int MovingAgents` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 720 |
| `NConts` | `ContourSet` | `int NConts` | `YamaEngine/AI/NavMeshBakingReal.cs` | 410 |
| `NPCDialogueSystem` | `NPCDialogueSystem` | `NPCDialogueSystem(LLMClient client)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1204 |
| `Name` | `AdvancedNavigationSystem` | `string Name` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1862 |
| `Name` | `BTBlackboardKeyDef` | `string Name` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 105 |
| `Name` | `BTNodeV2` | `string Name = "Node"` | `YamaEngine/AI/BehaviorTreeV2.cs` | 114 |
| `Name` | `BehaviorTreeV2` | `string Name = ""` | `YamaEngine/AI/BehaviorTreeV2.cs` | 919 |
| `Name` | `Consideration` | `string Name` | `YamaEngine/AI/UtilityAISystem.cs` | 112 |
| `Name` | `Formation` | `string? Name` | `YamaEngine/AI/CrowdSimulationReal.cs` | 895 |
| `Name` | `FormationTemplate` | `string Name` | `YamaEngine/AI/FormationSystem.cs` | 36 |
| `Name` | `GOAPActionV2` | `string Name` | `YamaEngine/AI/GOAPPlanner.cs` | 129 |
| `Name` | `GOAPGoalV2` | `string Name` | `YamaEngine/AI/GOAPPlanner.cs` | 184 |
| `Name` | `GameEvent` | `string Name` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1350 |
| `Name` | `LLMBehaviorNode` | `string Name = ""` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1038 |
| `Name` | `MassCrowdSystem` | `string Name` | `YamaEngine/AI/MassCrowdSystem.cs` | 1493 |
| `Name` | `NPCPersona` | `string Name = "NPC"` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1151 |
| `Name` | `NavArea` | `string Name = ""` | `YamaEngine/AI/NavigationSystem.cs` | 23 |
| `Name` | `NavMeshArea` | `string Name` | `YamaEngine/AI/NavigationMeshSystem.cs` | 115 |
| `Name` | `NavigationSystem` | `string Name` | `YamaEngine/AI/NavigationSystem.cs` | 1307 |
| `Name` | `SmartObjectsSystem` | `string Name` | `YamaEngine/AI/SmartObjectsSystem.cs` | 784 |
| `Name` | `StateTreeAsset` | `string Name = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 1260 |
| `Name` | `StateTreeCondition` | `string Name = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 736 |
| `Name` | `StateTreeState` | `string Name = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 1210 |
| `Name` | `StateTreeSystem` | `string Name` | `YamaEngine/AI/StateTreeSystem.cs` | 1792 |
| `Name` | `StateTreeTask` | `string Name = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 186 |
| `Name` | `UtilityAction` | `string Name` | `YamaEngine/AI/UtilityAISystem.cs` | 176 |
| `Name` | `ZoneGraphSystem` | `string Name` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1201 |
| `NavAgent` | `AIController` | `NavAgent? NavAgent` | `YamaEngine/AI/AIControllerSystem.cs` | 938 |
| `NavAgent` | `NavAgent` | `NavAgent(NavMesh navMesh)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 388 |
| `NavCrowd` | `NavCrowd` | `NavCrowd(NavMesh navMesh)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 535 |
| `NavData` | `AdvancedNavigationSystem` | `NavMeshData? NavData` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1868 |
| `NavData` | `NavigationSystem` | `NavMeshData? NavData` | `YamaEngine/AI/NavigationSystem.cs` | 1311 |
| `NavFilter` | `RVOAgent` | `NavMeshFilter NavFilter` | `YamaEngine/AI/CrowdSimulationReal.cs` | 80 |
| `NavLinkCount` | `NavigationSystem` | `int NavLinkCount` | `YamaEngine/AI/NavigationSystem.cs` | 1341 |
| `NavMesh` | `NavMesh` | `NavMesh(float cellSize, float cellHeight, float tileSize, Vector3 origin, int maxTiles = 64)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 389 |
| `NavMesh` | `NavMeshQuery` | `NavMesh NavMesh` | `YamaEngine/AI/NavMeshQueryReal.cs` | 635 |
| `NavMeshBaker` | `NavMeshBaker` | `NavMeshBaker(NavMeshBakeConfig? config = null)` | `YamaEngine/AI/NavMeshBaker.cs` | 660 |
| `NavMeshBakerReal` | `NavMeshBakerReal` | `NavMeshBakerReal()` | `YamaEngine/AI/NavMeshBakingReal.cs` | 473 |
| `NavMeshBakerReal` | `NavMeshBakerReal` | `NavMeshBakerReal(RcContext ctx)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 478 |
| `NavMeshFilter` | `NavMeshFilter` | `NavMeshFilter()` | `YamaEngine/AI/NavMeshQueryReal.cs` | 175 |
| `NavMeshGenerator` | `NavMeshBuildConfig` | `NavMeshGenerator()` | `YamaEngine/AI/NavMeshGenerator.cs` | 428 |
| `NavMeshGenerator` | `NavMeshBuildConfig` | `NavMeshGenerator(NavMeshBuildConfig config)` | `YamaEngine/AI/NavMeshGenerator.cs` | 430 |
| `NavMeshGeometry` | `NavMeshGeometry` | `NavMeshGeometry()` | `YamaEngine/AI/NavMeshBakingReal.cs` | 159 |
| `NavMeshGeometry` | `NavMeshGeometry` | `NavMeshGeometry(List<Vector3> verts, List<int> tris)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 161 |
| `NavMeshGraphAdapter` | `NavMeshGraphAdapter` | `NavMeshGraphAdapter(GeneratedNavMesh nav)` | `YamaEngine/AI/PathfindingSystem.cs` | 995 |
| `NavMeshQuery` | `NavMeshQuery` | `NavMeshQuery(NavMesh navMesh)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 615 |
| `NavMeshQuery` | `NavMeshQuery` | `NavMeshQuery(NavMeshData data)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 626 |
| `NavMeshQueryData` | `NavMeshQueryData` | `NavMeshQueryData()` | `YamaEngine/AI/NavMeshQueryReal.cs` | 157 |
| `NavMeshTileCache` | `NavMeshTileCache` | `NavMeshTileCache(int maxTiles = 64)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 532 |
| `NavPath` | `NavPath` | `NavPath()` | `YamaEngine/AI/NavigationMeshSystem.cs` | 248 |
| `NavPath` | `NavPath` | `NavPath(List<Vector3> points, NavPathType type = NavPathType.StraightWithCorners)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 250 |
| `NavPath` | `RVOAgent` | `List<Vector3> NavPath` | `YamaEngine/AI/CrowdSimulationReal.cs` | 77 |
| `NavPathIndex` | `RVOAgent` | `int NavPathIndex` | `YamaEngine/AI/CrowdSimulationReal.cs` | 78 |
| `NavPolyRef` | `RVOAgent` | `NavMeshPolyRef NavPolyRef` | `YamaEngine/AI/CrowdSimulationReal.cs` | 76 |
| `NavQuery` | `NavQuery` | `NavQuery(NavMeshData data, NavQueryFilter? filter = null)` | `YamaEngine/AI/NavigationSystem.cs` | 1011 |
| `NavQuery` | `RVOAgent` | `NavMeshQuery NavQuery` | `YamaEngine/AI/CrowdSimulationReal.cs` | 79 |
| `Navigation` | `BTContext` | `NavigationSystem? Navigation` | `YamaEngine/AI/BehaviorTreeV2.cs` | 892 |
| `Navigation` | `MassBehaviorContext` | `NavigationSystem? Navigation` | `YamaEngine/AI/MassCrowdSystem.cs` | 476 |
| `Navigation` | `MassCrowdSystem` | `NavigationSystem? Navigation` | `YamaEngine/AI/MassCrowdSystem.cs` | 1517 |
| `Navigation` | `StateTreeContext` | `NavigationSystem? Navigation` | `YamaEngine/AI/StateTreeSystem.cs` | 1323 |
| `Navigation` | `StateTreeSystem` | `NavigationSystem? Navigation` | `YamaEngine/AI/StateTreeSystem.cs` | 1795 |
| `NavigationSystem` | `NavigationSystem` | `NavigationSystem()` | `YamaEngine/AI/NavigationSystem.cs` | 1355 |
| `NeighborAgents` | `RVOAgent` | `List<RVOAgent> NeighborAgents` | `YamaEngine/AI/CrowdSimulationReal.cs` | 69 |
| `NeighborCount` | `CrowdAgent` | `int NeighborCount` | `YamaEngine/AI/NavigationSystem.cs` | 755 |
| `NeighborDist` | `CrowdAgent` | `float NeighborDist = 10f` | `YamaEngine/AI/NavigationSystem.cs` | 737 |
| `NeighborDist` | `RVOSimulator` | `const float NeighborDist = 15.0f` | `YamaEngine/AI/CrowdSimulationReal.cs` | 183 |
| `NeighborInfo` | `NeighborInfo` | `NeighborInfo(Vector3 pos, Vector3 vel, float radius)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1025 |
| `NeighborObstacles` | `RVOAgent` | `List<RVOObstacle> NeighborObstacles` | `YamaEngine/AI/CrowdSimulationReal.cs` | 70 |
| `NeighborPoly` | `NavPoly` | `ushort NeighborPoly` | `YamaEngine/AI/NavigationSystem.cs` | 117 |
| `NeighborQueryRadius` | `MassCrowdConfig` | `float NeighborQueryRadius = 3f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1441 |
| `NeighborQueryRadius` | `SteeringSystem` | `float NeighborQueryRadius` | `YamaEngine/AI/SteeringSystem.cs` | 618 |
| `NeighborRadius` | `FlockingBehaviorBase` | `float NeighborRadius = 5f` | `YamaEngine/AI/SteeringSystem.cs` | 431 |
| `NeighborSearchDist` | `RVOSimulator` | `float NeighborSearchDist` | `YamaEngine/AI/CrowdSimulationReal.cs` | 188 |
| `Neighbors` | `NavPoly` | `int[]? Neighbors` | `YamaEngine/AI/NavigationSystem.cs` | 121 |
| `NewGuid` | `LLMConversation` | `string Id = Guid.NewGuid().ToString("N")` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 133 |
| `NewVelocity` | `CrowdAgent` | `Vector3 NewVelocity` | `YamaEngine/AI/NavigationSystem.cs` | 759 |
| `NewVelocity` | `RVOAgent` | `Vector3 NewVelocity` | `YamaEngine/AI/CrowdSimulationReal.cs` | 62 |
| `Next` | `VoxelSpan` | `VoxelSpan? Next` | `YamaEngine/AI/NavMeshBaker.cs` | 106 |
| `NextLaneId` | `ZoneGraphBuilder` | `int NextLaneId = 1` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1763 |
| `NextObstacle` | `RVOObstacle` | `RVOObstacle NextObstacle` | `YamaEngine/AI/CrowdSimulationReal.cs` | 146 |
| `NextShapeId` | `ZoneGraphBuilder` | `int NextShapeId = 1` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1765 |
| `NextSingle` | `RandomShared` | `static float NextSingle()` | `YamaEngine/AI/MassCrowdSystem.cs` | 1795 |
| `Nmeshes` | `PolyMeshDetail` | `int Nmeshes` | `YamaEngine/AI/NavMeshBakingReal.cs` | 462 |
| `NoCoverScore` | `EQSTest_Cover` | `float NoCoverScore` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 646 |
| `NoLeaf` | `NavMeshBVNode` | `const int NoLeaf = -1` | `YamaEngine/AI/NavMeshQueryReal.cs` | 108 |
| `NoOp` | `BTBuilder` | `BTBuilder NoOp()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1142 |
| `Node` | `BTVisualNode` | `BTNode? Node` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1942 |
| `NodeColor` | `BTVisualNode` | `Vector3 NodeColor` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1945 |
| `NodeCoord` | `GridGraph` | `void NodeCoord(int idx, out int x, out int z)` | `YamaEngine/AI/PathfindingSystem.cs` | 900 |
| `NodeCount` | `GridGraph` | `int NodeCount` | `YamaEngine/AI/PathfindingSystem.cs` | 889 |
| `NodeCount` | `NavMeshGraphAdapter` | `int NodeCount` | `YamaEngine/AI/PathfindingSystem.cs` | 993 |
| `NodeCount` | `NavMeshHeader` | `int NodeCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 34 |
| `NodeId` | `BTNode` | `int NodeId` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 555 |
| `NodeIndex` | `GridGraph` | `int NodeIndex(int x, int z)` | `YamaEngine/AI/PathfindingSystem.cs` | 899 |
| `NodeName` | `BTNode` | `string NodeName` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 553 |
| `Nodes` | `BTVisualGraph` | `List<BTVisualNode> Nodes` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1956 |
| `NodesExpanded` | `PathResult` | `int NodesExpanded` | `YamaEngine/AI/PathfindingSystem.cs` | 61 |
| `NodesVisited` | `PathResult` | `int NodesVisited` | `YamaEngine/AI/PathfindingSystem.cs` | 62 |
| `NoiseMagnitude` | `EQSTest_Noise` | `float NoiseMagnitude` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 601 |
| `Normal` | `OrcaLine` | `Vector2 Normal` | `YamaEngine/AI/MassCrowdSystem.cs` | 828 |
| `Normal` | `RVOObstacle` | `Vector2 Normal` | `YamaEngine/AI/CrowdSimulationReal.cs` | 143 |
| `Normal` | `SteeringWall` | `Vector3 Normal` | `YamaEngine/AI/SteeringSystem.cs` | 100 |
| `NormalizeXZ` | `SmartObjectInteractionBase` | `static Vector3 NormalizeXZ(Vector3 v)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1031 |
| `Normals` | `NavMeshGeometry` | `List<Vector3> Normals` | `YamaEngine/AI/NavMeshBakingReal.cs` | 153 |
| `NotWalkable` | `NavMeshArea` | `static NavMeshArea NotWalkable` | `YamaEngine/AI/NavigationMeshSystem.cs` | 146 |
| `NotifyChanged` | `BlackboardEntry` | `void NotifyChanged()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 69 |
| `Ntris` | `PolyMeshDetail` | `int Ntris` | `YamaEngine/AI/NavMeshBakingReal.cs` | 461 |
| `Null` | `NavArea` | `static NavArea Null` | `YamaEngine/AI/NavigationSystem.cs` | 40 |
| `Nverts` | `PolyMeshDetail` | `int Nverts` | `YamaEngine/AI/NavMeshBakingReal.cs` | 460 |
| `ORCAPlane` | `ORCAPlane` | `ORCAPlane(Vector2 point, Vector2 normal, float distance)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 38 |
| `ORCAPlanes` | `RVOAgent` | `List<ORCAPlane> ORCAPlanes` | `YamaEngine/AI/CrowdSimulationReal.cs` | 73 |
| `ObjectCount` | `SmartObjectDatabase` | `int ObjectCount` | `YamaEngine/AI/SmartObjectsSystem.cs` | 353 |
| `ObjectId` | `SlotRef` | `readonly int ObjectId` | `YamaEngine/AI/SmartObjectsSystem.cs` | 116 |
| `ObjectId` | `SmartObjectComponent` | `int ObjectId` | `YamaEngine/AI/SmartObjectsSystem.cs` | 747 |
| `ObjectId` | `SmartObjectDebugSlot` | `readonly int ObjectId` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1513 |
| `ObjectId` | `SmartObjectEntry` | `int ObjectId` | `YamaEngine/AI/SmartObjectsSystem.cs` | 235 |
| `ObjectId` | `SmartObjectQueryResult` | `readonly int ObjectId` | `YamaEngine/AI/SmartObjectsSystem.cs` | 300 |
| `Observe` | `GameMasterAI` | `void Observe(PlayerBehaviorSnapshot snap)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1370 |
| `Observers` | `BTBlackboardKeyDef` | `List<Action<object?, object?>> Observers` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 109 |
| `ObstacleAvoidanceWeight` | `SteeringBehaviorsConfig` | `float ObstacleAvoidanceWeight = 2.5f` | `YamaEngine/AI/SteeringSystem.cs` | 114 |
| `ObstacleCount` | `CrowdStats` | `int ObstacleCount` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 721 |
| `ObstacleNeighborDist` | `RVOSimulator` | `const float ObstacleNeighborDist = 10.0f` | `YamaEngine/AI/CrowdSimulationReal.cs` | 184 |
| `ObstacleSearchDist` | `RVOSimulator` | `float ObstacleSearchDist` | `YamaEngine/AI/CrowdSimulationReal.cs` | 189 |
| `Obstacles` | `NavMesh` | `List<NavMeshObstacle> Obstacles` | `YamaEngine/AI/NavMeshQueryReal.cs` | 422 |
| `Obstacles` | `RVOSimulator` | `List<RVOObstacle> Obstacles` | `YamaEngine/AI/CrowdSimulationReal.cs` | 196 |
| `OccupiedBy` | `CoverPoint` | `int OccupiedBy` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 83 |
| `OccupiedSlot` | `SmartObjectUserComponent` | `SlotRef OccupiedSlot` | `YamaEngine/AI/SmartObjectsSystem.cs` | 762 |
| `Occupy` | `CoverSystem` | `bool Occupy(int coverId, int agentId)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 214 |
| `OffMeshConCount` | `NavMeshHeader` | `int OffMeshConCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 42 |
| `OffMeshConCount` | `NavMeshTileHeader` | `int OffMeshConCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 137 |
| `Offset` | `FormationSlot` | `Vector3 Offset` | `YamaEngine/AI/CrowdSimulationReal.cs` | 850 |
| `Offset` | `OffsetPursuitBehavior` | `Vector3 Offset` | `YamaEngine/AI/SteeringSystem.cs` | 288 |
| `Offset` | `PathFollowing` | `float Offset` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1983 |
| `Offset` | `SwarmFormationSlot` | `Vector3 Offset` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 348 |
| `OffsetPath` | `PathOptimizationUtils` | `static List<Vector3> OffsetPath(List<Vector3> path, float offset, Vector3 up)` | `YamaEngine/AI/PathSmoother.cs` | 681 |
| `OffsetPursuitBehavior` | `OffsetPursuitBehavior` | `OffsetPursuitBehavior(SteeringAgent leader, Vector3 offset)` | `YamaEngine/AI/SteeringSystem.cs` | 289 |
| `OnAbort` | `BTMoveTo` | `override void OnAbort(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 827 |
| `OnAbort` | `BTNodeV2` | `virtual void OnAbort(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 135 |
| `OnActionChanged` | `AIDecisionMaker` | `Action<AIAction, AIAction>? OnActionChanged` | `YamaEngine/AI/AIControllerSystem.cs` | 548 |
| `OnActionChanged` | `UtilityAIBrain` | `event Action<UtilityAction?>? OnActionChanged` | `YamaEngine/AI/UtilityAISystem.cs` | 382 |
| `OnActionFinished` | `GOAPExecutor` | `event Action<GOAPActionV2, bool>? OnActionFinished` | `YamaEngine/AI/GOAPPlanner.cs` | 488 |
| `OnActionStarted` | `GOAPExecutor` | `event Action<GOAPActionV2>? OnActionStarted` | `YamaEngine/AI/GOAPPlanner.cs` | 487 |
| `OnArrived` | `NavAgent` | `Action OnArrived` | `YamaEngine/AI/NavigationMeshSystem.cs` | 378 |
| `OnBlackboardChanged` | `BTContext` | `Action<string>? OnBlackboardChanged` | `YamaEngine/AI/BehaviorTreeV2.cs` | 900 |
| `OnBreakpointHit` | `BehaviorTreeInstance` | `Action<BTNode, BTNodeContext>? OnBreakpointHit` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1661 |
| `OnChanged` | `BlackboardEntry` | `event Action? OnChanged` | `YamaEngine/AI/BehaviorTreeV2.cs` | 62 |
| `OnChildStateChanged` | `ParallelStateMachine` | `Action<string, string, string, T>? OnChildStateChanged` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 448 |
| `OnClaim` | `CoverInteraction` | `override void OnClaim(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1158 |
| `OnClaim` | `PatrolSentryInteraction` | `override void OnClaim(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1275 |
| `OnClaim` | `SitInteraction` | `override void OnClaim(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1068 |
| `OnClaim` | `SmartObjectInteractionBase` | `virtual void OnClaim(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 913 |
| `OnDoorInteracted` | `GOAPAgent` | `Action<bool>? OnDoorInteracted` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 699 |
| `OnEnter` | `AIState` | `Action<AIController>? OnEnter` | `YamaEngine/AI/AIControllerSystem.cs` | 66 |
| `OnEnter` | `State` | `Action<T>? OnEnter` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 103 |
| `OnError` | `LLMClient` | `event Action<string, Exception>? OnError` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 911 |
| `OnEventGenerated` | `GameMasterAI` | `event Action<GameEvent>? OnEventGenerated` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1365 |
| `OnExecute` | `BTTask_ActorAction` | `Action<BTNodeContext>? OnExecute` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1484 |
| `OnExit` | `AIState` | `Action<AIController>? OnExit` | `YamaEngine/AI/AIControllerSystem.cs` | 70 |
| `OnExit` | `State` | `Action<T>? OnExit` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 107 |
| `OnGoalChanged` | `GOAPExecutor` | `event Action<GOAPGoalV2?>? OnGoalChanged` | `YamaEngine/AI/GOAPPlanner.cs` | 485 |
| `OnHealed` | `GOAPAgent` | `Action<float>? OnHealed` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 702 |
| `OnHeard` | `EnhancedPerceptionComponent` | `event Action<Vector3>? OnHeard` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 675 |
| `OnItemPickedUp` | `GOAPAgent` | `Action<string>? OnItemPickedUp` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 693 |
| `OnItemUsed` | `GOAPAgent` | `Action<string>? OnItemUsed` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 696 |
| `OnLogMessage` | `AdvancedNavigationSystem` | `event Action<string>? OnLogMessage` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1898 |
| `OnLogMessage` | `NavigationSystem` | `event Action<string>? OnLogMessage` | `YamaEngine/AI/NavigationSystem.cs` | 1349 |
| `OnLost` | `EnhancedPerceptionComponent` | `event Action<EnhancedPerceptionTarget>? OnLost` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 674 |
| `OnMessageReceived` | `AIMessage` | `Action<AIController, AIMessage>? OnMessageReceived` | `YamaEngine/AI/AIControllerSystem.cs` | 820 |
| `OnMove` | `NavAgent` | `Action<Vector3> OnMove` | `YamaEngine/AI/NavigationMeshSystem.cs` | 382 |
| `OnMoveAborted` | `BTContext` | `Action? OnMoveAborted` | `YamaEngine/AI/BehaviorTreeV2.cs` | 897 |
| `OnMoveRequested` | `BTContext` | `Action<Vector3>? OnMoveRequested` | `YamaEngine/AI/BehaviorTreeV2.cs` | 896 |
| `OnNavMeshBuilt` | `NavigationSystem` | `event Action<NavMeshData>? OnNavMeshBuilt` | `YamaEngine/AI/NavigationSystem.cs` | 1347 |
| `OnPathInvalid` | `NavAgent` | `Action OnPathInvalid` | `YamaEngine/AI/NavigationMeshSystem.cs` | 380 |
| `OnPerceived` | `EnhancedPerceptionComponent` | `event Action<EnhancedPerceptionTarget>? OnPerceived` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 673 |
| `OnPerceptionEvent` | `EnhancedPerceptionComponent` | `event Action<EnhancedPerceptionEvent, EnhancedPerceptionTarget?, Vector3>? OnPerceptionEvent` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 672 |
| `OnPerceptionUpdated` | `AIPerceptionComponent` | `Action<AIPerceptionEvent> OnPerceptionUpdated` | `YamaEngine/AI/AIPerceptionSystem.cs` | 720 |
| `OnPlanChanged` | `GOAPExecutor` | `event Action<List<GOAPActionV2>?>? OnPlanChanged` | `YamaEngine/AI/GOAPPlanner.cs` | 486 |
| `OnPlayAnimation` | `BTContext` | `Action<string>? OnPlayAnimation` | `YamaEngine/AI/BehaviorTreeV2.cs` | 898 |
| `OnProgress` | `NavMeshBuildConfig` | `Action<float, string>? OnProgress` | `YamaEngine/AI/NavMeshGenerator.cs` | 421 |
| `OnRelease` | `CoverInteraction` | `override void OnRelease(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1247 |
| `OnRelease` | `SmartObjectInteractionBase` | `virtual void OnRelease(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 922 |
| `OnReloaded` | `GOAPAgent` | `Action? OnReloaded` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 705 |
| `OnSmelled` | `EnhancedPerceptionComponent` | `event Action<Vector3>? OnSmelled` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 676 |
| `OnStart` | `BTService_Custom` | `Action<BTNodeContext>? OnStart` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1220 |
| `OnStateChanged` | `AIController` | `Action<AIStateType, AIStateType>? OnStateChanged` | `YamaEngine/AI/AIControllerSystem.cs` | 925 |
| `OnStateChanged` | `GOAPExecutor` | `event Action<GOAPExecState>? OnStateChanged` | `YamaEngine/AI/GOAPPlanner.cs` | 489 |
| `OnStateChanged` | `HierarchicalStateMachine` | `Action<string?, string?, string?>? OnStateChanged` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 530 |
| `OnStateChanged` | `StateMachine` | `Action<string, string, T>? OnStateChanged` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 218 |
| `OnStateChanged` | `StateMachineBuilder` | `StateMachineBuilder<T> OnStateChanged(Action<string, string, T> callback)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 709 |
| `OnStop` | `BTService_Custom` | `Action<BTNodeContext>? OnStop` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1222 |
| `OnTargetAdded` | `AIPerceptionComponent` | `Action<YamaEngine.GameFramework.Actor, AIStimulus> OnTargetAdded` | `YamaEngine/AI/AIPerceptionSystem.cs` | 723 |
| `OnTargetForgotten` | `AIMemory` | `Action<YamaEngine.GameFramework.Actor>? OnTargetForgotten` | `YamaEngine/AI/AIControllerSystem.cs` | 660 |
| `OnTargetForgotten` | `PerceptionComponent` | `event Action<PerceptionTarget>? OnTargetForgotten` | `YamaEngine/AI/PerceptionSystem.cs` | 521 |
| `OnTargetLost` | `AIPerceptionComponent` | `Action<YamaEngine.GameFramework.Actor> OnTargetLost` | `YamaEngine/AI/AIPerceptionSystem.cs` | 726 |
| `OnTargetLost` | `PerceptionComponent` | `event Action<PerceptionTarget>? OnTargetLost` | `YamaEngine/AI/PerceptionSystem.cs` | 520 |
| `OnTargetPerceived` | `PerceptionComponent` | `event Action<PerceptionTarget>? OnTargetPerceived` | `YamaEngine/AI/PerceptionSystem.cs` | 519 |
| `OnThreatChanged` | `AIMemory` | `Action<YamaEngine.GameFramework.Actor, float>? OnThreatChanged` | `YamaEngine/AI/AIControllerSystem.cs` | 659 |
| `OnTick` | `AIController` | `override void OnTick(float deltaTime)` | `YamaEngine/AI/AIControllerSystem.cs` | 1056 |
| `OnTick` | `BTService_Custom` | `Action<BTNodeContext>? OnTick` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1221 |
| `OnTick` | `BTService_Default` | `Action<BTNodeContext>? OnTick` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1209 |
| `OnTransition` | `AIStateTransition` | `Action<AIController>? OnTransition` | `YamaEngine/AI/AIControllerSystem.cs` | 118 |
| `OnTransition` | `StateMachine` | `Action<Transition<T>, T>? OnTransition` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 221 |
| `OnTransition` | `Transition` | `Action<T>? OnTransition` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 57 |
| `OnUpdate` | `AIState` | `Func<AIController, float, bool>? OnUpdate` | `YamaEngine/AI/AIControllerSystem.cs` | 68 |
| `OnUpdate` | `State` | `Action<T, float>? OnUpdate` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 105 |
| `OneShot` | `AIStateTransition` | `bool OneShot` | `YamaEngine/AI/AIControllerSystem.cs` | 113 |
| `Op` | `BTBlackboardCheck` | `ComparisonOp Op` | `YamaEngine/AI/BehaviorTreeV2.cs` | 598 |
| `Op` | `BlackboardCondition` | `EStateTreeComparisonOp Op = EStateTreeComparisonOp.Equal` | `YamaEngine/AI/StateTreeSystem.cs` | 785 |
| `Op` | `DistanceCondition` | `EStateTreeComparisonOp Op = EStateTreeComparisonOp.LessEqual` | `YamaEngine/AI/StateTreeSystem.cs` | 835 |
| `Op` | `HealthCondition` | `EStateTreeComparisonOp Op = EStateTreeComparisonOp.LessEqual` | `YamaEngine/AI/StateTreeSystem.cs` | 922 |
| `OpenAiCompatible` | `LLMConfigFactory` | `static LLMConfig OpenAiCompatible(string endpoint, string apiKey, string model = "gpt-4o-mini")` | `YamaEngine/AI/LLMConfigFactory.cs` | 26 |
| `OpenDoor` | `GOAPActionPresets` | `static GOAPActionV2 OpenDoor(string doorKey)` | `YamaEngine/AI/GOAPPlanner.cs` | 803 |
| `Options` | `BTTask_RandomSelector` | `List<Func<BTNodeContext, BTNodeState>> Options` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1526 |
| `Origin` | `FlowFieldFollowBehavior` | `Vector3 Origin` | `YamaEngine/AI/SteeringSystem.cs` | 527 |
| `Origin` | `GridGraph` | `Vector3 Origin` | `YamaEngine/AI/PathfindingSystem.cs` | 884 |
| `Origin` | `InfluenceMap` | `readonly Vector2 Origin` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 445 |
| `Origin` | `LineOfSightField` | `Vector3 Origin` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 408 |
| `Origin` | `NavMeshData` | `Vector3 Origin = Vector3.Zero` | `YamaEngine/AI/NavigationSystem.cs` | 195 |
| `Origin` | `NavMeshQueryData` | `Vector3 Origin` | `YamaEngine/AI/NavMeshQueryReal.cs` | 152 |
| `Origin` | `ThreatField` | `Vector3 Origin` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 482 |
| `OtherAgentId` | `VelocityObstacle` | `int OtherAgentId` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 103 |
| `OverrideAreaId` | `NavMeshModifier` | `int OverrideAreaId = -1` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 463 |
| `OverrideCost` | `NavMeshModifier` | `float OverrideCost = -1f` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 467 |
| `OverrideFlags` | `NavMeshModifier` | `ushort OverrideFlags` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 465 |
| `OwnStatus` | `TacticalReport` | `SquadStatus OwnStatus` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 505 |
| `Owner` | `EnhancedPerceptionComponent` | `Actor? Owner` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 659 |
| `Owner` | `NavMeshObstacle` | `YamaEngine.GameFramework.Actor Owner` | `YamaEngine/AI/NavigationMeshSystem.cs` | 180 |
| `OwnerPawn` | `AIPerceptionComponent` | `YamaEngine.GameFramework.Pawn OwnerPawn` | `YamaEngine/AI/AIPerceptionSystem.cs` | 700 |
| `OwnerPawn` | `BlackboardComponent` | `YamaEngine.GameFramework.Pawn? OwnerPawn` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 472 |
| `OwnerPosition` | `GOAPAgent` | `Vector3 OwnerPosition` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 684 |
| `OwningEntityId` | `SmartObjectEntry` | `int OwningEntityId = -1` | `YamaEngine/AI/SmartObjectsSystem.cs` | 237 |
| `Parallel` | `BTBuilder` | `BTBuilder Parallel(BTParallelPolicy successPolicy = BTParallelPolicy.All, BTParallelPolicy failPolicy = BTParallelPolicy.Any)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1038 |
| `Parallel` | `BehaviorTreeBuilder` | `BehaviorTreeBuilder Parallel(string name = "Parallel", int requiredToSucceed = -1)` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 9 |
| `ParallelNode` | `ParallelNode` | `ParallelNode(string n, int required = -1)` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 149 |
| `Params` | `CrowdAgent` | `CrowdAgentParams Params` | `YamaEngine/AI/NavigationSystem.cs` | 743 |
| `Parent` | `BTNode` | `BTNode? Parent` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 557 |
| `Parent` | `BTNodeV2` | `BTNodeV2? Parent` | `YamaEngine/AI/BehaviorTreeV2.cs` | 116 |
| `Parent` | `BehaviorNode` | `string Name; public BehaviorNode? Parent` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 85 |
| `Parent` | `GOAPNode` | `GOAPNode? Parent` | `YamaEngine/AI/GOAPPlanner.cs` | 268 |
| `Parent` | `GOAPPlanner` | `PlannerNode? Parent` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 637 |
| `ParentRef` | `AStarNode` | `NavMeshPolyRef ParentRef` | `YamaEngine/AI/NavMeshQueryReal.cs` | 240 |
| `Parse` | `LLMProviderBase` | `static JsonDocument Parse(string s)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 312 |
| `Parse` | `QuestGenerator` | `static QuestSpec? Parse(string json)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1285 |
| `ParseSpec` | `LLMToBehaviorTree` | `static LLMBehaviorNode? ParseSpec(string json)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1050 |
| `PartialThreshold` | `AStarPathfinder` | `float PartialThreshold` | `YamaEngine/AI/PathfindingSystem.cs` | 234 |
| `Partitioning` | `NavMeshBakeConfig` | `RegionPartitioning Partitioning = RegionPartitioning.Watershed` | `YamaEngine/AI/NavMeshBaker.cs` | 85 |
| `Path` | `CrowdAgent` | `List<Vector3>? Path` | `YamaEngine/AI/NavigationSystem.cs` | 725 |
| `Path` | `PathFollowing` | `List<Vector3> Path` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1978 |
| `PathCorridor` | `PathCorridor` | `PathCorridor()` | `YamaEngine/AI/PathSmoother.cs` | 223 |
| `PathCostQuery` | `EQSContext` | `Func<Vector3, Vector3, float> PathCostQuery` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 82 |
| `PathFollowWeight` | `SteeringBehaviorsConfig` | `float PathFollowWeight = 1.2f` | `YamaEngine/AI/SteeringSystem.cs` | 120 |
| `PathIndex` | `MassAgent` | `int PathIndex` | `YamaEngine/AI/MassCrowdSystem.cs` | 147 |
| `PathIndices` | `MassAgentChunk` | `readonly int[] PathIndices = new int[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 200 |
| `PathPoints` | `EQSGenerator_AlongPath` | `List<Vector3> PathPoints` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 318 |
| `PathPolyCount` | `PathCorridor` | `int PathPolyCount` | `YamaEngine/AI/PathSmoother.cs` | 219 |
| `PathSegmentIndex` | `CrowdAgent` | `int PathSegmentIndex` | `YamaEngine/AI/NavigationSystem.cs` | 729 |
| `PathType` | `NavPath` | `NavPathType PathType` | `YamaEngine/AI/NavigationMeshSystem.cs` | 241 |
| `Pathfinder` | `ZoneGraphSystem` | `ZonePathfinder Pathfinder` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1207 |
| `PatrolPoints` | `AIAction_Patrol` | `List<Vector3> PatrolPoints` | `YamaEngine/AI/AIControllerSystem.cs` | 190 |
| `Peek` | `MinHeap` | `int Peek(out float priority)` | `YamaEngine/AI/PathfindingSystem.cs` | 161 |
| `PenaltyMultiplier` | `ZonePathfinder` | `float PenaltyMultiplier = 2.0f` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1034 |
| `PenaltyTags` | `ZonePathfinder` | `ZoneTag PenaltyTags` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1032 |
| `PerceivedTargets` | `EnhancedPerceptionComponent` | `IReadOnlyDictionary<int, EnhancedPerceptionTarget> PerceivedTargets` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 783 |
| `Perception` | `AIController` | `AIPerceptionComponent Perception` | `YamaEngine/AI/AIControllerSystem.cs` | 934 |
| `PerceptionComponent` | `PerceptionComponent` | `PerceptionComponent(int agentId)` | `YamaEngine/AI/PerceptionSystem.cs` | 523 |
| `PerceptionRadius` | `Boid` | `float PerceptionRadius = 4f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 35 |
| `PerceptionSense` | `PerceptionComponent` | `T? GetSense<T>() where T : PerceptionSense` | `YamaEngine/AI/PerceptionSystem.cs` | 526 |
| `PerceptionState` | `AIStimulus` | `AIPerceptionState PerceptionState` | `YamaEngine/AI/AIPerceptionSystem.cs` | 97 |
| `PerceptionStimulus` | `PerceptionStimulus` | `PerceptionStimulus(int id)` | `YamaEngine/AI/PerceptionSystem.cs` | 90 |
| `PerceptionSystem` | `PerceptionSystem` | `PerceptionSystem()` | `YamaEngine/AI/PerceptionSystem.cs` | 675 |
| `PerceptionTarget` | `PerceptionTarget` | `PerceptionTarget(int targetId, PerceptionStimulus stimulus)` | `YamaEngine/AI/PerceptionSystem.cs` | 132 |
| `PerformAttack` | `AIController` | `void PerformAttack(YamaEngine.GameFramework.Actor target)` | `YamaEngine/AI/AIControllerSystem.cs` | 1201 |
| `PerformAttack` | `GOAPAgent` | `Action<YamaEngine.GameFramework.Actor>? PerformAttack` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 690 |
| `PerformService` | `BTService` | `virtual void PerformService(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1176 |
| `PerformService` | `BTService_Custom` | `override void PerformService(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1229 |
| `PerformService` | `BTService_Default` | `override void PerformService(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1211 |
| `PerformService` | `BTService_UpdateBlackboard` | `override void PerformService(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1196 |
| `PeripheralVision` | `AISense_Sight` | `float PeripheralVision` | `YamaEngine/AI/AIPerceptionSystem.cs` | 251 |
| `PersonalSpace` | `KaptchaAgent` | `float PersonalSpace` | `YamaEngine/AI/CrowdSimulationReal.cs` | 752 |
| `Personality` | `NPCPersona` | `string Personality = "友善、健谈"` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1152 |
| `Phase` | `TrafficLightRuntime` | `TrafficLightPhase Phase` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1739 |
| `PhaseOffset` | `TrafficLightRuntime` | `float PhaseOffset` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1743 |
| `PhysicsWorld` | `StateTreeContext` | `PhysicsWorld? PhysicsWorld` | `YamaEngine/AI/StateTreeSystem.cs` | 1326 |
| `PhysicsWorld` | `StateTreeSystem` | `PhysicsWorld? PhysicsWorld` | `YamaEngine/AI/StateTreeSystem.cs` | 1798 |
| `PickGoal` | `GOAPPlannerV2` | `GOAPGoalV2? PickGoal(List<GOAPGoalV2> goals, GOAPContext context)` | `YamaEngine/AI/GOAPPlanner.cs` | 411 |
| `Pickup` | `GOAPActionPresets` | `static GOAPActionV2 Pickup(string itemKey)` | `YamaEngine/AI/GOAPPlanner.cs` | 790 |
| `Plan` | `GOAPPlanner` | `Queue<GOAPAction>? Plan(GOAPState worldState, List<GOAPAction> availableActions,` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 523 |
| `Plan` | `GOAPPlannerV2` | `List<GOAPActionV2>? Plan(GOAPGoalV2 goal, GOAPContext context)` | `YamaEngine/AI/GOAPPlanner.cs` | 312 |
| `PlanCacheTTL` | `GOAPMemory` | `float PlanCacheTTL = 2f; // 缓存有效期` | `YamaEngine/AI/GOAPPlanner.cs` | 665 |
| `PlanProgress` | `GOAPExecutor` | `float PlanProgress` | `YamaEngine/AI/GOAPPlanner.cs` | 465 |
| `Planner` | `GOAPAgent` | `GOAPPlanner Planner` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 681 |
| `PlannerNode` | `GOAPPlanner` | `PlannerNode(GOAPAction? action, PlannerNode? parent, GOAPState state, float gCost)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 643 |
| `PlanningTimeoutMs` | `GOAPPlanner` | `int PlanningTimeoutMs` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 516 |
| `Platform` | `AnthropicProvider` | `override LLMPlatform Platform` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 478 |
| `Platform` | `ErnieProvider` | `override LLMPlatform Platform` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 793 |
| `Platform` | `LLMConfig` | `LLMPlatform Platform = LLMPlatform.OpenAI` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 61 |
| `Platform` | `LLMProviderBase` | `abstract LLMPlatform Platform` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 308 |
| `Platform` | `LLMResponse` | `LLMPlatform Platform` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 119 |
| `Platform` | `OllamaProvider` | `override LLMPlatform Platform` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 601 |
| `Platform` | `OpenAIProvider` | `override LLMPlatform Platform` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 350 |
| `Platform` | `QwenProvider` | `override LLMPlatform Platform` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 685 |
| `PlayAnimation` | `BTBuilder` | `BTBuilder PlayAnimation(string animName, bool waitComplete = true)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1136 |
| `PlayAnimation` | `SmartObjectInteractionBase` | `static void PlayAnimation(Blackboard bb, string animName, bool loop, float duration = 0f)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1022 |
| `PlayAnimationStateTask` | `PlayAnimationStateTask` | `PlayAnimationStateTask()` | `YamaEngine/AI/StateTreeSystem.cs` | 587 |
| `PlayRate` | `BTTask_PlayAnim` | `float PlayRate` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1326 |
| `Point` | `OrcaLine` | `Vector2 Point` | `YamaEngine/AI/MassCrowdSystem.cs` | 826 |
| `Point` | `SteeringWall` | `Vector3 Point` | `YamaEngine/AI/SteeringSystem.cs` | 101 |
| `Point1` | `CrowdObstacle` | `Vector3 Point1` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 72 |
| `Point2` | `CrowdObstacle` | `Vector3 Point2` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 73 |
| `PointA` | `RVOObstacle` | `Vector2 PointA` | `YamaEngine/AI/CrowdSimulationReal.cs` | 140 |
| `PointB` | `RVOObstacle` | `Vector2 PointB` | `YamaEngine/AI/CrowdSimulationReal.cs` | 141 |
| `PointCount` | `EQSGenerator_PointsInRadius` | `int PointCount` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 245 |
| `PointInPoly` | `NavMeshQuery` | `bool PointInPoly(Vector3 point, NavMeshPoly poly, NavMeshTile tile)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1635 |
| `PointInTriangle` | `RcMath` | `static bool PointInTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 51 |
| `Points` | `Contour` | `List<Vector3> Points = new List<Vector3>()` | `YamaEngine/AI/NavMeshBakingReal.cs` | 430 |
| `Points` | `NavPath` | `List<Vector3> Points` | `YamaEngine/AI/NavigationMeshSystem.cs` | 240 |
| `Points` | `ZoneShape` | `List<Vector3> Points` | `YamaEngine/AI/ZoneGraphSystem.cs` | 434 |
| `Poly` | `NavMeshPolyRef` | `int Poly` | `YamaEngine/AI/NavMeshQueryReal.cs` | 61 |
| `PolyBits` | `NavMeshPolyRef` | `const int PolyBits = 32` | `YamaEngine/AI/NavMeshQueryReal.cs` | 50 |
| `PolyCenter` | `GeneratedNavMesh` | `Vector3 PolyCenter(int polyIdx)` | `YamaEngine/AI/NavMeshGenerator.cs` | 253 |
| `PolyCount` | `NavMeshHeader` | `int PolyCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 35 |
| `PolyCount` | `NavMeshTile` | `int PolyCount` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 290 |
| `PolyCount` | `NavMeshTileHeader` | `int PolyCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 129 |
| `PolyIdMask` | `NavMeshPolyRef` | `const uint PolyIdMask = 0xFFFFFFFF` | `YamaEngine/AI/NavMeshQueryReal.cs` | 51 |
| `PolyMesh` | `NavMeshBakeResult` | `PolyMesh PolyMesh` | `YamaEngine/AI/NavMeshBakingReal.cs` | 2232 |
| `PolyMeshDetail` | `NavMeshBakeResult` | `PolyMeshDetail PolyMeshDetail` | `YamaEngine/AI/NavMeshBakingReal.cs` | 2233 |
| `PolyRef` | `AStarNode` | `NavMeshPolyRef PolyRef` | `YamaEngine/AI/NavMeshQueryReal.cs` | 239 |
| `Polygons` | `GeneratedNavMesh` | `NavPoly[] Polygons` | `YamaEngine/AI/NavMeshGenerator.cs` | 214 |
| `Polygons` | `NavMesh` | `List<NavDrawPoly> Polygons` | `YamaEngine/AI/NavMeshQueryReal.cs` | 416 |
| `Polys` | `NavMeshTile` | `List<NavPoly>? Polys` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 294 |
| `Polys` | `PolyMesh` | `List<int> Polys = new List<int>();        // 多边形定义` | `YamaEngine/AI/NavMeshBakingReal.cs` | 440 |
| `Pop` | `FlowHeap` | `(int idx, float cost) Pop()` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 318 |
| `Pop` | `MinHeap` | `int Pop(out float priority)` | `YamaEngine/AI/PathfindingSystem.cs` | 145 |
| `Position` | `AIController` | `new Vector3 Position` | `YamaEngine/AI/AIControllerSystem.cs` | 958 |
| `Position` | `AIMessage` | `Vector3 Position` | `YamaEngine/AI/AIControllerSystem.cs` | 808 |
| `Position` | `AIStimulus` | `Vector3 Position` | `YamaEngine/AI/AIPerceptionSystem.cs` | 89 |
| `Position` | `BTVisualNode` | `Vector2 Position` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1943 |
| `Position` | `Boid` | `Vector3 Position` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 30 |
| `Position` | `ChokePoint` | `Vector3 Position` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 351 |
| `Position` | `CoverPoint` | `Vector3 Position` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 73 |
| `Position` | `CrowdAgent` | `Vector3 Position` | `YamaEngine/AI/NavigationSystem.cs` | 713 |
| `Position` | `EQSQueryItem` | `Vector3 Position` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 37 |
| `Position` | `EnhancedPerceptionTarget` | `Vector3 Position` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 57 |
| `Position` | `EnhancedStimulus` | `Vector3 Position` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 82 |
| `Position` | `MassAgent` | `Vector3 Position` | `YamaEngine/AI/MassCrowdSystem.cs` | 118 |
| `Position` | `NavAgent` | `Vector3 Position` | `YamaEngine/AI/NavigationMeshSystem.cs` | 363 |
| `Position` | `NavMeshObstacle` | `Vector3 Position` | `YamaEngine/AI/NavigationMeshSystem.cs` | 171 |
| `Position` | `NeighborInfo` | `readonly Vector3 Position` | `YamaEngine/AI/MassCrowdSystem.cs` | 1019 |
| `Position` | `PathCorridor` | `Vector3 Position` | `YamaEngine/AI/PathSmoother.cs` | 217 |
| `Position` | `PerceptionComponent` | `Vector3 Position` | `YamaEngine/AI/PerceptionSystem.cs` | 503 |
| `Position` | `PerceptionEvent` | `Vector3 Position` | `YamaEngine/AI/PerceptionSystem.cs` | 96 |
| `Position` | `PerceptionStimulus` | `Vector3 Position` | `YamaEngine/AI/PerceptionSystem.cs` | 71 |
| `Position` | `PolyVertex` | `Vector3 Position` | `YamaEngine/AI/NavMeshGenerator.cs` | 197 |
| `Position` | `RVOAgent` | `Vector3 Position` | `YamaEngine/AI/CrowdSimulationReal.cs` | 58 |
| `Position` | `ShortTermMemoryEntry` | `Vector3 Position` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 444 |
| `Position` | `SmartObjectDebugSlot` | `readonly Vector3 Position` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1505 |
| `Position` | `SquadMember` | `Vector3 Position` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 207 |
| `Position` | `SteeringAgent` | `Vector3 Position` | `YamaEngine/AI/SteeringSystem.cs` | 39 |
| `Position` | `SwarmAgent` | `Vector3 Position` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 597 |
| `Position` | `SwarmTask` | `Vector3 Position` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 586 |
| `Position` | `TacticalPosition` | `Vector3 Position` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 758 |
| `Position` | `VantagePoint` | `Vector3 Position` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 274 |
| `Position2D` | `RVOAgent` | `Vector2 Position2D` | `YamaEngine/AI/CrowdSimulationReal.cs` | 86 |
| `Positions` | `MassAgentChunk` | `readonly Vector3[] Positions = new Vector3[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 168 |
| `Possess` | `AIController` | `override void Possess(YamaEngine.GameFramework.Pawn pawn)` | `YamaEngine/AI/AIControllerSystem.cs` | 963 |
| `Preconditions` | `GOAPAction` | `Dictionary<string, object> Preconditions` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 174 |
| `PreconditionsMet` | `GOAPActionV2` | `bool PreconditionsMet(WorldState state)` | `YamaEngine/AI/GOAPPlanner.cs` | 152 |
| `PredictTargetPosition` | `AISense_Prediction` | `Vector3 PredictTargetPosition(YamaEngine.GameFramework.Actor target,` | `YamaEngine/AI/AIPerceptionSystem.cs` | 636 |
| `PredictionConfig` | `AIPerceptionConfig` | `AISenseConfig PredictionConfig` | `YamaEngine/AI/AIPerceptionSystem.cs` | 200 |
| `PredictionRange` | `AISense_Prediction` | `float PredictionRange` | `YamaEngine/AI/AIPerceptionSystem.cs` | 617 |
| `PredictionTime` | `AISense_Prediction` | `float PredictionTime` | `YamaEngine/AI/AIPerceptionSystem.cs` | 618 |
| `PreferCloser` | `EQSTest_Distance` | `bool PreferCloser` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 458 |
| `PreferHigher` | `EQSTest_Height` | `bool PreferHigher` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 621 |
| `PreferSmallerAngle` | `EQSTest_Angle` | `bool PreferSmallerAngle` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 530 |
| `PreferenceDiscount` | `ZonePathfinder` | `float PreferenceDiscount = 0.5f` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1030 |
| `PreferenceTags` | `ZonePathfinder` | `ZoneTag PreferenceTags` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1028 |
| `PreferredCoverUsage` | `TacticalRoleTraits` | `static float PreferredCoverUsage(TacticalRole role)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 60 |
| `PreferredEngagementRange` | `TacticalRoleTraits` | `static float PreferredEngagementRange(TacticalRole role)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 46 |
| `PreferredHeight` | `EQSTest_Height` | `float PreferredHeight` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 619 |
| `PreferredPathType` | `NavAgentProperties` | `NavPathType PreferredPathType` | `YamaEngine/AI/NavigationMeshSystem.cs` | 346 |
| `PreferredVelocity` | `RVOAgent` | `Vector3 PreferredVelocity` | `YamaEngine/AI/CrowdSimulationReal.cs` | 61 |
| `PrefersFlanking` | `TacticalRoleTraits` | `static bool PrefersFlanking(TacticalRole role)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 70 |
| `PrevObstacle` | `RVOObstacle` | `RVOObstacle PrevObstacle` | `YamaEngine/AI/CrowdSimulationReal.cs` | 145 |
| `PrimaryTarget` | `EngagementDecision` | `int? PrimaryTarget` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 187 |
| `Priority` | `AIAction` | `int Priority` | `YamaEngine/AI/AIControllerSystem.cs` | 154 |
| `Priority` | `AIStateTransition` | `int Priority` | `YamaEngine/AI/AIControllerSystem.cs` | 111 |
| `Priority` | `FormationSlot` | `int Priority` | `YamaEngine/AI/CrowdSimulationReal.cs` | 870 |
| `Priority` | `GOAPGoal` | `float Priority` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 486 |
| `Priority` | `GOAPGoalV2` | `float Priority = 1f` | `YamaEngine/AI/GOAPPlanner.cs` | 188 |
| `Priority` | `NavAgentProperties` | `int Priority` | `YamaEngine/AI/NavigationMeshSystem.cs` | 343 |
| `Priority` | `SmartObjectSlot` | `float Priority` | `YamaEngine/AI/SmartObjectsSystem.cs` | 195 |
| `Priority` | `StateTreeTransition` | `int Priority` | `YamaEngine/AI/StateTreeSystem.cs` | 1168 |
| `Priority` | `TacticalObjective` | `float Priority` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 160 |
| `Priority` | `Transition` | `int Priority` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 51 |
| `ProcessChunk` | `FleeBehavior` | `override void ProcessChunk(MassBehaviorContext ctx, MassAgentChunk chunk, float dt)` | `YamaEngine/AI/MassCrowdSystem.cs` | 612 |
| `ProcessChunk` | `FormationBehavior` | `override void ProcessChunk(MassBehaviorContext ctx, MassAgentChunk chunk, float dt)` | `YamaEngine/AI/MassCrowdSystem.cs` | 783 |
| `ProcessChunk` | `MassBehaviorBase` | `abstract void ProcessChunk(MassBehaviorContext ctx, MassAgentChunk chunk, float dt)` | `YamaEngine/AI/MassCrowdSystem.cs` | 498 |
| `ProcessChunk` | `MassSeekBehavior` | `override void ProcessChunk(MassBehaviorContext ctx, MassAgentChunk chunk, float dt)` | `YamaEngine/AI/MassCrowdSystem.cs` | 536 |
| `ProcessChunk` | `MassWanderBehavior` | `override void ProcessChunk(MassBehaviorContext ctx, MassAgentChunk chunk, float dt)` | `YamaEngine/AI/MassCrowdSystem.cs` | 649 |
| `ProcessChunk` | `PatrolBehavior` | `override void ProcessChunk(MassBehaviorContext ctx, MassAgentChunk chunk, float dt)` | `YamaEngine/AI/MassCrowdSystem.cs` | 676 |
| `ProcessChunk` | `QueueBehavior` | `override void ProcessChunk(MassBehaviorContext ctx, MassAgentChunk chunk, float dt)` | `YamaEngine/AI/MassCrowdSystem.cs` | 715 |
| `ProcessDirty` | `DynamicNavMesh` | `void ProcessDirty()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1536 |
| `ProcessDirty` | `DynamicNavModifier` | `void ProcessDirty(Vector3[] vertices, int[] indices)` | `YamaEngine/AI/NavigationSystem.cs` | 1229 |
| `ProcessDirtyNavMesh` | `NavigationSystem` | `void ProcessDirtyNavMesh(Vector3[] vertices, int[] indices)` | `YamaEngine/AI/NavigationSystem.cs` | 1631 |
| `ProcessDynamic` | `AdvancedNavigationSystem` | `void ProcessDynamic()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1999 |
| `ProcessMessages` | `AIMessage` | `void ProcessMessages(float currentTime)` | `YamaEngine/AI/AIControllerSystem.cs` | 853 |
| `Progress` | `RcContext` | `int Progress` | `YamaEngine/AI/NavMeshBakingReal.cs` | 99 |
| `ProjectPoint` | `AdvancedNavigationSystem` | `int ProjectPoint(Vector3 point, out Vector3 projected)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1969 |
| `ProjectPoint` | `NavMeshQuery` | `int ProjectPoint(Vector3 point, out Vector3 projected)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1432 |
| `PromptTokens` | `LLMUsage` | `int PromptTokens` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 108 |
| `Properties` | `NavAgent` | `NavAgentProperties Properties` | `YamaEngine/AI/NavigationMeshSystem.cs` | 360 |
| `ProvidesCoverFrom` | `CoverPoint` | `bool ProvidesCoverFrom(Vector3 threatDir)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 87 |
| `PurgeOld` | `MemoryEntry` | `void PurgeOld(float currentTime, float maxAge)` | `YamaEngine/AI/PerceptionSystem.cs` | 886 |
| `Pursuer` | `EvadeBehavior` | `SteeringAgent Pursuer` | `YamaEngine/AI/SteeringSystem.cs` | 262 |
| `PursuitBehavior` | `PursuitBehavior` | `PursuitBehavior(SteeringAgent evader)` | `YamaEngine/AI/SteeringSystem.cs` | 243 |
| `PursuitWeight` | `SteeringBehaviorsConfig` | `float PursuitWeight = 1f` | `YamaEngine/AI/SteeringSystem.cs` | 112 |
| `Push` | `FlowHeap` | `void Push(int idx, float cost)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 306 |
| `Push` | `MinHeap` | `void Push(int node, float priority)` | `YamaEngine/AI/PathfindingSystem.cs` | 129 |
| `Put` | `NavMeshTileCache` | `void Put(NavMeshTile tile)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 544 |
| `Quality` | `VantagePoint` | `float Quality` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 282 |
| `Querier` | `EQSContext` | `YamaEngine.GameFramework.Actor Querier` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 68 |
| `QuerierEntityId` | `SmartObjectSlotQuery` | `int QuerierEntityId = -1` | `YamaEngine/AI/SmartObjectsSystem.cs` | 289 |
| `QuerierForward` | `EQSContext` | `Vector3 QuerierForward` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 72 |
| `QuerierPosition` | `EQSContext` | `Vector3 QuerierPosition` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 70 |
| `Query` | `AdvancedNavigationSystem` | `NavMeshQuery? Query` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1877 |
| `Query` | `SpatialHashGridCrowdExtensions` | `static List<int> Query(this SpatialHashGrid grid, Vector3 center, float radius)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 847 |
| `QueryDensity` | `CrowdSimulationSystem` | `float QueryDensity(Vector3 pos, float radius)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 683 |
| `QueryId` | `EQSQuery` | `Guid QueryId` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 732 |
| `QueryName` | `EQSQuery` | `string QueryName` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 733 |
| `QueryNearby` | `CoverSystem` | `IEnumerable<CoverPoint> QueryNearby(Vector3 pos, float radius)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 191 |
| `QueryNearbyAgents` | `CrowdSimulationSystem` | `List<CrowdAgent> QueryNearbyAgents(Vector3 pos, float radius)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 667 |
| `QueryRadius` | `MassEntityManagerExtensions` | `static List<int> QueryRadius(this SpatialHashGrid grid, Vector3 center, float radius)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1766 |
| `QuerySlots` | `SmartObjectDatabase` | `List<SmartObjectQueryResult> QuerySlots(SmartObjectSlotQuery query, Vector3 querierPos)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 558 |
| `QuestGenerator` | `QuestGenerator` | `QuestGenerator(LLMClient client)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1271 |
| `QueueSlowDistance` | `AdvancedCrowdManager` | `float QueueSlowDistance = 1.5f` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1636 |
| `QueueStopDistance` | `MassCrowdConfig` | `float QueueStopDistance = 1.2f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1471 |
| `QueueWeight` | `SteeringBehaviorsConfig` | `float QueueWeight = 1f` | `YamaEngine/AI/SteeringSystem.cs` | 121 |
| `Qwen` | `LLMConfigFactory` | `static LLMConfig Qwen(string apiKey, string model = "qwen-plus")` | `YamaEngine/AI/LLMConfigFactory.cs` | 39 |
| `RC_DEGRAD` | `RcMath` | `const float RC_DEGRAD = RC_PI / 180.0f` | `YamaEngine/AI/NavMeshBakingReal.cs` | 36 |
| `RC_EPSILON` | `RcMath` | `const float RC_EPSILON = 1e-6f` | `YamaEngine/AI/NavMeshBakingReal.cs` | 34 |
| `RC_NULL_AREA` | `RcMath` | `const int RC_NULL_AREA = 0` | `YamaEngine/AI/NavMeshBakingReal.cs` | 38 |
| `RC_PI` | `RcMath` | `const float RC_PI = 3.14159265358979f` | `YamaEngine/AI/NavMeshBakingReal.cs` | 32 |
| `RC_RADEG` | `RcMath` | `const float RC_RADEG = 180.0f / RC_PI` | `YamaEngine/AI/NavMeshBakingReal.cs` | 35 |
| `RC_SQRPI` | `RcMath` | `const float RC_SQRPI = 1.77245385090552f` | `YamaEngine/AI/NavMeshBakingReal.cs` | 33 |
| `RC_UNSET_HEIGHT` | `RcMath` | `const int RC_UNSET_HEIGHT = 0xffff` | `YamaEngine/AI/NavMeshBakingReal.cs` | 37 |
| `RVOAgent` | `RVOAgent` | `RVOAgent()` | `YamaEngine/AI/CrowdSimulationReal.cs` | 89 |
| `RVOAgent` | `RVOAgent` | `RVOAgent(int id, Vector3 position, float radius = 0.3f, float maxSpeed = 3.0f)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 91 |
| `RVOInvTimeHorizon` | `RVOSimulator` | `const float RVOInvTimeHorizon = 1.0f / RVOTimeHorizon` | `YamaEngine/AI/CrowdSimulationReal.cs` | 180 |
| `RVOInvTimeHorizonObstacles` | `RVOSimulator` | `const float RVOInvTimeHorizonObstacles = 1.0f / RVOTimeHorizonObstacles` | `YamaEngine/AI/CrowdSimulationReal.cs` | 181 |
| `RVOObstacle` | `RVOObstacle` | `RVOObstacle()` | `YamaEngine/AI/CrowdSimulationReal.cs` | 148 |
| `RVOObstacle` | `RVOObstacle` | `RVOObstacle(Vector2 a, Vector2 b)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 150 |
| `RVOSimulator` | `RVOSimulator` | `RVOSimulator()` | `YamaEngine/AI/CrowdSimulationReal.cs` | 204 |
| `RVOSimulator` | `RVOSimulator` | `RVOSimulator(float worldSize)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 206 |
| `RVOTimeHorizon` | `RVOSimulator` | `const float RVOTimeHorizon = 5.0f;        // RVO时间视野` | `YamaEngine/AI/CrowdSimulationReal.cs` | 178 |
| `RVOTimeHorizonObstacles` | `RVOSimulator` | `const float RVOTimeHorizonObstacles = 3.0f; // 障碍物时间视野` | `YamaEngine/AI/CrowdSimulationReal.cs` | 179 |
| `Radii` | `MassAgentChunk` | `readonly float[] Radii = new float[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 181 |
| `Radius` | `CrowdAgent` | `float Radius = 0.5f` | `YamaEngine/AI/NavigationSystem.cs` | 719 |
| `Radius` | `EQSGenerator_ActorsInRadius` | `float Radius` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 214 |
| `Radius` | `EQSGenerator_PointsInRadius` | `float Radius` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 244 |
| `Radius` | `EnhancedTouchSense` | `float Radius = 2f` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 404 |
| `Radius` | `MassAgent` | `float Radius` | `YamaEngine/AI/MassCrowdSystem.cs` | 130 |
| `Radius` | `NavAgentComponent` | `float Radius` | `YamaEngine/AI/NavigationSystem.cs` | 1274 |
| `Radius` | `NavAgentProperties` | `float Radius` | `YamaEngine/AI/NavigationMeshSystem.cs` | 336 |
| `Radius` | `NavLink` | `float Radius = 0.5f` | `YamaEngine/AI/NavigationSystem.cs` | 60 |
| `Radius` | `NavMeshLink` | `float Radius = 0.5f` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 407 |
| `Radius` | `NavMeshObstacle` | `float Radius` | `YamaEngine/AI/NavigationMeshSystem.cs` | 172 |
| `Radius` | `NeighborInfo` | `readonly float Radius` | `YamaEngine/AI/MassCrowdSystem.cs` | 1023 |
| `Radius` | `PerceptionComponent` | `float Radius = 0.3f` | `YamaEngine/AI/PerceptionSystem.cs` | 508 |
| `Radius` | `PerceptionEvent` | `float Radius` | `YamaEngine/AI/PerceptionSystem.cs` | 98 |
| `Radius` | `PerceptionStimulus` | `float Radius = 0.3f` | `YamaEngine/AI/PerceptionSystem.cs` | 88 |
| `Radius` | `RVOAgent` | `float Radius` | `YamaEngine/AI/CrowdSimulationReal.cs` | 63 |
| `Radius` | `RVOObstacle` | `float Radius` | `YamaEngine/AI/CrowdSimulationReal.cs` | 170 |
| `Radius` | `SteeringAgent` | `float Radius = 0.3f` | `YamaEngine/AI/SteeringSystem.cs` | 47 |
| `Radius` | `SteeringObstacle` | `float Radius` | `YamaEngine/AI/SteeringSystem.cs` | 92 |
| `RaiseEvent` | `EnhancedPerceptionComponent` | `void RaiseEvent(EnhancedPerceptionEvent evt, EnhancedPerceptionTarget? target, Vector3 pos)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 745 |
| `RallyPoint` | `AIAction_Rally` | `Vector3 RallyPoint` | `YamaEngine/AI/AIControllerSystem.cs` | 499 |
| `RandomDeviation` | `BTTask_Wait` | `float RandomDeviation` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1289 |
| `RandomSelector` | `BTBuilder` | `BTBuilder RandomSelector()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1046 |
| `Range` | `AISenseConfig` | `float Range` | `YamaEngine/AI/AIPerceptionSystem.cs` | 168 |
| `Range` | `EnhancedHearingSense` | `float Range = 300f` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 304 |
| `Range` | `EnhancedSightSense` | `float Range = 500f` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 256 |
| `Range` | `EnhancedSmellSense` | `float Range = 150f` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 344 |
| `RangeMax` | `BlackboardCondition` | `float RangeMax` | `YamaEngine/AI/StateTreeSystem.cs` | 794 |
| `RangeMax` | `DistanceCondition` | `float RangeMax = 10f` | `YamaEngine/AI/StateTreeSystem.cs` | 879 |
| `RangeMin` | `BlackboardCondition` | `float RangeMin` | `YamaEngine/AI/StateTreeSystem.cs` | 791 |
| `RateLimitPerMinute` | `LLMConfig` | `int RateLimitPerMinute = 60` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 72 |
| `RawItems` | `EQSResult` | `List<EQSQueryItem> RawItems` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 113 |
| `RawScore` | `EQSQueryItem` | `float RawScore` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 39 |
| `RayAABB` | `AABBOcclusionChecker` | `static bool RayAABB(Vector3 origin, Vector3 dir, float maxDist,` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 132 |
| `Raycast` | `NavMeshQuery` | `bool Raycast(NavMeshPolyRef startRef, Vector3 startPos, Vector3 endPos,` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1163 |
| `Raycast` | `NavQuery` | `int Raycast(int startPolyRef, Vector3 startPos, Vector3 endPos,` | `YamaEngine/AI/NavigationSystem.cs` | 1064 |
| `Raycast` | `NavigationSystem` | `int Raycast(Vector3 start, Vector3 end, out Vector3 hitPos, out float t)` | `YamaEngine/AI/NavigationSystem.cs` | 1540 |
| `RaycastCheck` | `AISense_Sight` | `Func<Vector3, Vector3, bool> RaycastCheck` | `YamaEngine/AI/AIPerceptionSystem.cs` | 266 |
| `RaycastCheck` | `EQSContext` | `Func<Vector3, Vector3, bool> RaycastCheck` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 80 |
| `RcCompactHeightfield` | `NavMeshBakeResult` | `RcCompactHeightfield RcCompactHeightfield` | `YamaEngine/AI/NavMeshBakingReal.cs` | 2230 |
| `RcHeightfield` | `NavMeshBakeResult` | `RcHeightfield RcHeightfield` | `YamaEngine/AI/NavMeshBakingReal.cs` | 2229 |
| `RcHeightfield` | `RcHeightfield` | `RcHeightfield(int width, int height, float cellSize, float cellHeight,` | `YamaEngine/AI/NavMeshBakingReal.cs` | 261 |
| `ReachedEnd` | `PathCorridor` | `bool ReachedEnd` | `YamaEngine/AI/PathSmoother.cs` | 221 |
| `ReachedEnd` | `PathFollowing` | `bool ReachedEnd` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1987 |
| `ReachedGoal` | `CrowdAgent` | `bool ReachedGoal` | `YamaEngine/AI/NavigationSystem.cs` | 731 |
| `ReadAsync` | `SSEParser` | `static async Task ReadAsync(Stream stream, Action<SSEEvent> onEvent, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 254 |
| `Reallocate` | `AttentionSystem` | `void Reallocate(Dictionary<int, EnhancedPerceptionTarget> perceived, float time, PerceptionMemorySystem memory)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 597 |
| `Reason` | `EngagementDecision` | `string Reason` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 195 |
| `RebindDistance` | `ZoneGraphSystem` | `float RebindDistance = 4f` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1216 |
| `Rebuild` | `MassEntityManagerExtensions` | `static void Rebuild(this SpatialHashGrid grid, MassEntityManager manager)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1746 |
| `RebuildTile` | `NavMeshBuildConfig` | `void RebuildTile(GeneratedNavMesh nav, NavMeshBuildGeometry geom, int tileX, int tileZ)` | `YamaEngine/AI/NavMeshGenerator.cs` | 1585 |
| `RecalcInterval` | `AIAction_Chase` | `float RecalcInterval` | `YamaEngine/AI/AIControllerSystem.cs` | 232 |
| `RecalculateLength` | `NavPath` | `void RecalculateLength()` | `YamaEngine/AI/NavigationMeshSystem.cs` | 267 |
| `Record` | `MemoryEntry` | `void Record(PerceptionTarget target, float currentTime)` | `YamaEngine/AI/PerceptionSystem.cs` | 859 |
| `Record` | `PerceptionMemorySystem` | `void Record(EnhancedPerceptionTarget target, Vector3 pos, float time, float strength)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 555 |
| `Record` | `ShortTermMemory` | `void Record(int targetId, Vector3 pos, float time, float strength)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 456 |
| `RecordInstance` | `StateTreeDebugger` | `void RecordInstance(int entityId, StateTreeInstance instance)` | `YamaEngine/AI/StateTreeSystem.cs` | 1946 |
| `RecordSeen` | `GOAPMemory` | `void RecordSeen(string targetKey, float time)` | `YamaEngine/AI/GOAPPlanner.cs` | 686 |
| `RedDuration` | `ZoneTrafficSystem` | `float RedDuration = 12f` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1546 |
| `Region` | `CompactSpan` | `byte Region` | `YamaEngine/AI/NavMeshBakingReal.cs` | 361 |
| `Region` | `Contour` | `byte Region` | `YamaEngine/AI/NavMeshBakingReal.cs` | 434 |
| `Region` | `PolyVertex` | `byte Region` | `YamaEngine/AI/NavMeshGenerator.cs` | 198 |
| `RegionCount` | `CompactHeightfield` | `int RegionCount` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 136 |
| `RegionId` | `BakerContour` | `int RegionId` | `YamaEngine/AI/NavMeshBaker.cs` | 618 |
| `RegionId` | `CompactSpan` | `int RegionId` | `YamaEngine/AI/NavMeshBakingReal.cs` | 363 |
| `RegionId` | `Contour` | `int RegionId` | `YamaEngine/AI/NavMeshBakingReal.cs` | 428 |
| `RegionId` | `ContourVertex` | `int RegionId` | `YamaEngine/AI/NavMeshBaker.cs` | 609 |
| `RegionMergeArea` | `NavMeshBakeConfig` | `int RegionMergeArea = 20` | `YamaEngine/AI/NavMeshBaker.cs` | 65 |
| `RegionMinArea` | `NavMeshBakeConfig` | `int RegionMinArea = 8` | `YamaEngine/AI/NavMeshBaker.cs` | 63 |
| `RegionMinArea` | `NavMeshBuildSettings` | `int RegionMinArea = 8` | `YamaEngine/AI/NavMeshGenerator.cs` | 44 |
| `RegionPartitioning` | `NavMeshBuildSettings` | `int RegionPartitioning = 0; // 0=watershed,1=monotone,2=layer` | `YamaEngine/AI/NavMeshGenerator.cs` | 50 |
| `Register` | `LLMClient` | `void Register(ILLMProvider provider)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 923 |
| `Register` | `SmartObjectDatabase` | `int Register(SmartObjectEntry entry)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 375 |
| `Register` | `UtilityAIManager` | `void Register(int agentId, UtilityAIBrain brain, UtilityAIContext context)` | `YamaEngine/AI/UtilityAISystem.cs` | 674 |
| `RegisterAction` | `AIDecisionMaker` | `void RegisterAction(AIAction action)` | `YamaEngine/AI/AIControllerSystem.cs` | 551 |
| `RegisterAction` | `GOAPAgent` | `void RegisterAction(GOAPAction action)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 738 |
| `RegisterAction` | `GOAPPlannerV2` | `void RegisterAction(GOAPActionV2 action)` | `YamaEngine/AI/GOAPPlanner.cs` | 305 |
| `RegisterAgent` | `AdvancedNavigationSystem` | `CrowdAgent? RegisterAgent(int entityId, float radius = 0.5f, float maxSpeed = 3.5f)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 2010 |
| `RegisterAgent` | `NavigationSystem` | `CrowdAgent? RegisterAgent(int entityId, float radius = 0.5f, float maxSpeed = 3.5f)` | `YamaEngine/AI/NavigationSystem.cs` | 1583 |
| `RegisterAgent` | `PerceptionSystem` | `PerceptionComponent RegisterAgent(int agentId)` | `YamaEngine/AI/PerceptionSystem.cs` | 685 |
| `RegisterAgent` | `ZoneGraphSystem` | `void RegisterAgent(EntityComponentSystem ecs, int entityId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1242 |
| `RegisterArea` | `NavMeshData` | `void RegisterArea(NavArea area)` | `YamaEngine/AI/NavigationSystem.cs` | 228 |
| `RegisterArea` | `NavigationSystem` | `void RegisterArea(NavArea area)` | `YamaEngine/AI/NavigationSystem.cs` | 1557 |
| `RegisterAsset` | `BTInstancePool` | `void RegisterAsset(BehaviorTree asset)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1895 |
| `RegisterDefaultSenses` | `AIPerceptionComponent` | `void RegisterDefaultSenses()` | `YamaEngine/AI/AIPerceptionSystem.cs` | 740 |
| `RegisterDefaultSenses` | `EnhancedPerceptionComponent` | `void RegisterDefaultSenses()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 688 |
| `RegisterEntity` | `ZoneTrafficSystem` | `void RegisterEntity(int entityId, int laneId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1590 |
| `RegisterLoader` | `NavMeshTileCache` | `void RegisterLoader(int x, int z, Func<NavMeshTile?> loader)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 538 |
| `RegisterLocation` | `MassEntityManagerExtensions` | `static void RegisterLocation(this MassEntityManager mgr, int chunkIdx, int slot, int agentId)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1725 |
| `RegisterMember` | `AIMessage` | `void RegisterMember(AITeamId teamId, AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 825 |
| `RegisterMember` | `AITeamPerception` | `void RegisterMember(AITeamId teamId, AIPerceptionComponent component)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 949 |
| `RegisterObject` | `SmartObjectsSystem` | `int RegisterObject(EntityComponentSystem ecs, int entityId, SmartObjectTag tags,` | `YamaEngine/AI/SmartObjectsSystem.cs` | 812 |
| `RegisterQuery` | `EQSManager` | `void RegisterQuery(string name, EQSQuery query)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 825 |
| `RegisterSensing` | `PerceptionComponent` | `void RegisterSensing(PerceptionStimulus stim, PerceptionSenseFlags sense, float strength, float dist, Vector3 dir)` | `YamaEngine/AI/PerceptionSystem.cs` | 589 |
| `RegisterStimulus` | `AIPerceptionComponent` | `void RegisterStimulus(YamaEngine.GameFramework.Actor source, AIStimulus stimulus)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 821 |
| `RegisterStimulus` | `EnhancedPerceptionComponent` | `void RegisterStimulus(EnhancedStimulus stim)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 725 |
| `RegisterStimulus` | `PerceptionSystem` | `PerceptionStimulus RegisterStimulus(int id)` | `YamaEngine/AI/PerceptionSystem.cs` | 711 |
| `RegisterTarget` | `AIPerceptionComponent` | `void RegisterTarget(YamaEngine.GameFramework.Actor target)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 780 |
| `RegisterTarget` | `AISense` | `virtual void RegisterTarget(YamaEngine.GameFramework.Actor target)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 223 |
| `RegisterTarget` | `EnhancedPerceptionComponent` | `EnhancedPerceptionTarget RegisterTarget(Actor actor, int id, float threat = 0.5f)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 709 |
| `RegisterTarget` | `EnhancedPerceptionComponent` | `void RegisterTarget(EnhancedPerceptionTarget t)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 716 |
| `RegisterTree` | `BehaviorTreeManager` | `void RegisterTree(BehaviorTree tree)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1762 |
| `RegisteredTargets` | `AIPerceptionComponent` | `List<YamaEngine.GameFramework.Actor> RegisteredTargets` | `YamaEngine/AI/AIPerceptionSystem.cs` | 709 |
| `Reinforce` | `ForgettingCurve` | `static float Reinforce(float currentStrength, int reviewCount)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 510 |
| `RelaxationTime` | `KaptchaAgent` | `float RelaxationTime` | `YamaEngine/AI/CrowdSimulationReal.cs` | 753 |
| `Release` | `BTInstancePool` | `void Release(BehaviorTreeInstance? instance)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1912 |
| `Release` | `CoverSystem` | `void Release(int coverId, int agentId)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 226 |
| `Release` | `SmartObjectDatabase` | `bool Release(SlotRef slotRef, int userId)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 473 |
| `ReleaseInstance` | `BehaviorTreeManager` | `void ReleaseInstance(BehaviorTreeInstance? instance)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1805 |
| `Reload` | `GOAPActionPresets` | `static GOAPActionV2 Reload()` | `YamaEngine/AI/GOAPPlanner.cs` | 817 |
| `Reload` | `UtilityActionPresets` | `static UtilityAction Reload(` | `YamaEngine/AI/UtilityAISystem.cs` | 607 |
| `Remove` | `MassAgentChunk` | `void Remove(int slot)` | `YamaEngine/AI/MassCrowdSystem.cs` | 227 |
| `RemoveAction` | `GOAPPlannerV2` | `void RemoveAction(string name)` | `YamaEngine/AI/GOAPPlanner.cs` | 306 |
| `RemoveAction` | `UtilityAIBrain` | `void RemoveAction(string name)` | `YamaEngine/AI/UtilityAISystem.cs` | 389 |
| `RemoveAgent` | `AdvancedCrowdManager` | `bool RemoveAgent(int agentId)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1665 |
| `RemoveAgent` | `CrowdManager` | `bool RemoveAgent(int agentId)` | `YamaEngine/AI/NavigationSystem.cs` | 814 |
| `RemoveAgent` | `CrowdSimulationSystem` | `bool RemoveAgent(int id)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 412 |
| `RemoveAgent` | `Formation` | `void RemoveAgent(int agentId)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 970 |
| `RemoveAgent` | `NavCrowd` | `void RemoveAgent(NavAgent agent)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 553 |
| `RemoveAgent` | `RVOSimulator` | `void RemoveAgent(int id)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 233 |
| `RemoveAgent` | `SteeringSystem` | `void RemoveAgent(int id)` | `YamaEngine/AI/SteeringSystem.cs` | 634 |
| `RemoveAgentFromFormation` | `FormationSystem` | `void RemoveAgentFromFormation(int agentId)` | `YamaEngine/AI/FormationSystem.cs` | 529 |
| `RemoveFormation` | `FormationSystem` | `bool RemoveFormation(int id)` | `YamaEngine/AI/FormationSystem.cs` | 506 |
| `RemoveGoal` | `GOAPAgent` | `void RemoveGoal(GOAPGoal goal)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 758 |
| `RemoveKey` | `GOAPState` | `void RemoveKey(string key)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 94 |
| `RemoveLane` | `ZoneGraphData` | `bool RemoveLane(int laneId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 737 |
| `RemoveLink` | `DynamicNavMesh` | `bool RemoveLink(int linkId)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1522 |
| `RemoveMachine` | `ParallelStateMachine` | `void RemoveMachine(string name)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 461 |
| `RemoveModifier` | `DynamicNavMesh` | `bool RemoveModifier(int modifierId)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1478 |
| `RemoveObserver` | `Blackboard` | `void RemoveObserver(string keyName, Action<object?, object?> observer)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 277 |
| `RemoveObstacle` | `DynamicNavMesh` | `void RemoveObstacle(Vector3 position, float radius)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1456 |
| `RemoveObstacle` | `NavCrowd` | `void RemoveObstacle(NavMeshObstacle obstacle)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 567 |
| `RemoveObstacle` | `NavMesh` | `void RemoveObstacle(NavMeshObstacle obstacle)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 431 |
| `RemoveSense` | `AIPerceptionComponent` | `void RemoveSense(AISenseType senseType)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 766 |
| `RemoveShape` | `ZoneGraphData` | `bool RemoveShape(int shapeId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 740 |
| `RemoveTile` | `NavMesh` | `bool RemoveTile(int x, int y)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 480 |
| `RemoveTile` | `NavMesh` | `bool RemoveTile(NavMeshPolyRef ref_)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 491 |
| `Repath` | `NavAgent` | `bool Repath()` | `YamaEngine/AI/NavigationMeshSystem.cs` | 413 |
| `RepathThreshold` | `MoveToTask` | `float RepathThreshold = 1f` | `YamaEngine/AI/StateTreeSystem.cs` | 252 |
| `Repeat` | `BehaviorTreeBuilder` | `BehaviorTreeBuilder Repeat(string name = "Repeat", int times = -1)` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 38 |
| `Repeat` | `Repeat` | `Repeat()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1115 |
| `RepeatOnFailure` | `BTRepeater` | `bool RepeatOnFailure = false` | `YamaEngine/AI/BehaviorTreeV2.cs` | 493 |
| `Repeater` | `BTBuilder` | `BTBuilder Repeater(int count = -1, bool repeatOnFail = false)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1071 |
| `ReplanCooldown` | `GOAPExecutor` | `float ReplanCooldown = 0.5f` | `YamaEngine/AI/GOAPPlanner.cs` | 477 |
| `ReplanInterval` | `GOAPAgent` | `float ReplanInterval` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 729 |
| `ReportDamage` | `DamageSense` | `void ReportDamage(int sourceId, float damage, Vector3 sourcePos, float time)` | `YamaEngine/AI/PerceptionSystem.cs` | 461 |
| `ReportDamage` | `PerceptionSystem` | `void ReportDamage(int targetAgentId, int sourceId, float damage, Vector3 sourcePos)` | `YamaEngine/AI/PerceptionSystem.cs` | 744 |
| `ReportDamageEvent` | `AISense_Damage` | `void ReportDamageEvent(YamaEngine.GameFramework.Actor instigator, Vector3 position,` | `YamaEngine/AI/AIPerceptionSystem.cs` | 508 |
| `ReportEnemy` | `ThreatMap` | `void ReportEnemy(Vector3 pos, float threat = 1f, float radius = 5f)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 507 |
| `ReportInterest` | `InterestMap` | `void ReportInterest(Vector3 pos, float value = 1f, float radius = 6f)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 514 |
| `ReportNoise` | `EnhancedHearingSense` | `void ReportNoise(Vector3 pos, float loudness, float time)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 310 |
| `ReportNoise` | `HearingSense` | `void ReportNoise(Vector3 pos, float loudness, float radius, int sourceId, float time, string tag = "")` | `YamaEngine/AI/PerceptionSystem.cs` | 350 |
| `ReportNoise` | `PerceptionSystem` | `void ReportNoise(Vector3 pos, float loudness, float radius, int sourceId, string tag = "")` | `YamaEngine/AI/PerceptionSystem.cs` | 734 |
| `ReportNoiseEvent` | `AISense_Hearing` | `void ReportNoiseEvent(Vector3 position, float intensity, float currentTime)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 414 |
| `ReportNoiseEvent` | `AISense_Hearing` | `void ReportNoiseEvent(YamaEngine.GameFramework.Actor source, float intensity, float currentTime)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 420 |
| `ReportProgress` | `RcContext` | `void ReportProgress(int p)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 129 |
| `ReportTouch` | `EnhancedTouchSense` | `void ReportTouch(EnhancedPerceptionTarget? target, Vector3 point, float time)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 410 |
| `ReportTouchEvent` | `AISense_Touch` | `void ReportTouchEvent(YamaEngine.GameFramework.Actor other, Vector3 contactPoint,` | `YamaEngine/AI/AIPerceptionSystem.cs` | 580 |
| `RequestPlan` | `GOAPAgent` | `bool RequestPlan()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 766 |
| `RequestTimeoutMs` | `LLMConfig` | `int RequestTimeoutMs = 30000` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 69 |
| `RequireLineOfSight` | `BTTask_UseSmartObject` | `bool RequireLineOfSight` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1378 |
| `RequireLineOfSight` | `SmartObjectSlotQuery` | `bool RequireLineOfSight` | `YamaEngine/AI/SmartObjectsSystem.cs` | 281 |
| `RequireReachable` | `BTTask_UseSmartObject` | `bool RequireReachable` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1380 |
| `RequireReachable` | `SmartObjectSlotQuery` | `bool RequireReachable` | `YamaEngine/AI/SmartObjectsSystem.cs` | 283 |
| `Required` | `QuestObjective` | `int Required = 1` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1252 |
| `RequiredTags` | `BTTask_UseSmartObject` | `SmartObjectTag RequiredTags = SmartObjectTag.None` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1372 |
| `RequiredTags` | `GOAPActionV2` | `string[] RequiredTags = Array.Empty<string>()` | `YamaEngine/AI/GOAPPlanner.cs` | 147 |
| `RequiredTags` | `SmartObjectSlotQuery` | `SmartObjectTag RequiredTags = SmartObjectTag.None` | `YamaEngine/AI/SmartObjectsSystem.cs` | 275 |
| `ResampleByDistance` | `PathUtils` | `static List<Vector3> ResampleByDistance(List<Vector3> path, float sampleDist)` | `YamaEngine/AI/PathfindingSystem.cs` | 1221 |
| `Reserve` | `MassEntityManager` | `void Reserve(int count)` | `YamaEngine/AI/MassCrowdSystem.cs` | 278 |
| `Reserve` | `SmartObjectDatabase` | `bool Reserve(SlotRef slotRef, int userId)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 448 |
| `Reset` | `BTCoolDown` | `override void Reset()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 589 |
| `Reset` | `BTDecoratorV2` | `override void Reset()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 171 |
| `Reset` | `BTNodeV2` | `virtual void Reset()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 128 |
| `Reset` | `BTPlayAnimation` | `override void Reset()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 868 |
| `Reset` | `BTRandomSelector` | `override void Reset()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 387 |
| `Reset` | `BTRepeater` | `override void Reset()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 529 |
| `Reset` | `BTSelector` | `override void Reset()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 282 |
| `Reset` | `BTSequence` | `override void Reset()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 228 |
| `Reset` | `BTTimeout` | `override void Reset()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 560 |
| `Reset` | `BTUntilSuccess` | `override void Reset()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 687 |
| `Reset` | `BTWait` | `override void Reset()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 726 |
| `Reset` | `BTWaitForCondition` | `override void Reset()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 760 |
| `Reset` | `BTWeightedRandomSelector` | `override void Reset()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 435 |
| `Reset` | `BehaviorNode` | `virtual void Reset()` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 87 |
| `Reset` | `BehaviorTreeV2` | `void Reset()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 988 |
| `Reset` | `CompositeNode` | `override void Reset()` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 107 |
| `Reset` | `GOAPAction` | `virtual void Reset()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 195 |
| `Reset` | `GOAPAction_Attack` | `override void Reset()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 271 |
| `Reset` | `GOAPAction_MoveTo` | `override void Reset()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 229 |
| `Reset` | `GOAPAction_PickupItem` | `override void Reset()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 309 |
| `Reset` | `GOAPAction_UseItem` | `override void Reset()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 353 |
| `Reset` | `PathCorridor` | `void Reset(Vector3 pos)` | `YamaEngine/AI/PathSmoother.cs` | 226 |
| `Reset` | `SelectorNode` | `override void Reset()` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 125 |
| `Reset` | `SequenceNode` | `override void Reset()` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 143 |
| `Reset` | `StateTreeHandle` | `void Reset()` | `YamaEngine/AI/StateTreeSystem.cs` | 166 |
| `Reset` | `StateTreeInstance` | `void Reset()` | `YamaEngine/AI/StateTreeSystem.cs` | 1465 |
| `Reset` | `StateTreeStateData` | `void Reset(float worldTime)` | `YamaEngine/AI/StateTreeSystem.cs` | 1122 |
| `ResetAge` | `AIStimulus` | `void ResetAge(float currentTime)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 119 |
| `ResetBlackboard` | `BlackboardComponent` | `void ResetBlackboard()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 519 |
| `ResetChildren` | `BTComposite` | `void ResetChildren()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 680 |
| `ResetOneShotTransitions` | `StateMachine` | `void ResetOneShotTransitions()` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 415 |
| `ResolveKey` | `BlackboardKeySelector` | `bool ResolveKey(BTBlackboardDefinition def)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 141 |
| `RespawnAround` | `MassCrowdLifecycle` | `void RespawnAround(Vector3 center, int targetCount, float radius)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1402 |
| `Respond` | `LocalRuleInference` | `string Respond(string input)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1425 |
| `RespondAsync` | `NPCDialogueSystem` | `async Task<string> RespondAsync(string playerId, string playerSpeech, float currentTime)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1215 |
| `Restart` | `BehaviorTreeInstance` | `void Restart()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1719 |
| `RestartBehaviorTree` | `AIController` | `void RestartBehaviorTree()` | `YamaEngine/AI/AIControllerSystem.cs` | 1193 |
| `Resume` | `BehaviorTreeInstance` | `void Resume()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1708 |
| `ResumeAll` | `BehaviorTreeManager` | `void ResumeAll()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1852 |
| `Retention` | `ForgettingCurve` | `static float Retention(float elapsed, float strength)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 506 |
| `RetryBaseDelayMs` | `LLMConfig` | `float RetryBaseDelayMs = 500f` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 71 |
| `ReturnPartialPath` | `AStarPathfinder` | `bool ReturnPartialPath` | `YamaEngine/AI/PathfindingSystem.cs` | 233 |
| `Reverse` | `PathOptimizationUtils` | `static List<Vector3> Reverse(List<Vector3> path)` | `YamaEngine/AI/PathSmoother.cs` | 699 |
| `RewardGold` | `QuestSpec` | `int RewardGold` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1261 |
| `Right` | `FunnelPortal` | `Vector3 Right` | `YamaEngine/AI/PathSmoother.cs` | 34 |
| `Right` | `TileBvhNode` | `int Right = -1` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 366 |
| `RightVec` | `ZoneLane` | `Vector3 RightVec` | `YamaEngine/AI/ZoneGraphSystem.cs` | 181 |
| `Road` | `NavArea` | `static NavArea Road` | `YamaEngine/AI/NavigationSystem.cs` | 34 |
| `Road` | `NavMeshArea` | `static NavMeshArea Road` | `YamaEngine/AI/NavigationMeshSystem.cs` | 128 |
| `Role` | `FormationSlot` | `string? Role` | `YamaEngine/AI/CrowdSimulationReal.cs` | 864 |
| `Role` | `LLMMessage` | `LLMRole Role` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 87 |
| `Role` | `SquadMember` | `TacticalRole Role` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 206 |
| `RoleName` | `LLMMessage` | `string RoleName` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 95 |
| `Root` | `BehaviorTree` | `BehaviorNode? Root` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1593 |
| `Root` | `BehaviorTreeV2` | `BTNodeV2? Root` | `YamaEngine/AI/BehaviorTreeV2.cs` | 920 |
| `RootNode` | `BehaviorTree` | `BTNode? RootNode` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1591 |
| `RootNode` | `BehaviorTreeInstance` | `BTNode? RootNode` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1655 |
| `RootState` | `StateTreeAsset` | `string RootState = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 1266 |
| `RootStateMachine` | `HierarchicalStateMachine` | `StateMachine<T> RootStateMachine` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 518 |
| `RotateSpeed` | `RotateToTask` | `float RotateSpeed = 3f` | `YamaEngine/AI/StateTreeSystem.cs` | 415 |
| `RotateToTask` | `RotateToTask` | `RotateToTask()` | `YamaEngine/AI/StateTreeSystem.cs` | 420 |
| `RotateY` | `PerceptionMath` | `static Vector3 RotateY(Vector3 v, float angle)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 803 |
| `RoundCorners` | `PathOptimizer` | `List<Vector3> RoundCorners(List<Vector3> path, float radius, int segments = 8)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1865 |
| `Rows` | `EQSGenerator_Grid` | `int Rows` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 278 |
| `RuleGenerate` | `QuestGenerator` | `QuestSpec RuleGenerate(string theme, int difficulty, string region)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1315 |
| `RunAnalysis` | `TacticalCommander` | `TacticalReport RunAnalysis(List<SquadMember> ownMembers, List<SquadMember> enemies, float time)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 637 |
| `RunEQSQuery` | `AIController` | `EQSResult RunEQSQuery()` | `YamaEngine/AI/AIControllerSystem.cs` | 1227 |
| `RunTest` | `EQSTest` | `abstract float RunTest(EQSContext ctx, EQSQueryItem item)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 415 |
| `RunTest` | `EQSTest_Angle` | `override float RunTest(EQSContext ctx, EQSQueryItem item)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 537 |
| `RunTest` | `EQSTest_Blackboard` | `override float RunTest(EQSContext ctx, EQSQueryItem item)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 586 |
| `RunTest` | `EQSTest_Cover` | `override float RunTest(EQSContext ctx, EQSQueryItem item)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 654 |
| `RunTest` | `EQSTest_Distance` | `override float RunTest(EQSContext ctx, EQSQueryItem item)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 465 |
| `RunTest` | `EQSTest_Dot` | `override float RunTest(EQSContext ctx, EQSQueryItem item)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 513 |
| `RunTest` | `EQSTest_Height` | `override float RunTest(EQSContext ctx, EQSQueryItem item)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 628 |
| `RunTest` | `EQSTest_Multiple` | `override float RunTest(EQSContext ctx, EQSQueryItem item)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 685 |
| `RunTest` | `EQSTest_Noise` | `override float RunTest(EQSContext ctx, EQSQueryItem item)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 609 |
| `RunTest` | `EQSTest_PathCost` | `override float RunTest(EQSContext ctx, EQSQueryItem item)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 562 |
| `RunTest` | `EQSTest_Trace` | `override float RunTest(EQSContext ctx, EQSQueryItem item)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 487 |
| `SSEEvent` | `SSEEvent` | `SSEEvent(string evt, string data)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 245 |
| `SafeDistance` | `EvadeBehavior` | `float SafeDistance = 10f` | `YamaEngine/AI/SteeringSystem.cs` | 263 |
| `Salience` | `LongTermMemoryEntry` | `float Salience = 1f;          // 初始显著度` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 496 |
| `Salt` | `NavMeshPolyRef` | `uint Salt` | `YamaEngine/AI/NavMeshQueryReal.cs` | 59 |
| `Salt` | `NavMeshTile` | `uint Salt = 1` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 252 |
| `Salt` | `NavMeshTileHeader` | `uint Salt` | `YamaEngine/AI/NavMeshQueryReal.cs` | 141 |
| `Salt` | `NavTile` | `uint Salt` | `YamaEngine/AI/NavigationSystem.cs` | 180 |
| `SaltBits` | `NavMeshPolyRef` | `const int SaltBits = 12` | `YamaEngine/AI/NavMeshQueryReal.cs` | 48 |
| `SaltMask` | `NavMeshPolyRef` | `const ulong SaltMask = (1UL << SaltBits) - 1UL` | `YamaEngine/AI/NavMeshQueryReal.cs` | 52 |
| `Sample` | `InfluenceMap` | `float Sample(Vector3 world)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 486 |
| `SampleAt` | `PathUtils` | `static Vector3 SampleAt(List<Vector3> path, float t)` | `YamaEngine/AI/PathfindingSystem.cs` | 1246 |
| `SampleCount` | `EQSTest_Multiple` | `int SampleCount` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 677 |
| `SampleDensity` | `SmoothMethod` | `float SampleDensity` | `YamaEngine/AI/PathSmoother.cs` | 365 |
| `SampleDirection` | `FlowField` | `Vector2 SampleDirection(Vector3 world)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 293 |
| `SampleHeight` | `GeneratedNavMesh` | `float? SampleHeight(float x, float z)` | `YamaEngine/AI/NavMeshGenerator.cs` | 267 |
| `SamplingDistance` | `EQSGenerator_AlongPath` | `float SamplingDistance` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 314 |
| `SamplingStrategy` | `EQSTest_Multiple` | `EQSMultipleSampling SamplingStrategy` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 678 |
| `Satisfies` | `WorldState` | `bool Satisfies(WorldState other)` | `YamaEngine/AI/GOAPPlanner.cs` | 87 |
| `Save` | `BehaviorTree` | `Dictionary<string, object> Save()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1613 |
| `Scale` | `FormationTemplate` | `float Scale = 1f` | `YamaEngine/AI/FormationSystem.cs` | 44 |
| `Score` | `Consideration` | `float Score(UtilityAIContext ctx)` | `YamaEngine/AI/UtilityAISystem.cs` | 130 |
| `ScorePosition` | `SwarmTacticalAnalyzer` | `float ScorePosition(Vector3 pos)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 542 |
| `SearchDuration` | `AIAction_Search` | `float SearchDuration` | `YamaEngine/AI/AIControllerSystem.cs` | 384 |
| `SearchRadius` | `AIAction_Search` | `float SearchRadius` | `YamaEngine/AI/AIControllerSystem.cs` | 385 |
| `SearchRadius` | `BTTask_UseSmartObject` | `float SearchRadius = 50f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1376 |
| `SecretKey` | `LLMConfig` | `string SecretKey = "";        // 文心等需要 secret 换 access_token` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 63 |
| `SeekBehavior` | `SeekBehavior` | `SeekBehavior(Vector3 target)` | `YamaEngine/AI/SteeringSystem.cs` | 158 |
| `SeekInterestWeight` | `SwarmTacticalAnalyzer` | `float SeekInterestWeight = 1f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 534 |
| `SeekWeight` | `BoidFlock` | `float SeekWeight = 0.5f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 55 |
| `SeekWeight` | `SteeringBehaviorsConfig` | `float SeekWeight = 1f` | `YamaEngine/AI/SteeringSystem.cs` | 108 |
| `SeenCount` | `MemoryEntry` | `int SeenCount` | `YamaEngine/AI/PerceptionSystem.cs` | 851 |
| `SegmentCount` | `ZonePath` | `int SegmentCount` | `YamaEngine/AI/ZoneGraphSystem.cs` | 970 |
| `SelectedKeyName` | `BlackboardKeySelector` | `string SelectedKeyName` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 125 |
| `Selector` | `BTBuilder` | `BTBuilder Selector()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1030 |
| `Selector` | `BehaviorTreeBuilder` | `BehaviorTreeBuilder Selector(string name = "Selector")` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 7 |
| `SelectorNode` | `SelectorNode` | `SelectorNode(string n)` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 113 |
| `SendAsync` | `LLMProviderBase` | `static async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, LLMConfig cfg, CancellationToken ct)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 339 |
| `SendMessageTask` | `SendMessageTask` | `SendMessageTask()` | `YamaEngine/AI/StateTreeSystem.cs` | 699 |
| `SendRequest` | `AIMessage` | `void SendRequest(AITeamId teamId, AIMessage message)` | `YamaEngine/AI/AIControllerSystem.cs` | 847 |
| `Sender` | `AIMessage` | `YamaEngine.GameFramework.Actor? Sender` | `YamaEngine/AI/AIControllerSystem.cs` | 806 |
| `Sender` | `AIPerceptionEvent` | `AIPerceptionComponent Sender` | `YamaEngine/AI/AIPerceptionSystem.cs` | 143 |
| `SenseFlags` | `PerceptionStimulus` | `PerceptionSenseFlags SenseFlags` | `YamaEngine/AI/PerceptionSystem.cs` | 74 |
| `SenseName` | `AISense` | `string SenseName` | `YamaEngine/AI/AIPerceptionSystem.cs` | 216 |
| `SenseType` | `AISense` | `AISenseType SenseType` | `YamaEngine/AI/AIPerceptionSystem.cs` | 215 |
| `SenseType` | `AIStimulus` | `AISenseType SenseType` | `YamaEngine/AI/AIPerceptionSystem.cs` | 95 |
| `SenseType` | `PerceptionSense` | `PerceptionSenseFlags SenseType` | `YamaEngine/AI/PerceptionSystem.cs` | 218 |
| `SensedBy` | `PerceptionTarget` | `PerceptionSenseFlags SensedBy` | `YamaEngine/AI/PerceptionSystem.cs` | 116 |
| `Senses` | `AIPerceptionComponent` | `List<AISense> Senses` | `YamaEngine/AI/AIPerceptionSystem.cs` | 713 |
| `Sensitivity` | `AISenseConfig` | `float Sensitivity` | `YamaEngine/AI/AIPerceptionSystem.cs` | 167 |
| `SeparationRadius` | `Boid` | `float SeparationRadius = 2f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 36 |
| `SeparationStrength` | `AdvancedCrowdManager` | `float SeparationStrength = 3.0f` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1634 |
| `SeparationWeight` | `BoidFlock` | `float SeparationWeight = 1.5f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 49 |
| `SeparationWeight` | `NavCrowd` | `float SeparationWeight` | `YamaEngine/AI/NavigationMeshSystem.cs` | 528 |
| `SeparationWeight` | `SteeringBehaviorsConfig` | `float SeparationWeight = 1.5f` | `YamaEngine/AI/SteeringSystem.cs` | 116 |
| `Sequence` | `BTBuilder` | `BTBuilder Sequence()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1022 |
| `Sequence` | `BehaviorTreeBuilder` | `BehaviorTreeBuilder Sequence(string name = "Sequence")` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 8 |
| `SequenceNode` | `SequenceNode` | `SequenceNode(string n)` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 131 |
| `Serialize` | `Blackboard` | `Dictionary<string, object> Serialize()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 322 |
| `Serialize` | `GOAPState` | `Dictionary<string, object> Serialize()` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 147 |
| `Serialize` | `NavMeshBuildConfig` | `byte[] Serialize(GeneratedNavMesh nav)` | `YamaEngine/AI/NavMeshGenerator.cs` | 1638 |
| `Serialize` | `StateMachine` | `Dictionary<string, object> Serialize()` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 422 |
| `SerializeKeys` | `BTBlackboardDefinition` | `List<Dictionary<string, object?>> SerializeKeys()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 192 |
| `ServiceName` | `BTService` | `string ServiceName` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1154 |
| `Services` | `BTNode` | `List<BTService> Services` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 559 |
| `SetAgent` | `MassEntityManager` | `void SetAgent(int destId, in MassAgent src)` | `YamaEngine/AI/MassCrowdSystem.cs` | 384 |
| `SetAgentCorridor` | `CrowdSimulationSystem` | `void SetAgentCorridor(int agentId, List<Vector3> corridor)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 434 |
| `SetAgentTarget` | `AdvancedCrowdManager` | `void SetAgentTarget(int agentId, Vector3 target)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1681 |
| `SetAgentTarget` | `AdvancedNavigationSystem` | `void SetAgentTarget(int entityId, Vector3 target)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 2027 |
| `SetAgentTarget` | `CrowdManager` | `void SetAgentTarget(int agentId, Vector3 target)` | `YamaEngine/AI/NavigationSystem.cs` | 838 |
| `SetAgentTarget` | `CrowdSimulationSystem` | `void SetAgentTarget(int agentId, Vector3 target)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 417 |
| `SetAgentTarget` | `NavigationSystem` | `void SetAgentTarget(int entityId, Vector3 target)` | `YamaEngine/AI/NavigationSystem.cs` | 1607 |
| `SetAreaCost` | `NavQueryFilter` | `void SetAreaCost(byte areaId, float cost)` | `YamaEngine/AI/NavigationSystem.cs` | 298 |
| `SetBlackboardTask` | `SetBlackboardTask` | `SetBlackboardTask()` | `YamaEngine/AI/StateTreeSystem.cs` | 508 |
| `SetBool` | `Blackboard` | `void SetBool(string key, bool value)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 372 |
| `SetBool` | `WorldState` | `void SetBool(string key, bool v)` | `YamaEngine/AI/GOAPPlanner.cs` | 45 |
| `SetBreakpoint` | `BTDebugger` | `void SetBreakpoint(BTNode node, bool enable)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 2020 |
| `SetCallbacks` | `BehaviorTreeV2` | `void SetCallbacks(` | `YamaEngine/AI/BehaviorTreeV2.cs` | 949 |
| `SetChild` | `BTDecoratorV2` | `void SetChild(BTNodeV2 child)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 178 |
| `SetConfig` | `LLMClient` | `void SetConfig(LLMConfig config)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 924 |
| `SetConnection` | `CompactSpan` | `void SetConnection(int dir, int value)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 391 |
| `SetContext` | `GOAPExecutor` | `void SetContext(GOAPContext context)` | `YamaEngine/AI/GOAPPlanner.cs` | 497 |
| `SetContext` | `UtilityAIBrain` | `void SetContext(UtilityAIContext context)` | `YamaEngine/AI/UtilityAISystem.cs` | 391 |
| `SetCost` | `GridGraph` | `void SetCost(int x, int z, float cost)` | `YamaEngine/AI/PathfindingSystem.cs` | 908 |
| `SetDefaults` | `RVOSimulator` | `void SetDefaults(float agentRadius, float maxSpeed, float timeHorizon)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 724 |
| `SetDirection` | `ZoneGraphBuilder` | `void SetDirection(int laneId, ZoneLaneDirection direction)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1854 |
| `SetDynamicValue` | `Blackboard` | `void SetDynamicValue(string name, object? value)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 251 |
| `SetEntityId` | `Blackboard` | `void SetEntityId(string key, int value)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 428 |
| `SetField` | `FlowFieldFollowBehavior` | `void SetField(Vector3[,] field, int w, int h, Vector3 origin, float cellSize)` | `YamaEngine/AI/SteeringSystem.cs` | 530 |
| `SetFloat` | `Blackboard` | `void SetFloat(string key, float value)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 400 |
| `SetFloat` | `WorldState` | `void SetFloat(string key, float v)` | `YamaEngine/AI/GOAPPlanner.cs` | 55 |
| `SetFocalPoint` | `MassCrowdSystem` | `void SetFocalPoint(Vector3 p)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1557 |
| `SetFormation` | `LeaderAgent` | `void SetFormation(FormationType type, int memberCount)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1203 |
| `SetFormationScale` | `FormationSystem` | `void SetFormationScale(int formationId, float scale)` | `YamaEngine/AI/FormationSystem.cs` | 635 |
| `SetGraph` | `PathfindingSystem` | `void SetGraph(IPathGraph graph)` | `YamaEngine/AI/PathfindingSystem.cs` | 1089 |
| `SetGraph` | `ZoneGraphSystem` | `void SetGraph(ZoneGraphData graph)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1230 |
| `SetInitial` | `StateMachineBuilder` | `StateMachineBuilder<T> SetInitial(string stateName)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 682 |
| `SetInt` | `Blackboard` | `void SetInt(string key, int value)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 386 |
| `SetInt` | `WorldState` | `void SetInt(string key, int v)` | `YamaEngine/AI/GOAPPlanner.cs` | 50 |
| `SetItems` | `EQSResult` | `void SetItems(List<EQSQueryItem> rawItems)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 119 |
| `SetLeader` | `FormationSystem` | `void SetLeader(int formationId, int leaderAgentId, Vector3 leaderPos, float leaderRot)` | `YamaEngine/AI/FormationSystem.cs` | 549 |
| `SetLeader` | `MassFormationManager` | `void SetLeader(MassGroup group, int agentId)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1101 |
| `SetLeader` | `NavCrowd` | `void SetLeader(NavAgent leader, float followDistance = 3f)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 592 |
| `SetLogAndTimings` | `NavMeshBakeResult` | `void SetLogAndTimings(RcContext ctx)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 2237 |
| `SetMemory` | `GOAPContext` | `void SetMemory(string key, object value)` | `YamaEngine/AI/GOAPPlanner.cs` | 248 |
| `SetMemory` | `UtilityAIContext` | `void SetMemory(string key, object value)` | `YamaEngine/AI/UtilityAISystem.cs` | 349 |
| `SetObstacle` | `FlowField` | `void SetObstacle(int x, int y, float cost = 1e6f)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 221 |
| `SetPath` | `MassEntityManager` | `void SetPath(int agentId, List<Vector3>? path)` | `YamaEngine/AI/MassCrowdSystem.cs` | 410 |
| `SetPath` | `PathCorridor` | `void SetPath(List<int> polys, GeneratedNavMesh nav, Vector3 start, Vector3 end)` | `YamaEngine/AI/PathSmoother.cs` | 235 |
| `SetPath` | `PathFollowing` | `void SetPath(List<Vector3> newPath)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 2033 |
| `SetPatrolLoop` | `MassEntityManager` | `void SetPatrolLoop(int agentId, List<Vector3> loop)` | `YamaEngine/AI/MassCrowdSystem.cs` | 422 |
| `SetPoints` | `NavPath` | `void SetPoints(List<Vector3> points)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 259 |
| `SetQuerier` | `EQSContext` | `void SetQuerier(YamaEngine.GameFramework.Actor querier)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 90 |
| `SetRoot` | `BehaviorTreeV2` | `void SetRoot(BTNodeV2 root)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 931 |
| `SetSceneInput` | `DynamicNavMesh` | `void SetSceneInput(Vector3[] vertices, int[] indices)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1443 |
| `SetSlotState` | `SmartObjectDatabase` | `void SetSlotState(SlotRef slotRef, SmartObjectSlotState state)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 429 |
| `SetSpeedLimit` | `ZoneGraphBuilder` | `void SetSpeedLimit(int laneId, float speedLimit)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1847 |
| `SetString` | `Blackboard` | `void SetString(string key, string value)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 435 |
| `SetString` | `WorldState` | `void SetString(string key, string v)` | `YamaEngine/AI/GOAPPlanner.cs` | 60 |
| `SetSubStateMachine` | `HierarchicalStateMachine` | `StateMachine<T>? SetSubStateMachine(string parentStateName,` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 560 |
| `SetSystem` | `LLMConversation` | `void SetSystem(string systemPrompt)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 147 |
| `SetTimestamp` | `AIStimulus` | `void SetTimestamp(float currentTime)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 125 |
| `SetTransformProviders` | `EnhancedPerceptionComponent` | `void SetTransformProviders(Func<Vector3> getPos, Func<Vector3> getFwd)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 685 |
| `SetValue` | `Blackboard` | `void SetValue(int index, object? value)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 230 |
| `SetValue` | `Blackboard` | `void SetValue(string name, object? value)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 245 |
| `SetValue` | `BlackboardComponent` | `void SetValue(string keyName, object value)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 507 |
| `SetValue` | `BlackboardEntry` | `void SetValue(object? v)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 77 |
| `SetValue` | `BlackboardKeySelector` | `void SetValue(Blackboard bb, T value)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 135 |
| `SetValue` | `GOAPState` | `void SetValue(string key, object value)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 85 |
| `SetVar` | `UtilityAIContext` | `void SetVar(string key, float v)` | `YamaEngine/AI/UtilityAISystem.cs` | 344 |
| `SetVariable` | `UtilityAIManager` | `void SetVariable(int agentId, string key, float value)` | `YamaEngine/AI/UtilityAISystem.cs` | 698 |
| `SetVector3` | `Blackboard` | `void SetVector3(string key, Vector3 value)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 414 |
| `SetWaiting` | `PathFollowing` | `void SetWaiting(bool wait)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 2040 |
| `SetWalkable` | `GridGraph` | `void SetWalkable(int x, int z, bool walkable)` | `YamaEngine/AI/PathfindingSystem.cs` | 903 |
| `SetZoneId` | `ZoneGraphBuilder` | `void SetZoneId(int laneId, int zoneId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1861 |
| `Settings` | `NavMeshBuildConfig` | `NavMeshBuildSettings Settings` | `YamaEngine/AI/NavMeshGenerator.cs` | 445 |
| `Shape` | `SwarmFormation` | `SwarmFormationShape Shape = SwarmFormationShape.Circle` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 356 |
| `ShapeCells` | `ZoneSpatialHash` | `Dictionary<(int cx, int cz), List<int>> ShapeCells` | `YamaEngine/AI/ZoneGraphSystem.cs` | 533 |
| `ShapeCount` | `ZoneGraphData` | `int ShapeCount` | `YamaEngine/AI/ZoneGraphSystem.cs` | 710 |
| `ShapeId` | `ZoneShape` | `int ShapeId` | `YamaEngine/AI/ZoneGraphSystem.cs` | 432 |
| `Shapes` | `ZoneGraphBuilder` | `List<ZoneShape> Shapes` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1761 |
| `Shapes` | `ZoneGraphData` | `Dictionary<int, ZoneShape> Shapes` | `YamaEngine/AI/ZoneGraphSystem.cs` | 691 |
| `ShareMinIntensity` | `AITeamPerception` | `float ShareMinIntensity` | `YamaEngine/AI/AIPerceptionSystem.cs` | 943 |
| `SharePerception` | `AITeamPerception` | `void SharePerception()` | `YamaEngine/AI/AIPerceptionSystem.cs` | 965 |
| `ShouldDefend` | `TacticalReport` | `bool ShouldDefend` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 513 |
| `ShouldEngage` | `TacticalReport` | `bool ShouldEngage` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 510 |
| `ShouldFlank` | `EngagementDecision` | `bool ShouldFlank` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 190 |
| `ShouldFlank` | `TacticalReport` | `bool ShouldFlank` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 512 |
| `ShouldRetreat` | `EngagementDecision` | `bool ShouldRetreat` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 193 |
| `ShouldRetreat` | `TacticalReport` | `bool ShouldRetreat` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 511 |
| `ShouldStop` | `UtilityAction` | `Func<UtilityAIContext, bool>? ShouldStop` | `YamaEngine/AI/UtilityAISystem.cs` | 192 |
| `ShouldSuppress` | `EngagementDecision` | `bool ShouldSuppress` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 192 |
| `ShouldUpdateThisFrame` | `MassCrowdLifecycle` | `bool ShouldUpdateThisFrame(MassAgent agent, MassCrowdConfig config)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1387 |
| `ShowAgents` | `NavMeshDebug` | `bool ShowAgents` | `YamaEngine/AI/NavigationMeshSystem.cs` | 625 |
| `ShowAreas` | `NavMeshDebug` | `bool ShowAreas` | `YamaEngine/AI/NavigationMeshSystem.cs` | 623 |
| `ShowHearingRange` | `AIPerceptionDebug` | `bool ShowHearingRange` | `YamaEngine/AI/AIPerceptionSystem.cs` | 1015 |
| `ShowLinks` | `NavMeshDebug` | `bool ShowLinks` | `YamaEngine/AI/NavigationMeshSystem.cs` | 627 |
| `ShowObstacles` | `NavMeshDebug` | `bool ShowObstacles` | `YamaEngine/AI/NavigationMeshSystem.cs` | 626 |
| `ShowPaths` | `NavMeshDebug` | `bool ShowPaths` | `YamaEngine/AI/NavigationMeshSystem.cs` | 624 |
| `ShowPerceptionLines` | `AIPerceptionDebug` | `bool ShowPerceptionLines` | `YamaEngine/AI/AIPerceptionSystem.cs` | 1016 |
| `ShowPolyBorders` | `NavMeshDebug` | `bool ShowPolyBorders` | `YamaEngine/AI/NavigationMeshSystem.cs` | 628 |
| `ShowSightCone` | `AIPerceptionDebug` | `bool ShowSightCone` | `YamaEngine/AI/AIPerceptionSystem.cs` | 1014 |
| `ShowStimulusPositions` | `AIPerceptionDebug` | `bool ShowStimulusPositions` | `YamaEngine/AI/AIPerceptionSystem.cs` | 1017 |
| `Side` | `FlankingRoute` | `FlankingSide Side` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 572 |
| `SideWhiskerAngle` | `WallAvoidanceBehavior` | `float SideWhiskerAngle = 0.7f; // 弧度` | `YamaEngine/AI/SteeringSystem.cs` | 370 |
| `SightConfig` | `AIPerceptionConfig` | `AISenseConfig SightConfig` | `YamaEngine/AI/AIPerceptionSystem.cs` | 180 |
| `SightRange` | `AISense_Sight` | `float SightRange` | `YamaEngine/AI/AIPerceptionSystem.cs` | 247 |
| `SightStrength` | `PerceptionFilter` | `float SightStrength(Vector3 ownerPos, Vector3 ownerForward, float fovRad, float range,` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 201 |
| `SimplifyCollinear` | `PathUtils` | `static List<Vector3> SimplifyCollinear(List<Vector3> path)` | `YamaEngine/AI/PathfindingSystem.cs` | 1201 |
| `SitDownTime` | `SitInteraction` | `float SitDownTime = 0.6f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1062 |
| `SitDuration` | `SitInteraction` | `float SitDuration = 5f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1064 |
| `SitInteraction` | `BTTask_UseSmartObject` | `ISmartObjectInteraction Interaction = new SitInteraction()` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1388 |
| `Size` | `BTVisualNode` | `Vector2 Size` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1944 |
| `Slot` | `MassAgent` | `readonly int Slot` | `YamaEngine/AI/MassCrowdSystem.cs` | 103 |
| `Slot` | `SmartObjectQueryResult` | `readonly SlotRef Slot` | `YamaEngine/AI/SmartObjectsSystem.cs` | 298 |
| `Slot` | `SwarmAgent` | `SwarmFormationSlot? Slot` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 602 |
| `SlotIndex` | `FormationSlot` | `int SlotIndex` | `YamaEngine/AI/CrowdSimulationReal.cs` | 853 |
| `SlotIndex` | `SlotRef` | `readonly int SlotIndex` | `YamaEngine/AI/SmartObjectsSystem.cs` | 118 |
| `SlotRef` | `SlotRef` | `SlotRef(int objectId, int slotIndex)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 120 |
| `SlotWeight` | `FollowerAgent` | `float SlotWeight` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1249 |
| `SlotWorldPosition` | `SwarmFormation` | `Vector3 SlotWorldPosition(int slot, Vector3 leaderPos, Vector3 leaderForward)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 415 |
| `Slots` | `Formation` | `List<FormationSlot> Slots` | `YamaEngine/AI/CrowdSimulationReal.cs` | 888 |
| `SlowRadius` | `ArrivalBehavior` | `float SlowRadius = 3f` | `YamaEngine/AI/SteeringSystem.cs` | 175 |
| `SlowdownRadius` | `PathFollowing` | `float SlowdownRadius` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1981 |
| `SmartObjectDatabase` | `SmartObjectDatabase` | `SmartObjectDatabase(float cellSize = 16f)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 356 |
| `SmartObjectDebugSlot` | `SmartObjectDebugSlot` | `SmartObjectDebugSlot(Vector3 position, Vector3 forward, SmartObjectSlotState state,` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1515 |
| `SmartObjectQueryResult` | `SmartObjectQueryResult` | `SmartObjectQueryResult(SlotRef slot, int objectId, Vector3 worldPosition, float distance)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 306 |
| `SmartObjectsSystem` | `SmartObjectsSystem` | `SmartObjectsSystem() : this(cellSize: 16f)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 793 |
| `SmartObjectsSystem` | `SmartObjectsSystem` | `SmartObjectsSystem(float cellSize)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 796 |
| `SmellIntensity` | `PerceptionStimulus` | `float SmellIntensity = 0f` | `YamaEngine/AI/PerceptionSystem.cs` | 80 |
| `SmellSense` | `SmellSense` | `SmellSense()` | `YamaEngine/AI/PerceptionSystem.cs` | 374 |
| `Smooth` | `FunnelPortal` | `List<Vector3> Smooth(Vector3 start, Vector3 end)` | `YamaEngine/AI/PathSmoother.cs` | 74 |
| `Smooth` | `SmoothMethod` | `List<Vector3> Smooth(List<Vector3> path)` | `YamaEngine/AI/PathSmoother.cs` | 370 |
| `SmoothBezier` | `PathOptimizer` | `List<Vector3> SmoothBezier(List<Vector3> path, int subdivisions = 4)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1781 |
| `SmoothCatmullRom` | `PathOptimizer` | `List<Vector3> SmoothCatmullRom(List<Vector3> path, int subdivisions = 4)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1821 |
| `SmoothPath` | `PathSmoother` | `static List<Vector3> SmoothPath(NavMeshData navData, List<int> polyPath,` | `YamaEngine/AI/NavigationSystem.cs` | 569 |
| `Snapshots` | `StateTreeDebugger` | `IReadOnlyList<StateTreeDebugSnapshot> Snapshots` | `YamaEngine/AI/StateTreeSystem.cs` | 1937 |
| `Solve` | `ORCASolver` | `Vector3 Solve(CrowdAgent agent, List<CrowdAgent> neighbors, List<CrowdObstacle> obstacles, float dt)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 136 |
| `SolveLinearProgram` | `RVOSimulator` | `Vector2 SolveLinearProgram(List<ORCAPlane> constraints, Vector2 preferredVelocity, float maxSpeed)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 493 |
| `SortMode` | `BTTask_UseSmartObject` | `SmartObjectQuerySortMode SortMode = SmartObjectQuerySortMode.Nearest` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1382 |
| `SortMode` | `SmartObjectSlotQuery` | `SmartObjectQuerySortMode SortMode = SmartObjectQuerySortMode.Nearest` | `YamaEngine/AI/SmartObjectsSystem.cs` | 285 |
| `SortTransitions` | `StateTreeState` | `void SortTransitions()` | `YamaEngine/AI/StateTreeSystem.cs` | 1240 |
| `Source` | `AIStimulus` | `YamaEngine.GameFramework.Actor Source` | `YamaEngine/AI/AIPerceptionSystem.cs` | 87 |
| `SourceBoundsMax` | `BakedNavMeshData` | `Vector3 SourceBoundsMax` | `YamaEngine/AI/NavMeshBaker.cs` | 638 |
| `SourceBoundsMin` | `BakedNavMeshData` | `Vector3 SourceBoundsMin` | `YamaEngine/AI/NavMeshBaker.cs` | 637 |
| `SourceId` | `PerceptionEvent` | `int SourceId` | `YamaEngine/AI/PerceptionSystem.cs` | 99 |
| `SourceTriangleCount` | `BakedNavMeshData` | `int SourceTriangleCount` | `YamaEngine/AI/NavMeshBaker.cs` | 642 |
| `Spacing` | `Formation` | `float Spacing` | `YamaEngine/AI/CrowdSimulationReal.cs` | 889 |
| `Spacing` | `FormationTemplate` | `float Spacing = 1.5f` | `YamaEngine/AI/FormationSystem.cs` | 40 |
| `Spacing` | `MassGroup` | `float Spacing = 1.5f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1051 |
| `Spacing` | `SwarmFormation` | `float Spacing = 2.5f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 357 |
| `SpanCount` | `BakerCompactHeightfield` | `int SpanCount` | `YamaEngine/AI/NavMeshBaker.cs` | 241 |
| `SpanCount` | `CompactHeightfield` | `int SpanCount` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 134 |
| `SpanCount` | `RcCompactHeightfield` | `int SpanCount` | `YamaEngine/AI/NavMeshBakingReal.cs` | 317 |
| `SpanCount` | `VoxelHeightfield` | `int SpanCount` | `YamaEngine/AI/NavMeshBaker.cs` | 204 |
| `Spans` | `BakerCompactHeightfield` | `BakerCompactSpan[] Spans` | `YamaEngine/AI/NavMeshBaker.cs` | 249 |
| `Spans` | `CompactHeightfield` | `CompactSpan[] Spans` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 132 |
| `Spans` | `Heightfield` | `VoxelSpan?[] Spans` | `YamaEngine/AI/NavMeshGenerator.cs` | 99 |
| `Spans` | `RcCompactHeightfield` | `List<CompactSpan> Spans = new List<CompactSpan>()` | `YamaEngine/AI/NavMeshBakingReal.cs` | 311 |
| `Spans` | `RcHeightfield` | `List<Span> Spans = new List<Span>()` | `YamaEngine/AI/NavMeshBakingReal.cs` | 248 |
| `Spans` | `VoxelHeightfield` | `VoxelSpan?[] Spans` | `YamaEngine/AI/NavMeshBaker.cs` | 145 |
| `SpansList` | `RcHeightfield` | `int[] SpansList` | `YamaEngine/AI/NavMeshBakingReal.cs` | 246 |
| `SpatialCellSize` | `MassCrowdConfig` | `float SpatialCellSize = 4f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1445 |
| `SpatialHash` | `MassBehaviorContext` | `SpatialHashGrid SpatialHash = null!` | `YamaEngine/AI/MassCrowdSystem.cs` | 474 |
| `SpatialHash` | `MassCrowdSystem` | `SpatialHashGrid SpatialHash` | `YamaEngine/AI/MassCrowdSystem.cs` | 1502 |
| `SpatialHash` | `ZoneGraphData` | `ZoneSpatialHash SpatialHash` | `YamaEngine/AI/ZoneGraphSystem.cs` | 693 |
| `SpatialQuery` | `VisualSense` | `Func<Vector3, float, List<PerceptionStimulus>>? SpatialQuery` | `YamaEngine/AI/PerceptionSystem.cs` | 241 |
| `SpatialReasoningSystem` | `SpatialReasoningSystem` | `SpatialReasoningSystem(ISpatialQuery spatial, int threatFieldW = 50, int threatFieldH = 50,` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 673 |
| `Spawn` | `BTBuilder` | `BTBuilder Spawn(out BTNodeV2 node)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1155 |
| `SpawnAt` | `MassCrowdSpawner` | `List<int> SpawnAt(Vector3 center, int count, MassAgentState state = MassAgentState.Active, float radius = 5f)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1231 |
| `SpawnFunc` | `BTTask_SpawnActor` | `Func<BTNodeContext, YamaEngine.GameFramework.Actor?>? SpawnFunc` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1502 |
| `SpawnLocationKey` | `BTTask_SpawnActor` | `string SpawnLocationKey` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1501 |
| `SpawnOnLane` | `MassCrowdSpawner` | `List<int> SpawnOnLane(int laneId, int count)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1257 |
| `Spawner` | `MassCrowdSystem` | `MassCrowdSpawner Spawner` | `YamaEngine/AI/MassCrowdSystem.cs` | 1508 |
| `SpeakingStyle` | `NPCPersona` | `string SpeakingStyle = "口语化"` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1154 |
| `Speed` | `BTTask_MoveTo` | `float Speed` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1265 |
| `Speed` | `CrowdAgent` | `float Speed` | `YamaEngine/AI/NavigationSystem.cs` | 763 |
| `Speed` | `LeaderAgent` | `float Speed` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1171 |
| `SpeedLimit` | `ZoneLane` | `float SpeedLimit` | `YamaEngine/AI/ZoneGraphSystem.cs` | 189 |
| `SphereRange` | `EnhancedSightSense` | `float SphereRange = 50f;    // 近距全向感知` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 258 |
| `SplinePoints` | `ZoneLane` | `List<Vector3> SplinePoints` | `YamaEngine/AI/ZoneGraphSystem.cs` | 175 |
| `SplitByDistance` | `PathOptimizationUtils` | `static List<List<Vector3>> SplitByDistance(List<Vector3> path, float segmentLen)` | `YamaEngine/AI/PathSmoother.cs` | 652 |
| `Sqrt` | `RcMath` | `static float Sqrt(float v)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 40 |
| `StageTimings` | `NavMeshBakeResult` | `Dictionary<string, long> StageTimings` | `YamaEngine/AI/NavMeshBakingReal.cs` | 2235 |
| `StageTimings` | `RcContext` | `Dictionary<string, long> StageTimings` | `YamaEngine/AI/NavMeshBakingReal.cs` | 98 |
| `Stance` | `CoverPoint` | `CoverStance Stance` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 76 |
| `StandUpTime` | `SitInteraction` | `float StandUpTime = 0.5f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1066 |
| `Start` | `HierarchicalStateMachine` | `void Start(T context)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 580 |
| `Start` | `NavDrawLink` | `Vector3 Start` | `YamaEngine/AI/NavMeshQueryReal.cs` | 371 |
| `Start` | `NavLink` | `Vector3 Start` | `YamaEngine/AI/NavigationSystem.cs` | 52 |
| `Start` | `NavMeshLink` | `Vector3 Start` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 399 |
| `Start` | `ParallelStateMachine` | `void Start(T context)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 475 |
| `Start` | `StateMachine` | `void Start(T context)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 285 |
| `Start` | `StateTreeHandle` | `void Start()` | `YamaEngine/AI/StateTreeSystem.cs` | 160 |
| `Start` | `StateTreeInstance` | `void Start()` | `YamaEngine/AI/StateTreeSystem.cs` | 1439 |
| `Start` | `ZoneLane` | `Vector3 Start` | `YamaEngine/AI/ZoneGraphSystem.cs` | 177 |
| `StartBehaviorTree` | `AIController` | `void StartBehaviorTree()` | `YamaEngine/AI/AIControllerSystem.cs` | 1174 |
| `StartRunning` | `BTNodeV2` | `void StartRunning(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 145 |
| `StartService` | `BTService` | `virtual void StartService(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1159 |
| `StartService` | `BTService_Custom` | `override void StartService(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1226 |
| `StartTimer` | `RcContext` | `void StartTimer(string stage)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 114 |
| `State` | `GOAPExecutor` | `GOAPExecState State` | `YamaEngine/AI/GOAPPlanner.cs` | 460 |
| `State` | `GOAPNode` | `WorldState State` | `YamaEngine/AI/GOAPPlanner.cs` | 266 |
| `State` | `GOAPPlanner` | `GOAPState State` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 638 |
| `State` | `MassAgent` | `MassAgentState State` | `YamaEngine/AI/MassCrowdSystem.cs` | 137 |
| `State` | `NavPath` | `NavPathState State` | `YamaEngine/AI/NavigationMeshSystem.cs` | 242 |
| `State` | `PathResult` | `PathState State` | `YamaEngine/AI/PathfindingSystem.cs` | 60 |
| `State` | `PerceptionTarget` | `PerceptionState State` | `YamaEngine/AI/PerceptionSystem.cs` | 115 |
| `State` | `SmartObjectDebugSlot` | `readonly SmartObjectSlotState State` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1509 |
| `State` | `SmartObjectSlot` | `SmartObjectSlotState State = SmartObjectSlotState.Free` | `YamaEngine/AI/SmartObjectsSystem.cs` | 179 |
| `State` | `State` | `State()` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 124 |
| `State` | `State` | `State(string name)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 126 |
| `State` | `StateMachineBuilder` | `StateMachineBuilder<T> State(string name, Action<State<T>?>? configure = null)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 694 |
| `StateData` | `StateTreeContext` | `StateTreeStateData StateData` | `YamaEngine/AI/StateTreeSystem.cs` | 1338 |
| `StateMachine` | `StateMachine` | `StateMachine()` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 223 |
| `StateName` | `AIState` | `string StateName` | `YamaEngine/AI/AIControllerSystem.cs` | 60 |
| `StateName` | `State` | `string StateName` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 96 |
| `StateName` | `StateTreeDebugSnapshot` | `string StateName = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 2023 |
| `StateTreeContext` | `StateTreeContext` | `StateTreeContext(int entityId, Blackboard blackboard)` | `YamaEngine/AI/StateTreeSystem.cs` | 1344 |
| `StateTreeHandle` | `StateTreeHandle` | `StateTreeHandle(int entityId, StateTreeInstance instance)` | `YamaEngine/AI/StateTreeSystem.cs` | 142 |
| `StateTreeInstance` | `StateTreeInstance` | `StateTreeInstance(StateTreeAsset? asset, Blackboard blackboard)` | `YamaEngine/AI/StateTreeSystem.cs` | 1406 |
| `StateType` | `AIState` | `AIStateType StateType` | `YamaEngine/AI/AIControllerSystem.cs` | 59 |
| `States` | `MassAgentChunk` | `readonly MassAgentState[] States = new MassAgentState[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 190 |
| `Status` | `BTNodeV2` | `BTNodeStatus Status` | `YamaEngine/AI/BehaviorTreeV2.cs` | 120 |
| `Status` | `StateTreeDebugSnapshot` | `EStateTreeRunStatus Status` | `YamaEngine/AI/StateTreeSystem.cs` | 2026 |
| `Status` | `StateTreeInstance` | `EStateTreeRunStatus Status = EStateTreeRunStatus.Uninitialized` | `YamaEngine/AI/StateTreeSystem.cs` | 1384 |
| `SteerTowards` | `MassBehaviorBase` | `static Vector3 SteerTowards(Vector3 currentForward, Vector3 desiredDir, float maxTurnRate, float dt)` | `YamaEngine/AI/MassCrowdSystem.cs` | 501 |
| `SteerTowards` | `MassBehaviorBaseStatic` | `static Vector3 SteerTowards(Vector3 currentForward, Vector3 desiredDir, float maxTurnRate, float dt)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1784 |
| `SteerTowardsStatic` | `MassBehaviorBase` | `static Vector3 SteerTowardsStatic(Vector3 currentForward, Vector3 desiredDir, float maxTurnRate, float dt)` | `YamaEngine/AI/MassCrowdSystem.cs` | 508 |
| `SteeringAgent` | `SteeringAgent` | `SteeringAgent(int id)` | `YamaEngine/AI/SteeringSystem.cs` | 57 |
| `SteeringForce` | `SteeringAgent` | `Vector3 SteeringForce` | `YamaEngine/AI/SteeringSystem.cs` | 53 |
| `SteeringSystem` | `SteeringSystem` | `SteeringSystem()` | `YamaEngine/AI/SteeringSystem.cs` | 620 |
| `SteeringWall` | `SteeringWall` | `SteeringWall()` | `YamaEngine/AI/SteeringSystem.cs` | 99 |
| `Step` | `RVOSimulator` | `void Step(float dt)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 668 |
| `Step` | `ResponseCurve` | `static ResponseCurve Step(float threshold = 0.5f)` | `YamaEngine/AI/UtilityAISystem.cs` | 72 |
| `StepHeight` | `NavAgentProperties` | `float StepHeight` | `YamaEngine/AI/NavigationMeshSystem.cs` | 338 |
| `Stimulus` | `AIPerceptionEvent` | `AIStimulus Stimulus` | `YamaEngine/AI/AIPerceptionSystem.cs` | 142 |
| `Stimulus` | `PerceptionTarget` | `PerceptionStimulus Stimulus` | `YamaEngine/AI/PerceptionSystem.cs` | 114 |
| `StimulusCount` | `PerceptionSystem` | `int StimulusCount` | `YamaEngine/AI/PerceptionSystem.cs` | 673 |
| `Stop` | `HierarchicalStateMachine` | `void Stop()` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 591 |
| `Stop` | `NavAgent` | `void Stop()` | `YamaEngine/AI/NavigationMeshSystem.cs` | 421 |
| `Stop` | `ParallelStateMachine` | `void Stop(T context)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 483 |
| `Stop` | `StateMachine` | `void Stop(T context)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 295 |
| `Stop` | `StateTreeHandle` | `void Stop()` | `YamaEngine/AI/StateTreeSystem.cs` | 163 |
| `Stop` | `StateTreeInstance` | `void Stop()` | `YamaEngine/AI/StateTreeSystem.cs` | 1454 |
| `Stop` | `UtilityAIBrain` | `void Stop()` | `YamaEngine/AI/UtilityAISystem.cs` | 485 |
| `StopBehaviorTree` | `AIController` | `void StopBehaviorTree()` | `YamaEngine/AI/AIControllerSystem.cs` | 1183 |
| `StopMovement` | `AIController` | `void StopMovement()` | `YamaEngine/AI/AIControllerSystem.cs` | 1212 |
| `StopRadius` | `ArrivalBehavior` | `float StopRadius = 0.2f` | `YamaEngine/AI/SteeringSystem.cs` | 176 |
| `StopRunning` | `BTNodeV2` | `void StopRunning(BTContext context)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 148 |
| `StopService` | `BTService` | `virtual void StopService(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1162 |
| `StopService` | `BTService_Custom` | `override void StopService(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1227 |
| `StopTimer` | `RcContext` | `void StopTimer(string stage)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 119 |
| `Strategy` | `EngagementDecision` | `EngagementStrategy Strategy` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 186 |
| `Strategy` | `UtilityAIBrain` | `SelectionStrategy Strategy = SelectionStrategy.HighestScore` | `YamaEngine/AI/UtilityAISystem.cs` | 371 |
| `StreamChatAsync` | `AnthropicProvider` | `override async Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 547 |
| `StreamChatAsync` | `ErnieProvider` | `override async Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 871 |
| `StreamChatAsync` | `LLMClient` | `async Task StreamChatAsync(LLMConversation conv, Action<string> onToken, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 997 |
| `StreamChatAsync` | `LLMProviderBase` | `abstract Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 327 |
| `StreamChatAsync` | `OllamaProvider` | `override async Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 653 |
| `StreamChatAsync` | `OpenAIProvider` | `override async Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 400 |
| `StreamChatAsync` | `QwenProvider` | `override async Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 753 |
| `StreamingRadius` | `AdvancedNavigationSystem` | `int StreamingRadius = 3` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1892 |
| `Strength` | `PerceptionTarget` | `float Strength` | `YamaEngine/AI/PerceptionSystem.cs` | 124 |
| `Strength` | `ShortTermMemoryEntry` | `float Strength` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 446 |
| `Strength` | `SmoothMethod` | `float Strength` | `YamaEngine/AI/PathSmoother.cs` | 357 |
| `StringPull` | `AdvancedPathSmoother` | `static List<Vector3> StringPull(List<(Vector3 left, Vector3 right)> portals)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1260 |
| `StringValue` | `SetBlackboardTask` | `string StringValue = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 500 |
| `SubStateMachine` | `State` | `StateMachine<T>? SubStateMachine` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 122 |
| `SubTreeAsset` | `BTTask_RunBehaviorTree` | `BehaviorTree? SubTreeAsset` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1450 |
| `Success` | `LLMResponse` | `bool Success = true` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 120 |
| `SuccessPolicy` | `BTParallel` | `BTParallelPolicy SuccessPolicy = BTParallelPolicy.All` | `YamaEngine/AI/BehaviorTreeV2.cs` | 306 |
| `SuggestedObjectives` | `TacticalReport` | `List<TacticalObjective> SuggestedObjectives` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 515 |
| `SurfaceHeights` | `Heightfield` | `float[] SurfaceHeights` | `YamaEngine/AI/NavMeshGenerator.cs` | 103 |
| `SurfaceWalkable` | `Heightfield` | `bool[] SurfaceWalkable` | `YamaEngine/AI/NavMeshGenerator.cs` | 105 |
| `Suspend` | `BehaviorTreeInstance` | `void Suspend()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1707 |
| `SuspendAll` | `BehaviorTreeManager` | `void SuspendAll()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1845 |
| `SwarmAgent` | `SwarmAgent` | `SwarmAgent(int id, Vector3 pos)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 606 |
| `SwarmFormationSlot` | `SwarmFormationSlot` | `SwarmFormationSlot(Vector3 offset, int index)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 350 |
| `SwarmTacticalAnalyzer` | `SwarmTacticalAnalyzer` | `SwarmTacticalAnalyzer(ThreatMap threats, InterestMap interests, ExplorationMap explored)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 538 |
| `SwarmTask` | `SwarmTask` | `SwarmTask(SwarmTaskType type, Vector3 pos)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 588 |
| `SwimFilter` | `SwimFilter` | `SwimFilter()` | `YamaEngine/AI/NavMeshQueryReal.cs` | 215 |
| `SwitchKey` | `BTSwitch` | `string SwitchKey` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 863 |
| `SyncFromActor` | `EnhancedPerceptionTarget` | `void SyncFromActor()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 70 |
| `SyncToECS` | `MassCrowdConfig` | `bool SyncToECS = true` | `YamaEngine/AI/MassCrowdSystem.cs` | 1481 |
| `Synced` | `EnhancedPerceptionTarget` | `bool Synced` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 65 |
| `SystemReservedTokens` | `LLMConversation` | `int SystemReservedTokens = 0` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 136 |
| `T` | `BlackboardEntry` | `T? GetValue<T>()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 71 |
| `TacticalAnalyzer` | `TacticalAnalyzer` | `TacticalAnalyzer(ISpatialQuery spatial, CoverSystem cover, ThreatField? threat = null)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 251 |
| `TacticalCommander` | `TacticalCommander` | `TacticalCommander(TacticalAnalyzer analyzer)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 606 |
| `Tactics` | `SwarmCommander` | `SwarmTacticalAnalyzer? Tactics` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 629 |
| `Tag` | `PerceptionEvent` | `string Tag` | `YamaEngine/AI/PerceptionSystem.cs` | 101 |
| `Tag` | `PerceptionStimulus` | `string Tag = ""` | `YamaEngine/AI/PerceptionSystem.cs` | 84 |
| `Tag` | `TagCondition` | `string Tag = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 980 |
| `TagCondition` | `TagCondition` | `TagCondition()` | `YamaEngine/AI/StateTreeSystem.cs` | 988 |
| `Tags` | `SmartObjectComponent` | `SmartObjectTag Tags` | `YamaEngine/AI/SmartObjectsSystem.cs` | 749 |
| `Tags` | `SmartObjectDebugSlot` | `readonly SmartObjectTag Tags` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1511 |
| `Tags` | `SmartObjectEntry` | `SmartObjectTag Tags = SmartObjectTag.None` | `YamaEngine/AI/SmartObjectsSystem.cs` | 243 |
| `Tags` | `SmartObjectRef` | `string[] Tags` | `YamaEngine/AI/GOAPPlanner.cs` | 255 |
| `Tags` | `SmartObjectSlot` | `SmartObjectTag Tags = SmartObjectTag.None` | `YamaEngine/AI/SmartObjectsSystem.cs` | 177 |
| `Tags` | `State` | `HashSet<string> Tags` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 100 |
| `Tags` | `ZoneLane` | `ZoneTag Tags` | `YamaEngine/AI/ZoneGraphSystem.cs` | 187 |
| `Tags` | `ZoneShape` | `ZoneTag Tags` | `YamaEngine/AI/ZoneGraphSystem.cs` | 436 |
| `Target` | `AIMessage` | `YamaEngine.GameFramework.Actor? Target` | `YamaEngine/AI/AIControllerSystem.cs` | 807 |
| `Target` | `AIPerceptionEvent` | `YamaEngine.GameFramework.Actor Target` | `YamaEngine/AI/AIPerceptionSystem.cs` | 141 |
| `Target` | `ArrivalBehavior` | `Vector3 Target` | `YamaEngine/AI/SteeringSystem.cs` | 174 |
| `Target` | `AttentionEntry` | `EnhancedPerceptionTarget Target` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 578 |
| `Target` | `BoidFlock` | `Vector3? Target` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 57 |
| `Target` | `CrowdAgent` | `Vector3 Target` | `YamaEngine/AI/NavigationSystem.cs` | 727 |
| `Target` | `EnhancedStimulus` | `EnhancedPerceptionTarget? Target` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 86 |
| `Target` | `FlankingRoute` | `Vector3 Target` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 571 |
| `Target` | `SeekBehavior` | `Vector3 Target` | `YamaEngine/AI/SteeringSystem.cs` | 157 |
| `TargetActor` | `GOAPAction` | `YamaEngine.GameFramework.Actor? TargetActor` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 180 |
| `TargetAssignments` | `TacticalCommander` | `Dictionary<int, int> TargetAssignments` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 604 |
| `TargetDifficulty` | `GameMasterAI` | `float TargetDifficulty = 0.5f` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1360 |
| `TargetEntityKey` | `DistanceCondition` | `string TargetEntityKey = "TargetEntity"` | `YamaEngine/AI/StateTreeSystem.cs` | 832 |
| `TargetEntityKey` | `HasTargetCondition` | `string TargetEntityKey = "TargetEntity"` | `YamaEngine/AI/StateTreeSystem.cs` | 890 |
| `TargetEntityKey` | `LineOfSightCondition` | `string TargetEntityKey = "TargetEntity"` | `YamaEngine/AI/StateTreeSystem.cs` | 1029 |
| `TargetEntityKey` | `LookAtTask` | `string TargetEntityKey = "TargetEntity"` | `YamaEngine/AI/StateTreeSystem.cs` | 631 |
| `TargetEntityKey` | `MoveToTask` | `string TargetEntityKey = "TargetEntity"` | `YamaEngine/AI/StateTreeSystem.cs` | 243 |
| `TargetEntityKey` | `RotateToTask` | `string TargetEntityKey = "TargetEntity"` | `YamaEngine/AI/StateTreeSystem.cs` | 412 |
| `TargetEntityKey` | `SendMessageTask` | `string TargetEntityKey = "TargetEntity"` | `YamaEngine/AI/StateTreeSystem.cs` | 694 |
| `TargetEntityKey` | `TagCondition` | `string TargetEntityKey = "TargetEntity"` | `YamaEngine/AI/StateTreeSystem.cs` | 983 |
| `TargetId` | `MemoryEntry` | `int TargetId` | `YamaEngine/AI/PerceptionSystem.cs` | 848 |
| `TargetId` | `PerceptionTarget` | `int TargetId` | `YamaEngine/AI/PerceptionSystem.cs` | 113 |
| `TargetId` | `SwarmTask` | `int TargetId = -1` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 587 |
| `TargetId` | `TacticalObjective` | `int? TargetId` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 159 |
| `TargetId` | `ThreatAssessment` | `int TargetId` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 102 |
| `TargetKey` | `BTService_UpdateBlackboard` | `string TargetKey` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1191 |
| `TargetKey` | `BTTask_MoveTo` | `string TargetKey` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1263 |
| `TargetKey` | `BTTask_TurnTo` | `string TargetKey` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1429 |
| `TargetLocationKey` | `DistanceCondition` | `string TargetLocationKey = "TargetLocation"` | `YamaEngine/AI/StateTreeSystem.cs` | 829 |
| `TargetLocationKey` | `LineOfSightCondition` | `string TargetLocationKey = "TargetLocation"` | `YamaEngine/AI/StateTreeSystem.cs` | 1032 |
| `TargetLocationKey` | `LookAtTask` | `string TargetLocationKey = "TargetLocation"` | `YamaEngine/AI/StateTreeSystem.cs` | 628 |
| `TargetLocationKey` | `MoveToTask` | `string TargetLocationKey = "TargetLocation"` | `YamaEngine/AI/StateTreeSystem.cs` | 240 |
| `TargetLocationKey` | `RotateToTask` | `string TargetLocationKey = "TargetLocation"` | `YamaEngine/AI/StateTreeSystem.cs` | 409 |
| `TargetPosition` | `FollowerAgent` | `Vector3 TargetPosition` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1248 |
| `TargetPosition` | `GOAPAction_MoveTo` | `Vector3 TargetPosition` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 219 |
| `TargetPosition` | `MassAgent` | `Vector3 TargetPosition` | `YamaEngine/AI/MassCrowdSystem.cs` | 126 |
| `TargetPosition` | `NavAgent` | `Vector3 TargetPosition` | `YamaEngine/AI/NavigationMeshSystem.cs` | 365 |
| `TargetPosition` | `NavAgentComponent` | `Vector3 TargetPosition` | `YamaEngine/AI/NavigationSystem.cs` | 1278 |
| `TargetPosition` | `TacticalObjective` | `Vector3 TargetPosition` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 158 |
| `TargetPosition` | `ThreatAssessment` | `Vector3 TargetPosition` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 103 |
| `TargetPositions` | `MassAgentChunk` | `readonly Vector3[] TargetPositions = new Vector3[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 176 |
| `TargetState` | `StateTreeTransition` | `string TargetState = ""` | `YamaEngine/AI/StateTreeSystem.cs` | 1159 |
| `TargetTag` | `MemoryEntry` | `string TargetTag` | `YamaEngine/AI/PerceptionSystem.cs` | 853 |
| `TargetTag` | `QuestObjective` | `string TargetTag = ""` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1253 |
| `TargetVisible` | `ConsiderationPresets` | `static Consideration TargetVisible(Func<UtilityAIContext, bool> visibleFn)` | `YamaEngine/AI/UtilityAISystem.cs` | 542 |
| `Task` | `BTBuilder` | `BTBuilder Task(string name, Func<BTContext, BTNodeStatus> task)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1112 |
| `Task` | `BTTask` | `Func<BTContext, BTNodeStatus> Task` | `YamaEngine/AI/BehaviorTreeV2.cs` | 768 |
| `Task` | `SwarmAgent` | `SwarmTask? Task` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 603 |
| `TaskInfos` | `StateTreeDebugSnapshot` | `List<string>? TaskInfos` | `YamaEngine/AI/StateTreeSystem.cs` | 2035 |
| `TeamId` | `AIController` | `AITeamId TeamId` | `YamaEngine/AI/AIControllerSystem.cs` | 951 |
| `TeamId` | `AIPerceptionComponent` | `AITeamId TeamId` | `YamaEngine/AI/AIPerceptionSystem.cs` | 706 |
| `TempHierarchicalWrapper` | `HierarchicalStateMachine` | `TempHierarchicalWrapper(StateMachine<T> machine)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 664 |
| `Temperature` | `LLMConfig` | `float Temperature = 0.7f` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 66 |
| `Template` | `Formation` | `FormationTemplate? Template` | `YamaEngine/AI/CrowdSimulationReal.cs` | 899 |
| `TestName` | `EQSTest` | `string TestName` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 406 |
| `Tests` | `EQSQuery` | `List<EQSTest> Tests` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 738 |
| `Text` | `LLMBehaviorNode` | `string Text = "";       // Task 的描述文本 / Condition 的判断文本` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1039 |
| `ThetaStarPathfinder` | `ThetaStarPathfinder` | `ThetaStarPathfinder(IPathGraph graph)` | `YamaEngine/AI/PathfindingSystem.cs` | 397 |
| `Threat` | `AttentionEntry` | `float Threat` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 579 |
| `Threat` | `LongTermMemoryEntry` | `float Threat` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 492 |
| `ThreatField` | `SpatialReasoningSystem` | `ThreatField? ThreatField` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 666 |
| `ThreatField` | `ThreatField` | `ThreatField(int w, int h, float cellSize, Vector3 origin, ISpatialQuery spatial)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 486 |
| `ThreatLevel` | `AIMemory` | `float ThreatLevel` | `YamaEngine/AI/AIControllerSystem.cs` | 654 |
| `ThreatLevel` | `TacticalPosition` | `float ThreatLevel` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 762 |
| `ThreatMap` | `ThreatMap` | `ThreatMap(int w, int h, float cs, Vector2 o) : base(w, h, cs, o)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 506 |
| `ThreatPosition` | `MassAgent` | `Vector3 ThreatPosition` | `YamaEngine/AI/MassCrowdSystem.cs` | 128 |
| `ThreatPositions` | `MassAgentChunk` | `readonly Vector3[] ThreatPositions = new Vector3[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 178 |
| `ThreatUpdateInterval` | `AIMemory` | `float ThreatUpdateInterval` | `YamaEngine/AI/AIControllerSystem.cs` | 646 |
| `Threats` | `SwarmTacticalAnalyzer` | `ThreatMap Threats` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 528 |
| `Threats` | `TacticalReport` | `List<ThreatAssessment> Threats` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 506 |
| `Threshold` | `HealthCondition` | `float Threshold = 30f` | `YamaEngine/AI/StateTreeSystem.cs` | 925 |
| `Tick` | `BehaviorTreeV2` | `BTNodeStatus Tick(float dt)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 963 |
| `Tick` | `CoverInteraction` | `override BTNodeStatus Tick(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1167 |
| `Tick` | `LookAtTask` | `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 648 |
| `Tick` | `MoveToTask` | `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 274 |
| `Tick` | `PatrolSentryInteraction` | `override BTNodeStatus Tick(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1286 |
| `Tick` | `PlayAnimationStateTask` | `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 601 |
| `Tick` | `RotateToTask` | `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 425 |
| `Tick` | `SendMessageTask` | `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 715 |
| `Tick` | `SetBlackboardTask` | `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 540 |
| `Tick` | `SitInteraction` | `override BTNodeStatus Tick(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1077 |
| `Tick` | `SmartObjectInteractionBase` | `abstract BTNodeStatus Tick(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 919 |
| `Tick` | `StateTreeInstance` | `void Tick(float dt, StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 1482 |
| `Tick` | `StateTreeTask` | `abstract EStateTreeRunStatus Tick(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 207 |
| `Tick` | `WaitTask` | `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | `YamaEngine/AI/StateTreeSystem.cs` | 389 |
| `TickAI` | `AIController` | `void TickAI(float deltaTime)` | `YamaEngine/AI/AIControllerSystem.cs` | 1063 |
| `TickAccumulator` | `StateTreeComponent` | `float TickAccumulator` | `YamaEngine/AI/StateTreeSystem.cs` | 1773 |
| `TickAll` | `BehaviorTreeManager` | `void TickAll(float deltaTime)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1835 |
| `TickCount` | `StateTreeStateData` | `int TickCount` | `YamaEngine/AI/StateTreeSystem.cs` | 1115 |
| `TickInterval` | `BTService` | `float TickInterval` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1155 |
| `TickInterval` | `BehaviorTreeV2` | `float TickInterval = 0f; // 0=每帧 tick，>0=按间隔` | `YamaEngine/AI/BehaviorTreeV2.cs` | 923 |
| `TickRate` | `StateTreeComponent` | `float TickRate` | `YamaEngine/AI/StateTreeSystem.cs` | 1770 |
| `TickService` | `BTService` | `virtual void TickService(BTNodeContext ctx)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1165 |
| `Tile` | `NavMeshPolyRef` | `int Tile` | `YamaEngine/AI/NavMeshQueryReal.cs` | 60 |
| `TileBits` | `NavMeshPolyRef` | `const int TileBits = 20` | `YamaEngine/AI/NavMeshQueryReal.cs` | 49 |
| `TileBorderSize` | `AdvancedNavMeshConfig` | `float TileBorderSize = 4.0f` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 82 |
| `TileCache` | `AdvancedNavigationSystem` | `NavMeshTileCache TileCache` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1874 |
| `TileCacheCapacity` | `AdvancedNavigationSystem` | `int TileCacheCapacity = 64` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1901 |
| `TileCount` | `NavMesh` | `int TileCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 551 |
| `TileCount` | `NavMeshHeader` | `int TileCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 33 |
| `TileCountX` | `NavMeshData` | `int TileCountX` | `YamaEngine/AI/NavigationSystem.cs` | 199 |
| `TileCountZ` | `NavMeshData` | `int TileCountZ` | `YamaEngine/AI/NavigationSystem.cs` | 201 |
| `TileHeight` | `NavMeshQueryData` | `int TileHeight` | `YamaEngine/AI/NavMeshQueryReal.cs` | 154 |
| `TileIndex` | `NavPoly` | `int TileIndex` | `YamaEngine/AI/NavigationSystem.cs` | 109 |
| `TileLookup` | `NavMeshQueryData` | `Dictionary<(int x, int y), NavMeshTile> TileLookup` | `YamaEngine/AI/NavMeshQueryReal.cs` | 149 |
| `TileMask` | `NavMeshPolyRef` | `const ulong TileMask = (1UL << TileBits) - 1UL` | `YamaEngine/AI/NavMeshQueryReal.cs` | 53 |
| `TileSize` | `AdvancedNavMeshConfig` | `float TileSize = 64.0f` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 80 |
| `TileSize` | `NavMeshBakeConfig` | `float TileSize = 0.0f` | `YamaEngine/AI/NavMeshBaker.cs` | 89 |
| `TileSize` | `NavMeshData` | `float TileSize = 64f` | `YamaEngine/AI/NavigationSystem.cs` | 197 |
| `TileWidth` | `NavMeshQueryData` | `int TileWidth` | `YamaEngine/AI/NavMeshQueryReal.cs` | 153 |
| `TileX` | `NavMeshLink` | `int TileX = -1` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 417 |
| `TileX` | `NavMeshTile` | `int TileX` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 277 |
| `TileY` | `NavMeshTile` | `int TileY` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 279 |
| `TileY` | `NavMeshTileHeader` | `int TileX, TileY` | `YamaEngine/AI/NavMeshQueryReal.cs` | 140 |
| `TileZ` | `GeneratedNavMesh` | `int TileX, TileZ` | `YamaEngine/AI/NavMeshGenerator.cs` | 217 |
| `TileZ` | `NavMeshLink` | `int TileZ = -1` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 419 |
| `Tiles` | `NavMeshQueryData` | `List<NavMeshTile> Tiles` | `YamaEngine/AI/NavMeshQueryReal.cs` | 148 |
| `Time` | `ShortTermMemoryEntry` | `float Time` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 445 |
| `TimeAlive` | `PlayerBehaviorSnapshot` | `float TimeAlive` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1338 |
| `TimeHorizon` | `CrowdAgent` | `float TimeHorizon = 2.5f` | `YamaEngine/AI/NavigationSystem.cs` | 739 |
| `TimeHorizon` | `RVOSimulator` | `float TimeHorizon` | `YamaEngine/AI/CrowdSimulationReal.cs` | 186 |
| `TimeHorizonObstacles` | `RVOSimulator` | `float TimeHorizonObstacles` | `YamaEngine/AI/CrowdSimulationReal.cs` | 187 |
| `TimeKey` | `BTTask_WaitBlackboardTime` | `string TimeKey` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1358 |
| `TimeLimit` | `TimeLimit` | `TimeLimit()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1021 |
| `TimeMs` | `PathResult` | `float TimeMs` | `YamaEngine/AI/PathfindingSystem.cs` | 63 |
| `TimeSinceLastSensed` | `PerceptionTarget` | `float TimeSinceLastSensed(float currentTime)` | `YamaEngine/AI/PerceptionSystem.cs` | 139 |
| `TimeSinceSeen` | `GOAPMemory` | `float TimeSinceSeen(string targetKey, float currentTime)` | `YamaEngine/AI/GOAPPlanner.cs` | 689 |
| `TimeStep` | `RVOSimulator` | `float TimeStep` | `YamaEngine/AI/CrowdSimulationReal.cs` | 191 |
| `Timeout` | `BTBuilder` | `BTBuilder Timeout(float seconds)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1079 |
| `Timeout` | `BTWaitForCondition` | `float Timeout = -1` | `YamaEngine/AI/BehaviorTreeV2.cs` | 733 |
| `TimeoutResult` | `TimeLimit` | `BTNodeState TimeoutResult` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1018 |
| `TimeoutSeconds` | `BTTimeout` | `float TimeoutSeconds` | `YamaEngine/AI/BehaviorTreeV2.cs` | 535 |
| `Timer` | `RcContext` | `Stopwatch Timer` | `YamaEngine/AI/NavMeshBakingReal.cs` | 97 |
| `Timer` | `TrafficLightRuntime` | `float Timer` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1741 |
| `TimerCondition` | `TimerCondition` | `TimerCondition()` | `YamaEngine/AI/StateTreeSystem.cs` | 960 |
| `Times` | `Repeat` | `int Times` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1112 |
| `Timestamp` | `AIMessage` | `float Timestamp` | `YamaEngine/AI/AIControllerSystem.cs` | 809 |
| `Timestamp` | `AIStimulus` | `float Timestamp` | `YamaEngine/AI/AIPerceptionSystem.cs` | 101 |
| `Timestamp` | `EnhancedStimulus` | `float Timestamp` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 85 |
| `Timestamp` | `PerceptionEvent` | `float Timestamp` | `YamaEngine/AI/PerceptionSystem.cs` | 100 |
| `Title` | `QuestSpec` | `string Title = ""` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1258 |
| `To` | `BTVisualConnection` | `BTVisualNode? To` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1951 |
| `To2D` | `RVOAvoidance` | `static Vector2 To2D(Vector3 v)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1009 |
| `To3D` | `RVOAvoidance` | `static Vector3 To3D(Vector2 v)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1012 |
| `ToBaseLink` | `NavMeshLink` | `NavLink ToBaseLink()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 422 |
| `ToPoly` | `NavLink` | `int ToPoly` | `YamaEngine/AI/NavigationSystem.cs` | 58 |
| `ToPolyRef` | `NavMeshLink` | `int ToPolyRef` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 405 |
| `ToState` | `AIStateTransition` | `AIStateType ToState` | `YamaEngine/AI/AIControllerSystem.cs` | 107 |
| `ToState` | `Transition` | `string? ToState` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 47 |
| `ToString` | `Consideration` | `override string ToString()` | `YamaEngine/AI/UtilityAISystem.cs` | 143 |
| `ToString` | `GOAPActionV2` | `override string ToString()` | `YamaEngine/AI/GOAPPlanner.cs` | 176 |
| `ToString` | `GOAPGoalV2` | `override string ToString()` | `YamaEngine/AI/GOAPPlanner.cs` | 218 |
| `ToString` | `LLMResponse` | `override string ToString()` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 124 |
| `ToString` | `NavMeshPolyRef` | `override string ToString()` | `YamaEngine/AI/NavMeshQueryReal.cs` | 72 |
| `ToString` | `SlotRef` | `override string ToString()` | `YamaEngine/AI/SmartObjectsSystem.cs` | 137 |
| `ToString` | `TacticalReport` | `override string ToString()` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 517 |
| `ToString` | `UtilityAction` | `override string ToString()` | `YamaEngine/AI/UtilityAISystem.cs` | 319 |
| `Tolerance` | `EQSTest_Blackboard` | `float Tolerance` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 579 |
| `ToleranceAngle` | `BTTask_TurnTo` | `float ToleranceAngle` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1430 |
| `Top` | `CompactSpan` | `int Top` | `YamaEngine/AI/NavMeshBakingReal.cs` | 357 |
| `TopP` | `LLMConfig` | `float TopP = 1f` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 68 |
| `Tortuosity` | `PathOptimizationUtils` | `static float Tortuosity(List<Vector3> path)` | `YamaEngine/AI/PathSmoother.cs` | 640 |
| `TotalBudget` | `AttentionSystem` | `float TotalBudget = 1f` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 591 |
| `TotalCost` | `PathResult` | `float TotalCost` | `YamaEngine/AI/PathfindingSystem.cs` | 59 |
| `TotalExposureTime` | `MemoryEntry` | `float TotalExposureTime` | `YamaEngine/AI/PerceptionSystem.cs` | 852 |
| `TotalLength` | `PathUtils` | `static float TotalLength(List<Vector3> path)` | `YamaEngine/AI/PathfindingSystem.cs` | 1270 |
| `TotalLength` | `ZonePath` | `float TotalLength` | `YamaEngine/AI/ZoneGraphSystem.cs` | 940 |
| `TotalPolyCount` | `NavMeshData` | `int TotalPolyCount` | `YamaEngine/AI/NavigationSystem.cs` | 216 |
| `TotalPolyCount` | `NavigationSystem` | `int TotalPolyCount` | `YamaEngine/AI/NavigationSystem.cs` | 1337 |
| `TotalPooled` | `BTInstancePool` | `int TotalPooled` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1933 |
| `TotalTileCount` | `NavigationSystem` | `int TotalTileCount` | `YamaEngine/AI/NavigationSystem.cs` | 1339 |
| `TotalTokens` | `LLMConversation` | `int TotalTokens` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 155 |
| `TotalTokens` | `LLMUsage` | `int TotalTokens` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 110 |
| `TouchConfig` | `AIPerceptionConfig` | `AISenseConfig TouchConfig` | `YamaEngine/AI/AIPerceptionSystem.cs` | 195 |
| `TouchRadius` | `AISense_Touch` | `float TouchRadius` | `YamaEngine/AI/AIPerceptionSystem.cs` | 560 |
| `TouchRange` | `TouchSense` | `float TouchRange = 0.5f` | `YamaEngine/AI/PerceptionSystem.cs` | 473 |
| `TouchSense` | `TouchSense` | `TouchSense()` | `YamaEngine/AI/PerceptionSystem.cs` | 475 |
| `TrafficLights` | `ZoneTrafficSystem` | `Dictionary<int, TrafficLightRuntime> TrafficLights` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1539 |
| `Transform` | `SmartObjectEntry` | `TransformComponent Transform` | `YamaEngine/AI/SmartObjectsSystem.cs` | 239 |
| `Transition` | `StateMachineBuilder` | `StateMachineBuilder<T> Transition(string from, string to,` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 702 |
| `Transition` | `Transition` | `Transition()` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 62 |
| `Transition` | `Transition` | `Transition(string from, string to, TransitionCondition<T>? condition, int priority = 0)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 64 |
| `TransitionName` | `Transition` | `string TransitionName` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 60 |
| `TransitionType` | `StateTreeTransition` | `EStateTreeTransitionType TransitionType = EStateTreeTransitionType.GotoState` | `YamaEngine/AI/StateTreeSystem.cs` | 1171 |
| `Transitions` | `State` | `List<Transition<T>> Transitions` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 110 |
| `Tree` | `BehaviorTreeInstance` | `BehaviorTree Tree` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1653 |
| `TreeInstance` | `BTNodeContext` | `BehaviorTreeInstance? TreeInstance` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 535 |
| `TriArea2D` | `RcMath` | `static float TriArea2D(float ax, float ay, float bx, float by, float cx, float cy)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 62 |
| `TriangleAreas` | `NavMeshBuildGeometry` | `byte[] TriangleAreas` | `YamaEngine/AI/NavMeshGenerator.cs` | 73 |
| `TriangleCount` | `NavMeshGeometry` | `int TriangleCount` | `YamaEngine/AI/NavMeshBakingReal.cs` | 197 |
| `Triangles` | `NavMeshBuildGeometry` | `int[] Triangles` | `YamaEngine/AI/NavMeshGenerator.cs` | 71 |
| `Triangles` | `NavMeshGeometry` | `List<int> Triangles` | `YamaEngine/AI/NavMeshBakingReal.cs` | 152 |
| `Truncate` | `LLMConversation` | `void Truncate()` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 161 |
| `Truncate` | `SteeringAgent` | `Vector3 Truncate(Vector3 v, float max)` | `YamaEngine/AI/SteeringSystem.cs` | 60 |
| `TryGetCachedPlan` | `GOAPMemory` | `List<GOAPActionV2>? TryGetCachedPlan(string goalKey, float currentTime)` | `YamaEngine/AI/GOAPPlanner.cs` | 668 |
| `TryGetPoly` | `NavMeshData` | `bool TryGetPoly(int polyRef, out NavTile? tile, out NavPoly? poly)` | `YamaEngine/AI/NavigationSystem.cs` | 243 |
| `TurnSpeed` | `BTTask_TurnTo` | `float TurnSpeed` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1431 |
| `TurnSpeed` | `CoverInteraction` | `float TurnSpeed = 10f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1153 |
| `TurnSpeed` | `PatrolSentryInteraction` | `float TurnSpeed = 6f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1269 |
| `TurnSpeed` | `SitInteraction` | `float TurnSpeed = 8f` | `YamaEngine/AI/SmartObjectsSystem.cs` | 1060 |
| `Type` | `AIMessage` | `MessageType Type` | `YamaEngine/AI/AIControllerSystem.cs` | 805 |
| `Type` | `BlackboardEntry` | `BlackboardKeyType Type` | `YamaEngine/AI/BehaviorTreeV2.cs` | 59 |
| `Type` | `CoverPoint` | `CoverType Type` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 75 |
| `Type` | `Formation` | `FormationType Type` | `YamaEngine/AI/CrowdSimulationReal.cs` | 887 |
| `Type` | `FormationTemplate` | `FormationType Type` | `YamaEngine/AI/FormationSystem.cs` | 37 |
| `Type` | `NavLink` | `LinkType Type` | `YamaEngine/AI/NavigationSystem.cs` | 64 |
| `Type` | `NavMeshLink` | `NavMeshLinkType Type = NavMeshLinkType.Jump` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 411 |
| `Type` | `QuestObjective` | `string Type = "kill";   // kill/collect/reach/talk/protect` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1251 |
| `Type` | `ResponseCurve` | `CurveType Type` | `YamaEngine/AI/UtilityAISystem.cs` | 49 |
| `Type` | `SwarmTask` | `SwarmTaskType Type` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 585 |
| `Type` | `TacticalObjective` | `TacticalObjectiveType Type` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 157 |
| `Type` | `ThreatAssessment` | `ThreatType Type` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 104 |
| `TypeConfidence` | `PerceptionMemorySystem` | `float TypeConfidence(string typeTag, float time)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 568 |
| `TypeTag` | `EnhancedPerceptionTarget` | `string TypeTag = ""` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 62 |
| `TypeTag` | `LongTermMemoryEntry` | `string TypeTag = ""` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 491 |
| `Unload` | `NavMeshTileCache` | `bool Unload(int x, int z)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 590 |
| `Unregister` | `SmartObjectDatabase` | `void Unregister(int objectId)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 390 |
| `Unregister` | `UtilityAIManager` | `void Unregister(int agentId)` | `YamaEngine/AI/UtilityAISystem.cs` | 683 |
| `UnregisterAction` | `AIDecisionMaker` | `void UnregisterAction(AIAction action)` | `YamaEngine/AI/AIControllerSystem.cs` | 558 |
| `UnregisterAction` | `GOAPAgent` | `void UnregisterAction(GOAPAction action)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 745 |
| `UnregisterAgent` | `PerceptionSystem` | `void UnregisterAgent(int agentId)` | `YamaEngine/AI/PerceptionSystem.cs` | 692 |
| `UnregisterEntity` | `ZoneTrafficSystem` | `void UnregisterEntity(int entityId, int laneId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1604 |
| `UnregisterEntityFromAll` | `ZoneTrafficSystem` | `void UnregisterEntityFromAll(int entityId)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1615 |
| `UnregisterLocation` | `MassEntityManagerExtensions` | `static void UnregisterLocation(this MassEntityManager mgr, int chunkIdx, int slot)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1738 |
| `UnregisterMember` | `AIMessage` | `void UnregisterMember(AITeamId teamId, AIController controller)` | `YamaEngine/AI/AIControllerSystem.cs` | 834 |
| `UnregisterMember` | `AITeamPerception` | `void UnregisterMember(AITeamId teamId, AIPerceptionComponent component)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 958 |
| `UnregisterQuery` | `EQSManager` | `void UnregisterQuery(string name)` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 832 |
| `UnregisterStimulus` | `PerceptionSystem` | `void UnregisterStimulus(int id)` | `YamaEngine/AI/PerceptionSystem.cs` | 718 |
| `UnregisterTarget` | `AIPerceptionComponent` | `void UnregisterTarget(YamaEngine.GameFramework.Actor target)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 789 |
| `UnregisterTarget` | `AISense` | `virtual void UnregisterTarget(YamaEngine.GameFramework.Actor target)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 226 |
| `UnregisterTarget` | `EnhancedPerceptionComponent` | `void UnregisterTarget(int id)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 717 |
| `UnregisterTree` | `BehaviorTreeManager` | `void UnregisterTree(Guid assetId)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1771 |
| `UntilFail` | `UntilFail` | `UntilFail()` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1099 |
| `UntilSuccess` | `BTBuilder` | `BTBuilder UntilSuccess(int maxAttempts = -1)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1103 |
| `Up` | `SteeringAgent` | `Vector3 Up = Vector3.UnitY` | `YamaEngine/AI/SteeringSystem.cs` | 50 |
| `Update` | `AIAction` | `virtual void Update(AIController controller, float deltaTime)` | `YamaEngine/AI/AIControllerSystem.cs` | 174 |
| `Update` | `AIAction_Attack` | `override void Update(AIController controller, float deltaTime)` | `YamaEngine/AI/AIControllerSystem.cs` | 308 |
| `Update` | `AIAction_Chase` | `override void Update(AIController controller, float deltaTime)` | `YamaEngine/AI/AIControllerSystem.cs` | 255 |
| `Update` | `AIAction_Flee` | `override void Update(AIController controller, float deltaTime)` | `YamaEngine/AI/AIControllerSystem.cs` | 364 |
| `Update` | `AIAction_Heal` | `override void Update(AIController controller, float deltaTime)` | `YamaEngine/AI/AIControllerSystem.cs` | 480 |
| `Update` | `AIAction_Patrol` | `override void Update(AIController controller, float deltaTime)` | `YamaEngine/AI/AIControllerSystem.cs` | 208 |
| `Update` | `AIAction_Rally` | `override void Update(AIController controller, float deltaTime)` | `YamaEngine/AI/AIControllerSystem.cs` | 515 |
| `Update` | `AIAction_Search` | `override void Update(AIController controller, float deltaTime)` | `YamaEngine/AI/AIControllerSystem.cs` | 404 |
| `Update` | `AIAction_UseCover` | `override void Update(AIController controller, float deltaTime)` | `YamaEngine/AI/AIControllerSystem.cs` | 438 |
| `Update` | `AIDecisionMaker` | `void Update(AIController controller, float deltaTime)` | `YamaEngine/AI/AIControllerSystem.cs` | 606 |
| `Update` | `AIMemory` | `void Update(float deltaTime, Vector3 ownerPosition)` | `YamaEngine/AI/AIControllerSystem.cs` | 749 |
| `Update` | `AIPerceptionComponent` | `void Update(float deltaTime)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 799 |
| `Update` | `AISense` | `abstract void Update(AIPerceptionComponent perceptionComponent, float deltaTime, float currentTime)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 220 |
| `Update` | `AISense_Damage` | `override void Update(AIPerceptionComponent perceptionComponent, float deltaTime, float currentTime)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 514 |
| `Update` | `AISense_Hearing` | `override void Update(AIPerceptionComponent perceptionComponent, float deltaTime, float currentTime)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 426 |
| `Update` | `AISense_Prediction` | `override void Update(AIPerceptionComponent perceptionComponent, float deltaTime, float currentTime)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 654 |
| `Update` | `AISense_Sight` | `override void Update(AIPerceptionComponent perceptionComponent, float deltaTime, float currentTime)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 282 |
| `Update` | `AISense_Touch` | `override void Update(AIPerceptionComponent perceptionComponent, float deltaTime, float currentTime)` | `YamaEngine/AI/AIPerceptionSystem.cs` | 586 |
| `Update` | `AIState` | `void Update(AIController controller, float deltaTime)` | `YamaEngine/AI/AIControllerSystem.cs` | 81 |
| `Update` | `AdvancedCrowdManager` | `void Update(float dt)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 1694 |
| `Update` | `AdvancedNavigationSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 2046 |
| `Update` | `AdvancedNavigationSystem` | `void Update(float dt)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 2052 |
| `Update` | `BehaviorTreeInstance` | `BTNodeState Update(float deltaTime)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1675 |
| `Update` | `BoidFlock` | `void Update(float dt)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 71 |
| `Update` | `CrowdManager` | `void Update(float dt)` | `YamaEngine/AI/NavigationSystem.cs` | 855 |
| `Update` | `CrowdSimulationSystem` | `void Update(float dt)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 487 |
| `Update` | `DamageSense` | `override void Update(PerceptionComponent owner, List<PerceptionStimulus> stimuli, float dt)` | `YamaEngine/AI/PerceptionSystem.cs` | 442 |
| `Update` | `EnhancedHearingSense` | `override void Update(EnhancedPerceptionComponent comp, float dt, float time)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 312 |
| `Update` | `EnhancedPerceptionComponent` | `void Update(float dt)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 756 |
| `Update` | `EnhancedSense` | `abstract void Update(EnhancedPerceptionComponent comp, float dt, float time)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 249 |
| `Update` | `EnhancedSightSense` | `override void Update(EnhancedPerceptionComponent comp, float dt, float time)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 263 |
| `Update` | `EnhancedSmellSense` | `override void Update(EnhancedPerceptionComponent comp, float dt, float time)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 358 |
| `Update` | `EnhancedTouchSense` | `override void Update(EnhancedPerceptionComponent comp, float dt, float time)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 412 |
| `Update` | `FollowerAgent` | `void Update(float dt, RVOSimulator simulator)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1261 |
| `Update` | `Formation` | `void Update(float dt)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1003 |
| `Update` | `FormationSystem` | `void Update(float dt)` | `YamaEngine/AI/FormationSystem.cs` | 579 |
| `Update` | `GOAPAgent` | `void Update(float deltaTime)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 820 |
| `Update` | `GOAPExecutor` | `void Update(float dt)` | `YamaEngine/AI/GOAPPlanner.cs` | 500 |
| `Update` | `HearingSense` | `override void Update(PerceptionComponent owner, List<PerceptionStimulus> stimuli, float dt)` | `YamaEngine/AI/PerceptionSystem.cs` | 310 |
| `Update` | `HierarchicalStateMachine` | `void Update(float deltaTime)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 597 |
| `Update` | `LeaderAgent` | `void Update(float dt)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 1184 |
| `Update` | `LongTermMemory` | `void Update(float currentTime)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 544 |
| `Update` | `MassCrowdLifecycle` | `void Update(float dt, Vector3 focalPoint, MassCrowdConfig config)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1339 |
| `Update` | `MassCrowdSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1572 |
| `Update` | `NavAgent` | `void Update(float deltaTime)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 429 |
| `Update` | `NavCrowd` | `void Update(float deltaTime)` | `YamaEngine/AI/NavigationMeshSystem.cs` | 574 |
| `Update` | `NavigationSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/AI/NavigationSystem.cs` | 1641 |
| `Update` | `NavigationSystem` | `void Update(float dt)` | `YamaEngine/AI/NavigationSystem.cs` | 1647 |
| `Update` | `ParallelStateMachine` | `void Update(T context, float deltaTime)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 491 |
| `Update` | `PathFollowing` | `Vector3 Update(Vector3 agentPos, float dt)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1991 |
| `Update` | `PerceptionComponent` | `void Update(List<PerceptionStimulus> stimuli, float dt)` | `YamaEngine/AI/PerceptionSystem.cs` | 538 |
| `Update` | `PerceptionMemorySystem` | `void Update(float currentTime)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 561 |
| `Update` | `PerceptionSense` | `abstract void Update(PerceptionComponent owner, List<PerceptionStimulus> stimuli, float dt)` | `YamaEngine/AI/PerceptionSystem.cs` | 221 |
| `Update` | `PerceptionSystem` | `void Update(float dt)` | `YamaEngine/AI/PerceptionSystem.cs` | 757 |
| `Update` | `ShortTermMemory` | `void Update(float currentTime)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 464 |
| `Update` | `SmartObjectsSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 841 |
| `Update` | `SmellSense` | `override void Update(PerceptionComponent owner, List<PerceptionStimulus> stimuli, float dt)` | `YamaEngine/AI/PerceptionSystem.cs` | 376 |
| `Update` | `SpatialReasoningSystem` | `void Update(float dt)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 685 |
| `Update` | `State` | `void Update(T context, float deltaTime)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 145 |
| `Update` | `StateMachine` | `void Update(T context, float deltaTime)` | `YamaEngine/AI/FiniteStateMachineSystem.cs` | 308 |
| `Update` | `StateTreeSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/AI/StateTreeSystem.cs` | 1815 |
| `Update` | `SteeringSystem` | `void Update(float dt)` | `YamaEngine/AI/SteeringSystem.cs` | 712 |
| `Update` | `SwarmCommander` | `void Update(float dt)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 660 |
| `Update` | `SwarmTacticalAnalyzer` | `void Update(float dt)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 567 |
| `Update` | `TacticalAnalyzer` | `void Update(float dt, Action<TacticalReport>? onReport = null)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 487 |
| `Update` | `TouchSense` | `override void Update(PerceptionComponent owner, List<PerceptionStimulus> stimuli, float dt)` | `YamaEngine/AI/PerceptionSystem.cs` | 477 |
| `Update` | `UtilityAIBrain` | `void Update(float dt)` | `YamaEngine/AI/UtilityAISystem.cs` | 394 |
| `Update` | `UtilityAIManager` | `void Update(float dt)` | `YamaEngine/AI/UtilityAISystem.cs` | 692 |
| `Update` | `VisualSense` | `override void Update(PerceptionComponent owner, List<PerceptionStimulus> stimuli, float dt)` | `YamaEngine/AI/PerceptionSystem.cs` | 248 |
| `Update` | `ZoneGraphSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1314 |
| `Update` | `ZoneLaneFollowing` | `bool Update(int entityId, float dt, EntityComponentSystem ecs, out Vector3 desiredMoveDir)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1434 |
| `Update` | `ZoneTrafficSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1666 |
| `UpdateAgent` | `SteeringSystem` | `void UpdateAgent(SteeringAgent agent, float dt, List<SteeringAgent>? neighbors = null)` | `YamaEngine/AI/SteeringSystem.cs` | 765 |
| `UpdateAgentTransform` | `PerceptionSystem` | `void UpdateAgentTransform(int agentId, Vector3 pos, Vector3 facing)` | `YamaEngine/AI/PerceptionSystem.cs` | 698 |
| `UpdateEdge` | `DStarLitePathfinder` | `PathResult UpdateEdge(int u, int v, float newCost)` | `YamaEngine/AI/PathfindingSystem.cs` | 633 |
| `UpdateFunc` | `BTService_UpdateBlackboard` | `Func<BTNodeContext, object?>? UpdateFunc` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1192 |
| `UpdateGroups` | `MassFormationManager` | `void UpdateGroups(float dt)` | `YamaEngine/AI/MassCrowdSystem.cs` | 1170 |
| `UpdateInterval` | `BTMoveTo` | `float UpdateInterval = 0.2f` | `YamaEngine/AI/BehaviorTreeV2.cs` | 795 |
| `UpdateInterval` | `BehaviorTree` | `float UpdateInterval` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1598 |
| `UpdateInterval` | `FormationSystem` | `float UpdateInterval` | `YamaEngine/AI/FormationSystem.cs` | 481 |
| `UpdateInterval` | `PerceptionSystem` | `float UpdateInterval = 0f` | `YamaEngine/AI/PerceptionSystem.cs` | 669 |
| `UpdateLeader` | `FormationSystem` | `void UpdateLeader(int formationId, Vector3 pos, Vector3 vel)` | `YamaEngine/AI/FormationSystem.cs` | 558 |
| `UpdateLights` | `ZoneTrafficSystem` | `void UpdateLights(float dt)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1694 |
| `UpdateMemory` | `PerceptionSense` | `virtual void UpdateMemory(PerceptionComponent owner, float dt)` | `YamaEngine/AI/PerceptionSystem.cs` | 224 |
| `UpdateMemory` | `SmellSense` | `override void UpdateMemory(PerceptionComponent owner, float dt)` | `YamaEngine/AI/PerceptionSystem.cs` | 397 |
| `UpdateStimulusPosition` | `PerceptionSystem` | `void UpdateStimulusPosition(int id, Vector3 pos, Vector3 vel)` | `YamaEngine/AI/PerceptionSystem.cs` | 724 |
| `UpdateStreaming` | `AdvancedNavigationSystem` | `void UpdateStreaming(Vector3 viewerPos)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 2039 |
| `UpdateStreaming` | `NavMeshTileCache` | `void UpdateStreaming(Vector3 viewerPos, Vector3 origin, float tileSize, int radiusInTiles)` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 603 |
| `UpdateTarget` | `AIMemory` | `void UpdateTarget(YamaEngine.GameFramework.Actor target, Vector3 position, float threatLevel = 0.5f)` | `YamaEngine/AI/AIControllerSystem.cs` | 663 |
| `UpdateTile` | `NavMesh` | `void UpdateTile(int x, int y, NavMeshTile newTile)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 528 |
| `UpdateTimer` | `MassAgent` | `float UpdateTimer` | `YamaEngine/AI/MassCrowdSystem.cs` | 151 |
| `UpdateTimers` | `MassAgentChunk` | `readonly float[] UpdateTimers = new float[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 187 |
| `UpdateTransform` | `SmartObjectDatabase` | `void UpdateTransform(int objectId, TransformComponent transform)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 404 |
| `UseSphere` | `EnhancedSightSense` | `bool UseSphere = true` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 259 |
| `UseStringPulling` | `ThetaStarPathfinder` | `bool UseStringPulling` | `YamaEngine/AI/PathfindingSystem.cs` | 395 |
| `UserCount` | `SmartObjectSlot` | `int UserCount` | `YamaEngine/AI/SmartObjectsSystem.cs` | 188 |
| `UserData` | `BTNodeContext` | `object? UserData` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 539 |
| `UserData` | `Boid` | `object? UserData` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 37 |
| `UserData` | `EQSContext` | `object UserData` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 86 |
| `UserData` | `EnhancedPerceptionTarget` | `object? UserData` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 63 |
| `UserData` | `RVOAgent` | `object UserData` | `YamaEngine/AI/CrowdSimulationReal.cs` | 83 |
| `UserData` | `SwarmAgent` | `object? UserData` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 604 |
| `UserEntryWorldPosition` | `SmartObjectSlot` | `Vector3 UserEntryWorldPosition` | `YamaEngine/AI/SmartObjectsSystem.cs` | 170 |
| `UserEntryWorldRotation` | `SmartObjectSlot` | `Quaternion UserEntryWorldRotation = Quaternion.Identity` | `YamaEngine/AI/SmartObjectsSystem.cs` | 172 |
| `Users` | `SmartObjectSlot` | `List<int>? Users` | `YamaEngine/AI/SmartObjectsSystem.cs` | 190 |
| `UtilityAIBrain` | `UtilityAIBrain` | `UtilityAIBrain()` | `YamaEngine/AI/UtilityAISystem.cs` | 386 |
| `UtilityAIContext` | `UtilityAIContext` | `UtilityAIContext(int agentId)` | `YamaEngine/AI/UtilityAISystem.cs` | 340 |
| `UtilityAction` | `UtilityAction` | `UtilityAction(string name)` | `YamaEngine/AI/UtilityAISystem.cs` | 200 |
| `V2` | `NavDetailTriangle` | `int V0, V1, V2` | `YamaEngine/AI/NavMeshGenerator.cs` | 207 |
| `ValidatePlanEachTick` | `GOAPExecutor` | `bool ValidatePlanEachTick = true` | `YamaEngine/AI/GOAPPlanner.cs` | 483 |
| `ValidationCondition` | `SmartObjectEntry` | `Func<int, bool>? ValidationCondition` | `YamaEngine/AI/SmartObjectsSystem.cs` | 247 |
| `ValidationCondition` | `SmartObjectSlot` | `Func<int, bool>? ValidationCondition` | `YamaEngine/AI/SmartObjectsSystem.cs` | 200 |
| `Validator` | `GOAPActionV2` | `Func<GOAPContext, bool>? Validator` | `YamaEngine/AI/GOAPPlanner.cs` | 137 |
| `Value` | `BTTask_SetBlackboardValue` | `object? Value` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1389 |
| `Value` | `BlackboardEntry` | `object? Value` | `YamaEngine/AI/BehaviorTreeV2.cs` | 60 |
| `Value` | `NavMeshPolyRef` | `ulong Value` | `YamaEngine/AI/NavMeshQueryReal.cs` | 57 |
| `ValueKey` | `BTTask_SetBlackboardValue` | `string ValueKey` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1390 |
| `ValueType` | `GOAPStateKey` | `GOAPValueType ValueType` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 48 |
| `ValueType` | `SetBlackboardTask` | `BlackboardValueType ValueType = BlackboardValueType.Boolean` | `YamaEngine/AI/StateTreeSystem.cs` | 488 |
| `Values` | `InfluenceMap` | `readonly float[] Values` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 446 |
| `VantageSystem` | `SpatialReasoningSystem` | `VantageSystem VantageSystem` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 663 |
| `VantageSystem` | `VantageSystem` | `VantageSystem(ISpatialQuery spatial)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 291 |
| `Vector3` | `VoxelizationConfig` | `Vector3 BMin = new Vector3(-500, -500, -500)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 227 |
| `Vector3` | `VoxelizationConfig` | `Vector3 BMax = new Vector3(500, 500, 500)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 228 |
| `Vector3Value` | `SetBlackboardTask` | `Vector3 Vector3Value` | `YamaEngine/AI/StateTreeSystem.cs` | 503 |
| `Velocities` | `MassAgentChunk` | `readonly Vector3[] Velocities = new Vector3[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 170 |
| `Velocity` | `Boid` | `Vector3 Velocity` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 31 |
| `Velocity` | `CrowdAgent` | `Vector3 Velocity` | `YamaEngine/AI/NavigationSystem.cs` | 715 |
| `Velocity` | `EnhancedPerceptionTarget` | `Vector3 Velocity` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 58 |
| `Velocity` | `MassAgent` | `Vector3 Velocity` | `YamaEngine/AI/MassCrowdSystem.cs` | 120 |
| `Velocity` | `NavAgent` | `Vector3 Velocity` | `YamaEngine/AI/NavigationMeshSystem.cs` | 367 |
| `Velocity` | `NeighborInfo` | `readonly Vector3 Velocity` | `YamaEngine/AI/MassCrowdSystem.cs` | 1021 |
| `Velocity` | `PerceptionStimulus` | `Vector3 Velocity` | `YamaEngine/AI/PerceptionSystem.cs` | 72 |
| `Velocity` | `RVOAgent` | `Vector3 Velocity` | `YamaEngine/AI/CrowdSimulationReal.cs` | 59 |
| `Velocity` | `SquadMember` | `Vector3 Velocity` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 208 |
| `Velocity` | `SteeringAgent` | `Vector3 Velocity` | `YamaEngine/AI/SteeringSystem.cs` | 40 |
| `Velocity` | `SwarmAgent` | `Vector3 Velocity` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 598 |
| `Velocity2D` | `RVOAgent` | `Vector2 Velocity2D` | `YamaEngine/AI/CrowdSimulationReal.cs` | 87 |
| `Version` | `NavMeshHeader` | `uint Version = 1` | `YamaEngine/AI/NavMeshQueryReal.cs` | 32 |
| `Version` | `NavMeshTileHeader` | `int Version` | `YamaEngine/AI/NavMeshQueryReal.cs` | 128 |
| `VertCount` | `NavMeshHeader` | `int VertCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 36 |
| `VertCount` | `NavMeshTileHeader` | `int VertCount` | `YamaEngine/AI/NavMeshQueryReal.cs` | 130 |
| `VertexIndices` | `NavPoly` | `int[] VertexIndices` | `YamaEngine/AI/NavigationSystem.cs` | 113 |
| `Vertices` | `Contour` | `List<Vector3> Vertices = new List<Vector3>()` | `YamaEngine/AI/NavMeshBakingReal.cs` | 432 |
| `Vertices` | `GeneratedNavMesh` | `Vector3[] Vertices` | `YamaEngine/AI/NavMeshGenerator.cs` | 213 |
| `Vertices` | `NavDrawPoly` | `List<Vector3> Vertices` | `YamaEngine/AI/NavMeshQueryReal.cs` | 365 |
| `Vertices` | `NavMeshBuildGeometry` | `Vector3[] Vertices` | `YamaEngine/AI/NavMeshGenerator.cs` | 70 |
| `Vertices` | `NavMeshGeometry` | `List<Vector3> Vertices` | `YamaEngine/AI/NavMeshBakingReal.cs` | 151 |
| `Verts` | `NavMeshTile` | `List<Vector3>? Verts` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 293 |
| `Verts` | `NavPoly` | `int[]? Verts` | `YamaEngine/AI/NavigationSystem.cs` | 119 |
| `VertsPerPoly` | `NavMeshBakeConfig` | `int VertsPerPoly = 6` | `YamaEngine/AI/NavMeshBaker.cs` | 75 |
| `ViewAngle` | `SwarmAgent` | `float ViewAngle = 90f` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 601 |
| `Visibility` | `PerceptionStimulus` | `float Visibility = 1f` | `YamaEngine/AI/PerceptionSystem.cs` | 76 |
| `VisibilityScore` | `EQSTest_Trace` | `float VisibilityScore` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 479 |
| `VisibilityScore` | `TacticalPosition` | `float VisibilityScore` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 763 |
| `VisualSense` | `VisualSense` | `VisualSense()` | `YamaEngine/AI/PerceptionSystem.cs` | 243 |
| `VoxelHeight` | `NavMeshBuildSettings` | `float VoxelHeight = 0.2f` | `YamaEngine/AI/NavMeshGenerator.cs` | 34 |
| `VoxelHeightfield` | `VoxelHeightfield` | `VoxelHeightfield(int width, int height, Vector3 bmin, Vector3 bmax, float cellSize, float cellHeight)` | `YamaEngine/AI/NavMeshBaker.cs` | 147 |
| `VoxelSize` | `NavMeshBuildSettings` | `float VoxelSize = 0.2f` | `YamaEngine/AI/NavMeshGenerator.cs` | 32 |
| `VoxelSpan` | `VoxelSpan` | `VoxelSpan(uint yMin, uint yMax, bool walkable = false, byte area = 0)` | `YamaEngine/AI/NavMeshBaker.cs` | 113 |
| `VoxelSpan` | `VoxelSpan` | `VoxelSpan(int minY, int maxY, byte area)` | `YamaEngine/AI/NavMeshBaker.cs` | 123 |
| `VoxelSpanCount` | `BakedNavMeshData` | `int VoxelSpanCount` | `YamaEngine/AI/NavMeshBaker.cs` | 644 |
| `VoxelizationStage` | `VoxelizationStage` | `VoxelizationStage(NavMeshBakeConfig config)` | `YamaEngine/AI/NavMeshBaker.cs` | 283 |
| `Wait` | `BTBuilder` | `BTBuilder Wait(float seconds)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1118 |
| `Wait` | `BehaviorTreeBuilder` | `BehaviorTreeBuilder Wait(float seconds)` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 21 |
| `WaitComplete` | `BTPlayAnimation` | `bool WaitComplete = true` | `YamaEngine/AI/BehaviorTreeV2.cs` | 837 |
| `WaitDuration` | `WaitTask` | `float WaitDuration = 1f` | `YamaEngine/AI/StateTreeSystem.cs` | 373 |
| `WaitForCondition` | `BTBuilder` | `BTBuilder WaitForCondition(Func<BTContext, bool> cond, float timeout = -1)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 1124 |
| `WaitTask` | `WaitTask` | `WaitTask()` | `YamaEngine/AI/StateTreeSystem.cs` | 378 |
| `WaitTime` | `BTTask_Wait` | `float WaitTime` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1288 |
| `WaitTime` | `BTWait` | `float WaitTime` | `YamaEngine/AI/BehaviorTreeV2.cs` | 708 |
| `WaitUntilComplete` | `BTTask_PlayAnim` | `bool WaitUntilComplete` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 1325 |
| `Waiting` | `PathFollowing` | `bool Waiting` | `YamaEngine/AI/NavMeshQueryReal.cs` | 1984 |
| `WalkFilter` | `WalkFilter` | `WalkFilter()` | `YamaEngine/AI/NavMeshQueryReal.cs` | 205 |
| `Walkable` | `GridGraph` | `bool[] Walkable` | `YamaEngine/AI/PathfindingSystem.cs` | 885 |
| `Walkable` | `VoxelSpan` | `bool Walkable` | `YamaEngine/AI/NavMeshBaker.cs` | 104 |
| `WalkableClimb` | `VoxelizationConfig` | `float WalkableClimb = 0.9f;      // 代理最大可攀爬高度` | `YamaEngine/AI/NavMeshBakingReal.cs` | 211 |
| `WalkableClimbVoxels` | `AdvancedNavMeshConfig` | `int WalkableClimbVoxels` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 89 |
| `WalkableClimbVoxels` | `CompactHeightfield` | `int WalkableClimbVoxels` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 160 |
| `WalkableClimbVoxels` | `PolyMesh` | `int WalkableClimbVoxels` | `YamaEngine/AI/NavMeshBakingReal.cs` | 452 |
| `WalkableClimbVoxels` | `RcCompactHeightfield` | `int WalkableClimbVoxels` | `YamaEngine/AI/NavMeshBakingReal.cs` | 329 |
| `WalkableClimbVoxels` | `RcHeightfield` | `int WalkableClimbVoxels` | `YamaEngine/AI/NavMeshBakingReal.cs` | 258 |
| `WalkableHeight` | `CompactHeightfield` | `float WalkableHeight` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 156 |
| `WalkableHeight` | `NavMeshBuildConfig` | `float WalkableHeight = 2.0f` | `YamaEngine/AI/NavMeshGenerator.cs` | 395 |
| `WalkableHeight` | `VoxelizationConfig` | `float WalkableHeight = 2.0f;     // 代理高度` | `YamaEngine/AI/NavMeshBakingReal.cs` | 213 |
| `WalkableHeightVoxels` | `AdvancedNavMeshConfig` | `int WalkableHeightVoxels` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 87 |
| `WalkableNormalY` | `AdvancedNavMeshConfig` | `float WalkableNormalY` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 85 |
| `WalkableRadius` | `CompactHeightfield` | `float WalkableRadius` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 158 |
| `WalkableRadius` | `NavMeshBuildConfig` | `float WalkableRadius = 0.5f` | `YamaEngine/AI/NavMeshGenerator.cs` | 397 |
| `WalkableRadiusVoxels` | `AdvancedNavMeshConfig` | `int WalkableRadiusVoxels` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 91 |
| `WalkableSlopeAngle` | `NavMeshBuildConfig` | `float WalkableSlopeAngle = 45f` | `YamaEngine/AI/NavMeshGenerator.cs` | 387 |
| `WallAvoidanceWeight` | `SteeringBehaviorsConfig` | `float WallAvoidanceWeight = 2f` | `YamaEngine/AI/SteeringSystem.cs` | 115 |
| `Wander` | `UtilityActionPresets` | `static UtilityAction Wander(` | `YamaEngine/AI/UtilityAISystem.cs` | 621 |
| `WanderAngle` | `MassAgent` | `float WanderAngle` | `YamaEngine/AI/MassCrowdSystem.cs` | 149 |
| `WanderAngles` | `MassAgentChunk` | `readonly float[] WanderAngles = new float[ChunkCapacity]` | `YamaEngine/AI/MassCrowdSystem.cs` | 185 |
| `WanderDistance` | `WanderBehavior` | `float WanderDistance = 2f` | `YamaEngine/AI/SteeringSystem.cs` | 207 |
| `WanderJitter` | `WanderBehavior` | `float WanderJitter = 0.5f` | `YamaEngine/AI/SteeringSystem.cs` | 208 |
| `WanderRadius` | `WanderBehavior` | `float WanderRadius = 1.2f` | `YamaEngine/AI/SteeringSystem.cs` | 206 |
| `WanderRate` | `MassCrowdConfig` | `float WanderRate = 2f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1465 |
| `WanderSpeedFactor` | `MassCrowdConfig` | `float WanderSpeedFactor = 0.6f` | `YamaEngine/AI/MassCrowdSystem.cs` | 1467 |
| `WanderWeight` | `SteeringBehaviorsConfig` | `float WanderWeight = 0.6f` | `YamaEngine/AI/SteeringSystem.cs` | 111 |
| `Warn` | `BTContext` | `void Warn(string msg)` | `YamaEngine/AI/BehaviorTreeV2.cs` | 906 |
| `Water` | `NavArea` | `static NavArea Water` | `YamaEngine/AI/NavigationSystem.cs` | 38 |
| `Water` | `NavMeshArea` | `static NavMeshArea Water` | `YamaEngine/AI/NavigationMeshSystem.cs` | 140 |
| `WaveLength` | `WaveModifier` | `float WaveLength = 3f` | `YamaEngine/AI/FormationSystem.cs` | 299 |
| `WaypointCount` | `PathCorridor` | `int WaypointCount` | `YamaEngine/AI/PathSmoother.cs` | 220 |
| `WaypointRadius` | `PathFollowBehavior` | `float WaypointRadius = 0.5f` | `YamaEngine/AI/SteeringSystem.cs` | 561 |
| `Waypoints` | `FlankingRoute` | `List<Vector3> Waypoints` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 570 |
| `Weight` | `Consideration` | `float Weight = 1f` | `YamaEngine/AI/UtilityAISystem.cs` | 118 |
| `Weight` | `EQSTest` | `float Weight` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 408 |
| `Weight` | `FormationSlot` | `float Weight` | `YamaEngine/AI/CrowdSimulationReal.cs` | 851 |
| `Weight` | `SteeringBehaviorBase` | `float Weight` | `YamaEngine/AI/SteeringSystem.cs` | 139 |
| `WeightedScore` | `EQSQueryItem` | `float WeightedScore` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 41 |
| `Weights` | `BTWeightedSelector` | `List<float> Weights` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 897 |
| `WhiskerLength` | `WallAvoidanceBehavior` | `float WhiskerLength = 2f` | `YamaEngine/AI/SteeringSystem.cs` | 369 |
| `Width` | `BakerCompactHeightfield` | `int Width` | `YamaEngine/AI/NavMeshBaker.cs` | 239 |
| `Width` | `CompactHeightfield` | `int Width` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 124 |
| `Width` | `Heightfield` | `int Width` | `YamaEngine/AI/NavMeshGenerator.cs` | 91 |
| `Width` | `RcCompactHeightfield` | `int Width` | `YamaEngine/AI/NavMeshBakingReal.cs` | 305 |
| `Width` | `RcHeightfield` | `int Width` | `YamaEngine/AI/NavMeshBakingReal.cs` | 242 |
| `Width` | `VoxelHeightfield` | `int Width` | `YamaEngine/AI/NavMeshBaker.cs` | 139 |
| `Width` | `ZoneLane` | `float Width` | `YamaEngine/AI/ZoneGraphSystem.cs` | 183 |
| `WillTargetReach` | `AISense_Prediction` | `bool WillTargetReach(YamaEngine.GameFramework.Actor target,` | `YamaEngine/AI/AIPerceptionSystem.cs` | 644 |
| `WindowSize` | `SmoothMethod` | `int WindowSize` | `YamaEngine/AI/PathSmoother.cs` | 361 |
| `With` | `ConsiderationExtensions` | `static Consideration With(this Consideration c, Action<Consideration> config)` | `YamaEngine/AI/UtilityAISystem.cs` | 652 |
| `WorldActors` | `EQSContext` | `List<YamaEngine.GameFramework.Actor> WorldActors` | `YamaEngine/AI/EnvironmentQuerySystem.cs` | 84 |
| `WorldPosition` | `FormationSlot` | `Vector3 WorldPosition` | `YamaEngine/AI/CrowdSimulationReal.cs` | 866 |
| `WorldPosition` | `SmartObjectQueryResult` | `readonly Vector3 WorldPosition` | `YamaEngine/AI/SmartObjectsSystem.cs` | 302 |
| `WorldPosition` | `SmartObjectSlot` | `Vector3 WorldPosition` | `YamaEngine/AI/SmartObjectsSystem.cs` | 166 |
| `WorldRotation` | `SmartObjectSlot` | `Quaternion WorldRotation = Quaternion.Identity` | `YamaEngine/AI/SmartObjectsSystem.cs` | 168 |
| `WorldState` | `GOAPAgent` | `GOAPState WorldState` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 663 |
| `WorldState` | `GOAPContext` | `WorldState WorldState` | `YamaEngine/AI/GOAPPlanner.cs` | 231 |
| `WorldTime` | `StateTreeContext` | `float WorldTime` | `YamaEngine/AI/StateTreeSystem.cs` | 1317 |
| `WorldTime` | `StateTreeSystem` | `float WorldTime` | `YamaEngine/AI/StateTreeSystem.cs` | 1801 |
| `WorldToCell` | `FlowField` | `(int x, int y) WorldToCell(Vector3 world)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 227 |
| `WorldToCell` | `InfluenceMap` | `(int x, int y) WorldToCell(Vector3 p)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 457 |
| `WorldToCell` | `ZoneSpatialHash` | `(int cx, int cz) WorldToCell(float x, float z)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 544 |
| `WorldToTile` | `NavMesh` | `(int x, int y) WorldToTile(Vector3 pos)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 540 |
| `X` | `NavTile` | `int X` | `YamaEngine/AI/NavigationSystem.cs` | 164 |
| `Y` | `BakerCompactSpan` | `ushort Y` | `YamaEngine/AI/NavMeshBaker.cs` | 228 |
| `YMax` | `VoxelSpan` | `uint YMax` | `YamaEngine/AI/NavMeshBaker.cs` | 103 |
| `YMin` | `VoxelSpan` | `uint YMin` | `YamaEngine/AI/NavMeshBaker.cs` | 102 |
| `YellowDuration` | `ZoneTrafficSystem` | `float YellowDuration = 3f` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1544 |
| `Z` | `ContourVertex` | `int X, Y, Z` | `YamaEngine/AI/NavMeshBaker.cs` | 608 |
| `Z` | `NavTile` | `int Z` | `YamaEngine/AI/NavigationSystem.cs` | 166 |
| `ZoneGraph` | `MassBehaviorContext` | `ZoneGraphSystem? ZoneGraph` | `YamaEngine/AI/MassCrowdSystem.cs` | 478 |
| `ZoneGraph` | `MassCrowdSystem` | `ZoneGraphSystem? ZoneGraph` | `YamaEngine/AI/MassCrowdSystem.cs` | 1520 |
| `ZoneGraphBuilder` | `ZoneGraphBuilder` | `ZoneGraphBuilder()` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1770 |
| `ZoneGraphBuilder` | `ZoneGraphBuilder` | `ZoneGraphBuilder(float hashCellSize) : this()` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1777 |
| `ZoneGraphData` | `ZoneGraphData` | `ZoneGraphData(float hashCellSize = 16f)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 699 |
| `ZoneGraphDebugger` | `ZoneGraphDebugger` | `ZoneGraphDebugger(ZoneGraphData graph)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1907 |
| `ZoneGraphSystem` | `ZoneGraphSystem` | `ZoneGraphSystem() : this(hashCellSize: 16f)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1219 |
| `ZoneGraphSystem` | `ZoneGraphSystem` | `ZoneGraphSystem(float hashCellSize)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1222 |
| `ZoneId` | `ZoneLane` | `int ZoneId` | `YamaEngine/AI/ZoneGraphSystem.cs` | 195 |
| `ZoneLane` | `ZoneLane` | `ZoneLane(int laneId, List<Vector3> splinePoints, float width,` | `YamaEngine/AI/ZoneGraphSystem.cs` | 205 |
| `ZoneLaneFollowing` | `ZoneLaneFollowing` | `ZoneLaneFollowing(ZoneGraphData graph)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1421 |
| `ZonePath` | `ZonePath` | `ZonePath()` | `YamaEngine/AI/ZoneGraphSystem.cs` | 945 |
| `ZonePath` | `ZonePath` | `ZonePath(List<int> laneIds, ZoneGraphData graph)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 953 |
| `ZonePathfinder` | `ZonePathfinder` | `ZonePathfinder(ZoneGraphData graph)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1037 |
| `ZoneShape` | `ZoneShape` | `ZoneShape(int shapeId, List<Vector3> points, ZoneTag tags)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 443 |
| `ZoneSpatialHash` | `ZoneSpatialHash` | `ZoneSpatialHash(float cellSize = 16f)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 536 |
| `ZoneTrafficSystem` | `ZoneTrafficSystem` | `ZoneTrafficSystem(ZoneGraphData graph)` | `YamaEngine/AI/ZoneGraphSystem.cs` | 1552 |
| `_currentChildIndex` | `BTComposite` | `int _currentChildIndex = 0` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 662 |
| `_initialized` | `BTNode` | `bool _initialized` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 561 |
| `agent` | `BlackboardEntry` | `bool IsSynced; // 是否需要同步到其他 agent` | `YamaEngine/AI/BehaviorTreeV2.cs` | 61 |
| `bAlwaysTick` | `StateTreeState` | `bool bAlwaysTick` | `YamaEngine/AI/StateTreeSystem.cs` | 1226 |
| `bCanTransition` | `StateTreeTransition` | `bool bCanTransition = true` | `YamaEngine/AI/StateTreeSystem.cs` | 1177 |
| `bCheckSelf` | `TagCondition` | `bool bCheckSelf` | `YamaEngine/AI/StateTreeSystem.cs` | 986 |
| `bEnabled` | `StateTreeComponent` | `bool bEnabled` | `YamaEngine/AI/StateTreeSystem.cs` | 1767 |
| `bIsActive` | `StateTreeTask` | `bool bIsActive` | `YamaEngine/AI/StateTreeSystem.cs` | 189 |
| `bLoop` | `PlayAnimationStateTask` | `bool bLoop` | `YamaEngine/AI/StateTreeSystem.cs` | 582 |
| `bPaused` | `StateTreeAsset` | `bool bPaused` | `YamaEngine/AI/StateTreeSystem.cs` | 1269 |
| `bPaused` | `StateTreeDebugSnapshot` | `bool bPaused` | `YamaEngine/AI/StateTreeSystem.cs` | 2032 |
| `bPaused` | `StateTreeInstance` | `bool bPaused` | `YamaEngine/AI/StateTreeSystem.cs` | 1381 |
| `bStarted` | `StateTreeDebugSnapshot` | `bool bStarted` | `YamaEngine/AI/StateTreeSystem.cs` | 2029 |
| `bStarted` | `StateTreeInstance` | `bool bStarted` | `YamaEngine/AI/StateTreeSystem.cs` | 1378 |
| `bTrackTarget` | `LookAtTask` | `bool bTrackTarget = true` | `YamaEngine/AI/StateTreeSystem.cs` | 634 |
| `class` | `GOAPContext` | `T? GetMemory<T>(string key) where T : class` | `YamaEngine/AI/GOAPPlanner.cs` | 245 |
| `class` | `NullableExtensions` | `static void Let<T>(this T value, Action<T> action) where T : class` | `YamaEngine/AI/NavMeshBaker.cs` | 1275 |
| `class` | `UtilityAIContext` | `T? GetMemory<T>(string key) where T : class` | `YamaEngine/AI/UtilityAISystem.cs` | 346 |
| `color` | `PerceptionDebugDraw` | `Action<Vector3, Vector3, Vector3>? DrawLine;     // from, to, color` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 648 |
| `color` | `PerceptionDebugDraw` | `Action<Vector3, float, Vector3>? DrawSphere;     // center, radius, color` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 649 |
| `color` | `PerceptionDebugDraw` | `Action<Vector3, string, Vector3>? DrawText;      // pos, text, color` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 650 |
| `f` | `AStarNode` | `float Total;  // f = g + h` | `YamaEngine/AI/NavMeshQueryReal.cs` | 243 |
| `id` | `PerceptionStimulus` | `int OwnerId; // 拥有者 agent id` | `YamaEngine/AI/PerceptionSystem.cs` | 70 |
| `index` | `BakerCompactHeightfield` | `int[] CellStarts; // 每列起始 index` | `YamaEngine/AI/NavMeshBaker.cs` | 248 |
| `index` | `BakerCompactSpan` | `int Con0, Con1, Con2, Con3; // 邻接列 index (-1=无)` | `YamaEngine/AI/NavMeshBaker.cs` | 230 |
| `index` | `Blackboard` | `T? GetValue<T>(int index)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 223 |
| `key` | `GOAPState` | `T? GetValue<T>(string key)` | `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs` | 75 |
| `key` | `StateTreeStateData` | `object this[string key]` | `YamaEngine/AI/StateTreeSystem.cs` | 1139 |
| `keyName` | `BlackboardComponent` | `T? GetValue<T>(string keyName)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 501 |
| `name` | `Blackboard` | `T? GetValue<T>(string name)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 238 |
| `name` | `Blackboard` | `T? GetDynamicValue<T>(string name)` | `YamaEngine/AI/BehaviorTreeSystem.cs` | 262 |
| `new` | `AABBOcclusionChecker` | `List<AABBObstacle> Obstacles = new()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 107 |
| `new` | `AgentGroup` | `List<int> AgentIds = new()` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 81 |
| `new` | `AttentionSystem` | `readonly List<AttentionEntry> Entries = new()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 593 |
| `new` | `BTNodeV2` | `readonly List<BTNodeV2> Children = new()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 118 |
| `new` | `BTWeightedRandomSelector` | `List<float> Weights = new()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 395 |
| `new` | `BakedNavMeshData` | `readonly List<Vector3> PolyVertices = new()` | `YamaEngine/AI/NavMeshBaker.cs` | 640 |
| `new` | `BakerContour` | `List<ContourVertex> Vertices = new()` | `YamaEngine/AI/NavMeshBaker.cs` | 617 |
| `new` | `BehaviorTreeV2` | `Blackboard Blackboard = new()` | `YamaEngine/AI/BehaviorTreeV2.cs` | 921 |
| `new` | `BoidFlock` | `List<Boid> Boids = new()` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 47 |
| `new` | `CompositeNode` | `List<BehaviorNode> Children = new()` | `YamaEngine/AI/BehaviorTreeBuilder.cs` | 106 |
| `new` | `CrowdAgent` | `List<Vector3> Corridor = new()` | `YamaEngine/AI/NavigationSystem.cs` | 747 |
| `new` | `CrowdDebugData` | `List<(Vector3 pos, float radius)> AgentCircles = new()` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 797 |
| `new` | `CrowdDebugData` | `List<(Vector3 from, Vector3 to)> VelocityLines = new()` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 798 |
| `new` | `CrowdDebugData` | `List<(Vector3 from, Vector3 to)> DesiredVelocityLines = new()` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 799 |
| `new` | `CrowdDebugData` | `List<(Vector3 p1, Vector3 p2)> Obstacles = new()` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 800 |
| `new` | `CrowdDebugData` | `List<(Vector3 pos, int count)> NeighborLinks = new()` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 801 |
| `new` | `CrowdDebugData` | `List<(Vector3 pos, float density)> DensityHeatmap = new()` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 802 |
| `new` | `DamageSense` | `List<(int sourceId, float damage, Vector3 position, float time)> PendingDamage = new()` | `YamaEngine/AI/PerceptionSystem.cs` | 438 |
| `new` | `DetailedMesh` | `List<Vector3> Vertices = new()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 223 |
| `new` | `DetailedMesh` | `List<int> Triangles = new()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 225 |
| `new` | `DetailedMesh` | `List<int> PolyMeshBases = new()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 227 |
| `new` | `DetailedMesh` | `List<int> PolyMeshTris = new()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 229 |
| `new` | `EnhancedPerceptionComponent` | `PerceptionFilter Filter = new()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 662 |
| `new` | `EnhancedPerceptionComponent` | `PerceptionMemorySystem Memory = new()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 663 |
| `new` | `EnhancedPerceptionComponent` | `AttentionSystem Attention = new()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 664 |
| `new` | `EnhancedPerceptionComponent` | `List<EnhancedSense> Senses = new()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 665 |
| `new` | `EnhancedPerceptionComponent` | `List<EnhancedPerceptionTarget> Targets = new()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 666 |
| `new` | `FlockingBehaviorBase` | `List<SteeringAgent> Neighbors = new()` | `YamaEngine/AI/SteeringSystem.cs` | 430 |
| `new` | `FormationDebugData` | `List<(Vector3 pos, int formationId)> FormationCenters = new()` | `YamaEngine/AI/FormationSystem.cs` | 694 |
| `new` | `FormationDebugData` | `List<(Vector3 pos, int agentId, int formationId)> Slots = new()` | `YamaEngine/AI/FormationSystem.cs` | 695 |
| `new` | `FormationDebugData` | `List<(Vector3 from, Vector3 to)> FormationOutlines = new()` | `YamaEngine/AI/FormationSystem.cs` | 696 |
| `new` | `FormationTemplate` | `List<FormationSlot> Slots = new()` | `YamaEngine/AI/FormationSystem.cs` | 38 |
| `new` | `FormationTemplate` | `Vector3 CenterOffset = new(0, 0, -1f)` | `YamaEngine/AI/FormationSystem.cs` | 46 |
| `new` | `GOAPActionV2` | `WorldState Preconditions = new()` | `YamaEngine/AI/GOAPPlanner.cs` | 133 |
| `new` | `GOAPActionV2` | `WorldState Effects = new()` | `YamaEngine/AI/GOAPPlanner.cs` | 135 |
| `new` | `GOAPContext` | `Dictionary<string, object> Memory = new()` | `YamaEngine/AI/GOAPPlanner.cs` | 235 |
| `new` | `GOAPContext` | `List<SmartObjectRef> AvailableSmartObjects = new()` | `YamaEngine/AI/GOAPPlanner.cs` | 237 |
| `new` | `GOAPGoalV2` | `WorldState DesiredState = new()` | `YamaEngine/AI/GOAPPlanner.cs` | 186 |
| `new` | `GeneratedNavMesh` | `Dictionary<byte, float> AreaCosts = new()` | `YamaEngine/AI/NavMeshGenerator.cs` | 219 |
| `new` | `GeneratedNavMesh` | `Dictionary<long, List<int>> SpatialHash = new()` | `YamaEngine/AI/NavMeshGenerator.cs` | 222 |
| `new` | `GeneratedNavMesh` | `Dictionary<int, (int Start, int Count)> DetailMeshRanges = new()` | `YamaEngine/AI/NavMeshGenerator.cs` | 230 |
| `new` | `HearingSense` | `List<PerceptionEvent> PendingEvents = new()` | `YamaEngine/AI/PerceptionSystem.cs` | 306 |
| `new` | `LLMBehaviorNode` | `List<LLMBehaviorNode> Children = new()` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1040 |
| `new` | `LLMConversation` | `List<LLMMessage> Messages = new()` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 134 |
| `new` | `LLMResponse` | `LLMUsage Usage = new()` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 118 |
| `new` | `MassGroup` | `List<int> Members = new()` | `YamaEngine/AI/MassCrowdSystem.cs` | 1053 |
| `new` | `NPCDialogueSystem` | `NPCPersona Persona = new()` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1199 |
| `new` | `NPCDialogueSystem` | `Dictionary<string, NPCMemoryEntry> Memory = new()` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1201 |
| `new` | `NavArea` | `Vector3 DebugColor = new(0.5f, 0.7f, 1f)` | `YamaEngine/AI/NavigationSystem.cs` | 29 |
| `new` | `NavMeshData` | `readonly Dictionary<(int x, int z), NavTile> Tiles = new()` | `YamaEngine/AI/NavigationSystem.cs` | 189 |
| `new` | `NavMeshData` | `readonly Dictionary<byte, NavArea> Areas = new()` | `YamaEngine/AI/NavigationSystem.cs` | 191 |
| `new` | `NavMeshData` | `readonly List<NavLink> Links = new()` | `YamaEngine/AI/NavigationSystem.cs` | 193 |
| `new` | `NavMeshData` | `readonly Dictionary<int, (int tileIdx, int polyIdx)> PolyRefMap = new()` | `YamaEngine/AI/NavigationSystem.cs` | 213 |
| `new` | `NavMeshTile` | `List<NavMeshLink> Links = new()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 268 |
| `new` | `NavMeshTile` | `List<TileBvhNode> BvhNodes = new()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 273 |
| `new` | `NavMeshTile` | `List<NavMeshOffMeshConnection> OffMeshCons = new()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 285 |
| `new` | `NavMeshTile` | `List<NavMeshBVNode> BVTree = new()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 287 |
| `new` | `NavPoly` | `readonly List<int> VertIndices = new()` | `YamaEngine/AI/NavigationSystem.cs` | 97 |
| `new` | `NavPoly` | `readonly List<int> NeighborPolys = new()` | `YamaEngine/AI/NavigationSystem.cs` | 99 |
| `new` | `NavQueryFilter` | `readonly Dictionary<byte, float> AreaCosts = new()` | `YamaEngine/AI/NavigationSystem.cs` | 281 |
| `new` | `NavTile` | `readonly List<Vector3> Vertices = new()` | `YamaEngine/AI/NavigationSystem.cs` | 172 |
| `new` | `NavTile` | `readonly List<NavPoly> Polys = new()` | `YamaEngine/AI/NavigationSystem.cs` | 174 |
| `new` | `NavTile` | `readonly List<NavLink> Links = new()` | `YamaEngine/AI/NavigationSystem.cs` | 176 |
| `new` | `ObstacleAvoidanceBehavior` | `List<SteeringObstacle> Obstacles = new()` | `YamaEngine/AI/SteeringSystem.cs` | 316 |
| `new` | `PathFollowBehavior` | `List<Vector3> Path = new()` | `YamaEngine/AI/SteeringSystem.cs` | 559 |
| `new` | `PathResult` | `List<int> Nodes = new();        // 经过的节点 id` | `YamaEngine/AI/PathfindingSystem.cs` | 57 |
| `new` | `PathResult` | `List<Vector3> Waypoints = new();// 世界坐标路径点` | `YamaEngine/AI/PathfindingSystem.cs` | 58 |
| `new` | `PerceptionFilter` | `AABBOcclusionChecker Occlusion = new()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 196 |
| `new` | `PerceptionMemorySystem` | `ShortTermMemory ShortTerm = new()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 552 |
| `new` | `PerceptionMemorySystem` | `LongTermMemory LongTerm = new()` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 553 |
| `new` | `QuestSpec` | `List<QuestObjective> Objectives = new()` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1262 |
| `new` | `SmartObjectEntry` | `List<SmartObjectSlot> Slots = new()` | `YamaEngine/AI/SmartObjectsSystem.cs` | 241 |
| `new` | `SmellSense` | `Dictionary<long, (float intensity, float timestamp)> SmellGrid = new()` | `YamaEngine/AI/PerceptionSystem.cs` | 371 |
| `new` | `StateTreeAsset` | `readonly Dictionary<string, StateTreeState> States = new()` | `YamaEngine/AI/StateTreeSystem.cs` | 1263 |
| `new` | `StateTreeAsset` | `readonly List<string> StateOrder = new()` | `YamaEngine/AI/StateTreeSystem.cs` | 1272 |
| `new` | `StateTreeState` | `readonly List<StateTreeTask> Tasks = new()` | `YamaEngine/AI/StateTreeSystem.cs` | 1213 |
| `new` | `StateTreeState` | `readonly List<StateTreeTransition> Transitions = new()` | `YamaEngine/AI/StateTreeSystem.cs` | 1216 |
| `new` | `StateTreeState` | `readonly List<StateTreeCondition> EnterConditions = new()` | `YamaEngine/AI/StateTreeSystem.cs` | 1219 |
| `new` | `StateTreeStateData` | `readonly Dictionary<string, object> CustomData = new()` | `YamaEngine/AI/StateTreeSystem.cs` | 1118 |
| `new` | `StateTreeTransition` | `readonly List<StateTreeCondition> Conditions = new()` | `YamaEngine/AI/StateTreeSystem.cs` | 1162 |
| `new` | `SwarmCommander` | `List<SwarmAgent> Agents = new()` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 625 |
| `new` | `SwarmCommander` | `SwarmFormation Formation = new()` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 626 |
| `new` | `SwarmFormation` | `List<SwarmFormationSlot> Slots = new()` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 359 |
| `new` | `SwarmFormation` | `List<Vector3> CustomOffsets = new()` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 360 |
| `new` | `TileBvhNode` | `List<int> PolyIds = new()` | `YamaEngine/AI/AdvancedNavigationSystem.cs` | 368 |
| `new` | `UtilityAIContext` | `Dictionary<string, float> Variables = new()` | `YamaEngine/AI/UtilityAISystem.cs` | 336 |
| `new` | `UtilityAIContext` | `Dictionary<string, object> Memory = new()` | `YamaEngine/AI/UtilityAISystem.cs` | 338 |
| `new` | `UtilityAction` | `List<Consideration> Considerations = new()` | `YamaEngine/AI/UtilityAISystem.cs` | 177 |
| `new` | `WallAvoidanceBehavior` | `List<SteeringWall> Walls = new()` | `YamaEngine/AI/SteeringSystem.cs` | 368 |
| `new` | `WanderBehavior` | `Vector3 WanderTarget = new(0, 0, 1)` | `YamaEngine/AI/SteeringSystem.cs` | 209 |
| `new` | `WaveModifier` | `Vector3 Axis = new(0, 1, 0)` | `YamaEngine/AI/FormationSystem.cs` | 300 |
| `operator` | `SlotRef` | `static bool operator ==(SlotRef a, SlotRef b)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 135 |
| `operator` | `SlotRef` | `static bool operator !=(SlotRef a, SlotRef b)` | `YamaEngine/AI/SmartObjectsSystem.cs` | 136 |
| `p` | `NavMeshPoly` | `static implicit operator NavMeshPoly?(NavPoly p)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 86 |
| `rB` | `VelocityObstacle` | `float CombinedRadius; // rA + rB` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 101 |
| `上次交互摘要` | `NPCMemoryEntry` | `string Summary;       // 上次交互摘要` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1162 |
| `世界原点对应的网格坐标` | `FlowField` | `readonly Vector2 Origin; // 世界原点对应的网格坐标` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 202 |
| `个` | `SightConfig` | `bool DetectNearestFraction; // 只识别最近的 N 个` | `YamaEngine/AI/PerceptionSystem.cs` | 156 |
| `中心点` | `ResponseCurve` | `float Center;      // 中心点(0.5=中点)` | `YamaEngine/AI/UtilityAISystem.cs` | 52 |
| `从盟友指向敌人` | `BattleLine` | `Vector3 Direction;    // 从盟友指向敌人` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 128 |
| `从目标扩散的累积代价` | `FlowField` | `readonly float[] IntegrationField; // 从目标扩散的累积代价` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 204 |
| `从起点到此节点的代价` | `AStarNode` | `float Cost;   // g: 从起点到此节点的代价` | `YamaEngine/AI/NavMeshQueryReal.cs` | 241 |
| `代理半径` | `VoxelizationConfig` | `float WalkableRadius = 0.6f;     // 代理半径 (用于侵蚀)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 212 |
| `任意用户数据` | `BTContext` | `object? AgentObject; // 任意用户数据` | `YamaEngine/AI/BehaviorTreeV2.cs` | 885 |
| `估计附近的盟友数` | `ThreatAssessment` | `int EstimatedAllies;      // 估计附近的盟友数` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 113 |
| `体型` | `EnhancedPerceptionTarget` | `float Size = 1f;         // 体型 (影响可探测性)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 61 |
| `分配的注意力` | `AttentionEntry` | `float Attention;     // 分配的注意力 (0~1)` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 580 |
| `到终点的启发估计` | `AStarNode` | `float Heuristic; // h: 到终点的启发估计` | `YamaEngine/AI/NavMeshQueryReal.cs` | 242 |
| `区域` | `NavMeshOffMeshConnection` | `byte Area;             // 区域` | `YamaEngine/AI/NavMeshQueryReal.cs` | 120 |
| `区域ID` | `CompactSpan` | `int Reg;        // 区域ID` | `YamaEngine/AI/NavMeshBakingReal.cs` | 346 |
| `区域ID` | `Contour` | `int Reg;              // 区域ID` | `YamaEngine/AI/NavMeshBakingReal.cs` | 419 |
| `区域ID` | `Span` | `int Area;         // 区域ID (RC_NULL_AREA = 不可行走)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 283 |
| `区域类型` | `Contour` | `int Area;             // 区域类型` | `YamaEngine/AI/NavMeshBakingReal.cs` | 420 |
| `区域类型` | `NavMeshPoly` | `byte Area;                 // 区域类型` | `YamaEngine/AI/NavMeshQueryReal.cs` | 82 |
| `半平面上的一个点` | `ORCASolver` | `Vector3 Point;     // 半平面上的一个点` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 357 |
| `半平面上的点` | `ORCAPlane` | `Vector2 Point;   // 半平面上的点` | `YamaEngine/AI/CrowdSimulationReal.cs` | 34 |
| `半平面到原点的有符号距离` | `ORCAPlane` | `float Distance;  // 半平面到原点的有符号距离 (c)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 36 |
| `半平面方向` | `ORCASolver` | `Vector3 Direction; // 半平面方向(法线转 90 度)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 358 |
| `半平面法线` | `ORCAPlane` | `Vector2 Normal;  // 半平面法线 (指向可行侧)` | `YamaEngine/AI/CrowdSimulationReal.cs` | 35 |
| `半径` | `CrowdAgentParams` | `float Radius;              // 半径` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 35 |
| `可行走的区域` | `CrowdAgentParams` | `byte AreaMask;              // 可行走的区域` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 46 |
| `听觉范围` | `HearingConfig` | `float HearingRange;    // 听觉范围` | `YamaEngine/AI/PerceptionSystem.cs` | 174 |
| `启发值` | `GOAPNode` | `float H; // 启发值` | `YamaEngine/AI/GOAPPlanner.cs` | 270 |
| `周边视野角度` | `SightConfig` | `float PeripheralVisionAngle; // 周边视野角度` | `YamaEngine/AI/PerceptionSystem.cs` | 153 |
| `周边视野识别阈值` | `SightConfig` | `float PeripheralVisionThreshold; // 周边视野识别阈值(0~1)` | `YamaEngine/AI/PerceptionSystem.cs` | 154 |
| `嗅觉范围` | `SmellConfig` | `float SmellRange;     // 嗅觉范围` | `YamaEngine/AI/PerceptionSystem.cs` | 189 |
| `噪声阈值` | `HearingConfig` | `float NoiseThreshold;  // 噪声阈值` | `YamaEngine/AI/PerceptionSystem.cs` | 175 |
| `在堆中的索引` | `AStarNode` | `int HeapIdx; // 在堆中的索引` | `YamaEngine/AI/NavMeshQueryReal.cs` | 245 |
| `多边形数量` | `PolyMesh` | `int Npolys;        // 多边形数量` | `YamaEngine/AI/NavMeshBakingReal.cs` | 444 |
| `多边形索引或子节点索引` | `NavMeshBVNode` | `int I;                // 多边形索引或子节点索引` | `YamaEngine/AI/NavMeshQueryReal.cs` | 107 |
| `失去视野距离` | `SightConfig` | `float LoseSightRadius;    // 失去视野距离(通常大于 SightRadius)` | `YamaEngine/AI/PerceptionSystem.cs` | 150 |
| `字段` | `LLMMessage` | `string? Name;          // 部分平台支持 name 字段` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 89 |
| `字段` | `SSEEvent` | `readonly string Event;   // event: 字段` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 243 |
| `字段` | `SSEEvent` | `readonly string Data;    // data: 字段` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 244 |
| `完成期限` | `TacticalObjective` | `float Deadline;      // 完成期限` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 161 |
| `实体名` | `NPCMemoryEntry` | `string Subject;       // 玩家ID/实体名` | `YamaEngine/AI/LLMIntelligenceSystem.cs` | 1161 |
| `宽度` | `ResponseCurve` | `float Width;       // 宽度(Gaussian 用)` | `YamaEngine/AI/UtilityAISystem.cs` | 54 |
| `属于哪个多边形` | `FunnelPortal` | `int PolyIndex; // 该 portal 属于哪个多边形` | `YamaEngine/AI/PathSmoother.cs` | 35 |
| `已花费代价` | `GOAPNode` | `float G; // 已花费代价` | `YamaEngine/AI/GOAPPlanner.cs` | 269 |
| `底部Y` | `CompactSpan` | `int Y;          // 底部Y (合并后)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 345 |
| `底部体素Y` | `Span` | `int YMin;         // 底部体素Y` | `YamaEngine/AI/NavMeshBakingReal.cs` | 281 |
| `度` | `CoverPoint` | `float CoverageAngle;  // 度` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 80 |
| `总顶点数` | `Contour` | `int Nverts;           // 总顶点数` | `YamaEngine/AI/NavMeshBakingReal.cs` | 423 |
| `战线宽度` | `BattleLine` | `float Width;          // 战线宽度` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 129 |
| `战线紧张度` | `BattleLine` | `float Tension;        // 战线紧张度(0~1)` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 132 |
| `找不到终点时返回最接近的路径` | `PathfindingOptions` | `bool ReturnPartialPath;  // 找不到终点时返回最接近的路径` | `YamaEngine/AI/PathfindingSystem.cs` | 84 |
| `指数` | `ResponseCurve` | `float Exponent;    // 指数(曲线弯曲程度)` | `YamaEngine/AI/UtilityAISystem.cs` | 51 |
| `接近` | `PathfindingOptions` | `float PartialPathThreshold; // 离终点多近算"接近"` | `YamaEngine/AI/PathfindingSystem.cs` | 85 |
| `掩体法线` | `CoverPoint` | `Vector3 Normal;       // 掩体法线(指向受保护的方向)` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 74 |
| `掩体高度` | `CoverPoint` | `float Height;         // 掩体高度` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 78 |
| `数` | `BakerCompactHeightfield` | `int[] CellCounts; // 每列 span 数` | `YamaEngine/AI/NavMeshBaker.cs` | 247 |
| `斜率` | `ResponseCurve` | `float Slope;       // 斜率` | `YamaEngine/AI/UtilityAISystem.cs` | 50 |
| `方向` | `NavMeshOffMeshConnection` | `byte Side;             // 方向` | `YamaEngine/AI/NavMeshQueryReal.cs` | 117 |
| `方向0` | `CompactSpan` | `int Conn0;      // 方向0 (北) 的邻居span索引, -1=无连接` | `YamaEngine/AI/NavMeshBakingReal.cs` | 348 |
| `方向1` | `CompactSpan` | `int Conn1;      // 方向1 (东)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 349 |
| `方向2` | `CompactSpan` | `int Conn2;      // 方向2 (南)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 350 |
| `方向3` | `CompactSpan` | `int Conn3;      // 方向3 (西)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 351 |
| `是否为当前焦点` | `AttentionEntry` | `bool IsFocus;        // 是否为当前焦点` | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 581 |
| `是否使用周边视觉` | `SightConfig` | `bool UsePeripheralVision; // 是否使用周边视觉` | `YamaEngine/AI/PerceptionSystem.cs` | 152 |
| `是否参与避障` | `CrowdAgentParams` | `bool AvoidCollisions;      // 是否参与避障` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 44 |
| `是否在侧翼` | `ThreatAssessment` | `bool IsFlanking;          // 是否在侧翼` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 109 |
| `是否是洞` | `Contour` | `bool Hole;            // 是否是洞` | `YamaEngine/AI/NavMeshBakingReal.cs` | 424 |
| `暴露在敌人视野下的时间` | `FlankingRoute` | `float ExposureTime; // 暴露在敌人视野下的时间` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 574 |
| `最大加速度` | `CrowdAgentParams` | `float MaxAcceleration;     // 最大加速度` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 37 |
| `最大速度` | `CrowdAgentParams` | `float MaxSpeed;            // 最大速度` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 36 |
| `最大邻居数` | `CrowdAgentParams` | `int MaxNeighbors;          // 最大邻居数` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 39 |
| `标志` | `NavMeshOffMeshConnection` | `ushort Flags;          // 标志` | `YamaEngine/AI/NavMeshQueryReal.cs` | 119 |
| `标志` | `NavMeshPoly` | `ushort Flags;              // 标志` | `YamaEngine/AI/NavMeshQueryReal.cs` | 81 |
| `此距离内自动识别` | `SightConfig` | `float AutoSuccessRange;   // 此距离内自动识别` | `YamaEngine/AI/PerceptionSystem.cs` | 155 |
| `每个多边形的最大顶点数` | `PolyMesh` | `int Nvp;           // 每个多边形的最大顶点数` | `YamaEngine/AI/NavMeshBakingReal.cs` | 443 |
| `每个角度的最大可见距离` | `LineOfSightField` | `float[] Distances;          // 每个角度的最大可见距离` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 411 |
| `每条轮廓线的顶点数` | `Contour` | `List<int> Npoly;      // 每条轮廓线的顶点数` | `YamaEngine/AI/NavMeshBakingReal.cs` | 422 |
| `每格最佳移动方向` | `FlowField` | `readonly Vector2[] DirectionField;  // 每格最佳移动方向 (归一化)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 205 |
| `每格通行代价` | `FlowField` | `readonly float[] CostField;     // 每格通行代价 (>=1, 大值=障碍)` | `YamaEngine/AI/SwarmIntelligenceSystem.cs` | 203 |
| `气味残留衰减` | `SmellConfig` | `float DecayRate;      // 气味残留衰减` | `YamaEngine/AI/PerceptionSystem.cs` | 191 |
| `父多边形` | `NavMeshPoly` | `int Parent;                // 父多边形 (寻路时使用)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 83 |
| `用户ID` | `NavMeshOffMeshConnection` | `int UserID;            // 用户ID` | `YamaEngine/AI/NavMeshQueryReal.cs` | 118 |
| `相对周围的高度优势` | `VantagePoint` | `float HeightAdvantage;    // 相对周围的高度优势` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 277 |
| `碰撞解决系数` | `CrowdAgentParams` | `float CollisionResolveFactor; // 碰撞解决系数` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 42 |
| `第一个链接` | `NavMeshPoly` | `NavMeshPolyRef FirstLink; // 第一个链接` | `YamaEngine/AI/NavMeshQueryReal.cs` | 78 |
| `第一条腿方向` | `VelocityObstacle` | `Vector3 Leg1Dir;    // 第一条腿方向(单位)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 99 |
| `第二条腿方向` | `VelocityObstacle` | `Vector3 Leg2Dir;    // 第二条腿方向` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 100 |
| `紧急程度` | `EngagementDecision` | `float Urgency;       // 0~1, 紧急程度` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 194 |
| `细节三角形` | `PolyMeshDetail` | `List<int> Tris = new List<int>();         // 细节三角形 (3个顶点索引)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 458 |
| `细节顶点` | `PolyMeshDetail` | `List<float> Verts = new List<float>();    // 细节顶点 (x,y,z 世界坐标)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 457 |
| `能看到的区域采样点` | `VantagePoint` | `List<Vector3> VisibleAreas; // 能看到的区域采样点` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 278 |
| `能观察的面积比例` | `VantagePoint` | `float CoverageScore;      // 0~1, 能观察的面积比例` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 276 |
| `衰减系数` | `HearingConfig` | `float AttenuationFactor; // 衰减系数` | `YamaEngine/AI/PerceptionSystem.cs` | 176 |
| `视野开阔度` | `VantagePoint` | `float VisibilityScore;   // 0~1, 视野开阔度` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 275 |
| `视野角度` | `FlockingBehaviorBase` | `float ViewAngle = 270f; // 视野角度(度)` | `YamaEngine/AI/SteeringSystem.cs` | 432 |
| `视野角度` | `SightConfig` | `float FieldOfView;        // 视野角度(度)` | `YamaEngine/AI/PerceptionSystem.cs` | 151 |
| `视野距离` | `SightConfig` | `float SightRadius;        // 视野距离` | `YamaEngine/AI/PerceptionSystem.cs` | 149 |
| `该列中的CompactSpan数量` | `CompactCell` | `int Count;  // 该列中的CompactSpan数量` | `YamaEngine/AI/NavMeshBakingReal.cs` | 339 |
| `该列中第一个CompactSpan在Spans列表中的索引` | `CompactCell` | `int Index;  // 该列中第一个CompactSpan在Spans列表中的索引` | `YamaEngine/AI/NavMeshBakingReal.cs` | 338 |
| `该目标能造成的伤害潜力` | `ThreatAssessment` | `float DamagePotential;    // 该目标能造成的伤害潜力` | `YamaEngine/AI/TacticalAnalysisSystem.cs` | 112 |
| `贪心更快但次优` | `PathfindingOptions` | `float HeuristicWeight;   // 启发函数权重，>1 贪心更快但次优` | `YamaEngine/AI/PathfindingSystem.cs` | 82 |
| `走廊分离` | `CrowdAgentParams` | `float LaneSeparation;      // 走廊分离(避免对撞)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 43 |
| `越大越好` | `CoverPoint` | `float Quality;        // 0~1, 越大越好` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 77 |
| `轮廓顶点` | `Contour` | `List<int> Verts;      // 轮廓顶点 (x,y为体素坐标(4倍), z为高度索引)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 421 |
| `连接半径` | `NavMeshOffMeshConnection` | `float Radius;          // 连接半径` | `YamaEngine/AI/NavMeshQueryReal.cs` | 116 |
| `连接终点` | `NavMeshOffMeshConnection` | `Vector3 PosEnd;       // 连接终点` | `YamaEngine/AI/NavMeshQueryReal.cs` | 115 |
| `连接起点` | `NavMeshOffMeshConnection` | `Vector3 PosStart;     // 连接起点` | `YamaEngine/AI/NavMeshQueryReal.cs` | 114 |
| `通过方向` | `ChokePoint` | `Vector3 Normal;       // 通过方向` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 352 |
| `通道宽度` | `ChokePoint` | `float Width;          // 通道宽度` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 353 |
| `通道长度` | `ChokePoint` | `float Length;         // 通道长度` | `YamaEngine/AI/SpatialReasoningSystem.cs` | 354 |
| `速度障碍时间范围` | `CrowdAgentParams` | `float TimeHorizon;         // 速度障碍时间范围(秒)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 40 |
| `避让静态障碍` | `CrowdAgentParams` | `bool AvoidStaticObstacles; // 避让静态障碍` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 45 |
| `邻居多边形索引` | `NavMeshPoly` | `int[] Neighbors = Array.Empty<int>(); // 邻居多边形索引 (最多6个)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 80 |
| `邻居查询距离` | `CrowdAgentParams` | `float NeighborDist;        // 邻居查询距离` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 38 |
| `阈值` | `ResponseCurve` | `float Threshold;   // 阈值(Step 用)` | `YamaEngine/AI/UtilityAISystem.cs` | 53 |
| `阈值` | `SmellConfig` | `float SmellThreshold; // 阈值` | `YamaEngine/AI/PerceptionSystem.cs` | 190 |
| `防卡死` | `PathfindingOptions` | `int MaxNodesExpanded;    // 上限，防卡死` | `YamaEngine/AI/PathfindingSystem.cs` | 83 |
| `障碍锥顶点` | `VelocityObstacle` | `Vector3 Apex;       // 障碍锥顶点(相对速度空间)` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 98 |
| `静态障碍时间范围` | `CrowdAgentParams` | `float TimeHorizonObstacle; // 静态障碍时间范围` | `YamaEngine/AI/CrowdSimulationSystem.cs` | 41 |
| `顶点` | `PolyMesh` | `List<int> Verts = new List<int>();        // 顶点 (每个顶点x,y=体素坐标, z=高度)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 439 |
| `顶点数量` | `PolyMesh` | `int Nverts;        // 顶点数量 (3倍, 因为每个顶点3个分量)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 445 |
| `顶点索引` | `NavMeshPoly` | `int[] Verts = Array.Empty<int>();    // 顶点索引 (最多6个)` | `YamaEngine/AI/NavMeshQueryReal.cs` | 79 |
| `顶部体素Y` | `Span` | `int YMax;         // 顶部体素Y (不含)` | `YamaEngine/AI/NavMeshBakingReal.cs` | 282 |
| `预计算用` | `GridGraph` | `int GoalX, GoalZ; // JPS 预计算用` | `YamaEngine/AI/PathfindingSystem.cs` | 887 |
