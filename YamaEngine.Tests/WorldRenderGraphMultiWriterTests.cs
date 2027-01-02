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
    /// 且合计 19 Read / 15 Write、5 个 DepthStencilWrite / 5 个 DepthStencilRead。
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
        AssertEqual(5, dsRead, "应有 5 个 DSV 深度测试读。");
        AssertEqual(5, dsWrite, "应有 5 个 DSV 深度写。");
        AssertEqual(14, shaderRead, "其余 14 个读取应为 ShaderRead。");
        AssertEqual(2, shaderWrite, "2 个 compute UAV 写应保持。");
        AssertEqual(8, rtWrite, "8 个图形 RTV 写应保持。");
        AssertEqual(19, dsRead + shaderRead, "总读取应为 19 条。");
        AssertEqual(15, dsWrite + shaderWrite + rtWrite, "总写入应为 15 条。");

        var c = WorldRenderGraphResourceTable.Count();
        AssertEqual(14, c.Resources, "终局资源数应为 14。");
        AssertEqual(9, c.Passes, "Pass 数不应变化。");
        AssertEqual(19, c.Reads, "声明表读取总数应为 19。");
        AssertEqual(15, c.Writes, "声明表写入总数应为 15。");
    }

    /// <summary>
    /// 真实管线图在版本化依赖 + DSV 双角色声明下仍编译成功：9 Pass 全保留、
    /// 14 资源 / 14 生命周期 / 14 瞬态 + 0 导入、19 读 15 写，无未解析句柄。
    /// </summary>
    public static void TestRealGraphTopologyWithDsvDualRoles()
    {
        var (graph, binder) = WorldRenderGraphResourceBinder.BuildGraph(
            new WorldRenderContext { RenderWidth = 800, RenderHeight = 600,
                                     ScreenWidth = 800, ScreenHeight = 600 });
        var r = graph.Compile();
        AssertTrue(r.Success && r.IsValid, "真实图应编译成功。");
        AssertEqual(9, r.Passes.Count, "9 个 Pass 都不应被剔除。");
        AssertEqual(14, r.Lifetimes.Count, "14 个资源都应有生命周期。");
        AssertEqual(14, r.Stats.TransientResourceCount, "应有 14 个瞬态资源。");
        AssertEqual(0, r.Stats.ImportedResourceCount, "图侧导入资源退场后应为 0。");
        AssertEqual(19, binder.Stats.DeclaredReads, "应真实声明 19 条读取。");
        AssertEqual(15, binder.Stats.DeclaredWrites, "应真实声明 15 条写入。");
        AssertEqual(0, binder.Stats.SkippedUnresolved, "不应有未解析句柄。");
        AssertTrue(r.EstimatedMemoryBytes > 0, "瞬态内存估计应为正。");

        string[] expected =
        {
            "ZPrepass", "GeometryBuffer", "ShadowMap", "SSAO", "LightResolve",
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
        AssertEqual(0, audit.Divergences.Count, "终局剩余差异应为 0 条。");
        AssertEqual(0, audit.ContractCount, "终局契约应为 0 条。");
        AssertEqual(0, audit.GetCountByPass("Z-Prepass"), "Z-Prepass 的 DSV 差异应已收敛。");
        AssertEqual(0, audit.GetCountByPass("Forward Pass"), "前向 Pass 的 DSV 差异应已收敛。");
        AssertEqual(0, audit.GetCountByPass("Translucency"), "半透明 Pass 的 DSV 差异应已收敛。");
    }

    /// <summary>
    /// 版本化语义的核心可区分用例：A 被 P0 与 P2 写，P1 在 P2 之前读 A，
    /// P2 又读 P1 的输出 B。旧版"读者依赖全部写者"会让 P1 依赖 P2、
    /// P2 依赖 P1 → 环；新版里 P1 只绑定到当时最新版本（P0），
    /// P2 写 A 与 P0 建 WAW、读 B 与 P1 建 RAW，图无环且顺序确定。
    /// </summary>
    public static void TestVersionedReadBindsLatestWriterNoCycle()
    {
        var graph = new RenderGraph("VersionedRead");
        var a = graph.CreateResource(Tex("A"));
        var b = graph.CreateResource(Tex("B"));
        graph.AddPass("P0", RenderGraphPassType.Render)
            .Write(a, RenderGraphResourceAccess.RenderTarget);
        graph.AddPass("P1", RenderGraphPassType.Render)
            .Read(a)
            .Write(b, RenderGraphResourceAccess.RenderTarget);
        graph.AddPass("P2", RenderGraphPassType.Render)
            .Read(b)
            .Write(a, RenderGraphResourceAccess.RenderTarget);
        graph.AddPass("P3", RenderGraphPassType.Render)
            .Read(a).SetHasSideEffects();

        var r = graph.Compile();
        AssertTrue(r.Success, r.Errors.Count > 0 ? r.Errors[0] : "版本化读不应形成环。");
        AssertTrue(r.IsValid, "编译应无错误。");
        AssertEqual(4, r.Passes.Count, "4 个 Pass 都不应被剔除。");
        AssertEqual(0, Order(r, "P0"), "P0 应在首位。");
        AssertEqual(1, Order(r, "P1"), "P1 应紧随 P0。");
        AssertEqual(2, Order(r, "P2"), "P2 应在 P1 之后。");
        AssertEqual(3, Order(r, "P3"), "P3 应读到 P2 写的最终版本。");
        AssertEqual(2, r.Lifetimes.Count, "A/B 两张资源都应有生命周期。");
    }

    /// <summary>
    /// 终局收敛：三张表资源名集合完全统一（14/14/14，共享 14、两侧专有 0），
    /// 9 个 Pass 的读/写集合逐项等于命令侧绑定表，差异与契约均为 0。
    /// 这是五轮收敛的静态契约，任何后续漂移都会被 pass_consistency_gate 拦下。
    /// </summary>
    public static void TestFinalThreeTableConvergence()
    {
        var audit = WorldPassConsistencyAuditor.Audit();
        AssertTrue(audit.IsConsistent, "终局三表审计应一致。");
        AssertEqual(14, audit.LayoutResourceCount, "布局表应有 14 张纹理。");
        AssertEqual(14, audit.GraphResourceCount, "图声明表应有 14 个资源。");
        AssertEqual(14, audit.BindingResourceCount, "绑定表应引用 14 张纹理。");
        AssertEqual(14, audit.SharedResources.Count, "同名共享资源应为 14 个。");
        AssertEqual(0, audit.LayoutOnlyResources.Count, "布局侧专有应为 0 个。");
        AssertEqual(0, audit.GraphOnlyResources.Count, "图声明侧专有应为 0 个。");
        AssertEqual(0, audit.OrphanBindingResources.Count, "不应有孤儿引用。");
        AssertEqual(0, audit.FormatMismatches.Count, "不应有格式漂移。");
        AssertEqual(0, audit.ResourceSetMismatches.Count, "不应有集合分区漂移。");
        AssertEqual(0, audit.Divergences.Count, "终局差异应为 0 条。");
        AssertEqual(0, audit.ContractCount, "终局契约应为 0 条。");
        AssertEqual(0, WorldPassConsistencyContract.Entries.Length, "内置契约表应为空。");
        AssertEqual(9, audit.MatchedPasses, "应配对 9 个 Pass。");
        AssertTrue(audit.Describe().Contains("divergences=0", StringComparison.Ordinal),
            "诊断文本应显示零差异。");

        foreach (var b in WorldPassBindingTable.Passes)
        {
            var d = WorldRenderGraphResourceTable.Find(b.Pass)!;
            AssertTrue(d != null, b.Name + " 应有图声明。");
            var bread = new HashSet<string>(b.SrvNames, StringComparer.Ordinal);
            var bwrite = new HashSet<string>(b.RtvNames, StringComparer.Ordinal);
            if (b.DsvName != null) { bread.Add(b.DsvName); bwrite.Add(b.DsvName); }
            if (b.UavName != null) bwrite.Add(b.UavName);
            var gread = new HashSet<string>(StringComparer.Ordinal);
            var gwrite = new HashSet<string>(StringComparer.Ordinal);
            foreach (var x in d.Reads) gread.Add(x.Resource);
            foreach (var x in d.Writes) gwrite.Add(x.Resource);
            AssertTrue(gread.SetEquals(bread), b.Name + " 的读集合应逐项等于命令侧绑定。");
            AssertTrue(gwrite.SetEquals(bwrite), b.Name + " 的写集合应逐项等于命令侧绑定。");
        }
    }
}
