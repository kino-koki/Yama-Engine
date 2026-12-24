# API 参考 · Audio

> 源码目录 `Audio` 下 41 个 C# 文件、403 个类型声明、3012 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 41 |
| 类型声明 | 403 |
| 公开/受保护成员 | 3012 |
| 带 XML/行注释的类型 | 333 |
| 源码行数（含注释与空行） | 33108 |
| 涉及命名空间 | 4 |

---

## 本组命名空间

- `YamaEngine.Audio` — 315 个类型
- `YamaEngine.Audio.Middleware` — 48 个类型
- `YamaEngine.Audio.Effects` — 26 个类型
- `YamaEngine.Audio.MetaSounds` — 14 个类型

## 类型与成员

### 源文件 `YamaEngine/Audio/AdvancedAudioEngine.cs`

该文件 2771 行；下列 28 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Threading`, `YamaEngine.ECS`

#### `YamaEngine.Audio.HRTFData`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / HRTF（Head-Related Transfer Function，头相关传输函数）数据。 / 用于实现 3D 双耳渲染：根据声源相对于听者的方位角和仰角，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AzimuthCount = 72` | 59 | summary>方位角数量（通常 72 = 每 5 度一个采样）。</summary> |
| `int ElevationCount = 14` | 61 | summary>仰角数量（通常 14，从 -45 到 +90 度）。</summary> |
| `int IRLength = 128` | 63 | summary>脉冲响应长度（采样数，通常 128）。</summary> |
| `float[,,] LeftIR` | 65 | summary>左耳脉冲响应表 [方位角索引, 仰角索引, 采样]。</summary> |
| `float[,,] RightIR` | 67 | summary>右耳脉冲响应表 [方位角索引, 仰角索引, 采样]。</summary> |
| `int SampleRate = 48000` | 69 | summary>采样率。</summary> |
| `bool IsInitialized` | 71 | summary>是否已初始化。</summary> |
| `HRTFData(int azimuth, int elevation, float[] leftIR, float[] rightIR, int sampleRate)` | 77 | summary> |
| `void Initialize()` | 94 | summary> |
| `(float[] leftIR, float[] rightIR) GetIR(float azimuthDeg, float elevationDeg)` | 138 | summary> |
| `void Reset()` | 159 | summary>重置 HRTF 数据。</summary> |

#### `YamaEngine.Audio.DSPNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:174`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / DSP 效果器基类。所有音频效果器都继承自此基类， / 实现 Process（逐采样）和 ProcessBuffer（批量）方法。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 177 | summary>效果器名称。</summary> |
| `bool IsEnabled = true` | 179 | summary>是否启用。</summary> |
| `float WetMix = 1f` | 181 | summary>干湿混合比例 [0, 1]（0=全干声，1=全效果声）。</summary> |
| `int SampleRate = 48000` | 183 | summary>采样率。</summary> |
| `virtual void SetSampleRate(int sampleRate)` | 186 | summary>设置采样率。</summary> |
| `abstract float Process(float input)` | 189 | summary>处理单个采样。输入一个采样值，返回处理后的值。</summary> |
| `virtual void ProcessBuffer(float[] buffer, int channels)` | 195 | summary> |
| `virtual void Reset()` | 203 | summary>重置效果器内部状态（清除延迟线、缓冲等）。</summary> |

#### `YamaEngine.Audio.ReverbEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:213`
- 继承/泛型尾缀：`: DSPNode`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 混响效果器。Schroeder 混响结构：8 并联梳状滤波器 + 4 串联全通滤波器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float RoomSize = 0.5f` | 216 | summary>房间大小 [0, 1]。</summary> |
| `float Damping = 0.5f` | 218 | summary>阻尼 [0, 1]（高频衰减程度）。</summary> |
| `float DecayTime = 2f` | 220 | summary>混响衰减时间（秒）。</summary> |
| `float PreDelayMs = 20f` | 222 | summary>预延迟（毫秒）。</summary> |
| `ReverbEffect()` | 236 |  |
| `override void SetSampleRate(int sampleRate)` | 255 |  |
| `override float Process(float input)` | 276 |  |
| `override void Reset()` | 310 |  |

#### `YamaEngine.Audio.EqualizerEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:324`
- 继承/泛型尾缀：`: DSPNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 均衡器效果器。多频段参数均衡，使用双二阶（Biquad）滤波器实现各频段。 / /summary>

#### `YamaEngine.Audio.EQBand`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:326`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Frequency` | 328 |  |
| `float Gain = 0f` | 329 |  |
| `float Q = 1f` | 330 |  |
| `EQFilterType Type` | 331 |  |
| `float A0, A1, A2, B1, B2` | 333 |  |
| `float Z1, Z2` | 334 |  |

#### `YamaEngine.Audio.EQFilterType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:337`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<EQBand> Bands = new()` | 340 | summary>频段列表。</summary> |
| `EqualizerEffect()` | 342 |  |
| `void UpdateBandCoefficients(int index)` | 351 | summary>更新指定频段的 Biquad 系数。</summary> |
| `void UpdateAllBands()` | 420 | summary>更新所有频段的 Biquad 系数。</summary> |
| `override float Process(float input)` | 426 |  |
| `override void Reset()` | 441 |  |

#### `YamaEngine.Audio.CompressorEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:450`
- 继承/泛型尾缀：`: DSPNode`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 动态压缩器。基于 RMS 包络检测的动态范围压缩。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Threshold = -20f` | 453 | summary>阈值（dB）。</summary> |
| `float Ratio = 4f` | 455 | summary>压缩比 [1, 20]。</summary> |
| `float Attack = 0.01f` | 457 | summary>启动时间（秒）。</summary> |
| `float Release = 0.1f` | 459 | summary>释放时间（秒）。</summary> |
| `float MakeupGain = 0f` | 461 | summary>补偿增益（dB）。</summary> |
| `float KneeWidth = 6f` | 463 | summary>软拐点半径（dB），0 = 硬拐点。</summary> |
| `CompressorEffect()` | 468 |  |
| `override float Process(float input)` | 470 |  |
| `override void Reset()` | 503 |  |

#### `YamaEngine.Audio.DelayEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:513`
- 继承/泛型尾缀：`: DSPNode`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 延迟效果器。带反馈的简单延迟线。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DelayTime = 0.3f` | 516 | summary>延迟时间（秒）。</summary> |
| `float Feedback = 0.4f` | 518 | summary>反馈量 [0, 0.95]。</summary> |
| `float LpCutoff = 3000f` | 520 | summary>低通截止频率（Hz），用于反馈路径音色控制。</summary> |
| `DelayEffect()` | 527 |  |
| `override float Process(float input)` | 542 |  |
| `override void Reset()` | 559 |  |

#### `YamaEngine.Audio.ChorusEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:570`
- 继承/泛型尾缀：`: DSPNode`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 合唱效果器。使用多个略去调的延迟线产生合唱/镶边效果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Rate = 1.5f` | 573 | summary>调制速率（Hz）。</summary> |
| `float Depth = 5f` | 575 | summary>调制深度（采样数偏移量）。</summary> |
| `float Feedback = 0.3f` | 577 | summary>反馈量 [0, 0.9]。</summary> |
| `int Voices = 3` | 579 | summary>声音数量（并行延迟线）。</summary> |
| `ChorusEffect()` | 586 |  |
| `override float Process(float input)` | 608 |  |
| `override void Reset()` | 633 |  |

#### `YamaEngine.Audio.DSPChain`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:652`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / DSP 效果链。有序节点列表，串联处理音频缓冲。 / 支持动态添加/移除效果器节点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<DSPNode> Nodes = new()` | 655 | summary>效果器节点列表。</summary> |
| `bool Bypassed` | 657 | summary>是否启用旁路（旁路时所有效果器都不处理）。</summary> |
| `void AddNode(DSPNode node)` | 660 | summary>添加效果器节点。</summary> |
| `bool RemoveNode(DSPNode node)` | 663 | summary>移除效果器节点。</summary> |
| `void InsertNode(int index, DSPNode node)` | 666 | summary>插入效果器到指定位置。</summary> |
| `void Clear()` | 669 | summary>清空所有节点。</summary> |
| `void SetSampleRate(int sampleRate)` | 672 | summary>设置所有节点的采样率。</summary> |
| `void Reset()` | 679 | summary>重置所有节点。</summary> |
| `void ProcessBuffer(float[] buffer, int channels)` | 686 | summary>处理缓冲（串联所有节点）。</summary> |

#### `YamaEngine.Audio.AdvancedAudioBus`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:701`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 高级音频总线。支持音量/静音/独奏/声像/DSP 效果链/多输出路由。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 704 | summary>总线名称。</summary> |
| `Guid Id = Guid.NewGuid()` | 706 | summary>总线 ID。</summary> |
| `float Volume = 1f` | 708 | summary>音量 [0, 2]。</summary> |
| `bool Muted` | 710 | summary>是否静音。</summary> |
| `bool Solo` | 712 | summary>是否独奏。</summary> |
| `float Pan` | 714 | summary>声像 [-1, 1]（仅对 2D 音频有效）。</summary> |
| `readonly DSPChain EffectChain = new()` | 716 | summary>DSP 效果链。</summary> |
| `readonly List<Guid> OutputBuses = new()` | 718 | summary>路由目标总线 ID 列表。</summary> |
| `readonly List<Guid> ChildBuses = new()` | 720 | summary>子总线 ID 列表（树形路由用）。</summary> |
| `float PeakLevel` | 722 | summary>当前峰值电平。</summary> |
| `int ActiveInstanceCount` | 725 | summary>当前 RMS 电平。</summary> |
| `string BusType = "SubMix"` | 727 | summary>总线类型标签。</summary> |
| `float RMSLevel` | 731 |  |
| `AdvancedAudioBus(string name, string busType = "SubMix")` | 733 |  |
| `void ProcessBuffer(float[] buffer, int channels)` | 740 | summary>处理总线上的音频数据：音量 + 声像 + 效果链 + 电平表。</summary> |
| `void AddAuxSend(Guid targetBusId, float sendAmount)` | 785 | summary>添加 Aux 发送到目标总线（带发送量）。</summary> |
| `bool RemoveAuxSend(Guid targetBusId)` | 792 | summary>移除 Aux 发送。</summary> |

#### `YamaEngine.Audio.AudioBusGraph`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:803`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音频总线图。管理所有总线之间的树形路由关系。 / MasterBus -> SubMixBus -> AuxBus，按拓扑序处理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Dictionary<Guid, AdvancedAudioBus> Buses = new()` | 806 | summary>所有总线字典。</summary> |
| `AdvancedAudioBus MasterBus` | 808 | summary>主输出总线。</summary> |
| `AudioBusGraph()` | 810 |  |
| `AdvancedAudioBus CreateBus(string name, string busType = "SubMix")` | 816 | summary>创建并注册总线。</summary> |
| `AdvancedAudioBus CreateChildBus(string name, Guid parentId, string busType = "SubMix")` | 824 | summary>创建子总线并连接到父总线（树形路由）。</summary> |
| `AdvancedAudioBus CreateAuxBus(string name, Guid targetId)` | 836 | summary>创建 Aux 发送总线（发送到目标总线）。</summary> |
| `void Connect(Guid fromId, Guid toId)` | 844 | summary>连接总线输出（任意两点路由）。</summary> |
| `void Disconnect(Guid fromId, Guid toId)` | 852 | summary>断开总线连接。</summary> |
| `bool RemoveBus(Guid busId)` | 859 | summary>移除总线。</summary> |
| `void ProcessGraph(float[] outputBuffer, int channels)` | 901 | summary> |
| `void SetSampleRate(int sampleRate)` | 966 | summary>设置所有总线采样率。</summary> |
| `void Reset()` | 973 | summary>重置所有总线效果链。</summary> |

#### `YamaEngine.Audio.SoundClassEntry`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:996`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 声音类（Sound Class）。层级化音量/音调/暂停控制。 / 支持 Master / SFX / Music / UI / Voice / Ambient 六大类。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 999 | summary>类名。</summary> |
| `float Volume = 1f` | 1001 | summary>音量 [0, 2]。</summary> |
| `float Pitch = 1f` | 1003 | summary>音调倍率。</summary> |
| `bool Paused` | 1005 | summary>是否暂停（暂停时该类所有实例静音）。</summary> |
| `bool Muted` | 1007 | summary>是否静音。</summary> |
| `SoundClassEntry Parent` | 1009 | summary>父类引用（null 表示根类）。</summary> |
| `List<SoundClassEntry> Children` | 1011 | summary>子类列表（层级管理中填充）。</summary> |
| `int MaxConcurrency = 0` | 1013 | summary>最大并发数（0 = 无限制）。</summary> |
| `int DefaultPriority = 100` | 1015 | summary>优先级（用于并发裁剪，数值越大越重要）。</summary> |
| `float GetEffectiveVolume()` | 1018 | summary>获取有效音量（沿父链累乘）。</summary> |
| `float GetEffectivePitch()` | 1033 | summary>获取有效音调（沿父链累乘）。</summary> |
| `bool GetEffectivePaused()` | 1046 | summary>获取有效暂停状态（任一祖先暂停则暂停）。</summary> |

#### `YamaEngine.Audio.SoundClassManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:1062`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 声音类管理器。管理 Master/SFX/Music/UI/Voice/Ambient 六大类的层级树。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Dictionary<string, SoundClassEntry> Classes = new()` | 1065 | summary>所有声音类。</summary> |
| `SoundClassEntry MasterClass` | 1068 | summary>根 Master 类。</summary> |
| `SoundClassEntry SFXClass` | 1071 | summary>预定义类快捷引用。</summary> |
| `SoundClassEntry MusicClass` | 1072 |  |
| `SoundClassEntry UIClass` | 1073 |  |
| `SoundClassEntry VoiceClass` | 1074 |  |
| `SoundClassEntry AmbientClass` | 1075 |  |
| `SoundClassManager()` | 1077 |  |
| `SoundClassEntry CreateClass(string name, SoundClassEntry parent)` | 1099 | summary>创建声音类。</summary> |
| `SoundClassEntry GetClass(string name)` | 1109 | summary>按名称获取声音类。</summary> |
| `SoundClassEntry GetClassByAudioType(AudioType type)` | 1115 | summary>将 AudioType 映射到 SoundClass。</summary> |

#### `YamaEngine.Audio.AdvancedAudioMixer`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:1137`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 多声道混音器。将多个音频实例的信号混入输出缓冲， / 支持 3D 空间化、距离衰减、声像、并发限制。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Channels = 2` | 1140 | summary>声道数。</summary> |
| `int SampleRate = 48000` | 1142 | summary>采样率。</summary> |
| `void MixInstance(float[] output, AdvancedAudioInstance instance, float spatialGain, float pan)` | 1151 | summary> |
| `void SoftClamp(float[] buffer)` | 1187 | summary>限制缓冲范围到 [-1, 1]（软限幅）。</summary> |

#### `YamaEngine.Audio.AudioOcclusionCalculator`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:1203`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音频遮挡计算器。通过射线检测判断声源是否被几何体遮挡。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxAttenuation = 30f` | 1206 | summary>最大遮挡衰减量（dB）。</summary> |
| `float AttenuationPerHit = 6f` | 1208 | summary>每次射线命中的衰减量（dB）。</summary> |
| `Func<Vector3, Vector3, int>? RaycastCallback` | 1210 | summary>射线检测回调（由物理系统提供）。</summary> |
| `float CalculateOcclusion(Vector3 sourcePos, Vector3 listenerPos)` | 1213 | summary>计算从声源到听者的遮挡衰减量。</summary> |
| `static float DbToLinear(float db)` | 1222 | summary>将 dB 衰减量转换为线性增益系数。</summary> |
| `static float LinearToDb(float linear)` | 1225 | summary>将线性增益转换为 dB。</summary> |

#### `YamaEngine.Audio.AudioReflectionSimulator`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:1231`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音频反射模拟器。简化的一次反射模型。 / /summary>

#### `YamaEngine.Audio.ReflectionSurface`

- 类别：`public struct`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:1233`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 1235 |  |
| `Vector3 Normal` | 1236 |  |
| `float Size` | 1237 |  |
| `float Absorption; // 0=全反射, 1=全吸收` | 1238 |  |
| `void AddSurface(Vector3 position, Vector3 normal, float size, float absorption = 0.3f)` | 1244 |  |
| `void ClearSurfaces()` | 1255 |  |
| `List<(Vector3 hitPoint, float delay, float gain)> CalculateReflections(` | 1258 | summary>计算声源到听者的反射路径。</summary> |

#### `YamaEngine.Audio.StreamingAudioSource`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:1286`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 流式音频源。用于长音频文件（背景音乐、过场动画语音等）。 / 使用环形缓冲区实现按需解码。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FilePath` | 1288 |  |
| `float Duration` | 1289 |  |
| `int SampleRate = 48000` | 1290 |  |
| `int Channels = 2` | 1291 |  |
| `bool IsLooping` | 1292 |  |
| `float PlaybackTime` | 1293 |  |
| `bool IsLoaded` | 1301 |  |
| `StreamingAudioSource(string filePath, float duration)` | 1303 |  |
| `void Load()` | 1312 | summary>加载音频数据（占位：实际实现应解码文件）。</summary> |
| `int Read(float[] output, int count)` | 1318 | summary>读取下一帧数据。</summary> |
| `int Write(float[] input, int count)` | 1332 | summary>写入解码数据到环形缓冲。</summary> |
| `void Reset()` | 1345 | summary>重置播放位置。</summary> |

#### `YamaEngine.Audio.AudioCrossfader`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:1360`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音频交叉淡变器。支持线性、等功率、Smoothstep 三种曲线。 / /summary>

#### `YamaEngine.Audio.FadeCurve`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:1362`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Duration = 2f` | 1364 |  |
| `FadeCurve Curve = FadeCurve.EqualPower` | 1365 |  |
| `bool IsActive` | 1366 |  |
| `float Progress` | 1367 |  |
| `void Start(float duration, FadeCurve curve)` | 1369 |  |
| `void Update(float dt)` | 1377 |  |
| `float GetFadeInGain()` | 1389 | summary>获取当前淡入增益。</summary> |
| `float GetFadeOutGain()` | 1401 | summary>获取当前淡出增益。</summary> |
| `void Reset()` | 1412 |  |

#### `YamaEngine.Audio.AudioBackendType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:1424`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频后端类型。</summary>

#### `YamaEngine.Audio.IAudioBackendAdvanced`

- 类别：`public interface`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:1437`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频后端接口（高级）。</summary>

#### `YamaEngine.Audio.DummyAudioBackend`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:1449`
- 继承/泛型尾缀：`: IAudioBackendAdvanced`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>Dummy 音频后端（无音频设备环境占位）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioBackendType BackendType` | 1451 |  |
| `bool IsInitialized` | 1452 |  |
| `bool Initialize(int sampleRate, int channels, int bufferSize)` | 1454 |  |
| `void Start()` | 1460 |  |
| `void Stop()` | 1461 |  |
| `void Shutdown()` | 1462 |  |
| `void SubmitBuffer(float[] buffer)` | 1463 |  |

#### `YamaEngine.Audio.AdvancedAudioSourceComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:1471`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>ECS 组件：高级音频源（绑定到实体上）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AdvancedAudioSourceComponent()` | 1473 |  |
| `Guid ClipId` | 1475 | summary>音频剪辑 ID。</summary> |
| `float Volume = 1f` | 1477 | summary>音量。</summary> |
| `float Pitch = 1f` | 1479 | summary>音调。</summary> |
| `bool Loop` | 1481 | summary>是否循环。</summary> |
| `bool AutoPlay` | 1483 | summary>是否自动播放。</summary> |
| `float MinDistance = 1f` | 1485 | summary>最小距离。</summary> |
| `float MaxDistance = 500f` | 1487 | summary>最大距离。</summary> |
| `bool Spatialize = true` | 1489 | summary>是否启用空间化。</summary> |
| `Guid InstanceId` | 1491 | summary>关联的实例 ID（播放后由引擎回填）。</summary> |
| `string SoundClassName = "SFX"` | 1493 | summary>声音类名称。</summary> |
| `int Priority = 100` | 1495 | summary>优先级。</summary> |

#### `YamaEngine.Audio.AdvancedAudioEngine`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:1515`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：76
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 高级音频引擎。yama引擎音频子系统的核心管理器。 / 职责：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1518 |  |
| `int SampleRate = 48000` | 1522 | summary>采样率。</summary> |
| `int Channels = 2` | 1524 | summary>声道数。</summary> |
| `int OutputBufferSize = 2048` | 1526 | summary>输出缓冲大小。</summary> |
| `int MaxInstances = 256` | 1528 | summary>最大同时播放实例数。</summary> |
| `IAudioBackendAdvanced? Backend` | 1531 | summary>当前音频后端 (只读; 供编辑器/诊断检查)。</summary> |
| `bool IsBackendInitialized` | 1534 | summary>当前后端是否已初始化。</summary> |
| `HRTFData HRTF = new(0, 0, Array.Empty<float>(), Array.Empty<float>(), 48000)` | 1538 | summary>HRTF 双耳渲染数据。</summary> |
| `AudioBusGraph BusGraph` | 1540 | summary>音频总线图（树形路由）。</summary> |
| `SoundClassManager SoundClasses` | 1542 | summary>声音类管理器。</summary> |
| `AudioBufferPool BufferPool` | 1544 | summary>缓冲池。</summary> |
| `AdvancedAudioMixer Mixer` | 1546 | summary>混音器。</summary> |
| `AudioOcclusionCalculator Occlusion` | 1548 | summary>遮挡计算器。</summary> |
| `AudioReflectionSimulator Reflections` | 1550 | summary>反射模拟器。</summary> |
| `AudioCrossfader Crossfader` | 1552 | summary>交叉淡变器。</summary> |
| `AdvancedAudioBus? SFXBus` | 1589 |  |
| `AdvancedAudioBus? MusicBus` | 1590 |  |
| `AdvancedAudioBus? VoiceBus` | 1591 |  |
| `AdvancedAudioBus? AmbientBus` | 1592 |  |
| `AdvancedAudioBus? UIBus` | 1593 |  |
| `int ActiveInstanceCount` | 1596 |  |
| `int ClipCount` | 1597 |  |
| `int StreamingSourceCount` | 1598 |  |
| `int BusCount` | 1599 |  |
| `float MasterPeakLevel` | 1600 |  |
| `event Action<AdvancedAudioInstance>? OnPlay` | 1603 |  |
| `event Action<AdvancedAudioInstance>? OnStop` | 1604 |  |
| `event Action<string>? OnLogMessage` | 1605 |  |
| `AdvancedAudioEngine()` | 1611 |  |
| `void Initialize(YamaEngine.Core.AudioConfig config)` | 1627 | summary> |
| `bool InitializeBackend(AudioBackendType backendType = AudioBackendType.WASAPI)` | 1705 |  |
| `void BindECS(EntityComponentSystem ecs)` | 1815 | summary>绑定 ECS 系统。</summary> |
| `void SetOcclusionRaycastCallback(Func<Vector3, Vector3, int> callback)` | 1822 | summary>设置遮挡射线检测回调。</summary> |
| `AudioClip RegisterClip(string name, string path, float duration, AudioType type = AudioType.SFX)` | 1831 |  |
| `AudioClip? GetClip(Guid id)` | 1839 |  |
| `AudioClip? GetClipByName(string name)` | 1840 |  |
| `SpatialAudioParams CalculateSpatialParams(` | 1850 | summary> |
| `AdvancedAudioInstance? Play3D(AudioClip clip, Vector3 position, float volume = 1f,` | 1901 | summary>播放 3D 音频。</summary> |
| `AdvancedAudioInstance? Play2D(AudioClip clip, float volume = 1f, float pitch = 1f,` | 1948 | summary>播放 2D 音频（UI 音效等）。</summary> |
| `AdvancedAudioInstance? PlayWithFadeIn(AudioClip clip, Vector3 position,` | 1988 | summary>播放带淡入的音频。</summary> |
| `void Stop(Guid instanceId, float fadeOut = 0f)` | 2003 | summary>停止实例（可选淡出）。</summary> |
| `void Pause(Guid instanceId)` | 2021 | summary>暂停实例。</summary> |
| `void Resume(Guid instanceId)` | 2031 | summary>恢复暂停的实例。</summary> |
| `void StopAll()` | 2038 | summary>停止所有实例。</summary> |
| `void StopAllByClass(string soundClassName)` | 2049 | summary>按声音类停止所有实例。</summary> |
| `void PauseAll()` | 2059 | summary>暂停所有实例。</summary> |
| `void PauseAllByClass(string soundClassName)` | 2067 | summary>暂停指定声音类。</summary> |
| `void ResumeAll()` | 2082 | summary>恢复所有实例。</summary> |
| `void ResumeAllByClass(string soundClassName)` | 2090 | summary>恢复指定声音类。</summary> |
| `void UpdateInstancePosition(Guid instanceId, Vector3 position)` | 2105 | summary>更新实例位置。</summary> |
| `void UpdateInstanceVelocity(Guid instanceId, Vector3 velocity)` | 2112 | summary>更新实例速度（用于多普勒计算）。</summary> |
| `void SetInstanceVolume(Guid instanceId, float volume)` | 2119 | summary>设置实例音量。</summary> |
| `void SetInstancePitch(Guid instanceId, float pitch)` | 2126 | summary>设置实例音调。</summary> |
| `AdvancedAudioInstance? GetInstance(Guid id)` | 2133 | summary>获取实例。</summary> |
| `void SetMasterVolume(float volume)` | 2194 |  |
| `void SetBusVolume(AdvancedAudioBus bus, float volume)` | 2200 |  |
| `void SetBusMuted(AdvancedAudioBus bus, bool muted)` | 2203 |  |
| `void SetBusSolo(AdvancedAudioBus bus, bool solo)` | 2204 |  |
| `AdvancedAudioBus? GetBusForSoundClass(string soundClassName)` | 2206 |  |
| `void SetSoundClassVolume(string soundClassName, float volume)` | 2224 | summary>设置声音类音量。</summary> |
| `void SetSoundClassMuted(string soundClassName, bool muted)` | 2231 | summary>设置声音类静音。</summary> |
| `void SetSoundClassPaused(string soundClassName, bool paused)` | 2237 | summary>设置声音类暂停。</summary> |
| `float GetSoundClassEffectiveVolume(string soundClassName)` | 2248 | summary>获取声音类有效音量。</summary> |
| `StreamingAudioSource CreateStreamingSource(string filePath, float duration)` | 2257 |  |
| `void RemoveStreamingSource(Guid id)` | 2264 |  |
| `void SetListener(Vector3 position, Quaternion rotation)` | 2270 |  |
| `void SetListenerVelocity(Vector3 velocity)` | 2276 |  |
| `AudioListener GetListener()` | 2281 |  |
| `void StartMusicCrossfade(float duration = 2f,` | 2287 |  |
| `void AddReflectionSurface(Vector3 position, Vector3 normal, float size,` | 2298 |  |
| `void Update(float dt, EntityComponentSystem ecs)` | 2309 | summary>ECS 系统更新接口。</summary> |
| `void Update(float dt)` | 2323 | summary> |
| `void PlayOneShot(AudioSampleClip clip, Vector3 position, float volume = 1.0f)` | 2519 | summary> |
| `void Dispose()` | 2663 | summary>释放音频引擎资源。</summary> |
| `void Shutdown()` | 2692 | summary>关闭音频引擎。</summary> |
| `string GetStatsString()` | 2707 | summary>获取统计信息。</summary> |

#### `YamaEngine.Audio.SpatialAudioParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:2728`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>空间音频参数（3D 计算结果）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Distance` | 2730 |  |
| `float DistanceGain` | 2731 |  |
| `float Azimuth` | 2732 |  |
| `float Elevation` | 2733 |  |
| `float OcclusionGain` | 2734 |  |
| `float TotalGain` | 2735 |  |

#### `YamaEngine.Audio.AdvancedAudioInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AdvancedAudioEngine.cs:2739`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：29
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>高级音频实例。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id = Guid.NewGuid()` | 2741 |  |
| `AudioClip? Clip` | 2742 |  |
| `Vector3 Position` | 2743 |  |
| `Vector3 Velocity` | 2744 |  |
| `float Volume = 1f` | 2745 |  |
| `float Pitch = 1f` | 2746 |  |
| `float PlaybackTime` | 2747 |  |
| `AudioState State` | 2748 |  |
| `bool Is3D` | 2749 |  |
| `bool Loop` | 2750 |  |
| `float MinDistance = 1f` | 2751 |  |
| `float MaxDistance = 500f` | 2752 |  |
| `float RolloffFactor = 1f` | 2753 |  |
| `AdvancedAudioBus? Bus` | 2754 |  |
| `float FadeDuration` | 2755 |  |
| `float FadeTarget` | 2756 |  |
| `bool EnableOcclusion = true` | 2757 |  |
| `bool EnableReflections` | 2758 |  |
| `float SpatialGain = 1f` | 2759 |  |
| `float SpatialAzimuth` | 2760 |  |
| `float SpatialElevation` | 2761 |  |
| `float SpatialDistance` | 2762 |  |
| `float SpatialPan` | 2763 |  |
| `int ReflectionCount` | 2764 |  |
| `string SoundClassName = "SFX"` | 2765 |  |
| `int Priority = 100` | 2766 |  |
| `DateTime StartTime = DateTime.Now` | 2767 |  |
| `float EffectiveClassVolume = 1f` | 2768 |  |
| `float EffectiveClassPitch = 1f` | 2769 |  |

### 源文件 `YamaEngine/Audio/Audio3DSpatialSystem.cs`

该文件 514 行；下列 9 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Audio.Middleware.MWAudioListener`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/Audio3DSpatialSystem.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / yama引擎3D音频听者。描述接收声音的"耳朵"。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 33 | summary>听者位置</summary> |
| `Vector3 Forward` | 35 | summary>听者朝向（前方）</summary> |
| `Vector3 Up` | 37 | summary>听者上方向</summary> |
| `Vector3 Velocity` | 39 | summary>听者速度</summary> |
| `float SpatialFactor` | 41 | summary>3D空间化因子（0=完全2D，1=完全3D）</summary> |
| `bool IsActive` | 43 | summary>是否启用</summary> |
| `int EntityId` | 45 | summary>关联的实体ID</summary> |
| `float Weight` | 47 | summary>听者权重（多听者混合时使用）</summary> |
| `Vector3 Right` | 50 | summary>计算右方向</summary> |
| `float GetAzimuth(Vector3 sourcePosition)` | 53 | summary>计算声源相对于听者的方位角（度数）</summary> |
| `float GetElevation(Vector3 sourcePosition)` | 66 | summary>计算声源相对于听者的仰角（度数）</summary> |

#### `YamaEngine.Audio.Middleware.MWSourceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/Audio3DSpatialSystem.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 声源类型（点声源/线声源/面声源/体积声源）。 / /summary>

#### `YamaEngine.Audio.Middleware.MWAudio3DSource`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/Audio3DSpatialSystem.cs:102`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / yama引擎3D音频声源。描述一个空间中的声音发射器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 105 | summary>声源位置</summary> |
| `Vector3 Velocity` | 107 | summary>声源速度</summary> |
| `Vector3 Direction` | 109 | summary>声源朝向（用于方向性声源）</summary> |
| `float MinDistance` | 112 | summary>最小距离（不衰减距离）</summary> |
| `float MaxDistance` | 114 | summary>最大距离（静音距离）</summary> |
| `MWSourceType SourceType` | 117 | summary>声源类型</summary> |
| `float InnerConeAngle` | 120 | summary>内锥角（度数）</summary> |
| `float OuterConeAngle` | 122 | summary>外锥角（度数）</summary> |
| `float OuterConeVolume` | 124 | summary>外锥角外音量系数</summary> |
| `RolloffModel Rolloff` | 127 | summary>距离衰减模型</summary> |
| `List<(float Distance, float Volume)> RolloffCurve` | 129 | summary>自定义衰减曲线控制点</summary> |
| `float DopplerFactor` | 132 | summary>多普勒系数</summary> |
| `float Directionality` | 135 | summary>方向性因子 (0=全向, 1=完全定向)</summary> |
| `bool EnableOcclusion` | 138 | summary>是否启用遮挡</summary> |
| `float OcclusionFactor` | 140 | summary>当前遮挡系数 (0=无遮挡, 1=完全遮挡)</summary> |
| `float TargetOcclusionFactor` | 142 | summary>目标遮挡系数（过渡中）</summary> |
| `bool EnableDiffraction` | 145 | summary>是否启用衍射</summary> |
| `float DiffractionFactor` | 147 | summary>衍射系数</summary> |
| `float Volume` | 150 | summary>声源音量</summary> |
| `Vector3 LineStart` | 154 | summary>线声源起点</summary> |
| `Vector3 LineEnd` | 156 | summary>线声源终点</summary> |
| `Vector3 AreaCenter` | 160 | summary>面声源中心</summary> |
| `float AreaWidth` | 162 | summary>面声源宽度</summary> |
| `float AreaDepth` | 164 | summary>面声源深度</summary> |
| `Vector3 VolumeCenter` | 168 | summary>体积声源中心</summary> |
| `Vector3 VolumeExtents` | 170 | summary>体积声源范围</summary> |
| `float CalculateEffectiveDistance(MWAudioListener listener)` | 173 | summary>计算有效距离（根据声源类型）</summary> |
| `float CalculateConeFactor(MWAudioListener listener)` | 186 | summary>计算锥角因子</summary> |

#### `YamaEngine.Audio.Middleware.MWOcclusionMaterial`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/Audio3DSpatialSystem.cs:240`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 遮挡材质类型。不同材质对不同频率声音的衰减系数不同。 / /summary>

#### `YamaEngine.Audio.Middleware.MWOcclusionResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/Audio3DSpatialSystem.cs:258`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 遮挡检测结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsOccluded` | 261 | summary>是否被遮挡</summary> |
| `float OcclusionFactor` | 263 | summary>遮挡系数 (0=无, 1=完全)</summary> |
| `MWOcclusionMaterial Material` | 265 | summary>遮挡材质</summary> |
| `bool HasDiffractionPath` | 267 | summary>衍射路径是否可用</summary> |
| `float DiffractionFactor` | 269 | summary>衍射系数</summary> |
| `float TransmissionFactor` | 271 | summary>穿透衰减系数</summary> |

#### `YamaEngine.Audio.Middleware.MWOcclusionMaterialFactors`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/Audio3DSpatialSystem.cs:277`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 材质衰减系数表。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static (float High, float Mid, float Low) GetFactors(MWOcclusionMaterial material)` | 280 | summary>获取材质的高频/中频/低频衰减系数</summary> |

#### `YamaEngine.Audio.Middleware.MWAudioOcclusion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/Audio3DSpatialSystem.cs:302`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 音频遮挡系统。使用射线检测判断声源与听者之间是否有遮挡物。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TransitionTime` | 305 | summary>遮挡过渡时间（秒）</summary> |
| `int RaycastFrequency` | 307 | summary>射线检测频率（每N帧检测一次）</summary> |
| `MWOcclusionResult PerformRaycast(` | 315 | summary>执行遮挡检测（由外部提供射线检测回调）</summary> |
| `bool ShouldPerformRaycast()` | 346 | summary>是否应该执行遮挡检测（按频率跳帧）</summary> |
| `static float SmoothOcclusion(float current, float target, float dt, float transitionTime)` | 358 | summary>平滑过渡遮挡系数</summary> |

#### `YamaEngine.Audio.Middleware.MWSpatialResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/Audio3DSpatialSystem.cs:372`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 空间音频处理结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FinalVolume` | 375 | summary>最终音量系数（距离衰减 * 锥角 * 遮挡 * 传播延迟）</summary> |
| `float DopplerPitch` | 377 | summary>多普勒音调偏移</summary> |
| `float PropagationDelay` | 379 | summary>传播延迟（秒）</summary> |
| `float LeftGain` | 381 | summary>左耳增益（用于立体声平移或 HRTF）</summary> |
| `float RightGain` | 383 | summary>右耳增益</summary> |
| `float Azimuth` | 385 | summary>方位角（度数）</summary> |
| `float Elevation` | 387 | summary>仰角（度数）</summary> |
| `float Distance` | 389 | summary>距离</summary> |

#### `YamaEngine.Audio.Middleware.MWAudio3DSpatializer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/Audio3DSpatialSystem.cs:396`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / yama引擎3D空间音频处理器。 / 集成距离衰减、多普勒、遮挡、传播延迟等全部空间化计算。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SpeedOfSound` | 399 | summary>声速（m/s）</summary> |
| `float DistanceFactor` | 401 | summary>距离因子</summary> |
| `bool EnablePropagationDelay` | 403 | summary>是否启用传播延迟</summary> |
| `bool EnableHRTF` | 405 | summary>是否启用 HRTF</summary> |
| `MWSpatialResult Process(MWAudio3DSource source, MWAudioListener listener, float dt)` | 410 | summary>处理一个3D声源的空间化</summary> |

### 源文件 `YamaEngine/Audio/AudioAnalyzerSystem.cs`

该文件 1722 行；下列 17 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`

#### `YamaEngine.Audio.WindowFunction`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 窗函数类型（对齐 UE5 Audio Analysis 的 FFT Window Type）。 / 执行 FFT 前对时域采样施加窗函数以减少频谱泄漏（spectral leakage）。

#### `YamaEngine.Audio.WindowFunctions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 窗函数应用工具（静态类）。 / 由于 C# 枚举不能承载静态方法，窗函数的“枚举”与“应用方法”分离为

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Apply(float[] data, WindowFunction type)` | 85 | summary> |
| `static float Coefficient(int i, int n, WindowFunction type)` | 129 | summary> |

#### `YamaEngine.Audio.PcmSampleUtils`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:163`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / PCM 采样工具：从 <see cref="AudioClip.Data"/>（16 位有符号小端交错 PCM）解码为 / 单声道 [-1,1] 浮点采样，并提供合成回退与按时间区间读取能力，供分析管线使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float[] ExtractMono(AudioClip clip)` | 168 | summary> |
| `static float[] DecodeMonoRange(AudioClip clip, int startFrame, int count)` | 195 | summary> |
| `static float[] SynthesizeRange(float startTime, float volume, int sampleRate, int count)` | 223 | summary> |

#### `YamaEngine.Audio.FrequencyBand`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:257`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 标准频带定义（对齐 UE5/Submission 频段划分与常见音频可视化频段）。 / Low 与 Bass/SubBass 在频率上有意重叠，分别用于“宽低频”与“细分低频”视图。

#### `YamaEngine.Audio.FrequencyBandInfo`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:278`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 频带频率范围映射工具（每个 <see cref="FrequencyBand"/> 对应 [MinHz, MaxHz]）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static (float MinHz, float MaxHz) GetRange(FrequencyBand band)` | 281 | summary>获取指定频带的下/上频率边界（Hz）。</summary> |

#### `YamaEngine.Audio.BandAnalyzer`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:302`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 频带分析器：将 FFT 幅度谱按频带聚合，输出各频带能量，并对各频带能量做时间平滑。 / 平滑采用单极低通：y = y_prev + α·(x - y_prev)，α = 1 - exp(-Δt/τ)，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TimeConstant = 0.12f` | 305 | summary>时间常数 τ（秒），越大越平滑、响应越慢。</summary> |
| `float DeltaTime` | 308 | summary>每帧 Δt（秒），由管线在调用 AnalyzeBands 前设置。</summary> |
| `Dictionary<FrequencyBand, float> AnalyzeBands(float[] spectrum, int sampleRate, int fftSize)` | 320 | summary> |
| `void Reset()` | 354 | summary>重置各频带平滑历史（如切换分析源时调用）。</summary> |

#### `YamaEngine.Audio.BeatDetector`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:374`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 节拍检测器：基于低频能量突变 + 局部峰值 + 节拍间隔一致性的节拍检测算法。 / 算法概要：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Sensitivity = 1.5f` | 377 | summary>灵敏度（阈值 = 局部均值 × Sensitivity），越大越不敏感。</summary> |
| `float MinBPM = 60f` | 380 | summary>最低 BPM（用于过滤过密节拍）。</summary> |
| `float MaxBPM = 180f` | 383 | summary>最高 BPM。</summary> |
| `int HistoryLength = 43` | 386 | summary>历史能量窗口长度（帧数）。</summary> |
| `float CutoffHz = 150f` | 389 | summary>低通截止频率（Hz），用于分离低频节拍成分。</summary> |
| `int SampleRate` | 392 | summary>采样率（由管线设置，默认 44100）。</summary> |
| `float BPM` | 395 | summary>当前估计 BPM。</summary> |
| `float Phase` | 398 | summary>节拍相位（0~1，0=恰逢一拍）。</summary> |
| `float Confidence` | 401 | summary>节拍置信度（0~1，间隔越一致越高）。</summary> |
| `bool Process(float[] samples, float dt)` | 417 | summary> |
| `void Reset()` | 490 | summary>重置检测器状态（切换分析源时调用）。</summary> |

#### `YamaEngine.Audio.OnsetDetector`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:536`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音符起始检测器（Onset Detection）：基于频谱通量（Spectral Flux）法。 / 算法：对相邻两帧幅度谱，仅累加正差分（能量增长）作为通量 flux；

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Threshold = 1.5f` | 539 | summary>自适应阈值倍数（阈值 = 局部通量均值 × Threshold）。</summary> |
| `int HistoryLength = 20` | 542 | summary>通量历史窗口长度（帧数）。</summary> |
| `float LastFlux` | 545 | summary>本帧频谱通量。</summary> |
| `bool IsOnset` | 548 | summary>本帧是否检测到 onset。</summary> |
| `float Process(float[] spectrum)` | 557 | summary> |
| `void Reset()` | 589 | summary>重置历史（切换分析源时调用）。</summary> |

#### `YamaEngine.Audio.PitchDetector`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:614`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音高检测器：提供自相关法与 YIN 算法（改进的差函数），并对结果做中位数滤波平滑。 / YIN 算法步骤：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinFrequency = 50f` | 617 | summary>可检测最低频率（Hz）。</summary> |
| `float MaxFrequency = 2000f` | 620 | summary>可检测最高频率（Hz）。</summary> |
| `float YinThreshold = 0.12f` | 623 | summary>YIN 绝对阈值（典型 0.1~0.15）。</summary> |
| `int MedianFilterSize = 5` | 626 | summary>中位数滤波窗口（奇数，0=不平滑）。</summary> |
| `float DetectPitch(float[] samples, int sampleRate)` | 634 | summary> |
| `void Reset()` | 752 | summary>重置历史。</summary> |

#### `YamaEngine.Audio.LoudnessAnalyzer`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:775`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 响度分析器（对齐 ITU-R BS.1770 K-weighted 响度，简化实现）。 / K 计权 = 两级滤波：Stage1 高架（~1.5kHz 提升）+ Stage2 高通/RLB（~38Hz 去除低频）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MomentaryLoudness` | 778 | summary>瞬时响度（LUFS，400ms）。</summary> |
| `float ShortTermLoudness` | 781 | summary>短期响度（LUFS，3s）。</summary> |
| `float IntegratedLoudness` | 784 | summary>积分响度（LUFS，带门限）。</summary> |
| `float TruePeak` | 787 | summary>真峰值（dBFS，4× 过采样）。</summary> |
| `int SampleRate` | 790 | summary>采样率（由管线设置）。</summary> |
| `LoudnessAnalyzer()` | 820 |  |
| `void Process(float[] samples, int sampleRate, float dt)` | 830 | summary> |
| `void Reset()` | 978 | summary>重置分析器（切换分析源时调用）。</summary> |
| `float Process(float x)` | 999 |  |
| `void Reset()` | 1007 |  |
| `void SetHighShelf(float freq, float sampleRate, float gainDb, float q)` | 1010 | summary>高架滤波器（RBJ cookbook）。</summary> |
| `void SetHighPass(float freq, float sampleRate, float q)` | 1025 | summary>高通滤波器（RBJ cookbook）。</summary> |

#### `YamaEngine.Audio.AudioFeatures`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:1049`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音频特征集：频谱质心、频谱滚降、频谱平坦度、零交叉率、RMS、峰值。 / 对齐 UE5 Synesthesia 的 Spectral Analysis 特征取向。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SpectralCentroid` | 1052 | summary>频谱质心（Hz）：幅度加权的平均频率，表征声音“亮度”。</summary> |
| `float SpectralRolloff` | 1055 | summary>频谱滚降（Hz）：累积能量达 85% 时的频率，表征频谱分布偏态。</summary> |
| `float SpectralFlatness` | 1058 | summary>频谱平坦度（0~1）：几何均值/算术均值，越接近 1 越似噪声。</summary> |
| `float ZeroCrossingRate` | 1061 | summary>零交叉率（比例）：信号过零次数/样本数，与清音/浊音相关。</summary> |
| `float RMS` | 1064 | summary>RMS（均方根，0~1）：时域能量度量。</summary> |
| `float Peak` | 1067 | summary>峰值（0~1）：时域最大绝对值。</summary> |
| `static AudioFeatures Extract(float[] samples, float[] spectrum, int sampleRate)` | 1075 | summary> |

#### `YamaEngine.Audio.AudioFingerprinter`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:1141`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音频指纹器（简化 Chromaprint 风格）。 / 流程：分帧（加窗 FFT）→ 映射到 12 色度（chroma）能量 → 与上一帧色度比较，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FftSize = 4096` | 1144 | summary>FFT 长度。</summary> |
| `int HopSize = 2048` | 1147 | summary>帧移（样本）。</summary> |
| `WindowType Window = WindowType.Hann` | 1150 | summary>窗函数。</summary> |
| `int[] ComputeFingerprint(float[] samples, int sampleRate)` | 1158 | summary> |

#### `YamaEngine.Audio.AudioAnalysisSnapshot`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:1214`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 分析快照：聚合某一帧的全部分析结果，供可视化与游戏逻辑读取。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Timestamp` | 1217 | summary>时间戳（秒，自管线启动累计）。</summary> |
| `float[] Spectrum = Array.Empty<float>()` | 1220 | summary>幅度谱（长度 fftSize/2）。</summary> |
| `float[] BinFrequencies = Array.Empty<float>()` | 1223 | summary>每个 bin 的中心频率（Hz，与 Spectrum 等长）。</summary> |
| `Dictionary<FrequencyBand, float> BandEnergies = new()` | 1226 | summary>各频带能量。</summary> |
| `bool BeatDetected` | 1229 | summary>本帧是否检测到节拍。</summary> |
| `float BPM` | 1232 | summary>当前 BPM 估计。</summary> |
| `float BeatPhase` | 1235 | summary>节拍相位（0~1）。</summary> |
| `float BeatConfidence` | 1238 | summary>节拍置信度（0~1）。</summary> |
| `bool OnsetDetected` | 1241 | summary>本帧是否检测到 onset。</summary> |
| `float SpectralFlux` | 1244 | summary>频谱通量。</summary> |
| `float Pitch` | 1247 | summary>检测到的音高（Hz，0=无声）。</summary> |
| `float MomentaryLoudness` | 1250 | summary>瞬时响度（LUFS）。</summary> |
| `float ShortTermLoudness` | 1253 | summary>短期响度（LUFS）。</summary> |
| `float IntegratedLoudness` | 1256 | summary>积分响度（LUFS）。</summary> |
| `float TruePeak` | 1259 | summary>真峰值（dBFS）。</summary> |
| `AudioFeatures Features = new()` | 1262 | summary>音频特征集。</summary> |

#### `YamaEngine.Audio.AudioAnalysisPipeline`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:1272`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 实时分析管线：挂接到一个 <see cref="AudioInstance"/> 或 <see cref="AudioBus"/>， / 每帧拉取最近 PCM（环形缓冲存储最近 N ms），执行 FFT→频带→节拍/音高/响度/特征，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FftSize = 1024` | 1275 | summary>FFT 长度（2 的幂）。</summary> |
| `WindowType Window = WindowType.Hann` | 1278 | summary>窗函数。</summary> |
| `int BufferMs = 300` | 1281 | summary>环形缓冲存储的最近时长（ms）。</summary> |
| `bool EnableBeat = true` | 1284 | summary>是否启用各子分析（可按需关闭以省 CPU）。</summary> |
| `bool EnableOnset = true` | 1285 |  |
| `bool EnablePitch = true` | 1286 |  |
| `bool EnableLoudness = true` | 1287 |  |
| `bool EnableFeatures = true` | 1288 |  |
| `SpectrumAnalyzer SpectrumAnalyzer` | 1291 |  |
| `BandAnalyzer BandAnalyzer` | 1292 |  |
| `BeatDetector BeatDetector` | 1293 |  |
| `OnsetDetector OnsetDetector` | 1294 |  |
| `PitchDetector PitchDetector` | 1295 |  |
| `LoudnessAnalyzer LoudnessAnalyzer` | 1296 |  |
| `AudioAnalysisSnapshot? LastSnapshot` | 1299 | summary>最近一次快照。</summary> |
| `void AttachToInstance(AudioInstance instance, AudioSystem system)` | 1319 | summary>挂接到播放实例（从该实例的 Clip 取 PCM）。</summary> |
| `void AttachToBus(AudioBus bus, AudioSystem system)` | 1331 | summary>挂接到音频总线（混合总线上所有实例的 PCM）。</summary> |
| `void Detach()` | 1341 | summary>停止挂接。</summary> |
| `void Update(float dt)` | 1362 | summary> |
| `AudioAnalysisSnapshot GetSnapshot()` | 1433 | summary>获取最近一次快照（若无则返回 null）。</summary> |

#### `YamaEngine.Audio.AudioAnalyzerComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:1553`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / ECS 组件：将一条 <see cref="AudioAnalysisPipeline"/> 绑定到实体，并记录最近快照。 / 必须为 struct : IComponent（ECS 要求 struct 约束）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioAnalysisPipeline Pipeline` | 1556 | summary>绑定的分析管线（由外部创建并 AttachToInstance/Bus 后赋值）。</summary> |
| `AudioAnalysisSnapshot? LatestSnapshot` | 1559 | summary>最近一次分析快照（由系统每帧回填）。</summary> |
| `bool Enabled` | 1562 | summary>是否启用本实体的分析（关闭则系统跳过）。</summary> |
| `Guid BoundInstanceId` | 1565 | summary>（可选）绑定的音频实例 ID，便于编辑器检视。</summary> |
| `AudioBus? BoundBus` | 1568 | summary>（可选）绑定的总线，便于编辑器检视。</summary> |

#### `YamaEngine.Audio.AudioAnalyzerSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:1575`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / ECS 系统：遍历所有持有 <see cref="AudioAnalyzerComponent"/> 的实体，驱动各管线 Update， / 并把最新快照回填到组件。实现 <see cref="ISystem"/>。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1578 | summary>系统名称。</summary> |
| `AudioSystem? AudioSystem` | 1584 | summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 1586 |  |

#### `YamaEngine.Audio.AudioAnalysisDebugger`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioAnalyzerSystem.cs:1637`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 分析调试器：返回当前频谱/频带数据供编辑器绘制频谱图，并提供快照格式化文本。 / 对齐 UE5 Audio Analyzer 的调试视图取向。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool ShowBandMarkers = true` | 1640 | summary>是否在频谱图上叠加频带分隔。</summary> |
| `float[]? GetSpectrum(AudioAnalysisSnapshot snapshot)` | 1643 | summary>获取快照的幅度谱（用于绘制频谱图）。</summary> |
| `float[]? GetFrequencies(AudioAnalysisSnapshot snapshot)` | 1649 | summary>获取快照的 bin 中心频率数组。</summary> |
| `Dictionary<FrequencyBand, float>? GetBands(AudioAnalysisSnapshot snapshot)` | 1655 | summary>获取快照的频带能量。</summary> |
| `float[] GetNormalizedSpectrum(AudioAnalysisSnapshot snapshot, int maxBins)` | 1663 | summary> |
| `string FormatSnapshot(AudioAnalysisSnapshot s)` | 1695 | summary>把快照格式化为单行调试文本（便于日志/屏显）。</summary> |
| `string FormatBands(AudioAnalysisSnapshot s)` | 1710 | summary>把频带能量格式化为文本（便于日志/屏显）。</summary> |

### 源文件 `YamaEngine/Audio/AudioBankSystem.cs`

该文件 656 行；下列 9 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.Assets.Importers`

#### `YamaEngine.Audio.AudioLoadType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioBankSystem.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频加载类型。</summary>

#### `YamaEngine.Audio.AudioBankLoadState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioBankSystem.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>资源库加载状态。</summary>

#### `YamaEngine.Audio.MemoryPoolType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioBankSystem.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>内存池类型。</summary>

#### `YamaEngine.Audio.EvictionPolicy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioBankSystem.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>淘汰策略。</summary>

#### `YamaEngine.Audio.SoundDefinition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioBankSystem.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>声音定义 (描述一个音频资源如何加载和播放)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 76 | summary>声音名称。</summary> |
| `string SoundId` | 79 | summary>声音 ID。</summary> |
| `string FilePath` | 82 | summary>音频文件路径。</summary> |
| `AudioLoadType LoadType` | 85 | summary>加载类型。</summary> |
| `AudioFormat Format` | 88 | summary>音频格式。</summary> |
| `int MemoryPoolId` | 91 | summary>内存池 ID (0 = 默认池)。</summary> |
| `int Priority` | 94 | summary>优先级 (用于虚拟化决策)。</summary> |
| `bool IsStreaming` | 97 | summary>是否流式。</summary> |
| `int TargetSampleRate` | 100 | summary>目标采样率。</summary> |
| `int TargetChannels` | 103 | summary>目标声道数。</summary> |
| `long EstimatedMemoryBytes` | 106 | summary>预估内存大小 (字节)。</summary> |
| `AudioBuffer? DecodedBuffer` | 109 | summary>解码后的 PCM 缓冲 (Memory/Decode 类型)。</summary> |
| `bool IsLoaded` | 112 | summary>是否已加载。</summary> |
| `DateTime LastAccessTime` | 115 | summary>最后访问时间 (用于 LRU)。</summary> |
| `int UseCount` | 118 | summary>使用计数。</summary> |
| `string BankName` | 121 | summary>所属资源库名称。</summary> |

#### `YamaEngine.Audio.AudioMemoryPool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioBankSystem.cs:129`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>内存池，管理固定/动态内存分配。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PoolId` | 132 | summary>池 ID。</summary> |
| `string Name` | 135 | summary>池名称。</summary> |
| `MemoryPoolType PoolType` | 138 | summary>池类型。</summary> |
| `long MaxCapacityBytes` | 141 | summary>最大容量 (字节, 0 = 无限制)。</summary> |
| `long UsedBytes` | 144 | summary>当前已使用字节。</summary> |
| `EvictionPolicy EvictionPolicy` | 147 | summary>淘汰策略。</summary> |
| `AudioMemoryPool(int poolId)` | 161 |  |
| `bool TryAllocate(long bytes)` | 167 | summary>分配内存 (检查容量)。</summary> |
| `void Deallocate(long bytes)` | 176 | summary>释放内存。</summary> |
| `bool LoadSound(SoundDefinition sound)` | 182 | summary>加载声音到池中。</summary> |
| `bool UnloadSound(string soundName)` | 208 | summary>卸载声音。</summary> |
| `SoundDefinition? GetSound(string soundName)` | 223 | summary>获取声音。</summary> |
| `float GetUsageRatio()` | 279 | summary>获取池使用率。</summary> |
| `int LoadedCount` | 286 | summary>获取已加载声音数。</summary> |
| `void UnloadAll()` | 295 | summary>卸载所有声音。</summary> |
| `void Dispose()` | 311 |  |

#### `YamaEngine.Audio.AudioBank`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioBankSystem.cs:326`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频资源库 (类似 FMOD Sound Bank)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 329 | summary>资源库名称。</summary> |
| `string BankId` | 332 | summary>资源库 ID。</summary> |
| `string Language` | 335 | summary>语言代码 (空 = 默认)。</summary> |
| `AudioBankLoadState LoadState` | 338 | summary>加载状态。</summary> |
| `List<SoundDefinition> Sounds` | 341 | summary>包含的声音定义。</summary> |
| `List<string> EventRefs` | 344 | summary>包含的事件名称引用。</summary> |
| `List<string> ParameterRefs` | 347 | summary>包含的参数名称引用。</summary> |
| `List<string> Dependencies` | 350 | summary>依赖的其他资源库 ID。</summary> |
| `string FilePath` | 353 | summary>文件路径。</summary> |
| `long TotalEstimatedBytes` | 356 | summary>预估总内存大小。</summary> |
| `float LoadTimeSeconds` | 359 | summary>加载时间 (秒)。</summary> |
| `void AddSound(SoundDefinition sound)` | 362 | summary>添加声音定义。</summary> |
| `void AddDependency(string bankId)` | 369 | summary>添加依赖。</summary> |

#### `YamaEngine.Audio.AudioBankReference`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioBankSystem.cs:381`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>资源库运行时引用，支持懒加载和依赖管理。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string BankId` | 384 | summary>引用的资源库 ID。</summary> |
| `int RefCount` | 387 | summary>引用计数。</summary> |
| `bool IsLoaded` | 390 | summary>是否已加载。</summary> |
| `bool MarkedForLoad` | 393 | summary>是否标记为需要加载。</summary> |
| `void AddRef()` | 396 | summary>增加引用。</summary> |
| `void Release()` | 399 | summary>释放引用。</summary> |
| `delegate void BankLoadCallback(AudioBank bank, bool success)` | 407 | summary>资源库加载完成回调。</summary> |

#### `YamaEngine.Audio.AudioBankManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioBankSystem.cs:410`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频资源库管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long GlobalMemoryLimit` | 425 | summary>全局最大内存限制 (字节, 0=无限制)。</summary> |
| `bool EnableVirtualization` | 428 | summary>是否启用自动虚拟化。</summary> |
| `float VirtualizationThreshold` | 431 | summary>虚拟化阈值 (内存使用率百分比)。</summary> |
| `AudioBankManager()` | 435 |  |
| `void RegisterBank(AudioBank bank)` | 442 | summary>注册资源库 (不加载)。</summary> |
| `bool LoadBank(string bankName)` | 450 | summary>加载资源库 (同步)。</summary> |
| `async Task<bool> LoadBankAsync(string bankName, CancellationToken cancellationToken = default)` | 496 | summary>加载资源库 (异步)。</summary> |
| `bool UnloadBank(string bankName)` | 506 | summary>卸载资源库。</summary> |
| `AudioBank? GetBank(string bankName)` | 536 | summary>获取已加载的资源库。</summary> |
| `AudioBankReference? RequestBank(string bankName)` | 542 | summary>请求资源库引用 (懒加载)。</summary> |
| `void ReleaseBank(string bankName)` | 556 | summary>释放资源库引用。</summary> |
| `AudioMemoryPool CreateMemoryPool(int poolId, string name, long maxCapacity = 0)` | 567 | summary>创建自定义内存池。</summary> |
| `AudioMemoryPool? GetMemoryPool(int poolId)` | 579 | summary>获取内存池。</summary> |
| `SoundDefinition? FindSound(string soundName)` | 585 | summary>查找声音定义 (跨所有资源库)。</summary> |
| `long GetTotalMemoryUsage()` | 601 | summary>获取所有已加载资源库的总内存使用。</summary> |
| `void PerformVirtualization()` | 610 | summary>执行虚拟化检查 (低优先级声音卸载)。</summary> |
| `void Dispose()` | 644 |  |

### 源文件 `YamaEngine/Audio/AudioBusSystem.cs`

该文件 879 行；下列 13 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Audio.Middleware.MWAudioBusType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioBusSystem.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 音频总线类型。 / /summary>

#### `YamaEngine.Audio.Middleware.MWTransitionCurve`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioBusSystem.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 过渡曲线类型。 / /summary>

#### `YamaEngine.Audio.Middleware.MWEffectSlotType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioBusSystem.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 效果槽类型。 / /summary>

#### `YamaEngine.Audio.Middleware.MWAudioEffectSlot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioBusSystem.cs:91`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 效果槽。挂载到总线上的 DSP 效果单元。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MWEffectSlotType Type` | 94 | summary>效果类型</summary> |
| `bool Enabled` | 96 | summary>是否启用</summary> |
| `float WetLevel` | 98 | summary>混合比 (0=dry, 1=wet)</summary> |
| `Dictionary<string, float> Parameters` | 100 | summary>效果参数字典 (参数名 → 值)</summary> |
| `void SetParameter(string name, float value)` | 103 | summary>设置参数值</summary> |
| `float GetParameter(string name, float defaultValue = 0f)` | 107 | summary>获取参数值</summary> |
| `void Process(float[] samples, int channelCount, int sampleRate)` | 111 | summary>处理音频采样数据</summary> |

#### `YamaEngine.Audio.Middleware.MWAudioSend`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioBusSystem.cs:154`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 音频发送。将一个总线的信号路由到另一个总线（如 Reverb 返回总线）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TargetBusName` | 157 | summary>目标总线名称</summary> |
| `float SendLevel` | 159 | summary>发送级别 (wet 量, 0~1)</summary> |
| `bool Enabled` | 161 | summary>是否启用</summary> |
| `bool Muted` | 163 | summary>是否静音</summary> |
| `MWAudioBus? TargetBus` | 166 | summary>目标总线引用（运行时设置）</summary> |

#### `YamaEngine.Audio.Middleware.MWAudioDucker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioBusSystem.cs:176`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 音频闪避。当源总线有信号时，自动降低目标总线的音量。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SourceBusName` | 179 | summary>触发闪避的源总线名称</summary> |
| `string TargetBusName` | 181 | summary>被闪避的目标总线名称</summary> |
| `float DuckAmount` | 183 | summary>闪避比率 (0~1)，降低到原始音量的多少</summary> |
| `float AttackTime` | 185 | summary>闪避攻击时间（秒）</summary> |
| `float ReleaseTime` | 187 | summary>闪避释放时间（秒）</summary> |
| `bool Enabled` | 189 | summary>是否启用</summary> |
| `float CurrentDuckLevel` | 196 | summary>当前闪避音量系数</summary> |
| `MWAudioBus? SourceBus` | 199 | summary>源总线引用</summary> |
| `MWAudioBus? TargetBus` | 201 | summary>目标总线引用</summary> |
| `void Update(float dt, float sourceRmsLevel)` | 204 | summary>更新闪避状态</summary> |

#### `YamaEngine.Audio.Middleware.MWAudioBus`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioBusSystem.cs:232`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / yama引擎音频中间件总线。 / 支持树状层级结构、效果链、发送路由。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 235 | summary>总线名称</summary> |
| `MWAudioBusType BusType` | 237 | summary>总线类型</summary> |
| `float Volume` | 239 | summary>音量 (0~2)</summary> |
| `float Pitch` | 241 | summary>音调 (0.1~4.0, 1=原始)</summary> |
| `int Priority` | 243 | summary>优先级 (0=最低, 255=最高)</summary> |
| `bool Muted` | 245 | summary>是否静音</summary> |
| `bool Solo` | 247 | summary>是否独奏</summary> |
| `bool Paused` | 249 | summary>是否暂停</summary> |
| `MWAudioBus? Parent` | 252 | summary>父级总线</summary> |
| `List<MWAudioBus> Children` | 254 | summary>子级总线列表</summary> |
| `List<MWAudioEffectSlot> EffectSlots` | 256 | summary>效果链</summary> |
| `List<MWAudioSend> Sends` | 258 | summary>发送列表</summary> |
| `float PeakLevel` | 261 | summary>当前峰值电平</summary> |
| `float RMSLevel` | 263 | summary>当前 RMS 电平</summary> |
| `MWAudioBus(string name, MWAudioBusType type = MWAudioBusType.Custom)` | 267 |  |
| `MWAudioBus AddChild(string name, MWAudioBusType type = MWAudioBusType.Custom)` | 276 | summary>添加子总线</summary> |
| `void RemoveFromParent()` | 284 | summary>从树中移除此总线</summary> |
| `MWAudioBus? FindChild(string name)` | 291 | summary>按名称查找后代总线</summary> |
| `MWAudioEffectSlot AddEffect(MWEffectSlotType type)` | 305 | summary>添加效果槽</summary> |
| `bool RemoveEffect(MWAudioEffectSlot slot)` | 313 | summary>移除效果槽</summary> |
| `MWAudioSend AddSend(string targetBusName, float level = 1.0f)` | 319 | summary>添加发送</summary> |
| `float GetFinalVolume()` | 333 | summary>获取从根到此总线的最终有效音量</summary> |
| `int GetActiveVoiceCount()` | 346 | summary>获取此总线及所有子总线活跃声音总数</summary> |

#### `YamaEngine.Audio.Middleware.MWBusSnapshotEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioBusSystem.cs:359`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 总线快照参数。保存某个总线在快照中的音量/音调/静音等状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string BusName` | 362 | summary>总线名称</summary> |
| `float Volume` | 364 | summary>音量</summary> |
| `float Pitch` | 366 | summary>音调</summary> |
| `bool Muted` | 368 | summary>静音</summary> |

#### `YamaEngine.Audio.Middleware.MWAudioBusSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioBusSystem.cs:374`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 音频总线快照。保存一组总线的参数状态，可实现瞬间切换或渐变过渡。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 377 | summary>快照名称</summary> |
| `int Priority` | 379 | summary>快照优先级（高优先级覆盖低优先级）</summary> |
| `List<MWBusSnapshotEntry> Entries` | 381 | summary>总线参数条目</summary> |
| `Dictionary<string, Dictionary<int, Dictionary<string, float>>> EffectEntries` | 383 | summary>效果参数条目 (总线名 → 效果索引 → 参数名 → 值)</summary> |
| `void SetBusVolume(string busName, float volume)` | 386 | summary>设置总线音量</summary> |
| `void SetBusPitch(string busName, float pitch)` | 393 | summary>设置总线音调</summary> |
| `void SetBusMuted(string busName, bool muted)` | 400 | summary>设置总线静音</summary> |
| `void SetEffectParameter(string busName, int effectIndex, string paramName, float value)` | 407 | summary>设置效果参数</summary> |
| `MWBusSnapshotEntry? GetEntry(string busName)` | 423 | summary>获取总线参数</summary> |

#### `YamaEngine.Audio.Middleware.MWBusSnapshotTransition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioBusSystem.cs:449`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 快照过渡。在两个快照之间线性插值所有参数，实现平滑切换。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MWAudioBusSnapshot? FromSnapshot` | 452 | summary>起始快照</summary> |
| `MWAudioBusSnapshot? ToSnapshot` | 454 | summary>目标快照</summary> |
| `float Duration` | 456 | summary>过渡时长（秒）</summary> |
| `MWTransitionCurve Curve` | 458 | summary>过渡曲线</summary> |
| `float Progress` | 460 | summary>当前进度 (0~1)</summary> |
| `bool IsCompleted` | 462 | summary>是否已完成</summary> |
| `bool IsActive` | 464 | summary>是否正在过渡</summary> |
| `event Action? OnCompleted` | 467 | summary>过渡完成回调</summary> |
| `void Start(MWAudioBusSnapshot from, MWAudioBusSnapshot to, float duration = 1.0f)` | 470 | summary>开始过渡</summary> |
| `void Update(float dt)` | 479 | summary>更新过渡进度</summary> |
| `float GetInterpolatedVolume(string busName)` | 492 | summary>获取过渡后的插值音量</summary> |
| `float GetInterpolatedPitch(string busName)` | 501 | summary>获取过渡后的插值音调</summary> |
| `void Dispose()` | 522 |  |

#### `YamaEngine.Audio.Middleware.MWVirtualizationPolicy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioBusSystem.cs:532`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 虚拟化淘汰策略。 / /summary>

#### `YamaEngine.Audio.Middleware.MWVoiceVirtualization`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioBusSystem.cs:548`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 声音虚拟化系统。当活跃声源超过真实通道上限时， / 按优先级自动虚拟化（静音但保持状态）或停止多余声源。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MWVirtualizationPolicy Policy` | 551 | summary>淘汰策略</summary> |
| `float VirtualizeThreshold` | 553 | summary>虚拟化开始阈值（可听度低于此值时虚拟化）</summary> |
| `float RecoverThreshold` | 555 | summary>恢复阈值（可听度高于此值时恢复真实发声）</summary> |
| `int MaxRealVoices` | 557 | summary>最大真实发声数</summary> |
| `int CurrentRealVoices` | 560 | summary>当前真实发声数</summary> |
| `int CurrentVirtualVoices` | 562 | summary>当前虚拟化数</summary> |
| `event Action<int, bool>? OnVoiceVirtualized; // (voiceId, isVirtual)` | 565 | summary>虚拟化事件</summary> |
| `int Id` | 571 |  |
| `float Audibility` | 572 |  |
| `int Priority` | 573 |  |
| `float Distance` | 574 |  |
| `float ElapsedTime` | 575 |  |
| `void Update(Dictionary<int, float> voiceAudibilities)` | 579 | summary>更新虚拟化状态</summary> |

#### `YamaEngine.Audio.Middleware.MWAudioMixer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioBusSystem.cs:618`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / yama引擎音频中间件混音器。 / 管理总线树、快照切换、过渡效果、闪避、虚拟化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MWAudioBus MasterBus` | 621 | summary>主总线（根节点）</summary> |
| `MWVoiceVirtualization Virtualization` | 631 | summary>虚拟化系统</summary> |
| `event Action<string, float>? OnBusVolumeChanged` | 637 |  |
| `event Action<string, string>? OnSnapshotTransitionStarted; // (snapshotFrom, snapshotTo)` | 638 |  |
| `MWAudioMixer()` | 640 |  |
| `MWAudioBus? GetBus(string name)` | 675 | summary>按名称获取总线</summary> |
| `MWAudioBus? CreateBus(string parentName, string name, MWAudioBusType type = MWAudioBusType.Custom)` | 679 | summary>创建自定义子总线</summary> |
| `bool SetBusVolume(string busName, float volume)` | 690 | summary>设置总线音量</summary> |
| `bool SetBusMuted(string busName, bool muted)` | 700 | summary>设置总线静音</summary> |
| `bool SetBusPaused(string busName, bool paused)` | 709 | summary>设置总线暂停</summary> |
| `MWAudioBusSnapshot CreateSnapshot(string name)` | 720 | summary>创建空快照</summary> |
| `MWAudioBusSnapshot CaptureSnapshot(string name)` | 728 | summary>从当前总线状态创建快照</summary> |
| `void ApplySnapshot(string name)` | 737 | summary>应用快照（瞬间切换）</summary> |
| `MWBusSnapshotTransition TransitionToSnapshot(` | 744 | summary>过渡到快照</summary> |
| `MWAudioDucker AddDucker(string sourceBus, string targetBus, float duckAmount = 0.2f)` | 792 | summary>添加闪避规则</summary> |
| `void Update(float dt)` | 809 | summary>每帧更新</summary> |
| `void Dispose()` | 871 |  |

### 源文件 `YamaEngine/Audio/AudioConvolutionReverbSystem.cs`

该文件 493 行；下列 7 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Audio.ConvolutionMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioConvolutionReverbSystem.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>卷积方法。</summary>

#### `YamaEngine.Audio.BuiltInIRPreset`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioConvolutionReverbSystem.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>内置 IR 预设类型。</summary>

#### `YamaEngine.Audio.ImpulseResponse`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioConvolutionReverbSystem.cs:52`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>IR (脉冲响应) 数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 55 | summary>IR 名称。</summary> |
| `string Description` | 58 | summary>IR 描述。</summary> |
| `float[] Data` | 61 | summary>PCM 数据 (单声道, float)。</summary> |
| `int SampleRate` | 64 | summary>采样率。</summary> |
| `int Channels` | 67 | summary>声道数。</summary> |
| `int Length` | 70 | summary>总采样数。</summary> |
| `float Duration` | 73 | summary>时长 (秒)。</summary> |
| `string SourceFile` | 76 | summary>来源文件路径。</summary> |
| `bool IsBuiltIn` | 79 | summary>是否为内置预设。</summary> |
| `float CalculatedDecayTime` | 82 | summary>衰减时间 (秒, 自动计算)。</summary> |
| `void Trim(int newLength)` | 108 | summary>裁剪 IR 到指定长度。</summary> |
| `void ApplyDecay(float decayFactor)` | 117 | summary>应用衰减包络。</summary> |
| `void Reverse()` | 124 | summary>反转 IR (时间方向)。</summary> |
| `void Normalize(float targetLevel = 1f)` | 130 | summary>标准化 (最大幅值归一化到 targetLevel)。</summary> |
| `static ImpulseResponse Mix(ImpulseResponse a, ImpulseResponse b, float mixA = 0.5f, float mixB = 0.5f)` | 147 | summary>与另一个 IR 线性混合。</summary> |
| `void Dispose()` | 168 |  |

#### `YamaEngine.Audio.IRLoader`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioConvolutionReverbSystem.cs:179`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>IR 加载器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ImpulseResponse LoadFromWAV(string filePath, string name = "")` | 185 | summary>从 WAV 文件加载 IR。</summary> |
| `ImpulseResponse LoadFromRaw(float[] data, int sampleRate, string name = "CustomIR")` | 206 | summary>从原始 float[] 数据加载 IR。</summary> |
| `static float[] GenerateSyntheticIR(BuiltInIRPreset preset, int sampleRate)` | 221 | summary>生成合成 IR (用于内置预设)。</summary> |
| `ImpulseResponse GetBuiltInPreset(BuiltInIRPreset preset)` | 279 | summary>获取内置 IR 预设。</summary> |
| `void ClearCache()` | 299 | summary>清除缓存。</summary> |

#### `YamaEngine.Audio.IRMixEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioConvolutionReverbSystem.cs:318`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>IR 混合条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ImpulseResponse IR` | 321 | summary>IR。</summary> |
| `float Weight` | 324 | summary>混合权重。</summary> |
| `bool Enabled` | 327 | summary>是否启用。</summary> |

#### `YamaEngine.Audio.MultiIRMixer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioConvolutionReverbSystem.cs:331`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>多 IR 混合器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<IRMixEntry> Entries` | 334 | summary>混合条目列表。</summary> |
| `void AddIR(ImpulseResponse ir, float weight = 1f)` | 337 | summary>添加 IR。</summary> |
| `ImpulseResponse MixAll(string outputName = "MixedIR")` | 343 | summary>混合所有 IR 为单一 IR。</summary> |

#### `YamaEngine.Audio.IREditor`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/AudioConvolutionReverbSystem.cs:407`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>IR 编辑工具。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ImpulseResponse Trim(ImpulseResponse ir, float maxDurationSeconds)` | 410 | summary>裁剪 IR 到指定时长。</summary> |
| `static ImpulseResponse ApplyDecay(ImpulseResponse ir, float decayTime)` | 426 | summary>应用指数衰减。</summary> |
| `static ImpulseResponse ApplyEQ(ImpulseResponse ir, float lowCutHz, float highCutHz)` | 440 | summary>应用简易均衡 (高通/低通)。</summary> |
| `static ImpulseResponse Reverse(ImpulseResponse ir)` | 466 | summary>反转 IR。</summary> |
| `static ImpulseResponse Normalize(ImpulseResponse ir, float targetLevel = 1f)` | 480 | summary>标准化 IR。</summary> |

### 源文件 `YamaEngine/Audio/AudioCoreSystem.cs`

该文件 955 行；下列 10 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `System.Threading`, `YamaEngine.Assets.Importers`

#### `YamaEngine.Audio.AudioEngineState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioCoreSystem.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频引擎状态。</summary>

#### `YamaEngine.Audio.AudioVoiceState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioCoreSystem.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频播放状态。</summary>

#### `YamaEngine.Audio.AudioDevice`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioCoreSystem.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频输出设备描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string DeviceId` | 50 | summary>设备唯一标识符。</summary> |
| `string DeviceName` | 53 | summary>设备友好名称。</summary> |
| `int SampleRate` | 56 | summary>采样率 (Hz)。</summary> |
| `int BitDepth` | 59 | summary>位深度。</summary> |
| `int Channels` | 62 | summary>声道数。</summary> |
| `int BufferSize` | 65 | summary>硬件缓冲区大小 (采样数)。</summary> |
| `AudioFormat Format` | 68 | summary>原生音频格式。</summary> |
| `bool IsDefault` | 71 | summary>是否为默认设备。</summary> |
| `override string ToString()` | 73 |  |

#### `YamaEngine.Audio.AudioVoice`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioCoreSystem.cs:87`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频播放实例 (Voice)，一个 Voice 绑定一个 AudioBuffer 进行播放。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int VoiceId` | 93 | summary>Voice 唯一 ID。</summary> |
| `AudioBuffer? Buffer` | 96 | summary>绑定的音频缓冲。</summary> |
| `AudioVoiceState State` | 103 | summary>当前播放状态。</summary> |
| `float Volume` | 106 | summary>音量 [0, inf)，1.0 为原始音量。</summary> |
| `float Pitch` | 109 | summary>音调 (Pitch) 系数，1.0 为原始音调。</summary> |
| `bool Looping` | 112 | summary>是否循环播放。</summary> |
| `int CurrentFrame` | 115 | summary>当前播放位置 (采样帧)。</summary> |
| `int TotalFrames` | 118 | summary>总帧数 (来自 Buffer)。</summary> |
| `float Progress` | 121 | summary>播放进度 [0,1]。</summary> |
| `Vector3 Position` | 124 | summary>3D 空间位置 (Vector3)。</summary> |
| `Vector3 Velocity` | 127 | summary>3D 速度。</summary> |
| `bool Is3D` | 130 | summary>是否启用 3D 空间化。</summary> |
| `int Priority` | 133 | summary>优先级 (数值越大越重要)。</summary> |
| `int BusId` | 136 | summary>所属总线 ID (-1 表示直接输出到主总线)。</summary> |
| `event Action<AudioVoice>? OnPlay` | 139 | summary>播放开始回调。</summary> |
| `event Action<AudioVoice>? OnStop` | 142 | summary>播放结束回调。</summary> |
| `event Action<AudioVoice>? OnLoop` | 145 | summary>循环点回调 (每次循环回到起点)。</summary> |
| `AudioVoice()` | 149 |  |
| `void Play()` | 155 | summary>开始播放。</summary> |
| `void Pause()` | 164 | summary>暂停播放。</summary> |
| `void Resume()` | 171 | summary>恢复播放。</summary> |
| `void Stop()` | 178 | summary>停止播放。</summary> |
| `void SetVirtualized(bool virtualized)` | 188 | summary>设置虚拟化状态 (超出并发/距离时静音)。</summary> |
| `void AdvanceFrames(int frames)` | 197 | summary>推进播放帧。</summary> |
| `void Dispose()` | 217 |  |

#### `YamaEngine.Audio.IAudioBackend`

- 类别：`public interface`
- 声明位置：`YamaEngine/Audio/AudioCoreSystem.cs:233`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频后端抽象接口，屏蔽 OpenAL/XAudio2/CoreAudio 实现差异。</summary>

#### `YamaEngine.Audio.OpenALBackend`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioCoreSystem.cs:264`
- 继承/泛型尾缀：`: IAudioBackend`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>OpenAL 后端实现。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioBackendType BackendType` | 266 |  |
| `AudioDevice? CurrentDevice` | 267 |  |
| `float MasterVolume` | 268 |  |
| `bool IsReady` | 269 |  |
| `bool Initialize(AudioDevice device)` | 271 |  |
| `void Shutdown()` | 272 |  |
| `List<AudioDevice> EnumerateDevices()` | 273 |  |
| `bool SwitchDevice(AudioDevice device)` | 274 |  |
| `bool SubmitBuffer(float[] samples, int channels, int sampleRate)` | 275 |  |
| `void Dispose()` | 276 |  |

#### `YamaEngine.Audio.XAudio2Backend`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioCoreSystem.cs:280`
- 继承/泛型尾缀：`: IAudioBackend`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>XAudio2 后端实现。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioBackendType BackendType` | 282 |  |
| `AudioDevice? CurrentDevice` | 283 |  |
| `float MasterVolume` | 284 |  |
| `bool IsReady` | 285 |  |
| `bool Initialize(AudioDevice device)` | 287 |  |
| `void Shutdown()` | 288 |  |
| `List<AudioDevice> EnumerateDevices()` | 289 |  |
| `bool SwitchDevice(AudioDevice device)` | 290 |  |
| `bool SubmitBuffer(float[] samples, int channels, int sampleRate)` | 291 |  |
| `void Dispose()` | 292 |  |

#### `YamaEngine.Audio.CoreAudioBackend`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioCoreSystem.cs:299`
- 继承/泛型尾缀：`: IAudioBackend, IAudioBackendAdvanced, IDisposable`
- 公开/受保护成员：33
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / CoreAudio (Windows WASAPI / waveOut) 后端实现。 / 提供实际的音频 PCM 输出，同时兼容 IAudioBackend 与 IAudioBackendAdvanced 接口。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioBackendType BackendType` | 301 |  |
| `AudioDevice? CurrentDevice` | 302 |  |
| `float MasterVolume` | 303 |  |
| `bool IsReady` | 304 |  |
| `bool IsInitialized` | 305 |  |
| `ushort wFormatTag` | 322 |  |
| `ushort nChannels` | 323 |  |
| `uint nSamplesPerSec` | 324 |  |
| `uint nAvgBytesPerSec` | 325 |  |
| `ushort nBlockAlign` | 326 |  |
| `ushort wBitsPerSample` | 327 |  |
| `ushort cbSize` | 328 |  |
| `System.IntPtr lpData` | 334 |  |
| `uint dwBufferLength` | 335 |  |
| `uint dwBytesRecorded` | 336 |  |
| `System.IntPtr dwUser` | 337 |  |
| `uint dwFlags` | 338 |  |
| `uint dwLoops` | 339 |  |
| `System.IntPtr lpNext` | 340 |  |
| `System.IntPtr reserved` | 341 |  |
| `bool Initialize(AudioDevice device)` | 366 |  |
| `void Shutdown()` | 374 |  |
| `List<AudioDevice> EnumerateDevices()` | 388 |  |
| `bool SwitchDevice(AudioDevice device)` | 398 |  |
| `bool SubmitBuffer(float[] samples, int channels, int sampleRate)` | 404 |  |
| `bool Initialize(int sampleRate, int channels, int bufferSize)` | 413 |  |
| `void Start()` | 438 |  |
| `void Stop()` | 439 |  |
| `void SubmitBuffer(float[] buffer)` | 446 |  |
| `void PlaySoundFile(string path)` | 459 | summary>播放 WAV 文件（简易适配）。SoundPlayer（System.Windows.Extensions）未在工程中引用， |
| `System.Runtime.InteropServices.GCHandle DataHandle` | 521 |  |
| `System.Runtime.InteropServices.GCHandle HeaderHandle` | 522 |  |
| `void Dispose()` | 538 |  |

#### `YamaEngine.Audio.AudioBufferPool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioCoreSystem.cs:546`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频缓冲池，循环复用预分配缓冲区减少 GC 压力。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PooledCount` | 553 | summary>池中缓冲区总数（AdvancedAudioEngine 兼容别名）。</summary> |
| `float[] Acquire(int minSize)` | 556 | summary>从池中租用一个 float[] 缓冲区（Acquire 别名，AdvancedAudioEngine 兼容）。</summary> |
| `void Release(float[] buffer)` | 559 | summary>归还缓冲区到池中（Release 别名，AdvancedAudioEngine 兼容）。</summary> |
| `int TotalPooledCount` | 562 | summary>池中缓冲区总数。</summary> |
| `float[] Rent(int minSize)` | 577 | summary>从池中租用一个 float[] 缓冲区。</summary> |
| `void Return(float[] buffer)` | 590 | summary>归还缓冲区到池中。</summary> |
| `void Clear()` | 608 | summary>清空所有池中缓冲区。</summary> |
| `void Dispose()` | 622 |  |

#### `YamaEngine.Audio.AudioEngine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioCoreSystem.cs:641`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / yama音频引擎主入口。 / 负责初始化/关闭、主循环 Update、设备枚举/切换、Voice 生命周期管理、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AudioEngine Instance` | 645 | summary>音频引擎单例。</summary> |
| `AudioEngineState State` | 661 | summary>引擎状态。</summary> |
| `IAudioBackend? Backend` | 664 | summary>当前音频后端。</summary> |
| `AudioDevice? CurrentDevice` | 667 | summary>当前输出设备。</summary> |
| `AudioBufferPool BufferPool` | 670 | summary>缓冲池。</summary> |
| `int MaxConcurrentVoices` | 673 | summary>最大并发 Voice 数。</summary> |
| `int ActiveVoiceCount` | 680 | summary>当前活跃 Voice 数。</summary> |
| `int GlobalSampleRate` | 690 | summary>全局采样率。</summary> |
| `int GlobalChannels` | 693 | summary>全局声道数。</summary> |
| `bool Initialize(AudioBackendType backendType = AudioBackendType.CoreAudio)` | 700 | summary>使用指定后端类型初始化音频引擎。</summary> |
| `void Shutdown()` | 736 | summary>关闭音频引擎，释放所有资源。</summary> |
| `void Dispose()` | 759 | summary>销毁引擎 (等同 Shutdown)。</summary> |
| `List<AudioDevice> EnumerateDevices()` | 767 | summary>枚举所有可用输出设备。</summary> |
| `bool SwitchDevice(AudioDevice device)` | 774 | summary>切换输出设备。</summary> |
| `void RegisterDevice(AudioDevice device)` | 781 | summary>注册自定义设备。</summary> |
| `AudioDevice? GetDevice(string deviceId)` | 787 | summary>按 ID 获取已注册设备。</summary> |
| `void Update(double deltaTime)` | 795 | summary>每帧更新，推进所有活跃 Voice。</summary> |
| `AudioVoice CreateVoice(AudioBuffer buffer)` | 826 | summary>创建一个 Voice 并绑定缓冲。</summary> |
| `AudioVoice CreateVoice3D(AudioBuffer buffer, Vector3 position)` | 835 | summary>创建 3D Voice。</summary> |
| `void DestroyVoice(AudioVoice voice)` | 849 | summary>停止并释放指定 Voice。</summary> |
| `void StopAll()` | 859 | summary>停止所有 Voice。</summary> |
| `void PauseAll()` | 869 | summary>暂停所有 Voice。</summary> |
| `void ResumeAll()` | 880 | summary>恢复所有 Voice。</summary> |
| `List<AudioVoice> FindVoices(Predicate<AudioVoice> predicate)` | 891 | summary>按条件查找活跃 Voice。</summary> |
| `void RegisterBuffer(string name, AudioBuffer buffer)` | 906 | summary>加载 AudioBuffer 到缓存。</summary> |
| `AudioBuffer? GetBuffer(string name)` | 912 | summary>按名称获取缓存的 AudioBuffer。</summary> |
| `bool UnregisterBuffer(string name)` | 918 | summary>卸载指定缓冲。</summary> |

### 源文件 `YamaEngine/Audio/AudioDSP.cs`

该文件 206 行；下列 1 个类型声明。

#### `YamaEngine.Audio.AudioDSP`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/AudioDSP.cs:3`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float[] GenerateSineWave(float freq, float sampleRate, float duration, float amp = 0.5f)` | 5 |  |
| `static float[] GenerateSquareWave(float freq, float sampleRate, float duration, float amp = 0.5f)` | 12 |  |
| `static float[] GenerateSawWave(float freq, float sampleRate, float duration, float amp = 0.5f)` | 19 |  |
| `static float[] GenerateNoise(float sampleRate, float duration, float amp = 0.5f)` | 26 |  |
| `static float[] ApplyADSR(float[] buf, float attack, float decay, float sustain, float release, float sampleRate)` | 33 |  |
| `static float[] ApplyLowPass(float[] buf, float cutoff, float sampleRate)` | 49 |  |
| `static float[] ApplyHighPass(float[] buf, float cutoff, float sampleRate)` | 57 |  |
| `static float[] ApplyReverb(float[] buf, float decay, float delay, float sampleRate)` | 65 |  |
| `static float[] ApplyFlanger(float[] buf, float rate, float depth, float sampleRate)` | 76 |  |
| `static float[] ApplyChorus(float[] buf, float rate, float depth, float mix, float sampleRate)` | 89 |  |
| `static float[] ApplyDelay(float[] buf, float delayTime, float feedback, float sampleRate)` | 103 |  |
| `static float[] ApplyCompressor(float[] buf, float threshold, float ratio, float attack, float release, float sampleRate)` | 114 |  |
| `static float[] ApplyDistortion(float[] buf, float drive)` | 128 |  |
| `static float[] Normalize(float[] buf)` | 139 |  |
| `static float[] Mix(float[] a, float[] b, float gainA = 1f, float gainB = 1f)` | 146 |  |
| `static float[] Resample(float[] buf, int originalRate, int targetRate)` | 153 |  |
| `static float RMS(float[] buf)` | 167 |  |
| `static float Peak(float[] buf)` | 173 |  |
| `static float[] FadeIn(float[] buf, float duration, float sampleRate)` | 175 |  |
| `static float[] FadeOut(float[] buf, float duration, float sampleRate)` | 182 |  |
| `static float[] Convolve(float[] a, float[] b)` | 189 |  |
| `static float[] GenerateTone(float freq, float sampleRate, float duration, params float[] harmonics)` | 198 |  |

### 源文件 `YamaEngine/Audio/AudioDSPReal.cs`

该文件 1725 行；下列 21 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Audio.AudioSampleFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音频样本格式编码 / /summary>

#### `YamaEngine.Audio.AudioFormatDescriptor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音频格式描述：采样率/位深/声道/编码 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SampleRate` | 36 |  |
| `int BitsPerSample` | 37 |  |
| `int Channels` | 38 |  |
| `AudioSampleFormat Encoding` | 39 |  |
| `AudioFormatDescriptor(int sampleRate = 44100, int bitsPerSample = 16,` | 41 |  |
| `double DurationSeconds(int totalFrames)` | 50 |  |
| `int BytesPerSample` | 55 |  |
| `AudioFormatDescriptor Clone()` | 72 |  |

#### `YamaEngine.Audio.AudioBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:82`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音频缓冲区：支持Planar(每通道独立float[])与Interleaved(交叉存储)格式互转。 / 样本为float，范围[-1,1]。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Channels` | 90 |  |
| `int Frames` | 91 |  |
| `int FrameCount` | 93 | summary>帧数（AudioBankSystem/AudioCoreSystem 兼容别名）。</summary> |
| `int SampleRate` | 94 |  |
| `AudioBuffer(int channels, int frames, int sampleRate = 44100)` | 96 |  |
| `float[] GetChannel(int channel)` | 109 |  |
| `void SetChannel(int channel, float[] data)` | 116 |  |
| `float GetSample(int channel, int frame)` | 123 |  |
| `void SetSample(int channel, int frame, float value)` | 128 |  |
| `void Clear()` | 133 |  |
| `int ReadFrame(float[] outputInterleaved, int maxFrames)` | 140 |  |
| `int WriteFrame(float[] inputInterleaved, int numFrames)` | 154 |  |
| `static float[] ToInterleaved(float[][] planar, int channels, int frames)` | 168 | summary>Planar float[][] → Interleaved float[]</summary> |
| `static float[][] ToPlanar(float[] interleaved, int channels, int frames)` | 178 | summary>Interleaved float[] → Planar float[][]</summary> |
| `float[] ToInterleaved()` | 189 |  |
| `void FromInterleaved(float[] interleaved)` | 194 |  |
| `void MixIn(AudioBuffer other, float gain)` | 202 |  |
| `void ApplyGain(float gain)` | 215 |  |
| `void Dispose()` | 226 | summary>释放缓冲（AudioBankSystem 兼容）。</summary> |

#### `YamaEngine.Audio.BiquadType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:243`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 双二阶滤波器类型（RBJ Audio EQ Cookbook） / /summary>

#### `YamaEngine.Audio.BiquadFilter`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:260`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 双二阶滤波器(Biquad Filter) - 基于RBJ Audio EQ Cookbook系数公式。 / 传递函数: H(z) = (b0 + b1*z^-1 + b2*z^-2) / (a0 + a1*z^-1 + a2*z^-2)

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double B0` | 274 |  |
| `double B1` | 275 |  |
| `double B2` | 276 |  |
| `double A1` | 277 |  |
| `double A2` | 278 |  |
| `BiquadFilter(double sampleRate = 44100.0)` | 280 |  |
| `void SetSampleRate(double sampleRate)` | 293 |  |
| `void SetParameters(BiquadType type, double frequency, double q, double gainDb = 0.0)` | 299 |  |
| `void RecalculateCoefficients()` | 312 | summary> |
| `double Process(double sample)` | 426 | summary> |
| `void ProcessBuffer(float[] buffer, int start, int count)` | 435 | summary>批量处理缓冲区</summary> |
| `void ProcessBuffer(float[] buffer)` | 441 |  |
| `void ProcessBuffer(double[] buffer)` | 446 |  |
| `void Reset()` | 452 |  |

#### `YamaEngine.Audio.OnePoleFilter`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:463`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 一阶滤波器 - 低通或高通，简化版。 / y[n] = b0*x[n] + b1*x[n-1] - a1*y[n-1]

#### `YamaEngine.Audio.OnePoleType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:465`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OnePoleFilter(double sampleRate = 44100.0, double cutoff = 1000.0, OnePoleType type = OnePoleType.LowPass)` | 474 |  |
| `void SetParameters(double cutoff, OnePoleType type)` | 483 |  |
| `double Process(double sample)` | 510 |  |
| `void ProcessBuffer(float[] buffer)` | 518 |  |
| `void Reset()` | 524 |  |

#### `YamaEngine.Audio.LinkwitzRileyFilter`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:534`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / Linkwitz-Riley 分频滤波器 - 两个Biquad级联，产生-6dB在分频点的平坦响应。 / 常用于多分频扬声器系统，LR4 = 4阶(两个二阶)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BiquadFilter LowPassStage1` | 540 |  |
| `BiquadFilter LowPassStage2` | 541 |  |
| `LinkwitzRileyFilter(double sampleRate = 44100.0)` | 543 |  |
| `void SetCrossover(double frequency, int order = 4)` | 555 | summary> |
| `double ProcessLowPass(double sample)` | 573 |  |
| `double ProcessHighPass(double sample, BiquadFilter highpass1, BiquadFilter highpass2)` | 579 | summary>获取高通分支(互补)</summary> |
| `void SetSampleRate(double sampleRate)` | 584 |  |
| `void Reset()` | 591 |  |

#### `YamaEngine.Audio.AllpassFilter`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:602`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 全通滤波器 - 改变相位但不改变幅度。用于混响和相位效果。 / y[n] = -g*x[n] + x[n-D] + g*y[n-D]

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Feedback` | 609 |  |
| `AllpassFilter(int delaySamples, double feedback = 0.5)` | 615 |  |
| `double Process(double sample)` | 623 |  |
| `void ProcessBuffer(float[] buffer)` | 634 |  |
| `void Reset()` | 640 |  |

#### `YamaEngine.Audio.CombFilter`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:652`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 梳状滤波器 - 延迟线+反馈，用于混响。 / y[n] = x[n] + feedback * y[n-D]

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Feedback` | 661 |  |
| `double Damping` | 667 |  |
| `CombFilter(int delaySamples, double feedback = 0.5, double damping = 0.0)` | 673 |  |
| `double Process(double sample)` | 683 |  |
| `void ProcessBuffer(float[] buffer)` | 693 |  |
| `void Reset()` | 699 |  |

#### `YamaEngine.Audio.MovingAverageFilter`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:711`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 移动平均滤波器 - N点滑动平均，简单低通。 / y[n] = (1/N) * sum(x[n-k]), k=0..N-1

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MovingAverageFilter(int length = 8)` | 718 |  |
| `double Process(double sample)` | 726 |  |
| `void ProcessBuffer(float[] buffer)` | 735 |  |
| `void Reset()` | 741 |  |

#### `YamaEngine.Audio.WindowType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:756`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 窗函数类型 / /summary>

#### `YamaEngine.Audio.FFT`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:769`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 快速傅里叶变换 - Cooley-Tukey radix-2算法。 / 支持2的幂次长度，包含位反转排序与蝶形运算。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool IsPowerOfTwo(int n)` | 774 | summary> |
| `static int Log2(int n)` | 782 | summary> |
| `static void Forward(double[] real, double[] imag)` | 817 | summary> |
| `static void Inverse(double[] real, double[] imag)` | 862 | summary> |
| `static double[] Magnitude(double[] real, double[] imag)` | 887 | summary> |
| `static double[] PowerSpectrum(double[] real, double[] imag)` | 899 | summary> |
| `static double[] GenerateWindow(int length, WindowType type, double beta = 8.6)` | 915 | summary> |
| `static void ApplyWindow(double[] buffer, double[] window)` | 954 | summary> |
| `static void ApplyWindow(float[] buffer, double[] window)` | 961 |  |
| `static double BesselI0(double x)` | 971 | summary> |
| `static double BinToFrequency(int bin, int fftSize, double sampleRate)` | 988 | summary> |
| `static int FrequencyToBin(double frequency, int fftSize, double sampleRate)` | 996 | summary> |

#### `YamaEngine.Audio.SpectrumAnalyzer`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:1005`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 频谱分析器：FFT→幅度→峰值检测→频谱质心/平坦度/滚降点 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FFTSize` | 1012 |  |
| `double SampleRate` | 1013 |  |
| `double[] LastMagnitude` | 1016 |  |
| `double SpectralCentroid` | 1017 |  |
| `double SpectralFlatness` | 1018 |  |
| `double SpectralRolloff` | 1019 |  |
| `List<(double freq, double mag)> Peaks` | 1020 |  |
| `float[] Spectrum` | 1023 | summary>最近一次分析的幅度谱（float[]，供外部总线/快照消费）。</summary> |
| `SpectrumAnalyzer(int fftSize = 1024, double sampleRate = 44100.0,` | 1025 |  |
| `double[] Analyze(float[] samples, int startOffset = 0)` | 1041 | summary> |
| `float[] Analyze(float[] samples, int sampleRate, int fftSize, WindowType window)` | 1066 | summary>使用显式 FFT 参数分析（AudioAnalyzerSystem 兼容），返回幅度谱。</summary> |
| `float[] Analyze(float[] samples, int channels, int sampleRate)` | 1073 | summary>分析交错多声道缓冲区（AudioMixerSystem 兼容），自动混音到单声道。</summary> |
| `static float[] GetCenterFrequencies(int fftSize, int sampleRate)` | 1095 | summary>计算每个 FFT bin 的中心频率（静态，AudioAnalyzerSystem 兼容）。</summary> |

#### `YamaEngine.Audio.DetectionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:1204`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 检测模式：峰值或RMS / /summary>

#### `YamaEngine.Audio.Compressor`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:1214`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 压缩器 - 阈值/比率/攻击/释放/增益补偿/Knee。 / 真实实现：包络跟随器(一阶低通)→增益计算→平滑→应用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Threshold` | 1235 |  |
| `double Ratio` | 1236 |  |
| `double AttackTime` | 1237 |  |
| `double ReleaseTime` | 1238 |  |
| `double KneeWidth` | 1239 |  |
| `double MakeupGain` | 1240 |  |
| `DetectionMode Mode` | 1241 |  |
| `double CurrentGainReduction` | 1242 |  |
| `Compressor(double sampleRate = 44100.0)` | 1244 |  |
| `void SetSampleRate(double sampleRate)` | 1262 |  |
| `double Process(double sample)` | 1297 | summary> |
| `void ProcessBuffer(float[] buffer)` | 1342 |  |
| `void Reset()` | 1358 |  |

#### `YamaEngine.Audio.Expander`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:1372`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 扩展器 - 与压缩器对称，阈值以下信号被衰减。 / 用于去除背景噪声或增加动态范围。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Threshold` | 1383 |  |
| `double Ratio` | 1384 |  |
| `double AttackTime` | 1385 |  |
| `double ReleaseTime` | 1386 |  |
| `double Range` | 1387 |  |
| `Expander(double sampleRate = 44100.0)` | 1389 |  |
| `double Process(double sample)` | 1414 |  |
| `void ProcessBuffer(float[] buffer)` | 1437 |  |
| `void Reset()` | 1443 |  |

#### `YamaEngine.Audio.Limiter`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:1454`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 限制器 - 压缩比无穷大的压缩器，防止信号超过阈值。 / 支持硬限制(clip)和软限制(soft clip)以及brickwall。

#### `YamaEngine.Audio.LimitMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:1462`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Threshold` | 1464 |  |
| `double ReleaseTime` | 1465 |  |
| `LimitMode Mode` | 1466 |  |
| `Limiter(double sampleRate = 44100.0)` | 1468 |  |
| `double Process(double sample)` | 1478 |  |
| `void ProcessBuffer(float[] buffer)` | 1531 |  |
| `void Reset()` | 1537 |  |

#### `YamaEngine.Audio.NoiseGate`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:1547`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 噪声门 - 阈值以下信号静音，带攻击/释放/Hold时间。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Threshold` | 1559 |  |
| `double AttackTime` | 1560 |  |
| `double HoldTime` | 1561 |  |
| `double ReleaseTime` | 1562 |  |
| `double Range` | 1563 |  |
| `NoiseGate(double sampleRate = 44100.0)` | 1565 |  |
| `double Process(double sample)` | 1578 |  |
| `void ProcessBuffer(float[] buffer)` | 1620 |  |
| `void Reset()` | 1626 |  |

#### `YamaEngine.Audio.TransientDesigner`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioDSPReal.cs:1638`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 瞬态设计器 - 独立于阈值，直接调整攻击和释放特性。 / 基于快慢两个包络跟随器的差值来检测瞬态。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double AttackGain` | 1651 |  |
| `double ReleaseGain` | 1652 |  |
| `TransientDesigner(double sampleRate = 44100.0)` | 1654 |  |
| `double Process(double sample)` | 1666 |  |
| `void ProcessBuffer(float[] buffer)` | 1712 |  |
| `void Reset()` | 1718 |  |

### 源文件 `YamaEngine/Audio/AudioDecoderReal.cs`

该文件 814 行；下列 5 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.IO`

#### `YamaEngine.Audio.WaveFormatTag`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/AudioDecoderReal.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / WAV音频格式标签(WAVEFORMATEX wFormatTag) / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int Pcm = 1` | 24 |  |
| `const int IeeeFloat = 3` | 25 |  |
| `const int ImaAdpcm = 2` | 26 |  |
| `const int Extensible = 0xFFFE` | 27 |  |

#### `YamaEngine.Audio.WavInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioDecoderReal.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / WAV文件信息 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SampleRate` | 35 |  |
| `int Channels` | 36 |  |
| `int BitsPerSample` | 37 |  |
| `int FormatTag` | 38 |  |
| `int BlockAlign` | 39 |  |
| `int DataOffset` | 40 |  |
| `int DataSize` | 41 |  |
| `int LoopStart` | 42 |  |
| `int LoopEnd` | 43 |  |
| `int NumSamples` | 44 |  |
| `AudioFormatDescriptor ToAudioFormat()` | 46 |  |

#### `YamaEngine.Audio.WavDecoder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioDecoderReal.cs:68`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / WAV解码器 - 解析RIFF容器, 支持PCM 8/16/24/32 bit, IEEE Float 32/64, IMA ADPCM。 / 支持smpl块循环点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WavInfo Info` | 73 |  |
| `bool IsLoaded` | 74 |  |
| `WavInfo Load(byte[] data)` | 79 | summary> |
| `WavInfo Load(string path)` | 90 | summary> |
| `float[] DecodeAll()` | 249 | summary> |
| `float[] DecodeRange(int startSample, int numSamples)` | 505 | summary> |
| `void Dispose()` | 524 |  |

#### `YamaEngine.Audio.ResampleQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioDecoderReal.cs:537`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 重采样质量 / /summary>

#### `YamaEngine.Audio.AudioStreamResampler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioDecoderReal.cs:549`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音频重采样器 - 支持线性/立方/Hermite/Sinc插值。 / 包含抗混叠低通滤波器。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double InputSampleRate` | 567 |  |
| `double OutputSampleRate` | 568 |  |
| `double Ratio` | 569 |  |
| `ResampleQuality Quality` | 570 |  |
| `AudioStreamResampler(double inputSampleRate, double outputSampleRate,` | 572 |  |
| `float[] Resample(float[] input, int channels = 1)` | 625 | summary> |
| `int ResampleBlock(float[] input, int inputFrames, float[] output, int channels)` | 777 | summary> |
| `void Reset()` | 807 |  |

### 源文件 `YamaEngine/Audio/AudioDemo.cs`

该文件 94 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Audio.AudioDemo`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/AudioDemo.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音频演示 — 生成测试音效。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AudioSampleClip CreateSineWave(float frequency, float duration, float sampleRate = 48000)` | 18 | summary> |
| `static AudioSampleClip CreateWhiteNoise(float duration, float sampleRate = 48000)` | 40 | summary> |
| `static AudioSampleClip CreateExplosionSound(float sampleRate = 48000)` | 63 | summary> |
| `static AudioSampleClip CreateTestTone(float duration = 1.0f, float sampleRate = 48000)` | 89 | summary> |

### 源文件 `YamaEngine/Audio/AudioEffectSystem.cs`

该文件 1129 行；下列 19 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Audio.AudioEffect`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:18`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频效果基类。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 21 | summary>效果名称。</summary> |
| `bool Enabled` | 24 | summary>是否启用。</summary> |
| `bool Bypassed` | 27 | summary>是否旁路 (bypass)。</summary> |
| `float WetMix` | 30 | summary>Wet/Dry 混合比 [0=全干, 1=全湿]。</summary> |
| `float Mix` | 33 | summary>干/湿混合比例 [0,1]（Effects 子命名空间兼容）。</summary> |
| `readonly Dictionary<string, float> Parameters = new()` | 36 | summary>效果参数表（按名存取，Effects 子命名空间兼容）。</summary> |
| `virtual void Process(float[] samples, int sampleRate)` | 39 | summary>效果处理 (原地修改 samples)。</summary> |
| `virtual void Reset()` | 42 | summary>重置效果内部状态。</summary> |
| `virtual void SetParameter(string name, float value)` | 45 | summary>设置参数 (按名称)。</summary> |
| `virtual float GetParameter(string name)` | 48 | summary>获取参数 (按名称)。</summary> |
| `void Dispose()` | 50 |  |
| `virtual void OnDispose()` | 55 |  |
| `void MixWetDry(float[] dry, float[] wet)` | 58 | summary>混合 Wet/Dry 信号。</summary> |

#### `YamaEngine.Audio.FilterType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>滤波器类型。</summary>

#### `YamaEngine.Audio.QMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:85`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>滤波器品质 (Q值) 模式。</summary>

#### `YamaEngine.Audio.AudioFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:97`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>双二阶滤波器 (Biquad Filter)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FilterType Type` | 100 | summary>滤波器类型。</summary> |
| `float CutoffFrequency` | 103 | summary>截止频率 (Hz)。</summary> |
| `float Q` | 106 | summary>品质因数 Q。</summary> |
| `float GainDb` | 109 | summary>增益 (dB, 用于 Shelf/Peak)。</summary> |
| `AudioFilter()` | 117 |  |
| `AudioFilter(FilterType type, float cutoff, float q = 0.707f, float gainDb = 0f)` | 119 |  |
| `override void Process(float[] samples, int sampleRate)` | 193 |  |
| `override void Reset()` | 208 |  |
| `override void SetParameter(string name, float value)` | 214 |  |
| `override float GetParameter(string name)` | 224 |  |

#### `YamaEngine.Audio.EQBand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:238`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>均衡器频段。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 241 | summary>频段名称。</summary> |
| `float Frequency` | 244 | summary>中心频率 (Hz)。</summary> |
| `float GainDb` | 247 | summary>增益 (dB)。</summary> |
| `float Q` | 250 | summary>Q 值。</summary> |
| `bool Enabled` | 253 | summary>是否启用。</summary> |
| `AudioFilter Filter` | 256 | summary>底层滤波器。</summary> |
| `void UpdateFilter()` | 258 |  |

#### `YamaEngine.Audio.AudioEQ`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:269`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>参数均衡器 (Parametric EQ)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<EQBand> Bands` | 272 | summary>均衡器频段列表。</summary> |
| `AudioEQ()` | 274 |  |
| `EQBand? GetBand(int index)` | 287 |  |
| `void AddBand(float freq, float gain = 0f, float q = 1f)` | 289 |  |
| `override void Process(float[] samples, int sampleRate)` | 296 |  |
| `override void Reset()` | 306 |  |

#### `YamaEngine.Audio.AudioCompressor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:317`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>动态范围压缩器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float ThresholdDb` | 320 | summary>阈值 (dB)。</summary> |
| `float Ratio` | 323 | summary>压缩比 (如 4:1)。</summary> |
| `float AttackTime` | 326 | summary>启动时间 (秒)。</summary> |
| `float ReleaseTime` | 329 | summary>释放时间 (秒)。</summary> |
| `float KneeDb` | 332 | summary>拐点 (dB)。</summary> |
| `float MakeupGainDb` | 335 | summary> makeup 增益 (dB)。</summary> |
| `float[]? SidechainInput` | 338 | summary>侧链输入 (null = 自侧链)。</summary> |
| `AudioCompressor()` | 342 |  |
| `override void Process(float[] samples, int sampleRate)` | 344 |  |
| `override void Reset()` | 391 |  |
| `override void SetParameter(string name, float value)` | 393 |  |

#### `YamaEngine.Audio.AudioLimiter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:412`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>砖墙限制器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CeilingDb` | 415 | summary>天花板 (dB)。</summary> |
| `float ReleaseTime` | 418 | summary>释放时间 (秒)。</summary> |
| `float InputGainDb` | 421 | summary>输入增益 (dB)。</summary> |
| `AudioLimiter()` | 425 |  |
| `override void Process(float[] samples, int sampleRate)` | 427 |  |
| `override void Reset()` | 453 |  |

#### `YamaEngine.Audio.ReverbType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:461`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>混响类型。</summary>

#### `YamaEngine.Audio.AudioReverb`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:469`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>算法混响处理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReverbType ReverbAlgorithm` | 472 | summary>混响类型。</summary> |
| `float DecayTime` | 475 | summary>衰减时间 (秒)。</summary> |
| `float PreDelay` | 478 | summary>预延迟 (秒)。</summary> |
| `float Diffusion` | 481 | summary>扩散 (0-1)。</summary> |
| `float Density` | 484 | summary>密度 (0-1)。</summary> |
| `float RoomSize` | 487 | summary>房间大小 (0-1)。</summary> |
| `float LowGain` | 490 | summary>低频增益 (0-1)。</summary> |
| `float HighCut` | 493 | summary>高频衰减 (0-1)。</summary> |
| `float ReverbGainDb` | 496 | summary>混响增益 (dB)。</summary> |
| `AudioReverb()` | 510 |  |
| `override void Process(float[] samples, int sampleRate)` | 539 |  |
| `override void Reset()` | 587 |  |

#### `YamaEngine.Audio.AudioDelay`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:600`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>延迟效果处理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DelayTime` | 603 | summary>延迟时间 (秒)。</summary> |
| `float Feedback` | 606 | summary>反馈量 (0-1)。</summary> |
| `float ReverbSend` | 609 | summary>混响量 (发送到混响的比例)。</summary> |
| `bool PingPong` | 612 | summary>乒乓模式 (左右交替)。</summary> |
| `float LowPassFrequency` | 615 | summary>低通滤波截止频率 (0 = 禁用)。</summary> |
| `AudioDelay()` | 623 |  |
| `override void Process(float[] samples, int sampleRate)` | 636 |  |
| `override void Reset()` | 668 |  |

#### `YamaEngine.Audio.AudioChorus`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:676`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>合唱效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float BaseDelay` | 679 | summary>基础延迟 (秒)。</summary> |
| `float Depth` | 682 | summary>LFO 深度 (延迟调制范围, 秒)。</summary> |
| `float Rate` | 685 | summary>LFO 速率 (Hz)。</summary> |
| `int Voices` | 688 | summary>声部数。</summary> |
| `AudioChorus()` | 695 |  |
| `override void Process(float[] samples, int sampleRate)` | 711 |  |
| `override void Reset()` | 741 |  |

#### `YamaEngine.Audio.AudioFlanger`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:749`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>镶边效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float BaseDelay` | 752 | summary>基础延迟 (秒)。</summary> |
| `float Depth` | 755 | summary>LFO 深度 (秒)。</summary> |
| `float Rate` | 758 | summary>LFO 速率 (Hz)。</summary> |
| `float Feedback` | 761 | summary>反馈量 (0-1)。</summary> |
| `AudioFlanger()` | 769 |  |
| `override void Process(float[] samples, int sampleRate)` | 781 |  |
| `override void Reset()` | 803 |  |

#### `YamaEngine.Audio.AudioPhaser`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:811`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>相位器效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Rate` | 814 | summary>LFO 速率 (Hz)。</summary> |
| `float Depth` | 817 | summary>深度 (0-1)。</summary> |
| `float Frequency` | 820 | summary>频率 (Hz, 全通滤波中心频率)。</summary> |
| `int Stages` | 823 | summary>全通级数。</summary> |
| `AudioPhaser()` | 829 |  |
| `override void Process(float[] samples, int sampleRate)` | 839 |  |
| `override void Reset()` | 867 |  |

#### `YamaEngine.Audio.DistortionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:875`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>失真类型。</summary>

#### `YamaEngine.Audio.AudioDistortion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:886`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>失真效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DistortionType DistType` | 889 | summary>失真类型。</summary> |
| `float Drive` | 892 | summary>驱动 (增益倍数)。</summary> |
| `float Tone` | 895 | summary>音调偏移 (模拟)。</summary> |
| `float Mix` | 898 | summary>干/湿混合。</summary> |
| `int BitDepth` | 901 | summary>位深度降低 (仅 BitCrusher)。</summary> |
| `AudioDistortion()` | 903 |  |
| `override void Process(float[] samples, int sampleRate)` | 905 |  |
| `override void Reset()` | 943 |  |

#### `YamaEngine.Audio.AudioPitchShifter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:951`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>变调效果 (简化相位声码器)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PitchShiftSemitones` | 954 | summary>音调偏移 (半音, 正值升调, 负值降调)。</summary> |
| `float PitchRatio` | 957 | summary>音调比率 (2.0 = 高一个八度, 0.5 = 低一个八度)。</summary> |
| `AudioPitchShifter()` | 968 |  |
| `override void Process(float[] samples, int sampleRate)` | 970 |  |
| `override void Reset()` | 998 |  |

#### `YamaEngine.Audio.EffectChainMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:1006`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>效果链连接模式。</summary>

#### `YamaEngine.Audio.AudioEffectChain`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectSystem.cs:1017`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>效果链。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1020 | summary>链名称。</summary> |
| `EffectChainMode Mode` | 1023 | summary>连接模式。</summary> |
| `List<AudioEffect> Effects` | 1026 | summary>效果列表。</summary> |
| `float SendAmount` | 1029 | summary>发送量 (仅 SendReturn 模式)。</summary> |
| `float ReturnAmount` | 1032 | summary>返回量 (仅 SendReturn 模式)。</summary> |
| `bool Enabled` | 1035 | summary>是否启用整个链。</summary> |
| `AudioEffectChain()` | 1037 |  |
| `AudioEffectChain(string name)` | 1039 |  |
| `void AddEffect(AudioEffect effect)` | 1042 | summary>添加效果。</summary> |
| `void Clear()` | 1048 | summary>清空效果链（AudioEffectsSystem 兼容）。</summary> |
| `void Add(AudioEffect effect)` | 1051 | summary>添加效果（AudioEffectsSystem 兼容）。</summary> |
| `bool RemoveEffect(AudioEffect effect)` | 1054 | summary>移除效果。</summary> |
| `void Process(float[] samples, int sampleRate)` | 1060 | summary>处理效果链。</summary> |
| `void Reset()` | 1116 | summary>重置所有效果。</summary> |
| `void Dispose()` | 1122 |  |

### 源文件 `YamaEngine/Audio/AudioEffectsSystem.cs`

该文件 1420 行；下列 26 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Text`

#### `YamaEngine.Audio.Effects.AudioEffectParameter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:44`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary> / 效果参数。带最小/最大/默认值约束，并支持由时间线驱动的自动化曲线 / （关键点线性插值）。未启用自动化时使用手动设定的 <see cref="Value"/>。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 47 | summary>参数名。</summary> |
| `float Value` | 49 | summary>当前手动值（未启用自动化时使用）。</summary> |
| `float MinValue = 0f` | 51 | summary>最小值。</summary> |
| `float MaxValue = 1f` | 53 | summary>最大值。</summary> |
| `float DefaultValue = 0f` | 55 | summary>默认值。</summary> |
| `bool IsAutomated` | 57 | summary>是否已被时间线自动化。</summary> |
| `AudioEffectParameter(string name, float value, float min = 0f, float max = 1f)` | 62 |  |
| `void SetValue(float v)` | 69 | summary>设置手动值（自动钳制到范围）。</summary> |
| `void AddAutomationPoint(float time, float value)` | 72 | summary>添加一个自动化关键点（时间秒, 数值）。</summary> |
| `void ClearAutomation()` | 79 | summary>清空自动化曲线，回到手动值。</summary> |
| `float Evaluate(float t)` | 82 | summary>在时间 t 处求值：自动化启用时取曲线值，否则取手动值。</summary> |

#### `YamaEngine.Audio.Effects.AudioEffect`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:115`
- 继承/泛型尾缀：`: YamaEngine.Audio.AudioEffect`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary> / 音效基类。所有效果器继承自此基类，实现 <see cref="Process"/> 对交错浮点 / 缓冲区进行逐帧（可逐采样）处理。处理为就地修改（in-place）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 118 | summary>效果显示名称。</summary> |
| `bool Enabled = true` | 120 | summary>是否启用（false 时直通不处理）。</summary> |
| `float Mix = 1f` | 122 | summary>干/湿混合比例 [0,1]：0=全干（原信号），1=全湿（处理后信号）。</summary> |
| `readonly Dictionary<string, AudioEffectParameter> Parameters = new()` | 124 | summary>效果参数表（按名存取，支持自动化）。</summary> |
| `float CurrentTime` | 127 | summary>当前处理时间（秒），由链/系统每帧更新，用于参数自动化求值。</summary> |
| `AudioEffect(string name)` | 129 |  |
| `AudioEffectParameter AddParam(string name, float value, float min = 0f, float max = 1f)` | 132 | summary>添加一个参数并返回引用以便链式配置。</summary> |
| `float P(string name)` | 140 | summary>获取参数当前值（考虑时间线自动化）。</summary> |
| `void SetParameter(string name, float value)` | 143 | summary>设置参数手动值。</summary> |
| `AudioEffectParameter? GetParameter(string name)` | 149 | summary>获取参数对象（用于添加自动化点）。</summary> |
| `abstract void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | 159 | summary> |
| `virtual void Prepare(int sampleRate, int channels)` | 162 | summary>采样率/声道变更时调用，用于（重新）分配延迟线、滤波器状态等。</summary> |
| `virtual void Reset()` | 165 | summary>重置内部状态（清空延迟线、包络等），用于跳转/停止。</summary> |
| `void ApplyMix(float[] buffer, float[] wet, int frameCount, int channels)` | 168 | summary>干湿混合辅助：把 wetBuffer 按 Mix 混入 buffer（buffer 原为干信号）。</summary> |

#### `YamaEngine.Audio.Effects.BiquadFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:198`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary> / 双二阶（Biquad）IIR 滤波器，Direct Form I。支持 RBJ Cookbook 全套滤波器 / 类型（低通/高通/低架/高架/峰值/陷波/全通），是均衡器与音色塑形的基础。

#### `YamaEngine.Audio.Effects.FilterType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:205`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio.Effects`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Set(FilterType type, float frequency, float sampleRate, float q = 0.707f, float gainDb = 0f)` | 208 | summary>按类型与参数重新计算系数。</summary> |
| `float Process(float x)` | 260 | summary>处理单个采样并更新状态（DF I）。</summary> |
| `void Reset()` | 268 |  |

#### `YamaEngine.Audio.Effects.CombFilter`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:272`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary>梳状滤波器（Freeverb 混响基础）。y[n]=x[n]+feedback*y[n-delay]。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CombFilter(int delaySamples)` | 280 |  |
| `void SetFeedback(float f)` | 282 |  |
| `void SetDamping(float d)` | 283 |  |
| `float Process(float input)` | 285 |  |
| `void Reset()` | 295 |  |

#### `YamaEngine.Audio.Effects.AllpassFilter`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:299`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary>全通滤波器（Freeverb 混响扩散级）。y[n]=-g*x[n]+x[n-D]+g*y[n-D]。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AllpassFilter(int delaySamples)` | 305 |  |
| `void SetFeedback(float f)` | 307 |  |
| `float Process(float input)` | 309 |  |
| `void Reset()` | 317 |  |

#### `YamaEngine.Audio.Effects.ReverbEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:329`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary> / 混响效果。支持两种模式： / * Convolution（卷积混响）：与脉冲响应 (IR) 直接卷积，真实感最高

#### `YamaEngine.Audio.Effects.ReverbMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:331`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio.Effects`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReverbEffect() : base("Reverb")` | 346 |  |
| `void SetImpulseResponse(float[] ir)` | 356 | summary>设置卷积脉冲响应（单声道 IR，将应用于所有声道）。</summary> |
| `override void Prepare(int sampleRate, int channels)` | 358 |  |
| `override void Reset()` | 380 |  |
| `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | 388 |  |

#### `YamaEngine.Audio.Effects.EqualizerEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:463`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary> / 参数均衡器。多段级联 Biquad 滤波器，支持低通/高通/低架/高架/峰值/陷波。 / /summary>

#### `YamaEngine.Audio.Effects.EQBand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:466`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary>一个 EQ 频段。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BiquadFilter.FilterType Type = BiquadFilter.FilterType.Peak` | 468 |  |
| `float Frequency = 1000f` | 469 |  |
| `float Gain = 0f;     // dB（峰值/架用）` | 470 |  |
| `float Q = 0.707f` | 471 |  |
| `bool Enabled = true` | 472 |  |
| `readonly List<EQBand> Bands = new()` | 476 | summary>频段列表（顺序即级联顺序）。</summary> |
| `EqualizerEffect() : base("Equalizer")` | 480 |  |
| `EQBand AddBand(BiquadFilter.FilterType type, float freq, float gainDb = 0f, float q = 0.707f)` | 483 | summary>添加一个频段。</summary> |
| `override void Prepare(int sampleRate, int channels)` | 490 |  |
| `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | 509 |  |
| `override void Reset()` | 527 |  |

#### `YamaEngine.Audio.Effects.CompressorEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:536`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary> / 动态压缩器。阈值/比率/启动/释放/膝盖宽度/makeup gain，dB 域增益计算。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CompressorEffect() : base("Compressor")` | 540 |  |
| `override void Prepare(int sampleRate, int channels)` | 550 |  |
| `override void Reset()` | 552 |  |
| `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | 554 |  |

#### `YamaEngine.Audio.Effects.LimiterEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:605`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary>限制器（砖墙）。保证输出不超过 Ceiling，带攻击/释放平滑。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LimiterEffect() : base("Limiter")` | 609 |  |
| `override void Prepare(int sampleRate, int channels)` | 616 |  |
| `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | 618 |  |
| `override void Reset()` | 656 |  |

#### `YamaEngine.Audio.Effects.DelayEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:662`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary> / 延迟效果。支持单延迟 / 多抽头延迟 / 反馈延迟三种模式。 / /summary>

#### `YamaEngine.Audio.Effects.DelayMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:664`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio.Effects`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DelayEffect() : base("Delay")` | 670 |  |
| `override void Prepare(int sampleRate, int channels)` | 679 |  |
| `override void Reset()` | 687 |  |
| `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | 692 |  |

#### `YamaEngine.Audio.Effects.ChorusEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:746`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary>合唱效果。多个调制延迟线（LFO）叠加，产生合奏厚度感。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ChorusEffect() : base("Chorus")` | 753 |  |
| `override void Prepare(int sampleRate, int channels)` | 761 |  |
| `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | 770 |  |
| `override void Reset()` | 810 |  |

#### `YamaEngine.Audio.Effects.FlangerEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:818`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary>镶边效果。短延迟 + LFO 调制 + 反馈，产生扫频"喷气"声。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FlangerEffect() : base("Flanger")` | 825 |  |
| `override void Prepare(int sampleRate, int channels)` | 833 |  |
| `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | 842 |  |
| `override void Reset()` | 878 |  |

#### `YamaEngine.Audio.Effects.DistortionEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:886`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary>失真效果。软削波/硬削波/折叠三种模式。</summary>

#### `YamaEngine.Audio.Effects.DistortionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:888`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Audio.Effects`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DistortionEffect() : base("Distortion")` | 890 |  |
| `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | 898 |  |

#### `YamaEngine.Audio.Effects.PitchShiftEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:939`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary> / 变调效果。相位声码器 (Phase Vocoder) 与 PSOLA 两类算法（此处实现 / 简化的相位声码器：STFT 重采样 + 相位连续修正）。改变音高保持时长。

#### `YamaEngine.Audio.Effects.PitchMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:941`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio.Effects`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PitchShiftEffect() : base("PitchShift")` | 947 |  |
| `override void Prepare(int sampleRate, int channels)` | 955 |  |
| `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | 960 |  |

#### `YamaEngine.Audio.Effects.NoiseGateEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:989`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary>噪声门。低于阈值的信号被衰减，带攻击/保持/释放时间。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NoiseGateEffect() : base("NoiseGate")` | 994 |  |
| `override void Prepare(int sampleRate, int channels)` | 1003 |  |
| `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | 1010 |  |
| `override void Reset()` | 1045 |  |

#### `YamaEngine.Audio.Effects.BitcrusherEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:1053`
- 继承/泛型尾缀：`: AudioEffect`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary>Bitcrusher。位深降低 + 采样率降低，产生复古数码效果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BitcrusherEffect() : base("Bitcrusher")` | 1058 |  |
| `override void Prepare(int sampleRate, int channels)` | 1065 |  |
| `override void Process(float[] buffer, int frameCount, int channels, int sampleRate)` | 1071 |  |
| `override void Reset()` | 1102 |  |

#### `YamaEngine.Audio.Effects.AudioSend`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:1116`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary> / 总线发送：把本总线信号按 Level 比例发送到目标辅助总线（如混响发送）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioBus Target` | 1119 | summary>目标总线。</summary> |
| `float Level = 1f` | 1121 | summary>发送电平 [0,1]。</summary> |
| `AudioSend(AudioBus target, float level = 1f)` | 1123 |  |

#### `YamaEngine.Audio.Effects.AudioEffectPreset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:1143`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary> / 效果预设。把一条效果链的配置（效果类型 + 参数值）序列化为可保存/加载的 / 文本格式，便于跨工程复用（如"大厅混响""电话声 EQ"）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Preset"` | 1146 | summary>预设名。</summary> |
| `readonly List<Entry> Entries = new()` | 1148 | summary>预设内效果条目。</summary> |

#### `YamaEngine.Audio.Effects.Entry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:1151`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary>单个效果条目：效果类型名 + 参数键值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string EffectType = ""` | 1153 |  |
| `string EffectName = ""` | 1154 |  |
| `float Mix = 1f` | 1155 |  |
| `readonly Dictionary<string, float> Parameters = new()` | 1156 |  |
| `void CaptureFrom(AudioEffectChain chain)` | 1160 | summary>从效果链捕获当前配置为预设。</summary> |
| `void ApplyTo(AudioEffectChain chain)` | 1178 | summary>把预设应用到效果链（先清空再按条目重建）。</summary> |
| `string Serialize()` | 1210 | summary>序列化为文本（每行一条效果，参数以 key=value 列出）。</summary> |
| `static AudioEffectPreset Deserialize(string text)` | 1224 | summary>从文本反序列化。</summary> |
| `void Save(string path)` | 1251 | summary>保存到文件。</summary> |
| `static AudioEffectPreset Load(string path)` | 1254 | summary>从文件加载。</summary> |

#### `YamaEngine.Audio.Effects.AudioDspSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEffectsSystem.cs:1269`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Audio.Effects`
- 源码注释摘要：summary> / 顶层 DSP 系统。管理所有 <see cref="AudioBus"/> 与其效果链，每帧执行混音： / 从 <see cref="AudioSystem"/> 拉取活跃音频实例 -> 按总线路由累加 ->

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioSystem? AudioEngine` | 1272 | summary>关联的音频系统（提供活跃实例与剪辑数据）。</summary> |
| `int SampleRate = 48000` | 1274 | summary>输出采样率。</summary> |
| `int Channels = 2` | 1276 | summary>输出声道数。</summary> |
| `int BufferFrames = 512` | 1278 | summary>每帧处理缓冲帧数。</summary> |
| `readonly Dictionary<string, AudioBus> Buses = new()` | 1281 | summary>所有总线（按名索引）。</summary> |
| `AudioBus MasterBus` | 1283 | summary>主总线。</summary> |
| `float CurrentTime` | 1286 | summary>当前播放时间（秒，用于参数自动化）。</summary> |
| `AudioDspSystem()` | 1288 |  |
| `void Attach(AudioSystem audioEngine)` | 1301 | summary>设置关联的音频系统并初始化总线效果链。</summary> |
| `AudioBus CreateBus(string name, AudioBus? output = null)` | 1308 | summary>创建或获取一条总线。</summary> |
| `void AddSend(string fromBus, string toBus, float level = 1f)` | 1318 | summary>添加发送。</summary> |
| `void SetBusVolume(string name, float volume)` | 1325 | summary>设置总线音量。</summary> |
| `void SetBusMuted(string name, bool muted)` | 1331 | summary>总线静音/取消静音。</summary> |
| `void SetBusSolo(string name, bool solo)` | 1337 | summary>总线独奏/取消独奏。</summary> |
| `void PrepareAll()` | 1343 | summary>初始化/重置所有总线的效果链与缓冲。</summary> |
| `void ResetAll()` | 1349 | summary>重置所有总线状态（延迟线、包络等）。</summary> |
| `float[] Process(float deltaTime)` | 1361 | summary> |
| `void Update(float deltaTime)` | 1418 | summary>引擎主循环每帧调用：推进时间并执行混音。</summary> |

### 源文件 `YamaEngine/Audio/AudioEngineCore.cs`

该文件 925 行；下列 15 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Threading`, `YamaEngine.Assets.Importers`

#### `YamaEngine.Audio.Middleware.AudioEngineState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEngineCore.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 音频引擎状态。 / /summary>

#### `YamaEngine.Audio.Middleware.RolloffModel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEngineCore.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 距离衰减模型。 / /summary>

#### `YamaEngine.Audio.Middleware.StreamingBufferStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEngineCore.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 流式缓冲区策略。 / /summary>

#### `YamaEngine.Audio.Middleware.AudioDevice`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEngineCore.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 音频设备信息。描述一个音频输出设备的完整属性。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string DeviceId` | 90 | summary>设备唯一标识符</summary> |
| `string Name` | 92 | summary>设备友好名称</summary> |
| `int SampleRate` | 94 | summary>默认采样率（Hz）</summary> |
| `int Channels` | 96 | summary>声道数</summary> |
| `int BufferSize` | 98 | summary>缓冲区大小（采样帧数）</summary> |
| `AudioFormat Format` | 100 | summary>首选音频格式</summary> |
| `bool IsDefault` | 102 | summary>是否为系统默认设备</summary> |
| `bool Supports3D` | 104 | summary>是否支持 3D 音频</summary> |
| `bool SupportsHRTF` | 106 | summary>是否支持 HRTF</summary> |
| `int MaxHardwareChannels` | 108 | summary>最大硬件混音通道数</summary> |
| `string DriverVersion` | 110 | summary>驱动版本信息</summary> |
| `override string ToString()` | 112 |  |

#### `YamaEngine.Audio.Middleware.DoubleStreamBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEngineCore.cs:131`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 双缓冲流式管理器。一个缓冲区用于播放，另一个用于填充新数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BufferSize` | 142 |  |
| `bool IsWriteBufferFull` | 143 |  |
| `DoubleStreamBuffer(int bufferSize)` | 145 |  |
| `float[] GetWriteBuffer(out int writeOffset)` | 153 | summary>获取当前可写入的缓冲区引用</summary> |
| `void AdvanceWrite(int samplesWritten)` | 163 | summary>报告写入的采样数</summary> |
| `bool TrySwap()` | 174 | summary>交换读写缓冲区（当写入缓冲区满时由混音线程调用）</summary> |
| `float[] GetReadBuffer()` | 189 | summary>获取当前可读取的缓冲区</summary> |
| `void Dispose()` | 192 |  |

#### `YamaEngine.Audio.Middleware.TripleStreamBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEngineCore.cs:202`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 三缓冲流式管理器。一个播放、一个解码中、一个等待。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TripleStreamBuffer(int bufferSize)` | 212 |  |
| `float[] AcquireDecodeBuffer(out int index)` | 222 | summary>获取下一个可解码的缓冲区</summary> |
| `void ReleaseDecodeBuffer(int index)` | 233 | summary>标记解码完成</summary> |
| `float[]? AcquireReadBuffer(out int index)` | 243 | summary>获取下一个可读取的缓冲区（用于播放）</summary> |
| `int BufferSize` | 259 |  |
| `void Dispose()` | 260 |  |

#### `YamaEngine.Audio.Middleware.RingStreamBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEngineCore.cs:266`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 环形缓冲区。读写指针环绕，适用于连续流式数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Capacity` | 275 |  |
| `int AvailableRead` | 276 |  |
| `int AvailableWrite` | 277 |  |
| `RingStreamBuffer(int capacity)` | 279 |  |
| `int Write(float[] source, int offset, int count)` | 286 | summary>写入数据到环形缓冲区</summary> |
| `int Read(float[] dest, int offset, int count)` | 302 | summary>从环形缓冲区读取数据</summary> |
| `void Clear()` | 318 | summary>清空缓冲区</summary> |
| `void Dispose()` | 328 |  |

#### `YamaEngine.Audio.Middleware.IAudioDecoder`

- 类别：`public interface`
- 声明位置：`YamaEngine/Audio/AudioEngineCore.cs:338`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 音频解码器接口。支持 WAV/Vorbis/MP3 等格式的解码。 / /summary>

#### `YamaEngine.Audio.Middleware.AudioDecodeInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEngineCore.cs:363`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 音频解码元信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SampleRate` | 366 | summary>采样率</summary> |
| `int Channels` | 368 | summary>声道数</summary> |
| `int TotalFrames` | 370 | summary>总帧数</summary> |
| `int BitRate` | 372 | summary>比特率（bps）</summary> |
| `float Duration` | 374 | summary>时长（秒）</summary> |
| `AudioFormat Format` | 376 | summary>原始格式</summary> |

#### `YamaEngine.Audio.Middleware.WavDecoder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEngineCore.cs:382`
- 继承/泛型尾缀：`: IAudioDecoder`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / WAV 解码器。解析 WAV 文件头并解码 PCM 数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioFormat SupportedFormat` | 384 |  |
| `bool Open(string filePath)` | 392 |  |
| `AudioDecodeInfo GetInfo()` | 403 |  |
| `int Decode(float[] output, int maxFrames)` | 414 |  |
| `bool Seek(int frame)` | 427 |  |
| `void Close()` | 434 |  |
| `void Dispose()` | 435 |  |

#### `YamaEngine.Audio.Middleware.VorbisDecoder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEngineCore.cs:441`
- 继承/泛型尾缀：`: IAudioDecoder`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / Vorbis 解码器。解码 Ogg Vorbis 格式音频。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioFormat SupportedFormat` | 443 |  |
| `bool Open(string filePath)` | 450 |  |
| `AudioDecodeInfo GetInfo()` | 457 |  |
| `int Decode(float[] output, int maxFrames)` | 468 |  |
| `bool Seek(int frame)` | 474 |  |
| `void Close()` | 481 |  |
| `void Dispose()` | 482 |  |

#### `YamaEngine.Audio.Middleware.Mp3Decoder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEngineCore.cs:488`
- 继承/泛型尾缀：`: IAudioDecoder`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / MP3 解码器。解码 MP3 格式音频。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioFormat SupportedFormat` | 490 |  |
| `bool Open(string filePath)` | 497 |  |
| `AudioDecodeInfo GetInfo()` | 504 |  |
| `int Decode(float[] output, int maxFrames)` | 515 |  |
| `bool Seek(int frame)` | 520 |  |
| `void Close()` | 527 |  |
| `void Dispose()` | 528 |  |

#### `YamaEngine.Audio.Middleware.Audio3DSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEngineCore.cs:538`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 3D 音频全局设置。控制多普勒、距离衰减、HRTF 等参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DopplerFactor` | 541 | summary>多普勒效应系数 (0=禁用, 1=真实, >1=增强)</summary> |
| `float SpeedOfSound` | 543 | summary>声音传播速度（m/s），默认 343</summary> |
| `float DistanceFactor` | 545 | summary>距离单位因子 (1 unit = X meters)</summary> |
| `RolloffModel DefaultRolloffModel` | 547 | summary>默认距离衰减模型</summary> |
| `bool EnableHRTF` | 549 | summary>是否启用 HRTF</summary> |
| `bool EnablePropagationDelay` | 551 | summary>是否启用传播延迟模拟</summary> |
| `float CalculateDopplerPitch(` | 556 | summary> |
| `float CalculateDistanceAttenuation(float distance, float minDist, float maxDist)` | 578 | summary> |
| `float CalculatePropagationDelay(float distance)` | 601 | summary> |

#### `YamaEngine.Audio.Middleware.AudioEngineConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEngineCore.cs:615`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 音频引擎配置。控制引擎初始化和运行时行为。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MasterVolume` | 618 | summary>主音量 (0~2)</summary> |
| `Audio3DSettings Settings3D` | 620 | summary>3D 音频设置</summary> |
| `int MaxVirtualVoices` | 622 | summary>虚拟声源上限</summary> |
| `int MaxRealVoices` | 624 | summary>真实发声通道上限</summary> |
| `int StreamingBufferSize` | 626 | summary>流式缓冲区大小（采样帧数）</summary> |
| `StreamingBufferStrategy StreamingStrategy` | 628 | summary>流式缓冲区策略</summary> |
| `int DecodeThreadCount` | 630 | summary>解码线程数</summary> |
| `int SampleRate` | 632 | summary>输出采样率</summary> |
| `int OutputChannels` | 634 | summary>输出声道数</summary> |
| `int MixBufferSize` | 636 | summary>混音缓冲区大小（采样帧数）</summary> |
| `int MixBufferCount` | 638 | summary>混音缓冲区数量</summary> |
| `long MemoryPoolSize` | 640 | summary>内存池大小（字节）</summary> |
| `int MaxConcurrentStreams` | 642 | summary>最大同时流式读取数</summary> |
| `bool EnableVirtualization` | 644 | summary>启用虚拟化</summary> |
| `bool EnableStats` | 646 | summary>启用性能统计</summary> |

#### `YamaEngine.Audio.Middleware.AudioEngineCore`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEngineCore.cs:657`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / yama引擎音频中间件核心。FMOD/Wwise 级别的音频引擎单例。 / 管理设备枚举、解码线程、流式缓冲区、3D 设置、虚拟声源等。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AudioEngineCore Instance` | 663 | summary>全局单例</summary> |
| `event Action<AudioEngineState, AudioEngineState>? OnStateChanged` | 684 | summary>引擎状态变化</summary> |
| `event Action? OnDeviceListChanged` | 686 | summary>设备列表变化</summary> |
| `event Action<string>? OnBufferUnderrun` | 688 | summary>缓冲区下溢</summary> |
| `AudioEngineState State` | 691 |  |
| `AudioEngineConfig Config` | 692 |  |
| `Audio3DSettings Settings3D` | 693 |  |
| `AudioDevice? CurrentDevice` | 694 |  |
| `IReadOnlyList<AudioDevice> Devices` | 695 |  |
| `float MasterVolume` | 697 |  |
| `bool Initialize()` | 712 | summary>使用默认配置初始化引擎</summary> |
| `bool Initialize(AudioEngineConfig config)` | 718 | summary>使用自定义配置初始化引擎</summary> |
| `void Shutdown()` | 749 | summary>关闭引擎，释放所有资源</summary> |
| `void Start()` | 775 | summary>启动混音循环</summary> |
| `void Pause()` | 793 | summary>暂停引擎</summary> |
| `void Resume()` | 802 | summary>恢复引擎</summary> |
| `IReadOnlyList<AudioDevice> EnumerateDevices()` | 846 | summary>枚举系统音频输出设备</summary> |
| `bool SwitchDevice(string deviceId)` | 870 | summary>切换音频输出设备</summary> |
| `void Update(float deltaTime)` | 882 | summary>每帧从游戏主线程调用</summary> |
| `void Set3DSettings(float dopplerFactor, float speedOfSound, float distanceFactor)` | 891 | summary>设置全局 3D 音频参数</summary> |
| `void SetRolloffModel(RolloffModel model)` | 899 | summary>设置默认衰减模型</summary> |
| `void Dispose()` | 915 |  |

### 源文件 `YamaEngine/Audio/AudioEventSystem.cs`

该文件 897 行；下列 15 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Audio.AudioEventPlaybackMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEventSystem.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>事件重放模式。</summary>

#### `YamaEngine.Audio.AudioEventPriority`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEventSystem.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>事件优先级。</summary>

#### `YamaEngine.Audio.AudioParameterType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEventSystem.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>事件参数类型。</summary>

#### `YamaEngine.Audio.AudioEventInstanceState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEventSystem.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>事件实例播放状态。</summary>

#### `YamaEngine.Audio.AudioEventParameter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEventSystem.cs:75`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>事件参数定义 (模板)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 78 | summary>参数名称。</summary> |
| `string ParameterId` | 81 | summary>参数 ID。</summary> |
| `AudioParameterType Type` | 84 | summary>参数类型。</summary> |
| `float MinValue` | 87 | summary>最小值 (Float/Int)。</summary> |
| `float MaxValue` | 90 | summary>最大值 (Float/Int)。</summary> |
| `float DefaultValue` | 93 | summary>默认值。</summary> |
| `Dictionary<string, int> LabelValues` | 96 | summary>标签值 (Switch 类型)。</summary> |
| `void AddLabel(string label, int value)` | 99 | summary>添加 Switch 标签。</summary> |
| `int GetLabelValue(string label)` | 105 | summary>获取 Switch 标签值。</summary> |

#### `YamaEngine.Audio.CurveInterpolationType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioEventSystem.cs:116`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>曲线插值类型。</summary>

#### `YamaEngine.Audio.CurvePoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Audio/AudioEventSystem.cs:130`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>曲线控制点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float X` | 133 | summary>X 值 (输入参数)。</summary> |
| `float Y` | 135 | summary>Y 值 (输出值)。</summary> |
| `CurvePoint(float x, float y)` | 137 |  |

#### `YamaEngine.Audio.AudioParameterCurve`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEventSystem.cs:145`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>参数 -> 值曲线映射 (距离衰减 / 速度->音高等)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 148 | summary>曲线名称。</summary> |
| `List<CurvePoint> Points` | 151 | summary>控制点列表 (按 X 排序)。</summary> |
| `CurveInterpolationType Interpolation` | 154 | summary>插值类型。</summary> |
| `float OutputMin` | 157 | summary>Y 轴范围最小。</summary> |
| `float OutputMax` | 160 | summary>Y 轴范围最大。</summary> |
| `AudioParameterCurve()` | 162 |  |
| `AudioParameterCurve(string name)` | 164 |  |
| `void AddPoint(float x, float y)` | 173 | summary>添加控制点。</summary> |
| `float Evaluate(float input)` | 180 | summary>根据输入值计算曲线输出。</summary> |

#### `YamaEngine.Audio.AudioSwitch`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEventSystem.cs:222`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>离散开关 (如 SurfaceType: Concrete/Wood/Metal)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 225 | summary>开关名称。</summary> |
| `string SwitchId` | 228 | summary>开关 ID。</summary> |
| `int CurrentValue` | 231 | summary>当前状态值。</summary> |
| `Dictionary<string, int> States` | 234 | summary>所有可能的标签/值。</summary> |
| `event Action<AudioSwitch, int, int>? OnStateChanged` | 237 | summary>状态变更回调。</summary> |
| `AudioSwitch(string name = "")` | 239 |  |
| `void AddState(string label, int value)` | 245 | summary>添加状态。</summary> |
| `void SetValue(int value)` | 251 | summary>设置当前状态。</summary> |
| `void SetLabel(string label)` | 259 | summary>通过标签设置状态。</summary> |
| `int GetLabelValue(string label)` | 266 | summary>通过标签获取值。</summary> |

#### `YamaEngine.Audio.AudioCueEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Audio/AudioEventSystem.cs:277`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>Cue 中的单个声音条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SoundName` | 280 | summary>声音名称/ID。</summary> |
| `float Weight` | 282 | summary>权重 (用于随机加权)。</summary> |
| `float MinDelay` | 284 | summary>最小延迟 (秒)。</summary> |
| `float MaxDelay` | 286 | summary>最大延迟 (秒)。</summary> |
| `AudioCueEntry(string soundName, float weight = 1f, float minDelay = 0f, float maxDelay = 0f)` | 288 |  |

#### `YamaEngine.Audio.AudioCue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEventSystem.cs:298`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>Cue：多个 Sound 的播放列表 (随机/序列) + 过渡。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 301 | summary>Cue 名称。</summary> |
| `List<AudioCueEntry> Entries` | 304 | summary>播放列表条目。</summary> |
| `AudioEventPlaybackMode PlaybackMode` | 307 | summary>播放模式。</summary> |
| `float CrossfadeTime` | 310 | summary>交叉淡入淡出时间 (秒)。</summary> |
| `int LastPlayedIndex` | 313 | summary>上一次播放的索引 (用于 RandomNoRepeat)。</summary> |
| `int SequenceIndex` | 316 | summary>当前序列位置 (用于 Sequence)。</summary> |
| `void AddEntry(string soundName, float weight = 1f, float minDelay = 0f, float maxDelay = 0f)` | 323 | summary>添加条目。</summary> |
| `string SelectNextSound(Random? random = null)` | 329 | summary>根据播放模式选择下一个声音。</summary> |
| `void Reset()` | 407 | summary>重置播放状态。</summary> |

#### `YamaEngine.Audio.AudioEvent3DProperties`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEventSystem.cs:421`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>3D 空间属性模板。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinDistance` | 424 | summary>最小距离 (1.0 以内不衰减)。</summary> |
| `float MaxDistance` | 427 | summary>最大距离 (衰减到 0)。</summary> |
| `float InnerConeAngle` | 430 | summary>内锥角度 (度)。</summary> |
| `float OuterConeAngle` | 433 | summary>外锥角度 (度)。</summary> |
| `float OuterConeVolume` | 436 | summary>外锥音量 (0 = 静音)。</summary> |
| `AudioParameterCurve? AttenuationCurve` | 439 | summary>衰减曲线。</summary> |
| `bool Is3D` | 442 | summary>是否启用 3D 空间化。</summary> |

#### `YamaEngine.Audio.AudioEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEventSystem.cs:446`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频事件描述模板 (类似 FMOD Event Description)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EventId` | 451 | summary>事件 ID。</summary> |
| `string Name` | 454 | summary>事件名称。</summary> |
| `string Guid` | 457 | summary>事件 GUID。</summary> |
| `AudioEventPriority Priority` | 460 | summary>事件优先级。</summary> |
| `int MaxInstances` | 463 | summary>最大并发实例数 (0 = 不限制)。</summary> |
| `bool VirtualizeOldest` | 466 | summary>超出并发时的行为 (true = 虚拟化 oldest, false = 拒绝新实例)。</summary> |
| `float DefaultVolume` | 469 | summary>默认音量。</summary> |
| `float DefaultPitch` | 472 | summary>默认音调。</summary> |
| `AudioEventPlaybackMode PlaybackMode` | 475 | summary>播放模式。</summary> |
| `AudioCue? Cue` | 478 | summary>Cue (播放列表)。</summary> |
| `List<AudioEventParameter> Parameters` | 481 | summary>参数列表 (模板)。</summary> |
| `AudioEvent3DProperties SpatialProperties` | 484 | summary>3D 空间属性。</summary> |
| `string BusName` | 487 | summary>所属总线名称。</summary> |
| `string BankName` | 490 | summary>所属资源库名称。</summary> |
| `AudioEvent()` | 492 |  |
| `AudioEventParameter AddParameter(string name, AudioParameterType type,` | 498 | summary>添加参数。</summary> |
| `AudioEventInstance CreateInstance()` | 515 | summary>创建运行时实例。</summary> |
| `AudioEventParameter? FindParameter(string name)` | 521 | summary>查找参数 (按名称)。</summary> |

#### `YamaEngine.Audio.AudioEventInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEventSystem.cs:535`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：29
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频事件运行时实例。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int InstanceId` | 540 | summary>实例 ID。</summary> |
| `AudioEvent Event` | 543 | summary>所属事件模板。</summary> |
| `AudioEventInstanceState State` | 546 | summary>当前状态。</summary> |
| `float Volume` | 549 | summary>音量。</summary> |
| `float Pitch` | 552 | summary>音调。</summary> |
| `Vector3 Position` | 555 | summary>3D 位置。</summary> |
| `Vector3 Velocity` | 558 | summary>3D 速度。</summary> |
| `string? CurrentCueSound` | 561 | summary>当前播放的 Sound 名称 (来自 Cue)。</summary> |
| `int CurrentCueIndex` | 564 | summary>当前 Cue 索引。</summary> |
| `AudioVoice? Voice` | 573 | summary>底层 Voice。</summary> |
| `bool IsDisposed` | 576 | summary>是否已释放。</summary> |
| `DateTime CreatedTime` | 579 | summary>创建时间。</summary> |
| `event Action<AudioEventInstance>? OnCompleted` | 582 | summary>事件完成回调。</summary> |
| `event Action<AudioEventInstance>? OnStarted` | 584 | summary>事件启动回调。</summary> |
| `event Action<AudioEventInstance, AudioEventInstanceState, AudioEventInstanceState>? OnStateChanged` | 586 | summary>状态变化回调。</summary> |
| `AudioEventInstance(AudioEvent audioEvent)` | 591 |  |
| `void Play()` | 618 | summary>开始播放。</summary> |
| `void Stop()` | 636 | summary>停止播放。</summary> |
| `void Pause()` | 646 | summary>暂停播放。</summary> |
| `void Resume()` | 658 | summary>恢复播放。</summary> |
| `void SetParameter(string name, float value)` | 670 | summary>设置参数值。</summary> |
| `float GetParameter(string name)` | 681 | summary>获取参数值。</summary> |
| `void SetSwitch(string switchName, string label)` | 687 | summary>设置 Switch 状态。</summary> |
| `AudioCue? GetCurrentCue()` | 697 | summary>获取当前 Cue (只读访问)。</summary> |
| `AudioEventInstanceState GetPlaybackState()` | 700 | summary>获取播放状态。</summary> |
| `void Virtualize()` | 703 | summary>虚拟化此实例。</summary> |
| `void Devirtualize()` | 715 | summary>取消虚拟化。</summary> |
| `void Update(float deltaTime)` | 727 | summary>每帧更新。</summary> |
| `void Dispose()` | 747 |  |

#### `YamaEngine.Audio.AudioEventManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioEventSystem.cs:761`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频事件管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void RegisterEvent(AudioEvent audioEvent)` | 778 | summary>注册事件模板。</summary> |
| `void RegisterSwitch(AudioSwitch audioSwitch)` | 784 | summary>注册开关。</summary> |
| `void SetGlobalParameter(string name, float value)` | 790 | summary>设置全局参数值。</summary> |
| `float GetGlobalParameter(string name)` | 796 | summary>获取全局参数值。</summary> |
| `AudioEvent? GetEvent(string name)` | 802 | summary>按名称获取事件模板。</summary> |
| `AudioSwitch? GetSwitch(string name)` | 808 | summary>按名称获取开关。</summary> |
| `AudioEventInstance? TriggerEvent(string eventName)` | 814 | summary>触发事件 (创建并播放实例)。</summary> |
| `void Update(float deltaTime)` | 831 | summary>每帧更新所有活跃实例。</summary> |
| `void StopAll()` | 846 | summary>停止所有活跃实例。</summary> |
| `int ActiveInstanceCount` | 857 | summary>获取当前活跃实例数。</summary> |
| `void Dispose()` | 885 |  |

### 源文件 `YamaEngine/Audio/AudioMixer.cs`

该文件 153 行；下列 12 个类型声明。

#### `YamaEngine.Audio.AudioBusType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioMixer.cs:3`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`

#### `YamaEngine.Audio.AudioCurveType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioMixer.cs:4`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`

#### `YamaEngine.Audio.AudioFilterType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioMixer.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`

#### `YamaEngine.Audio.AudioChannel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioMixer.cs:6`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`

#### `YamaEngine.Audio.AudioSpatialization`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioMixer.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`

#### `YamaEngine.Audio.AudioCulling`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioMixer.cs:8`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`

#### `YamaEngine.Audio.AudioClipData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Audio/AudioMixer.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name, FilePath; public float Duration, SampleRate` | 12 |  |
| `int Channels; public float[]? Samples` | 13 |  |
| `bool IsStreaming, IsLooping, Is3D` | 14 |  |
| `float PreloadedSeconds = 2f` | 15 |  |
| `AudioClipData()` | 16 |  |

#### `YamaEngine.Audio.AudioSourceConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Audio/AudioMixer.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id; public AudioClipData? Clip` | 21 |  |
| `float Volume = 1f, Pitch = 1f, Pan = 0f` | 22 |  |
| `bool Loop, PlayOnAwake, Mute` | 23 |  |
| `float MinDistance = 1f, MaxDistance = 500f, Rolloff = 1f` | 24 |  |
| `AudioSpatialization Spatialization = AudioSpatialization.Simple3D` | 25 |  |
| `AudioCulling Culling = AudioCulling.DistanceCull` | 26 |  |
| `AudioBusType Bus = AudioBusType.SFX` | 27 |  |
| `int Priority = 128` | 28 |  |
| `float DopplerLevel = 1f, Spread, ConeInner, ConeOuter, ConeOuterVolume = 1f` | 29 |  |
| `Vector3 Position, Velocity` | 30 |  |
| `AudioSourceConfig()` | 31 |  |

#### `YamaEngine.Audio.AudioSourceInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixer.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioSourceConfig Config; public bool IsPlaying, IsPaused, IsStopped = true` | 36 |  |
| `float PlaybackTime, CurrentVolume, CurrentPitch` | 37 |  |
| `Vector3 Position, Velocity` | 38 |  |
| `int ActiveVoices` | 39 |  |
| `float FadeTarget = 1f, FadeTime, FadeTimer` | 40 |  |
| `AudioFilterType Filter; public float FilterFreq = 22000, FilterQ = 0.707f` | 41 |  |
| `void Play()` | 45 |  |
| `void Stop()` | 46 |  |
| `void Pause()` | 47 |  |
| `void Resume()` | 48 |  |
| `void FadeTo(float target, float time)` | 49 |  |
| `bool IsFinished` | 50 |  |

#### `YamaEngine.Audio.Audio3DSpatializer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixer.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void SetListener(Vector3 pos, Vector3 fwd, Vector3 up)` | 61 |  |
| `(float attenuation, float pan) Calculate3D(Vector3 sourcePos)` | 64 |  |
| `float CalculateDoppler(Vector3 sourceVel, Vector3 listenerVel, float soundSpeed = 343f)` | 79 |  |

#### `YamaEngine.Audio.StreamingAudioManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixer.cs:88`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ActiveStreams` | 95 |  |
| `long TotalStreamedBytes` | 96 |  |
| `void RegisterStreamingClip(string name, string filePath, float duration, int channels = 2)` | 98 |  |
| `AudioClipData? GetClip(string name)` | 104 |  |
| `float[] StreamChunk(string name, int chunkIndex, int chunkSize)` | 106 |  |

#### `YamaEngine.Audio.VoiceChatManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixer.cs:116`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsActive` | 124 |  |
| `bool IsMuted` | 125 |  |
| `bool IsDeafened` | 126 |  |
| `float MicVolume` | 127 |  |
| `int SampleRate` | 128 |  |
| `short[] ProcessMicInput(short[] rawInput)` | 130 |  |
| `void EnqueueRemoteFrame(short[] frame)` | 144 |  |
| `short[] GetNextFrame()` | 146 |  |
| `int PendingFrames` | 151 |  |
| `void Clear()` | 152 |  |

### 源文件 `YamaEngine/Audio/AudioMixerReal.cs`

该文件 947 行；下列 12 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Audio.IAudioEffect`

- 类别：`public interface`
- 声明位置：`YamaEngine/Audio/AudioMixerReal.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音频效果器接口 - 所有效果器实现此接口 / /summary>

#### `YamaEngine.Audio.SendType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioMixerReal.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 发送类型: Pre-Fader(推子前发送)或Post-Fader(推子后发送) / /summary>

#### `YamaEngine.Audio.AudioSendReturn`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixerReal.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 发送/返回 - 辅助总线发送量与返回量。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TargetBusName` | 51 |  |
| `double SendLevel` | 52 |  |
| `double ReturnLevel` | 53 |  |
| `SendType Type` | 54 |  |
| `AudioSendReturn(string targetBusName, double sendLevel = 0.0,` | 56 |  |

#### `YamaEngine.Audio.LevelMeter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixerReal.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 电平表 - 峰值表、RMS表、LUFS表(EBU R128响度测量)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double PeakLevel` | 101 |  |
| `double PeakLevelDb` | 102 |  |
| `double RmsLevel` | 103 |  |
| `double RmsLevelDb` | 104 |  |
| `double LufsLevel` | 105 |  |
| `double PeakHoldDb` | 106 |  |
| `LevelMeter(double sampleRate = 44100.0)` | 108 |  |
| `void SetSampleRate(double sampleRate)` | 134 |  |
| `void Process(float[] buffer, int channels)` | 144 | summary> |
| `void Reset()` | 247 |  |
| `static double LinearToDb(double linear)` | 264 |  |
| `static double DbToLinear(double db)` | 270 |  |

#### `YamaEngine.Audio.BusType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioMixerReal.cs:283`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 总线类型 / /summary>

#### `YamaEngine.Audio.AudioMixerBus`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixerReal.cs:293`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 混音总线 - 接收多个通道的输入, 混合后应用总线效果, 路由到下一级。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 295 |  |
| `BusType Type` | 296 |  |
| `double Volume` | 297 |  |
| `double VolumeDb` | 298 |  |
| `bool Mute` | 299 |  |
| `bool Solo` | 300 |  |
| `string OutputBusName` | 301 |  |
| `AudioEffectChain EffectChain` | 302 |  |
| `LevelMeter Meter` | 303 |  |
| `Limiter BusLimiter` | 304 |  |
| `AudioMixerBus(string name, BusType type, int channels = 2, double sampleRate = 44100.0)` | 310 |  |
| `void ClearInput()` | 326 |  |
| `void MixIn(float[] source, int numFrames, double gain)` | 334 | summary> |
| `void Process(int numFrames, float[] outputBuffer)` | 349 | summary> |
| `float[] GetOutput(int numFrames)` | 391 | summary>获取总线输出(不处理, 直接返回输入缓冲引用)</summary> |
| `void Reset()` | 396 |  |

#### `YamaEngine.Audio.AudioMixerChannel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixerReal.cs:413`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 混音通道 - 单个音频源的混音通道。 / 包含音量/声像/静音/独奏/效果链/输入源/输出目标/峰值表/RMS表/限制器。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 415 |  |
| `double Volume` | 416 |  |
| `double VolumeDb` | 417 |  |
| `double Pan` | 418 |  |
| `bool Mute` | 419 |  |
| `bool Solo` | 420 |  |
| `string OutputBusName` | 421 |  |
| `AudioEffectChain EffectChain` | 422 |  |
| `LevelMeter Meter` | 423 |  |
| `List<AudioSendReturn> Sends` | 424 |  |
| `Func<int, int, float[]> InputSource` | 427 |  |
| `int InputChannels` | 428 |  |
| `Limiter ChannelLimiter` | 431 |  |

#### `YamaEngine.Audio.PanLaw`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioMixerReal.cs:434`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PanLaw PanMode` | 435 |  |
| `AudioMixerChannel(string name, int inputChannels = 2, double sampleRate = 44100.0)` | 439 |  |
| `(double leftGain, double rightGain) GetPanGains()` | 459 | summary> |
| `void Process(float[] outputBuffer, int numFrames, int outputChannels)` | 480 | summary> |
| `void Reset()` | 550 |  |

#### `YamaEngine.Audio.AudioMixerReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixerReal.cs:565`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 真实音频混音器 - 通道管理/总线管理/路由/混音处理。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioMixerBus MasterBus` | 577 |  |
| `IReadOnlyDictionary<string, AudioMixerChannel> Channels` | 578 |  |
| `IReadOnlyDictionary<string, AudioMixerBus> Buses` | 579 |  |
| `int OutputChannels` | 580 |  |
| `double SampleRate` | 581 |  |
| `AudioMixerReal(int outputChannels = 2, double sampleRate = 44100.0)` | 583 |  |
| `AudioMixerBus CreateBus(string name, BusType type)` | 611 |  |
| `AudioMixerChannel CreateChannel(string name, int inputChannels = 2)` | 618 |  |
| `AudioMixerChannel GetChannel(string name)` | 625 |  |
| `AudioMixerBus GetBus(string name)` | 630 |  |
| `void RemoveChannel(string name)` | 635 |  |
| `void RemoveBus(string name)` | 640 |  |
| `void Process(float[] outputBuffer, int numFrames)` | 663 | summary> |
| `double GetMasterPeakDb()` | 761 | summary> |
| `double GetMasterLufs()` | 769 | summary> |
| `double GetBusRmsDb(string busName)` | 777 | summary> |
| `void Reset()` | 784 |  |
| `void SetSampleRate(double sampleRate)` | 792 |  |

#### `YamaEngine.Audio.BiquadEffectAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixerReal.cs:809`
- 继承/泛型尾缀：`: IAudioEffect`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / Biquad滤波器效果适配器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 812 |  |
| `bool Enabled` | 813 |  |
| `BiquadEffectAdapter(BiquadType type, double frequency, double q, double gainDb, int channels, double sampleRate)` | 815 |  |
| `void Process(float[] buffer, int channels)` | 825 |  |
| `void Reset()` | 838 |  |

#### `YamaEngine.Audio.CompressorEffectAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixerReal.cs:847`
- 继承/泛型尾缀：`: IAudioEffect`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 压缩器效果适配器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 850 |  |
| `bool Enabled` | 851 |  |
| `CompressorEffectAdapter(double threshold, double ratio, double attack, double release,` | 853 |  |
| `void Process(float[] buffer, int channels)` | 868 |  |
| `void Reset()` | 881 |  |

#### `YamaEngine.Audio.ReverbEffectAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixerReal.cs:890`
- 继承/泛型尾缀：`: IAudioEffect`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 混响效果适配器 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 895 |  |
| `bool Enabled` | 896 |  |
| `ReverbEffectAdapter(double roomSize, double damping, double wet, double dry,` | 898 |  |
| `void Process(float[] buffer, int channels)` | 911 |  |
| `void Reset()` | 942 |  |

### 源文件 `YamaEngine/Audio/AudioMixerSystem.cs`

该文件 800 行；下列 12 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Audio.Effects`

#### `YamaEngine.Audio.EffectInsertPoint`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioMixerSystem.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>效果插入位置。</summary>

#### `YamaEngine.Audio.AudioBusEffectSlot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixerSystem.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>总线效果槽位，用于挂载效果处理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index` | 33 | summary>槽位索引。</summary> |
| `EffectInsertPoint InsertPoint` | 36 | summary>插入位置 (前级/后级)。</summary> |
| `object? Effect` | 39 | summary>效果处理器实例 (可从 AudioEffectSystem 中创建)。</summary> |
| `bool Enabled` | 42 | summary>是否启用。</summary> |
| `bool Bypassed` | 45 | summary>是否旁路此效果。</summary> |
| `float WetLevel` | 48 | summary>效果混合量 (Wet/Dry) [0,1]。</summary> |

#### `YamaEngine.Audio.AudioBus`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioMixerSystem.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：41
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>混音总线，类似 FMOD Bus / Wwise Bus。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AudioBus Master` | 61 |  |
| `static AudioBus Music` | 62 |  |
| `static AudioBus Voice` | 63 |  |
| `static AudioBus Ambient` | 64 |  |
| `static AudioBus UI` | 65 |  |
| `static AudioBus SFX` | 66 |  |
| `int BusId` | 69 | summary>总线唯一 ID。</summary> |
| `string Name` | 72 | summary>总线名称。</summary> |
| `float Volume` | 75 | summary>总线音量 [0, inf)，1.0 为原始。</summary> |
| `float Pitch` | 78 | summary>总线音调系数。</summary> |
| `float Pan` | 81 | summary>声像位置 [-1(左), 0(中), 1(右)]。</summary> |
| `bool Muted` | 84 | summary>是否静音。</summary> |
| `bool Soloed` | 87 | summary>是否独奏。</summary> |
| `bool EffectsBypassed` | 90 | summary>是否旁路效果链。</summary> |
| `AudioBus? ParentBus` | 93 | summary>父总线 (null 表示挂接到 MasterBus)。</summary> |
| `List<AudioBus> ChildBuses` | 96 | summary>子总线列表。</summary> |
| `List<AudioBusEffectSlot> PreEffects` | 99 | summary>前级效果链。</summary> |
| `List<AudioBusEffectSlot> PostEffects` | 102 | summary>后级效果链。</summary> |
| `int ActiveVoiceCount` | 105 | summary>当前通过此总线的活跃 Voice 数。</summary> |
| `float LeftLevel` | 108 | summary>VU 表 (左右声道峰值, 范围 [0,1])。</summary> |
| `float RightLevel` | 109 |  |
| `float RmsLevelDb` | 112 | summary>RMS 响度 (分贝)。</summary> |
| `float[]? SpectrumData` | 115 | summary>频谱数据 (FFT 输出，最近一帧)。</summary> |
| `int SpectrumResolution` | 118 | summary>频谱分辨率 (FFT 大小)。</summary> |
| `float GetEffectiveVolume()` | 121 | summary>最终输出增益 (含父链级联)。</summary> |
| `AudioBus AddChildBus(string name)` | 134 | summary>添加子总线。</summary> |
| `AudioBusEffectSlot AddEffect(EffectInsertPoint point, object effect)` | 142 | summary>添加效果到指定位置。</summary> |
| `bool RemoveEffect(AudioBusEffectSlot slot)` | 158 | summary>移除指定效果。</summary> |
| `AudioBus? Output` | 171 | summary>输出到下级总线（null 表示挂到 Master）。</summary> |
| `List<AudioSend> Sends` | 174 | summary>辅助发送列表（信号按比例发送到目标总线）。</summary> |
| `bool Solo` | 177 | summary>当前总线是否独奏。</summary> |
| `bool HasValue` | 180 | summary>兼容旧代码：本类型非空值类型，Exists/HasValue 语义由字段是否为空表达。</summary> |
| `AudioBus Value` | 182 | summary>返回自身（兼容旧枚举式取值写法）。</summary> |
| `override string ToString()` | 185 | summary>以总线名作为字符串标识。</summary> |
| `void Prepare(int sampleRate, int channels)` | 188 | summary>初始化总线效果链状态（分配本帧混音缓冲）。</summary> |
| `void Reset()` | 195 | summary>重置总线状态（延迟线、包络、混音缓冲等）。</summary> |
| `void ClearMixBuffer()` | 201 | summary>清空本帧混合缓冲（保留效果链尾音）。</summary> |
| `void Accumulate(float[] chunk, int frameCount, int channels)` | 207 | summary>将一段采样块叠加累加进本总线混音缓冲。</summary> |
| `void Process(float currentTime, int sampleRate, out float[] output, int frameCount, int channels, bool anySolo)` | 215 | summary>处理本总线（应用音量/独奏/发送），输出混音结果。</summary> |
| `AudioBus()` | 236 |  |
| `AudioBus(string name) : this()` | 241 |  |

#### `YamaEngine.Audio.MasterBus`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixerSystem.cs:252`
- 继承/泛型尾缀：`: AudioBus`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>主输出总线，混音树的根节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DeviceVolume` | 255 | summary>设备输出音量 (系统级)。</summary> |
| `float SystemVolume` | 258 | summary>系统主音量 (用户设置)。</summary> |
| `float GetFinalOutputVolume()` | 261 | summary>最终输出增益 = Volume * DeviceVolume * SystemVolume。</summary> |
| `float MasterLeft` | 267 | summary>主 VU 表左声道。</summary> |
| `float MasterRight` | 270 | summary>主 VU 表右声道。</summary> |
| `float[]? MasterSpectrum` | 273 | summary>主频谱。</summary> |
| `bool Clipping` | 276 | summary>削波指示。</summary> |
| `MasterBus() : base("Master")` | 278 |  |
| `void MixDown(float[] outputBuffer, int channels, int sampleRate)` | 281 | summary>混合所有子总线的输出到最终缓冲。</summary> |

#### `YamaEngine.Audio.AudioBusGroupType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioMixerSystem.cs:308`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>预设总线分组类型。</summary>

#### `YamaEngine.Audio.AudioBusGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixerSystem.cs:320`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>总线分组管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioMixer Mixer` | 325 | summary>所属混音器。</summary> |
| `AudioBus? GetBus(AudioBusGroupType type)` | 328 | summary>获取指定类型的总线。</summary> |
| `void CreateStandardGroups(MasterBus master)` | 334 | summary>创建标准分组 (Music/SFX/Ambience/Voice/UI/Physics)。</summary> |
| `AudioBus AddCustomGroup(string name, MasterBus master)` | 354 | summary>添加自定义分组。</summary> |
| `AudioBusGroup(AudioMixer mixer)` | 361 |  |

#### `YamaEngine.Audio.SnapshotTransitionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioMixerSystem.cs:372`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>快照过渡类型。</summary>

#### `YamaEngine.Audio.MixerSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixerSystem.cs:385`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>混音快照，保存某一时刻所有总线状态用于快速切换/过渡。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 388 | summary>快照名称。</summary> |
| `Dictionary<int, float> BusVolumes` | 391 | summary>总线 ID -> 音量映射。</summary> |
| `Dictionary<int, float> BusPitches` | 394 | summary>总线 ID -> 音调映射。</summary> |
| `Dictionary<int, Dictionary<int, Dictionary<string, float>>> EffectParameters` | 397 | summary>总线 ID -> 效果参数映射 (效果索引 -> 参数名 -> 值)。</summary> |
| `SnapshotTransitionType TransitionType` | 400 | summary>过渡类型。</summary> |
| `float TransitionDuration` | 403 | summary>过渡时长 (秒)。</summary> |
| `void Capture(AudioMixer mixer)` | 406 | summary>从当前混音状态捕获快照。</summary> |
| `void Apply(AudioMixer mixer)` | 414 | summary>将快照应用到混音器。</summary> |

#### `YamaEngine.Audio.DuckState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioMixerSystem.cs:443`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>避让状态。</summary>

#### `YamaEngine.Audio.AudioDucker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixerSystem.cs:452`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>自动避让 (Audio Ducking)，语音触发时自动降低音乐/环境音等。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 455 | summary>避让器名称。</summary> |
| `AudioBus? TargetBus` | 458 | summary>目标总线 (被避让的总线)。</summary> |
| `AudioBus? TriggerBus` | 461 | summary>触发总线 (触发射避让的总线，如 Voice)。</summary> |
| `float TargetVolume` | 464 | summary>目标降低音量 (0 = 完全静音, 0.5 = 降低50%)。</summary> |
| `float AttackTime` | 467 | summary>攻击时间 (秒, 下降)。</summary> |
| `float HoldTime` | 470 | summary>保持时间 (秒, 最低音量持续时间)。</summary> |
| `float ReleaseTime` | 473 | summary>释放时间 (秒, 恢复)。</summary> |
| `int TriggerThreshold` | 476 | summary>触发阈值 (触发总线活跃 Voice 数 > 此值时触发)。</summary> |
| `DuckState State` | 479 | summary>当前避让状态。</summary> |
| `float CurrentProgress` | 485 | summary>当前避让进度 [0,1]。</summary> |
| `bool IsDucking` | 488 | summary>是否正在避让。</summary> |
| `void Update(float deltaTime)` | 491 | summary>每帧更新避让逻辑。</summary> |
| `void Reset()` | 542 | summary>重置避让器。</summary> |

#### `YamaEngine.Audio.VUMeter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixerSystem.cs:563`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>VU 表分析器，计算峰值和 RMS。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PeakL` | 566 | summary>左声道峰值 [0,1]。</summary> |
| `float PeakR` | 569 | summary>右声道峰值 [0,1]。</summary> |
| `float Rms` | 572 | summary>RMS 响度 (线性) [0,1]。</summary> |
| `float RmsDb` | 575 | summary>RMS 响度 (分贝)。</summary> |
| `float PeakDecay` | 578 | summary>峰值衰减速度 (每秒)。</summary> |
| `void Analyze(float[] samples, int channels)` | 581 | summary>分析一段 PCM 采样数据。</summary> |
| `void Reset()` | 607 | summary>重置。</summary> |

#### `YamaEngine.Audio.AudioMixer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioMixerSystem.cs:622`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>混音器，管理总线树、快照、避让、侧链。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MasterBus RootBus` | 625 | summary>根总线 (主输出)。</summary> |
| `AudioBusGroup Groups` | 628 | summary>总线分组。</summary> |
| `List<AudioDucker> Duckers` | 637 | summary>避让器列表。</summary> |
| `VUMeter MasterVU` | 640 | summary>VU 表 (主总线)。</summary> |
| `SpectrumAnalyzer MasterSpectrum` | 643 | summary>频谱分析器 (主总线)。</summary> |
| `bool IsTransitioning` | 651 | summary>是否正在过渡快照。</summary> |
| `AudioMixer()` | 653 |  |
| `void InitializeStandardGroups()` | 661 | summary>初始化标准总线分组。</summary> |
| `AudioBus? FindBus(int busId)` | 668 | summary>按 ID 查找总线。</summary> |
| `AudioBus? FindBusByName(string name)` | 674 | summary>按名称查找总线。</summary> |
| `MixerSnapshot SaveSnapshot(string name)` | 683 | summary>保存快照。</summary> |
| `bool LoadSnapshot(string name)` | 692 | summary>加载并应用快照 (瞬间切换)。</summary> |
| `bool TransitionToSnapshot(string name, float duration, SnapshotTransitionType type)` | 700 | summary>加载快照并渐变过渡。</summary> |
| `AudioDucker AddDucker(string name, AudioBus target, AudioBus trigger,` | 713 | summary>添加避让器。</summary> |
| `void Update(float deltaTime)` | 731 | summary>每帧更新混音器。</summary> |
| `void ProcessMix(float[] outputBuffer, int channels, int sampleRate)` | 752 | summary>执行混音处理 (收集所有 Voice 输出并混合到最终缓冲)。</summary> |
| `void Dispose()` | 770 |  |

### 源文件 `YamaEngine/Audio/AudioSoundSystem.cs`

该文件 550 行；下列 11 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Assets.Importers`

#### `YamaEngine.Audio.Middleware.MWAudioSoundType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSoundSystem.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 声音类型。 / /summary>

#### `YamaEngine.Audio.Middleware.MWAudioSoundMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSoundSystem.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 声音加载模式。 / /summary>

#### `YamaEngine.Audio.Middleware.MWCurveType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSoundSystem.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 衰减曲线类型。 / /summary>

#### `YamaEngine.Audio.Middleware.MWDistanceCurve`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSoundSystem.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 距离衰减曲线。支持线性/对数/自定义采样点插值。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MWCurveType CurveType` | 79 | summary>曲线类型</summary> |
| `List<(float Distance, float Volume)> ControlPoints` | 82 | summary>自定义采样点列表 (距离, 音量系数)</summary> |
| `MWDistanceCurve(MWCurveType type = MWCurveType.Logarithmic)` | 85 | summary>设置预设曲线类型</summary> |
| `void AddPoint(float distance, float volume)` | 121 | summary>添加控制点</summary> |
| `float Evaluate(float distance)` | 128 | summary>根据距离计算衰减值 (0~1)</summary> |

#### `YamaEngine.Audio.Middleware.MWConeSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSoundSystem.cs:164`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 锥角设置。定义方向性声源的内外锥角。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float InnerAngle` | 167 | summary>内锥角（度数），范围内音量不变</summary> |
| `float OuterAngle` | 169 | summary>外锥角（度数），范围外音量衰减到 OutsideVolume</summary> |
| `float OutsideVolume` | 171 | summary>外锥角外音量系数</summary> |
| `float CalculateConeFactor(float angleDegrees)` | 174 | summary>根据角度计算锥角音量因子</summary> |

#### `YamaEngine.Audio.Middleware.MWAudio3DProperties`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSoundSystem.cs:186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 3D 声音属性。定义声音的空间化参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinDistance` | 189 | summary>最小距离（在此范围内音量不随距离衰减）</summary> |
| `float MaxDistance` | 191 | summary>最大距离（超出此距离声音完全静音）</summary> |
| `MWDistanceCurve AttenuationCurve` | 193 | summary>自定义距离衰减曲线</summary> |
| `MWConeSettings ConeSettings` | 195 | summary>锥角设置</summary> |
| `float DopplerFactor` | 197 | summary>多普勒系数 (0=禁用, 1=真实)</summary> |
| `float Directionality` | 199 | summary>方向性因子 (0=全向, 1=完全定向)</summary> |
| `bool Is3D` | 201 | summary>是否启用 3D</summary> |
| `bool EnableAirAbsorption` | 203 | summary>是否启用空气吸收</summary> |
| `float AirAbsorptionFactor` | 205 | summary>空气吸收系数</summary> |
| `float CalculateVolume(float distance)` | 208 | summary>根据距离计算最终音量</summary> |

#### `YamaEngine.Audio.Middleware.MWAudioSound`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSoundSystem.cs:234`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / yama引擎音频中间件声音定义。 / 类似 FMOD Sound / Wwise Sound，描述一个声音资源的所有属性。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 237 | summary>声音唯一标识</summary> |
| `string Name` | 239 | summary>声音名称</summary> |
| `string FilePath` | 241 | summary>文件路径</summary> |
| `AudioFormat Format` | 243 | summary>音频格式</summary> |
| `MWAudioSoundType SoundType` | 245 | summary>声音类型</summary> |
| `MWAudioSoundMode LoadMode` | 247 | summary>加载模式</summary> |
| `MWAudio3DProperties Properties3D` | 250 | summary>3D 属性</summary> |
| `float DefaultVolume` | 253 | summary>默认音量 (0~2)</summary> |
| `float DefaultPitch` | 255 | summary>默认音调 (0.1~4.0)</summary> |
| `int DefaultPriority` | 257 | summary>默认优先级 (0~255)</summary> |
| `bool Looping` | 259 | summary>是否循环</summary> |
| `int MinLoopCount` | 261 | summary>最小/最大循环次数（0=无限）</summary> |
| `int MaxLoopCount` | 262 |  |
| `string TargetBusName` | 265 | summary>目标总线名称</summary> |
| `int SampleRate` | 270 | summary>采样率</summary> |
| `int Channels` | 272 | summary>声道数</summary> |
| `int TotalFrames` | 274 | summary>总采样帧数</summary> |
| `float Duration` | 276 | summary>时长（秒）</summary> |
| `long FileSize` | 278 | summary>文件大小（字节）</summary> |
| `bool IsLoaded` | 283 | summary>是否已加载</summary> |
| `bool IsLoading` | 285 | summary>是否正在加载</summary> |
| `int RefCount` | 287 | summary>引用计数</summary> |
| `event Action<MWAudioSound>? OnLoaded` | 290 | summary>加载完成回调</summary> |
| `event Action<MWAudioSound>? OnUnloaded` | 292 | summary>卸载回调</summary> |
| `void AddRef()` | 297 | summary>增加引用</summary> |
| `bool Release()` | 300 | summary>减少引用，返回是否可释放</summary> |
| `long EstimateMemoryUsage()` | 309 | summary>估算内存占用（字节）</summary> |
| `override string ToString()` | 314 |  |

#### `YamaEngine.Audio.Middleware.MWAudioSoundRegistry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSoundSystem.cs:326`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 声音注册表。管理所有已注册的声音定义。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 334 | summary>已注册声音数</summary> |
| `void Register(MWAudioSound sound)` | 337 | summary>注册声音</summary> |
| `MWAudioSound? GetByName(string name)` | 355 | summary>按名称获取声音</summary> |
| `MWAudioSound? GetById(Guid id)` | 362 | summary>按 ID 获取声音</summary> |
| `List<MWAudioSound> GetByBus(string busName)` | 369 | summary>获取指定总线的所有声音</summary> |
| `bool Unregister(string name)` | 376 | summary>注销声音</summary> |
| `List<MWAudioSound> GetAll()` | 391 | summary>获取所有声音</summary> |

#### `YamaEngine.Audio.Middleware.MWPreloadStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSoundSystem.cs:405`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 预加载策略。 / /summary>

#### `YamaEngine.Audio.Middleware.MWPreloadEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSoundSystem.cs:418`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 预加载项。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MWAudioSound Sound` | 421 | summary>声音定义</summary> |
| `MWPreloadStrategy Strategy` | 423 | summary>加载策略</summary> |
| `int Priority` | 425 | summary>优先级</summary> |
| `bool IsLoaded` | 427 | summary>是否已加载</summary> |
| `long EstimatedMemory` | 429 | summary>预估内存</summary> |

#### `YamaEngine.Audio.Middleware.MWPreloadPool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSoundSystem.cs:435`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio.Middleware`
- 源码注释摘要：summary> / 预加载池。管理常驻内存的热门音效，支持预加载策略和内存上限。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long MemoryBudget` | 444 | summary>内存预算（字节）</summary> |
| `long MemoryUsed` | 451 | summary>已用内存</summary> |
| `float MemoryUtilization` | 453 | summary>内存利用率</summary> |
| `void Add(MWAudioSound sound, MWPreloadStrategy strategy = MWPreloadStrategy.Immediate, int priority = 100)` | 456 | summary>添加预加载声音</summary> |
| `bool Remove(string soundName)` | 478 | summary>移除预加载声音</summary> |
| `bool HasMemoryFor(long bytes)` | 492 | summary>检查是否有足够内存</summary> |
| `void ProcessPreloads()` | 498 | summary>执行预加载（根据策略）</summary> |
| `void Clear()` | 521 | summary>清除所有预加载</summary> |
| `long EvictToBudget()` | 532 | summary>强制卸载最低优先级的已加载项以释放内存</summary> |

### 源文件 `YamaEngine/Audio/AudioSource.cs`

该文件 97 行；下列 2 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Audio.AudioSource`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioSource.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 活跃音频源 — 表示一个正在播放的声音实例。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioSampleClip? Clip` | 16 |  |
| `Vector3 Position` | 17 |  |
| `float Volume = 1.0f` | 18 |  |
| `float Pitch = 1.0f` | 19 |  |
| `bool Is3D = true` | 20 |  |
| `bool Loop = false` | 21 |  |
| `int PlayTime` | 24 |  |
| `bool ReadSamples(float[] outputBuffer, int frames, int channels)` | 30 | summary> |

#### `YamaEngine.Audio.AudioSampleClip`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioSource.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音频片段（基于浮点采样）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 91 |  |
| `float[] Samples = Array.Empty<float>()` | 92 |  |
| `int SampleRate = 48000` | 93 |  |
| `int Channels = 1` | 94 |  |
| `float Duration` | 95 |  |

### 源文件 `YamaEngine/Audio/AudioSpatialReal.cs`

该文件 1158 行；下列 10 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Audio.HRTFConvolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialReal.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / HRTF卷积器 - 使用分区卷积(Overlap-Save)进行FFT加速的双耳卷积。 / output[n] = sum(h[k] * input[n-k])

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HRTFData CurrentHRTF` | 39 |  |
| `HRTFConvolver(int blockSize = 256, int sampleRate = 44100)` | 41 |  |
| `void SetHRTF(HRTFData hrtf)` | 60 | summary> |
| `void Process(float[] input, float[] leftOutput, float[] rightOutput)` | 121 | summary> |
| `void Reset()` | 199 |  |

#### `YamaEngine.Audio.DistanceAttenuation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialReal.cs:219`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 距离衰减 - 根据声源距离计算增益。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AttenuationModel Model` | 221 |  |
| `double ReferenceDistance` | 222 |  |
| `double MaxDistance` | 223 |  |
| `double RolloffFactor` | 224 |  |
| `List<(double distance, double gain)> CustomCurve` | 227 | summary>自定义衰减曲线: key=距离, value=增益(0~1)</summary> |
| `DistanceAttenuation()` | 229 |  |
| `double ComputeGain(double distance)` | 237 | summary> |

#### `YamaEngine.Audio.DopplerEffectReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialReal.cs:297`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 多普勒效应 - 声源与听众相对运动导致音高变化。 / pitch = soundSpeed / (soundSpeed + relativeVelocity)

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const double SoundSpeed = 343.2; // m/s (20°C空气中)` | 299 |  |
| `double DopplerFactor` | 301 |  |
| `double MaxPitchShift` | 302 |  |
| `DopplerEffectReal()` | 311 |  |
| `double ComputePitchRatio(` | 325 | summary> |
| `double GetCurrentPitch()` | 370 |  |
| `void Reset()` | 372 |  |

#### `YamaEngine.Audio.AirAbsorption`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialReal.cs:388`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 空气吸收 - 高频随距离衰减，受温度和湿度影响。 / 使用随距离调整截止频率的低通滤波器模拟。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Temperature` | 390 |  |
| `double Humidity` | 391 |  |
| `double MaxDistance` | 392 |  |
| `AirAbsorption(double sampleRate = 44100.0)` | 398 |  |
| `void SetDistance(double distance)` | 410 | summary> |
| `double Process(double sample)` | 430 |  |
| `void ProcessBuffer(float[] buffer)` | 435 |  |
| `void Reset()` | 440 |  |

#### `YamaEngine.Audio.AudioOcclusion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialReal.cs:454`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音频遮挡 - 检测声源到听众之间是否有障碍物，应用低通滤波。 / 遮蔽(部分遮挡)考虑衍射和边缘绕射。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double OcclusionFactor` | 456 |  |
| `double MinCutoff` | 457 |  |
| `double MaxCutoff` | 458 |  |
| `AudioOcclusion(double sampleRate = 44100.0)` | 464 |  |
| `void SetOcclusion(double factor)` | 477 | summary> |
| `double Process(double sample)` | 490 |  |
| `void ProcessBuffer(float[] buffer)` | 499 |  |
| `void Reset()` | 505 |  |

#### `YamaEngine.Audio.ConvolutionReverb`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialReal.cs:520`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 卷积混响 - 使用分区卷积(Overlap-Save)进行FFT加速。 / 每段N点FFT→频域乘法→IFFT→重叠相加。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Wet` | 534 |  |
| `double Dry` | 535 |  |
| `ConvolutionReverb(int blockSize = 512, double sampleRate = 44100.0)` | 537 |  |
| `void LoadImpulseResponse(float[] ir)` | 559 | summary> |
| `void Process(float[] input, float[] output)` | 602 | summary> |
| `void Reset()` | 668 |  |

#### `YamaEngine.Audio.AlgorithmicReverb`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialReal.cs:685`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 算法混响 - Schroeder-Moorer风格。 / Comb滤波器并联(延迟+反馈+低通) + Allpass串联(扩散)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double RoomSize` | 707 |  |
| `double Damping` | 708 |  |
| `double WetLevel` | 709 |  |
| `double DryLevel` | 710 |  |
| `double Width` | 711 |  |
| `AlgorithmicReverb(double sampleRate = 44100.0)` | 713 |  |
| `void SetPreDelay(double seconds)` | 764 |  |
| `double Process(double input)` | 773 | summary> |
| `void ProcessStereo(float[] inputLeft, float[] inputRight,` | 799 | summary> |
| `void ProcessBuffer(float[] buffer)` | 841 |  |
| `void Reset()` | 847 |  |

#### `YamaEngine.Audio.ChannelConfiguration`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSpatialReal.cs:863`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 声道配置 / /summary>

#### `YamaEngine.Audio.ChannelMapper`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/AudioSpatialReal.cs:876`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 声道映射器 - 单声道→立体声, 立体声→5.1, 5.1→立体声下混, 7.1, Ambisonics。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int CH_FRONT_LEFT = 0` | 879 |  |
| `const int CH_FRONT_RIGHT = 1` | 880 |  |
| `const int CH_FRONT_CENTER = 2` | 881 |  |
| `const int CH_LOW_FREQ = 3;   // LFE` | 882 |  |
| `const int CH_BACK_LEFT = 4` | 883 |  |
| `const int CH_BACK_RIGHT = 5` | 884 |  |
| `const int CH_SIDE_LEFT = 6` | 885 |  |
| `const int CH_SIDE_RIGHT = 7` | 886 |  |
| `static void MonoToStereo(float[] mono, float[] stereoLeft, float[] stereoRight)` | 894 | summary> |
| `static void StereoToMono(float[] left, float[] right, float[] mono)` | 907 | summary> |
| `static void StereoToSurround51(float[] left, float[] right,` | 918 | summary> |
| `static void Surround51ToStereo(float[] fl, float[] fr, float[] fc, float[] lfe,` | 938 | summary> |
| `static void Surround71ToStereo(float[] fl, float[] fr, float[] fc, float[] lfe,` | 959 | summary> |
| `static void Remap(float[][] input, int inputChannels,` | 979 | summary> |

#### `YamaEngine.Audio.SpatialAudioProcessor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialReal.cs:1005`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 空间音频处理器 - 整合HRTF、距离衰减、多普勒、空气吸收、遮挡和混响。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HRTFConvolver HRTF` | 1007 |  |
| `DistanceAttenuation DistanceAtten` | 1008 |  |
| `DopplerEffectReal Doppler` | 1009 |  |
| `AirAbsorption AirAbsorb` | 1010 |  |
| `AudioOcclusion Occlusion` | 1011 |  |
| `AlgorithmicReverb Reverb` | 1012 |  |
| `SpatialAudioProcessor(double sampleRate = 44100.0)` | 1028 |  |
| `void SetSourcePosition(double x, double y, double z)` | 1043 |  |
| `void SetSourceVelocity(double vx, double vy, double vz)` | 1048 |  |
| `void SetListenerPosition(double x, double y, double z)` | 1053 |  |
| `void SetListenerVelocity(double vx, double vy, double vz)` | 1058 |  |
| `void Process(float[] input, float[] outputLeft, float[] outputRight, double dt)` | 1066 | summary> |
| `void Reset()` | 1146 |  |

### 源文件 `YamaEngine/Audio/AudioSpatialSystem.cs`

该文件 785 行；下列 16 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Audio.DistanceAttenuationModel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>距离衰减模型类型。</summary>

#### `YamaEngine.Audio.HRTFMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>HRTF 空间化模式。</summary>

#### `YamaEngine.Audio.AudioPropagationType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:44`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>声音传播路径类型。</summary>

#### `YamaEngine.Audio.Audio3DSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:61`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>3D 空间化设置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DistanceAttenuationModel AttenuationModel` | 64 | summary>距离衰减模型。</summary> |
| `float MinDistance` | 67 | summary>最小距离 (此距离内不衰减)。</summary> |
| `float MaxDistance` | 70 | summary>最大距离 (此距离外衰减到 0)。</summary> |
| `float RolloffFactor` | 73 | summary>滚降因子 (衰减速度倍率)。</summary> |
| `float InnerConeAngle` | 76 | summary>扩散角/内锥 (度)。</summary> |
| `float OuterConeAngle` | 79 | summary>外锥 (度)。</summary> |
| `float OuterConeVolume` | 82 | summary>外锥音量 (0 = 静音)。</summary> |
| `AudioParameterCurve? CustomCurve` | 85 | summary>自定义衰减曲线。</summary> |
| `float DopplerFactor` | 88 | summary>多普勒因子 (0 = 禁用, 1 = 真实, >1 = 夸张)。</summary> |
| `float SpeedOfSound` | 91 | summary>速度参考值 (声速 m/s)。</summary> |
| `HRTFMode HrtfMode` | 94 | summary>HRTF 模式。</summary> |
| `float CalculateAttenuation(float distance)` | 97 | summary>根据距离计算衰减增益。</summary> |

#### `YamaEngine.Audio.AudioListener`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:124`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频监听者，代表"耳朵"位置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ListenerId` | 129 | summary>监听者 ID。</summary> |
| `string Name` | 132 | summary>监听者名称。</summary> |
| `Vector3 Position` | 135 | summary>世界空间位置。</summary> |
| `Quaternion Rotation` | 138 | summary>监听者朝向四元数。</summary> |
| `Vector3 Forward` | 141 | summary>前方向。</summary> |
| `Vector3 Up` | 144 | summary>上方向。</summary> |
| `Vector3 Velocity` | 147 | summary>速度。</summary> |
| `Vector3 Right` | 150 | summary>右方向 (计算属性)。</summary> |
| `float Gain` | 153 | summary>增益。</summary> |
| `bool IsActive` | 156 | summary>是否激活。</summary> |
| `AudioListener()` | 158 |  |
| `void SetOrientation(Vector3 forward, Vector3 up)` | 164 | summary>设置朝向 (通过前向量和上向量)。</summary> |
| `Vector3 WorldToLocal(Vector3 worldPos)` | 171 | summary>将世界坐标转换为监听者局部坐标。</summary> |
| `Vector3 GetDirectionTo(Vector3 sourcePosition)` | 180 | summary>计算声源到监听者的方向 (归一化)。</summary> |
| `float GetDistanceTo(Vector3 sourcePosition)` | 186 | summary>计算声源到监听者的距离。</summary> |

#### `YamaEngine.Audio.AudioObstruction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:197`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>障碍物信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsObstructed` | 200 | summary>是否被遮挡。</summary> |
| `float OcclusionFactor` | 203 | summary>遮挡因子 [0 = 完全遮挡, 1 = 无遮挡]。</summary> |
| `int HitCount` | 206 | summary>遮挡次数 (射线穿过多少个障碍物)。</summary> |
| `float AbsorptionCoefficient` | 209 | summary>材质吸收系数 (每次遮挡吸收多少)。</summary> |
| `float CalculateAttenuation()` | 212 | summary>计算最终遮挡衰减。</summary> |
| `delegate bool AudioRaycastDelegate(Vector3 from, Vector3 to, out AudioObstruction obstruction)` | 224 | summary>遮挡检测委托 (由物理引擎/碰撞系统实现)。</summary> |

#### `YamaEngine.Audio.AudioOcclusionSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:227`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频遮挡系统，基于射线检测计算遮挡因子。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioRaycastDelegate? RaycastCallback` | 230 | summary>射线检测回调 (由外部物理引擎注入)。</summary> |
| `float MaxRayDistance` | 233 | summary>最大射线检测距离。</summary> |
| `bool Enabled` | 236 | summary>是否启用遮挡系统。</summary> |
| `int UpdateFrequency` | 239 | summary>遮挡更新频率 (每帧/每N帧)。</summary> |
| `AudioObstruction TestOcclusion(Vector3 sourcePos, Vector3 listenerPos)` | 244 | summary>检测两个点之间的遮挡。</summary> |
| `void OnFrameUpdate()` | 268 | summary>每帧更新计数器。</summary> |
| `bool ShouldUpdateThisFrame()` | 274 | summary>是否应该在此帧更新遮挡检测。</summary> |

#### `YamaEngine.Audio.AudioReverbPreset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:285`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>混响预设参数 (EAX/EFX 风格)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 288 | summary>预设名称。</summary> |
| `float RoomSize` | 291 | summary>房间大小 (0-100)。</summary> |
| `float DecayTime` | 294 | summary>衰减时间 (秒)。</summary> |
| `float PreDelay` | 297 | summary>预延迟 (秒)。</summary> |
| `float Diffusion` | 300 | summary>扩散 (0-100)。</summary> |
| `float Density` | 303 | summary>密度 (0-100)。</summary> |
| `float LowFrequencyGain` | 306 | summary>低频增益 (dB)。</summary> |
| `float HighFrequencyCuttoff` | 309 | summary>高频衰减 (dB)。</summary> |
| `float LowFrequencyCuttoff` | 312 | summary>低频衰减 (dB)。</summary> |
| `float ReflectionsGain` | 315 | summary>早期反射增益。</summary> |
| `float LateReverbGain` | 318 | summary>晚期混响增益。</summary> |
| `float ReflectionsDelay` | 321 | summary>早期反射延迟。</summary> |
| `float LateReverbDelay` | 324 | summary>晚期混响延迟。</summary> |
| `float EchoTime` | 327 | summary>回声密度。</summary> |
| `float EchoDepth` | 330 | summary>回声深度。</summary> |
| `float AirAbsorption` | 333 | summary>空气吸收。</summary> |
| `float RoomRolloff` | 336 | summary>房间滚降。</summary> |
| `static AudioReverbPreset Off` | 341 | summary>创建关闭 (无混响) 预设。</summary> |
| `static AudioReverbPreset SmallRoom` | 344 | summary>小房间。</summary> |
| `static AudioReverbPreset LargeRoom` | 347 | summary>大房间。</summary> |
| `static AudioReverbPreset Hall` | 350 | summary>大厅。</summary> |
| `static AudioReverbPreset Corridor` | 353 | summary>走廊。</summary> |
| `static AudioReverbPreset Cave` | 356 | summary>山洞。</summary> |
| `static AudioReverbPreset Forest` | 359 | summary>森林。</summary> |
| `static AudioReverbPreset Underwater` | 362 | summary>水下。</summary> |
| `static AudioReverbPreset MetalPipe` | 365 | summary>金属管道。</summary> |

#### `YamaEngine.Audio.ReverbZoneShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:389`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>混响区域形状。</summary>

#### `YamaEngine.Audio.AudioReverbZone`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:396`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>混响区域：进入/离开时自动切换混响预设。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ZoneId` | 401 | summary>区域 ID。</summary> |
| `string Name` | 404 | summary>区域名称。</summary> |
| `ReverbZoneShape Shape` | 407 | summary>区域形状。</summary> |
| `Vector3 Position` | 410 | summary>区域中心位置。</summary> |
| `Vector3 Size` | 413 | summary>区域范围 (Box: 半尺寸, Sphere: 半径)。</summary> |
| `AudioReverbPreset ReverbPreset` | 416 | summary>区域内混响预设。</summary> |
| `float TransitionTime` | 419 | summary>过渡时间 (秒)。</summary> |
| `int Priority` | 422 | summary>优先级 (重叠区域时高优先级覆盖)。</summary> |
| `float ActiveFactor` | 425 | summary>当前活跃度 (0-1 混合过渡)。</summary> |
| `bool ContainsPoint(Vector3 point)` | 428 | summary>是否包含指定点。</summary> |
| `float CalculateTransitionFactor(Vector3 point)` | 439 | summary>计算点到区域的过渡因子 (用于平滑过渡)。</summary> |
| `void UpdateTransition(float deltaTime, float targetFactor)` | 446 | summary>更新过渡。</summary> |
| `AudioReverbZone()` | 470 |  |

#### `YamaEngine.Audio.DopplerEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:481`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>多普勒效应处理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DopplerFactor` | 484 | summary>多普勒因子 (0=禁用, 1=真实, >1=夸张)。</summary> |
| `float SpeedOfSound` | 487 | summary>声速参考值 (m/s)。</summary> |
| `float CalculateFrequencyShift(Vector3 sourcePos, Vector3 sourceVel,` | 490 | summary>计算多普勒频率偏移系数 (返回值乘以原始音调)。</summary> |

#### `YamaEngine.Audio.AudioPropagationPath`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:517`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>声音传播路径信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioPropagationType Type` | 520 | summary>路径类型。</summary> |
| `List<Vector3> PathPoints` | 523 | summary>路径点列表 (从源到监听者)。</summary> |
| `float TotalLength` | 526 | summary>路径总长度。</summary> |
| `float Delay` | 529 | summary>传播延迟 (秒)。</summary> |
| `float Gain` | 532 | summary>路径增益 (含衰减)。</summary> |
| `float Absorption` | 535 | summary>路径上反射材质吸收系数。</summary> |

#### `YamaEngine.Audio.AudioPropagation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:539`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>声音传播系统，计算直达/反射/衍射路径。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxReflections` | 542 | summary>最大反射次数。</summary> |
| `int MaxDiffractions` | 545 | summary>最大衍射次数。</summary> |
| `int MaxPaths` | 548 | summary>最大路径数。</summary> |
| `bool EnableReflections` | 551 | summary>是否启用反射路径。</summary> |
| `bool EnableDiffractions` | 554 | summary>是否启用衍射路径。</summary> |
| `List<AudioPropagationPath> CalculatePaths(` | 557 | summary>计算从声源到监听者的所有传播路径。</summary> |

#### `YamaEngine.Audio.SpatializationResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:607`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>3D 空间化处理结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Distance` | 610 | summary>声源到监听者距离。</summary> |
| `float VolumeFactor` | 612 | summary>总音量系数 [0,1]。</summary> |
| `float PitchFactor` | 614 | summary>音调系数。</summary> |
| `float Pan` | 616 | summary>声像 [-1(左),0(中),1(右)]。</summary> |
| `float LowpassCutoff` | 618 | summary>低通截止频率 (Hz)，用于遮挡/距离。</summary> |
| `float ReverbSend` | 620 | summary>混响发送量 [0,1]。</summary> |
| `bool Occluded` | 622 | summary>是否被遮挡。</summary> |
| `float DirectivityFactor` | 624 | summary>方向性因子 [0,1]。</summary> |
| `float AzimuthRad` | 626 | summary>相对监听者前向的方位角 (弧度)。</summary> |
| `float ElevationRad` | 628 | summary>俯仰角 (弧度)。</summary> |
| `float LeftGain` | 631 | summary>左声道增益。</summary> |
| `float RightGain` | 634 | summary>右声道增益。</summary> |
| `float DistanceGain` | 637 | summary>距离衰减增益。</summary> |
| `float OcclusionGain` | 640 | summary>遮挡衰减增益。</summary> |
| `float DopplerPitch` | 643 | summary>多普勒音调偏移。</summary> |
| `float ConeGain` | 646 | summary>扩散角/锥角增益。</summary> |
| `float FinalLeft` | 649 | summary>最终左/右输出。</summary> |
| `float FinalRight` | 650 |  |

#### `YamaEngine.Audio.AudioSpatializer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:654`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>空间化处理器 (HRTF/平移/衰减/遮挡)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Audio3DSettings Settings` | 657 | summary>全局 3D 设置。</summary> |
| `DopplerEffect Doppler` | 660 | summary>多普勒效应处理器。</summary> |
| `AudioOcclusionSystem Occlusion` | 663 | summary>遮挡系统。</summary> |
| `AudioPropagation Propagation` | 666 | summary>传播系统。</summary> |
| `SpatializationResult Spatialize(` | 669 | summary>计算声源的完整空间化结果。</summary> |

#### `YamaEngine.Audio.AudioReverbZoneManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSpatialSystem.cs:738`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>混响区域管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<AudioReverbZone> Zones` | 741 | summary>所有混响区域。</summary> |
| `AudioReverbPreset CurrentPreset` | 744 | summary>当前活跃的混响预设 (混合后)。</summary> |
| `void AddZone(AudioReverbZone zone)` | 747 | summary>添加区域。</summary> |
| `bool RemoveZone(AudioReverbZone zone)` | 753 | summary>移除区域。</summary> |
| `void Update(Vector3 listenerPosition, float deltaTime)` | 759 | summary>更新所有区域，计算当前监听者所在区域。</summary> |

### 源文件 `YamaEngine/Audio/AudioStreamingSystem.cs`

该文件 772 行；下列 12 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.Assets.Importers`

#### `YamaEngine.Audio.StreamingBufferStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioStreamingSystem.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>流式缓冲策略。</summary>

#### `YamaEngine.Audio.StreamSourceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioStreamingSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>流式源类型。</summary>

#### `YamaEngine.Audio.StreamState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioStreamingSystem.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>流式状态。</summary>

#### `YamaEngine.Audio.NetworkStreamProtocol`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioStreamingSystem.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>网络流协议。</summary>

#### `YamaEngine.Audio.RingBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioStreamingSystem.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>环形缓冲区实现。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Capacity` | 74 | summary>缓冲区容量 (采样数)。</summary> |
| `int AvailableRead` | 77 | summary>当前可用数据量。</summary> |
| `int AvailableWrite` | 80 | summary>剩余可写空间。</summary> |
| `bool IsEmpty` | 83 | summary>是否为空。</summary> |
| `bool IsFull` | 86 | summary>是否已满。</summary> |
| `RingBuffer(int capacity)` | 88 |  |
| `int Write(float[] data, int offset, int count)` | 95 | summary>写入数据到缓冲区，返回实际写入量。</summary> |
| `int Read(float[] output, int offset, int count)` | 113 | summary>从缓冲区读取数据，返回实际读取量。</summary> |
| `void Clear()` | 130 | summary>清空缓冲区。</summary> |

#### `YamaEngine.Audio.AudioStream`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Audio/AudioStreamingSystem.cs:143`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>流式音频源基类。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 146 | summary>流名称。</summary> |
| `abstract StreamSourceType SourceType` | 149 | summary>源类型。</summary> |
| `StreamState State` | 152 | summary>当前状态。</summary> |
| `int SampleRate` | 155 | summary>采样率。</summary> |
| `int Channels` | 158 | summary>声道数。</summary> |
| `AudioFormat Format` | 161 | summary>音频格式。</summary> |
| `float TotalDuration` | 164 | summary>总时长 (秒, -1 = 未知/无限)。</summary> |
| `float CurrentPosition` | 167 | summary>当前播放位置 (秒)。</summary> |
| `bool Looping` | 170 | summary>是否循环。</summary> |
| `abstract int ReadSamples(float[] buffer, int offset, int count)` | 174 | summary>读取 PCM 采样数据。</summary> |
| `abstract bool Seek(float positionSeconds)` | 177 | summary>定位到指定位置 (秒)。</summary> |
| `abstract bool Open()` | 180 | summary>打开流。</summary> |
| `abstract void Close()` | 183 | summary>关闭流。</summary> |
| `abstract float GetBufferFillRatio()` | 186 | summary>获取缓冲区填充率 [0,1]。</summary> |
| `void Dispose()` | 188 |  |

#### `YamaEngine.Audio.FileStreamAudio`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioStreamingSystem.cs:199`
- 继承/泛型尾缀：`: AudioStream`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>基于文件的流式音频源。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override StreamSourceType SourceType` | 201 |  |
| `string FilePath` | 204 | summary>文件路径。</summary> |
| `int PreReadBufferSize` | 207 | summary>预读取缓冲区大小 (采样数)。</summary> |
| `FileStreamAudio(string filePath)` | 215 |  |
| `override bool Open()` | 221 |  |
| `override void Close()` | 240 |  |
| `override int ReadSamples(float[] buffer, int offset, int count)` | 250 |  |
| `override bool Seek(float positionSeconds)` | 293 |  |
| `override float GetBufferFillRatio()` | 303 |  |

#### `YamaEngine.Audio.NetworkStreamAudio`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioStreamingSystem.cs:315`
- 继承/泛型尾缀：`: AudioStream`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>网络音频流。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override StreamSourceType SourceType` | 317 |  |
| `string Url` | 320 | summary>URL。</summary> |
| `NetworkStreamProtocol Protocol` | 323 | summary>协议。</summary> |
| `float BufferLatencySeconds` | 326 | summary>缓冲区延迟 (秒, 用于延迟补偿)。</summary> |
| `float TargetBufferSeconds` | 329 | summary>目标缓冲大小 (秒)。</summary> |
| `NetworkStreamAudio(string url)` | 334 |  |
| `override bool Open()` | 340 |  |
| `override void Close()` | 350 |  |
| `override int ReadSamples(float[] buffer, int offset, int count)` | 358 |  |
| `void InjectData(float[] data, int offset, int count)` | 377 | summary>向网络流缓冲区注入数据 (由网络接收线程调用)。</summary> |
| `override bool Seek(float positionSeconds)` | 382 |  |
| `override float GetBufferFillRatio()` | 388 |  |

#### `YamaEngine.Audio.MemoryStreamAudio`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioStreamingSystem.cs:400`
- 继承/泛型尾缀：`: AudioStream`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>内存流式音频。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override StreamSourceType SourceType` | 402 |  |
| `int TotalSamples` | 408 | summary>总采样数。</summary> |
| `MemoryStreamAudio(string name = "MemoryStream")` | 410 |  |
| `void LoadData(float[] pcmData, int channels, int sampleRate)` | 416 | summary>加载内存数据。</summary> |
| `override bool Open()` | 424 |  |
| `override void Close()` | 432 |  |
| `override int ReadSamples(float[] buffer, int offset, int count)` | 438 |  |
| `override bool Seek(float positionSeconds)` | 462 |  |
| `override float GetBufferFillRatio()` | 471 |  |

#### `YamaEngine.Audio.StreamDecodeTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioStreamingSystem.cs:483`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>流式解码任务。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TaskId` | 486 | summary>任务 ID。</summary> |
| `AudioStream? Stream` | 489 | summary>关联的流。</summary> |
| `int Priority` | 492 | summary>优先级 (数值越大越优先)。</summary> |
| `bool IsCompleted` | 495 | summary>是否完成。</summary> |
| `StreamState State` | 498 | summary>解码状态。</summary> |

#### `YamaEngine.Audio.AudioStreamingManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioStreamingSystem.cs:502`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>流式管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxConcurrentStreams` | 505 | summary>最大并发流数。</summary> |
| `int PreReadBufferSize` | 508 | summary>预读取缓冲大小 (采样数)。</summary> |
| `StreamingBufferStrategy BufferStrategy` | 511 | summary>缓冲策略。</summary> |
| `int ActiveStreamCount` | 519 | summary>当前活跃流数。</summary> |
| `AudioStream? OpenStream(AudioStream stream)` | 528 | summary>添加并打开流。</summary> |
| `void CloseStream(AudioStream stream)` | 549 | summary>关闭并移除流。</summary> |
| `void CloseAll()` | 559 | summary>关闭所有流。</summary> |
| `int MixReadAll(float[] outputBuffer, int channels, int sampleRate)` | 570 | summary>从所有活跃流读取混合数据。</summary> |
| `void Update(float deltaTime)` | 590 | summary>每帧更新。</summary> |
| `void ProcessDecodeQueue()` | 617 | summary>处理解码队列 (在解码线程中调用)。</summary> |
| `void Dispose()` | 634 |  |

#### `YamaEngine.Audio.SeamlessLoop`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioStreamingSystem.cs:649`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>无缝循环播放器 (前后端点交叉淡入淡出)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CrossfadeDuration` | 652 | summary>淡入淡出时长 (秒)。</summary> |
| `float LoopStartSeconds` | 661 | summary>循环起始位置 (秒)。</summary> |
| `float LoopEndSeconds` | 664 | summary>循环结束位置 (秒)。</summary> |
| `bool IsCrossfading` | 673 | summary>当前是否在交叉淡入淡出中。</summary> |
| `float CrossfadeProgress` | 676 | summary>当前淡入淡出进度 [0,1]。</summary> |
| `bool IsPlaying` | 679 | summary>是否正在播放。</summary> |
| `void Initialize(AudioStream stream, float loopStart, float loopEnd)` | 686 | summary>初始化无缝循环。</summary> |
| `int Read(float[] buffer, int offset, int count)` | 712 | summary>读取无缝循环数据。</summary> |
| `void Stop()` | 756 | summary>停止。</summary> |
| `void Dispose()` | 764 |  |

### 源文件 `YamaEngine/Audio/AudioSyncSystem.cs`

该文件 765 行；下列 15 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Audio.SyncMarkerType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSyncSystem.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>标记点类型。</summary>

#### `YamaEngine.Audio.MIDIClockMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSyncSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>MIDI 时钟模式。</summary>

#### `YamaEngine.Audio.SMPTEFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSyncSystem.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>SMPTE 时间码格式。</summary>

#### `YamaEngine.Audio.AudioSyncMarker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSyncSystem.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频同步标记点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 62 | summary>标记名称。</summary> |
| `SyncMarkerType Type` | 65 | summary>标记类型。</summary> |
| `long SamplePosition` | 68 | summary>标记位置 (采样帧)。</summary> |
| `double TimePosition` | 71 | summary>标记位置 (秒)。</summary> |
| `float BPM` | 74 | summary>BPM (仅 BPMChange 类型有效)。</summary> |
| `int Numerator` | 77 | summary>拍号分子 (仅 TimeSignature 有效)。</summary> |
| `int Denominator` | 80 | summary>拍号分母 (仅 TimeSignature 有效)。</summary> |
| `Dictionary<string, string> UserData` | 83 | summary>自定义数据。</summary> |
| `bool Fired` | 86 | summary>是否已触发。</summary> |
| `event Action<AudioSyncMarker>? OnFire` | 89 | summary>触发回调。</summary> |
| `void Fire()` | 92 | summary>触发此标记。</summary> |
| `void Reset()` | 99 | summary>重置触发状态。</summary> |
| `delegate void BeatCallback(int beat, int bar, double timePosition)` | 110 | summary>节拍回调委托。</summary> |

#### `YamaEngine.Audio.AudioBeatTracker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSyncSystem.cs:113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>节拍追踪器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CurrentBPM` | 116 | summary>当前 BPM。</summary> |
| `int Numerator` | 119 | summary>拍号分子。</summary> |
| `int Denominator` | 122 | summary>拍号分母。</summary> |
| `int CurrentBeat` | 125 | summary>当前拍数 (0-based)。</summary> |
| `int CurrentBar` | 128 | summary>当前小节。</summary> |
| `double CurrentTime` | 131 | summary>当前播放位置 (秒)。</summary> |
| `double LastBeatTime` | 134 | summary>上一拍时间。</summary> |
| `double NextBeatTime` | 137 | summary>下一拍时间 (预判)。</summary> |
| `bool IsPlaying` | 147 | summary>是否正在播放。</summary> |
| `double StartOffset` | 150 | summary>起始偏移 (秒)。</summary> |
| `event BeatCallback? OnBeat` | 153 |  |
| `event Action<int, int, double>? OnBar;  // (bar, beat, time)` | 154 |  |
| `event Action? OnBeatMissed` | 155 |  |
| `AudioBeatTracker()` | 161 |  |
| `void SetBPM(float bpm)` | 164 | summary>设置速度。</summary> |
| `void Reset()` | 174 | summary>重置。</summary> |
| `void SetPosition(double timeSeconds)` | 185 | summary>手动设置位置。</summary> |
| `void Update(double deltaTime)` | 197 | summary>每帧更新。</summary> |
| `(int bar, int beat, double time) GetBeatInfo(double time)` | 220 | summary>获取指定时间对应的拍号信息。</summary> |
| `double GetTimeToNextBeat()` | 229 | summary>获取从当前时间到下一拍的时间。</summary> |
| `double GetTimeToNextBar()` | 237 | summary>获取从当前时间到下一小节的时间。</summary> |

#### `YamaEngine.Audio.TempoChangeEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSyncSystem.cs:252`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>速度变化事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double TimePosition` | 255 | summary>变化时间位置 (秒)。</summary> |
| `float BPM` | 258 | summary>新的 BPM。</summary> |
| `int Numerator` | 261 | summary>拍号分子。</summary> |
| `int Denominator` | 264 | summary>拍号分母。</summary> |

#### `YamaEngine.Audio.AudioTempoMap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSyncSystem.cs:268`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>速度图 (BPM + 拍号随时间变化)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DefaultBPM` | 271 | summary>全局默认 BPM。</summary> |
| `int DefaultNumerator` | 274 | summary>全局默认拍号分子。</summary> |
| `int DefaultDenominator` | 277 | summary>全局默认拍号分母。</summary> |
| `List<TempoChangeEvent> TempoChanges` | 280 | summary>速度变化事件列表 (按时间排序)。</summary> |
| `void AddTempoChange(double timePosition, float bpm, int numerator = 4, int denominator = 4)` | 283 | summary>添加速度变化事件。</summary> |
| `float GetBPMAt(double time)` | 297 | summary>获取指定时间的 BPM。</summary> |
| `(int numerator, int denominator) GetTimeSignatureAt(double time)` | 311 | summary>获取指定时间的拍号。</summary> |
| `double CalculateBeatRange(double start, double end)` | 327 | summary>计算从 start 到 end 的节拍数 (考虑 BPM 变化)。</summary> |

#### `YamaEngine.Audio.TimelineEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSyncSystem.cs:357`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>时间线事件 (标记 -> 动作)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double TriggerTime` | 360 | summary>触发时间 (秒)。</summary> |
| `AudioSyncMarker? Marker` | 363 | summary>关联的标记。</summary> |
| `Action<double>? Action` | 366 | summary>回调动作。</summary> |
| `bool Fired` | 369 | summary>是否已触发。</summary> |
| `bool LoopTrigger` | 372 | summary>是否循环触发 (每次播放到此处都触发)。</summary> |

#### `YamaEngine.Audio.AudioTimeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSyncSystem.cs:376`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>音频时间线，将标记点映射到游戏逻辑/动画/灯光触发。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 379 | summary>时间线名称。</summary> |
| `List<TimelineEvent> Events` | 382 | summary>时间线上的事件列表。</summary> |
| `double CurrentTime` | 385 | summary>当前播放位置 (秒)。</summary> |
| `double Duration` | 388 | summary>时长 (秒)。</summary> |
| `bool Looping` | 391 | summary>是否循环播放。</summary> |
| `bool IsPlaying` | 394 | summary>是否正在播放。</summary> |
| `event Action? OnComplete` | 397 | summary>时间线完成回调。</summary> |
| `void AddEvent(double triggerTime, Action<double> action, AudioSyncMarker? marker = null)` | 400 | summary>添加事件。</summary> |
| `void Update(double deltaTime)` | 413 | summary>每帧更新。</summary> |
| `void Play()` | 447 | summary>播放。</summary> |
| `void Stop()` | 453 | summary>停止。</summary> |
| `void Reset()` | 460 | summary>重置所有事件的触发状态。</summary> |
| `TimelineEvent? GetNextEvent(double afterTime)` | 468 | summary>查找指定时间之后的下一个事件。</summary> |

#### `YamaEngine.Audio.SyncCallbackType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSyncSystem.cs:484`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>同步回调类型。</summary>

#### `YamaEngine.Audio.SyncCallbackEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSyncSystem.cs:495`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>同步回调注册项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SyncCallbackType Type` | 498 | summary>回调类型。</summary> |
| `string? Filter` | 501 | summary>筛选条件 (如标记名称, Beat 编号等)。</summary> |
| `Action<double, string>? Callback` | 504 | summary>回调函数。</summary> |
| `bool Once` | 507 | summary>是否只触发一次。</summary> |
| `bool Fired` | 510 | summary>是否已触发 (仅 Once 模式有效)。</summary> |

#### `YamaEngine.Audio.AudioSyncCallbackManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSyncSystem.cs:514`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>同步回调管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Register(SyncCallbackType type, Action<double, string> callback, string? filter = null, bool once = false)` | 519 | summary>注册回调。</summary> |
| `void Fire(SyncCallbackType type, double time, string info = "")` | 531 | summary>触发指定类型的回调。</summary> |
| `void Clear()` | 550 | summary>清除所有回调。</summary> |
| `void ClearByType(SyncCallbackType type)` | 556 | summary>按类型清除。</summary> |

#### `YamaEngine.Audio.MIDISync`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSyncSystem.cs:567`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>MIDI 同步系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MIDIClockMode ClockMode` | 570 | summary>时钟模式。</summary> |
| `const int PPQN = 24` | 573 | summary>MIDI 时钟速率 (24 PPQ - 每四分音符 24 个时钟)。</summary> |
| `float CurrentBPM` | 576 | summary>当前 BPM (通过 MIDI 同步)。</summary> |
| `int SongPosition` | 579 | summary>SPP (Song Position Pointer, 以 16 分音符为单位)。</summary> |
| `event Action? OnStart` | 585 | summary>MIDI Start 回调。</summary> |
| `event Action? OnStop` | 588 | summary>MIDI Stop 回调。</summary> |
| `event Action? OnContinue` | 591 | summary>MIDI Continue 回调。</summary> |
| `event Action? OnClockTick` | 594 | summary>MIDI 时钟 Tick 回调。</summary> |
| `event Action<int>? OnSongPositionPointer` | 597 | summary>SPP 变更回调。</summary> |
| `void HandleStart()` | 600 | summary>处理 MIDI Start 消息。</summary> |
| `void HandleStop()` | 608 | summary>处理 MIDI Stop 消息。</summary> |
| `void HandleContinue()` | 614 | summary>处理 MIDI Continue 消息。</summary> |
| `void HandleClockTick()` | 620 | summary>处理 MIDI Clock Tick。</summary> |
| `void HandleSPP(int position)` | 632 | summary>处理 Song Position Pointer。</summary> |
| `void UpdateBPMFromClockInterval(double secondsPerClock)` | 640 | summary>通过 MIDI 时钟间隔计算 BPM。</summary> |

#### `YamaEngine.Audio.SMPTETimeCode`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Audio/AudioSyncSystem.cs:652`
- 继承/泛型尾缀：`: IEquatable<SMPTETimeCode>`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>SMPTE 时间码。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Hours` | 655 | summary>小时。</summary> |
| `readonly int Minutes` | 657 | summary>分钟。</summary> |
| `readonly int Seconds` | 659 | summary>秒。</summary> |
| `readonly int Frames` | 661 | summary>帧。</summary> |
| `SMPTETimeCode(int hours, int minutes, int seconds, int frames)` | 663 |  |
| `long ToTotalFrames(SMPTEFormat format)` | 669 | summary>转换为总帧数。</summary> |
| `double ToTotalSeconds(SMPTEFormat format)` | 676 | summary>转换为总秒数。</summary> |
| `static SMPTETimeCode FromTotalFrames(long totalFrames, SMPTEFormat format)` | 682 | summary>从总帧数创建。</summary> |
| `override string ToString()` | 694 |  |
| `bool Equals(SMPTETimeCode other)` | 699 |  |
| `override bool Equals(object? obj)` | 702 |  |
| `override int GetHashCode()` | 703 |  |

#### `YamaEngine.Audio.SMPTEClock`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSyncSystem.cs:717`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>SMPTE/LTC/VITC 时间码同步器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SMPTEFormat Format` | 720 | summary>时间码格式。</summary> |
| `SMPTETimeCode CurrentTimeCode` | 723 | summary>当前时间码。</summary> |
| `bool IsRunning` | 726 | summary>是否正在运行。</summary> |
| `float FPS` | 729 | summary>帧率。</summary> |
| `void Start(SMPTETimeCode startTimeCode)` | 734 | summary>开始。</summary> |
| `void Stop()` | 742 | summary>停止。</summary> |
| `void Update(double deltaTime)` | 748 | summary>每帧更新。</summary> |
| `static SMPTETimeCode FromSeconds(double seconds, SMPTEFormat format)` | 758 | summary>从秒数创建 SMPTE 时间码。</summary> |

### 源文件 `YamaEngine/Audio/AudioSynthReal.cs`

该文件 1345 行；下列 13 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Audio.OscillatorType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSynthReal.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 振荡器波形类型 / /summary>

#### `YamaEngine.Audio.Oscillator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSynthReal.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 振荡器 - 生成各种波形。 / 真实波形生成:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OscillatorType Type` | 65 |  |
| `double Detune` | 67 | summary>失谐（半音，正负，用于复音振荡器）。</summary> |
| `double Frequency` | 68 |  |
| `double Phase` | 77 |  |
| `double PulseWidth` | 78 |  |
| `double SampleRate` | 79 |  |
| `Oscillator(double sampleRate = 44100.0, OscillatorType type = OscillatorType.Sine,` | 81 |  |
| `void SetSampleRate(double sampleRate)` | 117 |  |
| `double Process()` | 126 | summary> |
| `void Process(float[] buffer, int count)` | 217 | summary> |
| `void Reset()` | 223 |  |
| `void SetPhase(double phase)` | 236 | summary> |

#### `YamaEngine.Audio.EnvelopeState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSynthReal.cs:249`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / ADSR包络状态 / /summary>

#### `YamaEngine.Audio.ADSR_Envelope`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSynthReal.cs:263`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / ADSR包络 - Attack/Decay/Sustain/Release。 / 状态机: Idle→Attack→Decay→Sustain→Release→Idle。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double AttackTime` | 278 |  |
| `double DecayTime` | 279 |  |
| `double SustainLevel` | 280 |  |
| `double ReleaseTime` | 281 |  |
| `EnvelopeState State` | 282 |  |
| `double CurrentValue` | 283 |  |
| `bool IsActive` | 284 |  |
| `bool IsReleasing` | 285 |  |
| `bool LinearMode` | 286 |  |
| `ADSR_Envelope(double sampleRate = 44100.0)` | 288 |  |
| `void SetSampleRate(double sampleRate)` | 304 |  |
| `void NoteOn()` | 312 | summary> |
| `void NoteOff()` | 324 | summary> |
| `void ForceStop()` | 336 | summary> |
| `double Process(double dt)` | 345 | summary> |
| `void Process(float[] buffer, int count)` | 414 | summary> |
| `void Reset()` | 421 |  |

#### `YamaEngine.Audio.LFOWaveform`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSynthReal.cs:436`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / LFO波形类型 / /summary>

#### `YamaEngine.Audio.LFO`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSynthReal.cs:449`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / LFO - 低频振荡器, 用于调制其他参数。 / 支持Sine/Triangle/Square/Sawtooth/RandomStep, 频率/深度/相位偏移/延迟启动。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LFOWaveform Waveform` | 464 |  |
| `double Frequency` | 465 |  |
| `double Depth` | 466 |  |
| `double PhaseOffset` | 467 |  |
| `double DelayTime` | 468 |  |
| `LFO(double sampleRate = 44100.0)` | 470 |  |
| `void SetSampleRate(double sampleRate)` | 486 |  |
| `double Process()` | 494 | summary> |
| `void Process(float[] buffer, int count)` | 550 | summary> |
| `void Reset()` | 556 |  |

#### `YamaEngine.Audio.VCF`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSynthReal.cs:574`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / VCF - 压控滤波器。截止频率可由LFO/包络调制。 / 支持Biquad模式(BiquadType LowPass/HighPass)和Moog风格梯形滤波器(简化版)。

#### `YamaEngine.Audio.FilterMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSynthReal.cs:576`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double BaseCutoff` | 591 |  |
| `double Resonance` | 592 |  |
| `double CutoffModAmount` | 593 |  |
| `double EnvModAmount` | 594 |  |
| `FilterMode Mode` | 595 |  |
| `BiquadType BiquadFilterType` | 596 |  |
| `VCF(double sampleRate = 44100.0)` | 598 |  |
| `void SetSampleRate(double sampleRate)` | 611 |  |
| `double Process(double input, double lfoValue = 0, double envValue = 0)` | 622 | summary> |
| `void ProcessBuffer(float[] buffer, int count)` | 681 |  |
| `void Reset()` | 687 |  |

#### `YamaEngine.Audio.SynthVoice`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSynthReal.cs:703`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 合成器声部 - Oscillator + ADSR + VCF + LFO。 / 处理单个音符的完整信号链。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Oscillator Osc` | 705 |  |
| `ADSR_Envelope Envelope` | 706 |  |
| `VCF Filter` | 707 |  |
| `LFO ModLFO` | 708 |  |
| `int NoteNumber` | 709 |  |
| `double Velocity` | 710 |  |
| `bool IsActive` | 711 |  |
| `double Detune` | 712 |  |
| `SynthVoice(double sampleRate = 44100.0)` | 716 |  |
| `void SetSampleRate(double sampleRate)` | 729 |  |
| `static double NoteToFrequency(int noteNumber, double detuneCents = 0)` | 741 | summary> |
| `void NoteOn(int noteNumber, double velocity = 1.0)` | 749 | summary> |
| `void NoteOff()` | 761 | summary> |
| `double Process()` | 769 | summary> |
| `void Process(float[] buffer, int count)` | 799 | summary> |
| `void Reset()` | 812 |  |

#### `YamaEngine.Audio.SynthPatch`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSynthReal.cs:830`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 音色设置 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 832 |  |
| `OscillatorType OscType` | 833 |  |
| `double Attack` | 834 |  |
| `double Decay` | 835 |  |
| `double Sustain` | 836 |  |
| `double Release` | 837 |  |
| `double Cutoff` | 838 |  |
| `double Resonance` | 839 |  |
| `double CutoffModAmount` | 840 |  |
| `double EnvModAmount` | 841 |  |
| `double LfoFrequency` | 842 |  |
| `double LfoDepth` | 843 |  |
| `double Detune` | 844 |  |
| `SynthPatch()` | 846 |  |

#### `YamaEngine.Audio.Synthesizer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSynthReal.cs:867`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 合成器 - 声部管理/音符分配/最大声部数/声部stealing/音色库。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxVoices` | 875 |  |
| `int ActiveVoiceCount` | 876 |  |
| `SynthPatch CurrentPatch` | 885 |  |
| `IReadOnlyDictionary<string, SynthPatch> Patches` | 886 |  |
| `Synthesizer(int maxVoices = 16, double sampleRate = 44100.0)` | 888 |  |
| `void ApplyPatch(SynthPatch patch)` | 943 | summary> |
| `void LoadPatch(string name)` | 964 |  |
| `void NoteOn(int noteNumber, double velocity = 1.0)` | 973 | summary> |
| `void NoteOff(int noteNumber)` | 1025 | summary> |
| `void AllNotesOff()` | 1039 | summary> |
| `double Process()` | 1048 | summary> |
| `void Process(float[] outputLeft, float[] outputRight, int count)` | 1064 | summary> |
| `void Process(float[] output, int count)` | 1074 |  |
| `void SetSampleRate(double sampleRate)` | 1080 |  |
| `void Reset()` | 1087 |  |

#### `YamaEngine.Audio.Grain`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSynthReal.cs:1101`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 颗粒 - 一个短音频片段 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float[] Samples` | 1103 |  |
| `int Position` | 1104 |  |
| `int Length` | 1105 |  |
| `double Pitch` | 1106 |  |
| `double Pan` | 1107 |  |
| `double Volume` | 1108 |  |
| `double[] Window` | 1109 |  |
| `int ReadPosition` | 1110 |  |
| `bool IsActive` | 1111 |  |
| `Grain()` | 1113 |  |

#### `YamaEngine.Audio.GranularSynth`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/AudioSynthReal.cs:1125`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 颗粒合成 - 将音频分解为颗粒, 通过参数化重叠/窗函数/位置随机化/速度调制生成新音频。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double GrainSizeMs` | 1147 |  |
| `double GrainRateHz` | 1148 |  |
| `double Pitch` | 1149 |  |
| `double PitchRandom` | 1150 |  |
| `double PositionRandom` | 1151 |  |
| `double PanRandom` | 1152 |  |
| `double Overlap` | 1153 |  |
| `WindowType GrainWindowType` | 1154 |  |
| `double PlaybackSpeed` | 1155 |  |
| `int MaxGrains` | 1156 |  |
| `int ActiveGrainCount` | 1157 |  |
| `GranularSynth(int maxGrains = 64, int sampleRate = 44100)` | 1159 |  |
| `void LoadSource(float[] audio, int sampleRate, int channels = 1)` | 1181 | summary> |
| `(double left, double right) Process()` | 1233 | summary> |
| `void Process(float[] outputLeft, float[] outputRight, int count)` | 1310 | summary> |
| `void Process(float[] output, int count)` | 1320 |  |
| `void SetPlaybackPosition(double position)` | 1332 | summary> |
| `void Reset()` | 1338 |  |

### 源文件 `YamaEngine/Audio/AudioSystem.cs`

该文件 421 行；下列 6 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Audio.AudioType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSystem.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`

#### `YamaEngine.Audio.AudioState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/AudioSystem.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`

#### `YamaEngine.Audio.AudioClip`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioSystem.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id = Guid.NewGuid()` | 27 |  |
| `string Name` | 28 |  |
| `string FilePath` | 29 |  |
| `float Duration` | 30 |  |
| `int SampleRate` | 31 |  |
| `int Channels` | 32 |  |
| `AudioType Type` | 33 |  |
| `float Volume = 1f` | 34 |  |
| `bool Is3D = true` | 35 |  |
| `bool Looping` | 36 |  |
| `byte[] Data` | 37 |  |
| `AudioClip()` | 39 |  |
| `AudioClip(string name, float duration, AudioType type = AudioType.SFX)` | 40 |  |

#### `YamaEngine.Audio.AudioInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioSystem.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id = Guid.NewGuid()` | 50 |  |
| `AudioClip Clip` | 51 |  |
| `Vector3 Position` | 52 |  |
| `Vector3 Velocity` | 53 |  |
| `float Volume = 1f` | 54 |  |
| `float Pitch = 1f` | 55 |  |
| `float Pan` | 56 |  |
| `float PlaybackTime` | 57 |  |
| `AudioState State` | 58 |  |
| `bool Is3D` | 59 |  |
| `float MinDistance = 1f` | 60 |  |
| `float MaxDistance = 500f` | 61 |  |
| `float RolloffFactor = 1f` | 62 |  |
| `float DopplerFactor = 1f` | 63 |  |
| `bool Loop` | 64 |  |
| `int Priority` | 65 |  |
| `DateTime StartTime` | 66 |  |
| `float FadeDuration` | 67 |  |
| `float FadeTarget` | 68 |  |
| `AudioBus Bus = AudioBus.Master` | 69 |  |

#### `YamaEngine.Audio.AudioBusState`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioSystem.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioBus Bus` | 75 |  |
| `float Volume = 1f` | 76 |  |
| `bool Muted` | 77 |  |
| `bool Solo` | 78 |  |
| `List<AudioInstance> Instances = new()` | 79 |  |
| `float PeakLevel` | 80 |  |
| `float RMSLevel` | 81 |  |

#### `YamaEngine.Audio.AudioSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/AudioSystem.cs:85`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：34
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ActiveInstances` | 97 |  |
| `int ClipCount` | 109 |  |
| `int ListenerCount` | 110 |  |
| `int BusCount` | 111 |  |
| `bool IsPaused` | 112 |  |
| `float MasterVolume` | 113 |  |
| `event Action<AudioInstance>? OnPlay` | 115 |  |
| `event Action<AudioInstance>? OnStop` | 116 |  |
| `event Action<AudioInstance>? OnPause` | 117 |  |
| `event Action<AudioBus, float>? OnBusVolumeChanged` | 118 |  |
| `AudioSystem()` | 120 |  |
| `void Initialize(int sampleRate = 44100, int bufferSize = 2048)` | 130 | summary>初始化音频系统。</summary> |
| `void SetMasterVolume(float volume)` | 141 | summary>设置主音量 (0~2)。</summary> |
| `AudioClip RegisterClip(string name, string path, float duration, AudioType type = AudioType.SFX)` | 143 |  |
| `AudioClip? GetClip(string name)` | 157 |  |
| `AudioClip? GetClip(Guid id)` | 162 |  |
| `AudioInstance PlayOneShot(AudioClip? clip, Vector3 position, float volume = 1f, float pitch = 1f)` | 167 |  |
| `AudioInstance PlayLooping(AudioClip? clip, Vector3 position, float volume = 1f, float fadeIn = 0f)` | 196 |  |
| `void Stop(Guid instanceId, float fadeOut = 0f)` | 220 |  |
| `void Pause(Guid instanceId)` | 238 |  |
| `void Resume(Guid instanceId)` | 247 |  |
| `void StopAll(AudioBus? bus = null)` | 253 |  |
| `void PauseAll(AudioBus? bus = null)` | 263 |  |
| `void ResumeAll(AudioBus? bus = null)` | 270 |  |
| `void SetBusVolume(AudioBus bus, float volume)` | 277 |  |
| `void SetBusMuted(AudioBus bus, bool muted)` | 286 |  |
| `float GetBusVolume(AudioBus bus)` | 291 |  |
| `void SetListenerPosition(Vector3 position, Quaternion? rotation = null)` | 296 |  |
| `void UpdateInstancePosition(Guid instanceId, Vector3 position)` | 305 |  |
| `void Update(float dt)` | 310 |  |
| `int GetActiveInstanceCount()` | 396 |  |
| `float GetEffectiveVolume(AudioInstance inst)` | 405 |  |
| `List<AudioBusState> GetBusStates()` | 410 |  |
| `void Clear()` | 415 |  |

### 源文件 `YamaEngine/Audio/FMODAudioSystem.cs`

该文件 589 行；下列 7 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Audio.FMODNative`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/FMODAudioSystem.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：remarks> / 实际项目中应引用 FMOD 官方 NuGet 包 (fmod 或 FMOD.Studio)。 / 此处提供最小 P/Invoke 接口，确保无外部依赖即可编译。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const uint FMOD_DEFAULT = 0x00000000` | 111 |  |
| `const uint FMOD_LOOP_OFF = 0x00000001` | 112 |  |
| `const uint FMOD_LOOP_NORMAL = 0x00000002` | 113 |  |
| `const uint FMOD_3D = 0x00000010` | 114 |  |
| `const uint FMOD_3D_WORLDRELATIVE = 0x00000080` | 115 |  |
| `const uint FMOD_CREATESTREAM = 0x00000080` | 116 |  |
| `const uint FMOD_CREATESAMPLE = 0x00000100` | 117 |  |
| `const uint FMOD_INIT_NORMAL = 0x00000000` | 118 |  |
| `const uint FMOD_INIT_3D_RIGHTHANDED = 0x00000004` | 119 |  |
| `const uint FMOD_STUDIO_INIT_NORMAL = 0x00000000` | 120 |  |
| `const uint FMOD_STUDIO_INIT_LIVEUPDATE = 0x00000001` | 121 |  |
| `const int FMOD_OK = 0` | 122 |  |
| `const int FMOD_STUDIO_PLAYBACK_STOPPED = 0` | 123 |  |
| `const int FMOD_STUDIO_PLAYBACK_PLAYING = 1` | 124 |  |
| `const int FMOD_STUDIO_PLAYBACK_SUSTAINING = 2` | 125 |  |
| `static bool OK(int result)` | 126 |  |
| `const uint HEADER_VERSION = 0x00020221; // FMOD Studio 2.02.33` | 128 |  |

#### `YamaEngine.Audio.FMOD_3D_ATTRIBUTES`

- 类别：`public struct`
- 声明位置：`YamaEngine/Audio/FMODAudioSystem.cs:132`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 134 |  |
| `Vector3 Velocity` | 135 |  |
| `Vector3 Forward` | 136 |  |
| `Vector3 Up` | 137 |  |

#### `YamaEngine.Audio.FMODAudioClip`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/FMODAudioSystem.cs:141`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Path` | 143 |  |
| `IntPtr SoundHandle` | 144 |  |
| `float DurationSeconds` | 145 |  |
| `bool Is3D` | 146 |  |
| `float MinDistance` | 147 |  |
| `float MaxDistance` | 148 |  |
| `bool IsLoaded` | 149 |  |
| `FMODAudioClip(string path)` | 151 |  |

#### `YamaEngine.Audio.FMODAudioInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/FMODAudioSystem.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 157 |  |
| `FMODAudioClip? Clip` | 158 |  |
| `IntPtr ChannelHandle` | 159 |  |
| `IntPtr StudioInstanceHandle` | 160 |  |
| `bool IsStudioEvent` | 161 |  |
| `bool IsPlaying` | 162 |  |
| `FMODAudioInstance(FMODAudioClip? clip = null)` | 164 |  |
| `Vector3 Position` | 168 |  |
| `Vector3 Velocity` | 169 |  |
| `float Volume` | 170 |  |
| `float Pitch` | 171 |  |
| `bool IsPaused` | 172 |  |
| `bool IsLooping` | 173 |  |
| `float Pan` | 174 |  |
| `int Priority` | 175 |  |
| `string BusName` | 176 |  |
| `void Update3DPosition()` | 178 |  |

#### `YamaEngine.Audio.FMODBus`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/FMODAudioSystem.cs:199`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Path` | 201 |  |
| `IntPtr Handle` | 202 |  |
| `string Name` | 203 |  |
| `float Volume` | 204 |  |
| `bool IsMuted` | 205 |  |
| `bool IsPaused` | 206 |  |
| `FMODBus(string path, string name)` | 208 |  |
| `void Apply()` | 210 |  |

#### `YamaEngine.Audio.FMODBank`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/FMODAudioSystem.cs:220`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FilePath` | 222 |  |
| `IntPtr Handle` | 223 |  |
| `bool IsLoaded` | 224 |  |
| `FMODBank(string path)` | 226 |  |

#### `YamaEngine.Audio.FMODAudioSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/FMODAudioSystem.cs:231`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：32
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>FMOD Studio 音频系统 —— Unity 2024 风格 AudioSource/AudioMixer/AudioListener 架构</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxChannels` | 252 |  |
| `bool Enable3D` | 253 |  |
| `bool EnableLiveUpdate` | 254 |  |
| `float MasterVolume` | 255 |  |
| `bool IsInitialized` | 256 |  |
| `static readonly string[] DefaultBuses =` | 259 |  |
| `void Initialize()` | 266 |  |
| `FMODBank LoadBank(string filePath)` | 308 |  |
| `void UnloadBank(string filePath)` | 323 |  |
| `FMODAudioClip LoadClip(string filePath, bool is3D = true)` | 333 |  |
| `void UnloadClip(string filePath)` | 352 |  |
| `FMODAudioInstance PlayOneShot(string clipPath, Vector3? position = null, float volume = 1.0f, float pitch = 1.0f)` | 362 |  |
| `FMODAudioInstance PlayClip(FMODAudioClip clip, Vector3? position = null, float volume = 1.0f, float pitch = 1.0f, bool loop = false)` | 368 |  |
| `FMODAudioInstance PlayEvent(string eventPath, Vector3? position = null)` | 403 |  |
| `void SetEventParameter(FMODAudioInstance instance, string paramName, float value)` | 434 |  |
| `void StopInstance(Guid instanceId, bool immediate = false)` | 441 |  |
| `void PauseInstance(Guid instanceId)` | 457 |  |
| `void ResumeInstance(Guid instanceId)` | 466 |  |
| `void SetInstanceVolume(Guid instanceId, float volume)` | 475 |  |
| `void SetInstancePitch(Guid instanceId, float pitch)` | 487 |  |
| `void SetListener(Vector3 position, Vector3 forward, Vector3 up, Vector3 velocity)` | 500 |  |
| `void SetBusVolume(string busPath, float volume)` | 515 |  |
| `void SetBusMute(string busPath, bool muted)` | 520 |  |
| `void StopAllEventsOnBus(string busPath, bool immediate = false)` | 525 |  |
| `void Update(float deltaTime)` | 532 |  |
| `void StopAll()` | 565 |  |
| `void PauseAll()` | 566 |  |
| `void ResumeAll()` | 567 |  |
| `int ActiveInstanceCount` | 570 |  |
| `int LoadedClipCount` | 571 |  |
| `int LoadedBankCount` | 572 |  |
| `void Dispose()` | 575 |  |

### 源文件 `YamaEngine/Audio/FlacDecoder.cs`

该文件 763 行；下列 2 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.IO`, `System.Security.Cryptography`

#### `YamaEngine.Audio.FlacDecoder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/FlacDecoder.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / FLAC 解码器 - 完整实现 (帧级解码 + 位精确 MD5 校验)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FlacInfo Info` | 30 |  |
| `byte[] StreamMd5` | 32 | summary>STREAMINFO 中声明的音频流 MD5 (16字节, 全零表示未知)。</summary> |

#### `YamaEngine.Audio.FlacInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/FlacDecoder.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / FLAC 流信息 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SampleRate` | 39 |  |
| `int Channels` | 40 |  |
| `int BitsPerSample` | 41 |  |
| `long TotalSamples` | 42 |  |
| `int MinBlockSize` | 43 |  |
| `int MaxBlockSize` | 44 |  |
| `int MinFrameSize` | 45 |  |
| `int MaxFrameSize` | 46 |  |
| `double DurationSeconds` | 47 |  |
| `FlacInfo Load(byte[] data)` | 64 |  |
| `FlacInfo Load(string path)` | 112 |  |
| `void Init(byte[] buf, int byteOffset, int byteLimitEnd)` | 162 |  |
| `int BitPosition` | 171 |  |
| `uint ReadBits(int n)` | 185 | summary>读取 n 位 (高位先传), n ∈ [0,32]。</summary> |
| `uint ReadBit()` | 200 | summary>读取 1 位。</summary> |
| `int ReadBitsSigned(int n)` | 203 | summary>带符号读取 (n 位二进制补码)。</summary> |
| `int ReadRice(int k)` | 215 | summary> |
| `static int RiceDecode(byte[] data, ref int bitOffset, int k)` | 267 | summary> |
| `static int FixedPredictor(int order, int[] samples, int n)` | 309 | summary> |
| `static int LpcPredict(int[] coefficients, int shift, int[] samples, int n, int order)` | 326 | summary> |
| `float[] DecodeAll()` | 343 | summary> |
| `int BlockSize` | 590 |  |
| `int[][] Channels` | 591 |  |

### 源文件 `YamaEngine/Audio/MetaSounds/MetaSoundCore.cs`

该文件 375 行；下列 8 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Audio.MetaSounds.MetaSoundPinType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/MetaSounds/MetaSoundCore.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.MetaSounds`
- 源码注释摘要：summary>引脚数据类型。</summary>

#### `YamaEngine.Audio.MetaSounds.MetaSoundNodeKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/MetaSounds/MetaSoundCore.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio.MetaSounds`
- 源码注释摘要：summary>节点种类。DSP 行为由执行机按此分派。</summary>

#### `YamaEngine.Audio.MetaSounds.MetaSoundPinConnection`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/MetaSounds/MetaSoundCore.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio.MetaSounds`
- 源码注释摘要：summary>连接：指向某个节点的某个输出引脚。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string NodeId` | 54 |  |
| `int OutputIndex` | 55 |  |
| `MetaSoundPinConnection(string nodeId, int outputIndex)` | 57 |  |

#### `YamaEngine.Audio.MetaSounds.MetaSoundPin`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/MetaSounds/MetaSoundCore.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio.MetaSounds`
- 源码注释摘要：summary>输入引脚。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MetaSoundPinType Type` | 67 |  |
| `float DefaultValue` | 69 | summary>未连接时的默认值 (也是控制率常量)。</summary> |
| `MetaSoundPinConnection Connection` | 71 | summary>连接 (为 null 表示未连接，使用 DefaultValue)。</summary> |
| `bool IsConnected` | 73 |  |
| `MetaSoundPin(MetaSoundPinType type, float defaultValue = 0f)` | 75 |  |

#### `YamaEngine.Audio.MetaSounds.MetaSoundParameter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/MetaSounds/MetaSoundCore.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio.MetaSounds`
- 源码注释摘要：summary>图级参数：把某个节点的输入引脚暴露为 patch 的可调参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 85 |  |
| `float DefaultValue` | 86 |  |
| `string TargetNodeId` | 87 |  |
| `int TargetInputIndex` | 88 |  |
| `MetaSoundParameter(string name, float defaultValue, string targetNodeId, int targetInputIndex)` | 90 |  |

#### `YamaEngine.Audio.MetaSounds.MetaSoundNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/MetaSounds/MetaSoundCore.cs:100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio.MetaSounds`
- 源码注释摘要：summary>音频图节点 (纯数据)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id = Guid.NewGuid().ToString()` | 102 |  |
| `MetaSoundNodeKind Kind` | 103 |  |
| `List<MetaSoundPin> Inputs = new List<MetaSoundPin>()` | 104 |  |
| `List<MetaSoundPinType> Outputs = new List<MetaSoundPinType>()` | 105 |  |
| `Dictionary<string, int> IntParams = new Dictionary<string, int>()` | 108 | summary>种类相关的整型常量 (如滤波类型 / 振荡波形)。</summary> |
| `Dictionary<string, float> FloatParams = new Dictionary<string, float>()` | 110 | summary>种类相关的浮点常量 (如 ADSR 时间 / Q 值)。</summary> |
| `int IndexOfInput(string name)` | 112 |  |
| `static MetaSoundNode Create(MetaSoundNodeKind kind)` | 123 | summary>按固定布局创建一个节点并填好引脚 / 参数。</summary> |
| `MetaSoundNode Clone()` | 244 | summary>深拷贝 (用于实例化，保证每个声部状态独立)。</summary> |

#### `YamaEngine.Audio.MetaSounds.MetaSoundNodeState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/MetaSounds/MetaSoundCore.cs:269`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Audio.MetaSounds`
- 源码注释摘要：summary>每个节点的运行期状态 (按实例独立存放)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Phase;          // 振荡器相位` | 271 |  |
| `float X1, X2, Y1, Y2;  // 双二阶滤波器记忆` | 272 |  |
| `int EnvStage;          // 0 idle 1 attack 2 decay 3 sustain 4 release` | 273 |  |
| `float EnvValue` | 274 |  |
| `float EnvTimer` | 275 |  |
| `bool PrevTrig` | 276 |  |
| `float[] DelayBuf;      // 延迟线` | 277 |  |
| `int DelayPos` | 278 |  |
| `uint RngState;         // 随机状态` | 279 |  |
| `int DelayLen;          // 延迟线当前长度 (样本)` | 280 |  |
| `void EnsureDelay(int length)` | 282 |  |

#### `YamaEngine.Audio.MetaSounds.MetaSoundGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/MetaSounds/MetaSoundCore.cs:298`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio.MetaSounds`
- 源码注释摘要：summary>音频图 (数据)。可用构建器方法组装。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<MetaSoundNode> Nodes = new List<MetaSoundNode>()` | 300 |  |
| `List<MetaSoundParameter> Parameters = new List<MetaSoundParameter>()` | 301 |  |
| `string OutputNodeId` | 302 |  |
| `MetaSoundNode Add(MetaSoundNodeKind kind)` | 306 |  |
| `MetaSoundGraph SetOutput(MetaSoundNode outputNode)` | 313 |  |
| `MetaSoundGraph Connect(MetaSoundNode from, int outputIndex, MetaSoundNode to, int inputIndex)` | 319 |  |
| `MetaSoundGraph Connect(MetaSoundNode from, MetaSoundNode to, string inputName)` | 329 |  |
| `MetaSoundGraph AddParameter(string name, MetaSoundNode target, string inputName, float defaultValue)` | 337 | summary>把某个节点的输入引脚暴露为图级可调参数。</summary> |
| `MetaSoundGraph Clone()` | 346 |  |

### 源文件 `YamaEngine/Audio/MetaSounds/MetaSoundPresets.cs`

该文件 118 行；下列 1 个类型声明。

#### `YamaEngine.Audio.MetaSounds.MetaSoundPresets`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/MetaSounds/MetaSoundPresets.cs:8`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio.MetaSounds`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static MetaSoundGraph SubBass()` | 11 | summary>持续低音 pad：正弦 + 慢起音包络。</summary> |
| `static MetaSoundGraph Pluck()` | 35 | summary>拨弦音：三角波 + 极快起音、中速衰减的一次性包络，由节拍器周期重触发。</summary> |
| `static MetaSoundGraph NoisePerc()` | 62 | summary>噪声打击：白噪声 + 极快起音的一次性包络 (单次触发)。</summary> |
| `static MetaSoundGraph FilterSweep()` | 84 | summary>滤波扫频：锯齿波经低通，截止频率由低频 LFO 实时调制 (展示音频率调制)。</summary> |

### 源文件 `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs`

该文件 413 行；下列 4 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.IO`, `YamaEngine.Audio`

#### `YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Audio.MetaSounds`
- 源码注释摘要：summary>图的一个运行期实例：独立状态、可分别设参 / 触发。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MetaSoundGraph Graph` | 16 |  |
| `Dictionary<string, MetaSoundNode> Nodes = new Dictionary<string, MetaSoundNode>()` | 17 |  |
| `Dictionary<string, MetaSoundNodeState> States = new Dictionary<string, MetaSoundNodeState>()` | 18 |  |
| `MetaSoundNode OutputNode` | 19 |  |
| `double SampleRate = 48000.0` | 20 |  |
| `long GlobalSample` | 21 |  |
| `bool ForceTrigger` | 23 | summary>请求在下一分块起始触发全部包络 (用于手动重触发)。</summary> |
| `MetaSoundGraphInstance(MetaSoundGraph graph, double sampleRate = 48000.0)` | 30 |  |
| `void SetParameter(string name, float value)` | 58 | summary>设置图级参数 (实时)。</summary> |
| `void Trigger()` | 72 | summary>请求触发 (重触发未接触发输入的包络)。</summary> |
| `void BeginBlock()` | 85 | summary>每个分块开始时清空求值备忘录 (状态保留)。</summary> |
| `float ReadInput(MetaSoundNode node, int inputIndex, int i)` | 87 |  |
| `float Eval(MetaSoundNode node, int outIdx, int i)` | 95 |  |
| `bool IsTriggered(MetaSoundNode node, int outIdx, int i)` | 105 |  |

#### `YamaEngine.Audio.MetaSounds.MetaSoundRuntime`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Audio.MetaSounds`
- 源码注释摘要：summary>执行机：DSP 分派。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Compute(MetaSoundGraphInstance inst, MetaSoundNode node, MetaSoundNodeState s, int outIdx, int i)` | 112 |  |
| `static bool EvaluateTrigger(MetaSoundGraphInstance inst, MetaSoundNode node, int outIdx, int i)` | 288 |  |

#### `YamaEngine.Audio.MetaSounds.MetaSoundVoice`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs:308`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio.MetaSounds`
- 源码注释摘要：summary> / 声部：包装一个图实例，提供与 YamaEngine.Audio.AudioSource.ReadSamples / 完全一致的调用约定，因此可以直接接入现有混音器 / 输出链路。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MetaSoundGraphInstance Instance` | 310 |  |
| `float SampleRate` | 311 |  |
| `bool Loop = true` | 312 |  |
| `MetaSoundVoice(MetaSoundGraph graph, double sampleRate = 48000.0)` | 314 |  |
| `bool ReadSamples(float[] outputBuffer, int frames, int channels)` | 324 | summary> |
| `bool RenderInto(float[] outputBuffer, int frameOffset, int frames, int channels)` | 327 |  |
| `AudioSampleClip RenderToClip(float durationSec, int channels = 1)` | 357 | summary>离线渲染为音频片段，可赋值给现有 AudioSource.Clip 播放。</summary> |

#### `YamaEngine.Audio.MetaSounds.MetaSoundWav`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs:381`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Audio.MetaSounds`
- 源码注释摘要：summary>16-bit PCM WAV 写出 (用于离线验证 / 试听)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Write(string path, float[] samples, int sampleRate, int channels = 1)` | 388 |  |

### 源文件 `YamaEngine/Audio/MetaSounds/MetaSoundTests.cs`

该文件 178 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.IO`

#### `YamaEngine.Audio.MetaSounds.MetaSoundTests`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/MetaSounds/MetaSoundTests.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio.MetaSounds`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestSinePitch()` | 49 | summary>振荡器音高正确 (440Hz 正弦)。</summary> |
| `static void TestEnvelopeShape()` | 73 | summary>ADSR 包络：起音后达到高峰，随后衰减至接近 0。</summary> |
| `static void TestFilterAttenuates()` | 103 | summary>低通滤波器确实衰减能量。</summary> |
| `static void TestInstanceIsolation()` | 136 | summary>实例隔离：同一图的两个独立声部首块输出完全一致 (确定性 + 状态独立)。</summary> |
| `static void TestWavWrite(string outDir)` | 148 | summary>WAV 写出格式正确。</summary> |
| `static bool RunAll(string outDir = null)` | 163 |  |

### 源文件 `YamaEngine/Audio/MiniaudioBackend.cs`

该文件 187 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Concurrent`, `System.Runtime.InteropServices`

#### `YamaEngine.Audio.MiniaudioBackend`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/MiniaudioBackend.cs:11`
- 继承/泛型尾缀：`: IAudioBackendAdvanced`
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 基于 Windows waveOut API 的音频后端。 / 作为 Miniaudio.Net 的 fallback 实现，提供实际的音频 PCM 输出。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioBackendType BackendType` | 13 |  |
| `bool IsInitialized` | 14 |  |
| `ushort wFormatTag` | 30 |  |
| `ushort nChannels` | 31 |  |
| `uint nSamplesPerSec` | 32 |  |
| `uint nAvgBytesPerSec` | 33 |  |
| `ushort nBlockAlign` | 34 |  |
| `ushort wBitsPerSample` | 35 |  |
| `ushort cbSize` | 36 |  |
| `IntPtr lpData` | 42 |  |
| `uint dwBufferLength` | 43 |  |
| `uint dwBytesRecorded` | 44 |  |
| `IntPtr dwUser` | 45 |  |
| `uint dwFlags` | 46 |  |
| `uint dwLoops` | 47 |  |
| `IntPtr lpNext` | 48 |  |
| `IntPtr reserved` | 49 |  |
| `bool Initialize(int sampleRate, int channels, int bufferSize)` | 72 |  |
| `void Start()` | 97 |  |
| `void Stop()` | 98 |  |
| `void Shutdown()` | 100 |  |
| `void SubmitBuffer(float[] buffer)` | 110 |  |
| `GCHandle DataHandle` | 170 |  |
| `GCHandle HeaderHandle` | 171 |  |

### 源文件 `YamaEngine/Audio/Mp3Decoder.cs`

该文件 1753 行；下列 5 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.IO`, `System.Text`

#### `YamaEngine.Audio.Mp3Decoder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/Mp3Decoder.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / MP3解码器 - 完整实现 (MPEG-1/2/2.5 Layer I/II/III)。 / /summary>

#### `YamaEngine.Audio.MpegVersion`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/Mp3Decoder.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`

#### `YamaEngine.Audio.MpegLayer`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/Mp3Decoder.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`

#### `YamaEngine.Audio.Mp3Info`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/Mp3Decoder.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / MP3文件信息 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MpegVersion Version` | 49 |  |
| `MpegLayer Layer` | 50 |  |
| `int SampleRate` | 51 |  |
| `int Channels` | 52 |  |
| `int Bitrate` | 53 |  |
| `int FrameSize` | 54 |  |
| `int SamplesPerFrame` | 55 |  |
| `long NumFrames` | 56 |  |
| `long NumSamples` | 57 |  |
| `double DurationSeconds` | 58 |  |
| `string Title` | 60 |  |
| `string Artist` | 61 |  |
| `string Album` | 62 |  |
| `int Track` | 63 |  |

#### `YamaEngine.Audio.FrameInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/Mp3Decoder.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：29
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 单帧解码信息 (对应 minimp3 mp3dec_frame_info_t)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FrameBytes;     // 本帧总消耗字节数 (含头部/填充)` | 71 |  |
| `int FrameOffset;    // 帧头在输入中的偏移` | 72 |  |
| `int Channels` | 73 |  |
| `int SampleRate` | 74 |  |
| `int Layer;          // 1..3` | 75 |  |
| `int BitrateKbps` | 76 |  |
| `Mp3Info Info` | 92 |  |
| `byte[] Buf` | 179 |  |
| `int BufOffset` | 180 |  |
| `int Pos;    // 位` | 181 |  |
| `int Limit;  // 位` | 182 |  |
| `void Init(byte[] buf, int offset, int bytes)` | 184 |  |
| `Mp3Info Load(byte[] data)` | 214 | summary> |
| `Mp3Info Load(string path)` | 239 |  |
| `float[] DecodeAll()` | 285 |  |
| `void Reset()` | 342 |  |
| `byte[] SfbTab` | 538 |  |
| `int SfbTabOffset` | 539 |  |
| `int Part23Length, BigValues, ScalefacCompress` | 540 |  |
| `int GlobalGain, BlockType, MixedBlockFlag, NLongSfb, NShortSfb` | 541 |  |
| `readonly int[] TableSelect = new int[3]` | 542 |  |
| `readonly int[] RegionCount = new int[3]` | 543 |  |
| `readonly int[] SubblockGain = new int[3]` | 544 |  |
| `int Preflag, ScalefacScale, Count1Table, Scfsi` | 545 |  |
| `readonly float[] Scf = new float[3 * 64]` | 1480 |  |
| `int TotalBands, StereoBands` | 1481 |  |
| `readonly byte[] Bitalloc = new byte[64]` | 1482 |  |
| `readonly byte[] Scfcod = new byte[64]` | 1483 |  |
| `int DecodeFrame(byte[] mp3, int mp3Offset, int mp3Bytes, float[] pcm, FrameInfo info)` | 1657 | summary> |

### 源文件 `YamaEngine/Audio/Mp3Tables.cs`

该文件 417 行；下列 1 个类型声明。

#### `YamaEngine.Audio.Mp3Tables`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Audio/Mp3Tables.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`

### 源文件 `YamaEngine/Audio/OpenALSoftBackend.cs`

该文件 191 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Runtime.InteropServices`

#### `YamaEngine.Audio.OpenALSoftBackend`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/OpenALSoftBackend.cs:22`
- 继承/泛型尾缀：`: IAudioBackendAdvanced`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / OpenAL-soft 音频后端。跨平台 (Windows/Linux/macOS), 流式 PCM 输出。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioBackendType BackendType` | 73 |  |
| `bool IsInitialized` | 74 |  |
| `bool IsNativeLibraryAvailable` | 77 | summary>是否检测到原生 OpenAL 库 (Initialize 前可查询)。</summary> |
| `bool Initialize(int sampleRate, int channels, int bufferSize)` | 79 |  |
| `void Start()` | 105 |  |
| `void Stop()` | 107 |  |
| `void SubmitBuffer(float[] buffer)` | 114 | summary>提交 PCM 缓冲 (交错帧), 排队到源播放。</summary> |
| `void Shutdown()` | 144 |  |

### 源文件 `YamaEngine/Audio/SoftwareAudioBackend.cs`

该文件 140 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Audio.SoftwareAudioBackend`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoftwareAudioBackend.cs:21`
- 继承/泛型尾缀：`: IAudioBackendAdvanced`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 软件/离线音频后端。捕获所有提交的 PCM 样本, 不产生硬件输出。 / 用于无音频设备环境、自动化测试与离线渲染 (如 WAV 导出)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioBackendType BackendType` | 30 |  |
| `bool IsInitialized` | 31 |  |
| `int SampleRate` | 34 | summary>采样率。</summary> |
| `int Channels` | 37 | summary>声道数。</summary> |
| `long SubmittedBufferCount` | 40 | summary>已提交的缓冲数。</summary> |
| `long TotalRenderedSamples` | 43 | summary>已累积的样本总数 (帧 * 声道)。</summary> |
| `bool Initialize(int sampleRate, int channels, int bufferSize)` | 45 |  |
| `void Start()` | 53 |  |
| `void Stop()` | 55 |  |
| `void SubmitBuffer(float[] buffer)` | 58 | summary>提交 PCM 缓冲: 累积到渲染缓冲 (交错帧: [L,R,L,R,...])。</summary> |
| `void Clear()` | 70 | summary>清空已累积的渲染样本。</summary> |
| `float[] GetRenderedSamples()` | 81 | summary>获取已渲染的交错 PCM 快照 (副本)。</summary> |
| `int GetRenderedFrameCount()` | 88 | summary>获取已渲染的样本数 (帧数 = samples / channels)。</summary> |
| `byte[] ExportWav16Bit()` | 93 | summary> |
| `void Shutdown()` | 133 |  |

### 源文件 `YamaEngine/Audio/SoundAttenuationSystem.cs`

该文件 1680 行；下列 35 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.Physics`

#### `YamaEngine.Audio.AttenuationModel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 衰减模型（对齐 UE5 Attenuation Distance Algorithm）。 / 决定音量随距离从 <see cref="SoundAttenuationSettings.InnerRadius"/> 到

#### `YamaEngine.Audio.AttenuationShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 衰减形状（对齐 UE5 Attenuation Shape）。决定"距离"如何从体积形状中计算。 / /summary>

#### `YamaEngine.Audio.ConcurrencyResolution`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>并发超限时的裁剪策略。</summary>

#### `YamaEngine.Audio.SoundCueNodeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:101`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>SoundCue 节点类型。</summary>

#### `YamaEngine.Audio.AttenuationKeyframe`

- 类别：`public struct`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>自定义衰减曲线关键帧。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time;   // 归一化 [0,1]` | 121 |  |
| `float Value;  // 音量系数 [0,1]` | 122 |  |
| `AttenuationKeyframe(float time, float value)` | 124 |  |

#### `YamaEngine.Audio.AttenuationCurve`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:132`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>自定义衰减曲线（Hermite 平滑插值）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int KeyCount` | 137 |  |
| `bool IsEmpty` | 138 |  |
| `void AddKey(float time, float value)` | 140 |  |
| `void Clear()` | 146 |  |
| `float Evaluate(float t)` | 158 | summary>在归一化时间 t 处求值（Smoothstep 缓动）。</summary> |

#### `YamaEngine.Audio.ConeSettings`

- 类别：`public struct`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:182`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>锥形衰减设置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float InnerAngle` | 185 | summary>内锥半角（度）。</summary> |
| `float OuterAngle` | 187 | summary>外锥半角（度）。</summary> |
| `float OuterGain` | 189 | summary>外锥之外的音量增益 [0,1]。</summary> |
| `static ConeSettings Default` | 191 |  |

#### `YamaEngine.Audio.SoundAttenuationSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:203`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 声音衰减设置（对齐 UE5 SoundAttenuation 资产）。 / 描述一个声源在 3D 空间中的衰减行为。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float InnerRadius = 200f` | 206 | summary>内半径（厘米）。此距离内保持全音量。</summary> |
| `float FalloffDistance = 5000f` | 209 | summary>衰减距离（厘米）。到达此距离后音量归零。</summary> |
| `AttenuationModel AttenuationModel = AttenuationModel.Logarithmic` | 212 | summary>衰减模型。</summary> |
| `AttenuationCurve CustomCurve = new()` | 215 | summary>自定义衰减曲线。</summary> |
| `AttenuationShape AttenuationShape = AttenuationShape.Sphere` | 218 | summary>衰减形状。</summary> |
| `Vector3 ShapeExtents = new Vector3(100f, 100f, 100f)` | 221 | summary>盒形/胶囊形的等效半范围。</summary> |
| `ConeSettings ConeSettings = ConeSettings.Default` | 224 | summary>锥形衰减参数。</summary> |
| `Vector3 ConeForward = new Vector3(0f, 0f, -1f)` | 227 | summary>锥形前向方向。</summary> |
| `float StereoSpread = 0.5f` | 230 | summary>立体声扩展 [0,1]。</summary> |
| `bool DopplerEnabled = true` | 233 | summary>是否启用多普勒效应。</summary> |
| `float DopplerFactor = 1f` | 236 | summary>多普勒强度倍率。</summary> |
| `bool AirAbsorptionEnabled = false` | 239 | summary>是否启用空气吸收。</summary> |
| `float AirAbsorptionAmount = 0.5f` | 242 | summary>空气吸收强度 [0,1]。</summary> |
| `bool ListenerFocusEnabled = false` | 245 | summary>是否启用听者聚焦。</summary> |
| `float ListenerFocusGain = 1.2f` | 248 | summary>听者聚焦增益倍率。</summary> |
| `float ListenerFocusAngle = 45f` | 251 | summary>听者聚焦半角（度）。</summary> |
| `bool OcclusionEnabled = false` | 254 | summary>是否启用遮挡。</summary> |
| `float OcclusionVolumeAttenuation = 0.4f` | 257 | summary>被遮挡时的音量衰减系数 [0,1]。</summary> |
| `float OcclusionLowpassCutoff = 800f` | 260 | summary>被遮挡时的低通截止频率（Hz）。</summary> |
| `float ReverbSend = 0f` | 263 | summary>混响发送量 [0,1]。</summary> |
| `int Priority = 0` | 266 | summary>优先级。</summary> |
| `float ComputeAttenuation(Vector3 sourcePos, Vector3 listenerPos, Quaternion listenerRot)` | 274 | summary> |
| `float ComputeDopplerPitch(Vector3 sourceVel, Vector3 listenerVel)` | 384 | summary> |
| `float ComputeAirAbsorptionCutoff(float distance)` | 400 | summary>计算空气吸收低通截止频率。</summary> |
| `float ComputeDirectivityFactor(Vector3 sourcePos, Vector3 sourceForward,` | 410 | summary>计算方向性因子 [0,1]。声源前向方向的增益加权。</summary> |
| `float ComputeReverbSend(float distance)` | 429 | summary>计算环境混响发送量。距离越远发送量越高。</summary> |
| `static SoundAttenuationSettings Default` | 436 |  |

#### `YamaEngine.Audio.SoundAttenuationComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:440`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>ECS 组件：把 SoundAttenuationSettings 绑定到实体。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SoundAttenuationSettings Settings` | 442 |  |
| `Guid BoundInstanceId` | 443 |  |
| `string? ClassName` | 444 |  |
| `SoundConcurrency? Concurrency` | 445 |  |
| `SoundAttenuationComponent(SoundAttenuationSettings? settings = null,` | 447 |  |

#### `YamaEngine.Audio.SoundClass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:466`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 声音类（对齐 UE5 SoundClass）。层级化音量/音调控制： / 最终音量 = 沿父链累乘(Volume) * VolumeAdjuster。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 468 |  |
| `float Volume = 1f` | 469 |  |
| `float Pitch = 1f` | 470 |  |
| `float VolumeAdjuster = 1f` | 471 |  |
| `float PitchAdjuster = 1f` | 472 |  |
| `bool Muted` | 473 |  |
| `bool Solo` | 474 |  |
| `float PassiveVolumeMix = 0f` | 475 |  |
| `List<SoundClass> ChildClasses = new()` | 476 |  |
| `SoundClass? Parent` | 477 |  |
| `SoundClass(string name)` | 479 |  |

#### `YamaEngine.Audio.SoundClassTree`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:486`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 声音类树（对齐 UE5 SoundClass 树）。 / 默认创建 Master 为根，下挂 Music/SFX/Voice/Ambient/UI。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string RootName = "Master"` | 489 |  |
| `SoundClassTree()` | 491 |  |
| `SoundClass Register(string name, string? parent)` | 501 |  |
| `SoundClass? GetClass(string name)` | 519 |  |
| `bool HasClass(string name)` | 524 |  |
| `float ComputeFinalVolume(string name)` | 526 |  |
| `float ComputeFinalPitch(string name)` | 542 |  |
| `void SetVolume(string name, float volume)` | 551 |  |
| `void SetVolumeAdjuster(string name, float adjuster)` | 557 |  |
| `void SetPitchAdjuster(string name, float adjuster)` | 563 |  |
| `void SetMuted(string name, bool muted)` | 569 |  |
| `void SetSolo(string name, bool solo)` | 574 |  |
| `bool AnySoloInTree()` | 579 |  |
| `void ResetAdjusters()` | 586 |  |
| `IEnumerable<SoundClass> AllClasses` | 595 |  |

#### `YamaEngine.Audio.SoundMixClassOverride`

- 类别：`public struct`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:602`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ClassName` | 604 |  |
| `float Volume` | 605 |  |
| `float Pitch` | 606 |  |
| `SoundMixClassOverride(string className, float volume = -1f, float pitch = -1f)` | 608 |  |

#### `YamaEngine.Audio.SoundMix`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:620`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 声音混音（对齐 UE5 SoundMix）。临时覆盖若干声音类的音量/音调， / 支持淡入淡出与持续时间。多个混音以栈式叠加。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "SoundMix"` | 622 |  |
| `List<SoundMixClassOverride> ClassOverrides = new()` | 623 |  |
| `float FadeInTime = 0.5f` | 624 |  |
| `float FadeOutTime = 0.5f` | 625 |  |
| `float Duration = 0f` | 626 |  |
| `bool bApplyToChildren = true` | 627 |  |
| `void AddOverride(string className, float volume = -1f, float pitch = -1f)` | 629 |  |

#### `YamaEngine.Audio.ActiveMixState`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:635`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SoundMix Mix` | 637 |  |
| `float Elapsed` | 638 |  |
| `float CurrentWeight` | 639 |  |
| `bool Popping` | 640 |  |
| `float PopElapsed` | 641 |  |
| `ActiveMixState(SoundMix mix)` | 643 |  |

#### `YamaEngine.Audio.SoundMixManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:649`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 混音管理器。维护激活混音栈，每帧按淡入淡出插值各声音类的有效音量。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ActiveMixCount` | 652 |  |
| `void PushMix(SoundMix mix)` | 654 |  |
| `void PopMix(SoundMix mix)` | 662 |  |
| `void ClearAllMixes()` | 669 |  |
| `void Update(float dt, SoundClassTree tree)` | 671 |  |

#### `YamaEngine.Audio.SoundConcurrency`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:753`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxConcurrency = 8` | 755 |  |
| `ConcurrencyResolution Resolution = ConcurrencyResolution.StopOldest` | 756 |  |
| `string ConcurrencyGroup = "Default"` | 757 |  |
| `bool VirtualizeWhenExceeded = false` | 758 |  |

#### `YamaEngine.Audio.ConcurrencyEntry`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:761`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid InstanceId` | 763 |  |
| `Vector3 Position` | 764 |  |
| `float EffectiveVolume` | 765 |  |
| `DateTime StartTime` | 766 |  |
| `string Group` | 767 |  |

#### `YamaEngine.Audio.SoundConcurrencyManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:771`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>并发管理器。注册实例并按策略裁剪超限实例。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SoundConcurrencyManager(AudioSystem audio)` | 777 |  |
| `void RegisterSettings(SoundConcurrency concurrency)` | 782 |  |
| `void RegisterInstance(AudioInstance inst, SoundConcurrency concurrency,` | 790 |  |
| `void Update(float dt, AudioSystem audio, AudioListener? listener)` | 847 |  |

#### `YamaEngine.Audio.InstanceSpatialState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:871`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid InstanceId` | 873 |  |
| `float AuthoredVolume = 1f` | 874 |  |
| `float AuthoredPitch = 1f` | 875 |  |
| `SoundAttenuationSettings Settings` | 876 |  |
| `string? ClassName` | 877 |  |
| `SoundConcurrency? Concurrency` | 878 |  |
| `DateTime RegisterTime` | 879 |  |
| `DateTime? FadeOutStartTime` | 880 |  |
| `bool FadingIn` | 881 |  |
| `bool FadingOut` | 882 |  |
| `float FadeInDuration` | 883 |  |
| `float FadeOutDuration` | 884 |  |
| `bool IsVirtualized` | 885 |  |
| `float CachedVolumeFactor = 1f` | 886 |  |
| `float CachedDistance` | 887 |  |
| `int Priority` | 888 |  |
| `int EntityId = -1` | 889 |  |
| `Vector3 Position` | 890 |  |
| `float CachedReverbSend` | 891 |  |
| `float CachedLowpassCutoff` | 892 |  |

#### `YamaEngine.Audio.VoiceVirtualizationSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:899`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 声音虚拟化系统（对齐 UE5 Voice Virtualization）。 / 活跃声音数超过上限时，按优先级 + 距离排序，低优先级声音被虚拟化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxActiveVoices = 32` | 901 |  |
| `VoiceVirtualizationSystem(AudioSystem audio)` | 904 |  |
| `void Update(float dt, Dictionary<Guid, InstanceSpatialState> states, AudioListener listener)` | 909 |  |

#### `YamaEngine.Audio.SoundAttenuator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:984`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 空间化器（对齐 UE5 Spatialization）。每帧把衰减 / Doppler / 遮挡 / AirAbsorption / 应用到 Volume / Pitch / Pan。支持 HRTF 近似和立体声声像计算。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float SpeedOfSound = 343f` | 986 |  |
| `bool EnableHRTF = false` | 989 | summary>是否启用 HRTF 近似。</summary> |
| `SpatializationResult ApplyAttenuation(AudioInstance inst,` | 994 | summary> |
| `float ComputePan(Vector3 sourcePos, AudioListener listener, float spread = 1f)` | 1094 | summary>计算立体声声像 [-1,1]。</summary> |
| `bool OcclusionTrace(Vector3 sourcePos, Vector3 listenerPos, IPhysicsWorld physics)` | 1132 | summary>遮挡射线检测。</summary> |

#### `YamaEngine.Audio.SoundCueResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:1154`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioClip? Clip` | 1156 |  |
| `float Volume = 1f` | 1157 |  |
| `float Pitch = 1f` | 1158 |  |
| `bool Loop` | 1159 |  |
| `float Delay` | 1160 |  |
| `SoundAttenuationSettings? Attenuation` | 1161 |  |
| `SoundConcurrency? Concurrency` | 1162 |  |
| `string? ClassName` | 1163 |  |
| `int Priority` | 1164 |  |

#### `YamaEngine.Audio.SoundCueNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:1167`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SoundCueNodeType Type` | 1169 |  |
| `abstract SoundCueResult Evaluate()` | 1170 |  |

#### `YamaEngine.Audio.WavePlayerNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:1173`
- 继承/泛型尾缀：`: SoundCueNode`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AudioClip? Clip` | 1175 |  |
| `float Volume = 1f` | 1176 |  |
| `float Pitch = 1f` | 1177 |  |
| `WavePlayerNode(AudioClip? clip = null)` | 1179 |  |
| `override SoundCueResult Evaluate()` | 1180 |  |

#### `YamaEngine.Audio.RandomNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:1186`
- 继承/泛型尾缀：`: SoundCueNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<SoundCueNode> Inputs = new()` | 1188 |  |
| `RandomNode()` | 1190 |  |
| `override SoundCueResult Evaluate()` | 1191 |  |

#### `YamaEngine.Audio.LoopNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:1199`
- 继承/泛型尾缀：`: SoundCueNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SoundCueNode? Input` | 1201 |  |
| `LoopNode(SoundCueNode? input = null)` | 1202 |  |
| `override SoundCueResult Evaluate()` | 1203 |  |

#### `YamaEngine.Audio.DelayNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:1211`
- 继承/泛型尾缀：`: SoundCueNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SoundCueNode? Input` | 1213 |  |
| `float Delay = 0f` | 1214 |  |
| `DelayNode(SoundCueNode? input = null, float delay = 0f)` | 1215 |  |
| `override SoundCueResult Evaluate()` | 1217 |  |

#### `YamaEngine.Audio.ModulatorNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:1225`
- 继承/泛型尾缀：`: SoundCueNode`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SoundCueNode? Input` | 1227 |  |
| `float VolumeModulation = 0f` | 1228 |  |
| `float PitchModulation = 0f` | 1229 |  |
| `ModulatorNode(SoundCueNode? input = null)` | 1231 |  |
| `override SoundCueResult Evaluate()` | 1232 |  |

#### `YamaEngine.Audio.AttenuationNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:1243`
- 继承/泛型尾缀：`: SoundCueNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SoundCueNode? Input` | 1245 |  |
| `SoundAttenuationSettings? Attenuation` | 1246 |  |
| `AttenuationNode(SoundCueNode? input = null, SoundAttenuationSettings? atten = null)` | 1247 |  |
| `override SoundCueResult Evaluate()` | 1249 |  |

#### `YamaEngine.Audio.ConcurrencyNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:1258`
- 继承/泛型尾缀：`: SoundCueNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SoundCueNode? Input` | 1260 |  |
| `SoundConcurrency? Concurrency` | 1261 |  |
| `ConcurrencyNode(SoundCueNode? input = null, SoundConcurrency? concurrency = null)` | 1262 |  |
| `override SoundCueResult Evaluate()` | 1264 |  |

#### `YamaEngine.Audio.ClassNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:1272`
- 继承/泛型尾缀：`: SoundCueNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SoundCueNode? Input` | 1274 |  |
| `string? ClassName` | 1275 |  |
| `ClassNode(SoundCueNode? input = null, string? className = null)` | 1276 |  |
| `override SoundCueResult Evaluate()` | 1278 |  |

#### `YamaEngine.Audio.MixerNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:1286`
- 继承/泛型尾缀：`: SoundCueNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<SoundCueNode> Inputs = new()` | 1288 |  |
| `MixerNode()` | 1289 |  |
| `override SoundCueResult Evaluate()` | 1290 |  |

#### `YamaEngine.Audio.SoundCue`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:1305`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 声音提示（对齐 UE5 SoundCue）。持有根节点，求值后得到最终播放参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SoundCueNode? Root` | 1307 |  |
| `string Name = "SoundCue"` | 1308 |  |
| `SoundCueResult Evaluate()` | 1310 |  |
| `static SoundCue FromClip(AudioClip clip, SoundAttenuationSettings? atten = null, string? className = null)` | 1315 |  |

#### `YamaEngine.Audio.SoundCuePlayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:1325`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>SoundCue 播放器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SoundCuePlayer(AudioSystem audio, SoundAttenuationSystem attenuationSystem)` | 1330 |  |
| `AudioInstance? Play(SoundCue cue, Vector3 position)` | 1336 |  |

#### `YamaEngine.Audio.SoundAttenuationSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/SoundAttenuationSystem.cs:1355`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 声音衰减系统（对齐 UE5 Audio Engine 顶层调度）。实现 ISystem。 / 每帧：取 AudioSystem 的所有实例 + 监听者，对带 SoundAttenuationComponent

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1357 |  |
| `SoundAttenuationSettings DefaultSettings = SoundAttenuationSettings.Default` | 1368 |  |
| `IPhysicsWorld? PhysicsWorld` | 1369 |  |
| `AudioListener Listener = new AudioListener` | 1371 |  |
| `SoundClassTree ClassTree` | 1378 |  |
| `SoundMixManager MixManager` | 1379 |  |
| `SoundConcurrencyManager ConcurrencyManager` | 1380 |  |
| `VoiceVirtualizationSystem Virtualization` | 1381 |  |
| `SoundAttenuator Spatializer` | 1382 |  |
| `SoundCuePlayer CuePlayer` | 1383 |  |
| `SoundAttenuationSystem(AudioSystem audio)` | 1385 |  |
| `void Update(float dt, EntityComponentSystem ecs)` | 1396 |  |
| `AudioInstance? PlayWithAttenuation(SoundCue cue, Vector3 position)` | 1556 |  |
| `AudioInstance? PlayWithAttenuation(AudioClip? clip, Vector3 position,` | 1590 |  |
| `AudioInstance? PlayForEntity(int entityId, EntityComponentSystem ecs,` | 1621 |  |
| `void SyncClassVolumesToBuses()` | 1647 |  |
| `void StopInstance(Guid instanceId, float fadeOut = 0f)` | 1657 |  |
| `int SpatializedInstanceCount` | 1678 |  |

### 源文件 `YamaEngine/Audio/VorbisDecoder.cs`

该文件 2389 行；下列 4 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Text`

#### `YamaEngine.Audio.VorbisDecoder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/VorbisDecoder.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / Vorbis解码器 - OGG容器 + Vorbis I 完整解码实现。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VorbisInfo Info` | 29 |  |
| `bool IsLoaded` | 30 |  |

#### `YamaEngine.Audio.VorbisInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/VorbisDecoder.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / Vorbis流信息 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SampleRate` | 37 |  |
| `int Channels` | 38 |  |
| `int Blocksize0` | 39 |  |
| `int Blocksize1` | 40 |  |
| `long NumSamples` | 41 |  |
| `int BitrateNominal` | 42 |  |
| `int BitrateUpper` | 43 |  |
| `int BitrateLower` | 44 |  |
| `string Vendor` | 45 |  |
| `string Title` | 46 |  |
| `string Artist` | 47 |  |
| `string Album` | 48 |  |
| `VorbisInfo Load(byte[] data)` | 58 | summary> |
| `VorbisInfo Load(string path)` | 84 |  |
| `float[] DecodeAll()` | 89 | summary> |
| `void Reset()` | 113 |  |
| `byte[] Data` | 124 |  |
| `long Granule = -1` | 125 |  |
| `bool Eos` | 126 |  |
| `int Serial` | 127 |  |
| `void Init(byte[] buf)` | 245 |  |
| `int BitPosition` | 250 |  |
| `uint ReadBits(int n)` | 264 | summary>读取 n 位 (LSB-first: 首读位在返回值低位)。流不足抛异常。</summary> |
| `uint ReadBit()` | 277 |  |
| `long Look(int n)` | 280 | summary>窥视 n 位 (不消耗); 不足返回 -1。</summary> |
| `void Adv(int n)` | 287 |  |
| `int ReadBitsSigned(int n)` | 297 | summary>带符号 n 位补码。</summary> |

#### `YamaEngine.Audio.VorbisCodebook`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/VorbisDecoder.cs:333`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：36
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Dim, Entries` | 335 |  |
| `int[] LengthList` | 336 |  |
| `int MapType` | 337 |  |
| `long QMin, QDelta` | 338 |  |
| `int QQuant, QSequenceP` | 339 |  |
| `int[] QuantList` | 340 |  |
| `int UsedEntries` | 342 |  |
| `float[] ValueList;   // packed * dim` | 343 |  |
| `int[] DecIndex;      // packed → 原始 entry` | 344 |  |
| `int[] TreeLeft, TreeRight, TreeValue` | 345 |  |
| `static float[] BookUnquantize(VorbisCodebook b, int n, int[] sparsemap)` | 377 | summary>构建码本解码树与反量化值表。</summary> |
| `int Type; // 0 or 1` | 735 |  |
| `int Order, Rate, BarkMap, AmpBits, AmpDb, NumBooks` | 737 |  |
| `int[] Books` | 738 |  |
| `int Partitions` | 740 |  |
| `int[] PartitionClass` | 741 |  |
| `int[] ClassDim, ClassSubs, ClassBook` | 742 |  |
| `int[][] ClassSubbook` | 743 |  |
| `int Mult, Rangebits` | 744 |  |
| `int[] Postlist` | 745 |  |
| `int Posts, QuantQ` | 747 |  |
| `int[] ForwardIndex, ReverseIndex, SortedIndex, Loneighbor, Hineighbor` | 748 |  |
| `int Type; // 0,1,2` | 1138 |  |
| `int Begin, End, Grouping, Partitions, GroupBook` | 1139 |  |
| `int[] SecondStages` | 1140 |  |
| `int[] Booklist` | 1141 |  |
| `int Partvals` | 1142 |  |
| `VorbisCodebook Phrasebook` | 1144 |  |
| `VorbisCodebook[][] PartBooks` | 1145 |  |
| `int Stages` | 1146 |  |
| `int[][] Decodemap` | 1147 |  |
| `int Submaps` | 1357 |  |
| `int CouplingSteps` | 1358 |  |
| `int[] CouplingMag, CouplingAng` | 1359 |  |
| `int[] Chmuxlist` | 1360 |  |
| `int[] Floorsubmap, Residuesubmap` | 1361 |  |

#### `YamaEngine.Audio.MdctLookup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/VorbisDecoder.cs:1421`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int N, Log2n` | 1423 |  |
| `float[] Trig` | 1424 |  |
| `int[] Bitrev` | 1425 |  |
| `static MdctLookup MdctInit(int n)` | 1430 |  |
| `static void MdctButterflies(MdctLookup init, float[] x, int xOff, int points)` | 1674 |  |
| `static void MdctBitreverse(MdctLookup init, float[] x, int xOff)` | 1694 |  |
| `void MdctBackward(MdctLookup init, float[] input, int inOff, float[] output, int outOff)` | 1747 |  |
| `int BlockFlag, WindowType, TransformType, Mapping` | 2183 |  |
| `static void IMDCT(double[] input, double[] output, int N)` | 2357 | summary> |
| `static double[] VorbisWindow(int N)` | 2378 | summary> |

### 源文件 `YamaEngine/Audio/WasapiAudioOutput.cs`

该文件 302 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Runtime.InteropServices`, `System.Threading`

#### `YamaEngine.Audio.WasapiAudioOutput`

- 类别：`public class`
- 声明位置：`YamaEngine/Audio/WasapiAudioOutput.cs:22`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / WASAPI 音频输出驱动 — 将混音后的音频缓冲区写入系统音频设备。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ushort wFormatTag` | 75 |  |
| `ushort nChannels` | 76 |  |
| `uint nSamplesPerSec` | 77 |  |
| `uint nAvgBytesPerSec` | 78 |  |
| `ushort nBlockAlign` | 79 |  |
| `ushort wBitsPerSample` | 80 |  |
| `ushort cbSize` | 81 |  |
| `delegate void AudioCallback(float[] buffer, int frames, int channels)` | 107 | summary>音频回调 — 由外部提供混音数据。</summary> |
| `event AudioCallback? OnAudioCallback` | 108 |  |
| `int SampleRate` | 110 |  |
| `int Channels` | 111 |  |
| `int BufferFrames` | 112 |  |
| `bool IsInitialized` | 113 |  |
| `void Initialize()` | 122 | summary> |
| `void Start()` | 193 | summary> |
| `void Stop()` | 214 | summary> |
| `void Dispose()` | 275 |  |

### 源文件 `YamaEngine/Audio/WwiseAudioSystem.cs`

该文件 620 行；下列 14 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Audio.WwiseNative`

- 类别：`public static class`
- 声明位置：`YamaEngine/Audio/WwiseAudioSystem.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：remarks> / Wwise 官方提供 C# 绑定 (WwiseSharp / AK.Wwise.API)，但此处提供零依赖 P/Invoke / 以确保编译通过。实际项目中应引用 Wwise SDK 的 C# 封装或 NuGet 包。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int AK_Success = 0` | 90 |  |
| `const int AK_Fail = 1` | 91 |  |
| `const int AK_PartialSuccess = 2` | 92 |  |
| `const int AK_NotInitialized = 3` | 93 |  |
| `const int AK_InvalidParameter = 7` | 94 |  |
| `const int IDNotFound = 9` | 95 |  |
| `const int BankAlreadyLoaded = 28` | 96 |  |

#### `YamaEngine.Audio.AkTransform`

- 类别：`public struct`
- 声明位置：`YamaEngine/Audio/WwiseAudioSystem.cs:101`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 103 |  |
| `Vector3 OrientationFront` | 104 |  |
| `Vector3 OrientationTop` | 105 |  |
| `static AkTransform FromMatrix(Matrix4x4 m)` | 107 |  |
| `static AkTransform FromPositionForwardUp(Vector3 pos, Vector3 forward, Vector3 up)` | 117 |  |

#### `YamaEngine.Audio.WwiseActionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/WwiseAudioSystem.cs:129`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`

#### `YamaEngine.Audio.WwiseFadeCurve`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/WwiseAudioSystem.cs:137`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`

#### `YamaEngine.Audio.WwisePreparationType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Audio/WwiseAudioSystem.cs:148`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Audio`

#### `YamaEngine.Audio.WwiseBank`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/WwiseAudioSystem.cs:155`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint BankID` | 157 |  |
| `string BankName` | 158 |  |
| `bool IsLoaded` | 159 |  |
| `WwiseBank(uint bankID, string bankName)` | 161 |  |
| `bool Load(int memoryPoolId = -1)` | 167 |  |
| `bool Unload(IntPtr? memoryPoolId = null)` | 176 |  |
| `void Dispose()` | 185 |  |

#### `YamaEngine.Audio.WwiseEvent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/WwiseAudioSystem.cs:189`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint EventID` | 191 |  |
| `string EventName` | 192 |  |
| `WwiseEvent(uint eventID, string eventName)` | 194 |  |
| `uint Post(ulong gameObjectID)` | 201 | summary>在指定游戏对象上播放事件，返回 PlayingID。</summary> |
| `int ExecuteAction(WwiseActionType action, ulong gameObjectID, int transitionMs = 0, WwiseFadeCurve curve = WwiseFadeCurve.Linear)` | 206 |  |
| `static uint PostByName(string eventName, ulong gameObjectID)` | 211 |  |

#### `YamaEngine.Audio.WwiseRTPC`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/WwiseAudioSystem.cs:220`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint RTPCID` | 222 |  |
| `string RTPCName` | 223 |  |
| `WwiseRTPC(uint id, string name)` | 225 |  |
| `bool SetValue(float value, ulong gameObjectID = ulong.MaxValue, int transitionMs = 0)` | 231 |  |
| `float GetValue(ulong gameObjectID = ulong.MaxValue)` | 241 |  |

#### `YamaEngine.Audio.WwiseSwitch`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/WwiseAudioSystem.cs:250`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint SwitchGroupID` | 252 |  |
| `string SwitchGroupName` | 253 |  |
| `WwiseSwitch(uint groupID, string groupName)` | 255 |  |
| `bool Set(uint switchStateID, ulong gameObjectID)` | 261 |  |
| `bool Set(string switchStateName, ulong gameObjectID)` | 266 |  |

#### `YamaEngine.Audio.WwiseState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/WwiseAudioSystem.cs:272`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint StateGroupID` | 274 |  |
| `string StateGroupName` | 275 |  |
| `WwiseState(uint groupID, string groupName)` | 277 |  |
| `bool Set(uint stateID)` | 283 |  |
| `bool Set(string stateName)` | 288 |  |

#### `YamaEngine.Audio.WwiseBus`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/WwiseAudioSystem.cs:295`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Audio`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint BusID` | 297 |  |
| `string BusName` | 298 |  |
| `float Volume` | 299 |  |
| `WwiseBus(uint busID, string busName)` | 301 |  |
| `bool SetVolume(float volume)` | 307 |  |
| `bool ResetVolume()` | 316 |  |
| `void Dispose()` | 322 |  |

#### `YamaEngine.Audio.WwiseAudioSource`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/WwiseAudioSystem.cs:330`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / 模拟 Unity AudioSource 的 Wwise 封装。 / 每个 WwiseAudioSource 绑定到一个 ECS Entity（通过 GameObjectID）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong GameObjectID` | 332 |  |
| `string Name` | 333 |  |
| `Vector3 Position` | 336 |  |
| `Vector3 Forward` | 337 |  |
| `Vector3 Up` | 338 |  |
| `float ScalingFactor` | 339 |  |
| `IReadOnlyList<uint> ActivePlayingIDs` | 343 |  |
| `WwiseAudioSource(ulong gameObjectID, string? name = null)` | 345 |  |
| `uint PlayEvent(uint eventID)` | 352 |  |
| `uint PlayEvent(WwiseEvent evt)` | 359 |  |
| `void StopAll()` | 361 |  |
| `void StopEvent(uint playingID, int fadeMs = 0)` | 367 |  |
| `void SetSwitch(WwiseSwitch sw, string stateName)` | 373 |  |
| `void SetRTPC(WwiseRTPC rtpc, float value, int transitionMs = 0)` | 374 |  |
| `void PostTrigger(string triggerName)` | 375 |  |
| `void UpdateTransform()` | 377 |  |
| `void Dispose()` | 385 |  |

#### `YamaEngine.Audio.WwiseAudioListener`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/WwiseAudioSystem.cs:394`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary>模拟 Unity AudioListener —— Wwise 主监听器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint ListenerIndex` | 396 |  |
| `Vector3 Position` | 397 |  |
| `Vector3 Forward` | 398 |  |
| `Vector3 Up` | 399 |  |
| `Vector3 Velocity` | 400 |  |
| `float ScalingFactor` | 401 |  |
| `WwiseAudioListener(uint index = 0)` | 403 |  |
| `void Update()` | 408 |  |
| `void Dispose()` | 415 |  |

#### `YamaEngine.Audio.WwiseAudioSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Audio/WwiseAudioSystem.cs:422`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Audio`
- 源码注释摘要：summary> / Wwise 音频系统主管理器。提供与 FMODAudioSystem 同等级别的引擎集成接口。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static WwiseAudioSystem? Instance` | 424 |  |
| `bool IsInitialized` | 436 |  |
| `IReadOnlyDictionary<uint, WwiseBank> Banks` | 437 |  |
| `IReadOnlyDictionary<ulong, WwiseAudioSource> Sources` | 438 |  |
| `bool Initialize()` | 441 |  |
| `void Shutdown()` | 461 |  |
| `void Dispose()` | 477 |  |
| `void Update()` | 480 |  |
| `WwiseBank? LoadBank(string bankName, int memoryPoolId = -1)` | 487 |  |
| `bool UnloadBank(string bankName)` | 502 |  |
| `WwiseEvent RegisterEvent(uint eventID, string eventName)` | 515 |  |
| `uint PostEvent(uint eventID, ulong gameObjectID)` | 522 |  |
| `WwiseRTPC RegisterRTPC(uint rtpcID, string rtpcName)` | 530 |  |
| `bool SetRTPC(uint rtpcID, float value, ulong gameObjectID = ulong.MaxValue)` | 537 |  |
| `WwiseSwitch RegisterSwitch(uint groupID, string groupName)` | 545 |  |
| `WwiseState RegisterState(uint groupID, string groupName)` | 552 |  |
| `WwiseBus RegisterBus(uint busID, string busName)` | 560 |  |
| `bool SetBusVolume(string busName, float volume)` | 567 |  |
| `WwiseAudioSource CreateSource(ulong gameObjectID, string? name = null)` | 573 |  |
| `void DestroySource(ulong gameObjectID)` | 583 |  |
| `WwiseAudioListener CreateListener(uint index = 0)` | 593 |  |
| `void UpdateListeners()` | 600 |  |
| `static uint AkHash(string str)` | 608 | summary>Wwise 字符串哈希 —— 模拟 AK::SoundEngine::GetIDFromString</summary> |

