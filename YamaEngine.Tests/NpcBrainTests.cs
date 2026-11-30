// NpcBrainTests.cs — LLM 引导行为驱动的 AI NPC 验证套件
// 覆盖：意图解析(含 markdown 剥除/非法回退)、LLM 决策→应用、启发式回退、
//      行为执行(GoTo 移动/Flee 远离/TalkTo 保持)、任务系统、群体社交。
// 全部 CPU 级确定性，LLM 用离线 mock（不触网）。
using System;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using YamaEngine.AI;
using YamaEngine.NPC;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

/// <summary>离线 mock LLM provider（用于大脑决策测试）：CompleteAsync 返回可配置 JSON。</summary>
public sealed class IntentLLMProvider : ILLMProvider
{
    public LLMPlatform Platform => LLMPlatform.OpenAI;
    public string CompleteReply { get; set; } = "{\"kind\":\"Idle\",\"priority\":0.5,\"reason\":\"mock\"}";
    public string? LastPrompt { get; private set; }

    public Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)
        => Task.FromResult(new LLMResponse { Success = true, Content = "", Platform = LLMPlatform.OpenAI });

    public Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)
    {
        LastPrompt = prompt;
        return Task.FromResult(new LLMResponse { Success = true, Content = CompleteReply, Platform = LLMPlatform.OpenAI });
    }

    public Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)
        => Task.FromResult(Array.Empty<float>());

    public Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)
        => Task.CompletedTask;
}

public static class NpcBrainTests
{
    // ── 意图解析 ────────────────────────────────────────────────────

    public static void TestParseIntentPlainJson()
    {
        var intent = NpcBrain.ParseIntent(
            "{\"kind\":\"GoTo\",\"target\":\"集市\",\"x\":5,\"z\":-3,\"priority\":0.8,\"reason\":\"去采购\"}");
        AssertTrue(intent != null, "应能解析合法 JSON 意图。");
        AssertTrue(intent!.IntentKind == NpcIntentKind.GoTo, "意图类型应为 GoTo。");
        AssertTrue(intent.Target == "集市", "意图目标应保留。");
        AssertTrue(intent.TargetPosition.X == 5f && intent.TargetPosition.Z == -3f, "意图坐标应还原。");
        AssertTrue(Math.Abs(intent.Priority - 0.8f) < 1e-4f, "意图优先级应还原。");
        AssertTrue(intent.Reason == "去采购", "意图理由应还原。");
        AssertTrue(intent.IsValid, "优先级>0 的意图应有效。");
    }

    public static void TestParseIntentMarkdownCodeBlock()
    {
        var intent = NpcBrain.ParseIntent("```json\n{\"kind\":\"Flee\",\"priority\":0.9,\"reason\":\"危险\"}\n```");
        AssertTrue(intent != null, "应能剥除 markdown 代码块解析。");
        AssertTrue(intent!.IntentKind == NpcIntentKind.Flee, "剥除代码块后应为 Flee。");
    }

    public static void TestParseIntentInvalidReturnsNull()
    {
        AssertTrue(NpcBrain.ParseIntent(null) == null, "空输入应返回 null。");
        AssertTrue(NpcBrain.ParseIntent("   ") == null, "空白输入应返回 null。");
        AssertTrue(NpcBrain.ParseIntent("这不是 JSON") == null, "非 JSON 应返回 null。");
        AssertTrue(NpcBrain.ParseIntent("{\"kind\":\"Bogus\",\"priority\":0.5}") == null, "非法枚举应返回 null。");
    }

    // ── 决策提示词 ──────────────────────────────────────────────────

    public static void TestBuildIntentPromptInjectsMentality()
    {
        var npc = new NpcCharacter
        {
            Name = "商人玛尔",
            Occupation = "商人",
            Faction = "商人工会",
            Personality = new NpcPersonality(0.7f, 0.6f, 0.8f, 0.5f, 0.3f)
        };
        npc.Emotion.Trigger(NpcEmotionType.Joy, 0.6f);
        npc.GetRelationship("玩家").Change(40f);
        npc.Memory.Remember(NpcMemoryKind.Event, "集市", "最近集市行情好", importance: 0.8f);

        var brain = new NpcBrain(npc);
        var prompt = brain.BuildIntentPrompt("玩家路过摊位");

        AssertTrue(prompt.Contains("商人玛尔"), "提示应含 NPC 名字。");
        AssertTrue(prompt.Contains("商人工会"), "提示应含阵营。");
        AssertTrue(prompt.Contains("外向"), "提示应注入性格描述。");
        AssertTrue(prompt.Contains("愉悦"), "提示应注入主导情感。");
        AssertTrue(prompt.Contains("40"), "提示应注入关系值。");
        AssertTrue(prompt.Contains("行情好"), "提示应注入记忆。");
        AssertTrue(prompt.Contains("JSON"), "提示应要求输出 JSON。");
    }

    // ── LLM 决策 → 应用 ────────────────────────────────────────────

    public static void TestDecideAsyncAppliesIntentFromLLM()
    {
        var npc = new NpcCharacter { Name = "旅人" };
        var mock = new IntentLLMProvider
        {
            CompleteReply = "{\"kind\":\"GoTo\",\"x\":10,\"z\":0,\"priority\":0.9,\"reason\":\"去广场\"}"
        };
        var client = new LLMClient(new LLMConfig(LLMPlatform.OpenAI, "", "test-model")
        { RateLimitPerMinute = 1000 });
        client.Register(mock);

        var brain = new NpcBrain(npc);
        var intent = brain.DecideAsync("有人招手", client).GetAwaiter().GetResult();

        AssertTrue(intent != null, "LLM 决策应返回意图。");
        AssertTrue(intent!.IntentKind == NpcIntentKind.GoTo, "意图应为 GoTo。");
        AssertTrue(brain.CurrentIntent == intent, "当前意图应被设置。");
        AssertTrue(brain.Goal.X == 10f && brain.Goal.Z == 0f, "目标应被应用。");
        AssertTrue(brain.IsExecuting, "应处于执行状态。");
        AssertTrue(brain.LastDecisionReason == "去广场", "应记录决策理由。");
        AssertTrue(mock.LastPrompt != null && mock.LastPrompt.Contains("旅人"), "应把情境提示发给 LLM。");
    }

    public static void TestDecideAsyncFallsBackToHeuristicOnBadJson()
    {
        var npc = new NpcCharacter { Name = "村民" };
        var mock = new IntentLLMProvider { CompleteReply = "完全不是 JSON" };
        var client = new LLMClient(new LLMConfig(LLMPlatform.OpenAI, "", "test-model")
        { RateLimitPerMinute = 1000 });
        client.Register(mock);

        var brain = new NpcBrain(npc) { FallbackToHeuristic = true };
        var intent = brain.DecideAsync("任意", client).GetAwaiter().GetResult();

        AssertTrue(intent != null, "解析失败时应回退到启发式。");
        AssertTrue(brain.LastDecisionReason == "parse_failed", "应记录解析失败原因。");
        // 默认日程在 8:00 为工作时间 → 启发式应选择 Work
        AssertTrue(intent!.IntentKind == NpcIntentKind.Work, "8点启发式应为工作。");
        AssertTrue(brain.IsExecuting, "回退后仍应执行。");
    }

    public static void TestDecideAsyncNoFallbackReturnsNull()
    {
        var npc = new NpcCharacter { Name = "村民" };
        var mock = new IntentLLMProvider { CompleteReply = "garbage" };
        var client = new LLMClient(new LLMConfig(LLMPlatform.OpenAI, "", "test-model")
        { RateLimitPerMinute = 1000 });
        client.Register(mock);

        var brain = new NpcBrain(npc) { FallbackToHeuristic = false };
        var intent = brain.DecideAsync("任意", client).GetAwaiter().GetResult();

        AssertTrue(intent == null, "关闭回退时应返回 null。");
        AssertTrue(!brain.IsExecuting, "无回退时不应执行。");
    }

    // ── 启发式回退按日程 ────────────────────────────────────────────

    public static void TestApplyHeuristicRespectsCustomSchedule()
    {
        var npc = new NpcCharacter { Name = "演员" };
        // 自定义日程：8:00-20:00 全程社交
        npc.Schedule = new NpcSchedule();
        npc.Schedule.Activities.Add(new NpcScheduleActivity(NpcActivityKind.Social, 8f, 20f));

        var brain = new NpcBrain(npc);
        var intent = brain.ApplyHeuristic("任意");

        AssertTrue(intent.IntentKind == NpcIntentKind.Socialize, "自定义社交日程应生成 Socialize。");
        AssertTrue(brain.CurrentIntent == intent, "启发式意图应被应用。");
    }

    // ── 行为执行 ────────────────────────────────────────────────────

    public static void TestTickGoToMovesNpcTowardsGoal()
    {
        var npc = new NpcCharacter { Name = "行商", Position = new System.Numerics.Vector3(0, 0, 0) };
        var brain = new NpcBrain(npc, moveSpeed: 3f);
        brain.ApplyIntent(new NpcIntent
        {
            Kind = "GoTo", X = 10f, Z = 0f, Priority = 0.8f, Reason = "出发"
        });

        float x0 = npc.Position.X;
        for (int i = 0; i < 10; i++) brain.Tick(0.1f); // 1 秒

        AssertTrue(npc.Position.X > x0, "GoTo 应向目标移动。");
        AssertTrue(npc.Position.X < 10f, "尚未到达目标。");

        // 继续直到到达
        for (int i = 0; i < 200; i++) brain.Tick(0.1f);
        AssertTrue(Math.Abs(npc.Position.X - 10f) < 1e-3f, "最终应到达目标。");
        AssertTrue(!brain.IsExecuting, "到达后应停止执行。");
    }

    public static void TestTickFleeMovesAwayFromThreat()
    {
        var npc = new NpcCharacter { Name = "逃亡者", Position = new System.Numerics.Vector3(1, 0, 0) };
        var brain = new NpcBrain(npc, moveSpeed: 3f);
        brain.ApplyIntent(new NpcIntent { Kind = "Flee", Priority = 0.9f, Reason = "遇袭" });

        var threat = new System.Numerics.Vector3(0, 0, 0);
        float dist0 = System.Numerics.Vector3.Distance(npc.Position, threat);
        for (int i = 0; i < 10; i++) brain.Tick(0.1f, threat);
        float dist1 = System.Numerics.Vector3.Distance(npc.Position, threat);

        AssertTrue(npc.Position.X > 1f, "Flee 应远离威胁。");
        AssertTrue(dist1 > dist0, "与威胁距离应增大。");
    }

    public static void TestTickTalkToKeepsPosition()
    {
        var npc = new NpcCharacter { Name = "交谈者", Position = new System.Numerics.Vector3(2, 0, 2) };
        var brain = new NpcBrain(npc);
        brain.ApplyIntent(new NpcIntent { Kind = "TalkTo", Priority = 0.6f, Reason = "交谈" });

        for (int i = 0; i < 10; i++) brain.Tick(0.1f);
        AssertTrue(npc.Position.X == 2f && npc.Position.Z == 2f, "TalkTo 应保持位置。");
    }

    public static void TestStopClearsExecution()
    {
        var npc = new NpcCharacter { Name = "测试" };
        var brain = new NpcBrain(npc);
        brain.ApplyIntent(new NpcIntent { Kind = "Wander", Priority = 0.4f });
        AssertTrue(brain.IsExecuting, "应用意图后应执行。");
        brain.Stop();
        AssertTrue(!brain.IsExecuting, "Stop 应清除执行状态。");
        AssertTrue(brain.CurrentIntent == null, "Stop 应清除当前意图。");
    }

    // ── 任务系统 ────────────────────────────────────────────────────

    public static void TestQuestActivateAdvanceComplete()
    {
        var quest = new NpcQuest
        {
            Title = "收集草药", Kind = NpcQuestKind.Collect, Target = "草药", Required = 3
        };
        AssertTrue(quest.State == NpcQuestState.Available, "初始应为 Available。");

        quest.Advance(1); // 未激活不推进
        AssertTrue(quest.Progress == 0, "未激活不应推进。");

        quest.Activate();
        AssertTrue(quest.State == NpcQuestState.Active, "激活后应为 Active。");

        quest.Advance(2);
        AssertTrue(quest.Progress == 2, "进度应推进到 2。");
        AssertTrue(!quest.IsComplete, "未达要求不应完成。");

        quest.Advance(1);
        AssertTrue(quest.IsComplete, "达到要求应完成。");
        AssertTrue(quest.State == NpcQuestState.Completed, "完成后状态应为 Completed。");
        AssertTrue(Math.Abs(quest.ProgressRatio - 1f) < 1e-4f, "完成时进度比应为 1。");
    }

    public static void TestQuestFail()
    {
        var quest = new NpcQuest { Title = "护送", Kind = NpcQuestKind.Deliver, Required = 1 };
        quest.Activate();
        quest.Fail();
        AssertTrue(quest.State == NpcQuestState.Failed, "Fail 应置为 Failed。");
        AssertTrue(!quest.IsComplete, "失败任务不应为完成。");
    }

    public static void TestQuestSystemReportProgressTriggersEvent()
    {
        var sys = new NpcQuestSystem();
        var quest = sys.Add(new NpcQuest
        {
            Id = "q1", Title = "清剿狼群", Kind = NpcQuestKind.Kill, Target = "狼", Required = 2
        });
        quest.Activate();

        NpcQuest? completed = null;
        sys.OnQuestCompleted += q => completed = q;

        sys.ReportProgress(NpcQuestKind.Kill, "狼", 1); // 进度 1
        AssertTrue(completed == null, "未达要求不应触发完成。");
        AssertTrue(quest.Progress == 1, "进度应为 1。");

        sys.ReportProgress(NpcQuestKind.Kill, "狼", 1); // 进度 2 → 完成
        AssertTrue(completed == quest, "达到要求应触发完成事件。");
        AssertTrue(quest.IsComplete, "任务应完成。");
        AssertTrue(sys.Active.Count() == 0, "无活跃任务。");
    }

    public static void TestQuestSystemIgnoresMismatchedTarget()
    {
        var sys = new NpcQuestSystem();
        var quest = sys.Add(new NpcQuest
        {
            Id = "q2", Title = "采集蘑菇", Kind = NpcQuestKind.Collect, Target = "蘑菇", Required = 2
        });
        quest.Activate();

        sys.ReportProgress(NpcQuestKind.Collect, "蘑菇", 1);
        sys.ReportProgress(NpcQuestKind.Collect, "蘑菇", 1);
        AssertTrue(quest.IsComplete, "匹配目标应完成。");

        // 新任务 + 错误目标
        var quest2 = sys.Add(new NpcQuest
        {
            Id = "q3", Title = "采集浆果", Kind = NpcQuestKind.Collect, Target = "浆果", Required = 2
        });
        quest2.Activate();
        sys.ReportProgress(NpcQuestKind.Collect, "蘑菇", 2);
        AssertTrue(quest2.Progress == 0, "目标不匹配不应推进。");
    }

    // ── 群体社交 ────────────────────────────────────────────────────

    public static void TestSocialSimulationGeneratesEventForNearbySocialPair()
    {
        var world = new NpcWorld();
        var a = world.Register(new NpcCharacter { Name = "甲", Position = new System.Numerics.Vector3(0, 0, 0) });
        var b = world.Register(new NpcCharacter { Name = "乙", Position = new System.Numerics.Vector3(3, 0, 0) });
        // 19:00 为社交时段
        var sim = new NpcSocialSimulation();

        sim.Update(world, 0.016f, 19f);

        AssertTrue(sim.PendingEvents.Count == 1, "邻近社交对应生成 1 条事件。");
        var ev = sim.PendingEvents[0];
        AssertTrue(ev.Activity == NpcActivityKind.Social, "事件应为社交活动。");
        AssertTrue(a.GetRelationship("乙").Value > 0f, "社交应提升甲对乙的关系。");
        AssertTrue(b.GetRelationship("甲").Value > 0f, "社交应双向提升关系。");

        var drained = sim.Drain();
        AssertTrue(drained.Count == 1, "Drain 应取出事件。");
        AssertTrue(sim.PendingEvents.Count == 0, "Drain 后应清空。");
    }

    public static void TestSocialSimulationRespectsRadiusAndActivity()
    {
        var world = new NpcWorld();
        var a = world.Register(new NpcCharacter { Name = "甲", Position = new System.Numerics.Vector3(0, 0, 0) });
        var b = world.Register(new NpcCharacter { Name = "乙", Position = new System.Numerics.Vector3(20, 0, 0) });
        var sim = new NpcSocialSimulation();

        sim.Update(world, 0.016f, 19f); // 距离 20 > 半径 8
        AssertTrue(sim.PendingEvents.Count == 0, "超出交互半径不应生成事件。");

        // 拉近但处于工作时间 (10:00)
        b.Position = new System.Numerics.Vector3(3, 0, 0);
        sim.Update(world, 0.016f, 10f);
        AssertTrue(sim.PendingEvents.Count == 0, "非社交时段不应生成事件。");

        // 休闲时段 (22:00)
        sim.Update(world, 0.016f, 22f);
        AssertTrue(sim.PendingEvents.Count == 1, "休闲时段邻近应生成事件。");
    }

    public static void TestSocialSimulationCooldownSuppressesRepeat()
    {
        var world = new NpcWorld();
        var a = world.Register(new NpcCharacter { Name = "甲", Position = new System.Numerics.Vector3(0, 0, 0) });
        var b = world.Register(new NpcCharacter { Name = "乙", Position = new System.Numerics.Vector3(3, 0, 0) });
        var sim = new NpcSocialSimulation { EventCooldownSeconds = 10f };

        sim.Update(world, 0.016f, 19f);
        AssertTrue(sim.PendingEvents.Count == 1, "首次应生成事件。");

        sim.Update(world, 0.016f, 19f); // 同一小时再次扫描
        AssertTrue(sim.PendingEvents.Count == 0, "冷却期内不应重复生成事件。");
    }

    // ── NPC 间 LLM 对话 ─────────────────────────────────────────────

    public static void TestNpcToNpcConversationGeneratesLinesAndUpdatesMemory()
    {
        var a = new NpcCharacter { Name = "艾莉", Occupation = "吟游诗人", Personality = new NpcPersonality(0.8f, 0.5f, 0.9f, 0.6f, 0.2f) };
        var b = new NpcCharacter { Name = "铁匠", Occupation = "铁匠", Personality = new NpcPersonality(0.3f, 0.7f, 0.4f, 0.5f, 0.3f) };
        a.GetRelationship("铁匠").Change(20f);

        var mock = new IntentLLMProvider { CompleteReply = "最近生意怎么样？" };
        var client = new LLMClient(new LLMConfig(LLMPlatform.OpenAI, "", "test-model") { RateLimitPerMinute = 1000 });
        client.Register(mock);

        var conv = new NpcToNpcConversation(client) { MaxTurns = 2 };
        var result = conv.ConverseAsync(a, b, "集市见闻").GetAwaiter().GetResult();

        AssertTrue(result.Success, "对话应成功。");
        AssertTrue(result.Lines.Count == 2, "2 轮对话应产生 2 条发言。");
        AssertTrue(result.Lines[0].Speaker == "艾莉", "第一轮应为艾莉发言。");
        AssertTrue(result.Lines[1].Speaker == "铁匠", "第二轮应为铁匠发言。");
        // 对话内容应写入双方记忆
        AssertTrue(a.Memory.Recall("铁匠").Any(), "艾莉应对铁匠产生记忆。");
        AssertTrue(b.Memory.Recall("艾莉").Any(), "铁匠应对艾莉产生记忆。");
    }

    public static void TestNpcToNpcConversationFallsBackOnLLMFailure()
    {
        var a = new NpcCharacter { Name = "守卫甲" };
        var b = new NpcCharacter { Name = "守卫乙" };

        // 返回 Success=false 的 mock，触发本地回退
        var failMock = new FailLLMProvider();
        var client = new LLMClient(new LLMConfig(LLMPlatform.OpenAI, "", "test-model") { RateLimitPerMinute = 1000 });
        client.Register(failMock);

        var conv = new NpcToNpcConversation(client) { MaxTurns = 1 };
        var result = conv.ConverseAsync(a, b, "巡逻路线").GetAwaiter().GetResult();

        AssertTrue(result.Lines.Count == 1, "回退后仍应有 1 条发言。");
        AssertTrue(!string.IsNullOrWhiteSpace(result.Lines[0].Line), "回退发言应非空。");
    }

    public static void TestNpcToNpcConversationPositiveSentimentRaisesRelationship()
    {
        var a = new NpcCharacter { Name = "甲" };
        var b = new NpcCharacter { Name = "乙" };

        var mock = new IntentLLMProvider { CompleteReply = "谢谢，很高兴见到你！" };
        var client = new LLMClient(new LLMConfig(LLMPlatform.OpenAI, "", "test-model") { RateLimitPerMinute = 1000 });
        client.Register(mock);

        var conv = new NpcToNpcConversation(client) { MaxTurns = 2, RelationshipSensitivity = 3f };
        var result = conv.ConverseAsync(a, b, "问候").GetAwaiter().GetResult();

        AssertTrue(result.RelationshipDelta > 0f, "正面对话应提升关系值。");
        AssertTrue(a.GetRelationship("乙").Value > 0f, "甲对乙的关系应为正。");
        AssertTrue(b.GetRelationship("甲").Value > 0f, "乙对甲的关系应为正。");
    }

    // ── LLM 生成个性化日程 ─────────────────────────────────────────

    public static void TestRoutineGeneratorParsesLLMJson()
    {
        var npc = new NpcCharacter { Name = "酒馆老板", Occupation = "酒馆老板", Personality = new NpcPersonality(0.8f, 0.4f, 0.9f, 0.6f, 0.2f) };
        // LLM 返回带 markdown 代码块的 JSON
        var mock = new IntentLLMProvider
        {
            CompleteReply = "```json\n[{\"kind\":\"Sleep\",\"start\":2,\"end\":10},{\"kind\":\"Work\",\"start\":16,\"end\":24},{\"kind\":\"Meal\",\"start\":10,\"end\":11}]\n```"
        };
        var client = new LLMClient(new LLMConfig(LLMPlatform.OpenAI, "", "m") { RateLimitPerMinute = 1000 });
        client.Register(mock);
        var gen = new NpcRoutineGenerator(client);
        var sched = gen.GenerateAsync(npc).GetAwaiter().GetResult();
        AssertTrue(sched.Activities.Count == 3, "应解析出 3 段日程。");
        AssertTrue(sched.GetActivity(5f) == NpcActivityKind.Sleep, "5 点应为睡眠。");
        AssertTrue(sched.GetActivity(20f) == NpcActivityKind.Work, "20 点应为工作（酒馆晚班）。");
    }

    public static void TestRoutineGeneratorFallsBackHeuristically()
    {
        var npc = new NpcCharacter { Name = "守卫甲", Occupation = "城市守卫", Personality = new NpcPersonality(0.3f, 0.8f, 0.4f, 0.5f, 0.3f) };
        var fail = new FailLLMProvider();
        var client = new LLMClient(new LLMConfig(LLMPlatform.OpenAI, "", "m") { RateLimitPerMinute = 1000 });
        client.Register(fail);
        var gen = new NpcRoutineGenerator(client);
        var sched = gen.GenerateAsync(npc).GetAwaiter().GetResult();
        AssertTrue(sched.Activities.Count > 0, "回退应生成非空日程。");
        // 守卫早班：白天应有工作（守卫默认 6-14，早睡守卫 5-13）
        AssertTrue(sched.GetActivity(9f) == NpcActivityKind.Work, "守卫 9 点应工作（早班启发式）。");
        // 覆盖 24 小时（含睡眠）
        AssertTrue(sched.GetActivity(2f) == NpcActivityKind.Sleep, "凌晨 2 点应为睡眠。");
    }

    public static void TestRoutineGeneratorOccupationShapesWorkHours()
    {
        // 酒馆老板（晚间工作）vs 守卫（早班）
        var innkeeper = new NpcCharacter { Name = "老板", Occupation = "酒馆老板", Personality = NpcPersonality.Balanced };
        var guard = new NpcCharacter { Name = "守卫", Occupation = "守卫", Personality = NpcPersonality.Balanced };
        var s1 = NpcRoutineGeneratorTestAccess.Heuristic(innkeeper);
        var s2 = NpcRoutineGeneratorTestAccess.Heuristic(guard);
        // 酒馆老板傍晚应工作，守卫早上应工作
        AssertTrue(s1.GetActivity(20f) == NpcActivityKind.Work, "酒馆老板 20 点应工作。");
        AssertTrue(s2.GetActivity(8f) == NpcActivityKind.Work, "守卫 8 点应工作。");
        // 个性影响：高外向社交时长更长（间接验证：生成不抛异常且非空）
        AssertTrue(s1.Activities.Count >= 5, "日程段数应≥5。");
    }

    /// <summary>验证社交模拟异步更新：社交事件触发真实 LLM 对话并影响关系。</summary>
    public static void TestSocialSimulationTriggersConversation()
    {
        var world = new NpcWorld();
        var a = new NpcCharacter { Name = "甲", Personality = new NpcPersonality(0.6f, 0.5f, 0.8f, 0.6f, 0.3f) };
        var b = new NpcCharacter { Name = "乙", Personality = new NpcPersonality(0.5f, 0.5f, 0.7f, 0.6f, 0.3f) };
        // 双方在同一位置，社交时段（20 点 = Social/Leisure）
        a.Position = new System.Numerics.Vector3(0, 0, 0);
        b.Position = new System.Numerics.Vector3(1, 0, 0);
        world.Register(a);
        world.Register(b);

        // mock LLM 返回友好回应
        var mock = new IntentLLMProvider
        {
            CompleteReply = "{\"line\":\"今天天气真好啊\",\"emotion_label\":\"joy\",\"sentiment\":0.8}"
        };
        var client = new LLMClient(new LLMConfig(LLMPlatform.OpenAI, "", "m") { RateLimitPerMinute = 1000 });
        client.Register(mock);
        var conv = new NpcToNpcConversation(client) { MaxTurns = 2 };
        var sim = new NpcSocialSimulation();

        // 执行带对话的社交模拟（20 点 = 社交时段）
        sim.UpdateWithConversationAsync(world, 0.016f, 20f, conv).GetAwaiter().GetResult();

        // 验证：对话应该发生（关系值从 0 变为正值）
        float relA = a.GetRelationship("乙").Value;
        float relB = b.GetRelationship("甲").Value;
        AssertTrue(relA > 0f, $"社交对话应提升甲对乙关系，实际={relA}。");
        AssertTrue(relB > 0f, $"社交对话应提升乙对甲关系，实际={relB}。");
    }

    /// <summary>验证 ECS 决策系统：注册 NPC 后推进帧，触发决策并执行移动。</summary>
    public static void TestNpcDecisionSystemTick()
    {
        var world = new NpcWorld();
        var sys = new NpcDecisionSystem();
        sys.Configure(world); // 无 LLM，走启发式

        var npc = new NpcCharacter
        {
            Name = "测试员",
            Personality = new NpcPersonality(0.5f, 0.5f, 0.5f, 0.5f, 0.5f),
        };
        sys.RegisterNpc(npc);
        AssertTrue(sys.NpcCount == 1, $"应注册 1 个 NPC，实际={sys.NpcCount}。");

        // 模拟 60 帧 @ 16ms
        for (int i = 0; i < 60; i++)
            sys.OnUpdate(1f / 60f);

        // 验证：Brain 已创建，决策/意图存在（启发式回退也应有意图）
        var brain = sys.GetBrain("测试员");
        AssertTrue(brain != null, "应已创建 NpcBrain。");
        AssertTrue(brain!.CurrentIntent != null || brain.IsExecuting,
            "启发式决策应产生意图或执行中。");

        // 验证世界时间推进
        AssertTrue(world.TimeHours > 8f, $"世界时间应推进，实际={world.TimeHours}。");
    }

    // ── NPC 感知系统 ────────────────────────────────────────────────

    public static void TestNpcPerceptionScanDetectsNearbyAndFiltersRange()
    {
        var self = new NpcCharacter { Name = "观察者", Faction = "守卫", Position = new Vector3(0, 0, 0) };
        var near = new NpcCharacter { Name = "近邻", Faction = "中立", Position = new Vector3(3, 0, 0) };
        var far = new NpcCharacter { Name = "远处", Faction = "中立", Position = new Vector3(50, 0, 0) };
        var others = new List<NpcCharacter> { self, near, far };

        var perception = new NpcPerception { SightRange = 20f };
        var visible = perception.Scan(self, others);

        // 近的在范围内，远的超出
        AssertTrue(visible.Any(e => e.Name == "近邻"), "应感知到 3m 内的近邻。");
        AssertTrue(!visible.Any(e => e.Name == "远处"), "50m 处的实体应超出视觉范围不可见。");
        AssertTrue(visible.Count == 1, $"应只有 1 个可见实体，实际={visible.Count}。");
    }

    public static void TestNpcPerceptionDetectsThreatAndTriggersFear()
    {
        var self = new NpcCharacter { Name = "村民", Faction = "村民", Position = new Vector3(0, 0, 0) };
        var enemy = new NpcCharacter { Name = "敌兵", Faction = "敌军", Position = new Vector3(4, 0, 0) };
        // 建立敌对关系（负值关系 + 非友好派系）
        self.GetRelationship("敌兵").Change(-50f);

        var perception = new NpcPerception { SightRange = 20f };
        var others = new List<NpcCharacter> { self, enemy };
        perception.Scan(self, others);

        var threat = perception.NearestThreat;
        AssertTrue(threat != null, "应检测到敌对威胁。");
        AssertTrue(threat!.Name == "敌兵", $"威胁应为「敌兵」，实际={threat.Name}。");

        // 威胁反应：近距离触发恐惧 + 写入记忆
        self.Emotion.Trigger(NpcEmotionType.Neutral, 0f); // 重置
        bool triggered = perception.TriggerThreatResponse(self, threatDist: 6f);
        AssertTrue(triggered, "6m 内敌对目标应触发威胁反应。");
        AssertTrue(self.Emotion.Get(NpcEmotionType.Fear) > 0f, "威胁反应应提升恐惧情绪。");
        AssertTrue(self.Memory.Entries.Any(m => m.Subject == "敌兵"), "威胁反应应写入关于敌兵的记忆。");
    }

    public static void TestNpcPerceptionDescribeFormsReadableContext()
    {
        var self = new NpcCharacter { Name = "酒客", Faction = "中立", Position = new Vector3(0, 0, 0) };
        var a = new NpcCharacter { Name = "吟游诗人", Faction = "中立", Position = new Vector3(2, 0, 0) };
        var b = new NpcCharacter { Name = "守卫", Faction = "守卫", Position = new Vector3(5, 0, 0) };
        self.GetRelationship("守卫").Change(-40f);

        var perception = new NpcPerception { SightRange = 20f };
        perception.Scan(self, new List<NpcCharacter> { self, a, b });
        string desc = perception.Describe();

        AssertTrue(desc.Contains("吟游诗人"), "情境描述应包含可见的吟游诗人。");
        AssertTrue(desc.Contains("守卫"), "情境描述应包含守卫。");
        AssertTrue(desc.Contains("敌对") || desc.Contains("⚠"), "情境描述应标出敌对威胁。");
    }

    public static void TestNpcBrainHeuristicWithPerceptionFleesThreat()
    {
        var npc = new NpcCharacter { Name = "胆小村民", Faction = "村民", Position = new Vector3(0, 0, 0) };
        npc.GetRelationship("强盗").Change(-60f);
        var brain = new NpcBrain(npc);

        var perception = new NpcPerception { SightRange = 20f };
        var enemy = new NpcCharacter { Name = "强盗", Faction = "敌军", Position = new Vector3(3, 0, 0) };
        perception.Scan(npc, new List<NpcCharacter> { npc, enemy });

        var intent = brain.ApplyHeuristicWithPerception("情境", perception);
        AssertTrue(intent != null, "感知启发式应产生意图。");
        AssertTrue(intent!.IntentKind == NpcIntentKind.Flee,
            $"近距威胁应触发 Flee，实际={intent.IntentKind}。");
        AssertTrue(intent.Target == "强盗", $"逃跑目标应为强盗，实际={intent.Target}。");
        AssertTrue(brain.IsExecuting, "意图应用后应进入执行状态。");
    }

    public static void TestNpcBrainHeuristicWithPerceptionSocializesWhenSafe()
    {
        // 社交时段（清除默认日程，设全天 Social）+ 附近友好 NPC → TalkTo（无威胁）
        var npc = new NpcCharacter { Name = "酒客", Faction = "中立", Position = new Vector3(0, 0, 0) };
        npc.Schedule.Activities.Clear();
        npc.Schedule.Activities.Add(new NpcScheduleActivity(NpcActivityKind.Social, 0f, 24f)); // 全天社交
        var brain = new NpcBrain(npc);

        var perception = new NpcPerception { SightRange = 20f };
        var friend = new NpcCharacter { Name = "吟游诗人", Faction = "中立", Position = new Vector3(2, 0, 0) };
        npc.GetRelationship("吟游诗人").Change(30f);
        perception.Scan(npc, new List<NpcCharacter> { npc, friend });

        var intent = brain.ApplyHeuristicWithPerception("情境", perception);
        AssertTrue(intent != null, "感知启发式应产生意图。");
        AssertTrue(intent!.IntentKind == NpcIntentKind.TalkTo,
            $"社交时段遇友好 NPC 应触发 TalkTo，实际={intent.IntentKind}。");
        AssertTrue(intent.Target == "吟游诗人", $"搭话目标应为吟游诗人，实际={intent.Target}。");
    }

    // ── NPC 需求/动机系统 ──────────────────────────────────────────

    public static void TestNpcNeedsEvolveOverTimeAndTriggerGoals()
    {
        var npc = new NpcCharacter { Name = "居民", Position = new Vector3(0, 0, 0) };
        var brain = new NpcBrain(npc);

        // 初始需求都低
        AssertTrue(npc.Needs.Get(NpcNeedType.Hunger) < 0.1f, "初始饥饿应低。");

        // 推进大量时间（无活动=闲逛，饥饿/目标感累积）
        for (int i = 0; i < 1000; i++)
            npc.Needs.Tick(npc.Personality, NpcActivityKind.Idle, 0.1f);

        // 饥饿和目标感应显著上升
        float hunger = npc.Needs.Get(NpcNeedType.Hunger);
        float purpose = npc.Needs.Get(NpcNeedType.Purpose);
        AssertTrue(hunger > 0.6f, $"长时间未进食饥饿应高，实际={hunger:0.0}。");
        AssertTrue(purpose > 0.3f, $"长期闲逛目标感应累积，实际={purpose:0.0}。");

        // 需求驱动意图：饥饿最急 → GoTo 找食物
        var intent = brain.SelectNeedDrivenIntent();
        AssertTrue(intent != null, "高饥饿应产生需求驱动意图。");
        AssertTrue(intent!.IntentKind == NpcIntentKind.GoTo,
            $"饥饿驱动应为 GoTo 找食物，实际={intent.IntentKind}。");
    }

    public static void TestNpcNeedsSatisfactionReducesUrgency()
    {
        var npc = new NpcCharacter { Name = "居民", Position = new Vector3(0, 0, 0) };
        // 累积饥饿到很高
        for (int i = 0; i < 800; i++)
            npc.Needs.Tick(npc.Personality, NpcActivityKind.Idle, 0.1f);
        float hungerBefore = npc.Needs.Get(NpcNeedType.Hunger);
        AssertTrue(hungerBefore > 0.5f, "累积后饥饿应高。");

        // 进食满足
        npc.Needs.Satisfy(NpcNeedType.Hunger, 0.8f);
        float hungerAfter = npc.Needs.Get(NpcNeedType.Hunger);
        AssertTrue(hungerAfter < hungerBefore, "进食后饥饿应下降。");

        // 社交需求：外向者独处时上升，社交后缓解
        npc.Personality = new NpcPersonality(0.5f, 0.5f, 0.9f, 0.5f, 0.5f); // 高外向
        for (int i = 0; i < 500; i++)
            npc.Needs.Tick(npc.Personality, NpcActivityKind.Idle, 0.1f);
        float socialBefore = npc.Needs.Get(NpcNeedType.Social);
        npc.Needs.Satisfy(NpcNeedType.Social, 0.5f);
        AssertTrue(npc.Needs.Get(NpcNeedType.Social) < socialBefore, "社交后社交需求应下降。");
    }

    public static void TestNpcNeedsFeedIntentPromptContext()
    {
        var npc = new NpcCharacter { Name = "饥饿工匠", Occupation = "铁匠", Position = new Vector3(0, 0, 0) };
        for (int i = 0; i < 900; i++)
            npc.Needs.Tick(npc.Personality, NpcActivityKind.Work, 0.1f);

        var brain = new NpcBrain(npc);
        string prompt = brain.BuildIntentPrompt("平原上");

        // 需求应出现在 LLM 提示词中，让模型感知 NPC 内在状态
        AssertTrue(prompt.Contains("需求") || prompt.Contains("饥饿"),
            "LLM 提示词应包含内在需求信息（饥饿等）。");
    }

    public static void TestNpcNeedsMostUrgentRespectsPersonalityWeights()
    {
        // 生存需求权重高：饥饿/安全同等匮乏时应优先于社交/目标
        var npc = new NpcCharacter { Name = "居民", Position = new Vector3(0, 0, 0) };
        // 把所有需求推到接近满值，让加权选择决定胜负
        for (int t = 0; t < 5; t++) npc.Needs.Set((NpcNeedType)t, 0.6f);
        // 外向者社交权重高，但生存需求（Safety 1.3 / Hunger 1.1）仍应压过 Social（0.8+ext*0.4=1.16）
        npc.Personality = new NpcPersonality(0.5f, 0.5f, 0.9f, 0.5f, 0.5f);
        var (need, urgency) = npc.Needs.MostUrgent(npc.Personality);
        AssertTrue(need == NpcNeedType.Safety || need == NpcNeedType.Hunger,
            $"同等匮乏时生存需求（Safety/Hunger）应最急，实际={need}。");
        AssertTrue(urgency > 0.6f, $"最急需求分应 > 0.6，实际={urgency:0.0}。");

        // 高神经质者安全基线更高，同等条件下 Safety 应更急
        npc.Personality = new NpcPersonality(0.5f, 0.5f, 0.5f, 0.5f, 0.9f);
        for (int i = 0; i < 50; i++) npc.Needs.Tick(npc.Personality, NpcActivityKind.Idle, 0.1f);
        float safetyVal = npc.Needs.Get(NpcNeedType.Safety);
        // 神经质者安全基线（0.05+neuro*0.15）应使 Safety 保持一定水平
        AssertTrue(safetyVal > 0.0f, $"高神经质者应有安全基线，实际={safetyVal:0.0}。");
    }

    public static void TestNpcNeedsSatisfyClampsToZeroOnOverSatisfaction()
    {
        // 过度满足（Satisfy 量超过当前匮乏度）应钳制在 [0,1]，不出现负值
        var npc = new NpcCharacter { Name = "居民", Position = new Vector3(0, 0, 0) };
        npc.Needs.Set(NpcNeedType.Hunger, 0.2f);
        npc.Needs.Satisfy(NpcNeedType.Hunger, 5.0f); // 远超当前匮乏度
        float hunger = npc.Needs.Get(NpcNeedType.Hunger);
        AssertTrue(hunger >= 0f && hunger <= 1f, $"过度满足后饥饿应钳制在 [0,1]，实际={hunger}。");
        AssertTrue(hunger == 0f, $"过度满足后饥饿应为 0，实际={hunger}。");

        // Set 也应钳制上界
        npc.Needs.Set(NpcNeedType.Energy, 9.0f);
        AssertTrue(npc.Needs.Get(NpcNeedType.Energy) == 1f, "Set 超界应钳制为 1。");
    }

    public static void TestNpcNeedsSleepRestoresEnergy()
    {
        // Energy 是"疲惫需求"（0=充分休息，1=极度疲惫）：睡眠降低，工作升高
        var npc = new NpcCharacter { Name = "居民", Position = new Vector3(0, 0, 0) };
        npc.Needs.Set(NpcNeedType.Energy, 0.3f);

        // 睡眠 5 小时：疲惫需求应显著下降（被休息缓解）
        for (int i = 0; i < 50; i++)
            npc.Needs.Tick(npc.Personality, NpcActivityKind.Sleep, 0.1f);
        float fatigueAfterSleep = npc.Needs.Get(NpcNeedType.Energy);
        AssertTrue(fatigueAfterSleep < 0.3f, $"睡眠后疲惫需求应下降，实际={fatigueAfterSleep:0.0}。");

        // 工作消耗：从低疲惫上升
        npc.Needs.Set(NpcNeedType.Energy, 0.0f);
        for (int i = 0; i < 50; i++)
            npc.Needs.Tick(npc.Personality, NpcActivityKind.Work, 0.1f);
        AssertTrue(npc.Needs.Get(NpcNeedType.Energy) > 0.0f, "工作后疲惫需求应上升。");
    }
}

/// <summary>暴露启发式日程给测试（不污染公共 API）。</summary>
public static class NpcRoutineGeneratorTestAccess
{
    public static NpcSchedule Heuristic(NpcCharacter npc)
    {
        var client = new LLMClient(new LLMConfig(LLMPlatform.OpenAI, "", "m") { RateLimitPerMinute = 1000 });
        client.Register(new FailLLMProvider());
        var gen = new NpcRoutineGenerator(client);
        return gen.GenerateAsync(npc).GetAwaiter().GetResult();
    }
}

/// <summary>始终失败的 LLM provider（触发本地回退路径测试）。</summary>
public sealed class FailLLMProvider : ILLMProvider
{
    public LLMPlatform Platform => LLMPlatform.OpenAI;

    public Task<LLMResponse> ChatAsync(LLMConversation conv, LLMConfig cfg, CancellationToken ct = default)
        => Task.FromResult(new LLMResponse { Success = false, Error = "mock fail", Platform = LLMPlatform.OpenAI });

    public Task<LLMResponse> CompleteAsync(string prompt, LLMConfig cfg, CancellationToken ct = default)
        => Task.FromResult(new LLMResponse { Success = false, Error = "mock fail", Platform = LLMPlatform.OpenAI });

    public Task<float[]> EmbedAsync(string text, LLMConfig cfg, CancellationToken ct = default)
        => Task.FromResult(Array.Empty<float>());

    public Task StreamChatAsync(LLMConversation conv, LLMConfig cfg, Action<string> onToken, CancellationToken ct = default)
        => Task.FromException(new InvalidOperationException("mock stream fail"));
}
