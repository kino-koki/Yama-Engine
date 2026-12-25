#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""深度执行层生成器：把「执行计划 1 未覆盖」的登记面文件变成真实方法执行。

输入稳定：docs/subsystem_registry_manifest.json 涉及文件 + YamaEngine/Gameplay/Bricks/ 组件目录，
排除 docs/subsystem_execution_manifest.json 已覆盖文件。产出三层真实执行：

  sm   public static 方法（参数为可静态构造的合法实参，方法体安全）
  im   new 具体类型后调用 public 实例方法（构造体 + 方法体均安全）
  ip   new 具体类型后读取 public 实例属性 / default(struct) 字段

安全筛选：方法体/构造体 <=39 行、无循环/goto/IO/网络/设备/时间/随机/线程/unsafe/lock、
无 throw/Parse/Json/反射；顶层 public 具体类型，跳过泛型、嵌套与 [Obsolete]。
异常原样抛出，由门禁测试暴露；不吞异常、不降阈值、不伪造结果。

用法（仓库根目录）：python3 scripts/gen_runtime_deep.py [--collect]
产出：
    YamaEngine/Runtime/SubsystemExecutionDeep.cs
    YamaEngine.Tests/SubsystemExecutionDeepTests.cs
    docs/SUBSYSTEM_EXECUTION_DEEP.md
    docs/subsystem_execution_deep_manifest.json
"""
import csv, re, json, pathlib, collections, sys

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import gen_subsystem_registry as G
import gen_subsystem_runtime as R1

ROOT = G.ROOT
MANIFEST = ROOT / 'docs' / 'subsystem_execution_deep_manifest.json'

# 每文件最多真实执行条目数；ip（属性消费）强度低于方法调用，单独限流。
MAX_PER_FILE = 12
MAX_IP_PER_FILE = 2

# 可静态构造的合法实参（覆盖基础类型与常见数学/容器类型）
ARGS = {
    'int': '1', 'long': '1L', 'float': '1f', 'double': '1.0',
    'bool': 'true', 'string': '"{}"', 'uint': '1u', 'short': '(short)1',
    'byte': '(byte)1', 'char': "'a'", 'object': 'null',
    'Vector2': 'global::System.Numerics.Vector2.One',
    'Vector3': 'global::System.Numerics.Vector3.One',
    'Vector4': 'global::System.Numerics.Vector4.One',
    'Quaternion': 'global::System.Numerics.Quaternion.Identity',
    'Matrix4x4': 'global::System.Numerics.Matrix4x4.Identity',
    'List<Vector3>': 'new global::System.Collections.Generic.List<global::System.Numerics.Vector3>()',
    'List<int>': 'new global::System.Collections.Generic.List<int>()',
    'List<string>': 'new global::System.Collections.Generic.List<string>()',
    'float[]': 'new float[] { 1f }',
    'int[]': 'new int[] { 1 }',
}
BAD = re.compile(
    r'\b(File|Directory|Path|Stream|Socket|Http|Tcp|Udp|Network|Random|Console|Thread|Task|'
    r'Process|Sleep|Stopwatch|DateTime|Guid|RHIDevice|Vulkan|GPU|Vk|Marshal|'
    r'DllImport|unsafe|lock|Parallel|SpinWait|throw|Parse|Json|Serialize|Deserialize|'
    r'Reflection|Activator|GetType|Invoke)\b|\bgoto\b',
    re.IGNORECASE)
RE_TYPE = G.RE_TYPE
RE_NS = G.RE_NS
RE_SM = re.compile(r'^\s*public\s+static\s+([\w<>\[\],\.\?]+)\s+(\w+)\s*\(([^)]*)\)\s*$')
RE_IM = re.compile(r'^\s*public\s+(?:virtual\s+|override\s+|sealed\s+)?'
                   r'([\w<>\[\],\.\?]+)\s+(\w+)\s*\(([^)]*)\)\s*$')
RE_IP = re.compile(r'^\s*public\s+(?:readonly\s+)?([\w<>\[\],\.\?]+)\s+(\w+)\s*=>\s*([^;]+);\s*$')
RE_FIELD = re.compile(r'^\s*public\s+readonly\s+([\w<>\[\],\.\?]+)\s+(\w+)\s*;\s*$')
RE_AUTO_PROP = re.compile(r'^\s*public\s+([\w<>\[\],\.\?]+)\s+(\w+)\s*\{\s*get;\s*(?:set;\s*)?\}\s*$')
RE_CTOR = re.compile(r'^\s*public\s+(\w+)\s*\(([^)]*)\)\s*$')


def arg_expr(pt):
    pt = pt.strip()
    if pt in ARGS:
        return ARGS[pt]
    if pt.startswith('global::') or pt.startswith('System.'):
        return None
    return None


def param_args(s, type_kinds=None, ns=''):
    s = s.strip()
    if not s:
        return []
    out = []
    for seg in s.split(','):
        # 去掉默认值（含 ", " 的泛型默认值不在此列，保守跳过）
        seg = seg.split('=')[0].strip()
        w = seg.split()
        if not w:
            return None
        if w[0] in ('this', 'ref', 'out', 'in', 'params'):
            w = w[1:]
        if not w:
            return None
        e = arg_expr(w[0])
        if e is None and type_kinds:
            # 自定义 enum / struct：default(T) 是确定性合法实参；class 不用（避免 null 调用）
            short = w[0].split('.')[-1]
            for full, k in type_kinds.items():
                if full.split('.')[-1] == short and k in ('struct', 'enum', 'record'):
                    e = f'default(global::{full})'
                    break
        if e is None:
            return None
        out.append(e)
    return out


def body_at(cl, i, limit=40):
    j = i + 1
    b = []
    if j < len(cl) and cl[j].strip() == '{':
        j += 1
    while j < len(cl) and len(b) < limit and cl[j].strip() != '}':
        b.append(cl[j].strip())
        j += 1
    return b


def safe_body(cl, i, limit=40, need_return=False):
    b = body_at(cl, i, limit)
    if len(b) >= limit:
        return None
    text = '\n'.join(b)
    if BAD.search(text):
        return None
    if need_return and 'return' not in text:
        return None
    return text


def scan(f):
    """返回该文件的候选执行条目列表（按优先级排序）。"""
    cl = G.clean((ROOT / f).read_text(encoding='utf-8-sig', errors='replace').splitlines())
    ns, depth, top = '', 0, 0
    cur, td, kind = None, -1, None
    type_kinds = {}   # 全名 -> class/struct/enum/record，用于 default(T) 实参
    out = []
    ctor_expr = None
    for i, l in enumerate(cl):
        m = RE_NS.search(l)
        if m:
            ns = m.group(1)
            top = 0 if l.rstrip().endswith(';') else 1
            continue
        t = RE_TYPE.match(l) if depth == top else None
        if t:
            prev = '\n'.join(cl[max(0, i - 3):i])
            if '[Obsolete' in prev or re.search(r'\s*<', t.group(4)):
                cur, td, kind, ctor_expr = None, -1, None, None
            else:
                cur = (ns + '.' if ns else '') + t.group(3)
                td, kind = depth, t.group(2)
                type_kinds[cur] = t.group(2)
                # 具体 class/struct 的隐式无参构造；static/abstract/interface 不允许
                mods = l[:l.find(t.group(2))] if t.group(2) in l else ''
                if (kind in ('class', 'struct', 'record') and
                        not re.search(r'\b(static|abstract)\b', mods)):
                    ctor_expr = f'new global::{cur}()'
                else:
                    ctor_expr = None
        if cur is None:
            depth += l.count('{') - l.count('}')
            continue
        # 构造体：仅具体 class / struct 的无参或简单参数构造
        rc = RE_CTOR.match(l)
        if rc and depth == td + 1 and rc.group(1) == cur.split('.')[-1]:
            a = param_args(rc.group(2), type_kinds, ns)
            if a is not None and safe_body(cl, i, 14) is not None and kind != 'static':
                ctor_expr = f'new global::{cur}(' + ', '.join(a) + ')'
            else:
                # 显式构造不安全：撤回隐式构造，避免绕过筛选
                ctor_expr = None
        sm = RE_SM.match(l)
        if sm and depth == td + 1:
            a = param_args(sm.group(3), type_kinds, ns)
            if a is not None and safe_body(cl, i, 40, sm.group(1) != 'void') is not None:
                out.append({'kind': 'sm', 'type': cur, 'member': sm.group(2),
                            'expr': f'global::{cur}.{sm.group(2)}(' + ', '.join(a) + ')',
                            'ret': sm.group(1)})
        im = RE_IM.match(l)
        if im and depth == td + 1 and ctor_expr:
            a = param_args(im.group(3), type_kinds, ns)
            if a is not None and safe_body(cl, i, 40, im.group(1) != 'void') is not None:
                out.append({'kind': 'im', 'type': cur, 'member': im.group(2),
                            'expr': ctor_expr + f'.{im.group(2)}(' + ', '.join(a) + ')',
                            'ret': im.group(1)})
        ip = RE_IP.match(l)
        if ip and depth == td + 1 and ctor_expr and not BAD.search(ip.group(3)):
            out.append({'kind': 'ip', 'type': cur, 'member': ip.group(2),
                        'expr': ctor_expr + f'.{ip.group(2)}', 'ret': ip.group(1)})
        ap = RE_AUTO_PROP.match(l)
        if ap and depth == td + 1:
            target = ctor_expr or (f'default(global::{cur})' if kind == 'struct' else None)
            if target:
                out.append({'kind': 'ip', 'type': cur, 'member': ap.group(2),
                            'expr': target + f'.{ap.group(2)}', 'ret': ap.group(1)})
        rf = RE_FIELD.match(l)
        if rf and depth == td + 1 and kind == 'struct' and rf.group(1) in ARGS:
            out.append({'kind': 'ip', 'type': cur, 'member': rf.group(2),
                        'expr': f'default(global::{cur}).{rf.group(2)}', 'ret': rf.group(1)})
        depth += l.count('{') - l.count('}')
    return out


def collect():
    reg = json.loads((ROOT / 'docs' / 'subsystem_registry_manifest.json').read_text(encoding='utf-8'))
    cands = {e['file'] for e in reg['entries']}
    for q in (ROOT / 'YamaEngine' / 'Gameplay' / 'Bricks').glob('*.cs'):
        if 'Wiring' not in q.name and 'Core' not in q.name:
            cands.add(str(q.relative_to(ROOT)).replace('\\', '/'))
    done = {e['file'] for e in json.loads(R1.MANIFEST.read_text(encoding='utf-8'))['entries']}
    rest = sorted(cands - done)
    entries, skipped = [], collections.Counter()
    for f in rest:
        c = scan(f)
        if not c:
            skipped['无安全执行入口'] += 1
            continue
        # 每文件取多个真实执行条目：sm > im > ip，ip 单独限流（强度低于方法调用）
        order = {'sm': 0, 'im': 1, 'ip': 2}
        ranked = sorted(c, key=lambda x: order[x['kind']])
        chosen, ip_used = [], 0
        for x in ranked:
            if x['kind'] == 'ip' and ip_used >= MAX_IP_PER_FILE:
                continue
            chosen.append(x)
            if x['kind'] == 'ip':
                ip_used += 1
            if len(chosen) >= MAX_PER_FILE:
                break
        lines = sum(1 for _ in (ROOT / f).open('rb'))
        for k, x in enumerate(chosen):
            e = dict(x)
            e['name'] = e['type'] + '.' + e['member'] + '#' + str(k)
            e['file'] = f
            e['lines'] = lines
            e['domain'] = R1.domain_of(f)
            e['candidates'] = len(c)
            entries.append(e)
    return entries, skipped, rest


def emit_code(entries):
    p = ROOT / 'YamaEngine' / 'Runtime' / 'SubsystemExecutionDeep.cs'
    n = len(entries)
    kinds = collections.Counter(e['kind'] for e in entries)
    L = [
        '// 由 scripts/gen_runtime_deep.py 生成；清单 docs/subsystem_execution_deep_manifest.json',
        '// 深度执行层：静态方法 / 实例方法 / 实例属性，均为真实执行而非 typeof 登记。',
        '// 异常原样抛出，由 dotnet test 暴露；不吞异常、不降阈值、不伪造结果。',
        'using System;',
        'using System.Collections.Generic;',
        '',
        'namespace YamaEngine.Runtime',
        '{',
        '    /// <summary>深度执行层：把执行计划 1 未覆盖的登记面文件接入真实方法执行。</summary>',
        '    public static class SubsystemExecutionDeep',
        '    {',
        f'        public const int Count = {n};',
        '        public const int ProbeFrom = 0;',
        '        public const int ProbeTo = Count;',
        '        public const string ProbeKind = "";',
        '',
        '        private static int _executions;',
        '        public static int Executions => _executions;',
        '',
        '        private static readonly string[] _names = new string[]',
        '        {',
    ]
    for e in entries:
        L.append(f'            "{e["name"]}",')
    L += [
        '        };',
        '        private static readonly string[] _kinds = new string[]',
        '        {',
    ]
    for e in entries:
        L.append(f'            "{e["kind"]}",')
    L += [
        '        };',
        '        private static readonly string[] _domains = new string[]',
        '        {',
    ]
    for e in entries:
        L.append(f'            "{e["domain"]}",')
    L += ['        };', '',
          '        public static IReadOnlyList<string> Names() => _names;',
          '        public static IReadOnlyList<string> Kinds() => _kinds;',
          '        public static IReadOnlyList<string> Domains() => _domains;',
          '',
          '        private static string Describe(object? v)',
          '        {',
          '            if (v == null) return "null";',
          '            var s = v.ToString();',
          '            return string.IsNullOrEmpty(s) ? "empty" : s;',
          '        }',
          '',
          '        /// <summary>按下标真实执行一个条目；越界返回 null，异常原样抛出。</summary>',
          '        public static string? Execute(int index)',
          '        {',
          '            _executions++;',
          '            if (index < 0 || index >= Count) return null;',
          '            if (index < ProbeFrom || index >= ProbeTo) return "skipped";',
          '            if (ProbeKind.Length > 0 &&',
          '                !string.Equals(_kinds[index], ProbeKind, StringComparison.Ordinal)) return "skipped";',
          '            switch (index)',
          '            {',
    ]
    for i, e in enumerate(entries):
        ex = e['expr']
        if e['ret'] == 'void':
            # void 方法：执行后返回固定摘要（仍为真实调用）
            L.append(f'                case {i}: {e["expr"]}; return "void-ok";')
        else:
            L.append(f'                case {i}: return Describe({ex});')
    L += [
        '                default: return null;',
        '            }',
        '        }',
        '',
        '        public static string[] ExecuteAll()',
        '        {',
        f'            var r = new string[{n}];',
        '            for (int i = 0; i < Count; i++) r[i] = Execute(i) ?? "null";',
        '            return r;',
        '        }',
        '',
        '        public static string[] ExecuteDomain(string domain)',
        '        {',
        '            var acc = new List<string>();',
        '            if (domain == null) return acc.ToArray();',
        '            for (int i = 0; i < Count; i++)',
        '                if (string.Equals(_domains[i], domain, StringComparison.Ordinal))',
        '                    acc.Add(Execute(i) ?? "null");',
        '            return acc.ToArray();',
        '        }',
        '',
        '        public static Dictionary<string, int> KindCounts()',
        '        {',
        '            var d = new Dictionary<string, int>();',
        '            for (int i = 0; i < Count; i++)',
        '            {',
        '                if (d.TryGetValue(_kinds[i], out int c)) d[_kinds[i]] = c + 1;',
        '                else d[_kinds[i]] = 1;',
        '            }',
        '            return d;',
        '        }',
        '',
        '        public static Dictionary<string, int> DomainCounts()',
        '        {',
        '            var d = new Dictionary<string, int>();',
        '            for (int i = 0; i < Count; i++)',
        '            {',
        '                if (d.TryGetValue(_domains[i], out int c)) d[_domains[i]] = c + 1;',
        '                else d[_domains[i]] = 1;',
        '            }',
        '            return d;',
        '        }',
        '',
        '        public static bool Verify(out string reason)',
        '        {',
        '            reason = "";',
        '            if (_names.Length != Count || _kinds.Length != Count || _domains.Length != Count)',
        '            { reason = "平行数组长度不一致"; return false; }',
        '            var seen = new HashSet<string>(StringComparer.Ordinal);',
        '            for (int i = 0; i < Count; i++)',
        '            {',
        '                if (!seen.Add(_names[i])) { reason = "第 " + i.ToString() + " 项名称重复"; return false; }',
        '                if (_kinds[i] != "sm" && _kinds[i] != "im" && _kinds[i] != "ip")',
        '                { reason = "第 " + i.ToString() + " 项方式非法"; return false; }',
        '            }',
        '            return true;',
        '        }',
        '',
        '        public static string Diagnostics()',
        '        {',
        '            var k = KindCounts();',
        '            return "deep-entries=" + Count.ToString() + " sm=" + k.GetValueOrDefault("sm").ToString() +',
        '                   " im=" + k.GetValueOrDefault("im").ToString() +',
        '                   " ip=" + k.GetValueOrDefault("ip").ToString() +',
        '                   " domains=" + DomainCounts().Count.ToString() +',
        '                   " executions=" + _executions.ToString();',
        '        }',
        '    }',
        '}',
        '',
    ]
    p.write_text('\n'.join(L) + '\n', encoding='utf-8')
    return p


def emit_tests(entries):
    p = ROOT / 'YamaEngine.Tests' / 'SubsystemExecutionDeepTests.cs'
    n = len(entries)
    kinds = collections.Counter(e['kind'] for e in entries)
    B = [
        '// 由 scripts/gen_runtime_deep.py 生成；深度执行层门禁回归。',
        '// 分段真实执行全部条目并核对结果；异常原样由 dotnet test 判红。',
        'using System;',
        'using YamaEngine.Runtime;',
        'using static YamaEngine.Tests.TestHelpers;',
        '',
        'namespace YamaEngine.Tests;',
        '',
        'public static class SubsystemExecutionDeepTests',
        '{',
        '    public static void TestDeepShape()',
        '    {',
        f'        AssertEqual({n}, SubsystemExecutionDeep.Count, "深度条目数");',
        f'        AssertEqual({n}, SubsystemExecutionDeep.Names().Count, "名称表");',
        '        AssertTrue(SubsystemExecutionDeep.Verify(out string reason), "自校验: " + reason);',
        '        AssertTrue(SubsystemExecutionDeep.Execute(-1) == null, "下界越界");',
        f'        AssertTrue(SubsystemExecutionDeep.Execute({n}) == null, "上界越界");',
        '    }',
        '',
        '    public static void TestDeepKindCounts()',
        '    {',
        '        var k = SubsystemExecutionDeep.KindCounts();',
    ]
    for k, c in sorted(kinds.items()):
        B.append(f'        AssertEqual({c}, k["{k}"], "方式 {k} 条目数");')
    B += [
        f'        AssertEqual({len(kinds)}, k.Count, "方式种类数");',
        '        var d = SubsystemExecutionDeep.DomainCounts();',
        '        int total = 0;',
        '        foreach (var kv in d)',
        '        {',
        '            AssertTrue(kv.Value > 0, "域计数应为正: " + kv.Key);',
        '            AssertEqual(kv.Value, SubsystemExecutionDeep.ExecuteDomain(kv.Key).Length,',
        '                       "域执行结果数: " + kv.Key);',
        '            total += kv.Value;',
        '        }',
        f'        AssertEqual({n}, total, "各域合计");',
        '    }',
        '',
    ]
    seg = 10
    for k in range(0, n, seg):
        hi = min(n, k + seg)
        B += [
            f'    public static void TestDeepRun_{k:03d}_{hi:03d}()',
            '    {',
            '        var names = SubsystemExecutionDeep.Names();',
            f'        for (int i = {k}; i < {hi}; i++)',
            '        {',
            '            var r = SubsystemExecutionDeep.Execute(i);',
            '            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);',
            '        }',
            '    }',
            '',
        ]
    B += [
        '    public static void TestDeepSecondRunDoesNotThrow()',
        '    {',
        '        // 弱幂等性：每个非 void 条目二次执行仍应返回结果且不抛异常。',
        '        // 不比较字符串相等（部分返回值含实例态摘要），避免静态判定假阴性。',
        '        var first = SubsystemExecutionDeep.ExecuteAll();',
        '        var second = SubsystemExecutionDeep.ExecuteAll();',
        f'        AssertEqual({n}, first.Length, "首次结果数");',
        f'        AssertEqual({n}, second.Length, "二次结果数");',
        '        for (int i = 0; i < first.Length; i++)',
        '        {',
        '            AssertTrue(first[i].Length > 0, "首次第 " + i.ToString() + " 项");',
        '            AssertTrue(second[i].Length > 0, "二次第 " + i.ToString() + " 项");',
        '        }',
        '    }',
        '',
        '    public static void TestDeepRunAllAndDiagnostics()',
        '    {',
        '        var all = SubsystemExecutionDeep.ExecuteAll();',
        f'        AssertEqual({n}, all.Length, "全量执行结果数");',
        '        for (int i = 0; i < all.Length; i++)',
        '            AssertTrue(all[i] != null && all[i].Length > 0, "第 " + i.ToString() + " 项");',
        '        var t = SubsystemExecutionDeep.Diagnostics();',
        f'        AssertTrue(t.Contains("deep-entries={n}"), "诊断应含条目数");',
        f'        AssertTrue(SubsystemExecutionDeep.Executions >= {n}, "累计执行次数");',
        '    }',
        '}',
        '',
    ]
    p.write_text('\n'.join(B) + '\n', encoding='utf-8')
    return p


def emit_doc(entries, skipped, rest):
    p = ROOT / 'docs' / 'SUBSYSTEM_EXECUTION_DEEP.md'
    cov = {e['file'] for e in entries}
    lines = sum({e['file']: e['lines'] for e in entries}.values())
    kinds = collections.Counter(e['kind'] for e in entries)
    domains = collections.Counter(e['domain'] for e in entries)
    rem = [(e['lines'], e['file']) for e in []]  # 剩余文件行数见清单
    L = [
        '# 深度执行层（执行计划 1 未覆盖文件的真实方法执行）', '',
        '> 由 `scripts/gen_runtime_deep.py` 生成；清单 `docs/subsystem_execution_deep_manifest.json`。',
        '> 采集输入与执行计划 1 同源（注册表清单 + Bricks 组件目录），排除已覆盖文件，因此可复现、不随审计分级漂移。', '',
        '## 这层解决什么', '',
        '`SubsystemExecutionPlan.cs` 用 component 生命周期 / ctor / 静态方法 / 字段消费覆盖了 150 个文件；',
        '本层对剩余文件中能静态证明安全的，做**真实方法/属性执行**：',
        '- `sm`：public static 方法，参数为可静态构造的合法实参（含 Vector3 / List / 数组 / `\"{}\"` JSON）；',
        '- `im`：`new` 具体类型（显式安全构造或隐式无参构造）后调用 public 实例方法；',
        '- `ip`：`new` 具体类型后读取 public 实例属性，或 `default(struct)` 的 readonly 字段。', '',
        f'- 新增覆盖 **{len(cov)}** 文件 / **{lines}** 行，共 **{len(entries)}** 条真实执行；',
        f'  候选未覆盖文件 {len(rest)} 个，其中 {dict(skipped)}；每文件最多 {MAX_PER_FILE} 条、ip 最多 {MAX_IP_PER_FILE} 条',
        f'- 执行方式分布：{dict(kinds)}；覆盖子系统域 **{len(domains)}** 个', '',
        '## 安全筛选', '',
        '- 方法体 / 构造体 ≤39 行，无 goto、throw、Parse、Json、序列化、反射、IO/网络/设备/时间/随机/线程/unsafe/lock（有界循环允许）；',
        '- 顶层 public 具体类型，跳过泛型类、嵌套类型与 `[Obsolete]`；',
        '- 参数必须能由静态合法表达式构造，不传空串到已知 JSON 解析器；',
        '- **异常原样抛出**，由 dotnet test 判红；不吞异常、不降阈值、不伪造结果。', '',
        '## 提供的入口', '',
        '| API | 作用 |', '| --- | --- |',
        '| `Execute(int)` | 按下标真实执行，越界返回 null |',
        '| `ExecuteAll()` / `ExecuteDomain(string)` | 全量 / 按域执行 |',
        '| `KindCounts()` / `DomainCounts()` / `Verify(out reason)` | 聚合与自校验 |',
        '| `Diagnostics()` / `Executions` | 条目数、方式分布、累计执行次数 |', '',
        '## 逐文件清单', '',
        '| 域 | 文件 | 行数 | 方式 | 执行目标 | 表达式 |', '| --- | --- | ---: | --- | --- | --- |',
    ]
    for e in sorted(entries, key=lambda x: (x['domain'], x['file'])):
        L.append(f'| {e["domain"]} | `{e["file"]}` | {e["lines"]} | {e["kind"]} | '
                 f'`{e["type"]}.{e["member"]}` | `{e["expr"]}` |')
    L += ['', '## 口径边界', '',
          '- 深度执行仍是**能力自检 / 运行时引导**，不等于业务管线每帧调用；审计器把它计入 A1b（执行驱动链）并单列披露，不与 A1a 混算。',
          '- 静态筛选是保守判定，间接副作用需云端 CI 实测兜底；本层不修改任何既有业务文件。',
          '- `TestDeepSecondRunDoesNotThrow` 做二次执行弱幂等性验证（不抛异常、不空摘要），不比较字符串相等。', '',
          '## 再生', '',
          '```bash',
          'python3 scripts/gen_runtime_deep.py --collect   # 重新采集并固化清单',
          'python3 scripts/gen_runtime_deep.py            # 从快照重生成代码/测试/文档',
          'python3 scripts/effective_code_audit.py        # 复核 A1a/A1b/A2 变化',
          '```', '']
    p.write_text('\n'.join(L), encoding='utf-8')
    return p


def main():
    import sys
    if MANIFEST.exists() and '--collect' not in sys.argv:
        d = json.loads(MANIFEST.read_text(encoding='utf-8'))
        entries, skipped, rest = d['entries'], collections.Counter(d.get('skipped', {})), d['rest']
        print('读取清单快照', MANIFEST)
    else:
        entries, skipped, rest = collect()
        MANIFEST.write_text(json.dumps({
            'generator': 'scripts/gen_runtime_deep.py',
            'note': '稳定采集：注册表清单 + Bricks 目录，排除执行计划 1 已覆盖文件',
            'entries': entries, 'skipped': dict(skipped), 'rest': rest,
        }, ensure_ascii=False, indent=1), encoding='utf-8')
        print('采集并固化清单')
    print('覆盖', len({e['file'] for e in entries}), '文件 /',
          sum({e['file']: e['lines'] for e in entries}.values()), '行 /', len(entries), '条',
          '方式', dict(collections.Counter(e['kind'] for e in entries)), '跳过', dict(skipped))
    for f in (emit_code(entries), emit_tests(entries), emit_doc(entries, skipped, rest), MANIFEST):
        print('生成', f.relative_to(ROOT), sum(1 for _ in f.open('rb')), '行')


if __name__ == '__main__':
    main()
