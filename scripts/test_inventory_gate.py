#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""测试清单漂移门禁：反射发现 vs Program.cs 显式调用清单（纯静态，无需 SDK）。

仓库有两条测试执行路径：
  - `XunitAdapter.cs` 反射发现所有 `public static void Test*(...)`，由 `dotnet test` 执行；
  - `YamaEngine.Tests/Program.cs` 顶层语句里有一份**显式调用清单**，是另一条
    runner 路径。二者历史上就不同步（大量用例只靠反射覆盖）。

本脚本不假装把历史欠账一次修平，而是把「不同步」变成**可机器判定且不得恶化**的台账：
  - 逐类记录「声明但未登记」集合的哈希，变化即红灯 → 禁止新增未登记用例；
  - 显式调用清单只增不减，声明总数只增不减；
  - 新出现的测试类必须已全部登记（不允许带着欠账新增类）；
  - 补登记 / 重算欠账必须显式 `--init-baseline`，与 `pipeline_wiring_gate` 风格一致。

口径：历史欠账由 XunitAdapter 反射覆盖，`dotnet test` 仍会执行它们；
本门禁只保证**两条路径的差距不再悄悄扩大**，不宣称显式清单路径覆盖全部用例。
"""
import argparse
import hashlib
import json
import pathlib
import re
import sys
import tempfile

ROOT = pathlib.Path(__file__).resolve().parents[1]
TESTS = ROOT / "YamaEngine.Tests"
PROGRAM = TESTS / "Program.cs"
QUARANTINE = ROOT / "ci" / "quarantine-tests"
BASELINE = ROOT / "docs" / "test_inventory_baseline.json"
REPORT = ROOT / "artifacts" / "test_inventory.json"
DOC = ROOT / "docs" / "TEST_INVENTORY.md"

DECL_CLASS = re.compile(r"\b(?:public|internal)\s+(?:static\s+|sealed\s+|partial\s+)*class\s+(\w+)")
DECL_METHOD = re.compile(r"public\s+static\s+void\s+(Test\w+)\s*\(")
CALL = re.compile(r"\b(\w+)\.(Test\w+)\s*\(")


def digest(names):
    """集合摘要：与顺序无关。"""
    return hashlib.sha256("\n".join(sorted(names)).encode("utf-8")).hexdigest()[:16]


def scan(root):
    tests, program = root / "YamaEngine.Tests", root / "YamaEngine.Tests" / "Program.cs"
    quarantine = root / "ci" / "quarantine-tests"
    decl = {}
    files = [p for p in sorted(tests.rglob("*.cs")) if p.name != "Program.cs"]
    if quarantine.is_dir():
        files += sorted(quarantine.rglob("*.cs"))
    for p in files:
        s = p.read_text(encoding="utf-8-sig", errors="replace")
        classes = [(m.start(), m.group(1)) for m in DECL_CLASS.finditer(s)]
        for m in DECL_METHOD.finditer(s):
            owner = None
            for pos, name in classes:
                if pos < m.start():
                    owner = name
                else:
                    break
            if owner:
                decl.setdefault(owner, set()).add(m.group(1))
    call = {}
    if program.is_file():
        for m in CALL.finditer(program.read_text(encoding="utf-8-sig", errors="replace")):
            call.setdefault(m.group(1), set()).add(m.group(2))
    return decl, call


def summarize(decl, call):
    classes = sorted(set(decl) | set(call))
    out = {}
    for c in classes:
        d, k = decl.get(c, set()), call.get(c, set())
        missing = d - k
        out[c] = {"declCount": len(d), "callCount": len(k),
                  "missingCount": len(missing), "missingHash": digest(missing),
                  "callHash": digest(k), "declHash": digest(d)}
    return out


def build_baseline(summary):
    return {"formatVersion": 1, "kind": "yama-test-inventory-baseline",
            "note": "逐类记录『声明但未在 Program.cs 登记』集合哈希；变化须显式 --init-baseline。"
                    "历史欠账由 XunitAdapter 反射覆盖，不代表 dotnet test 未执行。",
            "classes": summary}


def check(summary, baseline):
    """返回 (errors, added_decls)；errors 为空即通过。"""
    errs, added = [], []
    old = baseline["classes"]
    for c, cur in summary.items():
        if c not in old:
            if cur["missingCount"] > 0:
                errs.append(f"新增测试类 {c} 带 {cur['missingCount']} 个未登记用例，须先登记或 --init-baseline")
            else:
                added.append((c, cur["declCount"]))
            continue
        prev = old[c]
        if cur["missingHash"] != prev["missingHash"]:
            errs.append(f"{c} 的『声明但未登记』集合发生变化 "
                        f"({prev['missingCount']} → {cur['missingCount']} 条)："
                        f"新增未登记用例或补登记均须显式 --init-baseline")
        if cur["declCount"] < prev["declCount"]:
            errs.append(f"{c} 声明用例数减少 ({prev['declCount']} → {cur['declCount']})")
        if cur["callCount"] < prev["callCount"]:
            errs.append(f"{c} 显式登记调用数减少 ({prev['callCount']} → {cur['callCount']})")
        elif cur["callCount"] > prev["callCount"] and cur["callHash"] == prev["callHash"]:
            errs.append(f"{c} 调用数增加但集合摘要未变，疑似解析异常")
        elif cur["callCount"] == prev["callCount"] and cur["callHash"] != prev["callHash"]:
            errs.append(f"{c} 显式调用集合被替换（同数量不同内容），须 --init-baseline")
    for c in old:
        if c not in summary:
            errs.append(f"基线中的测试类 {c} 消失")
    return errs, added


def write_doc(report, summary):
    total_decl = sum(v["declCount"] for v in summary.values())
    total_call = sum(v["callCount"] for v in summary.values())
    total_missing = sum(v["missingCount"] for v in summary.values())
    lines = [
        "# 测试清单台账（反射发现 vs 显式调用清单）", "",
        "由 `scripts/test_inventory_gate.py` 静态解析生成。仓库有两条执行路径："
        "`XunitAdapter` 反射发现全部 `public static void Test*()`（`dotnet test` 走这条），"
        "与 `YamaEngine.Tests/Program.cs` 顶层语句中的**显式调用清单**（另一条 runner 路径）。", "",
        f"- 声明的 Test* 用例：**{total_decl}**（{len(summary)} 个类）",
        f"- Program.cs 显式登记调用：**{total_call}**",
        f"- 声明但未登记（历史欠账）：**{total_missing}**", "",
        "**口径**：历史欠账由 XunitAdapter 反射覆盖，`dotnet test` 仍会执行它们；"
        "本台账不宣称显式清单路径覆盖全部用例，也**不假装修平历史欠账**，"
        "只保证两条路径的差距不再悄悄扩大——新增用例必须同时登记，"
        "补登记或重算欠账须显式 `--init-baseline`。", "",
        "## 欠账最多的类（前 15）", "",
        "| 类 | 声明 | 已登记 | 未登记 |", "|---|---|---|---|",
    ]
    top = sorted(summary.items(), key=lambda kv: -kv[1]["missingCount"])[:15]
    for c, v in top:
        lines.append(f"| `{c}` | {v['declCount']} | {v['callCount']} | {v['missingCount']} |")
    lines += ["", "## 门禁不变式", "",
              "- 每个类「声明但未登记」集合的哈希必须等于基线；",
              "- 声明用例数、显式登记调用数只增不减；",
              "- 新出现的测试类不允许带欠账；",
              "- 任何基线变化须 `python3 scripts/test_inventory_gate.py --init-baseline`。", ""]
    DOC.write_text("\n".join(lines), encoding="utf-8")


def self_test():
    """临时目录造 5 种清单变化，验证放行与拦截。"""
    cases = []

    def fixture(root, decl, calls):
        (root / "YamaEngine.Tests").mkdir(parents=True, exist_ok=True)
        (root / "docs").mkdir(exist_ok=True)
        (root / "artifacts").mkdir(exist_ok=True)
        for cls, methods in decl.items():
            body = "\n".join(f"    public static void {m}() {{ }}" for m in methods)
            (root / "YamaEngine.Tests" / (cls + ".cs")).write_text(
                f"namespace X;\npublic static class {cls}\n{{\n{body}\n}}\n", encoding="utf-8")
        prog = "\n".join(f"{c}.{m}();" for c, ms in calls.items() for m in ms)
        (root / "YamaEngine.Tests" / "Program.cs").write_text(prog + "\n", encoding="utf-8")

    def case(name, mutate, should_pass, rebaseline=False):
        with tempfile.TemporaryDirectory(prefix="yama-test-inv-") as td:
            root = pathlib.Path(td)
            fixture(root, {"AlphaTests": ["TestA", "TestB"], "BetaTests": ["TestC"]},
                    {"AlphaTests": ["TestA"], "BetaTests": ["TestC"]})
            global ROOT, BASELINE, REPORT, DOC
            old = (ROOT, BASELINE, REPORT, DOC)
            ROOT = root
            BASELINE = root / "docs" / "test_inventory_baseline.json"
            REPORT = root / "artifacts" / "test_inventory.json"
            DOC = root / "docs" / "TEST_INVENTORY.md"
            try:
                d, c = scan(root)
                BASELINE.write_text(json.dumps(build_baseline(summarize(d, c)),
                                              ensure_ascii=False, indent=2), encoding="utf-8")
                mutate(root)
                d2, c2 = scan(root)
                bl = json.loads(BASELINE.read_text(encoding="utf-8"))
                if rebaseline:
                    BASELINE.write_text(json.dumps(build_baseline(summarize(d2, c2)),
                                                  ensure_ascii=False, indent=2), encoding="utf-8")
                    bl = json.loads(BASELINE.read_text(encoding="utf-8"))
                errs, _ = check(summarize(d2, c2), bl)
                ok = (not errs) == should_pass
                cases.append(ok)
                print(f"  [{'PASS' if ok else 'FAIL'}] {name}" + ("" if ok else f"  errs={errs[:2]}"))
            finally:
                ROOT, BASELINE, REPORT, DOC = old

    def add_unregistered(root):
        p = root / "YamaEngine.Tests" / "AlphaTests.cs"
        p.write_text(p.read_text() + "    public static void TestNew() { }\n", encoding="utf-8")

    def add_registered(root):
        p = root / "YamaEngine.Tests" / "AlphaTests.cs"
        s = p.read_text()
        p.write_text(s[:s.rfind("}")] + "    public static void TestNew() { }\n}\n", encoding="utf-8")
        q = root / "YamaEngine.Tests" / "Program.cs"
        q.write_text(q.read_text() + "AlphaTests.TestNew();\n", encoding="utf-8")

    def backfill_debt(root):
        # AlphaTests 原本欠账 TestB；补登记会让 missing 集合缩小
        q = root / "YamaEngine.Tests" / "Program.cs"
        q.write_text(q.read_text() + "AlphaTests.TestB();\n", encoding="utf-8")

    def drop_call(root):
        q = root / "YamaEngine.Tests" / "Program.cs"
        q.write_text(q.read_text().replace("AlphaTests.TestA();\n", ""), encoding="utf-8")

    def drop_decl(root):
        p = root / "YamaEngine.Tests" / "AlphaTests.cs"
        p.write_text(p.read_text().replace("    public static void TestB() { }\n", ""), encoding="utf-8")

    def new_class_with_debt(root):
        (root / "YamaEngine.Tests" / "GammaTests.cs").write_text(
            "namespace X;\npublic static class GammaTests\n{\n    public static void TestG() { }\n}\n",
            encoding="utf-8")

    case("无变化 → 放行", lambda r: None, True)
    case("新增未登记用例 → 拦截", add_unregistered, False)
    case("新增并同步登记 → 放行（鼓励同步登记）", add_registered, True)
    case("补登记一条历史欠账 → 拦截（须显式重算基线）", backfill_debt, False)
    case("补登记 + 显式 --init-baseline → 放行", backfill_debt, True, rebaseline=True)
    case("删除已登记调用 → 拦截", drop_call, False)
    case("删除声明用例 → 拦截", drop_decl, False)
    case("新增带欠账的测试类 → 拦截", new_class_with_debt, False)
    total = len(cases)
    good = sum(cases)
    print(f"test_inventory_gate --self-test: {'PASS' if good == total else 'FAIL'} ({good}/{total} cases)")
    return 0 if good == total else 1


def main():
    ap = argparse.ArgumentParser(description="测试清单漂移门禁（反射发现 vs 显式调用清单）")
    ap.add_argument("--gate", action="store_true", help="按基线判定，差距扩大即红灯")
    ap.add_argument("--init-baseline", action="store_true", help="显式重算基线")
    ap.add_argument("--self-test", action="store_true", help="造 8 种清单变化验证放行与拦截")
    a = ap.parse_args()

    if a.self_test:
        return self_test()

    decl, call = scan(ROOT)
    summary = summarize(decl, call)
    if a.init_baseline:
        BASELINE.parent.mkdir(exist_ok=True)
        BASELINE.write_text(json.dumps(build_baseline(summary), ensure_ascii=False, indent=2),
                            encoding="utf-8")
        print(f"基线已重算: {BASELINE.relative_to(ROOT).as_posix()} ({len(summary)} 类)")

    if not BASELINE.is_file():
        print("[ERROR] 缺基线，请先 --init-baseline", file=sys.stderr)
        return 1
    baseline = json.loads(BASELINE.read_text(encoding="utf-8"))
    errs, added = check(summary, baseline)

    report = {"formatVersion": 1, "kind": "yama-test-inventory",
              "declCases": sum(v["declCount"] for v in summary.values()),
              "explicitCalls": sum(v["callCount"] for v in summary.values()),
              "historicalDebt": sum(v["missingCount"] for v in summary.values()),
              "classes": len(summary), "newFullyRegisteredClasses": added,
              "errors": errs}
    REPORT.parent.mkdir(exist_ok=True)
    REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    write_doc(report, summary)
    print(f"声明 {report['declCases']} / 显式登记 {report['explicitCalls']} / "
          f"历史欠账 {report['historicalDebt']}（{report['classes']} 类）")
    print(f"报告: artifacts/test_inventory.json / docs/TEST_INVENTORY.md")
    for x in errs:
        print(f"  [ERROR] {x}")
    if a.gate:
        print(f"test_inventory_gate: {'PASS' if not errs else 'FAIL'} ({len(errs)} errors)")
        return 1 if errs else 0
    return 0


if __name__ == "__main__":
    sys.exit(main())
