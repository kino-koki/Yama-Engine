// ════════════════════════════════════════════════════════════════════════
// NpcDecisionSystem.cs — NPC 决策 ECS 系统
//
// 将 NpcWorld + NpcBrain 决策循环接入 YamaEngine ECS 帧驱动。
// 职责：
//   1. 每帧推进 NpcWorld 时间与全部 NPC Tick
//   2. 对满足决策间隔的 NPC 触发 LLM 行为决策（异步，不阻塞帧）
//   3. 执行当前意图的移动逻辑（GoTo/Flee/TalkTo）
//   4. 可选接入 NPC 间社交对话（UpdateWithConversationAsync）
//
// 设计要点：
//   - LLM 决策异步发射，结果在后续帧应用（不阻塞 60fps 主循环）
//   - 移动执行每帧同步（基于上一次 LLM 结果或启发式回退）
//   - 决策冷却：默认每 NPC 每 2 秒最多一次 LLM 调用
// ════════════════════════════════════════════════════════════════════════

using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using YamaEngine.AI;
using YamaEngine.ECS;

namespace YamaEngine.NPC;

/// <summary>
/// NPC 决策 ECS 系统：将 NpcWorld 的行为驱动接入 ECS 帧循环。
/// 注册到 SimulationSystemGroup 后每帧自动执行。
/// </summary>
public sealed class NpcDecisionSystem : SystemBaseReal
{
    private NpcWorld _world = null!;
    private LLMClient? _llm;
    private NpcSocialSimulation? _socialSim;
    private CancellationTokenSource _cts = new();

    /// <summary>每个 NPC 的决策冷却计时（秒）。</summary>
    private readonly ConcurrentDictionary<string, float> _decisionCooldowns = new();
    private readonly ConcurrentDictionary<string, NpcBrain> _brains = new();

    /// <summary>每个 NPC 的感知系统（视觉范围、威胁检测）。</summary>
    private readonly ConcurrentDictionary<string, NpcPerception> _perceptions = new();

    /// <summary>NPC 决策冷却时间（秒）。</summary>
    public float DecisionCooldown { get; set; } = 2f;

    /// <summary>是否启用 LLM 决策（false 时仅用启发式）。</summary>
    public bool EnableLLMDecision { get; set; } = true;

    /// <summary>是否启用社交对话（需 _socialSim 非空）。</summary>
    public bool EnableSocialConversation { get; set; } = false;

    /// <summary>世界小时（0-24），供日程/环境判断。可由外部时间系统驱动。</summary>
    public float WorldHour { get; set; } = 8f;

    /// <summary>已注册的 NPC 数量。</summary>
    public int NpcCount => _world?.Characters.Count ?? 0;

    public NpcDecisionSystem() { Name = "NpcDecision"; }

    /// <summary>绑定 NpcWorld 与可选 LLM 客户端（在 OnCreate 前调用）。</summary>
    public void Configure(NpcWorld world, LLMClient? llm = null, NpcSocialSimulation? socialSim = null)
    {
        _world = world ?? throw new ArgumentNullException(nameof(world));
        _llm = llm;
        _socialSim = socialSim;
    }

    public override void OnCreate()
    {
        _world ??= new NpcWorld();
        _cts = new CancellationTokenSource();
    }

    public override void OnDestroy()
    {
        _cts.Cancel();
        _cts.Dispose();
    }

    public override void OnUpdate(float dt)
    {
        if (_world == null || dt <= 0f) return;

        // 推进世界时间
        _world.Tick(dt);

        // 收集需要决策的 NPC 并启动异步决策
        foreach (var npc in _world.Characters)
        {
            if (npc.Health <= 0f) continue;

            // 获取或创建 NpcBrain + 感知
            var brain = _brains.GetOrAdd(npc.Name, _ => new NpcBrain(npc));
            var perception = _perceptions.GetOrAdd(npc.Name, _ => new NpcPerception());

            // 感知扫描：把周围可见角色聚合并触发威胁本能反应
            var visible = perception.Scan(npc, _world.Characters);
            bool threatNearby = perception.TriggerThreatResponse(npc);

            // 移动执行（每帧同步）
            brain.Tick(dt, threatNearby ? _world.Find(perception.NearestThreat!.Name)?.Position : null);

            // 决策冷却（有近距威胁时提前决策，缩短冷却）
            float cooldown = _decisionCooldowns.GetOrAdd(npc.Name, 0f) - dt;
            float effective = threatNearby ? DecisionCooldown * 0.3f : DecisionCooldown;
            if (cooldown <= 0f)
            {
                cooldown = effective;
                _ = StartDecisionAsync(npc, brain, perception);
            }
            _decisionCooldowns[npc.Name] = cooldown;
        }

        // 社交对话（可选异步）
        if (EnableSocialConversation && _socialSim != null && _llm != null)
        {
            var conv = new NpcToNpcConversation(_llm) { MaxTurns = 2 };
            _ = _socialSim.UpdateWithConversationAsync(_world, dt, WorldHour, conv, _cts.Token)
                .ConfigureAwait(false);
        }
    }

    /// <summary>启动单个 NPC 的 LLM 决策（异步发射，不阻塞帧）。</summary>
    private async Task StartDecisionAsync(NpcCharacter npc, NpcBrain brain, NpcPerception? perception = null)
    {
        if (_llm == null || !EnableLLMDecision)
        {
            var p = perception ?? new NpcPerception();
            p.Scan(npc, _world.Characters);
            brain.ApplyHeuristicWithPerception(BuildContext(npc, perception), p);
            return;
        }

        try
        {
            string context = BuildContext(npc, perception);
            await brain.DecideAsync(context, _llm, _cts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) { }
        catch (Exception)
        {
            // LLM 失败静默回退到感知启发式
            var p = perception ?? new NpcPerception();
            p.Scan(npc, _world.Characters);
            brain.ApplyHeuristicWithPerception(BuildContext(npc, perception), p);
        }
    }

    /// <summary>构建 NPC 当前情境描述（供 LLM 决策提示词）。含感知到的周围实体与威胁。</summary>
    private string BuildContext(NpcCharacter npc, NpcPerception? perception = null)
    {
        var pos = npc.Position;
        string timeOfDay = WorldHour switch
        {
            < 6f => "深夜",
            < 12f => "上午",
            < 18f => "下午",
            _ => "夜晚"
        };
        var sb = new System.Text.StringBuilder();
        sb.Append($"位置({pos.X:0},{pos.Z:0})，{timeOfDay}（{WorldHour:0}点）。");
        if (perception != null)
        {
            perception.Scan(npc, _world.Characters); // 刷新可见列表
            sb.Append(' ').Append(perception.Describe());
        }
        else
        {
            sb.Append(" 周围有其他角色。");
        }
        return sb.ToString();
    }

    /// <summary>获取 NPC 的 NpcBrain（若已注册）。</summary>
    public NpcBrain? GetBrain(string name) =>
        _brains.TryGetValue(name, out var b) ? b : null;

    /// <summary>获取 NPC 的感知系统（若已注册）。</summary>
    public NpcPerception? GetPerception(string name) =>
        _perceptions.TryGetValue(name, out var p) ? p : null;

    /// <summary>注册 NPC 到世界并创建对应 Brain。</summary>
    public NpcCharacter RegisterNpc(NpcCharacter npc)
    {
        _world.Register(npc);
        _brains[npc.Name] = new NpcBrain(npc);
        _perceptions[npc.Name] = new NpcPerception();
        _decisionCooldowns[npc.Name] = 0f;
        return npc;
    }
}
