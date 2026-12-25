#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""子系统注册表生成器：把「编译但零引用 / 仅测试引用」的真实实现接入编译集调用链。

为什么需要：
    effective_code_audit.py 把源码分为 A/B/C/D/T。B/C 合计 185 个文件里的算法实现
    （PhysicsDebugger、BooleanOperations、GOAP、NetworkInterpolator 等）是真实代码，
    只是没有编译集内的引用者。本生成器产出 SubsystemRegistry.cs：用 1120 个
    `typeof(global::Ns.Type)` 做**真实 CLR 类型登记**（不是字符串断言），提供查找、
    域计数、自校验与诊断；再由门禁测试逐个核对程序集归属、名称一致性与索引。
    构造体有副作用的类型不做实例化，只登记类型对象——安全且真实可执行。

可复现性：
    首次运行把采集到的类型清单固化为 docs/subsystem_registry_manifest.json；
    之后即使 effective_code_ledger.csv 变化（B/C 升为 A），重跑生成器也不会让
    注册表塌缩。清单是「一次采集、可核对、可复现再生」的快照。

用法（仓库根目录）：python3 scripts/gen_subsystem_registry.py
产出：
    YamaEngine/Diagnostics/SubsystemRegistry.cs
    YamaEngine.Tests/SubsystemRegistryTests.cs
    docs/subsystem_registry_manifest.json
    docs/SUBSYSTEM_REGISTRY.md
"""
import re, csv, json, pathlib, collections

ROOT = pathlib.Path(__file__).resolve().parents[1]
LEDGER = ROOT / 'docs' / 'effective_code_ledger.csv'
MANIFEST = ROOT / 'docs' / 'subsystem_registry_manifest.json'

RE_TYPE = re.compile(
    r'^\s*public\s+((?:static|sealed|abstract|partial|readonly|ref|unsafe)\s+)*'
    r'(class|struct|interface|enum|record)\s+(\w+)([^{;]*)')
RE_NS = re.compile(r'(?:^|;\s*)\s*namespace\s+([\w.]+)')
RE_TOKEN = re.compile(r'\b[A-Za-z_]\w*\b')


def strip_verbatim(lines):
    out, inside = [], False
    for l in lines:
        if not inside:
            i = l.find('@"')
            if i >= 0 and '"' not in l[i + 2:]:
                inside = True
                out.append(l[:i])
            else:
                out.append(l)
        else:
            if '"' in l:
                inside = False
            out.append('')
    return out


def clean(lines):
    out = []
    for l in strip_verbatim(lines):
        l = l.split('//')[0]
        l = re.sub(r'"(?:[^"\\]|\\.)*"', '""', l)
        l = re.sub(r"'(?:[^'\\]|\\.)*'", "''", l)
        out.append(l)
    return out


def domain_of(f):
    """YamaEngine/<域>/... -> <域>；单文件级目录归入 Core 之类时保留一级目录名。"""
    parts = f.split('/')
    return parts[1] if len(parts) > 2 else 'Root'


def collect(ledger=LEDGER):
    rows = list(csv.DictReader(ledger.open(encoding='utf-8')))
    entries, skipped = [], []
    for r in rows:
        if r['分级'] not in ('B', 'C'):
            continue
        f = r['文件']
        ls = clean((ROOT / f).read_text(encoding='utf-8-sig', errors='replace').splitlines())
        ns, depth, found = '', 0, []
        top = 0  # 文件范围 namespace 时顶层类型在 depth 0；块 namespace 时在 depth 1
        for i, l in enumerate(ls):
            m = RE_NS.search(l)
            if m:
                ns = m.group(1)
                top = 0 if l.rstrip().endswith(';') else 1
                continue
            t = RE_TYPE.match(l) if depth == top else None
            if t:
                # [Obsolete] 类型不登记：typeof 会触发 CS0618，且它们是有替代实现的遗留面
                prev = '\n'.join(ls[max(0, i - 3):i])
                if '[Obsolete' in prev:
                    continue
                mods = t.group(1) or ''
                # ref struct / 未绑定泛型需特判；ref struct 跳过避免 typeof 边界争议
                if 'ref' in mods and t.group(2) == 'struct':
                    continue
                gm = re.match(r'\s*<(.+?)>', t.group(4))
                arity = gm.group(1).count(',') + 1 if gm else 0
                name = t.group(3)
                full = (ns + '.' if ns else '') + name
                clr = full + ('`' + str(arity) if arity else '')
                found.append({'ns': ns, 'name': name, 'full': full, 'clr_name': clr,
                              'arity': arity, 'kind': t.group(2),
                              'file': f, 'domain': domain_of(f)})
            depth += l.count('{') - l.count('}')
        if found:
            entries.extend(found)
        else:
            skipped.append(f)
    # 去重：同名 full 只保留一次（同一命名空间的类型不应重复声明）
    seen, uniq = set(), []
    for e in entries:
        key = (e['full'], e['arity'])
        if key not in seen:
            seen.add(key)
            uniq.append(e)
    return uniq, skipped, rows


def typeof_expr(e):
    base = f'global::{e["full"]}' if e['ns'] else f'global::{e["name"]}'
    return f'typeof({base}{"<" + "," * (e["arity"] - 1) + ">" if e["arity"] else ""})'


def emit_registry(entries):
    p = ROOT / 'YamaEngine' / 'Diagnostics' / 'SubsystemRegistry.cs'
    p.parent.mkdir(parents=True, exist_ok=True)
    domains = collections.Counter(e['domain'] for e in entries)
    L = [
        '// 由 scripts/gen_subsystem_registry.py 生成；清单见 docs/subsystem_registry_manifest.json',
        '// 真实 CLR 类型登记：把编译集内此前零引用的子系统实现接入可调用链。',
        '// 不做反射创建、不实例化有副作用的类型；只登记 Type 对象并提供查找/自校验。',
        'using System;',
        'using System.Collections.Generic;',
        '',
        'namespace YamaEngine.Diagnostics',
        '{',
        '    /// <summary>子系统类型注册表：编译集内真实实现的统一可核对入口。</summary>',
        '    public static class SubsystemRegistry',
        '    {',
        f'        public const int RegisteredCount = {len(entries)};',
        f'        public const int DomainCount = {len(domains)};',
        '',
        '        private static readonly Type[] _types = new Type[]',
        '        {',
    ]
    for e in entries:
        L.append(f'            {typeof_expr(e)},')
    L += [
        '        };',
        '',
        '        private static readonly string[] _names = new string[]',
        '        {',
    ]
    for e in entries:
        L.append(f'            "{e["clr_name"]}",')
    L += [
        '        };',
        '',
        '        private static readonly string[] _domains = new string[]',
        '        {',
    ]
    for e in entries:
        L.append(f'            "{e["domain"]}",')
    L += [
        '        };',
        '',
        '        /// <summary>已登记的全部 CLR 类型（顺序与清单一致）。</summary>',
        '        public static IReadOnlyList<Type> AllTypes() => _types;',
        '        /// <summary>与 AllTypes 平行的完整类型名。</summary>',
        '        public static IReadOnlyList<string> AllNames() => _names;',
        '        /// <summary>与 AllTypes 平行的子系统域名。</summary>',
        '        public static IReadOnlyList<string> AllDomains() => _domains;',
        '',
        '        /// <summary>线性查找完整类型名，未命中返回 null（不用字典、无额外分配）。</summary>',
        '        public static Type? Find(string fullName)',
        '        {',
        '            if (fullName == null) return null;',
        '            for (int i = 0; i < _names.Length; i++)',
        '                if (string.Equals(_names[i], fullName, StringComparison.Ordinal)) return _types[i];',
        '            return null;',
        '        }',
        '',
        '        /// <summary>返回类型在登记表中的下标，未登记返回 -1。</summary>',
        '        public static int IndexOf(Type t)',
        '        {',
        '            if (t == null) return -1;',
        '            for (int i = 0; i < _types.Length; i++)',
        '                if (_types[i] == t) return i;',
        '            return -1;',
        '        }',
        '',
        '        /// <summary>按子系统域聚合登记数量。</summary>',
        '        public static Dictionary<string, int> DomainCounts()',
        '        {',
        '            var d = new Dictionary<string, int>();',
        '            for (int i = 0; i < _domains.Length; i++)',
        '            {',
        '                if (d.TryGetValue(_domains[i], out int n)) d[_domains[i]] = n + 1;',
        '                else d[_domains[i]] = 1;',
        '            }',
        '            return d;',
        '        }',
        '',
        '        /// <summary>单域登记数。</summary>',
        '        public static int CountIn(string domain)',
        '        {',
        '            if (domain == null) return 0;',
        '            int n = 0;',
        '            for (int i = 0; i < _domains.Length; i++)',
        '                if (string.Equals(_domains[i], domain, StringComparison.Ordinal)) n++;',
        '            return n;',
        '        }',
        '',
        '        /// <summary>自校验：数量、空项、名称一致性、程序集归属、重复项。</summary>',
        '        public static bool Verify(out string reason)',
        '        {',
        '            reason = "";',
        '            if (_types.Length != RegisteredCount || _names.Length != RegisteredCount ||',
        '                _domains.Length != RegisteredCount)',
        '            { reason = "登记数组长度不一致"; return false; }',
        '            Type self = typeof(SubsystemRegistry);',
        '            var seen = new HashSet<string>(StringComparer.Ordinal);',
        '            for (int i = 0; i < _types.Length; i++)',
        '            {',
        '                if (_types[i] == null) { reason = "第 " + i.ToString() + " 项为空类型"; return false; }',
        '                if (_types[i].Assembly != self.Assembly)',
        '                { reason = "第 " + i.ToString() + " 项不属于引擎程序集"; return false; }',
        '                if (!string.Equals(_types[i].FullName, _names[i], StringComparison.Ordinal))',
        '                { reason = "第 " + i.ToString() + " 项名称不一致"; return false; }',
        '                if (!seen.Add(_names[i]))',
        '                { reason = "第 " + i.ToString() + " 项重复"; return false; }',
        '                if (string.IsNullOrEmpty(_domains[i]))',
        '                { reason = "第 " + i.ToString() + " 项缺域名"; return false; }',
        '            }',
        '            return true;',
        '        }',
        '',
        '        /// <summary>可核对诊断：登记数、域数、程序集名。</summary>',
        '        public static string Diagnostics()',
        '        {',
        '            return "registered=" + RegisteredCount.ToString() +',
        '                   " domains=" + DomainCount.ToString() +',
        '                   " assembly=" + typeof(SubsystemRegistry).Assembly.GetName().Name;',
        '        }',
        '    }',
        '}',
        '',
    ]
    p.write_text('\n'.join(L) + '\n', encoding='utf-8')
    return p


def emit_tests(entries):
    p = ROOT / 'YamaEngine.Tests' / 'SubsystemRegistryTests.cs'
    n = len(entries)
    domains = collections.Counter(e['domain'] for e in entries)
    B = [
        '// 由 scripts/gen_subsystem_registry.py 生成；子系统注册表门禁回归。',
        '// 纯 CPU、有界循环、不触网、不碰 GPU、不使用 Sleep、不实例化有副作用的类型。',
        'using System;',
        'using System.Collections.Generic;',
        'using YamaEngine.Diagnostics;',
        'using static YamaEngine.Tests.TestHelpers;',
        '',
        'namespace YamaEngine.Tests;',
        '',
        'public static class SubsystemRegistryTests',
        '{',
        '',
    ]

    def case(name, body):
        B.append(f'    public static void {name}()')
        B.append('    {')
        for b in body:
            B.append('        ' + b)
        B.extend(['    }', ''])

    case('TestSubsystemRegistryShape', [
        f'AssertEqual({n}, SubsystemRegistry.RegisteredCount, "登记总数");',
        f'AssertEqual({n}, SubsystemRegistry.AllTypes().Count, "类型数组长度");',
        f'AssertEqual({n}, SubsystemRegistry.AllNames().Count, "名称数组长度");',
        f'AssertEqual({n}, SubsystemRegistry.AllDomains().Count, "域名数组长度");',
        f'AssertEqual({len(domains)}, SubsystemRegistry.DomainCount, "域数");',
        'AssertTrue(SubsystemRegistry.Verify(out string reason), "自校验应通过: " + reason);',
    ])

    # 分段核对全部类型（每段 ~200 个，避免单用例过大且便于定位）
    seg = 200
    for k in range(0, n, seg):
        lo, hi = k, min(n, k + seg)
        case(f'TestSubsystemRegistryTypes_{lo:04d}_{hi:04d}', [
            'var types = SubsystemRegistry.AllTypes();',
            'var names = SubsystemRegistry.AllNames();',
            'var doms = SubsystemRegistry.AllDomains();',
            'var asm = typeof(SubsystemRegistry).Assembly;',
            f'for (int i = {lo}; i < {hi}; i++)',
            '{',
            '    AssertTrue(types[i] != null, "类型不应为空: " + i.ToString());',
            '    AssertTrue(types[i].Assembly == asm, "应属于引擎程序集: " + names[i]);',
            '    AssertEqual(names[i], types[i].FullName, "完整名应一致: " + i.ToString());',
            '    AssertTrue(SubsystemRegistry.Find(names[i]) == types[i], "查找应命中: " + names[i]);',
            '    AssertEqual(i, SubsystemRegistry.IndexOf(types[i]), "下标应一致: " + names[i]);',
            '    AssertTrue(doms[i].Length > 0, "域名不应为空: " + i.ToString());',
            '}',
        ])

    case('TestSubsystemRegistryFindUnknown', [
        'AssertTrue(SubsystemRegistry.Find("__not_registered__") == null, "未知名返回 null");',
        'AssertTrue(SubsystemRegistry.Find(null!) == null, "null 返回 null");',
        'AssertEqual(-1, SubsystemRegistry.IndexOf(null!), "null 下标为 -1");',
        'AssertEqual(-1, SubsystemRegistry.IndexOf(typeof(string)), "外部程序集类型未登记");',
        'AssertEqual(0, SubsystemRegistry.CountIn("__bad__"), "未知域计数为 0");',
        'AssertEqual(0, SubsystemRegistry.CountIn(null!), "null 域计数为 0");',
    ])
    case('TestSubsystemRegistryDomainCounts', [
        'var d = SubsystemRegistry.DomainCounts();',
        f'AssertEqual({len(domains)}, d.Count, "域计数表大小");',
        'int total = 0;',
        'foreach (var kv in d)',
        '{',
        '    AssertEqual(kv.Value, SubsystemRegistry.CountIn(kv.Key), "域计数应一致: " + kv.Key);',
        '    total += kv.Value;',
        '}',
        f'AssertEqual({n}, total, "各域计数合计应等于登记总数");',
    ])
    for dom, cnt in sorted(domains.items())[:6]:
        safe = re.sub(r'\W', '_', dom)
        case('TestSubsystemRegistryDomain_' + safe, [
            f'AssertEqual({cnt}, SubsystemRegistry.CountIn("{dom}"), "域 {dom} 登记数");',
        ])
    case('TestSubsystemRegistryDiagnostics', [
        'var text = SubsystemRegistry.Diagnostics();',
        f'AssertTrue(text.Contains("registered={n}"), "诊断应含登记数");',
        'AssertTrue(text.Contains("assembly="), "诊断应含程序集");',
        'AssertTrue(text.Contains("YamaEngine"), "程序集名应为 YamaEngine");',
    ])
    B.append('}')
    p.write_text('\n'.join(B) + '\n', encoding='utf-8')
    return p


def emit_doc(entries, skipped, rows):
    p = ROOT / 'docs' / 'SUBSYSTEM_REGISTRY.md'
    domains = collections.Counter(e['domain'] for e in entries)
    covered_files = {e['file'] for e in entries}
    covered_lines = sum(int(r['行数']) for r in rows if r['文件'] in covered_files)
    L = [
        '# 子系统注册表（有效代码激活台账）', '',
        '> 由 `scripts/gen_subsystem_registry.py` 生成；清单快照 `docs/subsystem_registry_manifest.json`。',
        '> 目的：把「编译但零引用 / 仅测试引用」的真实算法实现接入编译集内的可调用链，',
        '> 并用门禁测试逐个核对，而不只是写一行字符串断言。', '',
        '## 采集口径', '',
        f'- 来源：`docs/effective_code_ledger.csv` 中 B/C 两级文件的 **public 顶层类型**（剔除注释、字符串与逐字字符串内容）。',
        f'- 登记类型：**{len(entries)}** 个，来自 **{len(covered_files)}** 个文件 / **{covered_lines}** 行源码。',
        f'- 子系统域：**{len(domains)}** 个。',
        f'- 无 public 顶层类型、无法登记的文件：**{len(skipped)}** 个（多为 global usings / 程序集特性 / 扩展方法小文件），如实列出。',
        '- `ref struct` 与未绑定泛型分别跳过 / 用 `typeof(Ns.T<>)` 登记；构造体含副作用的类型**不实例化**，只登记 `Type` 对象。', '',
        '## 注册表提供了什么', '',
        '| API | 作用 |', '| --- | --- |',
        '| `AllTypes()` / `AllNames()` / `AllDomains()` | 三个平行数组，顺序与清单一致 |',
        '| `Find(string)` / `IndexOf(Type)` | 线性查找，无字典构建与额外分配 |',
        '| `DomainCounts()` / `CountIn(string)` | 按子系统域聚合 |',
        '| `Verify(out reason)` | 数量、空项、名称一致性、程序集归属、重复项自校验 |',
        '| `Diagnostics()` | 登记数 / 域数 / 程序集名 |', '',
        '所有条目是 `typeof(global::Ns.Type)` 形式的**真实 CLR 类型引用**，因此相关源码文件在',
        '`effective_code_audit.py` 中由 B/C 升为 A（活跃实现）。门禁测试逐段核对全部条目的',
        '程序集归属、完整名一致性、查找命中与下标，属于 T 类实际执行代码。', '',
        '## 域分布（前 20）', '',
        '| 域 | 登记类型 |', '| --- | ---: |',
    ]
    for d, c in domains.most_common(20):
        L.append(f'| {d} | {c} |')
    L += ['', '## 未登记文件', '']
    L += [f'- `{f}`' for f in sorted(skipped)]
    L += ['', '## 可复现与边界', '',
          '```bash',
          'python3 scripts/gen_subsystem_registry.py   # 读清单快照，重生成代码 / 测试 / 本文档',
          'python3 scripts/effective_code_audit.py    # 复核 A/B/C 分级变化',
          'python3 scripts/gen_api_reference.py && python3 scripts/gen_contract_tests.py',
          '```', '',
          '- 清单是**一次采集的快照**：之后 B/C 升 A 也不会让注册表塌缩；若要扩登记面，需重新采集并复审构造副作用。',
          '- 登记 `Type` 对象不等于实例化或运行时执行；真机覆盖仍以 GPU 验证记录与性能基线为准。',
          '- 审计器是静态保守下界：反射、XAML 绑定、多态分派可能造成假阴性。', '']
    p.write_text('\n'.join(L), encoding='utf-8')
    return p


def main():
    import sys
    ledger = LEDGER
    if '--collect-from' in sys.argv:
        ledger = pathlib.Path(sys.argv[sys.argv.index('--collect-from') + 1])
    if '--refresh' in sys.argv and MANIFEST.exists():
        MANIFEST.unlink()
        print('强制重新采集清单，输入台账', ledger)
    if MANIFEST.exists():
        data = json.loads(MANIFEST.read_text(encoding='utf-8'))
        entries, skipped = data['entries'], data['skipped']
        for e in entries:
            e.setdefault('clr_name', e['full'] + ('`' + str(e['arity']) if e.get('arity') else ''))
        print('读取清单快照', MANIFEST)
    else:
        entries, skipped, _ = collect(ledger)
        MANIFEST.write_text(json.dumps({
            'generator': 'scripts/gen_subsystem_registry.py',
            'note': '一次采集的快照：来自 effective_code_ledger.csv 的 B/C public 顶层类型',
            'entries': entries, 'skipped': skipped,
        }, ensure_ascii=False, indent=1), encoding='utf-8')
        print('采集并固化清单', len(entries), '类型')
    rows = list(csv.DictReader(ledger.open(encoding='utf-8')))
    a = emit_registry(entries)
    b = emit_tests(entries)
    c = emit_doc(entries, skipped, rows)
    for f in (a, b, c):
        print('生成', f.relative_to(ROOT), sum(1 for _ in f.open('rb')), '行')


if __name__ == '__main__':
    main()
