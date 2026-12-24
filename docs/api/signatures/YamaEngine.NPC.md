# 签名倒排索引 · `YamaEngine.NPC`

> 196 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 196 |
| 不同成员名 | 173 |
| 涉及类型 | 31 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Activate` | `NpcQuest` | `void Activate()` | `YamaEngine/NPC/NpcBrain.cs` | 458 |
| `Active` | `NpcQuestSystem` | `IEnumerable<NpcQuest> Active` | `YamaEngine/NPC/NpcBrain.cs` | 489 |
| `Activities` | `NpcSchedule` | `List<NpcScheduleActivity> Activities` | `YamaEngine/NPC/NpcSystem.cs` | 264 |
| `Activity` | `NpcSocialEvent` | `readonly NpcActivityKind Activity` | `YamaEngine/NPC/NpcBrain.cs` | 513 |
| `Add` | `NpcNeeds` | `void Add(NpcNeedType t, float delta)` | `YamaEngine/NPC/NpcBrain.cs` | 84 |
| `Add` | `NpcQuestSystem` | `NpcQuest Add(NpcQuest quest)` | `YamaEngine/NPC/NpcBrain.cs` | 481 |
| `AddAgent` | `PhysicsEmotionCrowdBridge` | `void AddAgent(MassEntityHandle handle)` | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 68 |
| `AddNpc` | `PhysicsEmotionCrowdBridge` | `void AddNpc(NpcCharacter npc)` | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 63 |
| `Advance` | `NpcQuest` | `void Advance(int amount = 1)` | `YamaEngine/NPC/NpcBrain.cs` | 464 |
| `AgentCount` | `PhysicsEmotionCrowdBridge` | `int AgentCount` | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 73 |
| `ApplyHeuristic` | `NpcBrain` | `NpcIntent ApplyHeuristic(string context)` | `YamaEngine/NPC/NpcBrain.cs` | 325 |
| `ApplyHeuristicWithPerception` | `NpcBrain` | `NpcIntent ApplyHeuristicWithPerception(string context, NpcPerception perception)` | `YamaEngine/NPC/NpcBrain.cs` | 345 |
| `ApplyIntent` | `NpcBrain` | `void ApplyIntent(NpcIntent intent)` | `YamaEngine/NPC/NpcBrain.cs` | 383 |
| `BTService_NpcBrain` | `BTService_NpcBrain` | `BTService_NpcBrain()` | `YamaEngine/NPC/NpcBrainWiring.cs` | 46 |
| `BTTask_NpcIntent` | `BTTask_NpcIntent` | `BTTask_NpcIntent()` | `YamaEngine/NPC/NpcBrainWiring.cs` | 69 |
| `Balanced` | `NpcPersonality` | `static NpcPersonality Balanced` | `YamaEngine/NPC/NpcSystem.cs` | 47 |
| `BindCrowd` | `PhysicsEmotionCrowdBridge` | `void BindCrowd(CrowdRenderingSystem crowd)` | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 60 |
| `BindPhysics` | `PhysicsEmotionCrowdBridge` | `void BindPhysics(RealPhysicsEngine physics)` | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 58 |
| `Brain` | `NpcBrainKeys` | `const string Brain = "NpcBrain";           // 黑板动态键：NpcBrain 引用` | `YamaEngine/NPC/NpcBrainWiring.cs` | 24 |
| `BuildConversation` | `NpcDialogue` | `LLMConversation BuildConversation(NpcCharacter npc, string playerName)` | `YamaEngine/NPC/NpcSystem.cs` | 312 |
| `BuildIntentPrompt` | `NpcBrain` | `string BuildIntentPrompt(string context)` | `YamaEngine/NPC/NpcBrain.cs` | 200 |
| `BuildSystemPrompt` | `NpcDialogue` | `string BuildSystemPrompt(NpcCharacter npc, string playerName)` | `YamaEngine/NPC/NpcSystem.cs` | 322 |
| `Capacity` | `NpcMemory` | `int Capacity` | `YamaEngine/NPC/NpcSystem.cs` | 154 |
| `Center` | `ExplosionEvent` | `readonly Vector3 Center` | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 27 |
| `Change` | `NpcRelationship` | `void Change(float delta)` | `YamaEngine/NPC/NpcSystem.cs` | 219 |
| `Characters` | `NpcWorld` | `IReadOnlyList<NpcCharacter> Characters` | `YamaEngine/NPC/NpcSystem.cs` | 441 |
| `Configure` | `NpcDecisionSystem` | `void Configure(NpcWorld world, LLMClient? llm = null, NpcSocialSimulation? socialSim = null)` | `YamaEngine/NPC/NpcDecisionSystem.cs` | 62 |
| `Contains` | `NpcScheduleActivity` | `bool Contains(float hour)` | `YamaEngine/NPC/NpcSystem.cs` | 254 |
| `Content` | `NpcMemoryEntry` | `string Content = "";      // 内容` | `YamaEngine/NPC/NpcSystem.cs` | 142 |
| `ConverseAsync` | `NpcToNpcConversation` | `async Task<NpcDialogueResult> ConverseAsync(` | `YamaEngine/NPC/NpcBrain.cs` | 652 |
| `CrowdArousalBoost` | `PhysicsEmotionCrowdBridge` | `float CrowdArousalBoost` | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 55 |
| `CrowdPushScale` | `PhysicsEmotionCrowdBridge` | `float CrowdPushScale` | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 53 |
| `CurrentActivity` | `NpcCharacter` | `NpcActivityKind CurrentActivity(float hour)` | `YamaEngine/NPC/NpcSystem.cs` | 405 |
| `CurrentIntent` | `NpcBrain` | `NpcIntent? CurrentIntent` | `YamaEngine/NPC/NpcBrain.cs` | 186 |
| `DecayPerHour` | `NpcRelationship` | `float DecayPerHour` | `YamaEngine/NPC/NpcSystem.cs` | 215 |
| `DecayRate` | `NpcEmotionState` | `float DecayRate` | `YamaEngine/NPC/NpcSystem.cs` | 86 |
| `DecideAsync` | `NpcBrain` | `async Task<NpcIntent?> DecideAsync(string context, LLMClient client, CancellationToken ct = default)` | `YamaEngine/NPC/NpcBrain.cs` | 304 |
| `DecisionCooldown` | `NpcDecisionSystem` | `float DecisionCooldown` | `YamaEngine/NPC/NpcDecisionSystem.cs` | 45 |
| `Default` | `NpcSchedule` | `static NpcSchedule Default()` | `YamaEngine/NPC/NpcSystem.cs` | 266 |
| `DefaultHour` | `NpcWorld` | `const float DefaultHour = 8f` | `YamaEngine/NPC/NpcSystem.cs` | 438 |
| `Describe` | `NpcNeeds` | `string Describe()` | `YamaEngine/NPC/NpcBrain.cs` | 156 |
| `Describe` | `NpcPerception` | `string Describe()` | `YamaEngine/NPC/NpcSystem.cs` | 535 |
| `Describe` | `NpcPersonality` | `string Describe()` | `YamaEngine/NPC/NpcSystem.cs` | 55 |
| `Describe` | `NpcRelationship` | `string Describe()` | `YamaEngine/NPC/NpcSystem.cs` | 233 |
| `Description` | `NpcQuest` | `string Description` | `YamaEngine/NPC/NpcBrain.cs` | 446 |
| `Detonate` | `PhysicsEmotionCrowdBridge` | `int Detonate(in ExplosionEvent evt)` | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 79 |
| `Dialogue` | `NpcCharacter` | `NpcDialogue Dialogue` | `YamaEngine/NPC/NpcSystem.cs` | 385 |
| `Distance` | `NpcPerceivedEntity` | `float Distance` | `YamaEngine/NPC/NpcSystem.cs` | 475 |
| `Dominant` | `NpcEmotionState` | `NpcEmotionType Dominant` | `YamaEngine/NPC/NpcSystem.cs` | 106 |
| `DominantIntensity` | `NpcEmotionState` | `float DominantIntensity` | `YamaEngine/NPC/NpcSystem.cs` | 118 |
| `Drain` | `NpcSocialSimulation` | `IReadOnlyList<NpcSocialEvent> Drain()` | `YamaEngine/NPC/NpcBrain.cs` | 564 |
| `Emotion` | `NpcCharacter` | `NpcEmotionState Emotion` | `YamaEngine/NPC/NpcSystem.cs` | 382 |
| `EnableLLMDecision` | `NpcDecisionSystem` | `bool EnableLLMDecision` | `YamaEngine/NPC/NpcDecisionSystem.cs` | 48 |
| `EnableSocialConversation` | `NpcDecisionSystem` | `bool EnableSocialConversation` | `YamaEngine/NPC/NpcDecisionSystem.cs` | 51 |
| `EndHour` | `NpcScheduleActivity` | `readonly float StartHour, EndHour` | `YamaEngine/NPC/NpcSystem.cs` | 249 |
| `Entries` | `NpcMemory` | `IReadOnlyList<NpcMemoryEntry> Entries` | `YamaEngine/NPC/NpcSystem.cs` | 155 |
| `EventCooldownSeconds` | `NpcSocialSimulation` | `float EventCooldownSeconds` | `YamaEngine/NPC/NpcBrain.cs` | 528 |
| `ExecuteTask` | `BTTask_NpcIntent` | `override BTNodeState ExecuteTask(BTNodeContext ctx)` | `YamaEngine/NPC/NpcBrainWiring.cs` | 71 |
| `ExplosionEvent` | `ExplosionEvent` | `ExplosionEvent(Vector3 center, float radius, float force)` | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 31 |
| `Faction` | `NpcCharacter` | `string Faction` | `YamaEngine/NPC/NpcSystem.cs` | 377 |
| `Faction` | `NpcPerceivedEntity` | `string Faction` | `YamaEngine/NPC/NpcSystem.cs` | 473 |
| `Fail` | `NpcQuest` | `void Fail()` | `YamaEngine/NPC/NpcBrain.cs` | 471 |
| `FallbackToHeuristic` | `NpcBrain` | `bool FallbackToHeuristic` | `YamaEngine/NPC/NpcBrain.cs` | 191 |
| `FearScale` | `PhysicsEmotionCrowdBridge` | `float FearScale` | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 51 |
| `FieldOfViewHalfAngle` | `NpcPerception` | `float FieldOfViewHalfAngle` | `YamaEngine/NPC/NpcSystem.cs` | 493 |
| `Find` | `NpcQuestSystem` | `NpcQuest? Find(string id)` | `YamaEngine/NPC/NpcBrain.cs` | 487 |
| `Find` | `NpcWorld` | `NpcCharacter? Find(string name)` | `YamaEngine/NPC/NpcSystem.cs` | 453 |
| `Force` | `ExplosionEvent` | `readonly float Force` | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 29 |
| `From` | `NpcSocialEvent` | `readonly NpcCharacter From` | `YamaEngine/NPC/NpcBrain.cs` | 511 |
| `FromContext` | `NpcBrainResolver` | `static NpcBrain? FromContext(object? userData, Blackboard? blackboard)` | `YamaEngine/NPC/NpcBrainWiring.cs` | 36 |
| `GenerateAsync` | `NpcRoutineGenerator` | `async Task<NpcSchedule> GenerateAsync(NpcCharacter npc, CancellationToken ct = default)` | `YamaEngine/NPC/NpcBrain.cs` | 790 |
| `Get` | `NpcEmotionState` | `float Get(NpcEmotionType e)` | `YamaEngine/NPC/NpcSystem.cs` | 88 |
| `Get` | `NpcNeeds` | `float Get(NpcNeedType t)` | `YamaEngine/NPC/NpcBrain.cs` | 82 |
| `GetActivity` | `NpcSchedule` | `NpcActivityKind GetActivity(float hour)` | `YamaEngine/NPC/NpcSystem.cs` | 282 |
| `GetBrain` | `NpcDecisionSystem` | `NpcBrain? GetBrain(string name)` | `YamaEngine/NPC/NpcDecisionSystem.cs` | 176 |
| `GetPerception` | `NpcDecisionSystem` | `NpcPerception? GetPerception(string name)` | `YamaEngine/NPC/NpcDecisionSystem.cs` | 180 |
| `GetRelationship` | `NpcCharacter` | `NpcRelationship GetRelationship(string otherName)` | `YamaEngine/NPC/NpcSystem.cs` | 394 |
| `Goal` | `NpcBrain` | `Vector3 Goal` | `YamaEngine/NPC/NpcBrain.cs` | 187 |
| `GoalX` | `NpcBrainKeys` | `const string GoalX = "NpcGoalX"` | `YamaEngine/NPC/NpcBrainWiring.cs` | 26 |
| `GoalZ` | `NpcBrainKeys` | `const string GoalZ = "NpcGoalZ"` | `YamaEngine/NPC/NpcBrainWiring.cs` | 27 |
| `Health` | `NpcCharacter` | `float Health` | `YamaEngine/NPC/NpcSystem.cs` | 379 |
| `History` | `NpcDialogue` | `List<LLMMessage> History` | `YamaEngine/NPC/NpcSystem.cs` | 307 |
| `Hour` | `NpcSocialEvent` | `readonly float Hour` | `YamaEngine/NPC/NpcBrain.cs` | 514 |
| `Id` | `NpcQuest` | `string Id` | `YamaEngine/NPC/NpcBrain.cs` | 444 |
| `Importance` | `NpcMemoryEntry` | `float Importance = 1f;    // 0..1（重要记忆衰减更慢）` | `YamaEngine/NPC/NpcSystem.cs` | 144 |
| `Interact` | `NpcCharacter` | `void Interact(NpcCharacter other, float delta = 5f, NpcEmotionType mood = NpcEmotionType.Joy)` | `YamaEngine/NPC/NpcSystem.cs` | 408 |
| `InteractionRadius` | `NpcSocialSimulation` | `float InteractionRadius` | `YamaEngine/NPC/NpcBrain.cs` | 527 |
| `IsComplete` | `NpcQuest` | `bool IsComplete` | `YamaEngine/NPC/NpcBrain.cs` | 454 |
| `IsExecuting` | `NpcBrain` | `bool IsExecuting` | `YamaEngine/NPC/NpcBrain.cs` | 188 |
| `IsForgotten` | `NpcMemoryEntry` | `bool IsForgotten` | `YamaEngine/NPC/NpcSystem.cs` | 147 |
| `IsFriendly` | `NpcPerceivedEntity` | `bool IsFriendly` | `YamaEngine/NPC/NpcSystem.cs` | 477 |
| `IsFriendly` | `NpcRelationship` | `bool IsFriendly` | `YamaEngine/NPC/NpcSystem.cs` | 231 |
| `IsHostile` | `NpcPerceivedEntity` | `bool IsHostile` | `YamaEngine/NPC/NpcSystem.cs` | 476 |
| `IsHostile` | `NpcRelationship` | `bool IsHostile` | `YamaEngine/NPC/NpcSystem.cs` | 232 |
| `Kind` | `NpcMemoryEntry` | `NpcMemoryKind Kind` | `YamaEngine/NPC/NpcSystem.cs` | 140 |
| `Kind` | `NpcQuest` | `NpcQuestKind Kind` | `YamaEngine/NPC/NpcBrain.cs` | 447 |
| `Kind` | `NpcScheduleActivity` | `readonly NpcActivityKind Kind` | `YamaEngine/NPC/NpcSystem.cs` | 248 |
| `LastDecisionReason` | `NpcBrain` | `string LastDecisionReason` | `YamaEngine/NPC/NpcBrain.cs` | 189 |
| `Lines` | `NpcDialogueResult` | `List<(string Speaker, string Line)> Lines` | `YamaEngine/NPC/NpcBrain.cs` | 630 |
| `MaxHistory` | `NpcDialogue` | `int MaxHistory` | `YamaEngine/NPC/NpcSystem.cs` | 308 |
| `MaxTurns` | `NpcToNpcConversation` | `int MaxTurns` | `YamaEngine/NPC/NpcBrain.cs` | 643 |
| `Memory` | `NpcCharacter` | `NpcMemory Memory` | `YamaEngine/NPC/NpcSystem.cs` | 383 |
| `MostUrgent` | `NpcNeeds` | `(NpcNeedType Need, float Urgency) MostUrgent(NpcPersonality personality)` | `YamaEngine/NPC/NpcBrain.cs` | 131 |
| `Name` | `NpcCharacter` | `string Name` | `YamaEngine/NPC/NpcSystem.cs` | 375 |
| `Name` | `NpcPerceivedEntity` | `string Name` | `YamaEngine/NPC/NpcSystem.cs` | 472 |
| `NameOf` | `NpcActivityKindExtension` | `static string NameOf(NpcActivityKind kind)` | `YamaEngine/NPC/NpcBrain.cs` | 760 |
| `NameOf` | `NpcEmotionState` | `static string NameOf(NpcEmotionType e)` | `YamaEngine/NPC/NpcSystem.cs` | 121 |
| `NameOf` | `NpcSchedule` | `static string NameOf(NpcActivityKind k)` | `YamaEngine/NPC/NpcSystem.cs` | 290 |
| `NearestInteractable` | `NpcPerception` | `NpcPerceivedEntity? NearestInteractable` | `YamaEngine/NPC/NpcSystem.cs` | 531 |
| `NearestThreat` | `NpcPerception` | `NpcPerceivedEntity? NearestThreat` | `YamaEngine/NPC/NpcSystem.cs` | 527 |
| `Needs` | `NpcCharacter` | `NpcNeeds Needs` | `YamaEngine/NPC/NpcSystem.cs` | 390 |
| `NpcBrain` | `NpcBrain` | `NpcBrain(NpcCharacter npc, float moveSpeed = 3f)` | `YamaEngine/NPC/NpcBrain.cs` | 193 |
| `NpcCount` | `NpcDecisionSystem` | `int NpcCount` | `YamaEngine/NPC/NpcDecisionSystem.cs` | 57 |
| `NpcCount` | `PhysicsEmotionCrowdBridge` | `int NpcCount` | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 71 |
| `NpcDecisionSystem` | `NpcDecisionSystem` | `NpcDecisionSystem()` | `YamaEngine/NPC/NpcDecisionSystem.cs` | 59 |
| `NpcPersonality` | `NpcPersonality` | `NpcPersonality(float openness, float conscientiousness, float extraversion,` | `YamaEngine/NPC/NpcSystem.cs` | 37 |
| `NpcRelationship` | `NpcRelationship` | `NpcRelationship(float initial = 0f)` | `YamaEngine/NPC/NpcSystem.cs` | 217 |
| `NpcRoutineGenerator` | `NpcRoutineGenerator` | `NpcRoutineGenerator(LLMClient client)` | `YamaEngine/NPC/NpcBrain.cs` | 784 |
| `NpcScheduleActivity` | `NpcScheduleActivity` | `NpcScheduleActivity(NpcActivityKind kind, float start, float end)` | `YamaEngine/NPC/NpcSystem.cs` | 250 |
| `NpcSocialEvent` | `NpcSocialEvent` | `NpcSocialEvent(NpcCharacter from, NpcCharacter to, NpcActivityKind activity, float hour)` | `YamaEngine/NPC/NpcBrain.cs` | 515 |
| `NpcToNpcConversation` | `NpcToNpcConversation` | `NpcToNpcConversation(LLMClient client)` | `YamaEngine/NPC/NpcBrain.cs` | 646 |
| `Occupation` | `NpcCharacter` | `string Occupation` | `YamaEngine/NPC/NpcSystem.cs` | 376 |
| `OnCreate` | `NpcDecisionSystem` | `override void OnCreate()` | `YamaEngine/NPC/NpcDecisionSystem.cs` | 69 |
| `OnDestroy` | `NpcDecisionSystem` | `override void OnDestroy()` | `YamaEngine/NPC/NpcDecisionSystem.cs` | 75 |
| `OnQuestCompleted` | `NpcQuestSystem` | `event Action<NpcQuest>? OnQuestCompleted` | `YamaEngine/NPC/NpcBrain.cs` | 479 |
| `OnUpdate` | `NpcDecisionSystem` | `override void OnUpdate(float dt)` | `YamaEngine/NPC/NpcDecisionSystem.cs` | 81 |
| `ParseIntent` | `NpcBrain` | `static NpcIntent? ParseIntent(string? raw)` | `YamaEngine/NPC/NpcBrain.cs` | 278 |
| `PendingEvents` | `NpcSocialSimulation` | `IReadOnlyList<NpcSocialEvent> PendingEvents` | `YamaEngine/NPC/NpcBrain.cs` | 532 |
| `PerformService` | `BTService_NpcBrain` | `override void PerformService(BTNodeContext ctx)` | `YamaEngine/NPC/NpcBrainWiring.cs` | 48 |
| `Persona` | `NpcDialogue` | `string Persona` | `YamaEngine/NPC/NpcSystem.cs` | 309 |
| `Personality` | `NpcCharacter` | `NpcPersonality Personality` | `YamaEngine/NPC/NpcSystem.cs` | 381 |
| `Position` | `NpcCharacter` | `Vector3 Position` | `YamaEngine/NPC/NpcSystem.cs` | 378 |
| `Priority` | `NpcBrainKeys` | `const string Priority = "NpcPriority"` | `YamaEngine/NPC/NpcBrainWiring.cs` | 28 |
| `Progress` | `NpcQuest` | `int Progress` | `YamaEngine/NPC/NpcBrain.cs` | 450 |
| `ProgressRatio` | `NpcQuest` | `float ProgressRatio` | `YamaEngine/NPC/NpcBrain.cs` | 455 |
| `Push` | `NpcDialogue` | `void Push(string playerInput)` | `YamaEngine/NPC/NpcSystem.cs` | 335 |
| `PushAssistant` | `NpcDialogue` | `void PushAssistant(string reply)` | `YamaEngine/NPC/NpcSystem.cs` | 342 |
| `Quests` | `NpcQuestSystem` | `IReadOnlyList<NpcQuest> Quests` | `YamaEngine/NPC/NpcBrain.cs` | 478 |
| `Radius` | `ExplosionEvent` | `readonly float Radius` | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 28 |
| `Random` | `NpcPersonality` | `static NpcPersonality Random(Random rng)` | `YamaEngine/NPC/NpcSystem.cs` | 50 |
| `Reason` | `NpcBrainKeys` | `const string Reason = "NpcDecisionReason"` | `YamaEngine/NPC/NpcBrainWiring.cs` | 29 |
| `Recall` | `NpcMemory` | `IEnumerable<NpcMemoryEntry> Recall(string subject)` | `YamaEngine/NPC/NpcSystem.cs` | 194 |
| `Register` | `NpcWorld` | `NpcCharacter Register(NpcCharacter npc)` | `YamaEngine/NPC/NpcSystem.cs` | 444 |
| `RegisterNpc` | `NpcDecisionSystem` | `NpcCharacter RegisterNpc(NpcCharacter npc)` | `YamaEngine/NPC/NpcDecisionSystem.cs` | 184 |
| `Relation` | `NpcPerceivedEntity` | `NpcRelationship Relation` | `YamaEngine/NPC/NpcSystem.cs` | 474 |
| `RelationshipDelta` | `NpcDialogueResult` | `float RelationshipDelta` | `YamaEngine/NPC/NpcBrain.cs` | 631 |
| `RelationshipSensitivity` | `NpcToNpcConversation` | `float RelationshipSensitivity` | `YamaEngine/NPC/NpcBrain.cs` | 644 |
| `Remember` | `NpcMemory` | `void Remember(NpcMemoryKind kind, string subject, string content,` | `YamaEngine/NPC/NpcSystem.cs` | 157 |
| `Remove` | `NpcWorld` | `bool Remove(NpcCharacter npc)` | `YamaEngine/NPC/NpcSystem.cs` | 451 |
| `RemoveNpc` | `PhysicsEmotionCrowdBridge` | `void RemoveNpc(NpcCharacter npc)` | `YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs` | 65 |
| `ReportProgress` | `NpcQuestSystem` | `void ReportProgress(NpcQuestKind kind, string target, int amount = 1)` | `YamaEngine/NPC/NpcBrain.cs` | 492 |
| `Required` | `NpcQuest` | `int Required` | `YamaEngine/NPC/NpcBrain.cs` | 449 |
| `RespondAsync` | `NpcDialogue` | `async Task<LLMResponse> RespondAsync(NpcCharacter npc, string playerName,` | `YamaEngine/NPC/NpcSystem.cs` | 355 |
| `Reward` | `NpcQuest` | `string Reward` | `YamaEngine/NPC/NpcBrain.cs` | 451 |
| `Satisfy` | `NpcNeeds` | `void Satisfy(NpcNeedType t, float amount)` | `YamaEngine/NPC/NpcBrain.cs` | 153 |
| `Scan` | `NpcPerception` | `IReadOnlyList<NpcPerceivedEntity> Scan(NpcCharacter self, IReadOnlyList<NpcCharacter> others)` | `YamaEngine/NPC/NpcSystem.cs` | 502 |
| `Schedule` | `NpcCharacter` | `NpcSchedule Schedule` | `YamaEngine/NPC/NpcSystem.cs` | 384 |
| `SelectNeedDrivenIntent` | `NpcBrain` | `NpcIntent? SelectNeedDrivenIntent(NpcPerception? perception = null)` | `YamaEngine/NPC/NpcBrain.cs` | 221 |
| `Set` | `NpcNeeds` | `void Set(NpcNeedType t, float v)` | `YamaEngine/NPC/NpcBrain.cs` | 83 |
| `SightRange` | `NpcPerception` | `float SightRange` | `YamaEngine/NPC/NpcSystem.cs` | 491 |
| `State` | `NpcQuest` | `NpcQuestState State` | `YamaEngine/NPC/NpcBrain.cs` | 452 |
| `StateTreeTask_NpcIntent` | `StateTreeTask_NpcIntent` | `StateTreeTask_NpcIntent()` | `YamaEngine/NPC/NpcBrainWiring.cs` | 96 |
| `Stop` | `NpcBrain` | `void Stop()` | `YamaEngine/NPC/NpcBrain.cs` | 413 |
| `Strength` | `NpcMemoryEntry` | `float Strength = 1f;      // 0..1` | `YamaEngine/NPC/NpcSystem.cs` | 143 |
| `Subject` | `NpcMemoryEntry` | `string Subject = "";      // 关联主体（实体/事件）` | `YamaEngine/NPC/NpcSystem.cs` | 141 |
| `Success` | `NpcDialogueResult` | `bool Success` | `YamaEngine/NPC/NpcBrain.cs` | 632 |
| `Summarize` | `NpcMemory` | `string Summarize(int maxEntries = 5)` | `YamaEngine/NPC/NpcSystem.cs` | 198 |
| `Target` | `NpcQuest` | `string Target` | `YamaEngine/NPC/NpcBrain.cs` | 448 |
| `Tick` | `NpcBrain` | `void Tick(float deltaSeconds, Vector3? threatPosition = null)` | `YamaEngine/NPC/NpcBrain.cs` | 392 |
| `Tick` | `NpcCharacter` | `void Tick(float deltaSeconds)` | `YamaEngine/NPC/NpcSystem.cs` | 418 |
| `Tick` | `NpcEmotionState` | `void Tick(float deltaSeconds)` | `YamaEngine/NPC/NpcSystem.cs` | 98 |
| `Tick` | `NpcMemory` | `void Tick(float deltaSeconds)` | `YamaEngine/NPC/NpcSystem.cs` | 180 |
| `Tick` | `NpcNeeds` | `void Tick(NpcPersonality personality, NpcActivityKind currentActivity, float deltaHours)` | `YamaEngine/NPC/NpcBrain.cs` | 90 |
| `Tick` | `NpcRelationship` | `void Tick(float deltaSeconds)` | `YamaEngine/NPC/NpcSystem.cs` | 224 |
| `Tick` | `NpcWorld` | `void Tick(float deltaSeconds, float timeScale = 1f)` | `YamaEngine/NPC/NpcSystem.cs` | 457 |
| `Tick` | `StateTreeTask_NpcIntent` | `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | `YamaEngine/NPC/NpcBrainWiring.cs` | 98 |
| `TimeHours` | `NpcWorld` | `float TimeHours` | `YamaEngine/NPC/NpcSystem.cs` | 442 |
| `TimeUtc` | `NpcMemoryEntry` | `DateTime TimeUtc = DateTime.UtcNow` | `YamaEngine/NPC/NpcSystem.cs` | 145 |
| `Title` | `NpcQuest` | `string Title` | `YamaEngine/NPC/NpcBrain.cs` | 445 |
| `To` | `NpcSocialEvent` | `readonly NpcCharacter To` | `YamaEngine/NPC/NpcBrain.cs` | 512 |
| `ToString` | `NpcIntent` | `override string ToString()` | `YamaEngine/NPC/NpcBrain.cs` | 54 |
| `ToString` | `NpcPerceivedEntity` | `override string ToString()` | `YamaEngine/NPC/NpcSystem.cs` | 479 |
| `Trigger` | `NpcEmotionState` | `void Trigger(NpcEmotionType e, float intensity)` | `YamaEngine/NPC/NpcSystem.cs` | 91 |
| `TriggerThreatResponse` | `NpcPerception` | `bool TriggerThreatResponse(NpcCharacter self, float threatDist = 6f)` | `YamaEngine/NPC/NpcSystem.cs` | 556 |
| `Update` | `NpcSocialSimulation` | `void Update(NpcWorld world, float deltaSeconds, float hour)` | `YamaEngine/NPC/NpcBrain.cs` | 535 |
| `UpdateWithConversationAsync` | `NpcSocialSimulation` | `async Task UpdateWithConversationAsync(` | `YamaEngine/NPC/NpcBrain.cs` | 577 |
| `Value` | `NpcRelationship` | `float Value` | `YamaEngine/NPC/NpcSystem.cs` | 214 |
| `Visible` | `NpcPerception` | `IReadOnlyList<NpcPerceivedEntity> Visible` | `YamaEngine/NPC/NpcSystem.cs` | 495 |
| `WorldHour` | `NpcDecisionSystem` | `float WorldHour` | `YamaEngine/NPC/NpcDecisionSystem.cs` | 54 |
| `外向性` | `NpcPersonality` | `readonly float Extraversion;      // 外向性` | `YamaEngine/NPC/NpcSystem.cs` | 33 |
| `威胁位置` | `NpcBrainKeys` | `const string Threat = "NpcThreat";         // Flee 威胁位置 (Vector3)` | `YamaEngine/NPC/NpcBrainWiring.cs` | 30 |
| `宜人性` | `NpcPersonality` | `readonly float Agreeableness;     // 宜人性` | `YamaEngine/NPC/NpcSystem.cs` | 34 |
| `尽责性` | `NpcPersonality` | `readonly float Conscientiousness; // 尽责性` | `YamaEngine/NPC/NpcSystem.cs` | 32 |
| `开放性` | `NpcPersonality` | `readonly float Openness;          // 开放性` | `YamaEngine/NPC/NpcSystem.cs` | 31 |
| `意图类型字符串` | `NpcBrainKeys` | `const string IntentKind = "NpcIntentKind"; // 意图类型字符串 (GoTo/Flee/...)` | `YamaEngine/NPC/NpcBrainWiring.cs` | 25 |
| `神经质` | `NpcPersonality` | `readonly float Neuroticism;       // 神经质` | `YamaEngine/NPC/NpcSystem.cs` | 35 |
