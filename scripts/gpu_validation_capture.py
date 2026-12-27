#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""L4 真机证据采集契约、转写与严格校验（纯 Python，无需 .NET SDK / Windows / GPU）。

本脚本**不产出、也不伪造**任何 GPU 出图或帧时间数据。它做四件事：

  1. `--schema`  打印证据 schema，供真机侧采集程序按字段填写；
  2. `--collect` 把引擎**真实诊断产物**转写成 `artifacts/gpu_validation.json`，
     所有数值型测量值必须来自输入文件，命令行不接受任何测量数值；
  3. `--verify`  严格校验证据 JSON + `docs/GPU_VALIDATION.md`，拒绝占位值、
     空序列、文件不存在、哈希不符、无根因结论的"纸面证据"；
  4. `--self-test` 在临时目录造合法证据与多类坏证据，确认放行/拦截生效。

真机侧数据来源必须对接引擎真实 API，不能用合成数字替代：
  帧时间   `ProfilerReportData.GpuTimeHistory` / `FrameTimeHistory`
           （由 `Profiler.GPU.GetGpuTimeHistory()` / `CPU.GetFrameTimeHistory()` 填充；
            底层是 `VulkanQueryPool.FrameTimeTracker` / `GpuTimeRange.ComputeRanges`）
  GPU 显存 `ProfilerReportData.GPUCounters` 的 `TextureMemory` + `BufferMemory`
           （`GPUProfiler.SetCounter(GPUCounter, long)` 填充，单位字节）
  崩溃根因 `CrashReport.ToJson()` 产物 + `MinidumpWriter.WriteMinidump` 输出
  出图     编辑器视口/RenderDoc 捕获的 PNG（见 docs/PHASE1_GPU_VALIDATION_GUIDE.md §3）
  环境     `vulkaninfo` 输出文本（取其 SHA256 作为摘要，不解析臆测字段）

L4 达成 = 主循环内有 GPU command-list 调用（由 pipeline_wiring_gate 判定）
        AND 证据 JSON 通过本脚本 --verify AND docs/GPU_VALIDATION.md 有实测内容。
"""
import argparse
import hashlib
import json
import math
import pathlib
import re
import struct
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
    "frameTimesMs": ["float > 0，至少 30 帧实测（来自 ProfilerReportData.*TimeHistory）"],
    "frameTimesSource": "string（帧序列实际来自哪个真实产物字段）",
    "gpuMemoryUsedMb": "float >= 0（GPUCounters.TextureMemory + BufferMemory 字节换算）",
    "gpuMemorySource": "string（显存值的真实产物来源）",
    "crashRootCause": {
        "code": "string（如 0xC0000005；无崩溃则填 none 并说明）",
        "minidumpPath": "string（MinidumpWriter 输出；无则填 none）",
        "conclusion": "string（描述符/同步/PSO 等具体定位结论，不接受占位）",
    },
    "checklist": {k: "bool（PHASE1_GPU_VALIDATION_GUIDE.md §3 对应项）" for k in CHECKLIST},
    "notes": "string（可空，但不接受占位字符串）",
    "sources": {"profilerReport": "string", "crashReport": "string",
                "vulkanInfo": "string", "minidump": "string"},
}

TEMPLATE_MD = """# GPU 真机验收证据（待填模板）

> **这是模板，不是证据。** `pipeline_wiring_gate.py` 的 L4 只认
> `artifacts/gpu_validation.json` 通过 `gpu_validation_capture.py --verify` 且本目录的
> `GPU_VALIDATION.md` 有实测内容；本文件不会被当作验收依据。

真机侧按 `docs/PHASE1_GPU_VALIDATION_GUIDE.md` 完成 P0 复现与 §3 出图检查后：

1. `python3 scripts/gpu_validation_capture.py --schema` 查看字段契约。
2. 从引擎真实 API 导出产物（**不要用手工合成的数值**）：
   - `Profiler.SaveJSONReport(path)` → `ProfilerReportData` JSON，含
     `GpuTimeHistory` / `FrameTimeHistory`、`GPUCounters.TextureMemory` /
     `GPUCounters.BufferMemory`；
   - `CrashReport.ToJson()` / `MinidumpWriter.WriteMinidump` → 崩溃报告与 dump；
   - `vulkaninfo` 输出文本；编辑器视口或 RenderDoc 捕获的 PNG。
3. 先把环境摘要、§3 检查项结论、出图说明写进 `docs/GPU_VALIDATION.md`
   （`--collect` 内置的校验会要求这份文档已存在且有实测内容，不能是模板）。
4. 用 `--collect` 把上述产物**转写**成证据（脚本只搬运，不生成测量值）：
   ```bash
   python3 scripts/gpu_validation_capture.py --collect \\
     --profiler-report profiler-report.json \\
     --crash-report crash-report.json \\
     --vulkan-info vulkaninfo.txt \\
     --screenshot frame.png \\
     --gpu-model "..." --driver-version "..." --os "..." \\
     --engine-version "..." --frame-source "..." \\
     --crash-code "0xC0000005" --minidump "dump.dmp" \\
     --crash-conclusion "具体的描述符/同步/PSO 定位结论" \\
     --checklist no_validation_errors,mesh_visible,cascade_shadows,postprocess,particles_visible
   ```
   `--collect` 会立即调用 `--verify`；不通过不会留下可冒充证据的文件。
5. 再独立跑一次 `python3 scripts/gpu_validation_capture.py --verify` 确认；
   随后 `python3 scripts/pipeline_wiring_gate.py --init-baseline` 显式登记级别。

禁止用合成数组、占位值或纸面描述冒充实测；校验器会逐项拦截。
CI 只跑 `--self-test`，**不执行 `--collect`**（没有真机产物可采集）。
"""


def sha256_file(path, buf=1 << 20):
    h = hashlib.sha256()
    n = 0
    with path.open("rb") as f:
        while chunk := f.read(buf):
            h.update(chunk)
            n += len(chunk)
    return h.hexdigest(), n


def png_size(path):
    """从 PNG IHDR 读宽高（纯标准库，不依赖图像库）。"""
    with path.open("rb") as f:
        head = f.read(24)
    if len(head) < 24 or head[:8] != b"\x89PNG\r\n\x1a\n" or head[12:16] != b"IHDR":
        raise ValueError("不是合法 PNG（IHDR 缺失）")
    w, h = struct.unpack(">II", head[16:24])
    return w, h


def bad(v):
    return not isinstance(v, str) or v.strip().lower() in PLACEHOLDERS


def ok_or_none(v):
    """code/minidumpPath 允许显式的 'none'（无崩溃），其余仍须非占位。"""
    return isinstance(v, str) and (v.strip().lower() == "none" or not bad(v))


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
    # 转写溯源：--collect 产出的证据必须写明测量值的真实来源，手工填写也建议提供
    need(not bad(d.get("frameTimesSource")), "frameTimesSource 为占位值（测量值须可溯源）")
    need(not bad(d.get("gpuMemorySource")), "gpuMemorySource 为占位值（测量值须可溯源）")
    src = d.get("sources")
    need(isinstance(src, dict) and not bad(src.get("profilerReport")),
         "sources.profilerReport 缺失（帧时间/显存须来自引擎真实产物）")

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
        need(ok_or_none(rc.get("code")), "crashRootCause.code 为占位值")
        need(ok_or_none(rc.get("minidumpPath")), "crashRootCause.minidumpPath 为占位值")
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


# ────────────────────────────── --collect：真实产物转写 ──────────────────────────────

def _load_json(path, label):
    if not path.is_file():
        raise ValueError(f"{label} 产物不存在: {path}")
    try:
        return json.loads(path.read_text(encoding="utf-8-sig"))
    except Exception as ex:
        raise ValueError(f"{label} 产物不是合法 JSON: {path} ({ex})")


def _rel(path):
    """转成相对仓库根路径，供 verify 解析；越界则报错。"""
    try:
        return path.resolve().relative_to(ROOT.resolve()).as_posix()
    except ValueError:
        raise ValueError(f"文件不在仓库内，无法作为证据相对路径: {path}")


def _enum_key(d, name):
    """GPUCounters 序列化后键可能是 'TextureMemory' 或 '7'（数值枚举），两种都认。"""
    if not isinstance(d, dict):
        return None
    if name in d:
        return d[name]
    aliases = {"TextureMemory": ("10", 10), "BufferMemory": ("11", 11)}
    for k in aliases.get(name, ()):
        if k in d:
            return d[k]
    return None


def collect(a):
    """把引擎真实诊断产物转写成证据 JSON；只搬运实测值，不生成任何测量数值。"""
    prof = _load_json(pathlib.Path(a.profiler_report), "ProfilerReportData")
    # 帧时间序列：优先 GPU 帧时间（L4 要的是 GPU 出图基线），否则 CPU 帧时间
    ft, ft_src = None, None
    for key in ("GpuTimeHistory", "FrameTimeHistory"):
        v = prof.get(key)
        if isinstance(v, list) and v:
            ft, ft_src = v, f"ProfilerReportData.{key}"
            break
    if ft is None:
        raise ValueError("ProfilerReportData 缺 GpuTimeHistory / FrameTimeHistory 帧序列")
    if not all(isinstance(x, (int, float)) and math.isfinite(x) and x > 0 for x in ft):
        raise ValueError("帧序列含非正数或非有限值（产物异常或为合成数据）")

    counters = prof.get("GPUCounters")
    tex = _enum_key(counters, "TextureMemory")
    buf = _enum_key(counters, "BufferMemory")
    if not isinstance(tex, (int, float)) or not isinstance(buf, (int, float)) or tex < 0 or buf < 0:
        raise ValueError("GPUCounters 缺 TextureMemory / BufferMemory 实测字节数")
    mem_mb = round((tex + buf) / (1024.0 * 1024.0), 3)

    shot = pathlib.Path(a.screenshot)
    if not shot.is_file():
        raise ValueError(f"出图 PNG 不存在: {shot}")
    try:
        w, h = png_size(shot)
    except ValueError as ex:
        raise ValueError(f"出图 {shot}: {ex}")
    digest, size = sha256_file(shot)
    if size == 0:
        raise ValueError("出图文件为空")

    vi = pathlib.Path(a.vulkan_info)
    if not vi.is_file():
        raise ValueError(f"vulkaninfo 文本不存在: {vi}")
    vi_digest, vi_size = sha256_file(vi)
    if vi_size == 0:
        raise ValueError("vulkaninfo 文本为空")

    crash = _load_json(pathlib.Path(a.crash_report), "CrashReport")
    code = a.crash_code or str(crash.get("ExceptionType", ""))
    # 0xC0000005 这类原生崩溃在 CrashReport 里可能没有托管异常类型，故允许显式给 code
    if bad(code):
        raise ValueError("崩溃 code 缺失，请用 --crash-code 明确给出")
    conclusion = a.crash_conclusion
    if bad(conclusion) or len(conclusion.strip()) < 12:
        raise ValueError("--crash-conclusion 须是具体定位结论（≥12 字符，不接受占位）")

    md = pathlib.Path(a.minidump) if a.minidump else None
    if md is not None and not md.is_file():
        raise ValueError(f"minidump 不存在: {md}")

    passed = set(x.strip() for x in a.checklist.split(",") if x.strip())
    unknown = passed - set(CHECKLIST)
    if unknown:
        raise ValueError(f"--checklist 含未知项: {sorted(unknown)}")

    for k, v in (("--gpu-model", a.gpu_model), ("--driver-version", a.driver_version),
                 ("--os", a.os), ("--engine-version", a.engine_version),
                 ("--frame-source", a.frame_source), ("--capture-method", a.capture_method)):
        if bad(v):
            raise ValueError(f"{k} 为占位值或缺失")

    evidence = {
        "formatVersion": 1, "kind": KIND,
        "engineVersion": a.engine_version,
        "environment": {"gpuModel": a.gpu_model, "driverVersion": a.driver_version,
                        "os": a.os, "vulkanInfoDigest": vi_digest},
        "frameSource": a.frame_source,
        "screenshot": {"path": _rel(shot), "sha256": digest,
                       "width": w, "height": h, "captureMethod": a.capture_method},
        "frameTimesMs": [float(x) for x in ft],
        "frameTimesSource": ft_src,
        "gpuMemoryUsedMb": mem_mb,
        "gpuMemorySource": "ProfilerReportData.GPUCounters(TextureMemory+BufferMemory)/1048576",
        "crashRootCause": {"code": code,
                           "minidumpPath": _rel(md) if md else "none",
                           "conclusion": conclusion},
        "checklist": {k: (k in passed) for k in CHECKLIST},
        "notes": a.notes or "",
        "sources": {"profilerReport": _rel(pathlib.Path(a.profiler_report)),
                    "crashReport": _rel(pathlib.Path(a.crash_report)),
                    "vulkanInfo": _rel(vi),
                    "minidump": _rel(md) if md else "none"},
    }
    # 校验通过才落盘；不通过时先删除可能存在的旧证据，避免留下半成品冒充证据
    target = pathlib.Path(a.out) if a.out else DEFAULT_EVIDENCE
    tmp = target.with_suffix(".json.tmp")
    target.parent.mkdir(exist_ok=True)
    tmp.write_text(json.dumps(evidence, ensure_ascii=False, indent=2), encoding="utf-8")
    errs, info = verify(tmp, ROOT / "docs" / "GPU_VALIDATION.md")
    if errs:
        tmp.unlink(missing_ok=True)
        raise ValueError("转写结果未通过 --verify: " + "; ".join(errs))
    tmp.replace(target)
    return evidence, info, target


# ────────────────────────────── --self-test ──────────────────────────────

def self_test():
    """好证据放行 + 坏证据拦截 + --collect 转写能力验证；全程在临时目录。"""
    passed = 0
    total = 0

    def fixture(root):
        """造一套明确属于自测夹具的真机产物（不入库、不作为证据）。"""
        (root / "artifacts").mkdir(exist_ok=True)
        (root / "docs").mkdir(exist_ok=True)
        img = root / "frame.png"
        img.write_bytes(b"\x89PNG\r\n\x1a\n" + b"\x00\x00\x00\rIHDR" +
                        struct.pack(">II", 1280, 720) + b"\x08\x06\x00\x00\x00" +
                        b"x" * 512)
        vi = root / "vulkaninfo.txt"
        vi.write_text("deviceName = NVIDIA RTX 4070\ndriverVersion = 551.23\n", encoding="utf-8")
        crash = root / "crash-report.json"
        crash.write_text(json.dumps({"ExceptionType": "AccessViolationException",
                                    "StackTrace": "native frame 0xC0000005",
                                    "EngineVersion": "1.0.0"}), encoding="utf-8")
        dump = root / "dump.dmp"; dump.write_bytes(b"MINIDUMP" + b"d" * 256)
        prof = root / "profiler-report.json"
        prof.write_text(json.dumps({
            "GpuTimeHistory": [16.0 + (i % 5) * 0.1 for i in range(60)],
            "FrameTimeHistory": [16.2 + (i % 4) * 0.1 for i in range(60)],
            "GPUCounters": {"TextureMemory": 600 * 1024 * 1024,
                            "BufferMemory": 200 * 1024 * 1024},
            "AverageGpuMs": 16.2, "PeakGpuMs": 17.1,
        }, ensure_ascii=False, indent=2), encoding="utf-8")
        doc = root / "docs" / "GPU_VALIDATION.md"
        doc.write_text("## GPU 真机验收\n\nVulkan 设备 RTX 4070，帧时间序列见 "
                       "artifacts/gpu_validation.json，出图经 RenderDoc 捕获，检查项全部通过；"
                       "根因定位见 crashRootCause。" * 4, encoding="utf-8")
        return img, vi, crash, dump, prof, doc

    def args(root, f):
        img, vi, crash, dump, prof, doc = f
        return dict(profiler_report=str(prof), crash_report=str(crash),
                    vulkan_info=str(vi), screenshot=str(img),
                    gpu_model="NVIDIA RTX 4070", driver_version="551.23",
                    os="Windows 11 23H2", engine_version="1.0.0",
                    frame_source="VulkanGBufferFrameSource",
                    crash_code="0xC0000005", minidump=str(dump),
                    crash_conclusion="描述符堆越界导致 CmdBindPipeline 后同步失败",
                    capture_method="RenderDoc",
                    checklist=",".join(CHECKLIST), notes="实测记录",
                    out=str(root / "artifacts" / "gpu_validation.json"))

    def case(name, mutate, should_pass, collect_case=False):
        nonlocal passed, total
        total += 1
        with tempfile.TemporaryDirectory(prefix="yama-gpu-evidence-") as td:
            root = pathlib.Path(td)
            f = fixture(root)
            global ROOT
            old = ROOT
            ROOT = root
            try:
                if collect_case:
                    # --collect 路径：从夹具产物转写，再由 --verify 判定
                    ns = argparse.Namespace(**args(root, f))
                    mutate(ns, root, f)
                    try:
                        collect(ns)
                        ok = True
                        errs = []
                    except ValueError as ex:
                        ok = False
                        errs = [str(ex)]
                else:
                    # --verify 路径：直接构造证据 JSON（沿用原有 8 类反例）
                    img, vi, crash, dump, prof, doc = f
                    digest, _ = sha256_file(img)
                    d = {
                        "formatVersion": 1, "kind": KIND, "engineVersion": "1.0.0",
                        "environment": {"gpuModel": "NVIDIA RTX 4070", "driverVersion": "551.23",
                                        "os": "Windows 11 23H2", "vulkanInfoDigest": "a" * 64},
                        "frameSource": "VulkanGBufferFrameSource",
                        "screenshot": {"path": "frame.png", "sha256": digest,
                                       "width": 1280, "height": 720, "captureMethod": "RenderDoc"},
                        "frameTimesMs": [16.0 + (i % 5) * 0.1 for i in range(60)],
                        "frameTimesSource": "ProfilerReportData.GpuTimeHistory",
                        "gpuMemoryUsedMb": 800.0,
                        "gpuMemorySource": "ProfilerReportData.GPUCounters",
                        "crashRootCause": {"code": "0xC0000005", "minidumpPath": "dump.dmp",
                                           "conclusion": "描述符堆越界导致 CmdBindPipeline 后同步失败"},
                        "checklist": {k: True for k in CHECKLIST}, "notes": "实测记录",
                        "sources": {"profilerReport": "profiler-report.json",
                                    "crashReport": "crash-report.json",
                                    "vulkanInfo": "vulkaninfo.txt", "minidump": "dump.dmp"},
                    }
                    ep = root / "artifacts" / "gpu_validation.json"
                    mutate(d, ep, doc, root)
                    ep.write_text(json.dumps(d, ensure_ascii=False, indent=2), encoding="utf-8")
                    errs, _ = verify(ep, doc)
                    ok = not errs
                good = ok == should_pass
                if good:
                    passed += 1
                print(f"  [{'PASS' if good else 'FAIL'}] {name}"
                      + ("" if good else f"  errs={errs[:2]}"))
            finally:
                ROOT = old
        return good

    # ── 原有 --verify 反例（8 例）──
    case("合法证据放行", lambda d, ep, doc, r: None, True)
    case("占位 gpuModel 拦截", lambda d, ep, doc, r: d["environment"].update(gpuModel="TBD"), False)
    case("帧序列过短拦截", lambda d, ep, doc, r: d.update(frameTimesMs=[16.0] * 5), False)
    case("合成负帧时间拦截", lambda d, ep, doc, r: d.update(frameTimesMs=[-1.0] * 40), False)
    case("出图哈希不符拦截", lambda d, ep, doc, r: d["screenshot"].update(sha256="0" * 64), False)
    case("出图文件缺失拦截", lambda d, ep, doc, r: d["screenshot"].update(path="missing.png"), False)
    case("根因结论占位拦截", lambda d, ep, doc, r: d["crashRootCause"].update(conclusion="待填"), False)
    case("文档仍是模板拦截", lambda d, ep, doc, r: doc.write_text("这是模板，待填模板。", encoding="utf-8"), False)
    case("缺转写溯源拦截", lambda d, ep, doc, r: d.pop("sources"), False)
    case("缺 frameTimesSource 拦截", lambda d, ep, doc, r: d.pop("frameTimesSource"), False)
    case("none 表示无崩溃时放行",
         lambda d, ep, doc, r: d["crashRootCause"].update(
             code="none", minidumpPath="none", conclusion="本次真机未复现崩溃，防御补丁生效"), True)
    case("none 但结论占位仍拦截",
         lambda d, ep, doc, r: d["crashRootCause"].update(
             code="none", minidumpPath="none", conclusion="待测"), False)

    # ── --collect 转写能力（6 例，全部在临时目录，CI 不采集真机数据）──
    def mutate_profiler_field(ns, root, f, key, value):
        p = pathlib.Path(ns.profiler_report)
        d = json.loads(p.read_text()); d[key] = value
        p.write_text(json.dumps(d), encoding="utf-8")

    case("collect 合法产物转写放行", lambda ns, r, f: None, True, collect_case=True)
    def drop_frame_histories(ns, root, f):
        p = pathlib.Path(ns.profiler_report)
        d = json.loads(p.read_text())
        d.pop("GpuTimeHistory", None); d.pop("FrameTimeHistory", None)
        p.write_text(json.dumps(d), encoding="utf-8")

    case("collect 缺帧序列拦截", drop_frame_histories, False, collect_case=True)
    case("collect 帧序列过短拦截",
         lambda ns, r, f: mutate_profiler_field(ns, r, f, "GpuTimeHistory", [16.0] * 3),
         False, collect_case=True)
    case("collect 显存字段缺失拦截",
         lambda ns, r, f: mutate_profiler_field(ns, r, f, "GPUCounters", {}),
         False, collect_case=True)
    case("collect 占位结论拦截",
         lambda ns, r, f: setattr(ns, "crash_conclusion", "待填"),
         False, collect_case=True)
    case("collect 出图缺失拦截",
         lambda ns, r, f: setattr(ns, "screenshot", str(r / "missing.png")),
         False, collect_case=True)

    print(f"gpu_validation_capture --self-test: {'PASS' if passed == total else 'FAIL'} "
          f"({passed}/{total} cases)")
    return 0 if passed == total else 1


def main():
    ap = argparse.ArgumentParser(description="L4 真机证据采集契约、转写与严格校验")
    ap.add_argument("--schema", action="store_true", help="打印证据 schema")
    ap.add_argument("--verify", nargs="?", const=str(DEFAULT_EVIDENCE), metavar="PATH",
                    help="校验证据 JSON 与验收文档")
    ap.add_argument("--collect", action="store_true", help="从引擎真实产物转写成证据 JSON")
    ap.add_argument("--self-test", action="store_true", help="造好/坏证据验证放行与拦截")
    ap.add_argument("--write-template", action="store_true", help="写出待填模板文档（不是证据）")

    # --collect 参数：只接受文件/元数据，不接受任何测量数值
    ap.add_argument("--profiler-report", help="Profiler.SaveJSONReport 产物")
    ap.add_argument("--crash-report", help="CrashReport.ToJson 产物")
    ap.add_argument("--vulkan-info", help="vulkaninfo 输出文本")
    ap.add_argument("--screenshot", help="出图 PNG")
    ap.add_argument("--minidump", help="MinidumpWriter 输出")
    ap.add_argument("--gpu-model"), ap.add_argument("--driver-version"), ap.add_argument("--os")
    ap.add_argument("--engine-version"), ap.add_argument("--frame-source")
    ap.add_argument("--crash-code"), ap.add_argument("--crash-conclusion")
    ap.add_argument("--capture-method", default="RenderDoc")
    ap.add_argument("--checklist", default="")
    ap.add_argument("--notes", default="")
    ap.add_argument("--out", help="证据输出路径（默认 artifacts/gpu_validation.json）")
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
    if a.collect:
        required = ("profiler_report", "crash_report", "vulkan_info", "screenshot",
                    "gpu_model", "driver_version", "os", "engine_version",
                    "frame_source", "crash_conclusion")
        miss = [k for k in required if not getattr(a, k)]
        if miss:
            print("[ERROR] --collect 缺参数: " + ", ".join("--" + k.replace("_", "-") for k in miss))
            return 1
        try:
            _, info, target = collect(a)
        except ValueError as ex:
            print(f"[ERROR] collect: {ex}")
            return 1
        for i in info:
            print(f"  [info] {i}")
        print(f"gpu_validation_capture --collect: PASS → {target.relative_to(ROOT).as_posix()}")
        return 0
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
