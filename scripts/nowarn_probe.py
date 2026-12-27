#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""NoWarn 抑制类别的静态必要性与收敛门禁（纯 Python，无需 .NET SDK）。

质量轴的核心债务：`Directory.Build.props` 用 <NoWarn> 显式抑制一批警告，
「0 错误 0 警告」是**抑制后口径**。本脚本做两件事：

  A. 对可静态识别的类别，扫描 `YamaEngine/**/*.cs` 中是否仍存在对应的代码模式；
     0 命中 = 该抑制不再必要，是应拆除的冗余债务（拆除后仍需云端 -warnaserror 实测）。
     语义无法静态判定的类别标为 `unprobeable`，不猜、不误报。
  B. `--gate` 与 `docs/nowarn_baseline.json` 比较：禁止**新增**抑制类别，
     类别总数只减不增；把「质量轴收敛」从记账变成阻断式判定。

口径：正则探测是启发式，0 命中不等于编译器保证 0 警告；真正的判定以
Windows + .NET 10 的 `-warnaserror` 构建为准。本脚本只回答「哪些抑制值得拆」。

用法：
    python3 scripts/nowarn_probe.py              # 探测 + 写 artifacts/nowarn_probe.json
    python3 scripts/nowarn_probe.py --gate       # 叠加基线收敛门禁
    python3 scripts/nowarn_probe.py --init-baseline  # 生成/更新基线（须显式调用）
"""
import argparse
import json
import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parents[1]
PROPS = ROOT / "Directory.Build.props"
ENGINE = ROOT / "YamaEngine"
BASELINE = ROOT / "docs" / "nowarn_baseline.json"
REPORT = ROOT / "artifacts" / "nowarn_probe.json"

# 可静态识别的类别 → (说明, 正则, 是否需整文件文本)
# 注：只列语义明确、正则不会大面积误报的类别；其余一律 unprobeable。
# CS1717 必须排除 `clone.X = X;` 这类成员访问（左侧前有点号），
# 否则会把大量克隆代码误判成自赋值：实测未修正时 19306 命中，修正后仅 1 处真实自赋值。
# CS0472（值类型与 null 比较）经样本核对为误报高发（把 `bool HasPlan => _plan != null`
# 连成一行），CS0067 只能数出 event 声明数、无法判定「从未使用」，二者均不参与拆除判据。
PROBES = {
    "CS0465": ("引入 Finalize 方法（非析构函数语法）",
               r"(?:~\s*\w+\s*\(|\bvoid\s+Finalize\s*\()"),
    "CS1717": ("对同一变量自赋值",
               r"(?<![\w.])\b(\w+)\s*=\s*\1\s*;"),
    "CS0420": ("对 volatile 字段使用 ref/out（同行近似）",
               r"\b(?:ref|out)\s+[^\n;]*\bvolatile\b|\bvolatile\b[^\n;]*\b(?:ref|out)\b"),
    "CS0109": ("不必要的 new 修饰符",
               r"\bnew\s+(?:public|private|protected|internal|static|virtual|override|sealed|readonly|async|unsafe)\b"),
}

# 佐证计数：CS0420 的正则要求同行共现，跨行用法可能漏报，
# 故单独统计 volatile / ref-out 规模并在报告中披露，避免把 0 命中误读成 0 风险。
CONTEXT_COUNTS = {
    "volatile_occurrences": r"\bvolatile\b",
    "ref_out_occurrences": r"\b(?:ref|out)\s",
}

# 这些类别的触发条件依赖编译器完整语义（可空性流分析、类型层次、互操作绑定、
# BCL 废弃标记等），静态正则不可靠，明确不猜测。
UNPROBEABLE_REASON = (
    "触发依赖编译器语义分析/类型层次/BCL 标记，静态正则不可靠；"
    "拆除须以 -warnaserror 云端实测为准"
)


def parse_nowarn():
    if not PROPS.is_file():
        raise SystemExit(f"[FATAL] 缺少 {PROPS}")
    s = PROPS.read_text(encoding="utf-8-sig")
    m = re.search(r"<NoWarn>(.*?)</NoWarn>", s, re.S)
    if not m:
        raise SystemExit("[FATAL] Directory.Build.props 缺 <NoWarn>")
    body = re.sub(r"<!--.*?-->", "", m.group(1), flags=re.S)
    return [x.strip() for x in re.split(r"[;,\s]+", body) if re.fullmatch(r"(?:CS|SYSLIB)\d+", x.strip())]


def cs_files():
    if not ENGINE.is_dir():
        return []
    return sorted(p for p in ENGINE.rglob("*.cs") if p.is_file())


def probe(codes, files):
    texts = [(p, p.read_text(encoding="utf-8-sig", errors="replace")) for p in files]
    out = {}
    for code in codes:
        if code not in PROBES:
            out[code] = {"status": "unprobeable", "reason": UNPROBEABLE_REASON}
            continue
        desc, pat = PROBES[code]
        rx = re.compile(pat, re.M)
        hits, sample = 0, []
        for p, t in texts:
            n = len(rx.findall(t))
            if n:
                hits += n
                if len(sample) < 5:
                    sample.append(f"{p.relative_to(ROOT).as_posix()} x{n}")
        out[code] = {
            "status": "probeable",
            "description": desc,
            "pattern_hits": hits,
            "sample": sample,
            "removal_candidate": hits == 0,
        }
    evidence = {k: sum(len(re.findall(p, t)) for _, t in texts)
                for k, p in CONTEXT_COUNTS.items()}
    return out, evidence


def main():
    ap = argparse.ArgumentParser(description="NoWarn 静态探测与收敛门禁")
    ap.add_argument("--gate", action="store_true", help="叠加基线收敛门禁")
    ap.add_argument("--init-baseline", action="store_true", help="生成/更新基线")
    a = ap.parse_args()

    codes = parse_nowarn()
    files = cs_files()
    result, evidence = probe(codes, files)
    candidates = [c for c, v in result.items() if v.get("removal_candidate")]
    report = {
        "suppressed_count": len(codes),
        "suppressed": codes,
        "scanned_cs_files": len(files),
        "probeable": sum(1 for v in result.values() if v["status"] == "probeable"),
        "unprobeable": sum(1 for v in result.values() if v["status"] == "unprobeable"),
        "removal_candidates": candidates,
        "context_evidence": evidence,
        "caveat": "CS0420 为同行近似探测，跨行 volatile + ref/out 可能漏报；"
                  "0 命中不等于编译器保证 0 警告，拆除一律以 -warnaserror 云端实测为准。",
        "categories": result,
    }
    REPORT.parent.mkdir(exist_ok=True)
    REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")

    print(f"NoWarn 抑制类别: {len(codes)}（可静态探测 {report['probeable']} / 语义型 {report['unprobeable']}）")
    print(f"扫描 C# 文件: {len(files)}")
    for c, v in result.items():
        if v["status"] == "probeable":
            print(f"  {c:10} hits={v['pattern_hits']:<5} "
                  f"{'← 可拆除候选' if v['removal_candidate'] else ''}  {v['description']}")
    print(f"佐证计数: volatile={evidence['volatile_occurrences']}, "
          f"ref/out={evidence['ref_out_occurrences']}（CS0420 同行近似，跨行可能漏报）")
    print(f"拆除候选: {', '.join(candidates) if candidates else '（无）'}")

    if a.init_baseline:
        BASELINE.parent.mkdir(exist_ok=True)
        BASELINE.write_text(json.dumps({
            "formatVersion": 1,
            "kind": "yama-nowarn-baseline",
            "note": "质量轴收敛基线：类别数只减不增；更新须显式 --init-baseline 并经云端 -warnaserror 验证。",
            "suppressed_count": len(codes),
            "suppressed": sorted(codes),
        }, ensure_ascii=False, indent=2), encoding="utf-8")
        print(f"基线已写入: {BASELINE.relative_to(ROOT).as_posix()}")
        return 0

    rc = 0
    if a.gate:
        if not BASELINE.is_file():
            print(f"[ERROR] 缺基线 {BASELINE.relative_to(ROOT).as_posix()}")
            return 1
        b = json.loads(BASELINE.read_text(encoding="utf-8"))
        old, now = set(b["suppressed"]), set(codes)
        added, removed = sorted(now - old), sorted(old - now)
        print(f"基线类别数 {len(old)} → 当前 {len(now)}；新增 {added or '无'}；拆除 {removed or '无'}")
        if added:
            print(f"[ERROR] 禁止新增 NoWarn 抑制类别: {added}")
            rc = 1
        if len(now) > len(old):
            print(f"[ERROR] 抑制类别总数不得增加: {len(old)} → {len(now)}")
            rc = 1
        if removed:
            print(f"[收敛] 已拆除 {len(removed)} 类抑制: {removed}（须有云端 -warnaserror 绿灯证据）")
        print(f"nowarn_gate: {'PASS' if rc == 0 else 'FAIL'} "
              f"(report: artifacts/nowarn_probe.json)")
    return rc


if __name__ == "__main__":
    sys.exit(main())
