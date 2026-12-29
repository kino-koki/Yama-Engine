#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""云端门禁覆盖审计：区分「正式生效」与「仅 ci/ 副本」，纯 Python 无需 SDK/GPU。

背景：仓库有 8 套静态守卫，但 `.github/workflows/` 下只有 `build.yml`
（只跑 dotnet build/test + smoke 60）。其余守卫都写在 `ci/*.yml` **落地副本**里，
尚未进入 `.github/workflows/`，因此**没有云端背书**。本脚本把这件事变成
机器可判定的台账，而不是靠口头说明。

判定口径（严格）：
  - `active`       : 守卫调用出现在 `.github/workflows/*.yml` 的 `run` 中 → 云端生效
  - `pending-copy` : 只出现在 `ci/*.yml` 副本中 → 有落地文件但未生效
  - `uncovered`    : 两处都没有 → 治理漏洞，--gate 直接红灯

不把「副本存在」算作「云端已生效」；不修改任何 workflow 文件。
"""
import argparse
import json
import pathlib
import re
import sys
import tempfile

try:
    import yaml
except ImportError:
    yaml = None

ROOT = pathlib.Path(__file__).resolve().parents[1]
ACTIVE_DIR = ROOT / ".github" / "workflows"
COPY_DIR = ROOT / "ci"
REPORT = ROOT / "artifacts" / "gate_coverage.json"
DOC = ROOT / "docs" / "GATE_COVERAGE.md"

# 8 套静态守卫：脚本相对路径 → 说明（文件缺失会直接报错，避免清单漂移）
GUARDS = {
    "scripts/path_guard.py": "路径 / 孤儿 / 治理守卫",
    "scripts/capability_audit.py": "能力台账一致性",
    "scripts/verify_package.py": "契约包验收（--self-test）",
    "scripts/cli_contract_gate.py": "CLI 契约门禁（真实模板数据 + 源码视图自测）",
    "scripts/csharp_lex.py": "C# 词法屏蔽共享模块（--self-test）",
    "scripts/hash_hotspot_gate.py": "SHA-256 热路径防回退门禁（--self-test）",
    "scripts/crc32_algorithm_gate.py": "CRC32 算法单一来源防回退门禁（--self-test）",
    "scripts/adler32_algorithm_gate.py": "Adler32 算法与 zlib 结构单一来源门禁（--self-test）",
    "scripts/nowarn_probe.py": "NoWarn 收敛门禁",
    "scripts/pipeline_wiring_gate.py": "主管线接线层级门禁",
    "scripts/gpu_validation_capture.py": "L4 证据契约校验（--self-test）",
    "scripts/test_inventory_gate.py": "测试清单漂移门禁（反射 vs 显式清单）",
    "scripts/assembly_boundary_check.py": "程序集边界检查（信息项）",
}

# ci/ 下被本台账跟踪的落地副本（新副本若未登记，--gate 会报未跟踪）
TRACKED_COPIES = {
    "ci/repo-guards.yml", "ci/cli-e2e.yml", "ci/godot3-capability-gate.yml",
    "ci/codeoss-gate.yml", "ci/npc-reality-ci.yml", "ci/build.matrix.yml",
}


def run_commands(path):
    """从 workflow yml 提取所有 run 命令文本（不执行）。"""
    if yaml is None:
        return []
    try:
        d = yaml.safe_load(path.read_text(encoding="utf-8"))
    except Exception:
        return []
    if not isinstance(d, dict):
        return []
    jobs = d.get("jobs") or {}
    out = []
    for job in (jobs.values() if isinstance(jobs, dict) else []):
        if not isinstance(job, dict):
            continue
        for step in (job.get("steps") or []):
            if isinstance(step, dict) and "run" in step:
                out.append(str(step["run"]))
    return out


def scan(root):
    active_dir, copy_dir = root / ".github" / "workflows", root / "ci"
    active_cmds = "\n".join(c for p in sorted(active_dir.glob("*.yml"))
                            for c in run_commands(p)) if active_dir.is_dir() else ""
    copy_files = sorted(copy_dir.glob("*.yml")) if copy_dir.is_dir() else []
    copy_cmds = "\n".join(c for p in copy_files for c in run_commands(p))

    guards = {}
    for rel, desc in GUARDS.items():
        # 只匹配以 python/python3 调用的形态，避免注释里提到文件名被误算
        pat = r"(?:^|\n)\s*(?:python3?|py)\s+" + re.escape(rel) + r"\b"
        in_active = bool(re.search(pat, active_cmds, re.M))
        in_copy = bool(re.search(pat, copy_cmds, re.M))
        status = "active" if in_active else ("pending-copy" if in_copy else "uncovered")
        guards[rel] = {"description": desc, "status": status,
                       "inActiveWorkflow": in_active, "inCopy": in_copy}

    actual = {p.relative_to(root).as_posix() for p in copy_files}
    tracked = set(TRACKED_COPIES)
    return {
        "formatVersion": 1,
        "kind": "yama-gate-coverage",
        "activeWorkflows": [p.relative_to(root).as_posix()
                            for p in sorted(active_dir.glob("*.yml"))] if active_dir.is_dir() else [],
        "copyWorkflows": sorted(actual),
        "untrackedCopies": sorted(actual - tracked),
        "missingTrackedCopies": sorted(tracked - actual),
        "guards": guards,
        "cloudBackedGuards": sum(1 for g in guards.values() if g["status"] == "active"),
        "pendingCopyGuards": sum(1 for g in guards.values() if g["status"] == "pending-copy"),
        "uncoveredGuards": sum(1 for g in guards.values() if g["status"] == "uncovered"),
        "totalGuards": len(guards),
    }


def gate(report, root=ROOT):
    errs = []
    for rel, g in report["guards"].items():
        if g["status"] == "uncovered":
            errs.append(f"守卫 {rel} 既不在 .github/workflows 也不在 ci/ 副本（治理漏洞）")
        if not (root / rel).is_file():
            errs.append(f"守卫脚本缺失: {rel}")
    if report["untrackedCopies"]:
        errs.append("ci/ 出现未登记副本: " + ", ".join(report["untrackedCopies"]))
    if report["missingTrackedCopies"]:
        errs.append("登记的 ci/ 副本缺失: " + ", ".join(report["missingTrackedCopies"]))
    return errs


def write_doc(report):
    lines = [
        "# 云端门禁覆盖台账", "",
        "由 `scripts/gate_coverage_audit.py` 静态解析 workflow 的 `run` 命令生成，非人工宣称。",
        "**口径：`ci/` 副本存在 ≠ 云端生效**；只有 `.github/workflows/*.yml` 中的调用算 active。", "",
        f"云端生效守卫：**{report['cloudBackedGuards']}/{report['totalGuards']}**；"
        f"仅副本待启用：**{report['pendingCopyGuards']}**；两处皆无：**{report['uncoveredGuards']}**。", "",
        "| 守卫 | 说明 | 状态 | 云端生效 | 副本落地 |", "|---|---|---|---|---|",
    ]
    for rel, g in report["guards"].items():
        lines.append(f"| `{rel}` | {g['description']} | `{g['status']}` | "
                     f"{'是' if g['inActiveWorkflow'] else '否'} | {'是' if g['inCopy'] else '否'} |")
    lines += ["", "## 生效范围", "",
              "正式 workflow：" + (", ".join(f"`{p}`" for p in report["activeWorkflows"]) or "（无）"),
              "", "落地副本（未生效）：", ""]
    lines += [f"- `{p}`" for p in report["copyWorkflows"]]
    lines += ["", "## 启用条件", "",
              "把 `ci/` 副本移入 `.github/workflows/` 需要带 `workflow` scope 的令牌，",
              "或在 GitHub 网页端创建/编辑 workflow 文件；当前 `repo` scope 令牌写入",
              "`.github/workflows/` 会被拒绝。本台账不执行任何写入，只让缺口可机器追问。", "",
              "注：`ci/cli-e2e.yml` 内三个 C# 命令步骤为 `continue-on-error` 信息项，",
              "启用后仍需真机运行实测才能转成阻断门禁。", "",
    ]
    DOC.write_text("\n".join(lines), encoding="utf-8")


def self_test():
    """临时目录造 3 种覆盖状态，验证 --gate 的放行与拦截。"""
    cases = []

    def make(root, active_runs, copy_runs, extra_copy=None, drop_copy=None):
        (root / ".github" / "workflows").mkdir(parents=True, exist_ok=True)
        (root / "ci").mkdir(exist_ok=True)
        (root / "scripts").mkdir(exist_ok=True)
        for rel in GUARDS:
            (root / rel).write_text("# stub\n", encoding="utf-8")
        (root / ".github" / "workflows" / "build.yml").write_text(
            "name: build\non: push\njobs:\n  build:\n    runs-on: ubuntu-latest\n    steps:\n"
            + "".join(f"      - run: '{r}'\n" for r in active_runs), encoding="utf-8")
        # 先造齐所有已登记副本（空壳），再把守卫命令写进 repo-guards.yml
        for name in TRACKED_COPIES:
            if name != drop_copy:
                (root / name).write_text("name: x\non: push\njobs: {}\n", encoding="utf-8")
        (root / "ci" / "repo-guards.yml").write_text(
            "name: guards\non: push\njobs:\n  guards:\n    runs-on: ubuntu-latest\n    steps:\n"
            + "".join(f"      - run: '{r}'\n" for r in copy_runs), encoding="utf-8")
        if extra_copy:
            (root / "ci" / extra_copy).write_text("name: extra\non: push\njobs: {}\n", encoding="utf-8")

    def check(name, build, should_pass):
        with tempfile.TemporaryDirectory(prefix="yama-gate-cov-") as td:
            root = pathlib.Path(td)
            build(root)
            r = scan(root)
            errs = gate(r, root)
            ok = (not errs) == should_pass
            cases.append(ok)
            print(f"  [{'PASS' if ok else 'FAIL'}] {name}"
                  + ("" if ok else f"  errs={errs[:2]}"))

    all_guards = [f"python3 {rel} --self-test" for rel in GUARDS]
    check("全部守卫落地副本 → 放行",
          lambda r: make(r, ["dotnet test"], all_guards), True)
    check("某守卫两处皆无 → 拦截",
          lambda r: make(r, ["dotnet test"], all_guards[1:]), False)
    check("守卫进入正式 workflow → 判为 active 且放行",
          lambda r: make(r, all_guards[:2], all_guards[2:]), True)
    check("未登记的新副本 → 拦截",
          lambda r: make(r, ["dotnet test"], all_guards, extra_copy="rogue.yml"), False)
    check("登记副本缺失 → 拦截",
          lambda r: make(r, ["dotnet test"], all_guards,
                         drop_copy="ci/godot3-capability-gate.yml"), False)

    total = len(cases)
    good = sum(cases)
    print(f"gate_coverage_audit --self-test: {'PASS' if good == total else 'FAIL'} ({good}/{total} cases)")
    return 0 if good == total else 1


def main():
    ap = argparse.ArgumentParser(description="云端门禁覆盖审计（正式 workflow vs ci 副本）")
    ap.add_argument("--gate", action="store_true", help="叠加治理门禁（不允许 uncovered / 副本漂移）")
    ap.add_argument("--self-test", action="store_true", help="造 3 种覆盖状态验证放行与拦截")
    a = ap.parse_args()

    if a.self_test:
        return self_test()

    if yaml is None:
        print("[ERROR] 需要 PyYAML 解析 workflow", file=sys.stderr)
        return 1
    report = scan(ROOT)
    REPORT.parent.mkdir(exist_ok=True)
    REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    write_doc(report)

    print(f"云端生效 {report['cloudBackedGuards']}/{report['totalGuards']} 套守卫；"
          f"仅副本 {report['pendingCopyGuards']} 套；两处皆无 {report['uncoveredGuards']} 套")
    for rel, g in report["guards"].items():
        print(f"  {rel:44} {g['status']}")
    print(f"报告: artifacts/gate_coverage.json / docs/GATE_COVERAGE.md")

    if a.gate:
        errs = gate(report)
        for x in errs:
            print(f"  [ERROR] {x}")
        print(f"gate_coverage_audit: {'PASS' if not errs else 'FAIL'} ({len(errs)} errors)")
        return 1 if errs else 0
    return 0


if __name__ == "__main__":
    sys.exit(main())
