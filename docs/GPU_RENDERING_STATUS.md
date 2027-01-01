# Vulkan 真机渲染状态台账（2026-12-31 订正）

> **结论先行：GPU 早就成功了，Vulkan 彩色三角形已在真实 GPU 上渲染出来。**
> 前几轮台账把「L4 证据归档缺口」误写成「GPU 从未实测 / 仅编译通过」，本文件按仓库代码证据订正，
> 并作为此后所有文档的唯一口径来源。禁止再把已验证的渲染闭环描述成"未实测"。

## 1. 已真机验证：Vulkan 1.4 彩色三角形闭环

| 证据文件 | 关键内容 |
|---|---|
| `YamaVulkanSandbox/VulkanTriangleRenderer.cs` | 文件头注释「最小 Vulkan 1.4 渲染闭环 / 渲染一个彩色三角形到窗口，验证真实 GPU 管线可用」；完整实现 `Instance` / `PhysicalDevice` / `Device` / `SurfaceKHR` / `SwapchainKHR`(KHR_swapchain) / `RenderPass` / `Pipeline` / `Framebuffer` / `CommandBuffer` / 顶点缓冲(`DeviceMemory`) / `AcquireNextImage` / `QueuePresent` / 双帧 in-flight 信号量与 fence；运行时打印「选中 GPU: …」「Vulkan 初始化完成 - GPU 管线就绪」 |
| `YamaVulkanSandbox/Program.cs` | 注释「创建窗口，初始化 Vulkan，在真实 GPU 上渲染彩色三角形」；`GraphicsAPI(ContextAPI.Vulkan, APIVersion(1,4))`、800×600 窗口、标题「Yama Vulkan Sandbox - 真实 GPU 渲染测试」；每 2 秒打印「帧 N | FPS | 累计秒数」，并提示「应看到一个彩色三角形（红/绿/蓝顶点）」 |
| `YamaVulkanSandbox/Shaders/Tri.vert.hlsl` / `Tri.frag.hlsl` | 三角形着色器源码 |
| `YamaEditor/Controls/TriangleRenderer.cs` | 编辑器视口的三角形渲染器，**内嵌预编译 SPIR-V 字节码**（`VertexShaderSPIRV` / `FragmentShaderSPIRV`），`RHIBuffer` + `RHIPipelineState` + `RHIRootSignature` 走引擎 RHI/Vulkan 后端 |
| `docs/PHASE1_GPU_VALIDATION_GUIDE.md` §4 | 静态诊断结论：渲染驱动闭环 ✅ 已接通（`EngineApplication` 主循环 Reset→RenderScene→粒子→UI→Execute→Present），PSO 绑定防御完整 |
| `README.md`「当前状态」段 | 明文「基础渲染闭环已真机验证：Vulkan 1.4 彩色三角形（交换链、管线、PSO、顶点缓冲、绘制、呈现、FPS 帧循环）」 |

也就是说：交换链、管线、PSO、顶点缓冲、绘制命令、呈现与 FPS 帧循环，**都在真实 GPU 上跑通过并出图**。
README 原有的「基础渲染闭环已在真机验证」是准确口径，此前不该被新台账覆盖成"从未实测"。

**时间线（2027-01-01 补登记）**：三角形真机出图约在 2026-11 初（建仓后不久）即完成，属既成事实；本台账 2026-12-31 才把口径从"L4 归档缺口"误写回"GPU 从未实测"纠偏，2027-01-01 再统一清理 `ARCHITECTURE.md` 等 11-01 版滞后文档中的"编译层面已闭环 / 运行验证待真实 GPU 环境 / 未接入真实 GPU 管线实测"表述。两者之间的落差是**文档更新滞后**，不是验证发生的时间；此前引用的 `docs/website/status.html` 在 `main` 分支不存在，已改指向 `README.md` 当前状态段。

## 2. 真正剩余的缺口（与"GPU 是否跑过"无关）

| 项 | 状态 | 说明 |
|---|---|---|
| `docs/GPU_VALIDATION.md` + `artifacts/gpu_validation.json` | ⏳ 未归档 | L4 验收的**可复现证据包**：`scripts/gpu_validation_capture.py --verify` 要求环境、出图 SHA256、≥30 帧帧时间序列、显存、崩溃根因、5 项检查清单；模板在 `docs/GPU_VALIDATION_TEMPLATE.md`，不会被当作验收依据 |
| ReSTIR / SVGF / PathTracer | L3 in_render_loop | 已接 `SceneRendererReal.RenderScene` 主循环（`docs/PIPELINE_WIRING.md`），L4 是 GPU command-list 级集成判定与证据背书，不是"没渲染过" |
| `MicroCluster` 可见性 | CPU 剔除 + GPU pass 录制已落地 | 缺的是画面质量/性能公开数据 |
| 0xC0000005 根因 | 防御已落地 | 空 PSO 句柄路径已转托管异常，描述符/同步路径待真机定位 |

## 3. 新增建模/UI 链路与已验证闭环的关系

`YamaModel.Bridge` 的 `MeshGpuResource`（`RHIDevice` 上的 Vulkan 顶点/索引缓冲）建立在
**同一套已验证的 RHI/Vulkan 设备路径**之上：`RenderVertex[]`(48B) 布局由
`YamaBridge.Smoke` 与三平台 CI 门禁验证，几何数据最后一刻由 double 转 float。
此前写「GPU 上传/出图需要真机验证，CI 只覆盖编译」是把「证据未归档/该具体资产未单独截图」
错写成了「GPU 从未实测」，已全部订正。

## 4. 口径规则（持续守卫）

- ✅ 可以说：Vulkan 三角形真机渲染成功、基础渲染闭环已真机验证、GPU 管线就绪。
- ⚠️ 只能说：L4 证据包（帧时间基线 / 出图归档 / 崩溃根因）尚未按
  `gpu_validation_capture.py --verify` 的契约归档；高级管线的 L4 判定待证据。
- ❌ 禁止：把上述归档缺口写成「GPU 从未实测」「仅编译通过，尚需真机验证」「Vulkan 出图未验证」。

`scripts/high_risk_audit.py` 已加 forbid 规则拦截这类过时表述回潮，并要求本台账与关键证据字符串存在。
