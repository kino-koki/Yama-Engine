// WorldRenderGraphBarrierTests.cs — RenderGraph 编译期屏障生成与依赖图落地深度回归
// 覆盖: 真实图每 Pass 屏障精确计数 / DSV 双角色合并为单一写态 / UAV 执行依赖 /
//       编译依赖图填充 / Execute 真实下发编译屏障 / 重复编译确定性 / 最小图状态链。
// 全部纯 CPU 确定性：编译期屏障不持有 RHI 资源实例，Execute 用 RHI 替身设备与命令表。
using System;
using System.Collections.Generic;
using System.Linq;
using YamaEngine.Rendering;
using YamaEngine.RHI;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class WorldRenderGraphBarrierTests
{
    private static List<RenderGraphBarrier> Barriers(RenderGraphCompilationResult r, string pass)
        => r.Passes.First(p => p.Pass.Name == pass).Barriers;

    private static string Desc(RenderGraphBarrier b)
        => b.Kind + ":" + b.ResourceName + ":" + b.StateBefore + "->" + b.StateAfter;

    /// <summary>
    /// 真实 9 Pass 图的编译期屏障逐 Pass 精确：26 条（24 状态转换 + 2 UAV 执行依赖），
    /// 且每条的 (Kind, 资源, 前态, 后态) 与声明表/拓扑推导完全一致。
    /// </summary>
    public static void TestRealGraphBarriersExact()
    {
        var r = WorldRenderGraphResourceBinder.BuildGraph(
            new WorldRenderContext { RenderWidth = 800, RenderHeight = 600,
                                     ScreenWidth = 800, ScreenHeight = 600 }).Graph.Compile();
        AssertTrue(r.IsValid, "真实图应编译成功。");
        AssertEqual(9, r.Passes.Count, "9 个 Pass 都应保留。");
        AssertEqual(26, r.BarrierCount, "应推导 26 条屏障。");
        AssertEqual(2, r.UavBarrierCount, "其中 2 条应为 UAV 执行依赖。");
        AssertEqual(24, r.BarrierCount - r.UavBarrierCount, "应有 24 条状态转换。");
        AssertEqual(26, r.Passes.Sum(p => p.Barriers.Count), "逐 Pass 屏障数之和应等于统计。");
        AssertEqual(2, r.Passes.Sum(p => p.Barriers.Count(b => b.Kind == RenderGraphBarrierKind.Uav)),
            "逐 Pass 的 UAV 屏障数之和应等于统计。");

        string[][] expected =
        {
            new[] { "Transition:DepthBuffer_ZPre:Common->DepthWrite" },
            new[] { "Transition:GeometryBuffer_Albedo:Common->RenderTarget",
                    "Transition:GeometryBuffer_Normal:Common->RenderTarget",
                    "Transition:GeometryBuffer_Specular:Common->RenderTarget",
                    "Transition:GeometryBuffer_MotionVectors:Common->RenderTarget",
                    "Transition:DepthBuffer:Common->DepthWrite" },
            Array.Empty<string>(),
            new[] { "Transition:SSAO_Output:Common->UnorderedAccess",
                    "Transition:DepthBuffer_ZPre:DepthWrite->ShaderResource",
                    "Transition:GeometryBuffer_Normal:RenderTarget->ShaderResource" },
            new[] { "Transition:Lighting_Output:Common->UnorderedAccess",
                    "Transition:GeometryBuffer_Albedo:RenderTarget->ShaderResource",
                    "Transition:GeometryBuffer_Specular:RenderTarget->ShaderResource",
                    "Transition:DepthBuffer:DepthWrite->ShaderResource",
                    "Uav:SSAO_Output:UnorderedAccess->ShaderResource",
                    "Transition:SSAO_Output:UnorderedAccess->ShaderResource" },
            new[] { "Transition:SceneColor_HDR:ShaderResource->RenderTarget",
                    "Transition:DepthBuffer:ShaderResource->DepthWrite",
                    "Uav:Lighting_Output:UnorderedAccess->ShaderResource",
                    "Transition:Lighting_Output:UnorderedAccess->ShaderResource" },
            new[] { "Transition:Translucency_Output:Common->RenderTarget",
                    "Transition:SceneColor_HDR:RenderTarget->ShaderResource" },
            new[] { "Transition:SceneColor_LDR:ShaderResource->RenderTarget",
                    "Transition:PostProcess_Temp:Common->ShaderResource",
                    "Transition:PostProcess_HalfRes:Common->ShaderResource",
                    "Transition:PostProcess_Bloom:Common->ShaderResource" },
            new[] { "Transition:Translucency_Output:RenderTarget->ShaderResource" }
        };
        string[] names = { "ZPrepass", "GeometryBuffer", "ShadowMap", "SSAO", "LightResolve",
                           "ForwardPass", "Translucency", "PostProcess", "UI" };
        for (int i = 0; i < names.Length; i++)
        {
            var actual = Barriers(r, names[i]).Select(Desc).ToArray();
            AssertEqual(expected[i].Length, actual.Length,
                names[i] + " 的屏障条数应精确。");
            for (int j = 0; j < actual.Length; j++)
                AssertEqual(expected[i][j], actual[j], names[i] + " 第 " + j + " 条屏障应精确。");
        }
        // 统计与诊断字段同步暴露。
        AssertEqual(26, r.Stats.BarrierCount, "Stats 应暴露屏障总数。");
        AssertEqual(2, r.Stats.UavBarrierCount, "Stats 应暴露 UAV 屏障数。");
        foreach (var b in r.Passes.SelectMany(p => p.Barriers))
        {
            AssertTrue(b.Handle.IsValid, b.Describe() + " 屏障应持有有效句柄。");
            AssertTrue(!string.IsNullOrEmpty(b.ResourceName), "屏障应登记资源名便于诊断。");
            AssertTrue(b.Describe().Contains(b.ResourceName, StringComparison.Ordinal),
                "Describe 应含资源名。");
            AssertEqual(b.Describe(), b.ToString(), "ToString 应与 Describe 一致。");
        }
    }

    /// <summary>
    /// DSV 双角色合并：5 处 (DSRead + DSWrite 同资源) 只产生一个 DepthWrite 屏障，
    /// 不再像旧 Execute 那样先转 DepthWrite 再转 DepthRead、使深度写落在读态。
    /// </summary>
    public static void TestDsvDualRoleMergesToSingleDepthWrite()
    {
        var r = WorldRenderGraphResourceBinder.BuildGraph(
            new WorldRenderContext { RenderWidth = 640, RenderHeight = 480 }).Graph.Compile();
        string[] dualPasses = { "ZPrepass", "ShadowMap", "GeometryBuffer",
                                "ForwardPass", "Translucency" };
        string[] dualResources = { "DepthBuffer_ZPre", "DepthBuffer_ZPre", "DepthBuffer",
                                   "DepthBuffer", "DepthBuffer" };
        for (int i = 0; i < dualPasses.Length; i++)
        {
            var hits = Barriers(r, dualPasses[i])
                .Where(b => b.ResourceName == dualResources[i]).ToList();
            AssertTrue(hits.Count <= 1, dualPasses[i] + " 对 " + dualResources[i] +
                " 至多只应有 1 条屏障（双角色合并）。");
            foreach (var b in hits)
                AssertEqual(RHIResourceState.DepthWrite, b.StateAfter,
                    dualPasses[i] + " 的 DSV 最终状态应是 DepthWrite 而非 DepthRead。");
        }
        // 反向守卫：整张图的任何转换都不得把资源转成 DepthRead。
        AssertEqual(0, r.Passes.SelectMany(p => p.Barriers)
            .Count(b => b.StateAfter == RHIResourceState.DepthRead),
            "DSV 深度测试读不应单独生成 DepthRead 转换。");
        AssertTrue(Barriers(r, "ZPrepass").Any(b =>
            b.ResourceName == "DepthBuffer_ZPre" && b.StateBefore == RHIResourceState.Common &&
            b.StateAfter == RHIResourceState.DepthWrite),
            "ZPrepass 应有 Common→DepthWrite 的首次转换。");
        AssertTrue(Barriers(r, "ForwardPass").Any(b =>
            b.ResourceName == "DepthBuffer" && b.StateBefore == RHIResourceState.ShaderResource &&
            b.StateAfter == RHIResourceState.DepthWrite),
            "ForwardPass 应有 ShaderResource→DepthWrite 的复用转换。");
    }

    /// <summary>
    /// UAV 写→后续读：必须额外插入 UAV 执行依赖，且排在状态转换之前；
    /// 两个 compute 输出各一条，不多不少。
    /// </summary>
    public static void TestUavWritesInsertExecutionDependency()
    {
        var r = WorldRenderGraphResourceBinder.BuildGraph(
            new WorldRenderContext { RenderWidth = 640, RenderHeight = 480 }).Graph.Compile();
        var ssao = Barriers(r, "LightResolve").Where(b => b.ResourceName == "SSAO_Output").ToList();
        AssertEqual(2, ssao.Count, "SSAO_Output 应有 UAV 屏障 + 状态转换各一条。");
        AssertEqual(RenderGraphBarrierKind.Uav, ssao[0].Kind, "UAV 执行依赖应排在前面。");
        AssertEqual(RenderGraphBarrierKind.Transition, ssao[1].Kind, "状态转换应在其后。");
        AssertEqual(RHIResourceState.UnorderedAccess, ssao[0].StateBefore, "前态应为 UAV 写。");
        AssertEqual(RHIResourceState.ShaderResource, ssao[1].StateAfter, "后态应为 SRV 读。");

        var light = Barriers(r, "ForwardPass").Where(b => b.ResourceName == "Lighting_Output").ToList();
        AssertEqual(2, light.Count, "Lighting_Output 应有 UAV 屏障 + 状态转换各一条。");
        AssertEqual(RenderGraphBarrierKind.Uav, light[0].Kind, "延迟光照输出应插 UAV 依赖。");
        AssertEqual(RHIResourceState.UnorderedAccess, light[1].StateBefore,
            "状态转换起点应是 UnorderedAccess。");

        AssertEqual(2, r.Passes.SelectMany(p => p.Barriers)
            .Count(b => b.Kind == RenderGraphBarrierKind.Uav), "全图恰好 2 条 UAV 屏障。");
    }

    /// <summary>
    /// 编译依赖图落地：Dependencies 不再是空表，引用同一批 CompiledRenderPass 实例，
    /// 与版本化依赖推导一致，且不含被剔除 Pass。
    /// </summary>
    public static void TestCompiledDependenciesAreFilled()
    {
        var r = WorldRenderGraphResourceBinder.BuildGraph(
            new WorldRenderContext { RenderWidth = 640, RenderHeight = 480 }).Graph.Compile();
        string[][] expected =
        {
            Array.Empty<string>(), Array.Empty<string>(),
            new[] { "ZPrepass" },
            new[] { "GeometryBuffer", "ShadowMap" },
            new[] { "GeometryBuffer", "SSAO" },
            new[] { "GeometryBuffer", "LightResolve" },
            new[] { "ForwardPass" },
            new[] { "ForwardPass" },
            new[] { "PostProcess", "Translucency" }
        };
        string[] names = { "ZPrepass", "GeometryBuffer", "ShadowMap", "SSAO", "LightResolve",
                           "ForwardPass", "Translucency", "PostProcess", "UI" };
        for (int i = 0; i < names.Length; i++)
        {
            var cp = r.Passes.First(p => p.Pass.Name == names[i]);
            var deps = cp.Dependencies.Select(d => d.Pass.Name).OrderBy(x => x, StringComparer.Ordinal).ToArray();
            var want = expected[i].OrderBy(x => x, StringComparer.Ordinal).ToArray();
            AssertEqual(want.Length, deps.Length, names[i] + " 的依赖数应精确。");
            for (int j = 0; j < want.Length; j++)
                AssertEqual(want[j], deps[j], names[i] + " 的依赖应精确。");
            foreach (var d in cp.Dependencies)
            {
                AssertTrue(r.Passes.Contains(d), names[i] + " 的依赖应引用编译结果中的实例。");
                AssertTrue(!d.IsCulled, names[i] + " 不应依赖被剔除的 Pass。");
                AssertTrue(d.SortIndex < cp.SortIndex, "依赖应排在拓扑顺序更靠前的位置。");
            }
        }
        AssertTrue(r.Passes.Any(p => p.Dependencies.Count > 0), "依赖图不应整体为空。");
    }

    /// <summary>
    /// 最小图：状态链 Common→DepthWrite→ShaderResource→DepthWrite，
    /// 同状态相邻 Pass 不产生冗余屏障，且屏障数可独立复算。
    /// </summary>
    public static void TestMinimalStateChainHasNoRedundantBarriers()
    {
        var graph = new RenderGraph("StateChain");
        var d = graph.CreateResource(RenderGraphResourceDesc.Texture2D(
            "Depth", RHIFormat.D32_Float, 8, 8));
        var c = graph.CreateResource(RenderGraphResourceDesc.Texture2D(
            "Color", RHIFormat.R8G8B8A8_UNorm, 8, 8));
        graph.AddPass("WriteDepth", RenderGraphPassType.Render)
            .Write(d, RenderGraphResourceAccess.DepthStencilWrite);
        graph.AddPass("ReuseDepth", RenderGraphPassType.Render)
            .Write(d, RenderGraphResourceAccess.DepthStencilWrite)
            .Write(c, RenderGraphResourceAccess.RenderTarget);
        graph.AddPass("SampleDepth", RenderGraphPassType.Compute)
            .Read(d).Read(c)
            .Write(c, RenderGraphResourceAccess.ShaderWrite);
        graph.AddPass("Present", RenderGraphPassType.Render)
            .Read(c).SetHasSideEffects();

        var r = graph.Compile();
        AssertTrue(r.IsValid, "最小图应编译成功。");
        AssertEqual(4, r.Passes.Count, "4 个 Pass 都不应被剔除。");
        AssertEqual(6, r.BarrierCount, "状态链应推导 6 条屏障。");
        AssertEqual(1, r.UavBarrierCount, "其中 1 条应为 UAV 执行依赖。");
        string[][] expected =
        {
            new[] { "Transition:Depth:Common->DepthWrite" },
            new[] { "Transition:Color:Common->RenderTarget" },
            new[] { "Transition:Color:RenderTarget->UnorderedAccess",
                    "Transition:Depth:DepthWrite->ShaderResource" },
            new[] { "Uav:Color:UnorderedAccess->ShaderResource",
                    "Transition:Color:UnorderedAccess->ShaderResource" }
        };
        for (int i = 0; i < expected.Length; i++)
        {
            var actual = r.Passes[i].Barriers.Select(Desc).ToArray();
            AssertEqual(expected[i].Length, actual.Length, r.Passes[i].Pass.Name + " 的屏障条数应精确。");
            for (int j = 0; j < actual.Length; j++)
                AssertEqual(expected[i][j], actual[j],
                    r.Passes[i].Pass.Name + " 第 " + j + " 条屏障应精确。");
        }
        // 同状态相邻 Pass 不重复转换：ReuseDepth 复用 Depth 却不为它生成任何屏障。
        AssertEqual(0, r.Passes[1].Barriers.Count(b => b.ResourceName == "Depth"),
            "复用同状态 DSV 不应产生冗余转换。");
        AssertEqual(r.BarrierCount, r.Passes.Sum(p => p.Barriers.Count),
            "统计应与逐 Pass 之和一致。");
    }

    /// <summary>
    /// Execute 真实下发编译好的屏障：状态转换次数 = 编译期 Transition 数，
    /// UAVBarrier 次数 = 编译期 Uav 数；顺序与编译结果一致；
    /// 资源的 CurrentState 最终与最后一次转换的后态一致；Pass 按拓扑顺序执行。
    /// </summary>
    public static void TestExecuteAppliesCompiledBarriers()
    {
        var dev = new LayoutRecordingDevice();
        var graph = new RenderGraph(dev, "ExecuteBarriers");
        var depth = graph.CreateResource(RenderGraphResourceDesc.Texture2D(
            "Depth", RHIFormat.D32_Float, 8, 8));
        var uav = graph.CreateResource(RenderGraphResourceDesc.Texture2D(
            "UavOut", RHIFormat.R8G8B8A8_UNorm, 8, 8));
        var color = graph.CreateResource(RenderGraphResourceDesc.Texture2D(
            "Color", RHIFormat.R8G8B8A8_UNorm, 8, 8));
        var executed = new List<string>();
        graph.AddPass("Depth", RenderGraphPassType.Render)
            .Write(depth, RenderGraphResourceAccess.DepthStencilWrite)
            .SetExecute((_, __) => executed.Add("Depth"));
        graph.AddPass("Compute", RenderGraphPassType.Compute)
            .Read(depth).Write(uav, RenderGraphResourceAccess.ShaderWrite)
            .SetExecute((_, __) => executed.Add("Compute"));
        graph.AddPass("Composite", RenderGraphPassType.Render)
            .Read(uav).Write(color, RenderGraphResourceAccess.RenderTarget)
            .SetHasSideEffects()
            .SetExecute((_, __) => executed.Add("Composite"));

        var r = graph.Compile();
        AssertTrue(r.IsValid, "带设备图应编译成功。");
        var compiledTransitions = r.Passes.SelectMany(p => p.Barriers)
            .Where(b => b.Kind == RenderGraphBarrierKind.Transition).ToList();
        AssertTrue(compiledTransitions.Count > 0, "应推导出状态转换。");
        AssertEqual(1, r.UavBarrierCount, "UavOut 应产生 1 条 UAV 执行依赖。");

        var cmd = new RecordingCommandList();
        graph.Execute(cmd);
        AssertEqual(compiledTransitions.Count, cmd.Transitions.Count,
            "Execute 下发的状态转换数应等于编译期推导。");
        AssertEqual(r.UavBarrierCount, cmd.UavBarriers.Count,
            "Execute 下发的 UAV 屏障数应等于编译期推导。");
        for (int i = 0; i < compiledTransitions.Count; i++)
        {
            AssertEqual(compiledTransitions[i].StateBefore, cmd.Transitions[i].Before,
                "第 " + i + " 条转换前态应一致。");
            AssertEqual(compiledTransitions[i].StateAfter, cmd.Transitions[i].After,
                "第 " + i + " 条转换后态应一致。");
            AssertTrue(cmd.Transitions[i].Resource != null, "转换应解析到真实 RHI 替身资源。");
        }
        AssertTrue(cmd.UavBarriers.All(x => x != null), "UAV 屏障应解析到真实 RHI 替身资源。");
        AssertTrue(dev.CreatedTextures.Count >= 3, "瞬态资源应经替身设备分配。");

        // 同一物理资源的状态链首尾相接：下一次转换的 before == 上一次的 after。
        foreach (var group in cmd.Transitions.GroupBy(t => t.Resource))
        {
            var seq = group.ToList();
            for (int i = 1; i < seq.Count; i++)
                AssertEqual(seq[i - 1].After, seq[i].Before,
                    group.Key.Name + " 的状态链应首尾相接。");
            // 帧末归还别名池会复位状态记账，与编译期 Common 初始假设一致。
            AssertEqual(RHIResourceState.Common, group.Key.CurrentState,
                group.Key.Name + " 归还别名池后状态应复位为 Common。");
        }
        AssertEqual("Depth,Compute,Composite", string.Join(",", executed),
            "Pass 应按编译拓扑顺序执行。");
        AssertTrue(r.Stats.BarrierCount == r.BarrierCount, "Stats 与结果字段应一致。");
    }

    /// <summary>Reset 重建后屏障序列完全确定可复现（顺序、状态、种类都不漂移）。</summary>
    public static void TestBarrierGenerationIsDeterministic()
    {
        var graph = WorldRenderGraphResourceBinder.BuildGraph(
            new WorldRenderContext { RenderWidth = 800, RenderHeight = 600 }).Graph;
        var a = graph.Compile();
        graph.Reset();
        var binder = WorldRenderGraphResourceBinder.Bind(graph,
            new WorldRenderContext { RenderWidth = 800, RenderHeight = 600 });
        foreach (var d in WorldRenderGraphResourceTable.Passes)
            binder.DeclarePassResources(graph.AddPass(d.Name, RenderGraphPassType.Render), d.Pass);
        var b = graph.Compile();
        AssertTrue(b.IsValid, "重建后应编译成功。");
        AssertEqual(a.BarrierCount, b.BarrierCount, "屏障总数应确定可复现。");
        AssertEqual(a.UavBarrierCount, b.UavBarrierCount, "UAV 屏障数应确定可复现。");
        var sa = string.Join("|", a.Passes.SelectMany(p => p.Barriers.Select(Desc)));
        var sb = string.Join("|", b.Passes.SelectMany(p => p.Barriers.Select(Desc)));
        AssertEqual(sa, sb, "屏障描述序列应逐字一致。");
        var da = string.Join("|", a.Passes.Select(p =>
            p.Pass.Name + "[" + string.Join(",", p.Dependencies.Select(x => x.Pass.Name)) + "]"));
        var db = string.Join("|", b.Passes.Select(p =>
            p.Pass.Name + "[" + string.Join(",", p.Dependencies.Select(x => x.Pass.Name)) + "]"));
        AssertEqual(da, db, "编译依赖图应确定可复现。");
    }
}
