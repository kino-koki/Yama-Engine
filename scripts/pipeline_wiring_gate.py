#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""主管线接线层级门禁（纯 Python，无需 .NET SDK / Windows / GPU）。

M2 的核心问题是「实现完整但没接进渲染主循环」。本脚本把三条高级光照管线的
接线状态做成**可机器判定的分级台账**，取代口头宣称：

  L0 implemented    类型声明存在（实现文件里能反查到 `class X`）
  L1 instantiated   全仓有 `new X(`，不只是类型声明
  L2 bridged        CPU 桥接层持有并在 Execute/Denoise 中调用，
                    或 SceneRendererReal 暴露显式入口 / PathTracer 挂点登记
  L3 in_render_loop SceneRendererReal.RenderScene 方法体内出现逐帧调用
  L4 gpu_integrated RenderScene 内出现 PathTracer.Render(cmd, ...) 级别的
                    GPU command-list 集成（此级仍需真机出图/帧时间背书）

`--gate` 与 docs/pipeline_wiring_baseline.json 比对：级别**只升不降**；
上升必须显式 `--init-baseline` 登记（并附云端 -warnaserror 与真机证据），
避免「改了源码但台账没跟上」或「台账自称已接线但源码没有」。

产出：
  artifacts/pipeline_wiring.json   机器判定明细（含证据文件:行）
  docs/PIPELINE_WIRING.md          可读台账与「下一级缺什么」
退出码：有 ERROR 则 1。
"""
import argparse
import json
import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parents[1]
ENGINE = ROOT / "YamaEngine"
TESTS = ROOT / "YamaEngine.Tests"
BASELINE = ROOT / "docs" / "pipeline_wiring_baseline.json"
REPORT = ROOT / "artifacts" / "pipeline_wiring.json"
DOC = ROOT / "docs" / "PIPELINE_WIRING.md"

RENDERER = ENGINE / "Rendering" / "SceneRendererReal.cs"
BRIDGE = ENGINE / "Rendering" / "AdvancedLightingBridge.cs"

LEVEL_NAMES = ["implemented", "instantiated", "bridged", "in_render_loop", "gpu_integrated"]
# 索引 = 层级号，文案 = 达到该级的判据（也是上一级的「缺什么」）
LEVEL_REQUIREMENT = [
    "L0: 实现文件中能反查到类型声明 `class X`",
    "L1: 实现之外有真实实例化 `new X(`，不只是类型声明",
    "L2: AdvancedLightingBridge / SceneRendererReal 暴露显式调用入口或挂点",
    "L3: SceneRendererReal.RenderScene 主循环内逐帧驱动 ExecuteAdvancedLighting",
    "L4: GPU command-list 级集成，并给出真机出图 + 帧时间基线",
]

PIPELINES = {
    "ReSTIR": {
        "decl_file": "YamaEngine/Rendering/ReSTIRDirectIllumination.cs",
        "type": "ReSTIRPipeline",
        "bridge_call": r"_restir\.(?:Execute|Resize|FrameIndex)",
        "exposed": "EnableAdvancedLighting",
    },
    "SVGF": {
        "decl_file": "YamaEngine/Rendering/SVGFDenoiser.cs",
        "type": "SVGFPipeline",
        "bridge_call": r"_svgf\.(?:Denoise|Reset)",
        "exposed": "ExecuteAdvancedLighting",
    },
    "PathTracer": {
        "decl_file": "YamaEngine/Rendering/PathTracer.cs",
        "type": "PathTracer",
        "bridge_call": r"PathTracerHook",
        "exposed": "PathTracerHook",
    },
}


def cs_texts():
    out = {}
    for base in (ENGINE, TESTS):
        if not base.is_dir():
            continue
        for p in sorted(base.rglob("*.cs")):
            out[p.relative_to(ROOT).as_posix()] = p.read_text(
                encoding="utf-8-sig", errors="replace")
    return out


def line_of(text, pos):
    return text[:pos].count("\n") + 1


def method_body(text, signature_regex):
    """按花括号配对提取方法体；返回 (起始行, 结束行, 方法体文本) 或 None。"""
    m = re.search(signature_regex, text, re.M)
    if not m:
        return None
    open_pos = text.find("{", m.end())
    if open_pos < 0:
        return None
    depth, i = 0, open_pos
    while i < len(text):
        c = text[i]
        if c == "{":
            depth += 1
        elif c == "}":
            depth -= 1
            if depth == 0:
                return line_of(text, m.start()), line_of(text, i), text[open_pos:i + 1]
        i += 1
    return line_of(text, m.start()), line_of(text, len(text)), text[open_pos:]


def evidence(texts, pattern, limit=4):
    """返回 [(文件:行, 行文本)]，按文件排序，排除注释行。"""
    rx = re.compile(pattern)
    hits = []
    for rel, t in sorted(texts.items()):
        for m in rx.finditer(t):
            line = t[t.rfind("\n", 0, m.start()) + 1:t.find("\n", m.end())].strip()
            if line.startswith(("//", "///", "*", "/*")):
                continue
            hits.append((f"{rel}:{line_of(t, m.start())}", line[:140]))
            if len(hits) >= limit:
                return hits
    return hits


def measure(texts):
    renderer = texts.get(RENDERER.relative_to(ROOT).as_posix(), "")
    bridge = texts.get(BRIDGE.relative_to(ROOT).as_posix(), "")
    main = method_body(renderer, r"public\s+void\s+RenderScene\s*\([^)]*outputRTV[^)]*\)")
    main_body = main[2] if main else ""
    main_span = f"SceneRendererReal.cs:{main[0]}-{main[1]}" if main else "未找到"

    out = {"formatVersion": 1, "kind": "yama-pipeline-wiring",
           "renderLoop": main_span, "scanScope": "YamaEngine + YamaEngine.Tests",
           "levelNames": LEVEL_NAMES, "pipelines": {}}
    for name, cfg in PIPELINES.items():
        typ, decl = cfg["type"], cfg["decl_file"]
        steps = []

        # L0 声明
        d = texts.get(decl, "")
        m = re.search(r"\bclass\s+" + re.escape(typ) + r"\b", d)
        l0 = bool(m)
        steps.append({"level": 0, "pass": l0,
                      "evidence": [f"{decl}:{line_of(d, m.start())}  class {typ}"] if m else []})

        # L1 实例化（生产代码与测试都算，但记录来源）
        e1 = evidence(texts, r"\bnew\s+" + re.escape(typ) + r"\s*\(", limit=6)
        steps.append({"level": 1, "pass": bool(e1),
                      "evidence": [f"{p}  {l}" for p, l in e1]})

        # L2 桥接 / 显式入口
        e2 = evidence({BRIDGE.relative_to(ROOT).as_posix(): bridge,
                       RENDERER.relative_to(ROOT).as_posix(): renderer},
                      r"(?:" + cfg["bridge_call"] + r"|\b" + re.escape(cfg["exposed"]) + r"\b)", limit=6)
        steps.append({"level": 2, "pass": bool(e2),
                      "evidence": [f"{p}  {l}" for p, l in e2]})

        # L3 主循环内逐帧驱动
        e3 = list(re.finditer(r"\b(?:ExecuteAdvancedLighting|_advancedLighting|PathTracerHook)\b", main_body))
        steps.append({"level": 3, "pass": bool(main) and bool(e3),
                      "evidence": [f"RenderScene 主循环: {x.group(0)}" for x in e3[:4]]})

        # L4 GPU command-list 级集成
        e4 = list(re.finditer(r"\b(?:PathTracerHook\??\.|pathTracer\??\.|_pathTracer\??\.)?Render\s*\(\s*cmd\b", main_body))
        steps.append({"level": 4, "pass": bool(main) and bool(e4),
                      "evidence": [f"RenderScene 主循环: {x.group(0)}" for x in e4[:4]]})

        # 层级是累积的：从 L0 起连续通过，遇到第一个 MISS 即停。
        # 否则「L1 被删但 L2 桥接还在」会被误算成 L2 仍达成。
        level = -1
        for s in steps:
            if not s["pass"]:
                break
            level = s["level"]
        out["pipelines"][name] = {
            "type": typ, "declFile": decl, "level": level,
            "levelName": LEVEL_NAMES[level] if level >= 0 else "none",
            "nextStep": (LEVEL_REQUIREMENT[level + 1] if level < 4
                         else "静态层级已满；真机画质/性能验收仍需 Windows + Vulkan"),
            "steps": steps,
        }
    return out


def write_doc(report):
    lines = [
        "# 主管线接线层级台账",
        "",
        "由 `scripts/pipeline_wiring_gate.py` 从源码静态判定，非人工宣称。",
        f"渲染主循环：`{report['renderLoop']}`；扫描范围：`{report['scanScope']}`。",
        "",
        "| 管线 | 类型 | 当前级别 | 下一级缺什么 |",
        "|---|---|---|---|",
    ]
    for name, p in report["pipelines"].items():
        lines.append(f"| {name} | `{p['type']}` | L{p['level']} {p['levelName']} | {p['nextStep']} |")
    lines += ["", "## 层级定义（判据）", ""]
    for i, n in enumerate(LEVEL_NAMES):
        lines.append(f"- **L{i} {n}**：{LEVEL_REQUIREMENT[i]}")
    lines += ["", "## 逐层证据", ""]
    for name, p in report["pipelines"].items():
        lines += [f"### {name} (`{p['declFile']}`)", ""]
        for s in p["steps"]:
            lines.append(f"- L{s['level']} {LEVEL_NAMES[s['level']]}: **{'PASS' if s['pass'] else 'MISS'}**")
            for e in s["evidence"]:
                lines.append(f"  - `{e}`")
        lines.append("")
    lines += [
        "## 口径",
        "",
        "L2 的 CPU 桥接层是**数组进、数组出**的算法链路，有 xUnit 回归覆盖，",
        "但不是 GPU 渲染管线的一部分；`PathTracerHook` 目前仅登记不自动调用。",
        "L3/L4 的达成必须由 `SceneRendererReal.RenderScene` 方法体内的真实调用证明，",
        "且 L4 还需真机出图与帧时间基线背书。本台账不把「有实现 / 有测试」",
        "等同于「接进了主管线」。",
        "",
    ]
    DOC.write_text("\n".join(lines), encoding="utf-8")


def main():
    ap = argparse.ArgumentParser(description="主管线接线层级门禁")
    ap.add_argument("--gate", action="store_true", help="叠加基线收敛门禁（级别只升不降）")
    ap.add_argument("--init-baseline", action="store_true", help="显式登记当前级别为基线")
    a = ap.parse_args()

    report = measure(cs_texts())
    REPORT.parent.mkdir(exist_ok=True)
    REPORT.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    write_doc(report)

    levels = {k: v["level"] for k, v in report["pipelines"].items()}
    print(f"渲染主循环: {report['renderLoop']}")
    for name, p in report["pipelines"].items():
        print(f"  {name:12} L{p['level']} {p['levelName']:<16} 下一级: {p['nextStep']}")
    print(f"报告: artifacts/pipeline_wiring.json / docs/PIPELINE_WIRING.md")

    if a.init_baseline:
        BASELINE.write_text(json.dumps({
            "formatVersion": 1, "kind": "yama-pipeline-wiring-baseline",
            "note": "接线级别只升不降；升级须显式 --init-baseline 并附云端 -warnaserror 与真机证据。",
            "levels": levels,
        }, ensure_ascii=False, indent=2), encoding="utf-8")
        print(f"基线已写入: {BASELINE.relative_to(ROOT).as_posix()}  {levels}")
        return 0

    if a.gate:
        if not BASELINE.is_file():
            print(f"[ERROR] 缺基线 {BASELINE.relative_to(ROOT).as_posix()}")
            return 1
        old = json.loads(BASELINE.read_text(encoding="utf-8"))["levels"]
        rc = 0
        for name, lv in levels.items():
            prev = old.get(name, -1)
            if lv < prev:
                print(f"[ERROR] {name} 接线级别回退: L{prev} → L{lv}")
                rc = 1
            elif lv > prev:
                print(f"[ERROR] {name} 接线级别上升 L{prev} → L{lv}，"
                      f"须显式 --init-baseline 登记并附云端/真机证据")
                rc = 1
        print(f"pipeline_wiring_gate: {'PASS' if rc == 0 else 'FAIL'} "
              f"(levels={levels}, report: artifacts/pipeline_wiring.json)")
        return rc
    return 0


if __name__ == "__main__":
    sys.exit(main())
