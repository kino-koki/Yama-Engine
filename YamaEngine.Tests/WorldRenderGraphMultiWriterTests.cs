// WorldRenderGraphMultiWriterTests.cs — RenderGraph 多写者依赖与 DSV 双角色语义深度回归
// 覆盖: 共享 DSV 不产生循环依赖 / 多写者依赖不丢失 / 真实管线的 DSV 双角色声明 /
//       完整图编译拓扑与生命周期不退化 / 契约收敛后剩余差异精确。
// 全部纯 CPU 确定性（RenderGraph 编译专用构造无需物理设备），不触碰 GPU。
using System;
using System.Collections.Generic;
using YamaEngine.Rendering;
using YamaEngine.RHI;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class WorldRenderGraphMultiWriterTests
{
    private static RenderGraphResourceDesc Tex(string name)
        => RenderGraphResourceDesc.Texture2D(name, RHIFormat.R8G8B8A8_UNorm, 8, 8);

    private static int Order(RenderGraphCompilationResult result, string name)
    {
        foreach (var cp in result.Passes)
            if (cp.Pass.Name == name) return cp.SortIndex;
        return -1;
    }

    /// <summary>
    /// 两个 Pass 共享同一 DSV，各自声明 DepthStencilRead + DepthStencilWrite，
    /// 且其中一个还读另一个写的颜色资源。旧版「单写者 + DSV 读也建 RAW 依赖」
    /// 会在这里形成环并让 Compile 直接失败；新版 DSV 读不建依赖，应成功且顺序 P1→P2。
    /// </summary>
    public static void TestSharedDsvDoesNotCreateCycle()
    {
        var graph = new RenderGraph("SharedDsv");
        var dsv = graph.CreateResource(Tex("SharedDepth"));
        var color = graph.CreateResource(Tex("P1Color"));

        var p1 = graph.AddPass("P1", RenderGraphPassType.Render)
            .Read(dsv, RenderGraphResourceAccess.DepthStencilRead)
            .Write(dsv, RenderGraphResourceAccess.DepthStencilWrite)
            .Write(color, RenderGraphResourceAccess.RenderTarget);
        var p2 = graph.AddPass("P2", RenderGraphPassType.Render)
            .Read(dsv, RenderGraphResourceAccess.DepthStencilRead)
            .Write(dsv, RenderGraphResourceAccess.DepthStencilWrite)
            .Read(color)
            .SetHasSideEffects();

        var r = graph.Compile();
        AssertTrue(r.Success, r.Errors.Count > 0 ? r.Errors[0] : "共享 DSV 不应形成循环依赖。");
        AssertTrue(r.IsValid, "编译应无错误。");
        AssertEqual(2, r.Passes.Count, "两个 Pass 都不应被剔除。");
        AssertEqual(0, Order(r, "P1"), "P1 应排在首位。");
        AssertEqual(1, Order(r, "P2"), "P2 应在 P1 之后。");
        AssertTrue(ReferenceEquals(r.Passes[0].Pass, p1) && ReferenceEquals(r.Passes[1].Pass, p2),
            "编译结果应引用原始 Pass 实例。");
        AssertEqual(2, r.Lifetimes.Count, "深度与颜色两张资源都应有生命周期。");
    }

    /// <summary>
    /// 多写者依赖不丢失：同一资源被 P2、P3 写，读者 P4 只依赖「最后一个写者」
    /// 的旧实现会让 P4 排到 P2 之前（顺序错误但不报错）；新版应让所有写者
    /// 都在读者之前。构造中 P2 被一条依赖链推迟，使这个漏依赖可观测。
    /// </summary>
    public static void TestAllWritersPrecedeReader()
    {
        var graph = new RenderGraph("MultiWriter");
        var a = graph.CreateResource(Tex("A"));
        var c = graph.CreateResource(Tex("C"));
        var d = graph.CreateResource(Tex("D"));

        graph.AddPass("P0", RenderGraphPassType.Render).Write(c, RenderGraphResourceAccess.RenderTarget);
        graph.AddPass("P1", RenderGraphPassType.Render)
            .Read(c).Write(d, RenderGraphResourceAccess.RenderTarget);
        graph.AddPass("P2", RenderGraphPassType.Render)
            .Read(d).Write(a, RenderGraphResourceAccess.RenderTarget);
        graph.AddPass("P3", RenderGraphPassType.Render)
            .Write(a, RenderGraphResourceAccess.RenderTarget);
        graph.AddPass("P4", RenderGraphPassType.Render).Read(a).SetHasSideEffects();

        var r = graph.Compile();
        AssertTrue(r.Success && r.IsValid, "多写者图不应有编译错误。");
        AssertEqual(5, r.Passes.Count, "5 个 Pass 都应保留。");
        int reader = Order(r, "P4");
        AssertTrue(Order(r, "P2") < reader, "第一个写者 P2 必须在读者 P4 之前。");
        AssertTrue(Order(r, "P3") < reader, "后一个写者 P3 必须在读者 P4 之前。");
        AssertTrue(Order(r, "P0") < Order(r, "P1"), "P0 应在 P1 之前。");
        AssertTrue(Order(r, "P1") < Order(r, "P2"), "P1 应在 P2 之前。");
        AssertEqual(4, reader, "读者应是最后一站。");
        AssertEqual(3, r.Lifetimes.Count, "3 张资源都应有生命周期。");
    }

    /// <summary>
    /// 真实声明表里 5 处 DSV 双角色（读 + 写同一深度资源）逐项核对 access 类型，
    /// 且合计 22 Read / 16 Write、6 个 DepthStencilWrite / 6 个 DepthStencilRead。
    /// </summary>
    public static void TestRealDsvDualRoleDeclarations()
    {
        string[] dual =
        {
            "ZPrepass|DepthBuffer_ZPre", "ShadowMap|DepthBuffer_ZPre",
            "GeometryBuffer|DepthBuffer", "ForwardPass|DepthBuffer", "Translucency|DepthBuffer"
        };
        foreach (var item in dual)
        {
            var parts = item.Split('|');
            var d = Array.Find(WorldRenderGraphResourceTable.Passes, x => x.Name == parts[0]);
            AssertTrue(d != null, parts[0] + " 声明应存在。");
            bool hasRead = false, hasWrite = false;
            foreach (var a in d!.Reads)
                if (a.Resource == parts[1])
                {
                    hasRead = true;
                    AssertEqual(RenderGraphResourceAccess.DepthStencilRead, a.Access,
                        parts[0] + " 的 DSV 读必须是 DepthStencilRead。");
                }
            foreach (var a in d!.Writes)
                if (a.Resource == parts[1])
                {
                    hasWrite = true;
                    AssertEqual(RenderGraphResourceAccess.DepthStencilWrite, a.Access,
                        parts[0] + " 的 DSV 写必须是 DepthStencilWrite。");
                }
            AssertTrue(hasRead && hasWrite, parts[0] + " 应同时登记 " + parts[1] + " 的读与写。");
        }

        int dsRead = 0, dsWrite = 0, shaderRead = 0, shaderWrite = 0, rtWrite = 0;
        foreach (var d in WorldRenderGraphResourceTable.Passes)
        {
            foreach (var a in d.Reads)
            {
                if (a.Access == RenderGraphResourceAccess.DepthStencilRead) dsRead++;
                else if (a.Access == RenderGraphResourceAccess.ShaderRead) shaderRead++;
            }
            foreach (var a in d.Writes)
            {
                if (a.Access == RenderGraphResourceAccess.DepthStencilWrite) dsWrite++;
                else if (a.Access == RenderGraphResourceAccess.ShaderWrite) shaderWrite++;
                else if (a.Access == RenderGraphResourceAccess.RenderTarget) rtWrite++;
            }
        }
        AssertEqual(6, dsRead, "应有 6 个 DSV 深度测试读（GBuffer 同时读 ZPre 与主深度）。");
        AssertEqual(6, dsWrite, "应有 6 个 DSV 深度写。");
        AssertEqual(16, shaderRead, "其余 16 个读取应为 ShaderRead。");
        AssertEqual(2, shaderWrite, "2 个 compute UAV 写应保持。");
        AssertEqual(8, rtWrite, "8 个图形 RTV 写应保持。");
        AssertEqual(22, dsRead + shaderRead, "总读取应为 22 条。");
        AssertEqual(16, dsWrite + shaderWrite + rtWrite, "总写入应为 16 条。");

        var c = WorldRenderGraphResourceTable.Count();
        AssertEqual(16, c.Resources, "资源数不应变化。");
        AssertEqual(9, c.Passes, "Pass 数不应变化。");
        AssertEqual(22, c.Reads, "声明表读取总数应为 22。");
        AssertEqual(16, c.Writes, "声明表写入总数应为 16。");
    }

    /// <summary>
    /// 真实管线图在多写者 + DSV 双角色声明下仍编译成功：9 Pass 顺序不变、
    /// 16 资源 / 16 生命周期 / 15 瞬态 + 1 导入、22 读 16 写，无未解析句柄。
    /// </summary>
    public static void TestRealGraphTopologyWithDsvDualRoles()
    {
        var (graph, binder) = WorldRenderGraphResourceBinder.BuildGraph(
            new WorldRenderContext { RenderWidth = 800, RenderHeight = 600,
                                     ScreenWidth = 800, ScreenHeight = 600 });
        var r = graph.Compile();
        AssertTrue(r.Success && r.IsValid, "真实图应编译成功。");
        AssertEqual(9, r.Passes.Count, "9 个 Pass 都不应被剔除。");
        AssertEqual(16, r.Lifetimes.Count, "16 个资源都应有生命周期。");
        AssertEqual(15, r.Stats.TransientResourceCount, "应有 15 个瞬态资源。");
        AssertEqual(1, r.Stats.ImportedResourceCount, "仍只有 1 个导入资源。");
        AssertEqual(22, binder.Stats.DeclaredReads, "应真实声明 22 条读取。");
        AssertEqual(16, binder.Stats.DeclaredWrites, "应真实声明 16 条写入。");
        AssertEqual(0, binder.Stats.SkippedUnresolved, "不应有未解析句柄。");
        AssertTrue(r.EstimatedMemoryBytes > 0, "瞬态内存估计应为正。");

        string[] expected =
        {
            "ZPrepass", "ShadowMap", "GeometryBuffer", "SSAO", "LightResolve",
            "ForwardPass", "Translucency", "PostProcess", "UI"
        };
        for (int i = 0; i < expected.Length; i++)
            AssertEqual(i, Order(r, expected[i]), expected[i] + " 的拓扑位置应保持。");

        var z = WorldRenderGraphResourceTable.Find(RenderPass.ZPrepass)!;
        AssertEqual(1, z.Reads.Length, "ZPrepass 应登记 1 个 DSV 读。");
        AssertEqual(RenderGraphResourceAccess.DepthStencilRead, z.Reads[0].Access,
            "ZPrepass 的 DSV 读应是 DepthStencilRead。");
        var audit = WorldPassConsistencyAuditor.Audit();
        AssertTrue(audit.IsConsistent, "三表审计应一致。");
        AssertEqual(8, audit.Divergences.Count, "剩余差异应为 8 条。");
        AssertEqual(8, audit.ContractCount, "契约应为 8 条。");
        AssertEqual(0, audit.GetCountByPass("Z-Prepass"), "Z-Prepass 的 DSV 差异应已收敛。");
        AssertEqual(0, audit.GetCountByPass("Forward Pass"), "前向 Pass 的 DSV 差异应已收敛。");
        AssertEqual(0, audit.GetCountByPass("Translucency"), "半透明 Pass 的 DSV 差异应已收敛。");
    }
}
