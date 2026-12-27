# GPU 真机验收证据（待填模板）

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
