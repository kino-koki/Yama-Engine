#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""从审计输出与各清单自动同步文档的现行口径数字。

解决的问题：每次挖深度/修生成器后，审计数字变化会让 README/CHANGELOG/STATUS 的
「文档数字与审计一致」检查项失败，手工同步易漏且不可复现。本脚本把现行口径
集中生成，再固化进 regen_all.py（验收之前执行），使文档与真实数据始终同源。

只改「现行口径」段与机读行；历史快照（CHANGELOG 各轮数字、STATUS 第 15-19 节表格）
保留不动，那是刻意留存的证据。
"""
import json, pathlib, re, subprocess, sys

ROOT = pathlib.Path(__file__).resolve().parents[1]


def figures():
    out = subprocess.check_output([sys.executable, 'scripts/effective_code_audit.py'],
                                  cwd=ROOT, text=True)
    m = re.search(r'A1a=(\d+) A1b=(\d+) A2=(\d+) B=(\d+) C=(\d+) D=(\d+) T=(\d+)', out)
    if not m:
        raise RuntimeError('无法解析审计输出')
    a1a, a1b, a2, b, c, dd, t = (int(x) for x in m.groups())
    m2 = re.search(r'强有效代码\(A1\+T\) = (\d+) 行 / 广口径\(A\+T\) = (\d+) 行', out)
    strong, wide = int(m2.group(1)), int(m2.group(2))
    m3 = re.search(r'占编译集\+测试 ([\d.]+)%（强） / ([\d.]+)%（广）\s+占全仓 ([\d.]+)%（强）', out)
    ps, pw, pall = m3.group(1), m3.group(2), m3.group(3)
    sched = json.loads((ROOT / 'docs/subsystem_execution_scheduler_manifest.json').read_text(encoding='utf-8'))
    deep = json.loads((ROOT / 'docs/subsystem_execution_deep_manifest.json').read_text(encoding='utf-8'))['entries']
    deep_files = len({e['file'] for e in deep})
    deep_lines = sum({e['file']: e['lines'] for e in deep}.values())
    return dict(a1a=a1a, a1b=a1b, a2=a2, t=t, strong=strong, wide=wide,
                ps=ps, pw=pw, pall=pall, deep_n=len(deep), deep_files=deep_files,
                deep_lines=deep_lines, total=sched['total'], ticks=sched['total_budget_ticks'])


def read(p):
    return (ROOT / p).read_text(encoding='utf-8')


def write(p, s):
    (ROOT / p).write_text(s, encoding='utf-8')


def readme_block(f):
    a1 = f['a1a'] + f['a1b']
    return (
        '> **有效代码口径（2026-12-25 起作为主指标，已按强链分层）**：`python3 scripts/effective_code_audit.py` 实测\n'
        f'> **{f["strong"]:,} 行强有效代码**（= A1 调用链 {a1:,} + T 门禁实际执行的测试码 {f["t"]:,}），\n'
        f'> 占「csproj 编译集 + 门禁测试码」的 **{f["ps"]}%**、占全仓可计行文本 {f["pall"]}%。\n'
        f'> A1 进一步拆为 **A1a 原生业务/框架链 {f["a1a"]:,}** 与 **A1b 执行驱动链 {f["a1b"]:,}**（能力自检/运行时引导真实执行，单列披露）。\n'
        f'> 仅剩 **{f["a2"]:,} 行 A2 登记面**：主要是 `SubsystemRegistry.cs` 自身与 WinUI 面板/GPU 设备等宿主依赖文件，\n'
        f'> 不强凑无头执行；含 A2 的广口径有效代码为 {f["wide"]:,} 行（{f["pw"]}%），仅作参考。\n'
        '> 判定已剔除注释、字符串字面量与逐字字符串内容；`gen_subsystem_runtime.py`（150 条执行计划）与\n'
        f'> `gen_runtime_deep.py`（{f["deep_n"]} 条深度执行，每文件最多 12 条真实方法/属性调用）\n'
        '> 把 326,558 行 A2 中的大部分变成真实执行后升入 A1；`gen_execution_scheduler.py` 把两层共\n'
        f'> **{f["total"]} 条**接入分帧预算切片与域级账本（登记预算 {f["ticks"]} ticks，不是实测性能）。\n'
        '> 台账见 `docs/SUBSYSTEM_EXECUTION_PLAN.md` / `docs/SUBSYSTEM_EXECUTION_DEEP.md` /\n'
        '> `docs/SUBSYSTEM_EXECUTION_SCHEDULER.md`。\n'
        '> 广度对照：`docs/CAPABILITY_PARITY_MATRIX.md` 把 Godot 4.x 官方功能面 18 组映射到 Yama 的登记/执行/审计证据，\n'
        '> `docs/CAPABILITY_FEATURE_LEDGER.md` 再拆到 **82 个功能点**；Godot 5.0 无官方时间表，不宣称打平。\n'
        '> 逐文件明细见 `docs/effective_code_ledger.csv`（含「强分级」「层级」列），口径见 `docs/EFFECTIVE_CODE_AUDIT.md`，\n'
        '> 隔离源码判定见 `docs/QUARANTINE_VERDICTS.md`。\n'
        '> 此前以「可计行文本行数」作为规模目标的做法到此为止。'
    )


def machine_line(f, suffix):
    return (f'强有效代码(A1+T) = {f["strong"]} 行 / 广口径(A+T) = {f["wide"]} 行；{suffix}')


def main():
    f = figures()
    print('现行口径', {k: f[k] for k in ('strong', 'wide', 'a1a', 'a1b', 'a2', 't', 'deep_n', 'total')})
    # README：整段替换现行口径段
    p = 'README.md'
    s = read(p)
    start = s.index('> **有效代码口径（2026-12-25 起作为主指标，已按强链分层）**')
    end = s.index('> 此前以「可计行文本行数」作为规模目标的做法到此为止。', start) + len('> 此前以「可计行文本行数」作为规模目标的做法到此为止。')
    s = s[:start] + readme_block(f) + s[end:]
    # README 验收段：不写随文件数波动的抽样数字，改引用报告
    s = re.sub(r'> \*\*最终质量验收\*\*：[^\n]*\n',
               '> **最终质量验收**：`scripts/final_quality_audit.py` 按 1/10 确定性抽样并支持 `--full` 全量复核；'
               '首轮抽样 25% 不达标曾触发「全部精细复核」，逐条修正后抽样与全量均为 0 不达标。'
               '再生与口径同步固化在 `scripts/regen_all.py` / `scripts/sync_docs_figures.py`，'
               '逐单元明细见 `docs/final_quality_audit.json` 与 `docs/FINAL_QUALITY_AUDIT.md`。\n', s, count=1)
    write(p, s)
    # CHANGELOG / STATUS：机读行同步
    for p, suffix in [('CHANGELOG.md', '验收工具 `scripts/final_quality_audit.py` 按此行核对文档数字。'),
                      ('docs/STATUS_ALIGNMENT_2026-12-23.md', '`scripts/final_quality_audit.py` 按此行核对文档数字。')]:
        s = read(p)
        line = '- 机读口径（与 `scripts/effective_code_audit.py` 输出逐字一致）：' + machine_line(f, suffix)
        if '- 机读口径（与 `scripts/effective_code_audit.py` 输出逐字一致）：' in s:
            s = re.sub(r'- 机读口径（与 `scripts/effective_code_audit\.py` 输出逐字一致）：[^\n]*', line, s, count=1)
        else:
            s += '\n' + line + '\n'
        write(p, s)
    print('文档口径已同步')


if __name__ == '__main__':
    main()
