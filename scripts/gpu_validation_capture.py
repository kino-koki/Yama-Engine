#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""L4 真机证据采集契约与严格校验（纯 Python，无需 .NET SDK / Windows / GPU）。

本脚本**不产出、也不伪造**任何 GPU 出图或帧时间数据。它只做三件事：

  1. `--schema`  打印证据 schema，供真机侧采集程序按字段填写；
  2. `--verify`  严格校验 `artifacts/gpu_validation.json` + `docs/GPU_VALIDATION.md`，
     拒绝占位值、空序列、文件不存在、哈希不符、无根因结论的"纸面证据"；
  3. `--self-test` 在临时目录造合法证据与 7 类坏证据，确认放行/拦截生效。

真机侧数据来源必须对接引擎真实 API，不能用合成数字替代：
  帧时间   `Vulkan/VulkanQueryPool.cs` 的 `FrameTimeTracker` / `GpuTimeRange.ComputeRanges`
           与 `Diagnostics/ProfilingSystem.cs` 的 `Profiler.EndFrame(frameMs)`
  GPU 显存 `Diagnostics/ProfilingSystem.cs` 的 `GpuMemoryUsedMb` / `TrackAllocation(..., isGpu)`
  崩溃根因 `Diagnostics/CrashReporter.cs` 的 `MinidumpWriter.WriteMinidump` /
           `CrashReport.ToJson`；0xC0000005 须附 minidump 与定位结论
  出图     编辑器视口/RenderDoc 捕获的 PNG（见 docs/PHASE1_GPU_VALIDATION_GUIDE.md §3）

L4 达成 = 主循环内有 GPU command-list 调用（由 pipeline_wiring_gate 判定）
        AND 证据 JSON 通过本脚本 --verify AND docs/GPU_VALIDATION.md 有实测内容。
"""
import argparse
import hashlib
import json
import math
import pathlib
import sys
import tempfile

ROOT = pathlib.Path(__file__).resolve().parents[1]
DEFAULT_EVIDENCE = ROOT / "artifacts" / "gpu_validation.json"
DOC = ROOT / "docs" / "GPU_VALIDATION.md"
TEMPLATE_DOC = ROOT / "docs" / "GPU_VALIDATION_TEMPLATE.md"

KIND = "yama-gpu-validation-evidence"
# docs/PHASE1_GPU_VALIDATION_GUIDE.md §3 的 5 项检查
CHECKLIST = ("no_validation_errors", "mesh_visible", "cascade_shadows",
             "postprocess", "particles_visible")
PLACEHOLDERS = {"", "tbd", "todo", "n/a", "na", "unknown", "placeholder",
                "待填", "待测", "placeholder.png", "0", "none"}

SCHEMA = {
    "formatVersion": 1,
    "kind": KIND,
    "engineVersion": "string（global.json 锁定的引擎版本）",
    "environment": {
        "gpuModel": "string（vulkaninfo 设备名）",
        "driverVersion": "string",
        "os": "string",
        "vulkanInfoDigest": "string（vulkaninfo 摘要的 SHA256 或路径）",
    },
    "frameSource": "string（实际使用的 IAdvancedLightingFrameSource 实现名）",
    "screenshot": {
        "path": "string（PNG 相对仓库根的路径）",
        "sha256": "string（PNG 实测 SHA256）",
        "width": "int > 0", "height": "int > 0",
        "captureMethod": "string（RenderDoc / 编辑器视口截图 / ...）",
    },
    "frameTimesMs": ["float > 0，至少 30 帧实测（FrameTimeTracker / Profiler.EndFrame）"],
    "gpuMemoryUsedMb": "float >= 0（ProfilingSystem.GpuMemoryUsedMb）",
    "crashRootCause": {
        "code": "string（如 0xC0000005；无崩溃则填 none 并说明）",
        "minidumpPath": "string（MinidumpWriter 输出；无则填 none）",
        "conclusion": "string（描述符/同步/PSO 等具体定位结论，不接受占位）",
    },
    "checklist": {k: "bool（PHASE1_GPU_VALIDATION_GUIDE.md §3 对应项）" for k in CHECKLIST},
    "notes": "string（可空，但不接受占位字符串）",
}

TEMPLATE_MD = """# GPU 真机验收证据（待填模板）

> **这是模板，不是证据。** `pipeline_wiring_gate.py` 的 L4 只认
> `artifacts/gpu_validation.json` 通过 `gpu_validation_capture.py --verify` 且本目录的
> `GPU_VALIDATION.md` 有实测内容；本文件不会被当作验收依据。

真机侧按 `docs/PHASE1_GPU_VALIDATION_GUIDE.md` 完成 P0 复现与 §3 出图检查后：

1. `python3 scripts/gpu_validation_capture.py --schema` 查看字段契约；
2. 从引擎真实 API 采集数据填入 `artifacts/gpu_validation.json`
   （帧时间来自 `FrameTimeTracker` / `Profiler.EndFrame(frameMs)`，
   显存来自 `ProfilingSystem.GpuMemoryUsedMb`，根因来自 `MinidumpWriter` / `CrashReport`）；
3. 把出图 PNG、检查项结论、环境摘要写进 `docs/GPU_VALIDATION.md`；
4. `python3 scripts/gpu_validation_capture.py --verify` 通过后才算 L4 证据成立；
   随后 `python3 scripts/pipeline_wiring_gate.py --init-baseline` 显式登记级别。

禁止用合成数组、占位值或纸面描述冒充实测；校验器会逐项拦截。
"""


def sha256_file(path, buf=1 << 20):
    h = hashlib.sha256()
    n = 0
    with path.open("rb") as f:
        while chunk := f.read(buf):
            h.update(chunk)
            n += len(chunk)
    return h.hexdigest(), n


def bad(v):
    return not isinstance(v, str) or v.strip().lower() in PLACEHOLDERS


def verify(evidence_path=DEFAULT_EVIDENCE, doc=DOC):
    """返回 (errors, info)；errors 为空即证据成立。"""
    e, info = [], []
    if not evidence_path.is_file():
        return [f"缺证据 JSON: {evidence_path.relative_to(ROOT).as_posix()}"], info
    try:
        d = json.loads(evidence_path.read_text(encoding="utf-8"))
    except Exception as ex:
        return [f"证据 JSON 非法: {ex}"], info

    def need(cond, msg):
        if not cond:
            e.append(msg)

    need(d.get("kind") == KIND and d.get("formatVersion") == 1, "kind/formatVersion 不符")
    need(not bad(d.get("engineVersion")), "engineVersion 为占位值")
    env = d.get("environment")
    need(isinstance(env, dict), "environment 缺失")
    if isinstance(env, dict):
        for k in ("gpuModel", "driverVersion", "os", "vulkanInfoDigest"):
            need(not bad(env.get(k)), f"environment.{k} 为占位值")
    need(not bad(d.get("frameSource")), "frameSource 为占位值（须是真实帧数据源实现）")

    shot = d.get("screenshot")
    need(isinstance(shot, dict), "screenshot 缺失")
    if isinstance(shot, dict):
        need(not bad(shot.get("path")), "screenshot.path 为占位值")
        need(not bad(shot.get("sha256")) and len(str(shot.get("sha256", ""))) == 64,
             "screenshot.sha256 应为实测 64 位十六进制")
        need(isinstance(shot.get("width"), int) and shot["width"] > 0, "screenshot.width 非法")
        need(isinstance(shot.get("height"), int) and shot["height"] > 0, "screenshot.height 非法")
        need(not bad(shot.get("captureMethod")), "screenshot.captureMethod 为占位值")
        p = shot.get("path")
        if isinstance(p, str) and p.strip().lower() not in PLACEHOLDERS:
            img = ROOT / p
            need(img.is_file(), f"出图文件不存在: {p}")
            if img.is_file():
                actual, size = sha256_file(img)
                need(actual == str(shot.get("sha256", "")).lower(), "出图 SHA256 与实测不符")
                need(size > 0, "出图文件为空")
                info.append(f"出图: {p} ({size} 字节, sha256={actual[:12]}…)")

    ft = d.get("frameTimesMs")
    need(isinstance(ft, list) and len(ft) >= 30, "frameTimesMs 应至少 30 帧实测")
    if isinstance(ft, list):
        valid = all(isinstance(x, (int, float)) and math.isfinite(x) and x > 0 for x in ft)
        need(valid, "frameTimesMs 含非正数或非有限值（合成/占位数据）")
        if valid and ft:
            info.append(f"帧时间: {len(ft)} 帧, min={min(ft):.3f}ms max={max(ft):.3f}ms "
                        f"avg={sum(ft) / len(ft):.3f}ms")
    mem = d.get("gpuMemoryUsedMb")
    need(isinstance(mem, (int, float)) and math.isfinite(mem) and mem >= 0,
         "gpuMemoryUsedMb 非法（须来自 ProfilingSystem 实测）")

    rc = d.get("crashRootCause")
    need(isinstance(rc, dict), "crashRootCause 缺失")
    if isinstance(rc, dict):
        need(not bad(rc.get("code")), "crashRootCause.code 为占位值")
        need(not bad(rc.get("minidumpPath")), "crashRootCause.minidumpPath 为占位值")
        concl = rc.get("conclusion")
        need(not bad(concl) and len(str(concl).strip()) >= 12,
             "crashRootCause.conclusion 须是具体定位结论，不接受占位/过短文本")
    cl = d.get("checklist")
    need(isinstance(cl, dict), "checklist 缺失")
    if isinstance(cl, dict):
        for k in CHECKLIST:
            need(isinstance(cl.get(k), bool), f"checklist.{k} 应为 bool")
    notes = d.get("notes", "")
    need(not bad(notes) if notes != "" else True, "notes 为占位值")

    # 文档必须存在且不是模板/占位文本
    if not doc.is_file():
        e.append(f"缺验收文档: {doc.relative_to(ROOT).as_posix()}")
    else:
        text = doc.read_text(encoding="utf-8")
        need(len(text.strip()) >= 200, "验收文档过短，疑似占位")
        need("待填模板" not in text and "这是模板" not in text,
             "验收文档仍是模板文本")
        need(any(k in text for k in ("帧时间", "frameTimesMs", "GPU", "Vulkan")),
             "验收文档缺实测/环境描述")

    return e, info


def self_test():
    """好证据放行 + 7 类坏证据拦截；全程在临时目录，不写仓库。"""
    import shutil
    passed = 0

    def case(name, mutate, should_pass):
        nonlocal passed
        with tempfile.TemporaryDirectory(prefix="yama-gpu-evidence-") as td:
            root = pathlib.Path(td)
            (root / "artifacts").mkdir(); (root / "docs").mkdir()
            img = root / "frame.png"; img.write_bytes(b"\x89PNG\r\n\x1a\n" + b"x" * 512)
            digest, _ = sha256_file(img)
            d = {
                "formatVersion": 1, "kind": KIND, "engineVersion": "1.0.0",
                "environment": {"gpuModel": "NVIDIA RTX 4070", "driverVersion": "551.23",
                                "os": "Windows 11 23H2", "vulkanInfoDigest": "a" * 64},
                "frameSource": "VulkanGBufferFrameSource",
                "screenshot": {"path": "frame.png", "sha256": digest,
                               "width": 1280, "height": 720, "captureMethod": "RenderDoc"},
                "frameTimesMs": [16.0 + (i % 5) * 0.1 for i in range(60)],
                "gpuMemoryUsedMb": 812.5,
                "crashRootCause": {"code": "0xC0000005", "minidumpPath": "dump.dmp",
                                   "conclusion": "描述符堆越界导致 CmdBindPipeline 后同步失败"},
                "checklist": {k: True for k in CHECKLIST}, "notes": "实测记录",
            }
            ep = root / "artifacts" / "gpu_validation.json"
            doc = root / "docs" / "GPU_VALIDATION.md"
            doc.write_text("## GPU 真机验收\n\nVulkan 设备 RTX 4070，帧时间序列见 artifacts/gpu_validation.json，" +
                           "出图经 RenderDoc 捕获，检查项全部通过；根因定位见 crashRootCause。" * 4,
                           encoding="utf-8")
            mutate(d, ep, doc, root)
            ep.write_text(json.dumps(d, ensure_ascii=False, indent=2), encoding="utf-8")
            # 校验器以 ROOT 为基准解析相对路径，临时目录需临时替换
            global ROOT
            old = ROOT; ROOT = root
            try:
                errs, _ = verify(ep, doc)
            finally:
                ROOT = old
            ok = (not errs) == should_pass
            if ok:
                passed += 1
            print(f"  [{'PASS' if ok else 'FAIL'}] {name}"
                  + ("" if ok else f"  errs={errs[:2]}"))
        return ok

    case("合法证据放行", lambda d, ep, doc, r: None, True)
    case("占位 gpuModel 拦截", lambda d, ep, doc, r: d["environment"].update(gpuModel="TBD"), False)
    case("帧序列过短拦截", lambda d, ep, doc, r: d.update(frameTimesMs=[16.0] * 5), False)
    case("合成负帧时间拦截", lambda d, ep, doc, r: d.update(frameTimesMs=[-1.0] * 40), False)
    case("出图哈希不符拦截", lambda d, ep, doc, r: d["screenshot"].update(sha256="0" * 64), False)
    case("出图文件缺失拦截", lambda d, ep, doc, r: d["screenshot"].update(path="missing.png"), False)
    case("根因结论占位拦截", lambda d, ep, doc, r: d["crashRootCause"].update(conclusion="待填"), False)
    case("文档仍是模板拦截", lambda d, ep, doc, r: doc.write_text("这是模板，待填模板。", encoding="utf-8"), False)
    total = 8
    print(f"gpu_validation_capture --self-test: {'PASS' if passed == total else 'FAIL'} ({passed}/{total} cases)")
    return 0 if passed == total else 1


def main():
    ap = argparse.ArgumentParser(description="L4 真机证据采集契约与严格校验")
    ap.add_argument("--schema", action="store_true", help="打印证据 schema")
    ap.add_argument("--verify", nargs="?", const=str(DEFAULT_EVIDENCE), metavar="PATH",
                    help="校验证据 JSON 与验收文档")
    ap.add_argument("--self-test", action="store_true", help="造好/坏证据验证放行与拦截")
    ap.add_argument("--write-template", action="store_true", help="写出待填模板文档（不是证据）")
    a = ap.parse_args()

    if a.schema:
        print(json.dumps(SCHEMA, ensure_ascii=False, indent=2))
        return 0
    if a.write_template:
        TEMPLATE_DOC.write_text(TEMPLATE_MD, encoding="utf-8")
        print(f"模板已写出: {TEMPLATE_DOC.relative_to(ROOT).as_posix()}（不会被当作 L4 证据）")
        return 0
    if a.self_test:
        return self_test()
    if a.verify is not None:
        errs, info = verify(pathlib.Path(a.verify), DOC)
        for i in info:
            print(f"  [info] {i}")
        for x in errs:
            print(f"  [ERROR] {x}")
        print(f"gpu_validation_capture: {'PASS' if not errs else 'FAIL'} ({len(errs)} errors)")
        return 1 if errs else 0
    ap.print_help()
    return 0


if __name__ == "__main__":
    sys.exit(main())
