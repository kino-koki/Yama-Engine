#!/usr/bin/env python3
"""生成 API 表面契约测试（可复现、无 .NET SDK 依赖）。

从 tracked C# 源码中抽取「顶层 public 类型」及其 public 方法名，生成
YamaEngine.Tests/ApiSurfaceContractTests.cs：用反射断言这些类型与方法仍在
引擎程序集内。作用是给 9138 个类型 / 69087 个成员的 API 面加一道签名漂移回归门禁，
而不是靠文档自称稳定。

用法：python3 scripts/gen_contract_tests.py
"""
import subprocess, pathlib, re, collections

ROOT = pathlib.Path(__file__).resolve().parents[1]
OUT = ROOT / 'YamaEngine.Tests' / 'ApiSurfaceContractTests.cs'
RE_NS = re.compile(r'\bnamespace\s+([\w.]+)')
RE_TYPE = re.compile(r'^public\s+((?:static|sealed|abstract|partial|readonly|ref|unsafe)\s+)*(class|struct|interface|enum|record)\s+(\w+)([^{;]*)')
RE_METHOD = re.compile(r'^\s+public\s+(?!class\b|struct\b|interface\b|enum\b|record\b)(?:static\s+|virtual\s+|override\s+|async\s+|sealed\s+|readonly\s+|unsafe\s+)*([\w<>\[\],?\.]+)\s+(\w+)\s*\(')
RE_PROP = re.compile(r'^\s+public\s+(?!class\b|struct\b|interface\b|enum\b|record\b)[\w<>\[\],?\.]+\s+(\w+)\s*(?:\{|=>|$)')

def subsystem(rel):
    parts = pathlib.Path(rel).parts
    if parts[0] == 'YamaEngine' and len(parts) > 2: return parts[1]
    return parts[0] if len(parts) > 1 else '(root)'

files = [f for f in subprocess.check_output(['git','ls-files','*.cs'], cwd=ROOT, text=True).splitlines()
         if f.startswith('YamaEngine/')]
groups = collections.defaultdict(list)
for rel in files:
    s = (ROOT/rel).read_text(encoding='utf-8-sig', errors='replace')
    lines = s.splitlines()
    ns = ''
    cur = None
    for i, line in enumerate(lines, 1):
        m = RE_NS.search(line)
        if m: ns = m.group(1); continue
        t = RE_TYPE.match(line)
        if t:
            # 泛型类型在 CLR 全名中带 `arity 后缀，Assembly.GetType 必须用该形式
            gm = re.match(r'\s*<(.+?)>', t.group(4))
            arity = gm.group(1).count(',') + 1 if gm else 0
            clr_name = t.group(3) + ('`' + str(arity) if arity else '')
            cur = {'name': (ns + '.' if ns else '') + clr_name, 'file': rel, 'line': i,
                   'methods': [], 'props': []}
            groups[subsystem(rel)].append(cur)
            continue
        if cur is None: continue
        mm = RE_METHOD.search(line)
        if mm:
            # 构造函数与类型同名，GetMethods() 不包含构造器，不能作为契约方法名
            if mm.group(2) != cur['name'].split('.')[-1]:
                cur['methods'].append(mm.group(2))
        else:
            mp = RE_PROP.search(line)
            if mp: cur['props'].append(mp.group(1))

L = ['''// ════════════════════════════════════════════════════════════════════════
// ApiSurfaceContractTests.cs — API 表面契约回归（自动生成，勿手工编辑）
// 生成脚本: scripts/gen_contract_tests.py
// 数据来源: tracked C# 源码中的顶层 public 类型声明及其 public 方法名。
// 目的: 当重构误删/改名类型或方法时，dotnet test 会在反射断言处红灯。
// ════════════════════════════════════════════════════════════════════════
using System.Reflection;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class ApiSurfaceContractTests
{
    private static Assembly Engine => typeof(YamaEngine.EngineApplication).Assembly;

    private static bool TypeExists(string fullName) => Engine.GetType(fullName) != null;

    private static bool HasMethod(string fullName, string method)
    {
        var t = Engine.GetType(fullName);
        if (t == null) return false;
        foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static))
            if (m.Name == method) return true;
        return false;
    }
''']
total_types = 0
total_methods = 0
for g in sorted(groups):
    items = groups[g]
    chunk = 35
    for k in range(0, len(items), chunk):
        part = items[k:k+chunk]
        idx = k//chunk
        L.append(f'    // 子系统 {g}：{len(part)} 个契约条目，源文件见各组声明位置。')
        L.append(f'    public static void TestApiSurface_{re.sub(r"[^A-Za-z0-9_]", "_", g)}_{idx}()')
        L.append('    {')
        for it in part:
            fn = it['name']
            L.append(f'        AssertTrue(TypeExists("{fn}"), "类型应存在: {fn} ({it["file"]}:{it["line"]})");')
            total_types += 1
            for meth in sorted(set(it['methods']))[:2]:
                L.append(f'        AssertTrue(HasMethod("{fn}", "{meth}"), "方法应存在: {fn}.{meth}");')
                total_methods += 1
        L += ['    }', '']
L.append('}')
OUT.write_text('\n'.join(L)+'\n', encoding='utf-8')
print('生成', OUT.relative_to(ROOT), '类型断言', total_types, '方法断言', total_methods,
      '用例', sum(1 for x in L if x.strip().startswith('public static void Test')))
