# 架构文档

> **重要**：本文件中的规模与状态数据已于 2026-11-01 依据真实 `dotnet build` 结果修订。
> 先前版本声称的"568K 行 / 759 文件 / 52 模块 / 全部编译通过 / 生产级"与真实编译结果不符，已更正；当前全部托管项目 **0 错误**。
> **状态口径补订正（2027-01-01）**：Vulkan 1.4 彩色三角形的基础渲染闭环约在 2026-11 初即已在真机 GPU 上跑通并出图，本文件 11-01 版仍以"编译层面已闭环 / 运行验证待真实 GPU 环境"描述，属于文档滞后而非事实缺失；现按 [`docs/GPU_RENDERING_STATUS.md`](docs/GPU_RENDERING_STATUS.md) 与 [`docs/PIPELINE_WIRING.md`](docs/PIPELINE_WIRING.md) 统一订正。规模数据仍以 2026-11 实测为准。

## 系统总览

yama引擎采用分层架构，从底层 RHI 到上层编辑器。**全部托管项目当前以 0 错误通过编译（2026-11-01 实测）**。下图为 2026-11 历史架构示意（WinUI 3 / ImGui 外壳）；当前编辑器外壳为自研 `YamaUI`，见「关键设计决策 §2」。

```
┌─────────────────────────────────────────────────────────────┐
│                    YamaEditor (WinUI 3)                    │
│         编辑器外壳 · XAML 页面 · Vulkan Surface 嵌入          │
│         ✅ 编译通过（0 错误）                                 │
├─────────────────────────────────────────────────────────────┤
│                     Editor Layer (ImGui)                     │
│  Outliner · Inspector · Viewport · Console · CodeEditor      │
│  TerrainEditor · ModelingPanel · UnifiedEditorModeSystem     │
├─────────────────────────────────────────────────────────────┤
│                    Gameplay & Scripting                       │
│  GameplayAbilities · VisualScript · Roslyn Scripting         │
├─────────────────────────────────────────────────────────────┤
│                       Engine Systems                          │
│  Rendering · Physics · AI · Animation · Audio · Network      │
│  ECS · Assets · Build · Input · Particles · VFX             │
├─────────────────────────────────────────────────────────────┤
│                         RHI Layer                              │
│            RHI Abstraction (描述符/命令/同步)                   │
│  ✅ RHI↔Vulkan 命名空间撞车已消歧（原 CS0104 歧义归 0）        │
├──────────────┬──────────────────────────────────────────────┤
│   Vulkan     │              (D3D12 已废弃并排除)               │
│  Silk.NET    │                                                │
├──────────────┴──────────────────────────────────────────────┤
│                    Core & Platform                            │
│  EngineCore · MathUtils · Serialization · Threading          │
└─────────────────────────────────────────────────────────────┘
```

## 构建状态（实测，2026-11-01）

| 工程 | 构建结果 |
|---|---|
| `YamaEngine` (引擎库) | **通过**：0 错误（历史峰值 1414 已清零） |
| `YamaEditor` (编辑器) | **通过**：0 错误（历史峰值 707 / 收尾 56→0，commit `b900c87`） |
| `YamaEngine.Tests` (测试) | **可编译运行**：0 错误（115→0，commit `2f4f8b8`） |
| `YamaRuntime` / `BlenderBridge` / `YamaCel2DSandbox` / `YamaVulkanSandbox` | **通过**：0 错误 |
| `YamaEngineBridge` (C++ vcxproj) | 需 Visual Studio MSBuild（`dotnet CLI` 无法导入 `Microsoft.Cpp.Default.props`，环境限制） |

> **基础渲染闭环已真机验证**：Vulkan 1.4 彩色三角形（交换链、管线、PSO、顶点缓冲、绘制、呈现、FPS 帧循环）约 2026-11 初即在真实 GPU 上出图，证据台账见 [`docs/GPU_RENDERING_STATUS.md`](docs/GPU_RENDERING_STATUS.md)，P0 崩溃防御已落地。ReSTIR / SVGF / PathTracer 已进 `SceneRendererReal.RenderScene` 主循环（**L3 in_render_loop**），当前差距是 L4 GPU command-list 级集成与真机出图/帧时间基线证据包，不是"未接入主管线"（见 [`docs/PIPELINE_WIRING.md`](docs/PIPELINE_WIRING.md)）。仍待办：编辑器 UI 层的真机运行核验、0xC0000005 描述符/同步路径根因、公开性能数据。

## 真实规模（实测）

| 指标 | 旧文档声称 | 实测 |
|---|---|---|
| C# 源文件总数 | 759 / 798 | **1,122 个**（全仓库，含编辑器/测试/桥接，排除三方/CodeOss/构建产物） |
| 引擎库 C# 文件 | 759 | **909 个**（YamaEngine 目录） |
| 代码总行数（含注释/空行） | 568,888+ / 716,673 | **641,079 行**（全仓库）；引擎库 593,038 行 |
| 模块数 | 52 | 约 40+ 个目录级子系统（非 52 个独立模块） |

> 旧文档曾出现过低与虚高两种口径。本表以 2026-11 实测为准。

## 模块清单（实测文件数 / 行数）

### 渲染管线 (Rendering · 113 文件)

| 子系统 | 真实状态 |
|--------|------|
| SceneRendererReal | 真实 DrawIndexedInstanced + PBR + 阴影 + 骨骼蒙皮；Rendering 目录 **0 文件含编译错误** |
| MicroCluster | 虚拟几何（簇化 + LOD + 量化），CPU 剔除 + 帧统计快照 + 逐簇可见性绘制录制已落地，缺真机出图与画质/性能数据 |
| ReSTIR / SVGF | 已进 `RenderScene` 主循环（L3），数组进/数组出的 CPU 桥接链路，缺 L4 GPU command-list 集成 |
| ShadowSystem | 级联阴影 |
| TSR | 时序超分辨率 |
| FoliageRenderingSystem | 植被渲染 |

> **注意**：Rendering 编译通过（0 错误）；基础渲染闭环（彩色三角形）已真机出图。高级特性中 ReSTIR / SVGF / PathTracer 为 L3 主循环接线、MicroCluster 已落地 CPU 剔除 + GPU pass 录制，**尚缺的是 L4 GPU command-list 级集成、真机高级光照出图与帧时间基线**，而非"GPU 从未实测"。高级光照的 CPU 帧源已落地为 `SceneCpuGBufferFrameSource`（软件 G-Buffer 光栅化逐帧喂入 ReSTIR → SVGF）；ProbeField 的 CPU 体素 GI 已落地为完整算法模块（`ProbeFieldCpuVoxelScene.cs`：保守体素化 / 直接光照注入 / mip chain / 三线性采样 / 锥体追踪 / 漫反射 GI 汇聚），不再是空壳锥追踪；GI 探针烘焙链也已落地为完整 CPU 模块（`CpuProbeBaking.cs`：6 面 Cubemap 真实射线渲染 / 立体角加权 SH 投影 / SH 辐照度体积三线性插值 / 反射探针混合），`IrradianceVolume.SampleIrradiance` 与 `ProbeBlending` 的常量占位、全零 6 面视图矩阵均已消除；镜头眩光遮挡也已落地为完整 CPU 模块（`CpuLensFlareOcclusion.cs`：min/max 双金字塔 HZB / 确定性三态判定 / 渐进式 mip 细化 / 环形采样遮挡比例），`LensFlareOcclusion` 的 `SampleHzb=1.0`、`ComputeLightDepth=0.5` 常量占位消除，`Render` 把 `ComputeScreenPosition` 的真实 NDC 深度喂给查询；TSR 增强的七段流程也做成完整 CPU 管线（`TemporalSuperResolutionEnhanced.Cpu.cs`：深度重投影运动矢量与 3×3 膨胀 / 四种空间上采样与自适应高频抖动多采样 / 历史重投影 + 邻域 YCoCg 裁剪 / 速度感知时序累积 / 双边亏格修复 / Unsharp Mask / ping-pong 历史），两处 `// 简化` 的 prevViewProj 占位消除，改为真实登记并逐帧推进上一帧矩阵；NavMesh 局部 tile 重建也落地为完整 CPU 模块（`NavMeshTileRebuild.cs`：Sutherland-Hodgman XZ 裁剪与 Y 插值 / 量化顶点焊接 / 剔除旧多边形 / 合并细节网格偏移 / 索引与几何双路邻居匹配），`RebuildTile` 的合并 TODO、`ClipGeometry` 的重心粗筛、`GetOrAddVert` 的索引取错 bug 与 `BuildPolyNeighbors` 的空壳边匹配分支全部消除；世界渲染管线到 RenderGraph 的资源读写声明也落地为完整模块（`WorldRenderGraphResources.cs`：14 个资源规格 / 9 个 Pass 的 19 条 Read 与 15 条 Write / access 类型 / 副作用标记 / 按名句柄绑定与可观察诊断），`RegisterPassResources` 的纯注释 switch 与 `ExecuteViaRenderGraph` 的 `// TODO: 添加 Read/Write 声明` 消除，编译图现在有真实依赖、拓扑顺序、资源生命周期与编译期屏障；ProbeField GI 的屏幕侧帧管线也落地为完整 CPU 模块（`ProbeFieldGlobalIllumination.Cpu.cs`：SSGI 屏幕段深度测试射线步进 / 体素 GI 多 bounce / SVGF à trous 边缘感知滤波与方差引导 / 运动矢量重投影 + 邻域 YCoCg 裁剪 + 深度亏格 / 汇聚合成 / ping-pong 历史），`Render` 不再是「默认无操作」——由 `Camera` 推导真实 view/proj、登记并逐帧推进上一帧矩阵、驱动 9 段 GI 编排并留下帧诊断。**ProbeField 的 GPU 侧 SSGI、Surface Cache、HWRT、Probe Grid 等 RHI 依赖子系统仍为编排级原型**；GPU 时间戳剖析也落地为完整编排层（`WorldGpuTimerProfiler.cs`：帧状态机 + 每 Pass 一对 begin/end query + 严格守卫 + resolve + 诊断），`RHITimestampQueryHeap` 从只有 `Capacity` 的空壳扩成按 slot 记录写入/resolve/频率/毫秒换算的真实数据结构，`RHICommandList.WriteTimestamp` 提供后端可扩展的 query 录制点，`WorldRenderPipeline` 三处 GPU Timer 空方法消除并分别接入手动路径与 RenderGraph 路径（顺带修复 RG 委托捕获循环索引的越界 bug）；CPU 调度耗时与 GPU query 时间明确为两套口径。管线自身的 RT 池与 PSO 缓存也落地为完整规格表 + 真实 RHI 分配（`WorldPipelineResourceLayout.cs`：14 个纹理规格 / 9 个 PSO 规格含 WorldShaders 真实 HLSL 源码与入口 / 尺寸档位与标志推导 / 内存估计 / 诊断），`CreatePSO` 与 `CreateTexture` 两处框架占位消除：`Initialize` 现在真实调用 `CompileShader` / `CreateGraphicsPipelineState` / `CreateComputePipelineState` / `CreateRootSignature` / `CreateTexture` / `CreateSRV` / `CreateRTV` / `CreateDSV` / `CreateUAV`，七个字典不再是空的，`GetRenderTarget` 与 `GetRTV/GetDSV/GetSRV/GetUAV`、`GetDiagnosticsString` 的 RT/PSO 计数都拿到真实值；后端未实现纹理 SRV/UAV 便捷重载时如实登记 invalid 句柄而不伪造。本表与 `WorldRenderGraphResourceTable` 是两套口径（自身 RT 池 vs RenderGraph 瞬态资源声明），第五轮收敛后两表 14 张纹理逐名逐格式一致、可同名导入；`ShadowAtlas` 由 `CascadeShadowMapRenderer` 自身的 `CSM_ShadowAtlas` 承载，`BackBuffer` 由 `RenderGraph.SetBackBuffer` 独立导入，均不再作为声明表虚构资源。TSR 的 compute 链也落地为完整接线层（`TSRComputePassSources.cs` 给出 9 个 `[numthreads(8,8,1)]` 的真实 HLSL 源码与入口，`TSRComputePassPipeline.cs` 给出 pass 声明表、60 个 32-bit 根常量、与根签名 7 参数严格对齐的 SRV/UAV 描述符表绑定、绑定缓存与诊断）：`TemporalSuperResolutionEnhanced` / `TSRMotionVectorCalculator` 里 9 处"裸 `Dispatch`"全部换成真实 `SetComputeRootSignature` → `SetPipelineState` → 根常量 → 描述符表 → `Dispatch`，`Initialize` 真实编译 9 个 shader、建 1 个根签名与 9 个 compute PSO；被注释掉的 `FixDisocclusion` Pass 1 恢复并让此前从未进入管线的 `_varianceBuffer` 真正承载失效掩码，纹理 SRV/UAV 句柄由共享缓存幂等创建、后端未实现便捷重载时如实拒绝而不伪造。`RegisterDefaultExecutors` 的 9 个注释执行器也换成真实状态接线（`WorldDefaultPassBindings.cs`：9 个 Pass 绑定声明表全部指向真实 PSO/纹理，7 参数根签名布局与描述符表索引严格一致，资源视图与 7 个字典同实例，执行器 + 诊断）：现在真实提交资源状态转换、按 `ClearFlags` 清除、`OMSetRenderTargets`、图形/compute 根签名、PSO 链（后处理为真实的 5 个 PSO，取代硬编码的假 `DrawCallCount = 5`）、SRV/UAV 描述符表与 compute `Dispatch`，并把真实发生的状态切换、纹理绑定、线程组写进 `RenderPassStats`；SSAO / LightResolve 原先硬编码 `DispatchCount = 1` 却无 Dispatch 的问题消除。分配与消费至此闭环，**不伪造 DrawCall / 三角形 / GPU 时间**（绘制由 `SetPassExecutor` 或场景渲染器提供），缺失资源与无效句柄一律显式登记。三张表（布局纹理规格 / Pass 命令接线 / RenderGraph Read-Write 声明）此前只在文档里以"两套口径"带过，逐 Pass 的读写集合与访问类型从未交叉校验；`WorldPassConsistency.cs` 把这份隐性漂移升级为**可验证的单一契约**：运行时审计真实比对 14/13/14 个资源名、11 个同名资源格式、9 组 Pass 的读/写集合与访问类型，`WorldPassConsistencyContract` 逐条登记已知差异（含原因）与三组期望集合分区，`Initialize` 真实执行一次审计并写进 `Binding Consistency:` 诊断行；`scripts/pass_consistency_gate.py --gate` 以纯 Python 同口径静态复算并与 `docs/pass_consistency_baseline.json` 比对完整差异键集合，任何未登记新漂移、陈旧条目、格式或分区变化都会拦下。契约机制已实际跑通五轮收敛：第一轮把 2 条 `AccessMismatch`（两个 compute Pass 的 UAV 写在图声明里被记成 `RenderTarget`）修成 `ShaderWrite` 并给对应图资源加 `UnorderedAccess` 标志，使 `AccessToState` 推导的 `UnorderedAccess` 屏障与命令侧 `TransitionTo` 一致；第二轮把 SSAO 的深度输入从图声明侧的 `DepthBuffer` 对齐到命令侧真实绑定的 `DepthBuffer_ZPre`（高精度 D32 ZPre 深度）；第三轮把 `PostProcess_HalfRes` / `PostProcess_Bloom` / `PostProcess_Temp` 三张布局表专有的后处理瞬态资源按同名、同格式、对应半/全尺寸策略纳入图声明表（13 → 16 资源），并让 `PostProcess` 的 4 个 Read 逐字等于命令侧 `SrvNames`，同时删掉图侧虚列的 `MotionVectors` / `Translucency_Output` 输入，一次消掉 5 条差异；并把 `Translucency_Output` 登记为 UI 的真实读者（命令侧 UI Composite 的 `SrvNames[0]`），否则后处理声明收敛后 Translucency Pass 输出无人消费、会被剔除成 8 Pass；图编译随之给出 16 个资源生命周期、15 瞬态 + 1 导入，9 Pass 拓扑不退化。第四轮触及
  `RenderGraph.Compile()` 自身：旧实现只保留"每个资源最后一个写入者"，且把
  DSV 的深度测试读当成普通 RAW 依赖，而真实管线的深度缓冲被多个 Pass 以 DSV
  复用（ZPrepass/ShadowMap 共用 `DepthBuffer_ZPre`，GBuffer/Forward/Translucency
  共用 `DepthBuffer`）。现改为**多写者映射 + `DepthStencilRead` 不建 RAW 依赖**
  （DSV 是"读-修改-写"累积角色，顺序由注册顺序与执行期状态转换决定），并把
  5 处 DSV 双角色真实登记进声明表（当时 22 Read / 16 Write）；两个最小图回归证明
  旧实现会形成循环依赖或把读者排到写者之前，新实现不会，差异再消 5 条。第五轮是
  终局收敛：把 `Compile()` 的"全局写者表 + 全写者依赖"升级为**资源版本化依赖 +
  WAW 顺序保持**（一次 Write 产生新版本、一次 Read 只绑定注册顺序上此刻的最新
  写者，写者之间按注册顺序建立 WAW 依赖，依赖永远指向更靠前的 Pass，环在构造上
  不可能出现），从而让声明表能安全地把 `LightResolve` 的 5 个真实 SRV（含
  `DepthBuffer` 的 ShaderRead）、UI 的 `Translucency_Output` 读与 `SceneColor_LDR`
  写全部对齐命令侧而不产生假环；`ShadowAtlas` / `BackBuffer` 两个图侧虚构资源
  退场，声明表与布局表 14 张纹理逐名一致。终局 **14 资源 / 19 Read（5 DSRead +
  14 ShaderRead）/ 15 Write（5 DSWrite + 8 RTV + 2 UAV）/ 9 Pass / 14 生命周期 /
  14 瞬态 + 0 导入**；新增的版本化最小图回归证明旧实现会成环而新实现顺序确定。
  每轮都是"改实现 → 门禁自动判 stale → 删契约 → 判基线漂移 → 刷新基线 → 回到一致"，**现存 0 条差异、0 条契约**：三张表完全统一。契约机制并未随终局废弃，而是转为纯防回退门禁——任何新漂移都会被审计判为未登记差异、被 `pass_consistency_gate.py` 判为基线漂移而拦下；若确需接受某条差异，必须显式登记原因并刷新基线，不允许静默放过。此后 `Compile()` 剩余的两个空壳也一并落地：
  `CompiledRenderPass.Dependencies` 由编译期依赖图真实填充，
  第 6 步"简化的屏障生成"纯注释改为**编译期屏障推导**——按拓扑顺序维护
  每个资源的上一次状态，同一 Pass 多角色先合并（写优先于读，DSV 双角色
  合并为 `DepthWrite`），只在状态真变化时生成转换，UAV 写后追加执行依赖；
  真实 9 Pass 图推导出 **26 条屏障（24 状态转换 + 2 UAV 执行依赖）**，
  逐 Pass 可静态复算。`Execute` 不再运行时"先写后读"盲目重转，而是把编译
  记录的句柄解析为 RHI 资源按序下发并同步 `CurrentState`。最后一处空壳
  `ReleaseTransientResources` 与从未使用的 `_resourcePool` 也落地为**生命周期
  感知的内存别名**：编译期按 FirstPass/LastPass 区间做确定性贪心分组，只有
  "新资源首用严格晚于组内末用"且物理描述完全一致时才共享一个物理资源；
  真实 9 Pass 图 14 个瞬态资源收敛为 **12 个物理别名组（复用 2 个）**，
  `EstimatedMemoryBytes` 改为别名后估计并保留 `RawEstimatedMemoryBytes` 对照。
  屏障状态追踪随之从"按句柄"升级为"按物理资源/别名组"——组内切换成员时
  `StateBefore` 接续上一成员的后态而非错记 Common，`SceneColor_HDR` /
  `SceneColor_LDR` 两处转换起点由 `Common` 变为 `ShaderResource`，26 条屏障
  总数不变；帧末归还别名池时复位 `CurrentState` 与编译假设对齐。`RenderGraphV2`
  的同名机制此前只是纸面实现，也一并落地：`RG2LifetimeManager.ComputeAliasGroups`
  末尾把组内成员尺寸逐个累加写回 `SizeBytes`，等于"别名后内存 = 逐资源之和"，
  别名省内存完全失效且虚增后续 first-fit 容量；现改为容量取最大成员并 512
  对齐、成员 `AlignedOffset` 全为 0。`AllocateResources` 从"每个成员单独创建"
  改为每组只取一个物理资源并映射到组内全部句柄，帧末归还带规格签名的别名池；
  `ReleaseTransientResources` / `SwapHistory` / `SwapHistoryResources` 三个空壳
  落地为资源归还与 TAA/TSR 可观测的 ping-pong 双缓冲，`RegisterHistory` 同步
  生命周期镜像条目，屏障状态追踪改按物理组、`Flush` 结果按 Pass 存入编译计划
  并在 `Execute` 真实下发。`BeginFrame` / `Reset` / `Dispose` 也补上生命周期
  复位与去重释放。CPU 软件光栅化、CPU 体素 GI、CPU 屏幕侧 GI 管线、CPU 探针烘焙、CPU HZB 遮挡、CPU TSR 参考实现、CPU 侧 query 编排、RHI 替身设备上的分配/compute 编排/Pass 状态接线/三表一致性审计回归都不等于 GPU 3D 纹理/Cubemap/HZB/历史缓冲回读或真机 GPU 时间测量，也不等于 GPU 出图或帧时间基线。

### 物理系统 (Physics · 82 文件)

| 子系统 | 真实状态 |
|--------|------|
| EnhancedContactSolver | 双切线摩擦 + 堆叠稳定性（算法真实） |
| NarrowphaseSystem | GJK/EPA/SAT 碰撞检测（`CollisionDetectionReal.cs` 已抽读，真实实现） |
| BroadphaseReal | 层级包围盒加速 |
| EnhancedFluidSystem | 流体模拟 |
| ClothSystem | 布料模拟 |
| 9 种关节约束 | 铰链/滑动/固定/弹簧/P6DOF |

> 核心碰撞算法（GJK/EPA/SAT）经抽读确认是真实手写实现；Physics 目录编译通过（0 错误）。

### ECS 架构 (ECS · 19 文件)

- **Archetype 模型**：原型架构，组件按内存布局连续存储（概念真实）
- **EntityQueryCache / SystemScheduler / EntityCommandBuffer**：编译通过（0 错误；原 CS1073/CS0111/CS0534/CS9244 已修复）

### 编辑器 (Editor · 41 文件)

#### 一体化工作流 (UnifiedEditorModeSystem)

5 种模式按 `1-5` 键切换（场景/地形/建模/代码/测试）—— 代码存在，编辑器工程编译通过；编辑器 UI 层的真机运行核验待补（此项与 GPU 基础渲染闭环已真机验证不冲突，后者见 `docs/GPU_RENDERING_STATUS.md`）。

### AI 系统 (AI · 35 文件)

- NavMesh 烘焙 + 寻路（A*/D*Lite/JPS+/Theta*）
- 行为树 / GOAP / 群体模拟（ORCA）
- LLM 集成（开发中）

### 动画系统 (Animation · 34 文件)

- Motion Matching / IK（FABRIK+CCD+Two-Bone）/ 动画图表 / 重定向

### 音频系统 (Audio · 35 文件)

- WASAPI + Miniaudio；FFT/DSP/卷积混响/合成器（算法真实）

### DCC 桥接 (DCC · 骨架级)

| 软件 | 状态 |
|------|------|
| Blender | LiveLink TCP 插件（骨架级） |
| Maya / 3ds Max | Python 插件（骨架级） |

## 项目依赖关系

```
YamaEditor.sln
├── YamaEngine (Library, net10.0)         ← 编译通过（0 错误）
│   ├── Silk.NET.Vulkan (2.22.0)
│   ├── ImGui.NET (1.90.8.1)
│   ├── Vortice.Mathematics (1.9.3)
│   ├── Microsoft.CodeAnalysis.CSharp (4.9.2)
│   ├── SixLabors.ImageSharp (3.1.5)
│   └── LiteNetLib (1.3.1)
├── YamaEditor (WinUI 3, net8.0-windows10)  ← 编译通过（0 错误）
├── YamaEngine.Tests (net8.0)               ← 编译通过（0 错误）
├── YamaEngineBridge (C++/vcxproj)          ← Assimp 模型导入（需 VS MSBuild）
├── BlenderBridge (net8.0)
└── YamaEngine.Rust (Cargo)
```

## 关键设计决策（设计意图；GPU 基础闭环已验证，高级管线端到端未全部验证）

### 1. 单一图形后端 (Vulkan)

原 D3D12 后端已废弃，统一使用 Vulkan 1.4 (Silk.NET)。**csproj 仅排除了 `RHI/D3D12/` 目录下的 `D3D12Device.cs` 一个文件（3205 行）残留**；渲染代码缺 `using YamaEngine.RHI` 导致的 CS0246 已修复。

### 2. ImGui 编辑器 UI

历史架构为 ImGui.NET 编辑器 UI + WinUI 3 外壳（Vulkan Surface 嵌入）；当前编辑器外壳已迁至自研 `YamaUI`（零 NuGet、零 XAML，见 README 主要模块）。编辑器编译通过；UI 层真机运行核验待补，GPU 基础渲染闭环已真机验证。

### 3. 纯 C# 物理

物理系统从零实现（GJK/EPA/SAT/关节），不依赖 PhysX/Havok。核心算法经抽读确认真实；物理目录编译通过。

### 4. Archetype ECS

选择 Archetype 模式而非 Sparse Set。概念真实；ECS 目录编译通过。

## 目录结构（实测）

```
YamaEngine/
├── AI/                 人工智能 (35 文件)
├── Animation/          动画系统 (34 文件)
├── Assets/             资产管理 + 导入器 (34 文件)
├── Audio/              音频系统 (35 文件)
├── Build/              构建管线 (14 文件)
├── CodeEditing/        代码编辑器核心（原引用幻影类型 ColoredSegment，已补定义）
├── Core/               引擎核心 (20 文件)
├── DCC/                DCC 桥接
├── Diagnostics/        诊断/Profiler (19 文件)
├── ECS/                实体组件系统 (19 文件)
├── Editor/             编辑器 (41 文件)
├── GameFramework/      游戏框架
├── Gameplay/           游戏玩法 (含 GameplayAbilitySystemV2，原引用幻影类型 GameplayTag/GameplayAttribute，已补定义)
├── Input/              输入系统 (14 文件)
├── Materials/          材质系统
├── Modeling/           建模工具 (10 文件)
├── Network/            网络复制 (24 文件)
├── Networking/         网络 (3 文件)
├── Particles/          粒子系统 (16 文件)
├── Physics/            物理引擎 (82 文件)
├── Platform/           平台抽象
├── RHI/                渲染硬件抽象 (21 文件)
├── Rendering/          渲染管线 (113 文件)
├── Scripting/          脚本系统
├── ShaderGraph/        着色器图表
├── Shaders/            HLSL 着色器 (36 个 .hlsl; DXC 运行时编译 → SPIR-V, 磁盘+内存缓存)
├── UI/                 UI 系统 (15 文件)
├── VFX/                视觉效果 (11 文件)
├── Vulkan/             Vulkan 后端 (17 文件，0 错误；原 11 文件 CS0104 命名空间歧义已消歧)
├── World/              世界/地形 (含 TerrainSystem、TerrainHeightmap)
└── ...                其余子系统
```

> 以上结构基于实测文件树，全部目录 0 编译错误。
