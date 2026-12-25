#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""能力面对照矩阵生成器：把 Godot 官方功能面与 Yama 的真实证据做可核对映射。

基准说明（写在 docs/CAPABILITY_PARITY_MATRIX.md）：
    Godot 5.0 官方「无具体时间表」，最新稳定是 4.8（2026-12-10）、4.9-dev1 开发中；
    因此对照基准取 Godot 4.x 官方功能列表，5.0 仅作为提案方向，不宣称打平。
    矩阵里的 evidence 是静态证据（登记 / 真实执行 / 审计分级行数），
    不代表运行时画质、性能或生产可用性等价。

单一数据源：docs/subsystem_registry_manifest.json（typeof 登记）、
docs/subsystem_execution_manifest.json + docs/subsystem_execution_deep_manifest.json（真实执行）、
docs/effective_code_ledger.csv（A1a/A1b/A2 强分级行数）。

产出：
    YamaEngine/Diagnostics/CapabilityParityMatrix.cs
    YamaEngine.Tests/CapabilityParityMatrixTests.cs
    docs/CAPABILITY_PARITY_MATRIX.md
    docs/capability_parity_matrix.json
"""
import csv, json, pathlib, collections, sys, subprocess

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import gen_subsystem_runtime as R1

ROOT = R1.ROOT
OUT_JSON = ROOT / 'docs' / 'capability_parity_matrix.json'

# Godot 官方功能面分组 -> Yama 子系统域（来自 39 个注册表域）
# 来源：Godot 官方 features / list_of_features / 官网首页 / release_policy。
GROUPS = [
    ('NodeSceneSystem',      ['Gameplay', 'GameFramework', 'Runtime', 'Core']),
    ('ScriptingLanguages',   ['Scripting', 'VisualScript', 'CodeEditing']),
    ('NativeExtension',      ['PluginSystem', 'DCC', 'Projects']),
    ('Dedicated2D',          ['Cel2D', 'UI']),
    ('3DRendering',          ['Rendering', 'RHI', 'Vulkan', 'MicroCluster']),
    ('RendererVariants',     ['Rendering', 'Vulkan', 'Platform']),
    ('ShaderAuthoring',      ['Rendering', 'Scripting']),
    ('AnimationEditor',      ['Animation', 'Skinning', 'Character']),
    ('Physics3D2D',          ['Physics', 'Reality']),
    ('NavigationPathfinding', ['AI', 'NPC']),
    ('AudioBusEffects',      ['Audio']),
    ('Internationalization', ['Localization']),
    ('ProfilerDebugger',     ['Diagnostics', 'Testing']),
    ('MultiplayerNetworking', ['Network']),
    ('CrossPlatformEditor',  ['Editor', 'Platform', 'Input']),
    ('XRTools',              ['Platform', 'RHI']),
    ('ExportAndPackaging',   ['Build', 'Assets', 'Memory']),
    ('AssetAndContentTools', ['Assets', 'Modeling', 'Particles', 'DataSystem']),
]


def load():
    # 矩阵数字来自审计台账；先刷新台账，消除生成器之间的隐式顺序依赖。
    subprocess.run([sys.executable, 'scripts/effective_code_audit.py'], cwd=ROOT,
                   stdout=subprocess.DEVNULL, check=True, timeout=600)
    reg = json.loads((ROOT / 'docs' / 'subsystem_registry_manifest.json').read_text(encoding='utf-8'))['entries']
    p1 = json.loads(R1.MANIFEST.read_text(encoding='utf-8'))['entries']
    p2 = json.loads((ROOT / 'docs' / 'subsystem_execution_deep_manifest.json').read_text(encoding='utf-8'))['entries']
    ledger = list(csv.DictReader((ROOT / 'docs' / 'effective_code_ledger.csv').open(encoding='utf-8')))
    regc = collections.Counter(e['domain'] for e in reg)
    execc = collections.Counter(e['domain'] for e in p1 + p2)
    tier = collections.defaultdict(lambda: collections.Counter())
    for r in ledger:
        d = R1.domain_of(r['文件'])
        tier[d][r.get('层级', '')] += int(r['行数'])
    return regc, execc, tier, p1, p2, reg


def build():
    regc, execc, tier, p1, p2, reg = load()
    groups = []
    for name, domains in GROUPS:
        r = sum(regc[d] for d in domains)
        e = sum(execc[d] for d in domains)
        a1a = sum(tier[d]['A1a'] for d in domains)
        a1b = sum(tier[d]['A1b'] for d in domains)
        a2 = sum(tier[d]['A2'] for d in domains)
        groups.append({
            'group': name, 'domains': domains,
            'registry': r, 'execution': e,
            'a1a': a1a, 'a1b': a1b, 'a2': a2,
            'state': ('executed' if e > 0 else ('registered' if r > 0 else 'gap')),
        })
    gaps = [g['group'] for g in groups if g['state'] != 'executed']
    return groups, gaps, dict(regc), dict(execc)


def emit_cs(groups, gaps, regc, execc):
    p = ROOT / 'YamaEngine' / 'Diagnostics' / 'CapabilityParityMatrix.cs'
    n = len(groups)
    executed = sum(1 for g in groups if g['state'] == 'executed')
    total_exec = sum(g['execution'] for g in groups)
    total_reg = sum(g['registry'] for g in groups)
    L = [
        '// 由 scripts/gen_parity_matrix.py 生成；数据快照 docs/capability_parity_matrix.json',
        '// Godot 4.x 官方功能面 -> Yama 静态证据对照。基准与边界见 docs/CAPABILITY_PARITY_MATRIX.md。',
        '// 证据 = typeof 登记 / 执行层真实执行 / 审计强分级行数；不是运行时画质或性能等价。',
        'using System;',
        'using System.Collections.Generic;',
        '',
        'namespace YamaEngine.Diagnostics',
        '{',
        '    /// <summary>单个功能域组的可核对证据。</summary>',
        '    public readonly struct ParityEvidence',
        '    {',
        '        public readonly string Group;',
        '        public readonly string Domains;',
        '        public readonly int Registry;',
        '        public readonly int Execution;',
        '        public readonly int A1a;',
        '        public readonly int A1b;',
        '        public readonly int A2;',
        '        public readonly string State;',
        '        public ParityEvidence(string group, string domains, int registry, int execution,',
        '                             int a1a, int a1b, int a2, string state)',
        '        {',
        '            Group = group; Domains = domains; Registry = registry; Execution = execution;',
        '            A1a = a1a; A1b = a1b; A2 = a2; State = state;',
        '        }',
        '        public int StrongLines => A1a + A1b;',
        '        public override string ToString()',
        '            => Group + " reg=" + Registry.ToString() + " exec=" + Execution.ToString() +',
        '               " a1a=" + A1a.ToString() + " a1b=" + A1b.ToString() +',
        '               " a2=" + A2.ToString() + " state=" + State;',
        '    }',
        '',
        '    /// <summary>Godot 功能面对照矩阵：18 组，证据来自可复现清单，不手工填数。</summary>',
        '    public static class CapabilityParityMatrix',
        '    {',
        f'        public const int GroupCount = {n};',
        f'        public const int ExecutedGroupCount = {executed};',
        f'        public const int TotalExecutionEntries = {total_exec};',
        f'        public const int TotalRegistryEntries = {total_reg};',
        '',
        '        private static readonly ParityEvidence[] _items = new ParityEvidence[]',
        '        {',
    ]
    for g in groups:
        L.append(f'            new ParityEvidence("{g["group"]}", "{",".join(g["domains"])}", '
                 f'{g["registry"]}, {g["execution"]}, {g["a1a"]}, {g["a1b"]}, {g["a2"]}, '
                 f'"{g["state"]}"),')
    L += [
        '        };',
        '',
        '        public static IReadOnlyList<ParityEvidence> Items() => _items;',
        '',
        '        /// <summary>按组名取证据；未找到返回 false。</summary>',
        '        public static bool TryGet(string group, out ParityEvidence evidence)',
        '        {',
        '            for (int i = 0; i < _items.Length; i++)',
        '                if (string.Equals(_items[i].Group, group, StringComparison.Ordinal))',
        '                { evidence = _items[i]; return true; }',
        '            evidence = default;',
        '            return false;',
        '        }',
        '',
        '        /// <summary>没有真实执行证据的组（如实列出，不粉饰）。</summary>',
        '        public static string[] Gaps()',
        '        {',
        '            var acc = new List<string>();',
        '            for (int i = 0; i < _items.Length; i++)',
        '                if (_items[i].State != "executed") acc.Add(_items[i].Group);',
        '            return acc.ToArray();',
        '        }',
        '',
        '        /// <summary>执行证据覆盖率（组级，18 组为分母）。</summary>',
        '        public static double Coverage()',
        '            => GroupCount == 0 ? 0 : (double)ExecutedGroupCount / GroupCount;',
        '',
        '        /// <summary>强有效代码行合计（A1a + A1b），按组口径求和。</summary>',
        '        public static long StrongLinesTotal()',
        '        {',
        '            long sum = 0;',
        '            for (int i = 0; i < _items.Length; i++) sum += _items[i].StrongLines;',
        '            return sum;',
        '        }',
        '',
        '        /// <summary>自校验：数组长度、常量一致、状态合法、名称唯一。</summary>',
        '        public static bool Verify(out string reason)',
        '        {',
        '            reason = "";',
        '            if (_items.Length != GroupCount) { reason = "组数不一致"; return false; }',
        '            int ex = 0; long reg = 0;',
        '            var seen = new HashSet<string>(StringComparer.Ordinal);',
        '            for (int i = 0; i < _items.Length; i++)',
        '            {',
        '                var e = _items[i];',
        '                if (!seen.Add(e.Group)) { reason = "组名重复: " + e.Group; return false; }',
        '                if (e.State != "executed" && e.State != "registered" && e.State != "gap")',
        '                { reason = "状态非法: " + e.Group; return false; }',
        '                if (e.State == "executed" && e.Execution <= 0)',
        '                { reason = "执行态却无执行条目: " + e.Group; return false; }',
        '                if (e.State == "gap" && e.Execution > 0)',
        '                { reason = "gap 态却有执行条目: " + e.Group; return false; }',
        '                if (e.State == "executed") ex++;',
        '                reg += e.Execution;',
        '            }',
        '            if (ex != ExecutedGroupCount) { reason = "已执行组数不一致"; return false; }',
        '            if (reg != TotalExecutionEntries) { reason = "执行条目合计不一致"; return false; }',
        '            return true;',
        '        }',
        '',
        '        /// <summary>可核对诊断：组数、覆盖、执行条目、缺口数、强链行数。</summary>',
        '        public static string Diagnostics()',
        '        {',
        '            return "groups=" + GroupCount.ToString() +',
        '                   " executed=" + ExecutedGroupCount.ToString() +',
        '                   " gaps=" + Gaps().Length.ToString() +',
        '                   " execEntries=" + TotalExecutionEntries.ToString() +',
        '                   " registryEntries=" + TotalRegistryEntries.ToString() +',
        '                   " strongLines=" + StrongLinesTotal().ToString();',
        '        }',
        '    }',
        '}',
        '',
    ]
    p.write_text('\n'.join(L) + '\n', encoding='utf-8')
    return p


def emit_tests(groups, gaps):
    p = ROOT / 'YamaEngine.Tests' / 'CapabilityParityMatrixTests.cs'
    n = len(groups)
    executed = sum(1 for g in groups if g['state'] == 'executed')
    B = [
        '// 由 scripts/gen_parity_matrix.py 生成；能力对照矩阵门禁回归。',
        'using System;',
        'using System.Collections.Generic;',
        'using YamaEngine.Diagnostics;',
        'using static YamaEngine.Tests.TestHelpers;',
        '',
        'namespace YamaEngine.Tests;',
        '',
        'public static class CapabilityParityMatrixTests',
        '{',
        '    public static void TestParityShape()',
        '    {',
        f'        AssertEqual({n}, CapabilityParityMatrix.GroupCount, "功能面组数");',
        f'        AssertEqual({n}, CapabilityParityMatrix.Items().Count, "条目数");',
        f'        AssertEqual({executed}, CapabilityParityMatrix.ExecutedGroupCount, "有执行证据组数");',
        f'        AssertEqual({len(gaps)}, CapabilityParityMatrix.Gaps().Length, "缺口数");',
        '        AssertTrue(CapabilityParityMatrix.Verify(out string reason), "自校验: " + reason);',
        '        AssertTrue(CapabilityParityMatrix.Coverage() > 0.0, "覆盖率应为正");',
        '        AssertTrue(CapabilityParityMatrix.Coverage() <= 1.0, "覆盖率不应超过 1");',
        '    }',
        '',
        '    public static void TestParityGroupsUniqueAndLegal()',
        '    {',
        '        var seen = new HashSet<string>(StringComparer.Ordinal);',
        '        foreach (var e in CapabilityParityMatrix.Items())',
        '        {',
        '            AssertTrue(seen.Add(e.Group), "组名不应重复: " + e.Group);',
        '            AssertTrue(e.Group.Length > 0, "组名不应为空");',
        '            AssertTrue(e.Domains.Length > 0, "域映射不应为空: " + e.Group);',
        '            AssertTrue(e.Registry >= 0 && e.Execution >= 0, "计数不应为负: " + e.Group);',
        '            AssertTrue(e.StrongLines == e.A1a + e.A1b, "强链行合计: " + e.Group);',
        '            AssertTrue(e.State == "executed" || e.State == "registered" || e.State == "gap",',
        '                       "状态合法: " + e.Group);',
        '            AssertTrue(CapabilityParityMatrix.TryGet(e.Group, out var got), "可查: " + e.Group);',
        '            AssertEqual(e.Execution, got.Execution, "查询一致: " + e.Group);',
        '        }',
        '        AssertTrue(!CapabilityParityMatrix.TryGet("__bad__", out _), "未知组应查不到");',
        '    }',
        '',
        '    public static void TestParityExecutionEvidence()',
        '    {',
        '        int sum = 0;',
        '        foreach (var e in CapabilityParityMatrix.Items()) sum += e.Execution;',
        f'        AssertEqual({sum(g["execution"] for g in groups)}, sum, "执行条目合计");',
        f'        AssertEqual({sum(g["execution"] for g in groups)}, CapabilityParityMatrix.TotalExecutionEntries,',
        '                   "常量与逐组求和一致");',
    ]
    for g in groups:
        if g['execution'] > 0:
            B.append(f'        AssertTrue(CapabilityParityMatrix.TryGet("{g["group"]}", out var ev_{g["group"]}) && '
                     f'ev_{g["group"]}.Execution > 0, "{g["group"]} 应有执行证据");')
    B += [
        '    }',
        '',
        '    public static void TestParityGapsAreHonest()',
        '    {',
        '        var gaps = CapabilityParityMatrix.Gaps();',
        '        var seen = new HashSet<string>(StringComparer.Ordinal);',
        '        foreach (var g in gaps)',
        '        {',
        '            AssertTrue(seen.Add(g), "缺口不应重复");',
        '            AssertTrue(CapabilityParityMatrix.TryGet(g, out var ev), "缺口组应存在: " + g);',
        '            AssertEqual(0, ev.Execution, "缺口组执行证据应为 0: " + g);',
        '        }',
        '        var text = CapabilityParityMatrix.Diagnostics();',
        f'        AssertTrue(text.Contains("groups={n}"), "诊断应含组数");',
        '        AssertTrue(text.Contains("gaps="), "诊断应含缺口数");',
        '        AssertTrue(text.Contains("strongLines="), "诊断应含强链行数");',
        '        AssertTrue(CapabilityParityMatrix.StrongLinesTotal() > 0, "强链行合计应为正");',
        '    }',
        '}',
        '',
    ]
    p.write_text('\n'.join(B) + '\n', encoding='utf-8')
    return p


def emit_doc(groups, gaps, regc, execc):
    p = ROOT / 'docs' / 'CAPABILITY_PARITY_MATRIX.md'
    executed = sum(1 for g in groups if g['state'] == 'executed')
    L = [
        '# 能力面对照矩阵（Godot 功能面 ↔ Yama 静态证据）', '',
        '> 由 `scripts/gen_parity_matrix.py` 生成；数据快照 `docs/capability_parity_matrix.json`。',
        '> 单一数据源：注册表清单（typeof 登记）、两层执行清单（真实执行）、有效代码台账（A1a/A1b/A2 行数）。', '',
        '## 基准的诚实说明', '',
        '- **Godot 5.0 尚未发布且无官方时间表**：官方发布策略明确写下「4→5 无具体时间表，只在技术上需要破坏兼容性时才做」；',
        '  社区的共识也是「5.x 还很远」。仓库里与 5.0 相关的只有 breaking-change 政策提案，不是功能清单。',
        '- 当前可核对基准是 **Godot 4.x 官方功能面**：4.8-stable（2026-12-10）为最新稳定版，4.9-dev1（2026-12-23）为开发快照；',
        '  功能分组取自官方 features / list_of_features / 官网首页（节点与场景、脚本与 GDExtension、专用 2D、3D 渲染与三渲染器、',
        '  着色器、动画、物理、导航、音频、国际化、Profiler、多人网络、跨平台编辑器、XR、导出与资产工具）。',
        '- 因此本矩阵**不宣称「与 Godot 5.0 打平」**；它只回答：在这些可核对的功能面上，Yama 有多少静态证据、哪些还是空白。', '',
        '## 证据口径（不是能力等价）', '',
        '| 字段 | 含义 |', '| --- | --- |',
        '| `registry` | `SubsystemRegistry.cs` 中 typeof 登记的条目数（登记面，A2 的来源） |',
        '| `execution` | `SubsystemExecutionPlan.cs` + `SubsystemExecutionDeep.cs` 中真实执行/实例化/方法调用条目数 |',
        '| `a1a` | 业务/框架原生调用链行数（审计强分级） |',
        '| `a1b` | 执行驱动链行数（能力自检/运行时引导真实执行，单列披露） |',
        '| `a2` | 仅登记表面引用的行数（登记不等于能力） |',
        '| `state` | `executed`（有真实执行证据）/ `registered`（只有登记）/ `gap`（两者皆无） |', '',
        '静态证据 ≠ 运行时画质、帧率、生产可用性；GPU 主管线端到端、性能与出图基线、生产编辑器与导出矩阵仍缺。', '',
        f'## 汇总：{n_groups(groups)} 组中 **{executed} 组**有真实执行证据，**{len(gaps)} 组**为缺口', '',
        '| 功能面组 | Yama 域 | 登记 | 真实执行 | A1a | A1b | A2 | 状态 |',
        '| --- | --- | ---: | ---: | ---: | ---: | ---: | --- |',
    ]
    for g in groups:
        L.append(f'| `{g["group"]}` | {", ".join("`"+d+"`" for d in g["domains"])} | '
                 f'{g["registry"]} | {g["execution"]} | {g["a1a"]} | {g["a1b"]} | {g["a2"]} | `{g["state"]}` |')
    L += ['', '## 缺口（如实保留）', '']
    if gaps:
        L += [f'- `{g}`' for g in gaps]
    else:
        L.append('- 无：18 组均有真实执行证据（**仍不等于能力打平**，见上文口径）。')
    L += ['', '## 提供的可核对入口', '',
          '| API | 作用 |', '| --- | --- |',
          '| `Items()` / `TryGet(string, out)` | 逐组证据 |',
          '| `Gaps()` / `Coverage()` | 缺口与组级覆盖率 |',
          '| `StrongLinesTotal()` | A1a + A1b 合计（按组求和，组间域可重叠，故与全仓审计值不同） |',
          '| `Verify(out reason)` / `Diagnostics()` | 自校验与诊断串 |', '',
          '## 再生', '',
          '```bash',
          'python3 scripts/gen_parity_matrix.py',
          'python3 scripts/effective_code_audit.py',
          '```', '']
    p.write_text('\n'.join(L), encoding='utf-8')
    return p


def n_groups(groups):
    return len(groups)


def main():
    groups, gaps, regc, execc = build()
    OUT_JSON.write_text(json.dumps({
        'generator': 'scripts/gen_parity_matrix.py',
        'note': 'Godot 4.x 官方功能面分组 -> Yama 静态证据；Godot 5.0 无官方时间表，不宣称打平',
        'groups': groups, 'gaps': gaps,
        'registry_domains': regc, 'execution_domains': execc,
    }, ensure_ascii=False, indent=1), encoding='utf-8')
    print('组数', len(groups), '有执行证据', sum(1 for g in groups if g['state'] == 'executed'),
          '缺口', gaps)
    for f in (emit_cs(groups, gaps, regc, execc), emit_tests(groups, gaps),
              emit_doc(groups, gaps, regc, execc), OUT_JSON):
        print('生成', f.relative_to(ROOT), sum(1 for _ in f.open('rb')), '行')


if __name__ == '__main__':
    main()
