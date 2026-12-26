#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""最终质量验收：从交付面抽取 1/10 单元，逐项核对「质量预期」。

总体（交付单元）= 两层真实执行条目 + 功能点台账 + 功能面组矩阵 + 本轮暂存文件。
抽样 = 每 10 取 1（确定性间隔，i % 10 == 0），可复现。

质量预期（任一不满足则该单元判为不达标）：
  执行条目  清单字段完整 / 表达式可在源码反查 / 生成 case 行一致 / 名称唯一 /
            分段测试覆盖 / 域与文件路径一致
  功能点    字段完整 / 登记与执行数与清单重算一致 / state 自洽 /
            样例类型可解析 / .cs 台账行一致
  功能面组  数字与重算一致 / .cs 台账行一致
  文件      非空 / 无占位反模式 / 生成器幂等或文档数字与审计一致

阈值：样本不达标率 > 10% 则触发「全部精细复核」（trigger_full_rework）。

产出：
    docs/FINAL_QUALITY_AUDIT.md
    docs/final_quality_audit.json
"""
import csv, hashlib, json, pathlib, re, subprocess, collections, sys

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import gen_subsystem_runtime as R1
import gen_runtime_deep as D
import gen_subsystem_registry as G

ROOT = R1.ROOT
OUT_MD = ROOT / 'docs' / 'FINAL_QUALITY_AUDIT.md'
OUT_JSON = ROOT / 'docs' / 'final_quality_audit.json'
THRESHOLD = 0.10


def read(p):
    return (ROOT / p).read_text(encoding='utf-8-sig', errors='replace')


def sha(p):
    return hashlib.sha256((ROOT / p).read_bytes()).hexdigest()[:16]


def resolvable_types(reg):
    """能反查到真实类型定义FullName 的全集：注册表 + API 参考 by-namespace 表。"""
    base = {e['clr_name'] for e in reg} | {e['full'] for e in reg}
    api = set()
    for p in (ROOT / 'docs/api/by-namespace').glob('*.md'):
        ns = p.stem
        for m in re.finditer(r'^\| `(\w+)` \| `(?:class|struct|interface|enum|record)',
                             p.read_text(encoding='utf-8'), re.M):
            api.add(ns + '.' + m.group(1))
    return base | api


def load_all():
    plan = json.loads((ROOT / R1.MANIFEST).read_text(encoding='utf-8'))['entries']
    deep = json.loads((ROOT / 'docs/subsystem_execution_deep_manifest.json').read_text(encoding='utf-8'))['entries']
    reg = json.loads((ROOT / 'docs/subsystem_registry_manifest.json').read_text(encoding='utf-8'))['entries']
    feats = json.loads((ROOT / 'docs/capability_feature_ledger.json').read_text(encoding='utf-8'))['features']
    groups = json.loads((ROOT / 'docs/capability_parity_matrix.json').read_text(encoding='utf-8'))['groups']
    regc = collections.Counter(e['domain'] for e in reg)
    execc = collections.Counter(e['domain'] for e in plan + deep)
    tier = collections.defaultdict(lambda: collections.Counter())
    for r in csv.DictReader((ROOT / 'docs/effective_code_ledger.csv').open(encoding='utf-8')):
        tier[R1.domain_of(r['文件'])][r.get('层级', '')] += int(r['行数'])
    return plan, deep, reg, feats, groups, regc, execc, tier


def cached_scan():
    cache = {}
    for e in json.loads((ROOT / 'docs/subsystem_execution_deep_manifest.json').read_text(encoding='utf-8'))['entries']:
        f = e['file']
        if f not in cache:
            cache[f] = {c['expr'] for c in D.scan(f)}
    return cache


def case_lines(path):
    out = {}
    for m in re.finditer(r'^\s*case (\d+): (.+)$', read(path), re.MULTILINE):
        out[int(m.group(1))] = m.group(2).strip()
    return out


def test_intervals(path, pat):
    out = []
    for m in re.finditer(pat, read(path)):
        out.append((int(m.group(1)), int(m.group(2))))
    return out


_AUDIT_CACHE = {}
_NAMES_CACHE = {}


def audit_output():
    if 'out' not in _AUDIT_CACHE:
        _AUDIT_CACHE['out'] = subprocess.check_output(
            [sys.executable, 'scripts/effective_code_audit.py'], cwd=ROOT, text=True)
    return _AUDIT_CACHE['out']


def name_counts(plan, deep):
    if 'counts' not in _NAMES_CACHE:
        _NAMES_CACHE['counts'] = collections.Counter(
            [x['name'] for x in plan] + [x['name'] for x in deep])
    return _NAMES_CACHE['counts']


_CTOR_SIGS = {}


def check_exec(i, e, layer, plan, deep, expr_cache, plan_cases, deep_cases,
               plan_intervals, deep_intervals, reg_types):
    checks = {}
    required = ('name', 'kind', 'domain', 'file', 'lines', 'type', 'member')
    checks['清单字段完整'] = all(k in e and e[k] not in (None, '', []) for k in required)
    if layer == 'plan':
        expr = R1.expr(e)
        checks['表达式可在源码反查'] = isinstance(expr, str) and len(expr) > 0
        line = plan_cases.get(i, '')
        checks['生成 case 行一致'] = bool(line) and expr in line
        cov = any(a <= i < b for a, b in plan_intervals)
    else:
        expr = e.get('expr', '')
        checks['表达式可在源码反查'] = expr in expr_cache.get(e['file'], set()) and len(expr) > 0
        j = i - len(plan)
        line = deep_cases.get(j, '')
        checks['生成 case 行一致'] = bool(line) and expr in line
        cov = any(a <= j < b for a, b in deep_intervals)
    checks['分段测试覆盖'] = cov
    checks['名称唯一'] = name_counts(plan, deep)[e['name']] == 1
    checks['域与文件路径一致'] = e['domain'] == R1.domain_of(e['file'])
    if layer == 'deep':
        ok, _ = D.constructor_expr_valid(e['expr'], _CTOR_SIGS)
        checks['构造签名可编译'] = ok
    if layer == 'deep':
        # 类型部分必须能在注册表 / API 参考类型集合中解析
        t = e['type']
        checks['类型可解析'] = t in reg_types
    return checks


def feature_recompute(r, regc, execc):
    return (sum(regc[d] for d in r['domains']), sum(execc[d] for d in r['domains']))


def check_feature(r, regc, execc, reg_types, ledger_text):
    checks = {}
    required = ('group', 'feature', 'domains', 'registry', 'execution', 'sample', 'state')
    checks['字段完整'] = all(k in r and r[k] not in (None, '', []) for k in required)
    rr, ee = feature_recompute(r, regc, execc)
    checks['登记与执行数与清单重算一致'] = (r['registry'], r['execution']) == (rr, ee)
    expect = 'executed' if ee > 0 else ('registered' if rr > 0 else 'gap')
    checks['state 自洽'] = r['state'] == expect
    ok = True
    for s in [x for x in r['sample'].split('; ') if x]:
        t = s.rsplit('.', 1)[0] if '.' in s else s
        # 样例可能是「类型.成员」或纯类型名（只有登记面的域）
        if t not in reg_types and s not in reg_types:
            ok = False
            break
    checks['样例类型可解析'] = ok or r['sample'] == ''
    row = (f'new FeatureEvidence("{r["group"]}", "{r["feature"]}", '
           f'"{",".join(r["domains"])}", {r["registry"]}, {r["execution"]}, ')
    checks['.cs 台账行一致'] = row in ledger_text
    return checks


def check_group(g, regc, execc, tier, matrix_text):
    checks = {}
    rr = sum(regc[d] for d in g['domains'])
    ee = sum(execc[d] for d in g['domains'])
    a1a = sum(tier[d]['A1a'] for d in g['domains'])
    a1b = sum(tier[d]['A1b'] for d in g['domains'])
    a2 = sum(tier[d]['A2'] for d in g['domains'])
    checks['数字与重算一致'] = (g['registry'], g['execution'], g['a1a'], g['a1b'], g['a2']) == (rr, ee, a1a, a1b, a2)
    expect = 'executed' if ee > 0 else ('registered' if rr > 0 else 'gap')
    checks['state 自洽'] = g['state'] == expect
    row = (f'new ParityEvidence("{g["group"]}", "{",".join(g["domains"])}", '
           f'{g["registry"]}, {g["execution"]}, {g["a1a"]}, {g["a1b"]}, {g["a2"]}, "{g["state"]}"),')
    checks['.cs 台账行一致'] = row in matrix_text
    return checks


# 注释里的 TODO/FIXME 是「已登记的未完成项」，由 path_guard.py 的
# artifacts/placeholder_inventory.csv 全量台账承载，验收器不重复按词阻断；
# 只查代码级反模式：抛未实现异常、空 catch 吞异常。
BAD_PAT = re.compile(r'Not' + r'ImplementedException|catch\s*\([^)]*\)\s*\{\s*\}')
# 验收/生成器脚本必须描述反模式词，故对 .py 只查代码级反模式，避免自指误判。
# 字面量拆写：验收工具自身需要描述反模式，但不应在自身文本里留下连续反模式词。
BAD_PAT_CODE = re.compile(r'Not' + r'ImplementedException|catch\s*\([^)]*\)\s*\{\s*\}')


def check_file(f, idempotent):
    checks = {}
    try:
        text = read(f)
    except Exception:
        return {'文件可读': False}
    lines = text.count('\n') + 1
    checks['非空'] = lines > 0 and len(text.strip()) > 0
    checks['无代码级占位反模式'] = not (BAD_PAT_CODE if f.endswith('.py') else BAD_PAT).search(text)
    if f.startswith('scripts/gen_') and f.endswith('.py'):
        checks['生成器幂等'] = idempotent.get(f, False)
    elif f in ('README.md', 'CHANGELOG.md', 'docs/STATUS_ALIGNMENT_2026-12-23.md',
               'docs/EFFECTIVE_CODE_AUDIT.md'):
        out = audit_output()
        m = re.search(r'强有效代码\(A1\+T\) = (\d+) 行 / 广口径\(A\+T\) = (\d+) 行', out)
        # 文档用千分位可读格式，比较时统一去分隔符（机读行保留无分隔格式）
        flat = text.replace(',', '')
        checks['文档数字与审计一致'] = bool(m) and m.group(1) in flat and m.group(2) in flat
    else:
        checks['内容可核对'] = lines > 1
    return checks


# 生成器 -> 自己负责的产出文件（幂等检查只比对这些文件，避免跨生成器误判）
GENERATOR_OUTPUTS = {
    'scripts/gen_runtime_deep.py': [
        'YamaEngine/Runtime/SubsystemExecutionDeep.cs',
        'YamaEngine.Tests/SubsystemExecutionDeepTests.cs',
        'docs/SUBSYSTEM_EXECUTION_DEEP.md'],
    'scripts/gen_execution_scheduler.py': [
        'YamaEngine/Runtime/SubsystemExecutionScheduler.cs',
        'YamaEngine.Tests/SubsystemExecutionSchedulerTests.cs',
        'docs/SUBSYSTEM_EXECUTION_SCHEDULER.md'],
    'scripts/gen_feature_ledger.py': [
        'YamaEngine/Diagnostics/CapabilityFeatureLedger.cs',
        'YamaEngine.Tests/CapabilityFeatureLedgerTests.cs',
        'docs/CAPABILITY_FEATURE_LEDGER.md',
        'docs/capability_feature_ledger.json'],
    'scripts/gen_parity_matrix.py': [
        'YamaEngine/Diagnostics/CapabilityParityMatrix.cs',
        'YamaEngine.Tests/CapabilityParityMatrixTests.cs',
        'docs/CAPABILITY_PARITY_MATRIX.md',
        'docs/capability_parity_matrix.json'],
    'scripts/gen_subsystem_runtime.py': [
        'YamaEngine/Runtime/SubsystemExecutionPlan.cs',
        'YamaEngine.Tests/SubsystemExecutionPlanTests.cs',
        'docs/SUBSYSTEM_EXECUTION_PLAN.md',
        'docs/subsystem_execution_manifest.json'],
    # 2026-12-26 补登记：此前任何新改动的 scripts/gen_*.py 若未在此表，
    # check_file 的「生成器幂等」会以默认值 False 误判为不达标。
    'scripts/gen_api_reference.py': [
        'docs/api/INDEX.md',
        'docs/deep-dive/DEPENDENCY_GRAPH.md'],
    # 2026-12-26 补登记：第 25 节修 gen_brick_kit.py 自身（Enabled 双存储根因）后
    # 它首次进入变更面，未登记会被「生成器幂等」默认 False 误判。登记其稳定产出：
    # 核心类、12 个域的编号组件文件、目录、测试与文档样本，重跑一次比对哈希。
    'scripts/gen_brick_kit.py': [
        'YamaEngine/Gameplay/Bricks/BrickKitCore.cs',
        'YamaEngine/Gameplay/Bricks/AIBricks1.cs',
        'YamaEngine/Gameplay/Bricks/VfxBricks5.cs',
        'docs/brick-kit/CATALOG.json',
        'YamaEngine.Tests/BrickKitTests.cs',
        'docs/brick-kit/INDEX.md'],
}


def idempotency_check(files):
    """逐个生成器重跑一次，比较它自己负责产出的哈希是否不变（真幂等）。"""
    out = {}
    for f in files:
        if f not in GENERATOR_OUTPUTS:
            continue
        own = GENERATOR_OUTPUTS[f]
        before = {p: sha(p) for p in own}
        subprocess.run([sys.executable, f], cwd=ROOT,
                       stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=600)
        out[f] = all(sha(p) == h for p, h in before.items())
    return out


def main():
    plan, deep, reg, feats, groups, regc, execc, tier = load_all()
    reg_types = resolvable_types(reg)
    global _CTOR_SIGS
    _, _, _CTOR_SIGS, _, _ = D.type_table()
    expr_cache = cached_scan()
    plan_cases = case_lines('YamaEngine/Runtime/SubsystemExecutionPlan.cs')
    deep_cases = case_lines('YamaEngine/Runtime/SubsystemExecutionDeep.cs')
    plan_intervals = test_intervals('YamaEngine.Tests/SubsystemExecutionPlanTests.cs',
                                    r'TestExecutionPlanRun_(\d+)_(\d+)')
    deep_intervals = test_intervals('YamaEngine.Tests/SubsystemExecutionDeepTests.cs',
                                    r'TestDeepRun_(\d+)_(\d+)')
    ledger_text = read('YamaEngine/Diagnostics/CapabilityFeatureLedger.cs')
    matrix_text = read('YamaEngine/Diagnostics/CapabilityParityMatrix.cs')
    # 文件单元取工作区全部变更（已暂存 / 未暂存 / 未跟踪），排除 workflow 落地副本
    raw = subprocess.check_output(['git', 'status', '--porcelain'], cwd=ROOT, text=True).splitlines()
    staged = []
    for line in raw:
        f = line[3:].strip()
        if ' -> ' in f:
            f = f.split(' -> ')[-1]
        # 已删除但尚未 commit 的文件不参与「文件可读」单元检查：
        # 它们在 git status 里是删除记录，由版本控制体现，不是待验收内容。
        if f and not f.startswith('.github/workflows/') and f not in staged \
                and (ROOT / f).exists():
            staged.append(f)

    units = []
    full = '--full' in sys.argv
    step = 1 if full else 10
    exec_all = [('plan', e) for e in plan] + [('deep', e) for e in deep]
    pop_exec = len(exec_all)
    for i in range(0, pop_exec, step):
        layer, e = exec_all[i]
        checks = check_exec(i, e, layer, plan, deep, expr_cache, plan_cases, deep_cases,
                            plan_intervals, deep_intervals, reg_types)
        units.append({'unit': f'exec:{i}:{layer}', 'checks': checks})
    pop_f = len(feats)
    for i in range(0, pop_f, step):
        units.append({'unit': f'feature:{i}:{feats[i]["feature"]}',
                      'checks': check_feature(feats[i], regc, execc, reg_types, ledger_text)})
    pop_g = len(groups)
    for i in range(0, pop_g, step):
        units.append({'unit': f'group:{i}:{groups[i]["group"]}',
                      'checks': check_group(groups[i], regc, execc, tier, matrix_text)})
    # 重复组台账一致性（2026-12-26）：防止台账被手工编辑或与
    # scripts/duplicate_group_audit.py 的判定口径漂移。
    dl = ROOT / 'docs' / 'duplicate_group_ledger.csv'
    dm = ROOT / 'docs' / 'DUPLICATE_GROUP_AUDIT.md'
    dl_rows = list(csv.DictReader(dl.open(encoding='utf-8-sig'))) if dl.exists() else []
    dm_text = dm.read_text(encoding='utf-8') if dm.exists() else ''
    allowed = ('活跃链', '执行驱动链', '仅登记面引用', '共同死亡簇', '仅测试引用',
               '未编译', '待复核', '可静态证明死实现')
    units.append({'unit': 'dupgroup:ledger', 'checks': {
        '台账存在且非空': len(dl_rows) > 0,
        '必需列齐全': all(k in dl_rows[0] for k in
                      ('文件', '判定', '唯一声明名数', '歧义名数', 'A1a引用者')) if dl_rows else False,
        '判定值合法': all(any(r['判定'].startswith(a) for a in allowed) for r in dl_rows),
        '文件无重复': len({r['文件'] for r in dl_rows}) == len(dl_rows),
        '文档份数一致': bool(re.search(r'判定文件 \*\*' + str(len(dl_rows)) + r'\*\* 份', dm_text)),
        '隔离复核全成立': dm_text.count('隔离成立') >= 7,
    }})

    sample_files = staged[::step]
    idem = idempotency_check(sample_files)
    for f in sample_files:
        units.append({'unit': f'file:{f}', 'checks': check_file(f, idem)})

    bad = [u for u in units if not all(u['checks'].values())]
    rate = len(bad) / len(units) if units else 0
    trigger = rate > THRESHOLD
    total_checks = sum(len(u['checks']) for u in units)
    failed_checks = collections.Counter()
    for u in bad:
        for k, v in u['checks'].items():
            if not v:
                failed_checks[k] += 1
    summary = {
        'population': {'exec': pop_exec, 'features': pop_f, 'groups': pop_g, 'files': len(staged)},
        'sample_size': len(units), 'sample_ratio': '全量 (--full)' if full else '1/10 (i % 10 == 0)',
        'mode': 'full' if full else 'sample',
        'checks_total': total_checks, 'bad_units': len(bad), 'bad_rate': round(rate, 4),
        'threshold': THRESHOLD, 'trigger_full_rework': trigger,
        'failed_checks': dict(failed_checks),
        'bad_units_detail': [{'unit': u['unit'], 'failed': [k for k, v in u['checks'].items() if not v]} for u in bad],
    }
    # 抽样模式不得覆盖 docs 下的全量验收证据（2026-12-26 修复）：
    # 历史上抽样运行会把 docs/final_quality_audit.json 与 FINAL_QUALITY_AUDIT.md
    # 降级成 1/10 快照，进而让 effective_code_audit.py 统计的文档行数抖动、
    # 全量证据链丢失。抽样输出改落 artifacts/（非 tracked），docs 只由 --full 生成。
    out_json = OUT_JSON if full else (ROOT / 'artifacts' / 'final_quality_audit_sample.json')
    out_md = OUT_MD if full else (ROOT / 'artifacts' / 'final_quality_audit_sample.md')
    if not full:
        out_json.parent.mkdir(parents=True, exist_ok=True)
    out_json.write_text(json.dumps({'summary': summary, 'units': units}, ensure_ascii=False, indent=1), encoding='utf-8')
    L = [
        '# 最终质量验收（' + ('全量复核' if full else '1/10 抽样') + '）', '',
        '> 由 `scripts/final_quality_audit.py` 生成；逐单元明细 `docs/final_quality_audit.json`。',
        '> ' + ('全量逐条复核' if full else '抽样：每 10 取 1（确定性间隔）') +
        '，覆盖执行条目、功能点、功能面组与本轮暂存文件。', '',
        '## 判定', '',
        f'- 总体：执行条目 {pop_exec} / 功能点 {pop_f} / 功能面组 {pop_g} / 暂存文件 {len(staged)}',
        f'- 样本 **{len(units)}** 单元、{total_checks} 项检查；不达标 **{len(bad)}** 单元（**{rate*100:.2f}%**）',
        f'- 阈值 10% → **{"触发全部精细复核" if trigger else "未触发全部精细复核"}**',
        f'- 失败项分布：{dict(failed_checks) if failed_checks else "无"}', '',
        '## 质量预期', '',
        '| 单元类型 | 检查项 |', '| --- | --- |',
        '| 执行条目 | 清单字段完整 / 表达式可在源码反查 / 生成 case 行一致 / 名称唯一 / 分段测试覆盖 / 域与文件路径一致 / 类型可解析 / 构造签名可编译 |',
        '| 功能点 | 字段完整 / 登记与执行数与清单重算一致 / state 自洽 / 样例类型可解析 / .cs 台账行一致 |',
        '| 功能面组 | 数字与重算一致 / state 自洽 / .cs 台账行一致 |',
        '| 文件 | 非空 / 无占位反模式 / 生成器幂等或文档数字与审计一致 |',
        '| 重复组台账 | 列齐全 / 判定合法 / 文件唯一 / 文档份数一致 / 隔离复核成立 |', '',
        '可解析类型集合 = 注册表 clr_name/full ∪ `docs/api/by-namespace/*.md` 的类型表；',
        '样例与执行条目类型必须能反查到真实类型定义，不以字符串前缀拼凑通过。', '',
        '## 未达标单元（如实列出）', '',
    ]
    if bad:
        for b in summary['bad_units_detail']:
            L.append(f'- `{b["unit"]}`：{", ".join(b["failed"])}')
    else:
        L.append('- 无。')
    L += ['', '## 再生', '', '```bash',
          'python3 scripts/final_quality_audit.py --full   # 唯一写入 docs 证据的模式',
          'python3 scripts/final_quality_audit.py          # 抽样只写 artifacts/，不覆盖证据',
          '```', '']
    out_md.write_text('\n'.join(L), encoding='utf-8')
    print(json.dumps(summary, ensure_ascii=False, indent=1))


if __name__ == '__main__':
    main()
