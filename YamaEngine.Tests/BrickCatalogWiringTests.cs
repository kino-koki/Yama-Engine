// 由 scripts/gen_brick_kit.py 生成；全目录装配链回归（纯 CPU、有界、无 GPU/网络/Sleep）。
using System;
using System.Collections.Generic;
using YamaEngine.Bricks;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class BrickCatalogWiringTests
{

    public static void TestWiringCatalogShape()
    {
        AssertEqual(2400, BrickCatalogWiring.ComponentCount, "目录组件数");
        AssertEqual(12, BrickCatalogWiring.DomainCount, "域数");
        AssertEqual(10, BrickCatalogWiring.VariantCount, "变体数");
        var kinds = BrickCatalogWiring.AllKinds();
        AssertEqual(2400, kinds.Length, "语义名数组长度");
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < kinds.Length; i++) AssertTrue(seen.Add(kinds[i]), "语义名不应重复");
        AssertTrue(BrickCatalogWiring.Create("__unknown__") == null, "未知名应返回 null");
        AssertTrue(BrickCatalogWiring.Create(null!) == null, "null 应返回 null");
    }

    public static void TestWiringEveryComponentExecutable()
    {
        var kinds = BrickCatalogWiring.AllKinds();
        var ledger = new BrickBudgetLedger();
        string reason;
        for (int i = 0; i < kinds.Length; i++)
        {
            var c = BrickCatalogWiring.Create(kinds[i]);
            AssertTrue(c != null, "应可创建: " + kinds[i]);
            AssertEqual(kinds[i], c!.ComponentKind, "类型名应与目录一致: " + kinds[i]);
            AssertTrue(c.Validate(out reason), "默认字段应通过校验: " + kinds[i] + " / " + reason);
            var w = new BrickWriter();
            c.SerializeTo(w);
            AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段: " + kinds[i]);
            var r = new BrickReader(w.ToString());
            var d = BrickCatalogWiring.Create(kinds[i])!;
            d.DeserializeFrom(r);
            AssertTrue(d.Validate(out reason), "往返后应通过校验: " + kinds[i] + " / " + reason);
            ledger.Record(c.EstimateCost());
        }
        AssertEqual(2400, ledger.Entries, "预算账本应登记全部组件");
        AssertEqual(200160, ledger.TotalTicks, "登记 ticks 合计应与目录一致");
        AssertEqual(197760, ledger.TotalManagedBytes, "登记托管字节合计应一致");
        AssertEqual(34560, ledger.TotalAllocBytes, "登记分配字节合计应一致");
    }

    public static void TestWiringRegisteredBudgetAndDiagnostics()
    {
        var b = BrickCatalogWiring.RegisteredBudget();
        AssertEqual(200160, b.CpuTicks, "登记 ticks");
        AssertEqual(197760, b.ManagedBytes, "登记托管字节");
        AssertEqual(34560, b.AllocBytes, "登记分配字节");
        var text = BrickCatalogWiring.Diagnostics();
        AssertTrue(text.Contains("components=2400"), "诊断应含组件数");
        var d = BrickCatalogWiring.DomainCounts();
        AssertEqual(12, d.Count, "域计数表大小");
    }

    public static void TestWiringAttach_Transform()
    {
        var scene = new BrickScene();
        var e = scene.Create("Transform");
        AssertEqual(1, BrickCatalogWiring.AttachTo(e, "BkTraPositionCompact"), "应挂载 1 个组件");
        AssertEqual(76, e.TotalCost().CpuTicks, "实体预算应等于登记值");
        AssertEqual(1, scene.CountOf(typeof(global::YamaEngine.Bricks.Transform.BkTraPositionCompact)), "场景查询应命中");
        AssertTrue(BrickDiagnostics.Describe(scene).Contains("entities=1"), "诊断可解析");
    }

    public static void TestWiringAttach_Rendering()
    {
        var scene = new BrickScene();
        var e = scene.Create("Rendering");
        AssertEqual(1, BrickCatalogWiring.AttachTo(e, "BkRenMeshCompact"), "应挂载 1 个组件");
        AssertEqual(69, e.TotalCost().CpuTicks, "实体预算应等于登记值");
        AssertEqual(1, scene.CountOf(typeof(global::YamaEngine.Bricks.Rendering.BkRenMeshCompact)), "场景查询应命中");
        AssertTrue(BrickDiagnostics.Describe(scene).Contains("entities=1"), "诊断可解析");
    }

    public static void TestWiringAttach_Physics()
    {
        var scene = new BrickScene();
        var e = scene.Create("Physics");
        AssertEqual(1, BrickCatalogWiring.AttachTo(e, "BkPhyRigidBodyCompact"), "应挂载 1 个组件");
        AssertEqual(70, e.TotalCost().CpuTicks, "实体预算应等于登记值");
        AssertEqual(1, scene.CountOf(typeof(global::YamaEngine.Bricks.Physics.BkPhyRigidBodyCompact)), "场景查询应命中");
        AssertTrue(BrickDiagnostics.Describe(scene).Contains("entities=1"), "诊断可解析");
    }

    public static void TestWiringAttach_Audio()
    {
        var scene = new BrickScene();
        var e = scene.Create("Audio");
        AssertEqual(1, BrickCatalogWiring.AttachTo(e, "BkAudSourceCompact"), "应挂载 1 个组件");
        AssertEqual(80, e.TotalCost().CpuTicks, "实体预算应等于登记值");
        AssertEqual(1, scene.CountOf(typeof(global::YamaEngine.Bricks.Audio.BkAudSourceCompact)), "场景查询应命中");
        AssertTrue(BrickDiagnostics.Describe(scene).Contains("entities=1"), "诊断可解析");
    }

    public static void TestWiringAttach_AI()
    {
        var scene = new BrickScene();
        var e = scene.Create("AI");
        AssertEqual(1, BrickCatalogWiring.AttachTo(e, "BkAIxBehaviorCompact"), "应挂载 1 个组件");
        AssertEqual(82, e.TotalCost().CpuTicks, "实体预算应等于登记值");
        AssertEqual(1, scene.CountOf(typeof(global::YamaEngine.Bricks.AI.BkAIxBehaviorCompact)), "场景查询应命中");
        AssertTrue(BrickDiagnostics.Describe(scene).Contains("entities=1"), "诊断可解析");
    }

    public static void TestWiringAttach_UI()
    {
        var scene = new BrickScene();
        var e = scene.Create("UI");
        AssertEqual(1, BrickCatalogWiring.AttachTo(e, "BkUIxPanelCompact"), "应挂载 1 个组件");
        AssertEqual(74, e.TotalCost().CpuTicks, "实体预算应等于登记值");
        AssertEqual(1, scene.CountOf(typeof(global::YamaEngine.Bricks.UI.BkUIxPanelCompact)), "场景查询应命中");
        AssertTrue(BrickDiagnostics.Describe(scene).Contains("entities=1"), "诊断可解析");
    }

    public static void TestWiringAttach_Gameplay()
    {
        var scene = new BrickScene();
        var e = scene.Create("Gameplay");
        AssertEqual(1, BrickCatalogWiring.AttachTo(e, "BkGamHealthCompact"), "应挂载 1 个组件");
        AssertEqual(77, e.TotalCost().CpuTicks, "实体预算应等于登记值");
        AssertEqual(1, scene.CountOf(typeof(global::YamaEngine.Bricks.Gameplay.BkGamHealthCompact)), "场景查询应命中");
        AssertTrue(BrickDiagnostics.Describe(scene).Contains("entities=1"), "诊断可解析");
    }

    public static void TestWiringAttach_Network()
    {
        var scene = new BrickScene();
        var e = scene.Create("Network");
        AssertEqual(1, BrickCatalogWiring.AttachTo(e, "BkNetReplicateCompact"), "应挂载 1 个组件");
        AssertEqual(74, e.TotalCost().CpuTicks, "实体预算应等于登记值");
        AssertEqual(1, scene.CountOf(typeof(global::YamaEngine.Bricks.Network.BkNetReplicateCompact)), "场景查询应命中");
        AssertTrue(BrickDiagnostics.Describe(scene).Contains("entities=1"), "诊断可解析");
    }

    public static void TestWiringAttach_Animation()
    {
        var scene = new BrickScene();
        var e = scene.Create("Animation");
        AssertEqual(1, BrickCatalogWiring.AttachTo(e, "BkAniClipCompact"), "应挂载 1 个组件");
        AssertEqual(82, e.TotalCost().CpuTicks, "实体预算应等于登记值");
        AssertEqual(1, scene.CountOf(typeof(global::YamaEngine.Bricks.Animation.BkAniClipCompact)), "场景查询应命中");
        AssertTrue(BrickDiagnostics.Describe(scene).Contains("entities=1"), "诊断可解析");
    }

    public static void TestWiringAttach_Vfx()
    {
        var scene = new BrickScene();
        var e = scene.Create("Vfx");
        AssertEqual(1, BrickCatalogWiring.AttachTo(e, "BkVfxEmitterCompact"), "应挂载 1 个组件");
        AssertEqual(70, e.TotalCost().CpuTicks, "实体预算应等于登记值");
        AssertEqual(1, scene.CountOf(typeof(global::YamaEngine.Bricks.Vfx.BkVfxEmitterCompact)), "场景查询应命中");
        AssertTrue(BrickDiagnostics.Describe(scene).Contains("entities=1"), "诊断可解析");
    }

    public static void TestWiringAttach_World()
    {
        var scene = new BrickScene();
        var e = scene.Create("World");
        AssertEqual(1, BrickCatalogWiring.AttachTo(e, "BkWorChunkCompact"), "应挂载 1 个组件");
        AssertEqual(81, e.TotalCost().CpuTicks, "实体预算应等于登记值");
        AssertEqual(1, scene.CountOf(typeof(global::YamaEngine.Bricks.World.BkWorChunkCompact)), "场景查询应命中");
        AssertTrue(BrickDiagnostics.Describe(scene).Contains("entities=1"), "诊断可解析");
    }

    public static void TestWiringAttach_Diagnostics()
    {
        var scene = new BrickScene();
        var e = scene.Create("Diagnostics");
        AssertEqual(1, BrickCatalogWiring.AttachTo(e, "BkDiaCounterCompact"), "应挂载 1 个组件");
        AssertEqual(83, e.TotalCost().CpuTicks, "实体预算应等于登记值");
        AssertEqual(1, scene.CountOf(typeof(global::YamaEngine.Bricks.Diagnostics.BkDiaCounterCompact)), "场景查询应命中");
        AssertTrue(BrickDiagnostics.Describe(scene).Contains("entities=1"), "诊断可解析");
    }

    public static void TestWiringAttachBatchAndUnknown()
    {
        var scene = new BrickScene();
        var e = scene.Create("batch");
        AssertEqual(0, BrickCatalogWiring.AttachTo(e, "__bad__"), "未知名不应挂载");
        AssertEqual(0, e.ComponentCount, "实体应为空");
        AssertEqual(0, BrickCatalogWiring.AttachTo(null!, "x"), "空实体应安全返回");
        AssertEqual(0, BrickCatalogWiring.AttachTo(e, (string[])null!), "空数组应安全返回");
    }

}
