// WorldRenderGraphResourcesTests.cs — RenderGraph Pass 真实资源读写声明深度回归
// 覆盖: 声明表自洽与规模 / 尺寸解析 / 句柄绑定与唯一性 / 逐 Pass 的 Read/Write 精确计数 /
//       副作用与未声明 Pass / 编译拓扑顺序 / 资源生命周期 FirstPass-LastPass /
//       瞬态与导入资源统计 / 无 Pass 被剔除 / 外部导入 / Reset 后重建确定性 /
//       非法输入守卫 / 诊断文本 / 管线诊断属性接线。
// 全部纯 CPU 确定性（RenderGraph 编译专用构造无需物理设备），不触碰 GPU。
using System;
using System.Collections.Generic;
using YamaEngine.Rendering;
using YamaEngine.RHI;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class WorldRenderGraphResourcesTests
{
    /// <summary>仅用于 ImportResource 的纯 CPU 纹理替身（不创建任何 GPU 资源）。</summary>
    private sealed class StubTexture : RHITexture
    {
        private RHIResourceState _state;
        public override RHIResourceState CurrentState { get => _state; set => _state = value; }
        public override string Name { get; set; } = "Stub";
        public override ulong AllocatedBytes => 0;
        public override void Dispose() { }
        public override RHITextureDesc? TextureDesc => new RHITextureDesc
        {
            Dimension = RHIResourceDimension.Texture2D,
            Format = RHIFormat.B8G8R8A8_UNorm_SRGB,
            Width = 800, Height = 600, DepthOrArraySize = 1,
            MipLevels = 1, SampleCount = 1
        };
    }

    private static WorldRenderContext Ctx(int w = 800, int h = 600)
        => new() { RenderWidth = w, RenderHeight = h, ScreenWidth = w, ScreenHeight = h };

    private static int PassIndex(RenderGraphCompilationResult result, string name)
    {
        foreach (var cp in result.Passes)
            if (cp.Pass.Name == name) return cp.SortIndex;
        return -1;
    }

    private static int ResourceIndex(string name)
    {
        var res = WorldRenderGraphResourceTable.Resources;
        for (int i = 0; i < res.Length; i++) if (res[i].Name == name) return i;
        return -1;
    }

    private static RenderGraphResourceLifetime? Lifetime(RenderGraphCompilationResult result, string name)
    {
        int idx = ResourceIndex(name);
        foreach (var l in result.Lifetimes)
            if (l.Handle.Index == idx) return l;
        return null;
    }

    // ══════════════════════════════════════════════════════════════
    //  1. 声明表
    // ══════════════════════════════════════════════════════════════

    /// <summary>声明表自洽，规模与逐条 Read/Write 计数精确。</summary>
    public static void TestResourceTableIsConsistent()
    {
        AssertTrue(WorldRenderGraphResourceTable.Validate(out string err), "声明表应自洽: " + err);
        AssertEqual("", err, "自洽时不应有错误信息。");
        var c = WorldRenderGraphResourceTable.Count();
        AssertEqual(13, c.Resources, "应声明 13 个资源。");
        AssertEqual(9, c.Passes, "应声明 9 个 Pass。");
        AssertEqual(18, c.Reads, "总读取声明应为 18 条。");
        AssertEqual(13, c.Writes, "总写入声明应为 13 条。");

        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var r in WorldRenderGraphResourceTable.Resources)
        {
            AssertTrue(names.Add(r.Name), "资源名不应重复。");
            AssertTrue(!string.IsNullOrEmpty(r.Name), "资源名不应为空。");
        }
        AssertTrue(names.Contains(WorldRenderGraphResourceTable.BackBuffer), "应声明后台缓冲。");
        AssertTrue(names.Contains(WorldRenderGraphResourceTable.ShadowAtlas), "应声明阴影图集。");
    }

    /// <summary>每条声明都能按 Pass 查到，别名与枚举值等价。</summary>
    public static void TestResourceTableFindPassAndAliases()
    {
        foreach (var d in WorldRenderGraphResourceTable.Passes)
        {
            var found = WorldRenderGraphResourceTable.Find(d.Pass);
            AssertTrue(found != null && ReferenceEquals(found, d), "每个声明都应可按 Pass 查回。");
        }
        AssertTrue(ReferenceEquals(WorldRenderGraphResourceTable.Find(RenderPass.ZPrepass),
                                   WorldRenderGraphResourceTable.Find(RenderPass.DepthPrePass)),
            "ZPrepass 与 DepthPrePass 应命中同一声明。");
        AssertTrue(WorldRenderGraphResourceTable.Find(RenderPass.DebugOverlayPass) == null,
            "表中没有的 Pass 应返回 null。");
        var ui = WorldRenderGraphResourceTable.Find(RenderPass.UI)!;
        AssertTrue(ui.HasSideEffects, "UI pass 应标记为副作用。");
        AssertEqual(1, ui.Reads.Length, "UI 应读取 1 个资源。");
        AssertEqual(1, ui.Writes.Length, "UI 应写入 1 个资源。");
        AssertEqual(WorldRenderGraphResourceTable.SceneColorLdr, ui.Reads[0].Resource,
            "UI 应读取 SceneColor_LDR。");
    }

    /// <summary>尺寸策略：固定尺寸、全分辨率、半分辨率与最小 1 的守卫。</summary>
    public static void TestResourceSlotSizeResolution()
    {
        var shadow = WorldRenderGraphResourceTable.Resources[ResourceIndex(WorldRenderGraphResourceTable.ShadowAtlas)];
        AssertTrue(shadow.FixedSize, "阴影图集应为固定尺寸。");
        var s = shadow.ResolveSize(800, 600);
        AssertEqual(2048, s.Width, "阴影图集宽应为 2048。");
        AssertEqual(2048, s.Height, "阴影图集高应为 2048。");

        var albedo = WorldRenderGraphResourceTable.Resources[ResourceIndex(WorldRenderGraphResourceTable.GeometryBufferAlbedo)];
        var a = albedo.ResolveSize(800, 600);
        AssertEqual(800, a.Width, "全分辨率资源宽应等于渲染宽度。");
        AssertEqual(600, a.Height, "全分辨率资源高应等于渲染高度。");
        var desc = albedo.ToDesc(800, 600);
        AssertEqual(RHIFormat.R16G16B16A16_Float, desc.Format, "资源描述格式应来自规格。");
        AssertEqual(800, desc.Width, "资源描述宽应解析正确。");
        AssertTrue(desc.Flags.HasFlag(RenderGraphResourceFlags.RenderTarget), "G-Buffer 应可作 RTV。");

        var half = new RenderGraphResourceSlot
        { Name = "Half", Format = RHIFormat.R16G16B16A16_Float, ScaleNumerator = 1, ScaleDenominator = 2 };
        var h = half.ResolveSize(801, 601);
        AssertEqual(400, h.Width, "半分辨率宽应向下取整。");
        AssertEqual(300, h.Height, "半分辨率高应向下取整。");
        AssertEqual(1, half.ResolveSize(1, 1).Width, "极小分辨率应保底为 1。");
    }

    // ══════════════════════════════════════════════════════════════
    //  2. 绑定与逐 Pass 声明
    // ══════════════════════════════════════════════════════════════

    /// <summary>Bind 真实创建 13 个有效且互不相同的句柄。</summary>
    public static void TestBindCreatesRealHandles()
    {
        var graph = new RenderGraph("BindTest");
        var binder = WorldRenderGraphResourceBinder.Bind(graph, Ctx());
        AssertEqual(13, graph.ResourceCount, "图中应有 13 个资源描述。");
        AssertEqual(13, binder.Handles.Count, "Binder 应有 13 个句柄。");
        AssertEqual(13, binder.Stats.CreatedResources, "应登记 13 个创建资源。");
        AssertEqual(0, binder.Stats.ImportedResources, "无外部纹理时不应登记导入。");
        AssertEqual(800, binder.Stats.RenderWidth, "应登记渲染宽度。");
        AssertEqual(600, binder.Stats.RenderHeight, "应登记渲染高度。");
        var seen = new HashSet<long>();
        foreach (var kv in binder.Handles)
        {
            AssertTrue(kv.Value.IsValid, kv.Key + " 句柄应有效。");
            long key = ((long)kv.Value.Index << 32) | (uint)kv.Value.Version;
            AssertTrue(seen.Add(key), "句柄 (Index,Version) 应互不相同。");
        }
        AssertTrue(binder.Stats.Describe().Contains("resources=13"), "诊断文本应含资源数。");
    }

    /// <summary>逐 Pass 真实声明的 Read/Write 数量与表一致，副作用只出现在 UI。</summary>
    public static void TestDeclarePassResourcesExactCounts()
    {
        var graph = new RenderGraph("DeclareTest");
        var binder = WorldRenderGraphResourceBinder.Bind(graph, Ctx());
        int totalReads = 0, totalWrites = 0;
        foreach (var d in WorldRenderGraphResourceTable.Passes)
        {
            var p = graph.AddPass(d.Name, RenderGraphPassType.Render);
            var (reads, writes) = binder.DeclarePassResources(p, d.Pass);
            AssertEqual(d.Reads.Length, reads, d.Name + " 读取声明数应一致。");
            AssertEqual(d.Writes.Length, writes, d.Name + " 写入声明数应一致。");
            totalReads += reads; totalWrites += writes;
        }
        AssertEqual(18, totalReads, "累计真实读取声明数应为 18。");
        AssertEqual(13, totalWrites, "累计真实写入声明数应为 13。");
        AssertEqual(9, binder.Stats.DeclaredPasses, "应登记 9 个 Pass。");
        AssertEqual(18, binder.Stats.DeclaredReads, "诊断应登记 18 条读取。");
        AssertEqual(13, binder.Stats.DeclaredWrites, "诊断应登记 13 条写入。");
        AssertEqual(1, binder.Stats.SideEffectPasses, "只应有 1 个副作用 Pass。");
        AssertEqual(0, binder.Stats.SkippedUnresolved, "不应有未解析的资源句柄。");
    }

    /// <summary>未声明的 Pass 返回 (0,0)，不伪造依赖；空值显式守卫。</summary>
    public static void TestDeclarePassResourcesUnknownPassAndGuards()
    {
        var graph = new RenderGraph("UnknownTest");
        var binder = WorldRenderGraphResourceBinder.Bind(graph, Ctx());
        var p = graph.AddPass("Debug", RenderGraphPassType.Render);
        var r = binder.DeclarePassResources(p, RenderPass.DebugOverlayPass);
        AssertEqual(0, r.Reads, "未声明 Pass 不应有读取。");
        AssertEqual(0, r.Writes, "未声明 Pass 不应有写入。");
        AssertEqual(0, binder.Stats.DeclaredPasses, "未声明的 Pass 不应登记为已声明。");

        bool nullPass = false, nullGraph = false, nullCtx = false;
        try { binder.DeclarePassResources(null!, RenderPass.UI); }
        catch (ArgumentNullException) { nullPass = true; }
        try { WorldRenderGraphResourceBinder.Bind(null!, Ctx()); }
        catch (ArgumentNullException) { nullGraph = true; }
        try { WorldRenderGraphResourceBinder.Bind(graph, null!); }
        catch (ArgumentNullException) { nullCtx = true; }
        AssertTrue(nullPass && nullGraph && nullCtx, "空参数应显式抛异常。");
    }

    // ══════════════════════════════════════════════════════════════
    //  3. 编译拓扑与生命周期
    // ══════════════════════════════════════════════════════════════

    /// <summary>整图编译成功：9 Pass 全保留、13 生命周期、内存估计为正。</summary>
    public static void TestBuildGraphCompilesWithRealDependencies()
    {
        var (graph, binder) = WorldRenderGraphResourceBinder.BuildGraph(Ctx());
        AssertEqual(9, graph.PassCount, "应注册 9 个 Pass。");
        AssertEqual(13, graph.ResourceCount, "应创建 13 个资源。");
        var result = graph.Compile();
        AssertTrue(result.Success, "编译应成功。");
        AssertTrue(result.IsValid, "编译结果应有效。");
        AssertEqual(0, result.Errors.Count, "不应有编译错误。");
        AssertEqual(9, result.Passes.Count, "9 个 Pass 都不应被剔除。");
        AssertEqual(13, result.Lifetimes.Count, "13 个资源都应有生命周期。");
        AssertTrue(result.EstimatedMemoryBytes > 0, "瞬态资源内存估计应为正。");
        AssertEqual(12, result.Stats.TransientResourceCount, "应有 12 个瞬态资源。");
        AssertEqual(1, result.Stats.ImportedResourceCount, "应有 1 个导入标记资源（BackBuffer）。");
        AssertEqual(9, binder.Stats.DeclaredPasses, "Binder 应登记 9 个 Pass。");

        // 编译专用图不可执行，这是明确的契约而非缺陷。
        bool threw = false;
        try { graph.Execute(null!); }
        catch (InvalidOperationException) { threw = true; }
        AssertTrue(threw, "无设备图调用 Execute 应显式抛异常。");
    }

    /// <summary>真实资源依赖驱动拓扑排序，不再是注册顺序的退化结果。</summary>
    public static void TestCompiledTopologyFollowsResourceDependencies()
    {
        var (graph, _) = WorldRenderGraphResourceBinder.BuildGraph(Ctx());
        var r = graph.Compile();
        int z = PassIndex(r, "ZPrepass");
        int shadow = PassIndex(r, "ShadowMap");
        int gbuffer = PassIndex(r, "GeometryBuffer");
        int ssao = PassIndex(r, "SSAO");
        int light = PassIndex(r, "LightResolve");
        int forward = PassIndex(r, "ForwardPass");
        int trans = PassIndex(r, "Translucency");
        int post = PassIndex(r, "PostProcess");
        int ui = PassIndex(r, "UI");
        foreach (int v in new[] { z, shadow, gbuffer, ssao, light, forward, trans, post, ui })
            AssertTrue(v >= 0, "所有 Pass 都应出现在编译结果里。");
        AssertTrue(z < shadow, "ZPrepass 应在 ShadowMap 之前（DepthBuffer_ZPre 写后读）。");
        AssertTrue(z < gbuffer, "ZPrepass 应在 GeometryBuffer 之前。");
        AssertTrue(gbuffer < ssao, "GeometryBuffer 应在 SSAO 之前（Normal/Depth）。");
        AssertTrue(shadow < light, "ShadowMap 应在 LightResolve 之前（ShadowAtlas）。");
        AssertTrue(ssao < light, "SSAO 应在 LightResolve 之前（SSAO_Output）。");
        AssertTrue(light < forward, "LightResolve 应在 ForwardPass 之前（Lighting_Output）。");
        AssertTrue(forward < trans, "ForwardPass 应在 Translucency 之前（SceneColor_HDR）。");
        AssertTrue(trans < post, "Translucency 应在 PostProcess 之前。");
        AssertTrue(post < ui, "PostProcess 应在 UI 之前（SceneColor_LDR）。");
        AssertTrue(ui == 8, "UI 应为最后一站。");
    }

    /// <summary>资源生命周期 FirstPass/LastPass 由真实读/写声明推导。</summary>
    public static void TestCompiledResourceLifetimes()
    {
        var (graph, _) = WorldRenderGraphResourceBinder.BuildGraph(Ctx());
        var r = graph.Compile();
        var zpre = Lifetime(r, WorldRenderGraphResourceTable.DepthBufferZPre);
        AssertTrue(zpre != null, "DepthBuffer_ZPre 应有生命周期。");
        AssertEqual(PassIndex(r, "ZPrepass"), zpre!.FirstPass, "ZPre 的首个使用 Pass 应是 ZPrepass。");
        AssertTrue(zpre.LastPass >= PassIndex(r, "GeometryBuffer"), "ZPre 应被 GeometryBuffer 读取。");

        var shadow = Lifetime(r, WorldRenderGraphResourceTable.ShadowAtlas);
        AssertEqual(PassIndex(r, "ShadowMap"), shadow!.FirstPass, "ShadowAtlas 首用应是 ShadowMap。");
        AssertEqual(PassIndex(r, "LightResolve"), shadow.LastPass, "ShadowAtlas 末用应是 LightResolve。");

        var ldr = Lifetime(r, WorldRenderGraphResourceTable.SceneColorLdr);
        AssertEqual(PassIndex(r, "PostProcess"), ldr!.FirstPass, "SceneColor_LDR 首用应是 PostProcess。");
        AssertEqual(PassIndex(r, "UI"), ldr.LastPass, "SceneColor_LDR 末用应是 UI。");

        var back = Lifetime(r, WorldRenderGraphResourceTable.BackBuffer);
        AssertTrue(back!.IsImported, "BackBuffer 生命周期应标记为导入。");
        AssertEqual(PassIndex(r, "UI"), back.LastPass, "BackBuffer 末用应是 UI。");

        var normal = Lifetime(r, WorldRenderGraphResourceTable.GeometryBufferNormal);
        AssertEqual(PassIndex(r, "GeometryBuffer"), normal!.FirstPass, "Normal 首用应是 GeometryBuffer。");
        AssertEqual(PassIndex(r, "LightResolve"), normal.LastPass, "Normal 末用应是 LightResolve。");
    }

    /// <summary>声明了真实 Read 的 Pass，其被读资源一定落在对应生命周期区间内。</summary>
    public static void TestEveryDeclaredReadFallsInsideLifetime()
    {
        var (graph, _) = WorldRenderGraphResourceBinder.BuildGraph(Ctx());
        var r = graph.Compile();
        foreach (var d in WorldRenderGraphResourceTable.Passes)
        {
            int pi = PassIndex(r, d.Name);
            foreach (var a in d.Reads)
            {
                var l = Lifetime(r, a.Resource);
                AssertTrue(l != null, a.Resource + " 应有生命周期。");
                AssertTrue(pi >= l!.FirstPass && pi <= l.LastPass,
                    d.Name + " 对 " + a.Resource + " 的读取应落在其生命周期区间内。");
            }
            foreach (var a in d.Writes)
            {
                var l = Lifetime(r, a.Resource);
                AssertTrue(pi >= l!.FirstPass && pi <= l.LastPass,
                    d.Name + " 对 " + a.Resource + " 的写入应落在其生命周期区间内。");
            }
        }
    }

    // ══════════════════════════════════════════════════════════════
    //  4. 导入 / 重建 / 接线
    // ══════════════════════════════════════════════════════════════

    /// <summary>提供外部纹理时走 ImportResource，句柄与规格一致且登记导入数。</summary>
    public static void TestExternalTextureImport()
    {
        var graph = new RenderGraph("ImportTest");
        var external = new Dictionary<string, RHITexture>
        { { WorldRenderGraphResourceTable.BackBuffer, new StubTexture() } };
        var binder = WorldRenderGraphResourceBinder.Bind(graph, Ctx(), external);
        AssertEqual(1, binder.Stats.ImportedResources, "应登记 1 个外部导入。");
        AssertEqual(12, binder.Stats.CreatedResources, "其余 12 个仍由 RenderGraph 创建。");
        AssertEqual(13, graph.ResourceCount, "资源总数仍为 13。");
        var handle = binder.Handles[WorldRenderGraphResourceTable.BackBuffer];
        AssertTrue(handle.IsValid, "导入句柄应有效。");
        var (g2, b2) = WorldRenderGraphResourceBinder.BuildGraph(Ctx(), "ImportGraph", external);
        var res = g2.Compile();
        AssertTrue(res.IsValid, "含导入资源的图应能编译。");
        AssertEqual(9, res.Passes.Count, "导入不应导致 Pass 被剔除。");
        AssertEqual(1, b2.Stats.ImportedResources, "BuildGraph 也应登记导入。");
    }

    /// <summary>Reset 后按同一上下文重建，句柄 (Index,Version) 完全确定可复现。</summary>
    public static void TestResetAndRebindIsDeterministic()
    {
        var graph = new RenderGraph("ResetTest");
        var a = WorldRenderGraphResourceBinder.Bind(graph, Ctx());
        var snapshot = new Dictionary<string, (int, int)>();
        foreach (var kv in a.Handles) snapshot[kv.Key] = (kv.Value.Index, kv.Value.Version);
        graph.Reset();
        AssertEqual(0, graph.ResourceCount, "Reset 应清空资源声明。");
        var b = WorldRenderGraphResourceBinder.Bind(graph, Ctx());
        AssertEqual(snapshot.Count, b.Handles.Count, "重建后句柄数应一致。");
        foreach (var kv in b.Handles)
        {
            var expected = snapshot[kv.Key];
            AssertEqual(expected.Item1, kv.Value.Index, kv.Key + " 句柄 Index 应确定可复现。");
            AssertEqual(expected.Item2, kv.Value.Version, kv.Key + " 句柄 Version 应确定可复现。");
        }
        var res = WorldRenderGraphResourceBinder.BuildGraph(Ctx()).Graph.Compile();
        AssertTrue(res.IsValid, "重建后的图仍应能编译。");
    }

    /// <summary>不同分辨率只改变资源尺寸，不改变声明规模与编译有效性。</summary>
    public static void TestResolutionAffectsSizesOnly()
    {
        foreach (var (w, h) in new[] { (320, 200), (1920, 1080), (3840, 2160) })
        {
            var (graph, binder) = WorldRenderGraphResourceBinder.BuildGraph(Ctx(w, h));
            var res = graph.Compile();
            AssertTrue(res.IsValid, w + "x" + h + " 应能编译。");
            AssertEqual(13, res.Lifetimes.Count, "生命周期数不应随分辨率变化。");
            AssertEqual(w, binder.Stats.RenderWidth, "应登记真实渲染宽度。");
            AssertEqual(h, binder.Stats.RenderHeight, "应登记真实渲染高度。");
        }
        var small = WorldRenderGraphResourceBinder.BuildGraph(Ctx(320, 200)).Graph.Compile();
        var large = WorldRenderGraphResourceBinder.BuildGraph(Ctx(3840, 2160)).Graph.Compile();
        AssertTrue(large.EstimatedMemoryBytes > small.EstimatedMemoryBytes,
            "更大分辨率应带来更大的瞬态资源内存估计。");
    }

    /// <summary>管线暴露本帧绑定诊断，未走 RenderGraph 路径时为 null。</summary>
    public static void TestPipelineExposesBindingDiagnostics()
    {
        var pipeline = new WorldRenderPipeline(null!);
        AssertTrue(pipeline.RenderGraphResourceBindDiagnostics == null,
            "未执行 RenderGraph 路径时诊断应为 null。");
        AssertTrue(pipeline.AttachedGraph == null, "初始不应挂接渲染图。");
        var graph = new RenderGraph("AttachTest");
        pipeline.AttachToRenderGraph(graph);
        AssertTrue(ReferenceEquals(pipeline.AttachedGraph, graph), "应可挂接渲染图。");
    }
}
