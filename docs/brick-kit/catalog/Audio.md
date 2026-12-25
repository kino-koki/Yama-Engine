# 组件目录 · Audio

> 200 个组件，命名空间 `YamaEngine.Bricks.Audio`。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 本域组件索引

| # | 组件 | 概念 | 变体 | 登记 ticks |
| ---: | --- | --- | --- | ---: |
| 1 | `BkAudSourceCompact` | Source | 紧凑布局 | 80 |
| 2 | `BkAudSourceFast` | Source | 热路径优先 | 63 |
| 3 | `BkAudSourcePooled` | Source | 池化复用 | 80 |
| 4 | `BkAudSourceBatched` | Source | 批处理 | 65 |
| 5 | `BkAudSourceCached` | Source | 缓存结果 | 88 |
| 6 | `BkAudSourceStreamed` | Source | 流式加载 | 106 |
| 7 | `BkAudSourceShared` | Source | 共享配置 | 67 |
| 8 | `BkAudSourceDeterministic` | Source | 确定性 | 90 |
| 9 | `BkAudSourceIncremental` | Source | 增量更新 | 79 |
| 10 | `BkAudSourceVerified` | Source | 强校验 | 116 |
| 11 | `BkAudListenerCompact` | Listener | 紧凑布局 | 80 |
| 12 | `BkAudListenerFast` | Listener | 热路径优先 | 63 |
| 13 | `BkAudListenerPooled` | Listener | 池化复用 | 80 |
| 14 | `BkAudListenerBatched` | Listener | 批处理 | 65 |
| 15 | `BkAudListenerCached` | Listener | 缓存结果 | 88 |
| 16 | `BkAudListenerStreamed` | Listener | 流式加载 | 106 |
| 17 | `BkAudListenerShared` | Listener | 共享配置 | 67 |
| 18 | `BkAudListenerDeterministic` | Listener | 确定性 | 90 |
| 19 | `BkAudListenerIncremental` | Listener | 增量更新 | 79 |
| 20 | `BkAudListenerVerified` | Listener | 强校验 | 116 |
| 21 | `BkAudMixerCompact` | Mixer | 紧凑布局 | 80 |
| 22 | `BkAudMixerFast` | Mixer | 热路径优先 | 63 |
| 23 | `BkAudMixerPooled` | Mixer | 池化复用 | 80 |
| 24 | `BkAudMixerBatched` | Mixer | 批处理 | 65 |
| 25 | `BkAudMixerCached` | Mixer | 缓存结果 | 88 |
| 26 | `BkAudMixerStreamed` | Mixer | 流式加载 | 106 |
| 27 | `BkAudMixerShared` | Mixer | 共享配置 | 67 |
| 28 | `BkAudMixerDeterministic` | Mixer | 确定性 | 90 |
| 29 | `BkAudMixerIncremental` | Mixer | 增量更新 | 79 |
| 30 | `BkAudMixerVerified` | Mixer | 强校验 | 116 |
| 31 | `BkAudBusCompact` | Bus | 紧凑布局 | 80 |
| 32 | `BkAudBusFast` | Bus | 热路径优先 | 63 |
| 33 | `BkAudBusPooled` | Bus | 池化复用 | 80 |
| 34 | `BkAudBusBatched` | Bus | 批处理 | 65 |
| 35 | `BkAudBusCached` | Bus | 缓存结果 | 88 |
| 36 | `BkAudBusStreamed` | Bus | 流式加载 | 106 |
| 37 | `BkAudBusShared` | Bus | 共享配置 | 67 |
| 38 | `BkAudBusDeterministic` | Bus | 确定性 | 90 |
| 39 | `BkAudBusIncremental` | Bus | 增量更新 | 79 |
| 40 | `BkAudBusVerified` | Bus | 强校验 | 116 |
| 41 | `BkAudFilterCompact` | Filter | 紧凑布局 | 80 |
| 42 | `BkAudFilterFast` | Filter | 热路径优先 | 63 |
| 43 | `BkAudFilterPooled` | Filter | 池化复用 | 80 |
| 44 | `BkAudFilterBatched` | Filter | 批处理 | 65 |
| 45 | `BkAudFilterCached` | Filter | 缓存结果 | 88 |
| 46 | `BkAudFilterStreamed` | Filter | 流式加载 | 106 |
| 47 | `BkAudFilterShared` | Filter | 共享配置 | 67 |
| 48 | `BkAudFilterDeterministic` | Filter | 确定性 | 90 |
| 49 | `BkAudFilterIncremental` | Filter | 增量更新 | 79 |
| 50 | `BkAudFilterVerified` | Filter | 强校验 | 116 |
| 51 | `BkAudReverbCompact` | Reverb | 紧凑布局 | 80 |
| 52 | `BkAudReverbFast` | Reverb | 热路径优先 | 63 |
| 53 | `BkAudReverbPooled` | Reverb | 池化复用 | 80 |
| 54 | `BkAudReverbBatched` | Reverb | 批处理 | 65 |
| 55 | `BkAudReverbCached` | Reverb | 缓存结果 | 88 |
| 56 | `BkAudReverbStreamed` | Reverb | 流式加载 | 106 |
| 57 | `BkAudReverbShared` | Reverb | 共享配置 | 67 |
| 58 | `BkAudReverbDeterministic` | Reverb | 确定性 | 90 |
| 59 | `BkAudReverbIncremental` | Reverb | 增量更新 | 79 |
| 60 | `BkAudReverbVerified` | Reverb | 强校验 | 116 |
| 61 | `BkAudEchoCompact` | Echo | 紧凑布局 | 80 |
| 62 | `BkAudEchoFast` | Echo | 热路径优先 | 63 |
| 63 | `BkAudEchoPooled` | Echo | 池化复用 | 80 |
| 64 | `BkAudEchoBatched` | Echo | 批处理 | 65 |
| 65 | `BkAudEchoCached` | Echo | 缓存结果 | 88 |
| 66 | `BkAudEchoStreamed` | Echo | 流式加载 | 106 |
| 67 | `BkAudEchoShared` | Echo | 共享配置 | 67 |
| 68 | `BkAudEchoDeterministic` | Echo | 确定性 | 90 |
| 69 | `BkAudEchoIncremental` | Echo | 增量更新 | 79 |
| 70 | `BkAudEchoVerified` | Echo | 强校验 | 116 |
| 71 | `BkAudCompressorCompact` | Compressor | 紧凑布局 | 80 |
| 72 | `BkAudCompressorFast` | Compressor | 热路径优先 | 63 |
| 73 | `BkAudCompressorPooled` | Compressor | 池化复用 | 80 |
| 74 | `BkAudCompressorBatched` | Compressor | 批处理 | 65 |
| 75 | `BkAudCompressorCached` | Compressor | 缓存结果 | 88 |
| 76 | `BkAudCompressorStreamed` | Compressor | 流式加载 | 106 |
| 77 | `BkAudCompressorShared` | Compressor | 共享配置 | 67 |
| 78 | `BkAudCompressorDeterministic` | Compressor | 确定性 | 90 |
| 79 | `BkAudCompressorIncremental` | Compressor | 增量更新 | 79 |
| 80 | `BkAudCompressorVerified` | Compressor | 强校验 | 116 |
| 81 | `BkAudLimiterCompact` | Limiter | 紧凑布局 | 80 |
| 82 | `BkAudLimiterFast` | Limiter | 热路径优先 | 63 |
| 83 | `BkAudLimiterPooled` | Limiter | 池化复用 | 80 |
| 84 | `BkAudLimiterBatched` | Limiter | 批处理 | 65 |
| 85 | `BkAudLimiterCached` | Limiter | 缓存结果 | 88 |
| 86 | `BkAudLimiterStreamed` | Limiter | 流式加载 | 106 |
| 87 | `BkAudLimiterShared` | Limiter | 共享配置 | 67 |
| 88 | `BkAudLimiterDeterministic` | Limiter | 确定性 | 90 |
| 89 | `BkAudLimiterIncremental` | Limiter | 增量更新 | 79 |
| 90 | `BkAudLimiterVerified` | Limiter | 强校验 | 116 |
| 91 | `BkAudSpatialCompact` | Spatial | 紧凑布局 | 80 |
| 92 | `BkAudSpatialFast` | Spatial | 热路径优先 | 63 |
| 93 | `BkAudSpatialPooled` | Spatial | 池化复用 | 80 |
| 94 | `BkAudSpatialBatched` | Spatial | 批处理 | 65 |
| 95 | `BkAudSpatialCached` | Spatial | 缓存结果 | 88 |
| 96 | `BkAudSpatialStreamed` | Spatial | 流式加载 | 106 |
| 97 | `BkAudSpatialShared` | Spatial | 共享配置 | 67 |
| 98 | `BkAudSpatialDeterministic` | Spatial | 确定性 | 90 |
| 99 | `BkAudSpatialIncremental` | Spatial | 增量更新 | 79 |
| 100 | `BkAudSpatialVerified` | Spatial | 强校验 | 116 |
| 101 | `BkAudOcclusionCompact` | Occlusion | 紧凑布局 | 80 |
| 102 | `BkAudOcclusionFast` | Occlusion | 热路径优先 | 63 |
| 103 | `BkAudOcclusionPooled` | Occlusion | 池化复用 | 80 |
| 104 | `BkAudOcclusionBatched` | Occlusion | 批处理 | 65 |
| 105 | `BkAudOcclusionCached` | Occlusion | 缓存结果 | 88 |
| 106 | `BkAudOcclusionStreamed` | Occlusion | 流式加载 | 106 |
| 107 | `BkAudOcclusionShared` | Occlusion | 共享配置 | 67 |
| 108 | `BkAudOcclusionDeterministic` | Occlusion | 确定性 | 90 |
| 109 | `BkAudOcclusionIncremental` | Occlusion | 增量更新 | 79 |
| 110 | `BkAudOcclusionVerified` | Occlusion | 强校验 | 116 |
| 111 | `BkAudDopplerCompact` | Doppler | 紧凑布局 | 80 |
| 112 | `BkAudDopplerFast` | Doppler | 热路径优先 | 63 |
| 113 | `BkAudDopplerPooled` | Doppler | 池化复用 | 80 |
| 114 | `BkAudDopplerBatched` | Doppler | 批处理 | 65 |
| 115 | `BkAudDopplerCached` | Doppler | 缓存结果 | 88 |
| 116 | `BkAudDopplerStreamed` | Doppler | 流式加载 | 106 |
| 117 | `BkAudDopplerShared` | Doppler | 共享配置 | 67 |
| 118 | `BkAudDopplerDeterministic` | Doppler | 确定性 | 90 |
| 119 | `BkAudDopplerIncremental` | Doppler | 增量更新 | 79 |
| 120 | `BkAudDopplerVerified` | Doppler | 强校验 | 116 |
| 121 | `BkAudAttenuationCompact` | Attenuation | 紧凑布局 | 80 |
| 122 | `BkAudAttenuationFast` | Attenuation | 热路径优先 | 63 |
| 123 | `BkAudAttenuationPooled` | Attenuation | 池化复用 | 80 |
| 124 | `BkAudAttenuationBatched` | Attenuation | 批处理 | 65 |
| 125 | `BkAudAttenuationCached` | Attenuation | 缓存结果 | 88 |
| 126 | `BkAudAttenuationStreamed` | Attenuation | 流式加载 | 106 |
| 127 | `BkAudAttenuationShared` | Attenuation | 共享配置 | 67 |
| 128 | `BkAudAttenuationDeterministic` | Attenuation | 确定性 | 90 |
| 129 | `BkAudAttenuationIncremental` | Attenuation | 增量更新 | 79 |
| 130 | `BkAudAttenuationVerified` | Attenuation | 强校验 | 116 |
| 131 | `BkAudStreamCompact` | Stream | 紧凑布局 | 80 |
| 132 | `BkAudStreamFast` | Stream | 热路径优先 | 63 |
| 133 | `BkAudStreamPooled` | Stream | 池化复用 | 80 |
| 134 | `BkAudStreamBatched` | Stream | 批处理 | 65 |
| 135 | `BkAudStreamCached` | Stream | 缓存结果 | 88 |
| 136 | `BkAudStreamStreamed` | Stream | 流式加载 | 106 |
| 137 | `BkAudStreamShared` | Stream | 共享配置 | 67 |
| 138 | `BkAudStreamDeterministic` | Stream | 确定性 | 90 |
| 139 | `BkAudStreamIncremental` | Stream | 增量更新 | 79 |
| 140 | `BkAudStreamVerified` | Stream | 强校验 | 116 |
| 141 | `BkAudClipCompact` | Clip | 紧凑布局 | 80 |
| 142 | `BkAudClipFast` | Clip | 热路径优先 | 63 |
| 143 | `BkAudClipPooled` | Clip | 池化复用 | 80 |
| 144 | `BkAudClipBatched` | Clip | 批处理 | 65 |
| 145 | `BkAudClipCached` | Clip | 缓存结果 | 88 |
| 146 | `BkAudClipStreamed` | Clip | 流式加载 | 106 |
| 147 | `BkAudClipShared` | Clip | 共享配置 | 67 |
| 148 | `BkAudClipDeterministic` | Clip | 确定性 | 90 |
| 149 | `BkAudClipIncremental` | Clip | 增量更新 | 79 |
| 150 | `BkAudClipVerified` | Clip | 强校验 | 116 |
| 151 | `BkAudVoiceCompact` | Voice | 紧凑布局 | 80 |
| 152 | `BkAudVoiceFast` | Voice | 热路径优先 | 63 |
| 153 | `BkAudVoicePooled` | Voice | 池化复用 | 80 |
| 154 | `BkAudVoiceBatched` | Voice | 批处理 | 65 |
| 155 | `BkAudVoiceCached` | Voice | 缓存结果 | 88 |
| 156 | `BkAudVoiceStreamed` | Voice | 流式加载 | 106 |
| 157 | `BkAudVoiceShared` | Voice | 共享配置 | 67 |
| 158 | `BkAudVoiceDeterministic` | Voice | 确定性 | 90 |
| 159 | `BkAudVoiceIncremental` | Voice | 增量更新 | 79 |
| 160 | `BkAudVoiceVerified` | Voice | 强校验 | 116 |
| 161 | `BkAudGroupCompact` | Group | 紧凑布局 | 80 |
| 162 | `BkAudGroupFast` | Group | 热路径优先 | 63 |
| 163 | `BkAudGroupPooled` | Group | 池化复用 | 80 |
| 164 | `BkAudGroupBatched` | Group | 批处理 | 65 |
| 165 | `BkAudGroupCached` | Group | 缓存结果 | 88 |
| 166 | `BkAudGroupStreamed` | Group | 流式加载 | 106 |
| 167 | `BkAudGroupShared` | Group | 共享配置 | 67 |
| 168 | `BkAudGroupDeterministic` | Group | 确定性 | 90 |
| 169 | `BkAudGroupIncremental` | Group | 增量更新 | 79 |
| 170 | `BkAudGroupVerified` | Group | 强校验 | 116 |
| 171 | `BkAudSnapshotCompact` | Snapshot | 紧凑布局 | 80 |
| 172 | `BkAudSnapshotFast` | Snapshot | 热路径优先 | 63 |
| 173 | `BkAudSnapshotPooled` | Snapshot | 池化复用 | 80 |
| 174 | `BkAudSnapshotBatched` | Snapshot | 批处理 | 65 |
| 175 | `BkAudSnapshotCached` | Snapshot | 缓存结果 | 88 |
| 176 | `BkAudSnapshotStreamed` | Snapshot | 流式加载 | 106 |
| 177 | `BkAudSnapshotShared` | Snapshot | 共享配置 | 67 |
| 178 | `BkAudSnapshotDeterministic` | Snapshot | 确定性 | 90 |
| 179 | `BkAudSnapshotIncremental` | Snapshot | 增量更新 | 79 |
| 180 | `BkAudSnapshotVerified` | Snapshot | 强校验 | 116 |
| 181 | `BkAudPanningCompact` | Panning | 紧凑布局 | 80 |
| 182 | `BkAudPanningFast` | Panning | 热路径优先 | 63 |
| 183 | `BkAudPanningPooled` | Panning | 池化复用 | 80 |
| 184 | `BkAudPanningBatched` | Panning | 批处理 | 65 |
| 185 | `BkAudPanningCached` | Panning | 缓存结果 | 88 |
| 186 | `BkAudPanningStreamed` | Panning | 流式加载 | 106 |
| 187 | `BkAudPanningShared` | Panning | 共享配置 | 67 |
| 188 | `BkAudPanningDeterministic` | Panning | 确定性 | 90 |
| 189 | `BkAudPanningIncremental` | Panning | 增量更新 | 79 |
| 190 | `BkAudPanningVerified` | Panning | 强校验 | 116 |
| 191 | `BkAudGainCompact` | Gain | 紧凑布局 | 80 |
| 192 | `BkAudGainFast` | Gain | 热路径优先 | 63 |
| 193 | `BkAudGainPooled` | Gain | 池化复用 | 80 |
| 194 | `BkAudGainBatched` | Gain | 批处理 | 65 |
| 195 | `BkAudGainCached` | Gain | 缓存结果 | 88 |
| 196 | `BkAudGainStreamed` | Gain | 流式加载 | 106 |
| 197 | `BkAudGainShared` | Gain | 共享配置 | 67 |
| 198 | `BkAudGainDeterministic` | Gain | 确定性 | 90 |
| 199 | `BkAudGainIncremental` | Gain | 增量更新 | 79 |
| 200 | `BkAudGainVerified` | Gain | 强校验 | 116 |

## 逐组件规格

### `BkAudSourceCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Source / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`125028818824288`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSourceCompact
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSourceFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Source / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`219020361256639`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSourceFast
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSourcePooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Source / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`93933786510800`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSourcePooled
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSourceBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Source / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`98754526375725`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSourceBatched
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSourceCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Source / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`6359555032603`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSourceCached
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSourceStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Source / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`45370673779406`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSourceStreamed
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSourceShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Source / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`104478395599085`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSourceShared
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSourceDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Source / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`87683148197865`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSourceDeterministic
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSourceIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Source / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`230183715837265`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSourceIncremental
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSourceVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Source / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`258986385017733`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSourceVerified
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudListenerCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Listener / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`157181927505258`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudListenerCompact
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudListenerFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Listener / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`264923103441284`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudListenerFast
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudListenerPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Listener / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`270752996159188`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudListenerPooled
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudListenerBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Listener / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`45260490778366`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudListenerBatched
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudListenerCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Listener / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`51674080201318`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudListenerCached
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudListenerStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Listener / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`155575676464221`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudListenerStreamed
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudListenerShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Listener / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`128034094095181`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudListenerShared
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudListenerDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Listener / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`248744360051189`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudListenerDeterministic
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudListenerIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Listener / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`269736918275781`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudListenerIncremental
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudListenerVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Listener / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`113138457397180`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudListenerVerified
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudMixerCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Mixer / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`233089066198084`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudMixerCompact
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudMixerFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Mixer / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`42525261008737`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudMixerFast
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudMixerPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Mixer / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`109453213991401`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudMixerPooled
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudMixerBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Mixer / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`60113281308383`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudMixerBatched
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudMixerCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Mixer / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`127430184453499`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudMixerCached
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudMixerStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Mixer / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`22379954416693`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudMixerStreamed
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudMixerShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Mixer / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23505908934524`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudMixerShared
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudMixerDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Mixer / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`177857289711400`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudMixerDeterministic
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudMixerIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Mixer / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23037450313200`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudMixerIncremental
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudMixerVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Mixer / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`71529047996769`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudMixerVerified
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudBusCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Bus / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`160928154426858`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudBusCompact
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudBusFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Bus / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`75607199639171`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudBusFast
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudBusPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Bus / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`126262684254394`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudBusPooled
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudBusBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Bus / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`25382122281442`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudBusBatched
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudBusCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Bus / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`268109679176925`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudBusCached
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudBusStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Bus / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`19650452278828`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudBusStreamed
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudBusShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Bus / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`268946925592623`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudBusShared
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudBusDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Bus / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`169839162653423`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudBusDeterministic
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudBusIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Bus / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`10852588282086`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudBusIncremental
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudBusVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Bus / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`188991410031103`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudBusVerified
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudFilterCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Filter / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`56696582254700`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudFilterCompact
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudFilterFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Filter / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`117345301933114`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudFilterFast
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudFilterPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Filter / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`208111711888185`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudFilterPooled
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudFilterBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Filter / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`157988223234296`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudFilterBatched
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudFilterCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Filter / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`86688245142221`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudFilterCached
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudFilterStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Filter / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`91625698067185`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudFilterStreamed
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudFilterShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Filter / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`281087962295522`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudFilterShared
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudFilterDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Filter / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`200324690912067`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudFilterDeterministic
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudFilterIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Filter / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`68591652600971`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudFilterIncremental
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudFilterVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Filter / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`56752542091912`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudFilterVerified
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudReverbCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Reverb / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`18777321398165`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudReverbCompact
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudReverbFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Reverb / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`107157085667120`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudReverbFast
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudReverbPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Reverb / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`268676124449058`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudReverbPooled
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudReverbBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Reverb / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`60189768124218`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudReverbBatched
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudReverbCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Reverb / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`80633207383441`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudReverbCached
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudReverbStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Reverb / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`243603229277632`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudReverbStreamed
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudReverbShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Reverb / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`125719019538446`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudReverbShared
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudReverbDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Reverb / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`257114159644979`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudReverbDeterministic
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudReverbIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Reverb / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`58972922657759`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudReverbIncremental
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudReverbVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Reverb / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`51663418296329`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudReverbVerified
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudEchoCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Echo / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`93066100075046`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudEchoCompact
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudEchoFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Echo / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`219152382944793`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudEchoFast
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudEchoPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Echo / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`71870581802235`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudEchoPooled
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudEchoBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Echo / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`114217049296820`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudEchoBatched
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudEchoCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Echo / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251297579165245`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudEchoCached
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudEchoStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Echo / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`89312052916956`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudEchoStreamed
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudEchoShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Echo / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`146336987440208`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudEchoShared
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudEchoDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Echo / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`281016491726955`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudEchoDeterministic
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudEchoIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Echo / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`4215876766089`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudEchoIncremental
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudEchoVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Echo / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`83040713936930`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudEchoVerified
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudCompressorCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Compressor / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`77286211371753`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudCompressorCompact
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudCompressorFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Compressor / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`6037180574017`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudCompressorFast
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudCompressorPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Compressor / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`261269207685003`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudCompressorPooled
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudCompressorBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Compressor / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`252892412349805`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudCompressorBatched
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudCompressorCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Compressor / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`121256552935579`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudCompressorCached
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudCompressorStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Compressor / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`82519194009104`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudCompressorStreamed
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudCompressorShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Compressor / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`257127028707872`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudCompressorShared
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudCompressorDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Compressor / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`141252825474259`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudCompressorDeterministic
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudCompressorIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Compressor / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`111729229056683`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudCompressorIncremental
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudCompressorVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Compressor / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`162371566086985`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudCompressorVerified
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudLimiterCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Limiter / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`268149090106764`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudLimiterCompact
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudLimiterFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Limiter / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`18054410243736`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudLimiterFast
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudLimiterPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Limiter / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`74225239690306`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudLimiterPooled
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudLimiterBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Limiter / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27960376325303`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudLimiterBatched
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudLimiterCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Limiter / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`184393954510813`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudLimiterCached
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudLimiterStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Limiter / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`232204599636325`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudLimiterStreamed
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudLimiterShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Limiter / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`80539816406422`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudLimiterShared
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudLimiterDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Limiter / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`195633466574649`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudLimiterDeterministic
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudLimiterIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Limiter / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`142601030415171`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudLimiterIncremental
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudLimiterVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Limiter / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`147907794846276`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudLimiterVerified
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSpatialCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Spatial / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`228226928648232`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSpatialCompact
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSpatialFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Spatial / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`265212496967914`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSpatialFast
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSpatialPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Spatial / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`233777811539794`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSpatialPooled
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSpatialBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Spatial / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`223206532714886`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSpatialBatched
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSpatialCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Spatial / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`269621933441208`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSpatialCached
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSpatialStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Spatial / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`64716464809921`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSpatialStreamed
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSpatialShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Spatial / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`133388536748102`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSpatialShared
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSpatialDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Spatial / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`185319312869800`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSpatialDeterministic
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSpatialIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Spatial / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`139437834333506`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSpatialIncremental
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSpatialVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Spatial / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`30342995095153`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSpatialVerified
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudOcclusionCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Occlusion / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`253051176590119`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudOcclusionCompact
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudOcclusionFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Occlusion / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`56828271777287`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudOcclusionFast
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudOcclusionPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Occlusion / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240628959395865`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudOcclusionPooled
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudOcclusionBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Occlusion / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`174928072994315`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudOcclusionBatched
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudOcclusionCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Occlusion / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`86258828594175`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudOcclusionCached
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudOcclusionStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Occlusion / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`151835426375081`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudOcclusionStreamed
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudOcclusionShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Occlusion / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`190796632658283`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudOcclusionShared
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudOcclusionDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Occlusion / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`215325323172570`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudOcclusionDeterministic
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudOcclusionIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Occlusion / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`56044621520010`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudOcclusionIncremental
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudOcclusionVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Occlusion / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`260402693489153`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudOcclusionVerified
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudDopplerCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Doppler / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`80812297590502`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudDopplerCompact
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudDopplerFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Doppler / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`6581833256139`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudDopplerFast
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudDopplerPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Doppler / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`75417513461563`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudDopplerPooled
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudDopplerBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Doppler / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`12548679691755`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudDopplerBatched
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudDopplerCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Doppler / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`204121086959183`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudDopplerCached
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudDopplerStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Doppler / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`208894154425163`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudDopplerStreamed
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudDopplerShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Doppler / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`162796246639050`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudDopplerShared
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudDopplerDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Doppler / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`152904278392034`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudDopplerDeterministic
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudDopplerIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Doppler / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`190429824706936`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudDopplerIncremental
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudDopplerVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Doppler / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`252111675671426`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudDopplerVerified
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudAttenuationCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Attenuation / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`107764680102164`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudAttenuationCompact
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudAttenuationFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Attenuation / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`171798974186110`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudAttenuationFast
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudAttenuationPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Attenuation / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`232904362057240`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudAttenuationPooled
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudAttenuationBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Attenuation / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`175504507951382`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudAttenuationBatched
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudAttenuationCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Attenuation / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`244173301578609`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudAttenuationCached
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudAttenuationStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Attenuation / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`110598568671482`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudAttenuationStreamed
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudAttenuationShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Attenuation / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`194287874735813`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudAttenuationShared
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudAttenuationDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Attenuation / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`128534545910497`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudAttenuationDeterministic
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudAttenuationIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Attenuation / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`201394002175593`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudAttenuationIncremental
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudAttenuationVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Attenuation / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`73135179179105`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudAttenuationVerified
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudStreamCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Stream / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`201932158588429`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudStreamCompact
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudStreamFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Stream / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`128816037618608`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudStreamFast
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudStreamPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Stream / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`159771596221519`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudStreamPooled
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudStreamBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Stream / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`65073039797221`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudStreamBatched
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudStreamCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Stream / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`24028459665026`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudStreamCached
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudStreamStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Stream / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`157522146222981`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudStreamStreamed
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudStreamShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Stream / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`270601269192737`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudStreamShared
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudStreamDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Stream / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`265892613175526`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudStreamDeterministic
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudStreamIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Stream / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`196262829798422`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudStreamIncremental
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudStreamVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Stream / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`171035489933957`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudStreamVerified
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudClipCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Clip / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`21269876147036`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudClipCompact
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudClipFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Clip / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`262841144550703`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudClipFast
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudClipPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Clip / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`159484670453405`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudClipPooled
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudClipBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Clip / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`68608276433665`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudClipBatched
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudClipCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Clip / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`31100575677217`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudClipCached
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudClipStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Clip / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`101205580001010`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudClipStreamed
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudClipShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Clip / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`114642588166297`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudClipShared
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudClipDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Clip / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`279299339553803`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudClipDeterministic
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudClipIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Clip / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`181228475100056`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudClipIncremental
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudClipVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Clip / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`51266870465183`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudClipVerified
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudVoiceCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Voice / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`197858796750998`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudVoiceCompact
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudVoiceFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Voice / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`139044685744574`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudVoiceFast
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudVoicePooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Voice / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`30537496595924`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudVoicePooled
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudVoiceBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Voice / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`146406011884869`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudVoiceBatched
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudVoiceCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Voice / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`132444551898429`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudVoiceCached
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudVoiceStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Voice / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`195172424905407`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudVoiceStreamed
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudVoiceShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Voice / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`59537707660040`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudVoiceShared
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudVoiceDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Voice / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`262570842118211`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudVoiceDeterministic
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudVoiceIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Voice / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`247135729292882`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudVoiceIncremental
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudVoiceVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Voice / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`151409919702451`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudVoiceVerified
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGroupCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Group / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`88014943510761`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGroupCompact
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGroupFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Group / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`115584139185823`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGroupFast
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGroupPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Group / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`33637952843971`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGroupPooled
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGroupBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Group / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`158429235754039`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGroupBatched
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGroupCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Group / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`231119539300892`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGroupCached
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGroupStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Group / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`262244085119372`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGroupStreamed
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGroupShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Group / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`109938088742465`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGroupShared
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGroupDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Group / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`66629284846613`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGroupDeterministic
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGroupIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Group / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`267382098587101`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGroupIncremental
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGroupVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Group / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`202036753816490`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGroupVerified
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSnapshotCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Snapshot / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`172465903921406`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSnapshotCompact
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSnapshotFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Snapshot / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`204873506268387`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSnapshotFast
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSnapshotPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Snapshot / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`279931637041977`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSnapshotPooled
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSnapshotBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Snapshot / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`264367734030170`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSnapshotBatched
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSnapshotCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Snapshot / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`70475368498349`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSnapshotCached
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSnapshotStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Snapshot / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`62113404496763`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSnapshotStreamed
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSnapshotShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Snapshot / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`200677987656112`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSnapshotShared
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSnapshotDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Snapshot / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`47686242047829`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSnapshotDeterministic
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSnapshotIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Snapshot / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`142383704037455`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSnapshotIncremental
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudSnapshotVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Snapshot / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`49668126694232`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudSnapshotVerified
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudPanningCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Panning / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`218428219324883`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudPanningCompact
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudPanningFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Panning / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`92961542050371`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudPanningFast
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudPanningPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Panning / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`228508411968045`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudPanningPooled
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudPanningBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Panning / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251486244488232`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudPanningBatched
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudPanningCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Panning / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`173942088694122`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudPanningCached
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudPanningStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Panning / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`272272492831149`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudPanningStreamed
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudPanningShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Panning / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`236995817046202`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudPanningShared
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudPanningDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Panning / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`162796487668457`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudPanningDeterministic
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudPanningIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Panning / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`152929088382317`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudPanningIncremental
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudPanningVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Panning / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`242311475808331`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudPanningVerified
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGainCompact`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Gain / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`101636800543854`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGainCompact
Voices=16
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGainFast`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Gain / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`83955998795513`（用于校验目录与实现同源）
- 登记预算：CPU ticks `63`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.378%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGainFast
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
Voices=16
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `63/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGainPooled`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Gain / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`218398047381902`（用于校验目录与实现同源）
- 登记预算：CPU ticks `80`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.48%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGainPooled
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Radius=10f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `80/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGainBatched`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Gain / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`81404688096968`（用于校验目录与实现同源）
- 登记预算：CPU ticks `65`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.39%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `Voices` | `int` | `16` | count | 1 .. 1024 | Budget | 最大发声数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `Voices`：默认值 `16`，序列化键 `Voices`，校验规则 范围 1 .. 1024，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGainBatched
Quality=2
Pan=0f
Voices=16
Tag=""
Attack=0.01f
Loop=false
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `65/88/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGainCached`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Gain / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`107230941408995`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGainCached
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `88/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGainStreamed`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Gain / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`204062088882263`（用于校验目录与实现同源）
- 登记预算：CPU ticks `106`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.636%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGainStreamed
Tag=""
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `106/88/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGainShared`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Gain / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251847601722676`（用于校验目录与实现同源）
- 登记预算：CPU ticks `67`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.402%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Attack` | `float` | `0.01f` | s | 0f .. 10f | Dynamics | 起音时间 |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Attack`：默认值 `0.01f`，序列化键 `Attack`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGainShared
Attack=0.01f
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `67/80/0`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGainDeterministic`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Gain / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`115421896730556`（用于校验目录与实现同源）
- 登记预算：CPU ticks `90`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.54%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `10f` | m | 0f .. 4096f | Spatial | 衰减半径 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Pan` | `float` | `0f` | - | -1f .. 1f | Mix | 声像 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `10f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Spatial。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Pan`：默认值 `0f`，序列化键 `Pan`，校验规则 范围 -1f .. 1f，分组 Mix。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGainDeterministic
Gain=1f
Release=0.1f
Version=1
Radius=10f
Quality=2
Pan=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `90/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGainIncremental`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Gain / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`278631128639337`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGainIncremental
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAudGainVerified`

- 命名空间：`YamaEngine.Bricks.Audio`
- 概念 / 变体：Gain / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AudioBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`230700063007785`（用于校验目录与实现同源）
- 登记预算：CPU ticks `116`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.696%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `false` | - | 0 .. 0 | Data | 循环播放 |
| `Pitch` | `float` | `1f` | - | 0.1f .. 4f | Mix | 音高 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Gain` | `float` | `1f` | - | 0f .. 8f | Mix | 增益 |
| `Release` | `float` | `0.1f` | s | 0f .. 10f | Dynamics | 释放时间 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Loop`：默认值 `false`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Pitch`：默认值 `1f`，序列化键 `Pitch`，校验规则 范围 0.1f .. 4f，分组 Mix。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Gain`：默认值 `1f`，序列化键 `Gain`，校验规则 范围 0f .. 8f，分组 Mix。
- `Release`：默认值 `0.1f`，序列化键 `Release`，校验规则 范围 0f .. 10f，分组 Dynamics。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAudGainVerified
Loop=false
Pitch=1f
Priority=0
Gain=1f
Release=0.1f
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `116/80/24`。
- 对应回归用例：`TestBrick_Audio_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

