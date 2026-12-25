# 组件目录 · Animation

> 200 个组件，命名空间 `YamaEngine.Bricks.Animation`。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 本域组件索引

| # | 组件 | 概念 | 变体 | 登记 ticks |
| ---: | --- | --- | --- | ---: |
| 1 | `BkAniClipCompact` | Clip | 紧凑布局 | 82 |
| 2 | `BkAniClipFast` | Clip | 热路径优先 | 71 |
| 3 | `BkAniClipPooled` | Clip | 池化复用 | 88 |
| 4 | `BkAniClipBatched` | Clip | 批处理 | 71 |
| 5 | `BkAniClipCached` | Clip | 缓存结果 | 85 |
| 6 | `BkAniClipStreamed` | Clip | 流式加载 | 109 |
| 7 | `BkAniClipShared` | Clip | 共享配置 | 55 |
| 8 | `BkAniClipDeterministic` | Clip | 确定性 | 79 |
| 9 | `BkAniClipIncremental` | Clip | 增量更新 | 70 |
| 10 | `BkAniClipVerified` | Clip | 强校验 | 124 |
| 11 | `BkAniStateCompact` | State | 紧凑布局 | 82 |
| 12 | `BkAniStateFast` | State | 热路径优先 | 71 |
| 13 | `BkAniStatePooled` | State | 池化复用 | 88 |
| 14 | `BkAniStateBatched` | State | 批处理 | 71 |
| 15 | `BkAniStateCached` | State | 缓存结果 | 85 |
| 16 | `BkAniStateStreamed` | State | 流式加载 | 109 |
| 17 | `BkAniStateShared` | State | 共享配置 | 55 |
| 18 | `BkAniStateDeterministic` | State | 确定性 | 79 |
| 19 | `BkAniStateIncremental` | State | 增量更新 | 70 |
| 20 | `BkAniStateVerified` | State | 强校验 | 124 |
| 21 | `BkAniTransitionCompact` | Transition | 紧凑布局 | 82 |
| 22 | `BkAniTransitionFast` | Transition | 热路径优先 | 71 |
| 23 | `BkAniTransitionPooled` | Transition | 池化复用 | 88 |
| 24 | `BkAniTransitionBatched` | Transition | 批处理 | 71 |
| 25 | `BkAniTransitionCached` | Transition | 缓存结果 | 85 |
| 26 | `BkAniTransitionStreamed` | Transition | 流式加载 | 109 |
| 27 | `BkAniTransitionShared` | Transition | 共享配置 | 55 |
| 28 | `BkAniTransitionDeterministic` | Transition | 确定性 | 79 |
| 29 | `BkAniTransitionIncremental` | Transition | 增量更新 | 70 |
| 30 | `BkAniTransitionVerified` | Transition | 强校验 | 124 |
| 31 | `BkAniBlendCompact` | Blend | 紧凑布局 | 82 |
| 32 | `BkAniBlendFast` | Blend | 热路径优先 | 71 |
| 33 | `BkAniBlendPooled` | Blend | 池化复用 | 88 |
| 34 | `BkAniBlendBatched` | Blend | 批处理 | 71 |
| 35 | `BkAniBlendCached` | Blend | 缓存结果 | 85 |
| 36 | `BkAniBlendStreamed` | Blend | 流式加载 | 109 |
| 37 | `BkAniBlendShared` | Blend | 共享配置 | 55 |
| 38 | `BkAniBlendDeterministic` | Blend | 确定性 | 79 |
| 39 | `BkAniBlendIncremental` | Blend | 增量更新 | 70 |
| 40 | `BkAniBlendVerified` | Blend | 强校验 | 124 |
| 41 | `BkAniLayerCompact` | Layer | 紧凑布局 | 82 |
| 42 | `BkAniLayerFast` | Layer | 热路径优先 | 71 |
| 43 | `BkAniLayerPooled` | Layer | 池化复用 | 88 |
| 44 | `BkAniLayerBatched` | Layer | 批处理 | 71 |
| 45 | `BkAniLayerCached` | Layer | 缓存结果 | 85 |
| 46 | `BkAniLayerStreamed` | Layer | 流式加载 | 109 |
| 47 | `BkAniLayerShared` | Layer | 共享配置 | 55 |
| 48 | `BkAniLayerDeterministic` | Layer | 确定性 | 79 |
| 49 | `BkAniLayerIncremental` | Layer | 增量更新 | 70 |
| 50 | `BkAniLayerVerified` | Layer | 强校验 | 124 |
| 51 | `BkAniMaskCompact` | Mask | 紧凑布局 | 82 |
| 52 | `BkAniMaskFast` | Mask | 热路径优先 | 71 |
| 53 | `BkAniMaskPooled` | Mask | 池化复用 | 88 |
| 54 | `BkAniMaskBatched` | Mask | 批处理 | 71 |
| 55 | `BkAniMaskCached` | Mask | 缓存结果 | 85 |
| 56 | `BkAniMaskStreamed` | Mask | 流式加载 | 109 |
| 57 | `BkAniMaskShared` | Mask | 共享配置 | 55 |
| 58 | `BkAniMaskDeterministic` | Mask | 确定性 | 79 |
| 59 | `BkAniMaskIncremental` | Mask | 增量更新 | 70 |
| 60 | `BkAniMaskVerified` | Mask | 强校验 | 124 |
| 61 | `BkAniIkCompact` | Ik | 紧凑布局 | 82 |
| 62 | `BkAniIkFast` | Ik | 热路径优先 | 71 |
| 63 | `BkAniIkPooled` | Ik | 池化复用 | 88 |
| 64 | `BkAniIkBatched` | Ik | 批处理 | 71 |
| 65 | `BkAniIkCached` | Ik | 缓存结果 | 85 |
| 66 | `BkAniIkStreamed` | Ik | 流式加载 | 109 |
| 67 | `BkAniIkShared` | Ik | 共享配置 | 55 |
| 68 | `BkAniIkDeterministic` | Ik | 确定性 | 79 |
| 69 | `BkAniIkIncremental` | Ik | 增量更新 | 70 |
| 70 | `BkAniIkVerified` | Ik | 强校验 | 124 |
| 71 | `BkAniBoneCompact` | Bone | 紧凑布局 | 82 |
| 72 | `BkAniBoneFast` | Bone | 热路径优先 | 71 |
| 73 | `BkAniBonePooled` | Bone | 池化复用 | 88 |
| 74 | `BkAniBoneBatched` | Bone | 批处理 | 71 |
| 75 | `BkAniBoneCached` | Bone | 缓存结果 | 85 |
| 76 | `BkAniBoneStreamed` | Bone | 流式加载 | 109 |
| 77 | `BkAniBoneShared` | Bone | 共享配置 | 55 |
| 78 | `BkAniBoneDeterministic` | Bone | 确定性 | 79 |
| 79 | `BkAniBoneIncremental` | Bone | 增量更新 | 70 |
| 80 | `BkAniBoneVerified` | Bone | 强校验 | 124 |
| 81 | `BkAniCurveCompact` | Curve | 紧凑布局 | 82 |
| 82 | `BkAniCurveFast` | Curve | 热路径优先 | 71 |
| 83 | `BkAniCurvePooled` | Curve | 池化复用 | 88 |
| 84 | `BkAniCurveBatched` | Curve | 批处理 | 71 |
| 85 | `BkAniCurveCached` | Curve | 缓存结果 | 85 |
| 86 | `BkAniCurveStreamed` | Curve | 流式加载 | 109 |
| 87 | `BkAniCurveShared` | Curve | 共享配置 | 55 |
| 88 | `BkAniCurveDeterministic` | Curve | 确定性 | 79 |
| 89 | `BkAniCurveIncremental` | Curve | 增量更新 | 70 |
| 90 | `BkAniCurveVerified` | Curve | 强校验 | 124 |
| 91 | `BkAniEventCompact` | Event | 紧凑布局 | 82 |
| 92 | `BkAniEventFast` | Event | 热路径优先 | 71 |
| 93 | `BkAniEventPooled` | Event | 池化复用 | 88 |
| 94 | `BkAniEventBatched` | Event | 批处理 | 71 |
| 95 | `BkAniEventCached` | Event | 缓存结果 | 85 |
| 96 | `BkAniEventStreamed` | Event | 流式加载 | 109 |
| 97 | `BkAniEventShared` | Event | 共享配置 | 55 |
| 98 | `BkAniEventDeterministic` | Event | 确定性 | 79 |
| 99 | `BkAniEventIncremental` | Event | 增量更新 | 70 |
| 100 | `BkAniEventVerified` | Event | 强校验 | 124 |
| 101 | `BkAniRetargetCompact` | Retarget | 紧凑布局 | 82 |
| 102 | `BkAniRetargetFast` | Retarget | 热路径优先 | 71 |
| 103 | `BkAniRetargetPooled` | Retarget | 池化复用 | 88 |
| 104 | `BkAniRetargetBatched` | Retarget | 批处理 | 71 |
| 105 | `BkAniRetargetCached` | Retarget | 缓存结果 | 85 |
| 106 | `BkAniRetargetStreamed` | Retarget | 流式加载 | 109 |
| 107 | `BkAniRetargetShared` | Retarget | 共享配置 | 55 |
| 108 | `BkAniRetargetDeterministic` | Retarget | 确定性 | 79 |
| 109 | `BkAniRetargetIncremental` | Retarget | 增量更新 | 70 |
| 110 | `BkAniRetargetVerified` | Retarget | 强校验 | 124 |
| 111 | `BkAniPoseCompact` | Pose | 紧凑布局 | 82 |
| 112 | `BkAniPoseFast` | Pose | 热路径优先 | 71 |
| 113 | `BkAniPosePooled` | Pose | 池化复用 | 88 |
| 114 | `BkAniPoseBatched` | Pose | 批处理 | 71 |
| 115 | `BkAniPoseCached` | Pose | 缓存结果 | 85 |
| 116 | `BkAniPoseStreamed` | Pose | 流式加载 | 109 |
| 117 | `BkAniPoseShared` | Pose | 共享配置 | 55 |
| 118 | `BkAniPoseDeterministic` | Pose | 确定性 | 79 |
| 119 | `BkAniPoseIncremental` | Pose | 增量更新 | 70 |
| 120 | `BkAniPoseVerified` | Pose | 强校验 | 124 |
| 121 | `BkAniRootMotionCompact` | RootMotion | 紧凑布局 | 82 |
| 122 | `BkAniRootMotionFast` | RootMotion | 热路径优先 | 71 |
| 123 | `BkAniRootMotionPooled` | RootMotion | 池化复用 | 88 |
| 124 | `BkAniRootMotionBatched` | RootMotion | 批处理 | 71 |
| 125 | `BkAniRootMotionCached` | RootMotion | 缓存结果 | 85 |
| 126 | `BkAniRootMotionStreamed` | RootMotion | 流式加载 | 109 |
| 127 | `BkAniRootMotionShared` | RootMotion | 共享配置 | 55 |
| 128 | `BkAniRootMotionDeterministic` | RootMotion | 确定性 | 79 |
| 129 | `BkAniRootMotionIncremental` | RootMotion | 增量更新 | 70 |
| 130 | `BkAniRootMotionVerified` | RootMotion | 强校验 | 124 |
| 131 | `BkAniSyncCompact` | Sync | 紧凑布局 | 82 |
| 132 | `BkAniSyncFast` | Sync | 热路径优先 | 71 |
| 133 | `BkAniSyncPooled` | Sync | 池化复用 | 88 |
| 134 | `BkAniSyncBatched` | Sync | 批处理 | 71 |
| 135 | `BkAniSyncCached` | Sync | 缓存结果 | 85 |
| 136 | `BkAniSyncStreamed` | Sync | 流式加载 | 109 |
| 137 | `BkAniSyncShared` | Sync | 共享配置 | 55 |
| 138 | `BkAniSyncDeterministic` | Sync | 确定性 | 79 |
| 139 | `BkAniSyncIncremental` | Sync | 增量更新 | 70 |
| 140 | `BkAniSyncVerified` | Sync | 强校验 | 124 |
| 141 | `BkAniTimelineCompact` | Timeline | 紧凑布局 | 82 |
| 142 | `BkAniTimelineFast` | Timeline | 热路径优先 | 71 |
| 143 | `BkAniTimelinePooled` | Timeline | 池化复用 | 88 |
| 144 | `BkAniTimelineBatched` | Timeline | 批处理 | 71 |
| 145 | `BkAniTimelineCached` | Timeline | 缓存结果 | 85 |
| 146 | `BkAniTimelineStreamed` | Timeline | 流式加载 | 109 |
| 147 | `BkAniTimelineShared` | Timeline | 共享配置 | 55 |
| 148 | `BkAniTimelineDeterministic` | Timeline | 确定性 | 79 |
| 149 | `BkAniTimelineIncremental` | Timeline | 增量更新 | 70 |
| 150 | `BkAniTimelineVerified` | Timeline | 强校验 | 124 |
| 151 | `BkAniParameterCompact` | Parameter | 紧凑布局 | 82 |
| 152 | `BkAniParameterFast` | Parameter | 热路径优先 | 71 |
| 153 | `BkAniParameterPooled` | Parameter | 池化复用 | 88 |
| 154 | `BkAniParameterBatched` | Parameter | 批处理 | 71 |
| 155 | `BkAniParameterCached` | Parameter | 缓存结果 | 85 |
| 156 | `BkAniParameterStreamed` | Parameter | 流式加载 | 109 |
| 157 | `BkAniParameterShared` | Parameter | 共享配置 | 55 |
| 158 | `BkAniParameterDeterministic` | Parameter | 确定性 | 79 |
| 159 | `BkAniParameterIncremental` | Parameter | 增量更新 | 70 |
| 160 | `BkAniParameterVerified` | Parameter | 强校验 | 124 |
| 161 | `BkAniWeightCompact` | Weight | 紧凑布局 | 82 |
| 162 | `BkAniWeightFast` | Weight | 热路径优先 | 71 |
| 163 | `BkAniWeightPooled` | Weight | 池化复用 | 88 |
| 164 | `BkAniWeightBatched` | Weight | 批处理 | 71 |
| 165 | `BkAniWeightCached` | Weight | 缓存结果 | 85 |
| 166 | `BkAniWeightStreamed` | Weight | 流式加载 | 109 |
| 167 | `BkAniWeightShared` | Weight | 共享配置 | 55 |
| 168 | `BkAniWeightDeterministic` | Weight | 确定性 | 79 |
| 169 | `BkAniWeightIncremental` | Weight | 增量更新 | 70 |
| 170 | `BkAniWeightVerified` | Weight | 强校验 | 124 |
| 171 | `BkAniFadeCompact` | Fade | 紧凑布局 | 82 |
| 172 | `BkAniFadeFast` | Fade | 热路径优先 | 71 |
| 173 | `BkAniFadePooled` | Fade | 池化复用 | 88 |
| 174 | `BkAniFadeBatched` | Fade | 批处理 | 71 |
| 175 | `BkAniFadeCached` | Fade | 缓存结果 | 85 |
| 176 | `BkAniFadeStreamed` | Fade | 流式加载 | 109 |
| 177 | `BkAniFadeShared` | Fade | 共享配置 | 55 |
| 178 | `BkAniFadeDeterministic` | Fade | 确定性 | 79 |
| 179 | `BkAniFadeIncremental` | Fade | 增量更新 | 70 |
| 180 | `BkAniFadeVerified` | Fade | 强校验 | 124 |
| 181 | `BkAniMirrorCompact` | Mirror | 紧凑布局 | 82 |
| 182 | `BkAniMirrorFast` | Mirror | 热路径优先 | 71 |
| 183 | `BkAniMirrorPooled` | Mirror | 池化复用 | 88 |
| 184 | `BkAniMirrorBatched` | Mirror | 批处理 | 71 |
| 185 | `BkAniMirrorCached` | Mirror | 缓存结果 | 85 |
| 186 | `BkAniMirrorStreamed` | Mirror | 流式加载 | 109 |
| 187 | `BkAniMirrorShared` | Mirror | 共享配置 | 55 |
| 188 | `BkAniMirrorDeterministic` | Mirror | 确定性 | 79 |
| 189 | `BkAniMirrorIncremental` | Mirror | 增量更新 | 70 |
| 190 | `BkAniMirrorVerified` | Mirror | 强校验 | 124 |
| 191 | `BkAniRigCompact` | Rig | 紧凑布局 | 82 |
| 192 | `BkAniRigFast` | Rig | 热路径优先 | 71 |
| 193 | `BkAniRigPooled` | Rig | 池化复用 | 88 |
| 194 | `BkAniRigBatched` | Rig | 批处理 | 71 |
| 195 | `BkAniRigCached` | Rig | 缓存结果 | 85 |
| 196 | `BkAniRigStreamed` | Rig | 流式加载 | 109 |
| 197 | `BkAniRigShared` | Rig | 共享配置 | 55 |
| 198 | `BkAniRigDeterministic` | Rig | 确定性 | 79 |
| 199 | `BkAniRigIncremental` | Rig | 增量更新 | 70 |
| 200 | `BkAniRigVerified` | Rig | 强校验 | 124 |

## 逐组件规格

### `BkAniClipCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Clip / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`135021417845680`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniClipCompact
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniClipFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Clip / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`45851256578115`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniClipFast
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniClipPooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Clip / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`215671212354988`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniClipPooled
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniClipBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Clip / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`190273230601251`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniClipBatched
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniClipCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Clip / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`16648018888978`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniClipCached
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniClipStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Clip / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`278215718298992`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniClipStreamed
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniClipShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Clip / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`130693746250840`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniClipShared
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniClipDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Clip / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`127056230764578`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniClipDeterministic
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniClipIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Clip / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`36256751178205`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniClipIncremental
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniClipVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Clip / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`278607403445583`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniClipVerified
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniStateCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：State / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`142700740881702`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniStateCompact
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniStateFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：State / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`279306596274907`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniStateFast
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniStatePooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：State / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`2323463182712`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniStatePooled
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniStateBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：State / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`115946210083376`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniStateBatched
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniStateCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：State / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`205205281479213`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniStateCached
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniStateStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：State / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`195577569350691`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniStateStreamed
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniStateShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：State / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`19862135145644`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniStateShared
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniStateDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：State / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`270772502104264`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniStateDeterministic
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniStateIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：State / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`95171605193422`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniStateIncremental
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniStateVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：State / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`249219250146690`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniStateVerified
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTransitionCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Transition / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`48324640369502`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTransitionCompact
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTransitionFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Transition / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251896049386028`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTransitionFast
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTransitionPooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Transition / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`218376953541973`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTransitionPooled
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTransitionBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Transition / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`169571519020719`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTransitionBatched
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTransitionCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Transition / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`30812072492942`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTransitionCached
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTransitionStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Transition / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`144705326966317`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTransitionStreamed
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTransitionShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Transition / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`58506105800948`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTransitionShared
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTransitionDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Transition / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`160562615406750`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTransitionDeterministic
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTransitionIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Transition / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`116161972171782`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTransitionIncremental
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTransitionVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Transition / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`230751571523099`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTransitionVerified
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBlendCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Blend / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`153098248165637`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBlendCompact
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBlendFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Blend / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`22162045112140`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBlendFast
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBlendPooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Blend / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`198589245084327`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBlendPooled
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBlendBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Blend / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`247903560197056`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBlendBatched
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBlendCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Blend / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`109983673637268`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBlendCached
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBlendStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Blend / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`35989912150810`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBlendStreamed
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBlendShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Blend / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`24945838325432`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBlendShared
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBlendDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Blend / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`101374209504528`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBlendDeterministic
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBlendIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Blend / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`7604860700557`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBlendIncremental
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBlendVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Blend / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`189872780449581`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBlendVerified
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniLayerCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Layer / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`49706796575588`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniLayerCompact
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniLayerFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Layer / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`110497402663563`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniLayerFast
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniLayerPooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Layer / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`195004439397782`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniLayerPooled
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniLayerBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Layer / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`85112110023501`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniLayerBatched
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniLayerCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Layer / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`271824092079250`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniLayerCached
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniLayerStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Layer / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`104631153755715`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniLayerStreamed
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniLayerShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Layer / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`80266193970787`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniLayerShared
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniLayerDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Layer / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`8453492973023`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniLayerDeterministic
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniLayerIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Layer / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`195544326042107`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniLayerIncremental
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniLayerVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Layer / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`73814691588388`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniLayerVerified
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMaskCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mask / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`225872110469942`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMaskCompact
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMaskFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mask / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`62627969063514`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMaskFast
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMaskPooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mask / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`185385996808782`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMaskPooled
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMaskBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mask / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`214749235013020`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMaskBatched
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMaskCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mask / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`28694180417708`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMaskCached
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMaskStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mask / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`221362455073182`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMaskStreamed
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMaskShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mask / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`109323455287407`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMaskShared
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMaskDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mask / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`122858736549940`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMaskDeterministic
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMaskIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mask / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`138353915846199`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMaskIncremental
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMaskVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mask / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`107668221854499`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMaskVerified
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniIkCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Ik / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`136891581350652`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniIkCompact
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniIkFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Ik / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`224157382477211`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniIkFast
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniIkPooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Ik / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`18386559214830`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniIkPooled
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniIkBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Ik / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`14025561970522`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniIkBatched
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniIkCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Ik / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`226227897797024`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniIkCached
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniIkStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Ik / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`136120280204637`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniIkStreamed
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniIkShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Ik / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`20599827056334`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniIkShared
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniIkDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Ik / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`44422792686223`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniIkDeterministic
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniIkIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Ik / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`115266189894578`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniIkIncremental
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniIkVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Ik / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`76217934173233`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniIkVerified
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBoneCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Bone / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`122677960850033`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBoneCompact
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBoneFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Bone / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`189034647588374`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBoneFast
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBonePooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Bone / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`88577155596872`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBonePooled
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBoneBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Bone / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`93451791557867`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBoneBatched
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBoneCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Bone / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251558132941878`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBoneCached
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBoneStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Bone / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`35036086166404`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBoneStreamed
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBoneShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Bone / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`157729759221013`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBoneShared
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBoneDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Bone / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`24300841195517`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBoneDeterministic
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBoneIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Bone / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`196003230834447`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBoneIncremental
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniBoneVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Bone / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`264164233902883`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniBoneVerified
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniCurveCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Curve / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`269306126611637`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniCurveCompact
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniCurveFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Curve / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`9797885587776`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniCurveFast
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniCurvePooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Curve / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`41429488544860`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniCurvePooled
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniCurveBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Curve / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`154680622284863`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniCurveBatched
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniCurveCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Curve / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`195104827645122`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniCurveCached
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniCurveStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Curve / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`44333706202484`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniCurveStreamed
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniCurveShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Curve / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`261625300707190`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniCurveShared
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniCurveDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Curve / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`257426202065673`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniCurveDeterministic
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniCurveIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Curve / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`131059356347690`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniCurveIncremental
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniCurveVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Curve / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23986895908964`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniCurveVerified
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniEventCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Event / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23049932169316`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniEventCompact
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniEventFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Event / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`65412304525953`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniEventFast
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniEventPooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Event / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`25338276504403`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniEventPooled
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniEventBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Event / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`154144594456103`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniEventBatched
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniEventCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Event / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`94163398032862`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniEventCached
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniEventStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Event / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`179811261027030`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniEventStreamed
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniEventShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Event / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`153023459745698`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniEventShared
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniEventDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Event / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`61621502110443`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniEventDeterministic
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniEventIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Event / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`75411978403149`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniEventIncremental
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniEventVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Event / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`204012139837692`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniEventVerified
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRetargetCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Retarget / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`115993708684407`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRetargetCompact
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRetargetFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Retarget / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`43377141740135`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRetargetFast
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRetargetPooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Retarget / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`141568901202697`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRetargetPooled
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRetargetBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Retarget / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`226300430047697`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRetargetBatched
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRetargetCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Retarget / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`11431077495466`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRetargetCached
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRetargetStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Retarget / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`267648718482878`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRetargetStreamed
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRetargetShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Retarget / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`124390138723933`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRetargetShared
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRetargetDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Retarget / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`74043372723263`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRetargetDeterministic
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRetargetIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Retarget / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`57590487559896`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRetargetIncremental
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRetargetVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Retarget / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`90823595060443`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRetargetVerified
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniPoseCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Pose / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`199239738724573`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniPoseCompact
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniPoseFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Pose / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`177822188848770`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniPoseFast
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniPosePooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Pose / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`25110877617218`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniPosePooled
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniPoseBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Pose / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`90827467521158`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniPoseBatched
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniPoseCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Pose / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`112344136092293`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniPoseCached
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniPoseStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Pose / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`60769958466164`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniPoseStreamed
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniPoseShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Pose / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`138502163146324`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniPoseShared
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniPoseDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Pose / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`226832547932853`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniPoseDeterministic
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniPoseIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Pose / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`3259421506330`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniPoseIncremental
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniPoseVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Pose / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`33508918844215`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniPoseVerified
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRootMotionCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：RootMotion / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`201206639080159`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRootMotionCompact
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRootMotionFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：RootMotion / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`63650423062989`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRootMotionFast
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRootMotionPooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：RootMotion / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`104466019780879`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRootMotionPooled
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRootMotionBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：RootMotion / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`162134318917477`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRootMotionBatched
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRootMotionCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：RootMotion / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`143520879057357`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRootMotionCached
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRootMotionStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：RootMotion / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`170573912295438`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRootMotionStreamed
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRootMotionShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：RootMotion / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`154831535626785`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRootMotionShared
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRootMotionDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：RootMotion / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`223965130272942`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRootMotionDeterministic
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRootMotionIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：RootMotion / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`101740070254258`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRootMotionIncremental
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRootMotionVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：RootMotion / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`8017111463558`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRootMotionVerified
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniSyncCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Sync / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`111250576636611`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniSyncCompact
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniSyncFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Sync / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`172280152033652`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniSyncFast
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniSyncPooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Sync / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`131749026726813`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniSyncPooled
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniSyncBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Sync / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`217938001056254`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniSyncBatched
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniSyncCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Sync / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`200248879355376`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniSyncCached
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniSyncStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Sync / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`191787368057108`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniSyncStreamed
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniSyncShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Sync / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`242889558811344`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniSyncShared
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniSyncDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Sync / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`34645218536377`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniSyncDeterministic
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniSyncIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Sync / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`214001839713949`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniSyncIncremental
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniSyncVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Sync / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`40304021529362`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniSyncVerified
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTimelineCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Timeline / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`14844429124775`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTimelineCompact
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTimelineFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Timeline / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`42083218230919`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTimelineFast
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTimelinePooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Timeline / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`173015890055307`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTimelinePooled
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTimelineBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Timeline / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`78217569249976`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTimelineBatched
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTimelineCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Timeline / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`164551457338213`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTimelineCached
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTimelineStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Timeline / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`178326522716443`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTimelineStreamed
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTimelineShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Timeline / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`116855583271745`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTimelineShared
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTimelineDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Timeline / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`271425268540688`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTimelineDeterministic
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTimelineIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Timeline / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`154230557860919`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTimelineIncremental
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniTimelineVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Timeline / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`233595895445174`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniTimelineVerified
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniParameterCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Parameter / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`181132918574125`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniParameterCompact
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniParameterFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Parameter / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`145606715635643`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniParameterFast
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniParameterPooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Parameter / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251589006546743`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniParameterPooled
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniParameterBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Parameter / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`106929191525242`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniParameterBatched
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniParameterCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Parameter / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`150446272330563`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniParameterCached
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniParameterStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Parameter / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`153599068622124`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniParameterStreamed
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniParameterShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Parameter / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`265416019579612`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniParameterShared
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniParameterDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Parameter / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`256626302526868`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniParameterDeterministic
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniParameterIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Parameter / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`141509301245605`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniParameterIncremental
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniParameterVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Parameter / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`135620770799518`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniParameterVerified
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniWeightCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Weight / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`213415693007713`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniWeightCompact
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniWeightFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Weight / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`115531457087337`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniWeightFast
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniWeightPooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Weight / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`268877888080966`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniWeightPooled
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniWeightBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Weight / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`129623445788421`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniWeightBatched
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniWeightCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Weight / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`200816117351061`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniWeightCached
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniWeightStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Weight / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`26293965502608`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniWeightStreamed
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniWeightShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Weight / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`17952688132221`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniWeightShared
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniWeightDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Weight / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`85403330531091`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniWeightDeterministic
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniWeightIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Weight / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`238158203927296`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniWeightIncremental
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniWeightVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Weight / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`118535986510637`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniWeightVerified
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniFadeCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Fade / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`278921415263927`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniFadeCompact
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniFadeFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Fade / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`277676395667006`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniFadeFast
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniFadePooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Fade / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`142177600346479`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniFadePooled
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniFadeBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Fade / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`146636065997217`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniFadeBatched
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniFadeCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Fade / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`110959736815549`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniFadeCached
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniFadeStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Fade / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`212086758171050`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniFadeStreamed
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniFadeShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Fade / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`131455921028414`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniFadeShared
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniFadeDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Fade / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`172248157194529`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniFadeDeterministic
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniFadeIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Fade / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`40262002151839`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniFadeIncremental
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniFadeVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Fade / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`108583666066604`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniFadeVerified
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMirrorCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mirror / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`140837927844423`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMirrorCompact
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMirrorFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mirror / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`79963079466547`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMirrorFast
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMirrorPooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mirror / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`158350189642481`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMirrorPooled
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMirrorBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mirror / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`63535863802318`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMirrorBatched
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMirrorCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mirror / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`53071722647202`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMirrorCached
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMirrorStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mirror / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`149448950704858`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMirrorStreamed
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMirrorShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mirror / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`183660236996759`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMirrorShared
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMirrorDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mirror / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`45480596059603`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMirrorDeterministic
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMirrorIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mirror / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`85753383181365`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMirrorIncremental
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniMirrorVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Mirror / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276583959155610`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniMirrorVerified
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRigCompact`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Rig / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`47441706145509`（用于校验目录与实现同源）
- 登记预算：CPU ticks `82`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.492%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRigCompact
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `82/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRigFast`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Rig / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`124393102711241`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRigFast
Frame=0
Tag=""
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `71/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRigPooled`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Rig / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`118231973690503`（用于校验目录与实现同源）
- 登记预算：CPU ticks `88`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.528%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRigPooled
Loop=true
Weight=1f
Frame=0
Tag=""
Blend=0.2f
Enabled=true
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `88/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRigBatched`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Rig / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`166422638705874`（用于校验目录与实现同源）
- 登记预算：CPU ticks `71`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.426%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRigBatched
Influence=1f
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `71/88/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRigCached`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Rig / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`153504602833168`（用于校验目录与实现同源）
- 登记预算：CPU ticks `85`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.51%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRigCached
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `85/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRigStreamed`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Rig / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`83503466690495`（用于校验目录与实现同源）
- 登记预算：CPU ticks `109`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.654%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRigStreamed
Layer=0
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `109/88/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRigShared`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Rig / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`206219628057640`（用于校验目录与实现同源）
- 登记预算：CPU ticks `55`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.33%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRigShared
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `55/80/0`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRigDeterministic`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Rig / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27149834282727`（用于校验目录与实现同源）
- 登记预算：CPU ticks `79`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.474%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Blend` | `float` | `0.2f` | s | 0f .. 10f | Blend | 过渡时长 |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Blend`：默认值 `0.2f`，序列化键 `Blend`，校验规则 范围 0f .. 10f，分组 Blend。
- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRigDeterministic
Blend=0.2f
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `79/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRigIncremental`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Rig / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`144688426845104`（用于校验目录与实现同源）
- 登记预算：CPU ticks `70`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.42%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Enabled` | `bool` | `true` | - | 0 .. 0 | Data | 启用 |
| `Speed` | `float` | `1f` | x | 0f .. 16f | Playback | 播放速度 |
| `Influence` | `float` | `1f` | - | 0f .. 1f | Blend | 影响系数 |
| `Layer` | `int` | `0` | - | 0 .. 64 | Scheduling | 动画层 |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Enabled`：默认值 `true`，序列化键 `Enabled`，校验规则 无范围约束，分组 Data。
- `Speed`：默认值 `1f`，序列化键 `Speed`，校验规则 范围 0f .. 16f，分组 Playback。
- `Influence`：默认值 `1f`，序列化键 `Influence`，校验规则 范围 0f .. 1f，分组 Blend。
- `Layer`：默认值 `0`，序列化键 `Layer`，校验规则 范围 0 .. 64，分组 Scheduling。
- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRigIncremental
Enabled=true
Speed=1f
Influence=1f
Layer=0
Priority=0
Version=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `70/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkAniRigVerified`

- 命名空间：`YamaEngine.Bricks.Animation`
- 概念 / 变体：Rig / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`AnimationBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`55108482954940`（用于校验目录与实现同源）
- 登记预算：CPU ticks `124`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.744%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Priority` | `int` | `0` | - | 0 .. 1024 | Scheduling | 优先级 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Duration` | `float` | `1f` | s | 0f .. 600f | Playback | 时长 |
| `Loop` | `bool` | `true` | - | 0 .. 0 | Data | 循环 |
| `Weight` | `float` | `1f` | - | 0f .. 1f | Blend | 混合权重 |
| `Frame` | `int` | `0` | frame | 0 .. 1048576 | Playback | 当前帧 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Priority`：默认值 `0`，序列化键 `Priority`，校验规则 范围 0 .. 1024，分组 Scheduling。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Duration`：默认值 `1f`，序列化键 `Duration`，校验规则 范围 0f .. 600f，分组 Playback。
- `Loop`：默认值 `true`，序列化键 `Loop`，校验规则 无范围约束，分组 Data。
- `Weight`：默认值 `1f`，序列化键 `Weight`，校验规则 范围 0f .. 1f，分组 Blend。
- `Frame`：默认值 `0`，序列化键 `Frame`，校验规则 范围 0 .. 1048576，分组 Playback。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkAniRigVerified
Priority=0
Version=1
Duration=1f
Loop=true
Weight=1f
Frame=0
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `124/80/24`。
- 对应回归用例：`TestBrick_Animation_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

