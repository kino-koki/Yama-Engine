// 由 scripts/gen_subsystem_runtime.py 生成；执行计划门禁回归。
// 分段真实执行全部条目并核对结果；异常原样由 dotnet test 判红。
using System;
using System.Collections.Generic;
using YamaEngine.Runtime;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class SubsystemExecutionPlanTests
{

    public static void TestExecutionPlanShape()
    {
        AssertEqual(151, SubsystemExecutionPlan.Count, "条目数");
        AssertEqual(151, SubsystemExecutionPlan.Names().Count, "名称表");
        AssertEqual(151, SubsystemExecutionPlan.Kinds().Count, "方式表");
        AssertEqual(151, SubsystemExecutionPlan.Domains().Count, "域表");
        AssertEqual(30, SubsystemExecutionPlan.DomainCount, "域数");
        AssertTrue(SubsystemExecutionPlan.Verify(out string reason), "自校验: " + reason);
        AssertTrue(SubsystemExecutionPlan.Execute(-1) == null, "下界越界");
        AssertTrue(SubsystemExecutionPlan.Execute(151) == null, "上界越界");
    }

    public static void TestExecutionPlanKindCounts()
    {
        var k = SubsystemExecutionPlan.KindCounts();
        AssertEqual(60, k["component"], "方式 component 条目数");
        AssertEqual(28, k["ctor"], "方式 ctor 条目数");
        AssertEqual(17, k["field"], "方式 field 条目数");
        AssertEqual(42, k["method"], "方式 method 条目数");
        AssertEqual(4, k["prop"], "方式 prop 条目数");
        AssertEqual(5, k.Count, "方式种类数");
        var d = SubsystemExecutionPlan.DomainCounts();
        int total = 0;
        foreach (var kv in d)
        {
            AssertTrue(kv.Value > 0, "域计数应为正: " + kv.Key);
            AssertEqual(kv.Value, SubsystemExecutionPlan.ExecuteDomain(kv.Key).Length,
                       "域执行结果数应与计数一致: " + kv.Key);
            total += kv.Value;
        }
        AssertEqual(151, total, "各域合计");
        AssertEqual(0, SubsystemExecutionPlan.ExecuteDomain("__bad__").Length, "未知域应为空");
    }

    public static void TestExecutionPlanRun_000_020()
    {
        var names = SubsystemExecutionPlan.Names();
        for (int i = 0; i < 20; i++)
        {
            var r = SubsystemExecutionPlan.Execute(i);
            AssertTrue(r != null, "应返回结果: " + names[i]);
            AssertTrue(r!.Length > 0, "摘要不应为空: " + names[i]);
        }
    }

    public static void TestExecutionPlanRun_020_040()
    {
        var names = SubsystemExecutionPlan.Names();
        for (int i = 20; i < 40; i++)
        {
            var r = SubsystemExecutionPlan.Execute(i);
            AssertTrue(r != null, "应返回结果: " + names[i]);
            AssertTrue(r!.Length > 0, "摘要不应为空: " + names[i]);
        }
    }

    public static void TestExecutionPlanRun_040_060()
    {
        var names = SubsystemExecutionPlan.Names();
        for (int i = 40; i < 60; i++)
        {
            var r = SubsystemExecutionPlan.Execute(i);
            AssertTrue(r != null, "应返回结果: " + names[i]);
            AssertTrue(r!.Length > 0, "摘要不应为空: " + names[i]);
        }
    }

    public static void TestExecutionPlanRun_060_080()
    {
        var names = SubsystemExecutionPlan.Names();
        for (int i = 60; i < 80; i++)
        {
            var r = SubsystemExecutionPlan.Execute(i);
            AssertTrue(r != null, "应返回结果: " + names[i]);
            AssertTrue(r!.Length > 0, "摘要不应为空: " + names[i]);
        }
    }

    public static void TestExecutionPlanRun_080_100()
    {
        var names = SubsystemExecutionPlan.Names();
        for (int i = 80; i < 100; i++)
        {
            var r = SubsystemExecutionPlan.Execute(i);
            AssertTrue(r != null, "应返回结果: " + names[i]);
            AssertTrue(r!.Length > 0, "摘要不应为空: " + names[i]);
        }
    }

    public static void TestExecutionPlanRun_100_120()
    {
        var names = SubsystemExecutionPlan.Names();
        for (int i = 100; i < 120; i++)
        {
            var r = SubsystemExecutionPlan.Execute(i);
            AssertTrue(r != null, "应返回结果: " + names[i]);
            AssertTrue(r!.Length > 0, "摘要不应为空: " + names[i]);
        }
    }

    public static void TestExecutionPlanRun_120_140()
    {
        var names = SubsystemExecutionPlan.Names();
        for (int i = 120; i < 140; i++)
        {
            var r = SubsystemExecutionPlan.Execute(i);
            AssertTrue(r != null, "应返回结果: " + names[i]);
            AssertTrue(r!.Length > 0, "摘要不应为空: " + names[i]);
        }
    }

    public static void TestExecutionPlanRun_140_151()
    {
        var names = SubsystemExecutionPlan.Names();
        for (int i = 140; i < 151; i++)
        {
            var r = SubsystemExecutionPlan.Execute(i);
            AssertTrue(r != null, "应返回结果: " + names[i]);
            AssertTrue(r!.Length > 0, "摘要不应为空: " + names[i]);
        }
    }

    public static void TestExecutionPlanRunAllAndDiagnostics()
    {
        var all = SubsystemExecutionPlan.ExecuteAll();
        AssertEqual(151, all.Length, "全量执行结果数");
        for (int i = 0; i < all.Length; i++)
            AssertTrue(all[i] != null && all[i].Length > 0, "第 " + i.ToString() + " 项");
        var text = SubsystemExecutionPlan.Diagnostics();
        AssertTrue(text.Contains("entries=151"), "诊断应含条目数");
        AssertTrue(text.Contains("executions="), "诊断应含执行计数");
        AssertTrue(SubsystemExecutionPlan.Executions >= 151, "累计执行次数应不少于条目数");
    }
}

