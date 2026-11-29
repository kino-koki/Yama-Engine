// ════════════════════════════════════════════════════════════════════════
// PhysicsEmotionCrowdBridge.cs — 跨域协调器：物理爆炸 → NPC 恐惧 → 人群位移
//
// 连接三个域：
//   1. 物理域（RealPhysicsEngine.ApplyExplosion）：施加径向冲量
//   2. NPC 域（NpcCharacter.Emotion）：近距离 NPC 触发恐惧情绪
//   3. 人群域（CrowdRenderingSystem）：MassEntity 代理被冲击力推离 + 唤醒度提升
//
// 这是 AI NPC 卖点的真实延伸——环境事件驱动 NPC 情绪、
// 人群代理反应，并联动渲染 LOD（恐惧代理保持高细节）。
// ════════════════════════════════════════════════════════════════════════

using System;
using System.Collections.Generic;
using System.Numerics;
using YamaEngine.NPC;
using YamaEngine.Physics.Real;
using YamaEngine.Rendering;

namespace YamaEngine.NPC;

/// <summary>
/// 一次爆炸事件的世界坐标记录（供跨域分发）。
/// </summary>
public readonly struct ExplosionEvent
{
    public readonly Vector3 Center;
    public readonly float Radius;
    public readonly float Force;

    public ExplosionEvent(Vector3 center, float radius, float force)
    {
        Center = center;
        Radius = MathF.Max(radius, 0f);
        Force = MathF.Max(force, 0f);
    }
}

/// <summary>
/// 跨域桥接器：把物理爆炸事件分发到 NPC 情绪系统与人群渲染系统。
/// 设计原则：物理是事实源，NPC 情绪与人群反应是派生结果。
/// </summary>
public sealed class PhysicsEmotionCrowdBridge
{
    private readonly List<NpcCharacter> _npcs = new();
    private readonly List<MassEntityHandle> _agentHandles = new();
    private RealPhysicsEngine? _physics;
    private CrowdRenderingSystem? _crowd;

    /// <summary>NPC 恐惧强度系数（距离爆炸中心越近，恐惧越高）。</summary>
    public float FearScale { get; set; } = 0.9f;
    /// <summary>人群代理位移倍数（0 = 不动，1 = 完全沿径向方向被推离）。</summary>
    public float CrowdPushScale { get; set; } = 3.0f;
    /// <summary>人群代理唤醒度提升系数（恐惧→唤醒，高唤醒保持高细节 LOD）。</summary>
    public float CrowdArousalBoost { get; set; } = 1.0f;

    /// <summary>注册物理引擎（用于 ApplyExplosion）。</summary>
    public void BindPhysics(RealPhysicsEngine physics) => _physics = physics;
    /// <summary>注册人群渲染系统。</summary>
    public void BindCrowd(CrowdRenderingSystem crowd) => _crowd = crowd;

    /// <summary>添加一个 NPC（受爆炸影响触发恐惧）。</summary>
    public void AddNpc(NpcCharacter npc) => _npcs.Add(npc);
    /// <summary>移除一个 NPC。</summary>
    public void RemoveNpc(NpcCharacter npc) => _npcs.Remove(npc);

    /// <summary>注册一个人群代理（爆炸时被推离 + 唤醒度提升）。</summary>
    public void AddAgent(MassEntityHandle handle) => _agentHandles.Add(handle);

    /// <summary>已知 NPC 数量（诊断）。</summary>
    public int NpcCount => _npcs.Count;
    /// <summary>已注册代理数量（诊断）。</summary>
    public int AgentCount => _agentHandles.Count;

    /// <summary>
    /// 触发一次爆炸：物理施加径向冲量 → NPC 情绪反应 → 人群代理位移+唤醒。
    /// 返回受影响的 NPC 数量。
    /// </summary>
    public int Detonate(in ExplosionEvent evt)
    {
        int npcAffected = 0;

        // 1. 物理域：施加径向冲量
        if (_physics != null)
            _physics.ApplyExplosion(evt.Center, evt.Radius, evt.Force);

        // 2. NPC 域：距离越近恐惧越强（线性衰减，radius 内才触发）
        foreach (var npc in _npcs)
        {
            float dist = Vector3.Distance(npc.Position, evt.Center);
            if (dist > evt.Radius) continue;
            float falloff = 1f - dist / evt.Radius;
            float fear = FearScale * falloff;
            npc.Emotion.Trigger(NpcEmotionType.Fear, fear);
            npc.Emotion.Trigger(NpcEmotionType.Surprise, fear * 0.5f);
            npcAffected++;
        }

        // 3. 人群域：推离 + 唤醒度提升
        if (_crowd != null)
        {
            var world = _crowd.World;
            foreach (var handle in _agentHandles)
            {
                var chunk = world.GetChunk(handle.ChunkIndex);
                if (chunk == null || !chunk.Active[handle.SlotIndex]) continue;

                int slot = handle.SlotIndex;
                Vector3 pos = chunk.Positions[slot];
                float dist = Vector3.Distance(pos, evt.Center);
                if (dist > evt.Radius) continue;

                float falloff = 1f - dist / evt.Radius;
                Vector3 dir = dist < 0.001f
                    ? new Vector3(0f, 1f, 0f)
                    : Vector3.Normalize(pos - evt.Center);

                // 位移：直接推离（MassEntity 无 Velocity，直接移动 Positions）
                float pushDist = evt.Force * falloff * CrowdPushScale;
                chunk.Positions[slot] = pos + dir * pushDist;

                // 唤醒度提升（驱动 LOD 保持高细节）
                float oldArousal = chunk.EmotionArousal[slot];
                float newArousal = Math.Clamp(oldArousal + falloff * CrowdArousalBoost, 0f, 1f);
                chunk.EmotionArousal[slot] = newArousal;
            }
        }

        return npcAffected;
    }
}
