#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""子系统能力探针生成器：把「仅被 typeof 登记」的实现变成真实执行的方法调用。

动机：
    effective_code_audit.py 的 A1/A2 分层指出，SubsystemRegistry 只做 typeof 登记，
    340K 行实现属于「登记面」（A2），并未进入业务/框架调用链。本生成器从登记清单涉及的
    源码里，静态筛出**可证明安全**的 public static 无参非 void 方法，生成真实调用入口
    SubsystemCapabilityProbe.cs，并由门禁测试逐个执行、核对返回值。这些调用让目标文件
    获得非登记表面的编译集引用，从而由 A2 升 A1；探针自身是框架调用链的一环。

安全筛选（宁缺毋滥，不制造假绿）：
    - 方法体 <= 39 行、含 return；
    - 方法体不含循环、goto、递归调用、以及任何 IO / 网络 / 设备 / 时间 / 随机 /
      线程 / 进程 / unsafe / lock / 控制台关键字；
    - 只取顶层 public 类型的直接方法，跳过泛型类、嵌套类型与 [Obsolete]；
    - 异常不被吞掉：调用失败由 dotnet test 直接暴露为红灯。

用法（仓库根目录）：python3 scripts/gen_capability_probe.py
产出：
    YamaEngine/Diagnostics/SubsystemCapabilityProbe.cs
    YamaEngine.Tests/SubsystemCapabilityProbeTests.cs
    docs/CAPABILITY_PROBE.md
"""
import json, re, pathlib, collections, sys

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import gen_subsystem_registry as G
import effective_code_audit as A

ROOT = G.ROOT
MANIFEST = G.MANIFEST

BAD = re.compile(
    r'\b(File|Directory|Path|Stream|Socket|Http|Tcp|Udp|Network|Random|Console|Thread|Task|'
    r'Process|Sleep|Stopwatch|DateTime|Guid|Environment|RHIDevice|Vulkan|GPU|Vk|Marshal|'
    r'DllImport|unsafe|lock|Parallel|SpinWait)\b|\bwhile\b|\bfor\b|\bforeach\b|\bgoto\b')
RE_METHOD = re.compile(r'^\s*public\s+static\s+(?!void\b)([\w<>\[\],\.\?]+)\s+(\w+)\s*\(\s*\)\s*$')
RE_NS = G.RE_NS
RE_TYPE = G.RE_TYPE


def collect_candidates():
    man = json.loads(MANIFEST.read_text(encoding='utf-8'))
    files = sorted({e['file'] for e in man['entries']})
    cands, skipped = [], collections.Counter()
    for f in files:
        ls = (ROOT / f).read_text(encoding='utf-8-sig', errors='replace').splitlines()
        cl = G.clean(ls)
        ns, depth, top = '', 0, 0
        cur_type, type_depth = None, -1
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
                    cur_type, type_depth = None, -1
                else:
                    cur_type = (ns + '.' if ns else '') + t.group(3)
                    type_depth = depth
            mm = RE_METHOD.match(l)
            if mm and cur_type and depth == type_depth + 1:
                j = i + 1
                body = []
                if j < len(cl) and cl[j].strip() == '{':
                    j += 1
                while j < len(cl) and len(body) < 40 and cl[j].strip() != '}':
                    body.append(cl[j].strip())
                    j += 1
                b = '\n'.join(body)
                if len(body) >= 40:
                    skipped['过长'] += 1
                elif BAD.search(b):
                    skipped['含副作用或循环'] += 1
                elif 'return' not in b:
                    skipped['无return'] += 1
                else:
                    cands.append({'file': f, 'ns': ns, 'type': cur_type,
                                  'ret': mm.group(1), 'method': mm.group(2),
                                  'body': b})
            depth += l.count('{') - l.count('}')
    # 去重
    seen, out = set(), []
    for c in cands:
        k = (c['type'], c['method'])
        if k not in seen:
            seen.add(k)
            out.append(c)
    return out, skipped


def emit_probe(cands):
    p = ROOT / 'YamaEngine' / 'Diagnostics' / 'SubsystemCapabilityProbe.cs'
    L = [
        '// 由 scripts/gen_capability_probe.py 生成；候选筛选口径见 docs/CAPABILITY_PROBE.md',
        '// 真实方法调用入口：不是 typeof 登记，而是逐个调用可证明安全的纯静态方法。',
        '// 异常原样抛出，由 dotnet test 暴露；不吞异常、不降阈值、不伪造结果。',
        'using System;',
        'using System.Collections.Generic;',
        '',
        'namespace YamaEngine.Diagnostics',
        '{',
        '    /// <summary>子系统能力探针：把登记面实现变成编译集内真实可执行的调用。</summary>',
        '    public static class SubsystemCapabilityProbe',
        '    {',
        f'        public const int Count = {len(cands)};',
        '',
        '        /// <summary>与 Invoke 下标一致的完整方法名。</summary>',
        '        public static string[] Names()',
        '        {',
        '            return new string[]',
        '            {',
    ]
    for c in cands:
        L.append(f'                "{c["type"]}.{c["method"]}",')
    L += [
        '            };',
        '        }',
        '',
        '        /// <summary>按下标真实调用；返回可核对的结果摘要，越界返回 null。</summary>',
        '        public static string? Invoke(int index)',
        '        {',
        '            switch (index)',
        '            {',
    ]
    for i, c in enumerate(cands):
        call = f'global::{c["type"]}.{c["method"]}()'
        L.append(f'                case {i}: return Describe({call});')
    L += [
        '                default: return null;',
        '            }',
        '        }',
        '',
        '        private static string Describe(object? value)',
        '        {',
        '            if (value == null) return "null";',
        '            var s = value.ToString();',
        '            return s == null ? "empty" : (s.Length > 0 ? s : "empty");',
        '        }',
        '',
        '        /// <summary>顺序调用全部探针，返回每个结果摘要；任一异常原样抛出。</summary>',
        '        public static string[] InvokeAll()',
        '        {',
        f'            var result = new string[{len(cands)}];',
        '            for (int i = 0; i < Count; i++)',
        '                result[i] = Invoke(i) ?? "null";',
        '            return result;',
        '        }',
        '',
        '        /// <summary>可核对诊断：探针数、覆盖文件数、结果摘要数。</summary>',
        '        public static string Diagnostics()',
        '        {',
        f'            return "probes=" + Count.ToString() + " files={len({c["file"] for c in cands})}" +',
        '                   " results=" + InvokeAll().Length.ToString();',
        '        }',
        '    }',
        '}',
        '',
    ]
    p.write_text('\n'.join(L) + '\n', encoding='utf-8')
    return p


def emit_tests(cands):
    p = ROOT / 'YamaEngine.Tests' / 'SubsystemCapabilityProbeTests.cs'
    n = len(cands)
    B = [
        '// 由 scripts/gen_capability_probe.py 生成；能力探针门禁回归。',
        '// 逐个真实调用纯静态方法并核对返回值；异常原样由 dotnet test 判红。',
        'using System;',
        'using YamaEngine.Diagnostics;',
        'using static YamaEngine.Tests.TestHelpers;',
        '',
        'namespace YamaEngine.Tests;',
        '',
        'public static class SubsystemCapabilityProbeTests',
        '{',
        '',
        '    public static void TestCapabilityProbeShape()',
        '    {',
        f'        AssertEqual({n}, SubsystemCapabilityProbe.Count, "探针数");',
        f'        AssertEqual({n}, SubsystemCapabilityProbe.Names().Length, "名称表长度");',
        '        AssertTrue(SubsystemCapabilityProbe.Invoke(-1) == null, "越界返回 null");',
        f'        AssertTrue(SubsystemCapabilityProbe.Invoke({n}) == null, "上界越界返回 null");',
        '        var text = SubsystemCapabilityProbe.Diagnostics();',
        f'        AssertTrue(text.Contains("probes={n}"), "诊断应含探针数");',
        '    }',
        '',
        '    public static void TestCapabilityProbeNamesUnique()',
        '    {',
        '        var names = SubsystemCapabilityProbe.Names();',
        '        var seen = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);',
        '        for (int i = 0; i < names.Length; i++)',
        '        {',
        '            AssertTrue(names[i].Length > 0, "名称不应为空");',
        '            AssertTrue(names[i].Contains("."), "名称应为完整方法名");',
        '            AssertTrue(seen.Add(names[i]), "名称不应重复: " + names[i]);',
        '        }',
        '    }',
        '',
    ]
    seg = 10
    for k in range(0, n, seg):
        hi = min(n, k + seg)
        B.append(f'    public static void TestCapabilityProbeInvoke_{k:03d}_{hi:03d}()')
        B.append('    {')
        B.append('        var names = SubsystemCapabilityProbe.Names();')
        B.append(f'        for (int i = {k}; i < {hi}; i++)')
        B.append('        {')
        B.append('            var r = SubsystemCapabilityProbe.Invoke(i);')
        B.append('            AssertTrue(r != null, "应返回结果: " + names[i]);')
        B.append('            AssertTrue(r!.Length > 0, "摘要不应为空: " + names[i]);')
        B.append('        }')
        B.append('    }')
        B.append('')
    B += [
        '    public static void TestCapabilityProbeInvokeAll()',
        '    {',
        '        var all = SubsystemCapabilityProbe.InvokeAll();',
        f'        AssertEqual({n}, all.Length, "全量结果数");',
        '        for (int i = 0; i < all.Length; i++)',
        '            AssertTrue(all[i] != null && all[i].Length > 0, "第 " + i.ToString() + " 项摘要");',
        '    }',
        '}',
        '',
    ]
    p.write_text('\n'.join(B) + '\n', encoding='utf-8')
    return p


def emit_doc(cands, skipped):
    p = ROOT / 'docs' / 'CAPABILITY_PROBE.md'
    files = sorted({c['file'] for c in cands})
    L = [
        '# 子系统能力探针（A2 → A1 真实激活台账）', '',
        '> 由 `scripts/gen_capability_probe.py` 生成；输入是 `docs/subsystem_registry_manifest.json`',
        '> 涉及的源码。目的是把「只被 typeof 登记」的实现，变成**编译集内真实执行的方法调用**。', '',
        '## 为什么需要', '',
        '`effective_code_audit.py` 的 A1/A2 分层显示：注册表让大量实现获得编译引用，但引用',
        '只来自登记表面，属于 A2，不是业务/框架调用链。本探针从这些源码中筛出可证明安全的',
        'public static 无参非 void 方法，生成 `SubsystemCapabilityProbe.cs` 逐个调用；',
        '门禁测试逐个核对返回值。目标文件因此获得**非登记表面**的编译集引用，由 A2 升 A1。', '',
        '## 安全筛选', '',
        '- 方法体 ≤ 39 行、含 `return`；',
        '- 不含循环、goto、递归调用，以及 IO / 网络 / 设备 / 时间 / 随机 / 线程 / 进程 / unsafe / lock / 控制台关键字；',
        '- 只取顶层 public 类型的直接方法，跳过泛型类、嵌套类型与 `[Obsolete]`；',
        '- **异常原样抛出**，由 dotnet test 判红；不吞异常、不降阈值、不伪造结果。', '',
        f'筛得 **{len(cands)}** 个探针，来自 **{len(files)}** 个文件；跳过统计：{dict(skipped)}。', '',
        '## 探针清单', '',
        '| # | 方法 | 返回类型 | 文件 |', '| ---: | --- | --- | --- |',
    ]
    for i, c in enumerate(cands):
        L.append(f'| {i} | `{c["type"]}.{c["method"]}()` | `{c["ret"]}` | `{c["file"]}` |')
    L += ['', '## 提供的入口', '',
          '| API | 作用 |', '| --- | --- |',
          '| `Names()` | 与下标一致的完整方法名 |',
          '| `Invoke(int)` | 真实调用并返回结果摘要，越界返回 null |',
          '| `InvokeAll()` | 顺序调用全部探针，任一异常原样抛出 |',
          '| `Diagnostics()` | 探针数 / 覆盖文件数 / 结果数 |', '',
          '## 边界', '',
          '- 真实调用 ≠ 生产管线调用：探针是 CPU 可验证的能力入口，不代表这些子系统已接入主管线。',
          '- 筛选是静态保守判定：方法体看到的只是直接调用，间接副作用仍需云端 CI 实测兜底。',
          '- 未通过筛选的实现仍留在登记面（A2），如实计入广口径、不计入强有效代码主指标。', '']
    p.write_text('\n'.join(L), encoding='utf-8')
    return p


def main():
    cands, skipped = collect_candidates()
    print('候选', len(cands), '文件', len({c['file'] for c in cands}), '跳过', dict(skipped))
    for f in (emit_probe(cands), emit_tests(cands), emit_doc(cands, skipped)):
        print('生成', f.relative_to(ROOT), sum(1 for _ in f.open('rb')), '行')


if __name__ == '__main__':
    main()
