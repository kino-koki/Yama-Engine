# API 参考 · AI

> 源码目录 `AI` 下 34 个 C# 文件、595 个类型声明、4034 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 34 |
| 类型声明 | 595 |
| 公开/受保护成员 | 4034 |
| 带 XML/行注释的类型 | 526 |
| 源码行数（含注释与空行） | 40083 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.AI` — 595 个类型

## 类型与成员

### 源文件 `YamaEngine/AI/AIControllerSystem.cs`

该文件 1244 行；下列 18 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.AI.AIStateType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / AI 内置状态。 / /summary>

#### `YamaEngine.AI.AIState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / AI 状态。描述一种行为状态的进入/更新/退出逻辑。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AIStateType StateType` | 59 |  |
| `string StateName` | 60 |  |
| `float MinDuration` | 61 |  |
| `float MaxDuration` | 62 |  |
| `float ElapsedTime` | 63 |  |
| `Action<AIController>? OnEnter` | 66 | summary>进入状态回调。</summary> |
| `Func<AIController, float, bool>? OnUpdate` | 68 | summary>更新状态回调（返回false表示继续，true表示自动退出）。</summary> |
| `Action<AIController>? OnExit` | 70 | summary>退出状态回调。</summary> |
| `void Enter(AIController controller)` | 74 |  |
| `void Update(AIController controller, float deltaTime)` | 81 |  |
| `void Exit(AIController controller)` | 87 |  |
| `bool IsDurationExpired()` | 92 |  |

#### `YamaEngine.AI.AIStateTransition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:102`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / AI 状态转换。条件驱动的状态切换。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AIStateType FromState` | 105 | summary>源状态。</summary> |
| `AIStateType ToState` | 107 | summary>目标状态。</summary> |
| `Func<AIController, bool>? Condition` | 109 | summary>转换条件。</summary> |
| `int Priority` | 111 | summary>优先级（数值越小优先级越高）。</summary> |
| `bool OneShot` | 113 | summary>是否一次性（触发后自动删除）。</summary> |
| `Action<AIController>? OnTransition` | 118 | summary>转换回调。</summary> |
| `AIStateTransition()` | 120 |  |
| `AIStateTransition(AIStateType from, AIStateType to, Func<AIController, bool>? condition,` | 122 |  |
| `bool Evaluate(AIController controller)` | 131 |  |

#### `YamaEngine.AI.AIAction`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:150`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / AI 行动基类。描述一种可执行的行为。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ActionName` | 152 |  |
| `float Cost` | 153 |  |
| `int Priority` | 154 |  |
| `bool IsAvailable` | 155 |  |
| `bool IsExecuting` | 156 |  |
| `virtual bool EvaluateAvailability(AIController controller)` | 159 | summary>评估行动可用性。</summary> |
| `virtual float EvaluateCost(AIController controller)` | 162 | summary>评估行动的动态成本。</summary> |
| `virtual float EvaluateScore(AIController controller)` | 165 | summary>评估行动的优先级得分。</summary> |
| `virtual void Execute(AIController controller)` | 171 | summary>开始执行。</summary> |
| `virtual void Update(AIController controller, float deltaTime)` | 174 | summary>更新执行。</summary> |
| `virtual void Abort(AIController controller)` | 177 | summary>中断执行。</summary> |
| `virtual bool IsComplete(AIController controller)` | 180 | summary>是否完成。</summary> |

#### `YamaEngine.AI.AIAction_Patrol`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:188`
- 继承/泛型尾缀：`: AIAction`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>巡逻行动。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> PatrolPoints` | 190 |  |
| `AIAction_Patrol()` | 193 |  |
| `override void Execute(AIController controller)` | 200 |  |
| `override void Update(AIController controller, float deltaTime)` | 208 |  |
| `override bool IsComplete(AIController controller)` | 219 |  |
| `override void Abort(AIController controller)` | 221 |  |

#### `YamaEngine.AI.AIAction_Chase`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:229`
- 继承/泛型尾缀：`: AIAction`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>追逐行动。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float ChaseRadius` | 231 |  |
| `float RecalcInterval` | 232 |  |
| `AIAction_Chase()` | 235 |  |
| `override bool EvaluateAvailability(AIController controller)` | 242 |  |
| `override void Execute(AIController controller)` | 247 |  |
| `override void Update(AIController controller, float deltaTime)` | 255 |  |
| `override bool IsComplete(AIController controller)` | 268 |  |
| `override void Abort(AIController controller)` | 273 |  |

#### `YamaEngine.AI.AIAction_Attack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:281`
- 继承/泛型尾缀：`: AIAction`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>攻击行动。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float AttackRange` | 283 |  |
| `float AttackCooldown` | 284 |  |
| `AIAction_Attack()` | 287 |  |
| `override bool EvaluateAvailability(AIController controller)` | 294 |  |
| `override void Execute(AIController controller)` | 302 |  |
| `override void Update(AIController controller, float deltaTime)` | 308 |  |
| `override bool IsComplete(AIController controller)` | 323 |  |

#### `YamaEngine.AI.AIAction_Flee`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:332`
- 继承/泛型尾缀：`: AIAction`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>逃跑行动。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FleeDistance` | 334 |  |
| `float LowHealthThreshold` | 335 |  |
| `AIAction_Flee()` | 337 |  |
| `override bool EvaluateAvailability(AIController controller)` | 344 |  |
| `override void Execute(AIController controller)` | 349 |  |
| `override void Update(AIController controller, float deltaTime)` | 364 |  |
| `override bool IsComplete(AIController controller)` | 369 |  |
| `override void Abort(AIController controller)` | 374 |  |

#### `YamaEngine.AI.AIAction_Search`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:382`
- 继承/泛型尾缀：`: AIAction`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>搜索行动。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SearchDuration` | 384 |  |
| `float SearchRadius` | 385 |  |
| `AIAction_Search()` | 388 |  |
| `override void Execute(AIController controller)` | 395 |  |
| `override void Update(AIController controller, float deltaTime)` | 404 |  |
| `override bool IsComplete(AIController controller)` | 410 |  |
| `override void Abort(AIController controller)` | 412 |  |

#### `YamaEngine.AI.AIAction_UseCover`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:420`
- 继承/泛型尾缀：`: AIAction`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>使用掩体行动。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 CoverPosition` | 422 |  |
| `AIAction_UseCover()` | 424 |  |
| `override void Execute(AIController controller)` | 431 |  |
| `override void Update(AIController controller, float deltaTime)` | 438 |  |
| `override bool IsComplete(AIController controller)` | 443 |  |
| `override void Abort(AIController controller)` | 448 |  |

#### `YamaEngine.AI.AIAction_Heal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:456`
- 继承/泛型尾缀：`: AIAction`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>治疗行动。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float HealAmount` | 458 |  |
| `float HealInterval` | 459 |  |
| `AIAction_Heal()` | 462 |  |
| `override bool EvaluateAvailability(AIController controller)` | 469 |  |
| `override void Execute(AIController controller)` | 474 |  |
| `override void Update(AIController controller, float deltaTime)` | 480 |  |
| `override bool IsComplete(AIController controller)` | 490 |  |

#### `YamaEngine.AI.AIAction_Rally`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:497`
- 继承/泛型尾缀：`: AIAction`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>集结行动。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 RallyPoint` | 499 |  |
| `AIAction_Rally()` | 501 |  |
| `override void Execute(AIController controller)` | 508 |  |
| `override void Update(AIController controller, float deltaTime)` | 515 |  |
| `override bool IsComplete(AIController controller)` | 520 |  |
| `override void Abort(AIController controller)` | 525 |  |

#### `YamaEngine.AI.AIDecisionMaker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:539`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / AI 决策器。优先级评分/最佳行动选择。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AIAction? CurrentAction` | 545 | summary>当前执行的行动。</summary> |
| `Action<AIAction, AIAction>? OnActionChanged` | 548 | summary>行动变更回调。</summary> |
| `void RegisterAction(AIAction action)` | 551 | summary>注册可用行动。</summary> |
| `void UnregisterAction(AIAction action)` | 558 | summary>注销行动。</summary> |
| `AIAction? DecideBestAction(AIController controller)` | 571 | summary>评估并选择最佳行动。</summary> |
| `void ExecuteBestAction(AIController controller)` | 591 | summary>执行最佳行动。</summary> |
| `void Update(AIController controller, float deltaTime)` | 606 | summary>更新当前行动。</summary> |
| `void ForceAction(AIAction? action, AIController controller)` | 621 | summary>强制切换到指定行动。</summary> |
| `IReadOnlyList<AIAction> GetAvailableActions()` | 630 | summary>获取所有可用行动。</summary> |

#### `YamaEngine.AI.AIMemory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:640`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / AI 记忆系统。已知目标/最后已知位置/威胁评估/时间衰减遗忘。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DefaultForgetTime` | 645 |  |
| `float ThreatUpdateInterval` | 646 |  |
| `YamaEngine.GameFramework.Actor? Actor` | 651 |  |
| `Vector3 LastKnownPosition` | 652 |  |
| `float LastSeenTime` | 653 |  |
| `float ThreatLevel` | 654 |  |
| `bool IsValid` | 655 |  |
| `Action<YamaEngine.GameFramework.Actor, float>? OnThreatChanged` | 659 | summary>记忆更新回调。</summary> |
| `Action<YamaEngine.GameFramework.Actor>? OnTargetForgotten` | 660 |  |
| `void UpdateTarget(YamaEngine.GameFramework.Actor target, Vector3 position, float threatLevel = 0.5f)` | 663 | summary>更新目标信息。</summary> |
| `Vector3? GetLastKnownPosition(YamaEngine.GameFramework.Actor target)` | 689 | summary>获取目标的最后已知位置。</summary> |
| `Vector3? GetLastKnownPosition()` | 697 | summary>获取目标的最后已知位置（返回任一有效记忆的第一个位置）。</summary> |
| `List<YamaEngine.GameFramework.Actor> GetKnownTargets()` | 705 | summary>获取所有已知目标。</summary> |
| `YamaEngine.GameFramework.Actor? GetClosestTarget(Vector3 fromPosition)` | 714 | summary>获取最近的目标。</summary> |
| `YamaEngine.GameFramework.Actor? GetHighestThreatTarget()` | 732 | summary>获取最高威胁目标。</summary> |
| `void Update(float deltaTime, Vector3 ownerPosition)` | 749 | summary>每帧更新（时间衰减遗忘）。</summary> |
| `void ClearAll()` | 773 | summary>清除所有记忆。</summary> |

#### `YamaEngine.AI.AICommunication`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:786`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / AI 通讯系统。广播/请求/回应/团队协调。 / /summary>

#### `YamaEngine.AI.MessageType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:788`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`

#### `YamaEngine.AI.AIMessage`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:803`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MessageType Type` | 805 |  |
| `YamaEngine.GameFramework.Actor? Sender` | 806 |  |
| `YamaEngine.GameFramework.Actor? Target` | 807 |  |
| `Vector3 Position` | 808 |  |
| `float Timestamp` | 809 |  |
| `Dictionary<string, object> Data` | 810 |  |
| `Action<AIController, AIMessage>? OnMessageReceived` | 820 | summary>消息处理回调。</summary> |
| `float MessageLifespan` | 822 |  |
| `void RegisterMember(AITeamId teamId, AIController controller)` | 825 | summary>注册团队成员。</summary> |
| `void UnregisterMember(AITeamId teamId, AIController controller)` | 834 | summary>注销团队成员。</summary> |
| `void Broadcast(AITeamId teamId, AIMessage message)` | 841 | summary>广播消息到全队。</summary> |
| `void SendRequest(AITeamId teamId, AIMessage message)` | 847 | summary>发送请求（等待回应）。</summary> |
| `void ProcessMessages(float currentTime)` | 853 | summary>处理消息队列。</summary> |
| `void CoordinateAttack(AITeamId teamId, YamaEngine.GameFramework.Actor sender,` | 881 | summary>协同攻击：通知队友攻击同一目标。</summary> |
| `void Flank(AITeamId teamId, YamaEngine.GameFramework.Actor sender,` | 895 | summary>包抄：通知队友从侧翼进攻。</summary> |

#### `YamaEngine.AI.AIController`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/AIControllerSystem.cs:915`
- 继承/泛型尾缀：`: YamaEngine.GameFramework.PlayerController`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / AI 控制器。继承 PlayerController，管理 AI 决策、状态、感知、行为树和导航。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AIStateType CurrentStateType` | 922 |  |
| `Action<AIStateType, AIStateType>? OnStateChanged` | 925 | summary>状态变更回调。</summary> |
| `BehaviorTree? CurrentBehaviorTree` | 929 |  |
| `BehaviorTreeInstance? BehaviorTreeInstance` | 930 |  |
| `AIPerceptionComponent Perception` | 934 |  |
| `NavAgent? NavAgent` | 938 |  |
| `AIDecisionMaker DecisionMaker` | 942 |  |
| `AIMemory Memory` | 946 |  |
| `AICommunication Communication` | 950 |  |
| `AITeamId TeamId` | 951 |  |
| `float HealthPercent` | 955 |  |
| `new Vector3 Position` | 958 | summary>获取位置。</summary> |
| `override void Possess(YamaEngine.GameFramework.Pawn pawn)` | 963 | summary>占据 Pawn 时初始化 AI 系统。</summary> |
| `override void OnTick(float deltaTime)` | 1056 | summary> |
| `void TickAI(float deltaTime)` | 1063 | summary>AI 控制器每帧 Tick。</summary> |
| `void AddState(AIState state)` | 1148 |  |
| `void AddTransition(AIStateTransition transition)` | 1154 |  |
| `void ForceState(AIStateType stateType)` | 1160 |  |
| `void StartBehaviorTree()` | 1174 |  |
| `void StopBehaviorTree()` | 1183 |  |
| `void RestartBehaviorTree()` | 1193 |  |
| `void PerformAttack(YamaEngine.GameFramework.Actor target)` | 1201 |  |
| `void MoveTo(Vector3 target)` | 1207 |  |
| `void StopMovement()` | 1212 |  |
| `EQSQuery? EQSQuery` | 1220 | summary>EQS 查询模板 (运行时用于查询最佳位置/目标)。</summary> |
| `EQSResult RunEQSQuery()` | 1227 | summary> |

### 源文件 `YamaEngine/AI/AIPerceptionSystem.cs`

该文件 1046 行；下列 17 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.AI.AIPerceptionState`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 感知状态。 / /summary>

#### `YamaEngine.AI.AIPerceptionEventType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:44`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 感知事件类型。 / /summary>

#### `YamaEngine.AI.AISenseType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 感官类型标识。 / /summary>

#### `YamaEngine.AI.AITeamId`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:68`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 团队ID。 / /summary>

#### `YamaEngine.AI.AIStimulus`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:84`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / AI 刺激。描述一个感知事件的全部信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `YamaEngine.GameFramework.Actor Source` | 87 | summary>来源 Actor。</summary> |
| `Vector3 Position` | 89 | summary>刺激位置（世界坐标）。</summary> |
| `float Age` | 91 | summary>刺激年龄（秒），从产生至今经过的时间。</summary> |
| `float Intensity` | 93 | summary>刺激强度 (0~1)。</summary> |
| `AISenseType SenseType` | 95 | summary>感官类型。</summary> |
| `AIPerceptionState PerceptionState` | 97 | summary>感知状态。</summary> |
| `Vector3 Direction` | 99 | summary>刺激方向（从感知者指向来源）。</summary> |
| `float Timestamp` | 101 | summary>创建时间戳。</summary> |
| `AIStimulus()` | 103 |  |
| `AIStimulus(YamaEngine.GameFramework.Actor source, Vector3 position, AISenseType senseType,` | 108 |  |
| `void ResetAge(float currentTime)` | 119 |  |
| `void SetTimestamp(float currentTime)` | 125 | summary>更新时间戳（由感知系统在重新注册/刷新时调用）。</summary> |

#### `YamaEngine.AI.AIPerceptionEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:138`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 感知事件。通知感知组件目标变化。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AIPerceptionEventType EventType` | 140 |  |
| `YamaEngine.GameFramework.Actor Target` | 141 |  |
| `AIStimulus Stimulus` | 142 |  |
| `AIPerceptionComponent Sender` | 143 |  |
| `AIPerceptionEvent()` | 145 |  |
| `AIPerceptionEvent(AIPerceptionEventType type, YamaEngine.GameFramework.Actor target,` | 147 |  |

#### `YamaEngine.AI.AISenseConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:164`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 单个感官的配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 166 |  |
| `float Sensitivity` | 167 |  |
| `float Range` | 168 |  |
| `float Angle` | 169 |  |
| `float MaxAge` | 170 |  |
| `float MinIntensity` | 171 |  |
| `bool DebugDraw` | 172 |  |

#### `YamaEngine.AI.AIPerceptionConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:178`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 感知组件配置集合。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AISenseConfig SightConfig` | 180 |  |
| `AISenseConfig HearingConfig` | 185 |  |
| `AISenseConfig DamageConfig` | 190 |  |
| `AISenseConfig TouchConfig` | 195 |  |
| `AISenseConfig PredictionConfig` | 200 |  |

#### `YamaEngine.AI.AISense`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:213`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / AI 感官基类。定义感官的更新、注册、配置接口。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AISenseType SenseType` | 215 |  |
| `string SenseName` | 216 |  |
| `bool IsEnabled` | 217 |  |
| `abstract void Update(AIPerceptionComponent perceptionComponent, float deltaTime, float currentTime)` | 220 | summary>更新感官（每帧调用）。</summary> |
| `virtual void RegisterTarget(YamaEngine.GameFramework.Actor target)` | 223 | summary>注册一个可被感知的目标。</summary> |
| `virtual void UnregisterTarget(YamaEngine.GameFramework.Actor target)` | 226 | summary>注销一个目标。</summary> |
| `virtual void Configure(AISenseConfig config)` | 229 | summary>配置感官。</summary> |
| `virtual void DebugDraw(AIPerceptionComponent perceptionComponent,` | 232 | summary>调试绘制。</summary> |

#### `YamaEngine.AI.AISense_Sight`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:244`
- 继承/泛型尾缀：`: AISense`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 视觉感官。视距/视野角度/视锥/后视忽略/环境遮挡检测/灯光影响。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SightRange` | 247 | summary>视距。</summary> |
| `float FieldOfView` | 249 | summary>视野角度（度）。</summary> |
| `float PeripheralVision` | 251 | summary>后视距离（视锥之外的感知距离）。</summary> |
| `float MaxAge` | 253 | summary>感知年龄限制（秒）。</summary> |
| `float MinIntensity` | 255 | summary>最小感知强度。</summary> |
| `bool IgnoreFriendly` | 257 | summary>是否忽略友方。</summary> |
| `bool EnableOcclusionCheck` | 259 | summary>是否启用环境遮挡检测。</summary> |
| `bool EnableLightInfluence` | 261 | summary>是否受灯光影响。</summary> |
| `float LightInfluence` | 263 | summary>灯光影响系数。</summary> |
| `Func<Vector3, Vector3, bool> RaycastCheck` | 266 | summary>射线检测回调。</summary> |
| `AISense_Sight()` | 268 |  |
| `override void Configure(AISenseConfig config)` | 274 |  |
| `override void Update(AIPerceptionComponent perceptionComponent, float deltaTime, float currentTime)` | 282 |  |
| `override void DebugDraw(AIPerceptionComponent perceptionComponent,` | 341 |  |

#### `YamaEngine.AI.AISense_Hearing`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:388`
- 继承/泛型尾缀：`: AISense`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 听觉感官。听觉范围/噪音强度/年龄衰减/环境噪声。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float HearingRange` | 390 |  |
| `float MinNoiseIntensity` | 391 |  |
| `float MaxAge` | 392 |  |
| `float AgeDecayRate` | 393 |  |
| `float AmbientNoise` | 394 |  |
| `AISense_Hearing()` | 400 |  |
| `override void Configure(AISenseConfig config)` | 406 |  |
| `void ReportNoiseEvent(Vector3 position, float intensity, float currentTime)` | 414 | summary>触发声音事件。</summary> |
| `void ReportNoiseEvent(YamaEngine.GameFramework.Actor source, float intensity, float currentTime)` | 420 | summary>报告由Actor发出的噪音。</summary> |
| `override void Update(AIPerceptionComponent perceptionComponent, float deltaTime, float currentTime)` | 426 |  |
| `override void DebugDraw(AIPerceptionComponent perceptionComponent,` | 467 |  |

#### `YamaEngine.AI.AISense_Damage`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:484`
- 继承/泛型尾缀：`: AISense`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 伤害感知感官。来源/方向/强度。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DamageRange` | 486 |  |
| `float MinDamageIntensity` | 487 |  |
| `float MaxAge` | 488 |  |
| `AISense_Damage()` | 494 |  |
| `override void Configure(AISenseConfig config)` | 500 |  |
| `void ReportDamageEvent(YamaEngine.GameFramework.Actor instigator, Vector3 position,` | 508 | summary>报告伤害事件。</summary> |
| `override void Update(AIPerceptionComponent perceptionComponent, float deltaTime, float currentTime)` | 514 |  |

#### `YamaEngine.AI.AISense_Touch`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:558`
- 继承/泛型尾缀：`: AISense`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 触觉感官。接触碰撞触发。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TouchRadius` | 560 |  |
| `float MaxAge` | 561 |  |
| `AISense_Touch()` | 567 |  |
| `override void Configure(AISenseConfig config)` | 573 |  |
| `void ReportTouchEvent(YamaEngine.GameFramework.Actor other, Vector3 contactPoint,` | 580 | summary>报告接触碰撞事件。</summary> |
| `override void Update(AIPerceptionComponent perceptionComponent, float deltaTime, float currentTime)` | 586 |  |

#### `YamaEngine.AI.AISense_Prediction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:615`
- 继承/泛型尾缀：`: AISense`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 预测感官。预测目标移动轨迹。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PredictionRange` | 617 |  |
| `float PredictionTime` | 618 |  |
| `float MaxAge` | 619 |  |
| `float MinConfidence` | 620 |  |
| `AISense_Prediction()` | 622 |  |
| `override void Configure(AISenseConfig config)` | 628 |  |
| `Vector3 PredictTargetPosition(YamaEngine.GameFramework.Actor target,` | 636 | summary>预测目标未来的位置。</summary> |
| `bool WillTargetReach(YamaEngine.GameFramework.Actor target,` | 644 | summary>预测目标是否会到达某位置。</summary> |
| `override void Update(AIPerceptionComponent perceptionComponent, float deltaTime, float currentTime)` | 654 |  |

#### `YamaEngine.AI.AIPerceptionComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:697`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / AI 感知组件。附着到 Pawn，管理所有感官和感知结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `YamaEngine.GameFramework.Pawn OwnerPawn` | 700 | summary>所属 Pawn。</summary> |
| `AIPerceptionConfig Config` | 703 | summary>感知配置。</summary> |
| `AITeamId TeamId` | 706 | summary>团队ID。</summary> |
| `List<YamaEngine.GameFramework.Actor> RegisteredTargets` | 709 | summary>已注册的可感知目标列表。</summary> |
| `List<AISense> Senses` | 713 | summary>已激活的感官列表。</summary> |
| `Action<AIPerceptionEvent> OnPerceptionUpdated` | 720 | summary>事件回调。</summary> |
| `Action<YamaEngine.GameFramework.Actor, AIStimulus> OnTargetAdded` | 723 | summary>目标新增回调。</summary> |
| `Action<YamaEngine.GameFramework.Actor> OnTargetLost` | 726 | summary>目标丢失回调。</summary> |
| `AIPerceptionComponent()` | 730 |  |
| `void Initialize(YamaEngine.GameFramework.Pawn owner)` | 733 | summary>初始化感知组件。</summary> |
| `void RegisterDefaultSenses()` | 740 | summary>注册默认感官。</summary> |
| `void AddSense(AISense sense)` | 760 | summary>添加自定义感官。</summary> |
| `void RemoveSense(AISenseType senseType)` | 766 | summary>移除感官。</summary> |
| `T GetSense<T>() where T : AISense` | 772 | summary>获取指定类型的感官。</summary> |
| `void RegisterTarget(YamaEngine.GameFramework.Actor target)` | 780 | summary>注册可感知的目标。</summary> |
| `void UnregisterTarget(YamaEngine.GameFramework.Actor target)` | 789 | summary>注销目标。</summary> |
| `void Update(float deltaTime)` | 799 | summary>每帧更新感知。</summary> |
| `void RegisterStimulus(YamaEngine.GameFramework.Actor source, AIStimulus stimulus)` | 821 | summary>注册刺激。</summary> |
| `void ForgetTarget(YamaEngine.GameFramework.Actor target)` | 844 | summary>忘记目标。</summary> |
| `Dictionary<YamaEngine.GameFramework.Actor, AIStimulus> GetKnownTargets()` | 855 | summary>获取所有已知目标。</summary> |
| `AIStimulus GetStimulusForTarget(YamaEngine.GameFramework.Actor target)` | 861 | summary>获取指定目标的最新刺激。</summary> |
| `YamaEngine.GameFramework.Actor GetClosestTarget()` | 868 | summary>获取最近的已感知目标。</summary> |
| `List<YamaEngine.GameFramework.Actor> GetTargetsBySense(AISenseType senseType)` | 888 | summary>按感官类型筛选已知目标。</summary> |
| `bool IsSameTeam(YamaEngine.GameFramework.Actor other)` | 900 | summary>检查是否与目标同一队伍。</summary> |
| `void ClearAll()` | 923 | summary>清除所有感知信息。</summary> |

#### `YamaEngine.AI.AITeamPerception`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:937`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 团队感知管理器。同一队伍共享感知信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float ShareMinIntensity` | 943 | summary>共享信息的最小强度阈值。</summary> |
| `bool EnableSharing` | 946 | summary>是否启用团队共享。</summary> |
| `void RegisterMember(AITeamId teamId, AIPerceptionComponent component)` | 949 | summary>注册团队成员。</summary> |
| `void UnregisterMember(AITeamId teamId, AIPerceptionComponent component)` | 958 | summary>注销团队成员。</summary> |
| `void SharePerception()` | 965 | summary>共享感知信息（每帧调用）。</summary> |
| `int GetTeamMemberCount(AITeamId teamId)` | 997 | summary>获取团队成员数量。</summary> |

#### `YamaEngine.AI.AIPerceptionDebug`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AIPerceptionSystem.cs:1012`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 感知调试可视化。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool ShowSightCone` | 1014 |  |
| `bool ShowHearingRange` | 1015 |  |
| `bool ShowPerceptionLines` | 1016 |  |
| `bool ShowStimulusPositions` | 1017 |  |
| `Action<string, Vector3, Vector3> DrawLine` | 1019 |  |
| `Action<Vector3, float, Vector3> DrawSphere` | 1020 |  |
| `void Draw(AIPerceptionComponent perceptionComponent)` | 1023 | summary>绘制感知调试信息。</summary> |

### 源文件 `YamaEngine/AI/AdvancedNavigationSystem.cs`

该文件 2073 行；下列 15 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.ECS`

#### `YamaEngine.AI.AdvancedNavMeshConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AdvancedNavigationSystem.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 高级 NavMesh 生成配置。在基础 NavMeshBuildConfig 之上扩展了更完整的 Agent / 描述与 Recast 风格的细分参数。生成器据此裁剪可行走区域。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CellSize = 0.3f` | 54 | summary>体素单元格大小（XZ 平面，世界单位）。</summary> |
| `float CellHeight = 0.2f` | 56 | summary>体素单元格高度（Y 轴，世界单位）。</summary> |
| `float AgentRadius = 0.5f` | 60 | summary>Agent 半径（用于沿可行走边界内缩，避免擦墙）。</summary> |
| `float AgentHeight = 2.0f` | 62 | summary>Agent 高度（决定可行走上方净空）。</summary> |
| `float AgentMaxStep = 0.4f` | 64 | summary>Agent 最大可攀爬台阶高度。</summary> |
| `float AgentMaxSlope = 45.0f` | 66 | summary>Agent 可行走的最大坡度（度）。</summary> |
| `int MinRegionArea = 8` | 70 | summary>区域最小面积（体素数），小于此值的孤立区域被剔除。</summary> |
| `int MergeRegionArea = 20` | 72 | summary>合并区域面积阈值。</summary> |
| `float ContourMaxError = 1.3f` | 74 | summary>轮廓简化最大误差（世界单位）。</summary> |
| `int MaxVertsPerPoly = 6` | 76 | summary>每个多边形最大顶点数（凸分割上限）。</summary> |
| `float TileSize = 64.0f` | 80 | summary>Tile 边长（世界单位）。</summary> |
| `float TileBorderSize = 4.0f` | 82 | summary>Tile 边界重叠区（用于跨 Tile 邻接拼接，世界单位）。</summary> |
| `float WalkableNormalY` | 85 | summary>按 Agent 描述派生可行走坡度阈值（法线 Y 分量下限）。</summary> |
| `int WalkableHeightVoxels` | 87 | summary>按 Agent 描述派生可行走高度（体素层数）。</summary> |
| `int WalkableClimbVoxels` | 89 | summary>按 Agent 描述派生可攀爬高度（体素层数）。</summary> |
| `int WalkableRadiusVoxels` | 91 | summary>按 Agent 半径派生边界内缩体素数。</summary> |

#### `YamaEngine.AI.SpanRegion`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/AdvancedNavigationSystem.cs:99`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>体素 span 的区域标记类别。</summary>

#### `YamaEngine.AI.CompactHeightfield`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AdvancedNavigationSystem.cs:121`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 紧凑高度场（Compact Heightfield）。在原始 Heightfield 基础上去除不可通行体素， / 仅保留可通行 span，并建立邻接连通图，供区域分割与轮廓提取使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 124 | summary>X 方向体素数。</summary> |
| `int Height` | 126 | summary>Z 方向体素数。</summary> |
| `int Depth` | 128 | summary>Y 方向体素数。</summary> |
| `int[] ColumnHeads` | 130 | summary>每个体素列起始 span 索引（-1 表示空列）。</summary> |
| `CompactSpan[] Spans` | 132 | summary>所有 span（扁平存储）。</summary> |
| `int SpanCount` | 134 | summary>已填充的 span 数量。</summary> |
| `int RegionCount` | 136 | summary>已分配的区域数量。</summary> |
| `int MaxRegions` | 138 | summary>最大区域数量。</summary> |
| `int[] ColumnOffsets` | 140 | summary>每列的起始 span 索引（与 Spans 对应）。</summary> |
| `int[] ColumnCounts` | 142 | summary>每列的 span 数量。</summary> |
| `Vector3 BoundsMin` | 144 | summary>包围盒最小值。</summary> |
| `Vector3 BoundsMax` | 146 | summary>包围盒最大值。</summary> |
| `Vector3 BMin` | 148 | summary>包围盒最小值别名。</summary> |
| `Vector3 BMax` | 150 | summary>包围盒最大值别名。</summary> |
| `float CellSize` | 152 | summary>单元格大小。</summary> |
| `float CellHeight` | 154 | summary>单元格高度。</summary> |
| `float WalkableHeight` | 156 | summary>可行走高度。</summary> |
| `float WalkableRadius` | 158 | summary>可行走半径。</summary> |
| `int WalkableClimbVoxels` | 160 | summary>可行走爬升体素数。</summary> |
| `CompactSpan[,,] Cells` | 162 | summary>三维体素格（NavMeshBakingReal 使用）。</summary> |
| `ushort[] Dist` | 164 | summary>距离场。</summary> |
| `byte[] Area` | 166 | summary>面积/区域标记。</summary> |
| `CompactHeightfield(int width, int height)` | 169 | summary>创建紧凑高度场。</summary> |
| `CompactHeightfield(int width, int height, int depth, int spanCount)` | 184 | summary>创建紧凑高度场（NavMeshGenerator 使用）。</summary> |
| `int Index(int x, int z)` | 198 | summary>计算某个体素列 (x,z) 对应的扁平索引。</summary> |
| `int AddSpan(int cellX, int cellZ, int bottom, int top, SpanRegion region)` | 201 | summary>添加一个 span 并返回其在 Spans 中的索引。</summary> |

#### `YamaEngine.AI.DetailedMesh`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AdvancedNavigationSystem.cs:220`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 详细网格（Detailed Mesh）。在凸多边形导航网格之上叠加带真实高度细节的三角网， / 用于精确的高度采样与角色足部贴合。参考 Recast 的 rcPolyMeshDetail。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> Vertices = new()` | 223 | summary>详细顶点（含高度细节）。</summary> |
| `List<int> Triangles = new()` | 225 | summary>详细三角形索引（每 3 个一组）。</summary> |
| `List<int> PolyMeshBases = new()` | 227 | summary>每个多边形对应的子三角网起始索引（与 NavPoly 一一对应）。</summary> |
| `List<int> PolyMeshTris = new()` | 229 | summary>每个多边形对应的子三角形数量。</summary> |

#### `YamaEngine.AI.NavMeshTile`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AdvancedNavigationSystem.cs:241`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航网格瓦片。承载单个 Tile 的局部导航数据：基础 NavTile（与 NavigationSystem / 兼容的顶点/多边形）、紧凑高度场、详细网格、多边形 BVH、局部导航链接与盐值校验。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridX` | 244 | summary>Tile 网格坐标 X。</summary> |
| `int GridZ` | 246 | summary>Tile 网格坐标 Z。</summary> |
| `Vector3 BoundsMin` | 248 | summary>Tile 包围盒最小值。</summary> |
| `Vector3 BoundsMax` | 250 | summary>Tile 包围盒最大值。</summary> |
| `uint Salt = 1` | 252 | summary>盐值（用于多边形引用校验，Tile 重建后递增以使旧引用失效）。</summary> |
| `bool IsLoaded = true` | 254 | summary>是否已加载到内存。</summary> |
| `long LastAccessFrame` | 256 | summary>最后访问帧号（供 LRU 缓存淘汰使用）。</summary> |
| `NavTile? BaseTile` | 259 | summary>基础导航瓦片（与 NavigationSystem 的 NavMeshData 共享顶点/多边形）。</summary> |
| `CompactHeightfield? CompactField` | 262 | summary>紧凑高度场（可空，未生成详细数据时为 null）。</summary> |
| `DetailedMesh? Detail` | 265 | summary>详细网格（可空）。</summary> |
| `List<NavMeshLink> Links = new()` | 268 | summary>本 Tile 内的导航链接（传送门/跳跃点/梯子）。</summary> |
| `int BvhRoot = -1` | 271 | summary>多边形 BVH 根节点索引（-1 表示未构建）。</summary> |
| `List<TileBvhNode> BvhNodes = new()` | 273 | summary>BVH 节点列表（构建后填充）。</summary> |
| `int TileX` | 277 | summary>Tile 网格坐标 X（别名 GridX）。</summary> |
| `int TileY` | 279 | summary>Tile 网格坐标 Z（别名 GridZ）。</summary> |
| `Vector3 Bmin` | 281 | summary>瓦片包围盒最小值（别名 BoundsMin）。</summary> |
| `Vector3 Bmax` | 283 | summary>瓦片包围盒最大值（别名 BoundsMax）。</summary> |
| `List<NavMeshOffMeshConnection> OffMeshCons = new()` | 285 | summary>离网连接（OffMeshConnection）列表。</summary> |
| `List<NavMeshBVNode> BVTree = new()` | 287 | summary>多边形 BVH（NavMeshQuery 查询用）。</summary> |
| `int PolyCount` | 290 | summary>获取多边形总数。</summary> |
| `List<Vector3>? Verts` | 293 |  |
| `List<NavPoly>? Polys` | 294 |  |
| `void BuildBvh()` | 297 | summary>构建多边形 BVH 以加速点-多边形查询。</summary> |

#### `YamaEngine.AI.TileBvhNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AdvancedNavigationSystem.cs:355`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>Tile 多边形 BVH 节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 BoundsMin` | 358 | summary>节点包围盒最小值。</summary> |
| `Vector3 BoundsMax` | 360 | summary>节点包围盒最大值。</summary> |
| `bool IsLeaf` | 362 | summary>是否叶节点。</summary> |
| `int Left = -1` | 364 | summary>左子节点索引。</summary> |
| `int Right = -1` | 366 | summary>右子节点索引。</summary> |
| `List<int> PolyIds = new()` | 368 | summary>叶节点包含的多边形 id 列表。</summary> |

#### `YamaEngine.AI.NavMeshLinkType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/AdvancedNavigationSystem.cs:376`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>高级导航链接类型。比基础 LinkType 更细化。</summary>

#### `YamaEngine.AI.NavMeshLink`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AdvancedNavigationSystem.cs:394`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航链接。连接两个非邻接多边形或空间位置，用于实现跳跃点、梯子、传送门等 / 无法通过普通邻接表达的通行方式。可附加到 NavMeshTile 或全局 DynamicNavMesh。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 397 | summary>唯一标识。</summary> |
| `Vector3 Start` | 399 | summary>起始位置（世界空间）。</summary> |
| `Vector3 End` | 401 | summary>结束位置（世界空间）。</summary> |
| `int FromPolyRef` | 403 | summary>起始多边形引用（0 表示未绑定）。</summary> |
| `int ToPolyRef` | 405 | summary>结束多边形引用。</summary> |
| `float Radius = 0.5f` | 407 | summary>链接半径（影响判定范围）。</summary> |
| `bool Bidirectional = true` | 409 | summary>是否双向可通行。</summary> |
| `NavMeshLinkType Type = NavMeshLinkType.Jump` | 411 | summary>链接类型。</summary> |
| `float CostModifier = 1.0f` | 413 | summary>通行成本修正系数（>1 更不倾向走）。</summary> |
| `bool IsEnabled = true` | 415 | summary>是否启用。</summary> |
| `int TileX = -1` | 417 | summary>所属 Tile 网格坐标（-1 表示全局链接）。</summary> |
| `int TileZ = -1` | 419 | summary>所属 Tile 网格坐标。</summary> |
| `NavLink ToBaseLink()` | 422 | summary>转换为基础 NavLink（供 NavigationSystem 使用）。</summary> |

#### `YamaEngine.AI.NavMeshModifier`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AdvancedNavigationSystem.cs:454`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航网格修改器。作用于一个世界空间盒体范围，对该范围内的多边形执行区域重标记 / 或通行成本覆盖。常用于：标记草地为高成本、标记禁区为不可通行、降低道路成本等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 457 | summary>唯一标识。</summary> |
| `Vector3 Center` | 459 | summary>作用盒体中心。</summary> |
| `Vector3 HalfSize` | 461 | summary>作用盒体半尺寸。</summary> |
| `int OverrideAreaId = -1` | 463 | summary>要写入的区域 id（-1 表示不修改区域，仅改成本）。</summary> |
| `ushort OverrideFlags` | 465 | summary>要写入的标志位（按位覆盖；0 表示不改）。</summary> |
| `float OverrideCost = -1f` | 467 | summary>通行成本覆盖（<=0 表示不覆盖）。</summary> |
| `bool IgnoreY = true` | 469 | summary>是否忽略 Y 轴（仅在 XZ 平面判断）。</summary> |
| `bool IsEnabled = true` | 471 | summary>是否启用。</summary> |
| `bool Contains(Vector3 p)` | 474 | summary>判断世界点是否落在修改器作用范围内。</summary> |
| `bool ApplyToPoly(NavMeshData data, int polyRef)` | 488 | summary>将修改器应用到一个多边形（返回是否被修改）。</summary> |

#### `YamaEngine.AI.NavMeshTileCache`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AdvancedNavigationSystem.cs:510`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航网格瓦片缓存。以 LRU（最近最少使用）策略管理 NavMeshTile 的加载与卸载， / 支持大世界流式导航网格：仅保留玩家周围一定数量的 Tile 在内存中，远离的 Tile

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Capacity` | 522 | summary>缓存容量（最多驻留 Tile 数）。</summary> |
| `int LoadedCount` | 524 | summary>当前驻留 Tile 数。</summary> |
| `int CacheHits` | 526 | summary>缓存命中次数。</summary> |
| `int CacheMisses` | 528 | summary>缓存未命中次数。</summary> |
| `NavMeshTileCache(int maxTiles = 64)` | 532 | summary>创建瓦片缓存。</summary> |
| `void RegisterLoader(int x, int z, Func<NavMeshTile?> loader)` | 538 | summary>注册一个 Tile 的延迟加载器（按需加载）。</summary> |
| `void Put(NavMeshTile tile)` | 544 | summary>直接放入一个已构建好的 Tile。</summary> |
| `NavMeshTile? Get(int x, int z)` | 561 | summary>获取一个 Tile，不存在则尝试通过加载器加载。未命中返回 null。</summary> |
| `bool IsLoaded(int x, int z)` | 587 | summary>判断 Tile 是否已驻留。</summary> |
| `bool Unload(int x, int z)` | 590 | summary>显式卸载一个 Tile。</summary> |
| `void UpdateStreaming(Vector3 viewerPos, Vector3 origin, float tileSize, int radiusInTiles)` | 603 | summary>预加载玩家周围的 Tile，卸载超出半径的 Tile。</summary> |
| `void Clear()` | 629 | summary>清空缓存。</summary> |

#### `YamaEngine.AI.AdvancedNavMeshGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AdvancedNavigationSystem.cs:667`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 高级导航网格生成器。实现完整 Recast 风格生成管线，并在每步增加更精细的处理： / 体素化 → 区域标记(Walkable/Solid/Open) → 紧凑高度场 → 轮廓提取 →

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AdvancedNavMeshConfig Config` | 670 | summary>生成配置。</summary> |
| `AdvancedNavMeshGenerator() : this(new AdvancedNavMeshConfig())` | 673 | summary>用默认配置创建生成器。</summary> |
| `AdvancedNavMeshGenerator(AdvancedNavMeshConfig config)` | 676 | summary>用指定配置创建生成器。</summary> |
| `NavMeshData Build(Vector3[] vertices, int[] indices, Vector3 origin, Vector3 worldSize,` | 690 | summary> |

#### `YamaEngine.AI.AdvancedPathSmoother`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/AdvancedNavigationSystem.cs:1245`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 高级路径平滑器。在基础 PathSmoother（仅 Funnel）之上补充： / · String Pulling（拉绳算法，等价于漏斗的另一种表述）

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<Vector3> FunnelSmooth(NavMeshData navData, List<int> polyPath, Vector3 startPos, Vector3 endPos)` | 1248 | summary>使用 Funnel（漏斗/拉绳）算法平滑多边形路径，返回最短拐点序列。</summary> |
| `static List<Vector3> StringPull(List<(Vector3 left, Vector3 right)> portals)` | 1260 | summary> |
| `static List<Vector3> BezierSmooth(List<Vector3> path, int segmentsPerSpan = 8, float control = 0.3f)` | 1322 | summary> |
| `static List<Vector3> InterpolateUniform(List<Vector3> path, float spacing)` | 1351 | summary>按固定间距重采样路径，得到均匀间距点序列，便于匀速移动。</summary> |

#### `YamaEngine.AI.DynamicNavMesh`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AdvancedNavigationSystem.cs:1413`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 动态导航网格。在运行时支持障碍物添加/移除触发局部重建、NavMeshModifier 区域 / 成本修改、NavMeshLink 传送门/跳跃点/梯子管理。内部维护脏 Tile 集合，按需重建。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int DirtyTileCount` | 1427 | summary>脏 Tile 数量。</summary> |
| `int ModifierCount` | 1429 | summary>修改器数量。</summary> |
| `int LinkCount` | 1431 | summary>导航链接数量。</summary> |
| `DynamicNavMesh(NavMeshData data, AdvancedNavMeshGenerator generator,` | 1434 | summary>构造动态导航网格。</summary> |
| `void SetSceneInput(Vector3[] vertices, int[] indices)` | 1443 | summary>设置场景几何输入（用于脏 Tile 重建时重新体素化）。</summary> |
| `void AddObstacle(Vector3 position, float radius)` | 1450 | summary>添加障碍物并标记受影响 Tile 为脏。</summary> |
| `void RemoveObstacle(Vector3 position, float radius)` | 1456 | summary>移除障碍物并标记受影响 Tile 为脏。</summary> |
| `NavMeshModifier AddModifier(Vector3 center, Vector3 halfSize, int areaId = -1, float cost = -1f)` | 1462 | summary>添加导航网格修改器。</summary> |
| `bool RemoveModifier(int modifierId)` | 1478 | summary>移除修改器。</summary> |
| `NavMeshLink AddLink(Vector3 start, Vector3 end, NavMeshLinkType type = NavMeshLinkType.Jump,` | 1494 | summary>添加导航链接（传送门/跳跃点/梯子）。</summary> |
| `bool RemoveLink(int linkId)` | 1522 | summary>移除导航链接。</summary> |
| `void ProcessDirty()` | 1536 | summary>处理所有脏 Tile：重新生成并应用修改器。</summary> |
| `void ApplyAllModifiers()` | 1568 | summary>将所有修改器应用到 NavMesh。</summary> |
| `List<NavMeshLink> GetLinks()` | 1588 | summary>获取所有导航链接。</summary> |
| `List<NavMeshModifier> GetModifiers()` | 1591 | summary>获取所有修改器。</summary> |

#### `YamaEngine.AI.AdvancedCrowdManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AdvancedNavigationSystem.cs:1620`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 高级人群管理器。在基础 CrowdManager（RVO 避障）之上增加显式的代理分离 / (Separation)、队列等待 (Queue) 与动态避让速度调整。每个代理可独立开关各行为。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EnableSeparation = true` | 1628 | summary>是否启用代理分离行为。</summary> |
| `bool EnableQueue = true` | 1630 | summary>是否启用队列等待行为。</summary> |
| `bool EnableRVO = true` | 1632 | summary>是否启用 RVO 避障。</summary> |
| `float SeparationStrength = 3.0f` | 1634 | summary>分离力强度系数。</summary> |
| `float QueueSlowDistance = 1.5f` | 1636 | summary>队列减速距离。</summary> |
| `int AgentCount` | 1639 | summary>代理数量。</summary> |
| `AdvancedCrowdManager(NavigationSystem navSystem)` | 1642 | summary>构造人群管理器。</summary> |
| `CrowdAgent AddAgent(Vector3 position, float radius = 0.5f, float maxSpeed = 3.5f, int entityId = -1)` | 1648 | summary>添加代理。</summary> |
| `bool RemoveAgent(int agentId)` | 1665 | summary>移除代理。</summary> |
| `CrowdAgent? GetAgent(int agentId)` | 1674 | summary>获取代理。</summary> |
| `List<CrowdAgent> GetAgents()` | 1678 | summary>获取所有代理。</summary> |
| `void SetAgentTarget(int agentId, Vector3 target)` | 1681 | summary>设置代理目标并计算路径。</summary> |
| `void Update(float dt)` | 1694 | summary> |

#### `YamaEngine.AI.AdvancedNavigationSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/AdvancedNavigationSystem.cs:1859`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：32
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 高级导航系统。整合高级生成器、瓦片缓存、高级查询、动态导航网格与高级人群管理， / 并与基础 NavigationSystem、ECS 双向对接。可作为 ISystem 注册到 ECS 主循环。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1862 | summary>系统名称。</summary> |
| `NavigationSystem? BaseSystem` | 1865 | summary>基础导航系统引用（复用其 NavMeshData/寻路/ECS 绑定）。</summary> |
| `NavMeshData? NavData` | 1868 | summary>高级导航网格数据（与 BaseSystem.NavData 共享）。</summary> |
| `AdvancedNavMeshGenerator? Generator` | 1871 | summary>高级生成器。</summary> |
| `NavMeshTileCache TileCache` | 1874 | summary>瓦片缓存（LRU 流式加载）。</summary> |
| `NavMeshQuery? Query` | 1877 | summary>高级查询器。</summary> |
| `DynamicNavMesh? Dynamic` | 1880 | summary>动态导航网格。</summary> |
| `AdvancedCrowdManager? Crowd` | 1883 | summary>高级人群管理器。</summary> |
| `Dictionary<(int x, int z), NavMeshTile> AdvancedTiles` | 1886 | summary>每 Tile 高级数据。</summary> |
| `int StreamingRadius = 3` | 1892 | summary>流式加载半径（Tile 数）。</summary> |
| `bool EnableStreaming = true` | 1895 | summary>是否启用瓦片流式加载。</summary> |
| `event Action<string>? OnLogMessage` | 1898 | summary>日志事件。</summary> |
| `int TileCacheCapacity = 64` | 1901 | summary>瓦片缓存容量。</summary> |
| `AdvancedNavigationSystem()` | 1904 | summary>构造高级导航系统。</summary> |
| `void Bind(NavigationSystem baseSystem, EntityComponentSystem ecs)` | 1911 | summary>绑定基础导航系统与 ECS。</summary> |
| `void BuildNavMesh(Vector3[] vertices, int[] indices, Vector3 origin, Vector3 worldSize,` | 1924 | summary> |
| `List<Vector3>? FindPath(Vector3 start, Vector3 end)` | 1953 | summary>查找路径（高级：A* + 漏斗平滑）。</summary> |
| `int FindNearestPoly(Vector3 pos, out Vector3 closestPos, out bool posOverPoly)` | 1959 | summary>查找最近多边形。</summary> |
| `int ProjectPoint(Vector3 point, out Vector3 projected)` | 1969 | summary>点到导航网格投影。</summary> |
| `float FindDistanceToWall(Vector3 center, float maxRadius, out Vector3 hitPos, out Vector3 hitNormal)` | 1977 | summary>到墙距离。</summary> |
| `bool IsReachable(Vector3 start, Vector3 end)` | 1985 | summary>可达性检查。</summary> |
| `bool FindRandomPoint(out Vector3 point)` | 1988 | summary>随机可达点。</summary> |
| `void AddObstacle(Vector3 position, float radius)` | 1996 | summary>添加障碍物。</summary> |
| `void ProcessDynamic()` | 1999 | summary>处理脏 Tile 重建。</summary> |
| `NavMeshLink? AddLink(Vector3 start, Vector3 end, NavMeshLinkType type = NavMeshLinkType.Jump)` | 2002 | summary>添加导航链接。</summary> |
| `NavMeshModifier? AddModifier(Vector3 center, Vector3 halfSize, int areaId = -1, float cost = -1f)` | 2006 | summary>添加修改器。</summary> |
| `CrowdAgent? RegisterAgent(int entityId, float radius = 0.5f, float maxSpeed = 3.5f)` | 2010 | summary>注册 ECS 实体为高级导航代理。</summary> |
| `void SetAgentTarget(int entityId, Vector3 target)` | 2027 | summary>设置代理目标。</summary> |
| `void UpdateStreaming(Vector3 viewerPos)` | 2039 | summary>更新瓦片流式加载（以玩家位置为中心）。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 2046 | summary>ECS 系统更新接口。</summary> |
| `void Update(float dt)` | 2052 | summary>主更新：动态网格重建 + 人群更新。</summary> |
| `string GetStatsString()` | 2059 | summary>获取统计信息。</summary> |

### 源文件 `YamaEngine/AI/BehaviorTreeBuilder.cs`

该文件 174 行；下列 10 个类型声明。

#### `YamaEngine.AI.BehaviorTreeBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeBuilder.cs:3`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BehaviorTreeBuilder Selector(string name = "Selector")` | 7 |  |
| `BehaviorTreeBuilder Sequence(string name = "Sequence")` | 8 |  |
| `BehaviorTreeBuilder Parallel(string name = "Parallel", int requiredToSucceed = -1)` | 9 |  |
| `BehaviorTreeBuilder Condition(string name, Func<bool> condition)` | 11 |  |
| `BehaviorTreeBuilder Action(string name, Func<BehaviorStatus> action)` | 16 |  |
| `BehaviorTreeBuilder Wait(float seconds)` | 21 |  |
| `BehaviorTreeBuilder Log(string msg)` | 24 |  |
| `BehaviorTreeBuilder Invert(string name = "Invert")` | 26 |  |
| `BehaviorTreeBuilder Repeat(string name = "Repeat", int times = -1)` | 38 |  |
| `BehaviorTreeBuilder Cooldown(string name, float cooldown)` | 50 |  |
| `BehaviorTreeBuilder AlwaysSucceed(string name = "AlwaysSucceed")` | 62 |  |
| `void End()` | 75 |  |
| `BehaviorTree Build()` | 76 |  |

#### `YamaEngine.AI.BehaviorStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/BehaviorTreeBuilder.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`

#### `YamaEngine.AI.BehaviorNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/BehaviorTreeBuilder.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name; public BehaviorNode? Parent` | 85 |  |
| `abstract BehaviorStatus Evaluate()` | 86 |  |
| `virtual void Reset()` | 87 |  |

#### `YamaEngine.AI.ActionNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeBuilder.cs:90`
- 继承/泛型尾缀：`: BehaviorNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ActionNode(string n, Func<BehaviorStatus> a)` | 93 |  |
| `override BehaviorStatus Evaluate()` | 94 |  |

#### `YamaEngine.AI.ConditionNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeBuilder.cs:97`
- 继承/泛型尾缀：`: BehaviorNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ConditionNode(string n, Func<bool> c)` | 100 |  |
| `override BehaviorStatus Evaluate()` | 101 |  |

#### `YamaEngine.AI.CompositeNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/BehaviorTreeBuilder.cs:104`
- 继承/泛型尾缀：`: BehaviorNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<BehaviorNode> Children = new()` | 106 |  |
| `override void Reset()` | 107 |  |

#### `YamaEngine.AI.SelectorNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeBuilder.cs:110`
- 继承/泛型尾缀：`: CompositeNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SelectorNode(string n)` | 113 |  |
| `override BehaviorStatus Evaluate()` | 114 |  |
| `override void Reset()` | 125 |  |

#### `YamaEngine.AI.SequenceNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeBuilder.cs:128`
- 继承/泛型尾缀：`: CompositeNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SequenceNode(string n)` | 131 |  |
| `override BehaviorStatus Evaluate()` | 132 |  |
| `override void Reset()` | 143 |  |

#### `YamaEngine.AI.ParallelNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeBuilder.cs:146`
- 继承/泛型尾缀：`: CompositeNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ParallelNode(string n, int required = -1)` | 149 |  |
| `override BehaviorStatus Evaluate()` | 150 |  |

#### `YamaEngine.AI.DecoratorNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeBuilder.cs:166`
- 继承/泛型尾缀：`: BehaviorNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BehaviorNode? Child` | 169 |  |
| `DecoratorNode(string n, Func<BehaviorNode, BehaviorStatus> d)` | 170 |  |
| `override BehaviorStatus Evaluate()` | 171 |  |

### 源文件 `YamaEngine/AI/BehaviorTreeSystem.cs`

该文件 2038 行；下列 60 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.AI.BTNodeState`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:44`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 行为树节点执行状态。 / /summary>

#### `YamaEngine.AI.BTAbortCondition`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:61`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 中断条件。描述当条件变化时，正在运行的子树如何被中断。 / /summary>

#### `YamaEngine.AI.BTParallelMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 并行节点的完成策略。 / /summary>

#### `YamaEngine.AI.BlackboardKeyType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 黑板键值类型。 / /summary>

#### `YamaEngine.AI.BTBlackboardKeyDef`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 黑板键定义。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 105 |  |
| `BlackboardKeyType KeyType` | 106 |  |
| `object? DefaultValue` | 107 |  |
| `int Index` | 108 |  |
| `List<Action<object?, object?>> Observers` | 109 |  |
| `BTBlackboardKeyDef()` | 111 |  |
| `BTBlackboardKeyDef(string name, BlackboardKeyType type, object? defaultValue = null)` | 112 |  |

#### `YamaEngine.AI.BlackboardKeySelector`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:123`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 类型安全的黑板键选择器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SelectedKeyName` | 125 |  |
| `int CachedIndex` | 126 |  |
| `bool IsResolved` | 127 |  |
| `T? GetValue(Blackboard bb)` | 129 |  |
| `void SetValue(Blackboard bb, T value)` | 135 |  |
| `bool ResolveKey(BTBlackboardDefinition def)` | 141 |  |

#### `YamaEngine.AI.BTBlackboardDefinition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:152`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 黑板键定义集合。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<BTBlackboardKeyDef> Keys` | 157 |  |
| `void AddKey(BTBlackboardKeyDef key)` | 159 |  |
| `BTBlackboardKeyDef? AddKey(string name, BlackboardKeyType type, object? defaultValue = null)` | 168 |  |
| `int GetKeyIndex(string name)` | 175 |  |
| `BTBlackboardKeyDef? GetKey(string name)` | 181 |  |
| `Blackboard CreateBlackboard()` | 187 |  |
| `List<Dictionary<string, object?>> SerializeKeys()` | 192 |  |

#### `YamaEngine.AI.Blackboard`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:206`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 黑板运行时实例。Key-Value 存储，支持对象引用/向量/布尔/字符串/枚举/类/结构体。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTBlackboardDefinition? Definition` | 213 |  |
| `T? GetValue<T>(int index)` | 223 |  |
| `void SetValue(int index, object? value)` | 230 |  |
| `T? GetValue<T>(string name)` | 238 |  |
| `void SetValue(string name, object? value)` | 245 |  |
| `void SetDynamicValue(string name, object? value)` | 251 |  |
| `T? GetDynamicValue<T>(string name)` | 262 |  |
| `void AddObserver(string keyName, Action<object?, object?> observer)` | 271 |  |
| `void RemoveObserver(string keyName, Action<object?, object?> observer)` | 277 |  |
| `void ClearDynamicValues()` | 296 |  |
| `void ClearValue(string name)` | 302 |  |
| `bool HasKey(string name)` | 317 |  |
| `Dictionary<string, object> Serialize()` | 322 |  |
| `void Deserialize(Dictionary<string, object> dict)` | 338 |  |
| `Blackboard()` | 359 | summary>无参构造（兼容旧调用：黑板为空定义）。</summary> |
| `bool GetBool(string key)` | 365 |  |
| `void SetBool(string key, bool value)` | 372 |  |
| `int GetInt(string key)` | 379 |  |
| `void SetInt(string key, int value)` | 386 |  |
| `float GetFloat(string key)` | 393 |  |
| `void SetFloat(string key, float value)` | 400 |  |
| `Vector3 GetVector3(string key)` | 407 |  |
| `void SetVector3(string key, Vector3 value)` | 414 |  |
| `int GetEntityId(string key)` | 421 |  |
| `void SetEntityId(string key, int value)` | 428 |  |
| `void SetString(string key, string value)` | 435 |  |
| `void Clear()` | 443 | summary>清空黑板所有静态值与动态值。</summary> |

#### `YamaEngine.AI.BTBlackboard`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:454`
- 继承/泛型尾缀：`: Blackboard`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 兼容别名，保持与旧代码的兼容。 / /summary>

#### `YamaEngine.AI.BlackboardComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:466`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 黑板组件。附着到 Pawn 上，提供黑板实例管理。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Blackboard? Blackboard` | 469 | summary>黑板实例。</summary> |
| `YamaEngine.GameFramework.Pawn? OwnerPawn` | 472 | summary>所属 Pawn 的引用。</summary> |
| `BTBlackboardDefinition? Definition` | 475 | summary>黑板定义。</summary> |
| `BlackboardComponent()` | 477 |  |
| `BlackboardComponent(BTBlackboardDefinition definition)` | 479 |  |
| `void Initialize(YamaEngine.GameFramework.Pawn owner, BTBlackboardDefinition definition)` | 486 | summary>初始化黑板组件。</summary> |
| `void Initialize(YamaEngine.GameFramework.Pawn owner, Blackboard sharedBlackboard)` | 494 | summary>使用预创建的黑板初始化。</summary> |
| `T? GetValue<T>(string keyName)` | 501 | summary>获取黑板值。</summary> |
| `void SetValue(string keyName, object value)` | 507 | summary>设置黑板值。</summary> |
| `void ClearValue(string keyName)` | 513 | summary>清除黑板值。</summary> |
| `void ResetBlackboard()` | 519 | summary>重置黑板到默认值。</summary> |

#### `YamaEngine.AI.BTNodeContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:533`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 行为树节点上下文。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BehaviorTreeInstance? TreeInstance` | 535 |  |
| `Blackboard? Blackboard` | 536 |  |
| `float DeltaTime` | 537 |  |
| `BTNode? ActiveNode` | 538 |  |
| `object? UserData` | 539 |  |
| `bool IsDebugMode` | 540 |  |
| `BTNodeContext(BehaviorTreeInstance inst)` | 542 |  |

#### `YamaEngine.AI.BTNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:551`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 行为树节点基类。包含装饰器列表和服务列表。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string NodeName` | 553 |  |
| `string Description` | 554 |  |
| `int NodeId` | 555 |  |
| `List<BTNode> Children` | 556 |  |
| `BTNode? Parent` | 557 |  |
| `List<BTDecorator> Decorators` | 558 |  |
| `List<BTService> Services` | 559 |  |
| `BTNodeState LastState` | 560 |  |
| `bool _initialized` | 561 |  |
| `bool HasBreakpoint` | 562 |  |
| `int ExecutionCount` | 563 |  |
| `virtual void InitNode(BTNodeContext ctx)` | 565 |  |
| `abstract BTNodeState Execute(BTNodeContext ctx)` | 572 |  |
| `virtual void Abort(BTNodeContext ctx)` | 574 |  |
| `virtual void Cleanup(BTNodeContext ctx)` | 582 |  |
| `T AddChild<T>(T child) where T : BTNode` | 589 |  |
| `T AddDecorator<T>(T decorator) where T : BTDecorator` | 596 |  |
| `T AddService<T>(T service) where T : BTService` | 603 |  |
| `virtual BTNode Clone()` | 637 |  |

#### `YamaEngine.AI.BTComposite`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:660`
- 继承/泛型尾缀：`: BTNode`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 复合节点基类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int _currentChildIndex = 0` | 662 |  |
| `BTAbortCondition AbortCondition` | 663 |  |
| `override void Abort(BTNodeContext ctx)` | 665 |  |
| `override void Cleanup(BTNodeContext ctx)` | 673 |  |
| `void ResetChildren()` | 680 |  |

#### `YamaEngine.AI.BTSimpleParallel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:694`
- 继承/泛型尾缀：`: BTComposite`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 简单并行节点：主任务 + 辅助任务。主任务完成时整体完成，辅助任务被中止。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTSimpleParallel()` | 696 |  |
| `override BTNodeState Execute(BTNodeContext ctx)` | 698 |  |

#### `YamaEngine.AI.BTConditionalBranch`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:728`
- 继承/泛型尾缀：`: BTComposite`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 条件分支节点：根据条件选择执行分支。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTConditionalBranch()` | 730 |  |
| `Func<BTNodeContext, bool>? Condition` | 733 | summary>条件评估委托。</summary> |
| `override BTNodeState Execute(BTNodeContext ctx)` | 735 |  |

#### `YamaEngine.AI.BTForLoop`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:758`
- 继承/泛型尾缀：`: BTComposite`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / For循环节点：执行子节点指定次数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTForLoop()` | 760 |  |
| `string LoopCountKey` | 763 | summary>循环次数黑板键名。</summary> |
| `int DefaultLoopCount` | 765 | summary>默认循环次数。</summary> |
| `override void InitNode(BTNodeContext ctx)` | 769 |  |
| `override BTNodeState Execute(BTNodeContext ctx)` | 779 |  |
| `override void Abort(BTNodeContext ctx)` | 806 |  |

#### `YamaEngine.AI.BTWhileLoop`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:816`
- 继承/泛型尾缀：`: BTComposite`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / While循环节点：条件满足时持续执行子节点。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTWhileLoop()` | 818 |  |
| `Func<BTNodeContext, bool>? LoopCondition` | 821 | summary>循环条件委托。</summary> |
| `string ConditionKey` | 823 | summary>黑板键名作为条件（读取bool）。</summary> |
| `override BTNodeState Execute(BTNodeContext ctx)` | 825 |  |

#### `YamaEngine.AI.BTSwitch`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:861`
- 继承/泛型尾缀：`: BTComposite`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / Switch节点：根据黑板整数值选择执行哪个子节点。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SwitchKey` | 863 |  |
| `int DefaultIndex` | 864 |  |
| `BTSwitch()` | 866 |  |
| `override BTNodeState Execute(BTNodeContext ctx)` | 868 |  |

#### `YamaEngine.AI.BTWeightedSelector`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:895`
- 继承/泛型尾缀：`: BTComposite`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 加权选择节点。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<float> Weights` | 897 |  |
| `BTWeightedSelector()` | 900 |  |
| `override BTNodeState Execute(BTNodeContext ctx)` | 902 |  |
| `override BTNode Clone()` | 936 |  |

#### `YamaEngine.AI.BTDecorator`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:952`
- 继承/泛型尾缀：`: BTNode`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 装饰器节点基类。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTNodeState AbortResult` | 955 |  |
| `BTAbortCondition AbortCondition` | 956 |  |
| `virtual bool ConditionCheck(BTNodeContext ctx)` | 958 |  |
| `virtual BTNodeState ApplyResult(BTNodeState childResult)` | 959 |  |
| `override BTNodeState Execute(BTNodeContext ctx)` | 963 |  |
| `override void Abort(BTNodeContext ctx)` | 965 |  |
| `override void Cleanup(BTNodeContext ctx)` | 971 |  |
| `override BTNode Clone()` | 977 |  |

#### `YamaEngine.AI.LoopDecorator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:991`
- 继承/泛型尾缀：`: BTDecorator`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>循环装饰器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LoopCount` | 993 |  |
| `bool InfiniteLoop` | 994 |  |
| `LoopDecorator()` | 997 |  |
| `override BTNodeState ApplyResult(BTNodeState childResult)` | 999 |  |
| `override void Abort(BTNodeContext ctx)` | 1011 |  |

#### `YamaEngine.AI.TimeLimit`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1015`
- 继承/泛型尾缀：`: BTDecorator`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>时间限制装饰器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxTime` | 1017 |  |
| `BTNodeState TimeoutResult` | 1018 |  |
| `TimeLimit()` | 1021 |  |
| `override bool ConditionCheck(BTNodeContext ctx)` | 1023 |  |
| `override BTNodeState ApplyResult(BTNodeState childResult)` | 1029 |  |
| `override void Abort(BTNodeContext ctx)` | 1035 |  |

#### `YamaEngine.AI.Cooldown`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1039`
- 继承/泛型尾缀：`: BTDecorator`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>冷却装饰器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CooldownTime` | 1041 |  |
| `Cooldown()` | 1044 |  |
| `override bool ConditionCheck(BTNodeContext ctx)` | 1046 |  |
| `override BTNodeState ApplyResult(BTNodeState childResult)` | 1056 |  |
| `override void Abort(BTNodeContext ctx)` | 1063 |  |

#### `YamaEngine.AI.ForceSuccess`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1067`
- 继承/泛型尾缀：`: BTDecorator`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>强制成功装饰器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ForceSuccess()` | 1069 |  |
| `override BTNodeState ApplyResult(BTNodeState childResult)` | 1070 |  |

#### `YamaEngine.AI.ForceFailure`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1074`
- 继承/泛型尾缀：`: BTDecorator`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>强制失败装饰器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ForceFailure()` | 1076 |  |
| `override BTNodeState ApplyResult(BTNodeState childResult)` | 1077 |  |

#### `YamaEngine.AI.KeepRunning`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1081`
- 继承/泛型尾缀：`: BTDecorator`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>保持运行装饰器：子节点结果非Running时保持Running直到条件不满足。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Func<BTNodeContext, bool>? KeepCondition` | 1084 | summary>保持运行的条件。</summary> |
| `KeepRunning()` | 1086 |  |
| `override BTNodeState ApplyResult(BTNodeState childResult)` | 1088 |  |

#### `YamaEngine.AI.UntilFail`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1097`
- 继承/泛型尾缀：`: BTDecorator`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>直到失败装饰器：子节点成功时返回Running，失败时返回成功。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UntilFail()` | 1099 |  |
| `override BTNodeState ApplyResult(BTNodeState childResult)` | 1101 |  |

#### `YamaEngine.AI.Repeat`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1110`
- 继承/泛型尾缀：`: BTDecorator`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>重复装饰器：子节点完成后重新执行。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Times` | 1112 |  |
| `Repeat()` | 1115 |  |
| `override BTNodeState ApplyResult(BTNodeState childResult)` | 1117 |  |
| `override void Abort(BTNodeContext ctx)` | 1129 |  |

#### `YamaEngine.AI.BTDecoratorInverter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1133`
- 继承/泛型尾缀：`: BTDecorator`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>反转子节点结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTDecoratorInverter()` | 1135 |  |
| `override BTNodeState ApplyResult(BTNodeState childResult)` | 1137 |  |

#### `YamaEngine.AI.BTService`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1152`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 服务节点基类。定期在节点执行期间 Tick，提供持续更新能力。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ServiceName` | 1154 |  |
| `float TickInterval` | 1155 |  |
| `virtual void StartService(BTNodeContext ctx)` | 1159 | summary>服务启动时调用。</summary> |
| `virtual void StopService(BTNodeContext ctx)` | 1162 | summary>服务停止时调用。</summary> |
| `virtual void TickService(BTNodeContext ctx)` | 1165 | summary>服务 Tick。</summary> |
| `virtual void PerformService(BTNodeContext ctx)` | 1176 | summary>实际服务逻辑（由子类实现）。</summary> |
| `virtual BTService Clone()` | 1179 | summary>克隆服务。</summary> |

#### `YamaEngine.AI.BTService_UpdateBlackboard`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1189`
- 继承/泛型尾缀：`: BTService`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>更新黑板服务：定期更新黑板值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TargetKey` | 1191 |  |
| `Func<BTNodeContext, object?>? UpdateFunc` | 1192 |  |
| `BTService_UpdateBlackboard()` | 1194 |  |
| `override void PerformService(BTNodeContext ctx)` | 1196 |  |

#### `YamaEngine.AI.BTService_Default`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1205`
- 继承/泛型尾缀：`: BTService`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>默认服务：提供基础 Tick。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTService_Default()` | 1207 |  |
| `Action<BTNodeContext>? OnTick` | 1209 |  |
| `override void PerformService(BTNodeContext ctx)` | 1211 |  |

#### `YamaEngine.AI.BTService_Custom`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1218`
- 继承/泛型尾缀：`: BTService`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>自定义服务：通过委托自定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Action<BTNodeContext>? OnStart` | 1220 |  |
| `Action<BTNodeContext>? OnTick` | 1221 |  |
| `Action<BTNodeContext>? OnStop` | 1222 |  |
| `BTService_Custom()` | 1224 |  |
| `override void StartService(BTNodeContext ctx)` | 1226 |  |
| `override void StopService(BTNodeContext ctx)` | 1227 |  |
| `override void PerformService(BTNodeContext ctx)` | 1229 |  |

#### `YamaEngine.AI.BTTaskV1`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1249`
- 继承/泛型尾缀：`: BTNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / V1 任务节点基类（去重修复时恢复：与 V2 的 BTTask 隔离）。 / 密封 Execute，将执行委托给受保护的 ExecuteTask。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `sealed override BTNodeState Execute(BTNodeContext ctx)` | 1251 |  |
| `abstract BTNodeState ExecuteTask(BTNodeContext ctx)` | 1258 | summary>任务具体逻辑。</summary> |

#### `YamaEngine.AI.BTTask_MoveTo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1261`
- 继承/泛型尾缀：`: BTTaskV1`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TargetKey` | 1263 |  |
| `float AcceptanceRadius` | 1264 |  |
| `float Speed` | 1265 |  |
| `BTTask_MoveTo()` | 1267 |  |
| `override BTNodeState ExecuteTask(BTNodeContext ctx)` | 1269 |  |

#### `YamaEngine.AI.BTTask_Wait`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1286`
- 继承/泛型尾缀：`: BTTaskV1`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>等待N秒。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float WaitTime` | 1288 |  |
| `float RandomDeviation` | 1289 |  |
| `BTTask_Wait()` | 1293 |  |
| `override void InitNode(BTNodeContext ctx)` | 1295 |  |
| `override BTNodeState ExecuteTask(BTNodeContext ctx)` | 1307 |  |
| `override void Abort(BTNodeContext ctx)` | 1318 |  |

#### `YamaEngine.AI.BTTask_PlayAnim`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1322`
- 继承/泛型尾缀：`: BTTaskV1`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>播放动画。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AnimationName` | 1324 |  |
| `bool WaitUntilComplete` | 1325 |  |
| `float PlayRate` | 1326 |  |
| `BTTask_PlayAnim()` | 1329 |  |
| `override BTNodeState ExecuteTask(BTNodeContext ctx)` | 1331 |  |
| `override void Abort(BTNodeContext ctx)` | 1352 |  |

#### `YamaEngine.AI.BTTask_WaitBlackboardTime`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1356`
- 继承/泛型尾缀：`: BTTaskV1`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>等待黑板变量时间。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TimeKey` | 1358 |  |
| `BTTask_WaitBlackboardTime()` | 1362 |  |
| `override void InitNode(BTNodeContext ctx)` | 1364 |  |
| `override BTNodeState ExecuteTask(BTNodeContext ctx)` | 1371 |  |
| `override void Abort(BTNodeContext ctx)` | 1382 |  |

#### `YamaEngine.AI.BTTask_SetBlackboardValue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1386`
- 继承/泛型尾缀：`: BTTaskV1`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>设置黑板值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string KeyName` | 1388 |  |
| `object? Value` | 1389 |  |
| `string ValueKey` | 1390 |  |
| `BTTask_SetBlackboardValue()` | 1392 |  |
| `override BTNodeState ExecuteTask(BTNodeContext ctx)` | 1394 |  |

#### `YamaEngine.AI.BTTask_ClearBlackboardValue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1409`
- 继承/泛型尾缀：`: BTTaskV1`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>清除黑板值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string KeyName` | 1411 |  |
| `BTTask_ClearBlackboardValue()` | 1413 |  |
| `override BTNodeState ExecuteTask(BTNodeContext ctx)` | 1415 |  |

#### `YamaEngine.AI.BTTask_TurnTo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1427`
- 继承/泛型尾缀：`: BTTaskV1`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>转向目标。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TargetKey` | 1429 |  |
| `float ToleranceAngle` | 1430 |  |
| `float TurnSpeed` | 1431 |  |
| `BTTask_TurnTo()` | 1433 |  |
| `override BTNodeState ExecuteTask(BTNodeContext ctx)` | 1435 |  |

#### `YamaEngine.AI.BTTask_RunBehaviorTree`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1448`
- 继承/泛型尾缀：`: BTTaskV1`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>运行子行为树。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BehaviorTree? SubTreeAsset` | 1450 |  |
| `BTTask_RunBehaviorTree()` | 1453 |  |
| `override void InitNode(BTNodeContext ctx)` | 1455 |  |
| `override BTNodeState ExecuteTask(BTNodeContext ctx)` | 1462 |  |
| `override void Abort(BTNodeContext ctx)` | 1472 |  |

#### `YamaEngine.AI.BTTask_ActorAction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1481`
- 继承/泛型尾缀：`: BTTaskV1`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>Actor通用动作回调。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ActionName` | 1483 |  |
| `Action<BTNodeContext>? OnExecute` | 1484 |  |
| `Func<BTNodeContext, BTNodeState>? ActionFunc` | 1485 |  |
| `BTTask_ActorAction()` | 1487 |  |
| `override BTNodeState ExecuteTask(BTNodeContext ctx)` | 1489 |  |

#### `YamaEngine.AI.BTTask_SpawnActor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1499`
- 继承/泛型尾缀：`: BTTaskV1`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>生成Actor。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SpawnLocationKey` | 1501 |  |
| `Func<BTNodeContext, YamaEngine.GameFramework.Actor?>? SpawnFunc` | 1502 |  |
| `BTTask_SpawnActor()` | 1504 |  |
| `override BTNodeState ExecuteTask(BTNodeContext ctx)` | 1506 |  |

#### `YamaEngine.AI.BTTask_RandomSelector`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1519`
- 继承/泛型尾缀：`: BTTaskV1`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>随机选择。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTTask_RandomSelector()` | 1523 |  |
| `List<Func<BTNodeContext, BTNodeState>> Options` | 1526 | summary>候选列表。</summary> |
| `override BTNodeState ExecuteTask(BTNodeContext ctx)` | 1528 |  |

#### `YamaEngine.AI.BTTask_Log`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1537`
- 继承/泛型尾缀：`: BTTaskV1`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>调试日志。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string LogMessage` | 1539 |  |
| `string LogKey` | 1540 |  |
| `BTTask_Log()` | 1542 |  |
| `override BTNodeState ExecuteTask(BTNodeContext ctx)` | 1544 |  |

#### `YamaEngine.AI.IAIMovable`

- 类别：`public interface`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1558`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`

#### `YamaEngine.AI.IAIAnimated`

- 类别：`public interface`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1564`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`

#### `YamaEngine.AI.IAIAttackable`

- 类别：`public interface`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1570`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`

#### `YamaEngine.AI.IAITurnable`

- 类别：`public interface`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1575`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`

#### `YamaEngine.AI.BehaviorTree`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1587`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 行为树资产。定义行为树的结构（Root 节点 + Blackboard 定义）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid AssetId` | 1589 |  |
| `string AssetName` | 1590 |  |
| `BTNode? RootNode` | 1591 |  |
| `BehaviorNode? Root` | 1593 | summary>构建器设置的行为树根节点（<see cref="BehaviorNode"/> 层级）。</summary> |
| `BTBlackboardDefinition BlackboardDefinition` | 1594 |  |
| `string Description` | 1595 |  |
| `float UpdateInterval` | 1598 | summary>Update频率（秒），0表示每帧更新。</summary> |
| `BehaviorTreeInstance CreateInstance()` | 1600 |  |
| `BehaviorTreeInstance CreateInstance(Blackboard sharedBlackboard)` | 1607 |  |
| `Dictionary<string, object> Save()` | 1613 |  |
| `void Load(Dictionary<string, object> data)` | 1625 |  |

#### `YamaEngine.AI.BTTree`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1639`
- 继承/泛型尾缀：`: BehaviorTree`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>兼容别名。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTTree() : base()` | 1641 |  |

#### `YamaEngine.AI.BehaviorTreeInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1651`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 行为树运行时实例。每个 AI 实体拥有一个实例。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BehaviorTree Tree` | 1653 |  |
| `Blackboard Blackboard` | 1654 |  |
| `BTNode? RootNode` | 1655 |  |
| `BTNodeContext Context` | 1656 |  |
| `BTNodeState CurrentState` | 1657 |  |
| `bool IsRunning` | 1658 |  |
| `bool IsSuspended` | 1659 |  |
| `Action<BTNode, BTNodeContext>? OnBreakpointHit` | 1661 |  |
| `Stack<BTNode> ExecutionStack` | 1662 |  |
| `float LastUpdateTime` | 1665 | summary>上次 Update 的时间。</summary> |
| `BTNodeState Update(float deltaTime)` | 1675 |  |
| `void Abort()` | 1700 |  |
| `void Suspend()` | 1707 |  |
| `void Resume()` | 1708 |  |
| `void Cleanup()` | 1710 |  |
| `void Restart()` | 1719 |  |

#### `YamaEngine.AI.BTInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1728`
- 继承/泛型尾缀：`: BehaviorTreeInstance`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>兼容别名。</summary>

#### `YamaEngine.AI.BehaviorTreeManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1741`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 行为树全局管理器。管理树资产注册、实例池、全局Tick。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static BehaviorTreeManager Instance` | 1745 |  |
| `int MaxPoolSize` | 1753 |  |
| `int ActiveInstanceCount` | 1759 |  |
| `void RegisterTree(BehaviorTree tree)` | 1762 | summary>注册行为树资产。</summary> |
| `void UnregisterTree(Guid assetId)` | 1771 | summary>注销行为树资产。</summary> |
| `BehaviorTree? GetTree(Guid assetId)` | 1783 | summary>获取已注册的行为树。</summary> |
| `BehaviorTreeInstance? CreateInstance(Guid treeAssetId)` | 1790 | summary>创建实例。</summary> |
| `BehaviorTreeInstance? AcquireInstance(Guid treeAssetId)` | 1797 | summary>从池中获取实例。</summary> |
| `void ReleaseInstance(BehaviorTreeInstance? instance)` | 1805 | summary>归还实例到池中。</summary> |
| `void ActivateInstance(BehaviorTreeInstance instance)` | 1821 | summary>激活实例（加入全局Tick列表）。</summary> |
| `void DeactivateInstance(BehaviorTreeInstance instance)` | 1829 | summary>停用实例（从全局Tick列表移除）。</summary> |
| `void TickAll(float deltaTime)` | 1835 | summary>全局 Tick：更新所有活跃实例。</summary> |
| `void SuspendAll()` | 1845 | summary>暂停所有实例。</summary> |
| `void ResumeAll()` | 1852 | summary>恢复所有实例。</summary> |
| `void AbortAll()` | 1859 | summary>中止所有实例。</summary> |
| `void ClearPool()` | 1866 | summary>清空实例池。</summary> |
| `List<string> GetRegisteredTreeNames()` | 1872 | summary>获取所有已注册树的名称。</summary> |

#### `YamaEngine.AI.BTInstancePool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1885`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 行为树实例池（兼容旧名称）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxPoolSize` | 1893 |  |
| `void RegisterAsset(BehaviorTree asset)` | 1895 |  |
| `BehaviorTreeInstance? Acquire(Guid assetId)` | 1903 |  |
| `void Release(BehaviorTreeInstance? instance)` | 1912 |  |
| `void Clear()` | 1928 |  |
| `int TotalPooled` | 1933 |  |

#### `YamaEngine.AI.BTVisualNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1940`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTNode? Node` | 1942 |  |
| `Vector2 Position` | 1943 |  |
| `Vector2 Size` | 1944 |  |
| `Vector3 NodeColor` | 1945 |  |

#### `YamaEngine.AI.BTVisualConnection`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1948`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTVisualNode? From` | 1950 |  |
| `BTVisualNode? To` | 1951 |  |

#### `YamaEngine.AI.BTVisualGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1954`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<BTVisualNode> Nodes` | 1956 |  |
| `List<BTVisualConnection> Connections` | 1957 |  |
| `void BuildFromTree(BehaviorTree tree)` | 1959 |  |

#### `YamaEngine.AI.BTDebugger`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeSystem.cs:1993`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BehaviorTreeInstance? ActiveInstance` | 1995 |  |
| `bool IsEnabled` | 1996 |  |
| `BTNode? GetCurrentNode()` | 1998 |  |
| `string GetStateDescription()` | 2000 |  |
| `List<BTNode> GetExecutionPath()` | 2006 |  |
| `void SetBreakpoint(BTNode node, bool enable)` | 2020 |  |
| `void ClearAllBreakpoints()` | 2025 |  |

### 源文件 `YamaEngine/AI/BehaviorTreeV2.cs`

该文件 1197 行；下列 27 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`

#### `YamaEngine.AI.BTNodeStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>节点执行结果。</summary>

#### `YamaEngine.AI.BlackboardEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>黑板条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Key` | 58 |  |
| `BlackboardKeyType Type` | 59 |  |
| `object? Value` | 60 |  |
| `bool IsSynced; // 是否需要同步到其他 agent` | 61 |  |
| `event Action? OnChanged` | 62 |  |
| `BlackboardEntry(string key, BlackboardKeyType type)` | 64 |  |
| `void NotifyChanged()` | 69 |  |
| `T? GetValue<T>()` | 71 |  |
| `void SetValue(object? v)` | 77 |  |

#### `YamaEngine.AI.BTNodeV2`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:111`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>V2 行为树节点基类。与 V1 的 BTNodeV2 隔离，使用 BTContext/BTNodeStatus。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Node"` | 114 | summary>节点显示名。</summary> |
| `BTNodeV2? Parent` | 116 | summary>父节点（根节点为 null）。</summary> |
| `readonly List<BTNodeV2> Children = new()` | 118 | summary>子节点列表（复合节点使用）。</summary> |
| `BTNodeStatus Status` | 120 | summary>最近一次执行状态。</summary> |
| `bool IsRunning` | 122 | summary>是否正在运行。</summary> |
| `abstract BTNodeStatus Execute(BTContext context)` | 125 | summary>执行节点逻辑。</summary> |
| `virtual void Reset()` | 128 | summary>重置本节点及所有子节点状态。</summary> |
| `virtual void OnAbort(BTContext context)` | 135 | summary>被中止时的回调。</summary> |
| `virtual void Abort(BTContext context)` | 138 | summary>中止节点。</summary> |
| `void StartRunning(BTContext context)` | 145 | summary>标记为运行中。</summary> |
| `void StopRunning(BTContext context)` | 148 | summary>停止运行（供子类在结束/失败时调用）。</summary> |
| `T AddChild<T>(T child) where T : BTNodeV2` | 151 | summary>添加子节点并设置其父引用。</summary> |

#### `YamaEngine.AI.BTDecoratorV2`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:160`
- 继承/泛型尾缀：`: BTNodeV2`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>V2 装饰器基类：持有一个子节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTNodeV2? Child` | 163 | summary>被装饰的子节点。</summary> |
| `BTDecoratorV2(BTNodeV2 child)` | 165 |  |
| `override void Reset()` | 171 |  |
| `void SetChild(BTNodeV2 child)` | 178 | summary>设置被装饰的子节点（替换默认的 NoOp）。</summary> |

#### `YamaEngine.AI.BTSequence`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:185`
- 继承/泛型尾缀：`: BTNodeV2`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTSequence()` | 189 |  |
| `BTSequence(params BTNodeV2[] children)` | 190 |  |
| `override BTNodeStatus Execute(BTContext context)` | 192 |  |
| `override void Reset()` | 228 |  |

#### `YamaEngine.AI.BTSelector`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:239`
- 继承/泛型尾缀：`: BTNodeV2`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / Selector: 按顺序尝试子节点，任一成功就成功，全部失败才失败。 / 类似 OR。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTSelector()` | 243 |  |
| `BTSelector(params BTNodeV2[] children)` | 244 |  |
| `override BTNodeStatus Execute(BTContext context)` | 246 |  |
| `override void Reset()` | 282 |  |

#### `YamaEngine.AI.BTParallelPolicy`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:295`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / Parallel: 同时执行所有子节点。 / - SuccessPolicy.All: 全部成功才成功

#### `YamaEngine.AI.BTParallel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:304`
- 继承/泛型尾缀：`: BTNodeV2`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / Parallel: 同时执行所有子节点。按 SuccessPolicy / FailurePolicy 判定整体结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTParallelPolicy SuccessPolicy = BTParallelPolicy.All` | 306 |  |
| `BTParallelPolicy FailurePolicy = BTParallelPolicy.Any` | 307 |  |
| `BTParallel()` | 309 |  |
| `BTParallel(params BTNodeV2[] children)` | 310 |  |
| `override BTNodeStatus Execute(BTContext context)` | 312 |  |

#### `YamaEngine.AI.BTRandomSelector`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:337`
- 继承/泛型尾缀：`: BTNodeV2`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / RandomSelector: 随机顺序执行子节点(打乱后当 Selector)。 / 给 AI 加随机性用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTRandomSelector()` | 343 |  |
| `BTRandomSelector(params BTNodeV2[] children)` | 344 |  |
| `override BTNodeStatus Execute(BTContext context)` | 346 |  |
| `override void Reset()` | 387 |  |

#### `YamaEngine.AI.BTWeightedRandomSelector`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:393`
- 继承/泛型尾缀：`: BTNodeV2`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / WeightedRandomSelector: 按权重随机选子节点执行。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<float> Weights = new()` | 395 |  |
| `BTWeightedRandomSelector()` | 399 |  |
| `override BTNodeStatus Execute(BTContext context)` | 401 |  |
| `override void Reset()` | 435 |  |

#### `YamaEngine.AI.BTCondition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:445`
- 继承/泛型尾缀：`: BTDecoratorV2`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>条件装饰器：条件满足才执行子节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Func<BTContext, bool> Condition` | 447 |  |
| `bool AbortOnFail = true; // 失败时是否中止子节点` | 448 |  |
| `BTCondition(Func<BTContext, bool> condition, BTNodeV2? child = null)` | 450 |  |
| `override BTNodeStatus Execute(BTContext context)` | 457 |  |

#### `YamaEngine.AI.BTInverter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:472`
- 继承/泛型尾缀：`: BTDecoratorV2`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>反转装饰器：把子节点结果 Success/Failure 互换。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTInverter(BTNodeV2? child = null) : base(child ?? new BTNoOp())` | 474 |  |
| `override BTNodeStatus Execute(BTContext context)` | 476 |  |

#### `YamaEngine.AI.BTRepeater`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:490`
- 继承/泛型尾缀：`: BTDecoratorV2`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>重复装饰器：子节点成功后重复执行 N 次。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count = -1; // -1=无限` | 492 |  |
| `bool RepeatOnFailure = false` | 493 |  |
| `BTRepeater(BTNodeV2? child = null, int count = -1) : base(child ?? new BTNoOp())` | 496 |  |
| `override BTNodeStatus Execute(BTContext context)` | 501 |  |
| `override void Reset()` | 529 |  |

#### `YamaEngine.AI.BTTimeout`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:533`
- 继承/泛型尾缀：`: BTDecoratorV2`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>超时装饰器：超时则中止子节点并失败。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TimeoutSeconds` | 535 |  |
| `BTTimeout(float seconds, BTNodeV2? child = null) : base(child ?? new BTNoOp())` | 538 |  |
| `override BTNodeStatus Execute(BTContext context)` | 543 |  |
| `override void Reset()` | 560 |  |

#### `YamaEngine.AI.BTCoolDown`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:564`
- 继承/泛型尾缀：`: BTDecoratorV2`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>冷却装饰器：子节点完成后强制等待一段时间才能再次执行。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CoolDownSeconds` | 566 |  |
| `BTCoolDown(float seconds, BTNodeV2? child = null) : base(child ?? new BTNoOp())` | 569 |  |
| `override BTNodeStatus Execute(BTContext context)` | 574 |  |
| `override void Reset()` | 589 |  |

#### `YamaEngine.AI.BTBlackboardCheck`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:593`
- 继承/泛型尾缀：`: BTDecoratorV2`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>黑板检查装饰器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Key` | 595 |  |
| `BlackboardKeyType KeyType` | 596 |  |
| `object ExpectedValue` | 597 |  |
| `ComparisonOp Op` | 598 |  |

#### `YamaEngine.AI.ComparisonOp`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:600`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTBlackboardCheck(string key, BlackboardKeyType type, ComparisonOp op, object? expected = null, BTNodeV2? child = null)` | 612 |  |
| `override BTNodeStatus Execute(BTContext context)` | 619 |  |

#### `YamaEngine.AI.BTUntilSuccess`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:651`
- 继承/泛型尾缀：`: BTDecoratorV2`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>循环直到成功(找路失败重试场景)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxAttempts = -1` | 653 |  |
| `BTUntilSuccess(BTNodeV2? child = null, int maxAttempts = -1) : base(child ?? new BTNoOp())` | 656 |  |
| `override BTNodeStatus Execute(BTContext context)` | 661 |  |
| `override void Reset()` | 687 |  |

#### `YamaEngine.AI.BTNoOp`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:695`
- 继承/泛型尾缀：`: BTNodeV2`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>空操作节点(占位用)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTNoOp()` | 697 |  |
| `override BTNodeStatus Execute(BTContext context)` | 698 |  |

#### `YamaEngine.AI.BTWait`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:706`
- 继承/泛型尾缀：`: BTNodeV2`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>等待指定时间。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float WaitTime` | 708 |  |
| `BTWait(float seconds)` | 711 |  |
| `override BTNodeStatus Execute(BTContext context)` | 713 |  |
| `override void Reset()` | 726 |  |

#### `YamaEngine.AI.BTWaitForCondition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:730`
- 继承/泛型尾缀：`: BTNodeV2`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>等待黑板上某条件成立。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Func<BTContext, bool> Condition` | 732 |  |
| `float Timeout = -1` | 733 |  |
| `BTWaitForCondition(Func<BTContext, bool> condition)` | 736 |  |
| `override BTNodeStatus Execute(BTContext context)` | 738 |  |
| `override void Reset()` | 760 |  |

#### `YamaEngine.AI.BTTask`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:766`
- 继承/泛型尾缀：`: BTNodeV2`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 通用 Lambda 任务节点。用闭包快速实现任务逻辑。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Func<BTContext, BTNodeStatus> Task` | 768 |  |
| `BTTask(string name, Func<BTContext, BTNodeStatus> task)` | 770 |  |
| `override BTNodeStatus Execute(BTContext context)` | 775 |  |

#### `YamaEngine.AI.BTMoveTo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:791`
- 继承/泛型尾缀：`: BTNodeV2`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>移动到目标位置(需要外部提供移动函数)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Func<BTContext, Vector3> GetTarget` | 793 |  |
| `float AcceptanceRadius = 0.5f` | 794 |  |
| `float UpdateInterval = 0.2f` | 795 |  |
| `BTMoveTo(Func<BTContext, Vector3> getTarget, float acceptance = 0.5f)` | 799 |  |
| `override BTNodeStatus Execute(BTContext context)` | 804 |  |
| `override void OnAbort(BTContext context)` | 827 |  |

#### `YamaEngine.AI.BTPlayAnimation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:834`
- 继承/泛型尾缀：`: BTNodeV2`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>播放动画任务。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AnimName` | 836 |  |
| `bool WaitComplete = true` | 837 |  |
| `BTPlayAnimation(string animName, bool waitComplete = true)` | 840 |  |
| `override BTNodeStatus Execute(BTContext context)` | 845 |  |
| `override void Reset()` | 868 |  |

#### `YamaEngine.AI.BTContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:879`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 行为树执行上下文。每次 tick 创建一个(或复用)。 / 包含黑板、agent 引用、delta time、各种回调。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Blackboard Blackboard` | 881 |  |
| `float DeltaTime` | 882 |  |
| `float ElapsedTime` | 883 |  |
| `int AgentId` | 884 |  |
| `object? AgentObject; // 任意用户数据` | 885 |  |
| `YamaEngine.ECS.EntityComponentSystem? ECS` | 888 |  |
| `int EntityId` | 889 |  |
| `NavigationSystem? Navigation` | 892 |  |
| `Func<Vector3>? GetAgentPositionFn` | 895 |  |
| `Action<Vector3>? OnMoveRequested` | 896 |  |
| `Action? OnMoveAborted` | 897 |  |
| `Action<string>? OnPlayAnimation` | 898 |  |
| `Func<string?, bool>? IsAnimationFinished` | 899 |  |
| `Action<string>? OnBlackboardChanged` | 900 |  |
| `Action<string>? LogWarning` | 901 |  |
| `Action<string>? LogError` | 902 |  |
| `Vector3 GetAgentPosition()` | 904 |  |
| `void Warn(string msg)` | 906 |  |
| `void Error(string msg)` | 907 |  |

#### `YamaEngine.AI.BehaviorTreeV2`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:917`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 行为树。一个 agent 一个实例，节点可以共享。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 919 |  |
| `BTNodeV2? Root` | 920 |  |
| `Blackboard Blackboard = new()` | 921 |  |
| `bool IsActive = true` | 922 |  |
| `float TickInterval = 0f; // 0=每帧 tick，>0=按间隔` | 923 |  |
| `BehaviorTreeV2()` | 928 |  |
| `BehaviorTreeV2(string name)` | 929 |  |
| `void SetRoot(BTNodeV2 root)` | 931 |  |
| `void InitializeContext(int agentId, Func<Vector3> getPos)` | 938 | summary>初始化上下文。</summary> |
| `void SetCallbacks(` | 949 | summary>外部设置回调。</summary> |
| `BTNodeStatus Tick(float dt)` | 963 | summary>每帧更新。</summary> |
| `void Abort()` | 981 | summary>中止当前执行。</summary> |
| `void Reset()` | 988 | summary>重置整个树。</summary> |

#### `YamaEngine.AI.BTBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/BehaviorTreeV2.cs:1011`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 流式 API 构建行为树。让代码更易读。 / 用法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BTBuilder(string name = "")` | 1016 |  |
| `BTBuilder Sequence()` | 1022 |  |
| `BTBuilder Selector()` | 1030 |  |
| `BTBuilder Parallel(BTParallelPolicy successPolicy = BTParallelPolicy.All, BTParallelPolicy failPolicy = BTParallelPolicy.Any)` | 1038 |  |
| `BTBuilder RandomSelector()` | 1046 |  |
| `BTBuilder Condition(Func<BTContext, bool> cond)` | 1055 |  |
| `BTBuilder Inverter()` | 1063 |  |
| `BTBuilder Repeater(int count = -1, bool repeatOnFail = false)` | 1071 |  |
| `BTBuilder Timeout(float seconds)` | 1079 |  |
| `BTBuilder CoolDown(float seconds)` | 1087 |  |
| `BTBuilder BlackboardCheck(string key, BlackboardKeyType type, BTBlackboardCheck.ComparisonOp op, object? expected = null)` | 1095 |  |
| `BTBuilder UntilSuccess(int maxAttempts = -1)` | 1103 |  |
| `BTBuilder Task(string name, Func<BTContext, BTNodeStatus> task)` | 1112 |  |
| `BTBuilder Wait(float seconds)` | 1118 |  |
| `BTBuilder WaitForCondition(Func<BTContext, bool> cond, float timeout = -1)` | 1124 |  |
| `BTBuilder MoveTo(Func<BTContext, Vector3> getTarget, float acceptance = 0.5f)` | 1130 |  |
| `BTBuilder PlayAnimation(string animName, bool waitComplete = true)` | 1136 |  |
| `BTBuilder NoOp()` | 1142 |  |
| `BTBuilder End()` | 1149 |  |
| `BTBuilder Spawn(out BTNodeV2 node)` | 1155 |  |
| `BehaviorTreeV2 Build()` | 1161 |  |

### 源文件 `YamaEngine/AI/CrowdSimulationReal.cs`

该文件 1290 行；下列 10 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Text`

#### `YamaEngine.AI.ORCAPlane`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/CrowdSimulationReal.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>ORCA半平面: u·n >= c</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Point;   // 半平面上的点` | 34 |  |
| `Vector2 Normal;  // 半平面法线 (指向可行侧)` | 35 |  |
| `float Distance;  // 半平面到原点的有符号距离 (c)` | 36 |  |
| `ORCAPlane(Vector2 point, Vector2 normal, float distance)` | 38 |  |
| `bool IsFeasible(Vector2 velocity)` | 46 | summary>检查速度是否在半平面可行侧（约束 v·n >= Distance）</summary> |

#### `YamaEngine.AI.RVOAgent`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/CrowdSimulationReal.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / RVO代理: 具有位置/速度/半径/最大速度等属性的寻路代理 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ID` | 57 |  |
| `Vector3 Position` | 58 |  |
| `Vector3 Velocity` | 59 |  |
| `Vector3 DesiredVelocity` | 60 |  |
| `Vector3 PreferredVelocity` | 61 |  |
| `Vector3 NewVelocity` | 62 |  |
| `float Radius` | 63 |  |
| `float MaxSpeed` | 64 |  |
| `float MaxForce` | 65 |  |
| `float Height` | 66 |  |
| `List<RVOAgent> NeighborAgents` | 69 |  |
| `List<RVOObstacle> NeighborObstacles` | 70 |  |
| `List<ORCAPlane> ORCAPlanes` | 73 |  |
| `NavMeshPolyRef NavPolyRef` | 76 |  |
| `List<Vector3> NavPath` | 77 |  |
| `int NavPathIndex` | 78 |  |
| `NavMeshQuery NavQuery` | 79 |  |
| `NavMeshFilter NavFilter` | 80 |  |
| `object UserData` | 83 |  |
| `Vector2 Position2D` | 86 |  |
| `Vector2 Velocity2D` | 87 |  |
| `RVOAgent()` | 89 |  |
| `RVOAgent(int id, Vector3 position, float radius = 0.3f, float maxSpeed = 3.0f)` | 91 |  |
| `void ComputePreferredVelocity(float dt)` | 100 | summary>计算期望速度 (从NavMesh路径)</summary> |

#### `YamaEngine.AI.RVOObstacle`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/CrowdSimulationReal.cs:137`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / RVO静态障碍物: 线段障碍物 (A→B) / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ID` | 139 |  |
| `Vector2 PointA` | 140 |  |
| `Vector2 PointB` | 141 |  |
| `Vector2 Direction` | 142 |  |
| `Vector2 Normal` | 143 |  |
| `float Length` | 144 |  |
| `RVOObstacle PrevObstacle` | 145 |  |
| `RVOObstacle NextObstacle` | 146 |  |
| `RVOObstacle()` | 148 |  |
| `RVOObstacle(Vector2 a, Vector2 b)` | 150 |  |
| `(Vector2 left, Vector2 right) GetVertices()` | 162 | summary>获取障碍物的顶点</summary> |
| `float Radius` | 170 | summary>障碍物膨胀半径 (代理半径)</summary> |

#### `YamaEngine.AI.RVOSimulator`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/CrowdSimulationReal.cs:176`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / RVO模拟器: 完整的ORCA避障算法实现 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float RVOTimeHorizon = 5.0f;        // RVO时间视野` | 178 |  |
| `const float RVOTimeHorizonObstacles = 3.0f; // 障碍物时间视野` | 179 |  |
| `const float RVOInvTimeHorizon = 1.0f / RVOTimeHorizon` | 180 |  |
| `const float RVOInvTimeHorizonObstacles = 1.0f / RVOTimeHorizonObstacles` | 181 |  |
| `const float MaxNeighbors = 20` | 182 |  |
| `const float NeighborDist = 15.0f` | 183 |  |
| `const float ObstacleNeighborDist = 10.0f` | 184 |  |
| `float TimeHorizon` | 186 |  |
| `float TimeHorizonObstacles` | 187 |  |
| `float NeighborSearchDist` | 188 |  |
| `float ObstacleSearchDist` | 189 |  |
| `int MaxNeighborCount` | 190 |  |
| `float TimeStep` | 191 |  |
| `float AgentRadius` | 192 |  |
| `float MaxSpeed` | 193 |  |
| `List<RVOAgent> Agents` | 195 |  |
| `List<RVOObstacle> Obstacles` | 196 |  |
| `RVOSimulator()` | 204 |  |
| `RVOSimulator(float worldSize)` | 206 |  |
| `int AddAgent(Vector3 position, float radius = 0.3f, float maxSpeed = 3.0f)` | 213 | summary>添加代理</summary> |
| `int AddAgent(RVOAgent agent)` | 222 | summary>添加已有代理</summary> |
| `void RemoveAgent(int id)` | 233 | summary>移除代理</summary> |
| `void AddObstacle(Vector2 a, Vector2 b)` | 242 | summary>添加障碍物 (线段)</summary> |
| `void AddObstacle(Vector3 a, Vector3 b)` | 251 | summary>添加障碍物 (3D点)</summary> |
| `void ClearObstacles()` | 257 | summary>清除所有障碍物</summary> |
| `void ComputeORCAPlanes()` | 362 | summary> |
| `Vector2 SolveLinearProgram(List<ORCAPlane> constraints, Vector2 preferredVelocity, float maxSpeed)` | 493 | summary> |
| `void Step(float dt)` | 668 | summary> |
| `void SetDefaults(float agentRadius, float maxSpeed, float timeHorizon)` | 724 | summary>设置全局默认值</summary> |
| `int GetAgentCount()` | 732 | summary>获取代理数量</summary> |

#### `YamaEngine.AI.KaptchaAgent`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/CrowdSimulationReal.cs:749`
- 继承/泛型尾缀：`: RVOAgent`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / Kaptcha代理: 使用Velocity Obstacle (VO)方法的高级避障代理 / 与RVO共享基础框架, 但使用不同的碰撞避免策略

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float LookAheadTime` | 751 |  |
| `float PersonalSpace` | 752 |  |
| `float RelaxationTime` | 753 |  |
| `KaptchaAgent() : base()` | 755 |  |
| `KaptchaAgent(int id, Vector3 position, float radius = 0.3f, float maxSpeed = 3.0f)` | 757 |  |
| `float ComputeDT(RVOAgent agent, float dt)` | 763 | summary>Kaptcha DT计算: 计算动力学时间 (与RVO共享基础)</summary> |
| `Vector3 ComputeAvoidanceForce(List<RVOAgent> neighbors)` | 771 | summary>计算Kaptcha避障力</summary> |

#### `YamaEngine.AI.FormationType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/CrowdSimulationReal.cs:821`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>队形类型</summary>

#### `YamaEngine.AI.FormationSlot`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/CrowdSimulationReal.cs:848`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>队形槽位: 队形中每个成员的位置偏移和权重</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Offset` | 850 |  |
| `float Weight` | 851 |  |
| `RVOAgent Agent` | 852 |  |
| `int SlotIndex` | 853 |  |
| `bool Filled` | 854 |  |
| `int Index` | 858 | summary>槽位索引。</summary> |
| `Vector3 LocalPosition` | 860 | summary>槽位局部位置。</summary> |
| `float LocalRotation` | 862 | summary>槽位局部旋转（弧度）。</summary> |
| `string? Role` | 864 | summary>槽位角色（如 tank/ranged/leader）。</summary> |
| `Vector3 WorldPosition` | 866 | summary>槽位世界位置（每帧由 leader 计算）。</summary> |
| `int AssignedAgentId` | 868 | summary>分配到的代理 Id（0 表示未分配）。</summary> |
| `int Priority` | 870 | summary>分配优先级。</summary> |
| `FormationSlot()` | 872 |  |
| `FormationSlot(Vector3 offset, float weight = 1.0f, int index = 0)` | 874 |  |

#### `YamaEngine.AI.Formation`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/CrowdSimulationReal.cs:885`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 队形: 定义一群代理相对于队长的布局 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FormationType Type` | 887 |  |
| `List<FormationSlot> Slots` | 888 |  |
| `float Spacing` | 889 |  |
| `float CircleRadius` | 890 |  |
| `Vector3 CustomOffset` | 891 |  |
| `string? Name` | 895 | summary>阵型名称。</summary> |
| `int Id` | 897 | summary>阵型 Id。</summary> |
| `FormationTemplate? Template` | 899 | summary>阵型模板。</summary> |
| `bool IsActive` | 901 | summary>是否激活。</summary> |
| `int LeaderAgentId` | 903 | summary>队长代理 Id。</summary> |
| `Vector3 LeaderPosition` | 905 | summary>队长位置。</summary> |
| `float LeaderRotation` | 907 | summary>队长旋转（弧度）。</summary> |
| `Vector3 LeaderVelocity` | 909 | summary>队长速度。</summary> |
| `Dictionary<int, int> AgentToSlot` | 911 | summary>代理 Id -> 槽位索引。</summary> |
| `Formation()` | 913 |  |
| `Formation(int id, FormationTemplate template)` | 916 | summary>基于模板构造阵型实例（FormationSystem 使用）。</summary> |
| `bool AddAgent(int agentId, string? role = null)` | 939 | summary>添加代理到阵型（FormationSystem 使用）。</summary> |
| `void AddAgentToSlot(int agentId, int slotIdx)` | 959 | summary>将代理绑定到指定槽位（FormationSystem 使用）。</summary> |
| `void RemoveAgent(int agentId)` | 970 | summary>从阵型移除代理（FormationSystem 使用）。</summary> |
| `IEnumerable<(int slotIdx, int agentId)> GetOccupiedSlots()` | 984 | summary>枚举已占用的槽位（FormationSystem 使用）。</summary> |
| `Vector3? GetAgentTargetPosition(int agentId)` | 993 | summary>获取代理在阵型中的目标世界位置（FormationSystem 使用）。</summary> |
| `void Update(float dt)` | 1003 | summary>更新槽位世界位置（FormationSystem 使用）。</summary> |
| `void GenerateSlots(int memberCount)` | 1017 | summary>根据队形类型生成槽位</summary> |
| `Vector3 GetSlotWorldPosition(int slotIndex, Vector3 leaderPosition, Vector3 leaderForward)` | 1133 | summary>计算指定槽位在世界空间的目标位置</summary> |

#### `YamaEngine.AI.LeaderAgent`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/CrowdSimulationReal.cs:1166`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 队长代理: 负责路径跟随, 广播速度给队员 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RVOAgent Agent` | 1168 |  |
| `Formation Formation` | 1169 |  |
| `Vector3 Forward` | 1170 |  |
| `float Speed` | 1171 |  |
| `List<FollowerAgent> Followers` | 1172 |  |
| `LeaderAgent()` | 1174 |  |
| `LeaderAgent(RVOAgent agent, FormationType formationType, int memberCount)` | 1176 |  |
| `void Update(float dt)` | 1184 | summary>更新队长: 跟随路径, 更新朝向, 广播队形位置</summary> |
| `void SetFormation(FormationType type, int memberCount)` | 1203 | summary>设置队形</summary> |
| `void AssignFollowers()` | 1211 | summary>分配队员到槽位</summary> |
| `void AddFollower(FollowerAgent follower)` | 1221 | summary>添加队员</summary> |

#### `YamaEngine.AI.FollowerAgent`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/CrowdSimulationReal.cs:1245`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 队员代理: 计算目标位置=队长位置+队形偏移, RVO避障, 移动 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RVOAgent Agent` | 1247 |  |
| `Vector3 TargetPosition` | 1248 |  |
| `float SlotWeight` | 1249 |  |
| `float ArrivalRadius` | 1250 |  |
| `bool IsAssigned` | 1251 |  |
| `FollowerAgent()` | 1253 |  |
| `FollowerAgent(RVOAgent agent)` | 1255 |  |
| `void Update(float dt, RVOSimulator simulator)` | 1261 | summary>更新队员: 计算到队形槽位的目标速度, RVO避障</summary> |

### 源文件 `YamaEngine/AI/CrowdSimulationSystem.cs`

该文件 857 行；下列 11 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Physics`

#### `YamaEngine.AI.CrowdAgentParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/CrowdSimulationSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 代理参数。每个代理的避障行为参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius;              // 半径` | 35 |  |
| `float MaxSpeed;            // 最大速度` | 36 |  |
| `float MaxAcceleration;     // 最大加速度` | 37 |  |
| `float NeighborDist;        // 邻居查询距离` | 38 |  |
| `int MaxNeighbors;          // 最大邻居数` | 39 |  |
| `float TimeHorizon;         // 速度障碍时间范围(秒)` | 40 |  |
| `float TimeHorizonObstacle; // 静态障碍时间范围` | 41 |  |
| `float CollisionResolveFactor; // 碰撞解决系数` | 42 |  |
| `float LaneSeparation;      // 走廊分离(避免对撞)` | 43 |  |
| `bool AvoidCollisions;      // 是否参与避障` | 44 |  |
| `bool AvoidStaticObstacles; // 避让静态障碍` | 45 |  |
| `byte AreaMask;              // 可行走的区域` | 46 |  |
| `static CrowdAgentParams Default` | 48 |  |

#### `YamaEngine.AI.CrowdObstacle`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/CrowdSimulationSystem.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>静态障碍物(线段)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Point1` | 72 |  |
| `Vector3 Point2` | 73 |  |
| `int Id` | 74 |  |

#### `YamaEngine.AI.AgentGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/CrowdSimulationSystem.cs:78`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>代理分组(编队/同行)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 80 |  |
| `List<int> AgentIds = new()` | 81 |  |
| `float CohesionRadius = 3f` | 82 |  |
| `bool MaintainFormation = false` | 83 |  |
| `Vector3 GroupCenter` | 84 |  |
| `Vector3 GroupVelocity` | 85 |  |

#### `YamaEngine.AI.VelocityObstacle`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/CrowdSimulationSystem.cs:96`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 速度障碍。表示"如果我的速度在这个区域，就会跟某个邻居撞上"。 / RVO/ORCA 的核心数据结构。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Apex;       // 障碍锥顶点(相对速度空间)` | 98 |  |
| `Vector3 Leg1Dir;    // 第一条腿方向(单位)` | 99 |  |
| `Vector3 Leg2Dir;    // 第二条腿方向` | 100 |  |
| `float CombinedRadius; // rA + rB` | 101 |  |
| `bool IsColliding` | 102 |  |
| `int OtherAgentId` | 103 |  |
| `bool Contains(Vector3 velocity)` | 106 | summary>判断一个速度是否在 VO 内。</summary> |

#### `YamaEngine.AI.ORCASolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/CrowdSimulationSystem.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / ORCA (Optimal Reciprocal Collision Avoidance) 求解器。 / 对每个代理：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Solve(CrowdAgent agent, List<CrowdAgent> neighbors, List<CrowdObstacle> obstacles, float dt)` | 136 | summary>为单个 agent 计算 ORCA 速度。</summary> |
| `Vector3 Point;     // 半平面上的一个点` | 357 |  |
| `Vector3 Direction; // 半平面方向(法线转 90 度)` | 358 |  |
| `bool IsFeasible(Vector3 v)` | 361 | summary>判断点是否在半平面可行侧。</summary> |

#### `YamaEngine.AI.CrowdSimulationSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/CrowdSimulationSystem.cs:372`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 人群模拟系统。管理所有代理，每帧更新位置和速度。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FixedTimeStep = 0.02f` | 382 | summary>仿真时间步长(秒)。0=用实际 dt。</summary> |
| `int MaxIterations = 1` | 384 | summary>最大速度迭代次数(数值稳定用)。</summary> |
| `bool EnableGroups = true` | 386 | summary>是否启用分组协同。</summary> |
| `bool EnableAdaptiveSampling = true` | 388 | summary>是否启用自适应采样(远处 agent 降低更新频率)。</summary> |
| `int AgentCount` | 389 |  |
| `float LastUpdateTimeMs` | 392 |  |
| `int ActiveAgents` | 393 |  |
| `CrowdSimulationSystem()` | 395 |  |
| `CrowdAgent AddAgent(int id, Vector3 position, CrowdAgentParams? parameters = null)` | 401 |  |
| `bool RemoveAgent(int id)` | 412 |  |
| `CrowdAgent? GetAgent(int id)` | 413 |  |
| `IEnumerable<CrowdAgent> GetAllAgents()` | 414 |  |
| `void SetAgentTarget(int agentId, Vector3 target)` | 417 | summary>设置代理目标。</summary> |
| `void ClearAgentTarget(int agentId)` | 427 | summary>清空代理目标(停下)。</summary> |
| `void SetAgentCorridor(int agentId, List<Vector3> corridor)` | 434 | summary>设置代理路径走廊(用 navmesh 寻路结果)。</summary> |
| `void AddObstacle(Vector3 p1, Vector3 p2)` | 445 |  |
| `void AddObstaclePolygon(List<Vector3> verts)` | 450 |  |
| `void ClearObstacles()` | 460 |  |
| `AgentGroup CreateGroup(int groupId)` | 466 |  |
| `void AddToGroup(int agentId, int groupId)` | 473 |  |
| `void Update(float dt)` | 487 | summary>每帧调用。dt 是实际帧时间。</summary> |
| `List<CrowdAgent> QueryNearbyAgents(Vector3 pos, float radius)` | 667 | summary>查询某个位置附近的所有代理。</summary> |
| `float QueryDensity(Vector3 pos, float radius)` | 683 | summary>查询某位置密度(单位面积代理数)。</summary> |
| `CrowdStats GetStats()` | 691 | summary>获取统计信息(调试用)。</summary> |

#### `YamaEngine.AI.CrowdStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/CrowdSimulationSystem.cs:716`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>人群统计信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AgentCount` | 718 |  |
| `int ActiveAgents` | 719 |  |
| `int MovingAgents` | 720 |  |
| `int ObstacleCount` | 721 |  |
| `int GroupCount` | 722 |  |
| `float AverageSpeed` | 723 |  |
| `float LastUpdateTimeMs` | 724 |  |

#### `YamaEngine.AI.CrowdSceneGenerator`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/CrowdSimulationSystem.cs:734`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 人群场景生成工具。生成各种分布的代理。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void GenerateUniformGrid(CrowdSimulationSystem crowd, Vector3 min, Vector3 max,` | 737 | summary>在矩形区域内生成均匀分布的代理。</summary> |
| `static void GenerateRing(CrowdSimulationSystem crowd, Vector3 center, float innerR, float outerR,` | 753 | summary>生成圆形分布(中间空)。</summary> |
| `static void GenerateBidirectionalFlow(CrowdSimulationSystem crowd, Vector3 start1, Vector3 end1,` | 769 | summary>生成双向人流(模拟十字路口)。</summary> |

#### `YamaEngine.AI.CrowdDebugData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/CrowdSimulationSystem.cs:795`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>人群可视化数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<(Vector3 pos, float radius)> AgentCircles = new()` | 797 |  |
| `List<(Vector3 from, Vector3 to)> VelocityLines = new()` | 798 |  |
| `List<(Vector3 from, Vector3 to)> DesiredVelocityLines = new()` | 799 |  |
| `List<(Vector3 p1, Vector3 p2)> Obstacles = new()` | 800 |  |
| `List<(Vector3 pos, int count)> NeighborLinks = new()` | 801 |  |
| `List<(Vector3 pos, float density)> DensityHeatmap = new()` | 802 |  |
| `void Clear()` | 804 |  |

#### `YamaEngine.AI.CrowdDebugger`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/CrowdSimulationSystem.cs:816`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>人群调试器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static CrowdDebugData Collect(CrowdSimulationSystem crowd)` | 818 |  |

#### `YamaEngine.AI.SpatialHashGridCrowdExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/CrowdSimulationSystem.cs:836`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / SpatialHashGrid 的拥挤系统扩展方法：为基于点/半径的代理查询补充便捷重载。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Insert(this SpatialHashGrid grid, Vector3 pos, int id)` | 839 | summary>把点代理按零半径包围盒插入网格。</summary> |
| `static List<int> Query(this SpatialHashGrid grid, Vector3 center, float radius)` | 847 | summary>以中心点 + 半径查询候选代理（调用方需按精确距离再过滤）。</summary> |

### 源文件 `YamaEngine/AI/EnhancedPerceptionSystem.cs`

该文件 809 行；下列 23 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.GameFramework`

#### `YamaEngine.AI.EnhancedSenseChannel`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`

#### `YamaEngine.AI.EnhancedPerceptionEvent`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>感知事件类型。</summary>

#### `YamaEngine.AI.EnhancedPerceptionTarget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 感知目标：缓存目标的位置/速度/威胁/伪装等信息，与 Actor 兼容。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Actor? Actor` | 55 |  |
| `int Id` | 56 |  |
| `Vector3 Position` | 57 |  |
| `Vector3 Velocity` | 58 |  |
| `float Threat;            // 威胁等级 0~1` | 59 |  |
| `float Camouflage = 1f;   // 伪装等级: 1=正常可见, <1=更难发现, >1=更易发现` | 60 |  |
| `float Size = 1f;         // 体型 (影响可探测性)` | 61 |  |
| `string TypeTag = ""` | 62 |  |
| `object? UserData` | 63 |  |
| `bool Synced` | 65 | summary>位置缓存是否已同步 (由感官/外部刷新)。</summary> |
| `EnhancedPerceptionTarget(int id)` | 67 |  |
| `void SyncFromActor()` | 70 | summary>从 Actor 同步缓存数据。</summary> |

#### `YamaEngine.AI.EnhancedStimulus`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>增强感知刺激。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EnhancedSenseChannel Channel` | 81 |  |
| `Vector3 Position` | 82 |  |
| `Vector3 Direction` | 83 |  |
| `float Strength;       // 0~1` | 84 |  |
| `float Timestamp` | 85 |  |
| `EnhancedPerceptionTarget? Target` | 86 |  |
| `bool IsNew` | 87 |  |

#### `YamaEngine.AI.AABBObstacle`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:95`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>轴对齐包围盒障碍。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Min` | 97 |  |
| `Vector3 Max` | 98 |  |
| `AABBObstacle(Vector3 min, Vector3 max)` | 99 |  |

#### `YamaEngine.AI.AABBOcclusionChecker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / AABB 遮挡检测器：用 slab 法测试线段是否穿过任意 AABB。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<AABBObstacle> Obstacles = new()` | 107 |  |
| `void AddBox(Vector3 center, Vector3 halfExtents)` | 109 |  |
| `bool IsOccluded(Vector3 from, Vector3 to)` | 115 | summary>线段 from->to 是否被任意 AABB 遮挡 (返回首次命中距离 < 1 视为遮挡)。</summary> |
| `static bool RayAABB(Vector3 origin, Vector3 dir, float maxDist,` | 132 | summary>slab 法射线-AABB 相交。返回 true 且 t 为命中参数。</summary> |

#### `YamaEngine.AI.PerceptionFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:194`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 感知过滤：综合距离/角度/遮挡/伪装判断目标是否可被探测及强度。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AABBOcclusionChecker Occlusion = new()` | 196 |  |
| `bool EnableOcclusion = true` | 197 |  |
| `float AmbientNoise = 0.05f` | 198 |  |
| `float SightStrength(Vector3 ownerPos, Vector3 ownerForward, float fovRad, float range,` | 201 | summary>计算视觉可探测强度 (0~1)，不可探测返回 0。</summary> |
| `float HearingStrength(Vector3 ownerPos, float range, Vector3 soundPos, float noiseLoudness)` | 232 | summary>计算听觉强度 (距离线性衰减 - 环境噪声)。</summary> |

#### `YamaEngine.AI.EnhancedSense`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:245`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EnhancedSenseChannel Channel` | 247 |  |
| `bool Enabled = true` | 248 |  |
| `abstract void Update(EnhancedPerceptionComponent comp, float dt, float time)` | 249 |  |
| `virtual void DebugDraw(EnhancedPerceptionComponent comp, PerceptionDebugDraw draw)` | 250 |  |

#### `YamaEngine.AI.EnhancedSightSense`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:254`
- 继承/泛型尾缀：`: EnhancedSense`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>视觉感官：锥形(FOV) + 球形(近距全向)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Range = 500f` | 256 |  |
| `float FieldOfView = 90f;    // 度` | 257 |  |
| `float SphereRange = 50f;    // 近距全向感知` | 258 |  |
| `bool UseSphere = true` | 259 |  |
| `EnhancedSightSense()` | 261 |  |
| `override void Update(EnhancedPerceptionComponent comp, float dt, float time)` | 263 |  |
| `override void DebugDraw(EnhancedPerceptionComponent comp, PerceptionDebugDraw draw)` | 286 |  |

#### `YamaEngine.AI.EnhancedHearingSense`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:302`
- 继承/泛型尾缀：`: EnhancedSense`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>听觉感官：范围衰减，外部报告声音事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Range = 300f` | 304 |  |
| `float MaxAge = 5f` | 305 |  |
| `EnhancedHearingSense()` | 308 |  |
| `void ReportNoise(Vector3 pos, float loudness, float time)` | 310 |  |
| `override void Update(EnhancedPerceptionComponent comp, float dt, float time)` | 312 |  |
| `override void DebugDraw(EnhancedPerceptionComponent comp, PerceptionDebugDraw draw)` | 337 |  |

#### `YamaEngine.AI.EnhancedSmellSense`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:342`
- 继承/泛型尾缀：`: EnhancedSense`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>嗅觉感官：追踪目标留下的气味轨迹。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Range = 150f` | 344 |  |
| `float MaxTrailAge = 8f` | 345 |  |
| `EnhancedSmellSense()` | 349 |  |
| `void DropScent(int targetId, Vector3 pos, float time)` | 352 | summary>由外部周期性投放气味点 (目标移动时调用)。</summary> |
| `override void Update(EnhancedPerceptionComponent comp, float dt, float time)` | 358 |  |
| `override void DebugDraw(EnhancedPerceptionComponent comp, PerceptionDebugDraw draw)` | 397 |  |

#### `YamaEngine.AI.EnhancedTouchSense`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:402`
- 继承/泛型尾缀：`: EnhancedSense`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>触觉感官：碰撞接触触发。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius = 2f` | 404 |  |
| `float MaxAge = 0.5f` | 405 |  |
| `EnhancedTouchSense()` | 408 |  |
| `void ReportTouch(EnhancedPerceptionTarget? target, Vector3 point, float time)` | 410 |  |
| `override void Update(EnhancedPerceptionComponent comp, float dt, float time)` | 412 |  |
| `override void DebugDraw(EnhancedPerceptionComponent comp, PerceptionDebugDraw draw)` | 433 |  |

#### `YamaEngine.AI.ShortTermMemoryEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:442`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>短期记忆条目：目标在某时刻的位置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 444 |  |
| `float Time` | 445 |  |
| `float Strength` | 446 |  |

#### `YamaEngine.AI.ShortTermMemory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:450`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>短期记忆：保留最近 N 秒的目标位置序列。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Duration = 5f` | 452 |  |
| `int MaxEntries = 30` | 453 |  |
| `void Record(int targetId, Vector3 pos, float time, float strength)` | 456 |  |
| `void Update(float currentTime)` | 464 | summary>清理过期条目。</summary> |
| `Vector3? LastKnownPosition(int targetId)` | 478 |  |
| `void Forget(int targetId)` | 484 |  |
| `void Clear()` | 485 |  |

#### `YamaEngine.AI.LongTermMemoryEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:489`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>长期记忆条目：实体类型的威胁/频率/记忆强度。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TypeTag = ""` | 491 |  |
| `float Threat` | 492 |  |
| `int EncounterCount` | 493 |  |
| `float LastSeenTime` | 494 |  |
| `float MemoryStrength = 1f;   // 遗忘曲线的 S 参数` | 495 |  |
| `float Salience = 1f;          // 初始显著度` | 496 |  |

#### `YamaEngine.AI.ForgettingCurve`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:503`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 遗忘曲线 (Ebbinghaus 模型): R(t) = e^(-t/S)。 / S (记忆强度) 随重复次数增长，复现时刷新时间戳并增强 S。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Retention(float elapsed, float strength)` | 506 | summary>计算保留率 (0~1)。</summary> |
| `static float Reinforce(float currentStrength, int reviewCount)` | 510 | summary>每次复现后增强记忆强度 (对数增长，避免无限增大)。</summary> |

#### `YamaEngine.AI.LongTermMemory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:515`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>长期记忆：按实体类型记录威胁/频率/遗忘。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Encounter(string typeTag, float threat, float time)` | 520 | summary>记录一次遭遇。</summary> |
| `float Confidence(string typeTag, float currentTime)` | 534 | summary>查询某类型的当前记忆置信度 (保留率 * 显著度)。</summary> |
| `LongTermMemoryEntry? GetEntry(string typeTag)` | 540 |  |
| `void Update(float currentTime)` | 544 | summary>更新：对长期记忆做整体衰减 (可选)。</summary> |
| `void Clear()` | 546 |  |

#### `YamaEngine.AI.PerceptionMemorySystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:550`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>记忆系统：整合短期 + 长期记忆。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShortTermMemory ShortTerm = new()` | 552 |  |
| `LongTermMemory LongTerm = new()` | 553 |  |
| `void Record(EnhancedPerceptionTarget target, Vector3 pos, float time, float strength)` | 555 |  |
| `void Update(float currentTime)` | 561 |  |
| `Vector3? LastKnownPosition(int targetId)` | 567 |  |
| `float TypeConfidence(string typeTag, float time)` | 568 |  |

#### `YamaEngine.AI.AttentionEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:576`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>注意力分配条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EnhancedPerceptionTarget Target` | 578 |  |
| `float Threat` | 579 |  |
| `float Attention;     // 分配的注意力 (0~1)` | 580 |  |
| `bool IsFocus;        // 是否为当前焦点` | 581 |  |

#### `YamaEngine.AI.AttentionSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:588`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 注意力系统：基于威胁等级在多个目标间分配有限注意力预算。 / 高威胁目标获得更多注意力；超过最大追踪数的目标被忽略。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxTracked = 5` | 590 |  |
| `float TotalBudget = 1f` | 591 |  |
| `float FocusThreshold = 0.3f` | 592 |  |
| `readonly List<AttentionEntry> Entries = new()` | 593 |  |
| `EnhancedPerceptionTarget? FocusTarget` | 594 |  |
| `void Reallocate(Dictionary<int, EnhancedPerceptionTarget> perceived, float time, PerceptionMemorySystem memory)` | 597 | summary>按威胁重新分配注意力 (softmax 归一化)。</summary> |
| `bool IsTracked(int targetId)` | 634 | summary>是否在追踪某目标。</summary> |

#### `YamaEngine.AI.PerceptionDebugDraw`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:646`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>调试绘制回调集。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Action<Vector3, Vector3, Vector3>? DrawLine;     // from, to, color` | 648 |  |
| `Action<Vector3, float, Vector3>? DrawSphere;     // center, radius, color` | 649 |  |
| `Action<Vector3, string, Vector3>? DrawText;      // pos, text, color` | 650 |  |

#### `YamaEngine.AI.EnhancedPerceptionComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:657`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：29
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 增强感知组件：管理多通道感官、记忆、注意力与事件。 / 兼容 YamaEngine.GameFramework.Actor 作为 owner/target。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Actor? Owner` | 659 |  |
| `PerceptionFilter Filter = new()` | 662 |  |
| `PerceptionMemorySystem Memory = new()` | 663 |  |
| `AttentionSystem Attention = new()` | 664 |  |
| `List<EnhancedSense> Senses = new()` | 665 |  |
| `List<EnhancedPerceptionTarget> Targets = new()` | 666 |  |
| `event Action<EnhancedPerceptionEvent, EnhancedPerceptionTarget?, Vector3>? OnPerceptionEvent` | 672 | summary>感知事件。</summary> |
| `event Action<EnhancedPerceptionTarget>? OnPerceived` | 673 |  |
| `event Action<EnhancedPerceptionTarget>? OnLost` | 674 |  |
| `event Action<Vector3>? OnHeard` | 675 |  |
| `event Action<Vector3>? OnSmelled` | 676 |  |
| `bool DebugEnabled` | 678 |  |
| `PerceptionDebugDraw? DebugDraw` | 679 |  |
| `EnhancedPerceptionComponent()` | 681 |  |
| `EnhancedPerceptionComponent(Actor owner)` | 682 |  |
| `void SetTransformProviders(Func<Vector3> getPos, Func<Vector3> getFwd)` | 685 | summary>设置位置/朝向提供者 (无 Actor 时用)。</summary> |
| `void RegisterDefaultSenses()` | 688 |  |
| `Vector3 GetOwnerPosition()` | 699 |  |
| `Vector3 GetOwnerForward()` | 701 |  |
| `EnhancedPerceptionTarget RegisterTarget(Actor actor, int id, float threat = 0.5f)` | 709 | summary>注册目标 (可来自 Actor)。</summary> |
| `void RegisterTarget(EnhancedPerceptionTarget t)` | 716 |  |
| `void UnregisterTarget(int id)` | 717 |  |
| `void RegisterStimulus(EnhancedStimulus stim)` | 725 | summary>注册刺激 (内部由感官调用)。</summary> |
| `void RaiseEvent(EnhancedPerceptionEvent evt, EnhancedPerceptionTarget? target, Vector3 pos)` | 745 |  |
| `void Update(float dt)` | 756 | summary>每帧更新：感官 -> 记忆 -> 注意力 -> 丢失检测。</summary> |
| `IReadOnlyDictionary<int, EnhancedPerceptionTarget> PerceivedTargets` | 783 | summary>获取当前感知到的目标。</summary> |
| `EnhancedPerceptionTarget? GetFocusTarget()` | 784 |  |
| `Vector3? GetLastKnownPosition(int targetId)` | 785 |  |
| `void Clear()` | 787 |  |

#### `YamaEngine.AI.PerceptionMath`

- 类别：`internal static class`
- 声明位置：`YamaEngine/AI/EnhancedPerceptionSystem.cs:801`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 RotateY(Vector3 v, float angle)` | 803 |  |

### 源文件 `YamaEngine/AI/EnvironmentQuerySystem.cs`

该文件 894 行；下列 25 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.AI.EQSQueryItem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / EQS 查询项。描述一个候选点/Actor及其得分。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 37 | summary>位置。</summary> |
| `float RawScore` | 39 | summary>原始得分。</summary> |
| `float WeightedScore` | 41 | summary>加权后得分。</summary> |
| `YamaEngine.GameFramework.Actor AssociatedActor` | 43 | summary>关联的 Actor（可选）。</summary> |
| `Dictionary<string, object> ContextData` | 45 | summary>上下文数据。</summary> |
| `bool IsValid` | 47 | summary>标记是否有效。</summary> |
| `EQSQueryItem()` | 49 |  |
| `EQSQueryItem(Vector3 position, YamaEngine.GameFramework.Actor actor = null)` | 51 |  |

#### `YamaEngine.AI.EQSContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / EQS 查询上下文。提供查询所需的运行时信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `YamaEngine.GameFramework.Actor Querier` | 68 | summary>查询者（发出查询的AI实体）。</summary> |
| `Vector3 QuerierPosition` | 70 | summary>查询者位置。</summary> |
| `Vector3 QuerierForward` | 72 | summary>查询者前方向。</summary> |
| `Blackboard Blackboard` | 74 | summary>黑板（可选）。</summary> |
| `float CurrentTime` | 76 | summary>当前时间。</summary> |
| `float DeltaTime` | 78 | summary>DeltaTime。</summary> |
| `Func<Vector3, Vector3, bool> RaycastCheck` | 80 | summary>射线检测回调。</summary> |
| `Func<Vector3, Vector3, float> PathCostQuery` | 82 | summary>路径查询回调。</summary> |
| `List<YamaEngine.GameFramework.Actor> WorldActors` | 84 | summary>世界中的所有Actor（可选）。</summary> |
| `object UserData` | 86 | summary>自定义用户数据。</summary> |
| `EQSContext()` | 88 |  |
| `void SetQuerier(YamaEngine.GameFramework.Actor querier)` | 90 |  |

#### `YamaEngine.AI.EQSResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:106`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / EQS 查询结果。排序后的项目列表、最佳项。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<EQSQueryItem> Items` | 109 | summary>所有查询项（按得分排序）。</summary> |
| `EQSQueryItem BestItem` | 111 | summary>最佳项（得分最高）。</summary> |
| `List<EQSQueryItem> RawItems` | 113 | summary>原始（未排序）数据。</summary> |
| `bool IsSuccessful` | 115 | summary>查询是否成功。</summary> |
| `EQSResult()` | 117 |  |
| `void SetItems(List<EQSQueryItem> rawItems)` | 119 |  |
| `List<EQSQueryItem> GetTopItems(int count)` | 139 | summary>获取前N个最佳项。</summary> |
| `EQSQueryItem GetRandomTopItem(float percentage = 0.3f)` | 145 | summary>获取随机一个高分项（从得分排名前N%中随机选择）。</summary> |
| `float GetAverageScore()` | 155 | summary>获取平均得分。</summary> |

#### `YamaEngine.AI.EQSGenerator`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:169`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / EQS 生成器基类。生成候选查询项。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string GeneratorName` | 171 |  |
| `bool IsEnabled` | 172 |  |
| `abstract List<EQSQueryItem> GenerateItems(EQSContext ctx)` | 175 | summary>生成候选项目。</summary> |
| `virtual EQSGenerator Clone()` | 177 |  |

#### `YamaEngine.AI.EQSGenerator_AllActorsOfClass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:184`
- 继承/泛型尾缀：`: EQSGenerator`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>生成所有某类Actor。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Type ActorType` | 186 |  |
| `string ActorTag` | 187 |  |
| `EQSGenerator_AllActorsOfClass()` | 189 |  |
| `override List<EQSQueryItem> GenerateItems(EQSContext ctx)` | 194 |  |

#### `YamaEngine.AI.EQSGenerator_ActorsInRadius`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:212`
- 继承/泛型尾缀：`: EQSGenerator`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>生成半径内的Actor。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 214 |  |
| `string ActorTag` | 215 |  |
| `EQSGenerator_ActorsInRadius()` | 217 |  |
| `override List<EQSQueryItem> GenerateItems(EQSContext ctx)` | 222 |  |

#### `YamaEngine.AI.EQSGenerator_PointsInRadius`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:242`
- 继承/泛型尾缀：`: EQSGenerator`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>生成半径内的随机点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 244 |  |
| `int PointCount` | 245 |  |
| `float MinDistanceBetweenPoints` | 246 |  |
| `EQSGenerator_PointsInRadius()` | 249 |  |
| `override List<EQSQueryItem> GenerateItems(EQSContext ctx)` | 254 |  |

#### `YamaEngine.AI.EQSGenerator_Grid`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:274`
- 继承/泛型尾缀：`: EQSGenerator`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>生成网格点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float GridSize` | 276 |  |
| `float CellSize` | 277 |  |
| `int Rows` | 278 |  |
| `int Columns` | 279 |  |
| `bool CenterOnQuerier` | 280 |  |
| `EQSGenerator_Grid()` | 282 |  |
| `override List<EQSQueryItem> GenerateItems(EQSContext ctx)` | 287 |  |

#### `YamaEngine.AI.EQSGenerator_AlongPath`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:312`
- 继承/泛型尾缀：`: EQSGenerator`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>沿路径生成点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SamplingDistance` | 314 |  |
| `int MaxSamples` | 315 |  |
| `List<Vector3> PathPoints` | 318 | summary>路径点列表（可由外部设置）。</summary> |
| `EQSGenerator_AlongPath()` | 320 |  |
| `override List<EQSQueryItem> GenerateItems(EQSContext ctx)` | 325 |  |

#### `YamaEngine.AI.EQSGenerator_CurrentLocation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:359`
- 继承/泛型尾缀：`: EQSGenerator`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>生成当前位置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EQSGenerator_CurrentLocation()` | 361 |  |
| `override List<EQSQueryItem> GenerateItems(EQSContext ctx)` | 366 |  |

#### `YamaEngine.AI.EQSCurveType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:382`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 得分曲线类型。 / /summary>

#### `YamaEngine.AI.EQSMultipleSampling`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:394`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 多次采样策略。 / /summary>

#### `YamaEngine.AI.EQSTest`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:404`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / EQS 测试器基类。对每个候选项目进行评分。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TestName` | 406 |  |
| `bool IsEnabled` | 407 |  |
| `float Weight` | 408 |  |
| `float MinScoreClamp` | 409 |  |
| `float MaxScoreClamp` | 410 |  |
| `EQSCurveType CurveType` | 411 |  |
| `bool CanBeDisabled` | 412 |  |
| `abstract float RunTest(EQSContext ctx, EQSQueryItem item)` | 415 | summary>运行测试，返回得分 (0~1)。</summary> |
| `float ApplyCurve(float rawValue, float minValue, float maxValue)` | 418 | summary>应用得分曲线。</summary> |
| `float ClampScore(float score)` | 436 | summary>钳制得分。</summary> |
| `virtual EQSTest Clone()` | 441 |  |

#### `YamaEngine.AI.EQSTest_Distance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:454`
- 继承/泛型尾缀：`: EQSTest`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>距离测试。距离 -> 得分曲线。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinDistance` | 456 |  |
| `float MaxDistance` | 457 |  |
| `bool PreferCloser` | 458 |  |
| `EQSTest_Distance()` | 460 |  |
| `override float RunTest(EQSContext ctx, EQSQueryItem item)` | 465 |  |

#### `YamaEngine.AI.EQSTest_Trace`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:475`
- 继承/泛型尾缀：`: EQSTest`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>射线检测测试。可见性/遮挡/穿透数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxTraceDistance` | 477 |  |
| `int MaxPenetrations` | 478 |  |
| `float VisibilityScore` | 479 |  |
| `float BlockedScore` | 480 |  |
| `EQSTest_Trace()` | 482 |  |
| `override float RunTest(EQSContext ctx, EQSQueryItem item)` | 487 |  |

#### `YamaEngine.AI.EQSTest_Dot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:503`
- 继承/泛型尾缀：`: EQSTest`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>点乘测试。朝向/夹角。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinDot` | 505 |  |
| `float MaxDot` | 506 |  |
| `EQSTest_Dot()` | 508 |  |
| `override float RunTest(EQSContext ctx, EQSQueryItem item)` | 513 |  |

#### `YamaEngine.AI.EQSTest_Angle`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:526`
- 继承/泛型尾缀：`: EQSTest`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>角度测试。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinAngle` | 528 |  |
| `float MaxAngle` | 529 |  |
| `bool PreferSmallerAngle` | 530 |  |
| `EQSTest_Angle()` | 532 |  |
| `override float RunTest(EQSContext ctx, EQSQueryItem item)` | 537 |  |

#### `YamaEngine.AI.EQSTest_PathCost`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:553`
- 继承/泛型尾缀：`: EQSTest`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>路径花费测试。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxPathCost` | 555 |  |
| `EQSTest_PathCost()` | 557 |  |
| `override float RunTest(EQSContext ctx, EQSQueryItem item)` | 562 |  |

#### `YamaEngine.AI.EQSTest_Blackboard`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:575`
- 继承/泛型尾缀：`: EQSTest`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>黑板值测试。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string KeyName` | 577 |  |
| `float ExpectedValue` | 578 |  |
| `float Tolerance` | 579 |  |
| `EQSTest_Blackboard()` | 581 |  |
| `override float RunTest(EQSContext ctx, EQSQueryItem item)` | 586 |  |

#### `YamaEngine.AI.EQSTest_Noise`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:599`
- 继承/泛型尾缀：`: EQSTest`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>随机噪声测试。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float NoiseMagnitude` | 601 |  |
| `EQSTest_Noise()` | 604 |  |
| `override float RunTest(EQSContext ctx, EQSQueryItem item)` | 609 |  |

#### `YamaEngine.AI.EQSTest_Height`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:617`
- 继承/泛型尾缀：`: EQSTest`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>高度差测试。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PreferredHeight` | 619 |  |
| `float MaxHeightDifference` | 620 |  |
| `bool PreferHigher` | 621 |  |
| `EQSTest_Height()` | 623 |  |
| `override float RunTest(EQSContext ctx, EQSQueryItem item)` | 628 |  |

#### `YamaEngine.AI.EQSTest_Cover`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:642`
- 继承/泛型尾缀：`: EQSTest`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>遮盖测试。检查候选点是否有掩体保护。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CoverCheckDistance` | 644 |  |
| `float CoverCheckRadius` | 645 |  |
| `float NoCoverScore` | 646 |  |
| `float HasCoverScore` | 647 |  |
| `EQSTest_Cover()` | 649 |  |
| `override float RunTest(EQSContext ctx, EQSQueryItem item)` | 654 |  |

#### `YamaEngine.AI.EQSTest_Multiple`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:674`
- 继承/泛型尾缀：`: EQSTest`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>多次采样取最佳/平均/最差。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EQSTest InnerTest` | 676 |  |
| `int SampleCount` | 677 |  |
| `EQSMultipleSampling SamplingStrategy` | 678 |  |
| `EQSTest_Multiple()` | 680 |  |
| `override float RunTest(EQSContext ctx, EQSQueryItem item)` | 685 |  |
| `override EQSTest Clone()` | 713 |  |

#### `YamaEngine.AI.EQSQuery`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:730`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / EQS 查询请求。组合生成器和测试器完成一次完整的环境查询。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid QueryId` | 732 |  |
| `string QueryName` | 733 |  |
| `EQSGenerator Generator` | 736 | summary>生成器。</summary> |
| `List<EQSTest> Tests` | 738 | summary>测试器列表。</summary> |
| `int MaxResults` | 740 | summary>最大有效结果数量（0=不限）。</summary> |
| `EQSResult Execute(EQSContext ctx)` | 743 | summary>执行查询。</summary> |
| `T AddTest<T>(T test) where T : EQSTest` | 780 | summary>添加测试器。</summary> |
| `EQSQuery Clone()` | 787 | summary>克隆查询。</summary> |

#### `YamaEngine.AI.EQSManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/EnvironmentQuerySystem.cs:805`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / EQS 管理器。查询注册/执行/缓存。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static EQSManager Instance` | 809 |  |
| `float CacheDuration` | 819 | summary>缓存有效期（秒）。</summary> |
| `bool EnableCache` | 822 | summary>是否启用缓存。</summary> |
| `void RegisterQuery(string name, EQSQuery query)` | 825 | summary>注册查询模板。</summary> |
| `void UnregisterQuery(string name)` | 832 | summary>注销查询模板。</summary> |
| `EQSResult ExecuteQuery(string name, EQSContext ctx)` | 839 | summary>执行命名查询。</summary> |
| `EQSResult ExecuteQuery(EQSQuery query, string cacheKey, EQSContext ctx)` | 848 | summary>执行查询。</summary> |
| `void ClearCache()` | 870 | summary>清除缓存。</summary> |
| `void ClearExpiredCache(float currentTime)` | 876 | summary>清除过期缓存。</summary> |
| `List<string> GetRegisteredQueryNames()` | 889 | summary>获取所有已注册查询名称。</summary> |

### 源文件 `YamaEngine/AI/FiniteStateMachineSystem.cs`

该文件 720 行；下列 6 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.AI.Transition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/FiniteStateMachineSystem.cs:42`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态转换。描述从源状态到目标状态的条件驱动的切换。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? FromState` | 45 | summary>源状态名称。</summary> |
| `string? ToState` | 47 | summary>目标状态名称。</summary> |
| `TransitionCondition<T>? Condition` | 49 | summary>转换条件。</summary> |
| `int Priority` | 51 | summary>优先级（数值越小优先级越高）。</summary> |
| `bool IsOneShot` | 53 | summary>是否一次性（触发后自动删除）。</summary> |
| `Action<T>? OnTransition` | 57 | summary>转换时回调。</summary> |
| `string TransitionName` | 60 | summary>转换名称（调试用）。</summary> |
| `Transition()` | 62 |  |
| `Transition(string from, string to, TransitionCondition<T>? condition, int priority = 0)` | 64 |  |
| `bool Evaluate(T context)` | 74 | summary>评估转换条件。</summary> |

#### `YamaEngine.AI.State`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/FiniteStateMachineSystem.cs:93`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态类。描述一种状态的进入/更新/退出逻辑和内嵌转换。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string StateName` | 96 | summary>状态名称。</summary> |
| `string Description` | 98 | summary>状态描述。</summary> |
| `HashSet<string> Tags` | 100 | summary>状态标签。</summary> |
| `Action<T>? OnEnter` | 103 | summary>进入状态回调。</summary> |
| `Action<T, float>? OnUpdate` | 105 | summary>更新状态回调（每帧）。</summary> |
| `Action<T>? OnExit` | 107 | summary>退出状态回调。</summary> |
| `List<Transition<T>> Transitions` | 110 | summary>内部转换列表。</summary> |
| `float MinDuration` | 113 | summary>最小持续时间。</summary> |
| `float MaxDuration` | 115 | summary>最大持续时间（0=无限）。</summary> |
| `float ElapsedTime` | 118 | summary>状态已经历的时间。</summary> |
| `StateMachine<T>? SubStateMachine` | 122 | summary>内嵌的子状态机（用于层级状态机）。</summary> |
| `State()` | 124 |  |
| `State(string name)` | 126 |  |
| `void Enter(T context)` | 132 | summary>进入状态。</summary> |
| `void Update(T context, float deltaTime)` | 145 | summary>更新状态。</summary> |
| `void Exit(T context)` | 153 | summary>退出状态。</summary> |
| `bool IsDurationExpired()` | 160 | summary>持续时间是否已过期。</summary> |
| `Transition<T> AddTransition(Transition<T> transition)` | 163 | summary>添加内嵌转换。</summary> |
| `Transition<T> AddTransition(string targetState, TransitionCondition<T> condition,` | 170 | summary>创建并添加一个转换。</summary> |

#### `YamaEngine.AI.StateMachine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/FiniteStateMachineSystem.cs:186`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 泛型有限状态机。支持状态、转换、历史状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string InitialState` | 199 | summary>初始状态名称。</summary> |
| `bool EnableHistory` | 206 | summary>是否启用历史状态。</summary> |
| `string CurrentStateName` | 209 | summary>当前状态名称。</summary> |
| `State<T>? CurrentState` | 212 | summary>当前状态。</summary> |
| `bool IsRunning` | 215 | summary>是否正在运行。</summary> |
| `Action<string, string, T>? OnStateChanged` | 218 | summary>状态变更回调。</summary> |
| `Action<Transition<T>, T>? OnTransition` | 221 | summary>转换回调（转换发生时）。</summary> |
| `StateMachine()` | 223 |  |
| `State<T>? AddState(State<T>? state)` | 226 | summary>添加状态。</summary> |
| `State<T>? AddState(string name)` | 236 | summary>创建并添加状态。</summary> |
| `Transition<T>? AddTransition(Transition<T>? transition)` | 243 | summary>添加转换。</summary> |
| `Transition<T> AddTransition(string from, string to, TransitionCondition<T>? condition,` | 251 | summary>创建并添加转换。</summary> |
| `Transition<T> From(string stateName)` | 264 | summary>添加状态内转换（简写方法）。</summary> |
| `State<T>? GetState(string name)` | 272 | summary>获取状态。</summary> |
| `List<string> GetStateNames()` | 279 | summary>获取所有状态名称。</summary> |
| `void Start(T context)` | 285 | summary>启动状态机。</summary> |
| `void Stop(T context)` | 295 | summary>停止状态机。</summary> |
| `void Update(T context, float deltaTime)` | 308 | summary>每帧更新。</summary> |
| `void ForceState(string stateName, T context)` | 351 | summary>强制切换到指定状态。</summary> |
| `void GoToHistoryState(string sourceState, T context)` | 368 | summary>切换到历史状态。</summary> |
| `void ResetOneShotTransitions()` | 415 | summary>清除所有一次性转换的触发状态。</summary> |
| `Dictionary<string, object> Serialize()` | 422 | summary>序列化当前状态。</summary> |

#### `YamaEngine.AI.ParallelStateMachine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/FiniteStateMachineSystem.cs:439`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 并行状态机。多个独立状态机同时运行。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsRunning` | 445 | summary>是否所有机器都在运行。</summary> |
| `Action<string, string, string, T>? OnChildStateChanged` | 448 | summary>状态变更回调。</summary> |
| `void AddMachine(string name, StateMachine<T> machine)` | 451 | summary>添加子状态机。</summary> |
| `void RemoveMachine(string name)` | 461 | summary>移除子状态机。</summary> |
| `StateMachine<T>? GetMachine(string name)` | 467 | summary>获取子状态机。</summary> |
| `void Start(T context)` | 475 | summary>启动所有子状态机。</summary> |
| `void Stop(T context)` | 483 | summary>停止所有子状态机。</summary> |
| `void Update(T context, float deltaTime)` | 491 | summary>更新所有子状态机。</summary> |
| `Dictionary<string, string> GetAllCurrentStates()` | 499 | summary>获取所有子状态机的当前状态。</summary> |

#### `YamaEngine.AI.HierarchicalStateMachine`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/FiniteStateMachineSystem.cs:515`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 层级状态机。支持嵌套状态机（状态内状态机）和历史状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StateMachine<T> RootStateMachine` | 518 | summary>根状态机。</summary> |
| `bool IsRunning` | 524 | summary>是否正在运行。</summary> |
| `string CurrentRootStateName` | 527 | summary>当前根状态名称。</summary> |
| `Action<string?, string?, string?>? OnStateChanged` | 530 | summary>全局状态变更回调。</summary> |
| `HierarchicalStateMachine()` | 532 |  |
| `State<T>? AddRootState(State<T> state)` | 535 | summary>添加顶层状态。</summary> |
| `State<T>? AddRootState(string name)` | 541 | summary>创建并添加顶层状态。</summary> |
| `Transition<T>? AddRootTransition(Transition<T> transition)` | 547 | summary>添加顶层转换。</summary> |
| `Transition<T> AddRootTransition(string from, string to,` | 553 | summary>添加顶层转换（简写）。</summary> |
| `StateMachine<T>? SetSubStateMachine(string parentStateName,` | 560 | summary>为指定状态设置子状态机。</summary> |
| `void Start(T context)` | 580 | summary>启动。</summary> |
| `void Stop()` | 591 | summary>停止。</summary> |
| `void Update(float deltaTime)` | 597 | summary>更新。</summary> |
| `void ForceRootState(string stateName)` | 603 | summary>强制切换根状态。</summary> |
| `string GetCurrentStatePath()` | 609 | summary>获取当前完整的状态路径（如 "Combat.Attack"）。</summary> |
| `List<State<T>> GetCurrentStateHierarchy()` | 625 | summary>获取当前状态层级。</summary> |
| `State<T>? GetStateAtPath(string path)` | 643 | summary>获取指定状态路径对应的状态。</summary> |
| `TempHierarchicalWrapper(StateMachine<T> machine)` | 664 |  |

#### `YamaEngine.AI.StateMachineBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/FiniteStateMachineSystem.cs:678`
- 继承/泛型尾缀：`<T>`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态机构建器。提供链式 API 快速创建状态机。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StateMachineBuilder<T> SetInitial(string stateName)` | 682 |  |
| `StateMachineBuilder<T> EnableHistory(bool enable = true)` | 688 |  |
| `StateMachineBuilder<T> State(string name, Action<State<T>?>? configure = null)` | 694 |  |
| `StateMachineBuilder<T> Transition(string from, string to,` | 702 |  |
| `StateMachineBuilder<T> OnStateChanged(Action<string, string, T> callback)` | 709 |  |
| `StateMachine<T> Build()` | 715 |  |

### 源文件 `YamaEngine/AI/FormationSystem.cs`

该文件 699 行；下列 10 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.AI.FormationTemplate`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/FormationSystem.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 阵型模板。预定义的槽位布局。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 36 |  |
| `FormationType Type` | 37 |  |
| `List<FormationSlot> Slots = new()` | 38 |  |
| `float Spacing = 1.5f` | 40 | summary>槽位间距(米)。</summary> |
| `bool LockToLeaderRotation = true` | 42 | summary>阵型是否跟随 leader 朝向旋转。</summary> |
| `float Scale = 1f` | 44 | summary>阵型缩放(可以根据人数缩放)。</summary> |
| `Vector3 CenterOffset = new(0, 0, -1f)` | 46 | summary>阵型中心相对 leader 的偏移。</summary> |
| `FormationTemplate(string name, FormationType type)` | 48 |  |
| `void GenerateSlots(int count, float spacing = 1.5f)` | 51 | summary>根据类型自动生成槽位。</summary> |

#### `YamaEngine.AI.SlotUpdateMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/FormationSystem.cs:262`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>槽位更新模式。</summary>

#### `YamaEngine.AI.IFormationModifier`

- 类别：`public interface`
- 声明位置：`YamaEngine/AI/FormationSystem.cs:277`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>阵型修饰器接口(动态改变槽位)。</summary>

#### `YamaEngine.AI.BreathingModifier`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/FormationSystem.cs:283`
- 继承/泛型尾缀：`: IFormationModifier`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>呼吸效果(整体缩放波动)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Frequency = 1f` | 285 |  |
| `float Amplitude = 0.1f` | 286 |  |
| `Vector3 Apply(FormationSlot slot, Vector3 localPos, float phase)` | 287 |  |

#### `YamaEngine.AI.WaveModifier`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/FormationSystem.cs:295`
- 继承/泛型尾缀：`: IFormationModifier`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>波动效果(行波传递)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Frequency = 2f` | 297 |  |
| `float Amplitude = 0.3f` | 298 |  |
| `float WaveLength = 3f` | 299 |  |
| `Vector3 Axis = new(0, 1, 0)` | 300 |  |
| `Vector3 Apply(FormationSlot slot, Vector3 localPos, float phase)` | 301 |  |

#### `YamaEngine.AI.DynamicSpacingModifier`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/FormationSystem.cs:309`
- 继承/泛型尾缀：`: IFormationModifier`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>动态间距(战斗时拉开，平时紧凑)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CombatMultiplier = 1.5f` | 311 |  |
| `Func<bool> IsInCombat` | 312 |  |
| `DynamicSpacingModifier(Func<bool> isCombat)` | 313 |  |
| `Vector3 Apply(FormationSlot slot, Vector3 localPos, float phase)` | 314 |  |

#### `YamaEngine.AI.SlotAssignmentStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/FormationSystem.cs:325`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>槽位分配策略。</summary>

#### `YamaEngine.AI.SlotAssigner`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/FormationSystem.cs:338`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>槽位分配器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Assign(Formation formation, Dictionary<int, Vector3> agentPositions,` | 341 | summary>根据策略分配槽位。</summary> |

#### `YamaEngine.AI.FormationSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/FormationSystem.cs:473`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 阵型系统。管理多个阵型，每帧更新。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FormationCount` | 481 |  |
| `float UpdateInterval` | 482 |  |
| `bool AutoUpdateLeaderRotation` | 483 |  |
| `FormationSystem()` | 485 |  |
| `Formation CreateFormation(FormationType type, int slotCount, float spacing = 1.5f, string name = "")` | 491 |  |
| `Formation CreateFormationFromTemplate(FormationTemplate template, string name = "")` | 500 |  |
| `bool RemoveFormation(int id)` | 507 |  |
| `Formation? GetFormation(int id)` | 517 |  |
| `IEnumerable<Formation> GetAllFormations()` | 518 |  |
| `bool AddAgentToFormation(int formationId, int agentId, string? role = null)` | 521 | summary>添加 agent 到阵型。</summary> |
| `void RemoveAgentFromFormation(int agentId)` | 530 | summary>从阵型移除 agent。</summary> |
| `Formation? GetAgentFormation(int agentId)` | 539 | summary>获取 agent 所在阵型。</summary> |
| `Vector3? GetAgentTargetPosition(int agentId)` | 543 | summary>获取 agent 在阵型中的目标位置。</summary> |
| `void SetLeader(int formationId, int leaderAgentId, Vector3 leaderPos, float leaderRot)` | 550 | summary>设置阵型 leader。</summary> |
| `void UpdateLeader(int formationId, Vector3 pos, Vector3 vel)` | 559 | summary>更新 leader 位置(由外部移动系统调用)。</summary> |
| `void Update(float dt)` | 580 | summary>每帧更新所有阵型。</summary> |
| `Formation CreateSquad(Vector3 leaderPos, float leaderRot)` | 600 | summary>创建一个标准的战斗小队(4 人)。</summary> |
| `Formation CreateMarchingColumn(Vector3 leaderPos, float leaderRot, int count)` | 614 | summary>创建行军队列(纵队)。</summary> |
| `Formation CreateBattleLine(Vector3 leaderPos, float leaderRot, int count)` | 623 | summary>创建战斗横排。</summary> |
| `void SetFormationScale(int formationId, float scale)` | 636 | summary>动态调整阵型大小(战斗时拉大间距)。</summary> |
| `void ChangeFormationType(int formationId, FormationType newType, float spacing)` | 643 | summary>切换阵型类型(保留成员)。</summary> |
| `FormationDebugData GetDebugData()` | 669 | summary>获取所有阵型的调试数据。</summary> |

#### `YamaEngine.AI.FormationDebugData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/FormationSystem.cs:693`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>阵型调试数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<(Vector3 pos, int formationId)> FormationCenters = new()` | 695 |  |
| `List<(Vector3 pos, int agentId, int formationId)> Slots = new()` | 696 |  |
| `List<(Vector3 from, Vector3 to)> FormationOutlines = new()` | 697 |  |

### 源文件 `YamaEngine/AI/GOAPPlanner.cs`

该文件 842 行；下列 12 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.AI.WorldState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GOAPPlanner.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 世界状态。用 Dictionary 存键值对，简化版。 / 完整实现会用位掩码压缩，这里用对象换可读性。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 41 |  |
| `bool GetBool(string key, bool def = false)` | 44 |  |
| `void SetBool(string key, bool v)` | 45 |  |
| `bool HasBool(string key)` | 46 |  |
| `int GetInt(string key, int def = 0)` | 49 |  |
| `void SetInt(string key, int v)` | 50 |  |
| `bool HasInt(string key)` | 51 |  |
| `float GetFloat(string key, float def = 0f)` | 54 |  |
| `void SetFloat(string key, float v)` | 55 |  |
| `bool HasFloat(string key)` | 56 |  |
| `string GetString(string key, string def = "")` | 59 |  |
| `void SetString(string key, string v)` | 60 |  |
| `WorldState Clone()` | 63 | summary>克隆。</summary> |
| `int DistanceTo(WorldState other)` | 74 | summary>计算两个状态的差异(用于启发函数)。差异越大距离越远。</summary> |
| `bool Satisfies(WorldState other)` | 87 | summary>判断是否满足另一个状态的所有条件(只检查 other 里有的 key)。</summary> |
| `WorldState ApplyEffects(WorldState effects)` | 99 | summary>应用 effects 到当前状态(返回新状态)。</summary> |
| `string Fingerprint()` | 110 | summary>状态指纹(用于去重/hash)。</summary> |

#### `YamaEngine.AI.GOAPActionV2`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GOAPPlanner.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / GOAP 动作。包含前置条件、效果、代价、上下文验证器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 129 |  |
| `float BaseCost = 1f` | 131 | summary>基础代价。最终代价 = BaseCost * CostMultiplier(context)。</summary> |
| `WorldState Preconditions = new()` | 133 | summary>前置条件(必须全部满足才能执行)。</summary> |
| `WorldState Effects = new()` | 135 | summary>执行后世界状态的变化。</summary> |
| `Func<GOAPContext, bool>? Validator` | 137 | summary>上下文验证器(检查 agent 当前能否执行，比如距离够不够)。</summary> |
| `Func<GOAPContext, float>? CostMultiplier` | 139 | summary>动态代价(根据上下文调整代价)。</summary> |
| `Func<GOAPContext, bool>? Executor` | 141 | summary>执行器(实际执行动作)。</summary> |
| `bool Interruptible = true` | 143 | summary>是否可中断。</summary> |
| `float EstimatedDuration = 1f` | 145 | summary>预计执行时长(秒)。</summary> |
| `string[] RequiredTags = Array.Empty<string>()` | 147 | summary>动作所需标签(用于智能对象匹配)。</summary> |
| `GOAPActionV2(string name)` | 149 |  |
| `bool PreconditionsMet(WorldState state)` | 152 | summary>检查前置条件是否满足。</summary> |
| `bool CanExecute(GOAPContext context)` | 155 | summary>检查能否执行(包括上下文验证)。</summary> |
| `float GetCost(GOAPContext context)` | 163 | summary>获取实际代价。</summary> |
| `bool Execute(GOAPContext context)` | 170 | summary>执行动作。</summary> |
| `override string ToString()` | 176 |  |

#### `YamaEngine.AI.GOAPGoalV2`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GOAPPlanner.cs:182`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / GOAP 目标。描述"想要达到的世界状态"。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 184 |  |
| `WorldState DesiredState = new()` | 186 | summary>期望达到的世界状态。</summary> |
| `float Priority = 1f` | 188 | summary>静态优先级。</summary> |
| `Func<GOAPContext, float>? DynamicPriority` | 190 | summary>动态优先级(每帧重算)。</summary> |
| `Func<GOAPContext, bool>? IsValidFunc` | 192 | summary>目标是否当前有效(冷却/条件检查)。</summary> |
| `float CoolDown = 0f` | 194 | summary>冷却时间(秒)。被放弃后多久能再选。</summary> |
| `GOAPGoalV2(string name)` | 197 |  |
| `float GetPriority(GOAPContext ctx)` | 200 | summary>获取当前优先级。</summary> |
| `bool IsValid(GOAPContext ctx, float currentTime)` | 207 | summary>是否有效。</summary> |
| `override string ToString()` | 218 |  |

#### `YamaEngine.AI.GOAPContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GOAPPlanner.cs:228`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / GOAP 执行上下文。规划/执行时传给 action。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AgentId` | 230 |  |
| `WorldState WorldState` | 231 |  |
| `object? AgentObject` | 232 |  |
| `float CurrentTime` | 233 |  |
| `Dictionary<string, object> Memory = new()` | 235 | summary>感知/记忆系统提供的数据(可见目标/最近声音等)。</summary> |
| `List<SmartObjectRef> AvailableSmartObjects = new()` | 237 | summary>智能对象系统提供的可用交互点。</summary> |
| `GOAPContext(int agentId, WorldState worldState)` | 239 |  |
| `T? GetMemory<T>(string key) where T : class` | 245 |  |
| `void SetMemory(string key, object value)` | 248 |  |

#### `YamaEngine.AI.SmartObjectRef`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/GOAPPlanner.cs:252`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>智能对象引用(用于 action 匹配)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 254 |  |
| `string[] Tags` | 255 |  |
| `object Instance` | 256 |  |

#### `YamaEngine.AI.GOAPNode`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/AI/GOAPPlanner.cs:264`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>状态空间搜索节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WorldState State` | 266 |  |
| `GOAPActionV2? Action` | 267 |  |
| `GOAPNode? Parent` | 268 |  |
| `float G; // 已花费代价` | 269 |  |
| `float H; // 启发值` | 270 |  |
| `float F` | 271 |  |
| `int Depth` | 272 |  |
| `GOAPNode(WorldState state, GOAPNode? parent, GOAPActionV2? action, float g, float h, int depth)` | 274 |  |

#### `YamaEngine.AI.GOAPPlannerV2`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GOAPPlanner.cs:289`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / GOAP 规划器。用 A* 在状态空间搜索。 / 每个节点是世界状态，每条边是一个 action。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxDepth = 12` | 293 | summary>搜索深度上限(防止状态爆炸)。</summary> |
| `int MaxNodes = 2000` | 295 | summary>最大扩展节点数。</summary> |
| `float HeuristicWeight = 1f` | 297 | summary>启发函数权重。</summary> |
| `int LastPlanNodesExpanded` | 299 | summary>规划统计。</summary> |
| `int LastPlanNodesGenerated` | 300 |  |
| `float LastPlanTimeMs` | 301 |  |
| `GOAPPlannerV2()` | 303 |  |
| `void RegisterAction(GOAPActionV2 action)` | 305 |  |
| `void RemoveAction(string name)` | 306 |  |
| `void ClearActions()` | 307 |  |
| `List<GOAPActionV2>? Plan(GOAPGoalV2 goal, GOAPContext context)` | 312 | summary> |
| `GOAPGoalV2? PickGoal(List<GOAPGoalV2> goals, GOAPContext context)` | 411 | summary>挑选优先级最高的有效目标。</summary> |

#### `YamaEngine.AI.GOAPExecState`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/GOAPPlanner.cs:431`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>GOAP 执行状态。</summary>

#### `YamaEngine.AI.GOAPExecutor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GOAPPlanner.cs:446`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / GOAP 执行器。管理 plan 的执行、action 的执行进度、中断和重规划。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GOAPExecState State` | 460 |  |
| `GOAPGoalV2? CurrentGoal` | 461 |  |
| `GOAPActionV2? CurrentAction` | 462 |  |
| `Queue<GOAPActionV2>? CurrentPlan` | 463 |  |
| `bool HasPlan` | 464 |  |
| `float PlanProgress` | 465 |  |
| `float ReplanCooldown = 0.5f` | 477 | summary>重规划冷却(秒)。失败后等多久再试。</summary> |
| `int MaxReplanAttempts = 3` | 479 | summary>最大重规划次数。</summary> |
| `bool AutoReplan = true` | 481 | summary>是否在 action 失败时自动重规划。</summary> |
| `bool ValidatePlanEachTick = true` | 483 | summary>每帧检查 plan 是否还有效。</summary> |
| `event Action<GOAPGoalV2?>? OnGoalChanged` | 485 |  |
| `event Action<List<GOAPActionV2>?>? OnPlanChanged` | 486 |  |
| `event Action<GOAPActionV2>? OnActionStarted` | 487 |  |
| `event Action<GOAPActionV2, bool>? OnActionFinished` | 488 |  |
| `event Action<GOAPExecState>? OnStateChanged` | 489 |  |
| `GOAPExecutor(GOAPPlannerV2 planner, List<GOAPGoalV2> goals)` | 491 |  |
| `void SetContext(GOAPContext context)` | 497 |  |
| `void Update(float dt)` | 500 | summary>每帧更新。</summary> |
| `void Abort()` | 631 | summary>外部强制中止当前 plan。</summary> |
| `void ForceReplan()` | 638 | summary>外部强制重规划。</summary> |

#### `YamaEngine.AI.GOAPMemory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GOAPPlanner.cs:660`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / GOAP 短期记忆。缓存最近规划结果，避免每帧重规划。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PlanCacheTTL = 2f; // 缓存有效期` | 665 |  |
| `List<GOAPActionV2>? TryGetCachedPlan(string goalKey, float currentTime)` | 668 | summary>尝试获取缓存的 plan。</summary> |
| `void CachePlan(string goalKey, List<GOAPActionV2> plan, float currentTime)` | 680 | summary>缓存 plan。</summary> |
| `void RecordSeen(string targetKey, float time)` | 686 | summary>记录最后看到某目标的时间。</summary> |
| `float TimeSinceSeen(string targetKey, float currentTime)` | 689 | summary>多久没看到某目标了。</summary> |
| `void Clear()` | 692 |  |

#### `YamaEngine.AI.GOAPDomainBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GOAPPlanner.cs:706`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 流式 API 构建 GOAP domain。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GOAPDomainBuilder()` | 711 |  |
| `GOAPDomainBuilder Action(string name, float cost,` | 713 |  |
| `GOAPDomainBuilder Goal(string name, float priority, Action<WorldState> desired)` | 728 |  |
| `GOAPDomainBuilder GoalDynamic(string name, Func<GOAPContext, float> priorityFn, Action<WorldState> desired)` | 736 |  |
| `(GOAPPlannerV2 planner, List<GOAPGoalV2> goals) Build()` | 744 |  |

#### `YamaEngine.AI.GOAPActionPresets`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/GOAPPlanner.cs:755`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>常见 GOAP 动作预设。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GOAPActionV2 MoveTo(string targetKey, float range = 1.5f)` | 758 | summary>移动到目标附近。</summary> |
| `static GOAPActionV2 Attack(string targetKey)` | 775 | summary>攻击目标。</summary> |
| `static GOAPActionV2 Pickup(string itemKey)` | 790 | summary>拾取物品。</summary> |
| `static GOAPActionV2 OpenDoor(string doorKey)` | 803 | summary>开门。</summary> |
| `static GOAPActionV2 Reload()` | 817 | summary>装弹。</summary> |
| `static GOAPActionV2 Flee(string threatKey)` | 830 | summary>逃跑。</summary> |

### 源文件 `YamaEngine/AI/GoalOrientedActionPlanningSystem.cs`

该文件 894 行；下列 17 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.AI.GOAPValueType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 世界状态值类型。 / /summary>

#### `YamaEngine.AI.GOAPStateKey`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 世界状态键值对。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Key` | 47 |  |
| `GOAPValueType ValueType` | 48 |  |
| `object? DefaultValue` | 49 |  |
| `GOAPStateKey(string key, GOAPValueType valueType, object? defaultValue = null)` | 51 |  |
| `override bool Equals(object obj)` | 58 |  |
| `override int GetHashCode()` | 64 |  |

#### `YamaEngine.AI.GOAPState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / GOAP 世界状态。键值对集合，支持布尔/枚举/数值。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `T? GetValue<T>(string key)` | 75 | summary>获取值。</summary> |
| `void SetValue(string key, object value)` | 85 | summary>设置值。</summary> |
| `bool HasKey(string key)` | 91 | summary>是否有键。</summary> |
| `void RemoveKey(string key)` | 94 | summary>移除键。</summary> |
| `IEnumerable<string> GetKeys()` | 97 | summary>获取所有键。</summary> |
| `bool MeetsCondition(string key, object value)` | 100 | summary>检查条件是否满足（键值相等）。</summary> |
| `bool MeetsAllConditions(Dictionary<string, object> conditions)` | 107 | summary>检查多个条件。</summary> |
| `void ApplyEffects(Dictionary<string, object> effects)` | 118 | summary>应用效果（设置多个键值）。</summary> |
| `int GetStateHash()` | 126 | summary>获取状态哈希（用于缓存）。</summary> |
| `GOAPState Clone()` | 138 | summary>克隆状态。</summary> |
| `Dictionary<string, object> Serialize()` | 147 | summary>序列化为字典。</summary> |
| `void Deserialize(Dictionary<string, object> data)` | 150 | summary>从字典反序列化。</summary> |

#### `YamaEngine.AI.GOAPAction`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:168`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / GOAP 行动。定义前提条件、效果、成本和执行逻辑。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ActionName` | 170 |  |
| `float Cost` | 171 |  |
| `Dictionary<string, object> Preconditions` | 174 | summary>前提条件集合（必须全部满足才能执行）。</summary> |
| `Dictionary<string, object> Effects` | 177 | summary>效果集合（执行后对世界状态的改变）。</summary> |
| `YamaEngine.GameFramework.Actor? TargetActor` | 180 | summary>目标 Actor（可选）。</summary> |
| `virtual bool IsInRange(GOAPAgent agent)` | 183 | summary>检查是否在范围内（用于移动到目标后再执行）。</summary> |
| `virtual bool IsAvailable(GOAPAgent agent)` | 186 | summary>检查是否可用。</summary> |
| `abstract bool Execute(GOAPAgent agent, float deltaTime)` | 189 | summary>执行行动。返回true表示成功完成。</summary> |
| `virtual void Abort(GOAPAgent agent)` | 192 | summary>中断执行。</summary> |
| `virtual void Reset()` | 195 | summary>重置行动状态（用于重新执行）。</summary> |
| `GOAPAction AddPrecondition(string key, object value)` | 198 | summary>添加前提条件。</summary> |
| `GOAPAction AddEffect(string key, object value)` | 205 | summary>添加效果。</summary> |

#### `YamaEngine.AI.GOAPAction_MoveTo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:217`
- 继承/泛型尾缀：`: GOAPAction`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>移动到目标位置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 TargetPosition` | 219 |  |
| `float AcceptRadius` | 220 |  |
| `GOAPAction_MoveTo()` | 223 |  |
| `override void Reset()` | 229 |  |
| `override bool IsInRange(GOAPAgent agent)` | 235 |  |
| `override bool Execute(GOAPAgent agent, float deltaTime)` | 242 |  |

#### `YamaEngine.AI.GOAPAction_Attack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:254`
- 继承/泛型尾缀：`: GOAPAction`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>攻击目标。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float AttackRange` | 256 |  |
| `float DamageAmount` | 257 |  |
| `GOAPAction_Attack()` | 261 |  |
| `override void Reset()` | 271 |  |
| `override bool IsInRange(GOAPAgent agent)` | 277 |  |
| `override bool Execute(GOAPAgent agent, float deltaTime)` | 284 |  |

#### `YamaEngine.AI.GOAPAction_PickupItem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:298`
- 继承/泛型尾缀：`: GOAPAction`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>拾取物品。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ItemName` | 300 |  |
| `GOAPAction_PickupItem()` | 302 |  |
| `override void Reset()` | 309 |  |
| `override bool Execute(GOAPAgent agent, float deltaTime)` | 311 |  |

#### `YamaEngine.AI.GOAPAction_DropItem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:321`
- 继承/泛型尾缀：`: GOAPAction`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>丢弃物品。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ItemName` | 323 |  |
| `GOAPAction_DropItem()` | 325 |  |
| `override bool Execute(GOAPAgent agent, float deltaTime)` | 332 |  |

#### `YamaEngine.AI.GOAPAction_UseItem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:340`
- 继承/泛型尾缀：`: GOAPAction`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>使用物品。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ItemName` | 342 |  |
| `string EffectKey` | 343 |  |
| `object? EffectValue` | 344 |  |
| `GOAPAction_UseItem()` | 346 |  |
| `override void Reset()` | 353 |  |
| `override bool Execute(GOAPAgent agent, float deltaTime)` | 355 |  |

#### `YamaEngine.AI.GOAPAction_OpenDoor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:366`
- 继承/泛型尾缀：`: GOAPAction`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>开门。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GOAPAction_OpenDoor()` | 368 |  |
| `override bool Execute(GOAPAgent agent, float deltaTime)` | 378 |  |

#### `YamaEngine.AI.GOAPAction_Hide`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:386`
- 继承/泛型尾缀：`: GOAPAction`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>躲藏。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GOAPAction_Hide()` | 388 |  |
| `override bool Execute(GOAPAgent agent, float deltaTime)` | 397 |  |

#### `YamaEngine.AI.GOAPAction_Flee`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:404`
- 继承/泛型尾缀：`: GOAPAction`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>逃跑。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FleeDistance` | 406 |  |
| `GOAPAction_Flee()` | 408 |  |
| `override bool Execute(GOAPAgent agent, float deltaTime)` | 417 |  |

#### `YamaEngine.AI.GOAPAction_Heal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:434`
- 继承/泛型尾缀：`: GOAPAction`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>治疗。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float HealAmount` | 436 |  |
| `GOAPAction_Heal()` | 438 |  |
| `override bool Execute(GOAPAgent agent, float deltaTime)` | 448 |  |

#### `YamaEngine.AI.GOAPAction_Reload`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:456`
- 继承/泛型尾缀：`: GOAPAction`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>装弹。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GOAPAction_Reload()` | 458 |  |
| `override bool Execute(GOAPAgent agent, float deltaTime)` | 468 |  |

#### `YamaEngine.AI.GOAPGoal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:482`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / GOAP 目标。定义期望的世界状态和优先级。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string GoalName` | 484 |  |
| `Dictionary<string, object> DesiredState` | 485 |  |
| `float Priority` | 486 |  |
| `bool CanBeInterrupted` | 487 |  |
| `bool IsSatisfied(GOAPState worldState)` | 490 | summary>目标是否已达成。</summary> |
| `GOAPGoal AddDesiredState(string key, object value)` | 496 | summary>添加期望状态。</summary> |

#### `YamaEngine.AI.GOAPPlanner`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:510`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / GOAP A* 规划器。从当前世界状态搜索到目标状态的最优行动序列。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxNodesToSearch` | 513 | summary>最大规划节点数（防止无限搜索）。</summary> |
| `int PlanningTimeoutMs` | 516 | summary>规划超时（毫秒）。</summary> |
| `int LastNodesSearched` | 519 | summary>规划统计。</summary> |
| `float LastPlanningTimeMs` | 520 |  |
| `Queue<GOAPAction>? Plan(GOAPState worldState, List<GOAPAction> availableActions,` | 523 | summary>规划行动序列。返回 null 表示无法规划。</summary> |
| `GOAPAction? Action` | 636 |  |
| `PlannerNode? Parent` | 637 |  |
| `GOAPState State` | 638 |  |
| `float GCost` | 639 |  |
| `float HCost` | 640 |  |
| `float FCost` | 641 |  |
| `PlannerNode(GOAPAction? action, PlannerNode? parent, GOAPState state, float gCost)` | 643 |  |

#### `YamaEngine.AI.GOAPAgent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/GoalOrientedActionPlanningSystem.cs:660`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：29
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / GOAP Agent。拥有可用行动、当前计划、世界状态感知和重规划能力。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GOAPState WorldState` | 663 | summary>世界状态（感知得到）。</summary> |
| `List<GOAPAction> AvailableActions` | 666 | summary>可用行动列表。</summary> |
| `List<GOAPGoal> Goals` | 669 | summary>目标列表。</summary> |
| `Queue<GOAPAction>? CurrentPlan` | 672 | summary>当前行动计划。</summary> |
| `GOAPAction? CurrentAction` | 675 | summary>当前正在执行的行动。</summary> |
| `GOAPGoal? ActiveGoal` | 678 | summary>当前活跃目标。</summary> |
| `GOAPPlanner Planner` | 681 | summary>规划器。</summary> |
| `Vector3 OwnerPosition` | 684 | summary>所有者位置。</summary> |
| `Action<Vector3>? MoveTo` | 687 | summary>移动回调。</summary> |
| `Action<YamaEngine.GameFramework.Actor>? PerformAttack` | 690 | summary>攻击回调。</summary> |
| `Action<string>? OnItemPickedUp` | 693 | summary>物品拾取回调。</summary> |
| `Action<string>? OnItemUsed` | 696 | summary>物品使用回调。</summary> |
| `Action<bool>? OnDoorInteracted` | 699 | summary>门交互回调。</summary> |
| `Action<float>? OnHealed` | 702 | summary>治疗回调。</summary> |
| `Action? OnReloaded` | 705 | summary>装弹回调。</summary> |
| `bool EnableCache` | 713 | summary>是否启用规划缓存。</summary> |
| `int MaxCacheSize` | 716 | summary>缓存最大数量。</summary> |
| `bool EnableMultiGoal` | 721 | summary>是否启用多目标追踪。</summary> |
| `bool EnableDynamicReplanning` | 726 | summary>是否启用动态重规划。</summary> |
| `float ReplanInterval` | 729 | summary>重规划间隔（秒）。</summary> |
| `void RegisterAction(GOAPAction action)` | 738 | summary>注册行动。</summary> |
| `void UnregisterAction(GOAPAction action)` | 745 | summary>注销行动。</summary> |
| `void AddGoal(GOAPGoal goal)` | 751 | summary>添加目标。</summary> |
| `void RemoveGoal(GOAPGoal goal)` | 758 | summary>移除目标。</summary> |
| `bool RequestPlan()` | 766 | summary>请求规划。选择最佳目标并生成行动计划。</summary> |
| `void Update(float deltaTime)` | 820 | summary>每帧更新。</summary> |
| `void AbortCurrentAction()` | 871 | summary>中止当前行动。</summary> |
| `void ClearPlan()` | 881 | summary>清除计划。</summary> |
| `void ClearCache()` | 889 | summary>清除缓存。</summary> |

### 源文件 `YamaEngine/AI/LLMConfigFactory.cs`

该文件 69 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.AI.LLMConfigFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/LLMConfigFactory.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>真实 LLM 端点配置工厂（一行式 / 环境变量 / 就绪客户端）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static LLMConfig OpenAiCompatible(string endpoint, string apiKey, string model = "gpt-4o-mini")` | 26 | summary>OpenAI 兼容端点（DeepSeek / 本地 vLLM / OpenAI / 自建网关等）。</summary> |
| `static LLMConfig DeepSeek(string apiKey, string model = "deepseek-chat")` | 30 | summary>DeepSeek（OpenAI 兼容，官方端点）。</summary> |
| `static LLMConfig LocalOllama(string model = "llama3",` | 34 | summary>本地 Ollama（免 key，模型如 llama3 / qwen2.5）。</summary> |
| `static LLMConfig Qwen(string apiKey, string model = "qwen-plus")` | 39 | summary>阿里通义千问（DashScope）。</summary> |
| `static LLMConfig Ernie(string apiKey, string secretKey, string model = "ernie-4.0-8k")` | 43 | summary>百度文心（千帆：api_key + secret_key 换 access_token）。</summary> |
| `static LLMConfig? FromEnvironment()` | 51 | summary> |
| `static LLMClient CreateClient(LLMConfig config)` | 64 | summary>构建就绪的 LLM 客户端（已注册全部真实平台 Provider）。</summary> |

### 源文件 `YamaEngine/AI/LLMIntelligenceSystem.cs`

该文件 1436 行；下列 32 个类型声明。
文件级 using（10）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Net.Http`, `System.Net.Http.Headers`, `System.Text`, `System.Text.Json`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.AI.LLMPlatform`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>支持的 LLM 平台。</summary>

#### `YamaEngine.AI.LLMRole`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>消息角色。</summary>

#### `YamaEngine.AI.LLMConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>LLM 平台连接配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LLMPlatform Platform = LLMPlatform.OpenAI` | 61 |  |
| `string ApiKey = ""` | 62 |  |
| `string SecretKey = "";        // 文心等需要 secret 换 access_token` | 63 |  |
| `string Endpoint = "";          // 留空则用平台默认` | 64 |  |
| `string Model = "gpt-4o-mini"` | 65 |  |
| `float Temperature = 0.7f` | 66 |  |
| `int MaxTokens = 1024` | 67 |  |
| `float TopP = 1f` | 68 |  |
| `int RequestTimeoutMs = 30000` | 69 |  |
| `int MaxRetries = 3` | 70 |  |
| `float RetryBaseDelayMs = 500f` | 71 |  |
| `int RateLimitPerMinute = 60` | 72 |  |
| `bool EnableStreaming = false` | 73 |  |
| `bool FallbackToLocal = true` | 74 |  |
| `LLMConfig()` | 76 |  |
| `LLMConfig(LLMPlatform platform, string apiKey, string model)` | 77 |  |

#### `YamaEngine.AI.LLMMessage`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:85`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>单条对话消息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LLMRole Role` | 87 |  |
| `string Content = ""` | 88 |  |
| `string? Name;          // 部分平台支持 name 字段` | 89 |  |
| `int EstimatedTokens` | 90 |  |
| `LLMMessage()` | 92 |  |
| `LLMMessage(LLMRole role, string content)` | 93 |  |
| `string RoleName` | 95 |  |

#### `YamaEngine.AI.LLMUsage`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:106`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>LLM 用量统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PromptTokens` | 108 |  |
| `int CompletionTokens` | 109 |  |
| `int TotalTokens` | 110 |  |

#### `YamaEngine.AI.LLMResponse`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:114`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>LLM 响应。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Content = ""` | 116 |  |
| `string FinishReason = "stop"` | 117 |  |
| `LLMUsage Usage = new()` | 118 |  |
| `LLMPlatform Platform` | 119 |  |
| `bool Success = true` | 120 |  |
| `string? Error` | 121 |  |
| `float ElapsedMs` | 122 |  |
| `override string ToString()` | 124 |  |

#### `YamaEngine.AI.LLMConversation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:131`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 对话上下文：维护历史消息、token 计数与截断策略。 / 截断策略：当 token 超过上限时，保留系统消息 + 最近 N 条，丢弃中间最旧的。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id = Guid.NewGuid().ToString("N")` | 133 |  |
| `List<LLMMessage> Messages = new()` | 134 |  |
| `int MaxContextTokens = 8000` | 135 |  |
| `int SystemReservedTokens = 0` | 136 |  |
| `void Append(LLMMessage msg)` | 139 | summary>追加一条消息并刷新 token 估计。</summary> |
| `void SetSystem(string systemPrompt)` | 147 | summary>系统消息（始终保留在最前）。</summary> |
| `int TotalTokens` | 155 |  |
| `void Truncate()` | 161 | summary>按 token 上限截断：保留所有 System + 末尾若干条，直到不超限。</summary> |
| `void Clear()` | 192 |  |

#### `YamaEngine.AI.TokenEstimator`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:203`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 近似 token 计数。真实分词器需要 BPE 词表，这里用启发式： / 英文 ~4 字符/token，中文 ~1.5 字符/token，混合按比例估算。

#### `YamaEngine.AI.ModelFamily`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:205`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int Estimate(string text, ModelFamily family)` | 207 |  |
| `static ModelFamily FamilyFor(LLMPlatform p)` | 228 |  |

#### `YamaEngine.AI.SSEEvent`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:241`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>单个 SSE 事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string Event;   // event: 字段` | 243 |  |
| `readonly string Data;    // data: 字段` | 244 |  |
| `SSEEvent(string evt, string data)` | 245 |  |

#### `YamaEngine.AI.SSEParser`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:251`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / SSE 逐行解析器。从 StreamReader 读取 "data: ..." 行，按空行分帧。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static async Task ReadAsync(Stream stream, Action<SSEEvent> onEvent, CancellationToken ct = default)` | 254 | summary>从流中异步读取所有 SSE 事件，对每个事件回调。</summary> |

#### `YamaEngine.AI.ILLMProvider`

- 类别：`public interface`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:296`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>LLM 提供者接口。</summary>

#### `YamaEngine.AI.LLMProviderBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:306`
- 继承/泛型尾缀：`: ILLMProvider`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>Provider 基类：共享 HttpClient 与 JSON 工具。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract LLMPlatform Platform` | 308 |  |
| `static readonly HttpClient Http = new HttpClient()` | 309 |  |
| `static string J(Dictionary<string, object> o)` | 311 |  |
| `static JsonDocument Parse(string s)` | 312 |  |
| `static string DefaultEndpoint(LLMPlatform p)` | 314 |  |
| `abstract Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | 324 |  |
| `abstract Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | 325 |  |
| `abstract Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | 326 |  |
| `abstract Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | 327 |  |
| `static List<object> BuildMessages(LLMConversation conv)` | 329 |  |
| `static async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, LLMConfig cfg, CancellationToken ct)` | 339 |  |

#### `YamaEngine.AI.OpenAIProvider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:348`
- 继承/泛型尾缀：`: LLMProviderBase`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>OpenAI 兼容平台 (OpenAI / 兼容端点)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LLMPlatform Platform` | 350 |  |
| `override async Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | 352 |  |
| `override async Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | 372 |  |
| `override async Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | 379 |  |
| `override async Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | 400 |  |

#### `YamaEngine.AI.AnthropicProvider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:476`
- 继承/泛型尾缀：`: LLMProviderBase`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>Anthropic Messages API。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LLMPlatform Platform` | 478 |  |
| `override async Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | 480 |  |
| `override Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | 535 |  |
| `override async Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | 541 |  |
| `override async Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | 547 |  |

#### `YamaEngine.AI.OllamaProvider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:599`
- 继承/泛型尾缀：`: LLMProviderBase`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>Ollama 本地推理平台。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LLMPlatform Platform` | 601 |  |
| `override async Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | 603 |  |
| `override Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | 632 |  |
| `override async Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | 638 |  |
| `override async Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | 653 |  |

#### `YamaEngine.AI.QwenProvider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:683`
- 继承/泛型尾缀：`: LLMProviderBase`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>通义千问 (DashScope)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LLMPlatform Platform` | 685 |  |
| `override async Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | 687 |  |
| `override Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | 731 |  |
| `override async Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | 737 |  |
| `override async Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | 753 |  |

#### `YamaEngine.AI.ErnieProvider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:791`
- 继承/泛型尾缀：`: LLMProviderBase`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>百度文心 (ERNIE Bot)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override LLMPlatform Platform` | 793 |  |
| `override async Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)` | 805 |  |
| `override Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)` | 849 |  |
| `override async Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)` | 855 |  |
| `override async Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)` | 871 |  |

#### `YamaEngine.AI.LLMClient`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:903`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>LLM 客户端：管理多个平台 Provider，提供速率限制、重试与本地回退。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LLMConfig Config` | 910 |  |
| `event Action<string, Exception>? OnError` | 911 |  |
| `LLMClient(LLMConfig config)` | 913 |  |
| `void Register(ILLMProvider provider)` | 923 |  |
| `void SetConfig(LLMConfig config)` | 924 |  |
| `Task<LLMResponse> ChatAsync(LLMConversation conv, CancellationToken ct = default)` | 981 |  |
| `Task<LLMResponse> CompleteAsync(string prompt, CancellationToken ct = default)` | 984 |  |
| `async Task<float[]> EmbedAsync(string text, CancellationToken ct = default)` | 987 |  |
| `async Task StreamChatAsync(LLMConversation conv, Action<string> onToken, CancellationToken ct = default)` | 997 | summary> |

#### `YamaEngine.AI.LLMBehaviorNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:1035`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>LLM 生成的行为节点描述 (可序列化)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Kind = "Task";   // Sequence/Selector/Parallel/Condition/Repeater/Inverter/Task/Wait/MoveTo` | 1037 |  |
| `string Name = ""` | 1038 |  |
| `string Text = "";       // Task 的描述文本 / Condition 的判断文本` | 1039 |  |
| `List<LLMBehaviorNode> Children = new()` | 1040 |  |

#### `YamaEngine.AI.LLMToBehaviorTree`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:1047`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 将 LLM 生成的行为描述 (JSON) 转换为行为树节点，集成到现有 BehaviorTreeV2 体系。 / taskFactory 把任务文本映射为具体的 BTTask 执行逻辑。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static LLMBehaviorNode? ParseSpec(string json)` | 1050 | summary>从 JSON 文本解析行为描述。</summary> |
| `static BehaviorTreeV2 Build(LLMBehaviorNode spec, Func<string, Func<BTContext, BTNodeStatus>> taskFactory, string treeName = "LLMTree")` | 1074 | summary>把行为描述构建进现有 BehaviorTreeV2。返回构建好的树。</summary> |
| `static string BuildBehaviorPrompt(string scenario, string goal)` | 1135 | summary>提示词模板：让 LLM 输出可解析的行为描述 JSON。</summary> |

#### `YamaEngine.AI.NPCPersona`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:1149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>NPC 人格设定。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "NPC"` | 1151 |  |
| `string Personality = "友善、健谈"` | 1152 |  |
| `string Background = "村庄商人"` | 1153 |  |
| `string SpeakingStyle = "口语化"` | 1154 |  |
| `string[] KnowledgeTopics = Array.Empty<string>()` | 1155 |  |

#### `YamaEngine.AI.NPCMemoryEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:1159`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>NPC 对单实体的记忆条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Subject;       // 玩家ID/实体名` | 1161 |  |
| `string Summary;       // 上次交互摘要` | 1162 |  |
| `int InteractionCount` | 1163 |  |
| `float LastInteractionTime` | 1164 |  |
| `float Affinity = 0.5f; // 好感度 0~1` | 1165 |  |

#### `YamaEngine.AI.NPCEmotion`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:1169`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>NPC 情感状态 (PAD 模型简化)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Pleasure; // -1~1` | 1171 |  |
| `float Arousal;  // -1~1` | 1172 |  |
| `float Dominance;// -1~1` | 1173 |  |
| `string MoodLabel` | 1175 |  |
| `void Apply(float dP, float dA, float dD)` | 1187 |  |

#### `YamaEngine.AI.NPCDialogueSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:1196`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>基于 LLM 的动态 NPC 对话系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NPCPersona Persona = new()` | 1199 |  |
| `NPCEmotion Emotion` | 1200 |  |
| `Dictionary<string, NPCMemoryEntry> Memory = new()` | 1201 |  |
| `NPCDialogueSystem(LLMClient client)` | 1204 |  |
| `void InitPersona(NPCPersona persona)` | 1206 |  |
| `async Task<string> RespondAsync(string playerId, string playerSpeech, float currentTime)` | 1215 | summary>对玩家发言。</summary> |
| `void AdjustAffinity(string playerId, float delta)` | 1238 | summary>更新记忆好感度。</summary> |

#### `YamaEngine.AI.QuestObjective`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:1248`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description = ""` | 1250 |  |
| `string Type = "kill";   // kill/collect/reach/talk/protect` | 1251 |  |
| `int Required = 1` | 1252 |  |
| `string TargetTag = ""` | 1253 |  |

#### `YamaEngine.AI.QuestSpec`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:1256`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Title = ""` | 1258 |  |
| `string Description = ""` | 1259 |  |
| `string Giver = ""` | 1260 |  |
| `int RewardGold` | 1261 |  |
| `List<QuestObjective> Objectives = new()` | 1262 |  |

#### `YamaEngine.AI.QuestGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:1266`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>LLM 驱动的任务生成器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `QuestGenerator(LLMClient client)` | 1271 |  |
| `async Task<QuestSpec> GenerateAsync(string theme, int difficulty, string region)` | 1274 | summary>根据上下文生成任务。LLM 失败时回退到规则模板。</summary> |
| `static QuestSpec? Parse(string json)` | 1285 |  |
| `QuestSpec RuleGenerate(string theme, int difficulty, string region)` | 1315 | summary>规则回退模板。</summary> |

#### `YamaEngine.AI.PlayerBehaviorSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:1336`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>玩家行为快照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TimeAlive` | 1338 |  |
| `int Kills` | 1339 |  |
| `int Deaths` | 1340 |  |
| `float DamageDealt` | 1341 |  |
| `float DamageTaken` | 1342 |  |
| `float AvgReactionMs = 500f` | 1343 |  |
| `float ExplorationRatio; // 0~1` | 1344 |  |

#### `YamaEngine.AI.GameEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:1348`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>游戏事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1350 |  |
| `string Description` | 1351 |  |
| `float Intensity; // 0~1` | 1352 |  |

#### `YamaEngine.AI.GameMasterAI`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:1356`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>GameMaster AI: 动态难度调整 (DDA) + 事件生成。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CurrentDifficulty = 0.5f; // 0~1` | 1359 |  |
| `float TargetDifficulty = 0.5f` | 1360 |  |
| `float AdaptRate = 0.15f` | 1361 |  |
| `int HistoryWindow = 10` | 1363 |  |
| `event Action<GameEvent>? OnEventGenerated` | 1365 |  |
| `GameMasterAI(LLMClient client)` | 1367 |  |
| `void Observe(PlayerBehaviorSnapshot snap)` | 1370 | summary>提交玩家行为快照，更新难度。</summary> |
| `async Task<GameEvent> GenerateEventAsync(string context)` | 1386 | summary>基于当前难度生成游戏事件。LLM 可选增强叙事。</summary> |
| `float EnemyStatMultiplier` | 1404 | summary>输出当前难度对应的敌人强化系数。</summary> |

#### `YamaEngine.AI.LocalRuleInference`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/LLMIntelligenceSystem.cs:1414`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 本地规则推理: 无网络时的确定性回退。基于关键词匹配的简单意图响应。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Respond(string input)` | 1425 |  |
| `void AddRule(string keyword, string response)` | 1434 |  |

### 源文件 `YamaEngine/AI/MassCrowdSystem.cs`

该文件 1797 行；下列 28 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.Physics`

#### `YamaEngine.AI.MassAgentState`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:26`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 群体代理运行时状态。对齐 UE5 MassAgent 的生命周期状态机： / Active 正常模拟；Inactive 暂停（如远 LOD 冻结）；Dying 即将销毁（播放死亡后回收）。

#### `YamaEngine.AI.MassBehaviorType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:41`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 群体行为类型。对齐 UE5 MassCrowd 的 StateTree 行为片段划分。 / /summary>

#### `YamaEngine.AI.MassAgentLod`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:62`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 细节层级。对齐 UE5 MassLOD 的近 / 中 / 远三级，影响每帧更新频率。 / /summary>

#### `YamaEngine.AI.MassFormationType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:75`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 编队形态。对齐 UE5 MassFormation 的常见队形枚举。 / /summary>

#### `YamaEngine.AI.MassAgent`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / Mass 代理视图（SOA 条目视图）。 / 本身是轻量 struct，持有所属 <see cref="MassAgentChunk"/> 引用与槽位索引，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly MassAgentChunk Chunk` | 101 | summary>所属代理块（不可为 null 时有效）。</summary> |
| `readonly int Slot` | 103 | summary>块内槽位索引。</summary> |
| `MassAgent(MassAgentChunk chunk, int slot)` | 106 | summary>构造代理视图。</summary> |
| `bool IsValid` | 113 | summary>是否指向有效数据。</summary> |
| `Vector3 Position` | 118 | summary>世界坐标位置。</summary> |
| `Vector3 Velocity` | 120 | summary>当前速度（米/秒）。</summary> |
| `Vector3 Forward` | 122 | summary>朝向（归一化）。</summary> |
| `Vector3 DesiredVelocity` | 124 | summary>本次行为计算出的期望速度（避障前的偏好速度）。</summary> |
| `Vector3 TargetPosition` | 126 | summary>行为目标位置（寻路 / 编队落脚点）。</summary> |
| `Vector3 ThreatPosition` | 128 | summary>逃跑行为的威胁点。</summary> |
| `float Radius` | 130 | summary>代理半径（碰撞 / 避障用）。</summary> |
| `float MaxSpeed` | 132 | summary>最大速度。</summary> |
| `MassAgentState State` | 137 | summary>运行时状态。</summary> |
| `MassBehaviorType Behavior` | 139 | summary>行为类型。</summary> |
| `MassAgentLod Lod` | 141 | summary>细节层级。</summary> |
| `int GroupId` | 143 | summary>所属群组 ID（0 = 无群组）。</summary> |
| `int CurrentLaneId` | 145 | summary>当前所在 ZoneGraph 车道 ID（0 = 未绑定）。</summary> |
| `int PathIndex` | 147 | summary>沿路径的当前路径点索引（Seek / Patrol）。</summary> |
| `float WanderAngle` | 149 | summary>游荡当前角度（弧度，XZ 平面）。</summary> |
| `float UpdateTimer` | 151 | summary>LOD 降频累积计时器。</summary> |
| `bool IsActive` | 153 | summary>槽位是否活跃。</summary> |

#### `YamaEngine.AI.MassAgentChunk`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:161`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 代理块（SOA 分块）。对齐 UE5 FMassArchetypeData / FChunkFixedArray 的“按块连续存储”： / 每块固定容量 256，所有同字段的数据位于同一数组，遍历时顺序访问，命中率极高。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int ChunkCapacity = 256` | 164 | summary>每块容量（2 的幂，便于位运算与对齐）。</summary> |
| `readonly Vector3[] Positions = new Vector3[ChunkCapacity]` | 168 | summary>位置数组。</summary> |
| `readonly Vector3[] Velocities = new Vector3[ChunkCapacity]` | 170 | summary>速度数组。</summary> |
| `readonly Vector3[] Forwards = new Vector3[ChunkCapacity]` | 172 | summary>朝向数组。</summary> |
| `readonly Vector3[] DesiredVelocities = new Vector3[ChunkCapacity]` | 174 | summary>期望速度数组（避障输入）。</summary> |
| `readonly Vector3[] TargetPositions = new Vector3[ChunkCapacity]` | 176 | summary>目标位置数组。</summary> |
| `readonly Vector3[] ThreatPositions = new Vector3[ChunkCapacity]` | 178 | summary>威胁位置数组（Flee）。</summary> |
| `readonly float[] Radii = new float[ChunkCapacity]` | 181 | summary>半径数组。</summary> |
| `readonly float[] MaxSpeeds = new float[ChunkCapacity]` | 183 | summary>最大速度数组。</summary> |
| `readonly float[] WanderAngles = new float[ChunkCapacity]` | 185 | summary>游荡角度数组。</summary> |
| `readonly float[] UpdateTimers = new float[ChunkCapacity]` | 187 | summary>LOD 计时器数组。</summary> |
| `readonly MassAgentState[] States = new MassAgentState[ChunkCapacity]` | 190 | summary>状态数组。</summary> |
| `readonly MassBehaviorType[] BehaviorTypes = new MassBehaviorType[ChunkCapacity]` | 192 | summary>行为类型数组。</summary> |
| `readonly MassAgentLod[] Lods = new MassAgentLod[ChunkCapacity]` | 194 | summary>LOD 数组。</summary> |
| `readonly int[] GroupIds = new int[ChunkCapacity]` | 196 | summary>群组 ID 数组。</summary> |
| `readonly int[] CurrentLaneIds = new int[ChunkCapacity]` | 198 | summary>车道 ID 数组。</summary> |
| `readonly int[] PathIndices = new int[ChunkCapacity]` | 200 | summary>路径点索引数组。</summary> |
| `readonly bool[] Active = new bool[ChunkCapacity]` | 203 | summary>槽位活跃标记。</summary> |
| `int ActiveCount` | 206 | summary>块内活跃代理数。</summary> |
| `int ChunkIndex` | 209 | summary>本块所属的块索引（由管理器分配）。</summary> |
| `int Add()` | 212 | summary>分配一个空闲槽位。返回槽位索引，-1 表示块已满。</summary> |
| `void Remove(int slot)` | 227 | summary>释放槽位（标记为不活跃，数据保留以便复用）。</summary> |
| `MassAgent Get(int slot)` | 239 | summary>获取指定槽位的代理视图。</summary> |
| `bool HasFreeSlot` | 242 | summary>是否还有空闲槽位。</summary> |

#### `YamaEngine.AI.MassEntityManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:253`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 群体实体管理器。对齐 UE5 FMassEntityManager： / - 维护代理块列表与“代理ID -> (块索引, 槽位)”映射；

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ActiveCount` | 266 | summary>当前活跃代理数。</summary> |
| `int ChunkCount` | 269 | summary>块总数。</summary> |
| `IReadOnlyList<MassAgentChunk> Chunks` | 272 | summary>所有块（只读视图，供行为处理器遍历）。</summary> |
| `int Capacity` | 275 | summary>最大可容纳代理数（块数 * 容量）。</summary> |
| `void Reserve(int count)` | 278 | summary>预分配若干空块以满足至少 count 个代理容量。</summary> |
| `int Allocate(Vector3 position, float radius = 0.4f, float maxSpeed = 1.4f)` | 291 | summary> |
| `List<int> Allocate(int count, Vector3 center, float spread = 4f)` | 342 | summary>批量分配 count 个代理于指定中心附近。返回代理 ID 列表。</summary> |
| `void Free(int agentId)` | 357 | summary>释放代理，回收槽位与附带数据。</summary> |
| `bool HasAgent(int agentId)` | 370 | summary>代理 ID 是否存在。</summary> |
| `MassAgent GetAgent(int agentId)` | 373 | summary>获取代理视图。不存在返回无效视图。</summary> |
| `void SetAgent(int destId, in MassAgent src)` | 384 | summary> |
| `List<Vector3>? GetPath(int agentId)` | 408 | summary>获取 / 设置 Seek 路径。</summary> |
| `void SetPath(int agentId, List<Vector3>? path)` | 410 | summary>设置 Seek 路径并重置路径点索引。</summary> |
| `List<Vector3>? GetPatrolLoop(int agentId)` | 419 | summary>获取 / 设置 Patrol 循环路径。</summary> |
| `void SetPatrolLoop(int agentId, List<Vector3> loop)` | 422 | summary>设置 Patrol 循环路径。</summary> |
| `void ForEachChunk(Action<MassAgentChunk> callback)` | 428 | summary> |
| `void Clear()` | 437 | summary>清空所有代理与块。</summary> |
| `int GetAgentIdByLocation(MassAgentChunk chunk, int slot)` | 451 | summary> |

#### `YamaEngine.AI.MassBehaviorContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:469`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 行为处理上下文。承载行为处理器所需的各类引用，避免在每个代理上重复传参。 / 对齐 UE5 FMassEntityQueryExecutionContext 的“上下文注入”思路。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MassEntityManager Manager = null!` | 472 | summary>群体实体管理器。</summary> |
| `SpatialHashGrid SpatialHash = null!` | 474 | summary>空间哈希网格（邻居查询）。</summary> |
| `NavigationSystem? Navigation` | 476 | summary>导航系统（寻路主源）。</summary> |
| `ZoneGraphSystem? ZoneGraph` | 478 | summary>ZoneGraph 系统（可选，车道流动）。</summary> |
| `MassCrowdConfig Config = null!` | 480 | summary>全局配置。</summary> |
| `Vector3 FocalPoint` | 482 | summary>LOD 焦点（玩家 / 摄像机位置）。</summary> |
| `float Dt` | 484 | summary>当前帧时间步长。</summary> |

#### `YamaEngine.AI.MassBehaviorBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:492`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 行为基类。对齐 UE5 MassProcessor：每个处理器负责一种行为， / 在 <see cref="ProcessChunk"/> 中遍历整块代理，仅处理 BehaviorType 匹配的条目。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract MassBehaviorType BehaviorType` | 495 | summary>本处理器负责的行为类型。</summary> |
| `abstract void ProcessChunk(MassBehaviorContext ctx, MassAgentChunk chunk, float dt)` | 498 | summary>处理一个块的所有匹配代理。</summary> |
| `static Vector3 SteerTowards(Vector3 currentForward, Vector3 desiredDir, float maxTurnRate, float dt)` | 501 | summary>工具：将朝向转向目标方向（带最大转向角限制），保持 Y 分量归零。</summary> |
| `static Vector3 SteerTowardsStatic(Vector3 currentForward, Vector3 desiredDir, float maxTurnRate, float dt)` | 508 | summary> |

#### `YamaEngine.AI.MassSeekBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:532`
- 继承/泛型尾缀：`: MassBehaviorBase`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 寻路行为：调用 <see cref="NavigationSystem.FindPath"/> 获取路径点，沿路径移动。 / 对齐 UE5 MassMoveTo / MassNavigation 寻路片段。若导航不可用则直线趋向目标。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override MassBehaviorType BehaviorType` | 534 |  |
| `override void ProcessChunk(MassBehaviorContext ctx, MassAgentChunk chunk, float dt)` | 536 |  |

#### `YamaEngine.AI.FleeBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:608`
- 继承/泛型尾缀：`: MassBehaviorBase`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 逃跑行为：远离 ThreatPosition 方向移动，超出安全距离后降速。对齐 UE5 MassFlee 片段。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override MassBehaviorType BehaviorType` | 610 |  |
| `override void ProcessChunk(MassBehaviorContext ctx, MassAgentChunk chunk, float dt)` | 612 |  |

#### `YamaEngine.AI.MassWanderBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:645`
- 继承/泛型尾缀：`: MassBehaviorBase`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 游荡行为：随机改变朝向，漫无目的地移动。对齐 UE5 Mass 的呆滞/漫游片段。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override MassBehaviorType BehaviorType` | 647 |  |
| `override void ProcessChunk(MassBehaviorContext ctx, MassAgentChunk chunk, float dt)` | 649 |  |

#### `YamaEngine.AI.PatrolBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:672`
- 继承/泛型尾缀：`: MassBehaviorBase`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 巡逻行为：沿预设路径点循环往返。对齐 UE5 MassPatrol 片段。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override MassBehaviorType BehaviorType` | 674 |  |
| `override void ProcessChunk(MassBehaviorContext ctx, MassAgentChunk chunk, float dt)` | 676 |  |

#### `YamaEngine.AI.QueueBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:711`
- 继承/泛型尾缀：`: MassBehaviorBase`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 排队行为：检测前方邻居，有人则减速停止，保持间距。对齐 UE5 MassCrowd 的排队 / 跟随片段。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override MassBehaviorType BehaviorType` | 713 |  |
| `override void ProcessChunk(MassBehaviorContext ctx, MassAgentChunk chunk, float dt)` | 715 |  |

#### `YamaEngine.AI.FormationBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:779`
- 继承/泛型尾缀：`: MassBehaviorBase`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 编队行为：朝编队槽位目标移动（目标由 <see cref="MassFormationManager"/> 计算）。 / 对齐 UE5 MassFormation 的成员跟随片段。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override MassBehaviorType BehaviorType` | 781 |  |
| `override void ProcessChunk(MassBehaviorContext ctx, MassAgentChunk chunk, float dt)` | 783 |  |

#### `YamaEngine.AI.OrcaLine`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:823`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / ORCA 半平面： permitted = { v ∈ R² : (v - Point) · Normal ≥ 0 }。 / 对齐 RVO2 的 Line（点 + 方向），此处以法向形式存储便于投影求解。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Point` | 826 | summary>半平面边界上的一点（速度空间，2D=XZ）。</summary> |
| `Vector2 Normal` | 828 | summary>指向许可区域的单位法向。</summary> |

#### `YamaEngine.AI.RVOAvoidance`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:847`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / RVO 互惠速度障碍避障。对齐 UE5 MassAvoidance（基于 RVO2 / ORCA）。 / 实现思路（ORCA，Optimal Reciprocal Collision Avoidance）：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector2 ComputeAvoidanceVelocity(` | 860 | summary> |
| `static Vector2 To2D(Vector3 v)` | 1009 | summary>Vector3(X,Z) -> Vector2(x=X, y=Z)。</summary> |
| `static Vector3 To3D(Vector2 v)` | 1012 | summary>Vector2 -> Vector3(X, 0, Z)。</summary> |

#### `YamaEngine.AI.NeighborInfo`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:1016`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>邻居信息（位置 / 速度 / 半径）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Vector3 Position` | 1019 | summary>邻居位置。</summary> |
| `readonly Vector3 Velocity` | 1021 | summary>邻居速度。</summary> |
| `readonly float Radius` | 1023 | summary>邻居半径。</summary> |
| `NeighborInfo(Vector3 pos, Vector3 vel, float radius)` | 1025 |  |

#### `YamaEngine.AI.MassGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:1040`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 群组：一组共享行为与编队的代理。对齐 UE5 MassCrowd Group 的概念。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GroupId` | 1043 | summary>群组 ID。</summary> |
| `int LeaderAgentId` | 1045 | summary>队长代理 ID（0 = 无队长）。</summary> |
| `MassBehaviorType BehaviorType` | 1047 | summary>群组共同行为。</summary> |
| `MassFormationType Formation = MassFormationType.None` | 1049 | summary>编队形态。</summary> |
| `float Spacing = 1.5f` | 1051 | summary>编队间距（米）。</summary> |
| `List<int> Members = new()` | 1053 | summary>成员代理 ID 列表。</summary> |
| `MassGroup(int groupId)` | 1056 | summary>构造群组。</summary> |

#### `YamaEngine.AI.MassFormationManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:1064`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 编队管理器。对齐 UE5 MassFormation： / - <see cref="ComputeFormationOffset"/> 计算成员相对队长的队形偏移；

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MassFormationManager(MassEntityManager manager)` | 1070 | summary>构造并绑定管理器。</summary> |
| `IReadOnlyCollection<MassGroup> Groups` | 1073 | summary>所有群组（只读）。</summary> |
| `MassGroup CreateGroup(MassBehaviorType behavior, MassFormationType formation)` | 1076 | summary>创建群组。</summary> |
| `MassGroup? GetGroup(int groupId)` | 1085 | summary>获取群组。</summary> |
| `void AddMember(MassGroup group, int agentId)` | 1089 | summary>将代理加入群组（设置 GroupId 与行为）。</summary> |
| `void SetLeader(MassGroup group, int agentId)` | 1101 | summary>设置队长。</summary> |
| `Vector3 ComputeFormationOffset(MassFormationType type, int index, int count, float spacing)` | 1115 | summary> |
| `void UpdateGroups(float dt)` | 1170 | summary> |

#### `YamaEngine.AI.MassCrowdSpawner`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:1212`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 人群生成器。对齐 UE5 MassSpawner： / - <see cref="SpawnAt"/> 在指定中心生成一批代理；

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MassCrowdSpawner(MassEntityManager manager, SpatialHashGrid spatial)` | 1218 | summary>构造生成器。</summary> |
| `List<int> SpawnAt(Vector3 center, int count, MassAgentState state = MassAgentState.Active, float radius = 5f)` | 1231 | summary> |
| `List<int> SpawnOnLane(int laneId, int count)` | 1257 | summary> |
| `void Despawn(int agentId)` | 1287 | summary>销毁代理（先标记 Dying，由生命周期回收，或立即 Free）。</summary> |
| `bool DensityExceeds(Vector3 center, float radius, int maxCount)` | 1295 | summary>区域内密度是否超限。</summary> |

#### `YamaEngine.AI.MassCrowdLifecycle`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:1324`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 生命周期管理器。对齐 UE5 MassLOD + MassSpawner 生命周期： / - 按到焦点（玩家 / 摄像机）距离切换 LOD，远距离降频或冻结；

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MassCrowdLifecycle(MassEntityManager manager, MassCrowdSpawner spawner)` | 1330 | summary>构造生命周期管理器。</summary> |
| `void Update(float dt, Vector3 focalPoint, MassCrowdConfig config)` | 1339 | summary> |
| `bool ShouldUpdateThisFrame(MassAgent agent, MassCrowdConfig config)` | 1387 | summary> |
| `void RespawnAround(Vector3 center, int targetCount, float radius)` | 1402 | summary>重生一批代理到指定中心（用于人口维持）。</summary> |

#### `YamaEngine.AI.MassCrowdComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:1418`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / ECS 组件：将主 ECS 实体与一个 MassAgent 关联。 / 引擎约束要求组件为 struct : IComponent。对齐 UE5 中 UMassAgentComponent 的桥接角色。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MassAgentId` | 1421 | summary>关联的 Mass 代理 ID（0 = 未关联）。</summary> |
| `bool IsValid` | 1424 | summary>是否已关联代理。</summary> |

#### `YamaEngine.AI.MassCrowdConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:1430`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 全局配置。对齐 UE5 MassCrowd 的各项调参。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxAgents = 20000` | 1433 | summary>最大代理数（软上限）。</summary> |
| `bool EnableAvoidance = true` | 1437 | summary>是否启用 RVO 避障。</summary> |
| `float AvoidanceTimeHorizon = 1.5f` | 1439 | summary>避障时间步幅 τ（秒）。</summary> |
| `float NeighborQueryRadius = 3f` | 1441 | summary>邻居查询半径。</summary> |
| `int MaxNeighbors = 16` | 1443 | summary>每代理最大邻居数。</summary> |
| `float SpatialCellSize = 4f` | 1445 | summary>空间哈希格子大小。</summary> |
| `float LodNearDistance = 40f` | 1449 | summary>近景距离阈值。</summary> |
| `float LodMidDistance = 120f` | 1451 | summary>中景距离阈值。</summary> |
| `float LodNearUpdateInterval = 1f` | 1453 | summary>近景更新间隔（帧）。</summary> |
| `float LodMidUpdateInterval = 4f` | 1455 | summary>中景更新间隔（帧）。</summary> |
| `float LodFarUpdateInterval = 16f` | 1457 | summary>远景更新间隔（帧）。</summary> |
| `float FixedFrameDt = 1f / 30f` | 1459 | summary>用于 LOD 计时的固定帧步长（秒）。</summary> |
| `float MaxTurnRate = 8f` | 1463 | summary>最大转向速率（弧度/秒）。</summary> |
| `float WanderRate = 2f` | 1465 | summary>游荡方向变化率。</summary> |
| `float WanderSpeedFactor = 0.6f` | 1467 | summary>游荡速度系数。</summary> |
| `float FleeSafeDistance = 20f` | 1469 | summary>逃跑安全距离。</summary> |
| `float QueueStopDistance = 1.2f` | 1471 | summary>排队停止距离。</summary> |
| `float DefaultAgentRadius = 0.4f` | 1475 | summary>默认代理半径。</summary> |
| `float DefaultMaxSpeed = 1.4f` | 1477 | summary>默认最大速度。</summary> |
| `bool SyncToECS = true` | 1481 | summary>是否将 MassAgent 位姿回写到主 ECS 实体的 TransformComponent。</summary> |

#### `YamaEngine.AI.MassCrowdSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:1490`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / Mass Crowd 系统。实现 ECS 的 <see cref="ISystem"/>，对齐 UE5 MassCrowd 系统主循环： / 每帧流水线：空间哈希更新 → 按块执行行为 → RVO 避障 → 积分位置 → 编队更新 → LOD/生命周期 → ECS 回写。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1493 | summary>系统名称。</summary> |
| `static MassCrowdSystem? Active` | 1496 | summary>全局活跃实例（供游戏逻辑访问）。</summary> |
| `MassEntityManager EntityManager` | 1499 | summary>群体实体管理器。</summary> |
| `SpatialHashGrid SpatialHash` | 1502 | summary>空间哈希网格。</summary> |
| `MassFormationManager FormationManager` | 1505 | summary>编队管理器。</summary> |
| `MassCrowdSpawner Spawner` | 1508 | summary>人群生成器。</summary> |
| `MassCrowdLifecycle Lifecycle` | 1511 | summary>生命周期管理器。</summary> |
| `MassCrowdConfig Config` | 1514 | summary>全局配置。</summary> |
| `NavigationSystem? Navigation` | 1517 | summary>绑定的导航系统（寻路主源）。</summary> |
| `ZoneGraphSystem? ZoneGraph` | 1520 | summary>绑定的 ZoneGraph 系统（可选）。</summary> |
| `Vector3 FocalPoint` | 1523 | summary>LOD 焦点（玩家 / 摄像机位置），由外部每帧设置。</summary> |
| `MassCrowdSystem()` | 1531 | summary>构造系统并设为 Active。</summary> |
| `void BindNavigation(NavigationSystem nav)` | 1551 | summary>绑定导航系统。</summary> |
| `void BindZoneGraph(ZoneGraphSystem zg)` | 1554 | summary>绑定 ZoneGraph 系统。</summary> |
| `void SetFocalPoint(Vector3 p)` | 1557 | summary>设置 LOD 焦点。</summary> |
| `int BindEntity(EntityComponentSystem ecs, int entityId, Vector3 pos)` | 1560 | summary>为 ECS 实体关联一个新建的 Mass 代理，挂载 MassCrowdComponent。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 1572 | summary> |

#### `YamaEngine.AI.MassEntityManagerExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:1719`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / MassEntityManager 的扩展方法：通过 (块, 槽) 反查代理 ID。 / 维护一份 (chunkIdx,slot)->id 的反向索引，避免每代理持有自身 ID（保持 SOA 纯净）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void RegisterLocation(this MassEntityManager mgr, int chunkIdx, int slot, int agentId)` | 1725 | summary>登记代理 ID 与位置的映射（由 Allocate 内部调用本扩展维护）。</summary> |
| `static int GetAgentIdByLocation(this MassEntityManager mgr, MassAgentChunk chunk, int slot)` | 1731 | summary>按 (块, 槽) 反查代理 ID。</summary> |
| `static void UnregisterLocation(this MassEntityManager mgr, int chunkIdx, int slot)` | 1738 | summary>清除位置映射（Free 时调用）。</summary> |
| `static void Rebuild(this SpatialHashGrid grid, MassEntityManager manager)` | 1746 | summary>重建空间哈希网格：将所有活跃代理按半径包围盒插入。</summary> |
| `static List<int> QueryRadius(this SpatialHashGrid grid, Vector3 center, float radius)` | 1766 | summary>以中心点 + 半径查询网格内的候选代理（调用方需按精确距离再过滤）。</summary> |

#### `YamaEngine.AI.MassBehaviorBaseStatic`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:1781`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 行为基类的静态转向工具门面（供系统积分阶段复用）。 / 转发至 <see cref="MassBehaviorBase.SteerTowardsStatic"/>。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 SteerTowards(Vector3 currentForward, Vector3 desiredDir, float maxTurnRate, float dt)` | 1784 | summary>将朝向转向目标方向（带最大转向角限制），保持 Y 分量归零。</summary> |

#### `YamaEngine.AI.RandomShared`

- 类别：`internal static class`
- 声明位置：`YamaEngine/AI/MassCrowdSystem.cs:1791`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 共享线程安全随机数源（简化版，单线程使用）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float NextSingle()` | 1795 | summary>下一个 [0,1) 单精度浮点。</summary> |

### 源文件 `YamaEngine/AI/NavMeshBaker.cs`

该文件 1279 行；下列 12 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Modeling`

#### `YamaEngine.AI.RegionPartitioning`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/NavMeshBaker.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 区域分区算法类型。对应 Recast 的三种区域分割策略。 / /summary>

#### `YamaEngine.AI.NavMeshBakeConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBaker.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / NavMesh 烘焙配置。覆盖 Recast rcConfig 的主要字段。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CellSize = 0.3f` | 47 | summary>体素单元格在 XZ 平面的边长（世界单位）。</summary> |
| `float CellHeight = 0.2f` | 49 | summary>体素单元格在 Y 轴的高度（世界单位）。</summary> |
| `float AgentHeight = 2.0f` | 53 | summary>Agent 高度（用于过滤净空不足的区域）。</summary> |
| `float AgentRadius = 0.5f` | 55 | summary>Agent 半径（用于膨胀可通行区域）。</summary> |
| `float AgentMaxClimb = 0.9f` | 57 | summary>Agent 最大攀爬高度。</summary> |
| `float AgentMaxSlope = 45.0f` | 59 | summary>Agent 最大可行走坡度（度）。</summary> |
| `int RegionMinArea = 8` | 63 | summary>区域最小面积（体素格子数）。小于此面积的区域被合并。</summary> |
| `int RegionMergeArea = 20` | 65 | summary>区域合并面积阈值（体素格子数）。</summary> |
| `float EdgeMaxLen = 12.0f` | 69 | summary>轮廓边最大长度。超过此长度的边会被分割。</summary> |
| `float EdgeMaxError = 1.3f` | 71 | summary>轮廓简化最大误差。</summary> |
| `int VertsPerPoly = 6` | 75 | summary>每个多边形最大顶点数。</summary> |
| `float DetailSampleDist = 6.0f` | 79 | summary>细节网格采样距离。</summary> |
| `float DetailSampleMaxError = 1.0f` | 81 | summary>细节网格最大采样误差。</summary> |
| `RegionPartitioning Partitioning = RegionPartitioning.Watershed` | 85 | summary>区域分区算法。</summary> |
| `float TileSize = 0.0f` | 89 | summary>Tile 大小（世界单位）。0 表示整个网格为单个 Tile。</summary> |

#### `YamaEngine.AI.VoxelSpan`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBaker.cs:100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 体素跨度（Span）。表示一列中从 yMin 到 yMax 的实体柱。 / 使用链表组织同一 (x,z) 列中的多个 span。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint YMin` | 102 |  |
| `uint YMax` | 103 |  |
| `bool Walkable` | 104 |  |
| `byte Area` | 105 |  |
| `VoxelSpan? Next` | 106 |  |
| `int MaxY` | 109 | summary>顶部高度别名（整型形式，供 NavMeshGenerator 使用）。</summary> |
| `int MinY` | 111 | summary>底部高度别名（整型形式，供 NavMeshGenerator 使用）。</summary> |
| `VoxelSpan(uint yMin, uint yMax, bool walkable = false, byte area = 0)` | 113 |  |
| `VoxelSpan(int minY, int maxY, byte area)` | 123 | summary>整型构造重载，供 NavMeshGenerator 的 Heightfield 使用。</summary> |

#### `YamaEngine.AI.VoxelHeightfield`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBaker.cs:137`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 体素高度场。将三角网格体素化为规则网格的 span 集合。 / 对应 Recast 的 rcHeightfield。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 139 |  |
| `int Height` | 140 |  |
| `Vector3 BoundsMin` | 141 |  |
| `Vector3 BoundsMax` | 142 |  |
| `float CellSize` | 143 |  |
| `float CellHeight` | 144 |  |
| `VoxelSpan?[] Spans` | 145 |  |
| `VoxelHeightfield(int width, int height, Vector3 bmin, Vector3 bmax, float cellSize, float cellHeight)` | 147 |  |
| `VoxelSpan? GetColumn(int x, int z)` | 159 | summary>获取 (x,z) 列的 span 链表头。</summary> |
| `void AddSpan(int x, int z, float yMinF, float yMaxF, bool walkable, float areaNormal = 0)` | 166 | summary>向 (x,z) 列添加一个 span，按 Y 排序插入。</summary> |
| `int SpanCount` | 204 | summary>统计 span 总数。</summary> |

#### `YamaEngine.AI.BakerCompactSpan`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/NavMeshBaker.cs:226`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 紧凑 span。去除冗余数据后的轻量 span，用于区域生成。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ushort Y` | 228 |  |
| `ushort Height` | 229 |  |
| `int Con0, Con1, Con2, Con3; // 邻接列 index (-1=无)` | 230 |  |

#### `YamaEngine.AI.BakerCompactHeightfield`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBaker.cs:237`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 紧凑高度场。从 VoxelHeightfield 构建，仅保留可行走 span。 / 对应 Recast 的 rcBakerCompactHeightfield。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 239 |  |
| `int Height` | 240 |  |
| `int SpanCount` | 241 |  |
| `int MaxSpansPerColumn` | 242 |  |
| `Vector3 BoundsMin` | 243 |  |
| `Vector3 BoundsMax` | 244 |  |
| `float CellSize` | 245 |  |
| `float CellHeight` | 246 |  |
| `int[] CellCounts; // 每列 span 数` | 247 |  |
| `int[] CellStarts; // 每列起始 index` | 248 |  |
| `BakerCompactSpan[] Spans` | 249 |  |
| `byte[] Areas` | 250 |  |
| `BakerCompactHeightfield(int width, int height, Vector3 bmin, Vector3 bmax, float cs, float ch)` | 252 |  |
| `int GetSpanIndex(int x, int z, int i)` | 265 | summary>获取 (x,z) 列中第 i 个 span 的全局 index。</summary> |

#### `YamaEngine.AI.VoxelizationStage`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBaker.cs:279`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 体素化阶段。将三角网格光栅化为体素高度场。 / 对应 Recast 的 rcCreateHeightfield + rcRasterizeTriangles。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VoxelizationStage(NavMeshBakeConfig config)` | 283 |  |
| `VoxelHeightfield Build(EditableMesh mesh)` | 291 | summary> |
| `BakerCompactHeightfield BuildBakerCompactHeightfield(VoxelHeightfield hf)` | 484 | summary> |

#### `YamaEngine.AI.ContourVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/NavMeshBaker.cs:606`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 轮廓顶点。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int X, Y, Z` | 608 |  |
| `int RegionId` | 609 |  |

#### `YamaEngine.AI.BakerContour`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBaker.cs:615`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 区域边界轮廓。由同一区域的边界 span 组成。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<ContourVertex> Vertices = new()` | 617 |  |
| `int RegionId` | 618 |  |

#### `YamaEngine.AI.BakedNavMeshData`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBaker.cs:632`
- 继承/泛型尾缀：`: NavMeshData`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 烘焙后的 NavMesh 数据。继承 NavMeshData，可直接被 NavigationSystem 使用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NavMeshBakeConfig? Config` | 635 | summary>烘焙配置快照。</summary> |
| `Vector3 SourceBoundsMin` | 637 | summary>原始包围盒。</summary> |
| `Vector3 SourceBoundsMax` | 638 |  |
| `readonly List<Vector3> PolyVertices = new()` | 640 | summary>多边形顶点列表（世界坐标）。</summary> |
| `int SourceTriangleCount` | 642 | summary>总三角形数。</summary> |
| `int VoxelSpanCount` | 644 | summary>体素 span 总数。</summary> |
| `long BakeTimeMs` | 646 | summary>烘焙耗时（ms）。</summary> |

#### `YamaEngine.AI.NavMeshBaker`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBaker.cs:656`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / NavMesh 烘焙器。编排完整的 Recast 烘焙管线。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NavMeshBaker(NavMeshBakeConfig? config = null)` | 660 |  |
| `BakedNavMeshData Bake(EditableMesh mesh)` | 668 | summary> |

#### `YamaEngine.AI.NullableExtensions`

- 类别：`internal static class`
- 声明位置：`YamaEngine/AI/NavMeshBaker.cs:1273`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Let<T>(this T value, Action<T> action) where T : class` | 1275 |  |

### 源文件 `YamaEngine/AI/NavMeshBakingReal.cs`

该文件 2243 行；下列 16 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Numerics`, `System.Text`

#### `YamaEngine.AI.RcMath`

- 类别：`internal static class`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float RC_PI = 3.14159265358979f` | 32 |  |
| `const float RC_SQRPI = 1.77245385090552f` | 33 |  |
| `const float RC_EPSILON = 1e-6f` | 34 |  |
| `const float RC_RADEG = 180.0f / RC_PI` | 35 |  |
| `const float RC_DEGRAD = RC_PI / 180.0f` | 36 |  |
| `const int RC_UNSET_HEIGHT = 0xffff` | 37 |  |
| `const int RC_NULL_AREA = 0` | 38 |  |
| `static float Sqrt(float v)` | 40 |  |
| `static float Floor(float v)` | 41 |  |
| `static float Ceil(float v)` | 42 |  |
| `static float Abs(float v)` | 43 |  |
| `static float Min(float a, float b)` | 44 |  |
| `static float Max(float a, float b)` | 45 |  |
| `static int Clamp(int v, int lo, int hi)` | 46 |  |
| `static float Clamp(float v, float lo, float hi)` | 47 |  |
| `static float Lerp(float a, float b, float t)` | 48 |  |
| `static bool PointInTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)` | 51 | summary>点在三角形内的重心坐标检测</summary> |
| `static float TriArea2D(float ax, float ay, float bx, float by, float cx, float cy)` | 62 | summary>三角形面积</summary> |
| `static float ClosestPtPointSegment(Vector2 p, Vector2 a, Vector2 b, out Vector2 closest)` | 68 | summary>2D线段最近点</summary> |
| `static float Cross2D(Vector2 a, Vector2 b)` | 83 | summary>向量叉积(z分量)</summary> |
| `static float Dot2D(Vector2 a, Vector2 b)` | 86 | summary>向量点积</summary> |

#### `YamaEngine.AI.RcContext`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:93`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EnableLog` | 95 |  |
| `StringBuilder LogBuilder` | 96 |  |
| `Stopwatch Timer` | 97 |  |
| `Dictionary<string, long> StageTimings` | 98 |  |
| `int Progress` | 99 |  |
| `void Log(RcLogLevel level, string message)` | 101 |  |
| `void StartTimer(string stage)` | 114 |  |
| `void StopTimer(string stage)` | 119 |  |
| `void ReportProgress(int p)` | 129 |  |
| `string GetFullLog()` | 134 |  |

#### `YamaEngine.AI.RcLogLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:137`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`

#### `YamaEngine.AI.NavMeshGeometry`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> Vertices` | 151 |  |
| `List<int> Triangles` | 152 |  |
| `List<Vector3> Normals` | 153 |  |
| `Vector3 BMin` | 156 | summary>世界AABB包围盒</summary> |
| `Vector3 BMax` | 157 |  |
| `NavMeshGeometry()` | 159 |  |
| `NavMeshGeometry(List<Vector3> verts, List<int> tris)` | 161 |  |
| `void ComputeNormals()` | 170 | summary>计算每个面的法线</summary> |
| `void ComputeBounds()` | 186 | summary>计算世界空间包围盒</summary> |
| `int TriangleCount` | 197 |  |

#### `YamaEngine.AI.VoxelizationConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:204`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CellSize = 0.3f;           // XZ平面的体素边长` | 207 |  |
| `float CellHeight = 0.2f;          // Y轴的体素高度` | 208 |  |
| `float WalkableClimb = 0.9f;      // 代理最大可攀爬高度` | 211 |  |
| `float WalkableRadius = 0.6f;     // 代理半径 (用于侵蚀)` | 212 |  |
| `float WalkableHeight = 2.0f;     // 代理高度` | 213 |  |
| `float MaxEdgeLen = 12.0f;        // 轮廓最大边长` | 216 |  |
| `float MaxSimplificationError = 1.3f; // 最大简化误差` | 217 |  |
| `float MinRegionArea = 8.0f;      // 最小区域面积` | 218 |  |
| `float MergeRegionArea = 20.0f;   // 合并区域面积阈值` | 219 |  |
| `int MaxVertsPerPoly = 6;          // 每个多边形最大顶点数` | 220 |  |
| `float DetailSampleDist = 6.0f;   // 细节采样距离` | 223 |  |
| `float DetailSampleMaxError = 1.0f; // 细节采样最大误差` | 224 |  |
| `Vector3 BMin = new Vector3(-500, -500, -500)` | 227 | summary>世界空间包围盒</summary> |
| `Vector3 BMax = new Vector3(500, 500, 500)` | 228 |  |

#### `YamaEngine.AI.RcHeightfield`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:239`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 稀疏体素高度场（本烘焙管线专用）。每列用链表（SpansList 存列头索引）组织 Span， / Span 记录 [YMin, YMax) 的可行走区间。对应 Recast 的 rcHeightfield。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 242 | summary>X 方向的体素列数。</summary> |
| `int Height` | 244 | summary>Z 方向的体素列数。</summary> |
| `int[] SpansList` | 246 | summary>每列首个 Span 在 Spans 列表中的索引（-1 表示该列为空）。</summary> |
| `List<Span> Spans = new List<Span>()` | 248 | summary>所有 Span 的扁平存储（LinkedList 缓冲）。</summary> |
| `float CellSize` | 250 | summary>单元格大小（XZ 平面，世界单位）。</summary> |
| `float CellHeight` | 252 | summary>单元格高度（Y 轴，世界单位）。</summary> |
| `Vector3 BMin` | 254 | summary>包围盒最小值。</summary> |
| `Vector3 BMax` | 256 | summary>包围盒最大值。</summary> |
| `int WalkableClimbVoxels` | 258 | summary>最大可攀爬台阶（体素数）。</summary> |
| `RcHeightfield(int width, int height, float cellSize, float cellHeight,` | 261 | summary>创建体素高度场。</summary> |
| `int Index(int x, int z)` | 275 | summary>计算列 (x,z) 对应的扁平索引。</summary> |

#### `YamaEngine.AI.Span`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:279`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>高度场Span - 表示某一列中的可行走高度区间</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int YMin;         // 底部体素Y` | 281 |  |
| `int YMax;         // 顶部体素Y (不含)` | 282 |  |
| `int Area;         // 区域ID (RC_NULL_AREA = 不可行走)` | 283 |  |
| `int Next;         // 同列中下一个Span的索引, -1=末尾` | 284 |  |
| `int Height` | 286 |  |
| `Span Clone()` | 288 |  |

#### `YamaEngine.AI.RcCompactHeightfield`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:302`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 紧凑高度场（本烘焙管线专用）。仅保留可行走 Span，按列组织为 Cells， / 并维护连通/距离/区域信息。对应 Recast 的 rcCompactHeightfield。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 305 | summary>X 方向的体素列数。</summary> |
| `int Height` | 307 | summary>Z 方向的体素列数。</summary> |
| `List<CompactCell> Cells = new List<CompactCell>()` | 309 | summary>每列单元格信息（起点索引 + 数量）。</summary> |
| `List<CompactSpan> Spans = new List<CompactSpan>()` | 311 | summary>所有紧凑跨度的扁平存储。</summary> |
| `List<int> Area = new List<int>()` | 313 | summary>每个跨度对应的区域/面积标记。</summary> |
| `List<int> Dist = new List<int>()` | 315 | summary>每个跨度对应的距离场值。</summary> |
| `int SpanCount` | 317 | summary>已填充的跨度数量。</summary> |
| `int MaxRegions` | 319 | summary>最大区域数量。</summary> |
| `float CellSize` | 321 | summary>单元格大小（XZ 平面，世界单位）。</summary> |
| `float CellHeight` | 323 | summary>单元格高度（Y 轴，世界单位）。</summary> |
| `Vector3 BMin` | 325 | summary>包围盒最小值。</summary> |
| `Vector3 BMax` | 327 | summary>包围盒最大值。</summary> |
| `int WalkableClimbVoxels` | 329 | summary>最大可攀爬台阶（体素数）。</summary> |
| `int Index(int x, int z)` | 332 | summary>计算列 (x,z) 对应的扁平索引。</summary> |

#### `YamaEngine.AI.CompactCell`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:336`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>紧凑单元 - 一列中紧凑跨度的起始信息</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index;  // 该列中第一个CompactSpan在Spans列表中的索引` | 338 |  |
| `int Count;  // 该列中的CompactSpan数量` | 339 |  |

#### `YamaEngine.AI.CompactSpan`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:343`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>紧凑跨度 - 合并后的高度区间与连接</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Y;          // 底部Y (合并后)` | 345 |  |
| `int Reg;        // 区域ID` | 346 |  |
| `const int MaxConnections = 4` | 347 |  |
| `int Conn0;      // 方向0 (北) 的邻居span索引, -1=无连接` | 348 |  |
| `int Conn1;      // 方向1 (东)` | 349 |  |
| `int Conn2;      // 方向2 (南)` | 350 |  |
| `int Conn3;      // 方向3 (西)` | 351 |  |
| `int Bottom` | 355 | summary>底部高度(整型)。</summary> |
| `int Top` | 357 | summary>顶部高度(整型)。</summary> |
| `ushort BottomY` | 359 | summary>底部高度别名。</summary> |
| `byte Region` | 361 | summary>区域ID(字节)。</summary> |
| `int RegionId` | 363 | summary>区域ID(整型，AdvancedNavigationSystem 使用)。</summary> |
| `byte Area` | 365 | summary>面积/类型标记。</summary> |
| `ushort Dist0` | 367 | summary>距离场值。</summary> |
| `ushort Con0` | 369 | summary>四个方向邻居 span 索引 (0xFFFF 表示无连接)。</summary> |
| `ushort Con1` | 371 | summary>四个方向邻居 span 索引。</summary> |
| `ushort Con2` | 373 | summary>四个方向邻居 span 索引。</summary> |
| `ushort Con3` | 375 | summary>四个方向邻居 span 索引。</summary> |
| `int[] Con = new int[MaxConnections]` | 377 | summary>邻居连接数组 (AdvancedNavigationSystem 使用)。</summary> |
| `int GetConnection(int dir)` | 379 |  |
| `void SetConnection(int dir, int value)` | 391 |  |

#### `YamaEngine.AI.ContourSet`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:407`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Contour> Contours = new List<Contour>()` | 409 |  |
| `int NConts` | 410 |  |
| `Vector3 BMin` | 411 |  |
| `Vector3 BMax` | 412 |  |
| `float CellSize` | 413 |  |
| `float CellHeight` | 414 |  |

#### `YamaEngine.AI.Contour`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:417`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Reg;              // 区域ID` | 419 |  |
| `int Area;             // 区域类型` | 420 |  |
| `List<int> Verts;      // 轮廓顶点 (x,y为体素坐标(4倍), z为高度索引)` | 421 |  |
| `List<int> Npoly;      // 每条轮廓线的顶点数` | 422 |  |
| `int Nverts;           // 总顶点数` | 423 |  |
| `bool Hole;            // 是否是洞` | 424 |  |
| `int RegionId` | 428 | summary>区域ID（整型，AdvancedNavigationSystem 使用）。</summary> |
| `List<Vector3> Points = new List<Vector3>()` | 430 | summary>轮廓点列（世界坐标，AdvancedNavigationSystem 使用）。</summary> |
| `List<Vector3> Vertices = new List<Vector3>()` | 432 | summary>轮廓顶点（世界坐标，NavMeshGenerator 使用）。</summary> |
| `byte Region` | 434 | summary>区域ID（字节，NavMeshGenerator 使用）。</summary> |

#### `YamaEngine.AI.PolyMesh`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:437`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<int> Verts = new List<int>();        // 顶点 (每个顶点x,y=体素坐标, z=高度)` | 439 |  |
| `List<int> Polys = new List<int>();        // 多边形定义` | 440 |  |
| `List<int> Flags = new List<int>();        // 多边形标志` | 441 |  |
| `List<int> Areas = new List<int>();        // 多边形区域` | 442 |  |
| `int Nvp;           // 每个多边形的最大顶点数` | 443 |  |
| `int Npolys;        // 多边形数量` | 444 |  |
| `int Nverts;        // 顶点数量 (3倍, 因为每个顶点3个分量)` | 445 |  |
| `int MaxPolys` | 446 |  |
| `int MaxVerts` | 447 |  |
| `Vector3 BMin` | 448 |  |
| `Vector3 BMax` | 449 |  |
| `float CellSize` | 450 |  |
| `float CellHeight` | 451 |  |
| `int WalkableClimbVoxels` | 452 |  |

#### `YamaEngine.AI.PolyMeshDetail`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:455`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<float> Verts = new List<float>();    // 细节顶点 (x,y,z 世界坐标)` | 457 |  |
| `List<int> Tris = new List<int>();         // 细节三角形 (3个顶点索引)` | 458 |  |
| `List<int> Meshes = new List<int>();       // 每个多边形对应的细节信息: [vStart, tStart, nTris, nVerts]` | 459 |  |
| `int Nverts` | 460 |  |
| `int Ntris` | 461 |  |
| `int Nmeshes` | 462 |  |

#### `YamaEngine.AI.NavMeshBakerReal`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:469`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NavMeshBakerReal()` | 473 |  |
| `NavMeshBakerReal(RcContext ctx)` | 478 |  |
| `NavMeshBakeResult Bake(NavMeshGeometry geometry, VoxelizationConfig config)` | 490 | summary> |
| `RcHeightfield CreateHeightfield(VoxelizationConfig config, NavMeshGeometry geom)` | 554 | summary> |
| `void FilterLowHangingSpans(RcHeightfield hf)` | 758 | summary> |
| `void FilterLedgeSpans(RcHeightfield hf, VoxelizationConfig config)` | 803 | summary> |
| `void FilterWalkableLowHeightSpans(RcHeightfield hf, VoxelizationConfig config)` | 880 | summary> |
| `RcCompactHeightfield BuildCompactHeightfield(VoxelizationConfig config, RcHeightfield hf)` | 902 | summary> |
| `void ErodeWalkableArea(VoxelizationConfig config, RcCompactHeightfield chf)` | 1074 | summary> |
| `void BuildDistanceField(RcCompactHeightfield chf)` | 1190 | summary> |
| `void BuildRegions(VoxelizationConfig config, RcCompactHeightfield chf)` | 1251 | summary> |
| `ContourSet BuildContours(VoxelizationConfig config, RcCompactHeightfield chf,` | 1413 | summary> |
| `PolyMesh BuildPolyMesh(VoxelizationConfig config, List<int> verts, List<int> polys, int nconts)` | 1710 | summary> |
| `PolyMeshDetail BuildPolyMeshDetail(VoxelizationConfig config, PolyMesh mesh,` | 2035 | summary> |

#### `YamaEngine.AI.NavMeshBakeResult`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshBakingReal.cs:2227`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RcHeightfield RcHeightfield` | 2229 |  |
| `RcCompactHeightfield RcCompactHeightfield` | 2230 |  |
| `ContourSet ContourSet` | 2231 |  |
| `PolyMesh PolyMesh` | 2232 |  |
| `PolyMeshDetail PolyMeshDetail` | 2233 |  |
| `string BuildLog` | 2234 |  |
| `Dictionary<string, long> StageTimings` | 2235 |  |
| `void SetLogAndTimings(RcContext ctx)` | 2237 |  |

### 源文件 `YamaEngine/AI/NavMeshGenerator.cs`

该文件 1715 行；下列 8 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.AI.NavMeshBuildSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/NavMeshGenerator.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / NavMesh 烘焙参数。跟 Recast 的 rcConfig 一一对应。 / 改任何一个值都得重新烘焙，所以别在运行时乱动。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float VoxelSize = 0.2f` | 32 | summary>体素在 XZ 平面上的边长(米)。越小越精细越慢，0.1~0.5 常用。</summary> |
| `float VoxelHeight = 0.2f` | 34 | summary>体素高度(米)。一般跟 VoxelSize 一样，悬崖检测靠它。</summary> |
| `float AgentRadius = 0.5f` | 36 | summary>代理半径(米)。会往内缩这么多，避免卡墙。</summary> |
| `float AgentHeight = 1.8f` | 38 | summary>代理高度(米)。低于这个高度的洞钻不过去。</summary> |
| `float AgentMaxStep = 0.3f` | 40 | summary>最大可攀登步高(米)。台阶比这高就过不去。</summary> |
| `float AgentMaxSlope = 45f` | 42 | summary>最大可行走坡度(度)。超过这个角度的面会被标记成不可走。</summary> |
| `int RegionMinArea = 8` | 44 | summary>区域生成时每个区域的最小体素数。太小会被合并掉，去噪用。</summary> |
| `float ContourMaxError = 1.2f` | 46 | summary>合并轮廓时允许的最大误差(米)。越大越简化越失真。</summary> |
| `int MaxVertsPerPoly = 6` | 48 | summary>合并后多边形最大顶点数。Detour 限制 6，别改。</summary> |
| `int RegionPartitioning = 0; // 0=watershed,1=monotone,2=layer` | 50 | summary>体素化的 Y 轴向下采样率。1=全分辨率，2=砍一半加速。</summary> |
| `bool BuildDetailMesh = true` | 52 | summary>是否生成细节网格(用于高度采样)。地面有起伏的话建议开。</summary> |
| `float DetailSampleDist = 6f` | 54 | summary>细节网格采样距离(米)。</summary> |
| `float DetailSampleMaxError = 0.1f` | 56 | summary>细节网格最大误差(米)。</summary> |
| `void CalcVoxelCounts(Vector3 min, Vector3 max, out int w, out int h, out int d)` | 59 | summary>把世界尺寸换算成体素数量。注意要向上取整别截断。</summary> |

#### `YamaEngine.AI.NavMeshBuildGeometry`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/NavMeshGenerator.cs:68`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>输入的几何体。可以是墙、地板、障碍，用 area 区分。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[] Vertices` | 70 |  |
| `int[] Triangles` | 71 |  |
| `byte[] TriangleAreas` | 73 | summary>每个三角形对应的区域 id，决定行走花费。</summary> |

#### `YamaEngine.AI.Heightfield`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/NavMeshGenerator.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 稀疏体素高度场。只存非空列，内存友好。 / 网格大小 width * depth，每格存一个 span 链表头。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 91 |  |
| `int Height` | 92 |  |
| `int Depth` | 93 |  |
| `Vector3 BoundsMin` | 94 |  |
| `Vector3 BoundsMax` | 95 |  |
| `float CellSize` | 96 |  |
| `float CellHeight` | 97 |  |
| `VoxelSpan?[] Spans` | 99 | summary>width * depth 个 span 头，null 表示该列空。</summary> |
| `float[] SurfaceHeights` | 103 | summary>每列表面高度（世界坐标，AdvancedNavigationSystem 使用）。</summary> |
| `bool[] SurfaceWalkable` | 105 | summary>每列是否可行走（AdvancedNavigationSystem 使用）。</summary> |
| `Heightfield(int w, int h, int d, Vector3 min, Vector3 max, float cs, float ch)` | 107 |  |
| `Heightfield(int width, int height)` | 118 | summary>创建表面高度场（AdvancedNavigationSystem 使用，仅读写表面高度）。</summary> |
| `int Index(int x, int z)` | 132 |  |
| `void AddSpan(int x, int z, float height, bool walkable)` | 135 | summary>记录某列 (x,z) 的表面高度与可行走标记（AdvancedNavigationSystem 使用）。</summary> |
| `bool IsWalkable(int x, int z)` | 144 | summary>该列 (x,z) 是否可行走。</summary> |
| `float GetHeight(int x, int z)` | 151 | summary>该列 (x,z) 的表面高度（世界坐标）。</summary> |
| `void AddSpan(int x, int z, int minY, int maxY, byte area)` | 158 | summary>给指定列加一个 span，自动合并重叠部分。</summary> |
| `VoxelSpan? GetSpan(int x, int z)` | 172 |  |
| `bool InBounds(int x, int z)` | 174 |  |

#### `YamaEngine.AI.PolyVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/NavMeshGenerator.cs:195`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>简化后的多边形顶点(世界坐标)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 197 |  |
| `byte Region` | 198 |  |

#### `YamaEngine.AI.NavDetailTriangle`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/NavMeshGenerator.cs:204`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>细节网格三角形（用于多边形内部精确高度采样）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int V0, V1, V2` | 207 | summary>三个顶点索引（指向 DetailVertices）。</summary> |

#### `YamaEngine.AI.GeneratedNavMesh`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/NavMeshGenerator.cs:211`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>最终 NavMesh 数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[] Vertices` | 213 |  |
| `NavPoly[] Polygons` | 214 |  |
| `Vector3 BoundsMin` | 215 |  |
| `Vector3 BoundsMax` | 216 |  |
| `int TileX, TileZ` | 217 |  |
| `float CellSize, CellHeight` | 218 |  |
| `Dictionary<byte, float> AreaCosts = new()` | 219 |  |
| `Dictionary<long, List<int>> SpatialHash = new()` | 222 | summary>空间哈希加速点查询。key = tileIndex。</summary> |
| `int HashGridSize = 16` | 223 |  |
| `Vector3[] DetailVertices = Array.Empty<Vector3>()` | 226 | summary>细节网格顶点（世界坐标，含多边形边缘与内部采样点）。</summary> |
| `NavDetailTriangle[] DetailTriangles = Array.Empty<NavDetailTriangle>()` | 228 | summary>细节网格三角形（用于精确高度插值）。</summary> |
| `Dictionary<int, (int Start, int Count)> DetailMeshRanges = new()` | 230 | summary>细节网格空间哈希：多边形索引 → 该多边形对应的细节三角形范围。</summary> |
| `void BuildSpatialHash()` | 232 |  |
| `long HashKey(Vector3 p)` | 246 |  |
| `Vector3 PolyCenter(int polyIdx)` | 253 |  |
| `float? SampleHeight(float x, float z)` | 267 | summary> |

#### `YamaEngine.AI.NavMeshGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/NavMeshGenerator.cs:370`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / NavMesh 生成器。把输入的三角网格走一遍 Recast 管线， / 输出可用于 Detour 查询的多边形网格。

#### `YamaEngine.AI.NavMeshBuildConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshGenerator.cs:376`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / NavMesh 构建配置。由引擎级 NavMeshConfig 转换而来， / 供 Building 时派生体素/代理相关参数。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CellSize = 0.3f` | 379 | summary>体素单元格大小（XZ 平面，世界单位）。</summary> |
| `float CellHeight = 0.2f` | 381 | summary>体素单元格高度（Y 轴，世界单位）。</summary> |
| `float AgentRadius = 0.5f` | 383 | summary>Agent 半径（世界单位）。</summary> |
| `float AgentHeight = 2.0f` | 385 | summary>Agent 高度（世界单位）。</summary> |
| `float WalkableSlopeAngle = 45f` | 387 | summary>最大可行走坡度（度）。</summary> |
| `float MaxClimbAngle = 40f` | 389 | summary>最大可攀爬角度（度）。</summary> |
| `int MinRegionArea = 8` | 391 | summary>区域最小体素数。</summary> |
| `int MergeRegionArea = 20` | 393 | summary>区域合并阈值。</summary> |
| `float WalkableHeight = 2.0f` | 395 | summary>可行走高度（世界单位）。</summary> |
| `float WalkableRadius = 0.5f` | 397 | summary>可行走半径（世界单位）。</summary> |
| `int DebugSpanCount` | 414 |  |
| `int DebugWalkableSpanCount` | 415 |  |
| `int DebugRegionCount` | 416 |  |
| `int DebugContourCount` | 417 |  |
| `float DebugBuildTimeMs` | 418 |  |
| `Action<float, string>? OnProgress` | 421 | summary>进度回调，0~1。烘焙大场景时给编辑器进度条用。</summary> |
| `NavMeshGenerator()` | 428 | summary> |
| `NavMeshGenerator(NavMeshBuildConfig config)` | 430 |  |
| `NavMeshBuildSettings Settings` | 445 |  |
| `GeneratedNavMesh Build(NavMeshBuildGeometry geom, NavMeshBuildSettings? settings = null)` | 459 | summary> |
| `NavMeshData Build(Vector3[] vertices, int[] indices, Vector3 origin, Vector3 worldSize)` | 513 | summary> |
| `void RebuildTile(GeneratedNavMesh nav, NavMeshBuildGeometry geom, int tileX, int tileZ)` | 1585 | summary> |
| `byte[] Serialize(GeneratedNavMesh nav)` | 1638 | summary>把生成结果序列化成字节流，存盘用。</summary> |
| `GeneratedNavMesh Deserialize(byte[] data)` | 1662 | summary>从字节流反序列化。</summary> |

### 源文件 `YamaEngine/AI/NavMeshQueryReal.cs`

该文件 2066 行；下列 20 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Text`

#### `YamaEngine.AI.NavMeshHeader`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>导航网格头信息</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const uint Magic = 0x444E5601; // 'D' 'N' 'V' 0x01` | 31 |  |
| `uint Version = 1` | 32 |  |
| `int TileCount` | 33 |  |
| `int NodeCount` | 34 |  |
| `int PolyCount` | 35 |  |
| `int VertCount` | 36 |  |
| `int MaxPolys` | 37 |  |
| `int DetailMeshCount` | 38 |  |
| `int DetailVertCount` | 39 |  |
| `int DetailTriCount` | 40 |  |
| `int BVNodeCount` | 41 |  |
| `int OffMeshConCount` | 42 |  |

#### `YamaEngine.AI.NavMeshPolyRef`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>导航多边形引用 (salt+tile+poly打包为ulong)</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int SaltBits = 12` | 48 |  |
| `const int TileBits = 20` | 49 |  |
| `const int PolyBits = 32` | 50 |  |
| `const uint PolyIdMask = 0xFFFFFFFF` | 51 |  |
| `const ulong SaltMask = (1UL << SaltBits) - 1UL` | 52 |  |
| `const ulong TileMask = (1UL << TileBits) - 1UL` | 53 |  |
| `static readonly NavMeshPolyRef Invalid = new NavMeshPolyRef` | 55 |  |
| `ulong Value` | 57 |  |
| `uint Salt` | 59 |  |
| `int Tile` | 60 |  |
| `int Poly` | 61 |  |
| `static NavMeshPolyRef Create(uint salt, int tile, int poly)` | 63 |  |
| `bool IsValid` | 71 |  |
| `override string ToString()` | 72 |  |

#### `YamaEngine.AI.NavMeshPoly`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>导航多边形</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NavMeshPolyRef FirstLink; // 第一个链接` | 78 |  |
| `int[] Verts = Array.Empty<int>();    // 顶点索引 (最多6个)` | 79 |  |
| `int[] Neighbors = Array.Empty<int>(); // 邻居多边形索引 (最多6个)` | 80 |  |
| `ushort Flags;              // 标志` | 81 |  |
| `byte Area;                 // 区域类型` | 82 |  |
| `int Parent;                // 父多边形 (寻路时使用)` | 83 |  |
| `static implicit operator NavMeshPoly?(NavPoly p)` | 86 | summary>从旧 NavPoly 隐式转换 (兼容 NavigationSystem 数据源)。</summary> |

#### `YamaEngine.AI.NavMeshBVNode`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>BVH节点 (用于快速查找最近多边形)</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Bmin` | 105 |  |
| `Vector3 Bmax` | 106 |  |
| `int I;                // 多边形索引或子节点索引` | 107 |  |
| `const int NoLeaf = -1` | 108 |  |

#### `YamaEngine.AI.NavMeshOffMeshConnection`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>离网连接 (OffMeshConnection: 跳跃/攀爬/传送门)</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 PosStart;     // 连接起点` | 114 |  |
| `Vector3 PosEnd;       // 连接终点` | 115 |  |
| `float Radius;          // 连接半径` | 116 |  |
| `byte Side;             // 方向` | 117 |  |
| `int UserID;            // 用户ID` | 118 |  |
| `ushort Flags;          // 标志` | 119 |  |
| `byte Area;             // 区域` | 120 |  |

#### `YamaEngine.AI.NavMeshTileHeader`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:125`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Magic` | 127 |  |
| `int Version` | 128 |  |
| `int PolyCount` | 129 |  |
| `int VertCount` | 130 |  |
| `int MaxPolys` | 131 |  |
| `int LinkCount` | 132 |  |
| `int DetailMeshCount` | 133 |  |
| `int DetailVertCount` | 134 |  |
| `int DetailTriCount` | 135 |  |
| `int BVNodeCount` | 136 |  |
| `int OffMeshConCount` | 137 |  |
| `float BminX, BminY, BminZ` | 138 |  |
| `float BmaxX, BmaxY, BmaxZ` | 139 |  |
| `int TileX, TileY` | 140 |  |
| `uint Salt` | 141 |  |

#### `YamaEngine.AI.NavMeshQueryData`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:145`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>导航网格数据 (完整数据集合)</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NavMeshHeader Header` | 147 |  |
| `List<NavMeshTile> Tiles` | 148 |  |
| `Dictionary<(int x, int y), NavMeshTile> TileLookup` | 149 |  |
| `float CellSize` | 150 |  |
| `float CellHeight` | 151 |  |
| `Vector3 Origin` | 152 |  |
| `int TileWidth` | 153 |  |
| `int TileHeight` | 154 |  |
| `int MaxTiles` | 155 |  |
| `NavMeshQueryData()` | 157 |  |

#### `YamaEngine.AI.NavMeshFilter`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:169`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ushort IncludeFlags = 0xFFFF` | 171 |  |
| `ushort ExcludeFlags = 0` | 172 |  |
| `float[] AreaCost = new float[64]; // 每个区域的通行成本` | 173 |  |
| `NavMeshFilter()` | 175 |  |
| `virtual bool IsPassable(NavMeshPoly poly)` | 181 |  |
| `virtual float GetCost(NavMeshPoly poly)` | 188 |  |

#### `YamaEngine.AI.DefaultFilter`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:194`
- 继承/泛型尾缀：`: NavMeshFilter`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DefaultFilter()` | 196 |  |

#### `YamaEngine.AI.WalkFilter`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:203`
- 继承/泛型尾缀：`: NavMeshFilter`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WalkFilter()` | 205 |  |

#### `YamaEngine.AI.SwimFilter`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:213`
- 继承/泛型尾缀：`: NavMeshFilter`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SwimFilter()` | 215 |  |

#### `YamaEngine.AI.JumpFilter`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:223`
- 继承/泛型尾缀：`: NavMeshFilter`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `JumpFilter()` | 225 |  |

#### `YamaEngine.AI.AStarNode`

- 类别：`internal class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:237`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NavMeshPolyRef PolyRef` | 239 |  |
| `NavMeshPolyRef ParentRef` | 240 |  |
| `float Cost;   // g: 从起点到此节点的代价` | 241 |  |
| `float Heuristic; // h: 到终点的启发估计` | 242 |  |
| `float Total;  // f = g + h` | 243 |  |
| `int State;   // 0=closed, 1=open` | 244 |  |
| `int HeapIdx; // 在堆中的索引` | 245 |  |

#### `YamaEngine.AI.BinaryMinHeap`

- 类别：`internal class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:252`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 256 |  |
| `BinaryMinHeap(int capacity)` | 258 |  |
| `void Insert(AStarNode node)` | 264 | summary>插入节点到堆中 (Insert)</summary> |
| `AStarNode? ExtractMin()` | 272 | summary>提取最小节点 (ExtractMin)</summary> |
| `void DecreaseKey(AStarNode node, float newTotal)` | 296 | summary>减小节点值并上移 (DecreaseKey)</summary> |
| `void Modify(AStarNode node)` | 306 | summary>修改节点值 (支持增大和减小)</summary> |
| `void Clear()` | 352 |  |

#### `YamaEngine.AI.NavDrawPoly`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:363`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>可绘制导航多边形（调试/可视化）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> Vertices` | 365 |  |

#### `YamaEngine.AI.NavDrawLink`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:369`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>可绘制导航链接（调试/可视化）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Start` | 371 |  |
| `Vector3 End` | 372 |  |

#### `YamaEngine.AI.NavMesh`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:375`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NavMesh(float cellSize, float cellHeight, float tileSize, Vector3 origin, int maxTiles = 64)` | 389 |  |
| `NavMeshQueryData Data` | 413 |  |
| `List<NavDrawPoly> Polygons` | 416 | summary>可绘制多边形列表（调试/可视化，聚合用）。</summary> |
| `List<NavDrawLink> Links` | 419 | summary>多边形链接（调试/可视化）。</summary> |
| `List<NavMeshObstacle> Obstacles` | 422 | summary>动态障碍物。</summary> |
| `void AddObstacle(NavMeshObstacle obstacle)` | 425 | summary>添加动态障碍物。</summary> |
| `void RemoveObstacle(NavMeshObstacle obstacle)` | 431 | summary>移除动态障碍物。</summary> |
| `bool Init(NavMeshQueryData data)` | 437 | summary>初始化导航网格 (从烘焙数据)</summary> |
| `NavMeshPolyRef AddTile(int x, int y, NavMeshTile tile)` | 452 | summary>添加瓦片</summary> |
| `bool RemoveTile(int x, int y)` | 480 | summary>移除瓦片</summary> |
| `bool RemoveTile(NavMeshPolyRef ref_)` | 491 | summary>移除瓦片 (通过引用)</summary> |
| `NavMeshTile? GetTileAt(int x, int y)` | 502 | summary>获取瓦片</summary> |
| `NavMeshTile? GetTile(NavMeshPolyRef ref_)` | 509 | summary>获取瓦片 (通过引用)</summary> |
| `NavMeshPoly? GetPoly(NavMeshPolyRef ref_)` | 518 | summary>获取多边形</summary> |
| `void UpdateTile(int x, int y, NavMeshTile newTile)` | 528 | summary>更新瓦片</summary> |
| `(int x, int y) WorldToTile(Vector3 pos)` | 540 | summary>世界坐标→瓦片坐标</summary> |
| `IReadOnlyList<NavMeshTile> GetAllTiles()` | 548 | summary>获取所有瓦片</summary> |
| `int TileCount` | 551 | summary>获取瓦片总数</summary> |
| `Vector3 GetPolyVertex(NavMeshTile tile, int vertIdx)` | 554 | summary>获取多边形顶点 (世界坐标)</summary> |
| `List<(NavMeshPolyRef neighbor, int edge)> GetPolyNeighbors(NavMeshPolyRef ref_)` | 562 | summary>获取连接到指定多边形边的邻居</summary> |

#### `YamaEngine.AI.NavMeshQuery`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:601`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NavMeshQuery(NavMesh navMesh)` | 615 |  |
| `NavMeshQuery(NavMeshData data)` | 626 | summary>以原始导航数据构造查询器（AdvancedNavigationSystem 使用）。</summary> |
| `NavMesh NavMesh` | 635 |  |
| `bool FindPath(NavMeshPolyRef startRef, NavMeshPolyRef endRef,` | 645 | summary> |
| `bool FindStraightPath(Vector3 startPos, Vector3 endPos,` | 976 | summary> |
| `bool Raycast(NavMeshPolyRef startRef, Vector3 startPos, Vector3 endPos,` | 1163 | summary> |
| `Vector3 MoveAlongSurface(NavMeshPolyRef startRef, Vector3 startPos,` | 1324 | summary> |
| `bool FindNearestPoly(Vector3 point, Vector3 extents, NavMeshFilter filter,` | 1378 | summary> |
| `int ProjectPoint(Vector3 point, out Vector3 projected)` | 1432 | summary>将点投影到最近多边形平面。返回最近多边形的多边形索引（0 表示失败）。</summary> |
| `float FindDistanceToWall(Vector3 center, float maxRadius, out Vector3 hitPos, out Vector3 hitNormal)` | 1449 | summary>从某点沿最近多边形方向测量到墙的距离（返回实测距离）。</summary> |
| `bool IsReachable(Vector3 start, Vector3 end)` | 1468 | summary>判断两点之间是否存在可达路径。</summary> |
| `bool FindRandomPoint(out Vector3 point)` | 1483 | summary>返回一个可达的随机点。</summary> |
| `int FindNearestPoly(Vector3 pos, out Vector3 closestPos, out bool posOverPoly)` | 1522 | summary>查找最近多边形（原始数据路径，AdvancedNavigationSystem 使用）。返回多边形索引（0=失败）。</summary> |
| `NavPath FindPath(Vector3 start, Vector3 end, NavPathType type = NavPathType.StraightWithCorners)` | 1550 | summary>两点间简单寻路（原始路径，AdvancedNavigationSystem 使用）。返回路径点，未找到则返回空。</summary> |
| `List<Vector3>? FindPath(Vector3 start, Vector3 end)` | 1558 |  |
| `bool PointInPoly(Vector3 point, NavMeshPoly poly, NavMeshTile tile)` | 1635 | summary>点是否在多边形内 (凸/凹多边形都支持)</summary> |
| `List<(NavMeshPolyRef, Vector3)> FindPolysAroundPoint(` | 1720 |  |
| `List<NavMeshPolyRef> FindLocalNeighbourhood(` | 1761 |  |

#### `YamaEngine.AI.PathOptimizer`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:1776`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> SmoothBezier(List<Vector3> path, int subdivisions = 4)` | 1781 | summary> |
| `List<Vector3> SmoothCatmullRom(List<Vector3> path, int subdivisions = 4)` | 1821 | summary> |
| `List<Vector3> RoundCorners(List<Vector3> path, float radius, int segments = 8)` | 1865 | summary> |
| `List<Vector3> AvoidObstacles(List<Vector3> path, List<(Vector3 pos, float radius)> obstacles, float margin = 0.5f)` | 1943 | summary> |

#### `YamaEngine.AI.PathFollowing`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavMeshQueryReal.cs:1976`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> Path` | 1978 |  |
| `int CurrentWaypoint` | 1979 |  |
| `float AcceptanceRadius` | 1980 |  |
| `float SlowdownRadius` | 1981 |  |
| `float MaxSpeed` | 1982 |  |
| `float Offset` | 1983 |  |
| `bool Waiting` | 1984 |  |
| `bool HasPath` | 1986 |  |
| `bool ReachedEnd` | 1987 |  |
| `Vector3 CurrentTarget` | 1988 |  |
| `Vector3 Update(Vector3 agentPos, float dt)` | 1991 | summary>路径跟随更新, 返回期望速度</summary> |
| `void SetPath(List<Vector3> newPath)` | 2033 | summary>重置路径</summary> |
| `void SetWaiting(bool wait)` | 2040 | summary>设置等待</summary> |
| `float GetProgress()` | 2046 | summary>获取进度 (0-1)</summary> |
| `float GetRemainingDistance(Vector3 agentPos)` | 2053 | summary>获取剩余距离</summary> |

### 源文件 `YamaEngine/AI/NavigationMeshSystem.cs`

该文件 689 行；下列 13 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Rendering`

#### `YamaEngine.AI.NavAreaFlag`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/NavigationMeshSystem.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`

#### `YamaEngine.AI.NavPathType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/NavigationMeshSystem.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 路径类型。 / /summary>

#### `YamaEngine.AI.NavPathState`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/NavigationMeshSystem.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 路径查找状态。 / /summary>

#### `YamaEngine.AI.NavLinkDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/NavigationMeshSystem.cs:75`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 链接方向。 / /summary>

#### `YamaEngine.AI.NavMeshBuildState`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/NavigationMeshSystem.cs:85`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航网格烘焙状态。 / /summary>

#### `YamaEngine.AI.NavMeshArea`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/NavigationMeshSystem.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航区域。定义不同地形类型的通行属性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 114 |  |
| `string Name` | 115 |  |
| `float Cost` | 116 |  |
| `NavAreaFlag Flags` | 117 |  |
| `bool CanGenerate` | 118 |  |
| `bool AutoLink` | 119 |  |
| `Vector3 DebugColor` | 120 |  |
| `static NavMeshArea DefaultWalkable` | 122 |  |
| `static NavMeshArea Road` | 128 |  |
| `static NavMeshArea Grass` | 134 |  |
| `static NavMeshArea Water` | 140 |  |
| `static NavMeshArea NotWalkable` | 146 |  |

#### `YamaEngine.AI.NavMeshObstacle`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/NavigationMeshSystem.cs:169`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 动态导航障碍物。实时影响导航网格的可达性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 171 |  |
| `float Radius` | 172 |  |
| `float Height` | 173 |  |
| `bool AvoidanceEnabled` | 174 |  |
| `float InfluenceRadius` | 175 |  |
| `bool CarveNavMesh` | 176 |  |
| `bool IsActive` | 177 |  |
| `YamaEngine.GameFramework.Actor Owner` | 180 | summary>所属Actor（可选）。</summary> |
| `bool ContainsPoint(Vector3 point, float margin = 0f)` | 182 |  |

#### `YamaEngine.AI.NavMeshModifierVolume`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/NavigationMeshSystem.cs:201`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航网格修改体积。覆盖区域内的导航属性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BoundingBox Bounds` | 203 |  |
| `NavMeshArea Area` | 204 |  |
| `bool DisableNavigation` | 205 |  |
| `float CostOverride` | 206 |  |
| `bool IsActive` | 207 |  |
| `bool ContainsPoint(Vector3 point)` | 209 |  |

#### `YamaEngine.AI.NavPath`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/NavigationMeshSystem.cs:238`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航路径。存储从起点到终点的路径数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> Points` | 240 |  |
| `NavPathType PathType` | 241 |  |
| `NavPathState State` | 242 |  |
| `float Length` | 243 |  |
| `int CurrentCornerIndex` | 246 | summary>路径上的当前位置（沿路径插值）。</summary> |
| `NavPath()` | 248 |  |
| `NavPath(List<Vector3> points, NavPathType type = NavPathType.StraightWithCorners)` | 250 |  |
| `void SetPoints(List<Vector3> points)` | 259 |  |
| `void RecalculateLength()` | 267 |  |
| `Vector3 GetPointAt(float parameter)` | 275 | summary>获取路径上指定参数位置（0~1）的点。</summary> |
| `Vector3 GetCurrentDirection()` | 297 | summary>获取当前拐角到下一个拐角的方向。</summary> |
| `bool IsEndOfPath(int currentIndex)` | 307 | summary>是否到达终点。</summary> |
| `void Clear()` | 310 | summary>清除路径。</summary> |

#### `YamaEngine.AI.NavAgentProperties`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/NavigationMeshSystem.cs:334`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航代理属性配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 336 |  |
| `float Height` | 337 |  |
| `float StepHeight` | 338 |  |
| `float MaxSlope` | 339 |  |
| `float MaxSpeed` | 340 |  |
| `float Acceleration` | 341 |  |
| `float Deceleration` | 342 |  |
| `int Priority` | 343 |  |
| `NavAreaFlag AvoidAreas` | 344 |  |
| `Dictionary<int, float> AreaCostTable` | 345 |  |
| `NavPathType PreferredPathType` | 346 |  |
| `float AvoidanceRadius` | 347 |  |
| `float AvoidanceHeight` | 348 |  |

#### `YamaEngine.AI.NavAgent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/NavigationMeshSystem.cs:358`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航代理。每个AI实体拥有一个导航代理，负责路径跟随和移动。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NavAgentProperties Properties` | 360 |  |
| `Vector3 Position` | 363 | summary>当前位置。</summary> |
| `Vector3 TargetPosition` | 365 | summary>目标位置。</summary> |
| `Vector3 Velocity` | 367 | summary>当前速度。</summary> |
| `NavPath CurrentPath` | 369 | summary>当前路径。</summary> |
| `bool IsMoving` | 371 | summary>是否正在移动。</summary> |
| `bool HasArrived` | 373 | summary>是否已到达目标。</summary> |
| `float ArrivalRadius` | 375 | summary>到达回调半径。</summary> |
| `Action OnArrived` | 378 | summary>到达目标回调。</summary> |
| `Action OnPathInvalid` | 380 | summary>路径失效回调。</summary> |
| `Action<Vector3> OnMove` | 382 | summary>移动更新回调。</summary> |
| `NavAgent(NavMesh navMesh)` | 388 |  |
| `bool MoveTo(Vector3 target)` | 395 | summary>移动到指定位置。</summary> |
| `bool Repath()` | 413 | summary>重新规划路径。</summary> |
| `void Stop()` | 421 | summary>停止移动。</summary> |
| `void Update(float deltaTime)` | 429 | summary>每帧更新。</summary> |
| `Vector3 ComputeAvoidance(List<NavAgent> otherAgents, List<NavMeshObstacle> obstacles)` | 480 | summary>避让移动。与障碍物和其他代理的避让。</summary> |

#### `YamaEngine.AI.NavCrowd`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/NavigationMeshSystem.cs:521`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 人群模拟管理器。多代理避让（简化 RVO2 算法）、队长跟随。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SeparationWeight` | 528 | summary>人群参数。</summary> |
| `float CohesionWeight` | 529 |  |
| `float AlignmentWeight` | 530 |  |
| `float LeaderFollowDistance` | 531 |  |
| `int AgentCount` | 533 |  |
| `NavCrowd(NavMesh navMesh)` | 535 |  |
| `NavAgent AddAgent(Vector3 position, NavAgentProperties properties = null)` | 541 | summary>添加代理到人群。</summary> |
| `void RemoveAgent(NavAgent agent)` | 553 | summary>从人群中移除代理。</summary> |
| `void AddObstacle(NavMeshObstacle obstacle)` | 560 | summary>添加动态障碍物。</summary> |
| `void RemoveObstacle(NavMeshObstacle obstacle)` | 567 | summary>移除动态障碍物。</summary> |
| `void Update(float deltaTime)` | 574 | summary>每帧更新所有代理。</summary> |
| `void SetLeader(NavAgent leader, float followDistance = 3f)` | 592 | summary>队长跟随。设置队长，其他代理跟随。</summary> |
| `IReadOnlyList<NavAgent> GetAgents()` | 611 | summary>获取所有代理。</summary> |

#### `YamaEngine.AI.NavMeshDebug`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/NavigationMeshSystem.cs:621`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航网格调试可视化。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool ShowAreas` | 623 |  |
| `bool ShowPaths` | 624 |  |
| `bool ShowAgents` | 625 |  |
| `bool ShowObstacles` | 626 |  |
| `bool ShowLinks` | 627 |  |
| `bool ShowPolyBorders` | 628 |  |
| `Action<string, Vector3, Vector3> DrawLine` | 631 | summary>可视化回调。</summary> |
| `Action<Vector3, float, Vector3> DrawSphere` | 632 |  |
| `Action<Vector3, Vector3> DrawBox` | 633 |  |
| `void DrawNavMesh(NavMesh navMesh)` | 636 | summary>绘制导航网格。</summary> |
| `void DrawAgent(NavAgent agent)` | 676 | summary>绘制代理位置。</summary> |

### 源文件 `YamaEngine/AI/NavigationSystem.cs`

该文件 1670 行；下列 15 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.ECS`

#### `YamaEngine.AI.NavArea`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavigationSystem.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航区域类型。每个区域定义了通行成本和标志位， / 用于实现不同地表类型（草地、道路、水域等）的差异化寻路。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `byte Id` | 21 | summary>区域 ID（0 通常为默认可通行区域）</summary> |
| `string Name = ""` | 23 | summary>区域名称</summary> |
| `float Cost = 1f` | 25 | summary>通行成本（值越大越不倾向走此区域）</summary> |
| `ushort Flags = 1` | 27 | summary>标志位（用于查询过滤）</summary> |
| `Vector3 DebugColor = new(0.5f, 0.7f, 1f)` | 29 | summary>区域颜色（调试渲染用）</summary> |
| `static NavArea Default` | 32 | summary>默认可通行区域</summary> |
| `static NavArea Road` | 34 | summary>道路区域（低成本）</summary> |
| `static NavArea Grass` | 36 | summary>草地区域（正常成本）</summary> |
| `static NavArea Water` | 38 | summary>水域区域（高成本）</summary> |
| `static NavArea Null` | 40 | summary>不可通行区域</summary> |

#### `YamaEngine.AI.NavLink`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavigationSystem.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航链接。用于连接两个非邻接的多边形， / 例如跳跃点、梯子、传送门等。参考 Detour 的 dtOffMeshConnection。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 50 | summary>唯一标识符</summary> |
| `Vector3 Start` | 52 | summary>起始位置</summary> |
| `Vector3 End` | 54 | summary>结束位置</summary> |
| `int FromPoly` | 56 | summary>起始多边形索引</summary> |
| `int ToPoly` | 58 | summary>结束多边形索引</summary> |
| `float Radius = 0.5f` | 60 | summary>链接半径</summary> |
| `bool IsBidirectional = true` | 62 | summary>是否双向</summary> |
| `LinkType Type` | 64 | summary>链接类型（跳跃、梯子、传送等）</summary> |
| `float CostModifier = 1f` | 66 | summary>通行成本修正</summary> |
| `bool IsEnabled = true` | 68 | summary>是否启用</summary> |

#### `YamaEngine.AI.LinkType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/NavigationSystem.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>导航链接类型</summary>

#### `YamaEngine.AI.NavPoly`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavigationSystem.cs:92`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航多边形。NavMesh 的基本构成单元，通常是凸多边形。 / 参考 Detour 的 dtPoly。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index` | 95 | summary>多边形索引（在 Tile 内的唯一标识）</summary> |
| `readonly List<int> VertIndices = new()` | 97 | summary>顶点索引列表（引用 Tile 的顶点缓冲）</summary> |
| `readonly List<int> NeighborPolys = new()` | 99 | summary>邻接多边形索引列表（与边一一对应，-1 表示无邻接）</summary> |
| `byte AreaId` | 101 | summary>区域 ID</summary> |
| `ushort Flags` | 103 | summary>标志位</summary> |
| `Vector3 Center` | 105 | summary>中心点</summary> |
| `float BoundingRadius` | 107 | summary>包围球半径</summary> |
| `int TileIndex` | 109 | summary>所属 Tile 索引</summary> |
| `int[] VertexIndices` | 113 | summary>顶点索引数组（引用 Tile 的顶点缓冲）。</summary> |
| `byte Area` | 115 | summary>面积/行走区域标记。</summary> |
| `ushort NeighborPoly` | 117 | summary>首个邻居多边形索引（0xFFFF 表示无）。</summary> |
| `int[]? Verts` | 119 | summary>顶点索引数组（兼容别名）。</summary> |
| `int[]? Neighbors` | 121 | summary>邻接多边形索引数组（与边一一对应，-1 表示无邻接；NavMeshQuery/Debug 使用）。</summary> |
| `List<Vector3> GetVertices(NavTile tile)` | 124 | summary>获取多边形的顶点坐标列表</summary> |
| `bool ContainsPoint(Vector3 point, NavTile tile)` | 134 | summary>判断点是否在多边形内（XZ 平面投影）</summary> |

#### `YamaEngine.AI.NavTile`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavigationSystem.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航瓦片。NavMesh 按 Tile 组织，每个 Tile 包含一组多边形和顶点数据。 / 参考 Detour 的 dtMeshTile。支持按需加载和动态更新。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index` | 158 | summary>Tile 索引</summary> |
| `int GridX` | 160 | summary>Tile 网格坐标 X</summary> |
| `int GridZ` | 162 | summary>Tile 网格坐标 Z</summary> |
| `int X` | 164 | summary>Tile 网格坐标 X（与 GridX 同义，烘焙器兼容）</summary> |
| `int Z` | 166 | summary>Tile 网格坐标 Z（与 GridZ 同义，烘焙器兼容）</summary> |
| `Vector3 BoundsMin` | 168 | summary>Tile 包围盒</summary> |
| `Vector3 BoundsMax` | 170 | summary>Tile 包围盒最大值</summary> |
| `readonly List<Vector3> Vertices = new()` | 172 | summary>顶点缓冲</summary> |
| `readonly List<NavPoly> Polys = new()` | 174 | summary>多边形列表</summary> |
| `readonly List<NavLink> Links = new()` | 176 | summary>Tile 内的导航链接</summary> |
| `bool IsLoaded` | 178 | summary>Tile 是否已加载</summary> |
| `uint Salt` | 180 | summary>Tile 盐值（用于多边形引用校验，参考 Detour 的 salt 机制）</summary> |

#### `YamaEngine.AI.NavMeshData`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavigationSystem.cs:186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航网格数据。包含所有 Tile、区域定义和导航链接。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Dictionary<(int x, int z), NavTile> Tiles = new()` | 189 | summary>所有 Tile 字典（按网格坐标索引）</summary> |
| `readonly Dictionary<byte, NavArea> Areas = new()` | 191 | summary>区域定义字典（按区域 ID 索引）</summary> |
| `readonly List<NavLink> Links = new()` | 193 | summary>全局导航链接列表</summary> |
| `Vector3 Origin = Vector3.Zero` | 195 | summary>NavMesh 原点</summary> |
| `float TileSize = 64f` | 197 | summary>Tile 大小</summary> |
| `int TileCountX` | 199 | summary>Tile 总数 X</summary> |
| `int TileCountZ` | 201 | summary>Tile 总数 Z</summary> |
| `float MaxAgentRadius = 0.5f` | 203 | summary>最大 Agent 半径</summary> |
| `float MaxAgentHeight = 2f` | 205 | summary>最大 Agent 高度</summary> |
| `float CellSize = 0.3f` | 207 | summary>体素化单元格大小</summary> |
| `float CellHeight = 0.2f` | 209 | summary>体素化单元格高度</summary> |
| `readonly Dictionary<int, (int tileIdx, int polyIdx)> PolyRefMap = new()` | 213 | summary>多边形引用到 (Tile, Poly) 的映射</summary> |
| `int TotalPolyCount` | 216 | summary>获取总多边形数</summary> |
| `void RegisterArea(NavArea area)` | 228 | summary>注册区域类型</summary> |
| `NavArea GetArea(byte areaId)` | 231 | summary>获取区域类型</summary> |
| `int AllocPolyRef(int tileIdx, int polyIdx)` | 235 | summary>生成多边形引用（全局唯一 ID）</summary> |
| `bool TryGetPoly(int polyRef, out NavTile? tile, out NavPoly? poly)` | 243 | summary>根据多边形引用获取 Tile 和 Poly</summary> |

#### `YamaEngine.AI.NavQueryFilter`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavigationSystem.cs:274`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航查询过滤器。控制哪些区域可通行、各区域的通行成本。 / 参考 Detour 的 dtQueryFilter。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ushort IncludeFlags = 0xFFFF` | 277 | summary>包含的标志位（只有 Flags 与此按位与不为 0 的区域才可通行）</summary> |
| `ushort ExcludeFlags = 0` | 279 | summary>排除的标志位（Flags 与此按位与不为 0 的区域不可通行）</summary> |
| `readonly Dictionary<byte, float> AreaCosts = new()` | 281 | summary>区域成本覆盖表</summary> |
| `float DefaultAreaCost = 1f` | 283 | summary>默认区域成本</summary> |
| `bool IsAreaPassable(byte areaId, ushort flags)` | 286 | summary>判断区域是否可通行</summary> |
| `float GetAreaCost(byte areaId)` | 294 | summary>获取区域的通行成本</summary> |
| `void SetAreaCost(byte areaId, float cost)` | 298 | summary>设置区域通行成本</summary> |

#### `YamaEngine.AI.Pathfinding`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/NavigationSystem.cs:326`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 寻路算法集合。提供 A*、Dijkstra 和 IDA* 三种寻路实现。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<int>? AStar(NavMeshData navData, int startPolyRef, int endPolyRef,` | 339 | summary> |
| `static List<int>? Dijkstra(NavMeshData navData, int startPolyRef, int endPolyRef,` | 399 | summary> |
| `static List<int>? IDAStar(NavMeshData navData, int startPolyRef, int endPolyRef,` | 453 | summary> |

#### `YamaEngine.AI.PathSmoother`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/NavigationSystem.cs:557`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 路径平滑器。使用 Funnel（漏斗）算法对多边形路径进行拉直优化， / 将沿多边形中心的锯齿路径转换为最短可达路径。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<Vector3> SmoothPath(NavMeshData navData, List<int> polyPath,` | 569 | summary> |

#### `YamaEngine.AI.CrowdAgent`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavigationSystem.cs:708`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 人群代理。代表一个在 NavMesh 上移动的 AI 角色。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 711 | summary>代理 ID</summary> |
| `Vector3 Position` | 713 | summary>当前位置</summary> |
| `Vector3 Velocity` | 715 | summary>当前速度</summary> |
| `Vector3 DesiredVelocity` | 717 | summary>期望速度（朝向目标）</summary> |
| `float Radius = 0.5f` | 719 | summary>代理半径</summary> |
| `float MaxSpeed = 3.5f` | 721 | summary>最大速度</summary> |
| `float MaxAcceleration = 10f` | 723 | summary>最大加速度</summary> |
| `List<Vector3>? Path` | 725 | summary>当前路径</summary> |
| `Vector3 Target` | 727 | summary>路径目标点</summary> |
| `int PathSegmentIndex` | 729 | summary>当前路径段索引</summary> |
| `bool ReachedGoal` | 731 | summary>是否到达目标</summary> |
| `int EntityId = -1` | 733 | summary>关联的 ECS 实体 ID</summary> |
| `int CurrentPolyRef` | 735 | summary>当前所在多边形引用</summary> |
| `float NeighborDist = 10f` | 737 | summary>避障参数：邻居预测时间</summary> |
| `float TimeHorizon = 2.5f` | 739 | summary>避障参数：时间步长</summary> |
| `CrowdAgentParams Params` | 743 | summary>避障参数。</summary> |
| `bool HasTarget` | 745 | summary>是否有目标。</summary> |
| `List<Vector3> Corridor = new()` | 747 | summary>路径走廊。</summary> |
| `int CurrentCorner` | 749 | summary>当前走廊拐点索引。</summary> |
| `bool IsActive = true` | 751 | summary>是否激活。</summary> |
| `bool IsPaused` | 753 | summary>是否暂停。</summary> |
| `int NeighborCount` | 755 | summary>邻居数量。</summary> |
| `int GroupId` | 757 | summary>所属分组 Id。</summary> |
| `Vector3 NewVelocity` | 759 | summary>新计算的速度。</summary> |
| `float ArrivalRadius = 0.5f` | 761 | summary>到达半径（到目标停下的判定距离）。</summary> |
| `float Speed` | 763 | summary>当前速度大小。</summary> |
| `CrowdAgent()` | 765 |  |
| `CrowdAgent(int id)` | 770 |  |

#### `YamaEngine.AI.CrowdManager`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavigationSystem.cs:782`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 人群管理器。管理多个 AI 代理的移动和避障。 / 使用 RVO（Reciprocal Velocity Obstacles，互惠速度障碍）算法实现群体避障。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AgentCount` | 789 | summary>代理数量</summary> |
| `CrowdManager(NavigationSystem navSystem)` | 793 | summary>创建人群管理器</summary> |
| `CrowdAgent AddAgent(Vector3 position, float radius = 0.5f, float maxSpeed = 3.5f)` | 799 | summary>添加代理</summary> |
| `bool RemoveAgent(int agentId)` | 814 | summary>移除代理</summary> |
| `List<CrowdAgent> GetAgents()` | 828 | summary>获取所有代理</summary> |
| `void Clear()` | 831 | summary>移除所有代理, 重置代理 ID 计数器</summary> |
| `void SetAgentTarget(int agentId, Vector3 target)` | 838 | summary>设置代理目标</summary> |
| `void Update(float dt)` | 855 | summary> |

#### `YamaEngine.AI.NavQuery`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavigationSystem.cs:1006`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航查询。提供射线检测、路径查找和最近多边形查找等查询功能。 / 参考 Detour 的 dtNavMeshQuery。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NavQuery(NavMeshData data, NavQueryFilter? filter = null)` | 1011 |  |
| `int FindNearestPoly(Vector3 pos, out Vector3 closestPos, out bool posOverPoly)` | 1021 | summary> |
| `int Raycast(int startPolyRef, Vector3 startPos, Vector3 endPos,` | 1064 | summary> |

#### `YamaEngine.AI.DynamicNavModifier`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavigationSystem.cs:1179`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 动态 NavMesh 修改器。支持运行时对 NavMesh 进行局部更新， / 例如在场景中放置/移除障碍物时，只重新生成受影响的 Tile。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int DirtyTileCount` | 1185 |  |
| `DynamicNavModifier(NavMeshData data, NavMeshGenerator generator)` | 1187 |  |
| `void MarkAreaDirty(Vector3 center, float radius)` | 1198 | summary> |
| `void AddObstacle(Vector3 position, float radius)` | 1218 | summary> |
| `void ProcessDirty(Vector3[] vertices, int[] indices)` | 1229 | summary> |

#### `YamaEngine.AI.NavAgentComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/NavigationSystem.cs:1271`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航代理组件。附加到需要寻路的 ECS 实体上。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius` | 1274 | summary>代理半径</summary> |
| `float MaxSpeed` | 1276 | summary>最大移动速度</summary> |
| `Vector3 TargetPosition` | 1278 | summary>当前目标位置</summary> |
| `bool IsMoving` | 1280 | summary>是否正在寻路移动</summary> |
| `int CrowdAgentId` | 1282 | summary>对应的 CrowdAgent ID</summary> |
| `NavQueryFilter? Filter` | 1284 | summary>查询过滤器</summary> |

#### `YamaEngine.AI.NavigationSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/NavigationSystem.cs:1304`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：30
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 导航系统。整合 NavMesh 生成、寻路、路径平滑、人群管理和动态修改。 / 核心功能：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1307 |  |
| `NavMeshData? NavData` | 1311 | summary>NavMesh 数据</summary> |
| `CrowdManager? Crowd` | 1317 | summary>人群管理器</summary> |
| `bool IsInitialized` | 1329 | summary>是否已初始化</summary> |
| `bool IsDisposed` | 1331 | summary>是否已释放</summary> |
| `bool IsBuilt` | 1335 | summary>NavMesh 是否已构建</summary> |
| `int TotalPolyCount` | 1337 | summary>总多边形数</summary> |
| `int TotalTileCount` | 1339 | summary>总 Tile 数</summary> |
| `int NavLinkCount` | 1341 | summary>导航链接数</summary> |
| `int CrowdAgentCount` | 1343 | summary>人群代理数</summary> |
| `event Action<NavMeshData>? OnNavMeshBuilt` | 1347 | summary>NavMesh 构建完成事件</summary> |
| `event Action<string>? OnLogMessage` | 1349 | summary>日志事件</summary> |
| `NavigationSystem()` | 1355 |  |
| `void Initialize(YamaEngine.Core.NavMeshConfig config)` | 1365 | summary> |
| `void Dispose()` | 1404 | summary> |
| `void BindECS(EntityComponentSystem ecs)` | 1436 | summary>绑定 ECS 系统</summary> |
| `void BuildNavMesh(Vector3[] vertices, int[] indices, Vector3 origin, Vector3 worldSize,` | 1454 | summary> |
| `List<Vector3>? FindPath(Vector3 start, Vector3 end)` | 1480 | summary> |
| `List<Vector3>? FindPath(Vector3 start, Vector3 end, string algorithm)` | 1503 | summary> |
| `int FindNearestPoly(Vector3 pos, out Vector3 closestPos, out bool posOverPoly)` | 1526 | summary> |
| `int Raycast(Vector3 start, Vector3 end, out Vector3 hitPos, out float t)` | 1540 | summary> |
| `void RegisterArea(NavArea area)` | 1557 | summary>注册导航区域</summary> |
| `NavLink AddNavLink(Vector3 start, Vector3 end, LinkType type = LinkType.Jump)` | 1563 | summary>添加导航链接</summary> |
| `CrowdAgent? RegisterAgent(int entityId, float radius = 0.5f, float maxSpeed = 3.5f)` | 1583 | summary> |
| `void SetAgentTarget(int entityId, Vector3 target)` | 1607 | summary> |
| `void AddObstacle(Vector3 position, float radius)` | 1625 | summary>添加障碍物（标记区域为脏）</summary> |
| `void ProcessDirtyNavMesh(Vector3[] vertices, int[] indices)` | 1631 | summary>处理脏 Tile 重新生成</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 1641 | summary>ECS 系统更新接口</summary> |
| `void Update(float dt)` | 1647 | summary>主更新方法</summary> |
| `string GetStatsString()` | 1657 | summary>获取统计信息字符串</summary> |

### 源文件 `YamaEngine/AI/PathSmoother.cs`

该文件 706 行；下列 6 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.AI.FunnelSmoother`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PathSmoother.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 漏斗算法(拉绳子)。 / 输入是 navmesh 多边形序列(走廊)和左右边界，

#### `YamaEngine.AI.FunnelPortal`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/PathSmoother.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>漏斗顶点(左/右通道边)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Left` | 33 |  |
| `Vector3 Right` | 34 |  |
| `int PolyIndex; // 该 portal 属于哪个多边形` | 35 |  |
| `bool ClampToCorridor` | 42 | summary>是否启用顶点夹紧(防止穿出走廊)。</summary> |
| `float MinWaypointDist` | 44 | summary>路径点最小间距(米)，太近的点合并掉。</summary> |
| `bool IterativeOptimize` | 46 | summary>是否迭代优化(多次拉绳子收敛)。</summary> |
| `int MaxIterations` | 47 |  |
| `FunnelSmoother()` | 49 |  |
| `void AddPortal(Vector3 left, Vector3 right, int polyIdx = -1)` | 52 | summary>添加一个 portal(两个顶点定义通道)。</summary> |
| `void AddPortals(IEnumerable<FunnelPortal> portals)` | 58 | summary>批量添加 portal。</summary> |
| `void Clear()` | 64 | summary>清空。</summary> |
| `List<Vector3> Smooth(Vector3 start, Vector3 end)` | 74 | summary> |

#### `YamaEngine.AI.PathCorridor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PathSmoother.cs:206`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 路径走廊。维护一条 navmesh 路径 + 当前位置 + 漏斗平滑结果。 / 跟 Detour 的 dtPathCorridor 对齐。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CornerRadius` | 214 |  |
| `bool AutoRepath` | 215 |  |
| `Vector3 Position` | 217 |  |
| `bool HasPath` | 218 |  |
| `int PathPolyCount` | 219 |  |
| `int WaypointCount` | 220 |  |
| `bool ReachedEnd` | 221 |  |
| `PathCorridor()` | 223 |  |
| `void Reset(Vector3 pos)` | 226 | summary>重置走廊。</summary> |
| `void SetPath(List<int> polys, GeneratedNavMesh nav, Vector3 start, Vector3 end)` | 235 | summary>设置新路径(多边形序列)。</summary> |
| `bool Move(Vector3 target, float maxMove)` | 288 | summary>移动代理。返回是否到达终点。</summary> |
| `Vector3 GetCorner()` | 316 | summary>获取当前目标点。</summary> |
| `List<Vector3> GetRemainingPath()` | 320 | summary>获取剩余路径。</summary> |
| `void AdjustPosition(Vector3 newPos)` | 329 | summary>修正位置(防止穿墙)。</summary> |

#### `YamaEngine.AI.IterativePathSmoother`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PathSmoother.cs:340`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 迭代式路径平滑。比 funnel 简单但效果不如。 / 适合不能用 navmesh corridor 的场景(比如自由空间路径)。

#### `YamaEngine.AI.SmoothMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/PathSmoother.cs:343`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>平滑方法枚举。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SmoothMethod Method` | 355 |  |
| `float Strength` | 357 | summary>平滑强度 0~1。</summary> |
| `int Iterations` | 359 | summary>迭代次数。</summary> |
| `int WindowSize` | 361 | summary>窗口大小(moving average 用)。</summary> |
| `Func<Vector3, bool>? CollisionCheck` | 363 | summary>碰撞检查回调，返回 false 表示该位置不可走。</summary> |
| `float SampleDensity` | 365 | summary>采样密度(每米多少个点)。</summary> |
| `IterativePathSmoother()` | 367 |  |
| `List<Vector3> Smooth(List<Vector3> path)` | 370 | summary>执行平滑。</summary> |

#### `YamaEngine.AI.PathOptimizationUtils`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/PathSmoother.cs:620`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>路径优化相关工具方法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<int> FindSharpCorners(List<Vector3> path, float thresholdDeg = 90f)` | 623 | summary>检测路径中是否有锐角(需要减速的拐弯)。</summary> |
| `static float Tortuosity(List<Vector3> path)` | 640 | summary>计算路径的"曲折度"(实际长度/直线距离)。1=直线，越大越曲折。</summary> |
| `static List<List<Vector3>> SplitByDistance(List<Vector3> path, float segmentLen)` | 652 | summary>把路径切分成若干段(按距离)。</summary> |
| `static List<Vector3> OffsetPath(List<Vector3> path, float offset, Vector3 up)` | 681 | summary>路径偏移(给跟随者用，避免完全重叠)。</summary> |
| `static List<Vector3> Reverse(List<Vector3> path)` | 699 | summary>路径反向。</summary> |

### 源文件 `YamaEngine/AI/PathfindingSystem.cs`

该文件 1278 行；下列 14 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.AI.IPathGraph`

- 类别：`public interface`
- 声明位置：`YamaEngine/AI/PathfindingSystem.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 寻路图抽象。不管是 navmesh / grid / waypoint 都实现这个接口。 / 这样上层算法不用关心底层表示。

#### `YamaEngine.AI.PathState`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/PathfindingSystem.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>寻路请求结果。</summary>

#### `YamaEngine.AI.PathResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PathfindingSystem.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>寻路结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<int> Nodes = new();        // 经过的节点 id` | 57 |  |
| `List<Vector3> Waypoints = new();// 世界坐标路径点` | 58 |  |
| `float TotalCost` | 59 |  |
| `PathState State` | 60 |  |
| `int NodesExpanded` | 61 |  |
| `int NodesVisited` | 62 |  |
| `float TimeMs` | 63 |  |
| `bool IsValid` | 65 |  |
| `int Length` | 66 |  |

#### `YamaEngine.AI.PathfindingAlgorithm`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/PathfindingSystem.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>寻路算法枚举。</summary>

#### `YamaEngine.AI.PathfindingOptions`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/PathfindingSystem.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>寻路选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PathfindingAlgorithm Algorithm` | 81 |  |
| `float HeuristicWeight;   // 启发函数权重，>1 贪心更快但次优` | 82 |  |
| `int MaxNodesExpanded;    // 上限，防卡死` | 83 |  |
| `bool ReturnPartialPath;  // 找不到终点时返回最接近的路径` | 84 |  |
| `float PartialPathThreshold; // 离终点多近算"接近"` | 85 |  |
| `static PathfindingOptions Default` | 87 |  |

#### `YamaEngine.AI.MinHeap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PathfindingSystem.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 泛型二叉堆。A* 里 open list 用它，Push/Pop 都是 O(log n)。 / 用数组实现，索引 0 是根。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 111 |  |
| `MinHeap(int capacity, int nodeCount)` | 113 |  |
| `void Clear()` | 121 |  |
| `bool Contains(int node)` | 127 |  |
| `void Push(int node, float priority)` | 129 |  |
| `int Pop(out float priority)` | 145 |  |
| `int Peek(out float priority)` | 161 |  |

#### `YamaEngine.AI.AStarPathfinder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PathfindingSystem.cs:223`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 经典 A* 算法。f(n) = g(n) + h(n)。 / 启发函数必须 admissible(不高估)才能保证最优，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxNodesExpanded` | 231 |  |
| `float HeuristicWeight` | 232 |  |
| `bool ReturnPartialPath` | 233 |  |
| `float PartialThreshold` | 234 |  |
| `AStarPathfinder(IPathGraph graph)` | 236 |  |
| `PathResult FindPath(int start, int goal, PathfindingOptions? opts = null)` | 248 | summary>执行 A* 寻路。</summary> |

#### `YamaEngine.AI.ThetaStarPathfinder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PathfindingSystem.cs:385`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / Theta* 是 A* 的变种，允许路径"切角"。 / 关键区别：扩展邻居时，如果父节点和邻居之间视线无阻，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxNodesExpanded` | 393 |  |
| `float HeuristicWeight` | 394 |  |
| `bool UseStringPulling` | 395 |  |
| `ThetaStarPathfinder(IPathGraph graph)` | 397 |  |
| `PathResult FindPath(int start, int goal)` | 407 |  |

#### `YamaEngine.AI.DStarLitePathfinder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PathfindingSystem.cs:516`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / D* Lite 算法。当边权发生变化时能增量重规划，比每次重新 A* 快得多。 / 适合机器人 SLAM / 游戏里动态障碍物场景。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DStarLitePathfinder(IPathGraph graph)` | 527 |  |
| `void Initialize(int start, int goal)` | 538 | summary>初始化/重置，从 start 到 goal。</summary> |
| `PathResult FindPath()` | 612 | summary>初始规划。</summary> |
| `PathResult UpdateEdge(int u, int v, float newCost)` | 633 | summary> |
| `void MoveStart(int newStart)` | 659 | summary>更新起点(机器人移动)。</summary> |

#### `YamaEngine.AI.JPSPlusPathfinder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PathfindingSystem.cs:703`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / JPS+ 算法。仅适用于均匀网格地图，比 A* 快 10 倍以上。 / 核心思想：在直线上一直跳到"跳点"(必须转弯的点)才扩展，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxNodesExpanded` | 718 |  |
| `JPSPlusPathfinder(GridGraph grid)` | 720 |  |
| `PathResult FindPath(int startX, int startZ, int goalX, int goalZ)` | 791 |  |

#### `YamaEngine.AI.GridGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PathfindingSystem.cs:880`
- 继承/泛型尾缀：`: IPathGraph`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 网格地图。每个格子 walkable/blocked。 / 给 A*/JPS+/Theta* 当 IPathGraph 用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width, Height` | 882 |  |
| `float CellSize` | 883 |  |
| `Vector3 Origin` | 884 |  |
| `bool[] Walkable` | 885 |  |
| `float[] Costs` | 886 |  |
| `int GoalX, GoalZ; // JPS 预计算用` | 887 |  |
| `int NodeCount` | 889 |  |
| `GridGraph(int w, int h, float cellSize, Vector3 origin)` | 891 |  |
| `int NodeIndex(int x, int z)` | 899 |  |
| `void NodeCoord(int idx, out int x, out int z)` | 900 |  |
| `bool IsWalkable(int x, int z)` | 901 |  |
| `void SetWalkable(int x, int z, bool walkable)` | 903 |  |
| `void SetCost(int x, int z, float cost)` | 908 |  |
| `float GetCost(int from, int to)` | 914 |  |
| `float GetHeuristic(int from, int to)` | 925 |  |
| `IEnumerable<(int neighbor, float cost)> GetNeighbors(int node)` | 935 |  |
| `Vector3 GetNodePosition(int node)` | 957 |  |
| `bool LineOfSight(int from, int to)` | 963 |  |

#### `YamaEngine.AI.NavMeshGraphAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PathfindingSystem.cs:988`
- 继承/泛型尾缀：`: IPathGraph`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>把 GeneratedNavMesh 适配成 IPathGraph，给 A*/Theta* 用。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NodeCount` | 993 |  |
| `NavMeshGraphAdapter(GeneratedNavMesh nav)` | 995 |  |
| `float GetCost(int from, int to)` | 1031 |  |
| `float GetHeuristic(int from, int to)` | 1041 |  |
| `IEnumerable<(int neighbor, float cost)> GetNeighbors(int node)` | 1044 |  |
| `Vector3 GetNodePosition(int node)` | 1047 |  |
| `bool LineOfSight(int from, int to)` | 1049 |  |

#### `YamaEngine.AI.PathfindingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PathfindingSystem.cs:1074`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 寻路系统统一入口。根据算法枚举自动选实现。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PathfindingOptions DefaultOptions` | 1080 |  |
| `IPathGraph? Graph` | 1086 |  |
| `void SetGraph(IPathGraph graph)` | 1089 | summary>设置当前寻路图。</summary> |
| `PathResult FindPath(int start, int goal, PathfindingOptions? opts = null)` | 1096 | summary>执行寻路。</summary> |
| `List<PathResult> FindPathsBatch(List<(int start, int goal)> requests, bool parallel = false)` | 1139 | summary>批量寻路(给 crowd 用)。并行可选。</summary> |
| `int FindNearestWalkable(Vector3 worldPos, float maxRadius = 50f)` | 1155 | summary>找最近的可行走节点(给落点校正用)。</summary> |
| `bool IsPathValid(PathResult path)` | 1172 | summary>检查路径是否还有效(边权没变)。</summary> |
| `static float ComputePathLength(PathResult path)` | 1184 | summary>估算路径长度(世界坐标)。</summary> |

#### `YamaEngine.AI.PathUtils`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/PathfindingSystem.cs:1198`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>路径相关工具方法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<Vector3> SimplifyCollinear(List<Vector3> path)` | 1201 | summary>简化路径：去掉共线点。</summary> |
| `static List<Vector3> ResampleByDistance(List<Vector3> path, float sampleDist)` | 1221 | summary>路径插值：在路径上按距离采样。</summary> |
| `static Vector3 SampleAt(List<Vector3> path, float t)` | 1246 | summary>路径上 t 处的位置(0=起点, 1=终点)。</summary> |
| `static float TotalLength(List<Vector3> path)` | 1270 | summary>计算路径总长度。</summary> |

### 源文件 `YamaEngine/AI/PerceptionSystem.cs`

该文件 894 行；下列 19 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Physics`

#### `YamaEngine.AI.PerceptionSenseFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`

#### `YamaEngine.AI.PerceptionState`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>感知状态。</summary>

#### `YamaEngine.AI.PerceptionStimulus`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 感知刺激源。可以是任何能被感知的实体(玩家/物体/声音/气味)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 69 |  |
| `int OwnerId; // 拥有者 agent id` | 70 |  |
| `Vector3 Position` | 71 |  |
| `Vector3 Velocity` | 72 |  |
| `PerceptionSenseFlags SenseFlags` | 74 | summary>该刺激源会触发的感官类型。</summary> |
| `float Visibility = 1f` | 76 | summary>视觉可见性(0=不可见,1=完全可见)。</summary> |
| `float Loudness = 0f` | 78 | summary>声音强度(db 或自定义)。</summary> |
| `float SmellIntensity = 0f` | 80 | summary>气味强度。</summary> |
| `int FactionId = -1` | 82 | summary>团队/阵营(用于敌我识别)。</summary> |
| `string Tag = ""` | 84 | summary>类型标签(玩家/NPC/物品)。</summary> |
| `bool IsActive = true` | 86 | summary>刺激源是否激活。</summary> |
| `float Radius = 0.3f` | 88 | summary>半径(碰撞感知用)。</summary> |
| `PerceptionStimulus(int id)` | 90 |  |

#### `YamaEngine.AI.PerceptionEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>瞬时刺激(声音事件)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 96 |  |
| `float Loudness` | 97 |  |
| `float Radius` | 98 |  |
| `int SourceId` | 99 |  |
| `float Timestamp` | 100 |  |
| `string Tag` | 101 |  |

#### `YamaEngine.AI.PerceptionTarget`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:111`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 感知目标。记录 agent 对某个 stimulus 的感知状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TargetId` | 113 |  |
| `PerceptionStimulus Stimulus` | 114 |  |
| `PerceptionState State` | 115 |  |
| `PerceptionSenseFlags SensedBy` | 116 |  |
| `Vector3 LastKnownPosition` | 118 | summary>最后感知到的位置。</summary> |
| `float LastSensedTime` | 120 | summary>最后感知到的时间。</summary> |
| `float FirstSensedTime` | 122 | summary>首次感知时间。</summary> |
| `float Strength` | 124 | summary>感知强度(0~1)。</summary> |
| `float Distance` | 126 | summary>距离。</summary> |
| `Vector3 Direction` | 128 | summary>方向(单位向量)。</summary> |
| `Vector3 EstimatedVelocity` | 130 | summary>目标速度估计。</summary> |
| `PerceptionTarget(int targetId, PerceptionStimulus stimulus)` | 132 |  |
| `bool IsCurrentlyVisible` | 138 |  |
| `float TimeSinceLastSensed(float currentTime)` | 139 |  |

#### `YamaEngine.AI.SightConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:147`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>视觉配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SightRadius;        // 视野距离` | 149 |  |
| `float LoseSightRadius;    // 失去视野距离(通常大于 SightRadius)` | 150 |  |
| `float FieldOfView;        // 视野角度(度)` | 151 |  |
| `bool UsePeripheralVision; // 是否使用周边视觉` | 152 |  |
| `float PeripheralVisionAngle; // 周边视野角度` | 153 |  |
| `float PeripheralVisionThreshold; // 周边视野识别阈值(0~1)` | 154 |  |
| `float AutoSuccessRange;   // 此距离内自动识别` | 155 |  |
| `bool DetectNearestFraction; // 只识别最近的 N 个` | 156 |  |
| `static SightConfig Default` | 158 |  |

#### `YamaEngine.AI.HearingConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:172`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>听觉配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float HearingRange;    // 听觉范围` | 174 |  |
| `float NoiseThreshold;  // 噪声阈值` | 175 |  |
| `float AttenuationFactor; // 衰减系数` | 176 |  |
| `static HearingConfig Default` | 178 |  |

#### `YamaEngine.AI.SmellConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:187`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>嗅觉配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SmellRange;     // 嗅觉范围` | 189 |  |
| `float SmellThreshold; // 阈值` | 190 |  |
| `float DecayRate;      // 气味残留衰减` | 191 |  |
| `static SmellConfig Default` | 193 |  |

#### `YamaEngine.AI.DamageConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:202`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>伤害感知配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DamageThreshold` | 204 |  |
| `static DamageConfig Default` | 206 |  |

#### `YamaEngine.AI.PerceptionSense`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:216`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 感官基类。每个感官负责一种感知模式。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PerceptionSenseFlags SenseType` | 218 |  |
| `bool Enabled = true` | 219 |  |
| `abstract void Update(PerceptionComponent owner, List<PerceptionStimulus> stimuli, float dt)` | 221 |  |
| `virtual void UpdateMemory(PerceptionComponent owner, float dt)` | 224 | summary>更新已有目标的记忆状态。</summary> |

#### `YamaEngine.AI.VisualSense`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:235`
- 继承/泛型尾缀：`: PerceptionSense`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 视觉感知。视野锥 + 距离 + 遮挡检测。 / 这是最常用的感官，也是最耗性能的(遮挡检测)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SightConfig Config = SightConfig.Default` | 237 |  |
| `Func<Vector3, Vector3, bool>? LineOfSightTest` | 239 | summary>遮挡检测回调(返回 true 表示被挡住)。</summary> |
| `Func<Vector3, float, List<PerceptionStimulus>>? SpatialQuery` | 241 | summary>空间查询回调(返回范围内的 stimulus)。</summary> |
| `VisualSense()` | 243 |  |
| `override void Update(PerceptionComponent owner, List<PerceptionStimulus> stimuli, float dt)` | 248 |  |

#### `YamaEngine.AI.HearingSense`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:302`
- 继承/泛型尾缀：`: PerceptionSense`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 听觉感知。处理声音事件 + 持续噪声源。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HearingConfig Config = HearingConfig.Default` | 304 |  |
| `List<PerceptionEvent> PendingEvents = new()` | 306 | summary>声音事件队列(由外部系统推送)。</summary> |
| `HearingSense()` | 308 |  |
| `override void Update(PerceptionComponent owner, List<PerceptionStimulus> stimuli, float dt)` | 310 |  |
| `void ReportNoise(Vector3 pos, float loudness, float radius, int sourceId, float time, string tag = "")` | 350 | summary>推送一个声音事件。</summary> |

#### `YamaEngine.AI.SmellSense`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:367`
- 继承/泛型尾缀：`: PerceptionSense`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 嗅觉感知。气味会扩散并残留，可以追踪气味轨迹。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SmellConfig Config = SmellConfig.Default` | 369 |  |
| `Dictionary<long, (float intensity, float timestamp)> SmellGrid = new()` | 371 | summary>气味残留网格(给气味追踪用)。</summary> |
| `float GridCellSize = 2f` | 372 |  |
| `SmellSense()` | 374 |  |
| `override void Update(PerceptionComponent owner, List<PerceptionStimulus> stimuli, float dt)` | 376 |  |
| `override void UpdateMemory(PerceptionComponent owner, float dt)` | 397 |  |
| `float GetSmellAt(Vector3 pos)` | 427 | summary>获取某位置的气味强度。</summary> |

#### `YamaEngine.AI.DamageSense`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:435`
- 继承/泛型尾缀：`: PerceptionSense`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DamageConfig Config = DamageConfig.Default` | 437 |  |
| `List<(int sourceId, float damage, Vector3 position, float time)> PendingDamage = new()` | 438 |  |
| `DamageSense()` | 440 |  |
| `override void Update(PerceptionComponent owner, List<PerceptionStimulus> stimuli, float dt)` | 442 |  |
| `void ReportDamage(int sourceId, float damage, Vector3 sourcePos, float time)` | 461 |  |

#### `YamaEngine.AI.TouchSense`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:471`
- 继承/泛型尾缀：`: PerceptionSense`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TouchRange = 0.5f` | 473 |  |
| `TouchSense()` | 475 |  |
| `override void Update(PerceptionComponent owner, List<PerceptionStimulus> stimuli, float dt)` | 477 |  |

#### `YamaEngine.AI.PerceptionComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:500`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 感知组件。每个 agent 一个，管理它的所有感官和目标。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AgentId` | 502 |  |
| `Vector3 Position` | 503 |  |
| `Vector3 Facing` | 504 |  |
| `bool IsEnabled = true` | 505 |  |
| `float CurrentTime` | 506 |  |
| `int FactionId = -1` | 507 |  |
| `float Radius = 0.3f` | 508 |  |
| `float MemoryDuration = 5f` | 513 | summary>记忆配置。</summary> |
| `float ForgetDuration = 10f` | 514 |  |
| `int MaxTargetsPerUpdate = 20` | 516 | summary>每帧最多处理的目标数(性能限制)。</summary> |
| `event Action<PerceptionTarget>? OnTargetPerceived` | 519 | summary>感知事件(给外部系统订阅)。</summary> |
| `event Action<PerceptionTarget>? OnTargetLost` | 520 |  |
| `event Action<PerceptionTarget>? OnTargetForgotten` | 521 |  |
| `PerceptionComponent(int agentId)` | 523 |  |
| `void AddSense(PerceptionSense sense)` | 525 |  |
| `T? GetSense<T>() where T : PerceptionSense` | 526 |  |
| `IEnumerable<PerceptionTarget> GetAllTargets()` | 531 |  |
| `PerceptionTarget? GetTarget(int targetId)` | 532 |  |
| `Vector3 GetForward()` | 535 |  |
| `void Update(List<PerceptionStimulus> stimuli, float dt)` | 538 | summary>每帧更新。stimuli 是系统提供的所有可能刺激源。</summary> |
| `void RegisterSensing(PerceptionStimulus stim, PerceptionSenseFlags sense, float strength, float dist, Vector3 dir)` | 589 | summary>注册一次感知(由 sense 调用)。</summary> |
| `List<PerceptionTarget> GetVisibleTargets()` | 620 | summary>获取当前可见的目标。</summary> |
| `PerceptionTarget? GetClosestHostile(int myFaction)` | 629 | summary>获取最近的敌人(按距离)。</summary> |
| `Vector3? GetLastKnownPosition(int targetId)` | 643 | summary>获取最后已知位置。</summary> |
| `void ClearTargets()` | 647 | summary>清除所有目标。</summary> |

#### `YamaEngine.AI.PerceptionSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:657`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 感知系统。管理所有 agent 的感知组件 + 刺激源 + 空间查询。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Func<Vector3, Vector3, bool>? GlobalLineOfSight` | 667 | summary>全局视觉遮挡检测(共享，性能优化)。</summary> |
| `float UpdateInterval = 0f` | 669 | summary>更新间隔(0=每帧)。</summary> |
| `int ComponentCount` | 672 |  |
| `int StimulusCount` | 673 |  |
| `PerceptionSystem()` | 675 |  |
| `PerceptionComponent RegisterAgent(int agentId)` | 685 |  |
| `void UnregisterAgent(int agentId)` | 692 |  |
| `PerceptionComponent? GetComponent(int agentId)` | 694 |  |
| `void UpdateAgentTransform(int agentId, Vector3 pos, Vector3 facing)` | 698 | summary>更新 agent 位置/朝向(由移动系统调用)。</summary> |
| `PerceptionStimulus RegisterStimulus(int id)` | 711 |  |
| `void UnregisterStimulus(int id)` | 718 |  |
| `PerceptionStimulus? GetStimulus(int id)` | 720 |  |
| `void UpdateStimulusPosition(int id, Vector3 pos, Vector3 vel)` | 724 | summary>更新刺激源位置(由外部系统调用)。</summary> |
| `void ReportNoise(Vector3 pos, float loudness, float radius, int sourceId, string tag = "")` | 734 | summary>报告一个噪声事件(全局传播)。</summary> |
| `void ReportDamage(int targetAgentId, int sourceId, float damage, Vector3 sourcePos)` | 744 | summary>报告伤害事件。</summary> |
| `void Update(float dt)` | 757 |  |
| `List<int> GetVisibleTargets(int agentId)` | 806 | summary>查询某 agent 能看到的所有目标。</summary> |
| `int? GetClosestHostile(int agentId)` | 816 | summary>查询某 agent 的最近敌人。</summary> |
| `List<int> GetAgentsSeeingTarget(int targetId)` | 824 | summary>查询能看到某个目标的所有 agent(反向查询)。</summary> |

#### `YamaEngine.AI.PerceptionMemory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:844`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 长期感知记忆。比 PerceptionComponent 的短期记忆更长，用于决策。 / /summary>

#### `YamaEngine.AI.MemoryEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/PerceptionSystem.cs:846`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TargetId` | 848 |  |
| `Vector3 LastKnownPosition` | 849 |  |
| `float LastSeenTime` | 850 |  |
| `int SeenCount` | 851 |  |
| `float TotalExposureTime` | 852 |  |
| `string TargetTag` | 853 |  |
| `int FactionId` | 854 |  |
| `void Record(PerceptionTarget target, float currentTime)` | 859 |  |
| `MemoryEntry? Get(int targetId)` | 873 |  |
| `Dictionary<int, Vector3> GetAllLastKnownPositions()` | 877 | summary>获取所有记忆中目标的最后已知位置。</summary> |
| `void PurgeOld(float currentTime, float maxAge)` | 886 | summary>清除过期记忆。</summary> |

### 源文件 `YamaEngine/AI/SmartObjectsSystem.cs`

该文件 1578 行；下列 20 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.Physics`

#### `YamaEngine.AI.SmartObjectTag`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:54`
- 继承/泛型尾缀：`: ulong`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`

#### `YamaEngine.AI.SmartObjectSlotState`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:93`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 智能物体槽位状态。对齐 UE5 的 ESmartObjectSlotState： / 槽位在 Free 时可被查询命中；被 AI 预留后进入 Reserved；实际开始交互时进入 Occupied；

#### `YamaEngine.AI.SlotRef`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:113`
- 继承/泛型尾缀：`: IEquatable<SlotRef>`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 槽位引用结构体。通过“物体 ID + 槽位索引”全局唯一标识一个槽位， / 对齐 UE5 的 FSmartObjectSlotHandle。作为值类型可在字典/集合中高效用作键。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int ObjectId` | 116 | summary>所属智能物体的唯一 ID。</summary> |
| `readonly int SlotIndex` | 118 | summary>该物体内槽位的索引。</summary> |
| `SlotRef(int objectId, int slotIndex)` | 120 |  |
| `bool IsValid` | 127 | summary>是否为有效引用（ObjectId != 0）。</summary> |
| `static SlotRef Invalid` | 130 | summary>无效引用常量。</summary> |
| `bool Equals(SlotRef other)` | 132 |  |
| `override bool Equals(object? obj)` | 133 |  |
| `override int GetHashCode()` | 134 |  |
| `static bool operator ==(SlotRef a, SlotRef b)` | 135 |  |
| `static bool operator !=(SlotRef a, SlotRef b)` | 136 |  |
| `override string ToString()` | 137 |  |

#### `YamaEngine.AI.SmartObjectSlot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 智能物体槽位。一个智能物体可包含多个槽位（例如一张长凳有左右两个座位）。 / 槽位拥有自己的世界变换（AI 进入此位置进行交互）、标签、状态与校验委托。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 LocalPosition` | 155 | summary>槽位相对所属物体的局部位置。</summary> |
| `Quaternion LocalRotation = Quaternion.Identity` | 157 | summary>槽位相对所属物体的局部朝向。</summary> |
| `Vector3 LocalUserEntryOffset` | 159 | summary>AI 入口相对物体的局部偏移（AI 应到达此处再开始交互）。</summary> |
| `Quaternion LocalUserEntryRotation = Quaternion.Identity` | 161 | summary>AI 入口相对物体的局部朝向。</summary> |
| `Vector3 WorldPosition` | 166 | summary>槽位世界位置（AI 交互的目标位置）。</summary> |
| `Quaternion WorldRotation = Quaternion.Identity` | 168 | summary>槽位世界朝向（AI 交互时应面向的方向）。</summary> |
| `Vector3 UserEntryWorldPosition` | 170 | summary>AI 进入时应到达的入口世界位置。</summary> |
| `Quaternion UserEntryWorldRotation = Quaternion.Identity` | 172 | summary>AI 进入时应朝向的入口世界朝向。</summary> |
| `SmartObjectTag Tags = SmartObjectTag.None` | 177 | summary>槽位标签（与物体级标签取并集参与查询）。</summary> |
| `SmartObjectSlotState State = SmartObjectSlotState.Free` | 179 | summary>槽位当前状态。</summary> |
| `int BoundEntityId = -1` | 184 | summary>当前占用者实体 ID（-1 表示无）。当 MaxUsers>1 时为首个使用者。</summary> |
| `int MaxUsers = 1` | 186 | summary>最大同时使用数（默认 1）。</summary> |
| `int UserCount` | 188 | summary>当前使用者数量。</summary> |
| `List<int>? Users` | 190 | summary>使用者实体列表（仅当 MaxUsers>1 时分配）。</summary> |
| `float Priority` | 195 | summary>槽位优先级（数值越大越优先，用于 Priority 排序）。</summary> |
| `Func<int, bool>? ValidationCondition` | 200 | summary> |

#### `YamaEngine.AI.SmartObjectEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:232`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 智能物体条目。注册到数据库的一个可交互物体，对齐 UE5 的 USmartObjectComponent / 所描述的物体。包含物体级标签、世界变换、槽位列表与物体级校验委托。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ObjectId` | 235 | summary>物体唯一 ID（由数据库分配或作者指定）。0 表示尚未分配。</summary> |
| `int OwningEntityId = -1` | 237 | summary>所属 ECS 实体（物体本身），用于变换同步与销毁清理。</summary> |
| `TransformComponent Transform` | 239 | summary>物体世界变换（可由 TransformComponent 同步）。</summary> |
| `List<SmartObjectSlot> Slots = new()` | 241 | summary>该物体的槽位列表。</summary> |
| `SmartObjectTag Tags = SmartObjectTag.None` | 243 | summary>物体级标签（与每个槽位标签取并集参与查询）。</summary> |
| `bool Enabled = true` | 245 | summary>是否启用（禁用时整体不参与查询）。</summary> |
| `Func<int, bool>? ValidationCondition` | 247 | summary>物体级校验委托（参数为使用者实体 ID）。</summary> |

#### `YamaEngine.AI.SmartObjectQuerySortMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:258`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>查询结果排序模式，对齐 UE5 的 ESmartObjectSlotQuerySortMode。</summary>

#### `YamaEngine.AI.SmartObjectSlotQuery`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:272`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 智能物体槽位查询条件。对齐 UE5 的 FSmartObjectSlotQuery。 / 描述“在何处、找具备哪些标签、满足何种空间/可达约束的槽位”。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SmartObjectTag RequiredTags = SmartObjectTag.None` | 275 | summary>必须包含的标签（槽位标签 ∪ 物体标签 须包含全部 RequiredTags）。</summary> |
| `SmartObjectTag ExcludedTags = SmartObjectTag.None` | 277 | summary>排除的标签（命中任一 ExcludedTags 即排除）。</summary> |
| `float MaxDistance = float.MaxValue` | 279 | summary>到查询者的最大距离。</summary> |
| `bool RequireLineOfSight` | 281 | summary>是否需要视线（用 PhysicsWorld.Raycast 校验，中间无遮挡）。</summary> |
| `bool RequireReachable` | 283 | summary>是否需要可到达（用 NavigationSystem.FindPath != null 校验）。</summary> |
| `SmartObjectQuerySortMode SortMode = SmartObjectQuerySortMode.Nearest` | 285 | summary>排序模式。</summary> |
| `int MaxResults = 1` | 287 | summary>最大返回数（0 表示不限）。</summary> |
| `int QuerierEntityId = -1` | 289 | summary>查询者实体 ID（用于评估 ValidationCondition）。</summary> |

#### `YamaEngine.AI.SmartObjectQueryResult`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:295`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 查询结果。包含槽位引用、所属物体 ID、槽位世界位置与到查询者的距离。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly SlotRef Slot` | 298 | summary>槽位引用。</summary> |
| `readonly int ObjectId` | 300 | summary>所属物体 ID。</summary> |
| `readonly Vector3 WorldPosition` | 302 | summary>槽位世界位置。</summary> |
| `readonly float Distance` | 304 | summary>到查询者的距离。</summary> |
| `SmartObjectQueryResult(SlotRef slot, int objectId, Vector3 worldPosition, float distance)` | 306 |  |
| `bool IsValid` | 315 | summary>是否有效。</summary> |

#### `YamaEngine.AI.SmartObjectDatabase`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:327`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 智能物体数据库。对齐 UE5 的 USmartObjectSubsystem： / 维护所有已注册的智能物体条目，提供注册/注销/查询/预留/释放接口。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static SmartObjectDatabase? Active` | 347 | summary> |
| `float CellSize` | 350 | summary>空间哈希格子大小（米）。</summary> |
| `int ObjectCount` | 353 | summary>已注册物体数量。</summary> |
| `SmartObjectDatabase(float cellSize = 16f)` | 356 | summary>构造数据库，可指定空间哈希格子大小（默认 16 米）。</summary> |
| `void BindPhysics(PhysicsWorld physics)` | 364 | summary>绑定物理世界（启用 RequireLineOfSight 校验）。</summary> |
| `void BindNavigation(NavigationSystem navigation)` | 367 | summary>绑定导航系统（启用 RequireReachable 校验）。</summary> |
| `int Register(SmartObjectEntry entry)` | 375 | summary> |
| `void Unregister(int objectId)` | 390 | summary>注销指定物体，并释放其所有槽位占用。</summary> |
| `void UpdateTransform(int objectId, TransformComponent transform)` | 404 | summary>物体移动后同步变换：重算所有槽位世界变换并重新分桶。</summary> |
| `SmartObjectSlot? GetSlot(SlotRef slotRef)` | 414 | summary>根据 SlotRef 取得槽位（不存在返回 null）。</summary> |
| `SmartObjectEntry? GetEntry(int objectId)` | 422 | summary>根据 SlotRef 取得所属条目（不存在返回 null）。</summary> |
| `IEnumerable<int> EnumerateObjectIds()` | 426 | summary>枚举所有已注册物体的 ID（供调试器与编辑器遍历）。</summary> |
| `void SetSlotState(SlotRef slotRef, SmartObjectSlotState state)` | 429 | summary>设置槽位状态（例如从 Reserved 切到 Occupied）。</summary> |
| `bool Reserve(SlotRef slotRef, int userId)` | 448 | summary> |
| `bool Release(SlotRef slotRef, int userId)` | 473 | summary> |
| `void CleanupDestroyedUsers(Predicate<int> entityExists)` | 509 | summary> |
| `List<SmartObjectQueryResult> QuerySlots(SmartObjectSlotQuery query, Vector3 querierPos)` | 558 | summary> |

#### `YamaEngine.AI.SmartObjectComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:744`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 智能物体组件。挂载到“作为智能物体”的 ECS 实体上，标记该实体为可交互物体， / 并缓存其 ObjectId 与物体级标签。对齐 UE5 的 USmartObjectComponent。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ObjectId` | 747 | summary>在数据库中注册的物体 ID（0 表示尚未注册）。</summary> |
| `SmartObjectTag Tags` | 749 | summary>物体级标签缓存（与数据库条目保持同步，便于快速过滤）。</summary> |
| `bool Enabled` | 751 | summary>是否启用。</summary> |

#### `YamaEngine.AI.SmartObjectUserComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:759`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 智能物体使用者组件。挂载到“使用智能物体”的 AI 实体上，记录当前占用的槽位引用。 / 对齐 UE5 中 AI 使用 Smart Object 时的运行时绑定关系。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SlotRef OccupiedSlot` | 762 | summary>当前占用的槽位引用（Invalid 表示未占用）。</summary> |
| `bool IsInteracting` | 764 | summary>交互是否正在进行。</summary> |
| `bool IsOccupied` | 767 | summary>是否正占用某槽位。</summary> |

#### `YamaEngine.AI.SmartObjectsSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:781`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 智能物体系统。实现 ECS 的 ISystem 接口，对齐 UE5 的 SmartObjectsSubsystem 运行时职责： / 1. 每帧将所有 SmartObjectComponent 实体的 TransformComponent 同步到数据库（物体移动后更新槽位世界变换）；

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 784 | summary>系统名称。</summary> |
| `SmartObjectDatabase Database` | 787 | summary>该系统拥有并维护的智能物体数据库。</summary> |
| `SmartObjectsSystem() : this(cellSize: 16f)` | 793 | summary>构造系统，创建内部数据库并设为 Active。</summary> |
| `SmartObjectsSystem(float cellSize)` | 796 | summary>构造系统并指定空间哈希格子大小。</summary> |
| `void BindPhysics(PhysicsWorld physics)` | 803 | summary>绑定物理世界（启用查询的视线校验）。</summary> |
| `void BindNavigation(NavigationSystem navigation)` | 806 | summary>绑定导航系统（启用查询的可达校验）。</summary> |
| `int RegisterObject(EntityComponentSystem ecs, int entityId, SmartObjectTag tags,` | 812 | summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 841 | summary>每帧更新：同步变换、清理失效占用与失效物体。</summary> |

#### `YamaEngine.AI.ISmartObjectInteraction`

- 类别：`public interface`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:894`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 智能物体交互行为接口。对齐 UE5 Smart Object 的交互三阶段： / - Claim（认领）：AI 预留槽位并初始化交互状态；

#### `YamaEngine.AI.SmartObjectInteractionBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:910`
- 继承/泛型尾缀：`: ISmartObjectInteraction`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 交互行为抽象基类。提供默认的 OnClaim/OnRelease 实现以及移动、朝向、动画等 / 通用工具方法，供内置交互行为复用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `virtual void OnClaim(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | 913 | summary>认领阶段默认实现：将槽位状态切到 Occupied。</summary> |
| `abstract BTNodeStatus Tick(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | 919 | summary>执行阶段：由子类实现。</summary> |
| `virtual void OnRelease(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | 922 | summary>释放阶段默认实现：恢复 Idle 动画并清除动画标志。</summary> |
| `static bool MoveToPosition(BTContext ctx, Vector3 target, float speed, float acceptance,` | 935 | summary> |
| `static bool FaceRotation(BTContext ctx, Quaternion targetRot, float turnSpeed)` | 994 | summary> |
| `static bool FaceDirection(BTContext ctx, Vector3 direction, float turnSpeed)` | 1010 | summary>转向某一世界方向（水平面）。</summary> |
| `static void PlayAnimation(Blackboard bb, string animName, bool loop, float duration = 0f)` | 1022 | summary>通过黑板通知动画系统播放指定动画。</summary> |
| `static Vector3 NormalizeXZ(Vector3 v)` | 1031 | summary>归一化 XZ 向量。</summary> |

#### `YamaEngine.AI.SitInteraction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:1047`
- 继承/泛型尾缀：`: SmartObjectInteractionBase`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 坐下交互。阶段：走到入口 -> 朝向槽位 -> 播放坐下 -> 保持坐姿 -> 起身。 / 对齐 UE5 Smart Object 的“座位”典型用法。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MoveSpeed = 3.5f` | 1056 | summary>移动速度（米/秒）。</summary> |
| `float AcceptanceRadius = 0.4f` | 1058 | summary>到达判定半径。</summary> |
| `float TurnSpeed = 8f` | 1060 | summary>转向速度。</summary> |
| `float SitDownTime = 0.6f` | 1062 | summary>坐下动画时长。</summary> |
| `float SitDuration = 5f` | 1064 | summary>保持坐姿时长。</summary> |
| `float StandUpTime = 0.5f` | 1066 | summary>起身动画时长。</summary> |
| `override void OnClaim(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | 1068 |  |
| `override BTNodeStatus Tick(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | 1077 |  |

#### `YamaEngine.AI.CoverInteraction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:1143`
- 继承/泛型尾缀：`: SmartObjectInteractionBase`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 掩体交互。阶段：走到掩体入口 -> 蹲伏 -> 朝向威胁方向 -> 驻守掩体 -> 撤离。 / 威胁方向从黑板键 "ThreatLocation" 读取；未设置时朝槽位朝向。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MoveSpeed = 4.0f` | 1151 |  |
| `float AcceptanceRadius = 0.4f` | 1152 |  |
| `float TurnSpeed = 10f` | 1153 |  |
| `float CrouchTime = 0.4f` | 1154 |  |
| `float HoldDuration = 4f` | 1155 |  |
| `float LeaveDistance = 3f` | 1156 |  |
| `override void OnClaim(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | 1158 |  |
| `override BTNodeStatus Tick(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | 1167 |  |
| `override void OnRelease(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | 1247 |  |

#### `YamaEngine.AI.PatrolSentryInteraction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:1257`
- 继承/泛型尾缀：`: SmartObjectInteractionBase`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 岗哨巡逻交互。阶段：到达岗哨 -> 环顾四周（左右扫视）-> 驻守时长 -> 离开。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MoveSpeed = 3.5f` | 1267 |  |
| `float AcceptanceRadius = 0.4f` | 1268 |  |
| `float TurnSpeed = 6f` | 1269 |  |
| `float LookDuration = 4f` | 1270 |  |
| `float LookSweepAngle = MathF.PI * 0.6f; // 约 108°` | 1271 |  |
| `float HoldDuration = 6f` | 1272 |  |
| `float LeaveDistance = 2.5f` | 1273 |  |
| `override void OnClaim(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | 1275 |  |
| `override BTNodeStatus Tick(BTContext ctx, in SlotRef slot, SmartObjectDatabase db)` | 1286 |  |

#### `YamaEngine.AI.BTTask_UseSmartObject`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:1363`
- 继承/泛型尾缀：`: BTNodeV2`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 行为树任务：查询并使用智能物体。派生自 BTNode，异步返回 Running。 / 执行流程：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SmartObjectDatabase? Database` | 1369 | summary> |
| `SmartObjectTag RequiredTags = SmartObjectTag.None` | 1372 | summary>必须包含的标签。</summary> |
| `SmartObjectTag ExcludedTags = SmartObjectTag.None` | 1374 | summary>排除的标签。</summary> |
| `float SearchRadius = 50f` | 1376 | summary>搜索半径（作为查询的 MaxDistance）。</summary> |
| `bool RequireLineOfSight` | 1378 | summary>是否要求视线。</summary> |
| `bool RequireReachable` | 1380 | summary>是否要求可达。</summary> |
| `SmartObjectQuerySortMode SortMode = SmartObjectQuerySortMode.Nearest` | 1382 | summary>排序模式。</summary> |
| `ISmartObjectInteraction Interaction = new SitInteraction()` | 1388 | summary> |
| `override BTNodeStatus Execute(BTContext ctx)` | 1396 | summary>执行任务。</summary> |
| `override void Abort(BTContext ctx)` | 1466 | summary>中止任务时释放槽位。</summary> |

#### `YamaEngine.AI.SmartObjectDebugSlot`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:1502`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 调试快照条目：槽位世界位置、状态、标签，供编辑器绘制（对齐 UE5 的 Smart Object 调试视图）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Vector3 Position` | 1505 | summary>槽位世界位置。</summary> |
| `readonly Vector3 Forward` | 1507 | summary>槽位朝向（Forward 向量）。</summary> |
| `readonly SmartObjectSlotState State` | 1509 | summary>槽位状态。</summary> |
| `readonly SmartObjectTag Tags` | 1511 | summary>槽位标签。</summary> |
| `readonly int ObjectId` | 1513 | summary>所属物体 ID。</summary> |
| `SmartObjectDebugSlot(Vector3 position, Vector3 forward, SmartObjectSlotState state,` | 1515 |  |

#### `YamaEngine.AI.SmartObjectDebugger`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/SmartObjectsSystem.cs:1529`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 智能物体调试器。从数据库收集所有槽位的位置/状态/标签，供编辑器绘制图元与统计。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<SmartObjectDebugSlot> CollectSlots(SmartObjectDatabase db)` | 1532 | summary>收集数据库中所有槽位的调试快照。</summary> |
| `static void CountStates(SmartObjectDatabase db,` | 1551 | summary>统计各状态的槽位数量。</summary> |

### 源文件 `YamaEngine/AI/SpatialReasoningSystem.cs`

该文件 765 行；下列 16 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.AI.ISpatialQuery`

- 类别：`public interface`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 空间查询接口。由场景/导航系统提供。 / /summary>

#### `YamaEngine.AI.CoverType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>掩体类型。</summary>

#### `YamaEngine.AI.CoverStance`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:61`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>掩体姿态。</summary>

#### `YamaEngine.AI.CoverPoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 掩体点。一个提供遮挡的位置 + 朝向。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 73 |  |
| `Vector3 Normal;       // 掩体法线(指向受保护的方向)` | 74 |  |
| `CoverType Type` | 75 |  |
| `CoverStance Stance` | 76 |  |
| `float Quality;        // 0~1, 越大越好` | 77 |  |
| `float Height;         // 掩体高度` | 78 |  |
| `float CoverageAngle;  // 度` | 80 | summary>该掩体能挡住的方向(相对法线的角度范围)。</summary> |
| `int Id` | 81 |  |
| `bool IsOccupied` | 82 |  |
| `int OccupiedBy` | 83 |  |
| `float LastUsedTime` | 84 |  |
| `bool ProvidesCoverFrom(Vector3 threatDir)` | 87 | summary>检查该掩体是否能挡住某方向。</summary> |
| `Vector3 GetStandPosition(float offset = 0.3f)` | 95 | summary>获取掩体站立位置(往后挪一点)。</summary> |

#### `YamaEngine.AI.CoverSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 掩体系统。生成 + 评估 + 分配掩体点。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CoverSystem(ISpatialQuery spatial)` | 112 |  |
| `int AddCover(Vector3 pos, Vector3 normal, CoverType type, float height = 1.5f)` | 115 | summary>添加掩体点。</summary> |
| `void EvaluateCover(CoverPoint cover, Vector3 threatPos)` | 148 | summary>评估掩体质量(对某威胁方向)。</summary> |
| `CoverPoint? FindBestCover(Vector3 agentPos, Vector3 threatPos, float maxRadius = 20f)` | 168 | summary>找最佳的掩体(对某威胁)。</summary> |
| `IEnumerable<CoverPoint> QueryNearby(Vector3 pos, float radius)` | 191 | summary>查询附近的掩体点。</summary> |
| `bool Occupy(int coverId, int agentId)` | 214 | summary>占用掩体。</summary> |
| `void Release(int coverId, int agentId)` | 226 | summary>释放掩体。</summary> |
| `void GenerateFromGeometry(List<Vector3> wallPoints, List<(Vector3 p1, Vector3 p2)> walls)` | 237 | summary>自动从场景几何体生成掩体点。</summary> |

#### `YamaEngine.AI.VantagePoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:272`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 哨点。视野开阔的位置，适合放哨/狙击。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 274 |  |
| `float VisibilityScore;   // 0~1, 视野开阔度` | 275 |  |
| `float CoverageScore;      // 0~1, 能观察的面积比例` | 276 |  |
| `float HeightAdvantage;    // 相对周围的高度优势` | 277 |  |
| `List<Vector3> VisibleAreas; // 能看到的区域采样点` | 278 |  |
| `int Id` | 279 |  |
| `float Quality` | 282 | summary>综合质量分。</summary> |

#### `YamaEngine.AI.VantageSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:286`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>哨点系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VantageSystem(ISpatialQuery spatial)` | 291 |  |
| `VantagePoint Evaluate(Vector3 pos, int sampleCount = 16, float sampleRadius = 15f)` | 294 | summary>采样评估一个候选哨点。</summary> |
| `VantagePoint? FindBestVantage(Vector3 near, float searchRadius = 30f)` | 327 | summary>找最佳哨点。</summary> |

#### `YamaEngine.AI.ChokePoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:349`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 瓶颈点。走廊/门口/桥等狭窄通道，适合伏击/防守。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 351 |  |
| `Vector3 Normal;       // 通过方向` | 352 |  |
| `float Width;          // 通道宽度` | 353 |  |
| `float Length;         // 通道长度` | 354 |  |
| `int Id` | 355 |  |
| `float StrategicValue; // 战略价值 0~1` | 356 |  |

#### `YamaEngine.AI.ChokePointSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:360`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>瓶颈点系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AddChoke(Vector3 pos, Vector3 normal, float width, float length)` | 364 |  |
| `List<ChokePoint> FindChokesOnPath(List<Vector3> path)` | 380 | summary>找两点之间路径上的所有瓶颈点。</summary> |

#### `YamaEngine.AI.LineOfSightField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:406`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 视野场。从某点出发能看到的区域，用极坐标采样。 / 用于评估位置战术价值。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Origin` | 408 |  |
| `float MaxRadius` | 409 |  |
| `int AngularResolution = 36; // 每 10 度一个采样` | 410 |  |
| `float[] Distances;          // 每个角度的最大可见距离` | 411 |  |
| `LineOfSightField(Vector3 origin, float maxRadius, ISpatialQuery spatial)` | 414 |  |
| `void Compute()` | 423 | summary>计算视野场。</summary> |
| `bool CanSee(Vector3 target)` | 448 | summary>检查某点是否在视野内。</summary> |
| `float CoverageRatio()` | 461 | summary>视野覆盖率(0~1)。</summary> |

#### `YamaEngine.AI.ThreatField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:478`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 威胁场。记录每个区域被敌方火力覆盖的程度。 / 高威胁区域 AI 应避免，低威胁区域安全。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width, Height` | 481 |  |
| `Vector3 Origin` | 482 |  |
| `float CellSize` | 483 |  |
| `ThreatField(int w, int h, float cellSize, Vector3 origin, ISpatialQuery spatial)` | 486 |  |
| `void AddThreat(Vector3 threatPos, float range, float intensity = 1f)` | 495 | summary>添加一个威胁源(敌人位置 + 火力范围)。</summary> |
| `float GetThreat(Vector3 pos)` | 516 | summary>获取某位置的威胁值。</summary> |
| `void Decay(float rate)` | 525 | summary>衰减全场(随时间降低威胁)。</summary> |
| `void Clear()` | 533 | summary>清空。</summary> |
| `Vector3 FindSafestPoint(Vector3 near, float radius)` | 539 | summary>找最低威胁的可行走点。</summary> |

#### `YamaEngine.AI.FlankingRoute`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:568`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 侧翼路径。绕到敌人侧面/背后的路径。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> Waypoints` | 570 |  |
| `Vector3 Target` | 571 |  |
| `FlankingSide Side` | 572 |  |
| `float Length` | 573 |  |
| `float ExposureTime; // 暴露在敌人视野下的时间` | 574 |  |
| `float StealthScore; // 隐蔽程度 0~1` | 575 |  |
| `int Id` | 576 |  |

#### `YamaEngine.AI.FlankingSide`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:579`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`

#### `YamaEngine.AI.FlankingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:582`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>侧翼路径生成器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FlankingSystem(ISpatialQuery spatial, ThreatField? threatField = null)` | 587 |  |
| `FlankingRoute? GenerateFlank(Vector3 agentPos, Vector3 targetPos, float flankDist = 10f)` | 594 | summary>生成侧翼路径。</summary> |

#### `YamaEngine.AI.SpatialReasoningSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:659`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 空间推理系统。集成所有空间分析能力。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CoverSystem CoverSystem` | 662 |  |
| `VantageSystem VantageSystem` | 663 |  |
| `ChokePointSystem ChokeSystem` | 664 |  |
| `FlankingSystem FlankSystem` | 665 |  |
| `ThreatField? ThreatField` | 666 |  |
| `float LosCacheDuration = 0.5f` | 670 |  |
| `SpatialReasoningSystem(ISpatialQuery spatial, int threatFieldW = 50, int threatFieldH = 50,` | 673 |  |
| `void Update(float dt)` | 685 |  |
| `bool IsBlocked(Vector3 from, Vector3 to, int fromId = -1, int toId = -1)` | 697 | summary>带缓存的视线检查。</summary> |
| `TacticalPosition FindBestTacticalPosition(Vector3 agentPos, Vector3 threatPos, float searchRadius = 20f)` | 712 | summary>战术分析：找当前最优战术位置。</summary> |
| `float EvaluatePosition(Vector3 pos, Vector3 threatPos)` | 736 | summary>评估某位置的战术价值。</summary> |

#### `YamaEngine.AI.TacticalPosition`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/SpatialReasoningSystem.cs:756`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>战术位置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 758 |  |
| `bool HasCover` | 759 |  |
| `float CoverQuality` | 760 |  |
| `int CoverId` | 761 |  |
| `float ThreatLevel` | 762 |  |
| `float VisibilityScore` | 763 |  |

### 源文件 `YamaEngine/AI/StateTreeSystem.cs`

该文件 2037 行；下列 31 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.Physics`

#### `YamaEngine.AI.EStateTreeTransitionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:58`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态树转移类型。对齐 UE5 的 EStateTreeTransitionType。 / 描述当转移条件满足时，状态树应执行何种状态切换动作。

#### `YamaEngine.AI.EStateTreeRunStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态树运行状态。对齐 UE5 的 EStateTreeRunStatus。 / 描述状态树实例或单个任务当前的执行状态。

#### `YamaEngine.AI.StateTreeHandle`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态树实例句柄。将一个 StateTreeInstance 运行时实例绑定到一个 AI 实体。 / 对齐 UE5 中 FStateTreeInstance 与 Actor 的绑定关系。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 136 | summary>绑定的 AI 实体 ID（ECS EntityId）</summary> |
| `StateTreeInstance? Instance` | 139 | summary>绑定的状态树运行时实例引用</summary> |
| `StateTreeHandle(int entityId, StateTreeInstance instance)` | 142 | summary>构造句柄，绑定实体与实例。</summary> |
| `readonly bool IsValid` | 149 | summary>句柄是否有效（实体存在且实例已绑定）。</summary> |
| `readonly string GetCurrentState()` | 152 | summary>获取当前状态名（调试/查询用）。</summary> |
| `readonly EStateTreeRunStatus GetStatus()` | 156 | summary>获取运行状态。</summary> |
| `void Start()` | 160 | summary>启动状态树。</summary> |
| `void Stop()` | 163 | summary>停止状态树。</summary> |
| `void Reset()` | 166 | summary>重置状态树到初始状态。</summary> |

#### `YamaEngine.AI.StateTreeTask`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:183`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态树任务基类。对齐 UE5 的 UStateTreeTask。 / 任务是状态树中执行实际行为的最小单元（如移动、等待、播放动画）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 186 | summary>任务名称（调试与序列化用）</summary> |
| `bool bIsActive` | 189 | summary>任务是否已激活（状态进入后激活，退出后停用）</summary> |
| `virtual void Enter(StateTreeContext ctx)` | 196 | summary> |
| `abstract EStateTreeRunStatus Tick(StateTreeContext ctx)` | 207 | summary> |
| `virtual void Exit(StateTreeContext ctx, EStateTreeRunStatus status)` | 215 | summary> |
| `virtual string GetDebugInfo()` | 221 | summary>任务状态的可读描述（调试用）。</summary> |

#### `YamaEngine.AI.MoveToTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:237`
- 继承/泛型尾缀：`: StateTreeTask`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 移动到目标任务（MoveToTask）。对齐 UE5 的 UStateTreeMoveToTask。 / 与 NavigationSystem 集成：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TargetLocationKey = "TargetLocation"` | 240 | summary>目标位置的黑板键名</summary> |
| `string TargetEntityKey = "TargetEntity"` | 243 | summary>目标实体的黑板键名（若设置则优先使用其位置作为目标）</summary> |
| `float MoveSpeed = 4f` | 246 | summary>移动速度（米/秒）</summary> |
| `float AcceptanceRadius = 0.5f` | 249 | summary>到达判定半径（米），距离小于此值视为已到达</summary> |
| `float RepathThreshold = 1f` | 252 | summary>目标位置变化超过此距离时重新规划路径</summary> |
| `MoveToTask()` | 260 |  |
| `override void Enter(StateTreeContext ctx)` | 265 |  |
| `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | 274 |  |
| `override void Exit(StateTreeContext ctx, EStateTreeRunStatus status)` | 353 |  |

#### `YamaEngine.AI.WaitTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:370`
- 继承/泛型尾缀：`: StateTreeTask`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 等待任务（WaitTask）。对齐 UE5 的 UStateTreeWaitTask。 / 在状态中等待指定时长后返回 Succeeded。常用于：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float WaitDuration = 1f` | 373 | summary>等待时长（秒）</summary> |
| `WaitTask()` | 378 |  |
| `override void Enter(StateTreeContext ctx)` | 383 |  |
| `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | 389 |  |
| `override string GetDebugInfo()` | 397 |  |

#### `YamaEngine.AI.RotateToTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:406`
- 继承/泛型尾缀：`: StateTreeTask`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 转向目标方向任务（RotateToTask）。对齐 UE5 的转向任务。 / 使实体平滑转向指定方向（黑板中的目标位置或目标实体），

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TargetLocationKey = "TargetLocation"` | 409 | summary>目标位置黑板键</summary> |
| `string TargetEntityKey = "TargetEntity"` | 412 | summary>目标实体黑板键（优先）</summary> |
| `float RotateSpeed = 3f` | 415 | summary>角速度（弧度/秒）</summary> |
| `float AcceptanceAngle = 5f` | 418 | summary>完成判定角度（度），小于此值视为已转向</summary> |
| `RotateToTask()` | 420 |  |
| `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | 425 |  |

#### `YamaEngine.AI.SetBlackboardTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:482`
- 继承/泛型尾缀：`: StateTreeTask`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 设置黑板值任务（SetBlackboardTask）。对齐 UE5 的 SetBlackboard 任务。 / 在状态进入时（或每帧）向黑板写入指定值，用于串联决策链、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Key = ""` | 485 | summary>黑板键名</summary> |
| `BlackboardValueType ValueType = BlackboardValueType.Boolean` | 488 | summary>要写入的值类型</summary> |
| `bool BoolValue` | 491 | summary>布尔值</summary> |
| `int IntValue` | 494 | summary>整数值</summary> |
| `float FloatValue` | 497 | summary>浮点值</summary> |
| `string StringValue = ""` | 500 | summary>字符串值</summary> |
| `Vector3 Vector3Value` | 503 | summary>三维向量值</summary> |
| `int EntityIdValue` | 506 | summary>实体 ID 值</summary> |
| `SetBlackboardTask()` | 508 |  |
| `override void Enter(StateTreeContext ctx)` | 513 |  |
| `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | 540 |  |

#### `YamaEngine.AI.BlackboardValueType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:551`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 黑板值类型枚举（用于 SetBlackboardTask 等需要区分类型的场景）。 / 与 BTBlackboardType 对应，但独立定义以避免依赖行为树内部类型。

#### `YamaEngine.AI.PlayAnimationStateTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:573`
- 继承/泛型尾缀：`: StateTreeTask`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 播放动画状态任务（PlayAnimationStateTask）。对齐 UE5 的动画播放任务。 / 通过黑板通知动画系统播放指定动画状态标记，并持续指定时长。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AnimationState = ""` | 576 | summary>动画状态标记名（对应 AnimationStateMachine 的状态名）</summary> |
| `float Duration = 1f` | 579 | summary>播放时长（秒），非循环模式下到时返回 Succeeded</summary> |
| `bool bLoop` | 582 | summary>是否循环播放</summary> |
| `PlayAnimationStateTask()` | 587 |  |
| `override void Enter(StateTreeContext ctx)` | 592 |  |
| `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | 601 |  |
| `override string GetDebugInfo()` | 616 |  |

#### `YamaEngine.AI.LookAtTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:625`
- 继承/泛型尾缀：`: StateTreeTask`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 看向目标任务（LookAtTask）。对齐 UE5 的 LookAt 任务。 / 使实体头部/视线朝向目标，但不改变身体朝向（与 RotateToTask 区分）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TargetLocationKey = "TargetLocation"` | 628 | summary>注视目标位置的黑板键</summary> |
| `string TargetEntityKey = "TargetEntity"` | 631 | summary>注视目标实体的黑板键（优先）</summary> |
| `bool bTrackTarget = true` | 634 | summary>是否持续每帧更新注视目标（false 则仅在 Enter 时设置一次）</summary> |
| `LookAtTask()` | 636 |  |
| `override void Enter(StateTreeContext ctx)` | 641 |  |
| `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | 648 |  |
| `override void Exit(StateTreeContext ctx, EStateTreeRunStatus status)` | 656 |  |

#### `YamaEngine.AI.SendMessageTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:688`
- 继承/泛型尾缀：`: StateTreeTask`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 发送消息任务（SendMessageTask）。对齐 UE5 的事件/消息派发任务。 / 向目标实体发送一个事件消息，用于实体间通信（如"发现敌人"、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string MessageName = ""` | 691 | summary>消息名称（如 "Alert"、"RequestBackup"）</summary> |
| `string TargetEntityKey = "TargetEntity"` | 694 | summary>目标实体黑板键（0 表示广播给所有）</summary> |
| `float MessageParam` | 697 | summary>消息携带的浮点参数</summary> |
| `SendMessageTask()` | 699 |  |
| `override void Enter(StateTreeContext ctx)` | 704 |  |
| `override EStateTreeRunStatus Tick(StateTreeContext ctx)` | 715 |  |

#### `YamaEngine.AI.StateTreeCondition`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:733`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态树条件基类。对齐 UE5 的 UStateTreeConditionBase。 / 条件用于评估某个布尔谓词是否成立，是状态转移与状态进入的判定依据。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 736 | summary>条件名称（调试用）</summary> |
| `abstract bool Evaluate(StateTreeContext ctx)` | 743 | summary> |
| `virtual string GetDebugInfo()` | 746 | summary>条件评估结果的可读描述（调试用）。</summary> |

#### `YamaEngine.AI.EStateTreeComparisonOp`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:756`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 黑板条件比较运算符。对齐 UE5 的 EStateTreeComparisonOp。 / /summary>

#### `YamaEngine.AI.BlackboardCondition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:779`
- 继承/泛型尾缀：`: StateTreeCondition`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 黑板条件（BlackboardCondition）。对齐 UE5 的 UStateTreeBlackboardCondition。 / 对黑板中指定键的值进行比较，支持等于/不等于/大于/小于/范围等运算。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Key = ""` | 782 | summary>要比较的黑板键名</summary> |
| `EStateTreeComparisonOp Op = EStateTreeComparisonOp.Equal` | 785 | summary>比较运算符</summary> |
| `float CompareValue` | 788 | summary>比较基准值（用于 Equal/NotEqual/Greater/Less 等）</summary> |
| `float RangeMin` | 791 | summary>范围最小值（用于 InRange）</summary> |
| `float RangeMax` | 794 | summary>范围最大值（用于 InRange）</summary> |
| `BlackboardCondition()` | 796 |  |
| `override bool Evaluate(StateTreeContext ctx)` | 801 |  |

#### `YamaEngine.AI.DistanceCondition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:826`
- 继承/泛型尾缀：`: StateTreeCondition`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 距离条件（DistanceCondition）。对齐 UE5 的距离比较条件。 / 评估实体到目标（黑板中的目标实体或目标位置）的距离是否满足比较关系。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TargetLocationKey = "TargetLocation"` | 829 | summary>目标位置黑板键</summary> |
| `string TargetEntityKey = "TargetEntity"` | 832 | summary>目标实体黑板键（优先）</summary> |
| `EStateTreeComparisonOp Op = EStateTreeComparisonOp.LessEqual` | 835 | summary>距离比较运算符</summary> |
| `float Distance = 5f` | 838 | summary>距离基准值（米）</summary> |
| `DistanceCondition()` | 840 |  |
| `override bool Evaluate(StateTreeContext ctx)` | 845 |  |
| `float RangeMax = 10f` | 879 | summary>范围最大值（用于 InRange）</summary> |

#### `YamaEngine.AI.HasTargetCondition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:887`
- 继承/泛型尾缀：`: StateTreeCondition`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 是否有目标条件（HasTargetCondition）。 / 评估黑板中是否存在有效的目标实体（键已设置且实体存在）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TargetEntityKey = "TargetEntity"` | 890 | summary>目标实体黑板键</summary> |
| `HasTargetCondition()` | 892 |  |
| `override bool Evaluate(StateTreeContext ctx)` | 897 |  |

#### `YamaEngine.AI.HealthCondition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:916`
- 继承/泛型尾缀：`: StateTreeCondition`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 生命值阈值条件（HealthCondition）。 / 从黑板读取生命值（浮点键），评估是否满足阈值比较关系。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string HealthKey = "Health"` | 919 | summary>生命值黑板键名</summary> |
| `EStateTreeComparisonOp Op = EStateTreeComparisonOp.LessEqual` | 922 | summary>比较运算符</summary> |
| `float Threshold = 30f` | 925 | summary>生命值阈值</summary> |
| `HealthCondition()` | 927 |  |
| `override bool Evaluate(StateTreeContext ctx)` | 932 |  |

#### `YamaEngine.AI.TimerCondition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:955`
- 继承/泛型尾缀：`: StateTreeCondition`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 定时器条件（TimerCondition）。 / 评估从进入当前状态起是否已经过指定时长。利用 StateContext 的 StateData

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Duration = 2f` | 958 | summary>定时器时长（秒）</summary> |
| `TimerCondition()` | 960 |  |
| `override bool Evaluate(StateTreeContext ctx)` | 965 |  |

#### `YamaEngine.AI.TagCondition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:977`
- 继承/泛型尾缀：`: StateTreeCondition`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 实体标签条件（TagCondition）。 / 评估目标实体（或自身）是否拥有指定标签（TagComponent.Tag）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Tag = ""` | 980 | summary>要匹配的标签字符串</summary> |
| `string TargetEntityKey = "TargetEntity"` | 983 | summary>检查目标实体的黑板键（空则检查自身实体）</summary> |
| `bool bCheckSelf` | 986 | summary>是否检查自身实体（true 时忽略 TargetEntityKey）</summary> |
| `TagCondition()` | 988 |  |
| `override bool Evaluate(StateTreeContext ctx)` | 993 |  |

#### `YamaEngine.AI.LineOfSightCondition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:1026`
- 继承/泛型尾缀：`: StateTreeCondition`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 视线可见条件（LineOfSightCondition）。对齐 UE5 的视线检测条件。 / 通过 PhysicsWorld.Raycast 检测从实体到目标之间是否有视线遮挡。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TargetEntityKey = "TargetEntity"` | 1029 | summary>目标实体黑板键</summary> |
| `string TargetLocationKey = "TargetLocation"` | 1032 | summary>目标位置黑板键（当无目标实体时使用）</summary> |
| `float MaxDistance = 50f` | 1035 | summary>视线检测最大距离（米）</summary> |
| `float EyeHeight = 1.7f` | 1038 | summary>视线起始高度偏移（如眼睛高度，相对实体位置）</summary> |
| `LineOfSightCondition()` | 1040 |  |
| `override bool Evaluate(StateTreeContext ctx)` | 1045 |  |

#### `YamaEngine.AI.StateTreeStateData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:1106`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态局部运行时数据。对齐 UE5 中状态实例的运行时数据。 / 每个状态在运行期间维护一份此类数据，记录进入时间、已持续时长、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float EnterTime` | 1109 | summary>进入此状态时的全局时间（秒）</summary> |
| `float ElapsedTime` | 1112 | summary>在此状态中已持续的时长（秒）</summary> |
| `int TickCount` | 1115 | summary>在此状态中已 Tick 的次数</summary> |
| `readonly Dictionary<string, object> CustomData = new()` | 1118 | summary>自定义数据字典（供任务/条件存取状态局部变量）</summary> |
| `void Reset(float worldTime)` | 1122 | summary>重置状态数据（进入状态时调用）。</summary> |
| `void Advance(float dt)` | 1132 | summary>每帧推进（Tick 时调用）。</summary> |
| `object this[string key]` | 1139 | summary>获取/设置自定义数据。</summary> |

#### `YamaEngine.AI.StateTreeTransition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:1156`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态转移规则。对齐 UE5 的 FStateTreeTransition。 / 描述从当前状态到目标状态的转移条件与方式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TargetState = ""` | 1159 | summary>目标状态名（GotoState 时使用）</summary> |
| `readonly List<StateTreeCondition> Conditions = new()` | 1162 | summary>触发条件列表，全部满足（AND 逻辑）才触发转移</summary> |
| `int Priority` | 1168 | summary> |
| `EStateTreeTransitionType TransitionType = EStateTreeTransitionType.GotoState` | 1171 | summary>转移类型（GotoState / NextState / Restart 等）</summary> |
| `bool bCanTransition = true` | 1177 | summary> |
| `bool Evaluate(StateTreeContext ctx)` | 1180 | summary>评估此转移的所有条件是否满足。</summary> |

#### `YamaEngine.AI.StateTreeState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:1207`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态树状态节点。对齐 UE5 的 FStateTreeState。 / 一个状态代表 AI 的一个行为阶段（如"巡逻"、"追击"、"攻击"）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 1210 | summary>状态名称（在资产内唯一，转移通过此名称引用）</summary> |
| `readonly List<StateTreeTask> Tasks = new()` | 1213 | summary>该状态下激活的任务列表。状态进入时调用各任务 Enter，退出时 Exit。</summary> |
| `readonly List<StateTreeTransition> Transitions = new()` | 1216 | summary>从此状态出发的转移规则列表（按 Priority 升序评估）。</summary> |
| `readonly List<StateTreeCondition> EnterConditions = new()` | 1219 | summary>进入此状态需满足的前置条件列表（AND 逻辑）。</summary> |
| `bool bAlwaysTick` | 1226 | summary> |
| `bool EvaluateEnterConditions(StateTreeContext ctx)` | 1229 | summary>评估进入条件是否全部满足。</summary> |
| `void SortTransitions()` | 1240 | summary>按优先级排序转移规则（Priority 升序）。</summary> |

#### `YamaEngine.AI.StateTreeAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:1257`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 1260 | summary>资产名称</summary> |
| `readonly Dictionary<string, StateTreeState> States = new()` | 1263 | summary>所有状态，按状态名索引。对齐 UE5 的 States 数组。</summary> |
| `string RootState = ""` | 1266 | summary>初始状态名（状态树启动时进入的第一个状态）</summary> |
| `bool bPaused` | 1269 | summary>资产是否暂停（编辑器/调试用，运行时由实例控制）</summary> |
| `readonly List<string> StateOrder = new()` | 1272 | summary>状态名列表（保持声明顺序，用于 NextState 转移）</summary> |
| `StateTreeState? GetState(string name)` | 1275 | summary>获取指定名称的状态。不存在则返回 null。</summary> |
| `void AddState(StateTreeState state)` | 1279 | summary>添加一个状态到资产中（同时记录声明顺序）。</summary> |
| `string? GetNextStateName(string currentName)` | 1289 | summary>获取指定状态在声明顺序中的下一个状态名（用于 NextState 转移）。</summary> |

#### `YamaEngine.AI.StateTreeContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:1308`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态树运行时上下文。对齐 UE5 的 FStateTreeExecutionContext。 / 在每帧 Tick 时构建并传递给任务与条件，携带当前 AI 实体的所有外部依赖，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 1311 | summary>当前 AI 控制的实体 ID（ECS EntityId）</summary> |
| `float DeltaTime` | 1314 | summary>本次 Tick 的增量时间（秒）</summary> |
| `float WorldTime` | 1317 | summary>全局累计时间（秒）</summary> |
| `EntityComponentSystem? ECS` | 1320 | summary>ECS 引用（用于读写组件）</summary> |
| `NavigationSystem? Navigation` | 1323 | summary>导航系统引用（用于寻路）</summary> |
| `PhysicsWorld? PhysicsWorld` | 1326 | summary>物理世界引用（用于射线/范围查询）</summary> |
| `Blackboard Blackboard` | 1332 | summary> |
| `string CurrentState = ""` | 1335 | summary>当前状态名</summary> |
| `StateTreeStateData StateData` | 1338 | summary>当前状态的局部运行时数据（进入时间、累计时长等）</summary> |
| `StateTreeInstance? Instance` | 1341 | summary>所属状态树实例引用（供任务回调实例方法）</summary> |
| `StateTreeContext(int entityId, Blackboard blackboard)` | 1344 | summary>构造上下文。</summary> |

#### `YamaEngine.AI.StateTreeInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:1366`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态树运行时实例。对齐 UE5 的 FStateTreeInstance。 / 每个 AI 实体持有独立实例，维护：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StateTreeAsset? Asset` | 1369 | summary>绑定的状态树资产</summary> |
| `Blackboard Blackboard` | 1372 | summary>私有黑板（与行为树共享 Blackboard 类）</summary> |
| `string AssetName = ""` | 1375 | summary>资产名称（调试用）</summary> |
| `bool bStarted` | 1378 | summary>是否已启动</summary> |
| `bool bPaused` | 1381 | summary>是否暂停（暂停时不 Tick）</summary> |
| `EStateTreeRunStatus Status = EStateTreeRunStatus.Uninitialized` | 1384 | summary>整体运行状态</summary> |
| `string CurrentStateName = ""` | 1387 | summary>当前激活状态名（空表示未进入任何状态）</summary> |
| `StateTreeInstance(StateTreeAsset? asset, Blackboard blackboard)` | 1406 | summary>构造实例，绑定资产并创建黑板。</summary> |
| `bool Bind(StateTreeAsset asset)` | 1419 | summary> |
| `string GetCurrentState()` | 1430 | summary>获取当前状态名。</summary> |
| `EStateTreeRunStatus GetStatus()` | 1433 | summary>获取运行状态。</summary> |
| `void Start()` | 1439 | summary> |
| `void Stop()` | 1454 | summary>停止状态树。退出当前状态，标记为未初始化。</summary> |
| `void Reset()` | 1465 | summary>重置状态树到初始状态。等效于 Stop + Start。</summary> |
| `void Tick(float dt, StateTreeContext ctx)` | 1482 | summary> |

#### `YamaEngine.AI.StateTreeComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:1758`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态树 ECS 组件。对齐 UE5 中 Actor 上的 StateTree 组件。 / 挂载到需要 StateTree 决策的 AI 实体上，引用状态树资产与运行时实例。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StateTreeAsset? Asset` | 1761 | summary>关联的状态树资产</summary> |
| `StateTreeInstance? Instance` | 1764 | summary>运行时实例（由 StateTreeSystem 创建，不需手动赋值）</summary> |
| `bool bEnabled` | 1767 | summary>是否启用此 AI 的状态树决策</summary> |
| `float TickRate` | 1770 | summary>Tick 频率（Hz），0 表示每帧更新</summary> |
| `float TickAccumulator` | 1773 | summary>累计时间（用于控制 Tick 频率）</summary> |
| `Blackboard? ExternalBlackboard` | 1776 | summary>绑定的黑板（若为空则使用实例自带黑板）</summary> |

#### `YamaEngine.AI.StateTreeSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:1789`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态树系统（StateTreeSystem）。对齐 UE5 的 StateTree 每帧驱动。 / 实现 ECS 的 ISystem 接口，每帧查询所有 StateTreeComponent 实体，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1792 | summary>系统名称</summary> |
| `NavigationSystem? Navigation` | 1795 | summary>导航系统引用</summary> |
| `PhysicsWorld? PhysicsWorld` | 1798 | summary>物理世界引用</summary> |
| `float WorldTime` | 1801 | summary>全局累计时间（秒）</summary> |
| `int ActiveInstanceCount` | 1804 | summary>活跃状态树实例数（统计用）</summary> |
| `StateTreeDebugger Debugger` | 1807 | summary>调试器（供编辑器查询状态信息）</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 1815 | summary> |
| `void BindNavigation(NavigationSystem nav)` | 1889 | summary>绑定导航系统。</summary> |
| `void BindPhysics(PhysicsWorld world)` | 1892 | summary>绑定物理世界。</summary> |
| `void AssignStateTree(EntityComponentSystem ecs, int entityId,` | 1902 | summary> |

#### `YamaEngine.AI.StateTreeDebugger`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:1931`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态树调试器。对齐 UE5 的 StateTree 调试视图。 / 每帧收集所有活跃状态树实例的当前状态与任务状态，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<StateTreeDebugSnapshot> Snapshots` | 1937 | summary>获取本帧所有调试快照（只读）</summary> |
| `void ClearFrame()` | 1940 | summary>清除本帧数据（每帧开始时调用）。</summary> |
| `void RecordInstance(int entityId, StateTreeInstance instance)` | 1946 | summary>记录一个实例的调试快照。</summary> |
| `StateTreeDebugSnapshot? GetSnapshot(int entityId)` | 1977 | summary>获取指定实体的调试快照（不存在返回 null）。</summary> |
| `string GetDebugSummary()` | 1988 | summary>生成所有实例的调试文本摘要（供日志输出）。</summary> |

#### `YamaEngine.AI.StateTreeDebugSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/StateTreeSystem.cs:2011`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 状态树调试快照。记录某一帧中某个状态树实例的运行时状态摘要。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 2014 | summary>实体 ID</summary> |
| `string AssetName = ""` | 2017 | summary>资产名称</summary> |
| `string CurrentState = ""` | 2020 | summary>当前状态名</summary> |
| `string StateName = ""` | 2023 | summary>状态显示名</summary> |
| `EStateTreeRunStatus Status` | 2026 | summary>运行状态</summary> |
| `bool bStarted` | 2029 | summary>是否已启动</summary> |
| `bool bPaused` | 2032 | summary>是否暂停</summary> |
| `List<string>? TaskInfos` | 2035 | summary>当前状态各任务的调试信息</summary> |

### 源文件 `YamaEngine/AI/SteeringSystem.cs`

该文件 869 行；下列 22 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Physics`

#### `YamaEngine.AI.SteeringAgent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>转向代理。一个能在空间移动的实体。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 38 |  |
| `Vector3 Position` | 39 |  |
| `Vector3 Velocity` | 40 |  |
| `Vector3 Forward` | 41 |  |
| `float MaxSpeed = 5f` | 42 |  |
| `float MaxForce = 10f` | 43 |  |
| `float MaxAcceleration = 8f` | 44 |  |
| `float MaxTurnRate = 8f` | 46 | summary>转向速率(弧度/秒)。限制角速度。</summary> |
| `float Radius = 0.3f` | 47 |  |
| `float Mass = 1f` | 48 |  |
| `bool Is2D = true; // 2D 模式只在 XZ 平面计算` | 49 |  |
| `Vector3 Up = Vector3.UnitY` | 50 |  |
| `Vector3 SteeringForce` | 53 | summary>当前所有 steering 力的累加。</summary> |
| `Vector3 DesiredVelocity` | 55 | summary>当前目标速度。</summary> |
| `SteeringAgent(int id)` | 57 |  |
| `Vector3 Truncate(Vector3 v, float max)` | 60 | summary>限制力的大小。</summary> |
| `void Integrate(float dt)` | 68 | summary>更新位置和速度。</summary> |

#### `YamaEngine.AI.SteeringObstacle`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>障碍物(球体)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Center` | 91 |  |
| `float Radius` | 92 |  |
| `int Id` | 93 |  |

#### `YamaEngine.AI.SteeringWall`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:97`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>墙壁(平面)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SteeringWall()` | 99 |  |
| `Vector3 Normal` | 100 |  |
| `Vector3 Point` | 101 |  |
| `float DetectionRange = 2f` | 102 |  |

#### `YamaEngine.AI.SteeringBehaviorsConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:106`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>steering 行为权重配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SeekWeight = 1f` | 108 |  |
| `float FleeWeight = 1f` | 109 |  |
| `float ArrivalWeight = 1f` | 110 |  |
| `float WanderWeight = 0.6f` | 111 |  |
| `float PursuitWeight = 1f` | 112 |  |
| `float EvadeWeight = 1f` | 113 |  |
| `float ObstacleAvoidanceWeight = 2.5f` | 114 |  |
| `float WallAvoidanceWeight = 2f` | 115 |  |
| `float SeparationWeight = 1.5f` | 116 |  |
| `float AlignmentWeight = 1f` | 117 |  |
| `float CohesionWeight = 1f` | 118 |  |
| `float FlowFieldWeight = 1f` | 119 |  |
| `float PathFollowWeight = 1.2f` | 120 |  |
| `float QueueWeight = 1f` | 121 |  |

#### `YamaEngine.AI.ISteeringBehavior`

- 类别：`public interface`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:129`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>所有 steering behavior 的基接口。</summary>

#### `YamaEngine.AI.SteeringBehaviorBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:137`
- 继承/泛型尾缀：`: ISteeringBehavior`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>抽象基类。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Weight` | 139 |  |
| `bool Enabled` | 140 |  |
| `abstract Vector3 Calculate(SteeringAgent agent, float dt)` | 141 |  |
| `static Vector3 Flatten(Vector3 v, bool is2D)` | 144 | summary>2D 模式下把 Y 分量清零。</summary> |

#### `YamaEngine.AI.SeekBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:155`
- 继承/泛型尾缀：`: SteeringBehaviorBase`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 追寻行为：朝目标全速移动。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Target` | 157 |  |
| `SeekBehavior(Vector3 target)` | 158 |  |
| `override Vector3 Calculate(SteeringAgent agent, float dt)` | 159 |  |

#### `YamaEngine.AI.ArrivalBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:172`
- 继承/泛型尾缀：`: SteeringBehaviorBase`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Target` | 174 |  |
| `float SlowRadius = 3f` | 175 |  |
| `float StopRadius = 0.2f` | 176 |  |
| `float Deceleration = 1f; // 1=fast, 2=normal, 3=slow` | 177 |  |
| `ArrivalBehavior(Vector3 target)` | 178 |  |
| `override Vector3 Calculate(SteeringAgent agent, float dt)` | 179 |  |

#### `YamaEngine.AI.WanderBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:204`
- 继承/泛型尾缀：`: SteeringBehaviorBase`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 随机游走。用一个 projected circle 在 agent 前方， / 每帧在 circle 上随机抖动一个目标点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float WanderRadius = 1.2f` | 206 |  |
| `float WanderDistance = 2f` | 207 |  |
| `float WanderJitter = 0.5f` | 208 |  |
| `Vector3 WanderTarget = new(0, 0, 1)` | 209 |  |
| `override Vector3 Calculate(SteeringAgent agent, float dt)` | 212 |  |

#### `YamaEngine.AI.PursuitBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:240`
- 继承/泛型尾缀：`: SteeringBehaviorBase`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SteeringAgent Evader` | 242 |  |
| `PursuitBehavior(SteeringAgent evader)` | 243 |  |
| `override Vector3 Calculate(SteeringAgent agent, float dt)` | 244 |  |

#### `YamaEngine.AI.EvadeBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:260`
- 继承/泛型尾缀：`: SteeringBehaviorBase`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SteeringAgent Pursuer` | 262 |  |
| `float SafeDistance = 10f` | 263 |  |
| `EvadeBehavior(SteeringAgent pursuer)` | 264 |  |
| `override Vector3 Calculate(SteeringAgent agent, float dt)` | 265 |  |

#### `YamaEngine.AI.OffsetPursuitBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:285`
- 继承/泛型尾缀：`: SteeringBehaviorBase`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SteeringAgent Leader` | 287 |  |
| `Vector3 Offset` | 288 |  |
| `OffsetPursuitBehavior(SteeringAgent leader, Vector3 offset)` | 289 |  |
| `override Vector3 Calculate(SteeringAgent agent, float dt)` | 290 |  |

#### `YamaEngine.AI.ObstacleAvoidanceBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:314`
- 继承/泛型尾缀：`: SteeringBehaviorBase`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 障碍物避让。用前方 box/ray 检测最近障碍， / 然后施加侧向力推开。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<SteeringObstacle> Obstacles = new()` | 316 |  |
| `float DetectionLength = 3f` | 317 |  |
| `float BrakingWeight = 0.2f` | 318 |  |
| `override Vector3 Calculate(SteeringAgent agent, float dt)` | 320 |  |

#### `YamaEngine.AI.WallAvoidanceBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:366`
- 继承/泛型尾缀：`: SteeringBehaviorBase`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 墙壁避让。用三根"胡须"探测前方左右中， / 撞墙就施加反向法线力。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<SteeringWall> Walls = new()` | 368 |  |
| `float WhiskerLength = 2f` | 369 |  |
| `float SideWhiskerAngle = 0.7f; // 弧度` | 370 |  |
| `override Vector3 Calculate(SteeringAgent agent, float dt)` | 371 |  |

#### `YamaEngine.AI.FlockingBehaviorBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:428`
- 继承/泛型尾缀：`: SteeringBehaviorBase`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>群体行为基类，提供邻居查询。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<SteeringAgent> Neighbors = new()` | 430 |  |
| `float NeighborRadius = 5f` | 431 |  |
| `float ViewAngle = 270f; // 视野角度(度)` | 432 |  |

#### `YamaEngine.AI.SeparationBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:435`
- 继承/泛型尾缀：`: FlockingBehaviorBase`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override Vector3 Calculate(SteeringAgent agent, float dt)` | 437 |  |

#### `YamaEngine.AI.AlignmentBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:463`
- 继承/泛型尾缀：`: FlockingBehaviorBase`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override Vector3 Calculate(SteeringAgent agent, float dt)` | 465 |  |

#### `YamaEngine.AI.CohesionBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:488`
- 继承/泛型尾缀：`: FlockingBehaviorBase`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override Vector3 Calculate(SteeringAgent agent, float dt)` | 490 |  |

#### `YamaEngine.AI.FlowFieldFollowBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:523`
- 继承/泛型尾缀：`: SteeringBehaviorBase`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 流场跟随。场景预先算好每个格子到目标的最佳方向， / agent 只需要采样当前位置的方向向量。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[,]? Field` | 525 |  |
| `int GridW, GridH` | 526 |  |
| `Vector3 Origin` | 527 |  |
| `float CellSize` | 528 |  |
| `void SetField(Vector3[,] field, int w, int h, Vector3 origin, float cellSize)` | 530 |  |
| `override Vector3 Calculate(SteeringAgent agent, float dt)` | 535 |  |

#### `YamaEngine.AI.PathFollowBehavior`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:557`
- 继承/泛型尾缀：`: SteeringBehaviorBase`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 路径跟随。沿路径走，超出时拉回，到达终点附近减速。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> Path = new()` | 559 |  |
| `int CurrentIdx = 0` | 560 |  |
| `float WaypointRadius = 0.5f` | 561 |  |
| `bool Loop = false` | 562 |  |
| `float ArrivalSlowRadius = 2f` | 563 |  |
| `override Vector3 Calculate(SteeringAgent agent, float dt)` | 565 |  |

#### `YamaEngine.AI.SteeringSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:608`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 转向系统。给每个 agent 管理一组 behavior，每帧累加力。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SteeringBehaviorsConfig Config` | 615 |  |
| `int AgentCount` | 616 |  |
| `bool AutoUpdateNeighbors` | 617 |  |
| `float NeighborQueryRadius` | 618 |  |
| `SteeringSystem()` | 620 |  |
| `SteeringAgent CreateAgent(int id)` | 626 |  |
| `void RemoveAgent(int id)` | 634 |  |
| `SteeringAgent? GetAgent(int id)` | 640 |  |
| `void AddBehavior(int agentId, ISteeringBehavior behavior)` | 642 |  |
| `void ClearBehaviors(int agentId)` | 648 |  |
| `IEnumerable<SteeringAgent> GetAllAgents()` | 654 |  |
| `SeekBehavior AddSeek(int agentId, Vector3 target)` | 660 |  |
| `ArrivalBehavior AddArrival(int agentId, Vector3 target)` | 667 |  |
| `WanderBehavior AddWander(int agentId)` | 674 |  |
| `ObstacleAvoidanceBehavior AddObstacleAvoidance(int agentId, List<SteeringObstacle> obstacles)` | 681 |  |
| `void AddFlocking(int agentId, float sepW, float aliW, float cohW)` | 690 | summary>给 agent 加一整套 flocking(分离+对齐+聚合)。</summary> |
| `PathFollowBehavior AddPathFollow(int agentId, List<Vector3> path)` | 700 |  |
| `void Update(float dt)` | 712 | summary>每帧调用。更新所有 agent。</summary> |
| `void UpdateAgent(SteeringAgent agent, float dt, List<SteeringAgent>? neighbors = null)` | 765 | summary>更新单个 agent(用于 crowd sim 里穿插调用)。</summary> |

#### `YamaEngine.AI.FlowFieldGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SteeringSystem.cs:797`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 流场生成器。给一个目标点，用 Dijkstra/BFS 算出每个格子到目标的最短方向。 / 大量同目标 agent 用流场比每个都 A* 高效得多。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FlowFieldGenerator(GridGraph grid)` | 801 |  |
| `Vector3[,] Generate(int targetX, int targetZ)` | 804 | summary>生成流场。返回每个格子的方向向量。</summary> |

### 源文件 `YamaEngine/AI/SwarmIntelligenceSystem.cs`

该文件 739 行；下列 16 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.AI.Boid`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>单个 Boid 个体。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 29 |  |
| `Vector3 Position` | 30 |  |
| `Vector3 Velocity` | 31 |  |
| `Vector3 Acceleration` | 32 |  |
| `float MaxSpeed = 5f` | 33 |  |
| `float MaxForce = 3f` | 34 |  |
| `float PerceptionRadius = 4f` | 35 |  |
| `float SeparationRadius = 2f` | 36 |  |
| `object? UserData` | 37 |  |
| `Boid(int id, Vector3 pos)` | 39 |  |

#### `YamaEngine.AI.BoidFlock`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / Boids 群体：实现 Reynolds 三力 (分离/对齐/聚合) + 可选目标趋向力。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Boid> Boids = new()` | 47 |  |
| `float SeparationWeight = 1.5f` | 49 | summary>分离权重。</summary> |
| `float AlignmentWeight = 1.0f` | 51 | summary>对齐权重。</summary> |
| `float CohesionWeight = 1.0f` | 53 | summary>聚合权重。</summary> |
| `float SeekWeight = 0.5f` | 55 | summary>目标趋向权重。</summary> |
| `Vector3? Target` | 57 | summary>目标位置 (无目标则不施加)。</summary> |
| `BoidFlock()` | 62 |  |
| `Boid AddBoid(Vector3 pos, float maxSpeed = 5f)` | 63 |  |
| `void Update(float dt)` | 71 | summary>更新整个群体一帧。</summary> |

#### `YamaEngine.AI.FlowField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:198`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 流场：网格上每个格子存储一个方向向量，群体跟随方向场移动到目标。 / 由 Dijkstra 从目标反向扩散生成积分场，再求梯度得方向场。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Width, Height` | 200 |  |
| `readonly float CellSize` | 201 |  |
| `readonly Vector2 Origin; // 世界原点对应的网格坐标` | 202 |  |
| `readonly float[] CostField;     // 每格通行代价 (>=1, 大值=障碍)` | 203 |  |
| `readonly float[] IntegrationField; // 从目标扩散的累积代价` | 204 |  |
| `readonly Vector2[] DirectionField;  // 每格最佳移动方向 (归一化)` | 205 |  |
| `FlowField(int width, int height, float cellSize, Vector2 origin)` | 207 |  |
| `int Index(int x, int y)` | 217 |  |
| `bool InBounds(int x, int y)` | 218 |  |
| `void SetObstacle(int x, int y, float cost = 1e6f)` | 221 | summary>标记障碍格 (高代价)。</summary> |
| `(int x, int y) WorldToCell(Vector3 world)` | 227 | summary>世界坐标 -> 网格坐标。</summary> |
| `void Generate(int goalX, int goalY)` | 235 | summary>从目标格反向运行 Dijkstra 生成积分场，再求方向场。</summary> |
| `Vector2 SampleDirection(Vector3 world)` | 293 | summary>采样世界位置处的流场方向。</summary> |

#### `YamaEngine.AI.FlowHeap`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:302`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>简易二叉堆 (用于 Dijkstra)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 305 |  |
| `void Push(int idx, float cost)` | 306 |  |
| `(int idx, float cost) Pop()` | 318 |  |

#### `YamaEngine.AI.SwarmFormationShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:343`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>阵型形状 (独立于 CrowdSimulationReal.FormationType)。</summary>

#### `YamaEngine.AI.SwarmFormationSlot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:346`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>阵型槽位。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Offset` | 348 |  |
| `int Index` | 349 |  |
| `SwarmFormationSlot(Vector3 offset, int index)` | 350 |  |

#### `YamaEngine.AI.SwarmFormation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:354`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>阵型模板：根据形状生成槽位，并按队长朝向变换到世界空间。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SwarmFormationShape Shape = SwarmFormationShape.Circle` | 356 |  |
| `float Spacing = 2.5f` | 357 |  |
| `float CircleRadius = 4f` | 358 |  |
| `List<SwarmFormationSlot> Slots = new()` | 359 |  |
| `List<Vector3> CustomOffsets = new()` | 360 |  |
| `void Generate(int count)` | 362 |  |
| `Vector3 SlotWorldPosition(int slot, Vector3 leaderPos, Vector3 leaderForward)` | 415 | summary>计算槽位世界位置 (按队长位置 + 朝向旋转)。</summary> |

#### `YamaEngine.AI.InfluenceMap`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:441`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 影响图基类：网格化的标量场，支持添加/衰减/采样/合成。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Width, Height` | 443 |  |
| `readonly float CellSize` | 444 |  |
| `readonly Vector2 Origin` | 445 |  |
| `readonly float[] Values` | 446 |  |
| `float DecayRate = 0.5f; // 每秒指数衰减系数` | 447 |  |
| `InfluenceMap(int width, int height, float cellSize, Vector2 origin)` | 449 |  |
| `int Index(int x, int y)` | 455 |  |
| `bool InBounds(int x, int y)` | 456 |  |
| `(int x, int y) WorldToCell(Vector3 p)` | 457 |  |
| `void AddInfluence(Vector3 world, float value, float radius)` | 461 | summary>在某位置添加影响 (带半径与高斯衰减)。</summary> |
| `virtual void Decay(float dt)` | 479 | summary>整图指数衰减。</summary> |
| `float Sample(Vector3 world)` | 486 | summary>双线性采样世界位置。</summary> |
| `void Clear()` | 500 |  |

#### `YamaEngine.AI.ThreatMap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:504`
- 继承/泛型尾缀：`: InfluenceMap`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>威胁图：记录敌方位置，随时间衰减。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ThreatMap(int w, int h, float cs, Vector2 o) : base(w, h, cs, o)` | 506 |  |
| `void ReportEnemy(Vector3 pos, float threat = 1f, float radius = 5f)` | 507 |  |

#### `YamaEngine.AI.InterestMap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:511`
- 继承/泛型尾缀：`: InfluenceMap`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>兴趣图：记录资源/目标，吸引单位。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterestMap(int w, int h, float cs, Vector2 o) : base(w, h, cs, o)` | 513 |  |
| `void ReportInterest(Vector3 pos, float value = 1f, float radius = 6f)` | 514 |  |

#### `YamaEngine.AI.ExplorationMap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:518`
- 继承/泛型尾缀：`: InfluenceMap`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>探索图：记录已探索区域，降低兴趣 (单调累积，不衰减)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ExplorationMap(int w, int h, float cs, Vector2 o) : base(w, h, cs, o)` | 520 |  |
| `void MarkExplored(Vector3 pos, float radius = 4f)` | 521 |  |
| `override void Decay(float dt)` | 522 |  |

#### `YamaEngine.AI.SwarmTacticalAnalyzer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:526`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>战术分析器：合成多张影响图，给出战术决策建议。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ThreatMap Threats` | 528 |  |
| `InterestMap Interests` | 529 |  |
| `ExplorationMap Explored` | 530 |  |
| `float AvoidThreatWeight = 1.5f` | 532 | summary>威胁规避权重。</summary> |
| `float SeekInterestWeight = 1f` | 534 | summary>兴趣吸引权重。</summary> |
| `float ExploredPenalty = 0.6f` | 536 | summary>已探索区域抑制权重。</summary> |
| `SwarmTacticalAnalyzer(ThreatMap threats, InterestMap interests, ExplorationMap explored)` | 538 |  |
| `float ScorePosition(Vector3 pos)` | 542 | summary>在某位置的战术评分：高 = 值得前往 (兴趣高且威胁低且未探索)。</summary> |
| `Vector3 BestMoveDirection(Vector3 pos, float sampleRadius, int samples)` | 551 | summary>在单位周围采样，找出最佳战术移动方向。</summary> |
| `void Update(float dt)` | 567 | summary>更新所有影响图 (每帧调用)。</summary> |

#### `YamaEngine.AI.SwarmTaskType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:580`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>任务类型。</summary>

#### `YamaEngine.AI.SwarmTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:583`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>分派给群体的任务。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SwarmTaskType Type` | 585 |  |
| `Vector3 Position` | 586 |  |
| `int TargetId = -1` | 587 |  |
| `SwarmTask(SwarmTaskType type, Vector3 pos)` | 588 |  |

#### `YamaEngine.AI.SwarmAgent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:594`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 群体单位：结合 Boids 避让 + 流场跟随 + 阵型保持 + 个体差异。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 596 |  |
| `Vector3 Position` | 597 |  |
| `Vector3 Velocity` | 598 |  |
| `float MaxSpeed = 5f` | 599 |  |
| `float AttackRange = 2f` | 600 |  |
| `float ViewAngle = 90f` | 601 |  |
| `SwarmFormationSlot? Slot` | 602 |  |
| `SwarmTask? Task` | 603 |  |
| `object? UserData` | 604 |  |
| `SwarmAgent(int id, Vector3 pos)` | 606 |  |
| `void ApplyVariation(Random rng, float speedJitter, float rangeJitter, float viewJitter)` | 609 | summary>施加个体差异扰动 (速度/攻击范围/视野)。</summary> |

#### `YamaEngine.AI.SwarmCommander`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/SwarmIntelligenceSystem.cs:623`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 指挥 AI：管理群体编队、分派任务、协调攻击。整合 Boids/流场/阵型/战术。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<SwarmAgent> Agents = new()` | 625 |  |
| `SwarmFormation Formation = new()` | 626 |  |
| `BoidFlock? Flock` | 627 |  |
| `FlowField? Flow` | 628 |  |
| `SwarmTacticalAnalyzer? Tactics` | 629 |  |
| `Vector3 LeaderPosition` | 630 |  |
| `Vector3 LeaderForward = Vector3.UnitZ` | 631 |  |
| `float CohesionStrength = 1f` | 632 |  |
| `SwarmTask? CurrentTask` | 633 |  |
| `void AddAgent(SwarmAgent a)` | 636 |  |
| `void BuildFormation()` | 639 | summary>重建阵型槽位并分配给单位。</summary> |
| `void AssignTask(SwarmTask task)` | 647 | summary>分派任务给群体。</summary> |
| `void Update(float dt)` | 660 | summary>每帧更新：编队保持 + 流场跟随 + Boids 避让 + 战术调整。</summary> |
| `void ApplyVariation(float speedJitter = 0.15f, float rangeJitter = 0.2f, float viewJitter = 0.15f)` | 715 | summary>对所有单位施加个体差异。</summary> |
| `void CoordinateAttack(Vector3 target, int batchSize = 3)` | 721 | summary>协调攻击：将单位按攻击范围分组，分批进攻目标。</summary> |

### 源文件 `YamaEngine/AI/TacticalAnalysisSystem.cs`

该文件 716 行；下列 16 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.AI.TacticalRole`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>战术角色。</summary>

#### `YamaEngine.AI.TacticalRoleTraits`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:44`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>角色特性。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float PreferredEngagementRange(TacticalRole role)` | 46 |  |
| `static float PreferredCoverUsage(TacticalRole role)` | 60 |  |
| `static bool PrefersFlanking(TacticalRole role)` | 70 |  |

#### `YamaEngine.AI.ThreatType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>威胁类型。</summary>

#### `YamaEngine.AI.ThreatLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>威胁等级。</summary>

#### `YamaEngine.AI.ThreatAssessment`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>威胁评估结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TargetId` | 102 |  |
| `Vector3 TargetPosition` | 103 |  |
| `ThreatType Type` | 104 |  |
| `ThreatLevel Level` | 105 |  |
| `float ThreatScore;       // 0~1` | 106 |  |
| `float Distance` | 107 |  |
| `bool HasLineOfSight` | 108 |  |
| `bool IsFlanking;          // 是否在侧翼` | 109 |  |
| `bool IsInCover` | 110 |  |
| `float Health;             // 0~1` | 111 |  |
| `float DamagePotential;    // 该目标能造成的伤害潜力` | 112 |  |
| `int EstimatedAllies;      // 估计附近的盟友数` | 113 |  |
| `float LastUpdated` | 114 |  |

#### `YamaEngine.AI.BattleLine`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:124`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 战线。表示敌我双方的接触线。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 AllyCenter` | 126 |  |
| `Vector3 EnemyCenter` | 127 |  |
| `Vector3 Direction;    // 从盟友指向敌人` | 128 |  |
| `float Width;          // 战线宽度` | 129 |  |
| `List<Vector3> AllyPositions` | 130 |  |
| `List<Vector3> EnemyPositions` | 131 |  |
| `float Tension;        // 战线紧张度(0~1)` | 132 |  |

#### `YamaEngine.AI.TacticalObjectiveType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:140`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>战术目标类型。</summary>

#### `YamaEngine.AI.TacticalObjective`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>战术目标。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TacticalObjectiveType Type` | 157 |  |
| `Vector3 TargetPosition` | 158 |  |
| `int? TargetId` | 159 |  |
| `float Priority` | 160 |  |
| `float Deadline;      // 完成期限` | 161 |  |
| `string Description` | 162 |  |
| `bool IsCompleted` | 163 |  |
| `bool IsAborted` | 164 |  |

#### `YamaEngine.AI.EngagementStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:172`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>交战策略。</summary>

#### `YamaEngine.AI.EngagementDecision`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:184`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>交战决策结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EngagementStrategy Strategy` | 186 |  |
| `int? PrimaryTarget` | 187 |  |
| `Vector3? MoveTarget` | 188 |  |
| `Vector3? CoverTarget` | 189 |  |
| `bool ShouldFlank` | 190 |  |
| `FlankingSide FlankSide` | 191 |  |
| `bool ShouldSuppress` | 192 |  |
| `bool ShouldRetreat` | 193 |  |
| `float Urgency;       // 0~1, 紧急程度` | 194 |  |
| `string Reason` | 195 |  |

#### `YamaEngine.AI.SquadMember`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:203`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>小队成员信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AgentId` | 205 |  |
| `TacticalRole Role` | 206 |  |
| `Vector3 Position` | 207 |  |
| `Vector3 Velocity` | 208 |  |
| `float Health` | 209 |  |
| `int FactionId` | 210 |  |
| `bool IsAlive` | 211 |  |
| `int? CurrentTarget` | 212 |  |
| `TacticalObjective? CurrentObjective` | 213 |  |

#### `YamaEngine.AI.SquadStatus`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:217`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>小队状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<SquadMember> Members` | 219 |  |
| `Vector3 Center` | 220 |  |
| `int AliveCount` | 221 |  |
| `float AverageHealth` | 222 |  |
| `float Cohesion;     // 凝聚度 0~1` | 223 |  |
| `float Morale;       // 士气 0~1` | 224 |  |
| `bool IsInCombat` | 225 |  |

#### `YamaEngine.AI.TacticalAnalyzer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:235`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 战术分析器。综合分析战场局势，给出战术建议。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float AnalysisInterval` | 245 | summary>分析频率(秒)。</summary> |
| `TacticalAnalyzer(ISpatialQuery spatial, CoverSystem cover, ThreatField? threat = null)` | 251 |  |
| `ThreatAssessment AssessThreat(SquadMember self, SquadMember enemy, float currentTime)` | 259 | summary>评估威胁。</summary> |
| `SquadStatus AnalyzeSquad(List<SquadMember> members, float currentTime)` | 314 | summary>分析小队状态。</summary> |
| `TacticalReport GenerateReport(SquadStatus ownStatus, List<ThreatAssessment> threats, float currentTime)` | 372 | summary>生成战术报告。</summary> |
| `EngagementDecision MakeEngagementDecision(SquadMember self, TacticalReport report, List<SquadMember> allies)` | 406 | summary>做交战决策。</summary> |
| `void Update(float dt, Action<TacticalReport>? onReport = null)` | 487 | summary>更新(每 AnalysisInterval 秒分析一次)。</summary> |

#### `YamaEngine.AI.TacticalReport`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:502`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>战术报告。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float GeneratedTime` | 504 |  |
| `SquadStatus OwnStatus` | 505 |  |
| `List<ThreatAssessment> Threats` | 506 |  |
| `int EnemyCount` | 507 |  |
| `ThreatAssessment BiggestThreat` | 508 |  |
| `float AverageThreat` | 509 |  |
| `bool ShouldEngage` | 510 |  |
| `bool ShouldRetreat` | 511 |  |
| `bool ShouldFlank` | 512 |  |
| `bool ShouldDefend` | 513 |  |
| `BattleLine? BattleLine` | 514 |  |
| `List<TacticalObjective> SuggestedObjectives` | 515 |  |
| `override string ToString()` | 517 |  |

#### `YamaEngine.AI.TargetAssigner`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:528`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 目标分配器。给小队成员分配敌人目标，避免重复攻击。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<int, int> AssignTargets(List<SquadMember> allies, List<int> enemies, Dictionary<int, Vector3> positions)` | 531 | summary>分配目标(贪心：每个盟友找最近的未分配敌人)。</summary> |
| `Dictionary<int, int> AssignByRole(List<SquadMember> allies, List<ThreatAssessment> threats)` | 557 | summary>分配目标(按角色优先级)。</summary> |

#### `YamaEngine.AI.TacticalCommander`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/TacticalAnalysisSystem.cs:595`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 战术指挥官。综合管理小队的战术决策。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TacticalReport? LastReport` | 603 |  |
| `Dictionary<int, int> TargetAssignments` | 604 |  |
| `TacticalCommander(TacticalAnalyzer analyzer)` | 606 |  |
| `void AssignRoles(List<SquadMember> members)` | 609 | summary>分配角色(基于小队组成)。</summary> |
| `TacticalReport RunAnalysis(List<SquadMember> ownMembers, List<SquadMember> enemies, float time)` | 637 | summary>执行一次完整分析。</summary> |
| `int? GetAssignedTarget(int agentId)` | 665 | summary>获取某 agent 应该攻击的目标。</summary> |
| `List<TacticalObjective> GenerateObjectives(TacticalReport report)` | 669 | summary>生成战术命令(给行为树/GOAP 用)。</summary> |

### 源文件 `YamaEngine/AI/UtilityAISystem.cs`

该文件 710 行；下列 12 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.AI.CurveType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/UtilityAISystem.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>曲线类型。</summary>

#### `YamaEngine.AI.ResponseCurve`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/UtilityAISystem.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 响应曲线。把 input(0~1) 映射到 score(0~1)。 / 阈值/斜率/中心点等参数控制曲线形状。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CurveType Type` | 49 |  |
| `float Slope;       // 斜率` | 50 |  |
| `float Exponent;    // 指数(曲线弯曲程度)` | 51 |  |
| `float Center;      // 中心点(0.5=中点)` | 52 |  |
| `float Threshold;   // 阈值(Step 用)` | 53 |  |
| `float Width;       // 宽度(Gaussian 用)` | 54 |  |
| `Func<float, float>? CustomFn` | 55 |  |
| `static ResponseCurve Linear(float slope = 1f, float center = 0f)` | 57 |  |
| `static ResponseCurve Logistic(float slope = 4f, float center = 0.5f)` | 60 |  |
| `static ResponseCurve Exponential(float exponent = 2f)` | 63 |  |
| `static ResponseCurve Logarithmic()` | 66 |  |
| `static ResponseCurve Gaussian(float center = 0.5f, float width = 0.2f)` | 69 |  |
| `static ResponseCurve Step(float threshold = 0.5f)` | 72 |  |
| `static ResponseCurve InverseLinear(float slope = -1f, float center = 1f)` | 75 |  |
| `static ResponseCurve Custom(Func<float, float> fn)` | 78 |  |
| `float Evaluate(float input)` | 82 | summary>对 input 求值，返回 0~1。</summary> |

#### `YamaEngine.AI.Consideration`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/UtilityAISystem.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 考虑因素。一个 input 值经过 curve 转换得到一个 0~1 分数。 / 比如 "血量低 -> 想治疗的分数高"。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 112 |  |
| `Func<UtilityAIContext, float> InputFn` | 114 | summary>从上下文获取 input 值(0~1 归一化)。</summary> |
| `ResponseCurve Curve` | 116 | summary>响应曲线。</summary> |
| `float Weight = 1f` | 118 | summary>权重(影响最终分数)。</summary> |
| `bool Enabled = true` | 120 | summary>是否启用。</summary> |
| `bool InvertInput = false` | 122 | summary>逆操作(input 反转，比如把"血量高"转成"血量低")。</summary> |
| `Consideration(string name, Func<UtilityAIContext, float> inputFn, ResponseCurve curve)` | 124 |  |
| `float Score(UtilityAIContext ctx)` | 130 | summary>计算分数。</summary> |
| `override string ToString()` | 143 |  |

#### `YamaEngine.AI.ScoringMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/UtilityAISystem.cs:151`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>多个 consideration 分数合并方式。</summary>

#### `YamaEngine.AI.UtilityAction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/UtilityAISystem.cs:174`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 效用动作。包含多个考虑因素，最终分数决定是否被选中。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 176 |  |
| `List<Consideration> Considerations = new()` | 177 |  |
| `ScoringMethod Method = ScoringMethod.Multiply` | 178 |  |
| `float BaseWeight = 1f` | 180 | summary>动作基础权重(在所有 action 之间的相对权重)。</summary> |
| `Action<UtilityAIContext>? Executor` | 182 | summary>动作的执行器。</summary> |
| `Func<UtilityAIContext, bool>? CanExecute` | 184 | summary>是否当前可执行。</summary> |
| `float CoolDown = 0f` | 186 | summary>执行冷却(秒)。</summary> |
| `float LastExecutedTime = -1e9f` | 188 | summary>上次执行时间。</summary> |
| `bool IsContinuous = false` | 190 | summary>是否在持续执行(每帧 tick)。</summary> |
| `Func<UtilityAIContext, bool>? ShouldStop` | 192 | summary>持续执行时的结束条件。</summary> |
| `float Anchor = 0f; // 0=无锚点` | 194 | summary>加锚点(避免一个 consideration 为 0 直接清零整体)。</summary> |
| `float MinScoreThreshold = 0f` | 196 | summary>最小分数阈值(低于此分数不参与选择)。</summary> |
| `float CurrentScore` | 198 | summary>当前分数(调试用)。</summary> |
| `UtilityAction(string name)` | 200 |  |
| `UtilityAction AddConsideration(Consideration c)` | 202 |  |
| `float CalculateScore(UtilityAIContext ctx)` | 209 | summary>计算最终分数。</summary> |
| `bool CanRun(UtilityAIContext ctx)` | 305 | summary>是否可执行(冷却 + CanExecute 检查)。</summary> |
| `void Execute(UtilityAIContext ctx)` | 313 | summary>执行动作。</summary> |
| `override string ToString()` | 319 |  |

#### `YamaEngine.AI.UtilityAIContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/UtilityAISystem.cs:330`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / Utility AI 上下文。提供 consideration 需要的 input。 / 由 agent 系统每帧填充。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AgentId` | 332 |  |
| `float CurrentTime` | 333 |  |
| `object? AgentObject` | 334 |  |
| `Dictionary<string, float> Variables = new()` | 336 | summary>关键变量缓存(给 InputFn 快速访问)。</summary> |
| `Dictionary<string, object> Memory = new()` | 338 | summary>外部提供的数据(感知/记忆/世界状态)。</summary> |
| `UtilityAIContext(int agentId)` | 340 |  |
| `float GetVar(string key, float def = 0f)` | 342 |  |
| `void SetVar(string key, float v)` | 344 |  |
| `T? GetMemory<T>(string key) where T : class` | 346 |  |
| `void SetMemory(string key, object value)` | 349 |  |

#### `YamaEngine.AI.UtilityAIBrain`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/UtilityAISystem.cs:359`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / Utility AI 大脑。每帧给所有 action 评分，选最高分执行。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UtilityAction? CurrentAction` | 367 | summary>当前执行的动作。</summary> |
| `float DecisionInterval = 0.2f` | 369 | summary>决策间隔(秒)。0=每帧决策，>0=按间隔。</summary> |
| `SelectionStrategy Strategy = SelectionStrategy.HighestScore` | 371 | summary>选择策略。</summary> |
| `float InertiaWeight = 0.1f` | 373 | summary>历史加权(避免动作频繁切换)。越大越粘。</summary> |
| `float ExplorationRate = 0f` | 375 | summary>随机探索概率(偶尔选非最优，增加多样性)。</summary> |
| `float BestScore` | 377 | summary>当前最优分数(调试)。</summary> |
| `int ActionCount` | 379 |  |
| `IReadOnlyList<UtilityAction> Actions` | 380 |  |
| `event Action<UtilityAction?>? OnActionChanged` | 382 |  |
| `UtilityAIBrain()` | 386 |  |
| `void AddAction(UtilityAction action)` | 388 |  |
| `void RemoveAction(string name)` | 389 |  |
| `void ClearActions()` | 390 |  |
| `void SetContext(UtilityAIContext context)` | 391 |  |
| `void Update(float dt)` | 394 | summary>每帧更新。</summary> |
| `void ForceAction(string name)` | 478 | summary>强制切换到指定动作(无视评分)。</summary> |
| `void Stop()` | 485 | summary>停止当前动作。</summary> |
| `List<(string name, float score)> GetAllScores()` | 488 | summary>获取所有动作的当前分数(调试/UI 用)。</summary> |

#### `YamaEngine.AI.SelectionStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/UtilityAISystem.cs:502`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>动作选择策略。</summary>

#### `YamaEngine.AI.ConsiderationPresets`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/UtilityAISystem.cs:515`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>常见考虑因素预设。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Consideration LowHealth(Func<UtilityAIContext, float> healthFn)` | 518 | summary>血量低 -> 高分(想治疗)。</summary> |
| `static Consideration FullHealth(Func<UtilityAIContext, float> healthFn)` | 522 | summary>血量满 -> 高分(可攻击)。</summary> |
| `static Consideration EnemyClose(Func<UtilityAIContext, float> distFn)` | 526 | summary>敌人近距离 -> 高分(可攻击)。</summary> |
| `static Consideration EnemyFar(Func<UtilityAIContext, float> distFn)` | 530 | summary>敌人远距离 -> 高分(需追击)。</summary> |
| `static Consideration HasAmmo(Func<UtilityAIContext, float> ammoFn)` | 534 | summary>弹药充足 -> 高分(可射击)。</summary> |
| `static Consideration LowAmmo(Func<UtilityAIContext, float> ammoFn)` | 538 | summary>弹药少 -> 高分(需装弹)。</summary> |
| `static Consideration TargetVisible(Func<UtilityAIContext, bool> visibleFn)` | 542 | summary>目标可见 -> 高分。</summary> |
| `static Consideration HighThreat(Func<UtilityAIContext, float> threatFn)` | 546 | summary>威胁等级高 -> 高分(需逃跑)。</summary> |
| `static Consideration HighFatigue(Func<UtilityAIContext, float> fatigueFn)` | 550 | summary>疲劳度高 -> 高分(需休息)。</summary> |
| `static Consideration CoverAvailable(Func<UtilityAIContext, float> coverFn)` | 554 | summary>附近有掩体 -> 高分(可躲藏)。</summary> |
| `static Consideration Hungry(Func<UtilityAIContext, float> hungerFn)` | 558 | summary>饥饿 -> 高分(需觅食)。</summary> |
| `static Consideration Idle(Func<UtilityAIContext, bool> idleFn)` | 562 | summary>空闲 -> 高分(可游荡)。</summary> |

#### `YamaEngine.AI.UtilityActionPresets`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/UtilityAISystem.cs:571`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>常见效用动作预设。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static UtilityAction Attack(` | 574 | summary>攻击动作。</summary> |
| `static UtilityAction Flee(` | 593 | summary>逃跑动作。</summary> |
| `static UtilityAction Reload(` | 607 | summary>装弹动作。</summary> |
| `static UtilityAction Wander(` | 621 | summary>游荡动作。</summary> |
| `static UtilityAction Heal(` | 635 | summary>治疗动作。</summary> |

#### `YamaEngine.AI.ConsiderationExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/AI/UtilityAISystem.cs:650`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary>Consideration 配置扩展方法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Consideration With(this Consideration c, Action<Consideration> config)` | 652 |  |

#### `YamaEngine.AI.UtilityAIManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/UtilityAISystem.cs:666`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / Utility AI 管理器。管理多个 agent 的大脑。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 671 |  |
| `float GlobalDecisionInterval` | 672 |  |
| `void Register(int agentId, UtilityAIBrain brain, UtilityAIContext context)` | 674 |  |
| `void Unregister(int agentId)` | 683 |  |
| `UtilityAIBrain? GetBrain(int agentId)` | 689 |  |
| `void Update(float dt)` | 692 |  |
| `void SetVariable(int agentId, string key, float value)` | 698 |  |
| `void BroadcastVariable(string key, float value)` | 704 |  |

### 源文件 `YamaEngine/AI/ZoneGraphSystem.cs`

该文件 2050 行；下列 17 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`

#### `YamaEngine.AI.ZoneLaneType`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 车道类型。对齐 UE5 ZoneGraph 中 ZoneLaneType 的语义，描述一条车道的通行方式。 / 不同车道类型决定了哪些代理（行人/车辆/自行车等）可以使用该车道，

#### `YamaEngine.AI.ZoneLaneDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 车道通行方向。对齐 UE5 ZoneGraph 中车道的单向/双向属性。 / 单向车道仅允许从 Start 流向 End；双向车道两个方向均可通行。

#### `YamaEngine.AI.ZoneTag`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:103`
- 继承/泛型尾缀：`: ulong`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`

#### `YamaEngine.AI.TrafficLightPhase`

- 类别：`public enum`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:151`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 信号灯相位。对齐 UE5 交通流系统中路口信号灯的简化模型。 / 绿灯允许通行，黄灯警示即将变红，红灯禁止通行。

#### `YamaEngine.AI.ZoneLane`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:170`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 车道：一条带状通行区域，是 ZoneGraph 图中的基本节点。对齐 UE5 中 FZoneLaneData。 / 一条车道由一条样条（SplinePoints，至少 2 个点）定义中心线，配合宽度 Width

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LaneId` | 173 | summary>车道唯一标识符（LaneId）。</summary> |
| `List<Vector3> SplinePoints` | 175 | summary>车道中心线样条点（至少 2 个点：起点与终点，中间点构成曲线）。</summary> |
| `Vector3 Start` | 177 | summary>车道起点世界坐标（= SplinePoints[0]）。</summary> |
| `Vector3 End` | 179 | summary>车道终点世界坐标（= SplinePoints[最后一个]）。</summary> |
| `Vector3 RightVec` | 181 | summary>车道右侧法向（归一化，垂直于车道前进方向，在 XZ 平面内）。</summary> |
| `float Width` | 183 | summary>车道宽度（世界单位）。</summary> |
| `ZoneLaneType LaneType` | 185 | summary>车道类型。</summary> |
| `ZoneTag Tags` | 187 | summary>区域标签。</summary> |
| `float SpeedLimit` | 189 | summary>限速（单位：米/秒）。0 表示无限制。</summary> |
| `ZoneLaneDirection Direction` | 191 | summary>通行方向（单向/双向）。</summary> |
| `List<int> ConnectedLanes` | 193 | summary>下游连接的车道 ID 列表（形成有向图的邻接表）。</summary> |
| `int ZoneId` | 195 | summary>所属区域 ID（ZoneId，用于将多条车道归组到一个逻辑区域）。</summary> |
| `float Length` | 197 | summary>车道长度（沿样条累积长度，自动计算）。</summary> |
| `ZoneLane(int laneId, List<Vector3> splinePoints, float width,` | 205 | summary>构造车道并自动计算派生属性（Start/End/RightVec/Length）。</summary> |
| `Vector3 GetPositionAtT(float t)` | 261 | summary> |
| `Vector3 GetPositionAtDistance(float distance)` | 271 | summary> |
| `Vector3 GetClosestPoint(Vector3 pos)` | 296 | summary> |
| `float GetTAtClosestPoint(Vector3 pos)` | 334 | summary> |
| `bool HasTag(ZoneTag tag)` | 368 | summary>判断车道是否拥有指定标签（位与运算）。</summary> |
| `bool HasAllTags(ZoneTag required)` | 371 | summary>判断车道是否拥有全部指定标签。</summary> |
| `bool HasAnyTag(ZoneTag any)` | 374 | summary>判断车道是否拥有任意指定标签。</summary> |
| `bool ContainsPointXZ(Vector3 pos)` | 380 | summary> |
| `Vector2 BoundsMinXZ` | 390 | summary>车道的 XZ 包围盒最小角（用于空间哈希）。</summary> |
| `Vector2 BoundsMaxXZ` | 405 | summary>车道的 XZ 包围盒最大角（用于空间哈希）。</summary> |

#### `YamaEngine.AI.ZoneShape`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:429`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 区域形状：由多边形边界描述的开放区域（广场、庭院、停车场等）。 / 对齐 UE5 ZoneGraph 中的 ZoneShape 概念。与车道（带状）不同，形状是面状区域，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ShapeId` | 432 | summary>形状唯一标识符（ShapeId）。</summary> |
| `List<Vector3> Points` | 434 | summary>多边形顶点列表（按顺序连接形成闭合边界）。</summary> |
| `ZoneTag Tags` | 436 | summary>区域标签。</summary> |
| `Vector3 BoundsMin` | 438 | summary>XZ 包围盒最小角（自动计算，加速 ContainsPoint 的快速剔除）。</summary> |
| `Vector3 BoundsMax` | 440 | summary>XZ 包围盒最大角（自动计算）。</summary> |
| `ZoneShape(int shapeId, List<Vector3> points, ZoneTag tags)` | 443 | summary>构造形状并自动计算包围盒。</summary> |
| `bool ContainsPoint(Vector3 pos)` | 478 | summary> |
| `bool HasTag(ZoneTag tag)` | 506 | summary>判断形状是否拥有指定标签。</summary> |
| `bool HasAllTags(ZoneTag required)` | 509 | summary>判断形状是否拥有全部指定标签。</summary> |
| `Vector2 CenterXZ` | 512 | summary>形状中心的 XZ 坐标（包围盒中心，用于空间哈希）。</summary> |

#### `YamaEngine.AI.ZoneSpatialHash`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:526`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / XZ 平面空间哈希索引。对齐 UE5 ZoneGraph 中用于加速邻近查询的空间分区结构。 / 将世界 XZ 平面划分为固定大小的格子（Cell），每个格子记录覆盖该格子的

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CellSize` | 529 | summary>格子大小（世界单位）。应大于最大车道宽度，保证查询精度。</summary> |
| `Dictionary<(int cx, int cz), List<int>> LaneCells` | 531 | summary>车道格子索引：键=(cellX, cellZ)，值=覆盖该格子的车道 ID 列表。</summary> |
| `Dictionary<(int cx, int cz), List<int>> ShapeCells` | 533 | summary>形状格子索引：键=(cellX, cellZ)，值=覆盖该格子的形状 ID 列表。</summary> |
| `ZoneSpatialHash(float cellSize = 16f)` | 536 | summary>构造空间哈希并指定格子大小。</summary> |
| `(int cx, int cz) WorldToCell(float x, float z)` | 544 | summary>将世界坐标转换为格子坐标。</summary> |
| `void Clear()` | 550 | summary>清空所有索引数据。</summary> |
| `void AddLane(ZoneLane lane)` | 560 | summary> |
| `void AddShape(ZoneShape shape)` | 585 | summary> |
| `List<int> GetLanesAtCell(Vector3 pos)` | 606 | summary>查询指定位置所在格子中的所有车道 ID（不含去重）。</summary> |
| `List<int> GetLanesNear(Vector3 pos, float radius)` | 618 | summary> |
| `List<int> GetShapesNear(Vector3 pos)` | 643 | summary>查询指定位置附近的所有形状 ID（去重）。</summary> |
| `List<int> GetShapesNear(Vector3 pos, float radius)` | 652 | summary>查询指定位置附近指定半径内的所有形状 ID（去重）。</summary> |

#### `YamaEngine.AI.ZoneGraphData`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:686`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 区域图数据。对齐 UE5 中 FZoneGraphData，是整个 ZoneGraph 系统的核心数据容器。 / 持有所有车道与形状的字典，以及用于加速查询的空间哈希索引。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<int, ZoneLane> Lanes` | 689 | summary>车道字典，键为 LaneId。</summary> |
| `Dictionary<int, ZoneShape> Shapes` | 691 | summary>形状字典，键为 ShapeId。</summary> |
| `ZoneSpatialHash SpatialHash` | 693 | summary>XZ 空间哈希索引（加速邻近查询）。</summary> |
| `float HashCellSize` | 695 | summary>空间哈希格子大小。</summary> |
| `ZoneGraphData(float hashCellSize = 16f)` | 699 | summary>构造空区域图数据。</summary> |
| `int LaneCount` | 708 | summary>车道总数。</summary> |
| `int ShapeCount` | 710 | summary>形状总数。</summary> |
| `void AddLane(ZoneLane lane)` | 713 | summary>添加一条车道到区域图。</summary> |
| `void AddShape(ZoneShape shape)` | 719 | summary>添加一个形状到区域图。</summary> |
| `ZoneLane? GetLane(int laneId)` | 725 | summary>按 LaneId 获取车道（不存在返回 null）。</summary> |
| `ZoneShape? GetShape(int shapeId)` | 731 | summary>按 ShapeId 获取形状（不存在返回 null）。</summary> |
| `bool RemoveLane(int laneId)` | 737 | summary>移除指定车道。</summary> |
| `bool RemoveShape(int shapeId)` | 740 | summary>移除指定形状。</summary> |
| `void BuildSpatialHash()` | 747 | summary> |
| `ZoneLane? FindNearestLane(Vector3 pos, ZoneTag? requiredTags = null)` | 764 | summary> |
| `List<ZoneLane> FindLanesInRadius(Vector3 pos, float radius)` | 820 | summary> |
| `ZoneShape? FindNearestShape(Vector3 pos)` | 862 | summary> |
| `List<ZoneLane> GetConnectedLanes(int laneId)` | 903 | summary> |
| `List<int> GetConnectedLaneIds(int laneId)` | 918 | summary>获取指定车道的所有下游连接车道 ID 列表。</summary> |

#### `YamaEngine.AI.ZonePath`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:935`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 区域路径：由车道序列组成的路径。对齐 UE5 中 FZoneGraphPath。 / 由 ZonePathfinder 的 A* 搜索结果构建，记录途经的车道 ID 列表与总长度，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<int> LaneIds` | 938 | summary>途经的车道 ID 列表（按通行顺序）。</summary> |
| `float TotalLength` | 940 | summary>路径总长度（所有车道长度之和）。</summary> |
| `ZoneGraphData? Graph` | 942 | summary>引用的区域图数据（用于解析车道位置）。</summary> |
| `ZonePath()` | 945 | summary>构造空路径。</summary> |
| `ZonePath(List<int> laneIds, ZoneGraphData graph)` | 953 | summary>从车道 ID 列表与区域图构建路径并计算总长度。</summary> |
| `bool IsValid` | 967 | summary>路径是否有效（至少包含一条车道）。</summary> |
| `int SegmentCount` | 970 | summary>路径中车道段数。</summary> |
| `Vector3 GetPositionAtDistance(float distance)` | 979 | summary> |
| `Vector3 GetPositionAtT(float t)` | 1005 | summary> |

#### `YamaEngine.AI.ZonePathfinder`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:1023`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 区域寻路器：在车道图上执行 A* 寻路。对齐 UE5 ZoneGraph 的路径规划。 / 代价函数 = 车道长度 + 标签成本调整：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ZoneGraphData Graph` | 1026 | summary>引用的区域图数据。</summary> |
| `ZoneTag PreferenceTags` | 1028 | summary>偏好标签：拥有这些标签的车道代价降低（乘以折扣系数）。</summary> |
| `float PreferenceDiscount = 0.5f` | 1030 | summary>偏好折扣系数（0~1，越小越偏好）。</summary> |
| `ZoneTag PenaltyTags` | 1032 | summary>惩罚标签：拥有这些标签的车道代价增加（乘以惩罚系数）。</summary> |
| `float PenaltyMultiplier = 2.0f` | 1034 | summary>惩罚系数（>1，越大越避免）。</summary> |
| `ZonePathfinder(ZoneGraphData graph)` | 1037 | summary>构造寻路器并绑定区域图。</summary> |
| `ZonePath? FindPath(int startLaneId, int endLaneId, ZoneTag? requiredTags = null)` | 1050 | summary> |
| `float LaneCost(ZoneLane lane)` | 1122 | summary> |
| `float Heuristic(ZoneLane a, ZoneLane b)` | 1140 | summary> |

#### `YamaEngine.AI.ZoneGraphComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:1171`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 区域图组件。挂载到需要在 ZoneGraph 中导航的实体上，记录实体当前所在的 / 车道 ID、沿车道的参数 t（0=起点, 1=终点）以及期望切换到的目标车道 ID。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CurrentLaneId` | 1174 | summary>当前所在车道 ID（0 表示尚未绑定到任何车道）。</summary> |
| `float LaneT` | 1176 | summary>沿当前车道的参数 t（0=起点, 1=终点），由 ZoneGraphSystem 每帧更新。</summary> |
| `int DesiredLaneId` | 1178 | summary>期望切换到的目标车道 ID（0 表示无目标，由行为树/上层逻辑设置）。</summary> |
| `bool HasLane` | 1181 | summary>是否已绑定到某条车道。</summary> |
| `bool HasDesiredLane` | 1183 | summary>是否有期望的目标车道。</summary> |

#### `YamaEngine.AI.ZoneGraphSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:1198`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 区域图系统。实现 ECS 的 ISystem 接口，对齐 UE5 中 ZoneGraph 运行时管理职责： / 1. 每帧更新所有 ZoneGraphComponent 实体：根据 TransformComponent.Position

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1201 | summary>系统名称。</summary> |
| `ZoneGraphData Graph` | 1204 | summary>该系统拥有并维护的区域图数据。</summary> |
| `ZonePathfinder Pathfinder` | 1207 | summary>区域寻路器（基于 Graph 构建）。</summary> |
| `NavigationSystem? BoundNavigation` | 1210 | summary>绑定的导航系统（用于将 ZoneGraph 路径下采样到 NavMesh）。</summary> |
| `static ZoneGraphSystem? Active` | 1213 | summary>全局活跃实例（供行为树/游戏逻辑访问，与 SmartObjectsSystem 的模式一致）。</summary> |
| `float RebindDistance = 4f` | 1216 | summary>每帧更新时重绑车道的距离阈值（超出此距离才重新查找最近车道）。</summary> |
| `ZoneGraphSystem() : this(hashCellSize: 16f)` | 1219 | summary>构造系统，创建空区域图与寻路器并设为 Active。</summary> |
| `ZoneGraphSystem(float hashCellSize)` | 1222 | summary>构造系统并指定空间哈希格子大小。</summary> |
| `void SetGraph(ZoneGraphData graph)` | 1230 | summary>设置区域图数据（替换内部图，并重建寻路器）。</summary> |
| `void BindNavigation(NavigationSystem navigation)` | 1237 | summary>绑定导航系统（启用 ZoneGraph -> NavMesh 路径下采样）。</summary> |
| `void RegisterAgent(EntityComponentSystem ecs, int entityId)` | 1242 | summary> |
| `ZonePath? FindPathToPosition(EntityComponentSystem ecs, int entityId, Vector3 targetPos)` | 1259 | summary> |
| `List<Vector3>? BuildNavMeshWaypoints(ZonePath path, Vector3 currentPos, int samplesPerLane = 3)` | 1279 | summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 1314 | summary> |

#### `YamaEngine.AI.ZoneLaneFollowing`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:1411`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 车道跟随行为。对齐 UE5 中沿 ZoneGraph 车道移动的 Steering 行为。 / 代理沿当前车道前进方向移动，在车道上向前看一段距离（LookAheadDistance）

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ZoneGraphData Graph` | 1414 | summary>引用的区域图数据。</summary> |
| `float LookAheadDistance = 3f` | 1416 | summary>前视距离：在当前车道上向前看多远取目标位置。</summary> |
| `float EndThreshold = 0.95f` | 1418 | summary>到达车道终点的阈值（t > 此值视为到达终点）。</summary> |
| `ZoneLaneFollowing(ZoneGraphData graph)` | 1421 | summary>构造车道跟随行为并绑定区域图。</summary> |
| `bool Update(int entityId, float dt, EntityComponentSystem ecs, out Vector3 desiredMoveDir)` | 1434 | summary> |

#### `YamaEngine.AI.ZoneTrafficSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:1530`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 交通流系统。对齐 UE5 ZoneGraph 交通流模拟的简化版本。 / 功能：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ZoneGraphData Graph` | 1533 | summary>引用的区域图数据。</summary> |
| `Dictionary<int, List<int>> LaneOccupancy` | 1536 | summary>车道占用表：LaneId -> 该车道上的实体 ID 列表。</summary> |
| `Dictionary<int, TrafficLightRuntime> TrafficLights` | 1539 | summary>信号灯状态表：LaneId -> 信号灯运行时状态。</summary> |
| `float GreenDuration = 15f` | 1542 | summary>绿灯持续时间（秒）。</summary> |
| `float YellowDuration = 3f` | 1544 | summary>黄灯持续时间（秒）。</summary> |
| `float RedDuration = 12f` | 1546 | summary>红灯持续时间（秒）。</summary> |
| `int CongestionThreshold = 8` | 1549 | summary>每条车道最大占用数（超过则视为拥堵）。</summary> |
| `ZoneTrafficSystem(ZoneGraphData graph)` | 1552 | summary>构造交通流系统并绑定区域图。</summary> |
| `void InitializeTrafficLights()` | 1564 | summary> |
| `void RegisterEntity(int entityId, int laneId)` | 1590 | summary> |
| `void UnregisterEntity(int entityId, int laneId)` | 1604 | summary> |
| `void UnregisterEntityFromAll(int entityId)` | 1615 | summary>从所有车道占用表中移除实体（实体被销毁时调用）。</summary> |
| `int GetLaneOccupancyCount(int laneId)` | 1629 | summary>获取指定车道上的实体数量。</summary> |
| `List<int> GetLaneOccupants(int laneId)` | 1635 | summary>获取指定车道上的实体 ID 列表（只读副本）。</summary> |
| `bool IsLaneCongested(int laneId)` | 1643 | summary>判断指定车道是否拥堵（占用数超过阈值）。</summary> |
| `TrafficLightPhase GetLightPhase(int laneId)` | 1649 | summary>获取指定车道的信号灯相位（无信号灯返回 Green）。</summary> |
| `bool CanPass(int laneId)` | 1657 | summary>判断指定车道是否允许通行（绿灯或无信号灯）。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 1666 | summary> |
| `void UpdateLights(float dt)` | 1694 | summary>推进所有信号灯的计时器并执行相位切换。</summary> |

#### `YamaEngine.AI.TrafficLightRuntime`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:1736`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 信号灯运行时状态。记录当前相位与计时器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TrafficLightPhase Phase` | 1739 | summary>当前信号灯相位。</summary> |
| `float Timer` | 1741 | summary>当前相位已持续时间（秒）。</summary> |
| `float PhaseOffset` | 1743 | summary>初始相位偏移（秒，用于交错放行）。</summary> |

#### `YamaEngine.AI.ZoneGraphBuilder`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:1756`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 区域图构建器。对齐 UE5 中 ZoneGraph 的构建流程。 / 提供流式 API：通过 AddLaneFromSpline / AddShapeFromPolygon 添加车道与形状，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<ZoneLane> Lanes` | 1759 | summary>已添加的车道列表（按添加顺序）。</summary> |
| `List<ZoneShape> Shapes` | 1761 | summary>已添加的形状列表（按添加顺序）。</summary> |
| `int NextLaneId = 1` | 1763 | summary>下一个车道 ID（自增）。</summary> |
| `int NextShapeId = 1` | 1765 | summary>下一个形状 ID（自增）。</summary> |
| `float HashCellSize = 16f` | 1767 | summary>空间哈希格子大小（传入 Build 的 ZoneGraphData）。</summary> |
| `ZoneGraphBuilder()` | 1770 | summary>构造空构建器。</summary> |
| `ZoneGraphBuilder(float hashCellSize) : this()` | 1777 | summary>构造构建器并指定空间哈希格子大小。</summary> |
| `int AddLaneFromSpline(List<Vector3> splinePoints, float width,` | 1791 | summary> |
| `int AddShapeFromPolygon(List<Vector3> poly, ZoneTag tags)` | 1810 | summary> |
| `void ConnectLanes(int fromId, int toId)` | 1828 | summary> |
| `void ConnectLanesBidirectional(int laneA, int laneB)` | 1840 | summary> |
| `void SetSpeedLimit(int laneId, float speedLimit)` | 1847 | summary>设置车道限速。</summary> |
| `void SetDirection(int laneId, ZoneLaneDirection direction)` | 1854 | summary>设置车道通行方向。</summary> |
| `void SetZoneId(int laneId, int zoneId)` | 1861 | summary>设置车道所属区域 ID。</summary> |
| `ZoneGraphData Build()` | 1872 | summary> |
| `void Clear()` | 1884 | summary>清空构建器中的所有数据（重置为初始状态）。</summary> |

#### `YamaEngine.AI.ZoneGraphDebugger`

- 类别：`public class`
- 声明位置：`YamaEngine/AI/ZoneGraphSystem.cs:1901`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.AI`
- 源码注释摘要：summary> / 区域图调试器。对齐 UE5 编辑器中 ZoneGraph 的调试可视化功能。 / 提供接口返回所有车道线段与形状边界，供编辑器视口绘制。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ZoneGraphData Graph` | 1904 | summary>引用的区域图数据。</summary> |
| `ZoneGraphDebugger(ZoneGraphData graph)` | 1907 | summary>构造调试器并绑定区域图。</summary> |
| `List<(Vector3 start, Vector3 end, ZoneTag tags)> GetLaneSegments()` | 1917 | summary> |
| `List<(Vector3 start, Vector3 end, ZoneTag tags)> GetLaneBoundaries()` | 1936 | summary> |
| `List<List<Vector3>> GetShapeOutlines()` | 1967 | summary> |
| `List<(Vector3 from, Vector3 to)> GetLaneConnections()` | 1986 | summary> |
| `string GetDebugInfo()` | 2005 | summary> |
| `Dictionary<ZoneLaneType, int> GetLaneTypeStats()` | 2037 | summary> |

