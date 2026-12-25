# 组件目录 · Vfx

> 200 个组件，命名空间 `YamaEngine.Bricks.Vfx`。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 本域组件索引

| # | 组件 | 概念 | 变体 | 登记 ticks |
| ---: | --- | --- | --- | ---: |
| 1 | `BkVfxEmitterCompact` | Emitter | 紧凑布局 | 70 |
| 2 | `BkVfxEmitterFast` | Emitter | 热路径优先 | 64 |
| 3 | `BkVfxEmitterPooled` | Emitter | 池化复用 | 87 |
| 4 | `BkVfxEmitterBatched` | Emitter | 批处理 | 77 |
| 5 | `BkVfxEmitterCached` | Emitter | 缓存结果 | 96 |
| 6 | `BkVfxEmitterStreamed` | Emitter | 流式加载 | 95 |
| 7 | `BkVfxEmitterShared` | Emitter | 共享配置 | 66 |
| 8 | `BkVfxEmitterDeterministic` | Emitter | 确定性 | 88 |
| 9 | `BkVfxEmitterIncremental` | Emitter | 增量更新 | 85 |
| 10 | `BkVfxEmitterVerified` | Emitter | 强校验 | 111 |
| 11 | `BkVfxParticleCompact` | Particle | 紧凑布局 | 70 |
| 12 | `BkVfxParticleFast` | Particle | 热路径优先 | 64 |
| 13 | `BkVfxParticlePooled` | Particle | 池化复用 | 87 |
| 14 | `BkVfxParticleBatched` | Particle | 批处理 | 77 |
| 15 | `BkVfxParticleCached` | Particle | 缓存结果 | 96 |
| 16 | `BkVfxParticleStreamed` | Particle | 流式加载 | 95 |
| 17 | `BkVfxParticleShared` | Particle | 共享配置 | 66 |
| 18 | `BkVfxParticleDeterministic` | Particle | 确定性 | 88 |
| 19 | `BkVfxParticleIncremental` | Particle | 增量更新 | 85 |
| 20 | `BkVfxParticleVerified` | Particle | 强校验 | 111 |
| 21 | `BkVfxBurstCompact` | Burst | 紧凑布局 | 70 |
| 22 | `BkVfxBurstFast` | Burst | 热路径优先 | 64 |
| 23 | `BkVfxBurstPooled` | Burst | 池化复用 | 87 |
| 24 | `BkVfxBurstBatched` | Burst | 批处理 | 77 |
| 25 | `BkVfxBurstCached` | Burst | 缓存结果 | 96 |
| 26 | `BkVfxBurstStreamed` | Burst | 流式加载 | 95 |
| 27 | `BkVfxBurstShared` | Burst | 共享配置 | 66 |
| 28 | `BkVfxBurstDeterministic` | Burst | 确定性 | 88 |
| 29 | `BkVfxBurstIncremental` | Burst | 增量更新 | 85 |
| 30 | `BkVfxBurstVerified` | Burst | 强校验 | 111 |
| 31 | `BkVfxAttractorCompact` | Attractor | 紧凑布局 | 70 |
| 32 | `BkVfxAttractorFast` | Attractor | 热路径优先 | 64 |
| 33 | `BkVfxAttractorPooled` | Attractor | 池化复用 | 87 |
| 34 | `BkVfxAttractorBatched` | Attractor | 批处理 | 77 |
| 35 | `BkVfxAttractorCached` | Attractor | 缓存结果 | 96 |
| 36 | `BkVfxAttractorStreamed` | Attractor | 流式加载 | 95 |
| 37 | `BkVfxAttractorShared` | Attractor | 共享配置 | 66 |
| 38 | `BkVfxAttractorDeterministic` | Attractor | 确定性 | 88 |
| 39 | `BkVfxAttractorIncremental` | Attractor | 增量更新 | 85 |
| 40 | `BkVfxAttractorVerified` | Attractor | 强校验 | 111 |
| 41 | `BkVfxNoiseCompact` | Noise | 紧凑布局 | 70 |
| 42 | `BkVfxNoiseFast` | Noise | 热路径优先 | 64 |
| 43 | `BkVfxNoisePooled` | Noise | 池化复用 | 87 |
| 44 | `BkVfxNoiseBatched` | Noise | 批处理 | 77 |
| 45 | `BkVfxNoiseCached` | Noise | 缓存结果 | 96 |
| 46 | `BkVfxNoiseStreamed` | Noise | 流式加载 | 95 |
| 47 | `BkVfxNoiseShared` | Noise | 共享配置 | 66 |
| 48 | `BkVfxNoiseDeterministic` | Noise | 确定性 | 88 |
| 49 | `BkVfxNoiseIncremental` | Noise | 增量更新 | 85 |
| 50 | `BkVfxNoiseVerified` | Noise | 强校验 | 111 |
| 51 | `BkVfxForceCompact` | Force | 紧凑布局 | 70 |
| 52 | `BkVfxForceFast` | Force | 热路径优先 | 64 |
| 53 | `BkVfxForcePooled` | Force | 池化复用 | 87 |
| 54 | `BkVfxForceBatched` | Force | 批处理 | 77 |
| 55 | `BkVfxForceCached` | Force | 缓存结果 | 96 |
| 56 | `BkVfxForceStreamed` | Force | 流式加载 | 95 |
| 57 | `BkVfxForceShared` | Force | 共享配置 | 66 |
| 58 | `BkVfxForceDeterministic` | Force | 确定性 | 88 |
| 59 | `BkVfxForceIncremental` | Force | 增量更新 | 85 |
| 60 | `BkVfxForceVerified` | Force | 强校验 | 111 |
| 61 | `BkVfxribbonCompact` | ribbon | 紧凑布局 | 70 |
| 62 | `BkVfxribbonFast` | ribbon | 热路径优先 | 64 |
| 63 | `BkVfxribbonPooled` | ribbon | 池化复用 | 87 |
| 64 | `BkVfxribbonBatched` | ribbon | 批处理 | 77 |
| 65 | `BkVfxribbonCached` | ribbon | 缓存结果 | 96 |
| 66 | `BkVfxribbonStreamed` | ribbon | 流式加载 | 95 |
| 67 | `BkVfxribbonShared` | ribbon | 共享配置 | 66 |
| 68 | `BkVfxribbonDeterministic` | ribbon | 确定性 | 88 |
| 69 | `BkVfxribbonIncremental` | ribbon | 增量更新 | 85 |
| 70 | `BkVfxribbonVerified` | ribbon | 强校验 | 111 |
| 71 | `BkVfxRibbonCompact` | Ribbon | 紧凑布局 | 70 |
| 72 | `BkVfxRibbonFast` | Ribbon | 热路径优先 | 64 |
| 73 | `BkVfxRibbonPooled` | Ribbon | 池化复用 | 87 |
| 74 | `BkVfxRibbonBatched` | Ribbon | 批处理 | 77 |
| 75 | `BkVfxRibbonCached` | Ribbon | 缓存结果 | 96 |
| 76 | `BkVfxRibbonStreamed` | Ribbon | 流式加载 | 95 |
| 77 | `BkVfxRibbonShared` | Ribbon | 共享配置 | 66 |
| 78 | `BkVfxRibbonDeterministic` | Ribbon | 确定性 | 88 |
| 79 | `BkVfxRibbonIncremental` | Ribbon | 增量更新 | 85 |
| 80 | `BkVfxRibbonVerified` | Ribbon | 强校验 | 111 |
| 81 | `BkVfxTrailCompact` | Trail | 紧凑布局 | 70 |
| 82 | `BkVfxTrailFast` | Trail | 热路径优先 | 64 |
| 83 | `BkVfxTrailPooled` | Trail | 池化复用 | 87 |
| 84 | `BkVfxTrailBatched` | Trail | 批处理 | 77 |
| 85 | `BkVfxTrailCached` | Trail | 缓存结果 | 96 |
| 86 | `BkVfxTrailStreamed` | Trail | 流式加载 | 95 |
| 87 | `BkVfxTrailShared` | Trail | 共享配置 | 66 |
| 88 | `BkVfxTrailDeterministic` | Trail | 确定性 | 88 |
| 89 | `BkVfxTrailIncremental` | Trail | 增量更新 | 85 |
| 90 | `BkVfxTrailVerified` | Trail | 强校验 | 111 |
| 91 | `BkVfxGlowCompact` | Glow | 紧凑布局 | 70 |
| 92 | `BkVfxGlowFast` | Glow | 热路径优先 | 64 |
| 93 | `BkVfxGlowPooled` | Glow | 池化复用 | 87 |
| 94 | `BkVfxGlowBatched` | Glow | 批处理 | 77 |
| 95 | `BkVfxGlowCached` | Glow | 缓存结果 | 96 |
| 96 | `BkVfxGlowStreamed` | Glow | 流式加载 | 95 |
| 97 | `BkVfxGlowShared` | Glow | 共享配置 | 66 |
| 98 | `BkVfxGlowDeterministic` | Glow | 确定性 | 88 |
| 99 | `BkVfxGlowIncremental` | Glow | 增量更新 | 85 |
| 100 | `BkVfxGlowVerified` | Glow | 强校验 | 111 |
| 101 | `BkVfxShockwaveCompact` | Shockwave | 紧凑布局 | 70 |
| 102 | `BkVfxShockwaveFast` | Shockwave | 热路径优先 | 64 |
| 103 | `BkVfxShockwavePooled` | Shockwave | 池化复用 | 87 |
| 104 | `BkVfxShockwaveBatched` | Shockwave | 批处理 | 77 |
| 105 | `BkVfxShockwaveCached` | Shockwave | 缓存结果 | 96 |
| 106 | `BkVfxShockwaveStreamed` | Shockwave | 流式加载 | 95 |
| 107 | `BkVfxShockwaveShared` | Shockwave | 共享配置 | 66 |
| 108 | `BkVfxShockwaveDeterministic` | Shockwave | 确定性 | 88 |
| 109 | `BkVfxShockwaveIncremental` | Shockwave | 增量更新 | 85 |
| 110 | `BkVfxShockwaveVerified` | Shockwave | 强校验 | 111 |
| 111 | `BkVfxDebrisCompact` | Debris | 紧凑布局 | 70 |
| 112 | `BkVfxDebrisFast` | Debris | 热路径优先 | 64 |
| 113 | `BkVfxDebrisPooled` | Debris | 池化复用 | 87 |
| 114 | `BkVfxDebrisBatched` | Debris | 批处理 | 77 |
| 115 | `BkVfxDebrisCached` | Debris | 缓存结果 | 96 |
| 116 | `BkVfxDebrisStreamed` | Debris | 流式加载 | 95 |
| 117 | `BkVfxDebrisShared` | Debris | 共享配置 | 66 |
| 118 | `BkVfxDebrisDeterministic` | Debris | 确定性 | 88 |
| 119 | `BkVfxDebrisIncremental` | Debris | 增量更新 | 85 |
| 120 | `BkVfxDebrisVerified` | Debris | 强校验 | 111 |
| 121 | `BkVfxSplashCompact` | Splash | 紧凑布局 | 70 |
| 122 | `BkVfxSplashFast` | Splash | 热路径优先 | 64 |
| 123 | `BkVfxSplashPooled` | Splash | 池化复用 | 87 |
| 124 | `BkVfxSplashBatched` | Splash | 批处理 | 77 |
| 125 | `BkVfxSplashCached` | Splash | 缓存结果 | 96 |
| 126 | `BkVfxSplashStreamed` | Splash | 流式加载 | 95 |
| 127 | `BkVfxSplashShared` | Splash | 共享配置 | 66 |
| 128 | `BkVfxSplashDeterministic` | Splash | 确定性 | 88 |
| 129 | `BkVfxSplashIncremental` | Splash | 增量更新 | 85 |
| 130 | `BkVfxSplashVerified` | Splash | 强校验 | 111 |
| 131 | `BkVfxSmokeCompact` | Smoke | 紧凑布局 | 70 |
| 132 | `BkVfxSmokeFast` | Smoke | 热路径优先 | 64 |
| 133 | `BkVfxSmokePooled` | Smoke | 池化复用 | 87 |
| 134 | `BkVfxSmokeBatched` | Smoke | 批处理 | 77 |
| 135 | `BkVfxSmokeCached` | Smoke | 缓存结果 | 96 |
| 136 | `BkVfxSmokeStreamed` | Smoke | 流式加载 | 95 |
| 137 | `BkVfxSmokeShared` | Smoke | 共享配置 | 66 |
| 138 | `BkVfxSmokeDeterministic` | Smoke | 确定性 | 88 |
| 139 | `BkVfxSmokeIncremental` | Smoke | 增量更新 | 85 |
| 140 | `BkVfxSmokeVerified` | Smoke | 强校验 | 111 |
| 141 | `BkVfxSparkCompact` | Spark | 紧凑布局 | 70 |
| 142 | `BkVfxSparkFast` | Spark | 热路径优先 | 64 |
| 143 | `BkVfxSparkPooled` | Spark | 池化复用 | 87 |
| 144 | `BkVfxSparkBatched` | Spark | 批处理 | 77 |
| 145 | `BkVfxSparkCached` | Spark | 缓存结果 | 96 |
| 146 | `BkVfxSparkStreamed` | Spark | 流式加载 | 95 |
| 147 | `BkVfxSparkShared` | Spark | 共享配置 | 66 |
| 148 | `BkVfxSparkDeterministic` | Spark | 确定性 | 88 |
| 149 | `BkVfxSparkIncremental` | Spark | 增量更新 | 85 |
| 150 | `BkVfxSparkVerified` | Spark | 强校验 | 111 |
| 151 | `BkVfxDissolveCompact` | Dissolve | 紧凑布局 | 70 |
| 152 | `BkVfxDissolveFast` | Dissolve | 热路径优先 | 64 |
| 153 | `BkVfxDissolvePooled` | Dissolve | 池化复用 | 87 |
| 154 | `BkVfxDissolveBatched` | Dissolve | 批处理 | 77 |
| 155 | `BkVfxDissolveCached` | Dissolve | 缓存结果 | 96 |
| 156 | `BkVfxDissolveStreamed` | Dissolve | 流式加载 | 95 |
| 157 | `BkVfxDissolveShared` | Dissolve | 共享配置 | 66 |
| 158 | `BkVfxDissolveDeterministic` | Dissolve | 确定性 | 88 |
| 159 | `BkVfxDissolveIncremental` | Dissolve | 增量更新 | 85 |
| 160 | `BkVfxDissolveVerified` | Dissolve | 强校验 | 111 |
| 161 | `BkVfxDistortionCompact` | Distortion | 紧凑布局 | 70 |
| 162 | `BkVfxDistortionFast` | Distortion | 热路径优先 | 64 |
| 163 | `BkVfxDistortionPooled` | Distortion | 池化复用 | 87 |
| 164 | `BkVfxDistortionBatched` | Distortion | 批处理 | 77 |
| 165 | `BkVfxDistortionCached` | Distortion | 缓存结果 | 96 |
| 166 | `BkVfxDistortionStreamed` | Distortion | 流式加载 | 95 |
| 167 | `BkVfxDistortionShared` | Distortion | 共享配置 | 66 |
| 168 | `BkVfxDistortionDeterministic` | Distortion | 确定性 | 88 |
| 169 | `BkVfxDistortionIncremental` | Distortion | 增量更新 | 85 |
| 170 | `BkVfxDistortionVerified` | Distortion | 强校验 | 111 |
| 171 | `BkVfxLightCompact` | Light | 紧凑布局 | 70 |
| 172 | `BkVfxLightFast` | Light | 热路径优先 | 64 |
| 173 | `BkVfxLightPooled` | Light | 池化复用 | 87 |
| 174 | `BkVfxLightBatched` | Light | 批处理 | 77 |
| 175 | `BkVfxLightCached` | Light | 缓存结果 | 96 |
| 176 | `BkVfxLightStreamed` | Light | 流式加载 | 95 |
| 177 | `BkVfxLightShared` | Light | 共享配置 | 66 |
| 178 | `BkVfxLightDeterministic` | Light | 确定性 | 88 |
| 179 | `BkVfxLightIncremental` | Light | 增量更新 | 85 |
| 180 | `BkVfxLightVerified` | Light | 强校验 | 111 |
| 181 | `BkVfxDecalCompact` | Decal | 紧凑布局 | 70 |
| 182 | `BkVfxDecalFast` | Decal | 热路径优先 | 64 |
| 183 | `BkVfxDecalPooled` | Decal | 池化复用 | 87 |
| 184 | `BkVfxDecalBatched` | Decal | 批处理 | 77 |
| 185 | `BkVfxDecalCached` | Decal | 缓存结果 | 96 |
| 186 | `BkVfxDecalStreamed` | Decal | 流式加载 | 95 |
| 187 | `BkVfxDecalShared` | Decal | 共享配置 | 66 |
| 188 | `BkVfxDecalDeterministic` | Decal | 确定性 | 88 |
| 189 | `BkVfxDecalIncremental` | Decal | 增量更新 | 85 |
| 190 | `BkVfxDecalVerified` | Decal | 强校验 | 111 |
| 191 | `BkVfxFieldCompact` | Field | 紧凑布局 | 70 |
| 192 | `BkVfxFieldFast` | Field | 热路径优先 | 64 |
| 193 | `BkVfxFieldPooled` | Field | 池化复用 | 87 |
| 194 | `BkVfxFieldBatched` | Field | 批处理 | 77 |
| 195 | `BkVfxFieldCached` | Field | 缓存结果 | 96 |
| 196 | `BkVfxFieldStreamed` | Field | 流式加载 | 95 |
| 197 | `BkVfxFieldShared` | Field | 共享配置 | 66 |
| 198 | `BkVfxFieldDeterministic` | Field | 确定性 | 88 |
| 199 | `BkVfxFieldIncremental` | Field | 增量更新 | 85 |
| 200 | `BkVfxFieldVerified` | Field | 强校验 | 111 |

## 逐组件规格

### `BkVfxEmitterCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Emitter / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`29121423665686`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxEmitterCompact
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxEmitterFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Emitter / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`180263269363799`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxEmitterFast
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxEmitterPooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Emitter / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`165406319135754`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxEmitterPooled
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxEmitterBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Emitter / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`265467295020847`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxEmitterBatched
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxEmitterCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Emitter / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`135936794381244`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxEmitterCached
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxEmitterStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Emitter / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`248673606143376`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxEmitterStreamed
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxEmitterShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Emitter / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`184805011979026`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxEmitterShared
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxEmitterDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Emitter / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`57074629313501`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxEmitterDeterministic
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxEmitterIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Emitter / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`164084947813370`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxEmitterIncremental
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxEmitterVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Emitter / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`103776088580512`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxEmitterVerified
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxParticleCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Particle / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`154354199692137`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxParticleCompact
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxParticleFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Particle / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`255650306798794`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxParticleFast
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxParticlePooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Particle / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`56696008125508`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxParticlePooled
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxParticleBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Particle / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`13928741447204`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxParticleBatched
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxParticleCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Particle / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`147205615456990`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxParticleCached
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxParticleStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Particle / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`81689131524772`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxParticleStreamed
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxParticleShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Particle / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`91225751278751`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxParticleShared
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxParticleDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Particle / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`218061528207181`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxParticleDeterministic
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxParticleIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Particle / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`69044523618915`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxParticleIncremental
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxParticleVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Particle / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`65682829208646`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxParticleVerified
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxBurstCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Burst / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`17387322940712`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxBurstCompact
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxBurstFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Burst / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`272579689337175`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxBurstFast
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxBurstPooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Burst / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`262259996922369`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxBurstPooled
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxBurstBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Burst / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`272889561170825`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxBurstBatched
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxBurstCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Burst / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`224851999870725`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxBurstCached
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxBurstStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Burst / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`39623512334049`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxBurstStreamed
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxBurstShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Burst / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`176919434999850`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxBurstShared
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxBurstDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Burst / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`49886677036994`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxBurstDeterministic
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxBurstIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Burst / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`173217438566795`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxBurstIncremental
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxBurstVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Burst / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`70159729147207`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxBurstVerified
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxAttractorCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Attractor / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`11090548955028`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxAttractorCompact
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxAttractorFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Attractor / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`17525747930344`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxAttractorFast
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxAttractorPooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Attractor / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`121123930730652`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxAttractorPooled
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxAttractorBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Attractor / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`48290720411632`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxAttractorBatched
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxAttractorCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Attractor / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`87891024552065`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxAttractorCached
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxAttractorStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Attractor / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`234117525053590`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxAttractorStreamed
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxAttractorShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Attractor / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`142163742701210`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxAttractorShared
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxAttractorDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Attractor / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`267803235266670`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxAttractorDeterministic
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxAttractorIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Attractor / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`124703455728985`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxAttractorIncremental
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxAttractorVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Attractor / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`17684411644386`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxAttractorVerified
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxNoiseCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Noise / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`13476999022003`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxNoiseCompact
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxNoiseFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Noise / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240423281220528`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxNoiseFast
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxNoisePooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Noise / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`137131095944923`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxNoisePooled
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxNoiseBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Noise / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`9003555645388`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxNoiseBatched
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxNoiseCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Noise / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`132256823057219`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxNoiseCached
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxNoiseStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Noise / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`103290790352343`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxNoiseStreamed
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxNoiseShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Noise / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`119137655985619`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxNoiseShared
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxNoiseDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Noise / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240836088468885`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxNoiseDeterministic
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxNoiseIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Noise / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`16698855917787`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxNoiseIncremental
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxNoiseVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Noise / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`271004662106135`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxNoiseVerified
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxForceCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Force / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`86822181740000`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxForceCompact
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxForceFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Force / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`6283079941411`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxForceFast
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxForcePooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Force / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`275986949683211`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxForcePooled
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxForceBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Force / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`69568087855193`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxForceBatched
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxForceCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Force / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`255134062102340`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxForceCached
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxForceStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Force / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`84685676891839`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxForceStreamed
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxForceShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Force / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`50681773271301`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxForceShared
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxForceDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Force / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`109045119599589`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxForceDeterministic
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxForceIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Force / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`109082658921047`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxForceIncremental
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxForceVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Force / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`63685794434194`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxForceVerified
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxribbonCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：ribbon / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`88771915440102`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxribbonCompact
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxribbonFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：ribbon / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`169254653583634`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxribbonFast
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxribbonPooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：ribbon / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`2627615595256`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxribbonPooled
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxribbonBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：ribbon / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`270646829241620`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxribbonBatched
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxribbonCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：ribbon / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`96144233210983`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxribbonCached
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxribbonStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：ribbon / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`159443776862762`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxribbonStreamed
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxribbonShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：ribbon / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`278740483585319`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxribbonShared
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxribbonDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：ribbon / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`228638974459869`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxribbonDeterministic
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxribbonIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：ribbon / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`57725727146602`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxribbonIncremental
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxribbonVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：ribbon / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`131735151933421`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxribbonVerified
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxRibbonCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Ribbon / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`122991317553549`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxRibbonCompact
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxRibbonFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Ribbon / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`41000941367443`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxRibbonFast
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxRibbonPooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Ribbon / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`80729934843180`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxRibbonPooled
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxRibbonBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Ribbon / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`63044288964920`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxRibbonBatched
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxRibbonCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Ribbon / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`186871456411456`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxRibbonCached
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxRibbonStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Ribbon / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`94518753495995`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxRibbonStreamed
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxRibbonShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Ribbon / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`219541277837622`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxRibbonShared
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxRibbonDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Ribbon / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`90480197920697`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxRibbonDeterministic
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxRibbonIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Ribbon / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`100591710263168`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxRibbonIncremental
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxRibbonVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Ribbon / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`41704250036778`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxRibbonVerified
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxTrailCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Trail / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`71549166777055`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxTrailCompact
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxTrailFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Trail / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`77519914135867`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxTrailFast
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxTrailPooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Trail / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`162411226023380`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxTrailPooled
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxTrailBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Trail / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`221152605990610`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxTrailBatched
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxTrailCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Trail / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`192259402374977`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxTrailCached
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxTrailStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Trail / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`25745225626815`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxTrailStreamed
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxTrailShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Trail / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`237319117077086`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxTrailShared
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxTrailDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Trail / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`135119308049295`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxTrailDeterministic
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxTrailIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Trail / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`159270568747338`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxTrailIncremental
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxTrailVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Trail / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`18038874154817`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxTrailVerified
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxGlowCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Glow / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`228469248653421`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxGlowCompact
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxGlowFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Glow / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`85349272946103`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxGlowFast
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxGlowPooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Glow / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`39883055201364`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxGlowPooled
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxGlowBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Glow / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276033751671695`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxGlowBatched
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxGlowCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Glow / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`177596152194549`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxGlowCached
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxGlowStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Glow / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`58483747701867`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxGlowStreamed
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxGlowShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Glow / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`68363881695525`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxGlowShared
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxGlowDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Glow / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`230709701291011`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxGlowDeterministic
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxGlowIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Glow / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`245249881322779`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxGlowIncremental
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxGlowVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Glow / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`217814891895295`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxGlowVerified
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxShockwaveCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Shockwave / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`167055450190571`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxShockwaveCompact
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxShockwaveFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Shockwave / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`147785074356172`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxShockwaveFast
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxShockwavePooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Shockwave / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`151283991493372`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxShockwavePooled
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxShockwaveBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Shockwave / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`219967715284427`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxShockwaveBatched
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxShockwaveCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Shockwave / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`126762479794136`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxShockwaveCached
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxShockwaveStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Shockwave / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`173131994860948`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxShockwaveStreamed
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxShockwaveShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Shockwave / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`6006442847518`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxShockwaveShared
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxShockwaveDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Shockwave / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27894619765488`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxShockwaveDeterministic
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxShockwaveIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Shockwave / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`255656944087097`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxShockwaveIncremental
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxShockwaveVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Shockwave / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`95004803761026`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxShockwaveVerified
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDebrisCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Debris / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`192522619910750`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDebrisCompact
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDebrisFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Debris / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`63342561045004`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDebrisFast
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDebrisPooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Debris / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`245413341432893`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDebrisPooled
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDebrisBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Debris / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`83895935815770`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDebrisBatched
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDebrisCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Debris / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`41819585592134`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDebrisCached
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDebrisStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Debris / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`259587331541142`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDebrisStreamed
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDebrisShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Debris / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`139888797333110`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDebrisShared
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDebrisDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Debris / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240888387980484`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDebrisDeterministic
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDebrisIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Debris / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`257518131237549`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDebrisIncremental
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDebrisVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Debris / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`149171027335161`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDebrisVerified
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSplashCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Splash / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`172765291652734`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSplashCompact
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSplashFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Splash / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`149609544147277`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSplashFast
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSplashPooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Splash / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`224381088270873`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSplashPooled
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSplashBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Splash / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`210933871157827`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSplashBatched
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSplashCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Splash / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`165381051904306`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSplashCached
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSplashStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Splash / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`157549574808609`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSplashStreamed
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSplashShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Splash / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`241524444880366`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSplashShared
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSplashDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Splash / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`22489082519687`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSplashDeterministic
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSplashIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Splash / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`64977497080196`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSplashIncremental
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSplashVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Splash / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`18765029901628`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSplashVerified
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSmokeCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Smoke / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`144239703584920`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSmokeCompact
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSmokeFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Smoke / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`667872206015`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSmokeFast
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSmokePooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Smoke / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`148543630082642`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSmokePooled
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSmokeBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Smoke / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`26205442865027`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSmokeBatched
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSmokeCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Smoke / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`139726675566067`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSmokeCached
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSmokeStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Smoke / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`225855438270175`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSmokeStreamed
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSmokeShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Smoke / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`22548192188883`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSmokeShared
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSmokeDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Smoke / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`158004087791289`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSmokeDeterministic
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSmokeIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Smoke / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`273685334711733`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSmokeIncremental
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSmokeVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Smoke / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`114333621050909`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSmokeVerified
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSparkCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Spark / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`15820841459486`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSparkCompact
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSparkFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Spark / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`125959093779225`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSparkFast
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSparkPooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Spark / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`246409259267313`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSparkPooled
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSparkBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Spark / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27806598682080`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSparkBatched
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSparkCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Spark / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`244617876166081`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSparkCached
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSparkStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Spark / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`150204342381430`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSparkStreamed
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSparkShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Spark / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`209800610349069`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSparkShared
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSparkDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Spark / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`42426177654854`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSparkDeterministic
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSparkIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Spark / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`75701866614451`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSparkIncremental
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxSparkVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Spark / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`62865280151924`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxSparkVerified
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDissolveCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Dissolve / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`253499020130634`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDissolveCompact
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDissolveFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Dissolve / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`209996276444143`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDissolveFast
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDissolvePooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Dissolve / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`77616781545256`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDissolvePooled
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDissolveBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Dissolve / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`149338101051485`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDissolveBatched
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDissolveCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Dissolve / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`244974795413999`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDissolveCached
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDissolveStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Dissolve / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`133130946566262`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDissolveStreamed
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDissolveShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Dissolve / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`213387059839993`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDissolveShared
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDissolveDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Dissolve / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`257736620652660`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDissolveDeterministic
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDissolveIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Dissolve / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`253413622666256`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDissolveIncremental
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
Seed=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDissolveVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Dissolve / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`93774735516777`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDissolveVerified
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDistortionCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Distortion / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`157216085370415`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDistortionCompact
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDistortionFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Distortion / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`59723165697729`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDistortionFast
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDistortionPooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Distortion / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`248672355330851`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDistortionPooled
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDistortionBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Distortion / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`200842137213071`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDistortionBatched
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDistortionCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Distortion / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`206006351885754`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDistortionCached
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDistortionStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Distortion / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`240987164955386`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDistortionStreamed
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDistortionShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Distortion / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`90674390482834`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDistortionShared
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDistortionDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Distortion / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`21870256818374`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDistortionDeterministic
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDistortionIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Distortion / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`95223505408077`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDistortionIncremental
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDistortionVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Distortion / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`175425351863987`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDistortionVerified
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxLightCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Light / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`69023947660374`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxLightCompact
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxLightFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Light / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`277318189967057`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxLightFast
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxLightPooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Light / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`53661107511651`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxLightPooled
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxLightBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Light / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`147393410461377`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxLightBatched
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxLightCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Light / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`121257048416589`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxLightCached
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxLightStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Light / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`49652440061076`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxLightStreamed
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxLightShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Light / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`196381019898367`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxLightShared
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxLightDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Light / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`169057554128856`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxLightDeterministic
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxLightIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Light / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`140452048493551`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxLightIncremental
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxLightVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Light / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`139293938990505`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxLightVerified
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDecalCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Decal / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`178245712494422`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDecalCompact
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDecalFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Decal / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`117635310983787`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDecalFast
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDecalPooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Decal / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`203536571577539`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDecalPooled
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDecalBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Decal / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`3179497223016`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDecalBatched
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDecalCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Decal / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`238783424865628`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDecalCached
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDecalStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Decal / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`238580627259658`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDecalStreamed
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDecalShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Decal / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`154318935554256`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDecalShared
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDecalDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Decal / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`79994524970871`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDecalDeterministic
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDecalIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Decal / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`46653301367983`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDecalIncremental
Quality=2
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxDecalVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Decal / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`183059370106229`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxDecalVerified
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxFieldCompact`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Field / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`7627223010858`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxFieldCompact
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `70/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxFieldFast`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Field / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`256921586644446`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxFieldFast
Priority=0
Tag=""
Strength=1f
Seed=0
Lifetime=1f
Quality=2
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `64/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxFieldPooled`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Field / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`203642962952038`（用于校验目录与实现同源）
- 登记预算：CPU ticks `87`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.522%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxFieldPooled
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `87/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxFieldBatched`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Field / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`12564432625169`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxFieldBatched
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `77/88/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxFieldCached`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Field / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`113803820419889`（用于校验目录与实现同源）
- 登记预算：CPU ticks `96`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.576%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxFieldCached
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `96/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxFieldStreamed`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Field / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`216536531621064`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxFieldStreamed
Count=64
Noise=0.5f
Version=1
Radius=1f
Loop=true
Rate=10f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxFieldShared`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Field / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`110331906078969`（用于校验目录与实现同源）
- 登记预算：CPU ticks `66`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.396%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxFieldShared
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `66/80/0`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxFieldDeterministic`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Field / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23590469078812`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxFieldDeterministic
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `88/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxFieldIncremental`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Field / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`134525954987019`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Rate` | `float` | `10f` | 1/s | 0f .. 1e6f | Emission | 发射率 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Rate`：默认值 `10f`，序列化键 `Rate`，校验规则 范围 0f .. 1e6f，分组 Emission。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxFieldIncremental
Radius=1f
Loop=true
Rate=10f
Priority=0
Tag=""
Strength=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `85/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkVfxFieldVerified`

- 命名空间：`YamaEngine.Bricks.Vfx`
- 概念 / 变体：Field / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`VfxBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`215593967191684`（用于校验目录与实现同源）
- 登记预算：CPU ticks `111`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.666%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Strength` | `float` | `1f` | - | 0f .. 1e6f | Force | 力场强度 |
| `Seed` | `int` | `0` | - | 0 .. 1073741824 | Data | 随机种子 |
| `Lifetime` | `float` | `1f` | s | 0f .. 600f | Emission | 生命周期 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Count` | `int` | `64` | count | 0 .. 1048576 | Budget | 粒子上限 |
| `Noise` | `float` | `0.5f` | - | 0f .. 1f | Shape | 噪声幅度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Strength`：默认值 `1f`，序列化键 `Strength`，校验规则 范围 0f .. 1e6f，分组 Force。
- `Seed`：默认值 `0`，序列化键 `Seed`，校验规则 范围 0 .. 1073741824，分组 Data。
- `Lifetime`：默认值 `1f`，序列化键 `Lifetime`，校验规则 范围 0f .. 600f，分组 Emission。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Count`：默认值 `64`，序列化键 `Count`，校验规则 范围 0 .. 1048576，分组 Budget。
- `Noise`：默认值 `0.5f`，序列化键 `Noise`，校验规则 范围 0f .. 1f，分组 Shape。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkVfxFieldVerified
Strength=1f
Seed=0
Lifetime=1f
Quality=2
Count=64
Noise=0.5f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `111/80/24`。
- 对应回归用例：`TestBrick_Vfx_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

