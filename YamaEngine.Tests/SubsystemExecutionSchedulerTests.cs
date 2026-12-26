// 由 scripts/gen_execution_scheduler.py 生成；分帧调度器门禁回归。
using System;
using System.Collections.Generic;
using YamaEngine.Runtime;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class SubsystemExecutionSchedulerTests
{
    public static void TestSchedulerShape()
    {
        AssertEqual(500, SubsystemExecutionScheduler.TotalEntries, "总条目数");
        AssertEqual(150, SubsystemExecutionScheduler.PlanEntries, "执行计划 1 条目数");
        AssertEqual(350, SubsystemExecutionScheduler.DeepEntries, "深度执行层条目数");
        AssertEqual(500, SubsystemExecutionScheduler.Names().Count, "名称表");
        AssertEqual(500, SubsystemExecutionScheduler.Domains().Count, "域表");
        AssertEqual(500, SubsystemExecutionScheduler.Kinds().Count, "方式表");
        AssertEqual(500, SubsystemExecutionScheduler.Budget().Count, "预算表");
        AssertEqual(1518, SubsystemExecutionScheduler.TotalBudgetTicks, "登记总预算");
        AssertTrue(SubsystemExecutionScheduler.Verify(out string reason), "自校验: " + reason);
    }

    public static void TestSchedulerExecuteAtBounds()
    {
        AssertTrue(SubsystemExecutionScheduler.ExecuteAt(-1).Length == 0, "下界越界应为空");
        AssertTrue(SubsystemExecutionScheduler.ExecuteAt(500).Length == 0, "上界越界应为空");
        AssertTrue(SubsystemExecutionScheduler.ExecuteAt(0).Length > 0, "首条目应返回结果");
        AssertTrue(SubsystemExecutionScheduler.ExecuteAt(150).Length > 0, "深度层首条目应返回结果");
    }

    public static void TestSchedulerOneFrameSlice()
    {
        var s = new SubsystemExecutionScheduler(new ExecutionScheduleOptions { BudgetPerFrame = 8 });
        int steps = s.Tick();
        AssertTrue(steps > 0, "一帧应推进条目");
        AssertEqual(steps, s.Cursor, "游标应等于本帧条目数");
        AssertEqual(1, s.Frame, "帧号应为 1");
        AssertTrue(s.FrameTicks > 0 && s.FrameTicks <= 8, "帧预算应有消耗且不超额");
        AssertEqual(s.Ledger.Count, steps, "账本行数应等于条目数");
        AssertTrue(s.IsWithinBudget(out string reason), "预算内: " + reason);
        AssertTrue(s.DomainTicks.Count > 0, "域级账本应非空");
        AssertTrue(s.KindTicks().Count > 0, "方式级账本应非空");
        AssertTrue(s.Diagnostics().Contains("scheduler"), "诊断串应含标记");
    }

    public static void TestSchedulerRunToCompletion()
    {
        var s = new SubsystemExecutionScheduler(new ExecutionScheduleOptions { BudgetPerFrame = 64 });
        int frames = s.RunToCompletion();
        AssertTrue(s.IsComplete, "应全部完成");
        AssertEqual(500, s.Ledger.Count, "账本应覆盖全部条目");
        AssertEqual(500, s.Cursor, "游标应到底");
        AssertTrue(frames > 0, "帧数应为正");
        AssertTrue(s.IsWithinBudget(out string reason), "预算内: " + reason);
        long sum = 0;
        foreach (var kv in s.KindTicks()) sum += kv.Value;
        AssertEqual(1518, (int)sum, "方式账本合计应等于登记总预算");
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in s.Ledger)
        {
            AssertTrue(seen.Add(row.Name), "账本名称不应重复: " + row.Name);
            AssertTrue(row.BudgetTicks > 0, "预算应为正");
            AssertTrue(row.Result.Length > 0, "结果摘要不应为空: " + row.Name);
        }
        AssertEqual(500, seen.Count, "账本应含全部条目名");
        AssertEqual(0, s.Tick(), "完成后 Tick 应返回 0");
    }

    public static void TestSchedulerDomainLedger()
    {
        var s = new SubsystemExecutionScheduler(new ExecutionScheduleOptions { BudgetPerFrame = 1024 });
        s.RunToCompletion();
        int total = 0;
        foreach (var kv in s.DomainTicks)
        {
            AssertTrue(kv.Value > 0, "域预算应为正: " + kv.Key);
            total += kv.Value;
        }
        AssertEqual(1518, total, "域账本合计应等于登记总预算");
        AssertEqual(37, s.DomainTicks.Count, "域数");
    }
}

