#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""执行调度器生成器：把两层执行计划接入分帧预算 / 批处理 / 账本。

呼应 Brick Kit 的「搭积木 + 登记预算 + 分帧预算切片 + 字段级开销台账」开发逻辑：
    * 每条执行条目按方式登记预算（ticks），不做实测性能宣称；
    * Tick(budgetTicks) 按域序推进游标，累计成功/跳过/异常统计与域级账本；
    * 账本提供超额判定与诊断，异常原样抛出（由 dotnet test 暴露）。

单一数据源：docs/subsystem_execution_manifest.json +
docs/subsystem_execution_deep_manifest.json（两层真实执行清单）。

产出：
    YamaEngine/Runtime/SubsystemExecutionScheduler.cs
    YamaEngine.Tests/SubsystemExecutionSchedulerTests.cs
    docs/SUBSYSTEM_EXECUTION_SCHEDULER.md
    docs/subsystem_execution_scheduler_manifest.json
"""
import json, pathlib, collections, sys

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import gen_subsystem_runtime as R1

ROOT = R1.ROOT
MANIFEST = ROOT / 'docs' / 'subsystem_execution_scheduler_manifest.json'

# 方式 -> 登记预算（ticks，仅用于切片与断言，不是 CPU 实测周期）
KIND_BUDGET = {'component': 8, 'ctor': 3, 'method': 2, 'field': 1, 'prop': 1,
               'sm': 2, 'im': 3, 'ip': 1}


def load():
    a = json.loads(R1.MANIFEST.read_text(encoding='utf-8'))['entries']
    b = json.loads((ROOT / 'docs' / 'subsystem_execution_deep_manifest.json').read_text(encoding='utf-8'))['entries']
    # 清单必须自带 name（由 gen_subsystem_runtime.py 固化）；缺失即视为数据缺陷直接失败。
    for e in a + b:
        if not e.get('name'):
            raise RuntimeError('执行清单缺少 name 字段，请先重跑 gen_subsystem_runtime.py --collect')
    return a, b


def emit_cs(a, b):
    p = ROOT / 'YamaEngine' / 'Runtime' / 'SubsystemExecutionScheduler.cs'
    n = len(a) + len(b)
    kinds = collections.Counter(e['kind'] for e in a + b)
    domains = collections.Counter(e['domain'] for e in a + b)
    budget = sum(KIND_BUDGET[e['kind']] for e in a + b)
    L = [
        '// 由 scripts/gen_execution_scheduler.py 生成；数据快照 docs/subsystem_execution_scheduler_manifest.json',
        '// 两层真实执行的分帧调度：登记预算切片 + 域级账本 + 超额判定。',
        '// 预算数字是登记值（用于切片与断言），不是真机性能实测；异常原样抛出。',
        'using System;',
        'using System.Collections.Generic;',
        '',
        'namespace YamaEngine.Runtime',
        '{',
        '    /// <summary>帧预算选项：每帧最多消耗多少登记预算 ticks。</summary>',
        '    public sealed class ExecutionScheduleOptions',
        '    {',
        '        public int BudgetPerFrame { get; set; } = 64;',
        '        public int MaxStepsPerTick { get; set; } = 256;',
        '        public int MaxFrames { get; set; } = 4096;',
        '    }',
        '',
        '    /// <summary>单个执行条目的登记预算账本行。</summary>',
        '    public readonly struct ExecutionLedgerRow',
        '    {',
        '        public readonly int Index;',
        '        public readonly string Name;',
        '        public readonly string Domain;',
        '        public readonly string Kind;',
        '        public readonly int BudgetTicks;',
        '        public readonly int Frame;',
        '        public readonly string Result;',
        '        public ExecutionLedgerRow(int index, string name, string domain, string kind,',
        '                                 int budgetTicks, int frame, string result)',
        '        { Index = index; Name = name; Domain = domain; Kind = kind;',
        '          BudgetTicks = budgetTicks; Frame = frame; Result = result; }',
        '        public override string ToString()',
        '            => Index.ToString() + "|" + Domain + "|" + Kind + "|" +',
        '               BudgetTicks.ToString() + "|" + Frame.ToString() + "|" + Result;',
        '    }',
        '',
        '    /// <summary>把两层执行计划（Plan + Deep）按分帧预算推进的调度器。</summary>',
        '    public sealed class SubsystemExecutionScheduler',
        '    {',
        f'        public const int TotalEntries = {n};',
        f'        public const int PlanEntries = {len(a)};',
        f'        public const int DeepEntries = {len(b)};',
        f'        public const int TotalBudgetTicks = {budget};',
        f'        public const int DomainCount = {len(domains)};',
        '',
        '        private readonly ExecutionScheduleOptions _options;',
        '        private readonly List<ExecutionLedgerRow> _rows = new List<ExecutionLedgerRow>();',
        '        private readonly Dictionary<string, int> _domainTicks = new Dictionary<string, int>();',
        '        private int _cursor;',
        '        private int _frame;',
        '        private int _frameTicks;',
        '        private int _skipped;',
        '',
        '        public SubsystemExecutionScheduler(ExecutionScheduleOptions? options = null)',
        '        { _options = options ?? new ExecutionScheduleOptions(); }',
        '',
        '        public int Cursor => _cursor;',
        '        public int Frame => _frame;',
        '        public int FrameTicks => _frameTicks;',
        '        public int Skipped => _skipped;',
        '        public bool IsComplete => _cursor >= TotalEntries;',
        '        public IReadOnlyList<ExecutionLedgerRow> Ledger => _rows;',
        '        public IReadOnlyDictionary<string, int> DomainTicks => _domainTicks;',
        '',
        '        private static readonly string[] _names = new string[]',
        '        {',
    ]
    for e in a + b:
        L.append(f'            "{e["name"]}",')
    L += [
        '        };',
        '        private static readonly string[] _domains = new string[]',
        '        {',
    ]
    for e in a + b:
        L.append(f'            "{e["domain"]}",')
    L += [
        '        };',
        '        private static readonly string[] _kinds = new string[]',
        '        {',
    ]
    for e in a + b:
        L.append(f'            "{e["kind"]}",')
    L += [
        '        };',
        '        private static readonly int[] _budget = new int[]',
        '        {',
    ]
    for e in a + b:
        L.append(f'            {KIND_BUDGET[e["kind"]]},')
    L += ['        };', '',
          '        public static IReadOnlyList<string> Names() => _names;',
          '        public static IReadOnlyList<string> Domains() => _domains;',
          '        public static IReadOnlyList<string> Kinds() => _kinds;',
          '        public static IReadOnlyList<int> Budget() => _budget;',
          '',
          '        /// <summary>按下标取一个执行条目的真实结果（Plan 优先，其后 Deep）。</summary>',
          '        public static string ExecuteAt(int index)',
          '        {',
          f'            if (index < 0 || index >= TotalEntries) return "";',
          f'            return index < PlanEntries',
          '                ? (SubsystemExecutionPlan.Execute(index) ?? "null")',
          '                : (SubsystemExecutionDeep.Execute(index - PlanEntries) ?? "null");',
          '        }',
          '',
          '        /// <summary>消耗一帧预算；返回本帧真实执行条目数。</summary>',
          '        public int Tick()',
          '        {',
          '            if (IsComplete) return 0;',
          '            int budget = Math.Max(1, _options.BudgetPerFrame);',
          '            int used = 0, steps = 0;',
          '            while (_cursor < TotalEntries && used < budget && steps < _options.MaxStepsPerTick)',
          '            {',
          '                int cost = _budget[_cursor];',
          '                if (used + cost > budget) { _skipped++; break; }',
          '                string result = ExecuteAt(_cursor);',
          '                if (string.IsNullOrEmpty(result)) result = "null";',
          '                _rows.Add(new ExecutionLedgerRow(_cursor, _names[_cursor], _domains[_cursor],',
          '                                               _kinds[_cursor], cost, _frame, result));',
          '                if (_domainTicks.TryGetValue(_domains[_cursor], out int t))',
          '                    _domainTicks[_domains[_cursor]] = t + cost;',
          '                else _domainTicks[_domains[_cursor]] = cost;',
          '                used += cost; steps++; _cursor++;',
          '            }',
          '            _frameTicks = used;',
          '            _frame++;',
          '            return steps;',
          '        }',
          '',
          '        /// <summary>推进到全部完成；返回帧数。异常原样抛出。</summary>',
          '        public int RunToCompletion()',
          '        {',
          '            int guard = 0;',
          '            while (!IsComplete && guard < _options.MaxFrames)',
          '            {',
          '                if (Tick() == 0 && !IsComplete)',
          '                    throw new InvalidOperationException("预算无法容纳下一条登记开销");',
          '                guard++;',
          '            }',
          '            if (!IsComplete) throw new InvalidOperationException("超过最大帧数仍未完成");',
          '            return guard;',
          '        }',
          '',
          '        /// <summary>按方式聚合登记预算。</summary>',
          '        public Dictionary<string, int> KindTicks()',
          '        {',
          '            var d = new Dictionary<string, int>();',
          '            for (int i = 0; i < _rows.Count; i++)',
          '            {',
          '                var r = _rows[i];',
          '                if (d.TryGetValue(r.Kind, out int c)) d[r.Kind] = c + r.BudgetTicks;',
          '                else d[r.Kind] = r.BudgetTicks;',
          '            }',
          '            return d;',
          '        }',
          '',
          '        /// <summary>超额判定：账本累计不得超过登记总预算。</summary>',
          '        public bool IsWithinBudget(out string reason)',
          '        {',
          '            long sum = 0;',
          '            for (int i = 0; i < _rows.Count; i++) sum += _rows[i].BudgetTicks;',
          '            reason = sum > TotalBudgetTicks ? "账本超出登记总预算" : "";',
          '            return sum <= TotalBudgetTicks;',
          '        }',
          '',
          '        /// <summary>自校验：数组长度、常量一致、名称唯一、预算为正。</summary>',
          '        public static bool Verify(out string reason)',
          '        {',
          '            reason = "";',
          '            if (_names.Length != TotalEntries || _domains.Length != TotalEntries ||',
          '                _kinds.Length != TotalEntries || _budget.Length != TotalEntries)',
          '            { reason = "平行数组长度不一致"; return false; }',
          '            long sum = 0;',
          '            var seen = new HashSet<string>(StringComparer.Ordinal);',
          '            for (int i = 0; i < TotalEntries; i++)',
          '            {',
          '                if (!seen.Add(_names[i])) { reason = "第 " + i.ToString() + " 项名称重复"; return false; }',
          '                if (_budget[i] <= 0) { reason = "第 " + i.ToString() + " 项预算非正"; return false; }',
          '                sum += _budget[i];',
          '            }',
          '            if (sum != TotalBudgetTicks) { reason = "登记总预算不一致"; return false; }',
          '            return true;',
          '        }',
          '',
          '        /// <summary>可核对诊断：条目、游标、帧、账本行、跳过数、预算内。</summary>',
          '        public string Diagnostics()',
          '        {',
          '            IsWithinBudget(out string r);',
          '            return "scheduler entries=" + TotalEntries.ToString() +',
          '                   " cursor=" + _cursor.ToString() + " frame=" + _frame.ToString() +',
          '                   " ledger=" + _rows.Count.ToString() + " skipped=" + _skipped.ToString() +',
          '                   " budget=" + TotalBudgetTicks.ToString() +',
          '                   " within=" + (r.Length == 0 ? "1" : "0");',
          '        }',
          '    }',
          '}',
          '',
    ]
    p.write_text('\n'.join(L) + '\n', encoding='utf-8')
    return p


def emit_tests(a, b):
    p = ROOT / 'YamaEngine.Tests' / 'SubsystemExecutionSchedulerTests.cs'
    n = len(a) + len(b)
    budget = sum(KIND_BUDGET[e['kind']] for e in a + b)
    B = [
        '// 由 scripts/gen_execution_scheduler.py 生成；分帧调度器门禁回归。',
        'using System;',
        'using System.Collections.Generic;',
        'using YamaEngine.Runtime;',
        'using static YamaEngine.Tests.TestHelpers;',
        '',
        'namespace YamaEngine.Tests;',
        '',
        'public static class SubsystemExecutionSchedulerTests',
        '{',
        '    public static void TestSchedulerShape()',
        '    {',
        f'        AssertEqual({n}, SubsystemExecutionScheduler.TotalEntries, "总条目数");',
        f'        AssertEqual({len(a)}, SubsystemExecutionScheduler.PlanEntries, "执行计划 1 条目数");',
        f'        AssertEqual({len(b)}, SubsystemExecutionScheduler.DeepEntries, "深度执行层条目数");',
        f'        AssertEqual({n}, SubsystemExecutionScheduler.Names().Count, "名称表");',
        f'        AssertEqual({n}, SubsystemExecutionScheduler.Domains().Count, "域表");',
        f'        AssertEqual({n}, SubsystemExecutionScheduler.Kinds().Count, "方式表");',
        f'        AssertEqual({n}, SubsystemExecutionScheduler.Budget().Count, "预算表");',
        f'        AssertEqual({budget}, SubsystemExecutionScheduler.TotalBudgetTicks, "登记总预算");',
        '        AssertTrue(SubsystemExecutionScheduler.Verify(out string reason), "自校验: " + reason);',
        '    }',
        '',
        '    public static void TestSchedulerExecuteAtBounds()',
        '    {',
        '        AssertTrue(SubsystemExecutionScheduler.ExecuteAt(-1).Length == 0, "下界越界应为空");',
        f'        AssertTrue(SubsystemExecutionScheduler.ExecuteAt({n}).Length == 0, "上界越界应为空");',
        '        AssertTrue(SubsystemExecutionScheduler.ExecuteAt(0).Length > 0, "首条目应返回结果");',
        f'        AssertTrue(SubsystemExecutionScheduler.ExecuteAt({len(a)}).Length > 0, "深度层首条目应返回结果");',
        '    }',
        '',
        '    public static void TestSchedulerOneFrameSlice()',
        '    {',
        '        var s = new SubsystemExecutionScheduler(new ExecutionScheduleOptions { BudgetPerFrame = 8 });',
        '        int steps = s.Tick();',
        '        AssertTrue(steps > 0, "一帧应推进条目");',
        '        AssertEqual(steps, s.Cursor, "游标应等于本帧条目数");',
        '        AssertEqual(1, s.Frame, "帧号应为 1");',
        '        AssertTrue(s.FrameTicks > 0 && s.FrameTicks <= 8, "帧预算应有消耗且不超额");',
        '        AssertEqual(s.Ledger.Count, steps, "账本行数应等于条目数");',
        '        AssertTrue(s.IsWithinBudget(out string reason), "预算内: " + reason);',
        '        AssertTrue(s.DomainTicks.Count > 0, "域级账本应非空");',
        '        AssertTrue(s.KindTicks().Count > 0, "方式级账本应非空");',
        '        AssertTrue(s.Diagnostics().Contains("scheduler"), "诊断串应含标记");',
        '    }',
        '',
        '    public static void TestSchedulerRunToCompletion()',
        '    {',
        '        var s = new SubsystemExecutionScheduler(new ExecutionScheduleOptions { BudgetPerFrame = 64 });',
        '        int frames = s.RunToCompletion();',
        '        AssertTrue(s.IsComplete, "应全部完成");',
        f'        AssertEqual({n}, s.Ledger.Count, "账本应覆盖全部条目");',
        f'        AssertEqual({n}, s.Cursor, "游标应到底");',
        '        AssertTrue(frames > 0, "帧数应为正");',
        '        AssertTrue(s.IsWithinBudget(out string reason), "预算内: " + reason);',
        '        long sum = 0;',
        '        foreach (var kv in s.KindTicks()) sum += kv.Value;',
        f'        AssertEqual({budget}, (int)sum, "方式账本合计应等于登记总预算");',
        '        var seen = new HashSet<string>(StringComparer.Ordinal);',
        '        foreach (var row in s.Ledger)',
        '        {',
        '            AssertTrue(seen.Add(row.Name), "账本名称不应重复: " + row.Name);',
        '            AssertTrue(row.BudgetTicks > 0, "预算应为正");',
        '            AssertTrue(row.Result.Length > 0, "结果摘要不应为空: " + row.Name);',
        '        }',
        f'        AssertEqual({n}, seen.Count, "账本应含全部条目名");',
        '        AssertEqual(0, s.Tick(), "完成后 Tick 应返回 0");',
        '    }',
        '',
        '    public static void TestSchedulerDomainLedger()',
        '    {',
        '        var s = new SubsystemExecutionScheduler(new ExecutionScheduleOptions { BudgetPerFrame = 1024 });',
        '        s.RunToCompletion();',
        '        int total = 0;',
        '        foreach (var kv in s.DomainTicks)',
        '        {',
        '            AssertTrue(kv.Value > 0, "域预算应为正: " + kv.Key);',
        '            total += kv.Value;',
        '        }',
        f'        AssertEqual({budget}, total, "域账本合计应等于登记总预算");',
        f'        AssertEqual({len(set(e["domain"] for e in a + b))}, s.DomainTicks.Count, "域数");',
        '    }',
        '}',
        '',
    ]
    p.write_text('\n'.join(B) + '\n', encoding='utf-8')
    return p


def emit_doc(a, b):
    p = ROOT / 'docs' / 'SUBSYSTEM_EXECUTION_SCHEDULER.md'
    n = len(a) + len(b)
    kinds = collections.Counter(e['kind'] for e in a + b)
    budget = sum(KIND_BUDGET[e['kind']] for e in a + b)
    domains = collections.Counter(e['domain'] for e in a + b)
    L = [
        '# 子系统执行调度器（分帧预算 / 批处理 / 账本）', '',
        '> 由 `scripts/gen_execution_scheduler.py` 生成；数据快照 `docs/subsystem_execution_scheduler_manifest.json`。',
        '> 数据来自两层真实执行清单（执行计划 1 + 深度执行层），不手工填数。', '',
        '## 这层解决什么', '',
        '前两层解决了「登记面 → 真实执行」，但执行仍是 `ExecuteAll()` 一次性顺序跑完。',
        '本层把 ' + str(n) + ' 条真实执行接入**类 Unity 搭积木 + 分帧预算切片 + 字段级开销台账**的开发逻辑：',
        '- 每条按 `kind` 登记预算 ticks（与 Brick Kit 的 `BrickCost` 同为登记口径）；',
        '- `Tick()` 按域序推进游标，一帧内累计预算不超过 `BudgetPerFrame`，放不下则登记一次 `skipped` 并停在本帧；',
        '- 账本逐行记录 `index / name / domain / kind / budgetTicks / frame / result`，提供 `KindTicks()` / `DomainTicks()` 聚合；',
        '- `IsWithinBudget(out reason)` 做超额判定，`RunToCompletion()` 推进到底，**异常原样抛出**。', '',
        f'- 总条目 **{n}**（执行计划 1 {len(a)} + 深度层 {len(b)}），登记总预算 **{budget} ticks**，覆盖 **{len(domains)} 个域**',
        f'- 方式分布：{dict(kinds)}', '',
        '## 登记预算表', '',
        '| 方式 | 预算 ticks | 说明 |', '| --- | ---: | --- |',
    ]
    for k, v in sorted(KIND_BUDGET.items()):
        L.append(f'| `{k}` | {v} | 按执行方式登记的切片开销，不是 CPU 实测周期 |')
    L += ['', '## 提供的框架入口', '',
          '| API | 作用 |', '| --- | --- |',
          '| `ExecuteAt(int)` | 跨两层按下标取真实执行结果，越界返回空串 |',
          '| `Tick()` | 消耗一帧预算，返回本帧条目数 |',
          '| `RunToCompletion()` | 推进到底，返回帧数 |',
          '| `Ledger` / `DomainTicks` / `KindTicks()` | 逐行账本与两级聚合 |',
          '| `IsWithinBudget(out reason)` / `Verify(out reason)` | 超额判定与自校验 |',
          '| `Diagnostics()` | 条目、游标、帧、账本行、跳过数、预算内 |', '',
          '## 口径边界', '',
          '- **预算是登记值**，用于切片与断言；仓库仍无公开性能/出图实测数据，不宣称帧率或耗时优化。',
          '- 调度器属于**执行驱动链**（审计 A1b），不是业务管线每帧循环；审计器已把它纳入执行驱动面单列披露。',
          '- 登录账本的结果是执行摘要字符串，不是出图或画质数据。', '',
          '## 再生', '',
          '```bash',
          'python3 scripts/gen_runtime_deep.py --collect',
          'python3 scripts/gen_runtime_deep.py',
          'python3 scripts/gen_execution_scheduler.py',
          'python3 scripts/effective_code_audit.py',
          '```', '']
    p.write_text('\n'.join(L), encoding='utf-8')
    return p


def main():
    a, b = load()
    kinds = collections.Counter(e['kind'] for e in a + b)
    MANIFEST.write_text(json.dumps({
        'generator': 'scripts/gen_execution_scheduler.py',
        'note': '两层真实执行清单的分帧调度；预算为登记值，不是实测性能',
        'plan_entries': len(a), 'deep_entries': len(b),
        'total': len(a) + len(b), 'kind_budget': KIND_BUDGET,
        'kind_counts': dict(kinds),
        'domain_counts': dict(collections.Counter(e['domain'] for e in a + b)),
        'total_budget_ticks': sum(KIND_BUDGET[e['kind']] for e in a + b),
    }, ensure_ascii=False, indent=1), encoding='utf-8')
    print('调度条目', len(a) + len(b), '预算', sum(KIND_BUDGET[e['kind']] for e in a + b),
          '方式', dict(kinds))
    for f in (emit_cs(a, b), emit_tests(a, b), emit_doc(a, b), MANIFEST):
        print('生成', f.relative_to(ROOT), sum(1 for _ in f.open('rb')), '行')


if __name__ == '__main__':
    main()
