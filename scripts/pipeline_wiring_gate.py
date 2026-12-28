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
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import csharp_lex  # noqa: E402  与 cli_contract_gate 共用 C# 词法屏蔽，避免口径漂移
import gpu_validation_capture as gvc  # noqa: E402  复用同一套 L4 证据校验，避免两份规则漂移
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
    "L3: SceneRendererReal.RenderScene 主循环内存在逐帧驱动调用点（DriveAdvancedLighting / ExecuteAdvancedLighting）",
    "L4: GPU command-list 级集成 + docs/GPU_VALIDATION.md 的真机出图与帧时间基线",
]

# 每条管线的 L3 判据不同：ReSTIR/SVGF 由共享驱动层逐帧执行，
# PathTracer 需要主循环内出现挂点调用或 Render(cmd, ...) 才算进入渲染循环，
# 不能因为「共享驱动层存在」就把它一起判成 L3（避免虚假升级）。
PIPELINES = {
    "ReSTIR": {
        "decl_file": "YamaEngine/Rendering/ReSTIRDirectIllumination.cs",
        "type": "ReSTIRPipeline",
        "bridge_call": r"_restir\.(?:Execute|Resize|FrameIndex)",
        "exposed": "EnableAdvancedLighting",
        "loop_pattern": r"\b(?:DriveAdvancedLighting|_advancedLightingDriver|ExecuteAdvancedLighting)\b",
    },
    "SVGF": {
        "decl_file": "YamaEngine/Rendering/SVGFDenoiser.cs",
        "type": "SVGFPipeline",
        "bridge_call": r"_svgf\.(?:Denoise|Reset)",
        "exposed": "ExecuteAdvancedLighting",
        "loop_pattern": r"\b(?:DriveAdvancedLighting|_advancedLightingDriver|ExecuteAdvancedLighting)\b",
    },
    "PathTracer": {
        "decl_file": "YamaEngine/Rendering/PathTracer.cs",
        "type": "PathTracer",
        "bridge_call": r"PathTracerHook",
        "exposed": "PathTracerHook",
        "loop_pattern": r"\b(?:PathTracerHook|_pathTracer|PathTracer\.Render)\b",
        # 主循环内仅「读取挂点」不算接线，必须出现真实的 hook.Render(...) 调用
        "loop_extra": r"\b(?:ptHook|hook|_pathTracer|PathTracerHook)\s*[!?]*\.\s*Render\s*\(",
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
    """按花括号配对提取方法体；返回 (起始行, 结束行, 方法体文本) 或 None。

    在 csharp_lex.code_only 后的 clean 文本上做签名匹配与花括号配对，避免注释里的
    `}` / 假签名干扰；返回原文切片（含注释），由 code_only 负责屏蔽。
    """
    clean = csharp_lex.code_only(text)
    m = re.search(signature_regex, clean, re.M)
    if not m:
        return None
    open_pos = clean.find("{", m.end())
    if open_pos < 0:
        return None
    depth, i = 0, open_pos
    while i < len(clean):
        c = clean[i]
        if c == "{":
            depth += 1
        elif c == "}":
            depth -= 1
            if depth == 0:
                return line_of(text, m.start()), line_of(text, i), text[open_pos:i + 1]
        i += 1
    return line_of(text, m.start()), line_of(text, len(text)), text[open_pos:]


def code_only(text):
    """屏蔽注释与字符串字面量，只留可判定的代码（等长空格，位置不变）。"""
    return csharp_lex.code_only(text)


def evidence(texts, pattern, limit=4):
    """返回 [(文件:行, 行文本)]，按文件排序；在 clean 文本上匹配以排除注释/字符串。"""
    rx = re.compile(pattern)
    hits = []
    for rel, t in sorted(texts.items()):
        clean = csharp_lex.code_only(t)
        for m in rx.finditer(clean):
            line = t[t.rfind("\n", 0, m.start()) + 1:t.find("\n", m.end())].strip()
            hits.append((f"{rel}:{line_of(t, m.start())}", line[:140]))
            if len(hits) >= limit:
                return hits
    return hits


def measure(texts):
    # PR #199 把判据统一到 csharp_lex 后，`measure()` 里仍散落着对原始文本的
    # `in t` / `re.search(..., d)` 判定。反例复现过：把所有 C# 内容换成纯注释，
    # 4 个能力标记仍全 True、三条管线 L0 仍全 PASS —— 注释冒充声明/接口/实现。
    # 这里只对**判定**用纯代码视图；renderer/bridge 与 evidence() 仍收原始文本
    # （后者内部自行 clean 匹配、回切原文取行文本，保证报告文案不失真）。
    clean = {rel: csharp_lex.code_only(t) for rel, t in texts.items()}
    renderer = texts.get(RENDERER.relative_to(ROOT).as_posix(), "")
    bridge = texts.get(BRIDGE.relative_to(ROOT).as_posix(), "")
    main = method_body(renderer, r"public\s+void\s+RenderScene\s*\([^)]*outputRTV[^)]*\)")
    main_body = code_only(main[2]) if main else ""
    main_span = f"SceneRendererReal.cs:{main[0]}-{main[1]}" if main else "未找到"

    # 是否存在生产侧（非测试）帧数据源实现：这是 L3 调用点能否真正产出帧的前提。
    driver_file = "YamaEngine/Rendering/AdvancedLightingFrameSource.cs"
    driver_text = clean.get(driver_file, "")
    prod_source = any(
        rel.startswith("YamaEngine/") and ": IAdvancedLightingFrameSource" in t
        for rel, t in clean.items())

    hook_text = clean.get("YamaEngine/Rendering/IPathTracerRenderHook.cs", "")
    hook_iface = "interface IPathTracerRenderHook" in hook_text
    real_tracer_implements = any(
        rel == "YamaEngine/Rendering/PathTracer.cs" and ": IDisposable, IPathTracerRenderHook" in t
        for rel, t in clean.items())

    # L4 证据：文件存在不够，必须经 gpu_validation_capture --verify 严格校验，
    # 防止「随便建个空 docs/GPU_VALIDATION.md 就虚假升 L4」。
    doc_exists = gvc.DOC.is_file()
    gpu_errors = gvc.verify(gvc.DEFAULT_EVIDENCE, gvc.DOC)[0] if doc_exists else [
        "缺 docs/GPU_VALIDATION.md（真机出图 + 帧时间基线）"]

    out = {"formatVersion": 1, "kind": "yama-pipeline-wiring",
           "renderLoop": main_span, "scanScope": "YamaEngine + YamaEngine.Tests",
           "levelNames": LEVEL_NAMES,
           "frameSourceInterface": "IAdvancedLightingFrameSource" in driver_text,
           "productionFrameSource": prod_source,
           "pathTracerHookInterface": hook_iface,
           "realTracerImplementsHook": real_tracer_implements,
           "gpuValidationDoc": doc_exists,
           "gpuEvidenceVerified": doc_exists and not gpu_errors,
           "gpuEvidenceErrors": gpu_errors[:6],
           "pipelines": {}}
    for name, cfg in PIPELINES.items():
        typ, decl = cfg["type"], cfg["decl_file"]
        steps = []

        # L0 声明（纯代码视图，注释里的假 class 不得冒充）
        d = clean.get(decl, "")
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

        # L3 主循环内逐帧驱动调用点（按管线精确判定，不含共享驱动层的连带升级）
        e3 = list(re.finditer(cfg["loop_pattern"], main_body))
        ev3 = [f"RenderScene 主循环: {x.group(0)}" for x in e3[:4]]
        extra_ok = True
        if "loop_extra" in cfg:
            ex = list(re.finditer(cfg["loop_extra"], main_body))
            extra_ok = bool(ex)
            ev3 += [f"RenderScene 主循环: {x.group(0)}" for x in ex[:3]]
        if e3 and driver_text and "loop_extra" not in cfg:
            ev3.append("驱动层: AdvancedLightingFrameSource.cs 的 Drive() 调用 _bridge.Execute")
        steps.append({"level": 3, "pass": bool(main) and bool(e3) and extra_ok, "evidence": ev3})

        # L4 GPU command-list 级集成 + 真机出图/帧时间基线文档
        e4 = list(re.finditer(r"\b(?:PathTracerHook\??\.|pathTracer\??\.|_pathTracer\??\.)?Render\s*\(\s*cmd\b", main_body))
        ev4 = [f"RenderScene 主循环: {x.group(0)}" for x in e4[:4]]
        if out["gpuEvidenceVerified"]:
            ev4.append("L4 证据: gpu_validation_capture --verify PASS")
        else:
            ev4 += [f"L4 证据未成立: {x}" for x in out["gpuEvidenceErrors"]]
        steps.append({"level": 4, "pass": bool(main) and bool(e4) and out["gpuEvidenceVerified"],
                      "evidence": ev4})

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
        f"- 帧数据源接口 `IAdvancedLightingFrameSource` 已登记：**{report['frameSourceInterface']}**；"
        f"生产侧（非测试）实现存在：**{report['productionFrameSource']}**；"
        f"`IPathTracerRenderHook` 挂点接口已解耦：**{report['pathTracerHookInterface']}**"
        f"（真实 PathTracer 实现：**{report['realTracerImplementsHook']}**）；"
        f"`docs/GPU_VALIDATION.md` 存在：**{report['gpuValidationDoc']}**；"
        f"经 `gpu_validation_capture --verify` 严格校验通过：**{report['gpuEvidenceVerified']}**。",
        "- **L3 达成不等于默认路径会产出高级光照帧或出图**：ReSTIR/SVGF 的调用点"
        "需 `SetAdvancedLightingFrameSource` 显式登记数据源（当前无生产侧实现，"
        "需要真机 G-Buffer 回读）；PathTracer 的 2c 挂点需显式登记 `PathTracerHook`。"
        "两者默认均为 null，对应分支是显式 no-op。",
        "引擎不伪造 G-Buffer / 光源快照，也不会用合成数组冒充一帧渲染结果。"
        "挂点解耦成接口后，主循环调用路径可用 `FakePathTracerHook` 在纯 CPU 套件中回归，"
        "但**这不等于 GPU 出图已验证**。",
        "- L2 的 CPU 桥接层是**数组进、数组出**的算法链路，有 xUnit 回归覆盖，",
        "但不是 GPU 渲染管线的一部分；ReSTIR/SVGF 经驱动层执行，PathTracer 经主循环",
        "2c 挂点以真实 `cmd` / 相机矩阵 / `dt` 调用，三者都需外部显式登记才生效。",
        "- L3/L4 的达成必须由 `SceneRendererReal.RenderScene` 方法体内的真实调用证明"
        "（门禁会剔除注释，防止注释掉的代码冒充接线）；L4 还需真机出图与帧时间基线背书。"
        "本台账不把「有实现 / 有测试」等同于「接进了主管线」。",
        "- **L4 证据不是「文件存在」就算数**：`artifacts/gpu_validation.json` 必须经"
        " `scripts/gpu_validation_capture.py --verify` 逐项校验（环境/出图 SHA256/≥30 帧"
        "实测序列/显存/崩溃根因/检查项），`docs/GPU_VALIDATION.md` 不得是模板或占位文本。"
        "待填模板在 `docs/GPU_VALIDATION_TEMPLATE.md`，不会被当作验收依据。",
        "",
    ]
    DOC.write_text("\n".join(lines), encoding="utf-8")


def self_test():
    """词法级接线判据回归：用构造片段验证放行与拦截，不读仓库文件。"""
    import re as _re
    hook = _re.compile(r"\b(?:ptHook|hook|_pathTracer|PathTracerHook)\s*[!?]*\.\s*Render\s*\(")
    cases = []

    def case(name, text, want):
        got = bool(hook.search(code_only(text)))
        cases.append(got == want)
        print(f"  [{'PASS' if got == want else 'FAIL'}] {name} (判为接线={got}, 期望={want})")

    case("真实调用 → 接线", "            hook.Render(cmd, view, proj, dt);\n", True)
    case("// 行注释掉 → 不接线", "            // hook.Render(cmd, view, proj, dt);\n", False)
    case("/* */ 行内块注释 → 不接线", "            /* hook.Render(cmd, view, proj, dt); */\n", False)
    case("逐行 * 风格块注释 → 不接线",
         "            /*\n             * hook.Render(cmd, view, proj, dt);\n             */\n", False)
    case("跨行块注释含调用 → 不接线",
         "            /* begin\n               hook.Render(cmd, view, proj, dt);\n               end */\n", False)
    case("字符串里的假调用 → 不接线",
         '            var s = "hook.Render(cmd);";\n', False)
    case("字符串里的 // 不误截后续真实调用 → 接线",
         '            var s = "http://x"; hook.Render(cmd, view, proj, dt);\n', True)
    case("逐字字符串里的假调用 → 不接线",
         '            var s = @"hook.Render(cmd);";\n', False)
    case("逐字字符串里的 // 不误截 → 接线",
         '            var s = @"http://x"; hook.Render(cmd);\n', True)
    case("字符字面量里的引号不破坏后续 → 接线",
         "            var q = '/'; hook.Render(cmd);\n", True)

    # method_body：注释里的 } 不得提前闭合配对
    src = ("public void RenderScene(RHICommandList cmd, object outputRTV)\n"
           "{\n    /* } 注释里的右括号 */\n    hook.Render(cmd);\n}\n")
    mb = method_body(src, r"public\s+void\s+RenderScene\s*\([^)]*outputRTV[^)]*\)")
    ok = mb is not None and bool(hook.search(code_only(mb[2])))
    cases.append(ok)
    print(f"  [{'PASS' if ok else 'FAIL'}] method_body 不被注释里的 }} 截断")

    # evidence：注释/字符串里的假证据不得入选
    ev = evidence({"a.cs": "// hook.Render(cmd);\nvar s = \"hook.Render(cmd);\";\n"},
                  r"hook\.Render\s*\(")
    ok = not ev
    cases.append(ok)
    print(f"  [{'PASS' if ok else 'FAIL'}] evidence 排除注释/字符串里的假证据 ({len(ev)} 条)")

    # measure 级反例：PR #199 把判据统一到 csharp_lex 后，measure() 里散落的
    # `in t` / `re.search(..., d)` 仍能被纯注释冒充。构造 texts 直接调 measure，
    # 不依赖仓库源码（gvc.DOC 只读存在性，不影响下列字段）。
    def measure_case(name, texts, want_marks, want_l0):
        r = measure(texts)
        marks = {k: r[k] for k in ("frameSourceInterface", "productionFrameSource",
                                   "pathTracerHookInterface", "realTracerImplementsHook")}
        l0 = [v["steps"][0]["pass"] for v in r["pipelines"].values()]
        ok = marks == want_marks and l0 == want_l0
        cases.append(ok)
        print(f"  [{'PASS' if ok else 'FAIL'}] {name} (marks={marks}, L0={l0})")

    comment_only = {
        "YamaEngine/Rendering/ReSTIRDirectIllumination.cs": "// class ReSTIRPipeline\n",
        "YamaEngine/Rendering/SVGFDenoiser.cs": "// class SVGFPipeline\n",
        "YamaEngine/Rendering/PathTracer.cs":
            "// : IDisposable, IPathTracerRenderHook\n// class PathTracer\n",
        "YamaEngine/Rendering/IPathTracerRenderHook.cs":
            "// interface IPathTracerRenderHook\n",
        "YamaEngine/Rendering/AdvancedLightingFrameSource.cs":
            "// IAdvancedLightingFrameSource\n// : IAdvancedLightingFrameSource\n",
        "YamaEngine/Rendering/SceneRendererReal.cs": "",
    }
    measure_case("纯注释 texts → 4 标记全 False / L0 全 False", comment_only,
                 {"frameSourceInterface": False, "productionFrameSource": False,
                  "pathTracerHookInterface": False, "realTracerImplementsHook": False},
                 [False, False, False])

    real_code = {
        "YamaEngine/Rendering/ReSTIRDirectIllumination.cs": "public class ReSTIRPipeline { }\n",
        "YamaEngine/Rendering/SVGFDenoiser.cs": "public class SVGFPipeline { }\n",
        "YamaEngine/Rendering/PathTracer.cs":
            "public class PathTracer : IDisposable, IPathTracerRenderHook { }\n",
        "YamaEngine/Rendering/IPathTracerRenderHook.cs":
            "public interface IPathTracerRenderHook { }\n",
        "YamaEngine/Rendering/AdvancedLightingFrameSource.cs":
            "public interface IAdvancedLightingFrameSource { }\n",
        "YamaEngine/Rendering/GpuFrameSource.cs":
            "public class GpuFrameSource : IAdvancedLightingFrameSource { }\n",
        "YamaEngine/Rendering/SceneRendererReal.cs": "",
    }
    measure_case("真实代码 texts → 标记与 L0 按实放行（防假回退）", real_code,
                 {"frameSourceInterface": True, "productionFrameSource": True,
                  "pathTracerHookInterface": True, "realTracerImplementsHook": True},
                 [True, True, True])

    good, total = sum(cases), len(cases)
    print(f"pipeline_wiring_gate --self-test: {'PASS' if good == total else 'FAIL'} ({good}/{total} cases)")
    return 0 if good == total else 1


def main():
    ap = argparse.ArgumentParser(description="主管线接线层级门禁")
    ap.add_argument("--gate", action="store_true", help="叠加基线收敛门禁（级别只升不降）")
    ap.add_argument("--init-baseline", action="store_true", help="显式登记当前级别为基线")
    ap.add_argument("--self-test", action="store_true", help="词法级接线判据 + measure 反例回归（14 例）")
    a = ap.parse_args()

    if a.self_test:
        return self_test()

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
