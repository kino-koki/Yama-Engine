// WorldPassConsistencyTests.cs — 资源规格表 / Pass 接线表 / RenderGraph 声明表
// 交叉一致性审计与差异契约的深度回归。
// 覆盖: 契约自洽与 19 条精确计数 / 三方资源集合分区 / 11 个同名资源格式 /
//       19 条差异按类别与按 Pass 精确分布 / 具体差异键 / IsConsistent 与诊断文本 /
//       空契约 / 虚构条目 / 缺条目 / 非法契约四类负向守卫 / 期望集合内容 /
//       管线 Initialize 真实执行审计 / 生命周期无关性 / Key 相等性与 Describe。
// 全部纯 CPU 确定性，不创建物理设备、不编译 RenderGraph、不触碰 GPU。
using System;
using System.Collections.Generic;
using YamaEngine.Rendering;
using YamaEngine.RHI;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class WorldPassConsistencyTests
{
    private static WorldPassConsistencyKey Key(string pass, WorldPassConsistencyCategory cat,
        string resource) => new(pass, cat, resource);

    private static WorldPassConsistencyContractEntry Entry(string pass,
        WorldPassConsistencyCategory cat, string resource, string reason = "回归用理由")
        => new() { Key = Key(pass, cat, resource), Reason = reason };

    /// <summary>契约自洽、19 条、按类别与按 Pass 的精确计数。</summary>
    public static void TestContractValidateAndCounts()
    {
        AssertTrue(WorldPassConsistencyContract.Validate(out string err), "内置契约应自洽: " + err);
        AssertEqual("", err, "自洽时错误信息应为空。");
        AssertEqual(19, WorldPassConsistencyContract.Entries.Length, "契约应有 19 条差异登记。");
        AssertEqual(7, WorldPassConsistencyContract.CountByCategory(
            WorldPassConsistencyCategory.ReadOnlyInBinding), "ReadOnlyInBinding 应有 7 条。");
        AssertEqual(6, WorldPassConsistencyContract.CountByCategory(
            WorldPassConsistencyCategory.ReadOnlyInGraph), "ReadOnlyInGraph 应有 6 条。");
        AssertEqual(4, WorldPassConsistencyContract.CountByCategory(
            WorldPassConsistencyCategory.WriteOnlyInBinding), "WriteOnlyInBinding 应有 4 条。");
        AssertEqual(2, WorldPassConsistencyContract.CountByCategory(
            WorldPassConsistencyCategory.WriteOnlyInGraph), "WriteOnlyInGraph 应有 2 条。");
        AssertEqual(0, WorldPassConsistencyContract.CountByCategory(
            WorldPassConsistencyCategory.AccessMismatch), "两条 UAV 访问差异已收敛，AccessMismatch 应为 0 条。");
        AssertEqual(0, WorldPassConsistencyContract.CountByPass("SSAO"), "SSAO 深度输入收敛后应为 0 条。");
        AssertEqual(3, WorldPassConsistencyContract.CountByPass("Deferred Lighting"), "延迟光照应有 3 条。");
        AssertEqual(5, WorldPassConsistencyContract.CountByPass("Post Process"), "后处理应有 5 条。");
        AssertEqual(4, WorldPassConsistencyContract.CountByPass("UI Composite"), "UI 应有 4 条。");
        AssertEqual(0, WorldPassConsistencyContract.CountByPass("不存在的 Pass"), "未知 Pass 应为 0。");

        foreach (var e in WorldPassConsistencyContract.Entries)
        {
            AssertTrue(!string.IsNullOrWhiteSpace(e.Reason), "每条契约都必须有原因: " + e.Key.Describe());
            AssertTrue(WorldPassConsistencyContract.Find(e.Key) == e, "按 Key 应查回同一条目。");
            AssertTrue(e.Describe().Contains(e.Key.Describe(), StringComparison.Ordinal),
                "Describe 应含 Key。");
        }
        AssertTrue(WorldPassConsistencyContract.Find(
            Key("不存在", WorldPassConsistencyCategory.AccessMismatch, "X")) == null,
            "未知 Key 应返回 null。");
    }

    /// <summary>三方资源集合分区精确：14 / 13 / 14，共享 11，两侧专有 3 / 2。</summary>
    public static void TestAuditStructuralCounts()
    {
        var r = WorldPassConsistencyAuditor.Audit();
        AssertEqual(14, r.LayoutResourceCount, "布局表应有 14 张纹理。");
        AssertEqual(13, r.GraphResourceCount, "图声明表应有 13 个资源。");
        AssertEqual(14, r.BindingResourceCount, "绑定表应引用 14 张纹理。");
        AssertEqual(11, r.SharedResources.Count, "同名共享资源应为 11 个。");
        AssertEqual(3, r.LayoutOnlyResources.Count, "布局侧专有应为 3 个。");
        AssertEqual(2, r.GraphOnlyResources.Count, "图声明侧专有应为 2 个。");
        AssertEqual(9, r.MatchedPasses, "应配对 9 个 Pass。");
        AssertEqual(9, r.ExpectedPasses, "期望 Pass 数应为 9。");
        AssertEqual(19, r.ContractCount, "应使用 19 条契约。");
        AssertTrue(r.ContractValid, "内置契约应自洽。");
        AssertEqual(0, r.OrphanBindingResources.Count, "绑定表不应引用布局表之外的纹理。");
        AssertEqual(0, r.ResourceSetMismatches.Count, "资源集合分区应与期望完全一致。");
        AssertTrue(r.IsConsistent, "内置契约下审计应一致。");
    }

    /// <summary>11 个同名资源的格式必须逐项一致，且格式漂移数为 0。</summary>
    public static void TestAuditSharedResourceFormats()
    {
        var r = WorldPassConsistencyAuditor.Audit();
        AssertEqual(0, r.FormatMismatches.Count, "不应有格式漂移。");
        var layout = new Dictionary<string, RHIFormat>(StringComparer.Ordinal);
        foreach (var t in WorldPipelineResourceLayout.Textures) layout[t.Name] = t.Format;
        var graph = new Dictionary<string, RHIFormat>(StringComparer.Ordinal);
        foreach (var t in WorldRenderGraphResourceTable.Resources) graph[t.Name] = t.Format;
        foreach (var n in r.SharedResources)
        {
            AssertTrue(layout.ContainsKey(n) && graph.ContainsKey(n), n + " 应同时存在于两表。");
            AssertEqual(layout[n], graph[n], n + " 的格式应一致。");
        }
        AssertEqual(11, WorldPassConsistencyContract.ExpectedSharedResources.Length,
            "期望共享集合应为 11 个。");
    }

    /// <summary>19 条差异按类别、按 Pass 的精确分布与若干具体键。</summary>
    public static void TestAuditDivergencesExact()
    {
        var r = WorldPassConsistencyAuditor.Audit();
        AssertEqual(19, r.Divergences.Count, "应计算出 19 条差异。");
        int[] expectedByCat = { 7, 6, 4, 2, 0 };
        for (int i = 0; i < expectedByCat.Length; i++)
            AssertEqual(expectedByCat[i], r.GetCount((WorldPassConsistencyCategory)i),
                "类别 " + i + " 的条数应精确。");
        string[] passes = { "Z-Prepass", "Shadow Map", "GeometryBuffer", "SSAO",
                            "Deferred Lighting", "Forward Pass", "Translucency",
                            "Post Process", "UI Composite" };
        int[] expectedByPass = { 1, 2, 2, 0, 3, 1, 1, 5, 4 };
        int sum = 0;
        for (int i = 0; i < passes.Length; i++)
        {
            int n = r.GetCountByPass(passes[i]);
            AssertEqual(expectedByPass[i], n, passes[i] + " 的差异条数应精确。");
            sum += n;
        }
        AssertEqual(19, sum, "逐 Pass 条数之和应为 19。");

        AssertTrue(!r.Contains(Key("SSAO", WorldPassConsistencyCategory.ReadOnlyInBinding,
            "DepthBuffer_ZPre")), "SSAO 绑定侧深度差异应已收敛。");
        AssertTrue(!r.Contains(Key("SSAO", WorldPassConsistencyCategory.ReadOnlyInGraph,
            "DepthBuffer")), "SSAO 图声明侧深度差异应已收敛。");
        AssertTrue(r.Contains(Key("UI Composite", WorldPassConsistencyCategory.WriteOnlyInGraph,
            "BackBuffer")), "UI 的 BackBuffer 差异应存在。");
        AssertTrue(!r.Contains(Key("SSAO", WorldPassConsistencyCategory.AccessMismatch,
            "SSAO_Output")), "SSAO 的 UAV 访问类型差异应已收敛。");
        AssertTrue(!r.Contains(Key("Deferred Lighting", WorldPassConsistencyCategory.AccessMismatch,
            "Lighting_Output")), "延迟光照的 UAV 访问类型差异应已收敛。");
        AssertTrue(!r.Contains(Key("SSAO", WorldPassConsistencyCategory.AccessMismatch,
            "不存在的资源")), "虚构差异不应存在。");
    }

    /// <summary>所有阻断计数为 0，诊断文本字段精确。</summary>
    public static void TestAuditIsConsistentAndDescribe()
    {
        var r = WorldPassConsistencyAuditor.Audit();
        AssertTrue(r.IsConsistent, "内置契约下审计应一致。");
        AssertEqual(0, r.UndeclaredDivergences.Count, "不应有未登记差异。");
        AssertEqual(0, r.StaleContractEntries.Count, "不应有陈旧条目。");
        AssertEqual(0, r.FormatMismatches.Count, "不应有格式漂移。");
        AssertEqual(0, r.OrphanBindingResources.Count, "不应有孤儿引用。");
        AssertEqual(0, r.ResourceSetMismatches.Count, "不应有集合分区漂移。");
        string d = r.Describe();
        foreach (var key in new[] { "passConsistency", "consistent=True", "shared=11",
                                   "layoutOnly=3", "graphOnly=2", "layout/graph/binding=14/13/14",
                                   "matched=9/9", "divergences=19", "byCat=[7,6,4,2,0]",
                                   "contract=19", "undeclared=0", "stale=0", "fmtMismatch=0",
                                   "orphan=0", "setMismatch=0" })
            AssertTrue(d.Contains(key, StringComparison.Ordinal), "诊断文本应含: " + key);
    }

    /// <summary>空契约暴露全部 19 条未登记差异。</summary>
    public static void TestEmptyContractExposesAllDivergences()
    {
        var r = WorldPassConsistencyAuditor.Audit(Array.Empty<WorldPassConsistencyContractEntry>());
        AssertEqual(0, r.ContractCount, "契约数应为 0。");
        AssertTrue(r.ContractValid, "空契约自身是自洽的。");
        AssertEqual(19, r.Divergences.Count, "实际差异仍应为 19 条。");
        AssertEqual(19, r.UndeclaredDivergences.Count, "19 条全部应被判未登记。");
        AssertEqual(0, r.StaleContractEntries.Count, "不应有陈旧条目。");
        AssertTrue(!r.IsConsistent, "未登记差异应让审计不一致。");
        AssertTrue(r.Describe().Contains("undeclared=19", StringComparison.Ordinal),
            "诊断文本应显示 19 条未登记。");
    }

    /// <summary>追加虚构契约条目被判陈旧。</summary>
    public static void TestStaleContractEntry()
    {
        var list = new List<WorldPassConsistencyContractEntry>(WorldPassConsistencyContract.Entries)
        {
            Entry("Z-Prepass", WorldPassConsistencyCategory.AccessMismatch, "虚构资源")
        };
        var r = WorldPassConsistencyAuditor.Audit(list);
        AssertEqual(20, r.ContractCount, "契约数应为 20。");
        AssertEqual(0, r.UndeclaredDivergences.Count, "不应有未登记差异。");
        AssertEqual(1, r.StaleContractEntries.Count, "虚构条目应被判陈旧。");
        AssertTrue(!r.IsConsistent, "陈旧条目应让审计不一致。");
        AssertTrue(r.Describe().Contains("stale=1", StringComparison.Ordinal),
            "诊断文本应显示 1 条陈旧。");
    }

    /// <summary>删除一条契约会暴露对应的未登记差异。</summary>
    public static void TestMissingContractEntry()
    {
        var list = new List<WorldPassConsistencyContractEntry>(
            WorldPassConsistencyContract.Entries);
        list.RemoveAt(0);
        var r = WorldPassConsistencyAuditor.Audit(list);
        AssertEqual(18, r.ContractCount, "契约数应为 18。");
        AssertEqual(1, r.UndeclaredDivergences.Count, "应暴露 1 条未登记差异。");
        AssertEqual(0, r.StaleContractEntries.Count, "不应有陈旧条目。");
        AssertTrue(!r.IsConsistent, "缺条目应让审计不一致。");
        AssertEqual(WorldPassConsistencyContract.Entries[0].Key,
            r.UndeclaredDivergences[0], "未登记差异应正好是被删的那条。");
    }

    /// <summary>空理由 / 重复键 / 非法类别让契约自洽性失效。</summary>
    public static void TestInvalidContractEntries()
    {
        var blank = new List<WorldPassConsistencyContractEntry> { Entry("P",
            WorldPassConsistencyCategory.ReadOnlyInGraph, "X", "") };
        var r1 = WorldPassConsistencyAuditor.Audit(blank);
        AssertTrue(!r1.ContractValid, "空理由契约应不自洽。");
        AssertTrue(!r1.IsConsistent, "不自洽契约应让审计不一致。");

        var duplicate = new List<WorldPassConsistencyContractEntry>
        {
            Entry("P", WorldPassConsistencyCategory.ReadOnlyInGraph, "X"),
            Entry("P", WorldPassConsistencyCategory.ReadOnlyInGraph, "X")
        };
        var r2 = WorldPassConsistencyAuditor.Audit(duplicate);
        AssertTrue(!r2.ContractValid, "重复键契约应不自洽。");

        var invalidCat = new List<WorldPassConsistencyContractEntry>
        {
            Entry("P", (WorldPassConsistencyCategory)99, "X")
        };
        var r3 = WorldPassConsistencyAuditor.Audit(invalidCat);
        AssertTrue(!r3.ContractValid, "非法类别契约应不自洽。");
    }

    /// <summary>三组期望集合内容精确且有序。</summary>
    public static void TestExpectedResourceSetsExact()
    {
        var shared = WorldPassConsistencyContract.ExpectedSharedResources;
        AssertEqual(11, shared.Length, "共享集合应为 11 个。");
        AssertEqual("DepthBuffer", shared[0], "共享集合首项应为 DepthBuffer。");
        AssertEqual("Translucency_Output", shared[10], "共享集合末项应为 Translucency_Output。");
        var lo = WorldPassConsistencyContract.ExpectedLayoutOnlyResources;
        AssertEqual(3, lo.Length, "布局侧专有应为 3 个。");
        AssertEqual("PostProcess_Bloom", lo[0], "首项应为 PostProcess_Bloom。");
        AssertEqual("PostProcess_HalfRes", lo[1], "次项应为 PostProcess_HalfRes。");
        AssertEqual("PostProcess_Temp", lo[2], "末项应为 PostProcess_Temp。");
        var go = WorldPassConsistencyContract.ExpectedGraphOnlyResources;
        AssertEqual(2, go.Length, "图声明侧专有应为 2 个。");
        AssertEqual("BackBuffer", go[0], "首项应为 BackBuffer。");
        AssertEqual("ShadowAtlas", go[1], "次项应为 ShadowAtlas。");

        var r = WorldPassConsistencyAuditor.Audit();
        for (int i = 0; i < shared.Length; i++)
            AssertEqual(shared[i], r.SharedResources[i], "共享集合第 " + i + " 项应一致。");
        for (int i = 0; i < lo.Length; i++)
            AssertEqual(lo[i], r.LayoutOnlyResources[i], "布局侧专有第 " + i + " 项应一致。");
        for (int i = 0; i < go.Length; i++)
            AssertEqual(go[i], r.GraphOnlyResources[i], "图声明侧专有第 " + i + " 项应一致。");
    }

    /// <summary>Key 的相等性、哈希与 Describe 稳定。</summary>
    public static void TestKeyEqualityAndDescribe()
    {
        var a = Key("Shadow Map", WorldPassConsistencyCategory.WriteOnlyInGraph, "ShadowAtlas");
        var b = Key("Shadow Map", WorldPassConsistencyCategory.WriteOnlyInGraph, "ShadowAtlas");
        var c = Key("Shadow Map", WorldPassConsistencyCategory.WriteOnlyInBinding, "ShadowAtlas");
        AssertTrue(a.Equals(b), "同字段 Key 应相等。");
        AssertEqual(a.GetHashCode(), b.GetHashCode(), "相等 Key 的哈希应一致。");
        AssertTrue(!a.Equals(c), "类别不同应不相等。");
        AssertEqual("Shadow Map|WriteOnlyInGraph|ShadowAtlas", a.Describe(), "Describe 格式应稳定。");
        AssertEqual(a.Describe(), a.ToString(), "ToString 应与 Describe 一致。");
        var set = new HashSet<WorldPassConsistencyKey> { a, b, c };
        AssertEqual(2, set.Count, "HashSet 应按 Key 去重。");
    }

    /// <summary>管线 Initialize 真实执行审计并写进诊断字符串。</summary>
    public static void TestPipelineInitializeRunsAudit()
    {
        var dev = new LayoutRecordingDevice();
        var p = new WorldRenderPipeline(dev);
        AssertTrue(p.BindingConsistency == null, "未 Initialize 时审计应为 null。");
        AssertTrue(p.GetDiagnosticsString().Contains("Binding Consistency: uninitialized",
            StringComparison.Ordinal), "未初始化诊断应如实标记。");
        p.Initialize(dev, null, 800, 600);
        var r = p.BindingConsistency;
        AssertTrue(r != null, "Initialize 后应有审计结果。");
        AssertTrue(r!.IsConsistent, "管线初始化时的三方审计应一致。");
        AssertEqual(19, r.Divergences.Count, "应拿到 19 条差异。");
        AssertEqual(9, r.MatchedPasses, "应配对 9 个 Pass。");
        AssertTrue(p.GetDiagnosticsString().Contains("Binding Consistency: passConsistency",
            StringComparison.Ordinal), "诊断字符串应含一致性行。");
        AssertTrue(p.GetDiagnosticsString().Contains("consistent=True",
            StringComparison.Ordinal), "诊断字符串应显示一致结论。");
        AssertTrue(p.GetDiagnosticsString().Contains("Pass Bindings: passBindings",
            StringComparison.Ordinal), "既有接线诊断行不应被覆盖。");
    }

    /// <summary>静态审计与管线生命周期无关，Dispose 后仍可读取。</summary>
    public static void TestAuditIndependentOfLifecycle()
    {
        var before = WorldPassConsistencyAuditor.Audit();
        var dev = new LayoutRecordingDevice();
        var p = new WorldRenderPipeline(dev);
        p.Initialize(dev, null, 640, 480);
        p.Dispose();
        var after = WorldPassConsistencyAuditor.Audit();
        AssertTrue(before.IsConsistent && after.IsConsistent, "两次静态审计都应一致。");
        AssertEqual(before.Divergences.Count, after.Divergences.Count, "差异数不应随生命周期变化。");
        AssertEqual(before.Describe(), after.Describe(), "诊断文本应确定性一致。");
        AssertTrue(p.BindingConsistency != null, "Dispose 后既有审计结果仍可读取。");
        AssertEqual(19, WorldPassConsistencyContract.Entries.Length, "契约表不受生命周期影响。");
    }
}
