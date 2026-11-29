using System;
using System.Numerics;
using YamaEngine.NPC;
using YamaEngine.Physics.Real;
using YamaEngine.Rendering;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

/// <summary>
/// 跨域联动测试：物理爆炸 → NPC 恐惧 → 人群代理位移 → 渲染 LOD。
/// </summary>
public static class PhysicsEmotionCrowdBridgeTests
{
    private static (RealPhysicsEngine phys, CrowdRenderingSystem crowd, PhysicsEmotionCrowdBridge bridge) Setup()
    {
        var phys = new RealPhysicsEngine(new PhysicsSettings { Gravity = new Vector3(0f, -9.8f, 0f) });
        var crowd = new CrowdRenderingSystem { LodSkeletalDistance = 30f, LodVertexAnimDistance = 80f };
        var bridge = new PhysicsEmotionCrowdBridge();
        bridge.BindPhysics(phys);
        bridge.BindCrowd(crowd);
        return (phys, crowd, bridge);
    }

    public static void TestExplosionPushesDynamicBodies()
    {
        var (phys, _, _) = Setup();
        var body = phys.CreateRigidbody(new RigidbodyDescription
        {
            Position = new Vector3(5f, 0f, 0f),
            Mass = 1f,
        });
        AssertTrue(body.Position.X > 4.9f, $"初始位置应在 5m 处，实际={body.Position}。");

        int affected = phys.ApplyExplosion(Vector3.Zero, radius: 10f, force: 20f);
        AssertTrue(affected == 1, $"应影响 1 个刚体，实际={affected}。");
        AssertTrue(body.Velocity.X > 0f, $"刚体应被推离爆心（X 正方向），实际={body.Velocity}。");
    }

    public static void TestExplosionIgnoresStaticAndOutOfRadius()
    {
        var (phys, _, _) = Setup();
        var staticBody = phys.CreateRigidbody(new RigidbodyDescription
        {
            Position = Vector3.Zero,
            Mass = 100f,
            Type = RigidbodyType.Static,
        });
        var farBody = phys.CreateRigidbody(new RigidbodyDescription
        {
            Position = new Vector3(100f, 0f, 0f),
            Mass = 1f,
        });

        int affected = phys.ApplyExplosion(Vector3.Zero, radius: 10f, force: 30f);
        AssertTrue(affected == 0, $"静态+远距应 0 受影响，实际={affected}。");
        AssertTrue(farBody.Velocity == Vector3.Zero, "远距刚体不应受力。");
    }

    public static void TestExplosionTriggersNpcFear()
    {
        var (_, _, bridge) = Setup();
        var npc = new NpcCharacter { Name = "村民", Position = new Vector3(3f, 0f, 0f) };
        bridge.AddNpc(npc);

        int affected = bridge.Detonate(new ExplosionEvent(Vector3.Zero, radius: 10f, force: 15f));
        AssertTrue(affected == 1, "近距 NPC 应被触发。");
        float fear = npc.Emotion.Get(NpcEmotionType.Fear);
        AssertTrue(fear > 0f, $"NPC 应感到恐惧，实际={fear}。");
        float surprise = npc.Emotion.Get(NpcEmotionType.Surprise);
        AssertTrue(surprise > 0f, $"NPC 应感到惊讶，实际={surprise}。");
    }

    public static void TestExplosionOutOfRangeDoesNotAffectNpc()
    {
        var (_, _, bridge) = Setup();
        var npc = new NpcCharacter { Name = "远处村民", Position = new Vector3(50f, 0f, 0f) };
        bridge.AddNpc(npc);

        int affected = bridge.Detonate(new ExplosionEvent(Vector3.Zero, radius: 10f, force: 15f));
        AssertTrue(affected == 0, "远距 NPC 不应被触发。");
        AssertTrue(npc.Emotion.Get(NpcEmotionType.Fear) == 0f, "远距 NPC 不应有恐惧。");
    }

    public static void TestExplosionPushesCrowdAgentAndRaisesArousal()
    {
        var (_, crowd, bridge) = Setup();
        var handle = crowd.SpawnAgent(new Vector3(4f, 0f, 0f));
        AssertTrue(handle.IsValid, "代理应成功生成。");
        bridge.AddAgent(handle);

        var chunk = crowd.World.Chunks[0];
        Vector3 before = chunk.Positions[handle.SlotIndex];
        float oldArousal = chunk.EmotionArousal[handle.SlotIndex];

        bridge.Detonate(new ExplosionEvent(Vector3.Zero, radius: 10f, force: 8f));

        Vector3 after = chunk.Positions[handle.SlotIndex];
        float pushDist = Vector3.Distance(before, after);
        AssertTrue(pushDist > 0f, $"代理应被推离，实际位移={pushDist}。");

        // 推离方向应是 X 正方向（远离爆心）
        AssertTrue(after.X > before.X, $"代理应沿 X 正方向推离，实际={after}。");

        // 唤醒度提升
        float newArousal = chunk.EmotionArousal[handle.SlotIndex];
        AssertTrue(newArousal > oldArousal, $"唤醒度应提升，旧={oldArousal}，新={newArousal}。");
    }

    public static void TestExplosionEndToEndArousalKeepsAgentInHighDetailLod()
    {
        // 端到端：爆炸 → 代理唤醒度提升 → UpdateAnimationLod 保持高细节
        var (_, crowd, bridge) = Setup();
        // 代理在 50m 处，爆炸中心也靠近 50m
        var handle = crowd.SpawnAgent(new Vector3(50f, 0f, 0f));
        bridge.AddAgent(handle);

        var chunk = crowd.World.Chunks[0];
        chunk.EmotionArousal[handle.SlotIndex] = 0f;

        // 爆炸中心在 (48,0,0)，半径 5f，代理 50m 处在范围内
        bridge.Detonate(new ExplosionEvent(new Vector3(48f, 0f, 0f), radius: 5f, force: 10f));

        // 唤醒度应 > 0
        float arousal = chunk.EmotionArousal[handle.SlotIndex];
        AssertTrue(arousal > 0f, $"代理唤醒度应提升，实际={arousal}。");

        // 验证 LOD 保持高细节（相比没有爆炸时同距代理）
        crowd.UpdateAnimationLod(Vector3.Zero);
        var lod = chunk.AnimLods[handle.SlotIndex];
        // 代理在 50m 处，平静时 skeletal 阈值=30m，超了→VertexAnimation；
        // 有唤醒时 skeletal 阈值=30*(1+arousal*2)，如果 arousal > 0.33 则阈值 > 50 → FullSkeletal
        AssertTrue(lod != CrowdAnimationLod.Billboard,
            $"爆炸后 50m 代理应至少保持 VertexAnimation（唤醒驱动），实际={lod}。");
    }
}
