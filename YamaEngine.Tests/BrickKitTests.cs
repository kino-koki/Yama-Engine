// ════════════════════════════════════════════════════════════════════════
// BrickKitTests.cs — Brick Kit 确定性回归（由 scripts/gen_brick_kit.py 生成）
// 纯 CPU、有界循环、不触网、不碰 GPU、不使用 Sleep；期望值来自 CATALOG。
// 由 XunitAdapter 反射发现 public static void Test*() 并交给 dotnet test 执行。
// ════════════════════════════════════════════════════════════════════════
using System;
using System.Collections.Generic;
using YamaEngine.Bricks;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class BrickKitTests
{

    public static void TestBrickSceneCreateFindDestroy()
    {
        var s = new BrickScene();
        var e = s.Create("block");
        AssertTrue(e.Id > 0, "实体 Id 应为正");
        AssertTrue(s.Find(e.Id) == e, "应可按 Id 找回");
        AssertTrue(s.Count == 1, "场景计数应为 1");
        AssertTrue(s.Destroy(e.Id), "销毁应成功");
        AssertTrue(s.Count == 0, "销毁后计数归零");
        AssertTrue(s.PooledCount == 1, "实体应归还到池中");
    }

    public static void TestBrickScenePoolReuse()
    {
        var s = new BrickScene();
        var a = s.Create("a"); int id = a.Id;
        s.Destroy(id);
        var b = s.Create("b");
        AssertTrue(ReferenceEquals(a, b), "归还后应复用同一实体对象");
        AssertTrue(b.Name == "b", "复用时应重置名称");
    }

    public static void TestBrickWriterReaderRoundtrip()
    {
        var w = new BrickWriter();
        w.Write("f", 1.25f); w.Write("i", -17); w.Write("b", true); w.Write("s", "中文=值");
        AssertEqual(4, w.FieldCount, "写入字段数应为 4");
        var r = new BrickReader(w.ToString());
        AssertTrue(Math.Abs(r.ReadSingle("f", 0f) - 1.25f) < 1e-6, "浮点应往返");
        AssertEqual(-17, r.ReadInt32("i", 0), "整数应往返");
        AssertTrue(r.ReadBool("b", false), "布尔应往返");
        AssertEqual("中文=值", r.ReadString("s", ""), "字符串应往返");
        AssertEqual(99, r.ReadInt32("missing", 99), "缺失键应回落默认值");
    }

    public static void TestBrickChangeSetDrain()
    {
        var cs = new BrickChangeSet();
        AssertTrue(cs.Mark(7), "首次标记应成功");
        AssertTrue(!cs.Mark(7), "重复标记应去重");
        cs.Mark(9);
        AssertEqual(2, cs.Count, "变更集大小应为 2");
        var buf = new List<int>();
        AssertEqual(2, cs.DrainInto(buf), "排空应返回 2");
        AssertEqual(0, cs.Count, "排空后应为空");
        AssertEqual(7, buf[0], "应保持标记顺序");
    }

    public static void TestBrickPoolRentReturn()
    {
        var pool = new BrickPool<BrickWriter>(8);
        var a = pool.Rent();
        AssertEqual(1, pool.Created, "首次租借应创建实例");
        pool.Return(a);
        AssertEqual(1, pool.Available, "归还后应有一项可用");
        var b = pool.Rent();
        AssertTrue(ReferenceEquals(a, b), "应复用池中实例");
        AssertEqual(1, pool.Created, "复用不应增加创建计数");
    }

    public static void TestBrickBatchSchedulerBudgetSlice()
    {
        var s = new BrickBatchScheduler();
        s.BeginFrame(100);
        AssertTrue(s.TryConsume(new BrickCost(40, 0, 0)), "40 应在预算内");
        AssertTrue(s.TryConsume(new BrickCost(40, 0, 0)), "累计 80 仍在预算内");
        AssertTrue(!s.TryConsume(new BrickCost(40, 0, 0)), "累计 120 应超额延期");
        AssertEqual(80, s.UsedTicks, "已用预算应为 80");
        AssertEqual(20, s.RemainingTicks, "剩余预算应为 20");
        AssertEqual(1, s.DeferredCount, "延期数应为 1");
        s.BeginFrame(10);
        AssertEqual(0, s.DeferredCount, "新帧应清零延期计数");
    }

    public static void TestBrickBudgetLedger()
    {
        var l = new BrickBudgetLedger();
        l.Record(new BrickCost(10, 24, 0));
        l.Record(new BrickCost(20, 40, 8));
        AssertEqual(30, l.TotalTicks, "登记 ticks 应累加");
        AssertEqual(64, l.TotalManagedBytes, "登记托管字节应累加");
        AssertEqual(8, l.TotalAllocBytes, "登记分配字节应累加");
        AssertTrue(l.OverBudget(20), "30 > 20 应判超额");
    }

    public static void TestBrickCostVisitorNoClosure()
    {
        var v = new BrickCostVisitor();
        var e = new BrickEntity();
        e.Add(new YamaEngine.Bricks.Transform.BkTraPositionCompact());
        e.Components[0].Accept(v);
        AssertEqual(1, v.Visited, "应访问 1 个组件");
        AssertTrue(v.Ledger.TotalTicks > 0, "预算应被登记");
    }

    public static void TestBrickPrefabCloneIndependence()
    {
        var scene = new BrickScene();
        var prefab = new BrickPrefab("block").With(new YamaEngine.Bricks.Transform.BkTraPositionCompact());
        var a = prefab.Instantiate(scene, "a");
        var b = prefab.Instantiate(scene, "b");
        AssertTrue(!ReferenceEquals(a.Components[0], b.Components[0]), "两实例组件应独立");
        AssertEqual(2, scene.Count, "应创建 2 个实体");
        AssertEqual(1, prefab.Count, "预制体模板数应为 1");
    }

    public static void TestBrickSceneQueryCache()
    {
        var scene = new BrickScene();
        var e = scene.Create("e");
        e.Add(new YamaEngine.Bricks.Transform.BkTraPositionCompact());
        var q1 = scene.Query(typeof(YamaEngine.Bricks.Transform.BkTraPositionCompact));
        var q2 = scene.Query(typeof(YamaEngine.Bricks.Transform.BkTraPositionCompact));
        AssertTrue(ReferenceEquals(q1, q2), "同类型查询应命中同一缓存列表");
        AssertEqual(1, scene.QueryCacheCount, "缓存项应为 1");
        scene.InvalidateQueries();
        AssertEqual(0, scene.QueryCacheCount, "显式失效后应清零");
    }

    public static void TestBrickTickBudgeted()
    {
        var scene = new BrickScene();
        for (int i = 0; i < 10; i++) scene.Create("e" + i).Add(new YamaEngine.Bricks.Transform.BkTraPositionCompact());
        int done = scene.TickBudgeted(typeof(YamaEngine.Bricks.Transform.BkTraPositionCompact), 228);
        AssertEqual(3, done, "预算恰好容纳 3 个组件");
        AssertTrue(scene.LastUsedTicks <= 228, "已用预算不应超额");
    }

    public static void TestBrickDiagnosticsDescribe()
    {
        var scene = new BrickScene();
        scene.Create("e").Add(new YamaEngine.Bricks.Transform.BkTraPositionCompact());
        var text = BrickDiagnostics.Describe(scene);
        AssertTrue(text.Contains("entities=1"), "报告应含实体数");
        var r = new BrickReader(text);
        AssertEqual(1, r.ReadInt32("entities", 0), "报告应可解析");
    }

    public static void TestBrickHotPathCounter()
    {
        var c = new BrickHotPathCounter();
        c.Add(10); c.Add(30); c.Add(20);
        AssertTrue(c.Calls == 3, "调用数应为 3");
        AssertTrue(c.Ticks == 60, "累计 ticks 应为 60");
        AssertTrue(c.Peak == 30, "峰值应为 30");
        AssertTrue(Math.Abs(c.MeanTicks - 20.0) < 1e-9, "均值应为 20");
    }

    public static void TestBrickCursorZeroAllocWalk()
    {
        var arr = new BrickComponent[3];
        for (int i = 0; i < 3; i++) arr[i] = new YamaEngine.Bricks.Transform.BkTraPositionCompact();
        var cur = new BrickCursor(arr);
        int n2 = 0;
        while (cur.MoveNext()) { var c = cur.Current; if (c != null) n2++; }
        AssertEqual(3, n2, "游标应遍历全部 3 项");
    }

    public static void TestBrickEntitySerializeContainsKind()
    {
        var e = new BrickEntity();
        e.Name = "积木";
        e.Add(new YamaEngine.Bricks.Transform.BkTraPositionCompact());
        var text = e.Serialize();
        AssertTrue(text.Contains("kind=BkTraPositionCompact"), "序列化应含组件类型键");
        AssertTrue(text.Contains("name=积木"), "序列化应含实体名");
    }

    public static void TestBrickEntityTotalCost()
    {
        var e = new BrickEntity();
        e.Add(new YamaEngine.Bricks.Transform.BkTraPositionCompact());
        e.Add(new YamaEngine.Bricks.Transform.BkTraPositionCompact());
        AssertEqual(152, e.TotalCost().CpuTicks, "总预算应为两个组件之和");
    }

    public static void TestBrickFillScratch()
    {
        var scene = new BrickScene();
        for (int i = 0; i < 5; i++) scene.Create("e").Add(new YamaEngine.Bricks.Transform.BkTraPositionCompact());
        AssertEqual(5, scene.FillScratch(typeof(YamaEngine.Bricks.Transform.BkTraPositionCompact)), "缓冲区应有 5 项");
        AssertTrue(scene.ScratchAt(0) != null, "缓冲区首项应非空");
    }

    public static void TestBrick_Transform_0Contract()
    {
        var c = new YamaEngine.Bricks.Transform.BkTraPositionCompact();
        AssertEqual("BkTraPositionCompact", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(76, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(0, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Transform_0CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Transform.BkTraPositionCompact();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Transform.BkTraPositionCompact(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Transform_0StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Transform.BkTraPositionCompact();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Transform_137Contract()
    {
        var c = new YamaEngine.Bricks.Transform.BkTraExtentDeterministic();
        AssertEqual("BkTraExtentDeterministic", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(82, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(24, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Transform_137CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Transform.BkTraExtentDeterministic();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Transform.BkTraExtentDeterministic(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Transform_137StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Transform.BkTraExtentDeterministic();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Rendering_0Contract()
    {
        var c = new YamaEngine.Bricks.Rendering.BkRenMeshCompact();
        AssertEqual("BkRenMeshCompact", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(69, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(0, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Rendering_0CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Rendering.BkRenMeshCompact();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Rendering.BkRenMeshCompact(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Rendering_0StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Rendering.BkRenMeshCompact();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Rendering_137Contract()
    {
        var c = new YamaEngine.Bricks.Rendering.BkRenOcclusionDeterministic();
        AssertEqual("BkRenOcclusionDeterministic", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(77, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(24, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Rendering_137CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Rendering.BkRenOcclusionDeterministic();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Rendering.BkRenOcclusionDeterministic(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Rendering_137StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Rendering.BkRenOcclusionDeterministic();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Physics_0Contract()
    {
        var c = new YamaEngine.Bricks.Physics.BkPhyRigidBodyCompact();
        AssertEqual("BkPhyRigidBodyCompact", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(70, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(0, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Physics_0CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Physics.BkPhyRigidBodyCompact();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Physics.BkPhyRigidBodyCompact(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Physics_0StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Physics.BkPhyRigidBodyCompact();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Physics_137Contract()
    {
        var c = new YamaEngine.Bricks.Physics.BkPhySoftBodyDeterministic();
        AssertEqual("BkPhySoftBodyDeterministic", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(90, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(24, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Physics_137CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Physics.BkPhySoftBodyDeterministic();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Physics.BkPhySoftBodyDeterministic(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Physics_137StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Physics.BkPhySoftBodyDeterministic();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Audio_0Contract()
    {
        var c = new YamaEngine.Bricks.Audio.BkAudSourceCompact();
        AssertEqual("BkAudSourceCompact", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(80, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(0, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Audio_0CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Audio.BkAudSourceCompact();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Audio.BkAudSourceCompact(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Audio_0StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Audio.BkAudSourceCompact();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Audio_137Contract()
    {
        var c = new YamaEngine.Bricks.Audio.BkAudStreamDeterministic();
        AssertEqual("BkAudStreamDeterministic", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(90, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(24, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Audio_137CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Audio.BkAudStreamDeterministic();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Audio.BkAudStreamDeterministic(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Audio_137StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Audio.BkAudStreamDeterministic();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_AI_0Contract()
    {
        var c = new YamaEngine.Bricks.AI.BkAIxBehaviorCompact();
        AssertEqual("BkAIxBehaviorCompact", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(82, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(0, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_AI_0CloneSerialize()
    {
        var c = new YamaEngine.Bricks.AI.BkAIxBehaviorCompact();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.AI.BkAIxBehaviorCompact(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_AI_0StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.AI.BkAIxBehaviorCompact();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_AI_137Contract()
    {
        var c = new YamaEngine.Bricks.AI.BkAIxUtilityDeterministic();
        AssertEqual("BkAIxUtilityDeterministic", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(86, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(24, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_AI_137CloneSerialize()
    {
        var c = new YamaEngine.Bricks.AI.BkAIxUtilityDeterministic();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.AI.BkAIxUtilityDeterministic(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_AI_137StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.AI.BkAIxUtilityDeterministic();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_UI_0Contract()
    {
        var c = new YamaEngine.Bricks.UI.BkUIxPanelCompact();
        AssertEqual("BkUIxPanelCompact", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(74, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(0, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_UI_0CloneSerialize()
    {
        var c = new YamaEngine.Bricks.UI.BkUIxPanelCompact();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.UI.BkUIxPanelCompact(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_UI_0StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.UI.BkUIxPanelCompact();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_UI_137Contract()
    {
        var c = new YamaEngine.Bricks.UI.BkUIxDropdownDeterministic();
        AssertEqual("BkUIxDropdownDeterministic", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(77, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(24, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_UI_137CloneSerialize()
    {
        var c = new YamaEngine.Bricks.UI.BkUIxDropdownDeterministic();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.UI.BkUIxDropdownDeterministic(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_UI_137StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.UI.BkUIxDropdownDeterministic();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Gameplay_0Contract()
    {
        var c = new YamaEngine.Bricks.Gameplay.BkGamHealthCompact();
        AssertEqual("BkGamHealthCompact", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(77, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(0, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Gameplay_0CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Gameplay.BkGamHealthCompact();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Gameplay.BkGamHealthCompact(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Gameplay_0StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Gameplay.BkGamHealthCompact();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Gameplay_137Contract()
    {
        var c = new YamaEngine.Bricks.Gameplay.BkGamBuffDeterministic();
        AssertEqual("BkGamBuffDeterministic", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(85, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(24, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Gameplay_137CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Gameplay.BkGamBuffDeterministic();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Gameplay.BkGamBuffDeterministic(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Gameplay_137StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Gameplay.BkGamBuffDeterministic();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Network_0Contract()
    {
        var c = new YamaEngine.Bricks.Network.BkNetReplicateCompact();
        AssertEqual("BkNetReplicateCompact", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(74, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(0, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Network_0CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Network.BkNetReplicateCompact();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Network.BkNetReplicateCompact(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Network_0StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Network.BkNetReplicateCompact();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Network_137Contract()
    {
        var c = new YamaEngine.Bricks.Network.BkNetHandshakeDeterministic();
        AssertEqual("BkNetHandshakeDeterministic", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(93, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(24, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Network_137CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Network.BkNetHandshakeDeterministic();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Network.BkNetHandshakeDeterministic(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Network_137StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Network.BkNetHandshakeDeterministic();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Animation_0Contract()
    {
        var c = new YamaEngine.Bricks.Animation.BkAniClipCompact();
        AssertEqual("BkAniClipCompact", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(82, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(0, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Animation_0CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Animation.BkAniClipCompact();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Animation.BkAniClipCompact(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Animation_0StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Animation.BkAniClipCompact();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Animation_137Contract()
    {
        var c = new YamaEngine.Bricks.Animation.BkAniSyncDeterministic();
        AssertEqual("BkAniSyncDeterministic", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(79, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(24, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Animation_137CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Animation.BkAniSyncDeterministic();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Animation.BkAniSyncDeterministic(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Animation_137StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Animation.BkAniSyncDeterministic();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Vfx_0Contract()
    {
        var c = new YamaEngine.Bricks.Vfx.BkVfxEmitterCompact();
        AssertEqual("BkVfxEmitterCompact", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(70, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(0, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Vfx_0CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Vfx.BkVfxEmitterCompact();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Vfx.BkVfxEmitterCompact(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Vfx_0StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Vfx.BkVfxEmitterCompact();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Vfx_137Contract()
    {
        var c = new YamaEngine.Bricks.Vfx.BkVfxSmokeDeterministic();
        AssertEqual("BkVfxSmokeDeterministic", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(88, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(24, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Vfx_137CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Vfx.BkVfxSmokeDeterministic();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Vfx.BkVfxSmokeDeterministic(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Vfx_137StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Vfx.BkVfxSmokeDeterministic();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_World_0Contract()
    {
        var c = new YamaEngine.Bricks.World.BkWorChunkCompact();
        AssertEqual("BkWorChunkCompact", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(81, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(0, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_World_0CloneSerialize()
    {
        var c = new YamaEngine.Bricks.World.BkWorChunkCompact();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.World.BkWorChunkCompact(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_World_0StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.World.BkWorChunkCompact();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_World_137Contract()
    {
        var c = new YamaEngine.Bricks.World.BkWorZoneDeterministic();
        AssertEqual("BkWorZoneDeterministic", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(90, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(24, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_World_137CloneSerialize()
    {
        var c = new YamaEngine.Bricks.World.BkWorZoneDeterministic();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.World.BkWorZoneDeterministic(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_World_137StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.World.BkWorZoneDeterministic();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Diagnostics_0Contract()
    {
        var c = new YamaEngine.Bricks.Diagnostics.BkDiaCounterCompact();
        AssertEqual("BkDiaCounterCompact", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(83, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(0, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Diagnostics_0CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Diagnostics.BkDiaCounterCompact();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Diagnostics.BkDiaCounterCompact(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Diagnostics_0StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Diagnostics.BkDiaCounterCompact();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

    public static void TestBrick_Diagnostics_137Contract()
    {
        var c = new YamaEngine.Bricks.Diagnostics.BkDiaLeakDeterministic();
        AssertEqual("BkDiaLeakDeterministic", c.ComponentKind, "类型名应与目录一致");
        AssertEqual(7, c.FieldCount, "字段数应与目录一致");
        AssertEqual(88, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");
        AssertEqual(80, c.EstimateCost().ManagedBytes, "登记托管字节应一致");
        AssertEqual(24, c.EstimateCost().AllocBytes, "登记分配字节应一致");
        string reason;
        AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);
    }

    public static void TestBrick_Diagnostics_137CloneSerialize()
    {
        var c = new YamaEngine.Bricks.Diagnostics.BkDiaLeakDeterministic();
        var w = new BrickWriter(); c.SerializeTo(w);
        AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段");
        var r = new BrickReader(w.ToString());
        var d = new YamaEngine.Bricks.Diagnostics.BkDiaLeakDeterministic(); d.DeserializeFrom(r);
        string reason;
        AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);
        var copy = (BrickComponent)c.Clone();
        AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");
        AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");
    }

    public static void TestBrick_Diagnostics_137StrategyAndReset()
    {
        var c = new YamaEngine.Bricks.Diagnostics.BkDiaLeakDeterministic();
        c.ApplyStrategy();
        c.ResetToDefault();
        AssertTrue(c.Enabled, "重置后应启用");
        string reason;
        AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);
        var e = new BrickEntity();
        e.Add(c);
        AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");
        AssertTrue(e.Remove(c), "卸载应成功");
        AssertTrue(c.Owner == null, "卸载后 Owner 应清空");
    }

}
