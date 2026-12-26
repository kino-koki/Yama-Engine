#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""固定顺序再生全部交付面，消除生成器之间的隐式顺序依赖。

顺序（依赖方向）：
    深度层重新采集 -> 深度层生成 -> 分帧调度器 -> 审计台账刷新 ->
    组级矩阵（内部自刷新台账）-> 功能点台账 -> API 参考 -> 契约测试 ->
    静态守卫 -> 重复组活跃性审计（依赖审计台账）-> 文档口径同步 -> 抽样验收 / 全量复核

用法（仓库根目录）：python3 scripts/regen_all.py [--full]
"""
import subprocess, sys, pathlib

ROOT = pathlib.Path(__file__).resolve().parent.parent
STEPS = [
    ['scripts/gen_runtime_deep.py', '--collect'],
    ['scripts/gen_runtime_deep.py'],
    ['scripts/gen_execution_scheduler.py'],
    ['scripts/effective_code_audit.py'],
    ['scripts/gen_parity_matrix.py'],
    ['scripts/gen_feature_ledger.py'],
    ['scripts/gen_api_reference.py'],
    ['scripts/gen_contract_tests.py'],
    ['scripts/path_guard.py'],
    ['scripts/duplicate_group_audit.py'],
    ['scripts/sync_docs_figures.py'],
]


def main():
    for step in STEPS:
        cmd = [sys.executable] + step
        print('RUN', ' '.join(step), flush=True)
        r = subprocess.run(cmd, cwd=ROOT, capture_output=True, text=True, timeout=1800)
        tail = (r.stdout or r.stderr).strip().splitlines()[-3:]
        for line in tail:
            print('   ', line, flush=True)
        if r.returncode != 0:
            raise SystemExit('再生失败: ' + ' '.join(step))
    mode = ['--full'] if '--full' in sys.argv else []
    print('RUN final_quality_audit', flush=True)
    r = subprocess.run([sys.executable, 'scripts/final_quality_audit.py'] + mode,
                       cwd=ROOT, capture_output=True, text=True, timeout=1800)
    print(r.stdout[-3000:], flush=True)
    if r.returncode != 0:
        raise SystemExit('验收脚本失败')
    print('再生与验收完成')


if __name__ == '__main__':
    main()
