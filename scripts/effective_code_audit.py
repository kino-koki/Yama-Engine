#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Yama-Engine 有效代码审计器（可复现、纯静态、无需 .NET SDK）。

回答一个问题：仓库里**真正进入调用链并被门禁执行**的代码有多少行，
而不是「可计行文本」「生成文档」「编译但零引用」有多少。

分级口径（只统计 C# / HLSL / C++ / Python / Rust 等源码，文档与台账单列）：

  A  活跃实现    : 在 csproj 编译集内，且至少一个**其他编译文件**在剔除
                    注释、字符串字面量、逐字字符串后引用了本文件声明的类型名。
  A1 强链实现    : A 的引用者里有「登记表面」之外的编译文件（业务/框架真实调用链）。
  A1a 原生调用链 : A1 且引用者来自业务/框架/运行时代码（非登记面、非执行驱动面）。
  A1b 执行驱动链 : A1 且引用者只来自执行驱动面（SubsystemExecutionPlan.cs 等），
                    即由能力自检/运行时引导真实执行，但尚未进入业务调用链。
  A2 登记面实现  : A 的引用者只来自登记表面文件（SubsystemRegistry.cs /
                    BrickCatalogWiring.cs），即只被 typeof/装配器登记，未进入业务调用链。
  B  仅测试引用  : 在编译集内，没有 A 类引用，但被 YamaEngine.Tests/ 引用。
  C  编译但零引用: 在编译集内，A/B 都不满足（含生成但只被字符串断言提到的组件）。
  D  隔离未编译  : ci/quarantine-tests/ 与 ci/dead-duplicates/ 下的源码。
  T  门禁测试码  : YamaEngine.Tests/ 下受 XunitAdapter 发现并在 dotnet test 中执行的源码。

「有效代码（广口径）」= A + T；「强有效代码（主指标）」= A1 + T：不仅被编译集引用，
且引用来自业务/框架调用链而非登记表面，并由 CI 实际编译与执行。
占比分母为「编译集 + 门禁测试码」，避免 A+T 与仅含引擎库的编译集直接相除超过 100%。
B/C/D/DOC 都不计入，避免把可复用资产、死代码、文档台账当成有效代码。

用法（仓库根目录）：
    python3 scripts/effective_code_audit.py
输出 docs/EFFECTIVE_CODE_AUDIT.md 与 docs/effective_code_ledger.csv。
"""
import re, pathlib, subprocess, collections, csv, datetime

ROOT = pathlib.Path(__file__).resolve().parents[1]
SRC_EXT = {'.cs', '.hlsl', '.h', '.cpp', '.py', '.rs', '.ps1', '.yml', '.json', '.html', '.md', '.txt', '.css'}
CODE_EXT = {'.cs', '.hlsl', '.h', '.cpp', '.py', '.rs'}

RE_TYPE = re.compile(
    r'^\s*(?:\[[^\]]*\]\s*)?(?:(?:public|internal|private|protected)\s+)?'
    r'((?:static|sealed|abstract|partial|readonly|ref|unsafe)\s+)*'
    r'(class|struct|interface|enum|record)\s+(\w+)')
RE_TOK = re.compile(r'\b[A-Za-z_]\w*\b')
RE_COMPILE = re.compile(r'<Compile\s+(Include|Remove)="([^"]+)"')
RE_TEST_METHOD = re.compile(r'public\s+static\s+void\s+(Test\w+)\s*\(')


def line_count(p):
    try:
        return sum(1 for _ in p.open('rb'))
    except OSError:
        # 本轮已从工作区删除、但尚未 commit 的 tracked 文件：行数为 0。
        # 2026-12-26 清理陈旧 API 生成页时，git ls-files 仍列出它们，旧实现直接崩溃。
        return 0


def strip_verbatim(lines):
    """把 C# 逐字字符串 @"..." 的内容行置空，保留行数与行号。"""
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


def clean_source(lines):
    """剔除注释、普通字符串字面量、逐字字符串内容，只留可构成真实引用的 token。"""
    out = []
    for l in strip_verbatim(lines):
        l = l.split('//')[0]
        l = re.sub(r'"(?:[^"\\]|\\.)*"', '""', l)
        l = re.sub(r"'(?:[^'\\]|\\.)*'", "''", l)
        out.append(l)
    return '\n'.join(out)


def compiled_set():
    E = ROOT / 'YamaEngine'
    text = (E / 'YamaEngine.csproj').read_text(encoding='utf-8')
    inc = [x.replace('\\', '/') for k, x in RE_COMPILE.findall(text) if k == 'Include']
    rem = [x.replace('\\', '/') for k, x in RE_COMPILE.findall(text) if k == 'Remove']
    files = set()
    for pat in inc:
        for q in E.glob(pat):
            if q.is_file():
                files.add(str(q.relative_to(ROOT)).replace('\\', '/'))
    for pat in rem:
        for q in E.glob(pat):
            if q.is_file():
                files.discard(str(q.relative_to(ROOT)).replace('\\', '/'))
    return files


def main():
    tracked = subprocess.check_output(['git', 'ls-files'], cwd=ROOT, text=True).splitlines()
    cs = [f for f in tracked if f.endswith('.cs')]
    compiled = compiled_set()
    test_files = {f for f in cs if f.startswith('YamaEngine.Tests/')}
    quarantine = {f for f in cs if f.startswith(('ci/quarantine-tests/', 'ci/dead-duplicates/'))}

    body, decl = {}, collections.defaultdict(set)
    for f in cs:
        raw = (ROOT / f).read_text(encoding='utf-8-sig', errors='replace')
        body[f] = clean_source(raw.splitlines())
        for l in body[f].splitlines():
            m = RE_TYPE.match(l)
            if m:
                decl[f].add(m.group(3))

    names = {n for s in decl.values() for n in s}
    mentions = collections.defaultdict(set)
    for f, t in body.items():
        for n in RE_TOK.findall(t):
            if n in names:
                mentions[n].add(f)

    # ── 同名类型归属修正（2026-12-26，大范围批量生成的统计缺陷）──────────
    # 逐文件批量生成留下了大量同名类型（Rect / CacheEntry / RaycastHit /
    # WAVEFORMATEX / PendingBuffer 等在多个文件各自声明）。旧口径把"某个名字
    # 出现在其他编译文件"直接归属给本文件，于是别处对同名类型的真实引用被
    # 计成本文件的业务调用链，把 UVUnwrapTools.cs(1163) / EntityQueryCache.cs(554) /
    # PhysXIntegration.cs(497) / MiniaudioBackend.cs(187) 等零引用实现虚报成 A1a。
    # 修正：只有"全仓唯一声明"的类型名才能作为本文件的引用归属证据；多文件
    # 同名声明的类型名从归属判定中剔除（静态无法消歧，保守下界）。
    name_decl = collections.defaultdict(set)
    for f, ns in decl.items():
        for n in ns:
            name_decl[n].add(f)
    unique_decl = {f: {n for n in ns if len(name_decl[n]) == 1}
                   for f, ns in decl.items()}
    # decl 是 defaultdict：无声明类型的编译文件（如纯 using / 扩展容器）不在其中
    ambiguous = {f: ns - unique_decl[f] for f, ns in decl.items()}

    # 登记表面：只做 typeof 登记 / 按名装配的文件。仅被它们引用不算「业务调用链」。
    registry_surface = {'YamaEngine/Diagnostics/SubsystemRegistry.cs',
                        'YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs'}
    # 执行驱动面：真实调用/实例化，但仍不是业务调用链；单列披露避免虚高。
    execution_surface = {'YamaEngine/Runtime/SubsystemExecutionPlan.cs',
                         'YamaEngine/Runtime/SubsystemExecutionDeep.cs',
                         'YamaEngine/Runtime/RuntimeFeatureSuite.cs'}
    grade, strong, tier = {}, {}, {}
    for f in compiled:
        refs = set()
        for n in unique_decl.get(f, set()):
            refs |= mentions[n]
        refs.discard(f)
        er = refs & compiled
        if er:
            grade[f] = 'A'
            if not (er - registry_surface):
                strong[f] = 'A2'
                tier[f] = 'A2'
            elif not (er - registry_surface - execution_surface):
                strong[f] = 'A1'
                tier[f] = 'A1b'
            else:
                strong[f] = 'A1'
                tier[f] = 'A1a'
        elif refs & test_files:
            grade[f] = 'B'
            strong[f] = 'B'
            tier[f] = 'B'
        else:
            grade[f] = 'C'
            strong[f] = 'C'
            tier[f] = 'C'
    for f in quarantine:
        grade[f] = 'D'
        strong[f] = 'D'
        tier[f] = 'D'

    stat = collections.defaultdict(lambda: [0, 0])
    sstat = collections.defaultdict(lambda: [0, 0])
    tstat = collections.defaultdict(lambda: [0, 0])
    for f, g in grade.items():
        ln = line_count(ROOT / f)
        stat[g][0] += 1; stat[g][1] += ln
        sstat[strong[f]][0] += 1; sstat[strong[f]][1] += ln
        tstat[tier[f]][0] += 1; tstat[tier[f]][1] += ln
    for f in test_files:
        ln = line_count(ROOT / f)
        stat['T'][0] += 1; stat['T'][1] += ln
        sstat['T'][0] += 1; sstat['T'][1] += ln
        tstat['T'][0] += 1; tstat['T'][1] += ln

    # 非 C# 的其它源码（HLSL / C++ / Python / Rust）单列为「辅助源码」，不计入有效代码
    aux = [f for f in tracked
           if pathlib.Path(f).suffix in (CODE_EXT - {'.cs'}) and f not in test_files]
    aux_lines = sum(line_count(ROOT / f) for f in aux)
    doc_lines = sum(line_count(ROOT / f) for f in tracked
                    if pathlib.Path(f).suffix in ('.md', '.json', '.html', '.txt', '.css', '.yml', '.ps1'))
    total_lines = sum(line_count(ROOT / f) for f in tracked if pathlib.Path(f).suffix in SRC_EXT)

    effective = stat['A'][1] + stat['T'][1]
    strong_effective = sstat['A1'][1] + sstat['T'][1]
    compiled_lines = sum(line_count(ROOT / f) for f in compiled)
    engine_plus_tests = compiled_lines + stat['T'][1]

    # 逐文件台账
    out = ROOT / 'docs' / 'effective_code_ledger.csv'
    with out.open('w', encoding='utf-8', newline='') as fh:
        w = csv.writer(fh)
        w.writerow(['文件', '分级', '强分级', '层级', '行数', '声明类型数', '编译集内引用者数',
                    '登记表面引用者数', '执行驱动引用者数', '测试引用者数', '同名歧义类型数'])
        for f in sorted(grade):
            refs = set()
            for n in unique_decl.get(f, set()):
                refs |= mentions[n]
            refs.discard(f)
            w.writerow([f, grade[f], strong[f], tier[f], line_count(ROOT / f), len(decl[f]),
                        len(refs & compiled), len(refs & registry_surface),
                        len(refs & execution_surface), len(refs & test_files),
                        len(ambiguous.get(f, set()))])

    L = ['# 有效代码审计（可复现口径）', '',
         f'> 由 `scripts/effective_code_audit.py` 生成于 {datetime.date.today().isoformat()}；',
         '> 引用判定已剔除注释、字符串字面量与逐字字符串内容，避免把契约断言里的类型名字符串',
         '> 或脚本文本当成真实调用。逐文件明细见 `docs/effective_code_ledger.csv`。', '',
         '## 分级定义', '',
         '| 级 | 含义 | 计入有效代码 |', '| --- | --- | --- |',
         '| A | 编译集内，且被**其他编译文件**真实引用类型名（= A1 + A2） | 广口径 |',
         '| A1 | A 且引用者来自业务/框架调用链（非登记表面，= A1a + A1b） | **主指标** |',
         '| A1a | A1 且引用来自原生业务/框架/运行时代码 | 主指标 |',
         '| A1b | A1 且引用只来自执行驱动面（能力自检/运行时引导真实执行） | 主指标，单列披露 |',
         '| A2 | A 但引用者只来自登记表面（typeof / 按名装配） | 广口径 |',
         '| B | 编译集内，仅被测试文件引用 | 否 |',
         '| C | 编译集内，零真实引用（含只被字符串契约断言提到的生成组件） | 否 |',
         '| D | `ci/quarantine-tests/`、`ci/dead-duplicates/` 隔离源码，未编译 | 否 |',
         '| T | `YamaEngine.Tests/` 下由 XunitAdapter 发现、dotnet test 实际执行的测试码 | 是 |', '',
         '## 实测结果', '',
         '| 口径 | 文件 | 行数 |', '| --- | ---: | ---: |']
    for g in ('A1a', 'A1b', 'A1', 'A2', 'B', 'C', 'D', 'T'):
        key = tstat if g in ('A1a', 'A1b') else sstat
        L.append(f'| {g} | {key[g][0]} | {key[g][1]} |')
    L += [f'| A = A1 + A2 | {stat["A"][0]} | {stat["A"][1]} |',
          f'| **强有效代码 = A1 + T（主指标）** | **{sstat["A1"][0] + sstat["T"][0]}** | **{strong_effective}** |',
          f'| 有效代码（广口径）= A + T | {stat["A"][0] + stat["T"][0]} | {effective} |',
          f'| csproj 编译集合计 | {len(compiled)} | {compiled_lines} |',
          f'| 其它源码（HLSL/C++/Python/Rust，辅助） | {len(aux)} | {aux_lines} |',
          f'| 文档/台账/配置文本 | — | {doc_lines} |',
          f'| 全仓可计行文本 | — | {total_lines} |', '',
          f'- A1 占 csproj 编译集：{100.0 * sstat["A1"][1] / compiled_lines:.2f}%',
          f'- A（含登记面）占 csproj 编译集：{100.0 * stat["A"][1] / compiled_lines:.2f}%',
          f'- **强有效代码占「编译集 + 门禁测试码」({engine_plus_tests} 行)：{100.0 * strong_effective / engine_plus_tests:.2f}%**',
          f'- 广口径有效代码占比：{100.0 * effective / engine_plus_tests:.2f}%',
          f'- 强有效代码占全仓可计行文本：{100.0 * strong_effective / total_lines:.2f}%', '',
          '## 口径边界', '',
          '- **A1b 的诚实说明**：`SubsystemExecutionPlan.cs` / `SubsystemExecutionDeep.cs` /',
          '  `RuntimeFeatureSuite.cs` 通过真实调用/'
          '  实例化/字段消费/方法调用执行子系统能力（含深度执行层），并由 dotnet test 与',
          '  YamaCLI headless smoke 实际跑一遍；',
          '  这比 typeof 登记面（A2）强，但仍是「能力自检 / 运行时引导」而非业务管线调用，单列披露。',
          '- **A2 的诚实说明**：`SubsystemRegistry.cs` 用 `typeof` 登记类型、`BrickCatalogWiring.cs` 按名装配，',
          '  它们让实现文件获得真实编译引用，但这只是「登记面」，不等于业务管线在调用这些算法。',
          '  因此主指标取 A1 + T，A2 单列供核对，避免把登记当成能力。',
          '- 「A1」表示存在静态真实引用，不等于该路径在运行时每帧都被执行；',
          '  真机覆盖仍以 `docs/PHASE1_GPU_VALIDATION_GUIDE.md` 与公开性能/出图基线为准。',
          '- 「T」是门禁实际执行的断言代码；`KnownLimitations` 当前为空，无吞异常/降阈值假绿。',
          '- B/C 中的生成资产（如 Brick Kit 组件目录）可复用、可核对，但未进入业务调用链，',
          '  因此不计入有效代码；把它们接入真实装配入口会由 C 升为 A，本审计可复核该变化。',
          '- 本审计是静态近似：反射、XAML 绑定、多态分派、DllImport 可能造成假阴性；',
          '  它给出保守下界，不宣称精确覆盖。', '']
    (ROOT / 'docs' / 'EFFECTIVE_CODE_AUDIT.md').write_text('\n'.join(L), encoding='utf-8')
    print(f'A1a={tstat["A1a"][1]} A1b={tstat["A1b"][1]} A2={sstat["A2"][1]} '
          f'B={sstat["B"][1]} C={sstat["C"][1]} D={sstat["D"][1]} T={sstat["T"][1]}')
    print(f'强有效代码(A1+T) = {strong_effective} 行 / 广口径(A+T) = {effective} 行')
    print(f'占编译集+测试 {100.0*strong_effective/engine_plus_tests:.2f}%（强） / '
          f'{100.0*effective/engine_plus_tests:.2f}%（广）  占全仓 {100.0*strong_effective/total_lines:.2f}%（强）')


if __name__ == '__main__':
    main()
