# 签名倒排索引 · `YamaEngine.NPC.Runtime`

> 354 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 354 |
| 不同成员名 | 263 |
| 涉及类型 | 39 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `1` | `NpcRtActor` | `float Valence;                 // 情绪效价 -1..1` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 118 |
| `1` | `NpcRtActor` | `float Arousal;                 // 唤醒度 0..1` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 119 |
| `1` | `NpcRtBelief` | `float Confidence;            // 0..1` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 16 |
| `1` | `NpcRtBelief` | `float Valence;               // -1..1` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 17 |
| `1` | `NpcRtPercept` | `readonly float Intensity;   // 0..1` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 169 |
| `1` | `NpcRtPercept` | `readonly float Valence;     // -1..1` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 170 |
| `1` | `NpcRtSocialEdge` | `float Trust;         // 0..1` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 188 |
| `1` | `NpcRtSocialEdge` | `float Familiarity;   // 0..1` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 189 |
| `100` | `NpcRtSocialEdge` | `float Affinity;      // -100..100` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 187 |
| `Accepted` | `NpcRtGuardResult` | `bool Accepted` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 22 |
| `ActorId` | `NpcHeatRequest` | `readonly string ActorId` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 19 |
| `ActorId` | `NpcRtCommand` | `string ActorId = ""` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 181 |
| `Actors` | `NpcRtScaleReport` | `int Actors` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 126 |
| `Actors` | `NpcRuntimeWorld` | `IReadOnlyDictionary<string, NpcRtActor> Actors` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 39 |
| `Add` | `NpcRtRingLog` | `void Add(NpcRtCommand c)` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 28 |
| `Advance` | `NpcRuntimeBlackboard` | `void Advance(double now)` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 40 |
| `All` | `NpcRtIntentNames` | `static readonly string[] All =` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 27 |
| `AllFinite` | `ChaosReport` | `bool AllFinite = true` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 260 |
| `Allies` | `NpcRtSocialGraph` | `IReadOnlyList<string> Allies(string actor, IEnumerable<string> actors)` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 253 |
| `Apply` | `NpcBrainExecutor` | `bool Apply(NpcRtCommand command)` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 76 |
| `Apply` | `NpcRtWaypointExecutor` | `bool Apply(NpcRtCommand command)` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 149 |
| `ArriveRadius` | `NpcRtWaypointPlanner` | `float ArriveRadius` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 36 |
| `Assert` | `ConservationGate` | `void Assert(ConservationReport r)` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 53 |
| `Assert` | `NpcRtBeliefStore` | `NpcRtBelief Assert(string actorId, string subject, string kind,` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 82 |
| `Audit` | `NpcRtGuardResult` | `string Audit = ""` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 21 |
| `AuditLog` | `NpcRuntimeGuard` | `IReadOnlyList<string> AuditLog` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 35 |
| `BaseUtility` | `NpcRtCandidate` | `float BaseUtility = 0.4f` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 295 |
| `Bind` | `NpcBrainExecutor` | `void Bind(string actorId, NpcCharacter npc, float moveSpeed = 3f)` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 70 |
| `Bind` | `NpcCharacterHost` | `void Bind(string actorId, NpcCharacter npc)` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 20 |
| `Budget` | `NpcRuntimeWorld` | `readonly NpcRtBudget Budget` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 19 |
| `BudgetViolations` | `NpcRtScaleReport` | `int BudgetViolations` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 130 |
| `BuildPrompt` | `NpcRuntimeGuard` | `string BuildPrompt(NpcRtActor actor, INpcRtHost? host,` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 43 |
| `ByActor` | `NpcRtRingLog` | `IReadOnlyList<NpcRtCommand> ByActor(string actorId)` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 46 |
| `Cancel` | `NpcRtWaypointPlanner` | `void Cancel(string actorId)` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 96 |
| `Candidates` | `NpcRtMotivationArbiter` | `List<NpcRtCandidate> Candidates` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 304 |
| `Candidates` | `NpcRtStarvationReport` | `int Candidates` | `YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs` | 11 |
| `Capacity` | `NpcRtMemoryStore` | `int Capacity` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 33 |
| `Capacity` | `NpcRtRingLog` | `int Capacity` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 20 |
| `CapacityPerActor` | `NpcRtBeliefStore` | `int CapacityPerActor` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 38 |
| `Capture` | `NpcRtActor` | `void Capture(NpcRtStateBag bag, string p)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 141 |
| `Capture` | `NpcRtBeliefStore` | `void Capture(NpcRtStateBag bag, string p)` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 128 |
| `Capture` | `NpcRtMemoryStore` | `void Capture(NpcRtStateBag bag, string p)` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 142 |
| `Capture` | `NpcRtRingLog` | `void Capture(NpcRtStateBag bag, string p)` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 54 |
| `Capture` | `NpcRtSocialGraph` | `void Capture(NpcRtStateBag bag, string p)` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 258 |
| `Capture` | `NpcRtWaypointPlanner` | `void Capture(NpcRtStateBag bag, string p)` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 101 |
| `Capture` | `NpcRuntimeBlackboard` | `void Capture(NpcRtStateBag bag, string prefix)` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 112 |
| `Capture` | `NpcRuntimeGuard` | `void Capture(NpcRtStateBag bag, string p)` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 184 |
| `Capture` | `NpcRuntimeWorld` | `void Capture(NpcRtStateBag bag, string prefix)` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 347 |
| `Cell` | `NpcHeatRequest` | `readonly int Cell` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 17 |
| `CellToWorld` | `SimulationCoordinator` | `Vector3 CellToWorld(int cell)` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 166 |
| `ChangeLog` | `NpcRuntimeBlackboard` | `IReadOnlyList<string> ChangeLog` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 33 |
| `ChemPerceptValence` | `SimulationCoordinator` | `float ChemPerceptValence` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 72 |
| `Commands` | `NpcRtScaleReport` | `long Commands` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 128 |
| `Commands` | `NpcRuntimeWorld` | `IReadOnlyList<NpcRtCommand> Commands` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 40 |
| `CompleteAsync` | `NpcRuntimeLlmAdapter` | `async Task<string> CompleteAsync(string prompt, CancellationToken ct)` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 110 |
| `Confidence` | `NpcRtMemoryRecord` | `float Confidence = 1f;       // 观察=1，转述逐跳衰减` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 20 |
| `Consolidate` | `NpcRtMemoryStore` | `void Consolidate(double deltaSeconds, double now)` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 95 |
| `Contagion` | `NpcRtSocialGraph` | `Dictionary<string, float> Contagion(string source, float sourceValence,` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 239 |
| `Content` | `NpcRtMemoryRecord` | `string Content = ""` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 16 |
| `Count` | `NpcRtRingLog` | `int Count` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 21 |
| `Count` | `NpcRuntimeBlackboard` | `int Count` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 35 |
| `Create` | `NpcRuntimeBridge` | `static NpcRuntimeWorld Create(NpcWorld world, IEnumerable<NpcCharacter> characters,` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 120 |
| `CreatedAt` | `NpcRtMemoryRecord` | `double CreatedAt` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 22 |
| `CurrentHour` | `NpcRuntimeWorld` | `float CurrentHour` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 37 |
| `CurrentIntent` | `NpcRtActor` | `string CurrentIntent = NpcRtIntentNames.Idle` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 122 |
| `CurrentWaypoint` | `NpcRtWaypointPlanner` | `Vector3? CurrentWaypoint(string actorId)` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 48 |
| `DecayPerSecond` | `NpcRtBeliefStore` | `float DecayPerSecond` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 37 |
| `DefaultCandidates` | `NpcRtMotivationArbiter` | `static List<NpcRtCandidate> DefaultCandidates()` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 306 |
| `DefaultTtlSeconds` | `NpcRtBeliefStore` | `double DefaultTtlSeconds` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 35 |
| `DescribePersona` | `NpcCharacterHost` | `string DescribePersona(string actorId)` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 25 |
| `Diagnose` | `NpcRtFairScheduler` | `NpcRtStarvationReport Diagnose(IEnumerable<NpcRtActor> candidates,` | `YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs` | 44 |
| `DisplayName` | `NpcRtActor` | `string DisplayName` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 114 |
| `DormantPeriodTicks` | `NpcRtBudget` | `int DormantPeriodTicks = 16` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 206 |
| `Dropped` | `NpcRtRingLog` | `long Dropped` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 23 |
| `Dump` | `NpcRtStateBag` | `string Dump()` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 89 |
| `Edge` | `NpcRtSocialGraph` | `NpcRtSocialEdge Edge(string a, string b)` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 204 |
| `Edges` | `NpcRtSocialGraph` | `IReadOnlyDictionary<string, NpcRtSocialEdge> Edges` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 197 |
| `ElementTolerance` | `ConservationGate` | `double ElementTolerance = 1e-9` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 44 |
| `EmitThreatPercepts` | `SimulationCoordinator` | `bool EmitThreatPercepts` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 73 |
| `EnergyTolerance` | `ConservationGate` | `double EnergyTolerance = 1e-6` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 42 |
| `EnforceGateEachStep` | `SimulationCoordinator` | `bool EnforceGateEachStep` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 74 |
| `Evaluate` | `NpcRtMotivationArbiter` | `IReadOnlyList<NpcRtArbitration> Evaluate(NpcRtActor actor,` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 319 |
| `Events` | `NpcRuntimeWorld` | `IReadOnlyList<string> Events` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 41 |
| `EvidenceCount` | `NpcRtBelief` | `int EvidenceCount` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 18 |
| `Executor` | `NpcRuntimeWorld` | `INpcRtExecutor? Executor` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 30 |
| `Expiry` | `NpcRtFact` | `readonly double Expiry;      // <=0 表示永不过期` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 16 |
| `ExtractJsonObject` | `NpcRuntimeGuard` | `static string? ExtractJsonObject(string raw)` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 64 |
| `Find` | `NpcRuntimeWorld` | `NpcRtActor? Find(string id)` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 59 |
| `FindPath` | `NpcRtStraightPathSource` | `IReadOnlyList<Vector3> FindPath(Vector3 from, Vector3 to)` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 20 |
| `FirstSeen` | `NpcRtBelief` | `double FirstSeen` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 20 |
| `FixedStep` | `SimulationCoordinator` | `float FixedStep` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 68 |
| `Flee` | `NpcRtIntentNames` | `const string Flee = "Flee"` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 22 |
| `FocusPosition` | `NpcRuntimeWorld` | `Vector3 FocusPosition` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 32 |
| `GatePassed` | `ChaosReport` | `bool GatePassed = true` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 261 |
| `Get` | `NpcRtStateBag` | `string? Get(string k)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 68 |
| `Get` | `NpcRuntimeBlackboard` | `string? Get(string actorId, string squadId, string key)` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 54 |
| `GetBool` | `NpcRtStateBag` | `bool GetBool(string k, bool d = false)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 78 |
| `GetBool` | `NpcRuntimeBlackboard` | `bool GetBool(string actorId, string squadId, string key, bool d = false)` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 68 |
| `GetDouble` | `NpcRtStateBag` | `double GetDouble(string k, double d = 0)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 74 |
| `GetFloat` | `NpcRtStateBag` | `float GetFloat(string k, float d = 0)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 76 |
| `GetFloat` | `NpcRuntimeBlackboard` | `float GetFloat(string actorId, string squadId, string key, float d = 0)` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 65 |
| `GetInt` | `NpcRtStateBag` | `int GetInt(string k, int d = 0)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 70 |
| `GetLong` | `NpcRtStateBag` | `long GetLong(string k, long d = 0)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 72 |
| `GetString` | `NpcRtStateBag` | `string GetString(string k, string d = "")` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 69 |
| `GetString` | `NpcRuntimeBlackboard` | `string GetString(string actorId, string squadId, string key, string d = "")` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 63 |
| `GetVector3` | `NpcRtStateBag` | `Vector3 GetVector3(string k, Vector3 d = default)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 79 |
| `GetVector3` | `NpcRuntimeBlackboard` | `Vector3 GetVector3(string actorId, string squadId, string key, Vector3 d = default)` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 73 |
| `GoTo` | `NpcRtIntentNames` | `const string GoTo = "GoTo"` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 21 |
| `Guard` | `NpcRuntimeWorld` | `readonly NpcRuntimeGuard Guard` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 24 |
| `Health` | `NpcRtActor` | `float Health = 100f` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 117 |
| `HeatRequestsApplied` | `SimulationBridgeStats` | `long HeatRequestsApplied` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 28 |
| `Heuristic` | `NpcRuntimeGuard` | `static NpcRtGuardResult Heuristic(NpcRtActor actor,` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 157 |
| `Hops` | `NpcRtMemoryRecord` | `int Hops` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 25 |
| `Host` | `NpcRuntimeWorld` | `INpcRtHost? Host` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 29 |
| `Hour` | `NpcCharacterHost` | `float Hour` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 17 |
| `HysteresisBonus` | `NpcRtMotivationArbiter` | `float HysteresisBonus = 0.15f;   // 当前行为惯性，防抖` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 302 |
| `Id` | `NpcRtActor` | `string Id` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 113 |
| `Idle` | `NpcRtIntentNames` | `const string Idle = "Idle"` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 19 |
| `Importance` | `NpcRtMemoryRecord` | `float Importance = 0.5f` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 18 |
| `Interact` | `NpcRtSocialGraph` | `void Interact(string a, string b, float affinityDelta, double now)` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 210 |
| `IsForgotten` | `NpcRtMemoryRecord` | `bool IsForgotten` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 26 |
| `IsKnown` | `NpcRtIntentNames` | `static bool IsKnown(string? kind)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 29 |
| `IsStale` | `NpcRtBelief` | `bool IsStale(double now, double ttl)` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 21 |
| `Joules` | `NpcHeatRequest` | `readonly double Joules` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 18 |
| `Kind` | `NpcRtArbitration` | `readonly string Kind` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 194 |
| `Kind` | `NpcRtBelief` | `string Kind = "";             // threat / ally / resource / rumor / chem` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 14 |
| `Kind` | `NpcRtCandidate` | `string Kind = NpcRtIntentNames.Idle` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 293 |
| `Kind` | `NpcRtCommand` | `string Kind = NpcRtIntentNames.Idle` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 182 |
| `Kind` | `NpcRtGuardResult` | `string Kind = NpcRtIntentNames.Idle` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 15 |
| `Kind` | `NpcRtMemoryRecord` | `NpcRtMemoryKind Kind` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 13 |
| `LastDecisionTick` | `NpcRtActor` | `long LastDecisionTick` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 121 |
| `LastInteraction` | `NpcRtSocialEdge` | `double LastInteraction` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 190 |
| `LastKnownPosition` | `NpcRtBelief` | `Vector3 LastKnownPosition` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 15 |
| `LastRecalledAt` | `NpcRtMemoryRecord` | `double LastRecalledAt` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 23 |
| `LastSeen` | `NpcRtBelief` | `double LastSeen` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 19 |
| `Latest` | `NpcRtRingLog` | `IReadOnlyList<NpcRtCommand> Latest(int n = 16)` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 37 |
| `Llm` | `NpcRuntimeWorld` | `INpcRtLlmPort? Llm` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 31 |
| `LlmWindowSeconds` | `NpcRtBudget` | `double LlmWindowSeconds = 60.0` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 208 |
| `Lod` | `NpcRtActor` | `NpcRtLod Lod = NpcRtLod.Full` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 120 |
| `LodFarDistance` | `NpcRuntimeWorld` | `float LodFarDistance` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 34 |
| `LodNearDistance` | `NpcRuntimeWorld` | `float LodNearDistance` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 33 |
| `MassTolerance` | `ConservationGate` | `double MassTolerance = 1e-9` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 43 |
| `MaxActorsPerEvent` | `SimulationCoordinator` | `int MaxActorsPerEvent` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 70 |
| `MaxCommandsPerTick` | `NpcRtScaleReport` | `int MaxCommandsPerTick` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 129 |
| `MaxEventsPerStep` | `SimulationCoordinator` | `int MaxEventsPerStep` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 71 |
| `MaxFluxRatio` | `ConservationGate` | `double MaxFluxRatio = 0.25` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 45 |
| `MaxFullDecisionsPerTick` | `NpcRtBudget` | `int MaxFullDecisionsPerTick = 8` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 204 |
| `MaxLlmCallsPerWindow` | `NpcRtBudget` | `int MaxLlmCallsPerWindow = 30` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 207 |
| `MaxPoints` | `NpcRtStraightPathSource` | `int MaxPoints = 16` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 19 |
| `MaxPromptChars` | `NpcRtBudget` | `int MaxPromptChars = 4000` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 209 |
| `MaxReplans` | `NpcRtWaypointPlanner` | `int MaxReplans` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 39 |
| `MaxReplyChars` | `NpcRtBudget` | `int MaxReplyChars = 2000` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 210 |
| `MaxRumorHops` | `NpcRtBudget` | `int MaxRumorHops = 3` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 211 |
| `MaxWaitTicks` | `NpcRtStarvationReport` | `long MaxWaitTicks` | `YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs` | 13 |
| `MeanWaitTicks` | `NpcRtStarvationReport` | `double MeanWaitTicks` | `YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs` | 15 |
| `MergeBatch` | `NpcRtConflictResolver` | `IReadOnlyList<NpcRtCommand> MergeBatch(IEnumerable<NpcRtCommand> batch)` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 115 |
| `MinConfidence` | `NpcRtBeliefStore` | `float MinConfidence` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 36 |
| `MinHealth` | `NpcRtCandidate` | `float MinHealth = 0f` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 297 |
| `MinWaitTicks` | `NpcRtStarvationReport` | `long MinWaitTicks` | `YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs` | 14 |
| `Need` | `NpcRtActor` | `float Need(NpcRtNeed n)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 136 |
| `Need` | `NpcRtArbitration` | `readonly string Need` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 195 |
| `Need` | `NpcRtCandidate` | `NpcRtNeed Need = NpcRtNeed.Growth` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 294 |
| `NewGuid` | `NpcRtMemoryRecord` | `string Id = Guid.NewGuid().ToString("N")` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 11 |
| `NextDouble` | `NpcRtRandom` | `double NextDouble()` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 47 |
| `NextFloat` | `NpcRtRandom` | `float NextFloat()` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 48 |
| `NextInt` | `NpcRtRandom` | `int NextInt(int minInclusive, int maxExclusive)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 49 |
| `NextUInt64` | `NpcRtRandom` | `ulong NextUInt64()` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 40 |
| `NonFiniteRejected` | `ChaosReport` | `int NonFiniteRejected` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 258 |
| `NonFiniteRejected` | `SimulationBridgeStats` | `long NonFiniteRejected` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 29 |
| `Normalize` | `NpcRtIntentNames` | `static string Normalize(string? kind)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 30 |
| `Npc` | `SimulationCoordinator` | `readonly NpcRuntimeWorld Npc` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 62 |
| `NpcCharacterHost` | `NpcCharacterHost` | `NpcCharacterHost(NpcWorld world)` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 19 |
| `NpcHeatRequest` | `NpcHeatRequest` | `NpcHeatRequest(int cell, double joules, string actorId)` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 20 |
| `NpcRtActor` | `NpcRtActor` | `NpcRtActor(string id, string displayName)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 130 |
| `NpcRtArbitration` | `NpcRtArbitration` | `NpcRtArbitration(string kind, string need, float score, string reason)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 198 |
| `NpcRtFact` | `NpcRtFact` | `NpcRtFact(string value, double expiry, long version, string writer)` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 19 |
| `NpcRtPercept` | `NpcRtPercept` | `NpcRtPercept(string kind, string subject, Vector3 position,` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 172 |
| `NpcRtRandom` | `NpcRtRandom` | `NpcRtRandom(ulong seed)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 37 |
| `NpcRtRingLog` | `NpcRtRingLog` | `NpcRtRingLog(int capacity = 1024)` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 17 |
| `NpcRtWaypointExecutor` | `NpcRtWaypointExecutor` | `NpcRtWaypointExecutor(INpcRtExecutor inner)` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 145 |
| `NpcRuntimeBlackboard` | `NpcRuntimeBlackboard` | `NpcRuntimeBlackboard(int maxLog = 512)` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 31 |
| `NpcRuntimeGuard` | `NpcRuntimeGuard` | `NpcRuntimeGuard(NpcRtBudget budget)` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 34 |
| `NpcRuntimeLlmAdapter` | `NpcRuntimeLlmAdapter` | `NpcRuntimeLlmAdapter(LLMClient client)` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 108 |
| `NpcRuntimeWorld` | `NpcRuntimeWorld` | `NpcRuntimeWorld(ulong seed = 20261123UL, NpcRtBudget? budget = null)` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 44 |
| `Observe` | `NpcRtBeliefStore` | `NpcRtBelief Observe(string actorId, NpcRtPercept p, double now)` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 52 |
| `OnPositionChanged` | `NpcBrainExecutor` | `Action<string, Vector3>? OnPositionChanged` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 68 |
| `OnReflect` | `NpcCharacterHost` | `void OnReflect(string actorId, string kind, string reason, float valenceDelta)` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 50 |
| `OutOfRangeRejected` | `ChaosReport` | `int OutOfRangeRejected` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 259 |
| `OutOfRangeRejected` | `SimulationBridgeStats` | `long OutOfRangeRejected` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 30 |
| `OwnerId` | `NpcRtMemoryRecord` | `string OwnerId = ""` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 12 |
| `Parse` | `NpcRtStateBag` | `static NpcRtStateBag Parse(string? text)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 91 |
| `Pass` | `ConservationGate` | `bool Pass(ConservationReport r)` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 47 |
| `PathSource` | `NpcRtWaypointPlanner` | `INpcRtPathSource PathSource` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 42 |
| `PendingLlmResults` | `NpcRuntimeWorld` | `int PendingLlmResults` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 42 |
| `PerceptsEmitted` | `SimulationBridgeStats` | `long PerceptsEmitted` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 27 |
| `Phys` | `SimulationCoordinator` | `readonly RealityWorld Phys` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 63 |
| `PhysicsEventsSeen` | `SimulationBridgeStats` | `long PhysicsEventsSeen` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 26 |
| `PhysicsToNpcRadius` | `SimulationCoordinator` | `float PhysicsToNpcRadius` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 69 |
| `Planner` | `NpcRtWaypointExecutor` | `NpcRtWaypointPlanner Planner` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 142 |
| `Position` | `NpcRtActor` | `Vector3 Position` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 115 |
| `Position` | `NpcRtPercept` | `readonly Vector3 Position` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 168 |
| `Predicate` | `NpcRtMemoryRecord` | `string Predicate = ""` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 15 |
| `Priority` | `NpcRtCommand` | `float Priority` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 185 |
| `Priority` | `NpcRtGuardResult` | `float Priority` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 18 |
| `PumpLlmAsync` | `NpcRuntimeWorld` | `async Task<int> PumpLlmAsync(CancellationToken ct = default)` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 64 |
| `PushHeat` | `SimulationCoordinator` | `void PushHeat(int cell, double joules, string actorId = "")` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 87 |
| `PushPercept` | `NpcRuntimeWorld` | `void PushPercept(NpcRtPercept percept)` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 61 |
| `Put` | `NpcRtStateBag` | `void Put(string k, string v)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 59 |
| `Put` | `NpcRtStateBag` | `void Put(string k, int v)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 60 |
| `Put` | `NpcRtStateBag` | `void Put(string k, long v)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 61 |
| `Put` | `NpcRtStateBag` | `void Put(string k, double v)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 62 |
| `Put` | `NpcRtStateBag` | `void Put(string k, float v)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 63 |
| `Put` | `NpcRtStateBag` | `void Put(string k, bool v)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 64 |
| `Put` | `NpcRtStateBag` | `void Put(string k, Vector3 v)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 66 |
| `Query` | `NpcRtBeliefStore` | `IReadOnlyList<NpcRtBelief> Query(string actorId, string? kind = null)` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 105 |
| `Quest` | `NpcRtIntentNames` | `const string Quest = "Quest"` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 25 |
| `Random` | `NpcRuntimeWorld` | `readonly NpcRtRandom Random` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 25 |
| `Range` | `NpcRtRandom` | `float Range(float a, float b)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 51 |
| `Raw` | `NpcRtStateBag` | `IReadOnlyDictionary<string, string> Raw` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 58 |
| `ReadRelationship` | `NpcCharacterHost` | `float ReadRelationship(string actorId, string otherId)` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 44 |
| `ReadValence` | `NpcCharacterHost` | `float ReadValence(string actorId)` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 34 |
| `Reason` | `NpcRtArbitration` | `readonly string Reason` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 197 |
| `Reason` | `NpcRtCommand` | `string Reason = ""` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 186 |
| `Reason` | `NpcRtGuardResult` | `string Reason = ""` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 19 |
| `Recall` | `NpcRtMemoryStore` | `IReadOnlyList<NpcRtMemoryRecord> Recall(string owner, string query,` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 54 |
| `RecallCount` | `NpcRtMemoryRecord` | `int RecallCount` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 24 |
| `RecallSummary` | `NpcCharacterHost` | `string RecallSummary(string actorId, int maxEntries)` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 47 |
| `Records` | `NpcRtMemoryStore` | `IReadOnlyList<NpcRtMemoryRecord> Records` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 34 |
| `ReducedPeriodTicks` | `NpcRtBudget` | `int ReducedPeriodTicks = 4` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 205 |
| `Register` | `NpcRuntimeWorld` | `NpcRtActor Register(string id, string displayName)` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 51 |
| `Remember` | `NpcRtMemoryStore` | `NpcRtMemoryRecord Remember(string owner, NpcRtMemoryKind kind, string subject,` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 36 |
| `Remove` | `NpcRuntimeBlackboard` | `bool Remove(NpcRtScope scope, string owner, string key)` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 89 |
| `Remove` | `NpcRuntimeWorld` | `bool Remove(string id)` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 58 |
| `ReplanCount` | `NpcRtWaypointPlanner` | `int ReplanCount(string actorId)` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 46 |
| `RequiredFact` | `NpcRtCandidate` | `string RequiredFact = "";      // 黑板键，为空表示无前置` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 296 |
| `Resolve` | `NpcRtConflictResolver` | `NpcRtCommand Resolve(NpcRtCommand? incumbent, NpcRtCommand incoming)` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 103 |
| `ResolvedCount` | `NpcRtConflictResolver` | `int ResolvedCount` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 92 |
| `Restore` | `NpcRtActor` | `void Restore(NpcRtStateBag bag, string p)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 151 |
| `Restore` | `NpcRtBeliefStore` | `void Restore(NpcRtStateBag bag, string p)` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 146 |
| `Restore` | `NpcRtMemoryStore` | `void Restore(NpcRtStateBag bag, string p)` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 159 |
| `Restore` | `NpcRtRingLog` | `void Restore(NpcRtStateBag bag, string p)` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 69 |
| `Restore` | `NpcRtSocialGraph` | `void Restore(NpcRtStateBag bag, string p)` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 273 |
| `Restore` | `NpcRtWaypointPlanner` | `void Restore(NpcRtStateBag bag, string p)` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 118 |
| `Restore` | `NpcRuntimeBlackboard` | `void Restore(NpcRtStateBag bag, string prefix)` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 125 |
| `Restore` | `NpcRuntimeGuard` | `void Restore(NpcRtStateBag bag, string p)` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 189 |
| `Restore` | `NpcRuntimeWorld` | `void Restore(string snapshot)` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 307 |
| `Restore` | `NpcRuntimeWorld` | `void Restore(NpcRtStateBag bag, string prefix)` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 355 |
| `Restore` | `SimulationCoordinator` | `void Restore(string snapshot)` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 202 |
| `Rivals` | `NpcRtSocialGraph` | `IReadOnlyList<string> Rivals(string actor, IEnumerable<string> actors)` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 255 |
| `Run` | `ChaosReport` | `static ChaosReport Run(ulong seed, int steps)` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 267 |
| `Run` | `NpcRtScaleProbe` | `static NpcRtScaleReport Run(NpcRuntimeWorld world, int ticks, float dt,` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 143 |
| `Score` | `NpcRtArbitration` | `readonly float Score` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 196 |
| `Select` | `NpcRtFairScheduler` | `IReadOnlyList<NpcRtActor> Select(IEnumerable<NpcRtActor> candidates,` | `YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs` | 27 |
| `Selected` | `NpcRtStarvationReport` | `int Selected` | `YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs` | 12 |
| `Selections` | `NpcRtFairScheduler` | `long Selections` | `YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs` | 25 |
| `Sequence` | `NpcRtCommand` | `long Sequence` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 180 |
| `Set` | `NpcRuntimeBlackboard` | `void Set(NpcRtScope scope, string owner, string key, string value,` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 42 |
| `SetDestination` | `NpcRtWaypointPlanner` | `void SetDestination(string actorId, Vector3 from, Vector3 to)` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 51 |
| `SetNeed` | `NpcRtActor` | `void SetNeed(NpcRtNeed n, float v)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 137 |
| `SetSquad` | `NpcRtSocialGraph` | `void SetSquad(string actorId, string squadId)` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 201 |
| `SetState` | `NpcRtRandom` | `void SetState(ulong s)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 39 |
| `SetTrait` | `NpcRtActor` | `void SetTrait(string k, float v)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 139 |
| `SetVector3` | `NpcRuntimeBlackboard` | `void SetVector3(NpcRtScope scope, string owner, string key, Vector3 v)` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 83 |
| `SimulationCoordinator` | `SimulationCoordinator` | `SimulationCoordinator(ulong npcSeed = 20261123UL, ulong physSeed = 20261124UL,` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 80 |
| `Snapshot` | `NpcRuntimeWorld` | `string Snapshot()` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 274 |
| `Snapshot` | `SimulationCoordinator` | `string Snapshot()` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 176 |
| `Socialize` | `NpcRtIntentNames` | `const string Socialize = "Socialize"` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 24 |
| `Source` | `NpcRtCommand` | `string Source = "heuristic";   // llm \| heuristic \| reflex \| scripted` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 187 |
| `Source` | `NpcRtGuardResult` | `string Source = "heuristic"` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 20 |
| `Source` | `NpcRtMemoryRecord` | `string Source = "observed";  // observed / told / inferred` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 21 |
| `SourceRank` | `NpcRtConflictResolver` | `static int SourceRank(string source)` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 94 |
| `Spread` | `NpcRtMemoryStore` | `NpcRtMemoryRecord? Spread(string fromOwner, string toOwner, NpcRtMemoryRecord src,` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 124 |
| `SquadOf` | `NpcRtSocialGraph` | `string SquadOf(string actorId)` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 202 |
| `State` | `NpcRtRandom` | `ulong State` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 38 |
| `Step` | `SimulationCoordinator` | `void Step(float deltaSeconds)` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 91 |
| `StepIndex` | `SimulationCoordinator` | `long StepIndex` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 77 |
| `StepOnce` | `SimulationCoordinator` | `void StepOnce(float dt)` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 98 |
| `Steps` | `ChaosReport` | `int Steps` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 257 |
| `Stop` | `NpcBrainExecutor` | `void Stop(string actorId)` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 98 |
| `Stop` | `NpcRtWaypointExecutor` | `void Stop(string actorId)` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 171 |
| `Strength` | `NpcRtMemoryRecord` | `float Strength = 1f` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 17 |
| `StuckSeconds` | `NpcRtWaypointPlanner` | `float StuckSeconds` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 38 |
| `StuckSpeedThreshold` | `NpcRtWaypointPlanner` | `float StuckSpeedThreshold` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 37 |
| `Subject` | `NpcRtBelief` | `string Subject = ""` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 13 |
| `Subject` | `NpcRtMemoryRecord` | `string Subject = ""` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 14 |
| `Subject` | `NpcRtPercept` | `readonly string Subject` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 167 |
| `Summarize` | `NpcRtMemoryStore` | `string Summarize(string owner, int max = 4)` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 133 |
| `Sweep` | `NpcRuntimeBlackboard` | `int Sweep()` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 97 |
| `SwitchMargin` | `NpcRtMotivationArbiter` | `float SwitchMargin = 0.08f;      // 切换所需超出量` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 303 |
| `SyncPosition` | `NpcRtWaypointExecutor` | `void SyncPosition(string actorId, Vector3 position)` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 147 |
| `TalkTo` | `NpcRtIntentNames` | `const string TalkTo = "TalkTo"` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 20 |
| `Target` | `NpcRtCommand` | `string Target = ""` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 183 |
| `Target` | `NpcRtGuardResult` | `string Target = ""` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 16 |
| `TargetPosition` | `NpcRtCommand` | `Vector3 TargetPosition` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 184 |
| `TargetPosition` | `NpcRtGuardResult` | `Vector3 TargetPosition` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 17 |
| `Tension` | `NpcRtSocialGraph` | `Dictionary<string, float> Tension(IEnumerable<string> actors)` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 220 |
| `Tick` | `NpcBrainExecutor` | `void Tick(string actorId, float deltaSeconds)` | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 91 |
| `Tick` | `NpcRtBeliefStore` | `void Tick(double deltaSeconds, double now)` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 87 |
| `Tick` | `NpcRtWaypointExecutor` | `void Tick(string actorId, float deltaSeconds)` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 161 |
| `Tick` | `NpcRtWaypointPlanner` | `Vector3? Tick(string actorId, Vector3 current, float dt)` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 64 |
| `Tick` | `NpcRuntimeWorld` | `void Tick(float deltaSeconds)` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 112 |
| `TickIndex` | `NpcRuntimeWorld` | `long TickIndex` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 36 |
| `TickNeeds` | `NpcRtMotivationArbiter` | `void TickNeeds(NpcRtActor actor, float deltaSeconds)` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 364 |
| `Ticks` | `NpcRtScaleReport` | `int Ticks` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 127 |
| `Time` | `NpcRtPercept` | `readonly double Time` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 171 |
| `TimeSeconds` | `NpcRuntimeWorld` | `double TimeSeconds` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 35 |
| `TimeSeconds` | `SimulationCoordinator` | `double TimeSeconds` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 76 |
| `ToString` | `ChaosReport` | `override string ToString()` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 262 |
| `ToString` | `NpcRtBelief` | `override string ToString()` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 22 |
| `ToString` | `NpcRtCommand` | `override string ToString()` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 188 |
| `ToString` | `NpcRtScaleReport` | `override string ToString()` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 132 |
| `ToString` | `NpcRtStarvationReport` | `override string ToString()` | `YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs` | 17 |
| `ToString` | `SimulationBridgeStats` | `override string ToString()` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 33 |
| `TopThreat` | `NpcRtBeliefStore` | `NpcRtBelief? TopThreat(string actorId)` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 115 |
| `TotalAdded` | `NpcRtRingLog` | `long TotalAdded` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 22 |
| `TotalArrivals` | `NpcRtWaypointPlanner` | `long TotalArrivals` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 41 |
| `TotalCalls` | `NpcRuntimeGuard` | `long TotalCalls` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 36 |
| `TotalEvictions` | `NpcRtBeliefStore` | `long TotalEvictions` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 40 |
| `TotalObservations` | `NpcRtBeliefStore` | `long TotalObservations` | `YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs` | 39 |
| `TotalRejects` | `NpcRuntimeGuard` | `long TotalRejects` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 37 |
| `TotalReplans` | `NpcRtWaypointPlanner` | `long TotalReplans` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 40 |
| `Trait` | `NpcRtActor` | `float Trait(string k)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 138 |
| `TryConsumeBudget` | `NpcRuntimeGuard` | `bool TryConsumeBudget(double now)` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 147 |
| `Valence` | `NpcRtMemoryRecord` | `float Valence` | `YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs` | 19 |
| `Validate` | `NpcRuntimeGuard` | `NpcRtGuardResult Validate(string? raw, string fallbackSource = "llm")` | `YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs` | 94 |
| `Value` | `NpcRtFact` | `readonly string Value` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 15 |
| `Velocity` | `NpcRtActor` | `Vector3 Velocity` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 116 |
| `VerifyDeterminism` | `NpcRuntimeWorld` | `static bool VerifyDeterminism(string snapshot, float dt, int ticks)` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 262 |
| `VerifyDeterminism` | `SimulationCoordinator` | `static bool VerifyDeterminism(string snapshot, float dt, int steps)` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 235 |
| `VerifyDeterminism` | `SimulationCoordinator` | `static bool VerifyDeterminism(string snapshot, float dt, int steps,` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 238 |
| `VerifyNoStarvation` | `NpcRtFairScheduler` | `static bool VerifyNoStarvation(IReadOnlyList<NpcRtActor> actors,` | `YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs` | 61 |
| `Version` | `NpcRtFact` | `readonly long Version` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 17 |
| `Version` | `NpcRuntimeBlackboard` | `long Version` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 34 |
| `WallMilliseconds` | `NpcRtScaleReport` | `double WallMilliseconds` | `YamaEngine/NPC/Runtime/NpcRuntimeScale.cs` | 131 |
| `Wander` | `NpcRtIntentNames` | `const string Wander = "Wander"` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 26 |
| `WaypointCount` | `NpcRtWaypointPlanner` | `int WaypointCount(string actorId)` | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 44 |
| `Work` | `NpcRtIntentNames` | `const string Work = "Work"` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 23 |
| `Writer` | `NpcRtFact` | `readonly string Writer` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 18 |
| `ZeroWaitSelected` | `NpcRtStarvationReport` | `int ZeroWaitSelected` | `YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs` | 16 |
| `new` | `NpcRtActor` | `readonly Dictionary<string, float> Needs = new(StringComparer.OrdinalIgnoreCase)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 123 |
| `new` | `NpcRtActor` | `readonly Dictionary<string, float> Traits = new(StringComparer.OrdinalIgnoreCase)` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 124 |
| `new` | `NpcRuntimeWorld` | `readonly NpcRuntimeBlackboard Board = new()` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 20 |
| `new` | `NpcRuntimeWorld` | `readonly NpcRtMemoryStore Memory = new()` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 21 |
| `new` | `NpcRuntimeWorld` | `readonly NpcRtSocialGraph Social = new()` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 22 |
| `new` | `NpcRuntimeWorld` | `readonly NpcRtMotivationArbiter Arbiter = new()` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 23 |
| `new` | `NpcRuntimeWorld` | `readonly NpcRtFairScheduler Fairness = new()` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 26 |
| `new` | `NpcRuntimeWorld` | `readonly NpcRtBeliefStore Beliefs = new()` | `YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs` | 27 |
| `new` | `SimulationCoordinator` | `readonly SimulationBridgeStats Stats = new()` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 64 |
| `new` | `SimulationCoordinator` | `readonly ConservationGate Gate = new()` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 65 |
| `new` | `SimulationCoordinator` | `readonly Queue<NpcHeatRequest> HeatRequests = new()` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 66 |
| `newValue` | `NpcRuntimeBlackboard` | `event Action<string, string, string>? OnChanged;   // key, oldValue, newValue` | `YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs` | 32 |
| `threat` | `NpcRtPercept` | `readonly string Kind;       // sight / sound / damage / social / chem / threat` | `YamaEngine/NPC/Runtime/NpcRuntimeCore.cs` | 166 |
| `历史最大积压` | `SimulationBridgeStats` | `int PeakEventBacklog;     // 历史最大积压` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 32 |
| `因单步限流推迟到后续步的事件数` | `SimulationBridgeStats` | `long EventsDeferred;      // 因单步限流推迟到后续步的事件数` | `YamaEngine/NPC/Runtime/SimulationCoordinator.cs` | 31 |
