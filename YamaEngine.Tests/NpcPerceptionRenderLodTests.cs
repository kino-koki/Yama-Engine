using System;
using System.Linq;
using System.Numerics;
using YamaEngine.NPC;
using YamaEngine.Rendering;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

/// <summary>
/// NPC 感知驱动的渲染 LOD 集成测试。
/// 验证：情绪唤醒度高的代理（逃跑/战斗）在高距保持高细节 LOD，
/// 平静代理按标准距离降级。这是 NPC AI 域 → 渲染域的感知驱动联动。
/// </summary>
public static class NpcPerceptionRenderLodTests
{
    /// <summary>构建一个可运行的人群渲染系统（headless，无 GPU 依赖）。</summary>
    private static CrowdRenderingSystem BuildCrowdSystem()
    {
        var sys = new CrowdRenderingSystem
        {
            LodSkeletalDistance = 30f,
            LodVertexAnimDistance = 80f,
        };
        return sys;
    }

    public static void TestPerceptionDrivenLodKeepsArousedNpcsInDetail()
    {
        var sys = BuildCrowdSystem();

        // 两个代理在相同位置（50m 处），唤醒度不同
        var calm = sys.SpawnAgent(new Vector3(50f, 0f, 0f));
        var aroused = sys.SpawnAgent(new Vector3(50f, 0f, 0f));
        AssertTrue(calm.IsValid && aroused.IsValid, "两个代理应成功生成。");

        // 平静代理唤醒度 = 0（默认）
        // 激动代理唤醒度 = 1（逃跑中的 NPC，由 NpcPerception 写入）
        var chunk = sys.World.Chunks[0];
        chunk.EmotionArousal[calm.SlotIndex] = 0f;
        chunk.EmotionArousal[aroused.SlotIndex] = 1f;

        sys.UpdateAnimationLod(Vector3.Zero);

        // 平静代理 50m 超过 VertexAnim(80m)? 不，50<80 → VertexAnimation
        var calmLod = chunk.AnimLods[calm.SlotIndex];
        AssertTrue(calmLod == CrowdAnimationLod.VertexAnimation,
            $"平静代理 50m 应为 VertexAnimation，实际={calmLod}。");

        // 激动代理：skeletalThreshold = 30*(1+1*2)=90m，50m 在内 → FullSkeletal
        var arousedLod = chunk.AnimLods[aroused.SlotIndex];
        AssertTrue(arousedLod == CrowdAnimationLod.FullSkeletal,
            $"唤醒满值代理 50m 应保持 FullSkeletal（叙事重要），实际={arousedLod}。");
    }

    public static void TestPerceptionDrivenLodDropsCalmToBillboardFarAway()
    {
        var sys = BuildCrowdSystem();
        var far = sys.SpawnAgent(new Vector3(100f, 0f, 0f));
        AssertTrue(far.IsValid, "代理应成功生成。");

        var chunk = sys.World.Chunks[0];

        // 平静 + 远距 → Billboard
        chunk.EmotionArousal[far.SlotIndex] = 0f;
        sys.UpdateAnimationLod(Vector3.Zero);
        var lod = chunk.AnimLods[far.SlotIndex];
        AssertTrue(lod == CrowdAnimationLod.Billboard,
            $"平静代理 100m 应降为 Billboard，实际={lod}。");

        // 同位置但唤醒满值：skeletal 阈值 = 30*3 = 90m，100m 仍超 → 但 vertexThreshold = 80*2 = 160m → VertexAnim
        chunk.EmotionArousal[far.SlotIndex] = 1f;
        sys.UpdateAnimationLod(Vector3.Zero);
        var lodAroused = chunk.AnimLods[far.SlotIndex];
        AssertTrue(lodAroused == CrowdAnimationLod.VertexAnimation,
            $"唤醒满值代理 100m 应升为 VertexAnimation（比平静保持细节），实际={lodAroused}。");
    }

    public static void TestNpcFearFeedsCrowdArousalBridge()
    {
        // 端到端：NPC 感知到威胁 → 恐惧情绪 → 写入人群唤醒度 → 影响 LOD
        var npc = new NpcCharacter { Name = "逃跑者", Faction = "村民", Position = Vector3.Zero };
        npc.GetRelationship("强盗").Change(-60f);
        var brain = new NpcBrain(npc);

        var perception = new NpcPerception { SightRange = 20f };
        var enemy = new NpcCharacter { Name = "强盗", Faction = "敌军", Position = new Vector3(3f, 0f, 0f) };
        perception.Scan(npc, new[] { npc, enemy });

        // 威胁反应触发恐惧
        bool triggered = perception.TriggerThreatResponse(npc, threatDist: 6f);
        AssertTrue(triggered, "近距威胁应触发恐惧反应。");
        float fear = npc.Emotion.Get(NpcEmotionType.Fear);
        AssertTrue(fear > 0f, "恐惧情绪应提升。");

        // 恐惧映射到人群唤醒度（fear ∈ [0,1] → arousal）
        float arousal = Math.Clamp(fear, 0f, 1f);
        AssertTrue(arousal > 0f, "恐惧应映射为人群唤醒度。");

        // 写入人群代理 → 验证 LOD 提升
        var sys = BuildCrowdSystem();
        var handle = sys.SpawnAgent(new Vector3(50f, 0f, 0f));
        var chunk = sys.World.Chunks[0];
        chunk.EmotionArousal[handle.SlotIndex] = arousal;
        sys.UpdateAnimationLod(Vector3.Zero);

        var lod = chunk.AnimLods[handle.SlotIndex];
        AssertTrue(lod == CrowdAnimationLod.FullSkeletal,
            $"逃跑 NPC（恐惧驱动唤醒）50m 应保持 FullSkeletal，实际={lod}。");
    }
}
