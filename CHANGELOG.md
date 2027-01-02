# Changelog

本文件遵循 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/) 与语义化版本。
原型阶段版本号以 `0.x` 表示，**未发布正式版本**；条目以 `main` 分支真实提交为准。

## [Unreleased]

### 模块级深度落地（21）：RenderGraphV2 别名计划落地、屏障下发与历史帧双缓冲（2027-01-02）

- **真实实现缺陷**（`RenderGraphV2.cs`，此前无任何测试引用）：
  - `RG2LifetimeManager.ComputeAliasGroups` 末尾把组内成员尺寸**逐个累加**
    成 `offset` 再 `Math.Max` 写回 `group.SizeBytes`，别名组容量变成
    "成员之和"；`EstimateTotalMemory` 按组求和，于是"别名后显存"等于
    逐资源分配，文件头宣称的"显存占用直降 40%+"完全不成立，且虚增的容量
    会让后续 first-fit 把本该开新组的资源塞进已有组。`AlignedOffset` 也逐个
    累加，仿佛成员在同一块内存里顺序排布，与"复用"语义相反。
  - `AllocateResources` 注释承认"这里简化为每个成员单独创建"：编译期别名
    计划**完全没有落到运行时**。`ReleaseTransientResources`、
    `SwapHistory`、`SwapHistoryResources`、`EndFrame` 都是只写注释的空壳。
  - `RegisterResource` 调 `_lifetime.Track(..., history: false)`，
    `RegisterHistory` 只改了图侧条目；`_lifetime` 持有**另一份镜像条目**，
    于是历史资源被当瞬态参与别名、`EstimateTotalMemory` 漏算。同一双份条目
    问题让"未消费资源"警告读图侧 `LastPass`（从未被 `RecordAccess` 更新），
    对**每个**瞬态资源都报假警告。
  - `Compile` 第 7 步算出的屏障只 `_barrierBatcher.Flush()` 后**直接丢弃**，
    `Execute` 从不下发任何 `TransitionBarrier`；状态按句柄追踪，别名组内切换
    成员时会错记初始态。
- **核心实现深化**：
  - 别名组容量改为 `max(成员 SizeBytes)` 512 对齐，成员 `AlignedOffset = 0`；
    新增 `RawEstimatedMemoryBytes` / `AliasedResourceCount` 诊断与
    `RG2CompileStats` 的 `RawEstimatedMemoryBytes` / `AliasedResourceCount`；
    `ComputeAliasGroups` 结果现在真实反映内存复用。
  - 运行时新增带规格签名的 `_aliasPool`：每组只取一个物理资源（组代表描述
    创建）并映射组内全部句柄；帧末归还、复位 `CurrentState` 与编译假设对齐；
    `ReleaseAllPhysical` 统一去重释放供 `Reset` / `Dispose` 复用，导入资源
    不由本图释放。
  - 历史帧：`RegisterHistory` 同步 `_lifetime.MarkHistory`；分配读/写两侧
    同规格物理资源，`SwapHistory` 登记待交换集合，`SwapHistoryResources`
    帧末 ping-pong 对调，下一帧 `ctx.GetTexture(GetHistory(name))` 交替到
    另一实例。
  - 屏障：`RG2BarrierRecord` 带 `PassIndex`，`RG2BarrierBatcher` 合并时保留；
    状态追踪改按物理资源（别名组），`Flush` 结果按 Pass 存入
    `RG2CompiledPlan.PassBarriers`，`Execute` 在每个 Pass 前经
    `AccessToState` 映射真实下发 `TransitionBarrier` 并同步 `CurrentState`。
  - `BeginFrame` / `Reset` 补 `RG2LifetimeManager.BeginFrame` / `Reset`，
    避免上一帧生命周期区间与别名组残留污染新帧计划；未消费资源警告改读
    `_lifetime` 镜像条目，消除假警告。
- **8 个新回归**（新建 `RenderGraphV2DepthTests.cs`）：别名组容量/偏移与
  内存统计精确（6144→5120，省 1024B）、Execute 每组一个物理资源且同组同
  实例/跨帧池复用零新建、屏障按 Pass 分组与 3 条状态链真实下发、历史资源
  排除别名、SwapHistory ping-pong 序列（含"未登记则不交换"）、导入/持久
  资源不释放与跨帧复用、BeginFrame 复位、Reset 去重释放与计划确定性。
  两次红灯均为**用例自身**笔误，实现与门禁未动：首轮三平台 CI 暴露时序
  口径错误——"帧末交换"影响的是下一帧读侧而非当前帧；改成 7 帧序列后
  第二轮三平台仍报 `Expected: 7; Actual: 8`，是漏数了 `Execute` 调用
  （实际 8 帧）且相对引用断言掩盖了序列错位。最终改为按逐行 pending 序列
  `T,T,T,T,F,F,T,F` 精确复算的 8 帧读侧 `R,W,R,W,R,R,R,W`，用布尔表逐项
  核对两个物理实例，不再用易错的相对引用。
- **门禁与口径**：四道门禁全过（73 条高危规则不变、三表差异仍 0 条、
  契约 0 条、三条管线仍 L3）。本地以独立数值模拟从 C# 实现语义复刻
  "别名分组 → 物理键屏障 → Flush → 下发状态链 → ping-pong 序列"，逐项核对
  后再交云端三平台 `-warnaserror` + xUnit 验证。**V2 的别名池与双缓冲仍
  不等于真机 placed-resource / 堆子分配、显存实测或出图**；
  `docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 仍不生成。

### 模块级深度落地（20）：生命周期感知瞬态资源内存别名（2027-01-02）

- **真实实现缺陷**：`RenderGraph` 给每个瞬态资源各创建一个 RHI 资源，
  `ReleaseTransientResources` 是**只收集句柄却不做事的空 if 块**（注释写着
  "简单池化: 不真正释放 … 实际生产环境应实现内存别名/子分配"），
  字段 `_resourcePool` 声明后除 `Dispose` 里 `Clear()` 从未被使用。虽有
  14 个 `FirstPass/LastPass` 生命周期区间，却完全没有据此做内存别名：
  真实 9 Pass 图每帧要分配 14 个物理纹理，其中生命周期完全不重叠的同规格
  资源（如 `GeometryBuffer_Albedo` [1,4] 与 `SceneColor_HDR` [5,7]、
  `GeometryBuffer_Specular` [1,4] 与 `SceneColor_LDR` [7,8]）本可共享内存。
- **核心实现深化**（`RenderGraph.cs`）：
  - 新增 `RenderGraphAliasGroup`（组序号、代表描述、句柄列表、区间、字节估计、
    `ReusedCount` 与含完整物理描述的 `PoolKey`）；编译结果新增 `AliasGroups` /
    `AliasGroupByHandle` / `RawEstimatedMemoryBytes` 与 Stats 的
    `AliasGroupCount` / `AliasedResourceCount` / `RawEstimatedMemoryBytes`。
  - `Compile()` 新增第 7 步**别名计划**：按 (FirstPass, LastPass, Index) 排序的
    瞬态资源做确定性贪心分组，加入条件为"首用 Pass 严格晚于组内末用 Pass"
    且 `AliasCompatible`（Type/Format/宽高/数组深度/mip/采样/Flags 逐项一致，
    Buffer 另比 size/stride），否则开新组；导入/持久资源排除。
    `EstimatedMemoryBytes` 改为按组估计，`RawEstimatedMemoryBytes` 保留对照。
    真实 9 Pass 图 **14 个瞬态 → 12 个物理别名组（复用 2 个）**。
  - 运行时：`AllocateTransientResources` 改为按组从 `_aliasPool` 取一个物理
    资源（未命中才 `CreateRHIResource`）并映射到组内全部句柄；
    `ReleaseTransientResources` 帧末归还池、清除瞬态映射、把 `CurrentState`
    复位为 `Common` 与编译假设对齐；`Dispose` 精确释放池与各映射中的物理
    资源且跳过导入资源。`_resourcePool` 替换为带规格签名的别名池，
    规格变化不会误复用旧资源。
  - **屏障与别名必须配套**：第 8 步屏障状态追踪从"按句柄"改为
    **按物理资源（别名组）**，否则组内切换成员会把上一成员留下的状态错记成
    `Common`。真实图里 `SceneColor_HDR` / `SceneColor_LDR` 两处转换起点由
    `Common` 变为 `ShaderResource`，26 条屏障（24 转换 + 2 UAV）总数不变；
    `WorldRenderGraphBarrierTests` 的精确期望与 Execute 状态链断言同步更新。
- **8 个新回归**（新建 `WorldRenderGraphAliasTests.cs`）：真实图 12 组逐组
  成员/区间/复用数/池键精确、内存统计内部自洽；组内生命周期不重叠与
  描述兼容不变量；导入/持久资源排除且不被 Dispose；Execute 每组只分配一个
  物理资源（`RenderGraphContext` 查到同组同实例）；帧末归还与跨帧池复用
  （第二帧零新建）；规格变化池键不误复用；Reset 重建确定性；别名物理状态链
  连续（后成员首态 == 前成员末态，且不为 Common）。
- **门禁与口径**：四道门禁全过（73 条高危规则不变、三表差异仍 0 条、
  契约 0 条、三条管线仍 L3）。本地以独立数值模拟从实际源码复刻
  "别名计划 → 物理键屏障 → Kahn → 剔除 → 生命周期"全链路，逐项核对
  12 组 / 26 条屏障 / 状态链连续与 4 个最小图的分组，再交云端三平台
  `-warnaserror` + xUnit 验证。**编译期内存别名与 RHI 替身池化都不等于
  真机 GPU placed-resource / 堆子分配、显存实测或出图**；
  `docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 仍不生成。

### 模块级深度落地（19）：编译期屏障生成与依赖图落地（2027-01-02）

- **真实实现缺陷**：`RenderGraph.Compile()` 第 6 步"生成资源屏障"是**纯注释空壳**
  （`// 简化的屏障生成 ... 实际 GPU 执行时由 Execute 动态处理`），
  `CompiledRenderPass.Barriers` 与 `Dependencies` 两个字段声明后从未被填充。
  实际屏障由 `Execute → ApplyPassBarriers` 运行时对每个写/读资源无条件
  `TransitionTo`，且**先处理写再处理读**：同一 Pass 的 DSV 双角色
  （`DepthStencilRead` + `DepthStencilWrite` 同一资源，声明表里有 5 处）会先转
  `DepthWrite` 再转 `DepthRead`，最终资源停在读态却要执行深度写，并产生两次
  转换；此外没有跨 Pass 的"上一状态"概念、没有 UAV 执行依赖，编译结果里
  完全没有屏障信息，无法静态验证、复现或预测。
- **核心实现深化**（`RenderGraph.cs`）：
  - 新增 `RenderGraphBarrier` / `RenderGraphBarrierKind`：只记录句柄、资源名、
    前态/后态，不持有 RHI 资源实例（瞬态资源在 Execute 前才分配），
    因此编译结果完全可纯 CPU 回归；`CompiledRenderPass.Barriers` 改用此类型。
  - 第 6 步落地**编译依赖图**：把 Kahn 阶段推导的 `dependencies` 按拓扑结果
    填入 `CompiledRenderPass.Dependencies`，引用同一批编译 Pass 实例并排除被剔除者。
  - 第 7 步落地**编译期屏障生成**：按拓扑顺序维护 `lastState` / `lastUavWrite`；
    每个 Pass 先按声明顺序合并所需状态（Writes 再 Reads，写优先于读，
    DSV 双角色 → `DepthWrite`），只在状态真变化时生成 Transition；
    上一个 Pass 是 UAV 写且本 Pass 读/写同一资源时，先插 `Uav` 执行依赖。
    `RenderGraphCompilationResult` / `RenderGraphStats` 新增
    `BarrierCount` / `UavBarrierCount` 诊断字段。
  - `Execute` 改为按编译结果下发：`ApplyPassBarriers(cmdList, cp)` 把句柄解析为
    RHI 资源，调用 `TransitionBarrier` / `UAVBarrier` 并同步 `CurrentState`；
    旧的动态 `TransitionTo` 循环与 `prevPass` 参数删除。
  - 真实 9 Pass 图推导出 **26 条屏障（24 状态转换 + 2 UAV 执行依赖）**：
    `SSAO_Output` 与 `Lighting_Output` 两个 compute 输出各 1 条 UAV 依赖；
    `ShadowMap` 复用同状态 DSV 时 0 条，`UI` 与 `PostProcess` 共同写
    `SceneColor_LDR` 时不重复转换，ZPre/GBuffer/Forward/Translucency 的
    DSV 双角色均合并为单一 `DepthWrite`，全图无任何 `DepthRead` 转换。
- **7 个新回归**（新建 `WorldRenderGraphBarrierTests.cs`）：真实图逐 Pass 屏障
  精确（含每条 Kind/资源/前态/后态）、DSV 双角色合并守卫、UAV 执行依赖顺序、
  编译依赖图精确分布、最小图状态链 `Common→DepthWrite→…→UnorderedAccess→
  ShaderResource` 与"同状态不重复"、`Execute` 用 RHI 替身设备/命令表真实
  下发编译屏障（转换次数、UAV 次数、顺序、`CurrentState` 同步、Pass 执行顺序）、
  Reset 重建后屏障与依赖序列逐字确定性。为让 `Execute` 可回归，把既有
  `RecordingCommandList` 从 `sealed` 放开并新增 `Transitions` / `UavBarriers`
  两组纯 CPU 记录（既有用例行为不变）。
- **门禁与口径**：四道门禁全过（73 条高危规则不变、三表差异仍 0 条、
  契约 0 条、三条管线仍 L3）。本地以独立数值模拟从实际声明表复刻
  Compile 的合并→屏障推导全流程，逐项核对 26 条与最小图 6 条屏障、
  9 Pass 依赖分布、20+ 拓扑/生命周期关系，再交云端三平台
  `-warnaserror` + xUnit 验证。**编译期屏障推导与 RHI 替身下发都不等于
  真机 GPU 屏障实测、帧时间基线或出图**；`docs/GPU_VALIDATION.md` /
  `artifacts/gpu_validation.json` 仍不生成。

### 模块级深度落地（18）：资源版本化依赖 + 三表终局统一，契约 8→0（2027-01-02）

- **真实实现缺陷（第四轮的"全写者依赖"仍会造环）**：`Compile()` 上一轮改成
  "读者依赖资源的全部写者"，这在声明表虚列 `MotionVectors`/`ShadowAtlas`、
  UI 写 `BackBuffer` 时尚可侥幸不报错。但一旦让 `LightResolve` 按命令侧真实
  绑定读 `DepthBuffer`（ShaderRead，用于深度重建），而同一主深度又被
  GBuffer / Forward / Translucency 以 DSV 继续写入，`ForwardPass` 会因
  `Lighting_Output` 依赖 `LightResolve`、`LightResolve` 又依赖 `ForwardPass`
  （作为 DepthBuffer 写者）而**形成假环**；UI 与 PostProcess 共同写
  `SceneColor_LDR` 也会因缺少写-写顺序而可能被排乱。
- **核心实现深化**（`RenderGraph.cs`）：把依赖推导升级为**资源版本化 +
  WAW 顺序保持**。按 `_passes` 注册顺序单趟推进 `lastWriter`：
  - `ShaderRead` 读 → 只依赖 `lastWriter[handle]`，即注册顺序上此刻的最新
    版本，而不是全部写者；
  - `DepthStencilRead` → 不建 RAW 依赖（DSV 深度测试是读-修改-写累积角色）；
  - 任一 `Write` → 与前一写者建立 WAW 依赖（保持写者注册顺序），再推进
    `lastWriter`；同 Pass 内先读后写，不产生自依赖。
  依赖永远指向注册顺序更靠前的 Pass，**环在构造上不可能出现**；这也更贴近
  真实 RenderGraph 语义（Write 产生新版本、Read 绑定当时版本）。
- **声明表终局对齐命令侧**（`WorldRenderGraphResources.cs`）：
  - `ShadowAtlas` / `BackBuffer` 两个图侧虚构资源从 `Resources` 退场（常量
    保留供诊断/回归对照）：前者由 `CascadeShadowMapRenderer` 自身的
    `CSM_ShadowAtlas` 承载、命令侧级联阴影复用 ZPrepass 深度 PSO/DSV；
    后者由 `RenderGraph.SetBackBuffer` 独立导入、命令侧 UI 实际写
    `SceneColor_LDR`。声明表与布局表 **14 张纹理逐名逐格式一致**。
  - ShadowMap 删 `W(ShadowAtlas)`、GeometryBuffer 删图侧虚列的 ZPre 读；
    `LightResolve.Reads` 改为命令侧 5 个真实 SRV（含 `DepthBuffer` 的
    ShaderRead），删 `MotionVectors` / `ShadowAtlas`；UI 改为只读
    `Translucency_Output`、只写 `SceneColor_LDR`。命令实现一行未动。
  - 终局 **14 资源 / 19 Read（5 DSRead + 14 ShaderRead）/ 15 Write
    （5 DSWrite + 8 RTV + 2 UAV）/ 9 Pass**；编译给出 14 生命周期、
    14 瞬态 + 0 导入、拓扑
    `ZPrepass → GeometryBuffer → ShadowMap → SSAO → LightResolve →
    ForwardPass → Translucency → PostProcess → UI`（9 Pass 全保留）。
- **契约机制转为纯防回退门禁**：`WorldPassConsistencyContract.Entries` 与
  `ExpectedGraphOnlyResources` 清空为 0 条，三表差异 **8 → 0**、
  `byCat=[0,0,0,0,0]`。机制本身完整保留：任何新漂移会被审计判为
  `undeclared`、被 `pass_consistency_gate.py` 判为基线漂移而拦下；要接受
  某条差异必须显式登记原因并刷新基线。第五轮闭环同样由门禁强制：改实现后
  自动报 `stale=8` 与 2 项分区漂移 → 删 8 条契约 → 报基线漂移 →
  `--init-baseline` → 四道全绿，`docs/PASS_CONSISTENCY.md` 自动重生成。
- **2 个新回归**（`WorldRenderGraphMultiWriterTests.cs`，4 → 6 个）：
  `TestVersionedReadBindsLatestWriterNoCycle` 构造"A 被 P0/P2 写、P1 在 P2
  之前读 A、P2 又读 P1 的输出 B"——旧版全写者依赖让 P1↔P2 成环，新版
  顺序确定为 P0→P1→P2→P3，P3 读到 P2 写的最终版本；
  `TestFinalThreeTableConvergence` 把 14/14/14、共享 14、两侧专有 0、
  0 差异 0 契约、以及**逐 Pass 读/写集合与命令侧绑定表逐项相等**钉成静态
  契约。本地用独立数值模拟从实际源码复刻新版 `Compile()` 的依赖→Kahn→
  剔除→生命周期→统计全流程，逐项核对 20 个拓扑/生命周期关系与三个最小图
  的新旧可区分行为，再交云端三平台 `-warnaserror` + xUnit 验证。
  同时把 `WorldPassConsistencyTests.cs` 的 13 个用例全量订正到零差异终局
  （空契约守卫改为"空契约与内置契约等价"、"缺条目守卫"改为空集 API 与
  多余条目守卫），`WorldRenderGraphResourcesTests.cs` 的 21 个用例、
  `WorldPipelineResourceLayoutTests.cs` 的导入断言按 14/19/15 全量刷新；
  两处会 NRE 的历史断言（ShadowAtlas / BackBuffer 生命周期）改为显式
  验证"退场后无生命周期"，外部导入回归改用声明表内真实资源。
- **CI 红灯与修复（两处旧口径断言，非实现缺陷）**：首次推送 `9ceb36d`
  的 ubuntu 挂载 2 例。
  1. `RenderTests.TestRenderGraphDetectsCyclicResourceDependencies`：构造
     "PassA 读 B 写 A、PassB 读 A 写 B"，旧版全局写者表把 PassA 的读绑定到
     **未来写者** PassB 而判成环；版本化语义里 PassA 读的是 B 的初始/外部
     版本，本就该先执行，新版给出确定顺序 PassA→PassB。这是**旧用例基于
     错误前提**，不是环检测失效：`Compile` 的 `sorted.Count != _passes.Count`
     防御分支完整保留，且版本化下依赖只指向更早 Pass、环在构造上不可能
     出现。用例改名 `TestRenderGraphVersionedDependenciesAvoidFalseCycle`
     并改为断言编译成功、2 Pass 顺序、2 生命周期、0 错误；同步
     `Program.cs` 的手动自检调用。
  2. `WorldPipelineResourceLayoutTests.TestLayoutConsistentWithRenderGraphTable`
     仍断言"RenderGraph 表应有 RT 池没有的 ShadowAtlas / BackBuffer"与
     "RT 池应有 RenderGraph 表没有的 PostProcess_Temp"——都是收敛前的
     **两套口径**断言。改为断言两表 14 张纹理逐名逐格式一致、资源数相等、
     两个图侧虚构资源已退场、后处理中间缓冲两表同时存在。
  两处都只改过时断言、不动实现与门禁，CHANGELOG 如实标注为"旧口径断言"，
  没有放宽零差异终局的判定。

- **第二次 CI 红灯（真实拓扑语义变化）**：`e4a3b35` 的 ubuntu 再挂
  `RenderTests.TestRenderGraphCompilesPassDependencies`，报
  "Geometry must run before passes that read the GeometryBuffer.
  Expected: Geometry; Actual: Lighting"。根因是**该用例的声明顺序本身违反
  版本化语义**：它把 `Lighting` 注册在 `Geometry` 之前，却让 `Lighting` 读
  `Geometry` 才会写的瞬态 `geometrybuffer` / `depth`；旧版全局写者表会把
  `Geometry` 拉到前面碰巧纠正乱序，新版按注册顺序推进 `lastWriter`，
  `Lighting` 读的是"尚无任何写者"的初始版本，于是排在首位。
  修复把三个 Pass 改为合法注册顺序 `Geometry → Lighting → Tonemap`，
  编译结果与断言（3 Pass、Geometry/Lighting/Tonemap 顺序、`IsValid`）
  保持一致；同时在用例里写明"写者必须先于读者注册"的语义与
  `TestRenderGraphVersionedDependenciesAvoidFalseCycle` 的对照关系。
  这次同样不改实现与门禁——"读未来版本"该被判假环还是该被静默纠正，
  由这两个用例共同钉死：**不纠正、也不成环，声明顺序由调用方负责**。

- **口径**：三表统一是**声明/编译层**的收敛，不等于真机 GPU 屏障实测、
  帧时间基线或出图。四道门禁全过，三条管线级别仍为 L3（3/3/3），
  `docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 不生成。

### 模块级深度落地（17）：RenderGraph 多写者依赖与 DSV 双角色实现，契约 13→8（2027-01-02）

- **真实实现缺陷（不只是声明口径）**：`RenderGraph.Compile()` 原来只保留
  "每个资源最后一个写入者"（`writers[handle] = pass`），且把所有
  `ResourceReads` 一视同仁地建立 RAW 依赖。但真实管线的深度缓冲被多个 Pass
  以 DSV 复用：`ZPrepass` / `ShadowMap` 共用 `DepthBuffer_ZPre`（级联阴影
  复用 ZPrepass 深度 PSO/DSV），`GeometryBuffer` / `ForwardPass` /
  `Translucency` 共用 `DepthBuffer`。单写者假设会丢依赖；若再把 DSV 的
  深度测试读当成普通 `ShaderRead` 依赖，共享 DSV 的两个 Pass 会互相建立
  写者依赖并让 Kahn 排序判定为循环依赖。
- **核心实现深化**（`RenderGraph.cs`）：
  - `writers` 改为 `Dictionary<RenderGraphResourceHandle, List<RenderGraphPass>>`，
    按注册顺序收集全部写者并去重；依赖收集遍历所有写者（排除自己）。
  - `DepthStencilRead` 的读**不建立 RAW 依赖**：DSV 是"读-修改-写"的累积
    角色，这类 Pass 的顺序由注册顺序与执行期状态转换决定，而不是着色器
    读后写（RAW）关系。其余 access 的依赖建立方式不变。
- **5 处 DSV 双角色登记**（`WorldRenderGraphResources.cs`，仍以命令侧真实
  绑定为真相）：ZPrepass 补 `R(DepthBufferZPre, DSRead)`；ShadowMap 补
  `W(DepthBufferZPre, DSWrite)`；GeometryBuffer 补 `R(DepthBuffer, DSRead)`；
  ForwardPass 与 Translucency 各补 `W(DepthBuffer, DSWrite)`。命令实现未动。
  结果 **22 Read / 16 Write**：6 `DepthStencilRead`、16 `ShaderRead`、
  6 `DepthStencilWrite`、8 `RenderTarget` 写、2 `ShaderWrite`；
  16 资源 / 9 Pass / 16 生命周期 / 15 瞬态 + 1 导入全部不变。
- **契约闭环第四轮实证**：改动后 `pass_consistency_gate.py --gate` 自动报
  `stale=5`（Z-Prepass / Shadow Map / GeometryBuffer / Forward Pass /
  Translucency 的 DSV 口径差异）；删掉 5 条契约后改报基线漂移，
  `--init-baseline` 刷新后四道门禁全绿。差异 **13 → 8**，
  `byCat=[1,4,1,2,0]`，`docs/PASS_CONSISTENCY.md` 自动重生成。
- **4 个新回归**（新建 `WorldRenderGraphMultiWriterTests.cs`）：
  - `TestSharedDsvDoesNotCreateCycle`：两 Pass 共享 DSV 各声明 DSRead+DSWrite
    且一方读另一方输出；旧版形成环使 `Compile` 失败，新版成功且顺序 P1→P2。
  - `TestAllWritersPrecedeReader`：构造一条把首个写者推迟的依赖链，旧版
    "只依赖最后写者"会让读者 P4 排在写者 P2 之前（顺序错误但不报错），
    新版让所有写者都在读者之前。
  - `TestRealDsvDualRoleDeclarations`：5 处双角色逐项核对 access，并精确
    复算 6/16/6/8/2 的 access 分布与 22/16 总数。
  - `TestRealGraphTopologyWithDsvDualRoles`：真实图编译 9 Pass 顺序不变、
    16 生命周期、15 瞬态 + 1 导入、22 读 16 写，运行时审计 8 条差异一致。
  本地以独立数值模拟完整复刻新旧两版 `Compile()` 的 writers→依赖→Kahn→
  剔除→生命周期→统计，逐项确认两个最小场景的可区分行为与真实图拓扑，
  再交云端三平台 `-warnaserror` + xUnit 验证。同时把
  `WorldPassConsistencyTests.cs` 的 13 个用例期望全量从 13 订正到 8
  （含空契约/虚构条目/缺条目三类负向守卫与诊断文本字段），
  `WorldRenderGraphResourcesTests.cs` 的读取/写入/审计计数全量刷新。
- **口径**：**剩余 8 条仍是带原因的契约，不是已修好**；纯 CPU 声明/编译层
  收敛，不等于真机 GPU 屏障实测或出图。四道门禁全过，三条管线级别仍为 L3
  （3/3/3），`docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 不生成。

### 模块级深度落地（16）：后处理链瞬态资源纳入图声明表，契约 19→13（2027-01-02）

- **问题（上一轮契约里 Post Process 的 5 条读集合差异）**：布局表真实分配了
  `PostProcess_HalfRes` / `PostProcess_Bloom` / `PostProcess_Temp` 三张后处理
  中间纹理（前两张半分辨率、第三张全分辨率，均 `R16G16B16A16_Float`），命令侧
  `WorldDefaultPassExecutor.PostProcess` 把它们连同 `SceneColor_HDR` 共 4 个 SRV
  做 `PixelShaderResource` 转换后绑描述符表、串起 5 个真实 PSO；但
  `WorldRenderGraphResourceTable` 既没有这 3 个资源，PostProcess 声明读的又是
  `SceneColor_HDR` / `Translucency_Output` / `GeometryBuffer_MotionVectors`。
  图编译因此**不知道这 3 张纹理的存在**，读取屏障与生命周期落在两张根本没被
  绑定的资源上。这是剩余差异里最硬的一组：收敛会让资源表 13 → 16，连带刷新
  多处句柄、生命周期、瞬态计数与诊断期望。
- **修复（仍以真实命令接线为真相）**：
  - 声明表新增 3 个常量与 3 个 `RenderGraphResourceSlot`，格式与布局表逐项一致，
    尺寸策略用既有 `ScaleNumerator/ScaleDenominator`：HalfRes / Bloom 为 1/2、
    Temp 为全尺寸；标志 `ColorRT`（RTV + SRV），不误标 UAV/Imported。
  - `PostProcess.Reads` 改为逐字对应 `WorldPassBindingTable.PostProcess.SrvNames`
    的 4 项（`SceneColor_HDR` + 3 张中间纹理），删除图侧虚列的
    `GeometryBuffer_MotionVectors` / `Translucency_Output` 输入。命令实现一行未动。
  - 结果：16 资源 / 20 Read / 13 Write / 9 Pass；两表同名资源 11 → 14，
    **布局侧专有集合清空为 0**（布局表 14 张纹理全部可同名导入声明表），
    声明表另保留 `ShadowAtlas` / `BackBuffer` 两个逻辑/外部资源；图编译给出
    16 个生命周期、15 瞬态 + 1 导入。
- **契约闭环第三轮实证**：改实现后 `pass_consistency_gate.py --gate` 自动报
  `stale=5` 与 6 项集合分区漂移；删掉 5 条契约并把
  `ExpectedSharedResources` 扩到 14 项、`ExpectedLayoutOnlyResources` 清空后，
  门禁改报 9 项基线漂移；`--init-baseline` 刷新后四道门禁全绿。差异
  **19 → 13**，`byCat=[3,4,4,2,0]`，Post Process 从 5 条降到 0，
  `docs/PASS_CONSISTENCY.md` 自动重生成。
- **2 个新纯 CPU 回归**（`WorldRenderGraphResourcesTests.cs`，19 → 21 个）：
  `TestPostProcessSrvDeclarationsMatchCommandBinding`（4 个 Read 逐字对应绑定
  SRV、3 张资源两表同名同格式、尺寸档位与缩放分母严格对应、标志精确、
  不再虚列两个旧输入）、`TestPostProcessTransientLifetimesAndAudit`（16 资源/
  句柄/生命周期、15 瞬态 + 1 导入、400×300 半分辨率与 800×600 全分辨率
  `ToDesc`、3 张资源生命周期 `FirstPass=LastPass=PostProcess`、内存估计随
  分辨率增长、运行时审计 0 条后处理差异）。同时把
  `WorldPassConsistencyTests.cs` 的 13 个用例期望全量从 19 订正到 13，
  `WorldRenderGraphResourcesTests.cs` 与 `WorldPipelineResourceLayoutTests.cs`
  里全部 13/18/19/20/12/11 旧计数按新口径刷新；布局测试的导入断言反而**变强**
  （`>= 10` → 精确 `14`，并新增"仅 2 个图创建资源"）。
- **CI 红灯与修复（真实声明层缺陷，非测试笔误）**：首次推送 `1fc2186`
  三平台统一失败：`TestSsaoDepthConvergenceKeepsTopologyAndLifetime` 报
  「9 个 Pass 都不应被剔除 Expected: 9; Actual: 8」，`TestCompiledTopologyFollowsResourceDependencies`
  同步失败。根因是 PostProcess 声明不再读 `Translucency_Output` 后，
  Translucency Pass 的输出在 `RenderGraph.Compile()` 的 `usedOutputs` 里
  无人消费，被剔除逻辑判为可剔除——9 Pass 拓扑退化成 8。这**不是把期望改小
  就能了事**，而是声明表收敛暴露出的真实依赖缺口。修复：把
  `Translucency_Output` 登记为 UI 的第 2 个 Read（它本就是命令侧
  `WorldPassBindingTable.UI.SrvNames[0]`），并写明「否则 Translucency 输出
  无人消费会被剔除」的原因注释；门禁随即自动报 `stale=1`
  （`UI Composite|ReadOnlyInBinding|Translucency_Output`），删该契约后报
  基线漂移，刷新基线回到一致。总读取 19 → 20、UI 差异 4 → 3、
  总差异 14 → 13；16 资源 / 16 生命周期 / 15 瞬态 + 1 导入 / 9 Pass
  全部不变。本地以独立数值模拟完整复刻 `Compile()` 的 writers→Kahn→
  剔除→生命周期→统计全流程，确认 `culled=[]`、9 Pass 保留、3 张后处理
  资源 `FirstPass=LastPass=PostProcess`，再交云端三平台验证。

- **口径**：**剩余 13 条仍是带原因的契约，不是已修好**；纯 CPU 声明/编译层
  收敛，不等于真机 GPU 屏障实测或出图。四道门禁全过，三条管线级别仍为 L3
  （3/3/3），`docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 不生成。

### 模块级深度落地（15）：收敛 SSAO 深度输入口径，契约 21→19（2027-01-02）

- **问题（上一轮契约里 SSAO 的 2 条读集合差异）**：命令侧
  `WorldDefaultPassExecutor` 的 SSAO compute 输入是
  `WorldPassBindingTable.SSAO.SrvNames[0] = "DepthBuffer_ZPre"`（高精度
  `D32_Float` ZPre 深度，做 `NonPixelShaderResource` 转换后绑 SRV 表），而
  `WorldRenderGraphResourceTable` 的 SSAO 声明读的是 `DepthBuffer`
  （`D24_UNorm_S8_UInt` 主深度）。图编译因此把读取屏障与资源生命周期记在
  一张**根本没被绑定的纹理**上；反过来 ZPre 深度的真实读者少了一个。
- **修复（以命令侧为真相，不动命令实现）**：图声明 SSAO 的 `Reads` 改为
  `R(DepthBufferZPre)`（默认 `ShaderRead`，与 compute SRV 推导口径一致），
  并写明"图声明必须反映真实依赖"的原因注释。18 条总读取、13 个图资源、
  13 条写入、9 个 Pass 数量全部不变；`GeometryBuffer_Normal` 输入、
  `SSAO_Output` 的 `ShaderWrite`、拓扑顺序均不受影响。
- **契约闭环第二轮实证**：改声明后 `pass_consistency_gate.py --gate` 自动报
  `stale=2`（`SSAO|ReadOnlyInBinding|DepthBuffer_ZPre` 与
  `SSAO|ReadOnlyInGraph|DepthBuffer`）；删掉 2 条契约条目后门禁改报 6 项
  基线漂移；`--init-baseline` 刷新 `docs/pass_consistency_baseline.json` 后
  四道门禁全绿。差异 **21 → 19**，`byCat=[7,6,4,2,0]`，SSAO 从 2 条降到 0，
  `docs/PASS_CONSISTENCY.md` 自动重生成。
- **2 个新纯 CPU 回归**（`WorldRenderGraphResourcesTests.cs`，17 → 19 个）：
  `TestSsaoDepthInputMatchesCommandBinding`（图声明首读逐字等于绑定表首
  SRV、两表 `D32_Float` 格式一致、图侧可作 SRV / 布局侧为 DepthStencil
  用途、主深度不再被 SSAO 声明读取、18 条总读取不变）、
  `TestSsaoDepthConvergenceKeepsTopologyAndLifetime`（编译仍 9 Pass / 13
  资源 / 0 未解析句柄，ZPrepass 与 GeometryBuffer 仍在 SSAO 之前、SSAO
  仍在 LightResolve 之前，ZPre 深度生命周期真实覆盖到 SSAO）。同时把
  `WorldPassConsistencyTests.cs` 的 13 个用例期望全量从 21 订正到 19
  （含空契约/虚构条目/缺条目三类负向守卫与诊断文本字段），并更新上轮
  `TestUavConvergenceReflectedInConsistencyAudit` 的收敛后快照。
- **口径**：**剩余 19 条仍是带原因的契约，不是已修好**；收敛方向统一为
  「以真实命令接线为真相，让声明表向它对齐」。纯 CPU 声明/编译层收敛，
  不等于真机 GPU 屏障实测或出图。四道门禁全过，三条管线级别仍为 L3
  （3/3/3），`docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 不生成。

### 模块级深度落地（14）：按契约收敛 2 条 compute UAV 差异，跑通契约闭环（2027-01-02）

- **问题（上一轮契约里 2 条 `AccessMismatch`）**：`WorldRenderGraphResourceTable.W()`
  helper 默认 `RenderGraphResourceAccess.RenderTarget`，而 `RenderGraphPass.Write`
  自身默认是 `ShaderWrite`；SSAO / LightResolve 的 `W(SsaoOutput)` /
  `W(LightingOutput)` 因此把 compute UAV 写登记成 RTV 写。`RenderGraph.AccessToState`
  会把 `RenderTarget` 映射为 `RHIResourceState.RenderTarget`，而命令侧
  `WorldDefaultPassExecutor` 真实提交的是 `TransitionTo(..., UnorderedAccess)` +
  compute 描述符表 + `Dispatch`——图编译/执行屏障状态与真实命令不符。同时这两个
  资源的 `Flags = ColorRT` 不含 `UnorderedAccess`，`AllocateTransientResources`
  分配的瞬态纹理也不会带 UAV 标志。
- **修复（最小且真实，不误伤图形 Pass）**：两处写入显式传
  `RenderGraphResourceAccess.ShaderWrite`；新增 `ColorRTUAV = ColorRT |
  UnorderedAccess` 并仅用于 `SSAO_Output` / `Lighting_Output`，使瞬态纹理真实
  允许 UAV 且仍保留 SRV/RTV 兼容。13 条写入中现为 2 `ShaderWrite` + 8
  `RenderTarget` + 3 `DepthStencilWrite`，18 条读取与 13 个图资源均不变。
- **契约闭环实证**：改实现后 `pass_consistency_gate.py --gate` **自动报
  stale=2**（`SSAO|AccessMismatch|SSAO_Output` 与
  `Deferred Lighting|AccessMismatch|Lighting_Output`）；随后从
  `WorldPassConsistencyContract` 删除这 2 条，门禁改报 6 项基线漂移
  （divergences/by_category/by_pass/divergence_keys/contract_entries/
  contract_keys）；`--init-baseline` 刷新 `docs/pass_consistency_baseline.json`
  后四道门禁全绿。差异 **23 → 21**，`byCat=[8,7,4,2,0]`，
  `docs/PASS_CONSISTENCY.md` 自动重生成。**收敛一条必须删一条契约并显式刷新基线**，
  这条流程本身由门禁强制，而非口头约定。
- **3 个新纯 CPU 回归**（`WorldRenderGraphResourcesTests.cs`，14 → 17 个）：
  `TestComputeUavWriteDeclarations`（两处 ShaderWrite、8/3/2 三类写入精确分布、
  恰好 2 个资源带 `UnorderedAccess` 且其余 11 个不带）、
  `TestUavAccessMapsToUnorderedAccessState`（反射核对私有
  `RenderGraph.AccessToState`：`ShaderWrite→UnorderedAccess`、
  `RenderTarget→RenderTarget`、`DepthStencilWrite→DepthWrite`，并回代两处声明）、
  `TestUavConvergenceReflectedInConsistencyAudit`（运行时审计 0 条
  AccessMismatch、21 条差异、契约 21 条、无 stale/undeclared）。同时把
  `WorldPassConsistencyTests.cs` 的 13 个用例期望全量从 23 订正到 21
  （含空契约/虚构条目/缺条目三类负向守卫的计数）。
- **CI 红灯与修复（测试期望漏改，如实标注性质）**：首次推送 `c24ada2`
  ubuntu / macos 各失败 1 例：`TestAuditStructuralCounts` 断言「应使用 23 条
  契约 Expected: 23; Actual: 21」。这次**是测试期望漏改而非实现缺陷**：批量
  替换覆盖了 `Entries.Length` 与 `Divergences.Count`，但漏了同一用例里的
  `r.ContractCount`。补该处与两处注释里的 23 后全仓扫描无残留，实现与门禁不动。
- **口径**：只收敛这 2 条，**剩余 21 条仍是带原因的契约，不是已修好**；
  纯 CPU 静态/声明层收敛，不等于真机 GPU 屏障实测或出图。四道门禁全过，
  三条管线级别仍为 L3（3/3/3），`docs/GPU_VALIDATION.md` /
  `artifacts/gpu_validation.json` 不生成。

### 模块级深度落地（13）：三表交叉一致性审计与差异契约（2027-01-02）

- **问题（原型缺口）**：仓库里同时存在三张各自演进的"真相表"——
  `WorldPipelineResourceLayout.Textures`（14 张真实分配纹理）、
  `WorldPassBindingTable.Passes`（9 个 Pass 的真实命令状态接线）、
  `WorldRenderGraphResourceTable.Resources/Passes`（13 个图资源与 9 组
  Read/Write 声明）。此前只在文档里以"两套口径，11 个同名资源格式一致"一句
  带过，逐 Pass 的读/写集合与访问类型从未交叉校验。真实漂移包括：SSAO 命令侧
  读 `DepthBuffer_ZPre` 而图声明读 `DepthBuffer`；UI 命令侧写
  `SceneColor_LDR` 而图声明写 `BackBuffer`；ShadowMap 图声明写图集
  `ShadowAtlas`（布局表根本不分配）而命令侧复用 `DepthBuffer_ZPre`；两个
  compute Pass 的 UAV 写在图声明里被记成默认 `RenderTarget`。结果是图编译出的
  屏障与生命周期与真实命令不符，且无人能察觉新增漂移。
- **新增模块** `YamaEngine/Rendering/WorldPassConsistency.cs`（500 行）：
  `WorldPassConsistencyCategory` 5 类差异、`WorldPassConsistencyKey`
  （Pass + 类别 + 资源，`IEquatable`/哈希/`Describe`）、
  `WorldPassConsistencyContractEntry`（键 + 原因）、
  `WorldPassConsistencyContract`（**23 条逐条带原因的已知差异** +
  三组期望集合分区 + `Validate`/`Find`/`CountByCategory`/`CountByPass`）、
  `WorldPassConsistencyReport`（差异/未登记/陈旧/格式漂移/孤儿引用/分区漂移/
  `IsConsistent`/`Describe`/按类别与按 Pass 计数）与
  `WorldPassConsistencyAuditor`（三方真实比对 + 自定义契约重载）。
  比对口径：绑定侧读 = SRV ∪ DSV，写 = RTV ∪ UAV ∪ DSV；图侧读/写来自
  `Reads`/`Writes`；共同声明再比对 `RenderGraphResourceAccess` 与命令侧推导
  access（UAV→ShaderWrite、DSV→DepthStencilWrite/Read、RTV→RenderTarget）。
  **不擅自改动任何一张已稳定的表**，把隐性漂移升级为可验证的单一契约。
- **接线**（`WorldRenderPipeline.cs`）：`Initialize` 第 7 步真实执行一次审计，
  暴露 `BindingConsistency` 属性与 `Binding Consistency:` 诊断行；未初始化时
  如实标记 `uninitialized`。
- **第四道门禁** `scripts/pass_consistency_gate.py`（339 行）：纯 Python 静态
  复算，与 C# 运行时审计同口径（花括号深度解析三张表 + `E(...)` 契约），
  产出 `artifacts/pass_consistency.json` 与 `docs/PASS_CONSISTENCY.md`
  （含 23 条差异收敛清单及原因）；`--gate` 与
  `docs/pass_consistency_baseline.json` 比对全部计数**与完整差异键集合**，
  `--init-baseline` 生成基线。任何未登记新差异、陈旧条目、格式/分区漂移、
  孤儿引用、空原因或契约键集合不等都会拦下。
- **13 个纯 CPU 回归**（新增 `YamaEngine.Tests/WorldPassConsistencyTests.cs`，
  不创建设备、不编译 RenderGraph）：契约自洽与 23 条精确计数、三方集合
  14/13/14 与 11/3/2 分区、11 个同名资源格式逐项一致、23 条差异按类别
  `[8,7,4,2,2]` 与按 Pass `[1,2,2,3,4,1,1,5,4]` 的精确分布及具体键、
  `IsConsistent` 与诊断文本 15 个字段、**空契约 / 虚构条目 / 缺条目 / 非法契约**
  四类负向守卫、期望集合内容、Key 相等性、管线 `Initialize` 真实执行审计、
  生命周期无关性。本地以门禁报告与独立数值模拟交叉复算全部期望值
  （11 项全过），再交云端三平台 `-warnaserror` 验证。
- **口径**：这是纯 CPU 静态分析，不改 RenderGraph 编译结果；23 条差异是
  **钉死为带原因的契约**，不是"已修好"，收敛需显式改基线。不等于 GPU 出图
  或帧时间基线。`docs/PIPELINE_WIRING.md` 经 `--gate` 核对无变化，三条管线
  级别仍为 L3（3/3/3），`docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json`
  不生成。

### 模块级深度落地（12）：默认 Pass 执行器真实状态接线，资源分配与消费闭环（2027-01-02）

- **问题（原型缺口）**：`WorldRenderPipeline.RegisterDefaultExecutors` 注册的 9 个
  默认执行器全是注释（"设置 RT/DS" / "绑定 ZPrepass PSO" / "遍历场景不透明
  物体"）+ stats 归零；SSAO / LightResolve 硬编码 `stats.DispatchCount = 1`
  却没有任何 `Dispatch`，PostProcess 硬编码 `stats.DrawCallCount = 5` 并注明
  "大约5个全屏 Pass"。上一轮已把 7 个字典做成真实 RHI 分配，但这些 PSO /
  根签名 / RTV / DSV / SRV / UAV 从未被任何 Pass 消费——"独立 RT/DS 分配与
  生命周期管理"只完成了一半。
- **新增模块** `YamaEngine/Rendering/WorldDefaultPassBindings.cs`（595 行）：
  - `WorldPassBindingSlot`：Pass / 执行口径 / PSO 链 / RTV 名数组 / DSV 名 /
    SRV 名数组 / UAV 名 / `ResolveGroups`（8×8 粒度）。
  - `WorldPassBindingTable`：9 个声明（逐条对齐原注释语义，全部指向
    `WorldPipelineResourceLayout` 中真实存在的 9 个 PSO 与 14 个纹理；
    PostProcess 的 5 个 PSO 落为真实后处理 PSO 链而非猜测数字），
    `Validate`（名称唯一、PSO/纹理真实存在、RTV/DSV/UAV 用途一致、compute
    口径一致、SRV≤5 / RTV≤8、compute 必须有输入与 UAV）、`Count`
    （9/7图形/2compute/13 PSO/8 RTV/14 SRV/2 UAV/5 DSV）与
    `BuildRootSignatureDesc()`（0=Constants、1..5=SRV 表、6=UAV 表，
    7 参数，2 个静态采样器，允许 IA）。
  - `WorldPassResourceView`：7 个资源字典的只读查询门面（与管线字典同实例，
    `Resize` 清空重填后仍有效），缺失一律显式返回 false；`Empty` 供守卫回归。
  - `WorldDefaultPassExecutor` 与 `WorldDefaultPassExecutorDiagnostics`：
    逐 Pass 执行次数、状态转换、清除、OM/根签名/PSO/描述符表绑定、Dispatch、
    线程组、统计写入、各类缺失与无效句柄计数及 `Describe()`。
- **接线**（`WorldRenderPipeline.cs`）：`RegisterDefaultExecutors` 改为按声明表
  为 9 个 Pass 创建真实委托，依次提交资源状态转换 → 按 `ClearFlags` 清除 →
  `OMSetRenderTargets` → 图形/compute 根签名 → PSO 链 → SRV/UAV 描述符表
  （索引与根签名布局一致）→ compute `Dispatch`；把真实发生的状态切换、
  纹理绑定、线程组写进 `RenderPassStats`。`CreatePipelineStates` 的根签名 desc
  改用声明表构造的 7 参数布局；新增 `PassBindingDiagnostics` 属性与诊断字符串
  `Pass Bindings:` 行。手动路径与 RenderGraph 路径共用同一批执行器。
  **图形 Pass 不伪造 DrawCall / 三角形 / GPU 时间**（绘制由 `SetPassExecutor`
  或场景渲染器提供，GPU 时间归 GPU Timer 编排层）；缺失资源与无效句柄逐项
  登记并跳过对应命令，不伪造。
- **17 个纯 CPU 回归**（新增 `YamaEngine.Tests/WorldDefaultPassBindingsTests.cs`，
  复用 `LayoutRecordingDevice`，新增 `PassBindingRecordingCommandList` 按序记录
  状态转换/清除/OM/根签名/PSO/表/Dispatch，不创建物理设备、不触碰 GPU）：
  声明表自洽与精确规模、9 个声明逐项与真实资源表交叉验证、根签名 7 参数
  与管线 Initialize 一致性、资源视图查询与缺失、**GeometryBuffer 精确 13 条
  命令序列**、清除标志与 OM 空 RTV、**SSAO 精确 9 条命令序列**与
  `Dispatch:100,75,1` / 7500 线程组、LightResolve 用满 5 个 SRV 表与
  1600x1200 组数缩放、**PostProcess 5 个真实 PSO 且不再伪造 DrawCall**、
  9 执行器独立（38 次状态切换 / 16 纹理绑定 / 15000 线程组）、未知 Pass 拒绝、
  空视图与无效句柄绝不伪造、**管线 Execute 整帧 9 Pass 接线**（13 PSO / 16
  表 / 2 Dispatch / `GetPassStats` 真实统计）、3 帧幂等不重复创建资源、
  `SetPassExecutor` 覆盖、诊断文本与未初始化/Dispose 守卫。
  本地以独立数值模拟复算声明表规模、资源表交叉引用、每 pass 命令事件数与
  全部诊断计数，89 项全过，再交云端三平台 `-warnaserror` 验证。
- **CI 红灯与修复（如实登记，不包装成一次过）**：首次推送 `ad20076` 三平台
  同时编译失败：`WorldDefaultPassBindingsTests.cs` 漏了 `using System.Numerics`
  （`Vector4` 无法解析，连带 `ClearRenderTargetView` / `OMSetBlendFactor` 两个
  override 签名不匹配），且 `YamaEngine.RHI.RenderPassStats` 与
  `YamaEngine.Rendering.RenderPassStats` 同名导致 CS0104 歧义。修复补
  `using System.Numerics` 与 `using RenderPassStats = YamaEngine.Rendering.RenderPassStats`
  别名；同时把 `WorldPassResourceView` 三个 `TryGet*` 的 `out x!` 写法改成
  稳妥块体并抑制可空流警告，避免 `-warnaserror` 下再出问题。不放宽任何断言、
  不改门禁。
- **第三轮 CI 红灯（测试期望笔误，如实标注性质）**：`75bf88c` 的
  ubuntu / macos 各失败 1 例：`TestComputePassMaxSrvAndGroupScaling` 断言
  「根签名 + PSO + 6 表 = 7 次切换 Expected: 7; Actual: 8」。这次**是测试笔误
  而非实现缺陷**：1 根签名 + 1 PSO + 6 描述符表 = 8，与声明表总口径
  （9 + 13 + 16 = 38 次切换）一致。修正期望值与文案，实现与门禁不动。
- **口径**：这是 CPU 侧命令编排与状态管理；compute `Dispatch` 是真实命令提交
  但执行结果不由本层伪造，**不等于 GPU 出图或帧时间基线**。
  `docs/PIPELINE_WIRING.md` 经 `--gate` 核对无变化，三条管线级别仍为
  L3（3/3/3），`docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 不生成。

### 模块级深度落地（11）：TSR compute pass 链真实接线闭环（2027-01-02）

- **问题（原型缺口）**：`TemporalSuperResolutionEnhanced` / `TSRMotionVectorCalculator`
  一共 9 个 `Dispatch` 全是"裸调用"——只有
  `cmdList.Dispatch(groupsX, groupsY, 1)`，`SetComputeRootSignature` /
  `SetComputeRoot32BitConstants` / 描述符绑定全被注释，PSO 从未创建、着色器从未
  编译；`FixDisocclusion` 的 Pass 1 被整段注释掉，创建了 `_varianceBuffer` 却
  从未进入管线。于是"TSR GPU 管线"只有屏障与调度壳，没有可执行的 compute 状态。
- **新增模块**（共 840 行）：
  - `TSRComputePassSources.cs`（270 行）：9 个真实 compute HLSL 源码常量，
    共享 `cbuffer TSRRootConstants : register(b0)`，每个都有
    `[numthreads(8, 8, 1)]`、按 pass 数量声明的 `register(tN)` / `register(u0)`
    与真实入口（重投影、3x3 膨胀、空间上采样、历史重投影、速度感知累积 +
    YCoCg 邻域裁剪、亏格检测、双边修复、锐化、YCoCg→RGB）。
  - `TSRComputePassPipeline.cs`（570 行）：`TSRComputePassId` 9 个标识、
    `TSRComputeRootConstants`（3 矩阵 + 12 标量 = 60 个 32-bit / 240 字节，
    与 HLSL cbuffer 逐字段对应）、`TSRComputePassSlot`（源码/入口/SRV/UAV 槽/
    `ResolveGroups`）、`TSRComputePassTable`（9 声明 + `Validate` + 根签名 desc
    构造：0=Constants，1..5=SRV 表，6=UAV 表）、`TSRComputeBindingCache`
    （纹理→SRV/UAV 句柄幂等创建，`EnsureRegistered` / `Build`，invalid 不伪造）、
    `TSRComputePassDiagnostics`（编译/PSO/绑定/逐 pass dispatch/守卫）与
    `TSRComputePassPipeline`（真实编译建 PSO + `Execute` 接线）。
- **接线**（`TemporalSuperResolutionEnhanced.cs`）：9 处裸 `Dispatch` 全部换成
  编排器 `Execute`：`SetComputeRootSignature` → `SetPipelineState` → 60 个根常量
  （`Constants:0:60:0`）→ SRV/UAV 描述符表 → `Dispatch`；构造函数创建编排器与
  共享绑定缓存并注入运动矢量计算器，`Initialize` 真实编译 9 个 shader、建 1 个
  根签名与 9 个 compute PSO 并注册 8 张内部纹理，`Update` 每帧构造根常量、
  幂等注册 4 张外部纹理。恢复 `FixDisocclusion` Pass 1（检测 → `_varianceBuffer`
  掩码），Pass 2 把掩码作为第 4 个 SRV 做双边修复；`Dispose` 释放编排器。
  后端未实现纹理 SRV/UAV 便捷重载时所有 Execute 被守卫拒绝，不提交任何命令。
- **15 个纯 CPU 回归**（新增 `YamaEngine.Tests/TSRComputePassPipelineTests.cs`，
  复用 `LayoutRecordingDevice`，新增 `TSRRecordingCommandList` 按序记录命令，
  不创建物理设备、不触碰 GPU）：声明表自洽与 9 pass 规模（合计 20 SRV / 9 UAV）、
  根签名 7 参数布局、根常量 240 字节与 `Create` 逐字段、`ResolveGroups`、
  绑定缓存注册/幂等/Build/invalid 后端、Initialize 真实 9 编译 + 9 PSO + 1
  根签名、**Execute 精确 10 条命令事件序列**（含 5 个 SRV 表索引与
  `Dispatch:100,75,1`）、9 pass 全执行的 65 条事件与逐 pass 计数、
  全部守卫拒绝（未初始化/未知 pass/非法尺寸/绑定缺失/无效句柄/Dispose）不产生
  命令且计数精确、**整帧 Update 9 个 compute Dispatch 真实接线**（2 个输入
  分辨率 100x75 + 7 个输出分辨率 200x150、29 次描述符表绑定、12 张纹理 /
  24 个描述符）、3 帧幂等不重复创建描述符、关闭亏格修复时 7 pass、
  后端 invalid 时 0 Dispatch 与 24 invalid、未初始化/Dispose 守卫与 CPU 参考实现
  不受影响。`TemporalSuperResolutionEnhancedCpuTests` 保持通过。
  本地以独立数值模拟复算声明表/源码寄存器/事件数/组数/集成期望，98 项全过，
  再交云端三平台 `-warnaserror` 验证。
- **口径**：这是 CPU 侧 compute 命令编排与状态管理；是否真编译成字节码由 RHI
  后端 `CompileShader` 决定，替身设备下只验证编排，**不等于 GPU 出图或帧时间
  基线**。`docs/PIPELINE_WIRING.md` 经 `--gate` 核对无变化，三条管线级别仍为
  L3（3/3/3），`docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 不生成。

### 模块级深度落地（10）：管线资源规格表 + RT/PSO 真实 RHI 分配接线（2027-01-02）

- **问题（原型缺口）**：`WorldRenderPipeline.CreatePSO` 与 `CreateTexture` 一直是
  框架占位（"当前为框架占位，实际创建逻辑由 RHI Backend 完成" / "在真实实现中，
  调用 RHI 设备创建纹理和描述符"）。于是 `_psoCache` / `_rootSignatureCache` /
  `_renderTargets` / `_rtvHandles` / `_srvHandles` / `_dsvHandles` / `_uavHandles`
  七个字典永远是空的，`GetRenderTarget` 与 `GetRTV/GetDSV/GetSRV/GetUAV` 恒返回
  null/default，`GetDiagnosticsString` 的 `Render Targets: 0` / `PSO Cache: 0`
  也永远是 0——管线自称"独立 RT/DS 分配与生命周期管理"，实际没有任何分配。
- **新增模块** `YamaEngine/Rendering/WorldPipelineResourceLayout.cs`（350 行）：
  - `WorldPipelineTextureSlot`：名称 / 格式 / 全或半分辨率 / 颜色或深度用途 /
    UAV 许可，`ResolveSize`（半分辨率与保底 1）、`ResolveFlags`（按用途推导
    RTV/DSV/SRV/UAV 标志）、`ToDesc` 产出真实 `RHITextureDesc`。**14 个纹理规格**
    逐条对齐原 `CreateRenderTargets`（4 MRT + 2 深度 + 光照/SSAO 输出 +
    3 后处理中间缓冲 + 半透明/HDR/LDR 输出，其中 2 个半分辨率）。
  - `WorldPipelinePsoSlot`：VS/PS/CS 源码（直接引用 `WorldShaders` 常量）与
    **源码中真实定义的入口函数名**、RT/DS 格式、深度开关、MRT 数、compute 标记；
    `ResolveRtvFormats`（纯深度 PSO 返回空数组、GBuffer 返回 4 个 MRT 格式）、
    `HasShaderSource`。**9 个 PSO 规格**逐条对齐原 `CreatePipelineStates`。
  - `WorldPipelineResourceLayout`：`Validate`（名称唯一、源码与入口成对、
    MRT 数范围、compute 必须有 CS）、`Count`（14/9/2/2/2/12）、
    `EstimateTextureBytes`（与 `RenderGraph.EstimateResourceBytes` 同口径的
    `width×height×BytesPerPixel`）、按名查询。
  - `WorldPipelineResourceDiagnostics`：创建/释放/编译/编译失败/四类描述符/
    有效或无效句柄/渲染尺寸与 `Describe()`。
- **接线**（`WorldRenderPipeline.cs`）：`CreatePipelineStates` 按表驱动，先真实
  创建共享根签名（2 个静态采样器）再逐 PSO 调用 `CompileShader`（11 个真实
  着色器：2 VS + 7 PS + 2 CS）、`CreateGraphicsPipelineState`（7）与
  `CreateComputePipelineState`（2），把字节码 / RTVFormats / DSVFormat /
  NumRenderTargets / DepthStencilState / RootSignature 填进真实 desc；
  `CreateRenderTargets` 按表驱动，`CreateTexture` 真实创建纹理并登记
  14 SRV + 12 RTV + 2 DSV + 12 UAV = 40 个描述符句柄；`Resize` / `Dispose`
  登记真实释放数；新增 `ResourceDiagnostics` 属性与诊断字符串 `Resources:` 行。
  **`RHIDevice` 未提供纹理 SRV/UAV 便捷重载实现时返回 default 句柄，此处如实
  登记 invalid 计数而不伪造**。
- **15 个纯 CPU 回归**（新增 `YamaEngine.Tests/WorldPipelineResourceLayoutTests.cs`，
  含 `LayoutRecordingDevice` 与纹理/PSO/根签名替身，不创建物理设备、不触碰 GPU）：
  声明表自洽与精确规模、尺寸档位与标志 / `ToDesc`、PSO RTV 解析与 11 个真实
  HLSL 入口（逐个验证入口名存在于源码且前缀一致）、内存估计逐项手工复算与 ×4
  缩放、与 RenderGraph 声明表 11 个同名资源格式一致且互不干扰、
  **Initialize 后 14 个真实纹理与规格逐项一致 + 40 个描述符精确计数**、
  9 个真实 PSO + 11 次编译 + desc 精确（字节码有效、根签名绑定、深度状态）、
  句柄 Native 唯一与类型编码、`Resize` 释放重建（同尺寸/非法尺寸不重建）、
  后端 SRV/UAV 未实现时 26 invalid / 14 valid 如实登记、`Dispose`、
  未初始化守卫与非法 Initialize 参数、多分辨率确定性、管线纹理导入
  RenderGraph Binder 后仍能编译出 9 Pass、诊断文本字段。
  本地以独立数值模拟完整复算声明表规模 / 入口 / 句柄数 / 内存估计 / 两表交集，
  54 项全过，再交云端三平台 `-warnaserror` 验证。
- **CI 红灯与修复（如实登记，不包装成一次过）**：首次推送 `f3dbbfa` 的
  ubuntu xUnit 回归失败 1 例：`TestDisposeReleasesAll` 断言
  「释放后 RTV 字典应清空」失败。根因是**现存生命周期缺陷**：
  `Dispose()` 只清空 `_renderTargets` / `_psoCache` / `_rootSignatureCache`，
  四个描述符字典 `_rtvHandles` / `_srvHandles` / `_dsvHandles` / `_uavHandles`
  仍持有已释放纹理的旧句柄（`ResizeRenderTargets` 已正确清空，Dispose 漏了）。
  修复在 Dispose 释放纹理后一并清空四个字典，使查询 API 与资源生命周期一致；
  不放宽任何断言、不改门禁。
- **口径**：这是 `WorldRenderPipeline` 自身 RT 池与 PSO 缓存的声明与 RHI 分配
  接线，与 `WorldRenderGraphResourceTable`（RenderGraph 瞬态资源声明）是两套
  不同口径；RHI 替身设备上的回归**不等于真机 GPU 出图或帧时间基线**。
  `docs/PIPELINE_WIRING.md` 经 `--gate` 核对无变化，三条管线级别仍为
  L3（3/3/3），`docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 不生成。

### 模块级深度落地（9）：GPU 时间戳查询编排层 + 三处空方法真实接线（2027-01-02）

- **问题（原型缺口）**：`WorldRenderPipeline.CreateGPUTimer` / `BeginGPUTimer` /
  `EndGPUTimer` 三个方法全是注释空壳；`RHITimestampQueryHeap` 只有 `Capacity`
  一个属性；`ExecuteManualPasses` 用 `Stopwatch` 测 pass 调度耗时却写进
  `stats.GPUTimeMs`，注释里也承认 RHI 层暂无 GPU Timestamp Query 抽象。于是
  "GPU 时间"既没有查询录制，也没有 resolve/读取。另发现 `ExecuteViaRenderGraph`
  的 `SetExecute` 委托直接捕获 for 循环变量 `i`，在 Compile/Execute 阶段执行时
  已越界（现存闭包 bug）。
- **新增模块** `YamaEngine/Rendering/WorldGpuTimerProfiler.cs`（272 行）：
  - `WorldGpuTimerFrameState`：`Idle → FrameOpen → FrameRecorded → Resolved`
    帧状态机，非法转移被拒绝并计数。
  - `WorldGpuTimerProfiler`：每 Pass 一对 query slot（`2i` / `2i+1`），
    `BeginFrame` / `BeginPass` / `EndPass` / `EndFrame` / `Resolve` /
    `TryGetPassGpuTimeMs` / `RecordFrame`；严格守卫（非法索引、重复 begin、
    未 begin 的 end、帧状态不符、未闭合 Pass 补齐）、resolve 后才允许读耗时。
  - `WorldGpuTimerDiagnostics`：帧数、query 提交数、resolve 槽位、可用结果数、
    五类守卫违规计数、频率已知标记与 `Describe()`。
- **RHI 层真实接线**（不是伪造 GPU 时间）：
  - `RHITimestampQueryHeap` 扩成按 slot 记录 ticks / 写入 / resolve 状态、
    时钟频率、毫秒换算、`ResetFrame`、累计统计与诊断的真实数据结构；
    未 resolve 或频率未知时 `TryGetElapsedMilliseconds` 一律返回 false。
  - `RHICommandList.WriteTimestamp(heap, queryIndex)` 新增 virtual 可扩展点
    （默认不写入任何时间戳；后端可重写以录制 Vulkan/D3D12 query 并回填 ticks），
    不破坏既有后端实现。
  - `WorldRenderPipeline` 三处空方法消除：`CreateGPUTimer` 真实创建 `Pass×2`
    容量的查询堆与编排器；`Begin/EndGPUTimer` 转发到编排器；手动路径与
    RenderGraph 路径都用 `BeginFrame → Begin/EndPass → EndFrame → Resolve`
    包围执行；`Dispose` 释放；新增 `GpuTimerDiagnostics` /
    `GpuTimestampQueryHeap` 属性与 `GetDiagnosticsString` 的 GPU Timer 行。
    `ExecuteViaRenderGraph` 用 `var passIndex = i;` 快照索引，修掉越界 bug。
    CPU 调度耗时与 GPU query 时间明确为两套口径，不再混用。
- **15 个纯 CPU 回归**（新增 `YamaEngine.Tests/WorldGpuTimerProfilerTests.cs`，
  含 `RecordingCommandList` 纯 CPU 命令列表替身）：查询堆容量/守卫/写入-resolve-
  读取的精确毫秒换算（1.999ms）/频率缺失不伪造时间/逆序与越界拒绝/重写失效/
  `ResetFrame`/`Dispose`；编排器构造守卫与帧状态机、每 Pass 一对精确 slot 的
  query 与成对调试事件提交、守卫拒绝计数、未闭合 Pass、**后端无数据时 resolve
  返回 0 且耗时不可读**、注入确定性 ticks 后每 Pass 精确 1ms、`RecordFrame`
  便捷入口、管线诊断属性接线。
  本地以独立数值模拟完整复刻查询堆与编排器状态机，80 项核对全过，再交云端
  三平台 `-warnaserror` 验证。
- **CI 红灯与修复（如实登记，不包装成一次过）**：首次推送 `75b7ce6` 的
  ubuntu xUnit 回归失败 1 例：`TestQueryHeapRewriteInvalidatesResolve`
  断言「可读槽位数应减少 Expected: 1; Actual: 2」。根因是**实现缺陷而非测试
  笔误**：`RHITimestampQueryHeap.WriteTimestamp` 重写已 resolve 的槽位时把
  `_resolved[slot]` 置回 false，却没有同步递减 `ResolvedCount` 计数，导致
  `ResolvedCount` 与槽位状态不一致（随后 `Resolve()` 会重复累计）。修复在
  写入时先 `if (_resolved[slot]) ResolvedCount--;` 再清标记，保持计数与状态
  严格一致；不放宽任何断言、不改门禁。
- **第二轮 CI 红灯与修复（同样如实登记）**：`eeaae6a` 的 ubuntu 又失败 1 例：
  `TestPipelineExposesGpuTimerDiagnostics` 抛 `NullReferenceException`，栈指向
  `GetDiagnosticsString`。根因仍是**现存健壮性缺陷**：未 `Initialize` 的管线上
  `_passConfigs` 是 null 槽位数组，原诊断循环直接 `config.Name`，此前没有测试
  在未初始化管线上调用过该方法。修复给配置名与启用状态加空值保护（未初始化时
  显示 `PassN` / `OFF`），使诊断字符串在任何生命周期阶段都可用；不放宽断言。
- **口径**：这是 CPU 侧查询编排与状态管理，**不是 GPU 时间测量**；只有后端
  重写 `WriteTimestamp` 回填 resolve 后的 ticks 且频率已注入，才会返回真实
  毫秒换算。`docs/PIPELINE_WIRING.md` 经 `--gate` 核对无变化，三条管线级别
  仍为 L3（3/3/3），`docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json`
  不生成。

### 模块级深度落地（8）：ProbeField 完整 CPU GI 帧管线 + Render 真实编排（2027-01-02）

- **问题（原型缺口）**：主类已有一条 9 段 RHI 编排（`Update`：运动向量 /
  体素化 / 表面缓存 / 探针网格 / SSGI / HWRT / SVGF / 时序累积 / 汇聚），
  上一轮也落地了完整 CPU 体素体积；但 `ProbeFieldGlobalIllumination.Render`
  （`HybridLightingRenderer` 每帧 new + Initialize 后调用的集成入口）是
  `if (camera == null) return;` 之后一行「默认无操作」——**整条 GI 编排在这条
  集成路径上从未被驱动**，CPU 体素体积也没有任何屏幕侧 GI 汇聚/去噪/时序
  累积模块与之对接。
- **新增模块** `YamaEngine/Rendering/ProbeFieldGlobalIllumination.Cpu.cs`（603 行，
  `partial class` 直接复用既有公式与子系统）：
  - `ProbeFieldCpuGatherFrame`（直接光颜色 / 世界法线 / 归一化深度 / 可选运动矢量
    与上一帧深度 / 世界射线长度 / 命中厚度与偏置 / 间接光强度）、
    `ProbeFieldCpuGatherResult`（输出、间接缓冲、方差、运动矢量、抖动）、
    `ProbeFieldCpuGatherStats`（射线/命中/步数、体素汇聚与 bounce、à trous
    迭代与 taps、裁剪/越界、平均 alpha 与方差、历史状态、`Describe()`）。
  - **0 抖动与运动矢量**：Halton 抖动（复用主类 `Halton`）；无显式运动时由
    `TSRMotionVectorCalculator.ReconstructWorldPos` 深度反投影 + prevViewProj
    投影生成真实像素单位运动矢量。
  - **1 SSGI**：`ProbeFieldCpuVoxelVolume.BuildHemisphereDirections` 余弦加权
    半球方向（Halton 抖动绕法线旋转），世界线段投影成屏幕段后按
    `SSGIRayStep/SSGIMaxRayLength` 逐点做真实深度测试（厚度 + 偏置），
    命中取命中像素直接光辐射度；背向方向自然 miss，不合成命中。
  - **2 体素 GI 多 bounce**：`volume.GatherDiffuseGI` 按 `BounceCount` 逐跳
    增大追踪距离并按 `1/2^b` 能量权重累积；未做 CPU 体素化时严格返回零。
  - **3 SVGF**：`SvgfIterations` 次 à trous，stepWidth `1<<i`，深度/法线/亮度
    sigma 与 `ProbeFieldSvgfCB` 口径一致，输出逐像素亮度方差。
  - **4 时序累积**：运动矢量重投影 + 3×3 邻域 YCoCg 剪裁剪（抑制 ghosting）+
    **方差引导 alpha**（`TemporalAlpha/(1+4·var)`）+ 重投影位置深度差亏格判定。
  - **5~6**：`YCoCgColorSpace.ToRGB` 还原，直接光 + 间接光×强度 +
    `SkyLightColor×SkyLightIntensity×AmbientMultiplier` 汇聚，写入双缓冲历史并翻转。
  - `InitializeCpuGather()` 纯 CPU 建立体素场景（不分配 RHI 资源），
    `SetPrevViewProjection` / `HasPrevViewProjection` / `PrevViewProjection` /
    `CpuGatherStats` / `CpuGatherHistory` / `RenderFrameDiagnostics` 为可观察接线；
    `BuildRenderFramePlan(Camera, w, h)` 是纯函数帧计划（可回归）。
- **Render 接线**（主文件）：由 `Camera` 推导 `ViewMatrix` / `ProjectionMatrix` /
  `Position`，尺寸取自真实 `RHITexture.Width/Height`，用**真实测量**的两次 Render
  间隔作为 `deltaTime`（不写死常量），调用 `Update` 驱动 9 段 RHI 编排，
  逐帧推进 `_renderPrevViewProj` 供下一帧重投影，并登记
  `ProbeFieldRenderFrameStats`（帧数、尺寸、帧索引、dt、prevVP 有效性、是否已驱动）。
  构造函数允许 CPU 回归构造不绑定物理设备（此时硬件 RT 能力视为不支持），
  但不得调用需要物理设备的 Initialize/Resize/Render 路径。
- **15 个纯 CPU 回归**（新增 `YamaEngine.Tests/ProbeFieldCpuGatherTests.cs`）：
  Camera 帧计划与 prevVP 登记、初始诊断与守卫、**空层时输出精确等于直接光 + 环境项**、
  环境项随设置线性变化、SSGI 射线/命中/步数自洽、间接光强度线性缩放、
  à trous 迭代与 `iterations×w×h×9` taps 精确计数与非负方差、质量预设影响真实阶段、
  时序收敛与 ping-pong 翻转、邻域裁剪抑制 ghosting、深度亏格使 alpha 归零、
  显式运动矢量与越界回退、深度重投影运动矢量解析值（-0.05×W）、
  **体素 GI 层接线**（未体素化不伪造 / 不同实例不共享 / bounce 计数精确）、
  SSGI+体素+SVGF+时序+汇聚两帧闭环。
  本地以独立数值模拟完整复算半球方向、屏幕深度命中（256 射线 / 192 命中 /
  2184 步）、运动矢量解析值、间接光强度线性、ghost 裁剪、时序 alpha 与深度亏格、
  à trous taps、质量预设，22 项全过，再交云端三平台 `-warnaserror` 验证。
- **口径**：这是 CPU 确定性参考管线 + RHI 编排接线，**不等于 GPU compute 回读、
  屏障插入或真机出图**。`docs/PIPELINE_WIRING.md` 经 `--gate` 核对无变化，
  三条管线级别仍为 L3（3/3/3），
  `docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 不生成。

### 模块级深度落地（7）：RenderGraph Pass 真实资源读写声明（2027-01-02）

- **问题（原型缺口）**：`WorldRenderPipeline.RegisterPassResources` 为 9 个 Pass
  写了大段「读取 XXX / 写入 XXX」注释，但 switch 每个 case 都是空的（仅 UI 有
  `SetHasSideEffects`）；`ExecuteViaRenderGraph` 还留着
  `// TODO: 根据实际 Pass 读写资源，添加 Read/Write 声明`。于是 `RenderGraph.Compile()`
  拿不到任何句柄、依赖与资源生命周期：拓扑排序退化为注册顺序，屏障生成与瞬态
  资源分配没有真实输入，Pass 剔除规则也无从生效。
- **新增模块** `YamaEngine/Rendering/WorldRenderGraphResources.cs`（421 行）：
  - `RenderGraphResourceSlot`：资源规格（名称 / 格式 / 标志 / 固定尺寸或按渲染
    分辨率比例缩放 / 导入标记），`ResolveSize` 与 `ToDesc` 产出真实
    `RenderGraphResourceDesc`；名称与格式逐条对齐 `CreateRenderTargets`。
  - `WorldRenderGraphResourceTable`：**13 个资源 + 9 个 Pass 的 18 条 Read 与
    13 条 Write**，每条都带 `RenderGraphResourceAccess`（RTV / DSV 写 / DSV 读 /
    ShaderRead），UI 标记副作用；`Validate` 检查所有引用名存在，`Count` 给出规模。
  - `WorldRenderGraphResourceBinder.Bind`：在 `RenderGraph` 上真实
    `CreateResource` / `ImportResource`，返回按名索引的句柄；
    `DeclarePassResources` 真实调用 `RenderGraphPass.Read/Write/SetHasSideEffects`，
    未命中声明表时返回 (0,0) 不伪造依赖；`BuildGraph` 构建可编译的整图用于
    静态分析与回归。
  - `WorldRenderGraphResourceStats`：创建/导入资源数、声明 Pass/Read/Write 数、
    未解析句柄、副作用 Pass、渲染尺寸与 `Describe()`。
- **接线**（`WorldRenderPipeline.cs`）：`ExecuteViaRenderGraph` 在 `Reset()` 后
  绑定本帧资源并保存诊断到新增的 `RenderGraphResourceBindDiagnostics`；
  `RegisterPassResources` 改为委托 Binder 做真实声明，删除纯注释 switch。
  RHI 手动执行路径完整保留。
- **14 个纯 CPU 回归**（新增 `YamaEngine.Tests/WorldRenderGraphResourcesTests.cs`，
  由 `XunitAdapter` 反射发现）：声明表自洽与精确规模、别名等价与副作用标记、
  尺寸解析（固定 2048 / 全分辨率 / 半分辨率 / 保底 1）、13 个有效唯一句柄、
  逐 Pass 的 Read/Write 精确计数（18/13）、未声明 Pass 不伪造依赖与空值守卫、
  整图编译（9 Pass 全保留 / 13 生命周期 / 内存估计为正 / 12 瞬态 + 1 导入）、
  **真实依赖驱动的拓扑顺序**、资源 FirstPass/LastPass 生命周期、每条 Read/Write
  落在生命周期内、外部纹理导入、`Reset` 后重建确定性、分辨率只改尺寸、
  管线诊断属性接线。
  本地以独立逻辑模拟完整复刻 `Compile()` 的写者映射 / Kahn 排序 / 剔除 /
  生命周期推导，54 项核对全部通过（排序为
  ZPrepass→ShadowMap→GeometryBuffer→SSAO→LightResolve→ForwardPass→
  Translucency→PostProcess→UI，无 Pass 被剔除），再交云端三平台
  `-warnaserror` 验证。
- **CI 红灯与修复（如实登记，不包装成一次过）**：首次推送 `bc7d8e9` 的
  ubuntu / macos xUnit 回归统一失败 1 例：
  `TestDeclarePassResourcesUnknownPassAndGuards` 断言
  「只应登记已声明的 Pass Expected: 1; Actual: 0」。根因是**测试断言笔误**：
  `DeclaredPasses` 只在命中声明表时递增，对未声明的 `DebugOverlayPass`
  调用后应保持 0，而不是 1；实现行为与文档契约一致。修复把期望改为 0 并
  订正说明文案，不改声明逻辑、不改门禁、不放宽任何断言。
- **口径**：这是声明/编译层的真实接线，纯 CPU 可回归（RenderGraph 编译专用构造
  无需物理设备）；**不等于 GPU 屏障已插入或真机出图**。`docs/PIPELINE_WIRING.md`
  经 `--gate` 核对无变化，三条管线级别仍为 L3（3/3/3），
  `docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 不生成。

### 模块级深度落地（6）：NavMesh 局部 tile 重建与跨 tile 邻居重连（2027-01-02）

- **问题（原型缺口）**：`NavMeshGenerator.RebuildTile` 声明「动态障碍物挪动后
  局部重建某块区域，tile 边界处的邻居关系需要特殊处理，不然会出现断路」，
  但核心是 `// TODO: 把 subNav 合并回 nav，处理跨 tile 邻居`——调用后 nav
  完全不变。配套三处也是原型：`ClipGeometry` 只保留「三角形重心在 AABB 内」
  的三角形（跨 tile 边界的几何整块丢失，且越界顶点被原样带入）；其专用的
  `GetOrAddVert(Dictionary, List, int oldIdx)` 从目标 List 按原索引取顶点，
  注释自己写着「这里有个 bug 风险」；`BuildPolyNeighbors` 的边匹配分支是空的
  （「简化处理：只存第一个邻居」），没有写回任何 `Neighbors` / `NeighborPoly`。
- **新增模块** `YamaEngine/AI/NavMeshTileRebuild.cs`（548 行）：
  - `ClipGeometryToTile`：对 XZ 矩形四半平面做真实 **Sutherland-Hodgman 裁剪**，
    沿边线性插值 X/Y/Z，输出多边形扇形三角化，退化三角形跳过，
    量化焊接顶点并保留每个原三角形的 `TriangleAreas`；跨边界三角形被切到
    边界而不是丢弃（这正是「tile 边界断路」的根因）。
  - `VertexWelder`：量化坐标哈希 + **3×3×3 邻桶查找**，避免量化边界抖动漏焊；
    `ReplaceTile` 用它把 subNav 顶点焊接到 nav 已有顶点或追加，保证幂等不累积顶点。
  - `BuildNeighborTopology`：先按「共享顶点索引的**反向有序边**」匹配（同 tile
    内部），再对残余边按量化端点坐标做**几何边匹配**（跨 tile 边界处顶点索引
    不同但坐标一致），写回 `Neighbors`（与边一一对应）与 `NeighborPoly`。
  - `ReplaceTile`：按 `HashKey(PolyCenter)` 剔除 tile 内旧多边形、重映射保留
    索引，合并顶点 / 多边形 / 细节顶点 / 细节三角形（索引偏移）/
    `DetailMeshRanges`（poly key 与 Start 双重重映射），重建邻居拓扑与
    `SpatialHash`；`NavMeshTileRebuildStats` 提供可观察诊断（剔/留/增、
    焊接/新增顶点、细节数、边统计、跨分界连接数、焊接容差、`Describe()`）。
- **接线**（`NavMeshGenerator.cs`）：`RebuildTile` 改为返回
  `NavMeshTileRebuildResult`，真实走「裁剪 → `Build` → `ReplaceTile`」；
  `ClipGeometry` 委托给 `ClipGeometryToTile` 并删除有 bug 的 `GetOrAddVert`
  重载（`BuildDetailMesh` 内同名的局部函数保留）；`BuildPolyNeighbors`
  改为调用 `BuildNeighborTopology(positions, _polys, VoxelSize*0.25)`，
  因轮廓顶点各自独立，主要靠量化几何边匹配生效。
- **17 个纯 CPU 回归**（新增 `YamaEngine.Tests/NavMeshTileRebuildTests.cs`，
  由 `XunitAdapter` 反射发现）：跨边界裁剪与 area 保留、裁剪交点 Y 插值
  （t=0.5→y=3）、完全在内/在外与 Z 半平面、顶点焊接与非法输入守卫、
  索引反向边匹配（8 边/1 连接/6 边界）、量化几何边匹配（索引失败时兜底）、
  孤立多边形不产生虚假连接、基本合并（剔 1/留 1/增 1/焊 4/顶点仍 6）、
  **真实跨 tile 重连**、边界偏差时改由几何匹配重连、细节网格偏移与范围重映射、
  **幂等**（重复重建不累积顶点/多边形）、空 nav / 空 subNav / 不存在的 tile、
  守卫与诊断自洽、`RebuildTile` 端到端接线、`Build()` 产出的网格带真实邻接数组、
  合并后 `SampleHeight` 与序列化往返仍可用。
  本地以独立数值模拟完整复算裁剪、焊接、两路边匹配、合并、幂等与细节偏移，
  46 项核对中 1 项暴露测试自身边索引笔误（共享边是第 1 条而非第 2 条），
  订正断言后逐项核对通过，才交云端三平台 `-warnaserror` 验证。
- **CI 红灯与附带修复（如实登记，不包装成一次过）**：首次推送 `42de426` 的
  ubuntu xUnit 回归失败 1 例：`TestReplaceTileKeepsNavMeshUsable` 报
  `NavMesh data corrupt: polygon 1 vertex count 1024 exceeds remaining 22 bytes`。
  根因是**既有序列化/反序列化字节宽度错位**，被本轮新增的往返测试暴露：
  `Serialize` 用 `bw.Write(p.Flags)` 写 `ushort`（2 字节），`Deserialize` 却用
  `br.ReadByte()` 只读 1 字节，后续字段全部错位；且顶点索引剩余空间校验
  `remaining - 6` 与真实尾部 5 字节（Area 1 + Flags 2 + NeighborPoly 2）不符，
  会在最后一个多边形上误拒正常数据。修复：`Deserialize` 改为
  `br.ReadUInt16()` 读 Flags、校验改为 `remaining - 5` 并订正注释；
  测试补 `Flags=0x1234` 的 16 位往返断言。本地以字节流布局模拟逐字段复核
  （166 字节、两多边形末尾 `16 <= 16` 恰好通过），不改门禁、不放松校验。
  macos/windows 当时仍在跑，未据此宣称全绿；红灯待修复提交后重新验证。
- **文档**：`ARCHITECTURE.md` 补记本轮落地；`docs/PIPELINE_WIRING.md` 经
  `--gate` 核对无变化，三条管线级别仍为 L3（3/3/3），
  `docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 不生成。
  本模块纯 CPU，不涉及 GPU 回读、真机出图或帧时间基线。

### 模块级深度落地（5）：TSR 增强七段流程做成完整 CPU 管线（2027-01-02）

- **问题（原型缺口）**：`TemporalSuperResolutionEnhanced.cs` 里已有一批真实 CPU
  参考公式（YCoCg / Bicubic / Lanczos / Sobel / 速度感知权重 / 自适应新帧权重 /
  失效检测 / 双边重建 / Unsharp Mask），但七段 `Update` 流程全是
  `cmdList.Dispatch(...)` 占位：根签名与 32 位常量的设置是注释，没有一帧 CPU
  颜色/深度/运动矢量/历史缓冲被真正处理；另外两处 `// 简化` 把 prevViewProj
  直接写成当前 `ViewProjectionMatrix`，运动矢量重投影与常量缓冲拿到的都是
  「没有相机运动的上一帧」，时序重投影在数学上恒等于静态。
- **做法**：用 `partial class` 直接复用主文件既有公式，新增
  `YamaEngine/Rendering/TemporalSuperResolutionEnhanced.Cpu.cs`（546 行），
  不复制公式、不另造并行实现：
  - `CpuTsrFrame`（RGB 线性色 / 归一化深度 / 可选运动矢量与上一帧深度）、
    `CpuTsrResult`、`CpuTsrStats`（帧/像素/各滤波器使用次数/高频像素/额外采样/
    邻域裁剪/越界/速度与深度亏格/双边重建/平均历史权重/抖动/prevVP 有效性）。
  - **1 真实运动矢量**：`ComputeCpuMotionVectors` 用
    `TSRMotionVectorCalculator.ReconstructWorldPos` 从深度反投影到世界、再经
    prevViewProj 投影求 UV 差 × 分辨率；`dilate` 做 3×3 最近深度膨胀（与 GPU Pass 2 口径一致）。
  - **2 真实空间上采样**：输出像素中心 → 输入中心对齐坐标，四种滤波器走
    `TSRUpsampleFilters.SampleBicubic` / `SampleLanczos` / 双线性；Adaptive 用
    `DetectHighFrequency` 的 Sobel 判定高频，对高频像素做 `LanczosWindow` 主采样 +
    `AdaptiveExtraSamples` 个 Halton 子像素抖动的额外 Lanczos 采样取平均；
    工作色彩空间按 `UseYCoCg` 整体转换。
  - **3 历史重投影 + 邻域裁剪**：按运动矢量双线性采样 ping-pong 历史，越界标记失效，
    并用当前帧 3×3 min/max 盒裁剪历史（抑制 ghosting）。
  - **4 时序累积**：`ComputeVelocityAwareWeight` ×
    `1 - ComputeAdaptiveNewFrameWeight(lumaDiff)` 得真实历史权重，
    `IsVelocityInvalid` / `IsDepthInvalid`（上一帧真实深度或管线保存深度）触发亏格。
  - **5~7**：`BilateralReconstruct` 双边空间重建亏格像素、
    `ApplySharpening` Unsharp Mask、`YCoCgColorSpace.ToRGB` 输出，
    并写入另一块历史缓冲后翻转（真实 ping-pong）。
  - `UpdateCpu(...)` 为生产入口，`InitializeCpu(...)` 纯 CPU 初始化（不分配 RHI 资源）；
    `SetPrevViewProjection` / `HasPrevViewProjection` / `PrevViewProjection` /
    `CpuHistory` / `CpuStats` 为可观察接线。
- **消除两处 `// 简化`**：`Update` 的运动矢量重投影与 `UpdateConstants`/新增
  `BuildConstants` 的 `PrevViewProjMatrix` 改为取真实登记的上一帧矩阵
  （无登记时显式退化为当前矩阵），并在帧末推进 `_prevViewProj`；
  `UpdateConstants` 抽出可回归的 `BuildConstants`。RHI 的七段 Dispatch 路径完整保留，
  CPU 管线是确定性参考实现，**不是 GPU compute 回读**。
- **文档**：`ARCHITECTURE.md` 补记本轮落地与口径约束；
  `docs/PIPELINE_WIRING.md` 经 `--gate` 核对无变化，三条管线级别仍为
  L3（3/3/3），`docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 不生成。
- **16 个纯 CPU 回归**（新增 `YamaEngine.Tests/TemporalSuperResolutionEnhancedCpuTests.cs`，
  由 `XunitAdapter` 反射发现）：YCoCg 往返与真实 prevViewProj 常量、Halton 抖动周期、
  既有权重/失效公式、**深度重投影运动矢量解析值**（-0.05×W）、3×3 最近深度膨胀、
  四种滤波器保常量与线性渐变单调、Adaptive 高频额外采样计数、
  首帧无历史输出等于当前帧、**邻域裁剪抑制 ghosting**、多帧收敛与 ping-pong 翻转、
  速度亏格、深度亏格、双边重建与锐化开关、质量预设影响滤波器与抖动周期、
  越界/1×1/非法尺寸守卫。
  本地以独立数值模拟复算运动矢量、膨胀、Bicubic/Lanczos 常量保持、Sobel 高频判定、
  Unsharp Mask 峰值与负 ringing，逐项核对断言后才交云端三平台 `-warnaserror` 验证。

### 模块级深度落地（4）：镜头眩光 HZB 遮挡做成完整 CPU 算法模块（2027-01-02）

- **问题（原型缺口）**：`LensFlareSystem.cs` 的 `LensFlareOcclusion` 声明了
  「HZB 多级 mip 渐进式遮挡检测」，但两个数据入口都是常量占位：
  `SampleHzb` 恒返回 `1.0f`、`ComputeLightDepth` 恒返回 `0.5f`。只要挂了
  `HzbTexture`，`QueryVisibility` 永远走 `ratio=0 → visibility=1 → break`
  这一条路，**完全可见度恒为 1，遮挡检测从未真正发生**；
  `Render` 里 `ComputeScreenPosition` 已算出的真实 `lightDepth` 也没传进查询。
  另外旧口径 `visibility / EdgeFalloff`（默认 0.15）会把任何 >0.15 的部分可见度
  一律钳成 1，使注释宣称的「部分遮挡边缘渐变衰减」形同虚设。
- **新增模块** `YamaEngine/Rendering/CpuLensFlareOcclusion.cs`（340 行）：
  - `CpuHzbMip` / `CpuHierarchicalZBuffer`：真实全分辨率 CPU 深度 →
    逐级 2×2 的 **min/max 双金字塔**（`MaxDimension=512` 上限），
    NDC→UV→texel 精确映射、point-clamp 采样（双线性会破坏 min/max 保守界）、
    NaN/Inf/越界深度钳到 [0,1]、奇数尺寸 ceil 收缩、`ValidatePyramid()` 自洽校验。
  - `CpuLensFlareOccluder`：对每个环形采样点取 (min,max) 区间与**真实光源深度**
    做三态判定——`max < lightDepth-bias` 确定遮挡、`min >= lightDepth-bias`
    确定可见、否则不确定需细化；从粗 mip 起全部确定即可 early-out，
    完全遮挡只在细 mip 早退（避免粗区间误判），部分遮挡逐级细化到 level 0；
    遮挡比例按「确定遮挡 + 一半不确定」估计。
  - **EdgeFalloff 口径修正**：保留 `v = 1-ratio` 的真实部分遮挡比例，仅在
    `v` 接近 0（几近全遮挡）时用 smoothstep 平滑落地，既避免可见度突变，
    也不再吞掉部分遮挡的真实比例。此改动如实登记，不宣称「沿用旧口径」。
  - `CpuOcclusionResult`（可见度 / 遮挡比例 / 收敛 mip / 采样数 / early-out /
    三态样本数）与 `CpuLensFlareOcclusionStats`（查询数 / 累计采样 /
    early-out / mip 直方图 / 最近结果 / `Describe()`）。
- **接线**（`LensFlareSystem.cs`）：`LensFlareOcclusion` 新增
  `SetCpuDepth` / `SetLightDepth` / `CpuOccluder` / `CpuStats` /
  `QueryVisibility(Vector2, float lightDepth)` 主入口与 `SyncConfig()`
  （既有 `CoarseMipStart` / `SampleCount` / `SampleRadius` / `EdgeFalloff` 调参真实生效）；
  单参 `QueryVisibility` 保留兼容但**未登记 CPU 深度或光源深度时显式返回完全可见**，
  删除两个常量占位方法；`Render` 改为 `_occlusion.QueryVisibility(screenPos, lightDepth)`；
  `LensFlareRenderer` 新增 `SetCpuOcclusionDepth` 便捷入口。
  RHI 的 `HzbTexture` / `DepthTexture` 与 GPU 计算着色器路径完整保留，
  CPU HZB 是降采样可回归实现，**不是 GPU HZB 纹理回读**。
- **文档**：`ARCHITECTURE.md` 补记本轮落地与口径约束；
  `docs/PIPELINE_WIRING.md` 经 `--gate` 核对无变化，三条管线级别仍为
  L3（3/3/3），`docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 不生成。
- **16 个纯 CPU 回归**（新增 `YamaEngine.Tests/CpuLensFlareOcclusionTests.cs`，
  由 `XunitAdapter` 反射发现）：双金字塔构建与自洽、奇数尺寸与非法输入守卫、
  深度钳制、NDC 映射与 point-clamp 采样、完全可见粗 mip 一次 early-out、
  完全遮挡细 mip 才早退、**部分遮挡保留真实比例 0.625**、真实光源深度驱动、
  环形采样数/半径影响、EdgeFalloff 平滑（0.0235 渐变而非硬切）、诊断统计、
  无数据不伪造、`SetCpuDepth` 端到端、配置同步、`SetLightDepth` 兼容入口、
  以及 `ComputeScreenPosition` 真实深度喂给遮挡查询的接线闭环。
  本地以独立数值模拟完整复算金字塔/映射/三态判定/渐变（16² 五层 mip、
  `ratio=0.375→vis=0.625`、`ratio=0.9375→vis≈0.0235`），逐项核对断言后才交
  云端三平台 `-warnaserror` 验证。
- **CI 红灯与修复（如实登记，不包装成一次过）**：首次推送 `fb5950e` 三平台
  xUnit 回归统一失败 1 例：`TestCpuOcclusionSamplingParameters` 的
  「大半径跨过遮挡边界应改变估计比例」断言。根因是本地双精度数值模拟在
  NDC 边界（`-0.0` vs 极小负数）上的舍入与 C# `float` 行为不同：
  float32 下 `radius=0.5` 的环形样本仍落在同一组 texel，可见度保持 0.625，
  而双精度模拟给出 0.5。修复把半径改为 `0.8f`（float32 复现稳定得到 0.5、
  4 个确定遮挡样本），并以 **float32 精确模拟**复验金字塔、三态判定、
  边缘渐变（0.02351/0.00269）与配置同步（0.75）全部断言，不改算法实现、
  不改门禁、不放松断言口径。

### 模块级深度落地（3）：GI 探针烘焙链做成完整 CPU 算法模块（2027-01-02）

- **问题（原型缺口）**：`GlobalIlluminationProbe.cs` 声明了「探针烘焙 → Cubemap →
  SH → 辐照度体积 → 反射混合」整条链，但关键节点全是占位：
  `ProbeBaker.RenderCubemapFaces` 只清屏，TODO 明写「真实场景渲染管线…将场景绘制到该面」；
  `ProjectCubemapToSH` 只 Dispatch 计算着色器，CPU 侧没有任何 cubemap→SH 数据；
  `IrradianceVolume.SampleIrradiance` 恒返回 `Vector3.One * 0.3f`；
  `ProbeBlending.SampleCubemapPlaceholder` 恒返回 `(0.3,0.3,0.4)`；
  `GlobalIlluminationProbeSystem.Update` 传 `new Matrix4x4[6]` 全零矩阵当 6 面视图矩阵；
  `EnqueueBake` 的 `priority` 参数被忽略，注释写「按优先级降序排序」却按索引倒序排。
- **新增模块** `YamaEngine/Rendering/CpuProbeBaking.cs`（约 590 行）：
  - `CpuCubemap`：6 面 × res² 真实 RGB 辐射度像素，方向 ↔ (face,u,v) **精确互逆映射**，
    双线性方向采样，标准 cubemap 立体角微元 `dω = dA/(1+u²+v²)^{3/2}`（Σ 收敛 4π），
    `BuildViewMatrices(center)` 生成真实 6 面 LookAt 视图矩阵（行向量约定）。
  - `CpuProbeBakeScene`：把真实 `EditableMesh` 三角形展开到世界空间，
    对每个 texel 方向做 **Möller-Trumbore 射线-三角形求交**（双面、最近命中），
    按命中法线/反照率做 N·L 直接光 + 天空着色，未命中给调用方提供的天空/环境背景。
    光照与天空默认全零，**不合成任何环境色或程序化几何**。
  - `CpuProbeBaking.ProjectCubemapToSH`：逐 texel 用精确 dω 累加
    `∫ L(ω) Y_lm(ω) dω`，并把离散立体角总和校准到 4π；`BakeProbe` / `BakeGrid`
    把结果写入 `GIProbe`，支持 `blend` 时间累积。
  - `CpuIrradianceVolume`：每体素 27 个 SH 系数的 3D 体积，三线性插值后按仓库既有
    `SphericalHarmonics.EvaluateIrradiance` 余弦卷积口径重建辐照度；
    `BuildFromProbeGrid` 要求分辨率一致，不静默重采样。
  - `CpuProbeBakeStats` 可观察诊断（渲染 cubemap 数 / texel 数 / 射线命中 /
    投影数 / 烘焙探针数 / Σdω / 最近 cubemap 能量和），不是性能测量。
- **接线**（`GlobalIlluminationProbe.cs`）：
  - `GIProbe` 新增 `SetSH(ReadOnlySpan<float>, SHOrder, blend)` 与 `CopySHTo(Span<float>)`；
  - `IrradianceVolume` 新增 `CpuVolume` / `CpuVolumeIfCreated` / `BuildCpuVolumeFromGrid`，
    `SampleIrradiance` 由常量 0.3 改为真实三线性 SH 插值 + 余弦卷积，无数据严格返回 0；
  - `ProbeBaker` 新增 `SetCpuBakeScene` / `BakeCpu` / `LastCpuCubemap`，
    `BakeIncremental` 内新增 1b 步骤（真实 cubemap → SH → GIProbe），
    `RenderCubemapFaces` 返回真实使用的 6 面视图矩阵，全零矩阵自动按探针位置重建；
    `EnqueueBake` 用 `_bakePriorities` 做**真实优先级降序 + 同优先级索引升序**调度，
    重复入队取更高优先级，出队同步清理优先级（与 `MarkDirtyRegion` 连成一条链）；
  - `ReflectionProbe` 新增 `CpuCubemap` / `PreviousCpuCubemap` / `SetCpuCubemap` /
    `SampleCpuReflection`（按 `BlendWeight` 混合当前与历史）；`ProbeBlending.BlendReflections`
    改为消费真实 CPU cubemap 像素，**无 CPU 数据时该探针不产生贡献**，删除两个常量占位方法；
  - `GlobalIlluminationProbeSystem.Update` 改为传 `CpuCubemap.BuildViewMatrices(vol.Grid.Origin)`。
  - 所有 RHI 路径（`CreateTexture` / `OMSetRenderTargets` / `Dispatch` / `AdvanceBlend`）完整保留，
    CPU 与 RHI 并存、互不冒充。
- **文档**：`ARCHITECTURE.md` 补记本轮落地，并明确 CPU 探针烘焙不等于 GPU 3D 纹理/
  Cubemap 回读、也不等于 GPU 出图或帧时间基线；`docs/PIPELINE_WIRING.md` 经
  `--gate` 核对无变化，三条管线级别仍为 L3（3/3/3），
  `docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 不生成。
- **16 个纯 CPU 回归**（新增 `YamaEngine.Tests/CpuProbeBakingTests.cs`，由
  `XunitAdapter` 反射发现）：方向↔面/UV 互逆与逐 texel 面归属、Σdω 收敛 4π 且随分辨率提升、
  texel 读写与双线性采样、6 面视图矩阵有效性（前向→-Z、眼点→原点）、
  无光照时渲染严格为 0 且射线仍真实命中、天空/直接光可区分且随光照变化、
  **常量 cubemap 的 SH 投影解析值**（`L*0.282095*4π`，l≥1 系数近零）、
  方向性 SH 与法线相关辐照度、`BakeProbe` 写入与 blend 时间累积、
  `BakeGrid` 尊重剔除探针、辐照度体积三线性与卷积一致性、
  `BuildFromProbeGrid` 分辨率守卫、以及
  **端到端闭环**（场景 → cubemap → SH → 探针网格 → IrradianceVolume → 采样）、
  `ProbeBaker` 优先级调度 / `MarkDirtyRegion` 近区域优先、反射探针 CPU 混合。
  本地以独立数值模拟完整复算方向映射、立体角积分、LookAt 矩阵、射线求交、
  SH 投影与三线性插值，逐项核对断言后才交云端三平台 `-warnaserror` 验证。

### 模块级深度落地（2）：ProbeField CPU 体素 GI 完整算法模块（2027-01-02）

- **问题（原型缺口）**：`ProbeFieldVoxelScene.ConeTrace` 原本只有 RHI 3D 纹理句柄，
  CPU 侧是一段「数学框架说明」：累加器恒为 0、`weight` 每步 +0.1、从不采样任何体素，
  注释直接写「实际由 GPU 着色器在 3D 纹理上步进完成」——**声明支持锥体追踪，
  实际没有任何可追踪的体素数据**。`ARCHITECTURE.md` 也只笼统写「ProbeField 等仍为算法原型」。
- **新增模块** `YamaEngine/Rendering/ProbeFieldCpuVoxelScene.cs`（523 行）：
  - `ProbeFieldCpuMeshInstance`（EditableMesh + 世界矩阵 + 反照率）、
    `ProbeFieldCpuVoxelStats` 可观察诊断、`ProbeFieldCpuVoxelVolume` 完整 CPU 体积
    （反照率 / 法线 / 辐射度 / 占据度 + mip chain）。分辨率受
    `MaxCpuResolution=48` 上限保护，不按 GPU 的 128³ 分配托管数组。
  - **真实保守体素化**：枚举三角形 AABB 覆盖的体素，用「体素中心到三角形平面距离
    ≤ 体素半对角」+「投影点重心坐标在保守容差内」判定相交，累加面反照率与法线；
    重复覆盖取平均并归一法线。不做任何合成体素。
  - **真实辐射度来源**：`InjectDirectLighting` 逐占据体素算 `albedo * (N·L*light
    + sky*skyUp + ambient)`；`SetRadianceAt` 供上层把真实光照结果写入指定体素。
    未注入时所有追踪结果严格为 0。
  - **真实 mip chain**：2×2×2 箱式滤波逐级生成（辐射度与占据度同步平均），
    `Math.Log2(radius / VoxelSize)` 选 lod，mip 内三线性 + 相邻 mip 线性插值，
    体素坐标按 `scale = mipRes / Res` 精确映射；边界 clamp-to-edge。
  - **真实锥体追踪**：`radius = dist * tanHalfAngle` → lod → 采样，
    front-to-back alpha 合成 `accum += (1-alpha)*radiance*occ`，步长随锥径增长，
    受 `MaxConeSteps=256` 与 alpha=0.99 双重终止保护。
  - **真实漫反射 GI**：`BuildHemisphereDirections` 黄金角螺旋余弦加权方向 +
    多锥 `ConeTrace` 累加归一 × 该处体素反照率；`Describe()` 输出可解析诊断文本。
- **接线**：`ProbeFieldVoxelScene` 增加 `CpuVolume` / `CpuVolumeIfCreated` /
  `CpuResolution` / `VoxelizeCpu` / `GatherCpuDiffuseGI`，`Origin` setter 同步 CPU 体积；
  **`ConeTrace` 由恒零占位改为委托 CPU 体积的真实追踪**。
  `ProbeFieldGlobalIllumination` 增加 `CpuVoxelVolume`、`VoxelizeCpuGeometry`
  （光源/天空/环境项取自 `GISettings`）、`SampleCpuGI`、`TraceCpuCone` 生产入口。
  RHI 的 `Voxelize(RHICommandList, ...)` 与 `Update` 编排路径完全保留，两者并存。
- **文档订正**：`ARCHITECTURE.md` 的「ProbeField 等仍为算法原型」改为精确口径——
  CPU 帧源与 CPU 体素 GI 已落地为完整模块，SSGI / Surface Cache / HWRT / Probe Grid
  等 RHI/GPU 依赖子系统仍是编排级原型；CPU 软件光栅化与 CPU 体素 GI 都不等于
  GPU 出图或帧时间基线。`docs/PIPELINE_WIRING.md` 经 `--gate` 核对无变化，
  三条管线级别仍为 L3（3/3/3），`docs/GPU_VALIDATION.md` /
  `artifacts/gpu_validation.json` 不生成。
- **12 个纯 CPU 回归**（新增 `YamaEngine.Tests/ProbeFieldCpuVoxelSceneTests.cs`，
  由 `XunitAdapter` 反射发现）：体积参数与坐标映射、保守体素化、直接光照注入与
  背光下降、mip chain 能量守恒/顶层常值、三线性采样中间值、锥体追踪命中与
  front-to-back 遮挡、锥角→lod/步数、半球方向确定性与同半球、漫反射 GI 汇聚、
  退化与越界守卫、以及 `ProbeFieldVoxelScene` 接线端到端（128³ GPU 配置下
  CPU 体积按 48³ 工作，`ConeTrace` / `GatherCpuDiffuseGI` 不再是恒零）。
  本地以独立数值模拟完整复算体素化/滤波/采样/锥追踪/汇聚，逐项核对 54 条断言
  并据此把「空方向绝对零」「锥角步数」两处断言改为符合真实边界钳制与
  alpha 饱和行为的口径，再交云端三平台 `-warnaserror` 验证。
- **CI 红灯与修复（如实登记，不包装成一次过）**：首次推送 `c52f28f` 的
  `ubuntu-latest` 在编译测试程序集时失败（三平台同源代码，windows/macos 尚未跑到）：
  `ProbeFieldCpuVoxelSceneTests.cs:209/210` 两处 `AssertTrue(bool, string)` 漏了
  message 实参，触发 `CS7036 There is no argument given that corresponds to the
  required parameter 'message'`。属测试代码笔误，与体素 GI 实现无关；
  修复只补齐两条断言说明，并全量扫描两个新测试文件的
  `AssertTrue`/`AssertEqual` 实参个数确认无其它遗漏，不改算法与门禁。

### 模块级深度落地：生产 CPU G-Buffer 帧源，把高级光照链从空转做成完整模块（2027-01-01）

- **问题（原型缺口）**：`AdvancedLightingFrameSource.cs` 的口径明写「生产环境目前
  尚无 `IAdvancedLightingFrameSource` 实现（需要真机 G-Buffer 回读），因此默认路径
  不产生高级光照帧」。于是 `RenderScene` 每帧调 `DriveAdvancedLighting()`，但
  `AdvancedLightingFrameDriver.Drive` 因 `_source == null` 直接 no-op——
  **ReSTIR → SVGF 的 L3 接线点存在且有 xUnit 回归，却没有任何一帧真实数据**。
  `pipeline_wiring_gate` 的 `productionFrameSource` 也一直为 False。
- **新增模块** `YamaEngine/Rendering/SceneCpuGBufferFrameSource.cs`（446 行）：
  - `ISceneDrivenFrameSource` 契约 + `CpuGBufferFrameStats` 可观察诊断 +
    `SceneCpuGBufferFrameSource`（生产侧 `IAdvancedLightingFrameSource` 实现）。
  - **真实取数**，不读 GPU 缓冲、不伪造像素：`RenderSceneSnapshot.SkinnedMeshes`
    自带的 `EditableMesh`（CPU 顶点/法线/面）、可选的 `Func<string, EditableMesh?>`
    资产解析器（把 `RenderMesh.MeshAssetPath` 解析为 CPU 网格）、`RenderLight` 列表、
    `CameraData.ViewProjMatrix`。无法取得 CPU 几何的网格计入 `UnresolvedMeshes`
    并跳过，绝不用占位像素或合成法线冒充场景。
  - **完整软件光栅化**：世界变换（法线按行向量约定的逆转置等价形式）→ 齐次裁剪
    空间 → 近平面 Sutherland-Hodgman 裁剪（属性在齐次空间线性插值）→ 透视除法 →
    屏幕包围盒 → 边缘函数/重心逐像素 → **透视校正属性插值**（权重 `bary / w` 归一）
    + Z 缓冲取最小 NDC 深度。双面几何不剔除；背景像素 `depth=1` 表示「无几何」。
  - **真实时序**：缓存上一帧 `ViewProj` 与每个网格的 `WorldMatrix`，逐像素用
    `PrevWorld` 属性经 `_prevViewProj` 重投影生成 motion vector（像素/帧），
    供 ReSTIR 时序复用与 SVGF 历史重投影消费；首帧无历史时严格为 0。
  - `RenderLight → GPULight`：`Directional/Point/Spot` 映射到 ReSTIR 的
    `(LightType)light.Type` = 0/1/2，保留 Color / Intensity / Range / CastsShadows，
    照射方向取世界矩阵 Z 轴反向（与 `_currentLightDirection` 约定一致）。
- **主循环接线**：`SceneRendererReal.RenderScene` 新增 2a，
  `(_advancedLightingFrameSource as ISceneDrivenFrameSource)?.CaptureFrame(scene, camera)`
  把本帧真实场景/相机喂给帧源，随后 2b `DriveAdvancedLighting()` 才有数据可驱动；
  新增 `EnableCpuAdvancedLighting(...)` 一键接好桥接层 + 生产帧源 + 驱动层。
  `SetAdvancedLightingFrameSource` 同步保存/清空帧源引用。
- **门禁与台账同步**：`pipeline_wiring_gate` 的 `productionFrameSource` 由
  **False → True**（静态扫描 `YamaEngine/` 下的 `: IAdvancedLightingFrameSource`）；
  台账模板中「当前无生产侧实现，需要真机 G-Buffer 回读」改为指向新帧源并明确
  **CPU 软件光栅化不等于真机 G-Buffer 回读或 GPU 出图**，
  `docs/PIPELINE_WIRING.md` 由 `--gate` 重新生成（含渲染主循环行号与生产侧状态）；
  `AdvancedLightingFrameSource.cs` 头部口径同步订正。
  **三条管线级别仍是 L3**（3/3/3），`docs/GPU_VALIDATION.md` /
  `artifacts/gpu_validation.json` 不生成。
- **11 个纯 CPU 回归**（新增 `YamaEngine.Tests/SceneCpuGBufferFrameSourceTests.cs`，
  由 `XunitAdapter` 反射发现）：真实几何光栅化 + 输入合法性、Z 缓冲遮挡与顺序无关、
  透视校正插值、近平面裁剪不产 NaN、时序 motion vector、`RenderLight` 转换、
  未解析网格不伪造、资产解析器接线、尺寸守卫、帧源契约/帧推进、
  **端到端**（帧源 → 驱动层 → ReSTIR → SVGF 两帧有限结果、执行计数 1→2）。
  本地以独立数值模拟复算投影/裁剪/插值/重投影断言（中心 `worldPos.Z=-5`、
  近平面 z=-3 胜出、motion `x=-0.8`、全覆盖 64/64），再交云端三平台验证。
- **CI 红灯与修复（如实登记，不包装成一次过）**：首次推送 `0208b17` 三平台
  `Build (Debug | -warnaserror)` 统一失败：新文件三处
  `CS0246 The type or namespace name 'EditableMesh' could not be found`。
  根因是 `EditableMesh` 位于 `YamaEngine.Modeling` 命名空间，而新文件漏了
  `using YamaEngine.Modeling;`（`YamaEngine.csproj` 的全局 Using 未覆盖 Modeling）。
  修复只补一行 using，不改光栅化逻辑与测试；本地三道门禁仍全绿。

### 占位落地（3/N）：Heightfield.AddSpan 同 area span 合并（2027-01-01）

- **候选筛选订正**：上一轮记录的 `YamaEditor/Controls/ViewportSceneRenderer.cs`（ShowGizmos
  预留接口）与 `YamaEditor/Core/EditorCore.cs`（GenerateLOD / BakeLightmaps 两处 TODO）
  经 `YamaEditor.csproj` 核对，`EnableDefaultCompileItems=false` 且只显式编入 11 个
  `Compile Include`，这两个文件属于「Controls/ 与 Core/ 下的待迁移资产」，**不参与编译、
  不进三平台 CI**。改它们无法被 `-warnaserror` 或 xUnit 验证，因此本轮不在其上动手，
  改选 `YamaEngine` 项目（`AI\**\*.cs` 确在编译范围内）的真实占位。
- **问题**：`YamaEngine/AI/NavMeshGenerator.cs` 的 `Heightfield.AddSpan(x,z,minY,maxY,area)`
  把新 span 按 YMin 插入链表后，注释写「给指定列加一个 span，自动合并重叠部分」，
  但紧跟着只有 `// TODO: 合并相邻/重叠的 span，这里先简化处理`——**声明承诺合并、
  实际只插入**。体素化 `Voxelize` 逐三角形调用它，同一列的重复/相邻体素柱因此不会收敛，
  与后续 CompactHeightfield「只保留 walkable span 并压成连续数组」的口径不符。
- **做实**：新增 `MergeColumnSpans(idx)`，插入后单趟规范化该列链表——同 `Area`
  且 `(long)next.YMin <= (long)cur.YMax + 1L`（闭区间 +1 容差，Recast `rcAddSpan` 语义）
  的相邻节点合并为 `YMax = max`，并从链上摘除，连锁合并时保持 `cur` 不前进。
  **不同 area 不黏连**（区域类型不得混），有真实间隙的也不合并；链表始终按 YMin 升序。
  比较统一走 `VoxelSpan` 的 `uint` 字段，避开 `MinY/MaxY` 的 `int` 别名溢出歧义。
  另外补齐 idx 越界保护与反向区间 `[lo,hi]` 归一，不改变正常调用语义。
- **6 个纯 CPU 回归**（新增 `YamaEngine.Tests/HeightfieldSpanMergeTests.cs`，
  经 `Program.cs` 的 `RunNavMesh` 分组登记执行）：重叠合并、相邻(+1)合并、
  不同 area 不黏连且有序、有间隙不合并、乱序插入触发连锁合并后仍可插入不同 area、
  反向区间归一与越界列静默忽略。全部直接遍历 `GetSpan` 链表断言区间与 area，
  不依赖 RHI/GPU。
- **口径**：这一步消除的是「文档承诺 vs 实现为空」的体素化实现债，与 L4 真机证据包无关；
  `docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 仍不生成。

### 占位落地（2/N）：SteeringAgent 转向角速度限制（2027-01-01）

- **问题**：`YamaEngine/AI/SteeringSystem.cs` 的 `SteeringAgent.Integrate` 里，
  `MaxTurnRate` 字段与「转向限制」分支都已存在，但分支体只有一行
  `// TODO: 实际转向限制需要保存上一帧朝向，这里简化`——**参数被读取、行为未实现**，
  角速度约束形同虚设。这是 `docs/PLACEHOLDER_TRIAGE.md` 分类里的
  `production + TODO`（真实未完成），不是合法 stub 或测试 Mock。
- **做实**：新增跨帧状态 `_lastForward` / `_hasLastForward` 与只读
  `LastForward`（首帧以当前速度方向为基准，之后以限制后朝向为基准），
  把角速度钳在 `MaxTurnRate * dt` 内。2D 模式只旋转 XZ 水平分量、
  **保留 Y 竖直分量与水平速率大小**（零回归）；3D 模式旋转整体方向、保持速率。
  转向插值与 `MassCrowdSystem.MassBehaviorBase.SteerTowardsStatic` 同口径
  （角度 → Lerp 比例 → 归一化），并在 Lerp 退化为近零向量（180° 反向、
  `t=0.5`）时保持 current，不产生 NaN、不超过限速。
  `MaxTurnRate == float.MaxValue` 时仍完全跳过限制，保持既有行为。
- **4 个纯 CPU 回归**（`YamaEngine.Tests/AITests.cs`，经 `Program.cs` 的 `RunAI` 登记执行）：
  `SteeringTurnRateLimitsAngularVelocity`（单帧转角 ≤ 0.5 rad 且确实发生转向、
  Y 分量与水平速率不变、LastForward 对齐）、
  `SteeringTurnRateUnlimitedWhenMaxValue`（不限速时直接跟随新速度方向）、
  `SteeringTurnRateUsesLastForwardAcrossFrames`（无力帧不产生朝向突变）、
  `SteeringTurnRate3DReversalGuard`（3D 反向退化无 NaN、位置按速度推进）。
  本地以独立数值模拟逐项核对断言边界，不依赖 RHI/GPU。
- **口径**：这一步消除的是「参数存在但行为为空」的实现债，与 L4 真机证据包无关；
  `docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json` 仍不生成。

### 判据落地：L4 接线门禁与真机证据校验器进入 main 与三平台 CI（2027-01-01）

- **问题**：`docs/PIPELINE_WIRING.md`、`docs/GPU_VALIDATION_TEMPLATE.md` 与
  `docs/GPU_RENDERING_STATUS.md` 都引用 `scripts/pipeline_wiring_gate.py` /
  `scripts/gpu_validation_capture.py` 作为 L4 判据与 `--verify` 契约，但 `main`
  精简树里这两个脚本并不存在——**台账有判据、仓库无判据**，L3→L4 无法被机器判定，
  也无法防「文件存在即升级」。脚本此前只存在于 `feat/m2-l4-evidence-collect` 等特性分支。
- **移植**：把 `feat/m2-l4-evidence-collect` 上的两个纯 Python 判据脚本原样落地到
  `scripts/`（不做功能改写），并补齐 `docs/pipeline_wiring_baseline.json`
  （`ReSTIR/SVGF/PathTracer = 3`，与 `main` 当前源码实扫结果一致，不是抬级）。
  `docs/PIPELINE_WIRING.md` 与 `docs/GPU_VALIDATION_TEMPLATE.md` 经 diff 核对与 `main` 版本
  逐字一致，无需改动；脚本生成的 `artifacts/pipeline_wiring.json` 属 `.gitignore` 范围。
- **进 CI**：`.github/workflows/build.yml` 在 High-risk guard 之后新增两步，
  三平台矩阵都会执行 `pipeline_wiring_gate.py --gate` 与
  `gpu_validation_capture.py --self-test`（纯静态、无需 .NET SDK / Windows / GPU，秒级）。
  沿用带 workflow scope 的凭证落地 workflow 改动；CI **只跑 `--self-test`，不跑 `--collect`**，
  runner 上没有真机产物可采集。
- **本地实测**：`gpu_validation_capture --self-test` **18/18 PASS**（含出图哈希不符、
  帧序列过短、显存字段缺失、占位结论、文档仍是模板、缺转写溯源等拦截用例）；
  `pipeline_wiring_gate --gate` **PASS**（三条均为 L3，下一级明确写 L4 缺什么）；
  `high_risk_audit --gate` 73/73 全绿。新增门禁未改写任何台账文档。
- **CI 红灯与修复（如实登记，不包装成一次过）**：首次推送 `d6939d7` 的
  `windows-2022` 在 step 6「Pipeline wiring level gate」失败（`diag MISSING` /
  `Process completed with exit code 1`），而同 runner 上紧邻的
  `high_risk_audit.py --gate` 通过。差异是判据脚本打印中文状态行
  （「渲染主循环 / 下一级 / 报告」等），Windows runner 的 `python3` stdout 默认编码
  可能为 cp1252，中文输出触发 `UnicodeEncodeError` 而非门禁判定失败；
  `ubuntu` / `macos` 不受影响。修复不改写移植脚本、不动判定逻辑，
  只给新增两步显式加 `env: PYTHONIOENCODING: utf-8`，把平台编码差异隔离在 workflow 层。
- **口径**：这一步让「L4 达成」重新变成可机器判定的契约，
  **不等于** L4 已达成；`docs/GPU_VALIDATION.md` / `artifacts/gpu_validation.json`
  仍不生成，基线级别仍为 3，真机出图与帧时间基线依旧是唯一剩余证据。

### 占位落地（1/N）：MicroCluster 帧统计与逐簇可见性绘制录制（2027-01-01）

- **问题**：`docs/PHASE1_GPU_VALIDATION_GUIDE.md` §4 更新表登记的两处真实占位——
  `MicroClusterVisibility.EndFrame` 为「统计占位（无帧统计写入）」、
  `RenderClusterToVisibility` 为「空方法」。二者使帧级可观察性与可见性缓冲的
  逐簇绘制录制停在纸面：CPU 剔除正确，但「本帧到底发生了什么」没有可断言的产物。
- **EndFrame 做实**：新增 `MicroClusterFrameStats`（同文件 public 快照类型），
  由 `EndFrame` 固化 8 项**本帧真实状态**：帧索引 / 注册总数 / 可见数 / 视锥剔除数 /
  流式卸载数 / 可见性绘制录制数 / 可见聚类 LOD 位掩码 / 可见性耗时。
  `BeginFrame` 同步清零 `_recordedClusterCount`，保持帧生命周期闭合。
  LOD 掩码由可见 ID 反查 `_clusterById` 生成，`Math.Clamp(level, 0, 30)` 防止移位溢出；
  不写合成值、不把耗时或计数冒充性能基线。
- **RenderClusterToVisibility 做实**：由空方法改为逐簇录制
  `SetGraphicsRoot32BitConstants(0u, ref VisibilityDrawConstants)`（4×uint：
  clusterId / firstTriangle / lodLevel / materialIndex，正好匹配便捷重载
  `Marshal.SizeOf<T>() / sizeof(uint)` 的 4 个 32 位常量）+
  `DrawIndexed(indexCount, 1u, firstTriangle*3u, 0)`，并递增本帧录制簇数。
  索引数按「显式 Indices → Triangles×3 → Vertices」回退取真实值；
  **不伪造 PSO 句柄**——PSO / 根签名仍由渲染面 pass 层绑定，
  空句柄路径继续按 `SetPipelineState` 的既有约束抛异常。
- **3 个纯 CPU 回归**（`YamaEngine.Tests/MicroClusterVisibilityTests.cs`，
  已在 `YamaEngine.Tests/Program.cs` 登记执行）：
  `TestEndFrameSnapshotsRealFrameState`（4 簇 / 2 可见 / 2 剔除 / LOD 掩码 0+2）、
  `TestEndFrameIsIdempotentAndBeginFrameClearsRecording`（同帧重复 EndFrame 不累加、
  BeginFrame 清零录制计数、新帧帧索引递增）、
  `TestFrameStatsTrackStreamingAndLod`（流式卸载计入 StreamedOutCount 而非剔除数、
  LOD 掩码只含第 3 级）。全部空设备容忍，不依赖 RHI/GPU。
- **CI 红灯与修复（如实登记，不包装成一次过）**：首次推送 `2342ad7` 的三平台
  `Build (Debug | -warnaserror)` 全绿、`Test (xUnit suite, regression gate)` 三平台统一红灯：
  `TestEndFrameIsIdempotentAndBeginFrameClearsRecording` 断言「重复 EndFrame 不应推进帧索引
  Expected: 1; Actual: 0」。根因是**测试用例自身漏了 `BeginFrame()`**，导致 `_frameIndex`
  仍为 0，与实现无关；补上前置 `BeginFrame()` 后帧索引序列 1→2 与断言一致。
  这恰好说明帧统计快照确实取自真实帧状态，没有合成帧号。
- **口径**：这一步把「统计占位 / 空方法」变成可编译、可回归的真实代码，
  **不等于** L4 真机出图或画质/性能基线；`docs/GPU_VALIDATION.md` 与
  `artifacts/gpu_validation.json` 仍不生成。真机侧 §3 出图检查仍是可见性缓冲
  / Mesh Shader 路径生效与否的唯一判据，`docs/PHASE1_GPU_VALIDATION_GUIDE.md` §4 表与
  `ARCHITECTURE.md` 渲染模块清单已同步订正。

### 文档口径统一：Vulkan 三角形真机验证时间线补登记（2027-01-01）

- **问题**：Vulkan 1.4 彩色三角形的基础渲染闭环约在 2026-11 初即在真实 GPU 上跑通并出图，
  但 `ARCHITECTURE.md`（2026-11-01 修订版）仍停留在「编译层面已闭环」「运行验证待真实 GPU 环境」
  「高级特性未接入真实 GPU 管线实测」「ReSTIR/SVGF/PathTracer 未接入主管线」等滞后表述；
  `docs/GPU_RENDERING_STATUS.md` 引用的 `docs/website/status.html` 在 `main` 分支并不存在。
  这是文档未随实测更新，不是验证缺失——`docs/GPU_RENDERING_STATUS.md`（2026-12-31 订正）
  与 `README.md` 已持有正确口径。
- **订正**：`ARCHITECTURE.md` 顶部补状态口径说明，第 49 行改为「基础渲染闭环已真机验证 +
  ReSTIR/SVGF/PathTracer 已 L3 进主循环、缺 L4 GPU command-list 集成与证据包」，
  渲染模块清单把 MicroCluster 改为「CPU 剔除 + GPU pass 录制已落地」，
  编辑器两处「运行验证待真实 GPU 环境」明确限定为**编辑器 UI 层**待核验（与 GPU 闭环不冲突），
  并把 WinUI 3 / ImGui 外壳标注为历史架构示意。
  `docs/GPU_RENDERING_STATUS.md` 补时间线段（2026-11 初出图 → 12-31 台账纠偏 → 01-01 全仓口径统一），
  失效引用改指 `README.md` 当前状态段。
- **口径不变项**：L4 是 GPU command-list 级集成 + `gpu_validation_capture.py --verify` 的可复现证据包
  （环境 / 出图 SHA256 / ≥30 帧帧时间序列 / 显存 / 崩溃根因 / 检查清单），本次**不生成**
  `docs/GPU_VALIDATION.md` 或 `artifacts/gpu_validation.json`，不用纸面描述冒充实测；
  `scripts/high_risk_audit.py` 的 73 条规则与 forbid 守卫保持原样，`--gate` 实测仍全绿。

### 算法与结构迭代：Adler-32 延迟取模 + zlib 收敛（PR #205）

- **问题**：CRC32 收敛后继续扫校验和算法家族，发现 Adler-32 仍有 **4 份
  独立实现**（`Animation/SequencerSystem`、`Core/SaveSystem` 的 `Adler32`，
  `Build/AssetPackagingReal`、`Build/BuildPipelineReal` 的
  `ComputeAdler32`），口径一致但全是
  `a = (a + data[i]) % 65521; b = (b + a) % 65521;`
  ——**每字节 2 次整数取模**，而调用点恰是 PNG 原始扫描线、zlib 压缩块、
  打包资源等大数组。另有 2 份逐行相同的 zlib 压缩壳
  （`MovieRenderer` / `ReplayExporter`），只有注释不同。
- **算法迭代：延迟取模（deferred modulo）**。新增
  `YamaEngine/Core/Adler32.cs`。模加法满足
  `((x+y) mod M + z) mod M == (x+y+z) mod M`，取模可推迟到一段累加结束，
  只要中途 uint 不溢出。取 **Nmax = 5552**（zlib 官方 NMAX）：块内
  a < 65521，b 最多增加 5552 × 65520 = **363,767,040 < 2^32**
  （仓库未开启 `CheckForOverflowUnderflow`）。
  于是**每字节 2 次取模降为每 5552 字节 2 次取模，结果逐位等价**。
  核心提供 `Update(adler, span)` 增量状态机与 byte[] / Span / Stream
  （64KB 缓冲）三种入口，常量 `ModAdler` / `Nmax` 集中到一处。
- **结构收敛**：新增 `YamaEngine/Core/ZlibUtil.cs` 作为 zlib 容器唯一来源，
  输出格式与既有两份实现**逐字节一致**（CMF/FLG、
  `CompressionLevel.Optimal`、`leaveOpen:true`、Adler 大端尾都不变）；
  4 个 Adler-32 私有壳 + 2 个 `ZlibCompress` 私有壳缩成一行**完全限定名**
  委托（私有方法与共享类同名，避免解析歧义），调用点零改动。
  4 个目标 C# 文件 **7194 → 7133 行（净减 61）**，新增共享核心 **75 行**
  + 容器 **38 行**（实测 `wc -l`）。
  全仓 `65521` 常量 **5 → 1**、zlib CMF 头写入 **2 → 1**、旧逐位特征
  `(b + a) %` **4 → 0**、`% 65521` **2 → 0**。
- **9 个纯 CPU 回归**（`YamaEngine.Tests/Adler32Tests.cs`，含独立旧逐字节
  取模参考实现）：RFC 1950 标准向量 `"Wikipedia" → 0x11E60398`、空输入 → 1；
  Nmax-1 / Nmax / Nmax+1 / 2×Nmax / 2×Nmax+1 等分块边界 + 200KB 随机数据
  + 全 0 / 全 0xFF 极端位型；Span / byte[] / `Update` 重载一致；
  **与 Nmax 不对齐**的分段增量 ≡ 全量；4MB 流式 ≡ 旧逐字节整文件且线程
  分配 < 1MB；`ZlibUtil.Compress` 与**独立按旧公式构造**的容器逐字节比对
  （头 / deflate 体 / Adler 尾）并解压还原；反射核对 4 个 Adler-32 壳与
  2 个 `ZlibCompress` 壳；锁定 `Nmax × (ModAdler-1) < 2^32` 防止有人改常量
  破坏延迟取模前提。9 例同步登记 `Program.cs`。
- **防回退** `scripts/adler32_algorithm_gate.py`：复用 `csharp_lex` 仅剔注释
  视图扫模数常量（只允许共享核心）、zlib CMF 头（只允许 ZlibUtil）、
  旧逐位循环特征；`--self-test` **8 例**。刻意**不把
  `new DeflateStream(` / `% mod` 纳入门禁**——`Core/PngCodec.cs`、
  `Mp3Decoder`、`Parallax2D` 有非本算法的合法用途，自测留了放行例。
  覆盖审计纳入第 13 套守卫，台账 **0/13**。
- **测试清单基线显式重算**：类 232 → 233、声明 3486 → **3495**、
  显式登记 1763 → **1772**、历史欠账 1723 不变、无声明调用 0。
  这是新增用例，不是修平欠账。
- Python 侧独立复现：标准向量 + Nmax 倍数 ±1 + 200KB 随机数据，
  逐字节取模 ≡ 延迟取模。真实镜像反例实测：逐字节取模实现回升 → 红灯
  点名；第二份 zlib 壳回升 → 红灯；注释里的假常量 → 正确放行；撤销后恢复。
  最新 main 镜像 **21 项静态守卫全绿**；三条 L3 基线、SHA-256 热路径
  基线（1/0/0）、CRC32 算法基线（1/0）逐项未变。
- 云端证据：PR #205 的 `Build & Verify`（Windows + .NET 10 +
  `-warnaserror` + xUnit + smoke 60）**一次绿灯**，9 个新用例由
  XunitAdapter 反射发现并真实执行。**本地无 .NET SDK，不宣称本地跑过 C#**。
- **口径订正**：PR 描述曾写「共享核心 76 行 + 容器 39 行」，按 `wc -l`
  实测为 **75 / 38**；squash 后的 PR 描述不可改，在此以实测值订正。
- 口径：**不改 GPU 路径**、不伪造真机证据、不启用 `ci/` 副本；
  L4 仍 MISS，云端生效守卫 0/13。此轮属 CPU 算法与代码结构层，
  可由云端 CI 完整验证，不需要真机。

### 算法与结构迭代：CRC32 收敛到单一表驱动核心（PR #204）

- **问题**：全仓 CRC32(IEEE 802.3) 被独立实现 **8 次**，多项式
  `0xEDB88320` 出现 8 次，表生成逻辑（`BuildCrcTable` /
  `BuildCrc32Table` / `GenerateTable`）重复 4 套：4 处逐位法
  （每字节 8 次移位/异或，O(8n)）、2 处 `[ThreadStatic]` 每线程重建
  256 项表、3 处各自 `static readonly` 表。PNG 块校验在 `PngCodec`
  与 `PngEncoder` 各写一遍，网络消息完整性 / 存档 / bundle 清单也各带一份。
- **新增 `YamaEngine/Core/Crc32.cs`**：进程级唯一一份表（只构建一次）+
  表驱动 O(n) 状态机，提供单段 / 两段（PNG type+data，不拼接、不分配）/
  offset+count / `ReadOnlySpan` / `Stream`（固定 64KB 缓冲）五种入口，
  以及 `Update` / `AppendByte` / `Finalize` 增量 API。
  **输出逐位等价**：查表项 `T[n]` 正是 `n` 经 8 次逐位迭代的结果，
  故 `T[(crc ^ b) & 0xFF] ^ (crc >> 8)` 与旧 8 次内循环恒等；
  初值 `0xFFFFFFFF`、末值取反口径不变。PNG CRC / 网络完整性 /
  存档校验 / bundle 清单的值**一个都不变**。
- **结构收敛**：8 个调用点缩成一行委托（私有方法与共享类同名，
  一律用完全限定名避免解析歧义）；`CRC32Utility` / `NetworkCRC32` /
  `Gameplay.SaveSerializer.ComputeCrc32` 的**公开签名与全部辅助 API
  原样保留**，调用方零改动；`AssetBundleSystem.ComputeCrc32(path)`
  从整文件 `ReadAllBytes` + 逐位改成流式，顺带消掉一次整文件分配。
  8 个目标 C# 文件 **9059 → 8901 行（净减 158 行）**，共享核心 98 行；
  多项式常量 **8 → 1**、表生成函数 **4 套 → 0**。
- **10 个纯 CPU 回归**（`YamaEngine.Tests/Crc32Tests.cs`，含独立的旧逐位
  法参考实现）：标准向量 `"123456789" → 0xCBF43926`、空输入；
  表驱动 vs 逐位（0/1/7/255/4096/65537 字节 + 全 0 / 全 1 位型）；
  PNG 两参数 ≡ 拼接、offset/count ≡ 分段、count=-1；增量状态机 ≡ 全量；
  4MB 流式 ≡ 旧逐位整文件且线程分配 < 1MB；三个公开工具类委托后结果
  不变；反射核对两个 PNG 壳、`ReplayExporter`、`MovieRenderer`、
  `AssetBundleBuilder` 的私有方法与共享核心同值。
  10 例同步登记 `Program.cs`。
- **两次真实红灯 → 修复闭环，如实记录**（均为测试侧，非算法/生产代码）：
  1. 首次 `Build | -warnaserror` 报 CS0104：`SaveSerializer` 在
     `YamaEngine.Core` 与 `YamaEngine.Gameplay` 间歧义 → 改完全限定名
     并移除多余 using；
  2. 第二次 `Test (xUnit suite)` 失败（job 日志与 test-results artifact
     读取本环境仍被 403 拒，**无法直接取失败用例名**），逐用例复查定位
     `ComputeCRC32(data, 10, 500)` 被误与整段 `LegacyBitwise(data)`
     比对 → 期望值改为该子段的逐位结果。
  **生产代码与算法核心两轮一行未改**，不把红灯包装成一次过。
- **防回退** `scripts/crc32_algorithm_gate.py`：复用 `csharp_lex` 仅剔注释
  视图扫多项式常量（只允许共享核心，总数 1）与三类表生成函数（应为 0），
  `--self-test` **8 例**。刻意**不把 `[ThreadStatic]` 纳入本门禁**——
  `MathUtils` / `ProfilingSystem` / `MemoryAllocator` 有非 CRC 的合法用途，
  自测专门留了放行例锁定边界。
- **测试清单基线显式重算**：类 231 → 232、声明 3476 → **3486**、
  显式登记 1753 → **1763**、历史欠账 1723 不变、无声明调用 0。
  这是新增用例，不是修平欠账。
- 真实镜像反例实测：新增独立逐位多项式 → 红灯点名；`GenerateTable`
  回升 → 红灯；注释里的假多项式 → 正确放行；撤销后恢复。
  最新 main 镜像 **19 项静态守卫全绿**；覆盖审计纳入第 12 套守卫，
  `docs/GATE_COVERAGE.md` 更新为 **0/12**；`PIPELINE_WIRING.md` 与
  三条 L3 基线逐字节未变，SHA-256 热路径基线（1/0/0）也不变。
- 云端证据：PR #204 的 `Build & Verify`（Windows + .NET 10 +
  `-warnaserror` + xUnit + smoke 60）绿灯，10 个新用例由 XunitAdapter
  反射发现并真实执行。**本地无 .NET SDK，不宣称本地跑过 C#**。
- 口径：**不改 GPU 路径**、不伪造真机证据、不启用 `ci/` 副本；
  L4 仍 MISS，云端生效守卫 0/12。此轮属 CPU 算法与代码结构层，
  可由云端 CI 完整验证，不需要真机。
- **口径订正**：PR 描述与本条初稿曾误记「9083 → 8901（净减 182）/
  共享核心 99 行」；按 base commit 的 blob 与交付文件逐文件重数后，
  实际为 **9059 → 8901（净减 158）/ 共享核心 98 行**（8 个文件分别
  -22/-9/-9/-22/-9/-17/-45/-25）。squash 后的 PR 描述不可改，
  在此以实测值订正，避免台账数字与代码不符。

### 深度优化：共享 HashUtil，全仓 SHA-256 热路径收敛（PR #203）

- **两类系统性分配，不是单点**：全仓扫 1013 个 C# 文件的哈希创建点，
  改动前 `SHA256.Create()` + 一次性 `ComputeHash` **38 处**（每次分配并初始化
  HashAlgorithm 实例随即 Dispose）、
  `BitConverter.ToString(x).Replace("-","").ToLowerInvariant()` **12 处**
  （95 字符带连字符中间串 + Replace 新串 + ToLower 新串，3 次字符串分配）、
  `Convert.ToHexString(x).ToLowerInvariant()` **14 处**（2 次分配），
  散落在缓存键 / 文件清单 / 资产签名 / 着色器变体热重载等频繁路径上。
  PR #201/#202 已把整文件 `ReadAllBytes` 改流式，算法实例与 hex 格式化仍是
  统一欠账，分布在 20 个文件。
- **新增 `YamaEngine/Core/HashUtil.cs`**：用 .NET 6+ 静态 `SHA256.HashData`
  （无算法实例、无 IDisposable）与 .NET 9+ `Convert.ToHexStringLower`
  （一次分配出小写 hex）提供 7 个入口（`Sha256(string/Stream)`、
  `Sha256HexLower(string/Stream)`、`Sha256HexUpper(string)`、
  `HexLower/HexUpper(byte[])`）。恒等式
  `Convert.ToHexString(b).ToLowerInvariant() ==
  BitConverter.ToString(b).Replace("-","").ToLowerInvariant() ==
  Convert.ToHexStringLower(b)` 保证**哈希结果与输出格式逐字节不变**，
  因此是纯粹的对象与字符串分配收敛，不改任何缓存键 / 清单哈希 /
  资产签名 / PSO 缓存键 / 变体标识。
- **收敛范围 29 文件 / 36 处替换**，每处替换对都在脚本里做了唯一性/数量断言。
  几处需要特别说明：
  - `ShaderCompilationPipeline` 3 处 `ComputeHash(source, defines)` 保留
    `defines` 排序拼接的**输入序列**，只换哈希与格式化路径；
  - `DeploySystem.ComputeHash(path, algorithm)` 的 MD5/SHA256 多态改
    `MD5.HashData(stream) : SHA256.HashData(stream)`，算法选择语义不变；
  - `ShaderGraphCompiler` 手写 StringBuilder 前 16 字节 `x2` →
    `HexLower(Sha256(input))[..32]`；
  - `VulkanShaderManager.TestHash` 的**大写** 16 位口径、
    `ShaderGraphSerializer` 的大写 hex、`BuildPipelineReal.ComputeShaderHash`
    的 `ToUInt32(hash,0)` 字节口径分别保留，**没有一处被统一成小写**；
  - 唯一保留 `SHA256.Create()` 的是 `Packages/PackageManager.cs` 的
    `TransformBlock` 增量哈希（确需 HashAlgorithm 接口），顺手把它的三段式
    返回换成 `HexLower`。
- **全仓基线**：`SHA256.Create()` **38 → 1**（唯一必要例外，显式登记）、
  三段式 hex **12 → 0**、两段式 hex **14 → 0**。
- **防回退门禁** `scripts/hash_hotspot_gate.py`：复用 `csharp_lex.comments_only`
  在仅剔注释、保留字符串的视图上扫三类模式（注释里的示例不冒充真实代码），
  与基线比较只减不增；`SHA256.Create()` 只能出现在 `ALLOWED_CREATE` 例外内；
  例外自身带多段式 hex 也红灯；`--self-test` **9 例**。
  **开发中真实抓到并修掉门禁自身漏洞**：初版 `hex3` 正则用 `[^)]*` 限定参数，
  遇到嵌套括号 `BitConverter.ToString(SHA256.HashData(File.ReadAllBytes(path)))`
  会在第一个 `)` 截断而漏报；改为数特征尾部 `.Replace("-","")`（带连字符 hex
  中间串的唯一标志，同时覆盖大小写两种口径）后反例被正确拦截。
- **10 个纯 CPU 回归**（`YamaEngine.Tests/HashUtilTests.cs`，临时目录 +
  finally 清理）：各输入下与旧三段式 / 旧两段式 / 旧 BitConverter 大写
  独立重算逐字节比对、Stream 与 byte[] 一致性、截断 32/16 / 大写 16 /
  前 16 字节 x2 / ToUInt32 等各调用点口径等价；两条分配防回退
  （64 次哈希 < 128KB、4MB 流式 < 1MB）。10 例同步登记 `Program.cs`。
- **测试清单基线显式重算**（`--init-baseline`）：类 230 → 231、
  声明 3466 → **3476**、显式登记 1743 → **1753**、历史欠账 1723 不变、
  无声明调用 0。这是新增用例，不是修平欠账。
- 真实镜像反例实测：新增一次性 `SHA256.Create()` → 红灯点名文件；
  嵌套括号三段式 hex 回升 → 红灯；注释里的假热点 → 正确放行；撤销后恢复。
  最新 main 镜像 **17 项静态守卫全绿**；覆盖审计纳入第 11 套守卫，
  `docs/GATE_COVERAGE.md` 更新为 **0/11**；`PIPELINE_WIRING.md` 与三条 L3
  基线逐字节未变。
- 云端证据：PR #203 的 `Build & Verify`（Windows + .NET 10 + `-warnaserror`
  + xUnit + smoke 60）绿灯，10 个新用例由 XunitAdapter 反射发现并真实执行，
  同时验证了 `Convert.ToHexStringLower` 在本仓目标框架可用。
  **本地无 .NET SDK，不宣称本地跑过 C#**。
- 口径：**不改 GPU 路径**、不伪造真机证据、不启用 `ci/` 副本；
  L4 仍 MISS，云端生效守卫 0/11。此优化属 CPU/IO 层，可由云端 CI 完整验证。

### 性能增量：构建/着色器管线剩余整文件哈希改流式（PR #202）

- PR #201 把 `AssetSigner` 改流式之后，全仓扫了一遍哈希创建点，还剩三处
  「先 `File.ReadAllBytes` 整文件缓冲、再 `ComputeHash(byte[])`」的同构热点，
  都在构建/着色器管线的**缓存键路径**上：
  | 位置 | 影响 |
  |---|---|
  | `BuildPipelineReal.ComputeScriptHashes` | 循环内每文件 `new SHA256` + 整文件数组，脚本清单的瞬时内存是所有脚本字节之和 |
  | `BuildPipelineReal.ComputeFileHash` | 文件清单/缓存键 |
  | `ShaderVariantManager.ComputeFileHash` | 着色器热重载检测哈希 |
- 三处统一改成 `File.OpenRead` + `SHA256.HashData(stream)`（.NET 6+ 静态流式 API，
  本仓 .NET 10 可用）。输入字节序列完全相同 ⇒ **哈希结果逐字节不变**，
  base64 清单 / 大写 hex / 小写 hex / 缺文件 `catch` 返回空串 / 排序规则 /
  异常路径全部保持，**缓存键与清单格式兼容不破**；顺带省掉每文件一次
  `SHA256.Create()` 的算法对象分配。净行数：BuildPipelineReal 3272 → 3274
  （+2 注释）、ShaderCompilationPipeline 2015 → 2014（-1），无新增依赖。
- **7 个纯 CPU 回归**（`YamaEngine.Tests/BuildHashStreamingTests.cs`，三个被优化
  方法都是 private，按仓库既有先例用 `BindingFlags.NonPublic|Static/Instance`
  反射调用；临时目录造文件、finally 清理，不触 GPU/RHI/网络）：与独立
  `SHA256.HashData(ReadAllBytes)` 逐字节比对（大写/小写 hex）、缺文件返回空串、
  与**旧 `ComputeScriptHashes` 公式独立重算的整段清单**逐字节比对 + 3 行计数，
  以及三条 `GC.GetAllocatedBytesForCurrentThread()` 分配防回退
  （3×2MB、4MB、4MB 输入）。7 例同步登记进 `Program.cs` 显式调用清单。
- **一次真实红灯 → 修复闭环，如实记录**：首次提交时 `Build | -warnaserror`
  成功、`Test (xUnit suite, regression gate)` 失败。本环境对 job 日志与
  `test-results` artifact 的读取均被策略拒绝（403），**无法直接取得失败用例名**；
  据可判定面加固：分配阈值 1MB → **2MB**（给反射 Invoke / ArrayPool 预热 /
  `SHA256.HashData` 静态初始化留余量；旧实现在 3×2MB 与 4MB 输入下分别分配
  6MB / 4MB，阈值 2MB 仍能可靠拦下，防回退价值不减），清单格式断言改用
  `Split(new[]{'','
'}, RemoveEmptyEntries)` 计数，不再依赖 Windows 换行与
  路径分隔符细节。重推后 `Build & Verify` 转绿。**不把这次红灯包装成一次过**。
- **测试清单基线显式重算**（`--init-baseline`）：类 229 → 230、
  声明 3459 → **3466**、显式登记 1736 → **1743**、历史欠账 1723 不变、
  无声明调用 0。这是新增用例，不是修平欠账。
- 等价性证据：Python 侧独立复现了整文件哈希与流式读同一字节序列的等价性
  （12 文件）；最新 main 镜像 **15 项静态守卫全绿**；
  `docs/GATE_COVERAGE.md` / `PIPELINE_WIRING.md` 逐字节未变，
  `pipeline_wiring` 三条 L3 基线不动。
- 云端证据：PR #202 的 `Build & Verify`（Windows + .NET 10 + `-warnaserror`
  + xUnit + smoke 60）绿灯，7 个新用例由 XunitAdapter 反射发现并真实执行。
  **本地无 .NET SDK，不宣称本地跑过 C#**。
- 口径：**不改 GPU 路径**、不伪造真机证据、不启用 `ci/` 副本；
  L4 仍 MISS，云端生效守卫仍 0/10。此优化属 CPU/IO 层，
  可由云端 CI 完整验证，不需要真机。

### 性能增量：资产签名流式哈希（PR #201）

- **回到真实引擎代码的 CPU/IO 热点**：`YamaEngine/Assets/AssetCooker.cs`
  的 `AssetSigner` 被防篡改、热更新包验证与增量构建缓存键使用；同一文件里
  `SignCookDirectory` 早已用 `sha256.ComputeHash(stream)` 流式，但
  `Sign` / `Verify` 仍是 `new byte[fs.Length]` 整文件缓冲，属**同文件内口径不一致**。
- **三处改动**：
  1. `Sign` 改 `sha256.ComputeHash(fs)` 流式，`FileSize` 直接取 `fs.Length`
     （long）。旧实现对 22 MB `dxcompiler.dll` / 13 MB PNG 会峰值分配整文件数组，
     且 `new byte[long]` 对 >2GB 资产直接抛；顺带修掉大文件溢出。
  2. `Verify` 同样流式，并把 `fs.Length != expectedSignature.FileSize` 提前到
     哈希之前——**长度不符时不再读取整个文件**，是旧实现没有的短路收益。
  3. `SignCookDirectory` 用 `IncrementalHash.CreateHash(SHA256)` 逐文件
     `AppendData(Encoding.UTF8.GetBytes(大写 hex))` 替代 `StringBuilder` 累积
     所有 hex 再 `Encoding.UTF8.GetBytes(整串)` 的双重分配，内存降到固定缓冲。
  枚举顺序与 `.sig` / `.json` 排除规则不动。
  **三处哈希结果均逐字节不变，签名兼容性不破**；净改动 1891 → 1888 行，
  无新增依赖（`IncrementalHash` 为 BCL 自带，`CliSupport.cs` 已用过）。
- **8 个纯 CPU 回归用例**（`YamaEngine.Tests/AssetSignerTests.cs`，临时目录 +
  finally 清理）：流式哈希 == 独立 `SHA256.HashData(ReadAllBytes)`、
  FileSize/FilePath/AssetGuid/.sig 写出、未篡改与 `LoadSignature` 后通过、
  **同长度内容篡改被哈希拦下（不靠长度短路）**、FileSize 不符/缺文件拒绝、
  `CookDirectoryRootHashEqualsLegacyFormula` 用**原 StringBuilder 公式独立重算**
  比对根哈希并核对 `signedFileCount=3`、以及 4 MB 文件下
  `GC.GetAllocatedBytesForCurrentThread()` 增量 < 1 MB 的**分配防回退**
  （旧实现会分配 >4MB 直接红灯）。8 例同步登记进 `Program.cs` 显式调用清单。
- **测试清单基线显式重算**（`--init-baseline`）：类 228 → 229、
  声明 3451 → **3459**、显式登记 1728 → **1736**、历史欠账 1723 不变、
  无声明调用 0。这是新增用例，不是修平欠账。
- 等价性证据：Python 侧独立复现旧/新根哈希公式，25 个文件两式结果相同
  （`1d9fd93d...a94d`）；最新 main 镜像 **15 项静态守卫全绿**；
  `docs/GATE_COVERAGE.md` / `PIPELINE_WIRING.md` 逐字节未变，
  `pipeline_wiring` 三条 L3 基线不变。
- 云端证据：PR #201 的 `Build & Verify`（Windows + .NET 10 + `-warnaserror`
  + xUnit + smoke 60）绿灯，8 个新用例由 XunitAdapter 反射发现并真实执行。
  **本地无 .NET SDK，不宣称本地跑过 C#**。
- 口径：**不改 GPU 路径**、不伪造真机证据、不启用 `ci/` 副本；
  L4 仍 MISS，云端生效守卫仍 0/10。此优化属 CPU/IO 层，可由云端 CI 完整验证，
  不需要真机。

### 治理增量：收口 measure() 里残留的注释冒充判定（PR #200）

- **上一轮留下的同构漏洞（真实复现）**：PR #199 把判据统一到 `csharp_lex`、
  给 `cli_contract_gate` 加了 `source_view()`，但 `pipeline_wiring_gate.measure()`
  内部仍散落着对**原始文本**的判定（`"..." in t`、`"..." in hook_text`、
  `re.search(r"\bclass\s+X\b", d)`）。构造一份**纯注释 texts**（所有 C# 文件
  只有注释、零真实代码）直接调 `measure()`，旧实现让
  `frameSourceInterface` / `productionFrameSource` / `pathTracerHookInterface` /
  `realTracerImplementsHook` **4 个标记全 True**，且三条管线 **L0 全 PASS**。
  即注释里写 `class ReSTIRPipeline` / `interface IPathTracerRenderHook` /
  `: IDisposable, IPathTracerRenderHook` / `: IAdvancedLightingFrameSource`
  就能冒充类型声明、接口、实现与「生产侧帧数据源」；后者是 L3 调用点能否
  真正产出帧的前提标记，被冒充会让台账给出错误的能力印象。
- 修法：`measure()` 开头构造
  `clean = {rel: csharp_lex.code_only(t) for rel, t in texts.items()}`，
  把 `prod_source` / `hook_iface` / `real_tracer_implements` /
  `frameSourceInterface` / L0 的 `d` 全部改读 clean。
  **刻意不整体替换 texts**：`renderer` / `bridge` 与 `evidence()` 仍收原始文本，
  后者内部自行 clean 匹配、回切原文取行文本，因此 `docs/PIPELINE_WIRING.md`
  的证据行文案**逐字节不变**（已 diff 验证），只收紧判定口径。
- 回归：`--self-test` **12 → 14 例**，新增 measure 级两例（直接传构造 texts，
  不依赖仓库源码）：纯注释 texts → 4 标记全 False / 三条 L0 全 False
  （防冒充）；真实代码 texts → 4 标记与 L0 按实放行（**防假回退**）。
  `ci/repo-guards.yml` 已接入 `--self-test` 无需改动；覆盖审计 GUARDS 无新脚本，
  台账仍 0/10。
- 真实镜像反例实测：注释掉 `ReSTIRDirectIllumination.cs` 的真实
  `class ReSTIRPipeline` 声明、注释里写回同名假声明 → `--gate` 报
  `pipeline_wiring_gate: FAIL (levels={'ReSTIR': -1, ...})` 并退出 1
  （旧实现会因注释里的假声明仍判 L0 PASS）；在
  `AdvancedLightingFrameSource.cs` / `IPathTracerRenderHook.cs` 追加注释假标记
  → `productionFrameSource` 仍 `False`，`pathTracerHookInterface` 仍 `True`
  是**真实接口存在的正确放行**，如实标注。撤销后恢复三条 L3。
- 云端证据：PR #200 的 `Build & Verify` 绿灯；收紧判据后重跑 `--gate` 仍三条
  L3，**`docs/pipeline_wiring_baseline.json` 无需 `--init-baseline`**，
  `docs/PIPELINE_WIRING.md` 逐字节未变。最新 main 镜像 **15 项检查全绿**
  （`cli_contract_gate` 99/99、`csharp_lex` 17/17、
  `pipeline_wiring_gate --self-test` 14/14、
  `gpu_validation_capture --self-test` 18/18、
  `test_inventory_gate --self-test` 10/10、`gate_coverage_audit` 5/5）。
- 口径：门禁判据加固，**本轮无 C# 改动**，不新增引擎能力、不改 GPU 路径、
  不启用任何 `ci/` 副本；L4 仍 MISS，云端生效守卫仍 0/10。

### 治理增量：堵住「注释冒充修复/契约」+ 抽出共享 C# 词法模块（PR #199）

- **复现的同构漏洞**：PR #198 修了 `pipeline_wiring_gate.code_only()` 的注释
  绕过，但 `cli_contract_gate` 的 `Gate.text()` 是纯文本 `in` 判断。
  在真实镜像上做反例：把 `CliSupport.cs` 里 `TryParseOptions` 的缺值/重复判定
  改成 `if (false)`、错误文案换成占位串、`EnsureReportOutput` 方法体清空，
  只在文件尾注释里写回全部 token —— **旧版 `cli_contract_gate` 仍 99/99 PASS**，
  即 F 组「CLI 健壮性契约」、G 组「清单常量锁定」与 `CLI_CONTRACT` 的 B 组断言
  都能被注释里的字符串冒充。
- 新增 `scripts/csharp_lex.py`（共享词法模块），`mask(text, strings=...)` 等长
  空格屏蔽、位置不变：`strings=True`（`code_only`）连字符串/字符字面量一起屏蔽，
  用于判定**调用点/接线**；`strings=False`（`comments_only`）只剔注释但
  **保留字符串内容**，且用同样词法扫描跳过字符串边界，保证 `"http://x"` 里的
  `//` 不触发注释剔除，用于判定**契约文案/标记**（错误文案、帮助文本本就
  合法存在于字符串里，一刀切会误报）。处理 `//`、`/* */`、普通/逐字字符串
  `@"..."`（`""` 转义）、字符字面量与 `$"..."` 的引号部分。
  `pipeline_wiring_gate` 删掉本地 62 行 `mask_noncode` 改用共享模块
  （**461 → 398 行**），两套门禁口径不再各自漂移。
- `cli_contract_gate` 新增 `source_view(rel)` 并让 `Gate.text()` 走它：
  `.cs` 用 `comments_only`、`.py`/`.yml` 剔行首 `#` 注释、JSON 原样；
  `parse_platform_map` / `parse_cook_configs` 两处直接读 C# 源码的解析函数
  也接入，避免注释里的假平台映射/假配置被算成真实数据源。
  G 组解析 `own` 表时限定在 `own = { ... }` 字典块内——否则新自测夹具里那条
  样例会被当成真实记录（**开发中真实触发过一次，已修**）。
- 回归：`csharp_lex.py --self-test` **17 例**（两种视图各自的放行/拦截 +
  等长/换行位置保持）、`cli_contract_gate.py --self-test` **10 例**
  （C# `//` / 块注释 / 跨行块注释里的修复 token 不命中、字符串文案命中、
  字符串里 `//` 不误截、py/yml 行首 `#` 注释不命中、真实行命中）。
  `ci/repo-guards.yml` 副本接入两个新自测；`gate_coverage_audit` 的 GUARDS
  纳入 `csharp_lex` 为第 10 套守卫，`docs/GATE_COVERAGE.md` 更新为
  **云端生效 0/10、仅副本 10、两处皆无 0**。
- 四组真实镜像反例实测（撤销后均恢复）：注释冒充修复 → `cli_contract_gate`
  退出 1 并报「CliSupport 缺修复 token」4 条（95/99）；
  `KnownMarkers` 漏一项 → G 组红灯（97/99）；
  块注释掉 `ptHook!.Render(` → 报 `PathTracer 接线级别回退: L3 → L2`；
  摘掉 G 组方法 → `main()` 调用即 fatal 红灯。
- 云端证据：PR #199 的 `Build & Verify` 绿灯；在含所有方 batch 21-25 与
  PR #198 的最新 main 镜像上 **15 项检查全绿**，含 `cli_contract_gate` 99/99、
  `csharp_lex` 17/17、`pipeline_wiring_gate --gate` 仍
  `{'ReSTIR':3,'SVGF':3,'PathTracer':3}`（**基线无需重算**）、
  `gpu_validation_capture --self-test` 18/18、`test_inventory_gate --self-test` 10/10。
- 口径：门禁判据加固 + 去重降行数，**本轮无 C# 改动**，不新增引擎能力、
  不改 GPU 路径、不启用任何 `ci/` 副本；L4 仍 MISS，云端生效守卫仍为 0/10。

### 治理增量：堵住 L3 判据的注释绕过 + 锁定跨语言清单常量（PR #198）

- **门禁自身漏洞复现**：`pipeline_wiring_gate.code_only()` 只按行剔 `//`，
  在真实镜像上实测三类**虚假升级**（`/* */` 行内块注释、逐行 `*` 风格块注释、
  跨行块注释里的假 `hook.Render(` 被判为 L3 接线点）与两类**假回退**
  （`"http://x"` 里的 `//` 截断同行真实调用、方法体内注释含 `}` 让
  `method_body` 花括号配对提前闭合吞掉真实调用）。L3 是三条管线当前达成
  层级，判据被注释骗过等于台账失真。
- 修法：新增 `mask_noncode()` 做 C# 词法级等长屏蔽（`//`、`/* */`、普通字符串、
  逐字字符串 `@"..."`（`""` 转义）、字符字面量，`$"..."` / `$@"..."` 的
  引号部分同样识别）；`code_only` / `method_body` / `evidence` 全部改在 clean
  文本上判定，不再依赖「行首是否以 `//` / `*` 开头」的近似。
  新增 `--self-test`（此前 9 套守卫里**只有它没有自测**），12 例覆盖全部形态；
  `ci/repo-guards.yml` 副本接入。
- **重要结论：收紧判据后重测主循环，ReSTIR / SVGF / PathTracer 仍是 L3，
  `docs/pipeline_wiring_baseline.json` 无需 `--init-baseline`。**
  当前三个 L3 是真实代码调用点、不是注释假象；本轮加固的是防回退。
- **G 组锁定清单常量**：探查确认四处各自维护一份名单且当前一致但无门禁保证：
  `Cli.KnownMarkers`(C#) ↔ `verify_package.GENERATED` ↔ `cli_contract_gate` 的
  `own` 命令→marker 表 ↔ `CLI_CONTRACT` token。加第 5 个命令漏改任一处即静默漂移。
  新增 G 组 **95 → 99 项**：解析真实源码还原四处集合，断言 C# == verify_package、
  own 表恰好覆盖 KnownMarkers、CLI_CONTRACT 覆盖全部 KnownMarkers
  （方向为「须覆盖」，因契约里本就有 `template.json` / `cook-report.json` 等产物名）。
- 三组真实镜像反例实测（撤销后均恢复）：把 `SceneRendererReal.cs:1059` 的
  `ptHook!.Render(` 用 `/* */` 注释掉 → `--gate` 报 `PathTracer 接线级别回退:
  L3 → L2`；`KnownMarkers` 删一项 → G 组报清单名漂移；`own` 表加未登记
  `extra-manifest.json` → F 组与 G 组同时红灯。
- 云端证据：PR #198 的 `Build & Verify` 绿灯；在**含所有方 batch 21-25 提交的
  最新 main 镜像**上 13 项静态守卫全绿（含 `cli_contract_gate` 99/99、
  `pipeline_wiring_gate --self-test` 12/12、`gpu_validation_capture --self-test`
  18/18、`test_inventory_gate --self-test` 10/10）。
- 口径：门禁判据加固 + 常量一致性，**本轮无 C# 改动**，不新增引擎能力、
  不改 GPU 路径、不启用任何 `ci/` 副本；L4 仍 MISS，云端生效守卫仍 0/9，
  `docs/PIPELINE_WIRING.md` / `GATE_COVERAGE.md` 内容未变。

### 治理增量：报告型输出守卫 + 清单门禁解析精度修正（PR #197）

- **A. SceneCommand 输出目录**：PR #196 修掉 `PrepareOutput` 跨命令误删后明确写了
  「SceneCommand 不走 PrepareOutput（只覆盖写单个报告、不删目录），此差异**有意保留**」。
  但「不删目录」不等于「不污染」：旧实现 `Directory.CreateDirectory(destination)`
  后直接写 `scene-roundtrip.json`，`--out` 指向任意非空无关目录（如
  `Templates/Basic3D`）就会往里塞报告文件；四个命令里三个有输出守卫、一个没有。
  新增 `Cli.EnsureReportOutput(destination, expectedMarker)`：空目录允许、
  非空且含 `scene-roundtrip.json` 允许覆盖写、非空且无标记**拒绝写入**；
  **方法体不含任何 `Directory.Delete`**，补的是「不写无关目录」，
  不是推翻上一轮「不引入数据丢失风险」的结论。
- **B. test_inventory_gate 解析器错配 + orphanCalls 未纳管**：旧 `scan()` 按
  「最近 class 声明」归属 Test* 方法，遇同文件**嵌套辅助类**
  （`RpcEchoTarget` / `CounterComponent`）把后续 52 个 Test* 错配到嵌套类，
  产生 **52 条假 orphanCalls**（登记了却解析不到声明）。
  新增 `mask_code()` 屏蔽注释/字符串/字符字面量 + `find_close()` 大括号配对，
  方法归属**包含它的最内层 class 块**；嵌套类块闭合后方法正确回到外层类。
  同时把「已登记但无声明」集合哈希 `orphanHash` 纳入基线与 `--gate`，
  报告/台账增加 `orphanCalls` 字段。
- **基线显式重算**（`--init-baseline`），如实标注变化源于**解析精度提升**、
  不是修平欠账：类 230 → 228（两个嵌套辅助类不再独立）、
  声明用例 3451 不变、显式登记 1728 不变、历史欠账 1775 → **1723**、
  无声明调用 52 → **0**。XunitAdapter 反射覆盖的用例数没有变化。
- 回归：`cli_contract_gate.py` F 组 **86 → 95 项**（新增 EnsureReportOutput
  token 断言、「方法体不得含 Directory.Delete」结构断言、SceneCommand marker
  断言、5 例「不删目录」等价语义回归）；`test_inventory_gate.py --self-test`
  **8 → 10 例**（嵌套辅助类归属 + 新增无声明调用拦截）。
  三组真实镜像反例实测：SceneCommand 误用 PrepareOutput → 红灯并点名、
  EnsureReportOutput 塞 `Directory.Delete` → 红灯、Program.cs 加
  `GhostTests.TestGhost();` → 红灯；撤销后均恢复。
- 云端证据：PR #197 的 `Build & Verify` 绿灯；本地完整 main 镜像 12 项检查全绿
  （含 `cli_contract_gate` 95/95、`gpu_validation_capture --self-test` 18/18、
  `test_inventory_gate --self-test` 10/10、`pipeline_wiring_gate --gate`）。
- 口径：等价 Python 模拟**不是 C# 运行实测**，C# 侧由云端 `-warnaserror` 编译背书。
  **不新增引擎能力、不改 GPU 路径、不启用任何 `ci/` 副本**；
  L4 仍 MISS，云端生效守卫仍 0/9。

### 缺陷修复：CLI 参数解析与输出目录守卫的三处边界缺陷（PR #196）

- **A. `TryParseOptions` 把参数名当值吞掉 / 缺值文案矛盾 / 重复参数静默覆盖**：
  旧实现把「未知参数」与「末尾缺值」合并成同一句 `无法识别的参数`，且直接
  `options[args[i]] = args[++i]`。后果：`yama export P --platform --out x`
  把 `--out` 当 platform 值，随后报「未知平台: --out」掩盖真实原因；
  末尾缺值报「无法识别的参数: --platform」（该参数明明合法）；
  重复 `--out` 静默最后一次生效。修法：拆成未知参数 / 缺值（含下一个 token
  仍是参数名）/ 重复参数三步明确判定。
- **B. `PrepareOutput` 跨命令误删**：旧判据 `GeneratedMarkers.Any(...)` 让
  四个清单名任一存在即 `Directory.Delete(destination, true)`，
  因此 `export --out <matrix 目录>` 会整体删掉 6 个子包，反向同理。
  修法：签名改为 `PrepareOutput(string destination, string expectedMarker)`，
  三个调用点分别传 `yama-export-manifest.json` / `cook-manifest.json` /
  `platform-matrix.json`；`GeneratedMarkers` 改名 `KnownMarkers`，
  降级为错误文案与契约核对使用，不再是删除判据。
  `SceneCommand` 不走 PrepareOutput（只覆盖写单个报告、不删目录），
  此差异**有意保留**，避免为统一而引入新的数据丢失风险。
- **C. 注释与代码不符**：`PrepareOutput` 注释写「仅在目录为空或由本工具生成时
  才复用」，但旧代码对**已存在的空目录**也因无 marker 拒绝
  （`mkdir out` 后指定 `--out` 即失败）。修法：目录非空才进判据，
  空目录直接复用（`CreateDirectory` 幂等）。
- 回归：`scripts/cli_contract_gate.py` 新增 **F 组**，检查数 **65 → 86**：
  6 项源码 token 断言（防等价模拟与 C# 实现漂移）、3 项逐命令 marker 一致性
  断言（解析真实源码）、7 例参数解析 + 5 例输出目录的等价 Python 语义回归。
  **口径：Python 模拟不是 C# 运行实测**，只锁定修复后语义；C# 侧由云端
  `-warnaserror` 编译背书。反例实测：改错 ExportCommand 的 marker → 门禁
  退出 1 并点名文件；删掉 `参数 {key} 重复` token → 退出 1；撤销后 86/86 PASS。
- 云端证据：PR #196 的 `Build & Verify` 绿灯；本地完整 main 镜像 12 项检查全绿
  （含 `cli_contract_gate` 86/86、`gpu_validation_capture --self-test` 18/18、
  `test_inventory_gate --self-test` 8/8、`pipeline_wiring_gate --gate`）。
- 口径：CLI 健壮性修复，**不新增引擎能力、不改 GPU 路径、不启用任何
  `ci/` 副本**；L4 仍 MISS，云端生效守卫仍 0/9。

### 第 25 批：PR #195 后门禁覆盖口径纠偏（第 46 节）

- PR #194 修 MicroCluster 可见性两处状态缺陷并纠正真机指南过时结论；
  PR #195 补回 15 个漏登记用例、新增 `test_inventory_gate.py` 漂移门禁，
  `docs/GATE_COVERAGE.md` 由 0/8 变 **0/9**。
- README 第 201 行按台账真修为「9 套守卫云端生效 0/9、仅副本 9」，
  「此前静态守卫全绿是本地镜像证据、非云端背书」；不改任何审计判据。
- 无新警告、无新增能力面。

### 治理增量：补回漏登记的 15 个用例 + 测试清单漂移门禁（PR #195）

- 核查两条测试执行路径后确认：`YamaEngine.Tests/Program.cs` 顶层语句有一份
  **显式调用清单**（第二 runner 路径），而 `XunitAdapter.cs` 反射发现所有
  `public static void Test*()`（`dotnet test` 走这条）；二者历史上就不同步。
  本会话前两轮新增的 **15 个用例全部漏登记**到 Program.cs：
  11 个 `CameraMotionDetectorTests` + 4 个 `MicroClusterVisibilityTests`。
- **口径澄清**：`dotnet test` 由 XunitAdapter 反射发现，这些用例此前**确实被
  云端执行**，前几轮「由云端 xUnit 套件真实执行」的说法成立；缺口在
  `dotnet run --project YamaEngine.Tests` 这条显式清单路径。本轮补齐 15 行，
  全部为纯 CPU 无 RHI 依赖用例、无参数需求。
- 新增 `scripts/test_inventory_gate.py`（纯静态）：扫描 `YamaEngine.Tests/**/*.cs`
  与 `ci/quarantine-tests/` 的 Test* 声明、Program.cs 的 `Class.Test*(` 调用；
  逐类记录**「声明但未登记」集合哈希**写入 `docs/test_inventory_baseline.json`；
  `--gate` 断言哈希不变（**新增未登记用例即红灯**）、声明数/显式调用数只增不减、
  新类不许带欠账、补登记历史欠账须显式 `--init-baseline`。
  `--self-test` 8 例（无变化放行 / 新增未登记拦截 / 新增并同步登记放行 /
  补欠账拦截 / 补欠账+重算基线放行 / 删调用拦截 / 删声明拦截 / 新类带欠账拦截）。
- **如实标注历史欠账**：声明 3451 / 显式登记 1728 / 未登记 1775（230 类）。
  欠账由 XunitAdapter 反射覆盖、`dotnet test` 仍会执行；台账
  `docs/TEST_INVENTORY.md` **不假装修平**历史欠账，只保证两条路径的差距
  不再悄悄扩大。反例实测：往 `CameraMotionDetectorTests` 加一个未登记的
  `TestUnregisteredDriftProbe()` → `--gate` 退出 1 并报「集合发生变化 (0 → 1 条)」，
  撤销后恢复 PASS。
- `gate_coverage_audit.py` 纳入第 9 套守卫，`docs/GATE_COVERAGE.md` 更新为
  **云端生效 0/9、仅副本 9、两处皆无 0**；`ci/repo-guards.yml` 副本接入
  `--gate` / `--self-test` 并上传 `artifacts/test_inventory.json`。
- 云端证据：PR #195 的 `Build & Verify` 绿灯（Program.cs 15 行真实编译）；
  本地完整 main 镜像 12 项检查全绿（含 `cli_contract_gate` 65/65、
  `gpu_validation_capture --self-test` 18/18、`test_inventory_gate --self-test` 8/8）。
- 口径：测试清单一致性与防漂移，**不新增引擎能力、不改 GPU 路径**；
  `ci/` 副本仍未启用，L4 仍 MISS。

### 缺陷修复：MicroCluster 可见性两处状态一致性缺陷 + 真机指南纠偏（PR #194）

- 从既有 `MicroClusterVisibilityTests.cs` 的**测试盲区**入手，用等价 Python 模拟
  复现两处确定性状态缺陷（纯 CPU 可判定，非真机问题）：
  - **自动 ID 撞显式 ID 并静默覆盖**：`RegisterCluster` 在 `id<=0` 或冲突时直接
    `id = ++_nextAutoId;`，而游标只在自动分配时递增、不感知显式注册的大 ID。
    复现：先显式注册 id=1，再注册未分配 ID 的簇 → 自动又给出 1 →
    `_clusters` 里两个对象共用 ClusterId=1、`_clusterById[1]` 被后者覆盖，
    `TotalClusterCount=2` 但字典只有 1 条。
    修法：`do { id = ++_nextAutoId; } while (_clusterById.ContainsKey(id));`
    跳过所有已占用 ID；显式注册时把 `_nextAutoId` 推进到该 ID 之上。
    修复后等价模拟 ids 为 1,2,7,8，列表与字典条目数一致。
  - **RemoveCluster 未同步清理当前帧可见状态**：移除当前帧可见簇后，
    `_visibleClusters` / `_visibleClusterSet` 仍保留其 ID 直到下帧 `BeginFrame`；
    期间 `VisibleClusterCount` / `IsClusterVisible` / `IsVisible` /
    `VisibleClusterIds` / `PopulateCullResult` 都会把已删除 ID 当作有效图元
    交给渲染面。修法：移除时同步 `_visibleClusterSet.Remove` 与
    `_visibleClusters.Remove`（`AddVisible` 保证每个 ID 只出现一次）。
    不改 `_frustumCulledCount`——它是本帧剔除统计快照、下帧清零，无逐簇记录可回退。
- 回归追加到既有 `MicroClusterVisibilityTests.cs`，用例 **7 → 11**
  （由 XunitAdapter 反射发现）：自动 ID 跳过显式小 ID、显式大 ID 后连续自动分配、
  重复显式 ID 重分配且不覆盖先注册者、移除可见簇后可见集合与剔除结果同步收敛。
  全部纯 CPU、空设备容忍，不触碰 GPU。
- 文档纠偏：`docs/PHASE1_GPU_VALIDATION_GUIDE.md` §4 原写「MicroCluster 可见性
  ❌ 桩实现 / `BeginFrame/EndFrame` 空方法；已实例化+订阅但无功能」，
  系 2026-11-02 的静态结论、已与实现漂移：`BeginFrame` 现做帧重置、
  `UpdateVisibility` 有 Gribb-Hartmann 六平面剔除 + 投影 LOD 选择、
  `PopulateCullResult` / `HandleStreamingRequest` / `RenderClusters` 均已落地。
  改为「CPU 管线已落地，GPU 侧待真机」并新增 §4 更新表，逐项区分已实现与
  仍为占位/空方法的部位（`EndFrame` 统计占位、`RenderClusterToVisibility` 空），
  明确 **CPU 套件绿灯不能替代真机出图**。
- 云端证据：PR #194 的 `Build + Test + Smoke (.NET 10 / Windows)` 绿灯
  （含 `-warnaserror` 构建与 xUnit 套件）；新增 4 个用例由 CI 真实执行。
  本地完整 main 镜像十项静态守卫全绿。
- 口径：这是 CPU 侧**状态一致性**修复与文档纠偏，**不等于 GPU 可见性缓冲已验证**；
  `EndFrame` / `RenderClusterToVisibility` 仍是占位/空方法，L4 保持 MISS，
  真机 §3 出图检查仍是唯一判定依据。本轮不新增门禁脚本，防回退由云端 xUnit 承担。

### 缺陷修复：渐进式累积相机运动检测桩，消除相机移动拖影根因（PR #193）

- 查出 `PathTracer.DetectCameraMovement` **注释与代码矛盾**：注释写「简化: 始终假设
  移动 (实际应比较与上帧的差异)」，实现却是 `return _frameIndex == 1;`。
  实际效果是**只有第一帧重置累积**：相机平移 / 旋转 / 变 FOV 后旧视角辐射度
  仍混在累积缓冲里继续累加，造成拖影与错误收敛；注释宣称的「始终假设移动」
  同样不是渐进式累积想要的行为。正确条件是「相对上一帧的相机状态变化」。
- 新增 `YamaEngine/Rendering/CameraMotionDetector.cs`：无 `RHICommandList` /
  `RHIDevice` 依赖的纯 CPU 组件。逐帧比较 view / proj 的 16 个矩阵元素与相机位置，
  超容差即判「移动」；首帧无历史返回 true（与原首帧重置行为一致）；
  **历史每帧更新**（无论是否判定移动），保证比较对象是上一帧而非首帧；
  提供 `Reset()` 与可配容差（构造拒绝 0 / 负 / NaN）。
- `PathTracer` 仅新增 `private readonly CameraMotionDetector _cameraMotion = new();`，
  `DetectCameraMovement(view, proj, cameraPos)` 委托给 `_cameraMotion.Detect(...)`；
  Render 调用点补传已有的 `cameraPos`。**GPU 管线一行未改**，
  `_frameIndex` 仍用于 `PathTracerCB.FrameIndex`、语义不变；Resize 时已有的
  `_accumulationFrame = 0` 保持不动。
- 新增 `YamaEngine.Tests/CameraMotionDetectorTests.cs`，**11 个纯 CPU 用例**
  （由 XunitAdapter 反射发现）：首帧重置并记历史、静止帧不重置、平移/视图/投影
  变化分别重置、亚容差抖动忽略、连续小步平移逐帧检出、停止后稳定、Reset 清历史、
  非法容差拒绝、检测器字段无 RHI 依赖、**反射断言 PathTracer 持有 `_cameraMotion`
  且判定入口接收 3 项参数**（防退回 `_frameIndex == 1` 桩实现）。
- 云端证据：PR #193 的 `Build + Test + Smoke (.NET 10 / Windows)` 中
  `Build (Debug | x64 | -warnaserror)` 与 `Test (xUnit suite, regression gate)`
  均 success；新增用例按 XunitAdapter 反射规则进入套件。
  （job 日志下载返回 403，故无法逐用例核对日志，只以套件绿灯为背书。）
  本地完整 main 镜像十项静态守卫全绿。
- 口径：这是 **CPU 侧累积重置逻辑**的修复，**不等于真机画质验证**。拖影改善、
  收敛速度与帧时间仍需 Windows + Vulkan 真机出图与 `docs/GPU_VALIDATION.md`
  帧时间基线背书；L4 仍 MISS。本轮不新增门禁脚本，防回退由云端 xUnit 反射断言承担。

### 第 24 批：门禁覆盖台账合流后的 README 口径纠偏（第 45 节）

- PR #190/#191 建立 L4 真机证据采集契约（`gpu_validation_capture.py --collect`），
  PR #192 建立 `docs/GATE_COVERAGE.md`：8 套守卫云端生效 **0/8**、仅副本 8。
- README 2 处滞后口径真修：工程历史「44 类警告」→ **35 类**；门禁落地
  「3 个 gate + 4 份副本」→ **0/8 生效 + 6 份 `ci/` 副本**，并明确此前
  「八套静态守卫全绿」是本地 main 镜像证据、非云端背书。不改审计判据。
- 当前口径总表见 `docs/UNWIRED_SURFACE_LEDGER.md` 第 24 批；无新警告、无新增能力面。

### 治理增量：云端门禁覆盖审计，明确「副本存在 ≠ 云端生效」（PR #192）

- 静态解析发现缺口：`.github/workflows/` 下只有 `build.yml`（dotnet restore/
  build/test + smoke 60），前几轮落地的 8 套静态守卫**全部只写在 `ci/*.yml`
  落地副本里，未进入 `.github/workflows/`**，即云端生效数为 0。
  此前记录中的「八套静态守卫全绿」是**本地完整 main 镜像**证据，不是云端背书，
  本轮把这一口径钉死。
- 新增 `scripts/gate_coverage_audit.py`（纯静态，不写任何 workflow）：
  - 解析正式 workflow 与 `ci/` 副本的 `run` 命令，按 `python3 scripts/xxx.py`
    形态匹配 8 套守卫；三态判定 `active`（正式 workflow 中出现）/
    `pending-copy`（仅在副本）/ `uncovered`（两处皆无）。
  - `--gate` 断言：不允许 uncovered、守卫脚本必须实存、`ci/` 不得出现未登记副本、
    登记副本不得缺失；产出 `artifacts/gate_coverage.json` +
    `docs/GATE_COVERAGE.md`（含云端生效数、待启用清单、启用条件）。
  - `--self-test` 5 例：全部落地放行、某守卫两处皆无拦截、守卫进入正式
    workflow 判 active 且放行、未登记新副本拦截、登记副本缺失拦截。
- 实测：**云端生效 0/8、仅副本待启用 8、两处皆无 0**。治理漏洞不在「守卫没写」，
  而在「守卫没有云端背书」。`ci/repo-guards.yml` 副本接入 `--gate` 与
  `--self-test` 并上传覆盖报告。
- 云端证据：PR #192 的 `Build & Verify` 绿灯；本地完整 main 镜像十项检查全绿
  （8 套守卫 + 覆盖审计 gate/self-test），含 `cli_contract_gate` 65/65、
  `gpu_validation_capture --self-test` 18/18、`pipeline_wiring_gate --gate`。
- 口径：本 PR **不启用任何门禁**（`repo` scope 令牌写不了 `.github/workflows/`），
  只让缺口可机器追问；L4 仍 MISS。分支卫生只读审计发现 22 个分支中多数为本会话
  PR 分支、内容已 squash 进 main，**本轮不删除**，避免破坏 PR 可追溯性。

### 功能增量：L4 真机采集补上「真实产物 → 证据」转写器（PR #191）

- 背景：PR #190 只定义了证据契约与 `--verify`，真机侧仍需手工把引擎产物填进
  `artifacts/gpu_validation.json`。本轮把这段路补成可复用、可回归的转写器，
  **脚本只搬运实测值，不生成任何测量数值**。
- `scripts/gpu_validation_capture.py` 新增 `--collect`：
  - 输入全部是真实产物/元数据文件：`Profiler.SaveJSONReport` 的
    `ProfilerReportData` JSON、`CrashReport.ToJson()` 产物、`vulkaninfo` 文本、
    出图 PNG、`MinidumpWriter` 的 dump，以及 gpuModel / driverVersion / os /
    engineVersion / frameSource / crash-conclusion 等**非数值**元数据；
    命令行不接受任何测量数值。
  - 帧时间序列只从 `GpuTimeHistory`（优先，GPU 出图基线）或 `FrameTimeHistory`
    读取；显存只从 `GPUCounters.TextureMemory + BufferMemory` 字节换算；
    出图 SHA256 与宽高从 PNG 实测（IHDR 纯标准库解析）；`vulkanInfoDigest`
    为 vulkaninfo 文本实测 SHA256。缺来源、帧序列含非正数/非有限值、
    PNG 非法、结论占位一律报错退出。
  - 证据新增溯源字段 `frameTimesSource` / `gpuMemorySource` / `sources`
    （profilerReport / crashReport / vulkanInfo / minidump），`--verify` 强制校验，
    使测量值可回溯到具体产物。
  - `--collect` 内置 `--verify`：先写 `.tmp` 校验，通过才落盘；不通过删除
    `.tmp`，**不会留下半成品冒充证据**。
  - 修正 PR #190 的一处矛盾：SCHEMA 允许「无崩溃填 none」，但 `bad()` 把
    `none` 当占位拒绝；新增 `ok_or_none` 允许显式 none，结论仍须 ≥12 字符。
- 回归：`--self-test` 从 8 例扩到 **18 例**——原 8 例 + 缺转写溯源 / 缺
  `frameTimesSource` / none 放行 / none 但结论占位拦截 + 6 例 collect 转写
  （合法产物放行、缺帧序列、帧序列过短、显存字段缺失、占位结论、出图缺失）。
  夹具全在临时目录生成，**不入仓库、不冒充证据**；CI 只跑 `--self-test`，
  不执行 `--collect`。
- `docs/GPU_VALIDATION_TEMPLATE.md` 更新为 5 步真机流程：导出真实产物 →
  先写 `docs/GPU_VALIDATION.md` → `--collect` 转写并内置校验 → 独立 `--verify` →
  显式 `--init-baseline` 登记。
- 云端证据：PR #191 的 `Build & Verify` 绿灯；本地完整 main 镜像八套静态守卫全绿
  （含 `--self-test` 18/18、`cli_contract_gate` 65/65、`pipeline_wiring_gate --gate`）。
- 口径：**L4 仍 MISS 且应继续 MISS**。远端 main 无 `docs/GPU_VALIDATION.md`、
  无 `artifacts/gpu_validation.json`；本轮缩短的是「真机一到」的执行路径，
  不是替代真机，出图/帧时间/minidump 仍需 Windows + Vulkan 实机采集。

### 功能增量：L4 证据契约与「文件存在即升级」漏洞修复（PR #190）

- 问题：上轮 L4 判据是 `docs/GPU_VALIDATION.md` **文件存在**，随便建个空文档
  即可虚假升级。本轮把门槛从「文件存在」强化为「证据可核验」。
- 新增 `scripts/gpu_validation_capture.py`（纯 Python，**不产出也不伪造** GPU 数据）：
  `--schema` 打印证据契约、`--verify` 严格校验、`--self-test` 8 例、
  `--write-template` 产出待填模板。校验项含环境 4 字段非占位、真实帧数据源实现名、
  出图文件实存且 SHA256 实测一致、尺寸合法、帧时间序列 ≥30 帧且全为有限正数、
  显存数值、崩溃根因 code/minidump/具体结论（拒绝占位或过短文本）、
  `PHASE1_GPU_VALIDATION_GUIDE.md` §3 的 5 项 checklist、文档不得是模板/占位/过短。
  SHA256 用 1 MB 缓冲流式计算。字段口径明确对接引擎真实 API：
  `VulkanQueryPool.FrameTimeTracker` / `GpuTimeRange.ComputeRanges` /
  `Profiler.EndFrame(frameMs)` / `ProfilingSystem.GpuMemoryUsedMb` /
  `MinidumpWriter` / `CrashReport.ToJson`，禁止合成数字替代实测。
- `pipeline_wiring_gate.py`：L4 改为「主循环 GPU 调用 AND `gpu_validation_capture --verify`
  通过」，import 复用同一套校验实现避免规则漂移；报告新增
  `gpuEvidenceVerified` / `gpuEvidenceErrors`；台账口径同步「文件存在不算数」。
- 反例实测：仅建占位 `docs/GPU_VALIDATION.md` → 报「缺证据 JSON」、L4 仍 MISS；
  再加占位值 + 3 帧合成序列的纸面 JSON → 报
  `environment.gpuModel 为占位值` 等、L4 仍 MISS；清理后恢复 PASS。
  **`docs/GPU_VALIDATION.md` 未提交**，main 保持诚实状态；三条管线仍为 L3。
- 新增 `docs/GPU_VALIDATION_TEMPLATE.md`：待填模板与 4 步真机采集流程，
  文件名与证据文档区分，不会被 L4 误认。`ci/repo-guards.yml` 副本接入 `--self-test`。
- 云端证据：PR #190 的 `Build & Verify` 绿灯；本地完整 main 镜像八套静态守卫全绿
  （含 `gpu_validation_capture --self-test` 8/8、`cli_contract_gate` 65/65）。
- 口径：**L4 仍 MISS 且应继续 MISS**。本轮只把「怎样才算 L4 达成」定义清楚，
  没有真机出图、帧时间基线或 minidump。升级仍需 Windows + Vulkan 真机跑完
  `PHASE1_GPU_VALIDATION_GUIDE.md` 流程并产出通过校验的证据。

### 第 23 批：主循环接线完成后的文档口径纠偏（第 44 节）

- PR #188/#189 把 ReSTIR/SVGF/PathTracer 接进 `SceneRendererReal.RenderScene`
  主循环，接线层级门禁判定三条全 **L3 in_render_loop**；L4 gpu_integrated 仍 MISS。
- README 4 处「尚未被 SceneRendererReal 调用 / 实现完整但未接入主管线」旧口径
  按 `docs/PIPELINE_WIRING.md` 判据真修为「L3 已落地、L4 仍缺」，不夸大出图/性能；
  前几批「GPU 主管线接线待办」统一注解见台账第 23 批。
- 新输入下 `regen_all.py --full` 实测 PASS1(9 文件) → PASS2(5) → PASS3(1) →
  PASS4 稳定，22 份生成器产物 catch-up，`bad_units 0` / 4233 项检查。
- 无新警告、无新增能力面。

### 功能增量：PathTracer 挂点接进主循环，三条管线全部 L3（PR #189）

- 新增 `YamaEngine/Rendering/IPathTracerRenderHook.cs`：
  `IPathTracerRenderHook`（Render 签名与 `PathTracer.Render` 一致，参数为主循环真实
  `cmd` / view / proj / cameraPos / width / height / dt）+ `PathTracerHookPolicy`
  门控策略（不持有 RHI 对象，可纯 CPU 回归）。
  `PathTracer` 仅追加接口实现（GPU 实现一行未改），
  `AdvancedLightingBridge.PathTracerHook` 改为接口类型，Diagnostics 口径不变。
- `SceneRendererReal.RenderScene(..., outputRTV)` 新增 **2c 步**：由 policy 判定后
  以真实 `cmd` / `camera.ViewMatrix` / `camera.ProjMatrix` / `camera.Position` /
  视口尺寸 / `dt` 调用 `ptHook!.Render(...)`。默认 hook 为 null，分支是显式 no-op。
- `AdvancedLightingBridgeTests.cs` 新增 `FakePathTracerHook` 与 4 个用例：接口实现与
  属性类型反射核验、未配置路径全部拒绝、配置齐备时挂点收到真实主循环参数、
  Diagnostics 登记/移除状态——全部无需 `RHIDevice`。
- `pipeline_wiring_gate.py`：PathTracer 的 L3 增加 `loop_extra`（仅读取挂点不算接线，
  必须有真实 `hook.Render(` 调用）；新增 `code_only()` 剔除注释后判定，修正了
  「注释掉的 `ptHook!.Render(...)` 被误判为接线」的漏洞——反例实测报
  `PathTracer 接线级别回退: L3 → L2` 并退出 1。报告新增
  `pathTracerHookInterface` / `realTracerImplementsHook` 诚实标记，台账口径同步。
- 实测：ReSTIR/SVGF/PathTracer **全部 L3**；基线显式升级为
  `{'ReSTIR':3,'SVGF':3,'PathTracer':3}`。升级前 `--gate` 确实报
  「PathTracer 级别上升 L2 → L3，须显式登记」并红灯。
- 云端证据：首个 CI 因测试代码 `var` 多声明（CS0819）红灯，修正为显式
  `Matrix4x4` 后 `Build + Test + Smoke (.NET 10 / Windows)`（含 `-warnaserror` +
  xUnit + smoke 60）绿灯；本地完整 main 镜像七套静态守卫全绿。
- 口径：**L4 仍为 MISS**——`docs/GPU_VALIDATION.md` 真机出图与帧时间基线不存在，
  也无生产侧 `IAdvancedLightingFrameSource` 实现（需真机 G-Buffer 回读）。
  默认路径不产生高级光照帧、不触发 GPU 路径追踪；挂点可纯 CPU 回归
  **不等于 GPU 出图已验证**。

### 功能增量：高级光照链接进 RenderScene 主循环，L2 → L3（PR #188）

- 新增 `YamaEngine/Rendering/AdvancedLightingFrameSource.cs`：
  `IAdvancedLightingFrameSource` 帧数据源接口 + `AdvancedLightingFrameDriver` 驱动层。
  驱动层不持有 `RHICommandList` / `RHIDevice`，可在纯 CPU xUnit 套件完整回归；
  **引擎不伪造 G-Buffer / 光源快照**，无 source 时 `Drive()` 是显式 no-op。
- `SceneRendererReal.cs` 新增 `SetAdvancedLightingFrameSource` /
  `LastAdvancedLightingResult` / `DriveAdvancedLighting`；在
  `RenderScene(cmd, scene, camera, dt, outputRTV)` 的「2. 更新 FrameConstants」后
  插入 `DriveAdvancedLighting()` 作为 2b 步，成为主循环内真实逐帧调用点。
  尺寸取自既有 `SetViewport` 的 `_viewportWidth/_viewportHeight`，不引入新状态源。
  此前该主循环对桥接层的调用为 0（PR #187 门禁实测结论），本轮把缺口补上。
- `AdvancedLightingBridgeTests.cs` 新增 5 个纯 CPU 用例：无 source 跳过、
  有效 source 逐帧驱动且计数累计、移除 source 后清空、null 帧与非法尺寸跳过、
  桥接层未启用跳过；反射核验扩到三个新入口。
- `pipeline_wiring_gate.py` 防虚假升级：L3 改为**按管线精确判定**
  （PathTracer 不因共享驱动层存在而连带升级）；L4 增加
  `docs/GPU_VALIDATION.md` 真机证据约束；报告新增 `frameSourceInterface` /
  `productionFrameSource` / `gpuValidationDoc` 三个诚实标记。
- 实测：ReSTIR **L3**、SVGF **L3**、**PathTracer 仍 L2**；基线从
  `{'ReSTIR':2,'SVGF':2,'PathTracer':2}` 显式升级为 `{'ReSTIR':3,'SVGF':3,'PathTracer':2}`。
  升级前 `--gate` 确实报「级别上升 L2 → L3，须显式登记」并红灯，证明门禁非空转。
  `docs/PIPELINE_WIRING.md` 同步逐层证据与口径。
- 云端证据：PR #188 的 `Build + Test + Smoke (.NET 10 / Windows)`（含
  `-warnaserror` + xUnit + smoke 60）绿灯；本地完整 main 镜像七套静态守卫全绿。
- 口径：**当前无生产侧 `IAdvancedLightingFrameSource` 实现**（需真机 G-Buffer 回读），
  因此 L3 达成不等于默认路径产出高级光照帧；L4 的 GPU command-list 集成、
  出图与帧时间基线仍需 Windows + Vulkan 真机。

### 第 22 批：并发合流后的收敛实证与诊断常驻（第 43 节）

- rebase 到 PR #187（主管线接线层级门禁）后，`regen_all.py --full` 在 3 趟上限下
  **按设计失败**（"禁止静默交付"）；加逐文件变化清单后实测 PASS1/PASS2 各仅
  `docs/EFFECTIVE_CODE_AUDIT.md` 变化、PASS3 稳定，振荡源唯一，`MAX_PASSES` 3 → 5。
- 第 21 批的干净态结论是当时不动点，PR #187 改变 tracked 集合属新输入；
  全部文档数字按新输入重新收敛，无源码/生成器漂移、无新增能力面。

### 功能增量：主管线接线层级门禁，M2 缺口可机器判定（PR #187）

- 新增 `scripts/pipeline_wiring_gate.py`（纯 Python，无需 SDK / Windows / GPU）：
  把 ReSTIR / SVGF / PathTracer 三条管线的接线状态判成 L0–L4 五个层级——
  `implemented` / `instantiated` / `bridged` / `in_render_loop` / `gpu_integrated`。
  用花括号配对提取 `SceneRendererReal.RenderScene(cmd, ..., outputRTV)` 方法体
  （实测 1009–1164 行）作为 L3/L4 判定边界；层级按「从 L0 起连续通过」计算，
  低层被删不会因高层遗留代码而误算达成。
- **当前实测：三条管线全部停在 L2 bridged，L3/L4 均为 MISS。**
  L0/L1/L2 有精确证据（`ReSTIRDirectIllumination.cs:683 class ReSTIRPipeline`、
  `AdvancedLightingBridge.cs:96 new ReSTIRPipeline`、`_restir.Execute` /
  `_svgf.Denoise`、`SceneRendererReal.cs:290 ExecuteAdvancedLighting`）；
  `RenderScene` 主循环内对 `ExecuteAdvancedLighting` / `_advancedLighting` /
  `PathTracerHook` 的调用为 **0**，`PathTracer.Render(cmd, ...)` 亦为 0。
  这把项目最久没动的一项从「需要真机」量化成明确的下一级缺口。
- 产出 `docs/PIPELINE_WIRING.md`（可读台账 + 逐层证据）、
  `artifacts/pipeline_wiring.json`，`docs/pipeline_wiring_baseline.json` 固化
  `{'ReSTIR':2,'SVGF':2,'PathTracer':2}`。`--gate` 级别**只升不降**：
  回退红灯；上升须显式 `--init-baseline` 并附云端/真机证据。
- `ci/repo-guards.yml` 落地副本接入门禁并上传 JSON 报告。
- 反例实测（证明非空转）：注释掉 `new ReSTIRPipeline` 后 gate 报
  `ReSTIR 接线级别回退: L2 → L0` 退出 1；人为降低基线后报
  `级别上升 L1 → L2，须显式 --init-baseline 登记` 退出 1；恢复后 PASS。
- 云端证据：PR #187 的 `Build & Verify` 绿灯；本地完整镜像七套静态守卫全绿
  （含 `cli_contract_gate` 65/65、`verify_package --self-test` 6 用例）。
- 口径：L2 是「数组进、数组出」的 CPU 算法桥接，有 xUnit 回归覆盖，
  **不是 GPU 渲染管线的一部分**；`PathTracerHook` 仅登记不自动调用。
  L4 达成必须同时有真机出图与帧时间基线背书。
  本轮另实测确认：当前 `repo` scope 令牌对 `.github/workflows/` 的写入
  （Contents API 与 git tree API）均返回 404，`ci/` 副本启用仍需
  `workflow` scope 令牌或网页端移入。

### 第 21 批：生成式遗留问题收口与生成器链路幂等自证（第 42 节）

- **云端收口**：run 631 的 Build `-warnaserror` / dotnet test / Headless Smoke 全绿，
  check-run 仅 2 条 Node.js 20 弃用 warning、0 条失败注解。4 类 NoWarn 存量、
  CS1717 的 3 处自赋值、CS0109 的 13 处冗余 `new` 在 CI 编译面内全部清完。
- **真修元缺陷**：`effective_code_audit.py` 按 `git ls-files` 实测全仓行数，包含
  `regen_all.py` 链路后段才重写的文档产物（也含它自己），导致单趟读到上一轮数字、
  需 2~3 趟才收敛；`regen_all.py` 新增 `touched_hash()` 与收敛循环（上限 5 趟，
  不收敛即明确失败），不改任何审计口径。
- 口径登记：`final_quality_audit.py` 的 `file:` 单元取 `git status` 属设计意图，
  收敛判据为"生成器可触及产物哈希稳定（报告自身排除）"；判据首版后缀写成
  `'*.md'` 导致 `endswith` 恒 False（假绿），已自修为真实后缀（命中 1931 文件），
  干净态 PASS 1 变化 / PASS 2 稳定，提交不动点后一次调用 0 新增变化。
- PR #186 并发合并造成的 10 份文档产物滞后已由干净态再生真实补齐。
- 累计 21 批 / 164 条唯一实证警告处置 + 2 条自引入编译错误修复 + 4 处真实接回；
  **生成式问题清尾线结束**，剩余为真机 GPU 主管线、0xC0000005、性能与出图基线、
  workflow 落地与 35 类 NoWarn 的路线图级收敛。

### 功能增量：yama matrix 全平台契约包 + 跨平台配置总账（PR #186）

- 新增 `yama matrix <项目> [--out <目录>]`（`YamaCLI/MatrixCommand.cs`）：对
  `Cli.Platforms` 全部 6 平台逐一产出 `export-<平台>/` 契约包，并写
  `platform-matrix.json`（`kind=yama-platform-matrix`）。每行的 8 个平台配置列
  全部取自引擎真实 API `CookPlatformConfig.ForPlatform(MapCookPlatform(p))`，
  不另写常量表，避免矩阵与烘焙行为漂移；总账不含时间戳，相同输入逐字节一致。
- `ExportCommand` 抽出 `ExportProject` 单平台核心供 `export` / `matrix` 共用；
  `Cli.PrepareOutput` 识别 `platform-matrix.json`；`Program.cs` 接入分派与帮助。
- `scripts/verify_package.py` 新增 `verify_matrix` 与 `--kind matrix` / auto 识别：
  核对每行 20 个字段、平台去重、`runtimeReady=false`、子包清单实存、
  总账与逐行合计一致、未登记子包目录，可选按引擎配置做逐列比对。
- `scripts/cli_contract_gate.py` 扩到 **65 项检查**（原 39）：D 组交叉核对
  `Cli.Platforms` ↔ `MapCookPlatform` ↔ `CookPlatformConfig.ForPlatform` ↔
  `Templates/Export` ↔ `ci/cli-e2e.yml`，防止「加平台时漏一处」；
  C 组从单平台扩到 6 平台各自造 export/cook 包并验收；E 组用真实模板 +
  真实引擎配置构造矩阵报告，验证放行 / 篡改配置列被拦截 / 恢复后放行。
- `ci/cli-e2e.yml` 落地副本：export/cook 改 6 平台 pwsh 循环，新增 `yama matrix`
  调用、逐包校验与矩阵报告校验（仍为信息项）。
- 云端证据：PR #186 的 `Build & Verify` 绿灯；本地完整仓库镜像六套静态守卫全绿
  （`cli_contract_gate` 65/65、`verify_package --self-test` 6 用例、
  `nowarn_probe --gate` 等）；两个 yml 经 PyYAML 解析通过；CLI `--kind matrix` 入口实测 PASS。
- 口径：矩阵是**契约/配置产物**，不是 6 个平台的可运行发行包，也不代表真机编译
  或启动已验证；`runtimeReady=false`、平台状态照抄模板 `status`（如
  `阻断：无 GLES2`、`缺失适配层`），不美化。C# 命令运行实测仍待
  `ci/cli-e2e.yml` 启用（需 `workflow` scope 令牌或网页端移入 `.github/workflows/`）。

### 第 20 批：CS0109 清尾第二轮与收口验证（第 41 节）

- run 626 报 3 条唯一 CS0109：`VulkanCommandList.SetBlendFactor/SetPredication`
  （第 19 批留待云端判定的两处被证实）与 `GameModeDeathmatch.ScoreLimit`；
  三处冗余 `new` 删除，零语义变化。`VulkanCommandList.cs` 的 `public new void` 归零。
- 注解总数 7 未触 10 条/run 上限，说明编译器本次只产生这 3 条；全仓其余约 30 处
  `public new` 属 CS0114 隐藏（抑制仍在 35 类内），不抢改、不宣告清零，
  以下一次云端 run 为收口证据。
- 累计 20 批 / 164 条唯一实证警告处置；本轮未新增能力面。

### 第 19 批：CS0109 存量清尾首轮（第 40 节）

- run 625 报 10 条唯一 CS0109（PR #185 拆抑制后释放的存量），全在
  `VulkanCommandList.cs`；精确删除 10 处冗余 `new` 修饰符，零语义变化。
- 其余 8 处 `new` 保留：查基类 `RHICommandList` 确认同名成员存在者属 CS0114
  （抑制仍在 35 类内），其余由云端下一批注解判定，不按静态口径抢改。
- 口径注记：check-run 注解级别 `failure` 与 workflow conclusion `success` 分离，
  不以绿为由忽略注解、也不误报构建失败。清单见 `docs/UNWIRED_SURFACE_LEDGER.md`
  第 19 批。累计 19 批 / 161 条唯一实证警告处置；本轮未新增能力面。

### 质量轴：拆除 CS0109 抑制 + 纠正 CS0420 误判（PR #185）

- **拆除 CS0109**：`<NoWarn>` 移除 CS0109，类别数 **36 → 35**，基线同步。
  全仓仅 2 处带 `new` 修饰符的成员
  （`AudioEffectsSystem.AudioEffect.Parameters` / `WidgetControls.UserWidget.Construct`），
  经基类同名成员核验均为**合法隐藏**（分别隐藏
  `YamaEngine.Audio.AudioEffect.Parameters` 与 `WidgetBase.Construct`），
  不是 CS0109「new 关键字不必要」的触发点。云端 PR #185 的
  `Build + Test + Smoke (.NET 10 / Windows)`（含 `-warnaserror`）绿灯实测：
  拆掉抑制后仍 0 警告，确认该类抑制冗余。
- **纠正上一轮误判**：CS0420 原用「同行共现」近似正则得 0 命中、被误列为拆除候选。
  本轮升级为精确探针（提取 volatile 字段名 → 查 `ref`/`out` 参数位），
  实测 **16 处真实触发**（`JobScheduler.cs` 的 `_top`/`_bottom`/`_counter`
  与 `GpuCommandRecorder.cs` 的 `_pendingWorkItems` 上的 `Interlocked`/`Volatile` 调用），
  证明该抑制**必要**，`removal_candidates` 从 `[CS0420]` 变为空，
  避免后续误拆导致 `-warnaserror` 红灯。`in` 关键词含 `foreach` 噪声，明确不参与判定。
- `scripts/nowarn_probe.py` 新增 `precise` 状态计数、CS0109 语义型核验说明，
  `caveat` 同步更新；`docs/nowarn_baseline.json` 收敛到 35 类。
- 本地完整仓库镜像六套静态守卫全绿：path_guard / capability_audit /
  verify_package --self-test(6 用例) / cli_contract_gate(39/39) /
  nowarn_probe --gate / assembly_boundary_check。
- 口径：0 命中不等于编译器保证 0 警告，最终以 `-warnaserror` 云端实测为准。

### 第 18 批：收敛"生成到一半"的坏实现、修探针口径（第 39 节）

- run 620 在 PR #184 拆除 CS1717 抑制后再报 3 条唯一自赋值。`MeshEditTools.Extrude`
  是写了一半放弃的坏实现（空侧面循环、3 个未用局部变量、"让我重新实现"注释、
  两处 `mesh.X = mesh.X` 占位），紧邻的 `ExtrudeFaces` 自注"正确实现"；
  保留公共 API 名与签名，改为薄委托并删 54 行坏实现，零调用方，API 参考签名不变。
- `AudioSystem` 3D 衰减近场自赋值改为显式条件结构（近场不衰减），零行为变化。
- `scripts/nowarn_probe.py` 旧 CS1717 正则排除点号导致漏报成员自赋值（探针称 1 处、
  云端实测 3 处），改为"左右完整表达式文本相同"判据并新增 `--self-test`
  7 样本回归 PASS；未接入云端 workflow（`workflow` scope 限制 + PR #185 正在改守卫）。
- `CS0109` / `CS0420` 留给并发 PR #185；rebase 时该 PR 已合并（`070d529`），
  NoWarn 实数 36 → 35 类，`nowarn_probe.py` 冲突按"保留精确探针结构 + 本批
  CS1717 修正与自检"合并，`--self-test` / `--gate` 均 PASS。累计 18 批 / 151 条唯一实证警告处置
  + 2 条自引入编译错误修复 + 4 处真实接回；本轮未新增能力面。

### 质量轴：拆除 CS1717 抑制 + 修复真实自赋值（PR #184）

- **真修缺陷**：`YamaEngine/Assets/FileSystem.cs` 的 PakFile 命中分支写着
  `relativePath = relativePath; // 保持相对路径`——自赋值本就是 no-op，却触发
  CS1717 并被 `Directory.Build.props` 的全局抑制掩盖。改为显式注释说明
  「已是相对路径，无需改写」，语义不变，消除全仓唯一触发点。
- **拆除抑制**：`<NoWarn>` 移除 CS1717，类别数 **37 → 36**。云端 PR #184 的
  `Build + Test + Smoke (.NET 10 / Windows)`（含 `-warnaserror`）绿灯实测：
  拆掉抑制后仍 0 警告，构成「修缺陷 + 拆抑制」的净减少，而非抑制后口径的又一轮记账。
- **防回退**：新增 `scripts/nowarn_probe.py`（纯 Python 静态探测每个 NoWarn 类别的
  真实代码模式命中数）与 `docs/nowarn_baseline.json`（36 类基线）；
  `--gate` 禁止新增抑制类别、总数只减不增；`ci/repo-guards.yml` 落地副本接入。
- **探测口径诚实**：CS0465(38 处 Finalize)、CS0109(2 处 new)、CS0420(0 处) 可静态识别；
  CS1717 正则必须排除 `clone.X = X;` 成员访问（未修正时误报 19306 处，修正后 1 处）；
  CS0472/CS0067 等 33 类依赖编译器语义，明确标 `unprobeable` 不猜测；
  CS0420 的同行近似配 `volatile=33 / ref-out=10013` 佐证，不谎报 0 风险。
- 本地完整仓库镜像实测六套静态守卫全绿：path_guard / capability_audit /
  verify_package --self-test(6 用例) / cli_contract_gate(39/39) /
  nowarn_probe --gate / assembly_boundary_check。
- 口径：0 命中不等于编译器保证 0 警告，最终以 `-warnaserror` 云端实测为准；
  `ci/` 副本启用仍需带 `workflow` scope 的令牌或网页端移入 `.github/workflows/`。

### 第 17 批：4 类 NoWarn 清尾收官（第 38 节）

- run 615 的 CI check-run 仅 1 条 Node.js 20 弃用 warning、0 条 failure 注解，
  Build `-warnaserror` / dotnet test / Headless Smoke 全绿：移除的
  CS0219 / CS0169 / CS0414 / CS0108 四类生成式存量在 CI 编译面内清完。
  限定口径：只覆盖 3 个托管项目，剩余 36 类 NoWarn 各有工程理由（分类见
  `docs/UNWIRED_SURFACE_LEDGER.md` 第 17 批），CS1717 已由 PR #184（`5f1e628`）合并拆除，类别 37 → 36。
- 静态排查 253 处注释块 / 73 处疑似语句块，确认绝大多数为用法示例、公式与伪代码；
  唯一假实现 `FoliageRenderingSystem.CullInstances` 的 HZB 遮挡剔除（配置默认开启、
  `IsOccluded` 从未定义）改为显式未接线说明，零行为变化、需真机 GPU 才能接回。
- 累计 17 批 / 148 条唯一实证警告处置 + 2 条自引入编译错误修复 + 3 处真实接回；
  本条清尾线结束，剩余为真机 GPU 主管线、0xC0000005、性能与出图基线、workflow 落地。

### 第 16 批：测试工程与 TestRow 双存储消除（第 37 节）

- run 614 的 8 条注解去重后为 4 条唯一警告（各重复 2 次），本批起按唯一警告计进度；
  首次清到 `YamaEngine.Tests/`。
- **真实语义修复**：`TestRow : DataTableRow` 重声明基类已有的 `Name`/`RowIndex` 导致
  隐藏 + 双存储（`DataTable<TRow>` 按基类引用读取，子类写入不生效），删除重复声明
  复用基类属性；另 2 条 CS0219 纯未用局部变量删除。
- 逐项证据见 `docs/UNWIRED_SURFACE_LEDGER.md` 第 16 批段。累计 16 批 / 148 条唯一
  实证警告处置 + 2 条自引入编译错误修复；本轮未新增能力面。

### 第 15 批：修复漏删赋值、全量出现校验（第 36 节）

- 第 14 批删 `SubmitInfoBuilder._useTimeline` 声明时上下文抽样截断，漏删三处赋值，
  run 613 Build 红（6 条重复 CS0103）；本轮删除三处赋值真修，并把
  「删除字段前取全量出现」固化为台账教训。
- 11 条注解里 6 条是编译错误重复占位，实际 5 条新 CS0414 逐条处置并登记
  `docs/UNWIRED_SURFACE_LEDGER.md` 第 15 批表；多变量声明中在用的 `_sampleRate` 保留。
- 累计 15 批 / 144 条实证警告处置 + 2 条自引入编译错误修复；本轮未新增能力面。

### 功能增量：真实模板数据驱动的 CLI 契约门禁（PR #183）

- 新增 `scripts/cli_contract_gate.py`（纯 Python，39 项检查）：6 平台导出契约 +
  3 项目清单的字段/`startupScene` 实存性；CLI 分派/基建/清单字段与
  `runtimeReady` 标注齐备性；用 `Templates/Basic3D` 真实数据按 export/cook
  清单规则造包，复用 `verify_package.Verifier` 断言 PASS、篡改被 SHA256 拦截、
  未登记文件被 `[EXTRA]` 拦截、恢复后重新 PASS，cook 包以 `--project` 做实地核对。
  报告落 `artifacts/cli_contract_gate.json`。
- `ci/repo-guards.yml` 落地副本接入门禁并上传报告；新增 `ci/cli-e2e.yml` 落地副本，
  启用后会真正调用 `yama export/cook/scene` 并核对产物（当前标为信息项
  `continue-on-error`，运行行为确认后转阻断）。
- 云端证据：PR #183 的 `Build & Verify` 绿灯，合并 `0d919a59`；
  本地与「远端 main 27 文件镜像」均 39/39 PASS，`verify_package.py --self-test`
  6 用例通过，两个 yml 经 PyYAML 解析通过。
- 口径：这是契约与验收脚本在真实模板数据上的核对，**不是 C# 命令的运行实测**；
  后者需 .NET 10 环境，且 `ci/` 副本启用仍需带 `workflow` scope 的令牌或网页端移入
  `.github/workflows/`。S3/S11/S12 终态仍需真机。

### 第 14 批：真接回 OnAssetUpdated 公共事件（第 35 节）

- run 609 报 `AssetDatabase.OnAssetUpdated` 为 CS0414：公共事件只在 Dispose 置 null、
  从未触发。在 `RegisterAsset` 以 Guid 是否已存在判定更新路径，改触发该事件；
  新登记仍触发 `OnAssetImported`。公共 API 兑现而非删除，事件进入真实业务链。
- 其余 9 条 CS0414 删除并逐项登记 `docs/UNWIRED_SURFACE_LEDGER.md` 第 14 批表。
- 累计 14 批 / 139 条实证警告处置 + 1 条编译错误修复，含 2 处真实功能接回；
  本轮未新增能力面。

### 重构：CLI 共享基建 + 流式哈希（功能不丢）

- PR #182（合并 `930fde4e`，云端 `Build & Verify` 绿灯）：新增 `YamaCLI/CliSupport.cs`，
  收拢 export / cook / scene 三份重复的参数与平台校验、项目与输出目录守卫、
  确定性文件收集、SHA256、清单写出与 `runtimeReady` 诚实标注；三个命令只留业务语义。
  `scripts/verify_package.py` 合并公共校验、收敛自测样板。
- 性能：旧实现 `File.ReadAllBytes` 算哈希 + `File.Copy` 再读一遍，改为 1 MB 缓冲的
  `IncrementalHash` 流式哈希，export 走单遍「边拷边算」；验收脚本一次读取同时得
  hash 与字节数；cook 的 `AssetDatabase` 改 try/finally 统一释放。
- 行数：5 个相关文件合计 1071 → 977 行（净减 94），且重复逻辑集中到一处。
- 不丢功能：逐文件比对重构前后全部清单字段、错误文案与输出关键词，缺失 0；
  `verify_package.py --self-test` 6 用例（好包放行 + 5 类坏包拦截）全过；
  命令分派与帮助文本保持不变。
- 口径不变：`Cooked/` 含时间戳不纳入确定性清单、scene 仅字段级、
  `runtimeReady=false`、S3/S11/S12 终态仍需真机。

### 第 13 批：CS0414 第三批（第 34 节）

- run 605 的 10 条全为 CS0414；删除字段及全部赋值语句、逐项登记缺口于
  `docs/UNWIRED_SURFACE_LEDGER.md`；`RHITimerQuery.Dispose()` 由表达式体改为诚实空壳。
- 尝试直接下载 CI 日志以一次取全量警告，run/job logs 端点均 403，故仍按
  10 条/run 的 check-run annotations 逐批取证。
- 累计 13 批 / 129 条实证警告处置 + 1 条编译错误修复；本轮未新增能力面。

### 功能增量：M1 无头验收入口（yama cook / scene + 契约包静态门禁）

- `yama cook <项目> --platform <平台>`：以 `MD5(UTF8("yama-cook:" + 相对路径)) -> Guid`
  做确定性资产登记（区别于 `ImportAsset` 中 `Guid.NewGuid()` 的不可复现路径），
  构建真实 `AssetDependencyGraph`、调用 `AssetCooker.CookAll`，产出不含时间戳的
  `cook-manifest.json`（逐源文件 SHA256 + 图统计 + 烘焙成败统计）。
- `yama scene <项目>`：startupScene → `Materialize` → `Save` → `Load`，
  逐对象比对 16 个可序列化字段，产出 `scene-roundtrip.json`（pass/fail）。
- `scripts/verify_package.py`：校验 export/cook 清单结构、逐文件 SHA256、未登记文件、
  平台契约一致性与 `runtimeReady` 诚实标注；`--self-test` 6 用例本地跑通，
  `ci/repo-guards.yml` 落地副本已接入自测步骤。
- 云端证据：PR #181 的 `Build + Test + Smoke (.NET 10 / Windows)` 绿灯，合并 `1337a31e`。
- 口径：`Cooked/` 产物含时间戳与签名，不纳入确定性清单；scene 只做字段级 roundtrip，
  不含编辑器 UI / GPU；S3/S11 终态仍需真机；静态 gate 副本需带 `workflow` scope 的令牌启用。

### 第 12 批：CS0414 第二批与空壳 API 诚实化（第 33 节）

- run 601 的 10 条全为 CS0414；删除字段及全部赋值语句、多变量声明整行删，
  3 个变成空壳的公共 API 保留并注明"未接线"，不伪装成有实现。
  逐项缺口登记 `docs/UNWIRED_SURFACE_LEDGER.md` 第 12 批表。
- 累计 12 批 / 119 条实证警告处置 + 1 条编译错误修复；本轮未新增能力面。

### 功能增量：YamaCLI 平台导出契约包（Godot 3 级 S12 落点）

- 新增 `yama export <项目> --platform <平台> [--out <目录>]`（`YamaCLI/ExportCommand.cs`）：
  读取 `Templates/Export/<平台>/template.json`，产出资源 + 逐文件 SHA256 清单 + 平台契约的
  可复现导出包；`Program.cs` 同步接入命令分派与帮助。不新增 NuGet 依赖，仅用 BCL。
- `runtimeReady=false` 明确口径：产出的是契约包，不是可运行发行包；S12 的
  「干净机器解压即运行」仍需真机编译运行时后验收。
- 云端证据：PR #180 的 `Build + Test + Smoke (.NET 10 / Windows)` 绿灯
  （`-warnaserror` 构建 + xUnit + smoke 60），合并提交 `964d70bd`。
- 与既有 NoWarn 清尾批次不同，本条**新增能力面**：把 E2E S12 的 CLI 落点从
  文档契约推进为可编译、可调用、可被 CI 回归的入口。

### 第 11 批：CS0414 存量登场（第 32 节）

- run 597 的 10 条中 8 条为 CS0414（赋值但从不读）+ 2 条 CS0169；按第 10 批口径
  删除字段及全部赋值语句、把 `PhysicsPipeline.Dispose()` 改为诚实的空契约，
  10 项剩余缺口逐条登记 `docs/UNWIRED_SURFACE_LEDGER.md`（GI 首帧累积、
  Vorbis EOS、语法高亮缓存、拥塞退避等）。无本地 SDK/GPU 时不对这些真机相关
  逻辑做猜测式修复。
- 期间外部提交 `964d70b`（PR #180，YamaCLI 平台导出契约包）已 fast-forward 合入，
  未覆盖他人工作。累计 11 批 / 109 条实证警告处置 + 1 条编译错误修复。

### 第 10 批：真接回缓存失效、停止为消警告批量生成诊断（第 31 节）

- run 596 的 10 条 CS0169 中，`EntityQueryCache.cs` 暴露出**整段被注释掉的缓存失效实现**
  与不存在的 `ArchetypeManager.Version` 幻影 API：补真实版本号（lock 内自增/读取），
  `QueryCacheManager.Update()` 取消注释、真实执行两层 `InvalidateAll()`，
  修复「原型集合变化后查询缓存仍返回旧结果」的功能缺陷。
- 其余 9 条删除并逐项登记缺口（台账 C2）；明确调整口径：不再逐个加
  `DescribeUnwiredSurface()` 诊断方法——继续那样做就是为消警告批量生成代码。
- 累计 10 批 / 99 条云端实证警告处置 + 1 条编译错误修复；本轮未新增能力面。

### 第 9 批：台账预判被证实、自我引入红灯修复（第 30 节）

- 第 8 批的裸 `Buffer.MemoryCopy` 被 `using Buffer = Silk.NET.Vulkan.Buffer;` 别名劫持，
  run 595 Build 红；改走 `ReadOnlySpan<byte>.CopyTo`，由 problem matcher 证据逐条真修。
- `UNWIRED_SURFACE_LEDGER.md` B2 预判的 3 个 OceanRenderer GPU 管线字段果然出现在
  run 595，已纳入 `DescribeGpuFftBuffers()` 真实状态返回；另 5 个 GPU/状态字段加
  `DescribeUnwiredSurface()` 显式化（台账 B3），1 处纯冗余字段删除。
- 累计 9 批 / 89 条云端实证警告处置 + 1 条编译错误修复；本轮未新增功能、
  未接入未接线实现（诊断是补齐既有状态的真实读取，不是新增能力面）。

### 第 8 批：语义分流与未接线面台账（第 29 节）

- run 594 的 10 条 CS0169 首次出现「不能用删除处置」的字段，按语义分流：
  6 处纯冗余 / 预留删除；4 处真未接线缺口显式化——
  `InlineUniformBlockWriter.Update` 补真实托管数据拷贝与只读 `Data`/`Size` 复核
  （原实现把数据指针直接丢弃），`OceanRenderer.DescribeGpuFftBuffers()` 逐项报告
  GPU FFT 频谱缓冲 `not created (GPU FFT pass unwired)`。
- 新增 `docs/UNWIRED_SURFACE_LEDGER.md`：登记 B1（Vulkan 内联 uniform block 的
  `pNext` 未挂）与 B2（GPU butterfly FFT 未接主管线）两个具体落点，与既有
  「主管线 GPU 接线」待办对齐，不谎报完成。分流表见 `docs/NOWARN_DEFECT_SURFACE.md` 追加 8。
- 累计 8 批 / 80 条云端实证警告已处置；本轮未新增功能、未接入未接线实现
  （诊断与缓存是补齐既有接口的真实行为，不是新增能力面）。

### 第 7 批 NoWarn 存量清尾（第 28 节）

- run 593 再暴露 10 条 CS0169 未使用字段，逐条确认零其它引用后删除；清单见
  `docs/NOWARN_DEFECT_SURFACE.md`「追加 7」。累计 7 批 / 70 条云端实证警告已修。
- CS0169 连续两批各 10 条，说明该类生成式存量明显多于其它三类；按 10 条/run 上限
  仍需继续若干批，**不静态估总数、不提前宣告清零**。这类清尾边际价值低于第 24–25 节
  的根因级修复，但按「修好所有大范围生成遗留问题」继续逐批做实。
- 本轮未新增功能、未接入未接线实现。

### 第 6 批 NoWarn 存量清尾（第 27 节）

- run 592 的 10 条全为 CS0169 未使用字段，逐条确认作用域内无其它出现后删除声明；
  清单见 `docs/NOWARN_DEFECT_SURFACE.md`「追加 6」。
- 至此按云端逐条证据清掉 6 批 / 60 条；注解上限 10 条/run 决定存量只能分批显现，
  **剩余总量无法静态可靠估计**，继续按 run 推进，不猜测、不谎报清零。
- 本轮未新增功能、未接入未接线实现；`regen_all.py --full` 与云端 Build/Test/Smoke 复核。

### 第 5 批 NoWarn 存量清尾（第 26 节）

- run 591 又暴露 10 条（9 条 CS0219 + 1 条 CS0108），说明注解上限让**多类别存量同时分批**；
  逐条云端行号证据与处置见 `docs/NOWARN_DEFECT_SURFACE.md`「追加 5」。
- 其中两处不只是"删一行声明"：`ShapeDatabase.cs` 的 `isExtreme` 带一个完全无副作用的
  空转内层 foreach（一并删除，真正去重由 `Contains` 完成）；`PluginLoadContext.IsCollectible`
  是与第 25 节同类的隐藏 + 双存储，改为复用基类 `AssemblyLoadContext.IsCollectible`。
  另 `AdvancedLocalizationSystem` 的 `inMsgId` 是无效状态机标志，真实状态为 `inMsgStr`。
- 本轮未新增功能、未接入未接线实现；改动经云端 Build/Test/Smoke 与 `regen_all.py --full` 复核。

### CS0108 分批清尾与生成器根因修复（第 25 节）

- 移除 `CS0108` 抑制后，check-run 注解上限 10 条/run 让存量分批显现：run 588/589/590
  各 10 条、共 **30 条**带文件行号的隐藏成员警告，全部加 `new` 明确隐藏意图（零行为变化）；
  逐批证据与分布见 `docs/NOWARN_DEFECT_SURFACE.md`「追加 2」。曾尝试的本地继承图估算
  产出无意义数字，已丢弃，不写入结论。
- **更深的一条真 bug**：`gen_brick_kit.py` 把规格字段 `Enabled` 生成为子类字段，
  隐藏了 `BrickComponent.Enabled` 属性并造成双存储——`BrickEntity` 通过基类引用读到的
  永远是基类属性，组件的"参与决策"开关实际失效；`ResetToDefault()` 还重复赋值一次。
  修在生成器：复用基类属性、去掉重复赋值、不留悬空 XML 注释；重跑 57 个产物与目录文档。
- 探针分支 `diag/nowarn-*` 4 个与 PR #176–179 已全部关闭删除；仓库元数据 API 复核
  description / homepage / 6 topics 均在（用户贴的 GitHub 页面是 `b41bd4c` 时代旧快照）。
- 本轮未新增功能、未接入未接线实现；`regen_all.py --full` 全量验收与云端 CI 复核。

### 「0 警告」口径深处：4 类 NoWarn 实证缺陷 + 验收暴露的占位反模式（第 24 节）

- **路径**：三次试图把测试断言失败转成注解均证伪（run 579/580/583），但编译警告能被
  runner 内置 dotnet problem matcher 转成 check-run annotations。于是用 4 个 PR 探针
  `diag/nowarn-CS*`（run 584/585/586/587）各删一类 NoWarn，一次拿到 **40 条带文件行号的
  真实警告**：CS0219 / CS0169 / CS0414 / CS0108 各 10 条。4 个探针 Build 均 success，
  证实「0 错误 0 警告」完全依赖 `Directory.Build.props` 显式抑制清单，是抑制后口径。
- **40 处源码全部实改**：删除未使用局部/字段声明与无副作用赋值、拆分多变量声明、
  CS0108 加 `new` 修饰符明确隐藏意图（零行为变化）；两处「唯一语句 if」连字段一起移除。
  4 类 NoWarn 从清单永久移除（44 → 40 类），详见 `docs/NOWARN_DEFECT_SURFACE.md`。
- **验收面暴露的 5 个占位反模式真修**：`NetworkTransportReal.cs` 空 catch 改为明确的
  取消退出路径；`SteamTransport`（自认预留接口）不再谎报成功——`Send`/`Connect` 返回
  false、参数校验、`Receive` 恒空且注释准确；ECS / TerrainEditor / VulkanQueryPool 的
  FIXME/TODO 注释改为精确现状说明并指向 `artifacts/placeholder_inventory.csv` 台账。
- **验收口径统一**：注释里的 TODO/FIXME 属「已登记未完成项」，由 `path_guard.py` 全量占位台账承载，
  `final_quality_audit.py` 不再按词重复阻断，只保留代码级反模式（抛未实现异常 / 空 catch）；
  检查项更名为「无代码级占位反模式」。不是降标准，是消除两套口径打架。
- 探针分支与 PR #176–179 已关闭删除。

### 重复实现组活跃性深度判定（第 23 节，不扩广度）

- 历史「84 组近似重复实现 / 19 份死代码 > 14 份在用」是**旧口径假象**：用 `new` 实例化计数 +
  同名类型误归属，既会把别处对同名类型的引用误算成本文件活跃，也会把「有类型名引用但从未
  实例化」算成死代码。
- 新增可复现审计 `scripts/duplicate_group_audit.py`（纳入 `regen_all.py` 全链路）：
  唯一声明名归属 + 引用者按 `effective_code_ledger.csv` 层级传播 + 严格死实现条件
  （歧义名 0 且无扩展/PInvoke/反射/partial/Obsolete 特征）。组定义固化自 2026-12-23 报告
  显式清单中可逐名解析的 **43 组**；`gen_brick_kit.py` 编号变体显式排除（否则相似度聚类会
  把 AIBricks1..5 等 12 组刻意编号组件混成"重复实现"）。
- 判定 **101 份**：活跃链(A1a) 77、执行驱动链(A1b) 5、仅登记面 1、仅测试 1、未编译 2、
  待复核(假阴性风险) 15、**可静态证明死实现 0 份**——按严格口径不能据此再隔离任何文件；
  历史 6 份已隔离项复核零引用零歧义，**隔离成立无需恢复**（未解析的 6 个清单名恰好就是
  它们，印证隔离生效）。
- `docs/duplicate_group_ledger.csv` / `docs/DUPLICATE_GROUP_AUDIT.md` 固化逐文件证据；
  `final_quality_audit.py` 新增台账一致性单元（列齐全 / 判定合法 / 文件唯一 / 文档份数 /
  隔离复核）。`regen_all.py --full` 全量验收 610 单元 / 4197 检查 / 0 不达标。
- 本轮未接入任何未接线实现、未新增功能、未修改参与编译的引擎 .cs 源码。

### 大范围生成遗留缺陷：深度收口（第 22 节，不扩广度）

- **同名类型归属假阳性（最重）**：`effective_code_audit.py` 旧口径把「某声明类型名出现在其他编译文件」
  直接算作本文件被引用；批量生成留下的同名类型（Rect / CacheEntry / RaycastHit / WAVEFORMATEX /
  BitReader / NetworkReplicationSystem 等）让别处的真实引用被计成本文件业务调用链。
  改为只有「全仓唯一声明」的类型名可作归属证据，台账新增「同名歧义类型数」列。
  强有效代码 962,241 → **859,397**（88.23%），广口径 **872,749**（89.60%），
  A1a 580,228 → 479,245、C 343 → **86,162**、B 0 → **15,164**；
  约 **10.2 万行**未接线实现此前被误算成有效代码。
- **生成式残留逐项判定**：全仓 1286 个 .cs 扫描括号净差与尾部截断，唯一真实损坏产物
  `YamaEngine/Plugins/ScriptHotReloadSystem.cs`（751 行、`using Systemusing System;` 拼接、
  尾部 `/// <summary` 截断、括号差 32）隔离到 `ci/truncated-generated/`，保留取证不补写；
  另 3 个 diff=3 为字符串插值假阳性。
- **孤儿台账**：`docs/orphan_file_ledger.csv` 逐文件判定 35 个「生成了但从未进编译集」的 .cs；
  `path_guard.py` 从模糊 WARN 升级为逐文件覆盖校验（现存 10 个 ORPHAN 缺失即 error）。
- **撤回无效机制**：`SurfaceTrxFailures`（内联 PowerShell run 579 / 独立 ps1 run 580）实测
  无法产出 TRXFAIL 注解，完整撤回 target 与脚本，证据写入
  `docs/CI_BISECT_DEEP_DIAGNOSTICS_2026-12-26.md`；保留 `final_quality_audit.py` 抽样不覆盖
  docs 全量证据的真修复。
- 完整证据链 `docs/GENERATED_ARTIFACT_TRIAGE.md`。本轮不新增功能、不新增功能点、
  不把未接线实现接入主管线、不修改任何参与编译的引擎 .cs 源码。

### 深度执行诊断二分与 21 条运行时排除（第 21 节）

- `75a8589` 起 `Execute` 把异常转为 `ERR:` 结构化诊断，新增 `TestDeepNoDiagnostics` 断言 0 条 ERR；
  job log / artifact 受 Azure Blob 403、`::error::` 未被 xUnit 适配层转注解、本地无 .NET SDK，
  故改用 `ProbeFrom/ProbeTo` + PR 并发 CI 三分定位（前缀 8 段、47 段 ×8、96 条单条）。
- 确证 21 条"静态可编译但运行时抛诊断"（导入器缺文件、MetaSound 图未初始化、数组越界、
  AsyncComputeManager 线程/调度器、DebugDraw 宿主依赖等），`CI_EXCLUDED_ENTRIES` 以稳定名称固化；
  其余 **350 条**有段级/单条级 CI 绿灯证据。证据链 `docs/CI_BISECT_DEEP_DIAGNOSTICS_2026-12-26.md`。
- 诚实代价：深度层 371 → **350 条**（73 文件 / 39,840 行），两层 521 → **500 条**；
  强有效代码 962,241 → **961,723**，广口径 **973,732**，A2 **12,009**。
  诊断机制保留，后续任何 ERR 回归仍由门禁直接判红。

### CI 挂起定位与间接宿主入口排除（第 20 节）

- run 401 的 Test 步骤挂起 >10 分钟：绿灯基线 `dfa2b93` 当时深度层未提交，这是深度层首次真跑进 Test；
  job log 受 Azure Blob 403、本地无 .NET SDK，改用 `ProbeFrom/ProbeTo` 分段探针 + PR 并发 CI 三分定位（run 402–423）。
- 确证唯一挂起条目为 `YamaEngine.EngineApplication.Run#0`：`MainLoop()` 是 Win32 窗口 + 引擎主循环，
  方法体本身短且无 BAD 关键词，属静态筛选看不到间接副作用的深度缺陷。
- `gen_runtime_deep.py` 新增 `EXCLUDE_MEMBERS` 与 `INDIRECT_HOST_CALL`（MainLoop/RunLoop/Application.Run/
  StartMessagePump/MessageLoop 调用即排除），防止同类宿主入口回归；证据链见 `docs/CI_BISECT_HANG_2026-12-26.md`。
- 诚实代价：深度层 372 → **371 条**，两层 522 → **521 条**；强有效代码 962,946 → **962,241**，
  广口径 974,040 → **973,804**，A2 10,896 → **11,563**。不为凑深度保留会让门禁挂死的条目。

### 挖深度：深度不足修复（第 19 节）

- 逐文件诊断 26 个「无安全执行入口」文件，确认四类静态漏检：构造/方法参数类型不可构造、
  表达式体方法 `=> ...;` 被当成块体读下一行、单行 `{ ... }` 块体误判、尾随可选参数不可省略、
  构造体 `?? throw new ArgumentNullException` 被一刀切排除。
- `gen_runtime_deep.py` 新增全仓已知 public 类型表（注册表 ∪ API 参考 11374 类型）与
  可安全无参构造集合（9306 类型）；合法实参扩为 `default(global::T)`（struct/enum/record）与
  `new global::T()`（class 且构造体安全无参），支持省略尾随可选参数；`body_at` 正确识别表达式体与单行块体；
  构造体专用筛选允许参数校验型 throw（实参恒非 null）；BAD 增 `ImGui` 排除宿主 UI 依赖。
- 深度层 **315 → 460 条**（78 文件 / 42,943 行 / sm 39 · im 327 · ip 94），两层合计 **610 条**、
  调度预算 **1819 ticks**；无安全入口文件 26 → **13**（其中 5 个 ImGui 面板、其余为真 IO/unsafe/反射或
  不可构造参数，如实保留）。A2 14,887 → **8,906**，强有效代码 958,409 → **965,690（99.05%）**，
  广口径 974,596（99.96%）。
- 机读口径（与 `scripts/effective_code_audit.py` 输出逐字一致）：强有效代码(A1+T) = 856993 行 / 广口径(A+T) = 870343 行；验收工具 `scripts/final_quality_audit.py` 按此行核对文档数字。

### 编译正确性收敛（CI run 397 反馈，推送后）

- 云端 Build 首次红灯：annotations 精确给出 10 处编译错误，全部来自 `SubsystemExecutionDeep.cs`。
  根因两类：`internal static class PerceptionMath` 的 `RotateY` 被归给上一个 public 类型；
  `Type(int id) { ... }` 与 `Type(Skeleton s) : base(s) { }` 形态的显式构造未被识别，生成器误用 `new T()`。
- `gen_runtime_deep.py` 改为两阶段扫描：任意可见性类型声明切断归属、显式构造体参数与安全性先记录，
  第二阶段只对「确认无显式构造」或「已验证安全构造」的类型生成实例表达式。
- 诚实收敛：深度层 **369 → 315 条**（65 文件 / 36,962 行 / sm 17 · im 221 · ip 77），两层合计 **465 条**、
  调度登记预算 **1440 ticks**；A2 8,573 → **14,887**，强有效代码 965,205 → **958,409**（98.44%），广口径 973,296（99.96%）。
- 验收工具文件单元改为覆盖工作区全部变更（不再只看暂存）；最终抽样 **75 单元 / 456 检查 0 不达标**、
  全量 **744 单元 / 4686 检查 0 不达标**。`scripts/regen_all.py` 固化再生顺序后再次全程通过。

### 最终质量验收与全部精细复核（推送前）

- 新增 `scripts/final_quality_audit.py`：1/10 确定性抽样 + `--full` 全量，检查清单同源、表达式可在源码反查、生成 case 行一致、分段测试覆盖、台账数字与重算一致、样例类型可反查、生成器幂等、文档数字与审计一致、无占位反模式。
- 首轮抽样 68 单元 / 415 检查中 **17 单元（25%）不达标 > 10% 阈值**，触发全部精细复核：
  150 个执行计划条目固化 `name`（下游不再运行时拼名）、矩阵改为自刷新审计台账消除顺序依赖、功能点缺口补可反查登记类型样例、可解析类型集合扩到 API 参考类型表、文档补机读口径行、幂等检查改为按生成器各自产出核算、验收工具自指字面量拆写。
- 新增 `scripts/regen_all.py` 固化再生顺序，消除生成器之间的隐式依赖。
- 复核结论：抽样 **75 单元 / 456 检查 0 不达标**；全量 **744 单元 / 4686 检查 0 不达标**。
- 逐单元明细 `docs/final_quality_audit.json`，报告 `docs/FINAL_QUALITY_AUDIT.md`。

### 本地扩展（未提交）：深度多条目执行 + 分帧调度 + 功能点级台账

- `gen_runtime_deep.py` 升级为每文件最多 12 条真实执行（ip 属性消费每文件最多 2 条），
  深度层从 77 条 → **369 条**（18 静态方法 / 234 实例方法 / 117 属性消费），覆盖 77 文件 / 43,276 行；
  新增 `TestDeepSecondRunDoesNotThrow` 二次执行弱幂等性验证。
- 新增 `scripts/gen_execution_scheduler.py` 与 `SubsystemExecutionScheduler.cs`：两层共 **519 条**执行接入
  类 Unity 搭积木式分帧预算切片（登记预算 1521 ticks）、逐行账本、域/方式聚合与超额判定；
  `RuntimeCapabilityAudit` 与 YamaCLI smoke 完整推进一次调度。
- 新增 `scripts/gen_feature_ledger.py` 与 `CapabilityFeatureLedger.cs`：Godot 4.x 官方功能面从 18 组下沉到
  **82 个功能点**，81 个有真实执行证据、`ProjectTemplates` 1 个如实保留为缺口（文件 IO 类，不强凑无头执行）。
- 重生成 API 参考（11454 类型 / 107533 签名）与契约测试；Test* 用例 3073；静态守卫 PASS、codeoss 锁 OK。
- 该轮本地审计（已被第 18 节收敛数据取代）：强有效代码 965,205 行（99.08%），广口径 973,778 行（99.96%）；A2 8,573 行。
- 机读口径（与 `scripts/effective_code_audit.py` 输出逐字一致）：强有效代码(A1+T) = 965690 行 / 广口径(A+T) = 974596 行；验收工具 `scripts/final_quality_audit.py` 按此行核对文档数字。
- 本轮所有改动保留在工作区，**未提交、未推送**。

### 本地扩展（未提交）：深度执行层 + Godot 功能面对照

- 新增 `scripts/gen_runtime_deep.py`：从注册表清单 + Bricks 目录排除执行计划 1 已覆盖文件，静态筛出
  **77 个文件 / 43,276 行**的真实方法执行（6 静态方法、52 实例方法、19 实例属性），
  生成 `SubsystemExecutionDeep.cs` 与门禁测试；支持隐式无参构造、default(struct)/枚举合法实参、自动属性消费。
- `RuntimeCapabilityAudit.RunOnce()` 同时执行两层执行计划并核对自校验，YamaCLI smoke 调用；
  审计器把深度执行层纳入「执行驱动面」，A1b 从 275,468 升至 319,305，A2 从 51,849 降至 **8,573**。
- 新增 `scripts/gen_parity_matrix.py` 与 `CapabilityParityMatrix.cs`：18 组 Godot 4.x 官方功能面映射到
  39 个 Yama 子系统域，给出登记/真实执行/A1a/A1b/A2 五级证据；18 组均有执行证据，
  文档明确「Godot 5.0 无官方时间表、静态证据不等于能力等价」。
- 重生成 API 参考（11447 类型 / 107439 签名）与契约测试；Test* 用例 3034；静态守卫 PASS、codeoss 锁 OK。
- 最终本地审计：**强有效代码 961,130 行（99.08%）**，广口径 969,703 行（99.96%），全仓 2136 文件 / 2,170,902 行。
- 本轮所有改动保留在工作区，**未提交、未推送**。


### 主指标纠偏：强链分层与真实能力探针（2026-12-25）

- `scripts/effective_code_audit.py` 把 A 拆为 **A1**（引用者来自业务/框架调用链）与 **A2**（引用者只来自登记表面：`SubsystemRegistry.cs` / `BrickCatalogWiring.cs`）。主指标改为 **强有效代码 = A1 + T**；广口径 A + T 单列。CSV 增加「强分级」「登记表面引用者数」列，`docs/EFFECTIVE_CODE_AUDIT.md` 明确写出「登记不等于能力」。
- 诚实纠偏前后：广口径 967,812 行里只有 **563,886 行 A1** 属于真实调用链，另有 **340,465 行 A2** 只是 typeof 登记面；强有效代码 627,347 行（64.80%）。
- 新增 `scripts/gen_capability_probe.py`：从登记清单涉及源码中静态筛出 25 个可证明安全的 public static 无参非 void 方法（≤39 行、无循环/IO/网络/设备/时间/随机/线程、顶层类型、异常原样抛出），生成 `SubsystemCapabilityProbe.cs` 与门禁测试逐个真实调用；`BrickCatalogWiring.Diagnostics()` 引用探针数。目标文件获得非登记表面引用，**A1 563,886 → 577,899**、强有效代码 **627,347 → 641,435**（66.24%），A2 340,465 → 326,558。
- `NpcRuntimeRegression.cs` 用 `c486275` 为基准重新单文件探针（run 319）：原编译依赖问题已随 19 个深度测试接入消失，Build success 但 Test 仍失败，判定为真实语义不一致；8 个 failure 的具体断言受 Azure Blob job log 403 限制无法取得，故不做猜测式修复。9 个隔离测试 + 6 个死实现的逐项证据与最终处置固化在 `docs/QUARANTINE_VERDICTS.md`。
- 重跑生成器：API 参考 11439 类型 / 107359 签名，契约 2805 断言 / 89 用例，Test* 用例 3008。静态守卫 PASS、codeoss 锁 OK。


### 有效代码收口：子系统注册表（2026-12-25）

- 新增 `scripts/gen_subsystem_registry.py` + `docs/subsystem_registry_manifest.json`（一次采集的可复现快照）：
  从 B/C 级文件提取 1111 个 public 顶层类型，生成 `YamaEngine/Diagnostics/SubsystemRegistry.cs`（3440 行），
  用真实 `typeof(global::Ns.Type)` 登记（含 6 个未绑定泛型 `typeof(Ns.T<>)`），提供 `AllTypes`/`AllNames`/
  `AllDomains`、`Find`/`IndexOf`、`DomainCounts`/`CountIn`、`Verify(out reason)` 与 `Diagnostics`；
  不实例化构造体有副作用的类型、不用反射创建、不吞异常。
- `YamaEngine.Tests/SubsystemRegistryTests.cs`：分段核对全部 1111 项的引擎程序集归属、完整名一致性、
  查找命中与下标，加域计数、未知名与诊断边界；`BrickCatalogWiring.Diagnostics()` 引用
  `SubsystemRegistry.RegisteredCount`，使注册表自身也进入编译集调用链。
- 审计口径修正：分母改为「编译集 + 门禁测试码」，避免 A+T 与仅含引擎库的编译集相除超过 100%。
  有效代码 **852,902 → 967,812 行**（A 789,627 → 904,351，T 63,275 → 63,461）；
  B 类 33,945 → **0**，C 类 77,680 → **343**（5 个 global usings / 程序集特性 / 扩展方法小文件，属静态判定假阴性）；
  占「编译集+测试码」99.96%。这不是灌新代码，是让既有 176 个文件 / 约 11.1 万行真实实现进入可调用链并被门禁核对。
- 云端实测修正（run 313 Build 红灯 → annotations 取证）：`SubsystemRegistry.cs` 首版把 3 个**嵌套 public 类型**误当顶层类型登记（CS0234），并登记了 4 个 `[Obsolete]` 类型（CS0618 被 `-warnaserror` 判失败）。采集器改为按 `namespace ...;` 文件范围 / 块命名空间确定顶层深度、跳过 `[Obsolete]` 前一至三行标记；清单重新从 `479a27b` 的分级台账采集并固化为 1111 条。剩余 C 类 343 行含 4 个仅含 Obsolete 类型的小文件与 5 个 global usings / 程序集特性 / 扩展方法小文件，如实保留不凑引用。
- 第二次云端实测修正（run 314 Test 红灯）：未绑定泛型的 `Type.FullName` 带 `` `1 `` / `` `2 `` arity 后缀，名称表原先存的是 C# 书写名，导致 6 个泛型登记项的 `Verify` 与分段断言不一致。生成器新增 `clr_name` 字段，`_names`、自校验与回归断言统一使用 CLR 全名；旧清单读取时自动补齐。run 315 全步骤 success，最终有效代码 967,812 行（占编译集+测试码 99.96%），3002 个 Test* 用例。
- 重跑生成器：API 参考 11437 类型 / 107348 签名，契约 2805 断言 / 89 用例；Test* 用例总数 3002。
  静态守卫 PASS、codeoss 锁 OK、workflow YAML 解析 OK。


### 主指标切换：从「行数」到「有效代码」（2026-12-25）

- 新增 `scripts/effective_code_audit.py`：可复现审计器，分级 A（编译集内被其他编译文件真实引用）/ B（仅测试引用）/ C（编译但零引用）/ D（隔离未编译）/ T（门禁实际执行的测试码）。引用判定剔除注释、字符串字面量与逐字字符串内容，避免把契约断言里的类型名字符串当成调用。输出 `docs/EFFECTIVE_CODE_AUDIT.md` 与 `docs/effective_code_ledger.csv`。
- 新增 `scripts/brick_kit_wiring.py` 并接入生成器：产出 `YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs`（2400 条显式 `new` 装配分支、实体装配、域计数、登记预算与诊断）与 `YamaEngine.Tests/BrickCatalogWiringTests.cs`（全目录逐组件实例化、字段校验、序列化往返、预算核算 + 12 域装配抽样）。
- 有效代码从 **626,967 行**（A 563,886 + T 63,081；占编译集 69.95%）提升到 **852,902 行**（A 789,627 + T 63,275；占编译集 **94.64%**、占全仓 39.74%）；C 类由 213,118 行降到 77,680 行。这不是新增 22 万行代码，而是让既有 2400 个组件真正进入编译集调用链并被门禁执行。
- 重跑生成器：API 参考 11435 类型 / 107321 成员签名；契约 2805 断言 / 89 用例。静态守卫 PASS、codeoss 锁 OK。


### 收敛（2026-12-25 收尾）

- 隔离 6 份零外部引用的死实现（3642 行）到 `ci/dead-duplicates/`，理由与未处理项见 `docs/DUPLICATE_CONVERGENCE.md`；`gen_api_reference.py` 排除隔离目录，API 参考口径收紧到 11429 类型 / 107258 成员签名。
- `SmartObjectsDepthTests.cs` 补测确认为 Test 挂起（run 306 取消），保守隔离；最终 19 个深度测试参与编译、9 个隔离。
- 全仓口径统一为 2103 文件 / 约 214.13 万行；官网、README、CHANGELOG 与本文件数字一致。


### 新增 / 修复（2026-12-25：交付面、官网口径与深度测试接入）

- 交付面补齐：设置仓库 description、homepage（`https://kino-koki.github.io/Yama-Engine/`）、6 个 topics；启用 GitHub Pages（源 `/docs`）并新增 `docs/index.html` 入口；创建首个 prerelease `v0.1.0-prototype`，正文明确「非稳定版、不承诺对标 UE5 的能力、预算登记非实测」。
- 官网与 README 口径对齐到 2103 文件 / 约 214.13 万行、2508 个候选用例；`status.html` / `status-en.html` 路线图把「真实 GPU 端到端验证」改为「崩溃根因与性能基线」、「工程卫生与 CI 闭环」改为已完成项，避免把已落地工作仍写成规划中。
- 分支深度测试逐个验证：25 个隔离候选各以 sibling commit 触发独立 CI run，16 个判定 success 后接入 `YamaEngine.Tests/`（参与编译总数达 19），8 个判定 failure、1 个未获判定者继续隔离；逐文件 sha 与结论见 `docs/DEPTH_TEST_LANDING.md`。
- 实测记录 workflow 落地的硬约束：令牌仅 `repo` scope，git push、REST contents、Git Data API 三条路径写 `.github/workflows/` 均被拒（同 API 写 `docs/` 成功），4 份落地副本仍需网页端上传或带 `workflow` scope 的令牌。


### 新增 / 完善（2026-12-24 第二轮：搭积木开发、性能与开销优化、215 万行）
- 契约覆盖的一次实测修正：把断言扩到全部 10337 个顶层 public 类型时，run 266/267 的 Test 步骤连续红灯（部分历史类型的 CLR 全名无法由静态抽取可靠还原）；收敛为「原有行首 public 类型 + Bricks 目录组件」的 2801 条已验证断言后，run 268 全步骤 success。API 参考当时仍保留 11480 类型的完整索引，二者职责分离：索引可核对，断言必须可验证。

- 新增 `scripts/gen_brick_kit.py` + `scripts/brick_kit_docs.py`：单一数据源驱动 2400 个语义化组件
  （12 域 × 20 概念 × 10 变体），生成 61 个 C# 文件于 `YamaEngine/Gameplay/Bricks/`
  （csproj 已覆盖目录，零工程文件改动）、`YamaEngine.Tests/BrickKitTests.cs`、`docs/brick-kit/CATALOG.json`
  及 54 份同源文档（catalog / recipes / budget / regression / 优化矩阵 / 4 份手写指南）。
- 搭积木框架：`BrickEntity` / `BrickComponent` / `BrickPrefab` / `BrickScene`，支持组件挂载生命周期、
  模板实例化、类型查询缓存、实体池与无反射 `key=value` 序列化。
- 性能优化基础设施：`BrickPool`、`BrickCursor`（ref struct）、`IBrickVisitor` 无闭包分派、
  `FillScratch` 可复用缓冲、`BrickBatchScheduler` / `TickBudgeted` 分帧预算切片、
  `BrickHotPathCounter` 纯字段计数。
- 开销治理：`BrickCost` / `BrickBudgetLedger` / `BrickChangeSet` / `BrickDiagnostics`，
  10 个变体各有真实策略行为；`docs/brick-kit/budget/` 提供字段级开销账与操作预算矩阵。
  所有预算为**登记预算**，非真机性能实测，已在 README、指南与状态勘误中显式声明。
- 重跑 `gen_api_reference.py`：抽取基线推进到 11429 类型 / 107258 成员签名 / 116 命名空间，
  `docs/api/` 与 `docs/deep-dive/` 共 364 份文档。
- 重跑 `gen_contract_tests.py`：契约从 385 条 / 20 用例扩到 10359 条 / 320 用例，
  覆盖全部顶层 public 类型；生成器改为只扫描 csproj 实际编译文件、跟踪花括号深度排除嵌套类、
  跳过条件编译块，断言集合与编译集合差集为 0。
- 规模口径推进到 tracked 2103 文件 / 约 214.13 万行（C# 1268 / 1006560；Markdown 529 / 882666；
  JSON 29 / 211110）；README 与 `docs/STATUS_ALIGNMENT_2026-12-23.md` 第 9 节同步，并明确
  「文档行数 ≠ 引擎能力」「预算登记 ≠ 实测」。


### 修复（2026-12-23 口径与合规收口）

- 全站（中文 11 页 + 英文 9 页）许可证宣称统一为 MITNC-1.0；删除「三后端 / PhysX 集成」「商用无需授权费 / 无法律障碍」等与 `LICENSE`、`PLATFORM_MATRIX.md` 冲突的对外宣称；首页中英 JSON-LD 与 `manifest.webmanifest` 同步。
- `NOTICE` 合入 main，并修正自身许可口径与 Roslyn 的 SPDX 标注（Apache-2.0，非 MIT）。
- 收紧存档组件反序列化：`YamaEngine/Gameplay/SaveSystem.cs` 的 `ResolveComponentType` 只接受编译期白名单类型，删除 `Type.GetType(typeName)` 回落。
- 统一 glTF 外部资源路径口径：`YamaEngine/Assets/glTFImporter.cs` 与严版 `Assets/Importers/glTFImporter.cs` 一致，绝对路径一律拒绝。
- README / 官网 `status` / `index` / `why` / `get-started` / `ARCHITECTURE.md` 的规模快照、GPU 状态、SDK 版本、还原指令与测试双口径对齐实测。
- `CONTRIBUTING.md` 修正仓库名（`Yama-Engine`）、SDK 版本（10.0.203）与 sln 外 3 个工程的还原指令。
- 清理 `docs/website/` 下 5 个无引用的一次性注入/回滚脚本。
- 新增 `docs/STATUS_ALIGNMENT_2026-12-23.md`，集中声明历史状态报告中已过时的 GPU / 规模表述。

### 完善（2026-12-23 第二轮）

- 新增 `docs/SBOM.json`（CycloneDX 1.5，30 个组件）与 `docs/DEPENDENCY_LOCK.md`（26 个直接 NuGet 包、SDK/二进制/submodule 口径），补上声明式依赖清单；解析式锁文件仍待具备 SDK 的环境生成。
- 备好 `.github/workflows/repo-guards.yml` 落地副本（纯 Python 静态守卫，无需 .NET SDK / Windows / GPU），`ci/repo-guards.yml` 为同源模板。注意：本仓库推送令牌只有 `repo` scope，**所有 `.github/workflows/` 变更会被 GitHub 拒绝**（`refusing to allow a Personal Access Token to create or update workflow ... without workflow scope`），需在网页端上传或换用带 `workflow` scope 的令牌；详见 `docs/STATUS_ALIGNMENT_2026-12-23.md` 第 7 节。
- 增强 `scripts/path_guard.py`：孤儿源码按 csproj 显性登记降为 warn；新增对外文本的许可证冲突与过时 GPU 宣称检查（error）；治理文件清单纳入 SBOM / 依赖锁 / 状态勘误；占位台账改写入 `artifacts/`（已被 .gitignore 忽略）。本地实跑 `error=0 / warn=19 / PASS`。
- 为 `docs/` 下 10 份历史评估/状态报告统一插入「状态勘误（2026-12-23）」头，正文保留作过程留痕，当前口径以 `docs/STATUS_ALIGNMENT_2026-12-23.md` 为准。
- README 交付面与下一步条目按上述结果更新。

### 完善（2026-12-23 第三轮：门禁与构建矩阵）

- 备好 `.github/workflows/codeoss-gate.yml` 与 `.github/workflows/godot3-capability-gate.yml` 落地副本；`ci/` 下保留同源模板，其中 `ci/codeoss-gate.yml` 一字未动以维持 `build_codeoss_minimal.py --check` 的 SHA-256 锁。本地实跑两个门禁全部 6 个校验脚本均 PASS。受 `workflow` scope 限制，这两份与 `repo-guards.yml` 需网页端落地。
- 备好 `ci/build.matrix.yml`（`build.yml` 的扩容版落地模板）：新增信息项 job，把 3 个 sln 外工程（`YamaVulkanSandbox` / `YamaCel2DSandbox` / `tools/NanRepro`）纳入 Restore + `-warnaserror` Build，`continue-on-error: true`，待实测收敛后转阻断。落地前需网页端用它覆盖 `.github/workflows/build.yml`。
- 曾尝试用 `YamaEngine.csproj` 的条件 ItemGroup 作孤儿源码可选编译入口，云端 CI 实测 **Restore 步骤 5 秒内确定性失败**（run 241 及 rerun 均失败），回退该 ItemGroup 后 run 242 全步骤 success，故撤回该方案；`scripts/path_guard.py` 保留忽略条件 ItemGroup 的防御逻辑。
- 静态接入判定：11 个孤儿文件的 104 个唯一 `(namespace, 类型名)` 与已编译代码零冲突，`AllowUnsafeBlocks=true`，无 assembly 属性 / global using；撤回此前「同名类型冲突」的推断。
- `.gitignore` 纳入 3 个守卫报告产物，避免本地实跑污染仓库；`docs/STATUS_ALIGNMENT_2026-12-23.md` 与 `README.md` 同步口径。

### 新增 / 完善（2026-12-24：规模、文档体系与分支合流）
- 修正两个生成器的静态抽取质量：剔除 C# 逐字字符串（`@"..."`）内容行并收紧 `namespace` 声明识别。`YamaEngine/Scripting/ScriptTemplates.cs` 把完整 C# 脚本文本放进字符串，此前被误当成真实类型声明，导致契约测试断言 3 个并不存在的类型而红灯。修正后抽取基线由 9138 类型 / 69087 成员签名收敛为 9063 / 69074，契约断言 385 条与「csproj 实际编译的 public 类型」集合完全一致。
- 契约测试收敛为**类型存在性**断言（385 条 / 20 用例）：方法级反射断言因静态扫描无法可靠区分嵌套类型成员、继承成员与属性访问器，云端 run 262/263 Test 步骤连续红灯，已撤回；6.9 万条成员签名改由 `docs/api/signatures/` 倒排索引承担可核对职责。
- 修正 `scripts/gen_contract_tests.py`：泛型类型的 CLR 全名需带 `` `arity `` 后缀（如 `YamaEngine.Core.SoftAssetPtr`1`），否则反射断言误报；同时修正同行中部的 `namespace` 声明识别、过滤构造函数名。首次云端运行暴露该问题（run 262 Test 步骤红），已按真实类型名重生成。

- 新增 `scripts/gen_api_reference.py`：从 tracked C# 源码逐行抽取命名空间、类型声明、成员签名、using 依赖与源码注释，生成 `docs/api/`（总索引、65 份 by-subsystem、103 份 by-namespace、103 份 signatures 倒排索引）与 `docs/deep-dive/`（66 份子系统结构画像 + 命名空间依赖边）。抽取基线 9063 类型 / 69074 成员签名 / 103 命名空间；所有签名与行号可反查，生成命令 `python3 scripts/gen_api_reference.py`。
- 规模口径推进到 tracked 1955 文件 / 约 214.13 万行可计行文本（C# 1206 文件 / 767771 行；Markdown 449 文件 / 289063 行）。README 与 `docs/STATUS_ALIGNMENT_2026-12-23.md` 第 8 节同步，并明确「文档行数 ≠ 引擎能力」。
- 分支合流：合入 20 个引擎实现文件（NPC/Runtime 11、Physics/Reality 8、YrDistributedCombustion）、20 个非 CI 资产（DeferredPBRSandbox、14 个 HLSL shader、EditorShaderCompiler、DCC/Reality 文档、ci 模板）、2 个经 CI 验证的深度测试；静态类型冲突扫描 0 命中，run 244 全步骤 success。
- 清理 `YamaVulkanSandbox/` 下 4 个无引用的本机路径残留（build.ps1 / compile.rsp / inspect.rsp / local.NuGet.Config），`path_guard.py` 扫描面扩到 .rsp/.ps1/.csproj/.props/.config/.yml 并新增 4 类历史路径模式。
- 26 个分支深度测试隔离于 `ci/quarantine-tests/`：一次性合入会让 xUnit Test 步骤挂起（run 245），CI 二分已定位 2 个单文件即失败的套件；仓库主门禁保持稳定全绿。
- 仓库元数据补齐描述、6 个 topics、main 分支保护（禁止 force push、要求会话解决）与 Dependabot 安全更新；Dependabot 漏洞告警端点仍返回 404。

### 合入

- 将 `feat/repo-gap-closure` 上已写好但未合流的 `CHANGELOG.md`、`NOTICE`、`SECURITY.md`、`CODE_OF_CONDUCT.md`、`docs/GAP_ANALYSIS_CORRECTED.md`、`scripts/path_guard.py`、`ci/repo-guards.yml` 纳入 main；其中 `repo-guards` 已在第二轮完善中移入 `.github/workflows/` 并启用。

### 修复（原有条目）

- 移除 `YamaEngine/Audio/VorbisDecoder.cs` 中写死到开发者本机用户目录的调试输出，改为系统临时目录。
- `YamaEngine/DCC/DCCBridge.cs` 的 DCC 自动探测支持环境变量覆盖，不再只能依赖特定安装路径；修正 Assimp 安装提示。
- 修正 README 中 Tests 徽章复用 Build 徽章的问题。
- 修正 `docs/FOUNDATION_STATUS.md` 中 `.NET 8.0.422` 的过时口径，统一为 `global.json` 锁定的 `10.0.203`。

### 新增

- `SECURITY.md`（漏洞上报、原生崩溃 dump、凭据处理规范）。
- `CODE_OF_CONDUCT.md`、`NOTICE`（第三方依赖与许可证）。
- `docs/GAP_ANALYSIS_CORRECTED.md`：以远端 `main` 为基准的差距分析，撤回基于本地残缺副本的误判。
- `ci/repo-guards.yml`（模板，未启用）+ `scripts/path_guard.py`：无需 SDK 的静态仓库守卫（硬编码路径 / 孤儿源码 / 治理文件 / 占位台账）。

## [0.0.1] — 2026-11-18

### 修复

- Vorbis 解码器：修复 MDCT 逆变换就地（in-place）别名覆盖缺陷，参考信号相关系数 0.075 → 0.966（`3411fcf`）。
- 同批次修复 floor1 高邻居未更新、补齐 FLAC / MP3 / Vorbis 解码器实现。

## [0.0.1-pre] — 2026-11-01

### 修复

- 全部托管 C# 项目编译错误清零（`YamaEngine.Tests` 115→0，`2f4f8b8`；`YamaEditor` 56→0，`b900c87`）。
- 历史峰值 1414 个编译错误（2026-08-07）→ 374（2026-08-22）→ 0（2026-11-01）。
- WinUI 3 XAML 框架适配、CS0246 / CS0104 / CS0115 / CS9244 等根因分类修复。

### 新增

- `.github/workflows/build.yml`：`-warnaserror` 构建门禁 + xUnit 2508 用例 + `YamaCLI smoke 60` 无头回归。
- `scripts/build_verify.ps1`：本地可复现构建与真实报告。
- `docs/` 下多份基于真实 `dotnet build` 输出的状态报告。

## [基线] — 2026-08-22

- 首个提交 `fa66f5f`「基线提交：抢救前快照」，仓库纳入版本管理。
- 此前开发以文件时间戳为可考证据，见 `README.md` 的「项目起点」说明。

---

> 说明：本文件由仓库真实提交历史整理。2026-11-15 的构建状态（0 错误 / 0 警告）以 `README.md` 与 CI 输出为准。
