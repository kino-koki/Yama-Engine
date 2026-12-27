# 主管线接线层级台账

由 `scripts/pipeline_wiring_gate.py` 从源码静态判定，非人工宣称。
渲染主循环：`SceneRendererReal.cs:1009-1164`；扫描范围：`YamaEngine + YamaEngine.Tests`。

| 管线 | 类型 | 当前级别 | 下一级缺什么 |
|---|---|---|---|
| ReSTIR | `ReSTIRPipeline` | L2 bridged | L3: SceneRendererReal.RenderScene 主循环内逐帧驱动 ExecuteAdvancedLighting |
| SVGF | `SVGFPipeline` | L2 bridged | L3: SceneRendererReal.RenderScene 主循环内逐帧驱动 ExecuteAdvancedLighting |
| PathTracer | `PathTracer` | L2 bridged | L3: SceneRendererReal.RenderScene 主循环内逐帧驱动 ExecuteAdvancedLighting |

## 层级定义（判据）

- **L0 implemented**：L0: 实现文件中能反查到类型声明 `class X`
- **L1 instantiated**：L1: 实现之外有真实实例化 `new X(`，不只是类型声明
- **L2 bridged**：L2: AdvancedLightingBridge / SceneRendererReal 暴露显式调用入口或挂点
- **L3 in_render_loop**：L3: SceneRendererReal.RenderScene 主循环内逐帧驱动 ExecuteAdvancedLighting
- **L4 gpu_integrated**：L4: GPU command-list 级集成，并给出真机出图 + 帧时间基线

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
- L3 in_render_loop: **MISS**
- L4 gpu_integrated: **MISS**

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
- L3 in_render_loop: **MISS**
- L4 gpu_integrated: **MISS**

### PathTracer (`YamaEngine/Rendering/PathTracer.cs`)

- L0 implemented: **PASS**
  - `YamaEngine/Rendering/PathTracer.cs:489  class PathTracer`
- L1 instantiated: **PASS**
  - `YamaEngine/Core/EngineRuntimeModules.cs:342  PathTracer = new PathTracer(device);`
  - `YamaEngine/Rendering/ForwardRenderer.cs:286  _pathTracer = new PathTracer(_device);`
- L2 bridged: **PASS**
  - `YamaEngine/Rendering/AdvancedLightingBridge.cs:92  public PathTracer? PathTracerHook { get; set; }`
  - `YamaEngine/Rendering/AdvancedLightingBridge.cs:149  " pathTracer=" + (PathTracerHook != null ? "1" : "0");`
- L3 in_render_loop: **MISS**
- L4 gpu_integrated: **MISS**

## 口径

L2 的 CPU 桥接层是**数组进、数组出**的算法链路，有 xUnit 回归覆盖，
但不是 GPU 渲染管线的一部分；`PathTracerHook` 目前仅登记不自动调用。
L3/L4 的达成必须由 `SceneRendererReal.RenderScene` 方法体内的真实调用证明，
且 L4 还需真机出图与帧时间基线背书。本台账不把「有实现 / 有测试」
等同于「接进了主管线」。
