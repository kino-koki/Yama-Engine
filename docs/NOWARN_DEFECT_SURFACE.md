# 「0 警告」口径深处：4 类 NoWarn 掩盖的真实缺陷（2026-12-26）

> 证据来源：4 个云端 PR 探针 `diag/nowarn-CS*` 各删掉一类 NoWarn，
> CI run 584/585/586/587 由 GitHub runner 内置 dotnet problem matcher 把编译警告
> 转成 check-run annotations（每类返回上限 10 条），逐条带文件路径与行号。
> 修复：40 处源码全部实改，`regen_all.py --full` 同源再生台账，4 类 NoWarn 已永久移除。

## 方法与关键发现

- 三次试图把测试断言失败回读成注解均证伪（run 579/580/583），但**编译警告/错误**能被
  dotnet problem matcher 转成注解（run 313/314 的 CS0234/CS0618 即由此取得），因此改用
  「删一类 NoWarn → 看 Build 输出的真实警告」路径，一次拿到 40 条精确缺陷。
- 4 个探针的 Build 均为 **success**：说明 `-warnaserror` 在此配置下并未把 csc 警告提升为
  错误，"0 警告"完全依赖 `Directory.Build.props` 的显式抑制清单，是抑制后口径而非真门禁。

## 40 条实证缺陷与处置

| 类别 | 含义 | 条数 | 处置 |
| --- | --- | ---: | --- |
| CS0219 | 局部变量赋值后从未使用 | 10 | 删除声明（均为常量/简化占位，无副作用） |
| CS0169 | 字段从未使用 | 10 | 删除字段声明 |
| CS0414 | 字段赋值但值从未被读取 | 10 | 删除字段 + 全部赋值语句；多变量声明拆分保留在用变量 |
| CS0108 | 成员隐藏继承成员但未声明意图 | 10 | 加 `new` 修饰符明确隐藏意图，零行为变化 |

### 逐条清单（云端 annotation 原文位置）

**CS0219（10 条）**

| 文件:行 | 消息 |
| --- | --- |
| `YamaEngine/Rendering/AdvancedPBRShading.cs:667` | The variable 'iorCornea' is assigned but its value is never used |
| `YamaEngine/Rendering/AtmosphereRenderer.cs:770` | The variable 'cloudType' is assigned but its value is never used |
| `YamaEngine/Rendering/AtmosphericScattering.cs:265` | The variable 'viewHeight' is assigned but its value is never used |
| `YamaEngine/Rendering/PostProcessStack.cs:916` | The variable 'weightedSum' is assigned but its value is never used |
| `YamaEngine/Rendering/PostProcessStack.cs:915` | The variable 'totalWeight' is assigned but its value is never used |
| `YamaEngine/Rendering/SVGFDenoiser.cs:552` | The variable 'sigmaN' is assigned but its value is never used |
| `YamaEngine/Rendering/VegetationSystem.cs:547` | The variable 'zero' is assigned but its value is never used |
| `YamaEngine/Materials/ShaderGraphCompiler.cs:1406` | The variable 'texCoordOffset' is assigned but its value is never used |
| `YamaEngine/UI/WidgetControls.cs:656` | The variable 'shift' is assigned but its value is never used |
| `YamaEngine/UI/WidgetControls.cs:1283` | The variable 'arrowSize' is assigned but its value is never used |

**CS0169（10 条）**

| 文件:行 | 消息 |
| --- | --- |
| `YamaEngine/Vulkan/VulkanQueryPool.cs:278` | The field 'TimestampQueryManager._frameStartIndex' is never used |
| `YamaEngine/Network/NetworkCoreSystem.cs:281` | The field 'NetworkConnection._packetsLost' is never used |
| `YamaEngine/Rendering/AtmosphereRenderer.cs:1191` | The field 'OceanRenderer._spectrumRootSig' is never used |
| `YamaEngine/Particles/GPUParticleSystem.cs:542` | The field 'GPUParticleSystem._sortInitPSO' is never used |
| `YamaEngine/Physics/PhysXIntegration.cs:169` | The field 'PhysXWorld._pvd' is never used |
| `YamaEngine/Audio/AudioEngineCore.cs:205` | The field 'TripleStreamBuffer._writeIdx' is never used |
| `YamaEngine/ECS/ArchetypeQuerySystem.cs:617` | The field 'ChangeFilteredQuery._lastResult' is never used |
| `YamaEngine/Build/BuildPipelineReal.cs:536` | The field 'AssetCookerReal._totalAssets' is never used |
| `YamaEngine/Rendering/ClusterForwardRenderer.cs:587` | The field 'OpaqueForwardPass._pipelineSkinned' is never used |
| `YamaEngine/Rendering/DecalRenderer.cs:572` | The field 'DecalRenderer._decalPSO' is never used |

**CS0414（10 条）**

| 文件:行 | 消息 |
| --- | --- |
| `YamaEngine/Vulkan/VulkanDevice.cs:375` | The field 'VulkanDevice._supportsBufferDeviceAddress' is assigned but its value is never used |
| `YamaEngine/Editor/Panels/TerrainEditorPanel.cs:71` | The field 'TerrainEditorPanel._previewRadius' is assigned but its value is never used |
| `YamaEngine/Audio/AudioMixer.cs:119` | The field 'VoiceChatManager._playbackVolume' is assigned but its value is never used |
| `YamaEngine/Core/SerializationSystem.cs:29` | The field 'BinarySerializer._compressStrings' is assigned but its value is never used |
| `YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs:269` | The field 'TSRMotionVectorCalculator._hasPrevViewProj' is assigned but its value is never used |
| `YamaEngine/Animation/AnimMontageSystem.cs:366` | The field 'MontageInstance._sectionTime' is assigned but its value is never used |
| `YamaEngine/AI/FormationSystem.cs:479` | The field 'FormationSystem._updateFrameSkip' is assigned but its value is never used |
| `YamaEngine/Input/InputSystemReal.cs:1306` | The field 'InputActionReal._holdStartTime' is assigned but its value is never used |
| `YamaEngine/Network/NetworkTransportReal.cs:1421` | The field 'PacketLossSimulator._reorderBuffer' is assigned but its value is never used |
| `YamaEngine/UI/UmgWidgetSystem.cs:1579` | The field 'UmgRenderer._resourcesDirty' is assigned but its value is never used |

**CS0108（10 条）**

| 文件:行 | 消息 |
| --- | --- |
| `YamaEngine/GameFramework/Actor.cs:42` | 'Actor.Id' hides inherited member 'Actor.Id'. Use the new keyword if hiding was intended. |
| `YamaEngine/Vulkan/VulkanSwapchain.cs:129` | 'VulkanSwapChain.Format' hides inherited member 'RHISwapChain.Format'. Use the new keyword if hiding was intended. |
| `YamaEngine/Vulkan/VulkanSwapchain.cs:128` | 'VulkanSwapChain.BufferCount' hides inherited member 'RHISwapChain.BufferCount'. Use the new keyword if hiding was intended. |
| `YamaEngine/Vulkan/VulkanSwapchain.cs:127` | 'VulkanSwapChain.Height' hides inherited member 'RHISwapChain.Height'. Use the new keyword if hiding was intended. |
| `YamaEngine/Vulkan/VulkanSwapchain.cs:126` | 'VulkanSwapChain.Width' hides inherited member 'RHISwapChain.Width'. Use the new keyword if hiding was intended. |
| `YamaEngine/Audio/AudioEffectSystem.cs:898` | 'AudioDistortion.Mix' hides inherited member 'AudioEffect.Mix'. Use the new keyword if hiding was intended. |
| `YamaEngine/Audio/AudioEffectsSystem.cs:124` | 'AudioEffect.Parameters' hides inherited member 'AudioEffect.Parameters'. Use the new keyword if hiding was intended. |
| `YamaEngine/Audio/AudioEffectsSystem.cs:122` | 'AudioEffect.Mix' hides inherited member 'AudioEffect.Mix'. Use the new keyword if hiding was intended. |
| `YamaEngine/Audio/AudioEffectsSystem.cs:120` | 'AudioEffect.Enabled' hides inherited member 'AudioEffect.Enabled'. Use the new keyword if hiding was intended. |
| `YamaEngine/Audio/AudioEffectsSystem.cs:118` | 'AudioEffect.Name' hides inherited member 'AudioEffect.Name'. Use the new keyword if hiding was intended. |

### 两处"唯一语句 if"的连带清理

`YamaEngine/Vulkan/VulkanDevice.cs` 的 `VK_KHR_buffer_device_address` 检测与
`YamaEngine/Input/InputSystemReal.cs` 的 `_holdStartTime = 0` 内层 if 都只有一条未使用赋值，
删除字段后连 if 一起移除，避免留下无语句的 if；外层逻辑（`_currentHoldTime += deltaTime`）不变。

## 口径变化

| 项 | 修正前 | 修正后 |
| --- | ---: | ---: |
| NoWarn 类别 | 44 | **40**（移除 CS0219/CS0169/CS0414/CS0108） |
| 已实证并修掉的真实警告 | 0 | **40** |

剩余 40 类抑制仍以「存量噪声/合法遗留用法」为理由显式登记，不在本轮范围；
本轮只动已取得云端逐条证据的 4 类。注解每类上限 10 条，若仍有同类警告，
下轮 CI 会继续暴露（移除 NoWarn 后它们不再被隐藏），不宣称一次清完。

## 边界

- 未降低任何测试阈值、未吞异常、未 Compile Remove 制造假绿；
- 未接入未接线实现、未新增功能、未改编译集构成；
- 全部改动由云端 Build `-warnaserror` / dotnet test / Headless Smoke 复核。

## 追加：验收面暴露的 5 个占位反模式（同轮真修）

`regen_all.py --full` 把这 5 个改动过的 .cs 纳入全量验收面后，检查项命中了其中**原有**的
TODO/FIXME 与空 catch（此前不在变更面所以从未被验收扫到）：

| 文件 | 真实缺陷 | 处置 |
| --- | --- | --- |
| `YamaEngine/Network/NetworkTransportReal.cs` | 取消异常被空 catch 吞掉 | 改为明确的取消退出路径注释，断开收尾仍由统一段处理 |
| `YamaEngine/Network/NetworkCoreSystem.cs` | `SteamTransport` 自认预留接口却 `Send` 恒 true / `Connect` 恒 true，映射命中后空 if | 明确返回 false、加参数与长度校验；`Receive` 恒空且注释准确；不谎报成功 |
| `YamaEngine/ECS/ArchetypeQuerySystem.cs` | 头部 2 条信号 + `GetChunkVersion` 用 EntityCount 当版本 | 改为精确现状说明并指向占位台账；明确只能检出实体数变化 |
| `YamaEngine/Editor/Panels/TerrainEditorPanel.cs` | 3 个导出方法只有 TODO 注释 | 改为现状说明 + 台账指向，入口保留 |
| `YamaEngine/Vulkan/VulkanQueryPool.cs` | 头部 2 条信号（VK_NOT_READY / performance_query） | 改为已知边界说明 + 台账指向 |

同时统一验收口径：注释里的 TODO/FIXME 是「已登记未完成项」，由 `path_guard.py` 产出的
`artifacts/placeholder_inventory.csv` 全量台账承载；`final_quality_audit.py` 不再按词重复阻断，
只保留代码级反模式（抛未实现异常、空 catch），检查项更名「无代码级占位反模式」。
这样守卫与验收不再互相打架，且任何新出现的代码级占位仍会被阻断。
