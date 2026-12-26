#!/usr/bin/env python3
"""Yama-Engine API 参考与子系统深度文档生成器（可复现、无需 .NET SDK）。

用法（在仓库根目录）：
    python3 scripts/gen_api_reference.py

流程：
  1. 逐行扫描 `git ls-files '*.cs'`，抽取命名空间、类型声明、公开/受保护成员签名、
     using 依赖、源码注释摘要，以及关键符号在文件中的出现次数；
  2. 依据抽取结果生成 docs/api/ 与 docs/deep-dive/ 下的 Markdown。

所有签名、路径、行号与统计值都来自源码文本，不含手写推测内容与占位文字。
重新运行会覆盖生成目录中的文档；请勿手工编辑生成产物。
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
OUT = ROOT / 'docs'

# 清理上一轮遗留的生成产物（2026-12-26）：排除规则收紧后，旧 by-subsystem /
# deep-dive 页不会自动消失，会把已隔离源码继续算进 API 参考面（实测
# ci/truncated-generated/ 的 751 行截断文件残留出 19 个类型条目）。
# 只删带本生成器头标记的 .md，手写文档不受影响；随后由本轮重新生成。
GEN_MARK = '> 生成口径：本文件由 `scripts/gen_api_reference.py'
for _d in ('api/by-subsystem', 'api/by-namespace', 'api/signatures', 'deep-dive'):
    for _p in (OUT / _d).glob('*.md'):
        try:
            if GEN_MARK in _p.read_text(encoding='utf-8', errors='replace')[:2000]:
                _p.unlink()
        except OSError:
            pass

RE_NS = re.compile(r'(?:^|;\s*)namespace\s+([\w.]+)')
RE_USING = re.compile(r'^\s*(?:global\s+)?using\s+(?:(static)\s+)?([\w.]+)(?:\s*=\s*([\w.]+))?\s*;')
RE_TYPE = re.compile(r'^\s*(?:\[[^\]]*\]\s*)?(?:(public|internal)\s+)?((?:static|sealed|abstract|partial|readonly|ref|unsafe)\s+)*(class|struct|interface|enum|record)\s+(\w+)([^{;]*)')
RE_MEMBER = re.compile(r'^\s*(public|protected\s+internal|protected)\s+(?!class\b|struct\b|interface\b|enum\b|record\b)(.+)')
RE_DOC = re.compile(r'^\s*///\s*(.*)$')
KEY_SYMBOLS = ('EngineApplication', 'SceneRendererReal', 'ReSTIRPipeline', 'SVGFPipeline',
               'PathTracer', 'EntityComponentSystem', 'MicroClusterVisibility')


def extract():
    files = subprocess.check_output(['git', 'ls-files', '*.cs'], cwd=ROOT, text=True).splitlines()
    # 隔离源码（未通过 CI 验证的深度测试、静态收敛的死实现、截断损坏的生成产物）
    # 不参与 API 参考：它们不在 csproj 编译集中，纳入会让索引口径大于实际可编译面，
    # 且 2026-12-26 曾把 ci/truncated-generated/ 的 751 行截断文件误生成 19 个类型条目。
    files = [f for f in files if not f.startswith(('ci/quarantine-tests/',
                                                   'ci/dead-duplicates/',
                                                   'ci/truncated-generated/'))]
    types = []
    refs = {}
    for rel in files:
        p = ROOT / rel
        try:
            raw = p.read_text(encoding='utf-8-sig', errors='replace')
        except OSError:
            continue
        lines = strip_verbatim_strings(raw.splitlines())
        refs[rel] = {k: raw.count(k) for k in KEY_SYMBOLS}
        ns = ''
        usings = []
        cur = None
        pending_doc = []
        for i, line in enumerate(lines, 1):
            m = RE_NS.search(line)
            if m:
                ns = m.group(1)
                continue
            u = RE_USING.search(line)
            if u:
                usings.append({'static': bool(u.group(1)), 'name': u.group(2), 'alias': u.group(3) or ''})
                continue
            if line.strip().startswith('///'):
                dm = RE_DOC.search(line)
                if dm:
                    t = dm.group(1).strip().lstrip('<').rstrip('/').strip()
                    if t and not t.startswith(('<summary>', '</summary>', '<param', '<returns>', '<remarks>')):
                        pending_doc.append(t)
                continue
            t = RE_TYPE.search(line)
            if t:
                cur = {
                    'ns': ns, 'name': t.group(4), 'kind': t.group(3),
                    'visibility': t.group(1) or 'internal',
                    'modifiers': (t.group(2) or '').split(),
                    'tail': t.group(5).strip(), 'file': rel, 'line': i,
                    'doc': pending_doc[:3], 'members': [], 'usings': usings,
                    'file_lines': len(lines),
                }
                types.append(cur)
                pending_doc = []
                continue
            if cur is not None:
                mm = RE_MEMBER.search(line)
                if mm:
                    sig = re.split(r'\s*(?:\{|=>)', mm.group(2).strip())[0].strip().rstrip(';').strip()
                    if sig and len(sig) < 400 and not sig.startswith(('using ', 'namespace ')):
                        cur['members'].append({'line': i, 'sig': sig, 'doc': pending_doc[:1]})
                pending_doc = []
            else:
                pending_doc = []
    return {'types': types, 'files': files, 'refs': refs}


D = extract()
TYPES, FILES, REFS = D['types'], D['files'], D['refs']


def subsystem(rel):
    parts = pathlib.Path(rel).parts
    if parts[0] == 'YamaEngine' and len(parts) > 2:
        return parts[1]
    if parts[0] == 'YamaEngine' and len(parts) == 2:
        return 'YamaEngine(root)'
    if len(parts) > 1:
        return parts[0]
    return '(repo-root)'


def safe(name):
    return re.sub(r'[^A-Za-z0-9_.\-]', '_', name)[:80] or 'unnamed'


def md_escape(s):
    return s.replace('|', '\\|').replace('\n', ' ').strip()


def header(title, subtitle, stats):
    L = [f'# {title}', '', f'> {subtitle}', '',
         '> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；',
         '> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。', '',
         '| 指标 | 值 |', '| --- | --- |']
    for k, v in stats:
        L.append(f'| {k} | {v} |')
    L += ['', '---', '']
    return L


def member_name(sig):
    mm = re.search(r'([\w]+)\s*\(', sig)
    if mm:
        return mm.group(1)
    head = sig.split('=')[0].strip()
    toks = re.findall(r'[\w]+', head)
    return toks[-1] if toks else head


def using_label(u):
    if u['alias']:
        return f'{u["alias"]} = {u["name"]}'
    return ('static ' + u['name']) if u['static'] else u['name']


by_sub = collections.defaultdict(list)
for t in TYPES:
    by_sub[subsystem(t['file'])].append(t)
by_ns = collections.defaultdict(list)
for t in TYPES:
    by_ns[t['ns'] or '(global)'].append(t)
file_lines = {}
for t in TYPES:
    file_lines[t['file']] = t.get('file_lines', 0)
edge = collections.Counter()
for t in TYPES:
    src = t['ns'] or '(global)'
    for u in t['usings']:
        n = u['name']
        if n.startswith(('System', 'Microsoft', 'Silk', 'Xunit')) or '.' not in n:
            continue
        if n != src:
            edge[(src, n)] += 1

# ---------- 全局索引 ----------
L = header('Yama-Engine API 参考总索引', '按源码目录 / 命名空间 / 成员签名三种视角组织，全部来自静态抽取。', [
    ('tracked C# 文件', len(FILES)), ('类型声明', len(TYPES)),
    ('公开 / 受保护成员签名', sum(len(t['members']) for t in TYPES)),
    ('命名空间', len(by_ns)), ('源码子系统分组', len(by_sub)),
    ('命名空间依赖边（去重）', len(edge)),
])
L += ['## 阅读路径', '',
      '1. 想按目录查某个子系统的全部类型与成员 → `by-subsystem/`。',
      '2. 想按命名空间查类型清单 → `by-namespace/`。',
      '3. 想按方法名反查签名与源码位置 → `signatures/`。',
      '4. 想理解子系统的文件构成、依赖与复杂度 → `../deep-dive/`。', '',
      '## 子系统分布', '', '| 子系统 | 文件数 | 类型数 | 成员签名数 | 源码行数 |', '| --- | ---: | ---: | ---: | ---: |']
for s in sorted(by_sub):
    ts = by_sub[s]
    fs = {t['file'] for t in ts}
    L.append(f'| [{s}](by-subsystem/{safe(s)}.md) | {len(fs)} | {len(ts)} | {sum(len(t["members"]) for t in ts)} | {sum(file_lines.get(f, 0) for f in fs)} |')
L += ['', '## 命名空间分布', '', '| 命名空间 | 类型数 | 成员签名数 |', '| --- | ---: | ---: |']
for n in sorted(by_ns):
    ts = by_ns[n]
    L.append(f'| `{n}` | {len(ts)} | {sum(len(t["members"]) for t in ts)} |')
(OUT / 'api').mkdir(parents=True, exist_ok=True)
(OUT / 'api' / 'INDEX.md').write_text('\n'.join(L) + '\n', encoding='utf-8')

# ---------- 按子系统的完整参考 ----------
p = OUT / 'api' / 'by-subsystem'
p.mkdir(parents=True, exist_ok=True)
for s in sorted(by_sub):
    ts = sorted(by_sub[s], key=lambda t: (t['file'], t['line']))
    fs = {t['file'] for t in ts}
    L = header(f'API 参考 · {s}', f'源码目录 `{s}` 下 {len(fs)} 个 C# 文件、{len(ts)} 个类型声明、{sum(len(t["members"]) for t in ts)} 个公开/受保护成员签名。', [
        ('C# 文件', len(fs)), ('类型声明', len(ts)),
        ('公开/受保护成员', sum(len(t['members']) for t in ts)),
        ('带 XML/行注释的类型', sum(1 for t in ts if t['doc'])),
        ('源码行数（含注释与空行）', sum(file_lines.get(f, 0) for f in fs)),
        ('涉及命名空间', len({t['ns'] or '(global)' for t in ts})),
    ])
    L += ['## 本组命名空间', '']
    for n, c in collections.Counter(t['ns'] or '(global)' for t in ts).most_common():
        L.append(f'- `{n}` — {c} 个类型')
    L += ['', '## 类型与成员', '']
    cur_file = None
    for t in ts:
        if t['file'] != cur_file:
            cur_file = t['file']
            ft = [x for x in ts if x['file'] == cur_file]
            L += [f'### 源文件 `{cur_file}`', '',
                  f'该文件 {file_lines.get(cur_file, 0)} 行；下列 {len(ft)} 个类型声明。']
            if ft and ft[0]['usings']:
                labels = sorted({using_label(u) for u in ft[0]['usings']})
                L.append('文件级 using（' + str(len(labels)) + '）：' + ', '.join(f'`{x}`' for x in labels[:20]))
            L.append('')
        mods = ' '.join(t['modifiers'])
        L += [f'#### `{t["ns"] + "." if t["ns"] else ""}{t["name"]}`', '',
              f'- 类别：`{t["visibility"]} {mods + " " if mods else ""}{t["kind"]}`',
              f'- 声明位置：`{t["file"]}:{t["line"]}`',
              f'- 继承/泛型尾缀：{("`" + t["tail"] + "`") if t["tail"] else "（无）"}',
              f'- 公开/受保护成员：{len(t["members"])}',
              f'- 命名空间：`{t["ns"] or "(global)"}`']
        if t['doc']:
            L.append(f'- 源码注释摘要：{md_escape(" / ".join(t["doc"]))}')
        L.append('')
        if t['members']:
            L += ['| 成员签名 | 行 | 摘要 |', '| --- | ---: | --- |']
            for m in t['members']:
                L.append(f'| `{md_escape(m["sig"])}` | {m["line"]} | {md_escape(m["doc"][0] if m["doc"] else "")} |')
            L.append('')
    (p / f'{safe(s)}.md').write_text('\n'.join(L) + '\n', encoding='utf-8')

# ---------- 按命名空间的类型索引 ----------
p = OUT / 'api' / 'by-namespace'
p.mkdir(parents=True, exist_ok=True)
for n in sorted(by_ns):
    ts = sorted(by_ns[n], key=lambda t: (t['file'], t['line']))
    L = header(f'类型索引 · `{n}`', f'命名空间 {n} 下的全部类型声明，按源文件顺序排列。', [
        ('类型声明', len(ts)), ('公开/受保护成员', sum(len(t['members']) for t in ts)),
        ('涉及源文件', len({t['file'] for t in ts})),
    ])
    L += ['| 类型 | 类别 | 成员数 | 源文件 | 行 |', '| --- | --- | ---: | --- | ---: |']
    for t in ts:
        L.append(f'| `{t["name"]}` | `{t["kind"]}` | {len(t["members"])} | `{t["file"]}` | {t["line"]} |')
    (p / f'{safe(n)}.md').write_text('\n'.join(L) + '\n', encoding='utf-8')

# ---------- 成员签名倒排索引 ----------
p = OUT / 'api' / 'signatures'
p.mkdir(parents=True, exist_ok=True)
for n in sorted(by_ns):
    rows = []
    for t in by_ns[n]:
        for m in t['members']:
            rows.append((member_name(m['sig']), t['name'], m['sig'], t['file'], m['line']))
    rows.sort(key=lambda x: (x[0], x[1], x[4]))
    L = header(f'签名倒排索引 · `{n}`', f'{len(rows)} 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。', [
        ('签名条数', len(rows)), ('不同成员名', len({r[0] for r in rows})),
        ('涉及类型', len({r[1] for r in rows})),
    ])
    L += ['| 成员名 | 所属类型 | 签名 | 源文件 | 行 |', '| --- | --- | --- | --- | ---: |']
    for name, ty, sig, f, ln in rows:
        L.append(f'| `{name}` | `{ty}` | `{md_escape(sig)}` | `{f}` | {ln} |')
    (p / f'{safe(n)}.md').write_text('\n'.join(L) + '\n', encoding='utf-8')

# ---------- 子系统深度文档 ----------
p = OUT / 'deep-dive'
p.mkdir(parents=True, exist_ok=True)
for s in sorted(by_sub):
    ts = by_sub[s]
    fs = sorted({t['file'] for t in ts})
    ns_c = collections.Counter(t['ns'] or '(global)' for t in ts)
    dep = collections.Counter()
    for t in ts:
        for u in t['usings']:
            n = u['name']
            if n not in ns_c and '.' in n:
                dep[n] += 1
    kinds = collections.Counter(t['kind'] for t in ts)
    mem = sum(len(t['members']) for t in ts)
    big = sorted(fs, key=lambda f: file_lines.get(f, 0), reverse=True)[:10]
    L = header(f'深度说明 · {s}', '由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。', [
        ('C# 文件', len(fs)), ('类型声明', len(ts)), ('公开/受保护成员', mem),
        ('源码行数', sum(file_lines.get(f, 0) for f in fs)), ('命名空间', len(ns_c)),
        ('外部 using 命名空间', len(dep)), ('平均成员/类型', round(mem / max(1, len(ts)), 2)),
    ])
    L += ['## 结构画像', '',
          f'本组共 {len(ts)} 个类型声明，类型形态分布：' + '、'.join(f'`{k}` {v}' for k, v in kinds.most_common()) + '。',
          f'公开/受保护成员 {mem} 个，平均每个类型 {round(mem / max(1, len(ts)), 2)} 个。',
          '命名空间分布：' + '、'.join(f'`{k}` {v}' for k, v in ns_c.most_common()) + '。', '',
          '## 文件清单（按行数降序）', '', '| 源文件 | 行数 | 类型数 | 成员数 |', '| --- | ---: | ---: | ---: |']
    for f in sorted(fs, key=lambda f: file_lines.get(f, 0), reverse=True):
        ft = [t for t in ts if t['file'] == f]
        L.append(f'| `{f}` | {file_lines.get(f, 0)} | {len(ft)} | {sum(len(t["members"]) for t in ft)} |')
    L += ['', '## 行数最高的十个文件', '']
    for f in big:
        L.append(f'- `{f}` — {file_lines.get(f, 0)} 行')
    L += ['', '## 外部依赖面（using 命名空间，按出现次数）', '']
    if dep:
        L += ['| 命名空间 | 出现次数 |', '| --- | ---: |']
        for k, v in dep.most_common(40):
            L.append(f'| `{k}` | {v} |')
    else:
        L.append('本组未出现带命名空间层级的跨命名空间 using。')
    L += ['', '## 关键符号引用计数', '',
          '下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。', '',
          '| 符号 | 出现次数 |', '| --- | ---: |']
    for k in KEY_SYMBOLS:
        c = sum(REFS.get(f, {}).get(k, 0) for f in fs)
        if c:
            L.append(f'| `{k}` | {c} |')
    L += ['', '## 类型清单（按源文件顺序）', '',
          f'完整成员签名见 `../api/by-subsystem/{safe(s)}.md`。', '',
          '| 类型 | 类别 | 成员数 | 源文件 | 行 |', '| --- | --- | ---: | --- | ---: |']
    for t in sorted(ts, key=lambda t: (t['file'], t['line'])):
        L.append(f'| `{t["name"]}` | `{t["kind"]}` | {len(t["members"])} | `{t["file"]}` | {t["line"]} |')
    (p / f'{safe(s)}.md').write_text('\n'.join(L) + '\n', encoding='utf-8')

# ---------- 命名空间依赖边 ----------
L = header('命名空间依赖边（静态 using 抽取）', '从每个源文件的 using 声明聚合出的命名空间级引用关系，出现次数为源文件内引用计数之和。', [
    ('依赖边', len(edge)), ('涉及源命名空间', len({a for a, b in edge})),
    ('涉及目标命名空间', len({b for a, b in edge})),
])
L += ['只统计带 `.` 的非 BCL / 非测试框架命名空间；`System.*`、`Microsoft.*`、`Silk.*` 等已从目标侧排除。', '',
      '| 源命名空间 | 引用命名空间 | 出现次数 |', '| --- | --- | ---: |']
for (a, b), c in sorted(edge.items(), key=lambda x: (-x[1], x[0][0], x[0][1])):
    L.append(f'| `{a}` | `{b}` | {c} |')
(OUT / 'deep-dive' / 'DEPENDENCY_GRAPH.md').write_text('\n'.join(L) + '\n', encoding='utf-8')

print('生成完成：', len(TYPES), '类型 /', sum(len(t['members']) for t in TYPES), '成员签名')
for d in ['api/INDEX.md', 'api/by-subsystem', 'api/by-namespace', 'api/signatures', 'deep-dive']:
    q = OUT / d
    fs = list(q.rglob('*.md')) if q.is_dir() else [q]
    print(f'  {d}: {len(fs)} 文件, {sum(sum(1 for _ in x.open("rb")) for x in fs)} 行')
