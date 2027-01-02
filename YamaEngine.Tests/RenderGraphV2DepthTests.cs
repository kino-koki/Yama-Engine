// RenderGraphV2DepthTests.cs — V2 别名计划落地、屏障下发与历史帧双缓冲深度回归
// 覆盖: 别名组容量=最大成员而非成员求和 / 运行时每组一个物理资源与池复用 /
//       按 Pass 合并屏障真实下发 / 历史资源排除别名 / SwapHistory ping-pong /
//       导入与持久资源生命周期 / BeginFrame 与 Reset 不残留旧计划 / Dispose 精确释放。
// 全部纯 CPU 确定性：编译期计划不产生 GPU 行为，Execute 用 RHI 替身设备与命令表。
using System;
using System.Collections.Generic;
using System.Linq;
using YamaEngine.Rendering;
using YamaEngine.RHI;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class RenderGraphV2DepthTests
{
    private const RHIFormat Fmt = RHIFormat.R8G8B8A8_UNorm;

    /// <summary>构造 A(1024B) / B(4096B) / C(1024B) 三资源、生命周期链 P0→P1→P2 的图。</summary>
    private static (RenderGraphV2 Graph, RG2Handle A, RG2Handle B, RG2Handle C,
                    List<(string Name, RHITexture Tex)> Seen) BuildAliasGraph()
    {
        var dev = new LayoutRecordingDevice();
        var g = new RenderGraphV2(dev);
        var a = g.CreateTexture("A", Fmt, 16, 16);   // 1024 B
        var b = g.CreateTexture("B", Fmt, 32, 32);   // 4096 B
        var c = g.CreateTexture("C", Fmt, 16, 16);   // 1024 B
        var seen = new List<(string Name, RHITexture Tex)>();
        g.AddPass("P0").Write(a, RG2ResourceAccess.RenderTarget)
            .SetExecute((_, ctx) => seen.Add(("A", ctx.GetTexture(a))));
        g.AddPass("P1").Read(a, RG2ResourceAccess.PixelShaderResource)
            .Write(b, RG2ResourceAccess.RenderTarget)
            .SetExecute((_, ctx) => seen.Add(("B", ctx.GetTexture(b))));
        g.AddPass("P2").Read(b, RG2ResourceAccess.PixelShaderResource)
            .Write(c, RG2ResourceAccess.RenderTarget)
            .SetHasSideEffects()
            .SetExecute((_, ctx) => seen.Add(("C", ctx.GetTexture(c))));
        return (g, a, b, c, seen);
    }

    private static string Members(RG2AliasGroup g)
        => string.Join(",", g.Members.Select(m => m.Name));

    /// <summary>
    /// 编译期别名计划精确：容量取组内最大成员并 512 对齐，而非把成员尺寸逐个累加；
    /// 所有成员 AlignedOffset=0（同块复用），内存统计与 Stats 自洽。
    /// </summary>
    public static void TestV2AliasGroupCapacityIsMaxMemberNotSum()
    {
        var (g, a, b, c, _) = BuildAliasGraph();
        var plan = g.Compile();
        AssertTrue(plan.IsValid, "别名图应编译成功。");
        AssertEqual(3, plan.SortedPasses.Count, "3 个 Pass 都应保留。");
        AssertEqual(2, plan.AliasGroups.Count, "3 个瞬态资源应收敛为 2 个别名组。");
        AssertEqual("B", Members(plan.AliasGroups[0]), "组 0 应只有最大成员 B。");
        AssertEqual("A,C", Members(plan.AliasGroups[1]), "组 1 应为生命周期不重叠的 A/C。");
        AssertEqual(4096UL, plan.AliasGroups[0].SizeBytes, "组 0 容量应为 B 的 4096B。");
        AssertEqual(1024UL, plan.AliasGroups[1].SizeBytes, "组 1 容量应为 A/C 的 1024B。");
        foreach (var grp in plan.AliasGroups)
            foreach (var m in grp.Members)
            {
                AssertEqual(0UL, m.AlignedOffset, m.Name + " 应复用同一块内存，偏移为 0。");
                AssertTrue(m.AliasGroup == grp, m.Name + " 应反查回所属组。");
            }
        AssertEqual(6144UL, plan.Stats.RawEstimatedMemoryBytes,
            "未别名内存应为逐资源之和 1024+4096+1024。");
        AssertEqual(5120UL, plan.Stats.EstimatedMemoryBytes,
            "别名后内存应为按组之和 4096+1024。");
        AssertTrue(plan.Stats.EstimatedMemoryBytes < plan.Stats.RawEstimatedMemoryBytes,
            "别名后内存估计必须严格小于逐资源分配。");
        AssertEqual(1024UL, plan.Stats.RawEstimatedMemoryBytes - plan.Stats.EstimatedMemoryBytes,
            "别名应恰好省下一个 C 的大小。");
        AssertEqual(2, plan.Stats.AliasGroupCount, "Stats 组数应精确。");
        AssertEqual(3, plan.Stats.AliasResourceCount, "Stats 别名成员数应精确。");
        AssertEqual(1, plan.Stats.AliasedResourceCount, "Stats 复用数应精确。");
        AssertEqual(0, plan.Warnings.Count, "所有瞬态资源都被使用，不应有假警告。");
        AssertEqual(6144UL, g.Lifetime.RawEstimatedMemoryBytes, "Lifetime 诊断应一致。");
        AssertEqual(1, g.Lifetime.AliasedResourceCount, "Lifetime 复用数应一致。");
        AssertTrue(g.Lifetime.GetEntry(a)?.FirstPass == 0 && g.Lifetime.GetEntry(a)?.LastPass == 1,
            "A 的生命周期应为 [0,1]。");
        AssertTrue(g.Lifetime.GetEntry(b)?.FirstPass == 1 && g.Lifetime.GetEntry(b)?.LastPass == 2,
            "B 的生命周期应为 [1,2]。");
        AssertTrue(g.Lifetime.GetEntry(c)?.FirstPass == 2 && g.Lifetime.GetEntry(c)?.LastPass == 2,
            "C 的生命周期应为 [2,2]。");
        g.Dispose();
    }

    /// <summary>
    /// Execute 每组只分配一个物理资源，组内句柄经上下文解析到同一实例，
    /// 不同组不同实例；第二帧完全命中别名池零新建；Dispose 精确释放。
    /// </summary>
    public static void TestV2ExecuteSharesOnePhysicalPerAliasGroup()
    {
        var (g, a, b, c, seen) = BuildAliasGraph();
        var plan = g.Compile();
        var cmd = new RecordingCommandList();
        g.Execute(plan, cmd);

        // 替身设备在图的构造中未创建纹理，全部来自 Execute 的别名组分配。
        int created = CountCreatedTextures(g);
        AssertEqual(2, created, "只应创建 2 个物理资源（每组一个），而非逐资源 3 个。");
        AssertEqual(3, seen.Count, "3 个 Pass 都应执行。");
        var ta = seen.First(x => x.Name == "A").Tex;
        var tb = seen.First(x => x.Name == "B").Tex;
        var tc = seen.First(x => x.Name == "C").Tex;
        AssertTrue(ReferenceEquals(ta, tc), "同组 A/C 应解析到同一物理资源。");
        AssertTrue(!ReferenceEquals(ta, tb), "不同组不应共享物理资源。");

        g.Execute(plan, cmd);
        AssertEqual(created, CountCreatedTextures(g),
            "第二帧应完全命中别名池，不再创建物理资源。");
        AssertEqual(6, seen.Count, "第二帧 3 个 Pass 都应执行。");
        g.Dispose();
        AssertEqual(2, CountDisposedTextures(g), "Dispose 应释放 2 个物理资源各一次。");
    }

    // 替身设备由 BuildAliasGraph 内部创建；通过图持有的设备读取诊断计数。
    private static LayoutRecordingDevice DeviceOf(RenderGraphV2 g)
        => (LayoutRecordingDevice)g.Device;
    private static int CountCreatedTextures(RenderGraphV2 g) => DeviceOf(g).CreatedTextures.Count;
    private static int CountDisposedTextures(RenderGraphV2 g) => DeviceOf(g).DisposedTextureNames.Count;

    /// <summary>
    /// 屏障计划按 Pass 分组且 Execute 真实下发：3 条合并后屏障分属 P1/P2，
    /// 状态映射与下发顺序精确，归还别名池后 CurrentState 复位。
    /// </summary>
    public static void TestV2BarrierPlanIsAppliedByPass()
    {
        var (g, _, _, _, _) = BuildAliasGraph();
        var plan = g.Compile();
        AssertEqual(3, plan.Stats.TotalBarriers, "应有 3 条合并后屏障。");
        AssertEqual(2, plan.PassBarriers.Count, "屏障应分属 2 个 Pass。");
        AssertEqual(1, plan.PassBarriers[1].Count, "P1 应有 1 条屏障。");
        AssertEqual(2, plan.PassBarriers[2].Count, "P2 应有 2 条屏障。");
        var p1 = plan.PassBarriers[1][0];
        AssertEqual(RG2ResourceAccess.RenderTarget, p1.FromState, "P1 屏障前态应为 RT。");
        AssertEqual(RG2ResourceAccess.PixelShaderResource, p1.ToState, "P1 屏障后态应为 PSR。");
        var p2States = plan.PassBarriers[2]
            .Select(b => b.FromState + "->" + b.ToState).ToArray();
        AssertEqual("RenderTarget->PixelShaderResource,PixelShaderResource->RenderTarget",
            string.Join(",", p2States), "P2 两条屏障状态链应精确。");
        foreach (var kv in plan.PassBarriers)
            foreach (var b in kv.Value)
                AssertEqual(kv.Key, b.PassIndex, "屏障记录的 PassIndex 应与分组一致。");

        var cmd = new RecordingCommandList();
        g.Execute(plan, cmd);
        AssertEqual(3, cmd.Transitions.Count, "Execute 应下发 3 条状态转换。");
        AssertEqual(RHIResourceState.RenderTarget, cmd.Transitions[0].Before, "首条前态应为 RT。");
        AssertEqual(RHIResourceState.ShaderResource, cmd.Transitions[0].After, "首条后态应为 SRV。");
        AssertEqual(RHIResourceState.RenderTarget, cmd.Transitions[1].Before, "P2 首条前态应为 RT。");
        AssertEqual(RHIResourceState.ShaderResource, cmd.Transitions[1].After, "P2 首条后态应为 SRV。");
        AssertEqual(RHIResourceState.ShaderResource, cmd.Transitions[2].Before,
            "P2 次条前态应为 SRV（物理状态链接续）。");
        AssertEqual(RHIResourceState.RenderTarget, cmd.Transitions[2].After, "P2 次条后态应为 RT。");
        // 同一物理资源的状态链首尾相接，且帧末归还后复位 Common。
        foreach (var grp in cmd.Transitions.GroupBy(t => t.Resource))
        {
            var seq = grp.ToList();
            for (int i = 1; i < seq.Count; i++)
                AssertEqual(seq[i - 1].After, seq[i].Before, "物理状态链应首尾相接。");
            AssertEqual(RHIResourceState.Common, grp.Key.CurrentState,
                "归还别名池后状态应复位为 Common。");
        }
        g.Dispose();
    }

    /// <summary>
    /// 历史资源排除别名：RegisterHistory 必须同步生命周期管理器的镜像条目，
    /// 否则会被当瞬态参与分组、内存统计漏算。
    /// </summary>
    public static void TestV2HistoryResourceExcludedFromAliasing()
    {
        var dev = new LayoutRecordingDevice();
        var g = new RenderGraphV2(dev);
        var desc = RG2ResourceDesc.Texture2D("History", Fmt, 8, 8);
        var h = g.RegisterHistory("History", desc);
        AssertTrue(h.IsValid, "历史句柄应有效。");
        AssertEqual(h, g.GetHistory("History"), "按名应取回历史句柄。");
        g.AddPass("P").Read(h, RG2ResourceAccess.PixelShaderResource)
            .SetHasSideEffects()
            .SetExecute((_, __) => { });

        var plan = g.Compile();
        AssertTrue(plan.IsValid, "历史资源图应编译成功。");
        AssertEqual(0, plan.AliasGroups.Count, "历史资源不应进入别名组。");
        AssertTrue(g.Lifetime.GetEntry(h)?.IsHistory == true,
            "生命周期条目也应标记 IsHistory。");
        AssertEqual(0UL, plan.Stats.RawEstimatedMemoryBytes, "未别名内存不含历史资源。");
        AssertEqual(256UL, plan.Stats.EstimatedMemoryBytes,
            "别名后内存应包含历史资源的 256B。");
        AssertEqual(0, plan.Stats.AliasedResourceCount, "不应有别名复用。");
        g.Dispose();
    }

    /// <summary>
    /// SwapHistory 登记 → 帧末物理 ping-pong：连续帧读到不同实例，
    /// 不再登记时保持不变；两张缓冲最终各释放一次。
    /// </summary>
    public static void TestV2SwapHistoryPingPongsPhysicalResources()
    {
        var dev = new LayoutRecordingDevice();
        var g = new RenderGraphV2(dev);
        var desc = RG2ResourceDesc.Texture2D("History", Fmt, 8, 8);
        var h = g.RegisterHistory("History", desc);
        var seen = new List<RHITexture>();
        g.AddPass("P").Read(h, RG2ResourceAccess.PixelShaderResource)
            .SetHasSideEffects()
            .SetExecute((_, ctx) => seen.Add(ctx.GetTexture(h)));
        var plan = g.Compile();
        var cmd = new RecordingCommandList();

        g.SwapHistory("History");
        g.Execute(plan, cmd);
        AssertEqual(2, dev.CreatedTextures.Count, "首次应创建读/写两侧共 2 张缓冲。");
        AssertEqual(1, seen.Count, "首帧应执行 1 个 Pass。");
        // 登记交换的帧在帧末对调读/写侧，因此影响的是下一帧的读侧。
        // pending 序列 T,T,T,F,F,T,F 期望读侧序列 R,W,R,W,W,W,R。
        g.SwapHistory("History"); g.Execute(plan, cmd);
        AssertEqual(2, dev.CreatedTextures.Count, "交换不应新建物理资源。");
        g.SwapHistory("History"); g.Execute(plan, cmd);
        g.SwapHistory("History"); g.Execute(plan, cmd);
        g.Execute(plan, cmd);   // 不登记
        g.Execute(plan, cmd);   // 不登记
        g.SwapHistory("History"); g.Execute(plan, cmd);
        g.Execute(plan, cmd);   // 观察上一帧交换的结果
        AssertEqual(7, seen.Count, "7 帧各执行 1 个 Pass。");
        AssertEqual(2, dev.CreatedTextures.Count, "全程只应有读/写两侧 2 张缓冲。");
        AssertTrue(!ReferenceEquals(seen[0], seen[1]), "交换后应读到另一个物理实例。");
        AssertTrue(ReferenceEquals(seen[0], seen[2]), "再次交换应回到首帧实例。");
        AssertTrue(ReferenceEquals(seen[1], seen[3]), "第三次交换应切回另一实例。");
        AssertTrue(ReferenceEquals(seen[3], seen[4]), "未登记交换时读侧应保持不变。");
        AssertTrue(ReferenceEquals(seen[4], seen[5]), "登记交换只影响下一帧的读侧。");
        AssertTrue(!ReferenceEquals(seen[5], seen[6]), "上一帧登记的交换应在下一帧生效。");
        AssertTrue(ReferenceEquals(seen[0], seen[6]), "ping-pong 应回到首帧实例。");
        AssertTrue(!g.GetHistory("History").Equals(RG2Handle.Invalid), "历史句柄应保持有效。");
        g.Dispose();
        AssertEqual(2, dev.DisposedTextureNames.Count, "两张缓冲应各释放一次。");
    }

    /// <summary>
    /// 导入资源由外部管理不被释放；持久资源跨帧复用同一实例且只创建一次。
    /// </summary>
    public static void TestV2ImportedAndPersistentResourcesAreNotDisposed()
    {
        var dev = new LayoutRecordingDevice();
        var g = new RenderGraphV2(dev);
        var external = dev.CreateTexture(new RHITextureDesc
        {
            Dimension = RHIResourceDimension.Texture2D,
            Format = Fmt, Width = 8, Height = 8,
            DepthOrArraySize = 1, MipLevels = 1, SampleCount = 1
        }, "External");
        var imported = g.ImportTexture("External", external);
        var persistent = g.CreatePersistent("Persistent",
            RG2ResourceDesc.Texture2D("Persistent", Fmt, 8, 8));
        var seen = new List<RHITexture>();
        g.AddPass("P").Write(imported, RG2ResourceAccess.RenderTarget)
            .Read(persistent, RG2ResourceAccess.PixelShaderResource)
            .SetHasSideEffects()
            .SetExecute((_, ctx) => seen.Add(ctx.GetTexture(imported)));
        var plan = g.Compile();
        AssertTrue(plan.IsValid, "含导入/持久资源图应编译成功。");
        AssertEqual(0, plan.AliasGroups.Count, "导入/持久资源不应参与别名。");
        var cmd = new RecordingCommandList();
        g.Execute(plan, cmd);
        g.Execute(plan, cmd);
        AssertEqual(2, seen.Count, "两帧各执行 1 个 Pass。");
        AssertTrue(ReferenceEquals(external, seen[0]) && ReferenceEquals(external, seen[1]),
            "导入资源应始终映射到外部实例。");
        AssertEqual(2, dev.CreatedTextures.Count,
            "只应创建外部纹理与 1 个持久资源，不重复分配。");
        AssertTrue(dev.DisposedTextureNames.All(n => n != "External"),
            "导入资源不应被 RenderGraph 释放。");
        g.Dispose();
        AssertTrue(dev.DisposedTextureNames.All(n => n != "External"),
            "Dispose 也不应释放导入资源。");
        AssertEqual(1, dev.DisposedTextureNames.Count(n => n != "External"),
            "持久资源应恰好释放一次。");
    }

    /// <summary>
    /// BeginFrame 复位生命周期与别名计划：重建同图后区间、组与屏障不残留旧值。
    /// </summary>
    public static void TestV2BeginFrameResetsLifetimeAndAliasPlan()
    {
        var (g, a, b, c, _) = BuildAliasGraph();
        var first = g.Compile();
        string Snapshot(RG2CompiledPlan p) => string.Join("|", p.AliasGroups.Select(x =>
            x.AliasId + ":" + Members(x) + ":" + x.SizeBytes)) + "#" + p.Stats.TotalBarriers;
        string baseline = Snapshot(first);

        g.BeginFrame();
        AssertEqual(0, g.PassCount, "BeginFrame 应清空 Pass。");
        AssertEqual(0, g.Lifetime.AliasGroups.Count, "BeginFrame 应清空别名组。");
        foreach (var h in new[] { a, b, c })
        {
            var e = g.Lifetime.GetEntry(h);
            AssertTrue(e != null && e.AliasGroup == null, "旧别名归属应被清除。");
            AssertEqual(int.MaxValue, e!.FirstPass, "旧首用 Pass 应复位。");
            AssertEqual(int.MinValue, e.LastPass, "旧末用 Pass 应复位。");
        }
        // 用同名同句柄重建同样的 Pass 链。
        g.AddPass("P0").Write(a, RG2ResourceAccess.RenderTarget).SetExecute((_, __) => { });
        g.AddPass("P1").Read(a, RG2ResourceAccess.PixelShaderResource)
            .Write(b, RG2ResourceAccess.RenderTarget).SetExecute((_, __) => { });
        g.AddPass("P2").Read(b, RG2ResourceAccess.PixelShaderResource)
            .Write(c, RG2ResourceAccess.RenderTarget).SetHasSideEffects()
            .SetExecute((_, __) => { });
        var second = g.Compile();
        AssertEqual(baseline, Snapshot(second), "重建后别名计划与屏障数应确定可复现。");
        AssertEqual(1, g.Lifetime.AliasedResourceCount, "复用数应与首帧一致。");
        g.Dispose();
    }

    /// <summary>
    /// Reset 释放所有物理资源、清空生命周期追踪；重建后别名计划逐字确定。
    /// </summary>
    public static void TestV2ResetReleasesPhysicalResources()
    {
        var (g, a, b, c, _) = BuildAliasGraph();
        var plan = g.Compile();
        var cmd = new RecordingCommandList();
        g.Execute(plan, cmd);
        string Snapshot(RG2CompiledPlan p) => string.Join("|", p.AliasGroups.Select(x =>
            x.AliasId + ":" + Members(x) + ":" + x.SizeBytes)) + "#" +
            p.Stats.RawEstimatedMemoryBytes + "#" + p.Stats.TotalBarriers;
        string baseline = Snapshot(plan);

        g.Reset();
        AssertEqual(0, g.PassCount, "Reset 应清空 Pass。");
        AssertEqual(0, g.ResourceCount, "Reset 应清空资源。");
        AssertEqual(0, g.Lifetime.AliasGroups.Count, "Reset 应清空别名组。");
        AssertTrue(g.Lifetime.GetEntry(a) == null, "Reset 应清空生命周期条目。");
        AssertEqual(2, CountDisposedTextures(g), "Reset 应释放 2 个物理资源各一次。");

        // 重建同名同规格图，验证不残留旧条目导致的别名漂移。
        var a2 = g.CreateTexture("A", Fmt, 16, 16);
        var b2 = g.CreateTexture("B", Fmt, 32, 32);
        var c2 = g.CreateTexture("C", Fmt, 16, 16);
        g.AddPass("P0").Write(a2, RG2ResourceAccess.RenderTarget).SetExecute((_, __) => { });
        g.AddPass("P1").Read(a2, RG2ResourceAccess.PixelShaderResource)
            .Write(b2, RG2ResourceAccess.RenderTarget).SetExecute((_, __) => { });
        g.AddPass("P2").Read(b2, RG2ResourceAccess.PixelShaderResource)
            .Write(c2, RG2ResourceAccess.RenderTarget).SetHasSideEffects()
            .SetExecute((_, __) => { });
        var rebuilt = g.Compile();
        AssertEqual(baseline, Snapshot(rebuilt), "重建后计划应逐字一致。");
        AssertEqual(3, g.Lifetime.Entries.Count, "生命周期条目应恰好 3 个。");
        g.Dispose();
    }
}
