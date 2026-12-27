# GPU 真机验收证据（待填模板）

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
   python3 scripts/gpu_validation_capture.py --collect \
     --profiler-report profiler-report.json \
     --crash-report crash-report.json \
     --vulkan-info vulkaninfo.txt \
     --screenshot frame.png \
     --gpu-model "..." --driver-version "..." --os "..." \
     --engine-version "..." --frame-source "..." \
     --crash-code "0xC0000005" --minidump "dump.dmp" \
     --crash-conclusion "具体的描述符/同步/PSO 定位结论" \
     --checklist no_validation_errors,mesh_visible,cascade_shadows,postprocess,particles_visible
   ```
   `--collect` 会立即调用 `--verify`；不通过不会留下可冒充证据的文件。
5. 再独立跑一次 `python3 scripts/gpu_validation_capture.py --verify` 确认；
   随后 `python3 scripts/pipeline_wiring_gate.py --init-baseline` 显式登记级别。

禁止用合成数组、占位值或纸面描述冒充实测；校验器会逐项拦截。
CI 只跑 `--self-test`，**不执行 `--collect`**（没有真机产物可采集）。
