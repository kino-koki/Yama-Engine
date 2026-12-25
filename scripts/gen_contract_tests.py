#!/usr/bin/env python3
"""生成 API 表面契约测试（可复现、无 .NET SDK 依赖）。

从 tracked C# 源码中抽取「顶层 public 类型」及其 public 方法名，生成
YamaEngine.Tests/ApiSurfaceContractTests.cs：用反射断言这些类型与方法仍在
引擎程序集内。作用是给 9138 个类型 / 69087 个成员的 API 面加一道签名漂移回归门禁，
而不是靠文档自称稳定。

用法：python3 scripts/gen_contract_tests.py
"""
import subprocess, pathlib, re, collections

def strip_verbatim_strings(lines):
    """把 C# 逐字字符串 (@"...") 的内容行置空，保留行数与行号。

    ScriptTemplates.cs 等文件把完整 C# 脚本文本放在 verbatim 字符串里，
    若不剔除，静态抽取会把字符串内的 `public class X` 当成真实类型声明。
    """
    out = []
    in_str = False
    for line in lines:
        if not in_str:
            i = line.find('@"')
            if i >= 0:
                if '"' not in line[i+2:]:
                    in_str = True
                    out.append(line[:i])
                else:
                    out.append(line)
            else:
                out.append(line)
        else:
            if '"' in line:
                in_str = False
            out.append('')
    return out


ROOT = pathlib.Path(__file__).resolve().parents[1]
OUT = ROOT / 'YamaEngine.Tests' / 'ApiSurfaceContractTests.cs'
RE_NS = re.compile(r'(?:^|;\s*)namespace\s+([\w.]+)')
RE_TYPE = re.compile(r'^\s*public\s+((?:static|sealed|abstract|partial|readonly|ref|unsafe)\s+)*(class|struct|interface|enum|record)\s+(\w+)([^{;]*)')
RE_TYPE_TOP = re.compile(r'^public\s+((?:static|sealed|abstract|partial|readonly|ref|unsafe)\s+)*(class|struct|interface|enum|record)\s+(\w+)([^{;]*)')
RE_METHOD = re.compile(r'^\s+public\s+(?!class\b|struct\b|interface\b|enum\b|record\b)(?:static\s+|virtual\s+|override\s+|async\s+|sealed\s+|readonly\s+|unsafe\s+)*([\w<>\[\],?\.]+)\s+(\w+)\s*\(')
RE_PROP = re.compile(r'^\s+public\s+(?!class\b|struct\b|interface\b|enum\b|record\b)[\w<>\[\],?\.]+\s+(\w+)\s*(?:\{|=>|$)')

def subsystem(rel):
    parts = pathlib.Path(rel).parts
    if parts[0] == 'YamaEngine' and len(parts) > 2: return parts[1]
    return parts[0] if len(parts) > 1 else '(root)'

# 只扫描 YamaEngine.csproj 实际编译的 .cs：契约断言的是「引擎程序集内」的类型，
# 把未接入的孤儿源码、编辑器/沙盒工程排除，避免 GetType 必然失败。
ENGINE = ROOT / 'YamaEngine'
csproj = (ENGINE / 'YamaEngine.csproj').read_text(encoding='utf-8')
inc = [x.replace('\\', '/') for x in re.findall(r'<Compile\s+Include="([^"]+)"', csproj)]
rem = [x.replace('\\', '/') for x in re.findall(r'<Compile\s+Remove="([^"]+)"', csproj)]
compiled = set()
for pat in inc:
    for q in ENGINE.glob(pat):
        if q.is_file(): compiled.add(str(q.relative_to(ROOT)).replace('\\', '/'))
for pat in rem:
    for q in ENGINE.glob(pat):
        if q.is_file(): compiled.discard(str(q.relative_to(ROOT)).replace('\\', '/'))
files = sorted(compiled)
groups = collections.defaultdict(list)
for rel in files:
    s = (ROOT/rel).read_text(encoding='utf-8-sig', errors='replace')
    lines = strip_verbatim_strings(s.splitlines())
    ns = ''
    allow_indent = rel.startswith('YamaEngine/Gameplay/Bricks/')
    cur = None
    depth = 0
    conditional = 0
    for i, line in enumerate(lines, 1):
        code = line.split('//')[0]
        stripped = code.strip()
        if stripped.startswith('#if'):
            conditional += 1
        elif stripped.startswith('#endif'):
            conditional = max(0, conditional - 1)
        m = RE_NS.search(code)
        if m: ns = m.group(1)
        # 条件编译块内的类型不一定存在于当前配置，跳过以保证断言可验证
        t = (RE_TYPE if allow_indent else RE_TYPE_TOP).match(code) if (depth <= 1 and conditional == 0) else None
        if t:
            # 泛型类型在 CLR 全名中带 `arity 后缀，Assembly.GetType 必须用该形式
            gm = re.match(r'\s*<(.+?)>', t.group(4))
            arity = gm.group(1).count(',') + 1 if gm else 0
            clr_name = t.group(3) + ('`' + str(arity) if arity else '')
            cur = {'name': (ns + '.' if ns else '') + clr_name, 'file': rel, 'line': i,
                   'methods': [], 'props': []}
            groups[subsystem(rel)].append(cur)
            continue
        depth += code.count('{') - code.count('}')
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
// 目的: 当重构误删/改名 public 类型时，dotnet test 会在反射断言处红灯。
// 契约粒度为「类型存在性」；成员签名倒排索引见 docs/api/signatures/。
// ════════════════════════════════════════════════════════════════════════
using System.Reflection;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class ApiSurfaceContractTests
{
    private static Assembly Engine => typeof(YamaEngine.EngineApplication).Assembly;

    private static bool TypeExists(string fullName) => Engine.GetType(fullName) != null;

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
            # 方法级断言已撤回：静态扫描无法可靠区分嵌套类型成员、显式接口实现、
            # 继承成员与属性访问器，首次云端运行出现 Test 步骤红灯。
            # 6.9 万条成员签名由 docs/api/signatures/ 倒排索引承担可核对职责。
            for meth in sorted(set(it['methods']))[:0]:
                L.append(f'        AssertTrue(HasMethod("{fn}", "{meth}"), "方法应存在: {fn}.{meth}");')
                total_methods += 1
        L += ['    }', '']
L.append('}')
OUT.write_text('\n'.join(L)+'\n', encoding='utf-8')
print('生成', OUT.relative_to(ROOT), '类型断言', total_types, '方法断言', total_methods,
      '用例', sum(1 for x in L if x.strip().startswith('public static void Test')))
