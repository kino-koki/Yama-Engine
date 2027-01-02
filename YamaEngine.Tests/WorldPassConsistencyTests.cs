// WorldPassConsistencyTests.cs — 资源规格表 / Pass 接线表 / RenderGraph 声明表
// 交叉一致性审计与差异契约的深度回归。
// 覆盖: 契约自洽与零差异终局 / 三方资源集合分区 / 14 个同名资源格式 /
//       零差异按类别与按 Pass 精确分布 / 具体差异键 / IsConsistent 与诊断文本 /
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

    /// <summary>契约自洽、零差异终局、按类别与按 Pass 的精确计数。</summary>
    public static void TestContractValidateAndCounts()
    {
        AssertTrue(WorldPassConsistencyContract.Validate(out string err), "内置契约应自洽: " + err);
        AssertEqual("", err, "自洽时错误信息应为空。");
        AssertEqual(0, WorldPassConsistencyContract.Entries.Length, "零差异终局下契约应为 0 条。");
        AssertEqual(0, WorldPassConsistencyContract.CountByCategory(
            WorldPassConsistencyCategory.ReadOnlyInBinding), "ReadOnlyInBinding 应为 0 条。");
        AssertEqual(0, WorldPassConsistencyContract.CountByCategory(
            WorldPassConsistencyCategory.ReadOnlyInGraph), "ReadOnlyInGraph 应为 0 条。");
        AssertEqual(0, WorldPassConsistencyContract.CountByCategory(
            WorldPassConsistencyCategory.WriteOnlyInBinding), "WriteOnlyInBinding 应为 0 条。");
        AssertEqual(0, WorldPassConsistencyContract.CountByCategory(
            WorldPassConsistencyCategory.WriteOnlyInGraph), "WriteOnlyInGraph 应为 0 条。");
        AssertEqual(0, WorldPassConsistencyContract.CountByCategory(
            WorldPassConsistencyCategory.AccessMismatch), "全部 access 类型差异已收敛，AccessMismatch 应为 0 条。");
        AssertEqual(0, WorldPassConsistencyContract.CountByPass("SSAO"), "SSAO 深度输入收敛后应为 0 条。");
        AssertEqual(0, WorldPassConsistencyContract.CountByPass("Deferred Lighting"), "延迟光照 3 条应已全部收敛。");
        AssertEqual(0, WorldPassConsistencyContract.CountByPass("Post Process"), "后处理 5 条应已全部收敛。");
        AssertEqual(0, WorldPassConsistencyContract.CountByPass("UI Composite"), "UI 3 条应已全部收敛。");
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

    /// <summary>三方资源集合分区精确：14 / 14 / 14，共享 14，两侧专有 0 / 0。</summary>
    public static void TestAuditStructuralCounts()
    {
        var r = WorldPassConsistencyAuditor.Audit();
        AssertEqual(14, r.LayoutResourceCount, "布局表应有 14 张纹理。");
        AssertEqual(14, r.GraphResourceCount, "图声明表应有 14 个资源。");
        AssertEqual(14, r.BindingResourceCount, "绑定表应引用 14 张纹理。");
        AssertEqual(14, r.SharedResources.Count, "同名共享资源应为 14 个。");
        AssertEqual(0, r.LayoutOnlyResources.Count, "布局侧专有应清空为 0 个。");
        AssertEqual(0, r.GraphOnlyResources.Count, "图声明侧专有应清空为 0 个。");
        AssertEqual(9, r.MatchedPasses, "应配对 9 个 Pass。");
        AssertEqual(9, r.ExpectedPasses, "期望 Pass 数应为 9。");
        AssertEqual(0, r.ContractCount, "零差异终局下应使用 0 条契约。");
        AssertTrue(r.ContractValid, "内置契约应自洽。");
        AssertEqual(0, r.OrphanBindingResources.Count, "绑定表不应引用布局表之外的纹理。");
        AssertEqual(0, r.ResourceSetMismatches.Count, "资源集合分区应与期望完全一致。");
        AssertTrue(r.IsConsistent, "内置契约下审计应一致。");
    }

    /// <summary>14 个同名资源的格式必须逐项一致，且格式漂移数为 0。</summary>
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
        AssertEqual(14, WorldPassConsistencyContract.ExpectedSharedResources.Length,
            "期望共享集合应为 14 个。");
    }

    /// <summary>零差异按类别、按 Pass 的精确分布与若干具体键。</summary>
    public static void TestAuditDivergencesExact()
    {
        var r = WorldPassConsistencyAuditor.Audit();
        AssertEqual(0, r.Divergences.Count, "应计算出 0 条差异。");
        int[] expectedByCat = { 0, 0, 0, 0, 0 };
        for (int i = 0; i < expectedByCat.Length; i++)
            AssertEqual(expectedByCat[i], r.GetCount((WorldPassConsistencyCategory)i),
                "类别 " + i + " 的条数应精确。");
        string[] passes = { "Z-Prepass", "Shadow Map", "GeometryBuffer", "SSAO",
                            "Deferred Lighting", "Forward Pass", "Translucency",
                            "Post Process", "UI Composite" };
        int[] expectedByPass = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        int sum = 0;
        for (int i = 0; i < passes.Length; i++)
        {
            int n = r.GetCountByPass(passes[i]);
            AssertEqual(expectedByPass[i], n, passes[i] + " 的差异条数应精确。");
            sum += n;
        }
        AssertEqual(0, sum, "逐 Pass 条数之和应为 0。");

        AssertTrue(!r.Contains(Key("SSAO", WorldPassConsistencyCategory.ReadOnlyInBinding,
            "DepthBuffer_ZPre")), "SSAO 绑定侧深度差异应已收敛。");
        AssertTrue(!r.Contains(Key("SSAO", WorldPassConsistencyCategory.ReadOnlyInGraph,
            "DepthBuffer")), "SSAO 图声明侧深度差异应已收敛。");
        AssertTrue(!r.Contains(Key("UI Composite", WorldPassConsistencyCategory.WriteOnlyInGraph,
            "BackBuffer")), "UI 的 BackBuffer 差异应随资源退场收敛。");
        AssertTrue(!r.Contains(Key("Deferred Lighting", WorldPassConsistencyCategory.ReadOnlyInGraph,
            "ShadowAtlas")), "延迟光照的 ShadowAtlas 差异应已收敛。");
        AssertTrue(!r.Contains(Key("UI Composite", WorldPassConsistencyCategory.WriteOnlyInBinding,
            "SceneColor_LDR")), "UI 的 LDR 写差异应已收敛。");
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
        foreach (var key in new[] { "passConsistency", "consistent=True", "shared=14",
                                   "layoutOnly=0", "graphOnly=0", "layout/graph/binding=14/14/14",
                                   "matched=9/9", "divergences=0", "byCat=[0,0,0,0,0]",
                                   "contract=0", "undeclared=0", "stale=0", "fmtMismatch=0",
                                   "orphan=0", "setMismatch=0" })
            AssertTrue(d.Contains(key, StringComparison.Ordinal), "诊断文本应含: " + key);
    }

    /// <summary>
    /// 零差异终局下空契约与内置契约完全等价：审计一致、无未登记差异。
    /// 契约机制的拦截能力不依赖"当前有差异"，由
    /// pass_consistency_gate 的基线比对与下方虚构条目守卫共同保证。
    /// </summary>
    public static void TestEmptyContractExposesAllDivergences()
    {
        var r = WorldPassConsistencyAuditor.Audit(Array.Empty<WorldPassConsistencyContractEntry>());
        AssertEqual(0, r.ContractCount, "契约数应为 0。");
        AssertTrue(r.ContractValid, "空契约自身是自洽的。");
        AssertEqual(0, r.Divergences.Count, "零差异终局下实际差异应为 0 条。");
        AssertEqual(0, r.UndeclaredDivergences.Count, "不应有未登记差异。");
        AssertEqual(0, r.StaleContractEntries.Count, "不应有陈旧条目。");
        AssertTrue(r.IsConsistent, "零差异下空契约审计应一致。");
        AssertEqual(WorldPassConsistencyAuditor.Audit().Describe(), r.Describe(),
            "空契约与内置契约的诊断文本应完全一致。");
        AssertTrue(r.Describe().Contains("undeclared=0", StringComparison.Ordinal),
            "诊断文本应显示 0 条未登记。");
    }

    /// <summary>追加虚构契约条目被判陈旧。</summary>
    public static void TestStaleContractEntry()
    {
        var list = new List<WorldPassConsistencyContractEntry>(WorldPassConsistencyContract.Entries)
        {
            Entry("Z-Prepass", WorldPassConsistencyCategory.AccessMismatch, "虚构资源")
        };
        var r = WorldPassConsistencyAuditor.Audit(list);
        AssertEqual(1, r.ContractCount, "契约数应为 1。");
        AssertEqual(0, r.UndeclaredDivergences.Count, "不应有未登记差异。");
        AssertEqual(1, r.StaleContractEntries.Count, "虚构条目应被判陈旧。");
        AssertTrue(!r.IsConsistent, "陈旧条目应让审计不一致。");
        AssertTrue(r.Describe().Contains("stale=1", StringComparison.Ordinal),
            "诊断文本应显示 1 条陈旧。");
    }

    /// <summary>
    /// 零差异终局下契约模块的空集行为守卫：空契约表自洽、Find/计数 API 全部
    /// 返回空集语义，且任何"多余契约条目"仍会被判陈旧并翻转一致结论——
    /// 证明收敛到 0 条并不等于门禁失效。
    /// </summary>
    public static void TestMissingContractEntry()
    {
        var r = WorldPassConsistencyAuditor.Audit(new List<WorldPassConsistencyContractEntry>());
        AssertEqual(0, r.ContractCount, "契约数应为 0。");
        AssertTrue(r.IsConsistent, "零差异下空契约表审计应一致。");
        AssertTrue(WorldPassConsistencyContract.Validate(out string err),
            "空契约表应自洽: " + err);
        AssertTrue(WorldPassConsistencyContract.Find(
            Key("Z-Prepass", WorldPassConsistencyCategory.ReadOnlyInBinding, "X")) == null,
            "空契约表按任意键都应查不到条目。");
        AssertEqual(0, WorldPassConsistencyContract.CountByCategory(
            WorldPassConsistencyCategory.ReadOnlyInBinding), "空契约表类别计数应为 0。");
        AssertEqual(0, WorldPassConsistencyContract.CountByPass("UI Composite"),
            "空契约表按 Pass 计数应为 0。");

        // 多余条目守卫：即便当前零差异，凭空登记一条契约也会立刻被判陈旧。
        var extra = new List<WorldPassConsistencyContractEntry>
        {
            Entry("Z-Prepass", WorldPassConsistencyCategory.AccessMismatch, "虚构资源")
        };
        var r2 = WorldPassConsistencyAuditor.Audit(extra);
        AssertEqual(1, r2.StaleContractEntries.Count, "多余契约条目应被判陈旧。");
        AssertTrue(!r2.IsConsistent, "多余契约条目应让审计不一致。");
        AssertEqual(0, r2.Divergences.Count, "真实差异仍应为 0 条。");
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

    /// <summary>三组期望集合内容精确且有序（零差异终局下两侧专有集合均为空）。</summary>
    public static void TestExpectedResourceSetsExact()
    {
        var shared = WorldPassConsistencyContract.ExpectedSharedResources;
        AssertEqual(14, shared.Length, "共享集合应为 14 个。");
        AssertEqual("DepthBuffer", shared[0], "共享集合首项应为 DepthBuffer。");
        AssertEqual("PostProcess_Bloom", shared[7], "第 8 项应为 PostProcess_Bloom。");
        AssertEqual("PostProcess_HalfRes", shared[8], "第 9 项应为 PostProcess_HalfRes。");
        AssertEqual("PostProcess_Temp", shared[9], "第 10 项应为 PostProcess_Temp。");
        AssertEqual("Translucency_Output", shared[13], "共享集合末项应为 Translucency_Output。");
        var lo = WorldPassConsistencyContract.ExpectedLayoutOnlyResources;
        AssertEqual(0, lo.Length, "布局侧专有应已清空。");
        var go = WorldPassConsistencyContract.ExpectedGraphOnlyResources;
        AssertEqual(0, go.Length, "图声明侧专有应已清空。");

        var r = WorldPassConsistencyAuditor.Audit();
        for (int i = 0; i < shared.Length; i++)
            AssertEqual(shared[i], r.SharedResources[i], "共享集合第 " + i + " 项应一致。");
        AssertEqual(0, r.LayoutOnlyResources.Count, "审计结果的布局侧专有应为 0 个。");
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
        AssertEqual(0, r.Divergences.Count, "应拿到 0 条差异。");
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
        AssertEqual(0, WorldPassConsistencyContract.Entries.Length, "契约表不受生命周期影响。");
    }
}
