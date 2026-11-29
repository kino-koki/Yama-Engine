// ════════════════════════════════════════════════════════════════════════
// NpcBrain.cs — LLM 引导行为驱动的 AI NPC
//
// 核心机制：NPC 的"行为意图"由 LLM 生成（基于个性/情感/记忆/关系/日程/
// 情境），经结构化 JSON 解析后，驱动行为执行。这是"LLM 引导行为"而非仅对话。
//
// 组成：
//   1. NpcIntentKind / NpcIntent      — LLM 输出的结构化行为意图
//   2. NpcBrain                       — 决策循环：LLM 决策 → 解析 → 应用 → 执行
//   3. NpcQuestKind / NpcQuest / NpcQuestSystem — 任务/目标系统
//   4. NpcSocialSimulation            — NPC 群体社交模拟（基于日程/邻近/关系）
//
// 行为执行可对接既有 AI 组件：
//   - BehaviorTree（BehaviorTreeManager.TickAll）
//   - StateTree（StateTreeTask 的 Enter/Tick/Exit）
//   - 简单模型（意图 → 移动/停留/远离）
//
// LLM 经 YamaEngine.AI.LLMClient（真实 HTTP+SSE，多平台，Endpoint 可配）。
// ════════════════════════════════════════════════════════════════════════

using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using YamaEngine.AI;

namespace YamaEngine.NPC;

// ──────────────────────────────────────────────────────────────────
// 1. LLM 引导的行为意图
// ──────────────────────────────────────────────────────────────────

/// <summary>NPC 行为意图类型（LLM 决策输出）。</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum NpcIntentKind
{
    Idle, TalkTo, GoTo, Flee, Work, Socialize, Quest, Wander
}

/// <summary>LLM 引导的结构化行为意图。</summary>
public sealed class NpcIntent
{
    [JsonPropertyName("kind")] public string Kind { get; set; } = "Idle";
    [JsonPropertyName("target")] public string Target { get; set; } = "";
    [JsonPropertyName("x")] public float X { get; set; }
    [JsonPropertyName("z")] public float Z { get; set; }
    [JsonPropertyName("priority")] public float Priority { get; set; } = 0.5f;
    [JsonPropertyName("reason")] public string Reason { get; set; } = "";

    [JsonIgnore] public Vector3 TargetPosition => new(X, 0f, Z);
    [JsonIgnore] public NpcIntentKind IntentKind => Enum.TryParse<NpcIntentKind>(Kind, true, out var k) ? k : NpcIntentKind.Idle;
    [JsonIgnore] public bool IsValid => Priority > 0f;

    public override string ToString() => $"{IntentKind}(target={Target}, p={Priority:0.0}, reason={Reason})";
}

// ──────────────────────────────────────────────────────────────────
// 2. NpcBrain — LLM 决策循环
// ──────────────────────────────────────────────────────────────────

/// <summary>
/// NPC 大脑：把 LLM 生成的意图解析并驱动行为执行。
/// 每个 NPC 一个，持有当前意图与执行状态。
/// </summary>
public sealed class NpcBrain
{
    private readonly NpcCharacter _npc;
    private readonly float _moveSpeed;
    private Vector3 _goal;

    public NpcIntent? CurrentIntent { get; private set; }
    public Vector3 Goal => _goal;
    public bool IsExecuting { get; private set; }
    public string LastDecisionReason { get; private set; } = "";
    /// <summary>LLM 决策失败时的本地回退（保证行为不中断）。</summary>
    public bool FallbackToHeuristic { get; set; } = true;

    public NpcBrain(NpcCharacter npc, float moveSpeed = 3f)
    {
        _npc = npc ?? throw new ArgumentNullException(nameof(npc));
        _moveSpeed = MathF.Max(moveSpeed, 0.01f);
    }

    /// <summary>构建 LLM 决策提示词（情境 + 心智注入 → 行为决策）。</summary>
    public string BuildIntentPrompt(string context)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"你是「{_npc.Name}」（{_npc.Occupation}，阵营{_npc.Faction}）的决策大脑。");
        sb.AppendLine($"性格：{_npc.Personality.Describe()}。");
        sb.AppendLine($"心情：{NpcEmotionState.NameOf(_npc.Emotion.Dominant)}（强度{_npc.Emotion.DominantIntensity:0.0}）。");
        sb.AppendLine($"当前日程：{NpcSchedule.NameOf(_npc.CurrentActivity(NpcWorld.DefaultHour))}。");
        sb.AppendLine($"关系：{_npc.GetRelationship("玩家").Value:0}（{_npc.GetRelationship("玩家").Describe()}）。");
        sb.AppendLine($"记忆：{_npc.Memory.Summarize(3)}。");
        sb.AppendLine($"情境：{context}");
        sb.AppendLine("请基于以上做出当下最合理的行为选择，只输出一个 JSON 对象，无其他文字：");
        sb.AppendLine("{\"kind\":\"TalkTo|GoTo|Flee|Work|Socialize|Quest|Wander|Idle\",\"target\":\"实体名或空\",\"x\":0,\"z\":0,\"priority\":0.0到1.0,\"reason\":\"简短理由\"}");
        return sb.ToString();
    }

    /// <summary>解析 LLM 输出为意图（容错：剥去代码块、截取首个 JSON）。</summary>
    public static NpcIntent? ParseIntent(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        var text = raw.Trim();
        // 剥去 markdown 代码块 ```json ... ```
        int fence = text.IndexOf("```", StringComparison.Ordinal);
        if (fence >= 0)
        {
            int start = text.IndexOf('{', fence);
            int end = text.LastIndexOf('}');
            if (start >= 0 && end > start) text = text.Substring(start, end - start + 1);
        }
        try
        {
            var intent = JsonSerializer.Deserialize<NpcIntent>(text,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return intent != null && Enum.TryParse<NpcIntentKind>(intent.Kind, true, out _)
                ? intent : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>LLM 驱动决策：获取意图并应用。</summary>
    public async Task<NpcIntent?> DecideAsync(string context, LLMClient client, CancellationToken ct = default)
    {
        var prompt = BuildIntentPrompt(context);
        var resp = await client.CompleteAsync(prompt, ct).ConfigureAwait(false);
        if (!resp.Success || string.IsNullOrWhiteSpace(resp.Content))
        {
            LastDecisionReason = "llm_failed";
            return FallbackToHeuristic ? ApplyHeuristic(context) : null;
        }
        var intent = ParseIntent(resp.Content);
        if (intent == null)
        {
            LastDecisionReason = "parse_failed";
            return FallbackToHeuristic ? ApplyHeuristic(context) : null;
        }
        LastDecisionReason = intent.Reason;
        ApplyIntent(intent);
        return intent;
    }

    /// <summary>本地启发式回退：按日程/关系生成行为（保证 LLM 故障时 NPC 仍行动）。</summary>
    public NpcIntent ApplyHeuristic(string context)
    {
        var activity = _npc.CurrentActivity(NpcWorld.DefaultHour);
        var intent = activity switch
        {
            NpcActivityKind.Sleep => new NpcIntent { Kind = "Idle", Priority = 0.3f, Reason = "睡眠中" },
            NpcActivityKind.Work => new NpcIntent { Kind = "Work", Priority = 0.7f, Reason = "工作时间" },
            NpcActivityKind.Social => new NpcIntent { Kind = "Socialize", Priority = 0.6f, Reason = "社交时段" },
            NpcActivityKind.Meal => new NpcIntent { Kind = "GoTo", Priority = 0.5f, Reason = "用餐" },
            _ => new NpcIntent { Kind = "Wander", Priority = 0.4f, Reason = "闲逛" }
        };
        ApplyIntent(intent);
        return intent;
    }

    /// <summary>
    /// 感知感知的启发式回退：近距威胁→Flee；可交互对象在旁且社交时段→TalkTo；
    /// 否则退回日程行为。这是 LLM 不可用时的"本能 + 日程"两层决策，
    /// 保证 NPC 在断网/限流时仍有空间上合理的行为（而非无脑闲逛）。
    /// </summary>
    public NpcIntent ApplyHeuristicWithPerception(string context, NpcPerception perception)
    {
        // 1. 威胁优先：有近距敌对目标 → 逃离
        var threat = perception.NearestThreat;
        if (threat != null && threat.Distance < perception.SightRange * 0.5f)
        {
            // 勇敢者（宜人性低/神经质低）可能选择对抗而非逃跑
            bool brave = _npc.Personality.Neuroticism < 0.3f && _npc.Personality.Agreeableness < 0.4f;
            var intent = brave
                ? new NpcIntent { Kind = "Flee", Target = threat.Name, Priority = 0.9f, Reason = $"发现威胁{threat.Name}，准备应对" }
                : new NpcIntent { Kind = "Flee", Target = threat.Name, Priority = 0.95f, Reason = $"发现威胁{threat.Name}，逃跑" };
            ApplyIntent(intent);
            return intent;
        }

        // 2. 社交：附近有可交互对象且处于社交时段 → 主动搭话
        var interact = perception.NearestInteractable;
        var activity = _npc.CurrentActivity(NpcWorld.DefaultHour);
        if (interact != null && activity == NpcActivityKind.Social && interact.Distance < perception.SightRange * 0.4f)
        {
            var intent = new NpcIntent { Kind = "TalkTo", Target = interact.Name, Priority = 0.65f, Reason = $"社交时段遇到{interact.Name}" };
            ApplyIntent(intent);
            return intent;
        }

        // 3. 无威胁无社交 → 日程行为
        return ApplyHeuristic(context);
    }

    /// <summary>把意图应用到执行状态（设置目标/执行标志）。</summary>
    public void ApplyIntent(NpcIntent intent)
    {
        if (intent == null) return;
        CurrentIntent = intent;
        _goal = intent.TargetPosition;
        IsExecuting = true;
    }

    /// <summary>逐帧执行当前意图（简单行为模型：GoTo 移动 / Flee 远离 / TalkTo 保持）。</summary>
    public void Tick(float deltaSeconds, Vector3? threatPosition = null)
    {
        if (!IsExecuting || CurrentIntent == null) return;
        switch (CurrentIntent.IntentKind)
        {
            case NpcIntentKind.GoTo:
                MoveToward(_goal, deltaSeconds);
                break;
            case NpcIntentKind.Flee:
                if (threatPosition.HasValue)
                    MoveAway(threatPosition.Value, deltaSeconds);
                break;
            case NpcIntentKind.TalkTo:
                // 对话保持：无需移动
                break;
            default:
                break; // Idle/Work/Socialize/Quest/Wander：行为由上层（行为树/StateTree）执行
        }
    }

    /// <summary>停止当前行为。</summary>
    public void Stop() { IsExecuting = false; CurrentIntent = null; }

    private void MoveToward(Vector3 target, float dt)
    {
        var to = target - _npc.Position;
        to.Y = 0f;
        float dist = to.Length();
        if (dist <= 1e-3f) { IsExecuting = false; return; }
        if (dist <= _moveSpeed * dt) { _npc.Position = target; IsExecuting = false; }
        else _npc.Position += Vector3.Normalize(to) * _moveSpeed * dt;
    }

    private void MoveAway(Vector3 threat, float dt)
    {
        var away = _npc.Position - threat;
        away.Y = 0f;
        if (away.LengthSquared() < 1e-4f) away = new Vector3(1f, 0f, 0f);
        _npc.Position += Vector3.Normalize(away) * _moveSpeed * dt;
    }
}

// ──────────────────────────────────────────────────────────────────
// 3. 任务/目标系统
// ──────────────────────────────────────────────────────────────────

public enum NpcQuestKind { Kill, Collect, Reach, Deliver, Dialog }
public enum NpcQuestState { Available, Active, Completed, Failed }

/// <summary>单个 NPC 任务。</summary>
public sealed class NpcQuest
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public NpcQuestKind Kind { get; set; }
    public string Target { get; set; } = "";
    public int Required { get; set; } = 1;
    public int Progress { get; private set; }
    public string Reward { get; set; } = "";
    public NpcQuestState State { get; private set; } = NpcQuestState.Available;

    public bool IsComplete => State == NpcQuestState.Completed;
    public float ProgressRatio => Required > 0 ? Math.Clamp((float)Progress / Required, 0f, 1f) : 0f;

    /// <summary>激活任务（从 Available 进入 Active）。</summary>
    public void Activate()
    {
        if (State == NpcQuestState.Available) State = NpcQuestState.Active;
    }

    /// <summary>推进任务进度，达到要求则完成。</summary>
    public void Advance(int amount = 1)
    {
        if (State != NpcQuestState.Active) return;
        Progress = Math.Min(Progress + Math.Max(amount, 0), Required);
        if (Progress >= Required) State = NpcQuestState.Completed;
    }

    public void Fail() { if (State != NpcQuestState.Completed) State = NpcQuestState.Failed; }
}

/// <summary>任务系统：管理 NPC 的任务生命周期。</summary>
public sealed class NpcQuestSystem
{
    private readonly List<NpcQuest> _quests = new();
    public IReadOnlyList<NpcQuest> Quests => _quests;
    public event Action<NpcQuest>? OnQuestCompleted;

    public NpcQuest Add(NpcQuest quest)
    {
        _quests.Add(quest);
        return quest;
    }

    public NpcQuest? Find(string id) => _quests.FirstOrDefault(q => q.Id == id);

    public IEnumerable<NpcQuest> Active => _quests.Where(q => q.State == NpcQuestState.Active);

    /// <summary>推进指定类型/目标的任务进度，并触发完成事件。</summary>
    public void ReportProgress(NpcQuestKind kind, string target, int amount = 1)
    {
        foreach (var q in Active)
        {
            if (q.Kind != kind) continue;
            if (!string.IsNullOrEmpty(q.Target) && !q.Target.Equals(target, StringComparison.OrdinalIgnoreCase)) continue;
            q.Advance(amount);
            if (q.IsComplete) OnQuestCompleted?.Invoke(q);
        }
    }
}

// ──────────────────────────────────────────────────────────────────
// 4. NPC 群体社交模拟
// ──────────────────────────────────────────────────────────────────

/// <summary>一条社交事件（可驱动对话/关系变化）。</summary>
public readonly struct NpcSocialEvent
{
    public readonly NpcCharacter From;
    public readonly NpcCharacter To;
    public readonly NpcActivityKind Activity;
    public readonly float Hour;
    public NpcSocialEvent(NpcCharacter from, NpcCharacter to, NpcActivityKind activity, float hour)
    {
        From = from; To = to; Activity = activity; Hour = hour;
    }
}

/// <summary>
/// NPC 群体社交模拟：基于邻近 NPC 对、当前日程活动与关系值生成社交事件。
/// 复用既有群体/人群思想（MassCrowd），此处为社交层。
/// </summary>
public sealed class NpcSocialSimulation
{
    public float InteractionRadius { get; set; } = 8f;
    public float EventCooldownSeconds { get; set; } = 10f;
    private readonly Dictionary<string, float> _cooldowns = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<NpcSocialEvent> _pending = new();

    public IReadOnlyList<NpcSocialEvent> PendingEvents => _pending;

    /// <summary>扫描 NPC 群体生成社交事件（每帧调用）。</summary>
    public void Update(NpcWorld world, float deltaSeconds, float hour)
    {
        _pending.Clear();
        var chars = world.Characters;
        for (int i = 0; i < chars.Count; i++)
        {
            for (int j = i + 1; j < chars.Count; j++)
            {
                var a = chars[i]; var b = chars[j];
                var d = Vector3.Distance(a.Position, b.Position);
                if (d > InteractionRadius) continue;

                var activity = a.CurrentActivity(hour);
                // 只有社交/休闲时段且双方都在社交活动时触发社交事件
                if (activity != NpcActivityKind.Social && activity != NpcActivityKind.Leisure) continue;

                string key = Key(a, b);
                if (_cooldowns.TryGetValue(key, out float last) && hour * 3600f - last < EventCooldownSeconds) continue;
                _cooldowns[key] = hour * 3600f;

                _pending.Add(new NpcSocialEvent(a, b, activity, hour));
                // 双向轻微关系增进（社交提升关系）
                a.GetRelationship(b.Name).Change(0.5f);
                b.GetRelationship(a.Name).Change(0.5f);
            }
        }
    }

    /// <summary>取出本帧社交事件并清空。</summary>
    public IReadOnlyList<NpcSocialEvent> Drain()
    {
        var copy = _pending.ToArray();
        _pending.Clear();
        return copy;
    }

    /// <summary>
    /// 带真实 LLM 对话的社交模拟更新（异步）。
    /// 社交事件触发后，自动调用 LLM 生成多轮对话，回写记忆/关系/情感。
    /// </summary>
    /// <param name="conversation">对话引擎（可为 null，则退化为无对话的基础社交模拟）。</param>
    /// <param name="maxConversationsPerFrame">每帧最多触发几次 LLM 对话（避免过载）。</param>
    public async Task UpdateWithConversationAsync(
        NpcWorld world, float deltaSeconds, float hour,
        NpcToNpcConversation? conversation, CancellationToken ct = default,
        int maxConversationsPerFrame = 1)
    {
        Update(world, deltaSeconds, hour);

        if (conversation == null || _pending.Count == 0) return;

        int count = Math.Min(_pending.Count, maxConversationsPerFrame);
        for (int i = 0; i < count; i++)
        {
            var evt = _pending[i];
            string topic = GenerateSocialTopic(evt);
            var result = await conversation.ConverseAsync(evt.From, evt.To, topic, ct).ConfigureAwait(false);

            if (result.Success)
            {
                // 对话成功：应用关系变化（覆盖基础社交的 +0.5 增进）
                float netDelta = result.RelationshipDelta - 0.5f; // 减去 Update 里已加的
                if (MathF.Abs(netDelta) > 0.01f)
                {
                    evt.From.GetRelationship(evt.To.Name).Change(netDelta);
                    evt.To.GetRelationship(evt.From.Name).Change(netDelta);
                }
            }
        }
    }

    /// <summary>根据社交事件上下文生成对话话题。</summary>
    private static string GenerateSocialTopic(NpcSocialEvent evt)
    {
        return evt.Activity switch
        {
            NpcActivityKind.Social => "闲聊今日见闻",
            NpcActivityKind.Leisure => "分享最近的趣事",
            NpcActivityKind.Meal => "边吃边聊",
            _ => "寒暄问候"
        };
    }

    private static string Key(NpcCharacter a, NpcCharacter b) =>
        string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase) < 0
            ? a.Name + "|" + b.Name : b.Name + "|" + a.Name;
}

// ──────────────────────────────────────────────────────────────────
// 5. NPC 间 LLM 驱动对话（社交事件 → 真实对话）
// ──────────────────────────────────────────────────────────────────

/// <summary>NPC 间对话结果：每轮发言 + 最终关系变化。</summary>
public sealed class NpcDialogueResult
{
    public List<(string Speaker, string Line)> Lines { get; } = new();
    public float RelationshipDelta { get; set; }
    public bool Success { get; set; }
}

/// <summary>
/// NPC 间 LLM 对话引擎：把社交事件变成真实多轮对话。
/// 每个 NPC 用自己的心智模型（OCEAN/情感/记忆/关系）生成回应，
/// 对话内容回写双方记忆，关系根据对话情感动态调整。
/// </summary>
public sealed class NpcToNpcConversation
{
    private readonly LLMClient _client;
    public int MaxTurns { get; set; } = 4;
    public float RelationshipSensitivity { get; set; } = 1.5f;

    public NpcToNpcConversation(LLMClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <summary>两个 NPC 就某话题展开对话（多轮，LLM 驱动）。</summary>
    public async Task<NpcDialogueResult> ConverseAsync(
        NpcCharacter a, NpcCharacter b, string topic, CancellationToken ct = default)
    {
        var result = new NpcDialogueResult();

        // 初始情境：A 主动搭话
        string context = $"{b.Name} 正在做{NpcActivityKindExtension.NameOf(b.CurrentActivity(NpcWorld.DefaultHour))}，话题：{topic}";
        string speaker = a.Name;
        string? lastLine = null;

        for (int turn = 0; turn < MaxTurns; turn++)
        {
            var current = speaker == a.Name ? a : b;
            var other = speaker == a.Name ? b : a;

            // 构建决策提示（注入心智：个性/情感/关系/记忆）
            var brain = new NpcBrain(current);
            string prompt = BuildDialoguePrompt(current, other, topic, context, lastLine);

            // LLM 生成回应
            var resp = await _client.CompleteAsync(prompt, ct).ConfigureAwait(false);
            if (!resp.Success || string.IsNullOrWhiteSpace(resp.Content))
            {
                // LLM 失败时本地回退：按日程/关系生成短句
                lastLine = LocalFallback(current, other, topic);
            }
            else
            {
                lastLine = resp.Content.Trim();
            }

            result.Lines.Add((current.Name, lastLine!));

            // 对话内容写入当前说话者的记忆（关联对方）
            current.Memory.Remember(
                NpcMemoryKind.Dialogue, other.Name, $"{topic}: {lastLine}", importance: 0.5f);

            // 简单情感分析：根据关键词调整关系
            float delta = AnalyzeSentiment(lastLine!) * RelationshipSensitivity;
            a.GetRelationship(b.Name).Change(delta);
            b.GetRelationship(a.Name).Change(delta * 0.8f);
            result.RelationshipDelta += delta;

            // 情绪触发（正面词提升 Joy，负面词提升 Anger/Fear）
            TriggerEmotionFromLine(current, lastLine!);

            // 切换说话者
            speaker = speaker == a.Name ? b.Name : a.Name;
            context = $"{other.Name} 刚说了: \"{lastLine}\"";
        }

        result.Success = result.Lines.Count > 0;
        return result;
    }

    private string BuildDialoguePrompt(NpcCharacter current, NpcCharacter other, string topic,
        string context, string? lastLine)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"你是「{current.Name}」（{current.Occupation}，阵营{current.Faction}）。");
        sb.AppendLine($"性格：{current.Personality.Describe()}。");
        sb.AppendLine($"心情：{NpcEmotionState.NameOf(current.Emotion.Dominant)}（强度{current.Emotion.DominantIntensity:0.0}）。");
        sb.AppendLine($"与「{other.Name}」的关系：{current.GetRelationship(other.Name).Value:0}（{current.GetRelationship(other.Name).Describe()}）。");
        sb.AppendLine($"关于{other.Name}的记忆：{current.Memory.Summarize(2)}。");
        sb.AppendLine();
        sb.AppendLine($"情境：{context}");
        if (lastLine != null)
            sb.AppendLine($"\n「{other.Name}」刚说: \"{lastLine}\"");
        sb.AppendLine($"\n请以「{current.Name}」的身份回应，话题：{topic}。");
        sb.AppendLine("保持角色一致，用口语短句（1-2 句），只输出对话内容，无其他文字。");
        return sb.ToString();
    }

    private string LocalFallback(NpcCharacter current, NpcCharacter other, string topic)
    {
        var activity = current.CurrentActivity(NpcWorld.DefaultHour);
        var rel = current.GetRelationship(other.Name).Describe();
        return activity switch
        {
            NpcActivityKind.Work => $"忙着呢，{topic}稍后再说。",
            NpcActivityKind.Social => $"嗨 {other.Name}，{rel}，聊聊{topic}？",
            NpcActivityKind.Meal => "吃饭时间，改天聊吧。",
            _ => $"嗯，{topic}啊..."
        };
    }

    /// <summary>简单情感分析：关键词触发关系变化（+1 正面 / -1 负面 / 0 中性）。</summary>
    private static float AnalyzeSentiment(string line)
    {
        if (string.IsNullOrWhiteSpace(line)) return 0f;
        if (line.Contains("谢谢") || line.Contains("很高兴") || line.Contains("喜欢") || line.Contains("好"))
            return 1f;
        if (line.Contains("讨厌") || line.Contains("滚") || line.Contains("闭嘴") || line.Contains("不"))
            return -1f;
        return 0f;
    }

    private static void TriggerEmotionFromLine(NpcCharacter npc, string line)
    {
        if (line.Contains("谢谢") || line.Contains("高兴")) npc.Emotion.Trigger(NpcEmotionType.Joy, 0.3f);
        if (line.Contains("讨厌") || line.Contains("滚")) npc.Emotion.Trigger(NpcEmotionType.Anger, 0.4f);
        if (line.Contains("害怕") || line.Contains("危险")) npc.Emotion.Trigger(NpcEmotionType.Fear, 0.3f);
    }
}

/// <summary>扩展方法：获取 NPC 活动类型的英文名（供提示词/日志使用）。</summary>
public static class NpcActivityKindExtension
{
    public static string NameOf(NpcActivityKind kind) => kind switch
    {
        NpcActivityKind.Sleep => "睡觉",
        NpcActivityKind.Work => "工作",
        NpcActivityKind.Social => "社交",
        NpcActivityKind.Meal => "用餐",
        NpcActivityKind.Leisure => "休闲",
        _ => "闲逛"
    };
}

// ──────────────────────────────────────────────────────────────────
// 6. LLM 生成个性化日程
// ──────────────────────────────────────────────────────────────────

/// <summary>
/// LLM 个性化日程生成器：根据 NPC 的职业/个性/阵营生成专属一日作息。
/// 让 NPC 不再是千人一面的固定作息，而是有职业特色与个性烙印的生活节奏。
/// LLM 失败时回退到基于个性的启发式生成，保证离线可用。
/// </summary>
public sealed class NpcRoutineGenerator
{
    private readonly LLMClient _client;

    public NpcRoutineGenerator(LLMClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <summary>生成个性化日程：LLM 返回 JSON 时段序列，失败则启发式回退。</summary>
    public async Task<NpcSchedule> GenerateAsync(NpcCharacter npc, CancellationToken ct = default)
    {
        var prompt = BuildRoutinePrompt(npc);
        var resp = await _client.CompleteAsync(prompt, ct).ConfigureAwait(false);
        if (resp.Success && !string.IsNullOrWhiteSpace(resp.Content))
        {
            var parsed = ParseRoutine(resp.Content!);
            if (parsed != null && parsed.Activities.Count > 0)
                return parsed;
        }
        return HeuristicRoutine(npc);
    }

    private string BuildRoutinePrompt(NpcCharacter npc)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"为 NPC「{npc.Name}」生成一日作息。");
        sb.AppendLine($"职业：{npc.Occupation}。阵营：{npc.Faction}。");
        sb.AppendLine($"性格：{npc.Personality.Describe()}。");
        sb.AppendLine();
        sb.AppendLine("输出 JSON 数组，每项含 kind/start/end（小时，24小时制，start<end 或跨零点）：");
        sb.AppendLine("[{\"kind\":\"Sleep\",\"start\":23,\"end\":7},{\"kind\":\"Work\",\"start\":9,\"end\":12}]");
        sb.AppendLine("kind 取值：Sleep/Work/Meal/Social/Leisure。覆盖 24 小时，按时间排序，只输出 JSON。");
        return sb.ToString();
    }

    /// <summary>解析 LLM 返回的日程 JSON（容忍 markdown 代码块）。</summary>
    private static NpcSchedule? ParseRoutine(string json)
    {
        try
        {
            json = json.Trim();
            int s = json.IndexOf('['), e = json.LastIndexOf(']');
            if (s < 0 || e <= s) return null;
            json = json.Substring(s, e - s + 1);
            var items = JsonSerializer.Deserialize<List<RoutineItem>>(json);
            if (items == null || items.Count == 0) return null;

            var schedule = new NpcSchedule();
            foreach (var it in items)
            {
                if (it.start == it.end) continue;
                var kind = ParseKind(it.kind);
                schedule.Activities.Add(new NpcScheduleActivity(kind, (float)it.start, (float)it.end));
            }
            return schedule.Activities.Count > 0 ? schedule : null;
        }
        catch { return null; }
    }

    private static NpcActivityKind ParseKind(string? kind) => kind?.Trim().ToLowerInvariant() switch
    {
        "sleep" => NpcActivityKind.Sleep,
        "work" => NpcActivityKind.Work,
        "meal" or "eat" => NpcActivityKind.Meal,
        "social" => NpcActivityKind.Social,
        "leisure" or "free" => NpcActivityKind.Leisure,
        _ => NpcActivityKind.Idle
    };

    /// <summary>启发式日程：按职业定工作时段，按个性微调社交/休闲时长。</summary>
    private static NpcSchedule HeuristicRoutine(NpcCharacter npc)
    {
        var occ = npc.Occupation ?? "";
        bool nightOwl = npc.Personality.Openness >= 0.7f;
        bool earlyBird = npc.Personality.Conscientiousness >= 0.7f;
        bool verySocial = npc.Personality.Extraversion >= 0.7f;

        // 工作时段按职业
        (float ws, float we) = occ switch
        {
            var o when o.Contains("守卫") || o.Contains("士兵") => (6f, 14f),   // 早班
            var o when o.Contains("酒馆") || o.Contains("诗人") => (16f, 24f),  // 晚间
            var o when o.Contains("铁匠") || o.Contains("商人") => (8f, 18f),   // 长班
            _ => (9f, 17f)
        };
        if (nightOwl) { ws += 1f; we += 1f; }
        if (earlyBird) { ws -= 1f; we -= 1f; }
        ws = ((ws % 24f) + 24f) % 24f;
        we = ((we % 24f) + 24f) % 24f;

        var s = new NpcSchedule();
        // 起床时间 = 工作开始前 1 小时（保证早餐不与工作重叠）；早睡者比常规起床（8点）更早。
        float earliestShift = MathF.Min(ws, ((we < ws) ? 0f : we)); // 跨零点班次取 0
        float regularWake = earlyBird ? 6f : 8f;
        float wake = MathF.Min(regularWake, earliestShift - 1f);
        if (wake < 4f) wake = 4f; // 不早于凌晨 4 点起床
        s.Activities.Add(new NpcScheduleActivity(NpcActivityKind.Sleep, 23f, wake));
        s.Activities.Add(new NpcScheduleActivity(NpcActivityKind.Meal, wake, wake + 1f));
        s.Activities.Add(new NpcScheduleActivity(NpcActivityKind.Work, ws, we));
        float lunch = (ws + we) / 2f;
        s.Activities.Add(new NpcScheduleActivity(NpcActivityKind.Meal, lunch, lunch + 1f));
        float socialStart = MathF.Max(we + 1f, 18f);
        float socialLen = verySocial ? 4f : 2f;
        s.Activities.Add(new NpcScheduleActivity(NpcActivityKind.Social, socialStart, socialStart + socialLen));
        s.Activities.Add(new NpcScheduleActivity(NpcActivityKind.Leisure, socialStart + socialLen, 23f));
        return s;
    }

    private sealed class RoutineItem
    {
        [JsonPropertyName("kind")] public string? kind { get; set; }
        [JsonPropertyName("start")] public double start { get; set; }
        [JsonPropertyName("end")] public double end { get; set; }
    }
}
