# 主管线接线层级台账

由 `scripts/pipeline_wiring_gate.py` 从源码静态判定，非人工宣称。
渲染主循环：`SceneRendererReal.cs:1060-1232`；扫描范围：`YamaEngine + YamaEngine.Tests`。

| 管线 | 类型 | 当前级别 | 下一级缺什么 |
|---|---|---|---|
| ReSTIR | `ReSTIRPipeline` | L3 in_render_loop | L4: GPU command-list 级集成 + docs/GPU_VALIDATION.md 的真机出图与帧时间基线 |
| SVGF | `SVGFPipeline` | L3 in_render_loop | L4: GPU command-list 级集成 + docs/GPU_VALIDATION.md 的真机出图与帧时间基线 |
| PathTracer | `PathTracer` | L3 in_render_loop | L4: GPU command-list 级集成 + docs/GPU_VALIDATION.md 的真机出图与帧时间基线 |

## 层级定义（判据）

- **L0 implemented**：L0: 实现文件中能反查到类型声明 `class X`
- **L1 instantiated**：L1: 实现之外有真实实例化 `new X(`，不只是类型声明
- **L2 bridged**：L2: AdvancedLightingBridge / SceneRendererReal 暴露显式调用入口或挂点
- **L3 in_render_loop**：L3: SceneRendererReal.RenderScene 主循环内存在逐帧驱动调用点（DriveAdvancedLighting / ExecuteAdvancedLighting）
- **L4 gpu_integrated**：L4: GPU command-list 级集成 + docs/GPU_VALIDATION.md 的真机出图与帧时间基线

## 逐层证据

### ReSTIR (`YamaEngine/Rendering/ReSTIRDirectIllumination.cs`)

- L0 implemented: **PASS**
  - `YamaEngine/Rendering/ReSTIRDirectIllumination.cs:683  class ReSTIRPipeline`
- L1 instantiated: **PASS**
  - `YamaEngine/Rendering/AdvancedLightingBridge.cs:96  _restir = new ReSTIRPipeline(restirConfig ?? new ReSTIRConfig());`
- L2 bridged: **PASS**
  - `YamaEngine/Rendering/AdvancedLightingBridge.cs:89  public int RestirFrameIndex => _restir.FrameIndex;`
  - `YamaEngine/Rendering/AdvancedLightingBridge.cs:100  if (_width > 0 && _height > 0) _restir.Resize(_width, _height);`
  - `YamaEngine/Rendering/AdvancedLightingBridge.cs:112  _restir.Resize(_width, _height);`
  - `YamaEngine/Rendering/AdvancedLightingBridge.cs:118  _restir.Execute(input.Lights, input.Lights.Length,`
  - `YamaEngine/Rendering/AdvancedLightingBridge.cs:133  RestirFrameIndex = _restir.FrameIndex,`
  - `YamaEngine/Rendering/AdvancedLightingBridge.cs:146  " restirFrame=" + _restir.FrameIndex.ToString(CultureInfo.InvariantCulture) +`
- L3 in_render_loop: **PASS**
  - `RenderScene 主循环: DriveAdvancedLighting`
  - `驱动层: AdvancedLightingFrameSource.cs 的 Drive() 调用 _bridge.Execute`
- L4 gpu_integrated: **MISS**
  - `RenderScene 主循环: Render(cmd`
  - `L4 证据未成立: 缺 docs/GPU_VALIDATION.md（真机出图 + 帧时间基线）`

### SVGF (`YamaEngine/Rendering/SVGFDenoiser.cs`)

- L0 implemented: **PASS**
  - `YamaEngine/Rendering/SVGFDenoiser.cs:612  class SVGFPipeline`
- L1 instantiated: **PASS**
  - `YamaEngine/Rendering/AdvancedLightingBridge.cs:97  _svgf = new SVGFPipeline(svgfConfig ?? new SVGFConfig());`
- L2 bridged: **PASS**
  - `YamaEngine/Rendering/AdvancedLightingBridge.cs:113  _svgf.Reset();`
  - `YamaEngine/Rendering/AdvancedLightingBridge.cs:122  Vector3[] denoised = _svgf.Denoise(noisy, input.Depth, input.Normals,`
  - `YamaEngine/Rendering/AdvancedLightingBridge.cs:139  public void Reset() => _svgf.Reset();`
  - `YamaEngine/Rendering/SceneRendererReal.cs:290  public AdvancedLightingResult? ExecuteAdvancedLighting(AdvancedLightingFrameInput input)`
- L3 in_render_loop: **PASS**
  - `RenderScene 主循环: DriveAdvancedLighting`
  - `驱动层: AdvancedLightingFrameSource.cs 的 Drive() 调用 _bridge.Execute`
- L4 gpu_integrated: **MISS**
  - `RenderScene 主循环: Render(cmd`
  - `L4 证据未成立: 缺 docs/GPU_VALIDATION.md（真机出图 + 帧时间基线）`

### PathTracer (`YamaEngine/Rendering/PathTracer.cs`)

- L0 implemented: **PASS**
  - `YamaEngine/Rendering/PathTracer.cs:489  class PathTracer`
- L1 instantiated: **PASS**
  - `YamaEngine/Core/EngineRuntimeModules.cs:342  PathTracer = new PathTracer(device);`
  - `YamaEngine/Rendering/ForwardRenderer.cs:286  _pathTracer = new PathTracer(_device);`
- L2 bridged: **PASS**
  - `YamaEngine/Rendering/AdvancedLightingBridge.cs:92  public IPathTracerRenderHook? PathTracerHook { get; set; }`
  - `YamaEngine/Rendering/AdvancedLightingBridge.cs:149  " pathTracer=" + (PathTracerHook != null ? "1" : "0");`
  - `YamaEngine/Rendering/SceneRendererReal.cs:1079  var ptHook = _advancedLighting?.PathTracerHook;`
  - `YamaEngine/Rendering/SceneRendererReal.cs:1081  if (PathTracerHookPolicy.ShouldRender(_advancedLighting, ptHook, ptWidth, ptHeight))`
- L3 in_render_loop: **PASS**
  - `RenderScene 主循环: PathTracerHook`
  - `RenderScene 主循环: ptHook!.Render(`
- L4 gpu_integrated: **MISS**
  - `RenderScene 主循环: Render(cmd`
  - `L4 证据未成立: 缺 docs/GPU_VALIDATION.md（真机出图 + 帧时间基线）`

## 口径

- 帧数据源接口 `IAdvancedLightingFrameSource` 已登记：**True**；生产侧（非测试）实现存在：**True**；`IPathTracerRenderHook` 挂点接口已解耦：**True**（真实 PathTracer 实现：**True**）；`docs/GPU_VALIDATION.md` 存在：**False**；经 `gpu_validation_capture --verify` 严格校验通过：**False**。
- **L3 达成不等于默认路径会产出高级光照帧或出图**：ReSTIR/SVGF 的调用点需 `SetAdvancedLightingFrameSource` 显式登记数据源（生产侧实现为 `SceneCpuGBufferFrameSource`，经主循环 2a 喂入真实场景/相机后光栅化 CPU G-Buffer，不读 GPU 缓冲、不伪造像素）；PathTracer 的 2c 挂点需显式登记 `PathTracerHook`。两者默认均为 null，对应分支是显式 no-op。
引擎不伪造 G-Buffer / 光源快照，也不会用合成数组冒充一帧渲染结果。CPU G-Buffer 是软件光栅化产物，不等于真机 G-Buffer 回读或 GPU 出图；挂点解耦成接口后，主循环调用路径可用 `FakePathTracerHook` 在纯 CPU 套件中回归，但**这不等于 GPU 出图已验证**。
- L2 的 CPU 桥接层是**数组进、数组出**的算法链路，有 xUnit 回归覆盖，
但不是 GPU 渲染管线的一部分；ReSTIR/SVGF 经驱动层执行，PathTracer 经主循环
2c 挂点以真实 `cmd` / 相机矩阵 / `dt` 调用，三者都需外部显式登记才生效。
- L3/L4 的达成必须由 `SceneRendererReal.RenderScene` 方法体内的真实调用证明（门禁会剔除注释，防止注释掉的代码冒充接线）；L4 还需真机出图与帧时间基线背书。本台账不把「有实现 / 有测试」等同于「接进了主管线」。
- **L4 证据不是「文件存在」就算数**：`artifacts/gpu_validation.json` 必须经 `scripts/gpu_validation_capture.py --verify` 逐项校验（环境/出图 SHA256/≥30 帧实测序列/显存/崩溃根因/检查项），`docs/GPU_VALIDATION.md` 不得是模板或占位文本。待填模板在 `docs/GPU_VALIDATION_TEMPLATE.md`，不会被当作验收依据。
