// WorldRenderGraphResourcesTests.cs — RenderGraph Pass 真实资源读写声明深度回归
// 覆盖: 声明表自洽与规模 / 尺寸解析 / 句柄绑定与唯一性 / 逐 Pass 的 Read/Write 精确计数 /
//       副作用与未声明 Pass / 编译拓扑顺序 / 资源生命周期 FirstPass-LastPass /
//       瞬态与导入资源统计 / 无 Pass 被剔除 / 外部导入 / Reset 后重建确定性 /
//       非法输入守卫 / 诊断文本 / 管线诊断属性接线。
// 全部纯 CPU 确定性（RenderGraph 编译专用构造无需物理设备），不触碰 GPU。
using System;
using System.Collections.Generic;
using System.Reflection;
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
        AssertEqual(14, c.Resources, "应声明 14 个资源。");
        AssertEqual(9, c.Passes, "应声明 9 个 Pass。");
        AssertEqual(19, c.Reads, "总读取声明应为 19 条。");
        AssertEqual(15, c.Writes, "总写入声明应为 15 条。");

        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var r in WorldRenderGraphResourceTable.Resources)
        {
            AssertTrue(names.Add(r.Name), "资源名不应重复。");
            AssertTrue(!string.IsNullOrEmpty(r.Name), "资源名不应为空。");
        }
        // 终局收敛：两个图侧逻辑资源退场，声明表与布局表 14 张纹理逐名一致。
        AssertTrue(!names.Contains(WorldRenderGraphResourceTable.BackBuffer),
            "BackBuffer 由 RenderGraph.SetBackBuffer 独立导入，不应在声明表虚构。");
        AssertTrue(!names.Contains(WorldRenderGraphResourceTable.ShadowAtlas),
            "ShadowAtlas 由 CSM 渲染器自身承载，不应在声明表虚构。");
        var layoutNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (var t in WorldPipelineResourceLayout.Textures) layoutNames.Add(t.Name);
        AssertEqual(layoutNames.Count, names.Count, "声明表资源数应与布局表一致。");
        AssertTrue(names.SetEquals(layoutNames), "声明表与布局表的资源名集合应完全一致。");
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
        AssertEqual(WorldRenderGraphResourceTable.TranslucencyOutput, ui.Reads[0].Resource,
            "UI 应读取命令侧真实 SRV Translucency_Output。");
        AssertEqual(WorldRenderGraphResourceTable.SceneColorLdr, ui.Writes[0].Resource,
            "UI 应写入命令侧真实 RTV SceneColor_LDR。");
    }

    /// <summary>尺寸策略：固定尺寸、全分辨率、半分辨率与最小 1 的守卫。</summary>
    public static void TestResourceSlotSizeResolution()
    {
        // 固定尺寸守卫：两个图侧逻辑资源退场后，声明表已无固定尺寸槽，
        // 这里用临时槽直接验证 ResolveSize / ToDesc 的固定尺寸策略本身。
        var fixedSlot = new RenderGraphResourceSlot
        {
            Name = "FixedGuard", Format = RHIFormat.D32_Float,
            FixedSize = true, FixedWidth = 2048, FixedHeight = 2048
        };
        AssertTrue(fixedSlot.FixedSize, "固定尺寸槽应标记为 FixedSize。");
        var s = fixedSlot.ResolveSize(800, 600);
        AssertEqual(2048, s.Width, "固定尺寸槽宽应为 2048。");
        AssertEqual(2048, s.Height, "固定尺寸槽高应为 2048。");
        AssertEqual(2048, fixedSlot.ToDesc(320, 200).Width,
            "固定尺寸 ToDesc 不应随渲染分辨率变化。");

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

    /// <summary>Bind 真实创建 14 个有效且互不相同的句柄。</summary>
    public static void TestBindCreatesRealHandles()
    {
        var graph = new RenderGraph("BindTest");
        var binder = WorldRenderGraphResourceBinder.Bind(graph, Ctx());
        AssertEqual(14, graph.ResourceCount, "图中应有 14 个资源描述。");
        AssertEqual(14, binder.Handles.Count, "Binder 应有 14 个句柄。");
        AssertEqual(14, binder.Stats.CreatedResources, "应登记 14 个创建资源。");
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
        AssertTrue(binder.Stats.Describe().Contains("resources=14"), "诊断文本应含资源数。");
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
        AssertEqual(19, totalReads, "累计真实读取声明数应为 19。");
        AssertEqual(15, totalWrites, "累计真实写入声明数应为 15。");
        AssertEqual(9, binder.Stats.DeclaredPasses, "应登记 9 个 Pass。");
        AssertEqual(19, binder.Stats.DeclaredReads, "诊断应登记 19 条读取。");
        AssertEqual(15, binder.Stats.DeclaredWrites, "诊断应登记 15 条写入。");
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

    /// <summary>整图编译成功：9 Pass 全保留、14 生命周期、内存估计为正。</summary>
    public static void TestBuildGraphCompilesWithRealDependencies()
    {
        var (graph, binder) = WorldRenderGraphResourceBinder.BuildGraph(Ctx());
        AssertEqual(9, graph.PassCount, "应注册 9 个 Pass。");
        AssertEqual(14, graph.ResourceCount, "应创建 14 个资源。");
        var result = graph.Compile();
        AssertTrue(result.Success, "编译应成功。");
        AssertTrue(result.IsValid, "编译结果应有效。");
        AssertEqual(0, result.Errors.Count, "不应有编译错误。");
        AssertEqual(9, result.Passes.Count, "9 个 Pass 都不应被剔除。");
        AssertEqual(14, result.Lifetimes.Count, "14 个资源都应有生命周期。");
        AssertTrue(result.EstimatedMemoryBytes > 0, "瞬态资源内存估计应为正。");
        AssertEqual(14, result.Stats.TransientResourceCount, "应有 14 个瞬态资源。");
        AssertEqual(0, result.Stats.ImportedResourceCount, "两个图侧导入资源退场后不应有导入标记资源。");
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
        AssertTrue(shadow < light, "ShadowMap 应在 LightResolve 之前（ZPre 深度复用链）。");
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

        AssertTrue(Lifetime(r, WorldRenderGraphResourceTable.ShadowAtlas) == null,
            "ShadowAtlas 退场后不应有生命周期。");
        var depth = Lifetime(r, WorldRenderGraphResourceTable.DepthBuffer);
        AssertTrue(depth != null, "主深度应有生命周期。");
        AssertEqual(PassIndex(r, "GeometryBuffer"), depth!.FirstPass,
            "主深度首用应是 GeometryBuffer。");
        AssertTrue(depth.LastPass >= PassIndex(r, "LightResolve"),
            "主深度应被延迟光照以 SRV 读取。");

        var ldr = Lifetime(r, WorldRenderGraphResourceTable.SceneColorLdr);
        AssertEqual(PassIndex(r, "PostProcess"), ldr!.FirstPass, "SceneColor_LDR 首用应是 PostProcess。");
        AssertEqual(PassIndex(r, "UI"), ldr.LastPass, "SceneColor_LDR 末用应是 UI。");

        AssertTrue(Lifetime(r, WorldRenderGraphResourceTable.BackBuffer) == null,
            "BackBuffer 退场后不应有生命周期。");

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
        // 终局声明表 14 张纹理与布局表逐名一致，任一真实资源都可作为外部导入目标；
        // BackBuffer 由 RenderGraph.SetBackBuffer 独立导入，不走声明表 Binder。
        var external = new Dictionary<string, RHITexture>
        { { WorldRenderGraphResourceTable.SceneColorLdr, new StubTexture() } };
        var binder = WorldRenderGraphResourceBinder.Bind(graph, Ctx(), external);
        AssertEqual(1, binder.Stats.ImportedResources, "应登记 1 个外部导入。");
        AssertEqual(13, binder.Stats.CreatedResources, "其余 13 个仍由 RenderGraph 创建。");
        AssertEqual(14, graph.ResourceCount, "资源总数仍为 14。");
        var handle = binder.Handles[WorldRenderGraphResourceTable.SceneColorLdr];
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
            AssertEqual(14, res.Lifetimes.Count, "生命周期数不应随分辨率变化。");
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

    // ══════════════════════════════════════════════════════════════
    //  4. compute UAV 写声明收敛（原契约里 2 条 AccessMismatch）
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// 两个 compute Pass 的输出声明为 ShaderWrite，其余图形写入不受影响，
    /// 且对应资源规格真实允许 UAV（AllocateTransientResources 会分配 UAV 纹理）。
    /// </summary>
    public static void TestComputeUavWriteDeclarations()
    {
        var c = WorldRenderGraphResourceTable.Count();
        AssertEqual(19, c.Reads, "总读取声明数应含 5 处 DSV 深度测试读。");
        AssertEqual(15, c.Writes, "总写入声明数应含 5 处 DSV 写。");

        var ssao = WorldRenderGraphResourceTable.Find(RenderPass.SSAO)!;
        AssertEqual(1, ssao.Writes.Length, "SSAO 应写 1 个资源。");
        AssertEqual(WorldRenderGraphResourceTable.SsaoOutput, ssao.Writes[0].Resource,
            "SSAO 应写 SSAO_Output。");
        AssertEqual(RenderGraphResourceAccess.ShaderWrite, ssao.Writes[0].Access,
            "SSAO 的 compute UAV 写必须是 ShaderWrite，而非默认 RenderTarget。");

        var light = WorldRenderGraphResourceTable.Find(RenderPass.LightResolve)!;
        AssertEqual(1, light.Writes.Length, "LightResolve 应写 1 个资源。");
        AssertEqual(WorldRenderGraphResourceTable.LightingOutput, light.Writes[0].Resource,
            "LightResolve 应写 Lighting_Output。");
        AssertEqual(RenderGraphResourceAccess.ShaderWrite, light.Writes[0].Access,
            "LightResolve 的 compute UAV 写必须是 ShaderWrite。");

        // 防止"一刀切"把图形 Pass 的 RTV/DSV 写也改成 UAV 写。
        int shaderWrites = 0, renderTargetWrites = 0, depthWrites = 0;
        foreach (var d in WorldRenderGraphResourceTable.Passes)
            foreach (var w in d.Writes)
            {
                if (w.Access == RenderGraphResourceAccess.ShaderWrite) shaderWrites++;
                else if (w.Access == RenderGraphResourceAccess.RenderTarget) renderTargetWrites++;
                else if (w.Access == RenderGraphResourceAccess.DepthStencilWrite) depthWrites++;
            }
        AssertEqual(2, shaderWrites, "恰好 2 个 compute UAV 写。");
        AssertEqual(8, renderTargetWrites, "8 个图形 RTV 写应保持。");
        AssertEqual(5, depthWrites, "5 个 DSV 深度写应含双角色补登记。");
        AssertEqual(15, shaderWrites + renderTargetWrites + depthWrites,
            "三类写入之和应等于总写入声明数。");

        // 只有这两个输出资源允许 UAV，其余 12 个仍是 RTV/SRV/DSV 口径。
        int uavResources = 0;
        foreach (var r in WorldRenderGraphResourceTable.Resources)
        {
            bool uav = r.Flags.HasFlag(RenderGraphResourceFlags.UnorderedAccess);
            if (uav) uavResources++;
            bool expected = r.Name == WorldRenderGraphResourceTable.SsaoOutput ||
                            r.Name == WorldRenderGraphResourceTable.LightingOutput;
            AssertEqual(expected, uav, r.Name + " 的 UAV 标志应精确对应 compute 输出。");
            if (expected)
            {
                AssertTrue(r.Flags.HasFlag(RenderGraphResourceFlags.ShaderResource),
                    r.Name + " 后续仍需作为 SRV 读取。");
                AssertTrue(r.Flags.HasFlag(RenderGraphResourceFlags.RenderTarget),
                    r.Name + " 仍保留 RTV 兼容性。");
            }
        }
        AssertEqual(2, uavResources, "应恰好有 2 个允许 UAV 的图资源。");
    }

    /// <summary>
    /// 真实核对 RenderGraph 的 access→RHI 状态映射：ShaderWrite 必须落到
    /// UnorderedAccess（命令侧 TransitionTo 的状态），RenderTarget 仍落 RenderTarget。
    /// 用反射调用私有静态映射，避免为验证而伪造设备或 GPU 执行。
    /// </summary>
    public static void TestUavAccessMapsToUnorderedAccessState()
    {
        var m = typeof(RenderGraph).GetMethod("AccessToState",
            BindingFlags.NonPublic | BindingFlags.Static);
        AssertTrue(m != null, "应能定位 RenderGraph 的 access→状态映射。");
        AssertEqual(RHIResourceState.UnorderedAccess,
            (RHIResourceState)m!.Invoke(null, new object[] { RenderGraphResourceAccess.ShaderWrite })!,
            "ShaderWrite 必须映射到 UnorderedAccess，屏障才与命令侧一致。");
        AssertEqual(RHIResourceState.RenderTarget,
            (RHIResourceState)m.Invoke(null, new object[] { RenderGraphResourceAccess.RenderTarget })!,
            "图形 RTV 写仍应映射到 RenderTarget。");
        AssertEqual(RHIResourceState.DepthWrite,
            (RHIResourceState)m.Invoke(null, new object[] { RenderGraphResourceAccess.DepthStencilWrite })!,
            "深度写映射不应被收敛改动影响。");

        // 声明表里两个 ShaderWrite 经映射后正是命令侧 TransitionTo 的目标状态。
        foreach (var pass in new[] { RenderPass.SSAO, RenderPass.LightResolve })
        {
            var d = WorldRenderGraphResourceTable.Find(pass)!;
            AssertEqual(RHIResourceState.UnorderedAccess,
                (RHIResourceState)m.Invoke(null, new object[] { d.Writes[0].Access })!,
                d.Name + " 的写入屏障状态应为 UnorderedAccess。");
        }
    }

    /// <summary>收敛后运行时审计不再产生 AccessMismatch，契约与基线仍需完全匹配。</summary>
    public static void TestUavConvergenceReflectedInConsistencyAudit()
    {
        var r = WorldPassConsistencyAuditor.Audit();
        AssertTrue(r.IsConsistent, "收敛后审计仍应一致。");
        AssertEqual(0, r.GetCount(WorldPassConsistencyCategory.AccessMismatch),
            "不应再有 UAV 访问类型差异。");
        AssertEqual(0, r.Divergences.Count, "五轮收敛后总差异应为 0 条。");
        AssertEqual(0, r.ContractCount, "契约应同步清空为 0 条。");
        AssertEqual(0, r.StaleContractEntries.Count, "不应有陈旧条目。");
        AssertEqual(0, r.UndeclaredDivergences.Count, "不应有未登记差异。");
        AssertEqual(0, r.GetCountByPass("SSAO"), "SSAO 深度输入收敛后应为 0 条差异。");
        AssertEqual(0, r.GetCountByPass("Deferred Lighting"), "延迟光照 3 条差异应已全部收敛。");
        AssertEqual(0, r.GetCountByPass("Post Process"), "后处理 5 条差异应已全部收敛。");
        AssertTrue(r.Describe().Contains("byCat=[0,0,0,0,0]", StringComparison.Ordinal),
            "诊断文本应显示零差异终局的类别分布。");
        AssertTrue(r.Describe().Contains("consistent=True", StringComparison.Ordinal),
            "诊断文本应显示一致。");
    }

    // ══════════════════════════════════════════════════════════════
    //  5. SSAO 深度输入口径收敛（原契约里 2 条读集合差异）
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// 图声明的 SSAO 深度输入必须逐字等于命令侧绑定表的首个 SRV，且该资源
    /// 在布局表/图声明表里都是 D32_Float 的 ZPre 深度、可作 SRV；
    /// 主深度 DepthBuffer 不再被 SSAO 声明读取。
    /// </summary>
    public static void TestSsaoDepthInputMatchesCommandBinding()
    {
        var decl = WorldRenderGraphResourceTable.Find(RenderPass.SSAO)!;
        var bind = WorldPassBindingTable.Find(RenderPass.SSAO)!;
        AssertEqual(2, decl.Reads.Length, "SSAO 应读 2 个资源。");
        AssertEqual(bind.SrvNames[0], decl.Reads[0].Resource,
            "图声明的深度输入应与命令侧首个 SRV 完全一致。");
        AssertEqual(WorldRenderGraphResourceTable.DepthBufferZPre, decl.Reads[0].Resource,
            "SSAO 应读 ZPre 深度。");
        AssertEqual(RenderGraphResourceAccess.ShaderRead, decl.Reads[0].Access,
            "compute SRV 读取应为 ShaderRead（AccessToState→ShaderResource）。");
        AssertEqual("GeometryBuffer_Normal", decl.Reads[1].Resource,
            "法线输入不应被收敛改动影响。");

        // 资源规格在两张表里都是 D32_Float 且允许 ShaderResource。
        var graphSlot = Array.Find(WorldRenderGraphResourceTable.Resources,
            r => r.Name == WorldRenderGraphResourceTable.DepthBufferZPre)!;
        var layoutSlot = Array.Find(WorldPipelineResourceLayout.Textures,
            r => r.Name == WorldRenderGraphResourceTable.DepthBufferZPre)!;
        AssertEqual(RHIFormat.D32_Float, graphSlot.Format, "图声明 ZPre 应为 D32_Float。");
        AssertEqual(RHIFormat.D32_Float, layoutSlot.Format, "布局表 ZPre 应为 D32_Float。");
        AssertEqual(layoutSlot.Format, graphSlot.Format, "两表格式应一致。");
        AssertTrue(graphSlot.Flags.HasFlag(RenderGraphResourceFlags.ShaderResource),
            "ZPre 深度应可作 SRV 采样。");
        AssertEqual(WorldPipelineTextureUsage.DepthStencil, layoutSlot.Usage,
            "布局表里 ZPre 应是深度/模板用途。");

        // 主深度不再出现在 SSAO 声明里；总读取数与其他 Pass 不受影响。
        foreach (var a in decl.Reads)
            AssertTrue(a.Resource != WorldRenderGraphResourceTable.DepthBuffer,
                "SSAO 不应再声明读取主深度。");
        AssertEqual(19, WorldRenderGraphResourceTable.Count().Reads,
            "终局收敛后总读取应为 19 条。");
        AssertEqual("DepthBuffer_ZPre", WorldPassBindingTable.Find(RenderPass.SSAO)!.SrvNames[0],
            "命令侧绑定未改动，作为收敛基准。");
    }

    /// <summary>
    /// 收敛后编译拓扑与生命周期不退化：ZPrepass 仍在 SSAO 之前，
    /// ZPre 深度的生命周期真实覆盖到 SSAO，9 Pass / 14 资源不变。
    /// </summary>
    public static void TestSsaoDepthConvergenceKeepsTopologyAndLifetime()
    {
        var (graph, binder) = WorldRenderGraphResourceBinder.BuildGraph(Ctx());
        var res = graph.Compile();
        AssertTrue(res.IsValid && res.Success, "收敛后仍应编译成功。");
        AssertEqual(9, res.Passes.Count, "9 个 Pass 都不应被剔除。");
        AssertEqual(14, res.Lifetimes.Count, "终局收敛后应为 14 个生命周期。");
        AssertEqual(0, binder.Stats.SkippedUnresolved, "不应有未解析句柄。");
        AssertTrue(PassIndex(res, "ZPrepass") < PassIndex(res, "SSAO"),
            "ZPre 深度的写者仍应在 SSAO 之前。");
        AssertTrue(PassIndex(res, "GeometryBuffer") < PassIndex(res, "SSAO"),
            "法线写者仍应在 SSAO 之前。");
        AssertTrue(PassIndex(res, "SSAO") < PassIndex(res, "LightResolve"),
            "SSAO 输出仍应在延迟光照之前。");

        var zpre = Lifetime(res, WorldRenderGraphResourceTable.DepthBufferZPre);
        AssertTrue(zpre != null, "ZPre 深度应有生命周期。");
        AssertEqual(PassIndex(res, "ZPrepass"), zpre!.FirstPass, "首用仍应是 ZPrepass。");
        AssertTrue(zpre.LastPass >= PassIndex(res, "SSAO"),
            "ZPre 深度生命周期应真实覆盖到 SSAO 这次读取。");
        AssertTrue(res.EstimatedMemoryBytes > 0, "瞬态内存估计仍应为正。");
    }

    // ══════════════════════════════════════════════════════════════
    //  6. 后处理链瞬态资源收敛（原契约里 5 条读集合差异）
    // ══════════════════════════════════════════════════════════════

    /// <summary>
    /// 图声明 PostProcess 的 4 个 SRV 逐字等于命令侧绑定表；3 张新增瞬态
    /// 资源在布局表/声明表里同名同格式，尺寸策略与布局表 SizeClass 严格对应。
    /// </summary>
    public static void TestPostProcessSrvDeclarationsMatchCommandBinding()
    {
        var decl = WorldRenderGraphResourceTable.Find(RenderPass.PostProcess)!;
        var bind = WorldPassBindingTable.Find(RenderPass.PostProcess)!;
        AssertEqual(4, decl.Reads.Length, "PostProcess 应声明 4 个 SRV。");
        AssertEqual(bind.SrvNames.Length, decl.Reads.Length, "图声明读集合应与绑定 SRV 等长。");
        for (int i = 0; i < bind.SrvNames.Length; i++)
        {
            AssertEqual(bind.SrvNames[i], decl.Reads[i].Resource,
                "第 " + i + " 个 SRV 声明应逐字等于命令侧绑定。");
            AssertEqual(RenderGraphResourceAccess.ShaderRead, decl.Reads[i].Access,
                "图形 Pass 的 SRV 读取应为 ShaderRead。");
        }
        AssertEqual(1, decl.Writes.Length, "PostProcess 仍只写 1 个资源。");
        AssertEqual(WorldRenderGraphResourceTable.SceneColorLdr, decl.Writes[0].Resource,
            "输出仍是 SceneColor_LDR。");
        foreach (var a in decl.Reads)
        {
            AssertTrue(a.Resource != WorldRenderGraphResourceTable.GeometryBufferMotion,
                "不应再虚列运动矢量输入。");
            AssertTrue(a.Resource != WorldRenderGraphResourceTable.TranslucencyOutput,
                "不应再虚列半透明输出输入。");
        }

        string[] names = { WorldRenderGraphResourceTable.PostProcessHalfRes,
                           WorldRenderGraphResourceTable.PostProcessBloom,
                           WorldRenderGraphResourceTable.PostProcessTemp };
        bool[] halfSize = { true, true, false };
        for (int i = 0; i < names.Length; i++)
        {
            int gi = ResourceIndex(names[i]);
            AssertTrue(gi >= 0, names[i] + " 应存在于图声明表。");
            var g = WorldRenderGraphResourceTable.Resources[gi];
            var l = Array.Find(WorldPipelineResourceLayout.Textures, t => t.Name == names[i])!;
            AssertTrue(l != null, names[i] + " 应存在于布局表。");
            AssertEqual(l.Format, g.Format, names[i] + " 两表格式应一致。");
            AssertEqual(RHIFormat.R16G16B16A16_Float, g.Format, names[i] + " 应为 HDR 半浮点。");
            AssertEqual(halfSize[i] ? WorldPipelineTextureSizeClass.Half
                                    : WorldPipelineTextureSizeClass.Full,
                l.SizeClass, names[i] + " 布局尺寸档位应精确。");
            AssertEqual(halfSize[i] ? 2 : 1, g.ScaleDenominator,
                names[i] + " 图声明缩放分母应与布局档位对应。");
            AssertEqual(1, g.ScaleNumerator, names[i] + " 分子应为 1。");
            AssertTrue(g.Flags.HasFlag(RenderGraphResourceFlags.RenderTarget) &&
                       g.Flags.HasFlag(RenderGraphResourceFlags.ShaderResource),
                names[i] + " 应可作 RTV 与 SRV。");
            AssertTrue(!g.Flags.HasFlag(RenderGraphResourceFlags.UnorderedAccess),
                names[i] + " 不应被误标为 UAV 输出。");
            AssertTrue(!g.Flags.HasFlag(RenderGraphResourceFlags.Imported),
                names[i] + " 应是瞬态资源而非外部导入。");
        }

        var c = WorldRenderGraphResourceTable.Count();
        AssertEqual(14, c.Resources, "图声明表应有 14 个资源。");
        AssertEqual(19, c.Reads, "终局收敛后总读取应为 19 条。");
        AssertEqual(15, c.Writes, "终局收敛后总写入应为 15 条。");
    }

    /// <summary>
    /// 3 张新增瞬态资源真实参与图编译：14 资源/生命周期、14 瞬态 + 0 导入，
    /// 尺寸按 1/2 与全分辨率解析，生命周期覆盖 PostProcess，
    /// 运行时审计不再产生任何 Post Process 差异。
    /// </summary>
    public static void TestPostProcessTransientLifetimesAndAudit()
    {
        var (graph, binder) = WorldRenderGraphResourceBinder.BuildGraph(Ctx());
        var res = graph.Compile();
        AssertTrue(res.IsValid && res.Success, "纳入后处理瞬态资源后仍应编译成功。");
        AssertEqual(14, graph.ResourceCount, "图中应有 14 个资源描述。");
        AssertEqual(14, binder.Handles.Count, "Binder 应有 14 个句柄。");
        AssertEqual(14, res.Lifetimes.Count, "14 个资源都应有生命周期。");
        AssertEqual(9, res.Passes.Count, "9 个 Pass 都不应被剔除。");
        AssertEqual(14, res.Stats.TransientResourceCount, "应有 14 个瞬态资源。");
        AssertEqual(0, res.Stats.ImportedResourceCount, "BackBuffer 退场后不应有导入资源。");
        AssertEqual(0, binder.Stats.SkippedUnresolved, "不应有未解析句柄。");
        AssertEqual(19, binder.Stats.DeclaredReads, "应真实声明 19 条读取。");
        AssertEqual(15, binder.Stats.DeclaredWrites, "应真实声明 15 条写入。");

        int pp = PassIndex(res, "PostProcess");
        var half = WorldRenderGraphResourceTable.Resources[
            ResourceIndex(WorldRenderGraphResourceTable.PostProcessHalfRes)].ToDesc(800, 600);
        var bloom = WorldRenderGraphResourceTable.Resources[
            ResourceIndex(WorldRenderGraphResourceTable.PostProcessBloom)].ToDesc(800, 600);
        var temp = WorldRenderGraphResourceTable.Resources[
            ResourceIndex(WorldRenderGraphResourceTable.PostProcessTemp)].ToDesc(800, 600);
        AssertEqual(400, half.Width, "HalfRes 宽应为半分辨率。");
        AssertEqual(300, half.Height, "HalfRes 高应为半分辨率。");
        AssertEqual(400, bloom.Width, "Bloom 宽应为半分辨率。");
        AssertEqual(300, bloom.Height, "Bloom 高应为半分辨率。");
        AssertEqual(800, temp.Width, "Temp 宽应为全分辨率。");
        AssertEqual(600, temp.Height, "Temp 高应为全分辨率。");

        foreach (var n in new[] { WorldRenderGraphResourceTable.PostProcessHalfRes,
                                  WorldRenderGraphResourceTable.PostProcessBloom,
                                  WorldRenderGraphResourceTable.PostProcessTemp })
        {
            var l = Lifetime(res, n);
            AssertTrue(l != null, n + " 应有真实生命周期。");
            AssertEqual(pp, l!.FirstPass, n + " 首用应是 PostProcess。");
            AssertEqual(pp, l.LastPass, n + " 末用应是 PostProcess（本 Pass 内链式消费）。");
            AssertTrue(!l.IsImported, n + " 不应被标记为导入。");
        }
        AssertTrue(res.EstimatedMemoryBytes > 0, "瞬态内存估计应为正。");
        var large = WorldRenderGraphResourceBinder.BuildGraph(Ctx(1600, 1200)).Graph.Compile();
        AssertTrue(large.EstimatedMemoryBytes > res.EstimatedMemoryBytes,
            "更大分辨率应带来更大的瞬态内存估计。");

        var audit = WorldPassConsistencyAuditor.Audit();
        AssertTrue(audit.IsConsistent, "收敛后三表审计应一致。");
        AssertEqual(0, audit.GetCountByPass("Post Process"), "后处理差异应全部收敛。");
        AssertEqual(0, audit.Divergences.Count, "终局总差异应为 0 条。");
        AssertEqual(0, audit.ResourceSetMismatches.Count, "资源集合分区应无漂移。");
        AssertEqual(14, audit.SharedResources.Count, "两表同名资源应为 14 个。");
    }
}
