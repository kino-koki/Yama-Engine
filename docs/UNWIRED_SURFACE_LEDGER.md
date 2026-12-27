# 未接线面台账（2026-12-26 第 8 批分流）

> 来源：移除 4 类 NoWarn 后，云端 CI 的 check-run annotations 逐批暴露「从未使用的字段」。
> 前 7 批几乎都是纯冗余声明，删除即可；第 8 批（run 594）暴露出**两类不同性质**的东西，
> 若一律删除就会把「功能只写了一半」的痕迹也一起抹掉——那不是修好，是掩盖。
> 本台账登记第 8 批分流结果与仍未接线的缺口，与 `docs/NOWARN_DEFECT_SURFACE.md` 互为索引。

## 分流口径

| 类别 | 判定依据 | 处置 |
| --- | --- | --- |
| 纯冗余 / 预留 | 注释自认预留，或功能已由别的字段/路径完整实现 | 删除声明，零行为变化 |
| 真·未接线缺口 | 声明了资源/状态，但实现走了别的路径，删掉会掩盖缺口 | 补真实逻辑或显式诊断，让字段进入引用链并登记剩余缺口 |

## A 类：纯冗余 / 预留（6 处，已删除）

| 位置 | 判定 |
| --- | --- |
| `Editor/Panels/ParticleEditorPanel.cs:37` `_showAdvanced` | UI 状态，无对应分支逻辑，纯预留 |
| `UI/Navigation2D.cs:26` `_defaultJumpHeight` | 注释明写「预留（对角高差，本 2D 网格不用于代价）」 |
| `UI/WidgetControls.cs:605` `_repeatTimer` | 按键重复的 `_repeatKey` 亦无逻辑，计时器无对应消费点 |
| `Build/BuildPipelineReal.cs:535` `_cookedCount` | 进度上报走 `_progress`，该计数从未被读 |
| `Physics/CharacterControllerSystem.cs:496` `_turnVelocity` | 转向已由 `TurnSpeed` + `maxTurn` 钳制实现，无需 SmoothDamp 速度状态 |
| `Rendering/EyeRenderer.cs:776` `_nextBlinkTime` | 眨眼间隔已由 `component.BlinkTimer` + `_rand` 完整实现 |

## B 类：真·未接线缺口（4 处，已显式化而非删除）

### B1 `Vulkan/VulkanDescriptorPoolManager.cs` `InlineUniformBlockWriter`（`_data` / `_size`）

`Update(byte* data, int size)` 原本只把 `size` 塞进 `DescriptorCount`，**数据指针被直接丢弃**，
注释自认「VK_KHR_inline_uniform_block 需要 pNext 指向 InlineUniformBlock，这里简化」。
两个字段从未初始化、从未被读，是"接口收了数据但实际没写进去"的半成品痕迹。

本轮补齐托管侧：`Update` 现在真实拷贝 `size` 字节到 `_data`、记录 `_size`，并暴露
只读 `Data` / `Size` 供复核与回放；参数非法时抛 `ArgumentOutOfRangeException` /
`ArgumentNullException`。原有 `WriteDescriptorSet` 与 `_vk.UpdateDescriptorSets` 调用不变。

**仍未接线（不谎报完成）**：`WriteDescriptorSet.pNext` 未挂
`VkWriteDescriptorSetInlineUniformBlock`，GPU 侧实际上拿不到内联 uniform 数据；
需要 `VK_KHR_inline_uniform_block` 设备扩展与对应结构体，属真机 GPU 主管线工作。

### B2 `Rendering/AtmosphereRenderer.cs` `OceanRenderer`（`_heightFieldSpectrum` / `_displacementSpectrumZ`）

类文档声称「performs inverse FFT to obtain height/displacement maps」，CPU 侧
`FFT1D` / 2D IFFT / Phillips 谱是完整参考实现；GPU 侧三个 `RHIBuffer?` 频谱缓冲
从未创建或绑定，`_fftRootSig` / `_fftPSO` 亦未接线。

本轮新增 `DescribeGpuFftBuffers()`：逐项返回三个缓冲的真实状态
（`not created (GPU FFT pass unwired)` / `created`），把沉默死字段变成可核对的显式
未接线诊断，字段进入真实引用链。不创建假缓冲、不假装 GPU FFT 已工作。

**仍未接线**：GPU butterfly FFT pass、频谱缓冲创建与绑定、与 `SceneRendererReal`
主管线的连接，需要真机 GPU 与出图验证。

## 与既有待办的关系

本台账不改「主管线 GPU 接线 / 0xC0000005 根因 / 性能与出图基线 / workflow 落地」
这几项独立待办，只是把它们在大范围生成产物里的**具体落点**写清楚：
B1、B2 都属于主管线未接线面在 Vulkan 描述符层与海洋渲染层的实例。

## 进度口径

## 第 9 批（run 595）：台账预判被云端证实 + 一次自我引入的编译错误

### 先修自己引入的错误

第 8 批给 `InlineUniformBlockWriter.Update` 补托管拷贝时写了裸 `Buffer.MemoryCopy`，
而该文件的 `using Buffer = Silk.NET.Vulkan.Buffer;` 别名把 `Buffer` 解析到 Vulkan 类型，
run 595 的 Build 直接红（annotation：`'Buffer' does not contain a definition for 'MemoryCopy'`）。
改用 `new ReadOnlySpan<byte>(data, size).CopyTo(copy)`，不依赖类型别名解析。
**这是无本地 .NET SDK 时改动 C# 的真实代价**：云端 CI 是唯一编译器，红灯信息由
dotnet problem matcher 给出，逐条真修，不靠猜测。

### 台账预判被证实

第 8 批 B2 写过「`_fftRootSig` / `_fftPSO` 亦未接线」，run 595 立刻把
`_spectrumPSO` / `_fftRootSig` / `_fftPSO` 三条 CS0169 报出来。已把三者纳入
`DescribeGpuFftBuffers()` 的真实返回值（现在返回 6 项状态），不删、不假装已接线。

### B3：本期新增的 5 个显式化落点

| 位置 | 诊断返回 | 剩余缺口 |
| --- | --- | --- |
| `Rendering/CascadeShadowMapRenderer.cs` `_lastCameraView` | `lastCameraView=unset (stable-projection path unwired)` | 稳定投影的上一帧视图从未写入 |
| `Physics/PhysicsJobSystem.cs` `_activeWorkers` | `activeWorkers=0 (worker telemetry unwired)` | worker 遥测计数从未维护 |
| `Rendering/DecalRenderer.cs` `_decalBatchPSO` | `decalBatchPSO=not created (batched decal pass unwired)` | 批量贴花 GPU pass 未创建 |
| `Rendering/ClusterForwardRenderer.cs` `OITRenderer._renderPipeline` | `renderPipeline=not created (OIT resolve unwired)` | OIT 渲染/解析管线未接线 |
| `Physics/CharacterControllerSystem.cs` `_ledgeHangPoint` | `ledgeHangPoint=unset (ledge-hang path unwired)` | 攀沿悬挂点从未写入 |

统一以 `DescribeUnwiredSurface()` 暴露，各自读取真实字段，零行为变化；
诊断字符串明示 "unwired"，不把未接线状态包装成能力。

### A 类补记

`NPC/AiNpc/AiNpcRuntime.cs` `_sharedMotionSource` 是纯冗余：构造已把
`sharedMotionSource` 参数交给 `MotionSource` 属性，该 readonly 字段从未赋值、从未读，删除。

## 进度口径

第 9 批后累计 **9 批 / 89 条**云端逐条实证警告已处置（另修 1 条自我引入的编译错误）。
check-run 注解上限 10 条/run，剩余总量无法从本地静态分析可靠估计，继续按 run 推进；
不静态估总数、不提前宣告清零。

## 第 10 批（run 596）：真接回一处功能，并停止"为消警告批量加诊断"

### 口径调整（重要）

第 8/9 批对未接线字段用了「加 `DescribeUnwiredSurface()` 诊断」的办法。到第 10 批
又出现 10 个同类字段，若继续逐个加诊断方法，就是在**为了消掉警告而批量生成代码**——
恰恰是这轮任务要修的毛病。因此从本批起改为：

- 能真接回的**接回真实逻辑**；
- 纯冗余 / 未接线残留删除，缺口**逐项登记在本台账**（文件、行号、含义、剩余缺口），
  而不是往引擎里塞没人调用的诊断方法；
- 已经落地的第 8/9 批诊断方法保留，不推翻。

显式登记 ≠ 掩盖：沉默的死字段变成可核对的台账条目，剩余 GPU 主管线工作照旧独立待办。

### C1 真接回：`QueryCacheManager.Update()` 缓存失效

`ECS/EntityQueryCache.cs:519-523` 原本把整套缓存失效逻辑**注释成死文本**，
并自认「FIXME: 实际应该从 ArchetypeManager 获取版本号」——而 `ArchetypeManager`
根本没有 `Version`，是典型的幻影 API + 注释掉的实现。

本轮补齐：`ArchetypeManager` 增加 `_version`（`GetOrCreateArchetype` 新建原型时在
`_lock` 内自增）与 `Version` 属性（lock 内读取）；`QueryCacheManager.Update()`
取消注释、真实执行版本比对并调用两层 `InvalidateAll()`，`_lastArchetypeVersion`
进入真实业务链。这是**功能修复**，不是消警告技巧：查询缓存在原型集合变化后现在会失效，
此前会一直返回旧结果。

### C2 其余 9 处：删除 + 台账登记

| 位置（run 596 行号） | 字段 | 含义 / 剩余缺口 |
| --- | --- | --- |
| `AI/NavMeshQueryReal.cs:613` | `_lastPathEndRef` | 路径终点缓存状态；与在用的 `_lastPathStartRef` 成对，终点侧从未接线 |
| `Rendering/GeometryBufferGenerator.cs:495` | `_fallbackPipeline` | GBuffer 回退管线未创建 |
| `EngineApplication.cs:146` | `_frameIndex` | 帧内索引；帧计数已由 `_frameCount` 完整实现，纯重复 |
| `Audio/AudioSynthReal.cs:54` | `_lastWhiteNoise` | 白噪声平滑状态未接（当前直接用 `_random`） |
| `Network/NetworkDebugSystem.cs:88` | `_jitterSamples` | 抖动样本计数；与第 7 批 `_jitterAccum` 同组残留，遥测未接线 |
| `Platform/SDL2Window.cs:994` | `_mouseButtonsDown` | SDL2 鼠标按键状态未接；触摸状态走 `_activeTouches` |
| `UI/WidgetControls.cs:605` | `_repeatKey` | 按键重复；与第 8 批 `_repeatTimer` 同组残留，功能整体未实现 |
| `AI/CrowdSimulationSystem.cs:133` | `_fallbackVelocity` | ORCA 求解失败时的回退速度未接（文档注释声称有） |
| `Rendering/HairRenderer.cs:814` | `_tessellatePSO` | 头发曲面细分 GPU 管线未创建 |

全部逐条确认在各自作用域内无其它引用（注释引用不算使用），删除零行为变化。

## 进度口径（更新）

第 10 批后累计 **10 批 / 99 条**云端逐条实证警告已处置（另修 1 条自我引入的编译错误），
其中第 10 批含 1 处真实功能接回。注解上限 10 条/run，剩余总量仍不静态估计；
继续按 run 推进，不提前宣告清零。

## 第 11 批（run 597）：CS0414 存量开始显现

run 597 的 10 条里 **8 条是 CS0414**（字段被赋值但值从未被读）+ 2 条 CS0169，
说明移除 4 类 NoWarn 后，不同类别的存量确实在按 10 条/run 上限交错出队。
按第 10 批口径处置（能接回的接回、其余删并登记），本批无低风险接回点：
涉及 GI 时间累积首帧、Vorbis EOS、语法高亮缓存等真机/画质相关逻辑，
无本地 SDK 与 GPU 时强行改会引入无法验证的行为，故**只登记不猜修**。

| 位置（run 597 行号） | 字段 | 类别 | 剩余缺口（登记） |
| --- | --- | --- | --- |
| `Rendering/EfficientGIApproximation.cs:611` | `TemporalGIAccumulator._initialized` | CS0414 | 声明 false、Reset/Resize 各写一次 false，Accumulate 从未读；首帧历史缓冲为 0 却按 `_blendFactor` 混合，首帧 GI 亮度偏低。需真机出图验证后接回首帧直写 |
| `Physics/PhysicsJobSystem.cs:1327` | `PhysicsPipeline._disposed` | CS0414 | Dispose 只写标志、从不读；已改为显式注释的 IDisposable 空契约，不伪装成释放了资源 |
| `Materials/MaterialGraph.cs:166` | `MaterialNode._counter` | CS0414 | 静态计数器残留，节点 Id 已用 Guid，纯冗余 |
| `Audio/VorbisDecoder.cs:1788` | `VorbisDecoder._eofflag` | CS0414 | SetupReset 两次清零、Blockin 末尾 `if (eos)` 置 1，从未读；EOS 标志未参与解码状态机 |
| `UI/TextBox.cs:42` | `TextBox._visibleText` | CS0414 | 密码遮蔽已由 `DisplayText` 实现，纯冗余 |
| `CodeEditing/CodeEditorView.cs:1484` | `TextEditorControl._cachedSegments` | CS0414 | 只有 InvalidateHighlighting 写 null，渲染路径从未读；高亮缓存未接线 |
| `Network/NetworkTransportLayer.cs:408` | `_congestionBackoff` | CS0414 | 只在声明初始化 1.0f，拥塞退避未接 |
| `World/StreamingSystem.cs:809` | `_updateTimer` | CS0169 | 流送分帧计时未接 |
| `AI/NavMeshQueryReal.cs:612` | `_lastPathStartRef` | CS0169 | 与第 10 批 `_lastPathEndRef` 成对，路径缓存复用整体未接 |
| `VFX/BeamTrailSystem.cs:383` | `TrailDataExtended._oldestPointAge` | CS0169 | 拖尾最老点年龄未用于淘汰 |

删除 CS0414 字段时同步删掉全部赋值语句；`if (eos) _eofflag = 1;` 是单语句 if，
整行移除（`eos` 参数在 2121/2143 仍有使用，未产生新未用变量）。

### 仓库状态注记

本批期间云端出现外部提交 `964d70b`（PR #180，YamaCLI 平台导出契约包），
本地 main 已 fast-forward 合入后再继续，未覆盖他人工作。

## 进度口径（更新）

第 11 批后累计 **11 批 / 109 条**云端逐条实证警告已处置（另修 1 条自我引入的编译错误），
含 1 处真实功能接回（查询缓存失效）。注解上限 10 条/run，剩余总量仍不静态估计；
继续按 run 推进，不提前宣告清零。

## 第 12 批（run 601）：CS0414 第二批，多变量声明与空壳 API

run 601 的 10 条全部 CS0414。按第 10/11 批口径：无低风险接回点，删除字段及全部
赋值语句；删除后变成空壳的公共 API 保留并写明"未接线"，不伪装成有实现。
涉及多变量声明时整行删除（同批被注解上限截断的变量也一并核对为零引用）。

| 位置（run 601 行号） | 字段 | 剩余缺口（登记） |
| --- | --- | --- |
| `Network/RPCSystem.cs:527` | `RpcRegistry._isScanned` | ScanAssembly 写 true、Clear 写 false，从未读；扫描去重门控缺失。但 ScanAssembly 支持多程序集，不能简单加 early-return，需按程序集维度设计 |
| `Physics/BroadphaseSystem.cs:956` | `UniformGrid._dimX/_dimY/_dimZ` | 三维网格维度整行零引用；稀疏 cell 已改走 `_sparseCells` 字典 |
| `Audio/AudioSynthReal.cs:588` | `VCF._moogDelay1..4` | Moog 梯形滤波延迟级声明 + Reset 赋值链零读；实际滤波走 `_moogStage1..4` |
| `Audio/AudioMixer.cs:91` | `StreamingAudioManager._bufferSizeSeconds/_preloadBuffers` | 流式音频缓冲秒数/预加载数未接 |
| `Sequencer/CinemachineSystem.cs:954` | `CameraNoise._noiseSeed` | 构造写 0.5f，Evaluate 走无状态路径；保留空构造并注明未接线 |
| `CodeEditing/CodeEditorView.cs:1484` | `TextEditorControl._cachedSegmentLine` | 与第 11 批 `_cachedSegments` 成对；InvalidateHighlighting 保留为空壳并注明 |
| `Scripting/ScriptEngine.cs:355` | `_initialized` | Initialize() 只写标志；构造已建 Loader/Registry，无门控。Initialize 保留为空壳并注明 |
| `Audio/AudioDecoderReal.cs:565` | `AudioStreamResampler._fractionalPosition` | 构造/Reset 两处写 0.0，从未读；重采样小数相位未接（当前走整数步进） |

## 进度口径（更新）

第 12 批后累计 **12 批 / 119 条**云端逐条实证警告已处置（另修 1 条自我引入的编译错误），
含 1 处真实功能接回（查询缓存失效）。注解上限 10 条/run，剩余总量仍不静态估计；
继续按 run 推进，不提前宣告清零。

## 第 13 批（run 605）：CS0414 第三批

10 条全为 CS0414，按既定口径删除字段与全部赋值语句，逐项登记缺口。
`RHITimerQuery.Dispose()` 由表达式体改为带诚实注释的空壳；其它赋值行删后
所在方法仍有其它语句，无空方法产生。

| 位置（run 605 行号） | 字段 | 剩余缺口（登记） |
| --- | --- | --- |
| `Audio/AudioSyncSystem.cs:159` | `AudioBeatTracker._started` | 节拍追踪启动标志写 false 从未读；首拍门控未接 |
| `Editor/LevelEditor/TerrainEditor.cs:487` | `NoiseBrushMode._seed` | 噪声笔刷种子只初始化 42，未参与噪声生成 |
| `AI/CrowdSimulationReal.cs:202` | `RVOSimulator._obstaclesDirty` | 增删障碍时写 true，从未读；空间分区失效门控未接 |
| `World/StreamingSystem.cs:672` | `VisibilityManager._planesCached` | SetViewProjection 写 false，从未读；视锥平面缓存门控未接 |
| `Input/InputSystemReal.cs:1303` | `InputActionReal._intValue` | 动作整型值在 Reset 写 0，从未读；当前走 float/bool/Vector2 通道 |
| `Network/NetworkPredictionReal.cs:507` | `RollbackNetcodeReal._isRollingBack` | RollbackTo 写 true、结束写 false，从未读；回滚期输入抑制门控未接（涉及预测语义，不猜修） |
| `Editor/GizmoSystem.cs:338` | `TransformGizmo._meshDirty` | 网格重建写 false、Dispose 写 true，从未读；脏标记缓存未接 |
| `Input/InputBrushSystem.cs:431` | `InputGestureSystem._panActive` | 平移手势标志在重置写 false，从未读 |
| `Vulkan/VulkanCommandList.cs:383` | `_pushConstantsDirty` | Reset 写 false，从未读；push constant 刷新门控未接（GPU 路径，需真机验证） |
| `RHI/RHIMissingTypes.cs:260` | `RHITimerQuery._disposed` | 表达式体 Dispose 只写标志；改为带注释空壳 |

## 进度口径（更新）

第 13 批后累计 **13 批 / 129 条**云端逐条实证警告已处置（另修 1 条自我引入的编译错误），
含 1 处真实功能接回（查询缓存失效）。注解上限 10 条/run、日志正文 403，
剩余总量仍不静态估计；继续按 run 推进，不提前宣告清零。

## 第 14 批（run 609）：真接回一个公共事件，其余登记

### D1 真接回：`AssetDatabase.OnAssetUpdated`

run 609 报 `AssetDatabase.OnAssetUpdated` 为 CS0414（公共事件只在 `Dispose()`
里被置 null，从未触发）。这不是可删除的私有残留，而是公共 API 的语义缺口：
`RegisterAsset` 重新登记**已存在的 Guid** 本应算"更新"，却一直触发
`OnAssetImported`，`OnAssetUpdated` 永远不会被调用。

本轮在 `RegisterAsset` 内以 `_assetsByGuid.ContainsKey(guid)` 判定
`isUpdate`：更新路径触发 `OnAssetUpdated`，新登记路径仍触发 `OnAssetImported`。
事件进入真实业务链，公共 API 得到兑现而非删除。

### D2 其余 9 条（全 CS0414）

| 位置（run 609 行号） | 字段 | 剩余缺口（登记） |
| --- | --- | --- |
| `Input/InputActionMapReal.cs:412` | `MultiTapInteraction._lastTapTime` | 双击间隔时间戳两处写 0，从未读；间隔判定走 `_elapsedSinceLastTap` |
| `Network/NetworkTransportReal.cs:1425` | `PacketLossSimulator._reorderDelay` | 重排延迟写 0，从未读；丢包/重排模拟未接 |
| `Core/SerializationSystem.cs:407` | `VersionedSerializer._nextTypeId` | 自动类型 id 分配未接（`RegisterType` 由调用方显式传 id） |
| `UI/UmgWidgetSystem.cs:1576` | `UmgRenderer._rootSig` | 根签名未创建/绑定；UMG GPU 渲染路径未接线 |
| `UI/WidgetSystem.cs:190` | `_mouseInViewport` | 视口内鼠标标志写 true 从未读 |
| `Editor/Panels/OutlinerPanel.cs:29` | `_showHidden` | 大纲面板隐藏项开关未接 UI 逻辑 |
| `Vulkan/VulkanSyncManager.cs:503` | `SubmitInfoBuilder._useTimeline` | 提交构建器 timeline 开关未读（同名但另有在用的 `VulkanTimelineSemaphore._useTimeline`，未动） |
| `Physics/CharacterControllerSystem.cs:2216` | `AICharacterController._jumpCheckDistance` | AI 跳跃检查距离未读 |
| `Gameplay/NPCDialogSystem.cs:906` | `DialogEngine._disposed` | Dispose 写标志从未读，同方法仍有其它清理语句；删除后无空方法 |

## 进度口径（更新）

第 14 批后累计 **14 批 / 139 条**云端逐条实证警告已处置（另修 1 条自我引入的编译错误），
含 **2 处真实功能接回**（查询缓存失效、OnAssetUpdated 事件）。注解上限 10 条/run、
日志正文 403，剩余总量仍不静态估计；继续按 run 推进，不提前宣告清零。

## 第 15 批（run 613）：自引入编译错误的真修 + 5 条新警告

### 先认错：第 14 批漏删赋值导致 Build 红

`SubmitInfoBuilder._useTimeline` 被判 CS0414 后，第 14 批删了字段声明，但当时
上下文 grep 用了 `hits[:6]` 截断，漏看 513/528/571 三处赋值，run 613 报 6 条
重复 CS0103（`The name '_useTimeline' does not exist`）。本轮删掉三处赋值真修：
`AddWaitTimeline` / `AddSignalTimeline` / `Clear` 删后仍有其它语句，无空方法。
**教训已固化**：删除多变量/字段前必须取全量出现，不能截断抽样。

同文件 256 行起的 `_useTimeline`（另一类的成员，有 `UseTimeline` 属性与 6 处真实读取）
未动；`EntityQueryCache.cs` 495 行 `QueryCacheManager._disposed` 同理未动。

### 本批 5 条新 CS0414（另 6 条注解是同一编译错误的重复占位）

| 位置（run 613 行号） | 字段 | 处置 / 剩余缺口 |
| --- | --- | --- |
| `Networking/NetworkReplication.cs:777` | `SnapshotInterpolator._maxBufferTime` | 纯声明删除；同伴 `_interpDelay`/`_maxExtrapolationTime` 均有属性在用，不动。快照缓冲上限未接 |
| `Editor/Panels/TerrainEditorPanel.cs:70` | `_brushPreviewDirty` | 声明 + `BindTerrain` 赋值删除；笔刷预览脏标记未接 |
| `Audio/AudioMixer.cs:119` | `VoiceChatManager._frameSize` | 多变量声明中只去掉 `_frameSize = 480`；`_sampleRate` 由 `SampleRate` 属性在用，保留。语音帧大小配置未接 |
| `Network/NetworkDebugSystem.cs:344` | `NetworkConditionSimulator._bytesSentThisSecond` | 声明 + 两处清零赋值删除；带宽窗口只按时间推进，字节计数未接 |
| `ECS/EntityQueryCache.cs:40` | `EntityQueryCache._disposed` | 声明 + Dispose 内赋值删除（lock 块仍有两行 Clear）；释放标志未读 |

## 进度口径（更新）

第 15 批后累计 **15 批 / 144 条**云端逐条实证警告已处置，另有 **2 条自引入编译错误**
真修（第 9 批的 `Buffer.MemoryCopy`、本批的漏删赋值），含 2 处真实功能接回。
注解上限 10 条/run 且编译错误会重复占位，单批有效推进量可能低于 10；
剩余总量仍不静态估计，不提前宣告清零。

## 第 16 批（run 614）：首次进入测试工程 + 注解去重口径

run 614 的 8 条 failure 注解实际是 **4 条唯一警告各重复 2 次**（此前按条数计会重复计数）。
本批起按「唯一警告」计进度，重复注解不计入。也是首次清到 `YamaEngine.Tests/` 工程。

### E1 真实语义修复：`TestRow` 的隐藏 + 双存储

`DataTableDepthTests.cs` 的 `TestRow : DataTableRow` 重声明了
`Name` / `RowIndex`，而基类 `DataTableRow`（`DataSystem/DataTableSystem.cs:25`）
已提供同名属性（`string.Empty` / `-1`）。`DataTable<TRow>` 以 `TRow : DataTableRow`
约束按基类引用读取，子类属性写入不会生效——与第 25 节 `gen_brick_kit.py` 的
`Enabled` 双存储同类。本轮删除两个重复声明，测试行复用基类属性（全仓无直接读写
`TestRow.Name/RowIndex` 的代码），并留注释说明。

### E2 两条纯未用局部变量（CS0219）

| 位置 | 变量 | 处置 |
| --- | --- | --- |
| `CoroutineTests.cs:243` | `object? received` | 只声明未用，删除（全量出现 1 次） |
| `ImporterDepthTests.cs:45` | `int nodeHeader = 13` | 注释性常量，实际二进制写入用 BitConverter 直接写，删除 |

## 进度口径（更新）

第 16 批后累计 **16 批 / 148 条唯一实证警告**已处置（另修 2 条自引入编译错误），
含 3 处真实功能/语义接回（查询缓存失效、OnAssetUpdated 事件、TestRow 双存储消除）。
本批 ann 总数 9（低于上限 11）且出现重复注解，但**不据此推断剩余总量**；
日志正文 403 与 10 条/run 上限仍是硬约束，继续按 run 推进，不提前宣告清零。

## 第 17 批（run 615）：4 类 NoWarn 清尾收官 + 假实现注释静态排查

### 收官证据：CI 不再产生失败注解

run 615（`994aa05`，第 16 批落地后）的 `Build + Test + Smoke (.NET 10 / Windows)`
check-run 只有 **1 条 Node.js 20 弃用 warning，0 条 failure 注解**，且
Build `-warnaserror` / dotnet test / Headless Smoke 全 success。
即：此前移除的 4 类 NoWarn（CS0219 / CS0169 / CS0414 / CS0108）对应的
**生成式存量警告，在 CI 实际编译面内已清完**，不再是"靠抑制维持的绿灯"。

口径限定（不夸大）：这只覆盖 CI 构建的 3 个托管项目（YamaEngine、
YamaEngine.Tests、YamaCLI）；`Directory.Build.props` 仍有 **36 类** NoWarn（脚本精确统计，非估算），
各自是另外的工程理由（见下），编辑器 / C++ 桥接 / sln 外工程不在门禁内。

### 静态排查：注释掉的实现

对 `YamaEngine/**/*.cs` 做两轮扫描：连续 >=3 行注释块 **253 处**；
去掉 `//` 后仍像 C# 语句的连续块（>=2 行）**73 处**。逐类判读结论：
绝大多数是**文件头用法示例、算法公式推导、GLSL/着色器布局说明、带 `...` 的伪代码**，
不是被注释掉的真实实现，不需要改动。

唯一确证的"假实现"：`Rendering/FoliageRenderingSystem.cs` 的 `CullInstances`。

| 项 | 状态 |
| --- | --- |
| 方法参数 `RHITexture? hzbTexture` | 已就位，方法内除注释外零读取 |
| 配置 `EnableHZBOcclusion`（默认 true，4 档预设均设置） | 全仓无真实读取 |
| `if (_config.EnableHZBOcclusion && hzbTexture != null) { if (IsOccluded(...)) continue; }` | 整段被注释，`IsOccluded` 从未定义 |

处置：**删除这段注释掉的假实现**，替换为显式未接线说明（参数/配置已就位、
采样未实现、需真机 GPU 验证），零行为变化。保留签名不动，避免影响 3 处调用方。
接回 HZB mip chain 属真机 GPU 主管线工作，登记在此，不猜修。

### 剩余 36 类 NoWarn 的分类边界（不擅自再开清尾线）

| 组 | 类别 | 量级 / 理由 |
| --- | --- | --- |
| 可空性存量 | CS8600-8622、CS8625/8629/8634/8669/8670/8714/8765/8767、CS8500/8073/8321（21 类） | 2026-11-15 全量探测 2928 条（CS8618 占 1290），需子系统接入 Nullable 后逐项消除，属路线图 |
| 占位成员 | CS0649 / CS0067 / CS0417 | 预留 API 面与事件 stub，待子系统接入 |
| 继承与命名 | CS0109 / CS0114 | 基类 API 稳定性；**CS1717 已由 PR #184 合并拆除**（`5f1e628`：真修唯一自赋值 + `Directory.Build.props` 移除抑制，类别 37 → 36） |
| 其他已确认非缺陷 | CS0465 / 0628 / 0675 / 0472 / 0420 | 已逐项确认 |
| Silk.NET 互操作 | CS9191 / 9192 / 9193 | native 指针 / ref-in 惯用法 |
| 废弃 API | SYSLIB0014 | FTP 部署用 FtpWebRequest，.NET 无替代 |

口径纠偏：本台账第 1 批记的「44 → 40 类」是当时的快照；期间并发工作又拆除 3 类
（40 → 37），PR #184 再拆 1 类（37 → 36）。**以当前文件实数的 36 类为准**，
不再沿用历史数字。PR #184 的 CI（run 616/617）已随合并完成，其云端绿灯证据见
`docs/nowarn_baseline.json` 与 `scripts/nowarn_probe.py`。

## 进度口径（收官）

**17 批 / 148 条唯一实证警告**处置完毕（第 17 批为收官验证与静态排查，无新警告）；
另修 2 条自引入编译错误；3 处真实功能/语义接回（查询缓存失效、OnAssetUpdated 事件、
TestRow 双存储消除）；60+ 项未接线缺口逐项登记。
「4 类生成式 NoWarn 存量」这条清尾线到此结束；剩余为真机 GPU 主管线、
0xC0000005 根因、性能与出图基线、workflow 落地，以及上表各组 NoWarn 的路线图级工作。

## 第 18 批（run 620）：拆抑制后暴露的 3 处自赋值 → 坏实现收敛 + 探针口径修正

### 新信号与口径说明

PR #184（`5f1e628`）拆除 CS1717 抑制后，run 620（`0d31ef8`）的 check-run 报出
**3 条唯一 CS1717**（各重复 2 次，共 6 条 failure 注解）：`MeshEditTools.cs:765/766`、
`AudioSystem.cs:350`。workflow 结论仍 success（failure 是 problem-matcher 注解级别，
与 workflow conclusion 不是同一口径），Build/Test/Smoke 全绿。
即：第 17 批"4 类存量清完"只覆盖当时被移除的 4 类；**并发拆掉的 CS1717 又放出一批
更深的生成式残留**，清尾线因此再开一层——这正是"挖深度"而非扩广度。

### F1 真缺陷：`MeshEditTools.Extrude` 是"生成到一半放弃"的坏实现

| 证据 | 内容 |
| --- | --- |
| 方法头注释 | "沿面法线挤出选中面。原始面的顶点被复制并沿法线偏移，侧面由四边形填充" |
| 侧面创建循环 | 空壳：3 个未用局部变量（`v0`/`v1`/`oldV0`）+ "我们需要在修改前保存原顶点索引" |
| 方法尾注释 | "由于上面在循环中修改了 VertexIndices，我们需要重写实现 / 让我重新实现" |
| 占位代码 | `mesh.Vertices = mesh.Vertices; // 保持引用` 与 `mesh.Faces = mesh.Faces;` 两处自赋值 |
| 平行实现 | 紧邻的 `ExtrudeFaces` 自注 **"正确实现"**：修改前快照原始顶点、按 `edgeFaceMap` 判断共享边决定是否生成侧面四边形 |

全仓 grep 确认两者均**零调用方**（`TUTORIAL.md` / `USER_GUIDE.md` / 测试里的 `Extrude` 指
`MeshEditOperations.ExtrudeFace`，与本方法无关），API 参考签名表有 `Extrude` 条目。
处置：保留公共 API 名与签名，改为对 `ExtrudeFaces` 的**薄委托**，删除 54 行坏实现
（含空壳循环、3 个未用局部变量、"让我重新实现"注释、两处自赋值）。
这不是新增能力，是收敛重复实现 + 消除假实现，同时让 `Extrude` 从"调用即产生错误拓扑"
变为与已声明的正确实现一致。

### F2 `AudioSystem` 3D 衰减近场分支

`if (dist < inst.MinDistance) inst.Volume = inst.Volume;` 语义是"近场保持满音量、不衰减"，
自赋值等价 no-op，但属生成式冗余且触发 CS1717。重构为：
`dist > MaxDistance` 衰减 0.01；`dist >= MinDistance` 按 rolloff 插值；
`dist < MinDistance` 由注释显式说明不衰减。**零行为变化**，无自赋值、无空分支。

### F3 工具链口径缺陷：`nowarn_probe.py` 漏报成员自赋值

PR #184 的探针声称"CS1717 正则修正后全仓仅 1 处真实自赋值"，但云端 problem matcher
实测 3 处。根因：旧正则 `(?<![\w.])\b(\w+)\s*=\s*\1\s*;` 用"排除一切带点号左侧"
来躲 `clone.X = X;` 误报，代价是把真正自赋值 `mesh.Vertices = mesh.Vertices;` 也排掉。

修法：允许点号，用**左右完整表达式文本相同**作判据
`(?<![\w.])([\w.]+)\s*=\s*\1\s*;`——`clone.X = X;` / `a.X = b.X;` 天然不命中，
不必靠排除点号压误报。新增 `--self-test`：7 个固定样本（3 命中 / 4 不命中）可复现回归，
本地实测 PASS。`--gate` 只比类别集合与基线，本次改动不影响 PR #185 的门禁结论。

**未接入云端工作流**：`.github/workflows/` 写入受令牌 `workflow` scope 限制，且并发
PR #185 正在改 `ci/repo-guards.yml`，不抢改。自检可在任意平台本地运行。

### 并发边界（已随 rebase 落定）

写作时 `nowarn_probe --gate` 报 `CS0109 hits=2`、`CS0420 ← 可拆除候选`，属
**PR #185**（`fix/quality-nowarn-cs0109`，run 621）范围，本批未抢改；
rebase 时该 PR 已合并（`070d529` + `7e7b376`），其改动完整保留，
`nowarn_probe.py` 的冲突按上文方式合并。

## 进度口径（更新）

第 18 批后累计 **18 批 / 151 条唯一实证警告**处置，另修 2 条自引入编译错误，
**4 处真实功能/语义接回**（查询缓存失效、OnAssetUpdated 事件、TestRow 双存储消除、
Extrude 坏实现收敛），60+ 项未接线缺口逐项登记。
NoWarn 类别**实为 35**（本批未动 `Directory.Build.props`）：rebase 期间并发 PR #185
（`070d529`）合并，拆除 CS0109 冗余抑制、把 CS0420 由"同行近似误判候选"升级为
精确探针（16 处真实触发，抑制必要），类别 36 → 35；`nowarn_probe.py` 冲突以
「保留 PR #185 的精确探针结构 + 本批 CS1717 正则修正与 `--self-test`」合并，
`--self-test` 7 样本 PASS、`--gate` PASS（拆除候选：无）。第 17 批的「36 类」
是合并前快照，以本节实数为准。剩余为真机 GPU 主管线、
0xC0000005 根因、性能与出图基线、workflow 落地，以及各组 NoWarn 的路线图级工作。

## 第 19 批（run 625）：拆 CS0109 抑制后释放的 10 处冗余 `new`

PR #185 拆除 CS0109 抑制后，run 625（`96a6e9e`）的 check-run 报 **10 条唯一 CS0109**
（"The new keyword is not required"），全部集中在 `Vulkan/VulkanCommandList.cs`。
与第 18 批同构：并发质量轴每拆一类抑制，就放出一层更深的生成式存量。

### 处置：只删编译器点名的 10 处

| 行号 | 方法 | 行号 | 方法 |
| --- | --- | --- | --- |
| 517 | `ResourceBarrier` | 1340 | `SetComputeRootConstantBufferView` |
| 523 | `ResourceBarriers` | 1366 | `SetGraphicsRoot32BitConstants` |
| 1275 | `SetGraphicsRootConstantBufferView` | 1403 | `SetComputeRoot32BitConstants` |
| 1280 | `SetGraphicsRootShaderResourceView` | 1487 | `IASetVertexBuffers` |
| 1285 | `SetGraphicsRootUnorderedAccessView` | 1599 | `SetStencilRef` |

编译器已明确判定这些"不隐藏可访问成员"，删 `new` 零语义变化、不触发 CS0114。

### 其余 8 处 `new` 保留（不靠静态推断抢改）

同文件仍有 8 处 `public new void`。查基类 `RHICommandList`
（`YamaEngine/RHI/RHIDevice.cs:142` 起的多段声明）可确认其中若干**确有同名可访问成员**：
`SetViewport(RHIViewport)`（294）、`SetViewports(RHIViewport[])`（295）、
`SetScissorRect(RHIScissorRect)`（369）、`SetScissorRects(RHIScissorRect[])`（373）、
`SetComputeRootShaderResourceView(int, ulong)`（414）、
`SetComputeRootUnorderedAccessView(int, ulong)`（418）——这些属 **CS0114**（隐藏需 new），
该抑制仍在 35 类清单内，是另一条路线图。余下 `SetBlendFactor` / `SetPredication`
是否 CS0109 由**云端下一批注解**判定，不按第 18 批 F3 刚修过的"静态口径 ≠ 编译器口径"
教训去猜。10 条/run 上限本就要求继续按 run 取证。

### 元口径注记

连续多批出现「check-run annotation 级别 `failure`，但 workflow conclusion `success`、
Build/Test/Smoke 全绿」：注解来自 problem matcher，与 job 结论不是同一判定。
本批既不以"结论绿"为由忽略注解，也不把注解误报成构建失败。

## 进度口径（更新）

第 19 批后累计 **19 批 / 161 条唯一实证警告**处置，另修 2 条自引入编译错误，
4 处真实功能/语义接回，60+ 项未接线缺口逐项登记。NoWarn 实数 **35 类**。
剩余为真机 GPU 主管线、0xC0000005 根因、性能与出图基线、workflow 落地，
以及各组 NoWarn 的路线图级工作（含本批显式区分的 CS0114）。

## 第 20 批（run 626）：第 19 批预判被证实 + CS0109 线进入收口验证

run 626（`cbf3f69`）报 **3 条唯一 CS0109**（各重复 2 次，共 6 条 failure）：

| 位置 | 成员 | 说明 |
| --- | --- | --- |
| `Vulkan/VulkanCommandList.cs:1605` | `SetBlendFactor(Vector4)` | 第 19 批明确留给"云端下一批判定"的两处之一，被证实为 CS0109 |
| `Vulkan/VulkanCommandList.cs:1616` | `SetPredication(RHIBuffer, ulong, bool)` | 同上 |
| `GameFramework/GameModeSystem.cs:60` | `GameModeDeathmatch.ScoreLimit` | 新位置，属性上的冗余 `new` |

三处均删除冗余 `new`，零语义变化（`ScoreLimit` 在同文件 159/175 行的读取不受影响）。
`VulkanCommandList.cs` 至此 `public new void` **归零**：10（第 19 批）+ 2（本批）
为 CS0109 已删，其余 6 处经基类 `RHICommandList` 核对属 CS0114（真隐藏，抑制仍在）。

全仓静态扫描仍有约 30 处 `public new`（`Actor.cs` 的 `Id`/`Name`/`Position`、
`AudioEffectsSystem.cs` 的 `Name`/`Enabled`/`Mix` 等），但本批注解总数 7
（1 warning + 6 failure）**未触 10 条/run 上限**，说明编译器本次只产生这 3 条 CS0109，
其余是 CS0114 隐藏（该类仍在 35 类 NoWarn 内，属另一条路线图）。
不据此宣告清零：**以本批落地后的下一次云端 run 为收口证据**。

## 进度口径（更新）

第 20 批后累计 **20 批 / 164 条唯一实证警告**处置，另修 2 条自引入编译错误，
4 处真实功能/语义接回，60+ 项未接线缺口逐项登记。NoWarn 实数 35 类。

## 第 21 批（run 631）：CI 编译面收口 + 生成器链路幂等自证

### G1 云端收口证据

run 631（`e689100`，第 20 批落地后）：`Build (Debug | x64 | -warnaserror)`、
`Test (xUnit suite, regression gate)`、`Headless Engine Smoke` 全 success；
check-run 只剩 2 条 Node.js 20 弃用 warning，**失败注解 0 条**。
从 4 类 NoWarn 存量、并发拆 CS1717 释放的 3 处自赋值、拆 CS0109 释放的
13 处冗余 `new`，到本批，**CI 实际编译面内的大范围生成遗留警告已全部收口**。
限定：只覆盖 build.yml 的 3 个托管项目；35 类 NoWarn 中其余各组是路线图级
（可空性存量 2928 条、CS0114 隐藏、Silk.NET 互操作惯用法等），非"生成式残留警告"。

### G2 真修：生成器链路跨步读写导致幂等要 N 趟收敛

**根因**（静态核对 `scripts/effective_code_audit.py:103/198-200` 与
`scripts/regen_all.py` 的 STEPS 顺序）：`effective_code_audit.py` 的
「文档/台账/配置文本」「全仓可计行文本」用 `git ls-files` 逐文件实测行数，
其中**包含本链路后面几步才会重写的产物**（`gen_api_reference.py` 第 7 步的
API 参考页、`sync_docs_figures.py` 第 11 步、`final_quality_audit.py` 末尾的
`docs/final_quality_audit.json`），也包含它自己写的
`docs/EFFECTIVE_CODE_AUDIT.md`。所以单趟 pass 读到的是**上一轮**的文档行数，
报告数字落后一个周期。实测：并发 PR #186 合并后连续三趟的产物变更数
**10 → 3 → 1 → 0**，即旧链路需要多次调用才到不动点。

**处置**：`scripts/regen_all.py` 增加收敛循环——
`touched_hash()` 对生成器可触及的 tracked 文本（后缀
`.md/.json/.csv/.py/.cs/.yml/.props`）取顺序稳定的内容哈希，连续跑 pass 直至
「一趟前后哈希不变」（上限 5 趟），稳定后打印「幂等收敛：第 N 趟后生成器产物
哈希稳定」，不收敛则 `raise SystemExit('再生链路 3 趟后仍未收敛，禁止静默交付')`。
用户自己的未提交改动在 pass 间保持不变，不会被误判为不收敛。
报告自身（`docs/final_quality_audit.json`、`docs/FINAL_QUALITY_AUDIT.md`）按 G3
口径从判据中排除。不改任何审计口径、不改用户要求的"抽取 1/10 验收"规则。

**自修记录**：收敛判据第一版把后缀写成 `'*.md'` 这类 glob 字符串，
`str.endswith(tuple)` 恒为 False，哈希恒为空串、判据形同虚设（假绿）；
改为真实后缀后实测命中 **1931 个文件**，干净态 PASS 1 判"仍在变化"、
PASS 2 判稳定，与手工观察的 10 → 3 → 1 → 0 收敛行为一致。

### G3 口径说明（不修，明确登记）

`final_quality_audit.py` 的 `file:` 单元按设计取自 `git status --porcelain`
（"验收本轮变更文件"），而验收报告自己就是 tracked 文件 → 工作区脏时报告
必然自指、样本数随状态变化。这是设计意图而非漂移。因此：
- 收敛判据是 **G2 的生成器可触及产物哈希稳定**（报告自身排除在外）；
- **最终验收**取"提交不动点后、干净态一次 `regen_all.py --full` 调用后
  `git status` 无新增变化"，而不是"脏工作区里跑一次就 0 diff"。
本批按这两条口径验收，实测 PASS 2 收敛且提交不动点后状态为 0。

### G4 并发产物对齐

PR #186（`ea072ac`，yama matrix 全平台契约包）在 rebase 期间合并，其 YamaCLI
新增命令使已提交的文档产物滞后；干净态再生补齐 10 份真实 catch-up：
README 39.17% → 39.16%，`docs/api/{INDEX,by-namespace/YamaCLI,
by-subsystem/YamaCLI,signatures/YamaCLI}`，`docs/deep-dive/{DEPENDENCY_GRAPH,YamaCLI}`
及三份审计文档。全部为 `GENERATOR_OUTPUTS` 登记的产物，无源码/生成器漂移。

## 进度口径（最终）

**21 批 / 164 条唯一实证警告**处置完毕（第 21 批为收口验证与链路修复，无新警告），
另修 2 条自引入编译错误，4 处真实功能/语义接回，60+ 项未接线缺口逐项登记。
NoWarn 实数 **35 类**。**「修好所有因为大范围生成的问题」这条线到此结束**：
CI 编译面 0 失败注解、生成器链路单次调用自证幂等、全量验收 0 不达标单元。
剩余全部为真机/环境工作：GPU 主管线接线（ReSTIR/SVGF/PathTracer、HZB 遮挡）、
0xC0000005 根因、性能与出图基线、workflow 落地（缺 `workflow` scope）、
35 类 NoWarn 的路线图级收敛。

## 第 22 批（rebase 到 PR #187）：收敛循环真跑满、诊断清单与上限提升

### 并发合流

`fix(depth): batch 21` 提交待推期间，PR #187（`c4fa039`，主管线接线层级门禁
`scripts/pipeline_wiring_gate.py` + `docs/PIPELINE_WIRING.md` +
`docs/pipeline_wiring_baseline.json`）及其文档同步 `6403db2` 合并。
rebase 保留双方 CHANGELOG 条目、未覆盖他人工作。PR #187 新增的 tracked 文本
使 `effective_code_audit.py` 的全仓行数口径整体上移，必须重新收敛文档产物。

### 收敛循环实证（不是调阈值假绿）

rebase 后第一次 `regen_all.py --full` 在 3 趟上限下**明确失败**：
`再生链路 3 趟后仍未收敛，禁止静默交付`。这正是 G2 设计的阻断行为生效——
不静默交出半成品。随后给收敛判据加**逐文件变化清单**诊断，实测：

| 趟 | 变化文件 | 结论 |
| --- | --- | --- |
| PASS 1 | `docs/EFFECTIVE_CODE_AUDIT.md` | 跨步读写顺序依赖 |
| PASS 2 | `docs/EFFECTIVE_CODE_AUDIT.md` | 同上，继续 |
| PASS 3 | 无 | 幂等收敛，生成器产物哈希稳定 |

即振荡源只有一个文件（有效代码审计自身的全仓行数），3 趟到不动点。
把 `MAX_PASSES` 由 3 提到 **5**（docstring 明写"实测通常 2~3 趟，上限 5 趟吸收
并发合并带来的额外一轮"），逐文件变化清单保留为常驻诊断，便于以后定位新的
顺序依赖而不是盲目提高上限。判据仍排除报告自身（G3 口径），不改任何审计口径。

### 与前一节口径的关系（诚实登记）

第 21 批记"干净态 PASS 1 变化 / PASS 2 稳定、提交不动点后一次调用 0 新增变化"
是**当时的不动点**，成立。PR #187 合并改变了 tracked 文件集合，属于新的输入，
收敛循环如实重新跑满 3 趟——不是前一批结论被推翻，也不是生成器漂移。

## 进度口径（不变）

**21 批 / 164 条唯一实证警告** + 2 条自引入编译错误修复 + 4 处真实接回；
第 22 批为并发合流后的收敛验证与工具链稳健性，无新警告、无新增能力面。
NoWarn 实数 35 类。剩余全部为真机/环境工作：GPU 主管线接线、0xC0000005 根因、
性能与出图基线、workflow 落地、35 类 NoWarn 的路线图级收敛。

## 第 23 批（rebase 到 PR #188/#189）：主循环接线完成后的文档口径纠偏

### 并发合流带来的真实状态变化

PR #188（`7d80fda`）把高级光照链接进 `SceneRendererReal.RenderScene` 主循环、
PR #189（`4776e03`）把 PathTracer 挂点接进主循环；接线层级门禁
（`scripts/pipeline_wiring_gate.py`）判定 ReSTIR / SVGF / PathTracer **三条全 L3
in_render_loop**，下一级 L4 gpu_integrated 仍 MISS（缺 GPU command-list 级集成
与 `docs/GPU_VALIDATION.md` 的真机出图 + 帧时间基线）。`docs/PIPELINE_WIRING.md`
的逐层证据由 gate 从源码静态判定，逐条 PASS/MISS 可反查，不是宣称。

### 真修：README 4 处口径滞后（并发合流型文档问题）

README 仍写着「尚未被 SceneRendererReal 调用」「实现完整但未接入主管线」
「让 SceneRendererReal 真正调用 …」，与已合流的 L3 事实冲突。按 gate 判据改为：

| 位置 | 旧口径 → 新口径 |
| --- | --- |
| 61 行「接线缺口」 | 三条已接主循环（L3），未到 L4：缺 GPU command-list 集成与真机出图/帧时间基线 |
| 85 行技术栈标题 | 「高级特性待接入主管线」→「已接主循环、待 L4 GPU 集成」 |
| 90 行渲染管线行 | 「实现完整但未接入主管线」→「已接 RenderScene 主循环（L3），L4 仍缺」 |
| 198 行下一步 | 「主管线接线」→「主管线 L4 集成」，并明写 L3 由 PR #188/#189 完成 |

**不夸大**：L3 是「主循环内存在逐帧驱动调用点」，不等于 GPU 出图正确或性能达标；
L4 与 `docs/GPU_VALIDATION.md` 仍缺，零公开性能数据这条边界保留。
`sync_docs_figures.py` 只同步数字口径、不覆盖这些措辞，单脚本实跑已核对。

### 对前几批「剩余待办」措辞的统一注解

第 17/18/19/21/22 批末尾的「GPU 主管线接线仍是独立待办」是**当时成立**的快照；
自 PR #188/#189 起应读作：
- **已完成**：L2 → L3 主循环挂点接线（三条管线全 L3，门禁可机器判定）；
- **仍缺**：L4 GPU command-list 级集成、`docs/GPU_VALIDATION.md` 真机出图与
  帧时间基线、0xC0000005 根因、workflow 落地、35 类 NoWarn 路线图级收敛。

历史段落原文保留不篡改，以本节为当前口径。

### 生成器链路复验（新输入下的 4 趟收敛）

PR #188/#189 新增 C# 文件使 API 参考、契约测试、能力矩阵、审计台账等
22 份生成器产物需要 catch-up。`regen_all.py --full` 实测：
PASS1 变化 9 文件 / PASS2 变化 5 / PASS3 变化 1（仅 `docs/EFFECTIVE_CODE_AUDIT.md`）
/ **PASS4 稳定**，在 5 趟上限内自证收敛，逐文件变化清单由常驻诊断打印。
验收每趟 `bad_units 0`、`checks_total 4233`，无源码/生成器漂移。

## 进度口径（不变）

21 批 / 164 条唯一实证警告 + 2 条自引入编译错误修复 + 4 处真实接回；
第 23 批为并发合流后的口径纠偏与生成器 catch-up，无新警告、无新增能力面。

## 第 24 批（rebase 到 PR #190/#191/#192）：门禁/证据契约落地后的 README 口径纠偏

### 并发合流要点（均为他人工作，本批不抢改）

| PR | 内容 |
| --- | --- |
| #190 | 堵住 L4「文件存在即升级」漏洞：`gpu_validation_capture.py` + `docs/GPU_VALIDATION_TEMPLATE.md`，L4 仍 MISS 且应继续 MISS |
| #191 | 给 L4 真机采集补「真实产物 → 证据」转写器 `--collect`（self-test 18/18） |
| #192 | `gate_coverage_audit.py` + `docs/GATE_COVERAGE.md`：静态解析 workflow 的 `run` 命令，**8 套守卫云端生效 0/8、仅副本 8**，明确「副本存在 ≠ 云端生效」；本 PR 不启用任何门禁 |

### 真修：README 2 处与并发状态冲突的旧口径

| 位置 | 旧 | 新（有据） |
| --- | --- | --- |
| 64 行工程历史 | 「显式抑制 44 类警告」 | **35 类**（PR #184/#185 与深度清尾逐类拆除），实数以 `docs/nowarn_baseline.json` / `nowarn_probe.py --gate` 为准；「抑制后口径」边界保留 |
| 201 行门禁落地 | 「另 3 个静态 gate 与扩容版构建矩阵已备好落地副本」+ 4 份副本 | `docs/GATE_COVERAGE.md` 判定的 **0/8 生效、仅副本 8**，列全 6 份 `ci/` 副本；明确此前「八套静态守卫全绿」是**本地完整 main 镜像**证据、不是云端背书 |

两处都只改措辞、不动任何生成器/审计口径，且 `sync_docs_figures.py` 实跑确认
它只同步数字、不会覆盖这些文本。README 保留「`repo` scope 令牌写
`.github/workflows/` 会被拒绝」「3 个 sln 外工程」「11 个孤儿源码」等仍成立的限制。

### 当前口径总表（本批核对）

- 主管线：三条管线 **L3 in_render_loop**（PR #188/#189），**L4 gpu_integrated MISS**；
  L4 需 GPU command-list 集成 + `docs/GPU_VALIDATION.md` 真机出图与帧时间基线，
  证据采集契约（PR #190/#191）已就位但**真机产物仍为零**。
- 警告治理：NoWarn **35 类**；CI 编译面生成式存量已清（run 631 零失败注解）。
- 云端门禁：**active 1 个 workflow（build.yml）**，8 套静态守卫 0/8 云端生效。
- 生成器链路：`regen_all.py` 收敛自证，5 趟上限 + 逐文件变化清单。

## 进度口径（不变）

21 批 / 164 条唯一实证警告 + 2 条自引入编译错误修复 + 4 处真实接回；
第 24 批为并发合流后的 README 口径纠偏，无新警告、无新增能力面。
剩余全部为真机/环境工作：L4 GPU 集成与出图/帧时间基线、0xC0000005 根因、
门禁落地（缺 `workflow` scope）、35 类 NoWarn 路线图级收敛。

## 第 25 批（rebase 到 PR #194/#195）：门禁覆盖 0/8 → 0/9 的 README 口径纠偏

### 并发合流（他人工作，本批不抢改）

| PR | 内容 |
| --- | --- |
| #194 | 修 MicroCluster 可见性两处状态缺陷 + 纠正 `PHASE1_GPU_VALIDATION_GUIDE.md` 过时结论，新增 4 个纯 CPU 用例 |
| #195 | 补回漏登记的 15 个用例，新增 `test_inventory_gate.py`（反射发现 vs 显式清单漂移门禁）、`docs/TEST_INVENTORY.md` 与 `test_inventory_baseline.json` |

`docs/GATE_COVERAGE.md` 随之变为 **9 套守卫云端生效 0/9、仅副本 9**，
6 份 `ci/` 落地副本清单不变。

### 真修：README 第 201 行口径滞后

第 24 批刚写入的「8 套守卫云端生效 0/8、仅副本 8」被 PR #195 变成旧口径，
连同「此前八套静态守卫全绿」措辞一并真修为：
**9 套守卫云端生效 0/9、仅副本 9**（注明新增 `test_inventory_gate.py`），
「此前静态守卫全绿是本地完整 main 镜像证据、不是云端背书」。
这是连续第 3 批因并发合流产生的文档口径滞后，处置方式与 23/24 批一致：
以机器判定台账为唯一依据、不篡改历史段落、不夸大云端覆盖。

### 节奏注记

并发 PR 的落地速度已快于无头收敛循环（单次 `regen_all.py --full` 在 5 趟上限下
约 30 分钟），每次 rebase 都会改变 tracked 集合并触发新一轮生成器 catch-up。
这类追尾本身不产生新的引擎能力，属工具链卫生；
`regen_all.py` 的哈希收敛 + 逐文件变化清单让每轮 catch-up 可核对、不静默交付。

## 进度口径（不变）

21 批 / 164 条唯一实证警告 + 2 条自引入编译错误修复 + 4 处真实接回；
第 25 批为并发合流后的 README 口径纠偏，无新警告、无新增能力面。
剩余全部为真机/环境工作：L4 GPU 集成与出图/帧时间基线、0xC0000005 根因、
9 套门禁落地（缺 `workflow` scope）、35 类 NoWarn 路线图级收敛。
