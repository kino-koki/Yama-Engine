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

第 8 批后累计 **8 批 / 80 条**云端逐条实证警告已处置（前 7 批 70 条 + 第 8 批 10 条）。
check-run 注解上限 10 条/run，剩余总量无法从本地静态分析可靠估计，继续按 run 推进；
不静态估总数、不提前宣告清零。
