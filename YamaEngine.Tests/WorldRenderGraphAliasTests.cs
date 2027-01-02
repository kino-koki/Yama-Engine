// WorldRenderGraphAliasTests.cs — RenderGraph 生命周期感知瞬态资源内存别名深度回归
// 覆盖: 真实 9 Pass 图别名计划精确 / 组内不重叠与物理描述兼容 / 导入与持久资源排除 /
//       Execute 每组只分配一个物理资源 / 帧末归还与跨帧池复用 / 规格变化不误复用 /
//       Dispose 精确释放 / Reset 重建确定性。
// 全部纯 CPU 确定性：编译期别名组不持有 RHI 实例，Execute 用 RHI 替身设备与命令表。
using System;
using System.Collections.Generic;
using System.Linq;
using YamaEngine.Rendering;
using YamaEngine.RHI;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class WorldRenderGraphAliasTests
{
    private static WorldRenderContext Ctx(int w = 800, int h = 600)
        => new() { RenderWidth = w, RenderHeight = h, ScreenWidth = w, ScreenHeight = h };

    private static string GroupNames(RenderGraphAliasGroup g)
        => string.Join(",", g.Handles.Select(h => HandleName(h)));

    private static string HandleName(RenderGraphResourceHandle h)
    {
        // 句柄 Index 与声明表/图内资源描述顺序一致；优先用编译组里的 Desc 名，
        // 这里按声明表资源名解析，真实图的资源全部来自该表。
        return h.Index >= 0 && h.Index < WorldRenderGraphResourceTable.Resources.Length
            ? WorldRenderGraphResourceTable.Resources[h.Index].Name : "<" + h.Index + ">";
    }

    /// <summary>
    /// 真实 9 Pass 图：14 个瞬态资源收敛成 12 个物理别名组（复用 2 个），
    /// 逐组的成员、首末 Pass 与复用数精确，且内存统计内部自洽。
    /// </summary>
    public static void TestRealGraphAliasPlanExact()
    {
        var r = WorldRenderGraphResourceBinder.BuildGraph(Ctx()).Graph.Compile();
        AssertTrue(r.IsValid, "真实图应编译成功。");
        AssertEqual(14, r.Lifetimes.Count, "应有 14 个生命周期。");
        AssertEqual(14, r.AliasGroupByHandle.Count, "14 个瞬态句柄都应映射到别名组。");
        AssertEqual(12, r.AliasGroups.Count, "应收敛为 12 个物理别名组。");
        AssertEqual(2, r.AliasGroups.Sum(g => g.ReusedCount), "应有 2 个别名复用。");
        AssertEqual(r.AliasGroups.Count, r.Stats.AliasGroupCount, "Stats 组数应一致。");
        AssertEqual(2, r.Stats.AliasedResourceCount, "Stats 复用数应一致。");

        string[][] expected =
        {
            new[] { "DepthBuffer_ZPre" },
            new[] { "GeometryBuffer_MotionVectors" },
            new[] { "GeometryBuffer_Albedo", "SceneColor_HDR" },
            new[] { "GeometryBuffer_Normal" },
            new[] { "GeometryBuffer_Specular", "SceneColor_LDR" },
            new[] { "DepthBuffer" },
            new[] { "SSAO_Output" },
            new[] { "Lighting_Output" },
            new[] { "Translucency_Output" },
            new[] { "PostProcess_HalfRes" },
            new[] { "PostProcess_Bloom" },
            new[] { "PostProcess_Temp" }
        };
        int[][] intervals =
        {
            new[] { 0, 3 }, new[] { 1, 1 }, new[] { 1, 7 }, new[] { 1, 4 },
            new[] { 1, 8 }, new[] { 1, 6 }, new[] { 3, 4 }, new[] { 4, 5 },
            new[] { 6, 8 }, new[] { 7, 7 }, new[] { 7, 7 }, new[] { 7, 7 }
        };
        for (int i = 0; i < expected.Length; i++)
        {
            var g = r.AliasGroups[i];
            AssertEqual(i, g.Index, "组序号应连续。");
            AssertEqual(expected[i].Length, g.Handles.Count, "第 " + i + " 组成员数应精确。");
            AssertEqual(string.Join(",", expected[i]), GroupNames(g),
                "第 " + i + " 组成员应精确。");
            AssertEqual(intervals[i][0], g.FirstPass, "第 " + i + " 组首用 Pass 应精确。");
            AssertEqual(intervals[i][1], g.LastPass, "第 " + i + " 组末用 Pass 应精确。");
            AssertEqual(expected[i].Length - 1, g.ReusedCount, "第 " + i + " 组复用数应精确。");
            AssertTrue(g.EstimatedBytes > 0, "第 " + i + " 组字节估计应为正。");
            AssertTrue(g.Describe().Contains("alias#" + i, StringComparison.Ordinal),
                "Describe 应含组序号。");
            AssertEqual(g.Describe(), g.ToString(), "ToString 应与 Describe 一致。");
            foreach (var h in g.Handles)
            {
                AssertTrue(h.IsValid, "组内句柄应有效。");
                AssertEqual(i, r.AliasGroupByHandle[h], "句柄应反查回本组。");
            }
        }
        AssertEqual(12, r.AliasGroups.Select(g => g.PoolKey).Distinct().Count(),
            "各组池键应互不相同。");

        // 内存统计：Raw = 逐资源之和 = sum(组字节 * 成员数)；别名后 = sum(组字节)。
        long rawFromGroups = r.AliasGroups.Sum(g => g.EstimatedBytes * g.Handles.Count);
        long aliasedFromGroups = r.AliasGroups.Sum(g => g.EstimatedBytes);
        AssertEqual(rawFromGroups, r.RawEstimatedMemoryBytes, "未别名内存应按逐资源精确复算。");
        AssertEqual(aliasedFromGroups, r.EstimatedMemoryBytes, "别名后内存应按组精确复算。");
        AssertTrue(r.EstimatedMemoryBytes < r.RawEstimatedMemoryBytes,
            "别名后内存估计应严格小于逐资源分配。");
        AssertEqual(r.RawEstimatedMemoryBytes, r.Stats.RawEstimatedMemoryBytes,
            "Stats 应暴露未别名内存。");
        AssertEqual(r.EstimatedMemoryBytes, r.Stats.EstimatedMemoryBytes,
            "Stats 应暴露别名后内存。");
    }

    /// <summary>
    /// 别名安全性不变量：组内任意两成员生命周期不重叠、物理描述完全兼容，
    /// 全部句柄唯一且恰好覆盖所有非导入非持久生命周期。
    /// </summary>
    public static void TestAliasGroupsNeverOverlapAndAreCompatible()
    {
        var r = WorldRenderGraphResourceBinder.BuildGraph(Ctx(640, 480)).Graph.Compile();
        var lifeByHandle = r.Lifetimes.ToDictionary(l => l.Handle);
        var all = new HashSet<RenderGraphResourceHandle>();
        foreach (var g in r.AliasGroups)
        {
            foreach (var h in g.Handles)
            {
                AssertTrue(all.Add(h), "句柄不应出现在多个别名组。");
                var lt = lifeByHandle[h];
                AssertTrue(!lt.IsImported && !lt.IsPersistent, "别名组只应含瞬态资源。");
                AssertTrue(lt.FirstPass >= g.FirstPass && lt.LastPass <= g.LastPass,
                    "成员生命周期应落在组区间内。");
                AssertEqual(r.AliasGroupByHandle[h], g.Index, "成员句柄应反查回本组。");
            }
            for (int i = 0; i < g.Handles.Count; i++)
                for (int j = i + 1; j < g.Handles.Count; j++)
                {
                    var a = lifeByHandle[g.Handles[i]];
                    var b = lifeByHandle[g.Handles[j]];
                    AssertTrue(a.LastPass < b.FirstPass || b.LastPass < a.FirstPass,
                        "同组任意两成员生命周期不得重叠。");
                }
            AssertEqual(g.Handles.Count - 1, g.ReusedCount, "复用数应等于成员数减一。");
            AssertEqual(HandleName(g.Handles[0]), g.Desc.Name, "组代表描述应来自首个成员。");
            AssertTrue(g.PoolKey.Contains(g.Desc.Format.ToString(), StringComparison.Ordinal),
                "池键应包含格式规格。");
            AssertTrue(g.PoolKey.Contains(
                g.Desc.Width + "x" + g.Desc.Height, StringComparison.Ordinal),
                "池键应包含尺寸规格。");
            AssertTrue(g.FirstPass == lifeByHandle[g.Handles[0]].FirstPass,
                "组首用 Pass 应等于首个成员的首用 Pass。");
            AssertTrue(g.LastPass == lifeByHandle[g.Handles[^1]].LastPass,
                "组末用 Pass 应等于末个成员的末用 Pass。");
        }
        var transient = r.Lifetimes.Where(l => !l.IsImported && !l.IsPersistent)
            .Select(l => l.Handle).ToHashSet();
        AssertTrue(all.SetEquals(transient), "别名组句柄集合应恰好覆盖全部瞬态资源。");
        AssertEqual(transient.Count - r.AliasGroups.Count, r.Stats.AliasedResourceCount,
            "复用数应等于瞬态数减组数。");
    }

    /// <summary>
    /// 导入资源（外部管理生命周期）与持久资源不进入别名组，也不得被 Dispose 释放。
    /// </summary>
    public static void TestImportedAndPersistentResourcesExcluded()
    {
        var dev = new LayoutRecordingDevice();
        var graph = new RenderGraph(dev, "ImportAlias");
        var external = dev.CreateTexture(new RHITextureDesc
        {
            Dimension = RHIResourceDimension.Texture2D,
            Format = RHIFormat.R8G8B8A8_UNorm, Width = 8, Height = 8,
            DepthOrArraySize = 1, MipLevels = 1, SampleCount = 1
        }, "External");
        var imported = graph.ImportResource("External", external);
        var persistent = graph.CreateResource(new RenderGraphResourceDesc
        {
            Name = "History", Type = RenderGraphResourceType.Texture2D,
            Format = RHIFormat.R8G8B8A8_UNorm, Width = 8, Height = 8,
            DepthOrArraySize = 1, MipLevels = 1, SampleCount = 1,
            Flags = RenderGraphResourceFlags.Persistent | RenderGraphResourceFlags.ShaderResource
        });
        var t1 = graph.CreateResource(RenderGraphResourceDesc.Texture2D(
            "T1", RHIFormat.R8G8B8A8_UNorm, 8, 8));
        var t2 = graph.CreateResource(RenderGraphResourceDesc.Texture2D(
            "T2", RHIFormat.R8G8B8A8_UNorm, 8, 8));

        graph.AddPass("P0", RenderGraphPassType.Render)
            .Write(t1, RenderGraphResourceAccess.RenderTarget)
            .Write(persistent, RenderGraphResourceAccess.RenderTarget);
        graph.AddPass("P1", RenderGraphPassType.Render)
            .Read(t1).Write(t2, RenderGraphResourceAccess.RenderTarget)
            .Write(imported, RenderGraphResourceAccess.RenderTarget);
        graph.AddPass("P2", RenderGraphPassType.Render)
            .Read(t2).SetHasSideEffects();

        var r = graph.Compile();
        AssertTrue(r.IsValid, "含导入/持久资源的图应编译成功。");
        AssertEqual(4, r.Lifetimes.Count, "4 个资源都应有生命周期。");
        AssertTrue(r.Lifetimes.Any(l => l.Handle == imported && l.IsImported),
            "导入资源生命周期应标记 IsImported。");
        AssertTrue(r.Lifetimes.Any(l => l.Handle == persistent && l.IsPersistent),
            "持久资源生命周期应标记 IsPersistent。");
        AssertTrue(!r.AliasGroupByHandle.ContainsKey(imported), "导入资源不应进入别名映射。");
        AssertTrue(!r.AliasGroupByHandle.ContainsKey(persistent), "持久资源不应进入别名映射。");
        AssertTrue(!r.AliasGroups.SelectMany(g => g.Handles).Contains(imported),
            "别名组不应含导入资源。");
        AssertTrue(!r.AliasGroups.SelectMany(g => g.Handles).Contains(persistent),
            "别名组不应含持久资源。");
        long raw = r.AliasGroups.Sum(g => g.EstimatedBytes * g.Handles.Count);
        AssertEqual(raw, r.RawEstimatedMemoryBytes, "未别名内存只统计瞬态资源。");

        // Execute 后导入资源仍留在映射中且不会被 Dispose 释放。
        var cmd = new RecordingCommandList();
        graph.Execute(cmd);
        graph.Dispose();
        AssertTrue(dev.DisposedTextureNames.All(n => n != "External"),
            "导入资源不应被 RenderGraph 释放。");
    }

    /// <summary>
    /// Execute 按别名组分配：3 个同规格瞬态资源中 A 与 C 生命周期不重叠，
    /// 收敛成 2 个物理资源；组内两个句柄经 RenderGraphContext 查到同一实例。
    /// </summary>
    public static void TestExecuteAllocatesOnePhysicalPerAliasGroup()
    {
        var dev = new LayoutRecordingDevice();
        var graph = new RenderGraph(dev, "AliasExec");
        var a = graph.CreateResource(RenderGraphResourceDesc.Texture2D(
            "A", RHIFormat.R8G8B8A8_UNorm, 8, 8));
        var b = graph.CreateResource(RenderGraphResourceDesc.Texture2D(
            "B", RHIFormat.R8G8B8A8_UNorm, 8, 8));
        var c = graph.CreateResource(RenderGraphResourceDesc.Texture2D(
            "C", RHIFormat.R8G8B8A8_UNorm, 8, 8));
        var seen = new List<(string Name, RHITexture Tex)>();
        graph.AddPass("P0", RenderGraphPassType.Render)
            .Write(a, RenderGraphResourceAccess.RenderTarget)
            .SetExecute((_, ctx) => seen.Add(("A", ctx.GetTexture(a))));
        graph.AddPass("P1", RenderGraphPassType.Render)
            .Read(a).Write(b, RenderGraphResourceAccess.RenderTarget)
            .SetExecute((_, ctx) => seen.Add(("B", ctx.GetTexture(b))));
        graph.AddPass("P2", RenderGraphPassType.Render)
            .Read(b).Write(c, RenderGraphResourceAccess.RenderTarget)
            .SetHasSideEffects()
            .SetExecute((_, ctx) => seen.Add(("C", ctx.GetTexture(c))));

        var r = graph.Compile();
        AssertTrue(r.IsValid, "最小别名图应编译成功。");
        AssertEqual(3, r.Stats.TransientResourceCount, "应有 3 个瞬态资源。");
        AssertEqual(2, r.AliasGroups.Count, "应收敛成 2 个物理别名组。");
        var aliased = r.AliasGroups.First(g => g.Handles.Count == 2);
        AssertEqual("A,C", string.Join(",", aliased.Handles.Select(h => h.Index == a.Index ? "A" :
            h.Index == c.Index ? "C" : "?")), "A 与 C 应共享物理资源。");

        graph.Execute(new RecordingCommandList());
        AssertEqual(2, dev.CreatedTextures.Count, "只应创建 2 个物理资源（而非逐资源 3 个）。");
        AssertEqual(3, seen.Count, "3 个 Pass 都应执行。");
        var texA = seen.First(x => x.Name == "A").Tex;
        var texB = seen.First(x => x.Name == "B").Tex;
        var texC = seen.First(x => x.Name == "C").Tex;
        AssertTrue(ReferenceEquals(texA, texC), "同组 A/C 应解析到同一物理资源。");
        AssertTrue(!ReferenceEquals(texA, texB), "不同组不应共享物理资源。");
        graph.Dispose();
        AssertEqual(2, dev.DisposedTextureNames.Count, "Dispose 应释放 2 个物理资源各一次。");
    }

    /// <summary>
    /// 帧末归还别名池：连续两次 Execute 不新增物理资源创建，
    /// Dispose 时每个物理资源恰好释放一次。
    /// </summary>
    public static void TestExecuteReusesAliasPoolAcrossFrames()
    {
        var dev = new LayoutRecordingDevice();
        var graph = new RenderGraph(dev, "AliasPool");
        var a = graph.CreateResource(RenderGraphResourceDesc.Texture2D(
            "A", RHIFormat.R8G8B8A8_UNorm, 8, 8));
        var b = graph.CreateResource(RenderGraphResourceDesc.Texture2D(
            "B", RHIFormat.R8G8B8A8_UNorm, 8, 8));
        graph.AddPass("P0", RenderGraphPassType.Render)
            .Write(a, RenderGraphResourceAccess.RenderTarget);
        graph.AddPass("P1", RenderGraphPassType.Render)
            .Read(a).Write(b, RenderGraphResourceAccess.RenderTarget)
            .SetHasSideEffects();
        var r = graph.Compile();
        AssertTrue(r.IsValid, "池复用图应编译成功。");

        var cmd = new RecordingCommandList();
        graph.Execute(cmd);
        int afterFirst = dev.CreatedTextures.Count;
        AssertTrue(afterFirst > 0, "首帧应创建物理资源。");
        graph.Execute(cmd);
        AssertEqual(afterFirst, dev.CreatedTextures.Count,
            "第二帧应完全命中别名池，不再创建物理资源。");
        graph.Dispose();
        AssertEqual(afterFirst, dev.DisposedTextureNames.Count,
            "Dispose 应把池中每个物理资源恰好释放一次。");
    }

    /// <summary>
    /// 池键含完整物理描述：Reset 后重建不同尺寸规格的图不会误复用旧资源；
    /// 旧规格资源仍留在池中，最终由 Dispose 一次性释放。
    /// </summary>
    public static void TestAliasPoolKeyChangesWithSpec()
    {
        var dev = new LayoutRecordingDevice();
        var graph = new RenderGraph(dev, "AliasSpec");
        void Build(int size)
        {
            graph.Reset();
            var a = graph.CreateResource(RenderGraphResourceDesc.Texture2D(
                "A", RHIFormat.R8G8B8A8_UNorm, size, size));
            var b = graph.CreateResource(RenderGraphResourceDesc.Texture2D(
                "B", RHIFormat.R8G8B8A8_UNorm, size, size));
            graph.AddPass("P0", RenderGraphPassType.Render)
                .Write(a, RenderGraphResourceAccess.RenderTarget);
            graph.AddPass("P1", RenderGraphPassType.Render)
                .Read(a).Write(b, RenderGraphResourceAccess.RenderTarget)
                .SetHasSideEffects();
        }
        Build(8);
        var r1 = graph.Compile();
        AssertTrue(r1.IsValid, "首规格图应编译成功。");
        graph.Execute(new RecordingCommandList());
        int afterFirst = dev.CreatedTextures.Count;

        Build(16);
        var r2 = graph.Compile();
        AssertTrue(r2.IsValid, "次规格图应编译成功。");
        AssertTrue(r1.AliasGroups[0].PoolKey != r2.AliasGroups[0].PoolKey,
            "尺寸变化应改变池键。");
        graph.Execute(new RecordingCommandList());
        AssertTrue(dev.CreatedTextures.Count > afterFirst,
            "新规格不应复用旧规格的物理资源。");
        int total = dev.CreatedTextures.Count;
        graph.Dispose();
        AssertEqual(total, dev.DisposedTextureNames.Count,
            "两套规格的物理资源都应由 Dispose 释放。");
    }

    /// <summary>Reset 重建后别名计划逐字确定可复现（成员、区间、池键、内存）。</summary>
    public static void TestAliasPlanIsDeterministic()
    {
        var graph = WorldRenderGraphResourceBinder.BuildGraph(Ctx()).Graph;
        var a = graph.Compile();
        graph.Reset();
        var binder = WorldRenderGraphResourceBinder.Bind(graph, Ctx());
        foreach (var d in WorldRenderGraphResourceTable.Passes)
            binder.DeclarePassResources(graph.AddPass(d.Name, RenderGraphPassType.Render), d.Pass);
        var b = graph.Compile();
        AssertTrue(b.IsValid, "重建后应编译成功。");
        string Plan(RenderGraphCompilationResult r) => string.Join("|", r.AliasGroups.Select(g =>
            g.PoolKey + "[" + g.FirstPass + "," + g.LastPass + "]:" + GroupNames(g)));
        AssertEqual(Plan(a), Plan(b), "别名计划应逐字一致。");
        AssertEqual(a.RawEstimatedMemoryBytes, b.RawEstimatedMemoryBytes, "未别名内存应一致。");
        AssertEqual(a.EstimatedMemoryBytes, b.EstimatedMemoryBytes, "别名后内存应一致。");
        AssertEqual(a.Stats.AliasGroupCount, b.Stats.AliasGroupCount, "组数应一致。");
        AssertEqual(a.Stats.AliasedResourceCount, b.Stats.AliasedResourceCount, "复用数应一致。");
        AssertEqual(a.Stats.BarrierCount, b.Stats.BarrierCount, "屏障数不应被别名影响。");
    }

    /// <summary>
    /// 别名组的物理状态链连续：组内后一成员的首条状态转换，其前态必须等于
    /// 前一成员最后一次转换的后态，而不是被错记为 Common。
    /// 这是"共享物理资源"与"编译期屏障状态追踪"必须配套的正确性守卫。
    /// </summary>
    public static void TestAliasedPhysicalResourceStateChainIsContinuous()
    {
        var r = WorldRenderGraphResourceBinder.BuildGraph(Ctx()).Graph.Compile();
        var all = r.Passes.SelectMany(p => p.Barriers)
            .Where(b => b.Kind == RenderGraphBarrierKind.Transition).ToList();
        int checkedPairs = 0;
        foreach (var g in r.AliasGroups.Where(x => x.Handles.Count > 1))
        {
            for (int i = 1; i < g.Handles.Count; i++)
            {
                var prev = g.Handles[i - 1];
                var cur = g.Handles[i];
                var lastOfPrev = all.Last(b => b.Handle == prev);
                var firstOfCur = all.First(b => b.Handle == cur);
                AssertEqual(lastOfPrev.StateAfter, firstOfCur.StateBefore,
                    g.Describe() + " 组内切换时物理状态链应首尾相接。");
                AssertTrue(firstOfCur.StateBefore != RHIResourceState.Common,
                    g.Describe() + " 复用物理资源不应把前态错记为 Common。");
                checkedPairs++;
            }
        }
        AssertEqual(2, checkedPairs, "真实图应有 2 个别名复用对需要核对。");
        AssertEqual(26, r.Stats.BarrierCount, "屏障总数不应因别名变化。");
        AssertEqual(2, r.Stats.UavBarrierCount, "UAV 屏障数不应因别名变化。");
    }
}
