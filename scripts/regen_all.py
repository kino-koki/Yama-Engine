#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""固定顺序再生全部交付面，消除生成器之间的隐式顺序依赖，并自证幂等。

顺序（依赖方向）：
    深度层重新采集 -> 深度层生成 -> 分帧调度器 -> 审计台账刷新 ->
    组级矩阵（内部自刷新台账）-> 功能点台账 -> API 参考 -> 契约测试 ->
    静态守卫 -> 重复组活跃性审计（依赖审计台账）-> 文档口径同步 -> 抽样验收 / 全量复核

幂等收敛（2026-12-27）：
    effective_code_audit.py 的「文档/台账/配置文本」「全仓可计行文本」按
    git ls-files 逐文件实测行数，包含本链路后面几步（API 参考、sync_docs_figures、
    final_quality_audit.json）才会重写的产物，也包含它自己生成的
    docs/EFFECTIVE_CODE_AUDIT.md。因此单趟 pass 读到的是上一轮的文档行数，
    需要 2~3 趟才到不动点——这不是源码/生成器漂移，而是跨步读写顺序依赖。
    本脚本连续跑 pass 直至「生成器可触及文件」的内容哈希稳定（实测通常 2~3 趟，
    上限 5 趟吸收并发合并带来的额外一轮），稳定后一次调用即自证幂等；
    不收敛则明确失败，不静默交出半成品。逐文件变化清单随每趟打印，
    便于定位新的顺序依赖而不是盲目提高上限。

用法（仓库根目录）：python3 scripts/regen_all.py [--full]
"""
import hashlib
import subprocess
import sys
import pathlib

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

MAX_PASSES = 5

# 生成器可触及的 tracked 文本面（后缀，str.endswith 接受元组；
# 曾用 '*.md' 这类 glob 字符串，endswith 恒 False，判据形同虚设，已修）。
# 判据只比较「一趟 pass 前后是否变化」，因此用户自己的未提交改动在 pass 间
# 保持不变，不会被误判为不收敛。
HASH_SUFFIXES = ('.md', '.json', '.csv', '.py', '.cs', '.yml', '.props')

# 验收脚本按设计取 git status 的「本轮变更文件」为 file: 单元，报告自身是
# tracked 文件，故工作区非空时报告内容随 VCS 状态变化——这属于既定口径，
# 不是生成器/源码漂移，从收敛判据中排除，避免把正常报告刷新误判为不收敛。
REPORT_SELF = {
    'docs/final_quality_audit.json',
    'docs/FINAL_QUALITY_AUDIT.md',
}


def touched_hashes():
    """逐文件取内容哈希（顺序稳定、与是否 commit 无关），返回 {path: sha256}。"""
    files = subprocess.check_output(['git', 'ls-files'], cwd=ROOT, text=True).splitlines()
    out = {}
    for f in sorted(files):
        if not f.endswith(HASH_SUFFIXES) or f in REPORT_SELF:
            continue
        p = ROOT / f
        if not p.is_file():
            continue
        try:
            out[f] = hashlib.sha256(p.read_bytes()).hexdigest()
        except OSError:
            pass
    return out


def run_pass():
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


def main():
    for i in range(1, MAX_PASSES + 1):
        before = touched_hashes()
        print(f'=== PASS {i}/{MAX_PASSES} ===', flush=True)
        run_pass()
        after = touched_hashes()
        if before == after:
            print(f'幂等收敛：第 {i} 趟后生成器产物哈希稳定', flush=True)
            print('再生与验收完成')
            return
        changed = sorted(f for f in set(before) | set(after)
                         if before.get(f) != after.get(f))
        print(f'第 {i} 趟后产物仍在变化（跨步读写顺序依赖），变化 {len(changed)} 文件，继续收敛', flush=True)
        for f in changed[:20]:
            print('    CHANGED', f, flush=True)
    raise SystemExit(f'再生链路 {MAX_PASSES} 趟后仍未收敛，禁止静默交付')


if __name__ == '__main__':
    main()
