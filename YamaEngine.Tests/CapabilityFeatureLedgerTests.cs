// 由 scripts/gen_feature_ledger.py 生成；功能点台账门禁回归。
using System;
using System.Collections.Generic;
using YamaEngine.Diagnostics;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class CapabilityFeatureLedgerTests
{
    public static void TestFeatureLedgerShape()
    {
        AssertEqual(82, CapabilityFeatureLedger.Count, "功能点数");
        AssertEqual(18, CapabilityFeatureLedger.GroupCount, "组数");
        AssertEqual(81, CapabilityFeatureLedger.ExecutedCount, "有执行证据功能点数");
        AssertEqual(1, CapabilityFeatureLedger.Gaps().Length, "缺口数");
        AssertEqual(82, CapabilityFeatureLedger.Items().Count, "条目数");
        AssertTrue(CapabilityFeatureLedger.Verify(out string reason), "自校验: " + reason);
        AssertTrue(CapabilityFeatureLedger.Coverage() > 0.0 &&
                   CapabilityFeatureLedger.Coverage() <= 1.0, "覆盖率范围");
    }

    public static void TestFeatureLedgerUniqueAndLegal()
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var e in CapabilityFeatureLedger.Items())
        {
            AssertTrue(seen.Add(e.Feature), "功能点不应重复: " + e.Feature);
            AssertTrue(e.Group.Length > 0 && e.Domains.Length > 0, "组/域不应为空");
            AssertTrue(e.Registry >= 0 && e.Execution >= 0, "计数不应为负");
            AssertTrue(CapabilityFeatureLedger.TryGet(e.Feature, out var got), "可查: " + e.Feature);
            AssertEqual(e.Execution, got.Execution, "查询一致: " + e.Feature);
        }
        AssertTrue(!CapabilityFeatureLedger.TryGet("__bad__", out _), "未知功能点应查不到");
        AssertEqual(0, CapabilityFeatureLedger.ForGroup("__bad__").Length, "未知组应为空");
    }

    public static void TestFeatureLedgerGroupCoverage()
    {
        var groups = new HashSet<string>(StringComparer.Ordinal);
        foreach (var e in CapabilityFeatureLedger.Items()) groups.Add(e.Group);
        AssertEqual(18, groups.Count, "组数");
        int total = 0;
        foreach (var g in groups)
        {
            var arr = CapabilityFeatureLedger.ForGroup(g);
            AssertTrue(arr.Length > 0, "每组应有功能点: " + g);
            total += arr.Length;
        }
        AssertEqual(82, total, "各组功能点合计");
        var t = CapabilityFeatureLedger.Diagnostics();
        AssertTrue(t.Contains("features=82"), "诊断应含功能点数");
        AssertTrue(t.Contains("gaps="), "诊断应含缺口数");
    }

    public static void TestFeatureLedgerGapsAreHonest()
    {
        foreach (var g in CapabilityFeatureLedger.Gaps())
        {
            AssertTrue(CapabilityFeatureLedger.TryGet(g, out var ev), "缺口功能点应存在: " + g);
            AssertEqual(0, ev.Execution, "缺口功能点执行证据应为 0: " + g);
        }
    }
}

