#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""三张资源/接线表的交叉一致性门禁（纯 Python，无需 .NET SDK / GPU）。

仓库里同时存在三张各自演进的"真相表"：

  * WorldPipelineResourceLayout.Textures          —— 真实分配的纹理规格
  * WorldPassBindingTable.Passes                  —— 9 个 Pass 的真实命令状态接线
  * WorldRenderGraphResourceTable.Resources/Passes —— 图资源与 Read/Write 声明

此前只在文档里以"两套口径"一句带过。本脚本与
`YamaEngine/Rendering/WorldPassConsistency.cs` 的运行时审计同口径，静态复算：

  - 同名资源格式是否一致、绑定表有无孤儿引用、资源集合分区是否漂移；
  - 9 组 Pass 的读/写集合差异与访问类型差异；
  - 这些差异是否被 `WorldPassConsistencyContract` 逐条登记（每条带原因）。

`--gate` 与 `docs/pass_consistency_baseline.json` 比对：所有计数与**完整差异键
集合**必须逐项相等，契约键集合必须等于实际差异集合。任何未登记的新漂移、
已消失的旧条目、格式变化或分区变化都会让门禁失败，避免"改了表但契约没跟上"。

产出：
  artifacts/pass_consistency.json   机器判定明细（含完整差异键与原因）
  docs/PASS_CONSISTENCY.md          可读台账与"差异收敛清单"
退出码：有 ERROR 则 1。
"""
import argparse
import json
import pathlib
import re
import sys
from collections import Counter

ROOT = pathlib.Path(__file__).resolve().parents[1]
ENGINE = ROOT / "YamaEngine" / "Rendering"
BASELINE = ROOT / "docs" / "pass_consistency_baseline.json"
REPORT = ROOT / "artifacts" / "pass_consistency.json"
DOC = ROOT / "docs" / "PASS_CONSISTENCY.md"

LAYOUT_FILE = ENGINE / "WorldPipelineResourceLayout.cs"
BINDING_FILE = ENGINE / "WorldDefaultPassBindings.cs"
GRAPH_FILE = ENGINE / "WorldRenderGraphResources.cs"
CONTRACT_FILE = ENGINE / "WorldPassConsistency.cs"

CATS = ["ReadOnlyInBinding", "ReadOnlyInGraph", "WriteOnlyInBinding",
        "WriteOnlyInGraph", "AccessMismatch"]


def blocks(text, marker, terminator="};"):
    """按花括号深度切出 marker 之后所有 new() { ... } 顶层块（忽略字符串内括号）。"""
    s = text.split(marker, 1)[1].split(terminator, 1)[0]
    out, i = [], 0
    while True:
        m = re.search(r"new\(\)\s*\{", s[i:])
        if not m:
            break
        st = i + m.start()
        j = i + m.end() - 1
        depth, in_str, k = 1, False, j + 1
        while k < len(s) and depth > 0:
            c = s[k]
            if c == '"' and s[k - 1] != "\\":
                in_str = not in_str
            if not in_str:
                if c == "{":
                    depth += 1
                elif c == "}":
                    depth -= 1
            k += 1
        out.append(s[st + len("new()"):k])
        i = k
    return out


def q(block, field):
    m = re.search(field + r'\s*=\s*"([^"]+)"', block)
    return m.group(1) if m else None


def strs(block, field):
    m = re.search(field + r"\s*=\s*new\[\]\s*\{(.*?)\}", block, re.S)
    return re.findall(r'"([^"]+)"', m.group(1)) if m else []


def read_csharp():
    layout_src = LAYOUT_FILE.read_text(encoding="utf-8")
    binding_src = BINDING_FILE.read_text(encoding="utf-8")
    graph_src = GRAPH_FILE.read_text(encoding="utf-8")
    contract_src = CONTRACT_FILE.read_text(encoding="utf-8")

    layout = []
    for b in blocks(layout_src, "public static readonly WorldPipelineTextureSlot[] Textures ="):
        layout.append(dict(name=q(b, "Name"),
                           fmt=re.search(r"Format\s*=\s*RHIFormat\.([A-Za-z0-9_]+)", b).group(1)))

    binds = []
    for b in blocks(binding_src, "public static readonly WorldPassBindingSlot[] Passes ="):
        binds.append(dict(name=q(b, "Name"),
                          pass_id=re.search(r"Pass\s*=\s*RenderPass\.(\w+)", b).group(1),
                          kind="Compute" if "Kind = WorldPassExecutionKind.Compute" in b else "Graphics",
                          pso=strs(b, "PsoNames"), rtv=strs(b, "RtvNames"), srv=strs(b, "SrvNames"),
                          dsv=q(b, "DsvName"), uav=q(b, "UavName")))

    consts = dict(re.findall(r'public const string (\w+)\s*=\s*"([^"]+)"', graph_src))
    graph = []
    for b in blocks(graph_src, "public static readonly RenderGraphResourceSlot[] Resources ="):
        c = re.search(r"Name\s*=\s*(\w+)", b).group(1)
        graph.append(dict(name=consts[c],
                          fmt=re.search(r"Format\s*=\s*RHIFormat\.([A-Za-z0-9_]+)", b).group(1)))

    decls = []
    for b in blocks(graph_src, "public static readonly WorldPassResourceDeclaration[] Passes ="):
        def acc(field, fn):
            m = re.search(field + r"\s*=\s*(?:new\[\]|new RenderGraphAccessDeclaration\[\])\s*\{(.*?)\}",
                          b, re.S)
            if not m:
                return []
            out = []
            for call in re.finditer(fn + r"\((\w+)(?:,\s*RenderGraphResourceAccess\.(\w+))?\)",
                                    m.group(1)):
                out.append((consts[call.group(1)],
                            call.group(2) or ("ShaderRead" if fn == "R" else "RenderTarget")))
            return out
        decls.append(dict(name=q(b, "Name"),
                          pass_id=re.search(r"Pass\s*=\s*RenderPass\.(\w+)", b).group(1),
                          reads=acc("Reads", "R"), writes=acc("Writes", "W")))

    # 契约：E("Pass", WorldPassConsistencyCategory.X, "Resource", "原因"),
    contract = []
    for m in re.finditer(
            r'E\("([^"]+)",\s*WorldPassConsistencyCategory\.(\w+),\s*"([^"]+)",\s*\n\s*"([^"]*)"\)',
            contract_src):
        contract.append(dict(pass_name=m.group(1), category=m.group(2),
                             resource=m.group(3), reason=m.group(4)))
    return dict(layout=layout, binds=binds, graph=graph, decls=decls, contract=contract)


def key(p, c, r):
    return f"{p}|{c}|{r}"


def compute(data):
    layout, binds, graph, decls, contract = (
        data["layout"], data["binds"], data["graph"], data["decls"], data["contract"])
    ln = {x["name"] for x in layout}
    gn = {x["name"] for x in graph}
    bn = set()
    for b in binds:
        bn |= set(b["rtv"]) | set(b["srv"])
        if b["dsv"]:
            bn.add(b["dsv"])
        if b["uav"]:
            bn.add(b["uav"])
    shared, layout_only, graph_only = sorted(ln & gn), sorted(ln - gn), sorted(gn - ln)
    lf = {x["name"]: x["fmt"] for x in layout}
    gf = {x["name"]: x["fmt"] for x in graph}
    fmt_mismatch = sorted(n for n in shared if lf[n] != gf[n])
    orphans = sorted(bn - ln)

    # 期望分区（契约模块里的三组静态数组）
    def expected(field):
        src = CONTRACT_FILE.read_text(encoding="utf-8")
        m = re.search(r"public static readonly string\[\] " + field + r"\s*=\s*\{(.*?)\};",
                      src, re.S)
        return sorted(re.findall(r'"([^"]+)"', m.group(1))) if m else []
    exp_shared = expected("ExpectedSharedResources")
    exp_lo = expected("ExpectedLayoutOnlyResources")
    exp_go = expected("ExpectedGraphOnlyResources")
    set_mismatch = []
    for label, act, exp in [("Shared", shared, exp_shared), ("LayoutOnly", layout_only, exp_lo),
                            ("GraphOnly", graph_only, exp_go)]:
        for n in sorted(set(act) - set(exp)):
            set_mismatch.append(label + ":+" + n)
        for n in sorted(set(exp) - set(act)):
            set_mismatch.append(label + ":-" + n)

    divergences = []
    pass_order = {b["name"]: i for i, b in enumerate(binds)}
    dmap = {d["pass_id"]: d for d in decls}
    matched = 0
    for b in binds:
        d = dmap.get(b["pass_id"])
        if d is None:
            continue
        matched += 1
        bread = set(b["srv"]) | ({b["dsv"]} if b["dsv"] else set())
        bwrite = set(b["rtv"]) | ({b["uav"]} if b["uav"] else set()) | ({b["dsv"]} if b["dsv"] else set())
        rd = dict(d["reads"])
        wr = dict(d["writes"])
        for cat, diff in [("ReadOnlyInBinding", bread - set(rd)),
                          ("ReadOnlyInGraph", set(rd) - bread),
                          ("WriteOnlyInBinding", bwrite - set(wr)),
                          ("WriteOnlyInGraph", set(wr) - bwrite)]:
            for n in sorted(diff):
                divergences.append(dict(pass_name=b["name"], category=cat, resource=n))

        def exp_read(n):
            return {"DepthStencilRead", "DepthStencilWrite"} if n == b["dsv"] else {"ShaderRead"}

        def exp_write(n):
            if n == b["uav"]:
                return {"ShaderWrite"}
            if n == b["dsv"]:
                return {"DepthStencilWrite"}
            return {"RenderTarget"}
        bad = set()
        for n in bread:
            if n in rd and rd[n] not in exp_read(n):
                bad.add(n)
        for n in bwrite:
            if n in wr and wr[n] not in exp_write(n):
                bad.add(n)
        for n in sorted(bad):
            divergences.append(dict(pass_name=b["name"], category="AccessMismatch", resource=n))

    cat_order = {c: i for i, c in enumerate(CATS)}
    divergences.sort(key=lambda x: (pass_order[x["pass_name"]], cat_order[x["category"]], x["resource"]))
    keys = [key(x["pass_name"], x["category"], x["resource"]) for x in divergences]
    contract_keys = [key(x["pass_name"], x["category"], x["resource"]) for x in contract]
    ck = set(contract_keys)
    undeclared = [k for k in keys if k not in ck]
    stale = [k for k in contract_keys if k not in set(keys)]
    empty_reasons = [key(x["pass_name"], x["category"], x["resource"])
                     for x in contract if not x["reason"].strip()]
    by_cat = dict(Counter(x["category"] for x in divergences))
    by_pass = dict(Counter(x["pass_name"] for x in divergences))
    reasons = {key(x["pass_name"], x["category"], x["resource"]): x["reason"] for x in contract}

    return dict(
        layout_textures=len(ln), graph_resources=len(gn), binding_references=len(bn),
        shared=len(shared), layout_only=len(layout_only), graph_only=len(graph_only),
        shared_names=shared, layout_only_names=layout_only, graph_only_names=graph_only,
        matched_passes=matched, expected_passes=len(binds),
        divergences=len(keys), by_category=by_cat, by_pass=by_pass,
        divergence_keys=keys, contract_entries=len(contract), contract_keys=contract_keys,
        undeclared=undeclared, stale=stale, contract_valid=(
            len(ck) == len(contract_keys) and not empty_reasons and
            all(x["category"] in CATS for x in contract)),
        format_mismatches=fmt_mismatch, orphans=orphans, set_mismatches=sorted(set_mismatch),
        empty_reasons=empty_reasons, reasons=reasons)


GATE_FIELDS = ["layout_textures", "graph_resources", "binding_references", "shared",
               "layout_only", "graph_only", "matched_passes", "expected_passes",
               "divergences", "by_category", "by_pass", "divergence_keys",
               "contract_entries", "contract_keys", "format_mismatches", "orphans",
               "set_mismatches"]


def main():
    ap = argparse.ArgumentParser(description="三方资源/接线表一致性门禁")
    ap.add_argument("--gate", action="store_true", help="与基线比对，有 ERROR 则退出 1")
    ap.add_argument("--init-baseline", action="store_true", help="用当前判定生成/刷新基线")
    args = ap.parse_args()

    data = read_csharp()
    result = compute(data)
    errors = []
    if result["undeclared"]:
        errors.append("未登记差异 %d 条: %s" % (len(result["undeclared"]),
                                             ", ".join(result["undeclared"][:8])))
    if result["stale"]:
        errors.append("陈旧契约条目 %d 条: %s" % (len(result["stale"]), ", ".join(result["stale"][:8])))
    if result["format_mismatches"]:
        errors.append("同名资源格式漂移: " + ", ".join(result["format_mismatches"]))
    if result["orphans"]:
        errors.append("绑定表孤儿引用: " + ", ".join(result["orphans"]))
    if result["set_mismatches"]:
        errors.append("资源集合分区漂移: " + ", ".join(result["set_mismatches"]))
    if result["empty_reasons"]:
        errors.append("契约条目缺原因: " + ", ".join(result["empty_reasons"]))
    if not result["contract_valid"]:
        errors.append("契约自身不自洽（重复键 / 非法类别 / 空原因）")
    if result["matched_passes"] != result["expected_passes"]:
        errors.append("Pass 配对不完整: %d/%d" % (result["matched_passes"], result["expected_passes"]))
    if set(result["contract_keys"]) != set(result["divergence_keys"]):
        errors.append("契约键集合与实际差异集合不相等")

    if args.init_baseline:
        baseline = {k: result[k] for k in GATE_FIELDS}
        BASELINE.write_text(json.dumps(baseline, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        print("基线已写入:", BASELINE)

    if args.gate:
        if not BASELINE.exists():
            errors.append("基线不存在，请先 --init-baseline")
        else:
            base = json.loads(BASELINE.read_text(encoding="utf-8"))
            for k in GATE_FIELDS:
                if k not in base:
                    errors.append("基线缺字段: " + k)
                elif base[k] != result[k]:
                    errors.append("基线漂移 %s: baseline=%s actual=%s" %
                                  (k, str(base[k])[:160], str(result[k])[:160]))

    report = dict(result)
    report["errors"] = errors
    report["gate"] = "PASS" if not errors else "FAIL"
    REPORT.parent.mkdir(parents=True, exist_ok=True)
    REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")

    lines = ["# 三表一致性台账", "",
             "由 `scripts/pass_consistency_gate.py` 静态复算，与 "
             "`YamaEngine/Rendering/WorldPassConsistency.cs` 的运行时审计同口径。", "",
             "- 布局表纹理 / 图声明资源 / 绑定引用：**%d / %d / %d**" %
             (result["layout_textures"], result["graph_resources"], result["binding_references"]),
             "- 同名共享 %d，布局侧专有 %d，图声明侧专有 %d" %
             (result["shared"], result["layout_only"], result["graph_only"]),
             "- Pass 配对 %d/%d，实际差异 **%d** 条，契约登记 %d 条" %
             (result["matched_passes"], result["expected_passes"],
              result["divergences"], result["contract_entries"]),
             "- 未登记 %d / 陈旧 %d / 格式漂移 %d / 孤儿 %d / 分区漂移 %d" %
             (len(result["undeclared"]), len(result["stale"]), len(result["format_mismatches"]),
              len(result["orphans"]), len(result["set_mismatches"])),
             "", "## 按类别", ""]
    for c in CATS:
        lines.append("- %s: %d" % (c, result["by_category"].get(c, 0)))
    lines += ["", "## 差异收敛清单（每条均已在契约中登记原因）", "",
              "| Pass | 类别 | 资源 | 原因 |", "| --- | --- | --- | --- |"]
    for k in result["divergence_keys"]:
        p, c, r = k.split("|", 2)
        lines.append("| %s | %s | %s | %s |" %
                     (p, c, r, result["reasons"].get(k, "**未登记**").replace("|", "/")))
    lines += ["", "## 判定", "", "门禁：`%s`" % report["gate"]]
    if errors:
        for e in errors:
            lines.append("- ERROR: " + e)
    DOC.write_text("\n".join(lines) + "\n", encoding="utf-8")

    print("pass_consistency_gate: %s (divergences=%d contract=%d undeclared=%d stale=%d)" %
          (report["gate"], result["divergences"], result["contract_entries"],
           len(result["undeclared"]), len(result["stale"])))
    for e in errors:
        print("  ERROR:", e, file=sys.stderr)
    return 1 if errors else 0


if __name__ == "__main__":
    sys.exit(main())
